using System.Collections.Generic;
using Mirror;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Messages;
using Empire2.Shared.Utility;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Per-player tradeskill tracking and craft execution. Server-authoritative.
    /// Skill levels persisted as JSON on CharacterData.
    /// </summary>
    [RequireComponent(typeof(PlayerCharacter))]
    [RequireComponent(typeof(PlayerInventory))]
    public class PlayerCrafting : NetworkBehaviour
    {
        private readonly Dictionary<Tradeskill, int> skillLevels = new();
        private static readonly System.Random rng = new();

        public int GetSkillLevel(Tradeskill skill)
        {
            return skillLevels.TryGetValue(skill, out int level) ? level : 0;
        }

        // ── Initialization ──────────────────────────────────────

        [Server]
        public void InitializeFromSave(string craftingJson)
        {
            if (string.IsNullOrEmpty(craftingJson) || craftingJson == "{}") return;

            var parsed = JsonHelper.ParseObject(craftingJson);
            foreach (var kvp in parsed)
            {
                if (System.Enum.TryParse<Tradeskill>(kvp.Key, out var skill) &&
                    int.TryParse(kvp.Value, out int level))
                {
                    skillLevels[skill] = level;
                }
            }
        }

        public string SerializeForSave()
        {
            var sb = new System.Text.StringBuilder("{");
            bool first = true;
            foreach (var kvp in skillLevels)
            {
                if (kvp.Value <= 0) continue;
                if (!first) sb.Append(',');
                sb.Append($"\"{kvp.Key}\":{kvp.Value}");
                first = false;
            }
            sb.Append('}');
            return sb.ToString();
        }

        // ── Craft Execution ─────────────────────────────────────

        [Server]
        public void AttemptCraft(CraftingRecipe recipe)
        {
            if (recipe == null) return;

            int playerSkill = GetSkillLevel(recipe.tradeskill);
            if (playerSkill < recipe.minimumSkill)
            {
                connectionToClient?.Send(new CraftingResultMessage
                {
                    success = false, message = "Your skill is too low.", newSkillLevel = playerSkill
                });
                return;
            }

            var inventory = GetComponent<PlayerInventory>();
            if (inventory == null) return;

            // Check ingredients
            if (recipe.ingredients != null)
            {
                foreach (var ingredient in recipe.ingredients)
                {
                    if (inventory.CountItem(ingredient.itemId) < ingredient.quantity)
                    {
                        connectionToClient?.Send(new CraftingResultMessage
                        {
                            success = false, message = "You don't have the required materials.",
                            newSkillLevel = playerSkill
                        });
                        return;
                    }
                }
            }

            // Consume ingredients (always consumed, even on failure — EQ-standard)
            if (recipe.ingredients != null)
            {
                foreach (var ingredient in recipe.ingredients)
                    inventory.RemoveItemById(ingredient.itemId, ingredient.quantity);
            }

            // Roll for success
            float roll = (float)rng.NextDouble();
            bool success = CraftingCalculator.AttemptCraft(playerSkill, recipe.minimumSkill, roll);

            if (success)
            {
                // Create output item
                if (!inventory.AddItem(recipe.outputItemId, recipe.outputQuantity))
                {
                    connectionToClient?.Send(new CraftingResultMessage
                    {
                        success = false, message = "Inventory full — item lost!",
                        newSkillLevel = playerSkill
                    });
                    return;
                }
            }

            // Roll for skill gain (on success or failure — EQ allowed both)
            float gainRoll = (float)rng.NextDouble();
            bool gained = CraftingCalculator.AttemptSkillGain(playerSkill, recipe.minimumSkill, gainRoll);
            if (gained)
            {
                skillLevels[recipe.tradeskill] = System.Math.Min(
                    playerSkill + 1, CraftingCalculator.MaxSkillLevel);
            }

            int newSkill = GetSkillLevel(recipe.tradeskill);
            string msg = success
                ? $"You have created {recipe.recipeName}!" + (gained ? $" ({recipe.tradeskill} skill increased to {newSkill})" : "")
                : "You failed to craft the item." + (gained ? $" ({recipe.tradeskill} skill increased to {newSkill})" : " Materials lost.");

            connectionToClient?.Send(new CraftingResultMessage
            {
                success = success, message = msg, newSkillLevel = newSkill
            });
        }
    }
}

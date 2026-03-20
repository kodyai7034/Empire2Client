using Mirror;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Messages;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// World object that players interact with to craft. Each station is for a specific tradeskill.
    /// Same interaction pattern as NpcVendor — target + interact.
    /// </summary>
    public class CraftingStation : NetworkBehaviour
    {
        [Header("Station Config")]
        [SerializeField] private Tradeskill tradeskill;
        [SerializeField] private CraftingRecipe[] availableRecipes;
        [SerializeField] private float interactionRange = 5f;

        [SyncVar] public string stationName;

        [Command(requiresAuthority = false)]
        public void CmdOpenStation(NetworkConnectionToClient sender = null)
        {
            if (sender?.identity == null) return;
            if (!IsInRange(sender.identity.transform)) return;

            var playerCrafting = sender.identity.GetComponent<PlayerCrafting>();
            if (playerCrafting == null) return;

            // Build recipe list with player's skill info
            var recipeInfos = new CraftingRecipeInfo[availableRecipes != null ? availableRecipes.Length : 0];
            int playerSkill = playerCrafting.GetSkillLevel(tradeskill);

            for (int i = 0; i < recipeInfos.Length; i++)
            {
                var recipe = availableRecipes[i];
                if (recipe == null) continue;
                recipeInfos[i] = new CraftingRecipeInfo
                {
                    recipeId = recipe.recipeId,
                    recipeName = recipe.recipeName,
                    minimumSkill = recipe.minimumSkill,
                    outputItemId = recipe.outputItemId,
                    outputQuantity = recipe.outputQuantity,
                    canAttempt = playerSkill >= recipe.minimumSkill,
                    successChance = Shared.Utility.CraftingCalculator.CalculateSuccessChance(playerSkill, recipe.minimumSkill)
                };
            }

            sender.Send(new CraftingStationOpenMessage
            {
                stationNetId = netId,
                tradeskill = tradeskill,
                playerSkill = playerSkill,
                recipes = recipeInfos
            });
        }

        [Command(requiresAuthority = false)]
        public void CmdCraft(int recipeIndex, NetworkConnectionToClient sender = null)
        {
            if (sender?.identity == null) return;
            if (!IsInRange(sender.identity.transform)) return;
            if (availableRecipes == null || recipeIndex < 0 || recipeIndex >= availableRecipes.Length) return;

            var recipe = availableRecipes[recipeIndex];
            if (recipe == null) return;

            var playerCrafting = sender.identity.GetComponent<PlayerCrafting>();
            if (playerCrafting == null) return;

            playerCrafting.AttemptCraft(recipe);
        }

        private bool IsInRange(Transform playerTransform)
        {
            return Vector3.Distance(transform.position, playerTransform.position) <= interactionRange;
        }

        // ── Client Nameplate ────────────────────────────────────

        public override void OnStartClient()
        {
            base.OnStartClient();

            var canvasObj = new GameObject("StationNameplate");
            canvasObj.transform.SetParent(transform);
            canvasObj.transform.localPosition = new Vector3(0f, 1.5f, 0f);

            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 100;

            var rect = canvasObj.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200f, 30f);
            rect.localScale = Vector3.one * 0.01f;

            var textObj = new GameObject("NameText");
            textObj.transform.SetParent(canvasObj.transform, false);
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var text = textObj.AddComponent<UnityEngine.UI.Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 12;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(0.8f, 0.6f, 0.2f); // Brown = crafting
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.text = string.IsNullOrEmpty(stationName) ? $"{tradeskill} Station" : stationName;
        }
    }
}

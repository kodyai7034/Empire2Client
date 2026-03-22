using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI.Panels
{
    /// <summary>
    /// Singleton item tooltip. Shows item details on hover.
    /// Displays: name (rarity-colored), type, slot, stat bonuses, requirements, weight.
    /// </summary>
    public class ItemTooltip : MonoBehaviour
    {
        public static ItemTooltip Instance { get; private set; }

        [SerializeField] private Text nameText;
        [SerializeField] private Text typeText;
        [SerializeField] private Text statsText;
        [SerializeField] private Text requirementsText;
        [SerializeField] private Text descriptionText;
        [SerializeField] private RectTransform tooltipRect;
        [SerializeField] private Vector2 offset = new Vector2(10f, -10f);

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void LateUpdate()
        {
            if (!gameObject.activeSelf) return;

            // Follow mouse
            if (tooltipRect != null)
            {
                var mousePos = Input.mousePosition;
                tooltipRect.position = mousePos + new Vector3(offset.x, offset.y, 0f);

                // Keep on screen
                ClampToScreen();
            }
        }

        public void Show(ItemDefinition def, RectTransform anchorRect = null)
        {
            if (def == null) { Hide(); return; }

            gameObject.SetActive(true);

            // Name with rarity color
            if (nameText != null)
            {
                nameText.text = def.itemName;
                var c = RarityColors.GetColorRGBA(def.rarity);
                nameText.color = new Color(c.r, c.g, c.b, c.a);
            }

            // Type line
            if (typeText != null)
            {
                string slotName = def.equipSlot != EquipSlot.None ? def.equipSlot.ToString() : "";
                typeText.text = string.IsNullOrEmpty(slotName)
                    ? $"{def.rarity} {def.itemType}"
                    : $"{def.rarity} {def.itemType} ({slotName})";
            }

            // Stat bonuses
            if (statsText != null)
            {
                var sb = new System.Text.StringBuilder();
                AppendStat(sb, "STR", def.statBonuses.strength);
                AppendStat(sb, "STA", def.statBonuses.stamina);
                AppendStat(sb, "AGI", def.statBonuses.agility);
                AppendStat(sb, "DEX", def.statBonuses.dexterity);
                AppendStat(sb, "INT", def.statBonuses.intelligence);
                AppendStat(sb, "WIS", def.statBonuses.wisdom);
                AppendStat(sb, "CHA", def.statBonuses.charisma);

                if (def.consumeEffect.effectType != ConsumableEffectType.None)
                {
                    string effectName = def.consumeEffect.effectType switch
                    {
                        ConsumableEffectType.HealHP => "Heals",
                        ConsumableEffectType.RestoreMana => "Restores Mana",
                        ConsumableEffectType.RestoreEndurance => "Restores Endurance",
                        _ => "Effect"
                    };
                    sb.AppendLine($"{effectName}: {def.consumeEffect.amount}");
                }

                statsText.text = sb.ToString();
            }

            // Requirements
            if (requirementsText != null)
            {
                var sb = new System.Text.StringBuilder();
                if (def.requiredLevel > 0)
                    sb.AppendLine($"Required Level: {def.requiredLevel}");
                if (def.weight > 0)
                    sb.AppendLine($"Weight: {def.weight:F1}");
                if (def.maxStackSize > 1)
                    sb.AppendLine($"Max Stack: {def.maxStackSize}");

                if (def.allowedClasses != null && def.allowedClasses.Length > 0)
                {
                    sb.Append("Classes: ");
                    for (int i = 0; i < def.allowedClasses.Length; i++)
                    {
                        if (i > 0) sb.Append(", ");
                        sb.Append(def.allowedClasses[i]);
                    }
                    sb.AppendLine();
                }

                requirementsText.text = sb.ToString();
            }

            // Description
            if (descriptionText != null)
                descriptionText.text = def.description ?? "";
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private static void AppendStat(System.Text.StringBuilder sb, string label, int value)
        {
            if (value != 0)
                sb.AppendLine(value > 0 ? $"+{value} {label}" : $"{value} {label}");
        }

        private void ClampToScreen()
        {
            if (tooltipRect == null) return;

            var pos = tooltipRect.position;
            var size = tooltipRect.sizeDelta * tooltipRect.lossyScale;

            if (pos.x + size.x > Screen.width)
                pos.x = Screen.width - size.x;
            if (pos.y - size.y < 0)
                pos.y = size.y;

            tooltipRect.position = pos;
        }
    }
}

using Empire2.Client.Services;
using Empire2.Client.UI.Core;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI.Panels
{
    /// <summary>
    /// Paper-doll equipment panel with 22 named slots.
    /// Right-click slot to unequip. Hover for tooltip.
    /// Keybind: 'C' toggles visibility.
    /// </summary>
    public class EquipmentPanel : UIPanel
    {
        [Header("Equipment")]
        [SerializeField] private EquipSlotUI[] equipSlotUIs;
        [SerializeField] private Text statsText;

        protected override void Awake()
        {
            base.Awake();
            gameObject.SetActive(false);
        }

        protected override void Start()
        {
            base.Start();

            var service = ClientInventoryService.Instance;
            if (service != null)
                service.OnEquipmentUpdated += RefreshAll;
        }

        protected override void OnDestroy()
        {
            var service = ClientInventoryService.Instance;
            if (service != null)
                service.OnEquipmentUpdated -= RefreshAll;

            base.OnDestroy();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.C))
                TogglePanel();
        }

        public void TogglePanel()
        {
            gameObject.SetActive(!gameObject.activeSelf);
            if (gameObject.activeSelf)
                RefreshAll();
        }

        private void RefreshAll()
        {
            if (!gameObject.activeSelf) return;

            var service = ClientInventoryService.Instance;
            if (service == null || GameDatabases.Instance.itemDatabase == null) return;

            if (equipSlotUIs != null)
            {
                foreach (var slotUI in equipSlotUIs)
                {
                    if (slotUI == null) continue;
                    int itemId = service.EquippedItemIds[(int)slotUI.Slot];
                    var def = itemId >= 0 ? GameDatabases.Instance.itemDatabase.GetItem(itemId) : null;
                    slotUI.SetItem(def);
                }
            }

            UpdateStatsDisplay(service);
        }

        private void UpdateStatsDisplay(ClientInventoryService service)
        {
            if (statsText == null || GameDatabases.Instance.itemDatabase == null) return;

            var totalStats = new CharacterStats();
            for (int i = 0; i < 22; i++)
            {
                int itemId = service.EquippedItemIds[i];
                if (itemId < 0) continue;
                var def = GameDatabases.Instance.itemDatabase.GetItem(itemId);
                if (def == null) continue;
                totalStats = totalStats + def.statBonuses;
            }

            var sb = new System.Text.StringBuilder();
            if (totalStats.strength != 0) sb.AppendLine($"STR: +{totalStats.strength}");
            if (totalStats.stamina != 0) sb.AppendLine($"STA: +{totalStats.stamina}");
            if (totalStats.agility != 0) sb.AppendLine($"AGI: +{totalStats.agility}");
            if (totalStats.dexterity != 0) sb.AppendLine($"DEX: +{totalStats.dexterity}");
            if (totalStats.intelligence != 0) sb.AppendLine($"INT: +{totalStats.intelligence}");
            if (totalStats.wisdom != 0) sb.AppendLine($"WIS: +{totalStats.wisdom}");
            if (totalStats.charisma != 0) sb.AppendLine($"CHA: +{totalStats.charisma}");
            statsText.text = sb.ToString();
        }

        public void OnSlotRightClicked(EquipSlot slot)
        {
            var service = ClientInventoryService.Instance;
            if (service == null) return;
            service.RequestUnequip(slot);
        }
    }

    /// <summary>
    /// UI component for a single equipment slot in the paper-doll.
    /// </summary>
    [System.Serializable]
    public class EquipSlotUI : MonoBehaviour
    {
        [SerializeField] private EquipSlot slot;
        [SerializeField] private Image iconImage;
        [SerializeField] private Text slotLabel;

        public EquipSlot Slot => slot;

        public void SetItem(ItemDefinition def)
        {
            if (def == null)
            {
                if (iconImage != null) { iconImage.enabled = false; iconImage.sprite = null; }
                return;
            }

            if (iconImage != null)
            {
                iconImage.sprite = def.icon;
                iconImage.enabled = def.icon != null;
            }
        }
    }
}

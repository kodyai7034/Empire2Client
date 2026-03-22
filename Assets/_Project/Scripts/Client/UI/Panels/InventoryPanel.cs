using Empire2.Client.Services;
using Empire2.Client.UI.Core;
using Empire2.NetworkBehaviours;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI.Panels
{
    /// <summary>
    /// 8x5 inventory grid panel. Reads cached state from ClientInventoryService.
    /// Right-click: equip (equippable) / use (consumable) / destroy (with confirmation).
    /// Hover: shows ItemTooltip.
    /// Keybind: 'I' toggles visibility.
    /// </summary>
    public class InventoryPanel : UIPanel
    {
        [Header("Inventory")]
        [SerializeField] private Transform slotContainer;
        [SerializeField] private GameObject slotPrefab;

        private readonly InventorySlotUI[] slotUIs = new InventorySlotUI[PlayerInventory.SlotCount];
        private bool initialized;

        protected override void Awake()
        {
            base.Awake();
            gameObject.SetActive(false); // Start hidden
        }

        protected override void Start()
        {
            base.Start();

            var service = ClientInventoryService.Instance;
            if (service != null)
            {
                service.OnInventoryUpdated += RefreshAll;
            }
        }

        protected override void OnDestroy()
        {
            var service = ClientInventoryService.Instance;
            if (service != null)
                service.OnInventoryUpdated -= RefreshAll;

            base.OnDestroy();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.I))
                TogglePanel();
        }

        public void TogglePanel()
        {
            gameObject.SetActive(!gameObject.activeSelf);
            if (gameObject.activeSelf)
            {
                InitializeSlots();
                RefreshAll();
            }
        }

        private void InitializeSlots()
        {
            if (initialized || slotContainer == null || slotPrefab == null) return;

            for (int i = 0; i < PlayerInventory.SlotCount; i++)
            {
                var slotObj = Instantiate(slotPrefab, slotContainer);
                slotObj.name = $"Slot_{i}";
                var slotUI = slotObj.GetComponent<InventorySlotUI>();
                if (slotUI == null) slotUI = slotObj.AddComponent<InventorySlotUI>();
                slotUI.Initialize(i, this);
                slotUIs[i] = slotUI;
            }
            initialized = true;
        }

        private void RefreshAll()
        {
            if (!initialized || !gameObject.activeSelf) return;

            var service = ClientInventoryService.Instance;
            if (service == null) return;

            for (int i = 0; i < PlayerInventory.SlotCount; i++)
            {
                if (slotUIs[i] == null) continue;

                var slot = service.InventorySlots[i];
                if (slot.IsEmpty)
                {
                    slotUIs[i].SetEmpty();
                    continue;
                }

                var def = GameDatabases.Instance.itemDatabase != null ? GameDatabases.Instance.itemDatabase.GetItem(slot.ItemId) : null;
                slotUIs[i].SetItem(def, slot.StackCount);
            }
        }

        public void OnSlotRightClicked(int slotIndex)
        {
            var service = ClientInventoryService.Instance;
            if (service == null) return;

            var slot = service.InventorySlots[slotIndex];
            if (slot.IsEmpty) return;

            var def = GameDatabases.Instance.itemDatabase != null ? GameDatabases.Instance.itemDatabase.GetItem(slot.ItemId) : null;
            if (def == null) return;

            // Equippable → equip
            if (def.equipSlot != EquipSlot.None)
            {
                service.RequestEquipFromInventory(slotIndex);
                return;
            }

            // Consumable → use
            if (def.itemType == ItemType.Consumable)
            {
                service.RequestUseItem(slotIndex);
                return;
            }

            // Otherwise → destroy (with confirmation in future; for now, direct)
            service.RequestDestroyItem(slotIndex);
        }

        public void OnSlotHoverEnter(int slotIndex, RectTransform slotRect)
        {
            var service = ClientInventoryService.Instance;
            if (service == null) return;

            var slot = service.InventorySlots[slotIndex];
            if (slot.IsEmpty) return;

            var def = GameDatabases.Instance.itemDatabase != null ? GameDatabases.Instance.itemDatabase.GetItem(slot.ItemId) : null;
            if (def == null) return;

            ItemTooltip.Instance?.Show(def, slotRect);
        }

        public void OnSlotHoverExit()
        {
            ItemTooltip.Instance?.Hide();
        }
    }

    /// <summary>
    /// UI component for a single inventory slot. Shows icon, stack count, handles clicks.
    /// </summary>
    public class InventorySlotUI : MonoBehaviour
    {
        private Image iconImage;
        private Text stackText;
        private Image borderImage;
        private int slotIndex;
        private InventoryPanel panel;

        public void Initialize(int index, InventoryPanel parentPanel)
        {
            slotIndex = index;
            panel = parentPanel;

            iconImage = transform.Find("Icon")?.GetComponent<Image>();
            stackText = transform.Find("StackCount")?.GetComponent<Text>();
            borderImage = GetComponent<Image>();
        }

        public void SetEmpty()
        {
            if (iconImage != null) { iconImage.enabled = false; iconImage.sprite = null; }
            if (stackText != null) stackText.text = "";
            if (borderImage != null) borderImage.color = new Color(0.2f, 0.2f, 0.2f, 0.5f);
        }

        public void SetItem(ItemDefinition def, int stackCount)
        {
            if (def == null) { SetEmpty(); return; }

            if (iconImage != null)
            {
                iconImage.sprite = def.icon;
                iconImage.enabled = def.icon != null;
            }

            if (stackText != null)
                stackText.text = stackCount > 1 ? stackCount.ToString() : "";

            if (borderImage != null)
            {
                var c = RarityColors.GetColorRGBA(def.rarity);
                borderImage.color = new Color(c.r, c.g, c.b, c.a);
            }
        }

        public void OnPointerClick()
        {
            // Right-click handled by panel
            if (Input.GetMouseButtonUp(1))
                panel?.OnSlotRightClicked(slotIndex);
        }

        public void OnPointerEnter()
        {
            panel?.OnSlotHoverEnter(slotIndex, GetComponent<RectTransform>());
        }

        public void OnPointerExit()
        {
            panel?.OnSlotHoverExit();
        }
    }
}

using Empire2.Client.Services;
using Empire2.Client.UI.Core;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Messages;
using Empire2.Shared.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI.Panels
{
    /// <summary>
    /// Loot window displayed when clicking a mob corpse.
    /// Shows items from LootWindowMessage, click to loot, "Loot All" button.
    /// Closes when empty or corpse despawns.
    /// </summary>
    public class LootWindowPanel : UIPanel
    {
        [Header("Loot Window")]
        [SerializeField] private Transform itemListContainer;
        [SerializeField] private GameObject lootItemPrefab;
        [SerializeField] private Button lootAllButton;

        private uint currentCorpseNetId;
        private LootWindowItem[] currentItems;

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
            {
                service.OnLootWindowOpened += OnLootWindowOpened;
                service.OnLootResult += OnLootResult;
            }

            if (lootAllButton != null)
                lootAllButton.onClick.AddListener(OnLootAllClicked);
        }

        protected override void OnDestroy()
        {
            var service = ClientInventoryService.Instance;
            if (service != null)
            {
                service.OnLootWindowOpened -= OnLootWindowOpened;
                service.OnLootResult -= OnLootResult;
            }

            base.OnDestroy();
        }

        private void OnLootWindowOpened(uint corpseNetId, LootWindowItem[] items)
        {
            currentCorpseNetId = corpseNetId;
            currentItems = items;
            gameObject.SetActive(true);
            RefreshItemList();
        }

        private void OnLootResult(bool success, string message)
        {
            if (success)
            {
                // Re-request loot window to refresh (server will send updated list)
                var service = ClientInventoryService.Instance;
                service?.RequestLootWindow(currentCorpseNetId);
            }

            if (!string.IsNullOrEmpty(message))
                Debug.Log($"[LootWindow] {message}");
        }

        private void RefreshItemList()
        {
            // Clear existing items
            if (itemListContainer != null)
            {
                for (int i = itemListContainer.childCount - 1; i >= 0; i--)
                    Destroy(itemListContainer.GetChild(i).gameObject);
            }

            if (currentItems == null || currentItems.Length == 0)
            {
                gameObject.SetActive(false);
                return;
            }

            if (itemListContainer == null || lootItemPrefab == null) return;

            foreach (var item in currentItems)
            {
                var itemObj = Instantiate(lootItemPrefab, itemListContainer);
                var def = GameDatabases.Instance.itemDatabase != null ? GameDatabases.Instance.itemDatabase.GetItem(item.itemId) : null;
                string name = def != null ? def.itemName : $"Item #{item.itemId}";
                var rarity = def != null ? def.rarity : ItemRarity.Common;

                var nameText = itemObj.GetComponentInChildren<Text>();
                if (nameText != null)
                {
                    nameText.text = item.count > 1 ? $"{name} x{item.count}" : name;
                    var c = RarityColors.GetColorRGBA(rarity);
                    nameText.color = new Color(c.r, c.g, c.b, c.a);
                }

                var icon = itemObj.transform.Find("Icon")?.GetComponent<Image>();
                if (icon != null && def != null && def.icon != null)
                {
                    icon.sprite = def.icon;
                    icon.enabled = true;
                }

                // Click to loot
                int capturedIndex = item.index;
                var button = itemObj.GetComponent<Button>();
                if (button == null) button = itemObj.AddComponent<Button>();
                button.onClick.AddListener(() => OnLootItemClicked(capturedIndex));
            }
        }

        private void OnLootItemClicked(int lootIndex)
        {
            var service = ClientInventoryService.Instance;
            service?.RequestLootItem(currentCorpseNetId, lootIndex);
        }

        private void OnLootAllClicked()
        {
            if (currentItems == null) return;
            var service = ClientInventoryService.Instance;
            if (service == null) return;

            foreach (var item in currentItems)
                service.RequestLootItem(currentCorpseNetId, item.index);
        }

        public void CloseLootWindow()
        {
            currentCorpseNetId = 0;
            currentItems = null;
            gameObject.SetActive(false);
        }
    }
}

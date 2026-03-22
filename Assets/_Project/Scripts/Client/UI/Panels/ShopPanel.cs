using Empire2.Client.UI.Core;
using Empire2.NetworkBehaviours;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using Empire2.Shared.Messages;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI.Panels
{
    /// <summary>
    /// Shop window UI. Opens when player interacts with a vendor NPC.
    /// Shows vendor inventory with prices, player gold, buy/sell buttons.
    /// No Mirror import — communicates through service layer and events.
    /// </summary>
    public class ShopPanel : UIPanel
    {
        [Header("Shop UI")]
        [SerializeField] private Transform itemListContainer;
        [SerializeField] private Text goldText;
        [SerializeField] private Text shopNameText;

        private ShopItemInfo[] currentItems;
        private uint currentVendorNetId;
        private PlayerCharacter localPlayer;

        protected override void Awake()
        {
            base.Awake();
            EventBus.Subscribe<LocalPlayerSpawnedEvent>(OnLocalPlayerSpawned);
            gameObject.SetActive(false);
        }

        protected override void OnDestroy()
        {
            EventBus.Unsubscribe<LocalPlayerSpawnedEvent>(OnLocalPlayerSpawned);
            base.OnDestroy();
        }

        private void OnLocalPlayerSpawned(LocalPlayerSpawnedEvent evt)
        {
            if (evt.PlayerObject != null)
                localPlayer = evt.PlayerObject.GetComponent<PlayerCharacter>();
        }

        private void Update()
        {
            if (!gameObject.activeSelf || localPlayer == null) return;
            if (goldText != null)
                goldText.text = $"Gold: {localPlayer.gold}";
        }

        // ── Public API (called by ClientShopService) ─────────────

        public void OpenShop(uint vendorNetId, ShopItemInfo[] items, string shopName)
        {
            currentVendorNetId = vendorNetId;
            currentItems = items;
            gameObject.SetActive(true);

            if (shopNameText != null)
                shopNameText.text = shopName ?? "Merchant";

            PopulateItems();
        }

        public void CloseShop()
        {
            gameObject.SetActive(false);
            currentItems = null;
            currentVendorNetId = 0;
        }

        public void OnTransactionResult(ShopResultMessage msg)
        {
            if (!msg.success)
                EventBus.Publish(new SystemMessageEvent(msg.message, ChatChannel.System));
        }

        // ── UI Building ──────────────────────────────────────────

        private void PopulateItems()
        {
            if (itemListContainer == null || currentItems == null) return;

            // Clear existing entries
            foreach (Transform child in itemListContainer)
                Destroy(child.gameObject);

            for (int i = 0; i < currentItems.Length; i++)
            {
                var info = currentItems[i];
                if (info.itemId < 0) continue;

                var itemDef = GameDatabases.Instance.itemDatabase != null ? GameDatabases.Instance.itemDatabase.GetItem(info.itemId) : null;
                string itemName = itemDef != null ? itemDef.itemName : $"Item #{info.itemId}";

                CreateShopEntry(i, itemName, info.price);
            }
        }

        private void CreateShopEntry(int index, string itemName, int price)
        {
            var entry = new GameObject($"ShopEntry_{index}");
            entry.transform.SetParent(itemListContainer, false);
            var rect = entry.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(0f, 30f);

            var layout = entry.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 5f;
            layout.childForceExpandWidth = true;

            // Item name
            var nameObj = new GameObject("Name");
            nameObj.transform.SetParent(entry.transform, false);
            var nameText = nameObj.AddComponent<Text>();
            nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            nameText.fontSize = 12;
            nameText.color = Color.white;
            nameText.text = itemName;

            // Price
            var priceObj = new GameObject("Price");
            priceObj.transform.SetParent(entry.transform, false);
            var priceText = priceObj.AddComponent<Text>();
            priceText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            priceText.fontSize = 12;
            priceText.color = new Color(1f, 0.85f, 0f); // Gold color
            priceText.text = $"{price}g";
            var priceLayout = priceObj.AddComponent<LayoutElement>();
            priceLayout.preferredWidth = 60f;

            // Buy button
            var btnObj = new GameObject("Buy");
            btnObj.transform.SetParent(entry.transform, false);
            btnObj.AddComponent<Image>().color = new Color(0.2f, 0.5f, 0.2f);
            var btn = btnObj.AddComponent<Button>();
            var btnLayout = btnObj.AddComponent<LayoutElement>();
            btnLayout.preferredWidth = 50f;

            var btnTextObj = new GameObject("Text");
            btnTextObj.transform.SetParent(btnObj.transform, false);
            var btnRect = btnTextObj.AddComponent<RectTransform>();
            btnRect.anchorMin = Vector2.zero;
            btnRect.anchorMax = Vector2.one;
            btnRect.offsetMin = Vector2.zero;
            btnRect.offsetMax = Vector2.zero;
            var btnText = btnTextObj.AddComponent<Text>();
            btnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            btnText.fontSize = 11;
            btnText.color = Color.white;
            btnText.text = "Buy";
            btnText.alignment = TextAnchor.MiddleCenter;

            int capturedIndex = index;
            btn.onClick.AddListener(() => OnBuyClicked(capturedIndex));
        }

        private void OnBuyClicked(int shopIndex)
        {
            // Find vendor and send buy command through it
            if (Mirror.NetworkClient.spawned.TryGetValue(currentVendorNetId, out var vendorIdentity))
            {
                var vendor = vendorIdentity.GetComponent<NpcVendor>();
                vendor?.CmdBuyItem(shopIndex);
            }
        }
    }
}

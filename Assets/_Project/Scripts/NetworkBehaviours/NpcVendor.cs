using Mirror;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Messages;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Non-combat vendor NPC. Players target and interact to open a shop.
    /// Server-authoritative: all buy/sell transactions validated server-side.
    /// Data-driven: shop inventory comes from ShopDefinition ScriptableObject.
    /// </summary>
    public class NpcVendor : NetworkBehaviour
    {
        [Header("Vendor Config")]
        [SerializeField] private ShopDefinition shopDefinition;
        [SerializeField] private ItemDatabase itemDatabase;
        [SerializeField] private float interactionRange = 10f;

        [SyncVar] public string vendorName;

        [Server]
        public void Initialize(string name, ShopDefinition shop)
        {
            vendorName = name;
            shopDefinition = shop;
        }

        // ── Buy / Sell Commands ──────────────────────────────────

        [Command(requiresAuthority = false)]
        public void CmdOpenShop(NetworkConnectionToClient sender = null)
        {
            if (sender?.identity == null) return;
            if (!IsInRange(sender.identity.transform)) return;
            if (shopDefinition == null || shopDefinition.inventory == null) return;

            var items = new ShopItemInfo[shopDefinition.inventory.Length];
            for (int i = 0; i < shopDefinition.inventory.Length; i++)
            {
                var entry = shopDefinition.inventory[i];
                items[i] = new ShopItemInfo
                {
                    itemId = entry.item != null ? entry.item.itemId : -1,
                    price = shopDefinition.GetPrice(i)
                };
            }

            sender.Send(new ShopOpenMessage { vendorNetId = netId, items = items });
        }

        [Command(requiresAuthority = false)]
        public void CmdBuyItem(int shopIndex, NetworkConnectionToClient sender = null)
        {
            if (sender?.identity == null) return;
            if (!IsInRange(sender.identity.transform)) return;
            if (shopDefinition == null || shopIndex < 0 || shopIndex >= shopDefinition.inventory.Length) return;

            var entry = shopDefinition.inventory[shopIndex];
            if (entry.item == null) return;

            int price = shopDefinition.GetPrice(shopIndex);
            var pc = sender.identity.GetComponent<PlayerCharacter>();
            var inventory = sender.identity.GetComponent<PlayerInventory>();
            if (pc == null || inventory == null) return;

            if (pc.gold < price)
            {
                sender.Send(new ShopResultMessage { success = false, message = "Not enough gold.", newGold = pc.gold });
                return;
            }

            if (!inventory.AddItem(entry.item.itemId, 1))
            {
                sender.Send(new ShopResultMessage { success = false, message = "Inventory full.", newGold = pc.gold });
                return;
            }

            pc.gold -= price;
            sender.Send(new ShopResultMessage { success = true, message = $"Purchased {entry.item.itemName}.", newGold = pc.gold });
        }

        [Command(requiresAuthority = false)]
        public void CmdSellItem(int inventorySlotIndex, NetworkConnectionToClient sender = null)
        {
            if (sender?.identity == null) return;
            if (!IsInRange(sender.identity.transform)) return;
            if (itemDatabase == null) return;

            var pc = sender.identity.GetComponent<PlayerCharacter>();
            var inventory = sender.identity.GetComponent<PlayerInventory>();
            if (pc == null || inventory == null) return;

            var slot = inventory.GetSlot(inventorySlotIndex);
            if (slot.IsEmpty) return;

            var itemDef = itemDatabase.GetItem(slot.ItemId);
            if (itemDef == null || !itemDef.IsSellable)
            {
                sender.Send(new ShopResultMessage { success = false, message = "Cannot sell this item.", newGold = pc.gold });
                return;
            }

            int sellPrice = itemDef.GetSellPrice();
            inventory.RemoveItem(inventorySlotIndex, 1);
            pc.gold += sellPrice;

            sender.Send(new ShopResultMessage { success = true, message = $"Sold {itemDef.itemName} for {sellPrice} gold.", newGold = pc.gold });
        }

        // ── Helpers ──────────────────────────────────────────────

        private bool IsInRange(Transform playerTransform)
        {
            return Vector3.Distance(transform.position, playerTransform.position) <= interactionRange;
        }

        // ── Client Visuals ───────────────────────────────────────

        public override void OnStartClient()
        {
            base.OnStartClient();
            CreateNameplate();
        }

        private void CreateNameplate()
        {
            var canvasObj = new GameObject("VendorNameplate");
            canvasObj.transform.SetParent(transform);
            canvasObj.transform.localPosition = new Vector3(0f, 2.5f, 0f);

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
            text.fontSize = 14;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(0.2f, 0.8f, 0.2f); // Green = friendly vendor
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.text = string.IsNullOrEmpty(vendorName) ? "Merchant" : vendorName;

            var outline = textObj.AddComponent<UnityEngine.UI.Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(1, -1);
        }

        private void Update()
        {
            // Billboard nameplate
            if (isClient)
            {
                var nameplate = transform.Find("VendorNameplate");
                if (nameplate != null && Camera.main != null)
                    nameplate.rotation = Camera.main.transform.rotation;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI.Core
{
    /// <summary>
    /// A right-click dropdown context menu. Supports regular items and toggleable (checkbox) items.
    /// Call Show() to display, automatically closes when an item is clicked or the user clicks elsewhere.
    /// </summary>
    public class UIContextMenu : MonoBehaviour
    {
        private static UIContextMenu activeMenu;

        private RectTransform rectTransform;
        private Transform itemContainer;
        private readonly List<GameObject> items = new();

        private const float ItemHeight = 24f;
        private const float ItemPadding = 2f;
        private const float MenuPadding = 4f;
        private const float MenuWidth = 200f;
        private const float SubmenuIndent = 12f;

        public static UIContextMenu Create(Transform canvasTransform)
        {
            // Close any existing menu
            if (activeMenu != null)
                activeMenu.Close();

            var obj = new GameObject("ContextMenu");
            obj.transform.SetParent(canvasTransform, false);

            var menu = obj.AddComponent<UIContextMenu>();
            activeMenu = menu;
            return menu;
        }

        private void Awake()
        {
            rectTransform = gameObject.AddComponent<RectTransform>();
            rectTransform.pivot = new Vector2(0f, 1f);
            rectTransform.anchorMin = new Vector2(0f, 0f);
            rectTransform.anchorMax = new Vector2(0f, 0f);

            // Background
            var bg = gameObject.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.08f, 0.15f, 0.95f);

            // Outline
            var outline = gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.3f, 0.3f, 0.5f, 0.8f);
            outline.effectDistance = new Vector2(1f, 1f);

            // Container for items
            var container = new GameObject("Items");
            container.transform.SetParent(transform, false);
            var cRect = container.AddComponent<RectTransform>();
            cRect.anchorMin = Vector2.zero;
            cRect.anchorMax = Vector2.one;
            cRect.offsetMin = new Vector2(MenuPadding, MenuPadding);
            cRect.offsetMax = new Vector2(-MenuPadding, -MenuPadding);
            itemContainer = container.transform;
        }

        private void Update()
        {
            // Close on click outside or Escape
            if (UnityEngine.Input.GetMouseButtonDown(0) || UnityEngine.Input.GetMouseButtonDown(1))
            {
                var mousePos = UnityEngine.Input.mousePosition;
                var localPoint = Vector2.zero;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    rectTransform, mousePos, null, out localPoint);

                if (!rectTransform.rect.Contains(localPoint))
                    Close();
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape))
                Close();
        }

        // ── Building the menu ───────────────────────────────────

        public void AddItem(string label, Action onClick)
        {
            var item = CreateItemBase(label);
            var btn = item.AddComponent<Button>();
            btn.transition = Selectable.Transition.ColorTint;
            var colors = btn.colors;
            colors.normalColor = Color.clear;
            colors.highlightedColor = new Color(0.2f, 0.2f, 0.4f, 0.8f);
            colors.pressedColor = new Color(0.3f, 0.3f, 0.5f, 0.8f);
            btn.colors = colors;
            btn.onClick.AddListener(() =>
            {
                onClick?.Invoke();
                Close();
            });

            items.Add(item);
        }

        public void AddToggle(string label, bool isOn, Action<bool> onToggled)
        {
            var item = CreateItemBase("");
            var btn = item.AddComponent<Button>();
            btn.transition = Selectable.Transition.ColorTint;
            var colors = btn.colors;
            colors.normalColor = Color.clear;
            colors.highlightedColor = new Color(0.2f, 0.2f, 0.4f, 0.8f);
            colors.pressedColor = new Color(0.3f, 0.3f, 0.5f, 0.8f);
            btn.colors = colors;

            // Checkbox indicator
            var checkText = item.GetComponentInChildren<Text>();
            checkText.text = (isOn ? "\u2611 " : "\u2610 ") + label;

            bool currentState = isOn;
            btn.onClick.AddListener(() =>
            {
                currentState = !currentState;
                checkText.text = (currentState ? "\u2611 " : "\u2610 ") + label;
                onToggled?.Invoke(currentState);
            });

            items.Add(item);
        }

        public void AddSeparator()
        {
            var sep = new GameObject("Separator");
            sep.transform.SetParent(itemContainer, false);
            var rect = sep.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(MenuWidth - MenuPadding * 2, 1f);
            sep.AddComponent<Image>().color = new Color(0.3f, 0.3f, 0.5f, 0.5f);
            items.Add(sep);
        }

        public void AddHeader(string label)
        {
            var item = CreateItemBase(label);
            var text = item.GetComponentInChildren<Text>();
            text.fontStyle = FontStyle.Bold;
            text.color = new Color(0.7f, 0.7f, 0.9f);
            text.fontSize = 11;
            items.Add(item);
        }

        // ── Show / position ─────────────────────────────────────

        public void Show(Vector2 screenPosition)
        {
            // Layout items vertically
            float y = 0f;
            foreach (var item in items)
            {
                var rect = item.GetComponent<RectTransform>();
                var height = rect.sizeDelta.y > 0 ? rect.sizeDelta.y : ItemHeight;
                rect.anchorMin = new Vector2(0f, 1f);
                rect.anchorMax = new Vector2(1f, 1f);
                rect.pivot = new Vector2(0f, 1f);
                rect.anchoredPosition = new Vector2(0f, -y);
                rect.sizeDelta = new Vector2(0f, height);
                y += height + ItemPadding;
            }

            float totalHeight = y + MenuPadding * 2;
            rectTransform.sizeDelta = new Vector2(MenuWidth, totalHeight);

            // Position at mouse, clamped to screen
            rectTransform.anchoredPosition = screenPosition;

            // Clamp so menu stays on screen
            var canvas = GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                var canvasRect = canvas.GetComponent<RectTransform>();
                var pos = rectTransform.anchoredPosition;
                if (pos.x + MenuWidth > canvasRect.rect.width)
                    pos.x = canvasRect.rect.width - MenuWidth;
                if (pos.y - totalHeight < 0)
                    pos.y = totalHeight;
                rectTransform.anchoredPosition = pos;
            }

            // Bring to front
            transform.SetAsLastSibling();
            gameObject.SetActive(true);
        }

        public void Close()
        {
            if (activeMenu == this)
                activeMenu = null;
            Destroy(gameObject);
        }

        // ── Helpers ─────────────────────────────────────────────

        private GameObject CreateItemBase(string label)
        {
            var item = new GameObject("Item");
            item.transform.SetParent(itemContainer, false);
            var rect = item.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(MenuWidth - MenuPadding * 2, ItemHeight);

            // Item background (for button raycast)
            item.AddComponent<Image>().color = Color.clear;

            // Label
            var textObj = new GameObject("Label");
            textObj.transform.SetParent(item.transform, false);
            var tRect = textObj.AddComponent<RectTransform>();
            tRect.anchorMin = Vector2.zero;
            tRect.anchorMax = Vector2.one;
            tRect.offsetMin = new Vector2(8f, 0f);
            tRect.offsetMax = new Vector2(-4f, 0f);
            var text = textObj.AddComponent<Text>();
            text.text = label;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 12;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleLeft;

            return item;
        }
    }
}

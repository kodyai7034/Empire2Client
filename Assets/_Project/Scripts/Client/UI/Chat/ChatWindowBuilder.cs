using Empire2.Client.UI.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Empire2.Client.UI.Chat
{
    /// <summary>
    /// Builds a ChatWindowPanel at runtime from code (no prefab needed).
    /// Used by ChatWindowManager to spawn windows at runtime when no prefab is assigned.
    /// </summary>
    public static class ChatWindowBuilder
    {
        public static ChatWindowPanel CreateChatWindow(Transform parent, string id, string title,
            Vector2 position, Vector2 size)
        {
            // Panel root
            var obj = new GameObject(title);
            obj.transform.SetParent(parent, false);
            var rect = obj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(0f, 0f);
            rect.pivot = new Vector2(0f, 0f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            obj.AddComponent<Image>().color = new Color(0.05f, 0.05f, 0.1f, 0.85f);

            var chatComp = obj.AddComponent<ChatWindowPanel>();

            // Title bar
            var titleBar = new GameObject("Title Bar");
            titleBar.transform.SetParent(obj.transform, false);
            var tbRect = titleBar.AddComponent<RectTransform>();
            tbRect.anchorMin = new Vector2(0f, 1f);
            tbRect.anchorMax = new Vector2(1f, 1f);
            tbRect.pivot = new Vector2(0.5f, 1f);
            tbRect.offsetMin = new Vector2(0f, -24f);
            tbRect.offsetMax = Vector2.zero;
            titleBar.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.2f, 0.95f);
            titleBar.AddComponent<UIDragHandle>();

            // Title text
            var titleText = new GameObject("Title Text");
            titleText.transform.SetParent(titleBar.transform, false);
            var ttRect = titleText.AddComponent<RectTransform>();
            ttRect.anchorMin = Vector2.zero;
            ttRect.anchorMax = Vector2.one;
            ttRect.offsetMin = new Vector2(6f, 0f);
            ttRect.offsetMax = new Vector2(-6f, 0f);
            var txt = titleText.AddComponent<Text>();
            txt.text = title;
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.fontSize = 12;
            txt.fontStyle = FontStyle.Bold;
            txt.color = new Color(0.8f, 0.8f, 1f);
            txt.alignment = TextAnchor.MiddleLeft;

            // Content area
            var content = new GameObject("Content");
            content.transform.SetParent(obj.transform, false);
            var cRect = content.AddComponent<RectTransform>();
            cRect.anchorMin = Vector2.zero;
            cRect.anchorMax = Vector2.one;
            cRect.offsetMin = Vector2.zero;
            cRect.offsetMax = new Vector2(0f, -24f);

            // Scroll view
            var scrollObj = new GameObject("Scroll View");
            scrollObj.transform.SetParent(content.transform, false);
            var sRect = scrollObj.AddComponent<RectTransform>();
            sRect.anchorMin = Vector2.zero;
            sRect.anchorMax = Vector2.one;
            sRect.offsetMin = new Vector2(2f, 28f);
            sRect.offsetMax = new Vector2(-2f, -2f);
            var scrollView = scrollObj.AddComponent<ScrollRect>();
            scrollView.horizontal = false;

            // Viewport — RectMask2D for reliable rect clipping (no stencil needed)
            var viewport = new GameObject("Viewport");
            viewport.transform.SetParent(scrollObj.transform, false);
            var vpRect = viewport.AddComponent<RectTransform>();
            vpRect.anchorMin = Vector2.zero;
            vpRect.anchorMax = Vector2.one;
            vpRect.offsetMin = Vector2.zero;
            vpRect.offsetMax = Vector2.zero;
            viewport.AddComponent<RectMask2D>();
            scrollView.viewport = vpRect;

            // Chat text — content of ScrollRect, grows vertically via ContentSizeFitter
            var chatTextObj = new GameObject("Chat Text");
            chatTextObj.transform.SetParent(viewport.transform, false);
            var ctRect = chatTextObj.AddComponent<RectTransform>();
            // Stretch horizontally, anchor to top — height driven by ContentSizeFitter
            ctRect.anchorMin = new Vector2(0f, 1f);
            ctRect.anchorMax = new Vector2(1f, 1f);
            ctRect.pivot = new Vector2(0f, 1f);
            ctRect.sizeDelta = new Vector2(0f, 0f);
            ctRect.anchoredPosition = Vector2.zero;
            scrollView.content = ctRect;
            var chatTxt = chatTextObj.AddComponent<Text>();
            chatTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            chatTxt.fontSize = 12;
            chatTxt.color = Color.white;
            chatTxt.alignment = TextAnchor.UpperLeft;
            chatTxt.horizontalOverflow = HorizontalWrapMode.Wrap;
            chatTxt.verticalOverflow = VerticalWrapMode.Overflow;
            chatTxt.supportRichText = true;
            var fitter = chatTextObj.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Input field
            var inputBg = new GameObject("Input BG");
            inputBg.transform.SetParent(content.transform, false);
            var ibRect = inputBg.AddComponent<RectTransform>();
            ibRect.anchorMin = new Vector2(0f, 0f);
            ibRect.anchorMax = new Vector2(1f, 0f);
            ibRect.pivot = new Vector2(0f, 0f);
            ibRect.offsetMin = new Vector2(2f, 2f);
            ibRect.offsetMax = new Vector2(-2f, 26f);
            inputBg.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.1f, 0.9f);

            var inputObj = new GameObject("Input Text");
            inputObj.transform.SetParent(inputBg.transform, false);
            var iRect = inputObj.AddComponent<RectTransform>();
            iRect.anchorMin = Vector2.zero;
            iRect.anchorMax = Vector2.one;
            iRect.offsetMin = new Vector2(4f, 2f);
            iRect.offsetMax = new Vector2(-4f, -2f);
            var inputText = inputObj.AddComponent<Text>();
            inputText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            inputText.fontSize = 12;
            inputText.color = Color.white;
            inputText.supportRichText = false;
            var inputField = inputObj.AddComponent<InputField>();
            inputField.textComponent = inputText;

            // Resize handle
            var handle = new GameObject("Resize Handle");
            handle.transform.SetParent(obj.transform, false);
            var hRect = handle.AddComponent<RectTransform>();
            hRect.anchorMin = new Vector2(1f, 0f);
            hRect.anchorMax = new Vector2(1f, 0f);
            hRect.pivot = new Vector2(1f, 0f);
            hRect.sizeDelta = new Vector2(16f, 16f);
            hRect.anchoredPosition = Vector2.zero;
            handle.AddComponent<Image>().color = new Color(0.3f, 0.3f, 0.5f, 0.8f);
            handle.AddComponent<UIResizeHandle>();

            // Wire serialized fields via reflection (runtime)
            SetPrivateField(chatComp, "chatText", chatTxt);
            SetPrivateField(chatComp, "inputField", inputField);
            SetPrivateField(chatComp, "scrollRect", scrollView);
            SetPrivateField(chatComp, "panelId", id);
            SetPrivateField(chatComp, "panelTitle", title);

            return chatComp;
        }

        private static void SetPrivateField(object obj, string fieldName, object value)
        {
            var type = obj.GetType();
            while (type != null)
            {
                var field = type.GetField(fieldName,
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance);
                if (field != null)
                {
                    field.SetValue(obj, value);
                    return;
                }
                type = type.BaseType;
            }
        }
    }
}

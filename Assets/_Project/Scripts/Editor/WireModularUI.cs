using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using Empire2.Client.UI.Core;
using Empire2.Client.UI.Chat;
using Empire2.Client.UI.Panels;
using Empire2.Shared.Data;

public static class WireModularUI
{
    [MenuItem("Empire2/Wire Modular UI")]
    public static void Setup()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/World.unity");

        // ── Remove old UI ───────────────────────────────────────
        RemoveOldUI(scene);

        // ── Find or create EventSystem ──────────────────────────
        if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        // ── Create UI Canvas (single canvas for all panels) ────
        var canvasObj = new GameObject("UI Canvas");
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        var scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        // ── UIManager ───────────────────────────────────────────
        canvasObj.AddComponent<UIManager>();

        // ── ChatWindowManager (UI-layer window spawning) ────────
        canvasObj.AddComponent<ChatWindowManager>();

        // ── HUD Panel ───────────────────────────────────────────
        CreateHUDPanel(canvasObj.transform);

        // ── Main Chat Window ────────────────────────────────────
        CreateChatWindow(canvasObj.transform, "chat_main", "Chat",
            new Vector2(10f, 30f), new Vector2(450f, 220f),
            new ChatChannel[] {
                ChatChannel.Say, ChatChannel.Shout, ChatChannel.OOC,
                ChatChannel.Group, ChatChannel.Guild, ChatChannel.Tell,
                ChatChannel.System
            });

        // ── Combat Log Window ───────────────────────────────────
        CreateChatWindow(canvasObj.transform, "chat_combat", "Combat Log",
            new Vector2(10f, 260f), new Vector2(350f, 180f),
            new ChatChannel[] {
                ChatChannel.MyHits, ChatChannel.MyMisses,
                ChatChannel.IncomingHits, ChatChannel.IncomingMisses,
                ChatChannel.OtherHits, ChatChannel.OtherMisses,
                ChatChannel.Loot, ChatChannel.System
            });

        // ── Target Panel (hidden by default) ────────────────────
        CreateTargetPanel(canvasObj.transform);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[WireModularUI] Modular UI wired into World scene.");
    }

    static void RemoveOldUI(UnityEngine.SceneManagement.Scene scene)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            // Remove old HUD Canvas
            if (root.name == "HUD Canvas")
            {
                Object.DestroyImmediate(root);
                Debug.Log("[WireModularUI] Removed old HUD Canvas.");
                continue;
            }
            // Remove old Chat Canvas
            if (root.name == "Chat Canvas")
            {
                Object.DestroyImmediate(root);
                Debug.Log("[WireModularUI] Removed old Chat Canvas.");
                continue;
            }
            // Remove any legacy HUD/ChatUI components if they exist
            foreach (var comp in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (comp != null && comp.GetType().Name == "HUD")
                    Object.DestroyImmediate(comp);
            }
        }
    }

    // ── HUD Panel ───────────────────────────────────────────────

    static void CreateHUDPanel(Transform parent)
    {
        // Panel root
        var panel = CreatePanelRoot(parent, "HUD Panel", "hud",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(10f, -10f), new Vector2(240f, 170f));

        var hudComp = panel.AddComponent<HUDPanel>();

        // Title bar (drag handle)
        var titleBar = CreateTitleBar(panel.transform, "Player HUD");

        // Content area
        var content = CreateContentArea(panel.transform, 24f);

        // HP Bar
        var hpSlider = CreateResourceBar(content.transform, "HP Bar",
            new Vector2(5f, -5f), new Color(0.8f, 0.1f, 0.1f),
            new Color(0.2f, 0f, 0f, 0.8f));

        // Mana Bar
        var manaSlider = CreateResourceBar(content.transform, "Mana Bar",
            new Vector2(5f, -40f), new Color(0.1f, 0.2f, 0.9f),
            new Color(0f, 0f, 0.2f, 0.8f));

        // Endurance Bar
        var endSlider = CreateResourceBar(content.transform, "End Bar",
            new Vector2(5f, -75f), new Color(0.9f, 0.8f, 0.1f),
            new Color(0.1f, 0.1f, 0f, 0.8f));

        // Name text
        var nameText = CreateText(content.transform, "Name Text", "PlayerName",
            new Vector2(5f, -110f), new Vector2(220f, 20f), 13);

        // Level text
        var levelText = CreateText(content.transform, "Level Text", "Level 1",
            new Vector2(5f, -130f), new Vector2(220f, 20f), 13);

        // Wire references via SerializedObject
        var so = new SerializedObject(hudComp);
        so.FindProperty("hpBar").objectReferenceValue = hpSlider.GetComponent<Slider>();
        so.FindProperty("manaBar").objectReferenceValue = manaSlider.GetComponent<Slider>();
        so.FindProperty("enduranceBar").objectReferenceValue = endSlider.GetComponent<Slider>();
        so.FindProperty("nameText").objectReferenceValue = nameText.GetComponent<Text>();
        so.FindProperty("levelText").objectReferenceValue = levelText.GetComponent<Text>();

        // Wire HP/Mana/End text labels
        var hpText = hpSlider.transform.Find("Label");
        var manaText = manaSlider.transform.Find("Label");
        var endText = endSlider.transform.Find("Label");
        if (hpText != null) so.FindProperty("hpText").objectReferenceValue = hpText.GetComponent<Text>();
        if (manaText != null) so.FindProperty("manaText").objectReferenceValue = manaText.GetComponent<Text>();
        if (endText != null) so.FindProperty("enduranceText").objectReferenceValue = endText.GetComponent<Text>();

        so.ApplyModifiedPropertiesWithoutUndo();

        // Resize handle
        CreateResizeHandle(panel.transform);
    }

    // ── Chat Window ─────────────────────────────────────────────

    static void CreateChatWindow(Transform parent, string id, string title,
        Vector2 position, Vector2 size, ChatChannel[] channels)
    {
        var panel = CreatePanelRoot(parent, title, id,
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f),
            position, size);

        var chatComp = panel.AddComponent<ChatWindowPanel>();

        // Title bar
        CreateTitleBar(panel.transform, title);

        // Content area
        var content = CreateContentArea(panel.transform, 24f);

        // Scroll view for chat text
        var scrollObj = new GameObject("Scroll View");
        scrollObj.transform.SetParent(content.transform, false);
        var scrollRect = scrollObj.AddComponent<RectTransform>();
        scrollRect.anchorMin = Vector2.zero;
        scrollRect.anchorMax = Vector2.one;
        scrollRect.offsetMin = new Vector2(2f, 28f); // Leave room for input at bottom
        scrollRect.offsetMax = new Vector2(-2f, -2f);

        var scrollView = scrollObj.AddComponent<ScrollRect>();
        scrollView.horizontal = false;

        // Viewport
        var viewport = new GameObject("Viewport");
        viewport.transform.SetParent(scrollObj.transform, false);
        var vpRect = viewport.AddComponent<RectTransform>();
        vpRect.anchorMin = Vector2.zero;
        vpRect.anchorMax = Vector2.one;
        vpRect.offsetMin = Vector2.zero;
        vpRect.offsetMax = Vector2.zero;
        viewport.AddComponent<Image>().color = Color.clear;
        viewport.AddComponent<Mask>().showMaskGraphic = false;
        scrollView.viewport = vpRect;

        // Content container
        var textContent = new GameObject("Content");
        textContent.transform.SetParent(viewport.transform, false);
        var tcRect = textContent.AddComponent<RectTransform>();
        tcRect.anchorMin = new Vector2(0f, 0f);
        tcRect.anchorMax = new Vector2(1f, 0f);
        tcRect.pivot = new Vector2(0f, 0f);
        tcRect.offsetMin = Vector2.zero;
        tcRect.offsetMax = new Vector2(0f, 0f);
        var csf = textContent.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scrollView.content = tcRect;

        // Chat text
        var chatText = new GameObject("Chat Text");
        chatText.transform.SetParent(textContent.transform, false);
        var ctRect = chatText.AddComponent<RectTransform>();
        ctRect.anchorMin = Vector2.zero;
        ctRect.anchorMax = new Vector2(1f, 1f);
        ctRect.offsetMin = new Vector2(4f, 0f);
        ctRect.offsetMax = new Vector2(-4f, 0f);
        var txt = chatText.AddComponent<Text>();
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 12;
        txt.color = Color.white;
        txt.alignment = TextAnchor.LowerLeft;
        txt.horizontalOverflow = HorizontalWrapMode.Wrap;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        txt.supportRichText = true;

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

        // Resize handle (bottom-right corner)
        CreateResizeHandle(panel.transform);

        // Wire references
        var so = new SerializedObject(chatComp);
        so.FindProperty("chatText").objectReferenceValue = txt;
        so.FindProperty("inputField").objectReferenceValue = inputField;
        so.FindProperty("scrollRect").objectReferenceValue = scrollView;

        // Set enabled channels
        var channelsProp = so.FindProperty("enabledChannels");
        channelsProp.ClearArray();
        for (int i = 0; i < channels.Length; i++)
        {
            channelsProp.InsertArrayElementAtIndex(i);
            channelsProp.GetArrayElementAtIndex(i).enumValueIndex = (int)channels[i];
        }

        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ── Target Panel ────────────────────────────────────────────

    static void CreateTargetPanel(Transform parent)
    {
        var panel = CreatePanelRoot(parent, "Target Panel", "target",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -10f), new Vector2(250f, 80f));

        var targetComp = panel.AddComponent<TargetPanel>();

        CreateTitleBar(panel.transform, "Target");

        var content = CreateContentArea(panel.transform, 24f);

        var nameTxt = CreateText(content.transform, "Target Name", "",
            new Vector2(5f, -5f), new Vector2(230f, 20f), 13);

        var levelTxt = CreateText(content.transform, "Target Level", "",
            new Vector2(5f, -25f), new Vector2(230f, 20f), 12);

        var hpBar = CreateResourceBar(content.transform, "Target HP",
            new Vector2(5f, -45f), new Color(0.8f, 0.1f, 0.1f),
            new Color(0.2f, 0f, 0f, 0.8f));

        var so = new SerializedObject(targetComp);
        so.FindProperty("targetName").objectReferenceValue = nameTxt.GetComponent<Text>();
        so.FindProperty("targetLevel").objectReferenceValue = levelTxt.GetComponent<Text>();
        so.FindProperty("targetHPBar").objectReferenceValue = hpBar.GetComponent<Slider>();
        so.ApplyModifiedPropertiesWithoutUndo();

        // Hidden by default
        panel.SetActive(false);
    }

    // ── Shared helpers ──────────────────────────────────────────

    static GameObject CreatePanelRoot(Transform parent, string name, string panelId,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 position, Vector2 size)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        // Panel background
        var bg = obj.AddComponent<Image>();
        bg.color = new Color(0.05f, 0.05f, 0.1f, 0.85f);

        return obj;
    }

    static GameObject CreateTitleBar(Transform parent, string title)
    {
        var bar = new GameObject("Title Bar");
        bar.transform.SetParent(parent, false);
        var rect = bar.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.offsetMin = new Vector2(0f, -24f);
        rect.offsetMax = Vector2.zero;

        var img = bar.AddComponent<Image>();
        img.color = new Color(0.1f, 0.1f, 0.2f, 0.95f);

        // Drag handle
        bar.AddComponent<UIDragHandle>();

        // Title text
        var txt = new GameObject("Title Text");
        txt.transform.SetParent(bar.transform, false);
        var tRect = txt.AddComponent<RectTransform>();
        tRect.anchorMin = Vector2.zero;
        tRect.anchorMax = Vector2.one;
        tRect.offsetMin = new Vector2(6f, 0f);
        tRect.offsetMax = new Vector2(-6f, 0f);
        var text = txt.AddComponent<Text>();
        text.text = title;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 12;
        text.fontStyle = FontStyle.Bold;
        text.color = new Color(0.8f, 0.8f, 1f);
        text.alignment = TextAnchor.MiddleLeft;

        return bar;
    }

    static GameObject CreateContentArea(Transform parent, float titleBarHeight)
    {
        var content = new GameObject("Content");
        content.transform.SetParent(parent, false);
        var rect = content.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = new Vector2(0f, -titleBarHeight);
        return content;
    }

    static GameObject CreateResizeHandle(Transform parent)
    {
        var handle = new GameObject("Resize Handle");
        handle.transform.SetParent(parent, false);
        var rect = handle.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(1f, 0f);
        rect.sizeDelta = new Vector2(16f, 16f);
        rect.anchoredPosition = Vector2.zero;

        var img = handle.AddComponent<Image>();
        img.color = new Color(0.3f, 0.3f, 0.5f, 0.8f);

        handle.AddComponent<UIResizeHandle>();
        return handle;
    }

    static GameObject CreateResourceBar(Transform parent, string name,
        Vector2 position, Color fillColor, Color bgColor)
    {
        // Background
        var bg = new GameObject(name);
        bg.transform.SetParent(parent, false);
        var bgRect = bg.AddComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0f, 1f);
        bgRect.anchorMax = new Vector2(0f, 1f);
        bgRect.pivot = new Vector2(0f, 1f);
        bgRect.anchoredPosition = position;
        bgRect.sizeDelta = new Vector2(220f, 28f);
        bg.AddComponent<Image>().color = bgColor;

        // Slider
        var sliderObj = new GameObject("Slider");
        sliderObj.transform.SetParent(bg.transform, false);
        var sRect = sliderObj.AddComponent<RectTransform>();
        sRect.anchorMin = Vector2.zero;
        sRect.anchorMax = Vector2.one;
        sRect.offsetMin = Vector2.one * 2f;
        sRect.offsetMax = -Vector2.one * 2f;
        var slider = sliderObj.AddComponent<Slider>();
        slider.interactable = false;
        slider.transition = Selectable.Transition.None;

        // Fill area
        var fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderObj.transform, false);
        var faRect = fillArea.AddComponent<RectTransform>();
        faRect.anchorMin = Vector2.zero;
        faRect.anchorMax = Vector2.one;
        faRect.offsetMin = Vector2.zero;
        faRect.offsetMax = Vector2.zero;

        var fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        var fRect = fill.AddComponent<RectTransform>();
        fRect.anchorMin = Vector2.zero;
        fRect.anchorMax = Vector2.one;
        fRect.offsetMin = Vector2.zero;
        fRect.offsetMax = Vector2.zero;
        fill.AddComponent<Image>().color = fillColor;
        slider.fillRect = fRect;

        // Label text (overlaid on the bar)
        var label = new GameObject("Label");
        label.transform.SetParent(bg.transform, false);
        var lRect = label.AddComponent<RectTransform>();
        lRect.anchorMin = Vector2.zero;
        lRect.anchorMax = Vector2.one;
        lRect.offsetMin = new Vector2(4f, 0f);
        lRect.offsetMax = new Vector2(-4f, 0f);
        var lText = label.AddComponent<Text>();
        lText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        lText.fontSize = 11;
        lText.color = Color.white;
        lText.alignment = TextAnchor.MiddleCenter;
        lText.text = "";

        return bg;
    }

    static GameObject CreateText(Transform parent, string name, string defaultText,
        Vector2 position, Vector2 size, int fontSize)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        var txt = obj.AddComponent<Text>();
        txt.text = defaultText;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = fontSize;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleLeft;
        return obj;
    }
}

using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;

public static class CreateServerSelectScene
{
    [MenuItem("Empire2/Create Server Select Scene")]
    public static void Create()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Camera
        var camObj = new GameObject("Camera");
        camObj.tag = "MainCamera";
        var cam = camObj.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.05f, 0.12f);

        // EventSystem
        var esObj = new GameObject("EventSystem");
        esObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
        esObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        // Canvas
        var canvasObj = new GameObject("ServerSelect Canvas");
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        // Background panel
        var bgObj = new GameObject("Background");
        bgObj.transform.SetParent(canvasObj.transform, false);
        var bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;
        bgObj.AddComponent<Image>().color = new Color(0.05f, 0.05f, 0.12f, 1f);

        // Title
        var titleObj = CreateText(canvasObj.transform, "Title", "SELECT SERVER",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -40f), new Vector2(400f, 50f), 28, TextAnchor.MiddleCenter,
            new Color(0.8f, 0.8f, 1f));

        // Status text
        var statusObj = CreateText(canvasObj.transform, "Status Text", "Loading servers...",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -90f), new Vector2(600f, 30f), 14, TextAnchor.MiddleCenter,
            new Color(0.6f, 0.6f, 0.7f));

        // Scroll view for server list
        var scrollObj = new GameObject("Scroll View");
        scrollObj.transform.SetParent(canvasObj.transform, false);
        var scrollRect = scrollObj.AddComponent<RectTransform>();
        scrollRect.anchorMin = new Vector2(0.15f, 0.15f);
        scrollRect.anchorMax = new Vector2(0.85f, 0.8f);
        scrollRect.offsetMin = Vector2.zero;
        scrollRect.offsetMax = Vector2.zero;
        var scroll = scrollObj.AddComponent<ScrollRect>();
        scroll.horizontal = false;

        // Viewport
        var viewport = new GameObject("Viewport");
        viewport.transform.SetParent(scrollObj.transform, false);
        var vpRect = viewport.AddComponent<RectTransform>();
        vpRect.anchorMin = Vector2.zero;
        vpRect.anchorMax = Vector2.one;
        vpRect.offsetMin = Vector2.zero;
        vpRect.offsetMax = Vector2.zero;
        viewport.AddComponent<Image>().color = new Color(0.08f, 0.08f, 0.15f, 0.8f);
        viewport.AddComponent<Mask>().showMaskGraphic = true;
        scroll.viewport = vpRect;

        // Content
        var content = new GameObject("Content");
        content.transform.SetParent(viewport.transform, false);
        var contentRect = content.AddComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.sizeDelta = new Vector2(0f, 0f);
        var vlg = content.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 4f;
        vlg.padding = new RectOffset(8, 8, 8, 8);
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        var csf = content.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.content = contentRect;

        // Server entry prefab (template)
        var entryPrefab = CreateServerEntryPrefab();

        // Refresh button
        var refreshBtn = CreateButton(canvasObj.transform, "Refresh Button", "REFRESH",
            new Vector2(0.5f, 0.08f), new Vector2(150f, 40f));

        // Wire ServerSelectUI
        var selectUI = canvasObj.AddComponent<Empire2.Client.UI.ServerSelectUI>();
        var so = new SerializedObject(selectUI);
        so.FindProperty("serverListParent").objectReferenceValue = content.transform;
        so.FindProperty("serverEntryPrefab").objectReferenceValue = entryPrefab;
        so.FindProperty("statusText").objectReferenceValue = statusObj.GetComponent<Text>();
        so.FindProperty("refreshButton").objectReferenceValue = refreshBtn.GetComponent<Button>();
        so.ApplyModifiedPropertiesWithoutUndo();

        // Save
        var scenePath = "Assets/_Project/Scenes/ServerSelect.unity";
        EditorSceneManager.SaveScene(scene, scenePath);

        // Add to build settings
        AddSceneToBuildSettings(scenePath);

        Debug.Log("[ServerSelect] Created ServerSelect.unity scene.");
    }

    static GameObject CreateServerEntryPrefab()
    {
        var prefabPath = "Assets/_Project/Prefabs/UI/ServerEntry.prefab";

        var entry = new GameObject("ServerEntry");
        var entryRect = entry.AddComponent<RectTransform>();
        entryRect.sizeDelta = new Vector2(0f, 60f);

        // Background
        var bg = entry.AddComponent<Image>();
        bg.color = new Color(0.1f, 0.1f, 0.2f, 0.9f);

        // Button
        var btn = entry.AddComponent<Button>();
        var colors = btn.colors;
        colors.highlightedColor = new Color(0.2f, 0.2f, 0.4f);
        colors.pressedColor = new Color(0.3f, 0.3f, 0.5f);
        btn.colors = colors;

        // Layout
        var hlg = entry.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 20f;
        hlg.padding = new RectOffset(16, 16, 8, 8);
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = true;
        hlg.childAlignment = TextAnchor.MiddleLeft;

        // Name text (index 0)
        var name = CreateChildText(entry.transform, "Name", "Server Name", 16, 250f);
        // Status text (index 1)
        var status = CreateChildText(entry.transform, "Status", "ONLINE", 14, 100f);
        // Population text (index 2)
        var pop = CreateChildText(entry.transform, "Population", "Low (0/100)", 12, 150f);
        // Region text (index 3)
        var region = CreateChildText(entry.transform, "Region", "us-west", 12, 100f);

        // Save as prefab
        var prefab = PrefabUtility.SaveAsPrefabAsset(entry, prefabPath);
        Object.DestroyImmediate(entry);

        return prefab;
    }

    static GameObject CreateChildText(Transform parent, string objName, string defaultText, int fontSize, float width)
    {
        var obj = new GameObject(objName);
        obj.transform.SetParent(parent, false);
        var rect = obj.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(width, 0f);
        var le = obj.AddComponent<LayoutElement>();
        le.preferredWidth = width;
        var txt = obj.AddComponent<Text>();
        txt.text = defaultText;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = fontSize;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleLeft;
        return obj;
    }

    static GameObject CreateText(Transform parent, string objName, string text,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 position, Vector2 size, int fontSize, TextAnchor alignment, Color color)
    {
        var obj = new GameObject(objName);
        obj.transform.SetParent(parent, false);
        var rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        var txt = obj.AddComponent<Text>();
        txt.text = text;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = fontSize;
        txt.alignment = alignment;
        txt.color = color;
        return obj;
    }

    static GameObject CreateButton(Transform parent, string objName, string label,
        Vector2 anchorPos, Vector2 size)
    {
        var obj = new GameObject(objName);
        obj.transform.SetParent(parent, false);
        var rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0f);
        rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.anchoredPosition = new Vector2(anchorPos.x, anchorPos.y * 1080f);
        rect.sizeDelta = size;

        obj.AddComponent<Image>().color = new Color(0.15f, 0.15f, 0.3f);
        obj.AddComponent<Button>();

        var textObj = new GameObject("Text");
        textObj.transform.SetParent(obj.transform, false);
        var textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        var txt = textObj.AddComponent<Text>();
        txt.text = label;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 14;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;

        return obj;
    }

    static void AddSceneToBuildSettings(string scenePath)
    {
        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        foreach (var s in scenes)
        {
            if (s.path == scenePath) return; // Already added
        }
        scenes.Add(new EditorBuildSettingsScene(scenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
        Debug.Log($"[ServerSelect] Added {scenePath} to build settings.");
    }
}

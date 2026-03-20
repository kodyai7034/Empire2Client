using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;

public static class CharCreateSceneSetup
{
    [MenuItem("Empire2/Setup CharCreate Scene (EQ Style)")]
    public static void Setup()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/CharacterSelect.unity");
        foreach (var go in scene.GetRootGameObjects())
            Object.DestroyImmediate(go);

        // Camera
        var camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        var cam = camObj.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.04f, 0.08f);

        // EventSystem
        var es = new GameObject("EventSystem");
        es.AddComponent<UnityEngine.EventSystems.EventSystem>();
        es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        // Model spawn point + light
        var spawnPoint = new GameObject("ModelSpawnPoint");
        spawnPoint.transform.position = new Vector3(0f, -0.5f, 3.5f);
        spawnPoint.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

        var modelLight = new GameObject("ModelLight");
        var light = modelLight.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.5f;
        light.color = new Color(1f, 0.95f, 0.88f);
        modelLight.transform.rotation = Quaternion.Euler(30f, -45f, 0f);

        // ========== CANVAS ==========
        var canvas = CreateCanvas("CharCreate Canvas");

        // Title
        MakeText(canvas.transform, "Title", "CHARACTER CREATION",
            24, new Color(0.85f, 0.75f, 0.45f), TextAnchor.MiddleCenter,
            new Vector2(0.25f, 1), new Vector2(0.75f, 1),
            new Vector2(0, -40), new Vector2(0, -8));

        // ===== LEFT COLUMN (Race + Class) =====
        // Narrow column on left edge
        var leftCol = MakePanel(canvas.transform, "Left Column",
            new Color(0.07f, 0.07f, 0.12f, 0.92f),
            new Vector2(0, 0.04f), new Vector2(0.22f, 0.95f),
            new Vector2(6, 0), new Vector2(0, 0));

        // Name row
        MakeText(leftCol.transform, "Name Label", "Name",
            11, new Color(0.7f, 0.7f, 0.6f), TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(8, -18), new Vector2(-8, -4));

        var nameInput = MakeInputField(leftCol.transform, "Name Input", "Enter name...",
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(8, -40), new Vector2(-8, -20));

        var nameStatus = MakeText(leftCol.transform, "Name Status", "",
            10, new Color(0.5f, 0.9f, 0.5f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(8, -54), new Vector2(-8, -42));

        // Race header
        MakeText(leftCol.transform, "Race Header", "RACE",
            13, new Color(0.9f, 0.8f, 0.5f), TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(8, -70), new Vector2(-8, -56));

        // Race buttons - tight 2-column grid
        var raceGrid = new GameObject("Race Buttons");
        raceGrid.transform.SetParent(leftCol.transform, false);
        var raceRect = raceGrid.AddComponent<RectTransform>();
        raceRect.anchorMin = new Vector2(0, 0.42f);
        raceRect.anchorMax = new Vector2(1, 0.88f);
        raceRect.offsetMin = new Vector2(6, 0);
        raceRect.offsetMax = new Vector2(-6, -16);
        var raceLayout = raceGrid.AddComponent<GridLayoutGroup>();
        raceLayout.cellSize = new Vector2(95, 22);
        raceLayout.spacing = new Vector2(3, 2);
        raceLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        raceLayout.constraintCount = 2;
        raceLayout.childAlignment = TextAnchor.UpperLeft;

        // Class header
        var classHeader = MakeText(leftCol.transform, "Class Header", "CLASS",
            13, new Color(0.9f, 0.8f, 0.5f), TextAnchor.MiddleLeft,
            new Vector2(0, 0.38f), new Vector2(1, 0.42f),
            new Vector2(8, 0), new Vector2(-8, 0));

        // Class buttons - tight 2-column grid
        var classGrid = new GameObject("Class Buttons");
        classGrid.transform.SetParent(leftCol.transform, false);
        var classRect = classGrid.AddComponent<RectTransform>();
        classRect.anchorMin = new Vector2(0, 0.02f);
        classRect.anchorMax = new Vector2(1, 0.38f);
        classRect.offsetMin = new Vector2(6, 0);
        classRect.offsetMax = new Vector2(-6, -4);
        var classLayout = classGrid.AddComponent<GridLayoutGroup>();
        classLayout.cellSize = new Vector2(95, 22);
        classLayout.spacing = new Vector2(3, 2);
        classLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        classLayout.constraintCount = 2;
        classLayout.childAlignment = TextAnchor.UpperLeft;

        // ===== RIGHT COLUMN (Stats) =====
        var rightCol = MakePanel(canvas.transform, "Right Column",
            new Color(0.07f, 0.07f, 0.12f, 0.92f),
            new Vector2(0.78f, 0.04f), new Vector2(1, 0.95f),
            new Vector2(0, 0), new Vector2(-6, 0));

        // Stats header
        MakeText(rightCol.transform, "Stats Header", "ATTRIBUTES",
            13, new Color(0.9f, 0.8f, 0.5f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(4, -20), new Vector2(-4, -4));

        // Remaining points
        var remainingPts = MakeText(rightCol.transform, "Remaining Points", "Bonus Points: 30",
            12, new Color(0.4f, 0.9f, 0.4f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(4, -38), new Vector2(-4, -22));

        // Column headers
        float hdrY = -42f;
        MakeText(rightCol.transform, "H_Stat", "STAT", 10, new Color(0.6f, 0.6f, 0.5f), TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(0.22f, 1), new Vector2(6, hdrY-14), new Vector2(0, hdrY));
        MakeText(rightCol.transform, "H_Base", "BASE", 10, new Color(0.6f, 0.6f, 0.5f), TextAnchor.MiddleCenter,
            new Vector2(0.22f, 1), new Vector2(0.42f, 1), new Vector2(0, hdrY-14), new Vector2(0, hdrY));
        MakeText(rightCol.transform, "H_Bon", "+/-", 10, new Color(0.6f, 0.6f, 0.5f), TextAnchor.MiddleCenter,
            new Vector2(0.42f, 1), new Vector2(0.78f, 1), new Vector2(0, hdrY-14), new Vector2(0, hdrY));
        MakeText(rightCol.transform, "H_Tot", "TOTAL", 10, new Color(0.6f, 0.6f, 0.5f), TextAnchor.MiddleCenter,
            new Vector2(0.78f, 1), new Vector2(1, 1), new Vector2(0, hdrY-14), new Vector2(-4, hdrY));

        // Stat rows
        string[] statNames = { "STR", "STA", "AGI", "DEX", "WIS", "CHA" };
        var statLabels = new Text[6];
        var statBases = new Text[6];
        var statBonuses = new Text[6];
        var statTotals = new Text[6];
        var plusBtns = new Button[6];
        var minusBtns = new Button[6];

        float rowStart = -60f;
        float rowH = 28f;

        for (int i = 0; i < 6; i++)
        {
            float y = rowStart - i * rowH;

            if (i % 2 == 0)
                MakePanel(rightCol.transform, $"RowBg_{i}", new Color(0.1f, 0.1f, 0.16f, 0.4f),
                    new Vector2(0, 1), new Vector2(1, 1),
                    new Vector2(3, y - rowH), new Vector2(-3, y));

            // Stat name
            statLabels[i] = MakeText(rightCol.transform, $"SL_{i}", statNames[i],
                13, new Color(0.9f, 0.85f, 0.6f), TextAnchor.MiddleLeft,
                new Vector2(0, 1), new Vector2(0.22f, 1),
                new Vector2(6, y - rowH), new Vector2(0, y)).GetComponent<Text>();

            // Base
            statBases[i] = MakeText(rightCol.transform, $"SB_{i}", "-",
                13, new Color(0.65f, 0.65f, 0.65f), TextAnchor.MiddleCenter,
                new Vector2(0.22f, 1), new Vector2(0.42f, 1),
                new Vector2(0, y - rowH), new Vector2(0, y)).GetComponent<Text>();

            // Minus
            minusBtns[i] = MakeButton(rightCol.transform, $"Min_{i}", "-",
                new Color(0.4f, 0.12f, 0.12f), Color.white, 14,
                new Vector2(0.42f, 1), new Vector2(0.42f, 1),
                new Vector2(2, y - rowH + 3), new Vector2(22, y - 3)).GetComponent<Button>();

            // Bonus value
            statBonuses[i] = MakeText(rightCol.transform, $"SBon_{i}", "0",
                13, new Color(0.3f, 0.9f, 0.3f), TextAnchor.MiddleCenter,
                new Vector2(0.55f, 1), new Vector2(0.68f, 1),
                new Vector2(0, y - rowH), new Vector2(0, y)).GetComponent<Text>();

            // Plus
            plusBtns[i] = MakeButton(rightCol.transform, $"Plus_{i}", "+",
                new Color(0.12f, 0.32f, 0.12f), Color.white, 14,
                new Vector2(0.68f, 1), new Vector2(0.68f, 1),
                new Vector2(2, y - rowH + 3), new Vector2(22, y - 3)).GetComponent<Button>();

            // Total
            statTotals[i] = MakeText(rightCol.transform, $"ST_{i}", "-",
                14, Color.white, TextAnchor.MiddleCenter,
                new Vector2(0.78f, 1), new Vector2(1, 1),
                new Vector2(0, y - rowH), new Vector2(-4, y)).GetComponent<Text>();
        }

        // ===== BOTTOM BAR =====
        // Status
        var status = MakeText(canvas.transform, "Status Text", "Select a race to begin",
            12, new Color(0.9f, 0.8f, 0.4f), TextAnchor.MiddleLeft,
            new Vector2(0, 0), new Vector2(0.6f, 0.04f),
            new Vector2(15, 0), new Vector2(0, 0));

        // Back
        var backBtn = MakeButton(canvas.transform, "Back Button", "Back",
            new Color(0.35f, 0.22f, 0.18f), Color.white, 13,
            new Vector2(1, 0), new Vector2(1, 0),
            new Vector2(-220, 6), new Vector2(-125, 34));

        // Create
        var createBtn = MakeButton(canvas.transform, "Create Button", "Create Character",
            new Color(0.18f, 0.38f, 0.18f), Color.white, 13,
            new Vector2(1, 0), new Vector2(1, 0),
            new Vector2(-120, 6), new Vector2(-8, 34));

        // ===== PREFAB =====
        CreateButtonPrefab("Assets/_Project/Prefabs/UI/RaceClassButton.prefab");

        // ===== WIRE CharacterCreateUI =====
        var createUI = canvas.AddComponent<Empire2.Client.UI.CharacterCreateUI>();
        var so = new SerializedObject(createUI);

        so.FindProperty("nameField").objectReferenceValue = nameInput.GetComponent<InputField>();
        so.FindProperty("nameStatusText").objectReferenceValue = nameStatus.GetComponent<Text>();
        so.FindProperty("raceButtonParent").objectReferenceValue = raceRect;
        so.FindProperty("raceButtonPrefab").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/UI/RaceClassButton.prefab");
        so.FindProperty("classButtonParent").objectReferenceValue = classRect;
        so.FindProperty("classButtonPrefab").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/UI/RaceClassButton.prefab");
        so.FindProperty("classHeaderText").objectReferenceValue = classHeader.GetComponent<Text>();
        so.FindProperty("remainingPointsText").objectReferenceValue = remainingPts.GetComponent<Text>();
        so.FindProperty("modelSpawnPoint").objectReferenceValue = spawnPoint.transform;

        WireArray(so, "statLabelTexts", statLabels);
        WireArray(so, "statBaseTexts", statBases);
        WireArray(so, "statBonusTexts", statBonuses);
        WireArray(so, "statTotalTexts", statTotals);
        WireArray(so, "statPlusButtons", plusBtns);
        WireArray(so, "statMinusButtons", minusBtns);

        so.FindProperty("createButton").objectReferenceValue = createBtn.GetComponent<Button>();
        so.FindProperty("backButton").objectReferenceValue = backBtn.GetComponent<Button>();
        so.FindProperty("statusText").objectReferenceValue = status.GetComponent<Text>();

        // Wire race model prefabs
        string[] modelPaths = {
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Human_01.fbx",
            "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_Elf_01.prefab",
            "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_DarkElf_01.prefab",
            "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_Elf_02.prefab",
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_HalfElf_01.fbx",
            "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_Dwarf_01.prefab",
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Gnome_01.fbx",
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Halfling_01.fbx",
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Barbarian_01.fbx",
            "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_Ogre_01.prefab",
            "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Troll_01.prefab",
            "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Erudite_01.fbx",
            "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Troll_02.prefab",
            "Assets/Polytope Studio/Lowpoly_Characters/Prefabs/Fantasy_Races/PT_Male_Orc_01.prefab",
        };
        var modelArray = so.FindProperty("raceModelPrefabs");
        modelArray.arraySize = modelPaths.Length;
        for (int i = 0; i < modelPaths.Length; i++)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(modelPaths[i]);
            modelArray.GetArrayElementAtIndex(i).objectReferenceValue = asset;
            if (asset == null)
                Debug.LogWarning($"[CharCreate] Missing model: {modelPaths[i]}");
        }

        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[CharCreateSceneSetup] EQ-style scene built with model preview.");
    }

    // ==================== HELPERS ====================

    static void WireArray(SerializedObject so, string name, Object[] items)
    {
        var p = so.FindProperty(name);
        p.arraySize = items.Length;
        for (int i = 0; i < items.Length; i++)
            p.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
    }

    static void CreateButtonPrefab(string path)
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
            AssetDatabase.DeleteAsset(path);

        var btn = new GameObject("Btn");
        btn.AddComponent<RectTransform>();
        var img = btn.AddComponent<Image>();
        img.color = new Color(0.16f, 0.16f, 0.26f);
        var b = btn.AddComponent<Button>();
        b.colors = new ColorBlock {
            normalColor = new Color(0.16f, 0.16f, 0.26f),
            highlightedColor = new Color(0.26f, 0.26f, 0.42f),
            pressedColor = new Color(0.1f, 0.1f, 0.18f),
            selectedColor = new Color(0.3f, 0.28f, 0.48f),
            disabledColor = new Color(0.08f, 0.08f, 0.1f),
            colorMultiplier = 1, fadeDuration = 0.08f
        };

        var t = new GameObject("Text");
        t.transform.SetParent(btn.transform, false);
        var tr = t.AddComponent<RectTransform>();
        tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one;
        tr.offsetMin = new Vector2(3, 0); tr.offsetMax = new Vector2(-3, 0);
        var txt = t.AddComponent<Text>();
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 11;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;

        PrefabUtility.SaveAsPrefabAsset(btn, path);
        Object.DestroyImmediate(btn);
    }

    static GameObject CreateCanvas(string name)
    {
        var obj = new GameObject(name);
        var c = obj.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        var s = obj.AddComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1920, 1080);
        obj.AddComponent<GraphicRaycaster>();
        return obj;
    }

    static GameObject MakePanel(Transform parent, string name, Color color,
        Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var r = obj.AddComponent<RectTransform>();
        r.anchorMin = aMin; r.anchorMax = aMax;
        r.offsetMin = oMin; r.offsetMax = oMax;
        obj.AddComponent<Image>().color = color;
        return obj;
    }

    static GameObject MakeText(Transform parent, string name, string text,
        int size, Color color, TextAnchor align,
        Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var r = obj.AddComponent<RectTransform>();
        r.anchorMin = aMin; r.anchorMax = aMax;
        r.offsetMin = oMin; r.offsetMax = oMax;
        var t = obj.AddComponent<Text>();
        t.text = text; t.fontSize = size; t.color = color; t.alignment = align;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return obj;
    }

    static GameObject MakeButton(Transform parent, string name, string label,
        Color bg, Color textColor, int size,
        Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var r = obj.AddComponent<RectTransform>();
        r.anchorMin = aMin; r.anchorMax = aMax;
        r.offsetMin = oMin; r.offsetMax = oMax;
        obj.AddComponent<Image>().color = bg;
        var b = obj.AddComponent<Button>();
        b.colors = new ColorBlock {
            normalColor = bg, highlightedColor = bg * 1.3f,
            pressedColor = bg * 0.7f, selectedColor = bg * 1.15f,
            disabledColor = new Color(0.12f, 0.12f, 0.12f),
            colorMultiplier = 1, fadeDuration = 0.08f
        };

        var t = new GameObject("Text");
        t.transform.SetParent(obj.transform, false);
        var tr = t.AddComponent<RectTransform>();
        tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one;
        tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
        var tx = t.AddComponent<Text>();
        tx.text = label; tx.fontSize = size; tx.color = textColor;
        tx.alignment = TextAnchor.MiddleCenter;
        tx.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return obj;
    }

    static GameObject MakeInputField(Transform parent, string name, string placeholder,
        Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var r = obj.AddComponent<RectTransform>();
        r.anchorMin = aMin; r.anchorMax = aMax;
        r.offsetMin = oMin; r.offsetMax = oMax;
        obj.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.16f);

        var to = new GameObject("Text");
        to.transform.SetParent(obj.transform, false);
        var tr = to.AddComponent<RectTransform>();
        tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one;
        tr.offsetMin = new Vector2(5, 1); tr.offsetMax = new Vector2(-5, -1);
        var t = to.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = 12; t.color = Color.white; t.supportRichText = false;

        var po = new GameObject("Placeholder");
        po.transform.SetParent(obj.transform, false);
        var pr = po.AddComponent<RectTransform>();
        pr.anchorMin = Vector2.zero; pr.anchorMax = Vector2.one;
        pr.offsetMin = new Vector2(5, 1); pr.offsetMax = new Vector2(-5, -1);
        var pt = po.AddComponent<Text>();
        pt.text = placeholder; pt.fontStyle = FontStyle.Italic;
        pt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        pt.fontSize = 12; pt.color = new Color(0.4f, 0.4f, 0.5f);

        var inp = obj.AddComponent<InputField>();
        inp.textComponent = t; inp.placeholder = pt;
        return obj;
    }
}

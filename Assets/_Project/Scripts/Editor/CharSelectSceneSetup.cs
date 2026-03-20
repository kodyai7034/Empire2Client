using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;

public static class CharSelectSceneSetup
{
    [MenuItem("Empire2/Setup CharSelect + CharCreate Scenes")]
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

        // Model spawn + light (for char create)
        var spawnPoint = new GameObject("ModelSpawnPoint");
        spawnPoint.transform.position = new Vector3(0f, -0.5f, 3.5f);
        spawnPoint.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        var modelLight = new GameObject("ModelLight");
        var light = modelLight.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.5f;
        light.color = new Color(1f, 0.95f, 0.88f);
        modelLight.transform.rotation = Quaternion.Euler(30f, -45f, 0f);

        // ===== CHARACTER SELECT CANVAS =====
        var selectCanvas = MakeCanvas("CharSelect Canvas");

        MakeText(selectCanvas.transform, "Title", "SELECT CHARACTER",
            24, new Color(0.85f, 0.75f, 0.45f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(0.28f, 1),
            new Vector2(10, -45), new Vector2(-10, -10));

        // Left panel with 6 character slots stacked vertically
        var leftPanel = MakePanel(selectCanvas.transform, "Left Panel",
            new Color(0.07f, 0.07f, 0.12f, 0.92f),
            new Vector2(0, 0.04f), new Vector2(0.28f, 0.92f),
            new Vector2(6, 0), new Vector2(0, 0));

        var slotButtons = new Button[6];
        var slotTexts = new Text[6];

        for (int i = 0; i < 6; i++)
        {
            float slotH = 60f;
            float gap = 6f;
            float y = -(i * (slotH + gap)) - 8f;

            var slot = MakePanel(leftPanel.transform, $"Slot_{i}",
                new Color(0.12f, 0.12f, 0.2f, 0.9f),
                new Vector2(0, 1), new Vector2(1, 1),
                new Vector2(8, y - slotH), new Vector2(-8, y));

            slot.AddComponent<Outline>().effectColor = new Color(0.3f, 0.3f, 0.5f, 0.3f);

            var btn = slot.AddComponent<Button>();
            btn.colors = new ColorBlock
            {
                normalColor = new Color(0.12f, 0.12f, 0.2f),
                highlightedColor = new Color(0.2f, 0.2f, 0.35f),
                pressedColor = new Color(0.08f, 0.08f, 0.15f),
                selectedColor = new Color(0.2f, 0.2f, 0.4f),
                disabledColor = new Color(0.08f, 0.08f, 0.1f),
                colorMultiplier = 1, fadeDuration = 0.08f
            };
            slotButtons[i] = btn;

            var txt = MakeText(slot.transform, "Text", "< Create New >",
                13, new Color(0.4f, 0.4f, 0.5f), TextAnchor.MiddleCenter,
                Vector2.zero, Vector2.one,
                new Vector2(8, 2), new Vector2(-8, -2));
            slotTexts[i] = txt.GetComponent<Text>();
        }

        // Bottom buttons — aligned to left panel
        var enterBtn = MakeButton(selectCanvas.transform, "Enter World", "Enter World",
            new Color(0.18f, 0.38f, 0.18f), Color.white, 14,
            new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(155, 8), new Vector2(280, 38));

        var deleteBtn = MakeButton(selectCanvas.transform, "Delete", "Delete",
            new Color(0.4f, 0.15f, 0.15f), Color.white, 14,
            new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(15, 8), new Vector2(145, 38));

        var selectStatus = MakeText(selectCanvas.transform, "Status Text", "Select a character or click an empty slot to create one",
            12, new Color(0.9f, 0.8f, 0.4f), TextAnchor.MiddleLeft,
            new Vector2(0.3f, 0), new Vector2(1, 0),
            new Vector2(10, 10), new Vector2(-10, 38));

        // ===== CHARACTER CREATE CANVAS (hidden) =====
        var createCanvas = MakeCanvas("CharCreate Canvas");
        createCanvas.SetActive(false);

        // Left column
        var leftCol = MakePanel(createCanvas.transform, "Left Column",
            new Color(0.07f, 0.07f, 0.12f, 0.92f),
            new Vector2(0, 0.04f), new Vector2(0.22f, 0.95f),
            new Vector2(6, 0), new Vector2(0, 0));

        MakeText(leftCol.transform, "NL", "Name", 11, new Color(0.7f, 0.7f, 0.6f), TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(8, -18), new Vector2(-8, -4));
        var nameInput = MakeInputField(leftCol.transform, "Name Input", "Enter name...",
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(8, -40), new Vector2(-8, -20));
        var nameStatus = MakeText(leftCol.transform, "Name Status", "", 10, new Color(0.5f, 0.9f, 0.5f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(8, -54), new Vector2(-8, -42));

        MakeText(leftCol.transform, "RH", "RACE", 13, new Color(0.9f, 0.8f, 0.5f), TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(8, -70), new Vector2(-8, -56));

        var raceGrid = new GameObject("Race Buttons");
        raceGrid.transform.SetParent(leftCol.transform, false);
        var raceRect = raceGrid.AddComponent<RectTransform>();
        raceRect.anchorMin = new Vector2(0, 0.42f); raceRect.anchorMax = new Vector2(1, 0.88f);
        raceRect.offsetMin = new Vector2(6, 0); raceRect.offsetMax = new Vector2(-6, -16);
        var rl = raceGrid.AddComponent<GridLayoutGroup>();
        rl.cellSize = new Vector2(95, 22); rl.spacing = new Vector2(3, 2);
        rl.constraint = GridLayoutGroup.Constraint.FixedColumnCount; rl.constraintCount = 2;

        var classHeader = MakeText(leftCol.transform, "Class Header", "CLASS", 13, new Color(0.9f, 0.8f, 0.5f), TextAnchor.MiddleLeft,
            new Vector2(0, 0.38f), new Vector2(1, 0.42f), new Vector2(8, 0), new Vector2(-8, 0));

        var classGrid = new GameObject("Class Buttons");
        classGrid.transform.SetParent(leftCol.transform, false);
        var classRect = classGrid.AddComponent<RectTransform>();
        classRect.anchorMin = new Vector2(0, 0.02f); classRect.anchorMax = new Vector2(1, 0.38f);
        classRect.offsetMin = new Vector2(6, 0); classRect.offsetMax = new Vector2(-6, -4);
        var cl = classGrid.AddComponent<GridLayoutGroup>();
        cl.cellSize = new Vector2(95, 22); cl.spacing = new Vector2(3, 2);
        cl.constraint = GridLayoutGroup.Constraint.FixedColumnCount; cl.constraintCount = 2;

        // Right column — 7 stats now
        var rightCol = MakePanel(createCanvas.transform, "Right Column",
            new Color(0.07f, 0.07f, 0.12f, 0.92f),
            new Vector2(0.78f, 0.04f), new Vector2(1, 0.95f),
            new Vector2(0, 0), new Vector2(-6, 0));

        MakeText(rightCol.transform, "SH", "ATTRIBUTES", 13, new Color(0.9f, 0.8f, 0.5f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(4, -20), new Vector2(-4, -4));
        var remainPts = MakeText(rightCol.transform, "Remaining Points", "Bonus Points: 30", 12, new Color(0.4f, 0.9f, 0.4f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(4, -38), new Vector2(-4, -22));

        string[] statNames = { "STR", "STA", "AGI", "DEX", "INT", "WIS", "CHA" };
        var statLabels = new Text[7]; var statBases = new Text[7];
        var statBonuses = new Text[7]; var statTotals = new Text[7];
        var plusBtns = new Button[7]; var minusBtns = new Button[7];
        float rowStart = -48f; float rowH = 25f;

        for (int i = 0; i < 7; i++)
        {
            float y = rowStart - i * rowH;
            if (i % 2 == 0)
                MakePanel(rightCol.transform, $"RB{i}", new Color(0.1f, 0.1f, 0.16f, 0.4f),
                    new Vector2(0, 1), new Vector2(1, 1), new Vector2(3, y - rowH), new Vector2(-3, y));

            statLabels[i] = MakeText(rightCol.transform, $"SL{i}", statNames[i], 12, new Color(0.9f, 0.85f, 0.6f), TextAnchor.MiddleLeft,
                new Vector2(0, 1), new Vector2(0.22f, 1), new Vector2(6, y - rowH), new Vector2(0, y)).GetComponent<Text>();
            statBases[i] = MakeText(rightCol.transform, $"SB{i}", "-", 12, new Color(0.65f, 0.65f, 0.65f), TextAnchor.MiddleCenter,
                new Vector2(0.22f, 1), new Vector2(0.4f, 1), new Vector2(0, y - rowH), new Vector2(0, y)).GetComponent<Text>();
            minusBtns[i] = MakeButton(rightCol.transform, $"M{i}", "-", new Color(0.4f, 0.12f, 0.12f), Color.white, 13,
                new Vector2(0.4f, 1), new Vector2(0.4f, 1), new Vector2(2, y - rowH + 2), new Vector2(20, y - 2)).GetComponent<Button>();
            statBonuses[i] = MakeText(rightCol.transform, $"SBn{i}", "0", 12, new Color(0.3f, 0.9f, 0.3f), TextAnchor.MiddleCenter,
                new Vector2(0.53f, 1), new Vector2(0.67f, 1), new Vector2(0, y - rowH), new Vector2(0, y)).GetComponent<Text>();
            plusBtns[i] = MakeButton(rightCol.transform, $"P{i}", "+", new Color(0.12f, 0.32f, 0.12f), Color.white, 13,
                new Vector2(0.67f, 1), new Vector2(0.67f, 1), new Vector2(2, y - rowH + 2), new Vector2(20, y - 2)).GetComponent<Button>();
            statTotals[i] = MakeText(rightCol.transform, $"ST{i}", "-", 13, Color.white, TextAnchor.MiddleCenter,
                new Vector2(0.76f, 1), new Vector2(1, 1), new Vector2(0, y - rowH), new Vector2(-4, y)).GetComponent<Text>();
        }

        // Create title
        MakeText(createCanvas.transform, "Create Title", "CREATE CHARACTER", 24, new Color(0.85f, 0.75f, 0.45f), TextAnchor.MiddleCenter,
            new Vector2(0.25f, 1), new Vector2(0.75f, 1), new Vector2(0, -40), new Vector2(0, -8));

        var createStatus = MakeText(createCanvas.transform, "Create Status", "Select a race", 12, new Color(0.9f, 0.8f, 0.4f), TextAnchor.MiddleLeft,
            new Vector2(0, 0), new Vector2(0.6f, 0.04f), new Vector2(15, 0), new Vector2(0, 0));
        var backBtn = MakeButton(createCanvas.transform, "Back Button", "Back", new Color(0.35f, 0.22f, 0.18f), Color.white, 13,
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(-240, 6), new Vector2(-135, 34));
        var createBtn = MakeButton(createCanvas.transform, "Create Button", "Create Character", new Color(0.18f, 0.38f, 0.18f), Color.white, 13,
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(-130, 6), new Vector2(-8, 34));

        // Button prefab
        var btnPrefabPath = "Assets/_Project/Prefabs/UI/RaceClassButton.prefab";
        var btnPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(btnPrefabPath);

        // ===== WIRE CharacterSelectUI =====
        var selectUI = selectCanvas.AddComponent<Empire2.Client.UI.CharacterSelectUI>();
        var sso = new SerializedObject(selectUI);
        WireArray(sso, "characterSlots", slotButtons);
        WireArray(sso, "slotTexts", slotTexts);
        sso.FindProperty("enterWorldButton").objectReferenceValue = enterBtn.GetComponent<Button>();
        sso.FindProperty("deleteButton").objectReferenceValue = deleteBtn.GetComponent<Button>();
        sso.FindProperty("statusText").objectReferenceValue = selectStatus.GetComponent<Text>();
        sso.FindProperty("characterCreatePanel").objectReferenceValue = createCanvas;
        sso.FindProperty("modelSpawnPoint").objectReferenceValue = spawnPoint.transform;

        var selectController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/_Project/Art/Animations/CharacterAnimator.controller");
        if (selectController != null)
            sso.FindProperty("idleAnimatorController").objectReferenceValue = selectController;

        // Wire race models to select screen too
        string[] selectModelPaths = {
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
        var selectModels = sso.FindProperty("raceModelPrefabs");
        selectModels.arraySize = selectModelPaths.Length;
        for (int i = 0; i < selectModelPaths.Length; i++)
            selectModels.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(selectModelPaths[i]);

        sso.ApplyModifiedPropertiesWithoutUndo();

        // ===== WIRE CharacterCreateUI =====
        var createUI = createCanvas.AddComponent<Empire2.Client.UI.CharacterCreateUI>();
        var cso = new SerializedObject(createUI);
        cso.FindProperty("nameField").objectReferenceValue = nameInput.GetComponent<InputField>();
        cso.FindProperty("nameStatusText").objectReferenceValue = nameStatus.GetComponent<Text>();
        cso.FindProperty("raceButtonParent").objectReferenceValue = raceRect;
        cso.FindProperty("raceButtonPrefab").objectReferenceValue = btnPrefab;
        cso.FindProperty("classButtonParent").objectReferenceValue = classRect;
        cso.FindProperty("classButtonPrefab").objectReferenceValue = btnPrefab;
        cso.FindProperty("classHeaderText").objectReferenceValue = classHeader.GetComponent<Text>();
        cso.FindProperty("remainingPointsText").objectReferenceValue = remainPts.GetComponent<Text>();
        cso.FindProperty("modelSpawnPoint").objectReferenceValue = spawnPoint.transform;

        var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/_Project/Art/Animations/CharacterAnimator.controller");
        if (controller != null) cso.FindProperty("idleAnimatorController").objectReferenceValue = controller;

        WireArray(cso, "statLabelTexts", statLabels);
        WireArray(cso, "statBaseTexts", statBases);
        WireArray(cso, "statBonusTexts", statBonuses);
        WireArray(cso, "statTotalTexts", statTotals);
        WireArray(cso, "statPlusButtons", plusBtns);
        WireArray(cso, "statMinusButtons", minusBtns);

        cso.FindProperty("createButton").objectReferenceValue = createBtn.GetComponent<Button>();
        cso.FindProperty("backButton").objectReferenceValue = backBtn.GetComponent<Button>();
        cso.FindProperty("statusText").objectReferenceValue = createStatus.GetComponent<Text>();

        // Wire race models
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
        var modelArray = cso.FindProperty("raceModelPrefabs");
        modelArray.arraySize = modelPaths.Length;
        for (int i = 0; i < modelPaths.Length; i++)
            modelArray.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(modelPaths[i]);

        cso.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[CharSelectSetup] Character Select + Create scenes built with 7 stats.");
    }

    static void WireArray(SerializedObject so, string name, Object[] items)
    {
        var p = so.FindProperty(name);
        p.arraySize = items.Length;
        for (int i = 0; i < items.Length; i++)
            p.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
    }

    static GameObject MakeCanvas(string n)
    {
        var o = new GameObject(n); var c = o.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay;
        var s = o.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080);
        o.AddComponent<GraphicRaycaster>(); return o;
    }
    static GameObject MakePanel(Transform p, string n, Color c, Vector2 amin, Vector2 amax, Vector2 omin, Vector2 omax)
    {
        var o = new GameObject(n); o.transform.SetParent(p, false); var r = o.AddComponent<RectTransform>();
        r.anchorMin = amin; r.anchorMax = amax; r.offsetMin = omin; r.offsetMax = omax;
        o.AddComponent<Image>().color = c; return o;
    }
    static GameObject MakeText(Transform p, string n, string t, int s, Color c, TextAnchor a, Vector2 amin, Vector2 amax, Vector2 omin, Vector2 omax)
    {
        var o = new GameObject(n); o.transform.SetParent(p, false); var r = o.AddComponent<RectTransform>();
        r.anchorMin = amin; r.anchorMax = amax; r.offsetMin = omin; r.offsetMax = omax;
        var tx = o.AddComponent<Text>(); tx.text = t; tx.fontSize = s; tx.color = c; tx.alignment = a;
        tx.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); return o;
    }
    static GameObject MakeButton(Transform p, string n, string l, Color bg, Color tc, int sz, Vector2 amin, Vector2 amax, Vector2 omin, Vector2 omax)
    {
        var o = new GameObject(n); o.transform.SetParent(p, false); var r = o.AddComponent<RectTransform>();
        r.anchorMin = amin; r.anchorMax = amax; r.offsetMin = omin; r.offsetMax = omax;
        o.AddComponent<Image>().color = bg;
        o.AddComponent<Button>().colors = new ColorBlock { normalColor = bg, highlightedColor = bg * 1.3f, pressedColor = bg * 0.7f, selectedColor = bg * 1.15f, disabledColor = new Color(0.12f, 0.12f, 0.12f), colorMultiplier = 1, fadeDuration = 0.08f };
        var t = new GameObject("Text"); t.transform.SetParent(o.transform, false); var tr = t.AddComponent<RectTransform>();
        tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = Vector2.zero; tr.offsetMax = Vector2.zero;
        var tx = t.AddComponent<Text>(); tx.text = l; tx.fontSize = sz; tx.color = tc; tx.alignment = TextAnchor.MiddleCenter;
        tx.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); return o;
    }
    static GameObject MakeInputField(Transform p, string n, string ph, Vector2 amin, Vector2 amax, Vector2 omin, Vector2 omax)
    {
        var o = new GameObject(n); o.transform.SetParent(p, false); var r = o.AddComponent<RectTransform>();
        r.anchorMin = amin; r.anchorMax = amax; r.offsetMin = omin; r.offsetMax = omax;
        o.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.16f);
        var to = new GameObject("Text"); to.transform.SetParent(o.transform, false);
        var tr = to.AddComponent<RectTransform>(); tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(5, 1); tr.offsetMax = new Vector2(-5, -1);
        var t = to.AddComponent<Text>(); t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); t.fontSize = 12; t.color = Color.white; t.supportRichText = false;
        var po = new GameObject("Placeholder"); po.transform.SetParent(o.transform, false);
        var pr = po.AddComponent<RectTransform>(); pr.anchorMin = Vector2.zero; pr.anchorMax = Vector2.one; pr.offsetMin = new Vector2(5, 1); pr.offsetMax = new Vector2(-5, -1);
        var pt = po.AddComponent<Text>(); pt.text = ph; pt.fontStyle = FontStyle.Italic; pt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); pt.fontSize = 12; pt.color = new Color(0.4f, 0.4f, 0.5f);
        var inp = o.AddComponent<InputField>(); inp.textComponent = t; inp.placeholder = pt; return o;
    }
}

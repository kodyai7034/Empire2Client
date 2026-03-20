using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class CharacterScenesSetup
{
    [MenuItem("Empire2/Setup Login + CharSelect Scenes")]
    public static void Setup()
    {
        SetupLoginScene();
        SetupCharacterSelectScene();
        Debug.Log("[CharacterScenesSetup] All character scenes configured.");
    }

    static void SetupLoginScene()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Login.unity");
        foreach (var go in scene.GetRootGameObjects())
            Object.DestroyImmediate(go);

        // Camera
        var camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        var cam = camObj.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.08f, 0.08f, 0.15f);

        // Canvas
        var canvasObj = CreateCanvas("Login Canvas");

        // Title
        CreateText(canvasObj.transform, "Title", "EMPIRE 2",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -60f), new Vector2(400f, 60f),
            36, TextAnchor.MiddleCenter, new Color(0.9f, 0.8f, 0.5f));

        // Subtitle
        CreateText(canvasObj.transform, "Subtitle", "A Fantasy MMORPG",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -100f), new Vector2(300f, 30f),
            16, TextAnchor.MiddleCenter, new Color(0.7f, 0.7f, 0.8f));

        // Login panel
        var panel = CreatePanel(canvasObj.transform, "Login Panel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(320f, 280f),
            new Color(0.12f, 0.12f, 0.2f, 0.9f));

        // Username label
        CreateText(panel.transform, "Username Label", "Username",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -20f), new Vector2(260f, 24f),
            14, TextAnchor.MiddleLeft, Color.white);

        // Username input
        var usernameInput = CreateInputField(panel.transform, "Username Input",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -52f), new Vector2(260f, 32f), "Enter username...");

        // Password label
        CreateText(panel.transform, "Password Label", "Password",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -95f), new Vector2(260f, 24f),
            14, TextAnchor.MiddleLeft, Color.white);

        // Password input
        var passwordInput = CreateInputField(panel.transform, "Password Input",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -127f), new Vector2(260f, 32f), "Enter password...");
        // Set content type to password
        passwordInput.GetComponent<UnityEngine.UI.InputField>().contentType =
            UnityEngine.UI.InputField.ContentType.Password;

        // Login button
        CreateButton(panel.transform, "Login Button", "Login",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(-70f, -185f), new Vector2(120f, 36f),
            new Color(0.2f, 0.5f, 0.2f), Color.white);

        // Register button
        CreateButton(panel.transform, "Register Button", "Register",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(70f, -185f), new Vector2(120f, 36f),
            new Color(0.3f, 0.3f, 0.5f), Color.white);

        // Status text
        CreateText(panel.transform, "Status Text", "",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -235f), new Vector2(260f, 24f),
            12, TextAnchor.MiddleCenter, new Color(1f, 0.8f, 0.3f));

        // Server address input at bottom
        CreateText(canvasObj.transform, "Server Label", "Server:",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(-100f, 40f), new Vector2(60f, 24f),
            12, TextAnchor.MiddleRight, new Color(0.6f, 0.6f, 0.6f));

        CreateInputField(canvasObj.transform, "Server Address",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(20f, 40f), new Vector2(180f, 26f), "localhost");

        // Add LoginUI component
        var loginUI = canvasObj.AddComponent<Empire2.Client.UI.LoginUI>();

        // Wire up references via SerializedObject
        var so = new SerializedObject(loginUI);
        so.FindProperty("usernameField").objectReferenceValue =
            usernameInput.GetComponent<UnityEngine.UI.InputField>();
        so.FindProperty("passwordField").objectReferenceValue =
            passwordInput.GetComponent<UnityEngine.UI.InputField>();
        so.FindProperty("loginButton").objectReferenceValue =
            panel.transform.Find("Login Button").GetComponent<UnityEngine.UI.Button>();
        so.FindProperty("registerButton").objectReferenceValue =
            panel.transform.Find("Register Button").GetComponent<UnityEngine.UI.Button>();
        so.FindProperty("statusText").objectReferenceValue =
            panel.transform.Find("Status Text").GetComponent<UnityEngine.UI.Text>();
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[CharacterScenesSetup] Login scene configured.");
    }

    static void SetupCharacterSelectScene()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/CharacterSelect.unity");
        foreach (var go in scene.GetRootGameObjects())
            Object.DestroyImmediate(go);

        // Camera
        var camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        var cam = camObj.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.06f, 0.06f, 0.12f);

        // ========== CHARACTER SELECT CANVAS ==========
        var selectCanvas = CreateCanvas("CharSelect Canvas");

        // Title
        CreateText(selectCanvas.transform, "Title", "SELECT CHARACTER",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -30f), new Vector2(400f, 40f),
            28, TextAnchor.MiddleCenter, new Color(0.9f, 0.8f, 0.5f));

        // Character list panel (left side)
        var listPanel = CreatePanel(selectCanvas.transform, "Character List Panel",
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(30f, 0f), new Vector2(350f, 400f),
            new Color(0.1f, 0.1f, 0.18f, 0.9f));

        // Character list header
        CreateText(listPanel.transform, "List Header", "Your Characters",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -15f), new Vector2(300f, 28f),
            16, TextAnchor.MiddleCenter, Color.white);

        // Scroll content area for character slots
        var scrollContent = new GameObject("Character List Content");
        scrollContent.transform.SetParent(listPanel.transform, false);
        var scRect = scrollContent.AddComponent<RectTransform>();
        scRect.anchorMin = new Vector2(0f, 0f);
        scRect.anchorMax = new Vector2(1f, 1f);
        scRect.offsetMin = new Vector2(10f, 60f);
        scRect.offsetMax = new Vector2(-10f, -45f);
        scrollContent.AddComponent<UnityEngine.UI.VerticalLayoutGroup>().spacing = 4f;

        // Character slot prefab (saved as a prefab)
        CreateCharacterSlotPrefab();

        // Buttons row at bottom of list panel
        var createBtn = CreateButton(listPanel.transform, "Create Button", "Create New",
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f),
            new Vector2(15f, 15f), new Vector2(100f, 32f),
            new Color(0.2f, 0.5f, 0.2f), Color.white);

        var deleteBtn = CreateButton(listPanel.transform, "Delete Button", "Delete",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 15f), new Vector2(100f, 32f),
            new Color(0.5f, 0.15f, 0.15f), Color.white);

        var enterBtn = CreateButton(listPanel.transform, "Enter World Button", "Enter World",
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f),
            new Vector2(-15f, 15f), new Vector2(100f, 32f),
            new Color(0.3f, 0.3f, 0.6f), Color.white);

        // Status text
        var selectStatus = CreateText(selectCanvas.transform, "Status Text", "",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 20f), new Vector2(500f, 24f),
            14, TextAnchor.MiddleCenter, new Color(1f, 0.8f, 0.3f));

        // Wire CharacterSelectUI
        var selectUI = selectCanvas.AddComponent<Empire2.Client.UI.CharacterSelectUI>();
        var sso = new SerializedObject(selectUI);
        sso.FindProperty("characterListParent").objectReferenceValue = scRect;
        sso.FindProperty("characterSlotPrefab").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/UI/CharacterSlot.prefab");
        sso.FindProperty("createButton").objectReferenceValue =
            createBtn.GetComponent<UnityEngine.UI.Button>();
        sso.FindProperty("deleteButton").objectReferenceValue =
            deleteBtn.GetComponent<UnityEngine.UI.Button>();
        sso.FindProperty("enterWorldButton").objectReferenceValue =
            enterBtn.GetComponent<UnityEngine.UI.Button>();
        sso.FindProperty("statusText").objectReferenceValue =
            selectStatus.GetComponent<UnityEngine.UI.Text>();
        sso.ApplyModifiedPropertiesWithoutUndo();

        // ========== CHARACTER CREATE PANEL (initially hidden) ==========
        var createCanvas = CreateCanvas("CharCreate Canvas");
        createCanvas.SetActive(false);

        // Background panel
        var createPanel = CreatePanel(createCanvas.transform, "Create Panel",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(600f, 500f),
            new Color(0.1f, 0.1f, 0.18f, 0.95f));

        // Title
        CreateText(createPanel.transform, "Create Title", "CREATE CHARACTER",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -20f), new Vector2(400f, 36f),
            24, TextAnchor.MiddleCenter, new Color(0.9f, 0.8f, 0.5f));

        // Step 0: Name
        var nameField = CreateInputField(createPanel.transform, "Name Input",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -75f), new Vector2(300f, 32f), "Character name...");

        var nameStatus = CreateText(createPanel.transform, "Name Status", "",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -105f), new Vector2(300f, 20f),
            11, TextAnchor.MiddleCenter, new Color(0.5f, 1f, 0.5f));

        // Step 1: Race grid container
        var racePanel = new GameObject("Race Buttons");
        racePanel.transform.SetParent(createPanel.transform, false);
        var raceRect = racePanel.AddComponent<RectTransform>();
        raceRect.anchorMin = new Vector2(0f, 0.2f);
        raceRect.anchorMax = new Vector2(1f, 0.8f);
        raceRect.offsetMin = new Vector2(20f, 0f);
        raceRect.offsetMax = new Vector2(-20f, 0f);
        var raceGrid = racePanel.AddComponent<UnityEngine.UI.GridLayoutGroup>();
        raceGrid.cellSize = new Vector2(120f, 32f);
        raceGrid.spacing = new Vector2(6f, 4f);
        raceGrid.constraint = UnityEngine.UI.GridLayoutGroup.Constraint.FixedColumnCount;
        raceGrid.constraintCount = 4;

        // Race info text
        var raceInfo = CreateText(createPanel.transform, "Race Info", "",
            new Vector2(0.5f, 0.15f), new Vector2(0.5f, 0.15f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(540f, 40f),
            12, TextAnchor.MiddleCenter, new Color(0.8f, 0.8f, 0.8f));

        // Step 2: Class grid container
        var classPanel = new GameObject("Class Buttons");
        classPanel.transform.SetParent(createPanel.transform, false);
        var classRect = classPanel.AddComponent<RectTransform>();
        classRect.anchorMin = new Vector2(0f, 0.2f);
        classRect.anchorMax = new Vector2(1f, 0.8f);
        classRect.offsetMin = new Vector2(20f, 0f);
        classRect.offsetMax = new Vector2(-20f, 0f);
        var classGrid = classPanel.AddComponent<UnityEngine.UI.GridLayoutGroup>();
        classGrid.cellSize = new Vector2(120f, 32f);
        classGrid.spacing = new Vector2(6f, 4f);
        classGrid.constraint = UnityEngine.UI.GridLayoutGroup.Constraint.FixedColumnCount;
        classGrid.constraintCount = 4;

        // Step 3: Stat allocation
        var statPanel = new GameObject("Stat Panel");
        statPanel.transform.SetParent(createPanel.transform, false);
        var statPanelRect = statPanel.AddComponent<RectTransform>();
        statPanelRect.anchorMin = new Vector2(0.1f, 0.15f);
        statPanelRect.anchorMax = new Vector2(0.9f, 0.8f);
        statPanelRect.offsetMin = Vector2.zero;
        statPanelRect.offsetMax = Vector2.zero;
        var statLayout = statPanel.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
        statLayout.spacing = 6f;
        statLayout.childForceExpandWidth = true;
        statLayout.childForceExpandHeight = false;

        // Remaining points
        var remainingPts = CreateText(createPanel.transform, "Remaining Points", "Points: 30",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -60f), new Vector2(200f, 24f),
            16, TextAnchor.MiddleCenter, new Color(0.5f, 1f, 0.5f));

        // Create stat rows with +/- buttons
        string[] statNames = { "STR", "STA", "AGI", "DEX", "WIS", "CHA" };
        var statTexts = new UnityEngine.UI.Text[6];
        for (int i = 0; i < 6; i++)
        {
            var row = new GameObject($"Stat Row {statNames[i]}");
            row.transform.SetParent(statPanel.transform, false);
            var rowRect = row.AddComponent<RectTransform>();
            rowRect.sizeDelta = new Vector2(0f, 30f);
            var rowLayout = row.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            rowLayout.spacing = 8f;
            rowLayout.childForceExpandWidth = false;
            rowLayout.childForceExpandHeight = true;
            rowLayout.childAlignment = TextAnchor.MiddleCenter;

            // Stat name label
            var label = new GameObject("Label");
            label.transform.SetParent(row.transform, false);
            var lblRect = label.AddComponent<RectTransform>();
            var lblLayout = label.AddComponent<UnityEngine.UI.LayoutElement>();
            lblLayout.preferredWidth = 60f;
            var lblText = label.AddComponent<UnityEngine.UI.Text>();
            lblText.text = statNames[i];
            lblText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            lblText.fontSize = 16;
            lblText.color = Color.white;
            lblText.alignment = TextAnchor.MiddleRight;

            // Minus button
            var minus = CreateLayoutButton(row.transform, $"Minus {i}", "-",
                40f, new Color(0.5f, 0.15f, 0.15f));

            // Value text
            var valObj = new GameObject("Value");
            valObj.transform.SetParent(row.transform, false);
            valObj.AddComponent<RectTransform>();
            var valLayout = valObj.AddComponent<UnityEngine.UI.LayoutElement>();
            valLayout.preferredWidth = 40f;
            var valText = valObj.AddComponent<UnityEngine.UI.Text>();
            valText.text = "0";
            valText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            valText.fontSize = 18;
            valText.color = new Color(1f, 0.9f, 0.5f);
            valText.alignment = TextAnchor.MiddleCenter;
            statTexts[i] = valText;

            // Plus button
            var plus = CreateLayoutButton(row.transform, $"Plus {i}", "+",
                40f, new Color(0.15f, 0.4f, 0.15f));
        }

        // Navigation buttons
        var backBtn = CreateButton(createPanel.transform, "Back Button", "Back",
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f),
            new Vector2(20f, 15f), new Vector2(100f, 36f),
            new Color(0.4f, 0.3f, 0.3f), Color.white);

        var nextBtn = CreateButton(createPanel.transform, "Next Button", "Next",
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f),
            new Vector2(-20f, 15f), new Vector2(100f, 36f),
            new Color(0.3f, 0.3f, 0.6f), Color.white);

        var confirmBtn = CreateButton(createPanel.transform, "Confirm Button", "Create!",
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f),
            new Vector2(-20f, 15f), new Vector2(100f, 36f),
            new Color(0.2f, 0.5f, 0.2f), Color.white);

        // Create status text
        var createStatus = CreateText(createPanel.transform, "Create Status", "",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 55f), new Vector2(400f, 24f),
            12, TextAnchor.MiddleCenter, new Color(1f, 0.8f, 0.3f));

        // Race button prefab for dynamic creation
        CreateRaceClassButtonPrefab();

        // Wire CharacterCreateUI
        var createUI = createCanvas.AddComponent<Empire2.Client.UI.CharacterCreateUI>();
        var cso = new SerializedObject(createUI);
        cso.FindProperty("nameField").objectReferenceValue =
            nameField.GetComponent<UnityEngine.UI.InputField>();
        cso.FindProperty("nameStatusText").objectReferenceValue =
            nameStatus.GetComponent<UnityEngine.UI.Text>();
        cso.FindProperty("raceButtonParent").objectReferenceValue = raceRect;
        cso.FindProperty("raceButtonPrefab").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/UI/RaceClassButton.prefab");
        cso.FindProperty("raceInfoText").objectReferenceValue =
            raceInfo.GetComponent<UnityEngine.UI.Text>();
        cso.FindProperty("classButtonParent").objectReferenceValue = classRect;
        cso.FindProperty("classButtonPrefab").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/UI/RaceClassButton.prefab");
        cso.FindProperty("remainingPointsText").objectReferenceValue =
            remainingPts.GetComponent<UnityEngine.UI.Text>();

        // Wire stat value texts array
        var statArrayProp = cso.FindProperty("statValueTexts");
        statArrayProp.arraySize = 6;
        for (int i = 0; i < 6; i++)
            statArrayProp.GetArrayElementAtIndex(i).objectReferenceValue = statTexts[i];

        cso.FindProperty("nextButton").objectReferenceValue =
            nextBtn.GetComponent<UnityEngine.UI.Button>();
        cso.FindProperty("backButton").objectReferenceValue =
            backBtn.GetComponent<UnityEngine.UI.Button>();
        cso.FindProperty("confirmButton").objectReferenceValue =
            confirmBtn.GetComponent<UnityEngine.UI.Button>();
        cso.FindProperty("statusText").objectReferenceValue =
            createStatus.GetComponent<UnityEngine.UI.Text>();
        cso.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[CharacterScenesSetup] CharacterSelect scene configured.");
    }

    // ==================== PREFAB HELPERS ====================

    static void CreateCharacterSlotPrefab()
    {
        var path = "Assets/_Project/Prefabs/UI/CharacterSlot.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) return;

        var slot = new GameObject("CharacterSlot");
        var rect = slot.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(0f, 40f);

        var img = slot.AddComponent<UnityEngine.UI.Image>();
        img.color = new Color(0.18f, 0.18f, 0.28f, 0.9f);

        slot.AddComponent<UnityEngine.UI.Button>().colors = new UnityEngine.UI.ColorBlock
        {
            normalColor = new Color(0.18f, 0.18f, 0.28f),
            highlightedColor = new Color(0.25f, 0.25f, 0.4f),
            pressedColor = new Color(0.15f, 0.15f, 0.25f),
            selectedColor = new Color(0.3f, 0.3f, 0.5f),
            disabledColor = new Color(0.1f, 0.1f, 0.1f),
            colorMultiplier = 1f,
            fadeDuration = 0.1f
        };

        var textObj = new GameObject("Text");
        textObj.transform.SetParent(slot.transform, false);
        var textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(12f, 2f);
        textRect.offsetMax = new Vector2(-12f, -2f);
        var text = textObj.AddComponent<UnityEngine.UI.Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 14;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleLeft;

        var layout = slot.AddComponent<UnityEngine.UI.LayoutElement>();
        layout.preferredHeight = 40f;

        PrefabUtility.SaveAsPrefabAsset(slot, path);
        Object.DestroyImmediate(slot);
        Debug.Log("[CharacterScenesSetup] Created CharacterSlot prefab.");
    }

    static void CreateRaceClassButtonPrefab()
    {
        var path = "Assets/_Project/Prefabs/UI/RaceClassButton.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) return;

        var btn = new GameObject("RaceClassButton");
        btn.AddComponent<RectTransform>();

        var img = btn.AddComponent<UnityEngine.UI.Image>();
        img.color = new Color(0.2f, 0.2f, 0.35f);

        btn.AddComponent<UnityEngine.UI.Button>().colors = new UnityEngine.UI.ColorBlock
        {
            normalColor = new Color(0.2f, 0.2f, 0.35f),
            highlightedColor = new Color(0.3f, 0.3f, 0.5f),
            pressedColor = new Color(0.15f, 0.15f, 0.25f),
            selectedColor = new Color(0.35f, 0.35f, 0.55f),
            disabledColor = new Color(0.1f, 0.1f, 0.1f),
            colorMultiplier = 1f,
            fadeDuration = 0.1f
        };

        var textObj = new GameObject("Text");
        textObj.transform.SetParent(btn.transform, false);
        var textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        var text = textObj.AddComponent<UnityEngine.UI.Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 13;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;

        PrefabUtility.SaveAsPrefabAsset(btn, path);
        Object.DestroyImmediate(btn);
        Debug.Log("[CharacterScenesSetup] Created RaceClassButton prefab.");
    }

    // ==================== UI HELPERS ====================

    static GameObject CreateCanvas(string name)
    {
        var obj = new GameObject(name);
        var canvas = obj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = obj.AddComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        obj.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        // EventSystem
        if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        return obj;
    }

    static GameObject CreatePanel(Transform parent, string name,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 pos, Vector2 size, Color color)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;
        var img = obj.AddComponent<UnityEngine.UI.Image>();
        img.color = color;

        // Add outline
        var outline = obj.AddComponent<UnityEngine.UI.Outline>();
        outline.effectColor = new Color(0.3f, 0.3f, 0.5f, 0.5f);
        outline.effectDistance = new Vector2(1f, -1f);

        return obj;
    }

    static GameObject CreateText(Transform parent, string name, string content,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 pos, Vector2 size, int fontSize, TextAnchor align, Color color)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;
        var txt = obj.AddComponent<UnityEngine.UI.Text>();
        txt.text = content;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = fontSize;
        txt.alignment = align;
        txt.color = color;
        return obj;
    }

    static GameObject CreateButton(Transform parent, string name, string label,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 pos, Vector2 size, Color bgColor, Color textColor)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;
        var img = obj.AddComponent<UnityEngine.UI.Image>();
        img.color = bgColor;
        var btn = obj.AddComponent<UnityEngine.UI.Button>();
        btn.colors = new UnityEngine.UI.ColorBlock
        {
            normalColor = bgColor,
            highlightedColor = bgColor * 1.2f,
            pressedColor = bgColor * 0.8f,
            selectedColor = bgColor * 1.1f,
            disabledColor = new Color(0.2f, 0.2f, 0.2f),
            colorMultiplier = 1f,
            fadeDuration = 0.1f
        };

        var textObj = new GameObject("Text");
        textObj.transform.SetParent(obj.transform, false);
        var textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        var txt = textObj.AddComponent<UnityEngine.UI.Text>();
        txt.text = label;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 14;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = textColor;

        return obj;
    }

    static GameObject CreateInputField(Transform parent, string name,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 pos, Vector2 size, string placeholder)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;

        var img = obj.AddComponent<UnityEngine.UI.Image>();
        img.color = new Color(0.15f, 0.15f, 0.22f);

        // Text child
        var textObj = new GameObject("Text");
        textObj.transform.SetParent(obj.transform, false);
        var textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(8f, 2f);
        textRect.offsetMax = new Vector2(-8f, -2f);
        var text = textObj.AddComponent<UnityEngine.UI.Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 14;
        text.color = Color.white;
        text.supportRichText = false;

        // Placeholder child
        var phObj = new GameObject("Placeholder");
        phObj.transform.SetParent(obj.transform, false);
        var phRect = phObj.AddComponent<RectTransform>();
        phRect.anchorMin = Vector2.zero;
        phRect.anchorMax = Vector2.one;
        phRect.offsetMin = new Vector2(8f, 2f);
        phRect.offsetMax = new Vector2(-8f, -2f);
        var phText = phObj.AddComponent<UnityEngine.UI.Text>();
        phText.text = placeholder;
        phText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        phText.fontSize = 14;
        phText.fontStyle = FontStyle.Italic;
        phText.color = new Color(0.5f, 0.5f, 0.6f);

        var inputField = obj.AddComponent<UnityEngine.UI.InputField>();
        inputField.textComponent = text;
        inputField.placeholder = phText;

        return obj;
    }

    static GameObject CreateLayoutButton(Transform parent, string name, string label,
        float width, Color color)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        obj.AddComponent<RectTransform>();
        var layout = obj.AddComponent<UnityEngine.UI.LayoutElement>();
        layout.preferredWidth = width;
        var img = obj.AddComponent<UnityEngine.UI.Image>();
        img.color = color;
        obj.AddComponent<UnityEngine.UI.Button>();

        var textObj = new GameObject("Text");
        textObj.transform.SetParent(obj.transform, false);
        var textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        var txt = textObj.AddComponent<UnityEngine.UI.Text>();
        txt.text = label;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 18;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;

        return obj;
    }
}

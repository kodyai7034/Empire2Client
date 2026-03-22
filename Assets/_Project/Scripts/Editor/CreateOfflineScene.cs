#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Creates the Offline scene with all pre-game UI panels, services, and NetworkManager.
/// Run via Empire2 > Create Offline Scene.
/// Builds real UI elements and wires all SerializeField references.
/// </summary>
public static class CreateOfflineScene
{
    static readonly Color BgDark = new Color(0.06f, 0.06f, 0.1f, 0.95f);
    static readonly Color BgPanel = new Color(0.1f, 0.1f, 0.17f, 0.95f);
    static readonly Color Gold = new Color(0.9f, 0.8f, 0.5f);
    static readonly Color TextMuted = new Color(0.7f, 0.7f, 0.6f);
    static readonly Color BtnGreen = new Color(0.2f, 0.45f, 0.2f);
    static readonly Color BtnBlue = new Color(0.3f, 0.3f, 0.5f);
    static readonly Color BtnRed = new Color(0.5f, 0.2f, 0.2f);

    [MenuItem("Empire2/Create Offline Scene")]
    public static void Create()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // ── Camera ──
        var camObj = new GameObject("OfflineCamera");
        camObj.tag = "MainCamera";
        var cam = camObj.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.05f, 0.12f);

        // EventSystem is created at runtime by ClientStateManager (DontDestroyOnLoad).
        // Do NOT bake one into the scene — causes duplicates on scene transitions.

        // ── NetworkManager ──
        var nmObj = new GameObject("NetworkManager");
        var transport = nmObj.AddComponent<kcp2k.KcpTransport>();
        nmObj.AddComponent<Mirror.SceneInterestManagement>();
        var gnm = nmObj.AddComponent<Empire2.GameNetworkManager>();
        var auth = nmObj.AddComponent<Empire2.Server.ServerAuthenticator>();
        nmObj.AddComponent<Empire2.Server.Persistence.SupabaseDataAccessProvider>();
        nmObj.AddComponent<Empire2.Server.ServerCharacterManager>();
        nmObj.AddComponent<Empire2.Server.ServerGameManager>();
        nmObj.AddComponent<Empire2.Server.ServerHeartbeat>();
        nmObj.AddComponent<Empire2.Server.MobSpawner>();

        // Wire transport + authenticator + player prefab
        var nmSo = new SerializedObject(gnm);
        nmSo.FindProperty("transport").objectReferenceValue = transport;
        nmSo.FindProperty("authenticator").objectReferenceValue = auth;
        var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Player.prefab");
        var ppProp = nmSo.FindProperty("playerPrefab");
        if (ppProp != null) ppProp.objectReferenceValue = playerPrefab;

        // Register network-spawnable prefabs (Mob, PlayerCorpse, Soulbinder)
        var spawnPrefabs = nmSo.FindProperty("spawnPrefabs");
        if (spawnPrefabs != null)
        {
            spawnPrefabs.ClearArray();
            string[] prefabPaths = {
                "Assets/_Project/Prefabs/Mob.prefab",
                "Assets/_Project/Prefabs/PlayerCorpse.prefab",
                "Assets/_Project/Prefabs/SoulbinderNPC.prefab"
            };
            foreach (var path in prefabPaths)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab != null)
                {
                    int idx = spawnPrefabs.arraySize;
                    spawnPrefabs.InsertArrayElementAtIndex(idx);
                    spawnPrefabs.GetArrayElementAtIndex(idx).objectReferenceValue = prefab;
                }
            }
        }

        nmSo.ApplyModifiedPropertiesWithoutUndo();

        // ── ClientServices ──
        var svcObj = new GameObject("ClientServices");
        svcObj.AddComponent<Empire2.Client.Services.ClientAuthService>();
        svcObj.AddComponent<Empire2.Client.Services.ClientCharacterService>();
        svcObj.AddComponent<Empire2.Client.Services.ServerListService>();
        svcObj.AddComponent<Empire2.Client.Services.ChatService>();
        svcObj.AddComponent<Empire2.Client.Services.ClientWeatherService>();
        svcObj.AddComponent<Empire2.Client.Services.ClientInventoryService>();
        svcObj.AddComponent<Empire2.Client.Services.ClientGroupService>();
        svcObj.AddComponent<Empire2.Client.Services.ClientQuestService>();
        svcObj.AddComponent<Empire2.Client.Services.ClientGuildService>();
        svcObj.AddComponent<Empire2.Client.Services.ClientTradeService>();
        svcObj.AddComponent<Empire2.Client.Services.ClientSocialService>();
        svcObj.AddComponent<Empire2.Client.Services.ClientShopService>();
        svcObj.AddComponent<Empire2.Client.Services.ClientCraftingService>();
        svcObj.AddComponent<Empire2.Client.Services.ClientCorpseService>();

        // ── ClientStateManager ──
        var csmObj = new GameObject("ClientStateManager");
        var csm = csmObj.AddComponent<Empire2.Client.ClientStateManager>();

        // ── GameplayUIManager ──
        var guiMgrObj = new GameObject("GameplayUIManager");
        guiMgrObj.AddComponent<Empire2.Client.GameplayUIManager>();

        // ── UI Canvas ──
        var canvasObj = new GameObject("OfflineCanvas");
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        var scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        // ── Create Panels ──
        var loginPanel = CreatePanel(canvasObj.transform, "LoginPanel", true);
        var serverSelectPanel = CreatePanel(canvasObj.transform, "ServerSelectPanel", false);
        var charSelectPanel = CreatePanel(canvasObj.transform, "CharacterSelectPanel", false);
        var charCreatePanel = CreatePanel(canvasObj.transform, "CharacterCreatePanel", false);
        var loadingPanel = CreatePanel(canvasObj.transform, "LoadingPanel", false);

        // ── Build Panel Contents ──
        BuildLoginPanel(loginPanel);
        BuildServerSelectPanel(serverSelectPanel);
        BuildCharacterSelectPanel(charSelectPanel, charCreatePanel);
        BuildCharacterCreatePanel(charCreatePanel, charSelectPanel);
        BuildLoadingPanel(loadingPanel);

        // ── Wire ClientStateManager ──
        var csmSo = new SerializedObject(csm);
        csmSo.FindProperty("loginPanel").objectReferenceValue = loginPanel;
        csmSo.FindProperty("serverSelectPanel").objectReferenceValue = serverSelectPanel;
        csmSo.FindProperty("characterSelectPanel").objectReferenceValue = charSelectPanel;
        csmSo.FindProperty("characterCreatePanel").objectReferenceValue = charCreatePanel;
        csmSo.FindProperty("loadingPanel").objectReferenceValue = loadingPanel;
        csmSo.FindProperty("offlineCamera").objectReferenceValue = cam;
        csmSo.FindProperty("offlineCanvas").objectReferenceValue = canvas;
        csmSo.ApplyModifiedPropertiesWithoutUndo();

        // ── Save ──
        var scenePath = "Assets/_Project/Scenes/Offline.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        AddSceneToBuildSettings(scenePath, 0);
        Debug.Log("[OfflineScene] Created Offline.unity with fully wired UI panels.");
    }

    // ================================================================
    // LOGIN PANEL
    // ================================================================
    static void BuildLoginPanel(GameObject panel)
    {
        // Title
        MakeText(panel.transform, "Title", "EMPIRE 2", 36, Gold, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-150, -70), new Vector2(150, -15));
        MakeText(panel.transform, "Subtitle", "A Fantasy MMORPG", 14, new Color(0.6f, 0.6f, 0.7f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-100, -92), new Vector2(100, -72));

        // Login sub-panel (center)
        var lp = MakePanel(panel.transform, "Login Sub", BgPanel,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-170, -120), new Vector2(170, 120));

        MakeText(lp.transform, "Header", "LOGIN", 20, Gold, TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(10, -35), new Vector2(-10, -10));

        MakeText(lp.transform, "EL", "Email", 12, TextMuted, TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, -55), new Vector2(-20, -40));
        var loginEmail = MakeInputField(lp.transform, "Login Email", "email@example.com",
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, -82), new Vector2(-20, -57));

        MakeText(lp.transform, "PL", "Password", 12, TextMuted, TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, -95), new Vector2(-20, -80));
        var loginPass = MakeInputField(lp.transform, "Login Password", "Password",
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, -122), new Vector2(-20, -97));
        loginPass.GetComponent<InputField>().contentType = InputField.ContentType.Password;

        var loginBtn = MakeButton(lp.transform, "Login Button", "Login", BtnGreen, Color.white, 14,
            new Vector2(0, 0), new Vector2(0.48f, 0), new Vector2(20, 50), new Vector2(-5, 82));
        var showRegBtn = MakeButton(lp.transform, "Show Register", "Create Account", BtnBlue, Color.white, 14,
            new Vector2(0.52f, 0), new Vector2(1, 0), new Vector2(5, 50), new Vector2(-20, 82));
        var loginStatus = MakeText(lp.transform, "Login Status", "", 12, new Color(1f, 0.7f, 0.3f), TextAnchor.MiddleCenter,
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(10, 15), new Vector2(-10, 45));

        // Register sub-panel (hidden by default)
        var rp = MakePanel(panel.transform, "Register Sub", BgPanel,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-190, -190), new Vector2(190, 190));
        rp.SetActive(false);

        MakeText(rp.transform, "Header", "CREATE ACCOUNT", 20, Gold, TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(10, -35), new Vector2(-10, -10));

        float y = -45f;
        MakeText(rp.transform, "REL", "Email", 11, TextMuted, TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, y - 14), new Vector2(-20, y));
        var regEmail = MakeInputField(rp.transform, "Reg Email", "email@example.com",
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, y - 38), new Vector2(-20, y - 16));

        y -= 50f;
        MakeText(rp.transform, "RDL", "Display Name", 11, TextMuted, TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, y - 14), new Vector2(-20, y));
        var regDisplay = MakeInputField(rp.transform, "Reg Display Name", "Choose a display name",
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, y - 38), new Vector2(-20, y - 16));

        y -= 50f;
        MakeText(rp.transform, "RPL", "Password", 11, TextMuted, TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, y - 14), new Vector2(-20, y));
        var regPass = MakeInputField(rp.transform, "Reg Password", "At least 6 characters",
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, y - 38), new Vector2(-20, y - 16));
        regPass.GetComponent<InputField>().contentType = InputField.ContentType.Password;

        y -= 50f;
        MakeText(rp.transform, "RCL", "Confirm Password", 11, TextMuted, TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, y - 14), new Vector2(-20, y));
        var regConfirm = MakeInputField(rp.transform, "Reg Confirm", "Re-enter password",
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, y - 38), new Vector2(-20, y - 16));
        regConfirm.GetComponent<InputField>().contentType = InputField.ContentType.Password;

        var regBtn = MakeButton(rp.transform, "Register Button", "Create Account", BtnGreen, Color.white, 14,
            new Vector2(0, 0), new Vector2(0.48f, 0), new Vector2(20, 20), new Vector2(-5, 52));
        var backBtn = MakeButton(rp.transform, "Back To Login", "Back to Login", BtnRed, Color.white, 14,
            new Vector2(0.52f, 0), new Vector2(1, 0), new Vector2(5, 20), new Vector2(-20, 52));
        var regStatus = MakeText(rp.transform, "Register Status", "", 12, new Color(1f, 0.7f, 0.3f), TextAnchor.MiddleCenter,
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(10, -2), new Vector2(-10, 16));

        // Wire LoginUI
        var loginUI = panel.AddComponent<Empire2.Client.UI.LoginUI>();
        var so = new SerializedObject(loginUI);
        so.FindProperty("loginPanel").objectReferenceValue = lp;
        so.FindProperty("loginEmail").objectReferenceValue = loginEmail.GetComponent<InputField>();
        so.FindProperty("loginPassword").objectReferenceValue = loginPass.GetComponent<InputField>();
        so.FindProperty("loginButton").objectReferenceValue = loginBtn.GetComponent<Button>();
        so.FindProperty("showRegisterButton").objectReferenceValue = showRegBtn.GetComponent<Button>();
        so.FindProperty("loginStatus").objectReferenceValue = loginStatus.GetComponent<Text>();
        so.FindProperty("registerPanel").objectReferenceValue = rp;
        so.FindProperty("regEmail").objectReferenceValue = regEmail.GetComponent<InputField>();
        so.FindProperty("regPassword").objectReferenceValue = regPass.GetComponent<InputField>();
        so.FindProperty("regPasswordConfirm").objectReferenceValue = regConfirm.GetComponent<InputField>();
        so.FindProperty("regDisplayName").objectReferenceValue = regDisplay.GetComponent<InputField>();
        so.FindProperty("registerButton").objectReferenceValue = regBtn.GetComponent<Button>();
        so.FindProperty("backToLoginButton").objectReferenceValue = backBtn.GetComponent<Button>();
        so.FindProperty("registerStatus").objectReferenceValue = regStatus.GetComponent<Text>();
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ================================================================
    // SERVER SELECT PANEL
    // ================================================================
    static void BuildServerSelectPanel(GameObject panel)
    {
        MakeText(panel.transform, "Header", "SELECT SERVER", 24, Gold, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-150, -50), new Vector2(150, -15));

        // Server list parent with vertical layout
        var listParent = new GameObject("ServerListParent");
        listParent.transform.SetParent(panel.transform, false);
        var lr = listParent.AddComponent<RectTransform>();
        lr.anchorMin = new Vector2(0.2f, 0.3f); lr.anchorMax = new Vector2(0.8f, 0.85f);
        lr.offsetMin = Vector2.zero; lr.offsetMax = Vector2.zero;
        var vlg = listParent.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 5; vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
        vlg.childControlHeight = false; vlg.childControlWidth = true;

        // Server entry prefab (created inline, set inactive)
        var entryPrefab = new GameObject("ServerEntryPrefab");
        entryPrefab.transform.SetParent(panel.transform, false);
        var er = entryPrefab.AddComponent<RectTransform>();
        er.sizeDelta = new Vector2(0, 40);
        entryPrefab.AddComponent<Image>().color = new Color(0.12f, 0.12f, 0.2f);
        entryPrefab.AddComponent<Button>();
        // 4 child texts: name, status, population, region
        MakeText(entryPrefab.transform, "Name", "Server", 14, Color.white, TextAnchor.MiddleLeft,
            new Vector2(0, 0), new Vector2(0.4f, 1), new Vector2(10, 0), new Vector2(0, 0));
        MakeText(entryPrefab.transform, "Status", "Online", 12, Color.green, TextAnchor.MiddleCenter,
            new Vector2(0.4f, 0), new Vector2(0.6f, 1), Vector2.zero, Vector2.zero);
        MakeText(entryPrefab.transform, "Population", "0/100", 12, TextMuted, TextAnchor.MiddleCenter,
            new Vector2(0.6f, 0), new Vector2(0.8f, 1), Vector2.zero, Vector2.zero);
        MakeText(entryPrefab.transform, "Region", "US-West", 12, TextMuted, TextAnchor.MiddleCenter,
            new Vector2(0.8f, 0), new Vector2(1, 1), Vector2.zero, Vector2.zero);
        entryPrefab.SetActive(false);

        var statusText = MakeText(panel.transform, "Status", "", 13, new Color(1f, 0.7f, 0.3f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-200, 70), new Vector2(200, 95));
        var refreshBtn = MakeButton(panel.transform, "Refresh", "Refresh", BtnBlue, Color.white, 13,
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-60, 25), new Vector2(60, 55));

        // Wire ServerSelectUI
        var ssui = panel.AddComponent<Empire2.Client.UI.ServerSelectUI>();
        var so = new SerializedObject(ssui);
        so.FindProperty("serverListParent").objectReferenceValue = listParent.transform;
        so.FindProperty("serverEntryPrefab").objectReferenceValue = entryPrefab;
        so.FindProperty("statusText").objectReferenceValue = statusText.GetComponent<Text>();
        so.FindProperty("refreshButton").objectReferenceValue = refreshBtn.GetComponent<Button>();
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ================================================================
    // CHARACTER SELECT PANEL
    // ================================================================
    static void BuildCharacterSelectPanel(GameObject panel, GameObject createPanel)
    {
        MakeText(panel.transform, "Header", "SELECT CHARACTER", 24, Gold, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-150, -50), new Vector2(150, -15));

        // 6 character slots
        var slots = new Button[6];
        var texts = new Text[6];
        for (int i = 0; i < 6; i++)
        {
            float slotY = 0.82f - i * 0.1f;
            var slotObj = MakeButton(panel.transform, $"Slot {i}", "Empty", new Color(0.12f, 0.12f, 0.2f), Color.white, 13,
                new Vector2(0.15f, slotY - 0.08f), new Vector2(0.7f, slotY), Vector2.zero, Vector2.zero);
            slots[i] = slotObj.GetComponent<Button>();
            texts[i] = slotObj.GetComponentInChildren<Text>();
        }

        var enterBtn = MakeButton(panel.transform, "Enter World", "Enter World", BtnGreen, Color.white, 14,
            new Vector2(0.75f, 0.5f), new Vector2(0.92f, 0.58f), Vector2.zero, Vector2.zero);
        var deleteBtn = MakeButton(panel.transform, "Delete", "Delete", BtnRed, Color.white, 13,
            new Vector2(0.75f, 0.4f), new Vector2(0.92f, 0.48f), Vector2.zero, Vector2.zero);
        // Create New button — triggers state transition (not direct panel toggle)
        MakeButton(panel.transform, "Create New", "Create New", BtnBlue, Color.white, 13,
            new Vector2(0.75f, 0.3f), new Vector2(0.92f, 0.38f), Vector2.zero, Vector2.zero);

        var statusText = MakeText(panel.transform, "Status", "", 13, new Color(1f, 0.7f, 0.3f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-200, 15), new Vector2(200, 40));

        var modelSpawn = new GameObject("ModelSpawnPoint");
        modelSpawn.transform.SetParent(panel.transform, false);
        modelSpawn.transform.localPosition = new Vector3(3f, -1f, 5f);

        // Wire CharacterSelectUI
        var csui = panel.AddComponent<Empire2.Client.UI.CharacterSelectUI>();
        var so = new SerializedObject(csui);

        // Wire slot arrays
        var slotsProp = so.FindProperty("characterSlots");
        slotsProp.arraySize = 6;
        for (int i = 0; i < 6; i++)
            slotsProp.GetArrayElementAtIndex(i).objectReferenceValue = slots[i];

        var textsProp = so.FindProperty("slotTexts");
        textsProp.arraySize = 6;
        for (int i = 0; i < 6; i++)
            textsProp.GetArrayElementAtIndex(i).objectReferenceValue = texts[i];

        so.FindProperty("enterWorldButton").objectReferenceValue = enterBtn.GetComponent<Button>();
        so.FindProperty("deleteButton").objectReferenceValue = deleteBtn.GetComponent<Button>();
        so.FindProperty("statusText").objectReferenceValue = statusText.GetComponent<Text>();
        so.FindProperty("characterCreatePanel").objectReferenceValue = createPanel;
        so.FindProperty("modelSpawnPoint").objectReferenceValue = modelSpawn.transform;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ================================================================
    // CHARACTER CREATE PANEL
    // ================================================================
    static void BuildCharacterCreatePanel(GameObject panel, GameObject selectPanel)
    {
        // EQ-style layout: left column (race+class), center (model preview), right column (stats)

        // Title
        MakeText(panel.transform, "Title", "CHARACTER CREATION", 24, Gold, TextAnchor.MiddleCenter,
            new Vector2(0.25f, 1), new Vector2(0.75f, 1), new Vector2(0, -40), new Vector2(0, -8));

        // ===== LEFT COLUMN (Name + Race + Class) =====
        var leftCol = MakePanel(panel.transform, "Left Column", new Color(0.07f, 0.07f, 0.12f, 0.92f),
            new Vector2(0, 0.04f), new Vector2(0.22f, 0.95f), new Vector2(6, 0), new Vector2(0, 0));

        // Name
        MakeText(leftCol.transform, "Name Label", "Name", 11, TextMuted, TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(8, -18), new Vector2(-8, -4));
        var nameInput = MakeInputField(leftCol.transform, "Name Input", "Enter name...",
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(8, -40), new Vector2(-8, -20));
        var nameStatus = MakeText(leftCol.transform, "Name Status", "", 10, new Color(0.5f, 0.9f, 0.5f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(8, -54), new Vector2(-8, -42));

        // Race header + 2-column grid
        MakeText(leftCol.transform, "Race Header", "RACE", 13, Gold, TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(8, -70), new Vector2(-8, -56));
        var raceGrid = new GameObject("Race Buttons");
        raceGrid.transform.SetParent(leftCol.transform, false);
        var raceRect = raceGrid.AddComponent<RectTransform>();
        raceRect.anchorMin = new Vector2(0, 0.42f); raceRect.anchorMax = new Vector2(1, 0.88f);
        raceRect.offsetMin = new Vector2(6, 0); raceRect.offsetMax = new Vector2(-6, -16);
        var raceLayout = raceGrid.AddComponent<GridLayoutGroup>();
        raceLayout.cellSize = new Vector2(95, 22); raceLayout.spacing = new Vector2(3, 2);
        raceLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount; raceLayout.constraintCount = 2;

        // Class header + 2-column grid
        var classHeader = MakeText(leftCol.transform, "Class Header", "CLASS", 13, Gold, TextAnchor.MiddleLeft,
            new Vector2(0, 0.38f), new Vector2(1, 0.42f), new Vector2(8, 0), new Vector2(-8, 0));
        var classGrid = new GameObject("Class Buttons");
        classGrid.transform.SetParent(leftCol.transform, false);
        var classRect = classGrid.AddComponent<RectTransform>();
        classRect.anchorMin = new Vector2(0, 0.02f); classRect.anchorMax = new Vector2(1, 0.38f);
        classRect.offsetMin = new Vector2(6, 0); classRect.offsetMax = new Vector2(-6, -4);
        var classLayout = classGrid.AddComponent<GridLayoutGroup>();
        classLayout.cellSize = new Vector2(95, 22); classLayout.spacing = new Vector2(3, 2);
        classLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount; classLayout.constraintCount = 2;

        // ===== BUTTON PREFAB (shared for race + class) =====
        var btnPrefab = CreateInlineButtonPrefab(panel.transform);

        // ===== RIGHT COLUMN (Stats) =====
        var rightCol = MakePanel(panel.transform, "Right Column", new Color(0.07f, 0.07f, 0.12f, 0.92f),
            new Vector2(0.78f, 0.04f), new Vector2(1, 0.95f), new Vector2(0, 0), new Vector2(-6, 0));

        MakeText(rightCol.transform, "Stats Header", "ATTRIBUTES", 13, Gold, TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(4, -20), new Vector2(-4, -4));
        var remainingPts = MakeText(rightCol.transform, "Remaining Points", "Bonus Points: 30", 12,
            new Color(0.4f, 0.9f, 0.4f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(4, -38), new Vector2(-4, -22));

        // Column headers
        float hdrY = -42f;
        MakeText(rightCol.transform, "H_Stat", "STAT", 10, new Color(0.6f, 0.6f, 0.5f), TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(0.22f, 1), new Vector2(6, hdrY - 14), new Vector2(0, hdrY));
        MakeText(rightCol.transform, "H_Base", "BASE", 10, new Color(0.6f, 0.6f, 0.5f), TextAnchor.MiddleCenter,
            new Vector2(0.22f, 1), new Vector2(0.42f, 1), new Vector2(0, hdrY - 14), new Vector2(0, hdrY));
        MakeText(rightCol.transform, "H_Bon", "+/-", 10, new Color(0.6f, 0.6f, 0.5f), TextAnchor.MiddleCenter,
            new Vector2(0.42f, 1), new Vector2(0.78f, 1), new Vector2(0, hdrY - 14), new Vector2(0, hdrY));
        MakeText(rightCol.transform, "H_Tot", "TOTAL", 10, new Color(0.6f, 0.6f, 0.5f), TextAnchor.MiddleCenter,
            new Vector2(0.78f, 1), new Vector2(1, 1), new Vector2(0, hdrY - 14), new Vector2(-4, hdrY));

        // Stat rows (7 stats with alternating row colors)
        string[] statNames = { "STR", "STA", "AGI", "DEX", "INT", "WIS", "CHA" };
        var labels = new Text[7]; var bases = new Text[7]; var bonuses = new Text[7];
        var totals = new Text[7]; var plusBtns = new Button[7]; var minusBtns = new Button[7];
        float rowStart = -60f; float rowH = 28f;

        for (int i = 0; i < 7; i++)
        {
            float y = rowStart - i * rowH;
            if (i % 2 == 0)
                MakePanel(rightCol.transform, $"RowBg_{i}", new Color(0.1f, 0.1f, 0.16f, 0.4f),
                    new Vector2(0, 1), new Vector2(1, 1), new Vector2(3, y - rowH), new Vector2(-3, y));

            labels[i] = MakeText(rightCol.transform, $"SL_{i}", statNames[i], 13,
                new Color(0.9f, 0.85f, 0.6f), TextAnchor.MiddleLeft,
                new Vector2(0, 1), new Vector2(0.22f, 1), new Vector2(6, y - rowH), new Vector2(0, y)).GetComponent<Text>();
            bases[i] = MakeText(rightCol.transform, $"SB_{i}", "-", 13,
                new Color(0.65f, 0.65f, 0.65f), TextAnchor.MiddleCenter,
                new Vector2(0.22f, 1), new Vector2(0.42f, 1), new Vector2(0, y - rowH), new Vector2(0, y)).GetComponent<Text>();
            minusBtns[i] = MakeButton(rightCol.transform, $"Min_{i}", "-",
                new Color(0.4f, 0.12f, 0.12f), Color.white, 14,
                new Vector2(0.42f, 1), new Vector2(0.42f, 1), new Vector2(2, y - rowH + 3), new Vector2(22, y - 3)).GetComponent<Button>();
            bonuses[i] = MakeText(rightCol.transform, $"SBon_{i}", "0", 13,
                new Color(0.3f, 0.9f, 0.3f), TextAnchor.MiddleCenter,
                new Vector2(0.55f, 1), new Vector2(0.68f, 1), new Vector2(0, y - rowH), new Vector2(0, y)).GetComponent<Text>();
            plusBtns[i] = MakeButton(rightCol.transform, $"Plus_{i}", "+",
                new Color(0.12f, 0.32f, 0.12f), Color.white, 14,
                new Vector2(0.68f, 1), new Vector2(0.68f, 1), new Vector2(2, y - rowH + 3), new Vector2(22, y - 3)).GetComponent<Button>();
            totals[i] = MakeText(rightCol.transform, $"ST_{i}", "-", 14, Color.white, TextAnchor.MiddleCenter,
                new Vector2(0.78f, 1), new Vector2(1, 1), new Vector2(0, y - rowH), new Vector2(-4, y)).GetComponent<Text>();
        }

        // ===== BOTTOM BAR =====
        var statusText = MakeText(panel.transform, "Status Text", "Select a race to begin", 12,
            new Color(0.9f, 0.8f, 0.4f), TextAnchor.MiddleLeft,
            new Vector2(0, 0), new Vector2(0.6f, 0.04f), new Vector2(15, 0), new Vector2(0, 0));
        var backBtn = MakeButton(panel.transform, "Back Button", "Back",
            new Color(0.35f, 0.22f, 0.18f), Color.white, 13,
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(-220, 6), new Vector2(-125, 34));
        var createBtn = MakeButton(panel.transform, "Create Button", "Create Character",
            new Color(0.18f, 0.38f, 0.18f), Color.white, 13,
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(-120, 6), new Vector2(-8, 34));

        // Model spawn point
        var modelSpawn = new GameObject("ModelSpawnPoint");
        modelSpawn.transform.SetParent(panel.transform, false);
        modelSpawn.transform.localPosition = new Vector3(0f, -0.5f, 3.5f);
        modelSpawn.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

        // ===== WIRE CharacterCreateUI =====
        var ccui = panel.AddComponent<Empire2.Client.UI.CharacterCreateUI>();
        var so = new SerializedObject(ccui);
        so.FindProperty("nameField").objectReferenceValue = nameInput.GetComponent<InputField>();
        so.FindProperty("nameStatusText").objectReferenceValue = nameStatus.GetComponent<Text>();
        so.FindProperty("raceButtonParent").objectReferenceValue = raceRect;
        so.FindProperty("raceButtonPrefab").objectReferenceValue = btnPrefab;
        so.FindProperty("classButtonParent").objectReferenceValue = classRect;
        so.FindProperty("classButtonPrefab").objectReferenceValue = btnPrefab;
        so.FindProperty("classHeaderText").objectReferenceValue = classHeader.GetComponent<Text>();
        so.FindProperty("remainingPointsText").objectReferenceValue = remainingPts.GetComponent<Text>();
        so.FindProperty("modelSpawnPoint").objectReferenceValue = modelSpawn.transform;
        so.FindProperty("characterSelectPanel").objectReferenceValue = selectPanel;
        so.FindProperty("createButton").objectReferenceValue = createBtn.GetComponent<Button>();
        so.FindProperty("backButton").objectReferenceValue = backBtn.GetComponent<Button>();
        so.FindProperty("statusText").objectReferenceValue = statusText.GetComponent<Text>();

        WireArray(so, "statLabelTexts", labels);
        WireArray(so, "statBaseTexts", bases);
        WireArray(so, "statBonusTexts", bonuses);
        WireArray(so, "statTotalTexts", totals);
        WireArray(so, "statPlusButtons", plusBtns);
        WireArray(so, "statMinusButtons", minusBtns);

        // Try to wire race model prefabs from project assets
        WireRaceModelPrefabs(so);

        so.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>Create an inline button prefab for race/class grids (inactive, used as template).</summary>
    static GameObject CreateInlineButtonPrefab(Transform parent)
    {
        var btn = new GameObject("BtnPrefab");
        btn.transform.SetParent(parent, false);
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
        txt.fontSize = 11; txt.color = Color.white; txt.alignment = TextAnchor.MiddleCenter;
        btn.SetActive(false);
        return btn;
    }

    /// <summary>Try to wire race model prefabs from known asset paths.</summary>
    static void WireRaceModelPrefabs(SerializedObject so)
    {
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

        var prop = so.FindProperty("raceModelPrefabs");
        if (prop == null) return;
        prop.arraySize = modelPaths.Length;
        int found = 0;
        for (int i = 0; i < modelPaths.Length; i++)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(modelPaths[i]);
            prop.GetArrayElementAtIndex(i).objectReferenceValue = asset;
            if (asset != null) found++;
        }
        if (found < modelPaths.Length)
            Debug.LogWarning($"[CharCreate] Wired {found}/{modelPaths.Length} race model prefabs. Missing models will show no preview.");
    }

    // ================================================================
    // LOADING PANEL
    // ================================================================
    static void BuildLoadingPanel(GameObject panel)
    {
        MakeText(panel.transform, "Title", "LOADING...", 32, new Color(0.8f, 0.8f, 1f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.6f), new Vector2(0.5f, 0.6f), new Vector2(-200, -20), new Vector2(200, 20));
        MakeText(panel.transform, "Subtitle", "Entering world...", 16, new Color(0.5f, 0.5f, 0.6f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-200, -15), new Vector2(200, 15));
    }

    // ================================================================
    // HELPERS
    // ================================================================
    static void WireArray<T>(SerializedObject so, string propName, T[] items) where T : Object
    {
        var prop = so.FindProperty(propName);
        prop.arraySize = items.Length;
        for (int i = 0; i < items.Length; i++)
            prop.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
    }

    static GameObject CreatePanel(Transform parent, string name, bool active)
    {
        var panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        var rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        panel.SetActive(active);
        return panel;
    }

    static GameObject MakePanel(Transform parent, string name, Color color,
        Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var r = obj.AddComponent<RectTransform>();
        r.anchorMin = aMin; r.anchorMax = aMax; r.offsetMin = oMin; r.offsetMax = oMax;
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
        r.anchorMin = aMin; r.anchorMax = aMax; r.offsetMin = oMin; r.offsetMax = oMax;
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
        r.anchorMin = aMin; r.anchorMax = aMax; r.offsetMin = oMin; r.offsetMax = oMax;
        obj.AddComponent<Image>().color = bg;
        var b = obj.AddComponent<Button>();
        b.colors = new ColorBlock { normalColor = bg, highlightedColor = bg * 1.3f,
            pressedColor = bg * 0.7f, selectedColor = bg * 1.15f,
            disabledColor = new Color(0.12f, 0.12f, 0.12f), colorMultiplier = 1, fadeDuration = 0.08f };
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
        r.anchorMin = aMin; r.anchorMax = aMax; r.offsetMin = oMin; r.offsetMax = oMax;
        obj.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.16f);
        var to = new GameObject("Text");
        to.transform.SetParent(obj.transform, false);
        var tr = to.AddComponent<RectTransform>();
        tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one;
        tr.offsetMin = new Vector2(6, 1); tr.offsetMax = new Vector2(-6, -1);
        var t = to.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = 13; t.color = Color.white; t.supportRichText = false;
        var po = new GameObject("Placeholder");
        po.transform.SetParent(obj.transform, false);
        var pr = po.AddComponent<RectTransform>();
        pr.anchorMin = Vector2.zero; pr.anchorMax = Vector2.one;
        pr.offsetMin = new Vector2(6, 1); pr.offsetMax = new Vector2(-6, -1);
        var pt = po.AddComponent<Text>();
        pt.text = placeholder; pt.fontStyle = FontStyle.Italic;
        pt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        pt.fontSize = 13; pt.color = new Color(0.4f, 0.4f, 0.5f);
        var inp = obj.AddComponent<InputField>();
        inp.textComponent = t; inp.placeholder = pt;
        return obj;
    }

    static void AddSceneToBuildSettings(string scenePath, int position)
    {
        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        scenes.RemoveAll(s => s.path == scenePath);
        scenes.Insert(position, new EditorBuildSettingsScene(scenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
        Debug.Log($"[OfflineScene] Added {scenePath} to build settings at position {position}.");
    }
}
#endif

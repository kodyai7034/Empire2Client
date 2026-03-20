using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;

public static class LoginSceneSetup
{
    [MenuItem("Empire2/Setup Login Scene")]
    public static void Setup()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Login.unity");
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

        // NetworkManager (required for Mirror client connection)
        var nmObj = new GameObject("NetworkManager");
        var transport = nmObj.AddComponent<kcp2k.KcpTransport>();
        var gnm = nmObj.AddComponent<Empire2.GameNetworkManager>();
        var authComp = nmObj.AddComponent<Empire2.Server.ServerAuthenticator>();

        // Wire transport and authenticator
        var gnmSo = new SerializedObject(gnm);
        gnmSo.FindProperty("transport").objectReferenceValue = transport;
        gnmSo.FindProperty("authenticator").objectReferenceValue = authComp;
        // Wire player prefab
        var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Player.prefab");
        var ppProp = gnmSo.FindProperty("playerPrefab");
        if (ppProp != null) ppProp.objectReferenceValue = playerPrefab;
        gnmSo.ApplyModifiedPropertiesWithoutUndo();

        // Canvas
        var canvas = MakeCanvas("Login Canvas");

        // Title
        MakeText(canvas.transform, "Title", "EMPIRE 2",
            36, new Color(0.85f, 0.75f, 0.45f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1),
            new Vector2(-150, -70), new Vector2(150, -15));
        MakeText(canvas.transform, "Subtitle", "A Fantasy MMORPG",
            14, new Color(0.6f, 0.6f, 0.7f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1),
            new Vector2(-100, -92), new Vector2(100, -72));

        // ===== LOGIN PANEL (center) =====
        var loginPanel = MakePanel(canvas.transform, "Login Panel",
            new Color(0.1f, 0.1f, 0.17f, 0.95f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(-170, -120), new Vector2(170, 120));

        MakeText(loginPanel.transform, "Login Header", "LOGIN",
            20, new Color(0.9f, 0.8f, 0.5f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(10, -35), new Vector2(-10, -10));

        MakeText(loginPanel.transform, "EL", "Email",
            12, new Color(0.7f, 0.7f, 0.6f), TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(20, -55), new Vector2(-20, -40));
        var loginEmailField = MakeInputField(loginPanel.transform, "Login Email", "email@example.com",
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(20, -82), new Vector2(-20, -57));

        MakeText(loginPanel.transform, "PL", "Password",
            12, new Color(0.7f, 0.7f, 0.6f), TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(20, -95), new Vector2(-20, -80));
        var loginPass = MakeInputField(loginPanel.transform, "Login Password", "Password",
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(20, -122), new Vector2(-20, -97));
        loginPass.GetComponent<InputField>().contentType = InputField.ContentType.Password;

        var loginBtn = MakeButton(loginPanel.transform, "Login Button", "Login",
            new Color(0.2f, 0.45f, 0.2f), Color.white, 14,
            new Vector2(0, 0), new Vector2(0.48f, 0),
            new Vector2(20, 50), new Vector2(-5, 82));

        var showRegBtn = MakeButton(loginPanel.transform, "Show Register Button", "Create Account",
            new Color(0.3f, 0.3f, 0.5f), Color.white, 14,
            new Vector2(0.52f, 0), new Vector2(1, 0),
            new Vector2(5, 50), new Vector2(-20, 82));

        var loginStatus = MakeText(loginPanel.transform, "Login Status", "",
            12, new Color(1f, 0.7f, 0.3f), TextAnchor.MiddleCenter,
            new Vector2(0, 0), new Vector2(1, 0),
            new Vector2(10, 15), new Vector2(-10, 45));

        // ===== REGISTER PANEL (center, hidden by default) =====
        var registerPanel = MakePanel(canvas.transform, "Register Panel",
            new Color(0.1f, 0.1f, 0.17f, 0.95f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(-190, -180), new Vector2(190, 180));
        registerPanel.SetActive(false);

        MakeText(registerPanel.transform, "Reg Header", "CREATE ACCOUNT",
            20, new Color(0.9f, 0.8f, 0.5f), TextAnchor.MiddleCenter,
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(10, -35), new Vector2(-10, -10));

        float y = -45f;
        float rowH = 50f;

        // Email
        MakeText(registerPanel.transform, "EL", "Email Address",
            11, new Color(0.7f, 0.7f, 0.6f), TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(20, y - 14), new Vector2(-20, y));
        var regEmail = MakeInputField(registerPanel.transform, "Reg Email", "email@example.com",
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(20, y - 38), new Vector2(-20, y - 16));

        y -= rowH;
        // Display Name
        MakeText(registerPanel.transform, "DNL", "Display Name",
            11, new Color(0.7f, 0.7f, 0.6f), TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(20, y - 14), new Vector2(-20, y));
        var regDisplayName = MakeInputField(registerPanel.transform, "Reg Display Name", "Choose a display name",
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(20, y - 38), new Vector2(-20, y - 16));

        y -= rowH;
        // Password
        MakeText(registerPanel.transform, "PWL", "Password",
            11, new Color(0.7f, 0.7f, 0.6f), TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(20, y - 14), new Vector2(-20, y));
        var regPass = MakeInputField(registerPanel.transform, "Reg Password", "At least 6 characters",
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(20, y - 38), new Vector2(-20, y - 16));
        regPass.GetComponent<InputField>().contentType = InputField.ContentType.Password;

        y -= rowH;
        // Confirm Password
        MakeText(registerPanel.transform, "CPWL", "Confirm Password",
            11, new Color(0.7f, 0.7f, 0.6f), TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(20, y - 14), new Vector2(-20, y));
        var regPassConfirm = MakeInputField(registerPanel.transform, "Reg Password Confirm", "Re-enter password",
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(20, y - 38), new Vector2(-20, y - 16));
        regPassConfirm.GetComponent<InputField>().contentType = InputField.ContentType.Password;

        var regBtn = MakeButton(registerPanel.transform, "Register Button", "Create Account",
            new Color(0.2f, 0.45f, 0.2f), Color.white, 14,
            new Vector2(0, 0), new Vector2(0.48f, 0),
            new Vector2(20, 20), new Vector2(-5, 52));

        var backBtn = MakeButton(registerPanel.transform, "Back To Login Button", "Back to Login",
            new Color(0.35f, 0.25f, 0.2f), Color.white, 14,
            new Vector2(0.52f, 0), new Vector2(1, 0),
            new Vector2(5, 20), new Vector2(-20, 52));

        var regStatus = MakeText(registerPanel.transform, "Register Status", "",
            12, new Color(1f, 0.7f, 0.3f), TextAnchor.MiddleCenter,
            new Vector2(0, 0), new Vector2(1, 0),
            new Vector2(10, -2), new Vector2(-10, 16));

        // ===== WIRE LoginUI =====
        var loginUI = canvas.AddComponent<Empire2.Client.UI.LoginUI>();
        var so = new SerializedObject(loginUI);

        so.FindProperty("loginPanel").objectReferenceValue = loginPanel;
        so.FindProperty("loginEmail").objectReferenceValue = loginEmailField.GetComponent<InputField>();
        so.FindProperty("loginPassword").objectReferenceValue = loginPass.GetComponent<InputField>();
        so.FindProperty("loginButton").objectReferenceValue = loginBtn.GetComponent<Button>();
        so.FindProperty("showRegisterButton").objectReferenceValue = showRegBtn.GetComponent<Button>();
        so.FindProperty("loginStatus").objectReferenceValue = loginStatus.GetComponent<Text>();

        so.FindProperty("registerPanel").objectReferenceValue = registerPanel;
        so.FindProperty("regEmail").objectReferenceValue = regEmail.GetComponent<InputField>();
        so.FindProperty("regPassword").objectReferenceValue = regPass.GetComponent<InputField>();
        so.FindProperty("regPasswordConfirm").objectReferenceValue = regPassConfirm.GetComponent<InputField>();
        so.FindProperty("regDisplayName").objectReferenceValue = regDisplayName.GetComponent<InputField>();
        so.FindProperty("registerButton").objectReferenceValue = regBtn.GetComponent<Button>();
        so.FindProperty("backToLoginButton").objectReferenceValue = backBtn.GetComponent<Button>();
        so.FindProperty("registerStatus").objectReferenceValue = regStatus.GetComponent<Text>();

        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[LoginSceneSetup] Login scene built with login + registration panels.");
    }

    // ==================== HELPERS ====================

    static GameObject MakeCanvas(string name)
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
}

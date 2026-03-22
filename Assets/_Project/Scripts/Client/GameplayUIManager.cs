using Empire2.Client.Services;
using Empire2.Client.UI.Core;
using Empire2.Client.UI.Chat;
using Empire2.Client.UI.Panels;
using Empire2.Shared.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Empire2.Client
{
    /// <summary>
    /// Creates and destroys the gameplay UI at runtime.
    /// UI follows the player, not the scene — DontDestroyOnLoad.
    /// Created when entering InWorld state, destroyed when leaving.
    /// No scene needs UI setup — GameplayUIManager handles it all.
    /// </summary>
    public class GameplayUIManager : MonoBehaviour
    {
        public static GameplayUIManager Instance { get; private set; }

        private GameObject gameplayCanvas;
        private QuestLogPanel questLogPanel;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private void Update()
        {
            if (gameplayCanvas == null) return;

            // Quest Log toggle
            if (UnityEngine.Input.GetKeyDown(KeyCode.Q) && !IsChatFocused())
            {
                if (questLogPanel != null)
                    questLogPanel.TogglePanel();
            }
        }

        private static bool IsChatFocused()
        {
            var current = UnityEngine.EventSystems.EventSystem.current;
            if (current == null) return false;
            var selected = current.currentSelectedGameObject;
            return selected != null && selected.GetComponent<InputField>() != null;
        }

        // ── Create / Destroy ────────────────────────────────────

        /// <summary>
        /// Creates the full gameplay UI canvas with HUD, Chat, Target panels.
        /// Idempotent — skips if already created.
        /// </summary>
        public void CreateGameplayUI()
        {
            if (gameplayCanvas != null)
            {
                Debug.Log("[GameplayUI] Already exists, skipping creation.");
                return;
            }

            // Clean up stale gameplay UI from previous Play sessions or legacy scene data.
            foreach (var staleCanvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                if (staleCanvas.gameObject.name == "GameplayUI Canvas")
                {
                    Debug.Log("[GameplayUI] Destroying stale GameplayUI Canvas.");
                    Destroy(staleCanvas.gameObject);
                }
            }

            Debug.Log("[GameplayUI] Creating gameplay UI...");

            // Canvas
            gameplayCanvas = new GameObject("GameplayUI Canvas");
            DontDestroyOnLoad(gameplayCanvas);

            var canvas = gameplayCanvas.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            var scaler = gameplayCanvas.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            gameplayCanvas.AddComponent<GraphicRaycaster>();

            // Managers
            gameplayCanvas.AddComponent<UIManager>();
            gameplayCanvas.AddComponent<ChatWindowManager>();
            // CombatLogBridge deleted — server sends combat text via ChatMessage (Constitution XIV)
            gameplayCanvas.AddComponent<AbilityUIService>();
            EnsureQuestService();

            // HUD Panel
            CreateHUDPanel(gameplayCanvas.transform);

            // Main Chat Window
            CreateChatWindow(gameplayCanvas.transform, "chat_main", "Chat",
                new Vector2(10f, 30f), new Vector2(450f, 220f),
                new ChatChannel[] {
                    ChatChannel.Say, ChatChannel.Shout, ChatChannel.OOC,
                    ChatChannel.Group, ChatChannel.Guild, ChatChannel.Tell,
                    ChatChannel.System, ChatChannel.GameMessages
                });

            // Combat Log Window
            CreateChatWindow(gameplayCanvas.transform, "chat_combat", "Combat Log",
                new Vector2(10f, 260f), new Vector2(350f, 180f),
                new ChatChannel[] {
                    ChatChannel.MyHits, ChatChannel.MyMisses,
                    ChatChannel.IncomingHits, ChatChannel.IncomingMisses,
                    ChatChannel.OtherHits, ChatChannel.OtherMisses,
                    ChatChannel.Loot, ChatChannel.System
                });

            // Target Panel (hidden by default)
            CreateTargetPanel(gameplayCanvas.transform);

            // Hotbar (bottom center)
            CreateHotbar(gameplayCanvas.transform);

            // Cast Bar (above hotbar, hidden by default)
            CreateCastBar(gameplayCanvas.transform);

            // Quest Log (hidden by default, toggle with Q)
            CreateQuestLogPanel(gameplayCanvas.transform);

            Debug.Log("[GameplayUI] Gameplay UI created.");
        }

        /// <summary>
        /// Destroys the gameplay UI canvas and all panels.
        /// </summary>
        public void DestroyGameplayUI()
        {
            if (gameplayCanvas != null)
            {
                Destroy(gameplayCanvas);
                gameplayCanvas = null;
                questLogPanel = null;
                Debug.Log("[GameplayUI] Gameplay UI destroyed.");
            }
        }

        // ── HUD Panel ───────────────────────────────────────────

        private void CreateHUDPanel(Transform parent)
        {
            var panel = CreatePanelRoot(parent, "HUD Panel", "hud",
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(10f, -10f), new Vector2(240f, 170f));

            var hudComp = panel.AddComponent<HUDPanel>();
            ConfigurePanel(hudComp, "hud", "Player HUD");
            CreateTitleBar(panel.transform, "Player HUD");
            var content = CreateContentArea(panel.transform, 24f);

            var hpBar = CreateResourceBar(content.transform, "HP Bar",
                new Vector2(5f, -5f), new Color(0.8f, 0.1f, 0.1f), new Color(0.2f, 0f, 0f, 0.8f));
            var manaBar = CreateResourceBar(content.transform, "Mana Bar",
                new Vector2(5f, -40f), new Color(0.1f, 0.2f, 0.9f), new Color(0f, 0f, 0.2f, 0.8f));
            var endBar = CreateResourceBar(content.transform, "End Bar",
                new Vector2(5f, -75f), new Color(0.9f, 0.8f, 0.1f), new Color(0.1f, 0.1f, 0f, 0.8f));
            var nameText = CreateText(content.transform, "Name Text", "PlayerName",
                new Vector2(5f, -110f), new Vector2(220f, 20f), 13);
            var levelText = CreateText(content.transform, "Level Text", "Level 1",
                new Vector2(5f, -130f), new Vector2(220f, 20f), 13);

            // Wire via reflection (runtime — can't use SerializedObject)
            SetPrivateField(hudComp, "hpBar", hpBar.GetComponentInChildren<Slider>());
            SetPrivateField(hudComp, "manaBar", manaBar.GetComponentInChildren<Slider>());
            SetPrivateField(hudComp, "enduranceBar", endBar.GetComponentInChildren<Slider>());
            SetPrivateField(hudComp, "nameText", nameText.GetComponent<Text>());
            SetPrivateField(hudComp, "levelText", levelText.GetComponent<Text>());

            var hpLabel = hpBar.transform.Find("Label");
            var manaLabel = manaBar.transform.Find("Label");
            var endLabel = endBar.transform.Find("Label");
            if (hpLabel != null) SetPrivateField(hudComp, "hpText", hpLabel.GetComponent<Text>());
            if (manaLabel != null) SetPrivateField(hudComp, "manaText", manaLabel.GetComponent<Text>());
            if (endLabel != null) SetPrivateField(hudComp, "enduranceText", endLabel.GetComponent<Text>());

            CreateResizeHandle(panel.transform);
        }

        // ── Chat Window ─────────────────────────────────────────

        private void CreateChatWindow(Transform parent, string id, string title,
            Vector2 position, Vector2 size, ChatChannel[] channels)
        {
            // Use ChatWindowBuilder which already handles runtime creation
            var panel = ChatWindowBuilder.CreateChatWindow(parent, id, title, position, size);

            // Set channel filters
            if (channels != null)
            {
                // Clear default channels and set the specified ones
                foreach (var channel in System.Enum.GetValues(typeof(ChatChannel)))
                    panel.SetChannelEnabled((ChatChannel)channel, false);
                foreach (var channel in channels)
                    panel.SetChannelEnabled(channel, true);
            }
        }

        // ── Target Panel ────────────────────────────────────────

        private void CreateTargetPanel(Transform parent)
        {
            var panel = CreatePanelRoot(parent, "Target Panel", "target",
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -10f), new Vector2(250f, 80f));

            var targetComp = panel.AddComponent<TargetPanel>();
            ConfigurePanel(targetComp, "target", "Target");
            CreateTitleBar(panel.transform, "Target");
            var content = CreateContentArea(panel.transform, 24f);

            var nameTxt = CreateText(content.transform, "Target Name", "",
                new Vector2(5f, -5f), new Vector2(230f, 20f), 13);
            var levelTxt = CreateText(content.transform, "Target Level", "",
                new Vector2(5f, -25f), new Vector2(230f, 20f), 12);
            var hpBar = CreateResourceBar(content.transform, "Target HP",
                new Vector2(5f, -45f), new Color(0.8f, 0.1f, 0.1f), new Color(0.2f, 0f, 0f, 0.8f));

            SetPrivateField(targetComp, "targetName", nameTxt.GetComponent<Text>());
            SetPrivateField(targetComp, "targetLevel", levelTxt.GetComponent<Text>());
            SetPrivateField(targetComp, "targetHPBar", hpBar.GetComponentInChildren<Slider>());

            panel.SetActive(false); // Hidden by default
        }

        // ── Hotbar ──────────────────────────────────────────────

        private void CreateHotbar(Transform parent)
        {
            // Hotbar container — bottom center
            var panel = new GameObject("Hotbar Panel");
            panel.transform.SetParent(parent, false);
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 10f);
            rect.sizeDelta = new Vector2(520f, 50f);
            panel.AddComponent<Image>().color = new Color(0.05f, 0.05f, 0.1f, 0.85f);

            var hotbarComp = panel.AddComponent<HotbarPanel>();
            ConfigurePanel(hotbarComp, "hotbar", "Hotbar");

            var slotNames = new Text[8];
            var slotKeybinds = new Text[8];
            var cooldownOverlays = new Image[8];
            var cooldownTimers = new Text[8];

            for (int i = 0; i < 8; i++)
            {
                float xPos = -227.5f + i * 65f;

                // Slot background
                var slot = new GameObject($"Slot {i + 1}");
                slot.transform.SetParent(panel.transform, false);
                var sRect = slot.AddComponent<RectTransform>();
                sRect.anchorMin = new Vector2(0.5f, 0.5f);
                sRect.anchorMax = new Vector2(0.5f, 0.5f);
                sRect.anchoredPosition = new Vector2(xPos, 0f);
                sRect.sizeDelta = new Vector2(60f, 44f);
                slot.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.2f, 0.9f);

                // Ability name
                var nameTxt = new GameObject("Name");
                nameTxt.transform.SetParent(slot.transform, false);
                var nRect = nameTxt.AddComponent<RectTransform>();
                nRect.anchorMin = Vector2.zero;
                nRect.anchorMax = Vector2.one;
                nRect.offsetMin = new Vector2(2f, 12f);
                nRect.offsetMax = new Vector2(-2f, -2f);
                var nameText = nameTxt.AddComponent<Text>();
                nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                nameText.fontSize = 9;
                nameText.color = Color.white;
                nameText.alignment = TextAnchor.MiddleCenter;
                nameText.horizontalOverflow = HorizontalWrapMode.Overflow;
                slotNames[i] = nameText;

                // Keybind label
                var keyTxt = new GameObject("Keybind");
                keyTxt.transform.SetParent(slot.transform, false);
                var kRect = keyTxt.AddComponent<RectTransform>();
                kRect.anchorMin = new Vector2(0f, 0f);
                kRect.anchorMax = new Vector2(1f, 0f);
                kRect.pivot = new Vector2(0.5f, 0f);
                kRect.offsetMin = new Vector2(0f, 1f);
                kRect.offsetMax = new Vector2(0f, 12f);
                var keyText = keyTxt.AddComponent<Text>();
                keyText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                keyText.fontSize = 9;
                keyText.color = new Color(0.6f, 0.6f, 0.8f);
                keyText.alignment = TextAnchor.MiddleCenter;
                keyText.text = (i + 1).ToString();
                slotKeybinds[i] = keyText;

                // Cooldown overlay (filled image)
                var cdOverlay = new GameObject("CD Overlay");
                cdOverlay.transform.SetParent(slot.transform, false);
                var cdRect = cdOverlay.AddComponent<RectTransform>();
                cdRect.anchorMin = Vector2.zero;
                cdRect.anchorMax = Vector2.one;
                cdRect.offsetMin = Vector2.zero;
                cdRect.offsetMax = Vector2.zero;
                var cdImg = cdOverlay.AddComponent<Image>();
                cdImg.color = new Color(0f, 0f, 0f, 0.6f);
                cdImg.type = Image.Type.Filled;
                cdImg.fillMethod = Image.FillMethod.Vertical;
                cdImg.fillOrigin = 0; // Bottom
                cdImg.fillAmount = 0f;
                cooldownOverlays[i] = cdImg;

                // Cooldown timer text
                var cdText = new GameObject("CD Timer");
                cdText.transform.SetParent(slot.transform, false);
                var ctRect = cdText.AddComponent<RectTransform>();
                ctRect.anchorMin = Vector2.zero;
                ctRect.anchorMax = Vector2.one;
                ctRect.offsetMin = Vector2.zero;
                ctRect.offsetMax = Vector2.zero;
                var cdTimer = cdText.AddComponent<Text>();
                cdTimer.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                cdTimer.fontSize = 14;
                cdTimer.fontStyle = FontStyle.Bold;
                cdTimer.color = Color.white;
                cdTimer.alignment = TextAnchor.MiddleCenter;
                cooldownTimers[i] = cdTimer;
            }

            // Wire via reflection
            SetPrivateField(hotbarComp, "slotNames", slotNames);
            SetPrivateField(hotbarComp, "slotKeybinds", slotKeybinds);
            SetPrivateField(hotbarComp, "cooldownOverlays", cooldownOverlays);
            SetPrivateField(hotbarComp, "cooldownTimers", cooldownTimers);
        }

        // ── Cast Bar ───────────────────────────────────────────────

        private void CreateCastBar(Transform parent)
        {
            // Cast bar — above hotbar, centered, hidden by default
            var panel = new GameObject("Cast Bar Panel");
            panel.transform.SetParent(parent, false);
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 68f);
            rect.sizeDelta = new Vector2(300f, 28f);
            panel.AddComponent<Image>().color = new Color(0.05f, 0.05f, 0.1f, 0.9f);

            var castBarComp = panel.AddComponent<CastBarPanel>();
            ConfigurePanel(castBarComp, "castbar", "Cast Bar");

            // Spell name text
            var nameTxt = new GameObject("Spell Name");
            nameTxt.transform.SetParent(panel.transform, false);
            var nRect = nameTxt.AddComponent<RectTransform>();
            nRect.anchorMin = Vector2.zero;
            nRect.anchorMax = Vector2.one;
            nRect.offsetMin = new Vector2(6f, 0f);
            nRect.offsetMax = new Vector2(-6f, 0f);
            var nameText = nameTxt.AddComponent<Text>();
            nameText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            nameText.fontSize = 11;
            nameText.color = Color.white;
            nameText.alignment = TextAnchor.MiddleLeft;

            // Progress bar
            var sliderObj = new GameObject("Progress");
            sliderObj.transform.SetParent(panel.transform, false);
            var sRect = sliderObj.AddComponent<RectTransform>();
            sRect.anchorMin = Vector2.zero;
            sRect.anchorMax = Vector2.one;
            sRect.offsetMin = new Vector2(2f, 2f);
            sRect.offsetMax = new Vector2(-2f, -2f);
            var slider = sliderObj.AddComponent<Slider>();
            slider.interactable = false;
            slider.transition = Selectable.Transition.None;
            slider.value = 0f;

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
            fill.AddComponent<Image>().color = new Color(0.2f, 0.5f, 0.9f, 0.8f);
            slider.fillRect = fRect;

            // Wire via reflection
            SetPrivateField(castBarComp, "spellNameText", nameText);
            SetPrivateField(castBarComp, "progressBar", slider);

            panel.SetActive(false); // Hidden by default
        }

        private static void EnsureQuestService()
        {
            if (ClientQuestService.Instance != null) return;
            var serviceObj = new GameObject("ClientQuestService");
            serviceObj.AddComponent<ClientQuestService>();
            // DontDestroyOnLoad is called inside ClientQuestService.Awake()
        }

        // ── Quest Log Panel ───────────────────────────────────────

        private void CreateQuestLogPanel(Transform parent)
        {
            var panel = CreatePanelRoot(parent, "Quest Log Panel", "questlog",
                new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-10f, 0f), new Vector2(340f, 400f));

            questLogPanel = panel.AddComponent<QuestLogPanel>();
            ConfigurePanel(questLogPanel, "questlog", "Quest Log");
            var questLogComp = questLogPanel;
            CreateTitleBar(panel.transform, "Quest Log (Q)");
            var content = CreateContentArea(panel.transform, 24f);

            // Left side: quest list with vertical layout
            var listArea = new GameObject("Quest List");
            listArea.transform.SetParent(content.transform, false);
            var listRect = listArea.AddComponent<RectTransform>();
            listRect.anchorMin = new Vector2(0f, 0.4f);
            listRect.anchorMax = new Vector2(1f, 1f);
            listRect.offsetMin = new Vector2(4f, 4f);
            listRect.offsetMax = new Vector2(-4f, -4f);
            listArea.AddComponent<Image>().color = new Color(0.03f, 0.03f, 0.08f, 0.8f);

            // Scroll view for quest list
            var scrollObj = new GameObject("Scroll View");
            scrollObj.transform.SetParent(listArea.transform, false);
            var scrollRect = scrollObj.AddComponent<RectTransform>();
            scrollRect.anchorMin = Vector2.zero;
            scrollRect.anchorMax = Vector2.one;
            scrollRect.offsetMin = Vector2.zero;
            scrollRect.offsetMax = Vector2.zero;
            var scroll = scrollObj.AddComponent<ScrollRect>();
            scroll.horizontal = false;

            var viewport = new GameObject("Viewport");
            viewport.transform.SetParent(scrollObj.transform, false);
            var vpRect = viewport.AddComponent<RectTransform>();
            vpRect.anchorMin = Vector2.zero;
            vpRect.anchorMax = Vector2.one;
            vpRect.offsetMin = Vector2.zero;
            vpRect.offsetMax = Vector2.zero;
            viewport.AddComponent<Image>().color = Color.clear;
            viewport.AddComponent<Mask>().showMaskGraphic = false;
            scroll.viewport = vpRect;

            var listContent = new GameObject("Content");
            listContent.transform.SetParent(viewport.transform, false);
            var lcRect = listContent.AddComponent<RectTransform>();
            lcRect.anchorMin = new Vector2(0f, 1f);
            lcRect.anchorMax = new Vector2(1f, 1f);
            lcRect.pivot = new Vector2(0.5f, 1f);
            lcRect.sizeDelta = new Vector2(0f, 0f);
            var vlg = listContent.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 2f;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            var csf = listContent.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.content = lcRect;

            // Bottom: detail pane
            var detailArea = new GameObject("Detail Area");
            detailArea.transform.SetParent(content.transform, false);
            var detailRect = detailArea.AddComponent<RectTransform>();
            detailRect.anchorMin = new Vector2(0f, 0f);
            detailRect.anchorMax = new Vector2(1f, 0.4f);
            detailRect.offsetMin = new Vector2(4f, 4f);
            detailRect.offsetMax = new Vector2(-4f, -2f);
            detailArea.AddComponent<Image>().color = new Color(0.05f, 0.05f, 0.12f, 0.8f);

            var titleTxt = CreateText(detailArea.transform, "Quest Title", "",
                new Vector2(6f, -4f), new Vector2(300f, 20f), 13);
            titleTxt.GetComponent<Text>().fontStyle = FontStyle.Bold;
            titleTxt.GetComponent<Text>().color = new Color(1f, 0.85f, 0.3f);

            var descTxt = CreateText(detailArea.transform, "Quest Desc", "",
                new Vector2(6f, -26f), new Vector2(300f, 36f), 10);

            var objTxt = CreateText(detailArea.transform, "Quest Objectives", "",
                new Vector2(6f, -64f), new Vector2(300f, 60f), 10);
            objTxt.GetComponent<Text>().color = new Color(0.8f, 0.9f, 1f);

            // Abandon button
            var btnObj = new GameObject("Abandon Button");
            btnObj.transform.SetParent(detailArea.transform, false);
            var btnRect = btnObj.AddComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(1f, 0f);
            btnRect.anchorMax = new Vector2(1f, 0f);
            btnRect.pivot = new Vector2(1f, 0f);
            btnRect.anchoredPosition = new Vector2(-6f, 6f);
            btnRect.sizeDelta = new Vector2(80f, 22f);
            btnObj.AddComponent<Image>().color = new Color(0.4f, 0.1f, 0.1f, 0.9f);
            var btn = btnObj.AddComponent<Button>();
            var btnText = CreateText(btnObj.transform, "Btn Text", "Abandon",
                Vector2.zero, Vector2.zero, 10);
            var btRect = btnText.GetComponent<RectTransform>();
            btRect.anchorMin = Vector2.zero;
            btRect.anchorMax = Vector2.one;
            btRect.offsetMin = Vector2.zero;
            btRect.offsetMax = Vector2.zero;
            btnText.GetComponent<Text>().alignment = TextAnchor.MiddleCenter;
            btnText.GetComponent<Text>().color = new Color(1f, 0.6f, 0.6f);

            // Wire via reflection
            SetPrivateField(questLogComp, "questListContainer", listContent.transform);
            SetPrivateField(questLogComp, "detailTitle", titleTxt.GetComponent<Text>());
            SetPrivateField(questLogComp, "detailDescription", descTxt.GetComponent<Text>());
            SetPrivateField(questLogComp, "detailObjectives", objTxt.GetComponent<Text>());
            SetPrivateField(questLogComp, "abandonButton", btn);

            CreateResizeHandle(panel.transform);

            panel.SetActive(false); // Hidden by default, toggle with Q
        }

        // ── UI Building Helpers ─────────────────────────────────

        private static GameObject CreatePanelRoot(Transform parent, string name, string panelId,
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
            obj.AddComponent<Image>().color = new Color(0.05f, 0.05f, 0.1f, 0.85f);

            // Store panelId for UIPanel to pick up — set via SetPrivateField after AddComponent<T>()
            // Tag the object so the caller can apply it after adding the panel subclass
            obj.name = name; // UIPanel falls back to gameObject.name if panelId empty

            return obj;
        }

        /// <summary>Set panelId and panelTitle on a UIPanel subclass after AddComponent.</summary>
        private static void ConfigurePanel(Empire2.Client.UI.Core.UIPanel panel, string panelId, string title)
        {
            SetPrivateField(panel, "panelId", panelId);
            SetPrivateField(panel, "panelTitle", title);
        }

        private static GameObject CreateTitleBar(Transform parent, string title)
        {
            var bar = new GameObject("Title Bar");
            bar.transform.SetParent(parent, false);
            var rect = bar.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.offsetMin = new Vector2(0f, -24f);
            rect.offsetMax = Vector2.zero;
            bar.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.2f, 0.95f);
            bar.AddComponent<UIDragHandle>();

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

        private static GameObject CreateContentArea(Transform parent, float titleBarHeight)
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

        private static GameObject CreateResizeHandle(Transform parent)
        {
            var handle = new GameObject("Resize Handle");
            handle.transform.SetParent(parent, false);
            var rect = handle.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(1f, 0f);
            rect.sizeDelta = new Vector2(16f, 16f);
            handle.AddComponent<Image>().color = new Color(0.3f, 0.3f, 0.5f, 0.8f);
            handle.AddComponent<UIResizeHandle>();
            return handle;
        }

        private static GameObject CreateResourceBar(Transform parent, string name,
            Vector2 position, Color fillColor, Color bgColor)
        {
            var bg = new GameObject(name);
            bg.transform.SetParent(parent, false);
            var bgRect = bg.AddComponent<RectTransform>();
            bgRect.anchorMin = new Vector2(0f, 1f);
            bgRect.anchorMax = new Vector2(0f, 1f);
            bgRect.pivot = new Vector2(0f, 1f);
            bgRect.anchoredPosition = position;
            bgRect.sizeDelta = new Vector2(220f, 28f);
            bg.AddComponent<Image>().color = bgColor;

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

            return bg;
        }

        private static GameObject CreateText(Transform parent, string name, string defaultText,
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

        private static void SetPrivateField(object obj, string fieldName, object value)
        {
            var type = obj.GetType();
            while (type != null)
            {
                var field = type.GetField(fieldName,
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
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

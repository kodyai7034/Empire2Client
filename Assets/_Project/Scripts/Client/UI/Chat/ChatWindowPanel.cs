using System;
using System.Collections.Generic;
using Empire2.Client.Services;
using Empire2.Client.UI.Core;
using Empire2.Shared.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Empire2.Client.UI.Chat
{
    /// <summary>
    /// A draggable, resizable chat window that filters messages by channel.
    /// Multiple instances can exist with different filter configurations.
    /// Subscribes to ChatService.OnMessageReceived — no direct coupling to networking.
    /// Right-click for context menu (Create New Window, Filters).
    /// </summary>
    public class ChatWindowPanel : UIPanel, IPointerClickHandler
    {
        [Header("Chat Window")]
        [SerializeField] private Text chatText;
        [SerializeField] private InputField inputField;
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private int maxLines = 200;

        [Header("Channel Filters")]
        [SerializeField] private List<ChatChannel> enabledChannels = new()
        {
            ChatChannel.Say, ChatChannel.Shout, ChatChannel.OOC,
            ChatChannel.Group, ChatChannel.Guild, ChatChannel.Tell,
            ChatChannel.System, ChatChannel.GameMessages
        };

        private readonly List<string> lines = new();
        private ChatChannel activeChannel = ChatChannel.Say;

        protected override void Awake()
        {
            base.Awake();

            // Subscribe in Awake per constitution Principle VI
            var svc = ChatService.Instance;
            if (svc != null)
            {
                svc.OnMessageReceived += OnChatMessage;
                Debug.Log($"[ChatWindowPanel] Subscribed to ChatService. panelId={PanelId}");
            }
            else
            {
                Debug.LogWarning($"[ChatWindowPanel] ChatService.Instance is null in Awake! panelId={PanelId}");
            }
        }

        protected override void Start()
        {
            base.Start();

            if (inputField != null)
                inputField.onEndEdit.AddListener(OnSubmitInput);

            if (chatText != null)
            {
                chatText.text = " ";
                LayoutRebuilder.ForceRebuildLayoutImmediate(chatText.rectTransform);
                chatText.text = "";
            }
        }

        protected override void OnDestroy()
        {
            var svc = ChatService.Instance;
            if (svc != null)
                svc.OnMessageReceived -= OnChatMessage;

            base.OnDestroy();
        }

        private void Update()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.Return) && inputField != null && !inputField.isFocused)
            {
                inputField.ActivateInputField();
                inputField.Select();
            }
        }

        // ── Receive message via event ───────────────────────────

        private void OnChatMessage(ChatChannel channel, string sender, string text)
        {
            Debug.Log($"[ChatWindowPanel:{PanelId}] Received: channel={channel} enabled={enabledChannels.Contains(channel)} enabledCount={enabledChannels.Count} text={text?.Substring(0, System.Math.Min(50, text?.Length ?? 0))}");
            if (!enabledChannels.Contains(channel)) return;

            var formatted = ChatService.FormatMessage(channel, sender, text);
            lines.Add(formatted);

            while (lines.Count > maxLines)
                lines.RemoveAt(0);

            RefreshDisplay();
        }

        // ── Right-click context menu ────────────────────────────

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Right) return;

            BringToFront();
            ShowContextMenu(eventData.position);
        }

        private void ShowContextMenu(Vector2 screenPos)
        {
            var canvas = GetComponentInParent<Canvas>();
            if (canvas == null) return;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.GetComponent<RectTransform>(), screenPos, null, out var localPos);

            var menu = UIContextMenu.Create(canvas.transform);

            menu.AddItem("Create New Window", () =>
            {
                ChatService.Instance?.RequestNewWindow();
            });

            menu.AddSeparator();
            menu.AddHeader("── Filters ──");

            AddFilterToggle(menu, ChatChannel.Say);
            AddFilterToggle(menu, ChatChannel.Shout);
            AddFilterToggle(menu, ChatChannel.OOC);
            AddFilterToggle(menu, ChatChannel.Group);
            AddFilterToggle(menu, ChatChannel.Guild);
            AddFilterToggle(menu, ChatChannel.Tell);

            menu.AddSeparator();

            AddFilterToggle(menu, ChatChannel.MyHits);
            AddFilterToggle(menu, ChatChannel.MyMisses);
            AddFilterToggle(menu, ChatChannel.IncomingHits);
            AddFilterToggle(menu, ChatChannel.IncomingMisses);
            AddFilterToggle(menu, ChatChannel.OtherHits);
            AddFilterToggle(menu, ChatChannel.OtherMisses);

            menu.AddSeparator();

            AddFilterToggle(menu, ChatChannel.Loot);
            AddFilterToggle(menu, ChatChannel.System);
            AddFilterToggle(menu, ChatChannel.GameMessages);

            menu.Show(localPos);
        }

        private void AddFilterToggle(UIContextMenu menu, ChatChannel channel)
        {
            var displayName = ChatService.GetChannelDisplayName(channel);
            var isOn = enabledChannels.Contains(channel);
            menu.AddToggle(displayName, isOn, (enabled) =>
            {
                SetChannelEnabled(channel, enabled);
            });
        }

        // ── Channel filter config ───────────────────────────────

        public IReadOnlyList<ChatChannel> EnabledChannels => enabledChannels;

        public void SetChannelEnabled(ChatChannel channel, bool enabled)
        {
            if (enabled && !enabledChannels.Contains(channel))
                enabledChannels.Add(channel);
            else if (!enabled)
                enabledChannels.Remove(channel);
        }

        public bool IsChannelEnabled(ChatChannel channel)
        {
            return enabledChannels.Contains(channel);
        }

        public void SetActiveChannel(ChatChannel channel)
        {
            activeChannel = channel;
        }

        // ── Input handling ──────────────────────────────────────

        private void OnSubmitInput(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            if (!UnityEngine.Input.GetKeyDown(KeyCode.Return)) return;

            var toSend = text.Trim();
            if (!toSend.StartsWith("/"))
            {
                var prefix = activeChannel switch
                {
                    ChatChannel.Say => "/say ",
                    ChatChannel.Shout => "/shout ",
                    ChatChannel.OOC => "/ooc ",
                    ChatChannel.Group => "/group ",
                    ChatChannel.Guild => "/guild ",
                    _ => "/say "
                };
                toSend = prefix + toSend;
            }

            ChatService.Instance?.SendChatMessage(toSend);

            inputField.text = "";
            inputField.ActivateInputField();
        }

        // ── Display ─────────────────────────────────────────────

        private void RefreshDisplay()
        {
            if (chatText == null)
            {
                Debug.LogWarning($"[ChatWindowPanel:{PanelId}] chatText is NULL — cannot display messages");
                return;
            }

            chatText.text = string.Join("\n", lines);

            // Force layout rebuild so ContentSizeFitter recalculates height
            LayoutRebuilder.ForceRebuildLayoutImmediate(chatText.rectTransform);

            if (scrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                scrollRect.verticalNormalizedPosition = 0f;
            }
        }

        protected override void OnMinimized()
        {
            if (chatText != null) chatText.gameObject.SetActive(false);
            if (inputField != null) inputField.gameObject.SetActive(false);
            if (scrollRect != null) scrollRect.gameObject.SetActive(false);
        }

        protected override void OnRestored()
        {
            if (chatText != null) chatText.gameObject.SetActive(true);
            if (inputField != null) inputField.gameObject.SetActive(true);
            if (scrollRect != null) scrollRect.gameObject.SetActive(true);
        }
    }
}

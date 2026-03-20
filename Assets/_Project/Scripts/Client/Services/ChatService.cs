using System;
using System.Collections.Generic;
using Mirror;
using Empire2.Shared.Data;
using Empire2.Shared.Messages;
using UnityEngine;

namespace Empire2.Client.Services
{
    /// <summary>
    /// Central chat service. Owns all chat networking — receives ChatMessages from server,
    /// publishes events for subscribers, handles command parsing and message sending.
    /// UI windows subscribe to OnMessageReceived — the service never references UI classes.
    /// </summary>
    public class ChatService : MonoBehaviour
    {
        public static ChatService Instance { get; private set; }

        /// <summary>
        /// Fired for every incoming message (channel, sender, text).
        /// Chat windows and any other system subscribe to this.
        /// </summary>
        public event Action<ChatChannel, string, string> OnMessageReceived;

        /// <summary>
        /// Fired when a new chat window is requested (e.g., from context menu).
        /// The UI layer subscribes and handles the actual window creation.
        /// </summary>
        public event Action OnNewWindowRequested;

        // Channel display colors
        private static readonly Dictionary<ChatChannel, string> ChannelColors = new()
        {
            [ChatChannel.Say] = "#FFFFFF",
            [ChatChannel.Shout] = "#FF4444",
            [ChatChannel.OOC] = "#44FF44",
            [ChatChannel.Group] = "#44AAFF",
            [ChatChannel.Guild] = "#AA44FF",
            [ChatChannel.Tell] = "#FF44FF",
            [ChatChannel.MyHits] = "#FFAA44",
            [ChatChannel.MyMisses] = "#CC8833",
            [ChatChannel.IncomingHits] = "#FF6644",
            [ChatChannel.IncomingMisses] = "#CC6633",
            [ChatChannel.OtherHits] = "#DDAA66",
            [ChatChannel.OtherMisses] = "#AA8844",
            [ChatChannel.Loot] = "#FFFF44",
            [ChatChannel.System] = "#AAAAAA",
            [ChatChannel.GameMessages] = "#66CCFF"
        };

        private static readonly Dictionary<string, ChatChannel> CommandPrefixes = new()
        {
            ["/say"] = ChatChannel.Say,
            ["/s"] = ChatChannel.Say,
            ["/shout"] = ChatChannel.Shout,
            ["/sh"] = ChatChannel.Shout,
            ["/ooc"] = ChatChannel.OOC,
            ["/group"] = ChatChannel.Group,
            ["/g"] = ChatChannel.Group,
            ["/guild"] = ChatChannel.Guild,
            ["/gu"] = ChatChannel.Guild,
        };

        private static readonly Dictionary<ChatChannel, string> ChannelDisplayNames = new()
        {
            [ChatChannel.Say] = "Say",
            [ChatChannel.Shout] = "Shout",
            [ChatChannel.OOC] = "OOC",
            [ChatChannel.Group] = "Group",
            [ChatChannel.Guild] = "Guild",
            [ChatChannel.Tell] = "Tell",
            [ChatChannel.MyHits] = "My Hits",
            [ChatChannel.MyMisses] = "My Misses",
            [ChatChannel.IncomingHits] = "Incoming Hits",
            [ChatChannel.IncomingMisses] = "Incoming Misses",
            [ChatChannel.OtherHits] = "Other Hits",
            [ChatChannel.OtherMisses] = "Other Misses",
            [ChatChannel.Loot] = "Loot",
            [ChatChannel.System] = "System Messages",
            [ChatChannel.GameMessages] = "Game Messages"
        };

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            NetworkClient.RegisterHandler<ChatMessage>(OnNetworkChatMessage);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            if (NetworkClient.active)
                NetworkClient.UnregisterHandler<ChatMessage>();
        }

        // ── Send message from client ────────────────────────────

        public void SendChatMessage(string rawInput)
        {
            if (string.IsNullOrWhiteSpace(rawInput)) return;

            var channel = ChatChannel.Say;
            var text = rawInput.Trim();

            if (text.StartsWith("/"))
            {
                var spaceIdx = text.IndexOf(' ');
                if (spaceIdx > 0)
                {
                    var cmd = text.Substring(0, spaceIdx).ToLower();
                    if (CommandPrefixes.TryGetValue(cmd, out var parsedChannel))
                    {
                        channel = parsedChannel;
                        text = text.Substring(spaceIdx + 1).Trim();
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(text)) return;

            NetworkClient.Send(new ChatMessage
            {
                sender = "",
                text = text,
                channel = channel
            });
        }

        // ── Request new window (UI handles creation) ────────────

        public void RequestNewWindow()
        {
            OnNewWindowRequested?.Invoke();
        }

        // ── Receive from network ────────────────────────────────

        private void OnNetworkChatMessage(ChatMessage msg)
        {
            PublishMessage(msg.channel, msg.sender, msg.text);
        }

        // ── Local messages (combat, loot, system) ───────────────

        public void PostLocalMessage(ChatChannel channel, string text)
        {
            PublishMessage(channel, "", text);
        }

        public void PostSystemMessage(string text)
        {
            PublishMessage(ChatChannel.System, "", text);
        }

        public void PostGameMessage(string text)
        {
            PublishMessage(ChatChannel.GameMessages, "", text);
        }

        // ── Publishing (event-based, no direct UI references) ───

        private void PublishMessage(ChatChannel channel, string sender, string text)
        {
            OnMessageReceived?.Invoke(channel, sender, text);
        }

        // ── Utility (pure functions, no UI dependency) ──────────

        public static string GetChannelColor(ChatChannel channel)
        {
            return ChannelColors.TryGetValue(channel, out var color) ? color : "#FFFFFF";
        }

        public static string GetChannelDisplayName(ChatChannel channel)
        {
            return ChannelDisplayNames.TryGetValue(channel, out var name) ? name : channel.ToString();
        }

        public static string GetChannelTag(ChatChannel channel)
        {
            return channel switch
            {
                ChatChannel.Say => "[Say]",
                ChatChannel.Shout => "[Shout]",
                ChatChannel.OOC => "[OOC]",
                ChatChannel.Group => "[Group]",
                ChatChannel.Guild => "[Guild]",
                ChatChannel.Tell => "[Tell]",
                ChatChannel.MyHits => "[My Hit]",
                ChatChannel.MyMisses => "[My Miss]",
                ChatChannel.IncomingHits => "[Inc Hit]",
                ChatChannel.IncomingMisses => "[Inc Miss]",
                ChatChannel.OtherHits => "[Other Hit]",
                ChatChannel.OtherMisses => "[Other Miss]",
                ChatChannel.Loot => "[Loot]",
                ChatChannel.System => "[System]",
                ChatChannel.GameMessages => "[Game]",
                _ => ""
            };
        }

        public static string FormatMessage(ChatChannel channel, string sender, string text)
        {
            var color = GetChannelColor(channel);
            var tag = GetChannelTag(channel);

            if (string.IsNullOrEmpty(sender))
                return $"<color={color}>{tag} {text}</color>";

            return $"<color={color}>{tag} {sender}: {text}</color>";
        }
    }
}

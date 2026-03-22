using System;
using Mirror;
using Empire2.Shared.Data;
using Empire2.Shared.Messages;
using UnityEngine;

namespace Empire2.Client.Services
{
    /// <summary>
    /// Client-side social service. Handles /who, inspect, and emote messages.
    /// Groups related player-to-player social interactions into one service.
    /// UI never touches Mirror directly (Constitution III).
    /// </summary>
    public class ClientSocialService : MonoBehaviour
    {
        public static ClientSocialService Instance { get; private set; }

        // Cached state
        public WhoEntry[] LastWhoResult { get; private set; }
        public InspectResponseMessage? LastInspectResult { get; private set; }

        // Events for UI
        public event Action<WhoEntry[]> OnWhoResponse;
        public event Action<InspectResponseMessage> OnInspectResponse;
        public event Action<string, EmoteType> OnEmoteReceived; // playerName, emoteType

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            NetworkClient.RegisterHandler<WhoResponseMessage>(HandleWhoResponse);
            NetworkClient.RegisterHandler<InspectResponseMessage>(HandleInspectResponse);
            NetworkClient.RegisterHandler<EmoteBroadcastMessage>(HandleEmoteBroadcast);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            if (NetworkClient.active)
            {
                NetworkClient.UnregisterHandler<WhoResponseMessage>();
                NetworkClient.UnregisterHandler<InspectResponseMessage>();
                NetworkClient.UnregisterHandler<EmoteBroadcastMessage>();
            }
        }

        // ── Message Handlers ─────────────────────────────────────

        private void HandleWhoResponse(WhoResponseMessage msg)
        {
            LastWhoResult = msg.players;
            OnWhoResponse?.Invoke(msg.players);
        }

        private void HandleInspectResponse(InspectResponseMessage msg)
        {
            LastInspectResult = msg;
            OnInspectResponse?.Invoke(msg);
        }

        private void HandleEmoteBroadcast(EmoteBroadcastMessage msg)
        {
            OnEmoteReceived?.Invoke(msg.playerName, msg.emoteType);
        }

        // ── Public API (called by UI / chat commands) ────────────

        public void RequestWho()
        {
            NetworkClient.Send(new WhoRequestMessage());
        }

        public void RequestInspect(uint targetNetId)
        {
            NetworkClient.Send(new InspectRequestMessage { targetNetId = targetNetId });
        }

        public void RequestEmote(EmoteType emoteType)
        {
            NetworkClient.Send(new EmoteRequestMessage { emoteType = emoteType });
        }
    }
}

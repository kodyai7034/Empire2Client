using System;
using Mirror;
using Empire2.Shared.Messages;
using UnityEngine;

namespace Empire2.Client.Services
{
    /// <summary>
    /// Client-side corpse service. Handles bind affinity responses and corpse locator.
    /// UI never touches Mirror directly (Constitution III).
    /// </summary>
    public class ClientCorpseService : MonoBehaviour
    {
        public static ClientCorpseService Instance { get; private set; }

        // Events for UI
        public event Action<bool, string> OnBindAffinityResult;
        public event Action<CorpseLocationInfo[]> OnCorpseLocatorResponse;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            NetworkClient.RegisterHandler<BindAffinityResponseMessage>(HandleBindResponse);
            NetworkClient.RegisterHandler<CorpseLocatorResponseMessage>(HandleCorpseLocator);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            if (NetworkClient.active)
            {
                NetworkClient.UnregisterHandler<BindAffinityResponseMessage>();
                NetworkClient.UnregisterHandler<CorpseLocatorResponseMessage>();
            }
        }

        // ── Message Handlers ─────────────────────────────────────

        private void HandleBindResponse(BindAffinityResponseMessage msg)
        {
            OnBindAffinityResult?.Invoke(msg.success, msg.message);

            // Show result in chat
            var chatSvc = ChatService.Instance;
            if (chatSvc != null)
                chatSvc.PostSystemMessage(msg.message);
        }

        private void HandleCorpseLocator(CorpseLocatorResponseMessage msg)
        {
            OnCorpseLocatorResponse?.Invoke(msg.corpses);

            // Display in chat
            var chatSvc = ChatService.Instance;
            if (chatSvc == null) return;

            if (msg.corpses == null || msg.corpses.Length == 0)
            {
                chatSvc.PostSystemMessage("You have no corpses in the world.");
                return;
            }

            chatSvc.PostSystemMessage($"You have {msg.corpses.Length} corpse(s):");
            foreach (var c in msg.corpses)
            {
                chatSvc.PostSystemMessage(
                    $"  {c.zoneName} ({c.posX:F0}, {c.posY:F0}, {c.posZ:F0}) — {c.ageMinutes} min ago");
            }
        }

        // ── Public API ───────────────────────────────────────────

        public void RequestBindAffinity(uint soulbinderNetId)
        {
            NetworkClient.Send(new BindAffinityRequestMessage { soulbinderNetId = soulbinderNetId });
        }

        public void RequestCorpseLocator()
        {
            NetworkClient.Send(new CorpseLocatorRequestMessage());
        }
    }
}

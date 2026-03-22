using System;
using Mirror;
using Empire2.Shared.Data;
using Empire2.Shared.Messages;
using UnityEngine;

namespace Empire2.Client.Services
{
    /// <summary>
    /// Client-side guild service. Registers message handlers, caches guild state,
    /// exposes events for UI. UI never touches Mirror directly (Constitution III).
    /// </summary>
    public class ClientGuildService : MonoBehaviour
    {
        public static ClientGuildService Instance { get; private set; }

        // Cached local state
        public string GuildName { get; private set; }
        public string Motd { get; private set; }
        public GuildRosterEntry[] Members { get; private set; }
        public bool IsInGuild => !string.IsNullOrEmpty(GuildName);

        // Pending invite state
        public string PendingInviterName { get; private set; }
        public string PendingGuildName { get; private set; }
        public bool HasPendingInvite => !string.IsNullOrEmpty(PendingInviterName);

        // Events for UI
        public event Action OnGuildInfoUpdated;
        public event Action<string, string> OnInviteReceived; // inviterName, guildName
        public event Action<bool, string> OnResult;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            NetworkClient.RegisterHandler<GuildInfoMessage>(HandleGuildInfo);
            NetworkClient.RegisterHandler<GuildInviteReceivedMessage>(HandleInviteReceived);
            NetworkClient.RegisterHandler<GuildResultMessage>(HandleResult);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            if (NetworkClient.active)
            {
                NetworkClient.UnregisterHandler<GuildInfoMessage>();
                NetworkClient.UnregisterHandler<GuildInviteReceivedMessage>();
                NetworkClient.UnregisterHandler<GuildResultMessage>();
            }
        }

        // ── Message Handlers ─────────────────────────────────────

        private void HandleGuildInfo(GuildInfoMessage msg)
        {
            GuildName = msg.guildName;
            Motd = msg.motd;
            Members = msg.members;
            OnGuildInfoUpdated?.Invoke();
        }

        private void HandleInviteReceived(GuildInviteReceivedMessage msg)
        {
            PendingInviterName = msg.inviterName;
            PendingGuildName = msg.guildName;
            OnInviteReceived?.Invoke(msg.inviterName, msg.guildName);
        }

        private void HandleResult(GuildResultMessage msg)
        {
            OnResult?.Invoke(msg.success, msg.message);
        }

        // ── Public API (called by UI / chat commands) ────────────

        public void RequestCreate(string guildName)
        {
            NetworkClient.Send(new GuildCreateRequest { guildName = guildName });
        }

        public void RequestInvite(uint targetNetId)
        {
            NetworkClient.Send(new GuildInviteRequest { targetNetId = targetNetId });
        }

        public void AcceptInvite()
        {
            PendingInviterName = null;
            PendingGuildName = null;
            NetworkClient.Send(new GuildInviteResponseMsg { accepted = true });
        }

        public void DeclineInvite()
        {
            PendingInviterName = null;
            PendingGuildName = null;
            NetworkClient.Send(new GuildInviteResponseMsg { accepted = false });
        }

        public void RequestLeave()
        {
            NetworkClient.Send(new GuildLeaveRequest());
        }

        public void RequestKick(string characterName)
        {
            NetworkClient.Send(new GuildKickRequest { characterName = characterName });
        }

        public void RequestPromote(string characterName)
        {
            NetworkClient.Send(new GuildPromoteRequest { characterName = characterName });
        }

        public void RequestDemote(string characterName)
        {
            NetworkClient.Send(new GuildDemoteRequest { characterName = characterName });
        }

        public void RequestDisband()
        {
            NetworkClient.Send(new GuildDisbandRequest());
        }

        public void RequestSetMotd(string motd)
        {
            NetworkClient.Send(new GuildSetMotdRequest { motd = motd });
        }

        public void ClearGuild()
        {
            GuildName = null;
            Motd = null;
            Members = null;
            OnGuildInfoUpdated?.Invoke();
        }
    }
}

using System;
using Mirror;
using Empire2.Shared.Data;
using Empire2.Shared.Messages;
using UnityEngine;

namespace Empire2.Client.Services
{
    /// <summary>
    /// Client-side group service. Registers message handlers, caches local group state,
    /// exposes events for UI. UI never touches Mirror directly (Constitution III).
    /// </summary>
    public class ClientGroupService : MonoBehaviour
    {
        public static ClientGroupService Instance { get; private set; }

        // Cached local state
        public GroupMemberData[] Members { get; private set; }
        public int GroupId { get; private set; } = -1;
        public bool IsInGroup => GroupId >= 0 && Members != null && Members.Length > 0;
        public uint LocalPlayerNetId => Mirror.NetworkClient.localPlayer != null ? Mirror.NetworkClient.localPlayer.netId : 0;

        // Events for UI
        public event Action OnGroupUpdated;
        public event Action OnGroupDisbanded;
        public event Action<string, float> OnInviteReceived; // inviterName, timeoutSeconds
        public event Action<bool, string> OnActionResult;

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

        private void Start()
        {
            NetworkClient.RegisterHandler<GroupRosterMessage>(HandleRoster);
            NetworkClient.RegisterHandler<GroupInviteMessage>(HandleInvite);
            NetworkClient.RegisterHandler<GroupDisbandedMessage>(HandleDisbanded);
            NetworkClient.RegisterHandler<GroupMemberUpdateMessage>(HandleMemberUpdate);
            NetworkClient.RegisterHandler<GroupActionResultMessage>(HandleActionResult);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            if (NetworkClient.active)
            {
                NetworkClient.UnregisterHandler<GroupRosterMessage>();
                NetworkClient.UnregisterHandler<GroupInviteMessage>();
                NetworkClient.UnregisterHandler<GroupDisbandedMessage>();
                NetworkClient.UnregisterHandler<GroupMemberUpdateMessage>();
                NetworkClient.UnregisterHandler<GroupActionResultMessage>();
            }
        }

        // ── Message Handlers ─────────────────────────────────────

        private void HandleRoster(GroupRosterMessage msg)
        {
            GroupId = msg.groupId;
            Members = msg.members;
            OnGroupUpdated?.Invoke();
        }

        private void HandleInvite(GroupInviteMessage msg)
        {
            OnInviteReceived?.Invoke(msg.inviterName, msg.timeoutSeconds);
        }

        private void HandleDisbanded(GroupDisbandedMessage msg)
        {
            GroupId = -1;
            Members = null;
            OnGroupDisbanded?.Invoke();
            OnGroupUpdated?.Invoke();
        }

        private void HandleMemberUpdate(GroupMemberUpdateMessage msg)
        {
            Members = msg.members;
            OnGroupUpdated?.Invoke();
        }

        private void HandleActionResult(GroupActionResultMessage msg)
        {
            OnActionResult?.Invoke(msg.success, msg.message);
        }

        // ── Public API (called by UI / chat commands) ────────────

        public void RequestInvite(uint targetNetId)
        {
            var pg = GetLocalPlayerGroup();
            if (pg != null) pg.CmdInvite(targetNetId);
        }

        public void AcceptInvite()
        {
            var pg = GetLocalPlayerGroup();
            if (pg != null) pg.CmdAcceptInvite();
        }

        public void DeclineInvite()
        {
            var pg = GetLocalPlayerGroup();
            if (pg != null) pg.CmdDeclineInvite();
        }

        public void LeaveGroup()
        {
            var pg = GetLocalPlayerGroup();
            if (pg != null) pg.CmdLeaveGroup();
        }

        public void KickMember(uint targetNetId)
        {
            var pg = GetLocalPlayerGroup();
            if (pg != null) pg.CmdKickMember(targetNetId);
        }

        public void PromoteLeader(uint targetNetId)
        {
            var pg = GetLocalPlayerGroup();
            if (pg != null) pg.CmdPromoteLeader(targetNetId);
        }

        public void DisbandGroup()
        {
            var pg = GetLocalPlayerGroup();
            if (pg != null) pg.CmdDisbandGroup();
        }

        private NetworkBehaviours.PlayerGroup GetLocalPlayerGroup()
        {
            var localPlayer = NetworkClient.localPlayer;
            if (localPlayer == null) return null;
            return localPlayer.GetComponent<NetworkBehaviours.PlayerGroup>();
        }
    }
}

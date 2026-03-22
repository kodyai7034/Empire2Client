using System.Collections.Generic;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using Empire2.Shared.Messages;
using Empire2.Shared.Utility;
using Mirror;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    // ── Server-only data structures ──────────────────────────────

    public class GroupData
    {
        public int GroupId;
        public List<uint> Members = new(); // ordered by join time
        public uint LeaderNetId;
    }

    public struct PendingInvite
    {
        public uint InviterNetId;
        public uint TargetNetId;
        public int GroupId; // -1 if creating new group
        public float ExpiresAt;
    }

    /// <summary>
    /// Server-authoritative group manager. Owns all group state.
    /// Lives in NetworkBehaviours layer (same pattern as LootManager).
    /// Handles: formation, invites, kicks, promotes, disbands, XP distribution, chat routing.
    /// </summary>
    public class GroupManager : MonoBehaviour
    {
        public static GroupManager Instance { get; private set; }

        [SerializeField] private float inviteTimeoutSeconds = 30f;
        [SerializeField] private float memberUpdateInterval = 0.5f;
        [SerializeField] private float xpRange = 200f;

        private readonly Dictionary<int, GroupData> groups = new();
        private readonly Dictionary<uint, int> playerGroups = new(); // netId → groupId
        private readonly Dictionary<uint, PendingInvite> pendingInvites = new(); // targetNetId → invite
        private int nextGroupId = 1;
        private float memberUpdateTimer;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;

            EventBus.Subscribe<XPAwardRequestedEvent>(OnXPAwardRequested);
            EventBus.Subscribe<ServerTickEvent>(OnServerTick);
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<XPAwardRequestedEvent>(OnXPAwardRequested);
            EventBus.Unsubscribe<ServerTickEvent>(OnServerTick);
            if (Instance == this) Instance = null;
        }

        private void OnServerTick(ServerTickEvent evt)
        {
            if (!NetworkServer.active) return;
            TickInviteTimeouts();
            TickMemberUpdates(evt.DeltaTime);
        }

        // ── Group Queries ────────────────────────────────────────

        public bool IsInGroup(uint netId) => playerGroups.ContainsKey(netId);

        public bool IsLeader(uint netId)
        {
            if (!playerGroups.TryGetValue(netId, out int groupId)) return false;
            if (!groups.TryGetValue(groupId, out var group)) return false;
            return group.LeaderNetId == netId;
        }

        public GroupData GetGroup(uint netId)
        {
            if (!playerGroups.TryGetValue(netId, out int groupId)) return null;
            groups.TryGetValue(groupId, out var group);
            return group;
        }

        public List<uint> GetGroupMembers(uint netId)
        {
            var group = GetGroup(netId);
            return group != null ? new List<uint>(group.Members) : null;
        }

        // ── Group Formation ──────────────────────────────────────

        public int CreateGroup(uint leaderNetId)
        {
            int groupId = nextGroupId++;
            var group = new GroupData
            {
                GroupId = groupId,
                LeaderNetId = leaderNetId
            };
            group.Members.Add(leaderNetId);

            groups[groupId] = group;
            playerGroups[leaderNetId] = groupId;

            EventBus.Publish(new GroupFormedEvent(groupId, leaderNetId));
            Debug.Log($"[GroupManager] Group {groupId} created, leader={leaderNetId}");
            return groupId;
        }

        public bool AddMember(int groupId, uint memberNetId)
        {
            if (!groups.TryGetValue(groupId, out var group)) return false;
            if (group.Members.Count >= GroupConstants.MaxGroupSize) return false;
            if (playerGroups.ContainsKey(memberNetId)) return false;

            group.Members.Add(memberNetId);
            playerGroups[memberNetId] = groupId;

            EventBus.Publish(new GroupMemberJoinedEvent(groupId, memberNetId));
            SyncGroupRoster(groupId);

            // System message to group
            string name = GetPlayerName(memberNetId);
            SendGroupSystemMessage(groupId, $"{name} has joined the group.");

            Debug.Log($"[GroupManager] {memberNetId} joined group {groupId}");
            return true;
        }

        public void RemoveMember(uint memberNetId)
        {
            if (!playerGroups.TryGetValue(memberNetId, out int groupId)) return;
            if (!groups.TryGetValue(groupId, out var group)) return;

            bool wasLeader = group.LeaderNetId == memberNetId;
            string name = GetPlayerName(memberNetId);

            group.Members.Remove(memberNetId);
            playerGroups.Remove(memberNetId);

            // Notify removed player
            SendToPlayer(memberNetId, new GroupDisbandedMessage());

            EventBus.Publish(new GroupMemberLeftEvent(groupId, memberNetId));

            // Auto-disband if only 1 member left
            if (group.Members.Count <= 1)
            {
                DisbandGroup(groupId);
                return;
            }

            // Auto-promote if leader left
            if (wasLeader && group.Members.Count > 0)
            {
                uint newLeader = group.Members[0];
                uint oldLeader = memberNetId;
                group.LeaderNetId = newLeader;
                EventBus.Publish(new GroupLeaderChangedEvent(groupId, oldLeader, newLeader));

                string newLeaderName = GetPlayerName(newLeader);
                SendGroupSystemMessage(groupId, $"{newLeaderName} is now the group leader.");
            }

            SendGroupSystemMessage(groupId, $"{name} has left the group.");
            SyncGroupRoster(groupId);

            Debug.Log($"[GroupManager] {memberNetId} removed from group {groupId}");
        }

        public void DisbandGroup(int groupId)
        {
            if (!groups.TryGetValue(groupId, out var group)) return;

            // Notify all members
            foreach (var netId in group.Members)
            {
                SendToPlayer(netId, new GroupDisbandedMessage());
                playerGroups.Remove(netId);
            }

            groups.Remove(groupId);
            EventBus.Publish(new GroupDisbandedEvent(groupId));
            Debug.Log($"[GroupManager] Group {groupId} disbanded");
        }

        public void TransferLeadership(int groupId, uint newLeaderNetId)
        {
            if (!groups.TryGetValue(groupId, out var group)) return;
            if (!group.Members.Contains(newLeaderNetId)) return;

            uint oldLeader = group.LeaderNetId;
            group.LeaderNetId = newLeaderNetId;

            EventBus.Publish(new GroupLeaderChangedEvent(groupId, oldLeader, newLeaderNetId));

            string name = GetPlayerName(newLeaderNetId);
            SendGroupSystemMessage(groupId, $"{name} is now the group leader.");
            SyncGroupRoster(groupId);
        }

        // ── Invites ──────────────────────────────────────────────

        public string CreateInvite(uint inviterNetId, uint targetNetId)
        {
            // Can't invite yourself
            if (inviterNetId == targetNetId)
                return "Cannot invite yourself.";

            // Target already in a group
            if (IsInGroup(targetNetId))
                return "Player is already in a group.";

            // Target already has pending invite
            if (pendingInvites.ContainsKey(targetNetId))
                return "Player already has a pending invite.";

            // Check if inviter is in a group
            int groupId = -1;
            if (IsInGroup(inviterNetId))
            {
                // Must be leader to invite
                if (!IsLeader(inviterNetId))
                    return "Only the group leader can invite.";

                var group = GetGroup(inviterNetId);
                if (group.Members.Count >= GroupConstants.MaxGroupSize)
                    return "Group is full.";

                groupId = group.GroupId;
            }

            // Validate target exists and is a player (not a mob/NPC)
            if (!NetworkServer.spawned.TryGetValue(targetNetId, out var targetIdentity))
                return "Player not found.";
            if (targetIdentity.GetComponent<PlayerCharacter>() == null)
                return "Can only invite players.";

            pendingInvites[targetNetId] = new PendingInvite
            {
                InviterNetId = inviterNetId,
                TargetNetId = targetNetId,
                GroupId = groupId,
                ExpiresAt = Time.time + inviteTimeoutSeconds
            };

            // Send invite to target
            string inviterName = GetPlayerName(inviterNetId);
            SendToPlayer(targetNetId, new GroupInviteMessage
            {
                inviterName = inviterName,
                inviterNetId = inviterNetId,
                timeoutSeconds = inviteTimeoutSeconds
            });

            Debug.Log($"[GroupManager] {inviterNetId} invited {targetNetId}");
            return null; // success
        }

        public bool AcceptInvite(uint targetNetId)
        {
            if (!pendingInvites.TryGetValue(targetNetId, out var invite))
                return false;

            pendingInvites.Remove(targetNetId);

            if (Time.time > invite.ExpiresAt)
                return false;

            // Target may have joined a group since the invite was sent
            if (IsInGroup(targetNetId))
                return false;

            // Validate inviter is still connected
            if (!NetworkServer.spawned.ContainsKey(invite.InviterNetId))
                return false;

            if (invite.GroupId < 0)
            {
                // Inviter may have joined another group since sending the invite
                if (IsInGroup(invite.InviterNetId))
                {
                    // Add target to inviter's current group instead
                    var existingGroup = GetGroup(invite.InviterNetId);
                    if (existingGroup != null && existingGroup.Members.Count < GroupConstants.MaxGroupSize)
                        AddMember(existingGroup.GroupId, targetNetId);
                    else
                        return false;
                }
                else
                {
                    int groupId = CreateGroup(invite.InviterNetId);
                    AddMember(groupId, targetNetId);
                }
            }
            else
            {
                // Validate group still exists and has room
                if (!groups.ContainsKey(invite.GroupId))
                    return false;

                if (!AddMember(invite.GroupId, targetNetId))
                    return false;
            }

            return true;
        }

        public void DeclineInvite(uint targetNetId)
        {
            if (!pendingInvites.TryGetValue(targetNetId, out var invite))
                return;

            pendingInvites.Remove(targetNetId);

            string targetName = GetPlayerName(targetNetId);
            SendToPlayer(invite.InviterNetId, new GroupActionResultMessage
            {
                success = false,
                message = $"{targetName} declined your invitation."
            });
        }

        /// <summary>
        /// Clean up pending invites involving a disconnected player (as inviter or target).
        /// Called from GameNetworkManager.OnServerDisconnect.
        /// </summary>
        public void CleanupDisconnectedPlayer(uint netId)
        {
            // Remove invite where this player is the target
            pendingInvites.Remove(netId);

            // Remove invites where this player was the inviter
            var toRemove = new List<uint>();
            foreach (var kvp in pendingInvites)
            {
                if (kvp.Value.InviterNetId == netId)
                    toRemove.Add(kvp.Key);
            }
            foreach (var targetId in toRemove)
                pendingInvites.Remove(targetId);
        }

        // Reusable list to avoid per-tick allocations
        private readonly List<uint> expiredInvites = new();

        private void TickInviteTimeouts()
        {
            if (pendingInvites.Count == 0) return;

            expiredInvites.Clear();
            foreach (var kvp in pendingInvites)
            {
                if (Time.time > kvp.Value.ExpiresAt)
                    expiredInvites.Add(kvp.Key);
            }

            foreach (var targetNetId in expiredInvites)
            {
                var invite = pendingInvites[targetNetId];
                pendingInvites.Remove(targetNetId);

                string targetName = GetPlayerName(targetNetId);
                SendToPlayer(invite.InviterNetId, new GroupActionResultMessage
                {
                    success = false,
                    message = $"Invite to {targetName} has expired."
                });
            }
        }

        // ── XP Distribution ──────────────────────────────────────

        private void OnXPAwardRequested(XPAwardRequestedEvent evt)
        {
            if (!NetworkServer.active) return;

            if (!IsInGroup(evt.KillerNetId))
            {
                // Solo — award directly (preserve existing behavior)
                AwardXPToPlayer(evt.KillerNetId, evt.BaseXP);
                return;
            }

            // Group XP split
            var group = GetGroup(evt.KillerNetId);
            if (group == null) return;

            // Defensive copy — AwardXP could trigger events that modify membership
            var members = new List<uint>(group.Members);
            int count = members.Count;

            var levels = new int[count];
            var inRange = new bool[count];
            var alive = new bool[count];

            // Get killer position for range check
            Vector3 killerPos = Vector3.zero;
            if (NetworkServer.spawned.TryGetValue(evt.KillerNetId, out var killerIdentity))
                killerPos = killerIdentity.transform.position;

            for (int i = 0; i < count; i++)
            {
                uint netId = members[i];
                if (!NetworkServer.spawned.TryGetValue(netId, out var identity))
                {
                    levels[i] = 1;
                    inRange[i] = false;
                    alive[i] = false;
                    continue;
                }

                var pc = identity.GetComponent<PlayerCharacter>();
                levels[i] = pc != null ? pc.level : 1;

                float dist = Vector3.Distance(killerPos, identity.transform.position);
                inRange[i] = dist <= xpRange;

                var resources = identity.GetComponent<PlayerResources>();
                alive[i] = resources != null && resources.IsAlive;
            }

            int[] xpShares = GroupXPCalculator.CalculateGroupXP(evt.BaseXP, levels, inRange, alive);

            for (int i = 0; i < count; i++)
            {
                if (xpShares[i] > 0)
                    AwardXPToPlayer(members[i], xpShares[i]);
            }
        }

        private void AwardXPToPlayer(uint netId, int xp)
        {
            if (!NetworkServer.spawned.TryGetValue(netId, out var identity)) return;
            var progression = identity.GetComponent<PlayerProgression>();
            if (progression != null)
                progression.AwardXP(xp);
        }

        // ── Group Roster Sync ────────────────────────────────────

        public void SyncGroupRoster(int groupId)
        {
            if (!groups.TryGetValue(groupId, out var group)) return;

            var memberData = BuildMemberData(group);
            var msg = new GroupRosterMessage { groupId = groupId, members = memberData };

            foreach (var netId in group.Members)
                SendToPlayer(netId, msg);
        }

        private void TickMemberUpdates(float deltaTime)
        {
            memberUpdateTimer += deltaTime;
            if (memberUpdateTimer < memberUpdateInterval) return;
            memberUpdateTimer = 0f;

            foreach (var kvp in groups)
            {
                var memberData = BuildMemberData(kvp.Value);
                var msg = new GroupMemberUpdateMessage { members = memberData };
                foreach (var netId in kvp.Value.Members)
                    SendToPlayer(netId, msg);
            }
        }

        private GroupMemberData[] BuildMemberData(GroupData group)
        {
            var data = new GroupMemberData[group.Members.Count];
            for (int i = 0; i < group.Members.Count; i++)
            {
                uint netId = group.Members[i];
                data[i] = new GroupMemberData { NetId = netId, Role = netId == group.LeaderNetId ? GroupRole.Leader : GroupRole.Member };

                if (!NetworkServer.spawned.TryGetValue(netId, out var identity)) continue;

                var pc = identity.GetComponent<PlayerCharacter>();
                if (pc != null)
                {
                    data[i].Name = pc.characterName;
                    data[i].Level = pc.level;
                    data[i].ClassType = pc.classType;
                }

                var resources = identity.GetComponent<PlayerResources>();
                if (resources != null)
                {
                    data[i].CurrentHP = resources.currentHP;
                    data[i].MaxHP = resources.maxHP;
                    data[i].CurrentMana = resources.currentMana;
                    data[i].MaxMana = resources.maxMana;
                }
            }
            return data;
        }

        // ── Chat Routing (called by ServerGameManager) ───────────

        /// <summary>
        /// Send a chat message to all group members of the given player.
        /// Returns false if player is not in a group.
        /// </summary>
        public bool SendGroupChat(uint senderNetId, ChatMessage msg)
        {
            var group = GetGroup(senderNetId);
            if (group == null) return false;

            foreach (var netId in group.Members)
                SendToPlayer(netId, msg);

            return true;
        }

        // ── Helpers ──────────────────────────────────────────────

        private string GetPlayerName(uint netId)
        {
            if (!NetworkServer.spawned.TryGetValue(netId, out var identity)) return "Unknown";
            var pc = identity.GetComponent<PlayerCharacter>();
            return pc != null ? pc.characterName : "Unknown";
        }

        private void SendToPlayer<T>(uint netId, T msg) where T : struct, NetworkMessage
        {
            if (!NetworkServer.spawned.TryGetValue(netId, out var identity)) return;
            if (identity.connectionToClient == null) return;
            identity.connectionToClient.Send(msg);
        }

        private void SendGroupSystemMessage(int groupId, string text)
        {
            if (!groups.TryGetValue(groupId, out var group)) return;
            var msg = new ChatMessage
            {
                sender = "",
                text = text,
                channel = ChatChannel.System
            };
            foreach (var netId in group.Members)
                SendToPlayer(netId, msg);
        }
    }
}

using System.Collections.Generic;
using Mirror;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using Empire2.Shared.Messages;
using Empire2.Shared.Utility;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Per-player faction standings. Server-authoritative.
    /// Subscribes to EntityDiedEvent to apply faction hits on mob kills.
    /// Standings persisted as JSON on CharacterData.
    /// </summary>
    [RequireComponent(typeof(PlayerCharacter))]
    public class PlayerFactionTracker : NetworkBehaviour
    {
        [SerializeField] private FactionDefinition[] allFactions;

        private readonly Dictionary<int, int> standings = new(); // factionId → standing
        private PlayerCharacter playerCharacter;

        private void Awake()
        {
            playerCharacter = GetComponent<PlayerCharacter>();
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            EventBus.Subscribe<EntityDiedEvent>(OnEntityDied);
        }

        public override void OnStopServer()
        {
            EventBus.Unsubscribe<EntityDiedEvent>(OnEntityDied);
            base.OnStopServer();
        }

        // ── Initialization ──────────────────────────────────────

        [Server]
        public void InitializeDefaults(RaceType race)
        {
            if (allFactions == null) return;
            foreach (var faction in allFactions)
            {
                if (faction == null) continue;
                if (!standings.ContainsKey(faction.factionId))
                    standings[faction.factionId] = faction.GetDefaultStanding(race);
            }
        }

        [Server]
        public void InitializeFromSave(string factionJson)
        {
            if (string.IsNullOrEmpty(factionJson) || factionJson == "{}") return;

            // Simple JSON parse: {"1":500,"3":-200,...}
            var parsed = JsonHelper.ParseObject(factionJson);
            foreach (var kvp in parsed)
            {
                if (int.TryParse(kvp.Key, out int factionId) && int.TryParse(kvp.Value, out int standing))
                    standings[factionId] = standing;
            }
        }

        public string SerializeForSave()
        {
            var sb = new System.Text.StringBuilder("{");
            bool first = true;
            foreach (var kvp in standings)
            {
                if (!first) sb.Append(',');
                sb.Append($"\"{kvp.Key}\":{kvp.Value}");
                first = false;
            }
            sb.Append('}');
            return sb.ToString();
        }

        // ── Queries ─────────────────────────────────────────────

        public int GetStanding(int factionId)
        {
            return standings.TryGetValue(factionId, out int val) ? val : 0;
        }

        public ReputationLevel GetReputationLevel(int factionId)
        {
            return ReputationCalculator.GetLevel(GetStanding(factionId));
        }

        public bool MeetsFactionRequirement(int factionId, ReputationLevel required)
        {
            return ReputationCalculator.MeetsRequirement(GetStanding(factionId), required);
        }

        // ── Faction Hits ────────────────────────────────────────

        [Server]
        public void ModifyStanding(int factionId, int delta)
        {
            int current = GetStanding(factionId);
            var oldLevel = ReputationCalculator.GetLevel(current);

            int newStanding = ReputationCalculator.ClampStanding(current + delta);
            standings[factionId] = newStanding;

            var newLevel = ReputationCalculator.GetLevel(newStanding);

            // Notify player of faction change
            string factionName = GetFactionName(factionId);
            string direction = delta < 0 ? "worse" : "better";
            connectionToClient?.Send(new ChatMessage
            {
                sender = "",
                text = $"Your faction standing with {factionName} has gotten {direction}.",
                channel = ChatChannel.System
            });

            if (oldLevel != newLevel)
            {
                connectionToClient?.Send(new ChatMessage
                {
                    sender = "",
                    text = $"You are now {newLevel} with {factionName}.",
                    channel = ChatChannel.System
                });
            }
        }

        private void OnEntityDied(EntityDiedEvent evt)
        {
            if (evt.KillerNetId != netId) return;

            if (!NetworkServer.spawned.TryGetValue(evt.EntityNetId, out var deadIdentity)) return;
            var mobIdentity = deadIdentity.GetComponent<MobIdentity>();
            if (mobIdentity == null) return;

            // Check if mob's definition has a faction
            // MobDefinition needs factionId + factionHit fields
            var mobController = deadIdentity.GetComponent<MobController>();
            if (mobController == null) return;

            // Read faction data from MobIdentity (set from MobDefinition at init)
            int factionId = mobIdentity.factionId;
            int factionHit = mobIdentity.factionHit;

            if (factionId > 0 && factionHit != 0)
                ModifyStanding(factionId, -factionHit); // Kill = negative reputation
        }

        private string GetFactionName(int factionId)
        {
            if (allFactions == null) return $"Faction {factionId}";
            foreach (var f in allFactions)
            {
                if (f != null && f.factionId == factionId)
                    return f.factionName;
            }
            return $"Faction {factionId}";
        }
    }
}

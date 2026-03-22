using Mirror;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// World entity representing a dead player's corpse.
    /// Contains a snapshot of inventory + equipment at death.
    /// Only the owning player can interact with it to recover items.
    /// Spawned by CorpseManager on the server, visible to all nearby clients.
    /// </summary>
    public class PlayerCorpse : NetworkBehaviour
    {
        [SyncVar] public string ownerName;
        [SyncVar] public bool isRecovered;

        // Cross-assembly setter required by Mirror Weaver
        // (SyncVars can't be modified from a different assembly directly)
        [Server] public void SetIsRecovered(bool value) { isRecovered = value; }

        // Server-only fields (not synced — clients don't need item data)
        [HideInInspector] public int ownerCharacterId;
        [HideInInspector] public string ownerAccountUuid;
        [HideInInspector] public string inventoryJson;
        [HideInInspector] public string equipmentJson;
        [HideInInspector] public int deathZoneId;
        [HideInInspector] public float createdAt;
        [HideInInspector] public float decayDuration;
        [HideInInspector] public int dbId = -1; // Database record ID for persistence

        /// <summary>True if the decay timer has expired.</summary>
        public bool IsExpired => isServer && (Time.time - createdAt) >= decayDuration;

        /// <summary>Remaining seconds before decay.</summary>
        public float TimeRemaining => Mathf.Max(0f, decayDuration - (Time.time - createdAt));

        [Server]
        public void Initialize(int characterId, string accountUuid, string playerName,
            string invJson, string equipJson, int zoneId, float decay)
        {
            ownerCharacterId = characterId;
            ownerAccountUuid = accountUuid;
            ownerName = playerName;
            inventoryJson = invJson;
            equipmentJson = equipJson;
            deathZoneId = zoneId;
            createdAt = Time.time;
            decayDuration = decay;
            isRecovered = false;
        }
    }
}

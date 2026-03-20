using Mirror;
using Empire2.NetworkBehaviours;
using UnityEngine;

namespace Empire2.Client.Services
{
    /// <summary>
    /// Utility for looking up networked entities by netId.
    /// UI classes use this instead of importing Mirror and calling NetworkClient.spawned directly.
    /// Keeps Mirror dependency in the Services layer, not the UI layer.
    /// </summary>
    public static class EntityLookup
    {
        /// <summary>Find a NetworkIdentity by netId. Returns null if not found.</summary>
        public static NetworkIdentity FindEntity(uint netId)
        {
            if (NetworkClient.spawned.TryGetValue(netId, out var identity))
                return identity;
            return null;
        }

        /// <summary>Find a component on an entity by netId. Returns null if entity or component not found.</summary>
        public static T FindComponent<T>(uint netId) where T : Component
        {
            var identity = FindEntity(netId);
            return identity != null ? identity.GetComponent<T>() : null;
        }

        /// <summary>Get the name of an entity by netId. Returns "Unknown" if not found.</summary>
        public static string GetEntityName(uint netId)
        {
            var pc = FindComponent<PlayerCharacter>(netId);
            return pc != null ? pc.characterName : "Unknown";
        }

        /// <summary>Get the local player's netId. Returns 0 if not connected.</summary>
        public static uint GetLocalPlayerNetId()
        {
            return NetworkClient.localPlayer != null ? NetworkClient.localPlayer.netId : 0;
        }
    }
}

using Mirror;
using Empire2.Shared.Events;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Zone transition trigger. Place at zone boundaries with a trigger collider.
    /// When a player enters, publishes ZoneTransitionRequestEvent.
    /// ZoneManager (Server layer) subscribes and handles the transition.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class ZoneLine : NetworkBehaviour
    {
        [Header("Destination")]
        [SerializeField] private int destinationZoneId;
        [SerializeField] private Vector3 destinationPosition;
        [SerializeField] private float destinationRotation;

        [Server]
        private void OnTriggerEnter(Collider other)
        {
            var identity = other.GetComponentInParent<NetworkIdentity>();
            if (identity == null) return;

            var pc = identity.GetComponent<PlayerCharacter>();
            if (pc == null) return;

            var conn = identity.connectionToClient;
            if (conn == null) return;

            EventBus.Publish(new ZoneTransitionRequestEvent(
                conn.connectionId, destinationZoneId,
                destinationPosition.x, destinationPosition.y, destinationPosition.z,
                destinationRotation));
        }
    }
}

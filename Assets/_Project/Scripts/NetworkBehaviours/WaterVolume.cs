using Mirror;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Trigger zone defining a body of water. Place in the scene with a trigger collider.
    /// Tracks which players are in the water. Server detects entry/exit.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class WaterVolume : MonoBehaviour
    {
        [Header("Water Config")]
        [SerializeField] private float waterSurfaceY; // Y level of the water surface
        [SerializeField] private float swimDepthThreshold = 1.2f; // How deep before swimming starts

        public float SurfaceY => waterSurfaceY;
        public float SwimThreshold => swimDepthThreshold;

        private void OnTriggerEnter(Collider other)
        {
            if (!NetworkServer.active) return;
            var playerMovement = other.GetComponentInParent<PlayerMovement>();
            if (playerMovement != null)
                playerMovement.EnterWater(this);
        }

        private void OnTriggerExit(Collider other)
        {
            if (!NetworkServer.active) return;
            var playerMovement = other.GetComponentInParent<PlayerMovement>();
            if (playerMovement != null)
                playerMovement.ExitWater();
        }
    }
}

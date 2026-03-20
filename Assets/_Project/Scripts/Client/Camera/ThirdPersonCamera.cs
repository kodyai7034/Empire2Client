using Empire2.Shared.Events;
using UnityEngine;

namespace Empire2.Client
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;

        [Header("Orbit")]
        [SerializeField] private float distance = 8f;
        [SerializeField] private float minDistance = 2f;
        [SerializeField] private float maxDistance = 20f;
        [SerializeField] private float zoomSpeed = 2f;

        [Header("Rotation")]
        [SerializeField] private float rotationSpeed = 3f;
        [SerializeField] private float minPitch = -20f;
        [SerializeField] private float maxPitch = 80f;

        [Header("Collision")]
        [SerializeField] private float collisionRadius = 0.3f;
        [SerializeField] private float collisionPadding = 0.1f;
        [SerializeField] private float snapInSpeed = 20f;
        [SerializeField] private float easeOutSpeed = 5f;

        [Header("Offset")]
        [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.5f, 0f);

        private float yaw;
        private float pitch = 20f;
        private float currentDistance;
        private LayerMask collisionLayers;

        private void Awake()
        {
            EventBus.Subscribe<LocalPlayerSpawnedEvent>(OnLocalPlayerSpawned);
            currentDistance = distance;

            // Collide with everything except Player (layer 6) and Ignore Raycast (layer 2)
            collisionLayers = ~(1 << 6 | 1 << 2);
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<LocalPlayerSpawnedEvent>(OnLocalPlayerSpawned);
        }

        private void OnLocalPlayerSpawned(LocalPlayerSpawnedEvent evt)
        {
            if (evt.PlayerObject != null)
                target = evt.PlayerObject.transform;
        }

        private void LateUpdate()
        {
            if (target == null) return;

            if (UnityEngine.Input.GetMouseButton(1))
            {
                yaw += UnityEngine.Input.GetAxis("Mouse X") * rotationSpeed;
                pitch -= UnityEngine.Input.GetAxis("Mouse Y") * rotationSpeed;
                pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            }

            float scroll = UnityEngine.Input.GetAxis("Mouse ScrollWheel");
            distance -= scroll * zoomSpeed;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);

            var rotation = Quaternion.Euler(pitch, yaw, 0f);
            var pivot = target.position + targetOffset;
            var direction = -(rotation * Vector3.forward);

            // Determine target distance (collision or desired)
            float targetDistance = distance;
            if (Physics.SphereCast(pivot, collisionRadius, direction, out RaycastHit hit,
                    distance, collisionLayers, QueryTriggerInteraction.Ignore))
            {
                float collisionDist = hit.distance - collisionPadding;
                if (collisionDist < minDistance) collisionDist = minDistance;
                targetDistance = collisionDist;
            }

            // Smooth: snap in fast, ease out slowly
            float speed = (targetDistance < currentDistance) ? snapInSpeed : easeOutSpeed;
            currentDistance = Mathf.MoveTowards(currentDistance, targetDistance, speed * Time.deltaTime);

            transform.position = pivot + direction * currentDistance;
            transform.LookAt(pivot);
        }
    }
}

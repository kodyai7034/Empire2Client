using Empire2.NetworkBehaviours;
using Empire2.Shared.Events;
using UnityEngine;

namespace Empire2.Client
{
    public enum CameraMode
    {
        ThirdPerson,
        FirstPerson,
        OverTheShoulder
    }

    public class ThirdPersonCamera : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;

        [Header("Orbit")]
        [SerializeField] private float distance = 8f;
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

        [Header("View Modes")]
        [SerializeField] private float minAutoSwitchDistance = 1.0f;
        [SerializeField] private Vector3 firstPersonOffset = new Vector3(0f, 1.6f, 0f);
        [SerializeField] private float shoulderOffset = 1.0f;
        [SerializeField] private float shoulderDistance = 3f;
        [SerializeField] private float maxShoulderDistance = 5f;

        private float yaw;
        private float pitch = 20f;
        private float currentDistance;
        private LayerMask collisionLayers;

        // View mode state
        private CameraMode selectedMode = CameraMode.ThirdPerson;
        private CameraMode activeMode = CameraMode.ThirdPerson;
        private bool isModelHidden;
        private float savedDistance; // distance before entering first-person via F9

        // Smooth transition
        private Vector3 transitionStartPos;
        private float transitionTimer;
        private bool isTransitioning;
        private const float TransitionDuration = 0.3f;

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

            // F9: cycle view modes
            if (UnityEngine.Input.GetKeyDown(KeyCode.F9))
                CycleViewMode();

            // Mouse look (right-click drag)
            if (UnityEngine.Input.GetMouseButton(1))
            {
                yaw += UnityEngine.Input.GetAxis("Mouse X") * rotationSpeed;
                pitch -= UnityEngine.Input.GetAxis("Mouse Y") * rotationSpeed;
                pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            }

            // Scroll wheel zoom (only in third-person modes)
            if (activeMode != CameraMode.FirstPerson || distance > 0f)
            {
                float scroll = UnityEngine.Input.GetAxis("Mouse ScrollWheel");
                if (Mathf.Abs(scroll) > 0.001f)
                {
                    distance -= scroll * zoomSpeed;
                    float maxDist = (selectedMode == CameraMode.OverTheShoulder) ? maxShoulderDistance : maxDistance;
                    distance = Mathf.Clamp(distance, 0f, maxDist);
                }
            }

            // Determine active mode based on zoom and collision
            UpdateActiveMode();

            // Position camera based on active mode
            if (activeMode == CameraMode.FirstPerson)
                UpdateFirstPerson();
            else
                UpdateThirdPerson();

            // Handle smooth transition
            if (isTransitioning)
            {
                transitionTimer += Time.deltaTime;
                float t = Mathf.Clamp01(transitionTimer / TransitionDuration);
                t = t * t * (3f - 2f * t); // smoothstep
                transform.position = Vector3.Lerp(transitionStartPos, transform.position, t);
                if (t >= 1f)
                    isTransitioning = false;
            }
        }

        // ── View Mode Cycling ──────────────────────────────────

        private void CycleViewMode()
        {
            transitionStartPos = transform.position;
            isTransitioning = true;
            transitionTimer = 0f;

            switch (selectedMode)
            {
                case CameraMode.ThirdPerson:
                    selectedMode = CameraMode.FirstPerson;
                    savedDistance = distance;
                    distance = 0f;
                    break;
                case CameraMode.FirstPerson:
                    selectedMode = CameraMode.OverTheShoulder;
                    distance = shoulderDistance;
                    break;
                case CameraMode.OverTheShoulder:
                    selectedMode = CameraMode.ThirdPerson;
                    distance = savedDistance > minAutoSwitchDistance ? savedDistance : 8f;
                    break;
            }

            ApplyViewMode(selectedMode);
        }

        private void ApplyViewMode(CameraMode mode)
        {
            activeMode = mode;

            if (mode == CameraMode.FirstPerson)
                HideLocalPlayerModel();
            else
                ShowLocalPlayerModel();
        }

        private void UpdateActiveMode()
        {
            // Scroll-to-first-person: zoom all the way in
            if (selectedMode != CameraMode.FirstPerson && distance <= 0.01f)
            {
                if (activeMode != CameraMode.FirstPerson)
                    ApplyViewMode(CameraMode.FirstPerson);
                return;
            }

            // Scroll back out from first-person (only if we got there via scroll, not F9)
            if (selectedMode != CameraMode.FirstPerson && distance > minAutoSwitchDistance &&
                activeMode == CameraMode.FirstPerson)
            {
                ApplyViewMode(selectedMode);
                return;
            }

            // If user explicitly selected first-person via F9, stay there
            if (selectedMode == CameraMode.FirstPerson)
            {
                activeMode = CameraMode.FirstPerson;
                return;
            }

            // Collision auto-switch is handled in UpdateThirdPerson
        }

        // ── First Person ───────────────────────────────────────

        private void UpdateFirstPerson()
        {
            var pivot = target.position + firstPersonOffset;
            var rotation = Quaternion.Euler(pitch, yaw, 0f);

            transform.position = pivot;
            transform.rotation = rotation;

            currentDistance = 0f;
        }

        // ── Third Person (and Over-the-Shoulder) ───────────────

        private void UpdateThirdPerson()
        {
            var rotation = Quaternion.Euler(pitch, yaw, 0f);
            var pivot = target.position + targetOffset;
            var direction = -(rotation * Vector3.forward);

            // Determine target distance (collision or desired)
            float targetDistance = distance;
            if (Physics.SphereCast(pivot, collisionRadius, direction, out RaycastHit hit,
                    distance, collisionLayers, QueryTriggerInteraction.Ignore))
            {
                float collisionDist = hit.distance - collisionPadding;
                if (collisionDist < 0f) collisionDist = 0f;
                targetDistance = collisionDist;
            }

            // Collision auto-switch to first-person
            if (targetDistance < minAutoSwitchDistance && activeMode != CameraMode.FirstPerson)
            {
                ApplyViewMode(CameraMode.FirstPerson);
                UpdateFirstPerson();
                return;
            }

            // Restore from collision-forced first-person
            if (activeMode == CameraMode.FirstPerson && targetDistance >= minAutoSwitchDistance)
            {
                ApplyViewMode(selectedMode);
            }

            // Smooth: snap in fast, ease out slowly
            float speed = (targetDistance < currentDistance) ? snapInSpeed : easeOutSpeed;
            currentDistance = Mathf.MoveTowards(currentDistance, targetDistance, speed * Time.deltaTime);

            Vector3 cameraPos = pivot + direction * currentDistance;

            // Over-the-shoulder horizontal offset
            if (activeMode == CameraMode.OverTheShoulder)
            {
                var rightDir = rotation * Vector3.right;
                cameraPos += rightDir * shoulderOffset;
            }

            transform.position = cameraPos;
            transform.LookAt(pivot);
        }

        // ── Model Hide/Show ────────────────────────────────────

        private void HideLocalPlayerModel()
        {
            if (isModelHidden) return;
            SetModelRenderersEnabled(false);
            isModelHidden = true;
        }

        private void ShowLocalPlayerModel()
        {
            if (!isModelHidden) return;
            SetModelRenderersEnabled(true);
            isModelHidden = false;
        }

        private void SetModelRenderersEnabled(bool enabled)
        {
            if (target == null) return;
            var playerModel = target.GetComponent<PlayerModel>();
            if (playerModel == null || playerModel.CurrentModel == null) return;

            foreach (var renderer in playerModel.CurrentModel.GetComponentsInChildren<Renderer>())
                renderer.enabled = enabled;
        }
    }
}

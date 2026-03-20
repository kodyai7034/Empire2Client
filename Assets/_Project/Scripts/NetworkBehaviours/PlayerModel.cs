using Mirror;
using Empire2.Shared.Data;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Handles race model spawning and animator setup.
    /// Listens to PlayerCharacter's race SyncVar to swap models.
    /// Client-side visual only — no game logic.
    /// </summary>
    [RequireComponent(typeof(PlayerCharacter))]
    public class PlayerModel : NetworkBehaviour
    {
        [Header("Race Models")]
        [SerializeField] private GameObject[] raceModelPrefabs;
        [SerializeField] private RuntimeAnimatorController animatorController;

        private PlayerCharacter playerCharacter;
        private GameObject currentModel;
        private RaceType lastRace;

        private void Awake()
        {
            playerCharacter = GetComponent<PlayerCharacter>();
        }

        public override void OnStartClient()
        {
            base.OnStartClient();
            SpawnModel(playerCharacter.race);
            lastRace = playerCharacter.race;

            // Hide the default capsule mesh
            var meshRenderer = GetComponent<MeshRenderer>();
            if (meshRenderer != null)
                meshRenderer.enabled = false;
        }

        private void Update()
        {
            // Watch for race changes (SyncVar hook alternative — works without hook on PlayerCharacter)
            if (isClient && playerCharacter.race != lastRace)
            {
                lastRace = playerCharacter.race;
                SpawnModel(lastRace);
            }
        }

        private void LateUpdate()
        {
            // Pin model to parent origin every frame.
            // Even with applyRootMotion=false, some Mixamo animations have forward
            // displacement baked into the skeleton hierarchy (RootT curves) that can
            // drift the model's local position away from the parent transform.
            // The CharacterController on the parent is the sole authority on position.
            if (currentModel != null)
            {
                currentModel.transform.localPosition = Vector3.zero;
                currentModel.transform.localRotation = Quaternion.identity;
            }
        }

        public GameObject CurrentModel => currentModel;

        private void SpawnModel(RaceType raceType)
        {
            if (currentModel != null)
                Destroy(currentModel);

            int index = (int)raceType;
            if (raceModelPrefabs == null || index >= raceModelPrefabs.Length || raceModelPrefabs[index] == null)
                return;

            currentModel = Instantiate(raceModelPrefabs[index], transform);
            currentModel.transform.localPosition = Vector3.zero;
            currentModel.transform.localRotation = Quaternion.identity;

            if (animatorController != null)
            {
                var animator = currentModel.GetComponent<Animator>();
                if (animator == null)
                    animator = currentModel.AddComponent<Animator>();
                animator.runtimeAnimatorController = animatorController;

                animator.applyRootMotion = false;

                // Add RootMotionDisabler — its OnAnimatorMove() callback fully suppresses
                // humanoid body position offsets that cause the mesh to drift forward
                // even when applyRootMotion is false.
                if (currentModel.GetComponent<RootMotionDisabler>() == null)
                    currentModel.AddComponent<RootMotionDisabler>();
            }
        }
    }
}

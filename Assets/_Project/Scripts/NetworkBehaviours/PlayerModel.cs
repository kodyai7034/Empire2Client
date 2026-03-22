using Mirror;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Handles race model spawning and animator setup.
    /// Resolves model prefabs from RaceDatabase via GameDatabases registry — no Inspector wiring needed.
    /// Client-side visual only — no game logic.
    /// </summary>
    [RequireComponent(typeof(PlayerCharacter))]
    public class PlayerModel : NetworkBehaviour
    {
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
            if (isClient && playerCharacter.race != lastRace)
            {
                lastRace = playerCharacter.race;
                SpawnModel(lastRace);
            }
        }

        private void LateUpdate()
        {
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

            // Look up model prefab from RaceDatabase — data-driven, no parallel array
            var raceDb = GameDatabases.Instance?.raceDatabase;
            if (raceDb == null) { Debug.LogWarning("[PlayerModel] RaceDatabase is null"); return; }

            var raceDef = raceDb.GetRace(raceType);
            if (raceDef == null) { Debug.LogWarning($"[PlayerModel] No RaceDefinition for {raceType}"); return; }

            // Use class-specific model if available (warriors get plate, casters get robes)
            var prefab = raceDef.modelPrefab;
            if (playerCharacter != null)
                prefab = raceDef.GetModelForClass(playerCharacter.classType);
            if (prefab == null) prefab = raceDef.modelPrefab;
            if (prefab == null) { Debug.LogWarning($"[PlayerModel] No model prefab for {raceType}"); return; }

            currentModel = Instantiate(prefab, transform);
            currentModel.transform.localPosition = Vector3.zero;
            currentModel.transform.localRotation = Quaternion.identity;

            // Set up animator: assign shared controller and disable root motion
            var animator = currentModel.GetComponent<Animator>();
            if (animator == null)
                animator = currentModel.AddComponent<Animator>();

            var config = GameDatabases.Instance?.gameConfig;
            if (config != null && config.playerAnimatorController != null)
                animator.runtimeAnimatorController = config.playerAnimatorController;

            animator.applyRootMotion = false;

            if (currentModel.GetComponent<RootMotionDisabler>() == null)
                currentModel.AddComponent<RootMotionDisabler>();
        }
    }
}

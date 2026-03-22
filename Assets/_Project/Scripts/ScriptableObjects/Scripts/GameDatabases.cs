using UnityEngine;

namespace Empire2.ScriptableObjects
{
    /// <summary>
    /// Central registry for all game database assets. Singleton loaded from Resources/.
    /// Components access databases via GameDatabases.Instance instead of per-component
    /// SerializeField wiring. Adding a new database = one field here, zero wiring.
    /// </summary>
    [CreateAssetMenu(fileName = "GameDatabases", menuName = "Empire2/Game Databases")]
    public class GameDatabases : ScriptableObject
    {
        [Header("Core Databases")]
        public RaceDatabase raceDatabase;
        public ClassDatabase classDatabase;
        public ItemDatabase itemDatabase;
        public QuestDatabase questDatabase;
        public AbilityDatabase abilityDatabase;
        public GameConfig gameConfig;

        // ── Singleton ────────────────────────────────────────────

        private static GameDatabases _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic() => _instance = null;

        public static GameDatabases Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Resources.Load<GameDatabases>("GameDatabases");
                    if (_instance == null)
                        Debug.LogError("[GameDatabases] Failed to load from Resources/GameDatabases. Run Empire2 > Create GameDatabases.");
                }
                return _instance;
            }
        }

        private void OnEnable()
        {
            // Validate all references on load
            if (raceDatabase == null) Debug.LogWarning("[GameDatabases] RaceDatabase is null.");
            if (classDatabase == null) Debug.LogWarning("[GameDatabases] ClassDatabase is null.");
            if (itemDatabase == null) Debug.LogWarning("[GameDatabases] ItemDatabase is null.");
            if (questDatabase == null) Debug.LogWarning("[GameDatabases] QuestDatabase is null.");
            if (abilityDatabase == null) Debug.LogWarning("[GameDatabases] AbilityDatabase is null.");
            if (gameConfig == null) Debug.LogWarning("[GameDatabases] GameConfig is null.");
        }
    }
}

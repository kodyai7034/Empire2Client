#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using Empire2.ScriptableObjects;

/// <summary>
/// Creates and auto-populates the GameDatabases singleton asset in Resources/.
/// Run via Empire2 > Create GameDatabases. Idempotent.
/// </summary>
public static class CreateGameDatabases
{
    private const string AssetPath = "Assets/_Project/Resources/GameDatabases.asset";

    [MenuItem("Empire2/Create GameDatabases")]
    public static void Create()
    {
        // Ensure Resources directory exists
        if (!AssetDatabase.IsValidFolder("Assets/_Project/Resources"))
            AssetDatabase.CreateFolder("Assets/_Project", "Resources");

        // Load or create
        var db = AssetDatabase.LoadAssetAtPath<GameDatabases>(AssetPath);
        if (db == null)
        {
            db = ScriptableObject.CreateInstance<GameDatabases>();
            AssetDatabase.CreateAsset(db, AssetPath);
            Debug.Log("[GameDatabases] Created new GameDatabases asset.");
        }

        // Auto-populate by scanning for database assets
        db.raceDatabase = FindAsset<RaceDatabase>();
        db.classDatabase = FindAsset<ClassDatabase>();
        db.itemDatabase = FindAsset<ItemDatabase>();
        db.questDatabase = FindAsset<QuestDatabase>();
        db.abilityDatabase = FindAsset<AbilityDatabase>();
        db.gameConfig = FindAsset<GameConfig>();

        EditorUtility.SetDirty(db);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        int populated = 0;
        if (db.raceDatabase != null) populated++;
        if (db.classDatabase != null) populated++;
        if (db.itemDatabase != null) populated++;
        if (db.questDatabase != null) populated++;
        if (db.abilityDatabase != null) populated++;
        if (db.gameConfig != null) populated++;

        Debug.Log($"[GameDatabases] Populated {populated}/6 databases.");
    }

    private static T FindAsset<T>() where T : ScriptableObject
    {
        var guids = AssetDatabase.FindAssets($"t:{typeof(T).Name}");
        if (guids.Length == 0)
        {
            Debug.LogWarning($"[GameDatabases] No {typeof(T).Name} asset found.");
            return null;
        }
        if (guids.Length > 1)
            Debug.LogWarning($"[GameDatabases] Multiple {typeof(T).Name} assets found — using first.");

        var path = AssetDatabase.GUIDToAssetPath(guids[0]);
        return AssetDatabase.LoadAssetAtPath<T>(path);
    }
}
#endif

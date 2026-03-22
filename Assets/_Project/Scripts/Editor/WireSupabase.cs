using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class WireSupabase
{
    [MenuItem("Empire2/Wire Supabase Config")]
    public static void Wire()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Boot.unity");

        var gnm = Object.FindFirstObjectByType<Empire2.GameNetworkManager>();
        if (gnm == null)
        {
            Debug.LogError("[WireSupabase] GameNetworkManager not found!");
            return;
        }

        var so = new SerializedObject(gnm);
        so.FindProperty("supabaseProjectRef").stringValue = "waphqwttudfgjeeiqrne";
        so.FindProperty("supabaseServiceKey").stringValue =
            "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6IndhcGhxd3R0dWRmZ2plZWlxcm5lIiwicm9sZSI6InNlcnZpY2Vfcm9sZSIsImlhdCI6MTc3MzYwMjIyOCwiZXhwIjoyMDg5MTc4MjI4fQ.S5WL6DTYg95r0hvlq0JruS5wES_tL60oMzp21S3kwgM";
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[WireSupabase] Supabase config set on GameNetworkManager.");
    }
}

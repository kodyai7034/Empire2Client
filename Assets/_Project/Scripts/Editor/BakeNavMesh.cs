#pragma warning disable CS0618
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.AI;

public static class BakeNavMesh
{
    [MenuItem("Empire2/Bake World NavMesh")]
    public static void Bake()
    {
        if (Application.isPlaying)
        {
            Debug.LogError("[NavMesh] Cannot bake during play mode. Stop playing first.");
            return;
        }

        EditorSceneManager.OpenScene("Assets/_Project/Scenes/World.unity");

        NavMeshBuilder.BuildNavMesh();

        var scene = EditorSceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("[NavMesh] Baked NavMesh for World scene.");
    }
}
#pragma warning restore CS0618

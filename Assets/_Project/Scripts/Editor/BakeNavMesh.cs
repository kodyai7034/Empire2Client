using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.AI;

public static class BakeNavMesh
{
    [MenuItem("Empire2/Bake World NavMesh")]
    public static void Bake()
    {
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/World.unity");

        // Unity's built-in legacy NavMesh bake
        NavMeshBuilder.BuildNavMesh();

        var scene = EditorSceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("[NavMesh] Baked NavMesh for World scene.");
    }
}

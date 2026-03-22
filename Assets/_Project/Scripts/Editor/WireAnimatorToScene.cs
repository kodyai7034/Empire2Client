using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Animations;

public static class WireAnimatorToScene
{
    [MenuItem("Empire2/Wire Animator Controller to CharCreate")]
    public static void Wire()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/CharacterSelect.unity");

        var createUI = Object.FindFirstObjectByType<Empire2.Client.UI.CharacterCreateUI>();
        if (createUI == null)
        {
            Debug.LogError("[WireAnimator] CharacterCreateUI not found!");
            return;
        }

        var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
            "Assets/_Project/Art/Animations/CharacterAnimator.controller");
        if (controller == null)
        {
            Debug.LogError("[WireAnimator] CharacterAnimator.controller not found!");
            return;
        }

        var so = new SerializedObject(createUI);
        so.FindProperty("idleAnimatorController").objectReferenceValue = controller;
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[WireAnimator] AnimatorController wired to CharacterCreateUI.");
    }
}

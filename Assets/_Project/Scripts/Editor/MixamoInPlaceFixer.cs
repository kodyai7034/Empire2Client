using UnityEngine;
using UnityEditor;

/// <summary>
/// Fixes Mixamo animations that have forward displacement on the Hips bone.
/// Strips the XZ translation from the Hips so locomotion animations play in-place.
/// The CharacterController handles all actual movement.
///
/// Run via Empire2 > Fix Mixamo In-Place Animations
/// </summary>
public static class MixamoInPlaceFixer
{
    private const string AnimPath = "Assets/_Project/Art/Animations/";

    // Only fix locomotion clips that loop — one-shot clips (jump, attack, death) are fine
    private static readonly string[] ClipsToFix =
    {
        "idle.fbx",
        "standard_walk.fbx",
        "slow_run.fbx",
        "left_strafe_walking.fbx",
        "right_strafe_walking.fbx",
        "walking_backwards.fbx"
    };

    [MenuItem("Empire2/Fix Mixamo In-Place Animations")]
    public static void Fix()
    {
        foreach (var filename in ClipsToFix)
        {
            FixClip(filename);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[MixamoFix] All locomotion clips fixed for in-place playback.");
    }

    static void FixClip(string filename)
    {
        var path = AnimPath + filename;
        var objects = AssetDatabase.LoadAllAssetsAtPath(path);

        AnimationClip sourceClip = null;
        foreach (var obj in objects)
        {
            if (obj is AnimationClip clip && !clip.name.StartsWith("__preview__"))
            {
                sourceClip = clip;
                break;
            }
        }

        if (sourceClip == null)
        {
            Debug.LogWarning($"[MixamoFix] No clip found in {filename}");
            return;
        }

        // Get all curves from the clip
        var bindings = AnimationUtility.GetCurveBindings(sourceClip);

        bool foundHipMotion = false;
        foreach (var binding in bindings)
        {
            // Find Hips bone position curves — these are what cause the forward drift
            // Mixamo uses "mixamorig:Hips" as the bone name
            bool isHipBone = binding.path.EndsWith("Hips") ||
                             binding.path.Contains("mixamorig:Hips");
            bool isPositionXZ = binding.propertyName == "m_LocalPosition.x" ||
                                binding.propertyName == "m_LocalPosition.z";

            if (isHipBone && isPositionXZ)
            {
                // Get the original curve
                var curve = AnimationUtility.GetEditorCurve(sourceClip, binding);
                if (curve == null || curve.keys.Length == 0) continue;

                // Flatten to the first frame's value — the hip stays at its starting XZ position
                // This removes forward/lateral drift while preserving the hip's base offset
                float startValue = curve.keys[0].value;
                var flatKeys = new Keyframe[2];
                flatKeys[0] = new Keyframe(curve.keys[0].time, startValue);
                flatKeys[1] = new Keyframe(curve.keys[curve.keys.Length - 1].time, startValue);

                // Set flat tangents
                flatKeys[0].outTangent = 0f;
                flatKeys[1].inTangent = 0f;

                var flatCurve = new AnimationCurve(flatKeys);
                AnimationUtility.SetEditorCurve(sourceClip, binding, flatCurve);

                foundHipMotion = true;
                Debug.Log($"[MixamoFix] Flattened {binding.path}.{binding.propertyName} in {filename}");
            }
        }

        if (!foundHipMotion)
            Debug.Log($"[MixamoFix] No hip XZ motion found in {filename} (may already be in-place)");
    }
}

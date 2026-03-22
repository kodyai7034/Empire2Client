#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Empire2.Client;
using Empire2.Shared.Data;

/// <summary>
/// Adds WeatherRenderer to the camera in the World scene with all 7 presets configured.
/// Run via Empire2 > Setup Weather Renderer.
/// </summary>
public static class SetupWeatherRenderer
{
    [MenuItem("Empire2/Setup Weather Renderer")]
    public static void Setup()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/World.unity");

        // Find the camera
        var cam = Camera.main;
        if (cam == null)
        {
            cam = Object.FindFirstObjectByType<Camera>();
        }
        if (cam == null)
        {
            Debug.LogError("[WeatherRenderer] No camera found in World scene!");
            return;
        }

        // Add or get WeatherRenderer
        var renderer = cam.GetComponent<WeatherRenderer>();
        if (renderer == null)
            renderer = cam.gameObject.AddComponent<WeatherRenderer>();

        // Load weather particle prefabs
        var rainPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Weather/RainParticles.prefab");
        var heavyRainPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Weather/HeavyRainParticles.prefab");
        var snowPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Weather/SnowParticles.prefab");
        var stormPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Weather/StormParticles.prefab");

        // Configure presets via SerializedObject
        var so = new SerializedObject(renderer);
        var presetsProp = so.FindProperty("presets");

        if (presetsProp == null)
        {
            Debug.LogError("[WeatherRenderer] Cannot find 'presets' field. Is WeatherRenderer compiled?");
            return;
        }

        presetsProp.arraySize = 7;

        // 0: Clear
        SetPreset(presetsProp, 0, WeatherType.Clear, null,
            false, FogMode.Linear, 0f, Color.grey, 1.0f, false);

        // 1: Cloudy
        SetPreset(presetsProp, 1, WeatherType.Cloudy, null,
            false, FogMode.Linear, 0f, Color.grey, 0.85f, false);

        // 2: Rain
        SetPreset(presetsProp, 2, WeatherType.Rain, rainPrefab,
            true, FogMode.Linear, 0.01f, new Color(0.5f, 0.5f, 0.55f), 0.7f, false);

        // 3: HeavyRain
        SetPreset(presetsProp, 3, WeatherType.HeavyRain, heavyRainPrefab,
            true, FogMode.Linear, 0.02f, new Color(0.35f, 0.35f, 0.4f), 0.5f, false);

        // 4: Snow
        SetPreset(presetsProp, 4, WeatherType.Snow, snowPrefab,
            true, FogMode.Linear, 0.015f, new Color(0.8f, 0.8f, 0.85f), 0.75f, false);

        // 5: Fog
        SetPreset(presetsProp, 5, WeatherType.Fog, null,
            true, FogMode.Exponential, 0.05f, new Color(0.6f, 0.6f, 0.65f), 0.6f, false);

        // 6: Storm
        SetPreset(presetsProp, 6, WeatherType.Storm, stormPrefab,
            true, FogMode.Linear, 0.03f, new Color(0.25f, 0.25f, 0.3f), 0.4f, true);

        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("[WeatherRenderer] Added to camera with 7 weather presets configured.");
    }

    static void SetPreset(SerializedProperty presets, int index, WeatherType type,
        GameObject particlePrefab, bool fogEnabled, FogMode fogMode, float fogDensity,
        Color fogColor, float ambientMultiplier, bool hasLightning)
    {
        var preset = presets.GetArrayElementAtIndex(index);
        preset.FindPropertyRelative("type").enumValueIndex = (int)type;
        preset.FindPropertyRelative("particlePrefab").objectReferenceValue = particlePrefab;
        preset.FindPropertyRelative("fogEnabled").boolValue = fogEnabled;
        preset.FindPropertyRelative("fogMode").enumValueIndex = (int)fogMode;
        preset.FindPropertyRelative("fogDensity").floatValue = fogDensity;
        preset.FindPropertyRelative("fogColor").colorValue = fogColor;
        preset.FindPropertyRelative("ambientMultiplier").floatValue = ambientMultiplier;
        preset.FindPropertyRelative("hasLightning").boolValue = hasLightning;
    }
}
#endif

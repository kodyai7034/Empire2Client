#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>
/// Creates the campfire scene backdrop for character select/create.
/// Places campfire props, fire particles, lighting, and a fixed camera.
/// Run via Empire2 > Setup Campfire Scene.
/// </summary>
public static class SetupCampfireScene
{
    [MenuItem("Empire2/Setup Campfire Scene")]
    public static void Setup()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Offline.unity");

        // Remove old campfire if exists
        var old = GameObject.Find("CampfireScene");
        if (old != null) Object.DestroyImmediate(old);

        var root = new GameObject("CampfireScene");
        root.isStatic = true;

        // ── Ground plane ────────────────────────────────────────
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "CampfireGround";
        ground.transform.SetParent(root.transform);
        ground.transform.position = new Vector3(0f, -0.01f, 5f);
        ground.transform.localScale = new Vector3(2f, 1f, 2f);
        ground.isStatic = true;
        var groundRenderer = ground.GetComponent<Renderer>();
        if (groundRenderer != null)
            groundRenderer.material.color = new Color(0.15f, 0.1f, 0.05f); // Dark earth

        // ── Campfire (center) ───────────────────────────────────
        var campfirePrefab = LoadPrefab("Assets/Campfire and props/Prefabs/Camfire.prefab");
        var campfire = Place(campfirePrefab, root.transform, new Vector3(0f, 0f, 5f), 0f, 1f);

        // ── Fire particle effects ───────────────────────────────
        var flamesPrefab = LoadPrefab("Assets/EffectExamples/FireExplosionEffects/Prefabs/FlamesParticleEffect.prefab");
        if (flamesPrefab != null)
        {
            var flames = Place(flamesPrefab, root.transform, new Vector3(0f, 0.3f, 5f), 0f, 0.7f);
            if (flames != null) flames.name = "CampfireFlames";
        }

        var smokePrefab = LoadPrefab("Assets/EffectExamples/FireExplosionEffects/Prefabs/SmokeEffect.prefab");
        if (smokePrefab != null)
        {
            var smoke = Place(smokePrefab, root.transform, new Vector3(0f, 0.8f, 5f), 0f, 0.5f);
            if (smoke != null) smoke.name = "CampfireSmoke";
        }

        // Optional: embers/sparks
        var embersPrefab = LoadPrefab("Assets/EffectExamples/FireExplosionEffects/Prefabs/DrippingFlames.prefab");
        if (embersPrefab != null)
        {
            var embers = Place(embersPrefab, root.transform, new Vector3(0f, 0.5f, 5f), 180f, 0.3f);
            if (embers != null) embers.name = "CampfireEmbers";
        }

        // ── Props around fire ───────────────────────────────────
        Place(LoadPrefab("Assets/Campfire and props/Prefabs/Bench.prefab"),
            root.transform, new Vector3(-2f, 0f, 6.5f), -30f, 1f);
        Place(LoadPrefab("Assets/Campfire and props/Prefabs/Stump.prefab"),
            root.transform, new Vector3(2f, 0f, 6f), 45f, 1f);
        Place(LoadPrefab("Assets/Campfire and props/Prefabs/Wooden sticks.prefab"),
            root.transform, new Vector3(-0.5f, 0f, 7f), 90f, 1f);
        Place(LoadPrefab("Assets/Campfire and props/Prefabs/Pan.prefab"),
            root.transform, new Vector3(0.8f, 0.1f, 4.5f), 15f, 1f);
        Place(LoadPrefab("Assets/Campfire and props/Prefabs/Fish.prefab"),
            root.transform, new Vector3(-0.6f, 0.2f, 4.3f), -20f, 1f);
        Place(LoadPrefab("Assets/Campfire and props/Prefabs/Sausage.prefab"),
            root.transform, new Vector3(0.3f, 0.15f, 4.2f), 60f, 1f);

        // Rocks from Polytope
        var rockPrefab = LoadPrefab("Assets/Polytope Studio/Lowpoly_Environments/Prefabs/Rocks/PT_Generic_Rock_01.prefab");
        Place(rockPrefab, root.transform, new Vector3(-1.5f, 0f, 3.5f), 30f, 0.6f);
        Place(rockPrefab, root.transform, new Vector3(2.5f, 0f, 4f), 150f, 0.4f);
        Place(rockPrefab, root.transform, new Vector3(-2.5f, 0f, 7.5f), 200f, 0.5f);

        // ── Lighting ────────────────────────────────────────────
        // Disable existing directional lights
        foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (light.type == LightType.Directional)
                light.gameObject.SetActive(false);
        }

        // Warm fire point light
        var fireLightObj = new GameObject("CampfireLight");
        fireLightObj.transform.SetParent(root.transform);
        fireLightObj.transform.position = new Vector3(0f, 1.5f, 5f);
        var fireLight = fireLightObj.AddComponent<Light>();
        fireLight.type = LightType.Point;
        fireLight.color = new Color(1f, 0.6f, 0.2f); // Warm orange
        fireLight.intensity = 3f;
        fireLight.range = 10f;
        fireLight.shadows = LightShadows.Soft;

        // Cool fill light (prevents silhouettes)
        var fillLightObj = new GameObject("FillLight");
        fillLightObj.transform.SetParent(root.transform);
        fillLightObj.transform.position = new Vector3(0f, 4f, 2f);
        var fillLight = fillLightObj.AddComponent<Light>();
        fillLight.type = LightType.Point;
        fillLight.color = new Color(0.2f, 0.25f, 0.4f); // Cool blue
        fillLight.intensity = 0.3f;
        fillLight.range = 12f;

        // Dark ambient for nighttime
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.04f, 0.04f, 0.08f);

        // ── Camera ──────────────────────────────────────────────
        // Set up a fixed camera for the campfire view
        var cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0f, 2f, 0.5f);
            cam.transform.rotation = Quaternion.Euler(15f, 0f, 0f);
            cam.fieldOfView = 50f;
            cam.backgroundColor = new Color(0.02f, 0.02f, 0.05f); // Near-black sky
        }

        // ── Model spawn point marker ────────────────────────────
        // Create a marker for where the character model should appear
        var modelSpawn = new GameObject("CampfireModelSpawnPoint");
        modelSpawn.transform.SetParent(root.transform);
        modelSpawn.transform.position = new Vector3(1.5f, 0f, 5.5f);
        modelSpawn.transform.rotation = Quaternion.Euler(0f, -30f, 0f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("[CampfireScene] Campfire scene created with fire, props, lighting, and camera. " +
                  "Wire CharacterSelectUI.modelSpawnPoint to 'CampfireModelSpawnPoint' in the Inspector.");
    }

    static GameObject LoadPrefab(string path)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) Debug.LogWarning($"[CampfireScene] Prefab not found: {path}");
        return prefab;
    }

    static GameObject Place(GameObject prefab, Transform parent, Vector3 pos, float rotY, float scale)
    {
        if (prefab == null) return null;
        var obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        obj.transform.SetParent(parent);
        obj.transform.position = pos;
        obj.transform.rotation = Quaternion.Euler(0f, rotY, 0f);
        obj.transform.localScale = Vector3.one * scale;
        obj.isStatic = true;
        return obj;
    }
}
#endif

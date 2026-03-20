using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Mirror;

public static class WorldSceneSetup
{
    [MenuItem("Empire2/Setup World Scene")]
    public static void Setup()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/World.unity");

        // Clear defaults
        foreach (var go in scene.GetRootGameObjects())
            Object.DestroyImmediate(go);

        // --- Terrain ---
        var terrainData = new TerrainData();
        terrainData.heightmapResolution = 513;
        terrainData.size = new Vector3(500f, 50f, 500f);

        // Flatten with a slight base height so players don't fall through at y=0
        float[,] heights = new float[terrainData.heightmapResolution, terrainData.heightmapResolution];
        float baseHeight = 0.02f; // 1 unit above zero given 50 height scale
        for (int x = 0; x < terrainData.heightmapResolution; x++)
            for (int y = 0; y < terrainData.heightmapResolution; y++)
                heights[x, y] = baseHeight;
        terrainData.SetHeights(0, 0, heights);

        // Save terrain data as asset
        var terrainDataPath = "Assets/_Project/Art/WorldTerrain.asset";
        AssetDatabase.CreateAsset(terrainData, terrainDataPath);

        var terrainObj = Terrain.CreateTerrainGameObject(terrainData);
        terrainObj.name = "Terrain";
        terrainObj.transform.position = new Vector3(-250f, 0f, -250f); // Center around origin

        // --- Lighting ---
        var sunObj = new GameObject("Sun");
        var sun = sunObj.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = new Color(1f, 0.95f, 0.84f);
        sun.intensity = 1.2f;
        sun.shadows = LightShadows.Soft;
        sunObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        // Ambient sky color
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.5f, 0.6f, 0.8f);
        RenderSettings.ambientEquatorColor = new Color(0.4f, 0.5f, 0.5f);
        RenderSettings.ambientGroundColor = new Color(0.3f, 0.3f, 0.2f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.7f, 0.75f, 0.85f);
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 80f;
        RenderSettings.fogEndDistance = 200f;

        // --- Camera ---
        var camObj = new GameObject("ThirdPersonCamera");
        camObj.tag = "MainCamera";
        var cam = camObj.AddComponent<Camera>();
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 500f;
        cam.fieldOfView = 60f;
        camObj.AddComponent<Empire2.Client.ThirdPersonCamera>();

        // --- Spawn Markers ---
        // Create visible spawn point markers for a few key locations
        CreateSpawnMarker("SpawnPoint_Default", new Vector3(0f, 1.1f, 0f));
        CreateSpawnMarker("SpawnPoint_North", new Vector3(0f, 1.1f, 50f));
        CreateSpawnMarker("SpawnPoint_East", new Vector3(50f, 1.1f, 0f));

        // --- Some environment props for visual reference ---
        // A few cubes as placeholder buildings
        CreatePlaceholderBuilding("Tower_Center", new Vector3(15f, 1.1f, 15f), new Vector3(4f, 12f, 4f));
        CreatePlaceholderBuilding("Wall_North", new Vector3(0f, 1.1f, 30f), new Vector3(20f, 4f, 1f));
        CreatePlaceholderBuilding("Hut_East", new Vector3(30f, 1.1f, -10f), new Vector3(5f, 3f, 5f));

        // HUD and Chat are now set up by WireModularUI.Setup()
        // Run Empire2 > Wire Modular UI after this to add the UI panels

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[WorldSceneSetup] World scene configured with terrain, lighting, camera, HUD, and chat.");
    }

    static void CreateSpawnMarker(string name, Vector3 position)
    {
        var marker = new GameObject(name);
        marker.transform.position = position;
        // Add a small sphere as visual indicator (editor only)
        var visual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        visual.name = "Visual";
        visual.transform.SetParent(marker.transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = Vector3.one * 0.5f;
        // Remove collider
        Object.DestroyImmediate(visual.GetComponent<SphereCollider>());
    }

    static void CreatePlaceholderBuilding(string name, Vector3 position, Vector3 scale)
    {
        var building = GameObject.CreatePrimitive(PrimitiveType.Cube);
        building.name = name;
        building.transform.position = position + Vector3.up * (scale.y / 2f);
        building.transform.localScale = scale;
        building.isStatic = true;
    }

    // Legacy HUD/Chat canvas methods removed — UI is now set up by WireModularUI.Setup()
}

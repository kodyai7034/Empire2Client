using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class TerrainTextureSetup
{
    [MenuItem("Empire2/Apply Terrain Textures")]
    public static void Setup()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/World.unity");

        var terrain = Object.FindFirstObjectByType<Terrain>();
        if (terrain == null)
        {
            Debug.LogError("[TerrainTex] No terrain found!");
            return;
        }

        var terrainData = terrain.terrainData;

        // Load ground textures
        var grassTex = AssetDatabase.LoadAssetAtPath<Texture2D>(
            "Assets/Polytope Studio/Lowpoly_Environments/Sources/Textures/PT_Ground_Grass_Green_01.png");
        var dirtTex = AssetDatabase.LoadAssetAtPath<Texture2D>(
            "Assets/Polytope Studio/Lowpoly_Environments/Sources/Textures/PT_Ground_Generic_03.png");

        if (grassTex == null || dirtTex == null)
        {
            Debug.LogError("[TerrainTex] Ground textures not found!");
            return;
        }

        // Create terrain layers
        var grassLayer = new TerrainLayer();
        grassLayer.diffuseTexture = grassTex;
        grassLayer.tileSize = new Vector2(15f, 15f);
        grassLayer.tileOffset = Vector2.zero;
        AssetDatabase.CreateAsset(grassLayer, "Assets/_Project/Art/GrassTerrainLayer.terrainlayer");

        var dirtLayer = new TerrainLayer();
        dirtLayer.diffuseTexture = dirtTex;
        dirtLayer.tileSize = new Vector2(12f, 12f);
        dirtLayer.tileOffset = Vector2.zero;
        AssetDatabase.CreateAsset(dirtLayer, "Assets/_Project/Art/DirtTerrainLayer.terrainlayer");

        // Assign layers to terrain
        terrainData.terrainLayers = new TerrainLayer[] { grassLayer, dirtLayer };

        // Paint the terrain — mostly grass with dirt paths
        int alphaWidth = terrainData.alphamapWidth;
        int alphaHeight = terrainData.alphamapHeight;
        float[,,] alphaMaps = new float[alphaWidth, alphaHeight, 2];

        float terrainWidth = terrainData.size.x;
        float terrainLength = terrainData.size.z;

        for (int y = 0; y < alphaHeight; y++)
        {
            for (int x = 0; x < alphaWidth; x++)
            {
                // Convert to world-relative coords (0-1 range)
                float normX = (float)x / alphaWidth;
                float normY = (float)y / alphaHeight;

                // Convert to world position relative to terrain center
                // Terrain is at (-250, 0, -250) with size (500, 50, 500)
                float worldX = normX * terrainWidth - 250f;
                float worldZ = normY * terrainLength - 250f;

                float dirt = 0f;

                // Path from spawn going south (along z axis near x=0)
                float pathDist = Mathf.Abs(worldX);
                if (worldZ < 0 && worldZ > -50f && pathDist < 5f)
                    dirt = Mathf.Clamp01(1f - pathDist / 5f);

                // Dirt around rocky area (west)
                float rockyDist = Vector2.Distance(new Vector2(worldX, worldZ), new Vector2(-50f, 0f));
                if (rockyDist < 25f)
                    dirt = Mathf.Max(dirt, Mathf.Clamp01(1f - rockyDist / 25f) * 0.7f);

                // Dirt around spawn point
                float spawnDist = Vector2.Distance(new Vector2(worldX, worldZ), Vector2.zero);
                if (spawnDist < 10f)
                    dirt = Mathf.Max(dirt, Mathf.Clamp01(1f - spawnDist / 10f) * 0.4f);

                // Add some noise for natural look
                float noise = Mathf.PerlinNoise(worldX * 0.05f, worldZ * 0.05f) * 0.15f;
                dirt = Mathf.Clamp01(dirt + noise * 0.3f);

                alphaMaps[x, y, 0] = 1f - dirt; // grass
                alphaMaps[x, y, 1] = dirt;       // dirt
            }
        }

        terrainData.SetAlphamaps(0, 0, alphaMaps);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[TerrainTex] Terrain textures applied — grass base with dirt paths.");
    }
}

#if UNITY_EDITOR
#pragma warning disable CS0618
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.AI;

/// <summary>
/// Sculpts terrain height variation (hills, valleys, ridges) and paints
/// rock/gravel textures on slopes. Also re-bakes NavMesh.
/// Run via Empire2 > Sculpt Terrain.
/// </summary>
public static class SetupTerrainSculpt
{
    [MenuItem("Empire2/Sculpt Terrain + NavMesh")]
    public static void Setup()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/World.unity");

        var terrain = Object.FindFirstObjectByType<Terrain>();
        if (terrain == null)
        {
            Debug.LogError("[TerrainSculpt] No terrain found in World scene!");
            return;
        }

        var td = terrain.terrainData;
        int res = td.heightmapResolution;
        float[,] heights = td.GetHeights(0, 0, res, res);

        float terrainHeight = td.size.y; // Total Y range
        float baseHeight = 0.03f; // Base flat level as fraction of total height

        // ── Sculpt hills, valleys, ridges ────────────────────────

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float normX = (float)x / (res - 1);
                float normY = (float)y / (res - 1);

                float h = baseHeight;

                // Hill 1: North-center (rolling hill, 8m peak)
                float hill1 = GaussianHill(normX, normY, 0.5f, 0.75f, 0.12f, 8f / terrainHeight);
                h += hill1;

                // Hill 2: Northeast (smaller, 6m peak)
                float hill2 = GaussianHill(normX, normY, 0.7f, 0.8f, 0.08f, 6f / terrainHeight);
                h += hill2;

                // Hill 3: Northwest (gentle slope, 5m peak)
                float hill3 = GaussianHill(normX, normY, 0.25f, 0.7f, 0.1f, 5f / terrainHeight);
                h += hill3;

                // Valley: Southwest depression (-3m from base)
                float valley = GaussianHill(normX, normY, 0.3f, 0.3f, 0.1f, -3f / terrainHeight);
                h += valley;

                // Ridge: East edge (natural zone boundary, 12m)
                float ridgeDist = Mathf.Abs(normX - 0.9f);
                if (ridgeDist < 0.08f)
                {
                    float ridgeHeight = (1f - ridgeDist / 0.08f) * (12f / terrainHeight);
                    // Taper at north/south ends
                    float taper = Mathf.Clamp01(Mathf.Min(normY / 0.15f, (1f - normY) / 0.15f));
                    h += ridgeHeight * taper;
                }

                // Gentle undulation everywhere (Perlin noise, 1-2m variation)
                float noise = Mathf.PerlinNoise(normX * 5f + 100f, normY * 5f + 100f);
                h += noise * (2f / terrainHeight);

                // Keep spawn area flat (within 20m of center)
                float spawnDist = Vector2.Distance(new Vector2(normX, normY), new Vector2(0.5f, 0.5f));
                if (spawnDist < 0.05f)
                {
                    float flattenWeight = 1f - (spawnDist / 0.05f);
                    h = Mathf.Lerp(h, baseHeight, flattenWeight);
                }

                heights[y, x] = Mathf.Clamp01(h);
            }
        }

        // Smooth pass to reduce sharp edges
        float[,] smoothed = new float[res, res];
        for (int y = 1; y < res - 1; y++)
        {
            for (int x = 1; x < res - 1; x++)
            {
                float sum = heights[y, x] * 4f +
                    heights[y - 1, x] + heights[y + 1, x] +
                    heights[y, x - 1] + heights[y, x + 1];
                smoothed[y, x] = sum / 8f;
            }
        }
        // Copy edges
        for (int i = 0; i < res; i++)
        {
            smoothed[0, i] = heights[0, i];
            smoothed[res - 1, i] = heights[res - 1, i];
            smoothed[i, 0] = heights[i, 0];
            smoothed[i, res - 1] = heights[i, res - 1];
        }

        td.SetHeights(0, 0, smoothed);

        // ── Paint rock on slopes ────────────────────────────────
        // If terrain has 4 layers (grass, dirt, rock, gravel), paint rock on steep areas
        if (td.terrainLayers != null && td.terrainLayers.Length >= 3)
        {
            int alphaRes = td.alphamapWidth;
            float[,,] alphas = td.GetAlphamaps(0, 0, alphaRes, alphaRes);
            int layerCount = td.terrainLayers.Length;

            for (int y = 0; y < alphaRes; y++)
            {
                for (int x = 0; x < alphaRes; x++)
                {
                    float normX = (float)x / alphaRes;
                    float normY = (float)y / alphaRes;

                    float steepness = td.GetSteepness(normX, normY);

                    // Paint rock on steep slopes (>20 degrees)
                    if (steepness > 20f && layerCount >= 3)
                    {
                        float rockWeight = Mathf.Clamp01((steepness - 20f) / 15f);
                        // Reduce existing layers proportionally
                        float existing = 0f;
                        for (int l = 0; l < layerCount; l++) existing += alphas[x, y, l];
                        if (existing > 0f)
                        {
                            for (int l = 0; l < layerCount; l++)
                                alphas[x, y, l] *= (1f - rockWeight);
                        }
                        alphas[x, y, 2] += rockWeight; // Layer 2 = rock
                    }
                }
            }
            td.SetAlphamaps(0, 0, alphas);
        }

        // ── Re-bake NavMesh ─────────────────────────────────────
        NavMeshBuilder.BuildNavMesh();
        Debug.Log("[TerrainSculpt] NavMesh re-baked.");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("[TerrainSculpt] Terrain sculpted: 3 hills, 1 valley, 1 ridge, undulation. " +
                  $"Height range: {td.size.y * baseHeight:F1}m to ~{td.size.y * (baseHeight + 12f / terrainHeight):F1}m. NavMesh baked.");
    }

    static float GaussianHill(float x, float y, float cx, float cy, float radius, float height)
    {
        float dx = x - cx;
        float dy = y - cy;
        float dist2 = (dx * dx + dy * dy) / (radius * radius);
        return height * Mathf.Exp(-dist2);
    }
}
#endif

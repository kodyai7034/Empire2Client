using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class WorldEnvironmentSetup
{
    [MenuItem("Empire2/Populate World Environment")]
    public static void Setup()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/World.unity");

        // Remove old placeholder buildings
        foreach (var name in new[] { "Tower_Center", "Wall_North", "Hut_East" })
        {
            var old = GameObject.Find(name);
            if (old != null) Object.DestroyImmediate(old);
        }

        // Load prefabs
        var greenTree = Load("Lowpoly_Environments/Prefabs/Trees/PT_Fruit_Tree_01_green.prefab");
        var appleTree = Load("Lowpoly_Environments/Prefabs/Trees/PT_Fruit_Tree_01_apples.prefab");
        var pineTree = Load("Lowpoly_Environments/Prefabs/Trees/PT_Pine_Tree_03_green.prefab");
        var deadTree = Load("Lowpoly_Environments/Prefabs/Trees/PT_Fruit_Tree_01_dead.prefab");
        var rock = Load("Lowpoly_Environments/Prefabs/Rocks/PT_Generic_Rock_01.prefab");
        var menhir = Load("Lowpoly_Environments/Prefabs/Rocks/PT_Menhir_Rock_02.prefab");
        var oreRock = Load("Lowpoly_Environments/Prefabs/Rocks/PT_Ore_Rock_01.prefab");
        var riverRock = Load("Lowpoly_Environments/Prefabs/Rocks/PT_River_Rock_Pile_02.prefab");
        var shrubGreen = Load("Lowpoly_Environments/Prefabs/Shrubs/PT_Generic_Shrub_01_green.prefab");
        var shrubDead = Load("Lowpoly_Environments/Prefabs/Shrubs/PT_Generic_Shrub_01_dead.prefab");
        var grass = Load("Lowpoly_Environments/Prefabs/Plants/PT_Grass_02.prefab");
        var poppy = Load("Lowpoly_Environments/Prefabs/Flowers/PT_Poppy_02.prefab");
        var mushroom = Load("Lowpoly_Environments/Prefabs/Mushrooms/PT_Caesars_Mushroom_01.prefab");
        var fence = Load("Lowpoly_Village/Prefabs/Modular/Fence/PT_Modular_Fence_Wood_01.prefab");
        var fence2 = Load("Lowpoly_Village/Prefabs/Modular/Fence/PT_Modular_Fence_Wood_02.prefab");
        var gate = Load("Lowpoly_Village/Prefabs/Modular/Fence/PT_Modular_Gate_Wood_01.prefab");
        var bridge = Load("Lowpoly_Village/Prefabs/Bridge/PT_Wooden_Bridge_02.prefab");

        // Create parent objects for organization
        var env = new GameObject("Environment");
        var treesParent = CreateChild(env, "Trees");
        var rocksParent = CreateChild(env, "Rocks");
        var propsParent = CreateChild(env, "Props");
        var vegetationParent = CreateChild(env, "Vegetation");

        // ===== SPAWN AREA (around 0,0) — small clearing with a few trees =====
        float terrainY = 1.0f; // terrain base height

        // Ring of trees around the spawn clearing
        PlaceRing(greenTree, treesParent.transform, Vector3.up * terrainY, 20f, 8, 1.5f);
        PlaceRing(pineTree, treesParent.transform, Vector3.up * terrainY, 28f, 6, 2f);

        // A few accent rocks near spawn
        Place(rock, rocksParent.transform, new Vector3(8f, terrainY, 5f), 0f, 1.5f);
        Place(menhir, rocksParent.transform, new Vector3(-6f, terrainY, 10f), 45f, 1f);
        Place(riverRock, rocksParent.transform, new Vector3(3f, terrainY, -8f), 120f, 1f);

        // Shrubs and flowers near spawn
        PlaceScattered(shrubGreen, vegetationParent.transform, Vector3.up * terrainY, 12f, 25f, 10);
        PlaceScattered(grass, vegetationParent.transform, Vector3.up * terrainY, 5f, 18f, 15);
        PlaceScattered(poppy, vegetationParent.transform, Vector3.up * terrainY, 8f, 15f, 8);

        // ===== FOREST AREA (northeast, 40-80 units out) =====
        var forestCenter = new Vector3(60f, terrainY, 60f);
        PlaceCluster(pineTree, treesParent.transform, forestCenter, 25f, 20, 1.2f, 2.5f);
        PlaceCluster(greenTree, treesParent.transform, forestCenter, 20f, 8, 1f, 1.8f);
        PlaceScattered(shrubGreen, vegetationParent.transform, forestCenter, 5f, 20f, 12);
        PlaceScattered(mushroom, vegetationParent.transform, forestCenter, 5f, 18f, 6);
        Place(deadTree, treesParent.transform, forestCenter + new Vector3(10f, 0, -5f), 30f, 1f);
        Place(deadTree, treesParent.transform, forestCenter + new Vector3(-8f, 0, 12f), 180f, 1.2f);

        // ===== ROCKY AREA (west, around -50, 0) =====
        var rockyCenter = new Vector3(-50f, terrainY, 0f);
        PlaceCluster(rock, rocksParent.transform, rockyCenter, 15f, 8, 1f, 3f);
        Place(menhir, rocksParent.transform, rockyCenter + new Vector3(0, 0, 0), 0f, 2f);
        Place(menhir, rocksParent.transform, rockyCenter + new Vector3(5f, 0, 3f), 60f, 1.5f);
        Place(oreRock, rocksParent.transform, rockyCenter + new Vector3(-8f, 0, 5f), 90f, 1.2f);
        Place(oreRock, rocksParent.transform, rockyCenter + new Vector3(3f, 0, -7f), 200f, 1f);
        PlaceScattered(shrubDead, vegetationParent.transform, rockyCenter, 8f, 18f, 6);

        // ===== PATH AREA (south, fenced path) =====
        if (fence != null)
        {
            for (int i = 0; i < 8; i++)
            {
                Place(fence, propsParent.transform, new Vector3(-3f, terrainY, -10f - i * 4f), 0f, 1f);
                Place(fence2 ?? fence, propsParent.transform, new Vector3(3f, terrainY, -10f - i * 4f), 180f, 1f);
            }
        }
        if (gate != null)
            Place(gate, propsParent.transform, new Vector3(0f, terrainY, -8f), 90f, 1f);

        // Trees along the path
        PlaceRow(appleTree, treesParent.transform, new Vector3(-7f, terrainY, -12f), Vector3.back * 6f, 5, 1.2f);
        PlaceRow(pineTree, treesParent.transform, new Vector3(7f, terrainY, -12f), Vector3.back * 6f, 5, 1.5f);

        // ===== SCATTERED AROUND THE WORLD =====
        // More tree clusters at various points
        PlaceCluster(greenTree, treesParent.transform, new Vector3(-30f, terrainY, 50f), 15f, 6, 1f, 2f);
        PlaceCluster(pineTree, treesParent.transform, new Vector3(40f, terrainY, -40f), 18f, 8, 1.5f, 2.5f);
        PlaceCluster(greenTree, treesParent.transform, new Vector3(-60f, terrainY, -50f), 12f, 5, 1f, 1.8f);

        // Scattered rocks
        PlaceScattered(rock, rocksParent.transform, new Vector3(30f, terrainY, 30f), 10f, 25f, 5);
        PlaceScattered(riverRock, rocksParent.transform, new Vector3(-20f, terrainY, -30f), 8f, 20f, 4);

        // Bridge
        if (bridge != null)
            Place(bridge, propsParent.transform, new Vector3(25f, terrainY, 0f), 0f, 1f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        int total = env.GetComponentsInChildren<Transform>().Length;
        Debug.Log($"[WorldEnv] Placed {total} objects in world environment.");
    }

    // ===== HELPERS =====

    static GameObject Load(string subPath)
    {
        var path = $"Assets/Polytope Studio/{subPath}";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) Debug.LogWarning($"[WorldEnv] Not found: {path}");
        return prefab;
    }

    static GameObject CreateChild(GameObject parent, string name)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent.transform);
        return obj;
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

    static void PlaceRing(GameObject prefab, Transform parent, Vector3 center, float radius, int count, float scale)
    {
        if (prefab == null) return;
        for (int i = 0; i < count; i++)
        {
            float angle = i * (360f / count) + Random.Range(-10f, 10f);
            float r = radius + Random.Range(-3f, 3f);
            var pos = center + new Vector3(
                Mathf.Cos(angle * Mathf.Deg2Rad) * r,
                0f,
                Mathf.Sin(angle * Mathf.Deg2Rad) * r);
            float s = scale * Random.Range(0.8f, 1.3f);
            Place(prefab, parent, pos, Random.Range(0f, 360f), s);
        }
    }

    static void PlaceCluster(GameObject prefab, Transform parent, Vector3 center, float radius, int count, float minScale, float maxScale)
    {
        if (prefab == null) return;
        for (int i = 0; i < count; i++)
        {
            var offset = Random.insideUnitCircle * radius;
            var pos = center + new Vector3(offset.x, 0f, offset.y);
            float s = Random.Range(minScale, maxScale);
            Place(prefab, parent, pos, Random.Range(0f, 360f), s);
        }
    }

    static void PlaceScattered(GameObject prefab, Transform parent, Vector3 center, float minR, float maxR, int count)
    {
        if (prefab == null) return;
        for (int i = 0; i < count; i++)
        {
            float angle = Random.Range(0f, 360f);
            float r = Random.Range(minR, maxR);
            var pos = center + new Vector3(
                Mathf.Cos(angle * Mathf.Deg2Rad) * r,
                0f,
                Mathf.Sin(angle * Mathf.Deg2Rad) * r);
            Place(prefab, parent, pos, Random.Range(0f, 360f), Random.Range(0.6f, 1.2f));
        }
    }

    static void PlaceRow(GameObject prefab, Transform parent, Vector3 start, Vector3 step, int count, float scale)
    {
        if (prefab == null) return;
        for (int i = 0; i < count; i++)
        {
            var pos = start + step * i + new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));
            Place(prefab, parent, pos, Random.Range(0f, 360f), scale * Random.Range(0.9f, 1.2f));
        }
    }
}

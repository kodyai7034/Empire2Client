using UnityEngine;
using UnityEditor;
using System.IO;

public static class ModelPreview
{
    [MenuItem("Empire2/Render Model Preview")]
    public static void RenderPreview()
    {
        // Parse command line args: -previewModel <path> -previewOutput <path>
        var args = System.Environment.GetCommandLineArgs();
        var inputPath = "Assets/Polytope Studio/Lowpoly_Characters/Sources/Fantasy_Races/Meshes_Custom/PT_Male_Human_01.fbx";
        var outputPath = Path.Combine(Application.dataPath, "../human_preview.png");
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "-previewModel" && i + 1 < args.Length)
                inputPath = args[i + 1];
            if (args[i] == "-previewOutput" && i + 1 < args.Length)
                outputPath = args[i + 1];
        }

        Debug.Log($"[ModelPreview] Model: {inputPath}");
        Debug.Log($"[ModelPreview] Output: {outputPath}");

        // Load the model
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(inputPath);
        if (prefab == null)
        {
            Debug.LogError($"[ModelPreview] Could not load: {inputPath}");
            return;
        }

        // Instantiate
        var instance = Object.Instantiate(prefab);
        instance.transform.position = Vector3.zero;
        instance.transform.rotation = Quaternion.Euler(0, 160, 0); // 3/4 view

        // Get bounds
        var bounds = new Bounds(instance.transform.position, Vector3.zero);
        foreach (var renderer in instance.GetComponentsInChildren<Renderer>())
            bounds.Encapsulate(renderer.bounds);

        // Create camera
        var camObj = new GameObject("PreviewCamera");
        var cam = camObj.AddComponent<Camera>();
        cam.backgroundColor = new Color(0.15f, 0.15f, 0.22f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.fieldOfView = 30;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 100f;

        // Position camera
        float dist = bounds.size.magnitude * 2f;
        camObj.transform.position = bounds.center + new Vector3(0, bounds.extents.y * 0.2f, -dist);
        camObj.transform.LookAt(bounds.center + Vector3.up * bounds.extents.y * 0.1f);

        // Light
        var lightObj = new GameObject("PreviewLight");
        var light = lightObj.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.5f;
        light.color = new Color(1f, 0.95f, 0.9f);
        lightObj.transform.rotation = Quaternion.Euler(35, -20, 0);

        var fillObj = new GameObject("FillLight");
        var fill = fillObj.AddComponent<Light>();
        fill.type = LightType.Directional;
        fill.intensity = 0.8f;
        fill.color = new Color(0.8f, 0.85f, 1f);
        fillObj.transform.rotation = Quaternion.Euler(60, 160, 0);

        // Render
        var rt = new RenderTexture(800, 1000, 24);
        cam.targetTexture = rt;
        cam.Render();

        // Read pixels
        RenderTexture.active = rt;
        var tex = new Texture2D(800, 1000, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 800, 1000), 0, 0);
        tex.Apply();

        // Save PNG
        var bytes = tex.EncodeToPNG();
        File.WriteAllBytes(outputPath, bytes);
        Debug.Log($"[ModelPreview] Saved: {outputPath} ({bytes.Length} bytes)");

        // Cleanup
        RenderTexture.active = null;
        cam.targetTexture = null;
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(tex);
        Object.DestroyImmediate(instance);
        Object.DestroyImmediate(camObj);
        Object.DestroyImmediate(lightObj);
        Object.DestroyImmediate(fillObj);
    }
}

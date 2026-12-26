#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class HafenE46PrefabBuilder
{
    private const string ModelPath = "Assets/Models/bmw_m3_e46.glb";
    private const string PrefabFolder = "Assets/Resources/Vehicles";
    private const string PrefabPath = PrefabFolder + "/BMW_M3_E46.prefab";

    static HafenE46PrefabBuilder()
    {
        EditorApplication.delayCall += BuildIfReady;
    }

    [MenuItem("Hafenkurve/4 - Build BMW M3 E46 Prefab")]
    public static void BuildIfReady()
    {
        if (!File.Exists(ModelPath))
        {
            Debug.LogError("E46 GLB fehlt: " + ModelPath);
            return;
        }

        GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
        if (source == null)
        {
            Debug.LogWarning("E46 GLB ist noch nicht importiert. Prüfe, ob Unity glTFast 6.21.0 installiert und der Import abgeschlossen ist.");
            return;
        }

        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder(PrefabFolder))
            AssetDatabase.CreateFolder("Assets/Resources", "Vehicles");

        if (File.Exists(PrefabPath))
            AssetDatabase.DeleteAsset(PrefabPath);

        var wrapper = new GameObject("BMW_M3_E46");
        var visual = PrefabUtility.InstantiatePrefab(source) as GameObject;
        if (visual == null)
            visual = Object.Instantiate(source);

        visual.name = "BMW_E46_Visual";
        visual.transform.SetParent(wrapper.transform, false);
        // The source mesh is Y-longitudinal and Z-up; orient it to Unity's Y-up, +Z-forward vehicle axes.
        visual.transform.localRotation = Quaternion.Euler(-90f, 180f, 0f);
        visual.transform.localPosition = new Vector3(0f, -.02f, 0f);
        visual.transform.localScale = Vector3.one;

        PrefabUtility.SaveAsPrefabAsset(wrapper, PrefabPath);
        Object.DestroyImmediate(wrapper);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("BMW M3 E46 Prefab erstellt: " + PrefabPath);
    }
}

public sealed class HafenE46ImportPostprocessor : AssetPostprocessor
{
    private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets,
        string[] movedAssets, string[] movedFromAssetPaths)
    {
        foreach (string path in importedAssets)
        {
            if (path == "Assets/Models/bmw_m3_e46.glb")
            {
                EditorApplication.delayCall += HafenE46PrefabBuilder.BuildIfReady;
                break;
            }
        }
    }
}
#endif

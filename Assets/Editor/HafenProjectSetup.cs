#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

[InitializeOnLoad]
public static class HafenProjectSetup
{
    static HafenProjectSetup()
    {
        EditorApplication.delayCall += EnsureMainScene;
    }

    [MenuItem("Hafenkurve/Setup Android Demo Scene")]
    public static void EnsureMainScene()
    {
        const string folder = "Assets/Scenes";
        const string scenePath = folder + "/Main.unity";
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
        if (!File.Exists(scenePath))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, scenePath);
        }
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(scenePath, true)
        };
        AssetDatabase.Refresh();
    }
}
#endif

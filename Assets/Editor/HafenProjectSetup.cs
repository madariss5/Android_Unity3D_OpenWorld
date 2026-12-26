#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor.Build;
using System.IO;

[InitializeOnLoad]
public static class HafenProjectSetup
{
    private const string MainScenePath = "Assets/Scenes/Main.unity";
    private const string ManifestPath = "Packages/manifest.json";

    static HafenProjectSetup()
    {
        EditorApplication.delayCall += EnsureMainScene;
    }

    [MenuItem("Hafenkurve/1 - Create or Repair Main Scene")]
    public static void EnsureMainScene()
    {
        const string folder = "Assets/Scenes";
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
        if (!File.Exists(MainScenePath))
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, MainScenePath);
        }

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MainScenePath, true)
        };
        AssetDatabase.Refresh();
    }

    [MenuItem("Hafenkurve/2 - Configure Android ARM64")]
    public static void ConfigureAndroid()
    {
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.madariss5.hafenkurve");
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;

        bool switched = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        if (!switched)
            Debug.LogError("Hafenkurve: Unity konnte nicht auf Android wechseln. Android Build Support (SDK, NDK, OpenJDK) in Unity Hub installieren.");
        else
            Debug.Log("Hafenkurve: Android ARM64, IL2CPP, Landscape und Gradle wurden konfiguriert. Vor dem Build Android SDK/NDK in Unity prüfen.");
    }

    [MenuItem("Hafenkurve/3 - Validate Project")]
    public static void ValidateProject()
    {
        int errors = 0;
        int warnings = 0;
        if (!File.Exists(MainScenePath))
        {
            Debug.LogError("Validation: Main scene fehlt. Hafenkurve/1 ausführen.");
            errors++;
        }
        if (!File.Exists(ManifestPath))
        {
            Debug.LogError("Validation: Packages/manifest.json fehlt.");
            errors++;
        }
        else if (!File.ReadAllText(ManifestPath).Contains("com.unity.ugui"))
        {
            Debug.LogError("Validation: com.unity.ugui fehlt; Touch-UI kann nicht kompiliert werden.");
            errors++;
        }

        bool sceneInBuild = false;
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            if (scene.enabled && scene.path == MainScenePath) sceneInBuild = true;
        if (!sceneInBuild)
        {
            Debug.LogError("Validation: Main scene ist nicht in Build Settings aktiviert.");
            errors++;
        }
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            Debug.LogWarning("Validation: Aktives Build Target ist nicht Android. Hafenkurve/2 ausführen.");
            warnings++;
        }
        if (PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64)
        {
            Debug.LogWarning("Validation: Android ARM64 ist nicht ausgewählt.");
            warnings++;
        }

        if (errors == 0 && warnings == 0)
            Debug.Log("Hafenkurve validation: Keine Projektstruktur-/Android-Konfigurationsfehler gefunden. Unity-Kompilierung und Geräte-Build müssen trotzdem separat geprüft werden.");
        else
            Debug.LogWarning("Hafenkurve validation abgeschlossen: " + errors + " Fehler, " + warnings + " Warnungen.");
    }
}
#endif

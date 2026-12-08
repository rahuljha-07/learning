using System;
using System.IO;
using Statue.WaterSort;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class StatueBuild
{
    private const string ScenePath = "Assets/Scenes/WaterSort.unity";

    [MenuItem("Statue/Initialize starter scene")]
    public static void Initialize()
    {
        if (!File.Exists(ScenePath))
        {
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("WaterSort").AddComponent<WaterSortGame>();
            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new IOException($"Could not save starter scene at {ScenePath}.");
        }

        IncludeStarterScene();
        PlayerSettings.companyName = "Statue Studio (provisional)";
        PlayerSettings.productName = "Reef Sort (working title)";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        AssetDatabase.SaveAssets();
    }

    private static void IncludeStarterScene()
    {
        var scenes = EditorBuildSettings.scenes;
        int index = Array.FindIndex(scenes, scene => scene.path == ScenePath);
        if (index >= 0 && scenes[index].enabled)
            return;

        if (index < 0)
        {
            index = scenes.Length;
            Array.Resize(ref scenes, index + 1);
        }

        scenes[index] = new EditorBuildSettingsScene(ScenePath, true);
        EditorBuildSettings.scenes = scenes;
    }

    public static void Android()
    {
        Initialize();
        Directory.CreateDirectory("Builds");
        EditorUserBuildSettings.buildAppBundle = false;
        Build(BuildTarget.Android, "Builds/Statue-dev.apk");
    }

    public static void IOS()
    {
        Initialize();
        Directory.CreateDirectory("Builds");
        Build(BuildTarget.iOS, "Builds/iOS");
    }

    public static void WindowsSmoke()
    {
        Initialize();
        const string directory = "Builds/WindowsSmoke";
        Directory.CreateDirectory(directory);

        // Keep local test-player saves and preferences separate from Editor play.
        string companyName = PlayerSettings.companyName;
        try
        {
            PlayerSettings.companyName = "Project Statue Local QA";
            Build(BuildTarget.StandaloneWindows64, Path.Combine(directory, "ProjectStatue.exe"), BuildOptions.None);
        }
        finally
        {
            PlayerSettings.companyName = companyName;
            AssetDatabase.SaveAssets();
        }
    }

    private static void Build(BuildTarget target, string path, BuildOptions options = BuildOptions.Development)
    {
        var summary = BuildPipeline.BuildPlayer(new[] { ScenePath }, path, target, options).summary;
        if (summary.result != BuildResult.Succeeded)
            throw new Exception($"Build failed ({summary.result}).");

        Debug.Log($"Built {summary.platform} with {summary.options} at {summary.outputPath} ({summary.totalSize} bytes).");
    }
}

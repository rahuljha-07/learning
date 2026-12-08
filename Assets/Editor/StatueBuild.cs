using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Statue.WaterSort;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class StatueBuild
{
    private const string ScenePath = "Assets/Scenes/WaterSort.unity";
    private const string AndroidQaId = "com.projectstatue.qa.watersort";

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
        BuildAndroid("Builds/Statue-dev.apk", AndroidQaId, "0.1.0", 1, exportProject: false);
    }

    public static void AndroidExport()
    {
        string identifier = BuildArgument("-statueApplicationId");
        string versionName = BuildArgument("-statueVersionName");
        string versionCodeText = BuildArgument("-statueVersionCode");
        if (!Regex.IsMatch(identifier, @"\A[A-Za-z][A-Za-z0-9_]*(\.[A-Za-z][A-Za-z0-9_]*)+\z") ||
            identifier.Equals(AndroidQaId, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Provide the cleared Android application ID, distinct from the QA ID.");
        if (!Regex.IsMatch(versionName, @"\A[A-Za-z0-9][A-Za-z0-9.+-]*\z"))
            throw new ArgumentException("Provide a version name using letters, digits, periods, plus signs or hyphens.");
        if (!int.TryParse(versionCodeText, NumberStyles.None, CultureInfo.InvariantCulture, out int versionCode) ||
            versionCode < 1 || versionCode > 2_100_000_000)
            throw new ArgumentException("Provide an Android version code from 1 through 2100000000.");

        string stamp = DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff", CultureInfo.InvariantCulture);
        string path = Path.Combine("Builds", "AndroidRelease", $"{versionCode}-{stamp}");
        BuildAndroid(path, identifier, versionName, versionCode, exportProject: true);
    }

    private static string BuildArgument(string name)
    {
        string[] args = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(args, name);
        if (index < 0 || index + 1 == args.Length || args[index + 1].StartsWith("-", StringComparison.Ordinal))
            throw new ArgumentException($"Missing build argument {name}.");

        return args[index + 1];
    }

    private static void BuildAndroid(string path, string identifier, string versionName, int versionCode, bool exportProject)
    {
        Initialize();
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        string previousIdentifier = PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android);
        var previousBackend = PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android);
        var previousArchitectures = PlayerSettings.Android.targetArchitectures;
        string previousVersion = PlayerSettings.bundleVersion;
        int previousVersionCode = PlayerSettings.Android.bundleVersionCode;
        bool previousCustomKeystore = PlayerSettings.Android.useCustomKeystore;
        bool previousExport = EditorUserBuildSettings.exportAsGoogleAndroidProject;
        bool previousBundle = EditorUserBuildSettings.buildAppBundle;

        try
        {
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, identifier);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.bundleVersion = versionName;
            PlayerSettings.Android.bundleVersionCode = versionCode;
            PlayerSettings.Android.useCustomKeystore = false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = exportProject;
            EditorUserBuildSettings.buildAppBundle = exportProject;
            Build(BuildTarget.Android, path, exportProject ? BuildOptions.None : BuildOptions.Development);
        }
        finally
        {
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, previousIdentifier);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, previousBackend);
            PlayerSettings.Android.targetArchitectures = previousArchitectures;
            PlayerSettings.bundleVersion = previousVersion;
            PlayerSettings.Android.bundleVersionCode = previousVersionCode;
            PlayerSettings.Android.useCustomKeystore = previousCustomKeystore;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = previousExport;
            EditorUserBuildSettings.buildAppBundle = previousBundle;
            AssetDatabase.SaveAssets();
        }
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
        var fullScreenMode = PlayerSettings.fullScreenMode;
        int width = PlayerSettings.defaultScreenWidth;
        int height = PlayerSettings.defaultScreenHeight;
        try
        {
            PlayerSettings.companyName = "Project Statue Local QA";
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 450;
            PlayerSettings.defaultScreenHeight = 800;
            Build(BuildTarget.StandaloneWindows64, Path.Combine(directory, "ProjectStatue.exe"), BuildOptions.None);
        }
        finally
        {
            PlayerSettings.companyName = companyName;
            PlayerSettings.fullScreenMode = fullScreenMode;
            PlayerSettings.defaultScreenWidth = width;
            PlayerSettings.defaultScreenHeight = height;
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

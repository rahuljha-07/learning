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
#if UNITY_ANDROID
using UnityEditor.Android;
#endif
#if UNITY_IOS
using iOSPlatformIconKind = UnityEditor.iOS.iOSPlatformIconKind;
#endif

public static class StatueBuild
{
    private const string ScenePath = "Assets/Scenes/WaterSort.unity";
    private const string QaIdPrefix = "com.projectstatue.qa.";
    private const string QaId = QaIdPrefix + "watersort";
    private const string BundleCheckId = QaIdPrefix + "bundlecheck";
    private const string QaIconDirectory = "Assets/Editor/QAArt/";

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
            PlayerSettings.companyName = "Statue Studio (provisional)";
            PlayerSettings.productName = "Reef Sort (working title)";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        }

        IncludeStarterScene();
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
        BuildAndroid("Builds/Statue-dev.apk", QaId, "0.1.0", 1, exportProject: false);
    }

    public static void AndroidBundleCheck()
    {
        BuildAndroid(ExportPath("AndroidBundleCheck", "1"), BundleCheckId, "0.1.0", 1, exportProject: true);
    }

    public static void AndroidExport()
    {
        string identifier = BuildArgument("-statueApplicationId");
        string versionName = BuildArgument("-statueVersionName");
        string versionCodeText = BuildArgument("-statueVersionCode");
        RequireReleaseId(identifier, @"\A[A-Za-z][A-Za-z0-9_]*(\.[A-Za-z][A-Za-z0-9_]*)+\z");
        if (!Regex.IsMatch(versionName, @"\A[A-Za-z0-9][A-Za-z0-9.+-]*\z"))
            throw new ArgumentException("Provide a version name using letters, digits, periods, plus signs or hyphens.");
        if (!int.TryParse(versionCodeText, NumberStyles.None, CultureInfo.InvariantCulture, out int versionCode) ||
            versionCode < 1 || versionCode > 2_100_000_000)
            throw new ArgumentException("Provide an Android version code from 1 through 2100000000.");

        string path = ExportPath("AndroidRelease", versionCode.ToString(CultureInfo.InvariantCulture));
        BuildAndroid(path, identifier, versionName, versionCode, exportProject: true);
    }

    private static string ExportPath(string platform, string build)
    {
        string stamp = DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff", CultureInfo.InvariantCulture);
        return Path.Combine("Builds", platform, $"{build}-{stamp}");
    }

    private static void RequireReleaseId(string identifier, string pattern)
    {
        if (!Regex.IsMatch(identifier, pattern) || identifier.StartsWith(QaIdPrefix, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Provide a cleared application identifier outside the reserved local QA namespace.");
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
        string previousProduct = PlayerSettings.productName;
        int previousVersionCode = PlayerSettings.Android.bundleVersionCode;
        bool previousCustomKeystore = PlayerSettings.Android.useCustomKeystore;
        bool previousExport = EditorUserBuildSettings.exportAsGoogleAndroidProject;
        bool previousBundle = EditorUserBuildSettings.buildAppBundle;
        Action restoreIcons = null;
        bool qa = identifier.StartsWith(QaIdPrefix, StringComparison.Ordinal);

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
            if (qa)
                PlayerSettings.productName = "Project Statue";
#if UNITY_ANDROID
            if (qa)
                ApplyAndroidQaIcons(ref restoreIcons);
#endif
            Build(BuildTarget.Android, path, exportProject ? BuildOptions.None : BuildOptions.Development);
            if (exportProject)
                RemoveDebugSigningFromBundleExport(path);
        }
        finally
        {
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, previousIdentifier);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, previousBackend);
            PlayerSettings.Android.targetArchitectures = previousArchitectures;
            PlayerSettings.bundleVersion = previousVersion;
            PlayerSettings.productName = previousProduct;
            PlayerSettings.Android.bundleVersionCode = previousVersionCode;
            PlayerSettings.Android.useCustomKeystore = previousCustomKeystore;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = previousExport;
            EditorUserBuildSettings.buildAppBundle = previousBundle;
            restoreIcons?.Invoke();
            AssetDatabase.SaveAssets();
        }
    }

    private static void RemoveDebugSigningFromBundleExport(string path)
    {
        string launcher = Path.Combine(path, "launcher", "build.gradle");
        string original = File.ReadAllText(launcher);
        string unsigned = Regex.Replace(original,
            @"^[ \t]*signingConfig(?:[ \t]*=[ \t]*|[ \t]+)signingConfigs\.debug[ \t]*(?:\r?\n|$)",
            "", RegexOptions.Multiline);
        if (unsigned != original)
            File.WriteAllText(launcher, unsigned);
    }

#if UNITY_ANDROID
    private static void ApplyAndroidQaIcons(ref Action restore)
    {
        var flat = QaIcon("ReefIcon.png");
        var target = NamedBuildTarget.Android;
        SetBuildIcons(target, AndroidPlatformIconKind.Adaptive, ref restore,
            QaIcon("ReefIconBackground.png"), QaIcon("ReefIconForeground.png"));
        SetBuildIcons(target, AndroidPlatformIconKind.Legacy, ref restore, flat);
        SetBuildIcons(target, AndroidPlatformIconKind.Round, ref restore, flat);
    }
#endif

#if UNITY_IOS
    private static void ApplyIosQaIcons(ref Action restore)
    {
        var artwork = QaIcon("ReefIcon.png");
        var target = NamedBuildTarget.iOS;
        SetBuildIcons(target, iOSPlatformIconKind.Application, ref restore, artwork);
        SetBuildIcons(target, iOSPlatformIconKind.Marketing, ref restore, artwork);
    }
#endif

    private static void SetBuildIcons(NamedBuildTarget target, PlatformIconKind kind,
        ref Action restore, params Texture2D[] layers)
    {
        var previous = PlayerSettings.GetPlatformIcons(target, kind);
        restore += () => PlayerSettings.SetPlatformIcons(target, kind, previous);
        var slots = PlayerSettings.GetPlatformIcons(target, kind);
        foreach (var slot in slots)
            slot.SetTextures(layers);
        PlayerSettings.SetPlatformIcons(target, kind, slots);
    }

    private static Texture2D QaIcon(string filename) =>
        AssetDatabase.LoadAssetAtPath<Texture2D>(QaIconDirectory + filename)
        ?? throw new FileNotFoundException("Missing original QA icon artwork.", filename);

    public static void IOS()
    {
        BuildIos(ExportPath("iOS", "1"), QaId, "0.1.0", "1", BuildOptions.Development);
    }

    public static void IOSProjectCheck()
    {
        BuildIos(ExportPath("iOSProjectCheck", "1"), BundleCheckId, "0.1.0", "1", BuildOptions.None);
    }

    public static void IOSExport()
    {
        string identifier = BuildArgument("-statueApplicationId");
        string versionName = BuildArgument("-statueVersionName");
        string buildNumber = BuildArgument("-statueVersionCode");
        RequireReleaseId(identifier, @"\A[A-Za-z0-9-]+(\.[A-Za-z0-9-]+)+\z");
        if (!Regex.IsMatch(versionName, @"\A[0-9]+(\.[0-9]+){2}\z"))
            throw new ArgumentException("Provide an iOS marketing version with three numeric parts.");
        if (!Regex.IsMatch(buildNumber, @"\A[1-9][0-9]*(\.[0-9]+){0,2}\z"))
            throw new ArgumentException("Provide a positive iOS build number with up to three numeric parts.");

        BuildIos(ExportPath("iOSRelease", buildNumber), identifier, versionName, buildNumber, BuildOptions.None);
    }

    private static void BuildIos(string path, string identifier, string versionName, string buildNumber, BuildOptions options)
    {
        Initialize();
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var target = NamedBuildTarget.iOS;
        string previousIdentifier = PlayerSettings.GetApplicationIdentifier(target);
        string previousVersion = PlayerSettings.bundleVersion;
        string previousBuild = PlayerSettings.iOS.buildNumber;
        bool previousAutomaticSigning = PlayerSettings.iOS.appleEnableAutomaticSigning;
        string previousTeam = PlayerSettings.iOS.appleDeveloperTeamID;
        string previousProfile = PlayerSettings.iOS.iOSManualProvisioningProfileID;
        var previousXcodeConfig = EditorUserBuildSettings.iOSXcodeBuildConfig;
        Action restoreIcons = null;
        try
        {
            PlayerSettings.SetApplicationIdentifier(target, identifier);
            PlayerSettings.bundleVersion = versionName;
            PlayerSettings.iOS.buildNumber = buildNumber;
            PlayerSettings.iOS.appleEnableAutomaticSigning = false;
            PlayerSettings.iOS.appleDeveloperTeamID = "";
            PlayerSettings.iOS.iOSManualProvisioningProfileID = "";
            EditorUserBuildSettings.iOSXcodeBuildConfig = options == BuildOptions.Development
                ? XcodeBuildConfig.Debug : XcodeBuildConfig.Release;
#if UNITY_IOS
            if (identifier.StartsWith(QaIdPrefix, StringComparison.Ordinal))
                ApplyIosQaIcons(ref restoreIcons);
#endif
            Build(BuildTarget.iOS, path, options);
        }
        finally
        {
            PlayerSettings.SetApplicationIdentifier(target, previousIdentifier);
            PlayerSettings.bundleVersion = previousVersion;
            PlayerSettings.iOS.buildNumber = previousBuild;
            PlayerSettings.iOS.appleEnableAutomaticSigning = previousAutomaticSigning;
            PlayerSettings.iOS.appleDeveloperTeamID = previousTeam;
            PlayerSettings.iOS.iOSManualProvisioningProfileID = previousProfile;
            EditorUserBuildSettings.iOSXcodeBuildConfig = previousXcodeConfig;
            restoreIcons?.Invoke();
            AssetDatabase.SaveAssets();
        }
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

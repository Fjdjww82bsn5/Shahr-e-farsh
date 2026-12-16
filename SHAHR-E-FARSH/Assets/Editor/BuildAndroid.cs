#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// One-click Android APK builder for SHAHR-E FARSH.
/// - Menu:  SHAHR-E FARSH -> Build Android APK
/// - CLI:   Unity -batchmode -nographics -projectPath <path>
///          -executeMethod BuildAndroid.BuildAPKFromCLI -logFile build.log
/// Does everything needed: configures player settings, creates URP asset
/// if missing, generates starter scenes if missing, then builds the APK.
/// </summary>
public static class BuildAndroid
{
    const string OutputFolder = "Builds";
    const string ApkFileName = "SHAHR-E-FARSH.apk";

    [MenuItem("SHAHR-E FARSH/Build Android APK")]
    public static void BuildApkFromMenu()
    {
        string result = RunBuild();
        if (!string.IsNullOrEmpty(result))
        {
            EditorUtility.RevealInFinder(Path.GetFullPath(result));
            EditorUtility.DisplayDialog("SHAHR-E FARSH",
                "APK built:\n" + Path.GetFullPath(result), "OK");
        }
        else
        {
            EditorUtility.DisplayDialog("SHAHR-E FARSH",
                "Build failed. Open the Console window for details.", "OK");
        }
    }

    /// <summary>Entry point for Unity command-line batch builds.</summary>
    public static void BuildAPKFromCLI()
    {
        string result = RunBuild();
        EditorApplication.Exit(string.IsNullOrEmpty(result) ? 1 : 0);
    }

    static string RunBuild()
    {
        ConfigurePlayerSettings();
        EnsureRenderPipeline();
        EnsureScenes();

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            Debug.Log("[BuildAndroid] Switching build target to Android ...");
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        }

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();
        if (scenes.Length == 0)
        {
            Debug.LogError("[BuildAndroid] No enabled scenes found. Run 'SHAHR-E FARSH > Generate Starter Scenes' first.");
            return null;
        }

        Directory.CreateDirectory(OutputFolder);
        string outputPath = Path.Combine(OutputFolder, ApkFileName);

        Debug.Log("[BuildAndroid] Building APK with " + scenes.Length + " scenes ...");
        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outputPath,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android
        });

        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log("[BuildAndroid] SUCCESS: " + Path.GetFullPath(outputPath) +
                      " (" + report.summary.totalSize + " bytes)");
            return outputPath;
        }

        Debug.LogError("[BuildAndroid] FAILED: " + report.summary.result +
                       " | errors: " + report.summary.totalErrors);
        return null;
    }

    static void ConfigurePlayerSettings()
    {
        PlayerSettings.companyName = "ShahrEFarsh";
        PlayerSettings.productName = "SHAHR-E FARSH";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.shahrefarsh.game");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

        // Scripts use BOTH the new Input System and legacy Input (flashlight F key).
        // "Both" avoids runtime exceptions on either path.
        PlayerSettings.activeInputHandler = PlayerSettings.ActiveInputHandler.Both;

        // IL2CPP + ARMv7 + ARM64: installs on both 32-bit and 64-bit phones.
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;

        EditorUserBuildSettings.buildAppBundle = false; // APK output, not .aab
        Debug.Log("[BuildAndroid] Player settings configured (landscape, IL2CPP, ARMv7+ARM64, APK).");
    }

    static void EnsureRenderPipeline()
    {
        if (GraphicsSettings.currentRenderPipeline != null) return;
        try
        {
            Directory.CreateDirectory("Assets/Settings");
            var rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
            var urp = UniversalRenderPipelineAsset.Create(rendererData);
            urp.name = "URP_Low";
            AssetDatabase.CreateAsset(rendererData, "Assets/Settings/URP_Renderer.asset");
            AssetDatabase.CreateAsset(urp, "Assets/Settings/URP_Low.asset");
            GraphicsSettings.defaultRenderPipeline = urp;
            AssetDatabase.SaveAssets();
            Debug.Log("[BuildAndroid] URP asset created and assigned (project had URP package but no pipeline asset).");
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("[BuildAndroid] URP setup skipped: " + e.Message);
        }
    }

    static void EnsureScenes()
    {
        RestoreTextures.Ensure(); // generate carpet textures (GitHub repo has no binary pngs)
        if (File.Exists("Assets/Scenes/MainMenu.unity")) return;
        Debug.Log("[BuildAndroid] No scenes found - running ProjectBootstrap.Generate() ...");
        ProjectBootstrap.Generate();
        AssetDatabase.Refresh();
        if (EditorBuildSettings.scenes.Length == 0)
        {
            string[] found = Directory.GetFiles("Assets/Scenes", "*.unity");
            EditorBuildSettings.scenes = found
                .Select(p => new EditorBuildSettingsScene(p.Replace("\\", "/"), true))
                .ToArray();
        }
    }
}
#endif

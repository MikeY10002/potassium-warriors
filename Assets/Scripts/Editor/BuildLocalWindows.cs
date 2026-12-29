using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildLocalWindows
{
    [MenuItem("Build/Local Windows (Mono)")]
    public static void Build()
    {
        var args = System.Environment.GetCommandLineArgs();
        bool forceRebuildMall = System.Array.IndexOf(args, "-rebuildMall") >= 0;
        EvadeClassicMallSceneBuilder.EnsureSceneBuiltAndRegistered(forceRebuildMall);
        EvadeMallSceneBuilder.EnsureSceneBuiltAndRegistered(forceRebuildMall);

        bool release = System.Array.IndexOf(args, "-releaseBuild") >= 0;
        string folder = release ? "Builds/Windows-Release" :
            System.Array.IndexOf(args, "-modesBuild") >= 0 ? "Builds/Windows-Modes" :
            System.Array.IndexOf(args, "-pickupBuild") >= 0 ? "Builds/Windows-PickupFix" :
            System.Array.IndexOf(args, "-povBuild") >= 0 ? "Builds/Windows-POV" : "Builds/Windows";
        const BuildTargetGroup group = BuildTargetGroup.Standalone;
        var original = PlayerSettings.GetScriptingBackend(group);
        var originalVersion = PlayerSettings.bundleVersion;
        Directory.CreateDirectory(folder);
        try
        {
            PlayerSettings.SetScriptingBackend(group, ScriptingImplementation.Mono2x);
            if (release) PlayerSettings.bundleVersion = "2.2";
            var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                target = BuildTarget.StandaloneWindows64,
                locationPathName = folder + "/BananaShooter2.exe",
                options = release ? BuildOptions.None : BuildOptions.Development
            });
            if (result.summary.result != BuildResult.Succeeded)
                throw new UnityEditor.Build.BuildFailedException("Windows build failed: " + result.summary.result);
            File.Copy("steam_appid.txt", folder + "/steam_appid.txt", true);
            Debug.Log("Local Windows build ready in " + folder);
        }
        finally
        {
            if (release) PlayerSettings.bundleVersion = originalVersion;
            PlayerSettings.SetScriptingBackend(group, original);
        }
    }
}

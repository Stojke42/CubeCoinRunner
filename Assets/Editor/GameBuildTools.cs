using System.IO;
using UnityEditor;
using UnityEngine;

public static class GameBuildTools
{
    private const string ScenePath = "Assets/Scenes/Main.unity";
    private const string BuildRoot = "Builds";

    [MenuItem("Tools/Cube Coin Runner/Build Mac")]
    public static void BuildMac()
    {
        EnsureSceneExists();
        string outputPath = Path.Combine(BuildRoot, "Mac", "CubeCoinRunner.app");
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        BuildPipeline.BuildPlayer(new[] { ScenePath }, outputPath, BuildTarget.StandaloneOSX, BuildOptions.None);
    }

    [MenuItem("Tools/Cube Coin Runner/Build WebGL")]
    public static void BuildWebGL()
    {
        EnsureSceneExists();
        string outputPath = Path.Combine(BuildRoot, "WebGL");
        Directory.CreateDirectory(outputPath);

        BuildPipeline.BuildPlayer(new[] { ScenePath }, outputPath, BuildTarget.WebGL, BuildOptions.None);
    }

    [MenuItem("Tools/Cube Coin Runner/Build Windows")]
    public static void BuildWindows()
    {
        EnsureSceneExists();
        string outputPath = Path.Combine(BuildRoot, "Windows", "CubeCoinRunner.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        BuildPipeline.BuildPlayer(new[] { ScenePath }, outputPath, BuildTarget.StandaloneWindows64, BuildOptions.None);
    }

    public static void BuildMacBatch()
    {
        BuildMac();
    }

    public static void BuildWebGLBatch()
    {
        BuildWebGL();
    }

    public static void BuildWindowsBatch()
    {
        BuildWindows();
    }

    private static void EnsureSceneExists()
    {
        if (!File.Exists(ScenePath))
        {
            CubeCoinRunnerSceneBuilder.BuildDemoScene();
        }
    }
}

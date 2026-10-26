using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LanTestBuild
{
    private const string ScenePath = "Assets/LanTest/LanTest.unity";
    private const string BuildDir = @"E:\Battle Aces (Beta)\unity\LanTestBuild";
    private const string BuildExe = @"E:\Battle Aces (Beta)\unity\LanTestBuild\BattleAcesLanTest.exe";
    private const string BuildLog = @"E:\BattleAces_lantest_build.txt";

    public static void Build()
    {
        File.WriteAllText(BuildLog, "LanTestBuild start " + DateTime.Now.ToString("O") + Environment.NewLine);
        try
        {
            CreateScene();
            Directory.CreateDirectory(BuildDir);
            PlayerSettings.companyName = "BattleAcesEmu";
            PlayerSettings.productName = "Battle Aces LAN Test";
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.Mono2x);
            PlayerSettings.SetApiCompatibilityLevel(BuildTargetGroup.Standalone, ApiCompatibilityLevel.NET_Standard_2_0);
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 900;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.runInBackground = true;
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = BuildExe,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            string summary = report.summary.result + " errors=" + report.summary.totalErrors +
                " size=" + report.summary.totalSize + " time=" + report.summary.totalTime;
            Append("build result " + summary);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new Exception("Build did not succeed: " + summary);
            }
            Append("BUILD OK " + BuildExe);
        }
        catch (Exception ex)
        {
            Append("BUILD FAILED " + ex);
            throw;
        }
    }

    public static void CreateScene()
    {
        Directory.CreateDirectory(Path.Combine(Application.dataPath, "LanTest"));
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var cameraGo = new GameObject("LAN Test Camera");
        Camera camera = cameraGo.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.025f, 0.06f, 0.11f, 1f);
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        cameraGo.transform.position = new Vector3(0f, 0f, -10f);
        cameraGo.tag = "MainCamera";
        cameraGo.AddComponent<AudioListener>();

        var clientGo = new GameObject("LanTestClient");
        LanTestClient client = clientGo.AddComponent<LanTestClient>();
        client.showPanel = true;
        client.drawBackground = true;
        client.autoConnect = false;
        client.autoSequence = false;
        client.logPath = @"E:\BattleAces_lan_client.log";

        EditorSceneManager.SaveScene(scene, ScenePath);
        Append("scene created " + ScenePath);
    }

    private static void Append(string text)
    {
        File.AppendAllText(BuildLog, DateTime.Now.ToString("HH:mm:ss") + " " + text + Environment.NewLine);
        Debug.Log("[LanTestBuild] " + text);
    }
}

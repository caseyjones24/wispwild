using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

// Called from tools/build.ps1: Unity.exe -batchmode -executeMethod Build.Xbox (or Build.Windows)
public static class Build
{
    const string Scene = "Assets/Main.unity";

    static void Prepare()
    {
        PlayerSettings.companyName = "Wispwild"; PlayerSettings.productName = "Wispwild"; PlayerSettings.bundleVersion = "0.1.0";
        PlayerSettings.colorSpace = ColorSpace.Linear; PlayerSettings.runInBackground = true;
        PlayerSettings.SplashScreen.showUnityLogo = false;
        if (!File.Exists(Scene)) { var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); EditorSceneManager.SaveScene(s, Scene); }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Scene, true) };
        AssetDatabase.SaveAssets();
    }

    public static void Xbox()
    {
        Prepare();
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.WindowsStoreApps, ScriptingImplementation.IL2CPP);
        PlayerSettings.WSA.packageName = "Wispwild.Unity"; PlayerSettings.WSA.applicationDescription = "A world finding its light";
        PlayerSettings.WSA.SetCapability(PlayerSettings.WSACapability.InternetClient, true);
        PlayerSettings.WSA.SetTargetDeviceFamily(PlayerSettings.WSATargetFamily.Xbox, true); PlayerSettings.WSA.SetTargetDeviceFamily(PlayerSettings.WSATargetFamily.Desktop, true);
        EditorUserBuildSettings.wsaUWPBuildType = WSAUWPBuildType.D3D; EditorUserBuildSettings.wsaArchitecture = "x64";
        Make(BuildTarget.WSAPlayer, BuildTargetGroup.WSA, "Build/Xbox");
    }

    public static void Windows()
    {
        Prepare();
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        Make(BuildTarget.StandaloneWindows64, BuildTargetGroup.Standalone, "Build/Windows/Wispwild.exe");
    }

    static void Make(BuildTarget t, BuildTargetGroup g, string path)
    {
        var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Scene }, target = t, targetGroup = g, locationPathName = path });
        Debug.Log("RESULT " + r.summary.result + " errors " + r.summary.totalErrors + " seconds " + (int)r.summary.totalTime.TotalSeconds);
        EditorApplication.Exit(r.summary.result == BuildResult.Succeeded ? 0 : 1);
    }
}

using System;
using System.IO;
using System.Text.RegularExpressions;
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
        PlayerSettings.colorSpace = ColorSpace.Linear; PlayerSettings.runInBackground = true; PlayerSettings.enableFrameTimingStats = true; // for Report.cs
        PlayerSettings.SplashScreen.showUnityLogo = false; PlayerSettings.SplashScreen.show = false; PlayerSettings.SplashScreen.backgroundColor = new Color32(11, 15, 26, 255);
        if (!File.Exists(Scene)) { var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); EditorSceneManager.SaveScene(s, Scene); }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Scene, true) };
        // controllers and keyboard through the Input System package
        var ps = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]); var h = ps.FindProperty("activeInputHandler"); if (h != null && h.intValue != 1) { h.intValue = 1; ps.ApplyModifiedPropertiesWithoutUndo(); }
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed; PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720; PlayerSettings.resizableWindow = true;
        AssetDatabase.SaveAssets();
    }

    public static void Xbox()
    {
        Prepare();
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.WindowsStoreApps, ScriptingImplementation.IL2CPP);
        // Leave out engine code the game never calls and share the rest: with everything in it, compiling takes over 15 minutes on the owner's PC.
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WindowsStoreApps, ManagedStrippingLevel.Medium);
        PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.WindowsStoreApps, Il2CppCodeGeneration.OptimizeSize);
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
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Standalone, ManagedStrippingLevel.Medium); // the same as on the Xbox, so that the self-test would miss what the Xbox would miss
        Make(BuildTarget.StandaloneWindows64, BuildTargetGroup.Standalone, "Build/Windows/Wispwild.exe");
    }

    // Unity leaves a manifest that is already there alone, so what must change with every build is written here: a higher version (or the
    // Xbox will not take it as an update) and a name of its own beside the browser version's app.
    static void Manifest(string path)
    {
        var f = path + "/Wispwild/Package.appxmanifest"; var x = File.ReadAllText(f); var now = DateTime.UtcNow; string v = "1." + (int)(now - new DateTime(2026, 1, 1)).TotalDays + "." + (now.Hour * 60 + now.Minute) + ".0";
        x = Regex.Replace(x, "(<Identity\\b[^>]*?\\bVersion=\")[^\"]*", "${1}" + v); x = Regex.Replace(x, "(<DisplayName>)[^<]*", "${1}Wispwild (Unity)"); x = Regex.Replace(x, "(<uap:VisualElements\\b[^>]*?\\bDisplayName=\")[^\"]*", "${1}Wispwild (Unity)");
        x = Regex.Replace(x, "(<uap:SplashScreen\\b[^>]*?\\bBackgroundColor=\")[^\"]*", "${1}#0b0f1a"); x = Regex.Replace(x, "(<uap:VisualElements\\b[^>]*?\\bBackgroundColor=\")[^\"]*", "${1}#0b0f1a");
        File.WriteAllText(f, x); Debug.Log("MANIFEST version " + v);
    }

    // The game's own start-up picture and home screen tiles in place of Unity's stock ones (same names, same sizes).
    static void Tiles(string path)
    {
        var from = Application.dataPath + "/../tiles"; if (!Directory.Exists(from)) { Debug.LogWarning("TILES not found, the stock ones stay"); return; }
        int n = 0; foreach (var f in Directory.GetFiles(from, "*.png")) { var to = path + "/Wispwild/Assets/" + Path.GetFileName(f); if (File.Exists(to)) { File.Copy(f, to, true); n++; } else Debug.LogWarning("TILES no place for " + Path.GetFileName(f)); }
        Debug.Log("TILES " + n + " in place");
    }

    // On the Xbox a game that asks for this gets 5 GB of memory and the whole graphics chip, not the small share of an app.
    static void AskForAll(string path)
    {
        var f = path + "/Wispwild/Package.appxmanifest"; var x = File.ReadAllText(f); if (x.Contains("expandedResources")) return;
        const string ns = "http://schemas.microsoft.com/appx/manifest/foundation/windows10/restrictedcapabilities"; if (!x.Contains("xmlns:rescap=")) { int i = x.IndexOf("<Package ") + 9; x = x.Insert(i, "xmlns:rescap=\"" + ns + "\" "); }
        const string cap = "<rescap:Capability Name=\"expandedResources\" />"; int c = x.IndexOf("<Capabilities>"); x = c >= 0 ? x.Insert(c + 14, "\n    " + cap) : x.Replace("</Package>", "  <Capabilities>\n    " + cap + "\n  </Capabilities>\n</Package>"); File.WriteAllText(f, x); Debug.Log("MANIFEST asks for expandedResources");
    }

    static void Make(BuildTarget t, BuildTargetGroup g, string path)
    {
        var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Scene }, target = t, targetGroup = g, locationPathName = path });
        if (t == BuildTarget.WSAPlayer && r.summary.result == BuildResult.Succeeded) { Manifest(path); AskForAll(path); Tiles(path); }
        Debug.Log("RESULT " + r.summary.result + " errors " + r.summary.totalErrors + " seconds " + (int)r.summary.totalTime.TotalSeconds);
        EditorApplication.Exit(r.summary.result == BuildResult.Succeeded ? 0 : 1);
    }
}

// How the game runs on the machine it is on, kept in report.txt beside the save. On the Xbox: Device Portal, File explorer, this app, LocalState.
// Hold LB + RB + View for a second to read the last line on the television.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Wisp {
  public class Report : MonoBehaviour {
    const float Every = 10; const int Keep = 90; static readonly List<string> lines = new List<string>(), faults = new List<string>(); static string head, last = "measuring"; static bool heard;
    float t, worst, cpu, gpu, held; int n, late, timed; readonly FrameTiming[] ft = new FrameTiming[1];

    void Awake() { if (heard) return; heard = true; head = "Wispwild " + Application.version + " | " + SystemInfo.graphicsDeviceName + " | " + SystemInfo.graphicsDeviceVersion + " | shader level " + SystemInfo.graphicsShaderLevel + " | " + SystemInfo.processorType + " x" + SystemInfo.processorCount + " | memory " + SystemInfo.systemMemorySize + " MB, graphics " + SystemInfo.graphicsMemorySize + " MB, for us " + Limit + " MB | screen " + Screen.width + " x " + Screen.height + " | " + SystemInfo.deviceModel + " | ready after " + Time.realtimeSinceStartup.ToString("0.0") + " s";
      Application.logMessageReceived += (m, st, k) => { if (k == LogType.Log || k == LogType.Warning || faults.Count >= 12) return; faults.Add(k + ": " + m + "\n" + st); Write(); }; Write(); }

    void Update() { float d = Time.unscaledDeltaTime; t += d; n++; if (n > 5) worst = Mathf.Max(worst, d); if (d > 0.05f) late++; FrameTimingManager.CaptureFrameTimings(); if (FrameTimingManager.GetLatestTimings(1, ft) > 0) { cpu += (float)ft[0].cpuFrameTime; gpu += (float)ft[0].gpuFrameTime; timed++; }
      if (t >= Every) { int k = Mathf.Max(1, timed); last = (n / t).ToString("0.0") + " frames a second | worst " + (worst * 1000).ToString("0") + " ms | late " + late + " | processor " + (cpu / k).ToString("0.0") + " ms | graphics " + (gpu / k).ToString("0.0") + " ms | " + Extra; var p = Spot; lines.Add(DateTime.Now.ToString("HH:mm:ss") + " " + Mode + " " + last + " | at " + p.x.ToString("0") + ", " + p.z.ToString("0") + " | " + (Gamepad.current != null ? Gamepad.current.displayName : "no controller")); if (lines.Count > Keep) lines.RemoveAt(0); t = worst = cpu = gpu = 0; n = late = timed = 0; Write(); }
      var g = Gamepad.current; bool all = g != null && g.leftShoulder.isPressed && g.rightShoulder.isPressed && g.selectButton.isPressed; float was = held; held = all ? held + d : 0; if (was < 1 && held >= 1) Tell(last); }

#if WISP_GAME
    static string Extra => Application.version + " | " + Pace.Said + " | " + Picture.Lines + " lines | game " + Show.GameMs.ToString("0.0") + " ms, scene " + Show.StageMs.ToString("0.0") + " ms, things " + Stage.Things + ", moved " + Stage.Moved + " | memory " + (GC.GetTotalMemory(false) >> 20) + " MB, clean-ups " + GC.CollectionCount(0); static string Loading => Show.Loading; static Vector3 Spot => Show.Spot; static string Mode => Show.Mode; static void Tell(string s) => Show.Note(s);
#else
    static string Extra => Render.Lines + " lines" + (Render.Thirty ? " | steady 30" : ""); static string Loading => ""; static Vector3 Spot => G.pl != null ? G.pl.pos : Vector3.zero; static string Mode => Game.mode.ToString(); static void Tell(string s) => Ui.Hint(s, 12);
#endif
    // How much memory this app may use, in MB. On an Xbox it is 1024 when the app is not set to be a game in Dev Home, and about 5120 when it is.
    public static long Limit { get {
#if ENABLE_WINMD_SUPPORT
      try { return (long)(Windows.System.MemoryManager.AppMemoryUsageLimit >> 20); } catch (Exception) { }
#endif
      return SystemInfo.systemMemorySize; } }
    static void Write() { try { File.WriteAllText(Path.Combine(Application.persistentDataPath, "report.txt"), head + "\n" + Loading + "\n" + string.Join("\n", lines) + (faults.Count > 0 ? "\n--- faults\n" + string.Join("\n", faults) : "\nno faults") + "\n"); } catch (Exception) { } }
  }
}

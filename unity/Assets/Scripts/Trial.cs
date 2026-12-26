// The full game plays by itself, for checking a build: Wispwild.exe -tour C:\folder [-steps C:\steps.json]. Pictures, times and PASS or FAIL lines go to the folder (tour.txt).
// The steps are a list; each is one of
//   { "search": "fresh=1&autostart=1&cp=main" }   the page is loaded afresh with these settings (the first step should be this)
//   { "tp": [x, y, z], "yaw": 0, "pitch": 0.3 }    he stands there, on the ground if y is null, seen from that side
//   { "at": ["main", 0, 47] }   the same with a place on an island: its name and how far from its middle
//   { "press": [0], "axes": [0, -1, 0, 0], "for": 1 }   buttons and sticks of a controller, numbered as in a browser, for so many seconds
//   { "wait": 2 }  { "shot": "name" }  { "times": "where" }  { "read": "player.pos" }  { "set": "peace", "to": true }  { "call": "player.teleport", "with": [...] }
//   { "check": "he moved", "path": "player.pos.x", "over": 3 }   also "under", "is", and "from": true to measure from where the last "mark" stood
#if WISP_GAME
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Wisp.Js;

namespace Wisp {
  public class Trial : MonoBehaviour {
    static string dir, plan; static bool asked; public static bool On { get { Ask(); return dir != null; } }
    static void Ask() { if (asked) return; asked = true; string[] a = null; try { a = Environment.GetCommandLineArgs(); } catch (Exception) { } if (a == null) return; for (int i = 0; i + 1 < a.Length; i++) { if (a[i] == "-tour") dir = a[i + 1]; if (a[i] == "-steps") plan = a[i + 1]; } }
    string Out => Path.Combine(dir, "tour.txt"); void Log(string s) => File.AppendAllText(Out, s + "\n"); int shots, fails; readonly Dictionary<string, double> marks = new Dictionary<string, double>(); static readonly double[] axes = new double[4]; static readonly HashSet<int> held = new HashSet<int>();
    static string Kept => $"memory {GC.GetTotalMemory(false) >> 20} MB, clean-ups {GC.CollectionCount(0)}"; float t0, worst; int n0; double game0, stage0;

    void Awake() { Directory.CreateDirectory(dir); File.WriteAllText(Out, SystemInfo.graphicsDeviceName + " " + SystemInfo.graphicsDeviceVersion + "\n"); Show.Hands = () => { Controls.Play(axes, held); return true; }; AudioListener.volume = 0.5f; Speaker.EvenAway = true; Show.After += Count; StartCoroutine(Run()); }
    void Count() { game0 += Show.GameMs; stage0 += Show.StageMs; n0++; } void Update() { worst = Mathf.Max(worst, Time.unscaledDeltaTime); }
    void Times(string where) { float d = Time.realtimeSinceStartup - t0; int k = Mathf.Max(1, n0); Log($"ms {where} {d * 1000 / k:0.0} a picture | worst {worst * 1000:0} | game {game0 / k:0.0} | scene {stage0 / k:0.0} | things {Stage.Things} | {Picture.Lines} lines | memory {GC.GetTotalMemory(false) >> 20} MB"); Zero(); } void Zero() { t0 = Time.realtimeSinceStartup; worst = 0; n0 = 0; game0 = stage0 = 0; }
    static Val Look(string path) { Val v = Page.It.Get(N.__G); foreach (var k in path.Split('.')) { if (k == "window") { v = Page.It; continue; } v = J.GetK(v, k); if (v.o == null) break; } return v; }
    static float Num(Obj s, string k, float none) { var v = J.GetK(s, k); return v.IsNum ? (float)v.n : none; } static string Str(Obj s, string k) { var v = J.GetK(s, k); return v.o as string; }

    static Arr Steps() => (Arr)Lib.JSON_parse(plan != null ? File.ReadAllText(plan) : Resources.Load<TextAsset>("tour").text).o;
    // The settings of the first step: the game starts with them at once, or it would be started twice and the first time measured would be that of two.
    public static string First { get { try { return Str((Obj)Steps().a[0].o, "search") is string q ? "?" + q : ""; } catch (Exception) { return ""; } } }
    IEnumerator Run() {
      Arr steps; try { steps = Steps(); } catch (Exception e) { Log("FAIL the steps cannot be read: " + e.Message); Application.Quit(1); yield break; }
      for (int i = 0; i < steps.n; i++) { var s = (Obj)steps.a[i].o; string say = null;
        if (Str(s, "search") is string q) { float a = Time.realtimeSinceStartup; bool first = i == 0 && Show.Search == "?" + q; if (first) a = 0; else Show.Again("?" + q); yield return null; while (!Show.Playing || !Show.Idle) { if (Time.realtimeSinceStartup - a > 240) { Log("FAIL never became ready: " + Show.LastFault); Application.Quit(1); yield break; } yield return null; } Log($"ready after {Time.realtimeSinceStartup - a:0.0} s with {q} | {Kept}\n     {Show.Loading}"); Zero(); continue; }
        while (!Show.Idle) yield return null;
        try { say = Do(s); } catch (Exception e) { say = "FAIL step " + i + ": " + e.Message; } if (say != null) { if (say.StartsWith("FAIL")) fails++; Log(say); }
        if (J.GetK(s, "at").o != null) { float a = Time.realtimeSinceStartup; n0 = 0; while (n0 < 4 || !Show.Idle) { if (Time.realtimeSinceStartup - a > 120) { Log("FAIL step " + i + " never came to rest"); fails++; break; } yield return null; } Log($"there after {Time.realtimeSinceStartup - a:0.0} s | {Kept}"); Zero(); } // building a world is not counted as playing in it
        if (J.GetK(s, "axes").o is Arr ax || J.GetK(s, "press").o is Arr) { var b = J.GetK(s, "press").o as Arr; var x = J.GetK(s, "axes").o as Arr; for (int k = 0; k < 4; k++) axes[k] = x != null && k < x.n ? x.a[k].n : 0; held.Clear(); if (b != null) for (int k = 0; k < b.n; k++) held.Add((int)b.a[k].n); yield return new WaitForSecondsRealtime(Num(s, "for", 0.12f)); Array.Clear(axes, 0, 4); held.Clear(); yield return new WaitForSecondsRealtime(0.12f); }
        if (J.GetK(s, "wait").IsNum) yield return new WaitForSecondsRealtime(Num(s, "wait", 0));
        if (Str(s, "shot") is string name) { yield return new WaitForEndOfFrame(); ScreenCapture.CaptureScreenshot(Path.Combine(dir, (shots++).ToString("00") + "-" + name + ".png")); yield return null; yield return null; } }
      Log(Show.Faults == 0 ? "PASS no faults" : "FAIL " + Show.Faults + " faults, the last: " + Show.LastFault); Log("done, " + (fails + (Show.Faults > 0 ? 1 : 0)) + " failed"); yield return new WaitForSecondsRealtime(0.5f); Application.Quit(fails); }

    string Do(Obj s) {
      if (J.GetK(s, "tp").o is Arr p) { double x = p.a[0].n, z = p.a[2].n; double y = p.a[1].IsNum ? p.a[1].n : J.N(J.C(Look("groundAt"), x, z)); ((Obj)Look("player").o).Do(N.teleport, 1, new Three.Vector3(x, y + 0.1, z), default, default, default, null); }
      if (J.GetK(s, "at").o is Arr isle) { J.SetK(Look("state"), "checkpoint", isle.a[0]); ((Obj)Look("player").o).Do(N.teleport, 2, J.C(Look("P"), isle.a[0], isle.a[1], isle.a[2]), Math.PI, default, default, null); }
      if (J.GetK(s, "yaw").IsNum) J.SetK(Look("window.__cam"), "yaw", J.GetK(s, "yaw")); if (J.GetK(s, "pitch").IsNum) J.SetK(Look("window.__cam"), "pitch", J.GetK(s, "pitch"));
      if (Str(s, "set") is string w) { int d = w.LastIndexOf('.'); J.SetK(d < 0 ? Page.It.Get(N.__G) : Look(w.Substring(0, d)), w.Substring(d + 1), J.GetK(s, "to")); }
      if (Str(s, "call") is string c) { int d = c.LastIndexOf('.'); var on = (Obj)(d < 0 ? Page.It.Get(N.__G) : Look(c.Substring(0, d))).o; var a = J.GetK(s, "with").o as Arr; var all = new Val[a?.n ?? 0]; for (int i = 0; i < all.Length; i++) all[i] = a.a[i]; on.Do(Names.Id(c.Substring(d + 1)), all.Length, all.Length > 0 ? all[0] : default, all.Length > 1 ? all[1] : default, all.Length > 2 ? all[2] : default, all.Length > 3 ? all[3] : default, all.Length > 4 ? all : null); }
      if (Str(s, "kept") is string h) { GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); int All<T>() where T : UnityEngine.Object => Resources.FindObjectsOfTypeAll<T>().Length; Log($"kept {h}: the game {GC.GetTotalMemory(true) >> 20} MB, Unity {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() >> 20} MB, the graphics card's {Texture.currentTextureMemory >> 20} MB of pictures | {Stage.Made} things, {All<Mesh>()} shapes, {All<Material>()} surfaces, {All<Texture>()} pictures | sound {(Js.AudioContext.Now == null ? "none" : "on")}"); }
      if (Str(s, "times") is string t) Times(t); if (Str(s, "mark") is string m) marks[m] = J.N(Look(m)); if (Str(s, "read") is string r) return r + " = " + J.S(Lib.JSON_stringify(Look(r)));
      if (Str(s, "check") is string what) { string path = Str(s, "path"); var v = Look(path); double n = v.IsNum ? v.n : J.T(v) ? 1 : 0; if (J.T(J.GetK(s, "from")) && marks.TryGetValue(path, out var was)) n = Math.Abs(n - was); bool ok = true; var o = J.GetK(s, "over"); if (o.IsNum) ok &= n > o.n; var u = J.GetK(s, "under"); if (u.IsNum) ok &= n < u.n; var e = J.GetK(s, "is"); if (e.o != null) ok &= e.IsNum ? n == e.n : J.S(e) == J.S(v); if (o.o == null && u.o == null && e.o == null) ok = J.T(v); return (ok ? "PASS " : "FAIL ") + what + (ok ? "" : " (" + path + " is " + (v.o is Obj ? "there" : J.S(v)) + ")"); }
      return null; }
  }
}
#endif

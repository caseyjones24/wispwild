// Runs the translated game inside Unity. The game has a thread of its own and takes turns with Unity: it never runs while its things are being read here,
// so nothing needs locks, and while it builds a world (seconds of work in one go) the loading screen goes on being drawn.
// One turn: the controller in, the game moves on by the time that passed and asks for a picture, then its scene, its page and its sounds are taken over.
#if WISP_GAME
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using Wisp.Js;

namespace Wisp {
  public sealed class Show : MonoBehaviour {
    public static string Search = ""; public static float Step; public static Func<bool> Hands; // for tests: settings as in the browser's address, a fixed length for every turn, and someone else at the controller
    public static int Turns, Faults; public static double GameMs, StageMs; public static bool Playing; public static string LastFault = ""; public static Action After;
    static readonly SemaphoreSlim go = new SemaphoreSlim(0), done = new SemaphoreSlim(0); static Thread thread; static volatile bool again, ending; static double ms; static string files, saves; static bool waiting, dirty;
    static Three.Object3D scene; static Arr shown; static Three.Camera camera; static bool rich, contact; static readonly System.Diagnostics.Stopwatch watch = new System.Diagnostics.Stopwatch(); static readonly List<object> gone = new List<object>(), gone2 = new List<object>();

    // Where the time of a start goes, in seconds since the app was opened; the game's own list of steps goes on from there.
    static float opened; static readonly System.Diagnostics.Stopwatch since = new System.Diagnostics.Stopwatch(); static readonly List<string> marks = new List<string>(); static void Mark(string s) { lock (marks) if (marks.Count < 12) marks.Add(s + " " + (opened + since.Elapsed.TotalSeconds).ToString("0.0")); }
    public static void Go() { opened = Time.realtimeSinceStartup; since.Restart(); Mark("Unity ready"); Application.runInBackground = true; QualitySettings.vSyncCount = 1; Application.targetFrameRate = 60; var o = new GameObject("Wispwild"); DontDestroyOnLoad(o); if (Trial.On) Search = Trial.First; Picture.Start(); Mark("shaders"); o.AddComponent<Speaker>(); Mark("sound"); o.AddComponent<Show>(); o.AddComponent<Report>(); o.AddComponent<Pace>(); if (Trial.On) o.AddComponent<Trial>(); }

    void Awake() {
      files = Application.streamingAssetsPath + "/"; saves = Path.Combine(Application.persistentDataPath, Trial.On ? "test-saves.json" : "saves.json"); Load();
      Lib.ReadFile = Three.ReadFile = p => File.ReadAllBytes(files + p.TrimStart('.', '/')); J.Say = s => Debug.Log("game: " + s); Lib.Breathe = Breath; Lib.Broke = Fault; Lib.Live = Lately; Page.Reload = () => again = true; Lib.Saves.Changed = () => dirty = true; Lib.Search = Search; Lib.Version = Application.version; if (Lib.GroundMark == "") { var gr = Resources.Load<TextAsset>("ground"); if (gr != null) Lib.Grounds = gr.bytes; } Ctx2D.FontFile = n => File.ReadAllBytes(files + "fonts/" + n + ".ttf");
      Three.OnRender = (s, c) => { scene = s; shown = s.children; camera = c; asked = true; }; Three.Disposed = x => { lock (gone) gone.Add(x); };
      thread = new Thread(Run, 32 << 20) { IsBackground = true, Name = "game" }; thread.Start(); go.Release(); waiting = true; }
    static bool asked;
    public static bool Idle => !waiting; // the game's thread stands still: anyone on Unity's thread may look at the game now
    public static void Again(string search) { Lib.Search = search; Playing = false; again = true; }
    static Val G => Page.It.Get(N.__G); public static Vector3 Spot { get { if (!Idle || !Playing || !(J.GetK(J.GetK(G, "player"), "pos").o is Three.Vector3 p)) return Vector3.zero; return new Vector3((float)p.x, (float)p.y, (float)p.z); } }
    public static string Mode => !Playing ? "loading" : Idle ? J.S(J.GetK(G, "level")) + " " + J.S(J.GetK(G, "mode")) : "?"; public static void Note(string s) { if (Idle && Playing && J.GetK(G, "ui").o is Obj ui) ui.Do(N.hint, 2, s, 12, default, default, null); }
    void LateUpdate() => Picture.Hold();
    void OnDestroy() { ending = true; go.Release(); }

    // ---------- the game's thread ----------
    // Every start has a thread of its own: what a finished one still had in hand would keep the whole last game in memory.
    static void Run() { go.Wait(); Once(); }
    static void Once() { if (ending) return; try { again = false; Mark("game begins"); All.Init(); while (!again) { Rest(); if (ending) return; watch.Restart(); try { Lib.Pass(ms, true); } catch (Exception e) when (!(e is ThreadAbortException)) { Fault(e); } GameMs = watch.Elapsed.TotalMilliseconds; Turns++; } } catch (Exception e) { Fault(e); if (ending) return; for (;;) { Rest(); if (ending) return; if (again) break; } } Clear(); thread = new Thread(Once, 32 << 20) { IsBackground = true, Name = "game" }; thread.Start(); }
    // The game's turn is over (or it stops for a breath while it builds): Unity may look at everything until it says go again.
    static void Rest() { done.Release(); go.Wait(); turn.Restart(); breath.Restart(); if (ending) throw new OperationCanceledException(); }
    // While it builds it stops for a breath far more often than anyone can see: ten times a second is enough, each costs up to a sixtieth.
    static readonly System.Diagnostics.Stopwatch turn = System.Diagnostics.Stopwatch.StartNew(), breath = System.Diagnostics.Stopwatch.StartNew();
    static bool breathed; static void Breath() { if (!breathed) { breathed = true; Mark("code ready"); } if (breath.ElapsedMilliseconds >= 100) Rest(); }
    static double Lately() { double t = turn.Elapsed.TotalMilliseconds; if (t < 30) return 0; turn.Restart(); return t; }
    public static void Fault(Exception e) { while (e.InnerException != null) e = e.InnerException; if (e is OperationCanceledException) return; Faults++; string s = e.ToString(); if (s == LastFault) return; LastFault = s; Debug.LogError("game: " + s); try { Page.Tell("error", new Obj().Put(N.message, e.Message).Put(N.filename, "").Put(N.lineno, 0)); } catch (Exception) { } }
    // The page is loaded afresh, as in a browser: after another save was picked, for one.
    static void Clear() { All.Again(); Lib.Forget(); Page.Forget(); Js.AudioContext.Install(); scene = null; shown = null; camera = null; asked = false; lock (gone) gone.Clear(); afresh = true; } static bool afresh;

    // ---------- Unity's side ----------
    // Building a world makes over a gigabyte of short-lived things. Tidying memory up in between took about a sixth of the loading time, so it waits until the end.
    static void Tidy(bool was) {
#if !UNITY_EDITOR
      var want = Playing || GC.GetTotalMemory(false) >> 20 > 1100 ? UnityEngine.Scripting.GarbageCollector.Mode.Enabled : UnityEngine.Scripting.GarbageCollector.Mode.Disabled; if (UnityEngine.Scripting.GarbageCollector.GCMode != want) UnityEngine.Scripting.GarbageCollector.GCMode = want; if (Playing && !was) GC.Collect();
#endif
    }

    void Update() {
      if (waiting) { bool ok = Playing ? done.Wait(250) : done.Wait(0); if (!ok) return; waiting = false; Take(); }
      if (dirty) Save(); Controls.Read(); Rumble(); double d = Step > 0 ? Step * 1000 : Math.Min(0.25, Time.unscaledDeltaTime) * 1000; ms = d; asked = false; waiting = true; go.Release();
      if (Playing && !Ahead && done.Wait(250)) { waiting = false; Take(); } }
    public static string Loading { get { lock (marks) return string.Join(", ", marks) + " | " + (Lib.Saves.kept.TryGetValue("wispwild-report", out var s) ? s : ""); } } // what the game itself wrote down about its last start
    public static bool Ahead; // on: the game works out the next moment while Unity draws this one. Faster on many slow cores, a frame later on the screen
    void Take() {
      if (afresh) { afresh = false; Stage.Clear(); PageView.Clear(); } bool was = Playing; Playing = Page.It.Get(N.__G).o is Obj g && J.T(g.Get(N.ready)); if (Playing && !was) Mark("playing"); Tidy(was); lock (gone) { gone2.AddRange(gone); gone.Clear(); } foreach (var x in gone2) { if (x is Three.Material m) Paint.Gone(m); else if (x is Three.Texture t) Pictures.Gone(t); } gone2.Clear();
      if (asked && scene != null) { asked = false; long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); try { Picture.Draw(scene, shown, camera); } catch (Exception e) { Fault(e); } StageMs = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency; }
      PageView.Take(); After?.Invoke(); }

    // ---------- what is kept between visits ----------
    static void Load() { try { if (!File.Exists(saves)) { if (SystemInfo.deviceType == DeviceType.Console || Application.platform == RuntimePlatform.WSAPlayerX64) Lib.Saves.kept["wispwild-quality"] = "0"; return; } var o = Lib.JSON_parse(File.ReadAllText(saves)).o as Obj; if (o != null) foreach (var k in o.Keys()) Lib.Saves.kept[k] = J.S(o.Get(Names.Id(k))); } catch (Exception e) { Debug.LogError("save not read: " + e.Message); try { File.Copy(saves, saves + ".bad", true); } catch (Exception) { } } }
    static void Save() { dirty = false; var o = new Obj(); foreach (var k in Lib.Saves.kept) o.PutK(k.Key, k.Value); try { File.WriteAllText(saves + ".new", J.S(Lib.JSON_stringify(o))); if (File.Exists(saves)) File.Delete(saves); File.Move(saves + ".new", saves); } catch (Exception e) { Debug.LogError("not saved: " + e.Message); } }
    void OnApplicationPause(bool still) { if (dirty && !waiting) Save(); }

    static float shake; static void Rumble() { var g = Gamepad.current; if (g == null) return; if (Controls.shakeFor > 0) { g.SetMotorSpeeds(Controls.strong, Controls.weak); shake = Controls.shakeFor; Controls.shakeFor = 0; } else if (shake > 0 && (shake -= Time.unscaledDeltaTime) <= 0) g.SetMotorSpeeds(0, 0); }
  }

  // The controller and the keyboard, laid out the way a browser hands them to a page.
  public static class Controls {
    static Obj pad; static readonly Obj[] buttons = new Obj[17]; static readonly Arr axes = new Arr(new Val[] { 0, 0, 0, 0 }); public static float strong, weak, shakeFor; static readonly Dictionary<Key, string> keys = new Dictionary<Key, string> {
      { Key.W, "KeyW" }, { Key.A, "KeyA" }, { Key.S, "KeyS" }, { Key.D, "KeyD" }, { Key.J, "KeyJ" }, { Key.K, "KeyK" }, { Key.L, "KeyL" }, { Key.Q, "KeyQ" }, { Key.E, "KeyE" }, { Key.P, "KeyP" }, { Key.F, "KeyF" }, { Key.M, "KeyM" }, { Key.R, "KeyR" }, { Key.C, "KeyC" }, { Key.Space, "Space" }, { Key.Enter, "Enter" }, { Key.Escape, "Escape" }, { Key.Backspace, "Backspace" }, { Key.Tab, "Tab" }, { Key.LeftShift, "ShiftLeft" }, { Key.RightShift, "ShiftRight" }, { Key.LeftCtrl, "ControlLeft" }, { Key.RightCtrl, "ControlRight" }, { Key.UpArrow, "ArrowUp" }, { Key.DownArrow, "ArrowDown" }, { Key.LeftArrow, "ArrowLeft" }, { Key.RightArrow, "ArrowRight" } }; static readonly HashSet<Key> down = new HashSet<Key>(); static readonly bool[] mouse = new bool[3];
    static void Make() { var l = new Arr(new Val[17]); for (int i = 0; i < 17; i++) l.a[i] = buttons[i] = new Obj().Put(N.pressed, false).Put(N.value, 0);
      pad = new Obj().Put(N.connected, true).Put(N.id, "Xbox").Put(N.index, 0).Put(N.mapping, "standard").Put(N.buttons, l).Put(N.axes, axes).Put(N.vibrationActuator, new Obj().Put(N.playEffect, J.F2((_, kind, o) => { strong = (float)J.N(J.GetK(o, "strongMagnitude")); weak = (float)J.N(J.GetK(o, "weakMagnitude")); shakeFor = (float)J.N(J.GetK(o, "duration")) / 1000; return default; }))); }
    static void B(int i, float v) { buttons[i].Put(N.value, v); buttons[i].Put(N.pressed, v > 0.5f); }
    static Val Event(string code) => new Obj().Put(N.code, code).Put(N.preventDefault, J.F0(_ => default)).Put(N.repeat, false);
    // A made-up controller, for the self-test.
    public static void Play(double[] a, HashSet<int> held) { if (pad == null) Make(); if (Lib.Pads.n == 0) Lib.Pads.Add(pad); for (int i = 0; i < 4; i++) axes.a[i] = a[i]; for (int i = 0; i < 17; i++) B(i, held.Contains(i) ? 1 : 0); }
    public static void Read() {
      if (Show.Hands != null && Show.Hands()) return; var g = Gamepad.current;
      if (g == null) { if (Lib.Pads.n > 0) Lib.Pads.n = 0; }
      else { if (pad == null) Make(); if (Lib.Pads.n == 0) { Lib.Pads.Add(pad); Page.Tell("gamepadconnected", new Obj().Put(N.gamepad, pad)); }
        var a = g.leftStick.ReadUnprocessedValue(); var b = g.rightStick.ReadUnprocessedValue(); axes.a[0] = a.x; axes.a[1] = -a.y; axes.a[2] = b.x; axes.a[3] = -b.y;
        B(0, g.buttonSouth.ReadValue()); B(1, g.buttonEast.ReadValue()); B(2, g.buttonWest.ReadValue()); B(3, g.buttonNorth.ReadValue()); B(4, g.leftShoulder.ReadValue()); B(5, g.rightShoulder.ReadValue()); B(6, g.leftTrigger.ReadValue()); B(7, g.rightTrigger.ReadValue()); B(8, g.selectButton.ReadValue()); B(9, g.startButton.ReadValue()); B(10, g.leftStickButton.ReadValue()); B(11, g.rightStickButton.ReadValue()); B(12, g.dpad.up.ReadValue()); B(13, g.dpad.down.ReadValue()); B(14, g.dpad.left.ReadValue()); B(15, g.dpad.right.ReadValue()); B(16, 0); }
      var q = Keyboard.current; if (q != null) foreach (var k in keys) { bool now = q[k.Key].isPressed; if (now == down.Contains(k.Key)) continue; if (now) down.Add(k.Key); else down.Remove(k.Key); Page.Tell(now ? "keydown" : "keyup", Event(k.Value)); }
      var m = Mouse.current; if (m == null || Application.platform == RuntimePlatform.WSAPlayerX64) return; bool locked = Cursor.lockState == CursorLockMode.Locked; if (!locked && m.leftButton.wasPressedThisFrame && Show.Playing) { Cursor.lockState = CursorLockMode.Locked; Page.Tell("pointerdown", Event("")); } if (locked && q != null && q.escapeKey.isPressed) { Cursor.lockState = CursorLockMode.None; locked = false; }
      Page.It.Set(N.pointerLockElement, locked ? (Val)Page.Body : Val.Null); if (!locked) return; var d = m.delta.ReadValue(); if (d != Vector2.zero) Page.Tell("mousemove", new Obj().Put(N.movementX, d.x).Put(N.movementY, -d.y)); for (int i = 0; i < 3; i++) { bool now = (i == 0 ? m.leftButton : i == 1 ? m.middleButton : m.rightButton).isPressed; if (now != mouse[i]) { mouse[i] = now; Page.Tell(now ? "mousedown" : "mouseup", new Obj().Put(N.button, i)); } } }
  }
}
#endif

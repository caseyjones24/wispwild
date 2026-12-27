// How many pictures a second, and how sharp they are. The browser version lowers the sharpness whenever pictures come late; here it is lowered only when the
// graphics chip is what is late, because a duller picture does not make the game itself think any faster. A machine that cannot hold sixty gets an even thirty.
#if WISP_GAME
using System;
using UnityEngine;
using Wisp.Js;

namespace Wisp {
  public class Pace : MonoBehaviour {
    const float Look = 1; const double Floor = 0.55; readonly FrameTiming[] ft = new FrameTiming[1];
    public static bool Thirty { get; private set; } public static double Sharp { get => Lib.Sharp; private set => Lib.Sharp = value; } public static string Said => (Thirty ? "even 30" : "60") + ", sharp " + Sharp.ToString("0.00");
    float t, sum, calm, wait; double gpu, think; int n, timed, back; double before, sharpBefore; bool trial; // trial: nobody can say what the graphics chip needs, so a duller picture is tried, and taken back when it did not help

    void Awake() { Thirty = false; Sharp = 1; Set(); if (SystemInfo.deviceType == DeviceType.Console || Application.platform == RuntimePlatform.WSAPlayerX64) Show.Ahead = true; }
    static void Set() { QualitySettings.vSyncCount = Thirty ? 2 : 1; Application.targetFrameRate = Thirty ? 30 : 60; }
    void Zero() { t = sum = 0; gpu = think = 0; n = timed = 0; }

    void Update() {
      if (!Show.Playing) { Zero(); return; } float d = Time.unscaledDeltaTime; if (d > 0.25f) { Zero(); wait = 1; return; } // a world was being built
      if (wait > 0) { wait -= d; Zero(); return; }
      t += d; sum += d; n++; think += Show.Ahead ? Math.Max(Show.GameMs, Show.StageMs) : Show.GameMs + Show.StageMs; FrameTimingManager.CaptureFrameTimings(); if (FrameTimingManager.GetLatestTimings(1, ft) > 0 && ft[0].gpuFrameTime > 0) { gpu += ft[0].gpuFrameTime; timed++; }
      if (t < Look) return; double ms = sum / n * 1000, g = timed > n / 2 ? gpu / timed : 0, c = think / n, goal = Thirty ? 33.3 : 16.7; Zero(); Judge(ms, g, c, goal); }

    void Judge(double ms, double g, double c, double goal) {
      bool late = ms > goal * 1.12;
      if (late) {
        calm = 0;
        if (g > 0) { // it is known what is slow
          if (!Thirty && (c > 14.5 || g > 15.5 && Sharp <= 0.8)) { Slow(); return; }
          if (g > goal * 0.9 && Sharp > Floor) { Sharp = Math.Max(Floor, Sharp - 0.1); wait = 0.5f; return; }
          if (!Thirty && ms > 19.5) Slow();
        } else if (trial) { trial = false; if (ms > before * 0.94) { Sharp = sharpBefore; wait = 0.5f; if (!Thirty) Slow(); else calm = -30; } } // no quicker for it: give the sharpness back
        else if (!Thirty && (c > 14.5 || Sharp <= 0.8)) Slow();
        else if (Sharp > Floor && calm >= 0) { before = ms; sharpBefore = Sharp; Sharp = Math.Max(Floor, Sharp - 0.15); trial = true; wait = 0.5f; }
        return; }
      trial = false; calm += Look;
      if (g > 0 && Sharp < 1 && g < goal * 0.6 && calm >= 3) { Sharp = Math.Min(1, Sharp + 0.1); calm = 0; wait = 0.5f; return; }
      if (Thirty && back < 2 && calm >= 12 && c < 8 && g > 0 && g < 10) { back++; Thirty = false; Set(); calm = 0; wait = 0.5f; } // plenty of room: sixty again, twice at most, so that it does not go to and fro
    }
    void Slow() { Thirty = true; Set(); calm = 0; wait = 0.5f; if (Sharp < 0.8) Sharp = 0.8; }
  }
}
#endif

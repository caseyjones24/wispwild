// Hand-written stand-ins for the two browser modules that are not translated: sound (Unity makes its own) and the finishing picture pass.
using System;

namespace Wisp.Js {
  public static partial class Nat_audio {
    // Whoever makes the sound listens here. Without a listener the game is simply silent.
    public static Action<string, double> Sfx; public static Action<double, double> Bell; public static Action<string> Music; public static Action<bool> Awake; public static Action Start, Tick;
    public static Val sfx(Val name, Val a = default) { Sfx?.Invoke(J.S(name), a.o == null ? 1 : J.N(a)); return default; }
    public static Val bell(Val n, Val a = default) { Bell?.Invoke(J.N(n), a.o == null ? 1 : J.N(a)); return default; }
    public static Val setMusic(Val name) { Music?.Invoke(name.o == null ? "home" : J.S(name)); return default; }
    public static Val setAwake(Val v) { Awake?.Invoke(J.T(v)); return default; }
    public static Val initAudio() { Start?.Invoke(); return default; }
    public static Val updateAudio() { Tick?.Invoke(); return default; }
  }
  public static partial class Nat_post {
    public static Val makeTarget(Val renderer, Val samples = default) => new Obj();
    public static readonly Val FinishPass_v = new Cls("FinishPass") { make = v => new Obj().Put(N.enabled, true).Put(N.setSize, J.FN((_, a) => default)).Put(N.dispose, J.F0(_ => default)) };
  }
}

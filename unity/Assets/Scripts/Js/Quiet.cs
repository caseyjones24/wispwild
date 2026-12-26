// The one browser module that is not translated: the finishing pass of the picture, which Picture.cs does with Unity's own means.
using System;

namespace Wisp.Js {
  public static partial class Nat_post {
    static Obj Finish; public static bool Contact => Finish != null && J.T(Finish.Get(N.enabled)); // whether the game wants soft shade where things touch
    public static Val makeTarget(Val renderer, Val samples = default) => new Three.WebGLRenderTarget();
    public static readonly Val FinishPass_v = new Cls("FinishPass") { make = v => Finish = new Obj().Put(N.enabled, true).Put(N.setSize, J.FN((_, a) => default)).Put(N.dispose, J.F0(_ => default)) };
  }
}

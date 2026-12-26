// Plays the exported clips on a set of bones, easing from whatever pose they were in.
#if !WISP_GAME // the small first version; the full game does this another way
using System.Collections.Generic;
using UnityEngine;

namespace Wisp {
  public class Anim {
    class Bone { public Transform t; public Vector3 p, s, fp, fs; public Quaternion q, fq; } class Bind { public Bone[] bone; }
    readonly Dictionary<string, Bone> bones = new Dictionary<string, Bone>(); readonly List<Bone> all = new List<Bone>(); readonly Dictionary<string, Bind> binds = new Dictionary<string, Bind>(); ClipDef clip; Bind bind; float time, fade, fadeT; bool once;
    public string Name = ""; public float Speed = 1, Weight = 1;
    public Anim(Model m) { var used = new HashSet<string>(); foreach (var c in Data.Clips.Values) foreach (var t in c.tracks) used.Add(t.node); foreach (var n in used) { var t = m[n]; if (!t) continue; var b = new Bone { t = t, p = t.localPosition, q = t.localRotation, s = t.localScale }; bones[n] = b; all.Add(b); } }
    public void Play(string name, float fadeIn = 0.15f, bool once = false, float speed = 1) {
      Speed = speed; if (Name == name || !Data.Clips.TryGetValue(name, out var c)) return; Name = name; clip = c; time = 0; this.once = once; fade = fadeT = fadeIn; foreach (var b in all) { b.fp = b.t.localPosition; b.fq = b.t.localRotation; b.fs = b.t.localScale; }
      if (!binds.TryGetValue(name, out bind)) { bind = binds[name] = new Bind { bone = new Bone[c.tracks.Length] }; for (int i = 0; i < c.tracks.Length; i++) bones.TryGetValue(c.tracks[i].node, out bind.bone[i]); } }
    public void Again() { string n = Name; Name = ""; Play(n, 0.08f, once, Speed); }
    public void Tick(float dt) { if (clip == null) return; time += dt * Speed; if (once) time = Mathf.Min(time, clip.dur); else time %= clip.dur; fadeT = Mathf.Max(0, fadeT - dt); float k = fade > 0 ? 1 - fadeT / fade : 1, f = time / clip.dur * (clip.n - 1); int a = Mathf.Min((int)f, clip.n - 2); f -= a;
      foreach (var b in all) { if (k >= 1) { b.t.localPosition = b.p; b.t.localRotation = b.q; } else { b.t.localPosition = Vector3.Lerp(b.fp, b.p, k); b.t.localRotation = Quaternion.Slerp(b.fq, b.q, k); } }
      for (int i = 0; i < clip.tracks.Length; i++) { var b = bind.bone[i]; if (b == null) continue; var t = clip.tracks[i]; Vector4 x = t.v[t.n > 1 ? a : 0], y = t.v[t.n > 1 ? a + 1 : 0];
        if (t.prop == 1) { var q = Quaternion.Slerp(new Quaternion(x.x, x.y, x.z, x.w), new Quaternion(y.x, y.y, y.z, y.w), f); b.t.localRotation = k >= 1 ? q : Quaternion.Slerp(b.fq, q, k); }
        else { Vector3 v = Vector3.Lerp(x, y, f); if (t.prop == 0) b.t.localPosition = k >= 1 ? v : Vector3.Lerp(b.fp, v, k); else b.t.localScale = k >= 1 ? v : Vector3.Lerp(b.fs, v, k); } } }
  }
}
#endif

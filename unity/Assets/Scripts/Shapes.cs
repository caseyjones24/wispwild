// The few shapes made while you play: raised stones, ice, seeds and leaves. Worked out in the browser's space, mirrored at the end.
#if !WISP_GAME // the small first version; the full game does this another way
using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Wisp {
  public class Shaper {
    public readonly List<Vector3> v = new List<Vector3>(); public readonly List<Color> c = new List<Color>(); public readonly List<int> t = new List<int>();
    public int Add(Vector3 p, Color col) { v.Add(p); c.Add(col); return v.Count - 1; }
    public void Tri(int a, int b, int d) { t.Add(a); t.Add(b); t.Add(d); }
    // soft: smooth over; else every face its own. grain: 0 none, 2 wood and stone by colour (see Lit.shader).
    public Mesh Done(bool flat = false, float grain = 0) { var P = v; var C = c; var T = t; if (flat) { P = new List<Vector3>(); C = new List<Color>(); T = new List<int>(); foreach (int i in t) { T.Add(P.Count); P.Add(v[i]); C.Add(c[i]); } }
      var m = new Mesh(); var q = new Vector3[P.Count]; var uv = new List<Vector4>(q.Length); for (int i = 0; i < q.Length; i++) { q[i] = Space3.U(P[i]); uv.Add(new Vector4(P[i].x, P[i].y, P[i].z, grain)); } var ix = T.ToArray(); for (int i = 0; i < ix.Length; i += 3) { int k = ix[i + 1]; ix[i + 1] = ix[i + 2]; ix[i + 2] = k; }
      m.vertices = q; m.colors = C.ToArray(); m.SetUVs(0, uv); m.triangles = ix; m.RecalculateNormals(); m.RecalculateBounds(); return m; } }

  public static class Shapes {
    // A solid of revolution: rings of (radius, height) from bottom to top. bend moves a point about once it is placed.
    public static Mesh Round(IList<Vector2> prof, int seg, bool flat = false, float grain = 2, Func<Vector3, Vector3> bend = null, Func<Vector3, Color> paint = null) { var s = new Shaper(); int n = prof.Count;
      for (int j = 0; j < n; j++) for (int i = 0; i < seg; i++) { float a = i * 6.2831853f / seg; var p = new Vector3(Mathf.Cos(a) * prof[j].x, prof[j].y, Mathf.Sin(a) * prof[j].x); if (bend != null) p = bend(p); s.Add(p, paint != null ? paint(p) : Color.white); }
      for (int j = 0; j + 1 < n; j++) for (int i = 0; i < seg; i++) { int a = j * seg + i, b = j * seg + (i + 1) % seg; s.Tri(a, a + seg, b); s.Tri(b, a + seg, b + seg); }
      var lo = new Vector3(0, prof[0].y, 0); var hi = new Vector3(0, prof[n - 1].y, 0); int l = s.Add(lo, paint != null ? paint(lo) : Color.white), h = s.Add(hi, paint != null ? paint(hi) : Color.white); for (int i = 0; i < seg; i++) { int k = (i + 1) % seg; s.Tri(l, i, k); s.Tri(h, (n - 1) * seg + k, (n - 1) * seg + i); } return s.Done(flat, grain); }
    public static Mesh Cyl(float top, float bot, float y0, float y1, int seg, bool flat = false, float grain = 2) { float e = Mathf.Min(0.08f, (y1 - y0) * 0.25f, Mathf.Max(top, bot) * 0.25f); return Round(new[] { new Vector2(Mathf.Max(bot - e, 0.001f), y0), new Vector2(bot, y0 + e), new Vector2(top, y1 - e), new Vector2(Mathf.Max(top - e, 0.001f), y1) }, seg, flat, grain); }
    public static Mesh Ball(float r, int seg = 24, int rows = 16, float flatY = 1, bool flat = false) { var p = new List<Vector2>(); for (int i = 0; i <= rows; i++) { float a = Mathf.PI * i / rows - Mathf.PI / 2; p.Add(new Vector2(Mathf.Max(0.001f, Mathf.Cos(a) * r), Mathf.Sin(a) * r * flatY)); } return Round(p, seg, flat, 0); }
    // The rough stone Terra raises, its top at 0.
    static readonly Dictionary<string, Mesh> kept = new Dictionary<string, Mesh>();
    public static Mesh Column(float r, float h) { string key = r + "|" + h; if (kept.TryGetValue(key, out var m)) return m; float H = h + 2; int rows = Mathf.CeilToInt(H / 0.16f); var pr = new List<Vector2>(); for (int i = 0; i <= rows; i++) pr.Add(new Vector2(1, -H + H * i / rows));
      return kept[key] = Round(pr, 40, false, 0, (p) => { float a = Mathf.Atan2(p.z, p.x), y = p.y, t = -y / H, led = Mathf.Sin(y * 3.1f + Mathf.Sin(a * 2 + 1) * 0.7f), k = r * (0.96f + 0.14f * t + 0.045f * Mathf.Sin(a * 5 + y * 0.35f) + 0.03f * Mathf.Sin(a * 9 - y * 0.8f) + 0.05f * Mathf.Max(-0.4f, led) - 0.05f * Mathf.Max(0, 1 + y * 4)); return new Vector3(p.x * k, y, p.z * k); }); }
    static Mesh turf; public static Mesh Turf() { if (turf) return turf; Func<Vector3, Color> g = (p) => { float m = p.y > -0.02f ? 1 : 0.7f; return new Color(0.24f * m, 0.52f * m, 0.10f * m); };
      return turf = Round(new[] { new Vector2(1.0f, -1), new Vector2(1.02f, -0.4f), new Vector2(1.01f, -0.04f), new Vector2(0.93f, 0.045f), new Vector2(0.5f, 0.05f) }, 48, false, 0, (p) => { if (p.y > -0.02f) return p; float a = Mathf.Atan2(p.z, p.x), drip = 0.10f + 0.13f * (0.5f + 0.5f * Mathf.Sin(a * 6 + 1)) * (0.6f + 0.4f * Mathf.Sin(a * 11)); return new Vector3(p.x, p.y * drip, p.z); }, g); }
  }
}
#endif

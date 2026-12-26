// The lie of the land: what is ground, what is in the way, what can be stood on.
#if !WISP_GAME // the small first version; the full game does this another way
using System.Collections.Generic;
using UnityEngine;

namespace Wisp {
  public static class World {
    public static readonly List<Col> Cols = new List<Col>(); public static readonly List<Plat> Plats = new List<Plat>(); static Isle main;
    const float PondX = 24, PondZ = 12, PondR = 9.5f, PondLevel = -1.55f;
    public static void Init() { Cols.Clear(); Cols.AddRange(Data.Cols); Plats.Clear(); Plats.AddRange(Data.Plats); main = Data.Isles.Find(i => i.id == "main"); }

    static float EdgeR(Isle i, float a) { float s = i.seed * 1.7f; return i.R * (1 + i.wob * Mathf.Sin(3 * a + s) + i.wob * 0.6f * Mathf.Sin(5 * a + s * 2.3f) + i.wob * 0.4f * Mathf.Sin(9 * a + s * 4.1f)); }
    static float LocalH(Isle i, float lx, float lz) {
      float k = (i.n - 1) / (2 * i.half), u = Mathf.Clamp((lx + i.half) * k, 0, i.n - 1.001f), v = Mathf.Clamp((lz + i.half) * k, 0, i.n - 1.001f); int a = (int)u, b = (int)v; u -= a; v -= b; int o = b * i.n + a;
      return Mathf.Lerp(Mathf.Lerp(i.h[o], i.h[o + 1], u), Mathf.Lerp(i.h[o + i.n], i.h[o + i.n + 1], u), v); }
    static bool On(Isle i, float x, float z, out float lx, out float lz) { lx = (x - i.cx) / i.S; lz = (z - i.cz) / i.S; float r2 = lx * lx + lz * lz; return r2 < i.R * i.R * 1.5f && Mathf.Sqrt(r2) <= EdgeR(i, Mathf.Atan2(lz, lx)); }

    public const float None = -1e9f;
    // The highest ground at a place that is not above y (plus a small step), or None over open sky.
    public static float GroundAt(float x, float z, float y = 1e9f) {
      float best = None; foreach (var i in Data.Isles) { if (!On(i, x, z, out float lx, out float lz)) continue; float h = i.cy + LocalH(i, lx, lz); if (i == main && h < main.cy + PondLevel - 0.75f && Hyp(lx - PondX, lz - PondZ) < PondR + 2) h = main.cy + PondLevel - 0.75f; if (h <= y + 0.7f + (i.R < 10 ? 1.2f : 4) && h > best) best = h; }
      return best; }
    public static Isle IsleAt(float x, float z, float y = 1e9f) { float best = None; Isle on = null; foreach (var i in Data.Isles) { if (!On(i, x, z, out float lx, out float lz)) continue; float h = i.cy + LocalH(i, lx, lz); if (h <= y + 0.7f + (i.R < 10 ? 1.2f : 4) && h > best) { best = h; on = i; } } return on; }
    public static bool InWater(float x, float z, float y) { float lx = (x - main.cx) / main.S, lz = (z - main.cz) / main.S; return Hyp(lx - PondX, lz - PondZ) < PondR && y < main.cy + PondLevel + 0.1f && main.cy + LocalH(main, lx, lz) < main.cy + PondLevel; }
    public static float WaterY => main.cy + PondLevel;
    public static float EdgeDist(float x, float z) { float best = None; foreach (var i in Data.Isles) { float lx = (x - i.cx) / i.S, lz = (z - i.cz) / i.S, d = (EdgeR(i, Mathf.Atan2(lz, lx)) - Hyp(lx, lz)) * i.S; if (d > best) best = d; } return best; }
    public static float RampAt(float x, float z, float y) { float best = None;
      foreach (var r in Data.Ramps) { float dx = r.b.x - r.a.x, dz = r.b.z - r.a.z, l2 = dx * dx + dz * dz, t = ((x - r.a.x) * dx + (z - r.a.z) * dz) / l2; if (t < -0.02f || t > 1.02f) continue; float px = r.a.x + dx * t, pz = r.a.z + dz * t; if (Hyp(x - px, z - pz) > r.w) continue; float h = r.a.y + (r.b.y - r.a.y) * Mathf.Clamp01(t); if (h <= y + 0.7f && h > best) best = h; }
      return best; }
    // What feet at y would stand on: ground, a ramp, or the top of something.
    public static float FloorAt(float x, float z, float y, out Plat on) { float g = Mathf.Max(GroundAt(x, z, y), RampAt(x, z, y)); on = null;
      foreach (var p in Plats) { if (!p.solid) continue; float dx = x - p.x, dz = z - p.z; if (dx * dx + dz * dz < p.r * p.r && p.top <= y + 0.7f + Mathf.Max(0, p.vy) * 0.05f && p.top > g) { g = p.top; on = p; } }
      return g; }
    // A place on Emberfall in the layout's own units, on the ground.
    public static Vector3 P(float lx, float lz, float up = 0) => new Vector3(main.cx + lx * main.S, main.cy + LocalH(main, lx, lz) + up, main.cz + lz * main.S);
    public static float Hyp(float a, float b) => Mathf.Sqrt(a * a + b * b);
    public static float Flat(Vector3 a, Vector3 b) => Hyp(a.x - b.x, a.z - b.z);
  }
}
#endif

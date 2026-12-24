// Sparks: one pool, one mesh. Places and speeds are in the game's own space.
using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace Wisp {
  public static class Fx {
    const int Max = 2600; struct P { public Vector3 p, v; public Color32 c; public float life, max, grav, size, drag; } struct Vtx { public Vector3 p; public Color32 c; public Vector3 d; }
    static readonly P[] ps = new P[Max]; static int cur; static Mesh mesh; static Vtx[] vt; static readonly Vector2[] corner = { new Vector2(-0.5f, -0.5f), new Vector2(0.5f, -0.5f), new Vector2(0.5f, 0.5f), new Vector2(-0.5f, 0.5f) };
    static readonly System.Collections.Generic.Dictionary<int, Color32> cols = new System.Collections.Generic.Dictionary<int, Color32>();
    public static float R() => Random.value; public static float S(float a = 1) => (Random.value * 2 - 1) * a;
    public static void Init() { mesh = new Mesh(); mesh.MarkDynamic(); vt = new Vtx[Max * 4]; mesh.SetVertexBufferParams(Max * 4, new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 3));
      var ix = new ushort[Max * 6]; for (int i = 0; i < Max; i++) { int o = i * 6, v = i * 4; ix[o] = (ushort)v; ix[o + 1] = (ushort)(v + 2); ix[o + 2] = (ushort)(v + 1); ix[o + 3] = (ushort)v; ix[o + 4] = (ushort)(v + 3); ix[o + 5] = (ushort)(v + 2); } mesh.SetIndexBufferParams(Max * 6, IndexFormat.UInt16); mesh.SetIndexBufferData(ix, 0, 0, ix.Length); mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1e5f);
      Model.Shape(mesh, Mats.New("Particle"), false).go.name = "sparks"; }
    static Color32 Col(int hex) { if (cols.TryGetValue(hex, out var c)) return c; return cols[hex] = Mats.Hex(hex); }
    public static void Spawn(Vector3 p, Vector3 v, int color = 0xffffff, float life = 0.8f, float size = 0.4f, float drag = 1.5f, float gravity = 0) { ps[cur] = new P { p = p, v = v, c = Col(color), life = life, max = life, grav = gravity, size = size, drag = drag }; cur = (cur + 1) % Max; }
    public static void Burst(Vector3 p, int n = 16, int color = 0xffffff, float speed = 4, float life = 0.8f, float size = 0.4f, bool flat = false, float up = 0, float gravity = 0, float spread = 0.2f) {
      for (int k = 0; k < n; k++) { float a = R() * 6.283f, u = S(), s = Mathf.Sqrt(1 - u * u), m = speed * (0.35f + R() * 0.65f); Spawn(p + new Vector3(R() - 0.5f, R() - 0.5f, R() - 0.5f) * spread, new Vector3(Mathf.Cos(a) * s * m, (flat ? Mathf.Abs(u) * 0.25f : u) * m + up, Mathf.Sin(a) * s * m), color, life * (0.6f + R() * 0.6f), size * (0.6f + R() * 0.8f), 1.5f, gravity); } }
    public static void Tick(float dt) { int n = 0;
      for (int i = 0; i < Max; i++) { ref var q = ref ps[i]; if (q.life <= 0) continue; q.life -= dt; if (q.life <= 0) continue; float d = Mathf.Max(0, 1 - q.drag * dt); q.v.x *= d; q.v.z *= d; q.v.y = q.v.y * d - q.grav * dt; q.p += q.v * dt; float t = q.life / q.max, size = q.size * (0.4f + 0.6f * t); var c = q.c; c.a = (byte)(Mathf.Min(1, t * 2.2f) * 255); var u = Space3.U(q.p);
        for (int k = 0; k < 4; k++) vt[n * 4 + k] = new Vtx { p = u, c = c, d = new Vector3(corner[k].x, corner[k].y, size) }; n++; }
      if (n > 0) mesh.SetVertexBufferData(vt, 0, 0, n * 4, 0, MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds); mesh.SetSubMesh(0, new SubMeshDescriptor(0, n * 6), MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices); }
  }
}

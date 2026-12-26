// What the Stage is made of: the game's shapes as Unity meshes, its surfaces as Unity materials, its pictures as textures, and crowds
// (many copies of one shape, drawn a few big meshes at a time, because the console has no quicker way at its Direct3D level).
#if WISP_GAME
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Wisp.Js;

namespace Wisp {
  // ---------- shapes ----------
  public sealed class Shape {
    public const int Solid = 0, Card = 1, Dots = 2, Path = 3, Pairs = 4, Loop = 5;
    static readonly Dictionary<(Three.BufferGeometry, int, int), Shape> all = new Dictionary<(Three.BufferGeometry, int, int), Shape>();
    public readonly Three.BufferGeometry g; public Mesh mesh; public readonly int kind, copies; public bool Any = true, Coloured, Soft; int uses, looked, sum = -1, times; readonly List<Three.Attr> parts = new List<Three.Attr>(); double range = double.NaN;
    Shape(Three.BufferGeometry g, int copies, int kind) { this.g = g; this.copies = copies; this.kind = kind; }
    public static Shape Of(Three.BufferGeometry g, int copies, int kind) { var k = (g, copies, kind); if (!all.TryGetValue(k, out var s)) all[k] = s = new Shape(g, copies, kind); s.uses++; return s; }
    public void Leave() { if (--uses > 0) return; all.Remove((g, copies, kind)); if (mesh != null) UnityEngine.Object.Destroy(mesh); mesh = null; }

    // Brings the mesh up to date with the game's numbers. Looked at once a picture, however many things share it.
    public void Look() { if (looked == Stage.Now) return; looked = Stage.Now; double r = g.Count; if (r != range) { range = r; Any = r > 0; } if (mesh != null && Sum() == sum) return; Build(); times++; sum = Sum(); }
    Obj held; Wisp.Js.Shape form; int[] ids = new int[0]; readonly List<int> own = new List<int>();
    int Sum() { var a = g.attributes; if (!ReferenceEquals(held, a) || a.shape == null || !ReferenceEquals(form, a.shape)) { held = a; form = a.shape; own.Clear(); foreach (var k in a.Keys()) { int id = Names.Id(k); if (a.Get(id).o is Three.Attr t && !PerCopy(t)) own.Add(id); } ids = own.ToArray(); }
      int s = 17; for (int i = 0; i < ids.Length; i++) if (a.Get(ids[i]).o is Three.Attr t) s = unchecked(s * 31 + t.Version + System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(t)); if (g.index != null) s = unchecked(s * 31 + g.index.Version + System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(g.index)); return s & 0x7fffffff; }

    // How each kind of number travels: places whole, facings and colours in half the room.
    struct Part { public Three.Attr a; public VertexAttribute to; public VertexAttributeFormat f; public int dim, words, way, strip; }
    static uint[] room = new uint[1 << 16]; static int[] iroom = new int[1 << 15];
    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Explicit)] struct Bits { [System.Runtime.InteropServices.FieldOffset(0)] public float f; [System.Runtime.InteropServices.FieldOffset(0)] public uint u; }
    static uint F(float x) { Bits b = default; b.f = x; return b.u; }
    public static uint Half(float x) { uint u = F(x), s = u >> 16 & 0x8000; int e = (int)(u >> 23 & 255) - 112; uint m = u & 0x7fffff; if (e <= 0) { if (e < -10) return s; m |= 0x800000; int k = 14 - e; return s | (m >> k) + (m >> k - 1 & 1); } if (e >= 31) return s | 0x7bff; return (s | (uint)e << 10 | m >> 13) + (m >> 12 & 1); }
    static uint Short(float x) => (uint)(ushort)(short)Mathf.RoundToInt(Mathf.Clamp(x, -1, 1) * 32767);

    void Build() {
      var pos = g.Attribute(N.position); if (pos == null || pos.Data == null) { if (mesh == null) mesh = new Mesh(); return; }
      var list = new List<Part>(); parts.Clear(); int n = pos.count; Coloured = Soft = false; bool boned = copies == 1 && kind == Solid && g.Attribute(N.skinIndex) != null && g.Attribute(N.skinWeight) != null;
      foreach (var key in g.attributes.Keys()) { var a = g.Attribute(Names.Id(key)); if (a == null || a.Data == null || PerCopy(a)) continue; parts.Add(a); var p = new Part { a = a, dim = a.itemSize, words = a.itemSize, way = 0, f = VertexAttributeFormat.Float32 };
        switch (key) { case "position": p.to = VertexAttribute.Position; p.way = 1; break; case "normal": p.to = VertexAttribute.Normal; p.way = 2; p.f = VertexAttributeFormat.SNorm16; p.dim = 4; p.words = 2; break; case "color": p.to = VertexAttribute.Color; p.way = 3; p.f = VertexAttributeFormat.Float16; p.dim = 4; p.words = 2; Coloured = true; break;
          case "skinIndex": p.to = VertexAttribute.BlendIndices; p.way = 4; p.f = VertexAttributeFormat.UInt8; p.dim = 4; p.words = 1; break; case "skinWeight": p.to = VertexAttribute.BlendWeight; p.way = 5; p.f = VertexAttributeFormat.UNorm16; p.dim = 4; p.words = 2; break;
          default: int c = Looks.Channel(key); if (c < 0) continue; if (key == "aSoft") Soft = true; p.to = (VertexAttribute)((int)VertexAttribute.TexCoord0 + c); break; }
        // Unity bends a body only if its shape, its colours and its bones lie in three strips of their own, in whole numbers.
        if (boned) switch (p.way) { case 1: break; case 2: p.f = VertexAttributeFormat.Float32; p.dim = p.words = 3; p.way = 6; break; case 4: p.f = VertexAttributeFormat.UInt32; p.words = 4; p.way = 7; p.strip = 2; break; case 5: p.f = VertexAttributeFormat.Float32; p.words = 4; p.way = 8; p.strip = 2; break; default: p.strip = 1; break; }
        list.Add(p); }
      list.Sort((x, y) => x.strip != y.strip ? x.strip.CompareTo(y.strip) : x.to.CompareTo(y.to)); bool dots = kind == Dots; int each = dots ? 4 : 1, stride = 0, s0 = 0, s1 = 0, s2 = 0; foreach (var p in list) { stride += p.words; if (p.strip == 0) s0 += p.words; else if (p.strip == 1) s1 += p.words; else s2 += p.words; }
      bool number = copies > 1 || dots; if (number) stride++; int total = n * each * copies, need = total * stride; if (room.Length < need) room = new uint[Mathf.NextPowerOfTwo(need)]; var w = room;
      var lo = new Vector3(1e30f, 1e30f, 1e30f); var hi = -lo; int o0 = 0, o1 = n * s0, o2 = n * (s0 + s1);
      foreach (var p in list) { int first = p.strip == 0 ? o0 : p.strip == 1 ? o1 : o2, on = boned ? p.strip == 0 ? s0 : p.strip == 1 ? s1 : s2 : stride; var src = p.a.Data; int step = p.a is Three.InterleavedBufferAttribute v ? v.data.stride : p.a.itemSize, off = p.a is Three.InterleavedBufferAttribute v2 ? v2.offset : 0, size = p.a.itemSize; var fl = (src as F32)?.a; bool norm = p.a.normalized;
        float At(int i) => fl != null ? fl[i] : norm ? (float)(src[i] / (src is U8 ? 255.0 : src is U16 ? 65535.0 : src is I8 ? 127.0 : 32767.0)) : (float)src[i];
        for (int i = 0; i < n; i++) { int s = i * step + off, d = first + i * each * on;
          switch (p.way) {
            case 1: { float x = At(s), y = At(s + 1), z = -(size > 2 ? At(s + 2) : 0); w[d] = F(x); w[d + 1] = F(y); w[d + 2] = F(z); if (!(Mathf.Abs(x) < 1e6f && Mathf.Abs(y) < 1e6f && Mathf.Abs(z) < 1e6f)) break; /* a spark over the void sits at minus infinity: it has no part in the size */ if (x < lo.x) lo.x = x; if (y < lo.y) lo.y = y; if (z < lo.z) lo.z = z; if (x > hi.x) hi.x = x; if (y > hi.y) hi.y = y; if (z > hi.z) hi.z = z; break; }
            case 2: w[d] = Short(At(s)) | Short(At(s + 1)) << 16; w[d + 1] = Short(-At(s + 2)); break;
            case 3: w[d] = Half(At(s)) | Half(At(s + 1)) << 16; w[d + 1] = Half(At(s + 2)) | Half(size > 3 ? At(s + 3) : 1) << 16; break;
            case 4: w[d] = (uint)src[s] | (uint)src[s + 1] << 8 | (uint)src[s + 2] << 16 | (uint)src[s + 3] << 24; break;
            case 5: { float a = At(s), b = At(s + 1), c = At(s + 2), e = At(s + 3), t = a + b + c + e; t = t > 0 ? 65535 / t : 0; uint B = (uint)(b * t), C = (uint)(c * t), E = (uint)(e * t), A = 65535 - B - C - E; w[d] = A | B << 16; w[d + 1] = C | E << 16; break; }
            case 6: w[d] = F(At(s)); w[d + 1] = F(At(s + 1)); w[d + 2] = F(-At(s + 2)); break;
            case 7: for (int k = 0; k < 4; k++) w[d + k] = (uint)src[s + k]; break;
            case 8: { float a = At(s), b = At(s + 1), c = At(s + 2), e = At(s + 3), t = a + b + c + e; if (t <= 0) { a = t = 1; b = c = e = 0; } w[d] = F(a / t); w[d + 1] = F(b / t); w[d + 2] = F(c / t); w[d + 3] = F(e / t); break; }
            default: for (int k = 0; k < p.words; k++) w[d + k] = F(At(s + k)); break; } }
        if (p.strip == 0) o0 += p.words; else if (p.strip == 1) o1 += p.words; else o2 += p.words; }
      int block = n * each * stride; if (dots) for (int i = 0; i < n; i++) { int s = i * 4 * stride; w[s + stride - 1] = F(0); for (int k = 1; k < 4; k++) { Array.Copy(w, s, w, s + k * stride, stride); w[s + k * stride + stride - 1] = F(k); } }
      if (copies > 1) for (int c = copies - 1; c >= 0; c--) { if (c > 0) Array.Copy(w, 0, w, c * block, block); for (int i = 0; i < n; i++) w[c * block + i * stride + stride - 1] = F(c); }
      var lay = new List<VertexAttributeDescriptor>(); foreach (var p in list) lay.Add(new VertexAttributeDescriptor(p.to, p.f, p.dim, p.strip == 2 && s1 == 0 ? 1 : p.strip)); if (number) { int at = lay.FindIndex((x) => x.attribute == VertexAttribute.BlendWeight || x.attribute == VertexAttribute.BlendIndices); lay.Insert(at < 0 ? lay.Count : at, new VertexAttributeDescriptor(VertexAttribute.TexCoord7, VertexAttributeFormat.Float32, 1)); }
      const MeshUpdateFlags Q = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontNotifyMeshUsers; bool same = mesh != null && mesh.vertexCount == total && kind != Path && kind != Loop; if (mesh == null) mesh = new Mesh { name = g.type }; else if (times == 1) mesh.MarkDynamic();
      if (!same) { mesh.Clear(); mesh.SetVertexBufferParams(total, lay.ToArray()); } if (!boned) mesh.SetVertexBufferData(w, 0, 0, need, 0, Q); else { mesh.SetVertexBufferData(w, 0, 0, n * s0, 0, Q); if (s1 > 0) mesh.SetVertexBufferData(w, n * s0, 0, n * s1, 1, Q); mesh.SetVertexBufferData(w, n * (s0 + s1), 0, n * s2, s1 > 0 ? 2 : 1, Q); }
      if (!same) Indices(n, total, Q);
      if (hi.x >= lo.x) { var b = new Bounds((lo + hi) / 2, hi - lo + Vector3.one * 0.02f); for (int i = 0; i < mesh.subMeshCount; i++) { var s = mesh.GetSubMesh(i); s.bounds = b; mesh.SetSubMesh(i, s, Q); } mesh.bounds = b; }
      foreach (var a in parts) Tell(a); if (g.index != null) Tell(g.index); }
    // The game may let go of its own copy once it is told that the numbers have arrived.
    public static void Tell(Three.Attr a) { if (a is Three.BufferAttribute b) b.Uploaded(); else if (a is Three.InterleavedBufferAttribute i) i.data.Uploaded(); }
    public static bool PerCopy(Three.Attr a) => a is Three.InstancedBufferAttribute || a is Three.InterleavedBufferAttribute i && i.data is Three.InstancedInterleavedBuffer;

    // Corners are listed the other way round, because the world is mirrored.
    void Indices(int n, int total, MeshUpdateFlags q) { var ix = g.index; var src = ix?.Data; int m = src != null ? ix.count : n; var top = kind == Path || kind == Loop ? MeshTopology.LineStrip : kind == Pairs ? MeshTopology.Lines : MeshTopology.Triangles; if (kind == Dots) m = n * 6; else if (kind == Loop) m = n + 1; else if (top == MeshTopology.Triangles) m -= m % 3; int all = m * copies; if (iroom.Length < all) iroom = new int[Mathf.NextPowerOfTwo(all)]; var o = iroom; var s16 = (src as U16)?.a;
      int I(int i) => s16 != null ? s16[i] : src != null ? (int)src[i] : i;
      if (kind == Dots) for (int i = 0; i < n; i++) { int k = i * 6, v = i * 4; o[k] = v; o[k + 1] = v + 2; o[k + 2] = v + 1; o[k + 3] = v; o[k + 4] = v + 3; o[k + 5] = v + 2; } else if (top == MeshTopology.Triangles) for (int i = 0; i < m; i += 3) { o[i] = I(i); o[i + 1] = I(i + 2); o[i + 2] = I(i + 1); } else for (int i = 0; i < m; i++) o[i] = kind == Loop ? i % n : I(i);
      for (int c = 1; c < copies; c++) for (int i = 0; i < m; i++) o[c * m + i] = o[i] + c * n;
      if (total > 65535) { mesh.SetIndexBufferParams(all, IndexFormat.UInt32); mesh.SetIndexBufferData(o, 0, 0, all, q); } else { var h = new ushort[all]; for (int i = 0; i < all; i++) h[i] = (ushort)o[i]; mesh.SetIndexBufferParams(all, IndexFormat.UInt16); mesh.SetIndexBufferData(h, 0, 0, all, q); }
      if (g.Grouped && copies == 1 && kind == Solid) { var l = g.groups; mesh.subMeshCount = l.n; for (int i = 0; i < l.n; i++) { var p = (Obj)l.a[i].o; int from = (int)J.N(p.Get(N.start)), many = (int)Math.Min(J.N(p.Get(N.count)), m - from); mesh.SetSubMesh(i, new SubMeshDescriptor(from, Math.Max(0, many), top), q); } } else { mesh.subMeshCount = 1; mesh.SetSubMesh(0, new SubMeshDescriptor(0, all, top), q); } }

    Matrix4x4[] posed; public void Pose(Matrix4x4[] to) { if (posed != null && posed.Length == to.Length) { bool same = true; for (int i = 0; i < to.Length && same; i++) same = posed[i] == to[i]; if (same) return; } posed = to; mesh.bindposes = to; }
  }

  // ---------- many of one ----------
  // The copies' places, colours and whatever else differs lie in a texture; the mesh holds a number of copies and the shader looks each one up.
  public sealed class Crowd {
    readonly Stage.Twin w; readonly Three.Drawable d; readonly Three.InstancedMesh im; Shape shape; Paint paint; object mat; Texture2D tex; float[] px; int cap, k, count = -1, sum = -1, each; bool takes = true; Bounds box;
    sealed class Part { public GameObject go; public MeshRenderer r; public MaterialPropertyBlock b; } readonly List<Part> parts = new List<Part>(); static readonly int ManyTex = Shader.PropertyToID("_ManyTex"), ManyW = Shader.PropertyToID("_ManyW"), ManyK = Shader.PropertyToID("_ManyK"), ManyAt = Shader.PropertyToID("_ManyAt"), ManyCount = Shader.PropertyToID("_ManyCount");
    public Crowd(Stage.Twin w, Three.Drawable d, Three.InstancedMesh im) { this.w = w; this.d = d; this.im = im; }
    List<Three.Attr> extra = new List<Three.Attr>();

    public void Dress() { var g = d.geometry; int n; if (im != null) n = im.count; else { Names_(g); n = own.Count > 0 ? g.Attribute(own[0]).count : 0; double lim = ((Three.InstancedBufferGeometry)g).instanceCount; if (lim < n) n = (int)lim; }
      bool on = n > 0; if (!on) { for (int i = 0; i < parts.Count; i++) if (parts[i].r.enabled) parts[i].r.enabled = false; count = 0; return; }
      int now = Sum(g); bool data = now != sum || tex == null; if (data) { Fill(g); sum = Sum(g); }
      // How many copies one mesh holds: enough that few are drawn, few enough that little is thrown away.
      var at = g.Attribute(N.position); int verts = at.count, want = verts <= 8 ? (n + 511) / 512 * 512 : Math.Min(Math.Max(cap, 1), Math.Max(1, 24000 / verts)); want = Math.Min(want, Math.Max(1, 60000 / verts)); if (shape == null || !ReferenceEquals(shape.g, g) || (verts <= 8 ? want != each : want > each)) { shape?.Leave(); shape = Shape.Of(g, each = want, Shape.Solid); count = -1; } shape.Look();
      if (!ReferenceEquals(mat, d.material.o) || takes != d.receiveShadow || paint == null) { mat = d.material.o; takes = d.receiveShadow; paint = Paint.For(d, shape, Paint.Many | (im?.instanceColor != null ? Paint.Tinted : 0) | (takes ? 0 : Paint.Bare) | (shape.Soft ? Paint.SoftBit : 0) | (shape.Coloured ? Paint.Dyed : 0))[0]; count = -1; } paint.Fresh();
      if (count == n && !data) { for (int i = 0; i < parts.Count; i++) { bool y = i * each < n && paint.On; if (parts[i].r.enabled != y) parts[i].r.enabled = y; } return; }
      count = n; int m = (n + each - 1) / each; while (parts.Count < m) { var o = new GameObject("many"); o.transform.SetParent(w.t, false); o.AddComponent<MeshFilter>(); var r = o.AddComponent<MeshRenderer>(); Stage.Plain(r); parts.Add(new Part { go = o, r = r, b = new MaterialPropertyBlock() }); }
      for (int i = 0; i < parts.Count; i++) { var p = parts[i]; p.r.enabled = i < m && paint.On; if (i >= m) continue; p.go.GetComponent<MeshFilter>().sharedMesh = shape.mesh; p.r.sharedMaterial = paint.m; p.go.layer = d.castShadow ? Stage.Both : Stage.Seen; p.r.sortingOrder = Stage.Twin.Order(d.renderOrder); p.b.SetTexture(ManyTex, tex); p.b.SetFloat(ManyW, tex.width); p.b.SetFloat(ManyK, k); p.b.SetFloat(ManyAt, i * each); p.b.SetFloat(ManyCount, n); p.r.SetPropertyBlock(p.b); p.r.localBounds = d.frustumCulled ? Room(i * each, Math.Min(n, (i + 1) * each)) : new Bounds(Vector3.zero, Vector3.one * 1e5f); } }

    Wisp.Js.Shape form; readonly List<int> own = new List<int>();
    void Names_(Three.BufferGeometry g) { if (form != null && ReferenceEquals(form, g.attributes.shape)) return; form = g.attributes.shape; own.Clear(); foreach (var key in g.attributes.Keys()) { int id = Names.Id(key); if (g.Attribute(id) is Three.Attr a && Shape.PerCopy(a)) own.Add(id); } }
    int Sum(Three.BufferGeometry g) { int s = 7; if (im != null) { s = im.instanceMatrix.Version * 31 + im.instanceMatrix.count; if (im.instanceColor != null) s = s * 31 + im.instanceColor.Version + 1; } Names_(g); for (int i = 0; i < own.Count; i++) s = unchecked(s * 31 + g.Attribute(own[i]).Version); return s & 0x7fffffff; }
    void Fill(Three.BufferGeometry g) { extra.Clear(); var names = new List<string>(); foreach (var key in g.attributes.Keys()) if (g.Attribute(Names.Id(key)) is Three.Attr a && Shape.PerCopy(a) && a.Data != null) names.Add(key); var order = Looks.CopyOrder(names.ToArray()); foreach (var key in order) extra.Add(g.Attribute(Names.Id(key))); int first = im != null ? 4 : 0; k = first + Looks.CopyTexels(order); cap = im != null ? im.instanceMatrix.count : extra.Count > 0 ? extra[0].count : cap; if (im == null && extra.Count == 0) return;
      int wide = 1024 / k * k, high = Math.Max(1, (cap * k + wide - 1) / wide); if (tex == null || tex.width != wide || tex.height != high) { if (tex != null) UnityEngine.Object.Destroy(tex); tex = new Texture2D(wide, high, TextureFormat.RGBAFloat, false, true) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "many" }; px = new float[wide * high * 4]; count = -1; }
      if (im != null) { var a = ((F32)im.instanceMatrix.Data).a; var c = (im.instanceColor?.Data as F32)?.a; int s = k * 4; for (int i = 0; i < cap; i++) { int o = i * s, e = i * 16; for (int r = 0; r < 3; r++) { px[o + r * 4] = a[e + r]; px[o + r * 4 + 1] = a[e + 4 + r]; px[o + r * 4 + 2] = a[e + 8 + r]; px[o + r * 4 + 3] = a[e + 12 + r]; } o += 12; if (c != null) { px[o] = c[i * 3]; px[o + 1] = c[i * 3 + 1]; px[o + 2] = c[i * 3 + 2]; } else px[o] = px[o + 1] = px[o + 2] = 1; px[o + 3] = 1; } }
      for (int j = 0; j < extra.Count; j++) { var a = extra[j]; var (texel, part) = Looks.CopySlot(order, j); int at = (first + texel) * 4 + part, z = a.itemSize, step = a is Three.InterleavedBufferAttribute v ? v.data.stride : z, off = a is Three.InterleavedBufferAttribute v2 ? v2.offset : 0; if (!a.normalized && a.Data is F32 f) { var from = f.a; for (int i = 0; i < cap; i++) { int o = i * k * 4 + at, e = i * step + off; for (int q = 0; q < z; q++) px[o + q] = from[e + q]; } } else for (int i = 0; i < cap; i++) for (int q = 0; q < z; q++) px[i * k * 4 + at + q] = (float)a.getComponent(i, q); }
      tex.SetPixelData(px, 0); tex.Apply(false, false); foreach (var a in extra) Shape.Tell(a); if (im != null) { Shape.Tell(im.instanceMatrix); if (im.instanceColor != null) Shape.Tell(im.instanceColor); }
      var b = shape?.mesh != null ? shape.mesh.bounds : new Bounds(); if (im == null) { var ball = g.boundingSphere; float r = ball != null ? (float)ball.radius : 1e4f; box = ball != null ? new Bounds(new Vector3((float)ball.center.x, (float)ball.center.y, -(float)ball.center.z), Vector3.one * r * 2) : new Bounds(Vector3.zero, Vector3.one * 1e5f); } }

    // The room a run of copies takes up, so that those out of sight are not drawn.
    Bounds Room(int from, int to) { if (im == null) return box; var a = ((F32)im.instanceMatrix.Data)?.a; if (a == null) return new Bounds(Vector3.zero, Vector3.one * 1e5f); var c = shape.mesh.bounds; float big = c.extents.magnitude; var lo = new Vector3(1e30f, 1e30f, 1e30f); var hi = -lo;
      for (int i = from; i < to; i++) { int e = i * 16; float cx = c.center.x, cy = c.center.y, cz = -c.center.z, x = a[e] * cx + a[e + 4] * cy + a[e + 8] * cz + a[e + 12], y = a[e + 1] * cx + a[e + 5] * cy + a[e + 9] * cz + a[e + 13], z = a[e + 2] * cx + a[e + 6] * cy + a[e + 10] * cz + a[e + 14]; float s = Mathf.Max(a[e] * a[e] + a[e + 1] * a[e + 1] + a[e + 2] * a[e + 2], a[e + 4] * a[e + 4] + a[e + 5] * a[e + 5] + a[e + 6] * a[e + 6], a[e + 8] * a[e + 8] + a[e + 9] * a[e + 9] + a[e + 10] * a[e + 10]); if (s <= 0) continue; s = Mathf.Sqrt(s) * big; z = -z; lo = Vector3.Min(lo, new Vector3(x - s, y - s, z - s)); hi = Vector3.Max(hi, new Vector3(x + s, y + s, z + s)); }
      return hi.x < lo.x ? new Bounds() : new Bounds((lo + hi) / 2, hi - lo + Vector3.one * 0.2f); }
    public void Drop() { shape?.Leave(); shape = null; if (tex != null) UnityEngine.Object.Destroy(tex); tex = null; parts.Clear(); }
  }
}
#endif

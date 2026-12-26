// Surfaces and pictures: the game's three.js materials as Unity materials. Looks.cs knows which shader draws what; this carries the values over,
// and only those that changed. A surface's live values (wind, light, how awake it is) are found the way three finds them: by asking it to prepare its program.
#if WISP_GAME
using System;
using System.Collections.Generic;
using UnityEngine;
using Wisp.Js;

namespace Wisp {
  public sealed class Paint {
    public const int Many = 1, Tinted = 2, Bare = 4, SoftBit = 8, Dyed = 16, Skinned = 32, KindAt = 6; // the switches that make another Unity material of the same surface
    static readonly Dictionary<(Three.Material, int), Paint> all = new Dictionary<(Three.Material, int), Paint>(); static readonly Dictionary<Three.Material, List<int>> kinds = new Dictionary<Three.Material, List<int>>();
    public Material m; public bool On = true; readonly Three.Material o; readonly int kind; int seen; long sort; Look look;
    readonly List<Live> live = new List<Live>(); Vector4 color = Off, glow = Off, st = Off; object map; float rough = -1, metal = -1, alpha = -1; static readonly Vector4 Off = new Vector4(float.NaN, 0, 0, 0);

    public static int Kind(int kind, bool skinned, bool takes, Shape s) => kind << KindAt | (skinned ? Skinned : 0) | (takes ? 0 : Bare) | (s.Soft ? SoftBit : 0) | (s.Coloured ? Dyed : 0);
    public static Paint[] For(Three.Drawable d, Shape s, int kind) { var v = d.material; if (v.o is Arr l) { var r = new Paint[l.n]; for (int i = 0; i < l.n; i++) r[i] = Of((Three.Material)l.a[i].o, kind); return r; } return new[] { Of((Three.Material)v.o, kind) }; }
    static Paint Of(Three.Material o, int kind) { if (!all.TryGetValue((o, kind), out var p)) { all[(o, kind)] = p = new Paint(o, kind); if (!kinds.TryGetValue(o, out var l)) kinds[o] = l = new List<int>(); l.Add(kind); } return p; }
    // The game threw a surface away.
    public static void Gone(Three.Material o) { if (!kinds.TryGetValue(o, out var l)) return; foreach (int k in l) { if (all.TryGetValue((o, k), out var p)) UnityEngine.Object.Destroy(p.m); all.Remove((o, k)); } kinds.Remove(o); }
    public static void Clear() { foreach (var p in all.Values) UnityEngine.Object.Destroy(p.m); all.Clear(); kinds.Clear(); everywhere.Clear(); }

    Paint(Three.Material o, int kind) { this.o = o; this.kind = kind; Choose(); }

    // ---------- which shader ----------
    long Sort() => (long)o.version << 20 | (o.transparent ? 1L : 0) | (long)o.blending << 1 | (long)o.side << 5 | (o.depthWrite ? 128L : 0) | (o.depthTest ? 256L : 0) | (o.map.o is Three.Texture ? 512L : 0) | (o.vertexColors ? 1024L : 0) | (o.fog ? 2048L : 0) | (o.alphaTest > 0 ? 4096L : 0);
    void Choose() {
      sort = Sort(); int form = kind >> KindAt; var a = new LookAt { type = o.type, flat = o.Is(N.flatShading), vc = o.vertexColors, map = o.map.o is Three.Texture, transparent = o.transparent, fog = o.fog, many = (kind & Many) != 0, manyColour = (kind & Tinted) != 0, skinned = (kind & Skinned) != 0, dots = form == Shape.Dots, lines = form >= Shape.Path, sprite = form == Shape.Card, receive = (kind & Bare) == 0, wire = o.Is(N.wireframe), soft = (kind & SoftBit) != 0, plain = Picture.Plain,
        side = (int)o.side, blending = (int)o.blending, blendSrc = (int)o.Num(N.blendSrc), blendDst = (int)o.Num(N.blendDst), depthWrite = o.depthWrite, depthTest = o.depthTest, alphaTest = (float)o.alphaTest, offset = o.Is(N.polygonOffset), env = o.Prop(N.envMap).o is Obj ? (float)o.Num(N.envMapIntensity) : 0, key = "" };
      Obj values = null; if (o is Three.ShaderMaterial u) { values = u.uniforms.o as Obj; a.hash = Hash(J.S(o.Prop(N.vertexShader)), J.S(o.Prop(N.fragmentShader))); }
      else { if (o.Own(N.customProgramCacheKey).o is Fn own) a.key = J.S(own.Call(o)); if (o.onBeforeCompile.o is Fn f) { values = new Obj(); f.Call(o, new Obj().Put(N.uniforms, values).Put(N.vertexShader, "").Put(N.fragmentShader, "").Put(N.defines, new Obj()), Val.Null); } }
      look = Looks.For(a); var was = m; m = new Material(look.shader) { name = a.type + " " + a.key }; if (was != null) UnityEngine.Object.Destroy(was);
      m.SetFloat("_VC", a.vc && (kind & Dyed) != 0 ? 1 : 0); m.SetFloat("_Flat", a.flat ? 1 : 0); m.SetFloat("_Take", a.receive ? 1 : 0); m.SetFloat("_FogK", a.fog ? 1 : 0); if (a.dots || a.sprite) { m.SetFloat("_Size", o.Prop(N.size).IsNum ? (float)o.Num(N.size) : 1); m.SetFloat("_Atten", o.Is(N.sizeAttenuation) ? 1 : 0); } look.Put(m);
      color = glow = st = Off; map = null; rough = metal = alpha = -1; live.Clear(); if (values != null) foreach (var k in values.Keys()) if (values.Get(Names.Id(k)).o is Obj box) { if (everywhere.TryGetValue(k, out var e) && ReferenceEquals(e.box, box)) continue; if (e == null && a.hash != Looks.OwnTime && Common(k)) { everywhere[k] = new Live(k, box); continue; } live.Add(new Live(k, box)); } }
    static uint Hash(string v, string f) { uint h = 2166136261; foreach (char c in v) h = (h ^ c) * 16777619; h = (h ^ '|') * 16777619; foreach (char c in f) h = (h ^ c) * 16777619; return h; }

    // ---------- its values ----------
    // Once a picture, for whatever is seen.
    public void Fresh() { if (seen == Stage.Now) return; seen = Stage.Now; if (sort != Sort()) Choose(); float op = (float)o.opacity; On = o.visible && !(op <= 0 && o.transparent);
      if (o.color is Three.Color c) { var v = new Vector4((float)c.r, (float)c.g, (float)c.b, op); if (!Same(v, color)) m.SetVector(ColorId, color = v); } else if (alpha != op) { alpha = op; m.SetVector(ColorId, new Vector4(1, 1, 1, op)); }
      if (o.emissive is Three.Color g) { double k = o.emissiveIntensity; var v = new Vector4((float)(g.r * k), (float)(g.g * k), (float)(g.b * k), 0); if (!Same(v, glow)) m.SetVector(GlowId, glow = v); }
      if (o.map.o is Three.Texture t) { var w = Pictures.Place(t); if (!Same(w, st)) m.SetVector(MapStId, st = w); var p = Pictures.Of(t); if (!ReferenceEquals(p, map)) { map = p; m.SetTexture(MapId, p); } }
      if (o is Three.MeshStandardMaterial) { float ro = (float)o.Num(N.roughness), me = (float)o.Num(N.metalness); if (ro != rough) m.SetFloat(RoughId, rough = ro); if (me != metal) m.SetFloat(MetalId, metal = me); }
      for (int i = 0; i < live.Count; i++) live[i].To(m); }
    static bool Same(in Vector4 a, in Vector4 b) => a.x == b.x && a.y == b.y && a.z == b.z && a.w == b.w; // Unity's own == lets small changes slip by
    static readonly int ColorId = Shader.PropertyToID("_Color"), GlowId = Shader.PropertyToID("_Emissive"), MapId = Shader.PropertyToID("_Map"), MapStId = Shader.PropertyToID("_MapST"), RoughId = Shader.PropertyToID("_Rough"), MetalId = Shader.PropertyToID("_Metal");

    // Values that are the same for everything (the lamps, the time, the seasons) go to the graphics card once.
    static readonly Dictionary<string, Live> everywhere = new Dictionary<string, Live>(); static HashSet<string> common; static bool Common(string k) => (common ??= new HashSet<string>(Looks.Global)).Contains(k);
    public static void Everywhere() { foreach (var l in everywhere.Values) l.To(null); }

    sealed class Live {
      public readonly Obj box; readonly int id; Vector4 was = Off; Vector4[] list; object tex; public Live(string name, Obj box) { this.box = box; id = Shader.PropertyToID(name); }
      static bool Read(Val v, out Vector4 r) { switch (v.o) { case Three.Vector3 a: r = new Vector4((float)a.x, (float)a.y, (float)a.z, 0); return true; case Three.Color c: r = new Vector4((float)c.r, (float)c.g, (float)c.b, 1); return true; case Three.Vector4 d: r = new Vector4((float)d.x, (float)d.y, (float)d.z, (float)d.w); return true; case Three.Vector2 b: r = new Vector4((float)b.x, (float)b.y, 0, 0); return true; } r = default; return false; }
      public void To(Material m) { var v = box.Get(N.value);
        if (v.IsNum || ReferenceEquals(v.o, Val.BoolT)) { float f = (float)J.N(v); if (f == was.x) return; was.x = f; if (m != null) m.SetFloat(id, f); else Shader.SetGlobalFloat(id, f); }
        else if (Read(v, out var r)) { if (Same(r, was)) return; was = r; if (m != null) m.SetVector(id, r); else Shader.SetGlobalVector(id, r); }
        else if (v.o is Arr a) { if (list == null) list = new Vector4[Math.Max(1, a.n)]; bool now = false; for (int i = 0; i < list.Length && i < a.n; i++) { if (!Read(a.a[i], out var x)) x = new Vector4((float)J.N(a.a[i]), 0, 0, 0); if (!Same(x, list[i])) { list[i] = x; now = true; } } if (!now && was.y == 1) return; was.y = 1; if (m != null) m.SetVectorArray(id, list); else Shader.SetGlobalVectorArray(id, list); }
        else if (v.o is Three.Texture t) { var p = Pictures.Of(t); if (ReferenceEquals(p, tex)) return; tex = p; if (m != null) m.SetTexture(id, p); else Shader.SetGlobalTexture(id, p); } }
    }
  }

  // ---------- pictures ----------
  public static class Pictures {
    sealed class Pic { public Texture t; public int version = -1; public object from; public bool shared; } static readonly Dictionary<Three.Texture, Pic> all = new Dictionary<Three.Texture, Pic>(); static byte[] turned = new byte[0];
    // How the picture lies on the shape: size first, then the shift.
    public static Vector4 Place(Three.Texture t) => new Vector4((float)t.repeat.x, (float)t.repeat.y, (float)t.offset.x, (float)t.offset.y);
    public static void Gone(Three.Texture t) { if (all.TryGetValue(t, out var p)) { if (p.t != null && !p.shared) UnityEngine.Object.Destroy(p.t); all.Remove(t); } }
    public static void Clear() { foreach (var p in all.Values) if (p.t != null && !p.shared) UnityEngine.Object.Destroy(p.t); all.Clear(); }
    public static Texture Of(Three.Texture t) { if (!all.TryGetValue(t, out var p)) all[t] = p = new Pic(); var from = t.source.data.o; if (p.t != null && p.version == t.version && ReferenceEquals(p.from, from)) return p.t; p.version = t.version; p.from = from; Make(t, p); return p.t; }
    static void Make(Three.Texture t, Pic p) {
      if (t.source.data.o is El e && e.Do(N.getContext, 1, "2d", default, default, default, null).o is Ctx2D c) { Flat(t, p, c.W, c.H, TextureFormat.RGBA32, c.Pixels, 4); return; }
      if (t.source.data.o is Obj d && d.Get(N.data).o is TArr a && d.Get(N.width).IsNum) { int w = (int)J.N(d.Get(N.width)), h = (int)J.N(d.Get(N.height)); var f = t.format == 1028 ? (a is F32 ? TextureFormat.RFloat : TextureFormat.R8) : t.format == 1030 ? (a is F32 ? TextureFormat.RGFloat : TextureFormat.RG16) : a is F32 ? TextureFormat.RGBAFloat : TextureFormat.RGBA32; int each = a.n * a.Size / Math.Max(1, w * h);
        if (t is Three.Data3DTexture) { int z = (int)J.N(d.Get(N.depth)); if (p.t == null) p.t = new Texture3D(w, h, z, f, false) { filterMode = t.magFilter == 1003 ? FilterMode.Point : FilterMode.Bilinear, wrapMode = t.wrapS == 1000 ? TextureWrapMode.Repeat : TextureWrapMode.Clamp }; var v = (Texture3D)p.t; v.SetPixelData(a.Bytes(), 0); v.Apply(false, false); return; }
        Flat(t, p, w, h, f, a.Bytes(), each); return; }
      if (p.t == null) { p.shared = true; p.t = FromFile(t); } }
    // A picture that came with a model, as a file beside it or inside it. Many models share one file, so one Unity picture does for all of them.
    static readonly Dictionary<string, Texture2D> files = new Dictionary<string, Texture2D>();
    static Texture2D FromFile(Three.Texture t) {
      var inside = (t.source.data.o as Obj)?.Get(N.data).o as U8; if (t.uri == null && inside == null) { Debug.LogError("no picture in " + t.name); return Texture2D.whiteTexture; }
      byte[] b; if (inside != null) b = inside.Bytes(); else try { b = Three.ReadFile(t.uri); } catch (Exception e) { Debug.LogError("picture missing: " + t.uri + " " + e.Message); return Texture2D.whiteTexture; }
      uint h = 2166136261; for (int i = 0; i < b.Length; i += 1 + b.Length / 4096) h = (h ^ b[i]) * 16777619; string key = $"{b.Length} {h} {t.flipY} {t.colorSpace} {t.wrapS} {t.wrapT} {t.magFilter} {t.minFilter} {t.generateMipmaps} {t.anisotropy}"; if (files.TryGetValue(key, out var x)) return x;
      var read = new Texture2D(2, 2, TextureFormat.RGBA32, false); if (!ImageConversion.LoadImage(read, b, false)) { Debug.LogError("picture not readable: " + t.name + " " + t.uri); return files[key] = Texture2D.whiteTexture; }
      int w = read.width, n = read.height; var dots = read.GetPixels32(); UnityEngine.Object.Destroy(read); var o = new byte[w * n * 4]; for (int y = 0, j = 0; y < n; y++) for (int k = (n - 1 - y) * w, end = k + w; k < end; k++) { var c = dots[k]; o[j++] = c.r; o[j++] = c.g; o[j++] = c.b; o[j++] = c.a; } // Unity reads it bottom row first
      var p = new Pic(); Flat(t, p, w, n, TextureFormat.RGBA32, o, 4); return files[key] = (Texture2D)p.t; }
    // A browser keeps the top row first and three turns the picture over on its way to the card; Unity's first row is the bottom one.
    static void Flat(Three.Texture t, Pic p, int w, int h, TextureFormat f, byte[] b, int each) { bool srgb = t.colorSpace == "srgb", mips = t.generateMipmaps && t.minFilter >= 1004 && t.minFilter != 1006; var x = p.t as Texture2D; if (x == null || x.width != w || x.height != h) { if (x != null && x != Texture2D.whiteTexture) UnityEngine.Object.Destroy(x); p.t = x = new Texture2D(w, h, f, mips, !srgb) { name = "picture" }; }
      x.wrapModeU = Wrap(t.wrapS); x.wrapModeV = Wrap(t.wrapT); x.filterMode = t.magFilter == 1003 ? FilterMode.Point : mips && t.minFilter == 1008 ? FilterMode.Trilinear : FilterMode.Bilinear; x.anisoLevel = (int)Math.Max(1, Math.Min(8, t.anisotropy));
      int row = w * each; if (t.flipY) { if (turned.Length != b.Length) turned = new byte[b.Length]; for (int y = 0; y < h; y++) Buffer.BlockCopy(b, y * row, turned, (h - 1 - y) * row, row); b = turned; } x.SetPixelData(b, 0); x.Apply(mips, false); }
    static TextureWrapMode Wrap(double w) => w == 1000 ? TextureWrapMode.Repeat : w == 1002 ? TextureWrapMode.Mirror : TextureWrapMode.Clamp;
  }
}
#endif

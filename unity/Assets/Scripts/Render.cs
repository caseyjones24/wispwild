// The picture: puts the scenery in the world, sets the light, draws the sun's shadow map, and finishes each frame.
// Everything is drawn once, into a target of our own with the distance in its alpha; the finish (Post.shader) brings that to the screen.
#if !WISP_GAME // the small first version; the full game does this another way
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Wisp {
  public static class Render {
    public static Camera cam; static Camera sunCam, screen; static RenderTexture rt, shadow; static Material post; static Transform sky, sea;
    public static readonly Vector4[] Lit = new Vector4[10]; public static float Global, Warm, ULight = 0.86f; public static Vector3 SunDir; static Vector3 bakDir;
    public static Color FogCol, SunCol, HemiSky, HemiGround; public static Vector2 FogNF; public static readonly Color[] Pal = new Color[12]; // top, horizon, fog, sun, hemi, sea: asleep then awake
    const int SH = 2048; const float Half = 42;
    static readonly float[] shA = new float[3], shB = new float[3]; static readonly List<(Material m, float k)> far = new List<(Material, float)>();
    static Model disc, corona, gloam; static Material mDisc, mCorona, mGloam;
    class Tree { public Vector3 p; public MeshFilter f; public Mesh near, far; public bool isFar; } static readonly List<Tree> trees = new List<Tree>(); static int treeAt;
    class Turf { public Vector3 c; public float r; public GameObject[] part = new GameObject[3]; } static readonly List<Turf> turf = new List<Turf>(); static readonly float[] Reach = { 105, 58, 30 };

    // ---------- building ----------
    public static void Forget() { far.Clear(); trees.Clear(); turf.Clear(); treeAt = 0; }
    public static void Init() {
      SunDir = Data.Spot("sun").normalized; bakDir = Data.Spot("sundir").normalized;
      Color ac = Mats.Hex(0x8792ad), bc = Mats.Hex(0xfff0dc), a = Mats.Hex(0x3a4563), b = Mats.Hex(0xe8a98c); for (int i = 0; i < 3; i++) { shA[i] = a[i] / ac[i]; shB[i] = b[i] / bc[i]; }
      int[] pal = { 0x362f48, 0x3a64c0, 0x968496, 0xffc58a, 0x8c7e8e, 0xe8b890, 0xd8c8d8, 0xffcf94, 0x9a92b0, 0xa8b0dc, 0x8e8698, 0xffe0c8 }; for (int i = 0; i < 12; i++) Pal[i] = Mats.Hex(pal[i]);
      Shader.SetGlobalTexture("_Noise3", Noise()); Shader.SetGlobalVector("_SunDir", SunDir); Shader.SetGlobalVector("_SkySun", bakDir);
      QualitySettings.shadows = ShadowQuality.Disable; QualitySettings.pixelLightCount = 0; QualitySettings.lodBias = 1; RenderSettings.fog = false; RenderSettings.skybox = null; RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = Color.black;
      Cameras(); Scenery(); Woods(); foreach (var g in Data.Grass) Mow(g); Sky(); }

    static Texture3D Noise() { var t = new Texture3D(32, 32, 32, TextureFormat.R8, false) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear }; var d = new byte[32768]; uint s = 20261; for (int i = 0; i < d.Length; i++) { s = unchecked(s * 1664525u + 1013904223u); d[i] = (byte)(s >> 24); } t.SetPixelData(d, 0); t.Apply(false, true); return t; }

    static Camera Cam(string n, float depth, int mask) { var c = new GameObject(n).AddComponent<Camera>(); c.depth = depth; c.cullingMask = mask; c.allowHDR = false; c.allowMSAA = false; c.useOcclusionCulling = false; c.renderingPath = RenderingPath.Forward; c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.black; return c; }
    static void Cameras() {
      sunCam = Cam("sun", -20, 1 << 8 | 1 << 10); sunCam.orthographic = true; sunCam.orthographicSize = Half; sunCam.aspect = 1; sunCam.nearClipPlane = 1; sunCam.farClipPlane = 220; sunCam.clearFlags = CameraClearFlags.Depth;
      shadow = new RenderTexture(SH, SH, 16, RenderTextureFormat.Shadowmap) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; shadow.Create(); sunCam.targetTexture = shadow; sunCam.SetReplacementShader(Mats.Sh("Shadow"), "");
      cam = Cam("eye", -10, 1 << 8 | 1 << 9); cam.fieldOfView = 58; cam.nearClipPlane = 0.3f; cam.farClipPlane = 1500; cam.allowHDR = true; cam.allowMSAA = true; cam.backgroundColor = new Color(0, 0, 0, 0);
      screen = Cam("screen", 10, 0); screen.clearFlags = CameraClearFlags.Nothing; screen.gameObject.AddComponent<Finish>(); post = Mats.New("Post"); screen.gameObject.AddComponent<AudioListener>(); }

    static Material Scene(StaticDef s, Dictionary<string, Material> made) { string k = s.kind + s.dbl + s.emissive; if (made.TryGetValue(k, out var m)) return m; if (s.kind == "basic") m = Mats.Basic(Color.white, 1, 0, 0, true, s.dbl); else { m = Mats.Lit(s.kind, s.dbl); m.SetVector("_Color", new Vector4(1, 1, 1, 1)); m.SetVector("_Emissive", Mats.V4(s.emissive)); m.SetFloat("_Rough", 1); } return made[k] = m; }
    static void Scenery() { var made = new Dictionary<string, Material>(); foreach (var s in Data.Statics) Model.Shape(Data.Geos[s.geo].mesh, Scene(s, made), s.shadow).go.name = s.kind; }

    static void Woods() { var pb = new MaterialPropertyBlock(); var mats = new Dictionary<int, Material>();
      foreach (var t in Data.Trees) { if (!mats.TryGetValue(t.mat, out var m)) { m = mats[t.mat] = Mats.Make(Data.Mats[t.mat]); m.enableInstancing = true; }
        foreach (var at in t.at) { var o = Model.Shape(Data.Geos[t.far].mesh, m, true); o.go.name = t.leaf ? "leaves" : "trunk"; o.t.SetPositionAndRotation(at.pos, at.rot); o.t.localScale = at.scale; pb.SetVector("_Color", Mats.V4(at.color)); o.go.GetComponent<MeshRenderer>().SetPropertyBlock(pb); trees.Add(new Tree { p = Space3.U(at.pos), f = o.go.GetComponent<MeshFilter>(), near = Data.Geos[t.near].mesh, far = Data.Geos[t.far].mesh, isFar = true }); } } }

    // A patch of grass becomes three meshes: the first is seen from far off, the others fill it in as you come near.
    struct GV { public Vector3 p; public Color32 c; public ushort a, h, t, w; }
    static readonly VertexAttributeDescriptor[] GL = { new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float16, 4) };
    static Material grass; static readonly float[] BW = { -1, 1, -0.7f, 0.7f, 0 }, BT = { 0, 0, 0.5f, 0.5f, 1 }; static readonly int[] BI = { 0, 1, 2, 1, 3, 2, 2, 3, 4 };
    static void Mow(GrassPatch g) { if (!grass) grass = Mats.New("Grass"); Vector3 lo = g.min, size = (g.max - g.min) / 65535f; var tf = new Turf(); Vector3 c = (g.min + g.max) / 2; tf.c = c; tf.r = World.Hyp(g.max.x - g.min.x, g.max.z - g.min.z) / 2; ushort H(float f) => Mathf.FloatToHalf(f); var bw = new ushort[5]; var bt = new ushort[5]; for (int k = 0; k < 5; k++) { bw[k] = H(BW[k]); bt[k] = H(BT[k]); }
      int[] from = { 0, 21, 39 }, to = { 21, 39, 60 };
      for (int part = 0; part < 3; part++) { int n = 0; for (int i = 0; i < g.n; i++) { int q = Pick(i); if (q >= from[part] && q < to[part]) n++; } if (n == 0) continue; var v = new GV[n * 5]; var ix = new int[n * 9]; int j = 0;
        for (int i = 0; i < g.n; i++) { int q = Pick(i); if (q < from[part] || q >= to[part]) continue; int o = i * 12; var r = g.raw; float U(int k) => r[o + k] | r[o + k + 1] << 8; var p = new Vector3(lo.x + U(0) * size.x, lo.y + U(2) * size.y, -(lo.z + U(4) * size.z)); ushort an = H(U(6) / 65535f * 6.2831853f), h = H(r[o + 8] / 100f); var col = new Color32(r[o + 9], r[o + 10], r[o + 11], 255);
          for (int k = 0; k < 5; k++) v[j * 5 + k] = new GV { p = p, c = col, a = an, h = h, t = bt[k], w = bw[k] }; for (int k = 0; k < 9; k++) ix[j * 9 + k] = j * 5 + BI[k]; j++; }
        var m = new Mesh { indexFormat = IndexFormat.UInt32 }; const MeshUpdateFlags F = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds; m.SetVertexBufferParams(v.Length, GL); m.SetVertexBufferData(v, 0, 0, v.Length, 0, F); m.SetIndexBufferParams(ix.Length, IndexFormat.UInt32); m.SetIndexBufferData(ix, 0, 0, ix.Length, F); m.subMeshCount = 1; m.SetSubMesh(0, new SubMeshDescriptor(0, ix.Length), F);
        m.bounds = new Bounds(Space3.U(c) + Vector3.up * 0.5f, new Vector3(g.max.x - g.min.x + 2, g.max.y - g.min.y + 3, g.max.z - g.min.z + 2)); m.UploadMeshData(true); var s = Model.Shape(m, grass, false); s.go.name = "grass"; tf.part[part] = s.go; s.On = false; }
      turf.Add(tf); }
    static int Pick(int i) => (int)(unchecked((uint)i * 2654435761u) >> 8) % 100;

    static void Sky() {
      var m = new Mesh(); var v = new List<Vector3>(); var ix = new List<int>(); const int A = 32, B = 16; for (int j = 0; j <= B; j++) for (int i = 0; i <= A; i++) { float e = Mathf.PI * j / B - Mathf.PI / 2, a = i * Mathf.PI * 2 / A; v.Add(new Vector3(Mathf.Cos(e) * Mathf.Cos(a), Mathf.Sin(e), Mathf.Cos(e) * Mathf.Sin(a))); if (i < A && j < B) { int o = j * (A + 1) + i; ix.AddRange(new[] { o, o + A + 1, o + 1, o + 1, o + A + 1, o + A + 2 }); } } m.SetVertices(v); m.SetTriangles(ix, 0); m.RecalculateBounds(); var ms = Mats.New("Sky"); ms.renderQueue = 1000; sky = Model.Shape(m, ms, false).t; sky.name = "sky"; sky.localScale = Vector3.one * 1000;
      var q = new Mesh { vertices = new[] { new Vector3(-1000, 0, -1000), new Vector3(1000, 0, -1000), new Vector3(1000, 0, 1000), new Vector3(-1000, 0, 1000) }, triangles = new[] { 0, 2, 1, 0, 3, 2 } }; q.RecalculateBounds(); var mq = Mats.New("Sea"); mq.renderQueue = 1020; sea = Model.Shape(q, mq, false).t; sea.name = "sea";
      Model Disc(int glow, int mode, int queue, out Material mat) { mat = Mats.Basic(Color.white, 1, mode, glow, false, true); mat.renderQueue = queue; mat.SetFloat("_ZW", 0); return Model.Shape(Model.Quad, mat, false); }
      corona = Disc(2, 2, 1005, out mCorona); disc = Disc(3, 1, 1006, out mDisc); gloam = Disc(4, 1, 1007, out mGloam); mGloam.SetVector("_Color", Mats.V4(Mats.Hex(0x221630)));
      foreach (var (geo, k) in Data.Horizon) { var mat = Mats.Basic(Color.white, 1, 0, 0, false); far.Add((mat, k)); Model.Shape(Data.Geos[geo].mesh, mat, false).go.name = "horizon"; } }

    // ---------- every frame ----------
    static Vector3 V(Color c) => new Vector3(c.r, c.g, c.b);
    static void Vec(string n, Color c) => Shader.SetGlobalVector(n, V(c));
    public static void Look(float t, Vector3 player, float shards = 0) { float k = Warm; var P = Pal;
      FogCol = Color.Lerp(P[4], P[5], k); FogNF = new Vector2(60 + k * 50, 430 + k * 170); SunCol = Color.Lerp(P[6], P[7], k) * (3f + k * 1.3f); HemiSky = Color.Lerp(P[8], P[9], k) * (2.6f - 0.5f * k); HemiGround = Color.Lerp(Mats.Hex(0x3a3f55), Mats.Hex(0x8a6a48), k) * (2.6f - 0.5f * k); ULight = 0.86f + 0.04f * k;
      Shader.SetGlobalVectorArray("_Lit", Lit); Shader.SetGlobalFloat("_Global", Global); Shader.SetGlobalFloat("_T", t); Shader.SetGlobalFloat("_ULight", ULight); Shader.SetGlobalFloat("_SkyWarm", k); Shader.SetGlobalVector("_Player", player); Vec("_SunCol", SunCol); Vec("_HemiSky", HemiSky); Vec("_HemiGround", HemiGround); Vec("_FogCol", FogCol); Shader.SetGlobalVector("_FogNF", FogNF);
      Vec("_ATop", P[0]); Vec("_BTop", P[1]); Vec("_AHor", P[2]); Vec("_BHor", P[3]); Vec("_SeaA", P[10]); Vec("_SeaB", P[11]); Vec("_SeaAS", new Color(P[10].r * shA[0], P[10].g * shA[1], P[10].b * shA[2])); Vec("_SeaBS", new Color(P[11].r * shB[0], P[11].g * shB[1], P[11].b * shB[2]));
      foreach (var (m, f) in far) m.SetVector("_Color", Mats.V4(FogCol * f));
      // the fading sun, low in the sky, with the dark before it
      var c = cam.transform.position; var d = Space3.U(bakDir); sky.position = c; sea.position = new Vector3(c.x, -55, c.z); Shader.SetGlobalVector("_CamT", Space3.U(c));
      float lit = 0.22f + 0.42f * Mathf.Min(1, shards / 74), pulse = 1 + Mathf.Sin(t * 1.1f) * 0.06f * (1 - lit), r = 60; Shader.SetGlobalFloat("_SunK", lit); disc.t.position = corona.t.position = c + d * 920; gloam.t.position = c + d * 910; disc.t.localScale = Vector3.one * r * 2; corona.t.localScale = Vector3.one * r * (5 + 5 * lit) * pulse; gloam.t.localScale = Vector3.one * r * 2 * (0.86f - 0.5f * lit) * (2 - pulse);
      mDisc.SetVector("_Color", Mats.V4(Color.Lerp(Mats.Hex(0xff7a3a), Mats.Hex(0xffc870), Mathf.Min(1, lit * 1.3f)) * pulse)); mCorona.SetVector("_Color", Mats.V4(Color.Lerp(Mats.Hex(0x8a3018), Mats.Hex(0xffb050), lit) * (0.25f + 0.55f * lit)));
      Shadow(player); Thin(player); Sharpen(); }

    static void Shadow(Vector3 p) { // moved in whole texels, so that shadow edges hold still while you run
      Vector3 d = Space3.U(SunDir), r = Vector3.Cross(Vector3.up, d).normalized, u = Vector3.Cross(d, r), c = Space3.U(p); float tx = 2 * Half / SH, a = Vector3.Dot(c, r), b = Vector3.Dot(c, u); c += r * (Mathf.Round(a / tx) * tx - a) + u * (Mathf.Round(b / tx) * tx - b);
      sunCam.transform.SetPositionAndRotation(c + d * 90, Quaternion.LookRotation(-d, u)); var bias = Matrix4x4.identity; bias.m00 = bias.m11 = 0.5f; bias.m03 = bias.m13 = 0.5f; var g = GL2(sunCam.projectionMatrix); Shader.SetGlobalMatrix("_ShadowMat", bias * g * sunCam.worldToCameraMatrix); Shader.SetGlobalVector("_ShadowTx", new Vector4(1f / SH, 1f / SH, 0, 0)); Shader.SetGlobalTexture("_SunShadow", shadow); }
    static Matrix4x4 GL2(Matrix4x4 m) => UnityEngine.GL.GetGPUProjectionMatrix(m, false);

    static void Thin(Vector3 p) {
      for (int n = Mathf.Min(24, trees.Count); n > 0; n--) { treeAt = (treeAt + 1) % trees.Count; var t = trees[treeAt]; bool f = World.Hyp(t.p.x - p.x, t.p.z - p.z) > 52 + (t.isFar ? 0 : 5); if (f != t.isFar) { t.isFar = f; t.f.sharedMesh = f ? t.far : t.near; } }
      foreach (var g in turf) { float d = World.Hyp(g.c.x - p.x, g.c.z - p.z) - g.r; for (int i = 0; i < 3; i++) { var o = g.part[i]; if (!o) continue; bool on = d < Reach[i] + (o.activeSelf ? 3 : 0); if (o.activeSelf != on) o.SetActive(on); } } }

    // ---------- the target, and how sharp it is ----------
    static readonly int[] Steps = { 1080, 972, 900, 810, 720, 648 }; static int step =
#if UNITY_WSA && !UNITY_EDITOR
      2,
#else
      0,
#endif
      w, h; public static bool Thirty { get; private set; } // Thirty: thirty even frames a second, for a machine that cannot hold sixty
    static float slow, fast, hold = 4; public static int Fixed; public static float Ms = 16; public static int Lines => rt ? rt.height : 0;
    static void Sharpen() { Ms = Mathf.Lerp(Ms, Time.unscaledDeltaTime * 1000, 0.05f); if (Fixed == 0 && (hold -= Time.unscaledDeltaTime) < 0) { // fewer lines when frames run late, more again when there is time to spare
          float goal = Thirty ? 33.3f : 16.7f; if (Ms > goal * 1.11f) { slow += Time.unscaledDeltaTime; fast = 0; } else if (Ms < goal * 1.03f) { fast += Time.unscaledDeltaTime; slow = 0; } else slow = fast = 0; if (slow > 0.8f && step < Steps.Length - 1) { step++; slow = 0; hold = 1.5f; tries++; } else if (slow > 1.5f && !Thirty) { Thirty = true; QualitySettings.vSyncCount = 2; step = 2; slow = 0; hold = 3; tries = 0; } else if (fast > 12 + tries * 8 && step > 0) { step--; fast = 0; hold = 1.5f; } }
      int lines = Mathf.Min(Fixed > 0 ? Fixed : Steps[step], Mathf.Max(Screen.height, 360)), wide = Mathf.RoundToInt(lines * (float)Screen.width / Mathf.Max(1, Screen.height)); if (rt && lines == h && wide == w) return; w = wide; h = lines;
      if (rt) { cam.targetTexture = null; rt.Release(); UnityEngine.Object.Destroy(rt); } rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGBHalf) { antiAliasing = 2, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, useMipMap = false }; rt.Create(); cam.targetTexture = rt; }
    static int tries;

    public static void Draw() { if (!rt) return; int W = w, H = h; const RenderTextureFormat F = RenderTextureFormat.RGB111110Float; float tan = Mathf.Tan(cam.fieldOfView * Mathf.Deg2Rad / 2); RenderTexture T(int a, int b, RenderTextureFormat f) { var t = RenderTexture.GetTemporary(a, b, 0, f, RenderTextureReadWrite.Linear); t.filterMode = FilterMode.Bilinear; t.wrapMode = TextureWrapMode.Clamp; return t; }
      var ao = T(W / 2, H / 2, RenderTextureFormat.R8); post.SetVector("_AoPx", new Vector4(2f / W, 2f / H, 0, 0)); post.SetVector("_Tan", new Vector4(tan * W / H, tan, 0.5f / tan, 0)); Graphics.Blit(rt, ao, post, 0);
      var b = new RenderTexture[5]; int bw = W / 2, bh = H / 2; for (int i = 0; i < b.Length; i++) { b[i] = T(Mathf.Max(1, bw), Mathf.Max(1, bh), F); Graphics.Blit(i == 0 ? rt : b[i - 1], b[i], post, i == 0 ? 1 : 2); bw /= 2; bh /= 2; } for (int i = b.Length - 1; i > 0; i--) Graphics.Blit(b[i], b[i - 1], post, 3);
      post.SetTexture("_Ao", ao); post.SetTexture("_Bloom", b[0]); post.SetFloat("_BloomK", 0.17f); post.SetFloat("_AoK", 1); Graphics.Blit(rt, (RenderTexture)null, post, 4); RenderTexture.ReleaseTemporary(ao); foreach (var t in b) RenderTexture.ReleaseTemporary(t); }
  }
  public class Finish : MonoBehaviour { void OnPostRender() => Render.Draw(); }
}
#endif

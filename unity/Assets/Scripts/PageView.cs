// Draws the game's page (HUD, talk, menus, map) over the finished scene. Js/Layout.cs works out what is on it as one flat list of corners; here that
// list goes to the graphics card, into a picture of its own, and only when something on the page changed. The picture then lies over the scene.
#if WISP_GAME
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Wisp.Js;

namespace Wisp {
  public sealed class PageView : MonoBehaviour {
    const MeshUpdateFlags Quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontResetBoneBounds; const int Most = 16383;
    static PageView me; static Material mat; static RenderTexture shown; static Texture2D marks, ramps; static Mesh mesh; static CommandBuffer list; static MaterialPropertyBlock one; static int room, submeshes, brought = -1; static double time, game; static readonly Dictionary<Ctx2D, Pic> pics = new Dictionary<Ctx2D, Pic>(); static readonly List<Ctx2D> gone = new List<Ctx2D>();
    sealed class Pic { public Texture2D t; public int version = -1, seen; }
    public static int Redrawn, Quads, Parts; public static double Ms; // for the report: how often the page was drawn, how much is on it, how long it took last

    // The game asks for its elements the moment it starts, so the page has to be there before anything else is.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] public static void Load() { if (Page.Loaded) return; Page.NoKeys = Application.platform == RuntimePlatform.WSAPlayerX64 || System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-console") > 0 || Trial.On && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-pc") < 0; var f = Resources.Load<TextAsset>("page"); if (f == null) { Debug.LogError("page.bytes is missing: node unity/tools/page.cjs"); return; } Web.Clock = () => time; Page.Load(f.bytes); Resources.UnloadAsset(f); }

    static void Begin() {
      var o = new GameObject("page"); DontDestroyOnLoad(o); me = o.AddComponent<PageView>(); mat = new Material(Resources.Load<Shader>("Shaders/Page")); mesh = new Mesh { name = "page" }; mesh.MarkDynamic(); list = new CommandBuffer { name = "page" }; one = new MaterialPropertyBlock();
      var c = o.AddComponent<Camera>(); c.depth = 50; c.cullingMask = 0; c.clearFlags = CameraClearFlags.Nothing; c.allowHDR = c.allowMSAA = c.useOcclusionCulling = false; c.renderingPath = RenderingPath.Forward; }

    // Once a frame, while the game's thread waits.
    public static void Take() {
      if (!Page.Loaded) return; if (me == null) Begin(); double was = game; game = Lib.Now() / 1000; time += game > was ? game - was : Mathf.Min(0.1f, Time.unscaledDeltaTime); // while the game builds a world its clock stands still, but bars go on filling
      float w = Screen.width, h = Screen.height; if (h > 1440) { w = Mathf.Round(w * 1440 / h); h = 1440; } Web.Screen(w, h); Page.Ratio = Mathf.Clamp(h / 720, 1, 2); bool lost = shown && !shown.IsCreated();
      long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); if (Web.Show() || lost) { Draw(); Redrawn++; } Ms = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency; }

    static Texture2D Tex(int w, int h, TextureFormat f, bool smooth = true) => new Texture2D(w, h, f, false, true) { filterMode = smooth ? FilterMode.Bilinear : FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
    static void Draw() {
      int w = (int)Web.W, h = (int)Web.H; if (!shown || shown.width != w || shown.height != h) { if (shown) { shown.Release(); Destroy(shown); } shown = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear) { name = "page", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, useMipMap = false, antiAliasing = 1 }; } if (!shown.IsCreated()) shown.Create();
      if (marks == null || marks.width != Web.Atlas.Size) { if (marks) Destroy(marks); marks = Tex(Web.Atlas.Size, Web.Atlas.Size, TextureFormat.R8); Web.Atlas.To = Web.Atlas.Size; } if (Web.Atlas.To > Web.Atlas.From) { marks.LoadRawTextureData(Web.Atlas.Pixels); marks.Apply(false); Web.Atlas.From = Web.Atlas.To = 0; }
      if (ramps == null) { ramps = Tex(256, Web.Ramps.Rows, TextureFormat.RGBA32); Web.Ramps.Fresh = true; } if (Web.Ramps.Fresh) { Web.Ramps.Fresh = false; ramps.LoadRawTextureData(Web.Ramps.Pixels); ramps.Apply(false); }
      int n = Quads = Mathf.Min(Web.Quads, Most); Parts = Web.Cuts.Count;
      if (n > room) { room = Mathf.Min(Most, Mathf.Max(1024, Mathf.NextPowerOfTwo(n))); mesh.Clear(); mesh.SetVertexBufferParams(room * 4, new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord3, VertexAttributeFormat.Float32, 3));
        var ix = new ushort[room * 6]; for (int i = 0; i < room; i++) { int v = i * 4, k = i * 6; ix[k] = (ushort)v; ix[k + 1] = (ushort)(v + 1); ix[k + 2] = (ushort)(v + 2); ix[k + 3] = (ushort)v; ix[k + 4] = (ushort)(v + 2); ix[k + 5] = (ushort)(v + 3); } mesh.SetIndexBufferParams(room * 6, IndexFormat.UInt16); mesh.SetIndexBufferData(ix, 0, 0, ix.Length, Quiet); mesh.subMeshCount = submeshes = Mathf.Max(1, Parts); mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1e6f); }
      if (n > 0) mesh.SetVertexBufferData(Web.Corners, 0, 0, n * 4, 0, Quiet); if (submeshes < Parts) mesh.subMeshCount = submeshes = Parts;
      mat.SetTexture("_Marks", marks); mat.SetTexture("_Ramp", ramps); mat.SetVector("_Page", new Vector4(w, h, Web.Atlas.Size, Web.Ramps.Rows)); list.Clear(); list.SetRenderTarget(shown); list.ClearRenderTarget(false, true, Color.clear);
      for (int i = 0; i < Parts; i++) { var c = Web.Cuts[i]; int to = Mathf.Min(c.to, n); if (to <= c.from) break; mesh.SetSubMesh(i, new SubMeshDescriptor(c.from * 6, (to - c.from) * 6) { firstVertex = 0, vertexCount = n * 4 }, Quiet); one.Clear(); if (c.pic != null) one.SetTexture("_Pic", Painted(c.pic)); list.DrawMesh(mesh, Matrix4x4.identity, mat, i, 0, one); }
      Graphics.ExecuteCommandBuffer(list); mat.SetTexture("_PageTex", shown); if (pics.Count > 24) { foreach (var p in pics) if (Redrawn - p.Value.seen > 2) gone.Add(p.Key); foreach (var g in gone) { Destroy(pics[g].t); pics.Remove(g); } gone.Clear(); } }
    public static void Clear() { foreach (var p in pics.Values) Destroy(p.t); pics.Clear(); }
    // What the game painted on a canvas of its own (the map and its key).
    static Texture2D Painted(Ctx2D c) { if (!pics.TryGetValue(c, out var p)) pics[c] = p = new Pic(); p.seen = Redrawn; int w = Mathf.Max(1, c.W), h = Mathf.Max(1, c.H); if (p.t == null || p.t.width != w || p.t.height != h) { if (p.t) Destroy(p.t); p.t = Tex(w, h, TextureFormat.RGBA32); p.version = -1; } if (p.version != c.Version && c.Pixels.Length == w * h * 4) { p.version = c.Version; p.t.LoadRawTextureData(c.Pixels); p.t.Apply(false); } return p.t; }

    // Brings the finished scene to the screen with the page over it, in one go and mixed exactly as a browser does. For whoever has the scene as a picture (Picture.Bring).
    public static void Bring(RenderTexture scene) { brought = Time.frameCount; var under = scene ? (Texture)scene : Texture2D.blackTexture; if (mat != null && shown && Web.Quads > 0) Graphics.Blit(under, (RenderTexture)null, mat, 1); else Graphics.Blit(under, (RenderTexture)null); }
    // Nobody asked for that this frame: lay the page over what is on the screen.
    void OnPostRender() { if (brought != Time.frameCount && shown && Web.Quads > 0) Graphics.Blit(shown, (RenderTexture)null, mat, 2); }
  }
}
#endif

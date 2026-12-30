// The picture: the camera the game is seen through, the sun's shadow map, and the finish that brings it all to the screen.
// The game decides how sharp and how rich it is (its own quality settings and its own way of dropping lines when frames run late).
#if WISP_GAME
using UnityEngine;
using UnityEngine.Rendering;
using Wisp.Js;

namespace Wisp {
  public static class Picture {
    public static Camera eye; static Camera sun, screen; static RenderTexture target, shadow, still; static Material post; static bool asked; static int lines, wide, soft, shadeLines;
    public static bool Rich = true, Shadows = true; public static int Drawn; public static int Lines => target ? target.height : 0;

    static Camera Cam(string n, float depth, int mask) { var c = new GameObject(n).AddComponent<Camera>(); c.depth = depth; c.cullingMask = mask; c.allowHDR = false; c.allowMSAA = false; c.useOcclusionCulling = false; c.renderingPath = RenderingPath.Forward; c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.black; c.enabled = false; return c; }
    public static void Start() {
      QualitySettings.shadows = ShadowQuality.Disable; QualitySettings.pixelLightCount = 0; QualitySettings.lodBias = 1; RenderSettings.fog = false; RenderSettings.skybox = null; RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = Color.black;
      sun = Cam("sun", -20, 1 << Stage.Both | 1 << Stage.Shade); sun.orthographic = true; sun.aspect = 1; sun.clearFlags = CameraClearFlags.Depth; sun.SetReplacementShader(Looks.Shadow, Looks.ShadowTag);
      eye = Cam("eye", -10, 1 << Stage.Both | 1 << Stage.Seen); eye.allowHDR = true; eye.allowMSAA = true; screen = Cam("screen", 10, 0); screen.clearFlags = CameraClearFlags.Nothing; screen.enabled = true; screen.gameObject.AddComponent<Finish2>(); screen.gameObject.AddComponent<AudioListener>(); post = new Material(Resources.Load<Shader>("Shaders/Post")); }

    // The game asks for a picture. `rich`: with contact shade and glow (all but Low).
    public static void Draw(Three.Object3D scene, Arr seen, Three.Camera c) {
      var r = Three.WebGLRenderer.Now; if (r != null) { int level = Page.It.Get(N.__G).o is Obj g ? (int)J.N(g.Get(N.quality)) : 1; Plain = level == 0; Rich = level > 0; Size(r.Wide, r.High, level == 0 ? 1 : level == 1 ? 2 : 4); }
      asked = true; Drawn++; Contact = Rich && Nat_post.Contact; c.updateMatrixWorld(); Stage.Sync(scene, seen); Paint.Everywhere(); Light(); See(c); }
    public static bool Contact, Plain;

    static Vector3 At(double[] e) => new Vector3((float)e[12], (float)e[13], -(float)e[14]);
    static void See(Three.Camera c) { var e = c.matrixWorld.e; var t = eye.transform; t.SetPositionAndRotation(At(e), Quaternion.LookRotation(new Vector3(-(float)e[8], -(float)e[9], (float)e[10]), new Vector3((float)e[4], (float)e[5], -(float)e[6])));
      if (c is Three.PerspectiveCamera p) { eye.fieldOfView = (float)p.fov; eye.nearClipPlane = (float)p.near; eye.farClipPlane = (float)p.far; eye.aspect = (float)p.aspect; } Shader.SetGlobalVector("_CamT", new Vector3((float)e[12], (float)e[13], (float)e[14]));
      var back = Stage.Scene != null && Stage.Scene.Get(N.background).o is Three.Color b ? new Color((float)b.r, (float)b.g, (float)b.b, 0) : new Color(0, 0, 0, 0); eye.backgroundColor = back; }

    static Vector4 V(Three.Color c, double k) => new Vector4((float)(c.r * k), (float)(c.g * k), (float)(c.b * k), 1);
    static void Light() {
      Shader.SetGlobalVector("_SunCol", Stage.Sun != null ? V(Stage.Sun.color, Stage.Sun.intensity) : Vector4.zero); Shader.SetGlobalVector("_HemiSky", Stage.Sky != null ? V(Stage.Sky.color, Stage.Sky.intensity) : Vector4.zero); Shader.SetGlobalVector("_HemiGround", Stage.Sky != null ? V((Three.Color)Stage.Sky.Get(N.groundColor).o, Stage.Sky.intensity) : Vector4.zero);
      if (Stage.Scene?.Get(N.fog).o is Three.Fog f) { Shader.SetGlobalVector("_FogCol", V(f.color, 1)); Shader.SetGlobalVector("_FogNF", new Vector2((float)f.near, (float)f.far)); } else Shader.SetGlobalVector("_FogNF", new Vector2(1e8f, 2e8f));
      var s = Stage.Sun; bool on = Shadows && s != null && s.castShadow; if (!on) { sun.enabled = false; Shader.SetGlobalMatrix("_ShadowMat", Matrix4x4.zero); if (s == null) return; } // every point then lies outside the sun's map, and is lit
      Vector3 a = At(s.matrixWorld.e), b = At(s.target.matrixWorld.e), d = (a - b).normalized; Shader.SetGlobalVector("_SunDir", new Vector3(d.x, d.y, -d.z)); if (!on) return;
      var c = (Three.OrthographicCamera)s.shadow.Get(N.camera).o; int n = (int)((Three.Vector2)s.shadow.Get(N.mapSize).o).x; if (n != shadeLines) { shadeLines = n; if (shadow) { sun.targetTexture = null; shadow.Release(); Object.Destroy(shadow); } shadow = new RenderTexture(n, n, 16, RenderTextureFormat.Shadowmap) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; shadow.Create(); sun.targetTexture = shadow; }
      sun.orthographicSize = (float)c.top; sun.nearClipPlane = (float)c.near; sun.farClipPlane = (float)c.far; sun.transform.SetPositionAndRotation(a, Quaternion.LookRotation(-d, Vector3.up)); sun.enabled = true;
      var bias = Matrix4x4.identity; bias.m00 = bias.m11 = 0.5f; bias.m03 = bias.m13 = 0.5f; Shader.SetGlobalMatrix("_ShadowMat", bias * GL.GetGPUProjectionMatrix(sun.projectionMatrix, false) * sun.worldToCameraMatrix); Shader.SetGlobalVector("_ShadowTx", new Vector4(1f / n, 1f / n, 0, 0)); Shader.SetGlobalTexture("_SunShadow", shadow); }

    // How many dots the game wants to draw, and how smooth the edges.
    public static void Size(double w, double h, int samples) { int x = Mathf.Max(16, Mathf.FloorToInt((float)w)), y = Mathf.Max(16, Mathf.FloorToInt((float)h)); if (target && x == wide && y == lines && samples == soft) return; wide = x; lines = y; soft = samples;
      if (target) { eye.targetTexture = null; target.Release(); Object.Destroy(target); } target = new RenderTexture(x, y, 24, RenderTextureFormat.ARGBHalf) { antiAliasing = Mathf.Max(1, samples), filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, useMipMap = false }; target.Create(); eye.targetTexture = target; }

    // Before Unity draws: when the game asked for nothing this time, the last picture stays.
    public static void Hold() { eye.enabled = asked && target; if (!asked) sun.enabled = false; }

    public static void Bring() { if (!target) { PageView.Bring(null); return; } if (!still || still.width != Screen.width || still.height != Screen.height) { if (still) { still.Release(); Object.Destroy(still); } still = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { filterMode = FilterMode.Bilinear }; still.Create(); asked = true; }
      if (asked) { asked = false; Finish(still); } PageView.Bring(still); }

    static void Finish(RenderTexture to) { int W = wide, H = lines; const RenderTextureFormat F = RenderTextureFormat.RGB111110Float; float tan = Mathf.Tan(eye.fieldOfView * Mathf.Deg2Rad / 2); RenderTexture T(int a, int b, RenderTextureFormat f) { var t = RenderTexture.GetTemporary(Mathf.Max(1, a), Mathf.Max(1, b), 0, f, RenderTextureReadWrite.Linear); t.filterMode = FilterMode.Bilinear; t.wrapMode = TextureWrapMode.Clamp; return t; }
      if (!Rich) { post.SetTexture("_Ao", Texture2D.whiteTexture); post.SetTexture("_Bloom", Texture2D.blackTexture); post.SetFloat("_BloomK", 0); post.SetFloat("_AoK", 0); post.SetVector("_AoPx", Vector4.zero); Graphics.Blit(target, to, post, 4); return; }
      var ao = T(W / 2, H / 2, RenderTextureFormat.R8); post.SetVector("_AoPx", new Vector4(2f / W, 2f / H, 0, 0)); post.SetVector("_Tan", new Vector4(tan * W / H, tan, 0.5f / tan, 0)); if (Contact) Graphics.Blit(target, ao, post, 0);
      var b = new RenderTexture[5]; int bw = W / 2, bh = H / 2; for (int i = 0; i < b.Length; i++) { b[i] = T(bw, bh, F); Graphics.Blit(i == 0 ? target : b[i - 1], b[i], post, i == 0 ? 1 : 2); bw /= 2; bh /= 2; } for (int i = b.Length - 1; i > 0; i--) Graphics.Blit(b[i], b[i - 1], post, 3);
      post.SetTexture("_Ao", ao); post.SetTexture("_Bloom", b[0]); post.SetFloat("_BloomK", 0.17f); post.SetFloat("_AoK", Contact ? 1 : 0); Graphics.Blit(target, to, post, 4); RenderTexture.ReleaseTemporary(ao); foreach (var t in b) RenderTexture.ReleaseTemporary(t); }
  }
  public class Finish2 : MonoBehaviour { void OnPostRender() => Picture.Bring(); }
}
#endif

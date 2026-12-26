// Turns the exported node trees into game objects, and materials into Unity's.
#if !WISP_GAME // the small first version; the full game does this another way
using System.Collections.Generic;
using UnityEngine;

namespace Wisp {
  public static class Mats {
    static readonly Dictionary<string, Shader> sh = new Dictionary<string, Shader>(); static readonly Dictionary<int, Material> made = new Dictionary<int, Material>();
    public static Shader Sh(string n) { if (!sh.TryGetValue(n, out var s)) sh[n] = s = Resources.Load<Shader>("Shaders/" + n); return s; }
    public static Material New(string shader) => new Material(Sh(shader));
    public static Vector4 V4(Color c, float a = 1) => new Vector4(c.r, c.g, c.b, a);
    public static Color Hex(int h) => new Color((h >> 16 & 255) / 255f, (h >> 8 & 255) / 255f, (h & 255) / 255f).linear; // as the browser game writes its colours
    public static Material Lit(string kind, bool dbl = false) { var m = New("Lit"); foreach (var k in new[] { "LIT", "GROUND", "ROCK", "ROCKV", "LEAF", "GLOOM", "HEART", "SHINY", "MATT" }) m.DisableKeyword("K_" + k); string K = kind == "ground" ? "GROUND" : kind == "rock" || kind == "rockT" ? "ROCK" : kind == "rockV" ? "ROCKV" : kind == "leaf" ? "LEAF" : kind == "gloom" ? "GLOOM" : kind == "heartgem" ? "HEART" : kind == "shiny" ? "SHINY" : kind == "matt" ? "MATT" : "LIT"; m.EnableKeyword("K_" + K); m.SetFloat("_Cull", dbl ? 0 : 2); return m; }
    // Flat colour. mode: 0 solid, 1 see-through, 2 added light. glow: a soft disc that faces you.
    public static Material Basic(Color c, float a = 1, int mode = 0, float glow = 0, bool fog = true, bool dbl = false, int order = 0) { var m = New("Basic"); m.SetVector("_Color", V4(c, a)); m.SetFloat("_Glow", glow); m.SetFloat("_FogK", fog ? 1 : 0); m.SetFloat("_Cull", dbl ? 0 : 2);
      m.SetFloat("_Src", mode == 0 ? 1 : 5); m.SetFloat("_Dst", mode == 0 ? 0 : mode == 1 ? 10 : 1); m.SetFloat("_ZW", mode == 0 ? 1 : 0); m.SetFloat("_Deep", mode == 0 ? 1 : 0); m.SetFloat("_Mask", mode == 0 ? 15 : 14); m.renderQueue = (mode == 0 ? 2000 : 3000) + order; return m; }
    public static Material Get(int i, int order = 0) { int key = i * 64 + order; if (!made.TryGetValue(key, out var m)) made[key] = m = Make(Data.Mats[i], order); return m; }
    public static Material Make(MatDef d, int order = 0) { Material m; var x = d.extra;
      switch (d.kind) {
        case "cast": m = New("Cast"); return m;
        case "casteye": m = New("Eye"); m.SetVector("_Iris", new Vector4(x[0], x[1], x[2], 1)); m.SetVector("_Skin", new Vector4(x[3], x[4], x[5], 1)); m.SetFloat("_Lash", x[6]); m.SetVector("_Lid", new Vector4(x[7], x[8], x[9], 0)); return m;
        case "basic": return Basic(d.color, d.opacity, d.add ? 2 : d.transparent ? 1 : 0, 0, !d.add, d.dbl, order);
        case "glow": return Basic(d.color, d.opacity, d.add ? 2 : 1, 1, false, true, order);
        case "beam": m = New("Beam"); m.SetVector("_Color", V4(d.color)); return m;
        case "veil": m = New("Beam"); m.SetFloat("_Veil", 1); return m;
        case "water": m = New("Water"); m.SetFloat("_R", x[0]); return m;
        case "wisp": m = New("Wisp"); m.SetVector("_C", V4(d.color)); m.SetVector("_D", new Vector4(x[0], x[1], x[2], 1)); m.SetVector("_Hot", new Vector4(x[3], x[4], x[5], 1)); m.SetFloat("_K", x[6]); m.SetFloat("_Wob", x[7]); return m;
        case "flame": m = New("Wisp"); m.SetFloat("_Fl", 1); m.SetVector("_C", V4(d.color)); m.renderQueue = 3000 + order; return m;
        default: m = Lit(d.kind, d.dbl); m.SetVector("_Color", V4(d.color)); m.SetVector("_Emissive", V4(d.emissive)); m.SetFloat("_Rough", d.rough); m.SetFloat("_Metal", d.metal); return m; } }
  }

  // Layers: 8 seen and casting a shadow, 9 seen only, 10 only casting.
  public class Model {
    public GameObject go; public Transform t; public readonly Dictionary<string, Transform> part = new Dictionary<string, Transform>(); public Transform[] node; readonly Dictionary<Renderer, bool> own = new Dictionary<Renderer, bool>();
    static Mesh quad; public static Mesh Quad { get { if (!quad) { quad = new Mesh { vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(0.5f, -0.5f), new Vector3(0.5f, 0.5f), new Vector3(-0.5f, 0.5f) }, uv = new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up }, colors = new[] { Color.white, Color.white, Color.white, Color.white }, triangles = new[] { 0, 2, 1, 0, 3, 2 } }; quad.bounds = new Bounds(Vector3.zero, Vector3.one * 1.5f); } return quad; } }
    public Transform this[string k] => part.TryGetValue(k, out var v) ? v : null;
    public Vector3 Pos { get => Space3.U(t.position); set => t.position = Space3.U(value); }
    public float Yaw { set => t.rotation = Space3.Yaw(value); }
    public bool On { get => go.activeSelf; set { if (go.activeSelf != value) go.SetActive(value); } }

    public static Model Make(string name, bool cast = true) { var defs = Data.Prefabs[name]; var m = new Model { node = new Transform[defs.Length] };
      for (int i = 0; i < defs.Length; i++) { var d = defs[i]; var g = new GameObject(d.name == "" ? name + i : d.name); var t = m.node[i] = g.transform; if (d.parent >= 0) t.SetParent(m.node[d.parent], false); t.localPosition = d.pos; t.localRotation = d.rot; t.localScale = d.scale; if (d.name != "" && !m.part.ContainsKey(d.name)) m.part[d.name] = t; }
      for (int i = 0; i < defs.Length; i++) { var d = defs[i]; var g = m.node[i].gameObject; g.layer = d.Casts && cast ? 8 : 9; if (d.mat >= 0) { var mat = Mats.Get(d.mat, d.order); Renderer r;
          if (d.Skinned) { var geo = Data.Geos[d.geo]; var s = g.AddComponent<SkinnedMeshRenderer>(); s.sharedMesh = geo.mesh; var b = new Transform[geo.skin.bones.Length]; for (int k = 0; k < b.Length; k++) b[k] = m.node[geo.skin.bones[k]]; s.bones = b; s.updateWhenOffscreen = true; s.quality = SkinQuality.Bone4; r = s; if (d.name == "shade") g.layer = 10; }
          else { g.AddComponent<MeshFilter>().sharedMesh = d.Sprite ? Model.Quad : Data.Geos[d.geo].mesh; r = g.AddComponent<MeshRenderer>(); }
          r.sharedMaterial = mat; Plain(r); }
        if (!d.Visible) g.SetActive(false); }
      m.go = m.node[0].gameObject; m.t = m.node[0]; m.go.SetActive(true); return m; }
    public static void Plain(Renderer r) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion; }
    // The material of one part, its own copy, so that it can change without changing the others.
    public Material Own(string k) => this[k] ? Own(this[k].GetComponent<Renderer>()) : null;
    public Material Own(Renderer r) { if (!r) return null; if (!own.ContainsKey(r)) { r.sharedMaterial = new Material(r.sharedMaterial); own[r] = true; } return r.sharedMaterial; }
    public static Model Glow(Color c, float size, float a = 1, Transform on = null) { var g = new GameObject("glow") { layer = 9 }; g.AddComponent<MeshFilter>().sharedMesh = Quad; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = Mats.Basic(c, a, 2, 1, false, true, 5); Plain(r); if (on) g.transform.SetParent(on, false); g.transform.localScale = Vector3.one * size; var m = new Model { go = g, t = g.transform, node = new[] { g.transform } }; m.own[r] = true; m.part["glow"] = g.transform; return m; }
    public static Model Shape(Mesh mesh, Material mat, bool cast, Transform on = null) { var g = new GameObject("shape") { layer = cast ? 8 : 9 }; g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; Plain(r); if (on) g.transform.SetParent(on, false); return new Model { go = g, t = g.transform, node = new[] { g.transform } }; }
    public void Drop() { foreach (var k in own.Keys) if (k) Object.Destroy(k.sharedMaterial); Object.Destroy(go); }
  }
}
#endif

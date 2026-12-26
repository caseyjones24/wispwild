// The Stage: Unity's copy of the game's own scene. The translated game keeps its things in a three.js tree, as in the browser, and asks for a
// picture once a frame; then this walks what can be seen, makes a Unity object for everything new, moves what moved, and lets go of what is gone.
// Nothing here knows the game: a new world, a new creature or a new spell appears by itself. Shapes, surfaces and crowds are in StageParts.cs.
#if WISP_GAME
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Wisp.Js;
using Obj3 = Wisp.Js.Three.Object3D;

namespace Wisp {
  // Layers: 8 seen and casting a shadow, 9 seen only, 10 only casting.
  public static class Stage {
    public const int Both = 8, Seen = 9, Shade = 10;
    public static int Now = 1; // the number of the picture being made
    public static int Made, Moved, Things; // for the report: Unity objects in all, moved this time, looked at this time
    static readonly Dictionary<Obj3, Transform> scenes = new Dictionary<Obj3, Transform>(); static Transform shown;
    static readonly List<Twin> roots = new List<Twin>(), late = new List<Twin>(); static int sweep;
    public static Three.DirectionalLight Sun; public static Three.HemisphereLight Sky; public static Three.Scene Scene;

    // ---------- one thing ----------
    public sealed class Twin {
      public readonly Obj3 o; public readonly GameObject go; public readonly Transform t; public Twin up; public readonly List<Twin> kids = new List<Twin>(0); public int seen; public bool on = true;
      readonly Three.Drawable d; readonly Three.InstancedMesh many; readonly Three.SkinnedMesh skin; readonly int kind; Shape shape; Crowd crowd; object mat; Paint[] paints; Renderer r; MeshFilter f; int layer = -1; public bool Bad; bool wide, takes = true; double order, cx, cy;
      double px = double.NaN, py, pz, qx, qy, qz, qw, sx = 1, sy = 1, sz = 1;

      public Twin(Obj3 o, Twin up, Transform holder) {
        this.o = o; this.up = up; go = new GameObject(o.name.Length > 0 ? o.name : o.type); t = go.transform; t.SetParent(up != null ? up.t : holder, false); if (up != null) up.kids.Add(this); else roots.Add(this); Made++;
        d = o as Three.Drawable; many = o as Three.InstancedMesh; skin = o as Three.SkinnedMesh; kind = o is Three.Sprite ? Shape.Card : o is Three.Points ? Shape.Dots : o is Three.LineSegments ? Shape.Pairs : o is Three.LineLoop ? Shape.Loop : o is Three.Line ? Shape.Path : Shape.Solid; }

      // Where it is. Only what the game changed is passed on; Unity carries its children along by itself, but the game's own matrices are kept up too.
      public bool Place(bool moved) {
        var p = o.position; var q = o.quaternion; double ax = q.x, ay = q.y, az = q.z, aw = q.w; var s = o.scale;
        if (px != p.x || py != p.y || pz != p.z || qx != ax || qy != ay || qz != az || qw != aw) { px = p.x; py = p.y; pz = p.z; qx = ax; qy = ay; qz = az; qw = aw; moved = true; t.SetLocalPositionAndRotation(new Vector3((float)px, (float)py, -(float)pz), new Quaternion(-(float)qx, -(float)qy, (float)qz, (float)qw)); }
        if (sx != s.x || sy != s.y || sz != s.z) { sx = s.x; sy = s.y; sz = s.z; moved = true; t.localScale = new Vector3((float)sx, (float)sy, (float)sz); }
        if (moved) { Moved++; if (o.matrixAutoUpdate) o.matrix.compose(p, q, s); if (o.parent == null || up == null) o.matrixWorld.copy(o.matrix); else o.matrixWorld.multiplyMatrices(o.parent.matrixWorld, o.matrix); }
        return moved; }

      public void Show(bool yes) { if (on == yes) return; on = yes; go.SetActive(yes); }
      public void Join(Twin to, Transform holder) { if (up != null) up.kids.Remove(this); else roots.Remove(this); up = to; if (to != null) to.kids.Add(this); else roots.Add(this); t.SetParent(to != null ? to.t : holder, false); }

      // What it looks like: its shape, its surfaces, and whether it throws a shadow.
      public void Dress() {
        if (d == null || d.geometry == null) return; var g = d.geometry;
        if (many != null || g is Three.InstancedBufferGeometry) { crowd ??= new Crowd(this, d, many); crowd.Dress(); return; }
        bool fresh = false; if (shape == null || !ReferenceEquals(shape.g, g)) { shape?.Leave(); shape = Shape.Of(g, 1, kind); fresh = true; }
        shape.Look(); if (shape.mesh == null) return;
        if (r == null) { if (skin != null) r = go.AddComponent<SkinnedMeshRenderer>(); else { f = go.AddComponent<MeshFilter>(); r = go.AddComponent<MeshRenderer>(); } Plain(r); }
        if (fresh) { if (skin != null) late.Add(this); else f.sharedMesh = shape.mesh; wide = false; }
        if (!ReferenceEquals(mat, d.material.o) || takes != o.receiveShadow || fresh) { takes = o.receiveShadow; mat = d.material.o; paints = Paint.For(d, shape, Paint.Kind(kind, skin != null, takes, shape)); if (paints.Length == 1) r.sharedMaterial = paints[0].m; else { var l = new Material[paints.Length]; for (int i = 0; i < l.Length; i++) l[i] = paints[i].m; r.sharedMaterials = l; } }
        bool any = false; foreach (var p in paints) { p.Fresh(); any |= p.On; } any &= shape.Any || o.castShadow; if (r.enabled != any) r.enabled = any;
        int want = !o.castShadow ? Seen : shape.Any ? Both : Shade; if (layer != want) go.layer = layer = want; if (order != o.renderOrder) { order = o.renderOrder; r.sortingOrder = Order(order); }
        if (kind == Shape.Card && (cx != sx || cy != sy)) { cx = sx; cy = sy; float big = Mathf.Max(Mathf.Abs((float)sx), Mathf.Abs((float)sy)) * 1.5f + 0.01f; r.localBounds = new Bounds(Vector3.zero, new Vector3(big / Mathf.Max(1e-4f, Mathf.Abs((float)sx)), big / Mathf.Max(1e-4f, Mathf.Abs((float)sy)), big / Mathf.Max(1e-4f, Mathf.Abs((float)sz)))); }
        if (!o.frustumCulled && !wide) { wide = true; r.localBounds = Everywhere; } }
      static readonly Bounds Everywhere = new Bounds(Vector3.zero, Vector3.one * 1e5f); public static int Order(double x) => Mathf.RoundToInt((float)x * 10);

      // The bones are things of their own; they have to be there before the skin can hold on to them.
      public void Bones() { var s = (SkinnedMeshRenderer)r; if (s == null || skin.skeleton == null || shape?.mesh == null) return; var k = skin.skeleton; int n = k.bones.n; var b = new Transform[n]; var to = new Matrix4x4[n]; var m = new Three.Matrix4();
        for (int i = 0; i < n; i++) { b[i] = k.Bone(i)?.Twin is Twin w ? w.t : t; m.multiplyMatrices(k.Inverse(i), skin.bindMatrix); to[i] = Turned(m.e); }
        shape.Pose(to); s.bones = b; s.rootBone = t; s.quality = SkinQuality.Bone4; s.updateWhenOffscreen = false; s.sharedMesh = shape.mesh; var c = shape.mesh.bounds; c.Expand(c.size.magnitude * 0.7f + 1); s.localBounds = o.frustumCulled ? c : Everywhere; }

      public void Drop() { if (up != null) up.kids.Remove(this); else roots.Remove(this); Forget(); Object.Destroy(go); }
      void Forget() { Made--; o.Twin = null; shape?.Leave(); shape = null; crowd?.Drop(); crowd = null; paints = null; foreach (var k in kids) k.Forget(); kids.Clear(); }
      // Children the game took away since the last picture.
      public void Weed() { for (int i = kids.Count - 1; i >= 0; i--) { var k = kids[i]; if (k.seen != Now && !ReferenceEquals(k.o.parent, o)) k.Drop(); } }
    }

    public static void Plain(Renderer r) { r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion; r.allowOcclusionWhenDynamic = false; }
    // One of the game's matrices (columns first, z south) as Unity's (z north).
    public static Matrix4x4 Turned(double[] e) { var m = new Matrix4x4(); m.m00 = (float)e[0]; m.m10 = (float)e[1]; m.m20 = -(float)e[2]; m.m30 = (float)e[3]; m.m01 = (float)e[4]; m.m11 = (float)e[5]; m.m21 = -(float)e[6]; m.m31 = (float)e[7]; m.m02 = -(float)e[8]; m.m12 = -(float)e[9]; m.m22 = (float)e[10]; m.m32 = -(float)e[11]; m.m03 = (float)e[12]; m.m13 = (float)e[13]; m.m23 = -(float)e[14]; m.m33 = (float)e[15]; return m; }

    // ---------- the walk ----------
    static void Walk(Obj3 o, Twin up, Transform holder, bool moved) {
      var w = o.Twin as Twin;
      if (!o.visible) { if (w != null) { w.seen = Now; w.Show(false); } return; }
      if (w == null) { o.Twin = w = new Twin(o, up, holder); moved = true; } else if (!ReferenceEquals(w.up, up)) { w.Join(up, holder); moved = true; }
      if (!w.on) { w.Show(true); moved = true; } w.seen = Now; Things++; moved = w.Place(moved); if (!w.Bad) try { w.Dress(); } catch (System.Exception e) { w.Bad = true; Show.Fault(e); } // one thing that cannot be drawn must not take the rest with it
      var k = o.kids; int n = k == null ? 0 : k.n;
      for (int i = 0; i < n; i++) Walk((Obj3)k.a[i].o, w, holder, moved); if (w.kids.Count > 0 && w.kids.Count != n) w.Weed(); }

    // Called for every picture the game asks for: its scene and the camera it is seen through.
    public static void Sync(Obj3 scene, Arr k) {
      Now++; Moved = Things = 0; Scene = scene as Three.Scene; if (!scenes.TryGetValue(scene, out var holder)) scenes[scene] = holder = new GameObject("scene").transform; if (shown != holder) { if (shown != null) shown.gameObject.SetActive(false); shown = holder; holder.gameObject.SetActive(true); }
      late.Clear(); Sun = null; Sky = null;
      for (int i = 0; i < k.n; i++) { var o = (Obj3)k.a[i].o; if (o is Three.Light) { if (o is Three.DirectionalLight s) Sun = s; else if (o is Three.HemisphereLight h) Sky = h; if (o.matrixAutoUpdate) o.updateMatrixWorld(); continue; } if (o.visible && (o.Mask & 1) != 0) Walk(o, null, holder, false); }
      foreach (var w in late) w.Bones();
      // Things at the top that were not among them: another world's, or gone for good.
      for (int i = roots.Count - 1; i >= 0; i--) { var w = roots[i]; if (w.seen != Now && w.on && w.t.parent == holder) w.Show(false); }
      for (int n = Mathf.Min(40, roots.Count); n > 0 && roots.Count > 0; n--) { if (++sweep >= roots.Count) sweep = 0; var w = roots[sweep]; if (w.seen != Now && w.o.parent == null) w.Drop(); } }

    // The game begins again: everything of the last one goes, its surfaces and pictures too. What was read from files stays, the next one asks for the same.
    public static void Clear() { for (int i = roots.Count - 1; i >= 0; i--) roots[i].Drop(); roots.Clear(); late.Clear(); foreach (var t in scenes.Values) if (t) Object.Destroy(t.gameObject); scenes.Clear(); shown = null; Sun = null; Sky = null; Scene = null; sweep = 0; Paint.Clear(); Pictures.Clear(); }

    // A world that was left behind: its Unity objects go, the game keeps its own. They are made again on the way back.
    public static void Leave() { for (int i = roots.Count - 1; i >= 0; i--) if (!roots[i].on && roots[i].seen < Now - 120) roots[i].Drop(); Resources.UnloadUnusedAssets(); }
  }
}
#endif

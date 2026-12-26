// The things in a scene, after three.js r170: objects and their places, meshes, many-of-one meshes, bones, cameras, lights.
// Nothing here draws. A Unity layer reads these objects: the matrices in matrixWorld, the shapes and materials, and what has changed.
using System;
using System.Collections.Generic;

namespace Wisp.Js {
  public static partial class Three {
    // Told when a shape, a material, a texture or an instanced mesh is thrown away, so whoever draws can let go of its own copy.
    public static Action<Native> Disposed;

    // Something others can listen to, as three's EventDispatcher.
    public abstract class Speaker : Thing {
      Dictionary<string, List<Fn>> heard;
      void Listen(string type, Fn f) { heard ??= new Dictionary<string, List<Fn>>(); if (!heard.TryGetValue(type, out var l)) heard[type] = l = new List<Fn>(); if (!l.Contains(f)) l.Add(f); }
      protected void Tell(string type, int with = -1, Val what = default) { if (heard == null || !heard.TryGetValue(type, out var l) || l.Count == 0) return; var e = new Obj().Put(N.type, type); if (with >= 0) e.Put(with, what); Tell(type, e); }
      void Tell(string type, Obj e) { if (heard == null || !heard.TryGetValue(type, out var l)) return; e.Put(N.target, this); foreach (var f in l.ToArray()) f.Call(this, e); e.Put(N.target, Val.Null); }
      protected Val Gone() { Tell("dispose"); Disposed?.Invoke(this); return default; }
      public override Val Do(int id, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) { switch (id) {
        case N.addEventListener: Listen(J.S(a), (Fn)b.o); return default; case N.removeEventListener: if (heard != null && heard.TryGetValue(J.S(a), out var l)) l.Remove((Fn)b.o); return default; case N.hasEventListener: return heard != null && heard.TryGetValue(J.S(a), out var m) && m.Contains((Fn)b.o); case N.dispatchEvent: { var e = (Obj)a.o; Tell(J.S(e.Get(N.type)), e); return default; }
      } return base.Do(id, n, a, b, c, d, all); }
    }

    public sealed class Layers : Thing {
      public int mask = 1; public bool test(Layers l) => (mask & l.mask) != 0;
      public override Val Get(int id) => id == N.mask ? (Val)(double)mask : base.Get(id); public override void Set(int id, Val v) { if (id == N.mask) mask = J.I(D(v)); else base.Set(id, v); } public override List<string> Keys() => Named("mask");
      public override Val Do(int id, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) { int bit = n > 0 && a.IsNum ? 1 << ((int)a.n & 31) : 0; switch (id) { case N.set: mask = bit; return default; case N.enable: mask |= bit; return default; case N.toggle: mask ^= bit; return default; case N.disable: mask &= ~bit; return default; case N.enableAll: mask = -1; return default; case N.disableAll: mask = 0; return default; case N.test: return test(As<Layers>(a)); case N.isEnabled: return (mask & bit) != 0; } return base.Do(id, n, a, b, c, d, all); }
    }

    static int objectIds;
    public class Object3D : Speaker {
      public readonly int id = objectIds++; string uuid; public string name = ""; public virtual string type => "Object3D";
      public object Twin; // what the drawing layer keeps for this one
      public Object3D parent; public Arr kids; public readonly Vector3 position = new Vector3(), scale = new Vector3(1, 1, 1); public readonly Euler rotation = new Euler(); public readonly Quaternion quaternion = new Quaternion(); Vector3 above;
      public readonly Matrix4 matrix = new Matrix4(), matrixWorld = new Matrix4(); Matrix4 modelView; Matrix3 normal; Layers layer; Val data, clips; public double renderOrder;
      public bool visible = true, castShadow, receiveShadow, frustumCulled = true, matrixAutoUpdate = true, matrixWorldAutoUpdate = true, matrixWorldNeedsUpdate;
      public Object3D() { Roll(); rotation.mate = quaternion; quaternion.mate = rotation; }
      public Arr children => kids ??= new Arr(new Val[2], 0); public Vector3 up => above ??= new Vector3(0, 1, 0); public Layers layers => layer ??= new Layers(); public int Mask => layer == null ? 1 : layer.mask;
      public Obj userData { get { if (data.o == null) data = new Obj(); return data.o as Obj; } } public Val Data => data; public bool Listed => kids != null && kids.n > 0; public string Uuid => uuid ??= Three.Uuid();
      internal virtual BufferGeometry Geo() => null; static readonly Vector3 p0 = new Vector3(), s0 = new Vector3(), t0 = new Vector3(), v0 = new Vector3(); static readonly Quaternion q0 = new Quaternion(), q1 = new Quaternion(); static readonly Matrix4 m0 = new Matrix4(), m1 = new Matrix4();

      // ---- where it is ----
      public void updateMatrix() { matrix.compose(position, quaternion, scale); matrixWorldNeedsUpdate = true; }
      void Place() { if (matrixWorldAutoUpdate) { if (parent == null) matrixWorld.copy(matrix); else matrixWorld.multiplyMatrices(parent.matrixWorld, matrix); } }
      public virtual void updateMatrixWorld(bool force = false) { if (matrixAutoUpdate) updateMatrix(); if (matrixWorldNeedsUpdate || force) { Place(); matrixWorldNeedsUpdate = false; force = true; } var k = kids; if (k != null) for (int i = 0, l = k.n; i < l; i++) ((Object3D)k.a[i].o).updateMatrixWorld(force); }
      public virtual void updateWorldMatrix(bool parents, bool children) { if (parents && parent != null) parent.updateWorldMatrix(true, false); if (matrixAutoUpdate) updateMatrix(); Place(); var k = kids; if (children && k != null) for (int i = 0, l = k.n; i < l; i++) ((Object3D)k.a[i].o).updateWorldMatrix(false, true); }
      public void applyMatrix4(Matrix4 m) { if (matrixAutoUpdate) updateMatrix(); matrix.premultiply(m); matrix.decompose(position, quaternion, scale); }
      public Object3D rotateOnAxis(Vector3 axis, double angle) { quaternion.multiply(q1.setFromAxisAngle(axis, angle)); return this; } public Object3D rotateOnWorldAxis(Vector3 axis, double angle) { quaternion.premultiply(q1.setFromAxisAngle(axis, angle)); return this; }
      public Object3D translateOnAxis(Vector3 axis, double d) { position.add(v0.copy(axis).applyQuaternion(quaternion).multiplyScalar(d)); return this; }
      public Vector3 localToWorld(Vector3 v) { updateWorldMatrix(true, false); return v.applyMatrix4(matrixWorld); } public Vector3 worldToLocal(Vector3 v) { updateWorldMatrix(true, false); return v.applyMatrix4(m1.copy(matrixWorld).invert()); }
      public void lookAt(double x, double y, double z) { t0.set(x, y, z); updateWorldMatrix(true, false); p0.setFromMatrixPosition(matrixWorld); if (this is Camera || this is Light) m1.lookAt(p0, t0, up); else m1.lookAt(t0, p0, up); quaternion.setFromRotationMatrix(m1); if (parent != null) { m1.extractRotation(parent.matrixWorld); q1.setFromRotationMatrix(m1); quaternion.premultiply(q1.invert()); } }
      public Vector3 getWorldPosition(Vector3 t) { updateWorldMatrix(true, false); return t.setFromMatrixPosition(matrixWorld); } public Quaternion getWorldQuaternion(Quaternion t) { updateWorldMatrix(true, false); matrixWorld.decompose(p0, t, s0); return t; } public Vector3 getWorldScale(Vector3 t) { updateWorldMatrix(true, false); matrixWorld.decompose(p0, q0, t); return t; }
      public virtual Vector3 getWorldDirection(Vector3 t) { updateWorldMatrix(true, false); var e = matrixWorld.e; return t.set(e[8], e[9], e[10]).normalize(); }

      // ---- who it belongs to ----
      public Object3D add(Val v) { if (ReferenceEquals(v.o, this)) { J.Say("Object3D.add: an object cannot be its own child"); return this; } if (!(v.o is Object3D o)) { J.Say("Object3D.add: not an object: " + J.S(v)); return this; } o.removeFromParent(); o.parent = this; children.Add(o); o.Tell("added"); Tell("childadded", N.child, o); return this; }
      public Object3D remove(Val v) { var k = kids; if (k == null || !(v.o is Object3D o)) return this; int at = -1; for (int i = 0; i < k.n; i++) if (ReferenceEquals(k.a[i].o, o)) { at = i; break; } if (at < 0) return this; o.parent = null; Array.Copy(k.a, at + 1, k.a, at, k.n - at - 1); k.a[--k.n] = default; o.Tell("removed"); Tell("childremoved", N.child, o); return this; }
      public Object3D removeFromParent() { parent?.remove(this); return this; } public Object3D clear() { if (kids != null) foreach (var v in kids.ToArgs()) remove(v); return this; }
      Object3D attach(Object3D o) { updateWorldMatrix(true, false); var m = new Matrix4().copy(matrixWorld).invert(); if (o.parent != null) { o.parent.updateWorldMatrix(true, false); m.multiply(o.parent.matrixWorld); } o.applyMatrix4(m); o.removeFromParent(); o.parent = this; children.Add(o); o.updateWorldMatrix(false, true); o.Tell("added"); Tell("childadded", N.child, o); return this; }
      public void traverse(Action<Object3D> f) { f(this); var k = kids; if (k != null) for (int i = 0, l = k.n; i < l; i++) ((Object3D)k.a[i].o).traverse(f); } public void traverse(Fn f, bool seen = false) { if (seen && !visible) return; f.Call(default, this); var k = kids; if (k != null) for (int i = 0, l = k.n; i < l; i++) ((Object3D)k.a[i].o).traverse(f, seen); }
      Object3D Seek(int what, in Val v) { if (J.Eq(Get(what), v)) return this; var k = kids; if (k != null) for (int i = 0; i < k.n; i++) { var r = ((Object3D)k.a[i].o).Seek(what, v); if (r != null) return r; } return null; } public Object3D getObjectByName(string s) => Seek(N.name, s);

      // ---- copies ----
      protected virtual Object3D Blank() => new Object3D(); public virtual Object3D clone(bool deep = true) => Blank().copy(this, deep);
      public virtual Object3D copy(Object3D s, bool deep = true) { name = s.name; if (s.above != null || above != null) up.copy(s.up); position.copy(s.position); if (rotation.order != s.rotation.order) rotation.order = s.rotation.order; quaternion.copy(s.quaternion); scale.copy(s.scale); matrix.copy(s.matrix); matrixWorld.copy(s.matrixWorld); matrixAutoUpdate = s.matrixAutoUpdate; matrixWorldAutoUpdate = s.matrixWorldAutoUpdate; matrixWorldNeedsUpdate = s.matrixWorldNeedsUpdate;
        if (s.layer != null || layer != null) layers.mask = s.Mask; visible = s.visible; castShadow = s.castShadow; receiveShadow = s.receiveShadow; frustumCulled = s.frustumCulled; renderOrder = s.renderOrder; clips = s.clips.o is Arr a ? a.Slice(0, a.n) : default(Val); data = s.data.o == null ? default : Lib.JSON_parse(Lib.JSON_stringify(s.data)); if (deep && s.kids != null) for (int i = 0; i < s.kids.n; i++) add(((Object3D)s.kids.a[i].o).clone()); return this; }

      // ---- by name ----
      public override Val Get(int k) { switch (k) {
        case N.position: return position; case N.rotation: return rotation; case N.scale: return scale; case N.visible: return visible; case N.children: return children; case N.userData: if (data.o == null) data = new Obj(); return data; case N.parent: return parent != null ? parent : Val.Null; case N.quaternion: return quaternion; case N.matrixWorld: return matrixWorld; case N.matrix: return matrix; case N.name: return name; case N.type: return type; case N.id: return id; case N.uuid: return Uuid; case N.up: return up; case N.layers: return layers;
        case N.renderOrder: return renderOrder; case N.castShadow: return castShadow; case N.receiveShadow: return receiveShadow; case N.frustumCulled: return frustumCulled; case N.matrixAutoUpdate: return matrixAutoUpdate; case N.matrixWorldAutoUpdate: return matrixWorldAutoUpdate; case N.matrixWorldNeedsUpdate: return matrixWorldNeedsUpdate; case N.animations: if (clips.o == null) clips = J.A0(); return clips; case N.modelViewMatrix: return modelView ??= new Matrix4(); case N.normalMatrix: return normal ??= new Matrix3(); case N.isObject3D: return true;
      } return base.Get(k); }
      public override void Set(int k, Val v) { switch (k) {
        case N.visible: visible = J.T(v); return; case N.children: kids = As<Arr>(v); return; case N.userData: data = v; return; case N.parent: parent = v.o as Object3D; return; case N.name: name = J.S(v); return; case N.renderOrder: renderOrder = D(v); return; case N.castShadow: castShadow = J.T(v); return; case N.receiveShadow: receiveShadow = J.T(v); return; case N.frustumCulled: frustumCulled = J.T(v); return;
        case N.matrixAutoUpdate: matrixAutoUpdate = J.T(v); return; case N.matrixWorldAutoUpdate: matrixWorldAutoUpdate = J.T(v); return; case N.matrixWorldNeedsUpdate: matrixWorldNeedsUpdate = J.T(v); return; case N.animations: clips = v; return; case N.layers: layer = As<Layers>(v); return; case N.uuid: uuid = J.S(v); return;
        case N.position: case N.rotation: case N.quaternion: case N.scale: throw new JsError($"'{Names.Of(k)}' of an object cannot be replaced, only copied into"); case N.matrix: matrix.copy(As<Matrix4>(v)); return; case N.matrixWorld: matrixWorld.copy(As<Matrix4>(v)); return; case N.up: above = As<Vector3>(v); return;
      } base.Set(k, v); }
      public override List<string> Keys() => Named("isObject3D", "uuid", "name", "type", "parent", "children", "up", "position", "rotation", "quaternion", "scale", "matrix", "matrixWorld", "matrixAutoUpdate", "matrixWorldAutoUpdate", "matrixWorldNeedsUpdate", "layers", "visible", "castShadow", "receiveShadow", "frustumCulled", "renderOrder", "animations", "userData");
      protected override bool Can(int k) => k == N.toJSON || k == N.add || k == N.remove || k == N.clone || k == N.copy || k == N.traverse || k == N.lookAt || k == N.updateMatrixWorld;
      static Val Each(Object3D o, bool add, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) { if (all != null) foreach (var v in all) { if (add) o.add(v); else o.remove(v); } else for (int i = 0; i < n; i++) { var v = i == 0 ? a : i == 1 ? b : i == 2 ? c : d; if (add) o.add(v); else o.remove(v); } return o; }
      public override Val Do(int k, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) { switch (k) {
        case N.add: return n == 1 ? add(a) : Each(this, true, n, a, b, c, d, all); case N.remove: return n == 1 ? remove(a) : Each(this, false, n, a, b, c, d, all); case N.removeFromParent: return removeFromParent(); case N.clear: return clear(); case N.attach: return attach(As<Object3D>(a)); case N.traverse: traverse(As<Fn>(a)); return default; case N.traverseVisible: traverse(As<Fn>(a), true); return default; case N.traverseAncestors: for (var o = parent; o != null; o = o.parent) As<Fn>(a).Call(default, o); return default;
        case N.updateMatrix: updateMatrix(); return default; case N.updateMatrixWorld: updateMatrixWorld(J.T(a)); return default; case N.updateWorldMatrix: updateWorldMatrix(J.T(a), J.T(b)); return default; case N.lookAt: if (a.o is Obj) { var v = V3(a); lookAt(v.x, v.y, v.z); } else lookAt(D(a), D(b), D(c)); return default; case N.getWorldPosition: return getWorldPosition(As<Vector3>(a)); case N.getWorldQuaternion: return getWorldQuaternion(As<Quaternion>(a)); case N.getWorldScale: return getWorldScale(As<Vector3>(a)); case N.getWorldDirection: return getWorldDirection(As<Vector3>(a));
        case N.localToWorld: return localToWorld(As<Vector3>(a)); case N.worldToLocal: return worldToLocal(As<Vector3>(a)); case N.rotateX: quaternion.multiply(q1.setFromAxisAngle(v0.set(1, 0, 0), D(a))); return this; case N.rotateY: quaternion.multiply(q1.setFromAxisAngle(v0.set(0, 1, 0), D(a))); return this; case N.rotateZ: quaternion.multiply(q1.setFromAxisAngle(v0.set(0, 0, 1), D(a))); return this; case N.rotateOnAxis: return rotateOnAxis(V3(a), D(b)); case N.rotateOnWorldAxis: return rotateOnWorldAxis(V3(a), D(b));
        case N.translateOnAxis: return translateOnAxis(V3(a), D(b)); case N.translateX: return translateOnAxis(new Vector3(1.0, 0, 0), D(a)); case N.translateY: return translateOnAxis(new Vector3(0.0, 1, 0), D(a)); case N.translateZ: return translateOnAxis(new Vector3(0.0, 0, 1), D(a)); case N.applyMatrix4: applyMatrix4(As<Matrix4>(a)); return default; case N.applyQuaternion: quaternion.premultiply(As<Quaternion>(a)); return this;
        case N.setRotationFromAxisAngle: quaternion.setFromAxisAngle(V3(a), D(b)); return default; case N.setRotationFromEuler: quaternion.setFromEuler(As<Euler>(a)); return default; case N.setRotationFromMatrix: quaternion.setFromRotationMatrix(As<Matrix4>(a)); return default; case N.setRotationFromQuaternion: quaternion.copy(As<Quaternion>(a)); return default;
        case N.getObjectByName: return Or(Seek(N.name, a)); case N.getObjectById: return Or(Seek(N.id, a)); case N.getObjectByProperty: return Or(Seek(Names.Id(J.S(a)), b)); case N.clone: return clone(a.o == null || J.T(a)); case N.copy: return copy(As<Object3D>(a), b.o == null || J.T(b)); case N.toJSON: return new Obj().Put(N.type, type).Put(N.name, name);
      } return base.Do(k, n, a, b, c, d, all); }
      static Val Or(Object3D o) => o != null ? (Val)o : default;
    }
    public sealed class Group : Object3D { public override string type => "Group"; protected override Object3D Blank() => new Group(); public override Val Get(int k) => k == N.isGroup ? Val.True : base.Get(k); }
    public sealed class Bone : Object3D { public override string type => "Bone"; protected override Object3D Blank() => new Bone(); public override Val Get(int k) => k == N.isBone ? Val.True : base.Get(k); }

    // ---- things with a shape and a surface ----
    public abstract class Drawable : Object3D {
      public BufferGeometry geometry; public Val material; protected Drawable(BufferGeometry g, Val m) { geometry = g; material = m; } internal override BufferGeometry Geo() => geometry;
      // The surface of one group of the shape (a mesh may have a list of materials).
      public Material Surface(int i = 0) => material.o is Arr a ? i < a.n ? a.a[i].o as Material : null : material.o as Material;
      public override Object3D copy(Object3D s, bool deep = true) { base.copy(s, deep); if (s is Drawable o) { material = o.material.o is Arr a ? a.Slice(0, a.n) : o.material; geometry = o.geometry; } return this; }
      public override Val Get(int k) => k == N.geometry ? geometry != null ? geometry : default(Val) : k == N.material ? material : base.Get(k); public override void Set(int k, Val v) { if (k == N.geometry) geometry = v.o as BufferGeometry; else if (k == N.material) material = v; else base.Set(k, v); }
      public override List<string> Keys() { var r = base.Keys(); r.Add("geometry"); r.Add("material"); return r; }
      protected static BufferGeometry G(in Val g) => g.o == null ? new BufferGeometry() : As<BufferGeometry>(g);
    }
    public class Mesh : Drawable {
      public Mesh(Val geometry = default, Val material = default) : base(G(geometry), material.o == null ? new MeshBasicMaterial() : material) { }
      public override string type => "Mesh"; protected override Object3D Blank() => new Mesh();
      public virtual Vector3 getVertexPosition(int i, Vector3 t) => t.fromBufferAttribute(geometry.Attribute(N.position), i);
      public override Val Get(int k) => k == N.isMesh ? Val.True : base.Get(k); public override Val Do(int k, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) { if (k == N.getVertexPosition) return getVertexPosition((int)D(a), As<Vector3>(b)); if (k == N.updateMorphTargets) return default; return base.Do(k, n, a, b, c, d, all); }
    }
    public class Line : Drawable { public Line(Val geometry = default, Val material = default) : base(G(geometry), material.o == null ? new LineBasicMaterial() : material) { } public override string type => "Line"; protected override Object3D Blank() => new Line(); public override Val Get(int k) => k == N.isLine ? Val.True : base.Get(k); }
    public sealed class LineLoop : Line { public LineLoop(Val geometry = default, Val material = default) : base(geometry, material) { } public override string type => "LineLoop"; protected override Object3D Blank() => new LineLoop(); public override Val Get(int k) => k == N.isLineLoop ? Val.True : base.Get(k); }
    public sealed class LineSegments : Line { public LineSegments(Val geometry = default, Val material = default) : base(geometry, material) { } public override string type => "LineSegments"; protected override Object3D Blank() => new LineSegments(); public override Val Get(int k) => k == N.isLineSegments ? Val.True : base.Get(k); }
    public sealed class Points : Drawable { public Points(Val geometry = default, Val material = default) : base(G(geometry), material.o == null ? new PointsMaterial() : material) { } public override string type => "Points"; protected override Object3D Blank() => new Points(); public override Val Get(int k) => k == N.isPoints ? Val.True : base.Get(k); }
    public sealed class Sprite : Drawable {
      static BufferGeometry card; static BufferGeometry Card() { if (card != null) return card; card = new BufferGeometry(); var b = new InterleavedBuffer(new F32(J.A(-0.5, -0.5, 0, 0, 0, 0.5, -0.5, 0, 1, 0, 0.5, 0.5, 0, 1, 1, -0.5, 0.5, 0, 0, 1)), 5); card.setIndex(J.A(0, 1, 2, 0, 2, 3)); card.setAttribute(N.position, new InterleavedBufferAttribute(b, 3, 0, false)); card.setAttribute(N.uv, new InterleavedBufferAttribute(b, 2, 3, false)); return card; }
      public Vector2 center = new Vector2(0.5, 0.5); public Sprite(Val material = default) : base(Card(), material.o == null ? new SpriteMaterial() : material) { } public override string type => "Sprite"; protected override Object3D Blank() => new Sprite();
      public override Object3D copy(Object3D s, bool deep = true) { var g = geometry; base.copy(s, deep); geometry = g; if (s is Sprite p) { center.copy(p.center); material = p.material; } return this; } public override Val Get(int k) => k == N.isSprite ? Val.True : k == N.center ? center : base.Get(k); public override void Set(int k, Val v) { if (k == N.center) center = As<Vector2>(v); else base.Set(k, v); }
    }

    public sealed class InstancedMesh : Mesh {
      public Attr instanceMatrix, instanceColor; public int count; public Box3 boundingBox; public Sphere boundingSphere; static readonly Matrix4 one = new Matrix4(); static readonly Box3 box = new Box3(); static readonly Sphere ball = new Sphere();
      public InstancedMesh(Val geometry = default, Val material = default, Val count = default) : base(geometry, material) { double n = D(count); this.count = double.IsNaN(n) ? 0 : (int)n; var a = new float[this.count * 16]; for (int i = 0; i < a.Length; i += 16) a[i] = a[i + 5] = a[i + 10] = a[i + 15] = 1; instanceMatrix = new InstancedBufferAttribute(new F32(0) { a = a, n = a.Length }, 16); }
      public override string type => "Mesh"; protected override Object3D Blank() => new InstancedMesh();
      static float[] Row(Attr a) => ((a as BufferAttribute)?.array as F32)?.a ?? throw new JsError("the numbers of this instanced mesh are gone (or are not floats)");
      public Matrix4 getMatrixAt(int i, Matrix4 m) { var a = Row(instanceMatrix); var e = m.e; int at = i * 16; if (at < 0 || at + 16 > a.Length) for (int j = 0; j < 16; j++) e[j] = double.NaN; else for (int j = 0; j < 16; j++) e[j] = a[at + j]; return m; }
      public void setMatrixAt(int i, Matrix4 m) { var a = Row(instanceMatrix); var e = m.e; int at = i * 16; if (at >= 0 && at + 16 <= a.Length) for (int j = 0; j < 16; j++) a[at + j] = (float)e[j]; }
      public void setColorAt(int i, Color c) { if (instanceColor == null) { var w = new F32(instanceMatrix.count * 3); for (int j = 0; j < w.n; j++) w.a[j] = 1; instanceColor = new InstancedBufferAttribute(w, 3); } var a = Row(instanceColor); int at = i * 3; if (at >= 0 && at + 3 <= a.Length) { a[at] = (float)c.r; a[at + 1] = (float)c.g; a[at + 2] = (float)c.b; } }
      public Color getColorAt(int i, Color c) { var a = Row(instanceColor); c.r = a[i * 3]; c.g = a[i * 3 + 1]; c.b = a[i * 3 + 2]; return c; }
      public void computeBoundingBox() { boundingBox ??= new Box3(); var g = geometry.Bounds(); boundingBox.makeEmpty(); var m = new Matrix4(); for (int i = 0; i < count; i++) boundingBox.union(box.copy(g).applyMatrix4(getMatrixAt(i, m))); }
      public void computeBoundingSphere() { boundingSphere ??= new Sphere(); var g = geometry.Ball(); boundingSphere.makeEmpty(); var m = new Matrix4(); for (int i = 0; i < count; i++) boundingSphere.union(ball.copy(g).applyMatrix4(getMatrixAt(i, m))); }
      internal Box3 Bounds() { if (boundingBox == null) computeBoundingBox(); return boundingBox; } public Sphere Ball() { if (boundingSphere == null) computeBoundingSphere(); return boundingSphere; }
      public override Object3D copy(Object3D s, bool deep = true) { base.copy(s, deep); if (s is InstancedMesh o) { ((BufferAttribute)instanceMatrix).copy((BufferAttribute)o.instanceMatrix); if (o.instanceColor != null) instanceColor = o.instanceColor.Twin(); count = o.count; if (o.boundingBox != null) boundingBox = o.boundingBox.clone(); if (o.boundingSphere != null) boundingSphere = o.boundingSphere.clone(); } return this; }
      public override Val Get(int k) { switch (k) { case N.count: return count; case N.instanceMatrix: return instanceMatrix; case N.instanceColor: return instanceColor != null ? instanceColor : Val.Null; case N.boundingBox: return boundingBox != null ? boundingBox : Val.Null; case N.boundingSphere: return boundingSphere != null ? boundingSphere : Val.Null; case N.isInstancedMesh: return true; case N.morphTexture: return Val.Null; } return base.Get(k); }
      public override void Set(int k, Val v) { switch (k) { case N.count: count = J.I(D(v)); return; case N.instanceMatrix: instanceMatrix = As<Attr>(v); return; case N.instanceColor: instanceColor = v.o as Attr; return; case N.boundingBox: boundingBox = v.o as Box3; return; case N.boundingSphere: boundingSphere = v.o as Sphere; return; } base.Set(k, v); }
      public override Val Do(int k, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) { switch (k) { case N.getMatrixAt: getMatrixAt((int)D(a), As<Matrix4>(b)); return default; case N.setMatrixAt: setMatrixAt((int)D(a), As<Matrix4>(b)); return default; case N.setColorAt: setColorAt((int)D(a), As<Color>(b)); return default; case N.getColorAt: getColorAt((int)D(a), As<Color>(b)); return default; case N.computeBoundingBox: computeBoundingBox(); return default; case N.computeBoundingSphere: computeBoundingSphere(); return default; case N.dispose: Gone(); return this; } return base.Do(k, n, a, b, c, d, all); }
    }

    // ---- bones ----
    public sealed class Skeleton : Thing {
      string uuid; public Arr bones, boneInverses; public F32 boneMatrices; Val boneTexture = Val.Null; static readonly Matrix4 m = new Matrix4(), one = new Matrix4();
      public Skeleton(Val bones = default, Val inverses = default) { Roll(); var b = bones.o == null ? new Arr(new Val[0]) : As<Arr>(bones); this.bones = b.Slice(0, b.n); boneInverses = inverses.o == null ? new Arr(new Val[0]) : As<Arr>(inverses); boneMatrices = new F32(b.n * 16);
        if (boneInverses.n == 0) calculateInverses(); else if (b.n != boneInverses.n) { J.Say("Skeleton: the number of inverse matrices does not match the bones"); boneInverses = new Arr(new Val[b.n], 0); for (int i = 0; i < b.n; i++) boneInverses.Add(new Matrix4()); } }
      public Object3D Bone(int i) => bones.a[i].o as Object3D; public Matrix4 Inverse(int i) => (Matrix4)boneInverses.a[i].o;
      public void calculateInverses() { boneInverses.n = 0; for (int i = 0; i < bones.n; i++) { var k = new Matrix4(); if (Bone(i) is Object3D b) k.copy(b.matrixWorld).invert(); boneInverses.Add(k); } }
      public void pose() { for (int i = 0; i < bones.n; i++) if (Bone(i) is Object3D b) b.matrixWorld.copy(Inverse(i)).invert(); for (int i = 0; i < bones.n; i++) if (Bone(i) is Object3D b) { if (b.parent is Bone p) { b.matrix.copy(p.matrixWorld).invert(); b.matrix.multiply(b.matrixWorld); } else b.matrix.copy(b.matrixWorld); b.matrix.decompose(b.position, b.quaternion, b.scale); } }
      // The matrix of every bone, ready for a shader: what three works out just before it draws.
      public void update() { var to = boneMatrices.a; for (int i = 0; i < bones.n; i++) { m.multiplyMatrices(Bone(i) is Object3D b ? b.matrixWorld : one, Inverse(i)); for (int j = 0; j < 16; j++) to[i * 16 + j] = (float)m.e[j]; } }
      public Skeleton clone() => new Skeleton(bones, boneInverses);
      public override Val Get(int k) { switch (k) { case N.bones: return bones; case N.boneInverses: return boneInverses; case N.boneMatrices: return boneMatrices; case N.boneTexture: return boneTexture; case N.uuid: return uuid ??= Uuid(); } return base.Get(k); }
      public override void Set(int k, Val v) { switch (k) { case N.bones: bones = As<Arr>(v); return; case N.boneInverses: boneInverses = As<Arr>(v); return; case N.boneMatrices: boneMatrices = As<F32>(v); return; case N.boneTexture: boneTexture = v; return; case N.uuid: uuid = J.S(v); return; } base.Set(k, v); }
      public override List<string> Keys() => Named("uuid", "bones", "boneInverses", "boneMatrices", "boneTexture"); protected override bool Can(int k) => k == N.dispose || k == N.clone;
      public override Val Do(int k, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) { switch (k) { case N.clone: return clone(); case N.update: update(); return default; case N.pose: pose(); return default; case N.calculateInverses: calculateInverses(); return default; case N.computeBoneTexture: return this; case N.dispose: boneTexture = Val.Null; Disposed?.Invoke(this); return default; case N.getBoneByName: for (int i = 0; i < bones.n; i++) if (Bone(i)?.name == J.S(a)) return bones.a[i]; return default; } return base.Do(k, n, a, b, c, d, all); }
    }

    public sealed class SkinnedMesh : Mesh {
      public string bindMode = "attached"; public readonly Matrix4 bindMatrix = new Matrix4(), bindMatrixInverse = new Matrix4(); public Skeleton skeleton; public Box3 boundingBox; public Sphere boundingSphere;
      public SkinnedMesh(Val geometry = default, Val material = default) : base(geometry, material) { } public override string type => "SkinnedMesh"; protected override Object3D Blank() => new SkinnedMesh();
      public void bind(Skeleton s, Matrix4 m = null) { skeleton = s; if (m == null) { updateMatrixWorld(true); s.calculateInverses(); m = matrixWorld; } bindMatrix.copy(m); bindMatrixInverse.copy(m).invert(); }
      public override void updateMatrixWorld(bool force = false) { base.updateMatrixWorld(force); if (bindMode == "attached") bindMatrixInverse.copy(matrixWorld).invert(); else if (bindMode == "detached") bindMatrixInverse.copy(bindMatrix).invert(); }
      static readonly Matrix4 m = new Matrix4(); static readonly Vector3 q = new Vector3();
      public Vector3 applyBoneTransform(int i, Vector3 v) { Attr si = geometry.Attribute(N.skinIndex), sw = geometry.Attribute(N.skinWeight); double bx, by, bz; q.copy(v).applyMatrix4(bindMatrix); bx = q.x; by = q.y; bz = q.z; v.set(0, 0, 0); for (int j = 0; j < 4; j++) { double w = j == 0 ? sw.getX(i) : j == 1 ? sw.getY(i) : j == 2 ? sw.getZ(i) : sw.getW(i); if (w != 0) { int k = (int)(j == 0 ? si.getX(i) : j == 1 ? si.getY(i) : j == 2 ? si.getZ(i) : si.getW(i)); m.multiplyMatrices(skeleton.Bone(k).matrixWorld, skeleton.Inverse(k)); v.addScaledVector(q.set(bx, by, bz).applyMatrix4(m), w); } } return v.applyMatrix4(bindMatrixInverse); }
      public override Vector3 getVertexPosition(int i, Vector3 t) { base.getVertexPosition(i, t); return applyBoneTransform(i, t); }
      public void computeBoundingBox() { boundingBox ??= new Box3(); boundingBox.makeEmpty(); int n = geometry.Attribute(N.position).count; var v = new Vector3(); for (int i = 0; i < n; i++) boundingBox.expandByPoint(getVertexPosition(i, v)); } public void computeBoundingSphere() { boundingSphere ??= new Sphere(); boundingSphere.makeEmpty(); int n = geometry.Attribute(N.position).count; var v = new Vector3(); for (int i = 0; i < n; i++) boundingSphere.expandByPoint(getVertexPosition(i, v)); }
      internal Box3 Bounds() { if (boundingBox == null) computeBoundingBox(); return boundingBox; }
      public void normalizeSkinWeights() { var a = geometry.Attribute(N.skinWeight); for (int i = 0, l = a.count; i < l; i++) { double x = a.getX(i), y = a.getY(i), z = a.getZ(i), w = a.getW(i), s = 1.0 / (Math.Abs(x) + Math.Abs(y) + Math.Abs(z) + Math.Abs(w)); if (s != Inf) a.setXYZW(i, x * s, y * s, z * s, w * s); else a.setXYZW(i, 1, 0, 0, 0); } }
      public override Object3D copy(Object3D s, bool deep = true) { base.copy(s, deep); if (s is SkinnedMesh o) { bindMode = o.bindMode; bindMatrix.copy(o.bindMatrix); bindMatrixInverse.copy(o.bindMatrixInverse); skeleton = o.skeleton; if (o.boundingBox != null) boundingBox = o.boundingBox.clone(); if (o.boundingSphere != null) boundingSphere = o.boundingSphere.clone(); } return this; }
      public override Val Get(int k) { switch (k) { case N.skeleton: return skeleton != null ? skeleton : default(Val); case N.bindMode: return bindMode; case N.bindMatrix: return bindMatrix; case N.bindMatrixInverse: return bindMatrixInverse; case N.boundingBox: return boundingBox != null ? boundingBox : Val.Null; case N.boundingSphere: return boundingSphere != null ? boundingSphere : Val.Null; case N.isSkinnedMesh: return true; } return base.Get(k); }
      public override void Set(int k, Val v) { switch (k) { case N.skeleton: skeleton = v.o as Skeleton; return; case N.bindMode: bindMode = J.S(v); return; case N.boundingBox: boundingBox = v.o as Box3; return; case N.boundingSphere: boundingSphere = v.o as Sphere; return; } base.Set(k, v); }
      public override Val Do(int k, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) { switch (k) { case N.bind: bind(As<Skeleton>(a), b.o == null ? null : As<Matrix4>(b)); return default; case N.pose: skeleton.pose(); return default; case N.normalizeSkinWeights: normalizeSkinWeights(); return default; case N.computeBoundingBox: computeBoundingBox(); return default; case N.computeBoundingSphere: computeBoundingSphere(); return default; case N.applyBoneTransform: return applyBoneTransform((int)D(a), As<Vector3>(b)); } return base.Do(k, n, a, b, c, d, all); }
    }

    // SkeletonUtils.clone: a copy of a rigged model whose meshes follow the copied bones.
    public static Val clone(Val source) {
      var from = As<Object3D>(source); var to = from.clone(); var twin = new Dictionary<Object3D, Object3D>(); var back = new List<KeyValuePair<Object3D, Object3D>>();
      void Walk(Object3D a, Object3D b) { twin[a] = b; back.Add(new KeyValuePair<Object3D, Object3D>(a, b)); for (int i = 0; i < a.children.n; i++) Walk((Object3D)a.kids.a[i].o, (Object3D)b.kids.a[i].o); } Walk(from, to);
      foreach (var p in back) if (p.Value is SkinnedMesh m) { var s = (SkinnedMesh)p.Key; m.skeleton = s.skeleton.clone(); m.bindMatrix.copy(s.bindMatrix); var bones = new Arr(new Val[s.skeleton.bones.n]); for (int i = 0; i < bones.n; i++) bones.a[i] = twin.TryGetValue(s.skeleton.Bone(i), out var b) ? b : default(Val); m.skeleton.bones = bones; m.bind(m.skeleton, m.bindMatrix); }
      return to;
    }

    // ---- cameras ----
    public class Camera : Object3D {
      public readonly Matrix4 matrixWorldInverse = new Matrix4(), projectionMatrix = new Matrix4(), projectionMatrixInverse = new Matrix4(); public override string type => "Camera"; protected override Object3D Blank() => new Camera(); public override Object3D clone(bool deep = true) => Blank().copy(this);
      public override Object3D copy(Object3D s, bool deep = true) { base.copy(s, deep); if (s is Camera c) { matrixWorldInverse.copy(c.matrixWorldInverse); projectionMatrix.copy(c.projectionMatrix); projectionMatrixInverse.copy(c.projectionMatrixInverse); } return this; }
      public override Vector3 getWorldDirection(Vector3 t) => base.getWorldDirection(t).negate(); public override void updateMatrixWorld(bool force = false) { base.updateMatrixWorld(force); matrixWorldInverse.copy(matrixWorld).invert(); } public override void updateWorldMatrix(bool parents, bool children) { base.updateWorldMatrix(parents, children); matrixWorldInverse.copy(matrixWorld).invert(); }
      public virtual void updateProjectionMatrix() { }
      public override Val Get(int k) { switch (k) { case N.matrixWorldInverse: return matrixWorldInverse; case N.projectionMatrix: return projectionMatrix; case N.projectionMatrixInverse: return projectionMatrixInverse; case N.isCamera: return true; } return base.Get(k); } public override Val Do(int k, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) { if (k == N.updateProjectionMatrix) { updateProjectionMatrix(); return default; } return base.Do(k, n, a, b, c, d, all); }
    }
    public sealed class PerspectiveCamera : Camera {
      public double fov, aspect, near, far, zoom = 1, focus = 10, filmGauge = 35, filmOffset; public PerspectiveCamera(Val fov = default, Val aspect = default, Val near = default, Val far = default) { this.fov = D(fov, 50); this.aspect = D(aspect, 1); this.near = D(near, 0.1); this.far = D(far, 2000); updateProjectionMatrix(); }
      const double Rad = Math.PI / 180; public override string type => "PerspectiveCamera"; protected override Object3D Blank() => new PerspectiveCamera(); double Film => filmGauge / Max(aspect, 1);
      public override void updateProjectionMatrix() { double top = near * Math.Tan(Rad * 0.5 * fov) / zoom, height = 2 * top, width = aspect * height, left = -0.5 * width; if (filmOffset != 0) left += near * filmOffset / (filmGauge * Min(aspect, 1)); projectionMatrix.makePerspective(left, left + width, top, top - height, near, far); projectionMatrixInverse.copy(projectionMatrix).invert(); }
      public override Object3D copy(Object3D s, bool deep = true) { base.copy(s, deep); if (s is PerspectiveCamera c) { fov = c.fov; zoom = c.zoom; near = c.near; far = c.far; focus = c.focus; aspect = c.aspect; filmGauge = c.filmGauge; filmOffset = c.filmOffset; } return this; }
      public override Val Get(int k) { switch (k) { case N.fov: return fov; case N.aspect: return aspect; case N.near: return near; case N.far: return far; case N.zoom: return zoom; case N.focus: return focus; case N.filmGauge: return filmGauge; case N.filmOffset: return filmOffset; case N.view: return Val.Null; case N.isPerspectiveCamera: return true; } return base.Get(k); }
      public override void Set(int k, Val v) { switch (k) { case N.fov: fov = D(v); return; case N.aspect: aspect = D(v); return; case N.near: near = D(v); return; case N.far: far = D(v); return; case N.zoom: zoom = D(v); return; case N.focus: focus = D(v); return; case N.filmGauge: filmGauge = D(v); return; case N.filmOffset: filmOffset = D(v); return; } base.Set(k, v); }
      public override Val Do(int k, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) { switch (k) { case N.getEffectiveFOV: return 180 / Math.PI * 2 * Math.Atan(Math.Tan(Rad * 0.5 * fov) / zoom); case N.setFocalLength: fov = 180 / Math.PI * 2 * Math.Atan(0.5 * Film / D(a)); updateProjectionMatrix(); return default; case N.getFocalLength: return 0.5 * Film / Math.Tan(Rad * 0.5 * fov); } return base.Do(k, n, a, b, c, d, all); }
    }
    public sealed class OrthographicCamera : Camera {
      public double left, right, top, bottom, near, far, zoom = 1; public OrthographicCamera(Val left = default, Val right = default, Val top = default, Val bottom = default, Val near = default, Val far = default) { this.left = D(left, -1); this.right = D(right, 1); this.top = D(top, 1); this.bottom = D(bottom, -1); this.near = D(near, 0.1); this.far = D(far, 2000); updateProjectionMatrix(); }
      public override string type => "OrthographicCamera"; protected override Object3D Blank() => new OrthographicCamera(); public override void updateProjectionMatrix() { double dx = (right - left) / (2 * zoom), dy = (top - bottom) / (2 * zoom), cx = (right + left) / 2, cy = (top + bottom) / 2; projectionMatrix.makeOrthographic(cx - dx, cx + dx, cy + dy, cy - dy, near, far); projectionMatrixInverse.copy(projectionMatrix).invert(); }
      public override Object3D copy(Object3D s, bool deep = true) { base.copy(s, deep); if (s is OrthographicCamera c) { left = c.left; right = c.right; top = c.top; bottom = c.bottom; near = c.near; far = c.far; zoom = c.zoom; } return this; }
      public override Val Get(int k) { switch (k) { case N.left: return left; case N.right: return right; case N.top: return top; case N.bottom: return bottom; case N.near: return near; case N.far: return far; case N.zoom: return zoom; case N.view: return Val.Null; case N.isOrthographicCamera: return true; } return base.Get(k); }
      public override void Set(int k, Val v) { switch (k) { case N.left: left = D(v); return; case N.right: right = D(v); return; case N.top: top = D(v); return; case N.bottom: bottom = D(v); return; case N.near: near = D(v); return; case N.far: far = D(v); return; case N.zoom: zoom = D(v); return; } base.Set(k, v); }
    }

    // ---- lights ----
    public abstract class Light : Object3D {
      public Color color; public double intensity; protected Light(Val color, Val intensity) { this.color = new Color(color); this.intensity = D(intensity, 1); }
      public override Object3D copy(Object3D s, bool deep = true) { base.copy(s, deep); if (s is Light l) { color.copy(l.color); intensity = l.intensity; } return this; } public override Val Get(int k) => k == N.color ? color : k == N.intensity ? intensity : k == N.isLight ? Val.True : base.Get(k); public override void Set(int k, Val v) { if (k == N.color) color = As<Color>(v); else if (k == N.intensity) intensity = D(v); else base.Set(k, v); }
      public override Val Do(int k, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) => k == N.dispose ? Gone() : base.Do(k, n, a, b, c, d, all);
    }
    public sealed class DirectionalLight : Light {
      public Object3D target; public LightShadow shadow; public DirectionalLight(Val color = default, Val intensity = default) : base(color, intensity) { position.set(0, 1, 0); updateMatrix(); target = new Object3D(); shadow = new LightShadow(new OrthographicCamera(-5, 5, 5, -5, 0.5, 500)); }
      public override string type => "DirectionalLight"; protected override Object3D Blank() => new DirectionalLight(); public override Object3D copy(Object3D s, bool deep = true) { base.copy(s); if (s is DirectionalLight l) { target = l.target.clone(); shadow = l.shadow.clone(); } return this; }
      public override Val Get(int k) => k == N.target ? target : k == N.shadow ? shadow : k == N.isDirectionalLight ? Val.True : base.Get(k); public override void Set(int k, Val v) { if (k == N.target) target = As<Object3D>(v); else if (k == N.shadow) shadow = As<LightShadow>(v); else base.Set(k, v); }
    }
    public sealed class HemisphereLight : Light {
      public Color groundColor; public HemisphereLight(Val sky = default, Val ground = default, Val intensity = default) : base(sky, intensity) { position.set(0, 1, 0); updateMatrix(); groundColor = new Color(ground); }
      public override string type => "HemisphereLight"; protected override Object3D Blank() => new HemisphereLight(); public override Object3D copy(Object3D s, bool deep = true) { base.copy(s, deep); if (s is HemisphereLight l) groundColor.copy(l.groundColor); return this; } public override Val Get(int k) => k == N.groundColor ? groundColor : k == N.isHemisphereLight ? Val.True : base.Get(k); public override void Set(int k, Val v) { if (k == N.groundColor) groundColor = As<Color>(v); else base.Set(k, v); }
    }
    public sealed class LightShadow : Thing {
      public Camera camera; public double intensity = 1, bias, normalBias, radius = 1, blurSamples = 8; public Vector2 mapSize = new Vector2(512, 512); public readonly Matrix4 matrix = new Matrix4(); public bool autoUpdate = true, needsUpdate; Val map = Val.Null; public LightShadow(Camera c) { camera = c; }
      // Where the shadow is seen from, and the matrix that takes a point to its place in the shadow picture (0 to 1).
      public void updateMatrices(DirectionalLight l) { camera.position.setFromMatrixPosition(l.matrixWorld); var t = l.target.matrixWorld.e; camera.lookAt(t[12], t[13], t[14]); camera.updateMatrixWorld(); matrix.set(0.5, 0, 0, 0.5, 0, 0.5, 0, 0.5, 0, 0, 0.5, 0.5, 0, 0, 0, 1); matrix.multiply(new Matrix4().multiplyMatrices(camera.projectionMatrix, camera.matrixWorldInverse)); }
      public LightShadow clone() { var s = new LightShadow((Camera)camera.clone()) { intensity = intensity, bias = bias, radius = radius }; s.mapSize.copy(mapSize); return s; }
      public override Val Get(int k) { switch (k) { case N.camera: return camera; case N.intensity: return intensity; case N.bias: return bias; case N.normalBias: return normalBias; case N.radius: return radius; case N.blurSamples: return blurSamples; case N.mapSize: return mapSize; case N.map: return map; case N.matrix: return matrix; case N.autoUpdate: return autoUpdate; case N.needsUpdate: return needsUpdate; } return base.Get(k); }
      public override void Set(int k, Val v) { switch (k) { case N.camera: camera = As<Camera>(v); return; case N.intensity: intensity = D(v); return; case N.bias: bias = D(v); return; case N.normalBias: normalBias = D(v); return; case N.radius: radius = D(v); return; case N.blurSamples: blurSamples = D(v); return; case N.mapSize: mapSize = As<Vector2>(v); return; case N.map: map = v; return; case N.autoUpdate: autoUpdate = J.T(v); return; case N.needsUpdate: needsUpdate = J.T(v); return; } base.Set(k, v); }
      public override Val Do(int k, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) { switch (k) { case N.updateMatrices: updateMatrices(As<DirectionalLight>(a)); return default; case N.clone: return clone(); case N.dispose: return default; } return base.Do(k, n, a, b, c, d, all); }
    }

    // ---- the scene ----
    public sealed class Scene : Object3D {
      public Val background = Val.Null, environment = Val.Null, fog = Val.Null, overrideMaterial = Val.Null; public double backgroundBlurriness, backgroundIntensity = 1, environmentIntensity = 1; readonly Euler backTurn = new Euler(), envTurn = new Euler(); public override string type => "Scene"; protected override Object3D Blank() => new Scene();
      static Val Twin(in Val v) => J.NN(v) ? ((Obj)v.o).Do(N.clone, 0, default, default, default, default, null) : Val.Null;
      public override Object3D copy(Object3D s, bool deep = true) { base.copy(s, deep); if (s is Scene o) { if (J.NN(o.background)) background = Twin(o.background); if (J.NN(o.environment)) environment = Twin(o.environment); if (J.NN(o.fog)) fog = Twin(o.fog); if (J.NN(o.overrideMaterial)) overrideMaterial = Twin(o.overrideMaterial); backgroundBlurriness = o.backgroundBlurriness; backgroundIntensity = o.backgroundIntensity; environmentIntensity = o.environmentIntensity; backTurn.copy(o.backTurn); envTurn.copy(o.envTurn); } return this; }
      public override Val Get(int k) { switch (k) { case N.background: return background; case N.environment: return environment; case N.fog: return fog; case N.overrideMaterial: return overrideMaterial; case N.backgroundBlurriness: return backgroundBlurriness; case N.backgroundIntensity: return backgroundIntensity; case N.environmentIntensity: return environmentIntensity; case N.backgroundRotation: return backTurn; case N.environmentRotation: return envTurn; case N.isScene: return true; } return base.Get(k); }
      public override void Set(int k, Val v) { switch (k) { case N.background: background = v; return; case N.environment: environment = v; return; case N.fog: fog = v; return; case N.overrideMaterial: overrideMaterial = v; return; case N.backgroundBlurriness: backgroundBlurriness = D(v); return; case N.backgroundIntensity: backgroundIntensity = D(v); return; case N.environmentIntensity: environmentIntensity = D(v); return; } base.Set(k, v); }
    }
    public sealed class Fog : Thing {
      public string name = ""; public Color color; public double near, far; public Fog(Val color = default, Val near = default, Val far = default) { this.color = new Color(color); this.near = D(near, 1); this.far = D(far, 1000); }
      public override Val Get(int k) { switch (k) { case N.color: return color; case N.near: return near; case N.far: return far; case N.name: return name; case N.isFog: return true; } return base.Get(k); } public override void Set(int k, Val v) { switch (k) { case N.color: color = As<Color>(v); return; case N.near: near = D(v); return; case N.far: far = D(v); return; case N.name: name = J.S(v); return; } base.Set(k, v); }
      public override Val Do(int k, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) => k == N.clone ? new Fog(color, near, far) : base.Do(k, n, a, b, c, d, all);
    }
  }
}

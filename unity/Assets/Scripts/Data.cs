// Reads world.bytes, the file unity/tools/export.cjs writes: shapes, materials, places, clips and the lie of the land.
// Shapes, nodes, trees and clips are already mirrored into Unity's space. Isles, colliders, platforms, ramps and spots are in the
// browser game's coordinates (z to the south), which is how the game logic thinks; see Space.cs.
#if !WISP_GAME // the small first version; the full game does this another way
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace Wisp {
  public class MatDef { public string kind; public Color color, emissive; public float opacity, rough, metal; public bool dbl, add, transparent; public float[] extra; }
  public class Skin { public int[] bones; public Matrix4x4[] inv; }
  public class Geo { public Mesh mesh; public Skin skin; }
  public class StaticDef { public string kind; public bool shadow, dbl; public Color emissive; public int geo; }
  public struct Placing { public Vector3 pos, scale; public Quaternion rot; public Color color; }
  public class TreeDef { public int mat, near, far; public bool leaf; public Placing[] at; }
  public class GrassPatch { public int n; public Vector3 min, max; public byte[] raw; } // 12 bytes a blade: place (3 x 16 bits), turn (16), height, colour (3)
  public class NodeDef { public string name; public int parent, geo, mat, order; public Vector3 pos, scale; public Quaternion rot; public byte flags;
    public bool Visible => (flags & 1) != 0; public bool Casts => (flags & 2) != 0; public bool Sprite => (flags & 4) != 0; public bool Skinned => (flags & 8) != 0; }
  public class Track { public string node; public int prop, n; public Vector4[] v; } // prop: 0 place, 1 turn, 2 size
  public class ClipDef { public string name; public float dur; public int n; public Track[] tracks; }
  public class Isle { public string id, level; public float cx, cy, cz, R, S, seed, wob, half; public int n; public float[] h; }
  public class Col { public float x, z, r, top, bottom; public bool camOnly; }
  public class Plat { public float x, z, r, top, bottom, vx, vy, vz, bounce, bounceT; public bool solid = true; }
  public class Ramp { public Vector3 a, b; public float w; }

  public static class Data {
    public static readonly List<MatDef> Mats = new List<MatDef>(); public static readonly List<Geo> Geos = new List<Geo>(); public static readonly List<StaticDef> Statics = new List<StaticDef>();
    public static readonly List<TreeDef> Trees = new List<TreeDef>(); public static readonly List<GrassPatch> Grass = new List<GrassPatch>(); public static readonly Dictionary<string, NodeDef[]> Prefabs = new Dictionary<string, NodeDef[]>();
    public static readonly Dictionary<string, ClipDef> Clips = new Dictionary<string, ClipDef>(); public static readonly List<(int geo, float k)> Horizon = new List<(int, float)>();
    public static readonly List<Isle> Isles = new List<Isle>(); public static readonly List<Col> Cols = new List<Col>(); public static readonly List<Plat> Plats = new List<Plat>(); public static readonly List<Ramp> Ramps = new List<Ramp>();
    public static readonly Dictionary<string, Vector3[]> Spots = new Dictionary<string, Vector3[]>();
    public static Vector3 Spot(string k, int i = 0) => Spots[k][i];

    static BinaryReader r;
    static float F() => r.ReadSingle(); static int I() => r.ReadInt32(); static Vector3 V() { float x = F(), y = F(), z = F(); return new Vector3(x, y, z); }
    static Quaternion Q() { float x = F(), y = F(), z = F(), w = F(); return new Quaternion(x, y, z, w); } static Color C() { float a = F(), b = F(), c = F(); return new Color(a, b, c, 1); }
    static string Str() => Encoding.UTF8.GetString(r.ReadBytes(I()));

    static readonly VertexAttributeDescriptor[] Layout = { new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm16, 4),
      new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.Float16, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float16, 4) };

    static bool loaded; public static void Load() { if (loaded) return; loaded = true;
      if (Mats.Count > 0) return; var asset = Resources.Load<TextAsset>("world"); byte[] all;
      using (var z = new GZipStream(new MemoryStream(asset.bytes), CompressionMode.Decompress)) using (var m = new MemoryStream()) { z.CopyTo(m); all = m.ToArray(); }
      Resources.UnloadAsset(asset); r = new BinaryReader(new MemoryStream(all));
      if (Str() != "WISP1") throw new Exception("world.bytes is not what this version reads");
      for (int n = I(); n > 0; n--) { var m = new MatDef { kind = Str(), color = C(), emissive = C(), opacity = F(), rough = F(), metal = F() }; int f = r.ReadByte(); m.dbl = (f & 1) != 0; m.add = (f & 2) != 0; m.transparent = (f & 4) != 0; m.extra = new float[I()]; for (int i = 0; i < m.extra.Length; i++) m.extra[i] = F(); Mats.Add(m); }
      for (int n = I(); n > 0; n--) Geos.Add(ReadGeo());
      for (int n = I(); n > 0; n--) { var s = new StaticDef { kind = Str() }; int f = r.ReadByte(); s.shadow = (f & 1) != 0; s.dbl = (f & 2) != 0; s.emissive = C(); s.geo = I(); Statics.Add(s); }
      for (int n = I(); n > 0; n--) { var t = new TreeDef { mat = I(), near = I(), far = I(), leaf = r.ReadByte() == 1 }; t.at = new Placing[I()]; for (int i = 0; i < t.at.Length; i++) { var p = new Placing { pos = V() }; p.rot = Q(); p.scale = V(); p.color = C(); t.at[i] = p; } Trees.Add(t); }
      for (int n = I(); n > 0; n--) { var g = new GrassPatch { n = I(), min = V(), max = V() }; g.raw = r.ReadBytes(g.n * 12); Grass.Add(g); }
      for (int n = I(); n > 0; n--) { string name = Str(); var a = new NodeDef[I()]; for (int i = 0; i < a.Length; i++) { var d = new NodeDef { name = Str(), parent = I(), pos = V() }; d.rot = Q(); d.scale = V(); d.geo = I(); d.mat = I(); d.flags = r.ReadByte(); d.order = I(); a[i] = d; } Prefabs[name] = a; }
      for (int n = I(); n > 0; n--) { var c = new ClipDef { name = Str(), dur = F(), n = I() }; c.tracks = new Track[I()]; for (int i = 0; i < c.tracks.Length; i++) { var t = new Track { node = Str(), prop = r.ReadByte(), n = I() }; t.v = new Vector4[t.n]; for (int k = 0; k < t.n; k++) { t.v[k].x = F(); t.v[k].y = F(); t.v[k].z = F(); if (t.prop == 1) t.v[k].w = F(); } c.tracks[i] = t; } Clips[c.name] = c; }
      for (int n = I(); n > 0; n--) { int g = I(); Horizon.Add((g, F())); }
      for (int n = I(); n > 0; n--) { var s = new Isle { id = Str(), level = Str(), cx = F(), cy = F(), cz = F(), R = F(), S = F(), seed = F(), wob = F(), n = I(), half = F() }; s.h = new float[s.n * s.n]; Buffer.BlockCopy(r.ReadBytes(s.h.Length * 4), 0, s.h, 0, s.h.Length * 4); Isles.Add(s); }
      for (int n = I(); n > 0; n--) Cols.Add(new Col { x = F(), z = F(), r = F(), top = F(), bottom = F(), camOnly = r.ReadByte() == 1 });
      for (int n = I(); n > 0; n--) Plats.Add(new Plat { x = F(), z = F(), r = F(), top = F(), bottom = F() });
      for (int n = I(); n > 0; n--) Ramps.Add(new Ramp { a = V(), b = V(), w = F() });
      for (int n = I(); n > 0; n--) { string k = Str(); var a = new Vector3[I()]; for (int i = 0; i < a.Length; i++) a[i] = V(); Spots[k] = a; }
      if (r.BaseStream.Position != all.Length) throw new Exception("world.bytes: " + (all.Length - r.BaseStream.Position) + " bytes left over"); r = null;
    }

    static Geo ReadGeo() {
      int n = I(), ni = I(); bool wide = r.ReadByte() == 1, skin = r.ReadByte() == 1; var v = r.ReadBytes(n * 36); var ix = r.ReadBytes(ni * (wide ? 4 : 2)); var m = new Mesh(); var g = new Geo { mesh = m }; var fmt = wide ? IndexFormat.UInt32 : IndexFormat.UInt16;
      if (!skin) {
        m.SetVertexBufferParams(n, Layout); m.SetVertexBufferData(v, 0, 0, v.Length, 0, MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds);
        m.SetIndexBufferParams(ni, fmt); if (wide) { var a = new uint[ni]; Buffer.BlockCopy(ix, 0, a, 0, ix.Length); m.SetIndexBufferData(a, 0, 0, ni); } else { var a = new ushort[ni]; Buffer.BlockCopy(ix, 0, a, 0, ix.Length); m.SetIndexBufferData(a, 0, 0, ni); }
        m.subMeshCount = 1; m.SetSubMesh(0, new SubMeshDescriptor(0, ni)); m.RecalculateBounds(); return g; }
      // a body: Unity wants plain numbers for anything it bends
      var pos = new Vector3[n]; var nor = new Vector3[n]; var col = new Color[n]; var uv = new Vector4[n]; for (int i = 0; i < n; i++) { int o = i * 36; pos[i] = new Vector3(BitConverter.ToSingle(v, o), BitConverter.ToSingle(v, o + 4), BitConverter.ToSingle(v, o + 8)); nor[i] = new Vector3(BitConverter.ToInt16(v, o + 12), BitConverter.ToInt16(v, o + 14), BitConverter.ToInt16(v, o + 16)) / 32767f;
        float H(int k) => Mathf.HalfToFloat(BitConverter.ToUInt16(v, o + 20 + k * 2)); col[i] = new Color(H(0), H(1), H(2), H(3)); uv[i] = new Vector4(H(4), H(5), H(6), H(7)); }
      var tri = new int[ni]; for (int i = 0; i < ni; i++) tri[i] = wide ? BitConverter.ToInt32(ix, i * 4) : BitConverter.ToUInt16(ix, i * 2);
      m.indexFormat = fmt; m.vertices = pos; m.normals = nor; m.colors = col; m.SetUVs(0, uv); m.triangles = tri;
      var ji = r.ReadBytes(n * 4); var bw = new BoneWeight[n]; for (int i = 0; i < n; i++) bw[i] = new BoneWeight { boneIndex0 = ji[i * 4], boneIndex1 = ji[i * 4 + 1], boneIndex2 = ji[i * 4 + 2], boneIndex3 = ji[i * 4 + 3], weight0 = F(), weight1 = F(), weight2 = F(), weight3 = F() }; m.boneWeights = bw;
      var s = new Skin { bones = new int[I()] }; for (int i = 0; i < s.bones.Length; i++) s.bones[i] = I(); s.inv = new Matrix4x4[s.bones.Length]; for (int i = 0; i < s.inv.Length; i++) { var q = new Matrix4x4(); for (int k = 0; k < 16; k++) q[k] = F(); s.inv[i] = q; }
      m.bindposes = s.inv; m.RecalculateBounds(); g.skin = s; return g;
    }
  }
}
#endif

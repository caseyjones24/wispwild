// The few sums a world is built from thousands of times over, written by hand: dice with a seed, the noise under every hill, and the grass.
// tools/translate/faster.json sends the game's own lines here. Each gives exactly what the JavaScript gives, number for number.
using System;
using System.Collections.Generic;

namespace Wisp.Js {
  // Dice that always fall the same way for the same seed: rng, rngf and mulberry in src/.
  public sealed class Dice { uint a; public Dice(uint seed) => a = seed; public double Next() { unchecked { a += 0x6D2B79F5; uint t = (a ^ (a >> 15)) * (1 | a); t = (t + (t ^ (t >> 7)) * (61 | t)) ^ t; return (t ^ (t >> 14)) / 4294967296.0; } } }

  public static partial class Lib {
    public static Val Quick_dice(Val seed) { var d = new Dice(unchecked((uint)J.I(J.N(seed)))); return new Fn((D0)(_ => d.Next())) { own = d }; }

    // hash2, vnoise and fbm of world.js
    static readonly double[] hx = Never(), hz = new double[16384], hv = new double[16384]; static double[] Never() { var a = new double[16384]; for (int i = 0; i < a.Length; i++) a[i] = double.NaN; return a; }
    static double Hash(double x, double z) { int k = unchecked((int)((uint)(J.I(x) * 73856093 ^ J.I(z) * 19349663) >> 7)) & 16383; if (hx[k] == x && hz[k] == z) return hv[k]; double s = Sin(x * 127.1 + z * 311.7) * 43758.5453; hx[k] = x; hz[k] = z; return hv[k] = s - Math.Floor(s); }
    public static double Quick_vnoise(double x, double z) { double xi = Math.Floor(x), zi = Math.Floor(z), fx = x - xi, fz = z - zi; fx = fx * fx * (3 - 2 * fx); fz = fz * fz * (3 - 2 * fz); double a = Hash(xi, zi), b = Hash(xi + 1, zi), c = Hash(xi, zi + 1), d = Hash(xi + 1, zi + 1); return a + (b - a) * fx + (c - a) * fz + (a - b - c + d) * fx * fz; }
    public static double Quick_fbm(double x, double z) { double v = 0, a = 0.5; for (int i = 0; i < 4; i++) { v += a * Quick_vnoise(x, z); x = x * 2.03 + 7.1; z = z * 2.03 + 3.7; a *= 0.5; } return v; }

    // The loop of growOne, with fieldAt and edgeR in it. The blades go straight into the lists the graphics chip takes, one for each square of `patch` paces,
    // in the order in which the squares got their first blade; makeGrass makes a mesh of each.
    sealed class Square { public float[] a = new float[512]; public int n; public double x0 = 1e9, y0 = 1e9, z0 = 1e9, x1 = -1e9, y1 = -1e9, z1 = -1e9; }
    public static Val Quick_grow(Val job, Val isl, Val world, Val patch) {
      double G(Val o, string k) => J.N(J.GetK(o, k)); var dice = (Dice)((Fn)J.GetK(job, "R").o).own; double S = G(job, "S"), n = G(job, "n"), count = G(job, "count"), P = J.N(patch), R = G(isl, "R"), wob = G(isl, "wob"), seed = G(isl, "seed"), s17 = seed * 1.7, cx = G(isl, "cx"), cy = G(isl, "cy"), cz = G(isl, "cz"), turf = J.T(J.GetK(isl, "turf")) ? G(isl, "turf") : 1;
      var f = J.GetK(isl, "field"); double NR = G(f, "NR"), NS = G(f, "NS"); float[] y = ((F32)J.GetK(f, "y").o).a, col = ((F32)J.GetK(f, "col").o).a, grow = ((F32)J.GetK(f, "grow").o).a; var wet = J.GetK(isl, "wet").o as Fn; var taken = J.GetK(world, "taken").o as Fn;
      var at = new Dictionary<long, Square>(); var all = new List<Square>();
      for (; n < count; n++) {
        double a = dice.Next() * 6.28, edge = R * (1 + wob * Sin(3 * a + s17) + wob * 0.6 * Sin(5 * a + s17 * 2.3) + wob * 0.4 * Sin(9 * a + s17 * 4.1)), r = Math.Sqrt(dice.Next()) * edge * 0.985, lx = Cos(a) * r, lz = Sin(a) * r;
        double k = r / edge, fi = Min(NR - 0.001, k * NR), fj = a / 6.283185307 * NS, i = Math.Floor(fi), j = Math.Floor(fj), u = fi - i, v = fj - j; int ring = (int)i, ns = (int)NS, j0 = (int)(j % NS), j1 = (int)((j + 1) % NS);
        int p0 = ring == 0 ? 0 : 1 + (ring - 1) * ns + j0, p1 = ring == 0 ? 0 : 1 + (ring - 1) * ns + j1, p2 = 1 + ring * ns + j0, p3 = 1 + ring * ns + j1; double w0 = (1 - u) * (1 - v), w1 = (1 - u) * v, w2 = u * (1 - v), w3 = u * v;
        if (dice.Next() > (double)grow[p0] * w0 + (double)grow[p1] * w1 + (double)grow[p2] * w2 + (double)grow[p3] * w3) continue;
        double X = cx + lx * S, Z = cz + lz * S; if (wet != null && J.T(wet.Call(isl, lx, lz)) || taken != null && J.T(taken.Call(world, X, Z))) continue;
        double tall = Quick_fbm(lx * 0.15 + 5, lz * 0.15 + seed), Y = cy + ((double)y[p0] * w0 + (double)y[p1] * w1 + (double)y[p2] * w2 + (double)y[p3] * w3) - 0.03, h = (0.24 + tall * 0.5 + dice.Next() * 0.16) * 1.1 * turf, ang = dice.Next() * 6.28;
        long key = ((long)Math.Floor(X / P) << 32) ^ (uint)(int)Math.Floor(Z / P); if (!at.TryGetValue(key, out var q)) { at[key] = q = new Square(); all.Add(q); } if (q.n * 8 == q.a.Length) System.Array.Resize(ref q.a, q.a.Length * 2);
        int o = q.n++ * 8; var b = q.a; p0 *= 3; p1 *= 3; p2 *= 3; p3 *= 3; b[o] = (float)X; b[o + 1] = (float)Y; b[o + 2] = (float)Z; b[o + 3] = (float)ang; b[o + 4] = (float)h; for (int c = 0; c < 3; c++) b[o + 5 + c] = (float)((double)col[p0 + c] * w0 + (double)col[p1 + c] * w1 + (double)col[p2 + c] * w2 + (double)col[p3 + c] * w3);
        if (X < q.x0) q.x0 = X; if (Y < q.y0) q.y0 = Y; if (Z < q.z0) q.z0 = Z; if (X > q.x1) q.x1 = X; if (Y + h > q.y1) q.y1 = Y + h; if (Z > q.z1) q.z1 = Z; }
      J.SetK(job, "n", n); var list = J.A0(); foreach (var q in all) { var a = new F32(0) { a = q.a, n = q.n * 8 }; System.Array.Resize(ref a.a, a.n); list.Add(new Obj().Put(N.n, q.n).Put(N.inst, a).Put(N.lo, J.A(q.x0, q.y0, q.z0)).Put(N.hi, J.A(q.x1, q.y1, q.z1))); } return list; }

    // Sculpt of beasts.js: a body that grows part by part, kept as plain numbers until `geo` makes a shape of it.
    public sealed class Body : Native { public float[] pos = new float[1536], nor = new float[1536], col = new float[1536]; public int[] idx = new int[2048]; public int n, k; // n numbers (three a corner), k entries of idx
      public void Room(int m, int i) { if (n + m > pos.Length) { int to = Math.Max(n + m, pos.Length * 2); System.Array.Resize(ref pos, to); System.Array.Resize(ref nor, to); System.Array.Resize(ref col, to); } if (k + i > idx.Length) System.Array.Resize(ref idx, Math.Max(k + i, idx.Length * 2)); } }
    public static Val Quick_body() => new Body(); static Body Raw(Val o) => (Body)((Obj)o.o).Get(N.raw).o;
    public static Val Quick_put(Val body, Val shape, Val color, Val matrix) {
      var g = (Three.BufferGeometry)shape.o; var P = g.Attribute(N.position); var Nn = g.Attribute(N.normal); var m = (Three.Matrix4)matrix.o; var nm = new Three.Matrix3().getNormalMatrix(m); var v = new Three.Vector3(); var paint = color.o as Fn; var one = color.o as Three.Color; bool flip = m.determinant() < 0; int n = P.count;
      var I = g.index?.Data; int k = I != null ? I.n : Math.Min(n, P.Data.n), b = flip ? 2 : 1, c = flip ? 1 : 2; var B = Raw(body); B.Room(n * 3, (k + 2) / 3 * 3); int o = B.n / 3, at = B.n; float[] pos = B.pos, nor = B.nor, col = B.col; var e = m.e; var f = nm.e;
      for (int i = 0; i < n; i++, at += 3) { double x = P.getX(i), y = P.getY(i), z = P.getZ(i); v.x = x; v.y = y; v.z = z; var q = one; if (paint != null) { q = (Three.Color)paint.Call(default, v).o; x = v.x; y = v.y; z = v.z; } col[at] = (float)q.r; col[at + 1] = (float)q.g; col[at + 2] = (float)q.b;
        double w = 1 / (e[3] * x + e[7] * y + e[11] * z + e[15]); pos[at] = (float)((e[0] * x + e[4] * y + e[8] * z + e[12]) * w); pos[at + 1] = (float)((e[1] * x + e[5] * y + e[9] * z + e[13]) * w); pos[at + 2] = (float)((e[2] * x + e[6] * y + e[10] * z + e[14]) * w);
        x = Nn.getX(i); y = Nn.getY(i); z = Nn.getZ(i); double s = f[0] * x + f[3] * y + f[6] * z, t = f[1] * x + f[4] * y + f[7] * z, u = f[2] * x + f[5] * y + f[8] * z, l = Math.Sqrt(s * s + t * t + u * u); l = 1 / (l == 0 || double.IsNaN(l) ? 1 : l); nor[at] = (float)(s * l); nor[at + 1] = (float)(t * l); nor[at + 2] = (float)(u * l); }
      B.n = at; var idx = B.idx; int j = B.k; if (I is U16 su) { var h = su.a; for (int i = 0; i < k; i += 3) { idx[j++] = o + h[i]; idx[j++] = o + h[i + b]; idx[j++] = o + h[i + c]; } }
      else for (int i = 0; i < k; i += 3) { idx[j++] = o + (I != null ? (int)I[i] : i); idx[j++] = o + (I != null ? (int)I[i + b] : i + b); idx[j++] = o + (I != null ? (int)I[i + c] : i + c); } B.k = j; return body; }
    // the last part joined to a body gets back the colors it was made with
    public static Val Quick_tail(Val body, Val part) { Body B = Raw(body), P = Raw(part); System.Array.Copy(P.col, 0, B.col, B.n - P.n, P.n); return body; }
    // Sculpt.shag: fur, tuft by tuft
    public static Val Quick_shag(Val body, Val at, Val r, Val many, Val length, Val wide, Val color, Val drop, Val keep, Val first) {
      double n = J.N(many), len = J.N(length), w = J.N(wide), droop = J.N(drop), seed = J.N(first); double Num(Val o, int i) => J.N(((Arr)o.o).a[i]); double c0 = Num(at, 0), c1 = Num(at, 1), c2 = Num(at, 2), r0 = Num(r, 0), r1 = Num(r, 1), r2 = Num(r, 2), s = seed * 7919 + 13; double R() { s = s * 16807 % 2147483647; return s / 2147483647; }
      var u = new Three.Vector3(); var may = keep.o as Fn; var paint = color.o as Fn; var one = paint == null ? new Three.Color(color) : null; var B = Raw(body); double In(double x, double y, double z) { double l = Math.Sqrt(x * x + y * y + z * z); return 1 / (l == 0 || double.IsNaN(l) ? 1 : l); }
      for (double i = 0; i < n; i++) { double y = 1 - 2 * (i + 0.5) / n, a = i * 2.39996, h = Math.Sqrt(1 - y * y); u.set(Cos(a) * h, y, Sin(a) * h); double j = R(); if (may != null && !J.T(may.Call(default, u))) continue;
        double bx = u.x * r0, by = u.y * r1, bz = u.z * r2, nx = u.x / r0, ny = u.y / r1, nz = u.z / r2, k = In(nx, ny, nz); nx *= k; ny *= k; nz *= k; double dx = 0, dy = -1, dz = -0.15, t = -(dx * nx + dy * ny + dz * nz); dx += nx * t; dy += ny * t; dz += nz * t; if (dx * dx + dy * dy + dz * dz < 1e-4) { dx = 0; dy = 0; dz = -1; } k = In(dx, dy, dz); dx *= k; dy *= k; dz *= k;
        double sx = dy * nz - dz * ny, sy = dz * nx - dx * nz, sz = dx * ny - dy * nx; k = In(sx, sy, sz); sx *= k; sy *= k; sz *= k; double L = len * (0.7 + 0.6 * j), W = w * (0.8 + 0.4 * R()); int o = B.n / 3; var tint = paint != null ? (Three.Color)paint.Call(default, u).o : one; double t1 = 0.78 + 0.1 * j, t2 = 1.02 + 0.22 * j, tr = tint.r, tg = tint.g, tb = tint.b; B.Room(15, 12);
        void Pt(double al, double ac, double up, double lit) { int p = B.n; B.pos[p] = (float)(bx + dx * al + sx * ac + nx * up + c0); B.pos[p + 1] = (float)(by + dy * al + sy * ac + ny * up + c1); B.pos[p + 2] = (float)(bz + dz * al + sz * ac + nz * up + c2);
          double q = ac / W * 0.9, x = nx + sx * q, yy = ny + sy * q, z = nz + sz * q, m = In(x, yy, z); B.nor[p] = (float)(x * m); B.nor[p + 1] = (float)(yy * m); B.nor[p + 2] = (float)(z * m); B.col[p] = (float)(tr * lit); B.col[p + 1] = (float)(tg * lit); B.col[p + 2] = (float)(tb * lit); B.n = p + 3; }
        Pt(-L * 0.25, 0, -0.02, t1); Pt(L * 0.25 * droop, -W, len * 0.1, t1); Pt(L * 0.25 * droop, W, len * 0.1, t1); Pt(L * droop, (R() - 0.5) * W, len * (1 - droop) + len * 0.22, t2); Pt(L * 0.3 * droop, 0, len * 0.32, 1);
        var I = B.idx; int e = B.k; I[e] = o; I[e + 1] = o + 1; I[e + 2] = o + 4; I[e + 3] = o; I[e + 4] = o + 4; I[e + 5] = o + 2; I[e + 6] = o + 1; I[e + 7] = o + 3; I[e + 8] = o + 4; I[e + 9] = o + 4; I[e + 10] = o + 3; I[e + 11] = o + 2; B.k = e + 12; } return body; }
    // Sculpt.geo: the shape itself
    public static Val Quick_geo(Val body) { var B = Raw(body); var g = new Three.BufferGeometry(); Val At(float[] from) { var f = new F32(B.n); System.Array.Copy(from, f.a, B.n); return new Three.Float32BufferAttribute(f, 3); } void On(int k, float[] from) => g.setAttribute(k, (Three.Attr)At(from).o); On(N.position, B.pos); On(N.normal, B.nor); On(N.color, B.col);
      bool wide = false; for (int i = 0; i < B.k && !wide; i++) wide = B.idx[i] >= 65535; if (wide) { var l = new U32(B.k); for (int i = 0; i < l.n; i++) l.a[i] = (uint)B.idx[i]; g.index = new Three.Uint32BufferAttribute(l, 1); } else { var l = new U16(B.k); for (int i = 0; i < l.n; i++) l.a[i] = (ushort)B.idx[i]; g.index = new Three.Uint16BufferAttribute(l, 1); } return g; }

    // Tind.link of tind.js: which tuft can light which, a few thousand of them, each against each
    public static Val Quick_link(Val cells, Val kinds, double near, double size) {
      var C = (Arr)cells.o; int n = C.n; var x = new double[n]; var y = new double[n]; var z = new double[n]; var reach = new double[n]; var kind = new string[n]; var nb = new Arr[n]; for (int i = 0; i < n; i++) { var c = (Obj)C.a[i].o; x[i] = J.N(c.Get(N.x)); y[i] = J.N(c.Get(N.y)); z[i] = J.N(c.Get(N.z)); kind[i] = string.Intern(J.S(c.Get(N.kind))); var r = J.GetK(J.GetK(kinds, kind[i]), "reach"); reach[i] = J.T(r) ? J.N(r) : 0; c.Put(N.nb, nb[i] = J.A0()); }
      for (int i = 0; i < n; i++) { double ax = x[i], ay = y[i], az = z[i]; string ka = kind[i]; for (int j = i + 1; j < n; j++) { double dx = x[j] - ax, dz = z[j] - az; if (Math.Abs(dx) > near + 3 || Math.Abs(dz) > near + 3 || Math.Abs(ay - y[j]) > 2.6) continue; string kb = kind[j]; if ((reach[i] != 0 || reach[j] != 0) && !ReferenceEquals(ka, kb)) continue;
        double d = Hypot(dx, dz), far = reach[i] != 0 ? reach[i] : near + (ka == "rick" || kb == "rick" ? 2 : 0) - (ka == "thatch" && kb == "thatch" ? 0.4 : 0); if (d > far || d < 0.01) continue;
        nb[i].Add(new Obj().Put(N.j, j).Put(N.x, dx / d).Put(N.z, dz / d).Put(N.d, Math.Max(1, d / size))); nb[j].Add(new Obj().Put(N.j, i).Put(N.x, -dx / d).Put(N.z, -dz / d).Put(N.d, Math.Max(1, d / size))); } } return default; }

    // `change` of soften.js: the sums that say how a prop was moved after it was made. True: it was not moved at all.
    public static bool Quick_fit(Val from, Val now, Val sx, Val sy) {
      Three.Attr a = (Three.Attr)from.o, b = (Three.Attr)now.o; Val[] X = ((Arr)sx.o).a, Y = ((Arr)sy.o).a; double[] x = new double[16], y = new double[16], h = { 0, 0, 0, 1 }, w = { 0, 0, 0, 1 }; bool same = true; int n = a.count;
      for (int i = 0; i < n; i++) { h[0] = a.getX(i); h[1] = a.getY(i); h[2] = a.getZ(i); w[0] = b.getX(i); w[1] = b.getY(i); w[2] = b.getZ(i); if (same && Math.Abs(h[0] - w[0]) + Math.Abs(h[1] - w[1]) + Math.Abs(h[2] - w[2]) > 1e-4) same = false; for (int c = 0; c < 4; c++) for (int r = 0; r < 4; r++) { x[c * 4 + r] += h[r] * h[c]; y[c * 4 + r] += w[r] * h[c]; } }
      for (int i = 0; i < 16; i++) { X[i] = x[i]; Y[i] = y[i]; } return same; }

    // The inner loop of `merge` in cast.js: one part of someone's clothes, copied into the whole.
    public static Val Quick_wear(Val pos, Val nor, Val col, Val points, Val normals, Val colours, Val tint, Val from, Val many, bool eye, double mk) {
      float[] p = ((F32)pos.o).a; sbyte[] q = ((I8)nor.o).a, ns = ((I8)normals.o).a; byte[] c = ((U8)col.o).a, cs = ((U8)colours.o).a; short[] ps = ((I16)points.o).a; double[] f = new double[3]; for (int j = 0; j < 3; j++) f[j] = J.N(((Arr)tint.o).a[j]); byte last = eye ? (byte)255 : unchecked((byte)J.I(mk)); int at = (int)J.N(from), m = (int)J.N(many);
      for (int i = 0; i < m; i++) { for (int j = 0; j < 3; j++) { p[(at + i) * 3 + j] = (float)(ps[i * 3 + j] / 10000.0); q[(at + i) * 4 + j] = ns[i * 3 + j]; c[(at + i) * 4 + j] = eye ? cs[i * 3 + j] : (byte)(int)Min(255, cs[i * 3 + j] * f[j]); } c[(at + i) * 4 + 3] = last; } return default; }

    // Tumbledown's boulders: the walls and rocks that any of them could touch in this turn, in their old order. `far` is more than a boulder can go in one turn; one that
    // comes back starts at its cradle, so those count too. All the walls of all the worlds stand in one list, and every boulder asked every one of them, several times a turn.
    static Site wx, wz, wr, bp, bc;
    public static Val Quick_around(Val walls, Val balls, double far) {
      double x0 = 1e300, x1 = -1e300, z0 = 1e300, z1 = -1e300; var b = (Arr)balls.o; for (int i = 0; i < b.n; i++) for (int k = 0; k < 2; k++) { var p = (Three.Vector3)(k == 0 ? J.Get(b.a[i], N.pos, ref bp) : J.Get(b.a[i], N.cradle, ref bc)).o; x0 = Math.Min(x0, p.x); x1 = Math.Max(x1, p.x); z0 = Math.Min(z0, p.z); z1 = Math.Max(z1, p.z); }
      x0 -= far; x1 += far; z0 -= far; z1 += far; var a = (Arr)walls.o; var near = new Arr(new Val[64], 0);
      for (int i = 0; i < a.n; i++) { var w = a.a[i]; double x = J.Gn(w, N.x, ref wx), r = J.Gn(w, N.r, ref wr); if (x + r < x0 || x - r > x1) continue; double z = J.Gn(w, N.z, ref wz); if (z + r < z0 || z - r > z1) continue; near.Add(w); } return near; }

    // Walls or platforms the player or the camera could touch: those within 45 paces of the player, in their old order. Looked up again when a tenth of a second
    // has gone by, when one was put up or taken down, and when he is suddenly somewhere else. Nothing in the game moves 40 paces in a tenth of a second but he.
    sealed class Nearby { public Arr near = new Arr(new Val[64], 0); public int n = -1; public double x, z, t; }
    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Arr, Nearby> rounds = new System.Runtime.CompilerServices.ConditionalWeakTable<Arr, Nearby>(); static Site nx, nz, nr, ncr;
    public static Val Quick_near(Val list, Val at, Val now) { double time = J.N(now);
      var a = (Arr)list.o; var p = (Three.Vector3)at.o; if (!rounds.TryGetValue(a, out var q)) rounds.Add(a, q = new Nearby()); double gone = time - q.t;
      if (q.n == a.n && gone >= 0 && gone < 0.1 && Math.Abs(p.x - q.x) < 6 && Math.Abs(p.z - q.z) < 6) return q.near;
      q.n = a.n; q.t = time; q.x = p.x; q.z = p.z; var near = q.near = new Arr(new Val[Math.Max(64, q.near.n + 8)], 0); // a new list: someone may still be walking through the last one
      for (int i = 0; i < a.n; i++) { var w = a.a[i]; double r = J.Gn(w, N.r, ref nr), dx = Math.Abs(J.Gn(w, N.x, ref nx) - p.x), far = 45; if (dx - r > far && !(((Obj)w.o).Has(N.cr))) continue; double c = J.Gn(w, N.cr, ref ncr); if (c > r) r = c; if (dx > far + r || Math.Abs(J.Gn(w, N.z, ref nz) - p.z) > far + r) continue; near.Add(w); } return near; }

    public static string Version = ""; public static string Quick_version() => Version; // shown on the start screen
    // The ground of every island (buildIsland in world.js) is the same every time, so it is worked out ahead of time and kept in Resources/ground.bytes, written by
    // tools/ground. Each has its place, colour and grass at every corner, then place and colour of its underside. `Mark` is what world.js was when it was made.
    // Every island is zipped by itself and only opened when its world is built.
    static byte[] groundAll; static readonly Dictionary<string, (int at, int len)> grounds = new Dictionary<string, (int, int)>(); public static string GroundMark = ""; public static System.IO.BinaryWriter Keep; public static int Kept; public static Fn AllGrounds;
    public static byte[] Grounds { set { grounds.Clear(); groundAll = value; if (value == null) return; using var r = new System.IO.BinaryReader(new System.IO.MemoryStream(value)); GroundMark = r.ReadString(); int n = r.ReadInt32(); while (n-- > 0) { string id = r.ReadString(); int len = r.ReadInt32(); grounds[id] = ((int)r.BaseStream.Position, len); r.BaseStream.Position += len; } } }
    public static Val Quick_grounds(Val all) { AllGrounds = all.o as Fn; return default; }
    public static Val Quick_ground(Val id, Val rings, Val sides) { if (Keep != null || !(id.o is string s) || !grounds.TryGetValue(s, out var g)) return default;
      var m = new System.IO.MemoryStream(); using (var z = new System.IO.Compression.DeflateStream(new System.IO.MemoryStream(groundAll, g.at, g.len), System.IO.Compression.CompressionMode.Decompress)) z.CopyTo(m); var b = m.GetBuffer(); int at = 0; int Int() { at += 4; return BitConverter.ToInt32(b, at - 4); }
      if (Int() != (int)J.N(rings) || Int() != (int)J.N(sides)) return default; F32 Next(bool fine) { var f = new F32(Int()); int q = f.n; var a = f.a; if (fine) { for (int k = 0; k < q; k++) a[k] = BitConverter.Int32BitsToSingle(b[at + k] | b[at + q + k] << 8 | b[at + q * 2 + k] << 16 | b[at + q * 3 + k] << 24); at += q * 4; } else { for (int k = 0; k < q; k++) a[k] = (b[at + k] | b[at + q + k] << 8) / 32768f; at += q * 2; } return f; }
      var o = new Obj().Put(N.pos, Next(true)).Put(N.col, Next(false)).Put(Names.Id("grow"), Next(false)).Put(Names.Id("up"), Next(true)).Put(Names.Id("uc"), Next(false)); return o; }
    public static Val Quick_keep(Val id, Val rings, Val sides, Val pos, Val col, Val grow, Val up, Val uc) { if (Keep == null) return default; Kept++; var m = new System.IO.MemoryStream(); using (var z = new System.IO.BinaryWriter(new System.IO.Compression.DeflateStream(m, System.IO.Compression.CompressionLevel.Optimal, true))) { z.Write((int)J.N(rings)); z.Write((int)J.N(sides));
        void Out(Val v, bool fine) { var f = new F32(v).a; z.Write(f.Length); for (int k = 0; k < (fine ? 32 : 16); k += 8) foreach (var x in f) z.Write((byte)((fine ? BitConverter.SingleToInt32Bits(x) : (int)Math.Round(Math.Max(0, Math.Min(1.99, x)) * 32768)) >> k)); }
        Out(pos, true); Out(col, false); Out(grow, false); Out(up, true); Out(uc, false); } Keep.Write((string)id.o); Keep.Write((int)m.Length); Keep.Write(m.ToArray()); return default; }
    public static Val Quick_heights(Val pos) { var p = (pos.o as F32 ?? new F32(pos)).a; var y = new F32(p.Length / 3); for (int i = 0; i < y.n; i++) y.a[i] = p[i * 3 + 1]; return y; }
    // the corners of its triangles
    public static Val Quick_rings(double rings, double sides) { int NR = (int)rings, NS = (int)sides, k = 0; var l = new uint[NS * 3 + (NR - 1) * NS * 6]; uint V(int i, int j) => (uint)(1 + (i - 1) * NS + j % NS); void T(uint a, uint b, uint c) { l[k++] = a; l[k++] = b; l[k++] = c; }
      for (int j = 0; j < NS; j++) T(0, V(1, j + 1), V(1, j)); for (int i = 1; i < NR; i++) for (int j = 0; j < NS; j++) { T(V(i, j), V(i, j + 1), V(i + 1, j)); T(V(i, j + 1), V(i + 1, j + 1), V(i + 1, j)); } return Corners(l); }
    public static Val Quick_skirt(double rows, double sides) { int NU = (int)rows, NS = (int)sides, n = 0; var l = new uint[NU * NS * 6]; uint V(int k, int j) => (uint)(k * NS + j % NS); void T(uint a, uint b, uint c) { l[n++] = a; l[n++] = b; l[n++] = c; }
      for (int k = 0; k < NU; k++) for (int j = 0; j < NS; j++) { T(V(k, j), V(k + 1, j), V(k, j + 1)); T(V(k, j + 1), V(k + 1, j), V(k + 1, j + 1)); } return Corners(l); }
    static Val Corners(uint[] l) { uint most = 0; foreach (var x in l) if (x > most) most = x; if (most >= 65535) { var w = new U32(0); w.a = l; w.n = l.Length; return new Three.Uint32BufferAttribute(w, 1); } var s = new U16(l.Length); for (int i = 0; i < l.Length; i++) s.a[i] = (ushort)l[i]; return new Three.Uint16BufferAttribute(s, 1); }

    // egg of beasts.js: most of every body that lives.
    // the skin of a limb, horn or neck (tube of beasts.js)
    public static Val Quick_tube(Val curve, Val steps, Val sides, Val rads, Val ring, Val pos, Val idx) { var cv = (Three.Curve)curve.o; int n = (int)J.N(steps), S = (int)J.N(sides), W = S + 1; var rd = (Arr)rads.o; var f = ring.o as Fn; Arr p = (Arr)pos.o, x = (Arr)idx.o; Three.Vector3 T = new Three.Vector3(), Q = new Three.Vector3(1, 0, 0), B = new Three.Vector3(), c = new Three.Vector3();
      var ca = new double[W]; var sa = new double[W]; for (int s = 0; s <= S; s++) { double a = (double)s / S * (Math.PI * 2); ca[s] = Cos(a); sa[s] = Sin(a); }
      p.Room((n + 1) * W * 3); x.Room(n * S * 6);
      for (int i = 0; i <= n; i++) { double t = (double)i / n, e = Math.Min(1, Math.Min(t, 1 - t) * n / 2); cv.Spot(t, c); cv.Tangent(t, T); Q.addScaledVector(T, -Q.dot(T)); if (Q.lengthSq() < 1e-6) Q.set(0, 0, 1).addScaledVector(T, -T.z); Q.normalize(); B.crossVectors(T, Q);
        double q = t * (rd.n - 1), k = Math.Min(rd.n - 2, Math.Floor(q)); double Rad(double at) => at >= 0 && at < rd.n ? J.N(rd.a[(int)at]) : double.NaN; double r = Rad(k) + (Rad(k + 1) - Rad(k)) * (q - k); r *= Math.Sqrt(1 - (1 - e) * (1 - e)) * 0.98 + 0.02; if (f != null) r *= J.N(f.Call(default, t));
        for (int s = 0; s <= S; s++) { p.Add(c.x + (Q.x * ca[s] + B.x * sa[s]) * r); p.Add(c.y + (Q.y * ca[s] + B.y * sa[s]) * r); p.Add(c.z + (Q.z * ca[s] + B.z * sa[s]) * r); } }
      for (int i = 0; i < n; i++) for (int s = 0; s < S; s++) { int a = i * W + s, b = a + W; x.Add(a); x.Add(a + 1); x.Add(b); x.Add(a + 1); x.Add(b + 1); x.Add(b); } return default; }
    public static Val Quick_egg(Val at, double rx, double ry, double rz, Val bend, Val squared) { double sq = J.N(squared); var p = ((F32)((Three.BufferAttribute)at.o).array).a; var f = bend.o as Fn; Three.Vector3 u = new Three.Vector3(), v = new Three.Vector3();
      for (int i = 0; i + 2 < p.Length; i += 3) { u.x = p[i]; u.y = p[i + 1]; u.z = p[i + 2]; double k = sq == 2 ? 1 : Math.Pow(Math.Pow(Math.Abs(u.x), sq) + Math.Pow(Math.Abs(u.y), sq) + Math.Pow(Math.Abs(u.z), sq), -1 / sq); v.x = u.x * k * rx; v.y = u.y * k * ry; v.z = u.z * k * rz; if (f != null) f.Call(default, v, u); p[i] = (float)v.x; p[i + 1] = (float)v.y; p[i + 2] = (float)v.z; } return default; }

    // How sharp the picture is, 0.55 to 1: Pace.cs decides, and `frame` in main.js sizes the picture by it.
    public static volatile float sharp = 1; public static double Sharp { get => sharp; set => sharp = (float)value; } public static double Quick_sharp() => Math.Round((double)sharp, 3);

    // Of everything in the scene, what this level can see at all (`frame` in main.js). Three lists take turns: Unity may still be drawing from the last one.
    static readonly Arr[] seen = { new Arr(new Val[1024], 0), new Arr(new Val[1024], 0), new Arr(new Val[1024], 0) }; static int seenAt;
    public static Val Quick_shown(Val all) { var a = (Arr)all.o; var to = seen[seenAt = (seenAt + 1) % 3]; int was = to.n; to.n = 0; for (int i = 0; i < a.n; i++) { var o = (Three.Object3D)a.a[i].o; if (o.visible && (o.Mask & 1) != 0) to.Add(a.a[i]); } if (was > to.n) System.Array.Clear(to.a, to.n, was - to.n); return to; }

    // One step of every spark (updateFx of fx.js). True: none is alight and none went out just now, so there is nothing new to draw.
    public static bool Quick_sparks(Val life, Val dat, Val drag, Val vel, Val grav, Val pos, Val size, Val most, double dt) {
      float[] l = ((F32)life.o).a, d = ((F32)dat.o).a, g = ((F32)drag.o).a, v = ((F32)vel.o).a, w = ((F32)grav.o).a, p = ((F32)pos.o).a, s = ((F32)size.o).a, m = ((F32)most.o).a; bool still = true;
      for (int i = 0; i < l.Length; i++) { if (l[i] <= 0) { if (d[i * 2 + 1] != 0) { d[i * 2 + 1] = 0; d[i * 2] = 0; still = false; } continue; }
        still = false; l[i] = (float)(l[i] - dt); double k = Math.Max(0, 1 - g[i] * dt); int j = i * 3; v[j] = (float)(v[j] * k); v[j + 2] = (float)(v[j + 2] * k); v[j + 1] = (float)(v[j + 1] * k - w[i] * dt);
        p[j] = (float)(p[j] + v[j] * dt); p[j + 1] = (float)(p[j + 1] + v[j + 1] * dt); p[j + 2] = (float)(p[j + 2] + v[j + 2] * dt); double t = Math.Max(0, (double)l[i] / m[i]); d[i * 2] = (float)(s[i] * (0.4 + 0.6 * t)); d[i * 2 + 1] = (float)Math.Min(1, t * 2.2); }
      return still; }
  }
}

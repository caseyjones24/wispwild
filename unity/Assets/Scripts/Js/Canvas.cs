// The browser's 2D canvas, as far as the game paints on one: the map, the key beside it, the weights over the pans, and every texture
// the game paints for itself. The picture is kept as bytes with plain (not premultiplied) see-through, top row first.
//
// How a shape is painted: its outline is cut into short straight pieces (`Outline`), each piece leaves its exact share of every pixel it
// crosses in `Ink`, and a running sum along each row then says how much of each pixel is covered. Strokes are turned into outlines first.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Wisp.Js {
  // The list of bytes in an ImageData: numbers are rounded and kept within 0 to 255, where a plain byte list cuts them off.
  public sealed class Clamped : TArr {
    public readonly byte[] a; public Clamped(int n) { this.n = n; a = new byte[n]; } public override TArr Blank(int n) => new Clamped(n); public override int Size => 1; public override Array Raw => a;
    public override double this[int i] { get => a[i]; set => a[i] = value > 0 ? value < 255 ? (byte)Math.Round(value) : (byte)255 : (byte)0; }
  }

  public sealed class Ctx2D : Native {
    // Gives the bytes of one of the game's font files by its name without ".ttf"; to be set before the first canvas is made: Regular, Italic, Medium, Bold, CapsMedium, CapsBold.
    public static Func<string, byte[]> FontFile;

    readonly El canvas; byte[] pixels = new byte[0]; int w = -1, h = -1, version;
    public Ctx2D(El canvas) { this.canvas = canvas; Fit(); }
    public byte[] Pixels { get { Fit(); return pixels; } } public int W { get { Fit(); return w; } } public int H { get { Fit(); return h; } }
    public int Version { get { Fit(); return version; } } // goes up when something was painted

    // ---- the state a canvas remembers, and save() puts aside ----
    struct Paint { public int r, g, b; public double a; public Grad grad; }
    struct State {
      public double a, b, c, d, e, f, alpha, width, miter, dashAt, blur, sx, sy, size; public Paint fill, stroke, shade; public int cap, join, align, line; public bool rough; public double[] dash; public Font font;
      public bool Even => b == 0 && c == 0 && a == d && a > 0; // moved and evenly scaled, not turned
      public bool Shaded => shade.a > 0 && (blur > 0 || sx != 0 || sy != 0);
    }
    State s; State[] kept = new State[4]; int depth; readonly Outline path = new Outline();
    const int Butt = 0, Round = 1, Square = 2, Miter = 0, Bevel = 2, Start = 0, Center = 1, End = 2, Alphabetic = 0, Middle = 1, Top = 2, Bottom = 3;

    void Fresh() { s = new State { a = 1, d = 1, alpha = 1, width = 1, miter = 10, font = Font.Of("10px sans-serif"), size = 10 }; s.fill.a = s.stroke.a = 1; depth = 0; path.Clear(); }
    // Setting the width or the height empties the picture. El can say so itself; a change of size is noticed here either way.
    public void Resized() { w = -1; Fit(); }
    void Fit() { int nw = Size(N.width, 300), nh = Size(N.height, 150); if (nw == w && nh == h) return; w = nw; h = nh; if (pixels.Length != w * h * 4) pixels = new byte[w * h * 4]; else Array.Clear(pixels, 0, pixels.Length); image = null; version++; Fresh(); }
    int Size(int id, int none) { var v = canvas.Get(id); double d = v.o == null ? none : J.N(v); return d >= 0 && d < 16384 ? (int)d : none; }

    public override Val Get(int id) { switch (id) { case N.canvas: return canvas; case N.globalAlpha: return s.alpha; case N.lineWidth: return s.width; } return base.Get(id); }
    public override void Set(int id, Val v) {
      Fit(); double x;
      switch (id) {
        case N.fillStyle: Style(ref s.fill, v); return; case N.strokeStyle: Style(ref s.stroke, v); return; case N.shadowColor: Style(ref s.shade, v); return;
        case N.globalAlpha: x = J.N(v); if (x >= 0 && x <= 1) s.alpha = x; return; case N.lineWidth: x = J.N(v); if (x > 0 && x < 1e9) s.width = x; return; case N.miterLimit: x = J.N(v); if (x > 0) s.miter = x; return; case N.lineDashOffset: s.dashAt = J.N(v); return;
        case N.shadowBlur: x = J.N(v); if (x >= 0) s.blur = x; return; case N.shadowOffsetX: s.sx = J.N(v); return; case N.shadowOffsetY: s.sy = J.N(v); return;
        case N.lineCap: switch (J.S(v)) { case "butt": s.cap = Butt; break; case "round": s.cap = Round; break; case "square": s.cap = Square; break; } return;
        case N.lineJoin: switch (J.S(v)) { case "miter": s.join = Miter; break; case "round": s.join = Round; break; case "bevel": s.join = Bevel; break; } return;
        case N.textAlign: switch (J.S(v)) { case "start": case "left": s.align = Start; break; case "center": s.align = Center; break; case "end": case "right": s.align = End; break; } return;
        case N.textBaseline: switch (J.S(v)) { case "alphabetic": s.line = Alphabetic; break; case "middle": s.line = Middle; break; case "top": s.line = Top; break; case "bottom": s.line = Bottom; break; default: J.Missing("canvas textBaseline " + J.S(v)); break; } return;
        case N.font: { var f = Font.Of(J.S(v)); if (f != null) { s.font = f; s.size = f.size; } return; } case N.imageSmoothingEnabled: s.rough = !J.T(v); return;
      }
      J.Missing("canvas " + Names.Of(id)); base.Set(id, v);
    }
    static void Style(ref Paint p, Val v) { if (v.o is Grad g) { p.grad = g; p.a = 1; } else if (Colour(J.S(v), out int r, out int gr, out int b, out double a)) { p.r = r; p.g = gr; p.b = b; p.a = a; p.grad = null; } }

    public override Val Do(int id, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) {
      Fit();
      switch (id) {
        case N.save: if (depth == kept.Length) Array.Resize(ref kept, depth * 2); kept[depth++] = s; return default;
        case N.restore: if (depth > 0) { s = kept[--depth]; kept[depth] = default; } return default;
        case N.translate: { double x = J.N(a), y = J.N(b); s.e += s.a * x + s.c * y; s.f += s.b * x + s.d * y; return default; }
        case N.scale: { double x = J.N(a), y = J.N(b); s.a *= x; s.b *= x; s.c *= y; s.d *= y; return default; }
        case N.rotate: { double t = J.N(a), k = Math.Cos(t), q = Math.Sin(t), m = s.a, o = s.b; s.a = m * k + s.c * q; s.b = o * k + s.d * q; s.c = s.c * k - m * q; s.d = s.d * k - o * q; return default; }
        case N.setTransform: s.a = J.N(a); s.b = J.N(b); s.c = J.N(c); s.d = J.N(d); s.e = J.N(all[4]); s.f = J.N(all[5]); return default;
        case N.beginPath: path.Clear(); return default; case N.closePath: path.Close(); return default;
        case N.moveTo: { double x = J.N(a), y = J.N(b); path.Move(X(x, y), Y(x, y)); return default; } case N.lineTo: { double x = J.N(a), y = J.N(b); path.Line(X(x, y), Y(x, y)); return default; }
        case N.quadraticCurveTo: { double x = J.N(a), y = J.N(b), u = J.N(c), v = J.N(d); path.Quad(X(x, y), Y(x, y), X(u, v), Y(u, v)); return default; }
        case N.bezierCurveTo: { double x = J.N(a), y = J.N(b), u = J.N(c), v = J.N(d), p = J.N(all[4]), q = J.N(all[5]); path.Cubic(X(x, y), Y(x, y), X(u, v), Y(u, v), X(p, q), Y(p, q)); return default; }
        case N.arc: { double r = J.N(c); Arc(path, J.N(a), J.N(b), r, r, 0, J.N(d), J.N(all[4]), n > 5 && J.T(all[5])); return default; }
        case N.ellipse: Arc(path, J.N(a), J.N(b), J.N(c), J.N(d), J.N(all[4]), J.N(all[5]), J.N(all[6]), n > 7 && J.T(all[7])); return default;
        case N.rect: Box(path, J.N(a), J.N(b), J.N(c), J.N(d)); return default; case N.roundRect: RoundBox(J.N(a), J.N(b), J.N(c), J.N(d), n > 4 ? J.N(all[4]) : 0); return default;
        case N.setLineDash: Dashes(a); return default;
        case N.fill: Fill(path, s.fill); return default; case N.stroke: Stroke(path, s.stroke); return default;
        case N.fillRect: some.Clear(); Box(some, J.N(a), J.N(b), J.N(c), J.N(d)); Fill(some, s.fill); return default; case N.strokeRect: some.Clear(); Box(some, J.N(a), J.N(b), J.N(c), J.N(d)); Stroke(some, s.stroke); return default;
        case N.clearRect: Clear(J.N(a), J.N(b), J.N(c), J.N(d)); return default;
        case N.fillText: Text(J.S(a), J.N(b), J.N(c), false); return default; case N.strokeText: Text(J.S(a), J.N(b), J.N(c), true); return default; case N.measureText: return new Obj().Put(N.width, s.font.Shape(J.S(a)).width * s.size);
        case N.createLinearGradient: return new Grad(false, J.N(a), J.N(b), 0, J.N(c), J.N(d), 0); case N.createRadialGradient: return new Grad(true, J.N(a), J.N(b), J.N(c), J.N(d), J.N(all[4]), J.N(all[5]));
        case N.createImageData: return Data((int)J.N(a), (int)J.N(b)); case N.getImageData: return Look((int)J.N(a), (int)J.N(b), (int)J.N(c), (int)J.N(d)); case N.putImageData: Lay((Obj)a.o, (int)J.N(b), (int)J.N(c)); return default;
        case N.drawImage: if (n > 5) return J.Missing("canvas drawImage of a part"); Picture(a, J.N(b), J.N(c), n > 4 ? J.N(d) : double.NaN, n > 4 ? J.N(all[4]) : double.NaN); return default;
      }
      return J.Missing("canvas " + Names.Of(id));
    }
    double X(double x, double y) => s.a * x + s.c * y + s.e; double Y(double x, double y) => s.b * x + s.d * y + s.f;
    void Dashes(Val v) { var l = J.It(v); double sum = 0; for (int i = 0; i < l.n; i++) sum += J.N(l.a[i]); if (!(sum > 0)) { s.dash = null; return; } int m = l.n % 2 == 0 ? l.n : l.n * 2; var d = new double[m]; for (int i = 0; i < m; i++) d[i] = J.N(l.a[i % l.n]); s.dash = d; }

    // ---- outlines ----
    // A shape: runs of points in canvas pixels, with every curve cut into pieces that stay within `Near` of it.
    sealed class Outline {
      public double[] x = new double[32], y = new double[32]; public int n, runs; public int[] from = new int[4]; public bool[] shut = new bool[4]; public double x0, y0, x1, y1; const double Near = 0.02;
      public void Clear() { n = runs = 0; x0 = y0 = 1e9; x1 = y1 = -1e9; } public int To(int run) => run + 1 < runs ? from[run + 1] : n; public Outline() { Clear(); }
      void Add(double px, double py) { if (n == x.Length) { Array.Resize(ref x, n * 2); Array.Resize(ref y, n * 2); } x[n] = px; y[n++] = py; if (px < x0) x0 = px; if (px > x1) x1 = px; if (py < y0) y0 = py; if (py > y1) y1 = py; }
      public void Move(double px, double py) { if (double.IsNaN(px + py) || double.IsInfinity(px + py)) return; if (runs > 0 && !shut[runs - 1] && from[runs - 1] == n - 1) { runs--; n--; } if (runs == from.Length) { Array.Resize(ref from, runs * 2); Array.Resize(ref shut, runs * 2); } from[runs] = n; shut[runs++] = false; Add(px, py); }
      // The next piece starts here: after closePath, a new run at the start of the closed one.
      bool On(double px, double py) { if (double.IsNaN(px + py) || double.IsInfinity(px + py)) return false; if (runs == 0) { Move(px, py); return false; } if (shut[runs - 1]) { int k = from[runs - 1]; Move(x[k], y[k]); } return true; }
      public void Line(double px, double py) { if (On(px, py)) Add(px, py); }
      public void Close() { if (runs > 0) shut[runs - 1] = true; }
      public void Quad(double cx, double cy, double px, double py) { if (runs == 0) Move(cx, cy); if (!On(px, py)) return; double ax = x[n - 1], ay = y[n - 1], bx = ax - 2 * cx + px, by = ay - 2 * cy + py; int m = Cuts(Math.Sqrt(bx * bx + by * by) / 4); for (int i = 1; i < m; i++) { double t = (double)i / m, u = 1 - t; Add(u * u * ax + 2 * u * t * cx + t * t * px, u * u * ay + 2 * u * t * cy + t * t * py); } Add(px, py); }
      public void Cubic(double cx, double cy, double dx, double dy, double px, double py) { if (runs == 0) Move(cx, cy); if (!On(px, py)) return; double ax = x[n - 1], ay = y[n - 1], k = Math.Max(Math.Abs(ax - 2 * cx + dx) + Math.Abs(ay - 2 * cy + dy), Math.Abs(cx - 2 * dx + px) + Math.Abs(cy - 2 * dy + py)); int m = Cuts(k * 0.75); for (int i = 1; i < m; i++) { double t = (double)i / m, u = 1 - t, p = u * u * u, q = 3 * u * u * t, r = 3 * u * t * t, z = t * t * t; Add(p * ax + q * cx + r * dx + z * px, p * ay + q * cy + r * dy + z * py); } Add(px, py); }
      static int Cuts(double off) => off < Near ? 1 : off > 1e6 ? 1000 : Math.Min(1000, (int)Math.Ceiling(Math.Sqrt(off / Near)));
      // Part of an ellipse: centre, the two half axes as arrows, from angle t over an angle of `turn`.
      public void Bow(double cx, double cy, double ux, double uy, double vx, double vy, double t, double turn) {
        double k = Math.Cos(t), q = Math.Sin(t), r = Math.Sqrt(Math.Max(ux * ux + uy * uy, vx * vx + vy * vy)); int m = Math.Max(1, (int)Math.Ceiling(Math.Abs(turn) / (2 * Math.Acos(1 - Math.Min(1, Near / Math.Max(Near, r)))))); double dk = Math.Cos(turn / m), dq = Math.Sin(turn / m), grow = m > 2 ? Math.Sqrt(turn / m / dq) : 1, end = Math.Abs(turn) > 6.283 ? grow : 1; // so that the cut shape is as large as the round one; the ends of a part stay where a line may join them
        Line(cx + (ux * k + vx * q) * end, cy + (uy * k + vy * q) * end); if (runs == 0) return; for (int i = 1; i < m; i++) { double o = k * dk - q * dq; q = q * dk + k * dq; k = o; Add(cx + (ux * k + vx * q) * grow, cy + (uy * k + vy * q) * grow); }
        k = Math.Cos(t + turn) * end; q = Math.Sin(t + turn) * end; Add(cx + ux * k + vx * q, cy + uy * k + vy * q); }
    }
    static readonly Outline some = new Outline(), piece = new Outline(); // for shapes that are painted at once

    void Arc(Outline o, double x, double y, double rx, double ry, double tilt, double t0, double t1, bool back) {
      if (!(rx >= 0 && ry >= 0) || double.IsNaN(x + y + t0 + t1)) return; const double Whole = Math.PI * 2; double turn = t1 - t0;
      if (back) { if (turn <= -Whole) turn = -Whole; else { turn %= Whole; if (turn > 0) turn -= Whole; } } else if (turn >= Whole) turn = Whole; else { turn %= Whole; if (turn < 0) turn += Whole; }
      double k = Math.Cos(tilt), q = Math.Sin(tilt), ux = rx * k, uy = rx * q, vx = -ry * q, vy = ry * k; o.Bow(X(x, y), Y(x, y), s.a * ux + s.c * uy, s.b * ux + s.d * uy, s.a * vx + s.c * vy, s.b * vx + s.d * vy, t0, turn);
    }
    void Box(Outline o, double x, double y, double bw, double bh) { o.Move(X(x, y), Y(x, y)); o.Line(X(x + bw, y), Y(x + bw, y)); o.Line(X(x + bw, y + bh), Y(x + bw, y + bh)); o.Line(X(x, y + bh), Y(x, y + bh)); o.Close(); }
    void RoundBox(double x, double y, double bw, double bh, double r) { r = Math.Min(r, Math.Min(bw, bh) / 2); if (!(r > 0)) { Box(path, x, y, bw, bh); return; } const double Q = Math.PI / 2; path.Move(X(x + r, y), Y(x + r, y)); Arc(path, x + bw - r, y + r, r, r, 0, -Q, 0, false); Arc(path, x + bw - r, y + bh - r, r, r, 0, 0, Q, false); Arc(path, x + r, y + bh - r, r, r, 0, Q, 2 * Q, false); Arc(path, x + r, y + r, r, r, 0, 2 * Q, 3 * Q, false); path.Close(); }

    // ---- how much of each pixel a shape covers ----
    static class Ink {
      static float[] sum = new float[0]; static int[] lo = new int[0], hi = new int[0]; static int row; public static int x, y, w, h; // the part of the canvas looked at; `row` numbers are kept for each of its rows, lo to hi of them not zero
      public static bool Begin(double x0, double y0, double x1, double y1, int cx0, int cy0, int cx1, int cy1) {
        x = Math.Max(cx0, Floor(x0)); y = Math.Max(cy0, Floor(y0)); w = Math.Min(cx1, Floor(x1) + 1) - x; h = Math.Min(cy1, Floor(y1) + 1) - y; if (w <= 0 || h <= 0) return false; row = w + 2;
        if (sum.Length < row * h) sum = new float[Math.Max(row * h, sum.Length * 3 / 2)]; if (lo.Length < h) { lo = new int[h * 2]; hi = new int[h * 2]; } for (int i = 0; i < h; i++) { lo[i] = int.MaxValue; hi[i] = -1; } return true; }
      static int Floor(double d) => d < -1e8 ? -100000000 : d > 1e8 ? 100000000 : (int)Math.Floor(d);
      public static void Edge(double ax, double ay, double bx, double by) {
        ax -= x; bx -= x; ay -= y; by -= y; if (ay == by) return; float way = 1; if (ay > by) { double t = ax; ax = bx; bx = t; t = ay; ay = by; by = t; way = -1; } if (by <= 0 || ay >= h) return;
        double k = (bx - ax) / (by - ay); if (ay < 0) { ax -= ay * k; ay = 0; } if (by > h) { bx = ax + (h - ay) * k; by = h; }
        // left of the part looked at an edge still counts, as if it ran along the side; to the right of it, it changes nothing
        if (ax <= 0 && bx <= 0) { Run(0, ay, by, 0, way); return; } if (ax >= w && bx >= w) return;
        if (ax < 0) { double c = ay - ax / k; Run(0, ay, c, 0, way); ax = 0; ay = c; } else if (bx < 0) { double c = ay - ax / k; Run(0, c, by, 0, way); by = c; }
        if (ax > w) { ay += (w - ax) / k; ax = w; } else if (bx > w) by = ay + (w - ax) / k;
        Run(ax, ay, by, k, way);
      }
      // One straight piece going down: in each row, what lies to the right of it gets its height, the pixels it crosses their share.
      static void Run(double px, double ay, double by, double k, float way) {
        for (int j = (int)ay; j < h && j < by; j++) {
          double dy = Math.Min(j + 1, by) - Math.Max(j, ay), nx = px + k * dy; if (nx < 0) nx = 0; else if (nx > w) nx = w; double l = px, r = nx; if (l > r) { l = nx; r = px; } float d = (float)dy * way; int a = (int)l, b = (int)Math.Ceiling(r), at = j * row + a; if (a < lo[j]) lo[j] = a;
          if (b <= a + 1) { float m = d * (float)((px + nx) * 0.5 - a); sum[at] += d - m; sum[at + 1] += m; if (a + 1 > hi[j]) hi[j] = a + 1; }
          else { float q = (float)(1 / (r - l)), u = (float)(l - a), v = (float)(r - b + 1), f = 0.5f * q * (1 - u) * (1 - u), g = 0.5f * q * v * v; sum[at] += d * f;
            if (b == a + 2) sum[at + 1] += d * (1 - f - g); else { float e = q * (1.5f - u); sum[at + 1] += d * (e - f); for (int i = a + 2; i < b - 1; i++) sum[at + i - a] += d * q; sum[at + b - a - 1] += d * (1 - e - (b - a - 3) * q - g); }
            sum[at + b - a] += d * g; if (b > hi[j]) hi[j] = b; }
          px = nx; }
      }
      // Lays the shape on a picture (or wipes it out of one) and forgets it.
      public static void Lay(Ctx2D c, in Paint p, double alpha, bool wipe = false) {
        var px = c.pixels; int full = Part(p.a * alpha); var g = p.grad; if (g != null) g.Ready(c.s);
        for (int j = 0; j < h; j++) { if (hi[j] < 0) continue; int k = j * row, i = lo[j], end = Math.Min(hi[j], w - 1), o = ((j + y) * c.w + x + i) * 4, a = 0; float t = 0;
          for (; i < w; i++, o += 4) { if (i <= end) { float d = sum[k + i]; if (d != 0) { sum[k + i] = 0; t += d; float v = t < 0 ? -t : t; a = v >= 0.9995f ? full : v < 0.002f ? 0 : (int)(v * full + 0.5f); } } else if (a == 0) break; if (a == 0) continue; if (wipe) px[o + 3] = (byte)((px[o + 3] * (65536 - a) + 32768) >> 16); else if (g != null) g.Put(px, o, i + x + 0.5, j + y + 0.5, a); else Over(px, o, p.r, p.g, p.b, a); }
          for (i = Math.Max(lo[j], end + 1); i < row; i++) sum[k + i] = 0; }
      }
      // Keeps it as one byte a pixel, with `m` empty pixels all round, and forgets it.
      public static void Keep(byte[] to, int m = 0) {
        int tw = w + 2 * m; Array.Clear(to, 0, tw * (h + 2 * m));
        for (int j = 0; j < h; j++) { if (hi[j] < 0) continue; int k = j * row, i = lo[j], end = Math.Min(hi[j], w - 1), o = (j + m) * tw + m + i; float t = 0; byte a = 0; for (; i < w; i++) { if (i <= end) { float d = sum[k + i]; if (d != 0) { sum[k + i] = 0; t += d; float v = t < 0 ? -t : t; a = v >= 1 ? (byte)255 : (byte)(v * 255 + 0.5f); } } else if (a == 0) break; to[o++] = a; } for (i = Math.Max(lo[j], end + 1); i < row; i++) sum[k + i] = 0; }
      }
    }
    static int Part(double a) => (int)(a * 65536 + 0.5);

    // One colour over one pixel; `a` is how much of it, 0 to 65536.
    static void Over(byte[] p, int i, int r, int g, int b, int a) {
      int under = p[i + 3], k = 65536 - a; if (k <= 0) { p[i] = (byte)r; p[i + 1] = (byte)g; p[i + 2] = (byte)b; p[i + 3] = 255; return; }
      if (under == 255) { p[i] = (byte)((r * a + p[i] * k + 32768) >> 16); p[i + 1] = (byte)((g * a + p[i + 1] * k + 32768) >> 16); p[i + 2] = (byte)((b * a + p[i + 2] * k + 32768) >> 16); return; }
      if (under == 0) { int e = (a * 255 + 32768) >> 16; if (e == 0) return; p[i] = (byte)r; p[i + 1] = (byte)g; p[i + 2] = (byte)b; p[i + 3] = (byte)e; return; }
      k = (int)((long)k * under / 255); int all = a + k, half = all >> 1; p[i] = (byte)((r * a + p[i] * k + half) / all); p[i + 1] = (byte)((g * a + p[i + 1] * k + half) / all); p[i + 2] = (byte)((b * a + p[i + 2] * k + half) / all); p[i + 3] = (byte)((all * 255 + 32768) >> 16);
    }
    // A kept shape laid on the picture at x, y.
    void Stamp(byte[] m, int mw, int mh, int x, int y, in Paint p, double alpha, byte[] tone = null) {
      int full = Part(p.a * alpha), i0 = Math.Max(0, -x), i1 = Math.Min(mw, w - x), j0 = Math.Max(0, -y), j1 = Math.Min(mh, h - y); if (full <= 0 || i0 >= i1) return; var g = p.grad; if (g != null) g.Ready(s);
      for (int j = j0; j < j1; j++) { int k = j * mw + i0, o = ((j + y) * w + x + i0) * 4; for (int i = i0; i < i1; i++, k++, o += 4) { int v = m[k]; if (v == 0) continue; if (tone != null) v = tone[v]; int a = v == 255 ? full : (full * v + 127) / 255; if (g != null) g.Put(pixels, o, i + x + 0.5, j + y + 0.5, a); else Over(pixels, o, p.r, p.g, p.b, a); } }
    }

    // ---- filling and stroking ----
    void Fill(Outline o, in Paint p) { if (!Begin(o, 0)) return; Fill(o); Finish(p); }
    static void Fill(Outline o) { for (int r = 0; r < o.runs; r++) { int a = o.from[r], b = o.To(r); if (b - a < 3) continue; double px = o.x[b - 1], py = o.y[b - 1]; for (int i = a; i < b; i++) { double qx = o.x[i], qy = o.y[i]; Ink.Edge(px, py, qx, qy); px = qx; py = qy; } } }
    void Stroke(Outline o, in Paint p) { var pen = new Pen(s); if (!Begin(o, pen.Reach)) return; pen.Draw(o, s.dash, s.dashAt); Finish(p); }
    // The part of the canvas to look at. With a shadow, what lies off the canvas counts too, as far as its shadow could reach in.
    bool Begin(Outline o, double more) { if (o.n == 0) return false; int m = 0, ox = 0, oy = 0; if (s.Shaded) { m = Blur.Margin(s.blur) + 1; ox = (int)Math.Floor(s.sx); oy = (int)Math.Floor(s.sy); }
      return Ink.Begin(o.x0 - more, o.y0 - more, o.x1 + more, o.y1 + more, Math.Min(0, -ox - m), Math.Min(0, -oy - m), Math.Max(w, w - ox + m), Math.Max(h, h - oy + m)); }
    void Finish(in Paint p) {
      version++; if (!s.Shaded) { Ink.Lay(this, p, s.alpha); return; }
      int m = Blur.Margin(s.blur) + 1, iw = Ink.w, ih = Ink.h, x = Ink.x, y = Ink.y; var ink = Room(ref inkRoom, iw * ih); Ink.Keep(ink); Shadow(ink, iw, ih, x, y, m, pixels, w, h, p.a * s.alpha); Stamp(ink, iw, ih, x, y, p, s.alpha);
    }
    static byte[] inkRoom = new byte[0], shadeRoom = new byte[0]; static byte[] Room(ref byte[] b, int n) { if (b.Length < n) b = new byte[Math.Max(n, b.Length * 3 / 2)]; return b; }
    void Shadow(byte[] ink, int iw, int ih, int x, int y, int m, byte[] px, int pw, int ph, double alpha) {
      int sw = iw + 2 * m, sh = ih + 2 * m; var shade = Room(ref shadeRoom, sw * sh); Array.Clear(shade, 0, sw * sh); for (int j = 0; j < ih; j++) Buffer.BlockCopy(ink, j * iw, shade, (j + m) * sw + m, iw); Blur.Soften(shade, sw, sh, s.blur);
      // An offset that is not whole mixes each spot with the one before it.
      int fx = (int)Math.Floor(s.sx), fy = (int)Math.Floor(s.sy), qx = (int)((s.sx - fx) * 256 + 0.5), qy = (int)((s.sy - fy) * 256 + 0.5);
      if (qx > 0) for (int j = 0; j < sh; j++) for (int k = j * sw + sw - 1; k > j * sw; k--) shade[k] = (byte)((shade[k] * (256 - qx) + shade[k - 1] * qx + 128) >> 8);
      if (qy > 0) for (int k = sw * sh - 1; k >= sw; k--) shade[k] = (byte)((shade[k] * (256 - qy) + shade[k - sw] * qy + 128) >> 8);
      int ox = x - m + fx, oy = y - m + fy, full = Part(s.shade.a * alpha), i0 = Math.Max(0, -ox), i1 = Math.Min(sw, pw - ox); for (int j = Math.Max(0, -oy); j < sh && j + oy < ph; j++) { int k = j * sw + i0, o = ((j + oy) * pw + ox + i0) * 4; for (int i = i0; i < i1; i++, k++, o += 4) if (shade[k] != 0) Over(px, o, s.shade.r, s.shade.g, s.shade.b, (full * shade[k] + 127) / 255); }
    }
    void Clear(double x, double y, double cw, double ch) {
      version++; if (s.b == 0 && s.c == 0 && X(x, y) <= 0 && Y(x, y) <= 0 && X(x + cw, 0) >= w && Y(0, y + ch) >= h) { Array.Clear(pixels, 0, pixels.Length); return; }
      some.Clear(); Box(some, x, y, cw, ch); if (!Ink.Begin(some.x0, some.y0, some.x1, some.y1, 0, 0, w, h)) return; Fill(some); Ink.Lay(this, new Paint { a = 1 }, 1, true);
    }

    // Turns a line into the outline of its stroke. Both sides are walked at once; their pieces add up to closed outlines that all turn the same way.
    struct Pen {
      readonly double r, miter, a, b, c, d, scale; readonly int cap, join; readonly bool odd; // odd: stretched unevenly, so the pen's round tip is not round on the canvas
      double lx, ly, rx, ry; // where the left and the right side have got to
      public double Reach => r * scale * (join == Miter ? Math.Max(1.5, miter) : 1.5) + 1;
      public Pen(in State s) { r = s.width / 2; miter = s.miter; cap = s.cap; join = s.join; a = s.a; b = s.b; c = s.c; d = s.d; scale = Math.Sqrt(Math.Max(a * a + b * b, c * c + d * d)); odd = Math.Abs(a * c + b * d) > 1e-9 * scale * scale || Math.Abs(a * a + b * b - c * c - d * d) > 1e-9 * scale * scale; if (!odd) { r *= scale; scale = 1; } lx = ly = rx = ry = 0; }
      void L(double x, double y) { Edge(lx, ly, x, y); lx = x; ly = y; } void R(double x, double y) { Edge(x, y, rx, ry); rx = x; ry = y; }
      void Edge(double x0, double y0, double x1, double y1) { if (odd) Ink.Edge(a * x0 + c * y0, b * x0 + d * y0, a * x1 + c * y1, b * x1 + d * y1); else Ink.Edge(x0, y0, x1, y1); }
      public void Draw(Outline o, double[] dash, double at) {
        if (odd) { double det = a * d - b * c; if (det == 0) return; piece.Clear(); for (int q = 0; q < o.runs; q++) { for (int i = o.from[q]; i < o.To(q); i++) { double x = (d * o.x[i] - c * o.y[i]) / det, y = (a * o.y[i] - b * o.x[i]) / det; if (i == o.from[q]) piece.Move(x, y); else piece.Line(x, y); } if (o.shut[q]) piece.Close(); } o = piece; }
        double k = odd ? 1 : Math.Sqrt(a * a + b * b);
        for (int q = 0; q < o.runs; q++) { int from = o.from[q], n = Thin(o, from, o.To(q)); bool shut = o.shut[q]; if (!shut && dash == null && n > 3 && cap != Square && Same(0, n - 1) && Smooth(n)) shut = true; if (shut && n > 1 && Same(0, n - 1)) n--; if (n < 2) continue; if (dash == null) One(0, n, shut && n > 2); else Cut(n, shut, dash, at, k); }
      }
      // A whole circle ends where it began without a corner: the two ends are one line.
      static bool Smooth(int n) { double ax = px[n - 1] - px[n - 2], ay = py[n - 1] - py[n - 2], bx = px[1] - px[0], by = py[1] - py[0]; return ax * bx + ay * by > 0.94 * Math.Sqrt((ax * ax + ay * ay) * (bx * bx + by * by)); }
      // The run's points without repeats, the way each piece goes and how long it is.
      static double[] px = new double[64], py = new double[64], dx = new double[64], dy = new double[64], far = new double[64]; static bool Same(int i, int j) => Math.Abs(px[i] - px[j]) < 1e-7 && Math.Abs(py[i] - py[j]) < 1e-7;
      static void Grow(int n) { if (n < px.Length) return; n *= 2; Array.Resize(ref px, n); Array.Resize(ref py, n); Array.Resize(ref dx, n); Array.Resize(ref dy, n); Array.Resize(ref far, n); }
      static int Thin(Outline o, int from, int to) { Grow(to - from + 2); int n = 0; for (int i = from; i < to; i++) { px[n] = o.x[i]; py[n] = o.y[i]; if (n == 0 || !Same(n, n - 1)) n++; } return n; }
      void One(int from, int n, bool shut) {
        int last = shut ? n : n - 1, e = from + n; if (shut) { Grow(e + 1); px[e] = px[from]; py[e] = py[from]; }
        for (int i = from; i < from + last; i++) { double ux = px[i + 1] - px[i], uy = py[i + 1] - py[i], l = Math.Sqrt(ux * ux + uy * uy); dx[i] = ux / l; dy[i] = uy / l; far[i] = l; }
        double x = px[from], y = py[from], nx = -dy[from] * r, ny = dx[from] * r; lx = x + nx; ly = y + ny; rx = x - nx; ry = y - ny; double sx = lx, sy = ly, qx = rx, qy = ry; if (!shut) Cap(x, y, -nx, -ny, -1);
        for (int i = from; i < from + last; i++) { x = px[i + 1]; y = py[i + 1]; nx = -dy[i] * r; ny = dx[i] * r; if (i + 1 < from + last) Corner(i, i + 1); else if (shut) Corner(i, from); else { L(x + nx, y + ny); R(x - nx, y - ny); } }
        if (shut) { L(sx, sy); R(qx, qy); } else Cap(x, y, nx, ny, 1);
      }
      // The end of a line, from one side round to the other: from x + n over the tip to x - n.
      void Cap(double x, double y, double nx, double ny, int way) {
        double ax = x + nx, ay = y + ny, tx = ny, ty = -nx; if (cap == Square) { Edge(ax, ay, ax + tx, ay + ty); Edge(ax + tx, ay + ty, x - nx + tx, y - ny + ty); Edge(x - nx + tx, y - ny + ty, x - nx, y - ny); return; }
        if (cap == Round) { int m = Steps(Math.PI); double k = Math.Cos(Math.PI / m), q = Math.Sin(Math.PI / m), ux = nx, uy = ny; for (int i = 1; i < m; i++) { double o = ux * k + uy * q; uy = uy * k - ux * q; ux = o; Edge(ax, ay, x + ux, y + uy); ax = x + ux; ay = y + uy; } }
        Edge(ax, ay, x - nx, y - ny);
      }
      int Steps(double turn) => Math.Max(1, (int)Math.Ceiling(turn / (2 * Math.Acos(1 - Math.Min(0.5, 0.03 / Math.Max(0.03, r * scale))))));
      // Where piece i meets piece j: the outer side goes from x + o to x + e, the inner one from x - o to x - e.
      void Corner(int i, int j) {
        double x = px[i + 1], y = py[i + 1], cos = dx[i] * dx[j] + dy[i] * dy[j], sin = dx[i] * dy[j] - dy[i] * dx[j]; bool left = sin < 0, soft = cos > 0.94; // a slight bend is a cut-up curve
        double w = left ? r : -r, ox = -dy[i] * w, oy = dx[i] * w, ex = -dy[j] * w, ey = dx[j] * w, k = 1 / Math.Max(1e-9, 1 + cos), near = Math.Min(far[i], far[j]);
        // Between long pieces the inner side turns where its two lines cross. Else it goes by way of the corner itself, or a tight bend would wipe out part of the line; a slack one may take the short way.
        if (r * Math.Abs(sin) * k <= near / 2) Out(!left, x - (ox + ex) * k, y - (oy + ey) * k); else { Out(!left, x - ox, y - oy); if (!soft || near < r * Math.Abs(sin)) Out(!left, x, y); Out(!left, x - ex, y - ey); }
        Out(left, x + ox, y + oy); if (cos > 0.999999) { Out(left, x + ex, y + ey); return; }
        if (soft || join == Miter && 2 <= miter * miter * (1 + cos)) Out(left, x + (ox + ex) * k, y + (oy + ey) * k);
        else if (join == Round) { double turn = Math.Atan2(Math.Abs(sin), cos); int m = Steps(turn); double c = Math.Cos(turn / m), q = Math.Sin(turn / m) * (left ? -1 : 1), ux = ox, uy = oy; for (int s = 1; s < m; s++) { double o = ux * c - uy * q; uy = uy * c + ux * q; ux = o; Out(left, x + ux, y + uy); } }
        Out(left, x + ex, y + ey);
      }
      void Out(bool left, double x, double y) { if (left) L(x, y); else R(x, y); }
      // Dashes: the run is cut up and each piece stroked by itself. A piece's points are put behind the run's own.
      void Cut(int n, bool shut, double[] dash, double at, double k) {
        if (shut) { Grow(n + 1); px[n] = px[0]; py[n] = py[0]; n++; } double all = 0; foreach (double v in dash) all += v; at %= all; if (at < 0) at += all; int d = 0; while (at >= dash[d]) { at -= dash[d]; d = (d + 1) % dash.Length; }
        double left = (dash[d] - at) * k; bool on = d % 2 == 0; int m = n; void Put(double x, double y) { Grow(m + 2); px[m] = x; py[m++] = y; } if (on) Put(px[0], py[0]);
        for (int i = 0; i + 1 < n; i++) {
          double x = px[i], y = py[i], ux = px[i + 1] - x, uy = py[i + 1] - y, l = Math.Sqrt(ux * ux + uy * uy), t = 0; ux /= l; uy /= l;
          while (l - t > left) { t += left; Put(x + ux * t, y + uy * t); if (on) { if (m - n > 1) One(n, m - n, false); m = n; } on = !on; d = (d + 1) % dash.Length; left = dash[d] * k; }
          left -= l - t; if (on) Put(px[i + 1], py[i + 1]);
        }
        if (on && m - n > 1) One(n, m - n, false);
      }
    }

    // ---- shadows ----
    // A Gaussian blur the way browsers do it: three running averages one after the other, along the rows and then down the columns.
    static class Blur {
      static float[] one = new float[0], two = new float[0]; static int Wide(double blur) => Math.Max(1, (int)Math.Floor(blur / 2 * 3 * Math.Sqrt(2 * Math.PI) / 4 + 0.5)); public static int Margin(double blur) { int d = Wide(blur); return d < 2 ? 0 : 3 * (d / 2) + 1; }
      public static void Soften(byte[] m, int w, int h, double blur) {
        int d = Wide(blur), n = w * h; if (d < 2) return; if (one.Length < n) { one = new float[n]; two = new float[n]; } for (int i = 0; i < n; i++) one[i] = m[i]; int r = d / 2;
        if (d % 2 == 1) { Rows(one, two, w, h, r, r); Rows(two, one, w, h, r, r); Rows(one, two, w, h, r, r); Columns(two, one, w, h, r, r); Columns(one, two, w, h, r, r); Columns(two, one, w, h, r, r); }
        else { Rows(one, two, w, h, r, r - 1); Rows(two, one, w, h, r - 1, r); Rows(one, two, w, h, r, r); Columns(two, one, w, h, r, r - 1); Columns(one, two, w, h, r - 1, r); Columns(two, one, w, h, r, r); }
        for (int i = 0; i < n; i++) m[i] = (byte)(one[i] + 0.5f);
      }
      static void Rows(float[] a, float[] b, int w, int h, int l, int r) { float k = 1f / (l + r + 1); for (int j = 0; j < h; j++) { int o = j * w; float t = 0; for (int i = 0; i < r && i < w; i++) t += a[o + i]; for (int i = 0; i < w; i++) { if (i + r < w) t += a[o + i + r]; b[o + i] = t * k; if (i >= l) t -= a[o + i - l]; } } }
      static float[] column = new float[0]; static void Columns(float[] a, float[] b, int w, int h, int l, int r) { float k = 1f / (l + r + 1); if (column.Length < w) column = new float[w * 2]; var t = column; Array.Clear(t, 0, w); for (int j = 0; j < r && j < h; j++) for (int i = 0, o = j * w; i < w; i++) t[i] += a[o + i]; for (int j = 0; j < h; j++) { int o = j * w; if (j + r < h) for (int i = 0, q = (j + r) * w; i < w; i++) t[i] += a[q + i]; for (int i = 0; i < w; i++) b[o + i] = t[i] * k; if (j >= l) for (int i = 0, q = (j - l) * w; i < w; i++) t[i] -= a[q + i]; } }
    }

    // ---- gradients ----
    sealed class Grad : Native {
      readonly bool round; readonly double x0, y0, r0, x1, y1, r1; double[] at = new double[4], col = new double[16]; int n; double a, b, c, d, e, f; // the way from the canvas back to where the gradient was laid out
      public Grad(bool round, double x0, double y0, double r0, double x1, double y1, double r1) { this.round = round; this.x0 = x0; this.y0 = y0; this.r0 = r0; this.x1 = x1; this.y1 = y1; this.r1 = r1; }
      public override Val Do(int id, int m, in Val o, in Val v, in Val _, in Val __, Val[] all) { if (id != N.addColorStop) return base.Do(id, m, o, v, _, __, all); if (!Colour(J.S(v), out int r, out int g, out int bl, out double al)) return default; double t = J.N(o); if (n == at.Length) { Array.Resize(ref at, n * 2); Array.Resize(ref col, n * 8); } int k = n++; for (; k > 0 && at[k - 1] > t; k--) { at[k] = at[k - 1]; Array.Copy(col, (k - 1) * 4, col, k * 4, 4); } at[k] = t; k *= 4; col[k] = r; col[k + 1] = g; col[k + 2] = bl; col[k + 3] = al; return default; }
      public void Ready(in State s) { double q = 1 / (s.a * s.d - s.b * s.c); a = s.d * q; b = -s.b * q; c = -s.c * q; d = s.a * q; e = (s.c * s.f - s.d * s.e) * q; f = (s.b * s.e - s.a * s.f) * q; }
      bool Where(double px, double py, out double t) {
        double x = a * px + c * py + e - x0, y = b * px + d * py + f - y0, dx = x1 - x0, dy = y1 - y0; t = 0; if (!round) { double l = dx * dx + dy * dy; if (l == 0) return false; t = (x * dx + y * dy) / l; return true; }
        // the last of the circles between the two that passes through this point
        double dr = r1 - r0, k = dx * dx + dy * dy - dr * dr, m = x * dx + y * dy + r0 * dr, q = x * x + y * y - r0 * r0; if (k == 0) { if (m == 0) return false; t = q / (2 * m); return r0 + t * dr >= 0; } double s = m * m - k * q; if (s < 0) return false; s = Math.Sqrt(s); double u = (m + s) / k, v = (m - s) / k; t = Math.Max(u, v); if (r0 + t * dr >= 0) return true; t = Math.Min(u, v); return r0 + t * dr >= 0;
      }
      public void Put(byte[] p, int i, double x, double y, int cover) {
        if (n == 0 || !Where(x, y, out double t)) return; int k = 0; while (k < n && at[k] <= t) k++; int hi = Math.Min(k, n - 1) * 4, lo = Math.Max(k - 1, 0) * 4; double u = hi == lo ? 0 : (t - at[lo / 4]) / (at[hi / 4] - at[lo / 4]), v = 1 - u, al = col[lo + 3] * v + col[hi + 3] * u; Over(p, i, (int)(col[lo] * v + col[hi] * u + 0.5), (int)(col[lo + 1] * v + col[hi + 1] * u + 0.5), (int)(col[lo + 2] * v + col[hi + 2] * u + 0.5), (int)(al * cover + 0.5));
      }
    }

    // ---- pictures ----
    static Obj Data(int iw, int ih) => new Obj().Put(N.width, iw).Put(N.height, ih).Put(N.data, new Clamped(iw * ih * 4));
    Obj Look(int x, int y, int iw, int ih) { var o = Data(iw, ih); var d = ((Clamped)o.Get(N.data).o).a; int i0 = Math.Max(0, -x), i1 = Math.Min(iw, w - x); if (i0 < i1) for (int j = Math.Max(0, -y); j < ih && j + y < h; j++) Buffer.BlockCopy(pixels, ((j + y) * w + x + i0) * 4, d, (j * iw + i0) * 4, (i1 - i0) * 4); return o; }
    void Lay(Obj o, int x, int y) { version++; var d = (byte[])((TArr)o.Get(N.data).o).Raw; int iw = (int)J.N(o.Get(N.width)), ih = (int)J.N(o.Get(N.height)), i0 = Math.Max(0, -x), i1 = Math.Min(iw, w - x); if (i0 < i1) for (int j = Math.Max(0, -y); j < ih && j + y < h; j++) Buffer.BlockCopy(d, (j * iw + i0) * 4, pixels, ((j + y) * w + x + i0) * 4, (i1 - i0) * 4); }

    // drawImage, with its shadow. The scaled picture is kept: the map lays the same land down every time it is drawn, and scaling and softening
    // it takes far longer than laying it down. `runs` lists the parts of it that are not empty: where, how long, and whether they are solid.
    Ctx2D image; int imageVersion; double ix, iy, iw, ih, ialpha, iblur, isx, isy; Paint ishade; bool irough; byte[] layer = new byte[0]; static byte[] big = new byte[0]; int[] runs = new int[0]; int runCount;
    void Picture(Val v, double x, double y, double pw, double ph) {
      var from = v.o as Ctx2D ?? (v.o as El)?.Do(N.getContext, 1, "2d", default, default, default, null).o as Ctx2D; if (from == null) { J.Missing("canvas drawImage of " + J.S(v)); return; } if (s.b != 0 || s.c != 0 || s.a <= 0 || s.d <= 0) { J.Missing("canvas drawImage turned round"); return; }
      from.Fit(); if (double.IsNaN(pw)) { pw = from.w; ph = from.h; } if (!(pw > 0 && ph > 0) || from.w * from.h == 0) return; version++; double nx = X(x, y), ny = Y(x, y); pw *= s.a; ph *= s.d; bool sh = s.Shaded;
      if (from != image || from.version != imageVersion || nx != ix || ny != iy || pw != iw || ph != ih || s.alpha != ialpha || s.rough != irough || (sh ? s.blur : -1) != iblur || sh && (s.sx != isx || s.sy != isy || s.shade.r != ishade.r || s.shade.g != ishade.g || s.shade.b != ishade.b || s.shade.a != ishade.a)) { image = from; imageVersion = from.version; ix = nx; iy = ny; iw = pw; ih = ph; ialpha = s.alpha; irough = s.rough; iblur = sh ? s.blur : -1; isx = s.sx; isy = s.sy; ishade = s.shade; Scale(sh); }
      for (int i = 0; i < runCount; i += 3) { int at = runs[i], n = runs[i + 1]; if (runs[i + 2] != 0) { Buffer.BlockCopy(layer, at, pixels, at, n); continue; } for (int e = at + n; at < e; at += 4) Over(pixels, at, layer[at], layer[at + 1], layer[at + 2], Part(layer[at + 3] / 255.0)); }
    }
    void Scale(bool shaded) {
      int fw = image.w, fh = image.h, m = shaded ? Blur.Margin(s.blur) + 1 : 0, dx = shaded ? (int)Math.Floor(s.sx) : 0, dy = shaded ? (int)Math.Floor(s.sy) : 0, x0 = Math.Max((int)Math.Floor(ix), Math.Min(0, -dx - m)), y0 = Math.Max((int)Math.Floor(iy), Math.Min(0, -dy - m)), cw = Math.Min((int)Math.Ceiling(ix + iw), Math.Max(w, w - dx + m)) - x0, ch = Math.Min((int)Math.Ceiling(iy + ih), Math.Max(h, h - dy + m)) - y0;
      if (layer.Length != pixels.Length) layer = new byte[pixels.Length]; else Array.Clear(layer, 0, layer.Length); runCount = 0; if (cw <= 0 || ch <= 0) return; var src = image.pixels; if (big.Length < cw * ch * 4) big = new byte[cw * ch * 4]; var ink = Room(ref inkRoom, cw * ch); var col = new int[cw]; var part = new float[cw];
      for (int i = 0; i < cw; i++) { double u = (x0 + i + 0.5 - ix) / iw * fw - 0.5; if (s.rough) u = Math.Floor(u + 0.5); u = Math.Max(0, Math.Min(fw - 1, u)); col[i] = Math.Min((int)u, Math.Max(0, fw - 2)); part[i] = (float)(u - col[i]); }
      for (int j = 0; j < ch; j++) { double v = (y0 + j + 0.5 - iy) / ih * fh - 0.5; if (s.rough) v = Math.Floor(v + 0.5); v = Math.Max(0, Math.Min(fh - 1, v)); int r = Math.Min((int)v, Math.Max(0, fh - 2)); float q = (float)(v - r); double cy = Math.Min(1, Math.Min(y0 + j + 1 - iy, iy + ih - y0 - j)); int down = fh > 1 ? fw * 4 : 0, right = fw > 1 ? 4 : 0;
        for (int i = 0, o = j * cw * 4, k = j * cw; i < cw; i++, o += 4, k++) { int a = (r * fw + col[i]) * 4, b = a + right, c = a + down, d = c + right; int aa = src[a + 3], ba = src[b + 3], ca = src[c + 3], da = src[d + 3]; if ((aa | ba | ca | da) == 0) { ink[k] = big[o + 3] = 0; continue; }
          float p = part[i], wa = (1 - p) * (1 - q) * aa, wb = p * (1 - q) * ba, wc = (1 - p) * q * ca, wd = p * q * da, t = wa + wb + wc + wd; if (t <= 0) { ink[k] = big[o + 3] = 0; continue; } float g = 1 / t; big[o] = (byte)((src[a] * wa + src[b] * wb + src[c] * wc + src[d] * wd) * g + 0.5f); big[o + 1] = (byte)((src[a + 1] * wa + src[b + 1] * wb + src[c + 1] * wc + src[d + 1] * wd) * g + 0.5f); big[o + 2] = (byte)((src[a + 2] * wa + src[b + 2] * wb + src[c + 2] * wc + src[d + 2] * wd) * g + 0.5f);
          double cover = cy * Math.Min(1, Math.Min(x0 + i + 1 - ix, ix + iw - x0 - i)); big[o + 3] = ink[k] = (byte)(t * cover * s.alpha + 0.5); } }
      if (shaded) Shadow(ink, cw, ch, x0, y0, m, layer, w, h, 1);
      for (int j = Math.Max(0, -y0); j < ch && j + y0 < h; j++) for (int i = Math.Max(0, -x0); i < cw && i + x0 < w; i++) { int o = (j * cw + i) * 4; if (big[o + 3] != 0) Over(layer, ((j + y0) * w + i + x0) * 4, big[o], big[o + 1], big[o + 2], Part(big[o + 3] / 255.0)); }
      for (int j = 0; j < h; j++) for (int i = 0, o = j * w * 4 + 3; i < w;) { int a = layer[o + i * 4]; if (a == 0) { i++; continue; } int e = i + 1; bool solid = a == 255; while (e < w && layer[o + e * 4] != 0 && (layer[o + e * 4] == 255) == solid) e++; if (runCount + 3 > runs.Length) Array.Resize(ref runs, Math.Max(3072, runs.Length * 2)); runs[runCount++] = (j * w + i) * 4; runs[runCount++] = (e - i) * 4; runs[runCount++] = solid ? 1 : 0; i = e; }
    }

    // ---- text ----
    void Text(string t, double x, double y, bool stroke) {
      var line = s.font.Shape(t); double size = s.size; x -= line.width * size * (s.align == Center ? 0.5 : s.align == End ? 1 : 0); y += s.font.Down(s.line, size); ref Paint p = ref (stroke ? ref s.stroke : ref s.fill); version++;
      if (!s.Even || s.Shaded || size * s.a > 256) { some.Clear(); for (int i = 0; i < line.n; i++) s.font.Draw(line.glyph[i], some, size * s.a, size * s.b, size * s.c, size * s.d, X(x + line.at[i] * size, y), Y(x + line.at[i] * size, y)); if (stroke) Stroke(some, p); else Fill(some, p); return; }
      // Letters stand on whole rows and on quarters of a pixel along the line, as in a browser, so each is drawn once and stamped after that.
      var look = Stamps.For(s.font, size * s.a, stroke ? s.width * s.a : 0, s.join); var tone = Tone(p); int row = (int)Math.Floor(Y(x, y) + 0.5); for (int i = 0; i < line.n; i++) { double at = X(x + line.at[i] * size, y) + 0.125; int px = (int)Math.Floor(at); var m = look.Get(line.glyph[i], (int)((at - px) * 4), s); if (m.a != null) Stamp(m.a, m.w, m.h, px + m.x, row + m.y, p, s.alpha, tone); }
    }
    // Browsers make the soft edges of light letters a little fuller and of dark ones a little thinner, in eight steps of brightness.
    static readonly byte[][] tones = new byte[8][];
    static byte[] Tone(in Paint p) {
      const double Gamma = 1.2, Contrast = 0.2; int k = p.grad != null ? 4 : (int)(255 * Math.Pow(0.2126 * Math.Pow(p.r / 255.0, Gamma) + 0.7152 * Math.Pow(p.g / 255.0, Gamma) + 0.0722 * Math.Pow(p.b / 255.0, Gamma), 1 / Gamma) + 0.5) >> 5; if (tones[k] != null) return tones[k];
      double ink = (k << 5 | k << 2 | k >> 1) / 255.0, paper = 1 - ink, i = Math.Pow(ink, Gamma), q = Math.Pow(paper, Gamma); var t = new byte[256]; for (int n = 0; n < 256; n++) { double a = n / 255.0; a += (1 - a) * Contrast * q * a; t[n] = (byte)(255 * (Math.Pow(i * a + q * (1 - a), 1 / Gamma) - paper) / (ink - paper) + 0.5); } return tones[k] = t;
    }
    struct Letter { public byte[] a; public int x, y, w, h; }
    // Letters of one font, size and pen, kept as pictures.
    sealed class Stamps {
      static readonly List<Stamps> all = new List<Stamps>(); Font font; double size, pen; int join; readonly Dictionary<int, Letter> done = new Dictionary<int, Letter>();
      public static Stamps For(Font f, double size, double pen, int join) { foreach (var l in all) if (l.font == f && l.size == size && l.pen == pen && l.join == join) return l; if (all.Count >= 24) all.Clear(); var n = new Stamps { font = f, size = size, pen = pen, join = join }; all.Add(n); return n; }
      public Letter Get(int g, int quarter, in State s) {
        int key = g * 4 + quarter; if (done.TryGetValue(key, out var m)) return m; some.Clear(); font.Draw(g, some, size, 0, 0, size, quarter * 0.25, 0); var p = new Pen(new State { a = 1, d = 1, width = pen, miter = s.miter, join = join }); double more = pen > 0 ? p.Reach : 0;
        if (some.n > 0 && Ink.Begin(some.x0 - more, some.y0 - more, some.x1 + more, some.y1 + more, -4096, -4096, 4096, 4096)) { if (pen > 0) p.Draw(some, null, 0); else Fill(some); m = new Letter { a = new byte[Ink.w * Ink.h], x = Ink.x, y = Ink.y, w = Ink.w, h = Ink.h }; Ink.Keep(m.a); } done[key] = m; return m;
      }
    }
    sealed class Line { public int[] glyph; public double[] at; public int n; public double width; } // in parts of the font's size

    // A font as asked for in CSS: which file, and what size. The files are the game's own (Marcellus); for a plain "sans-serif" there is none,
    // so the two signs the map writes in it are drawn here, and anything else takes Marcellus.
    sealed class Font {
      public double size; Face face; bool sans; readonly Dictionary<string, Line> lines = new Dictionary<string, Line>(); static readonly Dictionary<string, Font> known = new Dictionary<string, Font>();
      public static Font Of(string css) {
        if (known.TryGetValue(css, out var f)) return f; int weight = 400; bool slant = false; double size = -1; int i = 0; while (i < css.Length && size < 0) { int e = css.IndexOf(' ', i); if (e < 0) e = css.Length; string w = css.Substring(i, e - i); i = e + 1; if (w.EndsWith("px", StringComparison.Ordinal)) { if (!double.TryParse(w.Substring(0, w.Length - 2), NumberStyles.Float, CultureInfo.InvariantCulture, out size)) size = -1; } else if (w == "bold") weight = 700; else if (w == "italic") slant = true; else if (int.TryParse(w, NumberStyles.None, CultureInfo.InvariantCulture, out int n)) weight = n; }
        if (size < 0 || i >= css.Length) { J.Missing("canvas font " + css); return null; } string family = css.Substring(i).Split(',')[0].Trim('"', '\'', ' '); bool caps = family == "Marcellus SC", ours = caps || family == "Marcellus";
        size = Math.Floor(Math.Floor(size * 100 + 1e-6) * 0.64 + 1e-6) / 64; // browsers cut sizes down to hundredths and then to 64ths
        f = new Font { size = size, sans = !ours, face = Face.Of(caps ? weight > 500 ? "CapsBold" : "CapsMedium" : slant ? "Italic" : weight > 500 ? "Bold" : weight == 500 ? "Medium" : "Regular") }; if (known.Count > 100) known.Clear(); known[css] = f; return f;
      }
      public Line Shape(string t) {
        if (lines.TryGetValue(t, out var l)) return l; l = new Line { glyph = new int[t.Length], at = new double[t.Length] }; int n = 0; for (int i = 0; i < t.Length; i++) { int own = Own.Find(t[i], sans), g = own < 0 ? own : face == null ? 0 : face.Glyph(t[i]); if (g == 0 && face != null) J.Missing("the letter " + t[i] + " in a font"); l.glyph[n++] = g; }
        if (face != null) n = face.Join(l.glyph, n); l.n = n; double x = 0; for (int i = 0; i < n; i++) { l.at[i] = x; int g = l.glyph[i]; if (g < 0) x += Own.Wide(g); else if (face != null) x += face.Wide(g) + (i + 1 < n && l.glyph[i + 1] >= 0 ? face.Kern(g, l.glyph[i + 1]) : 0); } l.width = x; if (lines.Count > 200) lines.Clear(); lines[t] = l; return l;
      }
      // How far below the given height the letters stand. Browsers share the size out over the parts above and below the line, in 64ths.
      public double Down(int line, double size) { if (line == Alphabetic) return 0; double up = sans || face == null ? 0.8103 : face.up, a = Math.Floor(size * up * 64 + 0.5), b = Math.Floor(size * 64 - a); return (line == Middle ? (a - b) / 2 : line == Top ? a : -b) / 64; }
      public void Draw(int g, Outline to, double a, double b, double c, double d, double x, double y) { if (g < 0) Own.Draw(g, to, a, b, c, d, x, y); else face?.Draw(g, to, a, b, c, d, x, y); }
    }
    // The signs no font file here has: a tick, and the plain "!" of a guardian that still waits. In thousandths, upwards from the line.
    static class Own {
      static readonly double[][] tick = { new double[] { 96, 330, 176, 392, 330, 196, 742, 742, 812, 700, 352, 40, 300, 40 } }, bang = { new double[] { 93, 716, 240, 716, 240, 540, 205, 187, 128, 187, 93, 540 }, new double[] { 98, 137, 235, 137, 235, 0, 98, 0 } };
      public static int Find(char c, bool sans) => c == '\u2713' ? -1 : c == '!' && sans ? -2 : 0; public static double Wide(int g) => g == -1 ? 0.884 : 0.333;
      public static void Draw(int g, Outline to, double a, double b, double c, double d, double x, double y) { foreach (var p in g == -1 ? tick : bang) { for (int i = 0; i < p.Length; i += 2) { double u = p[i] / 1000, v = -p[i + 1] / 1000, px = a * u + c * v + x, py = b * u + d * v + y; if (i == 0) to.Move(px, py); else to.Line(px, py); } to.Close(); } }
    }

    // ---- font files ----
    // Reads what is needed of a TrueType file: outlines, widths, and from the layout tables the pairs that stand closer and the letters that join (fi, ft).
    sealed class Face {
      static readonly Dictionary<string, Face> known = new Dictionary<string, Face>(); readonly byte[] b; readonly int unit, longLoca, widths, loca, glyf, hmtx, cmap; readonly List<int> joins, kerns; readonly Dictionary<int, double[]> shapes = new Dictionary<int, double[]>(); public readonly double up;
      public static Face Of(string name) { if (known.TryGetValue(name, out var f)) return f; var b = FontFile?.Invoke(name); if (b == null) { J.Missing("font file " + name); return null; } return known[name] = new Face(b); }
      int U(int i) => b[i] << 8 | b[i + 1]; int I(int i) => (short)(b[i] << 8 | b[i + 1]); int L(int i) => b[i] << 24 | b[i + 1] << 16 | b[i + 2] << 8 | b[i + 3];
      int Table(string tag) { for (int i = 0, n = U(4); i < n; i++) { int r = 12 + i * 16; if (b[r] == tag[0] && b[r + 1] == tag[1] && b[r + 2] == tag[2] && b[r + 3] == tag[3]) return L(r + 8); } return 0; }
      Face(byte[] b) { this.b = b; int head = Table("head"), hhea = Table("hhea"), os2 = Table("OS/2"), maps = Table("cmap"); unit = U(head + 18); longLoca = U(head + 50); widths = U(hhea + 34); loca = Table("loca"); glyf = Table("glyf"); hmtx = Table("hmtx"); double above = I(os2 + 68), below = -I(os2 + 70); up = above / (above + below);
        for (int i = 0, n = U(maps + 2); i < n; i++) { int t = maps + L(maps + 4 + i * 8 + 4); if (U(t) == 4) cmap = t; } joins = Lookups(Table("GSUB"), "liga"); kerns = Lookups(Table("GPOS"), "kern"); }
      public int Glyph(int c) { if (cmap == 0) return 0; int n = U(cmap + 6), ends = cmap + 14, starts = ends + n + 2, deltas = starts + n, ranges = deltas + n; for (int i = 0; i < n; i += 2) if (c <= U(ends + i)) { int s = U(starts + i); if (c < s) return 0; int r = U(ranges + i); if (r == 0) return c + U(deltas + i) & 0xffff; int g = U(ranges + i + r + (c - s) * 2); return g == 0 ? 0 : g + U(deltas + i) & 0xffff; } return 0; }
      public double Wide(int g) => (double)U(hmtx + Math.Min(g, widths - 1) * 4) / unit;

      // A letter's outline as moves (0), lines (1) and curves (2), in parts of the font's size, upwards from the line; read once.
      public void Draw(int g, Outline to, double a, double b, double c, double d, double x, double y) { if (!shapes.TryGetValue(g, out var p)) { var l = new List<double>(); Read(g, l, 1, 0, 0, 1, 0, 0, 0); shapes[g] = p = l.ToArray(); }
        for (int i = 0; i < p.Length;) { double k = p[i], u = p[i + 1], v = -p[i + 2], px = a * u + c * v + x, py = b * u + d * v + y; i += 3; if (k == 0) { to.Close(); to.Move(px, py); } else if (k == 1) to.Line(px, py); else { u = p[i]; v = -p[i + 1]; i += 2; to.Quad(px, py, a * u + c * v + x, b * u + d * v + y); } } to.Close(); }
      int Where(int g) => glyf + (longLoca != 0 ? L(loca + g * 4) : U(loca + g * 2) * 2);
      void Read(int g, List<double> to, double a, double b2, double c, double d, double e, double f, int deep) {
        int p = Where(g); if (Where(g + 1) == p || deep > 6) return; int runs = I(p); p += 10;
        if (runs < 0) { int flags; do { flags = U(p); int part = U(p + 2); p += 4; double dx, dy, m = 1, n = 0, o = 0, q = 1; if ((flags & 1) != 0) { dx = I(p); dy = I(p + 2); p += 4; } else { dx = (sbyte)b[p]; dy = (sbyte)b[p + 1]; p += 2; } if ((flags & 8) != 0) { m = q = I(p) / 16384.0; p += 2; } else if ((flags & 64) != 0) { m = I(p) / 16384.0; q = I(p + 2) / 16384.0; p += 4; } else if ((flags & 128) != 0) { m = I(p) / 16384.0; n = I(p + 2) / 16384.0; o = I(p + 4) / 16384.0; q = I(p + 6) / 16384.0; p += 8; } Read(part, to, a * m + c * n, b2 * m + d * n, a * o + c * q, b2 * o + d * q, a * dx + c * dy + e, b2 * dx + d * dy + f, deep + 1); } while ((flags & 32) != 0); return; }
        int ends = p, count = runs == 0 ? 0 : U(ends + runs * 2 - 2) + 1; p += runs * 2; p += 2 + U(p); var on = new byte[count]; var px = new double[count]; var py = new double[count]; for (int i = 0; i < count;) { byte v = b[p++]; on[i++] = v; if ((v & 8) != 0) for (int k = b[p++]; k > 0; k--) on[i++] = v; }
        for (int pass = 0; pass < 2; pass++) { int near = pass == 0 ? 2 : 4, same = pass == 0 ? 16 : 32, v = 0; var o = pass == 0 ? px : py; for (int i = 0; i < count; i++) { if ((on[i] & near) != 0) v += (on[i] & same) != 0 ? b[p++] : -b[p++]; else if ((on[i] & same) == 0) { v += I(p); p += 2; } o[i] = v; } }
        for (int i = 0; i < count; i++) { double x = px[i]; px[i] = (a * x + c * py[i] + e) / unit; py[i] = (b2 * x + d * py[i] + f) / unit; }
        for (int r = 0, s = 0; r < runs; r++) { int z = U(ends + r * 2), n = z - s + 1; if (n > 1) { int f0 = 0; while (f0 < n && (on[s + f0] & 1) == 0) f0++; double sx, sy; if (f0 == n) { f0 = 0; sx = (px[s] + px[z]) / 2; sy = (py[s] + py[z]) / 2; f0 = -1; } else { sx = px[s + f0]; sy = py[s + f0]; } Three(to, 0, sx, sy); double cx = 0, cy = 0; bool bent = false;
            for (int i = 1; i <= n; i++) { int k = s + (f0 + i + n) % n; bool last = i == n; double x = last ? sx : px[k], y = last ? sy : py[k]; if (last && f0 < 0) { if (bent) { double mx = (cx + px[k]) / 2, my = (cy + py[k]) / 2; Three(to, 2, cx, cy); to.Add(mx); to.Add(my); } cx = px[k]; cy = py[k]; bent = true; } if (last || (on[k] & 1) != 0) { if (bent) { Three(to, 2, cx, cy); to.Add(x); to.Add(y); bent = false; } else Three(to, 1, x, y); } else { if (bent) { Three(to, 2, cx, cy); to.Add((cx + x) / 2); to.Add((cy + y) / 2); } cx = x; cy = y; bent = true; } } } s = z + 1; }
      }
      static void Three(List<double> to, double k, double x, double y) { to.Add(k); to.Add(x); to.Add(y); }

      // The lookups of one feature, for Latin writing in its usual language.
      List<int> Lookups(int t, string tag) { var r = new List<int>(); if (t == 0) return r; int scripts = t + U(t + 4), features = t + U(t + 6), lookups = t + U(t + 8), at = 0; for (int i = 0, n = U(scripts); i < n; i++) { int o = scripts + 2 + i * 6; if (at == 0 || b[o] == 'l' && b[o + 1] == 'a' && b[o + 2] == 't') at = scripts + U(o + 4); } if (at == 0 || U(at) == 0) return r; at += U(at); for (int i = 0, n = U(at + 4); i < n; i++) { int o = features + 2 + U(at + 6 + i * 2) * 6; if (b[o] != tag[0] || b[o + 1] != tag[1] || b[o + 2] != tag[2] || b[o + 3] != tag[3]) continue; int f = features + U(o + 4); for (int k = 0, m = U(f + 2); k < m; k++) { int l = U(f + 4 + k * 2); if (!r.Contains(l)) r.Add(l); } } r.Sort(); for (int i = 0; i < r.Count; i++) r[i] = lookups + U(lookups + 2 + r[i] * 2); return r; }
      int Cover(int t, int g) { int n = U(t + 2); if (U(t) == 1) { for (int i = 0; i < n; i++) if (U(t + 4 + i * 2) == g) return i; return -1; } for (int i = 0; i < n; i++) { int o = t + 4 + i * 6; if (g >= U(o) && g <= U(o + 2)) return U(o + 4) + g - U(o); } return -1; }
      int Class(int t, int g) { if (U(t) == 1) { int k = g - U(t + 2); return k >= 0 && k < U(t + 4) ? U(t + 6 + k * 2) : 0; } for (int i = 0, n = U(t + 2); i < n; i++) { int o = t + 4 + i * 6; if (g >= U(o) && g <= U(o + 2)) return U(o + 4); } return 0; }
      // Goes through one lookup's tables; an extension only says where the real table is.
      int Sub(int l, int i, int extension, out int kind) { kind = U(l); int t = l + U(l + 6 + i * 2); if (kind == extension) { kind = U(t + 2); t += L(t + 4); } return t; }
      public double Kern(int g, int next) { double sum = 0; foreach (int l in kerns) for (int i = 0, n = U(l + 4); i < n; i++) { int t = Sub(l, i, 9, out int kind); if (kind != 2) continue; int c = Cover(t + U(t + 2), g); if (c < 0) continue; int v1 = U(t + 4), v2 = U(t + 6), s1 = Bits(v1) * 2, step = s1 + Bits(v2) * 2, at = -1;
          if (U(t) == 1) { int set = t + U(t + 10 + c * 2); for (int k = 0, m = U(set); k < m; k++) { int o = set + 2 + k * (2 + step); if (U(o) == next) { at = o + 2; break; } } if (at < 0) continue; } else { int k = Class(t + U(t + 10), next); if (k == 0) continue; at = t + 16 + (Class(t + U(t + 8), g) * U(t + 14) + k) * step; } if ((v1 & 4) != 0) sum += I(at + Bits(v1 & 3) * 2); break; } return sum / unit; }
      static int Bits(int v) { int n = 0; for (; v != 0; v &= v - 1) n++; return n; }
      public int Join(int[] g, int n) { foreach (int l in joins) for (int i = 0; i < n; i++) Swap(l, g, i, ref n); return n; }
      bool Swap(int l, int[] g, int i, ref int n) {
        if (g[i] < 0) return false; for (int k = 0, m = U(l + 4); k < m; k++) { int t = Sub(l, k, 7, out int kind);
          if (kind == 1) { int c = Cover(t + U(t + 2), g[i]); if (c < 0) continue; g[i] = U(t) == 1 ? g[i] + U(t + 4) & 0xffff : U(t + 6 + c * 2); return true; }
          if (kind == 4) { int c = Cover(t + U(t + 2), g[i]); if (c < 0) continue; int set = t + U(t + 6 + c * 2); for (int q = 0, z = U(set); q < z; q++) { int o = set + U(set + 2 + q * 2), parts = U(o + 2) - 1, p = 0; while (p < parts && i + 1 + p < n && g[i + 1 + p] == U(o + 4 + p * 2)) p++; if (p < parts) continue; g[i] = U(o); for (int e = i + 1; e + parts < n; e++) g[e] = g[e + parts]; n -= parts; return true; } }
          if (kind == 6 && U(t) == 3) { int o = t + 2, before = U(o), p = 0; bool ok = true; for (; p < before && ok; p++) ok = i - 1 - p >= 0 && Cover(t + U(o + 2 + p * 2), g[i - 1 - p]) >= 0; o += 2 + before * 2; int here = U(o); for (p = 0; p < here && ok; p++) ok = i + p < n && Cover(t + U(o + 2 + p * 2), g[i + p]) >= 0; o += 2 + here * 2; int after = U(o); for (p = 0; p < after && ok; p++) ok = i + here + p < n && Cover(t + U(o + 2 + p * 2), g[i + here + p]) >= 0; if (!ok) continue; o += 2 + after * 2; for (p = 0; p < U(o); p++) { int first = Table("GSUB"); first += U(first + 8); Swap(first + U(first + 2 + U(o + 4 + p * 4) * 2), g, i + U(o + 2 + p * 4), ref n); } return true; } }
        return false;
      }
    }

    // ---- colours ----
    // "#rgb", "#rrggbb" and "rgb()" or "rgba()" with plain numbers, which is all the game writes.
    static bool Colour(string t, out int r, out int g, out int b, out double a) {
      r = g = b = 0; a = 1; if (t.Length > 3 && t[0] == '#') { int n = t.Length - 1, v = 0; if (n == 3 || n == 6) { bool ok = true; for (int i = 1; i <= n; i++) { int c = t[i] | 32, k = c >= '0' && c <= '9' ? c - '0' : c >= 'a' && c <= 'f' ? c - 'a' + 10 : -1; ok &= k >= 0; v = v << 4 | k & 15; if (n == 3) v = v << 4 | k & 15; } if (ok) { r = v >> 16; g = v >> 8 & 255; b = v & 255; return true; } } }
      else if (t.StartsWith("rgb", StringComparison.Ordinal)) { int i = t.IndexOf('(') + 1; if (i > 0) { r = Byte(Number(t, ref i)); g = Byte(Number(t, ref i)); b = Byte(Number(t, ref i)); double v = Number(t, ref i); a = double.IsNaN(v) ? 1 : Math.Max(0, Math.Min(1, v)); return true; } }
      J.Missing("canvas colour " + t); return false;
    }
    static int Byte(double v) => v > 0 ? v < 255 ? (int)(v + 0.5) : 255 : 0;
    // The next number in a list, read in place; not a number at the end of it.
    static double Number(string t, ref int i) { while (i < t.Length && (t[i] == ' ' || t[i] == ',')) i++; int from = i; double v = 0, part = 0.1; bool minus = false; if (i < t.Length && t[i] == '-') { minus = true; i++; } while (i < t.Length && t[i] >= '0' && t[i] <= '9') v = v * 10 + t[i++] - '0'; if (i < t.Length && t[i] == '.') { i++; for (; i < t.Length && t[i] >= '0' && t[i] <= '9'; i++, part /= 10) v += (t[i] - '0') * part; } if (i == from) return double.NaN; if (i < t.Length && (t[i] | 32) == 'e') { i++; int e = 0, w = 1; if (t[i] == '-') { w = -1; i++; } while (i < t.Length && t[i] >= '0' && t[i] <= '9') e = e * 10 + t[i++] - '0'; v *= Math.Pow(10, w * e); } return minus ? -v : v; }
  }
}

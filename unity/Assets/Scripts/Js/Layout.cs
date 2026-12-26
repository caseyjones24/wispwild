// Where everything on the page goes and what is painted there: reads the fonts, turns elements into boxes, lays the boxes out as a
// browser would, breaks text into lines, and ends with one flat list of corners that whoever has the screen can draw in one go.
//
// What changed is noted on the way in (Touch, Relay, Repaint, Moved) and only that is worked out again. A page nobody touched costs
// a few comparisons a frame.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Wisp.Js {
  public static partial class Web {
    const float No = float.NaN; static bool Is(float v) => v == v; static bool Eq(float a, float b) => a == b || a != a && b != b; static float Round(float v) => (float)Math.Floor(v + 0.5f);

    // ---------- fonts ----------
    public static class Faces {
      public static readonly string[] Files = { "Regular", "Italic", "Medium", "Bold", "CapsMedium", "CapsBold", "Sans", "SansItalic", "SansBold", "Signs" };
      public static readonly Face[] all = new Face[10]; static readonly Face none = new Face(null, 15);
      public static void Put(string name, byte[] file) { int i = Array.IndexOf(Files, name); if (i >= 0) all[i] = new Face(file, i); }
      // family: 0 the book face, 1 its small capitals, 2 the plain one for buttons and long text
      public static Face Pick(int family, int weight, bool italic) => all[family == 0 ? italic ? 1 : weight < 450 ? 0 : weight < 600 ? 2 : 3 : family == 1 ? weight < 600 ? 4 : 5 : italic ? 7 : weight < 600 ? 6 : 8] ?? none;
      public static Face For(Face f, char c) { if (f.Glyph(c) != 0 || c < ' ') return f; var g = all[9]; if (g != null && g.Glyph(c) != 0) return g; g = all[6]; return g != null && g.Glyph(c) != 0 ? g : f; } // signs a face lacks come from another
    }

    public sealed class Face {
      readonly byte[] d; readonly int glyf, loca, hmtx, wides, glyphs; readonly bool longLoca; readonly ushort[] map = new ushort[0x2800]; public readonly int no; public readonly float em = 1000, up = 0.9f, down = 0.25f, xHigh = 0.5f;
      sealed class Look { public int type, looks; public int[] subs; } readonly List<Look> forms = new List<Look>(), numerals = new List<Look>(), kerns = new List<Look>(); readonly Dictionary<int, short> pairs = new Dictionary<int, short>();
      int U(int p) => d[p] << 8 | d[p + 1]; int S(int p) => (short)(d[p] << 8 | d[p + 1]); int L(int p) => d[p] << 24 | d[p + 1] << 16 | d[p + 2] << 8 | d[p + 3];
      public Face(byte[] file, int no) {
        d = file; this.no = no; if (d == null) return; var t = new Dictionary<string, int>(); for (int i = 0, n = U(4); i < n; i++) t[Encoding.ASCII.GetString(d, 12 + i * 16, 4)] = L(12 + i * 16 + 8);
        int head = t["head"], hhea = t["hhea"]; em = U(head + 18); longLoca = U(head + 50) != 0; up = S(hhea + 4) / em; down = -S(hhea + 6) / em; wides = U(hhea + 34); hmtx = t["hmtx"]; glyf = t["glyf"]; loca = t["loca"]; glyphs = U(t["maxp"] + 4);
        if (t.TryGetValue("OS/2", out int os) && U(os) >= 2 && S(os + 86) > 0) xHigh = S(os + 86) / em;
        int cmap = t["cmap"]; for (int i = 0, n = U(cmap + 2); i < n; i++) { int s = cmap + L(cmap + 4 + i * 8 + 4); if (U(s) != 4) continue; int segs = U(s + 6) / 2, ends = s + 14, starts = ends + segs * 2 + 2, deltas = starts + segs * 2, offs = deltas + segs * 2;
          for (int q = 0; q < segs; q++) { int a = U(starts + q * 2), b = Math.Min(U(ends + q * 2), map.Length - 1), dl = U(deltas + q * 2), of = U(offs + q * 2); for (int c = a; c <= b; c++) { int g = of == 0 ? c + dl & 0xffff : U(offs + q * 2 + of + (c - a) * 2); if (of != 0 && g != 0) g = g + dl & 0xffff; map[c] = (ushort)g; } } break; }
        if (t.TryGetValue("GSUB", out int gs)) { Find(gs, forms, "ccmp", "liga", "clig", "calt", "rlig", "locl"); Find(gs, numerals, "tnum"); } if (t.TryGetValue("GPOS", out int gp)) Find(gp, kerns, "kern"); }
      // The rules behind the named features, in the order the font lists them.
      void Find(int g, List<Look> into, params string[] want) {
        int scripts = g + U(g + 4), feats = g + U(g + 6), looks = g + U(g + 8), sc = -1; for (int i = 0, n = U(scripts); i < n; i++) { string k = Encoding.ASCII.GetString(d, scripts + 2 + i * 6, 4); if (k == "latn" || k == "DFLT" && sc < 0) sc = scripts + U(scripts + 2 + i * 6 + 4); }
        if (sc < 0 || U(sc) == 0) return; int lang = sc + U(sc); var nums = new SortedSet<int>(); for (int i = 0, n = U(lang + 4); i < n; i++) { int f = feats + 2 + U(lang + 6 + i * 2) * 6; if (Array.IndexOf(want, Encoding.ASCII.GetString(d, f, 4)) < 0) continue; int at = feats + U(f + 4); for (int q = 0, m = U(at + 2); q < m; q++) nums.Add(U(at + 4 + q * 2)); }
        foreach (int i in nums) into.Add(Rule(looks, i)); }
      readonly Dictionary<int, Look> made = new Dictionary<int, Look>();
      Look Rule(int looks, int i) { int at = looks + U(looks + 2 + i * 2); if (made.TryGetValue(at, out var l)) return l; made[at] = l = new Look { type = U(at), looks = looks, subs = new int[U(at + 4)] }; for (int q = 0; q < l.subs.Length; q++) l.subs[q] = at + U(at + 6 + q * 2);
        if (l.subs.Length > 0 && (l.type == 7 || l.type == 9)) { l.type = U(l.subs[0] + 2); for (int q = 0; q < l.subs.Length; q++) l.subs[q] += L(l.subs[q] + 4); } return l; } // 7 and 9 only say that the rule itself stands further on
      int Covered(int c, int g) { int f = U(c), n = U(c + 2), lo = 0, hi = n - 1; while (lo <= hi) { int m = (lo + hi) >> 1; if (f == 1) { int v = U(c + 4 + m * 2); if (v == g) return m; if (v < g) lo = m + 1; else hi = m - 1; } else { int p = c + 4 + m * 6; if (g < U(p)) hi = m - 1; else if (g > U(p + 2)) lo = m + 1; else return U(p + 4) + g - U(p); } } return -1; }
      int ClassOf(int c, int g) { if (U(c) == 1) { int a = U(c + 2); return g >= a && g < a + U(c + 4) ? U(c + 6 + (g - a) * 2) : 0; } int lo = 0, hi = U(c + 2) - 1; while (lo <= hi) { int m = (lo + hi) >> 1, p = c + 4 + m * 6; if (g < U(p)) hi = m - 1; else if (g > U(p + 2)) lo = m + 1; else return U(p + 4); } return 0; }
      static int Bits(int v) { int n = 0; for (; v != 0; v &= v - 1) n++; return n; }

      public int Glyph(char c) => c < map.Length ? map[c] : 0;
      public float Adv(int g) => d == null ? 0.5f : U(hmtx + Math.Min(g, wides - 1) * 4) / em; public float Wide(char c) => Adv(Glyph(c));
      public float Up(float size) => Round(up * size); public float Down(float size) => Round(down * size);

      // How much closer or further apart two letters stand than their widths say.
      public float Kern(int a, int b) { int k = a << 16 | b; if (pairs.TryGetValue(k, out short v)) return v / em; int sum = 0; foreach (var l in kerns) if (l.type == 2) foreach (int s in l.subs) { int c = Covered(s + U(s + 2), a); if (c < 0) continue; int f1 = U(s + 4), f2 = U(s + 6), n1 = Bits(f1) * 2, n2 = Bits(f2) * 2, xa = (f1 & 4) != 0 ? Bits(f1 & 3) * 2 : -1;
          if (U(s) == 1) { int set = s + U(s + 10 + c * 2), lo = 0, hi = U(set) - 1, rec = 2 + n1 + n2; bool hit = false; while (lo <= hi) { int m = (lo + hi) >> 1, p = set + 2 + m * rec, g = U(p); if (g == b) { if (xa >= 0) sum += S(p + 2 + xa); hit = true; break; } if (g < b) lo = m + 1; else hi = m - 1; } if (hit) break; }
          else { int c1 = ClassOf(s + U(s + 8), a), c2 = ClassOf(s + U(s + 10), b); if (c2 == 0) continue; if (xa >= 0) sum += S(s + 16 + (c1 * U(s + 14) + c2) * (n1 + n2) + xa); break; } }
        pairs[k] = (short)sum; return sum / em; }

      // Joined letters and the like. g: the letters' shapes, c: which letter of the text each came from.
      public void Forms(ref int[] g, ref int[] c, ref int n, bool numbers) { if (numbers) foreach (var l in numerals) for (int i = 0; i < n; i++) One(l, g, c, ref n, i, 0); foreach (var l in forms) for (int i = 0; i < n; i++) One(l, g, c, ref n, i, 0); }
      bool One(Look l, int[] g, int[] c, ref int n, int i, int deep) {
        foreach (int s in l.subs) { int f = U(s);
          if (l.type == 1) { int at = Covered(s + U(s + 2), g[i]); if (at < 0) continue; g[i] = f == 1 ? g[i] + S(s + 4) & 0xffff : U(s + 6 + at * 2); return true; }
          if (l.type == 4) { int at = Covered(s + U(s + 2), g[i]); if (at < 0) continue; int set = s + U(s + 6 + at * 2); for (int q = 0, m = U(set); q < m; q++) { int lig = set + U(set + 2 + q * 2), len = U(lig + 2); if (i + len > n) continue; bool ok = true; for (int k = 1; k < len && ok; k++) ok = U(lig + 4 + (k - 1) * 2) == g[i + k]; if (!ok) continue; g[i] = U(lig); for (int k = i + len; k < n; k++) { g[k - len + 1] = g[k]; c[k - len + 1] = c[k]; } n -= len - 1; return true; } continue; }
          if (l.type == 6 && f == 3 && deep < 4) { int p = s + 2, back = U(p); p += 2; bool ok = i >= back; for (int k = 0; k < back && ok; k++) ok = Covered(s + U(p + k * 2), g[i - 1 - k]) >= 0; if (!ok) continue; p += back * 2; int inp = U(p); p += 2; ok = i + inp <= n; for (int k = 0; k < inp && ok; k++) ok = Covered(s + U(p + k * 2), g[i + k]) >= 0; if (!ok) continue; p += inp * 2; int ahead = U(p); p += 2; ok = i + inp + ahead <= n; for (int k = 0; k < ahead && ok; k++) ok = Covered(s + U(p + k * 2), g[i + inp + k]) >= 0; if (!ok) continue; p += ahead * 2;
            for (int k = 0, m = U(p); k < m; k++) One(Rule(l.looks, U(p + 2 + k * 4 + 2)), g, c, ref n, i + U(p + 2 + k * 4), deep + 1); return true; } }
        return false; }

      // The outline of a letter, drawn into the ink: y grows downwards there, and x0, y0 is where the pen stands.
      public bool Edges(int g, out float a, out float b, out float c, out float e) { a = b = c = e = 0; if (d == null || g >= glyphs) return false; int p = At(g); if (p < 0) return false; a = S(p + 2) / em; b = S(p + 4) / em; c = S(p + 6) / em; e = S(p + 8) / em; return true; }
      int At(int g) { int a = longLoca ? L(loca + g * 4) : U(loca + g * 2) * 2, b = longLoca ? L(loca + g * 4 + 4) : U(loca + g * 2 + 2) * 2; return a == b ? -1 : glyf + a; }
      static byte[] flag = new byte[256]; static float[] px = new float[256], py = new float[256];
      public void Trace(int g, float xx, float xy, float yx, float yy, float x0, float y0, int deep = 0) {
        int p = At(g); if (p < 0 || deep > 5) return; int cs = S(p); int q = p + 10;
        if (cs < 0) { int fl; do { fl = U(q); int g2 = U(q + 2); q += 4; float ox, oy; if ((fl & 1) != 0) { ox = S(q); oy = S(q + 2); q += 4; } else { ox = (sbyte)d[q]; oy = (sbyte)d[q + 1]; q += 2; } float a = 1, b = 0, c = 0, e = 1; if ((fl & 8) != 0) { a = e = S(q) / 16384f; q += 2; } else if ((fl & 64) != 0) { a = S(q) / 16384f; e = S(q + 2) / 16384f; q += 4; } else if ((fl & 128) != 0) { a = S(q) / 16384f; b = S(q + 2) / 16384f; c = S(q + 4) / 16384f; e = S(q + 6) / 16384f; q += 8; }
            Trace(g2, xx * a + yx * b, xy * a + yy * b, xx * c + yx * e, xy * c + yy * e, x0 + xx * ox + yx * oy, y0 + xy * ox + yy * oy, deep + 1); } while ((fl & 32) != 0); return; }
        int n = U(q + cs * 2 - 2) + 1, ends = q; q += cs * 2; q += 2 + U(q); if (flag.Length < n) { flag = new byte[n + 64]; px = new float[n + 64]; py = new float[n + 64]; }
        for (int i = 0; i < n;) { byte f = d[q++]; flag[i++] = f; if ((f & 8) != 0) for (int r = d[q++]; r > 0; r--) flag[i++] = f; } int v = 0; for (int i = 0; i < n; i++) { int f = flag[i]; if ((f & 2) != 0) v += (f & 16) != 0 ? d[q++] : -d[q++]; else if ((f & 16) == 0) { v += S(q); q += 2; } px[i] = v; } v = 0; for (int i = 0; i < n; i++) { int f = flag[i]; if ((f & 4) != 0) v += (f & 32) != 0 ? d[q++] : -d[q++]; else if ((f & 32) == 0) { v += S(q); q += 2; } py[i] = v; }
        for (int i = 0; i < n; i++) { float x = px[i], y = py[i]; px[i] = x0 + xx * x + yx * y; py[i] = y0 + xy * x + yy * y; }
        for (int k = 0, from = 0; k < cs; k++) { int to = U(ends + k * 2), m = to - from + 1; if (m >= 2) { int first = 0; while (first < m && (flag[from + first] & 1) == 0) first++; bool none = first == m; float sx = none ? (px[from] + px[to]) / 2 : px[from + first], sy = none ? (py[from] + py[to]) / 2 : py[from + first]; if (none) first = m - 1;
            float cx = sx, cy = sy; bool held = false; float hx = 0, hy = 0; for (int i = 1; i <= m; i++) { int at = from + (first + i) % m; float x = px[at], y = py[at]; if ((flag[at] & 1) != 0) { if (held) Ink.Curve(cx, cy, hx, hy, x, y); else Ink.Line(cx, cy, x, y); cx = x; cy = y; held = false; } else { if (held) { float mx = (hx + x) / 2, my = (hy + y) / 2; Ink.Curve(cx, cy, hx, hy, mx, my); cx = mx; cy = my; } hx = x; hy = y; held = true; } }
            if (held) Ink.Curve(cx, cy, hx, hy, sx, sy); else Ink.Line(cx, cy, sx, sy); } from = to + 1; } }
    }

    // ---------- boxes ----------
    public struct Rim { public float l, t, r, b; public float X => l + r; public float Y => t + b; }
    public enum K : byte { Block, Lines, Flex, Grid, Table, Rows, Row, Text, Span, Break, Pic }
    public sealed class Box {
      public El el; public Style s; public Box up, cb; public K k; public readonly List<Box> kids; public List<Box> outs; public bool pre, loose, alone, inline, gone; public int col, row; // cb: what an absolutely placed box is measured from; outs: the ones measured from this. alone: its margins stay inside
      public float x, y, w, h, inner, wide, sx, sy; public Rim m, p; public float outT, outB, first = No, last = No; public bool hollow, stale = true, queued, spill; public float room = No; internal float icw = -1, ich, ifw, ifh, wMin = No, wMax = No; internal Flow flow; public Layer layer;
      public Run run; public string shown; public readonly List<Frag> frags; public float shift; // inner, wide: how high and wide the contents are; first, last: how far down the letters of the first and last line stand
      public Box(K k) { this.k = k; if (k != K.Text && k != K.Break && k != K.Pic) kids = new List<Box>(); frags = kids != null && k != K.Span ? new List<Frag>() : null; }
      public float X => p.X + s.edge[0] + s.edge[2]; public float Y => p.Y + s.edge[1] + s.edge[3]; public float Lft => p.l + s.edge[0]; public float Tp => p.t + s.edge[1]; }
    public struct Frag { public Box box; public int a, b; public float x, y; } // part of a text on one line: letters a to b, the pen's start, the line the letters stand on
    static Style plain; static Box root; static bool treeOld = true; static readonly List<Box> work = new List<Box>(), redo = new List<Box>();

    static bool Blank(string s) { foreach (char c in s) if (c != ' ' && c != '\n' && c != '\t' && c != '\r') return false; return true; }
    static bool OwnFlow(Style s) => s.show == D.InlineBlock || s.show == D.InlineFlex || s.show == D.Flex || s.show == D.Grid || s.show == D.Cell || s.over != 0;
    static Box Make(El e, Style s, Box up, bool pre, bool block) { // block: stands in a row of its own whatever its style says (inside flex and grid)
      bool loose = s.pos >= 2, inline = !loose && !block && (s.show == D.Inline || s.show == D.InlineBlock || s.show == D.InlineFlex); K k = pre ? K.Lines : e.tag == "canvas" || e.tag == "svg" || e.tag == "img" ? K.Pic : e.tag == "br" ? K.Break : inline && s.show == D.Inline ? K.Span : s.show == D.Flex || s.show == D.InlineFlex ? K.Flex : s.show == D.Grid ? K.Grid : s.show == D.Table ? K.Table : s.show == D.Rows ? K.Rows : s.show == D.Row ? K.Row : K.Block;
      var b = new Box(k) { el = e, s = s, up = up, pre = pre, loose = loose, inline = inline, alone = loose || block || OwnFlow(s) }; if (!pre) e.box = b; if (!pre && b.kids != null) Fill(b); if (b.k == K.Span) foreach (var c in b.kids) if (!c.loose && !c.inline && c.k != K.Text && c.k != K.Break) { var q = new Box(K.Block) { el = e, s = s, up = up }; e.box = q; Fill(q); return q; } // a block inside a run of text breaks that run up
      return b; }
    static Box Words(El e, Style s, Box up) { var b = new Box(K.Text) { el = e, s = s, up = up, inline = true }; e.box = b; return b; }
    static void Wrap(Box b, List<Box> run) { if (run.Count == 0) return; bool any = false; foreach (var c in run) if (!c.loose && !(c.k == K.Text && c.s.white != 2 && Blank(c.el.str))) { any = true; break; } if (!any) { foreach (var c in run) if (c.loose) b.kids.Add(c); run.Clear(); return; } var a = new Box(K.Lines) { s = new Style(b.s) { show = D.Block }, up = b, alone = b.k == K.Flex || b.k == K.Grid }; foreach (var c in run) { c.up = a; a.kids.Add(c); } run.Clear(); b.kids.Add(a); }
    static readonly Stack<List<Box>> spare = new Stack<List<Box>>();
    static void Fill(Box b) { // (re)makes what stands inside a box from the elements inside its element
      foreach (var c in b.kids) Drop(c); b.kids.Clear(); var all = spare.Count > 0 ? spare.Pop() : new List<Box>(); all.Clear(); bool block = b.k == K.Flex || b.k == K.Grid; var e = b.el;
      if (b.s.before != null && b.s.before.show != D.None) all.Add(Make(e, b.s.before, b, true, block)); foreach (var c in e.kids) { if (c.tag == El.Text) { if (c.str != "") all.Add(Words(c, b.s, b)); } else if (c.st != null && c.st.show != D.None) all.Add(Make(c, c.st, b, false, block)); }
      if (b.k == K.Block || b.k == K.Lines) { bool any = false; foreach (var c in all) if (!c.loose && !c.inline) { any = true; break; } b.k = any ? K.Block : K.Lines; }
      if (b.k == K.Lines || b.k == K.Span) b.kids.AddRange(all); else { var run = spare.Count > 0 ? spare.Pop() : new List<Box>(); run.Clear(); foreach (var c in all) if (c.inline) run.Add(c); else if (c.loose && run.Count > 0 && !block) run.Add(c); else { Wrap(b, run); b.kids.Add(c); } Wrap(b, run); spare.Push(run); }
      if (b.frags != null) b.frags.Clear(); all.Clear(); spare.Push(all); treeOld = true; }
    static void Drop(Box b) { b.gone = true; b.layer = null; if (b.kids != null) foreach (var c in b.kids) Drop(c); }

    // ---------- what changed ----------
    // The layout of a box is old, and so is that of everything it stands in, up to something that is placed by itself.
    static Len Now(Box b) => !b.pre && b.el?.fx != null && b.el.fx.wideOn ? b.el.fx.wide : b.s.L[Wide]; // the width it is given, or has got to on the way there
    // A bar that grows: nothing else hangs on an empty box in a row of blocks, so it is made longer where it stands.
    static void Stretch(Box b) { if (b == null || b.gone) return; var u = b.up; var l = Now(b); if (b.stale || u == null || u.stale || b.loose || b.k != K.Block || u.k != K.Block || l.u != 2 || b.kids != null && b.kids.Count > 0 || u.w <= 0) { Relay(b); pending = true; return; } b.w = Given(l, u.w - u.X, b.s.border, b.X); Repaint(b); }
    static void Relay(Box b) { for (var p = b; p != null; p = p.up) { p.stale = true; p.wMin = p.wMax = No; p.flow = null; if (p.up == null || p.loose) { if (!p.queued) { p.queued = true; work.Add(p); } return; } } }
    static void Repaint(Box b) { for (var p = b; p != null; p = p.up) if (p.layer != null) { p.layer.old = true; dirty = true; return; } }
    static void Moved(El e) { dirty = true; } static bool dirty = true;
    public static void Touch(El e, byte what) { e.touched |= what; if (e.st == null) return; for (var p = e.parent; p != null && !p.inside; p = p.parent) p.inside = true; if (e.parent == null) e.inside = true; pending = true; } static bool pending = true; // what: 1 its own style, 2 names (rules for those inside may fit differently), 4 other children
    public static void Scrolls() => dirty = true;
    public static void Letters(El text) { var b = text.box; if (b == null || b.gone) { if (text.parent != null) Touch(text.parent, 4); return; } b.run = null; Relay(b); pending = true; }

    static void Restyle(El e, Style up, bool all) { // all: everything below has to look again
      byte t = e.touched; bool look = all || t != 0 || e.st == null, deep = all, fill = (t & 4) != 0; e.touched = 0; bool inside = e.inside; e.inside = false;
      if (look && (all || (t & 3) != 0 || e.st == null)) { var old = e.st; Style s = null; if (!all && t == 1 && old != null && old.before == null) s = e.style.Quick(old, up); bool quick = s != null; if (s == null) { s = Work(e, up, false); if (s.show != D.None) s.before = Work(e, s, true); } int d = Differ(old, s);
        if (d != 0) { e.st = s; if (s.show == D.None) { if (old != null && old.show != D.None) { Drop(e); Forget(e); if (e.parent?.box != null) Redo(e.parent); } Forget(e); return; }
          Glide(e, old, s); if (old == null || old.show == D.None) { deep = true; if (e.box == null || e.box.gone) { if (e.parent != null) Redo(e.parent); } } else if ((d & 8) != 0) Redo(e.parent ?? e); else if (e.box != null) { Recast(e.box, s); if ((d & 4) != 0) Relay(e.box); if ((d & 2) != 0) Repaint(e.box); if (e.box.layer == null && Lifts(e.box)) treeOld = true; dirty = true; } }
        else if (old != null && s != old) { e.st = s; if (e.box != null) Recast(e.box, s); if (s.show == D.None) return; if (s.going != old.going || s.playing != old.playing) Glide(e, old, s); } else if (s.show == D.None) return;
        if (!deep) deep = (t & 2) != 0 || !quick && (old == null || Handed(old, s)); }
      else if (e.st.show == D.None) return; if (fill && e.st != null) Redo(e); if (!deep && !inside && !fill || e.tag == "svg") return; foreach (var k in e.kids) if (k.tag != El.Text && (deep || k.touched != 0 || k.inside || k.st == null)) Restyle(k, e.st, deep); }
    static bool Handed(Style a, Style b) => a.color != b.color || a.colorOf != b.colorOf || a.shade != b.shade || a.shX != b.shX || a.shY != b.shY || a.shBlur != b.shBlur || a.family != b.family || a.weight != b.weight || a.italic != b.italic || a.upper != b.upper || a.tabular != b.tabular || a.size != b.size || a.line != b.line || a.linePx != b.linePx || a.letter != b.letter || a.align != b.align || a.white != b.white || a.vars != b.vars && !(a.vars == null || b.vars == null || a.vars.Count != b.vars.Count);
    static void Recast(Box b, Style s) { var was = b.s; b.s = s; if (b.kids == null) return; foreach (var c in b.kids) { if (c.pre) { if (s.before != null) c.s = s.before; } else if (c.k == K.Text && c.s == was) { if (c.s.face != s.face || c.s.size != s.size || c.s.letter != s.letter || c.s.upper != s.upper || c.s.tabular != s.tabular) c.run = null; c.s = s; } else if (c.el == null) { var a = new Style(s) { show = D.Block }; Recast(c, a); bool other = was == null || was.face != s.face || was.size != s.size || was.letter != s.letter || was.upper != s.upper || was.tabular != s.tabular; foreach (var q in c.kids) if (q.k == K.Text && q.s == was) { if (other) q.run = null; q.s = s; } c.flow = null; c.stale = true; c.wMin = c.wMax = No; } } }
    static void Forget(El e) { foreach (var k in e.kids) { if (k.st != null || k.box != null) { Drop(k); k.st = null; k.box = null; k.touched = 0; k.inside = false; Forget(k); } } } // nobody sees what is inside a hidden element
    static void Redo(El e) { while (e != null && (e.box == null || e.box.gone || e.box.k == K.Span || e.box.k == K.Text)) { if (e.st == null || e.st.show == D.None) return; e = e.parent; } if (e == null) return; if (e.box.k == K.Pic) Repaint(e.box); else if (!redo.Contains(e.box)) redo.Add(e.box); }

    // Brings styles, boxes and places up to date with what the game wrote. Nothing is painted yet.
    public static void Settle() {
      if (!ready) return; if (!pending && work.Count == 0) return; now = Clock(); var body = Page.Body; if (plain == null) { plain = Work(Page.Root, null, false); Page.Root.st = plain; }
      for (int turn = 0; turn < 4 && (pending || work.Count > 0 || treeOld); turn++) {
        if (pending) { pending = false; Restyle(body, plain, body.st == null); if (root == null) { root = Make(body, body.st, null, false, true); root.loose = true; redo.Clear(); Relay(root); treeOld = true; }
          for (int i = 0; i < redo.Count; i++) { var b = redo[i]; if (b.gone) continue; Fill(b); Relay(b); Repaint(b); } redo.Clear(); }
        if (treeOld) Tree(); dirty = true;
        for (int i = 0; i < work.Count; i++) { var b = work[i]; b.queued = false; if (!b.gone) Place(b); for (int k = 0; k < after.Count; k++) if (after[k].outs != null && !after[k].gone) foreach (var o in after[k].outs) Place(o); after.Clear(); } work.Clear(); } }
    static bool ready; static readonly List<Box> after = new List<Box>();

    // ---------- letters in a row ----------
    public sealed class Run { public int[] g, c; public byte[] f; public float[] w; public int n; public string s; } // g: the letters' shapes, c: which letter of the text each belongs to, f: the face, w: how far the pen moves on
    static int[] sg = new int[256], sc = new int[256];
    static Run Shape(string s, Style st) {
      if (st.upper) s = s.ToUpperInvariant(); int len = s.Length; if (sg.Length < len) { sg = new int[len + 64]; sc = new int[len + 64]; } var r = new Run { s = s }; var gs = new List<int>(len); int at = 0; r.g = new int[len]; r.c = new int[len]; r.f = new byte[len]; r.w = new float[len];
      while (at < len) { var f = Faces.For(st.face, s[at]); int e = at + 1; while (e < len && (Faces.For(st.face, s[e]) == f || s[e] == ' ' && f == st.face)) e++; int n = 0; for (int i = at; i < e; i++) { sg[n] = f.Glyph(s[i] == '\n' ? ' ' : s[i]); sc[n++] = i; } if (st.letter == 0) f.Forms(ref sg, ref sc, ref n, st.tabular); else if (st.tabular) f.Forms(ref sg, ref sc, ref n, true);
        for (int i = 0; i < n; i++) { float w = f.Adv(sg[i]); if (i + 1 < n) w += f.Kern(sg[i], sg[i + 1]); r.g[r.n] = sg[i]; r.c[r.n] = sc[i]; r.f[r.n] = (byte)f.no; r.w[r.n++] = w * st.size + st.letter; } at = e; }
      return r; }

    internal sealed class Flow { public string s; public float[] beg, at, end; public readonly List<Piece> pieces = new List<Piece>(); public bool atoms; public float iw; } internal struct Piece { public Box box; public int a, b; }
    static readonly StringBuilder say = new StringBuilder(); static bool space;
    // The text of a block as one string, with every small box in it standing for one sign, and where each sign would stand on an endless line.
    static Flow Prepare(Box b, float iw) {
      if (b.flow != null && (!b.flow.atoms || b.flow.iw == iw)) return b.flow; var f = new Flow { iw = iw }; foreach (var c in b.kids) Atoms(c, iw, b.room, f); say.Clear(); space = b.s.white != 2; foreach (var c in b.kids) Gather(c, f); f.s = say.ToString(); int n = f.s.Length; f.beg = new float[n + 1]; f.at = new float[n + 1]; f.end = new float[n + 1]; float x = 0; int p = 0; foreach (var c in b.kids) Stand(c, f, ref x, ref p); f.beg[n] = f.at[n] = f.end[n] = x; b.flow = f; return f; }
    static void Atoms(Box c, float iw, float ih, Flow f) { if (c.loose) return; if (c.k == K.Span) { Rims(c, iw); foreach (var q in c.kids) Atoms(q, iw, ih, f); } else if (c.k != K.Text && c.k != K.Break) { f.atoms = true; Rims(c, iw); float av = iw - c.m.X; Lay(c, iw, ih, c.k == K.Pic || c.s.L[Wide].Set ? No : Math.Min(Math.Max(Want(c, false), av), Want(c, true))); } }
    static void Gather(Box c, Flow f) {
      int a = say.Length; if (c.loose) { f.pieces.Add(new Piece { box = c, a = a, b = a }); return; } if (c.k == K.Text) { string t = c.el.str; if (c.s.white != 2) { bool same = true, sp = space; foreach (char q in t) { bool w = q == ' ' || q == '\n' || q == '\t' || q == '\r'; if (w && (sp || q != ' ')) { same = false; break; } sp = w; } if (same) say.Append(t); else foreach (char q in t) { if (q == ' ' || q == '\n' || q == '\t' || q == '\r') { if (!space) say.Append(' '); space = true; } else { say.Append(q); space = false; } } if (same) space = sp; } else say.Append(t);
        string u = say.Length - a == t.Length && c.s.white != 2 && c.run != null && c.shown == t ? t : say.ToString(a, say.Length - a); if (c.run == null || c.shown != u) { c.shown = u; c.run = Shape(u, c.s); } }
      else if (c.k == K.Break) { say.Append('\n'); space = true; } else if (c.k == K.Span) foreach (var q in c.kids) Gather(q, f); else { say.Append('\ufffc'); space = false; } f.pieces.Add(new Piece { box = c, a = a, b = say.Length }); }
    static void Stand(Box c, Flow f, ref float x, ref int p) {
      if (c.loose) return; if (c.k == K.Text) { var r = c.run; for (int i = 0; i < r.n; i++) { int from = p + r.c[i], to = p + (i + 1 < r.n ? r.c[i + 1] : r.s.Length); if (i == 0) from = p; for (int q = from; q < to; q++) { f.beg[q] = f.at[q] = x; f.end[q] = x + r.w[i]; } x += r.w[i]; } p += r.s.Length; }
      else if (c.k == K.Break) { f.beg[p] = f.at[p] = f.end[p] = x; p++; } else if (c.k == K.Span) { int a = p; float x0 = x; x += c.m.l + c.Lft; foreach (var q in c.kids) Stand(q, f, ref x, ref p); if (p > a) { f.beg[a] = x0; x += c.m.r + c.p.r + c.s.edge[2]; f.end[p - 1] = x; } else x = x0; } else { f.beg[p] = f.at[p] = x; x += c.m.X + c.w; f.end[p] = x; p++; } }

    static bool Alpha(char c) => char.IsLetter(c); static bool Shut(char c) => ",.;:!?)/]}'\"\u2019\u201d\u2026-\u2013".IndexOf(c) >= 0;
    static bool MayBreak(string s, int i) { // before the sign at i
      char c = s[i], p = s[i - 1]; if (p == '\n') return true; if (c == ' ' || c == '\n') return false; if (p == ' ') return true; if (p == '\u00a0' || c == '\u00a0') return false; if (p == '\ufffc') return !Shut(c); if (c == '\ufffc') return "([{'\"\u201c\u2018".IndexOf(p) < 0;
      if (p == '-') return Alpha(c) && i > 1 && s[i - 2] != ' '; if (p == '\u2014' || c == '\u2014') return p != c && !Shut(c); if (p == '\u2013' || p == '\u2026') return Alpha(c); if (p == '?' || p == '/') return p == '?' && Alpha(c); return false; }

    // Breaks the text of a block into lines and puts everything in its place. Gives the height it takes.
    static float LayLines(Box b, float iw) {
      var f = Prepare(b, iw); var s = f.s; int n = s.Length; b.frags.Clear(); b.first = b.last = No; b.wide = 0; float y = 0, x0 = b.Lft, y0 = b.Tp; bool one = b.s.white == 1; int from = 0; foreach (var c in b.kids) Union(c, true);
      bool any = false; foreach (var p in f.pieces) if (!p.box.loose && p.b > p.a) { any = true; break; } if (!any || b.s.white != 2 && Blank(s) && s.IndexOf('\n') < 0) { foreach (var p in f.pieces) if (p.box.loose) { p.box.sx = x0; p.box.sy = y0; } return 0; }
      while (from < n) { int cut = from, i = from + 1; for (; ; i++) { if (i < n && !MayBreak(s, i)) continue; int t = i; while (t > from + 1 && s[t - 1] == ' ') t--; if (!one && cut > from && f.end[t - 1] - f.beg[from] > iw + 0.02f) break; cut = i; if (i >= n || s[i - 1] == '\n') break; }
        int to = cut, trim = to; while (trim > from && (s[trim - 1] == ' ' || s[trim - 1] == '\n')) trim--; float w = trim > from ? f.end[trim - 1] - f.beg[from] : 0; if (w > b.wide) b.wide = w; float off = b.s.align == 0 || w > iw ? 0 : b.s.align == 1 ? (iw - w) / 2 : iw - w;
        Struts(b.s, out float up, out float down, null); foreach (var p in f.pieces) { var c = p.box; if (c.loose || p.b <= from || p.a >= to) continue; if (c.k == K.Text) { Struts(c.s, out float u, out float d, c.run); up = Math.Max(up, u); down = Math.Max(down, d); } else if (c.k != K.Span && c.k != K.Break) { Atom(c, out float u, out float d); up = Math.Max(up, u); down = Math.Max(down, d); } }
        float line = y + up; if (b.first != b.first) b.first = y0 + line; b.last = y0 + line;
        foreach (var p in f.pieces) { var c = p.box; if (c.loose) { if (p.a >= from && (p.a < to || to == n)) { c.sx = x0 + off + (p.a < n ? f.at[p.a] : f.end[n]) - f.beg[from]; c.sy = y0 + y; } continue; } if (p.b <= from || p.a >= to) continue;
          if (c.k == K.Text) { int a = Math.Max(p.a, from), e = Math.Min(p.b, trim); float x = x0 + off + f.at[a < n ? a : n] - f.beg[from]; if (e > a) { b.frags.Add(new Frag { box = c, a = a - p.a, b = e - p.a, x = x, y = y0 + line }); float uu = c.s.face.Up(c.s.size), dd = c.s.face.Down(c.s.size); Union(c, x, y0 + line - uu, f.at[e - 1] - f.at[a] + (EndOf(f, p, e - 1)), uu + dd); } }
          else if (c.k != K.Span && c.k != K.Break) { Atom(c, out float u, out _); c.x = x0 + off + f.at[p.a] - f.beg[from] + c.m.l; c.y = y0 + line - u + c.m.t; } }
        y += up + down; from = to; }
      foreach (var c in b.kids) Around(c); return y; }
    static float EndOf(Flow f, in Piece p, int i) { var r = p.box.run; for (int k = r.n - 1; k >= 0; k--) if (r.c[k] <= i - p.a) return r.w[k]; return 0; }
    // How far a style's letters reach above and below the line they stand on, with the room its line height gives.
    static void Struts(Style s, out float up, out float down, Run r) { float a = s.face.Up(s.size), d = s.face.Down(s.size), L = s.LineHigh; if (L < 0) { up = a; down = d; if (r != null) for (int i = 0; i < r.n; i++) if (r.f[i] != s.face.no) { var o = Faces.all[r.f[i]]; if (o == null) continue; up = Math.Max(up, o.Up(s.size)); down = Math.Max(down, o.Down(s.size)); } return; } float over = (float)Math.Floor((L - a - d) / 2); up = a + over; down = L - up; }
    static void Atom(Box c, out float up, out float down) { float h = c.h + c.m.Y; if (c.s.valign == 1) { float mid = c.up.s.face.xHigh * c.up.s.size / 2; up = h / 2 + mid; down = h - up; } else { float at = c.k == K.Pic || c.s.over != 0 || c.last != c.last ? c.h + c.m.b : c.k == K.Flex ? c.first : c.last; up = c.m.t + at; down = h - up; } }
    static void Union(Box c, bool clear) { if (c.k == K.Text || c.k == K.Span) { c.w = -1; if (c.kids != null) foreach (var q in c.kids) Union(q, true); } }
    static void Union(Box c, float x, float y, float w, float h) { if (c.w < 0) { c.x = x; c.y = y; c.w = w; c.h = h; } else { float r = Math.Max(c.x + c.w, x + w), d = Math.Max(c.y + c.h, y + h); c.x = Math.Min(c.x, x); c.y = Math.Min(c.y, y); c.w = r - c.x; c.h = d - c.y; } }
    static void Around(Box c) { if (c.k != K.Span) return; float up = c.s.face.Up(c.s.size) + c.Tp, down = c.s.face.Down(c.s.size) + c.p.b + c.s.edge[3]; foreach (var q in c.kids) { Around(q); if (q.loose || q.k == K.Break || q.w < 0) continue; if (q.k == K.Text) Union(c, q.x, q.y + q.s.face.Up(q.s.size) - up, q.w, q.h - q.s.face.Up(q.s.size) - q.s.face.Down(q.s.size) + up + down); else if (c.w < 0) Union(c, q.x, q.y, q.w, q.h); else { float y = c.y, h = c.h; Union(c, q.x - q.m.l, y, q.w + q.m.X, h); } } if (c.w >= 0) { c.x -= c.Lft; c.w += c.X; } }

    // ---------- sizes ----------
    static void Rims(Box b, float cw) { if (b.s == null || b.k == K.Text) return; var l = b.s.L; b.p.l = l[PL].Of(cw); b.p.t = l[PT].Of(cw); b.p.r = l[PR].Of(cw); b.p.b = l[PB].Of(cw); b.m.l = l[ML].Of(cw); b.m.t = l[MT].Of(cw); b.m.r = l[MR].Of(cw); b.m.b = l[MB].Of(cw); }
    static float Given(Len l, float whole, bool border, float extra) { if (!l.Set || l.u == 2 && whole != whole) return No; float v = l.Of(whole); return border ? Math.Max(v, extra) : v + extra; }
    static float Bound(Box b, float v, float whole, bool high) { var s = b.s; float ex = high ? b.Y : b.X, most = Given(s.L[high ? MaxH : MaxW], whole, s.border, ex), least = Given(s.L[high ? MinH : MinW], whole, s.border, ex); if (Is(most) && v > most) v = most; if (Is(least) && v < least) v = least; return Math.Max(v, ex); }
    static float Native(Box b, bool high) { if (b.el.tag != "canvas") return high ? 150 * Px : 300 * Px; return b.el.Number(high ? "height" : "width", high ? 150 : 300) * H / 720; }

    // The width a box would like to have: with all its text on one line (most), or broken wherever it may be.
    static float Want(Box b, bool most) {
      float known = most ? b.wMax : b.wMin; if (Is(known)) return known; if (b.k == K.Text) return 0; Rims(b, 0); var s = b.s; float ex = b.X, v; if (s.L[Wide].u == 1) v = Given(s.L[Wide], 0, s.border, ex); else v = ex + (b.k == K.Pic ? s.L[Wide].u == 2 ? 0 : Native(b, false) : Inside(b, most));
      if (s.L[MaxW].u == 1) v = Math.Min(v, Given(s.L[MaxW], 0, s.border, ex)); if (s.L[MinW].u == 1) v = Math.Max(v, Given(s.L[MinW], 0, s.border, ex)); if (most) b.wMax = v; else b.wMin = v; return v; }
    static float Inside(Box b, bool most) {
      float r = 0; if (b.k == K.Lines) { var f = Prepare(b, 1e6f); var s = f.s; int n = s.Length, from = 0; for (int i = 1; i <= n; i++) if (i == n || s[i - 1] == '\n' || !most && b.s.white != 1 && MayBreak(s, i)) { int t = i; while (t > from && (s[t - 1] == ' ' || s[t - 1] == '\n')) t--; if (t > from) r = Math.Max(r, f.end[t - 1] - f.beg[from]); from = i; } return r; }
      if (b.k == K.Grid) { var c = Columns(b); int n = c.Length; var w = new float[n]; Cells(b, n); foreach (var q in b.kids) if (!q.loose && c[q.col].u != 1) w[q.col] = Math.Max(w[q.col], Want(q, most) + q.m.X); for (int i = 0; i < n; i++) r += c[i].u == 1 ? c[i].v : w[i]; return r + b.s.gapC * (n - 1); }
      bool side = b.k == K.Flex && !b.s.column || b.k == K.Row; int count = 0; foreach (var q in b.kids) { if (q.loose) continue; float w = Want(q, most) + q.m.X; if (side) r += w; else r = Math.Max(r, w); count++; } if (side && count > 1) r += b.s.gapC * (count - 1); return r; }

    // Lays a box out. cw, ch: the room it stands in (No: not known yet); fw, fh: a size it is made to have, borders and all.
    static void Lay(Box b, float cw, float ch, float fw = No, float fh = No) {
      if (!b.stale && Eq(b.icw, cw) && Eq(b.ich, ch) && Eq(b.ifw, fw) && Eq(b.ifh, fh)) return; b.icw = cw; b.ich = ch; b.ifw = fw; b.ifh = fh; b.stale = false; if (b.outs != null) after.Add(b); Repaint(b);
      Rims(b, cw); var s = b.s; float ex = b.X, ey = b.Y, w = fw; if (!Is(w)) { w = Given(Now(b), cw, s.border, ex); if (!Is(w)) w = b.k == K.Pic ? Native(b, false) + ex : cw - b.m.X; w = Bound(b, w, cw, false); }
      float h = fh; if (!Is(h)) { h = Given(s.L[High], ch, s.border, ey); if (Is(h)) h = Bound(b, h, ch, true); else if (b.k == K.Pic) h = Native(b, true) + ey; } float iw = Math.Max(0, w - ex), ih = Is(h) ? Math.Max(0, h - ey) : No, c = 0; b.w = w; b.outT = b.m.t; b.outB = b.m.b; b.hollow = false; b.wide = iw; if (!Eq(b.room, ih)) { b.room = ih; b.flow = null; } if (b.frags != null) b.frags.Clear();
      switch (b.k) { case K.Lines: c = LayLines(b, iw); b.hollow = c == 0 && !Is(h) && ey == 0 && !b.alone; break; case K.Block: case K.Rows: c = Stack(b, iw, ih); break; case K.Flex: c = Bend(b, iw, ih); break; case K.Grid: c = Squares(b, iw); break; case K.Table: c = Sheet(b, iw); break; case K.Row: c = ih; break; }
      if (b.hollow) { b.outT = Math.Max(b.outT, b.outB); b.outB = 0; } if (!Is(h)) h = Bound(b, c + ey, ch, true); b.h = h; b.inner = c;
      if (s.show == D.Cell && Is(fh) && s.valign != 2) { float by = (h - ey - c) / 2; if (by > 0) Lower(b, by); }
      if (s.over != 0) { bool spill = c > h - ey + 0.5f || b.wide > iw + 0.5f; if (b.kids != null) foreach (var q in b.kids) if (!q.loose && q.k != K.Text && q.k != K.Span && q.x + q.w > w - s.edge[2] + 0.5f) spill = true; if (spill != b.spill) { b.spill = spill; if (s.over == 1) treeOld = true; } } }
    static void Lower(Box b, float by) { if (b.k == K.Lines) { for (int i = 0; i < b.frags.Count; i++) { var f = b.frags[i]; f.y += by; b.frags[i] = f; } } foreach (var q in b.kids) Down(q, by); b.first += by; b.last += by; } static void Down(Box q, float by) { q.y += by; if (q.k == K.Span) foreach (var c in q.kids) Down(c, by); }
    static float Merge(float a, float b) => a >= 0 && b >= 0 ? Math.Max(a, b) : a < 0 && b < 0 ? Math.Min(a, b) : a + b;

    // Boxes one below the other. Margins that touch become one, also through the edge of a box that has neither padding nor border there.
    static float Stack(Box b, float iw, float ih) {
      float at = 0, wait = 0, x0 = b.Lft, y0 = b.Tp; bool first = true, open = !b.alone && y0 == 0, shut = b.alone || b.p.b + b.s.edge[3] > 0 || Is(ih); b.first = b.last = No;
      foreach (var c in b.kids) { if (c.loose) { c.sx = x0; c.sy = y0 + at + wait; continue; } Lay(c, iw, ih); wait = Merge(wait, c.outT); if (c.hollow) { c.x = x0 + c.m.l; c.y = y0 + (first && open ? 0 : at + wait); continue; }
        if (first && open) { b.outT = Merge(b.outT, wait); wait = 0; } first = false; at += wait; float side = iw - c.w - c.m.X; bool la = c.s.L[ML].u == 4, ra = c.s.L[MR].u == 4; c.x = x0 + c.m.l + (la && side > 0 ? ra ? side / 2 : side : 0); c.y = y0 + at; at += c.h; wait = c.outB; if (!Is(b.first) && Is(c.first)) b.first = c.y + c.first; if (Is(c.last)) b.last = c.y + c.last; }
      if (first) { if (!shut && open) { b.outT = Merge(b.outT, wait); b.hollow = true; return 0; } return shut ? at + wait : at; } if (shut) return Math.Max(0, at + (b.alone || b.p.b + b.s.edge[3] > 0 ? wait : 0)); b.outB = Merge(b.outB, wait); return at; }

    // A row or a column whose boxes share the room between them.
    static Box[] fi = new Box[16]; static float[] fb = new float[16], fl = new float[16], fs = new float[16]; static bool[] fz = new bool[16];
    static float Bend(Box b, float iw, float ih) {
      int n = 0, start = used; foreach (var c in b.kids) if (!c.loose) n++; used += n; if (fi.Length < used) { int m = used * 2; Array.Resize(ref fi, m); Array.Resize(ref fb, m); Array.Resize(ref fl, m); Array.Resize(ref fs, m); Array.Resize(ref fz, m); } int e = start; foreach (var c in b.kids) if (!c.loose) fi[e++] = c;
      bool col = b.s.column; float x0 = b.Lft, y0 = b.Tp, gap = col ? b.s.gapR : b.s.gapC, room = col ? ih : iw, sum = n > 1 ? gap * (n - 1) : 0, grow = 0, shrink = 0;
      for (int i = start; i < e; i++) { var c = fi[i]; var s = c.s; Rims(c, iw); float ex = col ? c.Y : c.X; var basis = s.L[Basis].Set ? s.L[Basis] : s.L[col ? High : Wide]; float v = Given(basis, room, s.border, ex), least;
        if (col) { bool wide = Side(b, c) == 0 && !s.L[Wide].Set; float cwid = wide ? Bound(c, iw - c.m.X, iw, false) : Fit(c, iw); if (!Is(v)) { Lay(c, iw, No, cwid); v = c.h; least = v; } else { least = 0; if (s.over == 0 && !s.L[MinH].Set) { Lay(c, iw, No, cwid); least = Math.Min(c.h, Is(Given(s.L[High], ih, s.border, ex)) ? Given(s.L[High], ih, s.border, ex) : c.h); } } if (s.over != 0 || s.L[MinH].Set) least = ex; }
        else { if (!Is(v)) v = Want(c, true); least = s.over != 0 || s.L[MinW].Set ? ex : Want(c, false); if (s.L[Wide].Set) { float g = Given(s.L[Wide], iw, s.border, ex); if (Is(g)) least = Math.Min(least, g); } }
        fb[i] = v; fl[i] = least; fz[i] = false; float hyp = Math.Max(Bound(c, v, room, col), least); fs[i] = hyp; sum += hyp + (col ? c.m.Y : c.m.X); }
      if (Is(room)) { bool up = sum < room; for (int turn = 0; turn <= n; turn++) { float used2 = n > 1 ? gap * (n - 1) : 0; grow = shrink = 0; for (int i = start; i < e; i++) { var c = fi[i]; used2 += (fz[i] ? fs[i] : fb[i]) + (col ? c.m.Y : c.m.X); if (fz[i]) continue; grow += c.s.grow; shrink += c.s.shrink * Math.Max(0, fb[i] - (col ? c.Y : c.X)); }
          float left = room - used2; if (up ? grow <= 0 : shrink <= 0) { for (int i = start; i < e; i++) if (!fz[i]) fs[i] = Math.Max(Bound(fi[i], fb[i], room, col), fl[i]); break; } float off = 0; for (int i = start; i < e; i++) { if (fz[i]) continue; var c = fi[i]; float want = fb[i] + (up ? left * c.s.grow / Math.Max(1, grow) : left * c.s.shrink * Math.Max(0, fb[i] - (col ? c.Y : c.X)) / shrink), got = Math.Max(Bound(c, want, room, col), fl[i]); fs[i] = got; off += got - want; }
          if (Math.Abs(off) < 0.01f) break; bool any = false; for (int i = start; i < e; i++) { if (fz[i]) continue; var c = fi[i]; float want = fb[i] + (up ? left * c.s.grow / Math.Max(1, grow) : left * c.s.shrink * Math.Max(0, fb[i] - (col ? c.Y : c.X)) / shrink); if (off > 0 ? fs[i] > want + 0.001f : fs[i] < want - 0.001f) { fz[i] = true; any = true; } } if (!any) break; } }
      float total = n > 1 ? gap * (n - 1) : 0, cross = 0, above = 0, below = 0; int autos = 0;
      for (int i = start; i < e; i++) { var c = fi[i]; if (col) { bool wide = Side(b, c) == 0 && !c.s.L[Wide].Set; Lay(c, iw, ih, wide ? Bound(c, iw - c.m.X, iw, false) : Fit(c, iw), fs[i]); total += c.h + c.m.Y; cross = Math.Max(cross, c.w + c.m.X); if (c.s.L[MT].u == 4) autos++; if (c.s.L[MB].u == 4) autos++; }
        else { Lay(c, iw, ih, fs[i]); total += c.w + c.m.X; if (Side(b, c) == 3) { float at = Is(c.first) ? c.first : c.h; above = Math.Max(above, at + c.m.t); below = Math.Max(below, c.h - at + c.m.b); } else cross = Math.Max(cross, c.h + c.m.Y); if (c.s.L[ML].u == 4) autos++; if (c.s.L[MR].u == 4) autos++; } }
      cross = Math.Max(cross, above + below); if (col) cross = iw; else if (Is(ih)) cross = ih; float free = Is(room) ? room - total : 0, pos = 0, more = 0; if (autos > 0 && free > 0) more = free / autos; else if (b.s.justify == 1) pos = free / 2; else if (b.s.justify == 2) pos = free; else if (b.s.justify == 3 && n > 1 && free > 0) gap += free / (n - 1); b.first = b.last = No;
      for (int i = start; i < e; i++) { var c = fi[i]; int side = Side(b, c); if (col) { if (more > 0 && c.s.L[MT].u == 4) pos += more; float spare = iw - c.w - c.m.X; c.x = x0 + c.m.l + (side == 1 ? spare / 2 : side == 2 ? spare : 0); c.y = y0 + pos + c.m.t; pos += c.h + c.m.Y + gap; if (more > 0 && c.s.L[MB].u == 4) pos += more; }
        else { if (side == 0 && !c.s.L[High].Set && c.k != K.Pic) Lay(c, iw, ih, fs[i], Bound(c, cross - c.m.Y, ih, true)); if (more > 0 && c.s.L[ML].u == 4) pos += more; float spare = cross - c.h - c.m.Y; c.y = y0 + c.m.t + (side == 1 ? spare / 2 : side == 2 ? spare : side == 3 ? above - c.m.t - (Is(c.first) ? c.first : c.h) : 0); c.x = x0 + pos + c.m.l; pos += c.w + c.m.X + gap; if (more > 0 && c.s.L[MR].u == 4) pos += more; }
        if (!Is(b.first) && Is(c.first)) b.first = c.y + c.first; if (Is(c.last)) b.last = c.y + c.last; }
      foreach (var c in b.kids) if (c.loose) { c.sx = x0; c.sy = y0; if (b.s.items == 1) c.sy += 0; } used = start; if (!col) b.wide = total; return col ? total : cross; } static int used;
    static int Side(Box b, Box c) => b.s.items; static float Fit(Box c, float iw) { float v = Given(Now(c), iw, c.s.border, c.X); if (!Is(v)) v = Math.Min(Math.Max(Want(c, false), iw - c.m.X), Want(c, true)); return Bound(c, v, iw, false); }

    // A grid: columns given or sharing, rows as high as they need to be.
    static readonly Len[] single = { new Len(1, 3) }; static Len[] Columns(Box b) => b.s.cols ?? single;
    static int Cells(Box b, int n) { int row = 0, col = 0; taken.Clear(); int rows = 0; foreach (var c in b.kids) { if (c.loose) continue; int span = c.s.rowSpan; if (c.s.col > 0) { int q = Math.Min(c.s.col, n) - 1; if (q < col) row++; col = q; while (taken.Contains(row * 64 + col)) row++; } else while (taken.Contains(row * 64 + col)) if (++col == n) { col = 0; row++; } c.col = col; c.row = row; for (int i = 0; i < span; i++) taken.Add((row + i) * 64 + col); rows = Math.Max(rows, row + span); if (++col == n) { col = 0; row++; } } return rows; } static readonly HashSet<int> taken = new HashSet<int>();
    static float Squares(Box b, float iw) {
      var cs = Columns(b); int n = cs.Length, rows = Cells(b, n); var w = new float[n]; float left = iw - b.s.gapC * (n - 1), share = 0; for (int i = 0; i < n; i++) if (cs[i].u == 3) share += cs[i].v; else { w[i] = cs[i].Of(iw); left -= w[i]; } var least = new float[n]; foreach (var c in b.kids) if (!c.loose && cs[c.col].u == 3) least[c.col] = Math.Max(least[c.col], Want(c, false) + c.m.X);
      for (int turn = 0; turn < n; turn++) { bool again = false; float one = share > 0 ? Math.Max(0, left) / share : 0; for (int i = 0; i < n; i++) if (cs[i].u == 3 && w[i] == 0 && least[i] > one * cs[i].v) { w[i] = least[i]; left -= w[i]; share -= cs[i].v; again = true; } if (!again) { for (int i = 0; i < n; i++) if (cs[i].u == 3 && w[i] == 0) w[i] = one * cs[i].v; break; } }
      var h = new float[rows]; foreach (var c in b.kids) { if (c.loose) continue; Rims(c, w[c.col]); Lay(c, w[c.col], No, c.s.L[Wide].Set ? No : w[c.col] - c.m.X); if (c.s.rowSpan == 1) h[c.row] = Math.Max(h[c.row], c.h + c.m.Y); } foreach (var c in b.kids) if (!c.loose && c.s.rowSpan > 1) { float sum = b.s.gapR * (c.s.rowSpan - 1); for (int i = 0; i < c.s.rowSpan; i++) sum += h[c.row + i]; float more = c.h + c.m.Y - sum; if (more > 0) for (int i = 0; i < c.s.rowSpan; i++) h[c.row + i] += more / c.s.rowSpan; }
      foreach (var c in b.kids) { if (c.loose) { c.sx = b.Lft; c.sy = b.Tp; continue; } float x = b.Lft, y = b.Tp, cell = b.s.gapR * (c.s.rowSpan - 1); for (int i = 0; i < c.col; i++) x += w[i] + b.s.gapC; for (int i = 0; i < c.row; i++) y += h[i] + b.s.gapR; for (int i = 0; i < c.s.rowSpan; i++) cell += h[c.row + i]; if (b.s.items == 0 && !c.s.L[High].Set) Lay(c, w[c.col], No, c.w, cell - c.m.Y); float spare = cell - c.h - c.m.Y; c.x = x + c.m.l; c.y = y + c.m.t + (b.s.items == 1 ? spare / 2 : b.s.items == 2 ? spare : 0); }
      float t = rows > 1 ? b.s.gapR * (rows - 1) : 0; foreach (float v in h) t += v; return t; }

    // A table with even columns: the first row says how wide they are. Borders between two rows are shared by them.
    static float Sheet(Box b, float iw) {
      var rows = new List<Box>(); foreach (var c in b.kids) if (c.k == K.Rows) { foreach (var r in c.kids) if (r.k == K.Row) rows.Add(r); } else if (c.k == K.Row) rows.Add(c); int n = 0; foreach (var r in rows) n = Math.Max(n, r.kids.Count); var w = new float[n]; float left = iw; int free = n; if (rows.Count > 0) for (int i = 0; i < rows[0].kids.Count; i++) { var c = rows[0].kids[i]; Rims(c, iw); float v = Given(c.s.L[Wide], iw, c.s.border, c.X); if (Is(v)) { w[i] = v; left -= v; free--; } } for (int i = 0; i < n; i++) if (w[i] == 0) w[i] = Math.Max(0, left) / Math.Max(1, free);
      half = 0; float y = 0; foreach (var c in b.kids) { c.x = b.Lft; c.y = b.Tp + y; c.w = iw; if (c.k == K.Rows) { float from = y; foreach (var r in c.kids) y = OneRow(r, w, iw, y, from); c.h = y - from; c.stale = false; } else y = OneRow(c, w, iw, y, 0); } return y + half; }
    static float half; // of the line between two rows, each has its half
    static float OneRow(Box r, float[] w, float iw, float y, float from) { r.stale = false; r.x = 0; r.y = y - from; r.w = iw; float h = 0; for (int i = 0; i < r.kids.Count; i++) { var c = r.kids[i]; Lay(c, w[i], No, w[i]); h = Math.Max(h, c.h - (half == 0 ? c.s.edge[3] / 2 : 0)); } if (half == 0 && r.kids.Count > 0) half = r.kids[0].s.edge[3] / 2; float x = 0; for (int i = 0; i < r.kids.Count; i++) { var c = r.kids[i]; Lay(c, w[i], No, w[i], h); c.x = x; c.y = 0; x += w[i]; } r.h = h; return y + h; }

    // Puts a box that is placed by itself: from the sides it names, else where it would have stood.
    static void Place(Box b) {
      if (b == root) { Lay(b, W, H, W, H); b.x = b.y = 0; return; } var c = b.cb ?? root; if (c == null) return; var s = b.s; var l = s.L; float cw = c.w - c.s.edge[0] - c.s.edge[2], ch = c.h - c.s.edge[1] - c.s.edge[3]; Rims(b, cw); bool L_ = l[Left].Set, R = l[Right].Set, T = l[Top].Set, B = l[Bottom].Set; float le = l[Left].Of(cw), re = l[Right].Of(cw), te = l[Top].Of(ch), be = l[Bottom].Of(ch), fx = 0, fy = 0; if (!L_ && !R || !T && !B) { fx = b.sx - c.s.edge[0]; fy = b.sy - c.s.edge[1]; for (var p = b.up; p != null && p != c; p = p.loose ? p.cb : p.up) { fx += p.x; fy += p.y; } }
      float w = Given(l[Wide], cw, s.border, b.X); if (!Is(w)) { if (b.k == K.Pic) w = Native(b, false); else if (L_ && R) w = cw - le - re - b.m.X; else { float av = cw - (L_ ? le : R ? 0 : fx) - (R ? re : 0) - b.m.X; w = Math.Min(Math.Max(Want(b, false), av), Want(b, true)); Rims(b, cw); } } w = Bound(b, w, cw, false);
      float h = Given(l[High], ch, s.border, b.Y); if (!Is(h) && T && B && b.k != K.Pic) h = ch - te - be - b.m.Y; if (Is(h)) h = Bound(b, h, ch, true); Lay(b, cw, ch, w, h); if (!Is(h)) { float q = Bound(b, b.h, ch, true); if (q != b.h) Lay(b, cw, ch, w, q); }
      b.x = c.s.edge[0] + (L_ ? le + b.m.l : R ? cw - re - b.w - b.m.r : fx + b.m.l); b.y = c.s.edge[1] + (T ? te + b.m.t : B ? ch - be - b.h - b.m.b : fy + b.m.t); dirty = true; }

    // ---------- where things are on the screen ----------
    public struct M { public float a, b, c, d, x, y; public static readonly M One = new M { a = 1, d = 1 }; public bool Flat => a == 1 && d == 1 && b == 0 && c == 0; public bool Square => b == 0 && c == 0;
      public M By(float dx, float dy) { var r = this; r.x += a * dx + c * dy; r.y += b * dx + d * dy; return r; } public M Mul(float e, float f, float g, float h) => new M { a = a * e + c * f, b = b * e + d * f, c = a * g + c * h, d = b * g + d * h, x = x, y = y };
      public float X(float px, float py) => a * px + c * py + x; public float Y(float px, float py) => b * px + d * py + y; }
    public sealed class Layer { public Box box; public Layer up; public readonly List<Layer> kids = new List<Layer>(); public bool old = true; public Quad[] q = new Quad[4]; public int n, split; public float fx, fy; } // a part that moves, fades or is cut off by itself; what it holds is kept as quads. split: from there on they are contents, which scroll
    public struct Quad { public byte kind; public float x, y, w, h, a, b, c, d, edge, turn; public uint fill, line; public int row; public Ctx2D pic; } // kind: 0 a mark from the atlas (a..d: where), 1 a box (a..d: its corners' roundness), 2 to 4 a box with a gradient, 5 a canvas

    static bool Lifts(Box b) { var s = b.s; if (b.loose || s.ops != null || s.alpha != 1 || s.playing != null || s.over == 2 || s.over == 1 && b.spill) return b.k != K.Text && b.el != null; return s.going != null && b.el != null && b.k != K.Text && (s.Goes(P.Opacity, out _) || s.Goes(P.Transform, out _)); }
    static void Tree() { treeOld = false; Walk(root, root, root, null); }
    static void Walk(Box b, Box pos, Box fix, Layer up) {
      b.outs?.Clear(); if (b.k == K.Text || b.k == K.Break) return; if (b.loose && b != root) { b.cb = b.s.pos == 3 ? fix : pos; (b.cb.outs ??= new List<Box>()).Add(b); if (b.stale && !b.queued) { b.queued = true; work.Add(b); } }
      if (b == root || Lifts(b)) { if (b.layer == null) { b.layer = new Layer { box = b }; if (up != null) up.old = true; } var l = b.layer; l.kids.Clear(); l.up = up; if (up != null) { int i = up.kids.Count; while (i > 0 && up.kids[i - 1].box.s.z > b.s.z) i--; up.kids.Insert(i, l); } up = l; } else if (b.layer != null) { b.layer = null; up.old = true; }
      if (b.s.ops != null || b.s.playing != null) pos = fix = b; else if (b.s.pos != 0) pos = b; if (b.kids != null) foreach (var c in b.kids) Walk(c, pos, fix, up); }

    static Box Host(Box b) { var p = b.up; while (p != null && p.k == K.Span) p = p.up; return p; } // what a box's place is counted from
    static void Offset(Box b, Box to, out float x, out float y) { x = y = 0; var p = b; while (p != to && p != null) { x += p.x; y += p.y; p = p.loose ? p.cb : Host(p); } if (p == null && to != null) for (p = to; p != null; p = p.loose ? p.cb : Host(p)) { x -= p.x; y -= p.y; } }
    static M Turned(Box b, M m) { var f = b.pre || b.el == null ? null : b.el.fx; var ops = f != null && f.opsOn ? f.ops : b.s.ops; if (ops == null || ops.Length == 0) return m; float ox = b.s.ox.Of(b.w), oy = b.s.oy.Of(b.h); m = m.By(ox, oy); foreach (var o in ops) if (o.k == 0) m = m.By(o.x.Of(b.w), o.y.Of(b.h)); else if (o.k == 1) m = m.Mul(o.x.v, 0, 0, o.y.v); else { float c = (float)Math.Cos(o.a), s = (float)Math.Sin(o.a); m = m.Mul(c, s, -s, c); } return m.By(-ox, -oy); }
    static float Scrolled(Box b) { if (b.s.over != 2 || b.el == null) return 0; float most = Math.Max(0, b.inner - (b.h - b.Y)), v = (float)b.el.scroll * H / 720; if (v > most) { v = most; b.el.scroll = most * 720 / H; } return v; }
    static M At(Layer l) { if (l == null) return M.One; var m = At(l.up); if (l.up != null) { Offset(l.box, l.up.box, out float x, out float y); m = m.By(x, y - Scrolled(l.up.box)); } return Turned(l.box, m); }
    // Where an element is on the screen, in real pixels, moved and turned as it is right now.
    public static bool Where(El e, out float x, out float y, out float w, out float h) { Settle(); x = y = w = h = 0; var b = e.box; if (b == null || b.gone || b.w < 0) return false; var l = b; while (l != null && l.layer == null) l = l.loose ? l.cb : l.k == K.Text && l.up.k == K.Span ? Host(l) : Host(l); if (l == null) return false; Offset(b, l, out float ox, out float oy); var m = At(l.layer).By(ox, oy - (b == l ? 0 : Scrolled(l))); float x0 = m.x, y0 = m.y, x1 = x0, y1 = y0; for (int i = 1; i < 4; i++) { float px = m.X((i & 1) * b.w, (i >> 1) * b.h), py = m.Y((i & 1) * b.w, (i >> 1) * b.h); x0 = Math.Min(x0, px); x1 = Math.Max(x1, px); y0 = Math.Min(y0, py); y1 = Math.Max(y1, py); } x = x0; y = y0; w = x1 - x0; h = y1 - y0; return true; }

    // ---------- ink: outlines turned into marks ----------
    static class Ink { // every straight piece leaves its exact share of each pixel it crosses; adding up along a row gives how much is covered
      static float[] acc = new float[4096]; public static float[] a = new float[4096]; public static int w, h;
      public static void Begin(int ww, int hh) { w = ww; h = hh; int n = (w + 2) * h; if (acc.Length < n) { acc = new float[n]; a = new float[n]; } Array.Clear(acc, 0, n); }
      public static void Line(float x0, float y0, float x1, float y1) {
        if (y0 == y1) return; float dir = 1; if (y0 > y1) { dir = -1; float t = x0; x0 = x1; x1 = t; t = y0; y0 = y1; y1 = t; } if (y1 <= 0 || y0 >= h) return; float slope = (x1 - x0) / (y1 - y0), x = x0; if (y0 < 0) { x -= y0 * slope; y0 = 0; } int end = Math.Min(h, (int)Math.Ceiling(y1));
        for (int y = (int)y0; y < end; y++) { int row = y * (w + 2); float dy = Math.Min(y + 1, y1) - Math.Max(y, y0), next = x + slope * dy, d = dy * dir, l = Math.Max(0, Math.Min(w, Math.Min(x, next))), r = Math.Max(0, Math.Min(w, Math.Max(x, next))); int li = (int)l, ri = (int)Math.Ceiling(r);
          if (ri <= li + 1) { float m = (l + r) / 2 - li; acc[row + li] += d - d * m; acc[row + li + 1] += d * m; }
          else { float s = 1 / (r - l), lf = l - li, a0 = 0.5f * s * (1 - lf) * (1 - lf), rf = r - ri + 1, am = 0.5f * s * rf * rf; acc[row + li] += d * a0; if (ri == li + 2) acc[row + li + 1] += d * (1 - a0 - am); else { float a1 = s * (1.5f - lf); acc[row + li + 1] += d * (a1 - a0); for (int i = li + 2; i < ri - 1; i++) acc[row + i] += d * s; float a2 = a1 + (ri - li - 3) * s; acc[row + ri - 1] += d * (1 - a2 - am); } acc[row + ri] += d * am; }
          x = next; } }
      public static void Curve(float x0, float y0, float cx, float cy, float x1, float y1) { float dx = x0 - 2 * cx + x1, dy = y0 - 2 * cy + y1; int n = 1 + (int)Math.Sqrt(Math.Sqrt(dx * dx + dy * dy) * 2.5f); float px = x0, py = y0; for (int i = 1; i <= n; i++) { float t = i / (float)n, u = 1 - t, x = u * u * x0 + 2 * u * t * cx + t * t * x1, y = u * u * y0 + 2 * u * t * cy + t * t * y1; Line(px, py, x, y); px = x; py = y; } }
      public static void End(float much = 1) { for (int y = 0; y < h; y++) { float s = 0; for (int x = 0, r = y * (w + 2); x < w; x++) { s += acc[r + x]; float v = Math.Abs(s); a[y * w + x] = (v > 1 ? 1 : v) * much; } } }
      static float[] tmp = new float[4096]; static readonly float[] k = new float[64];
      public static void Soften(float sigma) { if (sigma < 0.05f) return; int n = w * h; if (tmp.Length < n) tmp = new float[n]; if (sigma >= 2) { Boxes(sigma); return; } int r = Math.Min(60, (int)Math.Ceiling(sigma * 2.6f)); float sum = 0; for (int i = 0; i <= r; i++) { k[i] = (float)Math.Exp(-i * i / (2 * sigma * sigma)); sum += i == 0 ? k[i] : 2 * k[i]; } for (int i = 0; i <= r; i++) k[i] /= sum; Pass(a, tmp, 1, w, w, h, r); Pass(tmp, a, w, h, 1, w, r); }
      // A wide blur is three plain averages one after the other, as browsers do it: the width of the blur costs nothing then.
      static void Boxes(float sigma) { int d = (int)(sigma * 1.8799712f + 0.5f), l = d / 2, r = (d & 1) == 1 ? l : l - 1, m = d / 2; Average(a, tmp, 1, w, w, h, l, r); Average(tmp, a, 1, w, w, h, r, l); Average(a, tmp, 1, w, w, h, m, m); Average(tmp, a, w, h, 1, w, l, r); Average(a, tmp, w, h, 1, w, r, l); Average(tmp, a, w, h, 1, w, m, m); }
      static void Average(float[] from, float[] to, int step, int len, int next, int many, int l, int r) { float k = 1f / (l + r + 1); for (int j = 0; j < many; j++) { int at = j * next; float sum = 0; for (int i = 0; i < r && i < len; i++) sum += from[at + i * step]; for (int i = 0; i < len; i++) { if (i + r < len) sum += from[at + (i + r) * step]; to[at + i * step] = sum > 0 ? sum * k : 0; if (i >= l) sum -= from[at + (i - l) * step]; } } }
      static void Pass(float[] from, float[] to, int step, int len, int next, int many, int r) { for (int j = 0; j < many; j++) { int at = j * next; for (int i = 0; i < len; i++) { float v = from[at + i * step] * k[0]; for (int q = 1; q <= r; q++) { if (i >= q) v += from[at + (i - q) * step] * k[q]; if (i + q < len) v += from[at + (i + q) * step] * k[q]; } to[at + i * step] = v; } } } }

    // All the marks in use, side by side in one picture (only see-through, one byte a pixel).
    internal sealed class Spot { public int x, y, w, h; public float ox, oy; }
    public static class Atlas {
      public static int Size = 1024, From, To; public static byte[] Pixels = new byte[1024 * 1024]; public static bool Fresh = true; public static bool Full; // From, To: the rows that changed and were not taken yet
      static readonly Dictionary<long, Spot> marks = new Dictionary<long, Spot>(); static readonly Dictionary<(string, int, int, int), Spot> shapes = new Dictionary<(string, int, int, int), Spot>(); static int x, y, high; static readonly Spot none = new Spot(); public static int Marks => marks.Count + shapes.Count;
      public static void Clear(bool more) { if (more && Size < 4096) { Size *= 2; Pixels = new byte[Size * Size]; } else Array.Clear(Pixels, 0, Pixels.Length); marks.Clear(); shapes.Clear(); x = y = high = 0; Fresh = true; Full = false; From = 0; To = Size; }
      static Spot Keep(float ox, float oy) { int w = Ink.w, h = Ink.h; if (x + w + 1 > Size) { x = 0; y += high + 1; high = 0; } if (y + h + 1 > Size || w + 1 > Size) { Full = true; return none; } var s = new Spot { x = x, y = y, w = w, h = h, ox = ox, oy = oy }; for (int j = 0; j < h; j++) for (int i = 0, r = (y + j) * Size + x; i < w; i++) Pixels[r + i] = (byte)(Math.Min(1, Ink.a[j * w + i]) * 255 + 0.5f); if (To <= From) { From = y; To = y + h; } else { From = Math.Min(From, y); To = Math.Max(To, y + h); } x += w + 1; if (h > high) high = h; return s; }
      internal static Spot Letter(int face, int g, float size, int half, float blur) {
        long key = (long)face << 48 | (long)g << 32 | (long)(uint)(int)(size * 32 + 0.5f) << 12 | (long)half << 11 | (uint)Math.Min(2047, (int)(blur * 16 + 0.5f)); if (marks.TryGetValue(key, out var s)) return s; var f = Faces.all[face]; if (f == null || !f.Edges(g, out float a, out float b, out float c, out float d)) return marks[key] = none; int pad = 1 + (blur > 0 ? (int)Math.Ceiling(blur * 1.3f) : 0); float px = half * 0.5f; int x0 = (int)Math.Floor(a * size + px) - pad, x1 = (int)Math.Ceiling(c * size + px) + pad, y0 = (int)Math.Floor(-d * size) - pad, y1 = (int)Math.Ceiling(-b * size) + pad;
        Ink.Begin(x1 - x0, y1 - y0); float k = size / f.em; f.Trace(g, k, 0, 0, -k, px - x0, -y0); Ink.End(); Ink.Soften(blur / 2); s = Keep(x0, y0); if (!Full) marks[key] = s; return s; }

      // Shapes of the small icons. what: 0 filled, 1 its line, 2 the soft shadow under both
      static readonly List<float> pts = new List<float>(); static readonly List<int> ends = new List<int>();
      internal static Spot Shape(El e, float scale, int what, float line, float blur, float fillA, float lineA) {
        string d = e.tag == "path" ? e.Attr("d") : e.tag + e.Attr("x") + "," + e.Attr("y") + "," + e.Attr("width") + "," + e.Attr("height"); var key = (d ?? "", (int)(scale * 1024), what * 65536 + (int)(line * 256), (int)(blur * 64) * 256 + (int)(fillA * 15) * 16 + (int)(lineA * 15)); if (shapes.TryGetValue(key, out var s)) return s; pts.Clear(); ends.Clear(); if (e.tag == "path") Path(d ?? "", scale); else if (e.tag == "rect") Rect(e, scale); if (pts.Count == 0) return shapes[key] = none;
        float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f; for (int i = 0; i < pts.Count; i += 2) { x0 = Math.Min(x0, pts[i]); x1 = Math.Max(x1, pts[i]); y0 = Math.Min(y0, pts[i + 1]); y1 = Math.Max(y1, pts[i + 1]); } int pad = 1 + (int)Math.Ceiling(line * scale * (what > 0 ? 2 : 0) + blur * 1.3f), ox = (int)Math.Floor(x0) - pad, oy = (int)Math.Floor(y0) - pad; Ink.Begin((int)Math.Ceiling(x1) + pad - ox, (int)Math.Ceiling(y1) + pad - oy);
        if (what != 1) { Fill(ox, oy); Ink.End(what == 0 ? 1 : fillA); } if (what == 1) { Stroke(ox, oy, line * scale / 2); Ink.End(); } else if (what == 2) { if (line > 0) { var under = (float[])Ink.a.Clone(); Ink.Begin(Ink.w, Ink.h); Stroke(ox, oy, line * scale / 2); Ink.End(lineA); for (int i = 0, n = Ink.w * Ink.h; i < n; i++) Ink.a[i] += under[i] * (1 - Ink.a[i]); } Ink.Soften(blur / 2); }
        s = Keep(ox, oy); if (!Full) shapes[key] = s; return s; }
      static void Fill(int ox, int oy) { int from = 0; foreach (int to in ends) { for (int i = from; i < to; i += 2) { int j = i + 2 < to ? i + 2 : from; Ink.Line(pts[i] - ox, pts[i + 1] - oy, pts[j] - ox, pts[j + 1] - oy); } from = to; } }
      static void Tri(float ax, float ay, float bx, float by, float cx, float cy) { if ((bx - ax) * (cy - ay) - (by - ay) * (cx - ax) < 0) { float t = bx; bx = cx; cx = t; t = by; by = cy; cy = t; } Ink.Line(ax, ay, bx, by); Ink.Line(bx, by, cx, cy); Ink.Line(cx, cy, ax, ay); }
      static void Stroke(int ox, int oy, float r) { int from = 0; foreach (int to in ends) { int n = (to - from) / 2; for (int i = 0; i < n; i++) { float X(int q) => pts[from + (q % n) * 2] - ox; float Y(int q) => pts[from + (q % n) * 2 + 1] - oy; float ax = X(i), ay = Y(i), bx = X(i + 1), by = Y(i + 1), dx = bx - ax, dy = by - ay, l = (float)Math.Sqrt(dx * dx + dy * dy); if (l < 1e-4f) continue; dx *= r / l; dy *= r / l; Tri(ax - dy, ay + dx, bx - dy, by + dx, bx + dy, by - dx); Tri(ax - dy, ay + dx, bx + dy, by - dx, ax + dy, ay - dx);
            float ex = X(i + 2) - bx, ey = Y(i + 2) - by, m = (float)Math.Sqrt(ex * ex + ey * ey); if (m < 1e-4f) continue; ex *= r / m; ey *= r / m; float cross = dx * ey - dy * ex, side = cross > 0 ? 1 : -1, px = bx + dy * side, py = by - dx * side, qx = bx + ey * side, qy = by - ex * side; Tri(bx, by, px, py, qx, qy); float mx = dy * side + ey * side, my = -dx * side - ex * side, mm = mx * mx + my * my; if (mm > r * r * 0.25f) { float t = 2 * r * r / mm; Tri(px, py, bx + mx * t, by + my * t, qx, qy); } } from = to; } } // corners run out to a point
      static void Put(float x, float y) { pts.Add(x); pts.Add(y); } static void Shut() { int from = ends.Count > 0 ? ends[ends.Count - 1] : 0; int n = pts.Count; if (n - from >= 4 && Math.Abs(pts[from] - pts[n - 2]) < 1e-3f && Math.Abs(pts[from + 1] - pts[n - 1]) < 1e-3f) pts.RemoveRange(n - 2, 2); if (pts.Count > from) ends.Add(pts.Count); }
      static void Cube(float x0, float y0, float x1, float y1, float x2, float y2, float x3, float y3) { for (int i = 1; i <= 12; i++) { float t = i / 12f, u = 1 - t; Put(u * u * u * x0 + 3 * u * u * t * x1 + 3 * u * t * t * x2 + t * t * t * x3, u * u * u * y0 + 3 * u * u * t * y1 + 3 * u * t * t * y2 + t * t * t * y3); } }
      static float N0(El e, string k) { string s = e.Attr(k); if (s == null) return 0; int i = 0; return Num(s, ref i); }
      static void Rect(El e, float k) { float x = N0(e, "x") * k, y = N0(e, "y") * k, w = N0(e, "width") * k, h = N0(e, "height") * k, r = N0(e, "rx") * k, c = r * 0.4477f; Put(x + r, y); Put(x + w - r, y); if (r > 0) Cube(x + w - r, y, x + w - c, y, x + w, y + c, x + w, y + r); Put(x + w, y + h - r); if (r > 0) Cube(x + w, y + h - r, x + w, y + h - c, x + w - c, y + h, x + w - r, y + h); Put(x + r, y + h); if (r > 0) Cube(x + r, y + h, x + c, y + h, x, y + h - c, x, y + h - r); Put(x, y + r); if (r > 0) Cube(x, y + r, x, y + c, x + c, y, x + r, y); Shut(); }
      static void Path(string d, float k) { float x = 0, y = 0, sx = 0, sy = 0, hx = 0, hy = 0; char cmd = ' ', last = ' '; int i = 0; float Next() { while (i < d.Length && (d[i] == ' ' || d[i] == ',' || d[i] == '\n')) i++; int was = i; float v = Num(d, ref i); if (i == was) i++; return v; }
        while (true) { while (i < d.Length && (d[i] == ' ' || d[i] == ',' || d[i] == '\n')) i++; if (i >= d.Length) break; if (char.IsLetter(d[i])) cmd = d[i++]; bool rel = char.IsLower(cmd); float bx = rel ? x : 0, by = rel ? y : 0;
          switch (char.ToUpperInvariant(cmd)) { case 'M': Shut(); x = bx + Next(); y = by + Next(); sx = x; sy = y; Put(x * k, y * k); cmd = rel ? 'l' : 'L'; break; case 'L': x = bx + Next(); y = by + Next(); Put(x * k, y * k); break; case 'H': x = bx + Next(); Put(x * k, y * k); break; case 'V': y = by + Next(); Put(x * k, y * k); break; case 'Z': Shut(); x = sx; y = sy; last = 'Z'; continue;
            case 'C': case 'S': { float ax, ay; if (char.ToUpperInvariant(cmd) == 'S') { ax = last == 'C' ? 2 * x - hx : x; ay = last == 'C' ? 2 * y - hy : y; } else { ax = bx + Next(); ay = by + Next(); } float cx = bx + Next(), cy = by + Next(), ex = bx + Next(), ey = by + Next(); Cube(x * k, y * k, ax * k, ay * k, cx * k, cy * k, ex * k, ey * k); x = ex; y = ey; hx = cx; hy = cy; last = 'C'; continue; } default: i++; break; } last = cmd; } Shut(); }
    }

    // Gradients, one row of 256 colours each, already multiplied with their see-through.
    public static class Ramps { public const int Rows = 64; public static readonly byte[] Pixels = new byte[256 * Rows * 4]; public static bool Fresh = true; static readonly Dictionary<string, int> rows = new Dictionary<string, int>();
      internal static int Row(Grad g) { if (rows.TryGetValue(g.key, out int r)) return r; r = rows.Count % Rows; rows[g.key] = r; Fresh = true; for (int i = 0; i < 256; i++) { float t = i / 255f; int k = 0; while (k < g.c.Length - 2 && t > g.at[k + 1]) k++; int k2 = Math.Min(k + 1, g.c.Length - 1); float a = g.at[k], b = g.at[k2], u = b > a ? Math.Max(0, Math.Min(1, (t - a) / (b - a))) : t >= b ? 1 : 0; float A = g.c[k] >> 24, B = g.c[k2] >> 24, o = A + (B - A) * u; int p = (r * 256 + i) * 4; for (int q = 0; q < 3; q++) { float x = (g.c[k] >> q * 8 & 255) * A / 255, y = (g.c[k2] >> q * 8 & 255) * B / 255; Pixels[p + q] = (byte)(x + (y - x) * u + 0.5f); } Pixels[p + 3] = (byte)(o + 0.5f); } return r; } }

    // ---------- what is painted ----------
    static void Add(Layer l, in Quad q) { if (l.n == l.q.Length) Array.Resize(ref l.q, l.n * 2); l.q[l.n++] = q; }
    static void Build(Layer l, float tx, float ty) { l.old = false; l.n = 0; l.fx = tx - (float)Math.Floor(tx); l.fy = ty - (float)Math.Floor(ty); l.split = int.MaxValue; Draw(l.box, 0, 0, l); }
    static void Draw(Box b, float x, float y, Layer l) {
      var s = b.s; if (b != root && b.w > 0 && b.h > 0) Frame(b, x, y, l); if (b.layer == l && s.over != 0) l.split = l.n; if (b.k == K.Pic) { Picture(b, x + b.Lft, y + b.Tp, l); return; }
      if (b.k == K.Lines) for (int i = 0; i < b.frags.Count; i++) Write(b.frags[i], x, y, l); Inner(b, x, y, l); }
    static void Inner(Box b, float x, float y, Layer l) { foreach (var c in b.kids) { if (c.layer != null || c.loose || c.k == K.Text || c.k == K.Break) continue; if (c.k == K.Span) { if (c.w > 0) Frame(c, x + c.x, y + c.y, l); Inner(c, x, y, l); } else Draw(c, x + c.x, y + c.y, l); } }
    static void Frame(Box b, float x, float y, Layer l) {
      var s = b.s; if (b.el == null) return; var f = b.pre ? null : b.el.fx; uint back = f != null && f.backOn ? f.back : s.back; float e = s.edge[0]; bool even = s.edge[1] == e && s.edge[2] == e && s.edge[3] == e && s.edgeCol[1] == s.edgeCol[0] && s.edgeCol[2] == s.edgeCol[0] && s.edgeCol[3] == s.edgeCol[0]; uint line = even && e > 0 ? s.edgeCol[0] : 0; if (line == 0 && even) e = 0;
      var q = new Quad { kind = 1, x = x, y = y, w = b.w, h = b.h, fill = back }; if (s.radius != null) { float m = Math.Min(b.w, b.h) / 2; float R(int i) => Math.Min(m, s.radius[i].Of(Math.Min(b.w, b.h))); q.a = R(0); q.b = R(1); q.c = R(2); q.d = R(3); } bool seen = back >> 24 != 0; if (even && e > 0 && s.grads == null) { q.edge = e; q.line = line; seen |= line >> 24 != 0; } if (seen) Add(l, q);
      if (s.grads != null) for (int i = s.grads.Length - 1; i >= 0; i--) { var g = s.grads[i]; if (g == null) continue; q.kind = (byte)(2 + g.k); q.fill = 0xffffffff; q.row = Ramps.Row(g); q.turn = g.angle * 0.0174532925f; q.edge = i == 0 && even ? e : 0; q.line = i == 0 && even ? line : 0; Add(l, q); }
      if (!even) for (int i = 0; i < 4; i++) if (s.edge[i] > 0 && s.edgeCol[i] >> 24 != 0) Add(l, new Quad { kind = 1, x = i == 2 ? x + b.w - s.edge[2] : x, y = i == 3 ? y + b.h - s.edge[3] : y, w = i == 0 || i == 2 ? s.edge[i] : b.w, h = i == 1 || i == 3 ? s.edge[i] : b.h, fill = s.edgeCol[i] }); }
    static void Write(in Frag f, float x, float y, Layer l) {
      var s = f.box.s; var r = f.box.run; if (r == null) return; float line = Round(l.fy + y + f.y) - l.fy; uint col = s.colorOf?.fx != null && s.colorOf.fx.colorOn ? s.colorOf.fx.color : s.color; for (int turn = s.shade >> 24 != 0 ? 0 : 1; turn < 2; turn++) { float pen = l.fx + x + f.x, dy = 0, blur = 0; if (turn == 0) { pen += s.shX; dy = Round(s.shY); blur = s.shBlur; } bool half = s.size < 40 && blur == 0;
        for (int i = 0; i < r.n; i++) { if (r.c[i] < f.a) continue; if (r.c[i] >= f.b) break; float p = half ? Round(pen * 2) / 2 : Round(pen); int ip = (int)Math.Floor(p); var m = Atlas.Letter(r.f[i], r.g[i], s.size, p > ip ? 1 : 0, blur); if (m.w > 0) Add(l, new Quad { x = ip + m.ox - l.fx, y = line + dy + m.oy, w = m.w, h = m.h, a = m.x, b = m.y, c = m.x + m.w, d = m.y + m.h, fill = turn == 0 ? s.shade : col }); pen += r.w[i]; } } }
    static uint Paintof(El e, string k, uint none) { string v = e.Attr(k); if (v == null) return none; var t = Terms(v); return t.Length > 0 && t[0].k == 'c' ? t[0].c : 0; }
    static void Picture(Box b, float x, float y, Layer l) {
      float w = b.w - b.X, h = b.h - b.Y; if (w <= 0 || h <= 0) return; var e = b.el; if (e.tag == "canvas") { if (e.Pic != null) Add(l, new Quad { kind = 5, x = x, y = y, w = w, h = h, c = 1, d = 1, fill = 0xffffffff, pic = e.Pic }); return; } if (e.tag != "svg") return;
      float vw = 24, vh = 24, vx = 0, vy = 0; var vb = Terms(e.Attr("viewBox") ?? "0 0 24 24"); if (vb.Length > 3) { vx = vb[0].n; vy = vb[1].n; vw = vb[2].n; vh = vb[3].n; } float k = Math.Min(w / vw, h / vh); x = Round(l.fx + x + (w - vw * k) / 2 - vx * k) - l.fx; y = Round(l.fy + y + (h - vh * k) / 2 - vy * k) - l.fy; var s = b.s;
      for (int turn = s.drop >> 24 != 0 ? 0 : 1; turn < 2; turn++) foreach (var p in e.kids) { if (p.tag != "path" && p.tag != "rect") continue; uint fill = Paintof(p, "fill", 0xff000000), line = Paintof(p, "stroke", 0); float thick = line >> 24 != 0 ? p.Number("stroke-width", 1) : 0; void Mark(Spot m, uint c, float dx, float dy) { if (m.w > 0) Add(l, new Quad { x = x + m.ox + dx, y = y + m.oy + dy, w = m.w, h = m.h, a = m.x, b = m.y, c = m.x + m.w, d = m.y + m.h, fill = c }); }
          if (turn == 0) { Mark(Atlas.Shape(p, k, 2, thick, s.dropBlur * 2, (fill >> 24) / 255f, (line >> 24) / 255f), s.drop, Round(s.dropX), Round(s.dropY)); continue; } if (fill >> 24 != 0) Mark(Atlas.Shape(p, k, 0, 0, 0, 0, 0), fill, 0, 0); if (thick > 0) Mark(Atlas.Shape(p, k, 1, thick, 0, 0, 0), line, 0, 0); } }

    // ---------- the list for the screen ----------
    // Four of these make a quad. x, y: real pixels from the top left. u, v, hw, hh: for a mark or a canvas the place in the picture, for a box the way from its middle and half its size.
    public struct Corner { public float x, y, edge; public uint fill, line; public float u, v, hw, hh, r0, r1, r2, r3, kind, row, turn; }
    public struct Cut { public int from, to; public Ctx2D pic; } // quads that can be drawn in one go; pic: the canvas they show
    public static Corner[] Corners = new Corner[1024]; public static int Quads, Version, Built; public static readonly List<Cut> Cuts = new List<Cut>(); static readonly List<(Ctx2D pic, int version)> seen = new List<(Ctx2D, int)>();

    static void Out(in Quad q, in M m, bool snap, float alpha, in Rim clip) {
      uint A(uint c) => alpha >= 1 ? c : (uint)((c >> 24) * alpha + 0.5f) << 24 | c & 0xffffff; float x0 = q.x, y0 = q.y, x1 = q.x + q.w, y1 = q.y + q.h, hw = 0, hh = 0; bool box = q.kind >= 1 && q.kind <= 4;
      if (Corners.Length < Quads * 4 + 4) Array.Resize(ref Corners, Corners.Length * 2); float u0, v0, u1, v1; bool square = m.Square && m.a > 0 && m.d > 0;
      if (snap) { x0 = Round(x0 + m.x); y0 = Round(y0 + m.y); if (box || q.kind == 5) { x1 = Round(x1 + m.x); y1 = Round(y1 + m.y); } else { x1 = x0 + q.w; y1 = y0 + q.h; } } else if (square) { x0 = x0 * m.a + m.x; x1 = x1 * m.a + m.x; y0 = y0 * m.d + m.y; y1 = y1 * m.d + m.y; }
      float grow = 0; if (box) { hw = snap ? (x1 - x0) / 2 : q.w / 2; hh = snap ? (y1 - y0) / 2 : q.h / 2; if (hw <= 0 || hh <= 0) return; if (!snap) { float g = Math.Max(0.02f, Math.Max(Math.Abs(m.a) + Math.Abs(m.c), Math.Abs(m.b) + Math.Abs(m.d))); grow = 1 / g; if (square) { x0 -= grow * m.a; x1 += grow * m.a; y0 -= grow * m.d; y1 += grow * m.d; } } u0 = -hw - grow; v0 = -hh - grow; u1 = hw + grow; v1 = hh + grow; } else { u0 = q.a; v0 = q.b; u1 = q.c; v1 = q.d; }
      if (square) { if (x0 >= clip.r || x1 <= clip.l || y0 >= clip.b || y1 <= clip.t) return; float ku = (u1 - u0) / (x1 - x0), kv = (v1 - v0) / (y1 - y0); if (x0 < clip.l) { u0 += ku * (clip.l - x0); x0 = clip.l; } if (x1 > clip.r) { u1 -= ku * (x1 - clip.r); x1 = clip.r; } if (y0 < clip.t) { v0 += kv * (clip.t - y0); y0 = clip.t; } if (y1 > clip.b) { v1 -= kv * (y1 - clip.b); y1 = clip.b; } }
      var o = new Corner { fill = A(q.fill), line = A(q.line), hw = hw, hh = hh, r0 = q.a, r1 = q.b, r2 = q.c, r3 = q.d, edge = q.edge, kind = q.kind, row = q.row, turn = q.turn }; if (!box) o.r0 = o.r1 = o.r2 = o.r3 = 0;
      for (int i = 0; i < 4; i++) { bool r = i == 1 || i == 2, d = i >= 2; o.u = r ? u1 : u0; o.v = d ? v1 : v0; if (square) { o.x = r ? x1 : x0; o.y = d ? y1 : y0; } else { float px = r ? q.x + q.w + grow : q.x - grow, py = d ? q.y + q.h + grow : q.y - grow; o.x = m.X(px, py); o.y = m.Y(px, py); } Corners[Quads * 4 + i] = o; }
      if (Cuts.Count == 0 || Cuts[Cuts.Count - 1].pic != q.pic) Cuts.Add(new Cut { from = Quads, pic = q.pic }); Quads++; var c = Cuts[Cuts.Count - 1]; c.to = Quads; Cuts[Cuts.Count - 1] = c; }

    static void Compose(Layer l, M m, float alpha, Rim clip) {
      var b = l.box; if (l.up != null) { Offset(b, l.up.box, out float x, out float y); m = m.By(x, y); } m = Turned(b, m); var f = b.pre || b.el == null ? null : b.el.fx; alpha *= f != null && f.alphaOn ? f.alpha : b.s.alpha; if (alpha < 0.002f || b.w <= 0 && b.kids == null) return;
      if (l.old) { Build(l, m.x, m.y); Built++; } bool snap = m.Flat && !(f != null && f.opsOn && f.playing != null && !f.over); int n = l.n, cut = Math.Min(n, l.split); for (int i = 0; i < cut; i++) Out(l.q[i], m, snap, alpha, clip);
      if (b.s.over != 0 && b.spill || b.s.over == 2) { if (m.Square) { float x0 = Round(m.x + b.s.edge[0] * m.a), y0 = Round(m.y + b.s.edge[1] * m.d), x1 = Round(m.x + (b.w - b.s.edge[2]) * m.a), y1 = Round(m.y + (b.h - b.s.edge[3]) * m.d); clip = new Rim { l = Math.Max(clip.l, x0), t = Math.Max(clip.t, y0), r = Math.Min(clip.r, x1), b = Math.Min(clip.b, y1) }; } m = m.By(0, -Scrolled(b)); }
      for (int i = cut; i < n; i++) Out(l.q[i], m, snap, alpha, clip); foreach (var k in l.kids) Compose(k, m, alpha, clip); }

    // Brings everything up to date. Yes: there is something new to draw.
    public static bool Show() {
      if (!ready) return false; now = Clock(); if (live.Count > 0) Step(); Settle(); if (fresh) { Step(); Settle(); fresh = false; } if (!dirty) for (int i = 0; i < seen.Count; i++) if (seen[i].pic.Version != seen[i].version) { dirty = true; break; } if (!dirty || root == null) return false; dirty = false;
      for (int turn = 0; turn < 3; turn++) { Quads = 0; Cuts.Clear(); Compose(root.layer, M.One, 1, new Rim { r = W, b = H }); if (!Atlas.Full) break; Atlas.Clear(turn > 0); Stale(root.layer); }
      seen.Clear(); foreach (var c in Cuts) if (c.pic != null) seen.Add((c.pic, c.pic.Version)); Version++; return true; }
    static void Stale(Layer l) { l.old = true; foreach (var k in l.kids) Stale(k); }

    // The page as it comes from its file, and the size of the screen it is on.
    public static void Open(string look) { Look(look); Close(); ready = true; }
    public static void Close() { live.Clear(); work.Clear(); redo.Clear(); after.Clear(); seen.Clear(); Cuts.Clear(); Quads = 0; root = null; plain = null; treeOld = pending = dirty = true; Version++; }
    public static void Screen(float w, float h) { if (w == W && h == H || w < 16 || h < 16) return; W = w; H = h; Px = Math.Max(1, h / 1080); if (!ready) return; Renew(Page.Body); live.Clear(); root = null; plain = null; work.Clear(); redo.Clear(); Atlas.Clear(false); treeOld = pending = dirty = true; }
    static void Renew(El e) { e.st = null; e.box = null; e.fx = null; e.touched = 0; e.inside = false; foreach (var k in e.kids) Renew(k); }
  }
}

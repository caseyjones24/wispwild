// The part of JavaScript the translated game (Scripts/Gen) relies on: values, objects, lists, functions and classes.
// A Val is a number, a truth, or a reference. An object's fields sit in slots; its Shape says which field is in which slot, and every
// place in the code that reads a field remembers the last shape it saw (a Site), so most reads are one comparison and one array read.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
  public sealed class Tag { readonly string s; public Tag(string s) { this.s = s; } public override string ToString() => s; }

  public readonly struct Val {
    public readonly object o; public readonly double n;
    public static readonly object NumT = new Tag("number"), BoolT = new Tag("boolean"), NullT = new Tag("null");
    public static readonly Val Null = new Val(NullT, 0), True = new Val(BoolT, 1), False = new Val(BoolT, 0);
    public Val(object o, double n) { this.o = o; this.n = n; }
    public static implicit operator Val(double d) => new Val(NumT, d);
    public static implicit operator Val(bool b) => b ? True : False;
    public static implicit operator Val(string s) => new Val(s, 0);
    public static implicit operator Val(Obj b) => new Val(b, 0);
    public bool IsNum => ReferenceEquals(o, NumT); public bool IsNone => o == null || ReferenceEquals(o, NullT);
    public override string ToString() => J.S(this);
  }

  public class JsError : Exception { public readonly Val value; public JsError(Val v) : base(J.Describe(v)) { value = v; } public JsError(string s) : base(s) { value = s; } }

  // Which field is in which slot. Objects made the same way share their shapes.
  public sealed class Shape {
    public const int Acc = 1 << 30; // a field that is worked out by a getter
    public readonly Cls cls; public readonly Shape up; public readonly int key, n; Dictionary<int, Shape> next; Dictionary<int, int> index; int asked; public Val[] named; public byte simple;
    public Shape(Cls cls) { this.cls = cls; key = -1; }
    public readonly Shape first; public int most; // of things that begin with the same field, how many fields the largest came to have: room is made for that at once
    Shape(Shape up, int key) { cls = up.cls; this.up = up; this.key = key; n = up.n + 1; first = up.up == null ? this : up.first; }
    public Shape Add(int k) { next ??= new Dictionary<int, Shape>(); if (!next.TryGetValue(k, out var s)) next[k] = s = new Shape(this, k); return s; }
    // The same through a small table of the last answers: the places in the code that see many kinds of thing come here for each of them.
    readonly long[] memo = new long[16]; public int Quick(int k) { long m = memo[k & 15]; if ((int)(m >> 32) == k + 1) return (int)m; int at = Find(k); memo[k & 15] = (long)(k + 1) << 32 | (uint)at; return at; }
    public int Find(int k) { if (index != null) return index.TryGetValue(k, out int at) ? at : -1; if (n > 8 && ++asked > 3) { index = new Dictionary<int, int>(n); for (var s = this; s.up != null; s = s.up) index[s.key] = s.n - 1; return Find(k); } for (var s = this; s.up != null; s = s.up) if (s.key == k) return s.n - 1; return -1; }
    public int[] Keys() { var a = new int[n]; for (var s = this; s.up != null; s = s.up) a[s.n - 1] = s.key; return a; }
  }
  public struct Site { public Shape shape; public int at; public Val val; public Shape shape2; public int at2; public Val val2; } // the last shape seen here, and the one before it
  public sealed class Lit { public readonly Shape shape; public Lit(params int[] keys) { var s = Obj.Plain; foreach (int k in keys) s = s.Add(k); shape = s; } }
  public sealed class Accessor { public Fn get, set; }

  public class Obj {
    public static readonly Shape Plain = new Shape(null); public Shape shape; public Val[] slots; public Cls cls;
    Dictionary<int, int> map; List<int> order; // an object used as a table, or one that lost a field
    static readonly Val[] none = new Val[0];
    public Obj() { shape = Plain; slots = none; } public Obj(Shape s, Val[] v) { shape = s; slots = v; cls = s?.cls; }
    public bool Table => map != null;

    int Own(int id) => shape != null ? shape.Find(id) : map != null && map.TryGetValue(id, out int at) ? at : -1;
    void ToTable() { map = new Dictionary<int, int>(); order = new List<int>(); var k = shape.Keys(); for (int i = 0; i < k.Length; i++) { map[k[i]] = i; order.Add(k[i]); } shape = null; }
    void Append(int id, Val v, bool table) { named = null; int n; if (shape != null && table && shape.n >= 24 && cls == null) ToTable(); if (shape != null) { n = shape.n; shape = shape.Add(id); } else { map ??= new Dictionary<int, int>(); order ??= new List<int>(); n = order.Count; map[id] = n; order.Add(id); } if (slots.Length <= n) Array.Resize(ref slots, Math.Max(Math.Max(4, n + (n >> 1) + 1), shape != null ? Math.Min(shape.first.most, n == 0 ? 16 : 64) : 0)); if (shape != null && shape.first.most <= n) shape.first.most = n + 1; slots[n] = v; }

    // A field, the slow way: own, then a getter, then the class.
    public virtual Val Get(int id) { int at = Own(id); if (at >= 0) return slots[at]; at = Own(id | Shape.Acc); if (at >= 0) { var g = ((Accessor)slots[at].o).get; return g != null ? g.Call(this) : default; } if (cls != null) { if (cls.FindMethod(id, out var m)) return m; var g = cls.FindGetter(id); if (g != null) return g.Call(this); if (id == N.constructor) return cls; } return default; }
    public virtual void Set(int id, Val v) => Put(id, v, false);
    public void Put(int id, Val v, bool table) { int at = Own(id); if (at >= 0) { slots[at] = v; return; } at = Own(id | Shape.Acc); if (at >= 0) { ((Accessor)slots[at].o).set?.Call(this, v); return; } if (cls != null) { var s = cls.FindSetter(id); if (s != null) { s.Call(this, v); return; } } Append(id, v, table); }
    public virtual bool Has(int id) => Own(id) >= 0 || Own(id | Shape.Acc) >= 0 || cls != null && (cls.FindMethod(id, out _) || cls.FindGetter(id) != null);
    public virtual bool HasOwn(int id) => Own(id) >= 0 || Own(id | Shape.Acc) >= 0;
    public virtual bool Delete(int id) { named = null; int at = Own(id), k = id; if (at < 0) { k = id | Shape.Acc; at = Own(k); } if (at < 0) return true; if (shape != null) ToTable(); order.RemoveAt(at); map.Clear(); for (int i = 0; i < order.Count; i++) map[order[i]] = i; Array.Copy(slots, at + 1, slots, at, slots.Length - at - 1); return true; }
    public void Define(int id, Fn get, Fn set) { int at = Own(id | Shape.Acc); if (at < 0) { if (Own(id) >= 0) Delete(id); Append(id | Shape.Acc, default, false); at = Own(id | Shape.Acc); slots[at] = new Val(new Accessor(), 0); } var a = (Accessor)slots[at].o; if (get != null) a.get = get; if (set != null) a.set = set; }
    // The names of the fields, numbers first, as a browser lists them.
    public virtual List<string> Keys() { var v = Named(); var r = new List<string>(v.Length); foreach (var x in v) r.Add((string)x.o); return r; }
    // Do its fields stand in the order a browser lists them, with nothing to work out? Then its values can be copied as they lie.
    public bool Simple { get { if (shape == null || this is Native) return false; if (shape.simple == 0) { shape.simple = 1; foreach (int id in shape.Keys()) if ((id & Shape.Acc) != 0 || Names.Of(id) is var s && s.Length > 0 && s[0] >= '0' && s[0] <= '9') shape.simple = 2; } return shape.simple == 1; } } public Val[] Values() { var v = new Val[shape.n]; Array.Copy(slots, v, v.Length); return v; }
    // The same list, kept until a field comes or goes. Nobody may write in it.
    Val[] named; public Val[] Named() { if (shape != null) return shape.named ??= List(shape.Keys()); if (named == null || named.Length != order.Count) named = List(order.ToArray()); return named; }
    static Val[] List(int[] ids) { var r = new List<string>(ids.Length); List<uint> nums = null; foreach (int id in ids) { string s = Names.Of(id & ~Shape.Acc); if (s.Length > 0 && s.Length < 10 && s[0] >= '0' && s[0] <= '9' && uint.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out uint u) && u.ToString(CultureInfo.InvariantCulture) == s) (nums ??= new List<uint>()).Add(u); else r.Add(s); } if (nums != null) { nums.Sort(); r.InsertRange(0, nums.ConvertAll(u => u.ToString(CultureInfo.InvariantCulture))); } var v = new Val[r.Count]; for (int i = 0; i < v.Length; i++) v[i] = r[i]; return v; }
    // A method called by name. n is how many arguments there are; `all` holds them when there are more than four.
    public virtual Val Do(int id, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) { var f = Get(id); if (f.o is Fn g) return g.Apply(this, n, a, b, c, d, all); if (id == N.hasOwnProperty) return a.o != null && HasOwn(Names.Id(J.S(a))); if (id == N.toString) return "[object Object]"; throw new JsError($"{GetType().Name} {cls?.name} has no function '{Names.Of(id)}'"); }

    public Obj Put(int id, Val v) { Put(id, v, false); return this; }
    public Obj PutK(Val k, Val v) { Put(Names.Id(J.S(k)), v, true); return this; }
    public Obj Spread(Val v) { if (v.o is Obj b) foreach (var k in b.Keys()) { int id = Names.Id(k); Put(id, b.Get(id), false); } return this; }
    public Obj Getter(int id, Val f) { Define(id, (Fn)f.o, null); return this; } public Obj Setter(int id, Val f) { Define(id, null, (Fn)f.o); return this; }
  }

  // Something written by hand: its own fields come first (override Get, Set and Do), anything else the game hangs on it is kept in `extra`.
  public abstract class Native : Obj {
    Obj extra; protected Native() : base(null, null) { }
    public override Val Get(int id) => extra != null ? extra.Get(id) : default; public override void Set(int id, Val v) => (extra ??= new Obj()).Set(id, v);
    public override bool Has(int id) => extra != null && extra.Has(id); public override bool HasOwn(int id) => Has(id); public override bool Delete(int id) => extra == null || extra.Delete(id);
    public override List<string> Keys() => extra != null ? extra.Keys() : new List<string>();
  }

  // Every property name has a number: the ones in the code at build time (N), the rest as they turn up.
  public static class Names {
    static readonly List<string> all = new List<string>(N.Names); static readonly Dictionary<string, int> ids = Index();
    static Dictionary<string, int> Index() { var d = new Dictionary<string, int>(StringComparer.Ordinal); for (int i = 0; i < all.Count; i++) d[all[i]] = i; return d; }
    public static int Id(string s) { if (ids.TryGetValue(s, out int i)) return i; ids[s] = i = all.Count; all.Add(s); return i; } public static string Of(int id) => all[id];
  }

  public delegate Val D0(Val self); public delegate Val D1(Val self, Val a); public delegate Val D2(Val self, Val a, Val b); public delegate Val D3(Val self, Val a, Val b, Val c); public delegate Val D4(Val self, Val a, Val b, Val c, Val d);
  public delegate Val D5(Val self, Val a, Val b, Val c, Val d, Val e); public delegate Val D6(Val self, Val a, Val b, Val c, Val d, Val e, Val f); public delegate Val DN(Val self, Val[] v);

  public sealed class Fn : Native {
    public object own; // what a hand-written function keeps, for other hand-written code (Quick.cs)
    readonly int k; readonly D0 f0; readonly D1 f1; readonly D2 f2; readonly D3 f3; readonly D4 f4; readonly D5 f5; readonly D6 f6; readonly DN fn;
    public Fn(D0 f) { k = 0; f0 = f; } public Fn(D1 f) { k = 1; f1 = f; } public Fn(D2 f) { k = 2; f2 = f; } public Fn(D3 f) { k = 3; f3 = f; } public Fn(D4 f) { k = 4; f4 = f; } public Fn(D5 f) { k = 5; f5 = f; } public Fn(D6 f) { k = 6; f6 = f; } public Fn(DN f) { k = 7; fn = f; }
    public Val Call(Val s) { switch (k) { case 0: return f0(s); case 1: return f1(s, default); case 2: return f2(s, default, default); case 7: return fn(s, new Val[0]); } return Call(s, 0, default, default, default, default, default, default); }
    public Val Call(Val s, Val a) { switch (k) { case 0: return f0(s); case 1: return f1(s, a); case 2: return f2(s, a, default); case 7: return fn(s, new[] { a }); } return Call(s, 1, a, default, default, default, default, default); }
    public Val Call(Val s, Val a, Val b) { switch (k) { case 0: return f0(s); case 1: return f1(s, a); case 2: return f2(s, a, b); case 3: return f3(s, a, b, default); case 7: return fn(s, new[] { a, b }); } return Call(s, 2, a, b, default, default, default, default); }
    public Val Call(Val s, Val a, Val b, Val c) { switch (k) { case 0: return f0(s); case 1: return f1(s, a); case 2: return f2(s, a, b); case 3: return f3(s, a, b, c); case 7: return fn(s, new[] { a, b, c }); } return Call(s, 3, a, b, c, default, default, default); }
    public Val Call(Val s, int n, Val a, Val b, Val c, Val d, Val e, Val f) { switch (k) { case 0: return f0(s); case 1: return f1(s, a); case 2: return f2(s, a, b); case 3: return f3(s, a, b, c); case 4: return f4(s, a, b, c, d); case 5: return f5(s, a, b, c, d, e); case 6: return f6(s, a, b, c, d, e, f); } var v = new Val[n]; for (int i = 0; i < n; i++) v[i] = i == 0 ? a : i == 1 ? b : i == 2 ? c : i == 3 ? d : i == 4 ? e : f; return fn(s, v); }
    public Val Apply(Val s, Val[] v) { if (k == 7) return fn(s, v); return Call(s, v.Length, J.Arg(v, 0), J.Arg(v, 1), J.Arg(v, 2), J.Arg(v, 3), J.Arg(v, 4), J.Arg(v, 5)); }
    public Val Apply(Val s, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) => all != null ? Apply(s, all) : n == 0 ? Call(s) : n == 1 ? Call(s, a) : n == 2 ? Call(s, a, b) : n == 3 ? Call(s, a, b, c) : Call(s, n, a, b, c, d, default, default);
    public override Val Do(int id, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) { if (id == N.call) { var v = new Val[Math.Max(0, n - 1)]; for (int i = 0; i < v.Length; i++) v[i] = all != null ? all[i + 1] : i == 0 ? b : i == 1 ? c : d; return Apply(a, v); } if (id == N.apply) return Apply(a, b.o is Arr r ? r.ToArgs() : new Val[0]); if (id == N.bind) { var self = a; return new Fn((Val _, Val[] v) => Apply(self, v)); } return base.Do(id, n, a, b, c, d, all); }
  }

  public sealed class Cls : Native {
    public readonly string name; public Func<Val[], Val> make; public Cls parent; public Fn ctor; public Shape root; int size = 4; readonly Dictionary<int, Val> methods = new Dictionary<int, Val>(); readonly Dictionary<int, Fn> getters = new Dictionary<int, Fn>(), setters = new Dictionary<int, Fn>();
    public Cls(string name) { this.name = name; root = new Shape(this); }
    public void Setup(Val up) { parent = up.o as Cls; } public void Method(int id, Val f) => methods[id] = f; public void Getter(int id, Val f) => getters[id] = (Fn)f.o; public void Setter(int id, Val f) => setters[id] = (Fn)f.o; public void Static(int id, Val f) => Set(id, f);
    public bool FindMethod(int id, out Val f) { for (var c = this; c != null; c = c.parent) if (c.methods.TryGetValue(id, out f)) return true; f = default; return false; }
    public Fn FindGetter(int id) { for (var c = this; c != null; c = c.parent) if (c.getters.TryGetValue(id, out var f)) return f; return null; } public Fn FindSetter(int id) { for (var c = this; c != null; c = c.parent) if (c.setters.TryGetValue(id, out var f)) return f; return null; }
    public Fn Ctor { get { for (var c = this; c != null; c = c.parent) if (c.ctor != null) return c.ctor; return null; } } public bool Is(Cls other) { for (var c = this; c != null; c = c.parent) if (c == other) return true; return false; }
    public Obj Blank() => new Obj(root, new Val[size]); public Val Done(Obj o) { if (o.shape != null && o.shape.n > size) size = o.shape.n; return o; }
    public override Val Get(int id) { if (id == N.name) return name; if (id == N.prototype) return proto ??= new Proto(this); var v = base.Get(id); return v.o == null && parent != null ? parent.Get(id) : v; }
    // Gloomling.prototype.fightPose = ...: a method given to a class later on.
    Proto proto; sealed class Proto : Native { readonly Cls c; public Proto(Cls c) { this.c = c; } public override Val Get(int id) => c.FindMethod(id, out var f) ? f : base.Get(id); public override void Set(int id, Val v) => c.Method(id, v); }
  }

  public static partial class J {
    static readonly Val U = default; static readonly Val[] noArgs = new Val[0];

    // ---- what a value is ----
    public static bool T(Val v) { var o = v.o; if (o == null) return false; if (ReferenceEquals(o, Val.NumT) || ReferenceEquals(o, Val.BoolT)) return v.n != 0 && v.n == v.n; if (ReferenceEquals(o, Val.NullT)) return false; return !(o is string s) || s.Length > 0; }
    public static bool T(double d) => d != 0 && d == d; public static bool T(string s) => !string.IsNullOrEmpty(s); public static bool T(bool b) => b;
    public static bool T(out Val t, Val v) { t = v; return T(v); } public static bool T(out double t, double v) { t = v; return T(v); } public static bool T(out string t, string v) { t = v; return T(v); } public static bool T(out bool t, bool v) { t = v; return v; }
    public static bool NN(Val v) => v.o != null && !ReferenceEquals(v.o, Val.NullT); public static bool NN(double d) => true; public static bool NN(string s) => s != null; public static bool NN(bool b) => true;
    public static bool NN(out Val t, Val v) { t = v; return NN(v); } public static bool NN(out double t, double v) { t = v; return true; } public static bool NN(out string t, string v) { t = v; return v != null; } public static bool NN(out bool t, bool v) { t = v; return true; }
    public static bool Def(Val v) => v.o != null; public static bool Is1(out Val t, Val v) { t = v; return true; }
    public static Val Tmp(out Val t, Val v) => t = v; public static double Tmp(out double t, double v) => t = v; public static string Tmp(out string t, string v) => t = v; public static bool Tmp(out bool t, bool v) => t = v; public static Val[] Tmp(out Val[] t, Val[] v) => t = v;
    public static double N(Val v) { var o = v.o; if (ReferenceEquals(o, Val.NumT) || ReferenceEquals(o, Val.BoolT)) return v.n; if (o == null) return double.NaN; if (ReferenceEquals(o, Val.NullT)) return 0; if (o is string s) return ParseNum(s); if (o is Arr a) return a.n == 0 ? 0 : a.n == 1 ? N(a.a[0]) : double.NaN; return double.NaN; }
    public static double N(double d) => d; public static double N(bool b) => b ? 1 : 0; public static double N(string s) => ParseNum(s);
    public static double ParseNum(string s) { s = s.Trim(); if (s.Length == 0) return 0; if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) return long.TryParse(s.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out long h) ? h : double.NaN; if (s == "Infinity") return double.PositiveInfinity; if (s == "-Infinity") return double.NegativeInfinity; return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double d) ? d : double.NaN; }
    public static int I(double d) { if (d >= -2147483648.0 && d <= 2147483647.0) return (int)d; if (double.IsNaN(d) || double.IsInfinity(d)) return 0; d = Math.Truncate(d); double m = d - Math.Floor(d / 4294967296.0) * 4294967296.0; return unchecked((int)(uint)m); }
    public static string S(Val v) { var o = v.o; if (o == null) return "undefined"; if (ReferenceEquals(o, Val.NumT)) return S(v.n); if (ReferenceEquals(o, Val.BoolT)) return v.n != 0 ? "true" : "false"; if (ReferenceEquals(o, Val.NullT)) return "null"; if (o is string s) return s; if (o is Arr a) return a.Join(","); if (o is Fn) return "function"; if (o is Cls c) return "class " + c.name; if (o is Obj b && b.Has(Js.N.toString)) return S(b.Do(Js.N.toString, 0, U, U, U, U, null)); return "[object Object]"; }
    public static string S(bool b) => b ? "true" : "false"; public static string S(string s) => s;
    public static string S(double d) { if (d == Math.Floor(d) && Math.Abs(d) < 1e15) return ((long)d).ToString(CultureInfo.InvariantCulture); if (double.IsNaN(d)) return "NaN"; if (double.IsInfinity(d)) return d > 0 ? "Infinity" : "-Infinity";
      string r = d.ToString("R", CultureInfo.InvariantCulture); int e = r.IndexOf('E'), x = 0; if (e < 0) return r; x = int.Parse(r.Substring(e + 1), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture); r = r.Substring(0, e); string sign = ""; if (r[0] == '-') { sign = "-"; r = r.Substring(1); } int dot = r.IndexOf('.'); string digits = r.Replace(".", ""); int p = (dot < 0 ? r.Length : dot) + x; // the point sits after p digits
      if (p > 0 && p <= 21) return sign + (digits.Length <= p ? digits.PadRight(p, '0') : digits.Substring(0, p) + "." + digits.Substring(p)); if (p <= 0 && p > -6) return sign + "0." + new string('0', -p) + digits; return sign + digits.Substring(0, 1) + (digits.Length > 1 ? "." + digits.Substring(1) : "") + "e" + (p - 1 >= 0 ? "+" : "-") + Math.Abs(p - 1); }
    public static string TypeOf(Val v) { var o = v.o; if (o == null) return "undefined"; if (o is Tag t) return ReferenceEquals(t, Val.NullT) ? "object" : t.ToString(); return o is string ? "string" : o is Fn || o is Cls ? "function" : "object"; }
    public static string Describe(Val v) => v.o is Obj b && b.Has(Js.N.message) ? S(b.Get(Js.N.message)) : S(v);
    public static Exception Throw(Val v) => new JsError(v); public static Val Caught(Exception e) => e is JsError j && j.value.o is Obj ? j.value : (Val)new Obj().Put(Js.N.message, e.Message).Put(Js.N.stack, e.StackTrace ?? "");
    static readonly HashSet<string> told = new HashSet<string>(); public static Action<string> Say = Console.WriteLine; public static Val Missing(string what) { if (told.Add(what)) Say("not written yet: " + what); return default; }

    // ---- operators ----
    public static Val Add(Val a, Val b) { if (a.IsNum && b.IsNum) return a.n + b.n; if (a.o is string || b.o is string || a.o is Obj || b.o is Obj) return S(a) + S(b); return N(a) + N(b); }
    public static bool Eq(Val a, Val b) { if (ReferenceEquals(a.o, b.o)) return !(ReferenceEquals(a.o, Val.NumT) || ReferenceEquals(a.o, Val.BoolT)) || a.n == b.n; return a.o is string s && b.o is string t && string.Equals(s, t, StringComparison.Ordinal); }
    public static bool Same(Val a, Val b) { if (a.IsNone || b.IsNone) return a.IsNone && b.IsNone; if (Eq(a, b)) return true; if (a.o is Obj && b.o is Obj || a.o is string && b.o is string) return false; return a.o is Obj || b.o is Obj ? S(a) == S(b) : N(a) == N(b); }
    public static bool Lt(Val a, Val b) => a.o is string s && b.o is string t ? string.CompareOrdinal(s, t) < 0 : N(a) < N(b); public static bool Gt(Val a, Val b) => Lt(b, a);
    public static bool Le(Val a, Val b) => a.o is string s && b.o is string t ? string.CompareOrdinal(s, t) <= 0 : N(a) <= N(b); public static bool Ge(Val a, Val b) => Le(b, a);
    public static bool In(Val k, Val o) => o.o is Arr a && k.IsNum ? k.n >= 0 && k.n < a.n : o.o is Obj b && b.Has(Names.Id(S(k)));
    public static bool Is(Val v, Val c) => v.o is Obj b && c.o is Cls k && b.cls != null && b.cls.Is(k);
    public static Val Void(Val v) => default; public static Val Last(params Val[] v) => v[v.Length - 1]; public static bool Delete(Val o, Val k) => !(o.o is Obj b) || b.Delete(Names.Id(S(k)));

    // ---- fields ----
    // a property that only ever holds numbers
    [Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)] public static double Gn(Val v, int id, ref Site s) { if (v.o is Obj ob && s.at >= 0 && ob.shape != null && ReferenceEquals(ob.shape, s.shape)) { ref var q = ref ob.slots[s.at]; return ReferenceEquals(q.o, Val.NumT) ? q.n : N(q); } return N(Get(v, id, ref s)); }
    // --check: says once where a value the translator took for a number is something else (NA: in a sum; NC: kept, so a missing one matters too)
    static readonly System.Collections.Generic.HashSet<string> said = new System.Collections.Generic.HashSet<string>();
    public static double NA(Val v, string at) { if (v.o != null && !ReferenceEquals(v.o, Val.NumT) && !ReferenceEquals(v.o, Val.BoolT) && said.Add("a" + at)) Say("not a number: " + at + " is " + TypeOf(v) + " " + S(v)); return N(v); }
    public static double NC(Val v, string at) { if (!ReferenceEquals(v.o, Val.NumT) && said.Add("c" + at)) Say("no number: " + at + " is " + TypeOf(v)); return N(v); }
    [Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)] public static Val Get(Val v, int id, ref Site s) { if (v.o is Obj ob) { var sh = ob.shape; if (sh == null) return ob.Get(id); if (ReferenceEquals(sh, s.shape)) return s.at >= 0 ? ob.slots[s.at] : s.at == -1 ? s.val : ((Fn)s.val.o).Call(v); return Miss(ob, sh, id, ref s); } return Prim(v, id); }
    [Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)] static Val Miss(Obj ob, Shape sh, int id, ref Site s) { if (ReferenceEquals(sh, s.shape2)) return s.at2 >= 0 ? ob.slots[s.at2] : s.at2 == -1 ? s.val2 : ((Fn)s.val2.o).Call(ob);
      int at = sh.Quick(id); if (at >= 0) { if (s.shape2 == null || (++turns & 31) == 0) Keep(ref s, sh, at, default); return ob.slots[at]; } if (sh.Find(id | Shape.Acc) >= 0) return ob.Get(id); var c = sh.cls; if (c != null) { if (c.FindMethod(id, out var m)) { Keep(ref s, sh, -1, m); return m; } var g = c.FindGetter(id); if (g != null) { Keep(ref s, sh, -2, g); return g.Call(ob); } if (id == Js.N.constructor) return c; } Keep(ref s, sh, -1, default); return default; }
    static int turns; static void Keep(ref Site s, Shape sh, int at, in Val v) { s.shape2 = s.shape; s.at2 = s.at; s.val2 = s.val; s.shape = sh; s.at = at; s.val = v; }
    static Val Prim(Val v, int id) { if (v.o is string t) return id == Js.N.length ? t.Length : default(Val); if (v.IsNone) throw new JsError($"cannot read '{Names.Of(id)}' of {S(v)}"); return default; }
    [Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)] public static Val Set(Val v, int id, ref Site s, Val x) { if (v.o is Obj ob) { var sh = ob.shape; if (sh != null) { if (ReferenceEquals(sh, s.shape)) { ob.slots[s.at] = x; return x; } int at = sh.Find(id); if (at >= 0) { s.shape = sh; s.at = at; ob.slots[at] = x; return x; } } ob.Set(id, x); return x; } if (v.IsNone) throw new JsError($"cannot set '{Names.Of(id)}' of {S(v)}"); return x; }
    public static double Set(Val v, int id, ref Site s, double x) { Set(v, id, ref s, (Val)x); return x; }
    public static double Len(Val v) { if (v.o is Arr a) return a.n; if (v.o is string s) return s.Length; if (v.o is Obj b) return N(b.Get(Js.N.length)); if (v.IsNone) throw new JsError("cannot read 'length' of " + S(v)); return double.NaN; }
    public static Val At(Val v, double i) { if (v.o is Arr a) { int k = (int)i; return k == i && (uint)k < (uint)a.n ? a.a[k] : default; } if (v.o is TArr t) { int k = (int)i; return k == i && (uint)k < (uint)t.n ? t[k] : default(Val); } if (v.o is string s) { int k = (int)i; return k == i && (uint)k < (uint)s.Length ? s.Substring(k, 1) : default(Val); } return GetK(v, S(i)); }
    public static Val GetK(Val v, double i) => At(v, i); public static Val GetK(Val v, string k) => v.o is Arr a && k.Length > 0 && k[0] <= '9' && int.TryParse(k, out int i) ? At(v, i) : v.o is Obj b ? b.Get(Names.Id(k)) : Prim(v, Names.Id(k));
    public static Val GetK(Val v, Val k) => k.IsNum ? At(v, k.n) : GetK(v, S(k)); public static Val GetK(Val v, bool k) => GetK(v, S(k));
    public static Val SetK(Val v, double i, Val x) { if (v.o is Arr a) { int k = (int)i; if (k == i && k >= 0) { a.Put(k, x); return x; } } else if (v.o is TArr t) { int k = (int)i; if (k == i && (uint)k < (uint)t.n) t[k] = N(x); return x; } return SetK(v, S(i), x); }
    public static Val SetK(Val v, string k, Val x) { if (v.o is Arr a && k.Length > 0 && k[0] <= '9' && int.TryParse(k, out int i)) { a.Put(i, x); return x; } if (!(v.o is Obj b)) throw new JsError($"cannot set '{k}' of {S(v)}"); if (b is Native) b.Set(Names.Id(k), x); else b.Put(Names.Id(k), x, true); return x; }
    public static Val SetK(Val v, Val k, Val x) => k.IsNum ? SetK(v, k.n, x) : SetK(v, S(k), x);

    // ---- calls ----
    [Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)] static Val Fnd(Val v, int id, ref Site s, out Obj hand) { hand = null; if (v.o is Obj ob) { var sh = ob.shape; if (sh != null) { if (ReferenceEquals(sh, s.shape)) { if (s.at >= 0) return ob.slots[s.at]; if (s.at == -1 && s.val.o != null) return s.val; } var f = Miss(ob, sh, id, ref s); if (f.o != null) return f; } hand = ob; return default; } hand = null; return default; }
    static Fn AsFn(Val f, int id) => f.o as Fn ?? throw new JsError($"'{Names.Of(id)}' is {TypeOf(f)}, not a function");
    public static Val M(Val o, int id, ref Site s) { var f = Fnd(o, id, ref s, out var h); return f.o != null ? AsFn(f, id).Call(o) : h != null ? h.Do(id, 0, U, U, U, U, null) : PrimDo(o, id, 0, U, U, null); }
    public static Val M(Val o, int id, ref Site s, Val a) { var f = Fnd(o, id, ref s, out var h); return f.o != null ? AsFn(f, id).Call(o, a) : h != null ? h.Do(id, 1, a, U, U, U, null) : PrimDo(o, id, 1, a, U, null); }
    public static Val M(Val o, int id, ref Site s, Val a, Val b) { var f = Fnd(o, id, ref s, out var h); return f.o != null ? AsFn(f, id).Call(o, a, b) : h != null ? h.Do(id, 2, a, b, U, U, null) : PrimDo(o, id, 2, a, b, null); }
    public static Val M(Val o, int id, ref Site s, Val a, Val b, Val c) { var f = Fnd(o, id, ref s, out var h); return f.o != null ? AsFn(f, id).Call(o, a, b, c) : h != null ? h.Do(id, 3, a, b, c, U, null) : PrimDo(o, id, 3, a, b, null); }
    public static Val M(Val o, int id, ref Site s, Val a, Val b, Val c, Val d) { var f = Fnd(o, id, ref s, out var h); return f.o != null ? AsFn(f, id).Call(o, 4, a, b, c, d, U, U) : h != null ? h.Do(id, 4, a, b, c, d, null) : PrimDo(o, id, 4, a, b, null); }
    public static Val M(Val o, int id, ref Site s, Val a, Val b, Val c, Val d, Val e) { var f = Fnd(o, id, ref s, out var h); return f.o != null ? AsFn(f, id).Call(o, 5, a, b, c, d, e, U) : h != null ? h.Do(id, 5, a, b, c, d, new[] { a, b, c, d, e }) : PrimDo(o, id, 5, a, b, null); }
    public static Val M(Val o, int id, ref Site s, Val a, Val b, Val c, Val d, Val e, Val g) { var f = Fnd(o, id, ref s, out var h); return f.o != null ? AsFn(f, id).Call(o, 6, a, b, c, d, e, g) : h != null ? h.Do(id, 6, a, b, c, d, new[] { a, b, c, d, e, g }) : PrimDo(o, id, 6, a, b, null); }
    public static Val MN(Val o, int id, ref Site s, Val[] v) { var f = Fnd(o, id, ref s, out var h); return f.o != null ? AsFn(f, id).Apply(o, v) : h != null ? h.Do(id, v.Length, Arg(v, 0), Arg(v, 1), Arg(v, 2), Arg(v, 3), v) : PrimDo(o, id, v.Length, Arg(v, 0), Arg(v, 1), v); }
    public static Val MN(Val o, int id, ref Site s, Arr v) => MN(o, id, ref s, v.ToArgs());
    static Fn Callee(Val f) => f.o as Fn ?? throw new JsError($"{S(f)} is not a function");
    public static Val C(Val f) => Callee(f).Call(U); public static Val C(Val f, Val a) => Callee(f).Call(U, a); public static Val C(Val f, Val a, Val b) => Callee(f).Call(U, a, b); public static Val C(Val f, Val a, Val b, Val c) => Callee(f).Call(U, a, b, c); public static Val C(Val f, Val a, Val b, Val c, Val d) => Callee(f).Call(U, 4, a, b, c, d, U, U); public static Val C(Val f, Val a, Val b, Val c, Val d, Val e) => Callee(f).Call(U, 5, a, b, c, d, e, U); public static Val C(Val f, Val a, Val b, Val c, Val d, Val e, Val g) => Callee(f).Call(U, 6, a, b, c, d, e, g);
    public static Val CS(Val f, Val o) => Callee(f).Call(o); public static Val CS(Val f, Val o, Val a) => Callee(f).Call(o, a); public static Val CS(Val f, Val o, Val a, Val b) => Callee(f).Call(o, a, b); public static Val CS(Val f, Val o, Val a, Val b, Val c) => Callee(f).Call(o, a, b, c); public static Val CS(Val f, Val o, Val a, Val b, Val c, Val d) => Callee(f).Call(o, 4, a, b, c, d, U, U); public static Val CS(Val f, Val o, Val a, Val b, Val c, Val d, Val e) => Callee(f).Call(o, 5, a, b, c, d, e, U); public static Val CS(Val f, Val o, Val a, Val b, Val c, Val d, Val e, Val g) => Callee(f).Call(o, 6, a, b, c, d, e, g);
    public static Val CSN(Val f, Val o, Val[] v) => Callee(f).Apply(o, v); public static Val CSN(Val f, Val o, Arr v) => Callee(f).Apply(o, v.ToArgs());
    static Cls Maker(Val c) => c.o as Cls ?? throw new JsError($"{S(c)} cannot be made with new");
    public static Val New(Val c) { var k = Maker(c); if (k.make != null) return k.make(noArgs); var o = k.Blank(); k.Ctor?.Call(o); return k.Done(o); } public static Val New(Val c, Val a) { var k = Maker(c); if (k.make != null) return k.make(new[] { a }); var o = k.Blank(); k.Ctor?.Call(o, a); return k.Done(o); } public static Val New(Val c, Val a, Val b) { var k = Maker(c); if (k.make != null) return k.make(new[] { a, b }); var o = k.Blank(); k.Ctor?.Call(o, a, b); return k.Done(o); } public static Val New(Val c, Val a, Val b, Val d) { var k = Maker(c); if (k.make != null) return k.make(new[] { a, b, d }); var o = k.Blank(); k.Ctor?.Call(o, a, b, d); return k.Done(o); }
    public static Val New(Val c, params Val[] v) => NewN(c, v); public static Val NewN(Val c, Val[] v) { var k = Maker(c); if (k.make != null) return k.make(v); var o = k.Blank(); k.Ctor?.Apply(o, v); return k.Done(o); } public static Val NewN(Val c, Arr v) => NewN(c, v.ToArgs());
    public static Val F0(D0 f) => new Fn(f); public static Val F1(D1 f) => new Fn(f); public static Val F2(D2 f) => new Fn(f); public static Val F3(D3 f) => new Fn(f); public static Val F4(D4 f) => new Fn(f); public static Val F5(D5 f) => new Fn(f); public static Val F6(D6 f) => new Fn(f); public static Val FN(DN f) => new Fn(f);
    public static Val Arg(Val[] v, int i) => i < v.Length ? v[i] : default; public static Val Rest(Val[] v, int from) { if (from >= v.Length) return new Arr(noArgs); var r = new Val[v.Length - from]; Array.Copy(v, from, r, 0, r.Length); return new Arr(r); } public static Val[] L(params Val[] v) => v;

    // ---- making and taking apart ----
    public static Val O(Lit l, params Val[] v) => new Obj(l.shape, v); public static Obj O0() => new Obj(); public static Val A(params Val[] v) => new Arr(v); public static Arr A0() => new Arr(new Val[4], 0);
    public static Val From(Val v, int i) => It(v).Slice(i, int.MaxValue); public static Val Without(Val v, params int[] ids) { var r = new Obj(); if (v.o is Obj b) foreach (var k in b.Keys()) { int id = Names.Id(k); if (Array.IndexOf(ids, id) < 0) r.Put(id, b.Get(id), false); } return r; }
    public static Arr Keys(Val v) { if (v.o is Obj p && !(v.o is Native)) return new Arr((Val[])p.Named().Clone()); var r = A0(); if (v.o is Arr a) for (int i = 0; i < a.n; i++) r.Add(S((double)i)); else if (v.o is Obj b) foreach (var k in b.Keys()) r.Add(k); return r; }
    public static double KeyN(Val v) => v.o is Obj p && !(v.o is Native) ? p.Named().Length : Keys(v).n; public static Arr Walk(Val v) => v.o is Obj p && !(v.o is Native) ? new Arr(p.Named()) : Keys(v); // for (const k in v): only looked through
    // What `for (x of v)` walks: a list is walked as it is, so things added on the way are met too.
    public static Arr It(Val v) { if (v.o is Arr a) return a; var r = A0(); if (v.o is string s) { foreach (char c in s) r.Add(c.ToString()); return r; } if (v.o is TArr t) { for (int i = 0; i < t.n; i++) r.Add(t[i]); return r; } if (v.o is JMap m) return m.Walk(); throw new JsError($"{S(v)} cannot be walked"); }
  }
}

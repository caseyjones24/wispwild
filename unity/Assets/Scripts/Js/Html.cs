// Turns markup into elements and elements back into markup, as far as the game writes it: tags, attributes, the usual entities.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Wisp.Js {
  public static class Html {
    static readonly Dictionary<string, string> named = new Dictionary<string, string> { ["amp"] = "&", ["lt"] = "<", ["gt"] = ">", ["quot"] = "\"", ["apos"] = "'", ["nbsp"] = "\u00a0", ["middot"] = "\u00b7", ["ndash"] = "\u2013", ["mdash"] = "\u2014", ["hellip"] = "\u2026", ["times"] = "\u00d7", ["deg"] = "\u00b0", ["frac12"] = "\u00bd", ["lsquo"] = "\u2018", ["rsquo"] = "\u2019", ["ldquo"] = "\u201c", ["rdquo"] = "\u201d", ["larr"] = "\u2190", ["uarr"] = "\u2191", ["rarr"] = "\u2192", ["darr"] = "\u2193", ["check"] = "\u2713", ["eacute"] = "\u00e9" };
    static readonly HashSet<string> alone = new HashSet<string> { "br", "img", "hr", "input", "meta", "link", "wbr" }; // tags that never have an end
    static readonly HashSet<string> endsP = new HashSet<string> { "div", "p", "table", "h1", "h2", "h3", "h4", "ul", "ol" };

    public static string Plain(string s) { // entities become the letters they stand for
      int i = s.IndexOf('&'); if (i < 0) return s; var b = new StringBuilder(s.Length); int from = 0;
      for (; i >= 0; i = i < s.Length ? s.IndexOf('&', i) : -1) {
        int e = s.IndexOf(';', i + 1); if (e < 0 || e - i > 10) { i++; continue; } string k = s.Substring(i + 1, e - i - 1), v = null;
        if (k.Length > 1 && k[0] == '#') { bool hex = k[1] == 'x' || k[1] == 'X'; if (int.TryParse(k.Substring(hex ? 2 : 1), hex ? NumberStyles.HexNumber : NumberStyles.None, CultureInfo.InvariantCulture, out int c) && c > 0 && c < 0x110000 && (c < 0xd800 || c > 0xdfff)) v = char.ConvertFromUtf32(c); } else named.TryGetValue(k, out v);
        if (v == null) { i++; continue; } b.Append(s, from, i - from).Append(v); from = i = e + 1; }
      return b.Append(s, from, s.Length - from).ToString(); }

    static bool Space(char c) => c == ' ' || c == '\n' || c == '\t' || c == '\r';

    // Puts what the markup says inside `into`. Does not tell the page: whoever calls does that once, at the end.
    public static void Parse(string s, El into) {
      var at = into; int i = 0, n = s.Length;
      void Up(string tag) { for (var e = at; e != into; e = e.parent) if (e.tag == tag) { at = e.parent; return; } } // closes the nearest open one, and whatever stands open inside it
      bool Open(string tag, string stop) { for (var e = at; e != into; e = e.parent) { if (e.tag == tag) return true; if (e.tag == stop) return false; } return false; }
      while (i < n) {
        if (s[i] != '<' || i + 1 < n && !char.IsLetter(s[i + 1]) && s[i + 1] != '/' && s[i + 1] != '!') { int e = s.IndexOf('<', i + 1); if (e < 0) e = n; at.PutKid(El.Words(Plain(s.Substring(i, e - i)))); i = e; continue; }
        if (string.CompareOrdinal(s, i, "<!--", 0, 4) == 0) { int e = s.IndexOf("-->", i + 4, StringComparison.Ordinal); i = e < 0 ? n : e + 3; continue; }
        if (s[i + 1] == '!') { int e = s.IndexOf('>', i); i = e < 0 ? n : e + 1; continue; }
        bool end = s[i + 1] == '/'; int k = i + (end ? 2 : 1), from = k; while (k < n && !Space(s[k]) && s[k] != '>' && s[k] != '/') k++;
        bool svg = false; for (var e = at; e != into.parent && e != null; e = e.parent) if (e.tag == "svg") { svg = true; break; }
        string tag = s.Substring(from, k - from); if (!svg) tag = tag.ToLowerInvariant();
        if (end) { Up(tag); int e = s.IndexOf('>', k); i = e < 0 ? n : e + 1; continue; }
        if (endsP.Contains(tag) && Open("p", "td")) Up("p"); if (tag == "tr") { if (Open("tr", "table")) Up("tr"); if (at.tag == "table") { var tb = new El("tbody"); at.PutKid(tb); at = tb; } } else if (tag == "td" || tag == "th") { if (Open("td", "table")) Up("td"); else if (Open("th", "table")) Up("th"); } else if (tag == "li" && Open("li", "ul")) Up("li");
        var el = new El(tag); bool shut = false;
        while (k < n && s[k] != '>') {
          if (Space(s[k])) { k++; continue; } if (s[k] == '/') { shut = k + 1 < n && s[k + 1] == '>'; k++; continue; }
          int a = k; while (k < n && s[k] != '=' && s[k] != '>' && s[k] != '/' && !Space(s[k])) k++; string name = s.Substring(a, k - a), val = ""; if (k == a) { k++; continue; }
          if (k < n && s[k] == '=') { k++; if (k < n && (s[k] == '"' || s[k] == '\'')) { int q = s.IndexOf(s[k], k + 1); if (q < 0) q = n; val = s.Substring(k + 1, q - k - 1); k = Math.Min(n, q + 1); } else { a = k; while (k < n && s[k] != '>' && !Space(s[k])) k++; val = s.Substring(a, k - a); } }
          el.PutAttr(name, Plain(val)); }
        i = k + 1; at.PutKid(el); if (!alone.Contains(tag) && !(shut && (svg || tag == "svg"))) at = el;
      } }

    static void Safe(StringBuilder b, string s, bool attr) { foreach (char c in s) switch (c) { case '&': b.Append("&amp;"); break; case '\u00a0': b.Append("&nbsp;"); break; case '<': b.Append(attr ? "<" : "&lt;"); break; case '>': b.Append(attr ? ">" : "&gt;"); break; case '"': b.Append(attr ? "&quot;" : "\""); break; default: b.Append(c); break; } }
    public static void Write(El e, StringBuilder b, bool outer) {
      if (e.tag == El.Text) { Safe(b, e.str, false); return; }
      if (outer) { b.Append('<').Append(e.tag); foreach (var (k, v) in e.Attrs()) { b.Append(' ').Append(k).Append("=\""); Safe(b, v, true); b.Append('"'); } b.Append('>'); if (alone.Contains(e.tag)) return; }
      foreach (var k in e.kids) Write(k, b, true); if (outer) b.Append("</").Append(e.tag).Append('>'); }
  }
}

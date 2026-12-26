// Which Unity shader draws which of the browser game's surfaces: the W*.shader files, chosen by what three.js knows a surface by (its kind, its key,
// or for one with a program of its own the hash of that program), and the switches that go with it. unity/LOOKS.md has the whole list and what each value means.
#if WISP_GAME
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wisp {
  // A surface as three.js describes it. side: 0 front, 1 back, 2 both; blending and its two factors: three's numbers; env: how strongly it mirrors the sky (0: it has no such picture).
  public struct LookAt {
    public string type, key; public uint hash; public bool flat, vc, map, transparent, fog, many, manyColour, skinned, dots, lines, sprite, receive, wire, soft, plain;
    public int side, blending, blendSrc, blendDst; public bool depthWrite, depthTest; public float alphaTest; public bool offset; public float env;
  }

  // The same surface as Unity takes it: src, dst, cull and ztest are Unity's own numbers.
  public sealed class Look {
    public Shader shader; public string[] keywords; public int queue, src, dst, cull, zwrite, ztest; public float offset; public string[] texels;
    public int mask, shCull; public bool solid, raw, twice; public (string name, float v)[] more = None; static readonly (string, float)[] None = new (string, float)[0];
    // Everything a new material needs that does not change from picture to picture. Call it last: it knows better than the surface's own switches when a thing is solid.
    public void Put(Material m) { m.renderQueue = queue; foreach (var k in keywords) m.EnableKeyword(k); m.SetFloat("_Src", src); m.SetFloat("_Dst", dst); m.SetFloat("_Cull", cull); m.SetFloat("_ZWrite", zwrite); m.SetFloat("_ZTest", ztest); m.SetFloat("_Offset", offset);
      m.SetFloat("_Mask", mask); m.SetFloat("_ShCull", shCull); m.SetFloat("_Solid", solid ? 1 : 0); m.SetFloat("_Raw", raw ? 1 : 0); foreach (var (name, v) in more) m.SetFloat(name, v); }
  }

  public static class Looks {
    // Values that are one and the same for the whole game. uSeasonOn is not one of them: only Yearwood's ground and grass set it.
    public static readonly string[] Global = { "uLit", "uTime", "uGlobal", "uLight", "uPlayer", "uNoise", "uSeaFrom", "uSeaTo", "uSeaWave" };
    // What the sun's camera draws everything with. No tag: it takes whatever is there.
    public static Shader Shadow => Of("WShadow"); public const string ShadowTag = "";

    // ---------- shapes ----------
    public static int Channel(string attribute) { switch (attribute) { case "uv": case "aD": return 0; case "aSoft": case "aC": return 1; case "aDat": case "aS": return 2; default: return -1; } }
    // A blade of grass has two texels: root x y z and the way it faces, then height and colour r g b. Each value has its fixed place, whether or not the others are there.
    static readonly string[] Copied = { "aRoot", "aAH", "aCol" }; static readonly int[] Place = { 0, 3, 5 };
    public static string[] CopyOrder(string[] perCopyAttributes) => Array.FindAll(Copied, n => Array.IndexOf(perCopyAttributes, n) >= 0);
    public static int CopyTexels(string[] ordered) => ordered.Length > 0 ? 2 : 0;
    public static (int texel, int part) CopySlot(string[] ordered, int i) { int at = Place[Array.IndexOf(Copied, ordered[i])]; return (at >> 2, at & 3); }

    // ---------- surfaces ----------
    static readonly Dictionary<string, Shader> found = new Dictionary<string, Shader>(); static readonly HashSet<string> told = new HashSet<string>();
    static Shader Of(string name) { if (!found.TryGetValue(name, out var s) || s == null) { s = Shader.Find("Wisp/" + name); if (s == null) Debug.LogError("no shader " + name); found[name] = s; } return s; }
    static void Tell(in LookAt a, string key) { string what = a.type + (a.hash != 0 ? " 0x" + a.hash.ToString("x8") : "") + " " + key + (a.many ? " many" : ""); if (told.Add(what)) Debug.LogWarning("unknown look: " + what); }

    // Duskmoor's dome keeps a clock of its own under the name the whole world's clock has (Paint.Choose).
    public const uint OwnTime = 0xc268f9ca;

    public static Look For(LookAt a) {
      string type = a.type ?? "", key = a.key ?? ""; if (type.EndsWith("Material")) type = type.Substring(0, type.Length - 8); if (key.IndexOf('{') >= 0 || key.IndexOf('(') >= 0) key = ""; // three's own key is the text of a function: nothing was changed
      bool shiny = type == "MeshStandard", through = a.transparent || a.blending != 1; string file, word = null; bool raw = false; var more = new List<(string, float)>();
      if (type == "Shader") {
        switch (a.hash) {
          case 0x738f7d28: file = "WSky"; break;
          case 0xb2e8ce05: file = "WSea"; break;
          case 0x7a0e7726: file = "WWater"; break;
          case 0x26e6392f: file = "WGrass"; break;
          case 0x61623189: file = "WAir"; word = "K_BEAM"; break;
          case 0xa1dec167: file = "WAir"; word = "K_VEIL"; break;
          case 0x4e759ded: file = "WAir"; word = "K_AURORA"; break;
          case 0x9042333a: file = "WAir"; word = "K_WISP"; break;
          case 0x38832d29: file = "WAir"; word = "K_FLAME"; more.Add(("_FlameK", 1f)); more.Add(("_FlameA", 0.90f)); break;
          case 0xeedf9f55: file = "WAir"; word = "K_FLAME"; more.Add(("_FlameK", 0.62f)); more.Add(("_FlameA", 0.95f)); break;
          case 0x1365aef5: file = "WAir"; word = "K_NIGHT"; break;
          case 0xd05563cc: file = "WPoints"; more.Add(("_Spark", 1f)); break;
          case 0x64c7c5de: file = "WPoints"; more.Add(("_Spark", 2f)); break;
          case 0x0a89bf8b: file = "WLantern"; break;
          case 0x85c404b6: file = "WAir"; word = "K_RACE"; break;
          case OwnTime: file = "WAir"; word = "K_DOME"; break;
          default: Tell(a, key); file = a.dots ? "WPoints" : "WLit"; word = a.dots ? null : "PLAIN"; raw = true; break;
        } }
      else if (a.dots) file = "WPoints";
      else if (type == "MeshBasic" && a.wire) { file = "WAir"; word = "K_CAGE"; }
      else if (type == "MeshBasic" || type == "LineBasic" || type == "Sprite" || a.lines || a.sprite) { file = "WBasic"; raw = true; if (a.sprite) more.Add(("_Sprite", 1f)); }
      else if (type != "MeshLambert" && !shiny) { Tell(a, key); file = "WLit"; word = "PLAIN"; raw = true; }
      else switch (key) {
          case "cast": file = "WCast"; word = shiny ? null : "PLAIN"; if (shiny) more.Add(("_EnvK", a.env > 0 ? a.env : 0.9f)); break;
          case "casteye": file = "WEye"; break;
          case "gloom": file = "WFoe"; word = "K_GLOOM"; break;
          case "crust": file = "WFoe"; word = "K_CRUST"; break;
          case "heartgem": file = shiny ? "WShiny" : "WFoe"; word = "K_HEART"; break;
          case "lit-leaf": file = "WLit"; word = "K_LEAF"; break;
          case "": raw = true; if (shiny && !a.many) { file = "WShiny"; word = "K_PLAIN"; more.Add(("_EnvK", a.env)); } else { file = "WLit"; word = "PLAIN"; } break;
          default: file = "WLit"; word = "PLAIN"; // on Low all that is left of these is the plain light
            if (a.plain && !shiny) break;
            if (key == "lit") { if (shiny && !a.many) { file = "WShiny"; word = "K_LIT"; } else if (a.soft) word = "K_LIT"; break; } // without aSoft there is nothing for the detail to go by
            if (key == "lit-season") break;
            if (key == "lit-rock") { word = shiny ? "K_ROCKS" : "K_ROCK"; break; }
            if (key == "lit-rockT") { word = "K_ROCKT"; break; }
            if (key == "lit-hide") { file = "WFoe"; word = "K_HIDE"; break; }
            if (a.many) { Tell(a, key); break; }
            if (key == "lit-rockV") { file = "WGround"; word = "K_ROCKV"; break; }
            int g = key.IndexOf("-ground-"); string kind = g < 0 ? "" : key.Substring(g + 8), k = kind == "turf" ? "K_TURF" : kind == "sand" ? "K_SAND" : kind == "snow" ? "K_SNOW" : kind == "rock" ? "K_SLAB" : kind == "dust" ? "K_DUST" : null; if (k == null) { Tell(a, key); break; }
            file = "WGround"; word = k; break;
        }
      bool own = type == "Shader", copies = a.many && (file == "WLit" || file == "WBasic" || word == "K_HIDE"); if (a.many && !copies && file != "WGrass") Tell(a, key);
      var l = new Look { shader = Of(file) ?? Of("WLit"), keywords = word == null ? copies ? new[] { "MANY" } : new string[0] : copies ? new[] { word, "MANY" } : new[] { word }, raw = raw, more = more.ToArray(), solid = !through, mask = through ? 14 : 15, // what shows through leaves the distance in the fourth channel alone
        queue = a.transparent ? 3000 : through ? 2400 : 2000, cull = a.dots || a.wire || a.sprite || a.side == 2 ? 0 : a.side == 1 ? 1 : 2, shCull = a.side == 2 ? 0 : a.side == 1 ? 2 : 1, ztest = a.depthTest ? 4 : 8, zwrite = a.depthWrite && a.depthTest ? 1 : 0, offset = a.offset ? -2 : 0, twice = a.transparent && a.side == 2 && !own && !a.sprite && !a.lines && !a.dots };
      switch (a.blending) { case 0: l.src = 1; l.dst = 0; break; case 2: l.src = 5; l.dst = 1; break; case 3: l.src = 0; l.dst = 6; break; case 4: l.src = 0; l.dst = 3; break; case 5: l.src = Factor(a.blendSrc); l.dst = Factor(a.blendDst); break; default: l.src = through ? 5 : 1; l.dst = through ? 10 : 0; break; }
      return l; }
    // three's blend factors, 200 to 209, as Unity's.
    static int Factor(int f) { switch (f) { case 200: return 0; case 202: return 3; case 203: return 6; case 204: return 5; case 205: return 10; case 206: return 7; case 207: return 8; case 208: return 2; case 209: return 4; default: return 1; } }
  }
}
#endif

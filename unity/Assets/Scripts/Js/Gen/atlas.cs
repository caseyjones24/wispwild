// Written by unity/tools/translate from src/atlas.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_atlas {
static readonly Site[] S = new Site[1510];
static readonly Lit L0 = new Lit(N.wisp, N.cinder, N.rime, N.clock, N.tide, N.bloom, N.moon, N.dune, N.storm, N.prism, N.echo, N.cap, N.bub, N.tee, N.roll, N.ring, N.tind, N.weir, N.wool, N.trun, N.lode, N.slip, N.span, N.mum, N.gliss, N.sway, N.year, N.sun);
static readonly Lit L1 = new Lit(N.down, N.holl, N.fair, N.reed, N.wick, N.home, N.main, N.mist, N.gale, N.dusk, N.hush, N.cinder, N.cspout, N.craft, N.chollow, N.rime, N.clock, N.tide);
static readonly Lit L2 = new Lit(N.down, N.holl, N.fair, N.reed, N.wick, N.home, N.keep);
static readonly Lit L3 = new Lit(N.main, N.mist, N.gale, N.dusk, N.cinder, N.cspout, N.craft, N.chollow, N.rime, N.clock, N.tide, N.bloom, N.moon, N.dune, N.storm, N.prism, N.echo, N.cap, N.bub, N.tee, N.roll, N.ring, N.year, N.tind, N.weir, N.wool, N.trun, N.lode, N.slip, N.span, N.mum, N.gliss, N.sway);
static readonly Lit L4 = new Lit(N.spire, N.forge, N.vault, N.tower, N.grotto, N.thornkeep, N.pyramid, N.stormtower, N.kaleido, N.sporeway, N.bell, N.scalehouse, N.mill, N.gyre, N.alm, N.gran, N.wstair, N.barn, N.round, N.lstar, N.skiln, N.oak, N.spin, N.play, N.rlight);
static readonly Lit L5 = new Lit(N.home, N.main, N.mist, N.gale);
static readonly Lit L6 = new Lit(N.ember, N.gale, N.terra, N.tide);
static readonly Lit L7 = new Lit(N.k, N.t, N.n, N.of);
static readonly Lit L8 = new Lit(N.title, N.rows);
static readonly Lit L9 = new Lit(N.pos, N.done);
static readonly Lit L10 = new Lit(N.cspout, N.craft, N.chollow);
static readonly Lit L11 = new Lit(N.rime, N.clock, N.tide);
static readonly Lit L12 = new Lit(N.t, N.at, N.lv);
static readonly Lit L13 = new Lit(N.x, N.z);
static readonly Lit L14 = new Lit(N.t, N.at);
static readonly Lit L15 = new Lit(N.title, N.items);
static readonly Lit L16 = new Lit(N.title, N.done, N.items);
static readonly Lit L17 = new Lit(N.label, N.live, N.act, N.page);
static readonly Lit L18 = new Lit(N.k, N.end);
static readonly Lit L19 = new Lit(N.rows, N.more);
static readonly Lit L20 = new Lit(N.rime, N.clock, N.tide, N.bloom, N.moon, N.dune, N.storm, N.prism, N.echo, N.cap, N.bub, N.tee, N.roll, N.ring, N.year, N.tind, N.weir, N.wool, N.trun, N.lode, N.slip, N.span, N.mum, N.gliss, N.sway);
static readonly Lit L21 = new Lit(N.x0, N.z0, N.x1, N.z1, N.cell, N.W, N.H, N.ys, N.lv, N.ymin, N.ymax, N.c, N.key, N.isl);
static readonly Lit L22 = new Lit(N.x, N.z, N.kind, N.done, N.col);
static readonly Lit L23 = new Lit(N.kind, N.done, N.col);
public static Val WORLD_NAME_14;
public static Val WORLD_IDS_15;
public static Val worldOfLevel_16;
public static Val TINT_17;
public static Val ROAD_TINT_18;
public static Val LABEL_19;
public static Val TASK_20;
public static Val MAIN_21;
public static Val ISLET_22;
public static Val WISP_ON_23;
public static Val WISP_COL_24;
public static readonly Cls Atlas_26 = new Cls("Atlas");
static Arr kept1;
static Arr kept2;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; WORLD_NAME_14 = default(Val); WORLD_IDS_15 = default(Val); worldOfLevel_16 = default(Val); TINT_17 = default(Val); ROAD_TINT_18 = default(Val); LABEL_19 = default(Val); TASK_20 = default(Val); MAIN_21 = default(Val); ISLET_22 = default(Val); WISP_ON_23 = default(Val); WISP_COL_24 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_story.Init();
M_clues.Init();
M_world.Init();
M_audio.Init();
M_ui.Init();
Main();
}
static Val Main() { Val self = default(Val);
WORLD_NAME_14 = J.O(L0, "Wispwild", "Cinderglass", "Rimehollow", "Clockroot", "Tidewell", "Bloomreach", "Hollowmoon", "Dunereach", "Stormcrest", "Prismhold", "Echovale", "Capwood", "Bubblemere", "Teeterfall", "Tumbledown", "Ringwold", "Tinderfell", "Weirholm", "Woolbright", "Trundlewick", "Lodemoor", "Slipdale", "Spanfell", "Mummerfold", "Glissmere", "Swaybough", "Yearwood", "The Sun");
WORLD_IDS_15 = J.A("wisp", "cinder", "rime", "clock", "tide", "bloom", "moon", "dune", "storm", "prism", "echo", "cap", "bub", "tee", "roll", "ring", "year", "tind", "weir", "wool", "trun", "lode", "slip", "sway", "span", "mum", "gliss", "sun");
worldOfLevel_16 = M_world.worldKey_171_v;
TINT_17 = J.O(L1, J.A(168d, 206d, 96d), J.A(122d, 128d, 188d), J.A(226d, 150d, 140d), J.A(92d, 160d, 206d), J.A(226d, 176d, 84d), J.A(126d, 196d, 106d), J.A(140d, 206d, 92d), J.A(92d, 190d, 176d), J.A(184d, 216d, 138d), J.A(150d, 126d, 206d), J.A(200d, 184d, 232d), J.A(222d, 104d, 60d), J.A(230d, 132d, 64d), J.A(214d, 150d, 96d), J.A(200d, 92d, 70d), J.A(222d, 238d, 255d), J.A(204d, 162d, 96d), J.A(232d, 212d, 154d));
ROAD_TINT_18 = J.A(150d, 200d, 226d);
LABEL_19 = J.O(L2, "The Long Downs", "Hollin End", "Morrow Fair", "The Lantern Sea", "Highwick", "Lantern Rest", "Hall of Worlds");
TASK_20 = J.O(L3, "Take the flame from the tower", "Wake the last water", "Ring the great bell", "Break the dark dome", "Seal the ash vents", "Light the forges", "Ring the glass bells", "Douse the ember nests", "Light the watchfires", "Wind the clocks", "Sound the conch shrines", "Open the sunflowers", "Light the moon beacons", "Wake the sundials", "Strike the lightning rods", "Light the prism lamps", "Light the echo lamps", "Light the glowcaps", "Light the pearl lamps", "Light the brass lamps", "Ring the gongs", "Light the beacons", "Light the beacons", "Light the beacons", "Light the beacons", "Fill the folds", "Light the beacons", "Light the beacons", "Light the kilns", "Light the beacons", "Light the stage lanterns", "Light the frost lanterns", "Light the lanterns");
MAIN_21 = J.A("chim", "boats", "voice", "juniper", "lamps", "heart", "climb", "hush", "core", "give", "torches", "wheels", "top", "go");
ISLET_22 = J.O(L4, "spire", "cforge", "rvault", "ctower", "tgrotto", "bkeep", "dpyr", "stower", "pkal", "cspore", "bbell", "tscale", "rmill", "rgyre", "yalm", "tgran", "wstair", "wbarn", "tround", "lstar", "skiln", "shoak", "sspin", "mplay", "glight");
WISP_ON_23 = J.O(L5, J.A("ember"), J.A("gale"), J.A("tide"), J.A("terra"));
WISP_COL_24 = J.O(L6, "#ff9a4a", "#8fe9ff", "#b6e36a", "#6aa8ff");
Atlas_26.Setup(default(Val));
Atlas_26.ctor = (Fn)J.F2(Atlas_26_ctor).o;
Atlas_26.Method(N.goals, J.F1(Atlas_26_goals));
Atlas_26.Method(N.lamps, J.F1(Atlas_26_lamps));
Atlas_26.Method(N.next, J.F0(Atlas_26_next));
Atlas_26.Method(N.nearest, J.F1(Atlas_26_nearest));
Atlas_26.Method(N.where, J.F2(Atlas_26_where));
Atlas_26.Method(N.clueKey, J.F2(Atlas_26_clueKey));
Atlas_26.Method(N.asked, J.F2(Atlas_26_asked));
Atlas_26.Method(N.ask, J.F2(Atlas_26_ask));
Atlas_26.Method(N.tasks, J.F0(Atlas_26_tasks));
Atlas_26.Method(N.order, J.F2(Atlas_26_order));
Atlas_26.Method(N.@short, J.F2(Atlas_26_short));
Atlas_26.Method(N.near, J.F1(Atlas_26_near));
Atlas_26.Method(N.lampsDone, J.F1(Atlas_26_lampsDone));
Atlas_26.Method(N.rowsHtml, J.F1(Atlas_26_rowsHtml));
Atlas_26.Method(N.update, J.F2(Atlas_26_update));
Atlas_26.Method(N.worldsKnown, J.F0(Atlas_26_worldsKnown));
Atlas_26.Method(N.show, J.F0(Atlas_26_show));
Atlas_26.Method(N.hide, J.F0(Atlas_26_hide));
Atlas_26.Method(N.tick, J.F2(Atlas_26_tick));
Atlas_26.Method(N.land, J.F1(Atlas_26_land));
Atlas_26.Method(N.paintLand, J.F1(Atlas_26_paintLand));
Atlas_26.Method(N.draw, J.F1(Atlas_26_draw));
Atlas_26.Method(N.mark, J.F6(Atlas_26_mark));
Atlas_26.Method(N.drawSide, J.F0(Atlas_26_drawSide));
return default(Val);
}
public static Val Atlas_26_ctor(Val self, Val G_31, Val isle_32) { _ = J.Set(self, N.G, ref S[0], G_31);
_ = J.Set(self, N.ISLE, ref S[1], isle_32);
_ = J.Set(self, N.open, ref S[2], false);
_ = J.Set(self, N.lands, ref S[3], (Val)J.O0());
_ = J.Set(self, N.lastKey, ref S[4], "");
_ = J.Set(self, N.t, ref S[5], 0d);
Val tk_33 = J.M(Lib.g_document, N.createElement, ref S[6], "div");
_ = J.Set(tk_33, N.id, ref S[7], "tracker");
_ = J.M(__13("hud"), N.appendChild, ref S[8], tk_33);
_ = J.Set(self, N.tk, ref S[9], tk_33);
Val ov_34 = J.M(Lib.g_document, N.createElement, ref S[10], "div");
_ = J.Set(ov_34, N.id, ref S[11], "atlas");
_ = J.Set(ov_34, N.className, ref S[12], "hidden");
_ = J.Set(ov_34, N.innerHTML, ref S[13], "<div id=\"atlas-map\"><canvas id=\"atlas-cv\"></canvas></div><div id=\"atlas-side\"><h2 id=\"atlas-title\"></h2><div id=\"atlas-sub\"></div><div id=\"atlas-list\"></div><div id=\"atlas-key\"></div><div id=\"atlas-help\"></div></div>");
_ = J.M(J.Get(Lib.g_document, N.body, ref S[14]), N.appendChild, ref S[15], ov_34);
_ = J.Set(self, N.ov, ref S[16], ov_34);
_ = J.Set(self, N.cv, ref S[17], __13("atlas-cv"));
return default(Val);
}
public static Val Atlas_26_goals(Val self, Val level_35) { Val rows_39 = default(Val);
Val G_36 = J.Get(self, N.G, ref S[18]);
Val s_37 = J.Get(G_36, N.state, ref S[19]);
Val I_38 = J.Get(self, N.ISLE, ref S[20]);
rows_39 = J.A();
Val row_40(Val k_46, Val t_47, Val n_48, Val p3_3) { Val of_49 = J.Def(p3_3) ? p3_3 : (Val)(1d);
return J.M(rows_39, N.push, ref S[21], J.O(L7, k_46, t_47, Lib.Min(J.N(n_48), J.N(of_49)), of_49)); }
if (!J.T(level_35)) { return Val.Null;
}
if (J.T(J.M(level_35, N.startsWith, ref S[22], "road-"))) { Val to_50 = default(Val);
to_50 = J.M(level_35, N.slice, ref S[23], 5d);
Val c_51 = J.M(J.Get(G_36, N.caches, ref S[24]), N.find, ref S[25], J.F1((_4, x_52) => (Val)(J.Eq(J.Get(x_52, N.to, ref S[26]), to_50))));
_ = row_40((Val)("go"), (Val)(string.Concat("Cross to ", J.S((J.T(out Val t1, (J.T(out Val t2, (J.NN(out Val t3, J.GetK(I_38, to_50)) ? J.Get(t3, N.name, ref S[27]) : default(Val))) ? t2 : J.GetK(LABEL_19, to_50))) ? t1 : to_50)))), (Val)((((J.T((J.NN(out Val t4, J.GetK(s_37, to_50)) ? J.Get(t4, N.met, ref S[28]) : default(Val))) || J.T(J.GetK(s_37, (J.NN(out Val t5, J.GetK(I_38, to_50)) ? J.Get(t5, N.flag, ref S[29]) : default(Val))))) || J.Eq(J.Get(s_37, N.checkpoint, ref S[30]), to_50)) ? 1d : 0d)), default(Val));
if (J.T(c_51)) { _ = row_40((Val)("cache"), (Val)("Open the wayfarer's cache"), (Val)((J.T(J.GetK(J.Get(s_37, N.caches, ref S[31]), to_50)) ? 1d : 0d)), default(Val));
}
return J.O(L8, "Wind road", rows_39);
}
{ Val q_53 = (J.NN(out Val t6, J.Get(G_36, N.lands, ref S[32])) ? J.M(t6, N.goals, ref S[33], level_35) : default(Val));
if (J.T(q_53)) { return q_53;
}
}
if (J.Eq(level_35, (Val)("spire"))) { Val sp_54 = (J.T(out Val t7, J.Get(s_37, N.spire, ref S[34])) ? t7 : (Val)J.O0());
_ = row_40((Val)("torches"), (Val)("Light the three torches"), (Val)((J.T(J.Get(sp_54, N.f1, ref S[35])) ? 3d : J.Len(J.M(J.Get(J.Get(G_36, N.spire, ref S[36]), N.torches, ref S[37]), N.filter, ref S[38], J.F1((_5, c_55) => J.Get(c_55, N.lit, ref S[39])))))), 3d);
_ = row_40((Val)("climb"), (Val)("Climb the saplings"), (Val)(((J.T(J.Get(sp_54, N.f3, ref S[40])) || (J.Yn(J.Get(J.Get(G_36, N.player, ref S[46]), N.pos, ref S[47]), ref S[48]) > (J.Gn(J.Get(G_36, N.spire, ref S[49]), N.y0, ref S[50]) + 26d))) ? 1d : 0d)), default(Val));
_ = row_40((Val)("wheels"), (Val)("Turn the three pinwheels"), (Val)((J.T(J.Get(sp_54, N.f3, ref S[51])) ? 3d : J.Len(J.M(J.Get(J.Get(G_36, N.spire, ref S[52]), N.wheels, ref S[53]), N.filter, ref S[54], J.F1((_6, c_56) => J.Get(c_56, N.lit, ref S[55])))))), 3d);
_ = row_40((Val)("top"), (Val)("Clear the crown and open the chest"), (Val)((J.T(J.Get(sp_54, N.done, ref S[56])) ? 1d : 0d)), default(Val));
return J.O(L8, "The Windward Spire", rows_39);
}
Val title_41 = (J.T(out Val t8, (J.T(out Val t9, J.GetK(LABEL_19, level_35)) ? t9 : (J.NN(out Val t10, J.GetK(I_38, level_35)) ? J.Get(t10, N.name, ref S[57]) : default(Val)))) ? t8 : (J.Eq(level_35, (Val)("sun")) ? (Val)("The Sun") : level_35));
{ Arr t11 = J.It((J.T(out Val t12, J.GetK(WISP_ON_23, level_35)) ? t12 : J.A())); for (int it11 = 0; it11 < t11.n; it11++) { Val k_57 = t11.a[it11];
{ _ = row_40((Val)(("wisp:" + J.S(k_57))), (Val)(string.Concat("Befriend the ", J.S(J.Add(J.M(J.At(k_57, 0d), N.toUpperCase, ref S[58]), J.M(k_57, N.slice, ref S[59], 1d))), " wisp")), (Val)((J.T(J.M(J.Get(s_37, N.wisps, ref S[60]), N.includes, ref S[61], k_57)) ? 1d : 0d)), default(Val));
} } }
if (J.T(J.GetK(TASK_20, level_35))) { if (J.T(J.GetK(J.Get(G_36, N.showpiece, ref S[62]), level_35))) { _ = row_40((Val)("lamps"), J.GetK(TASK_20, level_35), (Val)((J.T(J.Get(J.GetK(J.Get(G_36, N.showpiece, ref S[63]), level_35), N.taken, ref S[64])) ? 1d : 0d)), default(Val));
} else { _ = row_40((Val)("lamps"), J.GetK(TASK_20, level_35), J.M(self, N.lampsDone, ref S[65], level_35), 3d);
}
}
if (J.Eq(level_35, (Val)("hush"))) { _ = row_40((Val)("climb"), (Val)("Climb to the top"), (Val)(((J.T(J.Get(s_37, N.heart3, ref S[66])) || !J.Eq(J.Get(J.Get(G_36, N.hush, ref S[67]), N.state, ref S[68]), (Val)("sleep"))) ? 1d : 0d)), default(Val));
_ = row_40((Val)("hush"), (Val)("Defeat the Hush"), (Val)((J.T(J.Get(s_37, N.heart3, ref S[69])) ? 1d : 0d)), default(Val));
} else if (J.T((J.NN(out Val t13, J.GetK(I_38, level_35)) ? J.Get(t13, N.flag, ref S[70]) : default(Val)))) { _ = row_40((Val)("heart"), (Val)("Wake the heartstone"), (Val)((J.T(J.GetK(s_37, J.Get(J.GetK(I_38, level_35), N.flag, ref S[71]))) ? 1d : 0d)), default(Val));
}

Val gd_42 = (J.NN(out Val t14, J.Get(G_36, N.guardians, ref S[72])) ? J.M(J.Get(t14, N.all, ref S[73]), N.find, ref S[74], J.F1((_7, g_58) => (Val)(J.Eq(J.Get(g_58, N.isle, ref S[75]), level_35)))) : default(Val));
if (J.T(gd_42)) { _ = row_40((Val)("guard"), (Val)(((J.T(J.GetK(s_37, J.Get(J.GetK(I_38, level_35), N.flag, ref S[76]))) || J.T(J.Get(gd_42, N.dead, ref S[77]))) ? string.Concat("Defeat ", J.S(J.Get(gd_42, N.name, ref S[78]))) : string.Concat("Or call out ", J.S(J.Get(gd_42, N.name, ref S[79]))))), (Val)((J.T(J.Get(gd_42, N.dead, ref S[80])) ? 1d : 0d)), default(Val));
}
if (((J.T(J.Get(G_36, N.story, ref S[81])) && J.T(J.GetK(s_37, (J.NN(out Val t15, J.GetK(I_38, level_35)) ? J.Get(t15, N.flag, ref S[82]) : default(Val))))) && J.T(J.GetK(M_story.PAGES_14, level_35)))) { _ = row_40((Val)("page"), (Val)("Read the page by the heartstone"), (Val)((J.T(J.GetK(J.Get(J.Get(J.Get(G_36, N.story, ref S[83]), N.S, ref S[84]), N.pages, ref S[85]), level_35)) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("dusk")) && !J.T(J.Get(J.Get(G_36, N.glim, ref S[86]), N.taken, ref S[87])))) { _ = row_40((Val)("lights"), (Val)("Lights with you"), (Val)(Lib.Min(100d, J.N(J.Get(J.Get(G_36, N.glim, ref S[88]), N.n, ref S[89])))), 100d);
}
if ((J.Eq(level_35, (Val)("mist")) && J.T(J.Get(s_37, N.heart2, ref S[90])))) { _ = row_40((Val)("go:reed"), (Val)("Find where the fish came from"), (Val)((J.T((J.NN(out Val t16, J.Get(s_37, N.reed, ref S[91])) ? J.Get(t16, N.met, ref S[92]) : default(Val))) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("gale")) && J.T(J.Get(s_37, N.heart4, ref S[93])))) { _ = row_40((Val)("go:down"), (Val)("Find out who is not answering"), (Val)((J.T((J.NN(out Val t17, J.Get(s_37, N.down, ref S[94])) ? J.Get(t17, N.met, ref S[95]) : default(Val))) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("dusk")) && J.T(J.Get(s_37, N.heart5, ref S[96])))) { _ = row_40((Val)("go:holl"), (Val)("Take the road south"), (Val)((J.T((J.NN(out Val t18, J.Get(s_37, N.holl, ref S[97])) ? J.Get(t18, N.met, ref S[98]) : default(Val))) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("hush")) && J.T(J.Get(s_37, N.heart3, ref S[99])))) { _ = row_40((Val)("go:fair"), (Val)("Follow the music"), (Val)((J.T((J.NN(out Val t19, J.Get(s_37, N.fair, ref S[100])) ? J.Get(t19, N.met, ref S[101]) : default(Val))) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("main")) && J.T(J.Get(s_37, N.heart, ref S[102])))) { _ = row_40((Val)("go:wick"), (Val)("Fly the old balloon"), (Val)((J.T((J.NN(out Val t20, J.Get(s_37, N.wick, ref S[103])) ? J.Get(t20, N.met, ref S[104]) : default(Val))) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("gale")) && J.T(J.Get(s_37, N.heart4, ref S[105])))) { _ = row_40((Val)("ray"), (Val)("Meet Loft the skyray"), (Val)((J.T(J.Get(s_37, N.ray, ref S[106])) ? 1d : 0d)), default(Val));
}
if (J.Eq(level_35, (Val)("sun"))) { Val su_59 = (J.T(out Val t21, J.Get(s_37, N.sun, ref S[107])) ? t21 : (Val)J.O0());
_ = row_40((Val)("lamps"), (Val)("Light the three sun lamps"), J.M((J.T(out Val t22, J.Get(su_59, N.lamps, ref S[108])) ? t22 : J.A()), N.reduce, ref S[109], J.F2((_8, a_60, c_61) => J.Add(a_60, c_61)), 0d), 3d);
_ = row_40((Val)("core"), (Val)("Reach the core"), (Val)((J.T(J.Get(su_59, N.done, ref S[110])) ? 1d : 0d)), default(Val));
if (J.T(J.Get(su_59, N.done, ref S[111]))) { _ = row_40((Val)("give"), (Val)("Give the light back"), (Val)(((J.T(J.Get(su_59, N.given, ref S[112])) || J.T(J.Get(s_37, N.sunEnd, ref S[113]))) ? 1d : 0d)), default(Val));
}
}
{ Arr t23 = J.It((J.T(out Val t24, (J.NN(out Val t25, J.Get(G_36, N.missions, ref S[114])) ? J.M(t25, N.rows, ref S[115], level_35) : default(Val))) ? t24 : J.A())); for (int it23 = 0; it23 < t23.n; it23++) { Val m_62 = t23.a[it23];
{ _ = row_40(J.Get(m_62, N.k, ref S[116]), J.Get(m_62, N.t, ref S[117]), J.Get(m_62, N.n, ref S[118]), J.Get(m_62, N.of, ref S[119]));
} } }
Val t26 = J.M(J.Get(G_36, N.quests, ref S[120]), N.countOn, ref S[121], level_35);
Val ba_43 = J.At(t26, 0d);
Val bb_44 = J.At(t26, 1d);
if (J.T(bb_44)) { _ = row_40((Val)("blossoms"), (Val)("Heart blossoms"), ba_43, bb_44);
}
Val sp_45 = J.M(J.Get(G_36, N.sparks, ref S[122]), N.filter, ref S[123], J.F1((_9, q_63) => (Val)(J.Eq(J.Get(q_63, N.isle, ref S[124]), level_35))));
if (J.T(J.Len(sp_45))) { _ = row_40((Val)("sparks"), (Val)("Sparklings"), (Val)(J.Len(J.M(sp_45, N.filter, ref S[125], J.F1((_10, q_64) => J.Get(q_64, N.taken, ref S[126]))))), J.Len(sp_45));
}
return J.O(L8, title_41, rows_39);
}
public static Val Atlas_26_lamps(Val self, Val id_65) { Val s_67 = default(Val);
Val I_68 = default(Val);
Val ci_69 = default(Val);
Val ex_70 = default(Val);
Val G_66 = J.Get(self, N.G, ref S[127]);
s_67 = J.Get(G_66, N.state, ref S[128]);
I_68 = J.Get(self, N.ISLE, ref S[129]);
if (J.T(J.GetK(J.Get(G_66, N.showpiece, ref S[130]), id_65))) { return J.A(J.O(L9, J.Get(J.GetK(J.Get(G_66, N.showpiece, ref S[131]), id_65), N.T, ref S[132]), J.Get(J.GetK(J.Get(G_66, N.showpiece, ref S[133]), id_65), N.taken, ref S[134])));
}
if (J.T(J.GetK(J.Get(G_66, N.lampsOf, ref S[135]), id_65))) { return J.M(J.GetK(J.Get(G_66, N.lampsOf, ref S[136]), id_65), N.map, ref S[137], J.F2((_12, b_71, i_72) => J.O(L9, J.Get(b_71, N.pos, ref S[138]), !!J.T(J.GetK(J.GetK(s_67, J.Get(J.GetK(I_68, id_65), N.lampKey, ref S[139])), i_72)))));
}
if (J.Eq(id_65, (Val)("cinder"))) { return J.M(J.Get(J.Get(G_66, N.cinder, ref S[140]), N.vents, ref S[141]), N.map, ref S[142], J.F2((_13, v_73, i_74) => J.O(L9, J.Get(v_73, N.pos, ref S[143]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.cinder, ref S[144]), N.vents, ref S[145]), i_74)))));
}
ci_69 = J.GetK(J.O(L10, J.A(J.Get(J.Get(G_66, N.cisles, ref S[146]), N.forges, ref S[147]), "forge"), J.A(J.Get(J.Get(G_66, N.cisles, ref S[148]), N.bells, ref S[149]), "bells"), J.A(J.Get(J.Get(G_66, N.cisles, ref S[150]), N.nests, ref S[151]), "nests")), id_65);
if (J.T(ci_69)) { return J.M(J.At(ci_69, 0d), N.map, ref S[152], J.F2((_14, f_75, i_76) => J.O(L9, J.Get(f_75, N.pos, ref S[153]), !!J.T(J.GetK(J.GetK(J.Get(s_67, N.cisles, ref S[154]), J.At(ci_69, 1d)), i_76)))));
}
ex_70 = J.GetK(J.O(L11, J.A(J.Get(J.Get(G_66, N.rime, ref S[155]), N.fires, ref S[156]), "fires"), J.A(J.Get(J.Get(G_66, N.clock, ref S[157]), N.clocks, ref S[158]), "clocks"), J.A(J.Get(J.Get(G_66, N.tide, ref S[159]), N.shrines, ref S[160]), "shrines")), id_65);
if (J.Eq(id_65, (Val)("bub"))) { return J.M(J.Get(J.Get(G_66, N.bub, ref S[161]), N.lamps, ref S[162]), N.map, ref S[163], J.F1((_15, l_77) => J.O(L9, J.Get(l_77, N.pos, ref S[164]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.bub, ref S[165]), N.lamps, ref S[166]), J.Get(l_77, N.pearl, ref S[167]))))));
}
if (J.Eq(id_65, (Val)("tee"))) { return J.M(J.Get(J.Get(G_66, N.tee, ref S[168]), N.lamps, ref S[169]), N.map, ref S[170], J.F1((_16, l_78) => J.O(L9, J.Get(l_78, N.pos, ref S[171]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.tee, ref S[172]), N.lamps, ref S[173]), J.Get(l_78, N.i, ref S[174]))))));
}
if (J.Eq(id_65, (Val)("roll"))) { return J.M(J.Get(J.Get(G_66, N.roll, ref S[175]), N.gongs, ref S[176]), N.map, ref S[177], J.F1((_17, g_79) => J.O(L9, J.Get(g_79, N.pos, ref S[178]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.roll, ref S[179]), N.gongs, ref S[180]), J.Get(g_79, N.i, ref S[181]))))));
}
if (J.Eq(id_65, (Val)("ring"))) { return J.M(J.Get(J.Get(G_66, N.ring, ref S[182]), N.lamps, ref S[183]), N.map, ref S[184], J.F1((_18, l_80) => J.O(L9, J.Get(l_80, N.pos, ref S[185]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.ring, ref S[186]), N.lamps, ref S[187]), J.Get(l_80, N.i, ref S[188]))))));
}
if (J.Eq(id_65, (Val)("year"))) { return J.M(J.Get(J.Get(G_66, N.year, ref S[189]), N.lamps, ref S[190]), N.map, ref S[191], J.F1((_19, l_81) => J.O(L9, J.Get(l_81, N.pos, ref S[192]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.year, ref S[193]), N.lamps, ref S[194]), J.Get(l_81, N.i, ref S[195]))))));
}
if (J.Eq(id_65, (Val)("tind"))) { return J.M(J.Get(J.Get(G_66, N.tind, ref S[196]), N.lamps, ref S[197]), N.map, ref S[198], J.F1((_20, l_82) => J.O(L9, J.Get(l_82, N.pos, ref S[199]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.tind, ref S[200]), N.lamps, ref S[201]), J.Get(l_82, N.i, ref S[202]))))));
}
if (J.Eq(id_65, (Val)("weir"))) { return J.M(J.Get(J.Get(G_66, N.weir, ref S[203]), N.lamps, ref S[204]), N.map, ref S[205], J.F1((_21, l_83) => J.O(L9, J.Get(l_83, N.pos, ref S[206]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.weir, ref S[207]), N.lamps, ref S[208]), J.Get(l_83, N.i, ref S[209]))))));
}
if (J.Eq(id_65, (Val)("trun"))) { return J.M(J.Get(J.Get(G_66, N.trun, ref S[210]), N.lamps, ref S[211]), N.map, ref S[212], J.F1((_22, l_84) => J.O(L9, J.Get(l_84, N.pos, ref S[213]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.trun, ref S[214]), N.lamps, ref S[215]), J.Get(l_84, N.i, ref S[216]))))));
}
if (J.Eq(id_65, (Val)("lode"))) { return J.M(J.Get(J.Get(G_66, N.lode, ref S[217]), N.lamps, ref S[218]), N.map, ref S[219], J.F1((_23, l_85) => J.O(L9, J.Get(l_85, N.pos, ref S[220]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.lode, ref S[221]), N.lamps, ref S[222]), J.Get(l_85, N.i, ref S[223]))))));
}
if (J.Eq(id_65, (Val)("slip"))) { return J.M(J.Get(J.Get(G_66, N.slip, ref S[224]), N.lamps, ref S[225]), N.map, ref S[226], J.F1((_24, l_86) => J.O(L9, J.Get(l_86, N.pos, ref S[227]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.slip, ref S[228]), N.lamps, ref S[229]), J.Get(l_86, N.i, ref S[230]))))));
}
if (J.Eq(id_65, (Val)("span"))) { return J.M(J.Get(J.Get(G_66, N.span, ref S[231]), N.lamps, ref S[232]), N.map, ref S[233], J.F1((_25, l_87) => J.O(L9, J.Get(l_87, N.pos, ref S[234]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.span, ref S[235]), N.lamps, ref S[236]), J.Get(l_87, N.i, ref S[237]))))));
}
if (J.Eq(id_65, (Val)("mum"))) { return J.M(J.Get(J.Get(G_66, N.mum, ref S[238]), N.lamps, ref S[239]), N.map, ref S[240], J.F1((_26, l_88) => J.O(L9, J.Get(l_88, N.pos, ref S[241]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.mum, ref S[242]), N.lamps, ref S[243]), J.Get(l_88, N.i, ref S[244]))))));
}
if (J.Eq(id_65, (Val)("gliss"))) { return J.M(J.Get(J.Get(G_66, N.gliss, ref S[245]), N.lamps, ref S[246]), N.map, ref S[247], J.F1((_27, l_89) => J.O(L9, J.Get(l_89, N.pos, ref S[248]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.gliss, ref S[249]), N.lamps, ref S[250]), J.Get(l_89, N.i, ref S[251]))))));
}
if (J.Eq(id_65, (Val)("sway"))) { return J.M(J.Get(J.Get(G_66, N.sway, ref S[252]), N.lamps, ref S[253]), N.map, ref S[254], J.F1((_28, l_90) => J.O(L9, J.Get(l_90, N.pos, ref S[255]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.sway, ref S[256]), N.lamps, ref S[257]), J.Get(l_90, N.i, ref S[258]))))));
}
if (J.Eq(id_65, (Val)("wool"))) { return J.M(J.Get(J.Get(G_66, N.wool, ref S[259]), N.lamps, ref S[260]), N.map, ref S[261], J.F1((_29, l_91) => J.O(L9, J.Get(l_91, N.pos, ref S[262]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.wool, ref S[263]), N.lamps, ref S[264]), J.Get(l_91, N.i, ref S[265]))))));
}
if (J.Eq(id_65, (Val)("cap"))) { return J.M(J.Get(J.Get(G_66, N.cap, ref S[266]), N.lamps, ref S[267]), N.map, ref S[268], J.F1((_30, l_92) => J.O(L9, J.Get(l_92, N.pos, ref S[269]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.cap, ref S[270]), N.lamps, ref S[271]), J.Get(l_92, N.i, ref S[272]))))));
}
if (J.Eq(id_65, (Val)("echo"))) { return J.M(J.Get(J.Get(G_66, N.echo, ref S[273]), N.lamps, ref S[274]), N.map, ref S[275], J.F1((_31, l_93) => J.O(L9, J.Get(l_93, N.pos, ref S[276]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.echo, ref S[277]), N.lamps, ref S[278]), J.Get(l_93, N.i, ref S[279]))))));
}
if (J.Eq(id_65, (Val)("prism"))) { return J.M(J.Get(J.Get(G_66, N.prism, ref S[280]), N.lamps, ref S[281]), N.map, ref S[282], J.F1((_32, l_94) => J.O(L9, J.Get(l_94, N.pos, ref S[283]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.prism, ref S[284]), N.lamps, ref S[285]), J.Get(l_94, N.i, ref S[286]))))));
}
if (J.Eq(id_65, (Val)("storm"))) { return J.M(J.Get(J.Get(G_66, N.storm, ref S[287]), N.rods, ref S[288]), N.map, ref S[289], J.F1((_33, r_95) => J.O(L9, J.Get(r_95, N.pos, ref S[290]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.storm, ref S[291]), N.rods, ref S[292]), J.Get(r_95, N.i, ref S[293]))))));
}
if (J.Eq(id_65, (Val)("dune"))) { return J.M(J.Get(J.Get(G_66, N.dune, ref S[294]), N.dials, ref S[295]), N.map, ref S[296], J.F1((_34, d_96) => J.O(L9, J.Get(d_96, N.pos, ref S[297]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.dune, ref S[298]), N.dials, ref S[299]), J.Get(d_96, N.i, ref S[300]))))));
}
if (J.Eq(id_65, (Val)("moon"))) { return J.M(J.Get(J.Get(G_66, N.moon, ref S[301]), N.bridges, ref S[302]), N.map, ref S[303], J.F1((_35, b_97) => J.O(L9, J.Get(J.Get(b_97, N.beacon, ref S[304]), N.pos, ref S[305]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.moon, ref S[306]), N.beacons, ref S[307]), J.Get(b_97, N.k, ref S[308]))))));
}
if (J.Eq(id_65, (Val)("bloom"))) { return J.M(J.Get(J.Get(G_66, N.bloom, ref S[309]), N.mesas, ref S[310]), N.map, ref S[311], J.F1((_36, m_98) => J.O(L9, J.Get(m_98, N.c, ref S[312]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.bloom, ref S[313]), N.flowers, ref S[314]), J.Get(m_98, N.k, ref S[315]))))));
}
return (J.T(ex_70) ? J.M(J.At(ex_70, 0d), N.map, ref S[316], J.F2((_37, f_99, i_100) => J.O(L9, J.Get(f_99, N.pos, ref S[317]), !!J.T(J.GetK(J.GetK(J.GetK(s_67, id_65), J.At(ex_70, 1d)), i_100))))) : J.A());
}
public static Val Atlas_26_next(Val self) { Val G_101 = default(Val);
Val s_102 = default(Val);
Val I_103 = default(Val);
Val lv_104 = default(Val);
Val pl_105 = default(Val);
Val M_110 = default(Val);
G_101 = J.Get(self, N.G, ref S[318]);
s_102 = J.Get(G_101, N.state, ref S[319]);
I_103 = J.Get(self, N.ISLE, ref S[320]);
lv_104 = J.Get(G_101, N.level, ref S[321]);
pl_105 = J.Get(J.Get(G_101, N.player, ref S[322]), N.pos, ref S[323]);
Val W_106 = (J.T(out Val t27, J.Get(s_102, N.wonders, ref S[324])) ? t27 : (Val)J.O0());
{ Val q_113 = (J.NN(out Val t28, J.Get(G_101, N.lands, ref S[325])) ? J.M(t28, N.next, ref S[326], lv_104) : default(Val));
if (J.T(q_113)) { return q_113;
}
}
Val near_107(Val list_114) => (J.NN(out Val t29, J.At(J.M(J.M(list_114, N.filter, ref S[327], J.F1((_40, q_115) => (Val)(!J.T(J.Get(q_115, N.done, ref S[328]))))), N.sort, ref S[329], J.F2((_41, a_116, b_117) => (Val)((Lib.Hypot((J.Xn(J.Get(a_116, N.pos, ref S[330]), ref S[331]) - J.Xn(pl_105, ref S[332])), (J.Zn(J.Get(a_116, N.pos, ref S[333]), ref S[334]) - J.Zn(pl_105, ref S[335]))) - Lib.Hypot((J.Xn(J.Get(b_117, N.pos, ref S[336]), ref S[337]) - J.Xn(pl_105, ref S[338])), (J.Zn(J.Get(b_117, N.pos, ref S[339]), ref S[340]) - J.Zn(pl_105, ref S[341]))))))), 0d)) ? J.Get(t29, N.pos, ref S[342]) : default(Val));
Val isle_108(Val id_118, string how_119, Val at_120) { if (!J.Eq(lv_104, id_118)) { return J.O(L12, how_119, at_120, "go");
}
Val one_121 = J.GetK(J.Get(G_101, N.showpiece, ref S[343]), id_118);
if ((J.T(one_121) && !J.T(J.Get(J.GetK(J.Get(G_101, N.heartOf, ref S[344]), id_118), N.ready, ref S[345])))) { return (J.T(J.Get(one_121, N.taken, ref S[346])) ? J.O(L12, (J.T(out Val t30, J.Get(one_121, N.after, ref S[347])) ? t30 : (Val)("Jump")), Val.Null, id_118) : J.O(L12, J.GetK(TASK_20, id_118), J.Get(one_121, N.T, ref S[348]), id_118));
}
Val ls_122 = J.M(self, N.lamps, ref S[349], id_118);
double n_123 = J.Len(J.M(ls_122, N.filter, ref S[350], J.F1((_43, q_124) => J.Get(q_124, N.done, ref S[351]))));
if (((n_123 < 3d) && !J.T(J.Get(J.GetK(J.Get(G_101, N.heartOf, ref S[352]), id_118), N.ready, ref S[353])))) { return J.O(L12, string.Concat(J.S(J.GetK(TASK_20, id_118)), " &nbsp;", J.S(n_123), " / 3"), near_107(ls_122), id_118);
}
return J.O(L12, "Wake the heartstone", J.Get(J.GetK(J.Get(G_101, N.heartOf, ref S[354]), id_118), N.pos, ref S[355]), id_118);
}
Val ferry_109 = J.O(L13, J.X(J.Get(G_101, N.ferryStone, ref S[356]), ref S[357]), J.Z(J.Get(G_101, N.ferryStone, ref S[358]), ref S[359]));
M_110 = J.Get(G_101, N.missions, ref S[360]);
Val tail_111() { Val ids_125 = J.M(Lib.Object_keys(I_103), N.filter, ref S[361], J.F1((_45, id_129) => (J.NN(out Val t31, M_110) ? J.M(J.M(t31, N.rows, ref S[362], id_129), N.some, ref S[363], J.F1((_46, r_130) => (Val)(J.Lt(J.Get(r_130, N.n, ref S[366]), J.Get(r_130, N.of, ref S[367]))))) : default(Val))));
Val mi_126 = (J.T(J.M(ids_125, N.includes, ref S[368], lv_104)) ? lv_104 : J.At(ids_125, 0d));
if (J.T(mi_126)) { return J.O(L12, string.Concat(new string[] { "Sun shards wait on ", J.S(J.Get(J.GetK(I_103, mi_126), N.name, ref S[369])), " &nbsp;", J.S(J.M(M_110, N.count, ref S[370])), " / ", J.S((J.T(J.Get(s_102, N.sunEnd, ref S[371])) ? J.M(M_110, N.total, ref S[372]) : J.Get(M_110, N.gate, ref S[373]))) }), Val.Null, mi_126);
}
Val gd_127 = J.M(J.Get(J.Get(G_101, N.guardians, ref S[374]), N.all, ref S[375]), N.find, ref S[376], J.F1((_47, g_131) => (Val)(!J.T(J.Get(g_131, N.dead, ref S[377])))));
if (J.T(gd_127)) { return J.O(L14, string.Concat(J.S(J.Add(J.M(J.At(J.Get(gd_127, N.name, ref S[378]), 0d), N.toUpperCase, ref S[379]), J.M(J.Get(gd_127, N.name, ref S[380]), N.slice, ref S[381], 1d))), " still waits on ", J.S(J.Get(J.GetK(I_103, J.Get(gd_127, N.isle, ref S[382])), N.name, ref S[383]))), (J.Eq(lv_104, J.Get(gd_127, N.isle, ref S[384])) ? J.Get(gd_127, N.home, ref S[385]) : Val.Null));
}
double left_128 = (J.Len(J.Get(J.Get(G_101, N.quests, ref S[386]), N.all, ref S[387])) - J.N(J.M(J.Get(G_101, N.quests, ref S[388]), N.count, ref S[389])));
if (J.T(left_128)) { return J.O(L14, string.Concat(J.S(left_128), " heart blossoms still sleep"), Val.Null);
}
return Val.Null;
}
if (!J.T(J.Len(J.Get(s_102, N.wisps, ref S[390])))) { return J.O(L14, "Something is glowing near Sable's tent", J.Get(J.Get(J.Get(J.Get(G_101, N.wisps, ref S[391]), N.ember, ref S[392]), N.obj, ref S[393]), N.position, ref S[394]));
}
if (!J.T(J.Get(s_102, N.heart, ref S[395]))) { { Arr t32 = J.It(J.Get(WISP_ON_23, N.main, ref S[396])); for (int it32 = 0; it32 < t32.n; it32++) { Val k_132 = t32.a[it32];
{ if ((!J.T(J.M(J.Get(s_102, N.wisps, ref S[397]), N.includes, ref S[398], k_132)) && J.Eq(lv_104, (Val)("main")))) { return J.O(L14, "A Gale wisp is hiding on Emberfall's hill", J.Get(J.Get(J.GetK(J.Get(G_101, N.wisps, ref S[399]), k_132), N.obj, ref S[400]), N.position, ref S[401]));
}
} } }
return isle_108((Val)("main"), "Cross the bridge to Emberfall", J.Get(J.Get(J.Get(G_101, N.heartOf, ref S[402]), N.main, ref S[403]), N.pos, ref S[404]));
}
if (!J.T(J.Get(s_102, N.lighthouse, ref S[405]))) { return J.O(L14, ((J.N(J.Get(s_102, N.motes, ref S[407])) >= 25d) ? "Bring your motes to Sable" : string.Concat("Gather motes for Sable's lantern &nbsp;", J.S(J.Get(s_102, N.motes, ref S[408])), " / 25")), J.Get(J.Get(G_101, N.keeper, ref S[409]), N.pos, ref S[410]));
}
if (!J.T(J.M(J.Get(s_102, N.wisps, ref S[411]), N.includes, ref S[412], "tide"))) { return (J.Eq(lv_104, (Val)("mist")) ? J.O(L14, "A Tide wisp is waiting on Mistmere", J.Get(J.Get(J.Get(J.Get(G_101, N.wisps, ref S[413]), N.tide, ref S[414]), N.obj, ref S[415]), N.position, ref S[416])) : J.O(L14, "Ride the ferry stone to Mistmere", ferry_109));
}
if ((J.Eq(lv_104, (Val)("gale")) && !J.T(J.M(J.Get(s_102, N.wisps, ref S[417]), N.includes, ref S[418], "terra")))) { return J.O(L14, "A Terra wisp is hiding on Galecrest", J.Get(J.Get(J.Get(J.Get(G_101, N.wisps, ref S[419]), N.terra, ref S[420]), N.obj, ref S[421]), N.position, ref S[422]));
}
{ Arr t33 = (kept1 ??= J.It(J.A("mist", "gale", "dusk"))); for (int it33 = 0; it33 < t33.n; it33++) { Val id_133 = t33.a[it33];
{ if (!J.T(J.GetK(s_102, J.Get(J.GetK(I_103, id_133), N.flag, ref S[423])))) { return isle_108(id_133, string.Concat("Ride the ferry stone to ", J.S(J.Get(J.GetK(I_103, id_133), N.name, ref S[424]))), ferry_109);
}
} } }
if (!J.T(J.Get(s_102, N.heart3, ref S[425]))) { return (J.Eq(lv_104, (Val)("hush")) ? J.O(L14, "Climb Hushpeak and face the Hush", J.Get(J.Get(G_101, N.heart3, ref S[426]), N.pos, ref S[427])) : J.O(L14, "Ride the ferry stone to Hushpeak", ferry_109));
}
if (J.T(J.Get(s_102, N.sunEnd, ref S[428]))) { return tail_111();
}
if ((J.Gn(J.Get(J.Get(G_101, N.story, ref S[429]), N.S, ref S[430]), N.told, ref S[431]) == 0d)) { return J.M(J.Get(G_101, N.story, ref S[432]), N.next, ref S[433]);
}
if (!J.T(J.Get(W_106, N.cinder, ref S[434]))) { Val st_134 = J.Get(J.Get(G_101, N.wonders, ref S[435]), N.stones, ref S[436]);
double n_135 = J.Len(J.M(st_134, N.filter, ref S[437], J.F1((_48, q_136) => J.Get(q_136, N.lit, ref S[438]))));
if ((n_135 < 5d)) { return J.O(L14, string.Concat("Duskmoor's star stones are dark &nbsp;", J.S(n_135), " / 5"), near_107(J.M(st_134, N.map, ref S[439], J.F1((_49, q_137) => J.O(L9, J.Get(q_137, N.pos, ref S[440]), J.Get(q_137, N.lit, ref S[441]))))));
}
return J.O(L14, "Look through the old telescope on Duskmoor", J.Get(J.Get(G_101, N.wonders, ref S[442]), N.door, ref S[443]));
}
if (!J.T(J.Get(s_102, N.ship, ref S[444]))) { return J.O(L14, "Tell Sable what the telescope showed", J.Get(J.Get(G_101, N.keeper, ref S[445]), N.pos, ref S[446]));
}
Val sail_112(Val w_138) => J.O(L14, string.Concat("Sail the sky-ship to ", J.S(w_138)), (J.T(J.Get(J.Get(J.Get(G_101, N.voyage, ref S[447]), N.ship, ref S[448]), N.visible, ref S[449])) ? J.Get(J.Get(J.Get(G_101, N.voyage, ref S[450]), N.ship, ref S[451]), N.position, ref S[452]) : Val.Null));
if ((!J.Eq(J.C(worldOfLevel_16, lv_104), (Val)("cinder")) && !J.T(J.Get(s_102, N.heart6, ref S[453])))) { return sail_112((Val)("Cinderglass"));
}
if (!J.T(J.Get(s_102, N.heart6, ref S[454]))) { return isle_108((Val)("cinder"), "Return to the Cinderglass hub", J.Get(J.Get(J.Get(G_101, N.heartOf, ref S[455]), N.cinder, ref S[456]), N.pos, ref S[457]));
}
{ Arr t34 = J.It(M_world.CINDER_ISLES_34); for (int it34 = 0; it34 < t34.n; it34++) { Val id_139 = t34.a[it34];
{ if ((!J.Eq(id_139, (Val)("cinder")) && !J.T(J.GetK(s_102, J.Get(J.GetK(I_103, id_139), N.flag, ref S[458]))))) { return (!J.Eq(J.C(worldOfLevel_16, lv_104), (Val)("cinder")) ? sail_112((Val)("Cinderglass")) : isle_108(id_139, string.Concat("Follow the heat road to ", J.S(J.Get(J.GetK(I_103, id_139), N.name, ref S[459]))), J.Get(J.GetK(J.Get(G_101, N.heartOf, ref S[460]), id_139), N.pos, ref S[461])));
}
} } }
if ((J.T(J.M(M_world.SOLO_64, N.includes, ref S[462], lv_104)) && !J.T(J.GetK(s_102, J.Get(J.GetK(I_103, lv_104), N.flag, ref S[463]))))) { return isle_108(lv_104, "", Val.Null);
}
if ((J.Gn(J.Get(J.Get(G_101, N.story, ref S[467]), N.S, ref S[468]), N.told, ref S[469]) < 2d)) { { Arr t35 = (kept2 ??= J.It(J.A("rime", "clock", "tide"))); for (int it35 = 0; it35 < t35.n; it35++) { Val id_140 = t35.a[it35];
{ if (!J.T(J.GetK(s_102, J.Get(J.GetK(I_103, id_140), N.flag, ref S[470])))) { return sail_112(J.Get(J.GetK(I_103, id_140), N.name, ref S[471]));
}
} } }
}
{ Val q_141 = J.M(J.Get(G_101, N.story, ref S[472]), N.next, ref S[473]);
if (J.T(q_141)) { return q_141;
}
}
if (J.Eq(lv_104, (Val)("sun"))) { return (J.T((J.NN(out Val t36, J.Get(s_102, N.sun, ref S[474])) ? J.Get(t36, N.done, ref S[475]) : default(Val))) ? J.O(L14, "Give the light back", J.Get(J.Get(J.Get(G_101, N.sun, ref S[476]), N.heart, ref S[477]), N.pos, ref S[478])) : Val.Null);
}
if (((J.T(M_110) && J.Ge(J.M(M_110, N.count, ref S[481]), J.Get(M_110, N.gate, ref S[482]))) || J.T(J.Get(s_102, N.sunOpen, ref S[483])))) { return J.O(L14, "Sail into the sun", (J.T(J.Get(J.Get(J.Get(G_101, N.voyage, ref S[484]), N.ship, ref S[485]), N.visible, ref S[486])) ? J.Get(J.Get(J.Get(G_101, N.voyage, ref S[487]), N.ship, ref S[488]), N.position, ref S[489]) : Val.Null));
}
return tail_111();
}
public static Val Atlas_26_nearest(Val self, Val list_142) { Val p_143 = J.Get(J.Get(J.Get(self, N.G, ref S[490]), N.player, ref S[491]), N.pos, ref S[492]);
Val b_144 = Val.Null;
double bd_145 = 1000000000d;
{ Arr t37 = J.It((J.T(out Val t38, list_142) ? t38 : J.A())); for (int it37 = 0; it37 < t37.n; it37++) { Val q_146 = t37.a[it37];
{ Val a_147 = (J.T(out Val t39, J.Get(q_146, N.pos, ref S[493])) ? t39 : J.Get(q_146, N.p, ref S[494]));
if (!J.T(a_147)) { continue;
}
double d_148 = Lib.Hypot((J.Xn(a_147, ref S[495]) - J.Xn(p_143, ref S[496])), (J.Zn(a_147, ref S[497]) - J.Zn(p_143, ref S[498])));
if ((d_148 < bd_145)) { _ = (bd_145 = d_148);
_ = (b_144 = q_146);
}
} } }
return b_144;
}
public static Val Atlas_26_where(Val self, Val level_149, Val k_150) { Val G_151 = J.Get(self, N.G, ref S[499]);
Val M_152 = J.Get(G_151, N.missions, ref S[500]);
Val spot_153(Val q_156) => (J.T(q_156) ? (J.T(out Val t40, (J.T(out Val t41, J.Get(q_156, N.pos, ref S[501])) ? t41 : J.Get(q_156, N.p, ref S[502]))) ? t40 : Val.Null) : Val.Null);
Val isl_154(Val id_157) { Val i_158 = J.M(M_world.ISLANDS_127, N.find, ref S[503], J.F1((_55, q_159) => (Val)(J.Eq(J.Get(q_159, N.id, ref S[504]), id_157))));
return (J.T(i_158) ? J.O(L13, J.Get(i_158, N.cx, ref S[505]), J.Get(i_158, N.cz, ref S[506])) : Val.Null);
}
if (!J.T(k_150)) { return Val.Null;
}
if (J.T(J.M(k_150, N.startsWith, ref S[507], "wisp:"))) { return J.Get(J.Get(J.GetK(J.Get(G_151, N.wisps, ref S[508]), J.M(k_150, N.slice, ref S[509], 5d)), N.obj, ref S[510]), N.position, ref S[511]);
}
if (J.Eq(k_150, (Val)("go:wick"))) { return J.Get(J.Get(J.Get(J.Get(G_151, N.lands, ref S[512]), N.wick, ref S[513]), N.balloon, ref S[514]), N.pos, ref S[515]);
}
if (J.T(J.M(k_150, N.startsWith, ref S[516], "go:"))) { Val r_160 = J.M(M_world.ROADS_128, N.find, ref S[517], J.F1((_56, q_161) => (Val)(J.Eq(J.Get(q_161, N.to, ref S[518]), J.M(k_150, N.slice, ref S[519], 3d)))));
return (J.T(r_160) ? J.O(L13, J.Get(J.At(J.Get(r_160, N.islets, ref S[520]), 0d), N.cx, ref S[521]), J.Get(J.At(J.Get(r_160, N.islets, ref S[522]), 0d), N.cz, ref S[523])) : Val.Null);
}
if (J.T(J.M(k_150, N.startsWith, ref S[524], "folk-"))) { return spot_153(J.GetK(J.Get(J.Get(G_151, N.folk, ref S[525]), N.people, ref S[526]), J.M(k_150, N.slice, ref S[527], 5d)));
}
if (J.Eq(k_150, (Val)("blossoms"))) { return spot_153(J.M(self, N.nearest, ref S[528], J.M(J.Get(J.Get(G_151, N.quests, ref S[529]), N.all, ref S[530]), N.filter, ref S[531], J.F1((_57, q_162) => (Val)((J.Eq(J.Get(q_162, N.isle, ref S[532]), level_149) && !J.T(J.Get(q_162, N.taken, ref S[533]))))))));
}
if (J.Eq(k_150, (Val)("sparks"))) { return spot_153(J.M(self, N.nearest, ref S[534], J.M(J.Get(G_151, N.sparks, ref S[535]), N.filter, ref S[536], J.F1((_58, q_163) => (Val)((J.Eq(J.Get(q_163, N.isle, ref S[537]), level_149) && !J.T(J.Get(q_163, N.taken, ref S[538]))))))));
}
if (J.Eq(k_150, (Val)("tokens"))) { return spot_153(J.M(self, N.nearest, ref S[539], J.M((J.T(out Val t44, J.GetK(J.Get(M_152, N.tokens, ref S[540]), level_149)) ? t44 : J.A()), N.filter, ref S[541], J.F1((_59, q_164) => (Val)(!J.T(J.Get(q_164, N.got, ref S[542])))))));
}
if (J.Eq(k_150, (Val)("stones"))) { return spot_153(J.M(self, N.nearest, ref S[543], J.M((J.T(out Val t45, J.GetK(J.Get(M_152, N.stones, ref S[544]), level_149)) ? t45 : J.A()), N.filter, ref S[545], J.F1((_60, q_165) => (Val)(!J.T(J.Get(q_165, N.broken, ref S[546])))))));
}
if (J.Eq(k_150, (Val)("chief"))) { return (J.T(out Val t46, J.GetK(J.Get(M_152, N.chiefAt, ref S[547]), level_149)) ? t46 : Val.Null);
}
if (J.Eq(k_150, (Val)("sky"))) { Val r_166 = (J.NN(out Val t47, J.GetK(J.Get(M_152, N.sky, ref S[548]), level_149)) ? J.At(J.Get(t47, N.rings, ref S[549]), 0d) : default(Val));
return (J.T(r_166) ? (J.T(out Val t48, (J.T(out Val t49, J.Get(r_166, N.p, ref S[550])) ? t49 : J.Get(r_166, N.pos, ref S[551]))) ? t48 : Val.Null) : Val.Null);
}
if (J.Eq(k_150, (Val)("thief"))) { return (J.T(J.Get(M_152, N.thief, ref S[552])) ? J.Get(J.Get(M_152, N.thief, ref S[553]), N.pos, ref S[554]) : Val.Null);
}
if (J.Eq(k_150, (Val)("well"))) { return (J.T(out Val t50, (J.NN(out Val t51, J.Get(G_151, N.well, ref S[555])) ? J.Get(t51, N.entry, ref S[556]) : default(Val))) ? t50 : J.Get(J.Get(G_151, N.moon, ref S[557]), N.C, ref S[558]));
}
if (J.Eq(k_150, (Val)("ray"))) { return (J.T(out Val t52, J.Get(J.Get(G_151, N.ray, ref S[559]), N.pos, ref S[560])) ? t52 : Val.Null);
}
if (J.Eq(k_150, (Val)("lamps"))) { return (J.Eq(level_149, (Val)("sun")) ? J.Get(J.Get(J.Get(G_151, N.sun, ref S[561]), N.heart, ref S[562]), N.pos, ref S[563]) : spot_153(J.M(self, N.nearest, ref S[564], J.M(J.M(self, N.lamps, ref S[565], level_149), N.filter, ref S[566], J.F1((_61, q_167) => (Val)(!J.T(J.Get(q_167, N.done, ref S[567]))))))));
}
if ((J.Eq(k_150, (Val)("core")) || J.Eq(k_150, (Val)("give")))) { return J.Get(J.Get(J.Get(G_151, N.sun, ref S[568]), N.heart, ref S[569]), N.pos, ref S[570]);
}
if (J.Eq(level_149, (Val)("spire"))) { return isl_154((Val)("spire"));
}
if ((J.Eq(k_150, (Val)("heart")) || J.Eq(k_150, (Val)("page")))) { return (J.T(out Val t53, (J.NN(out Val t54, J.GetK(J.Get(G_151, N.heartOf, ref S[571]), level_149)) ? J.Get(t54, N.pos, ref S[572]) : default(Val))) ? t53 : Val.Null);
}
if ((J.Eq(k_150, (Val)("hush")) || (J.Eq(k_150, (Val)("climb")) && J.Eq(level_149, (Val)("hush"))))) { return J.Get(J.Get(G_151, N.heart3, ref S[573]), N.pos, ref S[574]);
}
if (J.Eq(k_150, (Val)("guard"))) { return (J.T(out Val t55, (J.NN(out Val t56, J.M(J.Get(J.Get(G_151, N.guardians, ref S[575]), N.all, ref S[576]), N.find, ref S[577], J.F1((_62, q_168) => (Val)(J.Eq(J.Get(q_168, N.isle, ref S[578]), level_149))))) ? J.Get(t56, N.home, ref S[579]) : default(Val))) ? t55 : Val.Null);
}
if (J.T(J.GetK(ISLET_22, k_150))) { return isl_154(J.GetK(ISLET_22, k_150));
}
Val L_155 = J.Get(G_151, N.lands, ref S[580]);
if (J.Eq(level_149, (Val)("wick"))) { Val w_169 = J.Get(L_155, N.wick, ref S[581]);
return (J.Eq(k_150, (Val)("pig")) ? J.Get(J.Get(w_169, N.pig, ref S[582]), N.pos, ref S[583]) : (J.Eq(k_150, (Val)("flour")) ? J.Get(J.At(J.Get(J.Get(w_169, N.balloon, ref S[584]), N.moor, ref S[585]), 2d), N.pos, ref S[586]) : (J.Eq(k_150, (Val)("seek")) ? J.Get(J.Get(J.Get(w_169, N.a, ref S[587]), N.fitch, ref S[588]), N.pos, ref S[589]) : (J.Eq(k_150, (Val)("derby")) ? J.Get(J.Get(J.Get(w_169, N.a, ref S[590]), N.gus, ref S[591]), N.pos, ref S[592]) : (J.Eq(k_150, (Val)("night")) ? J.Get(w_169, N.bellAt, ref S[593]) : spot_153(J.M(self, N.nearest, ref S[594], J.M(J.Get(w_169, N.homes, ref S[595]), N.filter, ref S[596], J.F1((_63, q_170) => (Val)(!J.T(J.Get(J.Get(q_170, N.lamp, ref S[597]), N.lit, ref S[598]))))))))))));
}
if (J.Eq(level_149, (Val)("reed"))) { Val w_171 = J.Get(L_155, N.reed, ref S[599]);
return (J.Eq(k_150, (Val)("boats")) ? spot_153(J.M(self, N.nearest, ref S[600], J.M(J.Get(w_171, N.lost, ref S[601]), N.filter, ref S[602], J.F1((_64, q_172) => (Val)(J.Eq(J.Get(q_172, N.state, ref S[603]), (Val)("adrift"))))))) : (J.Eq(k_150, (Val)("race")) ? J.Get(J.Get(J.Get(w_171, N.a, ref S[604]), N.cobb, ref S[605]), N.pos, ref S[606]) : (J.Eq(k_150, (Val)("eel")) ? J.Get(w_171, N.top, ref S[607]) : J.Get(w_171, N.wp, ref S[608]))));
}
if (J.Eq(level_149, (Val)("down"))) { Val w_173 = J.Get(L_155, N.down, ref S[609]);
return (J.Eq(k_150, (Val)("kites")) ? J.Get(J.At(J.Get(w_173, N.kites, ref S[610]), 0d), N.p, ref S[611]) : (J.Eq(k_150, (Val)("mole")) ? J.Get(J.Get(w_173, N.mo, ref S[612]), N.p, ref S[613]) : J.Get(J.Get(w_173, N.hare, ref S[614]), N.pos, ref S[615])));
}
if (J.Eq(level_149, (Val)("holl"))) { Val w_174 = default(Val);
w_174 = J.Get(L_155, N.holl, ref S[616]);
return (J.Eq(k_150, (Val)("juniper")) ? J.Get(J.Get(w_174, N.nine, ref S[617]), N.pos, ref S[618]) : (J.Eq(k_150, (Val)("land")) ? J.Get(J.Get(w_174, N.lo, ref S[619]), N.p, ref S[620]) : (J.Eq(k_150, (Val)("privy")) ? J.Get(J.Get(w_174, N.pr, ref S[621]), N.p, ref S[622]) : spot_153(J.M(self, N.nearest, ref S[623], J.M(J.Get(w_174, N.houses, ref S[624]), N.filter, ref S[625], J.F1((_65, q_175) => (Val)(!J.T(J.GetK(J.Get(J.Get(w_174, N.S, ref S[626]), N.home, ref S[627]), J.Get(q_175, N.i, ref S[628])))))))))));
}
if (J.Eq(level_149, (Val)("fair"))) { Val w_176 = J.Get(L_155, N.fair, ref S[629]);
return (J.Eq(k_150, (Val)("dip")) ? J.Get(w_176, N.stnAt, ref S[630]) : (J.Eq(k_150, (Val)("jelly")) ? J.Get(w_176, N.gp, ref S[631]) : (J.Eq(k_150, (Val)("strong")) ? J.Get(w_176, N.sp, ref S[632]) : J.Get(w_176, N.rp, ref S[633]))));
}
return Val.Null;
}
public static Val Atlas_26_clueKey(Val self, Val level_177, Val k_178) { if (!J.Eq(k_178, (Val)("blossoms"))) { return (Val)(((J.S(level_177) + ":") + J.S(k_178)));
}
Val b_179 = J.M(self, N.nearest, ref S[634], J.M(J.Get(J.Get(J.Get(self, N.G, ref S[635]), N.quests, ref S[636]), N.all, ref S[637]), N.filter, ref S[638], J.F1((_67, q_180) => (Val)((J.Eq(J.Get(q_180, N.isle, ref S[639]), level_177) && !J.T(J.Get(q_180, N.taken, ref S[640])))))));
return (Val)(((J.S(level_177) + ":b:") + J.S((J.T(b_179) ? J.Get(b_179, N.id, ref S[641]) : (Val)("")))));
}
public static Val Atlas_26_asked(Val self, Val level_181, Val k_182) { return (J.T(out Val t58, J.GetK((J.T(out Val t59, J.Get(J.Get(J.Get(self, N.G, ref S[642]), N.state, ref S[643]), N.clues, ref S[644])) ? t59 : (Val)J.O0()), J.M(self, N.clueKey, ref S[645], level_181, k_182))) ? t58 : (Val)(0d));
}
public static Val Atlas_26_ask(Val self, Val level_183, Val k_184) { Val c_185 = J.Set(J.Get(J.Get(self, N.G, ref S[651]), N.state, ref S[652]), N.clues, ref S[653], (J.T(out Val t61, J.Get(J.Get(J.Get(self, N.G, ref S[648]), N.state, ref S[649]), N.clues, ref S[650])) ? t61 : (Val)J.O0()));
Val n_186 = J.M(self, N.clueKey, ref S[654], level_183, k_184);
if ((J.N((J.T(out Val t63, J.GetK(c_185, n_186)) ? t63 : (Val)(0d))) >= 2d)) { return default(Val);
}
_ = J.SetK(c_185, n_186, J.Add((J.T(out Val t64, J.GetK(c_185, n_186)) ? t64 : (Val)(0d)), (Val)(1d)));
_ = M_audio.sfx_20((Val)(((J.N(J.GetK(c_185, n_186)) > 1d) ? "chime" : "talk")), 1d);
_ = J.M(J.Get(self, N.G, ref S[655]), N.save, ref S[656]);
return default(Val);
}
public static Val Atlas_26_tasks(Val self) { Val G_187 = default(Val);
Val level_188 = default(Val);
G_187 = J.Get(self, N.G, ref S[657]);
level_188 = J.Get(G_187, N.level, ref S[658]);
Val g_189 = J.M(self, N.goals, ref S[659], level_188);
if (!J.T(g_189)) { return J.O(L15, "Tasks", J.A());
}
Val left_190 = J.M(self, N.order, ref S[660], level_188, J.M(J.Get(g_189, N.rows, ref S[661]), N.filter, ref S[662], J.F1((_71, r_191) => (Val)(J.Lt(J.Get(r_191, N.n, ref S[665]), J.Get(r_191, N.of, ref S[666]))))));
return J.O(L16, J.Get(g_189, N.title, ref S[667]), (J.Len(J.Get(g_189, N.rows, ref S[668])) - J.Len(left_190)), J.M(left_190, N.map, ref S[669], J.F1((_72, r_192) => J.O(L17, J.F0((_73) => (Val)(string.Concat(J.S(J.Get(r_192, N.t, ref S[670])), ((J.N(J.Get(r_192, N.of, ref S[672])) > 1d) ? string.Concat(new string[] { " &nbsp;<small>", J.S(J.Get(r_192, N.n, ref S[673])), " / ", J.S(J.Get(r_192, N.of, ref S[674])), "</small>" }) : "")))), true, J.F0((_74) => J.M(self, N.ask, ref S[675], level_188, J.Get(r_192, N.k, ref S[676]))), J.F0((_75) => { Val n_193 = J.M(self, N.asked, ref S[677], level_188, J.Get(r_192, N.k, ref S[678]));
Val c_194 = M_clues.clueFor_4(level_188, J.Get(r_192, N.k, ref S[679]), G_187, self);
Val at_195 = (J.T(out Val t65, (Val)((J.N(n_193) > 1d))) ? J.M(self, N.where, ref S[680], level_188, J.Get(r_192, N.k, ref S[681])) : t65);
return (Val)((((string.Concat("<div class=\"pg-h\">", J.S(J.Get(r_192, N.t, ref S[682])), "</div>") + (J.T(n_193) ? string.Concat("<div class=\"clue\"><b>Sable</b>", J.S(J.At(c_194, 0d)), "</div>") : "")) + ((J.N(n_193) > 1d) ? string.Concat("<div class=\"clue\">", J.S(J.At(c_194, 1d)), "</div>") : "")) + ((J.N(n_193) > 1d) ? (J.T(at_195) ? "<div class=\"pg-foot\">There's a circle on your map where you should look.</div>" : "") : string.Concat("<div class=\"clue-ask\"><span class=\"btn a\">A</span> ", (J.T(n_193) ? "Ask her to be a bit clearer" : "Ask Sable for a clue"), "</div>"))));
})))));
}
public static Val Atlas_26_order(Val self, Val level_196, Val rows_197) { Val p_198 = default(Val);
Val d_199 = default(Val);
Val main_200 = default(Val);
p_198 = J.Get(J.Get(J.Get(self, N.G, ref S[683]), N.player, ref S[684]), N.pos, ref S[685]);
d_199 = Lib.New_Map();
_ = J.M(rows_197, N.forEach, ref S[686], J.F2((_77, r_201, i_202) => { Val w_203 = J.M(self, N.where, ref S[687], level_196, J.Get(r_201, N.k, ref S[688]));
_ = J.M(d_199, N.set, ref S[689], r_201, ((J.T(w_203) ? Lib.Hypot((J.Xn(w_203, ref S[690]) - J.Xn(p_198, ref S[691])), (J.Zn(w_203, ref S[692]) - J.Zn(p_198, ref S[693]))) : 400d) + (J.N(i_202) * 0.01d)));
return default(Val);
}));
main_200 = J.M(rows_197, N.find, ref S[694], J.F1((_78, r_204) => J.M(MAIN_21, N.includes, ref S[695], J.Get(r_204, N.k, ref S[696]))));
return J.M(J.M(rows_197, N.slice, ref S[697]), N.sort, ref S[698], J.F2((_79, a_205, b_206) => (Val)((J.T(out double t66, ((J.Eq(b_206, main_200) ? 1d : 0d) - (J.Eq(a_205, main_200) ? 1d : 0d))) ? t66 : (J.N(J.M(d_199, N.get, ref S[699], a_205)) - J.N(J.M(d_199, N.get, ref S[700], b_206)))))));
}
public static Val Atlas_26_short(Val self, Val level_207, Val rows_208) { Val t_209 = default(Val);
Val by_211 = default(Val);
Val keep_212 = default(Val);
t_209 = J.Get(J.Get(self, N.G, ref S[701]), N.time, ref S[702]);
Val left_210 = J.M(self, N.order, ref S[703], level_207, J.M(rows_208, N.filter, ref S[704], J.F1((_81, r_213) => (Val)(J.Lt(J.Get(r_213, N.n, ref S[707]), J.Get(r_213, N.of, ref S[708]))))));
if (!J.Eq(J.Get(self, N.shownOn, ref S[709]), level_207)) { _ = J.Set(self, N.shownOn, ref S[710], level_207);
_ = J.Set(self, N.shown, ref S[711], J.A());
_ = J.Set(self, N.sortT, ref S[712], 0d);
}
by_211 = Lib.New_Map(J.M(rows_208, N.map, ref S[713], J.F1((_82, r_214) => J.A(J.Get(r_214, N.k, ref S[714]), r_214))));
keep_212 = J.M(J.Get(self, N.shown, ref S[715]), N.filter, ref S[716], J.F1((_83, q_215) => J.M(by_211, N.has, ref S[717], J.Get(q_215, N.k, ref S[718]))));
{ Arr t67 = J.It(keep_212); for (int it67 = 0; it67 < t67.n; it67++) { Val q_216 = t67.a[it67];
{ Val r_217 = J.M(by_211, N.get, ref S[719], J.Get(q_216, N.k, ref S[720]));
if (J.Ge(J.Get(r_217, N.n, ref S[723]), J.Get(r_217, N.of, ref S[724]))) { if (!J.T(J.Get(q_216, N.end, ref S[725]))) { _ = J.Set(q_216, N.end, ref S[726], J.Add(t_209, (Val)(4d)));
}
} else { _ = J.Set(q_216, N.end, ref S[727], 0d);
}
} } }
_ = (keep_212 = J.M(keep_212, N.filter, ref S[728], J.F1((_84, q_218) => (Val)((!J.T(J.Get(q_218, N.end, ref S[729])) || J.Lt(t_209, J.Get(q_218, N.end, ref S[731])))))));
if (J.Ge(t_209, J.Get(self, N.sortT, ref S[733]))) { Val want_219 = default(Val);
_ = J.Set(self, N.sortT, ref S[734], J.Add(t_209, (Val)(12d)));
want_219 = J.M(J.M(left_210, N.slice, ref S[735], 0d, 3d), N.map, ref S[736], J.F1((_85, r_220) => J.Get(r_220, N.k, ref S[737])));
_ = (keep_212 = J.M(keep_212, N.filter, ref S[738], J.F1((_86, q_221) => (J.T(out Val t69, J.Get(q_221, N.end, ref S[739])) ? t69 : J.M(want_219, N.includes, ref S[740], J.Get(q_221, N.k, ref S[741]))))));
}
{ Arr t70 = J.It(left_210); for (int it70 = 0; it70 < t70.n; it70++) { Val r_222 = t70.a[it70];
{ if ((J.Len(keep_212) >= 3d)) { break;
}
if (!J.T(J.M(keep_212, N.some, ref S[742], J.F1((_87, q_223) => (Val)(J.Eq(J.Get(q_223, N.k, ref S[743]), J.Get(r_222, N.k, ref S[744]))))))) { _ = J.M(keep_212, N.push, ref S[745], J.O(L18, J.Get(r_222, N.k, ref S[746]), 0d));
}
} } }
_ = J.Set(self, N.shown, ref S[747], keep_212);
return J.O(L19, J.M(keep_212, N.map, ref S[748], J.F1((_88, q_224) => J.M(by_211, N.get, ref S[749], J.Get(q_224, N.k, ref S[750])))), J.Len(J.M(left_210, N.filter, ref S[751], J.F1((_89, r_225) => (Val)(!J.T(J.M(keep_212, N.some, ref S[752], J.F1((_90, q_226) => (Val)(J.Eq(J.Get(q_226, N.k, ref S[753]), J.Get(r_225, N.k, ref S[754])))))))))));
}
public static Val Atlas_26_near(Val self, Val p_227) { Val q_228 = M_world.surfaceAt_136(J.X(p_227, ref S[755]), J.Z(p_227, ref S[756]));
return (J.T(q_228) ? M_world.LEVEL_OF_131(J.Get(q_228, N.id, ref S[757])) : Val.Null);
}
public static Val Atlas_26_lampsDone(Val self, Val id_229) { Val s_230 = J.Get(J.Get(self, N.G, ref S[758]), N.state, ref S[759]);
if (J.T((J.NN(out Val t71, J.GetK(J.Get(self, N.ISLE, ref S[760]), id_229)) ? J.Get(t71, N.lampKey, ref S[761]) : default(Val)))) { return sum_25(J.GetK(s_230, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[762]), id_229), N.lampKey, ref S[763])));
}
if (J.Eq(id_229, (Val)("cinder"))) { return sum_25((J.NN(out Val t72, J.Get(s_230, N.cinder, ref S[764])) ? J.Get(t72, N.vents, ref S[765]) : default(Val)));
}
if (J.In(id_229, J.O(L10, 1d, 1d, 1d))) { return sum_25((J.NN(out Val t73, J.Get(s_230, N.cisles, ref S[766])) ? J.GetK(t73, J.GetK(J.O(L10, "forge", "bells", "nests"), id_229)) : default(Val)));
}
return sum_25((J.NN(out Val t74, J.GetK(s_230, id_229)) ? J.GetK(t74, J.GetK(J.O(L20, "fires", "clocks", "shrines", "flowers", "beacons", "dials", "rods", "lamps", "lamps", "lamps", "lamps", "lamps", "gongs", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps"), id_229)) : default(Val)));
}
public static Val Atlas_26_rowsHtml(Val self, Val g_231) { return J.M(J.M(J.Get(g_231, N.rows, ref S[767]), N.map, ref S[768], J.F1((_94, r_232) => { bool done_233 = J.Ge(J.Get(r_232, N.n, ref S[771]), J.Get(r_232, N.of, ref S[772]));
return (Val)(string.Concat(new string[] { "<div class=\"tk-row", (done_233 ? " done" : ""), "\"><i>", (done_233 ? "&#10003;" : ""), "</i><b>", J.S(J.Get(r_232, N.t, ref S[773])), "</b>", ((J.N(J.Get(r_232, N.of, ref S[775])) > 1d) ? string.Concat(new string[] { "<span>", J.S(J.Get(r_232, N.n, ref S[776])), " / ", J.S(J.Get(r_232, N.of, ref S[777])), "</span>" }) : ""), "</div>" }));
})), N.join, ref S[778], "");
}
public static Val Atlas_26_update(Val self, Val dt_234, Val show_235) { Val was_244 = default(Val);
Val G_236 = J.Get(self, N.G, ref S[779]);
Val on_237 = (J.T(out Val t75, (J.T(out Val t76, show_235) ? (Val)(!J.Eq((J.NN(out Val t77, J.Get(J.Get(G_236, N.state, ref S[780]), N.opt, ref S[781])) ? J.Get(t77, N.track, ref S[782]) : default(Val)), (Val)(0d))) : t76)) ? (Val)(!J.T(J.Get(self, N.open, ref S[783]))) : t75);
_ = J.M(J.Get(J.Get(self, N.tk, ref S[784]), N.classList, ref S[785]), N.toggle, ref S[786], "hidden", !J.T(on_237));
if (!J.T(on_237)) { return default(Val);
}
if ((J.Set(self, N.t, ref S[790], (J.N(J.Get(self, N.t, ref S[789])) - J.N(dt_234))) > 0d)) { return default(Val);
}
_ = J.Set(self, N.t, ref S[791], 0.25d);
Val g_238 = J.M(self, N.goals, ref S[792], J.Get(G_236, N.level, ref S[793]));
if (!J.T(g_238)) { return default(Val);
}
Val nx_239 = J.M(self, N.next, ref S[794]);
Val nt_240 = ((J.T(nx_239) && !J.Eq(J.Get(nx_239, N.lv, ref S[795]), J.Get(G_236, N.level, ref S[796]))) ? J.Get(nx_239, N.t, ref S[797]) : (Val)(""));
Val sh_241 = J.M(self, N.@short, ref S[798], J.Get(G_236, N.level, ref S[799]), J.Get(g_238, N.rows, ref S[800]));
double more_242 = J.Gn(sh_241, N.more, ref S[801]);
_ = J.Set(g_238, N.rows, ref S[803], J.Get(sh_241, N.rows, ref S[802]));
Val key_243 = J.Add(J.Get(g_238, N.title, ref S[804]), Lib.JSON_stringify(J.Get(g_238, N.rows, ref S[805])));
if (((J.Eq(key_243, J.Get(self, N.lastKey, ref S[806])) && J.Eq(nt_240, J.Get(self, N.lastNext, ref S[807]))) && (more_242 == J.Gn(self, N.lastMore, ref S[808])))) { return default(Val);
}
_ = J.Set(self, N.lastNext, ref S[809], nt_240);
_ = J.Set(self, N.lastMore, ref S[810], more_242);
was_244 = ((J.T(J.Get(self, N.lastKey, ref S[811])) && J.T(J.M(J.Get(self, N.lastKey, ref S[812]), N.startsWith, ref S[813], J.Get(g_238, N.title, ref S[814])))) ? Lib.JSON_parse(J.M(J.Get(self, N.lastKey, ref S[815]), N.slice, ref S[816], J.Len(J.Get(g_238, N.title, ref S[817])))) : Val.Null);
_ = J.Set(self, N.lastKey, ref S[818], key_243);
_ = J.Set(J.Get(self, N.tk, ref S[822]), N.innerHTML, ref S[823], (((string.Concat("<div class=\"tk-title\">", J.S(J.Get(g_238, N.title, ref S[820])), "</div>") + J.S(J.M(self, N.rowsHtml, ref S[821], g_238))) + (J.T(more_242) ? string.Concat("<div class=\"tk-more\">and ", J.S(more_242), " more</div>") : "")) + (J.T(nt_240) ? string.Concat("<div class=\"tk-next\"><span>Next</span>", J.S(nt_240), "</div>") : "")));
if (J.T(was_244)) { _ = J.M(J.Get(g_238, N.rows, ref S[824]), N.forEach, ref S[825], J.F2((_96, r_245, i_246) => { Val o_247 = J.M(was_244, N.find, ref S[826], J.F1((_97, q_248) => (Val)(J.Eq(J.Get(q_248, N.k, ref S[827]), J.Get(r_245, N.k, ref S[828])))));
if ((J.T(o_247) && J.Gt(J.Get(r_245, N.n, ref S[831]), J.Get(o_247, N.n, ref S[832])))) { if (J.NN(out Val t79, J.GetK(J.Get(J.Get(self, N.tk, ref S[833]), N.children, ref S[834]), J.Add(i_246, (Val)(1d))))) { _ = J.M(J.Get(t79, N.classList, ref S[835]), N.add, ref S[836], "pop"); }
}
return default(Val);
}));
}
return default(Val);
}
public static Val Atlas_26_worldsKnown(Val self) { Val w_249 = default(Val);
w_249 = (J.T(out Val t80, J.Get(J.Get(J.Get(self, N.G, ref S[837]), N.state, ref S[838]), N.wonders, ref S[839])) ? t80 : (Val)J.O0());
return J.M(WORLD_IDS_15, N.filter, ref S[840], J.F1((_99, id_250) => (J.T(out Val t81, (J.T(out Val t82, (Val)(J.Eq(id_250, (Val)("wisp")))) ? t82 : J.GetK(w_249, id_250))) ? t81 : (J.T(out Val t83, (Val)(J.Eq(id_250, (Val)("sun")))) ? J.Get(J.Get(J.Get(self, N.G, ref S[841]), N.state, ref S[842]), N.sunOpen, ref S[843]) : t83))));
}
public static Val Atlas_26_show(Val self) { _ = J.Set(self, N.open, ref S[844], true);
_ = J.Set(self, N.world, ref S[847], J.C(worldOfLevel_16, J.Get(J.Get(self, N.G, ref S[845]), N.level, ref S[846])));
_ = J.M(J.Get(J.Get(self, N.ov, ref S[848]), N.classList, ref S[849]), N.remove, ref S[850], "hidden");
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(self, N.draw, ref S[851], 0d);
return default(Val);
}
public static Val Atlas_26_hide(Val self) { _ = J.Set(self, N.open, ref S[852], false);
_ = J.M(J.Get(J.Get(self, N.ov, ref S[853]), N.classList, ref S[854]), N.add, ref S[855], "hidden");
return default(Val);
}
public static Val Atlas_26_tick(Val self, Val dt_251, Val input_252) { if ((((J.T(J.Get(J.Get(input_252, N.pressed, ref S[856]), N.map, ref S[857])) || J.T(J.Get(J.Get(input_252, N.pressed, ref S[858]), N.back, ref S[859]))) || J.T(J.Get(J.Get(input_252, N.pressed, ref S[860]), N.pause, ref S[861]))) || J.T(J.Get(J.Get(input_252, N.pressed, ref S[862]), N.confirm, ref S[863])))) { _ = J.M(self, N.hide, ref S[864]);
_ = M_audio.sfx_20((Val)("ui"), 1d);
return default(Val);
}
Val ws_253 = J.M(self, N.worldsKnown, ref S[865]);
if (((J.Len(ws_253) > 1d) && (J.T(J.Get(J.Get(input_252, N.pressed, ref S[866]), N.swap1, ref S[867])) || J.T(J.Get(J.Get(input_252, N.pressed, ref S[868]), N.swap2, ref S[869]))))) { double i_254 = J.N(J.M(ws_253, N.indexOf, ref S[870], J.Get(self, N.world, ref S[871])));
_ = J.Set(self, N.world, ref S[874], J.At(ws_253, ((i_254 + (J.T(J.Get(J.Get(input_252, N.pressed, ref S[872]), N.swap2, ref S[873])) ? 1d : (J.Len(ws_253) - 1d))) % J.Len(ws_253))));
_ = J.Set(self, N.side, ref S[875], Val.Null);
_ = M_audio.sfx_20((Val)("ui"), 1d);
}
_ = J.M(self, N.draw, ref S[876], dt_251);
return default(Val);
}
public static Val Atlas_26_land(Val self, Val world_255) { if (J.T(J.GetK(J.Get(self, N.lands, ref S[877]), world_255))) { return J.GetK(J.Get(self, N.lands, ref S[878]), world_255);
}
Val isl_256 = J.M(M_world.ISLANDS_127, N.filter, ref S[879], J.F1((_104, i_270) => (Val)(J.Eq(J.C(worldOfLevel_16, M_world.LEVEL_OF_131(J.Get(i_270, N.id, ref S[880]))), world_255))));
double x0_257 = 1000000000d;
double x1_258 = (-1000000000d);
double z0_259 = 1000000000d;
double z1_260 = (-1000000000d);
{ Arr t84 = J.It(isl_256); for (int it84 = 0; it84 < t84.n; it84++) { Val i_271 = t84.a[it84];
{ double r_272 = ((J.N(J.Get(i_271, N.R, ref S[881])) * J.N((J.T(out Val t85, J.Get(i_271, N.S, ref S[882])) ? t85 : (Val)(1d)))) * 1.15d);
_ = (x0_257 = Lib.Min(x0_257, (J.Gn(i_271, N.cx, ref S[883]) - r_272)));
_ = (x1_258 = Lib.Max(x1_258, (J.Gn(i_271, N.cx, ref S[884]) + r_272)));
_ = (z0_259 = Lib.Min(z0_259, (J.Gn(i_271, N.cz, ref S[885]) - r_272)));
_ = (z1_260 = Lib.Max(z1_260, (J.Gn(i_271, N.cz, ref S[886]) + r_272)));
} } }
double pad_261 = (Lib.Max((x1_258 - x0_257), (z1_260 - z0_259)) * 0.06d);
_ = (x0_257 = (x0_257 - pad_261));
_ = (x1_258 += pad_261);
_ = (z0_259 = (z0_259 - pad_261));
_ = (z1_260 += pad_261);
double cell_262 = (Lib.Max((x1_258 - x0_257), (z1_260 - z0_259)) / 300d);
double W_263 = Math.Ceiling(((x1_258 - x0_257) / cell_262));
double H_264 = Math.Ceiling(((z1_260 - z0_259) / cell_262));
Val ys_265 = J.M(Lib.New_Float32Array((W_263 * H_264)), N.fill, ref S[887], double.NaN);
Val lv_266 = Lib.New_Array((W_263 * H_264));
double ymin_267 = 1000000000d;
double ymax_268 = (-1000000000d);
{ double j_273 = 0d;
for (; (j_273 < H_264); j_273++) { { { double i_274 = 0d;
for (; (i_274 < W_263); i_274++) { { Val q_275 = M_world.surfaceAt_136((Val)((x0_257 + ((i_274 + 0.5d) * cell_262))), (Val)((z0_259 + ((j_273 + 0.5d) * cell_262))));
if (!J.T(q_275)) { continue;
}
double k_276 = ((j_273 * W_263) + i_274);
_ = J.SetK(ys_265, k_276, J.Y(q_275, ref S[888]));
_ = J.SetK(lv_266, k_276, M_world.LEVEL_OF_131(J.Get(q_275, N.id, ref S[889])));
_ = (ymin_267 = Lib.Min(ymin_267, J.Yn(q_275, ref S[890])));
_ = (ymax_268 = Lib.Max(ymax_268, J.Yn(q_275, ref S[891])));
} } }
} } }
Val c_269 = J.M(Lib.g_document, N.createElement, ref S[892], "canvas");
_ = J.Set(c_269, N.width, ref S[893], W_263);
_ = J.Set(c_269, N.height, ref S[894], H_264);
return J.SetK(J.Get(self, N.lands, ref S[896]), world_255, J.O(L21, x0_257, z0_259, x1_258, z1_260, cell_262, W_263, H_264, ys_265, lv_266, ymin_267, ymax_268, c_269, "", isl_256));
}
public static Val Atlas_26_paintLand(Val self, Val L_277) { Val s_278 = default(Val);
s_278 = J.Get(J.Get(self, N.G, ref S[897]), N.state, ref S[898]);
string key_279 = ((((((J.S(J.M(J.M(Lib.Object_keys(J.Get(self, N.ISLE, ref S[899])), N.map, ref S[900], J.F1((_106, id_284) => (Val)((J.T(J.GetK(s_278, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[901]), id_284), N.flag, ref S[902]))) ? 1d : 0d)))), N.join, ref S[903], "")) + (J.T(J.Get(s_278, N.heart3, ref S[904])) ? "d" : "")) + (J.T((J.NN(out Val t87, J.Get(s_278, N.wick, ref S[905])) ? J.Get(t87, N.open, ref S[906]) : default(Val))) ? "w" : "")) + (J.T((J.NN(out Val t88, J.Get(s_278, N.reed, ref S[907])) ? J.Get(t88, N.open, ref S[908]) : default(Val))) ? "r" : "")) + (J.T((J.NN(out Val t89, J.Get(s_278, N.down, ref S[909])) ? J.Get(t89, N.open, ref S[910]) : default(Val))) ? "o" : "")) + (J.T((J.NN(out Val t90, J.Get(s_278, N.holl, ref S[911])) ? J.Get(t90, N.open, ref S[912]) : default(Val))) ? "h" : "")) + (J.T(J.Get(s_278, N.fair, ref S[913])) ? "f" : ""));
if (J.Eq(J.Get(L_277, N.key, ref S[914]), (Val)(key_279))) { return default(Val);
}
_ = J.Set(L_277, N.key, ref S[915], key_279);
Val ctx_280 = J.M(J.Get(L_277, N.c, ref S[916]), N.getContext, ref S[917], "2d");
Val img_281 = J.M(ctx_280, N.createImageData, ref S[918], J.Get(L_277, N.W, ref S[919]), J.Get(L_277, N.H, ref S[920]));
Val d_282 = J.Get(img_281, N.data, ref S[921]);
double span_283 = Lib.Max(1d, (J.Gn(L_277, N.ymax, ref S[922]) - J.Gn(L_277, N.ymin, ref S[923])));
{ double k_285 = 0d;
for (; (k_285 < (J.N(J.Get(L_277, N.W, ref S[926])) * J.N(J.Get(L_277, N.H, ref S[927])))); k_285++) { { double shade_291 = default(double);
double gy_292 = default(double);
double m_293 = default(double);
Val y_286 = J.At(J.Get(L_277, N.ys, ref S[928]), k_285);
if (!J.Eq(y_286, y_286)) { continue;
}
Val l_287 = (J.T(out Val t91, J.At(J.Get(L_277, N.lv, ref S[929]), k_285)) ? t91 : (Val)("home"));
Val road_288 = J.M(l_287, N.startsWith, ref S[930], "road-");
Val awake_289 = (J.T(out Val t92, (J.T(out Val t93, (J.T(out Val t94, (J.T(out Val t95, (J.T(out Val t96, road_288) ? t96 : (J.T(out Val t97, J.Get(s_278, N.heart3, ref S[931])) ? (Val)(J.Eq(J.C(worldOfLevel_16, l_287), (Val)("wisp"))) : t97))) ? t95 : J.GetK(s_278, (J.NN(out Val t98, J.GetK(J.Get(self, N.ISLE, ref S[932]), (J.Eq(l_287, (Val)("keep")) ? (Val)("home") : l_287))) ? J.Get(t98, N.flag, ref S[933]) : default(Val))))) ? t94 : (Val)(J.Eq(l_287, (Val)("home"))))) ? t93 : (J.NN(out Val t99, J.GetK(s_278, l_287)) ? J.Get(t99, N.open, ref S[934]) : default(Val)))) ? t92 : (Val)(J.Eq(l_287, (Val)("fair"))));
Val t_290 = ((J.Eq(l_287, (Val)("reed")) && (J.N(y_286) > (-0.2d))) ? J.Get(TINT_17, N.home, ref S[935]) : (J.T(out Val t100, J.GetK(TINT_17, l_287)) ? t100 : (J.T(road_288) ? ROAD_TINT_18 : J.Get(TINT_17, N.home, ref S[936]))));
shade_291 = (0.62d + ((0.5d * (J.N(y_286) - J.Gn(L_277, N.ymin, ref S[937]))) / span_283));
gy_292 = (((0.3d * J.N(J.At(t_290, 0d))) + (0.55d * J.N(J.At(t_290, 1d)))) + (0.15d * J.N(J.At(t_290, 2d))));
m_293 = (J.T(awake_289) ? 1d : 0.12d);
double c_294(Val v_295) => Lib.Min(255d, (((gy_292 * 0.8d) + ((J.N(v_295) - (gy_292 * 0.8d)) * m_293)) * shade_291));
_ = J.SetK(d_282, (k_285 * 4d), c_294(J.At(t_290, 0d)));
_ = J.SetK(d_282, ((k_285 * 4d) + 1d), c_294(J.At(t_290, 1d)));
_ = J.SetK(d_282, ((k_285 * 4d) + 2d), c_294(J.At(t_290, 2d)));
_ = J.SetK(d_282, ((k_285 * 4d) + 3d), 255d);
} } }
_ = J.M(ctx_280, N.putImageData, ref S[938], img_281, 0d, 0d);
return default(Val);
}
public static Val Atlas_26_draw(Val self, Val dt_296) { Val s_298 = default(Val);
Val I_299 = default(Val);
Val L_304 = default(Val);
Val ctx_305 = default(Val);
double sc_306 = default(double);
double ox_307 = default(double);
double oz_308 = default(double);
Val mk_313 = default(Val);
Val G_297 = J.Get(self, N.G, ref S[939]);
s_298 = J.Get(G_297, N.state, ref S[940]);
I_299 = J.Get(self, N.ISLE, ref S[941]);
Val cv_300 = J.Get(self, N.cv, ref S[942]);
double dpr_301 = Lib.Min(2d, J.N((J.T(out Val t101, J.Get(Lib.g_window, N.devicePixelRatio, ref S[943])) ? t101 : (Val)(1d))));
double cw_302 = (J.N(J.Get(cv_300, N.clientWidth, ref S[944])) * dpr_301);
double ch_303 = (J.N(J.Get(cv_300, N.clientHeight, ref S[945])) * dpr_301);
if (!J.T(cw_302)) { return default(Val);
}
if ((!J.Eq(J.Get(cv_300, N.width, ref S[946]), (Val)(cw_302)) || !J.Eq(J.Get(cv_300, N.height, ref S[947]), (Val)(ch_303)))) { _ = J.Set(cv_300, N.width, ref S[948], cw_302);
_ = J.Set(cv_300, N.height, ref S[949], ch_303);
}
L_304 = J.M(self, N.land, ref S[950], J.Get(self, N.world, ref S[951]));
_ = J.M(self, N.paintLand, ref S[952], L_304);
_ = J.Set(self, N.t, ref S[954], J.Add(J.Get(self, N.t, ref S[953]), (J.T(out Val t102, dt_296) ? t102 : (Val)(0d))));
ctx_305 = J.M(cv_300, N.getContext, ref S[955], "2d");
sc_306 = Lib.Min((cw_302 / (J.Gn(L_304, N.x1, ref S[956]) - J.Gn(L_304, N.x0, ref S[957]))), (ch_303 / (J.Gn(L_304, N.z1, ref S[958]) - J.Gn(L_304, N.z0, ref S[959]))));
ox_307 = ((cw_302 - ((J.Gn(L_304, N.x1, ref S[960]) - J.Gn(L_304, N.x0, ref S[961])) * sc_306)) / 2d);
oz_308 = ((ch_303 - ((J.Gn(L_304, N.z1, ref S[962]) - J.Gn(L_304, N.z0, ref S[963])) * sc_306)) / 2d);
double X_309(double x_316) => (ox_307 + ((x_316 - J.Gn(L_304, N.x0, ref S[964])) * sc_306));
double Z_310(double z_317) => (oz_308 + ((z_317 - J.Gn(L_304, N.z0, ref S[965])) * sc_306));
double u_311 = (ch_303 / 100d);
double pulse_312 = (0.5d + (0.5d * Lib.Sin((J.N(J.Get(self, N.t, ref S[966])) * 4d))));
_ = J.M(ctx_305, N.clearRect, ref S[967], 0d, 0d, cw_302, ch_303);
_ = J.M(ctx_305, N.save, ref S[968]);
_ = J.M(ctx_305, N.setLineDash, ref S[969], J.A((u_311 * 0.6d), (u_311 * 1.1d)));
_ = J.Set(ctx_305, N.lineWidth, ref S[970], (u_311 * 0.35d));
_ = J.Set(ctx_305, N.lineCap, ref S[971], "round");
{ Arr t103 = J.It(M_world.ROADS_128); for (int it103 = 0; it103 < t103.n; it103++) { Val r_318 = t103.a[it103];
{ if (!J.Eq(J.C(worldOfLevel_16, J.Get(r_318, N.to, ref S[972])), J.Get(self, N.world, ref S[973]))) { continue;
}
Val A_319 = J.M(M_world.ISLANDS_127, N.find, ref S[974], J.F1((_111, i_322) => (Val)(J.Eq(J.Get(i_322, N.id, ref S[975]), J.Get(r_318, N.from, ref S[976])))));
Val D_320 = J.M(M_world.ISLANDS_127, N.find, ref S[977], J.F1((_112, i_323) => (Val)(J.Eq(J.Get(i_323, N.id, ref S[978]), J.Get(r_318, N.to, ref S[979])))));
Val pts_321 = (Val)J.A0().Add(A_319).AddAll(J.Get(r_318, N.islets, ref S[980])).Add(D_320);
_ = J.Set(ctx_305, N.strokeStyle, ref S[982], (J.T((J.NN(out Val t104, J.Get(G_297, N.roadOpen, ref S[981])) ? J.CS(t104, G_297, r_318) : default(Val))) ? "rgba(255,214,140,.85)" : "rgba(200,210,230,.3)"));
_ = J.M(ctx_305, N.beginPath, ref S[983]);
_ = J.M(pts_321, N.forEach, ref S[984], J.F2((_113, p_324, i_325) => (J.T(i_325) ? J.M(ctx_305, N.lineTo, ref S[985], X_309(J.Gn(p_324, N.cx, ref S[986])), Z_310(J.Gn(p_324, N.cz, ref S[987]))) : J.M(ctx_305, N.moveTo, ref S[988], X_309(J.Gn(p_324, N.cx, ref S[989])), Z_310(J.Gn(p_324, N.cz, ref S[990]))))));
_ = J.M(ctx_305, N.stroke, ref S[991]);
} } }
_ = J.M(ctx_305, N.restore, ref S[992]);
_ = J.M(ctx_305, N.save, ref S[993]);
_ = J.Set(ctx_305, N.shadowColor, ref S[994], "rgba(0,0,0,.7)");
_ = J.Set(ctx_305, N.shadowBlur, ref S[995], (u_311 * 1.6d));
_ = J.Set(ctx_305, N.shadowOffsetY, ref S[996], (u_311 * 0.5d));
_ = J.Set(ctx_305, N.imageSmoothingEnabled, ref S[997], true);
_ = J.M(ctx_305, N.drawImage, ref S[998], J.Get(L_304, N.c, ref S[999]), X_309(J.Gn(L_304, N.x0, ref S[1000])), Z_310(J.Gn(L_304, N.z0, ref S[1001])), ((J.N(J.Get(L_304, N.W, ref S[1002])) * J.N(J.Get(L_304, N.cell, ref S[1003]))) * sc_306), ((J.N(J.Get(L_304, N.H, ref S[1004])) * J.N(J.Get(L_304, N.cell, ref S[1005]))) * sc_306));
_ = J.M(ctx_305, N.restore, ref S[1006]);
mk_313 = J.A();
Val add_314(Val p_326, string kind_327, Val done_328, Val col_329) => (J.T(out Val t105, p_326) ? J.M(mk_313, N.push, ref S[1007], J.O(L22, J.X(p_326, ref S[1008]), J.Z(p_326, ref S[1009]), kind_327, done_328, col_329)) : t105);
{ Arr t106 = J.Walk(J.Get(G_297, N.showpiece, ref S[1010])); for (int it106 = 0; it106 < t106.n; it106++) { string id_330 = J.S(t106.a[it106]);
{ _ = add_314(J.Get(J.GetK(J.Get(G_297, N.showpiece, ref S[1011]), id_330), N.T, ref S[1012]), "lamp", J.Get(J.GetK(J.Get(G_297, N.showpiece, ref S[1013]), id_330), N.taken, ref S[1014]), default(Val));
} } }
{ Arr t107 = J.Walk(J.Get(G_297, N.lampsOf, ref S[1015])); for (int it107 = 0; it107 < t107.n; it107++) { string id_331 = J.S(t107.a[it107]);
{ _ = J.M(J.GetK(J.Get(G_297, N.lampsOf, ref S[1016]), id_331), N.forEach, ref S[1017], J.F2((_115, b_332, i_333) => add_314(J.Get(b_332, N.pos, ref S[1018]), "lamp", (Val)(!!J.T(J.GetK(J.GetK(s_298, J.Get(J.GetK(I_299, id_331), N.lampKey, ref S[1019])), i_333))), default(Val))));
} } }
_ = J.M(J.Get(J.Get(G_297, N.cinder, ref S[1020]), N.vents, ref S[1021]), N.forEach, ref S[1022], J.F2((_116, v_334, i_335) => add_314(J.Get(v_334, N.pos, ref S[1023]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_298, N.cinder, ref S[1024]), N.vents, ref S[1025]), i_335))), default(Val))));
_ = J.M(J.Get(J.Get(G_297, N.cisles, ref S[1026]), N.forges, ref S[1027]), N.forEach, ref S[1028], J.F2((_117, f_336, i_337) => add_314(J.Get(f_336, N.pos, ref S[1029]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_298, N.cisles, ref S[1030]), N.forge, ref S[1031]), i_337))), default(Val))));
_ = J.M(J.Get(J.Get(G_297, N.cisles, ref S[1032]), N.bells, ref S[1033]), N.forEach, ref S[1034], J.F2((_118, b_338, i_339) => add_314(J.Get(b_338, N.pos, ref S[1035]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_298, N.cisles, ref S[1036]), N.bells, ref S[1037]), i_339))), default(Val))));
_ = J.M(J.Get(J.Get(G_297, N.cisles, ref S[1038]), N.nests, ref S[1039]), N.forEach, ref S[1040], J.F2((_119, n_340, i_341) => add_314(J.Get(n_340, N.pos, ref S[1041]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_298, N.cisles, ref S[1042]), N.nests, ref S[1043]), i_341))), default(Val))));
_ = J.M(J.Get(J.Get(G_297, N.rime, ref S[1044]), N.fires, ref S[1045]), N.forEach, ref S[1046], J.F2((_120, f_342, i_343) => add_314(J.Get(f_342, N.pos, ref S[1047]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_298, N.rime, ref S[1048]), N.fires, ref S[1049]), i_343))), default(Val))));
_ = J.M(J.Get(J.Get(G_297, N.clock, ref S[1050]), N.clocks, ref S[1051]), N.forEach, ref S[1052], J.F2((_121, c_344, i_345) => add_314(J.Get(c_344, N.pos, ref S[1053]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_298, N.clock, ref S[1054]), N.clocks, ref S[1055]), i_345))), default(Val))));
_ = J.M(J.Get(J.Get(G_297, N.tide, ref S[1056]), N.shrines, ref S[1057]), N.forEach, ref S[1058], J.F2((_122, c_346, i_347) => add_314(J.Get(c_346, N.pos, ref S[1059]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_298, N.tide, ref S[1060]), N.shrines, ref S[1061]), i_347))), default(Val))));
_ = J.M(J.Get(J.Get(G_297, N.bloom, ref S[1062]), N.mesas, ref S[1063]), N.forEach, ref S[1064], J.F1((_123, m_348) => add_314(J.Get(m_348, N.c, ref S[1065]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_298, N.bloom, ref S[1066]), N.flowers, ref S[1067]), J.Get(m_348, N.k, ref S[1068])))), default(Val))));
_ = J.M(J.Get(J.Get(G_297, N.moon, ref S[1069]), N.bridges, ref S[1070]), N.forEach, ref S[1071], J.F1((_124, b_349) => add_314(J.Get(J.Get(b_349, N.beacon, ref S[1072]), N.pos, ref S[1073]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_298, N.moon, ref S[1074]), N.beacons, ref S[1075]), J.Get(b_349, N.k, ref S[1076])))), default(Val))));
_ = J.M(J.Get(J.Get(G_297, N.dune, ref S[1077]), N.dials, ref S[1078]), N.forEach, ref S[1079], J.F1((_125, d_350) => add_314(J.Get(d_350, N.pos, ref S[1080]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_298, N.dune, ref S[1081]), N.dials, ref S[1082]), J.Get(d_350, N.i, ref S[1083])))), default(Val))));
_ = J.M(J.Get(J.Get(G_297, N.storm, ref S[1084]), N.rods, ref S[1085]), N.forEach, ref S[1086], J.F1((_126, r_351) => add_314(J.Get(r_351, N.pos, ref S[1087]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_298, N.storm, ref S[1088]), N.rods, ref S[1089]), J.Get(r_351, N.i, ref S[1090])))), default(Val))));
_ = J.M(J.Get(J.Get(G_297, N.prism, ref S[1091]), N.lamps, ref S[1092]), N.forEach, ref S[1093], J.F1((_127, l_352) => add_314(J.Get(l_352, N.pos, ref S[1094]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_298, N.prism, ref S[1095]), N.lamps, ref S[1096]), J.Get(l_352, N.i, ref S[1097])))), default(Val))));
_ = J.M(J.Get(J.Get(G_297, N.echo, ref S[1098]), N.lamps, ref S[1099]), N.forEach, ref S[1100], J.F1((_128, l_353) => add_314(J.Get(l_353, N.pos, ref S[1101]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_298, N.echo, ref S[1102]), N.lamps, ref S[1103]), J.Get(l_353, N.i, ref S[1104])))), default(Val))));
_ = J.M(J.Get(J.Get(G_297, N.cap, ref S[1105]), N.lamps, ref S[1106]), N.forEach, ref S[1107], J.F1((_129, l_354) => add_314(J.Get(l_354, N.pos, ref S[1108]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_298, N.cap, ref S[1109]), N.lamps, ref S[1110]), J.Get(l_354, N.i, ref S[1111])))), default(Val))));
_ = J.M(J.Get(J.Get(G_297, N.bub, ref S[1112]), N.lamps, ref S[1113]), N.forEach, ref S[1114], J.F1((_130, l_355) => add_314(J.Get(l_355, N.pos, ref S[1115]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_298, N.bub, ref S[1116]), N.lamps, ref S[1117]), J.Get(l_355, N.pearl, ref S[1118])))), default(Val))));
_ = J.M(J.Get(J.Get(G_297, N.tee, ref S[1119]), N.lamps, ref S[1120]), N.forEach, ref S[1121], J.F1((_131, l_356) => add_314(J.Get(l_356, N.pos, ref S[1122]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_298, N.tee, ref S[1123]), N.lamps, ref S[1124]), J.Get(l_356, N.i, ref S[1125])))), default(Val))));
_ = J.M(J.Get(J.Get(G_297, N.roll, ref S[1126]), N.gongs, ref S[1127]), N.forEach, ref S[1128], J.F1((_132, g_357) => add_314(J.Get(g_357, N.pos, ref S[1129]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_298, N.roll, ref S[1130]), N.gongs, ref S[1131]), J.Get(g_357, N.i, ref S[1132])))), default(Val))));
{ Arr t108 = J.Walk(J.Get(G_297, N.heartOf, ref S[1133])); for (int it108 = 0; it108 < t108.n; it108++) { string id_358 = J.S(t108.a[it108]);
{ Val h_359 = J.GetK(J.Get(G_297, N.heartOf, ref S[1134]), id_358);
if (J.T((J.NN(out Val t109, h_359) ? J.Get(t109, N.pos, ref S[1135]) : default(Val)))) { _ = add_314(J.Get(h_359, N.pos, ref S[1136]), "heart", (Val)(!!J.T(J.GetK(s_298, J.Get(J.GetK(I_299, id_358), N.flag, ref S[1137])))), default(Val));
}
} } }
{ Arr t110 = J.It(J.Get(J.Get(G_297, N.guardians, ref S[1138]), N.all, ref S[1139])); for (int it110 = 0; it110 < t110.n; it110++) { Val g_360 = t110.a[it110];
{ if (J.T(J.GetK(s_298, (J.NN(out Val t111, J.GetK(I_299, J.Get(g_360, N.isle, ref S[1140]))) ? J.Get(t111, N.flag, ref S[1141]) : default(Val))))) { _ = add_314(J.Get(g_360, N.home, ref S[1142]), "guard", J.Get(g_360, N.dead, ref S[1143]), default(Val));
}
} } }
{ Arr t112 = J.It(J.Get(J.Get(G_297, N.quests, ref S[1144]), N.all, ref S[1145])); for (int it112 = 0; it112 < t112.n; it112++) { Val b_361 = t112.a[it112];
{ if (!J.T(J.Get(b_361, N.taken, ref S[1146]))) { _ = add_314(J.Get(b_361, N.pos, ref S[1147]), "bloom", (Val)(false), default(Val));
}
} } }
{ Arr t113 = J.It(J.Get(G_297, N.caches, ref S[1148])); for (int it113 = 0; it113 < t113.n; it113++) { Val c_362 = t113.a[it113];
{ if (!J.T(J.GetK(J.Get(s_298, N.caches, ref S[1149]), J.Get(c_362, N.to, ref S[1150])))) { _ = add_314(J.Get(c_362, N.pos, ref S[1151]), "cache", (Val)(false), default(Val));
}
} } }
{ Arr t114 = J.Walk(J.Get(G_297, N.wisps, ref S[1152])); for (int it114 = 0; it114 < t114.n; it114++) { string k_363 = J.S(t114.a[it114]);
{ if (!J.T(J.M(J.Get(s_298, N.wisps, ref S[1153]), N.includes, ref S[1154], k_363))) { _ = add_314(J.Get(J.Get(J.GetK(J.Get(G_297, N.wisps, ref S[1155]), k_363), N.obj, ref S[1156]), N.position, ref S[1157]), "wisp", (Val)(false), J.GetK(WISP_COL_24, k_363));
}
} } }
if (J.T(J.Get(G_297, N.ferryStone, ref S[1158]))) { _ = add_314(J.O(L13, J.X(J.Get(G_297, N.ferryStone, ref S[1159]), ref S[1160]), J.Z(J.Get(G_297, N.ferryStone, ref S[1161]), ref S[1162])), "ferry", (Val)(false), default(Val));
}
if (J.T((J.NN(out Val t115, J.Get(G_297, N.voyage, ref S[1163])) ? J.Get(J.Get(t115, N.ship, ref S[1164]), N.visible, ref S[1165]) : default(Val)))) { _ = add_314(J.Get(J.Get(J.Get(G_297, N.voyage, ref S[1166]), N.ship, ref S[1167]), N.position, ref S[1168]), "ship", (Val)(false), default(Val));
}
if (J.T(J.Get(G_297, N.keeper, ref S[1169]))) { _ = add_314(J.Get(J.Get(G_297, N.keeper, ref S[1170]), N.pos, ref S[1171]), "sable", (Val)(false), default(Val));
}
if (J.T((J.NN(out Val t116, J.Get(G_297, N.ray, ref S[1172])) ? J.M(t116, N.mapMark, ref S[1173]) : default(Val)))) { _ = add_314(J.M(J.Get(G_297, N.ray, ref S[1174]), N.mapMark, ref S[1175]), "ray", (Val)(false), default(Val));
}
if ((J.T((J.NN(out Val t117, J.Get(s_298, N.tower, ref S[1176])) ? J.Get(t117, N.done, ref S[1177]) : default(Val))) && J.T(J.Get(G_297, N.missions, ref S[1178])))) { Val M_364 = J.Get(G_297, N.missions, ref S[1179]);
{ Arr t118 = J.Walk(J.Get(M_364, N.tokens, ref S[1180])); for (int it118 = 0; it118 < t118.n; it118++) { string id_365 = J.S(t118.a[it118]);
{ if (!J.T((J.NN(out Val t119, J.Get(M_364, N.open, ref S[1181])) ? J.CS(t119, M_364, id_365) : default(Val)))) { continue;
}
if (!J.T(J.M(M_364, N.done, ref S[1182], id_365, "tokens"))) { _ = J.M(J.GetK(J.Get(M_364, N.tokens, ref S[1183]), id_365), N.forEach, ref S[1184], J.F1((_133, t_366) => (J.T(out Val t120, (Val)(!J.T(J.Get(t_366, N.got, ref S[1185])))) ? add_314(J.Get(t_366, N.p, ref S[1186]), "shard", (Val)(false), default(Val)) : t120)));
}
if (!J.T(J.M(M_364, N.done, ref S[1187], id_365, "stones"))) { _ = J.M(J.GetK(J.Get(M_364, N.stones, ref S[1188]), id_365), N.forEach, ref S[1189], J.F1((_134, t_367) => (J.T(out Val t121, (Val)(!J.T(J.Get(t_367, N.broken, ref S[1190])))) ? add_314(J.Get(t_367, N.p, ref S[1191]), "shard", (Val)(false), default(Val)) : t121)));
}
if ((!J.T(J.M(M_364, N.done, ref S[1192], id_365, "chief")) && J.T(J.GetK(J.Get(M_364, N.chiefAt, ref S[1193]), id_365)))) { _ = add_314(J.GetK(J.Get(M_364, N.chiefAt, ref S[1194]), id_365), "shard", (Val)(false), default(Val));
}
} } }
}
if ((J.T((J.NN(out Val t122, J.Get(s_298, N.spin, ref S[1195])) ? J.Get(t122, N.done, ref S[1196]) : default(Val))) && J.T(J.Get(G_297, N.sparks, ref S[1197])))) { { Arr t123 = J.It(J.Get(G_297, N.sparks, ref S[1198])); for (int it123 = 0; it123 < t123.n; it123++) { Val sp_368 = t123.a[it123];
{ if ((!J.T(J.Get(sp_368, N.taken, ref S[1199])) && !J.T((J.NN(out Val t124, J.Get(s_298, N.sparks, ref S[1200])) ? J.GetK(t124, J.Get(sp_368, N.id, ref S[1201])) : default(Val))))) { _ = add_314(J.Get(sp_368, N.pos, ref S[1202]), "spark", (Val)(false), default(Val));
}
} } }
}
if (J.T(J.Get(s_298, N.clues, ref S[1203]))) { { Arr t125 = J.Walk(J.Get(s_298, N.clues, ref S[1204])); for (int it125 = 0; it125 < t125.n; it125++) { string id_369 = J.S(t125.a[it125]);
{ if ((J.N(J.GetK(J.Get(s_298, N.clues, ref S[1206]), id_369)) > 1d)) { Val k_372 = default(Val);
double c_370 = J.N(J.M((Val)(id_369), N.indexOf, ref S[1207], ":"));
Val lv_371 = J.M((Val)(id_369), N.slice, ref S[1208], 0d, c_370);
k_372 = (J.T(J.M(J.M((Val)(id_369), N.slice, ref S[1209], (c_370 + 1d)), N.startsWith, ref S[1210], "b:")) ? (Val)("blossoms") : J.M((Val)(id_369), N.slice, ref S[1211], (c_370 + 1d)));
if (((!J.Eq(J.C(worldOfLevel_16, lv_371), J.Get(self, N.world, ref S[1212])) || !J.Eq(J.M(self, N.clueKey, ref S[1213], lv_371, k_372), (Val)(id_369))) || !J.T((J.NN(out Val t126, J.M(self, N.goals, ref S[1214], lv_371)) ? J.M(J.Get(t126, N.rows, ref S[1215]), N.some, ref S[1216], J.F1((_135, r_377) => (Val)((J.Eq(J.Get(r_377, N.k, ref S[1217]), k_372) && J.Lt(J.Get(r_377, N.n, ref S[1220]), J.Get(r_377, N.of, ref S[1221])))))) : default(Val))))) { continue;
}
Val w_373 = J.M(self, N.where, ref S[1222], lv_371, k_372);
if (!J.T(w_373)) { continue;
}
double h_374 = (Lib.Sin(((J.Xn(w_373, ref S[1223]) * 12.9d) + (J.Zn(w_373, ref S[1224]) * 78.2d))) * 43758.5d);
double a_375 = ((h_374 - Math.Floor(h_374)) * 6.283d);
double R_376 = 15d;
_ = J.M(ctx_305, N.save, ref S[1225]);
_ = J.M(ctx_305, N.beginPath, ref S[1226]);
_ = J.M(ctx_305, N.arc, ref S[1227], X_309((J.Xn(w_373, ref S[1228]) + (Lib.Cos(a_375) * 7d))), Z_310((J.Zn(w_373, ref S[1229]) + (Lib.Sin(a_375) * 7d))), Lib.Max((R_376 * sc_306), (u_311 * 3d)), 0d, 7d);
_ = J.Set(ctx_305, N.fillStyle, ref S[1230], "rgba(255,200,90,.16)");
_ = J.M(ctx_305, N.fill, ref S[1231]);
_ = J.Set(ctx_305, N.lineWidth, ref S[1232], (u_311 * 0.45d));
_ = J.M(ctx_305, N.setLineDash, ref S[1233], J.A((u_311 * 1.2d), (u_311 * 0.9d)));
_ = J.Set(ctx_305, N.strokeStyle, ref S[1234], string.Concat("rgba(255,205,110,", J.S((0.65d + (pulse_312 * 0.35d))), ")"));
_ = J.M(ctx_305, N.stroke, ref S[1235]);
_ = J.M(ctx_305, N.restore, ref S[1236]);
}
} } }
}
Val nx_315 = J.M(self, N.next, ref S[1237]);
if ((J.T((J.NN(out Val t128, nx_315) ? J.Get(t128, N.at, ref S[1238]) : default(Val))) && J.Eq(J.C(worldOfLevel_16, J.M(self, N.near, ref S[1239], J.Get(nx_315, N.at, ref S[1240]))), J.Get(self, N.world, ref S[1241])))) { _ = add_314(J.Get(nx_315, N.at, ref S[1242]), "next", (Val)(false), default(Val));
}
_ = J.Set(self, N.marks, ref S[1243], mk_313);
{ Arr t129 = J.It(mk_313); for (int it129 = 0; it129 < t129.n; it129++) { Val m_378 = t129.a[it129];
{ if (((((J.Xn(m_378, ref S[1246]) < J.Gn(L_304, N.x0, ref S[1247])) || (J.Xn(m_378, ref S[1250]) > J.Gn(L_304, N.x1, ref S[1251]))) || (J.Zn(m_378, ref S[1254]) < J.Gn(L_304, N.z0, ref S[1255]))) || (J.Zn(m_378, ref S[1258]) > J.Gn(L_304, N.z1, ref S[1259])))) { continue;
}
_ = J.M(self, N.mark, ref S[1260], ctx_305, X_309(J.Xn(m_378, ref S[1261])), Z_310(J.Zn(m_378, ref S[1262])), m_378, u_311, pulse_312);
} } }
_ = J.Set(ctx_305, N.textAlign, ref S[1263], "center");
_ = J.Set(ctx_305, N.textBaseline, ref S[1264], "middle");
_ = J.Set(ctx_305, N.lineJoin, ref S[1265], "round");
{ Arr t130 = J.It(J.Get(L_304, N.isl, ref S[1266])); for (int it130 = 0; it130 < t130.n; it130++) { Val i_379 = t130.a[it130];
{ Val lv_380 = M_world.LEVEL_OF_131(J.Get(i_379, N.id, ref S[1267]));
if (((J.T(J.M(lv_380, N.startsWith, ref S[1268], "road-")) || ((J.N(J.Get(i_379, N.R, ref S[1270])) < 10d) && !J.Eq(J.Get(i_379, N.id, ref S[1271]), (Val)("keep")))) || J.Eq(J.Get(i_379, N.id, ref S[1272]), (Val)("arena")))) { continue;
}
Val name_381 = (J.T(out Val t131, J.GetK(LABEL_19, J.Get(i_379, N.id, ref S[1273]))) ? t131 : (J.T(out Val t132, J.GetK(I_299, J.Get(i_379, N.id, ref S[1274]))) ? J.Get(J.GetK(I_299, J.Get(i_379, N.id, ref S[1275])), N.name, ref S[1276]) : t132));
if (!J.T(name_381)) { continue;
}
bool big_382 = ((J.N(J.Get(i_379, N.R, ref S[1279])) * J.N((J.T(out Val t134, J.Get(i_379, N.S, ref S[1280])) ? t134 : (Val)(1d)))) > 30d);
double y_383 = Z_310((J.Gn(i_379, N.cz, ref S[1281]) - ((J.N(J.Get(i_379, N.R, ref S[1282])) * J.N((J.T(out Val t135, J.Get(i_379, N.S, ref S[1283])) ? t135 : (Val)(1d)))) * 0.55d)));
_ = J.Set(ctx_305, N.font, ref S[1284], string.Concat(J.S(((big_382 ? 2.6d : 2d) * u_311)), "px Marcellus, Georgia, serif"));
_ = J.Set(ctx_305, N.lineWidth, ref S[1285], (u_311 * 0.6d));
_ = J.Set(ctx_305, N.strokeStyle, ref S[1286], "rgba(8,10,22,.85)");
_ = J.M(ctx_305, N.strokeText, ref S[1287], name_381, X_309(J.Gn(i_379, N.cx, ref S[1288])), y_383);
_ = J.Set(ctx_305, N.fillStyle, ref S[1293], (((J.T(J.GetK(s_298, (J.NN(out Val t136, J.GetK(I_299, J.Get(i_379, N.id, ref S[1289]))) ? J.Get(t136, N.flag, ref S[1290]) : default(Val)))) || J.Eq(J.Get(i_379, N.id, ref S[1291]), (Val)("home"))) || J.Eq(J.Get(i_379, N.id, ref S[1292]), (Val)("keep"))) ? "#ffe7b0" : "#c9cfe0"));
_ = J.M(ctx_305, N.fillText, ref S[1294], name_381, X_309(J.Gn(i_379, N.cx, ref S[1295])), y_383);
} } }
if (J.Eq(J.C(worldOfLevel_16, J.Get(G_297, N.level, ref S[1296])), J.Get(self, N.world, ref S[1297]))) { Val p_384 = J.Get(J.Get(G_297, N.player, ref S[1298]), N.pos, ref S[1299]);
Val yw_385 = (J.NN(out Val t137, (J.NN(out Val t138, J.Get(Lib.g_window, N.__cam, ref S[1300])) ? J.Get(t138, N.yaw, ref S[1301]) : default(Val))) ? t137 : J.Get(J.Get(G_297, N.player, ref S[1302]), N.yaw, ref S[1303]));
double f_386 = Lib.Atan2((-Lib.Sin(J.N(yw_385))), Lib.Cos(J.N(yw_385)));
_ = J.M(ctx_305, N.save, ref S[1304]);
_ = J.M(ctx_305, N.translate, ref S[1305], X_309(J.Xn(p_384, ref S[1306])), Z_310(J.Zn(p_384, ref S[1307])));
_ = J.M(ctx_305, N.rotate, ref S[1308], f_386);
_ = J.M(ctx_305, N.beginPath, ref S[1309]);
_ = J.M(ctx_305, N.arc, ref S[1310], 0d, 0d, (u_311 * (2.2d + (pulse_312 * 0.6d))), 0d, 7d);
_ = J.Set(ctx_305, N.fillStyle, ref S[1311], "rgba(255,230,150,.18)");
_ = J.M(ctx_305, N.fill, ref S[1312]);
_ = J.M(ctx_305, N.beginPath, ref S[1313]);
_ = J.M(ctx_305, N.moveTo, ref S[1314], 0d, ((-u_311) * 1.8d));
_ = J.M(ctx_305, N.lineTo, ref S[1315], (u_311 * 1.15d), (u_311 * 1.2d));
_ = J.M(ctx_305, N.lineTo, ref S[1316], 0d, (u_311 * 0.55d));
_ = J.M(ctx_305, N.lineTo, ref S[1317], ((-u_311) * 1.15d), (u_311 * 1.2d));
_ = J.M(ctx_305, N.closePath, ref S[1318]);
_ = J.Set(ctx_305, N.fillStyle, ref S[1319], "#ffd36a");
_ = J.Set(ctx_305, N.strokeStyle, ref S[1320], "#1a1206");
_ = J.Set(ctx_305, N.lineWidth, ref S[1321], (u_311 * 0.3d));
_ = J.M(ctx_305, N.fill, ref S[1322]);
_ = J.M(ctx_305, N.stroke, ref S[1323]);
_ = J.M(ctx_305, N.restore, ref S[1324]);
}
if ((!J.T(J.Get(self, N.side, ref S[1325])) || !J.Eq(J.Get(self, N.side, ref S[1326]), J.Add(J.Get(self, N.world, ref S[1327]), J.Get(self, N.lastKey, ref S[1328]))))) { _ = J.M(self, N.drawSide, ref S[1329]);
}
return default(Val);
}
public static Val Atlas_26_mark(Val self, Val ctx_387, Val x_388, Val y_389, Val m_390, Val u_391, Val pulse_392) { _ = J.M(ctx_387, N.save, ref S[1330]);
_ = J.M(ctx_387, N.translate, ref S[1331], x_388, y_389);
_ = J.Set(ctx_387, N.lineWidth, ref S[1332], (J.N(u_391) * 0.28d));
if (J.Eq(J.Get(m_390, N.kind, ref S[1333]), (Val)("lamp"))) { _ = J.M(ctx_387, N.beginPath, ref S[1334]);
_ = J.M(ctx_387, N.arc, ref S[1335], 0d, 0d, (J.N(u_391) * 0.95d), 0d, 7d);
if (J.T(J.Get(m_390, N.done, ref S[1336]))) { _ = J.Set(ctx_387, N.fillStyle, ref S[1337], "#ffc24a");
_ = J.M(ctx_387, N.fill, ref S[1338]);
_ = J.Set(ctx_387, N.strokeStyle, ref S[1339], "#3a2205");
_ = J.M(ctx_387, N.stroke, ref S[1340]);
} else { _ = J.Set(ctx_387, N.strokeStyle, ref S[1341], string.Concat("rgba(255,255,255,", J.S((0.55d + (J.N(pulse_392) * 0.45d))), ")"));
_ = J.Set(ctx_387, N.lineWidth, ref S[1342], (J.N(u_391) * 0.4d));
_ = J.M(ctx_387, N.stroke, ref S[1343]);
_ = J.Set(ctx_387, N.fillStyle, ref S[1344], "rgba(10,14,30,.6)");
_ = J.M(ctx_387, N.fill, ref S[1345]);
}
} else if (J.Eq(J.Get(m_390, N.kind, ref S[1346]), (Val)("heart"))) { double r_393 = (J.N(u_391) * 1.5d);
_ = J.M(ctx_387, N.beginPath, ref S[1347]);
_ = J.M(ctx_387, N.moveTo, ref S[1348], 0d, (-r_393));
_ = J.M(ctx_387, N.lineTo, ref S[1349], (r_393 * 0.7d), 0d);
_ = J.M(ctx_387, N.lineTo, ref S[1350], 0d, r_393);
_ = J.M(ctx_387, N.lineTo, ref S[1351], ((-r_393) * 0.7d), 0d);
_ = J.M(ctx_387, N.closePath, ref S[1352]);
_ = J.Set(ctx_387, N.fillStyle, ref S[1354], (J.T(J.Get(m_390, N.done, ref S[1353])) ? "#fff0b0" : "rgba(150,160,190,.9)"));
_ = J.Set(ctx_387, N.strokeStyle, ref S[1356], (J.T(J.Get(m_390, N.done, ref S[1355])) ? "#a06a10" : "#1a2034"));
_ = J.M(ctx_387, N.fill, ref S[1357]);
_ = J.M(ctx_387, N.stroke, ref S[1358]);
} else if (J.Eq(J.Get(m_390, N.kind, ref S[1359]), (Val)("spark"))) { _ = J.Set(ctx_387, N.fillStyle, ref S[1360], "#ffb8e0");
_ = J.Set(ctx_387, N.strokeStyle, ref S[1361], "#3a1030");
_ = J.M(ctx_387, N.beginPath, ref S[1362]);
{ double k_394 = 0d;
for (; (k_394 < 8d); k_394++) { { double a_395 = (k_394 * 0.7854d);
double r_396 = (J.T((k_394 % 2d)) ? (J.N(u_391) * 0.3d) : (J.N(u_391) * 0.75d));
_ = J.M(ctx_387, N.lineTo, ref S[1363], (Lib.Cos(a_395) * r_396), (Lib.Sin(a_395) * r_396));
} } }
_ = J.M(ctx_387, N.closePath, ref S[1364]);
_ = J.M(ctx_387, N.fill, ref S[1365]);
_ = J.M(ctx_387, N.stroke, ref S[1366]);
} else if (J.Eq(J.Get(m_390, N.kind, ref S[1367]), (Val)("bloom"))) { _ = J.Set(ctx_387, N.fillStyle, ref S[1368], "#ff8fc0");
_ = J.Set(ctx_387, N.strokeStyle, ref S[1369], "#3a1024");
{ double k_397 = 0d;
for (; (k_397 < 5d); k_397++) { { double a_398 = (k_397 * 1.2566d);
_ = J.M(ctx_387, N.beginPath, ref S[1370]);
_ = J.M(ctx_387, N.arc, ref S[1371], ((Lib.Cos(a_398) * J.N(u_391)) * 0.55d), ((Lib.Sin(a_398) * J.N(u_391)) * 0.55d), (J.N(u_391) * 0.42d), 0d, 7d);
_ = J.M(ctx_387, N.fill, ref S[1372]);
} } }
_ = J.M(ctx_387, N.beginPath, ref S[1373]);
_ = J.M(ctx_387, N.arc, ref S[1374], 0d, 0d, (J.N(u_391) * 0.3d), 0d, 7d);
_ = J.Set(ctx_387, N.fillStyle, ref S[1375], "#ffe28a");
_ = J.M(ctx_387, N.fill, ref S[1376]);
} else if (J.Eq(J.Get(m_390, N.kind, ref S[1377]), (Val)("wisp"))) { _ = J.M(ctx_387, N.beginPath, ref S[1378]);
_ = J.M(ctx_387, N.arc, ref S[1379], 0d, 0d, (J.N(u_391) * (0.9d + (J.N(pulse_392) * 0.35d))), 0d, 7d);
_ = J.Set(ctx_387, N.fillStyle, ref S[1381], J.Get(m_390, N.col, ref S[1380]));
_ = J.Set(ctx_387, N.shadowColor, ref S[1383], J.Get(m_390, N.col, ref S[1382]));
_ = J.Set(ctx_387, N.shadowBlur, ref S[1384], (J.N(u_391) * 2d));
_ = J.M(ctx_387, N.fill, ref S[1385]);
} else if (J.Eq(J.Get(m_390, N.kind, ref S[1386]), (Val)("cache"))) { _ = J.Set(ctx_387, N.fillStyle, ref S[1387], "#c88a4a");
_ = J.Set(ctx_387, N.strokeStyle, ref S[1388], "#2a1606");
_ = J.M(ctx_387, N.fillRect, ref S[1389], ((-J.N(u_391)) * 0.8d), ((-J.N(u_391)) * 0.55d), (J.N(u_391) * 1.6d), (J.N(u_391) * 1.1d));
_ = J.M(ctx_387, N.strokeRect, ref S[1390], ((-J.N(u_391)) * 0.8d), ((-J.N(u_391)) * 0.55d), (J.N(u_391) * 1.6d), (J.N(u_391) * 1.1d));
} else if (J.Eq(J.Get(m_390, N.kind, ref S[1391]), (Val)("guard"))) { _ = J.M(ctx_387, N.beginPath, ref S[1392]);
_ = J.M(ctx_387, N.arc, ref S[1393], 0d, 0d, (J.N(u_391) * 1.2d), 0d, 7d);
_ = J.Set(ctx_387, N.fillStyle, ref S[1395], (J.T(J.Get(m_390, N.done, ref S[1394])) ? "#9fe0a0" : "#e0504a"));
_ = J.Set(ctx_387, N.strokeStyle, ref S[1396], "#1a0a0a");
_ = J.M(ctx_387, N.fill, ref S[1397]);
_ = J.M(ctx_387, N.stroke, ref S[1398]);
_ = J.Set(ctx_387, N.fillStyle, ref S[1399], "#1a0a0a");
_ = J.Set(ctx_387, N.font, ref S[1400], string.Concat("bold ", J.S((J.N(u_391) * 1.5d)), "px sans-serif"));
_ = J.Set(ctx_387, N.textAlign, ref S[1401], "center");
_ = J.Set(ctx_387, N.textBaseline, ref S[1402], "middle");
_ = J.M(ctx_387, N.fillText, ref S[1403], (J.T(J.Get(m_390, N.done, ref S[1404])) ? "✓" : "!"), 0d, (J.N(u_391) * 0.1d));
} else if (J.Eq(J.Get(m_390, N.kind, ref S[1405]), (Val)("ferry"))) { _ = J.M(ctx_387, N.beginPath, ref S[1406]);
_ = J.M(ctx_387, N.arc, ref S[1407], 0d, 0d, (J.N(u_391) * 1d), 0d, 7d);
_ = J.Set(ctx_387, N.fillStyle, ref S[1408], "#7fe6ff");
_ = J.Set(ctx_387, N.strokeStyle, ref S[1409], "#0a2a34");
_ = J.M(ctx_387, N.fill, ref S[1410]);
_ = J.M(ctx_387, N.stroke, ref S[1411]);
} else if (J.Eq(J.Get(m_390, N.kind, ref S[1412]), (Val)("ship"))) { _ = J.Set(ctx_387, N.fillStyle, ref S[1413], "#e8d2a0");
_ = J.Set(ctx_387, N.strokeStyle, ref S[1414], "#2a1a08");
_ = J.M(ctx_387, N.beginPath, ref S[1415]);
_ = J.M(ctx_387, N.moveTo, ref S[1416], ((-J.N(u_391)) * 1.4d), ((-J.N(u_391)) * 0.2d));
_ = J.M(ctx_387, N.lineTo, ref S[1417], (J.N(u_391) * 1.4d), ((-J.N(u_391)) * 0.2d));
_ = J.M(ctx_387, N.lineTo, ref S[1418], (J.N(u_391) * 0.9d), (J.N(u_391) * 0.8d));
_ = J.M(ctx_387, N.lineTo, ref S[1419], ((-J.N(u_391)) * 0.9d), (J.N(u_391) * 0.8d));
_ = J.M(ctx_387, N.closePath, ref S[1420]);
_ = J.M(ctx_387, N.fill, ref S[1421]);
_ = J.M(ctx_387, N.stroke, ref S[1422]);
_ = J.M(ctx_387, N.beginPath, ref S[1423]);
_ = J.M(ctx_387, N.moveTo, ref S[1424], 0d, ((-J.N(u_391)) * 0.2d));
_ = J.M(ctx_387, N.lineTo, ref S[1425], 0d, ((-J.N(u_391)) * 1.6d));
_ = J.M(ctx_387, N.lineTo, ref S[1426], (J.N(u_391) * 0.9d), ((-J.N(u_391)) * 0.5d));
_ = J.M(ctx_387, N.closePath, ref S[1427]);
_ = J.M(ctx_387, N.fill, ref S[1428]);
_ = J.M(ctx_387, N.stroke, ref S[1429]);
} else if (J.Eq(J.Get(m_390, N.kind, ref S[1430]), (Val)("ray"))) { _ = J.Set(ctx_387, N.fillStyle, ref S[1431], "#5fd0ff");
_ = J.Set(ctx_387, N.strokeStyle, ref S[1432], "#06202c");
_ = J.M(ctx_387, N.beginPath, ref S[1433]);
_ = J.M(ctx_387, N.moveTo, ref S[1434], 0d, ((-J.N(u_391)) * 0.8d));
_ = J.M(ctx_387, N.quadraticCurveTo, ref S[1435], (J.N(u_391) * 1.2d), ((-J.N(u_391)) * 0.5d), (J.N(u_391) * 1.7d), (J.N(u_391) * 0.5d));
_ = J.M(ctx_387, N.quadraticCurveTo, ref S[1436], (J.N(u_391) * 0.6d), (J.N(u_391) * 0.2d), 0d, (J.N(u_391) * 0.9d));
_ = J.M(ctx_387, N.quadraticCurveTo, ref S[1437], ((-J.N(u_391)) * 0.6d), (J.N(u_391) * 0.2d), ((-J.N(u_391)) * 1.7d), (J.N(u_391) * 0.5d));
_ = J.M(ctx_387, N.quadraticCurveTo, ref S[1438], ((-J.N(u_391)) * 1.2d), ((-J.N(u_391)) * 0.5d), 0d, ((-J.N(u_391)) * 0.8d));
_ = J.M(ctx_387, N.fill, ref S[1439]);
_ = J.M(ctx_387, N.stroke, ref S[1440]);
} else if (J.Eq(J.Get(m_390, N.kind, ref S[1441]), (Val)("next"))) { double r_399 = (J.N(u_391) * (1.7d + (J.N(pulse_392) * 0.5d)));
_ = J.M(ctx_387, N.beginPath, ref S[1442]);
{ double k_400 = 0d;
for (; (k_400 < 10d); k_400++) { { double a_401 = (((k_400 * Math.PI) / 5d) - (Math.PI / 2d));
double q_402 = (J.T((k_400 % 2d)) ? (r_399 * 0.45d) : r_399);
_ = J.M(ctx_387, N.lineTo, ref S[1443], (Lib.Cos(a_401) * q_402), (Lib.Sin(a_401) * q_402));
} } }
_ = J.M(ctx_387, N.closePath, ref S[1444]);
_ = J.Set(ctx_387, N.fillStyle, ref S[1445], "#ffe680");
_ = J.Set(ctx_387, N.shadowColor, ref S[1446], "#ffd040");
_ = J.Set(ctx_387, N.shadowBlur, ref S[1447], (J.N(u_391) * 2.5d));
_ = J.M(ctx_387, N.fill, ref S[1448]);
_ = J.Set(ctx_387, N.shadowBlur, ref S[1449], 0d);
_ = J.Set(ctx_387, N.strokeStyle, ref S[1450], "#3a2a00");
_ = J.M(ctx_387, N.stroke, ref S[1451]);
} else if (J.Eq(J.Get(m_390, N.kind, ref S[1452]), (Val)("shard"))) { double r_403 = (J.N(u_391) * 0.9d);
_ = J.M(ctx_387, N.beginPath, ref S[1453]);
{ double k_404 = 0d;
for (; (k_404 < 8d); k_404++) { { double a_405 = ((k_404 * Math.PI) / 4d);
double q_406 = (J.T((k_404 % 2d)) ? (r_403 * 0.4d) : r_403);
_ = J.M(ctx_387, N.lineTo, ref S[1454], (Lib.Cos(a_405) * q_406), (Lib.Sin(a_405) * q_406));
} } }
_ = J.M(ctx_387, N.closePath, ref S[1455]);
_ = J.Set(ctx_387, N.fillStyle, ref S[1456], "#ffe27a");
_ = J.Set(ctx_387, N.strokeStyle, ref S[1457], "#3a2a05");
_ = J.M(ctx_387, N.fill, ref S[1458]);
_ = J.M(ctx_387, N.stroke, ref S[1459]);
} else if (J.Eq(J.Get(m_390, N.kind, ref S[1460]), (Val)("sable"))) { _ = J.M(ctx_387, N.beginPath, ref S[1461]);
_ = J.M(ctx_387, N.arc, ref S[1462], 0d, 0d, (J.N(u_391) * 0.8d), 0d, 7d);
_ = J.Set(ctx_387, N.fillStyle, ref S[1463], "#ffd98a");
_ = J.Set(ctx_387, N.strokeStyle, ref S[1464], "#2a1a06");
_ = J.M(ctx_387, N.fill, ref S[1465]);
_ = J.M(ctx_387, N.stroke, ref S[1466]);
}












_ = J.M(ctx_387, N.restore, ref S[1467]);
return default(Val);
}
public static Val Atlas_26_drawSide(Val self) { Val s_408 = default(Val);
Val I_409 = default(Val);
Val G_407 = J.Get(self, N.G, ref S[1468]);
s_408 = J.Get(G_407, N.state, ref S[1469]);
I_409 = J.Get(self, N.ISLE, ref S[1470]);
bool here_410 = J.Eq(J.C(worldOfLevel_16, J.Get(G_407, N.level, ref S[1471])), J.Get(self, N.world, ref S[1472]));
_ = J.Set(self, N.side, ref S[1475], J.Add(J.Get(self, N.world, ref S[1473]), J.Get(self, N.lastKey, ref S[1474])));
_ = J.Set(__13("atlas-title"), N.textContent, ref S[1477], J.GetK(WORLD_NAME_14, J.Get(self, N.world, ref S[1476])));
Val isles_411 = J.M(Lib.Object_keys(I_409), N.filter, ref S[1478], J.F1((_138, id_417) => (Val)(J.Eq(J.C(worldOfLevel_16, id_417), J.Get(self, N.world, ref S[1479])))));
double awake_412 = J.Len(J.M(isles_411, N.filter, ref S[1480], J.F1((_139, id_418) => J.GetK(s_408, J.Get(J.GetK(I_409, id_418), N.flag, ref S[1481])))));
_ = J.Set(__13("atlas-sub"), N.innerHTML, ref S[1482], string.Concat("Hearts awake &nbsp;", J.S(awake_412), " / ", J.S(J.Len(isles_411))));
Val g_413 = (J.T(out Val t141, (Val)(here_410)) ? J.M(self, N.goals, ref S[1483], J.Get(G_407, N.level, ref S[1484])) : t141);
_ = J.Set(__13("atlas-list"), N.innerHTML, ref S[1492], (J.T(g_413) ? (string.Concat("<div class=\"tk-title\">You are on ", J.S(J.Get(g_413, N.title, ref S[1485])), "</div>") + J.S(J.M(self, N.rowsHtml, ref S[1486], g_413))) : ("<div class=\"tk-title\">Still asleep</div>" + J.S((J.T(out Val t143, J.M(J.M(J.M(isles_411, N.filter, ref S[1487], J.F1((_140, id_419) => (Val)(!J.T(J.GetK(s_408, J.Get(J.GetK(I_409, id_419), N.flag, ref S[1488])))))), N.map, ref S[1489], J.F1((_141, id_420) => (Val)(string.Concat("<div class=\"tk-row\"><i></i><b>", J.S(J.Get(J.GetK(I_409, id_420), N.name, ref S[1490])), "</b></div>")))), N.join, ref S[1491], "")) ? t143 : (Val)("<div class=\"tk-row done\"><i>&#10003;</i><b>All awake</b></div>"))))));
Val nx_414 = J.M(self, N.next, ref S[1493]);
if (J.T(nx_414)) { _ = J.Set(J.Tmp(out Val t144, __13("atlas-list")), N.innerHTML, ref S[1496], J.Add(J.Get(t144, N.innerHTML, ref S[1494]), (Val)(string.Concat("<div class=\"tk-next\"><span>Next</span>", J.S(J.Get(nx_414, N.t, ref S[1495])), "</div>"))));
}
Val key_415 = J.A(J.A("next", "Next"), J.A("lamp", "Goal"), J.A("lampdone", "Done"), J.A("heart", "Heartstone"), J.A("bloom", "Heart blossom trial"), J.A("spark", "Lost sparkling"), J.A("wisp", "Wisp to befriend"), J.A("cache", "Wayfarer's cache"), J.A("guard", "Guardian"), J.A("ship", "Sky-ship"), J.A("ferry", "Ferry stone"), J.A("sable", "Sable"), J.A("ray", "Loft the skyray"));
_ = J.Set(__13("atlas-key"), N.innerHTML, ref S[1499], J.M(J.M(key_415, N.map, ref S[1497], J.F1((_142, p142_0) => { Val k_421 = J.At(p142_0, 0d);
Val t_422 = J.At(p142_0, 1d);
return (Val)(string.Concat(new string[] { "<div class=\"key\"><canvas data-k=\"", J.S(k_421), "\" width=\"40\" height=\"40\"></canvas>", J.S(t_422), "</div>" })); })), N.join, ref S[1498], ""));
{ Arr t146 = J.It(J.M(__13("atlas-key"), N.querySelectorAll, ref S[1500], "canvas")); for (int it146 = 0; it146 < t146.n; it146++) { Val c_423 = t146.a[it146];
{ Val k_424 = J.Get(J.Get(c_423, N.dataset, ref S[1501]), N.k, ref S[1502]);
Val ctx_425 = J.M(c_423, N.getContext, ref S[1503], "2d");
_ = J.M(self, N.mark, ref S[1504], ctx_425, 20d, 20d, J.O(L23, (J.Eq(k_424, (Val)("lampdone")) ? (Val)("lamp") : k_424), J.Eq(k_424, (Val)("lampdone")), "#ff9a4a"), 8d, 1d);
} } }
bool more_416 = (J.Len(J.M(self, N.worldsKnown, ref S[1506])) > 1d);
_ = J.Set(__13("atlas-help"), N.innerHTML, ref S[1507], ((more_416 ? "<span class=\"btn\">LB</span> <span class=\"btn\">RB</span> other worlds &nbsp; " : "") + string.Concat("<span class=\"btn b\">B</span> or ", M_ui.VIEW_BTN_4, " close")));
return default(Val);
}
public static Val __13(string id_27) => J.M(Lib.g_document, N.getElementById, ref S[1508], id_27);
public static Val sum_25(Val a_28) => J.M((J.T(out Val t148, a_28) ? t148 : J.A()), N.reduce, ref S[1509], J.F2((_145, x_29, y_30) => J.Add(x_29, (Val)((J.T(y_30) ? 1d : 0d)))), 0d);
}
}

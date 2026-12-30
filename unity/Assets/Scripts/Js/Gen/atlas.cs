// Written by unity/tools/translate from src/atlas.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_atlas {
static readonly Site[] S = new Site[1516];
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
worldOfLevel_16 = M_world.worldKey_172_v;
TINT_17 = J.O(L1, J.A(168d, 206d, 96d), J.A(122d, 128d, 188d), J.A(226d, 150d, 140d), J.A(92d, 160d, 206d), J.A(226d, 176d, 84d), J.A(126d, 196d, 106d), J.A(140d, 206d, 92d), J.A(92d, 190d, 176d), J.A(184d, 216d, 138d), J.A(150d, 126d, 206d), J.A(200d, 184d, 232d), J.A(222d, 104d, 60d), J.A(230d, 132d, 64d), J.A(214d, 150d, 96d), J.A(200d, 92d, 70d), J.A(222d, 238d, 255d), J.A(204d, 162d, 96d), J.A(232d, 212d, 154d));
ROAD_TINT_18 = J.A(150d, 200d, 226d);
LABEL_19 = J.O(L2, "The Long Downs", "Hollin End", "Morrow Fair", "The Lantern Sea", "Highwick", "Lantern Rest", "Hall of Worlds");
TASK_20 = J.O(L3, "Take the piece of the sun from the tower", "Get the piece out of the spring", "Shake the piece out of the great bell", "Break the dark dome", "Seal the ash vents", "Light the forges", "Ring the glass bells", "Douse the ember nests", "Light the watchfires", "Wind the clocks", "Sound the conch shrines", "Open the sunflowers", "Light the moon beacons", "Wake the sundials", "Strike the lightning rods", "Light the prism lamps", "Light the echo lamps", "Light the glowcaps", "Light the pearl lamps", "Light the brass lamps", "Ring the gongs", "Light the beacons", "Light the beacons", "Light the beacons", "Light the beacons", "Fill the folds", "Light the beacons", "Light the beacons", "Light the kilns", "Light the beacons", "Light the stage lanterns", "Light the frost lanterns", "Light the lanterns");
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
Val title_41 = (J.T(out Val t8, (J.T(out Val t9, J.GetK(LABEL_19, level_35)) ? t9 : (J.NN(out Val t10, J.GetK(I_38, level_35)) ? J.Get(t10, N.name, ref S[57]) : default(Val)))) ? t8 : ((J.Eq(level_35, (Val)("sun")) || J.Eq(level_35, (Val)("shell"))) ? (Val)("The Sun") : level_35));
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
if (((J.T(J.Get(G_36, N.story, ref S[81])) && J.T(J.GetK(s_37, (J.NN(out Val t15, J.GetK(I_38, level_35)) ? J.Get(t15, N.flag, ref S[82]) : default(Val))))) && J.T(J.GetK(M_story.PAGES_15, level_35)))) { _ = row_40((Val)("page"), (Val)("Read the page by the heartstone"), (Val)((J.T(J.GetK(J.Get(J.Get(J.Get(G_36, N.story, ref S[83]), N.S, ref S[84]), N.pages, ref S[85]), level_35)) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("dusk")) && !J.T(J.Get(J.Get(G_36, N.glim, ref S[86]), N.taken, ref S[87])))) { _ = row_40((Val)("lights"), (Val)("Lights with you"), (Val)(Lib.Min(100d, J.N(J.Get(J.Get(G_36, N.glim, ref S[88]), N.n, ref S[89])))), 100d);
}
if ((J.Eq(level_35, (Val)("mist")) && J.T(J.Get(s_37, N.heart2, ref S[90])))) { _ = row_40((Val)("go:reed"), (Val)("Find where the fish came from"), (Val)((J.T((J.NN(out Val t16, J.Get(s_37, N.reed, ref S[91])) ? J.Get(t16, N.met, ref S[92]) : default(Val))) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("gale")) && J.T(J.Get(s_37, N.heart4, ref S[93])))) { _ = row_40((Val)("go:down"), (Val)("Find out who's calling from the hills"), (Val)((J.T((J.NN(out Val t17, J.Get(s_37, N.down, ref S[94])) ? J.Get(t17, N.met, ref S[95]) : default(Val))) ? 1d : 0d)), default(Val));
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
Val I_103 = default(Val);
Val lv_104 = default(Val);
Val pl_105 = default(Val);
Val M_110 = default(Val);
G_101 = J.Get(self, N.G, ref S[318]);
Val s_102 = J.Get(G_101, N.state, ref S[319]);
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
if (J.T(mi_126)) { return J.O(L12, string.Concat("There are still jobs to do on ", J.S(J.Get(J.GetK(I_103, mi_126), N.name, ref S[369]))), Val.Null, mi_126);
}
Val gd_127 = J.M(J.Get(J.Get(G_101, N.guardians, ref S[370]), N.all, ref S[371]), N.find, ref S[372], J.F1((_47, g_131) => (Val)(!J.T(J.Get(g_131, N.dead, ref S[373])))));
if (J.T(gd_127)) { return J.O(L14, string.Concat(J.S(J.Add(J.M(J.At(J.Get(gd_127, N.name, ref S[374]), 0d), N.toUpperCase, ref S[375]), J.M(J.Get(gd_127, N.name, ref S[376]), N.slice, ref S[377], 1d))), " still waits on ", J.S(J.Get(J.GetK(I_103, J.Get(gd_127, N.isle, ref S[378])), N.name, ref S[379]))), (J.Eq(lv_104, J.Get(gd_127, N.isle, ref S[380])) ? J.Get(gd_127, N.home, ref S[381]) : Val.Null));
}
double left_128 = (J.Len(J.Get(J.Get(G_101, N.quests, ref S[382]), N.all, ref S[383])) - J.N(J.M(J.Get(G_101, N.quests, ref S[384]), N.count, ref S[385])));
if (J.T(left_128)) { return J.O(L14, string.Concat(J.S(left_128), " heart blossoms still sleep"), Val.Null);
}
return Val.Null;
}
if (!J.T(J.Len(J.Get(s_102, N.wisps, ref S[386])))) { return J.O(L14, "Say hello to the little light by Sable's cottage", J.Get(J.Get(J.Get(J.Get(G_101, N.wisps, ref S[387]), N.ember, ref S[388]), N.obj, ref S[389]), N.position, ref S[390]));
}
if (!J.T(J.Get(s_102, N.heart, ref S[391]))) { { Arr t32 = J.It(J.Get(WISP_ON_23, N.main, ref S[392])); for (int it32 = 0; it32 < t32.n; it32++) { Val k_132 = t32.a[it32];
{ if ((!J.T(J.M(J.Get(s_102, N.wisps, ref S[393]), N.includes, ref S[394], k_132)) && J.Eq(lv_104, (Val)("main")))) { return J.O(L14, "A Gale wisp is hiding on Emberfall's hill", J.Get(J.Get(J.GetK(J.Get(G_101, N.wisps, ref S[395]), k_132), N.obj, ref S[396]), N.position, ref S[397]));
}
} } }
return isle_108((Val)("main"), "Cross the bridge to Emberfall", J.Get(J.Get(J.Get(G_101, N.heartOf, ref S[398]), N.main, ref S[399]), N.pos, ref S[400]));
}
if (((J.N(J.M(J.Get(G_101, N.road, ref S[403]), N.waiting, ref S[404])) > 0d) && (J.T(J.M(J.A("home", "main", "wick"), N.includes, ref S[405], lv_104)) || !J.T(J.Get(s_102, N.lighthouse, ref S[406]))))) { return (J.Eq(lv_104, (Val)("home")) ? J.O(L14, "Put the piece in the lighthouse", J.Get(J.Get(G_101, N.road, ref S[407]), N.door, ref S[408])) : J.O(L14, "Take the piece of the sun home to Sable", J.Get(J.Get(G_101, N.keeper, ref S[409]), N.pos, ref S[410])));
}
if ((J.Eq(J.Get(J.Get(J.Get(G_101, N.road, ref S[411]), N.S, ref S[412]), N.lantern, ref S[413]), (Val)(1d)) && J.Eq(lv_104, (Val)("home")))) { return J.O(L14, "Hang Lark's lantern in the lighthouse", J.Get(J.Get(G_101, N.road, ref S[414]), N.door, ref S[415]));
}
if (!J.T(J.Get(s_102, N.lighthouse, ref S[416]))) { return J.O(L14, "Talk to Sable", J.Get(J.Get(G_101, N.keeper, ref S[417]), N.pos, ref S[418]));
}
if (((!J.T((J.NN(out Val t33, J.Get(s_102, N.wick, ref S[419])) ? J.Get(t33, N.night, ref S[420]) : default(Val))) && !J.T(J.Get(s_102, N.heart2, ref S[421]))) && !J.Eq(lv_104, (Val)("mist")))) { return J.O(L12, "Fly the balloon to Highwick", J.Get(J.Get(J.Get(J.Get(G_101, N.lands, ref S[422]), N.wick, ref S[423]), N.balloon, ref S[424]), N.pos, ref S[425]), "main");
}
if (!J.T(J.M(J.Get(s_102, N.wisps, ref S[426]), N.includes, ref S[427], "tide"))) { return (J.Eq(lv_104, (Val)("mist")) ? J.O(L14, "A Tide wisp is waiting on Mistmere", J.Get(J.Get(J.Get(J.Get(G_101, N.wisps, ref S[428]), N.tide, ref S[429]), N.obj, ref S[430]), N.position, ref S[431])) : J.O(L14, "Ride the ferry stone to Mistmere", ferry_109));
}
if ((J.Eq(lv_104, (Val)("gale")) && !J.T(J.M(J.Get(s_102, N.wisps, ref S[432]), N.includes, ref S[433], "terra")))) { return J.O(L14, "A Terra wisp is hiding on Galecrest", J.Get(J.Get(J.Get(J.Get(G_101, N.wisps, ref S[434]), N.terra, ref S[435]), N.obj, ref S[436]), N.position, ref S[437]));
}
{ Arr t34 = (kept1 ??= J.It(J.A("mist", "gale", "dusk"))); for (int it34 = 0; it34 < t34.n; it34++) { Val id_133 = t34.a[it34];
{ if (!J.T(J.GetK(s_102, J.Get(J.GetK(I_103, id_133), N.flag, ref S[438])))) { return isle_108(id_133, string.Concat("Ride the ferry stone to ", J.S(J.Get(J.GetK(I_103, id_133), N.name, ref S[439]))), ferry_109);
}
} } }
if (!J.T(J.Get(s_102, N.heart3, ref S[440]))) { return (J.Eq(lv_104, (Val)("hush")) ? J.O(L14, "Climb Hushpeak and face the Hush", J.Get(J.Get(G_101, N.heart3, ref S[441]), N.pos, ref S[442])) : J.O(L14, "Ride the ferry stone to Hushpeak", ferry_109));
}
if (J.T(J.Get(s_102, N.sunEnd, ref S[443]))) { return tail_111();
}
if (J.Eq(J.Get(J.Get(J.Get(G_101, N.story, ref S[444]), N.S, ref S[445]), N.told, ref S[446]), (Val)(0d))) { return J.M(J.Get(G_101, N.story, ref S[447]), N.next, ref S[448]);
}
if (!J.T(J.Get(W_106, N.cinder, ref S[449]))) { Val st_134 = J.Get(J.Get(G_101, N.wonders, ref S[450]), N.stones, ref S[451]);
double n_135 = J.Len(J.M(st_134, N.filter, ref S[452], J.F1((_48, q_136) => J.Get(q_136, N.lit, ref S[453]))));
if ((n_135 < 5d)) { return J.O(L14, string.Concat("Duskmoor's star stones are dark &nbsp;", J.S(n_135), " / 5"), near_107(J.M(st_134, N.map, ref S[454], J.F1((_49, q_137) => J.O(L9, J.Get(q_137, N.pos, ref S[455]), J.Get(q_137, N.lit, ref S[456]))))));
}
return J.O(L14, "Look through the old telescope on Duskmoor", J.Get(J.Get(G_101, N.wonders, ref S[457]), N.door, ref S[458]));
}
if (!J.T(J.Get(s_102, N.ship, ref S[459]))) { return J.O(L14, "Tell Sable what the telescope showed", J.Get(J.Get(G_101, N.keeper, ref S[460]), N.pos, ref S[461]));
}
Val sail_112(Val w_138) => J.O(L14, string.Concat("Sail the sky-ship to ", J.S(w_138)), (J.T(J.Get(J.Get(J.Get(G_101, N.voyage, ref S[462]), N.ship, ref S[463]), N.visible, ref S[464])) ? J.Get(J.Get(J.Get(G_101, N.voyage, ref S[465]), N.ship, ref S[466]), N.position, ref S[467]) : Val.Null));
if ((!J.Eq(J.C(worldOfLevel_16, lv_104), (Val)("cinder")) && !J.T(J.Get(s_102, N.heart6, ref S[468])))) { return sail_112((Val)("Cinderglass"));
}
if (!J.T(J.Get(s_102, N.heart6, ref S[469]))) { return isle_108((Val)("cinder"), "Return to the Cinderglass hub", J.Get(J.Get(J.Get(G_101, N.heartOf, ref S[470]), N.cinder, ref S[471]), N.pos, ref S[472]));
}
{ Arr t35 = J.It(M_world.CINDER_ISLES_34); for (int it35 = 0; it35 < t35.n; it35++) { Val id_139 = t35.a[it35];
{ if ((!J.Eq(id_139, (Val)("cinder")) && !J.T(J.GetK(s_102, J.Get(J.GetK(I_103, id_139), N.flag, ref S[473]))))) { return (!J.Eq(J.C(worldOfLevel_16, lv_104), (Val)("cinder")) ? sail_112((Val)("Cinderglass")) : isle_108(id_139, string.Concat("Follow the heat road to ", J.S(J.Get(J.GetK(I_103, id_139), N.name, ref S[474]))), J.Get(J.GetK(J.Get(G_101, N.heartOf, ref S[475]), id_139), N.pos, ref S[476])));
}
} } }
if ((J.T(J.M(M_world.SOLO_64, N.includes, ref S[477], lv_104)) && !J.T(J.GetK(s_102, J.Get(J.GetK(I_103, lv_104), N.flag, ref S[478]))))) { return isle_108(lv_104, "", Val.Null);
}
{ Arr t36 = (kept2 ??= J.It(J.A("rime", "clock", "tide"))); for (int it36 = 0; it36 < t36.n; it36++) { Val id_140 = t36.a[it36];
{ if (!J.T(J.GetK(s_102, J.Get(J.GetK(I_103, id_140), N.flag, ref S[479])))) { return sail_112(J.Get(J.GetK(I_103, id_140), N.name, ref S[480]));
}
} } }
{ Val q_141 = J.M(J.Get(G_101, N.story, ref S[481]), N.next, ref S[482]);
if (J.T(q_141)) { return q_141;
}
}
if (J.Eq(lv_104, (Val)("shell"))) { return J.M(J.Get(G_101, N.giant, ref S[483]), N.next, ref S[484]);
}
if (J.Eq(lv_104, (Val)("sun"))) { return (J.T((J.NN(out Val t37, J.Get(s_102, N.sun, ref S[485])) ? J.Get(t37, N.done, ref S[486]) : default(Val))) ? J.O(L14, "Give the light back", J.Get(J.Get(J.Get(G_101, N.sun, ref S[487]), N.heart, ref S[488]), N.pos, ref S[489])) : Val.Null);
}
{ Val q_142 = J.M(J.Get(G_101, N.road, ref S[490]), N.next, ref S[491]);
if ((J.T(q_142) && (J.N(J.Get(J.Get(J.Get(G_101, N.story, ref S[495]), N.S, ref S[496]), N.told, ref S[497])) < 3d))) { return J.O(L14, J.M(J.M(J.M(J.M((Val)(string.Concat("There's a piece of the sun on ", J.S(J.Get(q_142, N.name, ref S[498])))), N.replace, ref S[499], "on The", "in the"), N.replace, ref S[500], "on Morrow", "at Morrow"), N.replace, ref S[501], "on Hollin", "at Hollin"), N.replace, ref S[502], "on Highwick", "in Highwick"), Val.Null);
}
}
if (J.T(J.M(J.Get(G_101, N.story, ref S[503]), N.gateOpen, ref S[504]))) { return J.O(L14, "Sail into the sun", (J.T(J.Get(J.Get(J.Get(G_101, N.voyage, ref S[505]), N.ship, ref S[506]), N.visible, ref S[507])) ? J.Get(J.Get(J.Get(G_101, N.voyage, ref S[508]), N.ship, ref S[509]), N.position, ref S[510]) : Val.Null));
}
return tail_111();
}
public static Val Atlas_26_nearest(Val self, Val list_143) { Val p_144 = J.Get(J.Get(J.Get(self, N.G, ref S[511]), N.player, ref S[512]), N.pos, ref S[513]);
Val b_145 = Val.Null;
double bd_146 = 1000000000d;
{ Arr t38 = J.It((J.T(out Val t39, list_143) ? t39 : J.A())); for (int it38 = 0; it38 < t38.n; it38++) { Val q_147 = t38.a[it38];
{ Val a_148 = (J.T(out Val t40, J.Get(q_147, N.pos, ref S[514])) ? t40 : J.Get(q_147, N.p, ref S[515]));
if (!J.T(a_148)) { continue;
}
double d_149 = Lib.Hypot((J.Xn(a_148, ref S[516]) - J.Xn(p_144, ref S[517])), (J.Zn(a_148, ref S[518]) - J.Zn(p_144, ref S[519])));
if ((d_149 < bd_146)) { _ = (bd_146 = d_149);
_ = (b_145 = q_147);
}
} } }
return b_145;
}
public static Val Atlas_26_where(Val self, Val level_150, Val k_151) { Val G_152 = J.Get(self, N.G, ref S[520]);
Val M_153 = J.Get(G_152, N.missions, ref S[521]);
Val spot_154(Val q_157) => (J.T(q_157) ? (J.T(out Val t41, (J.T(out Val t42, J.Get(q_157, N.pos, ref S[522])) ? t42 : J.Get(q_157, N.p, ref S[523]))) ? t41 : Val.Null) : Val.Null);
Val isl_155(Val id_158) { Val i_159 = J.M(M_world.ISLANDS_128, N.find, ref S[524], J.F1((_55, q_160) => (Val)(J.Eq(J.Get(q_160, N.id, ref S[525]), id_158))));
return (J.T(i_159) ? J.O(L13, J.Get(i_159, N.cx, ref S[526]), J.Get(i_159, N.cz, ref S[527])) : Val.Null);
}
if (!J.T(k_151)) { return Val.Null;
}
if (J.T(J.M(k_151, N.startsWith, ref S[528], "wisp:"))) { return J.Get(J.Get(J.GetK(J.Get(G_152, N.wisps, ref S[529]), J.M(k_151, N.slice, ref S[530], 5d)), N.obj, ref S[531]), N.position, ref S[532]);
}
if (J.Eq(k_151, (Val)("go:wick"))) { return J.Get(J.Get(J.Get(J.Get(G_152, N.lands, ref S[533]), N.wick, ref S[534]), N.balloon, ref S[535]), N.pos, ref S[536]);
}
if (J.T(J.M(k_151, N.startsWith, ref S[537], "go:"))) { Val r_161 = J.M(M_world.ROADS_129, N.find, ref S[538], J.F1((_56, q_162) => (Val)(J.Eq(J.Get(q_162, N.to, ref S[539]), J.M(k_151, N.slice, ref S[540], 3d)))));
return (J.T(r_161) ? J.O(L13, J.Get(J.At(J.Get(r_161, N.islets, ref S[541]), 0d), N.cx, ref S[542]), J.Get(J.At(J.Get(r_161, N.islets, ref S[543]), 0d), N.cz, ref S[544])) : Val.Null);
}
if (J.T(J.M(k_151, N.startsWith, ref S[545], "folk-"))) { return spot_154(J.GetK(J.Get(J.Get(G_152, N.folk, ref S[546]), N.people, ref S[547]), J.M(k_151, N.slice, ref S[548], 5d)));
}
if (J.Eq(k_151, (Val)("blossoms"))) { return spot_154(J.M(self, N.nearest, ref S[549], J.M(J.Get(J.Get(G_152, N.quests, ref S[550]), N.all, ref S[551]), N.filter, ref S[552], J.F1((_57, q_163) => (Val)((J.Eq(J.Get(q_163, N.isle, ref S[553]), level_150) && !J.T(J.Get(q_163, N.taken, ref S[554]))))))));
}
if (J.Eq(k_151, (Val)("sparks"))) { return spot_154(J.M(self, N.nearest, ref S[555], J.M(J.Get(G_152, N.sparks, ref S[556]), N.filter, ref S[557], J.F1((_58, q_164) => (Val)((J.Eq(J.Get(q_164, N.isle, ref S[558]), level_150) && !J.T(J.Get(q_164, N.taken, ref S[559]))))))));
}
if (J.Eq(k_151, (Val)("chief"))) { return (J.T(out Val t45, J.GetK(J.Get(M_153, N.chiefAt, ref S[560]), level_150)) ? t45 : Val.Null);
}
if (J.Eq(k_151, (Val)("thief"))) { return (J.T(J.Get(M_153, N.thief, ref S[561])) ? J.Get(J.Get(M_153, N.thief, ref S[562]), N.pos, ref S[563]) : Val.Null);
}
if (J.Eq(k_151, (Val)("well"))) { return (J.T(out Val t46, (J.NN(out Val t47, J.Get(G_152, N.well, ref S[564])) ? J.Get(t47, N.entry, ref S[565]) : default(Val))) ? t46 : J.Get(J.Get(G_152, N.moon, ref S[566]), N.C, ref S[567]));
}
if (J.Eq(k_151, (Val)("ray"))) { return (J.T(out Val t48, J.Get(J.Get(G_152, N.ray, ref S[568]), N.pos, ref S[569])) ? t48 : Val.Null);
}
if (J.Eq(k_151, (Val)("lamps"))) { return (J.Eq(level_150, (Val)("sun")) ? J.Get(J.Get(J.Get(G_152, N.sun, ref S[570]), N.heart, ref S[571]), N.pos, ref S[572]) : spot_154(J.M(self, N.nearest, ref S[573], J.M(J.M(self, N.lamps, ref S[574], level_150), N.filter, ref S[575], J.F1((_59, q_165) => (Val)(!J.T(J.Get(q_165, N.done, ref S[576]))))))));
}
if ((J.Eq(k_151, (Val)("core")) || J.Eq(k_151, (Val)("give")))) { return J.Get(J.Get(J.Get(G_152, N.sun, ref S[577]), N.heart, ref S[578]), N.pos, ref S[579]);
}
if (J.Eq(level_150, (Val)("spire"))) { return isl_155((Val)("spire"));
}
if ((J.Eq(k_151, (Val)("heart")) || J.Eq(k_151, (Val)("page")))) { return (J.T(out Val t49, (J.NN(out Val t50, J.GetK(J.Get(G_152, N.heartOf, ref S[580]), level_150)) ? J.Get(t50, N.pos, ref S[581]) : default(Val))) ? t49 : Val.Null);
}
if ((J.Eq(k_151, (Val)("hush")) || (J.Eq(k_151, (Val)("climb")) && J.Eq(level_150, (Val)("hush"))))) { return J.Get(J.Get(G_152, N.heart3, ref S[582]), N.pos, ref S[583]);
}
if (J.Eq(k_151, (Val)("guard"))) { return (J.T(out Val t51, (J.NN(out Val t52, J.M(J.Get(J.Get(G_152, N.guardians, ref S[584]), N.all, ref S[585]), N.find, ref S[586], J.F1((_60, q_166) => (Val)(J.Eq(J.Get(q_166, N.isle, ref S[587]), level_150))))) ? J.Get(t52, N.home, ref S[588]) : default(Val))) ? t51 : Val.Null);
}
if (J.T(J.GetK(ISLET_22, k_151))) { return isl_155(J.GetK(ISLET_22, k_151));
}
Val L_156 = J.Get(G_152, N.lands, ref S[589]);
if (J.Eq(level_150, (Val)("wick"))) { Val w_167 = J.Get(L_156, N.wick, ref S[590]);
return (J.Eq(k_151, (Val)("pig")) ? J.Get(J.Get(w_167, N.pig, ref S[591]), N.pos, ref S[592]) : (J.Eq(k_151, (Val)("flour")) ? J.Get(J.At(J.Get(J.Get(w_167, N.balloon, ref S[593]), N.moor, ref S[594]), 2d), N.pos, ref S[595]) : (J.Eq(k_151, (Val)("seek")) ? J.Get(J.Get(J.Get(w_167, N.a, ref S[596]), N.fitch, ref S[597]), N.pos, ref S[598]) : (J.Eq(k_151, (Val)("derby")) ? J.Get(J.Get(J.Get(w_167, N.a, ref S[599]), N.gus, ref S[600]), N.pos, ref S[601]) : (J.Eq(k_151, (Val)("night")) ? J.Get(w_167, N.bellAt, ref S[602]) : spot_154(J.M(self, N.nearest, ref S[603], J.M(J.Get(w_167, N.homes, ref S[604]), N.filter, ref S[605], J.F1((_61, q_168) => (Val)(!J.T(J.Get(J.Get(q_168, N.lamp, ref S[606]), N.lit, ref S[607]))))))))))));
}
if (J.Eq(level_150, (Val)("reed"))) { Val w_169 = J.Get(L_156, N.reed, ref S[608]);
return (J.Eq(k_151, (Val)("boats")) ? spot_154(J.M(self, N.nearest, ref S[609], J.M(J.Get(w_169, N.lost, ref S[610]), N.filter, ref S[611], J.F1((_62, q_170) => (Val)(J.Eq(J.Get(q_170, N.state, ref S[612]), (Val)("adrift"))))))) : (J.Eq(k_151, (Val)("race")) ? J.Get(J.Get(J.Get(w_169, N.a, ref S[613]), N.cobb, ref S[614]), N.pos, ref S[615]) : (J.Eq(k_151, (Val)("eel")) ? J.Get(w_169, N.top, ref S[616]) : J.Get(w_169, N.wp, ref S[617]))));
}
if (J.Eq(level_150, (Val)("down"))) { Val w_171 = J.Get(L_156, N.down, ref S[618]);
return (J.Eq(k_151, (Val)("kites")) ? J.Get(J.At(J.Get(w_171, N.kites, ref S[619]), 0d), N.p, ref S[620]) : (J.Eq(k_151, (Val)("mole")) ? J.Get(J.Get(w_171, N.mo, ref S[621]), N.p, ref S[622]) : J.Get(J.Get(w_171, N.hare, ref S[623]), N.pos, ref S[624])));
}
if (J.Eq(level_150, (Val)("holl"))) { Val w_172 = default(Val);
w_172 = J.Get(L_156, N.holl, ref S[625]);
return (J.Eq(k_151, (Val)("juniper")) ? J.Get(J.Get(w_172, N.nine, ref S[626]), N.pos, ref S[627]) : (J.Eq(k_151, (Val)("land")) ? J.Get(J.Get(w_172, N.lo, ref S[628]), N.p, ref S[629]) : (J.Eq(k_151, (Val)("privy")) ? J.Get(J.Get(w_172, N.pr, ref S[630]), N.p, ref S[631]) : spot_154(J.M(self, N.nearest, ref S[632], J.M(J.Get(w_172, N.houses, ref S[633]), N.filter, ref S[634], J.F1((_63, q_173) => (Val)(!J.T(J.GetK(J.Get(J.Get(w_172, N.S, ref S[635]), N.home, ref S[636]), J.Get(q_173, N.i, ref S[637])))))))))));
}
if (J.Eq(level_150, (Val)("fair"))) { Val w_174 = J.Get(L_156, N.fair, ref S[638]);
return (J.Eq(k_151, (Val)("dip")) ? J.Get(w_174, N.stnAt, ref S[639]) : (J.Eq(k_151, (Val)("jelly")) ? J.Get(w_174, N.gp, ref S[640]) : (J.Eq(k_151, (Val)("strong")) ? J.Get(w_174, N.sp, ref S[641]) : J.Get(w_174, N.rp, ref S[642]))));
}
return Val.Null;
}
public static Val Atlas_26_clueKey(Val self, Val level_175, Val k_176) { if (!J.Eq(k_176, (Val)("blossoms"))) { return (Val)(((J.S(level_175) + ":") + J.S(k_176)));
}
Val b_177 = J.M(self, N.nearest, ref S[643], J.M(J.Get(J.Get(J.Get(self, N.G, ref S[644]), N.quests, ref S[645]), N.all, ref S[646]), N.filter, ref S[647], J.F1((_65, q_178) => (Val)((J.Eq(J.Get(q_178, N.isle, ref S[648]), level_175) && !J.T(J.Get(q_178, N.taken, ref S[649])))))));
return (Val)(((J.S(level_175) + ":b:") + J.S((J.T(b_177) ? J.Get(b_177, N.id, ref S[650]) : (Val)("")))));
}
public static Val Atlas_26_asked(Val self, Val level_179, Val k_180) { return (J.T(out Val t54, J.GetK((J.T(out Val t55, J.Get(J.Get(J.Get(self, N.G, ref S[651]), N.state, ref S[652]), N.clues, ref S[653])) ? t55 : (Val)J.O0()), J.M(self, N.clueKey, ref S[654], level_179, k_180))) ? t54 : (Val)(0d));
}
public static Val Atlas_26_ask(Val self, Val level_181, Val k_182) { Val c_183 = J.Set(J.Get(J.Get(self, N.G, ref S[660]), N.state, ref S[661]), N.clues, ref S[662], (J.T(out Val t57, J.Get(J.Get(J.Get(self, N.G, ref S[657]), N.state, ref S[658]), N.clues, ref S[659])) ? t57 : (Val)J.O0()));
Val n_184 = J.M(self, N.clueKey, ref S[663], level_181, k_182);
if ((J.N((J.T(out Val t59, J.GetK(c_183, n_184)) ? t59 : (Val)(0d))) >= 2d)) { return default(Val);
}
_ = J.SetK(c_183, n_184, J.Add((J.T(out Val t60, J.GetK(c_183, n_184)) ? t60 : (Val)(0d)), (Val)(1d)));
_ = M_audio.sfx_20((Val)(((J.N(J.GetK(c_183, n_184)) > 1d) ? "chime" : "talk")), 1d);
_ = J.M(J.Get(self, N.G, ref S[664]), N.save, ref S[665]);
return default(Val);
}
public static Val Atlas_26_tasks(Val self) { Val G_185 = default(Val);
Val level_186 = default(Val);
G_185 = J.Get(self, N.G, ref S[666]);
level_186 = J.Get(G_185, N.level, ref S[667]);
Val g_187 = J.M(self, N.goals, ref S[668], level_186);
if (!J.T(g_187)) { return J.O(L15, "Tasks", J.A());
}
Val left_188 = J.M(self, N.order, ref S[669], level_186, J.M(J.Get(g_187, N.rows, ref S[670]), N.filter, ref S[671], J.F1((_69, r_189) => (Val)(J.Lt(J.Get(r_189, N.n, ref S[674]), J.Get(r_189, N.of, ref S[675]))))));
return J.O(L16, J.Get(g_187, N.title, ref S[676]), (J.Len(J.Get(g_187, N.rows, ref S[677])) - J.Len(left_188)), J.M(left_188, N.map, ref S[678], J.F1((_70, r_190) => J.O(L17, J.F0((_71) => (Val)(string.Concat(J.S(J.Get(r_190, N.t, ref S[679])), ((J.N(J.Get(r_190, N.of, ref S[681])) > 1d) ? string.Concat(new string[] { " &nbsp;<small>", J.S(J.Get(r_190, N.n, ref S[682])), " / ", J.S(J.Get(r_190, N.of, ref S[683])), "</small>" }) : "")))), true, J.F0((_72) => J.M(self, N.ask, ref S[684], level_186, J.Get(r_190, N.k, ref S[685]))), J.F0((_73) => { Val n_191 = J.M(self, N.asked, ref S[686], level_186, J.Get(r_190, N.k, ref S[687]));
Val c_192 = M_clues.clueFor_4(level_186, J.Get(r_190, N.k, ref S[688]), G_185, self);
Val at_193 = (J.T(out Val t61, (Val)((J.N(n_191) > 1d))) ? J.M(self, N.where, ref S[689], level_186, J.Get(r_190, N.k, ref S[690])) : t61);
return (Val)((((string.Concat("<div class=\"pg-h\">", J.S(J.Get(r_190, N.t, ref S[691])), "</div>") + (J.T(n_191) ? string.Concat("<div class=\"clue\"><b>Sable</b>", J.S(J.At(c_192, 0d)), "</div>") : "")) + ((J.N(n_191) > 1d) ? string.Concat("<div class=\"clue\">", J.S(J.At(c_192, 1d)), "</div>") : "")) + ((J.N(n_191) > 1d) ? (J.T(at_193) ? "<div class=\"pg-foot\">There's a circle on your map where you should look.</div>" : "") : string.Concat("<div class=\"clue-ask\"><span class=\"btn a\">A</span> ", (J.T(n_191) ? "Ask her to be a bit clearer" : "Ask Sable for a clue"), "</div>"))));
})))));
}
public static Val Atlas_26_order(Val self, Val level_194, Val rows_195) { Val p_196 = default(Val);
Val d_197 = default(Val);
Val main_198 = default(Val);
p_196 = J.Get(J.Get(J.Get(self, N.G, ref S[692]), N.player, ref S[693]), N.pos, ref S[694]);
d_197 = Lib.New_Map();
_ = J.M(rows_195, N.forEach, ref S[695], J.F2((_75, r_199, i_200) => { Val w_201 = J.M(self, N.where, ref S[696], level_194, J.Get(r_199, N.k, ref S[697]));
_ = J.M(d_197, N.set, ref S[698], r_199, ((J.T(w_201) ? Lib.Hypot((J.Xn(w_201, ref S[699]) - J.Xn(p_196, ref S[700])), (J.Zn(w_201, ref S[701]) - J.Zn(p_196, ref S[702]))) : 400d) + (J.N(i_200) * 0.01d)));
return default(Val);
}));
main_198 = J.M(rows_195, N.find, ref S[703], J.F1((_76, r_202) => J.M(MAIN_21, N.includes, ref S[704], J.Get(r_202, N.k, ref S[705]))));
return J.M(J.M(rows_195, N.slice, ref S[706]), N.sort, ref S[707], J.F2((_77, a_203, b_204) => (Val)((J.T(out double t62, ((J.Eq(b_204, main_198) ? 1d : 0d) - (J.Eq(a_203, main_198) ? 1d : 0d))) ? t62 : (J.N(J.M(d_197, N.get, ref S[708], a_203)) - J.N(J.M(d_197, N.get, ref S[709], b_204)))))));
}
public static Val Atlas_26_short(Val self, Val level_205, Val rows_206) { Val t_207 = default(Val);
Val by_209 = default(Val);
Val keep_210 = default(Val);
t_207 = J.Get(J.Get(self, N.G, ref S[710]), N.time, ref S[711]);
Val left_208 = J.M(self, N.order, ref S[712], level_205, J.M(rows_206, N.filter, ref S[713], J.F1((_79, r_211) => (Val)(J.Lt(J.Get(r_211, N.n, ref S[716]), J.Get(r_211, N.of, ref S[717]))))));
if (!J.Eq(J.Get(self, N.shownOn, ref S[718]), level_205)) { _ = J.Set(self, N.shownOn, ref S[719], level_205);
_ = J.Set(self, N.shown, ref S[720], J.A());
_ = J.Set(self, N.sortT, ref S[721], 0d);
}
by_209 = Lib.New_Map(J.M(rows_206, N.map, ref S[722], J.F1((_80, r_212) => J.A(J.Get(r_212, N.k, ref S[723]), r_212))));
keep_210 = J.M(J.Get(self, N.shown, ref S[724]), N.filter, ref S[725], J.F1((_81, q_213) => J.M(by_209, N.has, ref S[726], J.Get(q_213, N.k, ref S[727]))));
{ Arr t63 = J.It(keep_210); for (int it63 = 0; it63 < t63.n; it63++) { Val q_214 = t63.a[it63];
{ Val r_215 = J.M(by_209, N.get, ref S[728], J.Get(q_214, N.k, ref S[729]));
if (J.Ge(J.Get(r_215, N.n, ref S[732]), J.Get(r_215, N.of, ref S[733]))) { if (!J.T(J.Get(q_214, N.end, ref S[734]))) { _ = J.Set(q_214, N.end, ref S[735], J.Add(t_207, (Val)(4d)));
}
} else { _ = J.Set(q_214, N.end, ref S[736], 0d);
}
} } }
_ = (keep_210 = J.M(keep_210, N.filter, ref S[737], J.F1((_82, q_216) => (Val)((!J.T(J.Get(q_216, N.end, ref S[738])) || J.Lt(t_207, J.Get(q_216, N.end, ref S[740])))))));
if (J.Ge(t_207, J.Get(self, N.sortT, ref S[742]))) { Val want_217 = default(Val);
_ = J.Set(self, N.sortT, ref S[743], J.Add(t_207, (Val)(12d)));
want_217 = J.M(J.M(left_208, N.slice, ref S[744], 0d, 3d), N.map, ref S[745], J.F1((_83, r_218) => J.Get(r_218, N.k, ref S[746])));
_ = (keep_210 = J.M(keep_210, N.filter, ref S[747], J.F1((_84, q_219) => (J.T(out Val t65, J.Get(q_219, N.end, ref S[748])) ? t65 : J.M(want_217, N.includes, ref S[749], J.Get(q_219, N.k, ref S[750]))))));
}
{ Arr t66 = J.It(left_208); for (int it66 = 0; it66 < t66.n; it66++) { Val r_220 = t66.a[it66];
{ if ((J.Len(keep_210) >= 3d)) { break;
}
if (!J.T(J.M(keep_210, N.some, ref S[751], J.F1((_85, q_221) => (Val)(J.Eq(J.Get(q_221, N.k, ref S[752]), J.Get(r_220, N.k, ref S[753]))))))) { _ = J.M(keep_210, N.push, ref S[754], J.O(L18, J.Get(r_220, N.k, ref S[755]), 0d));
}
} } }
_ = J.Set(self, N.shown, ref S[756], keep_210);
return J.O(L19, J.M(keep_210, N.map, ref S[757], J.F1((_86, q_222) => J.M(by_209, N.get, ref S[758], J.Get(q_222, N.k, ref S[759])))), J.Len(J.M(left_208, N.filter, ref S[760], J.F1((_87, r_223) => (Val)(!J.T(J.M(keep_210, N.some, ref S[761], J.F1((_88, q_224) => (Val)(J.Eq(J.Get(q_224, N.k, ref S[762]), J.Get(r_223, N.k, ref S[763])))))))))));
}
public static Val Atlas_26_near(Val self, Val p_225) { Val q_226 = M_world.surfaceAt_137(J.X(p_225, ref S[764]), J.Z(p_225, ref S[765]));
return (J.T(q_226) ? M_world.LEVEL_OF_132(J.Get(q_226, N.id, ref S[766])) : Val.Null);
}
public static Val Atlas_26_lampsDone(Val self, Val id_227) { Val s_228 = J.Get(J.Get(self, N.G, ref S[767]), N.state, ref S[768]);
if (J.T((J.NN(out Val t67, J.GetK(J.Get(self, N.ISLE, ref S[769]), id_227)) ? J.Get(t67, N.lampKey, ref S[770]) : default(Val)))) { return sum_25(J.GetK(s_228, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[771]), id_227), N.lampKey, ref S[772])));
}
if (J.Eq(id_227, (Val)("cinder"))) { return sum_25((J.NN(out Val t68, J.Get(s_228, N.cinder, ref S[773])) ? J.Get(t68, N.vents, ref S[774]) : default(Val)));
}
if (J.In(id_227, J.O(L10, 1d, 1d, 1d))) { return sum_25((J.NN(out Val t69, J.Get(s_228, N.cisles, ref S[775])) ? J.GetK(t69, J.GetK(J.O(L10, "forge", "bells", "nests"), id_227)) : default(Val)));
}
return sum_25((J.NN(out Val t70, J.GetK(s_228, id_227)) ? J.GetK(t70, J.GetK(J.O(L20, "fires", "clocks", "shrines", "flowers", "beacons", "dials", "rods", "lamps", "lamps", "lamps", "lamps", "lamps", "gongs", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps"), id_227)) : default(Val)));
}
public static Val Atlas_26_rowsHtml(Val self, Val g_229) { return J.M(J.M(J.Get(g_229, N.rows, ref S[776]), N.map, ref S[777], J.F1((_92, r_230) => { bool done_231 = J.Ge(J.Get(r_230, N.n, ref S[780]), J.Get(r_230, N.of, ref S[781]));
return (Val)(string.Concat(new string[] { "<div class=\"tk-row", (done_231 ? " done" : ""), "\"><i>", (done_231 ? "&#10003;" : ""), "</i><b>", J.S(J.Get(r_230, N.t, ref S[782])), "</b>", ((J.N(J.Get(r_230, N.of, ref S[784])) > 1d) ? string.Concat(new string[] { "<span>", J.S(J.Get(r_230, N.n, ref S[785])), " / ", J.S(J.Get(r_230, N.of, ref S[786])), "</span>" }) : ""), "</div>" }));
})), N.join, ref S[787], "");
}
public static Val Atlas_26_update(Val self, Val dt_232, Val show_233) { Val was_242 = default(Val);
Val G_234 = J.Get(self, N.G, ref S[788]);
Val on_235 = (J.T(out Val t71, (J.T(out Val t72, show_233) ? (Val)(!J.Eq((J.NN(out Val t73, J.Get(J.Get(G_234, N.state, ref S[789]), N.opt, ref S[790])) ? J.Get(t73, N.track, ref S[791]) : default(Val)), (Val)(0d))) : t72)) ? (Val)(!J.T(J.Get(self, N.open, ref S[792]))) : t71);
_ = J.M(J.Get(J.Get(self, N.tk, ref S[793]), N.classList, ref S[794]), N.toggle, ref S[795], "hidden", !J.T(on_235));
if (!J.T(on_235)) { return default(Val);
}
if ((J.Set(self, N.t, ref S[799], (J.N(J.Get(self, N.t, ref S[798])) - J.N(dt_232))) > 0d)) { return default(Val);
}
_ = J.Set(self, N.t, ref S[800], 0.25d);
Val g_236 = J.M(self, N.goals, ref S[801], J.Get(G_234, N.level, ref S[802]));
if (!J.T(g_236)) { return default(Val);
}
Val nx_237 = J.M(self, N.next, ref S[803]);
Val nt_238 = ((J.T(nx_237) && !J.Eq(J.Get(nx_237, N.lv, ref S[804]), J.Get(G_234, N.level, ref S[805]))) ? J.Get(nx_237, N.t, ref S[806]) : (Val)(""));
Val sh_239 = J.M(self, N.@short, ref S[807], J.Get(G_234, N.level, ref S[808]), J.Get(g_236, N.rows, ref S[809]));
double more_240 = J.Gn(sh_239, N.more, ref S[810]);
_ = J.Set(g_236, N.rows, ref S[812], J.Get(sh_239, N.rows, ref S[811]));
Val key_241 = J.Add(J.Get(g_236, N.title, ref S[813]), Lib.JSON_stringify(J.Get(g_236, N.rows, ref S[814])));
if (((J.Eq(key_241, J.Get(self, N.lastKey, ref S[815])) && J.Eq(nt_238, J.Get(self, N.lastNext, ref S[816]))) && (more_240 == J.Gn(self, N.lastMore, ref S[817])))) { return default(Val);
}
_ = J.Set(self, N.lastNext, ref S[818], nt_238);
_ = J.Set(self, N.lastMore, ref S[819], more_240);
was_242 = ((J.T(J.Get(self, N.lastKey, ref S[820])) && J.T(J.M(J.Get(self, N.lastKey, ref S[821]), N.startsWith, ref S[822], J.Get(g_236, N.title, ref S[823])))) ? Lib.JSON_parse(J.M(J.Get(self, N.lastKey, ref S[824]), N.slice, ref S[825], J.Len(J.Get(g_236, N.title, ref S[826])))) : Val.Null);
_ = J.Set(self, N.lastKey, ref S[827], key_241);
_ = J.Set(J.Get(self, N.tk, ref S[831]), N.innerHTML, ref S[832], (((string.Concat("<div class=\"tk-title\">", J.S(J.Get(g_236, N.title, ref S[829])), "</div>") + J.S(J.M(self, N.rowsHtml, ref S[830], g_236))) + (J.T(more_240) ? string.Concat("<div class=\"tk-more\">and ", J.S(more_240), " more</div>") : "")) + (J.T(nt_238) ? string.Concat("<div class=\"tk-next\"><span>Next</span>", J.S(nt_238), "</div>") : "")));
if (J.T(was_242)) { _ = J.M(J.Get(g_236, N.rows, ref S[833]), N.forEach, ref S[834], J.F2((_94, r_243, i_244) => { Val o_245 = J.M(was_242, N.find, ref S[835], J.F1((_95, q_246) => (Val)(J.Eq(J.Get(q_246, N.k, ref S[836]), J.Get(r_243, N.k, ref S[837])))));
if ((J.T(o_245) && J.Gt(J.Get(r_243, N.n, ref S[840]), J.Get(o_245, N.n, ref S[841])))) { if (J.NN(out Val t75, J.GetK(J.Get(J.Get(self, N.tk, ref S[842]), N.children, ref S[843]), J.Add(i_244, (Val)(1d))))) { _ = J.M(J.Get(t75, N.classList, ref S[844]), N.add, ref S[845], "pop"); }
}
return default(Val);
}));
}
return default(Val);
}
public static Val Atlas_26_worldsKnown(Val self) { Val w_247 = default(Val);
w_247 = (J.T(out Val t76, J.Get(J.Get(J.Get(self, N.G, ref S[846]), N.state, ref S[847]), N.wonders, ref S[848])) ? t76 : (Val)J.O0());
return J.M(WORLD_IDS_15, N.filter, ref S[849], J.F1((_97, id_248) => (J.T(out Val t77, (J.T(out Val t78, (Val)(J.Eq(id_248, (Val)("wisp")))) ? t78 : J.GetK(w_247, id_248))) ? t77 : (J.T(out Val t79, (Val)(J.Eq(id_248, (Val)("sun")))) ? J.Get(J.Get(J.Get(self, N.G, ref S[850]), N.state, ref S[851]), N.sunOpen, ref S[852]) : t79))));
}
public static Val Atlas_26_show(Val self) { _ = J.Set(self, N.open, ref S[853], true);
_ = J.Set(self, N.world, ref S[856], J.C(worldOfLevel_16, J.Get(J.Get(self, N.G, ref S[854]), N.level, ref S[855])));
_ = J.M(J.Get(J.Get(self, N.ov, ref S[857]), N.classList, ref S[858]), N.remove, ref S[859], "hidden");
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(self, N.draw, ref S[860], 0d);
return default(Val);
}
public static Val Atlas_26_hide(Val self) { _ = J.Set(self, N.open, ref S[861], false);
_ = J.M(J.Get(J.Get(self, N.ov, ref S[862]), N.classList, ref S[863]), N.add, ref S[864], "hidden");
return default(Val);
}
public static Val Atlas_26_tick(Val self, Val dt_249, Val input_250) { if ((((J.T(J.Get(J.Get(input_250, N.pressed, ref S[865]), N.map, ref S[866])) || J.T(J.Get(J.Get(input_250, N.pressed, ref S[867]), N.back, ref S[868]))) || J.T(J.Get(J.Get(input_250, N.pressed, ref S[869]), N.pause, ref S[870]))) || J.T(J.Get(J.Get(input_250, N.pressed, ref S[871]), N.confirm, ref S[872])))) { _ = J.M(self, N.hide, ref S[873]);
_ = M_audio.sfx_20((Val)("ui"), 1d);
return default(Val);
}
Val ws_251 = J.M(self, N.worldsKnown, ref S[874]);
if (((J.Len(ws_251) > 1d) && (J.T(J.Get(J.Get(input_250, N.pressed, ref S[875]), N.swap1, ref S[876])) || J.T(J.Get(J.Get(input_250, N.pressed, ref S[877]), N.swap2, ref S[878]))))) { double i_252 = J.N(J.M(ws_251, N.indexOf, ref S[879], J.Get(self, N.world, ref S[880])));
_ = J.Set(self, N.world, ref S[883], J.At(ws_251, ((i_252 + (J.T(J.Get(J.Get(input_250, N.pressed, ref S[881]), N.swap2, ref S[882])) ? 1d : (J.Len(ws_251) - 1d))) % J.Len(ws_251))));
_ = J.Set(self, N.side, ref S[884], Val.Null);
_ = M_audio.sfx_20((Val)("ui"), 1d);
}
_ = J.M(self, N.draw, ref S[885], dt_249);
return default(Val);
}
public static Val Atlas_26_land(Val self, Val world_253) { if (J.T(J.GetK(J.Get(self, N.lands, ref S[886]), world_253))) { return J.GetK(J.Get(self, N.lands, ref S[887]), world_253);
}
Val isl_254 = J.M(M_world.ISLANDS_128, N.filter, ref S[888], J.F1((_102, i_268) => (Val)(J.Eq(J.C(worldOfLevel_16, M_world.LEVEL_OF_132(J.Get(i_268, N.id, ref S[889]))), world_253))));
double x0_255 = 1000000000d;
double x1_256 = (-1000000000d);
double z0_257 = 1000000000d;
double z1_258 = (-1000000000d);
{ Arr t80 = J.It(isl_254); for (int it80 = 0; it80 < t80.n; it80++) { Val i_269 = t80.a[it80];
{ double r_270 = ((J.N(J.Get(i_269, N.R, ref S[890])) * J.N((J.T(out Val t81, J.Get(i_269, N.S, ref S[891])) ? t81 : (Val)(1d)))) * 1.15d);
_ = (x0_255 = Lib.Min(x0_255, (J.Gn(i_269, N.cx, ref S[892]) - r_270)));
_ = (x1_256 = Lib.Max(x1_256, (J.Gn(i_269, N.cx, ref S[893]) + r_270)));
_ = (z0_257 = Lib.Min(z0_257, (J.Gn(i_269, N.cz, ref S[894]) - r_270)));
_ = (z1_258 = Lib.Max(z1_258, (J.Gn(i_269, N.cz, ref S[895]) + r_270)));
} } }
double pad_259 = (Lib.Max((x1_256 - x0_255), (z1_258 - z0_257)) * 0.06d);
_ = (x0_255 = (x0_255 - pad_259));
_ = (x1_256 += pad_259);
_ = (z0_257 = (z0_257 - pad_259));
_ = (z1_258 += pad_259);
double cell_260 = (Lib.Max((x1_256 - x0_255), (z1_258 - z0_257)) / 300d);
double W_261 = Math.Ceiling(((x1_256 - x0_255) / cell_260));
double H_262 = Math.Ceiling(((z1_258 - z0_257) / cell_260));
Val ys_263 = J.M(Lib.New_Float32Array((W_261 * H_262)), N.fill, ref S[896], double.NaN);
Val lv_264 = Lib.New_Array((W_261 * H_262));
double ymin_265 = 1000000000d;
double ymax_266 = (-1000000000d);
{ double j_271 = 0d;
for (; (j_271 < H_262); j_271++) { { { double i_272 = 0d;
for (; (i_272 < W_261); i_272++) { { Val q_273 = M_world.surfaceAt_137((Val)((x0_255 + ((i_272 + 0.5d) * cell_260))), (Val)((z0_257 + ((j_271 + 0.5d) * cell_260))));
if (!J.T(q_273)) { continue;
}
double k_274 = ((j_271 * W_261) + i_272);
_ = J.SetK(ys_263, k_274, J.Y(q_273, ref S[897]));
_ = J.SetK(lv_264, k_274, M_world.LEVEL_OF_132(J.Get(q_273, N.id, ref S[898])));
_ = (ymin_265 = Lib.Min(ymin_265, J.Yn(q_273, ref S[899])));
_ = (ymax_266 = Lib.Max(ymax_266, J.Yn(q_273, ref S[900])));
} } }
} } }
Val c_267 = J.M(Lib.g_document, N.createElement, ref S[901], "canvas");
_ = J.Set(c_267, N.width, ref S[902], W_261);
_ = J.Set(c_267, N.height, ref S[903], H_262);
return J.SetK(J.Get(self, N.lands, ref S[905]), world_253, J.O(L21, x0_255, z0_257, x1_256, z1_258, cell_260, W_261, H_262, ys_263, lv_264, ymin_265, ymax_266, c_267, "", isl_254));
}
public static Val Atlas_26_paintLand(Val self, Val L_275) { Val s_276 = default(Val);
s_276 = J.Get(J.Get(self, N.G, ref S[906]), N.state, ref S[907]);
string key_277 = ((((((J.S(J.M(J.M(Lib.Object_keys(J.Get(self, N.ISLE, ref S[908])), N.map, ref S[909], J.F1((_104, id_282) => (Val)((J.T(J.GetK(s_276, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[910]), id_282), N.flag, ref S[911]))) ? 1d : 0d)))), N.join, ref S[912], "")) + (J.T(J.Get(s_276, N.heart3, ref S[913])) ? "d" : "")) + (J.T((J.NN(out Val t83, J.Get(s_276, N.wick, ref S[914])) ? J.Get(t83, N.open, ref S[915]) : default(Val))) ? "w" : "")) + (J.T((J.NN(out Val t84, J.Get(s_276, N.reed, ref S[916])) ? J.Get(t84, N.open, ref S[917]) : default(Val))) ? "r" : "")) + (J.T((J.NN(out Val t85, J.Get(s_276, N.down, ref S[918])) ? J.Get(t85, N.open, ref S[919]) : default(Val))) ? "o" : "")) + (J.T((J.NN(out Val t86, J.Get(s_276, N.holl, ref S[920])) ? J.Get(t86, N.open, ref S[921]) : default(Val))) ? "h" : "")) + (J.T(J.Get(s_276, N.fair, ref S[922])) ? "f" : ""));
if (J.Eq(J.Get(L_275, N.key, ref S[923]), (Val)(key_277))) { return default(Val);
}
_ = J.Set(L_275, N.key, ref S[924], key_277);
Val ctx_278 = J.M(J.Get(L_275, N.c, ref S[925]), N.getContext, ref S[926], "2d");
Val img_279 = J.M(ctx_278, N.createImageData, ref S[927], J.Get(L_275, N.W, ref S[928]), J.Get(L_275, N.H, ref S[929]));
Val d_280 = J.Get(img_279, N.data, ref S[930]);
double span_281 = Lib.Max(1d, (J.Gn(L_275, N.ymax, ref S[931]) - J.Gn(L_275, N.ymin, ref S[932])));
{ double k_283 = 0d;
for (; (k_283 < (J.N(J.Get(L_275, N.W, ref S[935])) * J.N(J.Get(L_275, N.H, ref S[936])))); k_283++) { { double shade_289 = default(double);
double gy_290 = default(double);
double m_291 = default(double);
Val y_284 = J.At(J.Get(L_275, N.ys, ref S[937]), k_283);
if (!J.Eq(y_284, y_284)) { continue;
}
Val l_285 = (J.T(out Val t87, J.At(J.Get(L_275, N.lv, ref S[938]), k_283)) ? t87 : (Val)("home"));
Val road_286 = J.M(l_285, N.startsWith, ref S[939], "road-");
Val awake_287 = (J.T(out Val t88, (J.T(out Val t89, (J.T(out Val t90, (J.T(out Val t91, (J.T(out Val t92, road_286) ? t92 : (J.T(out Val t93, J.Get(s_276, N.heart3, ref S[940])) ? (Val)(J.Eq(J.C(worldOfLevel_16, l_285), (Val)("wisp"))) : t93))) ? t91 : J.GetK(s_276, (J.NN(out Val t94, J.GetK(J.Get(self, N.ISLE, ref S[941]), (J.Eq(l_285, (Val)("keep")) ? (Val)("home") : l_285))) ? J.Get(t94, N.flag, ref S[942]) : default(Val))))) ? t90 : (Val)(J.Eq(l_285, (Val)("home"))))) ? t89 : (J.NN(out Val t95, J.GetK(s_276, l_285)) ? J.Get(t95, N.open, ref S[943]) : default(Val)))) ? t88 : (Val)(J.Eq(l_285, (Val)("fair"))));
Val t_288 = ((J.Eq(l_285, (Val)("reed")) && (J.N(y_284) > (-0.2d))) ? J.Get(TINT_17, N.home, ref S[944]) : (J.T(out Val t96, J.GetK(TINT_17, l_285)) ? t96 : (J.T(road_286) ? ROAD_TINT_18 : J.Get(TINT_17, N.home, ref S[945]))));
shade_289 = (0.62d + ((0.5d * (J.N(y_284) - J.Gn(L_275, N.ymin, ref S[946]))) / span_281));
gy_290 = (((0.3d * J.N(J.At(t_288, 0d))) + (0.55d * J.N(J.At(t_288, 1d)))) + (0.15d * J.N(J.At(t_288, 2d))));
m_291 = (J.T(awake_287) ? 1d : 0.12d);
double c_292(Val v_293) => Lib.Min(255d, (((gy_290 * 0.8d) + ((J.N(v_293) - (gy_290 * 0.8d)) * m_291)) * shade_289));
_ = J.SetK(d_280, (k_283 * 4d), c_292(J.At(t_288, 0d)));
_ = J.SetK(d_280, ((k_283 * 4d) + 1d), c_292(J.At(t_288, 1d)));
_ = J.SetK(d_280, ((k_283 * 4d) + 2d), c_292(J.At(t_288, 2d)));
_ = J.SetK(d_280, ((k_283 * 4d) + 3d), 255d);
} } }
_ = J.M(ctx_278, N.putImageData, ref S[947], img_279, 0d, 0d);
return default(Val);
}
public static Val Atlas_26_draw(Val self, Val dt_294) { Val s_296 = default(Val);
Val I_297 = default(Val);
Val L_302 = default(Val);
Val ctx_303 = default(Val);
double sc_304 = default(double);
double ox_305 = default(double);
double oz_306 = default(double);
Val mk_311 = default(Val);
Val G_295 = J.Get(self, N.G, ref S[948]);
s_296 = J.Get(G_295, N.state, ref S[949]);
I_297 = J.Get(self, N.ISLE, ref S[950]);
Val cv_298 = J.Get(self, N.cv, ref S[951]);
double dpr_299 = Lib.Min(2d, J.N((J.T(out Val t97, J.Get(Lib.g_window, N.devicePixelRatio, ref S[952])) ? t97 : (Val)(1d))));
double cw_300 = (J.N(J.Get(cv_298, N.clientWidth, ref S[953])) * dpr_299);
double ch_301 = (J.N(J.Get(cv_298, N.clientHeight, ref S[954])) * dpr_299);
if (!J.T(cw_300)) { return default(Val);
}
if ((!J.Eq(J.Get(cv_298, N.width, ref S[955]), (Val)(cw_300)) || !J.Eq(J.Get(cv_298, N.height, ref S[956]), (Val)(ch_301)))) { _ = J.Set(cv_298, N.width, ref S[957], cw_300);
_ = J.Set(cv_298, N.height, ref S[958], ch_301);
}
L_302 = J.M(self, N.land, ref S[959], J.Get(self, N.world, ref S[960]));
_ = J.M(self, N.paintLand, ref S[961], L_302);
_ = J.Set(self, N.t, ref S[963], J.Add(J.Get(self, N.t, ref S[962]), (J.T(out Val t98, dt_294) ? t98 : (Val)(0d))));
ctx_303 = J.M(cv_298, N.getContext, ref S[964], "2d");
sc_304 = Lib.Min((cw_300 / (J.Gn(L_302, N.x1, ref S[965]) - J.Gn(L_302, N.x0, ref S[966]))), (ch_301 / (J.Gn(L_302, N.z1, ref S[967]) - J.Gn(L_302, N.z0, ref S[968]))));
ox_305 = ((cw_300 - ((J.Gn(L_302, N.x1, ref S[969]) - J.Gn(L_302, N.x0, ref S[970])) * sc_304)) / 2d);
oz_306 = ((ch_301 - ((J.Gn(L_302, N.z1, ref S[971]) - J.Gn(L_302, N.z0, ref S[972])) * sc_304)) / 2d);
double X_307(double x_314) => (ox_305 + ((x_314 - J.Gn(L_302, N.x0, ref S[973])) * sc_304));
double Z_308(double z_315) => (oz_306 + ((z_315 - J.Gn(L_302, N.z0, ref S[974])) * sc_304));
double u_309 = (ch_301 / 100d);
double pulse_310 = (0.5d + (0.5d * Lib.Sin((J.N(J.Get(self, N.t, ref S[975])) * 4d))));
_ = J.M(ctx_303, N.clearRect, ref S[976], 0d, 0d, cw_300, ch_301);
_ = J.M(ctx_303, N.save, ref S[977]);
_ = J.M(ctx_303, N.setLineDash, ref S[978], J.A((u_309 * 0.6d), (u_309 * 1.1d)));
_ = J.Set(ctx_303, N.lineWidth, ref S[979], (u_309 * 0.35d));
_ = J.Set(ctx_303, N.lineCap, ref S[980], "round");
{ Arr t99 = J.It(M_world.ROADS_129); for (int it99 = 0; it99 < t99.n; it99++) { Val r_316 = t99.a[it99];
{ if (!J.Eq(J.C(worldOfLevel_16, J.Get(r_316, N.to, ref S[981])), J.Get(self, N.world, ref S[982]))) { continue;
}
Val A_317 = J.M(M_world.ISLANDS_128, N.find, ref S[983], J.F1((_109, i_320) => (Val)(J.Eq(J.Get(i_320, N.id, ref S[984]), J.Get(r_316, N.from, ref S[985])))));
Val D_318 = J.M(M_world.ISLANDS_128, N.find, ref S[986], J.F1((_110, i_321) => (Val)(J.Eq(J.Get(i_321, N.id, ref S[987]), J.Get(r_316, N.to, ref S[988])))));
Val pts_319 = (Val)J.A0().Add(A_317).AddAll(J.Get(r_316, N.islets, ref S[989])).Add(D_318);
_ = J.Set(ctx_303, N.strokeStyle, ref S[991], (J.T((J.NN(out Val t100, J.Get(G_295, N.roadOpen, ref S[990])) ? J.CS(t100, G_295, r_316) : default(Val))) ? "rgba(255,214,140,.85)" : "rgba(200,210,230,.3)"));
_ = J.M(ctx_303, N.beginPath, ref S[992]);
_ = J.M(pts_319, N.forEach, ref S[993], J.F2((_111, p_322, i_323) => (J.T(i_323) ? J.M(ctx_303, N.lineTo, ref S[994], X_307(J.Gn(p_322, N.cx, ref S[995])), Z_308(J.Gn(p_322, N.cz, ref S[996]))) : J.M(ctx_303, N.moveTo, ref S[997], X_307(J.Gn(p_322, N.cx, ref S[998])), Z_308(J.Gn(p_322, N.cz, ref S[999]))))));
_ = J.M(ctx_303, N.stroke, ref S[1000]);
} } }
_ = J.M(ctx_303, N.restore, ref S[1001]);
_ = J.M(ctx_303, N.save, ref S[1002]);
_ = J.Set(ctx_303, N.shadowColor, ref S[1003], "rgba(0,0,0,.7)");
_ = J.Set(ctx_303, N.shadowBlur, ref S[1004], (u_309 * 1.6d));
_ = J.Set(ctx_303, N.shadowOffsetY, ref S[1005], (u_309 * 0.5d));
_ = J.Set(ctx_303, N.imageSmoothingEnabled, ref S[1006], true);
_ = J.M(ctx_303, N.drawImage, ref S[1007], J.Get(L_302, N.c, ref S[1008]), X_307(J.Gn(L_302, N.x0, ref S[1009])), Z_308(J.Gn(L_302, N.z0, ref S[1010])), ((J.N(J.Get(L_302, N.W, ref S[1011])) * J.N(J.Get(L_302, N.cell, ref S[1012]))) * sc_304), ((J.N(J.Get(L_302, N.H, ref S[1013])) * J.N(J.Get(L_302, N.cell, ref S[1014]))) * sc_304));
_ = J.M(ctx_303, N.restore, ref S[1015]);
mk_311 = J.A();
Val add_312(Val p_324, string kind_325, Val done_326, Val col_327) => (J.T(out Val t101, p_324) ? J.M(mk_311, N.push, ref S[1016], J.O(L22, J.X(p_324, ref S[1017]), J.Z(p_324, ref S[1018]), kind_325, done_326, col_327)) : t101);
{ Arr t102 = J.Walk(J.Get(G_295, N.showpiece, ref S[1019])); for (int it102 = 0; it102 < t102.n; it102++) { string id_328 = J.S(t102.a[it102]);
{ _ = add_312(J.Get(J.GetK(J.Get(G_295, N.showpiece, ref S[1020]), id_328), N.T, ref S[1021]), "lamp", J.Get(J.GetK(J.Get(G_295, N.showpiece, ref S[1022]), id_328), N.taken, ref S[1023]), default(Val));
} } }
{ Arr t103 = J.Walk(J.Get(G_295, N.lampsOf, ref S[1024])); for (int it103 = 0; it103 < t103.n; it103++) { string id_329 = J.S(t103.a[it103]);
{ _ = J.M(J.GetK(J.Get(G_295, N.lampsOf, ref S[1025]), id_329), N.forEach, ref S[1026], J.F2((_113, b_330, i_331) => add_312(J.Get(b_330, N.pos, ref S[1027]), "lamp", (Val)(!!J.T(J.GetK(J.GetK(s_296, J.Get(J.GetK(I_297, id_329), N.lampKey, ref S[1028])), i_331))), default(Val))));
} } }
_ = J.M(J.Get(J.Get(G_295, N.cinder, ref S[1029]), N.vents, ref S[1030]), N.forEach, ref S[1031], J.F2((_114, v_332, i_333) => add_312(J.Get(v_332, N.pos, ref S[1032]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_296, N.cinder, ref S[1033]), N.vents, ref S[1034]), i_333))), default(Val))));
_ = J.M(J.Get(J.Get(G_295, N.cisles, ref S[1035]), N.forges, ref S[1036]), N.forEach, ref S[1037], J.F2((_115, f_334, i_335) => add_312(J.Get(f_334, N.pos, ref S[1038]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_296, N.cisles, ref S[1039]), N.forge, ref S[1040]), i_335))), default(Val))));
_ = J.M(J.Get(J.Get(G_295, N.cisles, ref S[1041]), N.bells, ref S[1042]), N.forEach, ref S[1043], J.F2((_116, b_336, i_337) => add_312(J.Get(b_336, N.pos, ref S[1044]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_296, N.cisles, ref S[1045]), N.bells, ref S[1046]), i_337))), default(Val))));
_ = J.M(J.Get(J.Get(G_295, N.cisles, ref S[1047]), N.nests, ref S[1048]), N.forEach, ref S[1049], J.F2((_117, n_338, i_339) => add_312(J.Get(n_338, N.pos, ref S[1050]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_296, N.cisles, ref S[1051]), N.nests, ref S[1052]), i_339))), default(Val))));
_ = J.M(J.Get(J.Get(G_295, N.rime, ref S[1053]), N.fires, ref S[1054]), N.forEach, ref S[1055], J.F2((_118, f_340, i_341) => add_312(J.Get(f_340, N.pos, ref S[1056]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_296, N.rime, ref S[1057]), N.fires, ref S[1058]), i_341))), default(Val))));
_ = J.M(J.Get(J.Get(G_295, N.clock, ref S[1059]), N.clocks, ref S[1060]), N.forEach, ref S[1061], J.F2((_119, c_342, i_343) => add_312(J.Get(c_342, N.pos, ref S[1062]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_296, N.clock, ref S[1063]), N.clocks, ref S[1064]), i_343))), default(Val))));
_ = J.M(J.Get(J.Get(G_295, N.tide, ref S[1065]), N.shrines, ref S[1066]), N.forEach, ref S[1067], J.F2((_120, c_344, i_345) => add_312(J.Get(c_344, N.pos, ref S[1068]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_296, N.tide, ref S[1069]), N.shrines, ref S[1070]), i_345))), default(Val))));
_ = J.M(J.Get(J.Get(G_295, N.bloom, ref S[1071]), N.mesas, ref S[1072]), N.forEach, ref S[1073], J.F1((_121, m_346) => add_312(J.Get(m_346, N.c, ref S[1074]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_296, N.bloom, ref S[1075]), N.flowers, ref S[1076]), J.Get(m_346, N.k, ref S[1077])))), default(Val))));
_ = J.M(J.Get(J.Get(G_295, N.moon, ref S[1078]), N.bridges, ref S[1079]), N.forEach, ref S[1080], J.F1((_122, b_347) => add_312(J.Get(J.Get(b_347, N.beacon, ref S[1081]), N.pos, ref S[1082]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_296, N.moon, ref S[1083]), N.beacons, ref S[1084]), J.Get(b_347, N.k, ref S[1085])))), default(Val))));
_ = J.M(J.Get(J.Get(G_295, N.dune, ref S[1086]), N.dials, ref S[1087]), N.forEach, ref S[1088], J.F1((_123, d_348) => add_312(J.Get(d_348, N.pos, ref S[1089]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_296, N.dune, ref S[1090]), N.dials, ref S[1091]), J.Get(d_348, N.i, ref S[1092])))), default(Val))));
_ = J.M(J.Get(J.Get(G_295, N.storm, ref S[1093]), N.rods, ref S[1094]), N.forEach, ref S[1095], J.F1((_124, r_349) => add_312(J.Get(r_349, N.pos, ref S[1096]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_296, N.storm, ref S[1097]), N.rods, ref S[1098]), J.Get(r_349, N.i, ref S[1099])))), default(Val))));
_ = J.M(J.Get(J.Get(G_295, N.prism, ref S[1100]), N.lamps, ref S[1101]), N.forEach, ref S[1102], J.F1((_125, l_350) => add_312(J.Get(l_350, N.pos, ref S[1103]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_296, N.prism, ref S[1104]), N.lamps, ref S[1105]), J.Get(l_350, N.i, ref S[1106])))), default(Val))));
_ = J.M(J.Get(J.Get(G_295, N.echo, ref S[1107]), N.lamps, ref S[1108]), N.forEach, ref S[1109], J.F1((_126, l_351) => add_312(J.Get(l_351, N.pos, ref S[1110]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_296, N.echo, ref S[1111]), N.lamps, ref S[1112]), J.Get(l_351, N.i, ref S[1113])))), default(Val))));
_ = J.M(J.Get(J.Get(G_295, N.cap, ref S[1114]), N.lamps, ref S[1115]), N.forEach, ref S[1116], J.F1((_127, l_352) => add_312(J.Get(l_352, N.pos, ref S[1117]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_296, N.cap, ref S[1118]), N.lamps, ref S[1119]), J.Get(l_352, N.i, ref S[1120])))), default(Val))));
_ = J.M(J.Get(J.Get(G_295, N.bub, ref S[1121]), N.lamps, ref S[1122]), N.forEach, ref S[1123], J.F1((_128, l_353) => add_312(J.Get(l_353, N.pos, ref S[1124]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_296, N.bub, ref S[1125]), N.lamps, ref S[1126]), J.Get(l_353, N.pearl, ref S[1127])))), default(Val))));
_ = J.M(J.Get(J.Get(G_295, N.tee, ref S[1128]), N.lamps, ref S[1129]), N.forEach, ref S[1130], J.F1((_129, l_354) => add_312(J.Get(l_354, N.pos, ref S[1131]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_296, N.tee, ref S[1132]), N.lamps, ref S[1133]), J.Get(l_354, N.i, ref S[1134])))), default(Val))));
_ = J.M(J.Get(J.Get(G_295, N.roll, ref S[1135]), N.gongs, ref S[1136]), N.forEach, ref S[1137], J.F1((_130, g_355) => add_312(J.Get(g_355, N.pos, ref S[1138]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_296, N.roll, ref S[1139]), N.gongs, ref S[1140]), J.Get(g_355, N.i, ref S[1141])))), default(Val))));
{ Arr t104 = J.Walk(J.Get(G_295, N.heartOf, ref S[1142])); for (int it104 = 0; it104 < t104.n; it104++) { string id_356 = J.S(t104.a[it104]);
{ Val h_357 = J.GetK(J.Get(G_295, N.heartOf, ref S[1143]), id_356);
if (J.T((J.NN(out Val t105, h_357) ? J.Get(t105, N.pos, ref S[1144]) : default(Val)))) { _ = add_312(J.Get(h_357, N.pos, ref S[1145]), "heart", (Val)(!!J.T(J.GetK(s_296, J.Get(J.GetK(I_297, id_356), N.flag, ref S[1146])))), default(Val));
}
} } }
{ Arr t106 = J.It(J.Get(J.Get(G_295, N.guardians, ref S[1147]), N.all, ref S[1148])); for (int it106 = 0; it106 < t106.n; it106++) { Val g_358 = t106.a[it106];
{ if (J.T(J.GetK(s_296, (J.NN(out Val t107, J.GetK(I_297, J.Get(g_358, N.isle, ref S[1149]))) ? J.Get(t107, N.flag, ref S[1150]) : default(Val))))) { _ = add_312(J.Get(g_358, N.home, ref S[1151]), "guard", J.Get(g_358, N.dead, ref S[1152]), default(Val));
}
} } }
{ Arr t108 = J.It(J.Get(J.Get(G_295, N.quests, ref S[1153]), N.all, ref S[1154])); for (int it108 = 0; it108 < t108.n; it108++) { Val b_359 = t108.a[it108];
{ if (!J.T(J.Get(b_359, N.taken, ref S[1155]))) { _ = add_312(J.Get(b_359, N.pos, ref S[1156]), "bloom", (Val)(false), default(Val));
}
} } }
{ Arr t109 = J.It(J.Get(G_295, N.caches, ref S[1157])); for (int it109 = 0; it109 < t109.n; it109++) { Val c_360 = t109.a[it109];
{ if (!J.T(J.GetK(J.Get(s_296, N.caches, ref S[1158]), J.Get(c_360, N.to, ref S[1159])))) { _ = add_312(J.Get(c_360, N.pos, ref S[1160]), "cache", (Val)(false), default(Val));
}
} } }
{ Arr t110 = J.Walk(J.Get(G_295, N.wisps, ref S[1161])); for (int it110 = 0; it110 < t110.n; it110++) { string k_361 = J.S(t110.a[it110]);
{ if (!J.T(J.M(J.Get(s_296, N.wisps, ref S[1162]), N.includes, ref S[1163], k_361))) { _ = add_312(J.Get(J.Get(J.GetK(J.Get(G_295, N.wisps, ref S[1164]), k_361), N.obj, ref S[1165]), N.position, ref S[1166]), "wisp", (Val)(false), J.GetK(WISP_COL_24, k_361));
}
} } }
if (J.T(J.Get(G_295, N.ferryStone, ref S[1167]))) { _ = add_312(J.O(L13, J.X(J.Get(G_295, N.ferryStone, ref S[1168]), ref S[1169]), J.Z(J.Get(G_295, N.ferryStone, ref S[1170]), ref S[1171])), "ferry", (Val)(false), default(Val));
}
if (J.T((J.NN(out Val t111, J.Get(G_295, N.voyage, ref S[1172])) ? J.Get(J.Get(t111, N.ship, ref S[1173]), N.visible, ref S[1174]) : default(Val)))) { _ = add_312(J.Get(J.Get(J.Get(G_295, N.voyage, ref S[1175]), N.ship, ref S[1176]), N.position, ref S[1177]), "ship", (Val)(false), default(Val));
}
if (J.T(J.Get(G_295, N.keeper, ref S[1178]))) { _ = add_312(J.Get(J.Get(G_295, N.keeper, ref S[1179]), N.pos, ref S[1180]), "sable", (Val)(false), default(Val));
}
if (J.T((J.NN(out Val t112, J.Get(G_295, N.ray, ref S[1181])) ? J.M(t112, N.mapMark, ref S[1182]) : default(Val)))) { _ = add_312(J.M(J.Get(G_295, N.ray, ref S[1183]), N.mapMark, ref S[1184]), "ray", (Val)(false), default(Val));
}
if ((J.T((J.NN(out Val t113, J.Get(s_296, N.tower, ref S[1185])) ? J.Get(t113, N.done, ref S[1186]) : default(Val))) && J.T(J.Get(G_295, N.missions, ref S[1187])))) { Val M_362 = J.Get(G_295, N.missions, ref S[1188]);
{ Arr t114 = J.Walk(J.Get(M_362, N.chiefAt, ref S[1189])); for (int it114 = 0; it114 < t114.n; it114++) { string id_363 = J.S(t114.a[it114]);
{ if ((J.T(J.M(M_362, N.open, ref S[1190], id_363)) && !J.T(J.M(M_362, N.done, ref S[1191], id_363, "chief")))) { _ = add_312(J.GetK(J.Get(M_362, N.chiefAt, ref S[1192]), id_363), "shard", (Val)(false), default(Val));
}
} } }
{ Arr t115 = J.Walk(J.Get(J.Get(G_295, N.folk, ref S[1193]), N.people, ref S[1194])); for (int it115 = 0; it115 < t115.n; it115++) { string id_364 = J.S(t115.a[it115]);
{ Val q_365 = J.GetK(J.Get(J.Get(G_295, N.folk, ref S[1195]), N.people, ref S[1196]), id_364);
if (!J.T(J.M(M_362, N.done, ref S[1197], J.Get(J.Get(q_365, N.d, ref S[1198]), N.world, ref S[1199]), ("folk-" + id_364)))) { _ = add_312(J.Get(q_365, N.pos, ref S[1200]), "shard", (Val)(false), default(Val));
}
} } }
}
if ((J.T((J.NN(out Val t116, J.Get(s_296, N.spin, ref S[1201])) ? J.Get(t116, N.done, ref S[1202]) : default(Val))) && J.T(J.Get(G_295, N.sparks, ref S[1203])))) { { Arr t117 = J.It(J.Get(G_295, N.sparks, ref S[1204])); for (int it117 = 0; it117 < t117.n; it117++) { Val sp_366 = t117.a[it117];
{ if ((!J.T(J.Get(sp_366, N.taken, ref S[1205])) && !J.T((J.NN(out Val t118, J.Get(s_296, N.sparks, ref S[1206])) ? J.GetK(t118, J.Get(sp_366, N.id, ref S[1207])) : default(Val))))) { _ = add_312(J.Get(sp_366, N.pos, ref S[1208]), "spark", (Val)(false), default(Val));
}
} } }
}
if (J.T(J.Get(s_296, N.clues, ref S[1209]))) { { Arr t119 = J.Walk(J.Get(s_296, N.clues, ref S[1210])); for (int it119 = 0; it119 < t119.n; it119++) { string id_367 = J.S(t119.a[it119]);
{ if ((J.N(J.GetK(J.Get(s_296, N.clues, ref S[1212]), id_367)) > 1d)) { Val k_370 = default(Val);
double c_368 = J.N(J.M((Val)(id_367), N.indexOf, ref S[1213], ":"));
Val lv_369 = J.M((Val)(id_367), N.slice, ref S[1214], 0d, c_368);
k_370 = (J.T(J.M(J.M((Val)(id_367), N.slice, ref S[1215], (c_368 + 1d)), N.startsWith, ref S[1216], "b:")) ? (Val)("blossoms") : J.M((Val)(id_367), N.slice, ref S[1217], (c_368 + 1d)));
if (((!J.Eq(J.C(worldOfLevel_16, lv_369), J.Get(self, N.world, ref S[1218])) || !J.Eq(J.M(self, N.clueKey, ref S[1219], lv_369, k_370), (Val)(id_367))) || !J.T((J.NN(out Val t120, J.M(self, N.goals, ref S[1220], lv_369)) ? J.M(J.Get(t120, N.rows, ref S[1221]), N.some, ref S[1222], J.F1((_131, r_375) => (Val)((J.Eq(J.Get(r_375, N.k, ref S[1223]), k_370) && J.Lt(J.Get(r_375, N.n, ref S[1226]), J.Get(r_375, N.of, ref S[1227])))))) : default(Val))))) { continue;
}
Val w_371 = J.M(self, N.where, ref S[1228], lv_369, k_370);
if (!J.T(w_371)) { continue;
}
double h_372 = (Lib.Sin(((J.Xn(w_371, ref S[1229]) * 12.9d) + (J.Zn(w_371, ref S[1230]) * 78.2d))) * 43758.5d);
double a_373 = ((h_372 - Math.Floor(h_372)) * 6.283d);
double R_374 = 15d;
_ = J.M(ctx_303, N.save, ref S[1231]);
_ = J.M(ctx_303, N.beginPath, ref S[1232]);
_ = J.M(ctx_303, N.arc, ref S[1233], X_307((J.Xn(w_371, ref S[1234]) + (Lib.Cos(a_373) * 7d))), Z_308((J.Zn(w_371, ref S[1235]) + (Lib.Sin(a_373) * 7d))), Lib.Max((R_374 * sc_304), (u_309 * 3d)), 0d, 7d);
_ = J.Set(ctx_303, N.fillStyle, ref S[1236], "rgba(255,200,90,.16)");
_ = J.M(ctx_303, N.fill, ref S[1237]);
_ = J.Set(ctx_303, N.lineWidth, ref S[1238], (u_309 * 0.45d));
_ = J.M(ctx_303, N.setLineDash, ref S[1239], J.A((u_309 * 1.2d), (u_309 * 0.9d)));
_ = J.Set(ctx_303, N.strokeStyle, ref S[1240], string.Concat("rgba(255,205,110,", J.S((0.65d + (pulse_310 * 0.35d))), ")"));
_ = J.M(ctx_303, N.stroke, ref S[1241]);
_ = J.M(ctx_303, N.restore, ref S[1242]);
}
} } }
}
Val nx_313 = J.M(self, N.next, ref S[1243]);
if ((J.T((J.NN(out Val t122, nx_313) ? J.Get(t122, N.at, ref S[1244]) : default(Val))) && J.Eq(J.C(worldOfLevel_16, J.M(self, N.near, ref S[1245], J.Get(nx_313, N.at, ref S[1246]))), J.Get(self, N.world, ref S[1247])))) { _ = add_312(J.Get(nx_313, N.at, ref S[1248]), "next", (Val)(false), default(Val));
}
_ = J.Set(self, N.marks, ref S[1249], mk_311);
{ Arr t123 = J.It(mk_311); for (int it123 = 0; it123 < t123.n; it123++) { Val m_376 = t123.a[it123];
{ if (((((J.Xn(m_376, ref S[1252]) < J.Gn(L_302, N.x0, ref S[1253])) || (J.Xn(m_376, ref S[1256]) > J.Gn(L_302, N.x1, ref S[1257]))) || (J.Zn(m_376, ref S[1260]) < J.Gn(L_302, N.z0, ref S[1261]))) || (J.Zn(m_376, ref S[1264]) > J.Gn(L_302, N.z1, ref S[1265])))) { continue;
}
_ = J.M(self, N.mark, ref S[1266], ctx_303, X_307(J.Xn(m_376, ref S[1267])), Z_308(J.Zn(m_376, ref S[1268])), m_376, u_309, pulse_310);
} } }
_ = J.Set(ctx_303, N.textAlign, ref S[1269], "center");
_ = J.Set(ctx_303, N.textBaseline, ref S[1270], "middle");
_ = J.Set(ctx_303, N.lineJoin, ref S[1271], "round");
{ Arr t124 = J.It(J.Get(L_302, N.isl, ref S[1272])); for (int it124 = 0; it124 < t124.n; it124++) { Val i_377 = t124.a[it124];
{ Val lv_378 = M_world.LEVEL_OF_132(J.Get(i_377, N.id, ref S[1273]));
if (((J.T(J.M(lv_378, N.startsWith, ref S[1274], "road-")) || ((J.N(J.Get(i_377, N.R, ref S[1276])) < 10d) && !J.Eq(J.Get(i_377, N.id, ref S[1277]), (Val)("keep")))) || J.Eq(J.Get(i_377, N.id, ref S[1278]), (Val)("arena")))) { continue;
}
Val name_379 = (J.T(out Val t125, J.GetK(LABEL_19, J.Get(i_377, N.id, ref S[1279]))) ? t125 : (J.T(out Val t126, J.GetK(I_297, J.Get(i_377, N.id, ref S[1280]))) ? J.Get(J.GetK(I_297, J.Get(i_377, N.id, ref S[1281])), N.name, ref S[1282]) : t126));
if (!J.T(name_379)) { continue;
}
bool big_380 = ((J.N(J.Get(i_377, N.R, ref S[1285])) * J.N((J.T(out Val t128, J.Get(i_377, N.S, ref S[1286])) ? t128 : (Val)(1d)))) > 30d);
double y_381 = Z_308((J.Gn(i_377, N.cz, ref S[1287]) - ((J.N(J.Get(i_377, N.R, ref S[1288])) * J.N((J.T(out Val t129, J.Get(i_377, N.S, ref S[1289])) ? t129 : (Val)(1d)))) * 0.55d)));
_ = J.Set(ctx_303, N.font, ref S[1290], string.Concat(J.S(((big_380 ? 2.6d : 2d) * u_309)), "px Marcellus, Georgia, serif"));
_ = J.Set(ctx_303, N.lineWidth, ref S[1291], (u_309 * 0.6d));
_ = J.Set(ctx_303, N.strokeStyle, ref S[1292], "rgba(8,10,22,.85)");
_ = J.M(ctx_303, N.strokeText, ref S[1293], name_379, X_307(J.Gn(i_377, N.cx, ref S[1294])), y_381);
_ = J.Set(ctx_303, N.fillStyle, ref S[1299], (((J.T(J.GetK(s_296, (J.NN(out Val t130, J.GetK(I_297, J.Get(i_377, N.id, ref S[1295]))) ? J.Get(t130, N.flag, ref S[1296]) : default(Val)))) || J.Eq(J.Get(i_377, N.id, ref S[1297]), (Val)("home"))) || J.Eq(J.Get(i_377, N.id, ref S[1298]), (Val)("keep"))) ? "#ffe7b0" : "#c9cfe0"));
_ = J.M(ctx_303, N.fillText, ref S[1300], name_379, X_307(J.Gn(i_377, N.cx, ref S[1301])), y_381);
} } }
if (J.Eq(J.C(worldOfLevel_16, J.Get(G_295, N.level, ref S[1302])), J.Get(self, N.world, ref S[1303]))) { Val p_382 = J.Get(J.Get(G_295, N.player, ref S[1304]), N.pos, ref S[1305]);
Val yw_383 = (J.NN(out Val t131, (J.NN(out Val t132, J.Get(Lib.g_window, N.__cam, ref S[1306])) ? J.Get(t132, N.yaw, ref S[1307]) : default(Val))) ? t131 : J.Get(J.Get(G_295, N.player, ref S[1308]), N.yaw, ref S[1309]));
double f_384 = Lib.Atan2((-Lib.Sin(J.N(yw_383))), Lib.Cos(J.N(yw_383)));
_ = J.M(ctx_303, N.save, ref S[1310]);
_ = J.M(ctx_303, N.translate, ref S[1311], X_307(J.Xn(p_382, ref S[1312])), Z_308(J.Zn(p_382, ref S[1313])));
_ = J.M(ctx_303, N.rotate, ref S[1314], f_384);
_ = J.M(ctx_303, N.beginPath, ref S[1315]);
_ = J.M(ctx_303, N.arc, ref S[1316], 0d, 0d, (u_309 * (2.2d + (pulse_310 * 0.6d))), 0d, 7d);
_ = J.Set(ctx_303, N.fillStyle, ref S[1317], "rgba(255,230,150,.18)");
_ = J.M(ctx_303, N.fill, ref S[1318]);
_ = J.M(ctx_303, N.beginPath, ref S[1319]);
_ = J.M(ctx_303, N.moveTo, ref S[1320], 0d, ((-u_309) * 1.8d));
_ = J.M(ctx_303, N.lineTo, ref S[1321], (u_309 * 1.15d), (u_309 * 1.2d));
_ = J.M(ctx_303, N.lineTo, ref S[1322], 0d, (u_309 * 0.55d));
_ = J.M(ctx_303, N.lineTo, ref S[1323], ((-u_309) * 1.15d), (u_309 * 1.2d));
_ = J.M(ctx_303, N.closePath, ref S[1324]);
_ = J.Set(ctx_303, N.fillStyle, ref S[1325], "#ffd36a");
_ = J.Set(ctx_303, N.strokeStyle, ref S[1326], "#1a1206");
_ = J.Set(ctx_303, N.lineWidth, ref S[1327], (u_309 * 0.3d));
_ = J.M(ctx_303, N.fill, ref S[1328]);
_ = J.M(ctx_303, N.stroke, ref S[1329]);
_ = J.M(ctx_303, N.restore, ref S[1330]);
}
if ((!J.T(J.Get(self, N.side, ref S[1331])) || !J.Eq(J.Get(self, N.side, ref S[1332]), J.Add(J.Get(self, N.world, ref S[1333]), J.Get(self, N.lastKey, ref S[1334]))))) { _ = J.M(self, N.drawSide, ref S[1335]);
}
return default(Val);
}
public static Val Atlas_26_mark(Val self, Val ctx_385, Val x_386, Val y_387, Val m_388, Val u_389, Val pulse_390) { _ = J.M(ctx_385, N.save, ref S[1336]);
_ = J.M(ctx_385, N.translate, ref S[1337], x_386, y_387);
_ = J.Set(ctx_385, N.lineWidth, ref S[1338], (J.N(u_389) * 0.28d));
if (J.Eq(J.Get(m_388, N.kind, ref S[1339]), (Val)("lamp"))) { _ = J.M(ctx_385, N.beginPath, ref S[1340]);
_ = J.M(ctx_385, N.arc, ref S[1341], 0d, 0d, (J.N(u_389) * 0.95d), 0d, 7d);
if (J.T(J.Get(m_388, N.done, ref S[1342]))) { _ = J.Set(ctx_385, N.fillStyle, ref S[1343], "#ffc24a");
_ = J.M(ctx_385, N.fill, ref S[1344]);
_ = J.Set(ctx_385, N.strokeStyle, ref S[1345], "#3a2205");
_ = J.M(ctx_385, N.stroke, ref S[1346]);
} else { _ = J.Set(ctx_385, N.strokeStyle, ref S[1347], string.Concat("rgba(255,255,255,", J.S((0.55d + (J.N(pulse_390) * 0.45d))), ")"));
_ = J.Set(ctx_385, N.lineWidth, ref S[1348], (J.N(u_389) * 0.4d));
_ = J.M(ctx_385, N.stroke, ref S[1349]);
_ = J.Set(ctx_385, N.fillStyle, ref S[1350], "rgba(10,14,30,.6)");
_ = J.M(ctx_385, N.fill, ref S[1351]);
}
} else if (J.Eq(J.Get(m_388, N.kind, ref S[1352]), (Val)("heart"))) { double r_391 = (J.N(u_389) * 1.5d);
_ = J.M(ctx_385, N.beginPath, ref S[1353]);
_ = J.M(ctx_385, N.moveTo, ref S[1354], 0d, (-r_391));
_ = J.M(ctx_385, N.lineTo, ref S[1355], (r_391 * 0.7d), 0d);
_ = J.M(ctx_385, N.lineTo, ref S[1356], 0d, r_391);
_ = J.M(ctx_385, N.lineTo, ref S[1357], ((-r_391) * 0.7d), 0d);
_ = J.M(ctx_385, N.closePath, ref S[1358]);
_ = J.Set(ctx_385, N.fillStyle, ref S[1360], (J.T(J.Get(m_388, N.done, ref S[1359])) ? "#fff0b0" : "rgba(150,160,190,.9)"));
_ = J.Set(ctx_385, N.strokeStyle, ref S[1362], (J.T(J.Get(m_388, N.done, ref S[1361])) ? "#a06a10" : "#1a2034"));
_ = J.M(ctx_385, N.fill, ref S[1363]);
_ = J.M(ctx_385, N.stroke, ref S[1364]);
} else if (J.Eq(J.Get(m_388, N.kind, ref S[1365]), (Val)("spark"))) { _ = J.Set(ctx_385, N.fillStyle, ref S[1366], "#ffb8e0");
_ = J.Set(ctx_385, N.strokeStyle, ref S[1367], "#3a1030");
_ = J.M(ctx_385, N.beginPath, ref S[1368]);
{ double k_392 = 0d;
for (; (k_392 < 8d); k_392++) { { double a_393 = (k_392 * 0.7854d);
double r_394 = (J.T((k_392 % 2d)) ? (J.N(u_389) * 0.3d) : (J.N(u_389) * 0.75d));
_ = J.M(ctx_385, N.lineTo, ref S[1369], (Lib.Cos(a_393) * r_394), (Lib.Sin(a_393) * r_394));
} } }
_ = J.M(ctx_385, N.closePath, ref S[1370]);
_ = J.M(ctx_385, N.fill, ref S[1371]);
_ = J.M(ctx_385, N.stroke, ref S[1372]);
} else if (J.Eq(J.Get(m_388, N.kind, ref S[1373]), (Val)("bloom"))) { _ = J.Set(ctx_385, N.fillStyle, ref S[1374], "#ff8fc0");
_ = J.Set(ctx_385, N.strokeStyle, ref S[1375], "#3a1024");
{ double k_395 = 0d;
for (; (k_395 < 5d); k_395++) { { double a_396 = (k_395 * 1.2566d);
_ = J.M(ctx_385, N.beginPath, ref S[1376]);
_ = J.M(ctx_385, N.arc, ref S[1377], ((Lib.Cos(a_396) * J.N(u_389)) * 0.55d), ((Lib.Sin(a_396) * J.N(u_389)) * 0.55d), (J.N(u_389) * 0.42d), 0d, 7d);
_ = J.M(ctx_385, N.fill, ref S[1378]);
} } }
_ = J.M(ctx_385, N.beginPath, ref S[1379]);
_ = J.M(ctx_385, N.arc, ref S[1380], 0d, 0d, (J.N(u_389) * 0.3d), 0d, 7d);
_ = J.Set(ctx_385, N.fillStyle, ref S[1381], "#ffe28a");
_ = J.M(ctx_385, N.fill, ref S[1382]);
} else if (J.Eq(J.Get(m_388, N.kind, ref S[1383]), (Val)("wisp"))) { _ = J.M(ctx_385, N.beginPath, ref S[1384]);
_ = J.M(ctx_385, N.arc, ref S[1385], 0d, 0d, (J.N(u_389) * (0.9d + (J.N(pulse_390) * 0.35d))), 0d, 7d);
_ = J.Set(ctx_385, N.fillStyle, ref S[1387], J.Get(m_388, N.col, ref S[1386]));
_ = J.Set(ctx_385, N.shadowColor, ref S[1389], J.Get(m_388, N.col, ref S[1388]));
_ = J.Set(ctx_385, N.shadowBlur, ref S[1390], (J.N(u_389) * 2d));
_ = J.M(ctx_385, N.fill, ref S[1391]);
} else if (J.Eq(J.Get(m_388, N.kind, ref S[1392]), (Val)("cache"))) { _ = J.Set(ctx_385, N.fillStyle, ref S[1393], "#c88a4a");
_ = J.Set(ctx_385, N.strokeStyle, ref S[1394], "#2a1606");
_ = J.M(ctx_385, N.fillRect, ref S[1395], ((-J.N(u_389)) * 0.8d), ((-J.N(u_389)) * 0.55d), (J.N(u_389) * 1.6d), (J.N(u_389) * 1.1d));
_ = J.M(ctx_385, N.strokeRect, ref S[1396], ((-J.N(u_389)) * 0.8d), ((-J.N(u_389)) * 0.55d), (J.N(u_389) * 1.6d), (J.N(u_389) * 1.1d));
} else if (J.Eq(J.Get(m_388, N.kind, ref S[1397]), (Val)("guard"))) { _ = J.M(ctx_385, N.beginPath, ref S[1398]);
_ = J.M(ctx_385, N.arc, ref S[1399], 0d, 0d, (J.N(u_389) * 1.2d), 0d, 7d);
_ = J.Set(ctx_385, N.fillStyle, ref S[1401], (J.T(J.Get(m_388, N.done, ref S[1400])) ? "#9fe0a0" : "#e0504a"));
_ = J.Set(ctx_385, N.strokeStyle, ref S[1402], "#1a0a0a");
_ = J.M(ctx_385, N.fill, ref S[1403]);
_ = J.M(ctx_385, N.stroke, ref S[1404]);
_ = J.Set(ctx_385, N.fillStyle, ref S[1405], "#1a0a0a");
_ = J.Set(ctx_385, N.font, ref S[1406], string.Concat("bold ", J.S((J.N(u_389) * 1.5d)), "px sans-serif"));
_ = J.Set(ctx_385, N.textAlign, ref S[1407], "center");
_ = J.Set(ctx_385, N.textBaseline, ref S[1408], "middle");
_ = J.M(ctx_385, N.fillText, ref S[1409], (J.T(J.Get(m_388, N.done, ref S[1410])) ? "✓" : "!"), 0d, (J.N(u_389) * 0.1d));
} else if (J.Eq(J.Get(m_388, N.kind, ref S[1411]), (Val)("ferry"))) { _ = J.M(ctx_385, N.beginPath, ref S[1412]);
_ = J.M(ctx_385, N.arc, ref S[1413], 0d, 0d, (J.N(u_389) * 1d), 0d, 7d);
_ = J.Set(ctx_385, N.fillStyle, ref S[1414], "#7fe6ff");
_ = J.Set(ctx_385, N.strokeStyle, ref S[1415], "#0a2a34");
_ = J.M(ctx_385, N.fill, ref S[1416]);
_ = J.M(ctx_385, N.stroke, ref S[1417]);
} else if (J.Eq(J.Get(m_388, N.kind, ref S[1418]), (Val)("ship"))) { _ = J.Set(ctx_385, N.fillStyle, ref S[1419], "#e8d2a0");
_ = J.Set(ctx_385, N.strokeStyle, ref S[1420], "#2a1a08");
_ = J.M(ctx_385, N.beginPath, ref S[1421]);
_ = J.M(ctx_385, N.moveTo, ref S[1422], ((-J.N(u_389)) * 1.4d), ((-J.N(u_389)) * 0.2d));
_ = J.M(ctx_385, N.lineTo, ref S[1423], (J.N(u_389) * 1.4d), ((-J.N(u_389)) * 0.2d));
_ = J.M(ctx_385, N.lineTo, ref S[1424], (J.N(u_389) * 0.9d), (J.N(u_389) * 0.8d));
_ = J.M(ctx_385, N.lineTo, ref S[1425], ((-J.N(u_389)) * 0.9d), (J.N(u_389) * 0.8d));
_ = J.M(ctx_385, N.closePath, ref S[1426]);
_ = J.M(ctx_385, N.fill, ref S[1427]);
_ = J.M(ctx_385, N.stroke, ref S[1428]);
_ = J.M(ctx_385, N.beginPath, ref S[1429]);
_ = J.M(ctx_385, N.moveTo, ref S[1430], 0d, ((-J.N(u_389)) * 0.2d));
_ = J.M(ctx_385, N.lineTo, ref S[1431], 0d, ((-J.N(u_389)) * 1.6d));
_ = J.M(ctx_385, N.lineTo, ref S[1432], (J.N(u_389) * 0.9d), ((-J.N(u_389)) * 0.5d));
_ = J.M(ctx_385, N.closePath, ref S[1433]);
_ = J.M(ctx_385, N.fill, ref S[1434]);
_ = J.M(ctx_385, N.stroke, ref S[1435]);
} else if (J.Eq(J.Get(m_388, N.kind, ref S[1436]), (Val)("ray"))) { _ = J.Set(ctx_385, N.fillStyle, ref S[1437], "#5fd0ff");
_ = J.Set(ctx_385, N.strokeStyle, ref S[1438], "#06202c");
_ = J.M(ctx_385, N.beginPath, ref S[1439]);
_ = J.M(ctx_385, N.moveTo, ref S[1440], 0d, ((-J.N(u_389)) * 0.8d));
_ = J.M(ctx_385, N.quadraticCurveTo, ref S[1441], (J.N(u_389) * 1.2d), ((-J.N(u_389)) * 0.5d), (J.N(u_389) * 1.7d), (J.N(u_389) * 0.5d));
_ = J.M(ctx_385, N.quadraticCurveTo, ref S[1442], (J.N(u_389) * 0.6d), (J.N(u_389) * 0.2d), 0d, (J.N(u_389) * 0.9d));
_ = J.M(ctx_385, N.quadraticCurveTo, ref S[1443], ((-J.N(u_389)) * 0.6d), (J.N(u_389) * 0.2d), ((-J.N(u_389)) * 1.7d), (J.N(u_389) * 0.5d));
_ = J.M(ctx_385, N.quadraticCurveTo, ref S[1444], ((-J.N(u_389)) * 1.2d), ((-J.N(u_389)) * 0.5d), 0d, ((-J.N(u_389)) * 0.8d));
_ = J.M(ctx_385, N.fill, ref S[1445]);
_ = J.M(ctx_385, N.stroke, ref S[1446]);
} else if (J.Eq(J.Get(m_388, N.kind, ref S[1447]), (Val)("next"))) { double r_397 = (J.N(u_389) * (1.7d + (J.N(pulse_390) * 0.5d)));
_ = J.M(ctx_385, N.beginPath, ref S[1448]);
{ double k_398 = 0d;
for (; (k_398 < 10d); k_398++) { { double a_399 = (((k_398 * Math.PI) / 5d) - (Math.PI / 2d));
double q_400 = (J.T((k_398 % 2d)) ? (r_397 * 0.45d) : r_397);
_ = J.M(ctx_385, N.lineTo, ref S[1449], (Lib.Cos(a_399) * q_400), (Lib.Sin(a_399) * q_400));
} } }
_ = J.M(ctx_385, N.closePath, ref S[1450]);
_ = J.Set(ctx_385, N.fillStyle, ref S[1451], "#ffe680");
_ = J.Set(ctx_385, N.shadowColor, ref S[1452], "#ffd040");
_ = J.Set(ctx_385, N.shadowBlur, ref S[1453], (J.N(u_389) * 2.5d));
_ = J.M(ctx_385, N.fill, ref S[1454]);
_ = J.Set(ctx_385, N.shadowBlur, ref S[1455], 0d);
_ = J.Set(ctx_385, N.strokeStyle, ref S[1456], "#3a2a00");
_ = J.M(ctx_385, N.stroke, ref S[1457]);
} else if (J.Eq(J.Get(m_388, N.kind, ref S[1458]), (Val)("shard"))) { double r_401 = (J.N(u_389) * 0.9d);
_ = J.M(ctx_385, N.beginPath, ref S[1459]);
{ double k_402 = 0d;
for (; (k_402 < 8d); k_402++) { { double a_403 = ((k_402 * Math.PI) / 4d);
double q_404 = (J.T((k_402 % 2d)) ? (r_401 * 0.4d) : r_401);
_ = J.M(ctx_385, N.lineTo, ref S[1460], (Lib.Cos(a_403) * q_404), (Lib.Sin(a_403) * q_404));
} } }
_ = J.M(ctx_385, N.closePath, ref S[1461]);
_ = J.Set(ctx_385, N.fillStyle, ref S[1462], "#ffe27a");
_ = J.Set(ctx_385, N.strokeStyle, ref S[1463], "#3a2a05");
_ = J.M(ctx_385, N.fill, ref S[1464]);
_ = J.M(ctx_385, N.stroke, ref S[1465]);
} else if (J.Eq(J.Get(m_388, N.kind, ref S[1466]), (Val)("sable"))) { _ = J.M(ctx_385, N.beginPath, ref S[1467]);
_ = J.M(ctx_385, N.arc, ref S[1468], 0d, 0d, (J.N(u_389) * 0.8d), 0d, 7d);
_ = J.Set(ctx_385, N.fillStyle, ref S[1469], "#ffd98a");
_ = J.Set(ctx_385, N.strokeStyle, ref S[1470], "#2a1a06");
_ = J.M(ctx_385, N.fill, ref S[1471]);
_ = J.M(ctx_385, N.stroke, ref S[1472]);
}












_ = J.M(ctx_385, N.restore, ref S[1473]);
return default(Val);
}
public static Val Atlas_26_drawSide(Val self) { Val s_406 = default(Val);
Val I_407 = default(Val);
Val G_405 = J.Get(self, N.G, ref S[1474]);
s_406 = J.Get(G_405, N.state, ref S[1475]);
I_407 = J.Get(self, N.ISLE, ref S[1476]);
bool here_408 = J.Eq(J.C(worldOfLevel_16, J.Get(G_405, N.level, ref S[1477])), J.Get(self, N.world, ref S[1478]));
_ = J.Set(self, N.side, ref S[1481], J.Add(J.Get(self, N.world, ref S[1479]), J.Get(self, N.lastKey, ref S[1480])));
_ = J.Set(__13("atlas-title"), N.textContent, ref S[1483], J.GetK(WORLD_NAME_14, J.Get(self, N.world, ref S[1482])));
Val isles_409 = J.M(Lib.Object_keys(I_407), N.filter, ref S[1484], J.F1((_134, id_415) => (Val)(J.Eq(J.C(worldOfLevel_16, id_415), J.Get(self, N.world, ref S[1485])))));
double awake_410 = J.Len(J.M(isles_409, N.filter, ref S[1486], J.F1((_135, id_416) => J.GetK(s_406, J.Get(J.GetK(I_407, id_416), N.flag, ref S[1487])))));
_ = J.Set(__13("atlas-sub"), N.innerHTML, ref S[1488], string.Concat("Hearts awake &nbsp;", J.S(awake_410), " / ", J.S(J.Len(isles_409))));
Val g_411 = (J.T(out Val t135, (Val)(here_408)) ? J.M(self, N.goals, ref S[1489], J.Get(G_405, N.level, ref S[1490])) : t135);
_ = J.Set(__13("atlas-list"), N.innerHTML, ref S[1498], (J.T(g_411) ? (string.Concat("<div class=\"tk-title\">You are on ", J.S(J.Get(g_411, N.title, ref S[1491])), "</div>") + J.S(J.M(self, N.rowsHtml, ref S[1492], g_411))) : ("<div class=\"tk-title\">Still asleep</div>" + J.S((J.T(out Val t137, J.M(J.M(J.M(isles_409, N.filter, ref S[1493], J.F1((_136, id_417) => (Val)(!J.T(J.GetK(s_406, J.Get(J.GetK(I_407, id_417), N.flag, ref S[1494])))))), N.map, ref S[1495], J.F1((_137, id_418) => (Val)(string.Concat("<div class=\"tk-row\"><i></i><b>", J.S(J.Get(J.GetK(I_407, id_418), N.name, ref S[1496])), "</b></div>")))), N.join, ref S[1497], "")) ? t137 : (Val)("<div class=\"tk-row done\"><i>&#10003;</i><b>All awake</b></div>"))))));
Val nx_412 = J.M(self, N.next, ref S[1499]);
if (J.T(nx_412)) { _ = J.Set(J.Tmp(out Val t138, __13("atlas-list")), N.innerHTML, ref S[1502], J.Add(J.Get(t138, N.innerHTML, ref S[1500]), (Val)(string.Concat("<div class=\"tk-next\"><span>Next</span>", J.S(J.Get(nx_412, N.t, ref S[1501])), "</div>"))));
}
Val key_413 = J.A(J.A("next", "Next"), J.A("lamp", "Goal"), J.A("lampdone", "Done"), J.A("heart", "Heartstone"), J.A("bloom", "Heart blossom trial"), J.A("spark", "Lost sparkling"), J.A("wisp", "Wisp to befriend"), J.A("cache", "Wayfarer's cache"), J.A("guard", "Guardian"), J.A("ship", "Sky-ship"), J.A("ferry", "Ferry stone"), J.A("sable", "Sable"), J.A("ray", "Loft the skyray"));
_ = J.Set(__13("atlas-key"), N.innerHTML, ref S[1505], J.M(J.M(key_413, N.map, ref S[1503], J.F1((_138, p138_0) => { Val k_419 = J.At(p138_0, 0d);
Val t_420 = J.At(p138_0, 1d);
return (Val)(string.Concat(new string[] { "<div class=\"key\"><canvas data-k=\"", J.S(k_419), "\" width=\"40\" height=\"40\"></canvas>", J.S(t_420), "</div>" })); })), N.join, ref S[1504], ""));
{ Arr t140 = J.It(J.M(__13("atlas-key"), N.querySelectorAll, ref S[1506], "canvas")); for (int it140 = 0; it140 < t140.n; it140++) { Val c_421 = t140.a[it140];
{ Val k_422 = J.Get(J.Get(c_421, N.dataset, ref S[1507]), N.k, ref S[1508]);
Val ctx_423 = J.M(c_421, N.getContext, ref S[1509], "2d");
_ = J.M(self, N.mark, ref S[1510], ctx_423, 20d, 20d, J.O(L23, (J.Eq(k_422, (Val)("lampdone")) ? (Val)("lamp") : k_422), J.Eq(k_422, (Val)("lampdone")), "#ff9a4a"), 8d, 1d);
} } }
bool more_414 = (J.Len(J.M(self, N.worldsKnown, ref S[1512])) > 1d);
_ = J.Set(__13("atlas-help"), N.innerHTML, ref S[1513], ((more_414 ? "<span class=\"btn\">LB</span> <span class=\"btn\">RB</span> other worlds &nbsp; " : "") + string.Concat("<span class=\"btn b\">B</span> or ", M_ui.VIEW_BTN_4, " close")));
return default(Val);
}
public static Val __13(string id_27) => J.M(Lib.g_document, N.getElementById, ref S[1514], id_27);
public static Val sum_25(Val a_28) => J.M((J.T(out Val t142, a_28) ? t142 : J.A()), N.reduce, ref S[1515], J.F2((_141, x_29, y_30) => J.Add(x_29, (Val)((J.T(y_30) ? 1d : 0d)))), 0d);
}
}

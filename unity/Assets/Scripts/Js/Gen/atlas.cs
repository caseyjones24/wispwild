// Written by unity/tools/translate from src/atlas.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_atlas {
static readonly Site[] S = new Site[1538];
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
TASK_20 = J.O(L3, "Take the piece of the sun from the tower", "Get the piece out of the spring", "Shake the piece out of the great bell", "Gather more lights than Moss", "Seal the ash vents", "Light the forges", "Ring the glass bells", "Douse the ember nests", "Light the watchfires", "Wind the clocks", "Sound the conch shrines", "Open the sunflowers", "Light the moon beacons", "Wake the sundials", "Strike the lightning rods", "Light the prism lamps", "Light the echo lamps", "Light the glowcaps", "Light the pearl lamps", "Light the brass lamps", "Ring the gongs", "Light the beacons", "Light the beacons", "Light the beacons", "Light the beacons", "Fill the folds", "Light the beacons", "Light the beacons", "Light the kilns", "Light the beacons", "Light the stage lanterns", "Light the frost lanterns", "Light the lanterns");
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
{ _ = row_40((Val)(("wisp:" + J.S(k_57))), (Val)(string.Concat("Befriend the ", J.S(J.Add(J.M(J.At(k_57, 0d), N.toUpperCase, ref S[58]), J.M(k_57, N.slice, ref S[59], 1d))), " wisp")), (Val)(((J.T(J.M(J.Get(s_37, N.wisps, ref S[60]), N.includes, ref S[61], k_57)) || J.T((J.NN(out Val t13, J.Get(s_37, N.loss, ref S[62])) ? J.M(J.Get(t13, N.wisps, ref S[63]), N.includes, ref S[64], k_57) : default(Val)))) ? 1d : 0d)), default(Val));
} } }
if (J.T(J.GetK(TASK_20, level_35))) { if (J.T(J.GetK(J.Get(G_36, N.showpiece, ref S[65]), level_35))) { _ = row_40((Val)("lamps"), J.GetK(TASK_20, level_35), (Val)((J.T(J.Get(J.GetK(J.Get(G_36, N.showpiece, ref S[66]), level_35), N.taken, ref S[67])) ? 1d : 0d)), default(Val));
} else { _ = row_40((Val)("lamps"), J.GetK(TASK_20, level_35), J.M(self, N.lampsDone, ref S[68], level_35), 3d);
}
}
if (J.Eq(level_35, (Val)("hush"))) { _ = row_40((Val)("climb"), (Val)("Climb to the top"), (Val)(((J.T(J.Get(s_37, N.heart3, ref S[69])) || !J.Eq(J.Get(J.Get(G_36, N.hush, ref S[70]), N.state, ref S[71]), (Val)("sleep"))) ? 1d : 0d)), default(Val));
_ = row_40((Val)("hush"), (Val)("Defeat the Hush"), (Val)((J.T(J.Get(s_37, N.heart3, ref S[72])) ? 1d : 0d)), default(Val));
} else if (J.T((J.NN(out Val t14, J.GetK(I_38, level_35)) ? J.Get(t14, N.flag, ref S[73]) : default(Val)))) { _ = row_40((Val)("heart"), (Val)("Wake the heartstone"), (Val)((J.T(J.GetK(s_37, J.Get(J.GetK(I_38, level_35), N.flag, ref S[74]))) ? 1d : 0d)), default(Val));
}

Val gd_42 = (J.NN(out Val t15, J.Get(G_36, N.guardians, ref S[75])) ? J.M(J.Get(t15, N.all, ref S[76]), N.find, ref S[77], J.F1((_7, g_58) => (Val)(J.Eq(J.Get(g_58, N.isle, ref S[78]), level_35)))) : default(Val));
if (J.T(gd_42)) { _ = row_40((Val)("guard"), (Val)(((J.T(J.GetK(s_37, J.Get(J.GetK(I_38, level_35), N.flag, ref S[79]))) || J.T(J.Get(gd_42, N.dead, ref S[80]))) ? string.Concat("Defeat ", J.S(J.Get(gd_42, N.name, ref S[81]))) : string.Concat("Or call out ", J.S(J.Get(gd_42, N.name, ref S[82]))))), (Val)((J.T(J.Get(gd_42, N.dead, ref S[83])) ? 1d : 0d)), default(Val));
}
if (((J.T(J.Get(G_36, N.story, ref S[84])) && J.T(J.GetK(s_37, (J.NN(out Val t16, J.GetK(I_38, level_35)) ? J.Get(t16, N.flag, ref S[85]) : default(Val))))) && J.T(J.GetK(M_story.PAGES_15, level_35)))) { _ = row_40((Val)("page"), (Val)("Read the page by the heartstone"), (Val)((J.T(J.GetK(J.Get(J.Get(J.Get(G_36, N.story, ref S[86]), N.S, ref S[87]), N.pages, ref S[88]), level_35)) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("dusk")) && !J.T(J.Get(J.Get(G_36, N.glim, ref S[89]), N.taken, ref S[90])))) { _ = row_40((Val)("lights"), (Val)("Lights with you"), (Val)(Lib.Min((J.T((J.NN(out Val t17, J.Get(J.Get(J.Get(G_36, N.kin, ref S[91]), N.a, ref S[92]), N.dusk, ref S[93])) ? J.Get(t17, N.with, ref S[94]) : default(Val))) ? 100d : 89d), J.N(J.Get(J.Get(G_36, N.glim, ref S[95]), N.n, ref S[96])))), (J.T((J.NN(out Val t18, J.Get(J.Get(J.Get(G_36, N.kin, ref S[97]), N.a, ref S[98]), N.dusk, ref S[99])) ? J.Get(t18, N.with, ref S[100]) : default(Val))) ? 100d : 89d));
}
if ((J.Eq(level_35, (Val)("mist")) && J.T(J.Get(s_37, N.heart2, ref S[101])))) { _ = row_40((Val)("go:reed"), (Val)("Find where the fish came from"), (Val)((J.T((J.NN(out Val t19, J.Get(s_37, N.reed, ref S[102])) ? J.Get(t19, N.met, ref S[103]) : default(Val))) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("gale")) && J.T(J.Get(s_37, N.heart4, ref S[104])))) { _ = row_40((Val)("go:down"), (Val)("Find out who's calling from the hills"), (Val)((J.T((J.NN(out Val t20, J.Get(s_37, N.down, ref S[105])) ? J.Get(t20, N.met, ref S[106]) : default(Val))) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("dusk")) && J.T(J.Get(s_37, N.heart5, ref S[107])))) { _ = row_40((Val)("go:holl"), (Val)("Take the road south"), (Val)((J.T((J.NN(out Val t21, J.Get(s_37, N.holl, ref S[108])) ? J.Get(t21, N.met, ref S[109]) : default(Val))) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("hush")) && J.T(J.Get(s_37, N.heart3, ref S[110])))) { _ = row_40((Val)("go:fair"), (Val)("Follow the music"), (Val)((J.T((J.NN(out Val t22, J.Get(s_37, N.fair, ref S[111])) ? J.Get(t22, N.met, ref S[112]) : default(Val))) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("main")) && J.T(J.Get(s_37, N.heart, ref S[113])))) { _ = row_40((Val)("go:wick"), (Val)("Fly the old balloon"), (Val)((J.T((J.NN(out Val t23, J.Get(s_37, N.wick, ref S[114])) ? J.Get(t23, N.met, ref S[115]) : default(Val))) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("gale")) && J.T(J.Get(s_37, N.heart4, ref S[116])))) { _ = row_40((Val)("ray"), (Val)("Meet Loft the skyray"), (Val)((J.T(J.Get(s_37, N.ray, ref S[117])) ? 1d : 0d)), default(Val));
}
if (J.Eq(level_35, (Val)("sun"))) { Val su_59 = (J.T(out Val t24, J.Get(s_37, N.sun, ref S[118])) ? t24 : (Val)J.O0());
_ = row_40((Val)("lamps"), (Val)("Light the three sun lamps"), J.M((J.T(out Val t25, J.Get(su_59, N.lamps, ref S[119])) ? t25 : J.A()), N.reduce, ref S[120], J.F2((_8, a_60, c_61) => J.Add(a_60, c_61)), 0d), 3d);
_ = row_40((Val)("core"), (Val)("Reach the core"), (Val)((J.T(J.Get(su_59, N.done, ref S[121])) ? 1d : 0d)), default(Val));
if (J.T(J.Get(su_59, N.done, ref S[122]))) { _ = row_40((Val)("give"), (Val)("Give the light back"), (Val)(((J.T(J.Get(su_59, N.given, ref S[123])) || J.T(J.Get(s_37, N.sunEnd, ref S[124]))) ? 1d : 0d)), default(Val));
}
}
{ Arr t26 = J.It((J.T(out Val t27, (J.NN(out Val t28, J.Get(G_36, N.missions, ref S[125])) ? J.M(t28, N.rows, ref S[126], level_35) : default(Val))) ? t27 : J.A())); for (int it26 = 0; it26 < t26.n; it26++) { Val m_62 = t26.a[it26];
{ _ = row_40(J.Get(m_62, N.k, ref S[127]), J.Get(m_62, N.t, ref S[128]), J.Get(m_62, N.n, ref S[129]), J.Get(m_62, N.of, ref S[130]));
} } }
Val t29 = J.M(J.Get(G_36, N.quests, ref S[131]), N.countOn, ref S[132], level_35);
Val ba_43 = J.At(t29, 0d);
Val bb_44 = J.At(t29, 1d);
if (J.T(bb_44)) { _ = row_40((Val)("blossoms"), (Val)("Heart blossoms"), ba_43, bb_44);
}
Val sp_45 = J.M(J.Get(G_36, N.sparks, ref S[133]), N.filter, ref S[134], J.F1((_9, q_63) => (Val)(J.Eq(J.Get(q_63, N.isle, ref S[135]), level_35))));
if (J.T(J.Len(sp_45))) { _ = row_40((Val)("sparks"), (Val)("Sparklings"), (Val)(J.Len(J.M(sp_45, N.filter, ref S[136], J.F1((_10, q_64) => J.Get(q_64, N.taken, ref S[137]))))), J.Len(sp_45));
}
return J.O(L8, title_41, rows_39);
}
public static Val Atlas_26_lamps(Val self, Val id_65) { Val s_67 = default(Val);
Val I_68 = default(Val);
Val ci_69 = default(Val);
Val ex_70 = default(Val);
Val G_66 = J.Get(self, N.G, ref S[138]);
s_67 = J.Get(G_66, N.state, ref S[139]);
I_68 = J.Get(self, N.ISLE, ref S[140]);
if (J.T(J.GetK(J.Get(G_66, N.showpiece, ref S[141]), id_65))) { return J.A(J.O(L9, J.Get(J.GetK(J.Get(G_66, N.showpiece, ref S[142]), id_65), N.T, ref S[143]), J.Get(J.GetK(J.Get(G_66, N.showpiece, ref S[144]), id_65), N.taken, ref S[145])));
}
if (J.T(J.GetK(J.Get(G_66, N.lampsOf, ref S[146]), id_65))) { return J.M(J.GetK(J.Get(G_66, N.lampsOf, ref S[147]), id_65), N.map, ref S[148], J.F2((_12, b_71, i_72) => J.O(L9, J.Get(b_71, N.pos, ref S[149]), !!J.T(J.GetK(J.GetK(s_67, J.Get(J.GetK(I_68, id_65), N.lampKey, ref S[150])), i_72)))));
}
if (J.Eq(id_65, (Val)("cinder"))) { return J.M(J.Get(J.Get(G_66, N.cinder, ref S[151]), N.vents, ref S[152]), N.map, ref S[153], J.F2((_13, v_73, i_74) => J.O(L9, J.Get(v_73, N.pos, ref S[154]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.cinder, ref S[155]), N.vents, ref S[156]), i_74)))));
}
ci_69 = J.GetK(J.O(L10, J.A(J.Get(J.Get(G_66, N.cisles, ref S[157]), N.forges, ref S[158]), "forge"), J.A(J.Get(J.Get(G_66, N.cisles, ref S[159]), N.bells, ref S[160]), "bells"), J.A(J.Get(J.Get(G_66, N.cisles, ref S[161]), N.nests, ref S[162]), "nests")), id_65);
if (J.T(ci_69)) { return J.M(J.At(ci_69, 0d), N.map, ref S[163], J.F2((_14, f_75, i_76) => J.O(L9, J.Get(f_75, N.pos, ref S[164]), !!J.T(J.GetK(J.GetK(J.Get(s_67, N.cisles, ref S[165]), J.At(ci_69, 1d)), i_76)))));
}
ex_70 = J.GetK(J.O(L11, J.A(J.Get(J.Get(G_66, N.rime, ref S[166]), N.fires, ref S[167]), "fires"), J.A(J.Get(J.Get(G_66, N.clock, ref S[168]), N.clocks, ref S[169]), "clocks"), J.A(J.Get(J.Get(G_66, N.tide, ref S[170]), N.shrines, ref S[171]), "shrines")), id_65);
if (J.Eq(id_65, (Val)("bub"))) { return J.M(J.Get(J.Get(G_66, N.bub, ref S[172]), N.lamps, ref S[173]), N.map, ref S[174], J.F1((_15, l_77) => J.O(L9, J.Get(l_77, N.pos, ref S[175]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.bub, ref S[176]), N.lamps, ref S[177]), J.Get(l_77, N.pearl, ref S[178]))))));
}
if (J.Eq(id_65, (Val)("tee"))) { return J.M(J.Get(J.Get(G_66, N.tee, ref S[179]), N.lamps, ref S[180]), N.map, ref S[181], J.F1((_16, l_78) => J.O(L9, J.Get(l_78, N.pos, ref S[182]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.tee, ref S[183]), N.lamps, ref S[184]), J.Get(l_78, N.i, ref S[185]))))));
}
if (J.Eq(id_65, (Val)("roll"))) { return J.M(J.Get(J.Get(G_66, N.roll, ref S[186]), N.gongs, ref S[187]), N.map, ref S[188], J.F1((_17, g_79) => J.O(L9, J.Get(g_79, N.pos, ref S[189]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.roll, ref S[190]), N.gongs, ref S[191]), J.Get(g_79, N.i, ref S[192]))))));
}
if (J.Eq(id_65, (Val)("ring"))) { return J.M(J.Get(J.Get(G_66, N.ring, ref S[193]), N.lamps, ref S[194]), N.map, ref S[195], J.F1((_18, l_80) => J.O(L9, J.Get(l_80, N.pos, ref S[196]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.ring, ref S[197]), N.lamps, ref S[198]), J.Get(l_80, N.i, ref S[199]))))));
}
if (J.Eq(id_65, (Val)("year"))) { return J.M(J.Get(J.Get(G_66, N.year, ref S[200]), N.lamps, ref S[201]), N.map, ref S[202], J.F1((_19, l_81) => J.O(L9, J.Get(l_81, N.pos, ref S[203]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.year, ref S[204]), N.lamps, ref S[205]), J.Get(l_81, N.i, ref S[206]))))));
}
if (J.Eq(id_65, (Val)("tind"))) { return J.M(J.Get(J.Get(G_66, N.tind, ref S[207]), N.lamps, ref S[208]), N.map, ref S[209], J.F1((_20, l_82) => J.O(L9, J.Get(l_82, N.pos, ref S[210]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.tind, ref S[211]), N.lamps, ref S[212]), J.Get(l_82, N.i, ref S[213]))))));
}
if (J.Eq(id_65, (Val)("weir"))) { return J.M(J.Get(J.Get(G_66, N.weir, ref S[214]), N.lamps, ref S[215]), N.map, ref S[216], J.F1((_21, l_83) => J.O(L9, J.Get(l_83, N.pos, ref S[217]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.weir, ref S[218]), N.lamps, ref S[219]), J.Get(l_83, N.i, ref S[220]))))));
}
if (J.Eq(id_65, (Val)("trun"))) { return J.M(J.Get(J.Get(G_66, N.trun, ref S[221]), N.lamps, ref S[222]), N.map, ref S[223], J.F1((_22, l_84) => J.O(L9, J.Get(l_84, N.pos, ref S[224]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.trun, ref S[225]), N.lamps, ref S[226]), J.Get(l_84, N.i, ref S[227]))))));
}
if (J.Eq(id_65, (Val)("lode"))) { return J.M(J.Get(J.Get(G_66, N.lode, ref S[228]), N.lamps, ref S[229]), N.map, ref S[230], J.F1((_23, l_85) => J.O(L9, J.Get(l_85, N.pos, ref S[231]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.lode, ref S[232]), N.lamps, ref S[233]), J.Get(l_85, N.i, ref S[234]))))));
}
if (J.Eq(id_65, (Val)("slip"))) { return J.M(J.Get(J.Get(G_66, N.slip, ref S[235]), N.lamps, ref S[236]), N.map, ref S[237], J.F1((_24, l_86) => J.O(L9, J.Get(l_86, N.pos, ref S[238]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.slip, ref S[239]), N.lamps, ref S[240]), J.Get(l_86, N.i, ref S[241]))))));
}
if (J.Eq(id_65, (Val)("span"))) { return J.M(J.Get(J.Get(G_66, N.span, ref S[242]), N.lamps, ref S[243]), N.map, ref S[244], J.F1((_25, l_87) => J.O(L9, J.Get(l_87, N.pos, ref S[245]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.span, ref S[246]), N.lamps, ref S[247]), J.Get(l_87, N.i, ref S[248]))))));
}
if (J.Eq(id_65, (Val)("mum"))) { return J.M(J.Get(J.Get(G_66, N.mum, ref S[249]), N.lamps, ref S[250]), N.map, ref S[251], J.F1((_26, l_88) => J.O(L9, J.Get(l_88, N.pos, ref S[252]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.mum, ref S[253]), N.lamps, ref S[254]), J.Get(l_88, N.i, ref S[255]))))));
}
if (J.Eq(id_65, (Val)("gliss"))) { return J.M(J.Get(J.Get(G_66, N.gliss, ref S[256]), N.lamps, ref S[257]), N.map, ref S[258], J.F1((_27, l_89) => J.O(L9, J.Get(l_89, N.pos, ref S[259]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.gliss, ref S[260]), N.lamps, ref S[261]), J.Get(l_89, N.i, ref S[262]))))));
}
if (J.Eq(id_65, (Val)("sway"))) { return J.M(J.Get(J.Get(G_66, N.sway, ref S[263]), N.lamps, ref S[264]), N.map, ref S[265], J.F1((_28, l_90) => J.O(L9, J.Get(l_90, N.pos, ref S[266]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.sway, ref S[267]), N.lamps, ref S[268]), J.Get(l_90, N.i, ref S[269]))))));
}
if (J.Eq(id_65, (Val)("wool"))) { return J.M(J.Get(J.Get(G_66, N.wool, ref S[270]), N.lamps, ref S[271]), N.map, ref S[272], J.F1((_29, l_91) => J.O(L9, J.Get(l_91, N.pos, ref S[273]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.wool, ref S[274]), N.lamps, ref S[275]), J.Get(l_91, N.i, ref S[276]))))));
}
if (J.Eq(id_65, (Val)("cap"))) { return J.M(J.Get(J.Get(G_66, N.cap, ref S[277]), N.lamps, ref S[278]), N.map, ref S[279], J.F1((_30, l_92) => J.O(L9, J.Get(l_92, N.pos, ref S[280]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.cap, ref S[281]), N.lamps, ref S[282]), J.Get(l_92, N.i, ref S[283]))))));
}
if (J.Eq(id_65, (Val)("echo"))) { return J.M(J.Get(J.Get(G_66, N.echo, ref S[284]), N.lamps, ref S[285]), N.map, ref S[286], J.F1((_31, l_93) => J.O(L9, J.Get(l_93, N.pos, ref S[287]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.echo, ref S[288]), N.lamps, ref S[289]), J.Get(l_93, N.i, ref S[290]))))));
}
if (J.Eq(id_65, (Val)("prism"))) { return J.M(J.Get(J.Get(G_66, N.prism, ref S[291]), N.lamps, ref S[292]), N.map, ref S[293], J.F1((_32, l_94) => J.O(L9, J.Get(l_94, N.pos, ref S[294]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.prism, ref S[295]), N.lamps, ref S[296]), J.Get(l_94, N.i, ref S[297]))))));
}
if (J.Eq(id_65, (Val)("storm"))) { return J.M(J.Get(J.Get(G_66, N.storm, ref S[298]), N.rods, ref S[299]), N.map, ref S[300], J.F1((_33, r_95) => J.O(L9, J.Get(r_95, N.pos, ref S[301]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.storm, ref S[302]), N.rods, ref S[303]), J.Get(r_95, N.i, ref S[304]))))));
}
if (J.Eq(id_65, (Val)("dune"))) { return J.M(J.Get(J.Get(G_66, N.dune, ref S[305]), N.dials, ref S[306]), N.map, ref S[307], J.F1((_34, d_96) => J.O(L9, J.Get(d_96, N.pos, ref S[308]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.dune, ref S[309]), N.dials, ref S[310]), J.Get(d_96, N.i, ref S[311]))))));
}
if (J.Eq(id_65, (Val)("moon"))) { return J.M(J.Get(J.Get(G_66, N.moon, ref S[312]), N.bridges, ref S[313]), N.map, ref S[314], J.F1((_35, b_97) => J.O(L9, J.Get(J.Get(b_97, N.beacon, ref S[315]), N.pos, ref S[316]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.moon, ref S[317]), N.beacons, ref S[318]), J.Get(b_97, N.k, ref S[319]))))));
}
if (J.Eq(id_65, (Val)("bloom"))) { return J.M(J.Get(J.Get(G_66, N.bloom, ref S[320]), N.mesas, ref S[321]), N.map, ref S[322], J.F1((_36, m_98) => J.O(L9, J.Get(m_98, N.c, ref S[323]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.bloom, ref S[324]), N.flowers, ref S[325]), J.Get(m_98, N.k, ref S[326]))))));
}
return (J.T(ex_70) ? J.M(J.At(ex_70, 0d), N.map, ref S[327], J.F2((_37, f_99, i_100) => J.O(L9, J.Get(f_99, N.pos, ref S[328]), !!J.T(J.GetK(J.GetK(J.GetK(s_67, id_65), J.At(ex_70, 1d)), i_100))))) : J.A());
}
public static Val Atlas_26_next(Val self) { Val G_101 = default(Val);
Val I_103 = default(Val);
Val lv_104 = default(Val);
Val pl_105 = default(Val);
Val M_110 = default(Val);
G_101 = J.Get(self, N.G, ref S[329]);
Val s_102 = J.Get(G_101, N.state, ref S[330]);
I_103 = J.Get(self, N.ISLE, ref S[331]);
lv_104 = J.Get(G_101, N.level, ref S[332]);
pl_105 = J.Get(J.Get(G_101, N.player, ref S[333]), N.pos, ref S[334]);
Val W_106 = (J.T(out Val t30, J.Get(s_102, N.wonders, ref S[335])) ? t30 : (Val)J.O0());
{ Val q_113 = (J.NN(out Val t31, J.Get(G_101, N.lands, ref S[336])) ? J.M(t31, N.next, ref S[337], lv_104) : default(Val));
if (J.T(q_113)) { return q_113;
}
}
Val near_107(Val list_114) => (J.NN(out Val t32, J.At(J.M(J.M(list_114, N.filter, ref S[338], J.F1((_40, q_115) => (Val)(!J.T(J.Get(q_115, N.done, ref S[339]))))), N.sort, ref S[340], J.F2((_41, a_116, b_117) => (Val)((Lib.Hypot((J.Xn(J.Get(a_116, N.pos, ref S[341]), ref S[342]) - J.Xn(pl_105, ref S[343])), (J.Zn(J.Get(a_116, N.pos, ref S[344]), ref S[345]) - J.Zn(pl_105, ref S[346]))) - Lib.Hypot((J.Xn(J.Get(b_117, N.pos, ref S[347]), ref S[348]) - J.Xn(pl_105, ref S[349])), (J.Zn(J.Get(b_117, N.pos, ref S[350]), ref S[351]) - J.Zn(pl_105, ref S[352]))))))), 0d)) ? J.Get(t32, N.pos, ref S[353]) : default(Val));
Val isle_108(Val id_118, string how_119, Val at_120) { if (!J.Eq(lv_104, id_118)) { return J.O(L12, how_119, at_120, "go");
}
Val one_121 = J.GetK(J.Get(G_101, N.showpiece, ref S[354]), id_118);
if ((J.T(one_121) && !J.T(J.Get(J.GetK(J.Get(G_101, N.heartOf, ref S[355]), id_118), N.ready, ref S[356])))) { return (J.T(J.Get(one_121, N.taken, ref S[357])) ? J.O(L12, (J.T(out Val t33, J.Get(one_121, N.after, ref S[358])) ? t33 : (Val)("Jump")), Val.Null, id_118) : J.O(L12, J.GetK(TASK_20, id_118), J.Get(one_121, N.T, ref S[359]), id_118));
}
Val ls_122 = J.M(self, N.lamps, ref S[360], id_118);
double n_123 = J.Len(J.M(ls_122, N.filter, ref S[361], J.F1((_43, q_124) => J.Get(q_124, N.done, ref S[362]))));
if (((n_123 < 3d) && !J.T(J.Get(J.GetK(J.Get(G_101, N.heartOf, ref S[363]), id_118), N.ready, ref S[364])))) { return J.O(L12, string.Concat(J.S(J.GetK(TASK_20, id_118)), " &nbsp;", J.S(n_123), " / 3"), near_107(ls_122), id_118);
}
return J.O(L12, "Wake the heartstone", J.Get(J.GetK(J.Get(G_101, N.heartOf, ref S[365]), id_118), N.pos, ref S[366]), id_118);
}
Val ferry_109 = J.O(L13, J.X(J.Get(G_101, N.ferryStone, ref S[367]), ref S[368]), J.Z(J.Get(G_101, N.ferryStone, ref S[369]), ref S[370]));
M_110 = J.Get(G_101, N.missions, ref S[371]);
Val tail_111() { Val ids_125 = J.M(Lib.Object_keys(I_103), N.filter, ref S[372], J.F1((_45, id_129) => (J.NN(out Val t34, M_110) ? J.M(J.M(t34, N.rows, ref S[373], id_129), N.some, ref S[374], J.F1((_46, r_130) => (Val)(J.Lt(J.Get(r_130, N.n, ref S[377]), J.Get(r_130, N.of, ref S[378]))))) : default(Val))));
Val mi_126 = (J.T(J.M(ids_125, N.includes, ref S[379], lv_104)) ? lv_104 : J.At(ids_125, 0d));
if (J.T(mi_126)) { return J.O(L12, string.Concat("There are still jobs to do on ", J.S(J.Get(J.GetK(I_103, mi_126), N.name, ref S[380]))), Val.Null, mi_126);
}
Val gd_127 = J.M(J.Get(J.Get(G_101, N.guardians, ref S[381]), N.all, ref S[382]), N.find, ref S[383], J.F1((_47, g_131) => (Val)(!J.T(J.Get(g_131, N.dead, ref S[384])))));
if (J.T(gd_127)) { return J.O(L14, string.Concat(J.S(J.Add(J.M(J.At(J.Get(gd_127, N.name, ref S[385]), 0d), N.toUpperCase, ref S[386]), J.M(J.Get(gd_127, N.name, ref S[387]), N.slice, ref S[388], 1d))), " still waits on ", J.S(J.Get(J.GetK(I_103, J.Get(gd_127, N.isle, ref S[389])), N.name, ref S[390]))), (J.Eq(lv_104, J.Get(gd_127, N.isle, ref S[391])) ? J.Get(gd_127, N.home, ref S[392]) : Val.Null));
}
double left_128 = (J.Len(J.Get(J.Get(G_101, N.quests, ref S[393]), N.all, ref S[394])) - J.N(J.M(J.Get(G_101, N.quests, ref S[395]), N.count, ref S[396])));
if (J.T(left_128)) { return J.O(L14, string.Concat(J.S(left_128), " heart blossoms still sleep"), Val.Null);
}
return Val.Null;
}
if (!J.T(J.Len(J.Get(s_102, N.wisps, ref S[397])))) { return J.O(L14, "Say hello to the little light by Sable's cottage", J.Get(J.Get(J.Get(J.Get(G_101, N.wisps, ref S[398]), N.ember, ref S[399]), N.obj, ref S[400]), N.position, ref S[401]));
}
if (!J.T(J.Get(s_102, N.heart, ref S[402]))) { { Arr t35 = J.It(J.Get(WISP_ON_23, N.main, ref S[403])); for (int it35 = 0; it35 < t35.n; it35++) { Val k_132 = t35.a[it35];
{ if ((!J.T(J.M(J.Get(s_102, N.wisps, ref S[404]), N.includes, ref S[405], k_132)) && J.Eq(lv_104, (Val)("main")))) { return J.O(L14, "A Gale wisp is hiding on Emberfall's hill", J.Get(J.Get(J.GetK(J.Get(G_101, N.wisps, ref S[406]), k_132), N.obj, ref S[407]), N.position, ref S[408]));
}
} } }
return isle_108((Val)("main"), "Cross the bridge to Emberfall", J.Get(J.Get(J.Get(G_101, N.heartOf, ref S[409]), N.main, ref S[410]), N.pos, ref S[411]));
}
if (((J.N(J.M(J.Get(G_101, N.road, ref S[414]), N.waiting, ref S[415])) > 0d) && (J.T(J.M(J.A("home", "main", "wick"), N.includes, ref S[416], lv_104)) || !J.T(J.Get(s_102, N.lighthouse, ref S[417]))))) { return (J.Eq(lv_104, (Val)("home")) ? J.O(L14, "Put the piece in the lighthouse", J.Get(J.Get(G_101, N.road, ref S[418]), N.door, ref S[419])) : J.O(L14, "Take the piece of the sun home to Sable", J.Get(J.Get(G_101, N.keeper, ref S[420]), N.pos, ref S[421])));
}
if ((J.Eq(J.Get(J.Get(J.Get(G_101, N.road, ref S[422]), N.S, ref S[423]), N.lantern, ref S[424]), (Val)(1d)) && J.Eq(lv_104, (Val)("home")))) { return J.O(L14, "Hang Lark's lantern in the lighthouse", J.Get(J.Get(G_101, N.road, ref S[425]), N.door, ref S[426]));
}
if (!J.T(J.Get(s_102, N.lighthouse, ref S[427]))) { return J.O(L14, "Talk to Sable", J.Get(J.Get(G_101, N.keeper, ref S[428]), N.pos, ref S[429]));
}
if (((!J.T((J.NN(out Val t36, J.Get(s_102, N.wick, ref S[430])) ? J.Get(t36, N.night, ref S[431]) : default(Val))) && !J.T(J.Get(s_102, N.heart2, ref S[432]))) && !J.Eq(lv_104, (Val)("mist")))) { return J.O(L12, "Fly the balloon to Highwick", J.Get(J.Get(J.Get(J.Get(G_101, N.lands, ref S[433]), N.wick, ref S[434]), N.balloon, ref S[435]), N.pos, ref S[436]), "main");
}
if ((!J.T(J.M(J.Get(s_102, N.wisps, ref S[437]), N.includes, ref S[438], "tide")) && !J.T(J.M(J.Get(G_101, N.loss, ref S[439]), N.gone, ref S[440])))) { return (J.Eq(lv_104, (Val)("mist")) ? J.O(L14, "A Tide wisp is waiting on Mistmere", J.Get(J.Get(J.Get(J.Get(G_101, N.wisps, ref S[441]), N.tide, ref S[442]), N.obj, ref S[443]), N.position, ref S[444])) : J.O(L14, "Ride the ferry stone to Mistmere", ferry_109));
}
if (((J.Eq(lv_104, (Val)("gale")) && !J.T(J.M(J.Get(s_102, N.wisps, ref S[445]), N.includes, ref S[446], "terra"))) && !J.T(J.M(J.Get(G_101, N.loss, ref S[447]), N.gone, ref S[448])))) { return J.O(L14, "A Terra wisp is hiding on Galecrest", J.Get(J.Get(J.Get(J.Get(G_101, N.wisps, ref S[449]), N.terra, ref S[450]), N.obj, ref S[451]), N.position, ref S[452]));
}
{ Arr t37 = (kept1 ??= J.It(J.A("mist", "gale", "dusk"))); for (int it37 = 0; it37 < t37.n; it37++) { Val id_133 = t37.a[it37];
{ if (!J.T(J.GetK(s_102, J.Get(J.GetK(I_103, id_133), N.flag, ref S[453])))) { return isle_108(id_133, string.Concat("Ride the ferry stone to ", J.S(J.Get(J.GetK(I_103, id_133), N.name, ref S[454]))), ferry_109);
}
} } }
if (!J.T(J.Get(s_102, N.heart3, ref S[455]))) { return (J.Eq(lv_104, (Val)("hush")) ? J.O(L14, "Climb Hushpeak and face the Hush", J.Get(J.Get(G_101, N.heart3, ref S[456]), N.pos, ref S[457])) : J.O(L14, "Ride the ferry stone to Hushpeak", ferry_109));
}
if (J.T(J.Get(s_102, N.sunEnd, ref S[458]))) { return tail_111();
}
if (!J.T(J.Get(J.Get(J.Get(G_101, N.loss, ref S[459]), N.S, ref S[460]), N.done, ref S[461]))) { if (J.T(J.Get(J.Get(J.Get(G_101, N.loss, ref S[462]), N.S, ref S[463]), N.supper, ref S[464]))) { Val q_134 = (J.T(out Val t38, (Val)(J.Eq(lv_104, (Val)("fair")))) ? J.M(J.Get(J.Get(G_101, N.lands, ref S[465]), N.fair, ref S[466]), N.next, ref S[467]) : t38);
if (J.T(q_134)) { return q_134;
}
}
return J.M(J.Get(G_101, N.loss, ref S[468]), N.next, ref S[469]);
}
if (!J.T(J.Get(W_106, N.cinder, ref S[470]))) { Val st_135 = J.Get(J.Get(G_101, N.wonders, ref S[471]), N.stones, ref S[472]);
double n_136 = J.Len(J.M(st_135, N.filter, ref S[473], J.F1((_48, q_137) => J.Get(q_137, N.lit, ref S[474]))));
if ((n_136 < 5d)) { return J.O(L14, string.Concat("Duskmoor's star stones are dark &nbsp;", J.S(n_136), " / 5"), near_107(J.M(st_135, N.map, ref S[475], J.F1((_49, q_138) => J.O(L9, J.Get(q_138, N.pos, ref S[476]), J.Get(q_138, N.lit, ref S[477]))))));
}
return J.O(L14, "Look through the old telescope on Duskmoor", J.Get(J.Get(G_101, N.wonders, ref S[478]), N.door, ref S[479]));
}
Val sail_112(Val w_139) => J.O(L14, string.Concat("Sail the sky-ship to ", J.S(w_139)), (J.T(J.Get(J.Get(J.Get(G_101, N.voyage, ref S[480]), N.ship, ref S[481]), N.visible, ref S[482])) ? J.Get(J.Get(J.Get(G_101, N.voyage, ref S[483]), N.ship, ref S[484]), N.position, ref S[485]) : Val.Null));
if ((!J.Eq(J.C(worldOfLevel_16, lv_104), (Val)("cinder")) && !J.T(J.Get(s_102, N.heart6, ref S[486])))) { return sail_112((Val)("Cinderglass"));
}
if (!J.T(J.Get(s_102, N.heart6, ref S[487]))) { return isle_108((Val)("cinder"), "Return to the Cinderglass hub", J.Get(J.Get(J.Get(G_101, N.heartOf, ref S[488]), N.cinder, ref S[489]), N.pos, ref S[490]));
}
{ Arr t39 = J.It(M_world.CINDER_ISLES_34); for (int it39 = 0; it39 < t39.n; it39++) { Val id_140 = t39.a[it39];
{ if ((!J.Eq(id_140, (Val)("cinder")) && !J.T(J.GetK(s_102, J.Get(J.GetK(I_103, id_140), N.flag, ref S[491]))))) { return (!J.Eq(J.C(worldOfLevel_16, lv_104), (Val)("cinder")) ? sail_112((Val)("Cinderglass")) : isle_108(id_140, string.Concat("Follow the heat road to ", J.S(J.Get(J.GetK(I_103, id_140), N.name, ref S[492]))), J.Get(J.GetK(J.Get(G_101, N.heartOf, ref S[493]), id_140), N.pos, ref S[494])));
}
} } }
if ((J.T(J.M(M_world.SOLO_64, N.includes, ref S[495], lv_104)) && !J.T(J.GetK(s_102, J.Get(J.GetK(I_103, lv_104), N.flag, ref S[496]))))) { return isle_108(lv_104, "", Val.Null);
}
{ Arr t40 = (kept2 ??= J.It(J.A("rime", "clock", "tide"))); for (int it40 = 0; it40 < t40.n; it40++) { Val id_141 = t40.a[it40];
{ if (!J.T(J.GetK(s_102, J.Get(J.GetK(I_103, id_141), N.flag, ref S[497])))) { return sail_112(J.Get(J.GetK(I_103, id_141), N.name, ref S[498]));
}
} } }
{ Val q_142 = J.M(J.Get(G_101, N.story, ref S[499]), N.next, ref S[500]);
if (J.T(q_142)) { return q_142;
}
}
if (J.Eq(lv_104, (Val)("shell"))) { return J.M(J.Get(G_101, N.giant, ref S[501]), N.next, ref S[502]);
}
if (J.Eq(lv_104, (Val)("sun"))) { return (J.T((J.NN(out Val t41, J.Get(s_102, N.sun, ref S[503])) ? J.Get(t41, N.done, ref S[504]) : default(Val))) ? J.O(L14, "Give the light back", J.Get(J.Get(J.Get(G_101, N.sun, ref S[505]), N.heart, ref S[506]), N.pos, ref S[507])) : Val.Null);
}
{ Val q_143 = J.M(J.Get(G_101, N.road, ref S[508]), N.next, ref S[509]);
if ((J.T(q_143) && (J.N(J.Get(J.Get(J.Get(G_101, N.story, ref S[513]), N.S, ref S[514]), N.told, ref S[515])) < 3d))) { return J.O(L14, J.M(J.M(J.M(J.M((Val)(string.Concat("There's a piece of the sun on ", J.S(J.Get(q_143, N.name, ref S[516])))), N.replace, ref S[517], "on The", "in the"), N.replace, ref S[518], "on Morrow", "at Morrow"), N.replace, ref S[519], "on Hollin", "at Hollin"), N.replace, ref S[520], "on Highwick", "in Highwick"), Val.Null);
}
}
if (J.T(J.M(J.Get(G_101, N.story, ref S[521]), N.gateOpen, ref S[522]))) { return J.O(L14, "Sail into the sun", (J.T(J.Get(J.Get(J.Get(G_101, N.voyage, ref S[523]), N.ship, ref S[524]), N.visible, ref S[525])) ? J.Get(J.Get(J.Get(G_101, N.voyage, ref S[526]), N.ship, ref S[527]), N.position, ref S[528]) : Val.Null));
}
return tail_111();
}
public static Val Atlas_26_nearest(Val self, Val list_144) { Val p_145 = J.Get(J.Get(J.Get(self, N.G, ref S[529]), N.player, ref S[530]), N.pos, ref S[531]);
Val b_146 = Val.Null;
double bd_147 = 1000000000d;
{ Arr t42 = J.It((J.T(out Val t43, list_144) ? t43 : J.A())); for (int it42 = 0; it42 < t42.n; it42++) { Val q_148 = t42.a[it42];
{ Val a_149 = (J.T(out Val t44, J.Get(q_148, N.pos, ref S[532])) ? t44 : J.Get(q_148, N.p, ref S[533]));
if (!J.T(a_149)) { continue;
}
double d_150 = Lib.Hypot((J.Xn(a_149, ref S[534]) - J.Xn(p_145, ref S[535])), (J.Zn(a_149, ref S[536]) - J.Zn(p_145, ref S[537])));
if ((d_150 < bd_147)) { _ = (bd_147 = d_150);
_ = (b_146 = q_148);
}
} } }
return b_146;
}
public static Val Atlas_26_where(Val self, Val level_151, Val k_152) { Val G_153 = J.Get(self, N.G, ref S[538]);
Val M_154 = J.Get(G_153, N.missions, ref S[539]);
Val spot_155(Val q_158) => (J.T(q_158) ? (J.T(out Val t45, (J.T(out Val t46, J.Get(q_158, N.pos, ref S[540])) ? t46 : J.Get(q_158, N.p, ref S[541]))) ? t45 : Val.Null) : Val.Null);
Val isl_156(Val id_159) { Val i_160 = J.M(M_world.ISLANDS_128, N.find, ref S[542], J.F1((_55, q_161) => (Val)(J.Eq(J.Get(q_161, N.id, ref S[543]), id_159))));
return (J.T(i_160) ? J.O(L13, J.Get(i_160, N.cx, ref S[544]), J.Get(i_160, N.cz, ref S[545])) : Val.Null);
}
if (!J.T(k_152)) { return Val.Null;
}
if (J.T(J.M(k_152, N.startsWith, ref S[546], "wisp:"))) { return J.Get(J.Get(J.GetK(J.Get(G_153, N.wisps, ref S[547]), J.M(k_152, N.slice, ref S[548], 5d)), N.obj, ref S[549]), N.position, ref S[550]);
}
if (J.Eq(k_152, (Val)("go:wick"))) { return J.Get(J.Get(J.Get(J.Get(G_153, N.lands, ref S[551]), N.wick, ref S[552]), N.balloon, ref S[553]), N.pos, ref S[554]);
}
if (J.T(J.M(k_152, N.startsWith, ref S[555], "go:"))) { Val r_162 = J.M(M_world.ROADS_129, N.find, ref S[556], J.F1((_56, q_163) => (Val)(J.Eq(J.Get(q_163, N.to, ref S[557]), J.M(k_152, N.slice, ref S[558], 3d)))));
return (J.T(r_162) ? J.O(L13, J.Get(J.At(J.Get(r_162, N.islets, ref S[559]), 0d), N.cx, ref S[560]), J.Get(J.At(J.Get(r_162, N.islets, ref S[561]), 0d), N.cz, ref S[562])) : Val.Null);
}
if (J.T(J.M(k_152, N.startsWith, ref S[563], "folk-"))) { return spot_155(J.GetK(J.Get(J.Get(G_153, N.folk, ref S[564]), N.people, ref S[565]), J.M(k_152, N.slice, ref S[566], 5d)));
}
if (J.Eq(k_152, (Val)("blossoms"))) { return spot_155(J.M(self, N.nearest, ref S[567], J.M(J.Get(J.Get(G_153, N.quests, ref S[568]), N.all, ref S[569]), N.filter, ref S[570], J.F1((_57, q_164) => (Val)((J.Eq(J.Get(q_164, N.isle, ref S[571]), level_151) && !J.T(J.Get(q_164, N.taken, ref S[572]))))))));
}
if (J.Eq(k_152, (Val)("sparks"))) { return spot_155(J.M(self, N.nearest, ref S[573], J.M(J.Get(G_153, N.sparks, ref S[574]), N.filter, ref S[575], J.F1((_58, q_165) => (Val)((J.Eq(J.Get(q_165, N.isle, ref S[576]), level_151) && !J.T(J.Get(q_165, N.taken, ref S[577]))))))));
}
if (J.Eq(k_152, (Val)("chief"))) { return (J.T(out Val t49, J.GetK(J.Get(M_154, N.chiefAt, ref S[578]), level_151)) ? t49 : Val.Null);
}
if (J.Eq(k_152, (Val)("thief"))) { return (J.T(J.Get(M_154, N.thief, ref S[579])) ? J.Get(J.Get(M_154, N.thief, ref S[580]), N.pos, ref S[581]) : Val.Null);
}
if (J.Eq(k_152, (Val)("well"))) { return (J.T(out Val t50, (J.NN(out Val t51, J.Get(G_153, N.well, ref S[582])) ? J.Get(t51, N.entry, ref S[583]) : default(Val))) ? t50 : J.Get(J.Get(G_153, N.moon, ref S[584]), N.C, ref S[585]));
}
if (J.Eq(k_152, (Val)("ray"))) { return (J.T(out Val t52, J.Get(J.Get(G_153, N.ray, ref S[586]), N.pos, ref S[587])) ? t52 : Val.Null);
}
if (J.Eq(k_152, (Val)("lamps"))) { return (J.Eq(level_151, (Val)("sun")) ? J.Get(J.Get(J.Get(G_153, N.sun, ref S[588]), N.heart, ref S[589]), N.pos, ref S[590]) : spot_155(J.M(self, N.nearest, ref S[591], J.M(J.M(self, N.lamps, ref S[592], level_151), N.filter, ref S[593], J.F1((_59, q_166) => (Val)(!J.T(J.Get(q_166, N.done, ref S[594]))))))));
}
if ((J.Eq(k_152, (Val)("core")) || J.Eq(k_152, (Val)("give")))) { return J.Get(J.Get(J.Get(G_153, N.sun, ref S[595]), N.heart, ref S[596]), N.pos, ref S[597]);
}
if (J.Eq(level_151, (Val)("spire"))) { return isl_156((Val)("spire"));
}
if ((J.Eq(k_152, (Val)("heart")) || J.Eq(k_152, (Val)("page")))) { return (J.T(out Val t53, (J.NN(out Val t54, J.GetK(J.Get(G_153, N.heartOf, ref S[598]), level_151)) ? J.Get(t54, N.pos, ref S[599]) : default(Val))) ? t53 : Val.Null);
}
if ((J.Eq(k_152, (Val)("hush")) || (J.Eq(k_152, (Val)("climb")) && J.Eq(level_151, (Val)("hush"))))) { return J.Get(J.Get(G_153, N.heart3, ref S[600]), N.pos, ref S[601]);
}
if (J.Eq(k_152, (Val)("guard"))) { return (J.T(out Val t55, (J.NN(out Val t56, J.M(J.Get(J.Get(G_153, N.guardians, ref S[602]), N.all, ref S[603]), N.find, ref S[604], J.F1((_60, q_167) => (Val)(J.Eq(J.Get(q_167, N.isle, ref S[605]), level_151))))) ? J.Get(t56, N.home, ref S[606]) : default(Val))) ? t55 : Val.Null);
}
if (J.T(J.GetK(ISLET_22, k_152))) { return isl_156(J.GetK(ISLET_22, k_152));
}
Val L_157 = J.Get(G_153, N.lands, ref S[607]);
if (J.Eq(level_151, (Val)("wick"))) { Val w_168 = J.Get(L_157, N.wick, ref S[608]);
return (J.Eq(k_152, (Val)("pig")) ? J.Get(J.Get(w_168, N.pig, ref S[609]), N.pos, ref S[610]) : (J.Eq(k_152, (Val)("flour")) ? J.Get(J.At(J.Get(J.Get(w_168, N.balloon, ref S[611]), N.moor, ref S[612]), 2d), N.pos, ref S[613]) : (J.Eq(k_152, (Val)("seek")) ? J.Get(J.Get(J.Get(w_168, N.a, ref S[614]), N.fitch, ref S[615]), N.pos, ref S[616]) : (J.Eq(k_152, (Val)("derby")) ? J.Get(J.Get(J.Get(w_168, N.a, ref S[617]), N.gus, ref S[618]), N.pos, ref S[619]) : (J.Eq(k_152, (Val)("night")) ? J.Get(w_168, N.bellAt, ref S[620]) : spot_155(J.M(self, N.nearest, ref S[621], J.M(J.Get(w_168, N.homes, ref S[622]), N.filter, ref S[623], J.F1((_61, q_169) => (Val)(!J.T(J.Get(J.Get(q_169, N.lamp, ref S[624]), N.lit, ref S[625]))))))))))));
}
if (J.Eq(level_151, (Val)("reed"))) { Val w_170 = J.Get(L_157, N.reed, ref S[626]);
return (J.Eq(k_152, (Val)("boats")) ? spot_155(J.M(self, N.nearest, ref S[627], J.M(J.Get(w_170, N.lost, ref S[628]), N.filter, ref S[629], J.F1((_62, q_171) => (Val)(J.Eq(J.Get(q_171, N.state, ref S[630]), (Val)("adrift"))))))) : (J.Eq(k_152, (Val)("race")) ? J.Get(J.Get(J.Get(w_170, N.a, ref S[631]), N.cobb, ref S[632]), N.pos, ref S[633]) : (J.Eq(k_152, (Val)("eel")) ? J.Get(w_170, N.top, ref S[634]) : J.Get(w_170, N.wp, ref S[635]))));
}
if (J.Eq(level_151, (Val)("down"))) { Val w_172 = J.Get(L_157, N.down, ref S[636]);
return (J.Eq(k_152, (Val)("kites")) ? J.Get(J.At(J.Get(w_172, N.kites, ref S[637]), 0d), N.p, ref S[638]) : (J.Eq(k_152, (Val)("mole")) ? J.Get(J.Get(w_172, N.mo, ref S[639]), N.p, ref S[640]) : J.Get(J.Get(w_172, N.hare, ref S[641]), N.pos, ref S[642])));
}
if (J.Eq(level_151, (Val)("holl"))) { Val w_173 = default(Val);
w_173 = J.Get(L_157, N.holl, ref S[643]);
return (J.Eq(k_152, (Val)("juniper")) ? J.Get(w_173, N.wellAt, ref S[644]) : (J.Eq(k_152, (Val)("land")) ? J.Get(J.Get(w_173, N.lo, ref S[645]), N.p, ref S[646]) : (J.Eq(k_152, (Val)("privy")) ? J.Get(J.Get(w_173, N.pr, ref S[647]), N.p, ref S[648]) : spot_155(J.M(self, N.nearest, ref S[649], J.M(J.Get(w_173, N.houses, ref S[650]), N.filter, ref S[651], J.F1((_63, q_174) => (J.T(out Val t57, J.Get(q_174, N.i, ref S[652])) ? (Val)(!J.T(J.GetK(J.Get(J.Get(w_173, N.S, ref S[653]), N.home, ref S[654]), J.Get(q_174, N.i, ref S[655])))) : t57))))))));
}
if (J.Eq(level_151, (Val)("fair"))) { Val w_175 = J.Get(L_157, N.fair, ref S[656]);
return (J.Eq(k_152, (Val)("dip")) ? J.Get(w_175, N.stnAt, ref S[657]) : (J.Eq(k_152, (Val)("jelly")) ? J.Get(w_175, N.gp, ref S[658]) : (J.Eq(k_152, (Val)("strong")) ? J.Get(w_175, N.sp, ref S[659]) : J.Get(w_175, N.rp, ref S[660]))));
}
return Val.Null;
}
public static Val Atlas_26_clueKey(Val self, Val level_176, Val k_177) { if (!J.Eq(k_177, (Val)("blossoms"))) { return (Val)(((J.S(level_176) + ":") + J.S(k_177)));
}
Val b_178 = J.M(self, N.nearest, ref S[661], J.M(J.Get(J.Get(J.Get(self, N.G, ref S[662]), N.quests, ref S[663]), N.all, ref S[664]), N.filter, ref S[665], J.F1((_65, q_179) => (Val)((J.Eq(J.Get(q_179, N.isle, ref S[666]), level_176) && !J.T(J.Get(q_179, N.taken, ref S[667])))))));
return (Val)(((J.S(level_176) + ":b:") + J.S((J.T(b_178) ? J.Get(b_178, N.id, ref S[668]) : (Val)("")))));
}
public static Val Atlas_26_asked(Val self, Val level_180, Val k_181) { return (J.T(out Val t59, J.GetK((J.T(out Val t60, J.Get(J.Get(J.Get(self, N.G, ref S[669]), N.state, ref S[670]), N.clues, ref S[671])) ? t60 : (Val)J.O0()), J.M(self, N.clueKey, ref S[672], level_180, k_181))) ? t59 : (Val)(0d));
}
public static Val Atlas_26_ask(Val self, Val level_182, Val k_183) { Val c_184 = J.Set(J.Get(J.Get(self, N.G, ref S[678]), N.state, ref S[679]), N.clues, ref S[680], (J.T(out Val t62, J.Get(J.Get(J.Get(self, N.G, ref S[675]), N.state, ref S[676]), N.clues, ref S[677])) ? t62 : (Val)J.O0()));
Val n_185 = J.M(self, N.clueKey, ref S[681], level_182, k_183);
if ((J.N((J.T(out Val t64, J.GetK(c_184, n_185)) ? t64 : (Val)(0d))) >= 2d)) { return default(Val);
}
_ = J.SetK(c_184, n_185, J.Add((J.T(out Val t65, J.GetK(c_184, n_185)) ? t65 : (Val)(0d)), (Val)(1d)));
_ = M_audio.sfx_20((Val)(((J.N(J.GetK(c_184, n_185)) > 1d) ? "chime" : "talk")), 1d);
_ = J.M(J.Get(self, N.G, ref S[682]), N.save, ref S[683]);
return default(Val);
}
public static Val Atlas_26_tasks(Val self) { Val G_186 = default(Val);
Val level_187 = default(Val);
G_186 = J.Get(self, N.G, ref S[684]);
level_187 = J.Get(G_186, N.level, ref S[685]);
Val g_188 = J.M(self, N.goals, ref S[686], level_187);
if (!J.T(g_188)) { return J.O(L15, "Tasks", J.A());
}
Val left_189 = J.M(self, N.order, ref S[687], level_187, J.M(J.Get(g_188, N.rows, ref S[688]), N.filter, ref S[689], J.F1((_69, r_190) => (Val)(J.Lt(J.Get(r_190, N.n, ref S[692]), J.Get(r_190, N.of, ref S[693]))))));
return J.O(L16, J.Get(g_188, N.title, ref S[694]), (J.Len(J.Get(g_188, N.rows, ref S[695])) - J.Len(left_189)), J.M(left_189, N.map, ref S[696], J.F1((_70, r_191) => J.O(L17, J.F0((_71) => (Val)(string.Concat(J.S(J.Get(r_191, N.t, ref S[697])), ((J.N(J.Get(r_191, N.of, ref S[699])) > 1d) ? string.Concat(new string[] { " &nbsp;<small>", J.S(J.Get(r_191, N.n, ref S[700])), " / ", J.S(J.Get(r_191, N.of, ref S[701])), "</small>" }) : "")))), true, J.F0((_72) => J.M(self, N.ask, ref S[702], level_187, J.Get(r_191, N.k, ref S[703]))), J.F0((_73) => { Val n_192 = J.M(self, N.asked, ref S[704], level_187, J.Get(r_191, N.k, ref S[705]));
Val c_193 = M_clues.clueFor_4(level_187, J.Get(r_191, N.k, ref S[706]), G_186, self);
Val at_194 = (J.T(out Val t66, (Val)((J.N(n_192) > 1d))) ? J.M(self, N.where, ref S[707], level_187, J.Get(r_191, N.k, ref S[708])) : t66);
return (Val)((((string.Concat("<div class=\"pg-h\">", J.S(J.Get(r_191, N.t, ref S[709])), "</div>") + (J.T(n_192) ? string.Concat(new string[] { "<div class=\"clue\"><b>", (J.T(J.M(J.Get(G_186, N.loss, ref S[710]), N.gone, ref S[711])) ? "Juniper" : "Sable"), "</b>", J.S(J.At(c_193, 0d)), "</div>" }) : "")) + ((J.N(n_192) > 1d) ? string.Concat("<div class=\"clue\">", J.S(J.At(c_193, 1d)), "</div>") : "")) + ((J.N(n_192) > 1d) ? (J.T(at_194) ? "<div class=\"pg-foot\">There's a circle on your map where you should look.</div>" : "") : string.Concat("<div class=\"clue-ask\"><span class=\"btn a\">A</span> ", (J.T(n_192) ? "Ask her to be a bit clearer" : string.Concat("Ask ", (J.T(J.M(J.Get(G_186, N.loss, ref S[712]), N.gone, ref S[713])) ? "Juniper" : "Sable"), " for a clue")), "</div>"))));
})))));
}
public static Val Atlas_26_order(Val self, Val level_195, Val rows_196) { Val p_197 = default(Val);
Val d_198 = default(Val);
Val main_199 = default(Val);
p_197 = J.Get(J.Get(J.Get(self, N.G, ref S[714]), N.player, ref S[715]), N.pos, ref S[716]);
d_198 = Lib.New_Map();
_ = J.M(rows_196, N.forEach, ref S[717], J.F2((_75, r_200, i_201) => { Val w_202 = J.M(self, N.where, ref S[718], level_195, J.Get(r_200, N.k, ref S[719]));
_ = J.M(d_198, N.set, ref S[720], r_200, ((J.T(w_202) ? Lib.Hypot((J.Xn(w_202, ref S[721]) - J.Xn(p_197, ref S[722])), (J.Zn(w_202, ref S[723]) - J.Zn(p_197, ref S[724]))) : 400d) + (J.N(i_201) * 0.01d)));
return default(Val);
}));
main_199 = J.M(rows_196, N.find, ref S[725], J.F1((_76, r_203) => J.M(MAIN_21, N.includes, ref S[726], J.Get(r_203, N.k, ref S[727]))));
return J.M(J.M(rows_196, N.slice, ref S[728]), N.sort, ref S[729], J.F2((_77, a_204, b_205) => (Val)((J.T(out double t67, ((J.Eq(b_205, main_199) ? 1d : 0d) - (J.Eq(a_204, main_199) ? 1d : 0d))) ? t67 : (J.N(J.M(d_198, N.get, ref S[730], a_204)) - J.N(J.M(d_198, N.get, ref S[731], b_205)))))));
}
public static Val Atlas_26_short(Val self, Val level_206, Val rows_207) { Val t_208 = default(Val);
Val by_210 = default(Val);
Val keep_211 = default(Val);
t_208 = J.Get(J.Get(self, N.G, ref S[732]), N.time, ref S[733]);
Val left_209 = J.M(self, N.order, ref S[734], level_206, J.M(rows_207, N.filter, ref S[735], J.F1((_79, r_212) => (Val)(J.Lt(J.Get(r_212, N.n, ref S[738]), J.Get(r_212, N.of, ref S[739]))))));
if (!J.Eq(J.Get(self, N.shownOn, ref S[740]), level_206)) { _ = J.Set(self, N.shownOn, ref S[741], level_206);
_ = J.Set(self, N.shown, ref S[742], J.A());
_ = J.Set(self, N.sortT, ref S[743], 0d);
}
by_210 = Lib.New_Map(J.M(rows_207, N.map, ref S[744], J.F1((_80, r_213) => J.A(J.Get(r_213, N.k, ref S[745]), r_213))));
keep_211 = J.M(J.Get(self, N.shown, ref S[746]), N.filter, ref S[747], J.F1((_81, q_214) => J.M(by_210, N.has, ref S[748], J.Get(q_214, N.k, ref S[749]))));
{ Arr t68 = J.It(keep_211); for (int it68 = 0; it68 < t68.n; it68++) { Val q_215 = t68.a[it68];
{ Val r_216 = J.M(by_210, N.get, ref S[750], J.Get(q_215, N.k, ref S[751]));
if (J.Ge(J.Get(r_216, N.n, ref S[754]), J.Get(r_216, N.of, ref S[755]))) { if (!J.T(J.Get(q_215, N.end, ref S[756]))) { _ = J.Set(q_215, N.end, ref S[757], J.Add(t_208, (Val)(4d)));
}
} else { _ = J.Set(q_215, N.end, ref S[758], 0d);
}
} } }
_ = (keep_211 = J.M(keep_211, N.filter, ref S[759], J.F1((_82, q_217) => (Val)((!J.T(J.Get(q_217, N.end, ref S[760])) || J.Lt(t_208, J.Get(q_217, N.end, ref S[762])))))));
if (J.Ge(t_208, J.Get(self, N.sortT, ref S[764]))) { Val want_218 = default(Val);
_ = J.Set(self, N.sortT, ref S[765], J.Add(t_208, (Val)(12d)));
want_218 = J.M(J.M(left_209, N.slice, ref S[766], 0d, 3d), N.map, ref S[767], J.F1((_83, r_219) => J.Get(r_219, N.k, ref S[768])));
_ = (keep_211 = J.M(keep_211, N.filter, ref S[769], J.F1((_84, q_220) => (J.T(out Val t70, J.Get(q_220, N.end, ref S[770])) ? t70 : J.M(want_218, N.includes, ref S[771], J.Get(q_220, N.k, ref S[772]))))));
}
{ Arr t71 = J.It(left_209); for (int it71 = 0; it71 < t71.n; it71++) { Val r_221 = t71.a[it71];
{ if ((J.Len(keep_211) >= 3d)) { break;
}
if (!J.T(J.M(keep_211, N.some, ref S[773], J.F1((_85, q_222) => (Val)(J.Eq(J.Get(q_222, N.k, ref S[774]), J.Get(r_221, N.k, ref S[775]))))))) { _ = J.M(keep_211, N.push, ref S[776], J.O(L18, J.Get(r_221, N.k, ref S[777]), 0d));
}
} } }
_ = J.Set(self, N.shown, ref S[778], keep_211);
return J.O(L19, J.M(keep_211, N.map, ref S[779], J.F1((_86, q_223) => J.M(by_210, N.get, ref S[780], J.Get(q_223, N.k, ref S[781])))), J.Len(J.M(left_209, N.filter, ref S[782], J.F1((_87, r_224) => (Val)(!J.T(J.M(keep_211, N.some, ref S[783], J.F1((_88, q_225) => (Val)(J.Eq(J.Get(q_225, N.k, ref S[784]), J.Get(r_224, N.k, ref S[785])))))))))));
}
public static Val Atlas_26_near(Val self, Val p_226) { Val q_227 = M_world.surfaceAt_137(J.X(p_226, ref S[786]), J.Z(p_226, ref S[787]));
return (J.T(q_227) ? M_world.LEVEL_OF_132(J.Get(q_227, N.id, ref S[788])) : Val.Null);
}
public static Val Atlas_26_lampsDone(Val self, Val id_228) { Val s_229 = J.Get(J.Get(self, N.G, ref S[789]), N.state, ref S[790]);
if (J.T((J.NN(out Val t72, J.GetK(J.Get(self, N.ISLE, ref S[791]), id_228)) ? J.Get(t72, N.lampKey, ref S[792]) : default(Val)))) { return sum_25(J.GetK(s_229, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[793]), id_228), N.lampKey, ref S[794])));
}
if (J.Eq(id_228, (Val)("cinder"))) { return sum_25((J.NN(out Val t73, J.Get(s_229, N.cinder, ref S[795])) ? J.Get(t73, N.vents, ref S[796]) : default(Val)));
}
if (J.In(id_228, J.O(L10, 1d, 1d, 1d))) { return sum_25((J.NN(out Val t74, J.Get(s_229, N.cisles, ref S[797])) ? J.GetK(t74, J.GetK(J.O(L10, "forge", "bells", "nests"), id_228)) : default(Val)));
}
return sum_25((J.NN(out Val t75, J.GetK(s_229, id_228)) ? J.GetK(t75, J.GetK(J.O(L20, "fires", "clocks", "shrines", "flowers", "beacons", "dials", "rods", "lamps", "lamps", "lamps", "lamps", "lamps", "gongs", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps"), id_228)) : default(Val)));
}
public static Val Atlas_26_rowsHtml(Val self, Val g_230) { return J.M(J.M(J.Get(g_230, N.rows, ref S[798]), N.map, ref S[799], J.F1((_92, r_231) => { bool done_232 = J.Ge(J.Get(r_231, N.n, ref S[802]), J.Get(r_231, N.of, ref S[803]));
return (Val)(string.Concat(new string[] { "<div class=\"tk-row", (done_232 ? " done" : ""), "\"><i>", (done_232 ? "&#10003;" : ""), "</i><b>", J.S(J.Get(r_231, N.t, ref S[804])), "</b>", ((J.N(J.Get(r_231, N.of, ref S[806])) > 1d) ? string.Concat(new string[] { "<span>", J.S(J.Get(r_231, N.n, ref S[807])), " / ", J.S(J.Get(r_231, N.of, ref S[808])), "</span>" }) : ""), "</div>" }));
})), N.join, ref S[809], "");
}
public static Val Atlas_26_update(Val self, Val dt_233, Val show_234) { Val was_243 = default(Val);
Val G_235 = J.Get(self, N.G, ref S[810]);
Val on_236 = (J.T(out Val t76, (J.T(out Val t77, show_234) ? (Val)(!J.Eq((J.NN(out Val t78, J.Get(J.Get(G_235, N.state, ref S[811]), N.opt, ref S[812])) ? J.Get(t78, N.track, ref S[813]) : default(Val)), (Val)(0d))) : t77)) ? (Val)(!J.T(J.Get(self, N.open, ref S[814]))) : t76);
_ = J.M(J.Get(J.Get(self, N.tk, ref S[815]), N.classList, ref S[816]), N.toggle, ref S[817], "hidden", !J.T(on_236));
if (!J.T(on_236)) { return default(Val);
}
if ((J.Set(self, N.t, ref S[821], (J.N(J.Get(self, N.t, ref S[820])) - J.N(dt_233))) > 0d)) { return default(Val);
}
_ = J.Set(self, N.t, ref S[822], 0.25d);
Val g_237 = J.M(self, N.goals, ref S[823], J.Get(G_235, N.level, ref S[824]));
if (!J.T(g_237)) { return default(Val);
}
Val nx_238 = J.M(self, N.next, ref S[825]);
Val nt_239 = ((J.T(nx_238) && !J.Eq(J.Get(nx_238, N.lv, ref S[826]), J.Get(G_235, N.level, ref S[827]))) ? J.Get(nx_238, N.t, ref S[828]) : (Val)(""));
Val sh_240 = J.M(self, N.@short, ref S[829], J.Get(G_235, N.level, ref S[830]), J.Get(g_237, N.rows, ref S[831]));
double more_241 = J.Gn(sh_240, N.more, ref S[832]);
_ = J.Set(g_237, N.rows, ref S[834], J.Get(sh_240, N.rows, ref S[833]));
Val key_242 = J.Add(J.Get(g_237, N.title, ref S[835]), Lib.JSON_stringify(J.Get(g_237, N.rows, ref S[836])));
if (((J.Eq(key_242, J.Get(self, N.lastKey, ref S[837])) && J.Eq(nt_239, J.Get(self, N.lastNext, ref S[838]))) && (more_241 == J.Gn(self, N.lastMore, ref S[839])))) { return default(Val);
}
_ = J.Set(self, N.lastNext, ref S[840], nt_239);
_ = J.Set(self, N.lastMore, ref S[841], more_241);
was_243 = ((J.T(J.Get(self, N.lastKey, ref S[842])) && J.T(J.M(J.Get(self, N.lastKey, ref S[843]), N.startsWith, ref S[844], J.Get(g_237, N.title, ref S[845])))) ? Lib.JSON_parse(J.M(J.Get(self, N.lastKey, ref S[846]), N.slice, ref S[847], J.Len(J.Get(g_237, N.title, ref S[848])))) : Val.Null);
_ = J.Set(self, N.lastKey, ref S[849], key_242);
_ = J.Set(J.Get(self, N.tk, ref S[853]), N.innerHTML, ref S[854], (((string.Concat("<div class=\"tk-title\">", J.S(J.Get(g_237, N.title, ref S[851])), "</div>") + J.S(J.M(self, N.rowsHtml, ref S[852], g_237))) + (J.T(more_241) ? string.Concat("<div class=\"tk-more\">and ", J.S(more_241), " more</div>") : "")) + (J.T(nt_239) ? string.Concat("<div class=\"tk-next\"><span>Next</span>", J.S(nt_239), "</div>") : "")));
if (J.T(was_243)) { _ = J.M(J.Get(g_237, N.rows, ref S[855]), N.forEach, ref S[856], J.F2((_94, r_244, i_245) => { Val o_246 = J.M(was_243, N.find, ref S[857], J.F1((_95, q_247) => (Val)(J.Eq(J.Get(q_247, N.k, ref S[858]), J.Get(r_244, N.k, ref S[859])))));
if ((J.T(o_246) && J.Gt(J.Get(r_244, N.n, ref S[862]), J.Get(o_246, N.n, ref S[863])))) { if (J.NN(out Val t80, J.GetK(J.Get(J.Get(self, N.tk, ref S[864]), N.children, ref S[865]), J.Add(i_245, (Val)(1d))))) { _ = J.M(J.Get(t80, N.classList, ref S[866]), N.add, ref S[867], "pop"); }
}
return default(Val);
}));
}
return default(Val);
}
public static Val Atlas_26_worldsKnown(Val self) { Val w_248 = default(Val);
w_248 = (J.T(out Val t81, J.Get(J.Get(J.Get(self, N.G, ref S[868]), N.state, ref S[869]), N.wonders, ref S[870])) ? t81 : (Val)J.O0());
return J.M(WORLD_IDS_15, N.filter, ref S[871], J.F1((_97, id_249) => (J.T(out Val t82, (J.T(out Val t83, (Val)(J.Eq(id_249, (Val)("wisp")))) ? t83 : J.GetK(w_248, id_249))) ? t82 : (J.T(out Val t84, (Val)(J.Eq(id_249, (Val)("sun")))) ? J.Get(J.Get(J.Get(self, N.G, ref S[872]), N.state, ref S[873]), N.sunOpen, ref S[874]) : t84))));
}
public static Val Atlas_26_show(Val self) { _ = J.Set(self, N.open, ref S[875], true);
_ = J.Set(self, N.world, ref S[878], J.C(worldOfLevel_16, J.Get(J.Get(self, N.G, ref S[876]), N.level, ref S[877])));
_ = J.M(J.Get(J.Get(self, N.ov, ref S[879]), N.classList, ref S[880]), N.remove, ref S[881], "hidden");
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(self, N.draw, ref S[882], 0d);
return default(Val);
}
public static Val Atlas_26_hide(Val self) { _ = J.Set(self, N.open, ref S[883], false);
_ = J.M(J.Get(J.Get(self, N.ov, ref S[884]), N.classList, ref S[885]), N.add, ref S[886], "hidden");
return default(Val);
}
public static Val Atlas_26_tick(Val self, Val dt_250, Val input_251) { if ((((J.T(J.Get(J.Get(input_251, N.pressed, ref S[887]), N.map, ref S[888])) || J.T(J.Get(J.Get(input_251, N.pressed, ref S[889]), N.back, ref S[890]))) || J.T(J.Get(J.Get(input_251, N.pressed, ref S[891]), N.pause, ref S[892]))) || J.T(J.Get(J.Get(input_251, N.pressed, ref S[893]), N.confirm, ref S[894])))) { _ = J.M(self, N.hide, ref S[895]);
_ = M_audio.sfx_20((Val)("ui"), 1d);
return default(Val);
}
Val ws_252 = J.M(self, N.worldsKnown, ref S[896]);
if (((J.Len(ws_252) > 1d) && (J.T(J.Get(J.Get(input_251, N.pressed, ref S[897]), N.swap1, ref S[898])) || J.T(J.Get(J.Get(input_251, N.pressed, ref S[899]), N.swap2, ref S[900]))))) { double i_253 = J.N(J.M(ws_252, N.indexOf, ref S[901], J.Get(self, N.world, ref S[902])));
_ = J.Set(self, N.world, ref S[905], J.At(ws_252, ((i_253 + (J.T(J.Get(J.Get(input_251, N.pressed, ref S[903]), N.swap2, ref S[904])) ? 1d : (J.Len(ws_252) - 1d))) % J.Len(ws_252))));
_ = J.Set(self, N.side, ref S[906], Val.Null);
_ = M_audio.sfx_20((Val)("ui"), 1d);
}
_ = J.M(self, N.draw, ref S[907], dt_250);
return default(Val);
}
public static Val Atlas_26_land(Val self, Val world_254) { if (J.T(J.GetK(J.Get(self, N.lands, ref S[908]), world_254))) { return J.GetK(J.Get(self, N.lands, ref S[909]), world_254);
}
Val isl_255 = J.M(M_world.ISLANDS_128, N.filter, ref S[910], J.F1((_102, i_269) => (Val)(J.Eq(J.C(worldOfLevel_16, M_world.LEVEL_OF_132(J.Get(i_269, N.id, ref S[911]))), world_254))));
double x0_256 = 1000000000d;
double x1_257 = (-1000000000d);
double z0_258 = 1000000000d;
double z1_259 = (-1000000000d);
{ Arr t85 = J.It(isl_255); for (int it85 = 0; it85 < t85.n; it85++) { Val i_270 = t85.a[it85];
{ double r_271 = ((J.N(J.Get(i_270, N.R, ref S[912])) * J.N((J.T(out Val t86, J.Get(i_270, N.S, ref S[913])) ? t86 : (Val)(1d)))) * 1.15d);
_ = (x0_256 = Lib.Min(x0_256, (J.Gn(i_270, N.cx, ref S[914]) - r_271)));
_ = (x1_257 = Lib.Max(x1_257, (J.Gn(i_270, N.cx, ref S[915]) + r_271)));
_ = (z0_258 = Lib.Min(z0_258, (J.Gn(i_270, N.cz, ref S[916]) - r_271)));
_ = (z1_259 = Lib.Max(z1_259, (J.Gn(i_270, N.cz, ref S[917]) + r_271)));
} } }
double pad_260 = (Lib.Max((x1_257 - x0_256), (z1_259 - z0_258)) * 0.06d);
_ = (x0_256 = (x0_256 - pad_260));
_ = (x1_257 += pad_260);
_ = (z0_258 = (z0_258 - pad_260));
_ = (z1_259 += pad_260);
double cell_261 = (Lib.Max((x1_257 - x0_256), (z1_259 - z0_258)) / 300d);
double W_262 = Math.Ceiling(((x1_257 - x0_256) / cell_261));
double H_263 = Math.Ceiling(((z1_259 - z0_258) / cell_261));
Val ys_264 = J.M(Lib.New_Float32Array((W_262 * H_263)), N.fill, ref S[918], double.NaN);
Val lv_265 = Lib.New_Array((W_262 * H_263));
double ymin_266 = 1000000000d;
double ymax_267 = (-1000000000d);
{ double j_272 = 0d;
for (; (j_272 < H_263); j_272++) { { { double i_273 = 0d;
for (; (i_273 < W_262); i_273++) { { Val q_274 = M_world.surfaceAt_137((Val)((x0_256 + ((i_273 + 0.5d) * cell_261))), (Val)((z0_258 + ((j_272 + 0.5d) * cell_261))));
if (!J.T(q_274)) { continue;
}
double k_275 = ((j_272 * W_262) + i_273);
_ = J.SetK(ys_264, k_275, J.Y(q_274, ref S[919]));
_ = J.SetK(lv_265, k_275, M_world.LEVEL_OF_132(J.Get(q_274, N.id, ref S[920])));
_ = (ymin_266 = Lib.Min(ymin_266, J.Yn(q_274, ref S[921])));
_ = (ymax_267 = Lib.Max(ymax_267, J.Yn(q_274, ref S[922])));
} } }
} } }
Val c_268 = J.M(Lib.g_document, N.createElement, ref S[923], "canvas");
_ = J.Set(c_268, N.width, ref S[924], W_262);
_ = J.Set(c_268, N.height, ref S[925], H_263);
return J.SetK(J.Get(self, N.lands, ref S[927]), world_254, J.O(L21, x0_256, z0_258, x1_257, z1_259, cell_261, W_262, H_263, ys_264, lv_265, ymin_266, ymax_267, c_268, "", isl_255));
}
public static Val Atlas_26_paintLand(Val self, Val L_276) { Val s_277 = default(Val);
s_277 = J.Get(J.Get(self, N.G, ref S[928]), N.state, ref S[929]);
string key_278 = ((((((J.S(J.M(J.M(Lib.Object_keys(J.Get(self, N.ISLE, ref S[930])), N.map, ref S[931], J.F1((_104, id_283) => (Val)((J.T(J.GetK(s_277, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[932]), id_283), N.flag, ref S[933]))) ? 1d : 0d)))), N.join, ref S[934], "")) + (J.T(J.Get(s_277, N.heart3, ref S[935])) ? "d" : "")) + (J.T((J.NN(out Val t88, J.Get(s_277, N.wick, ref S[936])) ? J.Get(t88, N.open, ref S[937]) : default(Val))) ? "w" : "")) + (J.T((J.NN(out Val t89, J.Get(s_277, N.reed, ref S[938])) ? J.Get(t89, N.open, ref S[939]) : default(Val))) ? "r" : "")) + (J.T((J.NN(out Val t90, J.Get(s_277, N.down, ref S[940])) ? J.Get(t90, N.open, ref S[941]) : default(Val))) ? "o" : "")) + (J.T((J.NN(out Val t91, J.Get(s_277, N.holl, ref S[942])) ? J.Get(t91, N.open, ref S[943]) : default(Val))) ? "h" : "")) + (J.T(J.Get(s_277, N.fair, ref S[944])) ? "f" : ""));
if (J.Eq(J.Get(L_276, N.key, ref S[945]), (Val)(key_278))) { return default(Val);
}
_ = J.Set(L_276, N.key, ref S[946], key_278);
Val ctx_279 = J.M(J.Get(L_276, N.c, ref S[947]), N.getContext, ref S[948], "2d");
Val img_280 = J.M(ctx_279, N.createImageData, ref S[949], J.Get(L_276, N.W, ref S[950]), J.Get(L_276, N.H, ref S[951]));
Val d_281 = J.Get(img_280, N.data, ref S[952]);
double span_282 = Lib.Max(1d, (J.Gn(L_276, N.ymax, ref S[953]) - J.Gn(L_276, N.ymin, ref S[954])));
{ double k_284 = 0d;
for (; (k_284 < (J.N(J.Get(L_276, N.W, ref S[957])) * J.N(J.Get(L_276, N.H, ref S[958])))); k_284++) { { double shade_290 = default(double);
double gy_291 = default(double);
double m_292 = default(double);
Val y_285 = J.At(J.Get(L_276, N.ys, ref S[959]), k_284);
if (!J.Eq(y_285, y_285)) { continue;
}
Val l_286 = (J.T(out Val t92, J.At(J.Get(L_276, N.lv, ref S[960]), k_284)) ? t92 : (Val)("home"));
Val road_287 = J.M(l_286, N.startsWith, ref S[961], "road-");
Val awake_288 = (J.T(out Val t93, (J.T(out Val t94, (J.T(out Val t95, (J.T(out Val t96, (J.T(out Val t97, road_287) ? t97 : (J.T(out Val t98, J.Get(s_277, N.heart3, ref S[962])) ? (Val)(J.Eq(J.C(worldOfLevel_16, l_286), (Val)("wisp"))) : t98))) ? t96 : J.GetK(s_277, (J.NN(out Val t99, J.GetK(J.Get(self, N.ISLE, ref S[963]), (J.Eq(l_286, (Val)("keep")) ? (Val)("home") : l_286))) ? J.Get(t99, N.flag, ref S[964]) : default(Val))))) ? t95 : (Val)(J.Eq(l_286, (Val)("home"))))) ? t94 : (J.NN(out Val t100, J.GetK(s_277, l_286)) ? J.Get(t100, N.open, ref S[965]) : default(Val)))) ? t93 : (Val)(J.Eq(l_286, (Val)("fair"))));
Val t_289 = ((J.Eq(l_286, (Val)("reed")) && (J.N(y_285) > (-0.2d))) ? J.Get(TINT_17, N.home, ref S[966]) : (J.T(out Val t101, J.GetK(TINT_17, l_286)) ? t101 : (J.T(road_287) ? ROAD_TINT_18 : J.Get(TINT_17, N.home, ref S[967]))));
shade_290 = (0.62d + ((0.5d * (J.N(y_285) - J.Gn(L_276, N.ymin, ref S[968]))) / span_282));
gy_291 = (((0.3d * J.N(J.At(t_289, 0d))) + (0.55d * J.N(J.At(t_289, 1d)))) + (0.15d * J.N(J.At(t_289, 2d))));
m_292 = (J.T(awake_288) ? 1d : 0.12d);
double c_293(Val v_294) => Lib.Min(255d, (((gy_291 * 0.8d) + ((J.N(v_294) - (gy_291 * 0.8d)) * m_292)) * shade_290));
_ = J.SetK(d_281, (k_284 * 4d), c_293(J.At(t_289, 0d)));
_ = J.SetK(d_281, ((k_284 * 4d) + 1d), c_293(J.At(t_289, 1d)));
_ = J.SetK(d_281, ((k_284 * 4d) + 2d), c_293(J.At(t_289, 2d)));
_ = J.SetK(d_281, ((k_284 * 4d) + 3d), 255d);
} } }
_ = J.M(ctx_279, N.putImageData, ref S[969], img_280, 0d, 0d);
return default(Val);
}
public static Val Atlas_26_draw(Val self, Val dt_295) { Val s_297 = default(Val);
Val I_298 = default(Val);
Val L_303 = default(Val);
Val ctx_304 = default(Val);
double sc_305 = default(double);
double ox_306 = default(double);
double oz_307 = default(double);
Val mk_312 = default(Val);
Val G_296 = J.Get(self, N.G, ref S[970]);
s_297 = J.Get(G_296, N.state, ref S[971]);
I_298 = J.Get(self, N.ISLE, ref S[972]);
Val cv_299 = J.Get(self, N.cv, ref S[973]);
double dpr_300 = Lib.Min(2d, J.N((J.T(out Val t102, J.Get(Lib.g_window, N.devicePixelRatio, ref S[974])) ? t102 : (Val)(1d))));
double cw_301 = (J.N(J.Get(cv_299, N.clientWidth, ref S[975])) * dpr_300);
double ch_302 = (J.N(J.Get(cv_299, N.clientHeight, ref S[976])) * dpr_300);
if (!J.T(cw_301)) { return default(Val);
}
if ((!J.Eq(J.Get(cv_299, N.width, ref S[977]), (Val)(cw_301)) || !J.Eq(J.Get(cv_299, N.height, ref S[978]), (Val)(ch_302)))) { _ = J.Set(cv_299, N.width, ref S[979], cw_301);
_ = J.Set(cv_299, N.height, ref S[980], ch_302);
}
L_303 = J.M(self, N.land, ref S[981], J.Get(self, N.world, ref S[982]));
_ = J.M(self, N.paintLand, ref S[983], L_303);
_ = J.Set(self, N.t, ref S[985], J.Add(J.Get(self, N.t, ref S[984]), (J.T(out Val t103, dt_295) ? t103 : (Val)(0d))));
ctx_304 = J.M(cv_299, N.getContext, ref S[986], "2d");
sc_305 = Lib.Min((cw_301 / (J.Gn(L_303, N.x1, ref S[987]) - J.Gn(L_303, N.x0, ref S[988]))), (ch_302 / (J.Gn(L_303, N.z1, ref S[989]) - J.Gn(L_303, N.z0, ref S[990]))));
ox_306 = ((cw_301 - ((J.Gn(L_303, N.x1, ref S[991]) - J.Gn(L_303, N.x0, ref S[992])) * sc_305)) / 2d);
oz_307 = ((ch_302 - ((J.Gn(L_303, N.z1, ref S[993]) - J.Gn(L_303, N.z0, ref S[994])) * sc_305)) / 2d);
double X_308(double x_315) => (ox_306 + ((x_315 - J.Gn(L_303, N.x0, ref S[995])) * sc_305));
double Z_309(double z_316) => (oz_307 + ((z_316 - J.Gn(L_303, N.z0, ref S[996])) * sc_305));
double u_310 = (ch_302 / 100d);
double pulse_311 = (0.5d + (0.5d * Lib.Sin((J.N(J.Get(self, N.t, ref S[997])) * 4d))));
_ = J.M(ctx_304, N.clearRect, ref S[998], 0d, 0d, cw_301, ch_302);
_ = J.M(ctx_304, N.save, ref S[999]);
_ = J.M(ctx_304, N.setLineDash, ref S[1000], J.A((u_310 * 0.6d), (u_310 * 1.1d)));
_ = J.Set(ctx_304, N.lineWidth, ref S[1001], (u_310 * 0.35d));
_ = J.Set(ctx_304, N.lineCap, ref S[1002], "round");
{ Arr t104 = J.It(M_world.ROADS_129); for (int it104 = 0; it104 < t104.n; it104++) { Val r_317 = t104.a[it104];
{ if (!J.Eq(J.C(worldOfLevel_16, J.Get(r_317, N.to, ref S[1003])), J.Get(self, N.world, ref S[1004]))) { continue;
}
Val A_318 = J.M(M_world.ISLANDS_128, N.find, ref S[1005], J.F1((_109, i_321) => (Val)(J.Eq(J.Get(i_321, N.id, ref S[1006]), J.Get(r_317, N.from, ref S[1007])))));
Val D_319 = J.M(M_world.ISLANDS_128, N.find, ref S[1008], J.F1((_110, i_322) => (Val)(J.Eq(J.Get(i_322, N.id, ref S[1009]), J.Get(r_317, N.to, ref S[1010])))));
Val pts_320 = (Val)J.A0().Add(A_318).AddAll(J.Get(r_317, N.islets, ref S[1011])).Add(D_319);
_ = J.Set(ctx_304, N.strokeStyle, ref S[1013], (J.T((J.NN(out Val t105, J.Get(G_296, N.roadOpen, ref S[1012])) ? J.CS(t105, G_296, r_317) : default(Val))) ? "rgba(255,214,140,.85)" : "rgba(200,210,230,.3)"));
_ = J.M(ctx_304, N.beginPath, ref S[1014]);
_ = J.M(pts_320, N.forEach, ref S[1015], J.F2((_111, p_323, i_324) => (J.T(i_324) ? J.M(ctx_304, N.lineTo, ref S[1016], X_308(J.Gn(p_323, N.cx, ref S[1017])), Z_309(J.Gn(p_323, N.cz, ref S[1018]))) : J.M(ctx_304, N.moveTo, ref S[1019], X_308(J.Gn(p_323, N.cx, ref S[1020])), Z_309(J.Gn(p_323, N.cz, ref S[1021]))))));
_ = J.M(ctx_304, N.stroke, ref S[1022]);
} } }
_ = J.M(ctx_304, N.restore, ref S[1023]);
_ = J.M(ctx_304, N.save, ref S[1024]);
_ = J.Set(ctx_304, N.shadowColor, ref S[1025], "rgba(0,0,0,.7)");
_ = J.Set(ctx_304, N.shadowBlur, ref S[1026], (u_310 * 1.6d));
_ = J.Set(ctx_304, N.shadowOffsetY, ref S[1027], (u_310 * 0.5d));
_ = J.Set(ctx_304, N.imageSmoothingEnabled, ref S[1028], true);
_ = J.M(ctx_304, N.drawImage, ref S[1029], J.Get(L_303, N.c, ref S[1030]), X_308(J.Gn(L_303, N.x0, ref S[1031])), Z_309(J.Gn(L_303, N.z0, ref S[1032])), ((J.N(J.Get(L_303, N.W, ref S[1033])) * J.N(J.Get(L_303, N.cell, ref S[1034]))) * sc_305), ((J.N(J.Get(L_303, N.H, ref S[1035])) * J.N(J.Get(L_303, N.cell, ref S[1036]))) * sc_305));
_ = J.M(ctx_304, N.restore, ref S[1037]);
mk_312 = J.A();
Val add_313(Val p_325, string kind_326, Val done_327, Val col_328) => (J.T(out Val t106, p_325) ? J.M(mk_312, N.push, ref S[1038], J.O(L22, J.X(p_325, ref S[1039]), J.Z(p_325, ref S[1040]), kind_326, done_327, col_328)) : t106);
{ Arr t107 = J.Walk(J.Get(G_296, N.showpiece, ref S[1041])); for (int it107 = 0; it107 < t107.n; it107++) { string id_329 = J.S(t107.a[it107]);
{ _ = add_313(J.Get(J.GetK(J.Get(G_296, N.showpiece, ref S[1042]), id_329), N.T, ref S[1043]), "lamp", J.Get(J.GetK(J.Get(G_296, N.showpiece, ref S[1044]), id_329), N.taken, ref S[1045]), default(Val));
} } }
{ Arr t108 = J.Walk(J.Get(G_296, N.lampsOf, ref S[1046])); for (int it108 = 0; it108 < t108.n; it108++) { string id_330 = J.S(t108.a[it108]);
{ _ = J.M(J.GetK(J.Get(G_296, N.lampsOf, ref S[1047]), id_330), N.forEach, ref S[1048], J.F2((_113, b_331, i_332) => add_313(J.Get(b_331, N.pos, ref S[1049]), "lamp", (Val)(!!J.T(J.GetK(J.GetK(s_297, J.Get(J.GetK(I_298, id_330), N.lampKey, ref S[1050])), i_332))), default(Val))));
} } }
_ = J.M(J.Get(J.Get(G_296, N.cinder, ref S[1051]), N.vents, ref S[1052]), N.forEach, ref S[1053], J.F2((_114, v_333, i_334) => add_313(J.Get(v_333, N.pos, ref S[1054]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.cinder, ref S[1055]), N.vents, ref S[1056]), i_334))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.cisles, ref S[1057]), N.forges, ref S[1058]), N.forEach, ref S[1059], J.F2((_115, f_335, i_336) => add_313(J.Get(f_335, N.pos, ref S[1060]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.cisles, ref S[1061]), N.forge, ref S[1062]), i_336))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.cisles, ref S[1063]), N.bells, ref S[1064]), N.forEach, ref S[1065], J.F2((_116, b_337, i_338) => add_313(J.Get(b_337, N.pos, ref S[1066]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.cisles, ref S[1067]), N.bells, ref S[1068]), i_338))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.cisles, ref S[1069]), N.nests, ref S[1070]), N.forEach, ref S[1071], J.F2((_117, n_339, i_340) => add_313(J.Get(n_339, N.pos, ref S[1072]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.cisles, ref S[1073]), N.nests, ref S[1074]), i_340))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.rime, ref S[1075]), N.fires, ref S[1076]), N.forEach, ref S[1077], J.F2((_118, f_341, i_342) => add_313(J.Get(f_341, N.pos, ref S[1078]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.rime, ref S[1079]), N.fires, ref S[1080]), i_342))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.clock, ref S[1081]), N.clocks, ref S[1082]), N.forEach, ref S[1083], J.F2((_119, c_343, i_344) => add_313(J.Get(c_343, N.pos, ref S[1084]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.clock, ref S[1085]), N.clocks, ref S[1086]), i_344))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.tide, ref S[1087]), N.shrines, ref S[1088]), N.forEach, ref S[1089], J.F2((_120, c_345, i_346) => add_313(J.Get(c_345, N.pos, ref S[1090]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.tide, ref S[1091]), N.shrines, ref S[1092]), i_346))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.bloom, ref S[1093]), N.mesas, ref S[1094]), N.forEach, ref S[1095], J.F1((_121, m_347) => add_313(J.Get(m_347, N.c, ref S[1096]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.bloom, ref S[1097]), N.flowers, ref S[1098]), J.Get(m_347, N.k, ref S[1099])))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.moon, ref S[1100]), N.bridges, ref S[1101]), N.forEach, ref S[1102], J.F1((_122, b_348) => add_313(J.Get(J.Get(b_348, N.beacon, ref S[1103]), N.pos, ref S[1104]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.moon, ref S[1105]), N.beacons, ref S[1106]), J.Get(b_348, N.k, ref S[1107])))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.dune, ref S[1108]), N.dials, ref S[1109]), N.forEach, ref S[1110], J.F1((_123, d_349) => add_313(J.Get(d_349, N.pos, ref S[1111]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.dune, ref S[1112]), N.dials, ref S[1113]), J.Get(d_349, N.i, ref S[1114])))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.storm, ref S[1115]), N.rods, ref S[1116]), N.forEach, ref S[1117], J.F1((_124, r_350) => add_313(J.Get(r_350, N.pos, ref S[1118]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.storm, ref S[1119]), N.rods, ref S[1120]), J.Get(r_350, N.i, ref S[1121])))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.prism, ref S[1122]), N.lamps, ref S[1123]), N.forEach, ref S[1124], J.F1((_125, l_351) => add_313(J.Get(l_351, N.pos, ref S[1125]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.prism, ref S[1126]), N.lamps, ref S[1127]), J.Get(l_351, N.i, ref S[1128])))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.echo, ref S[1129]), N.lamps, ref S[1130]), N.forEach, ref S[1131], J.F1((_126, l_352) => add_313(J.Get(l_352, N.pos, ref S[1132]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.echo, ref S[1133]), N.lamps, ref S[1134]), J.Get(l_352, N.i, ref S[1135])))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.cap, ref S[1136]), N.lamps, ref S[1137]), N.forEach, ref S[1138], J.F1((_127, l_353) => add_313(J.Get(l_353, N.pos, ref S[1139]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.cap, ref S[1140]), N.lamps, ref S[1141]), J.Get(l_353, N.i, ref S[1142])))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.bub, ref S[1143]), N.lamps, ref S[1144]), N.forEach, ref S[1145], J.F1((_128, l_354) => add_313(J.Get(l_354, N.pos, ref S[1146]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.bub, ref S[1147]), N.lamps, ref S[1148]), J.Get(l_354, N.pearl, ref S[1149])))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.tee, ref S[1150]), N.lamps, ref S[1151]), N.forEach, ref S[1152], J.F1((_129, l_355) => add_313(J.Get(l_355, N.pos, ref S[1153]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.tee, ref S[1154]), N.lamps, ref S[1155]), J.Get(l_355, N.i, ref S[1156])))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.roll, ref S[1157]), N.gongs, ref S[1158]), N.forEach, ref S[1159], J.F1((_130, g_356) => add_313(J.Get(g_356, N.pos, ref S[1160]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.roll, ref S[1161]), N.gongs, ref S[1162]), J.Get(g_356, N.i, ref S[1163])))), default(Val))));
{ Arr t109 = J.Walk(J.Get(G_296, N.heartOf, ref S[1164])); for (int it109 = 0; it109 < t109.n; it109++) { string id_357 = J.S(t109.a[it109]);
{ Val h_358 = J.GetK(J.Get(G_296, N.heartOf, ref S[1165]), id_357);
if (J.T((J.NN(out Val t110, h_358) ? J.Get(t110, N.pos, ref S[1166]) : default(Val)))) { _ = add_313(J.Get(h_358, N.pos, ref S[1167]), "heart", (Val)(!!J.T(J.GetK(s_297, J.Get(J.GetK(I_298, id_357), N.flag, ref S[1168])))), default(Val));
}
} } }
{ Arr t111 = J.It(J.Get(J.Get(G_296, N.guardians, ref S[1169]), N.all, ref S[1170])); for (int it111 = 0; it111 < t111.n; it111++) { Val g_359 = t111.a[it111];
{ if (J.T(J.GetK(s_297, (J.NN(out Val t112, J.GetK(I_298, J.Get(g_359, N.isle, ref S[1171]))) ? J.Get(t112, N.flag, ref S[1172]) : default(Val))))) { _ = add_313(J.Get(g_359, N.home, ref S[1173]), "guard", J.Get(g_359, N.dead, ref S[1174]), default(Val));
}
} } }
{ Arr t113 = J.It(J.Get(J.Get(G_296, N.quests, ref S[1175]), N.all, ref S[1176])); for (int it113 = 0; it113 < t113.n; it113++) { Val b_360 = t113.a[it113];
{ if (!J.T(J.Get(b_360, N.taken, ref S[1177]))) { _ = add_313(J.Get(b_360, N.pos, ref S[1178]), "bloom", (Val)(false), default(Val));
}
} } }
{ Arr t114 = J.It(J.Get(G_296, N.caches, ref S[1179])); for (int it114 = 0; it114 < t114.n; it114++) { Val c_361 = t114.a[it114];
{ if (!J.T(J.GetK(J.Get(s_297, N.caches, ref S[1180]), J.Get(c_361, N.to, ref S[1181])))) { _ = add_313(J.Get(c_361, N.pos, ref S[1182]), "cache", (Val)(false), default(Val));
}
} } }
{ Arr t115 = J.Walk(J.Get(G_296, N.wisps, ref S[1183])); for (int it115 = 0; it115 < t115.n; it115++) { string k_362 = J.S(t115.a[it115]);
{ if (!J.T(J.M(J.Get(s_297, N.wisps, ref S[1184]), N.includes, ref S[1185], k_362))) { _ = add_313(J.Get(J.Get(J.GetK(J.Get(G_296, N.wisps, ref S[1186]), k_362), N.obj, ref S[1187]), N.position, ref S[1188]), "wisp", (Val)(false), J.GetK(WISP_COL_24, k_362));
}
} } }
if (J.T(J.Get(G_296, N.ferryStone, ref S[1189]))) { _ = add_313(J.O(L13, J.X(J.Get(G_296, N.ferryStone, ref S[1190]), ref S[1191]), J.Z(J.Get(G_296, N.ferryStone, ref S[1192]), ref S[1193])), "ferry", (Val)(false), default(Val));
}
if (J.T((J.NN(out Val t116, J.Get(G_296, N.voyage, ref S[1194])) ? J.Get(J.Get(t116, N.ship, ref S[1195]), N.visible, ref S[1196]) : default(Val)))) { _ = add_313(J.Get(J.Get(J.Get(G_296, N.voyage, ref S[1197]), N.ship, ref S[1198]), N.position, ref S[1199]), "ship", (Val)(false), default(Val));
}
if (J.T(J.Get(G_296, N.keeper, ref S[1200]))) { _ = add_313(J.Get(J.Get(G_296, N.keeper, ref S[1201]), N.pos, ref S[1202]), "sable", (Val)(false), default(Val));
}
if (J.T((J.NN(out Val t117, J.Get(G_296, N.ray, ref S[1203])) ? J.M(t117, N.mapMark, ref S[1204]) : default(Val)))) { _ = add_313(J.M(J.Get(G_296, N.ray, ref S[1205]), N.mapMark, ref S[1206]), "ray", (Val)(false), default(Val));
}
if ((J.T((J.NN(out Val t118, J.Get(s_297, N.tower, ref S[1207])) ? J.Get(t118, N.done, ref S[1208]) : default(Val))) && J.T(J.Get(G_296, N.missions, ref S[1209])))) { Val M_363 = J.Get(G_296, N.missions, ref S[1210]);
{ Arr t119 = J.Walk(J.Get(M_363, N.chiefAt, ref S[1211])); for (int it119 = 0; it119 < t119.n; it119++) { string id_364 = J.S(t119.a[it119]);
{ if ((J.T(J.M(M_363, N.open, ref S[1212], id_364)) && !J.T(J.M(M_363, N.done, ref S[1213], id_364, "chief")))) { _ = add_313(J.GetK(J.Get(M_363, N.chiefAt, ref S[1214]), id_364), "shard", (Val)(false), default(Val));
}
} } }
{ Arr t120 = J.Walk(J.Get(J.Get(G_296, N.folk, ref S[1215]), N.people, ref S[1216])); for (int it120 = 0; it120 < t120.n; it120++) { string id_365 = J.S(t120.a[it120]);
{ Val q_366 = J.GetK(J.Get(J.Get(G_296, N.folk, ref S[1217]), N.people, ref S[1218]), id_365);
if (!J.T(J.M(M_363, N.done, ref S[1219], J.Get(J.Get(q_366, N.d, ref S[1220]), N.world, ref S[1221]), ("folk-" + id_365)))) { _ = add_313(J.Get(q_366, N.pos, ref S[1222]), "shard", (Val)(false), default(Val));
}
} } }
}
if ((J.T((J.NN(out Val t121, J.Get(s_297, N.spin, ref S[1223])) ? J.Get(t121, N.done, ref S[1224]) : default(Val))) && J.T(J.Get(G_296, N.sparks, ref S[1225])))) { { Arr t122 = J.It(J.Get(G_296, N.sparks, ref S[1226])); for (int it122 = 0; it122 < t122.n; it122++) { Val sp_367 = t122.a[it122];
{ if ((!J.T(J.Get(sp_367, N.taken, ref S[1227])) && !J.T((J.NN(out Val t123, J.Get(s_297, N.sparks, ref S[1228])) ? J.GetK(t123, J.Get(sp_367, N.id, ref S[1229])) : default(Val))))) { _ = add_313(J.Get(sp_367, N.pos, ref S[1230]), "spark", (Val)(false), default(Val));
}
} } }
}
if (J.T(J.Get(s_297, N.clues, ref S[1231]))) { { Arr t124 = J.Walk(J.Get(s_297, N.clues, ref S[1232])); for (int it124 = 0; it124 < t124.n; it124++) { string id_368 = J.S(t124.a[it124]);
{ if ((J.N(J.GetK(J.Get(s_297, N.clues, ref S[1234]), id_368)) > 1d)) { Val k_371 = default(Val);
double c_369 = J.N(J.M((Val)(id_368), N.indexOf, ref S[1235], ":"));
Val lv_370 = J.M((Val)(id_368), N.slice, ref S[1236], 0d, c_369);
k_371 = (J.T(J.M(J.M((Val)(id_368), N.slice, ref S[1237], (c_369 + 1d)), N.startsWith, ref S[1238], "b:")) ? (Val)("blossoms") : J.M((Val)(id_368), N.slice, ref S[1239], (c_369 + 1d)));
if (((!J.Eq(J.C(worldOfLevel_16, lv_370), J.Get(self, N.world, ref S[1240])) || !J.Eq(J.M(self, N.clueKey, ref S[1241], lv_370, k_371), (Val)(id_368))) || !J.T((J.NN(out Val t125, J.M(self, N.goals, ref S[1242], lv_370)) ? J.M(J.Get(t125, N.rows, ref S[1243]), N.some, ref S[1244], J.F1((_131, r_376) => (Val)((J.Eq(J.Get(r_376, N.k, ref S[1245]), k_371) && J.Lt(J.Get(r_376, N.n, ref S[1248]), J.Get(r_376, N.of, ref S[1249])))))) : default(Val))))) { continue;
}
Val w_372 = J.M(self, N.where, ref S[1250], lv_370, k_371);
if (!J.T(w_372)) { continue;
}
double h_373 = (Lib.Sin(((J.Xn(w_372, ref S[1251]) * 12.9d) + (J.Zn(w_372, ref S[1252]) * 78.2d))) * 43758.5d);
double a_374 = ((h_373 - Math.Floor(h_373)) * 6.283d);
double R_375 = 15d;
_ = J.M(ctx_304, N.save, ref S[1253]);
_ = J.M(ctx_304, N.beginPath, ref S[1254]);
_ = J.M(ctx_304, N.arc, ref S[1255], X_308((J.Xn(w_372, ref S[1256]) + (Lib.Cos(a_374) * 7d))), Z_309((J.Zn(w_372, ref S[1257]) + (Lib.Sin(a_374) * 7d))), Lib.Max((R_375 * sc_305), (u_310 * 3d)), 0d, 7d);
_ = J.Set(ctx_304, N.fillStyle, ref S[1258], "rgba(255,200,90,.16)");
_ = J.M(ctx_304, N.fill, ref S[1259]);
_ = J.Set(ctx_304, N.lineWidth, ref S[1260], (u_310 * 0.45d));
_ = J.M(ctx_304, N.setLineDash, ref S[1261], J.A((u_310 * 1.2d), (u_310 * 0.9d)));
_ = J.Set(ctx_304, N.strokeStyle, ref S[1262], string.Concat("rgba(255,205,110,", J.S((0.65d + (pulse_311 * 0.35d))), ")"));
_ = J.M(ctx_304, N.stroke, ref S[1263]);
_ = J.M(ctx_304, N.restore, ref S[1264]);
}
} } }
}
Val nx_314 = J.M(self, N.next, ref S[1265]);
if ((J.T((J.NN(out Val t127, nx_314) ? J.Get(t127, N.at, ref S[1266]) : default(Val))) && J.Eq(J.C(worldOfLevel_16, J.M(self, N.near, ref S[1267], J.Get(nx_314, N.at, ref S[1268]))), J.Get(self, N.world, ref S[1269])))) { _ = add_313(J.Get(nx_314, N.at, ref S[1270]), "next", (Val)(false), default(Val));
}
_ = J.Set(self, N.marks, ref S[1271], mk_312);
{ Arr t128 = J.It(mk_312); for (int it128 = 0; it128 < t128.n; it128++) { Val m_377 = t128.a[it128];
{ if (((((J.Xn(m_377, ref S[1274]) < J.Gn(L_303, N.x0, ref S[1275])) || (J.Xn(m_377, ref S[1278]) > J.Gn(L_303, N.x1, ref S[1279]))) || (J.Zn(m_377, ref S[1282]) < J.Gn(L_303, N.z0, ref S[1283]))) || (J.Zn(m_377, ref S[1286]) > J.Gn(L_303, N.z1, ref S[1287])))) { continue;
}
_ = J.M(self, N.mark, ref S[1288], ctx_304, X_308(J.Xn(m_377, ref S[1289])), Z_309(J.Zn(m_377, ref S[1290])), m_377, u_310, pulse_311);
} } }
_ = J.Set(ctx_304, N.textAlign, ref S[1291], "center");
_ = J.Set(ctx_304, N.textBaseline, ref S[1292], "middle");
_ = J.Set(ctx_304, N.lineJoin, ref S[1293], "round");
{ Arr t129 = J.It(J.Get(L_303, N.isl, ref S[1294])); for (int it129 = 0; it129 < t129.n; it129++) { Val i_378 = t129.a[it129];
{ Val lv_379 = M_world.LEVEL_OF_132(J.Get(i_378, N.id, ref S[1295]));
if (((J.T(J.M(lv_379, N.startsWith, ref S[1296], "road-")) || ((J.N(J.Get(i_378, N.R, ref S[1298])) < 10d) && !J.Eq(J.Get(i_378, N.id, ref S[1299]), (Val)("keep")))) || J.Eq(J.Get(i_378, N.id, ref S[1300]), (Val)("arena")))) { continue;
}
Val name_380 = (J.T(out Val t130, J.GetK(LABEL_19, J.Get(i_378, N.id, ref S[1301]))) ? t130 : (J.T(out Val t131, J.GetK(I_298, J.Get(i_378, N.id, ref S[1302]))) ? J.Get(J.GetK(I_298, J.Get(i_378, N.id, ref S[1303])), N.name, ref S[1304]) : t131));
if (!J.T(name_380)) { continue;
}
bool big_381 = ((J.N(J.Get(i_378, N.R, ref S[1307])) * J.N((J.T(out Val t133, J.Get(i_378, N.S, ref S[1308])) ? t133 : (Val)(1d)))) > 30d);
double y_382 = Z_309((J.Gn(i_378, N.cz, ref S[1309]) - ((J.N(J.Get(i_378, N.R, ref S[1310])) * J.N((J.T(out Val t134, J.Get(i_378, N.S, ref S[1311])) ? t134 : (Val)(1d)))) * 0.55d)));
_ = J.Set(ctx_304, N.font, ref S[1312], string.Concat(J.S(((big_381 ? 2.6d : 2d) * u_310)), "px Marcellus, Georgia, serif"));
_ = J.Set(ctx_304, N.lineWidth, ref S[1313], (u_310 * 0.6d));
_ = J.Set(ctx_304, N.strokeStyle, ref S[1314], "rgba(8,10,22,.85)");
_ = J.M(ctx_304, N.strokeText, ref S[1315], name_380, X_308(J.Gn(i_378, N.cx, ref S[1316])), y_382);
_ = J.Set(ctx_304, N.fillStyle, ref S[1321], (((J.T(J.GetK(s_297, (J.NN(out Val t135, J.GetK(I_298, J.Get(i_378, N.id, ref S[1317]))) ? J.Get(t135, N.flag, ref S[1318]) : default(Val)))) || J.Eq(J.Get(i_378, N.id, ref S[1319]), (Val)("home"))) || J.Eq(J.Get(i_378, N.id, ref S[1320]), (Val)("keep"))) ? "#ffe7b0" : "#c9cfe0"));
_ = J.M(ctx_304, N.fillText, ref S[1322], name_380, X_308(J.Gn(i_378, N.cx, ref S[1323])), y_382);
} } }
if (J.Eq(J.C(worldOfLevel_16, J.Get(G_296, N.level, ref S[1324])), J.Get(self, N.world, ref S[1325]))) { Val p_383 = J.Get(J.Get(G_296, N.player, ref S[1326]), N.pos, ref S[1327]);
Val yw_384 = (J.NN(out Val t136, (J.NN(out Val t137, J.Get(Lib.g_window, N.__cam, ref S[1328])) ? J.Get(t137, N.yaw, ref S[1329]) : default(Val))) ? t136 : J.Get(J.Get(G_296, N.player, ref S[1330]), N.yaw, ref S[1331]));
double f_385 = Lib.Atan2((-Lib.Sin(J.N(yw_384))), Lib.Cos(J.N(yw_384)));
_ = J.M(ctx_304, N.save, ref S[1332]);
_ = J.M(ctx_304, N.translate, ref S[1333], X_308(J.Xn(p_383, ref S[1334])), Z_309(J.Zn(p_383, ref S[1335])));
_ = J.M(ctx_304, N.rotate, ref S[1336], f_385);
_ = J.M(ctx_304, N.beginPath, ref S[1337]);
_ = J.M(ctx_304, N.arc, ref S[1338], 0d, 0d, (u_310 * (2.2d + (pulse_311 * 0.6d))), 0d, 7d);
_ = J.Set(ctx_304, N.fillStyle, ref S[1339], "rgba(255,230,150,.18)");
_ = J.M(ctx_304, N.fill, ref S[1340]);
_ = J.M(ctx_304, N.beginPath, ref S[1341]);
_ = J.M(ctx_304, N.moveTo, ref S[1342], 0d, ((-u_310) * 1.8d));
_ = J.M(ctx_304, N.lineTo, ref S[1343], (u_310 * 1.15d), (u_310 * 1.2d));
_ = J.M(ctx_304, N.lineTo, ref S[1344], 0d, (u_310 * 0.55d));
_ = J.M(ctx_304, N.lineTo, ref S[1345], ((-u_310) * 1.15d), (u_310 * 1.2d));
_ = J.M(ctx_304, N.closePath, ref S[1346]);
_ = J.Set(ctx_304, N.fillStyle, ref S[1347], "#ffd36a");
_ = J.Set(ctx_304, N.strokeStyle, ref S[1348], "#1a1206");
_ = J.Set(ctx_304, N.lineWidth, ref S[1349], (u_310 * 0.3d));
_ = J.M(ctx_304, N.fill, ref S[1350]);
_ = J.M(ctx_304, N.stroke, ref S[1351]);
_ = J.M(ctx_304, N.restore, ref S[1352]);
}
if ((!J.T(J.Get(self, N.side, ref S[1353])) || !J.Eq(J.Get(self, N.side, ref S[1354]), J.Add(J.Get(self, N.world, ref S[1355]), J.Get(self, N.lastKey, ref S[1356]))))) { _ = J.M(self, N.drawSide, ref S[1357]);
}
return default(Val);
}
public static Val Atlas_26_mark(Val self, Val ctx_386, Val x_387, Val y_388, Val m_389, Val u_390, Val pulse_391) { _ = J.M(ctx_386, N.save, ref S[1358]);
_ = J.M(ctx_386, N.translate, ref S[1359], x_387, y_388);
_ = J.Set(ctx_386, N.lineWidth, ref S[1360], (J.N(u_390) * 0.28d));
if (J.Eq(J.Get(m_389, N.kind, ref S[1361]), (Val)("lamp"))) { _ = J.M(ctx_386, N.beginPath, ref S[1362]);
_ = J.M(ctx_386, N.arc, ref S[1363], 0d, 0d, (J.N(u_390) * 0.95d), 0d, 7d);
if (J.T(J.Get(m_389, N.done, ref S[1364]))) { _ = J.Set(ctx_386, N.fillStyle, ref S[1365], "#ffc24a");
_ = J.M(ctx_386, N.fill, ref S[1366]);
_ = J.Set(ctx_386, N.strokeStyle, ref S[1367], "#3a2205");
_ = J.M(ctx_386, N.stroke, ref S[1368]);
} else { _ = J.Set(ctx_386, N.strokeStyle, ref S[1369], string.Concat("rgba(255,255,255,", J.S((0.55d + (J.N(pulse_391) * 0.45d))), ")"));
_ = J.Set(ctx_386, N.lineWidth, ref S[1370], (J.N(u_390) * 0.4d));
_ = J.M(ctx_386, N.stroke, ref S[1371]);
_ = J.Set(ctx_386, N.fillStyle, ref S[1372], "rgba(10,14,30,.6)");
_ = J.M(ctx_386, N.fill, ref S[1373]);
}
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1374]), (Val)("heart"))) { double r_392 = (J.N(u_390) * 1.5d);
_ = J.M(ctx_386, N.beginPath, ref S[1375]);
_ = J.M(ctx_386, N.moveTo, ref S[1376], 0d, (-r_392));
_ = J.M(ctx_386, N.lineTo, ref S[1377], (r_392 * 0.7d), 0d);
_ = J.M(ctx_386, N.lineTo, ref S[1378], 0d, r_392);
_ = J.M(ctx_386, N.lineTo, ref S[1379], ((-r_392) * 0.7d), 0d);
_ = J.M(ctx_386, N.closePath, ref S[1380]);
_ = J.Set(ctx_386, N.fillStyle, ref S[1382], (J.T(J.Get(m_389, N.done, ref S[1381])) ? "#fff0b0" : "rgba(150,160,190,.9)"));
_ = J.Set(ctx_386, N.strokeStyle, ref S[1384], (J.T(J.Get(m_389, N.done, ref S[1383])) ? "#a06a10" : "#1a2034"));
_ = J.M(ctx_386, N.fill, ref S[1385]);
_ = J.M(ctx_386, N.stroke, ref S[1386]);
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1387]), (Val)("spark"))) { _ = J.Set(ctx_386, N.fillStyle, ref S[1388], "#ffb8e0");
_ = J.Set(ctx_386, N.strokeStyle, ref S[1389], "#3a1030");
_ = J.M(ctx_386, N.beginPath, ref S[1390]);
{ double k_393 = 0d;
for (; (k_393 < 8d); k_393++) { { double a_394 = (k_393 * 0.7854d);
double r_395 = (J.T((k_393 % 2d)) ? (J.N(u_390) * 0.3d) : (J.N(u_390) * 0.75d));
_ = J.M(ctx_386, N.lineTo, ref S[1391], (Lib.Cos(a_394) * r_395), (Lib.Sin(a_394) * r_395));
} } }
_ = J.M(ctx_386, N.closePath, ref S[1392]);
_ = J.M(ctx_386, N.fill, ref S[1393]);
_ = J.M(ctx_386, N.stroke, ref S[1394]);
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1395]), (Val)("bloom"))) { _ = J.Set(ctx_386, N.fillStyle, ref S[1396], "#ff8fc0");
_ = J.Set(ctx_386, N.strokeStyle, ref S[1397], "#3a1024");
{ double k_396 = 0d;
for (; (k_396 < 5d); k_396++) { { double a_397 = (k_396 * 1.2566d);
_ = J.M(ctx_386, N.beginPath, ref S[1398]);
_ = J.M(ctx_386, N.arc, ref S[1399], ((Lib.Cos(a_397) * J.N(u_390)) * 0.55d), ((Lib.Sin(a_397) * J.N(u_390)) * 0.55d), (J.N(u_390) * 0.42d), 0d, 7d);
_ = J.M(ctx_386, N.fill, ref S[1400]);
} } }
_ = J.M(ctx_386, N.beginPath, ref S[1401]);
_ = J.M(ctx_386, N.arc, ref S[1402], 0d, 0d, (J.N(u_390) * 0.3d), 0d, 7d);
_ = J.Set(ctx_386, N.fillStyle, ref S[1403], "#ffe28a");
_ = J.M(ctx_386, N.fill, ref S[1404]);
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1405]), (Val)("wisp"))) { _ = J.M(ctx_386, N.beginPath, ref S[1406]);
_ = J.M(ctx_386, N.arc, ref S[1407], 0d, 0d, (J.N(u_390) * (0.9d + (J.N(pulse_391) * 0.35d))), 0d, 7d);
_ = J.Set(ctx_386, N.fillStyle, ref S[1409], J.Get(m_389, N.col, ref S[1408]));
_ = J.Set(ctx_386, N.shadowColor, ref S[1411], J.Get(m_389, N.col, ref S[1410]));
_ = J.Set(ctx_386, N.shadowBlur, ref S[1412], (J.N(u_390) * 2d));
_ = J.M(ctx_386, N.fill, ref S[1413]);
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1414]), (Val)("cache"))) { _ = J.Set(ctx_386, N.fillStyle, ref S[1415], "#c88a4a");
_ = J.Set(ctx_386, N.strokeStyle, ref S[1416], "#2a1606");
_ = J.M(ctx_386, N.fillRect, ref S[1417], ((-J.N(u_390)) * 0.8d), ((-J.N(u_390)) * 0.55d), (J.N(u_390) * 1.6d), (J.N(u_390) * 1.1d));
_ = J.M(ctx_386, N.strokeRect, ref S[1418], ((-J.N(u_390)) * 0.8d), ((-J.N(u_390)) * 0.55d), (J.N(u_390) * 1.6d), (J.N(u_390) * 1.1d));
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1419]), (Val)("guard"))) { _ = J.M(ctx_386, N.beginPath, ref S[1420]);
_ = J.M(ctx_386, N.arc, ref S[1421], 0d, 0d, (J.N(u_390) * 1.2d), 0d, 7d);
_ = J.Set(ctx_386, N.fillStyle, ref S[1423], (J.T(J.Get(m_389, N.done, ref S[1422])) ? "#9fe0a0" : "#e0504a"));
_ = J.Set(ctx_386, N.strokeStyle, ref S[1424], "#1a0a0a");
_ = J.M(ctx_386, N.fill, ref S[1425]);
_ = J.M(ctx_386, N.stroke, ref S[1426]);
_ = J.Set(ctx_386, N.fillStyle, ref S[1427], "#1a0a0a");
_ = J.Set(ctx_386, N.font, ref S[1428], string.Concat("bold ", J.S((J.N(u_390) * 1.5d)), "px sans-serif"));
_ = J.Set(ctx_386, N.textAlign, ref S[1429], "center");
_ = J.Set(ctx_386, N.textBaseline, ref S[1430], "middle");
_ = J.M(ctx_386, N.fillText, ref S[1431], (J.T(J.Get(m_389, N.done, ref S[1432])) ? "✓" : "!"), 0d, (J.N(u_390) * 0.1d));
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1433]), (Val)("ferry"))) { _ = J.M(ctx_386, N.beginPath, ref S[1434]);
_ = J.M(ctx_386, N.arc, ref S[1435], 0d, 0d, (J.N(u_390) * 1d), 0d, 7d);
_ = J.Set(ctx_386, N.fillStyle, ref S[1436], "#7fe6ff");
_ = J.Set(ctx_386, N.strokeStyle, ref S[1437], "#0a2a34");
_ = J.M(ctx_386, N.fill, ref S[1438]);
_ = J.M(ctx_386, N.stroke, ref S[1439]);
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1440]), (Val)("ship"))) { _ = J.Set(ctx_386, N.fillStyle, ref S[1441], "#e8d2a0");
_ = J.Set(ctx_386, N.strokeStyle, ref S[1442], "#2a1a08");
_ = J.M(ctx_386, N.beginPath, ref S[1443]);
_ = J.M(ctx_386, N.moveTo, ref S[1444], ((-J.N(u_390)) * 1.4d), ((-J.N(u_390)) * 0.2d));
_ = J.M(ctx_386, N.lineTo, ref S[1445], (J.N(u_390) * 1.4d), ((-J.N(u_390)) * 0.2d));
_ = J.M(ctx_386, N.lineTo, ref S[1446], (J.N(u_390) * 0.9d), (J.N(u_390) * 0.8d));
_ = J.M(ctx_386, N.lineTo, ref S[1447], ((-J.N(u_390)) * 0.9d), (J.N(u_390) * 0.8d));
_ = J.M(ctx_386, N.closePath, ref S[1448]);
_ = J.M(ctx_386, N.fill, ref S[1449]);
_ = J.M(ctx_386, N.stroke, ref S[1450]);
_ = J.M(ctx_386, N.beginPath, ref S[1451]);
_ = J.M(ctx_386, N.moveTo, ref S[1452], 0d, ((-J.N(u_390)) * 0.2d));
_ = J.M(ctx_386, N.lineTo, ref S[1453], 0d, ((-J.N(u_390)) * 1.6d));
_ = J.M(ctx_386, N.lineTo, ref S[1454], (J.N(u_390) * 0.9d), ((-J.N(u_390)) * 0.5d));
_ = J.M(ctx_386, N.closePath, ref S[1455]);
_ = J.M(ctx_386, N.fill, ref S[1456]);
_ = J.M(ctx_386, N.stroke, ref S[1457]);
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1458]), (Val)("ray"))) { _ = J.Set(ctx_386, N.fillStyle, ref S[1459], "#5fd0ff");
_ = J.Set(ctx_386, N.strokeStyle, ref S[1460], "#06202c");
_ = J.M(ctx_386, N.beginPath, ref S[1461]);
_ = J.M(ctx_386, N.moveTo, ref S[1462], 0d, ((-J.N(u_390)) * 0.8d));
_ = J.M(ctx_386, N.quadraticCurveTo, ref S[1463], (J.N(u_390) * 1.2d), ((-J.N(u_390)) * 0.5d), (J.N(u_390) * 1.7d), (J.N(u_390) * 0.5d));
_ = J.M(ctx_386, N.quadraticCurveTo, ref S[1464], (J.N(u_390) * 0.6d), (J.N(u_390) * 0.2d), 0d, (J.N(u_390) * 0.9d));
_ = J.M(ctx_386, N.quadraticCurveTo, ref S[1465], ((-J.N(u_390)) * 0.6d), (J.N(u_390) * 0.2d), ((-J.N(u_390)) * 1.7d), (J.N(u_390) * 0.5d));
_ = J.M(ctx_386, N.quadraticCurveTo, ref S[1466], ((-J.N(u_390)) * 1.2d), ((-J.N(u_390)) * 0.5d), 0d, ((-J.N(u_390)) * 0.8d));
_ = J.M(ctx_386, N.fill, ref S[1467]);
_ = J.M(ctx_386, N.stroke, ref S[1468]);
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1469]), (Val)("next"))) { double r_398 = (J.N(u_390) * (1.7d + (J.N(pulse_391) * 0.5d)));
_ = J.M(ctx_386, N.beginPath, ref S[1470]);
{ double k_399 = 0d;
for (; (k_399 < 10d); k_399++) { { double a_400 = (((k_399 * Math.PI) / 5d) - (Math.PI / 2d));
double q_401 = (J.T((k_399 % 2d)) ? (r_398 * 0.45d) : r_398);
_ = J.M(ctx_386, N.lineTo, ref S[1471], (Lib.Cos(a_400) * q_401), (Lib.Sin(a_400) * q_401));
} } }
_ = J.M(ctx_386, N.closePath, ref S[1472]);
_ = J.Set(ctx_386, N.fillStyle, ref S[1473], "#ffe680");
_ = J.Set(ctx_386, N.shadowColor, ref S[1474], "#ffd040");
_ = J.Set(ctx_386, N.shadowBlur, ref S[1475], (J.N(u_390) * 2.5d));
_ = J.M(ctx_386, N.fill, ref S[1476]);
_ = J.Set(ctx_386, N.shadowBlur, ref S[1477], 0d);
_ = J.Set(ctx_386, N.strokeStyle, ref S[1478], "#3a2a00");
_ = J.M(ctx_386, N.stroke, ref S[1479]);
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1480]), (Val)("shard"))) { double r_402 = (J.N(u_390) * 0.9d);
_ = J.M(ctx_386, N.beginPath, ref S[1481]);
{ double k_403 = 0d;
for (; (k_403 < 8d); k_403++) { { double a_404 = ((k_403 * Math.PI) / 4d);
double q_405 = (J.T((k_403 % 2d)) ? (r_402 * 0.4d) : r_402);
_ = J.M(ctx_386, N.lineTo, ref S[1482], (Lib.Cos(a_404) * q_405), (Lib.Sin(a_404) * q_405));
} } }
_ = J.M(ctx_386, N.closePath, ref S[1483]);
_ = J.Set(ctx_386, N.fillStyle, ref S[1484], "#ffe27a");
_ = J.Set(ctx_386, N.strokeStyle, ref S[1485], "#3a2a05");
_ = J.M(ctx_386, N.fill, ref S[1486]);
_ = J.M(ctx_386, N.stroke, ref S[1487]);
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1488]), (Val)("sable"))) { _ = J.M(ctx_386, N.beginPath, ref S[1489]);
_ = J.M(ctx_386, N.arc, ref S[1490], 0d, 0d, (J.N(u_390) * 0.8d), 0d, 7d);
_ = J.Set(ctx_386, N.fillStyle, ref S[1491], "#ffd98a");
_ = J.Set(ctx_386, N.strokeStyle, ref S[1492], "#2a1a06");
_ = J.M(ctx_386, N.fill, ref S[1493]);
_ = J.M(ctx_386, N.stroke, ref S[1494]);
}












_ = J.M(ctx_386, N.restore, ref S[1495]);
return default(Val);
}
public static Val Atlas_26_drawSide(Val self) { Val s_407 = default(Val);
Val I_408 = default(Val);
Val G_406 = J.Get(self, N.G, ref S[1496]);
s_407 = J.Get(G_406, N.state, ref S[1497]);
I_408 = J.Get(self, N.ISLE, ref S[1498]);
bool here_409 = J.Eq(J.C(worldOfLevel_16, J.Get(G_406, N.level, ref S[1499])), J.Get(self, N.world, ref S[1500]));
_ = J.Set(self, N.side, ref S[1503], J.Add(J.Get(self, N.world, ref S[1501]), J.Get(self, N.lastKey, ref S[1502])));
_ = J.Set(__13("atlas-title"), N.textContent, ref S[1505], J.GetK(WORLD_NAME_14, J.Get(self, N.world, ref S[1504])));
Val isles_410 = J.M(Lib.Object_keys(I_408), N.filter, ref S[1506], J.F1((_134, id_416) => (Val)(J.Eq(J.C(worldOfLevel_16, id_416), J.Get(self, N.world, ref S[1507])))));
double awake_411 = J.Len(J.M(isles_410, N.filter, ref S[1508], J.F1((_135, id_417) => J.GetK(s_407, J.Get(J.GetK(I_408, id_417), N.flag, ref S[1509])))));
_ = J.Set(__13("atlas-sub"), N.innerHTML, ref S[1510], string.Concat("Hearts awake &nbsp;", J.S(awake_411), " / ", J.S(J.Len(isles_410))));
Val g_412 = (J.T(out Val t140, (Val)(here_409)) ? J.M(self, N.goals, ref S[1511], J.Get(G_406, N.level, ref S[1512])) : t140);
_ = J.Set(__13("atlas-list"), N.innerHTML, ref S[1520], (J.T(g_412) ? (string.Concat("<div class=\"tk-title\">You are on ", J.S(J.Get(g_412, N.title, ref S[1513])), "</div>") + J.S(J.M(self, N.rowsHtml, ref S[1514], g_412))) : ("<div class=\"tk-title\">Still asleep</div>" + J.S((J.T(out Val t142, J.M(J.M(J.M(isles_410, N.filter, ref S[1515], J.F1((_136, id_418) => (Val)(!J.T(J.GetK(s_407, J.Get(J.GetK(I_408, id_418), N.flag, ref S[1516])))))), N.map, ref S[1517], J.F1((_137, id_419) => (Val)(string.Concat("<div class=\"tk-row\"><i></i><b>", J.S(J.Get(J.GetK(I_408, id_419), N.name, ref S[1518])), "</b></div>")))), N.join, ref S[1519], "")) ? t142 : (Val)("<div class=\"tk-row done\"><i>&#10003;</i><b>All awake</b></div>"))))));
Val nx_413 = J.M(self, N.next, ref S[1521]);
if (J.T(nx_413)) { _ = J.Set(J.Tmp(out Val t143, __13("atlas-list")), N.innerHTML, ref S[1524], J.Add(J.Get(t143, N.innerHTML, ref S[1522]), (Val)(string.Concat("<div class=\"tk-next\"><span>Next</span>", J.S(J.Get(nx_413, N.t, ref S[1523])), "</div>"))));
}
Val key_414 = J.A(J.A("next", "Next"), J.A("lamp", "Goal"), J.A("lampdone", "Done"), J.A("heart", "Heartstone"), J.A("bloom", "Heart blossom trial"), J.A("spark", "Lost sparkling"), J.A("wisp", "Wisp to befriend"), J.A("cache", "Wayfarer's cache"), J.A("guard", "Guardian"), J.A("ship", "Sky-ship"), J.A("ferry", "Ferry stone"), J.A("sable", "Sable"), J.A("ray", "Loft the skyray"));
_ = J.Set(__13("atlas-key"), N.innerHTML, ref S[1527], J.M(J.M(key_414, N.map, ref S[1525], J.F1((_138, p138_0) => { Val k_420 = J.At(p138_0, 0d);
Val t_421 = J.At(p138_0, 1d);
return (Val)(string.Concat(new string[] { "<div class=\"key\"><canvas data-k=\"", J.S(k_420), "\" width=\"40\" height=\"40\"></canvas>", J.S(t_421), "</div>" })); })), N.join, ref S[1526], ""));
{ Arr t145 = J.It(J.M(__13("atlas-key"), N.querySelectorAll, ref S[1528], "canvas")); for (int it145 = 0; it145 < t145.n; it145++) { Val c_422 = t145.a[it145];
{ Val k_423 = J.Get(J.Get(c_422, N.dataset, ref S[1529]), N.k, ref S[1530]);
Val ctx_424 = J.M(c_422, N.getContext, ref S[1531], "2d");
_ = J.M(self, N.mark, ref S[1532], ctx_424, 20d, 20d, J.O(L23, (J.Eq(k_423, (Val)("lampdone")) ? (Val)("lamp") : k_423), J.Eq(k_423, (Val)("lampdone")), "#ff9a4a"), 8d, 1d);
} } }
bool more_415 = (J.Len(J.M(self, N.worldsKnown, ref S[1534])) > 1d);
_ = J.Set(__13("atlas-help"), N.innerHTML, ref S[1535], ((more_415 ? "<span class=\"btn\">LB</span> <span class=\"btn\">RB</span> other worlds &nbsp; " : "") + string.Concat("<span class=\"btn b\">B</span> or ", M_ui.VIEW_BTN_4, " close")));
return default(Val);
}
public static Val __13(string id_27) => J.M(Lib.g_document, N.getElementById, ref S[1536], id_27);
public static Val sum_25(Val a_28) => J.M((J.T(out Val t147, a_28) ? t147 : J.A()), N.reduce, ref S[1537], J.F2((_141, x_29, y_30) => J.Add(x_29, (Val)((J.T(y_30) ? 1d : 0d)))), 0d);
}
}

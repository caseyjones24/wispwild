// Written by unity/tools/translate from src/atlas.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_atlas {
static readonly Site[] S = new Site[1543];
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
M_letters.Init();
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
if ((J.T(gd_42) && !J.T((J.NN(out Val t16, J.Get(G_36, N.cold, ref S[79])) ? J.M(t16, N.tells, ref S[80], level_35) : default(Val))))) { _ = row_40((Val)("guard"), (Val)(((J.T(J.GetK(s_37, J.Get(J.GetK(I_38, level_35), N.flag, ref S[81]))) || J.T(J.Get(gd_42, N.dead, ref S[82]))) ? string.Concat("Defeat ", J.S(J.Get(gd_42, N.name, ref S[83]))) : string.Concat("Or call out ", J.S(J.Get(gd_42, N.name, ref S[84]))))), (Val)((J.T(J.Get(gd_42, N.dead, ref S[85])) ? 1d : 0d)), default(Val));
}
if (((J.T(J.Get(G_36, N.story, ref S[86])) && J.T(J.GetK(M_letters.LETTERS_1, level_35))) && (J.T(J.M(J.Get(G_36, N.story, ref S[87]), N.pageAt, ref S[88], level_35)) || J.T(J.GetK(J.Get(J.Get(J.Get(G_36, N.story, ref S[89]), N.S, ref S[90]), N.pages, ref S[91]), level_35))))) { _ = row_40((Val)("page"), (Val)("Read the letter by the heartstone"), (Val)((J.T(J.GetK(J.Get(J.Get(J.Get(G_36, N.story, ref S[92]), N.S, ref S[93]), N.pages, ref S[94]), level_35)) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("dusk")) && !J.T(J.Get(J.Get(G_36, N.glim, ref S[95]), N.taken, ref S[96])))) { _ = row_40((Val)("lights"), (Val)("Lights with you"), (Val)(Lib.Min((J.T((J.NN(out Val t17, J.Get(J.Get(J.Get(G_36, N.kin, ref S[97]), N.a, ref S[98]), N.dusk, ref S[99])) ? J.Get(t17, N.with, ref S[100]) : default(Val))) ? 100d : 89d), J.N(J.Get(J.Get(G_36, N.glim, ref S[101]), N.n, ref S[102])))), (J.T((J.NN(out Val t18, J.Get(J.Get(J.Get(G_36, N.kin, ref S[103]), N.a, ref S[104]), N.dusk, ref S[105])) ? J.Get(t18, N.with, ref S[106]) : default(Val))) ? 100d : 89d));
}
if ((J.Eq(level_35, (Val)("mist")) && J.T(J.Get(s_37, N.heart2, ref S[107])))) { _ = row_40((Val)("go:reed"), (Val)("Find where the fish came from"), (Val)((J.T((J.NN(out Val t19, J.Get(s_37, N.reed, ref S[108])) ? J.Get(t19, N.met, ref S[109]) : default(Val))) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("gale")) && J.T(J.Get(s_37, N.heart4, ref S[110])))) { _ = row_40((Val)("go:down"), (Val)("Find out who's calling from the hills"), (Val)((J.T((J.NN(out Val t20, J.Get(s_37, N.down, ref S[111])) ? J.Get(t20, N.met, ref S[112]) : default(Val))) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("dusk")) && J.T(J.Get(s_37, N.heart5, ref S[113])))) { _ = row_40((Val)("go:holl"), (Val)("Take the road south"), (Val)((J.T((J.NN(out Val t21, J.Get(s_37, N.holl, ref S[114])) ? J.Get(t21, N.met, ref S[115]) : default(Val))) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("hush")) && J.T(J.Get(s_37, N.heart3, ref S[116])))) { _ = row_40((Val)("go:fair"), (Val)("Follow the music"), (Val)((J.T((J.NN(out Val t22, J.Get(s_37, N.fair, ref S[117])) ? J.Get(t22, N.met, ref S[118]) : default(Val))) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("main")) && J.T(J.Get(s_37, N.heart, ref S[119])))) { _ = row_40((Val)("go:wick"), (Val)("Fly the old balloon"), (Val)((J.T((J.NN(out Val t23, J.Get(s_37, N.wick, ref S[120])) ? J.Get(t23, N.met, ref S[121]) : default(Val))) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_35, (Val)("gale")) && J.T(J.Get(s_37, N.heart4, ref S[122])))) { _ = row_40((Val)("ray"), (Val)("Meet Loft the skyray"), (Val)((J.T(J.Get(s_37, N.ray, ref S[123])) ? 1d : 0d)), default(Val));
}
if (J.Eq(level_35, (Val)("sun"))) { Val su_59 = (J.T(out Val t24, J.Get(s_37, N.sun, ref S[124])) ? t24 : (Val)J.O0());
_ = row_40((Val)("lamps"), (Val)("Light the three sun lamps"), J.M((J.T(out Val t25, J.Get(su_59, N.lamps, ref S[125])) ? t25 : J.A()), N.reduce, ref S[126], J.F2((_8, a_60, c_61) => J.Add(a_60, c_61)), 0d), 3d);
_ = row_40((Val)("core"), (Val)("Reach the core"), (Val)((J.T(J.Get(su_59, N.done, ref S[127])) ? 1d : 0d)), default(Val));
if (J.T(J.Get(su_59, N.done, ref S[128]))) { _ = row_40((Val)("give"), (Val)("Give the light back"), (Val)(((J.T(J.Get(su_59, N.given, ref S[129])) || J.T(J.Get(s_37, N.sunEnd, ref S[130]))) ? 1d : 0d)), default(Val));
}
}
{ Arr t26 = J.It((J.T(out Val t27, (J.NN(out Val t28, J.Get(G_36, N.missions, ref S[131])) ? J.M(t28, N.rows, ref S[132], level_35) : default(Val))) ? t27 : J.A())); for (int it26 = 0; it26 < t26.n; it26++) { Val m_62 = t26.a[it26];
{ _ = row_40(J.Get(m_62, N.k, ref S[133]), J.Get(m_62, N.t, ref S[134]), J.Get(m_62, N.n, ref S[135]), J.Get(m_62, N.of, ref S[136]));
} } }
Val t29 = J.M(J.Get(G_36, N.quests, ref S[137]), N.countOn, ref S[138], level_35);
Val ba_43 = J.At(t29, 0d);
Val bb_44 = J.At(t29, 1d);
if (J.T(bb_44)) { _ = row_40((Val)("blossoms"), (Val)("Heart blossoms"), ba_43, bb_44);
}
Val sp_45 = J.M(J.Get(G_36, N.sparks, ref S[139]), N.filter, ref S[140], J.F1((_9, q_63) => (Val)(J.Eq(J.Get(q_63, N.isle, ref S[141]), level_35))));
if (J.T(J.Len(sp_45))) { _ = row_40((Val)("sparks"), (Val)("Sparklings"), (Val)(J.Len(J.M(sp_45, N.filter, ref S[142], J.F1((_10, q_64) => J.Get(q_64, N.taken, ref S[143]))))), J.Len(sp_45));
}
return J.O(L8, title_41, rows_39);
}
public static Val Atlas_26_lamps(Val self, Val id_65) { Val s_67 = default(Val);
Val I_68 = default(Val);
Val ci_69 = default(Val);
Val ex_70 = default(Val);
Val G_66 = J.Get(self, N.G, ref S[144]);
s_67 = J.Get(G_66, N.state, ref S[145]);
I_68 = J.Get(self, N.ISLE, ref S[146]);
if (J.T(J.GetK(J.Get(G_66, N.showpiece, ref S[147]), id_65))) { return J.A(J.O(L9, J.Get(J.GetK(J.Get(G_66, N.showpiece, ref S[148]), id_65), N.T, ref S[149]), J.Get(J.GetK(J.Get(G_66, N.showpiece, ref S[150]), id_65), N.taken, ref S[151])));
}
if (J.T(J.GetK(J.Get(G_66, N.lampsOf, ref S[152]), id_65))) { return J.M(J.GetK(J.Get(G_66, N.lampsOf, ref S[153]), id_65), N.map, ref S[154], J.F2((_12, b_71, i_72) => J.O(L9, J.Get(b_71, N.pos, ref S[155]), !!J.T(J.GetK(J.GetK(s_67, J.Get(J.GetK(I_68, id_65), N.lampKey, ref S[156])), i_72)))));
}
if (J.Eq(id_65, (Val)("cinder"))) { return J.M(J.Get(J.Get(G_66, N.cinder, ref S[157]), N.vents, ref S[158]), N.map, ref S[159], J.F2((_13, v_73, i_74) => J.O(L9, J.Get(v_73, N.pos, ref S[160]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.cinder, ref S[161]), N.vents, ref S[162]), i_74)))));
}
ci_69 = J.GetK(J.O(L10, J.A(J.Get(J.Get(G_66, N.cisles, ref S[163]), N.forges, ref S[164]), "forge"), J.A(J.Get(J.Get(G_66, N.cisles, ref S[165]), N.bells, ref S[166]), "bells"), J.A(J.Get(J.Get(G_66, N.cisles, ref S[167]), N.nests, ref S[168]), "nests")), id_65);
if (J.T(ci_69)) { return J.M(J.At(ci_69, 0d), N.map, ref S[169], J.F2((_14, f_75, i_76) => J.O(L9, J.Get(f_75, N.pos, ref S[170]), !!J.T(J.GetK(J.GetK(J.Get(s_67, N.cisles, ref S[171]), J.At(ci_69, 1d)), i_76)))));
}
ex_70 = J.GetK(J.O(L11, J.A(J.Get(J.Get(G_66, N.rime, ref S[172]), N.fires, ref S[173]), "fires"), J.A(J.Get(J.Get(G_66, N.clock, ref S[174]), N.clocks, ref S[175]), "clocks"), J.A(J.Get(J.Get(G_66, N.tide, ref S[176]), N.shrines, ref S[177]), "shrines")), id_65);
if (J.Eq(id_65, (Val)("bub"))) { return J.M(J.Get(J.Get(G_66, N.bub, ref S[178]), N.lamps, ref S[179]), N.map, ref S[180], J.F1((_15, l_77) => J.O(L9, J.Get(l_77, N.pos, ref S[181]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.bub, ref S[182]), N.lamps, ref S[183]), J.Get(l_77, N.pearl, ref S[184]))))));
}
if (J.Eq(id_65, (Val)("tee"))) { return J.M(J.Get(J.Get(G_66, N.tee, ref S[185]), N.lamps, ref S[186]), N.map, ref S[187], J.F1((_16, l_78) => J.O(L9, J.Get(l_78, N.pos, ref S[188]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.tee, ref S[189]), N.lamps, ref S[190]), J.Get(l_78, N.i, ref S[191]))))));
}
if (J.Eq(id_65, (Val)("roll"))) { return J.M(J.Get(J.Get(G_66, N.roll, ref S[192]), N.gongs, ref S[193]), N.map, ref S[194], J.F1((_17, g_79) => J.O(L9, J.Get(g_79, N.pos, ref S[195]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.roll, ref S[196]), N.gongs, ref S[197]), J.Get(g_79, N.i, ref S[198]))))));
}
if (J.Eq(id_65, (Val)("ring"))) { return J.M(J.Get(J.Get(G_66, N.ring, ref S[199]), N.lamps, ref S[200]), N.map, ref S[201], J.F1((_18, l_80) => J.O(L9, J.Get(l_80, N.pos, ref S[202]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.ring, ref S[203]), N.lamps, ref S[204]), J.Get(l_80, N.i, ref S[205]))))));
}
if (J.Eq(id_65, (Val)("year"))) { return J.M(J.Get(J.Get(G_66, N.year, ref S[206]), N.lamps, ref S[207]), N.map, ref S[208], J.F1((_19, l_81) => J.O(L9, J.Get(l_81, N.pos, ref S[209]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.year, ref S[210]), N.lamps, ref S[211]), J.Get(l_81, N.i, ref S[212]))))));
}
if (J.Eq(id_65, (Val)("tind"))) { return J.M(J.Get(J.Get(G_66, N.tind, ref S[213]), N.lamps, ref S[214]), N.map, ref S[215], J.F1((_20, l_82) => J.O(L9, J.Get(l_82, N.pos, ref S[216]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.tind, ref S[217]), N.lamps, ref S[218]), J.Get(l_82, N.i, ref S[219]))))));
}
if (J.Eq(id_65, (Val)("weir"))) { return J.M(J.Get(J.Get(G_66, N.weir, ref S[220]), N.lamps, ref S[221]), N.map, ref S[222], J.F1((_21, l_83) => J.O(L9, J.Get(l_83, N.pos, ref S[223]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.weir, ref S[224]), N.lamps, ref S[225]), J.Get(l_83, N.i, ref S[226]))))));
}
if (J.Eq(id_65, (Val)("trun"))) { return J.M(J.Get(J.Get(G_66, N.trun, ref S[227]), N.lamps, ref S[228]), N.map, ref S[229], J.F1((_22, l_84) => J.O(L9, J.Get(l_84, N.pos, ref S[230]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.trun, ref S[231]), N.lamps, ref S[232]), J.Get(l_84, N.i, ref S[233]))))));
}
if (J.Eq(id_65, (Val)("lode"))) { return J.M(J.Get(J.Get(G_66, N.lode, ref S[234]), N.lamps, ref S[235]), N.map, ref S[236], J.F1((_23, l_85) => J.O(L9, J.Get(l_85, N.pos, ref S[237]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.lode, ref S[238]), N.lamps, ref S[239]), J.Get(l_85, N.i, ref S[240]))))));
}
if (J.Eq(id_65, (Val)("slip"))) { return J.M(J.Get(J.Get(G_66, N.slip, ref S[241]), N.lamps, ref S[242]), N.map, ref S[243], J.F1((_24, l_86) => J.O(L9, J.Get(l_86, N.pos, ref S[244]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.slip, ref S[245]), N.lamps, ref S[246]), J.Get(l_86, N.i, ref S[247]))))));
}
if (J.Eq(id_65, (Val)("span"))) { return J.M(J.Get(J.Get(G_66, N.span, ref S[248]), N.lamps, ref S[249]), N.map, ref S[250], J.F1((_25, l_87) => J.O(L9, J.Get(l_87, N.pos, ref S[251]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.span, ref S[252]), N.lamps, ref S[253]), J.Get(l_87, N.i, ref S[254]))))));
}
if (J.Eq(id_65, (Val)("mum"))) { return J.M(J.Get(J.Get(G_66, N.mum, ref S[255]), N.lamps, ref S[256]), N.map, ref S[257], J.F1((_26, l_88) => J.O(L9, J.Get(l_88, N.pos, ref S[258]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.mum, ref S[259]), N.lamps, ref S[260]), J.Get(l_88, N.i, ref S[261]))))));
}
if (J.Eq(id_65, (Val)("gliss"))) { return J.M(J.Get(J.Get(G_66, N.gliss, ref S[262]), N.lamps, ref S[263]), N.map, ref S[264], J.F1((_27, l_89) => J.O(L9, J.Get(l_89, N.pos, ref S[265]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.gliss, ref S[266]), N.lamps, ref S[267]), J.Get(l_89, N.i, ref S[268]))))));
}
if (J.Eq(id_65, (Val)("sway"))) { return J.M(J.Get(J.Get(G_66, N.sway, ref S[269]), N.lamps, ref S[270]), N.map, ref S[271], J.F1((_28, l_90) => J.O(L9, J.Get(l_90, N.pos, ref S[272]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.sway, ref S[273]), N.lamps, ref S[274]), J.Get(l_90, N.i, ref S[275]))))));
}
if (J.Eq(id_65, (Val)("wool"))) { return J.M(J.Get(J.Get(G_66, N.wool, ref S[276]), N.lamps, ref S[277]), N.map, ref S[278], J.F1((_29, l_91) => J.O(L9, J.Get(l_91, N.pos, ref S[279]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.wool, ref S[280]), N.lamps, ref S[281]), J.Get(l_91, N.i, ref S[282]))))));
}
if (J.Eq(id_65, (Val)("cap"))) { return J.M(J.Get(J.Get(G_66, N.cap, ref S[283]), N.lamps, ref S[284]), N.map, ref S[285], J.F1((_30, l_92) => J.O(L9, J.Get(l_92, N.pos, ref S[286]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.cap, ref S[287]), N.lamps, ref S[288]), J.Get(l_92, N.i, ref S[289]))))));
}
if (J.Eq(id_65, (Val)("echo"))) { return J.M(J.Get(J.Get(G_66, N.echo, ref S[290]), N.lamps, ref S[291]), N.map, ref S[292], J.F1((_31, l_93) => J.O(L9, J.Get(l_93, N.pos, ref S[293]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.echo, ref S[294]), N.lamps, ref S[295]), J.Get(l_93, N.i, ref S[296]))))));
}
if (J.Eq(id_65, (Val)("prism"))) { return J.M(J.Get(J.Get(G_66, N.prism, ref S[297]), N.lamps, ref S[298]), N.map, ref S[299], J.F1((_32, l_94) => J.O(L9, J.Get(l_94, N.pos, ref S[300]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.prism, ref S[301]), N.lamps, ref S[302]), J.Get(l_94, N.i, ref S[303]))))));
}
if (J.Eq(id_65, (Val)("storm"))) { return J.M(J.Get(J.Get(G_66, N.storm, ref S[304]), N.rods, ref S[305]), N.map, ref S[306], J.F1((_33, r_95) => J.O(L9, J.Get(r_95, N.pos, ref S[307]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.storm, ref S[308]), N.rods, ref S[309]), J.Get(r_95, N.i, ref S[310]))))));
}
if (J.Eq(id_65, (Val)("dune"))) { return J.M(J.Get(J.Get(G_66, N.dune, ref S[311]), N.dials, ref S[312]), N.map, ref S[313], J.F1((_34, d_96) => J.O(L9, J.Get(d_96, N.pos, ref S[314]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.dune, ref S[315]), N.dials, ref S[316]), J.Get(d_96, N.i, ref S[317]))))));
}
if (J.Eq(id_65, (Val)("moon"))) { return J.M(J.Get(J.Get(G_66, N.moon, ref S[318]), N.bridges, ref S[319]), N.map, ref S[320], J.F1((_35, b_97) => J.O(L9, J.Get(J.Get(b_97, N.beacon, ref S[321]), N.pos, ref S[322]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.moon, ref S[323]), N.beacons, ref S[324]), J.Get(b_97, N.k, ref S[325]))))));
}
if (J.Eq(id_65, (Val)("bloom"))) { return J.M(J.Get(J.Get(G_66, N.bloom, ref S[326]), N.mesas, ref S[327]), N.map, ref S[328], J.F1((_36, m_98) => J.O(L9, J.Get(m_98, N.c, ref S[329]), !!J.T(J.GetK(J.Get(J.Get(s_67, N.bloom, ref S[330]), N.flowers, ref S[331]), J.Get(m_98, N.k, ref S[332]))))));
}
return (J.T(ex_70) ? J.M(J.At(ex_70, 0d), N.map, ref S[333], J.F2((_37, f_99, i_100) => J.O(L9, J.Get(f_99, N.pos, ref S[334]), !!J.T(J.GetK(J.GetK(J.GetK(s_67, id_65), J.At(ex_70, 1d)), i_100))))) : J.A());
}
public static Val Atlas_26_next(Val self) { Val G_101 = default(Val);
Val I_103 = default(Val);
Val lv_104 = default(Val);
Val pl_105 = default(Val);
Val M_110 = default(Val);
G_101 = J.Get(self, N.G, ref S[335]);
Val s_102 = J.Get(G_101, N.state, ref S[336]);
I_103 = J.Get(self, N.ISLE, ref S[337]);
lv_104 = J.Get(G_101, N.level, ref S[338]);
pl_105 = J.Get(J.Get(G_101, N.player, ref S[339]), N.pos, ref S[340]);
Val W_106 = (J.T(out Val t30, J.Get(s_102, N.wonders, ref S[341])) ? t30 : (Val)J.O0());
{ Val q_113 = (J.NN(out Val t31, J.Get(G_101, N.lands, ref S[342])) ? J.M(t31, N.next, ref S[343], lv_104) : default(Val));
if (J.T(q_113)) { return q_113;
}
}
Val near_107(Val list_114) => (J.NN(out Val t32, J.At(J.M(J.M(list_114, N.filter, ref S[344], J.F1((_40, q_115) => (Val)(!J.T(J.Get(q_115, N.done, ref S[345]))))), N.sort, ref S[346], J.F2((_41, a_116, b_117) => (Val)((Lib.Hypot((J.Xn(J.Get(a_116, N.pos, ref S[347]), ref S[348]) - J.Xn(pl_105, ref S[349])), (J.Zn(J.Get(a_116, N.pos, ref S[350]), ref S[351]) - J.Zn(pl_105, ref S[352]))) - Lib.Hypot((J.Xn(J.Get(b_117, N.pos, ref S[353]), ref S[354]) - J.Xn(pl_105, ref S[355])), (J.Zn(J.Get(b_117, N.pos, ref S[356]), ref S[357]) - J.Zn(pl_105, ref S[358]))))))), 0d)) ? J.Get(t32, N.pos, ref S[359]) : default(Val));
Val isle_108(Val id_118, string how_119, Val at_120) { if (!J.Eq(lv_104, id_118)) { return J.O(L12, how_119, at_120, "go");
}
Val one_121 = J.GetK(J.Get(G_101, N.showpiece, ref S[360]), id_118);
if ((J.T(one_121) && !J.T(J.Get(J.GetK(J.Get(G_101, N.heartOf, ref S[361]), id_118), N.ready, ref S[362])))) { return (J.T(J.Get(one_121, N.taken, ref S[363])) ? J.O(L12, (J.T(out Val t33, J.Get(one_121, N.after, ref S[364])) ? t33 : (Val)("Jump")), Val.Null, id_118) : J.O(L12, J.GetK(TASK_20, id_118), J.Get(one_121, N.T, ref S[365]), id_118));
}
Val ls_122 = J.M(self, N.lamps, ref S[366], id_118);
double n_123 = J.Len(J.M(ls_122, N.filter, ref S[367], J.F1((_43, q_124) => J.Get(q_124, N.done, ref S[368]))));
if (((n_123 < 3d) && !J.T(J.Get(J.GetK(J.Get(G_101, N.heartOf, ref S[369]), id_118), N.ready, ref S[370])))) { return J.O(L12, string.Concat(J.S(J.GetK(TASK_20, id_118)), " &nbsp;", J.S(n_123), " / 3"), near_107(ls_122), id_118);
}
return J.O(L12, "Wake the heartstone", J.Get(J.GetK(J.Get(G_101, N.heartOf, ref S[371]), id_118), N.pos, ref S[372]), id_118);
}
Val ferry_109 = J.O(L13, J.X(J.Get(G_101, N.ferryStone, ref S[373]), ref S[374]), J.Z(J.Get(G_101, N.ferryStone, ref S[375]), ref S[376]));
M_110 = J.Get(G_101, N.missions, ref S[377]);
Val tail_111() { Val ids_125 = J.M(Lib.Object_keys(I_103), N.filter, ref S[378], J.F1((_45, id_129) => (J.NN(out Val t34, M_110) ? J.M(J.M(t34, N.rows, ref S[379], id_129), N.some, ref S[380], J.F1((_46, r_130) => (Val)(J.Lt(J.Get(r_130, N.n, ref S[383]), J.Get(r_130, N.of, ref S[384]))))) : default(Val))));
Val mi_126 = (J.T(J.M(ids_125, N.includes, ref S[385], lv_104)) ? lv_104 : J.At(ids_125, 0d));
if (J.T(mi_126)) { return J.O(L12, string.Concat("There are still jobs to do on ", J.S(J.Get(J.GetK(I_103, mi_126), N.name, ref S[386]))), Val.Null, mi_126);
}
Val gd_127 = J.M(J.Get(J.Get(G_101, N.guardians, ref S[387]), N.all, ref S[388]), N.find, ref S[389], J.F1((_47, g_131) => (Val)(!J.T(J.Get(g_131, N.dead, ref S[390])))));
if (J.T(gd_127)) { return J.O(L14, string.Concat(J.S(J.Add(J.M(J.At(J.Get(gd_127, N.name, ref S[391]), 0d), N.toUpperCase, ref S[392]), J.M(J.Get(gd_127, N.name, ref S[393]), N.slice, ref S[394], 1d))), " still waits on ", J.S(J.Get(J.GetK(I_103, J.Get(gd_127, N.isle, ref S[395])), N.name, ref S[396]))), (J.Eq(lv_104, J.Get(gd_127, N.isle, ref S[397])) ? J.Get(gd_127, N.home, ref S[398]) : Val.Null));
}
double left_128 = (J.Len(J.Get(J.Get(G_101, N.quests, ref S[399]), N.all, ref S[400])) - J.N(J.M(J.Get(G_101, N.quests, ref S[401]), N.count, ref S[402])));
if (J.T(left_128)) { return J.O(L14, string.Concat(J.S(left_128), " heart blossoms still sleep"), Val.Null);
}
return Val.Null;
}
if (!J.T(J.Len(J.Get(s_102, N.wisps, ref S[403])))) { return J.O(L14, "Say hello to the little light by Sable's cottage", J.Get(J.Get(J.Get(J.Get(G_101, N.wisps, ref S[404]), N.ember, ref S[405]), N.obj, ref S[406]), N.position, ref S[407]));
}
if (!J.T(J.Get(s_102, N.heart, ref S[408]))) { { Arr t35 = J.It(J.Get(WISP_ON_23, N.main, ref S[409])); for (int it35 = 0; it35 < t35.n; it35++) { Val k_132 = t35.a[it35];
{ if ((!J.T(J.M(J.Get(s_102, N.wisps, ref S[410]), N.includes, ref S[411], k_132)) && J.Eq(lv_104, (Val)("main")))) { return J.O(L14, "A Gale wisp is hiding on Emberfall's hill", J.Get(J.Get(J.GetK(J.Get(G_101, N.wisps, ref S[412]), k_132), N.obj, ref S[413]), N.position, ref S[414]));
}
} } }
return isle_108((Val)("main"), "Cross the bridge to Emberfall", J.Get(J.Get(J.Get(G_101, N.heartOf, ref S[415]), N.main, ref S[416]), N.pos, ref S[417]));
}
if (((J.N(J.M(J.Get(G_101, N.road, ref S[420]), N.waiting, ref S[421])) > 0d) && (J.T(J.M(J.A("home", "main", "wick"), N.includes, ref S[422], lv_104)) || !J.T(J.Get(s_102, N.lighthouse, ref S[423]))))) { return (J.Eq(lv_104, (Val)("home")) ? J.O(L14, "Put the piece in the lighthouse", J.Get(J.Get(G_101, N.road, ref S[424]), N.door, ref S[425])) : J.O(L14, "Take the piece of the sun home to Sable", J.Get(J.Get(G_101, N.keeper, ref S[426]), N.pos, ref S[427])));
}
if ((J.Eq(J.Get(J.Get(J.Get(G_101, N.road, ref S[428]), N.S, ref S[429]), N.lantern, ref S[430]), (Val)(1d)) && J.Eq(lv_104, (Val)("home")))) { return J.O(L14, "Hang Lark's lantern in the lighthouse", J.Get(J.Get(G_101, N.road, ref S[431]), N.door, ref S[432]));
}
if (!J.T(J.Get(s_102, N.lighthouse, ref S[433]))) { return J.O(L14, "Talk to Sable", J.Get(J.Get(G_101, N.keeper, ref S[434]), N.pos, ref S[435]));
}
if (((!J.T((J.NN(out Val t36, J.Get(s_102, N.wick, ref S[436])) ? J.Get(t36, N.night, ref S[437]) : default(Val))) && !J.T(J.Get(s_102, N.heart2, ref S[438]))) && !J.Eq(lv_104, (Val)("mist")))) { return J.O(L12, "Fly the balloon to Highwick", J.Get(J.Get(J.Get(J.Get(G_101, N.lands, ref S[439]), N.wick, ref S[440]), N.balloon, ref S[441]), N.pos, ref S[442]), "main");
}
if ((!J.T(J.M(J.Get(s_102, N.wisps, ref S[443]), N.includes, ref S[444], "tide")) && !J.T(J.M(J.Get(G_101, N.loss, ref S[445]), N.gone, ref S[446])))) { return (J.Eq(lv_104, (Val)("mist")) ? J.O(L14, "A Tide wisp is waiting on Mistmere", J.Get(J.Get(J.Get(J.Get(G_101, N.wisps, ref S[447]), N.tide, ref S[448]), N.obj, ref S[449]), N.position, ref S[450])) : J.O(L14, "Ride the ferry stone to Mistmere", ferry_109));
}
if (((J.Eq(lv_104, (Val)("gale")) && !J.T(J.M(J.Get(s_102, N.wisps, ref S[451]), N.includes, ref S[452], "terra"))) && !J.T(J.M(J.Get(G_101, N.loss, ref S[453]), N.gone, ref S[454])))) { return J.O(L14, "A Terra wisp is hiding on Galecrest", J.Get(J.Get(J.Get(J.Get(G_101, N.wisps, ref S[455]), N.terra, ref S[456]), N.obj, ref S[457]), N.position, ref S[458]));
}
{ Arr t37 = (kept1 ??= J.It(J.A("mist", "gale", "dusk"))); for (int it37 = 0; it37 < t37.n; it37++) { Val id_133 = t37.a[it37];
{ if (!J.T(J.GetK(s_102, J.Get(J.GetK(I_103, id_133), N.flag, ref S[459])))) { return isle_108(id_133, string.Concat("Ride the ferry stone to ", J.S(J.Get(J.GetK(I_103, id_133), N.name, ref S[460]))), ferry_109);
}
} } }
if (!J.T(J.Get(s_102, N.heart3, ref S[461]))) { return (J.Eq(lv_104, (Val)("hush")) ? J.O(L14, "Climb Hushpeak and face the Hush", J.Get(J.Get(G_101, N.heart3, ref S[462]), N.pos, ref S[463])) : J.O(L14, "Ride the ferry stone to Hushpeak", ferry_109));
}
if (J.T(J.Get(s_102, N.sunEnd, ref S[464]))) { return tail_111();
}
if (!J.T(J.Get(J.Get(J.Get(G_101, N.loss, ref S[465]), N.S, ref S[466]), N.done, ref S[467]))) { if (J.T(J.Get(J.Get(J.Get(G_101, N.loss, ref S[468]), N.S, ref S[469]), N.supper, ref S[470]))) { Val q_134 = (J.T(out Val t38, (Val)(J.Eq(lv_104, (Val)("fair")))) ? J.M(J.Get(J.Get(G_101, N.lands, ref S[471]), N.fair, ref S[472]), N.next, ref S[473]) : t38);
if (J.T(q_134)) { return q_134;
}
}
return J.M(J.Get(G_101, N.loss, ref S[474]), N.next, ref S[475]);
}
if (!J.T(J.Get(W_106, N.cinder, ref S[476]))) { Val st_135 = J.Get(J.Get(G_101, N.wonders, ref S[477]), N.stones, ref S[478]);
double n_136 = J.Len(J.M(st_135, N.filter, ref S[479], J.F1((_48, q_137) => J.Get(q_137, N.lit, ref S[480]))));
if ((n_136 < 5d)) { return J.O(L14, string.Concat("Duskmoor's star stones are dark &nbsp;", J.S(n_136), " / 5"), near_107(J.M(st_135, N.map, ref S[481], J.F1((_49, q_138) => J.O(L9, J.Get(q_138, N.pos, ref S[482]), J.Get(q_138, N.lit, ref S[483]))))));
}
return J.O(L14, "Look through the old telescope on Duskmoor", J.Get(J.Get(G_101, N.wonders, ref S[484]), N.door, ref S[485]));
}
Val sail_112(Val w_139) => J.O(L14, string.Concat("Sail the sky-ship to ", J.S(w_139)), (J.T(J.Get(J.Get(J.Get(G_101, N.voyage, ref S[486]), N.ship, ref S[487]), N.visible, ref S[488])) ? J.Get(J.Get(J.Get(G_101, N.voyage, ref S[489]), N.ship, ref S[490]), N.position, ref S[491]) : Val.Null));
{ Val q_140 = J.M(J.Get(G_101, N.cold, ref S[492]), N.next, ref S[493]);
if ((J.T(q_140) && (J.Eq(J.C(worldOfLevel_16, lv_104), (Val)("cinder")) || J.Eq(J.Get(q_140, N.lv, ref S[494]), lv_104)))) { return q_140;
}
}
if ((!J.Eq(J.C(worldOfLevel_16, lv_104), (Val)("cinder")) && !J.T(J.Get(s_102, N.heart6, ref S[495])))) { return sail_112((Val)("Cinderglass"));
}
if (!J.T(J.Get(s_102, N.heart6, ref S[496]))) { return isle_108((Val)("cinder"), "Return to the Cinderglass hub", J.Get(J.Get(J.Get(G_101, N.heartOf, ref S[497]), N.cinder, ref S[498]), N.pos, ref S[499]));
}
if ((J.T(J.M(M_world.SOLO_64, N.includes, ref S[500], lv_104)) && !J.T(J.GetK(s_102, J.Get(J.GetK(I_103, lv_104), N.flag, ref S[501]))))) { return isle_108(lv_104, "", Val.Null);
}
{ Arr t39 = (kept2 ??= J.It(J.A("rime", "clock", "tide"))); for (int it39 = 0; it39 < t39.n; it39++) { Val id_141 = t39.a[it39];
{ if (!J.T(J.GetK(s_102, J.Get(J.GetK(I_103, id_141), N.flag, ref S[502])))) { return sail_112(J.Get(J.GetK(I_103, id_141), N.name, ref S[503]));
}
} } }
{ Val q_142 = J.M(J.Get(G_101, N.story, ref S[504]), N.next, ref S[505]);
if (J.T(q_142)) { return q_142;
}
}
if (J.Eq(lv_104, (Val)("shell"))) { return J.M(J.Get(G_101, N.giant, ref S[506]), N.next, ref S[507]);
}
if (J.Eq(lv_104, (Val)("sun"))) { return (J.T((J.NN(out Val t40, J.Get(s_102, N.sun, ref S[508])) ? J.Get(t40, N.done, ref S[509]) : default(Val))) ? J.O(L14, "Give the light back", J.Get(J.Get(J.Get(G_101, N.sun, ref S[510]), N.heart, ref S[511]), N.pos, ref S[512])) : Val.Null);
}
{ Val q_143 = J.M(J.Get(G_101, N.road, ref S[513]), N.next, ref S[514]);
if ((J.T(q_143) && (J.N(J.Get(J.Get(J.Get(G_101, N.story, ref S[518]), N.S, ref S[519]), N.told, ref S[520])) < 3d))) { return J.O(L14, J.M(J.M(J.M(J.M((Val)(string.Concat("There's a piece of the sun on ", J.S(J.Get(q_143, N.name, ref S[521])))), N.replace, ref S[522], "on The", "in the"), N.replace, ref S[523], "on Morrow", "at Morrow"), N.replace, ref S[524], "on Hollin", "at Hollin"), N.replace, ref S[525], "on Highwick", "in Highwick"), Val.Null);
}
}
if (J.T(J.M(J.Get(G_101, N.story, ref S[526]), N.gateOpen, ref S[527]))) { return J.O(L14, "Sail into the sun", (J.T(J.Get(J.Get(J.Get(G_101, N.voyage, ref S[528]), N.ship, ref S[529]), N.visible, ref S[530])) ? J.Get(J.Get(J.Get(G_101, N.voyage, ref S[531]), N.ship, ref S[532]), N.position, ref S[533]) : Val.Null));
}
return tail_111();
}
public static Val Atlas_26_nearest(Val self, Val list_144) { Val p_145 = J.Get(J.Get(J.Get(self, N.G, ref S[534]), N.player, ref S[535]), N.pos, ref S[536]);
Val b_146 = Val.Null;
double bd_147 = 1000000000d;
{ Arr t41 = J.It((J.T(out Val t42, list_144) ? t42 : J.A())); for (int it41 = 0; it41 < t41.n; it41++) { Val q_148 = t41.a[it41];
{ Val a_149 = (J.T(out Val t43, J.Get(q_148, N.pos, ref S[537])) ? t43 : J.Get(q_148, N.p, ref S[538]));
if (!J.T(a_149)) { continue;
}
double d_150 = Lib.Hypot((J.Xn(a_149, ref S[539]) - J.Xn(p_145, ref S[540])), (J.Zn(a_149, ref S[541]) - J.Zn(p_145, ref S[542])));
if ((d_150 < bd_147)) { _ = (bd_147 = d_150);
_ = (b_146 = q_148);
}
} } }
return b_146;
}
public static Val Atlas_26_where(Val self, Val level_151, Val k_152) { Val G_153 = J.Get(self, N.G, ref S[543]);
Val M_154 = J.Get(G_153, N.missions, ref S[544]);
Val spot_155(Val q_158) => (J.T(q_158) ? (J.T(out Val t44, (J.T(out Val t45, J.Get(q_158, N.pos, ref S[545])) ? t45 : J.Get(q_158, N.p, ref S[546]))) ? t44 : Val.Null) : Val.Null);
Val isl_156(Val id_159) { Val i_160 = J.M(M_world.ISLANDS_128, N.find, ref S[547], J.F1((_55, q_161) => (Val)(J.Eq(J.Get(q_161, N.id, ref S[548]), id_159))));
return (J.T(i_160) ? J.O(L13, J.Get(i_160, N.cx, ref S[549]), J.Get(i_160, N.cz, ref S[550])) : Val.Null);
}
if (!J.T(k_152)) { return Val.Null;
}
if (J.T(J.M(k_152, N.startsWith, ref S[551], "wisp:"))) { return J.Get(J.Get(J.GetK(J.Get(G_153, N.wisps, ref S[552]), J.M(k_152, N.slice, ref S[553], 5d)), N.obj, ref S[554]), N.position, ref S[555]);
}
if (J.Eq(k_152, (Val)("go:wick"))) { return J.Get(J.Get(J.Get(J.Get(G_153, N.lands, ref S[556]), N.wick, ref S[557]), N.balloon, ref S[558]), N.pos, ref S[559]);
}
if (J.T(J.M(k_152, N.startsWith, ref S[560], "go:"))) { Val r_162 = J.M(M_world.ROADS_129, N.find, ref S[561], J.F1((_56, q_163) => (Val)(J.Eq(J.Get(q_163, N.to, ref S[562]), J.M(k_152, N.slice, ref S[563], 3d)))));
return (J.T(r_162) ? J.O(L13, J.Get(J.At(J.Get(r_162, N.islets, ref S[564]), 0d), N.cx, ref S[565]), J.Get(J.At(J.Get(r_162, N.islets, ref S[566]), 0d), N.cz, ref S[567])) : Val.Null);
}
if (J.T(J.M(k_152, N.startsWith, ref S[568], "folk-"))) { return spot_155(J.GetK(J.Get(J.Get(G_153, N.folk, ref S[569]), N.people, ref S[570]), J.M(k_152, N.slice, ref S[571], 5d)));
}
if (J.Eq(k_152, (Val)("blossoms"))) { return spot_155(J.M(self, N.nearest, ref S[572], J.M(J.Get(J.Get(G_153, N.quests, ref S[573]), N.all, ref S[574]), N.filter, ref S[575], J.F1((_57, q_164) => (Val)((J.Eq(J.Get(q_164, N.isle, ref S[576]), level_151) && !J.T(J.Get(q_164, N.taken, ref S[577]))))))));
}
if (J.Eq(k_152, (Val)("sparks"))) { return spot_155(J.M(self, N.nearest, ref S[578], J.M(J.Get(G_153, N.sparks, ref S[579]), N.filter, ref S[580], J.F1((_58, q_165) => (Val)((J.Eq(J.Get(q_165, N.isle, ref S[581]), level_151) && !J.T(J.Get(q_165, N.taken, ref S[582]))))))));
}
if (J.Eq(k_152, (Val)("chief"))) { return (J.T(out Val t48, J.GetK(J.Get(M_154, N.chiefAt, ref S[583]), level_151)) ? t48 : Val.Null);
}
if (J.Eq(k_152, (Val)("thief"))) { return (J.T(J.Get(M_154, N.thief, ref S[584])) ? J.Get(J.Get(M_154, N.thief, ref S[585]), N.pos, ref S[586]) : Val.Null);
}
if (J.Eq(k_152, (Val)("well"))) { return (J.T(out Val t49, (J.NN(out Val t50, J.Get(G_153, N.well, ref S[587])) ? J.Get(t50, N.entry, ref S[588]) : default(Val))) ? t49 : J.Get(J.Get(G_153, N.moon, ref S[589]), N.C, ref S[590]));
}
if (J.Eq(k_152, (Val)("ray"))) { return (J.T(out Val t51, J.Get(J.Get(G_153, N.ray, ref S[591]), N.pos, ref S[592])) ? t51 : Val.Null);
}
if (J.Eq(k_152, (Val)("lamps"))) { return (J.Eq(level_151, (Val)("sun")) ? J.Get(J.Get(J.Get(G_153, N.sun, ref S[593]), N.heart, ref S[594]), N.pos, ref S[595]) : spot_155(J.M(self, N.nearest, ref S[596], J.M(J.M(self, N.lamps, ref S[597], level_151), N.filter, ref S[598], J.F1((_59, q_166) => (Val)(!J.T(J.Get(q_166, N.done, ref S[599]))))))));
}
if ((J.Eq(k_152, (Val)("core")) || J.Eq(k_152, (Val)("give")))) { return J.Get(J.Get(J.Get(G_153, N.sun, ref S[600]), N.heart, ref S[601]), N.pos, ref S[602]);
}
if (J.Eq(level_151, (Val)("spire"))) { return isl_156((Val)("spire"));
}
if ((J.Eq(k_152, (Val)("heart")) || J.Eq(k_152, (Val)("page")))) { return (J.T(out Val t52, (J.NN(out Val t53, J.GetK(J.Get(G_153, N.heartOf, ref S[603]), level_151)) ? J.Get(t53, N.pos, ref S[604]) : default(Val))) ? t52 : Val.Null);
}
if ((J.Eq(k_152, (Val)("hush")) || (J.Eq(k_152, (Val)("climb")) && J.Eq(level_151, (Val)("hush"))))) { return J.Get(J.Get(G_153, N.heart3, ref S[605]), N.pos, ref S[606]);
}
if (J.Eq(k_152, (Val)("guard"))) { return (J.T(out Val t54, (J.NN(out Val t55, J.M(J.Get(J.Get(G_153, N.guardians, ref S[607]), N.all, ref S[608]), N.find, ref S[609], J.F1((_60, q_167) => (Val)(J.Eq(J.Get(q_167, N.isle, ref S[610]), level_151))))) ? J.Get(t55, N.home, ref S[611]) : default(Val))) ? t54 : Val.Null);
}
if (J.T(J.GetK(ISLET_22, k_152))) { return isl_156(J.GetK(ISLET_22, k_152));
}
Val L_157 = J.Get(G_153, N.lands, ref S[612]);
if (J.Eq(level_151, (Val)("wick"))) { Val w_168 = J.Get(L_157, N.wick, ref S[613]);
return (J.Eq(k_152, (Val)("pig")) ? J.Get(J.Get(w_168, N.pig, ref S[614]), N.pos, ref S[615]) : (J.Eq(k_152, (Val)("flour")) ? J.Get(J.At(J.Get(J.Get(w_168, N.balloon, ref S[616]), N.moor, ref S[617]), 2d), N.pos, ref S[618]) : (J.Eq(k_152, (Val)("seek")) ? J.Get(J.Get(J.Get(w_168, N.a, ref S[619]), N.fitch, ref S[620]), N.pos, ref S[621]) : (J.Eq(k_152, (Val)("derby")) ? J.Get(J.Get(J.Get(w_168, N.a, ref S[622]), N.gus, ref S[623]), N.pos, ref S[624]) : (J.Eq(k_152, (Val)("night")) ? J.Get(w_168, N.bellAt, ref S[625]) : spot_155(J.M(self, N.nearest, ref S[626], J.M(J.Get(w_168, N.homes, ref S[627]), N.filter, ref S[628], J.F1((_61, q_169) => (Val)(!J.T(J.Get(J.Get(q_169, N.lamp, ref S[629]), N.lit, ref S[630]))))))))))));
}
if (J.Eq(level_151, (Val)("reed"))) { Val w_170 = J.Get(L_157, N.reed, ref S[631]);
return (J.Eq(k_152, (Val)("boats")) ? spot_155(J.M(self, N.nearest, ref S[632], J.M(J.Get(w_170, N.lost, ref S[633]), N.filter, ref S[634], J.F1((_62, q_171) => (Val)(J.Eq(J.Get(q_171, N.state, ref S[635]), (Val)("adrift"))))))) : (J.Eq(k_152, (Val)("race")) ? J.Get(J.Get(J.Get(w_170, N.a, ref S[636]), N.cobb, ref S[637]), N.pos, ref S[638]) : (J.Eq(k_152, (Val)("eel")) ? J.Get(w_170, N.top, ref S[639]) : J.Get(w_170, N.wp, ref S[640]))));
}
if (J.Eq(level_151, (Val)("down"))) { Val w_172 = J.Get(L_157, N.down, ref S[641]);
return (J.Eq(k_152, (Val)("kites")) ? J.Get(J.At(J.Get(w_172, N.kites, ref S[642]), 0d), N.p, ref S[643]) : (J.Eq(k_152, (Val)("mole")) ? J.Get(J.Get(w_172, N.mo, ref S[644]), N.p, ref S[645]) : J.Get(J.Get(w_172, N.hare, ref S[646]), N.pos, ref S[647])));
}
if (J.Eq(level_151, (Val)("holl"))) { Val w_173 = default(Val);
w_173 = J.Get(L_157, N.holl, ref S[648]);
return (J.Eq(k_152, (Val)("juniper")) ? J.Get(w_173, N.wellAt, ref S[649]) : (J.Eq(k_152, (Val)("land")) ? J.Get(J.Get(w_173, N.lo, ref S[650]), N.p, ref S[651]) : (J.Eq(k_152, (Val)("privy")) ? J.Get(J.Get(w_173, N.pr, ref S[652]), N.p, ref S[653]) : spot_155(J.M(self, N.nearest, ref S[654], J.M(J.Get(w_173, N.houses, ref S[655]), N.filter, ref S[656], J.F1((_63, q_174) => (J.T(out Val t56, J.Get(q_174, N.i, ref S[657])) ? (Val)(!J.T(J.GetK(J.Get(J.Get(w_173, N.S, ref S[658]), N.home, ref S[659]), J.Get(q_174, N.i, ref S[660])))) : t56))))))));
}
if (J.Eq(level_151, (Val)("fair"))) { Val w_175 = J.Get(L_157, N.fair, ref S[661]);
return (J.Eq(k_152, (Val)("dip")) ? J.Get(w_175, N.stnAt, ref S[662]) : (J.Eq(k_152, (Val)("jelly")) ? J.Get(w_175, N.gp, ref S[663]) : (J.Eq(k_152, (Val)("strong")) ? J.Get(w_175, N.sp, ref S[664]) : J.Get(w_175, N.rp, ref S[665]))));
}
return Val.Null;
}
public static Val Atlas_26_clueKey(Val self, Val level_176, Val k_177) { if (!J.Eq(k_177, (Val)("blossoms"))) { return (Val)(((J.S(level_176) + ":") + J.S(k_177)));
}
Val b_178 = J.M(self, N.nearest, ref S[666], J.M(J.Get(J.Get(J.Get(self, N.G, ref S[667]), N.quests, ref S[668]), N.all, ref S[669]), N.filter, ref S[670], J.F1((_65, q_179) => (Val)((J.Eq(J.Get(q_179, N.isle, ref S[671]), level_176) && !J.T(J.Get(q_179, N.taken, ref S[672])))))));
return (Val)(((J.S(level_176) + ":b:") + J.S((J.T(b_178) ? J.Get(b_178, N.id, ref S[673]) : (Val)("")))));
}
public static Val Atlas_26_asked(Val self, Val level_180, Val k_181) { return (J.T(out Val t58, J.GetK((J.T(out Val t59, J.Get(J.Get(J.Get(self, N.G, ref S[674]), N.state, ref S[675]), N.clues, ref S[676])) ? t59 : (Val)J.O0()), J.M(self, N.clueKey, ref S[677], level_180, k_181))) ? t58 : (Val)(0d));
}
public static Val Atlas_26_ask(Val self, Val level_182, Val k_183) { Val c_184 = J.Set(J.Get(J.Get(self, N.G, ref S[683]), N.state, ref S[684]), N.clues, ref S[685], (J.T(out Val t61, J.Get(J.Get(J.Get(self, N.G, ref S[680]), N.state, ref S[681]), N.clues, ref S[682])) ? t61 : (Val)J.O0()));
Val n_185 = J.M(self, N.clueKey, ref S[686], level_182, k_183);
if ((J.N((J.T(out Val t63, J.GetK(c_184, n_185)) ? t63 : (Val)(0d))) >= 2d)) { return default(Val);
}
_ = J.SetK(c_184, n_185, J.Add((J.T(out Val t64, J.GetK(c_184, n_185)) ? t64 : (Val)(0d)), (Val)(1d)));
_ = M_audio.sfx_20((Val)(((J.N(J.GetK(c_184, n_185)) > 1d) ? "chime" : "talk")), default(Val));
_ = J.M(J.Get(self, N.G, ref S[687]), N.save, ref S[688]);
return default(Val);
}
public static Val Atlas_26_tasks(Val self) { Val G_186 = default(Val);
Val level_187 = default(Val);
G_186 = J.Get(self, N.G, ref S[689]);
level_187 = J.Get(G_186, N.level, ref S[690]);
Val g_188 = J.M(self, N.goals, ref S[691], level_187);
if (!J.T(g_188)) { return J.O(L15, "Tasks", J.A());
}
Val left_189 = J.M(self, N.order, ref S[692], level_187, J.M(J.Get(g_188, N.rows, ref S[693]), N.filter, ref S[694], J.F1((_69, r_190) => (Val)(J.Lt(J.Get(r_190, N.n, ref S[697]), J.Get(r_190, N.of, ref S[698]))))));
return J.O(L16, J.Get(g_188, N.title, ref S[699]), (J.Len(J.Get(g_188, N.rows, ref S[700])) - J.Len(left_189)), J.M(left_189, N.map, ref S[701], J.F1((_70, r_191) => J.O(L17, J.F0((_71) => (Val)(string.Concat(J.S(J.Get(r_191, N.t, ref S[702])), ((J.N(J.Get(r_191, N.of, ref S[704])) > 1d) ? string.Concat(new string[] { " &nbsp;<small>", J.S(J.Get(r_191, N.n, ref S[705])), " / ", J.S(J.Get(r_191, N.of, ref S[706])), "</small>" }) : "")))), true, J.F0((_72) => J.M(self, N.ask, ref S[707], level_187, J.Get(r_191, N.k, ref S[708]))), J.F0((_73) => { Val n_192 = J.M(self, N.asked, ref S[709], level_187, J.Get(r_191, N.k, ref S[710]));
Val c_193 = M_clues.clueFor_4(level_187, J.Get(r_191, N.k, ref S[711]), G_186, self);
Val at_194 = (J.T(out Val t65, (Val)((J.N(n_192) > 1d))) ? J.M(self, N.where, ref S[712], level_187, J.Get(r_191, N.k, ref S[713])) : t65);
return (Val)((((string.Concat("<div class=\"pg-h\">", J.S(J.Get(r_191, N.t, ref S[714])), "</div>") + (J.T(n_192) ? string.Concat(new string[] { "<div class=\"clue\"><b>", (J.T(J.M(J.Get(G_186, N.loss, ref S[715]), N.gone, ref S[716])) ? "Juniper" : "Sable"), "</b>", J.S(J.At(c_193, 0d)), "</div>" }) : "")) + ((J.N(n_192) > 1d) ? string.Concat("<div class=\"clue\">", J.S(J.At(c_193, 1d)), "</div>") : "")) + ((J.N(n_192) > 1d) ? (J.T(at_194) ? "<div class=\"pg-foot\">There's a circle on your map where you should look.</div>" : "") : string.Concat("<div class=\"clue-ask\"><span class=\"btn a\">A</span> ", (J.T(n_192) ? "Ask her to be a bit clearer" : string.Concat("Ask ", (J.T(J.M(J.Get(G_186, N.loss, ref S[717]), N.gone, ref S[718])) ? "Juniper" : "Sable"), " for a clue")), "</div>"))));
})))));
}
public static Val Atlas_26_order(Val self, Val level_195, Val rows_196) { Val p_197 = default(Val);
Val d_198 = default(Val);
Val main_199 = default(Val);
p_197 = J.Get(J.Get(J.Get(self, N.G, ref S[719]), N.player, ref S[720]), N.pos, ref S[721]);
d_198 = Lib.New_Map();
_ = J.M(rows_196, N.forEach, ref S[722], J.F2((_75, r_200, i_201) => { Val w_202 = J.M(self, N.where, ref S[723], level_195, J.Get(r_200, N.k, ref S[724]));
_ = J.M(d_198, N.set, ref S[725], r_200, ((J.T(w_202) ? Lib.Hypot((J.Xn(w_202, ref S[726]) - J.Xn(p_197, ref S[727])), (J.Zn(w_202, ref S[728]) - J.Zn(p_197, ref S[729]))) : 400d) + (J.N(i_201) * 0.01d)));
return default(Val);
}));
main_199 = J.M(rows_196, N.find, ref S[730], J.F1((_76, r_203) => J.M(MAIN_21, N.includes, ref S[731], J.Get(r_203, N.k, ref S[732]))));
return J.M(J.M(rows_196, N.slice, ref S[733]), N.sort, ref S[734], J.F2((_77, a_204, b_205) => (Val)((J.T(out double t66, ((J.Eq(b_205, main_199) ? 1d : 0d) - (J.Eq(a_204, main_199) ? 1d : 0d))) ? t66 : (J.N(J.M(d_198, N.get, ref S[735], a_204)) - J.N(J.M(d_198, N.get, ref S[736], b_205)))))));
}
public static Val Atlas_26_short(Val self, Val level_206, Val rows_207) { Val t_208 = default(Val);
Val by_210 = default(Val);
Val keep_211 = default(Val);
t_208 = J.Get(J.Get(self, N.G, ref S[737]), N.time, ref S[738]);
Val left_209 = J.M(self, N.order, ref S[739], level_206, J.M(rows_207, N.filter, ref S[740], J.F1((_79, r_212) => (Val)(J.Lt(J.Get(r_212, N.n, ref S[743]), J.Get(r_212, N.of, ref S[744]))))));
if (!J.Eq(J.Get(self, N.shownOn, ref S[745]), level_206)) { _ = J.Set(self, N.shownOn, ref S[746], level_206);
_ = J.Set(self, N.shown, ref S[747], J.A());
_ = J.Set(self, N.sortT, ref S[748], 0d);
}
by_210 = Lib.New_Map(J.M(rows_207, N.map, ref S[749], J.F1((_80, r_213) => J.A(J.Get(r_213, N.k, ref S[750]), r_213))));
keep_211 = J.M(J.Get(self, N.shown, ref S[751]), N.filter, ref S[752], J.F1((_81, q_214) => J.M(by_210, N.has, ref S[753], J.Get(q_214, N.k, ref S[754]))));
{ Arr t67 = J.It(keep_211); for (int it67 = 0; it67 < t67.n; it67++) { Val q_215 = t67.a[it67];
{ Val r_216 = J.M(by_210, N.get, ref S[755], J.Get(q_215, N.k, ref S[756]));
if (J.Ge(J.Get(r_216, N.n, ref S[759]), J.Get(r_216, N.of, ref S[760]))) { if (!J.T(J.Get(q_215, N.end, ref S[761]))) { _ = J.Set(q_215, N.end, ref S[762], J.Add(t_208, (Val)(4d)));
}
} else { _ = J.Set(q_215, N.end, ref S[763], 0d);
}
} } }
_ = (keep_211 = J.M(keep_211, N.filter, ref S[764], J.F1((_82, q_217) => (Val)((!J.T(J.Get(q_217, N.end, ref S[765])) || J.Lt(t_208, J.Get(q_217, N.end, ref S[767])))))));
if (J.Ge(t_208, J.Get(self, N.sortT, ref S[769]))) { Val want_218 = default(Val);
_ = J.Set(self, N.sortT, ref S[770], J.Add(t_208, (Val)(12d)));
want_218 = J.M(J.M(left_209, N.slice, ref S[771], 0d, 3d), N.map, ref S[772], J.F1((_83, r_219) => J.Get(r_219, N.k, ref S[773])));
_ = (keep_211 = J.M(keep_211, N.filter, ref S[774], J.F1((_84, q_220) => (J.T(out Val t69, J.Get(q_220, N.end, ref S[775])) ? t69 : J.M(want_218, N.includes, ref S[776], J.Get(q_220, N.k, ref S[777]))))));
}
{ Arr t70 = J.It(left_209); for (int it70 = 0; it70 < t70.n; it70++) { Val r_221 = t70.a[it70];
{ if ((J.Len(keep_211) >= 3d)) { break;
}
if (!J.T(J.M(keep_211, N.some, ref S[778], J.F1((_85, q_222) => (Val)(J.Eq(J.Get(q_222, N.k, ref S[779]), J.Get(r_221, N.k, ref S[780]))))))) { _ = J.M(keep_211, N.push, ref S[781], J.O(L18, J.Get(r_221, N.k, ref S[782]), 0d));
}
} } }
_ = J.Set(self, N.shown, ref S[783], keep_211);
return J.O(L19, J.M(keep_211, N.map, ref S[784], J.F1((_86, q_223) => J.M(by_210, N.get, ref S[785], J.Get(q_223, N.k, ref S[786])))), J.Len(J.M(left_209, N.filter, ref S[787], J.F1((_87, r_224) => (Val)(!J.T(J.M(keep_211, N.some, ref S[788], J.F1((_88, q_225) => (Val)(J.Eq(J.Get(q_225, N.k, ref S[789]), J.Get(r_224, N.k, ref S[790])))))))))));
}
public static Val Atlas_26_near(Val self, Val p_226) { Val q_227 = M_world.surfaceAt_137(J.X(p_226, ref S[791]), J.Z(p_226, ref S[792]));
return (J.T(q_227) ? M_world.LEVEL_OF_132(J.Get(q_227, N.id, ref S[793])) : Val.Null);
}
public static Val Atlas_26_lampsDone(Val self, Val id_228) { Val s_229 = J.Get(J.Get(self, N.G, ref S[794]), N.state, ref S[795]);
if (J.T((J.NN(out Val t71, J.GetK(J.Get(self, N.ISLE, ref S[796]), id_228)) ? J.Get(t71, N.lampKey, ref S[797]) : default(Val)))) { return sum_25(J.GetK(s_229, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[798]), id_228), N.lampKey, ref S[799])));
}
if (J.Eq(id_228, (Val)("cinder"))) { return sum_25((J.NN(out Val t72, J.Get(s_229, N.cinder, ref S[800])) ? J.Get(t72, N.vents, ref S[801]) : default(Val)));
}
if (J.In(id_228, J.O(L10, 1d, 1d, 1d))) { return sum_25((J.NN(out Val t73, J.Get(s_229, N.cisles, ref S[802])) ? J.GetK(t73, J.GetK(J.O(L10, "forge", "bells", "nests"), id_228)) : default(Val)));
}
return sum_25((J.NN(out Val t74, J.GetK(s_229, id_228)) ? J.GetK(t74, J.GetK(J.O(L20, "fires", "clocks", "shrines", "flowers", "beacons", "dials", "rods", "lamps", "lamps", "lamps", "lamps", "lamps", "gongs", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps"), id_228)) : default(Val)));
}
public static Val Atlas_26_rowsHtml(Val self, Val g_230) { return J.M(J.M(J.Get(g_230, N.rows, ref S[803]), N.map, ref S[804], J.F1((_92, r_231) => { bool done_232 = J.Ge(J.Get(r_231, N.n, ref S[807]), J.Get(r_231, N.of, ref S[808]));
return (Val)(string.Concat(new string[] { "<div class=\"tk-row", (done_232 ? " done" : ""), "\"><i>", (done_232 ? "&#10003;" : ""), "</i><b>", J.S(J.Get(r_231, N.t, ref S[809])), "</b>", ((J.N(J.Get(r_231, N.of, ref S[811])) > 1d) ? string.Concat(new string[] { "<span>", J.S(J.Get(r_231, N.n, ref S[812])), " / ", J.S(J.Get(r_231, N.of, ref S[813])), "</span>" }) : ""), "</div>" }));
})), N.join, ref S[814], "");
}
public static Val Atlas_26_update(Val self, Val dt_233, Val show_234) { Val was_243 = default(Val);
Val G_235 = J.Get(self, N.G, ref S[815]);
Val on_236 = (J.T(out Val t75, (J.T(out Val t76, show_234) ? (Val)(!J.Eq((J.NN(out Val t77, J.Get(J.Get(G_235, N.state, ref S[816]), N.opt, ref S[817])) ? J.Get(t77, N.track, ref S[818]) : default(Val)), (Val)(0d))) : t76)) ? (Val)(!J.T(J.Get(self, N.open, ref S[819]))) : t75);
_ = J.M(J.Get(J.Get(self, N.tk, ref S[820]), N.classList, ref S[821]), N.toggle, ref S[822], "hidden", !J.T(on_236));
if (!J.T(on_236)) { return default(Val);
}
if ((J.Set(self, N.t, ref S[826], (J.N(J.Get(self, N.t, ref S[825])) - J.N(dt_233))) > 0d)) { return default(Val);
}
_ = J.Set(self, N.t, ref S[827], 0.25d);
Val g_237 = J.M(self, N.goals, ref S[828], J.Get(G_235, N.level, ref S[829]));
if (!J.T(g_237)) { return default(Val);
}
Val nx_238 = J.M(self, N.next, ref S[830]);
Val nt_239 = ((J.T(nx_238) && !J.Eq(J.Get(nx_238, N.lv, ref S[831]), J.Get(G_235, N.level, ref S[832]))) ? J.Get(nx_238, N.t, ref S[833]) : (Val)(""));
Val sh_240 = J.M(self, N.@short, ref S[834], J.Get(G_235, N.level, ref S[835]), J.Get(g_237, N.rows, ref S[836]));
double more_241 = J.Gn(sh_240, N.more, ref S[837]);
_ = J.Set(g_237, N.rows, ref S[839], J.Get(sh_240, N.rows, ref S[838]));
Val key_242 = J.Add(J.Get(g_237, N.title, ref S[840]), Lib.JSON_stringify(J.Get(g_237, N.rows, ref S[841])));
if (((J.Eq(key_242, J.Get(self, N.lastKey, ref S[842])) && J.Eq(nt_239, J.Get(self, N.lastNext, ref S[843]))) && (more_241 == J.Gn(self, N.lastMore, ref S[844])))) { return default(Val);
}
_ = J.Set(self, N.lastNext, ref S[845], nt_239);
_ = J.Set(self, N.lastMore, ref S[846], more_241);
was_243 = ((J.T(J.Get(self, N.lastKey, ref S[847])) && J.T(J.M(J.Get(self, N.lastKey, ref S[848]), N.startsWith, ref S[849], J.Get(g_237, N.title, ref S[850])))) ? Lib.JSON_parse(J.M(J.Get(self, N.lastKey, ref S[851]), N.slice, ref S[852], J.Len(J.Get(g_237, N.title, ref S[853])))) : Val.Null);
_ = J.Set(self, N.lastKey, ref S[854], key_242);
_ = J.Set(J.Get(self, N.tk, ref S[858]), N.innerHTML, ref S[859], (((string.Concat("<div class=\"tk-title\">", J.S(J.Get(g_237, N.title, ref S[856])), "</div>") + J.S(J.M(self, N.rowsHtml, ref S[857], g_237))) + (J.T(more_241) ? string.Concat("<div class=\"tk-more\">and ", J.S(more_241), " more</div>") : "")) + (J.T(nt_239) ? string.Concat("<div class=\"tk-next\"><span>Next</span>", J.S(nt_239), "</div>") : "")));
if (J.T(was_243)) { _ = J.M(J.Get(g_237, N.rows, ref S[860]), N.forEach, ref S[861], J.F2((_94, r_244, i_245) => { Val o_246 = J.M(was_243, N.find, ref S[862], J.F1((_95, q_247) => (Val)(J.Eq(J.Get(q_247, N.k, ref S[863]), J.Get(r_244, N.k, ref S[864])))));
if ((J.T(o_246) && J.Gt(J.Get(r_244, N.n, ref S[867]), J.Get(o_246, N.n, ref S[868])))) { if (J.NN(out Val t79, J.GetK(J.Get(J.Get(self, N.tk, ref S[869]), N.children, ref S[870]), J.Add(i_245, (Val)(1d))))) { _ = J.M(J.Get(t79, N.classList, ref S[871]), N.add, ref S[872], "pop"); }
}
return default(Val);
}));
}
return default(Val);
}
public static Val Atlas_26_worldsKnown(Val self) { Val w_248 = default(Val);
w_248 = (J.T(out Val t80, J.Get(J.Get(J.Get(self, N.G, ref S[873]), N.state, ref S[874]), N.wonders, ref S[875])) ? t80 : (Val)J.O0());
return J.M(WORLD_IDS_15, N.filter, ref S[876], J.F1((_97, id_249) => (J.T(out Val t81, (J.T(out Val t82, (Val)(J.Eq(id_249, (Val)("wisp")))) ? t82 : J.GetK(w_248, id_249))) ? t81 : (J.T(out Val t83, (Val)(J.Eq(id_249, (Val)("sun")))) ? J.Get(J.Get(J.Get(self, N.G, ref S[877]), N.state, ref S[878]), N.sunOpen, ref S[879]) : t83))));
}
public static Val Atlas_26_show(Val self) { _ = J.Set(self, N.open, ref S[880], true);
_ = J.Set(self, N.world, ref S[883], J.C(worldOfLevel_16, J.Get(J.Get(self, N.G, ref S[881]), N.level, ref S[882])));
_ = J.M(J.Get(J.Get(self, N.ov, ref S[884]), N.classList, ref S[885]), N.remove, ref S[886], "hidden");
_ = M_audio.sfx_20((Val)("ui"), default(Val));
_ = J.M(self, N.draw, ref S[887], 0d);
return default(Val);
}
public static Val Atlas_26_hide(Val self) { _ = J.Set(self, N.open, ref S[888], false);
_ = J.M(J.Get(J.Get(self, N.ov, ref S[889]), N.classList, ref S[890]), N.add, ref S[891], "hidden");
return default(Val);
}
public static Val Atlas_26_tick(Val self, Val dt_250, Val input_251) { if ((((J.T(J.Get(J.Get(input_251, N.pressed, ref S[892]), N.map, ref S[893])) || J.T(J.Get(J.Get(input_251, N.pressed, ref S[894]), N.back, ref S[895]))) || J.T(J.Get(J.Get(input_251, N.pressed, ref S[896]), N.pause, ref S[897]))) || J.T(J.Get(J.Get(input_251, N.pressed, ref S[898]), N.confirm, ref S[899])))) { _ = J.M(self, N.hide, ref S[900]);
_ = M_audio.sfx_20((Val)("ui"), default(Val));
return default(Val);
}
Val ws_252 = J.M(self, N.worldsKnown, ref S[901]);
if (((J.Len(ws_252) > 1d) && (J.T(J.Get(J.Get(input_251, N.pressed, ref S[902]), N.swap1, ref S[903])) || J.T(J.Get(J.Get(input_251, N.pressed, ref S[904]), N.swap2, ref S[905]))))) { double i_253 = J.N(J.M(ws_252, N.indexOf, ref S[906], J.Get(self, N.world, ref S[907])));
_ = J.Set(self, N.world, ref S[910], J.At(ws_252, ((i_253 + (J.T(J.Get(J.Get(input_251, N.pressed, ref S[908]), N.swap2, ref S[909])) ? 1d : (J.Len(ws_252) - 1d))) % J.Len(ws_252))));
_ = J.Set(self, N.side, ref S[911], Val.Null);
_ = M_audio.sfx_20((Val)("ui"), default(Val));
}
_ = J.M(self, N.draw, ref S[912], dt_250);
return default(Val);
}
public static Val Atlas_26_land(Val self, Val world_254) { if (J.T(J.GetK(J.Get(self, N.lands, ref S[913]), world_254))) { return J.GetK(J.Get(self, N.lands, ref S[914]), world_254);
}
Val isl_255 = J.M(M_world.ISLANDS_128, N.filter, ref S[915], J.F1((_102, i_269) => (Val)(J.Eq(J.C(worldOfLevel_16, M_world.LEVEL_OF_132(J.Get(i_269, N.id, ref S[916]))), world_254))));
double x0_256 = 1000000000d;
double x1_257 = (-1000000000d);
double z0_258 = 1000000000d;
double z1_259 = (-1000000000d);
{ Arr t84 = J.It(isl_255); for (int it84 = 0; it84 < t84.n; it84++) { Val i_270 = t84.a[it84];
{ double r_271 = ((J.N(J.Get(i_270, N.R, ref S[917])) * J.N((J.T(out Val t85, J.Get(i_270, N.S, ref S[918])) ? t85 : (Val)(1d)))) * 1.15d);
_ = (x0_256 = Lib.Min(x0_256, (J.Gn(i_270, N.cx, ref S[919]) - r_271)));
_ = (x1_257 = Lib.Max(x1_257, (J.Gn(i_270, N.cx, ref S[920]) + r_271)));
_ = (z0_258 = Lib.Min(z0_258, (J.Gn(i_270, N.cz, ref S[921]) - r_271)));
_ = (z1_259 = Lib.Max(z1_259, (J.Gn(i_270, N.cz, ref S[922]) + r_271)));
} } }
double pad_260 = (Lib.Max((x1_257 - x0_256), (z1_259 - z0_258)) * 0.06d);
_ = (x0_256 = (x0_256 - pad_260));
_ = (x1_257 += pad_260);
_ = (z0_258 = (z0_258 - pad_260));
_ = (z1_259 += pad_260);
double cell_261 = (Lib.Max((x1_257 - x0_256), (z1_259 - z0_258)) / 300d);
double W_262 = Math.Ceiling(((x1_257 - x0_256) / cell_261));
double H_263 = Math.Ceiling(((z1_259 - z0_258) / cell_261));
Val ys_264 = J.M(Lib.New_Float32Array((W_262 * H_263)), N.fill, ref S[923], double.NaN);
Val lv_265 = Lib.New_Array((W_262 * H_263));
double ymin_266 = 1000000000d;
double ymax_267 = (-1000000000d);
{ double j_272 = 0d;
for (; (j_272 < H_263); j_272++) { { { double i_273 = 0d;
for (; (i_273 < W_262); i_273++) { { Val q_274 = M_world.surfaceAt_137((Val)((x0_256 + ((i_273 + 0.5d) * cell_261))), (Val)((z0_258 + ((j_272 + 0.5d) * cell_261))));
if (!J.T(q_274)) { continue;
}
double k_275 = ((j_272 * W_262) + i_273);
_ = J.SetK(ys_264, k_275, J.Y(q_274, ref S[924]));
_ = J.SetK(lv_265, k_275, M_world.LEVEL_OF_132(J.Get(q_274, N.id, ref S[925])));
_ = (ymin_266 = Lib.Min(ymin_266, J.Yn(q_274, ref S[926])));
_ = (ymax_267 = Lib.Max(ymax_267, J.Yn(q_274, ref S[927])));
} } }
} } }
Val c_268 = J.M(Lib.g_document, N.createElement, ref S[928], "canvas");
_ = J.Set(c_268, N.width, ref S[929], W_262);
_ = J.Set(c_268, N.height, ref S[930], H_263);
return J.SetK(J.Get(self, N.lands, ref S[932]), world_254, J.O(L21, x0_256, z0_258, x1_257, z1_259, cell_261, W_262, H_263, ys_264, lv_265, ymin_266, ymax_267, c_268, "", isl_255));
}
public static Val Atlas_26_paintLand(Val self, Val L_276) { Val s_277 = default(Val);
s_277 = J.Get(J.Get(self, N.G, ref S[933]), N.state, ref S[934]);
string key_278 = ((((((J.S(J.M(J.M(Lib.Object_keys(J.Get(self, N.ISLE, ref S[935])), N.map, ref S[936], J.F1((_104, id_283) => (Val)((J.T(J.GetK(s_277, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[937]), id_283), N.flag, ref S[938]))) ? 1d : 0d)))), N.join, ref S[939], "")) + (J.T(J.Get(s_277, N.heart3, ref S[940])) ? "d" : "")) + (J.T((J.NN(out Val t87, J.Get(s_277, N.wick, ref S[941])) ? J.Get(t87, N.open, ref S[942]) : default(Val))) ? "w" : "")) + (J.T((J.NN(out Val t88, J.Get(s_277, N.reed, ref S[943])) ? J.Get(t88, N.open, ref S[944]) : default(Val))) ? "r" : "")) + (J.T((J.NN(out Val t89, J.Get(s_277, N.down, ref S[945])) ? J.Get(t89, N.open, ref S[946]) : default(Val))) ? "o" : "")) + (J.T((J.NN(out Val t90, J.Get(s_277, N.holl, ref S[947])) ? J.Get(t90, N.open, ref S[948]) : default(Val))) ? "h" : "")) + (J.T(J.Get(s_277, N.fair, ref S[949])) ? "f" : ""));
if (J.Eq(J.Get(L_276, N.key, ref S[950]), (Val)(key_278))) { return default(Val);
}
_ = J.Set(L_276, N.key, ref S[951], key_278);
Val ctx_279 = J.M(J.Get(L_276, N.c, ref S[952]), N.getContext, ref S[953], "2d");
Val img_280 = J.M(ctx_279, N.createImageData, ref S[954], J.Get(L_276, N.W, ref S[955]), J.Get(L_276, N.H, ref S[956]));
Val d_281 = J.Get(img_280, N.data, ref S[957]);
double span_282 = Lib.Max(1d, (J.Gn(L_276, N.ymax, ref S[958]) - J.Gn(L_276, N.ymin, ref S[959])));
{ double k_284 = 0d;
for (; (k_284 < (J.N(J.Get(L_276, N.W, ref S[962])) * J.N(J.Get(L_276, N.H, ref S[963])))); k_284++) { { double shade_290 = default(double);
double gy_291 = default(double);
double m_292 = default(double);
Val y_285 = J.At(J.Get(L_276, N.ys, ref S[964]), k_284);
if (!J.Eq(y_285, y_285)) { continue;
}
Val l_286 = (J.T(out Val t91, J.At(J.Get(L_276, N.lv, ref S[965]), k_284)) ? t91 : (Val)("home"));
Val road_287 = J.M(l_286, N.startsWith, ref S[966], "road-");
Val awake_288 = (J.T(out Val t92, (J.T(out Val t93, (J.T(out Val t94, (J.T(out Val t95, (J.T(out Val t96, road_287) ? t96 : (J.T(out Val t97, J.Get(s_277, N.heart3, ref S[967])) ? (Val)(J.Eq(J.C(worldOfLevel_16, l_286), (Val)("wisp"))) : t97))) ? t95 : J.GetK(s_277, (J.NN(out Val t98, J.GetK(J.Get(self, N.ISLE, ref S[968]), (J.Eq(l_286, (Val)("keep")) ? (Val)("home") : l_286))) ? J.Get(t98, N.flag, ref S[969]) : default(Val))))) ? t94 : (Val)(J.Eq(l_286, (Val)("home"))))) ? t93 : (J.NN(out Val t99, J.GetK(s_277, l_286)) ? J.Get(t99, N.open, ref S[970]) : default(Val)))) ? t92 : (Val)(J.Eq(l_286, (Val)("fair"))));
Val t_289 = ((J.Eq(l_286, (Val)("reed")) && (J.N(y_285) > (-0.2d))) ? J.Get(TINT_17, N.home, ref S[971]) : (J.T(out Val t100, J.GetK(TINT_17, l_286)) ? t100 : (J.T(road_287) ? ROAD_TINT_18 : J.Get(TINT_17, N.home, ref S[972]))));
shade_290 = (0.62d + ((0.5d * (J.N(y_285) - J.Gn(L_276, N.ymin, ref S[973]))) / span_282));
gy_291 = (((0.3d * J.N(J.At(t_289, 0d))) + (0.55d * J.N(J.At(t_289, 1d)))) + (0.15d * J.N(J.At(t_289, 2d))));
m_292 = (J.T(awake_288) ? 1d : 0.12d);
double c_293(Val v_294) => Lib.Min(255d, (((gy_291 * 0.8d) + ((J.N(v_294) - (gy_291 * 0.8d)) * m_292)) * shade_290));
_ = J.SetK(d_281, (k_284 * 4d), c_293(J.At(t_289, 0d)));
_ = J.SetK(d_281, ((k_284 * 4d) + 1d), c_293(J.At(t_289, 1d)));
_ = J.SetK(d_281, ((k_284 * 4d) + 2d), c_293(J.At(t_289, 2d)));
_ = J.SetK(d_281, ((k_284 * 4d) + 3d), 255d);
} } }
_ = J.M(ctx_279, N.putImageData, ref S[974], img_280, 0d, 0d);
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
Val G_296 = J.Get(self, N.G, ref S[975]);
s_297 = J.Get(G_296, N.state, ref S[976]);
I_298 = J.Get(self, N.ISLE, ref S[977]);
Val cv_299 = J.Get(self, N.cv, ref S[978]);
double dpr_300 = Lib.Min(2d, J.N((J.T(out Val t101, J.Get(Lib.g_window, N.devicePixelRatio, ref S[979])) ? t101 : (Val)(1d))));
double cw_301 = (J.N(J.Get(cv_299, N.clientWidth, ref S[980])) * dpr_300);
double ch_302 = (J.N(J.Get(cv_299, N.clientHeight, ref S[981])) * dpr_300);
if (!J.T(cw_301)) { return default(Val);
}
if ((!J.Eq(J.Get(cv_299, N.width, ref S[982]), (Val)(cw_301)) || !J.Eq(J.Get(cv_299, N.height, ref S[983]), (Val)(ch_302)))) { _ = J.Set(cv_299, N.width, ref S[984], cw_301);
_ = J.Set(cv_299, N.height, ref S[985], ch_302);
}
L_303 = J.M(self, N.land, ref S[986], J.Get(self, N.world, ref S[987]));
_ = J.M(self, N.paintLand, ref S[988], L_303);
_ = J.Set(self, N.t, ref S[990], J.Add(J.Get(self, N.t, ref S[989]), (J.T(out Val t102, dt_295) ? t102 : (Val)(0d))));
ctx_304 = J.M(cv_299, N.getContext, ref S[991], "2d");
sc_305 = Lib.Min((cw_301 / (J.Gn(L_303, N.x1, ref S[992]) - J.Gn(L_303, N.x0, ref S[993]))), (ch_302 / (J.Gn(L_303, N.z1, ref S[994]) - J.Gn(L_303, N.z0, ref S[995]))));
ox_306 = ((cw_301 - ((J.Gn(L_303, N.x1, ref S[996]) - J.Gn(L_303, N.x0, ref S[997])) * sc_305)) / 2d);
oz_307 = ((ch_302 - ((J.Gn(L_303, N.z1, ref S[998]) - J.Gn(L_303, N.z0, ref S[999])) * sc_305)) / 2d);
double X_308(double x_315) => (ox_306 + ((x_315 - J.Gn(L_303, N.x0, ref S[1000])) * sc_305));
double Z_309(double z_316) => (oz_307 + ((z_316 - J.Gn(L_303, N.z0, ref S[1001])) * sc_305));
double u_310 = (ch_302 / 100d);
double pulse_311 = (0.5d + (0.5d * Lib.Sin((J.N(J.Get(self, N.t, ref S[1002])) * 4d))));
_ = J.M(ctx_304, N.clearRect, ref S[1003], 0d, 0d, cw_301, ch_302);
_ = J.M(ctx_304, N.save, ref S[1004]);
_ = J.M(ctx_304, N.setLineDash, ref S[1005], J.A((u_310 * 0.6d), (u_310 * 1.1d)));
_ = J.Set(ctx_304, N.lineWidth, ref S[1006], (u_310 * 0.35d));
_ = J.Set(ctx_304, N.lineCap, ref S[1007], "round");
{ Arr t103 = J.It(M_world.ROADS_129); for (int it103 = 0; it103 < t103.n; it103++) { Val r_317 = t103.a[it103];
{ if (!J.Eq(J.C(worldOfLevel_16, J.Get(r_317, N.to, ref S[1008])), J.Get(self, N.world, ref S[1009]))) { continue;
}
Val A_318 = J.M(M_world.ISLANDS_128, N.find, ref S[1010], J.F1((_109, i_321) => (Val)(J.Eq(J.Get(i_321, N.id, ref S[1011]), J.Get(r_317, N.from, ref S[1012])))));
Val D_319 = J.M(M_world.ISLANDS_128, N.find, ref S[1013], J.F1((_110, i_322) => (Val)(J.Eq(J.Get(i_322, N.id, ref S[1014]), J.Get(r_317, N.to, ref S[1015])))));
Val pts_320 = (Val)J.A0().Add(A_318).AddAll(J.Get(r_317, N.islets, ref S[1016])).Add(D_319);
_ = J.Set(ctx_304, N.strokeStyle, ref S[1018], (J.T((J.NN(out Val t104, J.Get(G_296, N.roadOpen, ref S[1017])) ? J.CS(t104, G_296, r_317) : default(Val))) ? "rgba(255,214,140,.85)" : "rgba(200,210,230,.3)"));
_ = J.M(ctx_304, N.beginPath, ref S[1019]);
_ = J.M(pts_320, N.forEach, ref S[1020], J.F2((_111, p_323, i_324) => (J.T(i_324) ? J.M(ctx_304, N.lineTo, ref S[1021], X_308(J.Gn(p_323, N.cx, ref S[1022])), Z_309(J.Gn(p_323, N.cz, ref S[1023]))) : J.M(ctx_304, N.moveTo, ref S[1024], X_308(J.Gn(p_323, N.cx, ref S[1025])), Z_309(J.Gn(p_323, N.cz, ref S[1026]))))));
_ = J.M(ctx_304, N.stroke, ref S[1027]);
} } }
_ = J.M(ctx_304, N.restore, ref S[1028]);
_ = J.M(ctx_304, N.save, ref S[1029]);
_ = J.Set(ctx_304, N.shadowColor, ref S[1030], "rgba(0,0,0,.7)");
_ = J.Set(ctx_304, N.shadowBlur, ref S[1031], (u_310 * 1.6d));
_ = J.Set(ctx_304, N.shadowOffsetY, ref S[1032], (u_310 * 0.5d));
_ = J.Set(ctx_304, N.imageSmoothingEnabled, ref S[1033], true);
_ = J.M(ctx_304, N.drawImage, ref S[1034], J.Get(L_303, N.c, ref S[1035]), X_308(J.Gn(L_303, N.x0, ref S[1036])), Z_309(J.Gn(L_303, N.z0, ref S[1037])), ((J.N(J.Get(L_303, N.W, ref S[1038])) * J.N(J.Get(L_303, N.cell, ref S[1039]))) * sc_305), ((J.N(J.Get(L_303, N.H, ref S[1040])) * J.N(J.Get(L_303, N.cell, ref S[1041]))) * sc_305));
_ = J.M(ctx_304, N.restore, ref S[1042]);
mk_312 = J.A();
Val add_313(Val p_325, string kind_326, Val done_327, Val col_328) => (J.T(out Val t105, p_325) ? J.M(mk_312, N.push, ref S[1043], J.O(L22, J.X(p_325, ref S[1044]), J.Z(p_325, ref S[1045]), kind_326, done_327, col_328)) : t105);
{ Arr t106 = J.Walk(J.Get(G_296, N.showpiece, ref S[1046])); for (int it106 = 0; it106 < t106.n; it106++) { string id_329 = J.S(t106.a[it106]);
{ _ = add_313(J.Get(J.GetK(J.Get(G_296, N.showpiece, ref S[1047]), id_329), N.T, ref S[1048]), "lamp", J.Get(J.GetK(J.Get(G_296, N.showpiece, ref S[1049]), id_329), N.taken, ref S[1050]), default(Val));
} } }
{ Arr t107 = J.Walk(J.Get(G_296, N.lampsOf, ref S[1051])); for (int it107 = 0; it107 < t107.n; it107++) { string id_330 = J.S(t107.a[it107]);
{ _ = J.M(J.GetK(J.Get(G_296, N.lampsOf, ref S[1052]), id_330), N.forEach, ref S[1053], J.F2((_113, b_331, i_332) => add_313(J.Get(b_331, N.pos, ref S[1054]), "lamp", (Val)(!!J.T(J.GetK(J.GetK(s_297, J.Get(J.GetK(I_298, id_330), N.lampKey, ref S[1055])), i_332))), default(Val))));
} } }
_ = J.M(J.Get(J.Get(G_296, N.cinder, ref S[1056]), N.vents, ref S[1057]), N.forEach, ref S[1058], J.F2((_114, v_333, i_334) => add_313(J.Get(v_333, N.pos, ref S[1059]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.cinder, ref S[1060]), N.vents, ref S[1061]), i_334))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.cisles, ref S[1062]), N.forges, ref S[1063]), N.forEach, ref S[1064], J.F2((_115, f_335, i_336) => add_313(J.Get(f_335, N.pos, ref S[1065]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.cisles, ref S[1066]), N.forge, ref S[1067]), i_336))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.cisles, ref S[1068]), N.bells, ref S[1069]), N.forEach, ref S[1070], J.F2((_116, b_337, i_338) => add_313(J.Get(b_337, N.pos, ref S[1071]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.cisles, ref S[1072]), N.bells, ref S[1073]), i_338))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.cisles, ref S[1074]), N.nests, ref S[1075]), N.forEach, ref S[1076], J.F2((_117, n_339, i_340) => add_313(J.Get(n_339, N.pos, ref S[1077]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.cisles, ref S[1078]), N.nests, ref S[1079]), i_340))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.rime, ref S[1080]), N.fires, ref S[1081]), N.forEach, ref S[1082], J.F2((_118, f_341, i_342) => add_313(J.Get(f_341, N.pos, ref S[1083]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.rime, ref S[1084]), N.fires, ref S[1085]), i_342))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.clock, ref S[1086]), N.clocks, ref S[1087]), N.forEach, ref S[1088], J.F2((_119, c_343, i_344) => add_313(J.Get(c_343, N.pos, ref S[1089]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.clock, ref S[1090]), N.clocks, ref S[1091]), i_344))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.tide, ref S[1092]), N.shrines, ref S[1093]), N.forEach, ref S[1094], J.F2((_120, c_345, i_346) => add_313(J.Get(c_345, N.pos, ref S[1095]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.tide, ref S[1096]), N.shrines, ref S[1097]), i_346))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.bloom, ref S[1098]), N.mesas, ref S[1099]), N.forEach, ref S[1100], J.F1((_121, m_347) => add_313(J.Get(m_347, N.c, ref S[1101]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.bloom, ref S[1102]), N.flowers, ref S[1103]), J.Get(m_347, N.k, ref S[1104])))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.moon, ref S[1105]), N.bridges, ref S[1106]), N.forEach, ref S[1107], J.F1((_122, b_348) => add_313(J.Get(J.Get(b_348, N.beacon, ref S[1108]), N.pos, ref S[1109]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.moon, ref S[1110]), N.beacons, ref S[1111]), J.Get(b_348, N.k, ref S[1112])))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.dune, ref S[1113]), N.dials, ref S[1114]), N.forEach, ref S[1115], J.F1((_123, d_349) => add_313(J.Get(d_349, N.pos, ref S[1116]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.dune, ref S[1117]), N.dials, ref S[1118]), J.Get(d_349, N.i, ref S[1119])))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.storm, ref S[1120]), N.rods, ref S[1121]), N.forEach, ref S[1122], J.F1((_124, r_350) => add_313(J.Get(r_350, N.pos, ref S[1123]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.storm, ref S[1124]), N.rods, ref S[1125]), J.Get(r_350, N.i, ref S[1126])))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.prism, ref S[1127]), N.lamps, ref S[1128]), N.forEach, ref S[1129], J.F1((_125, l_351) => add_313(J.Get(l_351, N.pos, ref S[1130]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.prism, ref S[1131]), N.lamps, ref S[1132]), J.Get(l_351, N.i, ref S[1133])))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.echo, ref S[1134]), N.lamps, ref S[1135]), N.forEach, ref S[1136], J.F1((_126, l_352) => add_313(J.Get(l_352, N.pos, ref S[1137]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.echo, ref S[1138]), N.lamps, ref S[1139]), J.Get(l_352, N.i, ref S[1140])))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.cap, ref S[1141]), N.lamps, ref S[1142]), N.forEach, ref S[1143], J.F1((_127, l_353) => add_313(J.Get(l_353, N.pos, ref S[1144]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.cap, ref S[1145]), N.lamps, ref S[1146]), J.Get(l_353, N.i, ref S[1147])))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.bub, ref S[1148]), N.lamps, ref S[1149]), N.forEach, ref S[1150], J.F1((_128, l_354) => add_313(J.Get(l_354, N.pos, ref S[1151]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.bub, ref S[1152]), N.lamps, ref S[1153]), J.Get(l_354, N.pearl, ref S[1154])))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.tee, ref S[1155]), N.lamps, ref S[1156]), N.forEach, ref S[1157], J.F1((_129, l_355) => add_313(J.Get(l_355, N.pos, ref S[1158]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.tee, ref S[1159]), N.lamps, ref S[1160]), J.Get(l_355, N.i, ref S[1161])))), default(Val))));
_ = J.M(J.Get(J.Get(G_296, N.roll, ref S[1162]), N.gongs, ref S[1163]), N.forEach, ref S[1164], J.F1((_130, g_356) => add_313(J.Get(g_356, N.pos, ref S[1165]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_297, N.roll, ref S[1166]), N.gongs, ref S[1167]), J.Get(g_356, N.i, ref S[1168])))), default(Val))));
{ Arr t108 = J.Walk(J.Get(G_296, N.heartOf, ref S[1169])); for (int it108 = 0; it108 < t108.n; it108++) { string id_357 = J.S(t108.a[it108]);
{ Val h_358 = J.GetK(J.Get(G_296, N.heartOf, ref S[1170]), id_357);
if (J.T((J.NN(out Val t109, h_358) ? J.Get(t109, N.pos, ref S[1171]) : default(Val)))) { _ = add_313(J.Get(h_358, N.pos, ref S[1172]), "heart", (Val)(!!J.T(J.GetK(s_297, J.Get(J.GetK(I_298, id_357), N.flag, ref S[1173])))), default(Val));
}
} } }
{ Arr t110 = J.It(J.Get(J.Get(G_296, N.guardians, ref S[1174]), N.all, ref S[1175])); for (int it110 = 0; it110 < t110.n; it110++) { Val g_359 = t110.a[it110];
{ if (J.T(J.GetK(s_297, (J.NN(out Val t111, J.GetK(I_298, J.Get(g_359, N.isle, ref S[1176]))) ? J.Get(t111, N.flag, ref S[1177]) : default(Val))))) { _ = add_313(J.Get(g_359, N.home, ref S[1178]), "guard", J.Get(g_359, N.dead, ref S[1179]), default(Val));
}
} } }
{ Arr t112 = J.It(J.Get(J.Get(G_296, N.quests, ref S[1180]), N.all, ref S[1181])); for (int it112 = 0; it112 < t112.n; it112++) { Val b_360 = t112.a[it112];
{ if (!J.T(J.Get(b_360, N.taken, ref S[1182]))) { _ = add_313(J.Get(b_360, N.pos, ref S[1183]), "bloom", (Val)(false), default(Val));
}
} } }
{ Arr t113 = J.It(J.Get(G_296, N.caches, ref S[1184])); for (int it113 = 0; it113 < t113.n; it113++) { Val c_361 = t113.a[it113];
{ if (!J.T(J.GetK(J.Get(s_297, N.caches, ref S[1185]), J.Get(c_361, N.to, ref S[1186])))) { _ = add_313(J.Get(c_361, N.pos, ref S[1187]), "cache", (Val)(false), default(Val));
}
} } }
{ Arr t114 = J.Walk(J.Get(G_296, N.wisps, ref S[1188])); for (int it114 = 0; it114 < t114.n; it114++) { string k_362 = J.S(t114.a[it114]);
{ if (!J.T(J.M(J.Get(s_297, N.wisps, ref S[1189]), N.includes, ref S[1190], k_362))) { _ = add_313(J.Get(J.Get(J.GetK(J.Get(G_296, N.wisps, ref S[1191]), k_362), N.obj, ref S[1192]), N.position, ref S[1193]), "wisp", (Val)(false), J.GetK(WISP_COL_24, k_362));
}
} } }
if (J.T(J.Get(G_296, N.ferryStone, ref S[1194]))) { _ = add_313(J.O(L13, J.X(J.Get(G_296, N.ferryStone, ref S[1195]), ref S[1196]), J.Z(J.Get(G_296, N.ferryStone, ref S[1197]), ref S[1198])), "ferry", (Val)(false), default(Val));
}
if (J.T((J.NN(out Val t115, J.Get(G_296, N.voyage, ref S[1199])) ? J.Get(J.Get(t115, N.ship, ref S[1200]), N.visible, ref S[1201]) : default(Val)))) { _ = add_313(J.Get(J.Get(J.Get(G_296, N.voyage, ref S[1202]), N.ship, ref S[1203]), N.position, ref S[1204]), "ship", (Val)(false), default(Val));
}
if (J.T(J.Get(G_296, N.keeper, ref S[1205]))) { _ = add_313(J.Get(J.Get(G_296, N.keeper, ref S[1206]), N.pos, ref S[1207]), "sable", (Val)(false), default(Val));
}
if (J.T((J.NN(out Val t116, J.Get(G_296, N.ray, ref S[1208])) ? J.M(t116, N.mapMark, ref S[1209]) : default(Val)))) { _ = add_313(J.M(J.Get(G_296, N.ray, ref S[1210]), N.mapMark, ref S[1211]), "ray", (Val)(false), default(Val));
}
if ((J.T((J.NN(out Val t117, J.Get(s_297, N.tower, ref S[1212])) ? J.Get(t117, N.done, ref S[1213]) : default(Val))) && J.T(J.Get(G_296, N.missions, ref S[1214])))) { Val M_363 = J.Get(G_296, N.missions, ref S[1215]);
{ Arr t118 = J.Walk(J.Get(M_363, N.chiefAt, ref S[1216])); for (int it118 = 0; it118 < t118.n; it118++) { string id_364 = J.S(t118.a[it118]);
{ if ((J.T(J.M(M_363, N.open, ref S[1217], id_364)) && !J.T(J.M(M_363, N.done, ref S[1218], id_364, "chief")))) { _ = add_313(J.GetK(J.Get(M_363, N.chiefAt, ref S[1219]), id_364), "shard", (Val)(false), default(Val));
}
} } }
{ Arr t119 = J.Walk(J.Get(J.Get(G_296, N.folk, ref S[1220]), N.people, ref S[1221])); for (int it119 = 0; it119 < t119.n; it119++) { string id_365 = J.S(t119.a[it119]);
{ Val q_366 = J.GetK(J.Get(J.Get(G_296, N.folk, ref S[1222]), N.people, ref S[1223]), id_365);
if (!J.T(J.M(M_363, N.done, ref S[1224], J.Get(J.Get(q_366, N.d, ref S[1225]), N.world, ref S[1226]), ("folk-" + id_365)))) { _ = add_313(J.Get(q_366, N.pos, ref S[1227]), "shard", (Val)(false), default(Val));
}
} } }
}
if ((J.T((J.NN(out Val t120, J.Get(s_297, N.spin, ref S[1228])) ? J.Get(t120, N.done, ref S[1229]) : default(Val))) && J.T(J.Get(G_296, N.sparks, ref S[1230])))) { { Arr t121 = J.It(J.Get(G_296, N.sparks, ref S[1231])); for (int it121 = 0; it121 < t121.n; it121++) { Val sp_367 = t121.a[it121];
{ if ((!J.T(J.Get(sp_367, N.taken, ref S[1232])) && !J.T((J.NN(out Val t122, J.Get(s_297, N.sparks, ref S[1233])) ? J.GetK(t122, J.Get(sp_367, N.id, ref S[1234])) : default(Val))))) { _ = add_313(J.Get(sp_367, N.pos, ref S[1235]), "spark", (Val)(false), default(Val));
}
} } }
}
if (J.T(J.Get(s_297, N.clues, ref S[1236]))) { { Arr t123 = J.Walk(J.Get(s_297, N.clues, ref S[1237])); for (int it123 = 0; it123 < t123.n; it123++) { string id_368 = J.S(t123.a[it123]);
{ if ((J.N(J.GetK(J.Get(s_297, N.clues, ref S[1239]), id_368)) > 1d)) { Val k_371 = default(Val);
double c_369 = J.N(J.M((Val)(id_368), N.indexOf, ref S[1240], ":"));
Val lv_370 = J.M((Val)(id_368), N.slice, ref S[1241], 0d, c_369);
k_371 = (J.T(J.M(J.M((Val)(id_368), N.slice, ref S[1242], (c_369 + 1d)), N.startsWith, ref S[1243], "b:")) ? (Val)("blossoms") : J.M((Val)(id_368), N.slice, ref S[1244], (c_369 + 1d)));
if (((!J.Eq(J.C(worldOfLevel_16, lv_370), J.Get(self, N.world, ref S[1245])) || !J.Eq(J.M(self, N.clueKey, ref S[1246], lv_370, k_371), (Val)(id_368))) || !J.T((J.NN(out Val t124, J.M(self, N.goals, ref S[1247], lv_370)) ? J.M(J.Get(t124, N.rows, ref S[1248]), N.some, ref S[1249], J.F1((_131, r_376) => (Val)((J.Eq(J.Get(r_376, N.k, ref S[1250]), k_371) && J.Lt(J.Get(r_376, N.n, ref S[1253]), J.Get(r_376, N.of, ref S[1254])))))) : default(Val))))) { continue;
}
Val w_372 = J.M(self, N.where, ref S[1255], lv_370, k_371);
if (!J.T(w_372)) { continue;
}
double h_373 = (Lib.Sin(((J.Xn(w_372, ref S[1256]) * 12.9d) + (J.Zn(w_372, ref S[1257]) * 78.2d))) * 43758.5d);
double a_374 = ((h_373 - Math.Floor(h_373)) * 6.283d);
double R_375 = 15d;
_ = J.M(ctx_304, N.save, ref S[1258]);
_ = J.M(ctx_304, N.beginPath, ref S[1259]);
_ = J.M(ctx_304, N.arc, ref S[1260], X_308((J.Xn(w_372, ref S[1261]) + (Lib.Cos(a_374) * 7d))), Z_309((J.Zn(w_372, ref S[1262]) + (Lib.Sin(a_374) * 7d))), Lib.Max((R_375 * sc_305), (u_310 * 3d)), 0d, 7d);
_ = J.Set(ctx_304, N.fillStyle, ref S[1263], "rgba(255,200,90,.16)");
_ = J.M(ctx_304, N.fill, ref S[1264]);
_ = J.Set(ctx_304, N.lineWidth, ref S[1265], (u_310 * 0.45d));
_ = J.M(ctx_304, N.setLineDash, ref S[1266], J.A((u_310 * 1.2d), (u_310 * 0.9d)));
_ = J.Set(ctx_304, N.strokeStyle, ref S[1267], string.Concat("rgba(255,205,110,", J.S((0.65d + (pulse_311 * 0.35d))), ")"));
_ = J.M(ctx_304, N.stroke, ref S[1268]);
_ = J.M(ctx_304, N.restore, ref S[1269]);
}
} } }
}
Val nx_314 = J.M(self, N.next, ref S[1270]);
if ((J.T((J.NN(out Val t126, nx_314) ? J.Get(t126, N.at, ref S[1271]) : default(Val))) && J.Eq(J.C(worldOfLevel_16, J.M(self, N.near, ref S[1272], J.Get(nx_314, N.at, ref S[1273]))), J.Get(self, N.world, ref S[1274])))) { _ = add_313(J.Get(nx_314, N.at, ref S[1275]), "next", (Val)(false), default(Val));
}
_ = J.Set(self, N.marks, ref S[1276], mk_312);
{ Arr t127 = J.It(mk_312); for (int it127 = 0; it127 < t127.n; it127++) { Val m_377 = t127.a[it127];
{ if (((((J.Xn(m_377, ref S[1279]) < J.Gn(L_303, N.x0, ref S[1280])) || (J.Xn(m_377, ref S[1283]) > J.Gn(L_303, N.x1, ref S[1284]))) || (J.Zn(m_377, ref S[1287]) < J.Gn(L_303, N.z0, ref S[1288]))) || (J.Zn(m_377, ref S[1291]) > J.Gn(L_303, N.z1, ref S[1292])))) { continue;
}
_ = J.M(self, N.mark, ref S[1293], ctx_304, X_308(J.Xn(m_377, ref S[1294])), Z_309(J.Zn(m_377, ref S[1295])), m_377, u_310, pulse_311);
} } }
_ = J.Set(ctx_304, N.textAlign, ref S[1296], "center");
_ = J.Set(ctx_304, N.textBaseline, ref S[1297], "middle");
_ = J.Set(ctx_304, N.lineJoin, ref S[1298], "round");
{ Arr t128 = J.It(J.Get(L_303, N.isl, ref S[1299])); for (int it128 = 0; it128 < t128.n; it128++) { Val i_378 = t128.a[it128];
{ Val lv_379 = M_world.LEVEL_OF_132(J.Get(i_378, N.id, ref S[1300]));
if (((J.T(J.M(lv_379, N.startsWith, ref S[1301], "road-")) || ((J.N(J.Get(i_378, N.R, ref S[1303])) < 10d) && !J.Eq(J.Get(i_378, N.id, ref S[1304]), (Val)("keep")))) || J.Eq(J.Get(i_378, N.id, ref S[1305]), (Val)("arena")))) { continue;
}
Val name_380 = (J.T(out Val t129, J.GetK(LABEL_19, J.Get(i_378, N.id, ref S[1306]))) ? t129 : (J.T(out Val t130, J.GetK(I_298, J.Get(i_378, N.id, ref S[1307]))) ? J.Get(J.GetK(I_298, J.Get(i_378, N.id, ref S[1308])), N.name, ref S[1309]) : t130));
if (!J.T(name_380)) { continue;
}
bool big_381 = ((J.N(J.Get(i_378, N.R, ref S[1312])) * J.N((J.T(out Val t132, J.Get(i_378, N.S, ref S[1313])) ? t132 : (Val)(1d)))) > 30d);
double y_382 = Z_309((J.Gn(i_378, N.cz, ref S[1314]) - ((J.N(J.Get(i_378, N.R, ref S[1315])) * J.N((J.T(out Val t133, J.Get(i_378, N.S, ref S[1316])) ? t133 : (Val)(1d)))) * 0.55d)));
_ = J.Set(ctx_304, N.font, ref S[1317], string.Concat(J.S(((big_381 ? 2.6d : 2d) * u_310)), "px Marcellus, Georgia, serif"));
_ = J.Set(ctx_304, N.lineWidth, ref S[1318], (u_310 * 0.6d));
_ = J.Set(ctx_304, N.strokeStyle, ref S[1319], "rgba(8,10,22,.85)");
_ = J.M(ctx_304, N.strokeText, ref S[1320], name_380, X_308(J.Gn(i_378, N.cx, ref S[1321])), y_382);
_ = J.Set(ctx_304, N.fillStyle, ref S[1326], (((J.T(J.GetK(s_297, (J.NN(out Val t134, J.GetK(I_298, J.Get(i_378, N.id, ref S[1322]))) ? J.Get(t134, N.flag, ref S[1323]) : default(Val)))) || J.Eq(J.Get(i_378, N.id, ref S[1324]), (Val)("home"))) || J.Eq(J.Get(i_378, N.id, ref S[1325]), (Val)("keep"))) ? "#ffe7b0" : "#c9cfe0"));
_ = J.M(ctx_304, N.fillText, ref S[1327], name_380, X_308(J.Gn(i_378, N.cx, ref S[1328])), y_382);
} } }
if (J.Eq(J.C(worldOfLevel_16, J.Get(G_296, N.level, ref S[1329])), J.Get(self, N.world, ref S[1330]))) { Val p_383 = J.Get(J.Get(G_296, N.player, ref S[1331]), N.pos, ref S[1332]);
Val yw_384 = (J.NN(out Val t135, (J.NN(out Val t136, J.Get(Lib.g_window, N.__cam, ref S[1333])) ? J.Get(t136, N.yaw, ref S[1334]) : default(Val))) ? t135 : J.Get(J.Get(G_296, N.player, ref S[1335]), N.yaw, ref S[1336]));
double f_385 = Lib.Atan2((-Lib.Sin(J.N(yw_384))), Lib.Cos(J.N(yw_384)));
_ = J.M(ctx_304, N.save, ref S[1337]);
_ = J.M(ctx_304, N.translate, ref S[1338], X_308(J.Xn(p_383, ref S[1339])), Z_309(J.Zn(p_383, ref S[1340])));
_ = J.M(ctx_304, N.rotate, ref S[1341], f_385);
_ = J.M(ctx_304, N.beginPath, ref S[1342]);
_ = J.M(ctx_304, N.arc, ref S[1343], 0d, 0d, (u_310 * (2.2d + (pulse_311 * 0.6d))), 0d, 7d);
_ = J.Set(ctx_304, N.fillStyle, ref S[1344], "rgba(255,230,150,.18)");
_ = J.M(ctx_304, N.fill, ref S[1345]);
_ = J.M(ctx_304, N.beginPath, ref S[1346]);
_ = J.M(ctx_304, N.moveTo, ref S[1347], 0d, ((-u_310) * 1.8d));
_ = J.M(ctx_304, N.lineTo, ref S[1348], (u_310 * 1.15d), (u_310 * 1.2d));
_ = J.M(ctx_304, N.lineTo, ref S[1349], 0d, (u_310 * 0.55d));
_ = J.M(ctx_304, N.lineTo, ref S[1350], ((-u_310) * 1.15d), (u_310 * 1.2d));
_ = J.M(ctx_304, N.closePath, ref S[1351]);
_ = J.Set(ctx_304, N.fillStyle, ref S[1352], "#ffd36a");
_ = J.Set(ctx_304, N.strokeStyle, ref S[1353], "#1a1206");
_ = J.Set(ctx_304, N.lineWidth, ref S[1354], (u_310 * 0.3d));
_ = J.M(ctx_304, N.fill, ref S[1355]);
_ = J.M(ctx_304, N.stroke, ref S[1356]);
_ = J.M(ctx_304, N.restore, ref S[1357]);
}
if ((!J.T(J.Get(self, N.side, ref S[1358])) || !J.Eq(J.Get(self, N.side, ref S[1359]), J.Add(J.Get(self, N.world, ref S[1360]), J.Get(self, N.lastKey, ref S[1361]))))) { _ = J.M(self, N.drawSide, ref S[1362]);
}
return default(Val);
}
public static Val Atlas_26_mark(Val self, Val ctx_386, Val x_387, Val y_388, Val m_389, Val u_390, Val pulse_391) { _ = J.M(ctx_386, N.save, ref S[1363]);
_ = J.M(ctx_386, N.translate, ref S[1364], x_387, y_388);
_ = J.Set(ctx_386, N.lineWidth, ref S[1365], (J.N(u_390) * 0.28d));
if (J.Eq(J.Get(m_389, N.kind, ref S[1366]), (Val)("lamp"))) { _ = J.M(ctx_386, N.beginPath, ref S[1367]);
_ = J.M(ctx_386, N.arc, ref S[1368], 0d, 0d, (J.N(u_390) * 0.95d), 0d, 7d);
if (J.T(J.Get(m_389, N.done, ref S[1369]))) { _ = J.Set(ctx_386, N.fillStyle, ref S[1370], "#ffc24a");
_ = J.M(ctx_386, N.fill, ref S[1371]);
_ = J.Set(ctx_386, N.strokeStyle, ref S[1372], "#3a2205");
_ = J.M(ctx_386, N.stroke, ref S[1373]);
} else { _ = J.Set(ctx_386, N.strokeStyle, ref S[1374], string.Concat("rgba(255,255,255,", J.S((0.55d + (J.N(pulse_391) * 0.45d))), ")"));
_ = J.Set(ctx_386, N.lineWidth, ref S[1375], (J.N(u_390) * 0.4d));
_ = J.M(ctx_386, N.stroke, ref S[1376]);
_ = J.Set(ctx_386, N.fillStyle, ref S[1377], "rgba(10,14,30,.6)");
_ = J.M(ctx_386, N.fill, ref S[1378]);
}
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1379]), (Val)("heart"))) { double r_392 = (J.N(u_390) * 1.5d);
_ = J.M(ctx_386, N.beginPath, ref S[1380]);
_ = J.M(ctx_386, N.moveTo, ref S[1381], 0d, (-r_392));
_ = J.M(ctx_386, N.lineTo, ref S[1382], (r_392 * 0.7d), 0d);
_ = J.M(ctx_386, N.lineTo, ref S[1383], 0d, r_392);
_ = J.M(ctx_386, N.lineTo, ref S[1384], ((-r_392) * 0.7d), 0d);
_ = J.M(ctx_386, N.closePath, ref S[1385]);
_ = J.Set(ctx_386, N.fillStyle, ref S[1387], (J.T(J.Get(m_389, N.done, ref S[1386])) ? "#fff0b0" : "rgba(150,160,190,.9)"));
_ = J.Set(ctx_386, N.strokeStyle, ref S[1389], (J.T(J.Get(m_389, N.done, ref S[1388])) ? "#a06a10" : "#1a2034"));
_ = J.M(ctx_386, N.fill, ref S[1390]);
_ = J.M(ctx_386, N.stroke, ref S[1391]);
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1392]), (Val)("spark"))) { _ = J.Set(ctx_386, N.fillStyle, ref S[1393], "#ffb8e0");
_ = J.Set(ctx_386, N.strokeStyle, ref S[1394], "#3a1030");
_ = J.M(ctx_386, N.beginPath, ref S[1395]);
{ double k_393 = 0d;
for (; (k_393 < 8d); k_393++) { { double a_394 = (k_393 * 0.7854d);
double r_395 = (J.T((k_393 % 2d)) ? (J.N(u_390) * 0.3d) : (J.N(u_390) * 0.75d));
_ = J.M(ctx_386, N.lineTo, ref S[1396], (Lib.Cos(a_394) * r_395), (Lib.Sin(a_394) * r_395));
} } }
_ = J.M(ctx_386, N.closePath, ref S[1397]);
_ = J.M(ctx_386, N.fill, ref S[1398]);
_ = J.M(ctx_386, N.stroke, ref S[1399]);
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1400]), (Val)("bloom"))) { _ = J.Set(ctx_386, N.fillStyle, ref S[1401], "#ff8fc0");
_ = J.Set(ctx_386, N.strokeStyle, ref S[1402], "#3a1024");
{ double k_396 = 0d;
for (; (k_396 < 5d); k_396++) { { double a_397 = (k_396 * 1.2566d);
_ = J.M(ctx_386, N.beginPath, ref S[1403]);
_ = J.M(ctx_386, N.arc, ref S[1404], ((Lib.Cos(a_397) * J.N(u_390)) * 0.55d), ((Lib.Sin(a_397) * J.N(u_390)) * 0.55d), (J.N(u_390) * 0.42d), 0d, 7d);
_ = J.M(ctx_386, N.fill, ref S[1405]);
} } }
_ = J.M(ctx_386, N.beginPath, ref S[1406]);
_ = J.M(ctx_386, N.arc, ref S[1407], 0d, 0d, (J.N(u_390) * 0.3d), 0d, 7d);
_ = J.Set(ctx_386, N.fillStyle, ref S[1408], "#ffe28a");
_ = J.M(ctx_386, N.fill, ref S[1409]);
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1410]), (Val)("wisp"))) { _ = J.M(ctx_386, N.beginPath, ref S[1411]);
_ = J.M(ctx_386, N.arc, ref S[1412], 0d, 0d, (J.N(u_390) * (0.9d + (J.N(pulse_391) * 0.35d))), 0d, 7d);
_ = J.Set(ctx_386, N.fillStyle, ref S[1414], J.Get(m_389, N.col, ref S[1413]));
_ = J.Set(ctx_386, N.shadowColor, ref S[1416], J.Get(m_389, N.col, ref S[1415]));
_ = J.Set(ctx_386, N.shadowBlur, ref S[1417], (J.N(u_390) * 2d));
_ = J.M(ctx_386, N.fill, ref S[1418]);
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1419]), (Val)("cache"))) { _ = J.Set(ctx_386, N.fillStyle, ref S[1420], "#c88a4a");
_ = J.Set(ctx_386, N.strokeStyle, ref S[1421], "#2a1606");
_ = J.M(ctx_386, N.fillRect, ref S[1422], ((-J.N(u_390)) * 0.8d), ((-J.N(u_390)) * 0.55d), (J.N(u_390) * 1.6d), (J.N(u_390) * 1.1d));
_ = J.M(ctx_386, N.strokeRect, ref S[1423], ((-J.N(u_390)) * 0.8d), ((-J.N(u_390)) * 0.55d), (J.N(u_390) * 1.6d), (J.N(u_390) * 1.1d));
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1424]), (Val)("guard"))) { _ = J.M(ctx_386, N.beginPath, ref S[1425]);
_ = J.M(ctx_386, N.arc, ref S[1426], 0d, 0d, (J.N(u_390) * 1.2d), 0d, 7d);
_ = J.Set(ctx_386, N.fillStyle, ref S[1428], (J.T(J.Get(m_389, N.done, ref S[1427])) ? "#9fe0a0" : "#e0504a"));
_ = J.Set(ctx_386, N.strokeStyle, ref S[1429], "#1a0a0a");
_ = J.M(ctx_386, N.fill, ref S[1430]);
_ = J.M(ctx_386, N.stroke, ref S[1431]);
_ = J.Set(ctx_386, N.fillStyle, ref S[1432], "#1a0a0a");
_ = J.Set(ctx_386, N.font, ref S[1433], string.Concat("bold ", J.S((J.N(u_390) * 1.5d)), "px sans-serif"));
_ = J.Set(ctx_386, N.textAlign, ref S[1434], "center");
_ = J.Set(ctx_386, N.textBaseline, ref S[1435], "middle");
_ = J.M(ctx_386, N.fillText, ref S[1436], (J.T(J.Get(m_389, N.done, ref S[1437])) ? "✓" : "!"), 0d, (J.N(u_390) * 0.1d));
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1438]), (Val)("ferry"))) { _ = J.M(ctx_386, N.beginPath, ref S[1439]);
_ = J.M(ctx_386, N.arc, ref S[1440], 0d, 0d, (J.N(u_390) * 1d), 0d, 7d);
_ = J.Set(ctx_386, N.fillStyle, ref S[1441], "#7fe6ff");
_ = J.Set(ctx_386, N.strokeStyle, ref S[1442], "#0a2a34");
_ = J.M(ctx_386, N.fill, ref S[1443]);
_ = J.M(ctx_386, N.stroke, ref S[1444]);
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1445]), (Val)("ship"))) { _ = J.Set(ctx_386, N.fillStyle, ref S[1446], "#e8d2a0");
_ = J.Set(ctx_386, N.strokeStyle, ref S[1447], "#2a1a08");
_ = J.M(ctx_386, N.beginPath, ref S[1448]);
_ = J.M(ctx_386, N.moveTo, ref S[1449], ((-J.N(u_390)) * 1.4d), ((-J.N(u_390)) * 0.2d));
_ = J.M(ctx_386, N.lineTo, ref S[1450], (J.N(u_390) * 1.4d), ((-J.N(u_390)) * 0.2d));
_ = J.M(ctx_386, N.lineTo, ref S[1451], (J.N(u_390) * 0.9d), (J.N(u_390) * 0.8d));
_ = J.M(ctx_386, N.lineTo, ref S[1452], ((-J.N(u_390)) * 0.9d), (J.N(u_390) * 0.8d));
_ = J.M(ctx_386, N.closePath, ref S[1453]);
_ = J.M(ctx_386, N.fill, ref S[1454]);
_ = J.M(ctx_386, N.stroke, ref S[1455]);
_ = J.M(ctx_386, N.beginPath, ref S[1456]);
_ = J.M(ctx_386, N.moveTo, ref S[1457], 0d, ((-J.N(u_390)) * 0.2d));
_ = J.M(ctx_386, N.lineTo, ref S[1458], 0d, ((-J.N(u_390)) * 1.6d));
_ = J.M(ctx_386, N.lineTo, ref S[1459], (J.N(u_390) * 0.9d), ((-J.N(u_390)) * 0.5d));
_ = J.M(ctx_386, N.closePath, ref S[1460]);
_ = J.M(ctx_386, N.fill, ref S[1461]);
_ = J.M(ctx_386, N.stroke, ref S[1462]);
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1463]), (Val)("ray"))) { _ = J.Set(ctx_386, N.fillStyle, ref S[1464], "#5fd0ff");
_ = J.Set(ctx_386, N.strokeStyle, ref S[1465], "#06202c");
_ = J.M(ctx_386, N.beginPath, ref S[1466]);
_ = J.M(ctx_386, N.moveTo, ref S[1467], 0d, ((-J.N(u_390)) * 0.8d));
_ = J.M(ctx_386, N.quadraticCurveTo, ref S[1468], (J.N(u_390) * 1.2d), ((-J.N(u_390)) * 0.5d), (J.N(u_390) * 1.7d), (J.N(u_390) * 0.5d));
_ = J.M(ctx_386, N.quadraticCurveTo, ref S[1469], (J.N(u_390) * 0.6d), (J.N(u_390) * 0.2d), 0d, (J.N(u_390) * 0.9d));
_ = J.M(ctx_386, N.quadraticCurveTo, ref S[1470], ((-J.N(u_390)) * 0.6d), (J.N(u_390) * 0.2d), ((-J.N(u_390)) * 1.7d), (J.N(u_390) * 0.5d));
_ = J.M(ctx_386, N.quadraticCurveTo, ref S[1471], ((-J.N(u_390)) * 1.2d), ((-J.N(u_390)) * 0.5d), 0d, ((-J.N(u_390)) * 0.8d));
_ = J.M(ctx_386, N.fill, ref S[1472]);
_ = J.M(ctx_386, N.stroke, ref S[1473]);
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1474]), (Val)("next"))) { double r_398 = (J.N(u_390) * (1.7d + (J.N(pulse_391) * 0.5d)));
_ = J.M(ctx_386, N.beginPath, ref S[1475]);
{ double k_399 = 0d;
for (; (k_399 < 10d); k_399++) { { double a_400 = (((k_399 * Math.PI) / 5d) - (Math.PI / 2d));
double q_401 = (J.T((k_399 % 2d)) ? (r_398 * 0.45d) : r_398);
_ = J.M(ctx_386, N.lineTo, ref S[1476], (Lib.Cos(a_400) * q_401), (Lib.Sin(a_400) * q_401));
} } }
_ = J.M(ctx_386, N.closePath, ref S[1477]);
_ = J.Set(ctx_386, N.fillStyle, ref S[1478], "#ffe680");
_ = J.Set(ctx_386, N.shadowColor, ref S[1479], "#ffd040");
_ = J.Set(ctx_386, N.shadowBlur, ref S[1480], (J.N(u_390) * 2.5d));
_ = J.M(ctx_386, N.fill, ref S[1481]);
_ = J.Set(ctx_386, N.shadowBlur, ref S[1482], 0d);
_ = J.Set(ctx_386, N.strokeStyle, ref S[1483], "#3a2a00");
_ = J.M(ctx_386, N.stroke, ref S[1484]);
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1485]), (Val)("shard"))) { double r_402 = (J.N(u_390) * 0.9d);
_ = J.M(ctx_386, N.beginPath, ref S[1486]);
{ double k_403 = 0d;
for (; (k_403 < 8d); k_403++) { { double a_404 = ((k_403 * Math.PI) / 4d);
double q_405 = (J.T((k_403 % 2d)) ? (r_402 * 0.4d) : r_402);
_ = J.M(ctx_386, N.lineTo, ref S[1487], (Lib.Cos(a_404) * q_405), (Lib.Sin(a_404) * q_405));
} } }
_ = J.M(ctx_386, N.closePath, ref S[1488]);
_ = J.Set(ctx_386, N.fillStyle, ref S[1489], "#ffe27a");
_ = J.Set(ctx_386, N.strokeStyle, ref S[1490], "#3a2a05");
_ = J.M(ctx_386, N.fill, ref S[1491]);
_ = J.M(ctx_386, N.stroke, ref S[1492]);
} else if (J.Eq(J.Get(m_389, N.kind, ref S[1493]), (Val)("sable"))) { _ = J.M(ctx_386, N.beginPath, ref S[1494]);
_ = J.M(ctx_386, N.arc, ref S[1495], 0d, 0d, (J.N(u_390) * 0.8d), 0d, 7d);
_ = J.Set(ctx_386, N.fillStyle, ref S[1496], "#ffd98a");
_ = J.Set(ctx_386, N.strokeStyle, ref S[1497], "#2a1a06");
_ = J.M(ctx_386, N.fill, ref S[1498]);
_ = J.M(ctx_386, N.stroke, ref S[1499]);
}












_ = J.M(ctx_386, N.restore, ref S[1500]);
return default(Val);
}
public static Val Atlas_26_drawSide(Val self) { Val s_407 = default(Val);
Val I_408 = default(Val);
Val G_406 = J.Get(self, N.G, ref S[1501]);
s_407 = J.Get(G_406, N.state, ref S[1502]);
I_408 = J.Get(self, N.ISLE, ref S[1503]);
bool here_409 = J.Eq(J.C(worldOfLevel_16, J.Get(G_406, N.level, ref S[1504])), J.Get(self, N.world, ref S[1505]));
_ = J.Set(self, N.side, ref S[1508], J.Add(J.Get(self, N.world, ref S[1506]), J.Get(self, N.lastKey, ref S[1507])));
_ = J.Set(__13("atlas-title"), N.textContent, ref S[1510], J.GetK(WORLD_NAME_14, J.Get(self, N.world, ref S[1509])));
Val isles_410 = J.M(Lib.Object_keys(I_408), N.filter, ref S[1511], J.F1((_134, id_416) => (Val)(J.Eq(J.C(worldOfLevel_16, id_416), J.Get(self, N.world, ref S[1512])))));
double awake_411 = J.Len(J.M(isles_410, N.filter, ref S[1513], J.F1((_135, id_417) => J.GetK(s_407, J.Get(J.GetK(I_408, id_417), N.flag, ref S[1514])))));
_ = J.Set(__13("atlas-sub"), N.innerHTML, ref S[1515], string.Concat("Hearts awake &nbsp;", J.S(awake_411), " / ", J.S(J.Len(isles_410))));
Val g_412 = (J.T(out Val t139, (Val)(here_409)) ? J.M(self, N.goals, ref S[1516], J.Get(G_406, N.level, ref S[1517])) : t139);
_ = J.Set(__13("atlas-list"), N.innerHTML, ref S[1525], (J.T(g_412) ? (string.Concat("<div class=\"tk-title\">You are on ", J.S(J.Get(g_412, N.title, ref S[1518])), "</div>") + J.S(J.M(self, N.rowsHtml, ref S[1519], g_412))) : ("<div class=\"tk-title\">Still asleep</div>" + J.S((J.T(out Val t141, J.M(J.M(J.M(isles_410, N.filter, ref S[1520], J.F1((_136, id_418) => (Val)(!J.T(J.GetK(s_407, J.Get(J.GetK(I_408, id_418), N.flag, ref S[1521])))))), N.map, ref S[1522], J.F1((_137, id_419) => (Val)(string.Concat("<div class=\"tk-row\"><i></i><b>", J.S(J.Get(J.GetK(I_408, id_419), N.name, ref S[1523])), "</b></div>")))), N.join, ref S[1524], "")) ? t141 : (Val)("<div class=\"tk-row done\"><i>&#10003;</i><b>All awake</b></div>"))))));
Val nx_413 = J.M(self, N.next, ref S[1526]);
if (J.T(nx_413)) { _ = J.Set(J.Tmp(out Val t142, __13("atlas-list")), N.innerHTML, ref S[1529], J.Add(J.Get(t142, N.innerHTML, ref S[1527]), (Val)(string.Concat("<div class=\"tk-next\"><span>Next</span>", J.S(J.Get(nx_413, N.t, ref S[1528])), "</div>"))));
}
Val key_414 = J.A(J.A("next", "Next"), J.A("lamp", "Goal"), J.A("lampdone", "Done"), J.A("heart", "Heartstone"), J.A("bloom", "Heart blossom trial"), J.A("spark", "Lost sparkling"), J.A("wisp", "Wisp to befriend"), J.A("cache", "Wayfarer's cache"), J.A("guard", "Guardian"), J.A("ship", "Sky-ship"), J.A("ferry", "Ferry stone"), J.A("sable", "Sable"), J.A("ray", "Loft the skyray"));
_ = J.Set(__13("atlas-key"), N.innerHTML, ref S[1532], J.M(J.M(key_414, N.map, ref S[1530], J.F1((_138, p138_0) => { Val k_420 = J.At(p138_0, 0d);
Val t_421 = J.At(p138_0, 1d);
return (Val)(string.Concat(new string[] { "<div class=\"key\"><canvas data-k=\"", J.S(k_420), "\" width=\"40\" height=\"40\"></canvas>", J.S(t_421), "</div>" })); })), N.join, ref S[1531], ""));
{ Arr t144 = J.It(J.M(__13("atlas-key"), N.querySelectorAll, ref S[1533], "canvas")); for (int it144 = 0; it144 < t144.n; it144++) { Val c_422 = t144.a[it144];
{ Val k_423 = J.Get(J.Get(c_422, N.dataset, ref S[1534]), N.k, ref S[1535]);
Val ctx_424 = J.M(c_422, N.getContext, ref S[1536], "2d");
_ = J.M(self, N.mark, ref S[1537], ctx_424, 20d, 20d, J.O(L23, (J.Eq(k_423, (Val)("lampdone")) ? (Val)("lamp") : k_423), J.Eq(k_423, (Val)("lampdone")), "#ff9a4a"), 8d, 1d);
} } }
bool more_415 = (J.Len(J.M(self, N.worldsKnown, ref S[1539])) > 1d);
_ = J.Set(__13("atlas-help"), N.innerHTML, ref S[1540], ((more_415 ? "<span class=\"btn\">LB</span> <span class=\"btn\">RB</span> other worlds &nbsp; " : "") + string.Concat("<span class=\"btn b\">B</span> or ", M_ui.VIEW_BTN_4, " close")));
return default(Val);
}
public static Val __13(string id_27) => J.M(Lib.g_document, N.getElementById, ref S[1541], id_27);
public static Val sum_25(Val a_28) => J.M((J.T(out Val t146, a_28) ? t146 : J.A()), N.reduce, ref S[1542], J.F2((_141, x_29, y_30) => J.Add(x_29, (Val)((J.T(y_30) ? 1d : 0d)))), 0d);
}
}

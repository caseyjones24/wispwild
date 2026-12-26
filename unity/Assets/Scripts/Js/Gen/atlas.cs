// Written by unity/tools/translate from src/atlas.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_atlas {
static readonly Site[] S = new Site[1185];
static readonly Lit L0 = new Lit(N.wisp, N.cinder, N.rime, N.clock, N.tide, N.bloom, N.moon, N.dune, N.storm, N.prism, N.echo, N.cap, N.bub, N.tee, N.roll, N.ring, N.tind, N.weir, N.wool, N.trun, N.lode, N.slip, N.span, N.mum, N.gliss, N.sway, N.year, N.sun);
static readonly Lit L1 = new Lit(N.reed, N.wick, N.home, N.main, N.mist, N.gale, N.dusk, N.hush, N.cinder, N.cspout, N.craft, N.chollow, N.rime, N.clock, N.tide);
static readonly Lit L2 = new Lit(N.reed, N.wick, N.home, N.keep);
static readonly Lit L3 = new Lit(N.main, N.mist, N.gale, N.dusk, N.cinder, N.cspout, N.craft, N.chollow, N.rime, N.clock, N.tide, N.bloom, N.moon, N.dune, N.storm, N.prism, N.echo, N.cap, N.bub, N.tee, N.roll, N.ring, N.year, N.tind, N.weir, N.wool, N.trun, N.lode, N.slip, N.span, N.mum, N.gliss, N.sway);
static readonly Lit L4 = new Lit(N.home, N.main, N.mist, N.gale);
static readonly Lit L5 = new Lit(N.ember, N.gale, N.terra, N.tide);
static readonly Lit L6 = new Lit(N.t, N.n, N.of);
static readonly Lit L7 = new Lit(N.title, N.rows);
static readonly Lit L8 = new Lit(N.pos, N.done);
static readonly Lit L9 = new Lit(N.cspout, N.craft, N.chollow);
static readonly Lit L10 = new Lit(N.rime, N.clock, N.tide);
static readonly Lit L11 = new Lit(N.t, N.at, N.lv);
static readonly Lit L12 = new Lit(N.x, N.z);
static readonly Lit L13 = new Lit(N.t, N.at);
static readonly Lit L14 = new Lit(N.rime, N.clock, N.tide, N.bloom, N.moon, N.dune, N.storm, N.prism, N.echo, N.cap, N.bub, N.tee, N.roll, N.ring, N.year, N.tind, N.weir, N.wool, N.trun, N.lode, N.slip, N.span, N.mum, N.gliss, N.sway);
static readonly Lit L15 = new Lit(N.x0, N.z0, N.x1, N.z1, N.cell, N.W, N.H, N.ys, N.lv, N.ymin, N.ymax, N.c, N.key, N.isl);
static readonly Lit L16 = new Lit(N.x, N.z, N.kind, N.done, N.col);
static readonly Lit L17 = new Lit(N.kind, N.done, N.col);
public static Val WORLD_NAME_13;
public static Val WORLD_IDS_14;
public static Val worldOfLevel_15;
public static Val TINT_16;
public static Val ROAD_TINT_17;
public static Val LABEL_18;
public static Val TASK_19;
public static Val WISP_ON_20;
public static Val WISP_COL_21;
public static readonly Cls Atlas_23 = new Cls("Atlas");
static Arr kept1;
static Arr kept2;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; WORLD_NAME_13 = default(Val); WORLD_IDS_14 = default(Val); worldOfLevel_15 = default(Val); TINT_16 = default(Val); ROAD_TINT_17 = default(Val); LABEL_18 = default(Val); TASK_19 = default(Val); WISP_ON_20 = default(Val); WISP_COL_21 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_story.Init();
M_world.Init();
M_audio.Init();
M_ui.Init();
Main();
}
static Val Main() { Val self = default(Val);
WORLD_NAME_13 = J.O(L0, "Wispwild", "Cinderglass", "Rimehollow", "Clockroot", "Tidewell", "Bloomreach", "Hollowmoon", "Dunereach", "Stormcrest", "Prismhold", "Echovale", "Capwood", "Bubblemere", "Teeterfall", "Tumbledown", "Ringwold", "Tinderfell", "Weirholm", "Woolbright", "Trundlewick", "Lodemoor", "Slipdale", "Spanfell", "Mummerfold", "Glissmere", "Swaybough", "Yearwood", "The Sun");
WORLD_IDS_14 = J.A("wisp", "cinder", "rime", "clock", "tide", "bloom", "moon", "dune", "storm", "prism", "echo", "cap", "bub", "tee", "roll", "ring", "year", "tind", "weir", "wool", "trun", "lode", "slip", "sway", "span", "mum", "gliss", "sun");
worldOfLevel_15 = M_world.worldKey_164_v;
TINT_16 = J.O(L1, J.A(92d, 160d, 206d), J.A(226d, 176d, 84d), J.A(126d, 196d, 106d), J.A(140d, 206d, 92d), J.A(92d, 190d, 176d), J.A(184d, 216d, 138d), J.A(150d, 126d, 206d), J.A(200d, 184d, 232d), J.A(222d, 104d, 60d), J.A(230d, 132d, 64d), J.A(214d, 150d, 96d), J.A(200d, 92d, 70d), J.A(222d, 238d, 255d), J.A(204d, 162d, 96d), J.A(232d, 212d, 154d));
ROAD_TINT_17 = J.A(150d, 200d, 226d);
LABEL_18 = J.O(L2, "The Lantern Sea", "Highwick", "Lantern Rest", "Hall of Worlds");
TASK_19 = J.O(L3, "Take the flame from the tower", "Wake the last water", "Ring the great bell", "Break the dark dome", "Seal the ash vents", "Light the forges", "Ring the glass bells", "Douse the ember nests", "Light the watchfires", "Wind the clocks", "Sound the conch shrines", "Open the sunflowers", "Light the moon beacons", "Wake the sundials", "Strike the lightning rods", "Light the prism lamps", "Light the echo lamps", "Light the glowcaps", "Light the pearl lamps", "Light the brass lamps", "Ring the gongs", "Light the beacons", "Light the beacons", "Light the beacons", "Light the beacons", "Fill the folds", "Light the beacons", "Light the beacons", "Light the kilns", "Light the beacons", "Light the stage lanterns", "Light the frost lanterns", "Light the lanterns");
WISP_ON_20 = J.O(L4, J.A("ember"), J.A("gale"), J.A("tide"), J.A("terra"));
WISP_COL_21 = J.O(L5, "#ff9a4a", "#8fe9ff", "#b6e36a", "#6aa8ff");
Atlas_23.Setup(default(Val));
Atlas_23.ctor = (Fn)J.F2(Atlas_23_ctor).o;
Atlas_23.Method(N.goals, J.F1(Atlas_23_goals));
Atlas_23.Method(N.lamps, J.F1(Atlas_23_lamps));
Atlas_23.Method(N.next, J.F0(Atlas_23_next));
Atlas_23.Method(N.near, J.F1(Atlas_23_near));
Atlas_23.Method(N.lampsDone, J.F1(Atlas_23_lampsDone));
Atlas_23.Method(N.rowsHtml, J.F1(Atlas_23_rowsHtml));
Atlas_23.Method(N.update, J.F2(Atlas_23_update));
Atlas_23.Method(N.worldsKnown, J.F0(Atlas_23_worldsKnown));
Atlas_23.Method(N.show, J.F0(Atlas_23_show));
Atlas_23.Method(N.hide, J.F0(Atlas_23_hide));
Atlas_23.Method(N.tick, J.F2(Atlas_23_tick));
Atlas_23.Method(N.land, J.F1(Atlas_23_land));
Atlas_23.Method(N.paintLand, J.F1(Atlas_23_paintLand));
Atlas_23.Method(N.draw, J.F1(Atlas_23_draw));
Atlas_23.Method(N.mark, J.F6(Atlas_23_mark));
Atlas_23.Method(N.drawSide, J.F0(Atlas_23_drawSide));
return default(Val);
}
public static Val Atlas_23_ctor(Val self, Val G_28, Val isle_29) { _ = J.Set(self, N.G, ref S[0], G_28);
_ = J.Set(self, N.ISLE, ref S[1], isle_29);
_ = J.Set(self, N.open, ref S[2], false);
_ = J.Set(self, N.lands, ref S[3], (Val)J.O0());
_ = J.Set(self, N.lastKey, ref S[4], "");
_ = J.Set(self, N.t, ref S[5], 0d);
Val tk_30 = J.M(Lib.g_document, N.createElement, ref S[6], "div");
_ = J.Set(tk_30, N.id, ref S[7], "tracker");
_ = J.M(__12("hud"), N.appendChild, ref S[8], tk_30);
_ = J.Set(self, N.tk, ref S[9], tk_30);
Val ov_31 = J.M(Lib.g_document, N.createElement, ref S[10], "div");
_ = J.Set(ov_31, N.id, ref S[11], "atlas");
_ = J.Set(ov_31, N.className, ref S[12], "hidden");
_ = J.Set(ov_31, N.innerHTML, ref S[13], "<div id=\"atlas-map\"><canvas id=\"atlas-cv\"></canvas></div><div id=\"atlas-side\"><h2 id=\"atlas-title\"></h2><div id=\"atlas-sub\"></div><div id=\"atlas-list\"></div><div id=\"atlas-key\"></div><div id=\"atlas-help\"></div></div>");
_ = J.M(J.Get(Lib.g_document, N.body, ref S[14]), N.appendChild, ref S[15], ov_31);
_ = J.Set(self, N.ov, ref S[16], ov_31);
_ = J.Set(self, N.cv, ref S[17], __12("atlas-cv"));
return default(Val);
}
public static Val Atlas_23_goals(Val self, Val level_32) { Val rows_36 = default(Val);
Val G_33 = J.Get(self, N.G, ref S[18]);
Val s_34 = J.Get(G_33, N.state, ref S[19]);
Val I_35 = J.Get(self, N.ISLE, ref S[20]);
rows_36 = J.A();
Val row_37(Val t_43, Val n_44, Val p3_2) { Val of_45 = J.Def(p3_2) ? p3_2 : (Val)(1d);
return J.M(rows_36, N.push, ref S[21], J.O(L6, t_43, Lib.Min(J.N(n_44), J.N(of_45)), of_45)); }
if (!J.T(level_32)) { return Val.Null;
}
if (J.T(J.M(level_32, N.startsWith, ref S[22], "road-"))) { Val to_46 = default(Val);
to_46 = J.M(level_32, N.slice, ref S[23], 5d);
Val c_47 = J.M(J.Get(G_33, N.caches, ref S[24]), N.find, ref S[25], J.F1((_4, x_48) => (Val)(J.Eq(J.Get(x_48, N.to, ref S[26]), to_46))));
_ = row_37((Val)(string.Concat("Cross to ", J.S((J.T(out Val t1, (J.T(out Val t2, (J.NN(out Val t3, J.GetK(I_35, to_46)) ? J.Get(t3, N.name, ref S[27]) : default(Val))) ? t2 : J.GetK(LABEL_18, to_46))) ? t1 : to_46)))), (Val)((((J.T((J.NN(out Val t4, J.GetK(s_34, to_46)) ? J.Get(t4, N.met, ref S[28]) : default(Val))) || J.T(J.GetK(s_34, (J.NN(out Val t5, J.GetK(I_35, to_46)) ? J.Get(t5, N.flag, ref S[29]) : default(Val))))) || J.Eq(J.Get(s_34, N.checkpoint, ref S[30]), to_46)) ? 1d : 0d)), default(Val));
if (J.T(c_47)) { _ = row_37((Val)("Open the wayfarer's cache"), (Val)((J.T(J.GetK(J.Get(s_34, N.caches, ref S[31]), to_46)) ? 1d : 0d)), default(Val));
}
return J.O(L7, "Wind road", rows_36);
}
{ Val q_49 = (J.NN(out Val t6, J.Get(G_33, N.lands, ref S[32])) ? J.M(t6, N.goals, ref S[33], level_32) : default(Val));
if (J.T(q_49)) { return q_49;
}
}
if (J.Eq(level_32, (Val)("spire"))) { Val sp_50 = (J.T(out Val t7, J.Get(s_34, N.spire, ref S[34])) ? t7 : (Val)J.O0());
_ = row_37((Val)("Light the three torches"), (Val)((J.T(J.Get(sp_50, N.f1, ref S[35])) ? 3d : J.Len(J.M(J.Get(J.Get(G_33, N.spire, ref S[36]), N.torches, ref S[37]), N.filter, ref S[38], J.F1((_5, c_51) => J.Get(c_51, N.lit, ref S[39])))))), 3d);
_ = row_37((Val)("Climb the saplings"), (Val)(((J.T(J.Get(sp_50, N.f3, ref S[40])) || (J.Yn(J.Get(J.Get(G_33, N.player, ref S[46]), N.pos, ref S[47]), ref S[48]) > (J.Gn(J.Get(G_33, N.spire, ref S[49]), N.y0, ref S[50]) + 26d))) ? 1d : 0d)), default(Val));
_ = row_37((Val)("Turn the three pinwheels"), (Val)((J.T(J.Get(sp_50, N.f3, ref S[51])) ? 3d : J.Len(J.M(J.Get(J.Get(G_33, N.spire, ref S[52]), N.wheels, ref S[53]), N.filter, ref S[54], J.F1((_6, c_52) => J.Get(c_52, N.lit, ref S[55])))))), 3d);
_ = row_37((Val)("Clear the crown and open the chest"), (Val)((J.T(J.Get(sp_50, N.done, ref S[56])) ? 1d : 0d)), default(Val));
return J.O(L7, "The Windward Spire", rows_36);
}
Val title_38 = (J.T(out Val t8, (J.T(out Val t9, J.GetK(LABEL_18, level_32)) ? t9 : (J.NN(out Val t10, J.GetK(I_35, level_32)) ? J.Get(t10, N.name, ref S[57]) : default(Val)))) ? t8 : (J.Eq(level_32, (Val)("sun")) ? (Val)("The Sun") : level_32));
{ Arr t11 = J.It((J.T(out Val t12, J.GetK(WISP_ON_20, level_32)) ? t12 : J.A())); for (int it11 = 0; it11 < t11.n; it11++) { Val k_53 = t11.a[it11];
{ _ = row_37((Val)(string.Concat("Befriend the ", J.S(J.Add(J.M(J.At(k_53, 0d), N.toUpperCase, ref S[58]), J.M(k_53, N.slice, ref S[59], 1d))), " wisp")), (Val)((J.T(J.M(J.Get(s_34, N.wisps, ref S[60]), N.includes, ref S[61], k_53)) ? 1d : 0d)), default(Val));
} } }
if (J.T(J.GetK(TASK_19, level_32))) { if (J.T(J.GetK(J.Get(G_33, N.showpiece, ref S[62]), level_32))) { _ = row_37(J.GetK(TASK_19, level_32), (Val)((J.T(J.Get(J.GetK(J.Get(G_33, N.showpiece, ref S[63]), level_32), N.taken, ref S[64])) ? 1d : 0d)), default(Val));
} else { _ = row_37(J.GetK(TASK_19, level_32), J.M(self, N.lampsDone, ref S[65], level_32), 3d);
}
}
if (J.Eq(level_32, (Val)("hush"))) { _ = row_37((Val)("Climb to the top"), (Val)(((J.T(J.Get(s_34, N.heart3, ref S[66])) || !J.Eq(J.Get(J.Get(G_33, N.hush, ref S[67]), N.state, ref S[68]), (Val)("sleep"))) ? 1d : 0d)), default(Val));
_ = row_37((Val)("Defeat the Hush"), (Val)((J.T(J.Get(s_34, N.heart3, ref S[69])) ? 1d : 0d)), default(Val));
} else if (J.T((J.NN(out Val t13, J.GetK(I_35, level_32)) ? J.Get(t13, N.flag, ref S[70]) : default(Val)))) { _ = row_37((Val)("Wake the heartstone"), (Val)((J.T(J.GetK(s_34, J.Get(J.GetK(I_35, level_32), N.flag, ref S[71]))) ? 1d : 0d)), default(Val));
}

Val gd_39 = (J.NN(out Val t14, J.Get(G_33, N.guardians, ref S[72])) ? J.M(J.Get(t14, N.all, ref S[73]), N.find, ref S[74], J.F1((_7, g_54) => (Val)(J.Eq(J.Get(g_54, N.isle, ref S[75]), level_32)))) : default(Val));
if (J.T(gd_39)) { _ = row_37((Val)(((J.T(J.GetK(s_34, J.Get(J.GetK(I_35, level_32), N.flag, ref S[76]))) || J.T(J.Get(gd_39, N.dead, ref S[77]))) ? string.Concat("Defeat ", J.S(J.Get(gd_39, N.name, ref S[78]))) : string.Concat("Or call out ", J.S(J.Get(gd_39, N.name, ref S[79]))))), (Val)((J.T(J.Get(gd_39, N.dead, ref S[80])) ? 1d : 0d)), default(Val));
}
if (((J.T(J.Get(G_33, N.story, ref S[81])) && J.T(J.GetK(s_34, (J.NN(out Val t15, J.GetK(I_35, level_32)) ? J.Get(t15, N.flag, ref S[82]) : default(Val))))) && J.T(J.GetK(M_story.PAGES_14, level_32)))) { _ = row_37((Val)("Read the page by the heartstone"), (Val)((J.T(J.GetK(J.Get(J.Get(J.Get(G_33, N.story, ref S[83]), N.S, ref S[84]), N.pages, ref S[85]), level_32)) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_32, (Val)("dusk")) && !J.T(J.Get(J.Get(G_33, N.glim, ref S[86]), N.taken, ref S[87])))) { _ = row_37((Val)("Lights with you"), (Val)(Lib.Min(100d, J.N(J.Get(J.Get(G_33, N.glim, ref S[88]), N.n, ref S[89])))), 100d);
}
if ((J.Eq(level_32, (Val)("mist")) && J.T(J.Get(s_34, N.heart2, ref S[90])))) { _ = row_37((Val)("Find where the fish came from"), (Val)((J.T((J.NN(out Val t16, J.Get(s_34, N.reed, ref S[91])) ? J.Get(t16, N.met, ref S[92]) : default(Val))) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_32, (Val)("main")) && J.T(J.Get(s_34, N.heart, ref S[93])))) { _ = row_37((Val)("Fly the old balloon"), (Val)((J.T((J.NN(out Val t17, J.Get(s_34, N.wick, ref S[94])) ? J.Get(t17, N.met, ref S[95]) : default(Val))) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_32, (Val)("gale")) && J.T(J.Get(s_34, N.heart4, ref S[96])))) { _ = row_37((Val)("Meet Loft the skyray"), (Val)((J.T(J.Get(s_34, N.ray, ref S[97])) ? 1d : 0d)), default(Val));
}
if (J.Eq(level_32, (Val)("sun"))) { Val su_55 = (J.T(out Val t18, J.Get(s_34, N.sun, ref S[98])) ? t18 : (Val)J.O0());
_ = row_37((Val)("Light the three sun lamps"), J.M((J.T(out Val t19, J.Get(su_55, N.lamps, ref S[99])) ? t19 : J.A()), N.reduce, ref S[100], J.F2((_8, a_56, c_57) => J.Add(a_56, c_57)), 0d), 3d);
_ = row_37((Val)("Reach the core"), (Val)((J.T(J.Get(su_55, N.done, ref S[101])) ? 1d : 0d)), default(Val));
if (J.T(J.Get(su_55, N.done, ref S[102]))) { _ = row_37((Val)("Give the light back"), (Val)(((J.T(J.Get(su_55, N.given, ref S[103])) || J.T(J.Get(s_34, N.sunEnd, ref S[104]))) ? 1d : 0d)), default(Val));
}
}
{ Arr t20 = J.It((J.T(out Val t21, (J.NN(out Val t22, J.Get(G_33, N.missions, ref S[105])) ? J.M(t22, N.rows, ref S[106], level_32) : default(Val))) ? t21 : J.A())); for (int it20 = 0; it20 < t20.n; it20++) { Val m_58 = t20.a[it20];
{ _ = row_37(J.Get(m_58, N.t, ref S[107]), J.Get(m_58, N.n, ref S[108]), J.Get(m_58, N.of, ref S[109]));
} } }
Val t23 = J.M(J.Get(G_33, N.quests, ref S[110]), N.countOn, ref S[111], level_32);
Val ba_40 = J.At(t23, 0d);
Val bb_41 = J.At(t23, 1d);
if (J.T(bb_41)) { _ = row_37((Val)("Heart blossoms"), ba_40, bb_41);
}
Val sp_42 = J.M(J.Get(G_33, N.sparks, ref S[112]), N.filter, ref S[113], J.F1((_9, q_59) => (Val)(J.Eq(J.Get(q_59, N.isle, ref S[114]), level_32))));
if (J.T(J.Len(sp_42))) { _ = row_37((Val)("Sparklings"), (Val)(J.Len(J.M(sp_42, N.filter, ref S[115], J.F1((_10, q_60) => J.Get(q_60, N.taken, ref S[116]))))), J.Len(sp_42));
}
return J.O(L7, title_38, rows_36);
}
public static Val Atlas_23_lamps(Val self, Val id_61) { Val s_63 = default(Val);
Val I_64 = default(Val);
Val ci_65 = default(Val);
Val ex_66 = default(Val);
Val G_62 = J.Get(self, N.G, ref S[117]);
s_63 = J.Get(G_62, N.state, ref S[118]);
I_64 = J.Get(self, N.ISLE, ref S[119]);
if (J.T(J.GetK(J.Get(G_62, N.showpiece, ref S[120]), id_61))) { return J.A(J.O(L8, J.Get(J.GetK(J.Get(G_62, N.showpiece, ref S[121]), id_61), N.T, ref S[122]), J.Get(J.GetK(J.Get(G_62, N.showpiece, ref S[123]), id_61), N.taken, ref S[124])));
}
if (J.T(J.GetK(J.Get(G_62, N.lampsOf, ref S[125]), id_61))) { return J.M(J.GetK(J.Get(G_62, N.lampsOf, ref S[126]), id_61), N.map, ref S[127], J.F2((_12, b_67, i_68) => J.O(L8, J.Get(b_67, N.pos, ref S[128]), !!J.T(J.GetK(J.GetK(s_63, J.Get(J.GetK(I_64, id_61), N.lampKey, ref S[129])), i_68)))));
}
if (J.Eq(id_61, (Val)("cinder"))) { return J.M(J.Get(J.Get(G_62, N.cinder, ref S[130]), N.vents, ref S[131]), N.map, ref S[132], J.F2((_13, v_69, i_70) => J.O(L8, J.Get(v_69, N.pos, ref S[133]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.cinder, ref S[134]), N.vents, ref S[135]), i_70)))));
}
ci_65 = J.GetK(J.O(L9, J.A(J.Get(J.Get(G_62, N.cisles, ref S[136]), N.forges, ref S[137]), "forge"), J.A(J.Get(J.Get(G_62, N.cisles, ref S[138]), N.bells, ref S[139]), "bells"), J.A(J.Get(J.Get(G_62, N.cisles, ref S[140]), N.nests, ref S[141]), "nests")), id_61);
if (J.T(ci_65)) { return J.M(J.At(ci_65, 0d), N.map, ref S[142], J.F2((_14, f_71, i_72) => J.O(L8, J.Get(f_71, N.pos, ref S[143]), !!J.T(J.GetK(J.GetK(J.Get(s_63, N.cisles, ref S[144]), J.At(ci_65, 1d)), i_72)))));
}
ex_66 = J.GetK(J.O(L10, J.A(J.Get(J.Get(G_62, N.rime, ref S[145]), N.fires, ref S[146]), "fires"), J.A(J.Get(J.Get(G_62, N.clock, ref S[147]), N.clocks, ref S[148]), "clocks"), J.A(J.Get(J.Get(G_62, N.tide, ref S[149]), N.shrines, ref S[150]), "shrines")), id_61);
if (J.Eq(id_61, (Val)("bub"))) { return J.M(J.Get(J.Get(G_62, N.bub, ref S[151]), N.lamps, ref S[152]), N.map, ref S[153], J.F1((_15, l_73) => J.O(L8, J.Get(l_73, N.pos, ref S[154]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.bub, ref S[155]), N.lamps, ref S[156]), J.Get(l_73, N.pearl, ref S[157]))))));
}
if (J.Eq(id_61, (Val)("tee"))) { return J.M(J.Get(J.Get(G_62, N.tee, ref S[158]), N.lamps, ref S[159]), N.map, ref S[160], J.F1((_16, l_74) => J.O(L8, J.Get(l_74, N.pos, ref S[161]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.tee, ref S[162]), N.lamps, ref S[163]), J.Get(l_74, N.i, ref S[164]))))));
}
if (J.Eq(id_61, (Val)("roll"))) { return J.M(J.Get(J.Get(G_62, N.roll, ref S[165]), N.gongs, ref S[166]), N.map, ref S[167], J.F1((_17, g_75) => J.O(L8, J.Get(g_75, N.pos, ref S[168]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.roll, ref S[169]), N.gongs, ref S[170]), J.Get(g_75, N.i, ref S[171]))))));
}
if (J.Eq(id_61, (Val)("ring"))) { return J.M(J.Get(J.Get(G_62, N.ring, ref S[172]), N.lamps, ref S[173]), N.map, ref S[174], J.F1((_18, l_76) => J.O(L8, J.Get(l_76, N.pos, ref S[175]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.ring, ref S[176]), N.lamps, ref S[177]), J.Get(l_76, N.i, ref S[178]))))));
}
if (J.Eq(id_61, (Val)("year"))) { return J.M(J.Get(J.Get(G_62, N.year, ref S[179]), N.lamps, ref S[180]), N.map, ref S[181], J.F1((_19, l_77) => J.O(L8, J.Get(l_77, N.pos, ref S[182]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.year, ref S[183]), N.lamps, ref S[184]), J.Get(l_77, N.i, ref S[185]))))));
}
if (J.Eq(id_61, (Val)("tind"))) { return J.M(J.Get(J.Get(G_62, N.tind, ref S[186]), N.lamps, ref S[187]), N.map, ref S[188], J.F1((_20, l_78) => J.O(L8, J.Get(l_78, N.pos, ref S[189]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.tind, ref S[190]), N.lamps, ref S[191]), J.Get(l_78, N.i, ref S[192]))))));
}
if (J.Eq(id_61, (Val)("weir"))) { return J.M(J.Get(J.Get(G_62, N.weir, ref S[193]), N.lamps, ref S[194]), N.map, ref S[195], J.F1((_21, l_79) => J.O(L8, J.Get(l_79, N.pos, ref S[196]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.weir, ref S[197]), N.lamps, ref S[198]), J.Get(l_79, N.i, ref S[199]))))));
}
if (J.Eq(id_61, (Val)("trun"))) { return J.M(J.Get(J.Get(G_62, N.trun, ref S[200]), N.lamps, ref S[201]), N.map, ref S[202], J.F1((_22, l_80) => J.O(L8, J.Get(l_80, N.pos, ref S[203]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.trun, ref S[204]), N.lamps, ref S[205]), J.Get(l_80, N.i, ref S[206]))))));
}
if (J.Eq(id_61, (Val)("lode"))) { return J.M(J.Get(J.Get(G_62, N.lode, ref S[207]), N.lamps, ref S[208]), N.map, ref S[209], J.F1((_23, l_81) => J.O(L8, J.Get(l_81, N.pos, ref S[210]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.lode, ref S[211]), N.lamps, ref S[212]), J.Get(l_81, N.i, ref S[213]))))));
}
if (J.Eq(id_61, (Val)("slip"))) { return J.M(J.Get(J.Get(G_62, N.slip, ref S[214]), N.lamps, ref S[215]), N.map, ref S[216], J.F1((_24, l_82) => J.O(L8, J.Get(l_82, N.pos, ref S[217]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.slip, ref S[218]), N.lamps, ref S[219]), J.Get(l_82, N.i, ref S[220]))))));
}
if (J.Eq(id_61, (Val)("span"))) { return J.M(J.Get(J.Get(G_62, N.span, ref S[221]), N.lamps, ref S[222]), N.map, ref S[223], J.F1((_25, l_83) => J.O(L8, J.Get(l_83, N.pos, ref S[224]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.span, ref S[225]), N.lamps, ref S[226]), J.Get(l_83, N.i, ref S[227]))))));
}
if (J.Eq(id_61, (Val)("mum"))) { return J.M(J.Get(J.Get(G_62, N.mum, ref S[228]), N.lamps, ref S[229]), N.map, ref S[230], J.F1((_26, l_84) => J.O(L8, J.Get(l_84, N.pos, ref S[231]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.mum, ref S[232]), N.lamps, ref S[233]), J.Get(l_84, N.i, ref S[234]))))));
}
if (J.Eq(id_61, (Val)("gliss"))) { return J.M(J.Get(J.Get(G_62, N.gliss, ref S[235]), N.lamps, ref S[236]), N.map, ref S[237], J.F1((_27, l_85) => J.O(L8, J.Get(l_85, N.pos, ref S[238]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.gliss, ref S[239]), N.lamps, ref S[240]), J.Get(l_85, N.i, ref S[241]))))));
}
if (J.Eq(id_61, (Val)("sway"))) { return J.M(J.Get(J.Get(G_62, N.sway, ref S[242]), N.lamps, ref S[243]), N.map, ref S[244], J.F1((_28, l_86) => J.O(L8, J.Get(l_86, N.pos, ref S[245]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.sway, ref S[246]), N.lamps, ref S[247]), J.Get(l_86, N.i, ref S[248]))))));
}
if (J.Eq(id_61, (Val)("wool"))) { return J.M(J.Get(J.Get(G_62, N.wool, ref S[249]), N.lamps, ref S[250]), N.map, ref S[251], J.F1((_29, l_87) => J.O(L8, J.Get(l_87, N.pos, ref S[252]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.wool, ref S[253]), N.lamps, ref S[254]), J.Get(l_87, N.i, ref S[255]))))));
}
if (J.Eq(id_61, (Val)("cap"))) { return J.M(J.Get(J.Get(G_62, N.cap, ref S[256]), N.lamps, ref S[257]), N.map, ref S[258], J.F1((_30, l_88) => J.O(L8, J.Get(l_88, N.pos, ref S[259]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.cap, ref S[260]), N.lamps, ref S[261]), J.Get(l_88, N.i, ref S[262]))))));
}
if (J.Eq(id_61, (Val)("echo"))) { return J.M(J.Get(J.Get(G_62, N.echo, ref S[263]), N.lamps, ref S[264]), N.map, ref S[265], J.F1((_31, l_89) => J.O(L8, J.Get(l_89, N.pos, ref S[266]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.echo, ref S[267]), N.lamps, ref S[268]), J.Get(l_89, N.i, ref S[269]))))));
}
if (J.Eq(id_61, (Val)("prism"))) { return J.M(J.Get(J.Get(G_62, N.prism, ref S[270]), N.lamps, ref S[271]), N.map, ref S[272], J.F1((_32, l_90) => J.O(L8, J.Get(l_90, N.pos, ref S[273]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.prism, ref S[274]), N.lamps, ref S[275]), J.Get(l_90, N.i, ref S[276]))))));
}
if (J.Eq(id_61, (Val)("storm"))) { return J.M(J.Get(J.Get(G_62, N.storm, ref S[277]), N.rods, ref S[278]), N.map, ref S[279], J.F1((_33, r_91) => J.O(L8, J.Get(r_91, N.pos, ref S[280]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.storm, ref S[281]), N.rods, ref S[282]), J.Get(r_91, N.i, ref S[283]))))));
}
if (J.Eq(id_61, (Val)("dune"))) { return J.M(J.Get(J.Get(G_62, N.dune, ref S[284]), N.dials, ref S[285]), N.map, ref S[286], J.F1((_34, d_92) => J.O(L8, J.Get(d_92, N.pos, ref S[287]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.dune, ref S[288]), N.dials, ref S[289]), J.Get(d_92, N.i, ref S[290]))))));
}
if (J.Eq(id_61, (Val)("moon"))) { return J.M(J.Get(J.Get(G_62, N.moon, ref S[291]), N.bridges, ref S[292]), N.map, ref S[293], J.F1((_35, b_93) => J.O(L8, J.Get(J.Get(b_93, N.beacon, ref S[294]), N.pos, ref S[295]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.moon, ref S[296]), N.beacons, ref S[297]), J.Get(b_93, N.k, ref S[298]))))));
}
if (J.Eq(id_61, (Val)("bloom"))) { return J.M(J.Get(J.Get(G_62, N.bloom, ref S[299]), N.mesas, ref S[300]), N.map, ref S[301], J.F1((_36, m_94) => J.O(L8, J.Get(m_94, N.c, ref S[302]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.bloom, ref S[303]), N.flowers, ref S[304]), J.Get(m_94, N.k, ref S[305]))))));
}
return (J.T(ex_66) ? J.M(J.At(ex_66, 0d), N.map, ref S[306], J.F2((_37, f_95, i_96) => J.O(L8, J.Get(f_95, N.pos, ref S[307]), !!J.T(J.GetK(J.GetK(J.GetK(s_63, id_61), J.At(ex_66, 1d)), i_96))))) : J.A());
}
public static Val Atlas_23_next(Val self) { Val G_97 = default(Val);
Val s_98 = default(Val);
Val I_99 = default(Val);
Val lv_100 = default(Val);
Val pl_101 = default(Val);
Val M_106 = default(Val);
G_97 = J.Get(self, N.G, ref S[308]);
s_98 = J.Get(G_97, N.state, ref S[309]);
I_99 = J.Get(self, N.ISLE, ref S[310]);
lv_100 = J.Get(G_97, N.level, ref S[311]);
pl_101 = J.Get(J.Get(G_97, N.player, ref S[312]), N.pos, ref S[313]);
Val W_102 = (J.T(out Val t24, J.Get(s_98, N.wonders, ref S[314])) ? t24 : (Val)J.O0());
{ Val q_109 = (J.NN(out Val t25, J.Get(G_97, N.lands, ref S[315])) ? J.M(t25, N.next, ref S[316], lv_100) : default(Val));
if (J.T(q_109)) { return q_109;
}
}
Val near_103(Val list_110) => (J.NN(out Val t26, J.At(J.M(J.M(list_110, N.filter, ref S[317], J.F1((_40, q_111) => (Val)(!J.T(J.Get(q_111, N.done, ref S[318]))))), N.sort, ref S[319], J.F2((_41, a_112, b_113) => (Val)((Lib.Hypot((J.Xn(J.Get(a_112, N.pos, ref S[320]), ref S[321]) - J.Xn(pl_101, ref S[322])), (J.Zn(J.Get(a_112, N.pos, ref S[323]), ref S[324]) - J.Zn(pl_101, ref S[325]))) - Lib.Hypot((J.Xn(J.Get(b_113, N.pos, ref S[326]), ref S[327]) - J.Xn(pl_101, ref S[328])), (J.Zn(J.Get(b_113, N.pos, ref S[329]), ref S[330]) - J.Zn(pl_101, ref S[331]))))))), 0d)) ? J.Get(t26, N.pos, ref S[332]) : default(Val));
Val isle_104(Val id_114, string how_115, Val at_116) { if (!J.Eq(lv_100, id_114)) { return J.O(L11, how_115, at_116, "go");
}
Val one_117 = J.GetK(J.Get(G_97, N.showpiece, ref S[333]), id_114);
if ((J.T(one_117) && !J.T(J.Get(J.GetK(J.Get(G_97, N.heartOf, ref S[334]), id_114), N.ready, ref S[335])))) { return (J.T(J.Get(one_117, N.taken, ref S[336])) ? J.O(L11, (J.T(out Val t27, J.Get(one_117, N.after, ref S[337])) ? t27 : (Val)("Jump")), Val.Null, id_114) : J.O(L11, J.GetK(TASK_19, id_114), J.Get(one_117, N.T, ref S[338]), id_114));
}
Val ls_118 = J.M(self, N.lamps, ref S[339], id_114);
double n_119 = J.Len(J.M(ls_118, N.filter, ref S[340], J.F1((_43, q_120) => J.Get(q_120, N.done, ref S[341]))));
if (((n_119 < 3d) && !J.T(J.Get(J.GetK(J.Get(G_97, N.heartOf, ref S[342]), id_114), N.ready, ref S[343])))) { return J.O(L11, string.Concat(J.S(J.GetK(TASK_19, id_114)), " &nbsp;", J.S(n_119), " / 3"), near_103(ls_118), id_114);
}
return J.O(L11, "Wake the heartstone", J.Get(J.GetK(J.Get(G_97, N.heartOf, ref S[344]), id_114), N.pos, ref S[345]), id_114);
}
Val ferry_105 = J.O(L12, J.X(J.Get(G_97, N.ferryStone, ref S[346]), ref S[347]), J.Z(J.Get(G_97, N.ferryStone, ref S[348]), ref S[349]));
M_106 = J.Get(G_97, N.missions, ref S[350]);
Val tail_107() { Val ids_121 = J.M(Lib.Object_keys(I_99), N.filter, ref S[351], J.F1((_45, id_125) => (J.NN(out Val t28, M_106) ? J.M(J.M(t28, N.rows, ref S[352], id_125), N.some, ref S[353], J.F1((_46, r_126) => (Val)(J.Lt(J.Get(r_126, N.n, ref S[356]), J.Get(r_126, N.of, ref S[357]))))) : default(Val))));
Val mi_122 = (J.T(J.M(ids_121, N.includes, ref S[358], lv_100)) ? lv_100 : J.At(ids_121, 0d));
if (J.T(mi_122)) { return J.O(L11, string.Concat(new string[] { "Sun shards wait on ", J.S(J.Get(J.GetK(I_99, mi_122), N.name, ref S[359])), " &nbsp;", J.S(J.M(M_106, N.count, ref S[360])), " / ", J.S((J.T(J.Get(s_98, N.sunEnd, ref S[361])) ? J.M(M_106, N.total, ref S[362]) : J.Get(M_106, N.gate, ref S[363]))) }), Val.Null, mi_122);
}
Val gd_123 = J.M(J.Get(J.Get(G_97, N.guardians, ref S[364]), N.all, ref S[365]), N.find, ref S[366], J.F1((_47, g_127) => (Val)(!J.T(J.Get(g_127, N.dead, ref S[367])))));
if (J.T(gd_123)) { return J.O(L13, string.Concat(J.S(J.Add(J.M(J.At(J.Get(gd_123, N.name, ref S[368]), 0d), N.toUpperCase, ref S[369]), J.M(J.Get(gd_123, N.name, ref S[370]), N.slice, ref S[371], 1d))), " still waits on ", J.S(J.Get(J.GetK(I_99, J.Get(gd_123, N.isle, ref S[372])), N.name, ref S[373]))), (J.Eq(lv_100, J.Get(gd_123, N.isle, ref S[374])) ? J.Get(gd_123, N.home, ref S[375]) : Val.Null));
}
double left_124 = (J.Len(J.Get(J.Get(G_97, N.quests, ref S[376]), N.all, ref S[377])) - J.N(J.M(J.Get(G_97, N.quests, ref S[378]), N.count, ref S[379])));
if (J.T(left_124)) { return J.O(L13, string.Concat(J.S(left_124), " heart blossoms still sleep"), Val.Null);
}
return Val.Null;
}
if (!J.T(J.Len(J.Get(s_98, N.wisps, ref S[380])))) { return J.O(L13, "Something is glowing near Sable's tent", J.Get(J.Get(J.Get(J.Get(G_97, N.wisps, ref S[381]), N.ember, ref S[382]), N.obj, ref S[383]), N.position, ref S[384]));
}
if (!J.T(J.Get(s_98, N.heart, ref S[385]))) { { Arr t29 = J.It(J.Get(WISP_ON_20, N.main, ref S[386])); for (int it29 = 0; it29 < t29.n; it29++) { Val k_128 = t29.a[it29];
{ if ((!J.T(J.M(J.Get(s_98, N.wisps, ref S[387]), N.includes, ref S[388], k_128)) && J.Eq(lv_100, (Val)("main")))) { return J.O(L13, "A Gale wisp is hiding on Emberfall's hill", J.Get(J.Get(J.GetK(J.Get(G_97, N.wisps, ref S[389]), k_128), N.obj, ref S[390]), N.position, ref S[391]));
}
} } }
return isle_104((Val)("main"), "Cross the bridge to Emberfall", J.Get(J.Get(J.Get(G_97, N.heartOf, ref S[392]), N.main, ref S[393]), N.pos, ref S[394]));
}
if (!J.T(J.Get(s_98, N.lighthouse, ref S[395]))) { return J.O(L13, ((J.N(J.Get(s_98, N.motes, ref S[397])) >= 25d) ? "Bring your motes to Sable" : string.Concat("Gather motes for Sable's lantern &nbsp;", J.S(J.Get(s_98, N.motes, ref S[398])), " / 25")), J.Get(J.Get(G_97, N.keeper, ref S[399]), N.pos, ref S[400]));
}
if (!J.T(J.M(J.Get(s_98, N.wisps, ref S[401]), N.includes, ref S[402], "tide"))) { return (J.Eq(lv_100, (Val)("mist")) ? J.O(L13, "A Tide wisp is waiting on Mistmere", J.Get(J.Get(J.Get(J.Get(G_97, N.wisps, ref S[403]), N.tide, ref S[404]), N.obj, ref S[405]), N.position, ref S[406])) : J.O(L13, "Ride the ferry stone to Mistmere", ferry_105));
}
if ((J.Eq(lv_100, (Val)("gale")) && !J.T(J.M(J.Get(s_98, N.wisps, ref S[407]), N.includes, ref S[408], "terra")))) { return J.O(L13, "A Terra wisp is hiding on Galecrest", J.Get(J.Get(J.Get(J.Get(G_97, N.wisps, ref S[409]), N.terra, ref S[410]), N.obj, ref S[411]), N.position, ref S[412]));
}
{ Arr t30 = (kept1 ??= J.It(J.A("mist", "gale", "dusk"))); for (int it30 = 0; it30 < t30.n; it30++) { Val id_129 = t30.a[it30];
{ if (!J.T(J.GetK(s_98, J.Get(J.GetK(I_99, id_129), N.flag, ref S[413])))) { return isle_104(id_129, string.Concat("Ride the ferry stone to ", J.S(J.Get(J.GetK(I_99, id_129), N.name, ref S[414]))), ferry_105);
}
} } }
if (!J.T(J.Get(s_98, N.heart3, ref S[415]))) { return (J.Eq(lv_100, (Val)("hush")) ? J.O(L13, "Climb Hushpeak and face the Hush", J.Get(J.Get(G_97, N.heart3, ref S[416]), N.pos, ref S[417])) : J.O(L13, "Ride the ferry stone to Hushpeak", ferry_105));
}
if (J.T(J.Get(s_98, N.sunEnd, ref S[418]))) { return tail_107();
}
if ((J.Gn(J.Get(J.Get(G_97, N.story, ref S[419]), N.S, ref S[420]), N.told, ref S[421]) == 0d)) { return J.M(J.Get(G_97, N.story, ref S[422]), N.next, ref S[423]);
}
if (!J.T(J.Get(W_102, N.cinder, ref S[424]))) { Val st_130 = J.Get(J.Get(G_97, N.wonders, ref S[425]), N.stones, ref S[426]);
double n_131 = J.Len(J.M(st_130, N.filter, ref S[427], J.F1((_48, q_132) => J.Get(q_132, N.lit, ref S[428]))));
if ((n_131 < 5d)) { return J.O(L13, string.Concat("Duskmoor's star stones are dark &nbsp;", J.S(n_131), " / 5"), near_103(J.M(st_130, N.map, ref S[429], J.F1((_49, q_133) => J.O(L8, J.Get(q_133, N.pos, ref S[430]), J.Get(q_133, N.lit, ref S[431]))))));
}
return J.O(L13, "Look through the old telescope on Duskmoor", J.Get(J.Get(G_97, N.wonders, ref S[432]), N.door, ref S[433]));
}
if (!J.T(J.Get(s_98, N.ship, ref S[434]))) { return J.O(L13, "Tell Sable what the telescope showed", J.Get(J.Get(G_97, N.keeper, ref S[435]), N.pos, ref S[436]));
}
Val sail_108(Val w_134) => J.O(L13, string.Concat("Sail the sky-ship to ", J.S(w_134)), (J.T(J.Get(J.Get(J.Get(G_97, N.voyage, ref S[437]), N.ship, ref S[438]), N.visible, ref S[439])) ? J.Get(J.Get(J.Get(G_97, N.voyage, ref S[440]), N.ship, ref S[441]), N.position, ref S[442]) : Val.Null));
if ((!J.Eq(J.C(worldOfLevel_15, lv_100), (Val)("cinder")) && !J.T(J.Get(s_98, N.heart6, ref S[443])))) { return sail_108((Val)("Cinderglass"));
}
if (!J.T(J.Get(s_98, N.heart6, ref S[444]))) { return isle_104((Val)("cinder"), "Return to the Cinderglass hub", J.Get(J.Get(J.Get(G_97, N.heartOf, ref S[445]), N.cinder, ref S[446]), N.pos, ref S[447]));
}
{ Arr t31 = J.It(M_world.CINDER_ISLES_34); for (int it31 = 0; it31 < t31.n; it31++) { Val id_135 = t31.a[it31];
{ if ((!J.Eq(id_135, (Val)("cinder")) && !J.T(J.GetK(s_98, J.Get(J.GetK(I_99, id_135), N.flag, ref S[448]))))) { return (!J.Eq(J.C(worldOfLevel_15, lv_100), (Val)("cinder")) ? sail_108((Val)("Cinderglass")) : isle_104(id_135, string.Concat("Follow the heat road to ", J.S(J.Get(J.GetK(I_99, id_135), N.name, ref S[449]))), J.Get(J.GetK(J.Get(G_97, N.heartOf, ref S[450]), id_135), N.pos, ref S[451])));
}
} } }
if ((J.T(J.M(M_world.SOLO_64, N.includes, ref S[452], lv_100)) && !J.T(J.GetK(s_98, J.Get(J.GetK(I_99, lv_100), N.flag, ref S[453]))))) { return isle_104(lv_100, "", Val.Null);
}
if ((J.Gn(J.Get(J.Get(G_97, N.story, ref S[457]), N.S, ref S[458]), N.told, ref S[459]) < 2d)) { { Arr t32 = (kept2 ??= J.It(J.A("rime", "clock", "tide"))); for (int it32 = 0; it32 < t32.n; it32++) { Val id_136 = t32.a[it32];
{ if (!J.T(J.GetK(s_98, J.Get(J.GetK(I_99, id_136), N.flag, ref S[460])))) { return sail_108(J.Get(J.GetK(I_99, id_136), N.name, ref S[461]));
}
} } }
}
{ Val q_137 = J.M(J.Get(G_97, N.story, ref S[462]), N.next, ref S[463]);
if (J.T(q_137)) { return q_137;
}
}
if (J.Eq(lv_100, (Val)("sun"))) { return (J.T((J.NN(out Val t33, J.Get(s_98, N.sun, ref S[464])) ? J.Get(t33, N.done, ref S[465]) : default(Val))) ? J.O(L13, "Give the light back", J.Get(J.Get(J.Get(G_97, N.sun, ref S[466]), N.heart, ref S[467]), N.pos, ref S[468])) : Val.Null);
}
if (((J.T(M_106) && J.Ge(J.M(M_106, N.count, ref S[471]), J.Get(M_106, N.gate, ref S[472]))) || J.T(J.Get(s_98, N.sunOpen, ref S[473])))) { return J.O(L13, "Sail into the sun", (J.T(J.Get(J.Get(J.Get(G_97, N.voyage, ref S[474]), N.ship, ref S[475]), N.visible, ref S[476])) ? J.Get(J.Get(J.Get(G_97, N.voyage, ref S[477]), N.ship, ref S[478]), N.position, ref S[479]) : Val.Null));
}
return tail_107();
}
public static Val Atlas_23_near(Val self, Val p_138) { Val q_139 = M_world.surfaceAt_130(J.Xn(p_138, ref S[480]), J.Zn(p_138, ref S[481]));
return (J.T(q_139) ? M_world.LEVEL_OF_125(J.Get(q_139, N.id, ref S[482])) : Val.Null);
}
public static Val Atlas_23_lampsDone(Val self, Val id_140) { Val s_141 = J.Get(J.Get(self, N.G, ref S[483]), N.state, ref S[484]);
if (J.T((J.NN(out Val t34, J.GetK(J.Get(self, N.ISLE, ref S[485]), id_140)) ? J.Get(t34, N.lampKey, ref S[486]) : default(Val)))) { return sum_22(J.GetK(s_141, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[487]), id_140), N.lampKey, ref S[488])));
}
if (J.Eq(id_140, (Val)("cinder"))) { return sum_22((J.NN(out Val t35, J.Get(s_141, N.cinder, ref S[489])) ? J.Get(t35, N.vents, ref S[490]) : default(Val)));
}
if (J.In(id_140, J.O(L9, 1d, 1d, 1d))) { return sum_22((J.NN(out Val t36, J.Get(s_141, N.cisles, ref S[491])) ? J.GetK(t36, J.GetK(J.O(L9, "forge", "bells", "nests"), id_140)) : default(Val)));
}
return sum_22((J.NN(out Val t37, J.GetK(s_141, id_140)) ? J.GetK(t37, J.GetK(J.O(L14, "fires", "clocks", "shrines", "flowers", "beacons", "dials", "rods", "lamps", "lamps", "lamps", "lamps", "lamps", "gongs", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps"), id_140)) : default(Val)));
}
public static Val Atlas_23_rowsHtml(Val self, Val g_142) { return J.M(J.M(J.Get(g_142, N.rows, ref S[492]), N.map, ref S[493], J.F1((_54, r_143) => { bool done_144 = J.Ge(J.Get(r_143, N.n, ref S[496]), J.Get(r_143, N.of, ref S[497]));
return (Val)(string.Concat(new string[] { "<div class=\"tk-row", (done_144 ? " done" : ""), "\"><i>", (done_144 ? "&#10003;" : ""), "</i><b>", J.S(J.Get(r_143, N.t, ref S[498])), "</b>", ((J.N(J.Get(r_143, N.of, ref S[500])) > 1d) ? string.Concat(new string[] { "<span>", J.S(J.Get(r_143, N.n, ref S[501])), " / ", J.S(J.Get(r_143, N.of, ref S[502])), "</span>" }) : ""), "</div>" }));
})), N.join, ref S[503], "");
}
public static Val Atlas_23_update(Val self, Val dt_145, Val show_146) { Val was_153 = default(Val);
Val G_147 = J.Get(self, N.G, ref S[504]);
Val on_148 = (J.T(out Val t38, (J.T(out Val t39, show_146) ? (Val)(!J.Eq((J.NN(out Val t40, J.Get(J.Get(G_147, N.state, ref S[505]), N.opt, ref S[506])) ? J.Get(t40, N.track, ref S[507]) : default(Val)), (Val)(0d))) : t39)) ? (Val)(!J.T(J.Get(self, N.open, ref S[508]))) : t38);
_ = J.M(J.Get(J.Get(self, N.tk, ref S[509]), N.classList, ref S[510]), N.toggle, ref S[511], "hidden", !J.T(on_148));
if (!J.T(on_148)) { return default(Val);
}
if ((J.Set(self, N.t, ref S[515], (J.N(J.Get(self, N.t, ref S[514])) - J.N(dt_145))) > 0d)) { return default(Val);
}
_ = J.Set(self, N.t, ref S[516], 0.25d);
Val g_149 = J.M(self, N.goals, ref S[517], J.Get(G_147, N.level, ref S[518]));
if (!J.T(g_149)) { return default(Val);
}
Val nx_150 = J.M(self, N.next, ref S[519]);
Val nt_151 = ((J.T(nx_150) && !J.Eq(J.Get(nx_150, N.lv, ref S[520]), J.Get(G_147, N.level, ref S[521]))) ? J.Get(nx_150, N.t, ref S[522]) : (Val)(""));
Val key_152 = J.Add(J.Get(g_149, N.title, ref S[523]), Lib.JSON_stringify(J.Get(g_149, N.rows, ref S[524])));
if ((J.Eq(key_152, J.Get(self, N.lastKey, ref S[525])) && J.Eq(nt_151, J.Get(self, N.lastNext, ref S[526])))) { return default(Val);
}
_ = J.Set(self, N.lastNext, ref S[527], nt_151);
was_153 = ((J.T(J.Get(self, N.lastKey, ref S[528])) && J.T(J.M(J.Get(self, N.lastKey, ref S[529]), N.startsWith, ref S[530], J.Get(g_149, N.title, ref S[531])))) ? Lib.JSON_parse(J.M(J.Get(self, N.lastKey, ref S[532]), N.slice, ref S[533], J.Len(J.Get(g_149, N.title, ref S[534])))) : Val.Null);
_ = J.Set(self, N.lastKey, ref S[535], key_152);
_ = J.Set(J.Get(self, N.tk, ref S[539]), N.innerHTML, ref S[540], ((string.Concat("<div class=\"tk-title\">", J.S(J.Get(g_149, N.title, ref S[537])), "</div>") + J.S(J.M(self, N.rowsHtml, ref S[538], g_149))) + (J.T(nt_151) ? string.Concat("<div class=\"tk-next\"><span>Next</span>", J.S(nt_151), "</div>") : "")));
if (J.T(was_153)) { _ = J.M(J.Get(g_149, N.rows, ref S[541]), N.forEach, ref S[542], J.F2((_56, r_154, i_155) => { if ((J.T(J.GetK(was_153, i_155)) && J.Gt(J.Get(r_154, N.n, ref S[545]), J.Get(J.GetK(was_153, i_155), N.n, ref S[546])))) { if (J.NN(out Val t42, J.GetK(J.Get(J.Get(self, N.tk, ref S[547]), N.children, ref S[548]), J.Add(i_155, (Val)(1d))))) { _ = J.M(J.Get(t42, N.classList, ref S[549]), N.add, ref S[550], "pop"); }
}
return default(Val);
}));
}
return default(Val);
}
public static Val Atlas_23_worldsKnown(Val self) { Val w_156 = default(Val);
w_156 = (J.T(out Val t43, J.Get(J.Get(J.Get(self, N.G, ref S[551]), N.state, ref S[552]), N.wonders, ref S[553])) ? t43 : (Val)J.O0());
return J.M(WORLD_IDS_14, N.filter, ref S[554], J.F1((_58, id_157) => (J.T(out Val t44, (J.T(out Val t45, (Val)(J.Eq(id_157, (Val)("wisp")))) ? t45 : J.GetK(w_156, id_157))) ? t44 : (J.T(out Val t46, (Val)(J.Eq(id_157, (Val)("sun")))) ? J.Get(J.Get(J.Get(self, N.G, ref S[555]), N.state, ref S[556]), N.sunOpen, ref S[557]) : t46))));
}
public static Val Atlas_23_show(Val self) { _ = J.Set(self, N.open, ref S[558], true);
_ = J.Set(self, N.world, ref S[561], J.C(worldOfLevel_15, J.Get(J.Get(self, N.G, ref S[559]), N.level, ref S[560])));
_ = J.M(J.Get(J.Get(self, N.ov, ref S[562]), N.classList, ref S[563]), N.remove, ref S[564], "hidden");
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(self, N.draw, ref S[565], 0d);
return default(Val);
}
public static Val Atlas_23_hide(Val self) { _ = J.Set(self, N.open, ref S[566], false);
_ = J.M(J.Get(J.Get(self, N.ov, ref S[567]), N.classList, ref S[568]), N.add, ref S[569], "hidden");
return default(Val);
}
public static Val Atlas_23_tick(Val self, Val dt_158, Val input_159) { if ((((J.T(J.Get(J.Get(input_159, N.pressed, ref S[570]), N.map, ref S[571])) || J.T(J.Get(J.Get(input_159, N.pressed, ref S[572]), N.back, ref S[573]))) || J.T(J.Get(J.Get(input_159, N.pressed, ref S[574]), N.pause, ref S[575]))) || J.T(J.Get(J.Get(input_159, N.pressed, ref S[576]), N.confirm, ref S[577])))) { _ = J.M(self, N.hide, ref S[578]);
_ = M_audio.sfx_20((Val)("ui"), 1d);
return default(Val);
}
Val ws_160 = J.M(self, N.worldsKnown, ref S[579]);
if (((J.Len(ws_160) > 1d) && (J.T(J.Get(J.Get(input_159, N.pressed, ref S[580]), N.swap1, ref S[581])) || J.T(J.Get(J.Get(input_159, N.pressed, ref S[582]), N.swap2, ref S[583]))))) { double i_161 = J.N(J.M(ws_160, N.indexOf, ref S[584], J.Get(self, N.world, ref S[585])));
_ = J.Set(self, N.world, ref S[588], J.At(ws_160, ((i_161 + (J.T(J.Get(J.Get(input_159, N.pressed, ref S[586]), N.swap2, ref S[587])) ? 1d : (J.Len(ws_160) - 1d))) % J.Len(ws_160))));
_ = J.Set(self, N.side, ref S[589], Val.Null);
_ = M_audio.sfx_20((Val)("ui"), 1d);
}
_ = J.M(self, N.draw, ref S[590], dt_158);
return default(Val);
}
public static Val Atlas_23_land(Val self, Val world_162) { if (J.T(J.GetK(J.Get(self, N.lands, ref S[591]), world_162))) { return J.GetK(J.Get(self, N.lands, ref S[592]), world_162);
}
Val isl_163 = J.M(M_world.ISLANDS_121, N.filter, ref S[593], J.F1((_63, i_177) => (Val)(J.Eq(J.C(worldOfLevel_15, M_world.LEVEL_OF_125(J.Get(i_177, N.id, ref S[594]))), world_162))));
double x0_164 = 1000000000d;
double x1_165 = (-1000000000d);
double z0_166 = 1000000000d;
double z1_167 = (-1000000000d);
{ Arr t47 = J.It(isl_163); for (int it47 = 0; it47 < t47.n; it47++) { Val i_178 = t47.a[it47];
{ double r_179 = ((J.N(J.Get(i_178, N.R, ref S[595])) * J.N((J.T(out Val t48, J.Get(i_178, N.S, ref S[596])) ? t48 : (Val)(1d)))) * 1.15d);
_ = (x0_164 = Lib.Min(x0_164, (J.Gn(i_178, N.cx, ref S[597]) - r_179)));
_ = (x1_165 = Lib.Max(x1_165, (J.Gn(i_178, N.cx, ref S[598]) + r_179)));
_ = (z0_166 = Lib.Min(z0_166, (J.Gn(i_178, N.cz, ref S[599]) - r_179)));
_ = (z1_167 = Lib.Max(z1_167, (J.Gn(i_178, N.cz, ref S[600]) + r_179)));
} } }
double pad_168 = (Lib.Max((x1_165 - x0_164), (z1_167 - z0_166)) * 0.06d);
_ = (x0_164 = (x0_164 - pad_168));
_ = (x1_165 += pad_168);
_ = (z0_166 = (z0_166 - pad_168));
_ = (z1_167 += pad_168);
double cell_169 = (Lib.Max((x1_165 - x0_164), (z1_167 - z0_166)) / 300d);
double W_170 = Math.Ceiling(((x1_165 - x0_164) / cell_169));
double H_171 = Math.Ceiling(((z1_167 - z0_166) / cell_169));
Val ys_172 = J.M(Lib.New_Float32Array((W_170 * H_171)), N.fill, ref S[601], double.NaN);
Val lv_173 = Lib.New_Array((W_170 * H_171));
double ymin_174 = 1000000000d;
double ymax_175 = (-1000000000d);
{ double j_180 = 0d;
for (; (j_180 < H_171); j_180++) { { { double i_181 = 0d;
for (; (i_181 < W_170); i_181++) { { Val q_182 = M_world.surfaceAt_130((x0_164 + ((i_181 + 0.5d) * cell_169)), (z0_166 + ((j_180 + 0.5d) * cell_169)));
if (!J.T(q_182)) { continue;
}
double k_183 = ((j_180 * W_170) + i_181);
_ = J.SetK(ys_172, k_183, J.Y(q_182, ref S[602]));
_ = J.SetK(lv_173, k_183, M_world.LEVEL_OF_125(J.Get(q_182, N.id, ref S[603])));
_ = (ymin_174 = Lib.Min(ymin_174, J.Yn(q_182, ref S[604])));
_ = (ymax_175 = Lib.Max(ymax_175, J.Yn(q_182, ref S[605])));
} } }
} } }
Val c_176 = J.M(Lib.g_document, N.createElement, ref S[606], "canvas");
_ = J.Set(c_176, N.width, ref S[607], W_170);
_ = J.Set(c_176, N.height, ref S[608], H_171);
return J.SetK(J.Get(self, N.lands, ref S[610]), world_162, J.O(L15, x0_164, z0_166, x1_165, z1_167, cell_169, W_170, H_171, ys_172, lv_173, ymin_174, ymax_175, c_176, "", isl_163));
}
public static Val Atlas_23_paintLand(Val self, Val L_184) { Val s_185 = default(Val);
s_185 = J.Get(J.Get(self, N.G, ref S[611]), N.state, ref S[612]);
string key_186 = (((J.S(J.M(J.M(Lib.Object_keys(J.Get(self, N.ISLE, ref S[613])), N.map, ref S[614], J.F1((_65, id_191) => (Val)((J.T(J.GetK(s_185, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[615]), id_191), N.flag, ref S[616]))) ? 1d : 0d)))), N.join, ref S[617], "")) + (J.T(J.Get(s_185, N.heart3, ref S[618])) ? "d" : "")) + (J.T((J.NN(out Val t50, J.Get(s_185, N.wick, ref S[619])) ? J.Get(t50, N.open, ref S[620]) : default(Val))) ? "w" : "")) + (J.T((J.NN(out Val t51, J.Get(s_185, N.reed, ref S[621])) ? J.Get(t51, N.open, ref S[622]) : default(Val))) ? "r" : ""));
if (J.Eq(J.Get(L_184, N.key, ref S[623]), (Val)(key_186))) { return default(Val);
}
_ = J.Set(L_184, N.key, ref S[624], key_186);
Val ctx_187 = J.M(J.Get(L_184, N.c, ref S[625]), N.getContext, ref S[626], "2d");
Val img_188 = J.M(ctx_187, N.createImageData, ref S[627], J.Get(L_184, N.W, ref S[628]), J.Get(L_184, N.H, ref S[629]));
Val d_189 = J.Get(img_188, N.data, ref S[630]);
double span_190 = Lib.Max(1d, (J.Gn(L_184, N.ymax, ref S[631]) - J.Gn(L_184, N.ymin, ref S[632])));
{ double k_192 = 0d;
for (; (k_192 < (J.N(J.Get(L_184, N.W, ref S[635])) * J.N(J.Get(L_184, N.H, ref S[636])))); k_192++) { { double shade_198 = default(double);
double gy_199 = default(double);
double m_200 = default(double);
Val y_193 = J.At(J.Get(L_184, N.ys, ref S[637]), k_192);
if (!J.Eq(y_193, y_193)) { continue;
}
Val l_194 = (J.T(out Val t52, J.At(J.Get(L_184, N.lv, ref S[638]), k_192)) ? t52 : (Val)("home"));
Val road_195 = J.M(l_194, N.startsWith, ref S[639], "road-");
Val awake_196 = (J.T(out Val t53, (J.T(out Val t54, (J.T(out Val t55, (J.T(out Val t56, road_195) ? t56 : (J.T(out Val t57, J.Get(s_185, N.heart3, ref S[640])) ? (Val)(J.Eq(J.C(worldOfLevel_15, l_194), (Val)("wisp"))) : t57))) ? t55 : J.GetK(s_185, (J.NN(out Val t58, J.GetK(J.Get(self, N.ISLE, ref S[641]), (J.Eq(l_194, (Val)("keep")) ? (Val)("home") : l_194))) ? J.Get(t58, N.flag, ref S[642]) : default(Val))))) ? t54 : (Val)(J.Eq(l_194, (Val)("home"))))) ? t53 : (J.NN(out Val t59, J.GetK(s_185, l_194)) ? J.Get(t59, N.open, ref S[643]) : default(Val)));
Val t_197 = ((J.Eq(l_194, (Val)("reed")) && (J.N(y_193) > (-0.2d))) ? J.Get(TINT_16, N.home, ref S[644]) : (J.T(out Val t60, J.GetK(TINT_16, l_194)) ? t60 : (J.T(road_195) ? ROAD_TINT_17 : J.Get(TINT_16, N.home, ref S[645]))));
shade_198 = (0.62d + ((0.5d * (J.N(y_193) - J.Gn(L_184, N.ymin, ref S[646]))) / span_190));
gy_199 = (((0.3d * J.N(J.At(t_197, 0d))) + (0.55d * J.N(J.At(t_197, 1d)))) + (0.15d * J.N(J.At(t_197, 2d))));
m_200 = (J.T(awake_196) ? 1d : 0.12d);
double c_201(Val v_202) => Lib.Min(255d, (((gy_199 * 0.8d) + ((J.N(v_202) - (gy_199 * 0.8d)) * m_200)) * shade_198));
_ = J.SetK(d_189, (k_192 * 4d), c_201(J.At(t_197, 0d)));
_ = J.SetK(d_189, ((k_192 * 4d) + 1d), c_201(J.At(t_197, 1d)));
_ = J.SetK(d_189, ((k_192 * 4d) + 2d), c_201(J.At(t_197, 2d)));
_ = J.SetK(d_189, ((k_192 * 4d) + 3d), 255d);
} } }
_ = J.M(ctx_187, N.putImageData, ref S[647], img_188, 0d, 0d);
return default(Val);
}
public static Val Atlas_23_draw(Val self, Val dt_203) { Val s_205 = default(Val);
Val I_206 = default(Val);
Val L_211 = default(Val);
Val ctx_212 = default(Val);
double sc_213 = default(double);
double ox_214 = default(double);
double oz_215 = default(double);
Val mk_220 = default(Val);
Val G_204 = J.Get(self, N.G, ref S[648]);
s_205 = J.Get(G_204, N.state, ref S[649]);
I_206 = J.Get(self, N.ISLE, ref S[650]);
Val cv_207 = J.Get(self, N.cv, ref S[651]);
double dpr_208 = Lib.Min(2d, J.N((J.T(out Val t61, J.Get(Lib.g_window, N.devicePixelRatio, ref S[652])) ? t61 : (Val)(1d))));
double cw_209 = (J.N(J.Get(cv_207, N.clientWidth, ref S[653])) * dpr_208);
double ch_210 = (J.N(J.Get(cv_207, N.clientHeight, ref S[654])) * dpr_208);
if (!J.T(cw_209)) { return default(Val);
}
if ((!J.Eq(J.Get(cv_207, N.width, ref S[655]), (Val)(cw_209)) || !J.Eq(J.Get(cv_207, N.height, ref S[656]), (Val)(ch_210)))) { _ = J.Set(cv_207, N.width, ref S[657], cw_209);
_ = J.Set(cv_207, N.height, ref S[658], ch_210);
}
L_211 = J.M(self, N.land, ref S[659], J.Get(self, N.world, ref S[660]));
_ = J.M(self, N.paintLand, ref S[661], L_211);
_ = J.Set(self, N.t, ref S[663], J.Add(J.Get(self, N.t, ref S[662]), (J.T(out Val t62, dt_203) ? t62 : (Val)(0d))));
ctx_212 = J.M(cv_207, N.getContext, ref S[664], "2d");
sc_213 = Lib.Min((cw_209 / (J.Gn(L_211, N.x1, ref S[665]) - J.Gn(L_211, N.x0, ref S[666]))), (ch_210 / (J.Gn(L_211, N.z1, ref S[667]) - J.Gn(L_211, N.z0, ref S[668]))));
ox_214 = ((cw_209 - ((J.Gn(L_211, N.x1, ref S[669]) - J.Gn(L_211, N.x0, ref S[670])) * sc_213)) / 2d);
oz_215 = ((ch_210 - ((J.Gn(L_211, N.z1, ref S[671]) - J.Gn(L_211, N.z0, ref S[672])) * sc_213)) / 2d);
double X_216(double x_223) => (ox_214 + ((x_223 - J.Gn(L_211, N.x0, ref S[673])) * sc_213));
double Z_217(double z_224) => (oz_215 + ((z_224 - J.Gn(L_211, N.z0, ref S[674])) * sc_213));
double u_218 = (ch_210 / 100d);
double pulse_219 = (0.5d + (0.5d * Lib.Sin((J.N(J.Get(self, N.t, ref S[675])) * 4d))));
_ = J.M(ctx_212, N.clearRect, ref S[676], 0d, 0d, cw_209, ch_210);
_ = J.M(ctx_212, N.save, ref S[677]);
_ = J.M(ctx_212, N.setLineDash, ref S[678], J.A((u_218 * 0.6d), (u_218 * 1.1d)));
_ = J.Set(ctx_212, N.lineWidth, ref S[679], (u_218 * 0.35d));
_ = J.Set(ctx_212, N.lineCap, ref S[680], "round");
{ Arr t63 = J.It(M_world.ROADS_122); for (int it63 = 0; it63 < t63.n; it63++) { Val r_225 = t63.a[it63];
{ if (!J.Eq(J.C(worldOfLevel_15, J.Get(r_225, N.to, ref S[681])), J.Get(self, N.world, ref S[682]))) { continue;
}
Val A_226 = J.M(M_world.ISLANDS_121, N.find, ref S[683], J.F1((_70, i_229) => (Val)(J.Eq(J.Get(i_229, N.id, ref S[684]), J.Get(r_225, N.from, ref S[685])))));
Val D_227 = J.M(M_world.ISLANDS_121, N.find, ref S[686], J.F1((_71, i_230) => (Val)(J.Eq(J.Get(i_230, N.id, ref S[687]), J.Get(r_225, N.to, ref S[688])))));
Val pts_228 = (Val)J.A0().Add(A_226).AddAll(J.Get(r_225, N.islets, ref S[689])).Add(D_227);
_ = J.Set(ctx_212, N.strokeStyle, ref S[691], (J.T((J.NN(out Val t64, J.Get(G_204, N.roadOpen, ref S[690])) ? J.CS(t64, G_204, r_225) : default(Val))) ? "rgba(255,214,140,.85)" : "rgba(200,210,230,.3)"));
_ = J.M(ctx_212, N.beginPath, ref S[692]);
_ = J.M(pts_228, N.forEach, ref S[693], J.F2((_72, p_231, i_232) => (J.T(i_232) ? J.M(ctx_212, N.lineTo, ref S[694], X_216(J.Gn(p_231, N.cx, ref S[695])), Z_217(J.Gn(p_231, N.cz, ref S[696]))) : J.M(ctx_212, N.moveTo, ref S[697], X_216(J.Gn(p_231, N.cx, ref S[698])), Z_217(J.Gn(p_231, N.cz, ref S[699]))))));
_ = J.M(ctx_212, N.stroke, ref S[700]);
} } }
_ = J.M(ctx_212, N.restore, ref S[701]);
_ = J.M(ctx_212, N.save, ref S[702]);
_ = J.Set(ctx_212, N.shadowColor, ref S[703], "rgba(0,0,0,.7)");
_ = J.Set(ctx_212, N.shadowBlur, ref S[704], (u_218 * 1.6d));
_ = J.Set(ctx_212, N.shadowOffsetY, ref S[705], (u_218 * 0.5d));
_ = J.Set(ctx_212, N.imageSmoothingEnabled, ref S[706], true);
_ = J.M(ctx_212, N.drawImage, ref S[707], J.Get(L_211, N.c, ref S[708]), X_216(J.Gn(L_211, N.x0, ref S[709])), Z_217(J.Gn(L_211, N.z0, ref S[710])), ((J.N(J.Get(L_211, N.W, ref S[711])) * J.N(J.Get(L_211, N.cell, ref S[712]))) * sc_213), ((J.N(J.Get(L_211, N.H, ref S[713])) * J.N(J.Get(L_211, N.cell, ref S[714]))) * sc_213));
_ = J.M(ctx_212, N.restore, ref S[715]);
mk_220 = J.A();
Val add_221(Val p_233, string kind_234, Val done_235, Val col_236) => (J.T(out Val t65, p_233) ? J.M(mk_220, N.push, ref S[716], J.O(L16, J.X(p_233, ref S[717]), J.Z(p_233, ref S[718]), kind_234, done_235, col_236)) : t65);
{ Arr t66 = J.Walk(J.Get(G_204, N.showpiece, ref S[719])); for (int it66 = 0; it66 < t66.n; it66++) { string id_237 = J.S(t66.a[it66]);
{ _ = add_221(J.Get(J.GetK(J.Get(G_204, N.showpiece, ref S[720]), id_237), N.T, ref S[721]), "lamp", J.Get(J.GetK(J.Get(G_204, N.showpiece, ref S[722]), id_237), N.taken, ref S[723]), default(Val));
} } }
{ Arr t67 = J.Walk(J.Get(G_204, N.lampsOf, ref S[724])); for (int it67 = 0; it67 < t67.n; it67++) { string id_238 = J.S(t67.a[it67]);
{ _ = J.M(J.GetK(J.Get(G_204, N.lampsOf, ref S[725]), id_238), N.forEach, ref S[726], J.F2((_74, b_239, i_240) => add_221(J.Get(b_239, N.pos, ref S[727]), "lamp", (Val)(!!J.T(J.GetK(J.GetK(s_205, J.Get(J.GetK(I_206, id_238), N.lampKey, ref S[728])), i_240))), default(Val))));
} } }
_ = J.M(J.Get(J.Get(G_204, N.cinder, ref S[729]), N.vents, ref S[730]), N.forEach, ref S[731], J.F2((_75, v_241, i_242) => add_221(J.Get(v_241, N.pos, ref S[732]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_205, N.cinder, ref S[733]), N.vents, ref S[734]), i_242))), default(Val))));
_ = J.M(J.Get(J.Get(G_204, N.cisles, ref S[735]), N.forges, ref S[736]), N.forEach, ref S[737], J.F2((_76, f_243, i_244) => add_221(J.Get(f_243, N.pos, ref S[738]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_205, N.cisles, ref S[739]), N.forge, ref S[740]), i_244))), default(Val))));
_ = J.M(J.Get(J.Get(G_204, N.cisles, ref S[741]), N.bells, ref S[742]), N.forEach, ref S[743], J.F2((_77, b_245, i_246) => add_221(J.Get(b_245, N.pos, ref S[744]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_205, N.cisles, ref S[745]), N.bells, ref S[746]), i_246))), default(Val))));
_ = J.M(J.Get(J.Get(G_204, N.cisles, ref S[747]), N.nests, ref S[748]), N.forEach, ref S[749], J.F2((_78, n_247, i_248) => add_221(J.Get(n_247, N.pos, ref S[750]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_205, N.cisles, ref S[751]), N.nests, ref S[752]), i_248))), default(Val))));
_ = J.M(J.Get(J.Get(G_204, N.rime, ref S[753]), N.fires, ref S[754]), N.forEach, ref S[755], J.F2((_79, f_249, i_250) => add_221(J.Get(f_249, N.pos, ref S[756]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_205, N.rime, ref S[757]), N.fires, ref S[758]), i_250))), default(Val))));
_ = J.M(J.Get(J.Get(G_204, N.clock, ref S[759]), N.clocks, ref S[760]), N.forEach, ref S[761], J.F2((_80, c_251, i_252) => add_221(J.Get(c_251, N.pos, ref S[762]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_205, N.clock, ref S[763]), N.clocks, ref S[764]), i_252))), default(Val))));
_ = J.M(J.Get(J.Get(G_204, N.tide, ref S[765]), N.shrines, ref S[766]), N.forEach, ref S[767], J.F2((_81, c_253, i_254) => add_221(J.Get(c_253, N.pos, ref S[768]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_205, N.tide, ref S[769]), N.shrines, ref S[770]), i_254))), default(Val))));
_ = J.M(J.Get(J.Get(G_204, N.bloom, ref S[771]), N.mesas, ref S[772]), N.forEach, ref S[773], J.F1((_82, m_255) => add_221(J.Get(m_255, N.c, ref S[774]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_205, N.bloom, ref S[775]), N.flowers, ref S[776]), J.Get(m_255, N.k, ref S[777])))), default(Val))));
_ = J.M(J.Get(J.Get(G_204, N.moon, ref S[778]), N.bridges, ref S[779]), N.forEach, ref S[780], J.F1((_83, b_256) => add_221(J.Get(J.Get(b_256, N.beacon, ref S[781]), N.pos, ref S[782]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_205, N.moon, ref S[783]), N.beacons, ref S[784]), J.Get(b_256, N.k, ref S[785])))), default(Val))));
_ = J.M(J.Get(J.Get(G_204, N.dune, ref S[786]), N.dials, ref S[787]), N.forEach, ref S[788], J.F1((_84, d_257) => add_221(J.Get(d_257, N.pos, ref S[789]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_205, N.dune, ref S[790]), N.dials, ref S[791]), J.Get(d_257, N.i, ref S[792])))), default(Val))));
_ = J.M(J.Get(J.Get(G_204, N.storm, ref S[793]), N.rods, ref S[794]), N.forEach, ref S[795], J.F1((_85, r_258) => add_221(J.Get(r_258, N.pos, ref S[796]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_205, N.storm, ref S[797]), N.rods, ref S[798]), J.Get(r_258, N.i, ref S[799])))), default(Val))));
_ = J.M(J.Get(J.Get(G_204, N.prism, ref S[800]), N.lamps, ref S[801]), N.forEach, ref S[802], J.F1((_86, l_259) => add_221(J.Get(l_259, N.pos, ref S[803]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_205, N.prism, ref S[804]), N.lamps, ref S[805]), J.Get(l_259, N.i, ref S[806])))), default(Val))));
_ = J.M(J.Get(J.Get(G_204, N.echo, ref S[807]), N.lamps, ref S[808]), N.forEach, ref S[809], J.F1((_87, l_260) => add_221(J.Get(l_260, N.pos, ref S[810]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_205, N.echo, ref S[811]), N.lamps, ref S[812]), J.Get(l_260, N.i, ref S[813])))), default(Val))));
_ = J.M(J.Get(J.Get(G_204, N.cap, ref S[814]), N.lamps, ref S[815]), N.forEach, ref S[816], J.F1((_88, l_261) => add_221(J.Get(l_261, N.pos, ref S[817]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_205, N.cap, ref S[818]), N.lamps, ref S[819]), J.Get(l_261, N.i, ref S[820])))), default(Val))));
_ = J.M(J.Get(J.Get(G_204, N.bub, ref S[821]), N.lamps, ref S[822]), N.forEach, ref S[823], J.F1((_89, l_262) => add_221(J.Get(l_262, N.pos, ref S[824]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_205, N.bub, ref S[825]), N.lamps, ref S[826]), J.Get(l_262, N.pearl, ref S[827])))), default(Val))));
_ = J.M(J.Get(J.Get(G_204, N.tee, ref S[828]), N.lamps, ref S[829]), N.forEach, ref S[830], J.F1((_90, l_263) => add_221(J.Get(l_263, N.pos, ref S[831]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_205, N.tee, ref S[832]), N.lamps, ref S[833]), J.Get(l_263, N.i, ref S[834])))), default(Val))));
_ = J.M(J.Get(J.Get(G_204, N.roll, ref S[835]), N.gongs, ref S[836]), N.forEach, ref S[837], J.F1((_91, g_264) => add_221(J.Get(g_264, N.pos, ref S[838]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_205, N.roll, ref S[839]), N.gongs, ref S[840]), J.Get(g_264, N.i, ref S[841])))), default(Val))));
{ Arr t68 = J.Walk(J.Get(G_204, N.heartOf, ref S[842])); for (int it68 = 0; it68 < t68.n; it68++) { string id_265 = J.S(t68.a[it68]);
{ Val h_266 = J.GetK(J.Get(G_204, N.heartOf, ref S[843]), id_265);
if (J.T((J.NN(out Val t69, h_266) ? J.Get(t69, N.pos, ref S[844]) : default(Val)))) { _ = add_221(J.Get(h_266, N.pos, ref S[845]), "heart", (Val)(!!J.T(J.GetK(s_205, J.Get(J.GetK(I_206, id_265), N.flag, ref S[846])))), default(Val));
}
} } }
{ Arr t70 = J.It(J.Get(J.Get(G_204, N.guardians, ref S[847]), N.all, ref S[848])); for (int it70 = 0; it70 < t70.n; it70++) { Val g_267 = t70.a[it70];
{ if (J.T(J.GetK(s_205, (J.NN(out Val t71, J.GetK(I_206, J.Get(g_267, N.isle, ref S[849]))) ? J.Get(t71, N.flag, ref S[850]) : default(Val))))) { _ = add_221(J.Get(g_267, N.home, ref S[851]), "guard", J.Get(g_267, N.dead, ref S[852]), default(Val));
}
} } }
{ Arr t72 = J.It(J.Get(J.Get(G_204, N.quests, ref S[853]), N.all, ref S[854])); for (int it72 = 0; it72 < t72.n; it72++) { Val b_268 = t72.a[it72];
{ if (!J.T(J.Get(b_268, N.taken, ref S[855]))) { _ = add_221(J.Get(b_268, N.pos, ref S[856]), "bloom", (Val)(false), default(Val));
}
} } }
{ Arr t73 = J.It(J.Get(G_204, N.caches, ref S[857])); for (int it73 = 0; it73 < t73.n; it73++) { Val c_269 = t73.a[it73];
{ if (!J.T(J.GetK(J.Get(s_205, N.caches, ref S[858]), J.Get(c_269, N.to, ref S[859])))) { _ = add_221(J.Get(c_269, N.pos, ref S[860]), "cache", (Val)(false), default(Val));
}
} } }
{ Arr t74 = J.Walk(J.Get(G_204, N.wisps, ref S[861])); for (int it74 = 0; it74 < t74.n; it74++) { string k_270 = J.S(t74.a[it74]);
{ if (!J.T(J.M(J.Get(s_205, N.wisps, ref S[862]), N.includes, ref S[863], k_270))) { _ = add_221(J.Get(J.Get(J.GetK(J.Get(G_204, N.wisps, ref S[864]), k_270), N.obj, ref S[865]), N.position, ref S[866]), "wisp", (Val)(false), J.GetK(WISP_COL_21, k_270));
}
} } }
if (J.T(J.Get(G_204, N.ferryStone, ref S[867]))) { _ = add_221(J.O(L12, J.X(J.Get(G_204, N.ferryStone, ref S[868]), ref S[869]), J.Z(J.Get(G_204, N.ferryStone, ref S[870]), ref S[871])), "ferry", (Val)(false), default(Val));
}
if (J.T((J.NN(out Val t75, J.Get(G_204, N.voyage, ref S[872])) ? J.Get(J.Get(t75, N.ship, ref S[873]), N.visible, ref S[874]) : default(Val)))) { _ = add_221(J.Get(J.Get(J.Get(G_204, N.voyage, ref S[875]), N.ship, ref S[876]), N.position, ref S[877]), "ship", (Val)(false), default(Val));
}
if (J.T(J.Get(G_204, N.keeper, ref S[878]))) { _ = add_221(J.Get(J.Get(G_204, N.keeper, ref S[879]), N.pos, ref S[880]), "sable", (Val)(false), default(Val));
}
if (J.T((J.NN(out Val t76, J.Get(G_204, N.ray, ref S[881])) ? J.M(t76, N.mapMark, ref S[882]) : default(Val)))) { _ = add_221(J.M(J.Get(G_204, N.ray, ref S[883]), N.mapMark, ref S[884]), "ray", (Val)(false), default(Val));
}
if ((J.T((J.NN(out Val t77, J.Get(s_205, N.tower, ref S[885])) ? J.Get(t77, N.done, ref S[886]) : default(Val))) && J.T(J.Get(G_204, N.missions, ref S[887])))) { Val M_271 = J.Get(G_204, N.missions, ref S[888]);
{ Arr t78 = J.Walk(J.Get(M_271, N.tokens, ref S[889])); for (int it78 = 0; it78 < t78.n; it78++) { string id_272 = J.S(t78.a[it78]);
{ if (!J.T((J.NN(out Val t79, J.Get(M_271, N.open, ref S[890])) ? J.CS(t79, M_271, id_272) : default(Val)))) { continue;
}
if (!J.T(J.M(M_271, N.done, ref S[891], id_272, "tokens"))) { _ = J.M(J.GetK(J.Get(M_271, N.tokens, ref S[892]), id_272), N.forEach, ref S[893], J.F1((_92, t_273) => (J.T(out Val t80, (Val)(!J.T(J.Get(t_273, N.got, ref S[894])))) ? add_221(J.Get(t_273, N.p, ref S[895]), "shard", (Val)(false), default(Val)) : t80)));
}
if (!J.T(J.M(M_271, N.done, ref S[896], id_272, "stones"))) { _ = J.M(J.GetK(J.Get(M_271, N.stones, ref S[897]), id_272), N.forEach, ref S[898], J.F1((_93, t_274) => (J.T(out Val t81, (Val)(!J.T(J.Get(t_274, N.broken, ref S[899])))) ? add_221(J.Get(t_274, N.p, ref S[900]), "shard", (Val)(false), default(Val)) : t81)));
}
if ((!J.T(J.M(M_271, N.done, ref S[901], id_272, "chief")) && J.T(J.GetK(J.Get(M_271, N.chiefAt, ref S[902]), id_272)))) { _ = add_221(J.GetK(J.Get(M_271, N.chiefAt, ref S[903]), id_272), "shard", (Val)(false), default(Val));
}
} } }
}
if ((J.T((J.NN(out Val t82, J.Get(s_205, N.spin, ref S[904])) ? J.Get(t82, N.done, ref S[905]) : default(Val))) && J.T(J.Get(G_204, N.sparks, ref S[906])))) { { Arr t83 = J.It(J.Get(G_204, N.sparks, ref S[907])); for (int it83 = 0; it83 < t83.n; it83++) { Val sp_275 = t83.a[it83];
{ if ((!J.T(J.Get(sp_275, N.taken, ref S[908])) && !J.T((J.NN(out Val t84, J.Get(s_205, N.sparks, ref S[909])) ? J.GetK(t84, J.Get(sp_275, N.id, ref S[910])) : default(Val))))) { _ = add_221(J.Get(sp_275, N.pos, ref S[911]), "spark", (Val)(false), default(Val));
}
} } }
}
Val nx_222 = J.M(self, N.next, ref S[912]);
if ((J.T((J.NN(out Val t85, nx_222) ? J.Get(t85, N.at, ref S[913]) : default(Val))) && J.Eq(J.C(worldOfLevel_15, J.M(self, N.near, ref S[914], J.Get(nx_222, N.at, ref S[915]))), J.Get(self, N.world, ref S[916])))) { _ = add_221(J.Get(nx_222, N.at, ref S[917]), "next", (Val)(false), default(Val));
}
_ = J.Set(self, N.marks, ref S[918], mk_220);
{ Arr t86 = J.It(mk_220); for (int it86 = 0; it86 < t86.n; it86++) { Val m_276 = t86.a[it86];
{ if (((((J.Xn(m_276, ref S[921]) < J.Gn(L_211, N.x0, ref S[922])) || (J.Xn(m_276, ref S[925]) > J.Gn(L_211, N.x1, ref S[926]))) || (J.Zn(m_276, ref S[929]) < J.Gn(L_211, N.z0, ref S[930]))) || (J.Zn(m_276, ref S[933]) > J.Gn(L_211, N.z1, ref S[934])))) { continue;
}
_ = J.M(self, N.mark, ref S[935], ctx_212, X_216(J.Xn(m_276, ref S[936])), Z_217(J.Zn(m_276, ref S[937])), m_276, u_218, pulse_219);
} } }
_ = J.Set(ctx_212, N.textAlign, ref S[938], "center");
_ = J.Set(ctx_212, N.textBaseline, ref S[939], "middle");
_ = J.Set(ctx_212, N.lineJoin, ref S[940], "round");
{ Arr t87 = J.It(J.Get(L_211, N.isl, ref S[941])); for (int it87 = 0; it87 < t87.n; it87++) { Val i_277 = t87.a[it87];
{ Val lv_278 = M_world.LEVEL_OF_125(J.Get(i_277, N.id, ref S[942]));
if (((J.T(J.M(lv_278, N.startsWith, ref S[943], "road-")) || ((J.N(J.Get(i_277, N.R, ref S[945])) < 10d) && !J.Eq(J.Get(i_277, N.id, ref S[946]), (Val)("keep")))) || J.Eq(J.Get(i_277, N.id, ref S[947]), (Val)("arena")))) { continue;
}
Val name_279 = (J.T(out Val t88, J.GetK(LABEL_18, J.Get(i_277, N.id, ref S[948]))) ? t88 : (J.T(out Val t89, J.GetK(I_206, J.Get(i_277, N.id, ref S[949]))) ? J.Get(J.GetK(I_206, J.Get(i_277, N.id, ref S[950])), N.name, ref S[951]) : t89));
if (!J.T(name_279)) { continue;
}
bool big_280 = ((J.N(J.Get(i_277, N.R, ref S[954])) * J.N((J.T(out Val t91, J.Get(i_277, N.S, ref S[955])) ? t91 : (Val)(1d)))) > 30d);
double y_281 = Z_217((J.Gn(i_277, N.cz, ref S[956]) - ((J.N(J.Get(i_277, N.R, ref S[957])) * J.N((J.T(out Val t92, J.Get(i_277, N.S, ref S[958])) ? t92 : (Val)(1d)))) * 0.55d)));
_ = J.Set(ctx_212, N.font, ref S[959], string.Concat(J.S(((big_280 ? 2.6d : 2d) * u_218)), "px Alegreya, Georgia, serif"));
_ = J.Set(ctx_212, N.lineWidth, ref S[960], (u_218 * 0.6d));
_ = J.Set(ctx_212, N.strokeStyle, ref S[961], "rgba(8,10,22,.85)");
_ = J.M(ctx_212, N.strokeText, ref S[962], name_279, X_216(J.Gn(i_277, N.cx, ref S[963])), y_281);
_ = J.Set(ctx_212, N.fillStyle, ref S[968], (((J.T(J.GetK(s_205, (J.NN(out Val t93, J.GetK(I_206, J.Get(i_277, N.id, ref S[964]))) ? J.Get(t93, N.flag, ref S[965]) : default(Val)))) || J.Eq(J.Get(i_277, N.id, ref S[966]), (Val)("home"))) || J.Eq(J.Get(i_277, N.id, ref S[967]), (Val)("keep"))) ? "#ffe7b0" : "#c9cfe0"));
_ = J.M(ctx_212, N.fillText, ref S[969], name_279, X_216(J.Gn(i_277, N.cx, ref S[970])), y_281);
} } }
if (J.Eq(J.C(worldOfLevel_15, J.Get(G_204, N.level, ref S[971])), J.Get(self, N.world, ref S[972]))) { Val p_282 = J.Get(J.Get(G_204, N.player, ref S[973]), N.pos, ref S[974]);
Val yw_283 = (J.NN(out Val t94, (J.NN(out Val t95, J.Get(Lib.g_window, N.__cam, ref S[975])) ? J.Get(t95, N.yaw, ref S[976]) : default(Val))) ? t94 : J.Get(J.Get(G_204, N.player, ref S[977]), N.yaw, ref S[978]));
double f_284 = Lib.Atan2((-Lib.Sin(J.N(yw_283))), Lib.Cos(J.N(yw_283)));
_ = J.M(ctx_212, N.save, ref S[979]);
_ = J.M(ctx_212, N.translate, ref S[980], X_216(J.Xn(p_282, ref S[981])), Z_217(J.Zn(p_282, ref S[982])));
_ = J.M(ctx_212, N.rotate, ref S[983], f_284);
_ = J.M(ctx_212, N.beginPath, ref S[984]);
_ = J.M(ctx_212, N.arc, ref S[985], 0d, 0d, (u_218 * (2.2d + (pulse_219 * 0.6d))), 0d, 7d);
_ = J.Set(ctx_212, N.fillStyle, ref S[986], "rgba(255,230,150,.18)");
_ = J.M(ctx_212, N.fill, ref S[987]);
_ = J.M(ctx_212, N.beginPath, ref S[988]);
_ = J.M(ctx_212, N.moveTo, ref S[989], 0d, ((-u_218) * 1.8d));
_ = J.M(ctx_212, N.lineTo, ref S[990], (u_218 * 1.15d), (u_218 * 1.2d));
_ = J.M(ctx_212, N.lineTo, ref S[991], 0d, (u_218 * 0.55d));
_ = J.M(ctx_212, N.lineTo, ref S[992], ((-u_218) * 1.15d), (u_218 * 1.2d));
_ = J.M(ctx_212, N.closePath, ref S[993]);
_ = J.Set(ctx_212, N.fillStyle, ref S[994], "#ffd36a");
_ = J.Set(ctx_212, N.strokeStyle, ref S[995], "#1a1206");
_ = J.Set(ctx_212, N.lineWidth, ref S[996], (u_218 * 0.3d));
_ = J.M(ctx_212, N.fill, ref S[997]);
_ = J.M(ctx_212, N.stroke, ref S[998]);
_ = J.M(ctx_212, N.restore, ref S[999]);
}
if ((!J.T(J.Get(self, N.side, ref S[1000])) || !J.Eq(J.Get(self, N.side, ref S[1001]), J.Add(J.Get(self, N.world, ref S[1002]), J.Get(self, N.lastKey, ref S[1003]))))) { _ = J.M(self, N.drawSide, ref S[1004]);
}
return default(Val);
}
public static Val Atlas_23_mark(Val self, Val ctx_285, Val x_286, Val y_287, Val m_288, Val u_289, Val pulse_290) { _ = J.M(ctx_285, N.save, ref S[1005]);
_ = J.M(ctx_285, N.translate, ref S[1006], x_286, y_287);
_ = J.Set(ctx_285, N.lineWidth, ref S[1007], (J.N(u_289) * 0.28d));
if (J.Eq(J.Get(m_288, N.kind, ref S[1008]), (Val)("lamp"))) { _ = J.M(ctx_285, N.beginPath, ref S[1009]);
_ = J.M(ctx_285, N.arc, ref S[1010], 0d, 0d, (J.N(u_289) * 0.95d), 0d, 7d);
if (J.T(J.Get(m_288, N.done, ref S[1011]))) { _ = J.Set(ctx_285, N.fillStyle, ref S[1012], "#ffc24a");
_ = J.M(ctx_285, N.fill, ref S[1013]);
_ = J.Set(ctx_285, N.strokeStyle, ref S[1014], "#3a2205");
_ = J.M(ctx_285, N.stroke, ref S[1015]);
} else { _ = J.Set(ctx_285, N.strokeStyle, ref S[1016], string.Concat("rgba(255,255,255,", J.S((0.55d + (J.N(pulse_290) * 0.45d))), ")"));
_ = J.Set(ctx_285, N.lineWidth, ref S[1017], (J.N(u_289) * 0.4d));
_ = J.M(ctx_285, N.stroke, ref S[1018]);
_ = J.Set(ctx_285, N.fillStyle, ref S[1019], "rgba(10,14,30,.6)");
_ = J.M(ctx_285, N.fill, ref S[1020]);
}
} else if (J.Eq(J.Get(m_288, N.kind, ref S[1021]), (Val)("heart"))) { double r_291 = (J.N(u_289) * 1.5d);
_ = J.M(ctx_285, N.beginPath, ref S[1022]);
_ = J.M(ctx_285, N.moveTo, ref S[1023], 0d, (-r_291));
_ = J.M(ctx_285, N.lineTo, ref S[1024], (r_291 * 0.7d), 0d);
_ = J.M(ctx_285, N.lineTo, ref S[1025], 0d, r_291);
_ = J.M(ctx_285, N.lineTo, ref S[1026], ((-r_291) * 0.7d), 0d);
_ = J.M(ctx_285, N.closePath, ref S[1027]);
_ = J.Set(ctx_285, N.fillStyle, ref S[1029], (J.T(J.Get(m_288, N.done, ref S[1028])) ? "#fff0b0" : "rgba(150,160,190,.9)"));
_ = J.Set(ctx_285, N.strokeStyle, ref S[1031], (J.T(J.Get(m_288, N.done, ref S[1030])) ? "#a06a10" : "#1a2034"));
_ = J.M(ctx_285, N.fill, ref S[1032]);
_ = J.M(ctx_285, N.stroke, ref S[1033]);
} else if (J.Eq(J.Get(m_288, N.kind, ref S[1034]), (Val)("spark"))) { _ = J.Set(ctx_285, N.fillStyle, ref S[1035], "#ffb8e0");
_ = J.Set(ctx_285, N.strokeStyle, ref S[1036], "#3a1030");
_ = J.M(ctx_285, N.beginPath, ref S[1037]);
{ double k_292 = 0d;
for (; (k_292 < 8d); k_292++) { { double a_293 = (k_292 * 0.7854d);
double r_294 = (J.T((k_292 % 2d)) ? (J.N(u_289) * 0.3d) : (J.N(u_289) * 0.75d));
_ = J.M(ctx_285, N.lineTo, ref S[1038], (Lib.Cos(a_293) * r_294), (Lib.Sin(a_293) * r_294));
} } }
_ = J.M(ctx_285, N.closePath, ref S[1039]);
_ = J.M(ctx_285, N.fill, ref S[1040]);
_ = J.M(ctx_285, N.stroke, ref S[1041]);
} else if (J.Eq(J.Get(m_288, N.kind, ref S[1042]), (Val)("bloom"))) { _ = J.Set(ctx_285, N.fillStyle, ref S[1043], "#ff8fc0");
_ = J.Set(ctx_285, N.strokeStyle, ref S[1044], "#3a1024");
{ double k_295 = 0d;
for (; (k_295 < 5d); k_295++) { { double a_296 = (k_295 * 1.2566d);
_ = J.M(ctx_285, N.beginPath, ref S[1045]);
_ = J.M(ctx_285, N.arc, ref S[1046], ((Lib.Cos(a_296) * J.N(u_289)) * 0.55d), ((Lib.Sin(a_296) * J.N(u_289)) * 0.55d), (J.N(u_289) * 0.42d), 0d, 7d);
_ = J.M(ctx_285, N.fill, ref S[1047]);
} } }
_ = J.M(ctx_285, N.beginPath, ref S[1048]);
_ = J.M(ctx_285, N.arc, ref S[1049], 0d, 0d, (J.N(u_289) * 0.3d), 0d, 7d);
_ = J.Set(ctx_285, N.fillStyle, ref S[1050], "#ffe28a");
_ = J.M(ctx_285, N.fill, ref S[1051]);
} else if (J.Eq(J.Get(m_288, N.kind, ref S[1052]), (Val)("wisp"))) { _ = J.M(ctx_285, N.beginPath, ref S[1053]);
_ = J.M(ctx_285, N.arc, ref S[1054], 0d, 0d, (J.N(u_289) * (0.9d + (J.N(pulse_290) * 0.35d))), 0d, 7d);
_ = J.Set(ctx_285, N.fillStyle, ref S[1056], J.Get(m_288, N.col, ref S[1055]));
_ = J.Set(ctx_285, N.shadowColor, ref S[1058], J.Get(m_288, N.col, ref S[1057]));
_ = J.Set(ctx_285, N.shadowBlur, ref S[1059], (J.N(u_289) * 2d));
_ = J.M(ctx_285, N.fill, ref S[1060]);
} else if (J.Eq(J.Get(m_288, N.kind, ref S[1061]), (Val)("cache"))) { _ = J.Set(ctx_285, N.fillStyle, ref S[1062], "#c88a4a");
_ = J.Set(ctx_285, N.strokeStyle, ref S[1063], "#2a1606");
_ = J.M(ctx_285, N.fillRect, ref S[1064], ((-J.N(u_289)) * 0.8d), ((-J.N(u_289)) * 0.55d), (J.N(u_289) * 1.6d), (J.N(u_289) * 1.1d));
_ = J.M(ctx_285, N.strokeRect, ref S[1065], ((-J.N(u_289)) * 0.8d), ((-J.N(u_289)) * 0.55d), (J.N(u_289) * 1.6d), (J.N(u_289) * 1.1d));
} else if (J.Eq(J.Get(m_288, N.kind, ref S[1066]), (Val)("guard"))) { _ = J.M(ctx_285, N.beginPath, ref S[1067]);
_ = J.M(ctx_285, N.arc, ref S[1068], 0d, 0d, (J.N(u_289) * 1.2d), 0d, 7d);
_ = J.Set(ctx_285, N.fillStyle, ref S[1070], (J.T(J.Get(m_288, N.done, ref S[1069])) ? "#9fe0a0" : "#e0504a"));
_ = J.Set(ctx_285, N.strokeStyle, ref S[1071], "#1a0a0a");
_ = J.M(ctx_285, N.fill, ref S[1072]);
_ = J.M(ctx_285, N.stroke, ref S[1073]);
_ = J.Set(ctx_285, N.fillStyle, ref S[1074], "#1a0a0a");
_ = J.Set(ctx_285, N.font, ref S[1075], string.Concat("bold ", J.S((J.N(u_289) * 1.5d)), "px sans-serif"));
_ = J.Set(ctx_285, N.textAlign, ref S[1076], "center");
_ = J.Set(ctx_285, N.textBaseline, ref S[1077], "middle");
_ = J.M(ctx_285, N.fillText, ref S[1078], (J.T(J.Get(m_288, N.done, ref S[1079])) ? "✓" : "!"), 0d, (J.N(u_289) * 0.1d));
} else if (J.Eq(J.Get(m_288, N.kind, ref S[1080]), (Val)("ferry"))) { _ = J.M(ctx_285, N.beginPath, ref S[1081]);
_ = J.M(ctx_285, N.arc, ref S[1082], 0d, 0d, (J.N(u_289) * 1d), 0d, 7d);
_ = J.Set(ctx_285, N.fillStyle, ref S[1083], "#7fe6ff");
_ = J.Set(ctx_285, N.strokeStyle, ref S[1084], "#0a2a34");
_ = J.M(ctx_285, N.fill, ref S[1085]);
_ = J.M(ctx_285, N.stroke, ref S[1086]);
} else if (J.Eq(J.Get(m_288, N.kind, ref S[1087]), (Val)("ship"))) { _ = J.Set(ctx_285, N.fillStyle, ref S[1088], "#e8d2a0");
_ = J.Set(ctx_285, N.strokeStyle, ref S[1089], "#2a1a08");
_ = J.M(ctx_285, N.beginPath, ref S[1090]);
_ = J.M(ctx_285, N.moveTo, ref S[1091], ((-J.N(u_289)) * 1.4d), ((-J.N(u_289)) * 0.2d));
_ = J.M(ctx_285, N.lineTo, ref S[1092], (J.N(u_289) * 1.4d), ((-J.N(u_289)) * 0.2d));
_ = J.M(ctx_285, N.lineTo, ref S[1093], (J.N(u_289) * 0.9d), (J.N(u_289) * 0.8d));
_ = J.M(ctx_285, N.lineTo, ref S[1094], ((-J.N(u_289)) * 0.9d), (J.N(u_289) * 0.8d));
_ = J.M(ctx_285, N.closePath, ref S[1095]);
_ = J.M(ctx_285, N.fill, ref S[1096]);
_ = J.M(ctx_285, N.stroke, ref S[1097]);
_ = J.M(ctx_285, N.beginPath, ref S[1098]);
_ = J.M(ctx_285, N.moveTo, ref S[1099], 0d, ((-J.N(u_289)) * 0.2d));
_ = J.M(ctx_285, N.lineTo, ref S[1100], 0d, ((-J.N(u_289)) * 1.6d));
_ = J.M(ctx_285, N.lineTo, ref S[1101], (J.N(u_289) * 0.9d), ((-J.N(u_289)) * 0.5d));
_ = J.M(ctx_285, N.closePath, ref S[1102]);
_ = J.M(ctx_285, N.fill, ref S[1103]);
_ = J.M(ctx_285, N.stroke, ref S[1104]);
} else if (J.Eq(J.Get(m_288, N.kind, ref S[1105]), (Val)("ray"))) { _ = J.Set(ctx_285, N.fillStyle, ref S[1106], "#5fd0ff");
_ = J.Set(ctx_285, N.strokeStyle, ref S[1107], "#06202c");
_ = J.M(ctx_285, N.beginPath, ref S[1108]);
_ = J.M(ctx_285, N.moveTo, ref S[1109], 0d, ((-J.N(u_289)) * 0.8d));
_ = J.M(ctx_285, N.quadraticCurveTo, ref S[1110], (J.N(u_289) * 1.2d), ((-J.N(u_289)) * 0.5d), (J.N(u_289) * 1.7d), (J.N(u_289) * 0.5d));
_ = J.M(ctx_285, N.quadraticCurveTo, ref S[1111], (J.N(u_289) * 0.6d), (J.N(u_289) * 0.2d), 0d, (J.N(u_289) * 0.9d));
_ = J.M(ctx_285, N.quadraticCurveTo, ref S[1112], ((-J.N(u_289)) * 0.6d), (J.N(u_289) * 0.2d), ((-J.N(u_289)) * 1.7d), (J.N(u_289) * 0.5d));
_ = J.M(ctx_285, N.quadraticCurveTo, ref S[1113], ((-J.N(u_289)) * 1.2d), ((-J.N(u_289)) * 0.5d), 0d, ((-J.N(u_289)) * 0.8d));
_ = J.M(ctx_285, N.fill, ref S[1114]);
_ = J.M(ctx_285, N.stroke, ref S[1115]);
} else if (J.Eq(J.Get(m_288, N.kind, ref S[1116]), (Val)("next"))) { double r_297 = (J.N(u_289) * (1.7d + (J.N(pulse_290) * 0.5d)));
_ = J.M(ctx_285, N.beginPath, ref S[1117]);
{ double k_298 = 0d;
for (; (k_298 < 10d); k_298++) { { double a_299 = (((k_298 * Math.PI) / 5d) - (Math.PI / 2d));
double q_300 = (J.T((k_298 % 2d)) ? (r_297 * 0.45d) : r_297);
_ = J.M(ctx_285, N.lineTo, ref S[1118], (Lib.Cos(a_299) * q_300), (Lib.Sin(a_299) * q_300));
} } }
_ = J.M(ctx_285, N.closePath, ref S[1119]);
_ = J.Set(ctx_285, N.fillStyle, ref S[1120], "#ffe680");
_ = J.Set(ctx_285, N.shadowColor, ref S[1121], "#ffd040");
_ = J.Set(ctx_285, N.shadowBlur, ref S[1122], (J.N(u_289) * 2.5d));
_ = J.M(ctx_285, N.fill, ref S[1123]);
_ = J.Set(ctx_285, N.shadowBlur, ref S[1124], 0d);
_ = J.Set(ctx_285, N.strokeStyle, ref S[1125], "#3a2a00");
_ = J.M(ctx_285, N.stroke, ref S[1126]);
} else if (J.Eq(J.Get(m_288, N.kind, ref S[1127]), (Val)("shard"))) { double r_301 = (J.N(u_289) * 0.9d);
_ = J.M(ctx_285, N.beginPath, ref S[1128]);
{ double k_302 = 0d;
for (; (k_302 < 8d); k_302++) { { double a_303 = ((k_302 * Math.PI) / 4d);
double q_304 = (J.T((k_302 % 2d)) ? (r_301 * 0.4d) : r_301);
_ = J.M(ctx_285, N.lineTo, ref S[1129], (Lib.Cos(a_303) * q_304), (Lib.Sin(a_303) * q_304));
} } }
_ = J.M(ctx_285, N.closePath, ref S[1130]);
_ = J.Set(ctx_285, N.fillStyle, ref S[1131], "#ffe27a");
_ = J.Set(ctx_285, N.strokeStyle, ref S[1132], "#3a2a05");
_ = J.M(ctx_285, N.fill, ref S[1133]);
_ = J.M(ctx_285, N.stroke, ref S[1134]);
} else if (J.Eq(J.Get(m_288, N.kind, ref S[1135]), (Val)("sable"))) { _ = J.M(ctx_285, N.beginPath, ref S[1136]);
_ = J.M(ctx_285, N.arc, ref S[1137], 0d, 0d, (J.N(u_289) * 0.8d), 0d, 7d);
_ = J.Set(ctx_285, N.fillStyle, ref S[1138], "#ffd98a");
_ = J.Set(ctx_285, N.strokeStyle, ref S[1139], "#2a1a06");
_ = J.M(ctx_285, N.fill, ref S[1140]);
_ = J.M(ctx_285, N.stroke, ref S[1141]);
}












_ = J.M(ctx_285, N.restore, ref S[1142]);
return default(Val);
}
public static Val Atlas_23_drawSide(Val self) { Val s_306 = default(Val);
Val I_307 = default(Val);
Val G_305 = J.Get(self, N.G, ref S[1143]);
s_306 = J.Get(G_305, N.state, ref S[1144]);
I_307 = J.Get(self, N.ISLE, ref S[1145]);
bool here_308 = J.Eq(J.C(worldOfLevel_15, J.Get(G_305, N.level, ref S[1146])), J.Get(self, N.world, ref S[1147]));
_ = J.Set(self, N.side, ref S[1150], J.Add(J.Get(self, N.world, ref S[1148]), J.Get(self, N.lastKey, ref S[1149])));
_ = J.Set(__12("atlas-title"), N.textContent, ref S[1152], J.GetK(WORLD_NAME_13, J.Get(self, N.world, ref S[1151])));
Val isles_309 = J.M(Lib.Object_keys(I_307), N.filter, ref S[1153], J.F1((_96, id_315) => (Val)(J.Eq(J.C(worldOfLevel_15, id_315), J.Get(self, N.world, ref S[1154])))));
double awake_310 = J.Len(J.M(isles_309, N.filter, ref S[1155], J.F1((_97, id_316) => J.GetK(s_306, J.Get(J.GetK(I_307, id_316), N.flag, ref S[1156])))));
_ = J.Set(__12("atlas-sub"), N.innerHTML, ref S[1157], string.Concat("Hearts awake &nbsp;", J.S(awake_310), " / ", J.S(J.Len(isles_309))));
Val g_311 = (J.T(out Val t98, (Val)(here_308)) ? J.M(self, N.goals, ref S[1158], J.Get(G_305, N.level, ref S[1159])) : t98);
_ = J.Set(__12("atlas-list"), N.innerHTML, ref S[1167], (J.T(g_311) ? (string.Concat("<div class=\"tk-title\">You are on ", J.S(J.Get(g_311, N.title, ref S[1160])), "</div>") + J.S(J.M(self, N.rowsHtml, ref S[1161], g_311))) : ("<div class=\"tk-title\">Still asleep</div>" + J.S((J.T(out Val t100, J.M(J.M(J.M(isles_309, N.filter, ref S[1162], J.F1((_98, id_317) => (Val)(!J.T(J.GetK(s_306, J.Get(J.GetK(I_307, id_317), N.flag, ref S[1163])))))), N.map, ref S[1164], J.F1((_99, id_318) => (Val)(string.Concat("<div class=\"tk-row\"><i></i><b>", J.S(J.Get(J.GetK(I_307, id_318), N.name, ref S[1165])), "</b></div>")))), N.join, ref S[1166], "")) ? t100 : (Val)("<div class=\"tk-row done\"><i>&#10003;</i><b>All awake</b></div>"))))));
Val nx_312 = J.M(self, N.next, ref S[1168]);
if (J.T(nx_312)) { _ = J.Set(J.Tmp(out Val t101, __12("atlas-list")), N.innerHTML, ref S[1171], J.Add(J.Get(t101, N.innerHTML, ref S[1169]), (Val)(string.Concat("<div class=\"tk-next\"><span>Next</span>", J.S(J.Get(nx_312, N.t, ref S[1170])), "</div>"))));
}
Val key_313 = J.A(J.A("next", "Next"), J.A("lamp", "Goal"), J.A("lampdone", "Done"), J.A("heart", "Heartstone"), J.A("bloom", "Heart blossom trial"), J.A("spark", "Lost sparkling"), J.A("wisp", "Wisp to befriend"), J.A("cache", "Wayfarer's cache"), J.A("guard", "Guardian"), J.A("ship", "Sky-ship"), J.A("ferry", "Ferry stone"), J.A("sable", "Sable"), J.A("ray", "Loft the skyray"));
_ = J.Set(__12("atlas-key"), N.innerHTML, ref S[1174], J.M(J.M(key_313, N.map, ref S[1172], J.F1((_100, p100_0) => { Val k_319 = J.At(p100_0, 0d);
Val t_320 = J.At(p100_0, 1d);
return (Val)(string.Concat(new string[] { "<div class=\"key\"><canvas data-k=\"", J.S(k_319), "\" width=\"40\" height=\"40\"></canvas>", J.S(t_320), "</div>" })); })), N.join, ref S[1173], ""));
{ Arr t103 = J.It(J.M(__12("atlas-key"), N.querySelectorAll, ref S[1175], "canvas")); for (int it103 = 0; it103 < t103.n; it103++) { Val c_321 = t103.a[it103];
{ Val k_322 = J.Get(J.Get(c_321, N.dataset, ref S[1176]), N.k, ref S[1177]);
Val ctx_323 = J.M(c_321, N.getContext, ref S[1178], "2d");
_ = J.M(self, N.mark, ref S[1179], ctx_323, 20d, 20d, J.O(L17, (J.Eq(k_322, (Val)("lampdone")) ? (Val)("lamp") : k_322), J.Eq(k_322, (Val)("lampdone")), "#ff9a4a"), 8d, 1d);
} } }
bool more_314 = (J.Len(J.M(self, N.worldsKnown, ref S[1181])) > 1d);
_ = J.Set(__12("atlas-help"), N.innerHTML, ref S[1182], ((more_314 ? "<span class=\"btn\">LB</span> <span class=\"btn\">RB</span> other worlds &nbsp; " : "") + string.Concat("<span class=\"btn b\">B</span> or ", M_ui.VIEW_BTN_4, " close")));
return default(Val);
}
public static Val __12(string id_24) => J.M(Lib.g_document, N.getElementById, ref S[1183], id_24);
public static Val sum_22(Val a_25) => J.M((J.T(out Val t105, a_25) ? t105 : J.A()), N.reduce, ref S[1184], J.F2((_103, x_26, y_27) => J.Add(x_26, (Val)((J.T(y_27) ? 1d : 0d)))), 0d);
}
}

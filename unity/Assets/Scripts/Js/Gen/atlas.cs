// Written by unity/tools/translate from src/atlas.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_atlas {
static readonly Site[] S = new Site[1147];
static readonly Lit L0 = new Lit(N.wisp, N.cinder, N.rime, N.clock, N.tide, N.bloom, N.moon, N.dune, N.storm, N.prism, N.echo, N.cap, N.bub, N.tee, N.roll, N.ring, N.tind, N.weir, N.wool, N.trun, N.lode, N.slip, N.span, N.mum, N.gliss, N.sway, N.year, N.sun);
static readonly Lit L1 = new Lit(N.home, N.main, N.mist, N.gale, N.dusk, N.hush, N.cinder, N.cspout, N.craft, N.chollow, N.rime, N.clock, N.tide);
static readonly Lit L2 = new Lit(N.home, N.keep);
static readonly Lit L3 = new Lit(N.main, N.mist, N.gale, N.dusk, N.cinder, N.cspout, N.craft, N.chollow, N.rime, N.clock, N.tide, N.bloom, N.moon, N.dune, N.storm, N.prism, N.echo, N.cap, N.bub, N.tee, N.roll, N.ring, N.year, N.tind, N.weir, N.wool, N.trun, N.lode, N.slip, N.span, N.mum, N.gliss, N.sway);
static readonly Lit L4 = new Lit(N.home, N.main, N.mist);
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
worldOfLevel_15 = M_world.worldKey_159_v;
TINT_16 = J.O(L1, J.A(126d, 196d, 106d), J.A(140d, 206d, 92d), J.A(92d, 190d, 176d), J.A(184d, 216d, 138d), J.A(150d, 126d, 206d), J.A(200d, 184d, 232d), J.A(222d, 104d, 60d), J.A(230d, 132d, 64d), J.A(214d, 150d, 96d), J.A(200d, 92d, 70d), J.A(222d, 238d, 255d), J.A(204d, 162d, 96d), J.A(232d, 212d, 154d));
ROAD_TINT_17 = J.A(150d, 200d, 226d);
LABEL_18 = J.O(L2, "Lantern Rest", "Hall of Worlds");
TASK_19 = J.O(L3, "Light the braziers", "Wake the springs", "Ring the chimes", "Light the pyres", "Seal the ash vents", "Light the forges", "Ring the glass bells", "Douse the ember nests", "Light the watchfires", "Wind the clocks", "Sound the conch shrines", "Open the sunflowers", "Light the moon beacons", "Wake the sundials", "Strike the lightning rods", "Light the prism lamps", "Light the echo lamps", "Light the glowcaps", "Light the pearl lamps", "Light the brass lamps", "Ring the gongs", "Light the beacons", "Light the beacons", "Light the beacons", "Light the beacons", "Fill the folds", "Light the beacons", "Light the beacons", "Light the kilns", "Light the beacons", "Light the stage lanterns", "Light the frost lanterns", "Light the lanterns");
WISP_ON_20 = J.O(L4, J.A("ember"), J.A("gale", "terra"), J.A("tide"));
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
_ = row_37((Val)(string.Concat("Cross to ", J.S((J.T(out Val t1, (J.NN(out Val t2, J.GetK(I_35, to_46)) ? J.Get(t2, N.name, ref S[27]) : default(Val))) ? t1 : to_46)))), (Val)(((J.T(J.GetK(s_34, (J.NN(out Val t3, J.GetK(I_35, to_46)) ? J.Get(t3, N.flag, ref S[28]) : default(Val)))) || J.Eq(J.Get(s_34, N.checkpoint, ref S[29]), to_46)) ? 1d : 0d)), default(Val));
if (J.T(c_47)) { _ = row_37((Val)("Open the wayfarer's cache"), (Val)((J.T(J.GetK(J.Get(s_34, N.caches, ref S[30]), to_46)) ? 1d : 0d)), default(Val));
}
return J.O(L7, "Wind road", rows_36);
}
if (J.Eq(level_32, (Val)("spire"))) { Val sp_49 = (J.T(out Val t4, J.Get(s_34, N.spire, ref S[31])) ? t4 : (Val)J.O0());
_ = row_37((Val)("Light the three torches"), (Val)((J.T(J.Get(sp_49, N.f1, ref S[32])) ? 3d : J.Len(J.M(J.Get(J.Get(G_33, N.spire, ref S[33]), N.torches, ref S[34]), N.filter, ref S[35], J.F1((_5, c_50) => J.Get(c_50, N.lit, ref S[36])))))), 3d);
_ = row_37((Val)("Climb the saplings"), (Val)(((J.T(J.Get(sp_49, N.f3, ref S[37])) || (J.Yn(J.Get(J.Get(G_33, N.player, ref S[43]), N.pos, ref S[44]), ref S[45]) > (J.Gn(J.Get(G_33, N.spire, ref S[46]), N.y0, ref S[47]) + 26d))) ? 1d : 0d)), default(Val));
_ = row_37((Val)("Turn the three pinwheels"), (Val)((J.T(J.Get(sp_49, N.f3, ref S[48])) ? 3d : J.Len(J.M(J.Get(J.Get(G_33, N.spire, ref S[49]), N.wheels, ref S[50]), N.filter, ref S[51], J.F1((_6, c_51) => J.Get(c_51, N.lit, ref S[52])))))), 3d);
_ = row_37((Val)("Clear the crown and open the chest"), (Val)((J.T(J.Get(sp_49, N.done, ref S[53])) ? 1d : 0d)), default(Val));
return J.O(L7, "The Windward Spire", rows_36);
}
Val title_38 = (J.T(out Val t5, (J.T(out Val t6, J.GetK(LABEL_18, level_32)) ? t6 : (J.NN(out Val t7, J.GetK(I_35, level_32)) ? J.Get(t7, N.name, ref S[54]) : default(Val)))) ? t5 : (J.Eq(level_32, (Val)("sun")) ? (Val)("The Sun") : level_32));
{ Arr t8 = J.It((J.T(out Val t9, J.GetK(WISP_ON_20, level_32)) ? t9 : J.A())); for (int it8 = 0; it8 < t8.n; it8++) { Val k_52 = t8.a[it8];
{ _ = row_37((Val)(string.Concat("Befriend the ", J.S(J.Add(J.M(J.At(k_52, 0d), N.toUpperCase, ref S[55]), J.M(k_52, N.slice, ref S[56], 1d))), " wisp")), (Val)((J.T(J.M(J.Get(s_34, N.wisps, ref S[57]), N.includes, ref S[58], k_52)) ? 1d : 0d)), default(Val));
} } }
if (J.T(J.GetK(TASK_19, level_32))) { _ = row_37(J.GetK(TASK_19, level_32), J.M(self, N.lampsDone, ref S[59], level_32), 3d);
}
if (J.Eq(level_32, (Val)("hush"))) { _ = row_37((Val)("Climb to the top"), (Val)(((J.T(J.Get(s_34, N.heart3, ref S[60])) || !J.Eq(J.Get(J.Get(G_33, N.hush, ref S[61]), N.state, ref S[62]), (Val)("sleep"))) ? 1d : 0d)), default(Val));
_ = row_37((Val)("Light the four lamps"), (Val)((J.T(J.Get(s_34, N.heart3, ref S[63])) ? 4d : J.Len(J.M(J.Get(G_33, N.arenaLamps, ref S[64]), N.filter, ref S[65], J.F1((_7, l_53) => J.Get(l_53, N.lit, ref S[66])))))), 4d);
_ = row_37((Val)("Defeat the Hush"), (Val)((J.T(J.Get(s_34, N.heart3, ref S[67])) ? 1d : 0d)), default(Val));
} else if (J.T((J.NN(out Val t10, J.GetK(I_35, level_32)) ? J.Get(t10, N.flag, ref S[68]) : default(Val)))) { _ = row_37((Val)("Wake the heartstone"), (Val)((J.T(J.GetK(s_34, J.Get(J.GetK(I_35, level_32), N.flag, ref S[69]))) ? 1d : 0d)), default(Val));
}

Val gd_39 = (J.NN(out Val t11, J.Get(G_33, N.guardians, ref S[70])) ? J.M(J.Get(t11, N.all, ref S[71]), N.find, ref S[72], J.F1((_8, g_54) => (Val)(J.Eq(J.Get(g_54, N.isle, ref S[73]), level_32)))) : default(Val));
if (J.T(gd_39)) { _ = row_37((Val)(((J.T(J.GetK(s_34, J.Get(J.GetK(I_35, level_32), N.flag, ref S[74]))) || J.T(J.Get(gd_39, N.dead, ref S[75]))) ? string.Concat("Defeat ", J.S(J.Get(gd_39, N.name, ref S[76]))) : string.Concat("Or call out ", J.S(J.Get(gd_39, N.name, ref S[77]))))), (Val)((J.T(J.Get(gd_39, N.dead, ref S[78])) ? 1d : 0d)), default(Val));
}
if (((J.T(J.Get(G_33, N.story, ref S[79])) && J.T(J.GetK(s_34, (J.NN(out Val t12, J.GetK(I_35, level_32)) ? J.Get(t12, N.flag, ref S[80]) : default(Val))))) && J.T(J.GetK(M_story.PAGES_14, level_32)))) { _ = row_37((Val)("Read the page by the heartstone"), (Val)((J.T(J.GetK(J.Get(J.Get(J.Get(G_33, N.story, ref S[81]), N.S, ref S[82]), N.pages, ref S[83]), level_32)) ? 1d : 0d)), default(Val));
}
if ((J.Eq(level_32, (Val)("gale")) && J.T(J.Get(s_34, N.heart4, ref S[84])))) { _ = row_37((Val)("Meet Loft the skyray"), (Val)((J.T(J.Get(s_34, N.ray, ref S[85])) ? 1d : 0d)), default(Val));
}
if (J.Eq(level_32, (Val)("sun"))) { Val su_55 = (J.T(out Val t13, J.Get(s_34, N.sun, ref S[86])) ? t13 : (Val)J.O0());
_ = row_37((Val)("Light the three sun lamps"), J.M((J.T(out Val t14, J.Get(su_55, N.lamps, ref S[87])) ? t14 : J.A()), N.reduce, ref S[88], J.F2((_9, a_56, c_57) => J.Add(a_56, c_57)), 0d), 3d);
_ = row_37((Val)("Reach the core"), (Val)((J.T(J.Get(su_55, N.done, ref S[89])) ? 1d : 0d)), default(Val));
if (J.T(J.Get(su_55, N.done, ref S[90]))) { _ = row_37((Val)("Give the light back"), (Val)(((J.T(J.Get(su_55, N.given, ref S[91])) || J.T(J.Get(s_34, N.sunEnd, ref S[92]))) ? 1d : 0d)), default(Val));
}
}
{ Arr t15 = J.It((J.T(out Val t16, (J.NN(out Val t17, J.Get(G_33, N.missions, ref S[93])) ? J.M(t17, N.rows, ref S[94], level_32) : default(Val))) ? t16 : J.A())); for (int it15 = 0; it15 < t15.n; it15++) { Val m_58 = t15.a[it15];
{ _ = row_37(J.Get(m_58, N.t, ref S[95]), J.Get(m_58, N.n, ref S[96]), J.Get(m_58, N.of, ref S[97]));
} } }
Val t18 = J.M(J.Get(G_33, N.quests, ref S[98]), N.countOn, ref S[99], level_32);
Val ba_40 = J.At(t18, 0d);
Val bb_41 = J.At(t18, 1d);
if (J.T(bb_41)) { _ = row_37((Val)("Heart blossoms"), ba_40, bb_41);
}
Val sp_42 = J.M(J.Get(G_33, N.sparks, ref S[100]), N.filter, ref S[101], J.F1((_10, q_59) => (Val)(J.Eq(J.Get(q_59, N.isle, ref S[102]), level_32))));
if (J.T(J.Len(sp_42))) { _ = row_37((Val)("Sparklings"), (Val)(J.Len(J.M(sp_42, N.filter, ref S[103], J.F1((_11, q_60) => J.Get(q_60, N.taken, ref S[104]))))), J.Len(sp_42));
}
return J.O(L7, title_38, rows_36);
}
public static Val Atlas_23_lamps(Val self, Val id_61) { Val s_63 = default(Val);
Val I_64 = default(Val);
Val ci_65 = default(Val);
Val ex_66 = default(Val);
Val G_62 = J.Get(self, N.G, ref S[105]);
s_63 = J.Get(G_62, N.state, ref S[106]);
I_64 = J.Get(self, N.ISLE, ref S[107]);
if (J.T(J.GetK(J.Get(G_62, N.lampsOf, ref S[108]), id_61))) { return J.M(J.GetK(J.Get(G_62, N.lampsOf, ref S[109]), id_61), N.map, ref S[110], J.F2((_13, b_67, i_68) => J.O(L8, J.Get(b_67, N.pos, ref S[111]), !!J.T(J.GetK(J.GetK(s_63, J.Get(J.GetK(I_64, id_61), N.lampKey, ref S[112])), i_68)))));
}
if (J.Eq(id_61, (Val)("cinder"))) { return J.M(J.Get(J.Get(G_62, N.cinder, ref S[113]), N.vents, ref S[114]), N.map, ref S[115], J.F2((_14, v_69, i_70) => J.O(L8, J.Get(v_69, N.pos, ref S[116]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.cinder, ref S[117]), N.vents, ref S[118]), i_70)))));
}
ci_65 = J.GetK(J.O(L9, J.A(J.Get(J.Get(G_62, N.cisles, ref S[119]), N.forges, ref S[120]), "forge"), J.A(J.Get(J.Get(G_62, N.cisles, ref S[121]), N.bells, ref S[122]), "bells"), J.A(J.Get(J.Get(G_62, N.cisles, ref S[123]), N.nests, ref S[124]), "nests")), id_61);
if (J.T(ci_65)) { return J.M(J.At(ci_65, 0d), N.map, ref S[125], J.F2((_15, f_71, i_72) => J.O(L8, J.Get(f_71, N.pos, ref S[126]), !!J.T(J.GetK(J.GetK(J.Get(s_63, N.cisles, ref S[127]), J.At(ci_65, 1d)), i_72)))));
}
ex_66 = J.GetK(J.O(L10, J.A(J.Get(J.Get(G_62, N.rime, ref S[128]), N.fires, ref S[129]), "fires"), J.A(J.Get(J.Get(G_62, N.clock, ref S[130]), N.clocks, ref S[131]), "clocks"), J.A(J.Get(J.Get(G_62, N.tide, ref S[132]), N.shrines, ref S[133]), "shrines")), id_61);
if (J.Eq(id_61, (Val)("bub"))) { return J.M(J.Get(J.Get(G_62, N.bub, ref S[134]), N.lamps, ref S[135]), N.map, ref S[136], J.F1((_16, l_73) => J.O(L8, J.Get(l_73, N.pos, ref S[137]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.bub, ref S[138]), N.lamps, ref S[139]), J.Get(l_73, N.pearl, ref S[140]))))));
}
if (J.Eq(id_61, (Val)("tee"))) { return J.M(J.Get(J.Get(G_62, N.tee, ref S[141]), N.lamps, ref S[142]), N.map, ref S[143], J.F1((_17, l_74) => J.O(L8, J.Get(l_74, N.pos, ref S[144]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.tee, ref S[145]), N.lamps, ref S[146]), J.Get(l_74, N.i, ref S[147]))))));
}
if (J.Eq(id_61, (Val)("roll"))) { return J.M(J.Get(J.Get(G_62, N.roll, ref S[148]), N.gongs, ref S[149]), N.map, ref S[150], J.F1((_18, g_75) => J.O(L8, J.Get(g_75, N.pos, ref S[151]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.roll, ref S[152]), N.gongs, ref S[153]), J.Get(g_75, N.i, ref S[154]))))));
}
if (J.Eq(id_61, (Val)("ring"))) { return J.M(J.Get(J.Get(G_62, N.ring, ref S[155]), N.lamps, ref S[156]), N.map, ref S[157], J.F1((_19, l_76) => J.O(L8, J.Get(l_76, N.pos, ref S[158]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.ring, ref S[159]), N.lamps, ref S[160]), J.Get(l_76, N.i, ref S[161]))))));
}
if (J.Eq(id_61, (Val)("year"))) { return J.M(J.Get(J.Get(G_62, N.year, ref S[162]), N.lamps, ref S[163]), N.map, ref S[164], J.F1((_20, l_77) => J.O(L8, J.Get(l_77, N.pos, ref S[165]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.year, ref S[166]), N.lamps, ref S[167]), J.Get(l_77, N.i, ref S[168]))))));
}
if (J.Eq(id_61, (Val)("tind"))) { return J.M(J.Get(J.Get(G_62, N.tind, ref S[169]), N.lamps, ref S[170]), N.map, ref S[171], J.F1((_21, l_78) => J.O(L8, J.Get(l_78, N.pos, ref S[172]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.tind, ref S[173]), N.lamps, ref S[174]), J.Get(l_78, N.i, ref S[175]))))));
}
if (J.Eq(id_61, (Val)("weir"))) { return J.M(J.Get(J.Get(G_62, N.weir, ref S[176]), N.lamps, ref S[177]), N.map, ref S[178], J.F1((_22, l_79) => J.O(L8, J.Get(l_79, N.pos, ref S[179]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.weir, ref S[180]), N.lamps, ref S[181]), J.Get(l_79, N.i, ref S[182]))))));
}
if (J.Eq(id_61, (Val)("trun"))) { return J.M(J.Get(J.Get(G_62, N.trun, ref S[183]), N.lamps, ref S[184]), N.map, ref S[185], J.F1((_23, l_80) => J.O(L8, J.Get(l_80, N.pos, ref S[186]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.trun, ref S[187]), N.lamps, ref S[188]), J.Get(l_80, N.i, ref S[189]))))));
}
if (J.Eq(id_61, (Val)("lode"))) { return J.M(J.Get(J.Get(G_62, N.lode, ref S[190]), N.lamps, ref S[191]), N.map, ref S[192], J.F1((_24, l_81) => J.O(L8, J.Get(l_81, N.pos, ref S[193]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.lode, ref S[194]), N.lamps, ref S[195]), J.Get(l_81, N.i, ref S[196]))))));
}
if (J.Eq(id_61, (Val)("slip"))) { return J.M(J.Get(J.Get(G_62, N.slip, ref S[197]), N.lamps, ref S[198]), N.map, ref S[199], J.F1((_25, l_82) => J.O(L8, J.Get(l_82, N.pos, ref S[200]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.slip, ref S[201]), N.lamps, ref S[202]), J.Get(l_82, N.i, ref S[203]))))));
}
if (J.Eq(id_61, (Val)("span"))) { return J.M(J.Get(J.Get(G_62, N.span, ref S[204]), N.lamps, ref S[205]), N.map, ref S[206], J.F1((_26, l_83) => J.O(L8, J.Get(l_83, N.pos, ref S[207]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.span, ref S[208]), N.lamps, ref S[209]), J.Get(l_83, N.i, ref S[210]))))));
}
if (J.Eq(id_61, (Val)("mum"))) { return J.M(J.Get(J.Get(G_62, N.mum, ref S[211]), N.lamps, ref S[212]), N.map, ref S[213], J.F1((_27, l_84) => J.O(L8, J.Get(l_84, N.pos, ref S[214]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.mum, ref S[215]), N.lamps, ref S[216]), J.Get(l_84, N.i, ref S[217]))))));
}
if (J.Eq(id_61, (Val)("gliss"))) { return J.M(J.Get(J.Get(G_62, N.gliss, ref S[218]), N.lamps, ref S[219]), N.map, ref S[220], J.F1((_28, l_85) => J.O(L8, J.Get(l_85, N.pos, ref S[221]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.gliss, ref S[222]), N.lamps, ref S[223]), J.Get(l_85, N.i, ref S[224]))))));
}
if (J.Eq(id_61, (Val)("sway"))) { return J.M(J.Get(J.Get(G_62, N.sway, ref S[225]), N.lamps, ref S[226]), N.map, ref S[227], J.F1((_29, l_86) => J.O(L8, J.Get(l_86, N.pos, ref S[228]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.sway, ref S[229]), N.lamps, ref S[230]), J.Get(l_86, N.i, ref S[231]))))));
}
if (J.Eq(id_61, (Val)("wool"))) { return J.M(J.Get(J.Get(G_62, N.wool, ref S[232]), N.lamps, ref S[233]), N.map, ref S[234], J.F1((_30, l_87) => J.O(L8, J.Get(l_87, N.pos, ref S[235]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.wool, ref S[236]), N.lamps, ref S[237]), J.Get(l_87, N.i, ref S[238]))))));
}
if (J.Eq(id_61, (Val)("cap"))) { return J.M(J.Get(J.Get(G_62, N.cap, ref S[239]), N.lamps, ref S[240]), N.map, ref S[241], J.F1((_31, l_88) => J.O(L8, J.Get(l_88, N.pos, ref S[242]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.cap, ref S[243]), N.lamps, ref S[244]), J.Get(l_88, N.i, ref S[245]))))));
}
if (J.Eq(id_61, (Val)("echo"))) { return J.M(J.Get(J.Get(G_62, N.echo, ref S[246]), N.lamps, ref S[247]), N.map, ref S[248], J.F1((_32, l_89) => J.O(L8, J.Get(l_89, N.pos, ref S[249]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.echo, ref S[250]), N.lamps, ref S[251]), J.Get(l_89, N.i, ref S[252]))))));
}
if (J.Eq(id_61, (Val)("prism"))) { return J.M(J.Get(J.Get(G_62, N.prism, ref S[253]), N.lamps, ref S[254]), N.map, ref S[255], J.F1((_33, l_90) => J.O(L8, J.Get(l_90, N.pos, ref S[256]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.prism, ref S[257]), N.lamps, ref S[258]), J.Get(l_90, N.i, ref S[259]))))));
}
if (J.Eq(id_61, (Val)("storm"))) { return J.M(J.Get(J.Get(G_62, N.storm, ref S[260]), N.rods, ref S[261]), N.map, ref S[262], J.F1((_34, r_91) => J.O(L8, J.Get(r_91, N.pos, ref S[263]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.storm, ref S[264]), N.rods, ref S[265]), J.Get(r_91, N.i, ref S[266]))))));
}
if (J.Eq(id_61, (Val)("dune"))) { return J.M(J.Get(J.Get(G_62, N.dune, ref S[267]), N.dials, ref S[268]), N.map, ref S[269], J.F1((_35, d_92) => J.O(L8, J.Get(d_92, N.pos, ref S[270]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.dune, ref S[271]), N.dials, ref S[272]), J.Get(d_92, N.i, ref S[273]))))));
}
if (J.Eq(id_61, (Val)("moon"))) { return J.M(J.Get(J.Get(G_62, N.moon, ref S[274]), N.bridges, ref S[275]), N.map, ref S[276], J.F1((_36, b_93) => J.O(L8, J.Get(J.Get(b_93, N.beacon, ref S[277]), N.pos, ref S[278]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.moon, ref S[279]), N.beacons, ref S[280]), J.Get(b_93, N.k, ref S[281]))))));
}
if (J.Eq(id_61, (Val)("bloom"))) { return J.M(J.Get(J.Get(G_62, N.bloom, ref S[282]), N.mesas, ref S[283]), N.map, ref S[284], J.F1((_37, m_94) => J.O(L8, J.Get(m_94, N.c, ref S[285]), !!J.T(J.GetK(J.Get(J.Get(s_63, N.bloom, ref S[286]), N.flowers, ref S[287]), J.Get(m_94, N.k, ref S[288]))))));
}
return (J.T(ex_66) ? J.M(J.At(ex_66, 0d), N.map, ref S[289], J.F2((_38, f_95, i_96) => J.O(L8, J.Get(f_95, N.pos, ref S[290]), !!J.T(J.GetK(J.GetK(J.GetK(s_63, id_61), J.At(ex_66, 1d)), i_96))))) : J.A());
}
public static Val Atlas_23_next(Val self) { Val G_97 = default(Val);
Val s_98 = default(Val);
Val I_99 = default(Val);
Val lv_100 = default(Val);
Val pl_101 = default(Val);
Val M_106 = default(Val);
G_97 = J.Get(self, N.G, ref S[291]);
s_98 = J.Get(G_97, N.state, ref S[292]);
I_99 = J.Get(self, N.ISLE, ref S[293]);
lv_100 = J.Get(G_97, N.level, ref S[294]);
pl_101 = J.Get(J.Get(G_97, N.player, ref S[295]), N.pos, ref S[296]);
Val W_102 = (J.T(out Val t19, J.Get(s_98, N.wonders, ref S[297])) ? t19 : (Val)J.O0());
Val near_103(Val list_109) => (J.NN(out Val t20, J.At(J.M(J.M(list_109, N.filter, ref S[298], J.F1((_41, q_110) => (Val)(!J.T(J.Get(q_110, N.done, ref S[299]))))), N.sort, ref S[300], J.F2((_42, a_111, b_112) => (Val)((Lib.Hypot((J.Xn(J.Get(a_111, N.pos, ref S[301]), ref S[302]) - J.Xn(pl_101, ref S[303])), (J.Zn(J.Get(a_111, N.pos, ref S[304]), ref S[305]) - J.Zn(pl_101, ref S[306]))) - Lib.Hypot((J.Xn(J.Get(b_112, N.pos, ref S[307]), ref S[308]) - J.Xn(pl_101, ref S[309])), (J.Zn(J.Get(b_112, N.pos, ref S[310]), ref S[311]) - J.Zn(pl_101, ref S[312]))))))), 0d)) ? J.Get(t20, N.pos, ref S[313]) : default(Val));
Val isle_104(Val id_113, string how_114, Val at_115) { if (!J.Eq(lv_100, id_113)) { return J.O(L11, how_114, at_115, "go");
}
Val ls_116 = J.M(self, N.lamps, ref S[314], id_113);
double n_117 = J.Len(J.M(ls_116, N.filter, ref S[315], J.F1((_44, q_118) => J.Get(q_118, N.done, ref S[316]))));
if (((n_117 < 3d) && !J.T(J.Get(J.GetK(J.Get(G_97, N.heartOf, ref S[317]), id_113), N.ready, ref S[318])))) { return J.O(L11, string.Concat(J.S(J.GetK(TASK_19, id_113)), " &nbsp;", J.S(n_117), " / 3"), near_103(ls_116), id_113);
}
return J.O(L11, "Wake the heartstone", J.Get(J.GetK(J.Get(G_97, N.heartOf, ref S[319]), id_113), N.pos, ref S[320]), id_113);
}
Val ferry_105 = J.O(L12, J.X(J.Get(G_97, N.ferryStone, ref S[321]), ref S[322]), J.Z(J.Get(G_97, N.ferryStone, ref S[323]), ref S[324]));
M_106 = J.Get(G_97, N.missions, ref S[325]);
Val tail_107() { Val ids_119 = J.M(Lib.Object_keys(I_99), N.filter, ref S[326], J.F1((_46, id_123) => (J.NN(out Val t21, M_106) ? J.M(J.M(t21, N.rows, ref S[327], id_123), N.some, ref S[328], J.F1((_47, r_124) => (Val)(J.Lt(J.Get(r_124, N.n, ref S[331]), J.Get(r_124, N.of, ref S[332]))))) : default(Val))));
Val mi_120 = (J.T(J.M(ids_119, N.includes, ref S[333], lv_100)) ? lv_100 : J.At(ids_119, 0d));
if (J.T(mi_120)) { return J.O(L11, string.Concat(new string[] { "Sun shards wait on ", J.S(J.Get(J.GetK(I_99, mi_120), N.name, ref S[334])), " &nbsp;", J.S(J.M(M_106, N.count, ref S[335])), " / ", J.S((J.T(J.Get(s_98, N.sunEnd, ref S[336])) ? J.M(M_106, N.total, ref S[337]) : J.Get(M_106, N.gate, ref S[338]))) }), Val.Null, mi_120);
}
Val gd_121 = J.M(J.Get(J.Get(G_97, N.guardians, ref S[339]), N.all, ref S[340]), N.find, ref S[341], J.F1((_48, g_125) => (Val)(!J.T(J.Get(g_125, N.dead, ref S[342])))));
if (J.T(gd_121)) { return J.O(L13, string.Concat(J.S(J.Add(J.M(J.At(J.Get(gd_121, N.name, ref S[343]), 0d), N.toUpperCase, ref S[344]), J.M(J.Get(gd_121, N.name, ref S[345]), N.slice, ref S[346], 1d))), " still waits on ", J.S(J.Get(J.GetK(I_99, J.Get(gd_121, N.isle, ref S[347])), N.name, ref S[348]))), (J.Eq(lv_100, J.Get(gd_121, N.isle, ref S[349])) ? J.Get(gd_121, N.home, ref S[350]) : Val.Null));
}
double left_122 = (J.Len(J.Get(J.Get(G_97, N.quests, ref S[351]), N.all, ref S[352])) - J.N(J.M(J.Get(G_97, N.quests, ref S[353]), N.count, ref S[354])));
if (J.T(left_122)) { return J.O(L13, string.Concat(J.S(left_122), " heart blossoms still sleep"), Val.Null);
}
return Val.Null;
}
if (!J.T(J.Len(J.Get(s_98, N.wisps, ref S[355])))) { return J.O(L13, "Something is glowing near Sable's tent", J.Get(J.Get(J.Get(J.Get(G_97, N.wisps, ref S[356]), N.ember, ref S[357]), N.obj, ref S[358]), N.position, ref S[359]));
}
if (!J.T(J.Get(s_98, N.heart, ref S[360]))) { { Arr t22 = J.It(J.Get(WISP_ON_20, N.main, ref S[361])); for (int it22 = 0; it22 < t22.n; it22++) { Val k_126 = t22.a[it22];
{ if ((!J.T(J.M(J.Get(s_98, N.wisps, ref S[362]), N.includes, ref S[363], k_126)) && J.Eq(lv_100, (Val)("main")))) { return J.O(L13, string.Concat("A ", (J.Eq(k_126, (Val)("gale")) ? "Gale" : "Terra"), " wisp is hiding on Emberfall"), J.Get(J.Get(J.GetK(J.Get(G_97, N.wisps, ref S[364]), k_126), N.obj, ref S[365]), N.position, ref S[366]));
}
} } }
return isle_104((Val)("main"), "Cross the bridge to Emberfall", J.Get(J.Get(J.Get(G_97, N.heartOf, ref S[367]), N.main, ref S[368]), N.pos, ref S[369]));
}
if (!J.T(J.Get(s_98, N.lighthouse, ref S[370]))) { return J.O(L13, ((J.N(J.Get(s_98, N.motes, ref S[372])) >= 25d) ? "Bring your motes to Sable" : string.Concat("Gather motes for Sable's lantern &nbsp;", J.S(J.Get(s_98, N.motes, ref S[373])), " / 25")), J.Get(J.Get(G_97, N.keeper, ref S[374]), N.pos, ref S[375]));
}
if (!J.T(J.M(J.Get(s_98, N.wisps, ref S[376]), N.includes, ref S[377], "tide"))) { return (J.Eq(lv_100, (Val)("mist")) ? J.O(L13, "A Tide wisp is waiting on Mistmere", J.Get(J.Get(J.Get(J.Get(G_97, N.wisps, ref S[378]), N.tide, ref S[379]), N.obj, ref S[380]), N.position, ref S[381])) : J.O(L13, "Ride the ferry stone to Mistmere", ferry_105));
}
{ Arr t23 = (kept1 ??= J.It(J.A("mist", "gale", "dusk"))); for (int it23 = 0; it23 < t23.n; it23++) { Val id_127 = t23.a[it23];
{ if (!J.T(J.GetK(s_98, J.Get(J.GetK(I_99, id_127), N.flag, ref S[382])))) { return isle_104(id_127, string.Concat("Ride the ferry stone to ", J.S(J.Get(J.GetK(I_99, id_127), N.name, ref S[383]))), ferry_105);
}
} } }
if (!J.T(J.Get(s_98, N.heart3, ref S[384]))) { return (J.Eq(lv_100, (Val)("hush")) ? J.O(L13, "Climb Hushpeak and face the Hush", J.Get(J.At(J.Get(G_97, N.arenaLamps, ref S[385]), 0d), N.pos, ref S[386])) : J.O(L13, "Ride the ferry stone to Hushpeak", ferry_105));
}
if (J.T(J.Get(s_98, N.sunEnd, ref S[387]))) { return tail_107();
}
if ((J.Gn(J.Get(J.Get(G_97, N.story, ref S[388]), N.S, ref S[389]), N.told, ref S[390]) == 0d)) { return J.M(J.Get(G_97, N.story, ref S[391]), N.next, ref S[392]);
}
if (!J.T(J.Get(W_102, N.cinder, ref S[393]))) { Val st_128 = J.Get(J.Get(G_97, N.wonders, ref S[394]), N.stones, ref S[395]);
double n_129 = J.Len(J.M(st_128, N.filter, ref S[396], J.F1((_49, q_130) => J.Get(q_130, N.lit, ref S[397]))));
if ((n_129 < 5d)) { return J.O(L13, string.Concat("Duskmoor's star stones are dark &nbsp;", J.S(n_129), " / 5"), near_103(J.M(st_128, N.map, ref S[398], J.F1((_50, q_131) => J.O(L8, J.Get(q_131, N.pos, ref S[399]), J.Get(q_131, N.lit, ref S[400]))))));
}
return J.O(L13, "Look through the old telescope on Duskmoor", J.Get(J.Get(G_97, N.wonders, ref S[401]), N.door, ref S[402]));
}
if (!J.T(J.Get(s_98, N.ship, ref S[403]))) { return J.O(L13, "Tell Sable what the telescope showed", J.Get(J.Get(G_97, N.keeper, ref S[404]), N.pos, ref S[405]));
}
Val sail_108(Val w_132) => J.O(L13, string.Concat("Sail the sky-ship to ", J.S(w_132)), (J.T(J.Get(J.Get(J.Get(G_97, N.voyage, ref S[406]), N.ship, ref S[407]), N.visible, ref S[408])) ? J.Get(J.Get(J.Get(G_97, N.voyage, ref S[409]), N.ship, ref S[410]), N.position, ref S[411]) : Val.Null));
if ((!J.Eq(J.C(worldOfLevel_15, lv_100), (Val)("cinder")) && !J.T(J.Get(s_98, N.heart6, ref S[412])))) { return sail_108((Val)("Cinderglass"));
}
if (!J.T(J.Get(s_98, N.heart6, ref S[413]))) { return isle_104((Val)("cinder"), "Return to the Cinderglass hub", J.Get(J.Get(J.Get(G_97, N.heartOf, ref S[414]), N.cinder, ref S[415]), N.pos, ref S[416]));
}
{ Arr t24 = J.It(M_world.CINDER_ISLES_34); for (int it24 = 0; it24 < t24.n; it24++) { Val id_133 = t24.a[it24];
{ if ((!J.Eq(id_133, (Val)("cinder")) && !J.T(J.GetK(s_98, J.Get(J.GetK(I_99, id_133), N.flag, ref S[417]))))) { return (!J.Eq(J.C(worldOfLevel_15, lv_100), (Val)("cinder")) ? sail_108((Val)("Cinderglass")) : isle_104(id_133, string.Concat("Follow the heat road to ", J.S(J.Get(J.GetK(I_99, id_133), N.name, ref S[418]))), J.Get(J.GetK(J.Get(G_97, N.heartOf, ref S[419]), id_133), N.pos, ref S[420])));
}
} } }
if ((J.T(J.M(M_world.SOLO_64, N.includes, ref S[421], lv_100)) && !J.T(J.GetK(s_98, J.Get(J.GetK(I_99, lv_100), N.flag, ref S[422]))))) { return isle_104(lv_100, "", Val.Null);
}
if ((J.Gn(J.Get(J.Get(G_97, N.story, ref S[426]), N.S, ref S[427]), N.told, ref S[428]) < 2d)) { { Arr t25 = (kept2 ??= J.It(J.A("rime", "clock", "tide"))); for (int it25 = 0; it25 < t25.n; it25++) { Val id_134 = t25.a[it25];
{ if (!J.T(J.GetK(s_98, J.Get(J.GetK(I_99, id_134), N.flag, ref S[429])))) { return sail_108(J.Get(J.GetK(I_99, id_134), N.name, ref S[430]));
}
} } }
}
{ Val q_135 = J.M(J.Get(G_97, N.story, ref S[431]), N.next, ref S[432]);
if (J.T(q_135)) { return q_135;
}
}
if (J.Eq(lv_100, (Val)("sun"))) { return (J.T((J.NN(out Val t26, J.Get(s_98, N.sun, ref S[433])) ? J.Get(t26, N.done, ref S[434]) : default(Val))) ? J.O(L13, "Give the light back", J.Get(J.Get(J.Get(G_97, N.sun, ref S[435]), N.heart, ref S[436]), N.pos, ref S[437])) : Val.Null);
}
if (((J.T(M_106) && J.Ge(J.M(M_106, N.count, ref S[440]), J.Get(M_106, N.gate, ref S[441]))) || J.T(J.Get(s_98, N.sunOpen, ref S[442])))) { return J.O(L13, "Sail into the sun", (J.T(J.Get(J.Get(J.Get(G_97, N.voyage, ref S[443]), N.ship, ref S[444]), N.visible, ref S[445])) ? J.Get(J.Get(J.Get(G_97, N.voyage, ref S[446]), N.ship, ref S[447]), N.position, ref S[448]) : Val.Null));
}
return tail_107();
}
public static Val Atlas_23_near(Val self, Val p_136) { Val q_137 = M_world.surfaceAt_125(J.Xn(p_136, ref S[449]), J.Zn(p_136, ref S[450]));
return (J.T(q_137) ? M_world.LEVEL_OF_120(J.Get(q_137, N.id, ref S[451])) : Val.Null);
}
public static Val Atlas_23_lampsDone(Val self, Val id_138) { Val s_139 = J.Get(J.Get(self, N.G, ref S[452]), N.state, ref S[453]);
if (J.T((J.NN(out Val t27, J.GetK(J.Get(self, N.ISLE, ref S[454]), id_138)) ? J.Get(t27, N.lampKey, ref S[455]) : default(Val)))) { return sum_22(J.GetK(s_139, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[456]), id_138), N.lampKey, ref S[457])));
}
if (J.Eq(id_138, (Val)("cinder"))) { return sum_22((J.NN(out Val t28, J.Get(s_139, N.cinder, ref S[458])) ? J.Get(t28, N.vents, ref S[459]) : default(Val)));
}
if (J.In(id_138, J.O(L9, 1d, 1d, 1d))) { return sum_22((J.NN(out Val t29, J.Get(s_139, N.cisles, ref S[460])) ? J.GetK(t29, J.GetK(J.O(L9, "forge", "bells", "nests"), id_138)) : default(Val)));
}
return sum_22((J.NN(out Val t30, J.GetK(s_139, id_138)) ? J.GetK(t30, J.GetK(J.O(L14, "fires", "clocks", "shrines", "flowers", "beacons", "dials", "rods", "lamps", "lamps", "lamps", "lamps", "lamps", "gongs", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps", "lamps"), id_138)) : default(Val)));
}
public static Val Atlas_23_rowsHtml(Val self, Val g_140) { return J.M(J.M(J.Get(g_140, N.rows, ref S[461]), N.map, ref S[462], J.F1((_55, r_141) => { bool done_142 = J.Ge(J.Get(r_141, N.n, ref S[465]), J.Get(r_141, N.of, ref S[466]));
return (Val)(string.Concat(new string[] { "<div class=\"tk-row", (done_142 ? " done" : ""), "\"><i>", (done_142 ? "&#10003;" : ""), "</i><b>", J.S(J.Get(r_141, N.t, ref S[467])), "</b>", ((J.N(J.Get(r_141, N.of, ref S[469])) > 1d) ? string.Concat(new string[] { "<span>", J.S(J.Get(r_141, N.n, ref S[470])), " / ", J.S(J.Get(r_141, N.of, ref S[471])), "</span>" }) : ""), "</div>" }));
})), N.join, ref S[472], "");
}
public static Val Atlas_23_update(Val self, Val dt_143, Val show_144) { Val was_151 = default(Val);
Val G_145 = J.Get(self, N.G, ref S[473]);
Val on_146 = (J.T(out Val t31, (J.T(out Val t32, show_144) ? (Val)(!J.Eq((J.NN(out Val t33, J.Get(J.Get(G_145, N.state, ref S[474]), N.opt, ref S[475])) ? J.Get(t33, N.track, ref S[476]) : default(Val)), (Val)(0d))) : t32)) ? (Val)(!J.T(J.Get(self, N.open, ref S[477]))) : t31);
_ = J.M(J.Get(J.Get(self, N.tk, ref S[478]), N.classList, ref S[479]), N.toggle, ref S[480], "hidden", !J.T(on_146));
if (!J.T(on_146)) { return default(Val);
}
if ((J.Set(self, N.t, ref S[484], (J.N(J.Get(self, N.t, ref S[483])) - J.N(dt_143))) > 0d)) { return default(Val);
}
_ = J.Set(self, N.t, ref S[485], 0.25d);
Val g_147 = J.M(self, N.goals, ref S[486], J.Get(G_145, N.level, ref S[487]));
if (!J.T(g_147)) { return default(Val);
}
Val nx_148 = J.M(self, N.next, ref S[488]);
Val nt_149 = ((J.T(nx_148) && !J.Eq(J.Get(nx_148, N.lv, ref S[489]), J.Get(G_145, N.level, ref S[490]))) ? J.Get(nx_148, N.t, ref S[491]) : (Val)(""));
Val key_150 = J.Add(J.Get(g_147, N.title, ref S[492]), Lib.JSON_stringify(J.Get(g_147, N.rows, ref S[493])));
if ((J.Eq(key_150, J.Get(self, N.lastKey, ref S[494])) && J.Eq(nt_149, J.Get(self, N.lastNext, ref S[495])))) { return default(Val);
}
_ = J.Set(self, N.lastNext, ref S[496], nt_149);
was_151 = ((J.T(J.Get(self, N.lastKey, ref S[497])) && J.T(J.M(J.Get(self, N.lastKey, ref S[498]), N.startsWith, ref S[499], J.Get(g_147, N.title, ref S[500])))) ? Lib.JSON_parse(J.M(J.Get(self, N.lastKey, ref S[501]), N.slice, ref S[502], J.Len(J.Get(g_147, N.title, ref S[503])))) : Val.Null);
_ = J.Set(self, N.lastKey, ref S[504], key_150);
_ = J.Set(J.Get(self, N.tk, ref S[508]), N.innerHTML, ref S[509], ((string.Concat("<div class=\"tk-title\">", J.S(J.Get(g_147, N.title, ref S[506])), "</div>") + J.S(J.M(self, N.rowsHtml, ref S[507], g_147))) + (J.T(nt_149) ? string.Concat("<div class=\"tk-next\"><span>Next</span>", J.S(nt_149), "</div>") : "")));
if (J.T(was_151)) { _ = J.M(J.Get(g_147, N.rows, ref S[510]), N.forEach, ref S[511], J.F2((_57, r_152, i_153) => { if ((J.T(J.GetK(was_151, i_153)) && J.Gt(J.Get(r_152, N.n, ref S[514]), J.Get(J.GetK(was_151, i_153), N.n, ref S[515])))) { if (J.NN(out Val t35, J.GetK(J.Get(J.Get(self, N.tk, ref S[516]), N.children, ref S[517]), J.Add(i_153, (Val)(1d))))) { _ = J.M(J.Get(t35, N.classList, ref S[518]), N.add, ref S[519], "pop"); }
}
return default(Val);
}));
}
return default(Val);
}
public static Val Atlas_23_worldsKnown(Val self) { Val w_154 = default(Val);
w_154 = (J.T(out Val t36, J.Get(J.Get(J.Get(self, N.G, ref S[520]), N.state, ref S[521]), N.wonders, ref S[522])) ? t36 : (Val)J.O0());
return J.M(WORLD_IDS_14, N.filter, ref S[523], J.F1((_59, id_155) => (J.T(out Val t37, (J.T(out Val t38, (Val)(J.Eq(id_155, (Val)("wisp")))) ? t38 : J.GetK(w_154, id_155))) ? t37 : (J.T(out Val t39, (Val)(J.Eq(id_155, (Val)("sun")))) ? J.Get(J.Get(J.Get(self, N.G, ref S[524]), N.state, ref S[525]), N.sunOpen, ref S[526]) : t39))));
}
public static Val Atlas_23_show(Val self) { _ = J.Set(self, N.open, ref S[527], true);
_ = J.Set(self, N.world, ref S[530], J.C(worldOfLevel_15, J.Get(J.Get(self, N.G, ref S[528]), N.level, ref S[529])));
_ = J.M(J.Get(J.Get(self, N.ov, ref S[531]), N.classList, ref S[532]), N.remove, ref S[533], "hidden");
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(self, N.draw, ref S[534], 0d);
return default(Val);
}
public static Val Atlas_23_hide(Val self) { _ = J.Set(self, N.open, ref S[535], false);
_ = J.M(J.Get(J.Get(self, N.ov, ref S[536]), N.classList, ref S[537]), N.add, ref S[538], "hidden");
return default(Val);
}
public static Val Atlas_23_tick(Val self, Val dt_156, Val input_157) { if ((((J.T(J.Get(J.Get(input_157, N.pressed, ref S[539]), N.map, ref S[540])) || J.T(J.Get(J.Get(input_157, N.pressed, ref S[541]), N.back, ref S[542]))) || J.T(J.Get(J.Get(input_157, N.pressed, ref S[543]), N.pause, ref S[544]))) || J.T(J.Get(J.Get(input_157, N.pressed, ref S[545]), N.confirm, ref S[546])))) { _ = J.M(self, N.hide, ref S[547]);
_ = M_audio.sfx_20((Val)("ui"), 1d);
return default(Val);
}
Val ws_158 = J.M(self, N.worldsKnown, ref S[548]);
if (((J.Len(ws_158) > 1d) && (J.T(J.Get(J.Get(input_157, N.pressed, ref S[549]), N.swap1, ref S[550])) || J.T(J.Get(J.Get(input_157, N.pressed, ref S[551]), N.swap2, ref S[552]))))) { double i_159 = J.N(J.M(ws_158, N.indexOf, ref S[553], J.Get(self, N.world, ref S[554])));
_ = J.Set(self, N.world, ref S[557], J.At(ws_158, ((i_159 + (J.T(J.Get(J.Get(input_157, N.pressed, ref S[555]), N.swap2, ref S[556])) ? 1d : (J.Len(ws_158) - 1d))) % J.Len(ws_158))));
_ = J.Set(self, N.side, ref S[558], Val.Null);
_ = M_audio.sfx_20((Val)("ui"), 1d);
}
_ = J.M(self, N.draw, ref S[559], dt_156);
return default(Val);
}
public static Val Atlas_23_land(Val self, Val world_160) { if (J.T(J.GetK(J.Get(self, N.lands, ref S[560]), world_160))) { return J.GetK(J.Get(self, N.lands, ref S[561]), world_160);
}
Val isl_161 = J.M(M_world.ISLANDS_116, N.filter, ref S[562], J.F1((_64, i_175) => (Val)(J.Eq(J.C(worldOfLevel_15, M_world.LEVEL_OF_120(J.Get(i_175, N.id, ref S[563]))), world_160))));
double x0_162 = 1000000000d;
double x1_163 = (-1000000000d);
double z0_164 = 1000000000d;
double z1_165 = (-1000000000d);
{ Arr t40 = J.It(isl_161); for (int it40 = 0; it40 < t40.n; it40++) { Val i_176 = t40.a[it40];
{ double r_177 = ((J.N(J.Get(i_176, N.R, ref S[564])) * J.N((J.T(out Val t41, J.Get(i_176, N.S, ref S[565])) ? t41 : (Val)(1d)))) * 1.15d);
_ = (x0_162 = Lib.Min(x0_162, (J.Gn(i_176, N.cx, ref S[566]) - r_177)));
_ = (x1_163 = Lib.Max(x1_163, (J.Gn(i_176, N.cx, ref S[567]) + r_177)));
_ = (z0_164 = Lib.Min(z0_164, (J.Gn(i_176, N.cz, ref S[568]) - r_177)));
_ = (z1_165 = Lib.Max(z1_165, (J.Gn(i_176, N.cz, ref S[569]) + r_177)));
} } }
double pad_166 = (Lib.Max((x1_163 - x0_162), (z1_165 - z0_164)) * 0.06d);
_ = (x0_162 = (x0_162 - pad_166));
_ = (x1_163 += pad_166);
_ = (z0_164 = (z0_164 - pad_166));
_ = (z1_165 += pad_166);
double cell_167 = (Lib.Max((x1_163 - x0_162), (z1_165 - z0_164)) / 300d);
double W_168 = Math.Ceiling(((x1_163 - x0_162) / cell_167));
double H_169 = Math.Ceiling(((z1_165 - z0_164) / cell_167));
Val ys_170 = J.M(Lib.New_Float32Array((W_168 * H_169)), N.fill, ref S[570], double.NaN);
Val lv_171 = Lib.New_Array((W_168 * H_169));
double ymin_172 = 1000000000d;
double ymax_173 = (-1000000000d);
{ double j_178 = 0d;
for (; (j_178 < H_169); j_178++) { { { double i_179 = 0d;
for (; (i_179 < W_168); i_179++) { { Val q_180 = M_world.surfaceAt_125((x0_162 + ((i_179 + 0.5d) * cell_167)), (z0_164 + ((j_178 + 0.5d) * cell_167)));
if (!J.T(q_180)) { continue;
}
double k_181 = ((j_178 * W_168) + i_179);
_ = J.SetK(ys_170, k_181, J.Y(q_180, ref S[571]));
_ = J.SetK(lv_171, k_181, M_world.LEVEL_OF_120(J.Get(q_180, N.id, ref S[572])));
_ = (ymin_172 = Lib.Min(ymin_172, J.Yn(q_180, ref S[573])));
_ = (ymax_173 = Lib.Max(ymax_173, J.Yn(q_180, ref S[574])));
} } }
} } }
Val c_174 = J.M(Lib.g_document, N.createElement, ref S[575], "canvas");
_ = J.Set(c_174, N.width, ref S[576], W_168);
_ = J.Set(c_174, N.height, ref S[577], H_169);
return J.SetK(J.Get(self, N.lands, ref S[579]), world_160, J.O(L15, x0_162, z0_164, x1_163, z1_165, cell_167, W_168, H_169, ys_170, lv_171, ymin_172, ymax_173, c_174, "", isl_161));
}
public static Val Atlas_23_paintLand(Val self, Val L_182) { Val s_183 = default(Val);
s_183 = J.Get(J.Get(self, N.G, ref S[580]), N.state, ref S[581]);
string key_184 = (J.S(J.M(J.M(Lib.Object_keys(J.Get(self, N.ISLE, ref S[582])), N.map, ref S[583], J.F1((_66, id_189) => (Val)((J.T(J.GetK(s_183, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[584]), id_189), N.flag, ref S[585]))) ? 1d : 0d)))), N.join, ref S[586], "")) + (J.T(J.Get(s_183, N.heart3, ref S[587])) ? "d" : ""));
if (J.Eq(J.Get(L_182, N.key, ref S[588]), (Val)(key_184))) { return default(Val);
}
_ = J.Set(L_182, N.key, ref S[589], key_184);
Val ctx_185 = J.M(J.Get(L_182, N.c, ref S[590]), N.getContext, ref S[591], "2d");
Val img_186 = J.M(ctx_185, N.createImageData, ref S[592], J.Get(L_182, N.W, ref S[593]), J.Get(L_182, N.H, ref S[594]));
Val d_187 = J.Get(img_186, N.data, ref S[595]);
double span_188 = Lib.Max(1d, (J.Gn(L_182, N.ymax, ref S[596]) - J.Gn(L_182, N.ymin, ref S[597])));
{ double k_190 = 0d;
for (; (k_190 < (J.N(J.Get(L_182, N.W, ref S[600])) * J.N(J.Get(L_182, N.H, ref S[601])))); k_190++) { { double shade_196 = default(double);
double gy_197 = default(double);
double m_198 = default(double);
Val y_191 = J.At(J.Get(L_182, N.ys, ref S[602]), k_190);
if (!J.Eq(y_191, y_191)) { continue;
}
Val l_192 = (J.T(out Val t43, J.At(J.Get(L_182, N.lv, ref S[603]), k_190)) ? t43 : (Val)("home"));
Val road_193 = J.M(l_192, N.startsWith, ref S[604], "road-");
Val awake_194 = (J.T(out Val t44, (J.T(out Val t45, (J.T(out Val t46, road_193) ? t46 : (J.T(out Val t47, J.Get(s_183, N.heart3, ref S[605])) ? (Val)(J.Eq(J.C(worldOfLevel_15, l_192), (Val)("wisp"))) : t47))) ? t45 : J.GetK(s_183, (J.NN(out Val t48, J.GetK(J.Get(self, N.ISLE, ref S[606]), (J.Eq(l_192, (Val)("keep")) ? (Val)("home") : l_192))) ? J.Get(t48, N.flag, ref S[607]) : default(Val))))) ? t44 : (Val)(J.Eq(l_192, (Val)("home"))));
Val t_195 = (J.T(out Val t49, J.GetK(TINT_16, l_192)) ? t49 : (J.T(road_193) ? ROAD_TINT_17 : J.Get(TINT_16, N.home, ref S[608])));
shade_196 = (0.62d + ((0.5d * (J.N(y_191) - J.Gn(L_182, N.ymin, ref S[609]))) / span_188));
gy_197 = (((0.3d * J.N(J.At(t_195, 0d))) + (0.55d * J.N(J.At(t_195, 1d)))) + (0.15d * J.N(J.At(t_195, 2d))));
m_198 = (J.T(awake_194) ? 1d : 0.12d);
double c_199(Val v_200) => Lib.Min(255d, (((gy_197 * 0.8d) + ((J.N(v_200) - (gy_197 * 0.8d)) * m_198)) * shade_196));
_ = J.SetK(d_187, (k_190 * 4d), c_199(J.At(t_195, 0d)));
_ = J.SetK(d_187, ((k_190 * 4d) + 1d), c_199(J.At(t_195, 1d)));
_ = J.SetK(d_187, ((k_190 * 4d) + 2d), c_199(J.At(t_195, 2d)));
_ = J.SetK(d_187, ((k_190 * 4d) + 3d), 255d);
} } }
_ = J.M(ctx_185, N.putImageData, ref S[610], img_186, 0d, 0d);
return default(Val);
}
public static Val Atlas_23_draw(Val self, Val dt_201) { Val s_203 = default(Val);
Val I_204 = default(Val);
Val L_209 = default(Val);
Val ctx_210 = default(Val);
double sc_211 = default(double);
double ox_212 = default(double);
double oz_213 = default(double);
Val mk_218 = default(Val);
Val G_202 = J.Get(self, N.G, ref S[611]);
s_203 = J.Get(G_202, N.state, ref S[612]);
I_204 = J.Get(self, N.ISLE, ref S[613]);
Val cv_205 = J.Get(self, N.cv, ref S[614]);
double dpr_206 = Lib.Min(2d, J.N((J.T(out Val t50, J.Get(Lib.g_window, N.devicePixelRatio, ref S[615])) ? t50 : (Val)(1d))));
double cw_207 = (J.N(J.Get(cv_205, N.clientWidth, ref S[616])) * dpr_206);
double ch_208 = (J.N(J.Get(cv_205, N.clientHeight, ref S[617])) * dpr_206);
if (!J.T(cw_207)) { return default(Val);
}
if ((!J.Eq(J.Get(cv_205, N.width, ref S[618]), (Val)(cw_207)) || (J.Gn(cv_205, N.height, ref S[619]) != ch_208))) { _ = J.Set(cv_205, N.width, ref S[620], cw_207);
_ = J.Set(cv_205, N.height, ref S[621], ch_208);
}
L_209 = J.M(self, N.land, ref S[622], J.Get(self, N.world, ref S[623]));
_ = J.M(self, N.paintLand, ref S[624], L_209);
_ = J.Set(self, N.t, ref S[626], J.Add(J.Get(self, N.t, ref S[625]), (J.T(out Val t51, dt_201) ? t51 : (Val)(0d))));
ctx_210 = J.M(cv_205, N.getContext, ref S[627], "2d");
sc_211 = Lib.Min((cw_207 / (J.Gn(L_209, N.x1, ref S[628]) - J.Gn(L_209, N.x0, ref S[629]))), (ch_208 / (J.Gn(L_209, N.z1, ref S[630]) - J.Gn(L_209, N.z0, ref S[631]))));
ox_212 = ((cw_207 - ((J.Gn(L_209, N.x1, ref S[632]) - J.Gn(L_209, N.x0, ref S[633])) * sc_211)) / 2d);
oz_213 = ((ch_208 - ((J.Gn(L_209, N.z1, ref S[634]) - J.Gn(L_209, N.z0, ref S[635])) * sc_211)) / 2d);
double X_214(double x_221) => (ox_212 + ((x_221 - J.Gn(L_209, N.x0, ref S[636])) * sc_211));
double Z_215(double z_222) => (oz_213 + ((z_222 - J.Gn(L_209, N.z0, ref S[637])) * sc_211));
double u_216 = (ch_208 / 100d);
double pulse_217 = (0.5d + (0.5d * Lib.Sin((J.N(J.Get(self, N.t, ref S[638])) * 4d))));
_ = J.M(ctx_210, N.clearRect, ref S[639], 0d, 0d, cw_207, ch_208);
_ = J.M(ctx_210, N.save, ref S[640]);
_ = J.M(ctx_210, N.setLineDash, ref S[641], J.A((u_216 * 0.6d), (u_216 * 1.1d)));
_ = J.Set(ctx_210, N.lineWidth, ref S[642], (u_216 * 0.35d));
_ = J.Set(ctx_210, N.lineCap, ref S[643], "round");
{ Arr t52 = J.It(M_world.ROADS_117); for (int it52 = 0; it52 < t52.n; it52++) { Val r_223 = t52.a[it52];
{ if (!J.Eq(J.C(worldOfLevel_15, J.Get(r_223, N.to, ref S[644])), J.Get(self, N.world, ref S[645]))) { continue;
}
Val A_224 = J.M(M_world.ISLANDS_116, N.find, ref S[646], J.F1((_71, i_227) => (Val)(J.Eq(J.Get(i_227, N.id, ref S[647]), J.Get(r_223, N.from, ref S[648])))));
Val D_225 = J.M(M_world.ISLANDS_116, N.find, ref S[649], J.F1((_72, i_228) => (Val)(J.Eq(J.Get(i_228, N.id, ref S[650]), J.Get(r_223, N.to, ref S[651])))));
Val pts_226 = (Val)J.A0().Add(A_224).AddAll(J.Get(r_223, N.islets, ref S[652])).Add(D_225);
_ = J.Set(ctx_210, N.strokeStyle, ref S[654], (J.T((J.NN(out Val t53, J.Get(G_202, N.roadOpen, ref S[653])) ? J.CS(t53, G_202, r_223) : default(Val))) ? "rgba(255,214,140,.85)" : "rgba(200,210,230,.3)"));
_ = J.M(ctx_210, N.beginPath, ref S[655]);
_ = J.M(pts_226, N.forEach, ref S[656], J.F2((_73, p_229, i_230) => (J.T(i_230) ? J.M(ctx_210, N.lineTo, ref S[657], X_214(J.Gn(p_229, N.cx, ref S[658])), Z_215(J.Gn(p_229, N.cz, ref S[659]))) : J.M(ctx_210, N.moveTo, ref S[660], X_214(J.Gn(p_229, N.cx, ref S[661])), Z_215(J.Gn(p_229, N.cz, ref S[662]))))));
_ = J.M(ctx_210, N.stroke, ref S[663]);
} } }
_ = J.M(ctx_210, N.restore, ref S[664]);
_ = J.M(ctx_210, N.save, ref S[665]);
_ = J.Set(ctx_210, N.shadowColor, ref S[666], "rgba(0,0,0,.7)");
_ = J.Set(ctx_210, N.shadowBlur, ref S[667], (u_216 * 1.6d));
_ = J.Set(ctx_210, N.shadowOffsetY, ref S[668], (u_216 * 0.5d));
_ = J.Set(ctx_210, N.imageSmoothingEnabled, ref S[669], true);
_ = J.M(ctx_210, N.drawImage, ref S[670], J.Get(L_209, N.c, ref S[671]), X_214(J.Gn(L_209, N.x0, ref S[672])), Z_215(J.Gn(L_209, N.z0, ref S[673])), ((J.N(J.Get(L_209, N.W, ref S[674])) * J.N(J.Get(L_209, N.cell, ref S[675]))) * sc_211), ((J.N(J.Get(L_209, N.H, ref S[676])) * J.N(J.Get(L_209, N.cell, ref S[677]))) * sc_211));
_ = J.M(ctx_210, N.restore, ref S[678]);
mk_218 = J.A();
Val add_219(Val p_231, string kind_232, Val done_233, Val col_234) => (J.T(out Val t54, p_231) ? J.M(mk_218, N.push, ref S[679], J.O(L16, J.X(p_231, ref S[680]), J.Z(p_231, ref S[681]), kind_232, done_233, col_234)) : t54);
{ Arr t55 = J.Walk(J.Get(G_202, N.lampsOf, ref S[682])); for (int it55 = 0; it55 < t55.n; it55++) { string id_235 = J.S(t55.a[it55]);
{ _ = J.M(J.GetK(J.Get(G_202, N.lampsOf, ref S[683]), id_235), N.forEach, ref S[684], J.F2((_75, b_236, i_237) => add_219(J.Get(b_236, N.pos, ref S[685]), "lamp", (Val)(!!J.T(J.GetK(J.GetK(s_203, J.Get(J.GetK(I_204, id_235), N.lampKey, ref S[686])), i_237))), default(Val))));
} } }
_ = J.M(J.Get(J.Get(G_202, N.cinder, ref S[687]), N.vents, ref S[688]), N.forEach, ref S[689], J.F2((_76, v_238, i_239) => add_219(J.Get(v_238, N.pos, ref S[690]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_203, N.cinder, ref S[691]), N.vents, ref S[692]), i_239))), default(Val))));
_ = J.M(J.Get(J.Get(G_202, N.cisles, ref S[693]), N.forges, ref S[694]), N.forEach, ref S[695], J.F2((_77, f_240, i_241) => add_219(J.Get(f_240, N.pos, ref S[696]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_203, N.cisles, ref S[697]), N.forge, ref S[698]), i_241))), default(Val))));
_ = J.M(J.Get(J.Get(G_202, N.cisles, ref S[699]), N.bells, ref S[700]), N.forEach, ref S[701], J.F2((_78, b_242, i_243) => add_219(J.Get(b_242, N.pos, ref S[702]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_203, N.cisles, ref S[703]), N.bells, ref S[704]), i_243))), default(Val))));
_ = J.M(J.Get(J.Get(G_202, N.cisles, ref S[705]), N.nests, ref S[706]), N.forEach, ref S[707], J.F2((_79, n_244, i_245) => add_219(J.Get(n_244, N.pos, ref S[708]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_203, N.cisles, ref S[709]), N.nests, ref S[710]), i_245))), default(Val))));
_ = J.M(J.Get(J.Get(G_202, N.rime, ref S[711]), N.fires, ref S[712]), N.forEach, ref S[713], J.F2((_80, f_246, i_247) => add_219(J.Get(f_246, N.pos, ref S[714]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_203, N.rime, ref S[715]), N.fires, ref S[716]), i_247))), default(Val))));
_ = J.M(J.Get(J.Get(G_202, N.clock, ref S[717]), N.clocks, ref S[718]), N.forEach, ref S[719], J.F2((_81, c_248, i_249) => add_219(J.Get(c_248, N.pos, ref S[720]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_203, N.clock, ref S[721]), N.clocks, ref S[722]), i_249))), default(Val))));
_ = J.M(J.Get(J.Get(G_202, N.tide, ref S[723]), N.shrines, ref S[724]), N.forEach, ref S[725], J.F2((_82, c_250, i_251) => add_219(J.Get(c_250, N.pos, ref S[726]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_203, N.tide, ref S[727]), N.shrines, ref S[728]), i_251))), default(Val))));
_ = J.M(J.Get(J.Get(G_202, N.bloom, ref S[729]), N.mesas, ref S[730]), N.forEach, ref S[731], J.F1((_83, m_252) => add_219(J.Get(m_252, N.c, ref S[732]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_203, N.bloom, ref S[733]), N.flowers, ref S[734]), J.Get(m_252, N.k, ref S[735])))), default(Val))));
_ = J.M(J.Get(J.Get(G_202, N.moon, ref S[736]), N.bridges, ref S[737]), N.forEach, ref S[738], J.F1((_84, b_253) => add_219(J.Get(J.Get(b_253, N.beacon, ref S[739]), N.pos, ref S[740]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_203, N.moon, ref S[741]), N.beacons, ref S[742]), J.Get(b_253, N.k, ref S[743])))), default(Val))));
_ = J.M(J.Get(J.Get(G_202, N.dune, ref S[744]), N.dials, ref S[745]), N.forEach, ref S[746], J.F1((_85, d_254) => add_219(J.Get(d_254, N.pos, ref S[747]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_203, N.dune, ref S[748]), N.dials, ref S[749]), J.Get(d_254, N.i, ref S[750])))), default(Val))));
_ = J.M(J.Get(J.Get(G_202, N.storm, ref S[751]), N.rods, ref S[752]), N.forEach, ref S[753], J.F1((_86, r_255) => add_219(J.Get(r_255, N.pos, ref S[754]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_203, N.storm, ref S[755]), N.rods, ref S[756]), J.Get(r_255, N.i, ref S[757])))), default(Val))));
_ = J.M(J.Get(J.Get(G_202, N.prism, ref S[758]), N.lamps, ref S[759]), N.forEach, ref S[760], J.F1((_87, l_256) => add_219(J.Get(l_256, N.pos, ref S[761]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_203, N.prism, ref S[762]), N.lamps, ref S[763]), J.Get(l_256, N.i, ref S[764])))), default(Val))));
_ = J.M(J.Get(J.Get(G_202, N.echo, ref S[765]), N.lamps, ref S[766]), N.forEach, ref S[767], J.F1((_88, l_257) => add_219(J.Get(l_257, N.pos, ref S[768]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_203, N.echo, ref S[769]), N.lamps, ref S[770]), J.Get(l_257, N.i, ref S[771])))), default(Val))));
_ = J.M(J.Get(J.Get(G_202, N.cap, ref S[772]), N.lamps, ref S[773]), N.forEach, ref S[774], J.F1((_89, l_258) => add_219(J.Get(l_258, N.pos, ref S[775]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_203, N.cap, ref S[776]), N.lamps, ref S[777]), J.Get(l_258, N.i, ref S[778])))), default(Val))));
_ = J.M(J.Get(J.Get(G_202, N.bub, ref S[779]), N.lamps, ref S[780]), N.forEach, ref S[781], J.F1((_90, l_259) => add_219(J.Get(l_259, N.pos, ref S[782]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_203, N.bub, ref S[783]), N.lamps, ref S[784]), J.Get(l_259, N.pearl, ref S[785])))), default(Val))));
_ = J.M(J.Get(J.Get(G_202, N.tee, ref S[786]), N.lamps, ref S[787]), N.forEach, ref S[788], J.F1((_91, l_260) => add_219(J.Get(l_260, N.pos, ref S[789]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_203, N.tee, ref S[790]), N.lamps, ref S[791]), J.Get(l_260, N.i, ref S[792])))), default(Val))));
_ = J.M(J.Get(J.Get(G_202, N.roll, ref S[793]), N.gongs, ref S[794]), N.forEach, ref S[795], J.F1((_92, g_261) => add_219(J.Get(g_261, N.pos, ref S[796]), "lamp", (Val)(!!J.T(J.GetK(J.Get(J.Get(s_203, N.roll, ref S[797]), N.gongs, ref S[798]), J.Get(g_261, N.i, ref S[799])))), default(Val))));
{ Arr t56 = J.It(J.Get(G_202, N.arenaLamps, ref S[800])); for (int it56 = 0; it56 < t56.n; it56++) { Val l_262 = t56.a[it56];
{ _ = add_219(J.Get(l_262, N.pos, ref S[801]), "lamp", (J.T(out Val t57, J.Get(l_262, N.lit, ref S[802])) ? t57 : J.Get(s_203, N.heart3, ref S[803])), default(Val));
} } }
{ Arr t58 = J.Walk(J.Get(G_202, N.heartOf, ref S[804])); for (int it58 = 0; it58 < t58.n; it58++) { string id_263 = J.S(t58.a[it58]);
{ Val h_264 = J.GetK(J.Get(G_202, N.heartOf, ref S[805]), id_263);
if (J.T((J.NN(out Val t59, h_264) ? J.Get(t59, N.pos, ref S[806]) : default(Val)))) { _ = add_219(J.Get(h_264, N.pos, ref S[807]), "heart", (Val)(!!J.T(J.GetK(s_203, J.Get(J.GetK(I_204, id_263), N.flag, ref S[808])))), default(Val));
}
} } }
{ Arr t60 = J.It(J.Get(J.Get(G_202, N.guardians, ref S[809]), N.all, ref S[810])); for (int it60 = 0; it60 < t60.n; it60++) { Val g_265 = t60.a[it60];
{ if (J.T(J.GetK(s_203, (J.NN(out Val t61, J.GetK(I_204, J.Get(g_265, N.isle, ref S[811]))) ? J.Get(t61, N.flag, ref S[812]) : default(Val))))) { _ = add_219(J.Get(g_265, N.home, ref S[813]), "guard", J.Get(g_265, N.dead, ref S[814]), default(Val));
}
} } }
{ Arr t62 = J.It(J.Get(J.Get(G_202, N.quests, ref S[815]), N.all, ref S[816])); for (int it62 = 0; it62 < t62.n; it62++) { Val b_266 = t62.a[it62];
{ if (!J.T(J.Get(b_266, N.taken, ref S[817]))) { _ = add_219(J.Get(b_266, N.pos, ref S[818]), "bloom", (Val)(false), default(Val));
}
} } }
{ Arr t63 = J.It(J.Get(G_202, N.caches, ref S[819])); for (int it63 = 0; it63 < t63.n; it63++) { Val c_267 = t63.a[it63];
{ if (!J.T(J.GetK(J.Get(s_203, N.caches, ref S[820]), J.Get(c_267, N.to, ref S[821])))) { _ = add_219(J.Get(c_267, N.pos, ref S[822]), "cache", (Val)(false), default(Val));
}
} } }
{ Arr t64 = J.Walk(J.Get(G_202, N.wisps, ref S[823])); for (int it64 = 0; it64 < t64.n; it64++) { string k_268 = J.S(t64.a[it64]);
{ if (!J.T(J.M(J.Get(s_203, N.wisps, ref S[824]), N.includes, ref S[825], k_268))) { _ = add_219(J.Get(J.Get(J.GetK(J.Get(G_202, N.wisps, ref S[826]), k_268), N.obj, ref S[827]), N.position, ref S[828]), "wisp", (Val)(false), J.GetK(WISP_COL_21, k_268));
}
} } }
if (J.T(J.Get(G_202, N.ferryStone, ref S[829]))) { _ = add_219(J.O(L12, J.X(J.Get(G_202, N.ferryStone, ref S[830]), ref S[831]), J.Z(J.Get(G_202, N.ferryStone, ref S[832]), ref S[833])), "ferry", (Val)(false), default(Val));
}
if (J.T((J.NN(out Val t65, J.Get(G_202, N.voyage, ref S[834])) ? J.Get(J.Get(t65, N.ship, ref S[835]), N.visible, ref S[836]) : default(Val)))) { _ = add_219(J.Get(J.Get(J.Get(G_202, N.voyage, ref S[837]), N.ship, ref S[838]), N.position, ref S[839]), "ship", (Val)(false), default(Val));
}
if (J.T(J.Get(G_202, N.keeper, ref S[840]))) { _ = add_219(J.Get(J.Get(G_202, N.keeper, ref S[841]), N.pos, ref S[842]), "sable", (Val)(false), default(Val));
}
if (J.T((J.NN(out Val t66, J.Get(G_202, N.ray, ref S[843])) ? J.M(t66, N.mapMark, ref S[844]) : default(Val)))) { _ = add_219(J.M(J.Get(G_202, N.ray, ref S[845]), N.mapMark, ref S[846]), "ray", (Val)(false), default(Val));
}
if ((J.T((J.NN(out Val t67, J.Get(s_203, N.tower, ref S[847])) ? J.Get(t67, N.done, ref S[848]) : default(Val))) && J.T(J.Get(G_202, N.missions, ref S[849])))) { Val M_269 = J.Get(G_202, N.missions, ref S[850]);
{ Arr t68 = J.Walk(J.Get(M_269, N.tokens, ref S[851])); for (int it68 = 0; it68 < t68.n; it68++) { string id_270 = J.S(t68.a[it68]);
{ if (!J.T((J.NN(out Val t69, J.Get(M_269, N.open, ref S[852])) ? J.CS(t69, M_269, id_270) : default(Val)))) { continue;
}
if (!J.T(J.M(M_269, N.done, ref S[853], id_270, "tokens"))) { _ = J.M(J.GetK(J.Get(M_269, N.tokens, ref S[854]), id_270), N.forEach, ref S[855], J.F1((_93, t_271) => (J.T(out Val t70, (Val)(!J.T(J.Get(t_271, N.got, ref S[856])))) ? add_219(J.Get(t_271, N.p, ref S[857]), "shard", (Val)(false), default(Val)) : t70)));
}
if (!J.T(J.M(M_269, N.done, ref S[858], id_270, "stones"))) { _ = J.M(J.GetK(J.Get(M_269, N.stones, ref S[859]), id_270), N.forEach, ref S[860], J.F1((_94, t_272) => (J.T(out Val t71, (Val)(!J.T(J.Get(t_272, N.broken, ref S[861])))) ? add_219(J.Get(t_272, N.p, ref S[862]), "shard", (Val)(false), default(Val)) : t71)));
}
if ((!J.T(J.M(M_269, N.done, ref S[863], id_270, "chief")) && J.T(J.GetK(J.Get(M_269, N.chiefAt, ref S[864]), id_270)))) { _ = add_219(J.GetK(J.Get(M_269, N.chiefAt, ref S[865]), id_270), "shard", (Val)(false), default(Val));
}
} } }
}
if ((J.T((J.NN(out Val t72, J.Get(s_203, N.spin, ref S[866])) ? J.Get(t72, N.done, ref S[867]) : default(Val))) && J.T(J.Get(G_202, N.sparks, ref S[868])))) { { Arr t73 = J.It(J.Get(G_202, N.sparks, ref S[869])); for (int it73 = 0; it73 < t73.n; it73++) { Val sp_273 = t73.a[it73];
{ if ((!J.T(J.Get(sp_273, N.taken, ref S[870])) && !J.T((J.NN(out Val t74, J.Get(s_203, N.sparks, ref S[871])) ? J.GetK(t74, J.Get(sp_273, N.id, ref S[872])) : default(Val))))) { _ = add_219(J.Get(sp_273, N.pos, ref S[873]), "spark", (Val)(false), default(Val));
}
} } }
}
Val nx_220 = J.M(self, N.next, ref S[874]);
if ((J.T((J.NN(out Val t75, nx_220) ? J.Get(t75, N.at, ref S[875]) : default(Val))) && J.Eq(J.C(worldOfLevel_15, J.M(self, N.near, ref S[876], J.Get(nx_220, N.at, ref S[877]))), J.Get(self, N.world, ref S[878])))) { _ = add_219(J.Get(nx_220, N.at, ref S[879]), "next", (Val)(false), default(Val));
}
_ = J.Set(self, N.marks, ref S[880], mk_218);
{ Arr t76 = J.It(mk_218); for (int it76 = 0; it76 < t76.n; it76++) { Val m_274 = t76.a[it76];
{ if (((((J.Xn(m_274, ref S[883]) < J.Gn(L_209, N.x0, ref S[884])) || (J.Xn(m_274, ref S[887]) > J.Gn(L_209, N.x1, ref S[888]))) || (J.Zn(m_274, ref S[891]) < J.Gn(L_209, N.z0, ref S[892]))) || (J.Zn(m_274, ref S[895]) > J.Gn(L_209, N.z1, ref S[896])))) { continue;
}
_ = J.M(self, N.mark, ref S[897], ctx_210, X_214(J.Xn(m_274, ref S[898])), Z_215(J.Zn(m_274, ref S[899])), m_274, u_216, pulse_217);
} } }
_ = J.Set(ctx_210, N.textAlign, ref S[900], "center");
_ = J.Set(ctx_210, N.textBaseline, ref S[901], "middle");
_ = J.Set(ctx_210, N.lineJoin, ref S[902], "round");
{ Arr t77 = J.It(J.Get(L_209, N.isl, ref S[903])); for (int it77 = 0; it77 < t77.n; it77++) { Val i_275 = t77.a[it77];
{ Val lv_276 = M_world.LEVEL_OF_120(J.Get(i_275, N.id, ref S[904]));
if (((J.T(J.M(lv_276, N.startsWith, ref S[905], "road-")) || ((J.N(J.Get(i_275, N.R, ref S[907])) < 10d) && !J.Eq(J.Get(i_275, N.id, ref S[908]), (Val)("keep")))) || J.Eq(J.Get(i_275, N.id, ref S[909]), (Val)("arena")))) { continue;
}
Val name_277 = (J.T(out Val t78, J.GetK(LABEL_18, J.Get(i_275, N.id, ref S[910]))) ? t78 : (J.T(out Val t79, J.GetK(I_204, J.Get(i_275, N.id, ref S[911]))) ? J.Get(J.GetK(I_204, J.Get(i_275, N.id, ref S[912])), N.name, ref S[913]) : t79));
if (!J.T(name_277)) { continue;
}
bool big_278 = ((J.N(J.Get(i_275, N.R, ref S[916])) * J.N((J.T(out Val t81, J.Get(i_275, N.S, ref S[917])) ? t81 : (Val)(1d)))) > 30d);
double y_279 = Z_215((J.Gn(i_275, N.cz, ref S[918]) - ((J.N(J.Get(i_275, N.R, ref S[919])) * J.N((J.T(out Val t82, J.Get(i_275, N.S, ref S[920])) ? t82 : (Val)(1d)))) * 0.55d)));
_ = J.Set(ctx_210, N.font, ref S[921], string.Concat(J.S(((big_278 ? 2.6d : 2d) * u_216)), "px Alegreya, Georgia, serif"));
_ = J.Set(ctx_210, N.lineWidth, ref S[922], (u_216 * 0.6d));
_ = J.Set(ctx_210, N.strokeStyle, ref S[923], "rgba(8,10,22,.85)");
_ = J.M(ctx_210, N.strokeText, ref S[924], name_277, X_214(J.Gn(i_275, N.cx, ref S[925])), y_279);
_ = J.Set(ctx_210, N.fillStyle, ref S[930], (((J.T(J.GetK(s_203, (J.NN(out Val t83, J.GetK(I_204, J.Get(i_275, N.id, ref S[926]))) ? J.Get(t83, N.flag, ref S[927]) : default(Val)))) || J.Eq(J.Get(i_275, N.id, ref S[928]), (Val)("home"))) || J.Eq(J.Get(i_275, N.id, ref S[929]), (Val)("keep"))) ? "#ffe7b0" : "#c9cfe0"));
_ = J.M(ctx_210, N.fillText, ref S[931], name_277, X_214(J.Gn(i_275, N.cx, ref S[932])), y_279);
} } }
if (J.Eq(J.C(worldOfLevel_15, J.Get(G_202, N.level, ref S[933])), J.Get(self, N.world, ref S[934]))) { Val p_280 = J.Get(J.Get(G_202, N.player, ref S[935]), N.pos, ref S[936]);
Val yw_281 = (J.NN(out Val t84, (J.NN(out Val t85, J.Get(Lib.g_window, N.__cam, ref S[937])) ? J.Get(t85, N.yaw, ref S[938]) : default(Val))) ? t84 : J.Get(J.Get(G_202, N.player, ref S[939]), N.yaw, ref S[940]));
double f_282 = Lib.Atan2((-Lib.Sin(J.N(yw_281))), Lib.Cos(J.N(yw_281)));
_ = J.M(ctx_210, N.save, ref S[941]);
_ = J.M(ctx_210, N.translate, ref S[942], X_214(J.Xn(p_280, ref S[943])), Z_215(J.Zn(p_280, ref S[944])));
_ = J.M(ctx_210, N.rotate, ref S[945], f_282);
_ = J.M(ctx_210, N.beginPath, ref S[946]);
_ = J.M(ctx_210, N.arc, ref S[947], 0d, 0d, (u_216 * (2.2d + (pulse_217 * 0.6d))), 0d, 7d);
_ = J.Set(ctx_210, N.fillStyle, ref S[948], "rgba(255,230,150,.18)");
_ = J.M(ctx_210, N.fill, ref S[949]);
_ = J.M(ctx_210, N.beginPath, ref S[950]);
_ = J.M(ctx_210, N.moveTo, ref S[951], 0d, ((-u_216) * 1.8d));
_ = J.M(ctx_210, N.lineTo, ref S[952], (u_216 * 1.15d), (u_216 * 1.2d));
_ = J.M(ctx_210, N.lineTo, ref S[953], 0d, (u_216 * 0.55d));
_ = J.M(ctx_210, N.lineTo, ref S[954], ((-u_216) * 1.15d), (u_216 * 1.2d));
_ = J.M(ctx_210, N.closePath, ref S[955]);
_ = J.Set(ctx_210, N.fillStyle, ref S[956], "#ffd36a");
_ = J.Set(ctx_210, N.strokeStyle, ref S[957], "#1a1206");
_ = J.Set(ctx_210, N.lineWidth, ref S[958], (u_216 * 0.3d));
_ = J.M(ctx_210, N.fill, ref S[959]);
_ = J.M(ctx_210, N.stroke, ref S[960]);
_ = J.M(ctx_210, N.restore, ref S[961]);
}
if ((!J.T(J.Get(self, N.side, ref S[962])) || !J.Eq(J.Get(self, N.side, ref S[963]), J.Add(J.Get(self, N.world, ref S[964]), J.Get(self, N.lastKey, ref S[965]))))) { _ = J.M(self, N.drawSide, ref S[966]);
}
return default(Val);
}
public static Val Atlas_23_mark(Val self, Val ctx_283, Val x_284, Val y_285, Val m_286, Val u_287, Val pulse_288) { _ = J.M(ctx_283, N.save, ref S[967]);
_ = J.M(ctx_283, N.translate, ref S[968], x_284, y_285);
_ = J.Set(ctx_283, N.lineWidth, ref S[969], (J.N(u_287) * 0.28d));
if (J.Eq(J.Get(m_286, N.kind, ref S[970]), (Val)("lamp"))) { _ = J.M(ctx_283, N.beginPath, ref S[971]);
_ = J.M(ctx_283, N.arc, ref S[972], 0d, 0d, (J.N(u_287) * 0.95d), 0d, 7d);
if (J.T(J.Get(m_286, N.done, ref S[973]))) { _ = J.Set(ctx_283, N.fillStyle, ref S[974], "#ffc24a");
_ = J.M(ctx_283, N.fill, ref S[975]);
_ = J.Set(ctx_283, N.strokeStyle, ref S[976], "#3a2205");
_ = J.M(ctx_283, N.stroke, ref S[977]);
} else { _ = J.Set(ctx_283, N.strokeStyle, ref S[978], string.Concat("rgba(255,255,255,", J.S((0.55d + (J.N(pulse_288) * 0.45d))), ")"));
_ = J.Set(ctx_283, N.lineWidth, ref S[979], (J.N(u_287) * 0.4d));
_ = J.M(ctx_283, N.stroke, ref S[980]);
_ = J.Set(ctx_283, N.fillStyle, ref S[981], "rgba(10,14,30,.6)");
_ = J.M(ctx_283, N.fill, ref S[982]);
}
} else if (J.Eq(J.Get(m_286, N.kind, ref S[983]), (Val)("heart"))) { double r_289 = (J.N(u_287) * 1.5d);
_ = J.M(ctx_283, N.beginPath, ref S[984]);
_ = J.M(ctx_283, N.moveTo, ref S[985], 0d, (-r_289));
_ = J.M(ctx_283, N.lineTo, ref S[986], (r_289 * 0.7d), 0d);
_ = J.M(ctx_283, N.lineTo, ref S[987], 0d, r_289);
_ = J.M(ctx_283, N.lineTo, ref S[988], ((-r_289) * 0.7d), 0d);
_ = J.M(ctx_283, N.closePath, ref S[989]);
_ = J.Set(ctx_283, N.fillStyle, ref S[991], (J.T(J.Get(m_286, N.done, ref S[990])) ? "#fff0b0" : "rgba(150,160,190,.9)"));
_ = J.Set(ctx_283, N.strokeStyle, ref S[993], (J.T(J.Get(m_286, N.done, ref S[992])) ? "#a06a10" : "#1a2034"));
_ = J.M(ctx_283, N.fill, ref S[994]);
_ = J.M(ctx_283, N.stroke, ref S[995]);
} else if (J.Eq(J.Get(m_286, N.kind, ref S[996]), (Val)("spark"))) { _ = J.Set(ctx_283, N.fillStyle, ref S[997], "#ffb8e0");
_ = J.Set(ctx_283, N.strokeStyle, ref S[998], "#3a1030");
_ = J.M(ctx_283, N.beginPath, ref S[999]);
{ double k_290 = 0d;
for (; (k_290 < 8d); k_290++) { { double a_291 = (k_290 * 0.7854d);
double r_292 = (J.T((k_290 % 2d)) ? (J.N(u_287) * 0.3d) : (J.N(u_287) * 0.75d));
_ = J.M(ctx_283, N.lineTo, ref S[1000], (Lib.Cos(a_291) * r_292), (Lib.Sin(a_291) * r_292));
} } }
_ = J.M(ctx_283, N.closePath, ref S[1001]);
_ = J.M(ctx_283, N.fill, ref S[1002]);
_ = J.M(ctx_283, N.stroke, ref S[1003]);
} else if (J.Eq(J.Get(m_286, N.kind, ref S[1004]), (Val)("bloom"))) { _ = J.Set(ctx_283, N.fillStyle, ref S[1005], "#ff8fc0");
_ = J.Set(ctx_283, N.strokeStyle, ref S[1006], "#3a1024");
{ double k_293 = 0d;
for (; (k_293 < 5d); k_293++) { { double a_294 = (k_293 * 1.2566d);
_ = J.M(ctx_283, N.beginPath, ref S[1007]);
_ = J.M(ctx_283, N.arc, ref S[1008], ((Lib.Cos(a_294) * J.N(u_287)) * 0.55d), ((Lib.Sin(a_294) * J.N(u_287)) * 0.55d), (J.N(u_287) * 0.42d), 0d, 7d);
_ = J.M(ctx_283, N.fill, ref S[1009]);
} } }
_ = J.M(ctx_283, N.beginPath, ref S[1010]);
_ = J.M(ctx_283, N.arc, ref S[1011], 0d, 0d, (J.N(u_287) * 0.3d), 0d, 7d);
_ = J.Set(ctx_283, N.fillStyle, ref S[1012], "#ffe28a");
_ = J.M(ctx_283, N.fill, ref S[1013]);
} else if (J.Eq(J.Get(m_286, N.kind, ref S[1014]), (Val)("wisp"))) { _ = J.M(ctx_283, N.beginPath, ref S[1015]);
_ = J.M(ctx_283, N.arc, ref S[1016], 0d, 0d, (J.N(u_287) * (0.9d + (J.N(pulse_288) * 0.35d))), 0d, 7d);
_ = J.Set(ctx_283, N.fillStyle, ref S[1018], J.Get(m_286, N.col, ref S[1017]));
_ = J.Set(ctx_283, N.shadowColor, ref S[1020], J.Get(m_286, N.col, ref S[1019]));
_ = J.Set(ctx_283, N.shadowBlur, ref S[1021], (J.N(u_287) * 2d));
_ = J.M(ctx_283, N.fill, ref S[1022]);
} else if (J.Eq(J.Get(m_286, N.kind, ref S[1023]), (Val)("cache"))) { _ = J.Set(ctx_283, N.fillStyle, ref S[1024], "#c88a4a");
_ = J.Set(ctx_283, N.strokeStyle, ref S[1025], "#2a1606");
_ = J.M(ctx_283, N.fillRect, ref S[1026], ((-J.N(u_287)) * 0.8d), ((-J.N(u_287)) * 0.55d), (J.N(u_287) * 1.6d), (J.N(u_287) * 1.1d));
_ = J.M(ctx_283, N.strokeRect, ref S[1027], ((-J.N(u_287)) * 0.8d), ((-J.N(u_287)) * 0.55d), (J.N(u_287) * 1.6d), (J.N(u_287) * 1.1d));
} else if (J.Eq(J.Get(m_286, N.kind, ref S[1028]), (Val)("guard"))) { _ = J.M(ctx_283, N.beginPath, ref S[1029]);
_ = J.M(ctx_283, N.arc, ref S[1030], 0d, 0d, (J.N(u_287) * 1.2d), 0d, 7d);
_ = J.Set(ctx_283, N.fillStyle, ref S[1032], (J.T(J.Get(m_286, N.done, ref S[1031])) ? "#9fe0a0" : "#e0504a"));
_ = J.Set(ctx_283, N.strokeStyle, ref S[1033], "#1a0a0a");
_ = J.M(ctx_283, N.fill, ref S[1034]);
_ = J.M(ctx_283, N.stroke, ref S[1035]);
_ = J.Set(ctx_283, N.fillStyle, ref S[1036], "#1a0a0a");
_ = J.Set(ctx_283, N.font, ref S[1037], string.Concat("bold ", J.S((J.N(u_287) * 1.5d)), "px sans-serif"));
_ = J.Set(ctx_283, N.textAlign, ref S[1038], "center");
_ = J.Set(ctx_283, N.textBaseline, ref S[1039], "middle");
_ = J.M(ctx_283, N.fillText, ref S[1040], (J.T(J.Get(m_286, N.done, ref S[1041])) ? "✓" : "!"), 0d, (J.N(u_287) * 0.1d));
} else if (J.Eq(J.Get(m_286, N.kind, ref S[1042]), (Val)("ferry"))) { _ = J.M(ctx_283, N.beginPath, ref S[1043]);
_ = J.M(ctx_283, N.arc, ref S[1044], 0d, 0d, (J.N(u_287) * 1d), 0d, 7d);
_ = J.Set(ctx_283, N.fillStyle, ref S[1045], "#7fe6ff");
_ = J.Set(ctx_283, N.strokeStyle, ref S[1046], "#0a2a34");
_ = J.M(ctx_283, N.fill, ref S[1047]);
_ = J.M(ctx_283, N.stroke, ref S[1048]);
} else if (J.Eq(J.Get(m_286, N.kind, ref S[1049]), (Val)("ship"))) { _ = J.Set(ctx_283, N.fillStyle, ref S[1050], "#e8d2a0");
_ = J.Set(ctx_283, N.strokeStyle, ref S[1051], "#2a1a08");
_ = J.M(ctx_283, N.beginPath, ref S[1052]);
_ = J.M(ctx_283, N.moveTo, ref S[1053], ((-J.N(u_287)) * 1.4d), ((-J.N(u_287)) * 0.2d));
_ = J.M(ctx_283, N.lineTo, ref S[1054], (J.N(u_287) * 1.4d), ((-J.N(u_287)) * 0.2d));
_ = J.M(ctx_283, N.lineTo, ref S[1055], (J.N(u_287) * 0.9d), (J.N(u_287) * 0.8d));
_ = J.M(ctx_283, N.lineTo, ref S[1056], ((-J.N(u_287)) * 0.9d), (J.N(u_287) * 0.8d));
_ = J.M(ctx_283, N.closePath, ref S[1057]);
_ = J.M(ctx_283, N.fill, ref S[1058]);
_ = J.M(ctx_283, N.stroke, ref S[1059]);
_ = J.M(ctx_283, N.beginPath, ref S[1060]);
_ = J.M(ctx_283, N.moveTo, ref S[1061], 0d, ((-J.N(u_287)) * 0.2d));
_ = J.M(ctx_283, N.lineTo, ref S[1062], 0d, ((-J.N(u_287)) * 1.6d));
_ = J.M(ctx_283, N.lineTo, ref S[1063], (J.N(u_287) * 0.9d), ((-J.N(u_287)) * 0.5d));
_ = J.M(ctx_283, N.closePath, ref S[1064]);
_ = J.M(ctx_283, N.fill, ref S[1065]);
_ = J.M(ctx_283, N.stroke, ref S[1066]);
} else if (J.Eq(J.Get(m_286, N.kind, ref S[1067]), (Val)("ray"))) { _ = J.Set(ctx_283, N.fillStyle, ref S[1068], "#5fd0ff");
_ = J.Set(ctx_283, N.strokeStyle, ref S[1069], "#06202c");
_ = J.M(ctx_283, N.beginPath, ref S[1070]);
_ = J.M(ctx_283, N.moveTo, ref S[1071], 0d, ((-J.N(u_287)) * 0.8d));
_ = J.M(ctx_283, N.quadraticCurveTo, ref S[1072], (J.N(u_287) * 1.2d), ((-J.N(u_287)) * 0.5d), (J.N(u_287) * 1.7d), (J.N(u_287) * 0.5d));
_ = J.M(ctx_283, N.quadraticCurveTo, ref S[1073], (J.N(u_287) * 0.6d), (J.N(u_287) * 0.2d), 0d, (J.N(u_287) * 0.9d));
_ = J.M(ctx_283, N.quadraticCurveTo, ref S[1074], ((-J.N(u_287)) * 0.6d), (J.N(u_287) * 0.2d), ((-J.N(u_287)) * 1.7d), (J.N(u_287) * 0.5d));
_ = J.M(ctx_283, N.quadraticCurveTo, ref S[1075], ((-J.N(u_287)) * 1.2d), ((-J.N(u_287)) * 0.5d), 0d, ((-J.N(u_287)) * 0.8d));
_ = J.M(ctx_283, N.fill, ref S[1076]);
_ = J.M(ctx_283, N.stroke, ref S[1077]);
} else if (J.Eq(J.Get(m_286, N.kind, ref S[1078]), (Val)("next"))) { double r_295 = (J.N(u_287) * (1.7d + (J.N(pulse_288) * 0.5d)));
_ = J.M(ctx_283, N.beginPath, ref S[1079]);
{ double k_296 = 0d;
for (; (k_296 < 10d); k_296++) { { double a_297 = (((k_296 * Math.PI) / 5d) - (Math.PI / 2d));
double q_298 = (J.T((k_296 % 2d)) ? (r_295 * 0.45d) : r_295);
_ = J.M(ctx_283, N.lineTo, ref S[1080], (Lib.Cos(a_297) * q_298), (Lib.Sin(a_297) * q_298));
} } }
_ = J.M(ctx_283, N.closePath, ref S[1081]);
_ = J.Set(ctx_283, N.fillStyle, ref S[1082], "#ffe680");
_ = J.Set(ctx_283, N.shadowColor, ref S[1083], "#ffd040");
_ = J.Set(ctx_283, N.shadowBlur, ref S[1084], (J.N(u_287) * 2.5d));
_ = J.M(ctx_283, N.fill, ref S[1085]);
_ = J.Set(ctx_283, N.shadowBlur, ref S[1086], 0d);
_ = J.Set(ctx_283, N.strokeStyle, ref S[1087], "#3a2a00");
_ = J.M(ctx_283, N.stroke, ref S[1088]);
} else if (J.Eq(J.Get(m_286, N.kind, ref S[1089]), (Val)("shard"))) { double r_299 = (J.N(u_287) * 0.9d);
_ = J.M(ctx_283, N.beginPath, ref S[1090]);
{ double k_300 = 0d;
for (; (k_300 < 8d); k_300++) { { double a_301 = ((k_300 * Math.PI) / 4d);
double q_302 = (J.T((k_300 % 2d)) ? (r_299 * 0.4d) : r_299);
_ = J.M(ctx_283, N.lineTo, ref S[1091], (Lib.Cos(a_301) * q_302), (Lib.Sin(a_301) * q_302));
} } }
_ = J.M(ctx_283, N.closePath, ref S[1092]);
_ = J.Set(ctx_283, N.fillStyle, ref S[1093], "#ffe27a");
_ = J.Set(ctx_283, N.strokeStyle, ref S[1094], "#3a2a05");
_ = J.M(ctx_283, N.fill, ref S[1095]);
_ = J.M(ctx_283, N.stroke, ref S[1096]);
} else if (J.Eq(J.Get(m_286, N.kind, ref S[1097]), (Val)("sable"))) { _ = J.M(ctx_283, N.beginPath, ref S[1098]);
_ = J.M(ctx_283, N.arc, ref S[1099], 0d, 0d, (J.N(u_287) * 0.8d), 0d, 7d);
_ = J.Set(ctx_283, N.fillStyle, ref S[1100], "#ffd98a");
_ = J.Set(ctx_283, N.strokeStyle, ref S[1101], "#2a1a06");
_ = J.M(ctx_283, N.fill, ref S[1102]);
_ = J.M(ctx_283, N.stroke, ref S[1103]);
}












_ = J.M(ctx_283, N.restore, ref S[1104]);
return default(Val);
}
public static Val Atlas_23_drawSide(Val self) { Val s_304 = default(Val);
Val I_305 = default(Val);
Val G_303 = J.Get(self, N.G, ref S[1105]);
s_304 = J.Get(G_303, N.state, ref S[1106]);
I_305 = J.Get(self, N.ISLE, ref S[1107]);
bool here_306 = J.Eq(J.C(worldOfLevel_15, J.Get(G_303, N.level, ref S[1108])), J.Get(self, N.world, ref S[1109]));
_ = J.Set(self, N.side, ref S[1112], J.Add(J.Get(self, N.world, ref S[1110]), J.Get(self, N.lastKey, ref S[1111])));
_ = J.Set(__12("atlas-title"), N.textContent, ref S[1114], J.GetK(WORLD_NAME_13, J.Get(self, N.world, ref S[1113])));
Val isles_307 = J.M(Lib.Object_keys(I_305), N.filter, ref S[1115], J.F1((_97, id_313) => (Val)(J.Eq(J.C(worldOfLevel_15, id_313), J.Get(self, N.world, ref S[1116])))));
double awake_308 = J.Len(J.M(isles_307, N.filter, ref S[1117], J.F1((_98, id_314) => J.GetK(s_304, J.Get(J.GetK(I_305, id_314), N.flag, ref S[1118])))));
_ = J.Set(__12("atlas-sub"), N.innerHTML, ref S[1119], string.Concat("Hearts awake &nbsp;", J.S(awake_308), " / ", J.S(J.Len(isles_307))));
Val g_309 = (J.T(out Val t88, (Val)(here_306)) ? J.M(self, N.goals, ref S[1120], J.Get(G_303, N.level, ref S[1121])) : t88);
_ = J.Set(__12("atlas-list"), N.innerHTML, ref S[1129], (J.T(g_309) ? (string.Concat("<div class=\"tk-title\">You are on ", J.S(J.Get(g_309, N.title, ref S[1122])), "</div>") + J.S(J.M(self, N.rowsHtml, ref S[1123], g_309))) : ("<div class=\"tk-title\">Still asleep</div>" + J.S((J.T(out Val t90, J.M(J.M(J.M(isles_307, N.filter, ref S[1124], J.F1((_99, id_315) => (Val)(!J.T(J.GetK(s_304, J.Get(J.GetK(I_305, id_315), N.flag, ref S[1125])))))), N.map, ref S[1126], J.F1((_100, id_316) => (Val)(string.Concat("<div class=\"tk-row\"><i></i><b>", J.S(J.Get(J.GetK(I_305, id_316), N.name, ref S[1127])), "</b></div>")))), N.join, ref S[1128], "")) ? t90 : (Val)("<div class=\"tk-row done\"><i>&#10003;</i><b>All awake</b></div>"))))));
Val nx_310 = J.M(self, N.next, ref S[1130]);
if (J.T(nx_310)) { _ = J.Set(J.Tmp(out Val t91, __12("atlas-list")), N.innerHTML, ref S[1133], J.Add(J.Get(t91, N.innerHTML, ref S[1131]), (Val)(string.Concat("<div class=\"tk-next\"><span>Next</span>", J.S(J.Get(nx_310, N.t, ref S[1132])), "</div>"))));
}
Val key_311 = J.A(J.A("next", "Next"), J.A("lamp", "Goal"), J.A("lampdone", "Done"), J.A("heart", "Heartstone"), J.A("bloom", "Heart blossom trial"), J.A("spark", "Lost sparkling"), J.A("wisp", "Wisp to befriend"), J.A("cache", "Wayfarer's cache"), J.A("guard", "Guardian"), J.A("ship", "Sky-ship"), J.A("ferry", "Ferry stone"), J.A("sable", "Sable"), J.A("ray", "Loft the skyray"));
_ = J.Set(__12("atlas-key"), N.innerHTML, ref S[1136], J.M(J.M(key_311, N.map, ref S[1134], J.F1((_101, p101_0) => { Val k_317 = J.At(p101_0, 0d);
Val t_318 = J.At(p101_0, 1d);
return (Val)(string.Concat(new string[] { "<div class=\"key\"><canvas data-k=\"", J.S(k_317), "\" width=\"40\" height=\"40\"></canvas>", J.S(t_318), "</div>" })); })), N.join, ref S[1135], ""));
{ Arr t93 = J.It(J.M(__12("atlas-key"), N.querySelectorAll, ref S[1137], "canvas")); for (int it93 = 0; it93 < t93.n; it93++) { Val c_319 = t93.a[it93];
{ Val k_320 = J.Get(J.Get(c_319, N.dataset, ref S[1138]), N.k, ref S[1139]);
Val ctx_321 = J.M(c_319, N.getContext, ref S[1140], "2d");
_ = J.M(self, N.mark, ref S[1141], ctx_321, 20d, 20d, J.O(L17, (J.Eq(k_320, (Val)("lampdone")) ? (Val)("lamp") : k_320), J.Eq(k_320, (Val)("lampdone")), "#ff9a4a"), 8d, 1d);
} } }
bool more_312 = (J.Len(J.M(self, N.worldsKnown, ref S[1143])) > 1d);
_ = J.Set(__12("atlas-help"), N.innerHTML, ref S[1144], ((more_312 ? "<span class=\"btn\">LB</span> <span class=\"btn\">RB</span> other worlds &nbsp; " : "") + string.Concat("<span class=\"btn b\">B</span> or ", M_ui.VIEW_BTN_4, " close")));
return default(Val);
}
public static Val __12(string id_24) => J.M(Lib.g_document, N.getElementById, ref S[1145], id_24);
public static Val sum_22(Val a_25) => J.M((J.T(out Val t95, a_25) ? t95 : J.A()), N.reduce, ref S[1146], J.F2((_104, x_26, y_27) => J.Add(x_26, (Val)((J.T(y_27) ? 1d : 0d)))), 0d);
}
}

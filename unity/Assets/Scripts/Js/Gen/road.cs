// Written by unity/tools/translate from src/road.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_road {
static readonly Site[] S = new Site[861];
static readonly Lit L0 = new Lit(N.id, N.name, N.has);
static readonly Lit L1 = new Lit(N.main, N.wick);
static readonly Lit L2 = new Lit(N.tex);
static readonly Lit L3 = new Lit(N.t, N.n, N.done, N.first, N.a, N.lit);
static readonly Lit L4 = new Lit(N.pos, N.at, N.fov);
static readonly Lit L5 = new Lit(N.x, N.y, N.z);
static readonly Lit L6 = new Lit(N.color, N.life, N.size);
static readonly Lit L7 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L8 = new Lit(N.color);
static readonly Lit L9 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L10 = new Lit(N.pos, N.isle, N.lit, N.radius, N.gl, N.heal, N.kindle, N.update, N.beacon);
static readonly Lit L11 = new Lit(N.visible);
static readonly Lit L12 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L13 = new Lit(N.html, N.act);
static readonly Lit L14 = new Lit(N.vertexColors, N.fog);
public static Val PIECES_20;
public static Val LANDS_21;
public static Val LAMPS_27;
public static double DOOR_28;
public static readonly Cls Road_29 = new Cls("Road");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; PIECES_20 = default(Val); LANDS_21 = default(Val); LAMPS_27 = default(Val); DOOR_28 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_levels.Init();
M_entities.Init();
M_beasts.Init();
Main();
}
static Val Main() { Val self = default(Val);
PIECES_20 = J.A(J.O(L0, "main", "Emberfall", J.F1((_1, s_30) => (Val)(!!J.T(J.Get(s_30, N.heart, ref S[0]))))), J.O(L0, "wick", "Highwick", J.F1((_2, s_31) => (Val)(!!J.T((J.NN(out Val t1, J.Get(s_31, N.wick, ref S[1])) ? J.Get(t1, N.gift, ref S[2]) : default(Val)))))), J.O(L0, "mist", "Mistmere", J.F1((_3, s_32) => (Val)(!!J.T(J.Get(s_32, N.heart2, ref S[3]))))), J.O(L0, "reed", "The Lantern Sea", J.F1((_4, s_33) => (Val)(!!J.T((J.NN(out Val t2, J.Get(s_33, N.reed, ref S[4])) ? J.Get(t2, N.eel, ref S[5]) : default(Val)))))), J.O(L0, "gale", "Galecrest", J.F1((_5, s_34) => (Val)(!!J.T(J.Get(s_34, N.heart4, ref S[6]))))), J.O(L0, "down", "The Long Downs", J.F1((_6, s_35) => (Val)(!!J.T((J.NN(out Val t3, J.Get(s_35, N.down, ref S[7])) ? J.Get(t3, N.mole, ref S[8]) : default(Val)))))), J.O(L0, "dusk", "Duskmoor", J.F1((_7, s_36) => (Val)(!!J.T(J.Get(s_36, N.heart5, ref S[9]))))), J.O(L0, "holl", "Hollin End", J.F1((_8, s_37) => (Val)(!!J.T((J.NN(out Val t4, J.Get(s_37, N.holl, ref S[10])) ? J.Get(t4, N.land, ref S[11]) : default(Val)))))), J.O(L0, "hush", "Hushpeak", J.F1((_9, s_38) => (Val)(!!J.T(J.Get(s_38, N.heart3, ref S[12]))))), J.O(L0, "fair", "Morrow Fair", J.F1((_10, s_39) => (Val)(!!J.T((J.NN(out Val t5, J.Get(s_39, N.fair, ref S[13])) ? J.Get(t5, N.big, ref S[14]) : default(Val)))))), J.O(L0, "cinder", "Cinderglass", J.F1((_11, s_40) => (Val)(!!(((J.T(J.Get(s_40, N.heart6, ref S[15])) && J.T(J.Get(s_40, N.heart7, ref S[16]))) && J.T(J.Get(s_40, N.heart8, ref S[17]))) && J.T(J.Get(s_40, N.heart9, ref S[18])))))), J.O(L0, "rime", "Rimehollow", J.F1((_12, s_41) => (Val)(!!J.T(J.Get(s_41, N.heart10, ref S[19]))))), J.O(L0, "clock", "Clockroot", J.F1((_13, s_42) => (Val)(!!J.T(J.Get(s_42, N.heart11, ref S[20]))))), J.O(L0, "tide", "Tidewell", J.F1((_14, s_43) => (Val)(!!J.T(J.Get(s_43, N.heart12, ref S[21]))))));
LANDS_21 = J.A("wick", "reed", "down", "holl", "fair");
LAMPS_27 = J.O(L1, J.F0((_15) => M_world.P_147((Val)("main"), 4.5d, 41d, 0d)), J.F0((_16) => (Val)new Three.Vector3((J.Xn(M_world.WICK_117, ref S[22]) + 7d), 0d, (J.Zn(M_world.WICK_117, ref S[23]) + 70d))));
DOOR_28 = 0.9d;
Road_29.Setup(default(Val));
Road_29.ctor = (Fn)J.F1(Road_29_ctor).o;
Road_29.Method(N.count, J.F0(Road_29_count));
Road_29.Method(N.got, J.F0(Road_29_got));
Road_29.Method(N.waiting, J.F0(Road_29_waiting));
Road_29.Method(N.next, J.F0(Road_29_next));
Road_29.Method(N.quiet, J.F0(Road_29_quiet));
Road_29.Method(N.gain, J.F1(Road_29_gain));
Road_29.Method(N.place, J.F1(Road_29_place));
Road_29.Method(N.placeStep, J.F1(Road_29_placeStep));
Road_29.Method(N.glow, J.F0(Road_29_glow));
Road_29.Getter(N.reach, J.F0(Road_29_get_reach));
Road_29.Method(N.post, J.F3(Road_29_post));
Road_29.Method(N.spawnAt, J.F1(Road_29_spawnAt));
Road_29.Method(N.restStep, J.F1(Road_29_restStep));
Road_29.Method(N.lantern, J.F1(Road_29_lantern));
Road_29.Method(N.where, J.F0(Road_29_where));
Road_29.Method(N.larkPos, J.F0(Road_29_larkPos));
Road_29.Method(N.talk, J.F0(Road_29_talk));
Road_29.Method(N.passing, J.F1(Road_29_passing));
Road_29.Method(N.fireAt, J.F0(Road_29_fireAt));
Road_29.Method(N.waterAt, J.F0(Road_29_waterAt));
Road_29.Method(N.gust, J.F0(Road_29_gust));
Road_29.Method(N.targets, J.F0(Road_29_targets));
Road_29.Method(N.solidHit, J.F0(Road_29_solidHit));
Road_29.Method(N.pound, J.F0(Road_29_pound));
Road_29.Method(N.interact, J.F1(Road_29_interact));
Road_29.Method(N.after, J.F0(Road_29_after));
Road_29.Method(N.update, J.F1(Road_29_update));
return default(Val);
}
public static Val Road_29_ctor(Val self, Val G_83) { _ = J.Set(self, N.G, ref S[24], G_83);
Val s_84 = J.Get(G_83, N.state, ref S[25]);
bool old_85 = (J.Len(J.Get(s_84, N.wisps, ref S[27])) > 0d);
Val S_86 = J.Set(self, N.S, ref S[30], J.Set(s_84, N.road, ref S[29], (Val)J.O0().Put(N.got, (Val)J.O0()).Put(N.placed, 0d).Put(N.rest, (Val)J.O0()).Put(N.lantern, 0d).Put(N.said, (Val)J.O0()).Spread((J.T(out Val t6, J.Get(s_84, N.road, ref S[28])) ? t6 : (Val)J.O0()))));
_ = J.Set(self, N.t, ref S[31], 0d);
_ = J.Set(self, N.quietT, ref S[32], 0d);
_ = J.Set(self, N.callT, ref S[33], 4d);
_ = J.Set(self, N.lamps, ref S[34], (Val)J.O0());
if (!J.T(J.Get(S_86, N.v, ref S[35]))) { _ = J.Set(S_86, N.v, ref S[36], 1d);
_ = J.Set(S_86, N.had, ref S[37], (Val)J.O0());
if (J.T(J.Get(s_84, N.sunEnd, ref S[38]))) { { Arr t7 = J.It(PIECES_20); for (int it7 = 0; it7 < t7.n; it7++) { Val q_89 = t7.a[it7];
{ _ = J.SetK(J.Get(S_86, N.had, ref S[41]), J.Get(q_89, N.id, ref S[40]), 1d);
} } }
}
{ Arr t9 = J.It(LANDS_21); for (int it9 = 0; it9 < t9.n; it9++) { Val id_90 = t9.a[it9];
{ if (J.T((J.NN(out Val t10, J.GetK(s_84, id_90)) ? J.Get(t10, N.open, ref S[42]) : default(Val)))) { _ = J.SetK(J.Get(S_86, N.had, ref S[44]), id_90, 1d);
}
} } }
{ Arr t12 = J.It(PIECES_20); for (int it12 = 0; it12 < t12.n; it12++) { Val q_91 = t12.a[it12];
{ if (J.T(hasPiece_22(s_84, q_91))) { _ = J.SetK(J.Get(S_86, N.got, ref S[47]), J.Get(q_91, N.id, ref S[46]), 1d);
}
} } }
_ = J.Set(S_86, N.placed, ref S[51], ((J.T(J.Get(s_84, N.lighthouse, ref S[48])) || J.T(J.Get(s_84, N.sunEnd, ref S[49]))) ? J.KeyN(J.Get(S_86, N.got, ref S[50])) : 0d));
double n_88 = J.KeyN((J.T(out Val t14, J.Get(s_84, N.shards, ref S[52])) ? t14 : (Val)J.O0()));
if (J.T(n_88)) { _ = J.Set(s_84, N.motes, ref S[54], J.Add(J.Get(s_84, N.motes, ref S[53]), (Val)((n_88 * 10d))));
}
_ = J.Set(s_84, N.shards, ref S[55], (Val)J.O0());
if (old_85) { _ = J.Set(J.Get(S_86, N.said, ref S[60]), N.main, ref S[61], J.Set(J.Get(S_86, N.said, ref S[58]), N.mist, ref S[59], 1d));
}
}
_ = J.Set(self, N.at, ref S[65], J.M(J.Get(J.Get(M_world.world_169, N.lighthouse, ref S[62]), N.position, ref S[63]), N.clone, ref S[64]));
_ = J.Set(self, N.top, ref S[71], J.M(J.M(J.Get(self, N.at, ref S[66]), N.clone, ref S[67]), N.setY, ref S[68], (J.Yn(J.Get(self, N.at, ref S[69]), ref S[70]) + 15.9d)));
_ = J.Set(self, N.door, ref S[75], J.M(J.M(J.Get(self, N.at, ref S[72]), N.clone, ref S[73]), N.add, ref S[74], (Val)new Three.Vector3((Lib.Sin(DOOR_28) * 5d), 0d, (Lib.Cos(DOOR_28) * 5d))));
_ = J.Set(J.Get(self, N.door, ref S[83]), N.y, ref S[84], M_world.groundAt_144(J.Xn(J.Get(self, N.door, ref S[77]), ref S[78]), J.Zn(J.Get(self, N.door, ref S[79]), ref S[80]), (J.Yn(J.Get(self, N.at, ref S[81]), ref S[82]) + 6d)));
_ = J.Set(self, N.piece, ref S[85], chunk_26(0.55d, 3d));
_ = J.Set(J.Get(self, N.piece, ref S[87]), N.visible, ref S[88], false);
_ = J.M(J.Get(G_83, N.scene, ref S[89]), N.add, ref S[90], J.Get(self, N.piece, ref S[91]));
_ = J.Set(self, N.beam, ref S[92], M_fx.lightBeam_29((Val)(16767370d), 16d, 0.8d));
_ = J.M(J.Get(J.Get(self, N.beam, ref S[93]), N.position, ref S[94]), N.copy, ref S[95], J.Get(self, N.door, ref S[96]));
_ = J.Set(J.Get(self, N.beam, ref S[98]), N.visible, ref S[99], false);
_ = J.Set(J.Get(J.Get(self, N.beam, ref S[102]), N.userData, ref S[103]), N.level, ref S[104], "home");
_ = J.M(J.Get(G_83, N.scene, ref S[105]), N.add, ref S[106], J.Get(self, N.beam, ref S[107]));
Val iron_87 = M_beasts.skin_7(J.O(L2, 4d));
{ Arr t21 = J.Walk(LAMPS_27); for (int it21 = 0; it21 < t21.n; it21++) { string id_92 = J.S(t21.a[it21]);
{ _ = J.SetK(J.Get(self, N.lamps, ref S[110]), id_92, J.M(self, N.post, ref S[109], id_92, J.CS(J.GetK(J.Tmp(out Val t23, LAMPS_27), id_92), t23), iron_87));
} } }
_ = J.Set(self, N.spare, ref S[112], J.M(self, N.lantern, ref S[111], iron_87));
_ = J.Set(J.Get(self, N.spare, ref S[115]), N.visible, ref S[116], J.Eq(J.Get(S_86, N.lantern, ref S[114]), (Val)(2d)));
_ = J.Set(self, N.lark, ref S[117], (Val)J.O0());
{ Arr t25 = J.Walk(LAMPS_27); for (int it25 = 0; it25 < t25.n; it25++) { string id_93 = J.S(t25.a[it25]);
{ Val L_94 = J.GetK(J.Get(self, N.lamps, ref S[118]), id_93);
Val pos_95 = J.M(J.M(J.Get(L_94, N.pos, ref S[119]), N.clone, ref S[120]), N.add, ref S[121], (Val)new Three.Vector3(1.9d, 0d, 0.9d));
_ = J.Set(pos_95, N.y, ref S[125], M_world.groundAt_144(J.Xn(pos_95, ref S[122]), J.Zn(pos_95, ref S[123]), (J.Yn(pos_95, ref S[124]) + 4d)));
Val k_96 = J.SetK(J.Get(self, N.lark, ref S[128]), id_93, J.New((Val)M_entities.Keeper_89, "v-lark", pos_95, J.Get(G_83, N.scene, ref S[127])));
_ = J.Set(k_96, N.col, ref S[129], J.At(M_world.colliders_154, (J.Len(M_world.colliders_154) - 1d)));
_ = J.Set(J.Get(J.Get(k_96, N.model, ref S[132]), N.userData, ref S[133]), N.level, ref S[134], id_93);
_ = J.Set(J.Get(J.Get(J.Get(k_96, N.flame, ref S[138]), N.g, ref S[139]), N.userData, ref S[140]), N.level, ref S[141], id_93);
} } }
_ = J.M(self, N.where, ref S[142]);
return default(Val);
}
public static Val Road_29_count(Val self) { return (Val)(piecesOf_23(J.Get(J.Get(self, N.G, ref S[143]), N.state, ref S[144])));
}
public static Val Road_29_got(Val self) { return (Val)(J.KeyN(J.Get(J.Get(self, N.S, ref S[145]), N.got, ref S[146])));
}
public static Val Road_29_waiting(Val self) { return (Val)(((J.T(J.Get(self, N.placing, ref S[147])) || (J.T((J.NN(out Val t29, J.Get(J.Get(self, N.G, ref S[148]), N.loss, ref S[149])) ? J.Get(J.Get(t29, N.S, ref S[150]), N.party, ref S[151]) : default(Val))) && !J.T(J.Get(J.Get(J.Get(self, N.G, ref S[152]), N.state, ref S[153]), N.sunEnd, ref S[154])))) ? 0d : (J.N(J.M(self, N.got, ref S[155])) - J.N(J.Get(J.Get(self, N.S, ref S[156]), N.placed, ref S[157])))));
}
public static Val Road_29_next(Val self) { return (J.T(out Val t30, J.M(PIECES_20, N.find, ref S[158], J.F1((_22, q_97) => (Val)(!J.T(hasPiece_22(J.Get(J.Get(self, N.G, ref S[159]), N.state, ref S[160]), q_97)))))) ? t30 : Val.Null);
}
public static Val Road_29_quiet(Val self) { Val G_98 = J.Get(self, N.G, ref S[161]);
Val pl_99 = J.Get(G_98, N.player, ref S[162]);
return (J.T(out Val t31, (J.T(out Val t32, (J.T(out Val t33, (J.T(out Val t34, (J.T(out Val t35, (J.T(out Val t36, (J.T(out Val t37, (J.T(out Val t38, (J.T(out Val t39, (Val)(((((((((J.Eq(J.Get(G_98, N.mode, ref S[163]), (Val)("play")) && !J.T(J.Get(G_98, N.cut, ref S[164]))) && !J.T(J.Get(G_98, N.celeb, ref S[165]))) && !J.T(J.Get(G_98, N.camView, ref S[166]))) && !J.T(J.Get(G_98, N.hang, ref S[167]))) && !J.T(J.Get(G_98, N.ferry, ref S[168]))) && !J.T(J.Get(J.Get(G_98, N.voyage, ref S[169]), N.travel, ref S[170]))) && !J.T(J.Get(J.Get(G_98, N.ray, ref S[171]), N.riding, ref S[172]))) && !J.T((J.NN(out Val t41, J.Get(G_98, N.balloon, ref S[173])) ? J.Get(t41, N.on, ref S[174]) : default(Val)))))) ? J.Get(pl_99, N.grounded, ref S[175]) : t39)) ? (Val)(!J.T((J.NN(out Val t42, J.Get(pl_99, N.standingOn, ref S[176])) ? J.Get(t42, N.vy, ref S[177]) : default(Val)))) : t38)) ? (Val)(!J.T(J.M(J.Get(G_98, N.ui, ref S[178]), N.dialogueActive, ref S[179]))) : t37)) ? (Val)(!J.T(J.Get(J.Get(J.Get(G_98, N.ui, ref S[180]), N.pause, ref S[181]), N.open, ref S[182]))) : t36)) ? (Val)(!J.T(J.M(G_98, N.waking, ref S[183]))) : t35)) ? (Val)(!J.T(J.Get(J.Get(G_98, N.guardians, ref S[184]), N.active, ref S[185]))) : t34)) ? (Val)(!J.T(J.Get(J.Get(G_98, N.lands, ref S[186]), N.boss, ref S[187]))) : t33)) ? (Val)(!J.T(J.Get(self, N.placing, ref S[188]))) : t32)) ? (Val)(!J.T(J.Get(self, N.playing, ref S[189]))) : t31);
}
public static Val Road_29_gain(Val self, Val q_100) { Val G_101 = J.Get(self, N.G, ref S[190]);
Val S_102 = J.Get(self, N.S, ref S[191]);
_ = J.SetK(J.Get(S_102, N.got, ref S[194]), J.Get(q_100, N.id, ref S[193]), 1d);
_ = J.Set(self, N.holding, ref S[195], false);
_ = J.M(J.Get(G_101, N.ui, ref S[196]), N.endCall, ref S[197]);
_ = J.Set(self, N.callT, ref S[198], 6d);
Val n_103 = J.M(self, N.count, ref S[199]);
_ = J.M(G_101, N.celebrate, ref S[200], "a piece of the sun", J.Get(q_100, N.name, ref S[201]), string.Concat(new string[] { sunIcon_25(n_103, "10vh"), "<br>", J.S(n_103), " of ", J.S(J.Len(PIECES_20)) }));
_ = J.Set(J.Get(G_101, N.celeb, ref S[203]), N.piece, ref S[204], true);
_ = J.Set(self, N.show, ref S[205], 4.2d);
_ = J.Set(J.Get(self, N.piece, ref S[207]), N.visible, ref S[208], true);
{ Arr t46 = J.Walk(J.Get(G_101, N.wisps, ref S[209])); for (int it46 = 0; it46 < t46.n; it46++) { string k_104 = J.S(t46.a[it46]);
{ if (J.T(J.Get(J.GetK(J.Get(G_101, N.wisps, ref S[210]), k_104), N.friend, ref S[211]))) { _ = J.Set(J.Get(J.GetK(J.Get(G_101, N.wisps, ref S[214]), k_104), N.obj, ref S[215]), N.visible, ref S[216], false);
}
} } }
_ = J.Set(self, N.first, ref S[217], J.Eq(n_103, (Val)(1d)));
_ = J.M(G_101, N.save, ref S[218]);
return default(Val);
}
public static Val Road_29_place(Val self, Val done_105) { Val G_106 = J.Get(self, N.G, ref S[219]);
Val pl_107 = J.Get(G_106, N.player, ref S[220]);
Val n_108 = J.M(self, N.waiting, ref S[221]);
if ((J.N(n_108) <= 0d)) { return default(Val);
}
_ = J.Set(self, N.placing, ref S[229], J.O(L3, 0d, n_108, done_105, !J.T(J.Get(J.Get(G_106, N.state, ref S[222]), N.lighthouse, ref S[223])), J.M(J.M(J.Get(pl_107, N.pos, ref S[224]), N.clone, ref S[225]), N.setY, ref S[226], (J.Yn(J.Get(pl_107, N.pos, ref S[227]), ref S[228]) + 2.6d)), 0d));
_ = J.Set(J.Get(self, N.piece, ref S[231]), N.visible, ref S[232], true);
_ = J.M(J.Get(G_106, N.ui, ref S[233]), N.showHud, ref S[234], false);
_ = J.M(J.Get(G_106, N.ui, ref S[235]), N.prompt, ref S[236], Val.Null);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = J.M(pl_107, N.oneShot, ref S[237], "Spellcast_Raise", 1.4d);
double f_109 = Lib.Atan2((J.Xn(J.Get(self, N.at, ref S[238]), ref S[239]) - J.Xn(J.Get(pl_107, N.pos, ref S[240]), ref S[241])), (J.Zn(J.Get(self, N.at, ref S[242]), ref S[243]) - J.Zn(J.Get(pl_107, N.pos, ref S[244]), ref S[245])));
_ = J.Set(pl_107, N.yaw, ref S[246], f_109);
return default(Val);
}
public static Val Road_29_placeStep(Val self, Val dt_110) { Val Q_111 = J.Get(self, N.placing, ref S[247]);
Val G_112 = J.Get(self, N.G, ref S[248]);
Val s_113 = J.Get(G_112, N.state, ref S[249]);
Val d_114 = (Val)new Three.Vector3(Lib.Sin((DOOR_28 + 0.35d)), 0d, Lib.Cos((DOOR_28 + 0.35d)));
Val pos_115 = J.M(J.M(J.Get(self, N.at, ref S[250]), N.clone, ref S[251]), N.addScaledVector, ref S[252], d_114, 23d);
_ = J.Set(pos_115, N.y, ref S[257], Lib.Max((J.Yn(J.Get(self, N.at, ref S[253]), ref S[254]) + 5d), (M_world.groundAt_144(J.Xn(pos_115, ref S[255]), J.Zn(pos_115, ref S[256]), 30d) + 2d)));
_ = J.Set(Q_111, N.t, ref S[259], J.Add(J.Get(Q_111, N.t, ref S[258]), dt_110));
_ = J.Set(G_112, N.camView, ref S[266], J.O(L4, pos_115, J.M(J.M(J.Get(self, N.at, ref S[260]), N.clone, ref S[261]), N.setY, ref S[262], ((J.Yn(J.Get(self, N.at, ref S[263]), ref S[264]) + 8.6d) + (Lib.Min(1d, (J.N(J.Get(Q_111, N.t, ref S[265])) / 2.4d)) * 2d))), 52d));
if (!J.T(J.Get(Q_111, N.lit, ref S[267]))) { double k_116 = Lib.Min(1d, (J.N(J.Get(Q_111, N.t, ref S[268])) / 2.3d));
double e_117 = ((k_116 * k_116) * (3d - (2d * k_116)));
double w_118 = ((1d - e_117) * 5d);
_ = J.M(J.Get(J.Get(self, N.piece, ref S[269]), N.position, ref S[270]), N.lerpVectors, ref S[271], J.Get(Q_111, N.a, ref S[272]), J.Get(self, N.top, ref S[273]), e_117);
_ = J.Set(J.Tmp(out Val t49, J.Get(J.Get(self, N.piece, ref S[274]), N.position, ref S[275])), N.x, ref S[277], (J.Xn(t49, ref S[276]) + ((Lib.Sin((k_116 * 9d)) * w_118) * 0.45d)));
_ = J.Set(J.Tmp(out Val t50, J.Get(J.Get(self, N.piece, ref S[278]), N.position, ref S[279])), N.z, ref S[281], (J.Zn(t50, ref S[280]) + (((Lib.Cos((k_116 * 9d)) * w_118) * 0.45d) - ((1d - e_117) * 2.2d))));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[282]), N.scale, ref S[283]), N.setScalar, ref S[284], 1.4d);
if ((Lib.Random() < (J.N(dt_110) * 50d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.piece, ref S[285]), N.position, ref S[286]), J.O(L5, 0d, 0.6d, 0d), J.O(L6, 16762976d, 1d, 0.4d));
}
if ((k_116 == 1d)) { _ = J.Set(Q_111, N.lit, ref S[287], 1d);
_ = J.Set(J.Get(self, N.piece, ref S[289]), N.visible, ref S[290], false);
_ = J.Set(J.Tmp(out Val t52, J.Get(self, N.S, ref S[291])), N.placed, ref S[294], J.Add(J.Get(t52, N.placed, ref S[292]), J.Get(Q_111, N.n, ref S[293])));
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_input.rumble_8(0.9d, 0.7d, 500d);
_ = J.M(G_112, N.shake, ref S[295], 0.4d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[296]), J.O(L7, 130d, 16767370d, 14d, 1.6d, 0.8d));
if (J.T(J.Get(Q_111, N.first, ref S[297]))) { _ = J.Set(s_113, N.lighthouse, ref S[298], true);
_ = J.Set(s_113, N.maxHp, ref S[300], (J.Gn(s_113, N.maxHp, ref S[299]) + 1d));
_ = J.Set(J.Get(G_112, N.player, ref S[303]), N.maxHp, ref S[304], J.Get(s_113, N.maxHp, ref S[302]));
_ = J.Set(J.Get(G_112, N.player, ref S[307]), N.hp, ref S[308], J.Get(s_113, N.maxHp, ref S[306]));
_ = J.M(G_112, N.lightUp, ref S[309]);
}
_ = J.Set(G_112, N.lhGrow, ref S[310], 0.55d);
_ = J.M(self, N.glow, ref S[311]);
_ = J.M(J.Get(G_112, N.ui, ref S[312]), N.banner, ref S[313], (J.T(J.Get(Q_111, N.first, ref S[314])) ? "the lighthouse is lit" : "one more in the lighthouse"), string.Concat(J.S(J.Add(J.Get(J.Get(self, N.S, ref S[315]), N.placed, ref S[316]), (J.T(out Val t55, J.Get(J.Get(self, N.S, ref S[317]), N.test, ref S[318])) ? t55 : (Val)(0d)))), " of ", J.S(J.Len(PIECES_20))), (J.T(J.Get(Q_111, N.first, ref S[319])) ? "You feel stronger: one more heart" : ""));
_ = J.M(G_112, N.save, ref S[320]);
}
}
if ((J.N(J.Get(Q_111, N.t, ref S[322])) > 5.4d)) { _ = J.Set(self, N.placing, ref S[323], Val.Null);
_ = J.Set(G_112, N.camView, ref S[324], Val.Null);
_ = J.M(J.Get(G_112, N.ui, ref S[325]), N.showHud, ref S[326], true);
_ = J.M(G_112, N.snapCamera, ref S[327]);
if (J.T(J.Get(Q_111, N.done, ref S[328]))) { _ = J.M(Q_111, N.done, ref S[329]);
}
}
return default(Val);
}
public static Val Road_29_glow(Val self) { Val g_119 = J.Get(J.Get(self, N.G, ref S[330]), N.lampGlow, ref S[331]);
if (J.T(g_119)) { _ = J.M(J.Get(g_119, N.scale, ref S[332]), N.setScalar, ref S[333], (13d + (J.N(J.Get(J.Get(self, N.S, ref S[334]), N.placed, ref S[335])) * 1.4d)));
}
return default(Val);
}
public static Val Road_29_get_reach(Val self) { return (Val)((30d + (Lib.Max(1d, J.N(J.Get(J.Get(self, N.S, ref S[336]), N.placed, ref S[337]))) * 4d)));
}
public static Val Road_29_post(Val self, Val id_120, Val p_121, Val iron_122) { _ = J.Set(p_121, N.y, ref S[340], M_world.groundAt_144(J.Xn(p_121, ref S[338]), J.Zn(p_121, ref S[339]), 90d));
Val s_123 = J.New((Val)M_beasts.Sculpt_13);
double D_124 = 3948362d;
_ = J.M(s_123, N.add, ref S[341], M_beasts.tube_10(J.A(J.A(0d, (-0.4d), 0d), J.A(0d, 2.9d, 0d), J.A(0.12d, 3.35d, 0d), J.A(0.5d, 3.5d, 0d), J.A(0.85d, 3.3d, 0d)), J.A(0.09d, 0.075d, 0.06d, 0.05d, 0.045d), 8d, 22d, default(Val)), D_124);
_ = J.M(s_123, N.add, ref S[342], M_beasts.lathe_11(J.A(J.A(0.3d, (-0.2d)), J.A(0.26d, 0.12d), J.A(0.13d, 0.3d), J.A(0.09d, 0.5d)), Val.Null, 14d), 4869464d);
_ = J.M(s_123, N.add, ref S[343], M_beasts.lathe_11(J.A(J.A(0.02d, 0.34d), J.A(0.1d, 0.26d), J.A(0.3d, 0.1d), J.A(0.3d, 0.06d), J.A(0.2d, 0.05d)), Val.Null, 8d), D_124, J.A(0.85d, 2.92d, 0d));
_ = J.M(s_123, N.add, ref S[344], M_beasts.lathe_11(J.A(J.A(0.2d, (-0.5d)), J.A(0.24d, (-0.46d)), J.A(0.22d, (-0.4d)), J.A(0.02d, (-0.4d))), Val.Null, 8d), D_124, J.A(0.85d, 2.92d, 0d));
{ double i_129 = 0d;
for (; (i_129 < 4d); i_129++) { { double a_130 = ((i_129 * 1.5708d) + 0.785d);
_ = J.M(s_123, N.add, ref S[345], M_beasts.tube_10(J.A(J.A((0.85d + (Lib.Cos(a_130) * 0.2d)), 2.5d, (Lib.Sin(a_130) * 0.2d)), J.A((0.85d + (Lib.Cos(a_130) * 0.25d)), 3d, (Lib.Sin(a_130) * 0.25d))), J.A(0.02d, 0.02d), 5d, 0d, default(Val)), D_124);
} } }
Val g_125 = (Val)new Three.Group();
_ = J.M(s_123, N.mesh, ref S[346], iron_122, g_125);
Val lamp_126 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.15d, 12d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L8, 16773312d)));
_ = J.Set(J.Get(lamp_126, N.scale, ref S[348]), N.y, ref S[349], 1.35d);
_ = J.M(J.Get(lamp_126, N.position, ref S[350]), N.set, ref S[351], 0.85d, 2.72d, 0d);
_ = J.M(g_125, N.add, ref S[352], lamp_126);
Val gl_127 = M_fx.glowSprite_24((Val)(16761962d), 3.4d, 0.7d);
_ = J.M(J.Get(gl_127, N.position, ref S[353]), N.copy, ref S[354], J.Get(lamp_126, N.position, ref S[355]));
_ = J.M(g_125, N.add, ref S[356], gl_127);
_ = J.M(J.Get(g_125, N.position, ref S[357]), N.copy, ref S[358], p_121);
_ = J.Set(J.Get(g_125, N.userData, ref S[360]), N.level, ref S[361], id_120);
_ = J.M(J.Get(J.Get(self, N.G, ref S[362]), N.scene, ref S[363]), N.add, ref S[364], g_125);
_ = J.M(M_world.colliders_154, N.push, ref S[365], J.O(L9, J.X(p_121, ref S[366]), J.Z(p_121, ref S[367]), 0.35d, (J.Yn(p_121, ref S[368]) + 3d)));
Val L_128 = J.O(L10, p_121, id_120, true, 9d, gl_127, 0d, J.F0((self30) => { return default(Val);
}), J.F0((self31) => { return default(Val);
}), J.O(L11, false));
_ = J.M(J.Get(J.Get(self, N.G, ref S[369]), N.allLamps, ref S[370]), N.push, ref S[371], L_128);
return L_128;
}
public static Val Road_29_spawnAt(Val self, Val id_131) { Val L_132 = J.GetK(J.Get(self, N.lamps, ref S[372]), id_131);
return ((J.T(L_132) && J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[373]), N.rest, ref S[374]), id_131))) ? J.M(J.M(J.Get(L_132, N.pos, ref S[375]), N.clone, ref S[376]), N.add, ref S[377], (Val)new Three.Vector3(0.6d, 0d, 2.2d)) : Val.Null);
}
public static Val Road_29_restStep(Val self, Val dt_133) { Val G_134 = J.Get(self, N.G, ref S[378]);
Val pl_135 = J.Get(G_134, N.player, ref S[379]);
Val L_136 = J.GetK(J.Get(self, N.lamps, ref S[380]), J.Get(G_134, N.level, ref S[381]));
if (!J.T(L_136)) { return default(Val);
}
_ = J.M(J.Get(J.Get(L_136, N.gl, ref S[382]), N.scale, ref S[383]), N.setScalar, ref S[384], (3.4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[385])) * 7d)) * 0.12d)));
if ((((Lib.Hypot((J.Xn(J.Get(pl_135, N.pos, ref S[394]), ref S[395]) - J.Xn(J.Get(L_136, N.pos, ref S[396]), ref S[397])), (J.Zn(J.Get(pl_135, N.pos, ref S[398]), ref S[399]) - J.Zn(J.Get(L_136, N.pos, ref S[400]), ref S[401]))) > 3.6d) || (Math.Abs((J.Yn(J.Get(pl_135, N.pos, ref S[406]), ref S[407]) - J.Yn(J.Get(L_136, N.pos, ref S[408]), ref S[409]))) > 3d)) || !J.T(J.Get(pl_135, N.grounded, ref S[410])))) { _ = J.Set(L_136, N.heal, ref S[411], 0d);
return default(Val);
}
if (!J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[412]), N.rest, ref S[413]), J.Get(L_136, N.isle, ref S[414])))) { _ = J.SetK(J.Get(J.Get(self, N.S, ref S[418]), N.rest, ref S[419]), J.Get(L_136, N.isle, ref S[417]), 1d);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = J.M(G_134, N.hintOnce, ref S[420], "lamp", "Rest by a lamp to get your hearts back. If you faint, you'll wake up here.", 8d);
_ = J.M(G_134, N.save, ref S[421]);
}
if (((J.Gn(pl_135, N.hp, ref S[424]) < J.Gn(pl_135, N.maxHp, ref S[425])) && (J.N(J.Set(L_136, N.heal, ref S[429], J.Add(J.Get(L_136, N.heal, ref S[428]), dt_133))) > 1.3d))) { _ = J.Set(L_136, N.heal, ref S[430], 0d);
_ = J.Set(pl_135, N.hp, ref S[432], (J.Gn(pl_135, N.hp, ref S[431]) + 1d));
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(pl_135, N.pos, ref S[433]), N.clone, ref S[434]), N.setY, ref S[435], (J.Yn(J.Get(pl_135, N.pos, ref S[436]), ref S[437]) + 1d)), J.O(L12, 14d, 16767370d, 2d, 0.9d, 0.3d, 2d));
}
return default(Val);
}
public static Val Road_29_lantern(Val self, Val iron_137) { Val s_138 = J.New((Val)M_beasts.Sculpt_13);
double D_139 = 9082024d;
Val g_140 = (Val)new Three.Group();
_ = J.M(s_138, N.add, ref S[438], M_beasts.tube_10(J.A(J.A(0d, 0.5d, (-1d)), J.A(0d, 0.55d, (-0.1d)), J.A(0d, 0.4d, 0d)), J.A(0.05d, 0.05d, 0.03d), 7d, 0d, default(Val)), 3948362d);
_ = J.M(s_138, N.add, ref S[439], M_beasts.lathe_11(J.A(J.A(0.02d, 0.42d), J.A(0.09d, 0.34d), J.A(0.27d, 0.16d), J.A(0.27d, 0.12d), J.A(0.18d, 0.1d)), Val.Null, 8d), D_139);
_ = J.M(s_138, N.add, ref S[440], M_beasts.lathe_11(J.A(J.A(0.18d, (-0.42d)), J.A(0.22d, (-0.38d)), J.A(0.2d, (-0.32d)), J.A(0.02d, (-0.32d))), Val.Null, 8d), D_139);
{ double i_143 = 0d;
for (; (i_143 < 4d); i_143++) { { double a_144 = ((i_143 * 1.5708d) + 0.785d);
_ = J.M(s_138, N.add, ref S[441], M_beasts.tube_10(J.A(J.A((Lib.Cos(a_144) * 0.19d), (-0.4d), (Lib.Sin(a_144) * 0.19d)), J.A((Lib.Cos(a_144) * 0.23d), 0.13d, (Lib.Sin(a_144) * 0.23d))), J.A(0.018d, 0.018d), 5d, 0d, default(Val)), D_139);
} } }
_ = J.M(s_138, N.mesh, ref S[442], iron_137, g_140);
Val l_141 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.13d, 12d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L8, 15266559d)));
_ = J.Set(J.Get(l_141, N.scale, ref S[444]), N.y, ref S[445], 1.4d);
_ = J.Set(J.Get(l_141, N.position, ref S[447]), N.y, ref S[448], (-0.12d));
_ = J.M(g_140, N.add, ref S[449], l_141);
Val gl_142 = M_fx.glowSprite_24((Val)(13624063d), 2.6d, 0.6d);
_ = J.Set(J.Get(gl_142, N.position, ref S[451]), N.y, ref S[452], (-0.12d));
_ = J.M(g_140, N.add, ref S[453], gl_142);
_ = J.M(J.M(J.Get(g_140, N.position, ref S[454]), N.copy, ref S[455], J.Get(self, N.at, ref S[456])), N.add, ref S[457], (Val)new Three.Vector3((Lib.Sin(DOOR_28) * 3.9d), 3.7d, (Lib.Cos(DOOR_28) * 3.9d)));
_ = J.Set(J.Get(g_140, N.rotation, ref S[459]), N.y, ref S[460], DOOR_28);
_ = J.Set(J.Get(g_140, N.userData, ref S[462]), N.level, ref S[463], "home");
_ = J.M(J.Get(J.Get(self, N.G, ref S[464]), N.scene, ref S[465]), N.add, ref S[466], g_140);
return g_140;
}
public static Val Road_29_where(Val self) { string at_145 = (J.T((J.NN(out Val t64, J.Get(J.Get(J.Get(self, N.G, ref S[467]), N.state, ref S[468]), N.wick, ref S[469])) ? J.Get(t64, N.night, ref S[470]) : default(Val))) ? "wick" : "main");
if (J.Eq((Val)(at_145), J.Get(self, N.larkAt, ref S[471]))) { return default(Val);
}
_ = J.Set(self, N.larkAt, ref S[472], at_145);
{ Arr t65 = J.Walk(J.Get(self, N.lark, ref S[473])); for (int it65 = 0; it65 < t65.n; it65++) { string id_146 = J.S(t65.a[it65]);
{ Val k_147 = J.GetK(J.Get(self, N.lark, ref S[474]), id_146);
bool on_148 = (id_146 == at_145);
double i_149 = J.N(J.M(M_world.colliders_154, N.indexOf, ref S[475], J.Get(k_147, N.col, ref S[476])));
_ = J.Set(J.Get(k_147, N.model, ref S[478]), N.visible, ref S[479], on_148);
_ = J.Set(J.Get(J.Get(k_147, N.flame, ref S[482]), N.g, ref S[483]), N.visible, ref S[484], on_148);
if ((on_148 && (i_149 < 0d))) { _ = J.M(M_world.colliders_154, N.push, ref S[485], J.Get(k_147, N.col, ref S[486]));
}
if ((!on_148 && (i_149 >= 0d))) { _ = J.M(M_world.colliders_154, N.splice, ref S[487], i_149, 1d);
}
} } }
return default(Val);
}
public static Val Road_29_larkPos(Val self) { return J.Get(J.GetK(J.Get(self, N.lark, ref S[488]), J.Get(self, N.larkAt, ref S[489])), N.pos, ref S[490]);
}
public static Val Road_29_talk(Val self) { Val G_150 = default(Val);
Val S_151 = default(Val);
G_150 = J.Get(self, N.G, ref S[491]);
S_151 = J.Get(self, N.S, ref S[492]);
Val D_152 = J.Get(S_151, N.said, ref S[493]);
Val say_153(Val list_156, Val done_157) => J.M(J.Get(G_150, N.story, ref S[494]), N.scene, ref S[495], list_156, done_157);
Val n_154 = J.Set(D_152, N.lark, ref S[497], J.Add((J.T(out Val t68, J.Get(D_152, N.lark, ref S[496])) ? t68 : (Val)(0d)), (Val)(1d)));
if ((J.Eq(J.Get(self, N.larkAt, ref S[498]), (Val)("wick")) && !J.T(J.Get(S_151, N.lantern, ref S[499])))) { return say_153(J.A(J.A("lark", "There you are. You held off the whole dark with one bonfire. I'd have paid to see that."), J.A("ember", "We're keeping the pieces in the lighthouse! All of them!"), J.A("lark", "Are you? Then you'll want a good lantern up there. I've got a spare.", "It's an old one, but it's never gone out on me.")), J.F0((_39) => { _ = J.Set(S_151, N.lantern, ref S[500], 1d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = J.M(J.Get(G_150, N.ui, ref S[501]), N.objective, ref S[502], "Hang Lark's lantern in the lighthouse at home", 9d);
_ = J.M(G_150, N.save, ref S[503]);
return default(Val);
}));
}
if (J.Eq(n_154, (Val)(1d))) { return say_153(J.A(J.A("lark", "You're new. I know everybody on this road.", "I'm Lark. I do the lamps. Somebody has to.", "Sit by one when you're tired. It'll put you right.", "How are you, though?"), J.A("ember", "We're great!"), J.A("lark", "I was asking your friend.")), default(Val));
}
if (J.Eq(n_154, (Val)(2d))) { return say_153(J.A(J.A("ember", "What happened to your hand?"), J.A("lark", "This? Old burn. I'm terrible with stoves.")), default(Val));
}
Val more_155 = (J.Eq(J.Get(self, N.larkAt, ref S[504]), (Val)("wick")) ? J.A("Agnes tried to give me a pie. I said I'd just eaten.", "I'll be a few lamps ahead of you, most likely. I walk faster than I look.", "How's Bram? Did he ever turn around?") : J.A("This one was out for a year before anybody told me. Imagine that. A whole year, and everybody just walked past it in the dark.", "If you see a lamp that's lit, that was me. If you see one that isn't, I'm getting to it.", "You've got straw in your hair. No, other side."));
_ = J.M(J.Get(G_150, N.ui, ref S[505]), N.say, ref S[506], "Lark, the lamplighter", J.A(J.At(more_155, (J.N(n_154) % 3d))));
return default(Val);
}
public static Val Road_29_passing(Val self, Val dt_158) { Val G_159 = default(Val);
Val D_161 = default(Val);
Val p_162 = default(Val);
G_159 = J.Get(self, N.G, ref S[507]);
Val s_160 = J.Get(G_159, N.state, ref S[508]);
D_161 = J.Get(J.Get(self, N.S, ref S[509]), N.said, ref S[510]);
p_162 = J.Get(J.Get(G_159, N.player, ref S[511]), N.pos, ref S[512]);
Val lv_163 = J.Get(G_159, N.level, ref S[513]);
if (((((((((!J.T(J.M(J.Get(s_160, N.wisps, ref S[514]), N.includes, ref S[515], "ember")) || J.T(J.Get(G_159, N.cut, ref S[516]))) || J.T(J.Get(G_159, N.celeb, ref S[517]))) || J.T(J.Get(G_159, N.camView, ref S[518]))) || J.T(J.M(J.Get(G_159, N.ui, ref S[519]), N.dialogueActive, ref S[520]))) || J.T(J.Get(self, N.placing, ref S[521]))) || J.T(J.Get(J.Get(G_159, N.lands, ref S[522]), N.boss, ref S[523]))) || J.T(J.M(J.Get(G_159, N.ui, ref S[524]), N.calling, ref S[525]))) || (J.Set(self, N.callT, ref S[529], (J.N(J.Get(self, N.callT, ref S[528])) - J.N(dt_158))) > 0d))) { return default(Val);
}
_ = J.Set(self, N.callT, ref S[530], 0.5d);
bool e_164(string k_170, Val on_171, string text_172, string who_173) { if ((J.T(J.GetK(D_161, k_170)) || !J.T(on_171))) { return false;
}
_ = J.SetK(D_161, k_170, 1d);
_ = J.Set(self, N.callT, ref S[531], 7d);
_ = J.M(J.Get(G_159, N.ui, ref S[532]), N.call, ref S[533], who_173, text_172);
_ = M_audio.sfx_20((Val)("talk"), 1d);
_ = J.M(G_159, N.save, ref S[534]);
return true;
}
Val near_165(Val q_174, double r_175) => (J.T(out Val t69, q_174) ? (Val)((Lib.Hypot((J.Xn(q_174, ref S[539]) - J.Xn(p_162, ref S[540])), (J.Zn(q_174, ref S[541]) - J.Zn(p_162, ref S[542]))) < r_175)) : t69);
if (J.Eq(lv_163, (Val)("home"))) { return (Val)((e_164("door", (J.T(out Val t71, (Val)((J.N(J.M(self, N.waiting, ref S[544])) > 0d))) ? J.Get(s_160, N.lighthouse, ref S[545]) : t71), "Hurry up, let's get it inside! It's heavy! Not for me, I'm not carrying it.", "Ember") || e_164("bigger", (Val)(J.Eq(J.Get(J.Get(self, N.S, ref S[546]), N.placed, ref S[547]), (Val)(2d))), "The sun looks a little fatter. Does it look fatter to you?", "Ember")));
}
if (J.Eq(lv_163, (Val)("main"))) { return (Val)((((e_164("lark0", (J.T(out Val t73, (Val)((J.Eq(J.Get(self, N.larkAt, ref S[548]), (Val)("main")) && !J.T(J.Get(D_161, N.lark, ref S[549]))))) ? near_165(J.M(self, N.larkPos, ref S[550]), 9d) : t73), "Watch your step. I haven't got to that one yet.", "Somebody with a lamp") || e_164("up", (Val)(((!J.T(J.Get(s_160, N.heart, ref S[551])) && (J.N(J.Get(J.Get(G_159, N.player, ref S[554]), N.lift, ref S[555])) > 7d)) && !J.T(J.Get(J.Get(G_159, N.player, ref S[556]), N.grounded, ref S[557])))), "We're flying! Is this flying? I think this is flying!", "Ember")) || e_164("see", (J.T(out Val t76, (Val)((!J.T(J.Get(s_160, N.heart, ref S[558])) && (J.Yn(p_162, ref S[562]) > (J.N(J.Get(J.Get(G_159, N.hot, ref S[563]), N.top, ref S[564])) - 26d))))) ? near_165(J.Get(J.Get(G_159, N.hot, ref S[565]), N.T, ref S[566]), 40d) : t76), "There's somebody up there. They're just sitting there.", "Ember")) || e_164("grass", (Val)(((!!J.T(J.Get(s_160, N.heart, ref S[567])) && J.Eq(J.Get(J.Get(G_159, N.hot, ref S[568]), N.stage, ref S[569]), (Val)(3d))) && J.Eq(J.Get(J.Get(J.Get(G_159, N.showpiece, ref S[570]), N.main, ref S[571]), N.busy, ref S[572]), (Val)(false)))), "Is grass always green? Nobody told me it was green!", "Ember")));
}
if (J.Eq(lv_163, (Val)("wick"))) { return (Val)((((e_164("here", (Val)(!J.T(J.Get(J.Get(s_160, N.wick, ref S[573]), N.open, ref S[574]))), "There's a piece here somewhere. Somebody has to know where. Is anybody home?", "Ember") || e_164("hide", (J.T(out Val t80, (Val)(!J.T(J.Get(J.Get(s_160, N.wick, ref S[575]), N.open, ref S[576])))) ? J.M(Lib.Object_keys(J.Get(J.Get(J.Get(G_159, N.lands, ref S[577]), N.wick, ref S[578]), N.said, ref S[579])), N.some, ref S[580], J.F1((_43, q_176) => J.M(q_176, N.startsWith, ref S[581], "no"))) : t80), "I just saw a curtain move. There are people in there!", "Ember")) || e_164("toast", (Val)((!!J.T(J.Get(J.Get(s_160, N.wick, ref S[582]), N.open, ref S[583])) && !J.T(J.Get(J.Get(s_160, N.wick, ref S[584]), N.night, ref S[585])))), "I like it here. It smells like toast.", "Ember")) || e_164("lark1", (J.T(out Val t82, (Val)((J.Eq(J.Get(self, N.larkAt, ref S[586]), (Val)("wick")) && !J.T(J.Get(J.Get(self, N.S, ref S[587]), N.lantern, ref S[588]))))) ? near_165(J.M(self, N.larkPos, ref S[589]), 30d) : t82), "Hey, it's Lark!", "Ember")));
}
if (J.Eq(lv_163, (Val)("mist"))) { return (Val)(((e_164("lake", (Val)(!J.T(J.Get(s_160, N.heart2, ref S[590]))), "This was a lake? Where did it all go?", "Ember") || e_164("tide", (J.T(out Val t85, (Val)(!J.T(J.Get(s_160, N.heart2, ref S[591])))) ? J.M(J.Get(s_160, N.wisps, ref S[592]), N.includes, ref S[593], "tide") : t85), "It says it's only a drip. The rest of it is stuck up there, behind our piece!", "Ember")) || e_164("cork", (Val)(((!J.T(J.Get(s_160, N.heart2, ref S[594])) && J.Eq(J.Get(J.Get(G_159, N.surf, ref S[595]), N.stage, ref S[596]), (Val)(0d))) && (J.N(J.M(p_162, N.distanceTo, ref S[600], J.Get(J.Get(G_159, N.surf, ref S[601]), N.cis, ref S[602]))) < 26d))), "I can see it! It's jammed in the spring like a cork!", "Ember")));
}
if (J.Eq(lv_163, (Val)("gale"))) { return (Val)((((e_164("bell", (Val)(!J.T(J.Get(s_160, N.heart4, ref S[603]))), "What's a bell? Is it a loud thing? I hope it's a loud thing.", "Ember") || e_164("peal", (Val)((!J.T(J.Get(s_160, N.heart4, ref S[604])) && (J.Len(J.Get(J.Get(G_159, N.peal, ref S[605]), N.chain, ref S[606])) == 5d))), "Don't touch the ground! Don't touch the ground!", "Ember")) || e_164("answer", (Val)((((!!J.T(J.Get(s_160, N.heart4, ref S[607])) && J.Eq(J.Get(J.Get(G_159, N.peal, ref S[608]), N.stage, ref S[609]), (Val)(3d))) && !J.T(J.Get(J.Get(J.Get(G_159, N.showpiece, ref S[610]), N.gale, ref S[611]), N.busy, ref S[612]))) && !!J.T(J.Get(J.Get(J.Get(self, N.S, ref S[613]), N.got, ref S[614]), N.gale, ref S[615])))), "Hello? Is anybody there?", "Somebody, a long way off")) || e_164("answer2", (Val)(!!J.T(J.Get(D_161, N.answer, ref S[616]))), "Somebody answered! It came from the hills, out west!", "Ember")));
}
Val kd_166 = J.Get(J.Get(J.Get(G_159, N.kin, ref S[617]), N.a, ref S[618]), N.dusk, ref S[619]);
Val R_167 = (J.T(out Val t90, J.Get(s_160, N.reed, ref S[620])) ? t90 : (Val)J.O0());
Val W_168 = (J.T(out Val t91, J.Get(s_160, N.down, ref S[621])) ? t91 : (Val)J.O0());
Val H_169 = (J.T(out Val t92, J.Get(s_160, N.holl, ref S[622])) ? t92 : (Val)J.O0());
if (J.Eq(lv_163, (Val)("dusk"))) { return (Val)(((e_164("dark", (Val)(!J.T(J.Get(s_160, N.heart5, ref S[623]))), "It's really dark here. I'm not scared. Are you scared?", "Ember") || e_164("race", (J.T(out Val t94, (J.T(out Val t95, (Val)(!J.T(J.Get(s_160, N.heart5, ref S[624])))) ? (J.NN(out Val t96, kd_166) ? J.Get(t96, N.run, ref S[625]) : default(Val)) : t95)) ? (Val)((J.Len(J.Get(kd_166, N.bag, ref S[627])) > 1d)) : t94), "Moss is taking all our lights! Go bump into Moss!", "Ember")) || e_164("one", J.Get(J.Get(G_159, N.glim, ref S[628]), N.one, ref S[629]), "They're one piece again! It was one piece the whole time!", "Ember")));
}
if (J.Eq(lv_163, (Val)("reed"))) { return (Val)(((e_164("sea", (Val)(!J.T(J.Get(R_167, N.open, ref S[630]))), "That's a lot of water. I think that's too much water.", "Ember") || e_164("goat", (J.T(out Val t98, (Val)(!J.T(J.Get(R_167, N.open, ref S[631])))) ? J.M(J.Get(J.Get(J.Get(G_159, N.lands, ref S[632]), N.reed, ref S[633]), N.chain, ref S[634]), N.some, ref S[635], J.F1((_44, q_177) => (Val)(J.Eq(J.Get(q_177, N.i, ref S[636]), (Val)(3d))))) : t98), "There's a goat on that one! Hi, goat!", "Ember")) || e_164("lamp", (Val)(((!!J.T(J.Get(R_167, N.open, ref S[637])) && !J.T(J.Get(R_167, N.eel, ref S[638]))) && !J.T(J.Get(J.Get(J.Get(J.Get(G_159, N.lands, ref S[639]), N.reed, ref S[640]), N.far, ref S[641]), N.lit, ref S[642])))), "Our piece is in that lamp! I can see it from here!", "Ember")));
}
if (J.Eq(lv_163, (Val)("down"))) { return (Val)(((e_164("hill", (Val)(!J.T(J.Get(W_168, N.hare, ref S[643]))), "That hill's breathing. Do hills breathe?", "Ember") || e_164("voice", (Val)((!!J.T(J.Get(W_168, N.hare, ref S[644])) && !J.T(J.Get(W_168, N.open, ref S[645])))), "It's only a voice! Where's the rest of her?", "Ember")) || e_164("feet", (Val)((!!J.T(J.Get(W_168, N.open, ref S[646])) && !J.T(J.Get(W_168, N.mole, ref S[647])))), "It's using our piece as a foot warmer? That's so rude!", "Ember")));
}
if (J.Eq(lv_163, (Val)("holl"))) { return (Val)(((e_164("fog", (Val)(!J.T(J.Get(H_169, N.lit, ref S[648]))), "I don't like that fog. Can we stay up high?", "Ember") || e_164("knees", (J.T(out Val t104, (Val)((!!J.T(J.Get(H_169, N.lit, ref S[649])) && !J.T(J.Get(H_169, N.land, ref S[650]))))) ? J.M(J.Get(J.Get(J.Get(G_159, N.lands, ref S[651]), N.holl, ref S[652]), N.houses, ref S[653]), N.some, ref S[654], J.F1((_45, h_178) => J.Get(h_178, N.on, ref S[655]))) : t104), "We're wearing a house!", "Ember")) || e_164("well", (Val)((!!J.T(J.Get(H_169, N.land, ref S[656])) && !J.T(J.Get(H_169, N.open, ref S[657])))), "Look, down by the well! There's somebody sitting there!", "Ember")));
}
return (Val)(false);
}
public static Val Road_29_fireAt(Val self) { return (Val)(false);
}
public static Val Road_29_waterAt(Val self) { return (Val)(false);
}
public static Val Road_29_gust(Val self) { return default(Val);
}
public static Val Road_29_targets(Val self) { return default(Val);
}
public static Val Road_29_solidHit(Val self) { return (Val)(false);
}
public static Val Road_29_pound(Val self) { return default(Val);
}
public static Val Road_29_interact(Val self, Val p_179) { Val G_180 = default(Val);
G_180 = J.Get(self, N.G, ref S[658]);
if ((J.Eq(J.Get(self, N.larkAt, ref S[659]), J.Get(G_180, N.level, ref S[660])) && (J.N(J.M(p_179, N.distanceTo, ref S[663], J.M(self, N.larkPos, ref S[664]))) < 3.4d))) { return J.O(L13, "<span class=\"btn x\">X</span> Talk to Lark", J.F0((_53) => J.M(self, N.talk, ref S[665])));
}
if ((!J.Eq(J.Get(G_180, N.level, ref S[666]), (Val)("home")) || (Lib.Hypot((J.Xn(p_179, ref S[673]) - J.Xn(J.Get(self, N.door, ref S[674]), ref S[675])), (J.Zn(p_179, ref S[676]) - J.Zn(J.Get(self, N.door, ref S[677]), ref S[678]))) > 2.6d))) { return Val.Null;
}
if ((J.N(J.M(self, N.waiting, ref S[680])) > 0d)) { return J.O(L13, string.Concat("<span class=\"btn x\">X</span> Put ", ((J.N(J.M(self, N.waiting, ref S[682])) > 1d) ? "the pieces" : "the piece"), " in the lighthouse"), J.F0((_54) => J.M(self, N.place, ref S[683], J.F0((_55) => J.M(self, N.after, ref S[684])))));
}
if (J.Eq(J.Get(J.Get(self, N.S, ref S[685]), N.lantern, ref S[686]), (Val)(1d))) { return J.O(L13, "<span class=\"btn x\">X</span> Hang up Lark's lantern", J.F0((_56) => { _ = J.Set(J.Get(self, N.S, ref S[688]), N.lantern, ref S[689], 2d);
_ = J.Set(J.Get(self, N.spare, ref S[691]), N.visible, ref S[692], true);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.Get(J.Get(self, N.spare, ref S[693]), N.position, ref S[694]), J.O(L7, 40d, 14674687d, 4d, 1d, 0.4d));
_ = J.M(G_180, N.save, ref S[695]);
_ = J.M(J.Get(G_180, N.ui, ref S[696]), N.call, ref S[697], "Sable", "That's a nice one. It looks right up there.", 5d);
return default(Val);
}));
}
return Val.Null;
}
public static Val Road_29_after(Val self) { Val q_181 = J.M(J.Get(J.Get(self, N.G, ref S[698]), N.atlas, ref S[699]), N.next, ref S[700]);
if (J.T(q_181)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[701]), N.ui, ref S[702]), N.objective, ref S[703], J.Get(q_181, N.t, ref S[704]), 12d);
}
return default(Val);
}
public static Val Road_29_update(Val self, Val dt_182) { Val s_184 = default(Val);
_ = J.Set(self, N.t, ref S[706], J.Add(J.Get(self, N.t, ref S[705]), dt_182));
Val G_183 = J.Get(self, N.G, ref S[707]);
s_184 = J.Get(G_183, N.state, ref S[708]);
Val p_185 = J.Get(J.Get(G_183, N.player, ref S[709]), N.pos, ref S[710]);
_ = J.M(self, N.where, ref S[711]);
_ = J.M(J.GetK(J.Get(self, N.lark, ref S[712]), J.Get(self, N.larkAt, ref S[713])), N.update, ref S[714], dt_182, G_183);
if (J.T(J.Get(self, N.placing, ref S[715]))) { _ = J.Set(J.Tmp(out Val t109, J.Get(J.Get(J.Get(J.Get(self, N.piece, ref S[716]), N.userData, ref S[717]), N.rock, ref S[718]), N.rotation, ref S[719])), N.y, ref S[721], (J.Yn(t109, ref S[720]) + (J.N(dt_182) * 2.4d)));
_ = J.M(self, N.placeStep, ref S[722], dt_182);
return default(Val);
}
if ((J.N(J.Get(self, N.show, ref S[724])) > 0d)) { _ = J.Set(self, N.show, ref S[726], (J.N(J.Get(self, N.show, ref S[725])) - J.N(dt_182)));
double k_187 = Lib.Min(1d, ((4.2d - J.N(J.Get(self, N.show, ref S[727]))) * 2d));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[728]), N.position, ref S[729]), N.set, ref S[730], J.X(p_185, ref S[731]), (((J.Yn(p_185, ref S[732]) + 2.2d) + (k_187 * 0.75d)) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[733])) * 2d)) * 0.06d)), J.Z(p_185, ref S[734]));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[735]), N.scale, ref S[736]), N.setScalar, ref S[737], (k_187 * 1.15d));
_ = J.Set(J.Tmp(out Val t110, J.Get(J.Get(J.Get(J.Get(self, N.piece, ref S[738]), N.userData, ref S[739]), N.rock, ref S[740]), N.rotation, ref S[741])), N.y, ref S[743], (J.Yn(t110, ref S[742]) + (J.N(dt_182) * 1.5d)));
if ((Lib.Random() < (J.N(dt_182) * 24d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.piece, ref S[744]), N.position, ref S[745]), J.O(L5, ((Lib.Random() - 0.5d) * 2d), 1d, ((Lib.Random() - 0.5d) * 2d)), J.O(L6, 16767370d, 0.9d, 0.3d));
}
if ((J.N(J.Get(self, N.show, ref S[747])) <= 0d)) { _ = J.Set(J.Get(self, N.piece, ref S[749]), N.visible, ref S[750], false);
{ Arr t112 = J.Walk(J.Get(G_183, N.wisps, ref S[751])); for (int it112 = 0; it112 < t112.n; it112++) { string k_188 = J.S(t112.a[it112]);
{ if (J.T(J.Get(J.GetK(J.Get(G_183, N.wisps, ref S[752]), k_188), N.friend, ref S[753]))) { _ = J.Set(J.Get(J.GetK(J.Get(G_183, N.wisps, ref S[756]), k_188), N.obj, ref S[757]), N.visible, ref S[758], true);
}
} } }
_ = J.M(J.Get(G_183, N.ui, ref S[759]), N.objective, ref S[760], (J.T(J.Get(self, N.first, ref S[761])) ? "Take it home to Sable" : "Take it home to the lighthouse"), 10d);
_ = J.Set(self, N.first, ref S[762], false);
}
return default(Val);
}
if ((J.T(J.Get(self, N.holding, ref S[763])) && !J.Eq(J.Get(G_183, N.mode, ref S[764]), (Val)("title")))) { Val pv_189 = J.Get(J.Get(G_183, N.player, ref S[765]), N.vel, ref S[766]);
_ = J.Set(J.Get(self, N.piece, ref S[768]), N.visible, ref S[769], true);
_ = J.M(J.Get(J.Get(self, N.piece, ref S[770]), N.position, ref S[771]), N.set, ref S[772], (J.Xn(p_185, ref S[773]) - (J.Xn(pv_189, ref S[774]) * 0.02d)), (J.Yn(p_185, ref S[775]) + 2.6d), (J.Zn(p_185, ref S[776]) - (J.Zn(pv_189, ref S[777]) * 0.02d)));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[778]), N.scale, ref S[779]), N.setScalar, ref S[780], 1.15d);
_ = J.Set(J.Tmp(out Val t115, J.Get(J.Get(J.Get(J.Get(self, N.piece, ref S[781]), N.userData, ref S[782]), N.rock, ref S[783]), N.rotation, ref S[784])), N.y, ref S[786], (J.Yn(t115, ref S[785]) + (J.N(dt_182) * 2d)));
if ((Lib.Random() < (J.N(dt_182) * 40d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.piece, ref S[787]), N.position, ref S[788]), J.O(L5, (((-J.Xn(pv_189, ref S[789])) * 0.2d) + ((Lib.Random() - 0.5d) * 2d)), 1d, (((-J.Zn(pv_189, ref S[790])) * 0.2d) + ((Lib.Random() - 0.5d) * 2d))), J.O(L6, 16767370d, 0.8d, 0.4d));
}
}
_ = J.Set(J.Get(self, N.beam, ref S[797]), N.visible, ref S[798], (J.Eq(J.Get(G_183, N.level, ref S[792]), (Val)("home")) && ((J.N(J.M(self, N.waiting, ref S[794])) > 0d) || J.Eq(J.Get(J.Get(self, N.S, ref S[795]), N.lantern, ref S[796]), (Val)(1d)))));
if (J.Eq(J.Get(G_183, N.mode, ref S[799]), (Val)("title"))) { return default(Val);
}
Val q_186 = J.M(PIECES_20, N.find, ref S[800], J.F1((_59, x_190) => (J.T(out Val t118, (Val)(!J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[801]), N.got, ref S[802]), J.Get(x_190, N.id, ref S[803]))))) ? J.M(x_190, N.has, ref S[804], s_184) : t118)));
if ((J.T(q_186) && J.T(J.M(self, N.quiet, ref S[805])))) { if ((J.N(J.Set(self, N.quietT, ref S[809], J.Add(J.Get(self, N.quietT, ref S[808]), dt_182))) > 3d)) { _ = J.Set(self, N.quietT, ref S[810], 0d);
_ = J.M(self, N.gain, ref S[811], q_186);
}
} else { _ = J.Set(self, N.quietT, ref S[812], 0d);
}
_ = J.M(self, N.restStep, ref S[813], dt_182);
_ = J.M(self, N.passing, ref S[814], dt_182);
return default(Val);
}
public static Val hasPiece_22(Val s_44, Val q_45) => (J.T(out Val t119, J.M(q_45, N.has, ref S[815], s_44)) ? t119 : (Val)(!!J.T((J.NN(out Val t121, J.Get(s_44, N.road, ref S[816])) && J.NN(out Val t120, J.Get(t121, N.had, ref S[817])) ? J.GetK(t120, J.Get(q_45, N.id, ref S[818])) : default(Val)))));
public static double piecesOf_23(Val s_46) => Lib.Min(J.Len(PIECES_20), J.N(J.Add((Val)((J.Len(J.M(PIECES_20, N.filter, ref S[819], J.F1((_62, q_47) => hasPiece_22(s_46, q_47)))) - J.N((J.T(J.Get(s_46, N.sunEnd, ref S[820])) ? (Val)(0d) : (J.T(out Val t122, (J.NN(out Val t123, J.Get(s_46, N.loss, ref S[821])) ? (Val)(J.Len(J.Get(t123, N.taken, ref S[822]))) : default(Val))) ? t122 : (Val)(0d)))))), (J.T(out Val t124, (J.NN(out Val t125, J.Get(s_46, N.road, ref S[823])) ? J.Get(t125, N.test, ref S[824]) : default(Val))) ? t124 : (Val)(0d)))));
public static double foundOf_24(Val s_48) => Lib.Min(J.Len(PIECES_20), J.N(J.Add((Val)(J.Len(J.M(PIECES_20, N.filter, ref S[825], J.F1((_64, q_49) => hasPiece_22(s_48, q_49))))), (J.T(out Val t126, (J.NN(out Val t127, J.Get(s_48, N.road, ref S[826])) ? J.Get(t127, N.test, ref S[827]) : default(Val))) ? t126 : (Val)(0d)))));
public static string sunIcon_25(Val n_50, string size_51) { double N_53 = default(double);
string h_52 = "";
N_53 = J.Len(PIECES_20);
string at_54(double r_55, double k_56) { double a_57 = (((k_56 / N_53) * 6.28318d) - 1.5708d);
return string.Concat(J.S(J.M((Val)((12d + (Lib.Cos(a_57) * r_55))), N.toFixed, ref S[828], 2d)), " ", J.S(J.M((Val)((12d + (Lib.Sin(a_57) * r_55))), N.toFixed, ref S[829], 2d)));
}
{ double i_58 = 0d;
for (; (i_58 < (N_53 * 2d)); i_58++) { { _ = (h_52 += string.Concat((J.T(i_58) ? " L" : "<path d=\"M"), at_54(12d, (i_58 / 2d))));
} } }
_ = (h_52 += " z\" fill=\"rgba(18,16,34,.72)\"/>");
{ double i_59 = 0d;
for (; (i_59 < N_53); i_59++) { { _ = (h_52 += string.Concat(new string[] { "<path d=\"M", at_54(3.2d, (i_59 + 0.14d)), " L", at_54(11d, (i_59 + 0.09d)), " L", at_54(11.4d, (i_59 + 0.5d)), " L", at_54(11d, (i_59 + 0.91d)), " L", at_54(3.2d, (i_59 + 0.86d)), " z\" fill=\"", ((i_59 < J.N(n_50)) ? "#ffc94d" : "rgba(150,160,195,.4)"), "\"/>" }));
} } }
return string.Concat(new string[] { "<svg viewBox=\"0 0 24 24\" style=\"width:", size_51, ";height:", size_51, "\">", h_52, "</svg>" });
}
public static Val chunk_26(double r_60, Val p67_1) { Val seed_61 = J.Def(p67_1) ? p67_1 : (Val)(1d);
Val g_62 = (Val)new Three.IcosahedronGeometry(1d, 1d);
Val p_63 = J.Get(J.Get(g_62, N.attributes, ref S[830]), N.position, ref S[831]);
Val col_64 = Lib.New_Float32Array((J.N(J.Get(p_63, N.count, ref S[832])) * 3d));
Val a_65 = (Val)new Three.Color(16751146d);
Val b_66 = (Val)new Three.Color(16773304d);
Val c_67 = (Val)new Three.Color();
double rough_68(double x_72, double y_73, double z_74) => (0.72d + (0.42d * Math.Abs(((Lib.Sin(J.N(J.Add((Val)((x_72 * 3.1d)), seed_61))) * Lib.Cos(((y_73 * 2.7d) + (J.N(seed_61) * 2d)))) + (0.5d * Lib.Sin(((z_74 * 4.3d) + (J.N(seed_61) * 3d))))))));
{ double i_75 = 0d;
for (; (i_75 < J.N(J.Get(p_63, N.count, ref S[834]))); i_75++) { { double x_76 = J.N(J.M(p_63, N.getX, ref S[835], i_75));
double y_77 = J.N(J.M(p_63, N.getY, ref S[836], i_75));
double z_78 = J.N(J.M(p_63, N.getZ, ref S[837], i_75));
double k_79 = (rough_68(x_76, y_77, z_78) * r_60);
_ = J.M(p_63, N.setXYZ, ref S[838], i_75, (x_76 * k_79), ((y_77 * k_79) * 1.25d), (z_78 * k_79));
} } }
{ double i_80 = 0d;
for (; (i_80 < J.N(J.Get(p_63, N.count, ref S[840]))); _ = (i_80 += 3d)) { { double k_81 = Math.Abs(Lib.Sin(J.N(J.Add((Val)((i_80 * 12.9d)), seed_61))));
_ = J.M(J.M(c_67, N.copy, ref S[841], a_65), N.lerp, ref S[842], b_66, k_81);
{ double j_82 = 0d;
for (; (j_82 < 3d); j_82++) { { _ = J.SetK(col_64, ((i_80 + j_82) * 3d), J.Get(c_67, N.r, ref S[843]));
_ = J.SetK(col_64, (((i_80 + j_82) * 3d) + 1d), J.Get(c_67, N.g, ref S[844]));
_ = J.SetK(col_64, (((i_80 + j_82) * 3d) + 2d), J.Get(c_67, N.b, ref S[845]));
} } }
} } }
_ = J.M(g_62, N.setAttribute, ref S[846], "color", (Val)new Three.BufferAttribute(col_64, 3d));
Val m_69 = (Val)new Three.Mesh(g_62, (Val)new Three.MeshBasicMaterial(J.O(L14, true, false)));
_ = J.Set(J.Get(m_69, N.userData, ref S[848]), N.crisp, ref S[849], true);
Val o_70 = (Val)new Three.Group();
_ = J.M(o_70, N.add, ref S[850], m_69);
Val gl_71 = M_fx.glowSprite_24((Val)(16758858d), (r_60 * 7d), 0.7d);
_ = J.M(o_70, N.add, ref S[851], gl_71);
_ = J.Set(J.Get(o_70, N.userData, ref S[853]), N.global, ref S[854], true);
_ = J.Set(J.Get(o_70, N.userData, ref S[856]), N.rock, ref S[857], m_69);
_ = J.Set(J.Get(o_70, N.userData, ref S[859]), N.glow, ref S[860], gl_71);
return o_70;
}
}
}

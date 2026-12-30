// Written by unity/tools/translate from src/road.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_road {
static readonly Site[] S = new Site[752];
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
public static Val LAMPS_26;
public static double DOOR_27;
public static readonly Cls Road_28 = new Cls("Road");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; PIECES_20 = default(Val); LANDS_21 = default(Val); LAMPS_26 = default(Val); DOOR_27 = default(double); }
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
PIECES_20 = J.A(J.O(L0, "main", "Emberfall", J.F1((_1, s_29) => (Val)(!!J.T(J.Get(s_29, N.heart, ref S[0]))))), J.O(L0, "wick", "Highwick", J.F1((_2, s_30) => (Val)(!!J.T((J.NN(out Val t1, J.Get(s_30, N.wick, ref S[1])) ? J.Get(t1, N.gift, ref S[2]) : default(Val)))))), J.O(L0, "mist", "Mistmere", J.F1((_3, s_31) => (Val)(!!J.T(J.Get(s_31, N.heart2, ref S[3]))))), J.O(L0, "reed", "The Lantern Sea", J.F1((_4, s_32) => (Val)(!!J.T((J.NN(out Val t2, J.Get(s_32, N.reed, ref S[4])) ? J.Get(t2, N.eel, ref S[5]) : default(Val)))))), J.O(L0, "gale", "Galecrest", J.F1((_5, s_33) => (Val)(!!J.T(J.Get(s_33, N.heart4, ref S[6]))))), J.O(L0, "down", "The Long Downs", J.F1((_6, s_34) => (Val)(!!J.T((J.NN(out Val t3, J.Get(s_34, N.down, ref S[7])) ? J.Get(t3, N.mole, ref S[8]) : default(Val)))))), J.O(L0, "dusk", "Duskmoor", J.F1((_7, s_35) => (Val)(!!J.T(J.Get(s_35, N.heart5, ref S[9]))))), J.O(L0, "holl", "Hollin End", J.F1((_8, s_36) => (Val)(!!J.T((J.NN(out Val t4, J.Get(s_36, N.holl, ref S[10])) ? J.Get(t4, N.land, ref S[11]) : default(Val)))))), J.O(L0, "hush", "Hushpeak", J.F1((_9, s_37) => (Val)(!!J.T(J.Get(s_37, N.heart3, ref S[12]))))), J.O(L0, "fair", "Morrow Fair", J.F1((_10, s_38) => (Val)(!!J.T((J.NN(out Val t5, J.Get(s_38, N.fair, ref S[13])) ? J.Get(t5, N.big, ref S[14]) : default(Val)))))), J.O(L0, "cinder", "Cinderglass", J.F1((_11, s_39) => (Val)(!!(((J.T(J.Get(s_39, N.heart6, ref S[15])) && J.T(J.Get(s_39, N.heart7, ref S[16]))) && J.T(J.Get(s_39, N.heart8, ref S[17]))) && J.T(J.Get(s_39, N.heart9, ref S[18])))))), J.O(L0, "rime", "Rimehollow", J.F1((_12, s_40) => (Val)(!!J.T(J.Get(s_40, N.heart10, ref S[19]))))), J.O(L0, "clock", "Clockroot", J.F1((_13, s_41) => (Val)(!!J.T(J.Get(s_41, N.heart11, ref S[20]))))), J.O(L0, "tide", "Tidewell", J.F1((_14, s_42) => (Val)(!!J.T(J.Get(s_42, N.heart12, ref S[21]))))));
LANDS_21 = J.A("wick", "reed", "down", "holl", "fair");
LAMPS_26 = J.O(L1, J.F0((_15) => M_world.P_147((Val)("main"), 4.5d, 41d, 0d)), J.F0((_16) => (Val)new Three.Vector3((J.Xn(M_world.WICK_117, ref S[22]) + 7d), 0d, (J.Zn(M_world.WICK_117, ref S[23]) + 70d))));
DOOR_27 = 0.9d;
Road_28.Setup(default(Val));
Road_28.ctor = (Fn)J.F1(Road_28_ctor).o;
Road_28.Method(N.count, J.F0(Road_28_count));
Road_28.Method(N.got, J.F0(Road_28_got));
Road_28.Method(N.waiting, J.F0(Road_28_waiting));
Road_28.Method(N.next, J.F0(Road_28_next));
Road_28.Method(N.quiet, J.F0(Road_28_quiet));
Road_28.Method(N.gain, J.F1(Road_28_gain));
Road_28.Method(N.place, J.F1(Road_28_place));
Road_28.Method(N.placeStep, J.F1(Road_28_placeStep));
Road_28.Method(N.glow, J.F0(Road_28_glow));
Road_28.Getter(N.reach, J.F0(Road_28_get_reach));
Road_28.Method(N.post, J.F3(Road_28_post));
Road_28.Method(N.spawnAt, J.F1(Road_28_spawnAt));
Road_28.Method(N.restStep, J.F1(Road_28_restStep));
Road_28.Method(N.lantern, J.F1(Road_28_lantern));
Road_28.Method(N.where, J.F0(Road_28_where));
Road_28.Method(N.larkPos, J.F0(Road_28_larkPos));
Road_28.Method(N.talk, J.F0(Road_28_talk));
Road_28.Method(N.passing, J.F1(Road_28_passing));
Road_28.Method(N.fireAt, J.F0(Road_28_fireAt));
Road_28.Method(N.waterAt, J.F0(Road_28_waterAt));
Road_28.Method(N.gust, J.F0(Road_28_gust));
Road_28.Method(N.targets, J.F0(Road_28_targets));
Road_28.Method(N.solidHit, J.F0(Road_28_solidHit));
Road_28.Method(N.pound, J.F0(Road_28_pound));
Road_28.Method(N.interact, J.F1(Road_28_interact));
Road_28.Method(N.after, J.F0(Road_28_after));
Road_28.Method(N.update, J.F1(Road_28_update));
return default(Val);
}
public static Val Road_28_ctor(Val self, Val G_80) { _ = J.Set(self, N.G, ref S[24], G_80);
Val s_81 = J.Get(G_80, N.state, ref S[25]);
bool old_82 = (J.Len(J.Get(s_81, N.wisps, ref S[27])) > 0d);
Val S_83 = J.Set(self, N.S, ref S[30], J.Set(s_81, N.road, ref S[29], (Val)J.O0().Put(N.got, (Val)J.O0()).Put(N.placed, 0d).Put(N.rest, (Val)J.O0()).Put(N.lantern, 0d).Put(N.said, (Val)J.O0()).Spread((J.T(out Val t6, J.Get(s_81, N.road, ref S[28])) ? t6 : (Val)J.O0()))));
_ = J.Set(self, N.t, ref S[31], 0d);
_ = J.Set(self, N.quietT, ref S[32], 0d);
_ = J.Set(self, N.callT, ref S[33], 4d);
_ = J.Set(self, N.lamps, ref S[34], (Val)J.O0());
if (!J.T(J.Get(S_83, N.v, ref S[35]))) { _ = J.Set(S_83, N.v, ref S[36], 1d);
_ = J.Set(S_83, N.had, ref S[37], (Val)J.O0());
if (J.T(J.Get(s_81, N.sunEnd, ref S[38]))) { { Arr t7 = J.It(PIECES_20); for (int it7 = 0; it7 < t7.n; it7++) { Val q_86 = t7.a[it7];
{ _ = J.SetK(J.Get(S_83, N.had, ref S[41]), J.Get(q_86, N.id, ref S[40]), 1d);
} } }
}
{ Arr t9 = J.It(LANDS_21); for (int it9 = 0; it9 < t9.n; it9++) { Val id_87 = t9.a[it9];
{ if (J.T((J.NN(out Val t10, J.GetK(s_81, id_87)) ? J.Get(t10, N.open, ref S[42]) : default(Val)))) { _ = J.SetK(J.Get(S_83, N.had, ref S[44]), id_87, 1d);
}
} } }
{ Arr t12 = J.It(PIECES_20); for (int it12 = 0; it12 < t12.n; it12++) { Val q_88 = t12.a[it12];
{ if (J.T(hasPiece_22(s_81, q_88))) { _ = J.SetK(J.Get(S_83, N.got, ref S[47]), J.Get(q_88, N.id, ref S[46]), 1d);
}
} } }
_ = J.Set(S_83, N.placed, ref S[51], ((J.T(J.Get(s_81, N.lighthouse, ref S[48])) || J.T(J.Get(s_81, N.sunEnd, ref S[49]))) ? J.KeyN(J.Get(S_83, N.got, ref S[50])) : 0d));
double n_85 = J.KeyN((J.T(out Val t14, J.Get(s_81, N.shards, ref S[52])) ? t14 : (Val)J.O0()));
if (J.T(n_85)) { _ = J.Set(s_81, N.motes, ref S[54], J.Add(J.Get(s_81, N.motes, ref S[53]), (Val)((n_85 * 10d))));
}
_ = J.Set(s_81, N.shards, ref S[55], (Val)J.O0());
if (old_82) { _ = J.Set(J.Get(S_83, N.said, ref S[60]), N.main, ref S[61], J.Set(J.Get(S_83, N.said, ref S[58]), N.mist, ref S[59], 1d));
}
}
_ = J.Set(self, N.at, ref S[65], J.M(J.Get(J.Get(M_world.world_169, N.lighthouse, ref S[62]), N.position, ref S[63]), N.clone, ref S[64]));
_ = J.Set(self, N.top, ref S[71], J.M(J.M(J.Get(self, N.at, ref S[66]), N.clone, ref S[67]), N.setY, ref S[68], (J.Yn(J.Get(self, N.at, ref S[69]), ref S[70]) + 15.9d)));
_ = J.Set(self, N.door, ref S[75], J.M(J.M(J.Get(self, N.at, ref S[72]), N.clone, ref S[73]), N.add, ref S[74], (Val)new Three.Vector3((Lib.Sin(DOOR_27) * 5d), 0d, (Lib.Cos(DOOR_27) * 5d))));
_ = J.Set(J.Get(self, N.door, ref S[83]), N.y, ref S[84], M_world.groundAt_144(J.Xn(J.Get(self, N.door, ref S[77]), ref S[78]), J.Zn(J.Get(self, N.door, ref S[79]), ref S[80]), (J.Yn(J.Get(self, N.at, ref S[81]), ref S[82]) + 6d)));
_ = J.Set(self, N.piece, ref S[85], chunk_25(0.55d, 3d));
_ = J.Set(J.Get(self, N.piece, ref S[87]), N.visible, ref S[88], false);
_ = J.M(J.Get(G_80, N.scene, ref S[89]), N.add, ref S[90], J.Get(self, N.piece, ref S[91]));
_ = J.Set(self, N.beam, ref S[92], M_fx.lightBeam_29((Val)(16767370d), 16d, 0.8d));
_ = J.M(J.Get(J.Get(self, N.beam, ref S[93]), N.position, ref S[94]), N.copy, ref S[95], J.Get(self, N.door, ref S[96]));
_ = J.Set(J.Get(self, N.beam, ref S[98]), N.visible, ref S[99], false);
_ = J.Set(J.Get(J.Get(self, N.beam, ref S[102]), N.userData, ref S[103]), N.level, ref S[104], "home");
_ = J.M(J.Get(G_80, N.scene, ref S[105]), N.add, ref S[106], J.Get(self, N.beam, ref S[107]));
Val iron_84 = M_beasts.skin_7(J.O(L2, 4d));
{ Arr t21 = J.Walk(LAMPS_26); for (int it21 = 0; it21 < t21.n; it21++) { string id_89 = J.S(t21.a[it21]);
{ _ = J.SetK(J.Get(self, N.lamps, ref S[110]), id_89, J.M(self, N.post, ref S[109], id_89, J.CS(J.GetK(J.Tmp(out Val t23, LAMPS_26), id_89), t23), iron_84));
} } }
_ = J.Set(self, N.spare, ref S[112], J.M(self, N.lantern, ref S[111], iron_84));
_ = J.Set(J.Get(self, N.spare, ref S[115]), N.visible, ref S[116], J.Eq(J.Get(S_83, N.lantern, ref S[114]), (Val)(2d)));
_ = J.Set(self, N.lark, ref S[117], (Val)J.O0());
{ Arr t25 = J.Walk(LAMPS_26); for (int it25 = 0; it25 < t25.n; it25++) { string id_90 = J.S(t25.a[it25]);
{ Val L_91 = J.GetK(J.Get(self, N.lamps, ref S[118]), id_90);
Val pos_92 = J.M(J.M(J.Get(L_91, N.pos, ref S[119]), N.clone, ref S[120]), N.add, ref S[121], (Val)new Three.Vector3(1.9d, 0d, 0.9d));
_ = J.Set(pos_92, N.y, ref S[125], M_world.groundAt_144(J.Xn(pos_92, ref S[122]), J.Zn(pos_92, ref S[123]), (J.Yn(pos_92, ref S[124]) + 4d)));
Val k_93 = J.SetK(J.Get(self, N.lark, ref S[128]), id_90, J.New((Val)M_entities.Keeper_89, "v-lark", pos_92, J.Get(G_80, N.scene, ref S[127])));
_ = J.Set(k_93, N.col, ref S[129], J.At(M_world.colliders_154, (J.Len(M_world.colliders_154) - 1d)));
_ = J.Set(J.Get(J.Get(k_93, N.model, ref S[132]), N.userData, ref S[133]), N.level, ref S[134], id_90);
_ = J.Set(J.Get(J.Get(J.Get(k_93, N.flame, ref S[138]), N.g, ref S[139]), N.userData, ref S[140]), N.level, ref S[141], id_90);
} } }
_ = J.M(self, N.where, ref S[142]);
return default(Val);
}
public static Val Road_28_count(Val self) { return (Val)(piecesOf_23(J.Get(J.Get(self, N.G, ref S[143]), N.state, ref S[144])));
}
public static Val Road_28_got(Val self) { return (Val)(J.KeyN(J.Get(J.Get(self, N.S, ref S[145]), N.got, ref S[146])));
}
public static Val Road_28_waiting(Val self) { return (Val)((J.T(J.Get(self, N.placing, ref S[147])) ? 0d : (J.N(J.M(self, N.got, ref S[148])) - J.N(J.Get(J.Get(self, N.S, ref S[149]), N.placed, ref S[150])))));
}
public static Val Road_28_next(Val self) { return (J.T(out Val t29, J.M(PIECES_20, N.find, ref S[151], J.F1((_22, q_94) => (Val)(!J.T(hasPiece_22(J.Get(J.Get(self, N.G, ref S[152]), N.state, ref S[153]), q_94)))))) ? t29 : Val.Null);
}
public static Val Road_28_quiet(Val self) { Val G_95 = J.Get(self, N.G, ref S[154]);
Val pl_96 = J.Get(G_95, N.player, ref S[155]);
return (J.T(out Val t30, (J.T(out Val t31, (J.T(out Val t32, (J.T(out Val t33, (J.T(out Val t34, (J.T(out Val t35, (J.T(out Val t36, (J.T(out Val t37, (J.T(out Val t38, (Val)(((((((((J.Eq(J.Get(G_95, N.mode, ref S[156]), (Val)("play")) && !J.T(J.Get(G_95, N.cut, ref S[157]))) && !J.T(J.Get(G_95, N.celeb, ref S[158]))) && !J.T(J.Get(G_95, N.camView, ref S[159]))) && !J.T(J.Get(G_95, N.hang, ref S[160]))) && !J.T(J.Get(G_95, N.ferry, ref S[161]))) && !J.T(J.Get(J.Get(G_95, N.voyage, ref S[162]), N.travel, ref S[163]))) && !J.T(J.Get(J.Get(G_95, N.ray, ref S[164]), N.riding, ref S[165]))) && !J.T((J.NN(out Val t40, J.Get(G_95, N.balloon, ref S[166])) ? J.Get(t40, N.on, ref S[167]) : default(Val)))))) ? J.Get(pl_96, N.grounded, ref S[168]) : t38)) ? (Val)(!J.T((J.NN(out Val t41, J.Get(pl_96, N.standingOn, ref S[169])) ? J.Get(t41, N.vy, ref S[170]) : default(Val)))) : t37)) ? (Val)(!J.T(J.M(J.Get(G_95, N.ui, ref S[171]), N.dialogueActive, ref S[172]))) : t36)) ? (Val)(!J.T(J.Get(J.Get(J.Get(G_95, N.ui, ref S[173]), N.pause, ref S[174]), N.open, ref S[175]))) : t35)) ? (Val)(!J.T(J.M(G_95, N.waking, ref S[176]))) : t34)) ? (Val)(!J.T(J.Get(J.Get(G_95, N.guardians, ref S[177]), N.active, ref S[178]))) : t33)) ? (Val)(!J.T(J.Get(J.Get(G_95, N.lands, ref S[179]), N.boss, ref S[180]))) : t32)) ? (Val)(!J.T(J.Get(self, N.placing, ref S[181]))) : t31)) ? (Val)(!J.T(J.Get(self, N.playing, ref S[182]))) : t30);
}
public static Val Road_28_gain(Val self, Val q_97) { Val G_98 = J.Get(self, N.G, ref S[183]);
Val S_99 = J.Get(self, N.S, ref S[184]);
_ = J.SetK(J.Get(S_99, N.got, ref S[187]), J.Get(q_97, N.id, ref S[186]), 1d);
_ = J.M(J.Get(G_98, N.ui, ref S[188]), N.endCall, ref S[189]);
_ = J.Set(self, N.callT, ref S[190], 6d);
Val n_100 = J.M(self, N.count, ref S[191]);
_ = J.M(G_98, N.celebrate, ref S[192], "a piece of the sun", J.Get(q_97, N.name, ref S[193]), string.Concat(new string[] { sunIcon_24(n_100, "10vh"), "<br>", J.S(n_100), " of ", J.S(J.Len(PIECES_20)) }));
_ = J.Set(J.Get(G_98, N.celeb, ref S[195]), N.piece, ref S[196], true);
_ = J.Set(self, N.show, ref S[197], 4.2d);
_ = J.Set(J.Get(self, N.piece, ref S[199]), N.visible, ref S[200], true);
{ Arr t45 = J.Walk(J.Get(G_98, N.wisps, ref S[201])); for (int it45 = 0; it45 < t45.n; it45++) { string k_101 = J.S(t45.a[it45]);
{ if (J.T(J.Get(J.GetK(J.Get(G_98, N.wisps, ref S[202]), k_101), N.friend, ref S[203]))) { _ = J.Set(J.Get(J.GetK(J.Get(G_98, N.wisps, ref S[206]), k_101), N.obj, ref S[207]), N.visible, ref S[208], false);
}
} } }
_ = J.Set(self, N.first, ref S[209], J.Eq(n_100, (Val)(1d)));
_ = J.M(G_98, N.save, ref S[210]);
return default(Val);
}
public static Val Road_28_place(Val self, Val done_102) { Val G_103 = J.Get(self, N.G, ref S[211]);
Val pl_104 = J.Get(G_103, N.player, ref S[212]);
Val n_105 = J.M(self, N.waiting, ref S[213]);
if ((J.N(n_105) <= 0d)) { return default(Val);
}
_ = J.Set(self, N.placing, ref S[221], J.O(L3, 0d, n_105, done_102, !J.T(J.Get(J.Get(G_103, N.state, ref S[214]), N.lighthouse, ref S[215])), J.M(J.M(J.Get(pl_104, N.pos, ref S[216]), N.clone, ref S[217]), N.setY, ref S[218], (J.Yn(J.Get(pl_104, N.pos, ref S[219]), ref S[220]) + 2.6d)), 0d));
_ = J.Set(J.Get(self, N.piece, ref S[223]), N.visible, ref S[224], true);
_ = J.M(J.Get(G_103, N.ui, ref S[225]), N.showHud, ref S[226], false);
_ = J.M(J.Get(G_103, N.ui, ref S[227]), N.prompt, ref S[228], Val.Null);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = J.M(pl_104, N.oneShot, ref S[229], "Spellcast_Raise", 1.4d);
double f_106 = Lib.Atan2((J.Xn(J.Get(self, N.at, ref S[230]), ref S[231]) - J.Xn(J.Get(pl_104, N.pos, ref S[232]), ref S[233])), (J.Zn(J.Get(self, N.at, ref S[234]), ref S[235]) - J.Zn(J.Get(pl_104, N.pos, ref S[236]), ref S[237])));
_ = J.Set(pl_104, N.yaw, ref S[238], f_106);
return default(Val);
}
public static Val Road_28_placeStep(Val self, Val dt_107) { Val Q_108 = J.Get(self, N.placing, ref S[239]);
Val G_109 = J.Get(self, N.G, ref S[240]);
Val s_110 = J.Get(G_109, N.state, ref S[241]);
Val d_111 = (Val)new Three.Vector3(Lib.Sin((DOOR_27 + 0.35d)), 0d, Lib.Cos((DOOR_27 + 0.35d)));
Val pos_112 = J.M(J.M(J.Get(self, N.at, ref S[242]), N.clone, ref S[243]), N.addScaledVector, ref S[244], d_111, 23d);
_ = J.Set(pos_112, N.y, ref S[249], Lib.Max((J.Yn(J.Get(self, N.at, ref S[245]), ref S[246]) + 5d), (M_world.groundAt_144(J.Xn(pos_112, ref S[247]), J.Zn(pos_112, ref S[248]), 30d) + 2d)));
_ = J.Set(Q_108, N.t, ref S[251], J.Add(J.Get(Q_108, N.t, ref S[250]), dt_107));
_ = J.Set(G_109, N.camView, ref S[258], J.O(L4, pos_112, J.M(J.M(J.Get(self, N.at, ref S[252]), N.clone, ref S[253]), N.setY, ref S[254], ((J.Yn(J.Get(self, N.at, ref S[255]), ref S[256]) + 8.6d) + (Lib.Min(1d, (J.N(J.Get(Q_108, N.t, ref S[257])) / 2.4d)) * 2d))), 52d));
if (!J.T(J.Get(Q_108, N.lit, ref S[259]))) { double k_113 = Lib.Min(1d, (J.N(J.Get(Q_108, N.t, ref S[260])) / 2.3d));
double e_114 = ((k_113 * k_113) * (3d - (2d * k_113)));
double w_115 = ((1d - e_114) * 5d);
_ = J.M(J.Get(J.Get(self, N.piece, ref S[261]), N.position, ref S[262]), N.lerpVectors, ref S[263], J.Get(Q_108, N.a, ref S[264]), J.Get(self, N.top, ref S[265]), e_114);
_ = J.Set(J.Tmp(out Val t48, J.Get(J.Get(self, N.piece, ref S[266]), N.position, ref S[267])), N.x, ref S[269], (J.Xn(t48, ref S[268]) + ((Lib.Sin((k_113 * 9d)) * w_115) * 0.45d)));
_ = J.Set(J.Tmp(out Val t49, J.Get(J.Get(self, N.piece, ref S[270]), N.position, ref S[271])), N.z, ref S[273], (J.Zn(t49, ref S[272]) + (((Lib.Cos((k_113 * 9d)) * w_115) * 0.45d) - ((1d - e_114) * 2.2d))));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[274]), N.scale, ref S[275]), N.setScalar, ref S[276], 1.4d);
if ((Lib.Random() < (J.N(dt_107) * 50d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.piece, ref S[277]), N.position, ref S[278]), J.O(L5, 0d, 0.6d, 0d), J.O(L6, 16762976d, 1d, 0.4d));
}
if ((k_113 == 1d)) { _ = J.Set(Q_108, N.lit, ref S[279], 1d);
_ = J.Set(J.Get(self, N.piece, ref S[281]), N.visible, ref S[282], false);
_ = J.Set(J.Tmp(out Val t51, J.Get(self, N.S, ref S[283])), N.placed, ref S[286], J.Add(J.Get(t51, N.placed, ref S[284]), J.Get(Q_108, N.n, ref S[285])));
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_input.rumble_8(0.9d, 0.7d, 500d);
_ = J.M(G_109, N.shake, ref S[287], 0.4d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[288]), J.O(L7, 130d, 16767370d, 14d, 1.6d, 0.8d));
if (J.T(J.Get(Q_108, N.first, ref S[289]))) { _ = J.Set(s_110, N.lighthouse, ref S[290], true);
_ = J.Set(s_110, N.maxHp, ref S[292], (J.Gn(s_110, N.maxHp, ref S[291]) + 1d));
_ = J.Set(J.Get(G_109, N.player, ref S[295]), N.maxHp, ref S[296], J.Get(s_110, N.maxHp, ref S[294]));
_ = J.Set(J.Get(G_109, N.player, ref S[299]), N.hp, ref S[300], J.Get(s_110, N.maxHp, ref S[298]));
_ = J.M(G_109, N.lightUp, ref S[301]);
}
_ = J.Set(G_109, N.lhGrow, ref S[302], 0.55d);
_ = J.M(self, N.glow, ref S[303]);
_ = J.M(J.Get(G_109, N.ui, ref S[304]), N.banner, ref S[305], (J.T(J.Get(Q_108, N.first, ref S[306])) ? "the lighthouse is lit" : "one more in the lighthouse"), string.Concat(J.S(J.Add(J.Get(J.Get(self, N.S, ref S[307]), N.placed, ref S[308]), (J.T(out Val t54, J.Get(J.Get(self, N.S, ref S[309]), N.test, ref S[310])) ? t54 : (Val)(0d)))), " of ", J.S(J.Len(PIECES_20))), (J.T(J.Get(Q_108, N.first, ref S[311])) ? "You feel stronger: one more heart" : ""));
_ = J.M(G_109, N.save, ref S[312]);
}
}
if ((J.N(J.Get(Q_108, N.t, ref S[314])) > 5.4d)) { _ = J.Set(self, N.placing, ref S[315], Val.Null);
_ = J.Set(G_109, N.camView, ref S[316], Val.Null);
_ = J.M(J.Get(G_109, N.ui, ref S[317]), N.showHud, ref S[318], true);
_ = J.M(G_109, N.snapCamera, ref S[319]);
if (J.T(J.Get(Q_108, N.done, ref S[320]))) { _ = J.M(Q_108, N.done, ref S[321]);
}
}
return default(Val);
}
public static Val Road_28_glow(Val self) { Val g_116 = J.Get(J.Get(self, N.G, ref S[322]), N.lampGlow, ref S[323]);
if (J.T(g_116)) { _ = J.M(J.Get(g_116, N.scale, ref S[324]), N.setScalar, ref S[325], (13d + (J.N(J.Get(J.Get(self, N.S, ref S[326]), N.placed, ref S[327])) * 1.4d)));
}
return default(Val);
}
public static Val Road_28_get_reach(Val self) { return (Val)((30d + (Lib.Max(1d, J.N(J.Get(J.Get(self, N.S, ref S[328]), N.placed, ref S[329]))) * 4d)));
}
public static Val Road_28_post(Val self, Val id_117, Val p_118, Val iron_119) { _ = J.Set(p_118, N.y, ref S[332], M_world.groundAt_144(J.Xn(p_118, ref S[330]), J.Zn(p_118, ref S[331]), 90d));
Val s_120 = J.New((Val)M_beasts.Sculpt_13);
double D_121 = 3948362d;
_ = J.M(s_120, N.add, ref S[333], M_beasts.tube_10(J.A(J.A(0d, (-0.4d), 0d), J.A(0d, 2.9d, 0d), J.A(0.12d, 3.35d, 0d), J.A(0.5d, 3.5d, 0d), J.A(0.85d, 3.3d, 0d)), J.A(0.09d, 0.075d, 0.06d, 0.05d, 0.045d), 8d, 22d, default(Val)), D_121);
_ = J.M(s_120, N.add, ref S[334], M_beasts.lathe_11(J.A(J.A(0.3d, (-0.2d)), J.A(0.26d, 0.12d), J.A(0.13d, 0.3d), J.A(0.09d, 0.5d)), Val.Null, 14d), 4869464d);
_ = J.M(s_120, N.add, ref S[335], M_beasts.lathe_11(J.A(J.A(0.02d, 0.34d), J.A(0.1d, 0.26d), J.A(0.3d, 0.1d), J.A(0.3d, 0.06d), J.A(0.2d, 0.05d)), Val.Null, 8d), D_121, J.A(0.85d, 2.92d, 0d));
_ = J.M(s_120, N.add, ref S[336], M_beasts.lathe_11(J.A(J.A(0.2d, (-0.5d)), J.A(0.24d, (-0.46d)), J.A(0.22d, (-0.4d)), J.A(0.02d, (-0.4d))), Val.Null, 8d), D_121, J.A(0.85d, 2.92d, 0d));
{ double i_126 = 0d;
for (; (i_126 < 4d); i_126++) { { double a_127 = ((i_126 * 1.5708d) + 0.785d);
_ = J.M(s_120, N.add, ref S[337], M_beasts.tube_10(J.A(J.A((0.85d + (Lib.Cos(a_127) * 0.2d)), 2.5d, (Lib.Sin(a_127) * 0.2d)), J.A((0.85d + (Lib.Cos(a_127) * 0.25d)), 3d, (Lib.Sin(a_127) * 0.25d))), J.A(0.02d, 0.02d), 5d, 0d, default(Val)), D_121);
} } }
Val g_122 = (Val)new Three.Group();
_ = J.M(s_120, N.mesh, ref S[338], iron_119, g_122);
Val lamp_123 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.15d, 12d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L8, 16773312d)));
_ = J.Set(J.Get(lamp_123, N.scale, ref S[340]), N.y, ref S[341], 1.35d);
_ = J.M(J.Get(lamp_123, N.position, ref S[342]), N.set, ref S[343], 0.85d, 2.72d, 0d);
_ = J.M(g_122, N.add, ref S[344], lamp_123);
Val gl_124 = M_fx.glowSprite_24((Val)(16761962d), 3.4d, 0.7d);
_ = J.M(J.Get(gl_124, N.position, ref S[345]), N.copy, ref S[346], J.Get(lamp_123, N.position, ref S[347]));
_ = J.M(g_122, N.add, ref S[348], gl_124);
_ = J.M(J.Get(g_122, N.position, ref S[349]), N.copy, ref S[350], p_118);
_ = J.Set(J.Get(g_122, N.userData, ref S[352]), N.level, ref S[353], id_117);
_ = J.M(J.Get(J.Get(self, N.G, ref S[354]), N.scene, ref S[355]), N.add, ref S[356], g_122);
_ = J.M(M_world.colliders_154, N.push, ref S[357], J.O(L9, J.X(p_118, ref S[358]), J.Z(p_118, ref S[359]), 0.35d, (J.Yn(p_118, ref S[360]) + 3d)));
Val L_125 = J.O(L10, p_118, id_117, true, 9d, gl_124, 0d, J.F0((self30) => { return default(Val);
}), J.F0((self31) => { return default(Val);
}), J.O(L11, false));
_ = J.M(J.Get(J.Get(self, N.G, ref S[361]), N.allLamps, ref S[362]), N.push, ref S[363], L_125);
return L_125;
}
public static Val Road_28_spawnAt(Val self, Val id_128) { Val L_129 = J.GetK(J.Get(self, N.lamps, ref S[364]), id_128);
return ((J.T(L_129) && J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[365]), N.rest, ref S[366]), id_128))) ? J.M(J.M(J.Get(L_129, N.pos, ref S[367]), N.clone, ref S[368]), N.add, ref S[369], (Val)new Three.Vector3(0.6d, 0d, 2.2d)) : Val.Null);
}
public static Val Road_28_restStep(Val self, Val dt_130) { Val G_131 = J.Get(self, N.G, ref S[370]);
Val pl_132 = J.Get(G_131, N.player, ref S[371]);
Val L_133 = J.GetK(J.Get(self, N.lamps, ref S[372]), J.Get(G_131, N.level, ref S[373]));
if (!J.T(L_133)) { return default(Val);
}
_ = J.M(J.Get(J.Get(L_133, N.gl, ref S[374]), N.scale, ref S[375]), N.setScalar, ref S[376], (3.4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[377])) * 7d)) * 0.12d)));
if ((((Lib.Hypot((J.Xn(J.Get(pl_132, N.pos, ref S[386]), ref S[387]) - J.Xn(J.Get(L_133, N.pos, ref S[388]), ref S[389])), (J.Zn(J.Get(pl_132, N.pos, ref S[390]), ref S[391]) - J.Zn(J.Get(L_133, N.pos, ref S[392]), ref S[393]))) > 3.6d) || (Math.Abs((J.Yn(J.Get(pl_132, N.pos, ref S[398]), ref S[399]) - J.Yn(J.Get(L_133, N.pos, ref S[400]), ref S[401]))) > 3d)) || !J.T(J.Get(pl_132, N.grounded, ref S[402])))) { _ = J.Set(L_133, N.heal, ref S[403], 0d);
return default(Val);
}
if (!J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[404]), N.rest, ref S[405]), J.Get(L_133, N.isle, ref S[406])))) { _ = J.SetK(J.Get(J.Get(self, N.S, ref S[410]), N.rest, ref S[411]), J.Get(L_133, N.isle, ref S[409]), 1d);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = J.M(G_131, N.hintOnce, ref S[412], "lamp", "Rest by a lamp to get your hearts back. If you faint, you'll wake up here.", 8d);
_ = J.M(G_131, N.save, ref S[413]);
}
if (((J.Gn(pl_132, N.hp, ref S[416]) < J.Gn(pl_132, N.maxHp, ref S[417])) && (J.N(J.Set(L_133, N.heal, ref S[421], J.Add(J.Get(L_133, N.heal, ref S[420]), dt_130))) > 1.3d))) { _ = J.Set(L_133, N.heal, ref S[422], 0d);
_ = J.Set(pl_132, N.hp, ref S[424], (J.Gn(pl_132, N.hp, ref S[423]) + 1d));
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(pl_132, N.pos, ref S[425]), N.clone, ref S[426]), N.setY, ref S[427], (J.Yn(J.Get(pl_132, N.pos, ref S[428]), ref S[429]) + 1d)), J.O(L12, 14d, 16767370d, 2d, 0.9d, 0.3d, 2d));
}
return default(Val);
}
public static Val Road_28_lantern(Val self, Val iron_134) { Val s_135 = J.New((Val)M_beasts.Sculpt_13);
double D_136 = 9082024d;
Val g_137 = (Val)new Three.Group();
_ = J.M(s_135, N.add, ref S[430], M_beasts.tube_10(J.A(J.A(0d, 0.5d, (-1d)), J.A(0d, 0.55d, (-0.1d)), J.A(0d, 0.4d, 0d)), J.A(0.05d, 0.05d, 0.03d), 7d, 0d, default(Val)), 3948362d);
_ = J.M(s_135, N.add, ref S[431], M_beasts.lathe_11(J.A(J.A(0.02d, 0.42d), J.A(0.09d, 0.34d), J.A(0.27d, 0.16d), J.A(0.27d, 0.12d), J.A(0.18d, 0.1d)), Val.Null, 8d), D_136);
_ = J.M(s_135, N.add, ref S[432], M_beasts.lathe_11(J.A(J.A(0.18d, (-0.42d)), J.A(0.22d, (-0.38d)), J.A(0.2d, (-0.32d)), J.A(0.02d, (-0.32d))), Val.Null, 8d), D_136);
{ double i_140 = 0d;
for (; (i_140 < 4d); i_140++) { { double a_141 = ((i_140 * 1.5708d) + 0.785d);
_ = J.M(s_135, N.add, ref S[433], M_beasts.tube_10(J.A(J.A((Lib.Cos(a_141) * 0.19d), (-0.4d), (Lib.Sin(a_141) * 0.19d)), J.A((Lib.Cos(a_141) * 0.23d), 0.13d, (Lib.Sin(a_141) * 0.23d))), J.A(0.018d, 0.018d), 5d, 0d, default(Val)), D_136);
} } }
_ = J.M(s_135, N.mesh, ref S[434], iron_134, g_137);
Val l_138 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.13d, 12d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L8, 15266559d)));
_ = J.Set(J.Get(l_138, N.scale, ref S[436]), N.y, ref S[437], 1.4d);
_ = J.Set(J.Get(l_138, N.position, ref S[439]), N.y, ref S[440], (-0.12d));
_ = J.M(g_137, N.add, ref S[441], l_138);
Val gl_139 = M_fx.glowSprite_24((Val)(13624063d), 2.6d, 0.6d);
_ = J.Set(J.Get(gl_139, N.position, ref S[443]), N.y, ref S[444], (-0.12d));
_ = J.M(g_137, N.add, ref S[445], gl_139);
_ = J.M(J.M(J.Get(g_137, N.position, ref S[446]), N.copy, ref S[447], J.Get(self, N.at, ref S[448])), N.add, ref S[449], (Val)new Three.Vector3((Lib.Sin(DOOR_27) * 3.9d), 3.7d, (Lib.Cos(DOOR_27) * 3.9d)));
_ = J.Set(J.Get(g_137, N.rotation, ref S[451]), N.y, ref S[452], DOOR_27);
_ = J.Set(J.Get(g_137, N.userData, ref S[454]), N.level, ref S[455], "home");
_ = J.M(J.Get(J.Get(self, N.G, ref S[456]), N.scene, ref S[457]), N.add, ref S[458], g_137);
return g_137;
}
public static Val Road_28_where(Val self) { string at_142 = (J.T((J.NN(out Val t63, J.Get(J.Get(J.Get(self, N.G, ref S[459]), N.state, ref S[460]), N.wick, ref S[461])) ? J.Get(t63, N.night, ref S[462]) : default(Val))) ? "wick" : "main");
if (J.Eq((Val)(at_142), J.Get(self, N.larkAt, ref S[463]))) { return default(Val);
}
_ = J.Set(self, N.larkAt, ref S[464], at_142);
{ Arr t64 = J.Walk(J.Get(self, N.lark, ref S[465])); for (int it64 = 0; it64 < t64.n; it64++) { string id_143 = J.S(t64.a[it64]);
{ Val k_144 = J.GetK(J.Get(self, N.lark, ref S[466]), id_143);
bool on_145 = (id_143 == at_142);
double i_146 = J.N(J.M(M_world.colliders_154, N.indexOf, ref S[467], J.Get(k_144, N.col, ref S[468])));
_ = J.Set(J.Get(k_144, N.model, ref S[470]), N.visible, ref S[471], on_145);
_ = J.Set(J.Get(J.Get(k_144, N.flame, ref S[474]), N.g, ref S[475]), N.visible, ref S[476], on_145);
if ((on_145 && (i_146 < 0d))) { _ = J.M(M_world.colliders_154, N.push, ref S[477], J.Get(k_144, N.col, ref S[478]));
}
if ((!on_145 && (i_146 >= 0d))) { _ = J.M(M_world.colliders_154, N.splice, ref S[479], i_146, 1d);
}
} } }
return default(Val);
}
public static Val Road_28_larkPos(Val self) { return J.Get(J.GetK(J.Get(self, N.lark, ref S[480]), J.Get(self, N.larkAt, ref S[481])), N.pos, ref S[482]);
}
public static Val Road_28_talk(Val self) { Val G_147 = default(Val);
Val S_148 = default(Val);
G_147 = J.Get(self, N.G, ref S[483]);
S_148 = J.Get(self, N.S, ref S[484]);
Val D_149 = J.Get(S_148, N.said, ref S[485]);
Val say_150(Val list_153, Val done_154) => J.M(J.Get(G_147, N.story, ref S[486]), N.scene, ref S[487], list_153, done_154);
Val n_151 = J.Set(D_149, N.lark, ref S[489], J.Add((J.T(out Val t67, J.Get(D_149, N.lark, ref S[488])) ? t67 : (Val)(0d)), (Val)(1d)));
if ((J.Eq(J.Get(self, N.larkAt, ref S[490]), (Val)("wick")) && !J.T(J.Get(S_148, N.lantern, ref S[491])))) { return say_150(J.A(J.A("lark", "There you are. You held off the whole dark with one bonfire. I'd have paid to see that."), J.A("ember", "We're keeping the pieces in the lighthouse! All of them!"), J.A("lark", "Are you? Then you'll want a good lantern up there. I've got a spare.", "It's an old one, but it's never gone out on me.")), J.F0((_39) => { _ = J.Set(S_148, N.lantern, ref S[492], 1d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = J.M(J.Get(G_147, N.ui, ref S[493]), N.objective, ref S[494], "Hang Lark's lantern in the lighthouse at home", 9d);
_ = J.M(G_147, N.save, ref S[495]);
return default(Val);
}));
}
if (J.Eq(n_151, (Val)(1d))) { return say_150(J.A(J.A("lark", "You're new. I know everybody on this road.", "I'm Lark. I do the lamps. Somebody has to.", "Sit by one when you're tired. It'll put you right.", "How are you, though?"), J.A("ember", "We're great!"), J.A("lark", "I was asking your friend.")), default(Val));
}
if (J.Eq(n_151, (Val)(2d))) { return say_150(J.A(J.A("ember", "What happened to your hand?"), J.A("lark", "This? Old burn. I'm terrible with stoves.")), default(Val));
}
Val more_152 = (J.Eq(J.Get(self, N.larkAt, ref S[496]), (Val)("wick")) ? J.A("Agnes tried to give me a pie. I said I'd just eaten.", "I'll be a few lamps ahead of you, most likely. I walk faster than I look.", "How's Bram? Did he ever turn around?") : J.A("This one was out for a year before anybody told me. Imagine that. A whole year, and everybody just walked past it in the dark.", "If you see a lamp that's lit, that was me. If you see one that isn't, I'm getting to it.", "You've got straw in your hair. No, other side."));
_ = J.M(J.Get(G_147, N.ui, ref S[497]), N.say, ref S[498], "Lark, the lamplighter", J.A(J.At(more_152, (J.N(n_151) % 3d))));
return default(Val);
}
public static Val Road_28_passing(Val self, Val dt_155) { Val G_156 = default(Val);
Val D_158 = default(Val);
Val p_159 = default(Val);
G_156 = J.Get(self, N.G, ref S[499]);
Val s_157 = J.Get(G_156, N.state, ref S[500]);
D_158 = J.Get(J.Get(self, N.S, ref S[501]), N.said, ref S[502]);
p_159 = J.Get(J.Get(G_156, N.player, ref S[503]), N.pos, ref S[504]);
Val lv_160 = J.Get(G_156, N.level, ref S[505]);
if (((((((((!J.T(J.M(J.Get(s_157, N.wisps, ref S[506]), N.includes, ref S[507], "ember")) || J.T(J.Get(G_156, N.cut, ref S[508]))) || J.T(J.Get(G_156, N.celeb, ref S[509]))) || J.T(J.Get(G_156, N.camView, ref S[510]))) || J.T(J.M(J.Get(G_156, N.ui, ref S[511]), N.dialogueActive, ref S[512]))) || J.T(J.Get(self, N.placing, ref S[513]))) || J.T(J.Get(J.Get(G_156, N.lands, ref S[514]), N.boss, ref S[515]))) || J.T(J.M(J.Get(G_156, N.ui, ref S[516]), N.calling, ref S[517]))) || (J.Set(self, N.callT, ref S[521], (J.N(J.Get(self, N.callT, ref S[520])) - J.N(dt_155))) > 0d))) { return default(Val);
}
_ = J.Set(self, N.callT, ref S[522], 0.5d);
bool e_161(string k_163, Val on_164, string text_165, string who_166) { if ((J.T(J.GetK(D_158, k_163)) || !J.T(on_164))) { return false;
}
_ = J.SetK(D_158, k_163, 1d);
_ = J.Set(self, N.callT, ref S[523], 7d);
_ = J.M(J.Get(G_156, N.ui, ref S[524]), N.call, ref S[525], who_166, text_165);
_ = M_audio.sfx_20((Val)("talk"), 1d);
_ = J.M(G_156, N.save, ref S[526]);
return true;
}
Val near_162(Val q_167, double r_168) => (J.T(out Val t68, q_167) ? (Val)((Lib.Hypot((J.Xn(q_167, ref S[531]) - J.Xn(p_159, ref S[532])), (J.Zn(q_167, ref S[533]) - J.Zn(p_159, ref S[534]))) < r_168)) : t68);
if (J.Eq(lv_160, (Val)("home"))) { return (Val)((e_161("door", (J.T(out Val t70, (Val)((J.N(J.M(self, N.waiting, ref S[536])) > 0d))) ? J.Get(s_157, N.lighthouse, ref S[537]) : t70), "Hurry up, let's get it inside! It's heavy! Not for me, I'm not carrying it.", "Ember") || e_161("bigger", (Val)(J.Eq(J.Get(J.Get(self, N.S, ref S[538]), N.placed, ref S[539]), (Val)(2d))), "The sun looks a little fatter. Does it look fatter to you?", "Ember")));
}
if (J.Eq(lv_160, (Val)("main"))) { return (Val)((((e_161("lark0", (J.T(out Val t72, (Val)((J.Eq(J.Get(self, N.larkAt, ref S[540]), (Val)("main")) && !J.T(J.Get(D_158, N.lark, ref S[541]))))) ? near_162(J.M(self, N.larkPos, ref S[542]), 9d) : t72), "Watch your step. I haven't got to that one yet.", "Somebody with a lamp") || e_161("up", (Val)(((!J.T(J.Get(s_157, N.heart, ref S[543])) && (J.N(J.Get(J.Get(G_156, N.player, ref S[546]), N.lift, ref S[547])) > 7d)) && !J.T(J.Get(J.Get(G_156, N.player, ref S[548]), N.grounded, ref S[549])))), "We're flying! Is this flying? I think this is flying!", "Ember")) || e_161("see", (J.T(out Val t75, (Val)((!J.T(J.Get(s_157, N.heart, ref S[550])) && (J.Yn(p_159, ref S[554]) > (J.N(J.Get(J.Get(G_156, N.hot, ref S[555]), N.top, ref S[556])) - 26d))))) ? near_162(J.Get(J.Get(G_156, N.hot, ref S[557]), N.T, ref S[558]), 40d) : t75), "There's somebody up there. They're just sitting there.", "Ember")) || e_161("grass", (Val)(((!!J.T(J.Get(s_157, N.heart, ref S[559])) && J.Eq(J.Get(J.Get(G_156, N.hot, ref S[560]), N.stage, ref S[561]), (Val)(3d))) && J.Eq(J.Get(J.Get(J.Get(G_156, N.showpiece, ref S[562]), N.main, ref S[563]), N.busy, ref S[564]), (Val)(false)))), "Is grass always green? Nobody told me it was green!", "Ember")));
}
if (J.Eq(lv_160, (Val)("wick"))) { return (Val)((((e_161("here", (Val)(!J.T(J.Get(J.Get(s_157, N.wick, ref S[565]), N.open, ref S[566]))), "There's a piece here somewhere. Somebody has to know where. Is anybody home?", "Ember") || e_161("hide", (J.T(out Val t79, (Val)(!J.T(J.Get(J.Get(s_157, N.wick, ref S[567]), N.open, ref S[568])))) ? J.M(Lib.Object_keys(J.Get(J.Get(J.Get(G_156, N.lands, ref S[569]), N.wick, ref S[570]), N.said, ref S[571])), N.some, ref S[572], J.F1((_43, q_169) => J.M(q_169, N.startsWith, ref S[573], "no"))) : t79), "I just saw a curtain move. There are people in there!", "Ember")) || e_161("toast", (Val)((!!J.T(J.Get(J.Get(s_157, N.wick, ref S[574]), N.open, ref S[575])) && !J.T(J.Get(J.Get(s_157, N.wick, ref S[576]), N.night, ref S[577])))), "I like it here. It smells like toast.", "Ember")) || e_161("lark1", (J.T(out Val t81, (Val)((J.Eq(J.Get(self, N.larkAt, ref S[578]), (Val)("wick")) && !J.T(J.Get(J.Get(self, N.S, ref S[579]), N.lantern, ref S[580]))))) ? near_162(J.M(self, N.larkPos, ref S[581]), 30d) : t81), "Hey, it's Lark!", "Ember")));
}
if (J.Eq(lv_160, (Val)("mist"))) { return (Val)(e_161("lake", (Val)(!J.T(J.Get(s_157, N.heart2, ref S[582]))), "This was a lake? Where did it all go? And where's our piece?", "Ember"));
}
return (Val)(false);
}
public static Val Road_28_fireAt(Val self) { return (Val)(false);
}
public static Val Road_28_waterAt(Val self) { return (Val)(false);
}
public static Val Road_28_gust(Val self) { return default(Val);
}
public static Val Road_28_targets(Val self) { return default(Val);
}
public static Val Road_28_solidHit(Val self) { return (Val)(false);
}
public static Val Road_28_pound(Val self) { return default(Val);
}
public static Val Road_28_interact(Val self, Val p_170) { Val G_171 = default(Val);
G_171 = J.Get(self, N.G, ref S[583]);
if ((J.Eq(J.Get(self, N.larkAt, ref S[584]), J.Get(G_171, N.level, ref S[585])) && (J.N(J.M(p_170, N.distanceTo, ref S[588], J.M(self, N.larkPos, ref S[589]))) < 3.4d))) { return J.O(L13, "<span class=\"btn x\">X</span> Talk to Lark", J.F0((_51) => J.M(self, N.talk, ref S[590])));
}
if ((!J.Eq(J.Get(G_171, N.level, ref S[591]), (Val)("home")) || (Lib.Hypot((J.Xn(p_170, ref S[598]) - J.Xn(J.Get(self, N.door, ref S[599]), ref S[600])), (J.Zn(p_170, ref S[601]) - J.Zn(J.Get(self, N.door, ref S[602]), ref S[603]))) > 2.6d))) { return Val.Null;
}
if ((J.N(J.M(self, N.waiting, ref S[605])) > 0d)) { return J.O(L13, string.Concat("<span class=\"btn x\">X</span> Put ", ((J.N(J.M(self, N.waiting, ref S[607])) > 1d) ? "the pieces" : "the piece"), " in the lighthouse"), J.F0((_52) => J.M(self, N.place, ref S[608], J.F0((_53) => J.M(self, N.after, ref S[609])))));
}
if (J.Eq(J.Get(J.Get(self, N.S, ref S[610]), N.lantern, ref S[611]), (Val)(1d))) { return J.O(L13, "<span class=\"btn x\">X</span> Hang up Lark's lantern", J.F0((_54) => { _ = J.Set(J.Get(self, N.S, ref S[613]), N.lantern, ref S[614], 2d);
_ = J.Set(J.Get(self, N.spare, ref S[616]), N.visible, ref S[617], true);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.Get(J.Get(self, N.spare, ref S[618]), N.position, ref S[619]), J.O(L7, 40d, 14674687d, 4d, 1d, 0.4d));
_ = J.M(G_171, N.save, ref S[620]);
_ = J.M(J.Get(G_171, N.ui, ref S[621]), N.call, ref S[622], "Sable", "That's a nice one. It looks right up there.", 5d);
return default(Val);
}));
}
return Val.Null;
}
public static Val Road_28_after(Val self) { Val q_172 = J.M(J.Get(J.Get(self, N.G, ref S[623]), N.atlas, ref S[624]), N.next, ref S[625]);
if (J.T(q_172)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[626]), N.ui, ref S[627]), N.objective, ref S[628], J.Get(q_172, N.t, ref S[629]), 12d);
}
return default(Val);
}
public static Val Road_28_update(Val self, Val dt_173) { Val s_175 = default(Val);
_ = J.Set(self, N.t, ref S[631], J.Add(J.Get(self, N.t, ref S[630]), dt_173));
Val G_174 = J.Get(self, N.G, ref S[632]);
s_175 = J.Get(G_174, N.state, ref S[633]);
Val p_176 = J.Get(J.Get(G_174, N.player, ref S[634]), N.pos, ref S[635]);
_ = J.M(self, N.where, ref S[636]);
_ = J.M(J.GetK(J.Get(self, N.lark, ref S[637]), J.Get(self, N.larkAt, ref S[638])), N.update, ref S[639], dt_173, G_174);
if (J.T(J.Get(self, N.placing, ref S[640]))) { _ = J.Set(J.Tmp(out Val t85, J.Get(J.Get(J.Get(J.Get(self, N.piece, ref S[641]), N.userData, ref S[642]), N.rock, ref S[643]), N.rotation, ref S[644])), N.y, ref S[646], (J.Yn(t85, ref S[645]) + (J.N(dt_173) * 2.4d)));
_ = J.M(self, N.placeStep, ref S[647], dt_173);
return default(Val);
}
if ((J.N(J.Get(self, N.show, ref S[649])) > 0d)) { _ = J.Set(self, N.show, ref S[651], (J.N(J.Get(self, N.show, ref S[650])) - J.N(dt_173)));
double k_178 = Lib.Min(1d, ((4.2d - J.N(J.Get(self, N.show, ref S[652]))) * 2d));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[653]), N.position, ref S[654]), N.set, ref S[655], J.X(p_176, ref S[656]), (((J.Yn(p_176, ref S[657]) + 2.2d) + (k_178 * 0.75d)) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[658])) * 2d)) * 0.06d)), J.Z(p_176, ref S[659]));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[660]), N.scale, ref S[661]), N.setScalar, ref S[662], (k_178 * 1.15d));
_ = J.Set(J.Tmp(out Val t86, J.Get(J.Get(J.Get(J.Get(self, N.piece, ref S[663]), N.userData, ref S[664]), N.rock, ref S[665]), N.rotation, ref S[666])), N.y, ref S[668], (J.Yn(t86, ref S[667]) + (J.N(dt_173) * 1.5d)));
if ((Lib.Random() < (J.N(dt_173) * 24d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.piece, ref S[669]), N.position, ref S[670]), J.O(L5, ((Lib.Random() - 0.5d) * 2d), 1d, ((Lib.Random() - 0.5d) * 2d)), J.O(L6, 16767370d, 0.9d, 0.3d));
}
if ((J.N(J.Get(self, N.show, ref S[672])) <= 0d)) { _ = J.Set(J.Get(self, N.piece, ref S[674]), N.visible, ref S[675], false);
{ Arr t88 = J.Walk(J.Get(G_174, N.wisps, ref S[676])); for (int it88 = 0; it88 < t88.n; it88++) { string k_179 = J.S(t88.a[it88]);
{ if (J.T(J.Get(J.GetK(J.Get(G_174, N.wisps, ref S[677]), k_179), N.friend, ref S[678]))) { _ = J.Set(J.Get(J.GetK(J.Get(G_174, N.wisps, ref S[681]), k_179), N.obj, ref S[682]), N.visible, ref S[683], true);
}
} } }
_ = J.M(J.Get(G_174, N.ui, ref S[684]), N.objective, ref S[685], (J.T(J.Get(self, N.first, ref S[686])) ? "Take it home to Sable" : "Take it home to the lighthouse"), 10d);
_ = J.Set(self, N.first, ref S[687], false);
}
return default(Val);
}
_ = J.Set(J.Get(self, N.beam, ref S[694]), N.visible, ref S[695], (J.Eq(J.Get(G_174, N.level, ref S[689]), (Val)("home")) && ((J.N(J.M(self, N.waiting, ref S[691])) > 0d) || J.Eq(J.Get(J.Get(self, N.S, ref S[692]), N.lantern, ref S[693]), (Val)(1d)))));
if (J.Eq(J.Get(G_174, N.mode, ref S[696]), (Val)("title"))) { return default(Val);
}
Val q_177 = J.M(PIECES_20, N.find, ref S[697], J.F1((_57, x_180) => (J.T(out Val t92, (Val)(!J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[698]), N.got, ref S[699]), J.Get(x_180, N.id, ref S[700]))))) ? J.M(x_180, N.has, ref S[701], s_175) : t92)));
if ((J.T(q_177) && J.T(J.M(self, N.quiet, ref S[702])))) { if ((J.N(J.Set(self, N.quietT, ref S[706], J.Add(J.Get(self, N.quietT, ref S[705]), dt_173))) > 3d)) { _ = J.Set(self, N.quietT, ref S[707], 0d);
_ = J.M(self, N.gain, ref S[708], q_177);
}
} else { _ = J.Set(self, N.quietT, ref S[709], 0d);
}
_ = J.M(self, N.restStep, ref S[710], dt_173);
_ = J.M(self, N.passing, ref S[711], dt_173);
return default(Val);
}
public static Val hasPiece_22(Val s_43, Val q_44) => (J.T(out Val t93, J.M(q_44, N.has, ref S[712], s_43)) ? t93 : (Val)(!!J.T((J.NN(out Val t95, J.Get(s_43, N.road, ref S[713])) && J.NN(out Val t94, J.Get(t95, N.had, ref S[714])) ? J.GetK(t94, J.Get(q_44, N.id, ref S[715])) : default(Val)))));
public static double piecesOf_23(Val s_45) => Lib.Min(J.Len(PIECES_20), J.N(J.Add((Val)(J.Len(J.M(PIECES_20, N.filter, ref S[716], J.F1((_60, q_46) => hasPiece_22(s_45, q_46))))), (J.T(out Val t96, (J.NN(out Val t97, J.Get(s_45, N.road, ref S[717])) ? J.Get(t97, N.test, ref S[718]) : default(Val))) ? t96 : (Val)(0d)))));
public static string sunIcon_24(Val n_47, string size_48) { double N_50 = default(double);
string h_49 = "";
N_50 = J.Len(PIECES_20);
string at_51(double r_52, double k_53) { double a_54 = (((k_53 / N_50) * 6.28318d) - 1.5708d);
return string.Concat(J.S(J.M((Val)((12d + (Lib.Cos(a_54) * r_52))), N.toFixed, ref S[719], 2d)), " ", J.S(J.M((Val)((12d + (Lib.Sin(a_54) * r_52))), N.toFixed, ref S[720], 2d)));
}
{ double i_55 = 0d;
for (; (i_55 < (N_50 * 2d)); i_55++) { { _ = (h_49 += string.Concat((J.T(i_55) ? " L" : "<path d=\"M"), at_51(12d, (i_55 / 2d))));
} } }
_ = (h_49 += " z\" fill=\"rgba(18,16,34,.72)\"/>");
{ double i_56 = 0d;
for (; (i_56 < N_50); i_56++) { { _ = (h_49 += string.Concat(new string[] { "<path d=\"M", at_51(3.2d, (i_56 + 0.14d)), " L", at_51(11d, (i_56 + 0.09d)), " L", at_51(11.4d, (i_56 + 0.5d)), " L", at_51(11d, (i_56 + 0.91d)), " L", at_51(3.2d, (i_56 + 0.86d)), " z\" fill=\"", ((i_56 < J.N(n_47)) ? "#ffc94d" : "rgba(150,160,195,.4)"), "\"/>" }));
} } }
return string.Concat(new string[] { "<svg viewBox=\"0 0 24 24\" style=\"width:", size_48, ";height:", size_48, "\">", h_49, "</svg>" });
}
public static Val chunk_25(double r_57, Val p63_1) { Val seed_58 = J.Def(p63_1) ? p63_1 : (Val)(1d);
Val g_59 = (Val)new Three.IcosahedronGeometry(1d, 1d);
Val p_60 = J.Get(J.Get(g_59, N.attributes, ref S[721]), N.position, ref S[722]);
Val col_61 = Lib.New_Float32Array((J.N(J.Get(p_60, N.count, ref S[723])) * 3d));
Val a_62 = (Val)new Three.Color(16751146d);
Val b_63 = (Val)new Three.Color(16773304d);
Val c_64 = (Val)new Three.Color();
double rough_65(double x_69, double y_70, double z_71) => (0.72d + (0.42d * Math.Abs(((Lib.Sin(J.N(J.Add((Val)((x_69 * 3.1d)), seed_58))) * Lib.Cos(((y_70 * 2.7d) + (J.N(seed_58) * 2d)))) + (0.5d * Lib.Sin(((z_71 * 4.3d) + (J.N(seed_58) * 3d))))))));
{ double i_72 = 0d;
for (; (i_72 < J.N(J.Get(p_60, N.count, ref S[725]))); i_72++) { { double x_73 = J.N(J.M(p_60, N.getX, ref S[726], i_72));
double y_74 = J.N(J.M(p_60, N.getY, ref S[727], i_72));
double z_75 = J.N(J.M(p_60, N.getZ, ref S[728], i_72));
double k_76 = (rough_65(x_73, y_74, z_75) * r_57);
_ = J.M(p_60, N.setXYZ, ref S[729], i_72, (x_73 * k_76), ((y_74 * k_76) * 1.25d), (z_75 * k_76));
} } }
{ double i_77 = 0d;
for (; (i_77 < J.N(J.Get(p_60, N.count, ref S[731]))); _ = (i_77 += 3d)) { { double k_78 = Math.Abs(Lib.Sin(J.N(J.Add((Val)((i_77 * 12.9d)), seed_58))));
_ = J.M(J.M(c_64, N.copy, ref S[732], a_62), N.lerp, ref S[733], b_63, k_78);
{ double j_79 = 0d;
for (; (j_79 < 3d); j_79++) { { _ = J.SetK(col_61, ((i_77 + j_79) * 3d), J.Get(c_64, N.r, ref S[734]));
_ = J.SetK(col_61, (((i_77 + j_79) * 3d) + 1d), J.Get(c_64, N.g, ref S[735]));
_ = J.SetK(col_61, (((i_77 + j_79) * 3d) + 2d), J.Get(c_64, N.b, ref S[736]));
} } }
} } }
_ = J.M(g_59, N.setAttribute, ref S[737], "color", (Val)new Three.BufferAttribute(col_61, 3d));
Val m_66 = (Val)new Three.Mesh(g_59, (Val)new Three.MeshBasicMaterial(J.O(L14, true, false)));
_ = J.Set(J.Get(m_66, N.userData, ref S[739]), N.crisp, ref S[740], true);
Val o_67 = (Val)new Three.Group();
_ = J.M(o_67, N.add, ref S[741], m_66);
Val gl_68 = M_fx.glowSprite_24((Val)(16758858d), (r_57 * 7d), 0.7d);
_ = J.M(o_67, N.add, ref S[742], gl_68);
_ = J.Set(J.Get(o_67, N.userData, ref S[744]), N.global, ref S[745], true);
_ = J.Set(J.Get(o_67, N.userData, ref S[747]), N.rock, ref S[748], m_66);
_ = J.Set(J.Get(o_67, N.userData, ref S[750]), N.glow, ref S[751], gl_68);
return o_67;
}
}
}

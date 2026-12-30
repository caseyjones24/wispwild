// Written by unity/tools/translate from src/road.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_road {
static readonly Site[] S = new Site[848];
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
_ = J.Set(self, N.holding, ref S[188], false);
_ = J.M(J.Get(G_98, N.ui, ref S[189]), N.endCall, ref S[190]);
_ = J.Set(self, N.callT, ref S[191], 6d);
Val n_100 = J.M(self, N.count, ref S[192]);
_ = J.M(G_98, N.celebrate, ref S[193], "a piece of the sun", J.Get(q_97, N.name, ref S[194]), string.Concat(new string[] { sunIcon_24(n_100, "10vh"), "<br>", J.S(n_100), " of ", J.S(J.Len(PIECES_20)) }));
_ = J.Set(J.Get(G_98, N.celeb, ref S[196]), N.piece, ref S[197], true);
_ = J.Set(self, N.show, ref S[198], 4.2d);
_ = J.Set(J.Get(self, N.piece, ref S[200]), N.visible, ref S[201], true);
{ Arr t45 = J.Walk(J.Get(G_98, N.wisps, ref S[202])); for (int it45 = 0; it45 < t45.n; it45++) { string k_101 = J.S(t45.a[it45]);
{ if (J.T(J.Get(J.GetK(J.Get(G_98, N.wisps, ref S[203]), k_101), N.friend, ref S[204]))) { _ = J.Set(J.Get(J.GetK(J.Get(G_98, N.wisps, ref S[207]), k_101), N.obj, ref S[208]), N.visible, ref S[209], false);
}
} } }
_ = J.Set(self, N.first, ref S[210], J.Eq(n_100, (Val)(1d)));
_ = J.M(G_98, N.save, ref S[211]);
return default(Val);
}
public static Val Road_28_place(Val self, Val done_102) { Val G_103 = J.Get(self, N.G, ref S[212]);
Val pl_104 = J.Get(G_103, N.player, ref S[213]);
Val n_105 = J.M(self, N.waiting, ref S[214]);
if ((J.N(n_105) <= 0d)) { return default(Val);
}
_ = J.Set(self, N.placing, ref S[222], J.O(L3, 0d, n_105, done_102, !J.T(J.Get(J.Get(G_103, N.state, ref S[215]), N.lighthouse, ref S[216])), J.M(J.M(J.Get(pl_104, N.pos, ref S[217]), N.clone, ref S[218]), N.setY, ref S[219], (J.Yn(J.Get(pl_104, N.pos, ref S[220]), ref S[221]) + 2.6d)), 0d));
_ = J.Set(J.Get(self, N.piece, ref S[224]), N.visible, ref S[225], true);
_ = J.M(J.Get(G_103, N.ui, ref S[226]), N.showHud, ref S[227], false);
_ = J.M(J.Get(G_103, N.ui, ref S[228]), N.prompt, ref S[229], Val.Null);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = J.M(pl_104, N.oneShot, ref S[230], "Spellcast_Raise", 1.4d);
double f_106 = Lib.Atan2((J.Xn(J.Get(self, N.at, ref S[231]), ref S[232]) - J.Xn(J.Get(pl_104, N.pos, ref S[233]), ref S[234])), (J.Zn(J.Get(self, N.at, ref S[235]), ref S[236]) - J.Zn(J.Get(pl_104, N.pos, ref S[237]), ref S[238])));
_ = J.Set(pl_104, N.yaw, ref S[239], f_106);
return default(Val);
}
public static Val Road_28_placeStep(Val self, Val dt_107) { Val Q_108 = J.Get(self, N.placing, ref S[240]);
Val G_109 = J.Get(self, N.G, ref S[241]);
Val s_110 = J.Get(G_109, N.state, ref S[242]);
Val d_111 = (Val)new Three.Vector3(Lib.Sin((DOOR_27 + 0.35d)), 0d, Lib.Cos((DOOR_27 + 0.35d)));
Val pos_112 = J.M(J.M(J.Get(self, N.at, ref S[243]), N.clone, ref S[244]), N.addScaledVector, ref S[245], d_111, 23d);
_ = J.Set(pos_112, N.y, ref S[250], Lib.Max((J.Yn(J.Get(self, N.at, ref S[246]), ref S[247]) + 5d), (M_world.groundAt_144(J.Xn(pos_112, ref S[248]), J.Zn(pos_112, ref S[249]), 30d) + 2d)));
_ = J.Set(Q_108, N.t, ref S[252], J.Add(J.Get(Q_108, N.t, ref S[251]), dt_107));
_ = J.Set(G_109, N.camView, ref S[259], J.O(L4, pos_112, J.M(J.M(J.Get(self, N.at, ref S[253]), N.clone, ref S[254]), N.setY, ref S[255], ((J.Yn(J.Get(self, N.at, ref S[256]), ref S[257]) + 8.6d) + (Lib.Min(1d, (J.N(J.Get(Q_108, N.t, ref S[258])) / 2.4d)) * 2d))), 52d));
if (!J.T(J.Get(Q_108, N.lit, ref S[260]))) { double k_113 = Lib.Min(1d, (J.N(J.Get(Q_108, N.t, ref S[261])) / 2.3d));
double e_114 = ((k_113 * k_113) * (3d - (2d * k_113)));
double w_115 = ((1d - e_114) * 5d);
_ = J.M(J.Get(J.Get(self, N.piece, ref S[262]), N.position, ref S[263]), N.lerpVectors, ref S[264], J.Get(Q_108, N.a, ref S[265]), J.Get(self, N.top, ref S[266]), e_114);
_ = J.Set(J.Tmp(out Val t48, J.Get(J.Get(self, N.piece, ref S[267]), N.position, ref S[268])), N.x, ref S[270], (J.Xn(t48, ref S[269]) + ((Lib.Sin((k_113 * 9d)) * w_115) * 0.45d)));
_ = J.Set(J.Tmp(out Val t49, J.Get(J.Get(self, N.piece, ref S[271]), N.position, ref S[272])), N.z, ref S[274], (J.Zn(t49, ref S[273]) + (((Lib.Cos((k_113 * 9d)) * w_115) * 0.45d) - ((1d - e_114) * 2.2d))));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[275]), N.scale, ref S[276]), N.setScalar, ref S[277], 1.4d);
if ((Lib.Random() < (J.N(dt_107) * 50d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.piece, ref S[278]), N.position, ref S[279]), J.O(L5, 0d, 0.6d, 0d), J.O(L6, 16762976d, 1d, 0.4d));
}
if ((k_113 == 1d)) { _ = J.Set(Q_108, N.lit, ref S[280], 1d);
_ = J.Set(J.Get(self, N.piece, ref S[282]), N.visible, ref S[283], false);
_ = J.Set(J.Tmp(out Val t51, J.Get(self, N.S, ref S[284])), N.placed, ref S[287], J.Add(J.Get(t51, N.placed, ref S[285]), J.Get(Q_108, N.n, ref S[286])));
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_input.rumble_8(0.9d, 0.7d, 500d);
_ = J.M(G_109, N.shake, ref S[288], 0.4d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[289]), J.O(L7, 130d, 16767370d, 14d, 1.6d, 0.8d));
if (J.T(J.Get(Q_108, N.first, ref S[290]))) { _ = J.Set(s_110, N.lighthouse, ref S[291], true);
_ = J.Set(s_110, N.maxHp, ref S[293], (J.Gn(s_110, N.maxHp, ref S[292]) + 1d));
_ = J.Set(J.Get(G_109, N.player, ref S[296]), N.maxHp, ref S[297], J.Get(s_110, N.maxHp, ref S[295]));
_ = J.Set(J.Get(G_109, N.player, ref S[300]), N.hp, ref S[301], J.Get(s_110, N.maxHp, ref S[299]));
_ = J.M(G_109, N.lightUp, ref S[302]);
}
_ = J.Set(G_109, N.lhGrow, ref S[303], 0.55d);
_ = J.M(self, N.glow, ref S[304]);
_ = J.M(J.Get(G_109, N.ui, ref S[305]), N.banner, ref S[306], (J.T(J.Get(Q_108, N.first, ref S[307])) ? "the lighthouse is lit" : "one more in the lighthouse"), string.Concat(J.S(J.Add(J.Get(J.Get(self, N.S, ref S[308]), N.placed, ref S[309]), (J.T(out Val t54, J.Get(J.Get(self, N.S, ref S[310]), N.test, ref S[311])) ? t54 : (Val)(0d)))), " of ", J.S(J.Len(PIECES_20))), (J.T(J.Get(Q_108, N.first, ref S[312])) ? "You feel stronger: one more heart" : ""));
_ = J.M(G_109, N.save, ref S[313]);
}
}
if ((J.N(J.Get(Q_108, N.t, ref S[315])) > 5.4d)) { _ = J.Set(self, N.placing, ref S[316], Val.Null);
_ = J.Set(G_109, N.camView, ref S[317], Val.Null);
_ = J.M(J.Get(G_109, N.ui, ref S[318]), N.showHud, ref S[319], true);
_ = J.M(G_109, N.snapCamera, ref S[320]);
if (J.T(J.Get(Q_108, N.done, ref S[321]))) { _ = J.M(Q_108, N.done, ref S[322]);
}
}
return default(Val);
}
public static Val Road_28_glow(Val self) { Val g_116 = J.Get(J.Get(self, N.G, ref S[323]), N.lampGlow, ref S[324]);
if (J.T(g_116)) { _ = J.M(J.Get(g_116, N.scale, ref S[325]), N.setScalar, ref S[326], (13d + (J.N(J.Get(J.Get(self, N.S, ref S[327]), N.placed, ref S[328])) * 1.4d)));
}
return default(Val);
}
public static Val Road_28_get_reach(Val self) { return (Val)((30d + (Lib.Max(1d, J.N(J.Get(J.Get(self, N.S, ref S[329]), N.placed, ref S[330]))) * 4d)));
}
public static Val Road_28_post(Val self, Val id_117, Val p_118, Val iron_119) { _ = J.Set(p_118, N.y, ref S[333], M_world.groundAt_144(J.Xn(p_118, ref S[331]), J.Zn(p_118, ref S[332]), 90d));
Val s_120 = J.New((Val)M_beasts.Sculpt_13);
double D_121 = 3948362d;
_ = J.M(s_120, N.add, ref S[334], M_beasts.tube_10(J.A(J.A(0d, (-0.4d), 0d), J.A(0d, 2.9d, 0d), J.A(0.12d, 3.35d, 0d), J.A(0.5d, 3.5d, 0d), J.A(0.85d, 3.3d, 0d)), J.A(0.09d, 0.075d, 0.06d, 0.05d, 0.045d), 8d, 22d, default(Val)), D_121);
_ = J.M(s_120, N.add, ref S[335], M_beasts.lathe_11(J.A(J.A(0.3d, (-0.2d)), J.A(0.26d, 0.12d), J.A(0.13d, 0.3d), J.A(0.09d, 0.5d)), Val.Null, 14d), 4869464d);
_ = J.M(s_120, N.add, ref S[336], M_beasts.lathe_11(J.A(J.A(0.02d, 0.34d), J.A(0.1d, 0.26d), J.A(0.3d, 0.1d), J.A(0.3d, 0.06d), J.A(0.2d, 0.05d)), Val.Null, 8d), D_121, J.A(0.85d, 2.92d, 0d));
_ = J.M(s_120, N.add, ref S[337], M_beasts.lathe_11(J.A(J.A(0.2d, (-0.5d)), J.A(0.24d, (-0.46d)), J.A(0.22d, (-0.4d)), J.A(0.02d, (-0.4d))), Val.Null, 8d), D_121, J.A(0.85d, 2.92d, 0d));
{ double i_126 = 0d;
for (; (i_126 < 4d); i_126++) { { double a_127 = ((i_126 * 1.5708d) + 0.785d);
_ = J.M(s_120, N.add, ref S[338], M_beasts.tube_10(J.A(J.A((0.85d + (Lib.Cos(a_127) * 0.2d)), 2.5d, (Lib.Sin(a_127) * 0.2d)), J.A((0.85d + (Lib.Cos(a_127) * 0.25d)), 3d, (Lib.Sin(a_127) * 0.25d))), J.A(0.02d, 0.02d), 5d, 0d, default(Val)), D_121);
} } }
Val g_122 = (Val)new Three.Group();
_ = J.M(s_120, N.mesh, ref S[339], iron_119, g_122);
Val lamp_123 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.15d, 12d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L8, 16773312d)));
_ = J.Set(J.Get(lamp_123, N.scale, ref S[341]), N.y, ref S[342], 1.35d);
_ = J.M(J.Get(lamp_123, N.position, ref S[343]), N.set, ref S[344], 0.85d, 2.72d, 0d);
_ = J.M(g_122, N.add, ref S[345], lamp_123);
Val gl_124 = M_fx.glowSprite_24((Val)(16761962d), 3.4d, 0.7d);
_ = J.M(J.Get(gl_124, N.position, ref S[346]), N.copy, ref S[347], J.Get(lamp_123, N.position, ref S[348]));
_ = J.M(g_122, N.add, ref S[349], gl_124);
_ = J.M(J.Get(g_122, N.position, ref S[350]), N.copy, ref S[351], p_118);
_ = J.Set(J.Get(g_122, N.userData, ref S[353]), N.level, ref S[354], id_117);
_ = J.M(J.Get(J.Get(self, N.G, ref S[355]), N.scene, ref S[356]), N.add, ref S[357], g_122);
_ = J.M(M_world.colliders_154, N.push, ref S[358], J.O(L9, J.X(p_118, ref S[359]), J.Z(p_118, ref S[360]), 0.35d, (J.Yn(p_118, ref S[361]) + 3d)));
Val L_125 = J.O(L10, p_118, id_117, true, 9d, gl_124, 0d, J.F0((self30) => { return default(Val);
}), J.F0((self31) => { return default(Val);
}), J.O(L11, false));
_ = J.M(J.Get(J.Get(self, N.G, ref S[362]), N.allLamps, ref S[363]), N.push, ref S[364], L_125);
return L_125;
}
public static Val Road_28_spawnAt(Val self, Val id_128) { Val L_129 = J.GetK(J.Get(self, N.lamps, ref S[365]), id_128);
return ((J.T(L_129) && J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[366]), N.rest, ref S[367]), id_128))) ? J.M(J.M(J.Get(L_129, N.pos, ref S[368]), N.clone, ref S[369]), N.add, ref S[370], (Val)new Three.Vector3(0.6d, 0d, 2.2d)) : Val.Null);
}
public static Val Road_28_restStep(Val self, Val dt_130) { Val G_131 = J.Get(self, N.G, ref S[371]);
Val pl_132 = J.Get(G_131, N.player, ref S[372]);
Val L_133 = J.GetK(J.Get(self, N.lamps, ref S[373]), J.Get(G_131, N.level, ref S[374]));
if (!J.T(L_133)) { return default(Val);
}
_ = J.M(J.Get(J.Get(L_133, N.gl, ref S[375]), N.scale, ref S[376]), N.setScalar, ref S[377], (3.4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[378])) * 7d)) * 0.12d)));
if ((((Lib.Hypot((J.Xn(J.Get(pl_132, N.pos, ref S[387]), ref S[388]) - J.Xn(J.Get(L_133, N.pos, ref S[389]), ref S[390])), (J.Zn(J.Get(pl_132, N.pos, ref S[391]), ref S[392]) - J.Zn(J.Get(L_133, N.pos, ref S[393]), ref S[394]))) > 3.6d) || (Math.Abs((J.Yn(J.Get(pl_132, N.pos, ref S[399]), ref S[400]) - J.Yn(J.Get(L_133, N.pos, ref S[401]), ref S[402]))) > 3d)) || !J.T(J.Get(pl_132, N.grounded, ref S[403])))) { _ = J.Set(L_133, N.heal, ref S[404], 0d);
return default(Val);
}
if (!J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[405]), N.rest, ref S[406]), J.Get(L_133, N.isle, ref S[407])))) { _ = J.SetK(J.Get(J.Get(self, N.S, ref S[411]), N.rest, ref S[412]), J.Get(L_133, N.isle, ref S[410]), 1d);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = J.M(G_131, N.hintOnce, ref S[413], "lamp", "Rest by a lamp to get your hearts back. If you faint, you'll wake up here.", 8d);
_ = J.M(G_131, N.save, ref S[414]);
}
if (((J.Gn(pl_132, N.hp, ref S[417]) < J.Gn(pl_132, N.maxHp, ref S[418])) && (J.N(J.Set(L_133, N.heal, ref S[422], J.Add(J.Get(L_133, N.heal, ref S[421]), dt_130))) > 1.3d))) { _ = J.Set(L_133, N.heal, ref S[423], 0d);
_ = J.Set(pl_132, N.hp, ref S[425], (J.Gn(pl_132, N.hp, ref S[424]) + 1d));
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(pl_132, N.pos, ref S[426]), N.clone, ref S[427]), N.setY, ref S[428], (J.Yn(J.Get(pl_132, N.pos, ref S[429]), ref S[430]) + 1d)), J.O(L12, 14d, 16767370d, 2d, 0.9d, 0.3d, 2d));
}
return default(Val);
}
public static Val Road_28_lantern(Val self, Val iron_134) { Val s_135 = J.New((Val)M_beasts.Sculpt_13);
double D_136 = 9082024d;
Val g_137 = (Val)new Three.Group();
_ = J.M(s_135, N.add, ref S[431], M_beasts.tube_10(J.A(J.A(0d, 0.5d, (-1d)), J.A(0d, 0.55d, (-0.1d)), J.A(0d, 0.4d, 0d)), J.A(0.05d, 0.05d, 0.03d), 7d, 0d, default(Val)), 3948362d);
_ = J.M(s_135, N.add, ref S[432], M_beasts.lathe_11(J.A(J.A(0.02d, 0.42d), J.A(0.09d, 0.34d), J.A(0.27d, 0.16d), J.A(0.27d, 0.12d), J.A(0.18d, 0.1d)), Val.Null, 8d), D_136);
_ = J.M(s_135, N.add, ref S[433], M_beasts.lathe_11(J.A(J.A(0.18d, (-0.42d)), J.A(0.22d, (-0.38d)), J.A(0.2d, (-0.32d)), J.A(0.02d, (-0.32d))), Val.Null, 8d), D_136);
{ double i_140 = 0d;
for (; (i_140 < 4d); i_140++) { { double a_141 = ((i_140 * 1.5708d) + 0.785d);
_ = J.M(s_135, N.add, ref S[434], M_beasts.tube_10(J.A(J.A((Lib.Cos(a_141) * 0.19d), (-0.4d), (Lib.Sin(a_141) * 0.19d)), J.A((Lib.Cos(a_141) * 0.23d), 0.13d, (Lib.Sin(a_141) * 0.23d))), J.A(0.018d, 0.018d), 5d, 0d, default(Val)), D_136);
} } }
_ = J.M(s_135, N.mesh, ref S[435], iron_134, g_137);
Val l_138 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.13d, 12d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L8, 15266559d)));
_ = J.Set(J.Get(l_138, N.scale, ref S[437]), N.y, ref S[438], 1.4d);
_ = J.Set(J.Get(l_138, N.position, ref S[440]), N.y, ref S[441], (-0.12d));
_ = J.M(g_137, N.add, ref S[442], l_138);
Val gl_139 = M_fx.glowSprite_24((Val)(13624063d), 2.6d, 0.6d);
_ = J.Set(J.Get(gl_139, N.position, ref S[444]), N.y, ref S[445], (-0.12d));
_ = J.M(g_137, N.add, ref S[446], gl_139);
_ = J.M(J.M(J.Get(g_137, N.position, ref S[447]), N.copy, ref S[448], J.Get(self, N.at, ref S[449])), N.add, ref S[450], (Val)new Three.Vector3((Lib.Sin(DOOR_27) * 3.9d), 3.7d, (Lib.Cos(DOOR_27) * 3.9d)));
_ = J.Set(J.Get(g_137, N.rotation, ref S[452]), N.y, ref S[453], DOOR_27);
_ = J.Set(J.Get(g_137, N.userData, ref S[455]), N.level, ref S[456], "home");
_ = J.M(J.Get(J.Get(self, N.G, ref S[457]), N.scene, ref S[458]), N.add, ref S[459], g_137);
return g_137;
}
public static Val Road_28_where(Val self) { string at_142 = (J.T((J.NN(out Val t63, J.Get(J.Get(J.Get(self, N.G, ref S[460]), N.state, ref S[461]), N.wick, ref S[462])) ? J.Get(t63, N.night, ref S[463]) : default(Val))) ? "wick" : "main");
if (J.Eq((Val)(at_142), J.Get(self, N.larkAt, ref S[464]))) { return default(Val);
}
_ = J.Set(self, N.larkAt, ref S[465], at_142);
{ Arr t64 = J.Walk(J.Get(self, N.lark, ref S[466])); for (int it64 = 0; it64 < t64.n; it64++) { string id_143 = J.S(t64.a[it64]);
{ Val k_144 = J.GetK(J.Get(self, N.lark, ref S[467]), id_143);
bool on_145 = (id_143 == at_142);
double i_146 = J.N(J.M(M_world.colliders_154, N.indexOf, ref S[468], J.Get(k_144, N.col, ref S[469])));
_ = J.Set(J.Get(k_144, N.model, ref S[471]), N.visible, ref S[472], on_145);
_ = J.Set(J.Get(J.Get(k_144, N.flame, ref S[475]), N.g, ref S[476]), N.visible, ref S[477], on_145);
if ((on_145 && (i_146 < 0d))) { _ = J.M(M_world.colliders_154, N.push, ref S[478], J.Get(k_144, N.col, ref S[479]));
}
if ((!on_145 && (i_146 >= 0d))) { _ = J.M(M_world.colliders_154, N.splice, ref S[480], i_146, 1d);
}
} } }
return default(Val);
}
public static Val Road_28_larkPos(Val self) { return J.Get(J.GetK(J.Get(self, N.lark, ref S[481]), J.Get(self, N.larkAt, ref S[482])), N.pos, ref S[483]);
}
public static Val Road_28_talk(Val self) { Val G_147 = default(Val);
Val S_148 = default(Val);
G_147 = J.Get(self, N.G, ref S[484]);
S_148 = J.Get(self, N.S, ref S[485]);
Val D_149 = J.Get(S_148, N.said, ref S[486]);
Val say_150(Val list_153, Val done_154) => J.M(J.Get(G_147, N.story, ref S[487]), N.scene, ref S[488], list_153, done_154);
Val n_151 = J.Set(D_149, N.lark, ref S[490], J.Add((J.T(out Val t67, J.Get(D_149, N.lark, ref S[489])) ? t67 : (Val)(0d)), (Val)(1d)));
if ((J.Eq(J.Get(self, N.larkAt, ref S[491]), (Val)("wick")) && !J.T(J.Get(S_148, N.lantern, ref S[492])))) { return say_150(J.A(J.A("lark", "There you are. You held off the whole dark with one bonfire. I'd have paid to see that."), J.A("ember", "We're keeping the pieces in the lighthouse! All of them!"), J.A("lark", "Are you? Then you'll want a good lantern up there. I've got a spare.", "It's an old one, but it's never gone out on me.")), J.F0((_39) => { _ = J.Set(S_148, N.lantern, ref S[493], 1d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = J.M(J.Get(G_147, N.ui, ref S[494]), N.objective, ref S[495], "Hang Lark's lantern in the lighthouse at home", 9d);
_ = J.M(G_147, N.save, ref S[496]);
return default(Val);
}));
}
if (J.Eq(n_151, (Val)(1d))) { return say_150(J.A(J.A("lark", "You're new. I know everybody on this road.", "I'm Lark. I do the lamps. Somebody has to.", "Sit by one when you're tired. It'll put you right.", "How are you, though?"), J.A("ember", "We're great!"), J.A("lark", "I was asking your friend.")), default(Val));
}
if (J.Eq(n_151, (Val)(2d))) { return say_150(J.A(J.A("ember", "What happened to your hand?"), J.A("lark", "This? Old burn. I'm terrible with stoves.")), default(Val));
}
Val more_152 = (J.Eq(J.Get(self, N.larkAt, ref S[497]), (Val)("wick")) ? J.A("Agnes tried to give me a pie. I said I'd just eaten.", "I'll be a few lamps ahead of you, most likely. I walk faster than I look.", "How's Bram? Did he ever turn around?") : J.A("This one was out for a year before anybody told me. Imagine that. A whole year, and everybody just walked past it in the dark.", "If you see a lamp that's lit, that was me. If you see one that isn't, I'm getting to it.", "You've got straw in your hair. No, other side."));
_ = J.M(J.Get(G_147, N.ui, ref S[498]), N.say, ref S[499], "Lark, the lamplighter", J.A(J.At(more_152, (J.N(n_151) % 3d))));
return default(Val);
}
public static Val Road_28_passing(Val self, Val dt_155) { Val G_156 = default(Val);
Val D_158 = default(Val);
Val p_159 = default(Val);
G_156 = J.Get(self, N.G, ref S[500]);
Val s_157 = J.Get(G_156, N.state, ref S[501]);
D_158 = J.Get(J.Get(self, N.S, ref S[502]), N.said, ref S[503]);
p_159 = J.Get(J.Get(G_156, N.player, ref S[504]), N.pos, ref S[505]);
Val lv_160 = J.Get(G_156, N.level, ref S[506]);
if (((((((((!J.T(J.M(J.Get(s_157, N.wisps, ref S[507]), N.includes, ref S[508], "ember")) || J.T(J.Get(G_156, N.cut, ref S[509]))) || J.T(J.Get(G_156, N.celeb, ref S[510]))) || J.T(J.Get(G_156, N.camView, ref S[511]))) || J.T(J.M(J.Get(G_156, N.ui, ref S[512]), N.dialogueActive, ref S[513]))) || J.T(J.Get(self, N.placing, ref S[514]))) || J.T(J.Get(J.Get(G_156, N.lands, ref S[515]), N.boss, ref S[516]))) || J.T(J.M(J.Get(G_156, N.ui, ref S[517]), N.calling, ref S[518]))) || (J.Set(self, N.callT, ref S[522], (J.N(J.Get(self, N.callT, ref S[521])) - J.N(dt_155))) > 0d))) { return default(Val);
}
_ = J.Set(self, N.callT, ref S[523], 0.5d);
bool e_161(string k_167, Val on_168, string text_169, string who_170) { if ((J.T(J.GetK(D_158, k_167)) || !J.T(on_168))) { return false;
}
_ = J.SetK(D_158, k_167, 1d);
_ = J.Set(self, N.callT, ref S[524], 7d);
_ = J.M(J.Get(G_156, N.ui, ref S[525]), N.call, ref S[526], who_170, text_169);
_ = M_audio.sfx_20((Val)("talk"), 1d);
_ = J.M(G_156, N.save, ref S[527]);
return true;
}
Val near_162(Val q_171, double r_172) => (J.T(out Val t68, q_171) ? (Val)((Lib.Hypot((J.Xn(q_171, ref S[532]) - J.Xn(p_159, ref S[533])), (J.Zn(q_171, ref S[534]) - J.Zn(p_159, ref S[535]))) < r_172)) : t68);
if (J.Eq(lv_160, (Val)("home"))) { return (Val)((e_161("door", (J.T(out Val t70, (Val)((J.N(J.M(self, N.waiting, ref S[537])) > 0d))) ? J.Get(s_157, N.lighthouse, ref S[538]) : t70), "Hurry up, let's get it inside! It's heavy! Not for me, I'm not carrying it.", "Ember") || e_161("bigger", (Val)(J.Eq(J.Get(J.Get(self, N.S, ref S[539]), N.placed, ref S[540]), (Val)(2d))), "The sun looks a little fatter. Does it look fatter to you?", "Ember")));
}
if (J.Eq(lv_160, (Val)("main"))) { return (Val)((((e_161("lark0", (J.T(out Val t72, (Val)((J.Eq(J.Get(self, N.larkAt, ref S[541]), (Val)("main")) && !J.T(J.Get(D_158, N.lark, ref S[542]))))) ? near_162(J.M(self, N.larkPos, ref S[543]), 9d) : t72), "Watch your step. I haven't got to that one yet.", "Somebody with a lamp") || e_161("up", (Val)(((!J.T(J.Get(s_157, N.heart, ref S[544])) && (J.N(J.Get(J.Get(G_156, N.player, ref S[547]), N.lift, ref S[548])) > 7d)) && !J.T(J.Get(J.Get(G_156, N.player, ref S[549]), N.grounded, ref S[550])))), "We're flying! Is this flying? I think this is flying!", "Ember")) || e_161("see", (J.T(out Val t75, (Val)((!J.T(J.Get(s_157, N.heart, ref S[551])) && (J.Yn(p_159, ref S[555]) > (J.N(J.Get(J.Get(G_156, N.hot, ref S[556]), N.top, ref S[557])) - 26d))))) ? near_162(J.Get(J.Get(G_156, N.hot, ref S[558]), N.T, ref S[559]), 40d) : t75), "There's somebody up there. They're just sitting there.", "Ember")) || e_161("grass", (Val)(((!!J.T(J.Get(s_157, N.heart, ref S[560])) && J.Eq(J.Get(J.Get(G_156, N.hot, ref S[561]), N.stage, ref S[562]), (Val)(3d))) && J.Eq(J.Get(J.Get(J.Get(G_156, N.showpiece, ref S[563]), N.main, ref S[564]), N.busy, ref S[565]), (Val)(false)))), "Is grass always green? Nobody told me it was green!", "Ember")));
}
if (J.Eq(lv_160, (Val)("wick"))) { return (Val)((((e_161("here", (Val)(!J.T(J.Get(J.Get(s_157, N.wick, ref S[566]), N.open, ref S[567]))), "There's a piece here somewhere. Somebody has to know where. Is anybody home?", "Ember") || e_161("hide", (J.T(out Val t79, (Val)(!J.T(J.Get(J.Get(s_157, N.wick, ref S[568]), N.open, ref S[569])))) ? J.M(Lib.Object_keys(J.Get(J.Get(J.Get(G_156, N.lands, ref S[570]), N.wick, ref S[571]), N.said, ref S[572])), N.some, ref S[573], J.F1((_43, q_173) => J.M(q_173, N.startsWith, ref S[574], "no"))) : t79), "I just saw a curtain move. There are people in there!", "Ember")) || e_161("toast", (Val)((!!J.T(J.Get(J.Get(s_157, N.wick, ref S[575]), N.open, ref S[576])) && !J.T(J.Get(J.Get(s_157, N.wick, ref S[577]), N.night, ref S[578])))), "I like it here. It smells like toast.", "Ember")) || e_161("lark1", (J.T(out Val t81, (Val)((J.Eq(J.Get(self, N.larkAt, ref S[579]), (Val)("wick")) && !J.T(J.Get(J.Get(self, N.S, ref S[580]), N.lantern, ref S[581]))))) ? near_162(J.M(self, N.larkPos, ref S[582]), 30d) : t81), "Hey, it's Lark!", "Ember")));
}
if (J.Eq(lv_160, (Val)("mist"))) { return (Val)(((e_161("lake", (Val)(!J.T(J.Get(s_157, N.heart2, ref S[583]))), "This was a lake? Where did it all go?", "Ember") || e_161("tide", (J.T(out Val t84, (Val)(!J.T(J.Get(s_157, N.heart2, ref S[584])))) ? J.M(J.Get(s_157, N.wisps, ref S[585]), N.includes, ref S[586], "tide") : t84), "It says it's only a drip. The rest of it is stuck up there, behind our piece!", "Ember")) || e_161("cork", (Val)(((!J.T(J.Get(s_157, N.heart2, ref S[587])) && J.Eq(J.Get(J.Get(G_156, N.surf, ref S[588]), N.stage, ref S[589]), (Val)(0d))) && (J.N(J.M(p_159, N.distanceTo, ref S[593], J.Get(J.Get(G_156, N.surf, ref S[594]), N.cis, ref S[595]))) < 26d))), "I can see it! It's jammed in the spring like a cork!", "Ember")));
}
if (J.Eq(lv_160, (Val)("gale"))) { return (Val)((((e_161("bell", (Val)(!J.T(J.Get(s_157, N.heart4, ref S[596]))), "What's a bell? Is it a loud thing? I hope it's a loud thing.", "Ember") || e_161("peal", (Val)((!J.T(J.Get(s_157, N.heart4, ref S[597])) && (J.Len(J.Get(J.Get(G_156, N.peal, ref S[598]), N.chain, ref S[599])) == 5d))), "Don't touch the ground! Don't touch the ground!", "Ember")) || e_161("answer", (Val)((((!!J.T(J.Get(s_157, N.heart4, ref S[600])) && J.Eq(J.Get(J.Get(G_156, N.peal, ref S[601]), N.stage, ref S[602]), (Val)(3d))) && !J.T(J.Get(J.Get(J.Get(G_156, N.showpiece, ref S[603]), N.gale, ref S[604]), N.busy, ref S[605]))) && !!J.T(J.Get(J.Get(J.Get(self, N.S, ref S[606]), N.got, ref S[607]), N.gale, ref S[608])))), "Hello? Is anybody there?", "Somebody, a long way off")) || e_161("answer2", (Val)(!!J.T(J.Get(D_158, N.answer, ref S[609]))), "Somebody answered! It came from the hills, out west!", "Ember")));
}
Val kd_163 = J.Get(J.Get(J.Get(G_156, N.kin, ref S[610]), N.a, ref S[611]), N.dusk, ref S[612]);
Val R_164 = (J.T(out Val t89, J.Get(s_157, N.reed, ref S[613])) ? t89 : (Val)J.O0());
Val W_165 = (J.T(out Val t90, J.Get(s_157, N.down, ref S[614])) ? t90 : (Val)J.O0());
Val H_166 = (J.T(out Val t91, J.Get(s_157, N.holl, ref S[615])) ? t91 : (Val)J.O0());
if (J.Eq(lv_160, (Val)("dusk"))) { return (Val)(((e_161("dark", (Val)(!J.T(J.Get(s_157, N.heart5, ref S[616]))), "It's really dark here. I'm not scared. Are you scared?", "Ember") || e_161("race", (J.T(out Val t93, (J.T(out Val t94, (Val)(!J.T(J.Get(s_157, N.heart5, ref S[617])))) ? (J.NN(out Val t95, kd_163) ? J.Get(t95, N.run, ref S[618]) : default(Val)) : t94)) ? (Val)((J.Len(J.Get(kd_163, N.bag, ref S[620])) > 1d)) : t93), "Moss is taking all our lights! Go bump into Moss!", "Ember")) || e_161("one", J.Get(J.Get(G_156, N.glim, ref S[621]), N.one, ref S[622]), "They're one piece again! It was one piece the whole time!", "Ember")));
}
if (J.Eq(lv_160, (Val)("reed"))) { return (Val)(((e_161("sea", (Val)(!J.T(J.Get(R_164, N.open, ref S[623]))), "That's a lot of water. I think that's too much water.", "Ember") || e_161("goat", (J.T(out Val t97, (Val)(!J.T(J.Get(R_164, N.open, ref S[624])))) ? J.M(J.Get(J.Get(J.Get(G_156, N.lands, ref S[625]), N.reed, ref S[626]), N.chain, ref S[627]), N.some, ref S[628], J.F1((_44, q_174) => (Val)(J.Eq(J.Get(q_174, N.i, ref S[629]), (Val)(3d))))) : t97), "There's a goat on that one! Hi, goat!", "Ember")) || e_161("lamp", (Val)(((!!J.T(J.Get(R_164, N.open, ref S[630])) && !J.T(J.Get(R_164, N.eel, ref S[631]))) && !J.T(J.Get(J.Get(J.Get(J.Get(G_156, N.lands, ref S[632]), N.reed, ref S[633]), N.far, ref S[634]), N.lit, ref S[635])))), "Our piece is in that lamp! I can see it from here!", "Ember")));
}
if (J.Eq(lv_160, (Val)("down"))) { return (Val)(((e_161("hill", (Val)(!J.T(J.Get(W_165, N.hare, ref S[636]))), "That hill's breathing. Do hills breathe?", "Ember") || e_161("voice", (Val)((!!J.T(J.Get(W_165, N.hare, ref S[637])) && !J.T(J.Get(W_165, N.open, ref S[638])))), "It's only a voice! Where's the rest of her?", "Ember")) || e_161("feet", (Val)((!!J.T(J.Get(W_165, N.open, ref S[639])) && !J.T(J.Get(W_165, N.mole, ref S[640])))), "It's using our piece as a foot warmer? That's so rude!", "Ember")));
}
if (J.Eq(lv_160, (Val)("holl"))) { return (Val)(((e_161("fog", (Val)(!J.T(J.Get(H_166, N.lit, ref S[641]))), "I don't like that fog. Can we stay up high?", "Ember") || e_161("knees", (J.T(out Val t103, (Val)((!!J.T(J.Get(H_166, N.lit, ref S[642])) && !J.T(J.Get(H_166, N.land, ref S[643]))))) ? J.M(J.Get(J.Get(J.Get(G_156, N.lands, ref S[644]), N.holl, ref S[645]), N.houses, ref S[646]), N.some, ref S[647], J.F1((_45, h_175) => J.Get(h_175, N.on, ref S[648]))) : t103), "We're wearing a house!", "Ember")) || e_161("well", (Val)((!!J.T(J.Get(H_166, N.land, ref S[649])) && !J.T(J.Get(H_166, N.open, ref S[650])))), "Look, down by the well! There's somebody sitting there!", "Ember")));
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
public static Val Road_28_interact(Val self, Val p_176) { Val G_177 = default(Val);
G_177 = J.Get(self, N.G, ref S[651]);
if ((J.Eq(J.Get(self, N.larkAt, ref S[652]), J.Get(G_177, N.level, ref S[653])) && (J.N(J.M(p_176, N.distanceTo, ref S[656], J.M(self, N.larkPos, ref S[657]))) < 3.4d))) { return J.O(L13, "<span class=\"btn x\">X</span> Talk to Lark", J.F0((_53) => J.M(self, N.talk, ref S[658])));
}
if ((!J.Eq(J.Get(G_177, N.level, ref S[659]), (Val)("home")) || (Lib.Hypot((J.Xn(p_176, ref S[666]) - J.Xn(J.Get(self, N.door, ref S[667]), ref S[668])), (J.Zn(p_176, ref S[669]) - J.Zn(J.Get(self, N.door, ref S[670]), ref S[671]))) > 2.6d))) { return Val.Null;
}
if ((J.N(J.M(self, N.waiting, ref S[673])) > 0d)) { return J.O(L13, string.Concat("<span class=\"btn x\">X</span> Put ", ((J.N(J.M(self, N.waiting, ref S[675])) > 1d) ? "the pieces" : "the piece"), " in the lighthouse"), J.F0((_54) => J.M(self, N.place, ref S[676], J.F0((_55) => J.M(self, N.after, ref S[677])))));
}
if (J.Eq(J.Get(J.Get(self, N.S, ref S[678]), N.lantern, ref S[679]), (Val)(1d))) { return J.O(L13, "<span class=\"btn x\">X</span> Hang up Lark's lantern", J.F0((_56) => { _ = J.Set(J.Get(self, N.S, ref S[681]), N.lantern, ref S[682], 2d);
_ = J.Set(J.Get(self, N.spare, ref S[684]), N.visible, ref S[685], true);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.Get(J.Get(self, N.spare, ref S[686]), N.position, ref S[687]), J.O(L7, 40d, 14674687d, 4d, 1d, 0.4d));
_ = J.M(G_177, N.save, ref S[688]);
_ = J.M(J.Get(G_177, N.ui, ref S[689]), N.call, ref S[690], "Sable", "That's a nice one. It looks right up there.", 5d);
return default(Val);
}));
}
return Val.Null;
}
public static Val Road_28_after(Val self) { Val q_178 = J.M(J.Get(J.Get(self, N.G, ref S[691]), N.atlas, ref S[692]), N.next, ref S[693]);
if (J.T(q_178)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[694]), N.ui, ref S[695]), N.objective, ref S[696], J.Get(q_178, N.t, ref S[697]), 12d);
}
return default(Val);
}
public static Val Road_28_update(Val self, Val dt_179) { Val s_181 = default(Val);
_ = J.Set(self, N.t, ref S[699], J.Add(J.Get(self, N.t, ref S[698]), dt_179));
Val G_180 = J.Get(self, N.G, ref S[700]);
s_181 = J.Get(G_180, N.state, ref S[701]);
Val p_182 = J.Get(J.Get(G_180, N.player, ref S[702]), N.pos, ref S[703]);
_ = J.M(self, N.where, ref S[704]);
_ = J.M(J.GetK(J.Get(self, N.lark, ref S[705]), J.Get(self, N.larkAt, ref S[706])), N.update, ref S[707], dt_179, G_180);
if (J.T(J.Get(self, N.placing, ref S[708]))) { _ = J.Set(J.Tmp(out Val t108, J.Get(J.Get(J.Get(J.Get(self, N.piece, ref S[709]), N.userData, ref S[710]), N.rock, ref S[711]), N.rotation, ref S[712])), N.y, ref S[714], (J.Yn(t108, ref S[713]) + (J.N(dt_179) * 2.4d)));
_ = J.M(self, N.placeStep, ref S[715], dt_179);
return default(Val);
}
if ((J.N(J.Get(self, N.show, ref S[717])) > 0d)) { _ = J.Set(self, N.show, ref S[719], (J.N(J.Get(self, N.show, ref S[718])) - J.N(dt_179)));
double k_184 = Lib.Min(1d, ((4.2d - J.N(J.Get(self, N.show, ref S[720]))) * 2d));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[721]), N.position, ref S[722]), N.set, ref S[723], J.X(p_182, ref S[724]), (((J.Yn(p_182, ref S[725]) + 2.2d) + (k_184 * 0.75d)) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[726])) * 2d)) * 0.06d)), J.Z(p_182, ref S[727]));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[728]), N.scale, ref S[729]), N.setScalar, ref S[730], (k_184 * 1.15d));
_ = J.Set(J.Tmp(out Val t109, J.Get(J.Get(J.Get(J.Get(self, N.piece, ref S[731]), N.userData, ref S[732]), N.rock, ref S[733]), N.rotation, ref S[734])), N.y, ref S[736], (J.Yn(t109, ref S[735]) + (J.N(dt_179) * 1.5d)));
if ((Lib.Random() < (J.N(dt_179) * 24d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.piece, ref S[737]), N.position, ref S[738]), J.O(L5, ((Lib.Random() - 0.5d) * 2d), 1d, ((Lib.Random() - 0.5d) * 2d)), J.O(L6, 16767370d, 0.9d, 0.3d));
}
if ((J.N(J.Get(self, N.show, ref S[740])) <= 0d)) { _ = J.Set(J.Get(self, N.piece, ref S[742]), N.visible, ref S[743], false);
{ Arr t111 = J.Walk(J.Get(G_180, N.wisps, ref S[744])); for (int it111 = 0; it111 < t111.n; it111++) { string k_185 = J.S(t111.a[it111]);
{ if (J.T(J.Get(J.GetK(J.Get(G_180, N.wisps, ref S[745]), k_185), N.friend, ref S[746]))) { _ = J.Set(J.Get(J.GetK(J.Get(G_180, N.wisps, ref S[749]), k_185), N.obj, ref S[750]), N.visible, ref S[751], true);
}
} } }
_ = J.M(J.Get(G_180, N.ui, ref S[752]), N.objective, ref S[753], (J.T(J.Get(self, N.first, ref S[754])) ? "Take it home to Sable" : "Take it home to the lighthouse"), 10d);
_ = J.Set(self, N.first, ref S[755], false);
}
return default(Val);
}
if ((J.T(J.Get(self, N.holding, ref S[756])) && !J.Eq(J.Get(G_180, N.mode, ref S[757]), (Val)("title")))) { Val pv_186 = J.Get(J.Get(G_180, N.player, ref S[758]), N.vel, ref S[759]);
_ = J.Set(J.Get(self, N.piece, ref S[761]), N.visible, ref S[762], true);
_ = J.M(J.Get(J.Get(self, N.piece, ref S[763]), N.position, ref S[764]), N.set, ref S[765], (J.Xn(p_182, ref S[766]) - (J.Xn(pv_186, ref S[767]) * 0.02d)), (J.Yn(p_182, ref S[768]) + 2.6d), (J.Zn(p_182, ref S[769]) - (J.Zn(pv_186, ref S[770]) * 0.02d)));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[771]), N.scale, ref S[772]), N.setScalar, ref S[773], 1.15d);
_ = J.Set(J.Tmp(out Val t114, J.Get(J.Get(J.Get(J.Get(self, N.piece, ref S[774]), N.userData, ref S[775]), N.rock, ref S[776]), N.rotation, ref S[777])), N.y, ref S[779], (J.Yn(t114, ref S[778]) + (J.N(dt_179) * 2d)));
if ((Lib.Random() < (J.N(dt_179) * 40d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.piece, ref S[780]), N.position, ref S[781]), J.O(L5, (((-J.Xn(pv_186, ref S[782])) * 0.2d) + ((Lib.Random() - 0.5d) * 2d)), 1d, (((-J.Zn(pv_186, ref S[783])) * 0.2d) + ((Lib.Random() - 0.5d) * 2d))), J.O(L6, 16767370d, 0.8d, 0.4d));
}
}
_ = J.Set(J.Get(self, N.beam, ref S[790]), N.visible, ref S[791], (J.Eq(J.Get(G_180, N.level, ref S[785]), (Val)("home")) && ((J.N(J.M(self, N.waiting, ref S[787])) > 0d) || J.Eq(J.Get(J.Get(self, N.S, ref S[788]), N.lantern, ref S[789]), (Val)(1d)))));
if (J.Eq(J.Get(G_180, N.mode, ref S[792]), (Val)("title"))) { return default(Val);
}
Val q_183 = J.M(PIECES_20, N.find, ref S[793], J.F1((_59, x_187) => (J.T(out Val t117, (Val)(!J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[794]), N.got, ref S[795]), J.Get(x_187, N.id, ref S[796]))))) ? J.M(x_187, N.has, ref S[797], s_181) : t117)));
if ((J.T(q_183) && J.T(J.M(self, N.quiet, ref S[798])))) { if ((J.N(J.Set(self, N.quietT, ref S[802], J.Add(J.Get(self, N.quietT, ref S[801]), dt_179))) > 3d)) { _ = J.Set(self, N.quietT, ref S[803], 0d);
_ = J.M(self, N.gain, ref S[804], q_183);
}
} else { _ = J.Set(self, N.quietT, ref S[805], 0d);
}
_ = J.M(self, N.restStep, ref S[806], dt_179);
_ = J.M(self, N.passing, ref S[807], dt_179);
return default(Val);
}
public static Val hasPiece_22(Val s_43, Val q_44) => (J.T(out Val t118, J.M(q_44, N.has, ref S[808], s_43)) ? t118 : (Val)(!!J.T((J.NN(out Val t120, J.Get(s_43, N.road, ref S[809])) && J.NN(out Val t119, J.Get(t120, N.had, ref S[810])) ? J.GetK(t119, J.Get(q_44, N.id, ref S[811])) : default(Val)))));
public static double piecesOf_23(Val s_45) => Lib.Min(J.Len(PIECES_20), J.N(J.Add((Val)(J.Len(J.M(PIECES_20, N.filter, ref S[812], J.F1((_62, q_46) => hasPiece_22(s_45, q_46))))), (J.T(out Val t121, (J.NN(out Val t122, J.Get(s_45, N.road, ref S[813])) ? J.Get(t122, N.test, ref S[814]) : default(Val))) ? t121 : (Val)(0d)))));
public static string sunIcon_24(Val n_47, string size_48) { double N_50 = default(double);
string h_49 = "";
N_50 = J.Len(PIECES_20);
string at_51(double r_52, double k_53) { double a_54 = (((k_53 / N_50) * 6.28318d) - 1.5708d);
return string.Concat(J.S(J.M((Val)((12d + (Lib.Cos(a_54) * r_52))), N.toFixed, ref S[815], 2d)), " ", J.S(J.M((Val)((12d + (Lib.Sin(a_54) * r_52))), N.toFixed, ref S[816], 2d)));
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
public static Val chunk_25(double r_57, Val p65_1) { Val seed_58 = J.Def(p65_1) ? p65_1 : (Val)(1d);
Val g_59 = (Val)new Three.IcosahedronGeometry(1d, 1d);
Val p_60 = J.Get(J.Get(g_59, N.attributes, ref S[817]), N.position, ref S[818]);
Val col_61 = Lib.New_Float32Array((J.N(J.Get(p_60, N.count, ref S[819])) * 3d));
Val a_62 = (Val)new Three.Color(16751146d);
Val b_63 = (Val)new Three.Color(16773304d);
Val c_64 = (Val)new Three.Color();
double rough_65(double x_69, double y_70, double z_71) => (0.72d + (0.42d * Math.Abs(((Lib.Sin(J.N(J.Add((Val)((x_69 * 3.1d)), seed_58))) * Lib.Cos(((y_70 * 2.7d) + (J.N(seed_58) * 2d)))) + (0.5d * Lib.Sin(((z_71 * 4.3d) + (J.N(seed_58) * 3d))))))));
{ double i_72 = 0d;
for (; (i_72 < J.N(J.Get(p_60, N.count, ref S[821]))); i_72++) { { double x_73 = J.N(J.M(p_60, N.getX, ref S[822], i_72));
double y_74 = J.N(J.M(p_60, N.getY, ref S[823], i_72));
double z_75 = J.N(J.M(p_60, N.getZ, ref S[824], i_72));
double k_76 = (rough_65(x_73, y_74, z_75) * r_57);
_ = J.M(p_60, N.setXYZ, ref S[825], i_72, (x_73 * k_76), ((y_74 * k_76) * 1.25d), (z_75 * k_76));
} } }
{ double i_77 = 0d;
for (; (i_77 < J.N(J.Get(p_60, N.count, ref S[827]))); _ = (i_77 += 3d)) { { double k_78 = Math.Abs(Lib.Sin(J.N(J.Add((Val)((i_77 * 12.9d)), seed_58))));
_ = J.M(J.M(c_64, N.copy, ref S[828], a_62), N.lerp, ref S[829], b_63, k_78);
{ double j_79 = 0d;
for (; (j_79 < 3d); j_79++) { { _ = J.SetK(col_61, ((i_77 + j_79) * 3d), J.Get(c_64, N.r, ref S[830]));
_ = J.SetK(col_61, (((i_77 + j_79) * 3d) + 1d), J.Get(c_64, N.g, ref S[831]));
_ = J.SetK(col_61, (((i_77 + j_79) * 3d) + 2d), J.Get(c_64, N.b, ref S[832]));
} } }
} } }
_ = J.M(g_59, N.setAttribute, ref S[833], "color", (Val)new Three.BufferAttribute(col_61, 3d));
Val m_66 = (Val)new Three.Mesh(g_59, (Val)new Three.MeshBasicMaterial(J.O(L14, true, false)));
_ = J.Set(J.Get(m_66, N.userData, ref S[835]), N.crisp, ref S[836], true);
Val o_67 = (Val)new Three.Group();
_ = J.M(o_67, N.add, ref S[837], m_66);
Val gl_68 = M_fx.glowSprite_24((Val)(16758858d), (r_57 * 7d), 0.7d);
_ = J.M(o_67, N.add, ref S[838], gl_68);
_ = J.Set(J.Get(o_67, N.userData, ref S[840]), N.global, ref S[841], true);
_ = J.Set(J.Get(o_67, N.userData, ref S[843]), N.rock, ref S[844], m_66);
_ = J.Set(J.Get(o_67, N.userData, ref S[846]), N.glow, ref S[847], gl_68);
return o_67;
}
}
}

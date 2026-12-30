// Written by unity/tools/translate from src/road.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_road {
static readonly Site[] S = new Site[718];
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
LAMPS_26 = J.O(L1, J.F0((_15) => M_world.P_146((Val)("main"), 4.5d, 41d, 0d)), J.F0((_16) => (Val)new Three.Vector3((J.Xn(M_world.WICK_116, ref S[22]) + 7d), 0d, (J.Zn(M_world.WICK_116, ref S[23]) + 70d))));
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
public static Val Road_28_ctor(Val self, Val G_79) { _ = J.Set(self, N.G, ref S[24], G_79);
Val s_80 = J.Get(G_79, N.state, ref S[25]);
bool old_81 = (J.Len(J.Get(s_80, N.wisps, ref S[27])) > 0d);
Val S_82 = J.Set(self, N.S, ref S[30], J.Set(s_80, N.road, ref S[29], (Val)J.O0().Put(N.got, (Val)J.O0()).Put(N.placed, 0d).Put(N.rest, (Val)J.O0()).Put(N.lantern, 0d).Put(N.said, (Val)J.O0()).Spread((J.T(out Val t6, J.Get(s_80, N.road, ref S[28])) ? t6 : (Val)J.O0()))));
_ = J.Set(self, N.t, ref S[31], 0d);
_ = J.Set(self, N.quietT, ref S[32], 0d);
_ = J.Set(self, N.callT, ref S[33], 4d);
_ = J.Set(self, N.lamps, ref S[34], (Val)J.O0());
if (!J.T(J.Get(S_82, N.v, ref S[35]))) { _ = J.Set(S_82, N.v, ref S[36], 1d);
_ = J.Set(S_82, N.had, ref S[37], (Val)J.O0());
if (J.T(J.Get(s_80, N.sunEnd, ref S[38]))) { { Arr t7 = J.It(PIECES_20); for (int it7 = 0; it7 < t7.n; it7++) { Val q_85 = t7.a[it7];
{ _ = J.SetK(J.Get(S_82, N.had, ref S[41]), J.Get(q_85, N.id, ref S[40]), 1d);
} } }
}
double n_84 = J.KeyN((J.T(out Val t9, J.Get(s_80, N.shards, ref S[42])) ? t9 : (Val)J.O0()));
if (J.T(n_84)) { _ = J.Set(s_80, N.motes, ref S[44], J.Add(J.Get(s_80, N.motes, ref S[43]), (Val)((n_84 * 10d))));
}
_ = J.Set(s_80, N.shards, ref S[45], (Val)J.O0());
if (old_81) { _ = J.Set(J.Get(S_82, N.said, ref S[50]), N.main, ref S[51], J.Set(J.Get(S_82, N.said, ref S[48]), N.mist, ref S[49], 1d));
}
}
_ = J.Set(self, N.at, ref S[55], J.M(J.Get(J.Get(M_world.world_168, N.lighthouse, ref S[52]), N.position, ref S[53]), N.clone, ref S[54]));
_ = J.Set(self, N.top, ref S[61], J.M(J.M(J.Get(self, N.at, ref S[56]), N.clone, ref S[57]), N.setY, ref S[58], (J.Yn(J.Get(self, N.at, ref S[59]), ref S[60]) + 15.9d)));
_ = J.Set(self, N.door, ref S[65], J.M(J.M(J.Get(self, N.at, ref S[62]), N.clone, ref S[63]), N.add, ref S[64], (Val)new Three.Vector3((Lib.Sin(DOOR_27) * 5d), 0d, (Lib.Cos(DOOR_27) * 5d))));
_ = J.Set(J.Get(self, N.door, ref S[73]), N.y, ref S[74], M_world.groundAt_143(J.Xn(J.Get(self, N.door, ref S[67]), ref S[68]), J.Zn(J.Get(self, N.door, ref S[69]), ref S[70]), (J.Yn(J.Get(self, N.at, ref S[71]), ref S[72]) + 6d)));
_ = J.Set(self, N.piece, ref S[75], chunk_25(0.55d, 3d));
_ = J.Set(J.Get(self, N.piece, ref S[77]), N.visible, ref S[78], false);
_ = J.M(J.Get(G_79, N.scene, ref S[79]), N.add, ref S[80], J.Get(self, N.piece, ref S[81]));
_ = J.Set(self, N.beam, ref S[82], M_fx.lightBeam_29((Val)(16767370d), 16d, 0.8d));
_ = J.M(J.Get(J.Get(self, N.beam, ref S[83]), N.position, ref S[84]), N.copy, ref S[85], J.Get(self, N.door, ref S[86]));
_ = J.Set(J.Get(self, N.beam, ref S[88]), N.visible, ref S[89], false);
_ = J.Set(J.Get(J.Get(self, N.beam, ref S[92]), N.userData, ref S[93]), N.level, ref S[94], "home");
_ = J.M(J.Get(G_79, N.scene, ref S[95]), N.add, ref S[96], J.Get(self, N.beam, ref S[97]));
Val iron_83 = M_beasts.skin_7(J.O(L2, 4d));
{ Arr t16 = J.Walk(LAMPS_26); for (int it16 = 0; it16 < t16.n; it16++) { string id_86 = J.S(t16.a[it16]);
{ _ = J.SetK(J.Get(self, N.lamps, ref S[100]), id_86, J.M(self, N.post, ref S[99], id_86, J.CS(J.GetK(J.Tmp(out Val t18, LAMPS_26), id_86), t18), iron_83));
} } }
_ = J.Set(self, N.spare, ref S[102], J.M(self, N.lantern, ref S[101], iron_83));
_ = J.Set(J.Get(self, N.spare, ref S[105]), N.visible, ref S[106], J.Eq(J.Get(S_82, N.lantern, ref S[104]), (Val)(2d)));
_ = J.Set(self, N.lark, ref S[107], (Val)J.O0());
{ Arr t20 = J.Walk(LAMPS_26); for (int it20 = 0; it20 < t20.n; it20++) { string id_87 = J.S(t20.a[it20]);
{ Val L_88 = J.GetK(J.Get(self, N.lamps, ref S[108]), id_87);
Val pos_89 = J.M(J.M(J.Get(L_88, N.pos, ref S[109]), N.clone, ref S[110]), N.add, ref S[111], (Val)new Three.Vector3(1.9d, 0d, 0.9d));
_ = J.Set(pos_89, N.y, ref S[115], M_world.groundAt_143(J.Xn(pos_89, ref S[112]), J.Zn(pos_89, ref S[113]), (J.Yn(pos_89, ref S[114]) + 4d)));
Val k_90 = J.SetK(J.Get(self, N.lark, ref S[118]), id_87, J.New((Val)M_entities.Keeper_89, "v-lark", pos_89, J.Get(G_79, N.scene, ref S[117])));
_ = J.Set(k_90, N.col, ref S[119], J.At(M_world.colliders_153, (J.Len(M_world.colliders_153) - 1d)));
_ = J.Set(J.Get(J.Get(k_90, N.model, ref S[122]), N.userData, ref S[123]), N.level, ref S[124], id_87);
_ = J.Set(J.Get(J.Get(J.Get(k_90, N.flame, ref S[128]), N.g, ref S[129]), N.userData, ref S[130]), N.level, ref S[131], id_87);
} } }
_ = J.M(self, N.where, ref S[132]);
return default(Val);
}
public static Val Road_28_count(Val self) { return (Val)(piecesOf_23(J.Get(J.Get(self, N.G, ref S[133]), N.state, ref S[134])));
}
public static Val Road_28_got(Val self) { return (Val)(J.KeyN(J.Get(J.Get(self, N.S, ref S[135]), N.got, ref S[136])));
}
public static Val Road_28_waiting(Val self) { return (Val)((J.T(J.Get(self, N.placing, ref S[137])) ? 0d : (J.N(J.M(self, N.got, ref S[138])) - J.N(J.Get(J.Get(self, N.S, ref S[139]), N.placed, ref S[140])))));
}
public static Val Road_28_next(Val self) { return (J.T(out Val t24, J.M(PIECES_20, N.find, ref S[141], J.F1((_22, q_91) => (Val)(!J.T(hasPiece_22(J.Get(J.Get(self, N.G, ref S[142]), N.state, ref S[143]), q_91)))))) ? t24 : Val.Null);
}
public static Val Road_28_quiet(Val self) { Val G_92 = J.Get(self, N.G, ref S[144]);
Val pl_93 = J.Get(G_92, N.player, ref S[145]);
return (J.T(out Val t25, (J.T(out Val t26, (J.T(out Val t27, (J.T(out Val t28, (J.T(out Val t29, (J.T(out Val t30, (J.T(out Val t31, (J.T(out Val t32, (J.T(out Val t33, (Val)(((((((((J.Eq(J.Get(G_92, N.mode, ref S[146]), (Val)("play")) && !J.T(J.Get(G_92, N.cut, ref S[147]))) && !J.T(J.Get(G_92, N.celeb, ref S[148]))) && !J.T(J.Get(G_92, N.camView, ref S[149]))) && !J.T(J.Get(G_92, N.hang, ref S[150]))) && !J.T(J.Get(G_92, N.ferry, ref S[151]))) && !J.T(J.Get(J.Get(G_92, N.voyage, ref S[152]), N.travel, ref S[153]))) && !J.T(J.Get(J.Get(G_92, N.ray, ref S[154]), N.riding, ref S[155]))) && !J.T((J.NN(out Val t35, J.Get(G_92, N.balloon, ref S[156])) ? J.Get(t35, N.on, ref S[157]) : default(Val)))))) ? J.Get(pl_93, N.grounded, ref S[158]) : t33)) ? (Val)(!J.T((J.NN(out Val t36, J.Get(pl_93, N.standingOn, ref S[159])) ? J.Get(t36, N.vy, ref S[160]) : default(Val)))) : t32)) ? (Val)(!J.T(J.M(J.Get(G_92, N.ui, ref S[161]), N.dialogueActive, ref S[162]))) : t31)) ? (Val)(!J.T(J.Get(J.Get(J.Get(G_92, N.ui, ref S[163]), N.pause, ref S[164]), N.open, ref S[165]))) : t30)) ? (Val)(!J.T(J.M(G_92, N.waking, ref S[166]))) : t29)) ? (Val)(!J.T(J.Get(J.Get(G_92, N.guardians, ref S[167]), N.active, ref S[168]))) : t28)) ? (Val)(!J.T(J.Get(J.Get(G_92, N.lands, ref S[169]), N.boss, ref S[170]))) : t27)) ? (Val)(!J.T(J.Get(self, N.placing, ref S[171]))) : t26)) ? (Val)(!J.T(J.Get(self, N.playing, ref S[172]))) : t25);
}
public static Val Road_28_gain(Val self, Val q_94) { Val G_95 = J.Get(self, N.G, ref S[173]);
Val S_96 = J.Get(self, N.S, ref S[174]);
_ = J.SetK(J.Get(S_96, N.got, ref S[177]), J.Get(q_94, N.id, ref S[176]), 1d);
Val n_97 = J.M(self, N.count, ref S[178]);
_ = J.M(G_95, N.celebrate, ref S[179], "a piece of the sun", J.Get(q_94, N.name, ref S[180]), string.Concat(new string[] { sunIcon_24(n_97, "7vh"), "<br>", J.S(n_97), " of ", J.S(J.Len(PIECES_20)) }));
_ = J.Set(self, N.show, ref S[181], 4.2d);
_ = J.Set(J.Get(self, N.piece, ref S[183]), N.visible, ref S[184], true);
_ = J.Set(self, N.first, ref S[185], J.Eq(n_97, (Val)(1d)));
_ = J.M(G_95, N.save, ref S[186]);
return default(Val);
}
public static Val Road_28_place(Val self, Val done_98) { Val G_99 = J.Get(self, N.G, ref S[187]);
Val pl_100 = J.Get(G_99, N.player, ref S[188]);
Val n_101 = J.M(self, N.waiting, ref S[189]);
if ((J.N(n_101) <= 0d)) { return default(Val);
}
_ = J.Set(self, N.placing, ref S[197], J.O(L3, 0d, n_101, done_98, !J.T(J.Get(J.Get(G_99, N.state, ref S[190]), N.lighthouse, ref S[191])), J.M(J.M(J.Get(pl_100, N.pos, ref S[192]), N.clone, ref S[193]), N.setY, ref S[194], (J.Yn(J.Get(pl_100, N.pos, ref S[195]), ref S[196]) + 2.6d)), 0d));
_ = J.Set(J.Get(self, N.piece, ref S[199]), N.visible, ref S[200], true);
_ = J.M(J.Get(G_99, N.ui, ref S[201]), N.showHud, ref S[202], false);
_ = J.M(J.Get(G_99, N.ui, ref S[203]), N.prompt, ref S[204], Val.Null);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = J.M(pl_100, N.oneShot, ref S[205], "Spellcast_Raise", 1.4d);
double f_102 = Lib.Atan2((J.Xn(J.Get(self, N.at, ref S[206]), ref S[207]) - J.Xn(J.Get(pl_100, N.pos, ref S[208]), ref S[209])), (J.Zn(J.Get(self, N.at, ref S[210]), ref S[211]) - J.Zn(J.Get(pl_100, N.pos, ref S[212]), ref S[213])));
_ = J.Set(pl_100, N.yaw, ref S[214], f_102);
return default(Val);
}
public static Val Road_28_placeStep(Val self, Val dt_103) { Val Q_104 = J.Get(self, N.placing, ref S[215]);
Val G_105 = J.Get(self, N.G, ref S[216]);
Val s_106 = J.Get(G_105, N.state, ref S[217]);
Val d_107 = (Val)new Three.Vector3(Lib.Sin((DOOR_27 + 0.35d)), 0d, Lib.Cos((DOOR_27 + 0.35d)));
Val pos_108 = J.M(J.M(J.Get(self, N.at, ref S[218]), N.clone, ref S[219]), N.addScaledVector, ref S[220], d_107, 23d);
_ = J.Set(pos_108, N.y, ref S[225], Lib.Max((J.Yn(J.Get(self, N.at, ref S[221]), ref S[222]) + 5d), (M_world.groundAt_143(J.Xn(pos_108, ref S[223]), J.Zn(pos_108, ref S[224]), 30d) + 2d)));
_ = J.Set(Q_104, N.t, ref S[227], J.Add(J.Get(Q_104, N.t, ref S[226]), dt_103));
_ = J.Set(G_105, N.camView, ref S[234], J.O(L4, pos_108, J.M(J.M(J.Get(self, N.at, ref S[228]), N.clone, ref S[229]), N.setY, ref S[230], ((J.Yn(J.Get(self, N.at, ref S[231]), ref S[232]) + 8.6d) + (Lib.Min(1d, (J.N(J.Get(Q_104, N.t, ref S[233])) / 2.4d)) * 2d))), 52d));
if (!J.T(J.Get(Q_104, N.lit, ref S[235]))) { double k_109 = Lib.Min(1d, (J.N(J.Get(Q_104, N.t, ref S[236])) / 2.3d));
double e_110 = ((k_109 * k_109) * (3d - (2d * k_109)));
double w_111 = ((1d - e_110) * 5d);
_ = J.M(J.Get(J.Get(self, N.piece, ref S[237]), N.position, ref S[238]), N.lerpVectors, ref S[239], J.Get(Q_104, N.a, ref S[240]), J.Get(self, N.top, ref S[241]), e_110);
_ = J.Set(J.Tmp(out Val t40, J.Get(J.Get(self, N.piece, ref S[242]), N.position, ref S[243])), N.x, ref S[245], (J.Xn(t40, ref S[244]) + ((Lib.Sin((k_109 * 9d)) * w_111) * 0.45d)));
_ = J.Set(J.Tmp(out Val t41, J.Get(J.Get(self, N.piece, ref S[246]), N.position, ref S[247])), N.z, ref S[249], (J.Zn(t41, ref S[248]) + (((Lib.Cos((k_109 * 9d)) * w_111) * 0.45d) - ((1d - e_110) * 2.2d))));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[250]), N.scale, ref S[251]), N.setScalar, ref S[252], 1.4d);
if ((Lib.Random() < (J.N(dt_103) * 50d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.piece, ref S[253]), N.position, ref S[254]), J.O(L5, 0d, 0.6d, 0d), J.O(L6, 16762976d, 1d, 0.4d));
}
if ((k_109 == 1d)) { _ = J.Set(Q_104, N.lit, ref S[255], 1d);
_ = J.Set(J.Get(self, N.piece, ref S[257]), N.visible, ref S[258], false);
_ = J.Set(J.Tmp(out Val t43, J.Get(self, N.S, ref S[259])), N.placed, ref S[262], J.Add(J.Get(t43, N.placed, ref S[260]), J.Get(Q_104, N.n, ref S[261])));
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_input.rumble_8(0.9d, 0.7d, 500d);
_ = J.M(G_105, N.shake, ref S[263], 0.4d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[264]), J.O(L7, 130d, 16767370d, 14d, 1.6d, 0.8d));
if (J.T(J.Get(Q_104, N.first, ref S[265]))) { _ = J.Set(s_106, N.lighthouse, ref S[266], true);
_ = J.Set(s_106, N.maxHp, ref S[268], (J.Gn(s_106, N.maxHp, ref S[267]) + 1d));
_ = J.Set(J.Get(G_105, N.player, ref S[271]), N.maxHp, ref S[272], J.Get(s_106, N.maxHp, ref S[270]));
_ = J.Set(J.Get(G_105, N.player, ref S[275]), N.hp, ref S[276], J.Get(s_106, N.maxHp, ref S[274]));
_ = J.M(G_105, N.lightUp, ref S[277]);
}
_ = J.Set(G_105, N.lhGrow, ref S[278], 0.55d);
_ = J.M(self, N.glow, ref S[279]);
_ = J.M(J.Get(G_105, N.ui, ref S[280]), N.banner, ref S[281], (J.T(J.Get(Q_104, N.first, ref S[282])) ? "the lighthouse is lit" : "one more in the lighthouse"), string.Concat(J.S(J.Add(J.Get(J.Get(self, N.S, ref S[283]), N.placed, ref S[284]), (J.T(out Val t46, J.Get(J.Get(self, N.S, ref S[285]), N.test, ref S[286])) ? t46 : (Val)(0d)))), " of ", J.S(J.Len(PIECES_20))), (J.T(J.Get(Q_104, N.first, ref S[287])) ? "You feel stronger: one more heart" : ""));
_ = J.M(G_105, N.save, ref S[288]);
}
}
if ((J.N(J.Get(Q_104, N.t, ref S[290])) > 5.4d)) { _ = J.Set(self, N.placing, ref S[291], Val.Null);
_ = J.Set(G_105, N.camView, ref S[292], Val.Null);
_ = J.M(J.Get(G_105, N.ui, ref S[293]), N.showHud, ref S[294], true);
_ = J.M(G_105, N.snapCamera, ref S[295]);
if (J.T(J.Get(Q_104, N.done, ref S[296]))) { _ = J.M(Q_104, N.done, ref S[297]);
}
}
return default(Val);
}
public static Val Road_28_glow(Val self) { Val g_112 = J.Get(J.Get(self, N.G, ref S[298]), N.lampGlow, ref S[299]);
if (J.T(g_112)) { _ = J.M(J.Get(g_112, N.scale, ref S[300]), N.setScalar, ref S[301], (13d + (J.N(J.Get(J.Get(self, N.S, ref S[302]), N.placed, ref S[303])) * 1.4d)));
}
return default(Val);
}
public static Val Road_28_get_reach(Val self) { return (Val)((30d + (Lib.Max(1d, J.N(J.Get(J.Get(self, N.S, ref S[304]), N.placed, ref S[305]))) * 4d)));
}
public static Val Road_28_post(Val self, Val id_113, Val p_114, Val iron_115) { _ = J.Set(p_114, N.y, ref S[308], M_world.groundAt_143(J.Xn(p_114, ref S[306]), J.Zn(p_114, ref S[307]), 90d));
Val s_116 = J.New((Val)M_beasts.Sculpt_13);
double D_117 = 3948362d;
_ = J.M(s_116, N.add, ref S[309], M_beasts.tube_10(J.A(J.A(0d, (-0.4d), 0d), J.A(0d, 2.9d, 0d), J.A(0.12d, 3.35d, 0d), J.A(0.5d, 3.5d, 0d), J.A(0.85d, 3.3d, 0d)), J.A(0.09d, 0.075d, 0.06d, 0.05d, 0.045d), 8d, 22d, default(Val)), D_117);
_ = J.M(s_116, N.add, ref S[310], M_beasts.lathe_11(J.A(J.A(0.3d, (-0.2d)), J.A(0.26d, 0.12d), J.A(0.13d, 0.3d), J.A(0.09d, 0.5d)), Val.Null, 14d), 4869464d);
_ = J.M(s_116, N.add, ref S[311], M_beasts.lathe_11(J.A(J.A(0.02d, 0.34d), J.A(0.1d, 0.26d), J.A(0.3d, 0.1d), J.A(0.3d, 0.06d), J.A(0.2d, 0.05d)), Val.Null, 8d), D_117, J.A(0.85d, 2.92d, 0d));
_ = J.M(s_116, N.add, ref S[312], M_beasts.lathe_11(J.A(J.A(0.2d, (-0.5d)), J.A(0.24d, (-0.46d)), J.A(0.22d, (-0.4d)), J.A(0.02d, (-0.4d))), Val.Null, 8d), D_117, J.A(0.85d, 2.92d, 0d));
{ double i_122 = 0d;
for (; (i_122 < 4d); i_122++) { { double a_123 = ((i_122 * 1.5708d) + 0.785d);
_ = J.M(s_116, N.add, ref S[313], M_beasts.tube_10(J.A(J.A((0.85d + (Lib.Cos(a_123) * 0.2d)), 2.5d, (Lib.Sin(a_123) * 0.2d)), J.A((0.85d + (Lib.Cos(a_123) * 0.25d)), 3d, (Lib.Sin(a_123) * 0.25d))), J.A(0.02d, 0.02d), 5d, 0d, default(Val)), D_117);
} } }
Val g_118 = (Val)new Three.Group();
_ = J.M(s_116, N.mesh, ref S[314], iron_115, g_118);
Val lamp_119 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.15d, 12d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L8, 16773312d)));
_ = J.Set(J.Get(lamp_119, N.scale, ref S[316]), N.y, ref S[317], 1.35d);
_ = J.M(J.Get(lamp_119, N.position, ref S[318]), N.set, ref S[319], 0.85d, 2.72d, 0d);
_ = J.M(g_118, N.add, ref S[320], lamp_119);
Val gl_120 = M_fx.glowSprite_24((Val)(16761962d), 3.4d, 0.7d);
_ = J.M(J.Get(gl_120, N.position, ref S[321]), N.copy, ref S[322], J.Get(lamp_119, N.position, ref S[323]));
_ = J.M(g_118, N.add, ref S[324], gl_120);
_ = J.M(J.Get(g_118, N.position, ref S[325]), N.copy, ref S[326], p_114);
_ = J.Set(J.Get(g_118, N.userData, ref S[328]), N.level, ref S[329], id_113);
_ = J.M(J.Get(J.Get(self, N.G, ref S[330]), N.scene, ref S[331]), N.add, ref S[332], g_118);
_ = J.M(M_world.colliders_153, N.push, ref S[333], J.O(L9, J.X(p_114, ref S[334]), J.Z(p_114, ref S[335]), 0.35d, (J.Yn(p_114, ref S[336]) + 3d)));
Val L_121 = J.O(L10, p_114, id_113, true, 9d, gl_120, 0d, J.F0((self30) => { return default(Val);
}), J.F0((self31) => { return default(Val);
}), J.O(L11, false));
_ = J.M(J.Get(J.Get(self, N.G, ref S[337]), N.allLamps, ref S[338]), N.push, ref S[339], L_121);
return L_121;
}
public static Val Road_28_spawnAt(Val self, Val id_124) { Val L_125 = J.GetK(J.Get(self, N.lamps, ref S[340]), id_124);
return ((J.T(L_125) && J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[341]), N.rest, ref S[342]), id_124))) ? J.M(J.M(J.Get(L_125, N.pos, ref S[343]), N.clone, ref S[344]), N.add, ref S[345], (Val)new Three.Vector3(0.6d, 0d, 2.2d)) : Val.Null);
}
public static Val Road_28_restStep(Val self, Val dt_126) { Val G_127 = J.Get(self, N.G, ref S[346]);
Val pl_128 = J.Get(G_127, N.player, ref S[347]);
Val L_129 = J.GetK(J.Get(self, N.lamps, ref S[348]), J.Get(G_127, N.level, ref S[349]));
if (!J.T(L_129)) { return default(Val);
}
_ = J.M(J.Get(J.Get(L_129, N.gl, ref S[350]), N.scale, ref S[351]), N.setScalar, ref S[352], (3.4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[353])) * 7d)) * 0.12d)));
if ((((Lib.Hypot((J.Xn(J.Get(pl_128, N.pos, ref S[362]), ref S[363]) - J.Xn(J.Get(L_129, N.pos, ref S[364]), ref S[365])), (J.Zn(J.Get(pl_128, N.pos, ref S[366]), ref S[367]) - J.Zn(J.Get(L_129, N.pos, ref S[368]), ref S[369]))) > 3.6d) || (Math.Abs((J.Yn(J.Get(pl_128, N.pos, ref S[374]), ref S[375]) - J.Yn(J.Get(L_129, N.pos, ref S[376]), ref S[377]))) > 3d)) || !J.T(J.Get(pl_128, N.grounded, ref S[378])))) { _ = J.Set(L_129, N.heal, ref S[379], 0d);
return default(Val);
}
if (!J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[380]), N.rest, ref S[381]), J.Get(L_129, N.isle, ref S[382])))) { _ = J.SetK(J.Get(J.Get(self, N.S, ref S[386]), N.rest, ref S[387]), J.Get(L_129, N.isle, ref S[385]), 1d);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = J.M(G_127, N.hintOnce, ref S[388], "lamp", "Rest by a lamp to get your hearts back. If you faint, you'll wake up here.", 8d);
_ = J.M(G_127, N.save, ref S[389]);
}
if (((J.Gn(pl_128, N.hp, ref S[392]) < J.Gn(pl_128, N.maxHp, ref S[393])) && (J.N(J.Set(L_129, N.heal, ref S[397], J.Add(J.Get(L_129, N.heal, ref S[396]), dt_126))) > 1.3d))) { _ = J.Set(L_129, N.heal, ref S[398], 0d);
_ = J.Set(pl_128, N.hp, ref S[400], (J.Gn(pl_128, N.hp, ref S[399]) + 1d));
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(pl_128, N.pos, ref S[401]), N.clone, ref S[402]), N.setY, ref S[403], (J.Yn(J.Get(pl_128, N.pos, ref S[404]), ref S[405]) + 1d)), J.O(L12, 14d, 16767370d, 2d, 0.9d, 0.3d, 2d));
}
return default(Val);
}
public static Val Road_28_lantern(Val self, Val iron_130) { Val s_131 = J.New((Val)M_beasts.Sculpt_13);
double D_132 = 9082024d;
Val g_133 = (Val)new Three.Group();
_ = J.M(s_131, N.add, ref S[406], M_beasts.tube_10(J.A(J.A(0d, 0.5d, (-1d)), J.A(0d, 0.55d, (-0.1d)), J.A(0d, 0.4d, 0d)), J.A(0.05d, 0.05d, 0.03d), 7d, 0d, default(Val)), 3948362d);
_ = J.M(s_131, N.add, ref S[407], M_beasts.lathe_11(J.A(J.A(0.02d, 0.42d), J.A(0.09d, 0.34d), J.A(0.27d, 0.16d), J.A(0.27d, 0.12d), J.A(0.18d, 0.1d)), Val.Null, 8d), D_132);
_ = J.M(s_131, N.add, ref S[408], M_beasts.lathe_11(J.A(J.A(0.18d, (-0.42d)), J.A(0.22d, (-0.38d)), J.A(0.2d, (-0.32d)), J.A(0.02d, (-0.32d))), Val.Null, 8d), D_132);
{ double i_136 = 0d;
for (; (i_136 < 4d); i_136++) { { double a_137 = ((i_136 * 1.5708d) + 0.785d);
_ = J.M(s_131, N.add, ref S[409], M_beasts.tube_10(J.A(J.A((Lib.Cos(a_137) * 0.19d), (-0.4d), (Lib.Sin(a_137) * 0.19d)), J.A((Lib.Cos(a_137) * 0.23d), 0.13d, (Lib.Sin(a_137) * 0.23d))), J.A(0.018d, 0.018d), 5d, 0d, default(Val)), D_132);
} } }
_ = J.M(s_131, N.mesh, ref S[410], iron_130, g_133);
Val l_134 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.13d, 12d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L8, 15266559d)));
_ = J.Set(J.Get(l_134, N.scale, ref S[412]), N.y, ref S[413], 1.4d);
_ = J.Set(J.Get(l_134, N.position, ref S[415]), N.y, ref S[416], (-0.12d));
_ = J.M(g_133, N.add, ref S[417], l_134);
Val gl_135 = M_fx.glowSprite_24((Val)(13624063d), 2.6d, 0.6d);
_ = J.Set(J.Get(gl_135, N.position, ref S[419]), N.y, ref S[420], (-0.12d));
_ = J.M(g_133, N.add, ref S[421], gl_135);
_ = J.M(J.M(J.Get(g_133, N.position, ref S[422]), N.copy, ref S[423], J.Get(self, N.at, ref S[424])), N.add, ref S[425], (Val)new Three.Vector3((Lib.Sin(DOOR_27) * 3.9d), 3.7d, (Lib.Cos(DOOR_27) * 3.9d)));
_ = J.Set(J.Get(g_133, N.rotation, ref S[427]), N.y, ref S[428], DOOR_27);
_ = J.Set(J.Get(g_133, N.userData, ref S[430]), N.level, ref S[431], "home");
_ = J.M(J.Get(J.Get(self, N.G, ref S[432]), N.scene, ref S[433]), N.add, ref S[434], g_133);
return g_133;
}
public static Val Road_28_where(Val self) { string at_138 = (J.T((J.NN(out Val t55, J.Get(J.Get(J.Get(self, N.G, ref S[435]), N.state, ref S[436]), N.wick, ref S[437])) ? J.Get(t55, N.night, ref S[438]) : default(Val))) ? "wick" : "main");
if (J.Eq((Val)(at_138), J.Get(self, N.larkAt, ref S[439]))) { return default(Val);
}
_ = J.Set(self, N.larkAt, ref S[440], at_138);
{ Arr t56 = J.Walk(J.Get(self, N.lark, ref S[441])); for (int it56 = 0; it56 < t56.n; it56++) { string id_139 = J.S(t56.a[it56]);
{ Val k_140 = J.GetK(J.Get(self, N.lark, ref S[442]), id_139);
bool on_141 = (id_139 == at_138);
double i_142 = J.N(J.M(M_world.colliders_153, N.indexOf, ref S[443], J.Get(k_140, N.col, ref S[444])));
_ = J.Set(J.Get(k_140, N.model, ref S[446]), N.visible, ref S[447], on_141);
_ = J.Set(J.Get(J.Get(k_140, N.flame, ref S[450]), N.g, ref S[451]), N.visible, ref S[452], on_141);
if ((on_141 && (i_142 < 0d))) { _ = J.M(M_world.colliders_153, N.push, ref S[453], J.Get(k_140, N.col, ref S[454]));
}
if ((!on_141 && (i_142 >= 0d))) { _ = J.M(M_world.colliders_153, N.splice, ref S[455], i_142, 1d);
}
} } }
return default(Val);
}
public static Val Road_28_larkPos(Val self) { return J.Get(J.GetK(J.Get(self, N.lark, ref S[456]), J.Get(self, N.larkAt, ref S[457])), N.pos, ref S[458]);
}
public static Val Road_28_talk(Val self) { Val G_143 = default(Val);
Val S_144 = default(Val);
G_143 = J.Get(self, N.G, ref S[459]);
S_144 = J.Get(self, N.S, ref S[460]);
Val D_145 = J.Get(S_144, N.said, ref S[461]);
Val say_146(Val list_149, Val done_150) => J.M(J.Get(G_143, N.story, ref S[462]), N.scene, ref S[463], list_149, done_150);
Val n_147 = J.Set(D_145, N.lark, ref S[465], J.Add((J.T(out Val t59, J.Get(D_145, N.lark, ref S[464])) ? t59 : (Val)(0d)), (Val)(1d)));
if ((J.Eq(J.Get(self, N.larkAt, ref S[466]), (Val)("wick")) && !J.T(J.Get(S_144, N.lantern, ref S[467])))) { return say_146(J.A(J.A("lark", "There you are. You held off the whole dark with one bonfire. I'd have paid to see that."), J.A("ember", "We're keeping the pieces in the lighthouse! All of them!"), J.A("lark", "Are you? Then you'll want a good lantern up there. I've got a spare.", "It's an old one, but it's never gone out on me.")), J.F0((_39) => { _ = J.Set(S_144, N.lantern, ref S[468], 1d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = J.M(J.Get(G_143, N.ui, ref S[469]), N.objective, ref S[470], "Hang Lark's lantern in the lighthouse at home", 9d);
_ = J.M(G_143, N.save, ref S[471]);
return default(Val);
}));
}
if (J.Eq(n_147, (Val)(1d))) { return say_146(J.A(J.A("lark", "You're new. I know everybody on this road.", "I'm Lark. I do the lamps. Somebody has to.", "Sit by one when you're tired. It'll put you right.", "How are you, though?"), J.A("ember", "We're great!"), J.A("lark", "I was asking your friend.")), default(Val));
}
if (J.Eq(n_147, (Val)(2d))) { return say_146(J.A(J.A("ember", "What happened to your hand?"), J.A("lark", "This? Old burn. I'm terrible with stoves.")), default(Val));
}
Val more_148 = (J.Eq(J.Get(self, N.larkAt, ref S[472]), (Val)("wick")) ? J.A("Agnes tried to give me a pie. I said I'd just eaten.", "I'll be a few lamps ahead of you, most likely. I walk faster than I look.", "How's Bram? Did he ever turn around?") : J.A("This one was out for a year before anybody told me. Imagine that. A whole year, and everybody just walked past it in the dark.", "If you see a lamp that's lit, that was me. If you see one that isn't, I'm getting to it.", "You've got straw in your hair. No, other side."));
_ = J.M(J.Get(G_143, N.ui, ref S[473]), N.say, ref S[474], "Lark, the lamplighter", J.A(J.At(more_148, (J.N(n_147) % 3d))));
return default(Val);
}
public static Val Road_28_passing(Val self, Val dt_151) { Val G_152 = default(Val);
Val D_154 = default(Val);
Val p_155 = default(Val);
G_152 = J.Get(self, N.G, ref S[475]);
Val s_153 = J.Get(G_152, N.state, ref S[476]);
D_154 = J.Get(J.Get(self, N.S, ref S[477]), N.said, ref S[478]);
p_155 = J.Get(J.Get(G_152, N.player, ref S[479]), N.pos, ref S[480]);
Val lv_156 = J.Get(G_152, N.level, ref S[481]);
if (((((((((!J.T(J.M(J.Get(s_153, N.wisps, ref S[482]), N.includes, ref S[483], "ember")) || J.T(J.Get(G_152, N.cut, ref S[484]))) || J.T(J.Get(G_152, N.celeb, ref S[485]))) || J.T(J.Get(G_152, N.camView, ref S[486]))) || J.T(J.M(J.Get(G_152, N.ui, ref S[487]), N.dialogueActive, ref S[488]))) || J.T(J.Get(self, N.placing, ref S[489]))) || J.T(J.Get(J.Get(G_152, N.lands, ref S[490]), N.boss, ref S[491]))) || J.T(J.M(J.Get(G_152, N.ui, ref S[492]), N.calling, ref S[493]))) || (J.Set(self, N.callT, ref S[497], (J.N(J.Get(self, N.callT, ref S[496])) - J.N(dt_151))) > 0d))) { return default(Val);
}
_ = J.Set(self, N.callT, ref S[498], 0.5d);
bool e_157(string k_159, Val on_160, string text_161, string who_162) { if ((J.T(J.GetK(D_154, k_159)) || !J.T(on_160))) { return false;
}
_ = J.SetK(D_154, k_159, 1d);
_ = J.Set(self, N.callT, ref S[499], 7d);
_ = J.M(J.Get(G_152, N.ui, ref S[500]), N.call, ref S[501], who_162, text_161);
_ = M_audio.sfx_20((Val)("talk"), 1d);
_ = J.M(G_152, N.save, ref S[502]);
return true;
}
Val near_158(Val q_163, double r_164) => (J.T(out Val t60, q_163) ? (Val)((Lib.Hypot((J.Xn(q_163, ref S[507]) - J.Xn(p_155, ref S[508])), (J.Zn(q_163, ref S[509]) - J.Zn(p_155, ref S[510]))) < r_164)) : t60);
if (J.Eq(lv_156, (Val)("home"))) { return (Val)((e_157("door", (J.T(out Val t62, (Val)((J.N(J.M(self, N.waiting, ref S[512])) > 0d))) ? J.Get(s_153, N.lighthouse, ref S[513]) : t62), "Hurry up, let's get it inside! It's heavy! Not for me, I'm not carrying it.", "Ember") || e_157("bigger", (Val)(J.Eq(J.Get(J.Get(self, N.S, ref S[514]), N.placed, ref S[515]), (Val)(2d))), "The sun looks a little fatter. Does it look fatter to you?", "Ember")));
}
if (J.Eq(lv_156, (Val)("main"))) { return (Val)((((e_157("lark0", (J.T(out Val t64, (Val)((J.Eq(J.Get(self, N.larkAt, ref S[516]), (Val)("main")) && !J.T(J.Get(D_154, N.lark, ref S[517]))))) ? near_158(J.M(self, N.larkPos, ref S[518]), 9d) : t64), "Watch your step. I haven't got to that one yet.", "Somebody with a lamp") || e_157("up", (Val)(((!J.T(J.Get(s_153, N.heart, ref S[519])) && (J.N(J.Get(J.Get(G_152, N.player, ref S[522]), N.lift, ref S[523])) > 7d)) && !J.T(J.Get(J.Get(G_152, N.player, ref S[524]), N.grounded, ref S[525])))), "We're flying! Is this flying? I think this is flying!", "Ember")) || e_157("see", (J.T(out Val t67, (Val)((!J.T(J.Get(s_153, N.heart, ref S[526])) && (J.Yn(p_155, ref S[530]) > (J.N(J.Get(J.Get(G_152, N.hot, ref S[531]), N.top, ref S[532])) - 26d))))) ? near_158(J.Get(J.Get(G_152, N.hot, ref S[533]), N.T, ref S[534]), 40d) : t67), "There's somebody up there. They're just sitting there.", "Ember")) || e_157("grass", (Val)(((!!J.T(J.Get(s_153, N.heart, ref S[535])) && J.Eq(J.Get(J.Get(G_152, N.hot, ref S[536]), N.stage, ref S[537]), (Val)(3d))) && J.Eq(J.Get(J.Get(J.Get(G_152, N.showpiece, ref S[538]), N.main, ref S[539]), N.busy, ref S[540]), (Val)(false)))), "Is grass always green? Nobody told me it was green!", "Ember")));
}
if (J.Eq(lv_156, (Val)("wick"))) { return (Val)(((e_157("hide", (J.T(out Val t71, (Val)(!J.T(J.Get(J.Get(s_153, N.wick, ref S[541]), N.open, ref S[542])))) ? J.M(Lib.Object_keys(J.Get(J.Get(J.Get(G_152, N.lands, ref S[543]), N.wick, ref S[544]), N.said, ref S[545])), N.some, ref S[546], J.F1((_43, q_165) => J.M(q_165, N.startsWith, ref S[547], "no"))) : t71), "I just saw a curtain move. There are people in there!", "Ember") || e_157("toast", (Val)((!!J.T(J.Get(J.Get(s_153, N.wick, ref S[548]), N.open, ref S[549])) && !J.T(J.Get(J.Get(s_153, N.wick, ref S[550]), N.night, ref S[551])))), "I like it here. It smells like toast.", "Ember")) || e_157("lark1", (J.T(out Val t73, (Val)((J.Eq(J.Get(self, N.larkAt, ref S[552]), (Val)("wick")) && !J.T(J.Get(J.Get(self, N.S, ref S[553]), N.lantern, ref S[554]))))) ? near_158(J.M(self, N.larkPos, ref S[555]), 30d) : t73), "Hey, it's Lark!", "Ember")));
}
if (J.Eq(lv_156, (Val)("mist"))) { return (Val)(e_157("lake", (Val)(!J.T(J.Get(s_153, N.heart2, ref S[556]))), "This was a lake? Where did it all go?", "Ember"));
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
public static Val Road_28_interact(Val self, Val p_166) { Val G_167 = default(Val);
G_167 = J.Get(self, N.G, ref S[557]);
if ((J.Eq(J.Get(self, N.larkAt, ref S[558]), J.Get(G_167, N.level, ref S[559])) && (J.N(J.M(p_166, N.distanceTo, ref S[562], J.M(self, N.larkPos, ref S[563]))) < 3.4d))) { return J.O(L13, "<span class=\"btn x\">X</span> Talk to Lark", J.F0((_51) => J.M(self, N.talk, ref S[564])));
}
if ((!J.Eq(J.Get(G_167, N.level, ref S[565]), (Val)("home")) || (Lib.Hypot((J.Xn(p_166, ref S[572]) - J.Xn(J.Get(self, N.door, ref S[573]), ref S[574])), (J.Zn(p_166, ref S[575]) - J.Zn(J.Get(self, N.door, ref S[576]), ref S[577]))) > 2.6d))) { return Val.Null;
}
if ((J.N(J.M(self, N.waiting, ref S[579])) > 0d)) { return J.O(L13, string.Concat("<span class=\"btn x\">X</span> Put ", ((J.N(J.M(self, N.waiting, ref S[581])) > 1d) ? "the pieces" : "the piece"), " in the lighthouse"), J.F0((_52) => J.M(self, N.place, ref S[582], J.F0((_53) => J.M(self, N.after, ref S[583])))));
}
if (J.Eq(J.Get(J.Get(self, N.S, ref S[584]), N.lantern, ref S[585]), (Val)(1d))) { return J.O(L13, "<span class=\"btn x\">X</span> Hang up Lark's lantern", J.F0((_54) => { _ = J.Set(J.Get(self, N.S, ref S[587]), N.lantern, ref S[588], 2d);
_ = J.Set(J.Get(self, N.spare, ref S[590]), N.visible, ref S[591], true);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.Get(J.Get(self, N.spare, ref S[592]), N.position, ref S[593]), J.O(L7, 40d, 14674687d, 4d, 1d, 0.4d));
_ = J.M(G_167, N.save, ref S[594]);
_ = J.M(J.Get(G_167, N.ui, ref S[595]), N.call, ref S[596], "Sable", "That's a nice one. It looks right up there.", 5d);
return default(Val);
}));
}
return Val.Null;
}
public static Val Road_28_after(Val self) { Val q_168 = J.M(J.Get(J.Get(self, N.G, ref S[597]), N.atlas, ref S[598]), N.next, ref S[599]);
if (J.T(q_168)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[600]), N.ui, ref S[601]), N.objective, ref S[602], J.Get(q_168, N.t, ref S[603]), 12d);
}
return default(Val);
}
public static Val Road_28_update(Val self, Val dt_169) { Val s_171 = default(Val);
_ = J.Set(self, N.t, ref S[605], J.Add(J.Get(self, N.t, ref S[604]), dt_169));
Val G_170 = J.Get(self, N.G, ref S[606]);
s_171 = J.Get(G_170, N.state, ref S[607]);
Val p_172 = J.Get(J.Get(G_170, N.player, ref S[608]), N.pos, ref S[609]);
_ = J.M(self, N.where, ref S[610]);
_ = J.M(J.GetK(J.Get(self, N.lark, ref S[611]), J.Get(self, N.larkAt, ref S[612])), N.update, ref S[613], dt_169, G_170);
if (J.T(J.Get(self, N.placing, ref S[614]))) { _ = J.Set(J.Tmp(out Val t77, J.Get(J.Get(J.Get(J.Get(self, N.piece, ref S[615]), N.userData, ref S[616]), N.rock, ref S[617]), N.rotation, ref S[618])), N.y, ref S[620], (J.Yn(t77, ref S[619]) + (J.N(dt_169) * 2.4d)));
_ = J.M(self, N.placeStep, ref S[621], dt_169);
return default(Val);
}
if ((J.N(J.Get(self, N.show, ref S[623])) > 0d)) { _ = J.Set(self, N.show, ref S[625], (J.N(J.Get(self, N.show, ref S[624])) - J.N(dt_169)));
double k_174 = Lib.Min(1d, ((4.2d - J.N(J.Get(self, N.show, ref S[626]))) * 2d));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[627]), N.position, ref S[628]), N.set, ref S[629], J.X(p_172, ref S[630]), (((J.Yn(p_172, ref S[631]) + 2.2d) + (k_174 * 0.75d)) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[632])) * 2d)) * 0.06d)), J.Z(p_172, ref S[633]));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[634]), N.scale, ref S[635]), N.setScalar, ref S[636], (k_174 * 1.15d));
_ = J.Set(J.Tmp(out Val t78, J.Get(J.Get(J.Get(J.Get(self, N.piece, ref S[637]), N.userData, ref S[638]), N.rock, ref S[639]), N.rotation, ref S[640])), N.y, ref S[642], (J.Yn(t78, ref S[641]) + (J.N(dt_169) * 1.5d)));
if ((Lib.Random() < (J.N(dt_169) * 24d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.piece, ref S[643]), N.position, ref S[644]), J.O(L5, ((Lib.Random() - 0.5d) * 2d), 1d, ((Lib.Random() - 0.5d) * 2d)), J.O(L6, 16767370d, 0.9d, 0.3d));
}
if ((J.N(J.Get(self, N.show, ref S[646])) <= 0d)) { _ = J.Set(J.Get(self, N.piece, ref S[648]), N.visible, ref S[649], false);
_ = J.M(J.Get(G_170, N.ui, ref S[650]), N.objective, ref S[651], (J.T(J.Get(self, N.first, ref S[652])) ? "Take it home to Sable" : "Take it home to the lighthouse"), 10d);
_ = J.Set(self, N.first, ref S[653], false);
}
return default(Val);
}
_ = J.Set(J.Get(self, N.beam, ref S[660]), N.visible, ref S[661], (J.Eq(J.Get(G_170, N.level, ref S[655]), (Val)("home")) && ((J.N(J.M(self, N.waiting, ref S[657])) > 0d) || J.Eq(J.Get(J.Get(self, N.S, ref S[658]), N.lantern, ref S[659]), (Val)(1d)))));
if (J.Eq(J.Get(G_170, N.mode, ref S[662]), (Val)("title"))) { return default(Val);
}
Val q_173 = J.M(PIECES_20, N.find, ref S[663], J.F1((_57, x_175) => (J.T(out Val t82, (Val)(!J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[664]), N.got, ref S[665]), J.Get(x_175, N.id, ref S[666]))))) ? J.M(x_175, N.has, ref S[667], s_171) : t82)));
if ((J.T(q_173) && J.T(J.M(self, N.quiet, ref S[668])))) { if ((J.N(J.Set(self, N.quietT, ref S[672], J.Add(J.Get(self, N.quietT, ref S[671]), dt_169))) > 3d)) { _ = J.Set(self, N.quietT, ref S[673], 0d);
_ = J.M(self, N.gain, ref S[674], q_173);
}
} else { _ = J.Set(self, N.quietT, ref S[675], 0d);
}
_ = J.M(self, N.restStep, ref S[676], dt_169);
_ = J.M(self, N.passing, ref S[677], dt_169);
return default(Val);
}
public static Val hasPiece_22(Val s_43, Val q_44) => (J.T(out Val t83, J.M(q_44, N.has, ref S[678], s_43)) ? t83 : (Val)(!!J.T((J.NN(out Val t85, J.Get(s_43, N.road, ref S[679])) && J.NN(out Val t84, J.Get(t85, N.had, ref S[680])) ? J.GetK(t84, J.Get(q_44, N.id, ref S[681])) : default(Val)))));
public static double piecesOf_23(Val s_45) => Lib.Min(J.Len(PIECES_20), J.N(J.Add((Val)(J.Len(J.M(PIECES_20, N.filter, ref S[682], J.F1((_60, q_46) => hasPiece_22(s_45, q_46))))), (J.T(out Val t86, (J.NN(out Val t87, J.Get(s_45, N.road, ref S[683])) ? J.Get(t87, N.test, ref S[684]) : default(Val))) ? t86 : (Val)(0d)))));
public static string sunIcon_24(Val n_47, string size_48) { double N_50 = default(double);
string h_49 = "";
N_50 = J.Len(PIECES_20);
string at_51(double r_52, double k_53) { double a_54 = (((k_53 / N_50) * 6.28318d) - 1.5708d);
return string.Concat(J.S(J.M((Val)((12d + (Lib.Cos(a_54) * r_52))), N.toFixed, ref S[685], 2d)), " ", J.S(J.M((Val)((12d + (Lib.Sin(a_54) * r_52))), N.toFixed, ref S[686], 2d)));
}
{ double i_55 = 0d;
for (; (i_55 < N_50); i_55++) { { _ = (h_49 += string.Concat(new string[] { "<path d=\"M", at_51(3.2d, (i_55 + 0.14d)), " L", at_51(11d, (i_55 + 0.09d)), " L", at_51(11.4d, (i_55 + 0.5d)), " L", at_51(11d, (i_55 + 0.91d)), " L", at_51(3.2d, (i_55 + 0.86d)), " z\" fill=\"", ((i_55 < J.N(n_47)) ? "#ffc94d" : "rgba(160,170,200,.22)"), "\"/>" }));
} } }
return string.Concat(new string[] { "<svg viewBox=\"0 0 24 24\" style=\"width:", size_48, ";height:", size_48, "\">", h_49, "</svg>" });
}
public static Val chunk_25(double r_56, double seed_57) { Val g_58 = (Val)new Three.IcosahedronGeometry(1d, 1d);
Val p_59 = J.Get(J.Get(g_58, N.attributes, ref S[687]), N.position, ref S[688]);
Val col_60 = Lib.New_Float32Array((J.N(J.Get(p_59, N.count, ref S[689])) * 3d));
Val a_61 = (Val)new Three.Color(16751146d);
Val b_62 = (Val)new Three.Color(16773304d);
Val c_63 = (Val)new Three.Color();
double rough_64(double x_68, double y_69, double z_70) => (0.72d + (0.42d * Math.Abs(((Lib.Sin(((x_68 * 3.1d) + seed_57)) * Lib.Cos(((y_69 * 2.7d) + (seed_57 * 2d)))) + (0.5d * Lib.Sin(((z_70 * 4.3d) + (seed_57 * 3d))))))));
{ double i_71 = 0d;
for (; (i_71 < J.N(J.Get(p_59, N.count, ref S[691]))); i_71++) { { double x_72 = J.N(J.M(p_59, N.getX, ref S[692], i_71));
double y_73 = J.N(J.M(p_59, N.getY, ref S[693], i_71));
double z_74 = J.N(J.M(p_59, N.getZ, ref S[694], i_71));
double k_75 = (rough_64(x_72, y_73, z_74) * r_56);
_ = J.M(p_59, N.setXYZ, ref S[695], i_71, (x_72 * k_75), ((y_73 * k_75) * 1.25d), (z_74 * k_75));
} } }
{ double i_76 = 0d;
for (; (i_76 < J.N(J.Get(p_59, N.count, ref S[697]))); _ = (i_76 += 3d)) { { double k_77 = Math.Abs(Lib.Sin(((i_76 * 12.9d) + seed_57)));
_ = J.M(J.M(c_63, N.copy, ref S[698], a_61), N.lerp, ref S[699], b_62, k_77);
{ double j_78 = 0d;
for (; (j_78 < 3d); j_78++) { { _ = J.SetK(col_60, ((i_76 + j_78) * 3d), J.Get(c_63, N.r, ref S[700]));
_ = J.SetK(col_60, (((i_76 + j_78) * 3d) + 1d), J.Get(c_63, N.g, ref S[701]));
_ = J.SetK(col_60, (((i_76 + j_78) * 3d) + 2d), J.Get(c_63, N.b, ref S[702]));
} } }
} } }
_ = J.M(g_58, N.setAttribute, ref S[703], "color", (Val)new Three.BufferAttribute(col_60, 3d));
Val m_65 = (Val)new Three.Mesh(g_58, (Val)new Three.MeshBasicMaterial(J.O(L14, true, false)));
_ = J.Set(J.Get(m_65, N.userData, ref S[705]), N.crisp, ref S[706], true);
Val o_66 = (Val)new Three.Group();
_ = J.M(o_66, N.add, ref S[707], m_65);
Val gl_67 = M_fx.glowSprite_24((Val)(16758858d), (r_56 * 7d), 0.7d);
_ = J.M(o_66, N.add, ref S[708], gl_67);
_ = J.Set(J.Get(o_66, N.userData, ref S[710]), N.global, ref S[711], true);
_ = J.Set(J.Get(o_66, N.userData, ref S[713]), N.rock, ref S[714], m_65);
_ = J.Set(J.Get(o_66, N.userData, ref S[716]), N.glow, ref S[717], gl_67);
return o_66;
}
}
}

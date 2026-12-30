// Written by unity/tools/translate from src/road.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_road {
static readonly Site[] S = new Site[910];
static readonly Lit L0 = new Lit(N.id, N.name, N.has);
static readonly Lit L1 = new Lit(N.main, N.wick, N.mist, N.reed, N.gale, N.down, N.dusk);
static readonly Lit L2 = new Lit(N.mist, N.reed, N.gale, N.down, N.dusk);
static readonly Lit L3 = new Lit(N.tex);
static readonly Lit L4 = new Lit(N.t, N.n, N.done, N.first, N.a, N.lit);
static readonly Lit L5 = new Lit(N.pos, N.at, N.fov);
static readonly Lit L6 = new Lit(N.x, N.y, N.z);
static readonly Lit L7 = new Lit(N.color, N.life, N.size);
static readonly Lit L8 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L9 = new Lit(N.color);
static readonly Lit L10 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L11 = new Lit(N.pos, N.isle, N.lit, N.radius, N.gl, N.heal, N.kindle, N.update, N.beacon, N.lamp);
static readonly Lit L12 = new Lit(N.visible);
static readonly Lit L13 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L14 = new Lit(N.html, N.act);
static readonly Lit L15 = new Lit(N.vertexColors, N.fog);
public static Val PIECES_20;
public static Val LANDS_21;
public static Val LAMPS_28;
public static Val BESIDE_29;
public static double DOOR_30;
public static readonly Cls Road_31 = new Cls("Road");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; PIECES_20 = default(Val); LANDS_21 = default(Val); LAMPS_28 = default(Val); BESIDE_29 = default(Val); DOOR_30 = default(double); }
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
PIECES_20 = J.A(J.O(L0, "main", "Emberfall", J.F1((_1, s_32) => (Val)(!!J.T(J.Get(s_32, N.heart, ref S[0]))))), J.O(L0, "wick", "Highwick", J.F1((_2, s_33) => (Val)(!!J.T((J.NN(out Val t1, J.Get(s_33, N.wick, ref S[1])) ? J.Get(t1, N.gift, ref S[2]) : default(Val)))))), J.O(L0, "mist", "Mistmere", J.F1((_3, s_34) => (Val)(!!J.T(J.Get(s_34, N.heart2, ref S[3]))))), J.O(L0, "reed", "The Lantern Sea", J.F1((_4, s_35) => (Val)(!!J.T((J.NN(out Val t2, J.Get(s_35, N.reed, ref S[4])) ? J.Get(t2, N.eel, ref S[5]) : default(Val)))))), J.O(L0, "gale", "Galecrest", J.F1((_5, s_36) => (Val)(!!J.T(J.Get(s_36, N.heart4, ref S[6]))))), J.O(L0, "down", "The Long Downs", J.F1((_6, s_37) => (Val)(!!J.T((J.NN(out Val t3, J.Get(s_37, N.down, ref S[7])) ? J.Get(t3, N.mole, ref S[8]) : default(Val)))))), J.O(L0, "dusk", "Duskmoor", J.F1((_7, s_38) => (Val)(!!J.T(J.Get(s_38, N.heart5, ref S[9]))))), J.O(L0, "holl", "Hollin End", J.F1((_8, s_39) => (Val)(!!J.T((J.NN(out Val t4, J.Get(s_39, N.holl, ref S[10])) ? J.Get(t4, N.land, ref S[11]) : default(Val)))))), J.O(L0, "hush", "Hushpeak", J.F1((_9, s_40) => (Val)(!!J.T(J.Get(s_40, N.heart3, ref S[12]))))), J.O(L0, "fair", "Morrow Fair", J.F1((_10, s_41) => (Val)(!!J.T((J.NN(out Val t5, J.Get(s_41, N.fair, ref S[13])) ? J.Get(t5, N.big, ref S[14]) : default(Val)))))), J.O(L0, "cinder", "Cinderglass", J.F1((_11, s_42) => (Val)(!!J.T(J.Get(s_42, N.heart6, ref S[15]))))), J.O(L0, "rime", "Rimehollow", J.F1((_12, s_43) => (Val)(!!J.T(J.Get(s_43, N.heart10, ref S[16]))))), J.O(L0, "clock", "Clockroot", J.F1((_13, s_44) => (Val)(!!J.T(J.Get(s_44, N.heart11, ref S[17]))))), J.O(L0, "tide", "Tidewell", J.F1((_14, s_45) => (Val)(!!J.T(J.Get(s_45, N.heart12, ref S[18]))))));
LANDS_21 = J.A("wick", "reed", "down", "holl", "fair");
LAMPS_28 = J.O(L1, J.F0((_15) => M_world.P_147((Val)("main"), 4.5d, 41d, 0d)), J.F0((_16) => (Val)new Three.Vector3((J.Xn(M_world.WICK_117, ref S[19]) + 7d), 0d, (J.Zn(M_world.WICK_117, ref S[20]) + 70d))), J.F0((_17) => by_27("mist", (-38d), 0d, 3.8d, 3.9d)), J.F0((_18) => by_27("reed", (-112d), 5d, 3.8d, 3.9d)), J.F0((_19) => by_27("gale", 34d, 0d, (-4.1d), 3.7d)), J.F0((_20) => by_27("down", 126d, 6d, (-4.1d), 3.7d)), J.F0((_21) => by_27("dusk", 0d, (-35d), 3.8d, 3.9d)));
BESIDE_29 = J.O(L2, J.A(J.A("lark", "The lake used to come right up to where you're standing. I had wet boots for years.", "You look worn out. Sit down a minute. It's been gone this long, it can wait.")), J.A(J.A("lark", "There are four boats still out there. I leave this one burning a little brighter than the others. Just in case."), J.A("ember", "Just in case what?"), J.A("lark", "Just in case somebody's looking.")), J.A(J.A("lark", "You hear that?"), J.A("ember", "No."), J.A("lark", "Me neither. You used to have to shout up here. I never thought I'd miss it.")), J.A(J.A("lark", "I've put this lamp up four times. I come back in the morning and it's flat on the ground.", "I think one of those hills has ears."), J.A("ember", "Hills don't have ears!"), J.A("lark", "That's what I said.")), J.A(J.A("lark", "I don't like doing this one. You light it, and then you can see how much dark there is.", "Are you sleeping all right? You don't look like you're sleeping."), J.A("ember", "I sleep in a pocket!"), J.A("lark", "I was asking your friend.")));
DOOR_30 = 0.9d;
Road_31.Setup(default(Val));
Road_31.ctor = (Fn)J.F1(Road_31_ctor).o;
Road_31.Method(N.count, J.F0(Road_31_count));
Road_31.Method(N.got, J.F0(Road_31_got));
Road_31.Method(N.waiting, J.F0(Road_31_waiting));
Road_31.Method(N.next, J.F0(Road_31_next));
Road_31.Method(N.quiet, J.F0(Road_31_quiet));
Road_31.Method(N.gain, J.F1(Road_31_gain));
Road_31.Method(N.place, J.F1(Road_31_place));
Road_31.Method(N.placeStep, J.F1(Road_31_placeStep));
Road_31.Method(N.glow, J.F0(Road_31_glow));
Road_31.Getter(N.reach, J.F0(Road_31_get_reach));
Road_31.Method(N.post, J.F3(Road_31_post));
Road_31.Method(N.spawnAt, J.F1(Road_31_spawnAt));
Road_31.Method(N.restStep, J.F1(Road_31_restStep));
Road_31.Method(N.lantern, J.F1(Road_31_lantern));
Road_31.Method(N.where, J.F0(Road_31_where));
Road_31.Method(N.larkPos, J.F0(Road_31_larkPos));
Road_31.Method(N.talk, J.F0(Road_31_talk));
Road_31.Method(N.passing, J.F1(Road_31_passing));
Road_31.Method(N.fireAt, J.F0(Road_31_fireAt));
Road_31.Method(N.waterAt, J.F0(Road_31_waterAt));
Road_31.Method(N.gust, J.F0(Road_31_gust));
Road_31.Method(N.targets, J.F0(Road_31_targets));
Road_31.Method(N.solidHit, J.F0(Road_31_solidHit));
Road_31.Method(N.pound, J.F0(Road_31_pound));
Road_31.Method(N.interact, J.F1(Road_31_interact));
Road_31.Method(N.after, J.F0(Road_31_after));
Road_31.Method(N.update, J.F1(Road_31_update));
return default(Val);
}
public static Val Road_31_ctor(Val self, Val G_91) { _ = J.Set(self, N.G, ref S[21], G_91);
Val s_92 = J.Get(G_91, N.state, ref S[22]);
bool old_93 = (J.Len(J.Get(s_92, N.wisps, ref S[24])) > 0d);
Val S_94 = J.Set(self, N.S, ref S[27], J.Set(s_92, N.road, ref S[26], (Val)J.O0().Put(N.got, (Val)J.O0()).Put(N.placed, 0d).Put(N.rest, (Val)J.O0()).Put(N.lantern, 0d).Put(N.said, (Val)J.O0()).Spread((J.T(out Val t6, J.Get(s_92, N.road, ref S[25])) ? t6 : (Val)J.O0()))));
_ = J.Set(self, N.t, ref S[28], 0d);
_ = J.Set(self, N.quietT, ref S[29], 0d);
_ = J.Set(self, N.callT, ref S[30], 4d);
_ = J.Set(self, N.lamps, ref S[31], (Val)J.O0());
if (!J.T(J.Get(S_94, N.v, ref S[32]))) { _ = J.Set(S_94, N.v, ref S[33], 1d);
_ = J.Set(S_94, N.had, ref S[34], (Val)J.O0());
if (J.T(J.Get(s_92, N.sunEnd, ref S[35]))) { { Arr t7 = J.It(PIECES_20); for (int it7 = 0; it7 < t7.n; it7++) { Val q_98 = t7.a[it7];
{ _ = J.SetK(J.Get(S_94, N.had, ref S[38]), J.Get(q_98, N.id, ref S[37]), 1d);
} } }
}
{ Arr t9 = J.It(LANDS_21); for (int it9 = 0; it9 < t9.n; it9++) { Val id_99 = t9.a[it9];
{ if (J.T((J.NN(out Val t10, J.GetK(s_92, id_99)) ? J.Get(t10, N.open, ref S[39]) : default(Val)))) { _ = J.SetK(J.Get(S_94, N.had, ref S[41]), id_99, 1d);
}
} } }
{ Arr t12 = J.It(PIECES_20); for (int it12 = 0; it12 < t12.n; it12++) { Val q_100 = t12.a[it12];
{ if (J.T(hasPiece_22(s_92, q_100))) { _ = J.SetK(J.Get(S_94, N.got, ref S[44]), J.Get(q_100, N.id, ref S[43]), 1d);
}
} } }
_ = J.Set(S_94, N.placed, ref S[48], ((J.T(J.Get(s_92, N.lighthouse, ref S[45])) || J.T(J.Get(s_92, N.sunEnd, ref S[46]))) ? J.KeyN(J.Get(S_94, N.got, ref S[47])) : 0d));
double n_97 = J.KeyN((J.T(out Val t14, J.Get(s_92, N.shards, ref S[49])) ? t14 : (Val)J.O0()));
if (J.T(n_97)) { _ = J.Set(s_92, N.motes, ref S[51], J.Add(J.Get(s_92, N.motes, ref S[50]), (Val)((n_97 * 10d))));
}
_ = J.Set(s_92, N.shards, ref S[52], (Val)J.O0());
if (old_93) { _ = J.Set(J.Get(S_94, N.said, ref S[57]), N.main, ref S[58], J.Set(J.Get(S_94, N.said, ref S[55]), N.mist, ref S[56], 1d));
}
}
_ = J.Set(self, N.at, ref S[62], J.M(J.Get(J.Get(M_world.world_169, N.lighthouse, ref S[59]), N.position, ref S[60]), N.clone, ref S[61]));
_ = J.Set(self, N.top, ref S[68], J.M(J.M(J.Get(self, N.at, ref S[63]), N.clone, ref S[64]), N.setY, ref S[65], (J.Yn(J.Get(self, N.at, ref S[66]), ref S[67]) + 15.9d)));
_ = J.Set(self, N.door, ref S[72], J.M(J.M(J.Get(self, N.at, ref S[69]), N.clone, ref S[70]), N.add, ref S[71], (Val)new Three.Vector3((Lib.Sin(DOOR_30) * 5d), 0d, (Lib.Cos(DOOR_30) * 5d))));
_ = J.Set(J.Get(self, N.door, ref S[80]), N.y, ref S[81], M_world.groundAt_144(J.Xn(J.Get(self, N.door, ref S[74]), ref S[75]), J.Zn(J.Get(self, N.door, ref S[76]), ref S[77]), (J.Yn(J.Get(self, N.at, ref S[78]), ref S[79]) + 6d)));
_ = J.Set(self, N.piece, ref S[82], chunk_26(0.55d, 3d));
_ = J.Set(J.Get(self, N.piece, ref S[84]), N.visible, ref S[85], false);
_ = J.M(J.Get(G_91, N.scene, ref S[86]), N.add, ref S[87], J.Get(self, N.piece, ref S[88]));
_ = J.Set(self, N.beam, ref S[89], M_fx.lightBeam_29((Val)(16767370d), 16d, 0.8d));
_ = J.M(J.Get(J.Get(self, N.beam, ref S[90]), N.position, ref S[91]), N.copy, ref S[92], J.Get(self, N.door, ref S[93]));
_ = J.Set(J.Get(self, N.beam, ref S[95]), N.visible, ref S[96], false);
_ = J.Set(J.Get(J.Get(self, N.beam, ref S[99]), N.userData, ref S[100]), N.level, ref S[101], "home");
_ = J.M(J.Get(G_91, N.scene, ref S[102]), N.add, ref S[103], J.Get(self, N.beam, ref S[104]));
Val iron_95 = M_beasts.skin_7(J.O(L3, 4d));
{ Arr t21 = J.Walk(LAMPS_28); for (int it21 = 0; it21 < t21.n; it21++) { string id_101 = J.S(t21.a[it21]);
{ _ = J.SetK(J.Get(self, N.lamps, ref S[107]), id_101, J.M(self, N.post, ref S[106], id_101, J.CS(J.GetK(J.Tmp(out Val t23, LAMPS_28), id_101), t23), iron_95));
} } }
_ = J.Set(self, N.spare, ref S[109], J.M(self, N.lantern, ref S[108], iron_95));
_ = J.Set(J.Get(self, N.spare, ref S[112]), N.visible, ref S[113], J.Eq(J.Get(S_94, N.lantern, ref S[111]), (Val)(2d)));
_ = J.Set(self, N.beside, ref S[114], (Val)J.O0());
{ Arr t25 = J.Walk(LAMPS_28); for (int it25 = 0; it25 < t25.n; it25++) { string id_102 = J.S(t25.a[it25]);
{ Val L_103 = J.GetK(J.Get(self, N.lamps, ref S[115]), id_102);
Val pos_104 = J.SetK(J.Get(self, N.beside, ref S[120]), id_102, J.M(J.M(J.Get(L_103, N.pos, ref S[117]), N.clone, ref S[118]), N.add, ref S[119], (Val)new Three.Vector3(1.9d, 0d, 0.9d)));
_ = J.Set(pos_104, N.y, ref S[124], M_world.groundAt_144(J.Xn(pos_104, ref S[121]), J.Zn(pos_104, ref S[122]), (J.Yn(pos_104, ref S[123]) + 4d)));
} } }
Val lark_96 = J.Set(self, N.lark, ref S[128], J.New((Val)M_entities.Keeper_89, "v-lark", J.Get(J.Get(self, N.beside, ref S[125]), N.main, ref S[126]), J.Get(G_91, N.scene, ref S[127])));
_ = J.Set(lark_96, N.col, ref S[129], J.At(M_world.colliders_154, (J.Len(M_world.colliders_154) - 1d)));
_ = J.M(self, N.where, ref S[130]);
return default(Val);
}
public static Val Road_31_count(Val self) { return (Val)(piecesOf_23(J.Get(J.Get(self, N.G, ref S[131]), N.state, ref S[132])));
}
public static Val Road_31_got(Val self) { return (Val)(J.KeyN(J.Get(J.Get(self, N.S, ref S[133]), N.got, ref S[134])));
}
public static Val Road_31_waiting(Val self) { return (Val)(((J.T(J.Get(self, N.placing, ref S[135])) || (J.T((J.NN(out Val t27, J.Get(J.Get(self, N.G, ref S[136]), N.loss, ref S[137])) ? J.Get(J.Get(t27, N.S, ref S[138]), N.party, ref S[139]) : default(Val))) && !J.T(J.Get(J.Get(J.Get(self, N.G, ref S[140]), N.state, ref S[141]), N.sunEnd, ref S[142])))) ? 0d : (J.N(J.M(self, N.got, ref S[143])) - J.N(J.Get(J.Get(self, N.S, ref S[144]), N.placed, ref S[145])))));
}
public static Val Road_31_next(Val self) { return (J.T(out Val t28, J.M(PIECES_20, N.find, ref S[146], J.F1((_27, q_105) => (Val)(!J.T(hasPiece_22(J.Get(J.Get(self, N.G, ref S[147]), N.state, ref S[148]), q_105)))))) ? t28 : Val.Null);
}
public static Val Road_31_quiet(Val self) { Val G_106 = J.Get(self, N.G, ref S[149]);
Val pl_107 = J.Get(G_106, N.player, ref S[150]);
return (J.T(out Val t29, (J.T(out Val t30, (J.T(out Val t31, (J.T(out Val t32, (J.T(out Val t33, (J.T(out Val t34, (J.T(out Val t35, (J.T(out Val t36, (J.T(out Val t37, (Val)(((((((((J.Eq(J.Get(G_106, N.mode, ref S[151]), (Val)("play")) && !J.T(J.Get(G_106, N.cut, ref S[152]))) && !J.T(J.Get(G_106, N.celeb, ref S[153]))) && !J.T(J.Get(G_106, N.camView, ref S[154]))) && !J.T(J.Get(G_106, N.hang, ref S[155]))) && !J.T(J.Get(G_106, N.ferry, ref S[156]))) && !J.T(J.Get(J.Get(G_106, N.voyage, ref S[157]), N.travel, ref S[158]))) && !J.T(J.Get(J.Get(G_106, N.ray, ref S[159]), N.riding, ref S[160]))) && !J.T((J.NN(out Val t39, J.Get(G_106, N.balloon, ref S[161])) ? J.Get(t39, N.on, ref S[162]) : default(Val)))))) ? J.Get(pl_107, N.grounded, ref S[163]) : t37)) ? (Val)(!J.T((J.NN(out Val t40, J.Get(pl_107, N.standingOn, ref S[164])) ? J.Get(t40, N.vy, ref S[165]) : default(Val)))) : t36)) ? (Val)(!J.T(J.M(J.Get(G_106, N.ui, ref S[166]), N.dialogueActive, ref S[167]))) : t35)) ? (Val)(!J.T(J.Get(J.Get(J.Get(G_106, N.ui, ref S[168]), N.pause, ref S[169]), N.open, ref S[170]))) : t34)) ? (Val)(!J.T(J.M(G_106, N.waking, ref S[171]))) : t33)) ? (Val)(!J.T(J.Get(J.Get(G_106, N.guardians, ref S[172]), N.active, ref S[173]))) : t32)) ? (Val)(!J.T(J.Get(J.Get(G_106, N.lands, ref S[174]), N.boss, ref S[175]))) : t31)) ? (Val)(!J.T(J.Get(self, N.placing, ref S[176]))) : t30)) ? (Val)(!J.T(J.Get(self, N.playing, ref S[177]))) : t29);
}
public static Val Road_31_gain(Val self, Val q_108) { Val G_109 = J.Get(self, N.G, ref S[178]);
Val S_110 = J.Get(self, N.S, ref S[179]);
_ = J.SetK(J.Get(S_110, N.got, ref S[182]), J.Get(q_108, N.id, ref S[181]), 1d);
_ = J.Set(self, N.holding, ref S[183], false);
_ = J.M(J.Get(G_109, N.ui, ref S[184]), N.endCall, ref S[185]);
_ = J.Set(self, N.callT, ref S[186], 6d);
Val n_111 = J.M(self, N.count, ref S[187]);
_ = J.M(G_109, N.celebrate, ref S[188], "a piece of the sun", J.Get(q_108, N.name, ref S[189]), string.Concat(new string[] { sunIcon_25(n_111, "10vh"), "<br>", J.S(n_111), " of ", J.S(J.Len(PIECES_20)) }));
_ = J.Set(J.Get(G_109, N.celeb, ref S[191]), N.piece, ref S[192], true);
_ = J.Set(self, N.show, ref S[193], 4.2d);
_ = J.Set(J.Get(self, N.piece, ref S[195]), N.visible, ref S[196], true);
{ Arr t44 = J.Walk(J.Get(G_109, N.wisps, ref S[197])); for (int it44 = 0; it44 < t44.n; it44++) { string k_112 = J.S(t44.a[it44]);
{ if (J.T(J.Get(J.GetK(J.Get(G_109, N.wisps, ref S[198]), k_112), N.friend, ref S[199]))) { _ = J.Set(J.Get(J.GetK(J.Get(G_109, N.wisps, ref S[202]), k_112), N.obj, ref S[203]), N.visible, ref S[204], false);
}
} } }
_ = J.Set(self, N.first, ref S[205], J.Eq(n_111, (Val)(1d)));
_ = J.M(G_109, N.save, ref S[206]);
return default(Val);
}
public static Val Road_31_place(Val self, Val done_113) { Val G_114 = J.Get(self, N.G, ref S[207]);
Val pl_115 = J.Get(G_114, N.player, ref S[208]);
Val n_116 = J.M(self, N.waiting, ref S[209]);
if ((J.N(n_116) <= 0d)) { return default(Val);
}
_ = J.Set(self, N.placing, ref S[217], J.O(L4, 0d, n_116, done_113, !J.T(J.Get(J.Get(G_114, N.state, ref S[210]), N.lighthouse, ref S[211])), J.M(J.M(J.Get(pl_115, N.pos, ref S[212]), N.clone, ref S[213]), N.setY, ref S[214], (J.Yn(J.Get(pl_115, N.pos, ref S[215]), ref S[216]) + 2.6d)), 0d));
_ = J.Set(J.Get(self, N.piece, ref S[219]), N.visible, ref S[220], true);
_ = J.M(J.Get(G_114, N.ui, ref S[221]), N.showHud, ref S[222], false);
_ = J.M(J.Get(G_114, N.ui, ref S[223]), N.prompt, ref S[224], Val.Null);
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = J.M(pl_115, N.oneShot, ref S[225], "Spellcast_Raise", 1.4d);
double f_117 = Lib.Atan2((J.Xn(J.Get(self, N.at, ref S[226]), ref S[227]) - J.Xn(J.Get(pl_115, N.pos, ref S[228]), ref S[229])), (J.Zn(J.Get(self, N.at, ref S[230]), ref S[231]) - J.Zn(J.Get(pl_115, N.pos, ref S[232]), ref S[233])));
_ = J.Set(pl_115, N.yaw, ref S[234], f_117);
return default(Val);
}
public static Val Road_31_placeStep(Val self, Val dt_118) { Val Q_119 = J.Get(self, N.placing, ref S[235]);
Val G_120 = J.Get(self, N.G, ref S[236]);
Val s_121 = J.Get(G_120, N.state, ref S[237]);
Val d_122 = (Val)new Three.Vector3(Lib.Sin((DOOR_30 + 0.35d)), 0d, Lib.Cos((DOOR_30 + 0.35d)));
Val pos_123 = J.M(J.M(J.Get(self, N.at, ref S[238]), N.clone, ref S[239]), N.addScaledVector, ref S[240], d_122, 23d);
_ = J.Set(pos_123, N.y, ref S[245], Lib.Max((J.Yn(J.Get(self, N.at, ref S[241]), ref S[242]) + 5d), (M_world.groundAt_144(J.Xn(pos_123, ref S[243]), J.Zn(pos_123, ref S[244]), 30d) + 2d)));
_ = J.Set(Q_119, N.t, ref S[247], J.Add(J.Get(Q_119, N.t, ref S[246]), dt_118));
_ = J.Set(G_120, N.camView, ref S[254], J.O(L5, pos_123, J.M(J.M(J.Get(self, N.at, ref S[248]), N.clone, ref S[249]), N.setY, ref S[250], ((J.Yn(J.Get(self, N.at, ref S[251]), ref S[252]) + 8.6d) + (Lib.Min(1d, (J.N(J.Get(Q_119, N.t, ref S[253])) / 2.4d)) * 2d))), 52d));
if (!J.T(J.Get(Q_119, N.lit, ref S[255]))) { double k_124 = Lib.Min(1d, (J.N(J.Get(Q_119, N.t, ref S[256])) / 2.3d));
double e_125 = ((k_124 * k_124) * (3d - (2d * k_124)));
double w_126 = ((1d - e_125) * 5d);
_ = J.M(J.Get(J.Get(self, N.piece, ref S[257]), N.position, ref S[258]), N.lerpVectors, ref S[259], J.Get(Q_119, N.a, ref S[260]), J.Get(self, N.top, ref S[261]), e_125);
_ = J.Set(J.Tmp(out Val t47, J.Get(J.Get(self, N.piece, ref S[262]), N.position, ref S[263])), N.x, ref S[265], (J.Xn(t47, ref S[264]) + ((Lib.Sin((k_124 * 9d)) * w_126) * 0.45d)));
_ = J.Set(J.Tmp(out Val t48, J.Get(J.Get(self, N.piece, ref S[266]), N.position, ref S[267])), N.z, ref S[269], (J.Zn(t48, ref S[268]) + (((Lib.Cos((k_124 * 9d)) * w_126) * 0.45d) - ((1d - e_125) * 2.2d))));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[270]), N.scale, ref S[271]), N.setScalar, ref S[272], 1.4d);
if ((Lib.Random() < (J.N(dt_118) * 50d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.piece, ref S[273]), N.position, ref S[274]), J.O(L6, 0d, 0.6d, 0d), J.O(L7, 16762976d, 1d, 0.4d));
}
if ((k_124 == 1d)) { _ = J.Set(Q_119, N.lit, ref S[275], 1d);
_ = J.Set(J.Get(self, N.piece, ref S[277]), N.visible, ref S[278], false);
_ = J.Set(J.Tmp(out Val t50, J.Get(self, N.S, ref S[279])), N.placed, ref S[282], J.Add(J.Get(t50, N.placed, ref S[280]), J.Get(Q_119, N.n, ref S[281])));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_input.rumble_8(0.9d, 0.7d, 500d);
_ = J.M(G_120, N.shake, ref S[283], 0.4d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[284]), J.O(L8, 130d, 16767370d, 14d, 1.6d, 0.8d));
if (J.T(J.Get(Q_119, N.first, ref S[285]))) { _ = J.Set(s_121, N.lighthouse, ref S[286], true);
_ = J.Set(s_121, N.maxHp, ref S[288], (J.Gn(s_121, N.maxHp, ref S[287]) + 1d));
_ = J.Set(J.Get(G_120, N.player, ref S[291]), N.maxHp, ref S[292], J.Get(s_121, N.maxHp, ref S[290]));
_ = J.Set(J.Get(G_120, N.player, ref S[295]), N.hp, ref S[296], J.Get(s_121, N.maxHp, ref S[294]));
_ = J.M(G_120, N.lightUp, ref S[297]);
}
_ = J.Set(G_120, N.lhGrow, ref S[298], 0.55d);
_ = J.M(self, N.glow, ref S[299]);
_ = J.M(J.Get(G_120, N.ui, ref S[300]), N.banner, ref S[301], (J.T(J.Get(Q_119, N.first, ref S[302])) ? "the lighthouse is lit" : "one more in the lighthouse"), string.Concat(J.S(J.Add(J.Get(J.Get(self, N.S, ref S[303]), N.placed, ref S[304]), (J.T(out Val t53, J.Get(J.Get(self, N.S, ref S[305]), N.test, ref S[306])) ? t53 : (Val)(0d)))), " of ", J.S(J.Len(PIECES_20))), (J.T(J.Get(Q_119, N.first, ref S[307])) ? "You feel stronger: one more heart" : ""));
_ = J.M(G_120, N.save, ref S[308]);
}
}
if ((J.N(J.Get(Q_119, N.t, ref S[310])) > 5.4d)) { _ = J.Set(self, N.placing, ref S[311], Val.Null);
_ = J.Set(G_120, N.camView, ref S[312], Val.Null);
_ = J.M(J.Get(G_120, N.ui, ref S[313]), N.showHud, ref S[314], true);
_ = J.M(G_120, N.snapCamera, ref S[315]);
if (J.T(J.Get(Q_119, N.done, ref S[316]))) { _ = J.M(Q_119, N.done, ref S[317]);
}
}
return default(Val);
}
public static Val Road_31_glow(Val self) { Val g_127 = J.Get(J.Get(self, N.G, ref S[318]), N.lampGlow, ref S[319]);
if (J.T(g_127)) { _ = J.M(J.Get(g_127, N.scale, ref S[320]), N.setScalar, ref S[321], (13d + (J.N(J.Get(J.Get(self, N.S, ref S[322]), N.placed, ref S[323])) * 1.4d)));
}
return default(Val);
}
public static Val Road_31_get_reach(Val self) { return (Val)((30d + (Lib.Max(1d, J.N(J.Get(J.Get(self, N.S, ref S[324]), N.placed, ref S[325]))) * 4d)));
}
public static Val Road_31_post(Val self, Val id_128, Val p_129, Val iron_130) { _ = J.Set(p_129, N.y, ref S[328], M_world.groundAt_144(J.Xn(p_129, ref S[326]), J.Zn(p_129, ref S[327]), 90d));
Val s_131 = J.New((Val)M_beasts.Sculpt_13);
double D_132 = 3948362d;
_ = J.M(s_131, N.add, ref S[329], M_beasts.tube_10(J.A(J.A(0d, (-0.4d), 0d), J.A(0d, 2.9d, 0d), J.A(0.12d, 3.35d, 0d), J.A(0.5d, 3.5d, 0d), J.A(0.85d, 3.3d, 0d)), J.A(0.09d, 0.075d, 0.06d, 0.05d, 0.045d), 8d, 22d, default(Val)), D_132);
_ = J.M(s_131, N.add, ref S[330], M_beasts.lathe_11(J.A(J.A(0.3d, (-0.2d)), J.A(0.26d, 0.12d), J.A(0.13d, 0.3d), J.A(0.09d, 0.5d)), Val.Null, 14d), 4869464d);
_ = J.M(s_131, N.add, ref S[331], M_beasts.lathe_11(J.A(J.A(0.02d, 0.34d), J.A(0.1d, 0.26d), J.A(0.3d, 0.1d), J.A(0.3d, 0.06d), J.A(0.2d, 0.05d)), Val.Null, 8d), D_132, J.A(0.85d, 2.92d, 0d));
_ = J.M(s_131, N.add, ref S[332], M_beasts.lathe_11(J.A(J.A(0.2d, (-0.5d)), J.A(0.24d, (-0.46d)), J.A(0.22d, (-0.4d)), J.A(0.02d, (-0.4d))), Val.Null, 8d), D_132, J.A(0.85d, 2.92d, 0d));
{ double i_137 = 0d;
for (; (i_137 < 4d); i_137++) { { double a_138 = ((i_137 * 1.5708d) + 0.785d);
_ = J.M(s_131, N.add, ref S[333], M_beasts.tube_10(J.A(J.A((0.85d + (Lib.Cos(a_138) * 0.2d)), 2.5d, (Lib.Sin(a_138) * 0.2d)), J.A((0.85d + (Lib.Cos(a_138) * 0.25d)), 3d, (Lib.Sin(a_138) * 0.25d))), J.A(0.02d, 0.02d), 5d, 0d, default(Val)), D_132);
} } }
Val g_133 = (Val)new Three.Group();
_ = J.M(s_131, N.mesh, ref S[334], iron_130, g_133);
Val lamp_134 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.15d, 12d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L9, 16773312d)));
_ = J.Set(J.Get(lamp_134, N.scale, ref S[336]), N.y, ref S[337], 1.35d);
_ = J.M(J.Get(lamp_134, N.position, ref S[338]), N.set, ref S[339], 0.85d, 2.72d, 0d);
_ = J.M(g_133, N.add, ref S[340], lamp_134);
Val gl_135 = M_fx.glowSprite_24((Val)(16761962d), 3.4d, 0.7d);
_ = J.M(J.Get(gl_135, N.position, ref S[341]), N.copy, ref S[342], J.Get(lamp_134, N.position, ref S[343]));
_ = J.M(g_133, N.add, ref S[344], gl_135);
_ = J.M(J.Get(g_133, N.position, ref S[345]), N.copy, ref S[346], p_129);
_ = J.Set(J.Get(g_133, N.userData, ref S[348]), N.level, ref S[349], id_128);
_ = J.M(J.Get(J.Get(self, N.G, ref S[350]), N.scene, ref S[351]), N.add, ref S[352], g_133);
_ = J.M(M_world.colliders_154, N.push, ref S[353], J.O(L10, J.X(p_129, ref S[354]), J.Z(p_129, ref S[355]), 0.35d, (J.Yn(p_129, ref S[356]) + 3d)));
Val L_136 = J.O(L11, p_129, id_128, true, 9d, gl_135, 0d, J.F0((self35) => { return default(Val);
}), J.F0((self36) => { return default(Val);
}), J.O(L12, false), lamp_134);
_ = J.M(J.Get(J.Get(self, N.G, ref S[357]), N.allLamps, ref S[358]), N.push, ref S[359], L_136);
return L_136;
}
public static Val Road_31_spawnAt(Val self, Val id_139) { Val L_140 = J.GetK(J.Get(self, N.lamps, ref S[360]), id_139);
return ((J.T(L_140) && J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[361]), N.rest, ref S[362]), id_139))) ? J.M(J.M(J.Get(L_140, N.pos, ref S[363]), N.clone, ref S[364]), N.add, ref S[365], (Val)new Three.Vector3(0.6d, 0d, 2.2d)) : Val.Null);
}
public static Val Road_31_restStep(Val self, Val dt_141) { Val G_142 = J.Get(self, N.G, ref S[366]);
Val pl_143 = J.Get(G_142, N.player, ref S[367]);
Val L_144 = J.GetK(J.Get(self, N.lamps, ref S[368]), J.Get(G_142, N.level, ref S[369]));
if ((!J.T(L_144) || !J.T(J.Get(L_144, N.lit, ref S[370])))) { return default(Val);
}
_ = J.M(J.Get(J.Get(L_144, N.gl, ref S[371]), N.scale, ref S[372]), N.setScalar, ref S[373], (3.4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[374])) * 7d)) * 0.12d)));
if ((((Lib.Hypot((J.Xn(J.Get(pl_143, N.pos, ref S[383]), ref S[384]) - J.Xn(J.Get(L_144, N.pos, ref S[385]), ref S[386])), (J.Zn(J.Get(pl_143, N.pos, ref S[387]), ref S[388]) - J.Zn(J.Get(L_144, N.pos, ref S[389]), ref S[390]))) > 3.6d) || (Math.Abs((J.Yn(J.Get(pl_143, N.pos, ref S[395]), ref S[396]) - J.Yn(J.Get(L_144, N.pos, ref S[397]), ref S[398]))) > 3d)) || !J.T(J.Get(pl_143, N.grounded, ref S[399])))) { _ = J.Set(L_144, N.heal, ref S[400], 0d);
return default(Val);
}
if (!J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[401]), N.rest, ref S[402]), J.Get(L_144, N.isle, ref S[403])))) { _ = J.SetK(J.Get(J.Get(self, N.S, ref S[407]), N.rest, ref S[408]), J.Get(L_144, N.isle, ref S[406]), 1d);
_ = M_audio.sfx_20((Val)("spark"), default(Val));
_ = J.M(G_142, N.hintOnce, ref S[409], "lamp", "Rest by a lamp to get your hearts back. If you faint, you'll wake up here.", 8d);
_ = J.M(G_142, N.save, ref S[410]);
}
if (((J.Gn(pl_143, N.hp, ref S[413]) < J.Gn(pl_143, N.maxHp, ref S[414])) && (J.N(J.Set(L_144, N.heal, ref S[418], J.Add(J.Get(L_144, N.heal, ref S[417]), dt_141))) > 1.3d))) { _ = J.Set(L_144, N.heal, ref S[419], 0d);
_ = J.Set(pl_143, N.hp, ref S[421], (J.Gn(pl_143, N.hp, ref S[420]) + 1d));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(pl_143, N.pos, ref S[422]), N.clone, ref S[423]), N.setY, ref S[424], (J.Yn(J.Get(pl_143, N.pos, ref S[425]), ref S[426]) + 1d)), J.O(L13, 14d, 16767370d, 2d, 0.9d, 0.3d, 2d));
}
return default(Val);
}
public static Val Road_31_lantern(Val self, Val iron_145) { Val s_146 = J.New((Val)M_beasts.Sculpt_13);
double D_147 = 9082024d;
Val g_148 = (Val)new Three.Group();
_ = J.M(s_146, N.add, ref S[427], M_beasts.tube_10(J.A(J.A(0d, 0.5d, (-1d)), J.A(0d, 0.55d, (-0.1d)), J.A(0d, 0.4d, 0d)), J.A(0.05d, 0.05d, 0.03d), 7d, 0d, default(Val)), 3948362d);
_ = J.M(s_146, N.add, ref S[428], M_beasts.lathe_11(J.A(J.A(0.02d, 0.42d), J.A(0.09d, 0.34d), J.A(0.27d, 0.16d), J.A(0.27d, 0.12d), J.A(0.18d, 0.1d)), Val.Null, 8d), D_147);
_ = J.M(s_146, N.add, ref S[429], M_beasts.lathe_11(J.A(J.A(0.18d, (-0.42d)), J.A(0.22d, (-0.38d)), J.A(0.2d, (-0.32d)), J.A(0.02d, (-0.32d))), Val.Null, 8d), D_147);
{ double i_151 = 0d;
for (; (i_151 < 4d); i_151++) { { double a_152 = ((i_151 * 1.5708d) + 0.785d);
_ = J.M(s_146, N.add, ref S[430], M_beasts.tube_10(J.A(J.A((Lib.Cos(a_152) * 0.19d), (-0.4d), (Lib.Sin(a_152) * 0.19d)), J.A((Lib.Cos(a_152) * 0.23d), 0.13d, (Lib.Sin(a_152) * 0.23d))), J.A(0.018d, 0.018d), 5d, 0d, default(Val)), D_147);
} } }
_ = J.M(s_146, N.mesh, ref S[431], iron_145, g_148);
Val l_149 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.13d, 12d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L9, 15266559d)));
_ = J.Set(J.Get(l_149, N.scale, ref S[433]), N.y, ref S[434], 1.4d);
_ = J.Set(J.Get(l_149, N.position, ref S[436]), N.y, ref S[437], (-0.12d));
_ = J.M(g_148, N.add, ref S[438], l_149);
Val gl_150 = M_fx.glowSprite_24((Val)(13624063d), 2.6d, 0.6d);
_ = J.Set(J.Get(gl_150, N.position, ref S[440]), N.y, ref S[441], (-0.12d));
_ = J.M(g_148, N.add, ref S[442], gl_150);
_ = J.M(J.M(J.Get(g_148, N.position, ref S[443]), N.copy, ref S[444], J.Get(self, N.at, ref S[445])), N.add, ref S[446], (Val)new Three.Vector3((Lib.Sin(DOOR_30) * 3.9d), 3.7d, (Lib.Cos(DOOR_30) * 3.9d)));
_ = J.Set(J.Get(g_148, N.rotation, ref S[448]), N.y, ref S[449], DOOR_30);
_ = J.Set(J.Get(g_148, N.userData, ref S[451]), N.level, ref S[452], "home");
_ = J.M(J.Get(J.Get(self, N.G, ref S[453]), N.scene, ref S[454]), N.add, ref S[455], g_148);
return g_148;
}
public static Val Road_31_where(Val self) { Val s_153 = default(Val);
s_153 = J.Get(J.Get(self, N.G, ref S[456]), N.state, ref S[457]);
bool dark_154 = !!J.T((J.NN(out Val t62, J.Get(J.Get(self, N.G, ref S[458]), N.loss, ref S[459])) ? J.M(t62, N.gone, ref S[460]) : default(Val)));
if (!J.Eq((Val)(dark_154), J.Get(self, N.dark, ref S[461]))) { _ = J.Set(self, N.dark, ref S[462], dark_154);
{ Arr t63 = J.Walk(J.Get(self, N.lamps, ref S[463])); for (int it63 = 0; it63 < t63.n; it63++) { string id_159 = J.S(t63.a[it63]);
{ Val L_160 = J.GetK(J.Get(self, N.lamps, ref S[464]), id_159);
_ = J.Set(L_160, N.lit, ref S[465], !dark_154);
_ = J.Set(J.Get(L_160, N.gl, ref S[467]), N.visible, ref S[468], !dark_154);
_ = J.Set(J.Get(L_160, N.lamp, ref S[470]), N.visible, ref S[471], !dark_154);
} } }
}
Val at_155 = (((J.T(J.Get(s_153, N.sunEnd, ref S[472])) || J.T((J.NN(out Val t66, J.Get(s_153, N.loss, ref S[473])) ? J.Get(t66, N.party, ref S[474]) : default(Val)))) || J.T((J.NN(out Val t67, J.Get(s_153, N.loss, ref S[475])) ? J.Get(t67, N.done, ref S[476]) : default(Val)))) ? (Val)("") : (!J.T((J.NN(out Val t68, J.Get(s_153, N.wick, ref S[477])) ? J.Get(t68, N.night, ref S[478]) : default(Val))) ? (Val)("main") : ((!J.T(J.Get(J.Get(self, N.S, ref S[479]), N.lantern, ref S[480])) && !J.T(J.Get(s_153, N.heart2, ref S[481]))) ? (Val)("wick") : (J.T(out Val t69, J.M(J.A("mist", "reed", "gale", "down"), N.find, ref S[482], J.F1((_41, id_161) => (Val)(!J.T(hasPiece_22(s_153, J.M(PIECES_20, N.find, ref S[483], J.F1((_42, q_162) => (Val)(J.Eq(J.Get(q_162, N.id, ref S[484]), id_161)))))))))) ? t69 : (Val)("dusk")))));
if (J.Eq(at_155, J.Get(self, N.larkAt, ref S[485]))) { return default(Val);
}
_ = J.Set(self, N.larkAt, ref S[486], at_155);
Val k_156 = J.Get(self, N.lark, ref S[487]);
double i_157 = J.N(J.M(M_world.colliders_154, N.indexOf, ref S[488], J.Get(k_156, N.col, ref S[489])));
if ((i_157 >= 0d)) { _ = J.M(M_world.colliders_154, N.splice, ref S[490], i_157, 1d);
}
_ = J.Set(J.Get(k_156, N.model, ref S[497]), N.visible, ref S[498], J.Set(J.Get(J.Get(k_156, N.flame, ref S[494]), N.g, ref S[495]), N.visible, ref S[496], !!J.T(at_155)));
if (!J.T(at_155)) { return default(Val);
}
Val p_158 = J.GetK(J.Get(self, N.beside, ref S[499]), at_155);
_ = J.M(J.Get(k_156, N.pos, ref S[500]), N.copy, ref S[501], p_158);
_ = J.M(J.Get(J.Get(k_156, N.model, ref S[502]), N.position, ref S[503]), N.copy, ref S[504], p_158);
_ = J.Set(k_156, N.met, ref S[505], false);
_ = J.Set(J.Get(k_156, N.col, ref S[508]), N.x, ref S[509], J.X(p_158, ref S[507]));
_ = J.Set(J.Get(k_156, N.col, ref S[512]), N.z, ref S[513], J.Z(p_158, ref S[511]));
_ = J.Set(J.Get(k_156, N.col, ref S[516]), N.top, ref S[517], (J.Yn(p_158, ref S[515]) + 2d));
_ = J.M(M_world.colliders_154, N.push, ref S[518], J.Get(k_156, N.col, ref S[519]));
{ Arr t75 = J.It(J.A(J.Get(k_156, N.model, ref S[520]), J.Get(J.Get(k_156, N.flame, ref S[521]), N.g, ref S[522]))); for (int it75 = 0; it75 < t75.n; it75++) { Val o_163 = t75.a[it75];
{ _ = J.Set(J.Get(o_163, N.userData, ref S[524]), N.level, ref S[525], at_155);
_ = M_levels.placeNew_13(o_163);
} } }
return default(Val);
}
public static Val Road_31_larkPos(Val self) { return J.Get(J.Get(self, N.lark, ref S[526]), N.pos, ref S[527]);
}
public static Val Road_31_talk(Val self) { Val G_164 = default(Val);
Val S_165 = default(Val);
G_164 = J.Get(self, N.G, ref S[528]);
S_165 = J.Get(self, N.S, ref S[529]);
Val D_166 = J.Get(S_165, N.said, ref S[530]);
Val say_167(Val list_171, Val done_172) => J.M(J.Get(G_164, N.story, ref S[531]), N.scene, ref S[532], list_171, done_172);
Val n_168 = J.Set(D_166, N.lark, ref S[534], J.Add((J.T(out Val t77, J.Get(D_166, N.lark, ref S[533])) ? t77 : (Val)(0d)), (Val)(1d)));
if (((!J.Eq(J.Get(self, N.larkAt, ref S[535]), (Val)("main")) && !J.T(J.Get(S_165, N.lantern, ref S[536]))) && J.T((J.NN(out Val t78, J.Get(J.Get(G_164, N.state, ref S[537]), N.wick, ref S[538])) ? J.Get(t78, N.night, ref S[539]) : default(Val))))) { return say_167(J.A(J.A("lark", "There you are. You held off the whole dark with one bonfire. I'd have paid to see that."), J.A("ember", "We're keeping the pieces in the lighthouse! All of them!"), J.A("lark", "Are you? Then you'll want a good lantern up there. I've got a spare.", "It's an old one, but it's never gone out on me.")), J.F0((_46) => { _ = J.Set(S_165, N.lantern, ref S[540], 1d);
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = J.M(J.Get(G_164, N.ui, ref S[541]), N.objective, ref S[542], "Hang Lark's lantern in the lighthouse at home", 9d);
_ = J.M(G_164, N.save, ref S[543]);
return default(Val);
}));
}
if (J.Eq(n_168, (Val)(1d))) { return say_167(J.A(J.A("lark", "You're new. I know everybody on this road.", "I'm Lark. I do the lamps. Somebody has to.", "Sit by one when you're tired. It'll put you right.", "How are you, though?"), J.A("ember", "We're great!"), J.A("lark", "I was asking your friend.")), default(Val));
}
if (J.Eq(n_168, (Val)(2d))) { return say_167(J.A(J.A("ember", "What happened to your hand?"), J.A("lark", "This? Old burn. I'm terrible with stoves.")), default(Val));
}
Val b_169 = J.GetK(BESIDE_29, J.Get(self, N.larkAt, ref S[544]));
if ((J.T(b_169) && !J.T(J.GetK(D_166, ("lk" + J.S(J.Get(self, N.larkAt, ref S[545]))))))) { _ = J.SetK(D_166, ("lk" + J.S(J.Get(self, N.larkAt, ref S[546]))), 1d);
_ = J.M(G_164, N.save, ref S[547]);
return say_167(b_169, default(Val));
}
Val more_170 = (!J.Eq(J.Get(self, N.larkAt, ref S[548]), (Val)("main")) ? J.A("Agnes tried to give me a pie. I said I'd just eaten.", "I'll be a few lamps ahead of you, most likely. I walk faster than I look.", "How's Bram? Did he ever turn around?") : J.A("This one was out for a year before anybody told me. Imagine that. A whole year, and everybody just walked past it in the dark.", "If you see a lamp that's lit, that was me. If you see one that isn't, I'm getting to it.", "You've got straw in your hair. No, other side."));
_ = J.M(J.Get(G_164, N.ui, ref S[549]), N.say, ref S[550], "Lark, the lamplighter", J.A(J.At(more_170, (J.N(n_168) % 3d))));
return default(Val);
}
public static Val Road_31_passing(Val self, Val dt_173) { Val G_174 = default(Val);
Val D_176 = default(Val);
Val p_177 = default(Val);
G_174 = J.Get(self, N.G, ref S[551]);
Val s_175 = J.Get(G_174, N.state, ref S[552]);
D_176 = J.Get(J.Get(self, N.S, ref S[553]), N.said, ref S[554]);
p_177 = J.Get(J.Get(G_174, N.player, ref S[555]), N.pos, ref S[556]);
Val lv_178 = J.Get(G_174, N.level, ref S[557]);
if (((((((((!J.T(J.M(J.Get(s_175, N.wisps, ref S[558]), N.includes, ref S[559], "ember")) || J.T(J.Get(G_174, N.cut, ref S[560]))) || J.T(J.Get(G_174, N.celeb, ref S[561]))) || J.T(J.Get(G_174, N.camView, ref S[562]))) || J.T(J.M(J.Get(G_174, N.ui, ref S[563]), N.dialogueActive, ref S[564]))) || J.T(J.Get(self, N.placing, ref S[565]))) || J.T(J.Get(J.Get(G_174, N.lands, ref S[566]), N.boss, ref S[567]))) || J.T(J.M(J.Get(G_174, N.ui, ref S[568]), N.calling, ref S[569]))) || (J.Set(self, N.callT, ref S[573], (J.N(J.Get(self, N.callT, ref S[572])) - J.N(dt_173))) > 0d))) { return default(Val);
}
_ = J.Set(self, N.callT, ref S[574], 0.5d);
bool e_179(string k_185, Val on_186, string text_187, string who_188) { if ((J.T(J.GetK(D_176, k_185)) || !J.T(on_186))) { return false;
}
_ = J.SetK(D_176, k_185, 1d);
_ = J.Set(self, N.callT, ref S[575], 7d);
_ = J.M(J.Get(G_174, N.ui, ref S[576]), N.call, ref S[577], who_188, text_187);
_ = M_audio.sfx_20((Val)("talk"), default(Val));
_ = J.M(G_174, N.save, ref S[578]);
return true;
}
Val near_180(Val q_189, double r_190) => (J.T(out Val t79, q_189) ? (Val)((Lib.Hypot((J.Xn(q_189, ref S[583]) - J.Xn(p_177, ref S[584])), (J.Zn(q_189, ref S[585]) - J.Zn(p_177, ref S[586]))) < r_190)) : t79);
if (J.Eq(lv_178, (Val)("home"))) { return (Val)((e_179("door", (J.T(out Val t81, (Val)((J.N(J.M(self, N.waiting, ref S[588])) > 0d))) ? J.Get(s_175, N.lighthouse, ref S[589]) : t81), "Hurry up, let's get it inside! It's heavy! Not for me, I'm not carrying it.", "Ember") || e_179("bigger", (Val)(J.Eq(J.Get(J.Get(self, N.S, ref S[590]), N.placed, ref S[591]), (Val)(2d))), "The sun looks a little fatter. Does it look fatter to you?", "Ember")));
}
if (J.Eq(lv_178, (Val)("main"))) { return (Val)((((e_179("lark0", (J.T(out Val t83, (Val)((J.Eq(J.Get(self, N.larkAt, ref S[592]), (Val)("main")) && !J.T(J.Get(D_176, N.lark, ref S[593]))))) ? near_180(J.M(self, N.larkPos, ref S[594]), 9d) : t83), "Watch your step. I haven't got to that one yet.", "Somebody with a lamp") || e_179("up", (Val)(((!J.T(J.Get(s_175, N.heart, ref S[595])) && (J.N(J.Get(J.Get(G_174, N.player, ref S[598]), N.lift, ref S[599])) > 7d)) && !J.T(J.Get(J.Get(G_174, N.player, ref S[600]), N.grounded, ref S[601])))), "We're flying! Is this flying? I think this is flying!", "Ember")) || e_179("see", (J.T(out Val t86, (Val)((!J.T(J.Get(s_175, N.heart, ref S[602])) && (J.Yn(p_177, ref S[606]) > (J.N(J.Get(J.Get(G_174, N.hot, ref S[607]), N.top, ref S[608])) - 26d))))) ? near_180(J.Get(J.Get(G_174, N.hot, ref S[609]), N.T, ref S[610]), 40d) : t86), "There's somebody up there. They're just sitting there.", "Ember")) || e_179("grass", (Val)(((!!J.T(J.Get(s_175, N.heart, ref S[611])) && J.Eq(J.Get(J.Get(G_174, N.hot, ref S[612]), N.stage, ref S[613]), (Val)(3d))) && J.Eq(J.Get(J.Get(J.Get(G_174, N.showpiece, ref S[614]), N.main, ref S[615]), N.busy, ref S[616]), (Val)(false)))), "Is grass always green? Nobody told me it was green!", "Ember")));
}
if (J.Eq(lv_178, (Val)("wick"))) { return (Val)((((e_179("here", (Val)(!J.T(J.Get(J.Get(s_175, N.wick, ref S[617]), N.open, ref S[618]))), "There's a piece here somewhere. Somebody has to know where. Is anybody home?", "Ember") || e_179("hide", (J.T(out Val t90, (Val)(!J.T(J.Get(J.Get(s_175, N.wick, ref S[619]), N.open, ref S[620])))) ? J.M(Lib.Object_keys(J.Get(J.Get(J.Get(G_174, N.lands, ref S[621]), N.wick, ref S[622]), N.said, ref S[623])), N.some, ref S[624], J.F1((_50, q_191) => J.M(q_191, N.startsWith, ref S[625], "no"))) : t90), "I just saw a curtain move. There are people in there!", "Ember")) || e_179("toast", (Val)((!!J.T(J.Get(J.Get(s_175, N.wick, ref S[626]), N.open, ref S[627])) && !J.T(J.Get(J.Get(s_175, N.wick, ref S[628]), N.night, ref S[629])))), "I like it here. It smells like toast.", "Ember")) || e_179("lark1", (J.T(out Val t92, (Val)((J.Eq(J.Get(self, N.larkAt, ref S[630]), (Val)("wick")) && !J.T(J.Get(J.Get(self, N.S, ref S[631]), N.lantern, ref S[632]))))) ? near_180(J.M(self, N.larkPos, ref S[633]), 30d) : t92), "Hey, it's Lark!", "Ember")));
}
if (J.Eq(lv_178, (Val)("mist"))) { return (Val)(((e_179("lake", (Val)(!J.T(J.Get(s_175, N.heart2, ref S[634]))), "This was a lake? Where did it all go?", "Ember") || e_179("tide", (J.T(out Val t95, (Val)(!J.T(J.Get(s_175, N.heart2, ref S[635])))) ? J.M(J.Get(s_175, N.wisps, ref S[636]), N.includes, ref S[637], "tide") : t95), "It says it's only a drip. The rest of it is stuck up there, behind our piece!", "Ember")) || e_179("cork", (Val)(((!J.T(J.Get(s_175, N.heart2, ref S[638])) && J.Eq(J.Get(J.Get(G_174, N.surf, ref S[639]), N.stage, ref S[640]), (Val)(0d))) && (J.N(J.M(p_177, N.distanceTo, ref S[644], J.Get(J.Get(G_174, N.surf, ref S[645]), N.cis, ref S[646]))) < 26d))), "I can see it! It's jammed in the spring like a cork!", "Ember")));
}
if (J.Eq(lv_178, (Val)("gale"))) { return (Val)((((e_179("bell", (Val)(!J.T(J.Get(s_175, N.heart4, ref S[647]))), "What's a bell? Is it a loud thing? I hope it's a loud thing.", "Ember") || e_179("peal", (Val)((!J.T(J.Get(s_175, N.heart4, ref S[648])) && (J.Len(J.Get(J.Get(G_174, N.peal, ref S[649]), N.chain, ref S[650])) == 5d))), "Don't touch the ground! Don't touch the ground!", "Ember")) || e_179("answer", (Val)((((!!J.T(J.Get(s_175, N.heart4, ref S[651])) && J.Eq(J.Get(J.Get(G_174, N.peal, ref S[652]), N.stage, ref S[653]), (Val)(3d))) && !J.T(J.Get(J.Get(J.Get(G_174, N.showpiece, ref S[654]), N.gale, ref S[655]), N.busy, ref S[656]))) && !!J.T(J.Get(J.Get(J.Get(self, N.S, ref S[657]), N.got, ref S[658]), N.gale, ref S[659])))), "Hello? Is anybody there?", "Somebody, a long way off")) || e_179("answer2", (Val)(!!J.T(J.Get(D_176, N.answer, ref S[660]))), "Somebody answered! It came from the hills, out west!", "Ember")));
}
Val kd_181 = J.Get(J.Get(J.Get(G_174, N.kin, ref S[661]), N.a, ref S[662]), N.dusk, ref S[663]);
Val R_182 = (J.T(out Val t100, J.Get(s_175, N.reed, ref S[664])) ? t100 : (Val)J.O0());
Val W_183 = (J.T(out Val t101, J.Get(s_175, N.down, ref S[665])) ? t101 : (Val)J.O0());
Val H_184 = (J.T(out Val t102, J.Get(s_175, N.holl, ref S[666])) ? t102 : (Val)J.O0());
if (J.Eq(lv_178, (Val)("dusk"))) { return (Val)(((e_179("dark", (Val)(!J.T(J.Get(s_175, N.heart5, ref S[667]))), "It's really dark here. I'm not scared. Are you scared?", "Ember") || e_179("race", (J.T(out Val t104, (J.T(out Val t105, (Val)(!J.T(J.Get(s_175, N.heart5, ref S[668])))) ? (J.NN(out Val t106, kd_181) ? J.Get(t106, N.run, ref S[669]) : default(Val)) : t105)) ? (Val)((J.Len(J.Get(kd_181, N.bag, ref S[671])) > 1d)) : t104), "Moss is taking all our lights! Go bump into Moss!", "Ember")) || e_179("one", J.Get(J.Get(G_174, N.glim, ref S[672]), N.one, ref S[673]), "They're one piece again! It was one piece the whole time!", "Ember")));
}
if (J.Eq(lv_178, (Val)("reed"))) { return (Val)(((e_179("sea", (Val)(!J.T(J.Get(R_182, N.open, ref S[674]))), "That's a lot of water. I think that's too much water.", "Ember") || e_179("goat", (J.T(out Val t108, (Val)(!J.T(J.Get(R_182, N.open, ref S[675])))) ? J.M(J.Get(J.Get(J.Get(G_174, N.lands, ref S[676]), N.reed, ref S[677]), N.chain, ref S[678]), N.some, ref S[679], J.F1((_51, q_192) => (Val)(J.Eq(J.Get(q_192, N.i, ref S[680]), (Val)(3d))))) : t108), "There's a goat on that one! Hi, goat!", "Ember")) || e_179("lamp", (Val)(((!!J.T(J.Get(R_182, N.open, ref S[681])) && !J.T(J.Get(R_182, N.eel, ref S[682]))) && !J.T(J.Get(J.Get(J.Get(J.Get(G_174, N.lands, ref S[683]), N.reed, ref S[684]), N.far, ref S[685]), N.lit, ref S[686])))), "Our piece is in that lamp! I can see it from here!", "Ember")));
}
if (J.Eq(lv_178, (Val)("down"))) { return (Val)(((e_179("hill", (Val)(!J.T(J.Get(W_183, N.hare, ref S[687]))), "That hill's breathing. Do hills breathe?", "Ember") || e_179("voice", (Val)((!!J.T(J.Get(W_183, N.hare, ref S[688])) && !J.T(J.Get(W_183, N.open, ref S[689])))), "It's only a voice! Where's the rest of her?", "Ember")) || e_179("feet", (Val)((!!J.T(J.Get(W_183, N.open, ref S[690])) && !J.T(J.Get(W_183, N.mole, ref S[691])))), "It's using our piece as a foot warmer? That's so rude!", "Ember")));
}
if (J.Eq(lv_178, (Val)("holl"))) { return (Val)(((e_179("fog", (Val)(!J.T(J.Get(H_184, N.lit, ref S[692]))), "I don't like that fog. Can we stay up high?", "Ember") || e_179("knees", (J.T(out Val t114, (Val)((!!J.T(J.Get(H_184, N.lit, ref S[693])) && !J.T(J.Get(H_184, N.land, ref S[694]))))) ? J.M(J.Get(J.Get(J.Get(G_174, N.lands, ref S[695]), N.holl, ref S[696]), N.houses, ref S[697]), N.some, ref S[698], J.F1((_52, h_193) => J.Get(h_193, N.on, ref S[699]))) : t114), "We're wearing a house!", "Ember")) || e_179("well", (Val)((!!J.T(J.Get(H_184, N.land, ref S[700])) && !J.T(J.Get(H_184, N.open, ref S[701])))), "Look, down by the well! There's somebody sitting there!", "Ember")));
}
return (Val)(false);
}
public static Val Road_31_fireAt(Val self) { return (Val)(false);
}
public static Val Road_31_waterAt(Val self) { return (Val)(false);
}
public static Val Road_31_gust(Val self) { return default(Val);
}
public static Val Road_31_targets(Val self) { return default(Val);
}
public static Val Road_31_solidHit(Val self) { return (Val)(false);
}
public static Val Road_31_pound(Val self) { return default(Val);
}
public static Val Road_31_interact(Val self, Val p_194) { Val G_195 = default(Val);
G_195 = J.Get(self, N.G, ref S[702]);
if ((J.Eq(J.Get(self, N.larkAt, ref S[703]), J.Get(G_195, N.level, ref S[704])) && (J.N(J.M(p_194, N.distanceTo, ref S[707], J.M(self, N.larkPos, ref S[708]))) < 3.4d))) { return J.O(L14, "<span class=\"btn x\">X</span> Talk to Lark", J.F0((_60) => J.M(self, N.talk, ref S[709])));
}
if ((!J.Eq(J.Get(G_195, N.level, ref S[710]), (Val)("home")) || (Lib.Hypot((J.Xn(p_194, ref S[717]) - J.Xn(J.Get(self, N.door, ref S[718]), ref S[719])), (J.Zn(p_194, ref S[720]) - J.Zn(J.Get(self, N.door, ref S[721]), ref S[722]))) > 2.6d))) { return Val.Null;
}
if ((J.N(J.M(self, N.waiting, ref S[724])) > 0d)) { return J.O(L14, string.Concat("<span class=\"btn x\">X</span> Put ", ((J.N(J.M(self, N.waiting, ref S[726])) > 1d) ? "the pieces" : "the piece"), " in the lighthouse"), J.F0((_61) => J.M(self, N.place, ref S[727], J.F0((_62) => J.M(self, N.after, ref S[728])))));
}
if (J.Eq(J.Get(J.Get(self, N.S, ref S[729]), N.lantern, ref S[730]), (Val)(1d))) { return J.O(L14, "<span class=\"btn x\">X</span> Hang up Lark's lantern", J.F0((_63) => { _ = J.Set(J.Get(self, N.S, ref S[732]), N.lantern, ref S[733], 2d);
_ = J.Set(J.Get(self, N.spare, ref S[735]), N.visible, ref S[736], true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(self, N.spare, ref S[737]), N.position, ref S[738]), J.O(L8, 40d, 14674687d, 4d, 1d, 0.4d));
_ = J.M(G_195, N.save, ref S[739]);
_ = J.M(J.Get(G_195, N.ui, ref S[740]), N.call, ref S[741], "Sable", "That's a nice one. It looks right up there.", 5d);
return default(Val);
}));
}
return Val.Null;
}
public static Val Road_31_after(Val self) { Val q_196 = J.M(J.Get(J.Get(self, N.G, ref S[742]), N.atlas, ref S[743]), N.next, ref S[744]);
if (J.T(q_196)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[745]), N.ui, ref S[746]), N.objective, ref S[747], J.Get(q_196, N.t, ref S[748]), 12d);
}
return default(Val);
}
public static Val Road_31_update(Val self, Val dt_197) { Val s_199 = default(Val);
_ = J.Set(self, N.t, ref S[750], J.Add(J.Get(self, N.t, ref S[749]), dt_197));
Val G_198 = J.Get(self, N.G, ref S[751]);
s_199 = J.Get(G_198, N.state, ref S[752]);
Val p_200 = J.Get(J.Get(G_198, N.player, ref S[753]), N.pos, ref S[754]);
_ = J.M(self, N.where, ref S[755]);
if (J.Eq(J.Get(self, N.larkAt, ref S[756]), J.Get(G_198, N.level, ref S[757]))) { _ = J.M(J.Get(self, N.lark, ref S[758]), N.update, ref S[759], dt_197, G_198);
}
if (J.T(J.Get(self, N.placing, ref S[760]))) { _ = J.Set(J.Tmp(out Val t119, J.Get(J.Get(J.Get(J.Get(self, N.piece, ref S[761]), N.userData, ref S[762]), N.rock, ref S[763]), N.rotation, ref S[764])), N.y, ref S[766], (J.Yn(t119, ref S[765]) + (J.N(dt_197) * 2.4d)));
_ = J.M(self, N.placeStep, ref S[767], dt_197);
return default(Val);
}
if ((J.N(J.Get(self, N.show, ref S[769])) > 0d)) { _ = J.Set(self, N.show, ref S[771], (J.N(J.Get(self, N.show, ref S[770])) - J.N(dt_197)));
double k_202 = Lib.Min(1d, ((4.2d - J.N(J.Get(self, N.show, ref S[772]))) * 2d));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[773]), N.position, ref S[774]), N.set, ref S[775], J.X(p_200, ref S[776]), (((J.Yn(p_200, ref S[777]) + 2.2d) + (k_202 * 0.75d)) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[778])) * 2d)) * 0.06d)), J.Z(p_200, ref S[779]));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[780]), N.scale, ref S[781]), N.setScalar, ref S[782], (k_202 * 1.15d));
_ = J.Set(J.Tmp(out Val t120, J.Get(J.Get(J.Get(J.Get(self, N.piece, ref S[783]), N.userData, ref S[784]), N.rock, ref S[785]), N.rotation, ref S[786])), N.y, ref S[788], (J.Yn(t120, ref S[787]) + (J.N(dt_197) * 1.5d)));
if ((Lib.Random() < (J.N(dt_197) * 24d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.piece, ref S[789]), N.position, ref S[790]), J.O(L6, ((Lib.Random() - 0.5d) * 2d), 1d, ((Lib.Random() - 0.5d) * 2d)), J.O(L7, 16767370d, 0.9d, 0.3d));
}
if ((J.N(J.Get(self, N.show, ref S[792])) <= 0d)) { _ = J.Set(J.Get(self, N.piece, ref S[794]), N.visible, ref S[795], false);
{ Arr t122 = J.Walk(J.Get(G_198, N.wisps, ref S[796])); for (int it122 = 0; it122 < t122.n; it122++) { string k_203 = J.S(t122.a[it122]);
{ if (J.T(J.Get(J.GetK(J.Get(G_198, N.wisps, ref S[797]), k_203), N.friend, ref S[798]))) { _ = J.Set(J.Get(J.GetK(J.Get(G_198, N.wisps, ref S[801]), k_203), N.obj, ref S[802]), N.visible, ref S[803], true);
}
} } }
_ = J.M(J.Get(G_198, N.ui, ref S[804]), N.objective, ref S[805], (J.T(J.Get(self, N.first, ref S[806])) ? "Take it home to Sable" : "Take it home to the lighthouse"), 10d);
_ = J.Set(self, N.first, ref S[807], false);
}
return default(Val);
}
if ((J.T(J.Get(self, N.holding, ref S[808])) && !J.Eq(J.Get(G_198, N.mode, ref S[809]), (Val)("title")))) { Val pv_204 = J.Get(J.Get(G_198, N.player, ref S[810]), N.vel, ref S[811]);
_ = J.Set(J.Get(self, N.piece, ref S[813]), N.visible, ref S[814], true);
_ = J.M(J.Get(J.Get(self, N.piece, ref S[815]), N.position, ref S[816]), N.set, ref S[817], (J.Xn(p_200, ref S[818]) - (J.Xn(pv_204, ref S[819]) * 0.02d)), (J.Yn(p_200, ref S[820]) + 2.6d), (J.Zn(p_200, ref S[821]) - (J.Zn(pv_204, ref S[822]) * 0.02d)));
_ = J.M(J.Get(J.Get(self, N.piece, ref S[823]), N.scale, ref S[824]), N.setScalar, ref S[825], 1.15d);
_ = J.Set(J.Tmp(out Val t125, J.Get(J.Get(J.Get(J.Get(self, N.piece, ref S[826]), N.userData, ref S[827]), N.rock, ref S[828]), N.rotation, ref S[829])), N.y, ref S[831], (J.Yn(t125, ref S[830]) + (J.N(dt_197) * 2d)));
if ((Lib.Random() < (J.N(dt_197) * 40d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.piece, ref S[832]), N.position, ref S[833]), J.O(L6, (((-J.Xn(pv_204, ref S[834])) * 0.2d) + ((Lib.Random() - 0.5d) * 2d)), 1d, (((-J.Zn(pv_204, ref S[835])) * 0.2d) + ((Lib.Random() - 0.5d) * 2d))), J.O(L7, 16767370d, 0.8d, 0.4d));
}
}
_ = J.Set(J.Get(self, N.beam, ref S[842]), N.visible, ref S[843], (J.Eq(J.Get(G_198, N.level, ref S[837]), (Val)("home")) && ((J.N(J.M(self, N.waiting, ref S[839])) > 0d) || J.Eq(J.Get(J.Get(self, N.S, ref S[840]), N.lantern, ref S[841]), (Val)(1d)))));
if (J.Eq(J.Get(G_198, N.mode, ref S[844]), (Val)("title"))) { return default(Val);
}
Val q_201 = J.M(PIECES_20, N.find, ref S[845], J.F1((_66, x_205) => (J.T(out Val t128, (Val)(!J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[846]), N.got, ref S[847]), J.Get(x_205, N.id, ref S[848]))))) ? J.M(x_205, N.has, ref S[849], s_199) : t128)));
if ((J.T(q_201) && J.T(J.M(self, N.quiet, ref S[850])))) { if ((J.N(J.Set(self, N.quietT, ref S[854], J.Add(J.Get(self, N.quietT, ref S[853]), dt_197))) > 3d)) { _ = J.Set(self, N.quietT, ref S[855], 0d);
_ = J.M(self, N.gain, ref S[856], q_201);
}
} else { _ = J.Set(self, N.quietT, ref S[857], 0d);
}
_ = J.M(self, N.restStep, ref S[858], dt_197);
_ = J.M(self, N.passing, ref S[859], dt_197);
return default(Val);
}
public static Val hasPiece_22(Val s_46, Val q_47) => (J.T(out Val t129, J.M(q_47, N.has, ref S[860], s_46)) ? t129 : (Val)(!!J.T((J.NN(out Val t131, J.Get(s_46, N.road, ref S[861])) && J.NN(out Val t130, J.Get(t131, N.had, ref S[862])) ? J.GetK(t130, J.Get(q_47, N.id, ref S[863])) : default(Val)))));
public static double piecesOf_23(Val s_48) => Lib.Min(J.Len(PIECES_20), J.N(J.Add((Val)((J.Len(J.M(PIECES_20, N.filter, ref S[864], J.F1((_69, q_49) => hasPiece_22(s_48, q_49)))) - J.N((J.T(J.Get(s_48, N.sunEnd, ref S[865])) ? (Val)(0d) : (J.T(out Val t132, (J.NN(out Val t133, J.Get(s_48, N.loss, ref S[866])) ? (Val)(J.Len(J.Get(t133, N.taken, ref S[867]))) : default(Val))) ? t132 : (Val)(0d)))))), (J.T(out Val t134, (J.NN(out Val t135, J.Get(s_48, N.road, ref S[868])) ? J.Get(t135, N.test, ref S[869]) : default(Val))) ? t134 : (Val)(0d)))));
public static double foundOf_24(Val s_50) => Lib.Min(J.Len(PIECES_20), J.N(J.Add((Val)(J.Len(J.M(PIECES_20, N.filter, ref S[870], J.F1((_71, q_51) => hasPiece_22(s_50, q_51))))), (J.T(out Val t136, (J.NN(out Val t137, J.Get(s_50, N.road, ref S[871])) ? J.Get(t137, N.test, ref S[872]) : default(Val))) ? t136 : (Val)(0d)))));
public static string sunIcon_25(Val n_52, string size_53) { double N_55 = default(double);
string h_54 = "";
N_55 = J.Len(PIECES_20);
string at_56(double r_57, double k_58) { double a_59 = (((k_58 / N_55) * 6.28318d) - 1.5708d);
return string.Concat(J.S(J.M((Val)((12d + (Lib.Cos(a_59) * r_57))), N.toFixed, ref S[873], 2d)), " ", J.S(J.M((Val)((12d + (Lib.Sin(a_59) * r_57))), N.toFixed, ref S[874], 2d)));
}
{ double i_60 = 0d;
for (; (i_60 < (N_55 * 2d)); i_60++) { { _ = (h_54 += string.Concat((J.T(i_60) ? " L" : "<path d=\"M"), at_56(12d, (i_60 / 2d))));
} } }
_ = (h_54 += " z\" fill=\"rgba(18,16,34,.72)\"/>");
{ double i_61 = 0d;
for (; (i_61 < N_55); i_61++) { { _ = (h_54 += string.Concat(new string[] { "<path d=\"M", at_56(3.2d, (i_61 + 0.14d)), " L", at_56(11d, (i_61 + 0.09d)), " L", at_56(11.4d, (i_61 + 0.5d)), " L", at_56(11d, (i_61 + 0.91d)), " L", at_56(3.2d, (i_61 + 0.86d)), " z\" fill=\"", ((i_61 < J.N(n_52)) ? "#ffc94d" : "rgba(150,160,195,.4)"), "\"/>" }));
} } }
return string.Concat(new string[] { "<svg viewBox=\"0 0 24 24\" style=\"width:", size_53, ";height:", size_53, "\">", h_54, "</svg>" });
}
public static Val chunk_26(double r_62, Val p74_1) { Val seed_63 = J.Def(p74_1) ? p74_1 : (Val)(1d);
Val g_64 = (Val)new Three.IcosahedronGeometry(1d, 1d);
Val p_65 = J.Get(J.Get(g_64, N.attributes, ref S[875]), N.position, ref S[876]);
Val col_66 = Lib.New_Float32Array((J.N(J.Get(p_65, N.count, ref S[877])) * 3d));
Val a_67 = (Val)new Three.Color(16751146d);
Val b_68 = (Val)new Three.Color(16773304d);
Val c_69 = (Val)new Three.Color();
double rough_70(double x_74, double y_75, double z_76) => (0.72d + (0.42d * Math.Abs(((Lib.Sin(J.N(J.Add((Val)((x_74 * 3.1d)), seed_63))) * Lib.Cos(((y_75 * 2.7d) + (J.N(seed_63) * 2d)))) + (0.5d * Lib.Sin(((z_76 * 4.3d) + (J.N(seed_63) * 3d))))))));
{ double i_77 = 0d;
for (; (i_77 < J.N(J.Get(p_65, N.count, ref S[879]))); i_77++) { { double x_78 = J.N(J.M(p_65, N.getX, ref S[880], i_77));
double y_79 = J.N(J.M(p_65, N.getY, ref S[881], i_77));
double z_80 = J.N(J.M(p_65, N.getZ, ref S[882], i_77));
double k_81 = (rough_70(x_78, y_79, z_80) * r_62);
_ = J.M(p_65, N.setXYZ, ref S[883], i_77, (x_78 * k_81), ((y_79 * k_81) * 1.25d), (z_80 * k_81));
} } }
{ double i_82 = 0d;
for (; (i_82 < J.N(J.Get(p_65, N.count, ref S[885]))); _ = (i_82 += 3d)) { { double k_83 = Math.Abs(Lib.Sin(J.N(J.Add((Val)((i_82 * 12.9d)), seed_63))));
_ = J.M(J.M(c_69, N.copy, ref S[886], a_67), N.lerp, ref S[887], b_68, k_83);
{ double j_84 = 0d;
for (; (j_84 < 3d); j_84++) { { _ = J.SetK(col_66, ((i_82 + j_84) * 3d), J.Get(c_69, N.r, ref S[888]));
_ = J.SetK(col_66, (((i_82 + j_84) * 3d) + 1d), J.Get(c_69, N.g, ref S[889]));
_ = J.SetK(col_66, (((i_82 + j_84) * 3d) + 2d), J.Get(c_69, N.b, ref S[890]));
} } }
} } }
_ = J.M(g_64, N.setAttribute, ref S[891], "color", (Val)new Three.BufferAttribute(col_66, 3d));
Val m_71 = (Val)new Three.Mesh(g_64, (Val)new Three.MeshBasicMaterial(J.O(L15, true, false)));
_ = J.Set(J.Get(m_71, N.userData, ref S[893]), N.crisp, ref S[894], true);
Val o_72 = (Val)new Three.Group();
_ = J.M(o_72, N.add, ref S[895], m_71);
Val gl_73 = M_fx.glowSprite_24((Val)(16758858d), (r_62 * 7d), 0.7d);
_ = J.M(o_72, N.add, ref S[896], gl_73);
_ = J.Set(J.Get(o_72, N.userData, ref S[898]), N.global, ref S[899], true);
_ = J.Set(J.Get(o_72, N.userData, ref S[901]), N.rock, ref S[902], m_71);
_ = J.Set(J.Get(o_72, N.userData, ref S[904]), N.glow, ref S[905], gl_73);
return o_72;
}
public static Val by_27(string id_85, double x_86, double z_87, double dx_88, double dz_89) { Val p_90 = M_world.P_147((Val)(id_85), x_86, z_87, 0d);
_ = J.Set(p_90, N.x, ref S[907], (J.Xn(p_90, ref S[906]) + dx_88));
_ = J.Set(p_90, N.z, ref S[909], (J.Zn(p_90, ref S[908]) + dz_89));
return p_90;
}
}
}

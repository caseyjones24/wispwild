// Written by unity/tools/translate from src/hollin.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_hollin {
static readonly Site[] S = new Site[2318];
static readonly Lit L0 = new Lit(N.R, N.speed, N.heart, N.title, N.names);
static readonly Lit L1 = new Lit(N.tibbs, N.nettie, N.juniper, N.bram, N.wren, N.nell, N.hesper, N.moss, N.agnes, N.privy);
static readonly Lit L2 = new Lit(N.k, N.name, N.at);
static readonly Lit L3 = new Lit(N.k, N.name, N.open, N.at);
static readonly Lit L4 = new Lit(N.tibbs, N.nettie, N.juniper);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L6 = new Lit(N.color);
static readonly Lit L7 = new Lit(N.map, N.color, N.transparent, N.opacity, N.depthWrite, N.side, N.fog);
static readonly Lit L8 = new Lit(N.o, N.home, N.p, N.k, N.t, N.cd, N.on);
static readonly Lit L9 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L10 = new Lit(N.m, N.p, N.c, N.on);
static readonly Lit L11 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L12 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L13 = new Lit(N.depth, N.bevelEnabled);
static readonly Lit L14 = new Lit(N.e, N.arm, N.f, N.p);
static readonly Lit L15 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L16 = new Lit(N.mode, N.p, N.yaw, N.t, N.hp, N.n, N.tilt);
static readonly Lit L17 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L18 = new Lit(N.t, N.a);
static readonly Lit L19 = new Lit(N.p, N.yaw, N.sp, N.f, N.t, N.seen, N.done);
static readonly Lit L20 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vx, N.vz, N.vy);
static readonly Lit L21 = new Lit(N.x, N.y, N.z);
static readonly Lit L22 = new Lit(N.color, N.life, N.size);
static readonly Lit L23 = new Lit(N.html, N.act);
static readonly Lit L24 = new Lit(N.t, N.at, N.lv);
public static Val v_24;
public static Val v2_25;
public static double TAU_26;
public static Val MIST_30;
public static double HP_31;
public static Val STEPS_32;
public static Val HANDS_33;
public static Val LAMPS_34;
public static Val CAME_35;
public static readonly Cls Hollin_36 = new Cls("Hollin");
static Arr kept151;
static Arr kept152;
static Arr kept153;
static Arr kept154;
static Arr kept155;
static Arr kept156;
static Arr kept157;
static Arr kept158;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_24 = default(Val); v2_25 = default(Val); TAU_26 = default(double); MIST_30 = default(Val); HP_31 = default(double); STEPS_32 = default(Val); HANDS_33 = default(Val); LAMPS_34 = default(Val); CAME_35 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_beasts.Init();
M_kin.Init();
M_land.Init();
M_cast.Init();
M_house.Init();
M_road.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_24 = (Val)new Three.Vector3();
v2_25 = (Val)new Three.Vector3();
TAU_26 = (Math.PI * 2d);
MIST_30 = J.Add(J.Y(M_world.HOLL_124, ref S[0]), J.Get(M_world.HOLL_124, N.mist, ref S[1]));
HP_31 = 34d;
STEPS_32 = J.A(J.A("nine", (-17d), (-88d), 0d), J.A("tall", (-6.5d), (-92d), 0d), J.A("wide", 6.5d, (-92d), 0d), J.A("small", 17d, (-88d), 0d));
HANDS_33 = J.A(J.A((-24d), (-34d)), J.A((-10d), (-40d)), J.A(16d, (-44d)), J.A(30d, (-30d)), J.A((-34d), 4d), J.A((-20d), (-6d)), J.A(0d, (-12d)), J.A(20d, 0d), J.A(36d, 16d), J.A((-30d), 28d), J.A(28d, 32d), J.A((-14d), 18d), J.A(14d, 16d), J.A(4d, 62d), J.A((-22d), 66d), J.A(54d, (-24d)));
LAMPS_34 = J.A(J.A((-3d), 15d), J.A(3d, 22.5d), J.A((-2d), 29d));
CAME_35 = J.A(J.A("moss", 1.7d, 1.2d), J.A("bram", (-4.5d), 1.5d), J.A("wren", 4.6d, 0.6d), J.A("nell", (-3.2d), 4.4d), J.A("hesper", 3.6d, 3.8d), J.A("agnes", 0.2d, 6.6d));
Hollin_36.Setup((Val)M_land.Land_6);
Hollin_36.ctor = (Fn)J.F1(Hollin_36_ctor).o;
Hollin_36.Method(N.strays, J.F0(Hollin_36_strays));
Hollin_36.Method(N.coat, J.F0(Hollin_36_coat));
Hollin_36.Method(N.sitHome, J.F0(Hollin_36_sitHome));
Hollin_36.Method(N.places, J.F0(Hollin_36_places));
Hollin_36.Method(N.mistShape, J.F0(Hollin_36_mistShape));
Hollin_36.Method(N.handShapes, J.F0(Hollin_36_handShapes));
Hollin_36.Method(N.thorns, J.F0(Hollin_36_thorns));
Hollin_36.Method(N.breakThorn, J.F1(Hollin_36_breakThorn));
Hollin_36.Method(N.inMist, J.F1(Hollin_36_inMist));
Hollin_36.Method(N.mist, J.F1(Hollin_36_mist));
Hollin_36.Method(N.grab, J.F1(Hollin_36_grab));
Hollin_36.Method(N.freed, J.F1(Hollin_36_freed));
Hollin_36.Method(N.stomped, J.F2(Hollin_36_stomped));
Hollin_36.Method(N.giant, J.F0(Hollin_36_giant));
Hollin_36.Method(N.hallHome, J.F0(Hollin_36_hallHome));
Hollin_36.Getter(N.boss, J.F0(Hollin_36_get_boss));
Hollin_36.Method(N.aimFor, J.F1(Hollin_36_aimFor));
Hollin_36.Method(N.ballHit, J.F1(Hollin_36_ballHit));
Hollin_36.Method(N.hitAt, J.F4(Hollin_36_hitAt));
Hollin_36.Method(N.land, J.F1(Hollin_36_land));
Hollin_36.Method(N.butt, J.F3(Hollin_36_butt));
Hollin_36.Method(N.struck, J.F2(Hollin_36_struck));
Hollin_36.Method(N.privyShape, J.F0(Hollin_36_privyShape));
Hollin_36.Method(N.privy, J.F1(Hollin_36_privy));
Hollin_36.Method(N.steer, J.F2(Hollin_36_steer));
Hollin_36.Method(N.onBoard, J.F1(Hollin_36_onBoard));
Hollin_36.Method(N.settle, J.F2(Hollin_36_settle));
Hollin_36.Method(N.find, J.F1(Hollin_36_find));
Hollin_36.Method(N.at, J.F1(Hollin_36_at));
Hollin_36.Method(N.meet, J.F0(Hollin_36_meet));
Hollin_36.Method(N.opened, J.F0(Hollin_36_opened));
Hollin_36.Method(N.falls, J.F1(Hollin_36_falls));
Hollin_36.Method(N.lines, J.F1(Hollin_36_lines));
Hollin_36.Method(N.board, J.F1(Hollin_36_board));
Hollin_36.Method(N.light, J.F0(Hollin_36_light));
Hollin_36.Method(N.fireAt, J.F2(Hollin_36_fireAt));
Hollin_36.Method(N.targets, J.F2(Hollin_36_targets));
Hollin_36.Method(N.cast, J.F1(Hollin_36_cast));
Hollin_36.Method(N.pound, J.F1(Hollin_36_pound));
Hollin_36.Method(N.lights, J.F0(Hollin_36_lights));
Hollin_36.Method(N.next, J.F0(Hollin_36_next));
Hollin_36.Method(N.update, J.F1(Hollin_36_update));
return default(Val);
}
public static Val Hollin_36_ctor(Val self, Val G_42) { Val S_43 = default(Val);
_ = M_land.Land_6_ctor(self, G_42, "holl", J.O(L0, 190d, 26d, J.A(J.X(J.Get(M_world.HOLL_124, N.well, ref S[2]), ref S[3]), J.Z(J.Get(M_world.HOLL_124, N.well, ref S[4]), ref S[5])), "Hollin End", J.O(L1, "Mr Tibbs, the post", "Nettie, at Number Nine", "Juniper", "Bram", "Wren", "Nell", "Hesper", "Moss", "Agnes", "A muffled voice")));
S_43 = J.Get(self, N.S, ref S[6]);
_ = (J.T(out Val t1, J.Get(S_43, N.home, ref S[7])) ? t1 : (Val)J.Set(S_43, N.home, ref S[8], J.A(0d, 0d, 0d, 0d)));
_ = J.Set(self, N.breath, ref S[9], 1d);
_ = J.Set(self, N.houses, ref S[17], J.M(STEPS_32, N.map, ref S[10], J.F2((_2, p2_0, i_49) => { Val k_45 = J.At(p2_0, 0d);
Val x_46 = J.At(p2_0, 1d);
Val z_47 = J.At(p2_0, 2d);
Val ry_48 = J.At(p2_0, 3d);
Val h_50 = J.New((Val)M_house.House_26, G_42, self, k_45, at_29(x_46, z_47, 0d), ry_48);
_ = J.Set(h_50, N.i, ref S[11], i_49);
_ = J.Set(h_50, N.step, ref S[12], at_29(x_46, z_47, 0d));
_ = J.Set(h_50, N.lit, ref S[16], (J.Eq(k_45, (Val)("nine")) ? J.Get(S_43, N.lit, ref S[13]) : (J.T(out Val t2, J.Get(S_43, N.lit, ref S[14])) ? t2 : J.Get(S_43, N.open, ref S[15]))));
return h_50;
})));
_ = J.Set(self, N.nine, ref S[19], J.At(J.Get(self, N.houses, ref S[18]), 0d));
_ = J.M(J.A(J.A((-58d), 34d), J.A(58d, 24d), J.A((-30d), 74d)), N.forEach, ref S[20], J.F2((_3, p3_0, i_53) => { Val x_51 = J.At(p3_0, 0d);
Val z_52 = J.At(p3_0, 1d);
Val h_54 = J.GetK(J.Get(self, N.houses, ref S[21]), J.Add(i_53, (Val)(1d)));
if (!J.T(J.GetK(J.Get(S_43, N.home, ref S[22]), J.Add(i_53, (Val)(1d))))) { _ = J.M(J.Get(h_54, N.pos, ref S[23]), N.copy, ref S[24], at_29(x_51, z_52, 0d));
_ = J.Set(h_54, N.wander, ref S[25], true);
_ = J.Set(h_54, N.want, ref S[27], J.Set(h_54, N.up, ref S[26], 1d));
_ = J.Set(h_54, N.yaw, ref S[28], (J.N(i_53) * 2d));
_ = J.M(J.Get(h_54, N.last, ref S[29]), N.copy, ref S[30], J.Get(h_54, N.pos, ref S[31]));
} else { _ = J.Set(h_54, N.lit, ref S[32], 1d);
}
return default(Val);
}));
if (!J.T(J.At(J.Get(S_43, N.home, ref S[33]), 0d))) { _ = J.SetK(J.Get(S_43, N.home, ref S[35]), 0d, 0d);
}
_ = J.M(self, N.places, ref S[36]);
_ = J.M(self, N.mistShape, ref S[37]);
_ = J.M(self, N.handShapes, ref S[38]);
_ = J.M(self, N.thorns, ref S[39]);
_ = J.M(self, N.giant, ref S[40]);
_ = J.M(self, N.privyShape, ref S[41]);
_ = J.M(self, N.shards, ref S[42], J.A(J.O(L2, "street", "Ride the houses home", at_29((Val)(0d), (Val)((-76d)), 2d)), J.O(L3, "land", "Get the piece from the big one", J.F0((_4) => (J.T(out Val t4, J.M(self, N.strays, ref S[43])) ? t4 : (Val)(!!J.T(J.Get(S_43, N.land, ref S[44]))))), at_29((Val)(6d), (Val)((-60d)), 2d)), J.O(L3, "juniper", "Find Juniper", J.F0((_5) => (Val)((!!J.T(J.Get(S_43, N.land, ref S[45])) || !!J.T(J.Get(S_43, N.open, ref S[46]))))), at_29((Val)(6d), (Val)(30d), 2d)), J.O(L3, "privy", "Occupied", J.F0((_6) => (Val)(!!J.T(J.Get(S_43, N.open, ref S[47])))), at_29((Val)(9d), (Val)((-72d)), 2d))));
_ = J.M(self, N.people, ref S[48], J.O(L4, at_29((Val)(4d), (Val)((-80d)), 0d), at_29((Val)((-12.5d)), (Val)((-82.5d)), 0d), at_29((Val)((J.Xn(J.Get(M_world.HOLL_124, N.well, ref S[49]), ref S[50]) + 0.9d)), (Val)((J.Zn(J.Get(M_world.HOLL_124, N.well, ref S[51]), ref S[52]) - 4d)), 0d)));
Val j_44 = J.Get(J.Get(self, N.a, ref S[53]), N.juniper, ref S[54]);
if (!J.T(J.Get(S_43, N.open, ref S[55]))) { _ = J.Set(j_44, N.rest, ref S[56], "Sit_Floor_Idle");
_ = J.M(j_44, N.play, ref S[57], "Sit_Floor_Idle");
_ = J.Set(j_44, N.watch, ref S[58], false);
_ = J.Set(j_44, N.yaw, ref S[59], Math.PI);
} else { _ = J.M(J.Get(j_44, N.person, ref S[60]), N.wear, ref S[61], J.M(self, N.coat, ref S[62]));
_ = J.M(self, N.sitHome, ref S[63]);
}
_ = J.Set(self, N.guests, ref S[64], J.A());
return default(Val);
}
public static Val Hollin_36_strays(Val self) { Val h_55 = J.Get(J.Get(self, N.S, ref S[65]), N.home, ref S[66]);
return (Val)(!!((J.T(J.At(h_55, 1d)) && J.T(J.At(h_55, 2d))) && J.T(J.At(h_55, 3d))));
}
public static Val Hollin_36_coat(Val self) { Val l_56 = M_cast.looks_33((Val)("v-juniper"));
Val n_57 = M_cast.looks_33((Val)("v-agnes"));
return (Val)J.O0().Spread(l_56).Put(N.parts, (Val)J.A0().AddAll(J.M(J.Get(l_56, N.parts, ref S[67]), N.filter, ref S[68], J.F1((_9, q_58) => (Val)(!J.T(J.M(Lib.Regex("^(robe|belt|buckle|strap|legs|cloak|scarftail)", ""), N.test, ref S[69], q_58)))))).Add("robe_gown").Add("belt_gown").Add("buckle_gown").Add("hem_gown").Add("placket_gown")).Put(N.pal, (Val)J.O0().Spread(J.Get(l_56, N.pal, ref S[70])).Put(N.a, 11036730d).Put(N.t, 15786176d)).Put(N.scale, J.Get(l_56, N.scale, ref S[71])).Put(N.iris, J.Get(l_56, N.iris, ref S[72])).Put(N.lash, 1d).Put(N.lid, (J.T(out Val t6, J.Get(n_57, N.lid, ref S[73])) ? t6 : J.Get(l_56, N.lid, ref S[74])));
}
public static Val Hollin_36_sitHome(Val self) { Val j_59 = J.Get(J.Get(self, N.a, ref S[75]), N.juniper, ref S[76]);
_ = J.M(j_59, N.stand, ref S[77], at_29((Val)((-9d)), (Val)((-78d)), 0d));
_ = J.Set(J.Get(self, N.spot, ref S[81]), N.juniper, ref S[82], J.M(J.Get(j_59, N.pos, ref S[79]), N.clone, ref S[80]));
return default(Val);
}
public static Val Hollin_36_places(Val self) { Val s_60 = default(Val);
Val o_61 = default(Val);
Val R_62 = default(Val);
s_60 = J.New((Val)M_beasts.Sculpt_13);
o_61 = (Val)new Three.Color();
R_62 = rng_28(515d);
Val box_63(double x_64, double y_65, Val z_66, double sx_67, double sy_68, double sz_69, Val col_70, Val p12_7) { Val e_71 = J.Def(p12_7) ? p12_7 : J.A(0d, 0d, 0d);
return J.M(s_60, N.add, ref S[83], (Val)new Three.BoxGeometry(sx_67, sy_68, sz_69), col_70, J.A(x_64, y_65, z_66), e_71); }
_ = J.M(STEPS_32, N.forEach, ref S[84], J.F2((_13, p13_0, i_75) => { Val k_72 = J.At(p13_0, 0d);
Val x_73 = J.At(p13_0, 1d);
Val z_74 = J.At(p13_0, 2d);
Val p_76 = at_29(x_73, z_74, 0d);
Val D_77 = J.GetK(M_house.KINDS_23, k_72);
Val f_78 = J.Add(J.Get(D_77, N.d, ref S[85]), (Val)(1.1d));
{ double a_79 = 0d;
for (; (a_79 < 26d); a_79++) { { double t_80 = ((a_79 / 26d) * 4d);
double u_81 = (((t_80 % 1d) * 2d) - 1d);
Val q_82 = ((t_80 < 1d) ? J.A((u_81 * J.N(J.Get(D_77, N.w, ref S[86]))), J.Get(D_77, N.d, ref S[87])) : ((t_80 < 2d) ? J.A(J.Get(D_77, N.w, ref S[88]), ((-u_81) * J.N(J.Get(D_77, N.d, ref S[89])))) : ((t_80 < 3d) ? J.A(((-u_81) * J.N(J.Get(D_77, N.w, ref S[90]))), (-J.N(J.Get(D_77, N.d, ref S[91])))) : J.A((-J.N(J.Get(D_77, N.w, ref S[92]))), (u_81 * J.N(J.Get(D_77, N.d, ref S[93])))))));
if (((t_80 < 1d) && (Math.Abs(u_81) < 0.3d))) { continue;
}
_ = J.M(s_60, N.add, ref S[94], M_beasts.egg_8(0.38d, 0.24d, 0.34d, Val.Null, 8d, 2.6d), J.M(J.M(J.M(o_61, N.set, ref S[95], 9079442d), N.multiplyScalar, ref S[96], (0.8d + (J.N(J.C(R_62)) * 0.4d))), N.clone, ref S[97]), J.A(J.Add(J.X(p_76, ref S[98]), J.At(q_82, 0d)), (J.Yn(p_76, ref S[99]) + 0.06d), J.Add(J.Z(p_76, ref S[100]), J.At(q_82, 1d))), J.A(0d, (J.N(J.C(R_62)) * 3d), 0d));
} } }
_ = box_63(J.Xn(p_76, ref S[101]), (J.Yn(p_76, ref S[102]) + 0.14d), J.Add(J.Z(p_76, ref S[103]), f_78), 1.9d, 0.34d, 1d, (Val)(11051156d), default(Val));
_ = box_63(J.Xn(p_76, ref S[104]), (J.Yn(p_76, ref S[105]) + 0.02d), J.Add(J.Add(J.Z(p_76, ref S[106]), f_78), (Val)(0.8d)), 2.5d, 0.28d, 0.9d, (Val)(9998474d), default(Val));
_ = box_63(J.Xn(p_76, ref S[107]), (J.Yn(p_76, ref S[108]) + 0.34d), J.Add(J.Z(p_76, ref S[109]), f_78), 1.3d, 0.05d, 0.6d, J.Get(D_77, N.door, ref S[110]), default(Val));
if (J.Eq(i_75, (Val)(0d))) { { Arr t8 = (kept151 ??= J.It(J.A((-1d), 1d))); for (int it8 = 0; it8 < t8.n; it8++) { Val e_83 = t8.a[it8];
{ _ = J.M(s_60, N.add, ref S[111], (Val)new Three.CylinderGeometry(0.26d, 0.2d, 0.4d, 12d), 12084282d, J.A((J.Xn(p_76, ref S[112]) + (J.N(e_83) * 1.3d)), (J.Yn(p_76, ref S[113]) + 0.4d), J.Add(J.Z(p_76, ref S[114]), f_78)));
_ = J.M(s_60, N.add, ref S[115], M_beasts.egg_8(0.3d, 0.3d, 0.3d, Val.Null, 10d, default(Val)), 5933642d, J.A((J.Xn(p_76, ref S[116]) + (J.N(e_83) * 1.3d)), (J.Yn(p_76, ref S[117]) + 0.8d), J.Add(J.Z(p_76, ref S[118]), f_78)));
} } }
}
if (J.Eq(i_75, (Val)(1d))) { { double n_84 = 0d;
for (; (n_84 < 9d); n_84++) { { _ = box_63((J.Xn(p_76, ref S[119]) + 1.7d), ((J.Yn(p_76, ref S[120]) + 0.14d) + (n_84 * 0.14d)), J.Add(J.Z(p_76, ref S[121]), f_78), (0.5d + ((n_84 % 3d) * 0.05d)), 0.13d, 0.36d, J.At(J.A(12077642d, 4881072d, 14198842d, 5933658d), (n_84 % 4d)), J.A(0d, (n_84 * 0.4d), 0d));
} } }
}
if (J.Eq(i_75, (Val)(2d))) { { double n_85 = 0d;
for (; (n_85 < 7d); n_85++) { { _ = J.M(s_60, N.add, ref S[122], (Val)new Three.CylinderGeometry(0.09d, 0.11d, 0.42d, 10d), 15790316d, J.A(((J.Xn(p_76, ref S[123]) - 1.9d) + ((n_85 % 4d) * 0.27d)), (J.Yn(p_76, ref S[124]) + 0.3d), ((J.N(J.Add(J.Z(p_76, ref S[125]), f_78)) - 0.2d) + ((double)(J.I(n_85) >> (J.I(2d) & 31)) * 0.28d))));
} } }
}
if (J.Eq(i_75, (Val)(3d))) { _ = J.M(s_60, N.add, ref S[126], M_beasts.tube_10(J.A(J.A((J.Xn(p_76, ref S[127]) + 1.4d), (J.Yn(p_76, ref S[128]) + 0.1d), J.Add(J.Z(p_76, ref S[129]), f_78)), J.A((J.Xn(p_76, ref S[130]) + 1.4d), (J.Yn(p_76, ref S[131]) + 1.1d), J.Add(J.Z(p_76, ref S[132]), f_78)), J.A((J.Xn(p_76, ref S[133]) + 1.65d), (J.Yn(p_76, ref S[134]) + 1.25d), J.Add(J.Z(p_76, ref S[135]), f_78))), J.A(0.05d, 0.05d, 0.05d), 7d, 8d, default(Val)), 14198842d);
_ = J.M(s_60, N.add, ref S[136], M_beasts.egg_8(0.32d, 0.12d, 0.5d, Val.Null, 12d, default(Val)), 4876976d, J.A((J.Xn(p_76, ref S[137]) - 1.4d), (J.Yn(p_76, ref S[138]) + 0.16d), J.Add(J.Z(p_76, ref S[139]), f_78)));
}
return default(Val);
}));
{ Val p_86 = at_29((Val)(9d), (Val)((-78d)), 0d);
_ = box_63(J.Xn(p_86, ref S[140]), (J.Yn(p_86, ref S[141]) + 0.9d), J.Z(p_86, ref S[142]), 0.16d, 2d, 0.16d, (Val)(5913638d), default(Val));
_ = box_63(J.Xn(p_86, ref S[143]), (J.Yn(p_86, ref S[144]) + 1.7d), (Val)((J.Zn(p_86, ref S[145]) + 0.02d)), 1.9d, 0.8d, 0.12d, (Val)(9070660d), J.A(0d, 0d, 0.08d));
}
_ = J.Set(self, N.wellAt, ref S[150], at_29(J.X(J.Get(M_world.HOLL_124, N.well, ref S[146]), ref S[147]), J.Z(J.Get(M_world.HOLL_124, N.well, ref S[148]), ref S[149]), 0d));
{ Val p_87 = J.Get(self, N.wellAt, ref S[151]);
{ double r_88 = 0d;
for (; (r_88 < 4d); r_88++) { { { double i_89 = 0d;
for (; (i_89 < 14d); i_89++) { { double a_90 = (((i_89 + (r_88 * 0.5d)) / 14d) * TAU_26);
_ = J.M(s_60, N.add, ref S[152], M_beasts.egg_8(0.42d, 0.24d, 0.32d, Val.Null, 8d, 2.6d), J.M(J.M(J.M(o_61, N.set, ref S[153], 10131616d), N.multiplyScalar, ref S[154], (0.75d + (J.N(J.C(R_62)) * 0.4d))), N.clone, ref S[155]), J.A((J.Xn(p_87, ref S[156]) + (Lib.Cos(a_90) * 1.7d)), ((J.Yn(p_87, ref S[157]) + 0.15d) + (r_88 * 0.36d)), (J.Zn(p_87, ref S[158]) + (Lib.Sin(a_90) * 1.7d))), J.A(0d, ((-a_90) + 1.57d), 0d));
} } }
} } }
{ Arr t9 = (kept152 ??= J.It(J.A((-1d), 1d))); for (int it9 = 0; it9 < t9.n; it9++) { Val e_91 = t9.a[it9];
{ _ = box_63((J.Xn(p_87, ref S[159]) + (J.N(e_91) * 1.75d)), (J.Yn(p_87, ref S[160]) + 2d), J.Z(p_87, ref S[161]), 0.22d, 3.2d, 0.22d, (Val)(5913638d), default(Val));
} } }
{ Arr t10 = (kept153 ??= J.It(J.A((-1d), 1d))); for (int it10 = 0; it10 < t10.n; it10++) { Val e_92 = t10.a[it10];
{ _ = box_63(J.Xn(p_87, ref S[162]), (J.Yn(p_87, ref S[163]) + 3.75d), (Val)((J.Zn(p_87, ref S[164]) + (J.N(e_92) * 0.6d))), 4.6d, 0.12d, 1.5d, (Val)(8014394d), J.A((J.N(e_92) * 0.6d), 0d, 0d));
} } }
_ = J.M(s_60, N.add, ref S[165], M_beasts.tube_10(J.A(J.A((J.Xn(p_87, ref S[166]) - 1.7d), (J.Yn(p_87, ref S[167]) + 2.7d), J.Z(p_87, ref S[168])), J.A((J.Xn(p_87, ref S[169]) + 1.7d), (J.Yn(p_87, ref S[170]) + 2.7d), J.Z(p_87, ref S[171]))), J.A(0.13d, 0.13d), 9d, 2d, default(Val)), 8016948d);
_ = J.M(M_world.colliders_154, N.push, ref S[172], J.O(L5, J.X(p_87, ref S[173]), J.Z(p_87, ref S[174]), 2d, (J.Yn(p_87, ref S[175]) + 1.6d)));
}
_ = J.Set(self, N.lamps, ref S[213], J.M(LAMPS_34, N.map, ref S[176], J.F1((_14, p14_0) => { Val x_93 = J.At(p14_0, 0d);
Val z_94 = J.At(p14_0, 1d);
Val p_95 = at_29(x_93, z_94, 0d);
_ = J.M(s_60, N.add, ref S[177], M_beasts.tube_10(J.A(J.A(J.X(p_95, ref S[178]), (J.Yn(p_95, ref S[179]) - 0.3d), J.Z(p_95, ref S[180])), J.A(J.X(p_95, ref S[181]), (J.Yn(p_95, ref S[182]) + 2.6d), J.Z(p_95, ref S[183])), J.A((J.Xn(p_95, ref S[184]) + 0.2d), (J.Yn(p_95, ref S[185]) + 3d), J.Z(p_95, ref S[186]))), J.A(0.12d, 0.09d, 0.07d), 8d, 6d, default(Val)), 3816008d);
_ = J.M(s_60, N.add, ref S[187], (Val)new Three.CylinderGeometry(0.34d, 0.24d, 0.12d, 8d), 3816008d, J.A((J.Xn(p_95, ref S[188]) + 0.2d), (J.Yn(p_95, ref S[189]) + 3.05d), J.Z(p_95, ref S[190])));
_ = J.M(s_60, N.add, ref S[191], (Val)new Three.ConeGeometry(0.42d, 0.34d, 8d), 3816008d, J.A((J.Xn(p_95, ref S[192]) + 0.2d), (J.Yn(p_95, ref S[193]) + 3.8d), J.Z(p_95, ref S[194])));
Val l_96 = J.M(self, N.lamp, ref S[195], J.M(J.M(p_95, N.clone, ref S[196]), N.add, ref S[197], (Val)new Three.Vector3(0.2d, 3.3d, 0d)), 9d, !!J.T(J.Get(J.Get(self, N.S, ref S[198]), N.open, ref S[199])));
_ = J.Set(l_96, N.@base, ref S[200], p_95);
Val m_97 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.26d, 0.2d, 0.5d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L6, 2763318d)));
_ = J.M(J.Get(m_97, N.position, ref S[201]), N.copy, ref S[202], J.Get(l_96, N.pos, ref S[203]));
_ = J.Set(l_96, N.m, ref S[204], m_97);
_ = J.Set(l_96, N.g, ref S[205], M_fx.glowSprite_24((Val)(16760944d), 0.01d, 0.8d));
_ = J.M(J.Get(J.Get(l_96, N.g, ref S[206]), N.position, ref S[207]), N.copy, ref S[208], J.Get(l_96, N.pos, ref S[209]));
_ = J.M(J.Get(self, N.props, ref S[210]), N.add, ref S[211], m_97, J.Get(l_96, N.g, ref S[212]));
return l_96;
})));
{ Val p_98 = at_29((Val)((-44d)), (Val)((-18d)), 0d);
_ = J.M(s_60, N.add, ref S[214], (Val)new Three.CylinderGeometry(0.3d, 0.34d, 0.1d, 12d), 12094010d, J.A(J.X(p_98, ref S[215]), (J.Yn(p_98, ref S[216]) + 0.1d), J.Z(p_98, ref S[217])));
{ double i_99 = 0d;
for (; (i_99 < 6d); i_99++) { { double a_100 = ((i_99 / 6d) * TAU_26);
_ = J.M(s_60, N.add, ref S[218], M_beasts.tube_10(J.A(J.A((J.Xn(p_98, ref S[219]) + (Lib.Cos(a_100) * 0.26d)), (J.Yn(p_98, ref S[220]) + 0.1d), (J.Zn(p_98, ref S[221]) + (Lib.Sin(a_100) * 0.26d))), J.A((J.Xn(p_98, ref S[222]) + (Lib.Cos(a_100) * 0.26d)), (J.Yn(p_98, ref S[223]) + 0.8d), (J.Zn(p_98, ref S[224]) + (Lib.Sin(a_100) * 0.26d)))), J.A(0.025d, 0.025d), 5d, 2d, default(Val)), 12094010d);
} } }
_ = J.M(s_60, N.add, ref S[225], (Val)new Three.ConeGeometry(0.36d, 0.3d, 12d), 12094010d, J.A(J.X(p_98, ref S[226]), (J.Yn(p_98, ref S[227]) + 0.95d), J.Z(p_98, ref S[228])));
}
{ Val p_101 = at_29((Val)(38d), (Val)((-10d)), 0d);
_ = J.M(s_60, N.add, ref S[229], M_beasts.tube_10(J.A(J.A(J.X(p_101, ref S[230]), (J.Yn(p_101, ref S[231]) - 0.2d), J.Z(p_101, ref S[232])), J.A((J.Xn(p_101, ref S[233]) + 0.3d), (J.Yn(p_101, ref S[234]) + 1.6d), J.Z(p_101, ref S[235])), J.A((J.Xn(p_101, ref S[236]) + 0.9d), (J.Yn(p_101, ref S[237]) + 2.2d), (J.Zn(p_101, ref S[238]) + 0.2d))), J.A(0.16d, 0.1d, 0.04d), 8d, 8d, default(Val)), 4864564d);
_ = J.M(s_60, N.add, ref S[239], M_beasts.tube_10(J.A(J.A((J.Xn(p_101, ref S[240]) + 0.5d), (J.Yn(p_101, ref S[241]) + 1.9d), J.Z(p_101, ref S[242])), J.A((J.Xn(p_101, ref S[243]) + 0.7d), (J.Yn(p_101, ref S[244]) + 1.3d), (J.Zn(p_101, ref S[245]) + 0.2d)), J.A((J.Xn(p_101, ref S[246]) + 0.4d), (J.Yn(p_101, ref S[247]) + 0.8d), (J.Zn(p_101, ref S[248]) + 0.3d))), J.A(0.13d, 0.15d, 0.1d), 8d, 8d, default(Val)), 13129274d);
}
_ = J.Set(self, N.camp, ref S[254], J.M(self, N.lamp, ref S[249], at_29((Val)((J.Xn(J.Get(M_world.HOLL_124, N.well, ref S[250]), ref S[251]) + 1d)), (Val)((J.Zn(J.Get(M_world.HOLL_124, N.well, ref S[252]), ref S[253]) - 7d)), 1.5d), 17d, false));
_ = J.Set(self, N.solid, ref S[258], J.M(s_60, N.mesh, ref S[255], J.Get(self, N.clay, ref S[256]), J.Get(self, N.props, ref S[257])));
return default(Val);
}
public static Val Hollin_36_mistShape(Val self) { Val c_102 = default(Val);
Val g_106 = default(Val);
c_102 = J.M(Lib.g_document, N.createElement, ref S[259], "canvas");
_ = J.Set(c_102, N.width, ref S[261], J.Set(c_102, N.height, ref S[260], 128d));
Val x_103 = J.M(c_102, N.getContext, ref S[262], "2d");
Val im_104 = J.M(x_103, N.createImageData, ref S[263], 128d, 128d);
double n_105(double u_108, double w_109, double k_110) => (Lib.Sin(((u_108 * k_110) + (Lib.Sin((w_109 * k_110)) * 1.3d))) * Lib.Sin(((w_109 * k_110) + (Lib.Sin(((u_108 * k_110) * 2d)) * 0.9d))));
{ double j_111 = 0d;
for (; (j_111 < 128d); j_111++) { { { double i_112 = 0d;
for (; (i_112 < 128d); i_112++) { { double u_113 = ((i_112 / 128d) * TAU_26);
double w_114 = ((j_111 / 128d) * TAU_26);
double q_115 = (((0.62d + (0.2d * n_105(u_113, w_114, 1d))) + (0.13d * n_105((u_113 + 2d), (w_114 + 1d), 2d))) + (0.08d * n_105(u_113, (w_114 + 3d), 5d)));
double k_116 = (((j_111 * 128d) + i_112) * 4d);
_ = J.SetK(J.Get(im_104, N.data, ref S[269]), k_116, J.SetK(J.Get(im_104, N.data, ref S[268]), (k_116 + 1d), J.SetK(J.Get(im_104, N.data, ref S[267]), (k_116 + 2d), (150d + (q_115 * 105d)))));
_ = J.SetK(J.Get(im_104, N.data, ref S[271]), (k_116 + 3d), Lib.Max(0d, Lib.Min(255d, (q_115 * 255d))));
} } }
} } }
_ = J.M(x_103, N.putImageData, ref S[272], im_104, 0d, 0d);
g_106 = J.M((Val)new Three.CircleGeometry(89d, 48d), N.rotateX, ref S[273], ((-Math.PI) / 2d));
_ = J.Set(self, N.ml, ref S[289], J.M(J.A(0d, 1d), N.map, ref S[274], J.F1((_17, i_117) => { Val t_118 = (Val)new Three.CanvasTexture(c_102);
_ = J.Set(t_118, N.wrapS, ref S[276], J.Set(t_118, N.wrapT, ref S[275], Three.RepeatWrapping));
_ = J.M(J.Get(t_118, N.repeat, ref S[277]), N.set, ref S[278], (5d - J.N(i_117)), (5d - J.N(i_117)));
Val m_119 = (Val)new Three.Mesh(g_106, (Val)new Three.MeshBasicMaterial(J.O(L7, t_118, (J.T(i_117) ? 6974108d : 4079208d), true, 0.85d, false, Three.DoubleSide, true)));
_ = J.M(J.Get(m_119, N.position, ref S[279]), N.set, ref S[280], J.X(M_world.HOLL_124, ref S[281]), ((J.N(MIST_30) - 1.1d) + (J.N(i_117) * 1.1d)), J.Z(M_world.HOLL_124, ref S[282]));
_ = J.Set(m_119, N.renderOrder, ref S[283], J.Add((Val)(3d), i_117));
_ = J.Set(J.Get(m_119, N.userData, ref S[285]), N.crisp, ref S[286], true);
_ = J.M(J.Get(self, N.props, ref S[287]), N.add, ref S[288], m_119);
return m_119;
})));
_ = J.Set(self, N.mk, ref S[294], (J.T(J.Get(J.Get(self, N.S, ref S[290]), N.open, ref S[291])) ? 0d : (J.T(J.Get(J.Get(self, N.S, ref S[292]), N.land, ref S[293])) ? 0.32d : 1d)));
Val e_107 = J.Set(self, N.dark, ref S[296], J.M(Lib.g_document, N.createElement, ref S[295], "div"));
_ = J.Set(J.Get(e_107, N.style, ref S[298]), N.cssText, ref S[299], "position:fixed;inset:0;pointer-events:none;opacity:0;background:radial-gradient(ellipse at center,rgba(10,8,30,0) 18%,rgba(10,8,30,.92) 78%);z-index:2");
_ = J.M(J.Get(Lib.g_document, N.body, ref S[300]), N.appendChild, ref S[301], e_107);
return default(Val);
}
public static Val Hollin_36_handShapes(Val self) { Val m_120 = default(Val);
Val geo_122 = default(Val);
m_120 = M_entities.gloomMat_58(default(Val));
Val s_121 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(s_121, N.add, ref S[302], M_beasts.tube_10(J.A(J.A(0d, (-5d), 0d), J.A(0.2d, (-2d), 0d), J.A(0d, 0d, 0d)), J.A(0.55d, 0.45d, 0.6d), 10d, 10d, default(Val)), 16777215d);
_ = J.M(s_121, N.add, ref S[303], M_beasts.egg_8(0.95d, 0.9d, 0.5d, Val.Null, 16d, default(Val)), 16777215d, J.A(0d, 0.6d, 0d));
{ double i_123 = 0d;
for (; (i_123 < 4d); i_123++) { { double x_124 = ((i_123 - 1.5d) * 0.5d);
_ = J.M(s_121, N.add, ref S[304], M_beasts.tube_10(J.A(J.A(x_124, 1d, 0d), J.A((x_124 * 1.4d), 2d, 0.15d), J.A((x_124 * 1.5d), 2.7d, 0.75d), J.A((x_124 * 1.3d), 2.8d, 1.35d)), J.A(0.25d, 0.22d, 0.17d, 0.05d), 8d, 10d, default(Val)), 16777215d);
} } }
_ = J.M(s_121, N.add, ref S[305], M_beasts.tube_10(J.A(J.A(0.8d, 0.4d, 0d), J.A(1.5d, 0.9d, 0.4d), J.A(1.5d, 1.5d, 0.95d)), J.A(0.27d, 0.2d, 0.05d), 8d, 8d, default(Val)), 16777215d);
geo_122 = J.M(s_121, N.geo, ref S[306]);
_ = J.Set(self, N.hands, ref S[316], J.M(HANDS_33, N.map, ref S[307], J.F2((_19, p19_0, i_127) => { Val x_125 = J.At(p19_0, 0d);
Val z_126 = J.At(p19_0, 1d);
Val o_128 = (Val)new Three.Mesh(geo_122, m_120);
_ = J.M(J.Get(o_128, N.scale, ref S[308]), N.setScalar, ref S[309], 1.5d);
_ = J.Set(o_128, N.visible, ref S[310], false);
_ = J.Set(J.Get(o_128, N.userData, ref S[312]), N.crisp, ref S[313], true);
_ = J.M(J.Get(self, N.props, ref S[314]), N.add, ref S[315], o_128);
return J.O(L8, o_128, at_29(x_125, z_126, 0d), at_29(x_125, z_126, 0d), 0d, i_127, 0d, Val.Null);
})));
return default(Val);
}
public static Val Hollin_36_thorns(Val self) { Val s_129 = J.New((Val)M_beasts.Sculpt_13);
Val R_130 = rng_28(88d);
{ double i_132 = 0d;
for (; (i_132 < 5d); i_132++) { { double a_133 = (((i_132 / 5d) * TAU_26) + 0.3d);
_ = J.M(s_129, N.add, ref S[317], M_beasts.tube_10(J.A(J.A((Lib.Cos(a_133) * 0.5d), (-0.4d), (Lib.Sin(a_133) * 0.5d)), J.A((Lib.Cos((a_133 + 1d)) * 1.5d), 1.8d, (Lib.Sin((a_133 + 1d)) * 1.5d)), J.A((Lib.Cos((a_133 + 2.2d)) * 0.9d), 3.4d, (Lib.Sin((a_133 + 2.2d)) * 0.9d)), J.A((Lib.Cos((a_133 + 3d)) * 1.7d), J.Add((Val)(4.6d), J.C(R_130)), (Lib.Sin((a_133 + 3d)) * 1.7d))), J.A(0.34d, 0.27d, 0.18d, 0.03d), 8d, 14d, default(Val)), 3812410d);
{ double k_134 = 0d;
for (; (k_134 < 9d); k_134++) { { _ = J.M(s_129, N.add, ref S[318], (Val)new Three.ConeGeometry(0.1d, 0.55d, 5d), 6965850d, J.A((Lib.Cos((a_133 + (k_134 * 0.33d))) * (0.8d + ((k_134 % 4d) * 0.24d))), (0.6d + (k_134 * 0.45d)), (Lib.Sin((a_133 + (k_134 * 0.33d))) * (0.8d + ((k_134 % 4d) * 0.24d)))), J.A((J.N(J.C(R_130)) * 3d), (J.N(J.C(R_130)) * 3d), (J.N(J.C(R_130)) * 3d)));
} } }
} } }
Val geo_131 = J.M(s_129, N.geo, ref S[319]);
_ = J.Set(self, N.th, ref S[320], J.A());
{ double i_135 = 0d;
for (; (i_135 < 26d); i_135++) { { double a_136 = ((i_135 / 26d) * TAU_26);
Val p_137 = at_29((Val)((J.Xn(J.Get(M_world.HOLL_124, N.well, ref S[321]), ref S[322]) + (Lib.Cos(a_136) * 26d))), (Val)((J.Zn(J.Get(M_world.HOLL_124, N.well, ref S[323]), ref S[324]) + (Lib.Sin(a_136) * 26d))), 0d);
Val m_138 = (Val)new Three.Mesh(geo_131, J.Get(self, N.clay, ref S[325]));
_ = J.Set(m_138, N.castShadow, ref S[326], true);
_ = J.Set(J.Get(m_138, N.userData, ref S[328]), N.crisp, ref S[329], true);
_ = J.M(J.Get(m_138, N.position, ref S[330]), N.copy, ref S[331], p_137);
_ = J.Set(J.Get(m_138, N.rotation, ref S[333]), N.y, ref S[334], (i_135 * 2.1d));
_ = J.M(J.Get(m_138, N.scale, ref S[335]), N.setScalar, ref S[336], 1.15d);
_ = J.Set(m_138, N.visible, ref S[339], !J.T(J.Get(J.Get(self, N.S, ref S[337]), N.open, ref S[338])));
_ = J.M(J.Get(self, N.props, ref S[340]), N.add, ref S[341], m_138);
Val c_139 = J.O(L9, J.X(p_137, ref S[342]), J.Z(p_137, ref S[343]), 2.7d, (J.Yn(p_137, ref S[344]) + 1.5d), (J.Yn(p_137, ref S[345]) - 2d));
if (!J.T(J.Get(J.Get(self, N.S, ref S[346]), N.open, ref S[347]))) { _ = J.M(M_world.colliders_154, N.push, ref S[348], c_139);
}
_ = J.M(J.Get(self, N.th, ref S[349]), N.push, ref S[350], J.O(L10, m_138, p_137, c_139, !J.T(J.Get(J.Get(self, N.S, ref S[351]), N.open, ref S[352]))));
} } }
return default(Val);
}
public static Val Hollin_36_breakThorn(Val self, Val q_140) { if (!J.T(J.Get(q_140, N.on, ref S[353]))) { return default(Val);
}
_ = J.Set(q_140, N.on, ref S[354], false);
_ = J.Set(J.Get(q_140, N.m, ref S[356]), N.visible, ref S[357], false);
double i_141 = J.N(J.M(M_world.colliders_154, N.indexOf, ref S[358], J.Get(q_140, N.c, ref S[359])));
if ((i_141 >= 0d)) { _ = J.M(M_world.colliders_154, N.splice, ref S[360], i_141, 1d);
}
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = M_fx.burst_22(J.M(J.M(v_24, N.copy, ref S[361], J.Get(q_140, N.p, ref S[362])), N.setY, ref S[363], (J.Yn(J.Get(q_140, N.p, ref S[364]), ref S[365]) + 2d)), J.O(L11, 34d, 6965850d, 9d, 0.7d, 0.5d, 4d));
return default(Val);
}
public static Val Hollin_36_inMist(Val self, Val p_142) { return (Val)((((J.Gn(self, N.mk, ref S[367]) > 0.5d) && (J.Yn(p_142, ref S[369]) < (J.N(MIST_30) - 0.6d))) && (Lib.Hypot((J.Xn(p_142, ref S[374]) - J.Xn(M_world.HOLL_124, ref S[375])), (J.Zn(p_142, ref S[376]) - J.Zn(M_world.HOLL_124, ref S[377]))) < 88d)));
}
public static Val Hollin_36_mist(Val self, Val dt_143) { Val pl_145 = default(Val);
Val G_144 = J.Get(self, N.G, ref S[378]);
pl_145 = J.Get(G_144, N.player, ref S[379]);
_ = J.Set(self, N.mk, ref S[387], (J.Gn(self, N.mk, ref S[380]) + (((J.T(J.Get(J.Get(self, N.S, ref S[381]), N.open, ref S[382])) ? 0d : (J.T(J.Get(self, N.met, ref S[383])) ? 0.12d : (J.T(J.Get(J.Get(self, N.S, ref S[384]), N.land, ref S[385])) ? 0.32d : 1d))) - J.Gn(self, N.mk, ref S[386])) * Lib.Min(1d, (J.N(dt_143) * 0.7d)))));
_ = J.M(J.Get(self, N.ml, ref S[388]), N.forEach, ref S[389], J.F2((_24, m_148, i_149) => { _ = J.Set(m_148, N.visible, ref S[392], (J.Gn(self, N.mk, ref S[391]) > 0.02d));
_ = J.Set(J.Get(m_148, N.material, ref S[395]), N.opacity, ref S[396], (0.88d * J.Gn(self, N.mk, ref S[394])));
_ = J.M(J.Get(J.Get(J.Get(m_148, N.material, ref S[397]), N.map, ref S[398]), N.offset, ref S[399]), N.set, ref S[400], ((J.N(J.Get(self, N.t, ref S[401])) * 0.006d) * (J.T(i_149) ? 1d : (-1.4d))), ((J.N(J.Get(self, N.t, ref S[402])) * 0.004d) * (J.T(i_149) ? (-1d) : 0.6d)));
_ = J.Set(J.Get(m_148, N.position, ref S[406]), N.y, ref S[407], ((((J.N(MIST_30) - 1.1d) + (J.N(i_149) * 1.1d)) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[404])) * 0.5d)), i_149))) * 0.12d)) - ((1d - J.Gn(self, N.mk, ref S[405])) * 3d)));
return default(Val);
}));
Val walk_146 = (J.T(out Val t24, (Val)((!J.T(J.Get(J.Get(self, N.nine, ref S[408]), N.on, ref S[409])) && !J.T(J.Get(G_144, N.hang, ref S[410]))))) ? J.M(self, N.inMist, ref S[411], J.Get(pl_145, N.pos, ref S[412])) : t24);
Val warm_147 = (J.T(out Val t26, (J.T(out Val t27, J.M(J.Get(self, N.lamps, ref S[413]), N.some, ref S[414], J.F1((_25, l_150) => (J.T(out Val t28, J.Get(l_150, N.lit, ref S[415])) ? (Val)((Lib.Hypot((J.Xn(J.Get(l_150, N.@base, ref S[424]), ref S[425]) - J.Xn(J.Get(pl_145, N.pos, ref S[426]), ref S[427])), (J.Zn(J.Get(l_150, N.@base, ref S[428]), ref S[429]) - J.Zn(J.Get(pl_145, N.pos, ref S[430]), ref S[431]))) < 5.5d)) : t28)))) ? t27 : J.Get(self, N.met, ref S[432]))) ? t26 : (Val)(!!J.T(J.Get(self, N.boss, ref S[433]))));
if (((J.T(walk_146) && !J.T(warm_147)) && !J.T(J.Get(G_144, N.peace, ref S[434])))) { _ = J.Set(self, N.breath, ref S[436], (J.Gn(self, N.breath, ref S[435]) - (J.N(dt_143) / 6.5d)));
} else { _ = J.Set(self, N.breath, ref S[438], (J.Gn(self, N.breath, ref S[437]) + (J.N(dt_143) / (J.T(warm_147) ? 0.9d : 2d))));
}
_ = J.Set(self, N.breath, ref S[440], Lib.Max(0d, Lib.Min(1d, J.Gn(self, N.breath, ref S[439]))));
if ((((!J.T(J.M(self, N.inMist, ref S[441], J.Get(pl_145, N.pos, ref S[442]))) && J.T(J.Get(pl_145, N.grounded, ref S[443]))) && !J.T(J.Get(G_144, N.hang, ref S[444]))) && J.Eq(J.Get(G_144, N.level, ref S[445]), (Val)("holl")))) { _ = J.M((J.T(out Val t29, J.Get(self, N.dry, ref S[446])) ? t29 : (Val)J.Set(self, N.dry, ref S[447], (Val)new Three.Vector3())), N.copy, ref S[448], J.Get(pl_145, N.pos, ref S[449]));
}
if ((J.T(walk_146) && J.T(warm_147))) { _ = J.M((J.T(out Val t30, J.Get(self, N.dry, ref S[450])) ? t30 : (Val)J.Set(self, N.dry, ref S[451], (Val)new Three.Vector3())), N.copy, ref S[452], J.Get(pl_145, N.pos, ref S[453]));
}
_ = J.Set(J.Get(J.Get(self, N.dark, ref S[460]), N.style, ref S[461]), N.opacity, ref S[462], (J.Eq(J.Get(G_144, N.level, ref S[456]), (Val)("holl")) ? J.M((Val)(Lib.Max(((J.T(walk_146) && !J.T(J.Get(self, N.met, ref S[457]))) ? 0.45d : 0d), ((1d - J.Gn(self, N.breath, ref S[458])) * 1.02d))), N.toFixed, ref S[459], 3d) : (Val)(0d)));
if (((J.T(walk_146) && (J.Gn(self, N.breath, ref S[464]) < 0.4d)) && (Math.Floor((J.N(J.Get(self, N.t, ref S[465])) * 3d)) != Math.Floor(((J.N(J.Get(self, N.t, ref S[466])) - J.N(dt_143)) * 3d))))) { _ = M_audio.sfx_20((Val)("land"), default(Val));
_ = M_input.rumble_8(0.3d, 0.1d, 60d);
}
if (((J.Gn(self, N.breath, ref S[468]) <= 0d) && J.T(walk_146))) { _ = J.Set(self, N.breath, ref S[469], 1d);
_ = J.Set(pl_145, N.iframes, ref S[470], 0d);
_ = J.M(pl_145, N.hurt, ref S[471], J.M(v_24, N.copy, ref S[472], J.Get(pl_145, N.pos, ref S[473])), G_144);
if ((J.Gn(pl_145, N.hp, ref S[475]) > 0d)) { _ = J.M(pl_145, N.teleport, ref S[476], J.M(J.M((J.T(out Val t32, J.Get(self, N.dry, ref S[477])) ? t32 : at_29((Val)(0d), (Val)((-70d)), 0d)), N.clone, ref S[478]), N.add, ref S[479], (Val)new Three.Vector3(0d, 0.4d, 0d)));
_ = M_fx.burst_22(J.Get(pl_145, N.pos, ref S[480]), J.O(L12, 40d, 16767120d, 5d, 0.8d, 0.5d));
}
}
return default(Val);
}
public static Val Hollin_36_grab(Val self, Val dt_151) { Val G_152 = J.Get(self, N.G, ref S[481]);
Val pl_153 = J.Get(G_152, N.player, ref S[482]);
Val rides_154 = J.M(J.Get(self, N.houses, ref S[483]), N.find, ref S[484], J.F1((_27, h_158) => J.Get(h_158, N.on, ref S[485])));
Val q_155 = (J.T(rides_154) ? J.Get(rides_154, N.pos, ref S[486]) : J.Get(pl_153, N.pos, ref S[487]));
bool act_156 = ((((J.Gn(self, N.mk, ref S[489]) > 0.5d) && !J.T(J.Get(self, N.met, ref S[490]))) && !J.T(J.Get(G_152, N.peace, ref S[491]))) && !J.T(J.Get(self, N.boss, ref S[492])));
double nw_157 = Lib.Hypot((J.Xn(q_155, ref S[493]) - J.Xn(J.Get(self, N.wellAt, ref S[494]), ref S[495])), (J.Zn(q_155, ref S[496]) - J.Zn(J.Get(self, N.wellAt, ref S[497]), ref S[498])));
{ Arr t33 = J.It(J.Get(self, N.hands, ref S[499])); for (int it33 = 0; it33 < t33.n; it33++) { Val h_159 = t33.a[it33];
{ _ = J.Set(h_159, N.t, ref S[501], J.Add(J.Get(h_159, N.t, ref S[500]), dt_151));
_ = J.Set(h_159, N.cd, ref S[503], Lib.Max(0d, (J.N(J.Get(h_159, N.cd, ref S[502])) - J.N(dt_151))));
double d_160 = Lib.Hypot((J.Xn(J.Get(h_159, N.p, ref S[504]), ref S[505]) - J.Xn(q_155, ref S[506])), (J.Zn(J.Get(h_159, N.p, ref S[507]), ref S[508]) - J.Zn(q_155, ref S[509])));
Val low_161 = (J.T(rides_154) ? (Val)(!J.T(J.Get(rides_154, N.air, ref S[510]))) : J.M(self, N.inMist, ref S[511], J.Get(pl_153, N.pos, ref S[512])));
if (J.T(J.Get(h_159, N.on, ref S[513]))) { Val r_163 = J.Get(h_159, N.on, ref S[514]);
_ = J.Set(J.Get(h_159, N.p, ref S[519]), N.x, ref S[520], (J.Xn(J.Get(r_163, N.pos, ref S[516]), ref S[517]) + (Lib.Cos(J.Gn(h_159, N.ang, ref S[518])) * 3d)));
_ = J.Set(J.Get(h_159, N.p, ref S[525]), N.z, ref S[526], (J.Zn(J.Get(r_163, N.pos, ref S[522]), ref S[523]) + (Lib.Sin(J.Gn(h_159, N.ang, ref S[524])) * 3d)));
if ((!J.T(J.Get(r_163, N.on, ref S[527])) || !J.T(J.Get(r_163, N.held, ref S[528])))) { _ = J.Set(h_159, N.on, ref S[529], Val.Null);
_ = J.Set(h_159, N.cd, ref S[530], 7d);
}
} else if ((((((act_156 && !J.T(J.Get(h_159, N.cd, ref S[531]))) && J.T(low_161)) && (d_160 < (J.T(rides_154) ? 5d : 3.2d))) && (!J.T(rides_154) || (J.N(J.Get(rides_154, N.held, ref S[533])) < 2d))) && (J.N(J.Get(h_159, N.k, ref S[535])) > 0.7d))) { if (J.T(rides_154)) { _ = J.Set(h_159, N.on, ref S[536], rides_154);
_ = J.Set(h_159, N.ang, ref S[545], Lib.Atan2((J.Zn(J.Get(h_159, N.p, ref S[537]), ref S[538]) - J.Zn(J.Get(rides_154, N.pos, ref S[539]), ref S[540])), (J.Xn(J.Get(h_159, N.p, ref S[541]), ref S[542]) - J.Xn(J.Get(rides_154, N.pos, ref S[543]), ref S[544]))));
_ = (J.N(J.Set(rides_154, N.held, ref S[547], J.N(J.Get(rides_154, N.held, ref S[546])) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = M_input.rumble_8(0.7d, 0.4d, 200d);
_ = J.M(G_152, N.shake, ref S[548], 0.2d);
_ = J.M(self, N.once, ref S[549], "held", "nettie", "They've grabbed hold of its feet! Make it jump!", 5d);
} else { _ = J.Set(h_159, N.cd, ref S[550], 4d);
_ = J.Set(self, N.breath, ref S[552], (J.Gn(self, N.breath, ref S[551]) - 0.3d));
_ = J.Set(pl_153, N.hurtT, ref S[553], 0.3d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.Set(J.Tmp(out Val t36, J.Get(pl_153, N.vel, ref S[554])), N.x, ref S[560], (J.Xn(t36, ref S[555]) + ((J.Xn(J.Get(pl_153, N.pos, ref S[556]), ref S[557]) - J.Xn(J.Get(h_159, N.p, ref S[558]), ref S[559])) * 4d)));
_ = J.Set(J.Tmp(out Val t37, J.Get(pl_153, N.vel, ref S[561])), N.z, ref S[567], (J.Zn(t37, ref S[562]) + ((J.Zn(J.Get(pl_153, N.pos, ref S[563]), ref S[564]) - J.Zn(J.Get(h_159, N.p, ref S[565]), ref S[566])) * 4d)));
}
}

Val up_162 = (J.T(out Val t38, (Val)(act_156)) ? (J.T(out Val t39, J.Get(h_159, N.on, ref S[568])) ? t39 : (Val)(((!J.T(J.Get(h_159, N.cd, ref S[569])) && (d_160 < 15d)) && !(J.T(rides_154) && (nw_157 < 20d))))) : t38);
_ = J.Set(h_159, N.k, ref S[572], J.Add(J.Get(h_159, N.k, ref S[570]), (Val)((((J.T(up_162) ? 1d : 0d) - J.N(J.Get(h_159, N.k, ref S[571]))) * Lib.Min(1d, (J.N(dt_151) * (J.T(up_162) ? 2.2d : 4d)))))));
if (((!J.T(J.Get(h_159, N.on, ref S[573])) && J.T(up_162)) && (d_160 > 2d))) { double sp_164 = (J.T(rides_154) ? 4d : 2.4d);
_ = J.Set(J.Tmp(out Val t41, J.Get(h_159, N.p, ref S[574])), N.x, ref S[579], (J.Xn(t41, ref S[575]) + ((((J.Xn(q_155, ref S[576]) - J.Xn(J.Get(h_159, N.p, ref S[577]), ref S[578])) / d_160) * sp_164) * J.N(dt_151))));
_ = J.Set(J.Tmp(out Val t42, J.Get(h_159, N.p, ref S[580])), N.z, ref S[585], (J.Zn(t42, ref S[581]) + ((((J.Zn(q_155, ref S[582]) - J.Zn(J.Get(h_159, N.p, ref S[583]), ref S[584])) / d_160) * sp_164) * J.N(dt_151))));
} else if ((J.N(J.Get(h_159, N.cd, ref S[587])) > 0d)) { _ = J.Set(J.Tmp(out Val t43, J.Get(h_159, N.p, ref S[588])), N.x, ref S[594], (J.Xn(t43, ref S[589]) + ((J.Xn(J.Get(h_159, N.home, ref S[590]), ref S[591]) - J.Xn(J.Get(h_159, N.p, ref S[592]), ref S[593])) * J.N(dt_151))));
_ = J.Set(J.Tmp(out Val t44, J.Get(h_159, N.p, ref S[595])), N.z, ref S[601], (J.Zn(t44, ref S[596]) + ((J.Zn(J.Get(h_159, N.home, ref S[597]), ref S[598]) - J.Zn(J.Get(h_159, N.p, ref S[599]), ref S[600])) * J.N(dt_151))));
}

_ = J.Set(J.Get(h_159, N.o, ref S[605]), N.visible, ref S[606], (J.N(J.Get(h_159, N.k, ref S[604])) > 0.03d));
if (J.T(J.Get(J.Get(h_159, N.o, ref S[607]), N.visible, ref S[608]))) { double gy_165 = M_world.groundAt_144(J.Xn(J.Get(h_159, N.p, ref S[609]), ref S[610]), J.Zn(J.Get(h_159, N.p, ref S[611]), ref S[612]), 1000000000d);
_ = J.M(J.Get(J.Get(h_159, N.o, ref S[613]), N.position, ref S[614]), N.set, ref S[615], J.X(J.Get(h_159, N.p, ref S[616]), ref S[617]), ((gy_165 + (J.T(rides_154) ? 1.2d : 0.2d)) - (5d * (1d - J.N(J.Get(h_159, N.k, ref S[618]))))), J.Z(J.Get(h_159, N.p, ref S[619]), ref S[620]));
_ = J.M(J.Get(J.Get(h_159, N.o, ref S[621]), N.rotation, ref S[622]), N.set, ref S[623], ((0.15d + (Lib.Sin((J.N(J.Get(h_159, N.t, ref S[624])) * 2d)) * 0.12d)) + (J.T(J.Get(h_159, N.on, ref S[625])) ? 0.3d : 0d)), Lib.Atan2((J.Xn(q_155, ref S[626]) - J.Xn(J.Get(h_159, N.p, ref S[627]), ref S[628])), (J.Zn(q_155, ref S[629]) - J.Zn(J.Get(h_159, N.p, ref S[630]), ref S[631]))), (Lib.Sin((J.N(J.Get(h_159, N.t, ref S[632])) * 1.4d)) * 0.16d));
}
} } }
return default(Val);
}
public static Val Hollin_36_freed(Val self, Val h_166) { Val q_167 = J.M(J.Get(self, N.hands, ref S[633]), N.find, ref S[634], J.F1((_29, x_168) => (Val)(J.Eq(J.Get(x_168, N.on, ref S[635]), h_166))));
if (J.T(q_167)) { _ = J.Set(q_167, N.on, ref S[636], Val.Null);
_ = J.Set(q_167, N.cd, ref S[637], 8d);
_ = M_fx.burst_22(J.Get(J.Get(q_167, N.o, ref S[638]), N.position, ref S[639]), J.O(L11, 40d, 9399551d, 9d, 0.7d, 0.6d, 4d));
_ = M_audio.sfx_20((Val)("pop"), default(Val));
}
return default(Val);
}
public static Val Hollin_36_stomped(Val self, Val p_169, Val h_170) { { Arr t46 = J.It(J.Get(self, N.hands, ref S[640])); for (int it46 = 0; it46 < t46.n; it46++) { Val q_171 = t46.a[it46];
{ if (((J.N(J.Get(q_171, N.k, ref S[642])) > 0.2d) && (Lib.Hypot((J.Xn(J.Get(q_171, N.p, ref S[649]), ref S[650]) - J.Xn(p_169, ref S[651])), (J.Zn(J.Get(q_171, N.p, ref S[652]), ref S[653]) - J.Zn(p_169, ref S[654]))) < 8d))) { _ = J.Set(q_171, N.on, ref S[655], Val.Null);
_ = J.Set(q_171, N.cd, ref S[656], 9d);
_ = J.Set(q_171, N.k, ref S[657], 0.3d);
_ = M_fx.burst_22(J.M(J.M(v_24, N.copy, ref S[658], J.Get(q_171, N.p, ref S[659])), N.setY, ref S[660], MIST_30), J.O(L12, 26d, 9399551d, 8d, 0.7d, 0.6d));
}
} } }
_ = J.Set(h_170, N.held, ref S[661], 0d);
{ Arr t47 = J.It(J.Get(self, N.th, ref S[662])); for (int it47 = 0; it47 < t47.n; it47++) { Val q_172 = t47.a[it47];
{ if ((J.T(J.Get(q_172, N.on, ref S[663])) && (Lib.Hypot((J.Xn(J.Get(q_172, N.p, ref S[670]), ref S[671]) - J.Xn(p_169, ref S[672])), (J.Zn(J.Get(q_172, N.p, ref S[673]), ref S[674]) - J.Zn(p_169, ref S[675]))) < 7.5d))) { _ = J.M(self, N.breakThorn, ref S[676], q_172);
}
} } }
_ = J.M(self, N.hitAt, ref S[677], p_169, 8.5d, 3d, true);
return default(Val);
}
public static Val Hollin_36_giant(Val self) { Val g_173 = default(Val);
Val m_174 = default(Val);
Val s_177 = default(Val);
Val am_179 = default(Val);
Val fist_180 = default(Val);
g_173 = J.Set(self, N.gg, ref S[678], (Val)new Three.Group());
m_174 = M_entities.gloomMat_58(default(Val));
Val bd_175 = (Val)new Three.Mesh(M_entities.sootGeo_59(4.6d, J.A(J.A(1.57d, (-0.3d), 1.8d, 1d), J.A(0.4d, 0.2d, 1.7d, 0.9d), J.A(2.7d, 0.2d, 1.7d, 0.9d), J.A(1.1d, 0.7d, 1.5d, 0.8d), J.A(2.1d, 0.7d, 1.5d, 0.8d)), 1.15d), m_174);
_ = J.Set(J.Get(bd_175, N.position, ref S[680]), N.y, ref S[681], 5d);
_ = J.M(g_173, N.add, ref S[682], bd_175);
_ = J.Set(self, N.gb, ref S[683], bd_175);
Val em_176 = J.Set(self, N.gem, ref S[684], (Val)new Three.MeshBasicMaterial(J.O(L6, 16773296d)));
{ Arr t49 = (kept154 ??= J.It(J.A((-1d), 1d))); for (int it49 = 0; it49 < t49.n; it49++) { Val e_181 = t49.a[it49];
{ Val q_182 = (Val)new Three.Mesh(M_entities.sulkEye_60(0.85d, e_181, 0.25d, 0.45d), em_176);
_ = J.M(J.Get(q_182, N.position, ref S[685]), N.set, ref S[686], (J.N(e_181) * 1.5d), 6.6d, 4.1d);
_ = J.M(g_173, N.add, ref S[687], q_182);
} } }
s_177 = J.New((Val)M_beasts.Sculpt_13);
Val box_178(double x_183, double y_184, double z_185, double sx_186, double sy_187, double sz_188, Val c_189, Val p32_7) { Val e_190 = J.Def(p32_7) ? p32_7 : J.A(0d, 0d, 0d);
return J.M(s_177, N.add, ref S[688], (Val)new Three.BoxGeometry(sx_186, sy_187, sz_188), c_189, J.A(x_183, y_184, z_185), e_190); }
_ = box_178(0d, 1.6d, 0d, 7d, 3.4d, 5d, (Val)(14207144d), default(Val));
{ Arr t50 = (kept155 ??= J.It(J.A((-1d), 1d))); for (int it50 = 0; it50 < t50.n; it50++) { Val e_191 = t50.a[it50];
{ { Arr t51 = (kept156 ??= J.It(J.A((-1d), 1d))); for (int it51 = 0; it51 < t51.n; it51++) { Val f_192 = t51.a[it51];
{ _ = box_178((J.N(e_191) * 3.5d), 1.6d, (J.N(f_192) * 2.5d), 0.4d, 3.6d, 0.4d, (Val)(5913638d), default(Val));
} } }
{ double i_193 = 0d;
for (; (i_193 < 9d); i_193++) { { _ = box_178((J.N(e_191) * (3.6d - (i_193 * 0.4d))), (3.4d + (i_193 * 0.32d)), 0d, 0.62d, 0.16d, 5.9d, J.At(J.A(8010290d, 9062972d, 6960176d), (i_193 % 3d)), J.A(0d, 0d, ((-J.N(e_191)) * 0.67d)));
} } }
{ double i_194 = (-1d);
for (; (i_194 < 2d); i_194++) { { _ = box_178((J.N(e_191) * 2.2d), 1.7d, (i_194 * 0d), 0.1d, 0.1d, 0.1d, (Val)(5913638d), default(Val));
} } }
} } }
{ Val t_195 = (Val)new Three.Shape();
_ = J.M(t_195, N.moveTo, ref S[689], (-3.5d), 0d);
_ = J.M(t_195, N.lineTo, ref S[690], 3.5d, 0d);
_ = J.M(t_195, N.lineTo, ref S[691], 0d, 2.75d);
_ = J.M(s_177, N.add, ref S[692], (Val)new Three.ExtrudeGeometry(t_195, J.O(L13, 5d, false)), 13483420d, J.A(0d, 3.2d, (-2.5d)));
}
_ = box_178(0d, 6.8d, 0d, 1.6d, 2.2d, 1.6d, (Val)(14207144d), default(Val));
_ = J.M(s_177, N.add, ref S[693], (Val)new Three.ConeGeometry(1.5d, 2.2d, 4d), 8010290d, J.A(0d, 9d, 0d), J.A(0d, 0.785d, 0d));
_ = J.M(s_177, N.add, ref S[694], J.M((Val)new Three.CylinderGeometry(0.55d, 0.55d, 0.14d, 20d), N.rotateX, ref S[695], (Math.PI / 2d)), 16446688d, J.A(0d, 7.1d, 0.85d));
_ = box_178(0d, 7.25d, 0.95d, 0.07d, 0.4d, 0.04d, (Val)(2761248d), default(Val));
_ = box_178(0.13d, 7.1d, 0.95d, 0.3d, 0.07d, 0.04d, (Val)(2761248d), default(Val));
_ = box_178(0d, 1.1d, 2.55d, 1.7d, 2.4d, 0.2d, (Val)(4876874d), default(Val));
{ Arr t52 = (kept157 ??= J.It(J.A((-1d), 1d))); for (int it52 = 0; it52 < t52.n; it52++) { Val e_196 = t52.a[it52];
{ _ = box_178((J.N(e_196) * 2.2d), 1.9d, 2.55d, 1d, 1.3d, 0.12d, (Val)(2763320d), default(Val));
} } }
_ = J.Set(self, N.hall, ref S[698], J.M(s_177, N.mesh, ref S[696], J.Get(self, N.clay, ref S[697]), g_173, J.A(0d, 9.4d, 0d)));
_ = J.Set(J.Get(J.Get(self, N.hall, ref S[701]), N.rotation, ref S[702]), N.z, ref S[703], 0.14d);
_ = J.Set(self, N.gold, ref S[704], M_fx.glowSprite_24((Val)(16760906d), 9d, 0.85d));
_ = J.M(J.Get(J.Get(self, N.gold, ref S[705]), N.position, ref S[706]), N.set, ref S[707], 0d, 7.1d, 1.6d);
_ = J.M(J.Get(self, N.hall, ref S[708]), N.add, ref S[709], J.Get(self, N.gold, ref S[710]));
_ = J.Set(self, N.piece, ref S[711], M_road.chunk_26(1.1d, 5d));
_ = J.Set(J.Get(self, N.piece, ref S[713]), N.visible, ref S[714], false);
_ = J.Set(J.Get(J.Get(self, N.piece, ref S[717]), N.userData, ref S[718]), N.global, ref S[719], false);
_ = J.Set(J.Get(J.Get(self, N.piece, ref S[722]), N.userData, ref S[723]), N.level, ref S[724], "holl");
_ = J.M(J.Get(J.Get(self, N.G, ref S[725]), N.scene, ref S[726]), N.add, ref S[727], J.Get(self, N.piece, ref S[728]));
am_179 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(am_179, N.add, ref S[729], M_beasts.tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.5d, 0d), J.A(0d, 1d, 0d)), J.A(1.1d, 0.8d, 0.9d), 12d, 6d, default(Val)), 16777215d);
fist_180 = (Val)new Three.Mesh(M_entities.sootGeo_59(1.7d, J.A(J.A(1.57d, 0.4d, 0.7d, 0.4d), J.A(0.7d, 0.5d, 0.7d, 0.4d)), 0.9d), m_174);
_ = J.Set(self, N.ga, ref S[736], J.M(J.A((-1d), 1d), N.map, ref S[730], J.F1((_33, e_197) => J.O(L14, e_197, J.M(am_179, N.mesh, ref S[731], m_174, g_173), (J.T(out Val t57, J.M(g_173, N.add, ref S[732], J.M(fist_180, N.clone, ref S[733]))) ? J.At(J.Get(g_173, N.children, ref S[734]), (J.Len(J.Get(g_173, N.children, ref S[735])) - 1d)) : t57), (Val)new Three.Vector3((J.N(e_197) * 6d), 2d, 2d)))));
_ = J.Set(g_173, N.visible, ref S[737], false);
_ = J.M(J.Get(self, N.props, ref S[738]), N.add, ref S[739], g_173);
_ = J.Set(self, N.ring, ref S[741], (Val)new Three.Mesh(J.M((Val)new Three.RingGeometry(0.86d, 1d, 48d), N.rotateX, ref S[740], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L15, 16765040d, true, 0d, false))));
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[744]), N.userData, ref S[745]), N.crisp, ref S[746], true);
_ = J.M(J.Get(self, N.props, ref S[747]), N.add, ref S[748], J.Get(self, N.ring, ref S[749]));
_ = J.Set(self, N.lo, ref S[752], J.O(L16, (J.T(J.Get(J.Get(self, N.S, ref S[750]), N.land, ref S[751])) ? "gone" : "wait"), at_29((Val)(20d), (Val)((-8d)), 0d), 0d, 0d, HP_31, 0d, 0d));
if (J.T(J.Get(J.Get(self, N.S, ref S[753]), N.land, ref S[754]))) { _ = J.M(self, N.hallHome, ref S[755]);
}
return default(Val);
}
public static Val Hollin_36_hallHome(Val self) { _ = J.Set(J.Get(self, N.gold, ref S[757]), N.visible, ref S[758], false);
Val p_198 = at_29((Val)(0d), (Val)((-106d)), 0d);
_ = J.M(J.Get(J.Get(self, N.hall, ref S[759]), N.parent, ref S[760]), N.remove, ref S[761], J.Get(self, N.hall, ref S[762]));
_ = J.M(J.Get(self, N.props, ref S[763]), N.add, ref S[764], J.Get(self, N.hall, ref S[765]));
_ = J.M(J.Get(J.Get(self, N.hall, ref S[766]), N.position, ref S[767]), N.copy, ref S[768], p_198);
_ = J.M(J.Get(J.Get(self, N.hall, ref S[769]), N.rotation, ref S[770]), N.set, ref S[771], 0d, 0d, 0d);
_ = J.M(M_world.colliders_154, N.push, ref S[772], J.O(L5, J.X(p_198, ref S[773]), J.Z(p_198, ref S[774]), 3.6d, (J.Yn(p_198, ref S[775]) + 5d)));
return default(Val);
}
public static Val Hollin_36_get_boss(Val self) { Val m_199 = default(Val);
m_199 = J.Get(self, N.lo, ref S[776]);
return (J.T(J.M(J.A("wait", "gone"), N.includes, ref S[777], J.Get(m_199, N.mode, ref S[778]))) ? Val.Null : (J.T(out Val t60, J.Get(self, N.bo, ref S[779])) ? t60 : (Val)J.Set(self, N.bo, ref S[783], (Val)J.O0().Put(N.name, "The Landlord").Put(N.maxHp, HP_31).Getter(N.hp, J.F0((self36) => { return J.Get(m_199, N.hp, ref S[780]);
})).Getter(N.dead, J.F0((self37) => { return (Val)((J.Gn(m_199, N.hp, ref S[782]) <= 0d));
})))));
}
public static Val Hollin_36_aimFor(Val self, Val h_200) { Val m_201 = J.Get(self, N.lo, ref S[784]);
if (((J.T(J.Get(self, N.boss, ref S[785])) && (J.Gn(m_201, N.hp, ref S[787]) > 0d)) && (Lib.Hypot((J.Xn(J.Get(m_201, N.p, ref S[796]), ref S[797]) - J.Xn(J.Get(h_200, N.pos, ref S[798]), ref S[799])), (J.Zn(J.Get(m_201, N.p, ref S[800]), ref S[801]) - J.Zn(J.Get(h_200, N.pos, ref S[802]), ref S[803]))) < 48d))) { return J.M(J.M(v2_25, N.set, ref S[804], J.X(J.Get(m_201, N.p, ref S[805]), ref S[806]), (J.Yn(J.Get(m_201, N.p, ref S[807]), ref S[808]) + 6d), J.Z(J.Get(m_201, N.p, ref S[809]), ref S[810])), N.clone, ref S[811]);
}
Val best_202 = Val.Null;
double bd_203 = 34d;
{ Arr t61 = J.It(J.Get(J.Get(self, N.G, ref S[812]), N.gloomlings, ref S[813])); for (int it61 = 0; it61 < t61.n; it61++) { Val g_204 = t61.a[it61];
{ if (!J.T(J.Get(g_204, N.dead, ref S[814]))) { double d_205 = Lib.Hypot((J.Xn(J.Get(g_204, N.pos, ref S[815]), ref S[816]) - J.Xn(J.Get(h_200, N.pos, ref S[817]), ref S[818])), (J.Zn(J.Get(g_204, N.pos, ref S[819]), ref S[820]) - J.Zn(J.Get(h_200, N.pos, ref S[821]), ref S[822])));
double t_206 = Math.Abs(wrap_27((Lib.Atan2((J.Xn(J.Get(g_204, N.pos, ref S[823]), ref S[824]) - J.Xn(J.Get(h_200, N.pos, ref S[825]), ref S[826])), (J.Zn(J.Get(g_204, N.pos, ref S[827]), ref S[828]) - J.Zn(J.Get(h_200, N.pos, ref S[829]), ref S[830]))) - J.Gn(h_200, N.yaw, ref S[831]))));
if (((d_205 < bd_203) && (t_206 < 0.9d))) { _ = (bd_203 = d_205);
_ = (best_202 = J.Get(g_204, N.pos, ref S[832]));
}
}
} } }
return best_202;
}
public static Val Hollin_36_ballHit(Val self, Val p_207) { return (Val)(((!!J.T(J.Get(self, N.boss, ref S[833])) && (Lib.Hypot((J.Xn(J.Get(J.Get(self, N.lo, ref S[842]), N.p, ref S[843]), ref S[844]) - J.Xn(p_207, ref S[845])), (J.Zn(J.Get(J.Get(self, N.lo, ref S[846]), N.p, ref S[847]), ref S[848]) - J.Zn(p_207, ref S[849]))) < 5d)) && (J.Yn(p_207, ref S[854]) < (J.Yn(J.Get(J.Get(self, N.lo, ref S[855]), N.p, ref S[856]), ref S[857]) + 11d))));
}
public static Val Hollin_36_hitAt(Val self, Val p_208, Val r_209, Val n_210, Val heavy_211) { Val m_212 = J.Get(self, N.lo, ref S[858]);
Val G_213 = J.Get(self, N.G, ref S[859]);
if (((!J.T(J.Get(self, N.boss, ref S[860])) || (J.Gn(m_212, N.hp, ref S[862]) <= 0d)) || (Lib.Hypot((J.Xn(J.Get(m_212, N.p, ref S[869]), ref S[870]) - J.Xn(p_208, ref S[871])), (J.Zn(J.Get(m_212, N.p, ref S[872]), ref S[873]) - J.Zn(p_208, ref S[874]))) > J.N(J.Add(r_209, (Val)(4.5d)))))) { return default(Val);
}
if ((J.T(heavy_211) && !J.Eq(J.Get(m_212, N.mode, ref S[875]), (Val)("open")))) { _ = (n_210 = (Val)(1d));
}
if ((!J.T(heavy_211) && (J.N(J.Get(m_212, N.fire, ref S[877])) > 0d))) { _ = (n_210 = (Val)(0d));
}
if (!J.T(heavy_211)) { _ = J.Set(m_212, N.fire, ref S[878], 0.9d);
}
_ = J.Set(m_212, N.hp, ref S[880], (J.Gn(m_212, N.hp, ref S[879]) - J.N(n_210)));
if (J.T(n_210)) { _ = M_audio.sfx_20((Val)("hit"), default(Val));
if (J.NN(out Val t63, J.Get(G_213, N.hitStop, ref S[881]))) { _ = J.CS(t63, G_213, (J.T(heavy_211) ? 0.12d : 0.05d)); }
_ = M_fx.burst_22(J.M(v_24, N.set, ref S[882], J.X(J.Get(m_212, N.p, ref S[883]), ref S[884]), (J.Yn(J.Get(m_212, N.p, ref S[885]), ref S[886]) + 6d), J.Z(J.Get(m_212, N.p, ref S[887]), ref S[888])), J.O(L12, (J.T(heavy_211) ? 90d : 30d), 9399551d, 14d, 0.9d, 0.8d));
_ = J.Set(m_212, N.tilt, ref S[889], (J.T(heavy_211) ? 0.5d : 0.2d));
}
if ((J.T(heavy_211) && J.Eq(J.Get(m_212, N.mode, ref S[890]), (Val)("open")))) { _ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(G_213, N.shake, ref S[891], 0.6d);
_ = J.Set(m_212, N.mode, ref S[892], "walk");
_ = J.Set(m_212, N.t, ref S[893], (-0.8d));
_ = (J.N(J.Set(m_212, N.n, ref S[895], J.N(J.Get(m_212, N.n, ref S[894])) + 1d)) - 1d);
_ = J.M(self, N.once, ref S[896], ("l" + J.S(J.Get(m_212, N.n, ref S[897]))), "tibbs", J.At(J.A("", "You hit it right on the clock!", "It's stopped to catch its breath! Hit it again!", "Something's rattling around up in the attic!"), Lib.Min(3d, J.N(J.Get(m_212, N.n, ref S[898])))), 4d);
}
if ((J.Gn(m_212, N.hp, ref S[900]) <= 0d)) { _ = J.Set(m_212, N.mode, ref S[901], "dying");
_ = J.Set(m_212, N.t, ref S[902], 0d);
}
return default(Val);
}
public static Val Hollin_36_land(Val self, Val dt_214) { Val m_215 = J.Get(self, N.lo, ref S[903]);
Val G_216 = J.Get(self, N.G, ref S[904]);
Val pl_217 = J.Get(G_216, N.player, ref S[905]);
_ = J.Set(m_215, N.t, ref S[907], J.Add(J.Get(m_215, N.t, ref S[906]), dt_214));
_ = J.Set(m_215, N.fire, ref S[909], Lib.Max(0d, (J.N((J.T(out Val t64, J.Get(m_215, N.fire, ref S[908])) ? t64 : (Val)(0d))) - J.N(dt_214))));
if (J.Eq(J.Get(m_215, N.mode, ref S[910]), (Val)("gone"))) { return default(Val);
}
Val h_218 = J.M(J.Get(self, N.houses, ref S[911]), N.find, ref S[912], J.F1((_42, q_229) => J.Get(q_229, N.on, ref S[913])));
Val q_219 = (J.T(h_218) ? J.Get(h_218, N.pos, ref S[914]) : J.Get(pl_217, N.pos, ref S[915]));
double d_220 = Lib.Hypot((J.Xn(q_219, ref S[916]) - J.Xn(J.Get(m_215, N.p, ref S[917]), ref S[918])), (J.Zn(q_219, ref S[919]) - J.Zn(J.Get(m_215, N.p, ref S[920]), ref S[921])));
double out_221 = Lib.Hypot((J.Xn(q_219, ref S[922]) - J.Xn(M_world.HOLL_124, ref S[923])), (J.Zn(q_219, ref S[924]) - J.Zn(M_world.HOLL_124, ref S[925])));
if (J.Eq(J.Get(m_215, N.mode, ref S[926]), (Val)("wait"))) { _ = J.Set(J.Get(self, N.gg, ref S[928]), N.visible, ref S[929], false);
_ = J.Set(J.Get(self, N.ring, ref S[931]), N.visible, ref S[932], false);
if ((((((J.T(J.Get(J.Get(self, N.S, ref S[933]), N.open, ref S[934])) || J.T(J.M(self, N.strays, ref S[935]))) && J.T(h_218)) && (out_221 < 76d)) && !J.T(J.Get(G_216, N.celeb, ref S[936]))) && !J.T(J.M(J.Get(G_216, N.ui, ref S[937]), N.dialogueActive, ref S[938])))) { _ = J.Set(m_215, N.mode, ref S[939], "rise");
_ = J.Set(m_215, N.t, ref S[940], 0d);
_ = J.Set(m_215, N.hp, ref S[941], HP_31);
_ = J.M(J.Get(m_215, N.p, ref S[942]), N.copy, ref S[943], at_29((Val)(((((-Lib.Sin(J.Gn(h_218, N.yaw, ref S[944]))) * (-26d)) + J.Xn(J.Get(h_218, N.pos, ref S[945]), ref S[946])) - J.Xn(M_world.HOLL_124, ref S[947]))), (Val)((((Lib.Cos(J.Gn(h_218, N.yaw, ref S[948])) * 26d) + J.Zn(J.Get(h_218, N.pos, ref S[949]), ref S[950])) - J.Zn(M_world.HOLL_124, ref S[951]))), 0d));
double r_230 = Lib.Hypot((J.Xn(J.Get(m_215, N.p, ref S[952]), ref S[953]) - J.Xn(M_world.HOLL_124, ref S[954])), (J.Zn(J.Get(m_215, N.p, ref S[955]), ref S[956]) - J.Zn(M_world.HOLL_124, ref S[957])));
if ((r_230 > 55d)) { _ = J.M(J.Get(m_215, N.p, ref S[958]), N.copy, ref S[959], at_29((Val)((((J.Xn(J.Get(m_215, N.p, ref S[960]), ref S[961]) - J.Xn(M_world.HOLL_124, ref S[962])) / r_230) * 55d)), (Val)((((J.Zn(J.Get(m_215, N.p, ref S[963]), ref S[964]) - J.Zn(M_world.HOLL_124, ref S[965])) / r_230) * 55d)), 0d));
}
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_216, N.shake, ref S[966], 0.8d);
_ = J.M(self, N.call, ref S[967], "tibbs", "That's the big one! It's got the piece, and it's wearing our whole village hall!", 5d);
_ = J.Set(self, N.nagT, ref S[968], 5.5d);
}
return default(Val);
}
if (((J.Gn(self, N.nagT, ref S[970]) > 0d) && (J.Set(self, N.nagT, ref S[974], (J.Gn(self, N.nagT, ref S[973]) - J.N(dt_214))) <= 0d))) { _ = J.M(self, N.call, ref S[975], "nettie", "Well, don't just stand there! Hit it!", 3d);
_ = J.M(G_216, N.hintOnce, ref S[976], "bash", "Ride at it and cast Gale to headbutt it. Jump over its arm, and land on it when it's tired.", 9d);
}
_ = J.Set(m_215, N.bash, ref S[978], Lib.Max(0d, ((J.T(out double t67, J.Gn(m_215, N.bash, ref S[977])) ? t67 : 0d) - J.N(dt_214))));
if ((((((((J.T(h_218) && (J.N(J.Get(h_218, N.run, ref S[980])) > 0d)) && (J.N(J.Get(h_218, N.sp, ref S[982])) > 6d)) && !J.T(J.Get(h_218, N.air, ref S[983]))) && (d_220 < 11d)) && !J.T(J.Get(m_215, N.bash, ref S[984]))) && (J.Gn(m_215, N.hp, ref S[986]) > 0d)) && !J.Eq(J.Get(m_215, N.mode, ref S[987]), (Val)("rise")))) { _ = J.M(self, N.butt, ref S[988], h_218, m_215, d_220);
}
if (((out_221 > 90d) && !J.Eq(J.Get(m_215, N.mode, ref S[989]), (Val)("dying")))) { _ = J.Set(m_215, N.away, ref S[991], J.Add((J.T(out Val t68, J.Get(m_215, N.away, ref S[990])) ? t68 : (Val)(0d)), dt_214));
if ((J.N(J.Get(m_215, N.away, ref S[993])) > 6d)) { _ = J.Set(m_215, N.mode, ref S[994], "wait");
_ = J.Set(m_215, N.away, ref S[995], 0d);
return default(Val);
}
} else { _ = J.Set(m_215, N.away, ref S[996], 0d);
}
double face_222 = Lib.Atan2((J.Xn(q_219, ref S[997]) - J.Xn(J.Get(m_215, N.p, ref S[998]), ref S[999])), (J.Zn(q_219, ref S[1000]) - J.Zn(J.Get(m_215, N.p, ref S[1001]), ref S[1002])));
double fast_223 = (1d + ((HP_31 - J.Gn(m_215, N.hp, ref S[1003])) * 0.02d));
if (J.Eq(J.Get(m_215, N.mode, ref S[1004]), (Val)("walk"))) { _ = J.Set(m_215, N.yaw, ref S[1007], (J.Gn(m_215, N.yaw, ref S[1005]) + (wrap_27((face_222 - J.Gn(m_215, N.yaw, ref S[1006]))) * Lib.Min(1d, (J.N(dt_214) * 1.6d)))));
if ((d_220 > 8.5d)) { _ = J.Set(J.Tmp(out Val t69, J.Get(m_215, N.p, ref S[1008])), N.x, ref S[1011], (J.Xn(t69, ref S[1009]) + (((Lib.Sin(J.Gn(m_215, N.yaw, ref S[1010])) * 7d) * fast_223) * J.N(dt_214))));
_ = J.Set(J.Tmp(out Val t70, J.Get(m_215, N.p, ref S[1012])), N.z, ref S[1015], (J.Zn(t70, ref S[1013]) + (((Lib.Cos(J.Gn(m_215, N.yaw, ref S[1014])) * 7d) * fast_223) * J.N(dt_214))));
if ((Math.Floor((J.N(J.Get(m_215, N.t, ref S[1016])) * 1.6d)) != Math.Floor(((J.N(J.Get(m_215, N.t, ref S[1017])) - J.N(dt_214)) * 1.6d)))) { _ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_216, N.shake, ref S[1018], 0.12d);
}
}
if (((d_220 < 13d) && (J.N(J.Get(m_215, N.t, ref S[1020])) > 1.2d))) { _ = J.Set(m_215, N.mode, ref S[1023], J.Set(m_215, N.k, ref S[1022], (J.Eq(J.Get(m_215, N.k, ref S[1021]), (Val)("sweep")) ? "slam" : "sweep")));
_ = J.Set(m_215, N.t, ref S[1024], 0d);
_ = J.Set(m_215, N.aim, ref S[1026], J.M(q_219, N.clone, ref S[1025]));
_ = M_audio.sfx_20((Val)("growl"), default(Val));
}
} else if (J.Eq(J.Get(m_215, N.mode, ref S[1027]), (Val)("sweep"))) { double w_231 = (0.95d / fast_223);
if ((J.N(J.Get(m_215, N.t, ref S[1029])) < w_231)) { _ = J.Set(m_215, N.yaw, ref S[1032], (J.Gn(m_215, N.yaw, ref S[1030]) + (wrap_27((face_222 - J.Gn(m_215, N.yaw, ref S[1031]))) * Lib.Min(1d, (J.N(dt_214) * 3d)))));
} else { if (!J.T(J.Get(m_215, N.go, ref S[1033]))) { _ = J.Set(m_215, N.go, ref S[1034], true);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
}
double k_232 = ((J.N(J.Get(m_215, N.t, ref S[1035])) - w_231) / 0.5d);
if (((((k_232 > 0.25d) && (k_232 < 0.8d)) && (d_220 < 14.5d)) && !J.T(J.Get(m_215, N.hit, ref S[1036])))) { Val over_233 = (J.T(h_218) ? (J.T(out Val t71, J.Get(h_218, N.air, ref S[1037])) ? (Val)(((J.Yn(J.Get(h_218, N.pos, ref S[1046]), ref S[1047]) - M_world.groundAt_144(J.Xn(J.Get(h_218, N.pos, ref S[1048]), ref S[1049]), J.Zn(J.Get(h_218, N.pos, ref S[1050]), ref S[1051]), (J.Yn(J.Get(h_218, N.pos, ref S[1052]), ref S[1053]) + 2d))) > 0.7d)) : t71) : (Val)(((J.Yn(J.Get(pl_217, N.pos, ref S[1058]), ref S[1059]) - J.Yn(J.Get(m_215, N.p, ref S[1060]), ref S[1061])) > 4d)));
if (!J.T(over_233)) { _ = J.Set(m_215, N.hit, ref S[1062], true);
_ = J.M(self, N.struck, ref S[1063], h_218, face_222);
}
}
if ((k_232 > 1d)) { _ = J.Set(m_215, N.mode, ref S[1064], "open");
_ = J.Set(m_215, N.t, ref S[1065], 0d);
_ = J.Set(m_215, N.go, ref S[1067], J.Set(m_215, N.hit, ref S[1066], false));
}
}
} else if (J.Eq(J.Get(m_215, N.mode, ref S[1068]), (Val)("slam"))) { double w_234 = (1.05d / fast_223);
if ((J.N(J.Get(m_215, N.t, ref S[1070])) < (w_234 * 0.7d))) { _ = J.M(J.Get(m_215, N.aim, ref S[1071]), N.lerp, ref S[1072], q_219, Lib.Min(1d, (J.N(dt_214) * 3d)));
_ = J.Set(m_215, N.yaw, ref S[1075], (J.Gn(m_215, N.yaw, ref S[1073]) + (wrap_27((face_222 - J.Gn(m_215, N.yaw, ref S[1074]))) * Lib.Min(1d, (J.N(dt_214) * 4d)))));
}
if (((J.N(J.Get(m_215, N.t, ref S[1077])) > w_234) && !J.T(J.Get(m_215, N.go, ref S[1078])))) { _ = J.Set(m_215, N.go, ref S[1079], true);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_216, N.shake, ref S[1080], 0.9d);
_ = M_input.rumble_8(1d, 0.8d, 300d);
_ = M_fx.burst_22(J.Get(m_215, N.aim, ref S[1081]), J.O(L17, 90d, 11577488d, 18d, 0.7d, 0.9d, true));
if (((Lib.Hypot((J.Xn(q_219, ref S[1088]) - J.Xn(J.Get(m_215, N.aim, ref S[1089]), ref S[1090])), (J.Zn(q_219, ref S[1091]) - J.Zn(J.Get(m_215, N.aim, ref S[1092]), ref S[1093]))) < 7d) && !(J.T(h_218) && J.T(J.Get(h_218, N.air, ref S[1094]))))) { _ = J.M(self, N.struck, ref S[1095], h_218, face_222);
}
}
if ((J.N(J.Get(m_215, N.t, ref S[1097])) > (w_234 + 0.5d))) { _ = J.Set(m_215, N.mode, ref S[1098], "open");
_ = J.Set(m_215, N.t, ref S[1099], 0d);
_ = J.Set(m_215, N.go, ref S[1100], false);
}
} else if (J.Eq(J.Get(m_215, N.mode, ref S[1101]), (Val)("open"))) { if ((J.N(J.Get(m_215, N.t, ref S[1103])) > 2.6d)) { _ = J.Set(m_215, N.mode, ref S[1104], "walk");
_ = J.Set(m_215, N.t, ref S[1105], 0d);
}
} else if (J.Eq(J.Get(m_215, N.mode, ref S[1106]), (Val)("rise"))) { if ((J.N(J.Get(m_215, N.t, ref S[1108])) > 1.7d)) { _ = J.Set(m_215, N.mode, ref S[1109], "walk");
_ = J.Set(m_215, N.t, ref S[1110], 0d);
}
} else if (J.Eq(J.Get(m_215, N.mode, ref S[1111]), (Val)("dying"))) { if ((Lib.Random() < (J.N(dt_214) * 16d))) { _ = M_fx.burst_22(J.M(v_24, N.set, ref S[1112], (J.Xn(J.Get(m_215, N.p, ref S[1113]), ref S[1114]) + ((Lib.Random() - 0.5d) * 8d)), ((J.Yn(J.Get(m_215, N.p, ref S[1115]), ref S[1116]) + 2d) + (Lib.Random() * 8d)), (J.Zn(J.Get(m_215, N.p, ref S[1117]), ref S[1118]) + ((Lib.Random() - 0.5d) * 8d))), J.O(L12, 30d, 16767120d, 9d, 1d, 0.7d));
_ = M_audio.sfx_20((Val)("pop"), default(Val));
}
if ((J.N(J.Get(m_215, N.t, ref S[1120])) > 2.6d)) { _ = J.Set(m_215, N.mode, ref S[1121], "gone");
_ = J.Set(J.Get(self, N.S, ref S[1123]), N.land, ref S[1124], 1d);
_ = J.Set(self, N.drop, ref S[1131], J.O(L18, 0d, (Val)new Three.Vector3(J.X(J.Get(m_215, N.p, ref S[1125]), ref S[1126]), (J.Yn(J.Get(m_215, N.p, ref S[1127]), ref S[1128]) + 12d), J.Z(J.Get(m_215, N.p, ref S[1129]), ref S[1130]))));
_ = J.Set(J.Get(self, N.gg, ref S[1136]), N.visible, ref S[1137], J.Set(J.Get(self, N.ring, ref S[1134]), N.visible, ref S[1135], false));
_ = M_fx.burst_22(J.M(v_24, N.set, ref S[1138], J.X(J.Get(m_215, N.p, ref S[1139]), ref S[1140]), (J.Yn(J.Get(m_215, N.p, ref S[1141]), ref S[1142]) + 5d), J.Z(J.Get(m_215, N.p, ref S[1143]), ref S[1144])), J.O(L11, 160d, 16769184d, 18d, 1.6d, 0.8d, 5d));
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.M(self, N.hallHome, ref S[1145]);
_ = J.M(self, N.win, ref S[1146], "land", J.Get(m_215, N.p, ref S[1147]));
_ = J.M(self, N.call, ref S[1148], "tibbs", "And don't come back! We never signed anything!", 5d);
return default(Val);
}
}





double r_224 = Lib.Hypot((J.Xn(J.Get(m_215, N.p, ref S[1149]), ref S[1150]) - J.Xn(M_world.HOLL_124, ref S[1151])), (J.Zn(J.Get(m_215, N.p, ref S[1152]), ref S[1153]) - J.Zn(M_world.HOLL_124, ref S[1154])));
if ((r_224 > 62d)) { _ = J.Set(J.Get(m_215, N.p, ref S[1160]), N.x, ref S[1161], (J.Xn(M_world.HOLL_124, ref S[1156]) + (((J.Xn(J.Get(m_215, N.p, ref S[1157]), ref S[1158]) - J.Xn(M_world.HOLL_124, ref S[1159])) / r_224) * 62d)));
_ = J.Set(J.Get(m_215, N.p, ref S[1167]), N.z, ref S[1168], (J.Zn(M_world.HOLL_124, ref S[1163]) + (((J.Zn(J.Get(m_215, N.p, ref S[1164]), ref S[1165]) - J.Zn(M_world.HOLL_124, ref S[1166])) / r_224) * 62d)));
}
_ = J.Set(J.Get(m_215, N.p, ref S[1174]), N.y, ref S[1175], M_world.groundAt_144(J.Xn(J.Get(m_215, N.p, ref S[1170]), ref S[1171]), J.Zn(J.Get(m_215, N.p, ref S[1172]), ref S[1173]), 1000000000d));
_ = J.Set(m_215, N.tilt, ref S[1177], (J.Gn(m_215, N.tilt, ref S[1176]) * (1d - Lib.Min(1d, (J.N(dt_214) * 3d)))));
Val g_225 = J.Get(self, N.gg, ref S[1178]);
double up_226 = (J.Eq(J.Get(m_215, N.mode, ref S[1179]), (Val)("rise")) ? Lib.Min(1d, (J.N(J.Get(m_215, N.t, ref S[1180])) / 1.4d)) : (J.Eq(J.Get(m_215, N.mode, ref S[1181]), (Val)("dying")) ? (1d - (J.N(J.Get(m_215, N.t, ref S[1182])) * 0.25d)) : 1d));
double slump_227 = (J.Eq(J.Get(m_215, N.mode, ref S[1183]), (Val)("open")) ? 2.2d : 0d);
_ = J.Set(g_225, N.visible, ref S[1184], true);
_ = J.M(J.Get(g_225, N.position, ref S[1185]), N.set, ref S[1186], J.X(J.Get(m_215, N.p, ref S[1187]), ref S[1188]), (J.Yn(J.Get(m_215, N.p, ref S[1189]), ref S[1190]) - (16d * (1d - up_226))), J.Z(J.Get(m_215, N.p, ref S[1191]), ref S[1192]));
_ = J.M(J.Get(g_225, N.rotation, ref S[1193]), N.set, ref S[1194], (((-J.Gn(m_215, N.tilt, ref S[1195])) * 0.6d) + (J.Eq(J.Get(m_215, N.mode, ref S[1196]), (Val)("open")) ? 0.3d : 0d)), J.Get(m_215, N.yaw, ref S[1197]), (Lib.Sin((J.N(J.Get(m_215, N.t, ref S[1198])) * 5d)) * (J.Eq(J.Get(m_215, N.mode, ref S[1199]), (Val)("walk")) ? 0.05d : 0.01d)));
_ = J.M(J.Get(J.Get(self, N.gb, ref S[1200]), N.scale, ref S[1201]), N.set, ref S[1202], (1d + (slump_227 * 0.05d)), (1d - (slump_227 * 0.09d)), (1d + (slump_227 * 0.05d)));
_ = J.Set(J.Get(J.Get(self, N.hall, ref S[1207]), N.position, ref S[1208]), N.y, ref S[1209], ((9.4d - (slump_227 * 0.9d)) + (Math.Abs(Lib.Sin((J.N(J.Get(m_215, N.t, ref S[1205])) * 5d))) * (J.Eq(J.Get(m_215, N.mode, ref S[1206]), (Val)("walk")) ? 0.3d : 0d))));
_ = J.M(J.Get(J.Get(self, N.gem, ref S[1210]), N.color, ref S[1211]), N.set, ref S[1212], (J.Eq(J.Get(m_215, N.mode, ref S[1213]), (Val)("open")) ? 9075360d : ((J.Eq(J.Get(m_215, N.mode, ref S[1214]), (Val)("sweep")) || J.Eq(J.Get(m_215, N.mode, ref S[1215]), (Val)("slam"))) ? 16747104d : 16773296d)));
{ Arr t79 = J.It(J.Get(self, N.ga, ref S[1216])); for (int it79 = 0; it79 < t79.n; it79++) { Val a_235 = t79.a[it79];
{ double s_236 = Lib.Sin(J.Gn(m_215, N.yaw, ref S[1217]));
double c_237 = Lib.Cos(J.Gn(m_215, N.yaw, ref S[1218]));
Val t_238 = J.M(v_24, N.set, ref S[1219], (J.N(J.Get(a_235, N.e, ref S[1220])) * 6.2d), (2d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(m_215, N.t, ref S[1221])) * 3d)), J.Get(a_235, N.e, ref S[1222])))) * 0.5d)), 2.5d);
if ((J.Eq(J.Get(m_215, N.mode, ref S[1223]), (Val)("sweep")) && J.Eq(J.Get(a_235, N.e, ref S[1224]), (Val)(1d)))) { double w_241 = (0.95d / fast_223);
double k_242 = Lib.Max(0d, ((J.N(J.Get(m_215, N.t, ref S[1225])) - w_241) / 0.5d));
if ((J.N(J.Get(m_215, N.t, ref S[1227])) < w_241)) { _ = J.M(t_238, N.set, ref S[1228], (9d * Lib.Min(1d, (J.N(J.Get(m_215, N.t, ref S[1229])) * 2d))), 2.2d, ((-4d) * Lib.Min(1d, (J.N(J.Get(m_215, N.t, ref S[1230])) * 2d))));
} else { double an_243 = (((0.4d - 0.4d) + ((1d - Lib.Min(1d, k_242)) * 2.1d)) + (Lib.Min(1d, k_242) * (-1.5d)));
_ = J.M(t_238, N.set, ref S[1231], (Lib.Sin(an_243) * 12d), 1.8d, (Lib.Cos(an_243) * 12d));
}
} else if (J.Eq(J.Get(m_215, N.mode, ref S[1232]), (Val)("slam"))) { double lx_244 = (J.Xn(J.Get(m_215, N.aim, ref S[1233]), ref S[1234]) - J.Xn(J.Get(m_215, N.p, ref S[1235]), ref S[1236]));
double lz_245 = (J.Zn(J.Get(m_215, N.aim, ref S[1237]), ref S[1238]) - J.Zn(J.Get(m_215, N.p, ref S[1239]), ref S[1240]));
double x_246 = (((lx_244 * c_237) - (lz_245 * s_236)) + (J.N(J.Get(a_235, N.e, ref S[1241])) * 1.6d));
double z_247 = ((lx_244 * s_236) + (lz_245 * c_237));
double k_248 = Lib.Min(1d, (J.N(J.Get(m_215, N.t, ref S[1242])) / (0.7d / fast_223)));
_ = J.M(t_238, N.set, ref S[1243], (x_246 * k_248), (J.T(J.Get(m_215, N.go, ref S[1244])) ? 1.2d : (2d + (k_248 * 14d))), (z_247 * k_248));
} else if (J.Eq(J.Get(m_215, N.mode, ref S[1245]), (Val)("open"))) { _ = J.M(t_238, N.set, ref S[1246], (J.N(J.Get(a_235, N.e, ref S[1247])) * 4.5d), 0.9d, 5d);
}


_ = J.M(J.Get(a_235, N.p, ref S[1248]), N.lerp, ref S[1249], t_238, Lib.Min(1d, (J.N(dt_214) * ((J.T(J.Get(m_215, N.go, ref S[1250])) || J.Eq(J.Get(m_215, N.mode, ref S[1251]), (Val)("sweep"))) ? 22d : 7d))));
_ = J.M(J.Get(J.Get(a_235, N.f, ref S[1252]), N.position, ref S[1253]), N.copy, ref S[1254], J.Get(a_235, N.p, ref S[1255]));
Val sh_239 = J.M(v2_25, N.set, ref S[1256], (J.N(J.Get(a_235, N.e, ref S[1257])) * 3.8d), 6d, 0.6d);
_ = J.M(J.Get(J.Get(a_235, N.arm, ref S[1258]), N.position, ref S[1259]), N.copy, ref S[1260], sh_239);
double L_240 = J.N(J.M(J.M(v_24, N.subVectors, ref S[1261], J.Get(a_235, N.p, ref S[1262]), sh_239), N.length, ref S[1263]));
_ = J.M(J.Get(J.Get(a_235, N.arm, ref S[1264]), N.quaternion, ref S[1265]), N.setFromUnitVectors, ref S[1266], (Val)new Three.Vector3(0d, 1d, 0d), J.M(v_24, N.normalize, ref S[1267]));
_ = J.M(J.Get(J.Get(a_235, N.arm, ref S[1268]), N.scale, ref S[1269]), N.set, ref S[1270], 1d, L_240, 1d);
} } }
bool tell_228 = (J.Eq(J.Get(m_215, N.mode, ref S[1271]), (Val)("slam")) && !J.T(J.Get(m_215, N.go, ref S[1272])));
_ = J.Set(J.Get(self, N.ring, ref S[1276]), N.visible, ref S[1277], (tell_228 || (J.Eq(J.Get(m_215, N.mode, ref S[1274]), (Val)("sweep")) && !J.T(J.Get(m_215, N.go, ref S[1275])))));
if (J.T(J.Get(J.Get(self, N.ring, ref S[1278]), N.visible, ref S[1279]))) { Val c_249 = (tell_228 ? J.Get(m_215, N.aim, ref S[1280]) : J.Get(m_215, N.p, ref S[1281]));
double R_250 = (tell_228 ? 7d : 14.5d);
_ = J.M(J.Get(J.Get(self, N.ring, ref S[1282]), N.position, ref S[1283]), N.set, ref S[1284], J.X(c_249, ref S[1285]), (M_world.groundAt_144(J.Xn(c_249, ref S[1286]), J.Zn(c_249, ref S[1287]), 1000000000d) + 1.1d), J.Z(c_249, ref S[1288]));
_ = J.M(J.Get(J.Get(self, N.ring, ref S[1289]), N.scale, ref S[1290]), N.setScalar, ref S[1291], R_250);
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[1295]), N.material, ref S[1296]), N.opacity, ref S[1297], (0.35d + (0.35d * Lib.Sin((J.N(J.Get(m_215, N.t, ref S[1294])) * 22d)))));
}
return default(Val);
}
public static Val Hollin_36_butt(Val self, Val h_251, Val m_252, Val d_253) { Val G_254 = J.Get(self, N.G, ref S[1298]);
bool open_255 = J.Eq(J.Get(m_252, N.mode, ref S[1299]), (Val)("open"));
double x_256 = ((J.Xn(J.Get(m_252, N.p, ref S[1300]), ref S[1301]) - J.Xn(J.Get(h_251, N.pos, ref S[1302]), ref S[1303])) / J.N(d_253));
double z_257 = ((J.Zn(J.Get(m_252, N.p, ref S[1304]), ref S[1305]) - J.Zn(J.Get(h_251, N.pos, ref S[1306]), ref S[1307])) / J.N(d_253));
_ = J.Set(m_252, N.bash, ref S[1308], 3d);
_ = J.Set(m_252, N.fire, ref S[1309], 0d);
_ = J.Set(h_251, N.run, ref S[1310], 0d);
_ = J.Set(h_251, N.sp, ref S[1311], (-9d));
_ = J.Set(h_251, N.tilt, ref S[1312], 0.7d);
_ = J.Set(h_251, N.dip, ref S[1313], 1.6d);
_ = J.M(self, N.hitAt, ref S[1314], J.Get(h_251, N.pos, ref S[1315]), 10d, (open_255 ? 3d : 2d), false);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_254, N.shake, ref S[1316], 0.7d);
_ = M_input.rumble_8(1d, 0.8d, 240d);
_ = J.Set(J.Tmp(out Val t83, J.Get(m_252, N.p, ref S[1317])), N.x, ref S[1319], (J.Xn(t83, ref S[1318]) + (x_256 * 4.5d)));
_ = J.Set(J.Tmp(out Val t84, J.Get(m_252, N.p, ref S[1320])), N.z, ref S[1322], (J.Zn(t84, ref S[1321]) + (z_257 * 4.5d)));
_ = J.Set(m_252, N.tilt, ref S[1323], 0.8d);
_ = M_fx.burst_22(J.M(v_24, N.set, ref S[1324], (J.Xn(J.Get(h_251, N.pos, ref S[1325]), ref S[1326]) + (x_256 * 4d)), (J.Yn(J.Get(h_251, N.pos, ref S[1327]), ref S[1328]) + 8d), (J.Zn(J.Get(h_251, N.pos, ref S[1329]), ref S[1330]) + (z_257 * 4d))), J.O(L11, 60d, 13146730d, 13d, 0.8d, 0.45d, 4d));
if (((J.Eq(J.Get(m_252, N.mode, ref S[1331]), (Val)("sweep")) || J.Eq(J.Get(m_252, N.mode, ref S[1332]), (Val)("slam"))) && !J.T(J.Get(m_252, N.go, ref S[1333])))) { _ = J.Set(m_252, N.mode, ref S[1334], "open");
_ = J.Set(m_252, N.t, ref S[1335], 0.6d);
_ = J.Set(m_252, N.go, ref S[1337], J.Set(m_252, N.hit, ref S[1336], false));
}
_ = J.M(self, N.once, ref S[1338], "butt", "nettie", "Ha! That's for my geraniums!", 3.5d);
return default(Val);
}
public static Val Hollin_36_struck(Val self, Val h_258, Val face_259) { Val G_260 = J.Get(self, N.G, ref S[1339]);
Val pl_261 = J.Get(G_260, N.player, ref S[1340]);
_ = J.M(G_260, N.shake, ref S[1341], 0.9d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
if (J.T(h_258)) { _ = J.Set(J.Tmp(out Val t85, J.Get(h_258, N.pos, ref S[1342])), N.x, ref S[1344], (J.Xn(t85, ref S[1343]) + (Lib.Sin(J.N(face_259)) * 5d)));
_ = J.Set(J.Tmp(out Val t86, J.Get(h_258, N.pos, ref S[1345])), N.z, ref S[1347], (J.Zn(t86, ref S[1346]) + (Lib.Cos(J.N(face_259)) * 5d)));
_ = J.Set(h_258, N.sp, ref S[1348], 0d);
_ = J.Set(h_258, N.dip, ref S[1349], 2.4d);
_ = J.Set(h_258, N.tilt, ref S[1350], 0.6d);
_ = M_fx.burst_22(J.M(J.M(v_24, N.copy, ref S[1351], J.Get(h_258, N.pos, ref S[1352])), N.setY, ref S[1353], (J.Yn(J.Get(h_258, N.pos, ref S[1354]), ref S[1355]) + 7d)), J.O(L12, 40d, 12089946d, 10d, 0.8d, 0.4d));
}
if ((!J.T(J.Get(G_260, N.peace, ref S[1356])) && (J.Gn(pl_261, N.iframes, ref S[1358]) <= 0d))) { Val y_262 = J.M(J.Get(pl_261, N.pos, ref S[1359]), N.clone, ref S[1360]);
Val sp_263 = J.M(J.Get(pl_261, N.vel, ref S[1361]), N.clone, ref S[1362]);
_ = J.M(pl_261, N.hurt, ref S[1363], J.Get(J.Get(self, N.lo, ref S[1364]), N.p, ref S[1365]), G_260);
if (J.T(h_258)) { _ = J.M(J.Get(pl_261, N.pos, ref S[1366]), N.copy, ref S[1367], y_262);
_ = J.M(J.Get(pl_261, N.vel, ref S[1368]), N.copy, ref S[1369], sp_263);
}
}
return default(Val);
}
public static Val Hollin_36_privyShape(Val self) { Val g_264 = default(Val);
Val s_265 = default(Val);
Val l_267 = default(Val);
g_264 = J.Set(self, N.pg, ref S[1370], (Val)new Three.Group());
s_265 = J.New((Val)M_beasts.Sculpt_13);
Val box_266(double x_268, double y_269, double z_270, double sx_271, double sy_272, double sz_273, double c_274, Val p46_7) { Val e_275 = J.Def(p46_7) ? p46_7 : J.A(0d, 0d, 0d);
return J.M(s_265, N.add, ref S[1371], (Val)new Three.BoxGeometry(sx_271, sy_272, sz_273), c_274, J.A(x_268, y_269, z_270), e_275); }
{ double i_276 = 0d;
for (; (i_276 < 5d); i_276++) { { { Arr t87 = (kept158 ??= J.It(J.A((-1d), 1d))); for (int it87 = 0; it87 < t87.n; it87++) { Val e_277 = t87.a[it87];
{ _ = box_266(((i_276 - 2d) * 0.32d), 1.3d, (J.N(e_277) * 0.8d), 0.3d, 2.5d, 0.1d, (J.T((i_276 % 2d)) ? 10123860d : 9071176d), default(Val));
_ = box_266((J.N(e_277) * 0.8d), 1.3d, ((i_276 - 2d) * 0.32d), 0.1d, 2.5d, 0.3d, (J.T((i_276 % 2d)) ? 10123860d : 9071176d), default(Val));
} } }
} } }
_ = box_266(0d, 1.25d, 0.87d, 1.05d, 2.1d, 0.08d, 6982250d, default(Val));
_ = J.M(s_265, N.add, ref S[1372], (Val)new Three.TorusGeometry(0.16d, 0.05d, 7d, 16d, 4d), 2761248d, J.A(0d, 1.9d, 0.93d), J.A(0d, 0d, 1d));
_ = box_266(0d, 2.75d, 0d, 2.1d, 0.16d, 2.2d, 8014394d, J.A(0.14d, 0d, 0d));
_ = J.Set(self, N.pb, ref S[1375], J.M(s_265, N.mesh, ref S[1373], J.Get(self, N.clay, ref S[1374]), g_264));
l_267 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(l_267, N.add, ref S[1376], M_beasts.tube_10(J.A(J.A(0d, 0.2d, 0d), J.A(0d, (-0.25d), 0.1d), J.A(0d, (-0.75d), 0d)), J.A(0.13d, 0.1d, 0.09d), 8d, 6d, default(Val)), 15782064d);
_ = J.M(l_267, N.add, ref S[1377], M_beasts.egg_8(0.17d, 0.14d, 0.32d, Val.Null, 12d, default(Val)), 13130330d, J.A(0d, (-0.78d), 0.12d));
_ = J.Set(self, N.pl, ref S[1381], J.M(J.A((-1d), 1d), N.map, ref S[1378], J.F1((_47, e_278) => J.M(l_267, N.mesh, ref S[1379], J.Get(self, N.clay, ref S[1380]), g_264, J.A((J.N(e_278) * 0.42d), 0.85d, 0d)))));
_ = J.M(J.Get(J.Get(self, N.pg, ref S[1382]), N.scale, ref S[1383]), N.setScalar, ref S[1384], 1.1d);
_ = J.M(J.Get(self, N.props, ref S[1385]), N.add, ref S[1386], g_264);
_ = J.Set(self, N.pr, ref S[1389], J.O(L19, at_29((Val)((-22d)), (Val)(40d), 0d), 0d, 0d, 0d, 0d, false, !!J.T(J.Get(J.Get(self, N.S, ref S[1387]), N.privy, ref S[1388]))));
if (J.T(J.Get(J.Get(self, N.S, ref S[1390]), N.privy, ref S[1391]))) { _ = J.M(J.Get(J.Get(self, N.pr, ref S[1392]), N.p, ref S[1393]), N.copy, ref S[1394], at_29((Val)(26d), (Val)((-84d)), 0d));
}
_ = J.Set(self, N.pp, ref S[1395], J.O(L20, 0d, 0d, 1.25d, 0d, 0d, true, 0d, 0d, 0d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1396]), N.platforms, ref S[1397]), N.push, ref S[1398], J.Get(self, N.pp, ref S[1399]));
return default(Val);
}
public static Val Hollin_36_privy(Val self, Val dt_279) { Val q_280 = default(Val);
double run_289 = default(double);
q_280 = J.Get(self, N.pr, ref S[1400]);
Val G_281 = J.Get(self, N.G, ref S[1401]);
Val pl_282 = J.Get(G_281, N.player, ref S[1402]);
Val on_283 = (J.T(out Val t88, (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[1403]), N.open, ref S[1404])))) ? t88 : J.Get(q_280, N.done, ref S[1405]));
_ = J.Set(J.Get(self, N.pg, ref S[1407]), N.visible, ref S[1408], on_283);
if (!J.T(on_283)) { _ = J.Set(J.Get(self, N.pp, ref S[1410]), N.top, ref S[1411], (-999d));
return default(Val);
}
_ = J.Set(q_280, N.t, ref S[1413], J.Add(J.Get(q_280, N.t, ref S[1412]), dt_279));
double dx_284 = (J.Xn(J.Get(q_280, N.p, ref S[1414]), ref S[1415]) - J.Xn(J.Get(pl_282, N.pos, ref S[1416]), ref S[1417]));
double dz_285 = (J.Zn(J.Get(q_280, N.p, ref S[1418]), ref S[1419]) - J.Zn(J.Get(pl_282, N.pos, ref S[1420]), ref S[1421]));
double d_286 = (J.T(out double t91, Lib.Hypot(dx_284, dz_285)) ? t91 : 1d);
double lx_287 = J.Xn(J.Get(q_280, N.p, ref S[1422]), ref S[1423]);
double lz_288 = J.Zn(J.Get(q_280, N.p, ref S[1424]), ref S[1425]);
if (!J.T(J.Get(q_280, N.done, ref S[1426]))) { Val ride_292 = J.M(J.Get(self, N.houses, ref S[1427]), N.some, ref S[1428], J.F1((_49, h_295) => J.Get(h_295, N.on, ref S[1429])));
bool scared_293 = (d_286 < (J.T(ride_292) ? 40d : 19d));
if (scared_293) { double a_296 = (Lib.Atan2(dx_284, dz_285) + (Lib.Sin((J.N(J.Get(q_280, N.t, ref S[1430])) * 1.3d)) * 0.7d));
double cx_297 = (J.Xn(J.Get(q_280, N.p, ref S[1431]), ref S[1432]) - J.Xn(M_world.HOLL_124, ref S[1433]));
double cz_298 = (J.Zn(J.Get(q_280, N.p, ref S[1434]), ref S[1435]) - J.Zn(M_world.HOLL_124, ref S[1436]));
double r_299 = Lib.Hypot(cx_297, cz_298);
if ((r_299 > 58d)) { double inn_300 = Lib.Atan2((-cx_297), (-cz_298));
double k_301 = Lib.Min(1d, ((r_299 - 58d) / 14d));
double side_302 = ((wrap_27((a_296 - inn_300)) > 0d) ? 1.1d : (-1.1d));
_ = (a_296 = (inn_300 + (side_302 * (1d - (k_301 * 0.6d)))));
}
_ = J.Set(q_280, N.yaw, ref S[1439], (J.Gn(q_280, N.yaw, ref S[1437]) + (wrap_27((a_296 - J.Gn(q_280, N.yaw, ref S[1438]))) * Lib.Min(1d, (J.N(dt_279) * 5d)))));
_ = J.Set(q_280, N.pant, ref S[1441], J.Add((J.T(out Val t92, J.Get(q_280, N.pant, ref S[1440])) ? t92 : (Val)(0d)), dt_279));
if ((J.N(J.Get(q_280, N.pant, ref S[1443])) > 5.5d)) { _ = J.Set(q_280, N.rest, ref S[1444], 1.7d);
}
} else { _ = J.Set(q_280, N.pant, ref S[1446], Lib.Max(0d, (J.N((J.T(out Val t93, J.Get(q_280, N.pant, ref S[1445])) ? t93 : (Val)(0d))) - (J.N(dt_279) * 2d))));
}
if ((J.N(J.Get(q_280, N.rest, ref S[1448])) > 0d)) { _ = J.Set(q_280, N.rest, ref S[1450], (J.N(J.Get(q_280, N.rest, ref S[1449])) - J.N(dt_279)));
_ = J.Set(q_280, N.pant, ref S[1451], 0d);
if ((Lib.Random() < (J.N(dt_279) * 8d))) { _ = M_fx.spawn_19(J.M(v_24, N.set, ref S[1452], J.X(J.Get(q_280, N.p, ref S[1453]), ref S[1454]), (J.Yn(J.Get(q_280, N.p, ref S[1455]), ref S[1456]) + 3.4d), J.Z(J.Get(q_280, N.p, ref S[1457]), ref S[1458])), J.O(L21, ((Lib.Random() - 0.5d) * 3d), 2d, 0d), J.O(L22, 14216447d, 0.5d, 0.3d));
}
}
double want_294 = ((scared_293 && !(J.N(J.Get(q_280, N.rest, ref S[1460])) > 0d)) ? (J.T(ride_292) ? 19d : 10.8d) : 0d);
_ = J.Set(q_280, N.sp, ref S[1463], J.Add(J.Get(q_280, N.sp, ref S[1461]), (Val)(((want_294 - J.N(J.Get(q_280, N.sp, ref S[1462]))) * Lib.Min(1d, (J.N(dt_279) * 4d))))));
_ = J.Set(J.Tmp(out Val t94, J.Get(q_280, N.p, ref S[1464])), N.x, ref S[1468], (J.Xn(t94, ref S[1465]) + ((Lib.Sin(J.Gn(q_280, N.yaw, ref S[1466])) * J.N(J.Get(q_280, N.sp, ref S[1467]))) * J.N(dt_279))));
_ = J.Set(J.Tmp(out Val t95, J.Get(q_280, N.p, ref S[1469])), N.z, ref S[1473], (J.Zn(t95, ref S[1470]) + ((Lib.Cos(J.Gn(q_280, N.yaw, ref S[1471])) * J.N(J.Get(q_280, N.sp, ref S[1472]))) * J.N(dt_279))));
if ((d_286 < 24d)) { _ = J.M(self, N.once, ref S[1474], "privy1", "privy", "Occupied!", 3d);
}
if ((J.N(J.Get(q_280, N.rest, ref S[1476])) > 1.5d)) { if (!J.T(J.Get(J.Get(self, N.said, ref S[1477]), N.pr2, ref S[1478]))) { _ = J.Set(J.Get(self, N.said, ref S[1480]), N.pr2, ref S[1481], 1d);
_ = J.M(self, N.call, ref S[1482], "privy", "Excuse me! There's somebody in here!", 3d);
}
}
if ((J.Eq(J.Get(pl_282, N.standingOn, ref S[1483]), J.Get(self, N.pp, ref S[1484])) && J.T(J.Get(pl_282, N.grounded, ref S[1485])))) { _ = J.Set(q_280, N.done, ref S[1486], true);
_ = J.Set(J.Get(self, N.S, ref S[1488]), N.privy, ref S[1489], 1d);
_ = J.Set(q_280, N.sp, ref S[1490], 0d);
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.M(self, N.call, ref S[1491], "privy", "Has it stopped moving? Oh, thank goodness. I've been stuck in here since Tuesday!", 6d);
_ = J.M(self, N.win, ref S[1492], "privy", J.M(v_24, N.set, ref S[1493], (J.Xn(J.Get(q_280, N.p, ref S[1494]), ref S[1495]) + 3d), J.Y(J.Get(q_280, N.p, ref S[1496]), ref S[1497]), (J.Zn(J.Get(q_280, N.p, ref S[1498]), ref S[1499]) + 2d)));
}
} else if ((d_286 > 60d)) { _ = J.M(J.Get(q_280, N.p, ref S[1500]), N.copy, ref S[1501], at_29((Val)(26d), (Val)((-84d)), 0d));
}

_ = J.Set(J.Get(q_280, N.p, ref S[1507]), N.y, ref S[1508], M_world.groundAt_144(J.Xn(J.Get(q_280, N.p, ref S[1503]), ref S[1504]), J.Zn(J.Get(q_280, N.p, ref S[1505]), ref S[1506]), 1000000000d));
_ = J.Set(q_280, N.f, ref S[1511], J.Add(J.Get(q_280, N.f, ref S[1509]), (Val)(((J.N(J.Get(q_280, N.sp, ref S[1510])) * J.N(dt_279)) * 1.5d))));
run_289 = Lib.Min(1d, (J.N(J.Get(q_280, N.sp, ref S[1512])) / 5d));
_ = J.M(J.Get(J.Get(self, N.pg, ref S[1513]), N.position, ref S[1514]), N.copy, ref S[1515], J.Get(q_280, N.p, ref S[1516]));
_ = J.Set(J.Tmp(out Val t99, J.Get(J.Get(self, N.pg, ref S[1517]), N.position, ref S[1518])), N.y, ref S[1521], (J.Yn(t99, ref S[1519]) + ((Math.Abs(Lib.Sin(J.N(J.Get(q_280, N.f, ref S[1520])))) * 0.35d) * run_289)));
_ = J.M(J.Get(J.Get(self, N.pg, ref S[1522]), N.rotation, ref S[1523]), N.set, ref S[1524], (run_289 * 0.12d), J.Get(q_280, N.yaw, ref S[1525]), (((Lib.Sin(J.N(J.Get(q_280, N.f, ref S[1526]))) * 0.12d) * run_289) + ((J.N(J.Get(q_280, N.rest, ref S[1528])) > 0d) ? (Lib.Sin((J.N(J.Get(q_280, N.t, ref S[1529])) * 11d)) * 0.03d) : 0d)));
_ = J.M(J.Get(self, N.pl, ref S[1530]), N.forEach, ref S[1531], J.F2((_50, l_303, i_304) => { _ = J.Set(J.Get(l_303, N.rotation, ref S[1534]), N.x, ref S[1535], ((Lib.Sin(J.N(J.Add(J.Get(q_280, N.f, ref S[1533]), (Val)((J.N(i_304) * Math.PI))))) * 1.1d) * run_289));
return default(Val);
}));
Val P_290 = J.Get(self, N.pp, ref S[1536]);
_ = J.Set(P_290, N.x, ref S[1539], J.X(J.Get(q_280, N.p, ref S[1537]), ref S[1538]));
_ = J.Set(P_290, N.z, ref S[1542], J.Z(J.Get(q_280, N.p, ref S[1540]), ref S[1541]));
double top_291 = (J.Yn(J.Get(J.Get(self, N.pg, ref S[1543]), N.position, ref S[1544]), ref S[1545]) + 3.15d);
_ = J.Set(P_290, N.vx, ref S[1548], ((J.Xn(J.Get(q_280, N.p, ref S[1546]), ref S[1547]) - lx_287) / Lib.Max(J.N(dt_279), 0.001d)));
_ = J.Set(P_290, N.vz, ref S[1551], ((J.Zn(J.Get(q_280, N.p, ref S[1549]), ref S[1550]) - lz_288) / Lib.Max(J.N(dt_279), 0.001d)));
_ = J.Set(P_290, N.vy, ref S[1552], 0d);
_ = J.Set(P_290, N.top, ref S[1553], top_291);
_ = J.Set(P_290, N.bottom, ref S[1554], (top_291 - 0.3d));
return default(Val);
}
public static Val Hollin_36_steer(Val self, Val h_305, Val dt_306) { double ax_307 = 0d;
double az_308 = 0d;
Val q_309 = J.Get(J.Get(J.Get(self, N.G, ref S[1555]), N.player, ref S[1556]), N.pos, ref S[1557]);
double d_310 = Lib.Hypot((J.Xn(J.Get(h_305, N.pos, ref S[1558]), ref S[1559]) - J.Xn(q_309, ref S[1560])), (J.Zn(J.Get(h_305, N.pos, ref S[1561]), ref S[1562]) - J.Zn(q_309, ref S[1563])));
if (J.T(J.Get(h_305, N.wander, ref S[1564]))) { _ = J.Set(h_305, N.wt, ref S[1566], ((J.T(out double t101, J.Gn(h_305, N.wt, ref S[1565])) ? t101 : 0d) - J.N(dt_306)));
if ((J.Gn(h_305, N.wt, ref S[1568]) <= 0d)) { _ = J.Set(h_305, N.wt, ref S[1569], (5d + (Lib.Random() * 6d)));
double a_311 = (Lib.Random() * TAU_26);
double r_312 = (20d + (Lib.Random() * 45d));
_ = J.Set(h_305, N.goal, ref S[1570], ((Lib.Random() < 0.35d) ? Val.Null : at_29((Val)((Lib.Cos(a_311) * r_312)), (Val)((Lib.Sin(a_311) * r_312)), 0d)));
}
if ((J.T(J.Get(h_305, N.goal, ref S[1571])) && (d_310 > 17d))) { double gx_313 = (J.Xn(J.Get(h_305, N.goal, ref S[1572]), ref S[1573]) - J.Xn(J.Get(h_305, N.pos, ref S[1574]), ref S[1575]));
double gz_314 = (J.Zn(J.Get(h_305, N.goal, ref S[1576]), ref S[1577]) - J.Zn(J.Get(h_305, N.pos, ref S[1578]), ref S[1579]));
double l_315 = Lib.Hypot(gx_313, gz_314);
if ((l_315 > 6d)) { _ = (ax_307 = ((gx_313 / l_315) * 0.42d));
_ = (az_308 = ((gz_314 / l_315) * 0.42d));
}
}
}
_ = J.M(h_305, N.move, ref S[1580], dt_306, ax_307, az_308);
return default(Val);
}
public static Val Hollin_36_onBoard(Val self, Val h_316) { _ = J.Set(h_316, N.wander, ref S[1581], false);
_ = J.Set(h_316, N.lit, ref S[1585], (J.T(out Val t102, J.Get(h_316, N.lit, ref S[1582])) ? t102 : (Val)((J.T(J.Get(J.Get(self, N.S, ref S[1583]), N.open, ref S[1584])) ? 1d : 0d))));
if ((J.T(J.Get(h_316, N.i, ref S[1586])) && !J.T(J.GetK(J.Get(self, N.said, ref S[1587]), ("h" + J.S(J.Get(h_316, N.i, ref S[1588]))))))) { _ = J.SetK(J.Get(self, N.said, ref S[1591]), ("h" + J.S(J.Get(h_316, N.i, ref S[1590]))), 1d);
_ = J.M(self, N.call, ref S[1592], "nettie", J.GetK(J.A("", "That's Number Four! Hold on, she sways a lot!", "That's Number Seven! Watch out, he's never fitted through a gate in his life!", "That's Number Two! She's only a little house, so be gentle!"), J.Get(h_316, N.i, ref S[1593])), 4d);
}
if (!J.T(J.Get(h_316, N.i, ref S[1594]))) { _ = J.M(self, N.once, ref S[1595], "first", "nettie", "Oh, we're moving! That's her good knee! Hold on, I'm still in the kitchen!", 5d);
}
return default(Val);
}
public static Val Hollin_36_settle(Val self, Val h_317, Val dt_318) { if (((((!J.T(J.Get(h_317, N.on, ref S[1596])) || !(J.T(J.Get(J.Get(self, N.S, ref S[1597]), N.lit, ref S[1598])) || J.T(J.Get(J.Get(self, N.S, ref S[1599]), N.open, ref S[1600])))) || J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[1601]), N.home, ref S[1602]), J.Get(h_317, N.i, ref S[1603])))) || J.T(J.Get(h_317, N.air, ref S[1604]))) || (J.Eq(J.Get(h_317, N.i, ref S[1605]), (Val)(0d)) && !J.T(J.Get(J.Get(self, N.S, ref S[1606]), N.land, ref S[1607]))))) { return default(Val);
}
double d_319 = Lib.Hypot((J.Xn(J.Get(h_317, N.pos, ref S[1608]), ref S[1609]) - J.Xn(J.Get(h_317, N.step, ref S[1610]), ref S[1611])), (J.Zn(J.Get(h_317, N.pos, ref S[1612]), ref S[1613]) - J.Zn(J.Get(h_317, N.step, ref S[1614]), ref S[1615])));
if ((d_319 < 10d)) { _ = J.Set(h_317, N.sp, ref S[1617], (J.N(J.Get(h_317, N.sp, ref S[1616])) * Lib.Max(0d, (1d - (J.N(dt_318) * 2.2d)))));
}
if (((d_319 > 6.5d) || (J.N(J.Get(h_317, N.sp, ref S[1619])) > 7d))) { Val w_321 = (J.T(out Val t104, J.Get(h_317, N.i, ref S[1620])) ? J.M(J.Get(self, N.houses, ref S[1621]), N.find, ref S[1622], J.F1((_54, q_322) => (Val)(((!J.Eq(q_322, h_317) && !J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[1623]), N.home, ref S[1624]), J.Get(q_322, N.i, ref S[1625])))) && (Lib.Hypot((J.Xn(J.Get(h_317, N.pos, ref S[1634]), ref S[1635]) - J.Xn(J.Get(q_322, N.step, ref S[1636]), ref S[1637])), (J.Zn(J.Get(h_317, N.pos, ref S[1638]), ref S[1639]) - J.Zn(J.Get(q_322, N.step, ref S[1640]), ref S[1641]))) < 3.5d))))) : t104);
if (J.T(w_321)) { _ = J.M(self, N.once, ref S[1642], ("wrong" + J.S(J.Get(h_317, N.i, ref S[1643]))), "tibbs", "Not there! The color of the doormat has to match the door!", 5d);
}
return default(Val);
}
_ = J.M(h_317, N.leave, ref S[1644]);
_ = J.M(J.Get(h_317, N.pos, ref S[1645]), N.copy, ref S[1646], J.Get(h_317, N.step, ref S[1647]));
_ = J.Set(h_317, N.yaw, ref S[1648], 0d);
_ = J.Set(h_317, N.want, ref S[1649], 0d);
_ = J.Set(h_317, N.sp, ref S[1650], 0d);
_ = J.Set(h_317, N.lit, ref S[1651], 1d);
_ = J.SetK(J.Get(J.Get(self, N.S, ref S[1655]), N.home, ref S[1656]), J.Get(h_317, N.i, ref S[1654]), 1d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[1657]), N.shake, ref S[1658], 0.4d);
_ = M_fx.burst_22(J.Get(h_317, N.pos, ref S[1659]), J.O(L12, 70d, 16769184d, 9d, 1d, 0.6d));
Val n_320 = J.Add(J.Add(J.At(J.Get(J.Get(self, N.S, ref S[1660]), N.home, ref S[1661]), 1d), J.At(J.Get(J.Get(self, N.S, ref S[1662]), N.home, ref S[1663]), 2d)), J.At(J.Get(J.Get(self, N.S, ref S[1664]), N.home, ref S[1665]), 3d));
{ double i_323_o = 0d;
for (; (i_323_o < J.N(n_320)); i_323_o++) { double i_323 = i_323_o;
{ _ = Lib.setTimeout(J.F0((_55) => M_audio.bell_26(J.At(J.A(0d, 4d, 7d, 12d), i_323), 0.7d)), (i_323 * 140d));
} } }
_ = J.M(J.Get(self, N.G, ref S[1666]), N.save, ref S[1667]);
if (!J.T(J.Get(h_317, N.i, ref S[1668]))) { return default(Val);
}
if (J.Eq(n_320, (Val)(3d))) { _ = J.M(self, N.win, ref S[1669], "street", at_29((Val)(0d), (Val)((-76d)), 0d));
_ = J.M(self, N.call, ref S[1670], "tibbs", "They're all back! Now there's just the big one. Pick a house and go get that piece!", 6d);
} else { _ = J.M(self, N.call, ref S[1671], "tibbs", J.GetK(J.A("", "One house home! I can finally deliver some mail!", "Two houses home! I've got nine weeks of letters for that one!"), n_320), 4d);
}
return default(Val);
}
public static Val Hollin_36_find(Val self, Val dt_324) { Val n_328 = default(Val);
Val G_325 = J.Get(self, N.G, ref S[1672]);
Val S_326 = J.Get(self, N.S, ref S[1673]);
Val pl_327 = J.Get(G_325, N.player, ref S[1674]);
n_328 = (J.T(out Val t107, J.M(J.Get(self, N.houses, ref S[1675]), N.find, ref S[1676], J.F1((_57, q_330) => J.Get(q_330, N.on, ref S[1677])))) ? t107 : J.Get(self, N.nine, ref S[1678]));
double d_329 = Lib.Hypot((J.Xn(J.Get(pl_327, N.pos, ref S[1679]), ref S[1680]) - J.Xn(J.Get(self, N.wellAt, ref S[1681]), ref S[1682])), (J.Zn(J.Get(pl_327, N.pos, ref S[1683]), ref S[1684]) - J.Zn(J.Get(self, N.wellAt, ref S[1685]), ref S[1686])));
_ = J.Set(J.Get(J.Get(J.Get(self, N.a, ref S[1692]), N.juniper, ref S[1693]), N.model, ref S[1694]), N.visible, ref S[1695], !!(J.T(J.Get(S_326, N.open, ref S[1690])) || J.T(J.Get(S_326, N.land, ref S[1691]))));
if (J.T(J.Get(S_326, N.open, ref S[1696]))) { return default(Val);
}
if (J.T(J.Get(n_328, N.on, ref S[1697]))) { double hd_331 = Lib.Hypot((J.Xn(J.Get(n_328, N.pos, ref S[1698]), ref S[1699]) - J.Xn(J.Get(self, N.wellAt, ref S[1700]), ref S[1701])), (J.Zn(J.Get(n_328, N.pos, ref S[1702]), ref S[1703]) - J.Zn(J.Get(self, N.wellAt, ref S[1704]), ref S[1705])));
if ((hd_331 < 22d)) { double k_333 = (22d / hd_331);
_ = J.Set(J.Get(n_328, N.pos, ref S[1713]), N.x, ref S[1714], (J.Xn(J.Get(self, N.wellAt, ref S[1707]), ref S[1708]) + ((J.Xn(J.Get(n_328, N.pos, ref S[1709]), ref S[1710]) - J.Xn(J.Get(self, N.wellAt, ref S[1711]), ref S[1712])) * k_333)));
_ = J.Set(J.Get(n_328, N.pos, ref S[1722]), N.z, ref S[1723], (J.Zn(J.Get(self, N.wellAt, ref S[1716]), ref S[1717]) + ((J.Zn(J.Get(n_328, N.pos, ref S[1718]), ref S[1719]) - J.Zn(J.Get(self, N.wellAt, ref S[1720]), ref S[1721])) * k_333)));
_ = J.Set(n_328, N.sp, ref S[1725], Lib.Min(J.N(J.Get(n_328, N.sp, ref S[1724])), 1d));
if (J.T(J.Get(S_326, N.land, ref S[1726]))) { _ = J.M(self, N.once, ref S[1727], "stop2", "nettie", "There's somebody sitting by that well! Go on, hop down!", 5d);
} else { _ = J.M(self, N.once, ref S[1728], "stop", "nettie", "She won't go any closer to that well, and I don't blame her. You can't see a thing down there.", 6d);
}
}
{ Arr t111 = J.It(J.Get(self, N.th, ref S[1729])); for (int it111 = 0; it111 < t111.n; it111++) { Val q_334 = t111.a[it111];
{ if ((((J.T(J.Get(q_334, N.on, ref S[1730])) && (Lib.Hypot((J.Xn(J.Get(q_334, N.p, ref S[1739]), ref S[1740]) - J.Xn(J.Get(n_328, N.pos, ref S[1741]), ref S[1742])), (J.Zn(J.Get(q_334, N.p, ref S[1743]), ref S[1744]) - J.Zn(J.Get(n_328, N.pos, ref S[1745]), ref S[1746]))) < 3.6d)) && J.Eq(J.Get(n_328, N.air, ref S[1747]), (Val)(false))) && (J.N(J.Get(n_328, N.sp, ref S[1749])) > 8d))) { _ = J.M(self, N.breakThorn, ref S[1750], q_334);
_ = J.Set(n_328, N.sp, ref S[1752], (J.N(J.Get(n_328, N.sp, ref S[1751])) * 0.6d));
}
} } }
bool near_332(double x_335, double z_336, double r_337) => (Lib.Hypot(((J.Xn(J.Get(n_328, N.pos, ref S[1759]), ref S[1760]) - J.Xn(M_world.HOLL_124, ref S[1761])) - x_335), ((J.Zn(J.Get(n_328, N.pos, ref S[1762]), ref S[1763]) - J.Zn(M_world.HOLL_124, ref S[1764])) - z_336)) < r_337);
if (near_332((-44d), (-18d), 11d)) { _ = J.M(self, N.once, ref S[1765], "lan", "nettie", "That's Juniper's lantern. She's kept it so clean and shiny, but there's nothing in it.", 5d);
}
if (near_332(38d, (-10d), 11d)) { _ = J.M(self, N.once, ref S[1766], "sca", "nettie", "Her scarf! She must be freezing!", 4d);
}
if (near_332(0d, (-40d), 12d)) { _ = J.M(self, N.once, ref S[1767], "grate", "nettie", "She knocked on every door in this street and left a little bit of fire in every fireplace. Then there wasn't any left for her.", 7d);
}
}
if (((J.T(J.Get(n_328, N.lit, ref S[1768])) && !J.T(J.Get(J.Get(self, N.said, ref S[1769]), N.guests, ref S[1770]))) && (d_329 < 60d))) { _ = J.Set(J.Get(self, N.said, ref S[1772]), N.guests, ref S[1773], 1d);
{ Arr t113 = J.It(CAME_35); for (int it113 = 0; it113 < t113.n; it113++) { Val id_338 = J.At(t113.a[it113], 0d);
Val x_339 = J.At(t113.a[it113], 1d);
Val z_340 = J.At(t113.a[it113], 2d);
{ Val a_341 = J.New((Val)M_kin.Actor_24, id_338, at_29((Val)(((J.Xn(J.Get(M_world.HOLL_124, N.well, ref S[1774]), ref S[1775]) + 0.9d) + (J.N(x_339) * 1.3d))), (Val)(((J.Zn(J.Get(M_world.HOLL_124, N.well, ref S[1776]), ref S[1777]) - 5d) - (J.N(z_340) * 1.1d))), 0d), J.Get(G_325, N.scene, ref S[1778]), "holl");
_ = J.M(a_341, N.stand, ref S[1779]);
_ = J.M(M_world.colliders_154, N.splice, ref S[1780], J.M(M_world.colliders_154, N.indexOf, ref S[1781], J.Get(a_341, N.col, ref S[1782])), 1d);
_ = J.Set(a_341, N.col, ref S[1783], Val.Null);
_ = J.Set(J.Get(a_341, N.model, ref S[1785]), N.visible, ref S[1786], false);
Val l_342 = M_fx.glowSprite_24((Val)(16763000d), 1.6d, 0.9d);
_ = J.M(J.Get(l_342, N.position, ref S[1787]), N.set, ref S[1788], 0.5d, 1.3d, 0.5d);
_ = J.M(J.Get(a_341, N.model, ref S[1789]), N.add, ref S[1790], l_342);
_ = J.M(J.Get(self, N.guests, ref S[1791]), N.push, ref S[1792], a_341);
} } }
}
if ((((((((J.N(J.M(J.Get(J.Get(J.Get(self, N.a, ref S[1798]), N.juniper, ref S[1799]), N.pos, ref S[1800]), N.distanceTo, ref S[1801], J.Get(pl_327, N.pos, ref S[1802]))) < 3.4d) && J.T(J.Get(pl_327, N.grounded, ref S[1803]))) && !J.T(J.Get(self, N.met, ref S[1804]))) && !J.T(J.Get(G_325, N.hang, ref S[1805]))) && J.T(J.Get(S_326, N.land, ref S[1806]))) && !J.T(J.Get(self, N.drop, ref S[1807]))) && !J.T(J.Get(G_325, N.celeb, ref S[1808])))) { _ = J.M(self, N.meet, ref S[1809]);
}
return default(Val);
}
public static Val Hollin_36_at(Val self, Val who_343) { return (J.T(out Val t115, (J.NN(out Val t116, J.GetK(J.Get(self, N.a, ref S[1810]), who_343)) ? J.Get(t116, N.pos, ref S[1811]) : default(Val))) ? t115 : (J.NN(out Val t118, J.Get(self, N.guests, ref S[1812])) && J.NN(out Val t117, J.M(t118, N.find, ref S[1813], J.F1((_60, q_344) => (Val)(J.Eq(J.Get(q_344, N.id, ref S[1814]), who_343))))) ? J.Get(t117, N.pos, ref S[1815]) : default(Val)));
}
public static Val Hollin_36_meet(Val self) { Val G_345 = default(Val);
Val j_346 = default(Val);
Val D_348 = default(Val);
G_345 = J.Get(self, N.G, ref S[1816]);
j_346 = J.Get(J.Get(self, N.a, ref S[1817]), N.juniper, ref S[1818]);
_ = J.Set(self, N.met, ref S[1819], true);
_ = J.Set(self, N.breath, ref S[1820], 1d);
{ Arr t119 = J.It(J.Get(self, N.hands, ref S[1821])); for (int it119 = 0; it119 < t119.n; it119++) { Val h_349 = t119.a[it119];
{ _ = J.Set(h_349, N.on, ref S[1822], Val.Null);
} } }
Val come_347() { _ = J.Set(J.Get(self, N.camp, ref S[1824]), N.lit, ref S[1825], true);
_ = J.M(J.Get(self, N.guests, ref S[1826]), N.forEach, ref S[1827], J.F2((_63, q_350, i_351) => { Val to_352 = default(Val);
_ = J.Set(J.Get(q_350, N.model, ref S[1829]), N.visible, ref S[1830], true);
to_352 = J.M(J.Get(q_350, N.pos, ref S[1831]), N.clone, ref S[1832]);
Val w_353 = J.M(J.M(J.M(v_24, N.subVectors, ref S[1833], to_352, J.Get(self, N.wellAt, ref S[1834])), N.setY, ref S[1835], 0d), N.normalize, ref S[1836]);
_ = J.M(J.Get(q_350, N.pos, ref S[1837]), N.addScaledVector, ref S[1838], w_353, J.Add((Val)(9d), i_351));
_ = J.Set(q_350, N.yaw, ref S[1841], Lib.Atan2((-J.Xn(w_353, ref S[1839])), (-J.Zn(w_353, ref S[1840]))));
_ = J.M(q_350, N.fly, ref S[1842], to_352, (1.5d + (J.N(i_351) * 0.3d)), 0d, J.F0((_64) => { _ = J.Set(q_350, N.yaw, ref S[1849], Lib.Atan2((J.Xn(J.Get(j_346, N.pos, ref S[1843]), ref S[1844]) - J.Xn(to_352, ref S[1845])), (J.Zn(J.Get(j_346, N.pos, ref S[1846]), ref S[1847]) - J.Zn(to_352, ref S[1848]))));
return default(Val);
}));
_ = J.M(q_350, N.play, ref S[1850], "Walking_A");
return default(Val);
}));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
return default(Val);
}
D_348 = J.Get(J.Get(J.Get(G_345, N.road, ref S[1851]), N.S, ref S[1852]), N.said, ref S[1853]);
_ = J.M(J.Get(G_345, N.story, ref S[1854]), N.scene, ref S[1855], J.A(J.A("juniper", "Oh! Hello. I'm just sitting down for a minute."), J.A("ember", "Are you Juniper? We've been looking for you everywhere!"), J.A("juniper", "Why? What did I do?", "There was a lady here. She said I could have a nice warm rest, as long as I liked. It was kind of her, but I still had people to find.")), J.F0((_65) => { _ = J.Set(D_348, N.well, ref S[1856], 1d);
_ = come_347();
_ = Lib.setTimeout(J.F0((_66) => J.M(J.Get(G_345, N.story, ref S[1857]), N.scene, ref S[1858], J.A(J.A("juniper", "Oh, there's a lot of you. I'm sorry, I'm all out. I did look."), J.A("moss", "You walked past my camp. I said I had eleven lights and I couldn't spare one."), J.A("juniper", "I remember. You counted them for me."), J.A("moss", "Yes. Well. Hold your lantern still."), J.A("do", J.F0((_67) => { _ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.M(J.M(v_24, N.copy, ref S[1859], J.Get(j_346, N.pos, ref S[1860])), N.setY, ref S[1861], (J.Yn(J.Get(j_346, N.pos, ref S[1862]), ref S[1863]) + 1d)), J.O(L11, 60d, 16767120d, 4d, 1.4d, 0.4d, 3d));
return default(Val);
})), J.A("bram", "So that's what you look like. I had you taller."), J.A("hesper", "One from me. And one from the goat."), J.A("agnes", "You went without your coat."), J.A("juniper", "I know, Mom."), J.A("agnes", "I ran after you with it. I got as far as the gate. And then I shut the gate, June. I shut it."), J.A("juniper", "Do you have it with you?"), J.A("agnes", "What?"), J.A("juniper", "The coat. I'm really cold, Mom."), J.A("do", J.F0((_68) => { _ = J.M(J.Get(j_346, N.person, ref S[1864]), N.wear, ref S[1865], J.M(self, N.coat, ref S[1866]));
Val m_354 = J.M(J.Get(self, N.guests, ref S[1867]), N.find, ref S[1868], J.F1((_69, q_355) => (Val)(J.Eq(J.Get(q_355, N.id, ref S[1869]), (Val)("agnes")))));
if (J.T(m_354)) { _ = J.M(J.M(J.M(v_24, N.subVectors, ref S[1870], J.Get(m_354, N.pos, ref S[1871]), J.Get(j_346, N.pos, ref S[1872])), N.setY, ref S[1873], 0d), N.normalize, ref S[1874]);
_ = J.M(J.M(J.Get(m_354, N.pos, ref S[1875]), N.copy, ref S[1876], J.Get(j_346, N.pos, ref S[1877])), N.addScaledVector, ref S[1878], v_24, 1.1d);
}
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
return default(Val);
}))), J.F0((_70) => J.M(self, N.opened, ref S[1879])))), 1900d);
return default(Val);
}));
return default(Val);
}
public static Val Hollin_36_opened(Val self) { Val G_356 = J.Get(self, N.G, ref S[1880]);
Val j_357 = J.Get(J.Get(self, N.a, ref S[1881]), N.juniper, ref S[1882]);
_ = J.M(self, N.wake, ref S[1883]);
_ = J.M(J.Get(G_356, N.ui, ref S[1884]), N.banner, ref S[1885], "she buttons every button", "Hollin End", "Juniper is found");
{ Arr t122 = J.It(J.Get(self, N.lamps, ref S[1886])); for (int it122 = 0; it122 < t122.n; it122++) { Val l_358 = t122.a[it122];
{ _ = J.M(l_358, N.kindle, ref S[1887]);
} } }
{ Arr t123 = J.It(J.Get(self, N.th, ref S[1888])); for (int it123 = 0; it123 < t123.n; it123++) { Val q_359 = t123.a[it123];
{ _ = J.M(self, N.breakThorn, ref S[1889], q_359);
} } }
_ = J.M(J.Get(self, N.houses, ref S[1890]), N.forEach, ref S[1891], J.F1((_72, h_360) => { _ = J.Set(h_360, N.lit, ref S[1892], 1d);
return default(Val);
}));
_ = J.Set(self, N.met, ref S[1893], false);
_ = M_fx.burst_22(J.Get(j_357, N.pos, ref S[1894]), J.O(L11, 120d, 16767120d, 9d, 1.8d, 0.6d, 5d));
_ = J.Set(j_357, N.rest, ref S[1895], Val.Null);
_ = J.M(j_357, N.stand, ref S[1896], J.M(J.Get(j_357, N.pos, ref S[1897]), N.clone, ref S[1898]));
_ = J.M(j_357, N.play, ref S[1899], "Cheer", true);
{ Arr t124 = J.It(J.Get(self, N.guests, ref S[1900])); for (int it124 = 0; it124 < t124.n; it124++) { Val q_361 = t124.a[it124];
{ _ = J.M(q_361, N.play, ref S[1901], "Cheer", true);
} } }
_ = J.M(self, N.win, ref S[1902], "juniper", at_29((Val)((J.Xn(J.Get(M_world.HOLL_124, N.well, ref S[1903]), ref S[1904]) + 8d)), (Val)((J.Zn(J.Get(M_world.HOLL_124, N.well, ref S[1905]), ref S[1906]) - 4d)), 0d));
_ = J.Set(self, N.goT, ref S[1907], 60d);
return default(Val);
}
public static Val Hollin_36_falls(Val self, Val dt_362) { Val q_363 = J.Get(self, N.drop, ref S[1908]);
Val G_364 = J.Get(self, N.G, ref S[1909]);
Val p_365 = J.Get(J.Get(G_364, N.player, ref S[1910]), N.pos, ref S[1911]);
if (!J.T(q_363)) { return default(Val);
}
_ = J.Set(q_363, N.t, ref S[1913], J.Add(J.Get(q_363, N.t, ref S[1912]), dt_362));
double k_366 = Lib.Min(1d, (J.N(J.Get(q_363, N.t, ref S[1914])) / 2.2d));
_ = J.M(v_24, N.set, ref S[1915], J.X(p_365, ref S[1916]), (J.Yn(p_365, ref S[1917]) + 2.6d), J.Z(p_365, ref S[1918]));
_ = J.Set(J.Get(self, N.piece, ref S[1920]), N.visible, ref S[1921], true);
_ = J.M(J.Get(J.Get(self, N.piece, ref S[1922]), N.position, ref S[1923]), N.lerpVectors, ref S[1924], J.Get(q_363, N.a, ref S[1925]), v_24, (k_366 * k_366));
_ = J.Set(J.Tmp(out Val t126, J.Get(J.Get(self, N.piece, ref S[1926]), N.position, ref S[1927])), N.y, ref S[1929], (J.Yn(t126, ref S[1928]) + (Lib.Sin((k_366 * Math.PI)) * 14d)));
_ = J.Set(J.Tmp(out Val t127, J.Get(J.Get(J.Get(J.Get(self, N.piece, ref S[1930]), N.userData, ref S[1931]), N.rock, ref S[1932]), N.rotation, ref S[1933])), N.y, ref S[1935], (J.Yn(t127, ref S[1934]) + (J.N(dt_362) * 7d)));
if ((Lib.Random() < (J.N(dt_362) * 60d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.piece, ref S[1936]), N.position, ref S[1937]), J.O(L21, 0d, 1d, 0d), J.O(L22, 16767370d, 0.8d, 0.45d));
}
if ((k_366 == 1d)) { _ = J.Set(self, N.drop, ref S[1938], Val.Null);
_ = J.Set(J.Get(self, N.piece, ref S[1940]), N.visible, ref S[1941], false);
_ = J.Set(J.Get(G_364, N.road, ref S[1943]), N.holding, ref S[1944], true);
_ = M_audio.sfx_20((Val)("evolve"), default(Val));
}
return default(Val);
}
public static Val Hollin_36_lines(Val self, Val id_367) { Val S_368 = J.Get(self, N.S, ref S[1945]);
Val n_369 = J.Get(self, N.nine, ref S[1946]);
if (!J.T(J.Get(S_368, N.open, ref S[1947]))) { return J.GetK(J.O(L4, (J.T(J.Get(S_368, N.land, ref S[1948])) ? J.A("The fog's lifting! I can see all the way down to the well.", "Is that somebody sitting there?") : (J.T(J.M(self, N.strays, ref S[1949])) ? J.A("That's all the little ones home. Now there's just the big one, out there, wearing the village hall.", "It's got a piece of the sun up in the attic, and it won't share. Pick a house and go hit it. I'd put my money on Number Nine.") : (J.T(J.Get(S_368, N.lit, ref S[1950])) ? J.A("Now it's warmed up, the others might come home too. They've forgotten where they live, that's all.", "Get up on a roof and walk the house to the doormat that matches its door. Then stand still a second.", "But leave the big one for last. It's got a piece of the sun up in the attic, and it won't share.") : J.M(self, N.pick, ref S[1951], id_367, J.A(J.A("I've delivered mail on this street for forty years, and now the street's gotten up and walked off.", "I've got a letter here for Number Four, and I can't find Number Four. Yesterday I put it through a hedge, just to stay in practice."), J.A("Don't walk into that fog. It'll drain the strength right out of you before you're halfway across. You need to be up high, on something with long legs.")))))), (J.T(J.Get(S_368, N.lit, ref S[1952])) ? J.A("Go on, climb up on the roof! It's quite comfortable once you get used to it.", "I'll be in the kitchen. If we're about to fall over, give me a shout so I can hold on to the plates.") : J.A("The whole village got up and wandered off in the fog. Number Nine stayed. She's got a bad knee, and her fire went out, so she's too cold to move.", "Could you spare a little fire?")), J.A("...")), id_367);
}
return J.GetK(J.O(L4, (J.T(J.M(self, N.strays, ref S[1953])) ? J.M(self, N.pick, ref S[1954], id_367, J.A(J.A("Everyone's home, and every house is back in the right order. I've walked up and down the street three times this morning, just because I can."), J.A("We put the village hall back, but it still leans a little. I think it liked being tall."))) : J.A("Now that it's light again, the houses are ready to come home. They just can't remember where they belong.", "Each house has a doormat the same color as its door. Climb up on a roof, walk the house over to the right mat, and stand still for a moment.")), (J.T(J.Get(S_368, N.privy, ref S[1955])) ? J.M(self, N.pick, ref S[1956], id_367, J.A(J.A("My husband finally came out of there. He's had three breakfasts."), J.A("Number Nine really likes you. She doesn't kneel down like that for just anybody."))) : J.A("The outhouse has run away, and my husband was in it at the time.", "It's too fast to catch straight away, but it does get tired. When it stops, jump on the roof.")), J.M(self, N.pick, ref S[1957], id_367, J.A(J.A("They won't let me lift a finger. I've been given nine blankets so far.", "I can't stop looking at my lantern. Everybody put a little of their own light in it. The goat's is the brightest."), J.A("Mom says I can stay up as late as I like! I don't think anybody's going to bed tonight."), J.A("Are you going far? You should take a coat. Everyone keeps telling me that, so now I'm telling you.")))), id_367);
}
public static Val Hollin_36_board(Val self, Val p_370) { Val S_371 = default(Val);
S_371 = J.Get(self, N.S, ref S[1958]);
double far_372(Val h_373) => (Lib.Hypot((J.Xn(p_370, ref S[1959]) - J.Xn(J.Get(h_373, N.pos, ref S[1960]), ref S[1961])), (J.Zn(p_370, ref S[1962]) - J.Zn(J.Get(h_373, N.pos, ref S[1963]), ref S[1964]))) + ((J.T(J.Get(h_373, N.i, ref S[1965])) && !J.T(J.GetK(J.Get(S_371, N.home, ref S[1966]), J.Get(h_373, N.i, ref S[1967])))) ? 0d : 20d));
{ Arr t130 = J.It(J.M((Val)J.A0().AddAll(J.Get(self, N.houses, ref S[1968])), N.sort, ref S[1969], J.F2((_77, a_374, b_375) => (Val)((far_372(a_374) - far_372(b_375)))))); for (int it130 = 0; it130 < t130.n; it130++) { Val h_376 = t130.a[it130];
{ if ((((J.N(J.Get(h_376, N.off, ref S[1971])) <= 0d) && (((Lib.Hypot((J.Xn(p_370, ref S[1978]) - J.Xn(J.Get(h_376, N.pos, ref S[1979]), ref S[1980])), (J.Zn(p_370, ref S[1981]) - J.Zn(J.Get(h_376, N.pos, ref S[1982]), ref S[1983]))) < 7d) && (Math.Abs((J.Yn(p_370, ref S[1987]) - J.Yn(J.Get(h_376, N.pos, ref S[1988]), ref S[1989]))) < 4d)) || J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[1990]), N.player, ref S[1991]), N.standingOn, ref S[1992]), J.Get(h_376, N.plat, ref S[1993])))) && !((J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[1994]), N.home, ref S[1995]), J.Get(h_376, N.i, ref S[1996]))) && J.T(J.Get(h_376, N.i, ref S[1997]))) && !J.T(J.M(self, N.done, ref S[1998], "street"))))) { if (((J.T(J.Get(h_376, N.i, ref S[1999])) && !J.T(J.Get(J.Get(self, N.S, ref S[2000]), N.open, ref S[2001]))) && !J.T(J.Get(J.Get(self, N.S, ref S[2002]), N.lit, ref S[2003])))) { continue;
}
if (!J.T(J.Get(h_376, N.lit, ref S[2004]))) { if (J.Eq(J.Get(h_376, N.i, ref S[2005]), (Val)(0d))) { return J.O(L23, "<b>Number Nine.</b> The grate is cold", J.F0((_78) => J.M(J.Get(J.Get(self, N.G, ref S[2006]), N.ui, ref S[2007]), N.hint, ref S[2008], "You hear a creak, but nobody answers.", 3d)));
}
continue;
}
return J.O(L23, string.Concat("<span class=\"btn x\">X</span> Knock on ", J.S(J.Get(J.Get(h_376, N.K, ref S[2009]), N.name, ref S[2010]))), J.F0((_79) => J.M(h_376, N.board, ref S[2011])));
}
} } }
return Val.Null;
}
public static Val Hollin_36_light(Val self) { Val n_377 = J.Get(self, N.nine, ref S[2012]);
if (J.T(J.Get(n_377, N.lit, ref S[2013]))) { return default(Val);
}
{ Arr t131 = J.It(J.Get(self, N.houses, ref S[2014])); for (int it131 = 0; it131 < t131.n; it131++) { Val h_378 = t131.a[it131];
{ _ = J.Set(h_378, N.lit, ref S[2015], 1d);
} } }
_ = J.Set(J.Get(self, N.S, ref S[2017]), N.lit, ref S[2018], 1d);
_ = M_audio.sfx_20((Val)("ember"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.M(n_377, N.chimney, ref S[2019], v2_25), J.O(L11, 60d, 16756816d, 7d, 1.2d, 0.6d, 5d));
_ = J.M(J.Get(self, N.G, ref S[2020]), N.shake, ref S[2021], 0.3d);
_ = J.M(self, N.once, ref S[2022], "lit", "nettie", "Oh, that's lovely and warm! Hold on, is the house standing up? It's standing up!", 5d);
_ = J.M(J.Get(self, N.G, ref S[2023]), N.save, ref S[2024]);
return default(Val);
}
public static Val Hollin_36_fireAt(Val self, Val p_379, Val r_380) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[2025]), N.level, ref S[2026]), (Val)("holl"))) { return (Val)(false);
}
Val n_381 = J.Get(self, N.nine, ref S[2027]);
bool hit_382 = false;
if (((!J.T(J.Get(n_381, N.lit, ref S[2028])) && (Lib.Hypot((J.Xn(p_379, ref S[2035]) - J.Xn(J.Get(n_381, N.pos, ref S[2036]), ref S[2037])), (J.Zn(p_379, ref S[2038]) - J.Zn(J.Get(n_381, N.pos, ref S[2039]), ref S[2040]))) < J.N(J.Add(r_380, (Val)(3.2d))))) && (Math.Abs(((J.Yn(p_379, ref S[2044]) - J.Yn(J.Get(n_381, N.pos, ref S[2045]), ref S[2046])) - 3d)) < 5.5d))) { _ = J.M(self, N.light, ref S[2047]);
return (Val)(true);
}
{ Arr t133 = J.It(J.Get(self, N.lamps, ref S[2048])); for (int it133 = 0; it133 < t133.n; it133++) { Val l_383 = t133.a[it133];
{ if ((((!J.T(J.Get(l_383, N.lit, ref S[2049])) && (Lib.Hypot((J.Xn(p_379, ref S[2056]) - J.Xn(J.Get(l_383, N.pos, ref S[2057]), ref S[2058])), (J.Zn(p_379, ref S[2059]) - J.Zn(J.Get(l_383, N.pos, ref S[2060]), ref S[2061]))) < J.N(J.Add(r_380, (Val)(1d))))) && (J.Yn(p_379, ref S[2065]) > J.Yn(J.Get(l_383, N.@base, ref S[2066]), ref S[2067]))) && (J.Yn(p_379, ref S[2071]) < (J.Yn(J.Get(l_383, N.pos, ref S[2072]), ref S[2073]) + 1.6d)))) { _ = J.M(l_383, N.kindle, ref S[2074]);
_ = (hit_382 = true);
_ = M_audio.sfx_20((Val)("ember"), default(Val));
_ = M_fx.burst_22(J.Get(l_383, N.pos, ref S[2075]), J.O(L12, 26d, 16756816d, 4d, 0.7d, 0.5d));
}
} } }
{ Arr t134 = J.It(J.Get(self, N.th, ref S[2076])); for (int it134 = 0; it134 < t134.n; it134++) { Val q_384 = t134.a[it134];
{ if (((J.T(J.Get(q_384, N.on, ref S[2077])) && (Lib.Hypot((J.Xn(p_379, ref S[2084]) - J.Xn(J.Get(q_384, N.p, ref S[2085]), ref S[2086])), (J.Zn(p_379, ref S[2087]) - J.Zn(J.Get(q_384, N.p, ref S[2088]), ref S[2089]))) < J.N(J.Add(r_380, (Val)(1.6d))))) && (J.Yn(p_379, ref S[2093]) < (J.Yn(J.Get(q_384, N.p, ref S[2094]), ref S[2095]) + 6d)))) { _ = J.M(self, N.breakThorn, ref S[2096], q_384);
_ = (hit_382 = true);
}
} } }
{ Arr t135 = J.It(J.Get(self, N.hands, ref S[2097])); for (int it135 = 0; it135 < t135.n; it135++) { Val h_385 = t135.a[it135];
{ if ((((J.N(J.Get(h_385, N.k, ref S[2099])) > 0.4d) && !J.T(J.Get(h_385, N.on, ref S[2100]))) && (Lib.Hypot((J.Xn(p_379, ref S[2107]) - J.Xn(J.Get(h_385, N.p, ref S[2108]), ref S[2109])), (J.Zn(p_379, ref S[2110]) - J.Zn(J.Get(h_385, N.p, ref S[2111]), ref S[2112]))) < J.N(J.Add(r_380, (Val)(1.4d)))))) { _ = J.Set(h_385, N.cd, ref S[2113], 7d);
_ = (hit_382 = true);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(h_385, N.o, ref S[2114]), N.position, ref S[2115]), J.O(L12, 24d, 9399551d, 7d, 0.6d, 0.5d));
}
} } }
if (J.T(J.M(self, N.ballHit, ref S[2116], p_379))) { _ = J.M(self, N.hitAt, ref S[2117], p_379, 1d, 1d);
_ = (hit_382 = true);
}
return (Val)(hit_382);
}
public static Val Hollin_36_targets(Val self, Val consider_386, Val fire_387) { if ((!J.Eq(J.Get(J.Get(self, N.G, ref S[2118]), N.level, ref S[2119]), (Val)("holl")) || !J.T(fire_387))) { return default(Val);
}
Val n_388 = J.Get(self, N.nine, ref S[2120]);
if (!J.T(J.Get(n_388, N.lit, ref S[2121]))) { _ = J.C(consider_386, (Val)new Three.Vector3(J.X(J.Get(n_388, N.pos, ref S[2122]), ref S[2123]), (J.Yn(J.Get(n_388, N.pos, ref S[2124]), ref S[2125]) + 2.4d), (J.Zn(J.Get(n_388, N.pos, ref S[2126]), ref S[2127]) + 2d)), 0.25d);
}
{ Arr t136 = J.It(J.Get(self, N.lamps, ref S[2128])); for (int it136 = 0; it136 < t136.n; it136++) { Val l_389 = t136.a[it136];
{ if (!J.T(J.Get(l_389, N.lit, ref S[2129]))) { _ = J.C(consider_386, J.Get(l_389, N.pos, ref S[2130]), 0.3d);
}
} } }
{ Arr t137 = J.It(J.Get(self, N.hands, ref S[2131])); for (int it137 = 0; it137 < t137.n; it137++) { Val h_390 = t137.a[it137];
{ if ((J.N(J.Get(h_390, N.k, ref S[2133])) > 0.4d)) { _ = J.C(consider_386, J.M(J.M(J.Get(J.Get(h_390, N.o, ref S[2134]), N.position, ref S[2135]), N.clone, ref S[2136]), N.add, ref S[2137], (Val)new Three.Vector3(0d, 2d, 0d)), 0.15d);
}
} } }
if (J.T(J.Get(self, N.boss, ref S[2138]))) { _ = J.C(consider_386, J.M(J.M(v2_25, N.set, ref S[2139], J.X(J.Get(J.Get(self, N.lo, ref S[2140]), N.p, ref S[2141]), ref S[2142]), (J.Yn(J.Get(J.Get(self, N.lo, ref S[2143]), N.p, ref S[2144]), ref S[2145]) + 5d), J.Z(J.Get(J.Get(self, N.lo, ref S[2146]), N.p, ref S[2147]), ref S[2148])), N.clone, ref S[2149]), 0.2d);
}
return default(Val);
}
public static Val Hollin_36_cast(Val self, Val kind_391) { return (J.T(out Val t138, (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[2150]), N.level, ref S[2151]), (Val)("holl")))) ? J.M(J.Get(self, N.houses, ref S[2152]), N.some, ref S[2153], J.F1((_84, h_392) => J.M(h_392, N.cast, ref S[2154], kind_391))) : t138);
}
public static Val Hollin_36_pound(Val self, Val p_393) { _ = J.M(self, N.hitAt, ref S[2155], p_393, 1d, 1d, true);
return default(Val);
}
public static Val Hollin_36_lights(Val self) { return (Val)J.A0().AddAll(J.Get(self, N.lamps, ref S[2156])).Add(J.Get(self, N.camp, ref S[2157]));
}
public static Val Hollin_36_next(Val self) { Val S_394 = default(Val);
S_394 = J.Get(self, N.S, ref S[2158]);
if (!J.T(J.Get(S_394, N.lit, ref S[2159]))) { return J.O(L24, "Light the grate at Number Nine", J.Get(J.Get(self, N.nine, ref S[2160]), N.pos, ref S[2161]), "holl");
}
Val h_395 = (J.T(out Val t139, J.M(J.Get(self, N.houses, ref S[2162]), N.find, ref S[2163], J.F1((_88, q_396) => (J.T(out Val t140, (J.T(out Val t141, J.Get(q_396, N.on, ref S[2164])) ? J.Get(q_396, N.i, ref S[2165]) : t141)) ? (Val)(!J.T(J.GetK(J.Get(S_394, N.home, ref S[2166]), J.Get(q_396, N.i, ref S[2167])))) : t140)))) ? t139 : J.M(J.Get(self, N.houses, ref S[2168]), N.find, ref S[2169], J.F1((_89, q_397) => (J.T(out Val t142, J.Get(q_397, N.i, ref S[2170])) ? (Val)(!J.T(J.GetK(J.Get(S_394, N.home, ref S[2171]), J.Get(q_397, N.i, ref S[2172])))) : t142))));
if (J.T(h_395)) { return (J.T(J.Get(h_395, N.on, ref S[2173])) ? J.O(L24, "Take it to the matching doormat", J.Get(h_395, N.step, ref S[2174]), "holl") : J.O(L24, "Ride the houses home", J.Get(h_395, N.pos, ref S[2175]), "holl"));
}
if (!J.T(J.Get(S_394, N.land, ref S[2176]))) { return J.O(L24, "Take a house and get the piece from the big one", J.Get(J.Get(self, N.lo, ref S[2177]), N.p, ref S[2178]), "holl");
}
if (!J.T(J.Get(S_394, N.open, ref S[2179]))) { return J.O(L24, "Go down to the well", J.Get(self, N.wellAt, ref S[2180]), "holl");
}
if (!J.T(J.Get(S_394, N.privy, ref S[2181]))) { return J.O(L24, "Catch the outhouse", J.Get(J.Get(self, N.pr, ref S[2182]), N.p, ref S[2183]), "holl");
}
return Val.Null;
}
public static Val Hollin_36_update(Val self, Val dt_398) { Val G_399 = J.Get(self, N.G, ref S[2184]);
Val S_400 = J.Get(self, N.S, ref S[2185]);
Val pl_401 = J.Get(G_399, N.player, ref S[2186]);
if (!J.T(J.M(self, N.tick, ref S[2187], dt_398))) { { Arr t143 = J.It(J.Get(self, N.houses, ref S[2188])); for (int it143 = 0; it143 < t143.n; it143++) { Val h_402 = t143.a[it143];
{ if (J.T(J.Get(h_402, N.on, ref S[2189]))) { _ = J.M(h_402, N.leave, ref S[2190], false);
}
} } }
_ = J.Set(J.Get(J.Get(self, N.dark, ref S[2193]), N.style, ref S[2194]), N.opacity, ref S[2195], 0d);
return default(Val);
}
if (!J.Eq(J.Get(G_399, N.level, ref S[2196]), (Val)("holl"))) { _ = J.Set(J.Get(J.Get(self, N.dark, ref S[2199]), N.style, ref S[2200]), N.opacity, ref S[2201], 0d);
return default(Val);
}
{ Arr t146 = J.It(J.Get(self, N.houses, ref S[2202])); for (int it146 = 0; it146 < t146.n; it146++) { Val h_403 = t146.a[it146];
{ if (((J.Eq(J.Get(h_403, N.i, ref S[2203]), (Val)(0d)) && !J.T(J.Get(S_400, N.open, ref S[2204]))) && !J.T(J.Get(h_403, N.lit, ref S[2205])))) { _ = J.Set(h_403, N.want, ref S[2206], 0d);
} else if (((J.T(J.Get(h_403, N.lit, ref S[2207])) && !J.T(J.Get(h_403, N.on, ref S[2208]))) && !J.T(J.GetK(J.Get(S_400, N.home, ref S[2209]), J.Get(h_403, N.i, ref S[2210]))))) { _ = J.Set(h_403, N.want, ref S[2227], ((Lib.Hypot((J.Xn(J.Get(h_403, N.pos, ref S[2219]), ref S[2220]) - J.Xn(J.Get(pl_401, N.pos, ref S[2221]), ref S[2222])), (J.Zn(J.Get(h_403, N.pos, ref S[2223]), ref S[2224]) - J.Zn(J.Get(pl_401, N.pos, ref S[2225]), ref S[2226]))) < 11d) ? 0.12d : 1d));
} else if ((J.T(J.GetK(J.Get(S_400, N.home, ref S[2228]), J.Get(h_403, N.i, ref S[2229]))) && !J.T(J.Get(h_403, N.on, ref S[2230])))) { _ = J.Set(h_403, N.want, ref S[2231], 0d);
}


_ = J.M(h_403, N.update, ref S[2232], dt_398);
} } }
{ Arr t147 = J.It(J.Get(self, N.houses, ref S[2233])); for (int it147 = 0; it147 < t147.n; it147++) { Val h_404 = t147.a[it147];
{ _ = J.M(self, N.settle, ref S[2234], h_404, dt_398);
} } }
_ = J.M(self, N.find, ref S[2235], dt_398);
_ = J.M(self, N.mist, ref S[2236], dt_398);
_ = J.M(self, N.grab, ref S[2237], dt_398);
_ = J.M(self, N.land, ref S[2238], dt_398);
_ = J.M(self, N.falls, ref S[2239], dt_398);
_ = J.M(self, N.privy, ref S[2240], dt_398);
{ Arr t148 = J.It(J.Get(self, N.lamps, ref S[2241])); for (int it148 = 0; it148 < t148.n; it148++) { Val l_405 = t148.a[it148];
{ _ = J.M(J.Get(J.Get(J.Get(l_405, N.m, ref S[2242]), N.material, ref S[2243]), N.color, ref S[2244]), N.set, ref S[2245], (J.T(J.Get(l_405, N.lit, ref S[2246])) ? 16767120d : 2763318d));
_ = J.M(J.Get(J.Get(l_405, N.g, ref S[2247]), N.scale, ref S[2248]), N.setScalar, ref S[2249], (J.T(J.Get(l_405, N.lit, ref S[2250])) ? (4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2251])) * 7d)) * 0.2d)) : 0.01d));
} } }
{ Arr t149 = J.It(J.Get(self, N.guests, ref S[2252])); for (int it149 = 0; it149 < t149.n; it149++) { Val q_406 = t149.a[it149];
{ if (J.T(J.Get(J.Get(q_406, N.model, ref S[2253]), N.visible, ref S[2254]))) { _ = J.M(q_406, N.update, ref S[2255], dt_398, G_399);
if ((!J.T(J.Get(q_406, N.move, ref S[2256])) && J.Eq((J.NN(out Val t150, J.Get(q_406, N.now, ref S[2257])) ? J.Get(J.M(t150, N.getClip, ref S[2258]), N.name, ref S[2259]) : default(Val)), (Val)("Walking_A")))) { _ = J.M(q_406, N.play, ref S[2260], "Idle");
}
}
} } }
if ((((J.N(J.Get(self, N.goT, ref S[2262])) > 0d) && (Lib.Hypot((J.Xn(J.Get(pl_401, N.pos, ref S[2271]), ref S[2272]) - J.Xn(J.Get(self, N.wellAt, ref S[2273]), ref S[2274])), (J.Zn(J.Get(pl_401, N.pos, ref S[2275]), ref S[2276]) - J.Zn(J.Get(self, N.wellAt, ref S[2277]), ref S[2278]))) > 45d)) && !J.T(J.Get(J.Get(G_399, N.story, ref S[2279]), N.playing, ref S[2280])))) { _ = J.Set(self, N.goT, ref S[2281], 0d);
_ = J.Set(J.Get(self, N.camp, ref S[2283]), N.lit, ref S[2284], false);
{ Arr t152 = J.It(J.Get(self, N.guests, ref S[2285])); for (int it152 = 0; it152 < t152.n; it152++) { Val q_407 = t152.a[it152];
{ _ = J.Set(J.Get(q_407, N.model, ref S[2287]), N.visible, ref S[2288], false);
} } }
_ = J.M(self, N.sitHome, ref S[2289]);
}
if ((((!J.T(J.Get(J.Get(self, N.said, ref S[2290]), N.hi, ref S[2291])) && !J.T(J.Get(S_400, N.lit, ref S[2292]))) && (Lib.Hypot((J.Xn(J.Get(pl_401, N.pos, ref S[2303]), ref S[2304]) - J.Xn(J.Get(J.Get(self, N.spot, ref S[2305]), N.tibbs, ref S[2306]), ref S[2307])), (J.Zn(J.Get(pl_401, N.pos, ref S[2308]), ref S[2309]) - J.Zn(J.Get(J.Get(self, N.spot, ref S[2310]), N.tibbs, ref S[2311]), ref S[2312]))) < 22d)) && J.T(J.Get(pl_401, N.grounded, ref S[2313])))) { _ = J.M(self, N.once, ref S[2314], "hi", "tibbs", "Careful on that step! It's all that's left of my house!", 4d);
}
return default(Val);
}
public static double wrap_27(double a_37) => Lib.Atan2(Lib.Sin(a_37), Lib.Cos(a_37));
public static Val rng_28(double s_38) => J.F0((_93) => (Val)(((s_38 = ((s_38 * 16807d) % 2147483647d)) / 2147483647d)));
public static Val at_29(Val x_39, Val z_40, double up_41) => (Val)new Three.Vector3(J.Add(J.X(M_world.HOLL_124, ref S[2315]), x_39), ((J.Yn(M_world.HOLL_124, ref S[2316]) + M_world.hollH_125(x_39, z_40)) + up_41), J.Add(J.Z(M_world.HOLL_124, ref S[2317]), z_40));
}
}

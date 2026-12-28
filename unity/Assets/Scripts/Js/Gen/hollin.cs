// Written by unity/tools/translate from src/hollin.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_hollin {
static readonly Site[] S = new Site[2079];
static readonly Lit L0 = new Lit(N.R, N.speed, N.heart, N.title, N.names);
static readonly Lit L1 = new Lit(N.tibbs, N.nettie, N.juniper, N.bram, N.wren, N.nell, N.linnet, N.agnes, N.privy);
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
static readonly Lit L18 = new Lit(N.p, N.yaw, N.sp, N.f, N.t, N.seen, N.done);
static readonly Lit L19 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vx, N.vz, N.vy);
static readonly Lit L20 = new Lit(N.x, N.y, N.z);
static readonly Lit L21 = new Lit(N.color, N.life, N.size);
static readonly Lit L22 = new Lit(N.html, N.act);
static readonly Lit L23 = new Lit(N.t, N.at, N.lv);
public static Val v_22;
public static Val v2_23;
public static double TAU_24;
public static Val MIST_28;
public static double HP_29;
public static Val STEPS_30;
public static Val HANDS_31;
public static Val LAMPS_32;
public static Val CAME_33;
public static readonly Cls Hollin_34 = new Cls("Hollin");
static Arr kept125;
static Arr kept126;
static Arr kept127;
static Arr kept128;
static Arr kept129;
static Arr kept130;
static Arr kept131;
static Arr kept132;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_22 = default(Val); v2_23 = default(Val); TAU_24 = default(double); MIST_28 = default(Val); HP_29 = default(double); STEPS_30 = default(Val); HANDS_31 = default(Val); LAMPS_32 = default(Val); CAME_33 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_beasts.Init();
M_kin.Init();
M_land.Init();
M_house.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_22 = (Val)new Three.Vector3();
v2_23 = (Val)new Three.Vector3();
TAU_24 = (Math.PI * 2d);
MIST_28 = J.Add(J.Y(M_world.HOLL_123, ref S[0]), J.Get(M_world.HOLL_123, N.mist, ref S[1]));
HP_29 = 22d;
STEPS_30 = J.A(J.A("nine", (-17d), (-88d), 0d), J.A("tall", (-6.5d), (-92d), 0d), J.A("wide", 6.5d, (-92d), 0d), J.A("small", 17d, (-88d), 0d));
HANDS_31 = J.A(J.A((-24d), (-34d)), J.A((-10d), (-40d)), J.A(16d, (-44d)), J.A(30d, (-30d)), J.A((-34d), 4d), J.A((-20d), (-6d)), J.A(0d, (-12d)), J.A(20d, 0d), J.A(36d, 16d), J.A((-30d), 28d), J.A(28d, 32d), J.A((-14d), 18d), J.A(14d, 16d), J.A(4d, 62d), J.A((-22d), 66d), J.A(54d, (-24d)));
LAMPS_32 = J.A(J.A((-3d), 15d), J.A(3d, 22.5d), J.A((-2d), 29d));
CAME_33 = J.A(J.A("bram", (-4.5d), 1.5d), J.A("wren", 4.6d, 0.6d), J.A("nell", (-3.2d), 4.4d), J.A("linnet", 3.4d, 4.2d), J.A("agnes", 1.9d, 1.4d));
Hollin_34.Setup((Val)M_land.Land_6);
Hollin_34.ctor = (Fn)J.F1(Hollin_34_ctor).o;
Hollin_34.Method(N.sitHome, J.F0(Hollin_34_sitHome));
Hollin_34.Method(N.places, J.F0(Hollin_34_places));
Hollin_34.Method(N.mistShape, J.F0(Hollin_34_mistShape));
Hollin_34.Method(N.handShapes, J.F0(Hollin_34_handShapes));
Hollin_34.Method(N.thorns, J.F0(Hollin_34_thorns));
Hollin_34.Method(N.breakThorn, J.F1(Hollin_34_breakThorn));
Hollin_34.Method(N.inMist, J.F1(Hollin_34_inMist));
Hollin_34.Method(N.mist, J.F1(Hollin_34_mist));
Hollin_34.Method(N.grab, J.F1(Hollin_34_grab));
Hollin_34.Method(N.freed, J.F1(Hollin_34_freed));
Hollin_34.Method(N.stomped, J.F2(Hollin_34_stomped));
Hollin_34.Method(N.giant, J.F0(Hollin_34_giant));
Hollin_34.Method(N.hallHome, J.F0(Hollin_34_hallHome));
Hollin_34.Getter(N.boss, J.F0(Hollin_34_get_boss));
Hollin_34.Method(N.aimFor, J.F1(Hollin_34_aimFor));
Hollin_34.Method(N.ballHit, J.F1(Hollin_34_ballHit));
Hollin_34.Method(N.hitAt, J.F4(Hollin_34_hitAt));
Hollin_34.Method(N.land, J.F1(Hollin_34_land));
Hollin_34.Method(N.struck, J.F2(Hollin_34_struck));
Hollin_34.Method(N.privyShape, J.F0(Hollin_34_privyShape));
Hollin_34.Method(N.privy, J.F1(Hollin_34_privy));
Hollin_34.Method(N.steer, J.F2(Hollin_34_steer));
Hollin_34.Method(N.onBoard, J.F1(Hollin_34_onBoard));
Hollin_34.Method(N.settle, J.F2(Hollin_34_settle));
Hollin_34.Method(N.find, J.F1(Hollin_34_find));
Hollin_34.Method(N.at, J.F1(Hollin_34_at));
Hollin_34.Method(N.meet, J.F0(Hollin_34_meet));
Hollin_34.Method(N.opened, J.F0(Hollin_34_opened));
Hollin_34.Method(N.lines, J.F1(Hollin_34_lines));
Hollin_34.Method(N.board, J.F1(Hollin_34_board));
Hollin_34.Method(N.light, J.F0(Hollin_34_light));
Hollin_34.Method(N.fireAt, J.F2(Hollin_34_fireAt));
Hollin_34.Method(N.targets, J.F2(Hollin_34_targets));
Hollin_34.Method(N.cast, J.F1(Hollin_34_cast));
Hollin_34.Method(N.pound, J.F1(Hollin_34_pound));
Hollin_34.Method(N.lights, J.F0(Hollin_34_lights));
Hollin_34.Method(N.next, J.F0(Hollin_34_next));
Hollin_34.Method(N.update, J.F1(Hollin_34_update));
return default(Val);
}
public static Val Hollin_34_ctor(Val self, Val G_40) { Val S_41 = default(Val);
_ = M_land.Land_6_ctor(self, G_40, "holl", J.O(L0, 190d, 26d, J.A(J.X(J.Get(M_world.HOLL_123, N.well, ref S[2]), ref S[3]), J.Z(J.Get(M_world.HOLL_123, N.well, ref S[4]), ref S[5])), "Hollin End", J.O(L1, "Mr Tibbs, the post", "Nettie, at Number Nine", "Juniper", "Bram", "Wren", "Nell", "Linnet", "Agnes", "A muffled voice")));
S_41 = J.Get(self, N.S, ref S[6]);
_ = (J.T(out Val t1, J.Get(S_41, N.home, ref S[7])) ? t1 : (Val)J.Set(S_41, N.home, ref S[8], J.A(0d, 0d, 0d, 0d)));
_ = J.Set(self, N.breath, ref S[9], 1d);
_ = J.Set(self, N.houses, ref S[16], J.M(STEPS_30, N.map, ref S[10], J.F2((_2, p2_0, i_47) => { Val k_43 = J.At(p2_0, 0d);
Val x_44 = J.At(p2_0, 1d);
Val z_45 = J.At(p2_0, 2d);
Val ry_46 = J.At(p2_0, 3d);
Val h_48 = J.New((Val)M_house.House_26, G_40, self, k_43, at_27(x_44, z_45, 0d), ry_46);
_ = J.Set(h_48, N.i, ref S[11], i_47);
_ = J.Set(h_48, N.step, ref S[12], at_27(x_44, z_45, 0d));
_ = J.Set(h_48, N.lit, ref S[15], (J.Eq(k_43, (Val)("nine")) ? J.Get(S_41, N.lit, ref S[13]) : J.Get(S_41, N.open, ref S[14])));
return h_48;
})));
_ = J.Set(self, N.nine, ref S[18], J.At(J.Get(self, N.houses, ref S[17]), 0d));
_ = J.M(J.A(J.A((-58d), 34d), J.A(58d, 24d), J.A((-30d), 74d)), N.forEach, ref S[19], J.F2((_3, p3_0, i_51) => { Val x_49 = J.At(p3_0, 0d);
Val z_50 = J.At(p3_0, 1d);
Val h_52 = J.GetK(J.Get(self, N.houses, ref S[20]), J.Add(i_51, (Val)(1d)));
if (!J.T(J.GetK(J.Get(S_41, N.home, ref S[21]), J.Add(i_51, (Val)(1d))))) { _ = J.M(J.Get(h_52, N.pos, ref S[22]), N.copy, ref S[23], at_27(x_49, z_50, 0d));
_ = J.Set(h_52, N.wander, ref S[24], true);
_ = J.Set(h_52, N.want, ref S[26], J.Set(h_52, N.up, ref S[25], 1d));
_ = J.Set(h_52, N.yaw, ref S[27], (J.N(i_51) * 2d));
_ = J.M(J.Get(h_52, N.last, ref S[28]), N.copy, ref S[29], J.Get(h_52, N.pos, ref S[30]));
} else { _ = J.Set(h_52, N.lit, ref S[31], 1d);
}
return default(Val);
}));
if (!J.T(J.At(J.Get(S_41, N.home, ref S[32]), 0d))) { _ = J.SetK(J.Get(S_41, N.home, ref S[34]), 0d, 0d);
}
_ = J.M(self, N.places, ref S[35]);
_ = J.M(self, N.mistShape, ref S[36]);
_ = J.M(self, N.handShapes, ref S[37]);
_ = J.M(self, N.thorns, ref S[38]);
_ = J.M(self, N.giant, ref S[39]);
_ = J.M(self, N.privyShape, ref S[40]);
_ = J.M(self, N.shards, ref S[41], J.A(J.O(L2, "juniper", "Find Juniper", at_27((Val)(6d), (Val)(30d), 2d)), J.O(L3, "land", "The rent is due", J.F0((_4) => (Val)(!!J.T(J.Get(S_41, N.open, ref S[42])))), at_27((Val)(6d), (Val)((-60d)), 2d)), J.O(L3, "street", "Everybody home", J.F0((_5) => (Val)(!!J.T(J.Get(S_41, N.open, ref S[43])))), at_27((Val)(0d), (Val)((-76d)), 2d)), J.O(L3, "privy", "Occupied", J.F0((_6) => (Val)(!!J.T(J.Get(S_41, N.open, ref S[44])))), at_27((Val)(9d), (Val)((-72d)), 2d))));
_ = J.M(self, N.people, ref S[45], J.O(L4, at_27((Val)(4d), (Val)((-80d)), 0d), at_27((Val)((-12.5d)), (Val)((-82.5d)), 0d), at_27((Val)((J.Xn(J.Get(M_world.HOLL_123, N.well, ref S[46]), ref S[47]) + 0.9d)), (Val)((J.Zn(J.Get(M_world.HOLL_123, N.well, ref S[48]), ref S[49]) - 4d)), 0d)));
Val j_42 = J.Get(J.Get(self, N.a, ref S[50]), N.juniper, ref S[51]);
if (!J.T(J.Get(S_41, N.open, ref S[52]))) { _ = J.Set(j_42, N.rest, ref S[53], "Sit_Floor_Idle");
_ = J.M(j_42, N.play, ref S[54], "Sit_Floor_Idle");
_ = J.Set(j_42, N.watch, ref S[55], false);
_ = J.Set(j_42, N.yaw, ref S[56], Math.PI);
} else { _ = J.M(self, N.sitHome, ref S[57]);
}
_ = J.Set(self, N.guests, ref S[58], J.A());
return default(Val);
}
public static Val Hollin_34_sitHome(Val self) { Val j_53 = J.Get(J.Get(self, N.a, ref S[59]), N.juniper, ref S[60]);
_ = J.M(j_53, N.stand, ref S[61], at_27((Val)((-9d)), (Val)((-78d)), 0d));
_ = J.Set(J.Get(self, N.spot, ref S[65]), N.juniper, ref S[66], J.M(J.Get(j_53, N.pos, ref S[63]), N.clone, ref S[64]));
return default(Val);
}
public static Val Hollin_34_places(Val self) { Val s_54 = default(Val);
Val o_55 = default(Val);
Val R_56 = default(Val);
s_54 = J.New((Val)M_beasts.Sculpt_13);
o_55 = (Val)new Three.Color();
R_56 = rng_26(515d);
Val box_57(double x_58, double y_59, Val z_60, double sx_61, double sy_62, double sz_63, Val col_64, Val p9_7) { Val e_65 = J.Def(p9_7) ? p9_7 : J.A(0d, 0d, 0d);
return J.M(s_54, N.add, ref S[67], (Val)new Three.BoxGeometry(sx_61, sy_62, sz_63), col_64, J.A(x_58, y_59, z_60), e_65); }
_ = J.M(STEPS_30, N.forEach, ref S[68], J.F2((_10, p10_0, i_69) => { Val k_66 = J.At(p10_0, 0d);
Val x_67 = J.At(p10_0, 1d);
Val z_68 = J.At(p10_0, 2d);
Val p_70 = at_27(x_67, z_68, 0d);
Val D_71 = J.GetK(M_house.KINDS_23, k_66);
Val f_72 = J.Add(J.Get(D_71, N.d, ref S[69]), (Val)(1.1d));
{ double a_73 = 0d;
for (; (a_73 < 26d); a_73++) { { double t_74 = ((a_73 / 26d) * 4d);
double u_75 = (((t_74 % 1d) * 2d) - 1d);
Val q_76 = ((t_74 < 1d) ? J.A((u_75 * J.N(J.Get(D_71, N.w, ref S[70]))), J.Get(D_71, N.d, ref S[71])) : ((t_74 < 2d) ? J.A(J.Get(D_71, N.w, ref S[72]), ((-u_75) * J.N(J.Get(D_71, N.d, ref S[73])))) : ((t_74 < 3d) ? J.A(((-u_75) * J.N(J.Get(D_71, N.w, ref S[74]))), (-J.N(J.Get(D_71, N.d, ref S[75])))) : J.A((-J.N(J.Get(D_71, N.w, ref S[76]))), (u_75 * J.N(J.Get(D_71, N.d, ref S[77])))))));
if (((t_74 < 1d) && (Math.Abs(u_75) < 0.3d))) { continue;
}
_ = J.M(s_54, N.add, ref S[78], M_beasts.egg_8(0.38d, 0.24d, 0.34d, Val.Null, 8d, 2.6d), J.M(J.M(J.M(o_55, N.set, ref S[79], 9079442d), N.multiplyScalar, ref S[80], (0.8d + (J.N(J.C(R_56)) * 0.4d))), N.clone, ref S[81]), J.A(J.Add(J.X(p_70, ref S[82]), J.At(q_76, 0d)), (J.Yn(p_70, ref S[83]) + 0.06d), J.Add(J.Z(p_70, ref S[84]), J.At(q_76, 1d))), J.A(0d, (J.N(J.C(R_56)) * 3d), 0d));
} } }
_ = box_57(J.Xn(p_70, ref S[85]), (J.Yn(p_70, ref S[86]) + 0.14d), J.Add(J.Z(p_70, ref S[87]), f_72), 1.9d, 0.34d, 1d, (Val)(11051156d), default(Val));
_ = box_57(J.Xn(p_70, ref S[88]), (J.Yn(p_70, ref S[89]) + 0.02d), J.Add(J.Add(J.Z(p_70, ref S[90]), f_72), (Val)(0.8d)), 2.5d, 0.28d, 0.9d, (Val)(9998474d), default(Val));
_ = box_57(J.Xn(p_70, ref S[91]), (J.Yn(p_70, ref S[92]) + 0.34d), J.Add(J.Z(p_70, ref S[93]), f_72), 1.3d, 0.05d, 0.6d, J.Get(D_71, N.door, ref S[94]), default(Val));
if (J.Eq(i_69, (Val)(0d))) { { Arr t4 = (kept125 ??= J.It(J.A((-1d), 1d))); for (int it4 = 0; it4 < t4.n; it4++) { Val e_77 = t4.a[it4];
{ _ = J.M(s_54, N.add, ref S[95], (Val)new Three.CylinderGeometry(0.26d, 0.2d, 0.4d, 12d), 12084282d, J.A((J.Xn(p_70, ref S[96]) + (J.N(e_77) * 1.3d)), (J.Yn(p_70, ref S[97]) + 0.4d), J.Add(J.Z(p_70, ref S[98]), f_72)));
_ = J.M(s_54, N.add, ref S[99], M_beasts.egg_8(0.3d, 0.3d, 0.3d, Val.Null, 10d, default(Val)), 5933642d, J.A((J.Xn(p_70, ref S[100]) + (J.N(e_77) * 1.3d)), (J.Yn(p_70, ref S[101]) + 0.8d), J.Add(J.Z(p_70, ref S[102]), f_72)));
} } }
}
if (J.Eq(i_69, (Val)(1d))) { { double n_78 = 0d;
for (; (n_78 < 9d); n_78++) { { _ = box_57((J.Xn(p_70, ref S[103]) + 1.7d), ((J.Yn(p_70, ref S[104]) + 0.14d) + (n_78 * 0.14d)), J.Add(J.Z(p_70, ref S[105]), f_72), (0.5d + ((n_78 % 3d) * 0.05d)), 0.13d, 0.36d, J.At(J.A(12077642d, 4881072d, 14198842d, 5933658d), (n_78 % 4d)), J.A(0d, (n_78 * 0.4d), 0d));
} } }
}
if (J.Eq(i_69, (Val)(2d))) { { double n_79 = 0d;
for (; (n_79 < 7d); n_79++) { { _ = J.M(s_54, N.add, ref S[106], (Val)new Three.CylinderGeometry(0.09d, 0.11d, 0.42d, 10d), 15790316d, J.A(((J.Xn(p_70, ref S[107]) - 1.9d) + ((n_79 % 4d) * 0.27d)), (J.Yn(p_70, ref S[108]) + 0.3d), ((J.N(J.Add(J.Z(p_70, ref S[109]), f_72)) - 0.2d) + ((double)(J.I(n_79) >> (J.I(2d) & 31)) * 0.28d))));
} } }
}
if (J.Eq(i_69, (Val)(3d))) { _ = J.M(s_54, N.add, ref S[110], M_beasts.tube_10(J.A(J.A((J.Xn(p_70, ref S[111]) + 1.4d), (J.Yn(p_70, ref S[112]) + 0.1d), J.Add(J.Z(p_70, ref S[113]), f_72)), J.A((J.Xn(p_70, ref S[114]) + 1.4d), (J.Yn(p_70, ref S[115]) + 1.1d), J.Add(J.Z(p_70, ref S[116]), f_72)), J.A((J.Xn(p_70, ref S[117]) + 1.65d), (J.Yn(p_70, ref S[118]) + 1.25d), J.Add(J.Z(p_70, ref S[119]), f_72))), J.A(0.05d, 0.05d, 0.05d), 7d, 8d, default(Val)), 14198842d);
_ = J.M(s_54, N.add, ref S[120], M_beasts.egg_8(0.32d, 0.12d, 0.5d, Val.Null, 12d, default(Val)), 4876976d, J.A((J.Xn(p_70, ref S[121]) - 1.4d), (J.Yn(p_70, ref S[122]) + 0.16d), J.Add(J.Z(p_70, ref S[123]), f_72)));
}
return default(Val);
}));
{ Val p_80 = at_27((Val)(9d), (Val)((-78d)), 0d);
_ = box_57(J.Xn(p_80, ref S[124]), (J.Yn(p_80, ref S[125]) + 0.9d), J.Z(p_80, ref S[126]), 0.16d, 2d, 0.16d, (Val)(5913638d), default(Val));
_ = box_57(J.Xn(p_80, ref S[127]), (J.Yn(p_80, ref S[128]) + 1.7d), (Val)((J.Zn(p_80, ref S[129]) + 0.02d)), 1.9d, 0.8d, 0.12d, (Val)(9070660d), J.A(0d, 0d, 0.08d));
}
_ = J.Set(self, N.wellAt, ref S[134], at_27(J.X(J.Get(M_world.HOLL_123, N.well, ref S[130]), ref S[131]), J.Z(J.Get(M_world.HOLL_123, N.well, ref S[132]), ref S[133]), 0d));
{ Val p_81 = J.Get(self, N.wellAt, ref S[135]);
{ double r_82 = 0d;
for (; (r_82 < 4d); r_82++) { { { double i_83 = 0d;
for (; (i_83 < 14d); i_83++) { { double a_84 = (((i_83 + (r_82 * 0.5d)) / 14d) * TAU_24);
_ = J.M(s_54, N.add, ref S[136], M_beasts.egg_8(0.42d, 0.24d, 0.32d, Val.Null, 8d, 2.6d), J.M(J.M(J.M(o_55, N.set, ref S[137], 10131616d), N.multiplyScalar, ref S[138], (0.75d + (J.N(J.C(R_56)) * 0.4d))), N.clone, ref S[139]), J.A((J.Xn(p_81, ref S[140]) + (Lib.Cos(a_84) * 1.7d)), ((J.Yn(p_81, ref S[141]) + 0.15d) + (r_82 * 0.36d)), (J.Zn(p_81, ref S[142]) + (Lib.Sin(a_84) * 1.7d))), J.A(0d, ((-a_84) + 1.57d), 0d));
} } }
} } }
{ Arr t5 = (kept126 ??= J.It(J.A((-1d), 1d))); for (int it5 = 0; it5 < t5.n; it5++) { Val e_85 = t5.a[it5];
{ _ = box_57((J.Xn(p_81, ref S[143]) + (J.N(e_85) * 1.75d)), (J.Yn(p_81, ref S[144]) + 2d), J.Z(p_81, ref S[145]), 0.22d, 3.2d, 0.22d, (Val)(5913638d), default(Val));
} } }
{ Arr t6 = (kept127 ??= J.It(J.A((-1d), 1d))); for (int it6 = 0; it6 < t6.n; it6++) { Val e_86 = t6.a[it6];
{ _ = box_57(J.Xn(p_81, ref S[146]), (J.Yn(p_81, ref S[147]) + 3.75d), (Val)((J.Zn(p_81, ref S[148]) + (J.N(e_86) * 0.6d))), 4.6d, 0.12d, 1.5d, (Val)(8014394d), J.A((J.N(e_86) * 0.6d), 0d, 0d));
} } }
_ = J.M(s_54, N.add, ref S[149], M_beasts.tube_10(J.A(J.A((J.Xn(p_81, ref S[150]) - 1.7d), (J.Yn(p_81, ref S[151]) + 2.7d), J.Z(p_81, ref S[152])), J.A((J.Xn(p_81, ref S[153]) + 1.7d), (J.Yn(p_81, ref S[154]) + 2.7d), J.Z(p_81, ref S[155]))), J.A(0.13d, 0.13d), 9d, 2d, default(Val)), 8016948d);
_ = J.M(M_world.colliders_153, N.push, ref S[156], J.O(L5, J.X(p_81, ref S[157]), J.Z(p_81, ref S[158]), 2d, (J.Yn(p_81, ref S[159]) + 1.6d)));
}
_ = J.Set(self, N.lamps, ref S[197], J.M(LAMPS_32, N.map, ref S[160], J.F1((_11, p11_0) => { Val x_87 = J.At(p11_0, 0d);
Val z_88 = J.At(p11_0, 1d);
Val p_89 = at_27(x_87, z_88, 0d);
_ = J.M(s_54, N.add, ref S[161], M_beasts.tube_10(J.A(J.A(J.X(p_89, ref S[162]), (J.Yn(p_89, ref S[163]) - 0.3d), J.Z(p_89, ref S[164])), J.A(J.X(p_89, ref S[165]), (J.Yn(p_89, ref S[166]) + 2.6d), J.Z(p_89, ref S[167])), J.A((J.Xn(p_89, ref S[168]) + 0.2d), (J.Yn(p_89, ref S[169]) + 3d), J.Z(p_89, ref S[170]))), J.A(0.12d, 0.09d, 0.07d), 8d, 6d, default(Val)), 3816008d);
_ = J.M(s_54, N.add, ref S[171], (Val)new Three.CylinderGeometry(0.34d, 0.24d, 0.12d, 8d), 3816008d, J.A((J.Xn(p_89, ref S[172]) + 0.2d), (J.Yn(p_89, ref S[173]) + 3.05d), J.Z(p_89, ref S[174])));
_ = J.M(s_54, N.add, ref S[175], (Val)new Three.ConeGeometry(0.42d, 0.34d, 8d), 3816008d, J.A((J.Xn(p_89, ref S[176]) + 0.2d), (J.Yn(p_89, ref S[177]) + 3.8d), J.Z(p_89, ref S[178])));
Val l_90 = J.M(self, N.lamp, ref S[179], J.M(J.M(p_89, N.clone, ref S[180]), N.add, ref S[181], (Val)new Three.Vector3(0.2d, 3.3d, 0d)), 9d, !!J.T(J.Get(J.Get(self, N.S, ref S[182]), N.open, ref S[183])));
_ = J.Set(l_90, N.@base, ref S[184], p_89);
Val m_91 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.26d, 0.2d, 0.5d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L6, 2763318d)));
_ = J.M(J.Get(m_91, N.position, ref S[185]), N.copy, ref S[186], J.Get(l_90, N.pos, ref S[187]));
_ = J.Set(l_90, N.m, ref S[188], m_91);
_ = J.Set(l_90, N.g, ref S[189], M_fx.glowSprite_24((Val)(16760944d), 0.01d, 0.8d));
_ = J.M(J.Get(J.Get(l_90, N.g, ref S[190]), N.position, ref S[191]), N.copy, ref S[192], J.Get(l_90, N.pos, ref S[193]));
_ = J.M(J.Get(self, N.props, ref S[194]), N.add, ref S[195], m_91, J.Get(l_90, N.g, ref S[196]));
return l_90;
})));
{ Val p_92 = at_27((Val)((-44d)), (Val)((-18d)), 0d);
_ = J.M(s_54, N.add, ref S[198], (Val)new Three.CylinderGeometry(0.3d, 0.34d, 0.1d, 12d), 12094010d, J.A(J.X(p_92, ref S[199]), (J.Yn(p_92, ref S[200]) + 0.1d), J.Z(p_92, ref S[201])));
{ double i_93 = 0d;
for (; (i_93 < 6d); i_93++) { { double a_94 = ((i_93 / 6d) * TAU_24);
_ = J.M(s_54, N.add, ref S[202], M_beasts.tube_10(J.A(J.A((J.Xn(p_92, ref S[203]) + (Lib.Cos(a_94) * 0.26d)), (J.Yn(p_92, ref S[204]) + 0.1d), (J.Zn(p_92, ref S[205]) + (Lib.Sin(a_94) * 0.26d))), J.A((J.Xn(p_92, ref S[206]) + (Lib.Cos(a_94) * 0.26d)), (J.Yn(p_92, ref S[207]) + 0.8d), (J.Zn(p_92, ref S[208]) + (Lib.Sin(a_94) * 0.26d)))), J.A(0.025d, 0.025d), 5d, 2d, default(Val)), 12094010d);
} } }
_ = J.M(s_54, N.add, ref S[209], (Val)new Three.ConeGeometry(0.36d, 0.3d, 12d), 12094010d, J.A(J.X(p_92, ref S[210]), (J.Yn(p_92, ref S[211]) + 0.95d), J.Z(p_92, ref S[212])));
}
{ Val p_95 = at_27((Val)(38d), (Val)((-10d)), 0d);
_ = J.M(s_54, N.add, ref S[213], M_beasts.tube_10(J.A(J.A(J.X(p_95, ref S[214]), (J.Yn(p_95, ref S[215]) - 0.2d), J.Z(p_95, ref S[216])), J.A((J.Xn(p_95, ref S[217]) + 0.3d), (J.Yn(p_95, ref S[218]) + 1.6d), J.Z(p_95, ref S[219])), J.A((J.Xn(p_95, ref S[220]) + 0.9d), (J.Yn(p_95, ref S[221]) + 2.2d), (J.Zn(p_95, ref S[222]) + 0.2d))), J.A(0.16d, 0.1d, 0.04d), 8d, 8d, default(Val)), 4864564d);
_ = J.M(s_54, N.add, ref S[223], M_beasts.tube_10(J.A(J.A((J.Xn(p_95, ref S[224]) + 0.5d), (J.Yn(p_95, ref S[225]) + 1.9d), J.Z(p_95, ref S[226])), J.A((J.Xn(p_95, ref S[227]) + 0.7d), (J.Yn(p_95, ref S[228]) + 1.3d), (J.Zn(p_95, ref S[229]) + 0.2d)), J.A((J.Xn(p_95, ref S[230]) + 0.4d), (J.Yn(p_95, ref S[231]) + 0.8d), (J.Zn(p_95, ref S[232]) + 0.3d))), J.A(0.13d, 0.15d, 0.1d), 8d, 8d, default(Val)), 13129274d);
}
_ = J.Set(self, N.camp, ref S[238], J.M(self, N.lamp, ref S[233], at_27((Val)((J.Xn(J.Get(M_world.HOLL_123, N.well, ref S[234]), ref S[235]) + 1d)), (Val)((J.Zn(J.Get(M_world.HOLL_123, N.well, ref S[236]), ref S[237]) - 7d)), 1.5d), 17d, false));
_ = J.Set(self, N.solid, ref S[242], J.M(s_54, N.mesh, ref S[239], J.Get(self, N.clay, ref S[240]), J.Get(self, N.props, ref S[241])));
return default(Val);
}
public static Val Hollin_34_mistShape(Val self) { Val c_96 = default(Val);
Val g_100 = default(Val);
c_96 = J.M(Lib.g_document, N.createElement, ref S[243], "canvas");
_ = J.Set(c_96, N.width, ref S[245], J.Set(c_96, N.height, ref S[244], 128d));
Val x_97 = J.M(c_96, N.getContext, ref S[246], "2d");
Val im_98 = J.M(x_97, N.createImageData, ref S[247], 128d, 128d);
double n_99(double u_102, double w_103, double k_104) => (Lib.Sin(((u_102 * k_104) + (Lib.Sin((w_103 * k_104)) * 1.3d))) * Lib.Sin(((w_103 * k_104) + (Lib.Sin(((u_102 * k_104) * 2d)) * 0.9d))));
{ double j_105 = 0d;
for (; (j_105 < 128d); j_105++) { { { double i_106 = 0d;
for (; (i_106 < 128d); i_106++) { { double u_107 = ((i_106 / 128d) * TAU_24);
double w_108 = ((j_105 / 128d) * TAU_24);
double q_109 = (((0.62d + (0.2d * n_99(u_107, w_108, 1d))) + (0.13d * n_99((u_107 + 2d), (w_108 + 1d), 2d))) + (0.08d * n_99(u_107, (w_108 + 3d), 5d)));
double k_110 = (((j_105 * 128d) + i_106) * 4d);
_ = J.SetK(J.Get(im_98, N.data, ref S[253]), k_110, J.SetK(J.Get(im_98, N.data, ref S[252]), (k_110 + 1d), J.SetK(J.Get(im_98, N.data, ref S[251]), (k_110 + 2d), (150d + (q_109 * 105d)))));
_ = J.SetK(J.Get(im_98, N.data, ref S[255]), (k_110 + 3d), Lib.Max(0d, Lib.Min(255d, (q_109 * 255d))));
} } }
} } }
_ = J.M(x_97, N.putImageData, ref S[256], im_98, 0d, 0d);
g_100 = J.M((Val)new Three.CircleGeometry(89d, 48d), N.rotateX, ref S[257], ((-Math.PI) / 2d));
_ = J.Set(self, N.ml, ref S[273], J.M(J.A(0d, 1d), N.map, ref S[258], J.F1((_14, i_111) => { Val t_112 = (Val)new Three.CanvasTexture(c_96);
_ = J.Set(t_112, N.wrapS, ref S[260], J.Set(t_112, N.wrapT, ref S[259], Three.RepeatWrapping));
_ = J.M(J.Get(t_112, N.repeat, ref S[261]), N.set, ref S[262], (5d - J.N(i_111)), (5d - J.N(i_111)));
Val m_113 = (Val)new Three.Mesh(g_100, (Val)new Three.MeshBasicMaterial(J.O(L7, t_112, (J.T(i_111) ? 6974108d : 4079208d), true, 0.85d, false, Three.DoubleSide, true)));
_ = J.M(J.Get(m_113, N.position, ref S[263]), N.set, ref S[264], J.X(M_world.HOLL_123, ref S[265]), ((J.N(MIST_28) - 1.1d) + (J.N(i_111) * 1.1d)), J.Z(M_world.HOLL_123, ref S[266]));
_ = J.Set(m_113, N.renderOrder, ref S[267], J.Add((Val)(3d), i_111));
_ = J.Set(J.Get(m_113, N.userData, ref S[269]), N.crisp, ref S[270], true);
_ = J.M(J.Get(self, N.props, ref S[271]), N.add, ref S[272], m_113);
return m_113;
})));
_ = J.Set(self, N.mk, ref S[276], (J.T(J.Get(J.Get(self, N.S, ref S[274]), N.open, ref S[275])) ? 0d : 1d));
Val e_101 = J.Set(self, N.dark, ref S[278], J.M(Lib.g_document, N.createElement, ref S[277], "div"));
_ = J.Set(J.Get(e_101, N.style, ref S[280]), N.cssText, ref S[281], "position:fixed;inset:0;pointer-events:none;opacity:0;background:radial-gradient(ellipse at center,rgba(10,8,30,0) 18%,rgba(10,8,30,.92) 78%);z-index:2");
_ = J.M(J.Get(Lib.g_document, N.body, ref S[282]), N.appendChild, ref S[283], e_101);
return default(Val);
}
public static Val Hollin_34_handShapes(Val self) { Val m_114 = default(Val);
Val geo_116 = default(Val);
m_114 = M_entities.gloomMat_58(default(Val));
Val s_115 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(s_115, N.add, ref S[284], M_beasts.tube_10(J.A(J.A(0d, (-5d), 0d), J.A(0.2d, (-2d), 0d), J.A(0d, 0d, 0d)), J.A(0.55d, 0.45d, 0.6d), 10d, 10d, default(Val)), 16777215d);
_ = J.M(s_115, N.add, ref S[285], M_beasts.egg_8(0.95d, 0.9d, 0.5d, Val.Null, 16d, default(Val)), 16777215d, J.A(0d, 0.6d, 0d));
{ double i_117 = 0d;
for (; (i_117 < 4d); i_117++) { { double x_118 = ((i_117 - 1.5d) * 0.5d);
_ = J.M(s_115, N.add, ref S[286], M_beasts.tube_10(J.A(J.A(x_118, 1d, 0d), J.A((x_118 * 1.4d), 2d, 0.15d), J.A((x_118 * 1.5d), 2.7d, 0.75d), J.A((x_118 * 1.3d), 2.8d, 1.35d)), J.A(0.25d, 0.22d, 0.17d, 0.05d), 8d, 10d, default(Val)), 16777215d);
} } }
_ = J.M(s_115, N.add, ref S[287], M_beasts.tube_10(J.A(J.A(0.8d, 0.4d, 0d), J.A(1.5d, 0.9d, 0.4d), J.A(1.5d, 1.5d, 0.95d)), J.A(0.27d, 0.2d, 0.05d), 8d, 8d, default(Val)), 16777215d);
geo_116 = J.M(s_115, N.geo, ref S[288]);
_ = J.Set(self, N.hands, ref S[298], J.M(HANDS_31, N.map, ref S[289], J.F2((_16, p16_0, i_121) => { Val x_119 = J.At(p16_0, 0d);
Val z_120 = J.At(p16_0, 1d);
Val o_122 = (Val)new Three.Mesh(geo_116, m_114);
_ = J.M(J.Get(o_122, N.scale, ref S[290]), N.setScalar, ref S[291], 1.5d);
_ = J.Set(o_122, N.visible, ref S[292], false);
_ = J.Set(J.Get(o_122, N.userData, ref S[294]), N.crisp, ref S[295], true);
_ = J.M(J.Get(self, N.props, ref S[296]), N.add, ref S[297], o_122);
return J.O(L8, o_122, at_27(x_119, z_120, 0d), at_27(x_119, z_120, 0d), 0d, i_121, 0d, Val.Null);
})));
return default(Val);
}
public static Val Hollin_34_thorns(Val self) { Val s_123 = J.New((Val)M_beasts.Sculpt_13);
Val R_124 = rng_26(88d);
{ double i_126 = 0d;
for (; (i_126 < 5d); i_126++) { { double a_127 = (((i_126 / 5d) * TAU_24) + 0.3d);
_ = J.M(s_123, N.add, ref S[299], M_beasts.tube_10(J.A(J.A((Lib.Cos(a_127) * 0.5d), (-0.4d), (Lib.Sin(a_127) * 0.5d)), J.A((Lib.Cos((a_127 + 1d)) * 1.5d), 1.8d, (Lib.Sin((a_127 + 1d)) * 1.5d)), J.A((Lib.Cos((a_127 + 2.2d)) * 0.9d), 3.4d, (Lib.Sin((a_127 + 2.2d)) * 0.9d)), J.A((Lib.Cos((a_127 + 3d)) * 1.7d), J.Add((Val)(4.6d), J.C(R_124)), (Lib.Sin((a_127 + 3d)) * 1.7d))), J.A(0.34d, 0.27d, 0.18d, 0.03d), 8d, 14d, default(Val)), 3812410d);
{ double k_128 = 0d;
for (; (k_128 < 9d); k_128++) { { _ = J.M(s_123, N.add, ref S[300], (Val)new Three.ConeGeometry(0.1d, 0.55d, 5d), 6965850d, J.A((Lib.Cos((a_127 + (k_128 * 0.33d))) * (0.8d + ((k_128 % 4d) * 0.24d))), (0.6d + (k_128 * 0.45d)), (Lib.Sin((a_127 + (k_128 * 0.33d))) * (0.8d + ((k_128 % 4d) * 0.24d)))), J.A((J.N(J.C(R_124)) * 3d), (J.N(J.C(R_124)) * 3d), (J.N(J.C(R_124)) * 3d)));
} } }
} } }
Val geo_125 = J.M(s_123, N.geo, ref S[301]);
_ = J.Set(self, N.th, ref S[302], J.A());
{ double i_129 = 0d;
for (; (i_129 < 26d); i_129++) { { double a_130 = ((i_129 / 26d) * TAU_24);
Val p_131 = at_27((Val)((J.Xn(J.Get(M_world.HOLL_123, N.well, ref S[303]), ref S[304]) + (Lib.Cos(a_130) * 26d))), (Val)((J.Zn(J.Get(M_world.HOLL_123, N.well, ref S[305]), ref S[306]) + (Lib.Sin(a_130) * 26d))), 0d);
Val m_132 = (Val)new Three.Mesh(geo_125, J.Get(self, N.clay, ref S[307]));
_ = J.Set(m_132, N.castShadow, ref S[308], true);
_ = J.Set(J.Get(m_132, N.userData, ref S[310]), N.crisp, ref S[311], true);
_ = J.M(J.Get(m_132, N.position, ref S[312]), N.copy, ref S[313], p_131);
_ = J.Set(J.Get(m_132, N.rotation, ref S[315]), N.y, ref S[316], (i_129 * 2.1d));
_ = J.M(J.Get(m_132, N.scale, ref S[317]), N.setScalar, ref S[318], 1.15d);
_ = J.Set(m_132, N.visible, ref S[321], !J.T(J.Get(J.Get(self, N.S, ref S[319]), N.open, ref S[320])));
_ = J.M(J.Get(self, N.props, ref S[322]), N.add, ref S[323], m_132);
Val c_133 = J.O(L9, J.X(p_131, ref S[324]), J.Z(p_131, ref S[325]), 2.7d, (J.Yn(p_131, ref S[326]) + 1.5d), (J.Yn(p_131, ref S[327]) - 2d));
if (!J.T(J.Get(J.Get(self, N.S, ref S[328]), N.open, ref S[329]))) { _ = J.M(M_world.colliders_153, N.push, ref S[330], c_133);
}
_ = J.M(J.Get(self, N.th, ref S[331]), N.push, ref S[332], J.O(L10, m_132, p_131, c_133, !J.T(J.Get(J.Get(self, N.S, ref S[333]), N.open, ref S[334]))));
} } }
return default(Val);
}
public static Val Hollin_34_breakThorn(Val self, Val q_134) { if (!J.T(J.Get(q_134, N.on, ref S[335]))) { return default(Val);
}
_ = J.Set(q_134, N.on, ref S[336], false);
_ = J.Set(J.Get(q_134, N.m, ref S[338]), N.visible, ref S[339], false);
double i_135 = J.N(J.M(M_world.colliders_153, N.indexOf, ref S[340], J.Get(q_134, N.c, ref S[341])));
if ((i_135 >= 0d)) { _ = J.M(M_world.colliders_153, N.splice, ref S[342], i_135, 1d);
}
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_audio.sfx_20((Val)("hit"), 1d);
_ = M_fx.burst_22(J.M(J.M(v_22, N.copy, ref S[343], J.Get(q_134, N.p, ref S[344])), N.setY, ref S[345], (J.Yn(J.Get(q_134, N.p, ref S[346]), ref S[347]) + 2d)), J.O(L11, 34d, 6965850d, 9d, 0.7d, 0.5d, 4d));
return default(Val);
}
public static Val Hollin_34_inMist(Val self, Val p_136) { return (Val)((((J.Gn(self, N.mk, ref S[349]) > 0.5d) && (J.Yn(p_136, ref S[351]) < (J.N(MIST_28) - 0.6d))) && (Lib.Hypot((J.Xn(p_136, ref S[356]) - J.Xn(M_world.HOLL_123, ref S[357])), (J.Zn(p_136, ref S[358]) - J.Zn(M_world.HOLL_123, ref S[359]))) < 88d)));
}
public static Val Hollin_34_mist(Val self, Val dt_137) { Val pl_139 = default(Val);
Val G_138 = J.Get(self, N.G, ref S[360]);
pl_139 = J.Get(G_138, N.player, ref S[361]);
_ = J.Set(self, N.mk, ref S[367], (J.Gn(self, N.mk, ref S[362]) + (((J.T(J.Get(J.Get(self, N.S, ref S[363]), N.open, ref S[364])) ? 0d : (J.T(J.Get(self, N.met, ref S[365])) ? 0.12d : 1d)) - J.Gn(self, N.mk, ref S[366])) * Lib.Min(1d, (J.N(dt_137) * 0.7d)))));
_ = J.M(J.Get(self, N.ml, ref S[368]), N.forEach, ref S[369], J.F2((_21, m_142, i_143) => { _ = J.Set(m_142, N.visible, ref S[372], (J.Gn(self, N.mk, ref S[371]) > 0.02d));
_ = J.Set(J.Get(m_142, N.material, ref S[375]), N.opacity, ref S[376], (0.88d * J.Gn(self, N.mk, ref S[374])));
_ = J.M(J.Get(J.Get(J.Get(m_142, N.material, ref S[377]), N.map, ref S[378]), N.offset, ref S[379]), N.set, ref S[380], ((J.N(J.Get(self, N.t, ref S[381])) * 0.006d) * (J.T(i_143) ? 1d : (-1.4d))), ((J.N(J.Get(self, N.t, ref S[382])) * 0.004d) * (J.T(i_143) ? (-1d) : 0.6d)));
_ = J.Set(J.Get(m_142, N.position, ref S[386]), N.y, ref S[387], ((((J.N(MIST_28) - 1.1d) + (J.N(i_143) * 1.1d)) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[384])) * 0.5d)), i_143))) * 0.12d)) - ((1d - J.Gn(self, N.mk, ref S[385])) * 3d)));
return default(Val);
}));
Val walk_140 = (J.T(out Val t20, (Val)((!J.T(J.Get(J.Get(self, N.nine, ref S[388]), N.on, ref S[389])) && !J.T(J.Get(G_138, N.hang, ref S[390]))))) ? J.M(self, N.inMist, ref S[391], J.Get(pl_139, N.pos, ref S[392])) : t20);
Val warm_141 = (J.T(out Val t22, J.M(J.Get(self, N.lamps, ref S[393]), N.some, ref S[394], J.F1((_22, l_144) => (J.T(out Val t23, J.Get(l_144, N.lit, ref S[395])) ? (Val)((Lib.Hypot((J.Xn(J.Get(l_144, N.@base, ref S[404]), ref S[405]) - J.Xn(J.Get(pl_139, N.pos, ref S[406]), ref S[407])), (J.Zn(J.Get(l_144, N.@base, ref S[408]), ref S[409]) - J.Zn(J.Get(pl_139, N.pos, ref S[410]), ref S[411]))) < 5.5d)) : t23)))) ? t22 : J.Get(self, N.met, ref S[412]));
if (((J.T(walk_140) && !J.T(warm_141)) && !J.T(J.Get(G_138, N.peace, ref S[413])))) { _ = J.Set(self, N.breath, ref S[415], (J.Gn(self, N.breath, ref S[414]) - (J.N(dt_137) / 6.5d)));
} else { _ = J.Set(self, N.breath, ref S[417], (J.Gn(self, N.breath, ref S[416]) + (J.N(dt_137) / (J.T(warm_141) ? 0.9d : 2d))));
}
_ = J.Set(self, N.breath, ref S[419], Lib.Max(0d, Lib.Min(1d, J.Gn(self, N.breath, ref S[418]))));
if ((((!J.T(J.M(self, N.inMist, ref S[420], J.Get(pl_139, N.pos, ref S[421]))) && J.T(J.Get(pl_139, N.grounded, ref S[422]))) && !J.T(J.Get(G_138, N.hang, ref S[423]))) && J.Eq(J.Get(G_138, N.level, ref S[424]), (Val)("holl")))) { _ = J.M((J.T(out Val t24, J.Get(self, N.dry, ref S[425])) ? t24 : (Val)J.Set(self, N.dry, ref S[426], (Val)new Three.Vector3())), N.copy, ref S[427], J.Get(pl_139, N.pos, ref S[428]));
}
if ((J.T(walk_140) && J.T(warm_141))) { _ = J.M((J.T(out Val t25, J.Get(self, N.dry, ref S[429])) ? t25 : (Val)J.Set(self, N.dry, ref S[430], (Val)new Three.Vector3())), N.copy, ref S[431], J.Get(pl_139, N.pos, ref S[432]));
}
_ = J.Set(J.Get(J.Get(self, N.dark, ref S[439]), N.style, ref S[440]), N.opacity, ref S[441], (J.Eq(J.Get(G_138, N.level, ref S[435]), (Val)("holl")) ? J.M((Val)(Lib.Max(((J.T(walk_140) && !J.T(J.Get(self, N.met, ref S[436]))) ? 0.45d : 0d), ((1d - J.Gn(self, N.breath, ref S[437])) * 1.02d))), N.toFixed, ref S[438], 3d) : (Val)(0d)));
if (((J.T(walk_140) && (J.Gn(self, N.breath, ref S[443]) < 0.4d)) && (Math.Floor((J.N(J.Get(self, N.t, ref S[444])) * 3d)) != Math.Floor(((J.N(J.Get(self, N.t, ref S[445])) - J.N(dt_137)) * 3d))))) { _ = M_audio.sfx_20((Val)("land"), 1d);
_ = M_input.rumble_8(0.3d, 0.1d, 60d);
}
if (((J.Gn(self, N.breath, ref S[447]) <= 0d) && J.T(walk_140))) { _ = J.Set(self, N.breath, ref S[448], 1d);
_ = J.Set(pl_139, N.iframes, ref S[449], 0d);
_ = J.M(pl_139, N.hurt, ref S[450], J.M(v_22, N.copy, ref S[451], J.Get(pl_139, N.pos, ref S[452])), G_138);
if ((J.Gn(pl_139, N.hp, ref S[454]) > 0d)) { _ = J.M(pl_139, N.teleport, ref S[455], J.M(J.M((J.T(out Val t27, J.Get(self, N.dry, ref S[456])) ? t27 : at_27((Val)(0d), (Val)((-70d)), 0d)), N.clone, ref S[457]), N.add, ref S[458], (Val)new Three.Vector3(0d, 0.4d, 0d)));
_ = M_fx.burst_22(J.Get(pl_139, N.pos, ref S[459]), J.O(L12, 40d, 16767120d, 5d, 0.8d, 0.5d));
}
}
return default(Val);
}
public static Val Hollin_34_grab(Val self, Val dt_145) { Val G_146 = J.Get(self, N.G, ref S[460]);
Val pl_147 = J.Get(G_146, N.player, ref S[461]);
Val rides_148 = J.M(J.Get(self, N.houses, ref S[462]), N.find, ref S[463], J.F1((_24, h_152) => J.Get(h_152, N.on, ref S[464])));
Val q_149 = (J.T(rides_148) ? J.Get(rides_148, N.pos, ref S[465]) : J.Get(pl_147, N.pos, ref S[466]));
bool act_150 = (((J.Gn(self, N.mk, ref S[468]) > 0.5d) && !J.T(J.Get(self, N.met, ref S[469]))) && !J.T(J.Get(G_146, N.peace, ref S[470])));
double nw_151 = Lib.Hypot((J.Xn(q_149, ref S[471]) - J.Xn(J.Get(self, N.wellAt, ref S[472]), ref S[473])), (J.Zn(q_149, ref S[474]) - J.Zn(J.Get(self, N.wellAt, ref S[475]), ref S[476])));
{ Arr t28 = J.It(J.Get(self, N.hands, ref S[477])); for (int it28 = 0; it28 < t28.n; it28++) { Val h_153 = t28.a[it28];
{ _ = J.Set(h_153, N.t, ref S[479], J.Add(J.Get(h_153, N.t, ref S[478]), dt_145));
_ = J.Set(h_153, N.cd, ref S[481], Lib.Max(0d, (J.N(J.Get(h_153, N.cd, ref S[480])) - J.N(dt_145))));
double d_154 = Lib.Hypot((J.Xn(J.Get(h_153, N.p, ref S[482]), ref S[483]) - J.Xn(q_149, ref S[484])), (J.Zn(J.Get(h_153, N.p, ref S[485]), ref S[486]) - J.Zn(q_149, ref S[487])));
Val low_155 = (J.T(rides_148) ? (Val)(!J.T(J.Get(rides_148, N.air, ref S[488]))) : J.M(self, N.inMist, ref S[489], J.Get(pl_147, N.pos, ref S[490])));
if (J.T(J.Get(h_153, N.on, ref S[491]))) { Val r_157 = J.Get(h_153, N.on, ref S[492]);
_ = J.Set(J.Get(h_153, N.p, ref S[497]), N.x, ref S[498], (J.Xn(J.Get(r_157, N.pos, ref S[494]), ref S[495]) + (Lib.Cos(J.Gn(h_153, N.ang, ref S[496])) * 3d)));
_ = J.Set(J.Get(h_153, N.p, ref S[503]), N.z, ref S[504], (J.Zn(J.Get(r_157, N.pos, ref S[500]), ref S[501]) + (Lib.Sin(J.Gn(h_153, N.ang, ref S[502])) * 3d)));
if ((!J.T(J.Get(r_157, N.on, ref S[505])) || !J.T(J.Get(r_157, N.held, ref S[506])))) { _ = J.Set(h_153, N.on, ref S[507], Val.Null);
_ = J.Set(h_153, N.cd, ref S[508], 7d);
}
} else if ((((((act_150 && !J.T(J.Get(h_153, N.cd, ref S[509]))) && J.T(low_155)) && (d_154 < (J.T(rides_148) ? 5d : 3.2d))) && (!J.T(rides_148) || (J.N(J.Get(rides_148, N.held, ref S[511])) < 2d))) && (J.N(J.Get(h_153, N.k, ref S[513])) > 0.7d))) { if (J.T(rides_148)) { _ = J.Set(h_153, N.on, ref S[514], rides_148);
_ = J.Set(h_153, N.ang, ref S[523], Lib.Atan2((J.Zn(J.Get(h_153, N.p, ref S[515]), ref S[516]) - J.Zn(J.Get(rides_148, N.pos, ref S[517]), ref S[518])), (J.Xn(J.Get(h_153, N.p, ref S[519]), ref S[520]) - J.Xn(J.Get(rides_148, N.pos, ref S[521]), ref S[522]))));
_ = (J.N(J.Set(rides_148, N.held, ref S[525], J.N(J.Get(rides_148, N.held, ref S[524])) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("growl"), 1d);
_ = M_input.rumble_8(0.7d, 0.4d, 200d);
_ = J.M(G_146, N.shake, ref S[526], 0.2d);
_ = J.M(self, N.once, ref S[527], "held", "nettie", "They've grabbed hold of its feet! Make it jump!", 5d);
} else { _ = J.Set(h_153, N.cd, ref S[528], 4d);
_ = J.Set(self, N.breath, ref S[530], (J.Gn(self, N.breath, ref S[529]) - 0.3d));
_ = J.Set(pl_147, N.hurtT, ref S[531], 0.3d);
_ = M_audio.sfx_20((Val)("growl"), 1d);
_ = J.Set(J.Tmp(out Val t31, J.Get(pl_147, N.vel, ref S[532])), N.x, ref S[538], (J.Xn(t31, ref S[533]) + ((J.Xn(J.Get(pl_147, N.pos, ref S[534]), ref S[535]) - J.Xn(J.Get(h_153, N.p, ref S[536]), ref S[537])) * 4d)));
_ = J.Set(J.Tmp(out Val t32, J.Get(pl_147, N.vel, ref S[539])), N.z, ref S[545], (J.Zn(t32, ref S[540]) + ((J.Zn(J.Get(pl_147, N.pos, ref S[541]), ref S[542]) - J.Zn(J.Get(h_153, N.p, ref S[543]), ref S[544])) * 4d)));
}
}

Val up_156 = (J.T(out Val t33, (Val)(act_150)) ? (J.T(out Val t34, J.Get(h_153, N.on, ref S[546])) ? t34 : (Val)(((!J.T(J.Get(h_153, N.cd, ref S[547])) && (d_154 < 15d)) && !(J.T(rides_148) && (nw_151 < 20d))))) : t33);
_ = J.Set(h_153, N.k, ref S[550], J.Add(J.Get(h_153, N.k, ref S[548]), (Val)((((J.T(up_156) ? 1d : 0d) - J.N(J.Get(h_153, N.k, ref S[549]))) * Lib.Min(1d, (J.N(dt_145) * (J.T(up_156) ? 2.2d : 4d)))))));
if (((!J.T(J.Get(h_153, N.on, ref S[551])) && J.T(up_156)) && (d_154 > 2d))) { double sp_158 = (J.T(rides_148) ? 4d : 2.4d);
_ = J.Set(J.Tmp(out Val t36, J.Get(h_153, N.p, ref S[552])), N.x, ref S[557], (J.Xn(t36, ref S[553]) + ((((J.Xn(q_149, ref S[554]) - J.Xn(J.Get(h_153, N.p, ref S[555]), ref S[556])) / d_154) * sp_158) * J.N(dt_145))));
_ = J.Set(J.Tmp(out Val t37, J.Get(h_153, N.p, ref S[558])), N.z, ref S[563], (J.Zn(t37, ref S[559]) + ((((J.Zn(q_149, ref S[560]) - J.Zn(J.Get(h_153, N.p, ref S[561]), ref S[562])) / d_154) * sp_158) * J.N(dt_145))));
} else if ((J.N(J.Get(h_153, N.cd, ref S[565])) > 0d)) { _ = J.Set(J.Tmp(out Val t38, J.Get(h_153, N.p, ref S[566])), N.x, ref S[572], (J.Xn(t38, ref S[567]) + ((J.Xn(J.Get(h_153, N.home, ref S[568]), ref S[569]) - J.Xn(J.Get(h_153, N.p, ref S[570]), ref S[571])) * J.N(dt_145))));
_ = J.Set(J.Tmp(out Val t39, J.Get(h_153, N.p, ref S[573])), N.z, ref S[579], (J.Zn(t39, ref S[574]) + ((J.Zn(J.Get(h_153, N.home, ref S[575]), ref S[576]) - J.Zn(J.Get(h_153, N.p, ref S[577]), ref S[578])) * J.N(dt_145))));
}

_ = J.Set(J.Get(h_153, N.o, ref S[583]), N.visible, ref S[584], (J.N(J.Get(h_153, N.k, ref S[582])) > 0.03d));
if (J.T(J.Get(J.Get(h_153, N.o, ref S[585]), N.visible, ref S[586]))) { double gy_159 = M_world.groundAt_143(J.Xn(J.Get(h_153, N.p, ref S[587]), ref S[588]), J.Zn(J.Get(h_153, N.p, ref S[589]), ref S[590]), 1000000000d);
_ = J.M(J.Get(J.Get(h_153, N.o, ref S[591]), N.position, ref S[592]), N.set, ref S[593], J.X(J.Get(h_153, N.p, ref S[594]), ref S[595]), ((gy_159 + (J.T(rides_148) ? 1.2d : 0.2d)) - (5d * (1d - J.N(J.Get(h_153, N.k, ref S[596]))))), J.Z(J.Get(h_153, N.p, ref S[597]), ref S[598]));
_ = J.M(J.Get(J.Get(h_153, N.o, ref S[599]), N.rotation, ref S[600]), N.set, ref S[601], ((0.15d + (Lib.Sin((J.N(J.Get(h_153, N.t, ref S[602])) * 2d)) * 0.12d)) + (J.T(J.Get(h_153, N.on, ref S[603])) ? 0.3d : 0d)), Lib.Atan2((J.Xn(q_149, ref S[604]) - J.Xn(J.Get(h_153, N.p, ref S[605]), ref S[606])), (J.Zn(q_149, ref S[607]) - J.Zn(J.Get(h_153, N.p, ref S[608]), ref S[609]))), (Lib.Sin((J.N(J.Get(h_153, N.t, ref S[610])) * 1.4d)) * 0.16d));
}
} } }
return default(Val);
}
public static Val Hollin_34_freed(Val self, Val h_160) { Val q_161 = J.M(J.Get(self, N.hands, ref S[611]), N.find, ref S[612], J.F1((_26, x_162) => (Val)(J.Eq(J.Get(x_162, N.on, ref S[613]), h_160))));
if (J.T(q_161)) { _ = J.Set(q_161, N.on, ref S[614], Val.Null);
_ = J.Set(q_161, N.cd, ref S[615], 8d);
_ = M_fx.burst_22(J.Get(J.Get(q_161, N.o, ref S[616]), N.position, ref S[617]), J.O(L11, 40d, 9399551d, 9d, 0.7d, 0.6d, 4d));
_ = M_audio.sfx_20((Val)("pop"), 1d);
}
return default(Val);
}
public static Val Hollin_34_stomped(Val self, Val p_163, Val h_164) { { Arr t41 = J.It(J.Get(self, N.hands, ref S[618])); for (int it41 = 0; it41 < t41.n; it41++) { Val q_165 = t41.a[it41];
{ if (((J.N(J.Get(q_165, N.k, ref S[620])) > 0.2d) && (Lib.Hypot((J.Xn(J.Get(q_165, N.p, ref S[627]), ref S[628]) - J.Xn(p_163, ref S[629])), (J.Zn(J.Get(q_165, N.p, ref S[630]), ref S[631]) - J.Zn(p_163, ref S[632]))) < 8d))) { _ = J.Set(q_165, N.on, ref S[633], Val.Null);
_ = J.Set(q_165, N.cd, ref S[634], 9d);
_ = J.Set(q_165, N.k, ref S[635], 0.3d);
_ = M_fx.burst_22(J.M(J.M(v_22, N.copy, ref S[636], J.Get(q_165, N.p, ref S[637])), N.setY, ref S[638], MIST_28), J.O(L12, 26d, 9399551d, 8d, 0.7d, 0.6d));
}
} } }
_ = J.Set(h_164, N.held, ref S[639], 0d);
{ Arr t42 = J.It(J.Get(self, N.th, ref S[640])); for (int it42 = 0; it42 < t42.n; it42++) { Val q_166 = t42.a[it42];
{ if ((J.T(J.Get(q_166, N.on, ref S[641])) && (Lib.Hypot((J.Xn(J.Get(q_166, N.p, ref S[648]), ref S[649]) - J.Xn(p_163, ref S[650])), (J.Zn(J.Get(q_166, N.p, ref S[651]), ref S[652]) - J.Zn(p_163, ref S[653]))) < 7.5d))) { _ = J.M(self, N.breakThorn, ref S[654], q_166);
}
} } }
_ = J.M(self, N.hitAt, ref S[655], p_163, 8.5d, 3d, true);
return default(Val);
}
public static Val Hollin_34_giant(Val self) { Val g_167 = default(Val);
Val m_168 = default(Val);
Val s_171 = default(Val);
Val am_173 = default(Val);
Val fist_174 = default(Val);
g_167 = J.Set(self, N.gg, ref S[656], (Val)new Three.Group());
m_168 = M_entities.gloomMat_58(default(Val));
Val bd_169 = (Val)new Three.Mesh(M_entities.sootGeo_59(4.6d, J.A(J.A(1.57d, (-0.3d), 1.8d, 1d), J.A(0.4d, 0.2d, 1.7d, 0.9d), J.A(2.7d, 0.2d, 1.7d, 0.9d), J.A(1.1d, 0.7d, 1.5d, 0.8d), J.A(2.1d, 0.7d, 1.5d, 0.8d)), 1.15d), m_168);
_ = J.Set(J.Get(bd_169, N.position, ref S[658]), N.y, ref S[659], 5d);
_ = J.M(g_167, N.add, ref S[660], bd_169);
_ = J.Set(self, N.gb, ref S[661], bd_169);
Val em_170 = J.Set(self, N.gem, ref S[662], (Val)new Three.MeshBasicMaterial(J.O(L6, 16773296d)));
{ Arr t44 = (kept128 ??= J.It(J.A((-1d), 1d))); for (int it44 = 0; it44 < t44.n; it44++) { Val e_175 = t44.a[it44];
{ Val q_176 = (Val)new Three.Mesh(M_entities.sulkEye_60(0.85d, e_175, 0.25d, 0.45d), em_170);
_ = J.M(J.Get(q_176, N.position, ref S[663]), N.set, ref S[664], (J.N(e_175) * 1.5d), 6.6d, 4.1d);
_ = J.M(g_167, N.add, ref S[665], q_176);
} } }
s_171 = J.New((Val)M_beasts.Sculpt_13);
Val box_172(double x_177, double y_178, double z_179, double sx_180, double sy_181, double sz_182, Val c_183, Val p29_7) { Val e_184 = J.Def(p29_7) ? p29_7 : J.A(0d, 0d, 0d);
return J.M(s_171, N.add, ref S[666], (Val)new Three.BoxGeometry(sx_180, sy_181, sz_182), c_183, J.A(x_177, y_178, z_179), e_184); }
_ = box_172(0d, 1.6d, 0d, 7d, 3.4d, 5d, (Val)(14207144d), default(Val));
{ Arr t45 = (kept129 ??= J.It(J.A((-1d), 1d))); for (int it45 = 0; it45 < t45.n; it45++) { Val e_185 = t45.a[it45];
{ { Arr t46 = (kept130 ??= J.It(J.A((-1d), 1d))); for (int it46 = 0; it46 < t46.n; it46++) { Val f_186 = t46.a[it46];
{ _ = box_172((J.N(e_185) * 3.5d), 1.6d, (J.N(f_186) * 2.5d), 0.4d, 3.6d, 0.4d, (Val)(5913638d), default(Val));
} } }
{ double i_187 = 0d;
for (; (i_187 < 9d); i_187++) { { _ = box_172((J.N(e_185) * (3.6d - (i_187 * 0.4d))), (3.4d + (i_187 * 0.32d)), 0d, 0.62d, 0.16d, 5.9d, J.At(J.A(8010290d, 9062972d, 6960176d), (i_187 % 3d)), J.A(0d, 0d, ((-J.N(e_185)) * 0.67d)));
} } }
{ double i_188 = (-1d);
for (; (i_188 < 2d); i_188++) { { _ = box_172((J.N(e_185) * 2.2d), 1.7d, (i_188 * 0d), 0.1d, 0.1d, 0.1d, (Val)(5913638d), default(Val));
} } }
} } }
{ Val t_189 = (Val)new Three.Shape();
_ = J.M(t_189, N.moveTo, ref S[667], (-3.5d), 0d);
_ = J.M(t_189, N.lineTo, ref S[668], 3.5d, 0d);
_ = J.M(t_189, N.lineTo, ref S[669], 0d, 2.75d);
_ = J.M(s_171, N.add, ref S[670], (Val)new Three.ExtrudeGeometry(t_189, J.O(L13, 5d, false)), 13483420d, J.A(0d, 3.2d, (-2.5d)));
}
_ = box_172(0d, 6.8d, 0d, 1.6d, 2.2d, 1.6d, (Val)(14207144d), default(Val));
_ = J.M(s_171, N.add, ref S[671], (Val)new Three.ConeGeometry(1.5d, 2.2d, 4d), 8010290d, J.A(0d, 9d, 0d), J.A(0d, 0.785d, 0d));
_ = J.M(s_171, N.add, ref S[672], J.M((Val)new Three.CylinderGeometry(0.55d, 0.55d, 0.14d, 20d), N.rotateX, ref S[673], (Math.PI / 2d)), 16446688d, J.A(0d, 7.1d, 0.85d));
_ = box_172(0d, 7.25d, 0.95d, 0.07d, 0.4d, 0.04d, (Val)(2761248d), default(Val));
_ = box_172(0.13d, 7.1d, 0.95d, 0.3d, 0.07d, 0.04d, (Val)(2761248d), default(Val));
_ = box_172(0d, 1.1d, 2.55d, 1.7d, 2.4d, 0.2d, (Val)(4876874d), default(Val));
{ Arr t47 = (kept131 ??= J.It(J.A((-1d), 1d))); for (int it47 = 0; it47 < t47.n; it47++) { Val e_190 = t47.a[it47];
{ _ = box_172((J.N(e_190) * 2.2d), 1.9d, 2.55d, 1d, 1.3d, 0.12d, (Val)(2763320d), default(Val));
} } }
_ = J.Set(self, N.hall, ref S[676], J.M(s_171, N.mesh, ref S[674], J.Get(self, N.clay, ref S[675]), g_167, J.A(0d, 9.4d, 0d)));
_ = J.Set(J.Get(J.Get(self, N.hall, ref S[679]), N.rotation, ref S[680]), N.z, ref S[681], 0.14d);
am_173 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(am_173, N.add, ref S[682], M_beasts.tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.5d, 0d), J.A(0d, 1d, 0d)), J.A(1.1d, 0.8d, 0.9d), 12d, 6d, default(Val)), 16777215d);
fist_174 = (Val)new Three.Mesh(M_entities.sootGeo_59(1.7d, J.A(J.A(1.57d, 0.4d, 0.7d, 0.4d), J.A(0.7d, 0.5d, 0.7d, 0.4d)), 0.9d), m_168);
_ = J.Set(self, N.ga, ref S[689], J.M(J.A((-1d), 1d), N.map, ref S[683], J.F1((_30, e_191) => J.O(L14, e_191, J.M(am_173, N.mesh, ref S[684], m_168, g_167), (J.T(out Val t49, J.M(g_167, N.add, ref S[685], J.M(fist_174, N.clone, ref S[686]))) ? J.At(J.Get(g_167, N.children, ref S[687]), (J.Len(J.Get(g_167, N.children, ref S[688])) - 1d)) : t49), (Val)new Three.Vector3((J.N(e_191) * 6d), 2d, 2d)))));
_ = J.Set(g_167, N.visible, ref S[690], false);
_ = J.M(J.Get(self, N.props, ref S[691]), N.add, ref S[692], g_167);
_ = J.Set(self, N.ring, ref S[694], (Val)new Three.Mesh(J.M((Val)new Three.RingGeometry(0.86d, 1d, 48d), N.rotateX, ref S[693], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L15, 16765040d, true, 0d, false))));
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[697]), N.userData, ref S[698]), N.crisp, ref S[699], true);
_ = J.M(J.Get(self, N.props, ref S[700]), N.add, ref S[701], J.Get(self, N.ring, ref S[702]));
_ = J.Set(self, N.lo, ref S[705], J.O(L16, (J.T(J.Get(J.Get(self, N.S, ref S[703]), N.land, ref S[704])) ? "gone" : "wait"), at_27((Val)(20d), (Val)((-8d)), 0d), 0d, 0d, HP_29, 0d, 0d));
if (J.T(J.Get(J.Get(self, N.S, ref S[706]), N.land, ref S[707]))) { _ = J.M(self, N.hallHome, ref S[708]);
}
return default(Val);
}
public static Val Hollin_34_hallHome(Val self) { Val p_192 = at_27((Val)(0d), (Val)((-106d)), 0d);
_ = J.M(J.Get(J.Get(self, N.hall, ref S[709]), N.parent, ref S[710]), N.remove, ref S[711], J.Get(self, N.hall, ref S[712]));
_ = J.M(J.Get(self, N.props, ref S[713]), N.add, ref S[714], J.Get(self, N.hall, ref S[715]));
_ = J.M(J.Get(J.Get(self, N.hall, ref S[716]), N.position, ref S[717]), N.copy, ref S[718], p_192);
_ = J.M(J.Get(J.Get(self, N.hall, ref S[719]), N.rotation, ref S[720]), N.set, ref S[721], 0d, 0d, 0d);
_ = J.M(M_world.colliders_153, N.push, ref S[722], J.O(L5, J.X(p_192, ref S[723]), J.Z(p_192, ref S[724]), 3.6d, (J.Yn(p_192, ref S[725]) + 5d)));
return default(Val);
}
public static Val Hollin_34_get_boss(Val self) { Val m_193 = default(Val);
m_193 = J.Get(self, N.lo, ref S[726]);
return (J.T(J.M(J.A("wait", "gone"), N.includes, ref S[727], J.Get(m_193, N.mode, ref S[728]))) ? Val.Null : (J.T(out Val t51, J.Get(self, N.bo, ref S[729])) ? t51 : (Val)J.Set(self, N.bo, ref S[733], (Val)J.O0().Put(N.name, "The Landlord").Put(N.maxHp, HP_29).Getter(N.hp, J.F0((self33) => { return J.Get(m_193, N.hp, ref S[730]);
})).Getter(N.dead, J.F0((self34) => { return (Val)((J.Gn(m_193, N.hp, ref S[732]) <= 0d));
})))));
}
public static Val Hollin_34_aimFor(Val self, Val h_194) { Val m_195 = J.Get(self, N.lo, ref S[734]);
if (((J.T(J.Get(self, N.boss, ref S[735])) && (J.Gn(m_195, N.hp, ref S[737]) > 0d)) && (Lib.Hypot((J.Xn(J.Get(m_195, N.p, ref S[746]), ref S[747]) - J.Xn(J.Get(h_194, N.pos, ref S[748]), ref S[749])), (J.Zn(J.Get(m_195, N.p, ref S[750]), ref S[751]) - J.Zn(J.Get(h_194, N.pos, ref S[752]), ref S[753]))) < 48d))) { return J.M(J.M(v2_23, N.set, ref S[754], J.X(J.Get(m_195, N.p, ref S[755]), ref S[756]), (J.Yn(J.Get(m_195, N.p, ref S[757]), ref S[758]) + 6d), J.Z(J.Get(m_195, N.p, ref S[759]), ref S[760])), N.clone, ref S[761]);
}
Val best_196 = Val.Null;
double bd_197 = 34d;
{ Arr t52 = J.It(J.Get(J.Get(self, N.G, ref S[762]), N.gloomlings, ref S[763])); for (int it52 = 0; it52 < t52.n; it52++) { Val g_198 = t52.a[it52];
{ if (!J.T(J.Get(g_198, N.dead, ref S[764]))) { double d_199 = Lib.Hypot((J.Xn(J.Get(g_198, N.pos, ref S[765]), ref S[766]) - J.Xn(J.Get(h_194, N.pos, ref S[767]), ref S[768])), (J.Zn(J.Get(g_198, N.pos, ref S[769]), ref S[770]) - J.Zn(J.Get(h_194, N.pos, ref S[771]), ref S[772])));
double t_200 = Math.Abs(wrap_25((Lib.Atan2((J.Xn(J.Get(g_198, N.pos, ref S[773]), ref S[774]) - J.Xn(J.Get(h_194, N.pos, ref S[775]), ref S[776])), (J.Zn(J.Get(g_198, N.pos, ref S[777]), ref S[778]) - J.Zn(J.Get(h_194, N.pos, ref S[779]), ref S[780]))) - J.Gn(h_194, N.yaw, ref S[781]))));
if (((d_199 < bd_197) && (t_200 < 0.9d))) { _ = (bd_197 = d_199);
_ = (best_196 = J.Get(g_198, N.pos, ref S[782]));
}
}
} } }
return best_196;
}
public static Val Hollin_34_ballHit(Val self, Val p_201) { return (Val)(((!!J.T(J.Get(self, N.boss, ref S[783])) && (Lib.Hypot((J.Xn(J.Get(J.Get(self, N.lo, ref S[792]), N.p, ref S[793]), ref S[794]) - J.Xn(p_201, ref S[795])), (J.Zn(J.Get(J.Get(self, N.lo, ref S[796]), N.p, ref S[797]), ref S[798]) - J.Zn(p_201, ref S[799]))) < 5d)) && (J.Yn(p_201, ref S[804]) < (J.Yn(J.Get(J.Get(self, N.lo, ref S[805]), N.p, ref S[806]), ref S[807]) + 11d))));
}
public static Val Hollin_34_hitAt(Val self, Val p_202, Val r_203, Val n_204, Val heavy_205) { Val m_206 = J.Get(self, N.lo, ref S[808]);
Val G_207 = J.Get(self, N.G, ref S[809]);
if (((!J.T(J.Get(self, N.boss, ref S[810])) || (J.Gn(m_206, N.hp, ref S[812]) <= 0d)) || (Lib.Hypot((J.Xn(J.Get(m_206, N.p, ref S[819]), ref S[820]) - J.Xn(p_202, ref S[821])), (J.Zn(J.Get(m_206, N.p, ref S[822]), ref S[823]) - J.Zn(p_202, ref S[824]))) > J.N(J.Add(r_203, (Val)(4.5d)))))) { return default(Val);
}
if ((J.T(heavy_205) && !J.Eq(J.Get(m_206, N.mode, ref S[825]), (Val)("open")))) { _ = (n_204 = (Val)(1d));
}
if ((!J.T(heavy_205) && (J.N(J.Get(m_206, N.fire, ref S[827])) > 0d))) { _ = (n_204 = (Val)(0d));
}
if (!J.T(heavy_205)) { _ = J.Set(m_206, N.fire, ref S[828], 0.9d);
}
_ = J.Set(m_206, N.hp, ref S[830], (J.Gn(m_206, N.hp, ref S[829]) - J.N(n_204)));
if (J.T(n_204)) { _ = M_audio.sfx_20((Val)("hit"), 1d);
if (J.NN(out Val t54, J.Get(G_207, N.hitStop, ref S[831]))) { _ = J.CS(t54, G_207, (J.T(heavy_205) ? 0.12d : 0.05d)); }
_ = M_fx.burst_22(J.M(v_22, N.set, ref S[832], J.X(J.Get(m_206, N.p, ref S[833]), ref S[834]), (J.Yn(J.Get(m_206, N.p, ref S[835]), ref S[836]) + 6d), J.Z(J.Get(m_206, N.p, ref S[837]), ref S[838])), J.O(L12, (J.T(heavy_205) ? 90d : 30d), 9399551d, 14d, 0.9d, 0.8d));
_ = J.Set(m_206, N.tilt, ref S[839], (J.T(heavy_205) ? 0.5d : 0.2d));
}
if ((J.T(heavy_205) && J.Eq(J.Get(m_206, N.mode, ref S[840]), (Val)("open")))) { _ = M_audio.sfx_20((Val)("growl"), 1d);
_ = J.M(G_207, N.shake, ref S[841], 0.6d);
_ = J.Set(m_206, N.mode, ref S[842], "walk");
_ = J.Set(m_206, N.t, ref S[843], (-0.8d));
_ = (J.N(J.Set(m_206, N.n, ref S[845], J.N(J.Get(m_206, N.n, ref S[844])) + 1d)) - 1d);
_ = J.M(self, N.once, ref S[846], ("l" + J.S(J.Get(m_206, N.n, ref S[847]))), "tibbs", J.At(J.A("", "You hit it right on the clock!", "It's stopped to catch its breath! Hit it again!", "Watch out for the weathervane!"), Lib.Min(3d, J.N(J.Get(m_206, N.n, ref S[848])))), 4d);
}
if ((J.Gn(m_206, N.hp, ref S[850]) <= 0d)) { _ = J.Set(m_206, N.mode, ref S[851], "dying");
_ = J.Set(m_206, N.t, ref S[852], 0d);
}
return default(Val);
}
public static Val Hollin_34_land(Val self, Val dt_208) { Val m_209 = J.Get(self, N.lo, ref S[853]);
Val G_210 = J.Get(self, N.G, ref S[854]);
Val pl_211 = J.Get(G_210, N.player, ref S[855]);
_ = J.Set(m_209, N.t, ref S[857], J.Add(J.Get(m_209, N.t, ref S[856]), dt_208));
_ = J.Set(m_209, N.fire, ref S[859], Lib.Max(0d, (J.N((J.T(out Val t55, J.Get(m_209, N.fire, ref S[858])) ? t55 : (Val)(0d))) - J.N(dt_208))));
if (J.Eq(J.Get(m_209, N.mode, ref S[860]), (Val)("gone"))) { return default(Val);
}
Val h_212 = J.M(J.Get(self, N.houses, ref S[861]), N.find, ref S[862], J.F1((_39, q_223) => J.Get(q_223, N.on, ref S[863])));
Val q_213 = (J.T(h_212) ? J.Get(h_212, N.pos, ref S[864]) : J.Get(pl_211, N.pos, ref S[865]));
double d_214 = Lib.Hypot((J.Xn(q_213, ref S[866]) - J.Xn(J.Get(m_209, N.p, ref S[867]), ref S[868])), (J.Zn(q_213, ref S[869]) - J.Zn(J.Get(m_209, N.p, ref S[870]), ref S[871])));
double out_215 = Lib.Hypot((J.Xn(q_213, ref S[872]) - J.Xn(M_world.HOLL_123, ref S[873])), (J.Zn(q_213, ref S[874]) - J.Zn(M_world.HOLL_123, ref S[875])));
if (J.Eq(J.Get(m_209, N.mode, ref S[876]), (Val)("wait"))) { _ = J.Set(J.Get(self, N.gg, ref S[878]), N.visible, ref S[879], false);
_ = J.Set(J.Get(self, N.ring, ref S[881]), N.visible, ref S[882], false);
if (((((J.T(J.Get(J.Get(self, N.S, ref S[883]), N.open, ref S[884])) && J.T(h_212)) && (out_215 < 58d)) && !J.T(J.Get(G_210, N.celeb, ref S[885]))) && !J.T(J.M(J.Get(G_210, N.ui, ref S[886]), N.dialogueActive, ref S[887])))) { _ = J.Set(m_209, N.mode, ref S[888], "rise");
_ = J.Set(m_209, N.t, ref S[889], 0d);
_ = J.Set(m_209, N.hp, ref S[890], HP_29);
_ = J.M(J.Get(m_209, N.p, ref S[891]), N.copy, ref S[892], at_27((Val)(((((-Lib.Sin(J.Gn(h_212, N.yaw, ref S[893]))) * (-26d)) + J.Xn(J.Get(h_212, N.pos, ref S[894]), ref S[895])) - J.Xn(M_world.HOLL_123, ref S[896]))), (Val)((((Lib.Cos(J.Gn(h_212, N.yaw, ref S[897])) * 26d) + J.Zn(J.Get(h_212, N.pos, ref S[898]), ref S[899])) - J.Zn(M_world.HOLL_123, ref S[900]))), 0d));
double r_224 = Lib.Hypot((J.Xn(J.Get(m_209, N.p, ref S[901]), ref S[902]) - J.Xn(M_world.HOLL_123, ref S[903])), (J.Zn(J.Get(m_209, N.p, ref S[904]), ref S[905]) - J.Zn(M_world.HOLL_123, ref S[906])));
if ((r_224 > 55d)) { _ = J.M(J.Get(m_209, N.p, ref S[907]), N.copy, ref S[908], at_27((Val)((((J.Xn(J.Get(m_209, N.p, ref S[909]), ref S[910]) - J.Xn(M_world.HOLL_123, ref S[911])) / r_224) * 55d)), (Val)((((J.Zn(J.Get(m_209, N.p, ref S[912]), ref S[913]) - J.Zn(M_world.HOLL_123, ref S[914])) / r_224) * 55d)), 0d));
}
_ = M_audio.sfx_20((Val)("thunder"), 1d);
_ = J.M(G_210, N.shake, ref S[915], 0.8d);
_ = J.M(self, N.call, ref S[916], "tibbs", "It's wearing the village hall! It's got our whole village hall on its head!", 5d);
}
return default(Val);
}
if (((out_215 > 78d) && !J.Eq(J.Get(m_209, N.mode, ref S[917]), (Val)("dying")))) { _ = J.Set(m_209, N.away, ref S[919], J.Add((J.T(out Val t58, J.Get(m_209, N.away, ref S[918])) ? t58 : (Val)(0d)), dt_208));
if ((J.N(J.Get(m_209, N.away, ref S[921])) > 6d)) { _ = J.Set(m_209, N.mode, ref S[922], "wait");
_ = J.Set(m_209, N.away, ref S[923], 0d);
return default(Val);
}
} else { _ = J.Set(m_209, N.away, ref S[924], 0d);
}
double face_216 = Lib.Atan2((J.Xn(q_213, ref S[925]) - J.Xn(J.Get(m_209, N.p, ref S[926]), ref S[927])), (J.Zn(q_213, ref S[928]) - J.Zn(J.Get(m_209, N.p, ref S[929]), ref S[930])));
double fast_217 = (1d + ((HP_29 - J.Gn(m_209, N.hp, ref S[931])) * 0.03d));
if (J.Eq(J.Get(m_209, N.mode, ref S[932]), (Val)("walk"))) { _ = J.Set(m_209, N.yaw, ref S[935], (J.Gn(m_209, N.yaw, ref S[933]) + (wrap_25((face_216 - J.Gn(m_209, N.yaw, ref S[934]))) * Lib.Min(1d, (J.N(dt_208) * 1.6d)))));
if ((d_214 > 8.5d)) { _ = J.Set(J.Tmp(out Val t59, J.Get(m_209, N.p, ref S[936])), N.x, ref S[939], (J.Xn(t59, ref S[937]) + (((Lib.Sin(J.Gn(m_209, N.yaw, ref S[938])) * 7d) * fast_217) * J.N(dt_208))));
_ = J.Set(J.Tmp(out Val t60, J.Get(m_209, N.p, ref S[940])), N.z, ref S[943], (J.Zn(t60, ref S[941]) + (((Lib.Cos(J.Gn(m_209, N.yaw, ref S[942])) * 7d) * fast_217) * J.N(dt_208))));
if ((Math.Floor((J.N(J.Get(m_209, N.t, ref S[944])) * 1.6d)) != Math.Floor(((J.N(J.Get(m_209, N.t, ref S[945])) - J.N(dt_208)) * 1.6d)))) { _ = M_audio.sfx_20((Val)("thud"), 1d);
_ = J.M(G_210, N.shake, ref S[946], 0.12d);
}
}
if (((d_214 < 13d) && (J.N(J.Get(m_209, N.t, ref S[948])) > 1.2d))) { _ = J.Set(m_209, N.mode, ref S[951], J.Set(m_209, N.k, ref S[950], (J.Eq(J.Get(m_209, N.k, ref S[949]), (Val)("sweep")) ? "slam" : "sweep")));
_ = J.Set(m_209, N.t, ref S[952], 0d);
_ = J.Set(m_209, N.aim, ref S[954], J.M(q_213, N.clone, ref S[953]));
_ = M_audio.sfx_20((Val)("growl"), 1d);
}
} else if (J.Eq(J.Get(m_209, N.mode, ref S[955]), (Val)("sweep"))) { double w_225 = (0.95d / fast_217);
if ((J.N(J.Get(m_209, N.t, ref S[957])) < w_225)) { _ = J.Set(m_209, N.yaw, ref S[960], (J.Gn(m_209, N.yaw, ref S[958]) + (wrap_25((face_216 - J.Gn(m_209, N.yaw, ref S[959]))) * Lib.Min(1d, (J.N(dt_208) * 3d)))));
} else { if (!J.T(J.Get(m_209, N.go, ref S[961]))) { _ = J.Set(m_209, N.go, ref S[962], true);
_ = M_audio.sfx_20((Val)("gust"), 1d);
}
double k_226 = ((J.N(J.Get(m_209, N.t, ref S[963])) - w_225) / 0.5d);
if (((((k_226 > 0.25d) && (k_226 < 0.8d)) && (d_214 < 14.5d)) && !J.T(J.Get(m_209, N.hit, ref S[964])))) { Val over_227 = (J.T(h_212) ? (J.T(out Val t61, J.Get(h_212, N.air, ref S[965])) ? (Val)(((J.Yn(J.Get(h_212, N.pos, ref S[974]), ref S[975]) - M_world.groundAt_143(J.Xn(J.Get(h_212, N.pos, ref S[976]), ref S[977]), J.Zn(J.Get(h_212, N.pos, ref S[978]), ref S[979]), (J.Yn(J.Get(h_212, N.pos, ref S[980]), ref S[981]) + 2d))) > 0.7d)) : t61) : (Val)(((J.Yn(J.Get(pl_211, N.pos, ref S[986]), ref S[987]) - J.Yn(J.Get(m_209, N.p, ref S[988]), ref S[989])) > 4d)));
if (!J.T(over_227)) { _ = J.Set(m_209, N.hit, ref S[990], true);
_ = J.M(self, N.struck, ref S[991], h_212, face_216);
}
}
if ((k_226 > 1d)) { _ = J.Set(m_209, N.mode, ref S[992], "open");
_ = J.Set(m_209, N.t, ref S[993], 0d);
_ = J.Set(m_209, N.go, ref S[995], J.Set(m_209, N.hit, ref S[994], false));
}
}
} else if (J.Eq(J.Get(m_209, N.mode, ref S[996]), (Val)("slam"))) { double w_228 = (1.05d / fast_217);
if ((J.N(J.Get(m_209, N.t, ref S[998])) < (w_228 * 0.7d))) { _ = J.M(J.Get(m_209, N.aim, ref S[999]), N.lerp, ref S[1000], q_213, Lib.Min(1d, (J.N(dt_208) * 3d)));
_ = J.Set(m_209, N.yaw, ref S[1003], (J.Gn(m_209, N.yaw, ref S[1001]) + (wrap_25((face_216 - J.Gn(m_209, N.yaw, ref S[1002]))) * Lib.Min(1d, (J.N(dt_208) * 4d)))));
}
if (((J.N(J.Get(m_209, N.t, ref S[1005])) > w_228) && !J.T(J.Get(m_209, N.go, ref S[1006])))) { _ = J.Set(m_209, N.go, ref S[1007], true);
_ = M_audio.sfx_20((Val)("thunder"), 1d);
_ = J.M(G_210, N.shake, ref S[1008], 0.9d);
_ = M_input.rumble_8(1d, 0.8d, 300d);
_ = M_fx.burst_22(J.Get(m_209, N.aim, ref S[1009]), J.O(L17, 90d, 11577488d, 18d, 0.7d, 0.9d, true));
if (((Lib.Hypot((J.Xn(q_213, ref S[1016]) - J.Xn(J.Get(m_209, N.aim, ref S[1017]), ref S[1018])), (J.Zn(q_213, ref S[1019]) - J.Zn(J.Get(m_209, N.aim, ref S[1020]), ref S[1021]))) < 7d) && !(J.T(h_212) && J.T(J.Get(h_212, N.air, ref S[1022]))))) { _ = J.M(self, N.struck, ref S[1023], h_212, face_216);
}
}
if ((J.N(J.Get(m_209, N.t, ref S[1025])) > (w_228 + 0.5d))) { _ = J.Set(m_209, N.mode, ref S[1026], "open");
_ = J.Set(m_209, N.t, ref S[1027], 0d);
_ = J.Set(m_209, N.go, ref S[1028], false);
}
} else if (J.Eq(J.Get(m_209, N.mode, ref S[1029]), (Val)("open"))) { if ((J.N(J.Get(m_209, N.t, ref S[1031])) > 2.6d)) { _ = J.Set(m_209, N.mode, ref S[1032], "walk");
_ = J.Set(m_209, N.t, ref S[1033], 0d);
}
} else if (J.Eq(J.Get(m_209, N.mode, ref S[1034]), (Val)("rise"))) { if ((J.N(J.Get(m_209, N.t, ref S[1036])) > 1.7d)) { _ = J.Set(m_209, N.mode, ref S[1037], "walk");
_ = J.Set(m_209, N.t, ref S[1038], 0d);
}
} else if (J.Eq(J.Get(m_209, N.mode, ref S[1039]), (Val)("dying"))) { if ((Lib.Random() < (J.N(dt_208) * 16d))) { _ = M_fx.burst_22(J.M(v_22, N.set, ref S[1040], (J.Xn(J.Get(m_209, N.p, ref S[1041]), ref S[1042]) + ((Lib.Random() - 0.5d) * 8d)), ((J.Yn(J.Get(m_209, N.p, ref S[1043]), ref S[1044]) + 2d) + (Lib.Random() * 8d)), (J.Zn(J.Get(m_209, N.p, ref S[1045]), ref S[1046]) + ((Lib.Random() - 0.5d) * 8d))), J.O(L12, 30d, 16767120d, 9d, 1d, 0.7d));
_ = M_audio.sfx_20((Val)("pop"), 1d);
}
if ((J.N(J.Get(m_209, N.t, ref S[1048])) > 2.6d)) { _ = J.Set(m_209, N.mode, ref S[1049], "gone");
_ = J.Set(J.Get(self, N.S, ref S[1051]), N.land, ref S[1052], 1d);
_ = J.Set(J.Get(self, N.gg, ref S[1057]), N.visible, ref S[1058], J.Set(J.Get(self, N.ring, ref S[1055]), N.visible, ref S[1056], false));
_ = M_fx.burst_22(J.M(v_22, N.set, ref S[1059], J.X(J.Get(m_209, N.p, ref S[1060]), ref S[1061]), (J.Yn(J.Get(m_209, N.p, ref S[1062]), ref S[1063]) + 5d), J.Z(J.Get(m_209, N.p, ref S[1064]), ref S[1065])), J.O(L11, 160d, 16769184d, 18d, 1.6d, 0.8d, 5d));
_ = M_audio.sfx_20((Val)("fanfare"), 1d);
_ = J.M(self, N.hallHome, ref S[1066]);
_ = J.M(self, N.win, ref S[1067], "land", J.Get(m_209, N.p, ref S[1068]));
_ = J.M(self, N.call, ref S[1069], "tibbs", "Get out of here! You're not our landlord, and we never signed anything!", 5d);
return default(Val);
}
}





double r_218 = Lib.Hypot((J.Xn(J.Get(m_209, N.p, ref S[1070]), ref S[1071]) - J.Xn(M_world.HOLL_123, ref S[1072])), (J.Zn(J.Get(m_209, N.p, ref S[1073]), ref S[1074]) - J.Zn(M_world.HOLL_123, ref S[1075])));
if ((r_218 > 62d)) { _ = J.Set(J.Get(m_209, N.p, ref S[1081]), N.x, ref S[1082], (J.Xn(M_world.HOLL_123, ref S[1077]) + (((J.Xn(J.Get(m_209, N.p, ref S[1078]), ref S[1079]) - J.Xn(M_world.HOLL_123, ref S[1080])) / r_218) * 62d)));
_ = J.Set(J.Get(m_209, N.p, ref S[1088]), N.z, ref S[1089], (J.Zn(M_world.HOLL_123, ref S[1084]) + (((J.Zn(J.Get(m_209, N.p, ref S[1085]), ref S[1086]) - J.Zn(M_world.HOLL_123, ref S[1087])) / r_218) * 62d)));
}
_ = J.Set(J.Get(m_209, N.p, ref S[1095]), N.y, ref S[1096], M_world.groundAt_143(J.Xn(J.Get(m_209, N.p, ref S[1091]), ref S[1092]), J.Zn(J.Get(m_209, N.p, ref S[1093]), ref S[1094]), 1000000000d));
_ = J.Set(m_209, N.tilt, ref S[1098], (J.Gn(m_209, N.tilt, ref S[1097]) * (1d - Lib.Min(1d, (J.N(dt_208) * 3d)))));
Val g_219 = J.Get(self, N.gg, ref S[1099]);
double up_220 = (J.Eq(J.Get(m_209, N.mode, ref S[1100]), (Val)("rise")) ? Lib.Min(1d, (J.N(J.Get(m_209, N.t, ref S[1101])) / 1.4d)) : (J.Eq(J.Get(m_209, N.mode, ref S[1102]), (Val)("dying")) ? (1d - (J.N(J.Get(m_209, N.t, ref S[1103])) * 0.25d)) : 1d));
double slump_221 = (J.Eq(J.Get(m_209, N.mode, ref S[1104]), (Val)("open")) ? 2.2d : 0d);
_ = J.Set(g_219, N.visible, ref S[1105], true);
_ = J.M(J.Get(g_219, N.position, ref S[1106]), N.set, ref S[1107], J.X(J.Get(m_209, N.p, ref S[1108]), ref S[1109]), (J.Yn(J.Get(m_209, N.p, ref S[1110]), ref S[1111]) - (16d * (1d - up_220))), J.Z(J.Get(m_209, N.p, ref S[1112]), ref S[1113]));
_ = J.M(J.Get(g_219, N.rotation, ref S[1114]), N.set, ref S[1115], (((-J.Gn(m_209, N.tilt, ref S[1116])) * 0.6d) + (J.Eq(J.Get(m_209, N.mode, ref S[1117]), (Val)("open")) ? 0.3d : 0d)), J.Get(m_209, N.yaw, ref S[1118]), (Lib.Sin((J.N(J.Get(m_209, N.t, ref S[1119])) * 5d)) * (J.Eq(J.Get(m_209, N.mode, ref S[1120]), (Val)("walk")) ? 0.05d : 0.01d)));
_ = J.M(J.Get(J.Get(self, N.gb, ref S[1121]), N.scale, ref S[1122]), N.set, ref S[1123], (1d + (slump_221 * 0.05d)), (1d - (slump_221 * 0.09d)), (1d + (slump_221 * 0.05d)));
_ = J.Set(J.Get(J.Get(self, N.hall, ref S[1128]), N.position, ref S[1129]), N.y, ref S[1130], ((9.4d - (slump_221 * 0.9d)) + (Math.Abs(Lib.Sin((J.N(J.Get(m_209, N.t, ref S[1126])) * 5d))) * (J.Eq(J.Get(m_209, N.mode, ref S[1127]), (Val)("walk")) ? 0.3d : 0d))));
_ = J.M(J.Get(J.Get(self, N.gem, ref S[1131]), N.color, ref S[1132]), N.set, ref S[1133], (J.Eq(J.Get(m_209, N.mode, ref S[1134]), (Val)("open")) ? 9075360d : ((J.Eq(J.Get(m_209, N.mode, ref S[1135]), (Val)("sweep")) || J.Eq(J.Get(m_209, N.mode, ref S[1136]), (Val)("slam"))) ? 16747104d : 16773296d)));
{ Arr t69 = J.It(J.Get(self, N.ga, ref S[1137])); for (int it69 = 0; it69 < t69.n; it69++) { Val a_229 = t69.a[it69];
{ double s_230 = Lib.Sin(J.Gn(m_209, N.yaw, ref S[1138]));
double c_231 = Lib.Cos(J.Gn(m_209, N.yaw, ref S[1139]));
Val t_232 = J.M(v_22, N.set, ref S[1140], (J.N(J.Get(a_229, N.e, ref S[1141])) * 6.2d), (2d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(m_209, N.t, ref S[1142])) * 3d)), J.Get(a_229, N.e, ref S[1143])))) * 0.5d)), 2.5d);
if ((J.Eq(J.Get(m_209, N.mode, ref S[1144]), (Val)("sweep")) && J.Eq(J.Get(a_229, N.e, ref S[1145]), (Val)(1d)))) { double w_235 = (0.95d / fast_217);
double k_236 = Lib.Max(0d, ((J.N(J.Get(m_209, N.t, ref S[1146])) - w_235) / 0.5d));
if ((J.N(J.Get(m_209, N.t, ref S[1148])) < w_235)) { _ = J.M(t_232, N.set, ref S[1149], (9d * Lib.Min(1d, (J.N(J.Get(m_209, N.t, ref S[1150])) * 2d))), 2.2d, ((-4d) * Lib.Min(1d, (J.N(J.Get(m_209, N.t, ref S[1151])) * 2d))));
} else { double an_237 = (((0.4d - 0.4d) + ((1d - Lib.Min(1d, k_236)) * 2.1d)) + (Lib.Min(1d, k_236) * (-1.5d)));
_ = J.M(t_232, N.set, ref S[1152], (Lib.Sin(an_237) * 12d), 1.8d, (Lib.Cos(an_237) * 12d));
}
} else if (J.Eq(J.Get(m_209, N.mode, ref S[1153]), (Val)("slam"))) { double lx_238 = (J.Xn(J.Get(m_209, N.aim, ref S[1154]), ref S[1155]) - J.Xn(J.Get(m_209, N.p, ref S[1156]), ref S[1157]));
double lz_239 = (J.Zn(J.Get(m_209, N.aim, ref S[1158]), ref S[1159]) - J.Zn(J.Get(m_209, N.p, ref S[1160]), ref S[1161]));
double x_240 = (((lx_238 * c_231) - (lz_239 * s_230)) + (J.N(J.Get(a_229, N.e, ref S[1162])) * 1.6d));
double z_241 = ((lx_238 * s_230) + (lz_239 * c_231));
double k_242 = Lib.Min(1d, (J.N(J.Get(m_209, N.t, ref S[1163])) / (0.7d / fast_217)));
_ = J.M(t_232, N.set, ref S[1164], (x_240 * k_242), (J.T(J.Get(m_209, N.go, ref S[1165])) ? 1.2d : (2d + (k_242 * 14d))), (z_241 * k_242));
} else if (J.Eq(J.Get(m_209, N.mode, ref S[1166]), (Val)("open"))) { _ = J.M(t_232, N.set, ref S[1167], (J.N(J.Get(a_229, N.e, ref S[1168])) * 4.5d), 0.9d, 5d);
}


_ = J.M(J.Get(a_229, N.p, ref S[1169]), N.lerp, ref S[1170], t_232, Lib.Min(1d, (J.N(dt_208) * ((J.T(J.Get(m_209, N.go, ref S[1171])) || J.Eq(J.Get(m_209, N.mode, ref S[1172]), (Val)("sweep"))) ? 22d : 7d))));
_ = J.M(J.Get(J.Get(a_229, N.f, ref S[1173]), N.position, ref S[1174]), N.copy, ref S[1175], J.Get(a_229, N.p, ref S[1176]));
Val sh_233 = J.M(v2_23, N.set, ref S[1177], (J.N(J.Get(a_229, N.e, ref S[1178])) * 3.8d), 6d, 0.6d);
_ = J.M(J.Get(J.Get(a_229, N.arm, ref S[1179]), N.position, ref S[1180]), N.copy, ref S[1181], sh_233);
double L_234 = J.N(J.M(J.M(v_22, N.subVectors, ref S[1182], J.Get(a_229, N.p, ref S[1183]), sh_233), N.length, ref S[1184]));
_ = J.M(J.Get(J.Get(a_229, N.arm, ref S[1185]), N.quaternion, ref S[1186]), N.setFromUnitVectors, ref S[1187], (Val)new Three.Vector3(0d, 1d, 0d), J.M(v_22, N.normalize, ref S[1188]));
_ = J.M(J.Get(J.Get(a_229, N.arm, ref S[1189]), N.scale, ref S[1190]), N.set, ref S[1191], 1d, L_234, 1d);
} } }
bool tell_222 = (J.Eq(J.Get(m_209, N.mode, ref S[1192]), (Val)("slam")) && !J.T(J.Get(m_209, N.go, ref S[1193])));
_ = J.Set(J.Get(self, N.ring, ref S[1197]), N.visible, ref S[1198], (tell_222 || (J.Eq(J.Get(m_209, N.mode, ref S[1195]), (Val)("sweep")) && !J.T(J.Get(m_209, N.go, ref S[1196])))));
if (J.T(J.Get(J.Get(self, N.ring, ref S[1199]), N.visible, ref S[1200]))) { Val c_243 = (tell_222 ? J.Get(m_209, N.aim, ref S[1201]) : J.Get(m_209, N.p, ref S[1202]));
double R_244 = (tell_222 ? 7d : 14.5d);
_ = J.M(J.Get(J.Get(self, N.ring, ref S[1203]), N.position, ref S[1204]), N.set, ref S[1205], J.X(c_243, ref S[1206]), (M_world.groundAt_143(J.Xn(c_243, ref S[1207]), J.Zn(c_243, ref S[1208]), 1000000000d) + 1.1d), J.Z(c_243, ref S[1209]));
_ = J.M(J.Get(J.Get(self, N.ring, ref S[1210]), N.scale, ref S[1211]), N.setScalar, ref S[1212], R_244);
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[1216]), N.material, ref S[1217]), N.opacity, ref S[1218], (0.35d + (0.35d * Lib.Sin((J.N(J.Get(m_209, N.t, ref S[1215])) * 22d)))));
}
return default(Val);
}
public static Val Hollin_34_struck(Val self, Val h_245, Val face_246) { Val G_247 = J.Get(self, N.G, ref S[1219]);
Val pl_248 = J.Get(G_247, N.player, ref S[1220]);
_ = J.M(G_247, N.shake, ref S[1221], 0.9d);
_ = M_audio.sfx_20((Val)("hit"), 1d);
_ = M_audio.sfx_20((Val)("thud"), 1d);
if (J.T(h_245)) { _ = J.Set(J.Tmp(out Val t73, J.Get(h_245, N.pos, ref S[1222])), N.x, ref S[1224], (J.Xn(t73, ref S[1223]) + (Lib.Sin(J.N(face_246)) * 5d)));
_ = J.Set(J.Tmp(out Val t74, J.Get(h_245, N.pos, ref S[1225])), N.z, ref S[1227], (J.Zn(t74, ref S[1226]) + (Lib.Cos(J.N(face_246)) * 5d)));
_ = J.Set(h_245, N.sp, ref S[1228], 0d);
_ = J.Set(h_245, N.dip, ref S[1229], 2.4d);
_ = J.Set(h_245, N.tilt, ref S[1230], 0.6d);
_ = M_fx.burst_22(J.M(J.M(v_22, N.copy, ref S[1231], J.Get(h_245, N.pos, ref S[1232])), N.setY, ref S[1233], (J.Yn(J.Get(h_245, N.pos, ref S[1234]), ref S[1235]) + 7d)), J.O(L12, 40d, 12089946d, 10d, 0.8d, 0.4d));
}
if ((!J.T(J.Get(G_247, N.peace, ref S[1236])) && (J.Gn(pl_248, N.iframes, ref S[1238]) <= 0d))) { Val y_249 = J.M(J.Get(pl_248, N.pos, ref S[1239]), N.clone, ref S[1240]);
Val sp_250 = J.M(J.Get(pl_248, N.vel, ref S[1241]), N.clone, ref S[1242]);
_ = J.M(pl_248, N.hurt, ref S[1243], J.Get(J.Get(self, N.lo, ref S[1244]), N.p, ref S[1245]), G_247);
if (J.T(h_245)) { _ = J.M(J.Get(pl_248, N.pos, ref S[1246]), N.copy, ref S[1247], y_249);
_ = J.M(J.Get(pl_248, N.vel, ref S[1248]), N.copy, ref S[1249], sp_250);
}
}
return default(Val);
}
public static Val Hollin_34_privyShape(Val self) { Val g_251 = default(Val);
Val s_252 = default(Val);
Val l_254 = default(Val);
g_251 = J.Set(self, N.pg, ref S[1250], (Val)new Three.Group());
s_252 = J.New((Val)M_beasts.Sculpt_13);
Val box_253(double x_255, double y_256, double z_257, double sx_258, double sy_259, double sz_260, double c_261, Val p42_7) { Val e_262 = J.Def(p42_7) ? p42_7 : J.A(0d, 0d, 0d);
return J.M(s_252, N.add, ref S[1251], (Val)new Three.BoxGeometry(sx_258, sy_259, sz_260), c_261, J.A(x_255, y_256, z_257), e_262); }
{ double i_263 = 0d;
for (; (i_263 < 5d); i_263++) { { { Arr t75 = (kept132 ??= J.It(J.A((-1d), 1d))); for (int it75 = 0; it75 < t75.n; it75++) { Val e_264 = t75.a[it75];
{ _ = box_253(((i_263 - 2d) * 0.32d), 1.3d, (J.N(e_264) * 0.8d), 0.3d, 2.5d, 0.1d, (J.T((i_263 % 2d)) ? 10123860d : 9071176d), default(Val));
_ = box_253((J.N(e_264) * 0.8d), 1.3d, ((i_263 - 2d) * 0.32d), 0.1d, 2.5d, 0.3d, (J.T((i_263 % 2d)) ? 10123860d : 9071176d), default(Val));
} } }
} } }
_ = box_253(0d, 1.25d, 0.87d, 1.05d, 2.1d, 0.08d, 6982250d, default(Val));
_ = J.M(s_252, N.add, ref S[1252], (Val)new Three.TorusGeometry(0.16d, 0.05d, 7d, 16d, 4d), 2761248d, J.A(0d, 1.9d, 0.93d), J.A(0d, 0d, 1d));
_ = box_253(0d, 2.75d, 0d, 2.1d, 0.16d, 2.2d, 8014394d, J.A(0.14d, 0d, 0d));
_ = J.Set(self, N.pb, ref S[1255], J.M(s_252, N.mesh, ref S[1253], J.Get(self, N.clay, ref S[1254]), g_251));
l_254 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(l_254, N.add, ref S[1256], M_beasts.tube_10(J.A(J.A(0d, 0.2d, 0d), J.A(0d, (-0.25d), 0.1d), J.A(0d, (-0.75d), 0d)), J.A(0.13d, 0.1d, 0.09d), 8d, 6d, default(Val)), 15782064d);
_ = J.M(l_254, N.add, ref S[1257], M_beasts.egg_8(0.17d, 0.14d, 0.32d, Val.Null, 12d, default(Val)), 13130330d, J.A(0d, (-0.78d), 0.12d));
_ = J.Set(self, N.pl, ref S[1261], J.M(J.A((-1d), 1d), N.map, ref S[1258], J.F1((_43, e_265) => J.M(l_254, N.mesh, ref S[1259], J.Get(self, N.clay, ref S[1260]), g_251, J.A((J.N(e_265) * 0.42d), 0.85d, 0d)))));
_ = J.M(J.Get(J.Get(self, N.pg, ref S[1262]), N.scale, ref S[1263]), N.setScalar, ref S[1264], 1.1d);
_ = J.M(J.Get(self, N.props, ref S[1265]), N.add, ref S[1266], g_251);
_ = J.Set(self, N.pr, ref S[1269], J.O(L18, at_27((Val)((-22d)), (Val)(40d), 0d), 0d, 0d, 0d, 0d, false, !!J.T(J.Get(J.Get(self, N.S, ref S[1267]), N.privy, ref S[1268]))));
if (J.T(J.Get(J.Get(self, N.S, ref S[1270]), N.privy, ref S[1271]))) { _ = J.M(J.Get(J.Get(self, N.pr, ref S[1272]), N.p, ref S[1273]), N.copy, ref S[1274], at_27((Val)(26d), (Val)((-84d)), 0d));
}
_ = J.Set(self, N.pp, ref S[1275], J.O(L19, 0d, 0d, 1.25d, 0d, 0d, true, 0d, 0d, 0d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1276]), N.platforms, ref S[1277]), N.push, ref S[1278], J.Get(self, N.pp, ref S[1279]));
return default(Val);
}
public static Val Hollin_34_privy(Val self, Val dt_266) { Val q_267 = default(Val);
double run_276 = default(double);
q_267 = J.Get(self, N.pr, ref S[1280]);
Val G_268 = J.Get(self, N.G, ref S[1281]);
Val pl_269 = J.Get(G_268, N.player, ref S[1282]);
Val on_270 = (J.T(out Val t76, (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[1283]), N.open, ref S[1284])))) ? t76 : J.Get(q_267, N.done, ref S[1285]));
_ = J.Set(J.Get(self, N.pg, ref S[1287]), N.visible, ref S[1288], on_270);
if (!J.T(on_270)) { _ = J.Set(J.Get(self, N.pp, ref S[1290]), N.top, ref S[1291], (-999d));
return default(Val);
}
_ = J.Set(q_267, N.t, ref S[1293], J.Add(J.Get(q_267, N.t, ref S[1292]), dt_266));
double dx_271 = (J.Xn(J.Get(q_267, N.p, ref S[1294]), ref S[1295]) - J.Xn(J.Get(pl_269, N.pos, ref S[1296]), ref S[1297]));
double dz_272 = (J.Zn(J.Get(q_267, N.p, ref S[1298]), ref S[1299]) - J.Zn(J.Get(pl_269, N.pos, ref S[1300]), ref S[1301]));
double d_273 = (J.T(out double t79, Lib.Hypot(dx_271, dz_272)) ? t79 : 1d);
double lx_274 = J.Xn(J.Get(q_267, N.p, ref S[1302]), ref S[1303]);
double lz_275 = J.Zn(J.Get(q_267, N.p, ref S[1304]), ref S[1305]);
if (!J.T(J.Get(q_267, N.done, ref S[1306]))) { Val ride_279 = J.M(J.Get(self, N.houses, ref S[1307]), N.some, ref S[1308], J.F1((_45, h_282) => J.Get(h_282, N.on, ref S[1309])));
bool scared_280 = (d_273 < (J.T(ride_279) ? 40d : 19d));
if (scared_280) { double a_283 = (Lib.Atan2(dx_271, dz_272) + (Lib.Sin((J.N(J.Get(q_267, N.t, ref S[1310])) * 1.3d)) * 0.7d));
double cx_284 = (J.Xn(J.Get(q_267, N.p, ref S[1311]), ref S[1312]) - J.Xn(M_world.HOLL_123, ref S[1313]));
double cz_285 = (J.Zn(J.Get(q_267, N.p, ref S[1314]), ref S[1315]) - J.Zn(M_world.HOLL_123, ref S[1316]));
double r_286 = Lib.Hypot(cx_284, cz_285);
if ((r_286 > 58d)) { double inn_287 = Lib.Atan2((-cx_284), (-cz_285));
double k_288 = Lib.Min(1d, ((r_286 - 58d) / 14d));
double side_289 = ((wrap_25((a_283 - inn_287)) > 0d) ? 1.1d : (-1.1d));
_ = (a_283 = (inn_287 + (side_289 * (1d - (k_288 * 0.6d)))));
}
_ = J.Set(q_267, N.yaw, ref S[1319], (J.Gn(q_267, N.yaw, ref S[1317]) + (wrap_25((a_283 - J.Gn(q_267, N.yaw, ref S[1318]))) * Lib.Min(1d, (J.N(dt_266) * 5d)))));
_ = J.Set(q_267, N.pant, ref S[1321], J.Add((J.T(out Val t80, J.Get(q_267, N.pant, ref S[1320])) ? t80 : (Val)(0d)), dt_266));
if ((J.N(J.Get(q_267, N.pant, ref S[1323])) > 5.5d)) { _ = J.Set(q_267, N.rest, ref S[1324], 1.7d);
}
} else { _ = J.Set(q_267, N.pant, ref S[1326], Lib.Max(0d, (J.N((J.T(out Val t81, J.Get(q_267, N.pant, ref S[1325])) ? t81 : (Val)(0d))) - (J.N(dt_266) * 2d))));
}
if ((J.N(J.Get(q_267, N.rest, ref S[1328])) > 0d)) { _ = J.Set(q_267, N.rest, ref S[1330], (J.N(J.Get(q_267, N.rest, ref S[1329])) - J.N(dt_266)));
_ = J.Set(q_267, N.pant, ref S[1331], 0d);
if ((Lib.Random() < (J.N(dt_266) * 8d))) { _ = M_fx.spawn_19(J.M(v_22, N.set, ref S[1332], J.X(J.Get(q_267, N.p, ref S[1333]), ref S[1334]), (J.Yn(J.Get(q_267, N.p, ref S[1335]), ref S[1336]) + 3.4d), J.Z(J.Get(q_267, N.p, ref S[1337]), ref S[1338])), J.O(L20, ((Lib.Random() - 0.5d) * 3d), 2d, 0d), J.O(L21, 14216447d, 0.5d, 0.3d));
}
}
double want_281 = ((scared_280 && !(J.N(J.Get(q_267, N.rest, ref S[1340])) > 0d)) ? (J.T(ride_279) ? 19d : 10.8d) : 0d);
_ = J.Set(q_267, N.sp, ref S[1343], J.Add(J.Get(q_267, N.sp, ref S[1341]), (Val)(((want_281 - J.N(J.Get(q_267, N.sp, ref S[1342]))) * Lib.Min(1d, (J.N(dt_266) * 4d))))));
_ = J.Set(J.Tmp(out Val t82, J.Get(q_267, N.p, ref S[1344])), N.x, ref S[1348], (J.Xn(t82, ref S[1345]) + ((Lib.Sin(J.Gn(q_267, N.yaw, ref S[1346])) * J.N(J.Get(q_267, N.sp, ref S[1347]))) * J.N(dt_266))));
_ = J.Set(J.Tmp(out Val t83, J.Get(q_267, N.p, ref S[1349])), N.z, ref S[1353], (J.Zn(t83, ref S[1350]) + ((Lib.Cos(J.Gn(q_267, N.yaw, ref S[1351])) * J.N(J.Get(q_267, N.sp, ref S[1352]))) * J.N(dt_266))));
if ((d_273 < 24d)) { _ = J.M(self, N.once, ref S[1354], "privy1", "privy", "Occupied!", 3d);
}
if ((J.N(J.Get(q_267, N.rest, ref S[1356])) > 1.5d)) { if (!J.T(J.Get(J.Get(self, N.said, ref S[1357]), N.pr2, ref S[1358]))) { _ = J.Set(J.Get(self, N.said, ref S[1360]), N.pr2, ref S[1361], 1d);
_ = J.M(self, N.call, ref S[1362], "privy", "Excuse me! There's somebody in here!", 3d);
}
}
if ((J.Eq(J.Get(pl_269, N.standingOn, ref S[1363]), J.Get(self, N.pp, ref S[1364])) && J.T(J.Get(pl_269, N.grounded, ref S[1365])))) { _ = J.Set(q_267, N.done, ref S[1366], true);
_ = J.Set(J.Get(self, N.S, ref S[1368]), N.privy, ref S[1369], 1d);
_ = J.Set(q_267, N.sp, ref S[1370], 0d);
_ = M_audio.sfx_20((Val)("fanfare"), 1d);
_ = J.M(self, N.call, ref S[1371], "privy", "Has it stopped moving? Oh, thank goodness. I've been stuck in here since Tuesday!", 6d);
_ = J.M(self, N.win, ref S[1372], "privy", J.M(v_22, N.set, ref S[1373], (J.Xn(J.Get(q_267, N.p, ref S[1374]), ref S[1375]) + 3d), J.Y(J.Get(q_267, N.p, ref S[1376]), ref S[1377]), (J.Zn(J.Get(q_267, N.p, ref S[1378]), ref S[1379]) + 2d)));
}
} else if ((d_273 > 60d)) { _ = J.M(J.Get(q_267, N.p, ref S[1380]), N.copy, ref S[1381], at_27((Val)(26d), (Val)((-84d)), 0d));
}

_ = J.Set(J.Get(q_267, N.p, ref S[1387]), N.y, ref S[1388], M_world.groundAt_143(J.Xn(J.Get(q_267, N.p, ref S[1383]), ref S[1384]), J.Zn(J.Get(q_267, N.p, ref S[1385]), ref S[1386]), 1000000000d));
_ = J.Set(q_267, N.f, ref S[1391], J.Add(J.Get(q_267, N.f, ref S[1389]), (Val)(((J.N(J.Get(q_267, N.sp, ref S[1390])) * J.N(dt_266)) * 1.5d))));
run_276 = Lib.Min(1d, (J.N(J.Get(q_267, N.sp, ref S[1392])) / 5d));
_ = J.M(J.Get(J.Get(self, N.pg, ref S[1393]), N.position, ref S[1394]), N.copy, ref S[1395], J.Get(q_267, N.p, ref S[1396]));
_ = J.Set(J.Tmp(out Val t87, J.Get(J.Get(self, N.pg, ref S[1397]), N.position, ref S[1398])), N.y, ref S[1401], (J.Yn(t87, ref S[1399]) + ((Math.Abs(Lib.Sin(J.N(J.Get(q_267, N.f, ref S[1400])))) * 0.35d) * run_276)));
_ = J.M(J.Get(J.Get(self, N.pg, ref S[1402]), N.rotation, ref S[1403]), N.set, ref S[1404], (run_276 * 0.12d), J.Get(q_267, N.yaw, ref S[1405]), (((Lib.Sin(J.N(J.Get(q_267, N.f, ref S[1406]))) * 0.12d) * run_276) + ((J.N(J.Get(q_267, N.rest, ref S[1408])) > 0d) ? (Lib.Sin((J.N(J.Get(q_267, N.t, ref S[1409])) * 11d)) * 0.03d) : 0d)));
_ = J.M(J.Get(self, N.pl, ref S[1410]), N.forEach, ref S[1411], J.F2((_46, l_290, i_291) => { _ = J.Set(J.Get(l_290, N.rotation, ref S[1414]), N.x, ref S[1415], ((Lib.Sin(J.N(J.Add(J.Get(q_267, N.f, ref S[1413]), (Val)((J.N(i_291) * Math.PI))))) * 1.1d) * run_276));
return default(Val);
}));
Val P_277 = J.Get(self, N.pp, ref S[1416]);
_ = J.Set(P_277, N.x, ref S[1419], J.X(J.Get(q_267, N.p, ref S[1417]), ref S[1418]));
_ = J.Set(P_277, N.z, ref S[1422], J.Z(J.Get(q_267, N.p, ref S[1420]), ref S[1421]));
double top_278 = (J.Yn(J.Get(J.Get(self, N.pg, ref S[1423]), N.position, ref S[1424]), ref S[1425]) + 3.15d);
_ = J.Set(P_277, N.vx, ref S[1428], ((J.Xn(J.Get(q_267, N.p, ref S[1426]), ref S[1427]) - lx_274) / Lib.Max(J.N(dt_266), 0.001d)));
_ = J.Set(P_277, N.vz, ref S[1431], ((J.Zn(J.Get(q_267, N.p, ref S[1429]), ref S[1430]) - lz_275) / Lib.Max(J.N(dt_266), 0.001d)));
_ = J.Set(P_277, N.vy, ref S[1432], 0d);
_ = J.Set(P_277, N.top, ref S[1433], top_278);
_ = J.Set(P_277, N.bottom, ref S[1434], (top_278 - 0.3d));
return default(Val);
}
public static Val Hollin_34_steer(Val self, Val h_292, Val dt_293) { double ax_294 = 0d;
double az_295 = 0d;
Val q_296 = J.Get(J.Get(J.Get(self, N.G, ref S[1435]), N.player, ref S[1436]), N.pos, ref S[1437]);
double d_297 = Lib.Hypot((J.Xn(J.Get(h_292, N.pos, ref S[1438]), ref S[1439]) - J.Xn(q_296, ref S[1440])), (J.Zn(J.Get(h_292, N.pos, ref S[1441]), ref S[1442]) - J.Zn(q_296, ref S[1443])));
if (J.T(J.Get(h_292, N.wander, ref S[1444]))) { _ = J.Set(h_292, N.wt, ref S[1446], ((J.T(out double t89, J.Gn(h_292, N.wt, ref S[1445])) ? t89 : 0d) - J.N(dt_293)));
if ((J.Gn(h_292, N.wt, ref S[1448]) <= 0d)) { _ = J.Set(h_292, N.wt, ref S[1449], (5d + (Lib.Random() * 6d)));
double a_298 = (Lib.Random() * TAU_24);
double r_299 = (20d + (Lib.Random() * 45d));
_ = J.Set(h_292, N.goal, ref S[1450], ((Lib.Random() < 0.35d) ? Val.Null : at_27((Val)((Lib.Cos(a_298) * r_299)), (Val)((Lib.Sin(a_298) * r_299)), 0d)));
}
if ((J.T(J.Get(h_292, N.goal, ref S[1451])) && (d_297 > 17d))) { double gx_300 = (J.Xn(J.Get(h_292, N.goal, ref S[1452]), ref S[1453]) - J.Xn(J.Get(h_292, N.pos, ref S[1454]), ref S[1455]));
double gz_301 = (J.Zn(J.Get(h_292, N.goal, ref S[1456]), ref S[1457]) - J.Zn(J.Get(h_292, N.pos, ref S[1458]), ref S[1459]));
double l_302 = Lib.Hypot(gx_300, gz_301);
if ((l_302 > 6d)) { _ = (ax_294 = ((gx_300 / l_302) * 0.42d));
_ = (az_295 = ((gz_301 / l_302) * 0.42d));
}
}
}
_ = J.M(h_292, N.move, ref S[1460], dt_293, ax_294, az_295);
return default(Val);
}
public static Val Hollin_34_onBoard(Val self, Val h_303) { _ = J.Set(h_303, N.wander, ref S[1461], false);
_ = J.Set(h_303, N.lit, ref S[1465], (J.T(out Val t90, J.Get(h_303, N.lit, ref S[1462])) ? t90 : (Val)((J.T(J.Get(J.Get(self, N.S, ref S[1463]), N.open, ref S[1464])) ? 1d : 0d))));
if ((J.T(J.Get(h_303, N.i, ref S[1466])) && !J.T(J.GetK(J.Get(self, N.said, ref S[1467]), ("h" + J.S(J.Get(h_303, N.i, ref S[1468]))))))) { _ = J.SetK(J.Get(self, N.said, ref S[1471]), ("h" + J.S(J.Get(h_303, N.i, ref S[1470]))), 1d);
_ = J.M(self, N.call, ref S[1472], "nettie", J.GetK(J.A("", "That's Number Four! Hold on, she sways a lot!", "That's Number Seven! Watch out, he's never fitted through a gate in his life!", "That's Number Two! She's only a little house, so be gentle!"), J.Get(h_303, N.i, ref S[1473])), 4d);
}
_ = J.M(self, N.once, ref S[1474], "first", "nettie", "Oh, we're moving! That's her good knee! Hold on, I'm still in the kitchen!", 5d);
return default(Val);
}
public static Val Hollin_34_settle(Val self, Val h_304, Val dt_305) { if ((((!J.T(J.Get(h_304, N.on, ref S[1475])) || !J.T(J.Get(J.Get(self, N.S, ref S[1476]), N.open, ref S[1477]))) || J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[1478]), N.home, ref S[1479]), J.Get(h_304, N.i, ref S[1480])))) || J.T(J.Get(h_304, N.air, ref S[1481])))) { return default(Val);
}
double d_306 = Lib.Hypot((J.Xn(J.Get(h_304, N.pos, ref S[1482]), ref S[1483]) - J.Xn(J.Get(h_304, N.step, ref S[1484]), ref S[1485])), (J.Zn(J.Get(h_304, N.pos, ref S[1486]), ref S[1487]) - J.Zn(J.Get(h_304, N.step, ref S[1488]), ref S[1489])));
if ((d_306 < 10d)) { _ = J.Set(h_304, N.sp, ref S[1491], (J.N(J.Get(h_304, N.sp, ref S[1490])) * Lib.Max(0d, (1d - (J.N(dt_305) * 2.2d)))));
}
if (((d_306 > 6.5d) || (J.N(J.Get(h_304, N.sp, ref S[1493])) > 7d))) { Val w_308 = J.M(J.Get(self, N.houses, ref S[1494]), N.find, ref S[1495], J.F1((_50, q_309) => (Val)(((!J.Eq(q_309, h_304) && !J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[1496]), N.home, ref S[1497]), J.Get(q_309, N.i, ref S[1498])))) && (Lib.Hypot((J.Xn(J.Get(h_304, N.pos, ref S[1507]), ref S[1508]) - J.Xn(J.Get(q_309, N.step, ref S[1509]), ref S[1510])), (J.Zn(J.Get(h_304, N.pos, ref S[1511]), ref S[1512]) - J.Zn(J.Get(q_309, N.step, ref S[1513]), ref S[1514]))) < 3.5d)))));
if (J.T(w_308)) { _ = J.M(self, N.once, ref S[1515], ("wrong" + J.S(J.Get(h_304, N.i, ref S[1516]))), "tibbs", "Not there! The colour of the doormat has to match the door!", 5d);
}
return default(Val);
}
_ = J.M(h_304, N.leave, ref S[1517]);
_ = J.M(J.Get(h_304, N.pos, ref S[1518]), N.copy, ref S[1519], J.Get(h_304, N.step, ref S[1520]));
_ = J.Set(h_304, N.yaw, ref S[1521], 0d);
_ = J.Set(h_304, N.want, ref S[1522], 0d);
_ = J.Set(h_304, N.sp, ref S[1523], 0d);
_ = J.Set(h_304, N.lit, ref S[1524], 1d);
_ = J.SetK(J.Get(J.Get(self, N.S, ref S[1528]), N.home, ref S[1529]), J.Get(h_304, N.i, ref S[1527]), 1d);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = J.M(J.Get(self, N.G, ref S[1530]), N.shake, ref S[1531], 0.4d);
_ = M_fx.burst_22(J.Get(h_304, N.pos, ref S[1532]), J.O(L12, 70d, 16769184d, 9d, 1d, 0.6d));
Val n_307 = J.M(J.Get(J.Get(self, N.S, ref S[1533]), N.home, ref S[1534]), N.reduce, ref S[1535], J.F2((_51, a_310, b_311) => J.Add(a_310, b_311)), 0d);
{ double i_312_o = 0d;
for (; (i_312_o < J.N(n_307)); i_312_o++) { double i_312 = i_312_o;
{ _ = Lib.setTimeout(J.F0((_52) => M_audio.bell_26(J.At(J.A(0d, 4d, 7d, 12d), i_312), 0.7d)), (i_312 * 140d));
} } }
_ = J.M(J.Get(self, N.G, ref S[1536]), N.save, ref S[1537]);
if (J.Eq(n_307, (Val)(4d))) { _ = J.M(self, N.win, ref S[1538], "street", at_27((Val)(0d), (Val)((-76d)), 0d));
_ = J.M(self, N.call, ref S[1539], "tibbs", "All four houses are back! That's four doors and four letterboxes! I could kiss somebody!", 5d);
} else { _ = J.M(self, N.call, ref S[1540], "tibbs", J.GetK(J.A("", "That's one house home! I can finally deliver some post!", "Two houses home! I've got nine weeks of letters for that one!", "Three houses home! Now there's just that one gap left."), n_307), 4d);
}
return default(Val);
}
public static Val Hollin_34_find(Val self, Val dt_313) { Val n_317 = default(Val);
Val G_314 = J.Get(self, N.G, ref S[1541]);
Val S_315 = J.Get(self, N.S, ref S[1542]);
Val pl_316 = J.Get(G_314, N.player, ref S[1543]);
n_317 = J.Get(self, N.nine, ref S[1544]);
double d_318 = Lib.Hypot((J.Xn(J.Get(pl_316, N.pos, ref S[1545]), ref S[1546]) - J.Xn(J.Get(self, N.wellAt, ref S[1547]), ref S[1548])), (J.Zn(J.Get(pl_316, N.pos, ref S[1549]), ref S[1550]) - J.Zn(J.Get(self, N.wellAt, ref S[1551]), ref S[1552])));
if (J.T(J.Get(S_315, N.open, ref S[1553]))) { return default(Val);
}
if (J.T(J.Get(n_317, N.on, ref S[1554]))) { double hd_319 = Lib.Hypot((J.Xn(J.Get(n_317, N.pos, ref S[1555]), ref S[1556]) - J.Xn(J.Get(self, N.wellAt, ref S[1557]), ref S[1558])), (J.Zn(J.Get(n_317, N.pos, ref S[1559]), ref S[1560]) - J.Zn(J.Get(self, N.wellAt, ref S[1561]), ref S[1562])));
if ((hd_319 < 22d)) { double k_321 = (22d / hd_319);
_ = J.Set(J.Get(n_317, N.pos, ref S[1570]), N.x, ref S[1571], (J.Xn(J.Get(self, N.wellAt, ref S[1564]), ref S[1565]) + ((J.Xn(J.Get(n_317, N.pos, ref S[1566]), ref S[1567]) - J.Xn(J.Get(self, N.wellAt, ref S[1568]), ref S[1569])) * k_321)));
_ = J.Set(J.Get(n_317, N.pos, ref S[1579]), N.z, ref S[1580], (J.Zn(J.Get(self, N.wellAt, ref S[1573]), ref S[1574]) + ((J.Zn(J.Get(n_317, N.pos, ref S[1575]), ref S[1576]) - J.Zn(J.Get(self, N.wellAt, ref S[1577]), ref S[1578])) * k_321)));
_ = J.Set(n_317, N.sp, ref S[1582], Lib.Min(J.N(J.Get(n_317, N.sp, ref S[1581])), 1d));
_ = J.M(self, N.once, ref S[1583], "stop", "nettie", "The house won't go any further, and I don't blame it. Wait, look. There's somebody sitting by the well.", 7d);
}
{ Arr t96 = J.It(J.Get(self, N.th, ref S[1584])); for (int it96 = 0; it96 < t96.n; it96++) { Val q_322 = t96.a[it96];
{ if ((((J.T(J.Get(q_322, N.on, ref S[1585])) && (Lib.Hypot((J.Xn(J.Get(q_322, N.p, ref S[1594]), ref S[1595]) - J.Xn(J.Get(n_317, N.pos, ref S[1596]), ref S[1597])), (J.Zn(J.Get(q_322, N.p, ref S[1598]), ref S[1599]) - J.Zn(J.Get(n_317, N.pos, ref S[1600]), ref S[1601]))) < 3.6d)) && J.Eq(J.Get(n_317, N.air, ref S[1602]), (Val)(false))) && (J.N(J.Get(n_317, N.sp, ref S[1604])) > 8d))) { _ = J.M(self, N.breakThorn, ref S[1605], q_322);
_ = J.Set(n_317, N.sp, ref S[1607], (J.N(J.Get(n_317, N.sp, ref S[1606])) * 0.6d));
}
} } }
bool near_320(double x_323, double z_324, double r_325) => (Lib.Hypot(((J.Xn(J.Get(n_317, N.pos, ref S[1614]), ref S[1615]) - J.Xn(M_world.HOLL_123, ref S[1616])) - x_323), ((J.Zn(J.Get(n_317, N.pos, ref S[1617]), ref S[1618]) - J.Zn(M_world.HOLL_123, ref S[1619])) - z_324)) < r_325);
if (near_320((-44d), (-18d), 11d)) { _ = J.M(self, N.once, ref S[1620], "lan", "nettie", "That's Juniper's lantern. She's kept it so clean and shiny, but there's nothing in it.", 5d);
}
if (near_320(38d, (-10d), 11d)) { _ = J.M(self, N.once, ref S[1621], "sca", "nettie", "Her scarf! She must be freezing!", 4d);
}
if (near_320(0d, (-40d), 12d)) { _ = J.M(self, N.once, ref S[1622], "grate", "nettie", "She knocked on every door in this street and left a little bit of fire in every fireplace. Then there wasn't any left for her.", 7d);
}
}
if (((J.T(J.Get(n_317, N.lit, ref S[1623])) && !J.T(J.Get(J.Get(self, N.said, ref S[1624]), N.guests, ref S[1625]))) && (d_318 < 60d))) { _ = J.Set(J.Get(self, N.said, ref S[1627]), N.guests, ref S[1628], 1d);
{ Arr t98 = J.It(CAME_33); for (int it98 = 0; it98 < t98.n; it98++) { Val id_326 = J.At(t98.a[it98], 0d);
Val x_327 = J.At(t98.a[it98], 1d);
Val z_328 = J.At(t98.a[it98], 2d);
{ Val a_329 = J.New((Val)M_kin.Actor_21, id_326, at_27((Val)(((J.Xn(J.Get(M_world.HOLL_123, N.well, ref S[1629]), ref S[1630]) + 0.9d) + (J.N(x_327) * 1.3d))), (Val)(((J.Zn(J.Get(M_world.HOLL_123, N.well, ref S[1631]), ref S[1632]) - 5d) - (J.N(z_328) * 1.1d))), 0d), J.Get(G_314, N.scene, ref S[1633]), "holl");
_ = J.M(a_329, N.stand, ref S[1634]);
_ = J.M(M_world.colliders_153, N.splice, ref S[1635], J.M(M_world.colliders_153, N.indexOf, ref S[1636], J.Get(a_329, N.col, ref S[1637])), 1d);
_ = J.Set(a_329, N.col, ref S[1638], Val.Null);
_ = J.Set(J.Get(a_329, N.model, ref S[1640]), N.visible, ref S[1641], false);
Val l_330 = M_fx.glowSprite_24((Val)(16763000d), 1.6d, 0.9d);
_ = J.M(J.Get(l_330, N.position, ref S[1642]), N.set, ref S[1643], 0.5d, 1.3d, 0.5d);
_ = J.M(J.Get(a_329, N.model, ref S[1644]), N.add, ref S[1645], l_330);
_ = J.M(J.Get(self, N.guests, ref S[1646]), N.push, ref S[1647], a_329);
} } }
}
if (((((J.N(J.M(J.Get(J.Get(J.Get(self, N.a, ref S[1653]), N.juniper, ref S[1654]), N.pos, ref S[1655]), N.distanceTo, ref S[1656], J.Get(pl_316, N.pos, ref S[1657]))) < 3.4d) && J.T(J.Get(pl_316, N.grounded, ref S[1658]))) && !J.T(J.Get(self, N.met, ref S[1659]))) && !J.T(J.Get(G_314, N.hang, ref S[1660])))) { _ = J.M(self, N.meet, ref S[1661]);
}
return default(Val);
}
public static Val Hollin_34_at(Val self, Val who_331) { return (J.T(out Val t100, (J.NN(out Val t101, J.GetK(J.Get(self, N.a, ref S[1662]), who_331)) ? J.Get(t101, N.pos, ref S[1663]) : default(Val))) ? t100 : (J.NN(out Val t103, J.Get(self, N.guests, ref S[1664])) && J.NN(out Val t102, J.M(t103, N.find, ref S[1665], J.F1((_56, q_332) => (Val)(J.Eq(J.Get(q_332, N.id, ref S[1666]), who_331))))) ? J.Get(t102, N.pos, ref S[1667]) : default(Val)));
}
public static Val Hollin_34_meet(Val self) { Val G_333 = default(Val);
Val j_334 = default(Val);
G_333 = J.Get(self, N.G, ref S[1668]);
j_334 = J.Get(J.Get(self, N.a, ref S[1669]), N.juniper, ref S[1670]);
_ = J.Set(self, N.met, ref S[1671], true);
_ = J.Set(self, N.breath, ref S[1672], 1d);
{ Arr t104 = J.It(J.Get(self, N.hands, ref S[1673])); for (int it104 = 0; it104 < t104.n; it104++) { Val h_336 = t104.a[it104];
{ _ = J.Set(h_336, N.on, ref S[1674], Val.Null);
} } }
Val come_335() { _ = J.Set(J.Get(self, N.camp, ref S[1676]), N.lit, ref S[1677], true);
_ = J.M(J.Get(self, N.guests, ref S[1678]), N.forEach, ref S[1679], J.F2((_59, q_337, i_338) => { Val to_339 = default(Val);
_ = J.Set(J.Get(q_337, N.model, ref S[1681]), N.visible, ref S[1682], true);
to_339 = J.M(J.Get(q_337, N.pos, ref S[1683]), N.clone, ref S[1684]);
Val w_340 = J.M(J.M(J.M(v_22, N.subVectors, ref S[1685], to_339, J.Get(self, N.wellAt, ref S[1686])), N.setY, ref S[1687], 0d), N.normalize, ref S[1688]);
_ = J.M(J.Get(q_337, N.pos, ref S[1689]), N.addScaledVector, ref S[1690], w_340, J.Add((Val)(9d), i_338));
_ = J.Set(q_337, N.yaw, ref S[1693], Lib.Atan2((-J.Xn(w_340, ref S[1691])), (-J.Zn(w_340, ref S[1692]))));
_ = J.M(q_337, N.fly, ref S[1694], to_339, (1.5d + (J.N(i_338) * 0.3d)), 0d, J.F0((_60) => { _ = J.Set(q_337, N.yaw, ref S[1701], Lib.Atan2((J.Xn(J.Get(j_334, N.pos, ref S[1695]), ref S[1696]) - J.Xn(to_339, ref S[1697])), (J.Zn(J.Get(j_334, N.pos, ref S[1698]), ref S[1699]) - J.Zn(to_339, ref S[1700]))));
return default(Val);
}));
_ = J.M(q_337, N.play, ref S[1702], "Walking_A");
return default(Val);
}));
_ = M_audio.sfx_20((Val)("chime"), 1d);
return default(Val);
}
_ = J.M(J.Get(G_333, N.story, ref S[1703]), N.scene, ref S[1704], J.A(J.A("juniper", "Oh! You've got a light.", "It's a lovely one. Is anybody else awake? I tried shouting, but nobody answered.")), J.F0((_61) => { _ = come_335();
_ = Lib.setTimeout(J.F0((_62) => J.M(J.Get(G_333, N.story, ref S[1705]), N.scene, ref S[1706], J.A(J.A("bram", "We're all awake, thanks to you! You gave me half of your ember when I was stuck up that tower. I've never forgotten it."), J.A("linnet", "I found one! That's one more person! I've been waiting for weeks to count you!"), J.A("juniper", "I'm sorry, I haven't got any left to give you. I did look."), J.A("wren", "That's all right, dear. This time we've brought some for you."), J.A("agnes", "Juniper! Where's your coat?"), J.A("juniper", "Mum."), J.A("agnes", "Hi, Mum. Come and sit down.")), J.F0((_63) => J.M(self, N.opened, ref S[1707])))), 1900d);
return default(Val);
}));
return default(Val);
}
public static Val Hollin_34_opened(Val self) { Val G_341 = J.Get(self, N.G, ref S[1708]);
Val j_342 = J.Get(J.Get(self, N.a, ref S[1709]), N.juniper, ref S[1710]);
_ = J.M(self, N.wake, ref S[1711]);
_ = J.M(J.Get(G_341, N.ui, ref S[1712]), N.banner, ref S[1713], "There was plenty for everyone", "Hollin End", "The houses are home");
{ Arr t107 = J.It(J.Get(self, N.lamps, ref S[1714])); for (int it107 = 0; it107 < t107.n; it107++) { Val l_343 = t107.a[it107];
{ _ = J.M(l_343, N.kindle, ref S[1715]);
} } }
{ Arr t108 = J.It(J.Get(self, N.th, ref S[1716])); for (int it108 = 0; it108 < t108.n; it108++) { Val q_344 = t108.a[it108];
{ _ = J.M(self, N.breakThorn, ref S[1717], q_344);
} } }
_ = J.M(J.Get(self, N.houses, ref S[1718]), N.forEach, ref S[1719], J.F1((_65, h_345) => { _ = J.Set(h_345, N.lit, ref S[1720], 1d);
return default(Val);
}));
_ = J.Set(self, N.met, ref S[1721], false);
_ = M_fx.burst_22(J.Get(j_342, N.pos, ref S[1722]), J.O(L11, 120d, 16767120d, 9d, 1.8d, 0.6d, 5d));
_ = J.Set(j_342, N.rest, ref S[1723], Val.Null);
_ = J.M(j_342, N.stand, ref S[1724], J.M(J.Get(j_342, N.pos, ref S[1725]), N.clone, ref S[1726]));
_ = J.M(j_342, N.play, ref S[1727], "Cheer", true);
{ Arr t109 = J.It(J.Get(self, N.guests, ref S[1728])); for (int it109 = 0; it109 < t109.n; it109++) { Val q_346 = t109.a[it109];
{ _ = J.M(q_346, N.play, ref S[1729], "Cheer", true);
} } }
_ = J.M(self, N.win, ref S[1730], "juniper", at_27((Val)((J.Xn(J.Get(M_world.HOLL_123, N.well, ref S[1731]), ref S[1732]) + 8d)), (Val)((J.Zn(J.Get(M_world.HOLL_123, N.well, ref S[1733]), ref S[1734]) - 4d)), 0d));
_ = J.Set(self, N.goT, ref S[1735], 60d);
return default(Val);
}
public static Val Hollin_34_lines(Val self, Val id_347) { Val S_348 = J.Get(self, N.S, ref S[1736]);
Val n_349 = J.Get(self, N.nine, ref S[1737]);
if (!J.T(J.Get(S_348, N.open, ref S[1738]))) { return J.GetK(J.O(L4, J.M(self, N.pick, ref S[1739], id_347, J.A(J.A("I've delivered letters on this street for forty years, and now the street's got up and walked away.", "I've got a letter here for Number Four, and I can't find Number Four. Yesterday I posted it through a hedge, just to stay in practice."), J.A("Don't walk into that mist. It'll drain all the strength out of you before you're halfway across. You need to be up high, on something with long legs."))), (J.T(J.Get(S_348, N.lit, ref S[1740])) ? J.A("Go on, climb up on the roof! It's quite comfortable once you get used to it.", "I'll be in the kitchen. If we're about to fall over, give me a shout so I can hold on to the plates.") : J.A("Number Nine never left with the other houses. She's got a bad knee, and her fire went out, so she's too cold to move.", "A girl called Juniper lit it for us once, and it burned for nine days. Could you spare a little bit of fire?")), J.A("...")), id_347);
}
return J.GetK(J.O(L4, (J.T(J.M(J.Get(S_348, N.home, ref S[1741]), N.every, ref S[1742], Lib.g_Boolean)) ? J.M(self, N.pick, ref S[1743], id_347, J.A(J.A("Everyone's home, and every house is back in the right order. I've walked up and down the street three times this morning, just because I can."), J.A("If you see a giant thing with our village hall on its head, that's the Landlord. He's not really our landlord. We'd never vote for him."))) : J.A("Now that it's light again, the houses are ready to come home. They just can't remember where they belong.", "Each house has a doormat the same colour as its door. Climb up on a roof, walk the house over to the right mat, and stand still for a moment.")), (J.T(J.Get(S_348, N.privy, ref S[1744])) ? J.M(self, N.pick, ref S[1745], id_347, J.A(J.A("My husband finally came out of there. He's had three breakfasts."), J.A("Number Nine really likes you. She doesn't kneel down like that for just anybody."))) : J.A("The outhouse has run away, and my husband was in it at the time.", "It's too fast to catch straight away, but it does get tired. When it stops, jump on the roof.")), J.M(self, N.pick, ref S[1746], id_347, J.A(J.A("They won't let me lift a finger. I've been given nine blankets so far.", "I can't stop looking at my lantern. Everybody put a little bit of their own fire in it, so it's all different colours."), J.A("Mum says I can stay up as late as I like! I don't think anybody's going to bed tonight."), J.A("Are you going far? You should take a coat. I've learned my lesson about that.")))), id_347);
}
public static Val Hollin_34_board(Val self, Val p_350) { { Arr t110 = J.It(J.Get(self, N.houses, ref S[1747])); for (int it110 = 0; it110 < t110.n; it110++) { Val h_351 = t110.a[it110];
{ if (((((J.N(J.Get(h_351, N.off, ref S[1749])) <= 0d) && (Lib.Hypot((J.Xn(p_350, ref S[1756]) - J.Xn(J.Get(h_351, N.pos, ref S[1757]), ref S[1758])), (J.Zn(p_350, ref S[1759]) - J.Zn(J.Get(h_351, N.pos, ref S[1760]), ref S[1761]))) < 7d)) && (Math.Abs((J.Yn(p_350, ref S[1765]) - J.Yn(J.Get(h_351, N.pos, ref S[1766]), ref S[1767]))) < 4d)) && !((J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[1768]), N.home, ref S[1769]), J.Get(h_351, N.i, ref S[1770]))) && J.T(J.Get(h_351, N.i, ref S[1771]))) && !J.T(J.M(self, N.done, ref S[1772], "street"))))) { if ((J.T(J.Get(h_351, N.i, ref S[1773])) && !J.T(J.Get(J.Get(self, N.S, ref S[1774]), N.open, ref S[1775])))) { continue;
}
if (!J.T(J.Get(h_351, N.lit, ref S[1776]))) { if (J.Eq(J.Get(h_351, N.i, ref S[1777]), (Val)(0d))) { return J.O(L22, "<b>Number Nine.</b> The grate is cold", J.F0((_68) => J.M(J.Get(J.Get(self, N.G, ref S[1778]), N.ui, ref S[1779]), N.hint, ref S[1780], "You hear a creak, but nobody answers.", 3d)));
}
continue;
}
return J.O(L22, string.Concat("<span class=\"btn x\">X</span> Knock on ", J.S(J.Get(J.Get(h_351, N.K, ref S[1781]), N.name, ref S[1782]))), J.F0((_69) => J.M(h_351, N.board, ref S[1783])));
}
} } }
return Val.Null;
}
public static Val Hollin_34_light(Val self) { Val n_352 = J.Get(self, N.nine, ref S[1784]);
if (J.T(J.Get(n_352, N.lit, ref S[1785]))) { return default(Val);
}
_ = J.Set(n_352, N.lit, ref S[1786], 1d);
_ = J.Set(J.Get(self, N.S, ref S[1788]), N.lit, ref S[1789], 1d);
_ = M_audio.sfx_20((Val)("ember"), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.M(n_352, N.chimney, ref S[1790], v2_23), J.O(L11, 60d, 16756816d, 7d, 1.2d, 0.6d, 5d));
_ = J.M(J.Get(self, N.G, ref S[1791]), N.shake, ref S[1792], 0.3d);
_ = J.M(self, N.once, ref S[1793], "lit", "nettie", "Oh, that's lovely and warm! Hold on, is the house standing up? It's standing up!", 5d);
_ = J.M(J.Get(self, N.G, ref S[1794]), N.save, ref S[1795]);
return default(Val);
}
public static Val Hollin_34_fireAt(Val self, Val p_353, Val r_354) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1796]), N.level, ref S[1797]), (Val)("holl"))) { return (Val)(false);
}
Val n_355 = J.Get(self, N.nine, ref S[1798]);
bool hit_356 = false;
if (((!J.T(J.Get(n_355, N.lit, ref S[1799])) && (Lib.Hypot((J.Xn(p_353, ref S[1806]) - J.Xn(J.Get(n_355, N.pos, ref S[1807]), ref S[1808])), (J.Zn(p_353, ref S[1809]) - J.Zn(J.Get(n_355, N.pos, ref S[1810]), ref S[1811]))) < J.N(J.Add(r_354, (Val)(3.2d))))) && (Math.Abs(((J.Yn(p_353, ref S[1815]) - J.Yn(J.Get(n_355, N.pos, ref S[1816]), ref S[1817])) - 3d)) < 5.5d))) { _ = J.M(self, N.light, ref S[1818]);
return (Val)(true);
}
{ Arr t112 = J.It(J.Get(self, N.lamps, ref S[1819])); for (int it112 = 0; it112 < t112.n; it112++) { Val l_357 = t112.a[it112];
{ if ((((!J.T(J.Get(l_357, N.lit, ref S[1820])) && (Lib.Hypot((J.Xn(p_353, ref S[1827]) - J.Xn(J.Get(l_357, N.pos, ref S[1828]), ref S[1829])), (J.Zn(p_353, ref S[1830]) - J.Zn(J.Get(l_357, N.pos, ref S[1831]), ref S[1832]))) < J.N(J.Add(r_354, (Val)(1d))))) && (J.Yn(p_353, ref S[1836]) > J.Yn(J.Get(l_357, N.@base, ref S[1837]), ref S[1838]))) && (J.Yn(p_353, ref S[1842]) < (J.Yn(J.Get(l_357, N.pos, ref S[1843]), ref S[1844]) + 1.6d)))) { _ = J.M(l_357, N.kindle, ref S[1845]);
_ = (hit_356 = true);
_ = M_audio.sfx_20((Val)("ember"), 1d);
_ = M_fx.burst_22(J.Get(l_357, N.pos, ref S[1846]), J.O(L12, 26d, 16756816d, 4d, 0.7d, 0.5d));
}
} } }
{ Arr t113 = J.It(J.Get(self, N.th, ref S[1847])); for (int it113 = 0; it113 < t113.n; it113++) { Val q_358 = t113.a[it113];
{ if (((J.T(J.Get(q_358, N.on, ref S[1848])) && (Lib.Hypot((J.Xn(p_353, ref S[1855]) - J.Xn(J.Get(q_358, N.p, ref S[1856]), ref S[1857])), (J.Zn(p_353, ref S[1858]) - J.Zn(J.Get(q_358, N.p, ref S[1859]), ref S[1860]))) < J.N(J.Add(r_354, (Val)(1.6d))))) && (J.Yn(p_353, ref S[1864]) < (J.Yn(J.Get(q_358, N.p, ref S[1865]), ref S[1866]) + 6d)))) { _ = J.M(self, N.breakThorn, ref S[1867], q_358);
_ = (hit_356 = true);
}
} } }
{ Arr t114 = J.It(J.Get(self, N.hands, ref S[1868])); for (int it114 = 0; it114 < t114.n; it114++) { Val h_359 = t114.a[it114];
{ if ((((J.N(J.Get(h_359, N.k, ref S[1870])) > 0.4d) && !J.T(J.Get(h_359, N.on, ref S[1871]))) && (Lib.Hypot((J.Xn(p_353, ref S[1878]) - J.Xn(J.Get(h_359, N.p, ref S[1879]), ref S[1880])), (J.Zn(p_353, ref S[1881]) - J.Zn(J.Get(h_359, N.p, ref S[1882]), ref S[1883]))) < J.N(J.Add(r_354, (Val)(1.4d)))))) { _ = J.Set(h_359, N.cd, ref S[1884], 7d);
_ = (hit_356 = true);
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_fx.burst_22(J.Get(J.Get(h_359, N.o, ref S[1885]), N.position, ref S[1886]), J.O(L12, 24d, 9399551d, 7d, 0.6d, 0.5d));
}
} } }
if (J.T(J.M(self, N.ballHit, ref S[1887], p_353))) { _ = J.M(self, N.hitAt, ref S[1888], p_353, 1d, 1d);
_ = (hit_356 = true);
}
return (Val)(hit_356);
}
public static Val Hollin_34_targets(Val self, Val consider_360, Val fire_361) { if ((!J.Eq(J.Get(J.Get(self, N.G, ref S[1889]), N.level, ref S[1890]), (Val)("holl")) || !J.T(fire_361))) { return default(Val);
}
Val n_362 = J.Get(self, N.nine, ref S[1891]);
if (!J.T(J.Get(n_362, N.lit, ref S[1892]))) { _ = J.C(consider_360, (Val)new Three.Vector3(J.X(J.Get(n_362, N.pos, ref S[1893]), ref S[1894]), (J.Yn(J.Get(n_362, N.pos, ref S[1895]), ref S[1896]) + 2.4d), (J.Zn(J.Get(n_362, N.pos, ref S[1897]), ref S[1898]) + 2d)), 0.25d);
}
{ Arr t115 = J.It(J.Get(self, N.lamps, ref S[1899])); for (int it115 = 0; it115 < t115.n; it115++) { Val l_363 = t115.a[it115];
{ if (!J.T(J.Get(l_363, N.lit, ref S[1900]))) { _ = J.C(consider_360, J.Get(l_363, N.pos, ref S[1901]), 0.3d);
}
} } }
{ Arr t116 = J.It(J.Get(self, N.hands, ref S[1902])); for (int it116 = 0; it116 < t116.n; it116++) { Val h_364 = t116.a[it116];
{ if ((J.N(J.Get(h_364, N.k, ref S[1904])) > 0.4d)) { _ = J.C(consider_360, J.M(J.M(J.Get(J.Get(h_364, N.o, ref S[1905]), N.position, ref S[1906]), N.clone, ref S[1907]), N.add, ref S[1908], (Val)new Three.Vector3(0d, 2d, 0d)), 0.15d);
}
} } }
if (J.T(J.Get(self, N.boss, ref S[1909]))) { _ = J.C(consider_360, J.M(J.M(v2_23, N.set, ref S[1910], J.X(J.Get(J.Get(self, N.lo, ref S[1911]), N.p, ref S[1912]), ref S[1913]), (J.Yn(J.Get(J.Get(self, N.lo, ref S[1914]), N.p, ref S[1915]), ref S[1916]) + 5d), J.Z(J.Get(J.Get(self, N.lo, ref S[1917]), N.p, ref S[1918]), ref S[1919])), N.clone, ref S[1920]), 0.2d);
}
return default(Val);
}
public static Val Hollin_34_cast(Val self, Val kind_365) { return (J.T(out Val t117, (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[1921]), N.level, ref S[1922]), (Val)("holl")))) ? J.M(J.Get(self, N.houses, ref S[1923]), N.some, ref S[1924], J.F1((_74, h_366) => J.M(h_366, N.cast, ref S[1925], kind_365))) : t117);
}
public static Val Hollin_34_pound(Val self, Val p_367) { _ = J.M(self, N.hitAt, ref S[1926], p_367, 1d, 1d, true);
return default(Val);
}
public static Val Hollin_34_lights(Val self) { return (Val)J.A0().AddAll(J.Get(self, N.lamps, ref S[1927])).Add(J.Get(self, N.camp, ref S[1928]));
}
public static Val Hollin_34_next(Val self) { Val S_368 = default(Val);
S_368 = J.Get(self, N.S, ref S[1929]);
if (!J.T(J.Get(S_368, N.lit, ref S[1930]))) { return J.O(L23, "Light the grate at Number Nine", J.Get(J.Get(self, N.nine, ref S[1931]), N.pos, ref S[1932]), "holl");
}
if (!J.T(J.Get(S_368, N.open, ref S[1933]))) { return J.O(L23, "Cross the mist", J.Get(self, N.wellAt, ref S[1934]), "holl");
}
if (!J.T(J.Get(S_368, N.land, ref S[1935]))) { return J.O(L23, "Something out in the mist is wearing the village hall", J.Get(J.Get(self, N.lo, ref S[1936]), N.p, ref S[1937]), "holl");
}
Val h_369 = J.M(J.Get(self, N.houses, ref S[1938]), N.find, ref S[1939], J.F1((_78, q_370) => (Val)(!J.T(J.GetK(J.Get(S_368, N.home, ref S[1940]), J.Get(q_370, N.i, ref S[1941]))))));
if (J.T(h_369)) { return J.O(L23, "Walk the houses home", J.Get(h_369, N.pos, ref S[1942]), "holl");
}
if (!J.T(J.Get(S_368, N.privy, ref S[1943]))) { return J.O(L23, "Catch the outhouse", J.Get(J.Get(self, N.pr, ref S[1944]), N.p, ref S[1945]), "holl");
}
return Val.Null;
}
public static Val Hollin_34_update(Val self, Val dt_371) { Val G_372 = J.Get(self, N.G, ref S[1946]);
Val S_373 = J.Get(self, N.S, ref S[1947]);
Val pl_374 = J.Get(G_372, N.player, ref S[1948]);
if (!J.T(J.M(self, N.tick, ref S[1949], dt_371))) { { Arr t118 = J.It(J.Get(self, N.houses, ref S[1950])); for (int it118 = 0; it118 < t118.n; it118++) { Val h_375 = t118.a[it118];
{ if (J.T(J.Get(h_375, N.on, ref S[1951]))) { _ = J.M(h_375, N.leave, ref S[1952], false);
}
} } }
_ = J.Set(J.Get(J.Get(self, N.dark, ref S[1955]), N.style, ref S[1956]), N.opacity, ref S[1957], 0d);
return default(Val);
}
if (!J.Eq(J.Get(G_372, N.level, ref S[1958]), (Val)("holl"))) { _ = J.Set(J.Get(J.Get(self, N.dark, ref S[1961]), N.style, ref S[1962]), N.opacity, ref S[1963], 0d);
return default(Val);
}
{ Arr t121 = J.It(J.Get(self, N.houses, ref S[1964])); for (int it121 = 0; it121 < t121.n; it121++) { Val h_376 = t121.a[it121];
{ if (((J.Eq(J.Get(h_376, N.i, ref S[1965]), (Val)(0d)) && !J.T(J.Get(S_373, N.open, ref S[1966]))) && !J.T(J.Get(h_376, N.lit, ref S[1967])))) { _ = J.Set(h_376, N.want, ref S[1968], 0d);
} else if (((J.T(J.Get(h_376, N.lit, ref S[1969])) && !J.T(J.Get(h_376, N.on, ref S[1970]))) && !J.T(J.GetK(J.Get(S_373, N.home, ref S[1971]), J.Get(h_376, N.i, ref S[1972]))))) { _ = J.Set(h_376, N.want, ref S[1989], ((Lib.Hypot((J.Xn(J.Get(h_376, N.pos, ref S[1981]), ref S[1982]) - J.Xn(J.Get(pl_374, N.pos, ref S[1983]), ref S[1984])), (J.Zn(J.Get(h_376, N.pos, ref S[1985]), ref S[1986]) - J.Zn(J.Get(pl_374, N.pos, ref S[1987]), ref S[1988]))) < 11d) ? 0.12d : 1d));
} else if ((J.T(J.GetK(J.Get(S_373, N.home, ref S[1990]), J.Get(h_376, N.i, ref S[1991]))) && !J.T(J.Get(h_376, N.on, ref S[1992])))) { _ = J.Set(h_376, N.want, ref S[1993], 0d);
}


_ = J.M(h_376, N.update, ref S[1994], dt_371);
} } }
{ Arr t122 = J.It(J.Get(self, N.houses, ref S[1995])); for (int it122 = 0; it122 < t122.n; it122++) { Val h_377 = t122.a[it122];
{ _ = J.M(self, N.settle, ref S[1996], h_377, dt_371);
} } }
_ = J.M(self, N.find, ref S[1997], dt_371);
_ = J.M(self, N.mist, ref S[1998], dt_371);
_ = J.M(self, N.grab, ref S[1999], dt_371);
_ = J.M(self, N.land, ref S[2000], dt_371);
_ = J.M(self, N.privy, ref S[2001], dt_371);
{ Arr t123 = J.It(J.Get(self, N.lamps, ref S[2002])); for (int it123 = 0; it123 < t123.n; it123++) { Val l_378 = t123.a[it123];
{ _ = J.M(J.Get(J.Get(J.Get(l_378, N.m, ref S[2003]), N.material, ref S[2004]), N.color, ref S[2005]), N.set, ref S[2006], (J.T(J.Get(l_378, N.lit, ref S[2007])) ? 16767120d : 2763318d));
_ = J.M(J.Get(J.Get(l_378, N.g, ref S[2008]), N.scale, ref S[2009]), N.setScalar, ref S[2010], (J.T(J.Get(l_378, N.lit, ref S[2011])) ? (4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2012])) * 7d)) * 0.2d)) : 0.01d));
} } }
{ Arr t124 = J.It(J.Get(self, N.guests, ref S[2013])); for (int it124 = 0; it124 < t124.n; it124++) { Val q_379 = t124.a[it124];
{ if (J.T(J.Get(J.Get(q_379, N.model, ref S[2014]), N.visible, ref S[2015]))) { _ = J.M(q_379, N.update, ref S[2016], dt_371, G_372);
if ((!J.T(J.Get(q_379, N.move, ref S[2017])) && J.Eq((J.NN(out Val t125, J.Get(q_379, N.now, ref S[2018])) ? J.Get(J.M(t125, N.getClip, ref S[2019]), N.name, ref S[2020]) : default(Val)), (Val)("Walking_A")))) { _ = J.M(q_379, N.play, ref S[2021], "Idle");
}
}
} } }
if ((((J.N(J.Get(self, N.goT, ref S[2023])) > 0d) && (Lib.Hypot((J.Xn(J.Get(pl_374, N.pos, ref S[2032]), ref S[2033]) - J.Xn(J.Get(self, N.wellAt, ref S[2034]), ref S[2035])), (J.Zn(J.Get(pl_374, N.pos, ref S[2036]), ref S[2037]) - J.Zn(J.Get(self, N.wellAt, ref S[2038]), ref S[2039]))) > 45d)) && !J.T(J.Get(J.Get(G_372, N.story, ref S[2040]), N.playing, ref S[2041])))) { _ = J.Set(self, N.goT, ref S[2042], 0d);
_ = J.Set(J.Get(self, N.camp, ref S[2044]), N.lit, ref S[2045], false);
{ Arr t127 = J.It(J.Get(self, N.guests, ref S[2046])); for (int it127 = 0; it127 < t127.n; it127++) { Val q_380 = t127.a[it127];
{ _ = J.Set(J.Get(q_380, N.model, ref S[2048]), N.visible, ref S[2049], false);
} } }
_ = J.M(self, N.sitHome, ref S[2050]);
}
if ((((!J.T(J.Get(J.Get(self, N.said, ref S[2051]), N.hi, ref S[2052])) && !J.T(J.Get(S_373, N.lit, ref S[2053]))) && (Lib.Hypot((J.Xn(J.Get(pl_374, N.pos, ref S[2064]), ref S[2065]) - J.Xn(J.Get(J.Get(self, N.spot, ref S[2066]), N.tibbs, ref S[2067]), ref S[2068])), (J.Zn(J.Get(pl_374, N.pos, ref S[2069]), ref S[2070]) - J.Zn(J.Get(J.Get(self, N.spot, ref S[2071]), N.tibbs, ref S[2072]), ref S[2073]))) < 22d)) && J.T(J.Get(pl_374, N.grounded, ref S[2074])))) { _ = J.M(self, N.once, ref S[2075], "hi", "tibbs", "Careful on that step! It's all that's left of my house!", 4d);
}
return default(Val);
}
public static double wrap_25(double a_35) => Lib.Atan2(Lib.Sin(a_35), Lib.Cos(a_35));
public static Val rng_26(double s_36) => J.F0((_82) => (Val)(((s_36 = ((s_36 * 16807d) % 2147483647d)) / 2147483647d)));
public static Val at_27(Val x_37, Val z_38, double up_39) => (Val)new Three.Vector3(J.Add(J.X(M_world.HOLL_123, ref S[2076]), x_37), ((J.Yn(M_world.HOLL_123, ref S[2077]) + M_world.hollH_124(x_37, z_38)) + up_39), J.Add(J.Z(M_world.HOLL_123, ref S[2078]), z_38));
}
}

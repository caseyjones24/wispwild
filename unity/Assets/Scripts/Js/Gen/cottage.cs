// Written by unity/tools/translate from src/cottage.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_cottage {
static readonly Site[] S = new Site[182];
static readonly Lit L0 = new Lit(N.col, N.roof);
static readonly Lit L1 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L2 = new Lit(N.a, N.b, N.w, N.hall);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L5 = new Lit(N.depth, N.bevelEnabled);
static readonly Lit L6 = new Lit(N.color);
static readonly Lit L7 = new Lit(N.g, N.wm, N.cx);
public static double EAVE_12;
public static double RIDGE_13;
public static double W2_14;
public static double L2_15;
public static double OVER_16;
public static double K_19;
public static double TURN_20;
public static readonly Cls SableHouse_21 = new Cls("SableHouse");
static Arr kept49;
static Arr kept50;
static Arr kept51;
static Arr kept52;
static Arr kept53;
static Arr kept54;
static Arr kept55;
static Arr kept56;
static Arr kept57;
static Arr kept58;
static Arr kept59;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; EAVE_12 = default(double); RIDGE_13 = default(double); W2_14 = default(double); L2_15 = default(double); OVER_16 = default(double); K_19 = default(double); TURN_20 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_beasts.Init();
M_world.Init();
M_fx.Init();
Main();
}
static Val Main() { Val self = default(Val);
EAVE_12 = 2.95d;
RIDGE_13 = 6.5d;
W2_14 = 3.4d;
L2_15 = 4.6d;
OVER_16 = 0.85d;
K_19 = 0.85d;
TURN_20 = (-0.7d);
SableHouse_21.Setup(default(Val));
SableHouse_21.ctor = (Fn)J.F2(SableHouse_21_ctor).o;
return default(Val);
}
public static Val SableHouse_21_ctor(Val self, Val G_79, Val clay_80) { Val M_84 = default(Val);
double slope_86 = default(double);
double hx_88 = default(double);
double hz_89 = default(double);
double hy_90 = default(double);
Val A_94 = default(Val);
Val B_95 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_79);
Val p_81 = J.Set(self, N.p, ref S[1], M_world.P_147((Val)("home"), 8.2d, (-7.6d), 0d));
Val t1 = cottageMesh_18(J.O(L0, 14997700d, 11043902d), (Val)(5d), clay_80);
Val g_82 = J.Get(t1, N.g, ref S[2]);
Val wm_83 = J.Get(t1, N.wm, ref S[3]);
_ = J.M(J.Get(g_82, N.position, ref S[4]), N.copy, ref S[5], p_81);
_ = J.Set(J.Get(g_82, N.rotation, ref S[7]), N.y, ref S[8], TURN_20);
_ = J.M(J.Get(g_82, N.scale, ref S[9]), N.setScalar, ref S[10], K_19);
_ = J.Set(J.Get(g_82, N.userData, ref S[12]), N.level, ref S[13], "home");
_ = J.M(J.Get(G_79, N.scene, ref S[14]), N.add, ref S[15], g_82);
_ = J.M(J.Get(wm_83, N.color, ref S[16]), N.set, ref S[17], 9071156d);
M_84 = J.M(J.M(J.M((Val)new Three.Matrix4(), N.makeRotationY, ref S[18], TURN_20), N.scale, ref S[19], (Val)new Three.Vector3(K_19, K_19, K_19)), N.setPosition, ref S[20], p_81);
_ = J.Set(self, N.w, ref S[22], J.F3((_2, x_101, y_102, z_103) => J.M((Val)new Three.Vector3(x_101, y_102, z_103), N.applyMatrix4, ref S[21], M_84)));
Val w_85 = J.Get(self, N.w, ref S[23]);
slope_86 = Lib.Atan2((RIDGE_13 - EAVE_12), (W2_14 + OVER_16));
Val s_87 = J.New((Val)M_beasts.Sculpt_13);
hx_88 = (-2.3d);
hz_89 = 2.05d;
hy_90 = ((RIDGE_13 - 0.02d) - (Math.Tan(slope_86) * hz_89));
Val on_91(Val x_104, double z_105, double up_106) => J.A(J.Add((Val)(hx_88), x_104), ((hy_90 - (Lib.Sin(slope_86) * z_105)) + (Lib.Cos(slope_86) * up_106)), ((hz_89 + (Lib.Cos(slope_86) * z_105)) + (Lib.Sin(slope_86) * up_106)));
Val R_92 = rng_11(41d);
Val pit_93 = (Val)new Three.CylinderGeometry(1d, 0.96d, 0.05d, 11d);
_ = J.M(s_87, N.add, ref S[24], pit_93, 1512476d, on_91((Val)(0d), 0d, 0.19d), J.A(slope_86, 0d, 0d), J.A(1.05d, 1d, 0.85d));
{ Arr t4 = (kept49 ??= J.It(J.A((-0.55d), 0.1d, 0.7d))); for (int it4 = 0; it4 < t4.n; it4++) { Val x_107 = t4.a[it4];
{ _ = J.M(s_87, N.add, ref S[25], box_17(0.13d, 0.1d, 1.75d), 8016948d, on_91(x_107, 0d, 0.23d), J.A(slope_86, 0d, 0d));
} } }
{ double k_108 = 0d;
for (; (k_108 < 26d); k_108++) { { double a_109 = ((k_108 / 26d) * 6.283d);
double x_110 = (Lib.Cos(a_109) * 1.05d);
double z_111 = (Lib.Sin(a_109) * 0.86d);
Val q_112 = on_91((Val)((x_110 * 0.98d)), (z_111 * 0.98d), 0.16d);
Val e_113 = on_91((Val)((x_110 * (1.15d + (J.N(J.C(R_92)) * 0.3d)))), (z_111 * (1.15d + (J.N(J.C(R_92)) * 0.3d))), (0.2d + (J.N(J.C(R_92)) * 0.12d)));
_ = J.M(s_87, N.add, ref S[26], M_beasts.tube_10(J.A(q_112, e_113), J.A(0.09d, 0.02d), 5d, 2d, default(Val)), J.At(J.A(13149268d, 11044928d, 12096586d), (k_108 % 3d)));
} } }
{ Arr t5 = (kept50 ??= J.It(J.A(J.A(0.5d, 0.05d), J.A(0.86d, (-0.04d))))); for (int it5 = 0; it5 < t5.n; it5++) { Val x_114 = J.At(t5.a[it5], 0d);
Val t_115 = J.At(t5.a[it5], 1d);
{ _ = J.M(s_87, N.add, ref S[27], box_17(0.32d, 0.07d, 2.1d), 13146716d, on_91(x_114, 0.05d, 0.31d), J.A(slope_86, t_115, 0d));
} } }
A_94 = J.A((-2.95d), 0d, (W2_14 + 2.35d));
B_95 = J.A((-2.95d), (EAVE_12 + 0.75d), (W2_14 + 0.55d));
Val at_96(double k_116, Val x_117) => J.A(J.Add(J.At(A_94, 0d), x_117), J.Add(J.At(A_94, 1d), (Val)(((J.N(J.At(B_95, 1d)) - J.N(J.At(A_94, 1d))) * k_116))), J.Add(J.At(A_94, 2d), (Val)(((J.N(J.At(B_95, 2d)) - J.N(J.At(A_94, 2d))) * k_116))));
{ Arr t6 = (kept51 ??= J.It(J.A(0d, 0.75d))); for (int it6 = 0; it6 < t6.n; it6++) { Val x_118 = t6.a[it6];
{ _ = J.M(s_87, N.add, ref S[28], M_beasts.tube_10(J.A(at_96(0d, x_118), at_96(1d, x_118)), J.A(0.06d, 0.05d), 7d, 2d, default(Val)), 9069632d);
} } }
{ double k_119 = 1d;
for (; (k_119 < 9d); k_119++) { { _ = J.M(s_87, N.add, ref S[29], M_beasts.tube_10(J.A(at_96((k_119 / 9d), (Val)(0d)), at_96((k_119 / 9d), (Val)(0.75d))), J.A(0.035d, 0.035d), 6d, 2d, default(Val)), 11041872d);
} } }
_ = J.M(s_87, N.mesh, ref S[30], clay_80, g_82);
Val T_97 = J.Set(self, N.table, ref S[31], M_world.P_147((Val)("home"), 1.9d, (-3.3d), 0d));
Val t_98 = J.New((Val)M_beasts.Sculpt_13);
Val tg_99 = (Val)new Three.Group();
_ = J.M(t_98, N.add, ref S[32], box_17(2.3d, 0.12d, 1.15d), 10120770d, J.A(0d, 0.82d, 0d));
{ Arr t7 = (kept52 ??= J.It(J.A((-0.95d), 0.95d))); for (int it7 = 0; it7 < t7.n; it7++) { Val x_120 = t7.a[it7];
{ { Arr t8 = (kept53 ??= J.It(J.A((-0.42d), 0.42d))); for (int it8 = 0; it8 < t8.n; it8++) { Val z_121 = t8.a[it8];
{ _ = J.M(t_98, N.add, ref S[33], M_beasts.tube_10(J.A(J.A(x_120, 0d, z_121), J.A((J.N(x_120) * 0.94d), 0.8d, (J.N(z_121) * 0.9d))), J.A(0.07d, 0.06d), 7d, 2d, default(Val)), 6965808d);
} } }
} } }
_ = J.Set(self, N.seats, ref S[34], J.A(J.A((-0.75d), 1d), J.A(0.75d, 1d), J.A(0d, (-1.05d))));
{ Arr t9 = J.It(J.Get(self, N.seats, ref S[35])); for (int it9 = 0; it9 < t9.n; it9++) { Val x_122 = J.At(t9.a[it9], 0d);
Val z_123 = J.At(t9.a[it9], 1d);
{ _ = J.M(t_98, N.add, ref S[36], M_beasts.lathe_11(J.A(J.A(0.27d, 0.42d), J.A(0.29d, 0.47d), J.A(0.02d, 0.5d)), Val.Null, 14d), 9069632d, J.A(x_122, 0d, z_123));
{ double k_126 = 0d;
for (; (k_126 < 3d); k_126++) { { Val a_127 = J.Add((Val)((k_126 * 2.09d)), x_122);
_ = J.M(t_98, N.add, ref S[37], M_beasts.tube_10(J.A(J.A(J.Add(x_122, (Val)((Lib.Cos(J.N(a_127)) * 0.24d))), 0d, J.Add(z_123, (Val)((Lib.Sin(J.N(a_127)) * 0.24d)))), J.A(J.Add(x_122, (Val)((Lib.Cos(J.N(a_127)) * 0.13d))), 0.44d, J.Add(z_123, (Val)((Lib.Sin(J.N(a_127)) * 0.13d))))), J.A(0.04d, 0.04d), 6d, 2d, default(Val)), 6965808d);
} } }
double bx_124 = (J.N(x_122) * 0.95d);
double bz_125 = (J.N(z_123) * 0.32d);
_ = J.M(t_98, N.add, ref S[38], M_beasts.lathe_11(J.A(J.A(0.1d, 0d), J.A(0.2d, 0.1d), J.A(0.23d, 0.16d), J.A(0.2d, 0.15d), J.A(0.02d, 0.1d)), Val.Null, 16d), 12110032d, J.A(bx_124, 0.88d, bz_125));
_ = J.M(t_98, N.add, ref S[39], M_beasts.tube_10(J.A(J.A((bx_124 + 0.05d), 1d, bz_125), J.A((bx_124 + 0.3d), 1.1d, (bz_125 + 0.08d))), J.A(0.025d, 0.018d), 5d, 2d, default(Val)), 9069632d);
} } }
_ = J.M(t_98, N.add, ref S[40], M_beasts.egg_8(0.26d, 0.15d, 0.17d, Val.Null, 14d, default(Val)), 13144138d, J.A(0.05d, 0.96d, 0.02d));
_ = J.M(t_98, N.mesh, ref S[41], clay_80, tg_99);
_ = J.M(J.Get(tg_99, N.position, ref S[42]), N.copy, ref S[43], T_97);
_ = J.Set(J.Get(tg_99, N.rotation, ref S[45]), N.y, ref S[46], 0.35d);
_ = J.Set(J.Get(tg_99, N.userData, ref S[48]), N.level, ref S[49], "home");
_ = J.M(J.Get(G_79, N.scene, ref S[50]), N.add, ref S[51], tg_99);
_ = J.M(M_world.colliders_154, N.push, ref S[52], J.O(L1, J.X(T_97, ref S[53]), J.Z(T_97, ref S[54]), 0.95d, (J.Yn(T_97, ref S[55]) + 0.9d)));
{ Arr t12 = (kept54 ??= J.It(J.A((-1d), 1d))); for (int it12 = 0; it12 < t12.n; it12++) { Val e_128 = t12.a[it12];
{ _ = J.M(M_world.ramps_155, N.push, ref S[56], J.O(L2, J.C(w_85, 0d, (EAVE_12 + 0.12d), (J.N(e_128) * (W2_14 + OVER_16))), J.C(w_85, 0d, (RIDGE_13 + 0.1d), 0d), ((L2_15 + 0.75d) * K_19), 1d));
} } }
{ Arr t13 = (kept55 ??= J.It(J.A((-2.9d), 0d, 2.9d))); for (int it13 = 0; it13 < t13.n; it13++) { Val x_129 = t13.a[it13];
{ { Arr t14 = (kept56 ??= J.It(J.A((-1.5d), 1.5d))); for (int it14 = 0; it14 < t14.n; it14++) { Val z_130 = t14.a[it14];
{ Val q_131 = J.C(w_85, x_129, 0d, z_130);
_ = J.M(M_world.colliders_154, N.push, ref S[57], J.O(L1, J.X(q_131, ref S[58]), J.Z(q_131, ref S[59]), (1.9d * K_19), (J.Yn(p_81, ref S[60]) + ((EAVE_12 - 0.35d) * K_19))));
} } }
} } }
{ Val q_132 = J.C(w_85, 2.7d, 0d, 0d);
_ = J.M(M_world.colliders_154, N.push, ref S[61], J.O(L3, J.X(q_132, ref S[62]), J.Z(q_132, ref S[63]), 0.5d, (J.Yn(p_81, ref S[64]) + (8.3d * K_19)), (J.Yn(p_81, ref S[65]) + (4d * K_19))));
}
{ Arr t15 = J.It(J.A(J.A((L2_15 - 0.4d), (W2_14 + 1d), 0.8d, 1.27d), J.A(((-L2_15) + 0.7d), (W2_14 + 1d), 0.9d, 0.8d))); for (int it15 = 0; it15 < t15.n; it15++) { Val x_133 = J.At(t15.a[it15], 0d);
Val z_134 = J.At(t15.a[it15], 1d);
Val r_135 = J.At(t15.a[it15], 2d);
Val y_136 = J.At(t15.a[it15], 3d);
{ Val q_137 = J.C(w_85, x_133, 0d, z_134);
_ = J.M(J.Get(G_79, N.platforms, ref S[66]), N.push, ref S[67], J.O(L4, J.X(q_137, ref S[68]), J.Z(q_137, ref S[69]), (J.N(r_135) * K_19), (J.Yn(p_81, ref S[70]) + (J.N(y_136) * K_19)), (J.Yn(p_81, ref S[71]) - 0.2d), true));
} } }
_ = J.Set(self, N.step, ref S[72], J.C(w_85, 0d, 0.35d, (W2_14 + 1d)));
_ = J.Set(self, N.yard, ref S[73], J.C(w_85, (-0.6d), 0d, (W2_14 + 2.6d)));
_ = J.Set(J.Get(self, N.yard, ref S[80]), N.y, ref S[81], M_world.groundAt_144(J.Xn(J.Get(self, N.yard, ref S[75]), ref S[76]), J.Zn(J.Get(self, N.yard, ref S[77]), ref S[78]), (J.Yn(p_81, ref S[79]) + 3d)));
_ = J.Set(self, N.roof, ref S[82], J.C(w_85, (hx_88 + 1.7d), hy_90, (hz_89 + 0.35d)));
_ = J.Set(J.Get(self, N.roof, ref S[85]), N.y, ref S[86], (J.Yn(p_81, ref S[84]) + (((RIDGE_13 + 0.1d) - (((RIDGE_13 - EAVE_12) / (W2_14 + OVER_16)) * (hz_89 + 0.35d))) * K_19)));
_ = J.Set(self, N.yaw, ref S[87], TURN_20);
Val l_100 = M_fx.glowSprite_24((Val)(16760944d), 2.2d, 0.35d);
_ = J.M(J.Get(l_100, N.position, ref S[88]), N.copy, ref S[89], J.C(w_85, 3.1d, 1.75d, (W2_14 + 0.5d)));
_ = J.Set(J.Get(l_100, N.userData, ref S[91]), N.level, ref S[92], "home");
_ = J.M(J.Get(G_79, N.scene, ref S[93]), N.add, ref S[94], l_100);
_ = J.Set(self, N.win, ref S[95], l_100);
_ = J.Set(self, N.wm, ref S[96], wm_83);
return default(Val);
}
public static Val rng_11(double s_22) => J.F0((_6) => (Val)(((s_22 = ((s_22 * 16807d) % 2147483647d)) / 2147483647d)));
public static Val box_17(double w_23, double h_24, double d_25) { Val g_26 = (Val)new Three.BoxGeometry(2d, 2d, 2d, 3d, 3d, 3d);
Val P_27 = J.Get(J.Get(g_26, N.attributes, ref S[97]), N.position, ref S[98]);
Val N_28 = J.Get(J.Get(g_26, N.attributes, ref S[99]), N.normal, ref S[100]);
Val H_29 = J.A((w_23 / 2d), (h_24 / 2d), (d_25 / 2d));
double c_30 = (Lib.Min(Lib.Min(w_23, h_24), d_25) * 0.18d);
Val q_31 = (Val)new Three.Vector3();
Val i3_32 = J.A(0d, 0d, 0d);
{ double i_33 = 0d;
for (; (i_33 < J.N(J.Get(P_27, N.count, ref S[102]))); i_33++) { { _ = J.M(q_31, N.fromBufferAttribute, ref S[103], P_27, i_33);
Val u_34 = J.A(J.X(q_31, ref S[104]), J.Y(q_31, ref S[105]), J.Z(q_31, ref S[106]));
{ double k_35 = 0d;
for (; (k_35 < 3d); k_35++) { { _ = J.SetK(i3_32, k_35, (Lib.Sign(J.N(J.At(u_34, k_35))) * (J.N(J.At(H_29, k_35)) - c_30)));
} } }
_ = J.M(J.MN(q_31, N.set, ref S[108], J.A0().AddAll(J.M(u_34, N.map, ref S[107], J.F1((_8, e_36) => (Val)(((Math.Abs(J.N(e_36)) > 0.9d) ? Lib.Sign(J.N(e_36)) : 0d)))))), N.normalize, ref S[109]);
_ = J.M(N_28, N.setXYZ, ref S[110], i_33, J.X(q_31, ref S[111]), J.Y(q_31, ref S[112]), J.Z(q_31, ref S[113]));
_ = J.M(P_27, N.setXYZ, ref S[114], i_33, J.Add(J.At(i3_32, 0d), (Val)((J.Xn(q_31, ref S[115]) * c_30))), J.Add(J.At(i3_32, 1d), (Val)((J.Yn(q_31, ref S[116]) * c_30))), J.Add(J.At(i3_32, 2d), (Val)((J.Zn(q_31, ref S[117]) * c_30))));
} } }
return g_26;
}
public static Val cottageMesh_18(Val h_37, Val i_38, Val clay_39) { Val o_43 = default(Val);
Val wall_44 = default(Val);
Val th_48 = default(Val);
Val s_40 = J.New((Val)M_beasts.Sculpt_13);
double T_41 = 6964784d;
Val g_42 = (Val)new Three.Group();
o_43 = (Val)new Three.Color();
wall_44 = (Val)new Three.Color(J.Get(h_37, N.col, ref S[118]));
Val R_45 = rng_11((97d + (J.N(i_38) * 131d)));
_ = J.M(s_40, N.add, ref S[119], box_17(((L2_15 * 2d) + 0.3d), 0.9d, ((W2_14 * 2d) + 0.3d)), J.F1((_10, q_54) => J.M(J.M(o_43, N.set, ref S[120], 10129544d), N.multiplyScalar, ref S[121], (0.85d + ((0.25d * Lib.Sin(J.N(J.Add((Val)((J.Xn(q_54, ref S[122]) * 5d)), i_38)))) * Lib.Sin((J.Zn(q_54, ref S[123]) * 4d)))))), J.A(0d, 0.1d, 0d));
_ = J.M(s_40, N.add, ref S[124], box_17((L2_15 * 2d), (EAVE_12 + 0.4d), (W2_14 * 2d)), J.F1((_11, q_55) => J.M(J.M(o_43, N.copy, ref S[125], wall_44), N.multiplyScalar, ref S[126], (0.9d + (0.12d * ((J.Yn(q_55, ref S[127]) / EAVE_12) + 0.5d))))), J.A(0d, ((EAVE_12 + 0.4d) / 2d), 0d));
{ Arr t19 = (kept57 ??= J.It(J.A((-1d), 1d))); for (int it19 = 0; it19 < t19.n; it19++) { Val e_56 = t19.a[it19];
{ Val tri_57 = (Val)new Three.Shape();
_ = J.M(tri_57, N.moveTo, ref S[128], (-W2_14), 0d);
_ = J.M(tri_57, N.lineTo, ref S[129], W2_14, 0d);
_ = J.M(tri_57, N.lineTo, ref S[130], 0d, ((RIDGE_13 - EAVE_12) - 0.35d));
_ = J.M(tri_57, N.closePath, ref S[131]);
Val gb_58 = (Val)new Three.ExtrudeGeometry(tri_57, J.O(L5, 0.24d, false));
_ = J.M(s_40, N.add, ref S[132], gb_58, wall_44, J.A((J.N(e_56) * (L2_15 - 0.12d)), (EAVE_12 + 0.1d), 0d), J.A(0d, (Math.PI / 2d), 0d));
_ = J.M(s_40, N.add, ref S[133], M_beasts.tube_10(J.M(J.A(J.A((J.N(e_56) * (L2_15 + 0.05d)), EAVE_12, (-W2_14)), J.A((J.N(e_56) * (L2_15 + 0.05d)), (RIDGE_13 - 0.4d), 0d), J.A((J.N(e_56) * (L2_15 + 0.05d)), EAVE_12, W2_14)), N.map, ref S[134], J.F1((_12, q_59) => q_59)), J.A(0.13d, 0.13d, 0.13d), 6d, 2d, default(Val)), T_41);
_ = J.M(s_40, N.add, ref S[135], box_17(0.2d, ((RIDGE_13 - EAVE_12) - 0.4d), 0.22d), T_41, J.A((J.N(e_56) * (L2_15 + 0.05d)), (((RIDGE_13 + EAVE_12) / 2d) - 0.2d), 0d));
} } }
{ Arr t20 = (kept58 ??= J.It(J.A((-1d), 1d))); for (int it20 = 0; it20 < t20.n; it20++) { Val e_60 = t20.a[it20];
{ { Arr t21 = J.It(J.A((-L2_15), (-1.6d), 1.6d, L2_15)); for (int it21 = 0; it21 < t21.n; it21++) { Val x_61 = t21.a[it21];
{ _ = J.M(s_40, N.add, ref S[136], box_17(0.26d, (EAVE_12 + 0.2d), 0.2d), T_41, J.A(x_61, ((EAVE_12 / 2d) + 0.2d), (J.N(e_60) * (W2_14 + 0.02d))));
} } }
_ = J.M(s_40, N.add, ref S[137], box_17(((L2_15 * 2d) + 0.2d), 0.24d, 0.22d), T_41, J.A(0d, (EAVE_12 + 0.1d), (J.N(e_60) * (W2_14 + 0.04d))));
} } }
_ = J.M(s_40, N.add, ref S[138], box_17(1.5d, 2.3d, 0.2d), 8014380d, J.A(0d, 1.35d, (W2_14 + 0.06d)));
_ = J.M(s_40, N.add, ref S[139], box_17(1.75d, 0.2d, 0.36d), T_41, J.A(0d, 2.56d, (W2_14 + 0.1d)));
_ = J.M(s_40, N.add, ref S[140], box_17(1.9d, 0.24d, 0.9d), 9406591d, J.A(0d, 0.3d, (W2_14 + 0.5d)));
_ = J.M(s_40, N.add, ref S[141], M_beasts.egg_8(0.08d, 0.08d, 0.08d, Val.Null, 10d, default(Val)), 14198848d, J.A(0.5d, 1.35d, (W2_14 + 0.22d)));
double slope_46 = Lib.Atan2((RIDGE_13 - EAVE_12), (W2_14 + OVER_16));
double len_47 = Lib.Hypot((RIDGE_13 - EAVE_12), (W2_14 + OVER_16));
th_48 = (Val)new Three.Color(J.Get(h_37, N.roof, ref S[142]));
{ Arr t22 = (kept59 ??= J.It(J.A((-1d), 1d))); for (int it22 = 0; it22 < t22.n; it22++) { Val e_62 = t22.a[it22];
{ Val sl_63 = (Val)new Three.BoxGeometry(((L2_15 * 2d) + 1.5d), 0.5d, (len_47 + 0.1d), 36d, 2d, 14d);
Val P_64 = J.Get(J.Get(sl_63, N.attributes, ref S[143]), N.position, ref S[144]);
{ double k_65 = 0d;
for (; (k_65 < J.N(J.Get(P_64, N.count, ref S[146]))); k_65++) { { double x_66 = J.N(J.M(P_64, N.getX, ref S[147], k_65));
double y_67 = J.N(J.M(P_64, N.getY, ref S[148], k_65));
double z_68 = J.N(J.M(P_64, N.getZ, ref S[149], k_65));
if ((y_67 > 0.1d)) { _ = J.M(P_64, N.setY, ref S[150], k_65, ((y_67 + (0.05d * Lib.Sin(((x_66 * 7d) + (Lib.Sin((z_68 * 3d)) * 2d))))) - (0.06d * (((z_68 * 2.2d) + 9d) % 1d))));
}
if ((z_68 > ((len_47 / 2d) - 0.05d))) { _ = J.M(P_64, N.setY, ref S[151], k_65, ((y_67 - 0.12d) + (0.1d * Lib.Sin((x_66 * 11d)))));
}
if ((Math.Abs(x_66) > (L2_15 + 0.7d))) { _ = J.M(P_64, N.setY, ref S[152], k_65, ((y_67 * 0.6d) - 0.05d));
}
} } }
_ = J.M(sl_63, N.computeVertexNormals, ref S[153]);
_ = J.M(s_40, N.add, ref S[154], sl_63, J.F1((_13, q_69) => J.M(J.M(o_43, N.copy, ref S[155], th_48), N.multiplyScalar, ref S[156], ((0.74d + (0.3d * Math.Abs(Lib.Sin(((J.Xn(q_69, ref S[157]) * 9d) + (Lib.Sin((J.Zn(q_69, ref S[158]) * 4d)) * 1.5d)))))) + (0.12d * Lib.Sin((J.Zn(q_69, ref S[159]) * 14d)))))), J.A(0d, (((RIDGE_13 + EAVE_12) / 2d) - 0.22d), ((J.N(e_62) * (W2_14 + OVER_16)) / 2d)), J.A((J.N(e_62) * slope_46), 0d, 0d), J.A(1d, 1d, e_62));
} } }
_ = J.M(s_40, N.add, ref S[160], M_beasts.tube_10(J.A(J.A(((-L2_15) - 0.8d), (RIDGE_13 + 0.02d), 0d), J.A(0d, (RIDGE_13 - 0.04d), 0d), J.A((L2_15 + 0.8d), (RIDGE_13 + 0.02d), 0d)), J.A(0.32d, 0.3d, 0.32d), 10d, 16d, default(Val)), J.F1((_14, q_70) => J.M(J.M(o_43, N.copy, ref S[161], th_48), N.multiplyScalar, ref S[162], (0.8d + (0.2d * Lib.Sin((J.Xn(q_70, ref S[163]) * 6d)))))));
double cx_49 = ((J.T((J.N(i_38) % 2d)) ? 1d : (-1d)) * 2.7d);
{ double k_71 = 0d;
for (; (k_71 < 7d); k_71++) { { _ = J.M(s_40, N.add, ref S[164], box_17((1.25d - (k_71 * 0.03d)), 0.62d, (1.15d - (k_71 * 0.03d))), J.M(J.M(J.M(o_43, N.set, ref S[165], 10508868d), N.multiplyScalar, ref S[166], (0.85d + (J.N(J.C(R_45)) * 0.3d))), N.clone, ref S[167]), J.A((cx_49 + ((J.N(J.C(R_45)) - 0.5d) * 0.06d)), (4.7d + (k_71 * 0.56d)), ((J.N(J.C(R_45)) - 0.5d) * 0.06d)), J.A(0d, ((J.N(J.C(R_45)) - 0.5d) * 0.05d), 0d));
} } }
_ = J.M(s_40, N.add, ref S[168], box_17(1.5d, 0.3d, 1.4d), 9076856d, J.A(cx_49, 8.45d, 0d));
_ = J.M(s_40, N.add, ref S[169], M_beasts.lathe_11(J.A(J.A(0.36d, 0d), J.A(0.42d, 0.5d), J.A(0.33d, 0.62d), J.A(0.26d, 0.5d), J.A(0.24d, 0.05d)), Val.Null, 16d), 12085308d, J.A(cx_49, 8.55d, 0d));
_ = J.M(s_40, N.add, ref S[170], M_beasts.egg_8(0.55d, 0.62d, 0.55d, Val.Null, 18d, default(Val)), 8018490d, J.A((L2_15 - 0.4d), 0.65d, (W2_14 + 1d)));
{ double k_72 = 0d;
for (; (k_72 < 5d); k_72++) { { _ = J.M(s_40, N.add, ref S[171], M_beasts.tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.9d, 0.02d, 0d)), J.A(0.16d, 0.15d), 8d, 0d, default(Val)), 9069632d, J.A((((-L2_15) + 0.2d) + ((k_72 % 3d) * 0.02d)), (0.3d + ((k_72 > 2d) ? 0.3d : 0d)), ((W2_14 + 0.65d) + ((k_72 % 3d) * 0.32d))));
} } }
_ = J.Set(J.M(s_40, N.mesh, ref S[173], clay_39, g_42), N.receiveShadow, ref S[174], true);
Val wm_50 = (Val)new Three.MeshBasicMaterial(J.O(L6, 2302508d));
Val ws_51 = J.New((Val)M_beasts.Sculpt_13);
{ Arr t24 = J.It(J.A(J.A((-3.1d), (W2_14 + 0.08d), 0d), J.A(3.1d, (W2_14 + 0.08d), 0d), J.A((-3.1d), ((-W2_14) - 0.08d), 0d), J.A(0d, ((-W2_14) - 0.08d), 0d), J.A((L2_15 + 0.08d), 0.9d, 1d), J.A(((-L2_15) - 0.08d), 0.9d, 1d))); for (int it24 = 0; it24 < t24.n; it24++) { Val x_73 = J.At(t24.a[it24], 0d);
Val z_74 = J.At(t24.a[it24], 1d);
Val r_75 = J.At(t24.a[it24], 2d);
{ _ = J.M(ws_51, N.add, ref S[175], (Val)new Three.BoxGeometry((J.T(r_75) ? 0.1d : 1.1d), 1d, (J.T(r_75) ? 1.1d : 0.1d)), 16777215d, J.A(x_73, 1.75d, z_74));
} } }
Val win_52 = J.M(ws_51, N.mesh, ref S[176], wm_50, g_42);
_ = J.Set(win_52, N.castShadow, ref S[177], false);
Val fr_53 = J.New((Val)M_beasts.Sculpt_13);
{ Arr t25 = J.It(J.A(J.A((-3.1d), (W2_14 + 0.12d), 0d), J.A(3.1d, (W2_14 + 0.12d), 0d), J.A((-3.1d), ((-W2_14) - 0.12d), 0d), J.A(0d, ((-W2_14) - 0.12d), 0d), J.A((L2_15 + 0.12d), 0.9d, 1d), J.A(((-L2_15) - 0.12d), 0.9d, 1d))); for (int it25 = 0; it25 < t25.n; it25++) { Val x_76 = J.At(t25.a[it25], 0d);
Val z_77 = J.At(t25.a[it25], 1d);
Val r_78 = J.At(t25.a[it25], 2d);
{ _ = J.M(fr_53, N.add, ref S[178], box_17((J.T(r_78) ? 0.12d : 1.4d), 0.16d, (J.T(r_78) ? 1.4d : 0.16d)), T_41, J.A(x_76, 1.2d, z_77));
_ = J.M(fr_53, N.add, ref S[179], box_17((J.T(r_78) ? 0.1d : 0.1d), 1.1d, 0.1d), T_41, J.A(x_76, 1.75d, z_77));
_ = J.M(fr_53, N.add, ref S[180], box_17((J.T(r_78) ? 0.1d : 1.1d), 0.08d, (J.T(r_78) ? 1.1d : 0.1d)), T_41, J.A(x_76, 1.8d, z_77));
} } }
_ = J.M(fr_53, N.mesh, ref S[181], clay_39, g_42);
return J.O(L7, g_42, wm_50, cx_49);
}
}
}

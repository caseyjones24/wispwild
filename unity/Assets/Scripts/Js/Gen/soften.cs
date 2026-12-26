// Written by unity/tools/translate from src/soften.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_soften {
static readonly Site[] S = new Site[344];
static readonly Lit L0 = new Lit(N.LatheGeometry, N.BoxGeometry, N.CylinderGeometry, N.ConeGeometry, N.DodecahedronGeometry, N.IcosahedronGeometry, N.SphereGeometry, N.TorusGeometry, N.CapsuleGeometry);
static readonly Lit L1 = new Lit(N.pos, N.idx);
public static double Q_4;
public static Val cache_5;
public static Val done_6;
public static Val flat_7;
public static Val v_8;
public static Val I_9;
public static Val TYPES_10;
public static double PHI_15;
public static Val FACES_16;
public static Val balls_18;
public static Val hsl_25;
public static Val levelAt_26;
static Arr kept152;
static Arr kept153;
static Arr kept154;
static Arr kept155;
static Arr kept156;
static Arr kept157;
static Arr kept158;
static Arr kept159;
static Arr kept160;
static Arr kept161;
static Arr kept162;
static Arr kept163;
static Val softBox_13_c; public static Val softBox_13_v { get { if (!J.NN(softBox_13_c)) softBox_13_c = J.F4((_, a0, a1, a2, a3) => softBox_13(J.N(a0), J.N(a1), J.N(a2), a3)); return softBox_13_c; } }
internal static bool begun;
public static void Init() { if (begun) return; begun = true;
M_crag.Init();
Main();
}
static Val Main() { Val self = default(Val);
Q_4 = 1d;
cache_5 = Lib.New_Map();
done_6 = Lib.New_WeakMap();
flat_7 = Lib.New_WeakMap();
v_8 = (Val)new Three.Vector3();
I_9 = (Val)new Three.Matrix4();
TYPES_10 = J.O(L0, 1d, 1d, 1d, 1d, 1d, 1d, 1d, 1d, 1d);
PHI_15 = ((1d + Math.Sqrt(5d)) / 2d);
FACES_16 = J.A();
{ Arr t1 = (kept152 ??= J.It(J.A((-1d), 1d))); for (int it1 = 0; it1 < t1.n; it1++) { Val a_136 = t1.a[it1];
{ { Arr t2 = (kept153 ??= J.It(J.A((-1d), 1d))); for (int it2 = 0; it2 < t2.n; it2++) { Val b_137 = t2.a[it2];
{ _ = J.M(FACES_16, N.push, ref S[0], J.A(0d, a_136, (J.N(b_137) * PHI_15)), J.A(a_136, (J.N(b_137) * PHI_15), 0d), J.A((J.N(b_137) * PHI_15), 0d, a_136));
} } }
} } }
{ Arr t3 = J.It(FACES_16); for (int it3 = 0; it3 < t3.n; it3++) { Val f_138 = t3.a[it3];
{ Val l_139 = Lib.Math_hypotN(J.A0().AddAll(f_138));
_ = J.SetK(f_138, 0d, (J.N(J.GetK(f_138, 0d)) / J.N(l_139)));
_ = J.SetK(f_138, 1d, (J.N(J.GetK(f_138, 1d)) / J.N(l_139)));
_ = J.SetK(f_138, 2d, (J.N(J.GetK(f_138, 2d)) / J.N(l_139)));
} } }
balls_18 = (Val)J.O0();
hsl_25 = (Val)J.O0();
levelAt_26 = Val.Null;
return default(Val);
}
public static double hash_11(double x_28, double y_29, double z_30) { double s_31 = (Lib.Sin((((x_28 * 12.9898d) + (y_29 * 78.233d)) + (z_30 * 37.719d))) * 43758.5453d);
return (s_31 - Math.Floor(s_31));
}
public static Val geo_12(Val pos_32, Val nor_33, Val idx_34) { Val g_35 = (Val)new Three.BufferGeometry();
_ = J.M(g_35, N.setAttribute, ref S[1], "position", (Val)new Three.Float32BufferAttribute(pos_32, 3d));
_ = J.M(g_35, N.setAttribute, ref S[2], "normal", (Val)new Three.Float32BufferAttribute(nor_33, 3d));
_ = J.M(g_35, N.setIndex, ref S[3], idx_34);
return g_35;
}
public static Val softBox_13(double w_36, double h_37, double d_38, Val b_39) { Val pos_40 = default(Val);
Val idx_42 = default(Val);
Val id_44 = default(Val);
pos_40 = J.A();
Val nor_41 = J.A();
idx_42 = J.A();
Val H_43 = J.A((w_36 / 2d), (h_37 / 2d), (d_38 / 2d));
id_44 = (Val)J.O0();
Val key_45(Val s_48, double a_49) => J.Add(J.M(s_48, N.join, ref S[4]), (Val)(a_49));
{ Arr t4 = (kept154 ??= J.It(J.A((-1d), 1d))); for (int it4 = 0; it4 < t4.n; it4++) { Val x_50 = t4.a[it4];
{ { Arr t5 = (kept155 ??= J.It(J.A((-1d), 1d))); for (int it5 = 0; it5 < t5.n; it5++) { Val y_51 = t5.a[it5];
{ { Arr t6 = (kept156 ??= J.It(J.A((-1d), 1d))); for (int it6 = 0; it6 < t6.n; it6++) { Val z_52 = t6.a[it6];
{ { double a_53 = 0d;
for (; (a_53 < 3d); a_53++) { { Val s_54 = J.A(x_50, y_51, z_52);
_ = J.SetK(id_44, key_45(s_54, a_53), (J.Len(pos_40) / 3d));
{ double k_55 = 0d;
for (; (k_55 < 3d); k_55++) { { _ = J.M(pos_40, N.push, ref S[5], (J.N(J.At(s_54, k_55)) * J.N(((k_55 == a_53) ? J.At(H_43, k_55) : (Val)((J.N(J.At(H_43, k_55)) - J.N(J.At(b_39, k_55))))))));
_ = J.M(nor_41, N.push, ref S[6], ((k_55 == a_53) ? J.At(s_54, k_55) : (Val)(0d)));
} } }
} } }
} } }
} } }
} } }
Val tri_46(Val p_56, Val q_57, Val r_58) { Val A_59 = J.M(pos_40, N.slice, ref S[7], (J.N(p_56) * 3d), ((J.N(p_56) * 3d) + 3d));
Val B_60 = J.M(pos_40, N.slice, ref S[8], (J.N(q_57) * 3d), ((J.N(q_57) * 3d) + 3d));
Val C_61 = J.M(pos_40, N.slice, ref S[9], (J.N(r_58) * 3d), ((J.N(r_58) * 3d) + 3d));
Val n_62 = J.A((((J.N(J.At(B_60, 1d)) - J.N(J.At(A_59, 1d))) * (J.N(J.At(C_61, 2d)) - J.N(J.At(A_59, 2d)))) - ((J.N(J.At(B_60, 2d)) - J.N(J.At(A_59, 2d))) * (J.N(J.At(C_61, 1d)) - J.N(J.At(A_59, 1d))))), (((J.N(J.At(B_60, 2d)) - J.N(J.At(A_59, 2d))) * (J.N(J.At(C_61, 0d)) - J.N(J.At(A_59, 0d)))) - ((J.N(J.At(B_60, 0d)) - J.N(J.At(A_59, 0d))) * (J.N(J.At(C_61, 2d)) - J.N(J.At(A_59, 2d))))), (((J.N(J.At(B_60, 0d)) - J.N(J.At(A_59, 0d))) * (J.N(J.At(C_61, 1d)) - J.N(J.At(A_59, 1d)))) - ((J.N(J.At(B_60, 1d)) - J.N(J.At(A_59, 1d))) * (J.N(J.At(C_61, 0d)) - J.N(J.At(A_59, 0d))))));
if (((((J.N(J.At(n_62, 0d)) * J.N(J.Add(J.Add(J.At(A_59, 0d), J.At(B_60, 0d)), J.At(C_61, 0d)))) + (J.N(J.At(n_62, 1d)) * J.N(J.Add(J.Add(J.At(A_59, 1d), J.At(B_60, 1d)), J.At(C_61, 1d))))) + (J.N(J.At(n_62, 2d)) * J.N(J.Add(J.Add(J.At(A_59, 2d), J.At(B_60, 2d)), J.At(C_61, 2d))))) > 0d)) { _ = J.M(idx_42, N.push, ref S[10], p_56, q_57, r_58);
} else { _ = J.M(idx_42, N.push, ref S[11], p_56, r_58, q_57);
}
return default(Val);
}
Val quad_47(Val p_63, Val q_64, Val r_65, Val s_66) { _ = tri_46(p_63, q_64, r_65);
_ = tri_46(p_63, r_65, s_66);
return default(Val);
}
{ double a_67_o = 0d;
for (; (a_67_o < 3d); a_67_o++) { double a_67 = a_67_o;
{ double u_68 = default(double);
double t_69 = default(double);
u_68 = ((a_67 + 1d) % 3d);
t_69 = ((a_67 + 2d) % 3d);
{ Arr t7 = (kept157 ??= J.It(J.A((-1d), 1d))); for (int it7 = 0; it7 < t7.n; it7++) { Val sa_70 = t7.a[it7];
{ Val c_71(double su_72, double st_73) { Val s_74 = J.A(0d, 0d, 0d);
_ = J.SetK(s_74, a_67, sa_70);
_ = J.SetK(s_74, u_68, su_72);
_ = J.SetK(s_74, t_69, st_73);
return J.GetK(id_44, key_45(s_74, a_67));
}
_ = quad_47(c_71((-1d), (-1d)), c_71(1d, (-1d)), c_71(1d, 1d), c_71((-1d), 1d));
} } }
{ Arr t8 = (kept158 ??= J.It(J.A((-1d), 1d))); for (int it8 = 0; it8 < t8.n; it8++) { Val su_75 = t8.a[it8];
{ { Arr t9 = (kept159 ??= J.It(J.A((-1d), 1d))); for (int it9 = 0; it9 < t9.n; it9++) { Val st_76 = t9.a[it9];
{ Val c_77(double sa_78, double f_79) { Val s_80 = J.A(0d, 0d, 0d);
_ = J.SetK(s_80, a_67, sa_78);
_ = J.SetK(s_80, u_68, su_75);
_ = J.SetK(s_80, t_69, st_76);
return J.GetK(id_44, key_45(s_80, f_79));
}
_ = quad_47(c_77((-1d), u_68), c_77(1d, u_68), c_77(1d, t_69), c_77((-1d), t_69));
} } }
} } }
} } }
{ Arr t10 = (kept160 ??= J.It(J.A((-1d), 1d))); for (int it10 = 0; it10 < t10.n; it10++) { Val x_81 = t10.a[it10];
{ { Arr t11 = (kept161 ??= J.It(J.A((-1d), 1d))); for (int it11 = 0; it11 < t11.n; it11++) { Val y_82 = t11.a[it11];
{ { Arr t12 = (kept162 ??= J.It(J.A((-1d), 1d))); for (int it12 = 0; it12 < t12.n; it12++) { Val z_83 = t12.a[it12];
{ Val s_84 = J.A(x_81, y_82, z_83);
_ = tri_46(J.GetK(id_44, key_45(s_84, 0d)), J.GetK(id_44, key_45(s_84, 1d)), J.GetK(id_44, key_45(s_84, 2d)));
} } }
} } }
} } }
return geo_12(pos_40, nor_41, idx_42);
}
public static Val softCyl_14(double rt_85, double rb_86, double h_87, Val N_88, Val start_89, Val cut_90, double b_91, double wob_92) { Val sec_93 = default(Val);
Val pos_95 = default(Val);
Val nor_96 = default(Val);
double sl_98 = default(double);
double L_99 = default(double);
Val rows_103 = default(Val);
sec_93 = J.A();
if (J.T(cut_90)) { { double i_107 = 0d;
for (; (i_107 < J.N(N_88)); i_107++) { { { Arr t13 = (kept163 ??= J.It(J.A((-1d), 1d))); for (int it13 = 0; it13 < t13.n; it13++) { Val e_108 = t13.a[it13];
{ Val a_109 = J.Add(start_89, (Val)(((((i_107 + 0.5d) + (J.N(e_108) * 0.5d)) / J.N(N_88)) * 6.283185d)));
Val m_110 = J.Add(start_89, (Val)((((i_107 + 0.5d) / J.N(N_88)) * 6.283185d)));
double k_111 = 0.14d;
_ = J.M(sec_93, N.push, ref S[12], J.A(((Lib.Sin(J.N(a_109)) * (1d - k_111)) + ((Lib.Sin(J.N(m_110)) * Lib.Cos((Math.PI / J.N(N_88)))) * k_111)), ((Lib.Cos(J.N(a_109)) * (1d - k_111)) + ((Lib.Cos(J.N(m_110)) * Lib.Cos((Math.PI / J.N(N_88)))) * k_111)), Lib.Sin(J.N(m_110)), Lib.Cos(J.N(m_110))));
} } }
} } }
} else { { double i_112 = 0d;
for (; (i_112 < J.N(N_88)); i_112++) { { Val a_113 = J.Add(start_89, (Val)(((i_112 / J.N(N_88)) * 6.283185d)));
_ = J.M(sec_93, N.push, ref S[13], J.A(Lib.Sin(J.N(a_113)), Lib.Cos(J.N(a_113)), Lib.Sin(J.N(a_113)), Lib.Cos(J.N(a_113))));
} } }
}
double M_94 = J.Len(sec_93);
pos_95 = J.A();
nor_96 = J.A();
Val idx_97 = J.A();
sl_98 = ((rb_86 - rt_85) / h_87);
L_99 = Lib.Hypot(1d, sl_98);
double bb_100 = Lib.Min(b_91, (rb_86 * 0.45d));
double bt_101 = Lib.Min(b_91, (rt_85 * 0.45d));
bool tip_102 = (rt_85 < (rb_86 * 0.05d));
rows_103 = J.A();
Val ring_104(double r_114, double y_115, double side_116) { double o_117 = (J.Len(pos_95) / 3d);
_ = J.M(rows_103, N.push, ref S[14], o_117);
_ = J.M(sec_93, N.forEach, ref S[15], J.F2((_11, p11_0, i_122) => { Val x_118 = J.At(p11_0, 0d);
Val z_119 = J.At(p11_0, 1d);
Val nx_120 = J.At(p11_0, 2d);
Val nz_121 = J.At(p11_0, 3d);
double q_123 = (J.T(wob_92) ? ((1d + ((hash_11(Lib.Round((J.N(x_118) * 9d)), Lib.Round(((y_115 / h_87) * 7d)), Lib.Round((J.N(z_119) * 9d))) - 0.5d) * wob_92)) + ((0.5d * wob_92) * Lib.Sin(((Lib.Atan2(J.N(x_118), J.N(z_119)) * 3d) + (y_115 * 0.9d))))) : 1d);
_ = J.M(pos_95, N.push, ref S[16], ((J.N(x_118) * r_114) * q_123), y_115, ((J.N(z_119) * r_114) * q_123));
if ((side_116 == 0d)) { _ = J.M(nor_96, N.push, ref S[17], (J.N(nx_120) / L_99), (sl_98 / L_99), (J.N(nz_121) / L_99));
} else { _ = J.M(nor_96, N.push, ref S[18], 0d, side_116, 0d);
}
return default(Val);
}));
return default(Val);
}
if ((rb_86 > 0.0001d)) { _ = ring_104((rb_86 - bb_100), ((-h_87) / 2d), (-1d));
}
_ = ring_104(rb_86, (((-h_87) / 2d) + bb_100), 0d);
double mid_105 = (J.T(wob_92) ? Lib.Min(8d, Math.Ceiling((h_87 / Lib.Max(rb_86, 0.3d)))) : 1d);
{ double i_124 = 1d;
for (; (i_124 < mid_105); i_124++) { { double k_125 = (i_124 / mid_105);
_ = ring_104((rb_86 + ((rt_85 - rb_86) * k_125)), ((((-h_87) / 2d) + bb_100) + (((h_87 - bb_100) - bt_101) * k_125)), 0d);
} } }
if (tip_102) { double r_126 = (rb_86 * 0.07d);
_ = ring_104(r_126, ((h_87 / 2d) - (((r_126 * h_87) / Lib.Max(rb_86, 0.0001d)) * 0.9d)), 0d);
} else { _ = ring_104(rt_85, ((h_87 / 2d) - bt_101), 0d);
_ = ring_104((rt_85 - bt_101), (h_87 / 2d), 1d);
}
{ double k_127 = 0d;
for (; ((k_127 + 1d) < J.Len(rows_103)); k_127++) { { { double i_128 = 0d;
for (; (i_128 < M_94); i_128++) { { double j_129 = ((i_128 + 1d) % M_94);
Val a_130 = J.At(rows_103, k_127);
Val c_131 = J.At(rows_103, (k_127 + 1d));
_ = J.M(idx_97, N.push, ref S[19], J.Add(a_130, (Val)(i_128)), J.Add(a_130, (Val)(j_129)), J.Add(c_131, (Val)(j_129)), J.Add(a_130, (Val)(i_128)), J.Add(c_131, (Val)(j_129)), J.Add(c_131, (Val)(i_128)));
} } }
} } }
if ((rb_86 > 0.0001d)) { { double i_132 = 1d;
for (; ((i_132 + 1d) < M_94); i_132++) { { _ = J.M(idx_97, N.push, ref S[20], J.At(rows_103, 0d), J.Add(J.Add(J.At(rows_103, 0d), (Val)(i_132)), (Val)(1d)), J.Add(J.At(rows_103, 0d), (Val)(i_132)));
} } }
}
Val T_106 = J.At(rows_103, (J.Len(rows_103) - 1d));
if (tip_102) { double o_133 = (J.Len(pos_95) / 3d);
_ = J.M(pos_95, N.push, ref S[21], 0d, ((h_87 / 2d) - ((((rb_86 * 0.07d) * h_87) / Lib.Max(rb_86, 0.0001d)) * 0.45d)), 0d);
_ = J.M(nor_96, N.push, ref S[22], 0d, 1d, 0d);
{ double i_134 = 0d;
for (; (i_134 < M_94); i_134++) { { _ = J.M(idx_97, N.push, ref S[23], J.Add(T_106, (Val)(i_134)), J.Add(T_106, (Val)(((i_134 + 1d) % M_94))), o_133);
} } }
} else { { double i_135 = 1d;
for (; ((i_135 + 1d) < M_94); i_135++) { { _ = J.M(idx_97, N.push, ref S[24], T_106, J.Add(T_106, (Val)(i_135)), J.Add(J.Add(T_106, (Val)(i_135)), (Val)(1d)));
} } }
}
return geo_12(pos_95, nor_96, idx_97);
}
public static Val ball_17(double d_140) { Val s_141 = J.Get(J.Get((Val)new Three.IcosahedronGeometry(1d, d_140), N.attributes, ref S[25]), N.position, ref S[26]);
Val m_142 = Lib.New_Map();
Val pos_143 = J.A();
Val idx_144 = J.A();
{ double i_145 = 0d;
for (; (i_145 < J.N(J.Get(s_141, N.count, ref S[28]))); i_145++) { { string k_146 = string.Concat(new string[] { J.S(J.M(J.M(s_141, N.getX, ref S[29], i_145), N.toFixed, ref S[30], 4d)), ",", J.S(J.M(J.M(s_141, N.getY, ref S[31], i_145), N.toFixed, ref S[32], 4d)), ",", J.S(J.M(J.M(s_141, N.getZ, ref S[33], i_145), N.toFixed, ref S[34], 4d)) });
Val j_147 = J.M(m_142, N.get, ref S[35], k_146);
if (J.Eq(j_147, default(Val))) { _ = J.M(m_142, N.set, ref S[36], k_146, (j_147 = (Val)((J.Len(pos_143) / 3d))));
_ = J.M(pos_143, N.push, ref S[37], J.M(s_141, N.getX, ref S[38], i_145), J.M(s_141, N.getY, ref S[39], i_145), J.M(s_141, N.getZ, ref S[40], i_145));
}
_ = J.M(idx_144, N.push, ref S[41], j_147);
} } }
return J.O(L1, pos_143, idx_144);
}
public static Val softRock_19(Val r_148, double d_149, Val seed_150, Val soft_151) { double p_155 = default(double);
Val t14 = (J.NN(out Val t15, J.GetK(balls_18, d_149)) ? t15 : (Val)J.SetK(balls_18, d_149, ball_17(d_149)));
Val P_152 = J.Get(t14, N.pos, ref S[42]);
Val idx_153 = J.Get(t14, N.idx, ref S[43]);
Val pos_154 = Lib.New_Float32Array(J.Len(P_152));
p_155 = (J.T(soft_151) ? 5d : 13d);
{ double i_157 = 0d;
for (; (i_157 < J.Len(P_152)); _ = (i_157 += 3d)) { { Val x_158 = default(Val);
Val y_159 = default(Val);
Val z_160 = default(Val);
double s_161 = default(double);
x_158 = J.At(P_152, i_157);
y_159 = J.At(P_152, (i_157 + 1d));
z_160 = J.At(P_152, (i_157 + 2d));
s_161 = 0d;
_ = J.M(FACES_16, N.forEach, ref S[44], J.F2((_14, f_163, k_164) => { double q_165 = (Lib.Max(0d, (((J.N(x_158) * J.N(J.At(f_163, 0d))) + (J.N(y_159) * J.N(J.At(f_163, 1d)))) + (J.N(z_160) * J.N(J.At(f_163, 2d))))) * (1d + ((hash_11(J.N(k_164), J.N(seed_150), 1d) - 0.5d) * 0.22d)));
_ = (s_161 += Math.Pow(q_165, p_155));
return default(Val);
}));
double k_162 = (((J.N(r_148) * (J.T(soft_151) ? 0.98d : 0.86d)) / Math.Pow(s_161, (1d / p_155))) * ((1d + ((0.025d * Lib.Sin(J.N(J.Add((Val)((J.N(x_158) * 5d)), seed_150)))) * Lib.Sin(((J.N(y_159) * 6d) + (J.N(seed_150) * 2d))))) + (0.02d * Lib.Sin(((J.N(z_160) * 9d) + (J.N(x_158) * 4d))))));
_ = J.SetK(pos_154, i_157, (J.N(x_158) * k_162));
_ = J.SetK(pos_154, (i_157 + 1d), (J.N(y_159) * k_162));
_ = J.SetK(pos_154, (i_157 + 2d), (J.N(z_160) * k_162));
} } }
Val g_156 = (Val)new Three.BufferGeometry();
_ = J.M(g_156, N.setAttribute, ref S[45], "position", (Val)new Three.BufferAttribute(pos_154, 3d));
_ = J.M(g_156, N.setIndex, ref S[46], idx_153);
_ = J.M(g_156, N.computeVertexNormals, ref S[47]);
return g_156;
}
public static Val change_20(Val g_166, Val P_167) { Val f_168 = Three.ByName(J.Get(g_166, N.type, ref S[49]), J.A0().AddAll(Lib.Object_values(J.Get(g_166, N.parameters, ref S[48]))));
Val a_169 = J.Get(J.Get(f_168, N.attributes, ref S[50]), N.position, ref S[51]);
Val b_170 = J.Get(J.Get(g_166, N.attributes, ref S[52]), N.position, ref S[53]);
_ = J.M(f_168, N.dispose, ref S[54]);
if (!J.Eq(J.Get(a_169, N.count, ref S[55]), J.Get(b_170, N.count, ref S[56]))) { return Val.Null;
}
Val X_171 = J.M(Lib.New_Array(16d), N.fill, ref S[57], 0d);
Val Y_172 = J.M(Lib.New_Array(16d), N.fill, ref S[58], 0d);
Val n_173 = J.Get(a_169, N.count, ref S[59]);
Val h_174 = J.A(0d, 0d, 0d, 1d);
Val w_175 = J.A(0d, 0d, 0d, 1d);
bool same_176 = true;
{ double i_179 = 0d;
for (; (i_179 < J.N(n_173)); i_179++) { { _ = J.SetK(h_174, 0d, J.M(a_169, N.getX, ref S[60], i_179));
_ = J.SetK(h_174, 1d, J.M(a_169, N.getY, ref S[61], i_179));
_ = J.SetK(h_174, 2d, J.M(a_169, N.getZ, ref S[62], i_179));
_ = J.SetK(w_175, 0d, J.M(b_170, N.getX, ref S[63], i_179));
_ = J.SetK(w_175, 1d, J.M(b_170, N.getY, ref S[64], i_179));
_ = J.SetK(w_175, 2d, J.M(b_170, N.getZ, ref S[65], i_179));
if ((same_176 && (((Math.Abs((J.N(J.At(h_174, 0d)) - J.N(J.At(w_175, 0d)))) + Math.Abs((J.N(J.At(h_174, 1d)) - J.N(J.At(w_175, 1d))))) + Math.Abs((J.N(J.At(h_174, 2d)) - J.N(J.At(w_175, 2d))))) > 0.0001d))) { _ = (same_176 = false);
}
{ double c_180 = 0d;
for (; (c_180 < 4d); c_180++) { { { double r_181 = 0d;
for (; (r_181 < 4d); r_181++) { { _ = J.SetK(X_171, J.Tmp(out double t16, ((c_180 * 4d) + r_181)), J.Add(J.GetK(X_171, t16), (Val)((J.N(J.At(h_174, r_181)) * J.N(J.At(h_174, c_180))))));
_ = J.SetK(Y_172, J.Tmp(out double t17, ((c_180 * 4d) + r_181)), J.Add(J.GetK(Y_172, t17), (Val)((J.N(J.At(w_175, r_181)) * J.N(J.At(h_174, c_180))))));
} } }
} } }
} } }
if (same_176) { return I_9;
}
Val A_177 = J.M((Val)new Three.Matrix4(), N.fromArray, ref S[66], X_171);
if ((Math.Abs(J.N(J.M(A_177, N.determinant, ref S[68]))) < 1e-12d)) { return Val.Null;
}
_ = J.M(J.M(A_177, N.invert, ref S[69]), N.premultiply, ref S[70], J.M((Val)new Three.Matrix4(), N.fromArray, ref S[71], Y_172));
_ = J.M(g_166, N.computeBoundingSphere, ref S[72]);
double tol_178 = (J.N(J.Get(J.Get(g_166, N.boundingSphere, ref S[73]), N.radius, ref S[74])) * 0.004d);
{ double i_182 = 0d;
for (; (i_182 < J.N(n_173)); i_182++) { { _ = J.M(J.M(v_8, N.fromBufferAttribute, ref S[75], a_169, i_182), N.applyMatrix4, ref S[76], A_177);
if ((((Math.Abs((J.Xn(v_8, ref S[83]) - J.N(J.M(b_170, N.getX, ref S[84], i_182)))) + Math.Abs((J.Yn(v_8, ref S[85]) - J.N(J.M(b_170, N.getY, ref S[86], i_182))))) + Math.Abs((J.Zn(v_8, ref S[87]) - J.N(J.M(b_170, N.getZ, ref S[88], i_182))))) > tol_178)) { return Val.Null;
}
} } }
return A_177;
}
public static Val grain_21(Val g_183, Val sc_184, double axis_185, double laid_186) { Val p_187 = J.Get(J.Get(g_183, N.attributes, ref S[89]), N.position, ref S[90]);
Val N_188 = J.Get(J.Get(g_183, N.attributes, ref S[91]), N.normal, ref S[92]);
Val a_189 = Lib.New_Float32Array((J.N(J.Get(p_187, N.count, ref S[93])) * 4d));
double u_190 = ((axis_185 + 1d) % 3d);
double t_191 = ((axis_185 + 2d) % 3d);
Val c_192 = J.A(0d, 0d, 0d);
{ double i_193 = 0d;
for (; (i_193 < J.N(J.Get(p_187, N.count, ref S[95]))); i_193++) { { _ = J.SetK(c_192, 0d, (J.N(J.M(p_187, N.getX, ref S[96], i_193)) * J.Xn(sc_184, ref S[97])));
_ = J.SetK(c_192, 1d, (J.N(J.M(p_187, N.getY, ref S[98], i_193)) * J.Yn(sc_184, ref S[99])));
_ = J.SetK(c_192, 2d, (J.N(J.M(p_187, N.getZ, ref S[100], i_193)) * J.Zn(sc_184, ref S[101])));
_ = J.SetK(a_189, (i_193 * 4d), J.At(c_192, t_191));
_ = J.SetK(a_189, ((i_193 * 4d) + 1d), J.At(c_192, axis_185));
_ = J.SetK(a_189, ((i_193 * 4d) + 2d), J.At(c_192, u_190));
_ = J.SetK(a_189, ((i_193 * 4d) + 3d), (!J.T(laid_186) ? 2d : ((laid_186 == 3d) ? 5d : ((Math.Abs(J.N(J.M(N_188, N.getY, ref S[103], i_193))) < 0.5d) ? 3d : ((laid_186 == 2d) ? 4d : 2d)))));
} } }
_ = J.M(g_183, N.setAttribute, ref S[104], "aSoft", (Val)new Three.BufferAttribute(a_189, 4d));
return g_183;
}
public static double round_22(double r_194) => (J.T(out double t18, (double)(J.I(((r_194 < 0.12d) ? 8d : ((r_194 < 0.4d) ? 12d : ((r_194 < 1.4d) ? 18d : ((r_194 < 5d) ? 28d : 40d))))) >> (J.I((J.T(Q_4) ? 0d : 1d)) & 31))) ? t18 : 4d);
public static Val remake_23(Val g_195, Val sc_196, Val isFlat_197, bool pale_198, double laid_199) { Val p_200 = J.Get(g_195, N.parameters, ref S[105]);
Val t_201 = J.Get(g_195, N.type, ref S[106]);
Val A_202 = change_20(g_195, default(Val));
bool bent_203 = !J.T(A_202);
double S_204 = Lib.Max(Lib.Max(J.Xn(sc_196, ref S[107]), J.Yn(sc_196, ref S[108])), J.Zn(sc_196, ref S[109]));
Val sk_205 = J.M(J.M(J.A(J.X(sc_196, ref S[110]), J.Y(sc_196, ref S[111]), J.Z(sc_196, ref S[112])), N.map, ref S[113], J.F1((_19, x_210) => J.M(x_210, N.toPrecision, ref S[114], 2d))), N.join, ref S[115]);
Val key_206 = J.M(J.A(t_201, (J.Eq(t_201, (Val)("LatheGeometry")) ? J.Get(g_195, N.uuid, ref S[116]) : (Val)("")), J.M(J.M(Lib.Object_values(p_200), N.map, ref S[117], J.F1((_20, x_211) => ((J.TypeOf(x_211) == "number") ? (Val)(J.N(J.M(x_211, N.toFixed, ref S[118], 4d))) : x_211))), N.join, ref S[119]), sk_205, isFlat_197, pale_198, laid_199, (bent_203 ? J.Get(g_195, N.uuid, ref S[120]) : J.M(J.M(J.Get(A_202, N.elements, ref S[121]), N.map, ref S[122], J.F1((_21, e_212) => J.M(e_212, N.toFixed, ref S[123], 3d))), N.join, ref S[124]))), N.join, ref S[125], "|");
if (J.T(J.M(cache_5, N.has, ref S[126], key_206))) { return J.M(cache_5, N.get, ref S[127], key_206);
}
Val o_207 = Val.Null;
double axis_208 = 1d;
Val B_209 = (J.T(out Val t19, A_202) ? t19 : I_9);
if (J.Eq(t_201, (Val)("BoxGeometry"))) { double e_215 = default(double);
if ((bent_203 || (((J.N((J.T(out Val t23, J.Get(p_200, N.widthSegments, ref S[131])) ? t23 : (Val)(1d))) * J.N((J.T(out Val t24, J.Get(p_200, N.heightSegments, ref S[132])) ? t24 : (Val)(1d)))) * J.N((J.T(out Val t25, J.Get(p_200, N.depthSegments, ref S[133])) ? t25 : (Val)(1d)))) > 1d))) { return Val.Null;
}
Val D_213 = J.A(J.Get(p_200, N.width, ref S[134]), J.Get(p_200, N.height, ref S[135]), J.Get(p_200, N.depth, ref S[136]));
Val W_214 = J.M(D_213, N.map, ref S[137], J.F2((_22, x_216, i_217) => (Val)((J.N(x_216) * J.N(J.GetK(J.A(J.X(sc_196, ref S[138]), J.Y(sc_196, ref S[139]), J.Z(sc_196, ref S[140])), i_217))))));
e_215 = Lib.Min(0.2d, (J.N(Lib.Math_minN(J.A0().AddAll(W_214))) * 0.2d));
_ = (o_207 = J.CSN(softBox_13_v, default(Val), J.A0().AddAll(D_213).Add(J.M(W_214, N.map, ref S[141], J.F2((_23, x_218, i_219) => (Val)((e_215 / Lib.Max(0.000001d, J.N(J.GetK(J.A(J.X(sc_196, ref S[142]), J.Y(sc_196, ref S[143]), J.Z(sc_196, ref S[144])), i_219))))))))));
_ = (axis_208 = J.N(J.M(W_214, N.indexOf, ref S[145], Lib.Math_maxN(J.A0().AddAll(W_214)))));
} else if ((J.Eq(t_201, (Val)("CylinderGeometry")) || J.Eq(t_201, (Val)("ConeGeometry")))) { if (((J.T(J.Get(p_200, N.openEnded, ref S[146])) || (J.N(J.Get(p_200, N.thetaLength, ref S[148])) < 6.28d)) || ((!bent_203 && (J.N(J.Get(p_200, N.heightSegments, ref S[150])) > 1d)) && J.T(0d)))) { return Val.Null;
}
Val rt_220 = (J.NN(out Val t26, J.Get(p_200, N.radiusTop, ref S[151])) ? t26 : (Val)(0d));
Val rb_221 = (J.NN(out Val t27, J.Get(p_200, N.radiusBottom, ref S[152])) ? t27 : J.Get(p_200, N.radius, ref S[153]));
double r_222 = Lib.Max(J.N(rt_220), J.N(rb_221));
double R_223 = (r_222 * Lib.Max(J.Xn(sc_196, ref S[154]), J.Zn(sc_196, ref S[155])));
Val n_224 = J.Get(p_200, N.radialSegments, ref S[156]);
double thin_225 = Lib.Min(R_223, (J.Gn(p_200, N.height, ref S[157]) * J.Yn(sc_196, ref S[158])));
Val cut_226 = (J.T(out Val t28, (Val)((((!bent_203 && !J.T(laid_199)) && (J.N(n_224) <= 6d)) && (R_223 > 0.35d)))) ? (J.T(out Val t30, isFlat_197) ? t30 : (Val)((J.N(n_224) <= 4d))) : t28);
if ((J.N(rb_221) < 0.001d)) { return Val.Null;
}
_ = (o_207 = softCyl_14(J.N(rt_220), J.N(rb_221), J.Gn(p_200, N.height, ref S[159]), (J.T(cut_226) ? n_224 : (Val)(Lib.Max(J.N(n_224), round_22(R_223)))), (J.T(out Val t31, J.Get(p_200, N.thetaStart, ref S[160])) ? t31 : (Val)(0d)), cut_226, (Lib.Min(0.22d, (thin_225 * 0.22d)) / S_204), ((bent_203 || (laid_199 == 3d)) ? 0.09d : 0d)));
if (bent_203) { _ = J.M(g_195, N.computeBoundingBox, ref S[161]);
Val a_227 = J.Get(g_195, N.boundingBox, ref S[162]);
_ = J.M(o_207, N.translate, ref S[163], ((J.Xn(J.Get(a_227, N.min, ref S[164]), ref S[165]) + J.Xn(J.Get(a_227, N.max, ref S[166]), ref S[167])) / 2d), ((J.Yn(J.Get(a_227, N.min, ref S[168]), ref S[169]) + J.Yn(J.Get(a_227, N.max, ref S[170]), ref S[171])) / 2d), ((J.Zn(J.Get(a_227, N.min, ref S[172]), ref S[173]) + J.Zn(J.Get(a_227, N.max, ref S[174]), ref S[175])) / 2d));
}
} else if ((J.Eq(t_201, (Val)("DodecahedronGeometry")) || J.Eq(t_201, (Val)("IcosahedronGeometry")))) { double R_228 = (J.N(J.Get(p_200, N.radius, ref S[176])) * S_204);
if ((R_228 < 0.05d)) { return Val.Null;
}
_ = (o_207 = softRock_19(J.Get(p_200, N.radius, ref S[177]), (((R_228 < 0.4d) ? 1d : ((R_228 < 2d) ? 3d : 5d)) - (J.T(Q_4) ? 0d : 1d)), (Val)((bent_203 ? (J.N(J.Get(g_195, N.id, ref S[178])) % 7d) : (Lib.Round((J.N(J.Get(p_200, N.radius, ref S[179])) * 31d)) % 7d))), (Val)((pale_198 || (J.N((J.T(out Val t34, J.Get(p_200, N.detail, ref S[181])) ? t34 : (Val)(0d))) > 0d)))));
if (bent_203) { _ = J.M(g_195, N.computeBoundingBox, ref S[182]);
_ = J.M(o_207, N.computeBoundingBox, ref S[183]);
Val a_229 = J.Get(g_195, N.boundingBox, ref S[184]);
Val b_230 = J.Get(o_207, N.boundingBox, ref S[185]);
Val s_231 = J.M(J.M(a_229, N.getSize, ref S[186], (Val)new Three.Vector3()), N.divide, ref S[187], J.M(b_230, N.getSize, ref S[188], (Val)new Three.Vector3()));
Val c_232 = J.M(a_229, N.getCenter, ref S[189], (Val)new Three.Vector3());
Val m_233 = J.M(J.M(b_230, N.getCenter, ref S[190], (Val)new Three.Vector3()), N.multiply, ref S[191], s_231);
_ = J.M(o_207, N.scale, ref S[192], J.X(s_231, ref S[193]), J.Y(s_231, ref S[194]), J.Z(s_231, ref S[195]));
_ = J.M(o_207, N.translate, ref S[196], (J.Xn(c_232, ref S[197]) - J.Xn(m_233, ref S[198])), (J.Yn(c_232, ref S[199]) - J.Yn(m_233, ref S[200])), (J.Zn(c_232, ref S[201]) - J.Zn(m_233, ref S[202])));
}
} else if (bent_203) { return Val.Null;
} else if (J.Eq(t_201, (Val)("LatheGeometry"))) { if (!J.T(laid_199)) { return Val.Null;
}
_ = (o_207 = (Val)new Three.LatheGeometry(J.Get(p_200, N.points, ref S[203]), Lib.Max(J.N(J.Get(p_200, N.segments, ref S[204])), 44d)));
_ = J.M(o_207, N.deleteAttribute, ref S[205], "uv");
} else if (J.Eq(t_201, (Val)("SphereGeometry"))) { double n_234 = (round_22((J.N(J.Get(p_200, N.radius, ref S[206])) * S_204)) + 4d);
if (((J.N(J.Get(p_200, N.widthSegments, ref S[208])) >= n_234) || ((J.N(J.Get(p_200, N.widthSegments, ref S[210])) <= 5d) && ((J.N(J.Get(p_200, N.radius, ref S[212])) * S_204) > 0.5d)))) { return Val.Null;
}
double part_235 = (J.N(J.Get(p_200, N.thetaLength, ref S[213])) / Math.PI);
_ = (o_207 = (Val)new Three.SphereGeometry(J.Get(p_200, N.radius, ref S[214]), n_234, Lib.Max(J.N(J.Get(p_200, N.heightSegments, ref S[215])), (Lib.Round(((n_234 * 0.62d) * part_235)) + 1d)), J.Get(p_200, N.phiStart, ref S[216]), J.Get(p_200, N.phiLength, ref S[217]), J.Get(p_200, N.thetaStart, ref S[218]), J.Get(p_200, N.thetaLength, ref S[219])));
_ = J.M(o_207, N.deleteAttribute, ref S[220], "uv");
} else if (J.Eq(t_201, (Val)("TorusGeometry"))) { double R_236 = (J.N(J.Get(p_200, N.radius, ref S[221])) * S_204);
double ts_237 = ((R_236 < 0.6d) ? 20d : ((R_236 < 3d) ? 32d : 56d));
double rs_238 = (((J.N(J.Get(p_200, N.tube, ref S[223])) * S_204) < 0.12d) ? 6d : 12d);
if (((J.N(J.Get(p_200, N.radialSegments, ref S[225])) <= 4d) && ((J.N(J.Get(p_200, N.tube, ref S[227])) * S_204) > 0.3d))) { return Val.Null;
}
double f_239 = (J.N(J.Get(p_200, N.arc, ref S[228])) / 6.283185d);
_ = (o_207 = (Val)new Three.TorusGeometry(J.Get(p_200, N.radius, ref S[229]), J.Get(p_200, N.tube, ref S[230]), Lib.Max(J.N(J.Get(p_200, N.radialSegments, ref S[231])), (double)(J.I(rs_238) >> (J.I((J.T(Q_4) ? 0d : 1d)) & 31))), Lib.Max(J.N(J.Get(p_200, N.tubularSegments, ref S[232])), Lib.Round((ts_237 * f_239))), J.Get(p_200, N.arc, ref S[233])));
_ = J.M(o_207, N.deleteAttribute, ref S[234], "uv");
} else if (J.Eq(t_201, (Val)("CapsuleGeometry"))) { _ = (o_207 = (Val)new Three.CapsuleGeometry(J.Get(p_200, N.radius, ref S[235]), J.Len(p_200), 6d, Lib.Max(14d, J.N(J.Get(p_200, N.radialSegments, ref S[236])))));
_ = J.M(o_207, N.deleteAttribute, ref S[237], "uv");
}







if ((J.T(o_207) && !J.Eq(B_209, I_9))) { _ = J.M(o_207, N.applyMatrix4, ref S[238], B_209);
}
if (J.T(o_207)) { _ = grain_21(o_207, sc_196, axis_208, laid_199);
}
_ = J.M(cache_5, N.set, ref S[239], key_206, o_207);
return o_207;
}
public static double laidKind_24(Val o_240, Val g_241, Val m_242, Val sc_243) { if (J.Eq(J.Get(J.Get(o_240, N.userData, ref S[240]), N.look, ref S[241]), (Val)("brick"))) { return 1d;
}
if (J.Eq(J.Get(J.Get(o_240, N.userData, ref S[242]), N.look, ref S[243]), (Val)("straw"))) { return 3d;
}
Val p_244 = J.Get(g_241, N.parameters, ref S[244]);
if ((((!J.Eq(J.Get(g_241, N.type, ref S[245]), (Val)("CylinderGeometry")) || J.T(J.Get(J.Get(o_240, N.userData, ref S[246]), N.look, ref S[247]))) || !J.T(J.Get(m_242, N.isMeshLambertMaterial, ref S[248]))) || J.T(J.Get(o_240, N.isInstancedMesh, ref S[249])))) { return 0d;
}
_ = J.M(J.Get(m_242, N.color, ref S[250]), N.getHSL, ref S[251], hsl_25);
if ((J.N(J.Get(hsl_25, N.s, ref S[253])) > 0.5d)) { return 0d;
}
double R_245 = (J.N(J.Get(p_244, N.radiusBottom, ref S[254])) * J.Xn(sc_243, ref S[255]));
double T_246 = (J.N(J.Get(p_244, N.radiusTop, ref S[256])) * J.Xn(sc_243, ref S[257]));
double H_247 = (J.Gn(p_244, N.height, ref S[258]) * J.Yn(sc_243, ref S[259]));
return ((((((T_246 > 3.4d) && (H_247 > 0.9d)) && (H_247 < 1.7d)) && (R_245 > (T_246 * 0.8d))) && (R_245 < (T_246 * 0.95d))) ? 2d : ((((((R_245 > 0.6d) && (R_245 < 1.35d)) && (T_246 > (R_245 * 0.7d))) && (H_247 > 7d)) && !(J.Gn(J.Get(m_242, N.color, ref S[264]), N.r, ref S[265]) > (J.N(J.Get(J.Get(m_242, N.color, ref S[266]), N.b, ref S[267])) * 3d))) ? 1d : 0d));
}
public static Val soften_27(Val roots_248, double quality_249, Val levels_250) { Val mats_251 = default(Val);
Val left_252 = default(Val);
if (!J.Eq((Val)(quality_249), default(Val))) { _ = (Q_4 = quality_249);
}
if (J.T(levels_250)) { _ = (levelAt_26 = levels_250);
}
mats_251 = Lib.New_Set();
left_252 = J.A();
{ Arr t35 = J.It(J.M(J.A(), N.concat, ref S[268], roots_248)); for (int it35 = 0; it35 < t35.n; it35++) { Val root_254 = t35.a[it35];
{ _ = J.M(root_254, N.updateWorldMatrix, ref S[269], false, true);
_ = J.M(root_254, N.traverse, ref S[270], J.F1((_26, o_255) => { Val g_258 = default(Val);
if (((((!J.T(J.Get(o_255, N.isMesh, ref S[271])) || J.T(J.Get(o_255, N.isSkinnedMesh, ref S[272]))) || J.T(J.Get(J.Get(o_255, N.userData, ref S[273]), N.crisp, ref S[274]))) || !J.T(J.Get(o_255, N.geometry, ref S[275]))) || J.T(J.M(done_6, N.has, ref S[276], J.Get(o_255, N.geometry, ref S[277]))))) { return default(Val);
}
Val m_256 = J.Get(o_255, N.material, ref S[278]);
if ((((J.T(Lib.Array_isArray(m_256)) || !J.T(m_256)) || J.T(J.Get(m_256, N.isShaderMaterial, ref S[279]))) || J.T(J.Get(m_256, N.map, ref S[280])))) { return default(Val);
}
Val n_257 = Val.Null;
g_258 = J.Get(o_255, N.geometry, ref S[281]);
if (J.Eq(J.Get(g_258, N.type, ref S[282]), (Val)("CylinderGeometry"))) { Val s3_260 = J.M(o_255, N.getWorldScale, ref S[283], (Val)new Three.Vector3());
Val kind_261 = M_crag.columnKind_20(o_255, s3_260);
if ((J.T(J.Get(Lib.g_window, N.__crag, ref S[284])) && J.T(kind_261))) { _ = J.M(J.Get(Lib.g_window, N.__crag, ref S[285]), N.push, ref S[286], J.A(o_255, kind_261));
}
if ((J.T(kind_261) && M_crag.carve_21(o_255, s3_260, kind_261, Q_4, (J.NN(out Val t36, levelAt_26) ? J.C(t36, o_255) : default(Val))))) { _ = J.M(done_6, N.set, ref S[287], J.Get(o_255, N.geometry, ref S[288]), 1d);
return default(Val);
}
}
if ((J.T(J.Get(m_256, N.flatShading, ref S[289])) && !J.T(J.M(flat_7, N.has, ref S[290], m_256)))) { _ = J.M(flat_7, N.set, ref S[291], m_256, 1d);
}
Val isFlat_259 = J.M(flat_7, N.has, ref S[292], m_256);
if (J.T(isFlat_259)) { _ = J.M(mats_251, N.add, ref S[293], m_256);
}
if (((((J.T(J.GetK(TYPES_10, J.Get(g_258, N.type, ref S[294]))) && J.T(J.Get(g_258, N.parameters, ref S[295]))) && !J.T(J.Get(J.Get(g_258, N.attributes, ref S[296]), N.color, ref S[297]))) && !J.T(J.Get(m_256, N.vertexColors, ref S[298]))) && !(J.T(J.Get(m_256, N.isMeshBasicMaterial, ref S[299])) && J.Eq(J.Get(g_258, N.type, ref S[300]), (Val)("BoxGeometry"))))) { Val sc_262 = (Val)new Three.Vector3();
_ = J.M(o_255, N.getWorldScale, ref S[301], sc_262);
if ((J.T(J.Get(o_255, N.isInstancedMesh, ref S[302])) && J.T(J.Get(o_255, N.count, ref S[303])))) { Val im_263 = (Val)new Three.Matrix4();
_ = J.M(o_255, N.getMatrixAt, ref S[304], (double)(J.I(J.N(J.Get(o_255, N.count, ref S[305]))) >> (J.I(1d) & 31)), im_263);
Val s2_264 = J.M((Val)new Three.Vector3(), N.setFromMatrixScale, ref S[306], im_263);
if ((J.Xn(s2_264, ref S[308]) > 0.01d)) { _ = J.M(sc_262, N.multiply, ref S[309], s2_264);
}
}
_ = J.Set(sc_262, N.x, ref S[311], Lib.Max(0.02d, Math.Abs(J.Xn(sc_262, ref S[310]))));
_ = J.Set(sc_262, N.y, ref S[313], Lib.Max(0.02d, Math.Abs(J.Yn(sc_262, ref S[312]))));
_ = J.Set(sc_262, N.z, ref S[315], Lib.Max(0.02d, Math.Abs(J.Zn(sc_262, ref S[314]))));
if (J.NN(out Val t37, J.Get(m_256, N.color, ref S[316]))) { _ = J.M(t37, N.getHSL, ref S[317], hsl_25); }
_ = (n_257 = remake_23(g_258, sc_262, isFlat_259, (J.N(J.Get(hsl_25, N.l, ref S[319])) > 0.8d), laidKind_24(o_255, g_258, m_256, sc_262)));
}
if (J.T(n_257)) { _ = J.M(done_6, N.set, ref S[320], n_257, 1d);
if ((J.T(J.Get(o_255, N.isInstancedMesh, ref S[321])) && J.T(J.M(Lib.Object_keys(J.Get(g_258, N.attributes, ref S[322])), N.some, ref S[323], J.F1((_27, k_265) => J.Get(J.GetK(J.Get(g_258, N.attributes, ref S[324]), k_265), N.isInstancedBufferAttribute, ref S[325])))))) { _ = J.M(left_252, N.push, ref S[326], o_255);
return default(Val);
}
_ = J.Set(o_255, N.geometry, ref S[327], n_257);
} else if (J.T(isFlat_259)) { _ = J.M(left_252, N.push, ref S[328], o_255);
}

return default(Val);
}));
} } }
Val fl_253 = Lib.New_Map();
{ Arr t38 = J.It(left_252); for (int it38 = 0; it38 < t38.n; it38++) { Val o_266 = t38.a[it38];
{ Val g_267 = J.Get(o_266, N.geometry, ref S[329]);
if (J.T(J.M(done_6, N.has, ref S[330], g_267))) { continue;
}
Val f_268 = J.M(fl_253, N.get, ref S[331], g_267);
if (!J.T(f_268)) { _ = (f_268 = (J.T(J.Get(g_267, N.index, ref S[332])) ? J.M(g_267, N.toNonIndexed, ref S[333]) : g_267));
if (!J.Eq(f_268, g_267)) { _ = J.M(f_268, N.computeVertexNormals, ref S[334]);
_ = J.Set(f_268, N.userData, ref S[336], J.Get(g_267, N.userData, ref S[335]));
} else { _ = J.M(f_268, N.computeVertexNormals, ref S[337]);
}
_ = J.M(done_6, N.set, ref S[338], f_268, 1d);
_ = J.M(fl_253, N.set, ref S[339], g_267, f_268);
}
_ = J.Set(o_266, N.geometry, ref S[340], f_268);
} } }
{ Arr t40 = J.It(mats_251); for (int it40 = 0; it40 < t40.n; it40++) { Val m_269 = t40.a[it40];
{ if (J.T(J.Get(m_269, N.flatShading, ref S[341]))) { _ = J.Set(m_269, N.flatShading, ref S[342], false);
_ = J.Set(m_269, N.needsUpdate, ref S[343], true);
}
} } }
return default(Val);
}
}
}

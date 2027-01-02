// Written by unity/tools/translate from src/soften.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_soften {
static readonly Site[] S = new Site[338];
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
static Arr kept256;
static Arr kept257;
static Arr kept258;
static Arr kept259;
static Arr kept260;
static Arr kept261;
static Arr kept262;
static Arr kept263;
static Arr kept264;
static Arr kept265;
static Arr kept266;
static Arr kept267;
static Val softBox_13_c; public static Val softBox_13_v { get { if (!J.NN(softBox_13_c)) softBox_13_c = J.F4((_, a0, a1, a2, a3) => softBox_13(J.N(a0), J.N(a1), J.N(a2), a3)); return softBox_13_c; } }
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; Q_4 = default(double); cache_5 = default(Val); done_6 = default(Val); flat_7 = default(Val); v_8 = default(Val); I_9 = default(Val); TYPES_10 = default(Val); PHI_15 = default(double); FACES_16 = default(Val); balls_18 = default(Val); hsl_25 = default(Val); levelAt_26 = default(Val); }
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
{ Arr t1 = (kept256 ??= J.It(J.A((-1d), 1d))); for (int it1 = 0; it1 < t1.n; it1++) { Val a_136 = t1.a[it1];
{ { Arr t2 = (kept257 ??= J.It(J.A((-1d), 1d))); for (int it2 = 0; it2 < t2.n; it2++) { Val b_137 = t2.a[it2];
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
{ Arr t4 = (kept258 ??= J.It(J.A((-1d), 1d))); for (int it4 = 0; it4 < t4.n; it4++) { Val x_50 = t4.a[it4];
{ { Arr t5 = (kept259 ??= J.It(J.A((-1d), 1d))); for (int it5 = 0; it5 < t5.n; it5++) { Val y_51 = t5.a[it5];
{ { Arr t6 = (kept260 ??= J.It(J.A((-1d), 1d))); for (int it6 = 0; it6 < t6.n; it6++) { Val z_52 = t6.a[it6];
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
{ Arr t7 = (kept261 ??= J.It(J.A((-1d), 1d))); for (int it7 = 0; it7 < t7.n; it7++) { Val sa_70 = t7.a[it7];
{ Val c_71(double su_72, double st_73) { Val s_74 = J.A(0d, 0d, 0d);
_ = J.SetK(s_74, a_67, sa_70);
_ = J.SetK(s_74, u_68, su_72);
_ = J.SetK(s_74, t_69, st_73);
return J.GetK(id_44, key_45(s_74, a_67));
}
_ = quad_47(c_71((-1d), (-1d)), c_71(1d, (-1d)), c_71(1d, 1d), c_71((-1d), 1d));
} } }
{ Arr t8 = (kept262 ??= J.It(J.A((-1d), 1d))); for (int it8 = 0; it8 < t8.n; it8++) { Val su_75 = t8.a[it8];
{ { Arr t9 = (kept263 ??= J.It(J.A((-1d), 1d))); for (int it9 = 0; it9 < t9.n; it9++) { Val st_76 = t9.a[it9];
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
{ Arr t10 = (kept264 ??= J.It(J.A((-1d), 1d))); for (int it10 = 0; it10 < t10.n; it10++) { Val x_81 = t10.a[it10];
{ { Arr t11 = (kept265 ??= J.It(J.A((-1d), 1d))); for (int it11 = 0; it11 < t11.n; it11++) { Val y_82 = t11.a[it11];
{ { Arr t12 = (kept266 ??= J.It(J.A((-1d), 1d))); for (int it12 = 0; it12 < t12.n; it12++) { Val z_83 = t12.a[it12];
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
for (; (i_107 < J.N(N_88)); i_107++) { { { Arr t13 = (kept267 ??= J.It(J.A((-1d), 1d))); for (int it13 = 0; it13 < t13.n; it13++) { Val e_108 = t13.a[it13];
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
Val same_176 = Lib.Quick_fit(a_169, b_170, X_171, Y_172);
if (J.T(same_176)) { return I_9;
}
Val A_177 = J.M((Val)new Three.Matrix4(), N.fromArray, ref S[60], X_171);
if ((Math.Abs(J.N(J.M(A_177, N.determinant, ref S[62]))) < 1e-12d)) { return Val.Null;
}
_ = J.M(J.M(A_177, N.invert, ref S[63]), N.premultiply, ref S[64], J.M((Val)new Three.Matrix4(), N.fromArray, ref S[65], Y_172));
_ = J.M(g_166, N.computeBoundingSphere, ref S[66]);
double tol_178 = (J.N(J.Get(J.Get(g_166, N.boundingSphere, ref S[67]), N.radius, ref S[68])) * 0.004d);
{ double i_179 = 0d;
for (; (i_179 < J.N(n_173)); i_179++) { { _ = J.M(J.M(v_8, N.fromBufferAttribute, ref S[69], a_169, i_179), N.applyMatrix4, ref S[70], A_177);
if ((((Math.Abs((J.Xn(v_8, ref S[77]) - J.N(J.M(b_170, N.getX, ref S[78], i_179)))) + Math.Abs((J.Yn(v_8, ref S[79]) - J.N(J.M(b_170, N.getY, ref S[80], i_179))))) + Math.Abs((J.Zn(v_8, ref S[81]) - J.N(J.M(b_170, N.getZ, ref S[82], i_179))))) > tol_178)) { return Val.Null;
}
} } }
return A_177;
}
public static Val grain_21(Val g_180, Val sc_181, double axis_182, double laid_183) { Val p_184 = J.Get(J.Get(g_180, N.attributes, ref S[83]), N.position, ref S[84]);
Val N_185 = J.Get(J.Get(g_180, N.attributes, ref S[85]), N.normal, ref S[86]);
Val a_186 = Lib.New_Float32Array((J.N(J.Get(p_184, N.count, ref S[87])) * 4d));
double u_187 = ((axis_182 + 1d) % 3d);
double t_188 = ((axis_182 + 2d) % 3d);
Val c_189 = J.A(0d, 0d, 0d);
{ double i_190 = 0d;
for (; (i_190 < J.N(J.Get(p_184, N.count, ref S[89]))); i_190++) { { _ = J.SetK(c_189, 0d, (J.N(J.M(p_184, N.getX, ref S[90], i_190)) * J.Xn(sc_181, ref S[91])));
_ = J.SetK(c_189, 1d, (J.N(J.M(p_184, N.getY, ref S[92], i_190)) * J.Yn(sc_181, ref S[93])));
_ = J.SetK(c_189, 2d, (J.N(J.M(p_184, N.getZ, ref S[94], i_190)) * J.Zn(sc_181, ref S[95])));
_ = J.SetK(a_186, (i_190 * 4d), J.At(c_189, t_188));
_ = J.SetK(a_186, ((i_190 * 4d) + 1d), J.At(c_189, axis_182));
_ = J.SetK(a_186, ((i_190 * 4d) + 2d), J.At(c_189, u_187));
_ = J.SetK(a_186, ((i_190 * 4d) + 3d), (!J.T(laid_183) ? 2d : ((laid_183 == 3d) ? 5d : ((Math.Abs(J.N(J.M(N_185, N.getY, ref S[97], i_190))) < 0.5d) ? 3d : ((laid_183 == 2d) ? 4d : 2d)))));
} } }
_ = J.M(g_180, N.setAttribute, ref S[98], "aSoft", (Val)new Three.BufferAttribute(a_186, 4d));
return g_180;
}
public static double round_22(double r_191) => (J.T(out double t16, (double)(J.I(((r_191 < 0.12d) ? 8d : ((r_191 < 0.4d) ? 12d : ((r_191 < 1.4d) ? 18d : ((r_191 < 5d) ? 28d : 40d))))) >> (J.I((J.T(Q_4) ? 0d : 1d)) & 31))) ? t16 : 4d);
public static Val remake_23(Val g_192, Val sc_193, Val isFlat_194, bool pale_195, double laid_196) { Val p_197 = J.Get(g_192, N.parameters, ref S[99]);
Val t_198 = J.Get(g_192, N.type, ref S[100]);
Val A_199 = change_20(g_192, default(Val));
bool bent_200 = !J.T(A_199);
double S_201 = Lib.Max(Lib.Max(J.Xn(sc_193, ref S[101]), J.Yn(sc_193, ref S[102])), J.Zn(sc_193, ref S[103]));
Val sk_202 = J.M(J.M(J.A(J.X(sc_193, ref S[104]), J.Y(sc_193, ref S[105]), J.Z(sc_193, ref S[106])), N.map, ref S[107], J.F1((_19, x_207) => J.M(x_207, N.toPrecision, ref S[108], 2d))), N.join, ref S[109]);
Val key_203 = J.M(J.A(t_198, (J.Eq(t_198, (Val)("LatheGeometry")) ? J.Get(g_192, N.uuid, ref S[110]) : (Val)("")), J.M(J.M(Lib.Object_values(p_197), N.map, ref S[111], J.F1((_20, x_208) => ((J.TypeOf(x_208) == "number") ? (Val)(J.N(J.M(x_208, N.toFixed, ref S[112], 4d))) : x_208))), N.join, ref S[113]), sk_202, isFlat_194, pale_195, laid_196, (bent_200 ? J.Get(g_192, N.uuid, ref S[114]) : J.M(J.M(J.Get(A_199, N.elements, ref S[115]), N.map, ref S[116], J.F1((_21, e_209) => J.M(e_209, N.toFixed, ref S[117], 3d))), N.join, ref S[118]))), N.join, ref S[119], "|");
if (J.T(J.M(cache_5, N.has, ref S[120], key_203))) { return J.M(cache_5, N.get, ref S[121], key_203);
}
Val o_204 = Val.Null;
double axis_205 = 1d;
Val B_206 = (J.T(out Val t17, A_199) ? t17 : I_9);
if (J.Eq(t_198, (Val)("BoxGeometry"))) { double e_212 = default(double);
if ((bent_200 || (((J.N((J.T(out Val t21, J.Get(p_197, N.widthSegments, ref S[125])) ? t21 : (Val)(1d))) * J.N((J.T(out Val t22, J.Get(p_197, N.heightSegments, ref S[126])) ? t22 : (Val)(1d)))) * J.N((J.T(out Val t23, J.Get(p_197, N.depthSegments, ref S[127])) ? t23 : (Val)(1d)))) > 1d))) { return Val.Null;
}
Val D_210 = J.A(J.Get(p_197, N.width, ref S[128]), J.Get(p_197, N.height, ref S[129]), J.Get(p_197, N.depth, ref S[130]));
Val W_211 = J.M(D_210, N.map, ref S[131], J.F2((_22, x_213, i_214) => (Val)((J.N(x_213) * J.N(J.GetK(J.A(J.X(sc_193, ref S[132]), J.Y(sc_193, ref S[133]), J.Z(sc_193, ref S[134])), i_214))))));
e_212 = Lib.Min(0.2d, (J.N(Lib.Math_minN(J.A0().AddAll(W_211))) * 0.2d));
_ = (o_204 = J.CSN(softBox_13_v, default(Val), J.A0().AddAll(D_210).Add(J.M(W_211, N.map, ref S[135], J.F2((_23, x_215, i_216) => (Val)((e_212 / Lib.Max(0.000001d, J.N(J.GetK(J.A(J.X(sc_193, ref S[136]), J.Y(sc_193, ref S[137]), J.Z(sc_193, ref S[138])), i_216))))))))));
_ = (axis_205 = J.N(J.M(W_211, N.indexOf, ref S[139], Lib.Math_maxN(J.A0().AddAll(W_211)))));
} else if ((J.Eq(t_198, (Val)("CylinderGeometry")) || J.Eq(t_198, (Val)("ConeGeometry")))) { if (((J.T(J.Get(p_197, N.openEnded, ref S[140])) || (J.N(J.Get(p_197, N.thetaLength, ref S[142])) < 6.28d)) || ((!bent_200 && (J.N(J.Get(p_197, N.heightSegments, ref S[144])) > 1d)) && J.T(0d)))) { return Val.Null;
}
Val rt_217 = (J.NN(out Val t24, J.Get(p_197, N.radiusTop, ref S[145])) ? t24 : (Val)(0d));
Val rb_218 = (J.NN(out Val t25, J.Get(p_197, N.radiusBottom, ref S[146])) ? t25 : J.Get(p_197, N.radius, ref S[147]));
double r_219 = Lib.Max(J.N(rt_217), J.N(rb_218));
double R_220 = (r_219 * Lib.Max(J.Xn(sc_193, ref S[148]), J.Zn(sc_193, ref S[149])));
Val n_221 = J.Get(p_197, N.radialSegments, ref S[150]);
double thin_222 = Lib.Min(R_220, (J.N(J.Get(p_197, N.height, ref S[151])) * J.Yn(sc_193, ref S[152])));
Val cut_223 = (J.T(out Val t26, (Val)((((!bent_200 && !J.T(laid_196)) && (J.N(n_221) <= 6d)) && (R_220 > 0.35d)))) ? (J.T(out Val t28, isFlat_194) ? t28 : (Val)((J.N(n_221) <= 4d))) : t26);
if ((J.N(rb_218) < 0.001d)) { return Val.Null;
}
_ = (o_204 = softCyl_14(J.N(rt_217), J.N(rb_218), J.N(J.Get(p_197, N.height, ref S[153])), (J.T(cut_223) ? n_221 : (Val)(Lib.Max(J.N(n_221), round_22(R_220)))), (J.T(out Val t29, J.Get(p_197, N.thetaStart, ref S[154])) ? t29 : (Val)(0d)), cut_223, (Lib.Min(0.22d, (thin_222 * 0.22d)) / S_201), ((bent_200 || (laid_196 == 3d)) ? 0.09d : 0d)));
if (bent_200) { _ = J.M(g_192, N.computeBoundingBox, ref S[155]);
Val a_224 = J.Get(g_192, N.boundingBox, ref S[156]);
_ = J.M(o_204, N.translate, ref S[157], ((J.Xn(J.Get(a_224, N.min, ref S[158]), ref S[159]) + J.Xn(J.Get(a_224, N.max, ref S[160]), ref S[161])) / 2d), ((J.Yn(J.Get(a_224, N.min, ref S[162]), ref S[163]) + J.Yn(J.Get(a_224, N.max, ref S[164]), ref S[165])) / 2d), ((J.Zn(J.Get(a_224, N.min, ref S[166]), ref S[167]) + J.Zn(J.Get(a_224, N.max, ref S[168]), ref S[169])) / 2d));
}
} else if ((J.Eq(t_198, (Val)("DodecahedronGeometry")) || J.Eq(t_198, (Val)("IcosahedronGeometry")))) { double R_225 = (J.N(J.Get(p_197, N.radius, ref S[170])) * S_201);
if ((R_225 < 0.05d)) { return Val.Null;
}
_ = (o_204 = softRock_19(J.Get(p_197, N.radius, ref S[171]), (((R_225 < 0.4d) ? 1d : ((R_225 < 2d) ? 3d : 5d)) - (J.T(Q_4) ? 0d : 1d)), (Val)((bent_200 ? (J.N(J.Get(g_192, N.id, ref S[172])) % 7d) : (Lib.Round((J.N(J.Get(p_197, N.radius, ref S[173])) * 31d)) % 7d))), (Val)((pale_195 || (J.N((J.T(out Val t32, J.Get(p_197, N.detail, ref S[175])) ? t32 : (Val)(0d))) > 0d)))));
if (bent_200) { _ = J.M(g_192, N.computeBoundingBox, ref S[176]);
_ = J.M(o_204, N.computeBoundingBox, ref S[177]);
Val a_226 = J.Get(g_192, N.boundingBox, ref S[178]);
Val b_227 = J.Get(o_204, N.boundingBox, ref S[179]);
Val s_228 = J.M(J.M(a_226, N.getSize, ref S[180], (Val)new Three.Vector3()), N.divide, ref S[181], J.M(b_227, N.getSize, ref S[182], (Val)new Three.Vector3()));
Val c_229 = J.M(a_226, N.getCenter, ref S[183], (Val)new Three.Vector3());
Val m_230 = J.M(J.M(b_227, N.getCenter, ref S[184], (Val)new Three.Vector3()), N.multiply, ref S[185], s_228);
_ = J.M(o_204, N.scale, ref S[186], J.X(s_228, ref S[187]), J.Y(s_228, ref S[188]), J.Z(s_228, ref S[189]));
_ = J.M(o_204, N.translate, ref S[190], (J.Xn(c_229, ref S[191]) - J.Xn(m_230, ref S[192])), (J.Yn(c_229, ref S[193]) - J.Yn(m_230, ref S[194])), (J.Zn(c_229, ref S[195]) - J.Zn(m_230, ref S[196])));
}
} else if (bent_200) { return Val.Null;
} else if (J.Eq(t_198, (Val)("LatheGeometry"))) { if (!J.T(laid_196)) { return Val.Null;
}
_ = (o_204 = (Val)new Three.LatheGeometry(J.Get(p_197, N.points, ref S[197]), Lib.Max(J.N(J.Get(p_197, N.segments, ref S[198])), 44d)));
_ = J.M(o_204, N.deleteAttribute, ref S[199], "uv");
} else if (J.Eq(t_198, (Val)("SphereGeometry"))) { double n_231 = (round_22((J.N(J.Get(p_197, N.radius, ref S[200])) * S_201)) + 4d);
if (((J.N(J.Get(p_197, N.widthSegments, ref S[202])) >= n_231) || ((J.N(J.Get(p_197, N.widthSegments, ref S[204])) <= 5d) && ((J.N(J.Get(p_197, N.radius, ref S[206])) * S_201) > 0.5d)))) { return Val.Null;
}
double part_232 = (J.N(J.Get(p_197, N.thetaLength, ref S[207])) / Math.PI);
_ = (o_204 = (Val)new Three.SphereGeometry(J.Get(p_197, N.radius, ref S[208]), n_231, Lib.Max(J.N(J.Get(p_197, N.heightSegments, ref S[209])), (Lib.Round(((n_231 * 0.62d) * part_232)) + 1d)), J.Get(p_197, N.phiStart, ref S[210]), J.Get(p_197, N.phiLength, ref S[211]), J.Get(p_197, N.thetaStart, ref S[212]), J.Get(p_197, N.thetaLength, ref S[213])));
_ = J.M(o_204, N.deleteAttribute, ref S[214], "uv");
} else if (J.Eq(t_198, (Val)("TorusGeometry"))) { double R_233 = (J.N(J.Get(p_197, N.radius, ref S[215])) * S_201);
double ts_234 = ((R_233 < 0.6d) ? 20d : ((R_233 < 3d) ? 32d : 56d));
double rs_235 = (((J.N(J.Get(p_197, N.tube, ref S[217])) * S_201) < 0.12d) ? 6d : 12d);
if (((J.N(J.Get(p_197, N.radialSegments, ref S[219])) <= 4d) && ((J.N(J.Get(p_197, N.tube, ref S[221])) * S_201) > 0.3d))) { return Val.Null;
}
double f_236 = (J.N(J.Get(p_197, N.arc, ref S[222])) / 6.283185d);
_ = (o_204 = (Val)new Three.TorusGeometry(J.Get(p_197, N.radius, ref S[223]), J.Get(p_197, N.tube, ref S[224]), Lib.Max(J.N(J.Get(p_197, N.radialSegments, ref S[225])), (double)(J.I(rs_235) >> (J.I((J.T(Q_4) ? 0d : 1d)) & 31))), Lib.Max(J.N(J.Get(p_197, N.tubularSegments, ref S[226])), Lib.Round((ts_234 * f_236))), J.Get(p_197, N.arc, ref S[227])));
_ = J.M(o_204, N.deleteAttribute, ref S[228], "uv");
} else if (J.Eq(t_198, (Val)("CapsuleGeometry"))) { _ = (o_204 = (Val)new Three.CapsuleGeometry(J.Get(p_197, N.radius, ref S[229]), J.Len(p_197), 6d, Lib.Max(14d, J.N(J.Get(p_197, N.radialSegments, ref S[230])))));
_ = J.M(o_204, N.deleteAttribute, ref S[231], "uv");
}







if ((J.T(o_204) && !J.Eq(B_206, I_9))) { _ = J.M(o_204, N.applyMatrix4, ref S[232], B_206);
}
if (J.T(o_204)) { _ = grain_21(o_204, sc_193, axis_205, laid_196);
}
_ = J.M(cache_5, N.set, ref S[233], key_203, o_204);
return o_204;
}
public static double laidKind_24(Val o_237, Val g_238, Val m_239, Val sc_240) { if (J.Eq(J.Get(J.Get(o_237, N.userData, ref S[234]), N.look, ref S[235]), (Val)("brick"))) { return 1d;
}
if (J.Eq(J.Get(J.Get(o_237, N.userData, ref S[236]), N.look, ref S[237]), (Val)("straw"))) { return 3d;
}
Val p_241 = J.Get(g_238, N.parameters, ref S[238]);
if ((((!J.Eq(J.Get(g_238, N.type, ref S[239]), (Val)("CylinderGeometry")) || J.T(J.Get(J.Get(o_237, N.userData, ref S[240]), N.look, ref S[241]))) || !J.T(J.Get(m_239, N.isMeshLambertMaterial, ref S[242]))) || J.T(J.Get(o_237, N.isInstancedMesh, ref S[243])))) { return 0d;
}
_ = J.M(J.Get(m_239, N.color, ref S[244]), N.getHSL, ref S[245], hsl_25);
if ((J.N(J.Get(hsl_25, N.s, ref S[247])) > 0.5d)) { return 0d;
}
double R_242 = (J.N(J.Get(p_241, N.radiusBottom, ref S[248])) * J.Xn(sc_240, ref S[249]));
double T_243 = (J.N(J.Get(p_241, N.radiusTop, ref S[250])) * J.Xn(sc_240, ref S[251]));
double H_244 = (J.N(J.Get(p_241, N.height, ref S[252])) * J.Yn(sc_240, ref S[253]));
return ((((((T_243 > 3.4d) && (H_244 > 0.9d)) && (H_244 < 1.7d)) && (R_242 > (T_243 * 0.8d))) && (R_242 < (T_243 * 0.95d))) ? 2d : ((((((R_242 > 0.6d) && (R_242 < 1.35d)) && (T_243 > (R_242 * 0.7d))) && (H_244 > 7d)) && !(J.Gn(J.Get(m_239, N.color, ref S[258]), N.r, ref S[259]) > (J.N(J.Get(J.Get(m_239, N.color, ref S[260]), N.b, ref S[261])) * 3d))) ? 1d : 0d));
}
public static Val soften_27(Val roots_245, double quality_246, Val levels_247) { Val mats_248 = default(Val);
Val left_249 = default(Val);
if (!J.Eq((Val)(quality_246), default(Val))) { _ = (Q_4 = quality_246);
}
if (J.T(levels_247)) { _ = (levelAt_26 = levels_247);
}
mats_248 = Lib.New_Set();
left_249 = J.A();
{ Arr t33 = J.It(J.M(J.A(), N.concat, ref S[262], roots_245)); for (int it33 = 0; it33 < t33.n; it33++) { Val root_251 = t33.a[it33];
{ _ = J.M(root_251, N.updateWorldMatrix, ref S[263], false, true);
_ = J.M(root_251, N.traverse, ref S[264], J.F1((_26, o_252) => { Val g_255 = default(Val);
if (((((!J.T(J.Get(o_252, N.isMesh, ref S[265])) || J.T(J.Get(o_252, N.isSkinnedMesh, ref S[266]))) || J.T(J.Get(J.Get(o_252, N.userData, ref S[267]), N.crisp, ref S[268]))) || !J.T(J.Get(o_252, N.geometry, ref S[269]))) || J.T(J.M(done_6, N.has, ref S[270], J.Get(o_252, N.geometry, ref S[271]))))) { return default(Val);
}
Val m_253 = J.Get(o_252, N.material, ref S[272]);
if ((((J.T(Lib.Array_isArray(m_253)) || !J.T(m_253)) || J.T(J.Get(m_253, N.isShaderMaterial, ref S[273]))) || J.T(J.Get(m_253, N.map, ref S[274])))) { return default(Val);
}
Val n_254 = Val.Null;
g_255 = J.Get(o_252, N.geometry, ref S[275]);
if (J.Eq(J.Get(g_255, N.type, ref S[276]), (Val)("CylinderGeometry"))) { Val s3_257 = J.M(o_252, N.getWorldScale, ref S[277], (Val)new Three.Vector3());
Val kind_258 = M_crag.columnKind_20(o_252, s3_257);
if ((J.T(J.Get(Lib.g_window, N.__crag, ref S[278])) && J.T(kind_258))) { _ = J.M(J.Get(Lib.g_window, N.__crag, ref S[279]), N.push, ref S[280], J.A(o_252, kind_258));
}
if ((J.T(kind_258) && M_crag.carve_21(o_252, s3_257, kind_258, Q_4, (J.NN(out Val t34, levelAt_26) ? J.C(t34, o_252) : default(Val))))) { _ = J.M(done_6, N.set, ref S[281], J.Get(o_252, N.geometry, ref S[282]), 1d);
return default(Val);
}
}
if ((J.T(J.Get(m_253, N.flatShading, ref S[283])) && !J.T(J.M(flat_7, N.has, ref S[284], m_253)))) { _ = J.M(flat_7, N.set, ref S[285], m_253, 1d);
}
Val isFlat_256 = J.M(flat_7, N.has, ref S[286], m_253);
if (J.T(isFlat_256)) { _ = J.M(mats_248, N.add, ref S[287], m_253);
}
if (((((J.T(J.GetK(TYPES_10, J.Get(g_255, N.type, ref S[288]))) && J.T(J.Get(g_255, N.parameters, ref S[289]))) && !J.T(J.Get(J.Get(g_255, N.attributes, ref S[290]), N.color, ref S[291]))) && !J.T(J.Get(m_253, N.vertexColors, ref S[292]))) && !(J.T(J.Get(m_253, N.isMeshBasicMaterial, ref S[293])) && J.Eq(J.Get(g_255, N.type, ref S[294]), (Val)("BoxGeometry"))))) { Val sc_259 = (Val)new Three.Vector3();
_ = J.M(o_252, N.getWorldScale, ref S[295], sc_259);
if ((J.T(J.Get(o_252, N.isInstancedMesh, ref S[296])) && J.T(J.Get(o_252, N.count, ref S[297])))) { Val im_260 = (Val)new Three.Matrix4();
_ = J.M(o_252, N.getMatrixAt, ref S[298], (double)(J.I(J.N(J.Get(o_252, N.count, ref S[299]))) >> (J.I(1d) & 31)), im_260);
Val s2_261 = J.M((Val)new Three.Vector3(), N.setFromMatrixScale, ref S[300], im_260);
if ((J.Xn(s2_261, ref S[302]) > 0.01d)) { _ = J.M(sc_259, N.multiply, ref S[303], s2_261);
}
}
_ = J.Set(sc_259, N.x, ref S[305], Lib.Max(0.02d, Math.Abs(J.Xn(sc_259, ref S[304]))));
_ = J.Set(sc_259, N.y, ref S[307], Lib.Max(0.02d, Math.Abs(J.Yn(sc_259, ref S[306]))));
_ = J.Set(sc_259, N.z, ref S[309], Lib.Max(0.02d, Math.Abs(J.Zn(sc_259, ref S[308]))));
if (J.NN(out Val t35, J.Get(m_253, N.color, ref S[310]))) { _ = J.M(t35, N.getHSL, ref S[311], hsl_25); }
_ = (n_254 = remake_23(g_255, sc_259, isFlat_256, (J.N(J.Get(hsl_25, N.l, ref S[313])) > 0.8d), laidKind_24(o_252, g_255, m_253, sc_259)));
}
if (J.T(n_254)) { _ = J.M(done_6, N.set, ref S[314], n_254, 1d);
if ((J.T(J.Get(o_252, N.isInstancedMesh, ref S[315])) && J.T(J.M(Lib.Object_keys(J.Get(g_255, N.attributes, ref S[316])), N.some, ref S[317], J.F1((_27, k_262) => J.Get(J.GetK(J.Get(g_255, N.attributes, ref S[318]), k_262), N.isInstancedBufferAttribute, ref S[319])))))) { _ = J.M(left_249, N.push, ref S[320], o_252);
return default(Val);
}
_ = J.Set(o_252, N.geometry, ref S[321], n_254);
} else if (J.T(isFlat_256)) { _ = J.M(left_249, N.push, ref S[322], o_252);
}

return default(Val);
}));
} } }
Val fl_250 = Lib.New_Map();
{ Arr t36 = J.It(left_249); for (int it36 = 0; it36 < t36.n; it36++) { Val o_263 = t36.a[it36];
{ Val g_264 = J.Get(o_263, N.geometry, ref S[323]);
if (J.T(J.M(done_6, N.has, ref S[324], g_264))) { continue;
}
Val f_265 = J.M(fl_250, N.get, ref S[325], g_264);
if (!J.T(f_265)) { _ = (f_265 = (J.T(J.Get(g_264, N.index, ref S[326])) ? J.M(g_264, N.toNonIndexed, ref S[327]) : g_264));
if (!J.Eq(f_265, g_264)) { _ = J.M(f_265, N.computeVertexNormals, ref S[328]);
_ = J.Set(f_265, N.userData, ref S[330], J.Get(g_264, N.userData, ref S[329]));
} else { _ = J.M(f_265, N.computeVertexNormals, ref S[331]);
}
_ = J.M(done_6, N.set, ref S[332], f_265, 1d);
_ = J.M(fl_250, N.set, ref S[333], g_264, f_265);
}
_ = J.Set(o_263, N.geometry, ref S[334], f_265);
} } }
{ Arr t38 = J.It(mats_248); for (int it38 = 0; it38 < t38.n; it38++) { Val m_266 = t38.a[it38];
{ if (J.T(J.Get(m_266, N.flatShading, ref S[335]))) { _ = J.Set(m_266, N.flatShading, ref S[336], false);
_ = J.Set(m_266, N.needsUpdate, ref S[337], true);
}
} } }
return default(Val);
}
}
}

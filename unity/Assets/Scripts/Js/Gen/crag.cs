// Written by unity/tools/translate from src/crag.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_crag {
static readonly Site[] S = new Site[239];
static readonly Lit L0 = new Lit(N.main, N.mist, N.gale, N.dusk, N.hush, N.cap, N.echo, N.prism, N.storm, N.wool, N.clock, N.tee, N.tind, N.bub, N.tide, N.rime, N.gliss, N.bloom, N.dune, N.ring, N.year, N.weir, N.trun, N.lode, N.slip, N.sway, N.span, N.mum, N.moon, N.cinder, N.sun);
static readonly Lit L1 = new Lit(N.vertexColors, N.side, N.emissive, N.emissiveIntensity);
static readonly Lit L2 = new Lit(N.seed, N.q);
static readonly Lit L3 = new Lit(N.seed, N.q, N.col, N.lip);
public static Val LIP_10;
public static Val rockMat_13;
public static Val cache_15;
public static Val hsl_16;
public static Val one_17;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; LIP_10 = default(Val); rockMat_13 = default(Val); cache_15 = default(Val); hsl_16 = default(Val); one_17 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_shaders.Init();
Main();
}
static Val Main() { Val self = default(Val);
LIP_10 = J.O(L0, 5599278d, 4876874d, 6979648d, 4868706d, Val.Null, 4612156d, 9086606d, 6970024d, 6191714d, 7244864d, 5926976d, 9079370d, 11045960d, 5148280d, 5933666d, 15266554d, 15660283d, 4164148d, Val.Null, 6978136d, 7241792d, 6061120d, 8026696d, 5925456d, 10123850d, 4876852d, 6979664d, 6061120d, Val.Null, Val.Null, Val.Null);
rockMat_13 = (Val)J.O0();
cache_15 = Lib.New_Map();
hsl_16 = (Val)J.O0();
one_17 = (Val)new Three.Vector3();
return default(Val);
}
public static double fr_4(double x_22) => (x_22 - Math.Floor(x_22));
public static double h2_5(double a_23, double b_24) => fr_4((Lib.Sin(((a_23 * 127.1d) + (b_24 * 311.7d))) * 43758.5453d));
public static double sm_6(double t_25) => ((t_25 * t_25) * (3d - (2d * t_25)));
public static double mix_7(double a_26, double b_27, double t_28) => (a_26 + ((b_27 - a_26) * t_28));
public static double clamp_8(double x_29) => Lib.Max(0d, Lib.Min(1d, x_29));
public static double round_9(double a_30, double n_31, double s_32) { double x_33 = (fr_4((a_30 / 6.283185d)) * n_31);
double i_34 = Math.Floor(x_33);
double t_35 = sm_6((x_33 - i_34));
return mix_7(h2_5((i_34 % n_31), s_32), h2_5(((i_34 + 1d) % n_31), s_32), t_35);
}
public static Val cragGeo_11(double rt_36, double rb_37, double h_38, Val p7_3) { Val t1 = J.Def(p7_3) ? p7_3 : (Val)J.O0();
Val t2 = J.Get(t1, N.seed, ref S[0]);
if (!J.Def(t2)) t2 = (Val)(1d);
Val seed_39 = t2;
Val col_40 = J.Get(t1, N.col, ref S[1]);
Val t3 = J.Get(t1, N.lip, ref S[2]);
if (!J.Def(t3)) t3 = Val.Null;
Val lip_41 = t3;
Val t4 = J.Get(t1, N.q, ref S[3]);
if (!J.Def(t4)) t4 = (Val)(1d);
Val q_42 = t4;
double big_43 = default(double);
Val cols_47 = default(Val);
double nb_50 = default(double);
double nf_51 = default(double);
double ledge_52 = default(double);
double slim_55 = default(double);
double nk_56 = default(double);
double breaks_57 = default(double);
big_43 = Lib.Max(rt_36, rb_37);
double N_44 = Lib.Round((Lib.Min(64d, Lib.Max(28d, (big_43 * 9d))) * J.N(J.GetK(J.A(0.6d, 1d, 1.15d), q_42))));
double M_45 = Lib.Round((Lib.Min(26d, Lib.Max(8d, (h_38 * 1.5d))) * J.N(J.GetK(J.A(0.6d, 1d, 1.15d), q_42))));
Val pos_46 = J.A();
cols_47 = J.A();
Val idx_48 = J.A();
Val c_49 = (Val)new Three.Color();
nb_50 = Lib.Max(3d, Lib.Round((h_38 / 2.1d)));
nf_51 = Lib.Max(5d, Lib.Round(((big_43 * 1.7d) + 3d)));
ledge_52 = Lib.Min(0.55d, (big_43 * 0.11d));
Val skin_53(double r_65, Val g_66, Val b_67) => J.M(cols_47, N.push, ref S[4], r_65, g_66, b_67);
double drip_54(double a_68) => (0.25d + (Lib.Min(1.5d, (h_38 * 0.16d)) * Math.Pow(round_9(a_68, (nf_51 * 2d), J.N(J.Add(seed_39, (Val)(3d)))), 1.6d)));
slim_55 = clamp_8((((h_38 / big_43) - 2.8d) / 1.2d));
nk_56 = (6d + (J.N(seed_39) % 3d));
breaks_57 = (3d + (J.N(seed_39) % 3d));
Val post_58(double a_69, double y_70) { double i_73 = default(double);
double up_71 = (y_70 / h_38);
double t_72 = (fr_4(((a_69 / 6.283185d) + (J.N(seed_39) * 0.137d))) * nk_56);
i_73 = Math.Floor(t_72);
double f_74 = ((t_72 - i_73) - 0.5d);
double edge_75 = (Math.Abs(f_74) * 2d);
double wd_76 = (Lib.Cos((Math.PI / nk_56)) / Lib.Cos(((f_74 * 6.283185d) / nk_56)));
double b_77 = ((up_71 * breaks_57) + (h2_5(i_73, J.N(seed_39)) * 1.7d));
double n_78 = Math.Floor(b_77);
double g_79 = (b_77 - n_78);
double sag_80 = (1d - sm_6(clamp_8(((up_71 - 0.86d) / 0.14d))));
double o_81(double n_85) => (((h2_5((i_73 + (n_85 * 13d)), J.N(J.Add(seed_39, (Val)(5d)))) - 0.55d) * big_43) * 0.17d);
double step_82 = mix_7(o_81(n_78), o_81((n_78 + 1d)), sm_6(clamp_8(((g_79 - 0.9d) / 0.1d))));
double foot_83 = (((sm_6(clamp_8((1d - (up_71 * 3.2d)))) * big_43) * 0.13d) * (0.3d + h2_5(i_73, J.N(J.Add(seed_39, (Val)(8d))))));
double crack_84 = ((clamp_8(((edge_75 - 0.86d) / 0.14d)) * big_43) * 0.05d);
return J.A((mix_7((mix_7(rb_37, rt_36, up_71) * mix_7(1d, (wd_76 * 1.05d), 0.8d)), rt_36, (1d - sag_80)) + (((step_82 + foot_83) - crack_84) * sag_80)), clamp_8((((0.72d + ((step_82 / big_43) * 1.6d)) - ((crack_84 / big_43) * 5d)) + ((h2_5(i_73, J.N(J.Add((Val)(n_78), seed_39))) - 0.5d) * 0.3d))));
}
Val at_59(double a_86, double y_87) { Val p_88 = layered_60(a_86, y_87);
if (!J.T(slim_55)) { return p_88;
}
Val k_89 = post_58(a_86, y_87);
return J.A(mix_7(J.N(J.At(p_88, 0d)), J.N(J.At(k_89, 0d)), slim_55), mix_7(J.N(J.At(p_88, 1d)), J.N(J.At(k_89, 1d)), slim_55));
}
Val layered_60(double a_90, double y_91) { double up_92 = (y_91 / h_38);
double base_93 = mix_7(rb_37, rt_36, up_92);
double b_94 = ((up_92 * nb_50) + ((round_9(a_90, 5d, J.N(J.Add(seed_39, (Val)(9d)))) - 0.5d) * 0.9d));
double i_95 = Math.Floor(b_94);
double f_96 = (b_94 - i_95);
double sag_97 = (1d - sm_6(clamp_8(((up_92 - 0.8d) / 0.2d))));
double layer_98 = (((round_9(a_90, nf_51, J.N(J.Add(seed_39, (Val)((i_95 * 7d))))) - 0.62d) * ledge_52) * 1.7d);
double next_99 = (((round_9(a_90, nf_51, J.N(J.Add(seed_39, (Val)(((i_95 + 1d) * 7d))))) - 0.62d) * ledge_52) * 1.7d);
double s_100 = (mix_7(layer_98, next_99, sm_6(clamp_8(((f_96 - 0.72d) / 0.28d)))) - ((0.35d * ledge_52) * Lib.Max(0d, (1d - (Math.Abs((f_96 - 0.86d)) / 0.14d)))));
double rib_101 = round_9(a_90, nf_51, J.N(J.Add(seed_39, (Val)(50d))));
double cleft_102 = ((Lib.Max(0d, (1d - (Math.Abs((rib_101 - 0.42d)) / 0.12d))) * ledge_52) * 1.1d);
double foot_103 = ((sm_6(clamp_8((1d - (up_92 * 4d)))) * ledge_52) * (0.3d + round_9(a_90, (nf_51 + 2d), J.N(J.Add(seed_39, (Val)(70d))))));
return J.A(((base_93 + ((s_100 - cleft_102) * (0.25d + (0.75d * sag_97)))) + foot_103), clamp_8(((0.62d + (((s_100 - cleft_102) / ledge_52) * 0.42d)) + 0.2d)));
}
{ double j_104 = 0d;
for (; (j_104 <= M_45); j_104++) { { { double i_105 = 0d;
for (; (i_105 < N_44); i_105++) { { double a_106 = ((i_105 / N_44) * 6.283185d);
double y_107 = ((j_104 / M_45) * (h_38 - 0.12d));
Val t5 = at_59(a_106, y_107);
Val r0_108 = J.At(t5, 0d);
Val sh_109 = J.At(t5, 1d);
double d_110 = (h_38 - y_107);
double wet_111 = (J.T(lip_41) ? clamp_8((((drip_54(a_106) - d_110) / 0.18d) + 0.5d)) : 0d);
Val r_112 = ((J.T(lip_41) && (d_110 < 0.7d)) ? (Val)((Lib.Max(J.N(r0_108), rt_36) + 0.1d)) : r0_108);
_ = J.M(pos_46, N.push, ref S[5], (Lib.Sin(a_106) * J.N(r_112)), y_107, (Lib.Cos(a_106) * J.N(r_112)));
double k_113 = (mix_7(0.7d, 1.12d, J.N(sh_109)) * mix_7(0.72d, 1d, clamp_8(((y_107 / 1.6d) + 0.2d))));
_ = J.M(J.M(c_49, N.copy, ref S[6], col_40), N.multiplyScalar, ref S[7], k_113);
if (J.T(wet_111)) { _ = J.M(J.M(c_49, N.lerp, ref S[8], lip_41, wet_111), N.multiplyScalar, ref S[9], (1d - ((0.18d * wet_111) * clamp_8(d_110))));
}
_ = skin_53(J.Gn(c_49, N.r, ref S[10]), J.Get(c_49, N.g, ref S[11]), J.Get(c_49, N.b, ref S[12]));
} } }
} } }
double rows_61 = (M_45 + 1d);
Val top_62 = J.A(J.A(0.985d, 0d), J.A(0.8d, 0d), J.A(0.4d, 0d));
{ Arr t6 = J.It(top_62); for (int it6 = 0; it6 < t6.n; it6++) { Val k_114 = J.At(t6.a[it6], 0d);
{ { double i_115 = 0d;
for (; (i_115 < N_44); i_115++) { { double a_116 = ((i_115 / N_44) * 6.283185d);
double t_117 = (0.86d + (0.26d * round_9(a_116, nf_51, J.N(J.Add(seed_39, (Val)((J.N(k_114) * 90d)))))));
_ = J.M(pos_46, N.push, ref S[13], ((Lib.Sin(a_116) * rt_36) * J.N(k_114)), h_38, ((Lib.Cos(a_116) * rt_36) * J.N(k_114)));
_ = J.M(J.M(c_49, N.copy, ref S[14], (J.T(out Val t7, lip_41) ? t7 : col_40)), N.multiplyScalar, ref S[15], (J.T(lip_41) ? t_117 : (t_117 * 1.05d)));
_ = skin_53(J.Gn(c_49, N.r, ref S[16]), J.Get(c_49, N.g, ref S[17]), J.Get(c_49, N.b, ref S[18]));
} } }
} } }
_ = J.M(pos_46, N.push, ref S[19], 0d, h_38, 0d);
_ = J.M(c_49, N.copy, ref S[20], (J.T(out Val t8, lip_41) ? t8 : col_40));
_ = skin_53(J.Gn(c_49, N.r, ref S[21]), J.Get(c_49, N.g, ref S[22]), J.Get(c_49, N.b, ref S[23]));
double R_63 = (rows_61 + J.Len(top_62));
{ double j_118 = 0d;
for (; ((j_118 + 1d) < R_63); j_118++) { { { double i_119 = 0d;
for (; (i_119 < N_44); i_119++) { { double p_120 = ((j_118 * N_44) + i_119);
double n_121 = ((j_118 * N_44) + ((i_119 + 1d) % N_44));
_ = J.M(idx_48, N.push, ref S[24], p_120, n_121, (n_121 + N_44), p_120, (n_121 + N_44), (p_120 + N_44));
} } }
} } }
{ double i_122 = 0d;
for (; (i_122 < N_44); i_122++) { { _ = J.M(idx_48, N.push, ref S[25], (((R_63 - 1d) * N_44) + i_122), (((R_63 - 1d) * N_44) + ((i_122 + 1d) % N_44)), (R_63 * N_44));
} } }
Val g_64 = (Val)new Three.BufferGeometry();
_ = J.M(g_64, N.setAttribute, ref S[26], "position", (Val)new Three.Float32BufferAttribute(pos_46, 3d));
_ = J.M(g_64, N.setAttribute, ref S[27], "color", (Val)new Three.Float32BufferAttribute(cols_47, 3d));
_ = J.M(g_64, N.setIndex, ref S[28], idx_48);
_ = J.M(g_64, N.computeVertexNormals, ref S[29]);
return g_64;
}
public static Val barkGeo_12(double rt_123, double rb_124, double h_125, Val p14_3) { Val t9 = J.Def(p14_3) ? p14_3 : (Val)J.O0();
Val t10 = J.Get(t9, N.seed, ref S[30]);
if (!J.Def(t10)) t10 = (Val)(1d);
Val seed_126 = t10;
Val t11 = J.Get(t9, N.q, ref S[31]);
if (!J.Def(t11)) t11 = (Val)(1d);
Val q_127 = t11;
Val N_128 = J.GetK(J.A(22d, 40d, 48d), q_127);
double M_129 = Lib.Round((Lib.Min(18d, Lib.Max(6d, (h_125 * 0.8d))) * J.N(J.GetK(J.A(0.6d, 1d, 1d), q_127))));
Val pos_130 = J.A();
Val idx_131 = J.A();
double n1_132 = (9d + (J.N(seed_126) % 4d));
{ double j_134 = 0d;
for (; (j_134 <= M_129); j_134++) { { { double i_135 = 0d;
for (; (i_135 < J.N(N_128)); i_135++) { { double up_136 = (j_134 / M_129);
double a_137 = ((i_135 / J.N(N_128)) * 6.283185d);
double w_138 = (a_137 + (Lib.Sin(J.N(J.Add((Val)((up_136 * 5d)), seed_126))) * 0.16d));
double r_139 = mix_7(rb_124, rt_123, up_136);
double f_140 = ((round_9(w_138, n1_132, J.N(seed_126)) * 0.6d) + (round_9((w_138 + (up_136 * 0.6d)), (n1_132 * 2d), J.N(J.Add(seed_126, (Val)(5d)))) * 0.4d));
double foot_141 = Math.Pow(Lib.Max(0d, (1d - ((up_136 * h_125) / (rb_124 * 1.5d)))), 2d);
double k_142 = ((1d + ((f_140 - 0.55d) * 0.2d)) + ((foot_141 * 0.28d) * round_9(a_137, 5d, J.N(J.Add(seed_126, (Val)(2d))))));
_ = J.M(pos_130, N.push, ref S[32], ((Lib.Sin(a_137) * r_139) * k_142), (up_136 * h_125), ((Lib.Cos(a_137) * r_139) * k_142));
} } }
} } }
_ = J.M(pos_130, N.push, ref S[33], 0d, h_125, 0d);
{ double j_143 = 0d;
for (; (j_143 < M_129); j_143++) { { { double i_144 = 0d;
for (; (i_144 < J.N(N_128)); i_144++) { { double p_145 = ((j_143 * J.N(N_128)) + i_144);
double n_146 = ((j_143 * J.N(N_128)) + ((i_144 + 1d) % J.N(N_128)));
_ = J.M(idx_131, N.push, ref S[34], p_145, n_146, J.Add((Val)(n_146), N_128), p_145, J.Add((Val)(n_146), N_128), J.Add((Val)(p_145), N_128));
} } }
} } }
{ double i_147 = 0d;
for (; (i_147 < J.N(N_128)); i_147++) { { _ = J.M(idx_131, N.push, ref S[35], ((M_129 * J.N(N_128)) + i_147), ((M_129 * J.N(N_128)) + ((i_147 + 1d) % J.N(N_128))), ((M_129 + 1d) * J.N(N_128)));
} } }
Val g_133 = (Val)new Three.BufferGeometry();
_ = J.M(g_133, N.setAttribute, ref S[36], "position", (Val)new Three.Float32BufferAttribute(pos_130, 3d));
_ = J.M(g_133, N.setIndex, ref S[37], idx_131);
_ = J.M(g_133, N.computeVertexNormals, ref S[38]);
return g_133;
}
public static Val cliffM_14(Val m_148, bool tall_149) => (J.NN(out Val t13, J.GetK(rockMat_13, J.Tmp(out string t12, ((((J.S(tall_149) + "|") + J.S(J.Get(m_148, N.side, ref S[39]))) + "|") + J.S(J.M(J.Get(m_148, N.emissive, ref S[40]), N.getHex, ref S[41])))))) ? t13 : (Val)J.SetK(rockMat_13, t12, M_shaders.patchRock_23((Val)new Three.MeshLambertMaterial(J.O(L1, true, J.Get(m_148, N.side, ref S[42]), J.Get(m_148, N.emissive, ref S[43]), J.Get(m_148, N.emissiveIntensity, ref S[44]))), true, tall_149)));
public static Val levelOf_18(Val o_150) { { for (; J.T(o_150); _ = (o_150 = J.Get(o_150, N.parent, ref S[45]))) { { if (J.T(J.Get(J.Get(o_150, N.userData, ref S[46]), N.level, ref S[47]))) { return J.Get(J.Get(o_150, N.userData, ref S[48]), N.level, ref S[49]);
}
} } }
return Val.Null;
}
public static Val lidOf_19(Val o_151, Val p_152, Val sc_153) { Val e_154 = default(Val);
Val top_155 = default(Val);
e_154 = J.Get(J.Get(o_151, N.matrixWorld, ref S[50]), N.elements, ref S[51]);
top_155 = J.Add(J.At(e_154, 13d), (Val)(((J.N(J.Get(p_152, N.height, ref S[52])) * J.Yn(sc_153, ref S[53])) / 2d)));
if ((!J.T(J.Get(o_151, N.parent, ref S[54])) || (J.Len(J.Get(J.Get(o_151, N.parent, ref S[57]), N.children, ref S[58])) > 60d))) { return Val.Null;
}
return (J.T(out Val t14, J.M(J.Get(J.Get(o_151, N.parent, ref S[59]), N.children, ref S[60]), N.find, ref S[61], J.F1((_18, c_156) => { Val q_157 = (J.T(out Val t15, J.Get(c_156, N.isMesh, ref S[62])) ? J.Get(J.Get(c_156, N.geometry, ref S[63]), N.parameters, ref S[64]) : t15);
Val w_158 = J.Get(J.Get(c_156, N.matrixWorld, ref S[65]), N.elements, ref S[66]);
if (((((((J.Eq(c_156, o_151) || !J.T(q_157)) || !J.Eq(J.Get(J.Get(c_156, N.geometry, ref S[67]), N.type, ref S[68]), (Val)("CylinderGeometry"))) || (J.N(J.Get(q_157, N.height, ref S[70])) > 1d)) || !J.T(J.Get(J.Get(c_156, N.material, ref S[71]), N.isMeshLambertMaterial, ref S[72]))) || (J.N(J.Get(q_157, N.radiusTop, ref S[75])) < (J.N(J.Get(p_152, N.radiusTop, ref S[76])) * 0.9d))) || (J.N(J.Get(q_157, N.radiusTop, ref S[79])) > (J.N(J.Get(p_152, N.radiusTop, ref S[80])) * 1.25d)))) { return (Val)(false);
}
Val y_159 = J.Add(J.At(w_158, 13d), (Val)(((J.N(J.Get(q_157, N.height, ref S[81])) * J.Yn(sc_153, ref S[82])) / 2d)));
return (Val)(((((Math.Abs((J.N(J.At(w_158, 12d)) - J.N(J.At(e_154, 12d)))) + Math.Abs((J.N(J.At(w_158, 14d)) - J.N(J.At(e_154, 14d))))) < 0.1d) && (J.N(y_159) > (J.N(top_155) - 0.3d))) && J.Lt(y_159, J.Add(top_155, (Val)(0.3d)))));
}))) ? t14 : Val.Null);
}
public static Val columnKind_20(Val o_160, Val sc_161) { Val g_162 = J.Get(o_160, N.geometry, ref S[83]);
Val p_163 = J.Get(g_162, N.parameters, ref S[84]);
Val m_164 = J.Get(o_160, N.material, ref S[85]);
Val look_165 = J.Get(J.Get(o_160, N.userData, ref S[86]), N.look, ref S[87]);
if (((((((((J.Eq(look_165, (Val)("plain")) || !J.Eq(J.Get(g_162, N.type, ref S[88]), (Val)("CylinderGeometry"))) || !J.T(p_163)) || J.T(J.Get(p_163, N.openEnded, ref S[89]))) || (J.N(J.Get(p_163, N.thetaLength, ref S[91])) < 6.28d)) || J.T(J.Get(o_160, N.isInstancedMesh, ref S[92]))) || !J.T(J.Get(m_164, N.isMeshLambertMaterial, ref S[93]))) || J.T(J.Get(m_164, N.transparent, ref S[94]))) || ((Lib.Max(Lib.Max(J.Gn(J.Get(m_164, N.emissive, ref S[102]), N.r, ref S[103]), J.N(J.Get(J.Get(m_164, N.emissive, ref S[104]), N.g, ref S[105]))), J.N(J.Get(J.Get(m_164, N.emissive, ref S[106]), N.b, ref S[107]))) * J.Gn(m_164, N.emissiveIntensity, ref S[108])) > 0.2d))) { return Val.Null;
}
double R_166 = (Lib.Max(J.N(J.Get(p_163, N.radiusTop, ref S[109])), J.N(J.Get(p_163, N.radiusBottom, ref S[110]))) * Lib.Max(J.Xn(sc_161, ref S[111]), J.Zn(sc_161, ref S[112])));
double H_167 = (J.N(J.Get(p_163, N.height, ref S[113])) * J.Yn(sc_161, ref S[114]));
if (J.T(look_165)) { return look_165;
}
if ((J.N(J.Get(p_163, N.radialSegments, ref S[116])) > 16d)) { return Val.Null;
}
if ((((((R_166 < 1.35d) || (H_167 < ((R_166 < 1.7d) ? 6d : 3.2d))) || (H_167 < (R_166 * 0.7d))) || (J.N(J.Get(p_163, N.radiusTop, ref S[119])) < (J.N(J.Get(p_163, N.radiusBottom, ref S[120])) * 0.3d))) || (J.N(J.Get(p_163, N.radiusTop, ref S[123])) > (J.N(J.Get(p_163, N.radiusBottom, ref S[124])) * 1.02d)))) { return Val.Null;
}
_ = J.M(J.Get(m_164, N.color, ref S[125]), N.getHSL, ref S[126], hsl_16);
Val c_168 = J.Get(m_164, N.color, ref S[127]);
bool wood_169 = ((((J.N(J.Get(hsl_16, N.s, ref S[129])) > 0.24d) && (J.Gn(c_168, N.r, ref S[132]) > J.N(J.Get(c_168, N.g, ref S[133])))) && J.Gt(J.Get(c_168, N.g, ref S[136]), J.Get(c_168, N.b, ref S[137]))) && (J.N(J.Get(hsl_16, N.l, ref S[139])) < 0.12d));
if (wood_169) { return ((R_166 < 1.7d) ? Val.Null : (Val)("bark"));
}
return ((((J.N(J.Get(hsl_16, N.s, ref S[141])) > 0.62d) && (J.N(J.Get(hsl_16, N.l, ref S[143])) > 0.12d)) && (J.N(J.Get(c_168, N.b, ref S[146])) < J.Gn(c_168, N.r, ref S[147]))) ? Val.Null : (Val)("crag"));
}
public static bool carve_21(Val o_170, Val sc_171, Val kind_172, double q_173, Val level_174) { Val g_175 = J.Get(o_170, N.geometry, ref S[148]);
Val p_176 = J.Get(g_175, N.parameters, ref S[149]);
_ = J.M(g_175, N.computeBoundingBox, ref S[150]);
Val b_177 = J.Get(g_175, N.boundingBox, ref S[151]);
double cx_178 = ((J.Xn(J.Get(b_177, N.min, ref S[152]), ref S[153]) + J.Xn(J.Get(b_177, N.max, ref S[154]), ref S[155])) / 2d);
double cz_179 = ((J.Zn(J.Get(b_177, N.min, ref S[156]), ref S[157]) + J.Zn(J.Get(b_177, N.max, ref S[158]), ref S[159])) / 2d);
double h_180 = (J.Yn(J.Get(b_177, N.max, ref S[160]), ref S[161]) - J.Yn(J.Get(b_177, N.min, ref S[162]), ref S[163]));
Val lv_181 = (J.T(out Val t17, levelOf_18(o_170)) ? t17 : level_174);
if (((Math.Abs((J.Xn(sc_171, ref S[167]) - J.Zn(sc_171, ref S[168]))) > (0.01d * J.Xn(sc_171, ref S[169]))) || (Lib.Max((J.Xn(J.Get(b_177, N.max, ref S[180]), ref S[181]) - J.Xn(J.Get(b_177, N.min, ref S[182]), ref S[183])), (J.Zn(J.Get(b_177, N.max, ref S[184]), ref S[185]) - J.Zn(J.Get(b_177, N.min, ref S[186]), ref S[187]))) > (Lib.Max(J.N(J.Get(p_176, N.radiusTop, ref S[188])), J.N(J.Get(p_176, N.radiusBottom, ref S[189]))) * 2.4d)))) { return false;
}
if ((!J.Eq(kind_172, (Val)("crag")) && !J.Eq(kind_172, (Val)("bark")))) { return false;
}
Val e_182 = J.Get(J.Get(o_170, N.matrixWorld, ref S[190]), N.elements, ref S[191]);
double seed_183 = (1d + Math.Floor((h2_5(Lib.Round(J.N(J.At(e_182, 12d))), Lib.Round(J.N(J.At(e_182, 14d)))) * 97d)));
Val lid_184 = lidOf_19(o_170, p_176, sc_171);
Val hx_185 = (J.T(lid_184) ? J.M(J.Get(J.Get(lid_184, N.material, ref S[192]), N.color, ref S[193]), N.getHex, ref S[194]) : J.GetK(LIP_10, lv_181));
if ((J.T(lid_184) && J.Eq(kind_172, (Val)("crag")))) { _ = J.Set(lid_184, N.visible, ref S[195], false);
}
Val k_186 = J.M(J.A(kind_172, J.Get(p_176, N.radiusTop, ref S[196]), J.Get(p_176, N.radiusBottom, ref S[197]), h_180, J.X(sc_171, ref S[198]), J.Y(sc_171, ref S[199]), seed_183, J.M(J.Get(J.Get(o_170, N.material, ref S[200]), N.color, ref S[201]), N.getHex, ref S[202]), hx_185), N.join, ref S[203]);
Val n_187 = J.M(cache_15, N.get, ref S[204], k_186);
if (!J.T(n_187)) { double S_188 = J.Xn(sc_171, ref S[205]);
double Y_189 = J.Yn(sc_171, ref S[206]);
_ = (n_187 = (J.Eq(kind_172, (Val)("bark")) ? barkGeo_12((J.N(J.Get(p_176, N.radiusTop, ref S[207])) * S_188), (J.N(J.Get(p_176, N.radiusBottom, ref S[208])) * S_188), (h_180 * Y_189), J.O(L2, seed_183, q_173)) : cragGeo_11((J.N(J.Get(p_176, N.radiusTop, ref S[209])) * S_188), (J.N(J.Get(p_176, N.radiusBottom, ref S[210])) * S_188), (h_180 * Y_189), J.O(L3, seed_183, q_173, J.Get(J.Get(o_170, N.material, ref S[211]), N.color, ref S[212]), (J.T(hx_185) ? (Val)new Three.Color(hx_185) : Val.Null)))));
if (J.Eq(kind_172, (Val)("bark"))) { Val P_190 = J.Get(J.Get(n_187, N.attributes, ref S[213]), N.position, ref S[214]);
Val a_191 = Lib.New_Float32Array((J.N(J.Get(P_190, N.count, ref S[215])) * 4d));
{ double i_192 = 0d;
for (; (i_192 < J.N(J.Get(P_190, N.count, ref S[217]))); i_192++) { { _ = J.SetK(a_191, (i_192 * 4d), J.M(P_190, N.getX, ref S[218], i_192));
_ = J.SetK(a_191, ((i_192 * 4d) + 1d), J.M(P_190, N.getY, ref S[219], i_192));
_ = J.SetK(a_191, ((i_192 * 4d) + 2d), J.M(P_190, N.getZ, ref S[220], i_192));
_ = J.SetK(a_191, ((i_192 * 4d) + 3d), 2d);
} } }
_ = J.M(n_187, N.setAttribute, ref S[221], "aSoft", (Val)new Three.BufferAttribute(a_191, 4d));
}
_ = J.M(n_187, N.scale, ref S[222], (1d / S_188), (1d / Y_189), (1d / S_188));
_ = J.M(n_187, N.translate, ref S[223], cx_178, J.Y(J.Get(b_177, N.min, ref S[224]), ref S[225]), cz_179);
_ = J.M(cache_15, N.set, ref S[226], k_186, n_187);
}
_ = J.Set(o_170, N.geometry, ref S[227], n_187);
if (J.Eq(kind_172, (Val)("crag"))) { _ = J.Set(o_170, N.material, ref S[237], cliffM_14(J.Get(o_170, N.material, ref S[228]), ((h_180 * J.Yn(sc_171, ref S[233])) > ((Lib.Max(J.N(J.Get(p_176, N.radiusTop, ref S[234])), J.N(J.Get(p_176, N.radiusBottom, ref S[235]))) * J.Xn(sc_171, ref S[236])) * 3.6d))));
_ = J.Set(o_170, N.receiveShadow, ref S[238], true);
}
return true;
}
}
}

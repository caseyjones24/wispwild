// Written by unity/tools/translate from src/flora.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_flora {
static readonly Site[] S = new Site[297];
static readonly Lit L0 = new Lit(N.pos, N.nor, N.col, N.idx);
static readonly Lit L1 = new Lit(N.wood, N.leaf);
static readonly Lit L2 = new Lit(N.v, N.at);
static readonly Lit L3 = new Lit(N.vertexColors, N.color);
static readonly Lit L4 = new Lit(N.x, N.z, N.reach, N.w, N.l, N.t, N.far);
static readonly Lit L5 = new Lit(N.side);
public static Val v_4;
public static Val n_5;
public static Val a_6;
public static Val b_7;
public static Val UP_8;
public static double PATCH_18;
public static Val woods_19;
public static Val LEAVES_21;
public static Val AUTUMN_24;
public static Val EVERGREEN_25;
public static Val SUMMER_26;
public static Val clumps_30;
public static Val frond_32;
public static Val capGeo_35;
public static Val gillGeo_36;
static Arr kept101;
static Arr kept102;
static Arr kept103;
static Arr kept104;
static Arr kept105;
static Arr kept106;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_4 = default(Val); n_5 = default(Val); a_6 = default(Val); b_7 = default(Val); UP_8 = default(Val); PATCH_18 = default(double); woods_19 = default(Val); LEAVES_21 = default(Val); AUTUMN_24 = default(Val); EVERGREEN_25 = default(Val); SUMMER_26 = default(Val); clumps_30 = default(Val); frond_32 = default(Val); capGeo_35 = default(Val); gillGeo_36 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_shaders.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_4 = (Val)new Three.Vector3();
n_5 = (Val)new Three.Vector3();
a_6 = (Val)new Three.Vector3();
b_7 = (Val)new Three.Vector3();
UP_8 = (Val)new Three.Vector3(0d, 1d, 0d);
PATCH_18 = 34d;
woods_19 = J.A();
LEAVES_21 = J.A(J.A(200d, 70d, 34d), J.A(460d, 150d, 46d), J.A(1000d, 420d, 70d));
AUTUMN_24 = J.A(15241516d, 15241516d, 14246442d, 15774268d, 15774268d, 12731692d, 12166714d);
EVERGREEN_25 = J.A(5208650d, 4681804d, 6259792d);
SUMMER_26 = J.A(8367688d, 9418826d, 12170052d);
clumps_30 = (Val)J.O0();
frond_32 = default(Val);
capGeo_35 = J.C(J.F0((_1) => { Val g_282 = default(Val);
g_282 = (Val)J.O0();
return J.F1((_2, p2_0) => { Val n_283 = J.Def(p2_0) ? p2_0 : (Val)(36d);
return (J.NN(out Val t1, J.GetK(g_282, n_283)) ? t1 : (Val)J.SetK(g_282, n_283, lathe_34(J.M(J.A(J.A(1d, (-0.13d)), J.A(1.035d, (-0.05d)), J.A(1.02d, 0.06d), J.A(0.95d, 0.28d), J.A(0.82d, 0.52d), J.A(0.63d, 0.74d), J.A(0.4d, 0.89d), J.A(0.18d, 0.97d), J.A(0.001d, 1d)), N.filter, ref S[0], J.F2((_3, __284, i_285) => (Val)(((J.N(n_283) > 20d) || ((J.N(i_285) % 2d) == 0d))))), n_283, J.F2((_4, r_286, y_287) => (Val)(((0.62d + (0.42d * Math.Pow(Lib.Max(0d, J.N(y_287)), 0.6d))) + ((J.N(y_287) > 0.9d) ? 0.06d : 0d))))))); });
}));
gillGeo_36 = J.C(J.F0((_5) => { Val g_288 = default(Val);
g_288 = default(Val);
return J.F0((_6) => (J.NN(g_288) ? g_288 : (g_288 = lathe_34(J.A(J.A(0.12d, 0.22d), J.A(0.3d, 0.14d), J.A(0.65d, 0.02d), J.A(0.92d, (-0.08d)), J.A(1d, (-0.13d))), (Val)(72d), J.F3((_7, r_289, y_290, a_291) => (Val)(((J.T((Lib.Round(((J.N(J.Add(a_291, (Val)(4d))) / 6.2832d) * 72d)) % 2d)) ? 0.95d : 0.6d) * (0.45d + (0.6d * J.N(r_289))))))))));
}));
return default(Val);
}
public static Val geoOf_9(Val pos_37, Val nor_38, Val col_39, Val idx_40) { Val g_41 = (Val)new Three.BufferGeometry();
_ = J.M(g_41, N.setAttribute, ref S[1], "position", (Val)new Three.Float32BufferAttribute(pos_37, 3d));
_ = J.M(g_41, N.setAttribute, ref S[2], "normal", (Val)new Three.Float32BufferAttribute(nor_38, 3d));
_ = J.M(g_41, N.setAttribute, ref S[3], "color", (Val)new Three.Float32BufferAttribute(col_39, 3d));
_ = J.M(g_41, N.setIndex, ref S[4], idx_40);
return g_41;
}
public static Val limb_10(Val o_42, Val p_43, Val q_44, double r0_45, double r1_46, Val R_47, double seg_48, double sides_49) { Val d_50 = J.M(J.M(J.M(q_44, N.clone, ref S[5]), N.sub, ref S[6], p_43), N.normalize, ref S[7]);
Val s_51 = J.M(J.M((Val)new Three.Vector3(), N.crossVectors, ref S[8], d_50, ((Math.Abs(J.Yn(d_50, ref S[10])) > 0.9d) ? (Val)new Three.Vector3(1d, 0d, 0d) : UP_8)), N.normalize, ref S[11]);
Val t_52 = J.M((Val)new Three.Vector3(), N.crossVectors, ref S[12], d_50, s_51);
double base_53 = (J.Len(J.Get(o_42, N.pos, ref S[13])) / 3d);
double wob_54 = (J.N(J.M(p_43, N.distanceTo, ref S[14], q_44)) * 0.05d);
{ double i_55 = 0d;
for (; (i_55 <= seg_48); i_55++) { { double k_56 = (i_55 / seg_48);
Val c_57 = J.M(J.M(p_43, N.clone, ref S[15]), N.lerp, ref S[16], q_44, k_56);
if ((J.T(i_55) && (i_55 < seg_48))) { _ = J.M(J.M(c_57, N.addScaledVector, ref S[17], s_51, (((J.N(J.C(R_47)) - 0.5d) * wob_54) * 2d)), N.addScaledVector, ref S[18], t_52, (((J.N(J.C(R_47)) - 0.5d) * wob_54) * 2d));
}
{ double j_58 = 0d;
for (; (j_58 < sides_49); j_58++) { { double an_59 = ((j_58 / sides_49) * 6.2832d);
double rr_60 = ((r0_45 + ((r1_46 - r0_45) * k_56)) * (0.88d + (J.N(J.C(R_47)) * 0.24d)));
_ = J.M(J.M(J.M(n_5, N.copy, ref S[19], s_51), N.multiplyScalar, ref S[20], Lib.Cos(an_59)), N.addScaledVector, ref S[21], t_52, Lib.Sin(an_59));
_ = J.M(J.Get(o_42, N.pos, ref S[22]), N.push, ref S[23], (J.Xn(c_57, ref S[24]) + (J.Xn(n_5, ref S[25]) * rr_60)), (J.Yn(c_57, ref S[26]) + (J.Yn(n_5, ref S[27]) * rr_60)), (J.Zn(c_57, ref S[28]) + (J.Zn(n_5, ref S[29]) * rr_60)));
_ = J.M(J.Get(o_42, N.nor, ref S[30]), N.push, ref S[31], J.X(n_5, ref S[32]), J.Y(n_5, ref S[33]), J.Z(n_5, ref S[34]));
double w_61 = (0.75d + (J.N(J.C(R_47)) * 0.35d));
_ = J.M(J.Get(o_42, N.col, ref S[35]), N.push, ref S[36], w_61, w_61, w_61);
} } }
} } }
{ double i_62 = 0d;
for (; (i_62 < seg_48); i_62++) { { { double j_63 = 0d;
for (; (j_63 < sides_49); j_63++) { { double e_64 = ((base_53 + (i_62 * sides_49)) + j_63);
double f_65 = ((base_53 + (i_62 * sides_49)) + ((j_63 + 1d) % sides_49));
_ = J.M(J.Get(o_42, N.idx, ref S[37]), N.push, ref S[38], e_64, f_65, (e_64 + sides_49), f_65, (f_65 + sides_49), (e_64 + sides_49));
} } }
} } }
return default(Val);
}
public static Val puff_11(Val o_66, Val c_67, double rx_68, double ry_69, double count_70, double size_71, Val R_72, Val mid_73) { { double i_74 = 0d;
for (; (i_74 < count_70); i_74++) { { double y_75 = (1d - ((2d * J.N(J.Add((Val)(i_74), J.C(R_72)))) / count_70));
double an_76 = (J.N(J.C(R_72)) * 6.2832d);
double h_77 = Math.Sqrt(Lib.Max(0d, (1d - (y_75 * y_75))));
double dep_78 = (0.72d + (0.34d * Lib.Pow(J.N(J.C(R_72)), 0.6d)));
_ = J.M(n_5, N.set, ref S[39], (Lib.Cos(an_76) * h_77), y_75, (Lib.Sin(an_76) * h_77));
_ = J.M(v_4, N.set, ref S[40], (J.Xn(c_67, ref S[41]) + ((J.Xn(n_5, ref S[42]) * rx_68) * dep_78)), (J.Yn(c_67, ref S[43]) + ((J.Yn(n_5, ref S[44]) * ry_69) * dep_78)), (J.Zn(c_67, ref S[45]) + ((J.Zn(n_5, ref S[46]) * rx_68) * dep_78)));
Val f_79 = J.M(J.M(J.M(n_5, N.clone, ref S[47]), N.add, ref S[48], J.M(J.M(a_6, N.set, ref S[49], (J.N(J.C(R_72)) - 0.5d), (J.N(J.C(R_72)) - 0.5d), (J.N(J.C(R_72)) - 0.5d)), N.multiplyScalar, ref S[50], 1.3d)), N.normalize, ref S[51]);
_ = J.M(J.M(a_6, N.crossVectors, ref S[52], f_79, UP_8), N.normalize, ref S[53]);
_ = J.M(b_7, N.crossVectors, ref S[54], a_6, f_79);
double ro_80 = (J.N(J.C(R_72)) * 6.2832d);
double ca_81 = Lib.Cos(ro_80);
double sa_82 = Lib.Sin(ro_80);
Val ax_83 = J.M(J.M(J.M(a_6, N.clone, ref S[55]), N.multiplyScalar, ref S[56], ca_81), N.addScaledVector, ref S[57], b_7, sa_82);
Val bx_84 = J.M(J.M(J.M(b_7, N.clone, ref S[58]), N.multiplyScalar, ref S[59], ca_81), N.addScaledVector, ref S[60], a_6, (-sa_82));
double s_85 = (size_71 * (0.7d + (J.N(J.C(R_72)) * 0.6d)));
double k_86 = (J.Len(J.Get(o_66, N.pos, ref S[61])) / 3d);
Val ln_87 = J.M(J.M(J.M(J.M(n_5, N.clone, ref S[62]), N.add, ref S[63], J.M(J.M(J.M(J.M(v_4, N.clone, ref S[64]), N.sub, ref S[65], mid_73), N.normalize, ref S[66]), N.multiplyScalar, ref S[67], 0.7d)), N.add, ref S[68], J.M(a_6, N.set, ref S[69], 0d, 0.25d, 0d)), N.normalize, ref S[70]);
double sh_88 = (((0.62d + (0.42d * ((y_75 * 0.5d) + 0.5d))) * (0.45d + ((0.6d * (dep_78 - 0.6d)) / 0.46d))) * (0.86d + (J.N(J.C(R_72)) * 0.28d)));
{ Arr t3 = (kept101 ??= J.It(J.A(J.A(0d, (-1d)), J.A(0.62d, 0d), J.A(0d, 1d), J.A((-0.62d), 0d)))); for (int it3 = 0; it3 < t3.n; it3++) { Val x_89 = J.At(t3.a[it3], 0d);
Val y2_90 = J.At(t3.a[it3], 1d);
{ _ = J.M(J.Get(o_66, N.pos, ref S[71]), N.push, ref S[72], (J.Xn(v_4, ref S[73]) + (((J.Xn(ax_83, ref S[74]) * J.N(x_89)) + (J.Xn(bx_84, ref S[75]) * J.N(y2_90))) * s_85)), (J.Yn(v_4, ref S[76]) + (((J.Yn(ax_83, ref S[77]) * J.N(x_89)) + (J.Yn(bx_84, ref S[78]) * J.N(y2_90))) * s_85)), (J.Zn(v_4, ref S[79]) + (((J.Zn(ax_83, ref S[80]) * J.N(x_89)) + (J.Zn(bx_84, ref S[81]) * J.N(y2_90))) * s_85)));
_ = J.M(J.Get(o_66, N.nor, ref S[82]), N.push, ref S[83], J.X(ln_87, ref S[84]), J.Y(ln_87, ref S[85]), J.Z(ln_87, ref S[86]));
_ = J.M(J.Get(o_66, N.col, ref S[87]), N.push, ref S[88], sh_88, (sh_88 * (0.92d + (J.N(J.C(R_72)) * 0.12d))), sh_88);
} } }
_ = J.M(J.Get(o_66, N.idx, ref S[89]), N.push, ref S[90], k_86, (k_86 + 1d), (k_86 + 2d), k_86, (k_86 + 2d), (k_86 + 3d));
} } }
return default(Val);
}
public static double o2_12(Val o_91) => (J.Len(J.Get(o_91, N.pos, ref S[91])) / 3d);
public static Val part_13() => J.O(L0, J.A(), J.A(), J.A(), J.A());
public static Val done_14(Val o_92) => geoOf_9(J.Get(o_92, N.pos, ref S[92]), J.Get(o_92, N.nor, ref S[93]), J.Get(o_92, N.col, ref S[94]), J.Get(o_92, N.idx, ref S[95]));
public static Val broadleaf_15(Val R_93, Val leaves_94, bool far_95) { Val w_96 = part_13();
Val l_97 = part_13();
Val top_98 = (Val)new Three.Vector3(((J.N(J.C(R_93)) - 0.5d) * 0.08d), 0.46d, ((J.N(J.C(R_93)) - 0.5d) * 0.08d));
Val mid_99 = (Val)new Three.Vector3(J.X(top_98, ref S[96]), 0.62d, J.Z(top_98, ref S[97]));
Val ps_100 = J.A(J.A(J.X(top_98, ref S[98]), 0.8d, J.Z(top_98, ref S[99]), 0.2d, 0.17d));
{ double i_102 = 0d;
for (; (i_102 < 6d); i_102++) { { double an_103 = (((i_102 / 6d) * 6.28d) + (J.N(J.C(R_93)) * 0.7d));
double d_104 = (0.17d + (J.N(J.C(R_93)) * 0.07d));
_ = J.M(ps_100, N.push, ref S[100], J.A((Lib.Cos(an_103) * d_104), (0.53d + (J.N(J.C(R_93)) * 0.16d)), (Lib.Sin(an_103) * d_104), (0.145d + (J.N(J.C(R_93)) * 0.05d)), (0.115d + (J.N(J.C(R_93)) * 0.035d))));
} } }
_ = limb_10(w_96, (Val)new Three.Vector3(0d, (-0.04d), 0d), top_98, 0.05d, 0.028d, R_93, (far_95 ? 2d : 5d), (far_95 ? 5d : 9d));
if (!far_95) { { double i_105 = 0d;
for (; (i_105 < 5d); i_105++) { { Val an_106 = J.Add((Val)(((i_105 / 5d) * 6.28d)), J.C(R_93));
_ = limb_10(w_96, (Val)new Three.Vector3(0d, 0.03d, 0d), (Val)new Three.Vector3((Lib.Cos(J.N(an_106)) * 0.095d), (-0.035d), (Lib.Sin(J.N(an_106)) * 0.095d)), 0.03d, 0.008d, R_93, 2d, 5d);
} } }
}
Val area_101 = J.M(ps_100, N.reduce, ref S[101], J.F2((_15, s_107, p_108) => J.Add(s_107, (Val)((J.N(J.At(p_108, 3d)) * J.N(J.At(p_108, 3d)))))), 0d);
{ Arr t4 = J.It(ps_100); for (int it4 = 0; it4 < t4.n; it4++) { Val p_109 = t4.a[it4];
{ Val c_110 = (Val)new Three.Vector3(J.At(p_109, 0d), J.At(p_109, 1d), J.At(p_109, 2d));
_ = limb_10(w_96, (Val)new Three.Vector3((J.Xn(top_98, ref S[102]) * 0.7d), (0.3d + (J.N(J.C(R_93)) * 0.12d)), (J.Zn(top_98, ref S[103]) * 0.7d)), c_110, 0.02d, 0.006d, R_93, (far_95 ? 1d : 3d), (far_95 ? 3d : 5d));
_ = puff_11(l_97, c_110, J.N(J.At(p_109, 3d)), J.N(J.At(p_109, 4d)), Lib.Round((((J.N(leaves_94) * J.N(J.At(p_109, 3d))) * J.N(J.At(p_109, 3d))) / J.N(area_101))), (0.026d * Math.Sqrt((900d / J.N(leaves_94)))), R_93, mid_99);
} } }
return J.O(L1, done_14(w_96), done_14(l_97));
}
public static Val conifer_16(Val R_111, Val leaves_112, bool snow_113, bool far_114) { Val w_115 = part_13();
Val l_116 = part_13();
_ = limb_10(w_115, (Val)new Three.Vector3(0d, (-0.04d), 0d), (Val)new Three.Vector3(0d, 0.95d, 0d), 0.036d, 0.005d, R_111, (far_114 ? 1d : 6d), (far_114 ? 4d : 7d));
double T_117 = 8d;
{ double i_118 = 0d;
for (; (i_118 < T_117); i_118++) { { double k_119 = (i_118 / (T_117 - 1d));
double y_120 = (0.2d + (k_119 * 0.68d));
double rr_121 = (0.27d * (1d - (k_119 * 0.84d)));
double cnt_122 = Lib.Round((((J.N(leaves_112) * 2.2d) / T_117) * (1.45d - (k_119 * 0.9d))));
{ double j_123 = 0d;
for (; (j_123 < cnt_122); j_123++) { { double an_124 = (J.N(J.C(R_111)) * 6.2832d);
double q_125 = Math.Sqrt((0.06d + (J.N(J.C(R_111)) * 0.94d)));
double rag_126 = (1d + (0.16d * Lib.Sin(((an_124 * 7d) + (i_118 * 2d)))));
double r_127 = ((rr_121 * q_125) * rag_126);
double s_128 = ((0.024d * Math.Sqrt((900d / J.N(leaves_112)))) * (0.8d + (J.N(J.C(R_111)) * 0.5d)));
double c_129 = Lib.Cos(an_124);
double sn_130 = Lib.Sin(an_124);
double yy_131 = (((y_120 + ((rr_121 * 0.45d) * (1d - q_125))) - (((q_125 * q_125) * rr_121) * 0.25d)) + ((J.N(J.C(R_111)) - 0.5d) * 0.02d));
double e_132 = o2_12(l_116);
double sh_133 = ((0.4d + (0.65d * q_125)) * (0.85d + (J.N(J.C(R_111)) * 0.3d)));
{ Arr t5 = (kept102 ??= J.It(J.A(J.A((-0.5d), 0d), J.A(0.4d, 0.5d), J.A(1.9d, 0d), J.A(0.4d, (-0.5d))))); for (int it5 = 0; it5 < t5.n; it5++) { Val f_134 = J.At(t5.a[it5], 0d);
Val w2_135 = J.At(t5.a[it5], 1d);
{ _ = J.M(J.Get(l_116, N.pos, ref S[104]), N.push, ref S[105], ((c_129 * (r_127 + (J.N(f_134) * s_128))) - ((sn_130 * J.N(w2_135)) * s_128)), (yy_131 - ((J.N(f_134) * s_128) * 0.45d)), ((sn_130 * (r_127 + (J.N(f_134) * s_128))) + ((c_129 * J.N(w2_135)) * s_128)));
Val nn_136 = J.M(J.M(n_5, N.set, ref S[106], (c_129 * 0.75d), 0.75d, (sn_130 * 0.75d)), N.normalize, ref S[107]);
_ = J.M(J.Get(l_116, N.nor, ref S[108]), N.push, ref S[109], J.X(nn_136, ref S[110]), J.Y(nn_136, ref S[111]), J.Z(nn_136, ref S[112]));
double wh_137 = (snow_113 ? Lib.Min(1d, Lib.Max(0d, ((((q_125 - 0.42d) * 2.6d) - (Lib.Max(0d, J.N(f_134)) * 0.35d)) + ((k_119 > 0.8d) ? 0.4d : 0d)))) : 0d);
Val gr_138 = (snow_113 ? J.A(0.16d, 0.3d, 0.25d) : J.A(1d, 1d, 1d));
{ double m_139 = 0d;
for (; (m_139 < 3d); m_139++) { { _ = J.M(J.Get(l_116, N.col, ref S[113]), N.push, ref S[114], (sh_133 * ((J.N(J.At(gr_138, m_139)) * (1d - wh_137)) + (J.N(J.At(J.A(0.9d, 0.96d, 1.05d), m_139)) * wh_137))));
} } }
} } }
_ = J.M(J.Get(l_116, N.idx, ref S[115]), N.push, ref S[116], e_132, (e_132 + 1d), (e_132 + 2d), e_132, (e_132 + 2d), (e_132 + 3d));
} } }
} } }
return J.O(L1, done_14(w_115), done_14(l_116));
}
public static Val leafMat_17(Val p17_0) { Val o_140 = J.Def(p17_0) ? p17_0 : (Val)J.O0();
Val base_142 = default(Val);
Val m_141 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.vertexColors, true).Put(N.side, Three.DoubleSide).Spread(o_140)));
base_142 = J.Get(m_141, N.onBeforeCompile, ref S[117]);
_ = J.Set(m_141, N.onBeforeCompile, ref S[129], J.F1((_18, sh_143) => { _ = J.C(base_142, sh_143);
_ = J.Set(J.Get(sh_143, N.uniforms, ref S[120]), N.uTime, ref S[121], J.Get(M_shaders.U_3, N.uTime, ref S[119]));
_ = J.Set(sh_143, N.vertexShader, ref S[125], J.M(J.M(J.Get(sh_143, N.vertexShader, ref S[122]), N.replace, ref S[123], "#include <common>", "#include <common>\nuniform float uTime;"), N.replace, ref S[124], "#include <begin_vertex>", "#include <begin_vertex>\n      { float hh = max(0.0, position.y - 0.2);\n        #ifdef USE_INSTANCING\n        float ph = instanceMatrix[3].x * 0.7 + instanceMatrix[3].z * 0.4;\n        #else\n        float ph = modelMatrix[3].x * 0.7 + modelMatrix[3].z * 0.4;\n        #endif\n        transformed.x += (sin(uTime * 1.1 + ph) * 0.03 + sin(uTime * 3.3 + ph + position.z * 20.0) * 0.007) * hh; transformed.z += (sin(uTime * 0.9 + ph * 1.3) * 0.02 + sin(uTime * 3.9 + position.x * 22.0) * 0.007) * hh; }"));
_ = J.Set(sh_143, N.fragmentShader, ref S[128], J.M(J.Get(sh_143, N.fragmentShader, ref S[126]), N.replace, ref S[127], "#include <normal_fragment_begin>", "float faceDirection = 1.0; vec3 normal = normalize(vNormal); vec3 nonPerturbedNormal = normal;"));
return default(Val);
}));
_ = J.Set(m_141, N.customProgramCacheKey, ref S[130], J.F0((_19) => (Val)("lit-leaf")));
return m_141;
}
public static Val seeded_20(double a_144) => J.F0((_21) => { _ = (a_144 = ((a_144 * 16807d) % 2147483647d));
return (Val)((a_144 / 2147483647d));
});
public static Val plant_22(Val scene_145, string kind_146, Val mats_147, Val cols_148, Val R_149, double quality_150, bool snow_151) { Val c_162 = default(Val);
if (!J.T(J.Len(mats_147))) { return J.A();
}
Val out_152 = J.A();
Val t7 = J.At(LEAVES_21, quality_150);
Val near_153 = J.At(t7, 0d);
Val few_154 = J.At(t7, 1d);
Val reach_155 = J.At(t7, 2d);
Val cells_156 = Lib.New_Map();
double seed_157 = (1d + Math.Floor((J.N(J.C(R_149)) * 1000000d)));
Val shapes_158 = J.A();
{ Arr t8 = J.It(mats_147); for (int it8 = 0; it8 < t8.n; it8++) { Val m_163 = t8.a[it8];
{ double i_164 = Math.Floor((J.N(J.At(J.Get(m_163, N.elements, ref S[131]), 12d)) / PATCH_18));
double j_165 = Math.Floor((J.N(J.At(J.Get(m_163, N.elements, ref S[132]), 14d)) / PATCH_18));
string k_166 = ((J.S(i_164) + "|") + J.S(j_165));
if (!J.T(J.M(cells_156, N.has, ref S[133], k_166))) { _ = J.M(cells_156, N.set, ref S[134], k_166, J.O(L2, (((((i_164 * 2d) + j_165) % 3d) + 3d) % 3d), J.A()));
}
_ = J.M(J.Get(J.M(cells_156, N.get, ref S[135], k_166), N.at, ref S[136]), N.push, ref S[137], m_163);
} } }
Val tree_159(double sd_167, Val n_168, bool far_169) => ((kind_146 == "broad") ? broadleaf_15(seeded_20(sd_167), n_168, far_169) : conifer_16(seeded_20(sd_167), n_168, snow_151, far_169));
Val lm_160 = leafMat_17(default(Val));
Val wm_161 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, true, ((kind_146 == "broad") ? 8018500d : 6177588d))));
c_162 = (Val)new Three.Color();
{ Arr t9 = J.It(J.M(cells_156, N.values, ref S[138])); for (int it9 = 0; it9 < t9.n; it9++) { Val k_170 = J.Get(t9.a[it9], N.v, ref S[139]);
Val at_171 = J.Get(t9.a[it9], N.at, ref S[140]);
{ Val w_173 = default(Val);
Val l_174 = default(Val);
double x_175 = default(double);
double z_176 = default(double);
Val t_172 = (J.NN(out Val t10, J.GetK(shapes_158, k_170)) ? t10 : (Val)J.SetK(shapes_158, k_170, J.A(tree_159((seed_157 + (J.N(k_170) * 77d)), near_153, false), tree_159((seed_157 + (J.N(k_170) * 77d)), few_154, true))));
w_173 = (Val)new Three.InstancedMesh(J.Get(J.At(t_172, 0d), N.wood, ref S[141]), wm_161, J.Len(at_171));
l_174 = (Val)new Three.InstancedMesh(J.Get(J.At(t_172, 0d), N.leaf, ref S[142]), lm_160, J.Len(at_171));
x_175 = 0d;
z_176 = 0d;
_ = J.M(at_171, N.forEach, ref S[143], J.F2((_24, m_177, i_178) => { _ = J.M(w_173, N.setMatrixAt, ref S[144], i_178, m_177);
_ = J.M(l_174, N.setMatrixAt, ref S[145], i_178, m_177);
_ = (x_175 += (J.N(J.At(J.Get(m_177, N.elements, ref S[146]), 12d)) / J.Len(at_171)));
_ = (z_176 += (J.N(J.At(J.Get(m_177, N.elements, ref S[147]), 14d)) / J.Len(at_171)));
_ = J.M(J.M(c_162, N.set, ref S[148], J.At(cols_148, Math.Floor((J.N(J.C(R_149)) * J.Len(cols_148))))), N.offsetHSL, ref S[149], ((J.N(J.C(R_149)) - 0.5d) * 0.02d), 0d, ((J.N(J.C(R_149)) - 0.5d) * 0.05d));
_ = J.M(l_174, N.setColorAt, ref S[150], i_178, c_162);
return default(Val);
}));
{ Arr t11 = J.It(J.A(w_173, l_174)); for (int it11 = 0; it11 < t11.n; it11++) { Val o_179 = t11.a[it11];
{ _ = J.Set(o_179, N.castShadow, ref S[152], J.Set(o_179, N.receiveShadow, ref S[151], true));
_ = J.M(o_179, N.computeBoundingSphere, ref S[153]);
_ = J.Set(J.Tmp(out Val t12, J.Get(o_179, N.boundingSphere, ref S[154])), N.radius, ref S[156], J.Add(J.Get(t12, N.radius, ref S[155]), (Val)(1.5d)));
_ = J.M(scene_145, N.add, ref S[157], o_179);
_ = J.M(out_152, N.push, ref S[158], o_179);
} } }
_ = J.M(woods_19, N.push, ref S[159], J.O(L4, x_175, z_176, reach_155, w_173, l_174, t_172, false));
} } }
return out_152;
}
public static Val thinTrees_23(Val pos_180) { { Arr t13 = J.It(woods_19); for (int it13 = 0; it13 < t13.n; it13++) { Val p_181 = t13.a[it13];
{ double d_182 = Lib.Hypot((J.Xn(pos_180, ref S[160]) - J.Xn(p_181, ref S[161])), (J.Zn(pos_180, ref S[162]) - J.Zn(p_181, ref S[163])));
bool far_183 = (d_182 > J.N(J.Add(J.Get(p_181, N.reach, ref S[166]), (Val)((J.T(J.Get(p_181, N.far, ref S[167])) ? 0d : 5d)))));
if (J.Eq((Val)(far_183), J.Get(p_181, N.far, ref S[168]))) { continue;
}
_ = J.Set(p_181, N.far, ref S[169], far_183);
Val t_184 = J.At(J.Get(p_181, N.t, ref S[170]), (far_183 ? 1d : 0d));
_ = J.Set(J.Get(p_181, N.w, ref S[173]), N.geometry, ref S[174], J.Get(t_184, N.wood, ref S[172]));
_ = J.Set(J.Get(p_181, N.l, ref S[177]), N.geometry, ref S[178], J.Get(t_184, N.leaf, ref S[176]));
} } }
return default(Val);
}
public static Val flowerGeo_27() { Val o_185 = default(Val);
o_185 = part_13();
double put_186(Val x_189, Val y_190, Val z_191, Val nx_192, Val ny_193, Val nz_194, Val r_195, Val g_196, Val bl_197) { _ = J.M(J.Get(o_185, N.pos, ref S[179]), N.push, ref S[180], x_189, y_190, z_191);
_ = J.M(J.Get(o_185, N.nor, ref S[181]), N.push, ref S[182], nx_192, ny_193, nz_194);
_ = J.M(J.Get(o_185, N.col, ref S[183]), N.push, ref S[184], r_195, g_196, bl_197);
return ((J.Len(J.Get(o_185, N.pos, ref S[185])) / 3d) - 1d);
}
{ double i_198 = 0d;
for (; (i_198 < 5d); i_198++) { { double an_199 = ((i_198 / 5d) * 6.2832d);
double c_200 = Lib.Cos(an_199);
double s_201 = Lib.Sin(an_199);
double w_202 = 0.075d;
double A_203 = put_186(0d, 0d, 0d, 0d, 1d, 0d, 0.8d, 0.75d, 0.7d);
double B_204 = put_186(((c_200 * 0.1d) - (s_201 * w_202)), 0.035d, ((s_201 * 0.1d) + (c_200 * w_202)), 0d, 1d, 0d, 1d, 1d, 1d);
double C_205 = put_186((c_200 * 0.19d), 0.02d, (s_201 * 0.19d), 0d, 1d, 0d, 1d, 1d, 1d);
double D_206 = put_186(((c_200 * 0.1d) + (s_201 * w_202)), 0.035d, ((s_201 * 0.1d) - (c_200 * w_202)), 0d, 1d, 0d, 1d, 1d, 1d);
_ = J.M(J.Get(o_185, N.idx, ref S[186]), N.push, ref S[187], A_203, B_204, C_205, A_203, C_205, D_206);
} } }
Val e_187 = J.A();
{ double i_207 = 0d;
for (; (i_207 < 6d); i_207++) { { double an_208 = ((i_207 / 6d) * 6.2832d);
_ = J.M(e_187, N.push, ref S[188], put_186((Lib.Cos(an_208) * 0.045d), 0.045d, (Lib.Sin(an_208) * 0.045d), 0d, 1d, 0d, 1d, 0.7d, 0.1d));
} } }
double top_188 = put_186(0d, 0.07d, 0d, 0d, 1d, 0d, 1d, 0.75d, 0.15d);
{ double i_209 = 0d;
for (; (i_209 < 6d); i_209++) { { _ = J.M(J.Get(o_185, N.idx, ref S[189]), N.push, ref S[190], J.At(e_187, i_209), top_188, J.At(e_187, ((i_209 + 1d) % 6d)));
} } }
{ Arr t16 = (kept103 ??= J.It(J.A(J.A(0.012d, 0d), J.A(0d, 0.012d)))); for (int it16 = 0; it16 < t16.n; it16++) { Val x_210 = J.At(t16.a[it16], 0d);
Val z_211 = J.At(t16.a[it16], 1d);
{ double k_212 = put_186((-J.N(x_210)), 0d, (-J.N(z_211)), 0d, 1d, 0d, 0.3d, 0.55d, 0.15d);
_ = put_186(x_210, 0d, z_211, 0d, 1d, 0d, 0.3d, 0.55d, 0.15d);
_ = put_186(x_210, (-0.75d), z_211, 0d, 1d, 0d, 0.2d, 0.4d, 0.1d);
_ = put_186((-J.N(x_210)), (-0.75d), (-J.N(z_211)), 0d, 1d, 0d, 0.2d, 0.4d, 0.1d);
_ = J.M(J.Get(o_185, N.idx, ref S[191]), N.push, ref S[192], k_212, (k_212 + 1d), (k_212 + 2d), k_212, (k_212 + 2d), (k_212 + 3d));
} } }
return done_14(o_185);
}
public static Val litter_28(Val scene_213, Val spots_214, Val cols_215, Val R_216) { Val m_218 = default(Val);
Val M_219 = default(Val);
Val q_220 = default(Val);
Val e_221 = default(Val);
Val c_222 = default(Val);
Val o_217 = part_13();
{ Arr t17 = (kept104 ??= J.It(J.A(J.A(0d, (-0.16d), 0d), J.A(0.09d, 0d, 0.03d), J.A(0d, 0.16d, 0.01d), J.A((-0.09d), 0d, 0.04d)))); for (int it17 = 0; it17 < t17.n; it17++) { Val x_223 = J.At(t17.a[it17], 0d);
Val z_224 = J.At(t17.a[it17], 1d);
Val y_225 = J.At(t17.a[it17], 2d);
{ _ = J.M(J.Get(o_217, N.pos, ref S[193]), N.push, ref S[194], x_223, y_225, z_224);
_ = J.M(J.Get(o_217, N.nor, ref S[195]), N.push, ref S[196], 0d, 1d, 0d);
_ = J.M(J.Get(o_217, N.col, ref S[197]), N.push, ref S[198], 1d, 1d, 1d);
} } }
_ = J.M(J.Get(o_217, N.idx, ref S[199]), N.push, ref S[200], 0d, 2d, 1d, 0d, 3d, 2d);
m_218 = (Val)new Three.InstancedMesh(done_14(o_217), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L5, Three.DoubleSide))), J.Len(spots_214));
M_219 = (Val)new Three.Matrix4();
q_220 = (Val)new Three.Quaternion();
e_221 = (Val)new Three.Euler();
c_222 = (Val)new Three.Color();
_ = J.M(spots_214, N.forEach, ref S[201], J.F2((_29, p_226, i_227) => { _ = J.M(e_221, N.set, ref S[202], ((J.N(J.C(R_216)) - 0.5d) * 0.5d), (J.N(J.C(R_216)) * 6.28d), ((J.N(J.C(R_216)) - 0.5d) * 0.5d));
_ = J.M(M_219, N.compose, ref S[203], p_226, J.M(q_220, N.setFromEuler, ref S[204], e_221), J.M(v_4, N.setScalar, ref S[205], (0.7d + (J.N(J.C(R_216)) * 0.7d))));
_ = J.M(m_218, N.setMatrixAt, ref S[206], i_227, M_219);
_ = J.M(m_218, N.setColorAt, ref S[207], i_227, J.M(c_222, N.set, ref S[208], J.At(cols_215, Math.Floor((J.N(J.C(R_216)) * J.Len(cols_215))))));
return default(Val);
}));
_ = J.Set(m_218, N.receiveShadow, ref S[209], true);
_ = J.Set(m_218, N.frustumCulled, ref S[210], false);
_ = J.M(scene_213, N.add, ref S[211], m_218);
return m_218;
}
public static Val crown_29(Val scene_228, Val puffs_229, Val leaves_230, double size_231, Val R_232) { Val o_233 = part_13();
Val mid_234 = (Val)new Three.Vector3();
{ Arr t18 = J.It(puffs_229); for (int it18 = 0; it18 < t18.n; it18++) { Val p_239 = t18.a[it18];
{ _ = J.M(mid_234, N.add, ref S[212], J.M(v_4, N.set, ref S[213], J.X(p_239, ref S[214]), J.Y(p_239, ref S[215]), J.Z(p_239, ref S[216])));
} } }
_ = J.M(mid_234, N.divideScalar, ref S[217], J.Len(puffs_229));
_ = J.Set(mid_234, N.y, ref S[219], (J.Yn(mid_234, ref S[218]) - 2d));
Val c_235 = (Val)new Three.Color();
Val org_236 = J.M(mid_234, N.clone, ref S[220]);
{ Arr t19 = J.It(puffs_229); for (int it19 = 0; it19 < t19.n; it19++) { Val p_240 = t19.a[it19];
{ double s_241 = J.Len(J.Get(o_233, N.col, ref S[221]));
_ = puff_11(o_233, (Val)new Three.Vector3(J.X(p_240, ref S[222]), J.Y(p_240, ref S[223]), J.Z(p_240, ref S[224])), J.Gn(p_240, N.rx, ref S[225]), J.Gn(p_240, N.ry, ref S[226]), J.N(leaves_230), size_231, R_232, mid_234);
_ = J.M(c_235, N.set, ref S[227], J.Get(p_240, N.c, ref S[228]));
{ double i_242 = s_241;
for (; (i_242 < J.Len(J.Get(o_233, N.col, ref S[230]))); _ = (i_242 += 3d)) { { _ = J.SetK(J.Tmp(out Val t20, J.Get(o_233, N.col, ref S[231])), i_242, (J.N(J.GetK(t20, i_242)) * J.Gn(c_235, N.r, ref S[232])));
_ = J.SetK(J.Tmp(out Val t21, J.Get(o_233, N.col, ref S[233])), J.Tmp(out double t22, (i_242 + 1d)), (J.N(J.GetK(t21, t22)) * J.N(J.Get(c_235, N.g, ref S[234]))));
_ = J.SetK(J.Tmp(out Val t23, J.Get(o_233, N.col, ref S[235])), J.Tmp(out double t24, (i_242 + 2d)), (J.N(J.GetK(t23, t24)) * J.N(J.Get(c_235, N.b, ref S[236]))));
} } }
} } }
{ double i_243 = 0d;
for (; (i_243 < J.Len(J.Get(o_233, N.pos, ref S[238]))); _ = (i_243 += 3d)) { { _ = J.SetK(J.Tmp(out Val t25, J.Get(o_233, N.pos, ref S[239])), i_243, (J.N(J.GetK(t25, i_243)) - J.Xn(org_236, ref S[240])));
_ = J.SetK(J.Tmp(out Val t26, J.Get(o_233, N.pos, ref S[241])), J.Tmp(out double t27, (i_243 + 1d)), (J.N(J.GetK(t26, t27)) - J.Yn(org_236, ref S[242])));
_ = J.SetK(J.Tmp(out Val t28, J.Get(o_233, N.pos, ref S[243])), J.Tmp(out double t29, (i_243 + 2d)), (J.N(J.GetK(t28, t29)) - J.Zn(org_236, ref S[244])));
} } }
Val g_237 = done_14(o_233);
_ = J.M(g_237, N.computeBoundingSphere, ref S[245]);
Val m_238 = (Val)new Three.InstancedMesh(g_237, leafMat_17(default(Val)), 1d);
_ = J.M(m_238, N.setMatrixAt, ref S[246], 0d, (Val)new Three.Matrix4());
_ = J.M(J.Get(m_238, N.position, ref S[247]), N.copy, ref S[248], org_236);
_ = J.Set(m_238, N.castShadow, ref S[250], J.Set(m_238, N.receiveShadow, ref S[249], true));
_ = J.Set(m_238, N.frustumCulled, ref S[251], false);
_ = J.M(scene_228, N.add, ref S[252], m_238);
return m_238;
}
public static Val clump_31(Val p31_0, double size_245) { Val leaves_244 = J.Def(p31_0) ? p31_0 : (Val)(200d);
double a_247 = default(double);
string k_246 = ((J.S(leaves_244) + "|") + J.S(size_245));
if (J.T(J.GetK(clumps_30, k_246))) { return J.GetK(clumps_30, k_246);
}
a_247 = 77d;
Val R_248 = J.F0((_32) => { _ = (a_247 = ((a_247 * 16807d) % 2147483647d));
return (Val)((a_247 / 2147483647d));
});
Val o_249 = part_13();
_ = puff_11(o_249, (Val)new Three.Vector3(), 1d, 1d, J.N(leaves_244), size_245, R_248, (Val)new Three.Vector3(0d, (-0.5d), 0d));
Val c_250 = (Val)new Three.SphereGeometry(0.8d, 10d, 7d);
Val p_251 = J.Get(J.Get(c_250, N.attributes, ref S[253]), N.position, ref S[254]);
double b0_252 = (J.Len(J.Get(o_249, N.pos, ref S[255])) / 3d);
{ double i_253 = 0d;
for (; (i_253 < J.N(J.Get(p_251, N.count, ref S[257]))); i_253++) { { _ = J.M(J.Get(o_249, N.pos, ref S[258]), N.push, ref S[259], J.M(p_251, N.getX, ref S[260], i_253), J.M(p_251, N.getY, ref S[261], i_253), J.M(p_251, N.getZ, ref S[262], i_253));
_ = J.M(J.Get(o_249, N.nor, ref S[263]), N.push, ref S[264], (J.N(J.M(p_251, N.getX, ref S[265], i_253)) / 0.8d), (J.N(J.M(p_251, N.getY, ref S[266], i_253)) / 0.8d), (J.N(J.M(p_251, N.getZ, ref S[267], i_253)) / 0.8d));
double q_254 = (0.42d + (0.2d * J.N(J.M(p_251, N.getY, ref S[268], i_253))));
_ = J.M(J.Get(o_249, N.col, ref S[269]), N.push, ref S[270], q_254, q_254, q_254);
} } }
{ Arr t30 = J.It(J.Get(J.Get(c_250, N.index, ref S[271]), N.array, ref S[272])); for (int it30 = 0; it30 < t30.n; it30++) { Val i_255 = t30.a[it30];
{ _ = J.M(J.Get(o_249, N.idx, ref S[273]), N.push, ref S[274], J.Add((Val)(b0_252), i_255));
} } }
return J.SetK(clumps_30, k_246, done_14(o_249));
}
public static Val frondGeo_33() { double L_258 = default(double);
if (J.T(frond_32)) { return frond_32;
}
Val o_256 = part_13();
double N_257 = 13d;
L_258 = 3.3d;
Val at_259(double t_260) => J.A(((L_258 * t_260) * (1d - (0.18d * t_260))), ((1.5d * t_260) * t_260));
{ double i_261 = 0d;
for (; (i_261 < N_257); i_261++) { { { Arr t31 = (kept105 ??= J.It(J.A((-1d), 1d))); for (int it31 = 0; it31 < t31.n; it31++) { Val sd_262 = t31.a[it31];
{ double t_263 = (0.08d + ((i_261 / N_257) * 0.92d));
Val t32 = at_259(t_263);
Val y_264 = J.At(t32, 0d);
Val z_265 = J.At(t32, 1d);
Val t33 = at_259(Lib.Min(1d, (t_263 + 0.1d)));
Val y2_266 = J.At(t33, 0d);
Val z2_267 = J.At(t33, 1d);
double w_268 = (0.85d * Lib.Sin((Math.PI * Lib.Min(0.97d, (0.16d + (t_263 * 0.82d))))));
double k_269 = (J.Len(J.Get(o_256, N.pos, ref S[275])) / 3d);
double sh_270 = (0.7d + (0.35d * t_263));
_ = J.MN(J.Get(o_256, N.pos, ref S[276]), N.push, ref S[277], J.L(0d, y_264, z_265, 0d, y2_266, z2_267, (J.N(sd_262) * w_268), J.Add(y2_266, (Val)(0.32d)), J.Add(J.Add(z2_267, (Val)(0.28d)), (Val)((0.2d * w_268))), ((J.N(sd_262) * w_268) * 0.55d), J.Add(y_264, (Val)(0.1d)), J.Add(z_265, (Val)(0.1d))));
{ Arr t34 = (kept106 ??= J.It(J.A(J.A(0.62d), J.A(0.7d), J.A(1.15d), J.A(0.9d)))); for (int it34 = 0; it34 < t34.n; it34++) { Val c_271 = J.At(t34.a[it34], 0d);
{ _ = J.M(J.Get(o_256, N.nor, ref S[278]), N.push, ref S[279], (J.N(sd_262) * 0.35d), 0.3d, (-0.9d));
_ = J.M(J.Get(o_256, N.col, ref S[280]), N.push, ref S[281], (J.N(c_271) * sh_270), (J.N(c_271) * sh_270), ((J.N(c_271) * sh_270) * 0.8d));
} } }
_ = J.M(J.Get(o_256, N.idx, ref S[282]), N.push, ref S[283], k_269, (k_269 + 1d), (k_269 + 3d), (k_269 + 1d), (k_269 + 2d), (k_269 + 3d));
} } }
} } }
return (frond_32 = done_14(o_256));
}
public static Val lathe_34(Val pts_272, Val n_273, Val col_274) { Val g_275 = (Val)new Three.LatheGeometry(J.M(pts_272, N.map, ref S[284], J.F1((_36, p36_0) => { Val x_278 = J.At(p36_0, 0d);
Val y_279 = J.At(p36_0, 1d);
return (Val)new Three.Vector2(x_278, y_279); })), n_273);
Val p_276 = J.Get(J.Get(g_275, N.attributes, ref S[285]), N.position, ref S[286]);
Val c_277 = Lib.New_Float32Array((J.N(J.Get(p_276, N.count, ref S[287])) * 3d));
{ double i_280 = 0d;
for (; (i_280 < J.N(J.Get(p_276, N.count, ref S[289]))); i_280++) { { Val q_281 = J.C(col_274, Lib.Hypot(J.N(J.M(p_276, N.getX, ref S[290], i_280)), J.N(J.M(p_276, N.getZ, ref S[291], i_280))), J.M(p_276, N.getY, ref S[292], i_280), Lib.Atan2(J.N(J.M(p_276, N.getZ, ref S[293], i_280)), J.N(J.M(p_276, N.getX, ref S[294], i_280))));
_ = J.SetK(c_277, (i_280 * 3d), J.SetK(c_277, ((i_280 * 3d) + 1d), J.SetK(c_277, ((i_280 * 3d) + 2d), q_281)));
} } }
_ = J.M(g_275, N.setAttribute, ref S[295], "color", (Val)new Three.BufferAttribute(c_277, 3d));
_ = J.M(g_275, N.deleteAttribute, ref S[296], "uv");
return g_275;
}
}
}

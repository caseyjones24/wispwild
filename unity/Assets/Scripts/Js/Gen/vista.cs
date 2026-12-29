// Written by unity/tools/translate from src/vista.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_vista {
static readonly Site[] S = new Site[278];
static readonly Lit L0 = new Lit(N.flag, N.x, N.y, N.z, N.r, N.up, N.down, N.seed, N.mark, N.turf, N.lamp);
static readonly Lit L1 = new Lit(N.x, N.y, N.z, N.r, N.up, N.down, N.seed);
static readonly Lit L2 = new Lit(N.vertexColors, N.fog, N.depthWrite);
static readonly Lit L3 = new Lit(N.size, N.sizeAttenuation, N.vertexColors, N.depthWrite);
static readonly Lit L4 = new Lit(N.blending);
static readonly Lit L5 = new Lit(N.vertexColors, N.fog);
static readonly Lit L6 = new Lit(N.q, N.m, N.lamp);
static readonly Lit L7 = new Lit(N.opacity);
static readonly Lit L8 = new Lit(N.m, N.v, N.w);
static readonly Lit L9 = new Lit(N.color, N.map, N.side, N.fog);
public static Val SKY_7;
public static Val DAWN_8;
public static double FAR_9;
public static Val SUN_10;
public static double HAZE_11;
public static double HAZE2_12;
public static Val ISLES_13;
public static Val A_14;
public static Val B_15;
public static readonly Cls Vista_16 = new Cls("Vista");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; SKY_7 = default(Val); DAWN_8 = default(Val); FAR_9 = default(double); SUN_10 = default(Val); HAZE_11 = default(double); HAZE2_12 = default(double); ISLES_13 = default(Val); A_14 = default(Val); B_15 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_backdrop.Init();
M_voyage.Init();
Main();
}
static Val Main() { Val self = default(Val);
SKY_7 = J.A(J.A((-0.5d), 792624d), J.A((-0.1d), 1916002d), J.A(0d, 4158366d), J.A(0.05d, 3630998d), J.A(0.16d, 2048628d), J.A(0.34d, 1189200d), J.A(0.6d, 660268d), J.A(1d, 395800d));
DAWN_8 = J.A(J.A((-0.5d), 3824256d), J.A((-0.1d), 8033454d), J.A(0d, 15777936d), J.A(0.05d, 14723724d), J.A(0.16d, 9410746d), J.A(0.34d, 5535916d), J.A(0.6d, 2904720d), J.A(1d, 1849970d));
FAR_9 = 900d;
SUN_10 = J.A(0d, 26d);
HAZE_11 = 4156824d;
HAZE2_12 = 14200984d;
ISLES_13 = J.A(J.O(L0, "lighthouse", (-25d), (-5.5d), (-78d), 13d, 3.6d, 11d, 3d, "light", 7315530d, 16767120d), J.O(L0, "heart", 37d, (-3d), (-108d), 18d, 7d, 16d, 12d, "tower", 12619840d, 16752704d), J.O(L0, "heart2", (-88d), (-7d), (-190d), 24d, 7d, 17d, 23d, "peak", 5937792d, 8376575d), J.O(L0, "heart4", 104d, 6d, (-230d), 22d, 13d, 24d, 34d, "peak", 9480272d, 13168848d), J.O(L0, "heart5", (-46d), 0d, (-290d), 20d, 7d, 18d, 47d, "peak", 8024232d, 12626175d), J.O(L0, "heart3", 60d, 4d, (-400d), 24d, 26d, 24d, 58d, "peak", 11583696d, 16777215d), J.O(L1, (-170d), 6d, (-420d), 34d, 12d, 30d, 66d), J.O(L1, 180d, (-4d), (-420d), 30d, 9d, 26d, 75d), J.O(L1, 13d, (-11d), (-200d), 7d, 1.5d, 8d, 83d), J.O(L1, (-9.5d), (-7.5d), (-60d), 2.2d, 0.5d, 3d, 91d));
A_14 = (Val)new Three.Color();
B_15 = (Val)new Three.Color();
Vista_16.Setup(default(Val));
Vista_16.ctor = (Fn)J.F1(Vista_16_ctor).o;
Vista_16.Method(N.update, J.F1(Vista_16_update));
Vista_16.Method(N.drop, J.F0(Vista_16_drop));
return default(Val);
}
public static Val Vista_16_ctor(Val self, Val G_17) { Val s_18 = default(Val);
bool day_19 = default(bool);
Val sc_20 = default(Val);
double haze_21 = default(double);
Val R_22 = default(Val);
Val soft_25 = default(Val);
Val seen_31 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_17);
_ = J.Set(self, N.t, ref S[1], 0d);
s_18 = J.Get(G_17, N.state, ref S[2]);
day_19 = J.T(J.Set(self, N.day, ref S[4], !!J.T(J.Get(s_18, N.sunEnd, ref S[3]))));
sc_20 = J.Set(self, N.scene, ref S[5], (Val)new Three.Scene());
haze_21 = (day_19 ? HAZE2_12 : HAZE_11);
R_22 = M_backdrop.rng_16((Val)(5d));
_ = J.Set(self, N.camera, ref S[6], (Val)new Three.PerspectiveCamera(36d, (J.N(Lib.g_innerWidth) / J.N(Lib.g_innerHeight)), 0.5d, 2000d));
_ = J.Set(sc_20, N.background, ref S[7], (Val)new Three.Color((day_19 ? 3824256d : 792624d)));
Val add_23(Val o_32, Val ro_33) { if (!J.Eq(ro_33, default(Val))) { _ = J.Set(o_32, N.renderOrder, ref S[8], ro_33);
}
_ = J.Set(o_32, N.frustumCulled, ref S[9], false);
_ = J.M(sc_20, N.add, ref S[10], o_32);
return o_32;
}
{ double wide_35 = default(double);
double high_36 = default(double);
Val pos_37 = default(Val);
Val col_38 = default(Val);
Val idx_39 = default(Val);
Val T_34 = (day_19 ? DAWN_8 : SKY_7);
wide_35 = 1100d;
high_36 = 620d;
pos_37 = J.A();
col_38 = J.A();
idx_39 = J.A();
_ = J.M(T_34, N.forEach, ref S[11], J.F2((_3, p3_0, i_43) => { Val h_41 = J.At(p3_0, 0d);
Val c_42 = J.At(p3_0, 1d);
_ = J.M(A_14, N.set, ref S[12], c_42);
{ Arr t1 = J.It(J.A((-wide_35), wide_35)); for (int it1 = 0; it1 < t1.n; it1++) { Val x_44 = t1.a[it1];
{ _ = J.M(pos_37, N.push, ref S[13], x_44, (J.N(h_41) * high_36), ((-FAR_9) - 60d));
_ = J.M(col_38, N.push, ref S[14], J.Get(A_14, N.r, ref S[15]), J.Get(A_14, N.g, ref S[16]), J.Get(A_14, N.b, ref S[17]));
} } }
if (J.T(i_43)) { _ = J.M(idx_39, N.push, ref S[18], ((J.N(i_43) * 2d) - 2d), ((J.N(i_43) * 2d) - 1d), ((J.N(i_43) * 2d) + 1d), ((J.N(i_43) * 2d) - 2d), ((J.N(i_43) * 2d) + 1d), (J.N(i_43) * 2d));
}
return default(Val);
}));
Val g_40 = (Val)new Three.BufferGeometry();
_ = J.M(g_40, N.setAttribute, ref S[19], "position", (Val)new Three.Float32BufferAttribute(pos_37, 3d));
_ = J.M(g_40, N.setAttribute, ref S[20], "color", (Val)new Three.Float32BufferAttribute(col_38, 3d));
_ = J.M(g_40, N.setIndex, ref S[21], idx_39);
_ = add_23((Val)new Three.Mesh(g_40, (Val)new Three.MeshBasicMaterial(J.O(L2, true, false, false))), (Val)((-20d)));
}
if (!day_19) { double n_45 = 260d;
Val pos_46 = J.A();
Val col_47 = J.A();
{ double i_49 = 0d;
for (; (i_49 < n_45); i_49++) { { double h_50 = (0.1d + (Math.Pow(J.N(J.C(R_22)), 0.8d) * 0.6d));
double b_51 = ((0.25d + (Math.Pow(J.N(J.C(R_22)), 3d) * 0.9d)) * Lib.Min(1d, (h_50 * 3d)));
_ = J.M(pos_46, N.push, ref S[22], ((J.N(J.C(R_22)) - 0.5d) * 1500d), (h_50 * 620d), ((-FAR_9) - 30d));
_ = J.M(J.M(A_14, N.set, ref S[23], ((J.N(J.C(R_22)) < 0.3d) ? 11131135d : 16777215d)), N.multiplyScalar, ref S[24], b_51);
_ = J.M(col_47, N.push, ref S[25], J.Get(A_14, N.r, ref S[26]), J.Get(A_14, N.g, ref S[27]), J.Get(A_14, N.b, ref S[28]));
} } }
Val g_48 = (Val)new Three.BufferGeometry();
_ = J.M(g_48, N.setAttribute, ref S[29], "position", (Val)new Three.Float32BufferAttribute(pos_46, 3d));
_ = J.M(g_48, N.setAttribute, ref S[30], "color", (Val)new Three.Float32BufferAttribute(col_47, 3d));
_ = add_23((Val)new Three.Points(g_48, (Val)new Three.PointsMaterial(J.O(L3, 2d, false, true, false))), (Val)((-19d)));
}
Val sheet_24(Val map_52, Val color_53, Val p4_2) { Val o_54 = J.Def(p4_2) ? p4_2 : (Val)J.O0();
return (Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1d), (Val)new Three.MeshBasicMaterial((Val)J.O0().Put(N.map, map_52).Put(N.color, color_53).Put(N.transparent, true).Put(N.depthWrite, false).Put(N.fog, false).Spread(o_54))); }
soft_25 = M_backdrop.radial_15(J.A(J.A(0d, "rgba(255,255,255,1)"), J.A(0.25d, "rgba(255,255,255,0.45)"), J.A(0.6d, "rgba(255,255,255,0.12)"), J.A(1d, "rgba(255,255,255,0)")), 128d);
Val disc_26 = M_backdrop.radial_15(J.A(J.A(0d, "rgba(255,255,255,1)"), J.A(0.96d, "rgba(255,255,255,1)"), J.A(1d, "rgba(255,255,255,0)")), 512d);
double r_27 = 46d;
_ = J.Set(self, N.lit, ref S[33], (day_19 ? 1d : Lib.Min(1d, (J.N((J.T(out Val t2, (J.NN(out Val t3, J.Get(G_17, N.missions, ref S[31])) && J.NN(out Val t4, J.Get(t3, N.count, ref S[32])) ? J.CS(t4, t3) : default(Val))) ? t2 : (Val)(0d))) / 60d))));
Val at_28(Val m_55, Val x_56, Val y_57, double z_58, double size_59, double ro_60) { _ = J.M(J.Get(m_55, N.position, ref S[34]), N.set, ref S[35], x_56, y_57, z_58);
_ = J.M(J.Get(m_55, N.scale, ref S[36]), N.set, ref S[37], size_59, size_59, 1d);
return add_23(m_55, (Val)(ro_60));
}
_ = J.Set(self, N.glow, ref S[39], at_28(sheet_24(soft_25, (Val)((day_19 ? 16758896d : 13666888d)), J.O(L4, Three.AdditiveBlending)), J.At(SUN_10, 0d), J.At(SUN_10, 1d), (-FAR_9), (r_27 * (6d + (4d * J.N(J.Get(self, N.lit, ref S[38]))))), (-15d)));
_ = J.Set(self, N.ring, ref S[40], at_28(sheet_24(soft_25, (Val)(16758880d), J.O(L4, Three.AdditiveBlending)), J.At(SUN_10, 0d), J.At(SUN_10, 1d), ((-FAR_9) + 1d), (r_27 * 4d), (-14d)));
_ = at_28(sheet_24(disc_26, (Val)(16771776d), default(Val)), J.At(SUN_10, 0d), J.At(SUN_10, 1d), ((-FAR_9) + 2d), (r_27 * 2d), (-13d));
if (!day_19) { double off_61 = (r_27 * (0.17d + (1.5d * J.N(J.Get(self, N.lit, ref S[41])))));
_ = at_28(sheet_24(disc_26, (Val)(1850472d), default(Val)), J.Add(J.At(SUN_10, 0d), (Val)(off_61)), J.Add(J.At(SUN_10, 1d), (Val)((off_61 * 0.55d))), ((-FAR_9) + 3d), (r_27 * (1.9d - (0.1d * J.N(J.Get(self, N.lit, ref S[42]))))), (-12d));
}
Val cone_29(Val g_62, double x_63, double y_64, double z_65, double w_66, double h_67) { Val c_68 = J.M((Val)new Three.ConeGeometry(w_66, h_67, 6d), N.toNonIndexed, ref S[43]);
_ = J.M(c_68, N.translate, ref S[44], x_63, (y_64 + (h_67 / 2d)), z_65);
_ = J.M(g_62, N.push, ref S[45], J.A(c_68, 2379850d, 1d));
return default(Val);
}
_ = J.Set(self, N.isles, ref S[135], J.M(ISLES_13, N.map, ref S[46], J.F1((_7, q_69) => { Val parts_70 = default(Val);
bool awake_71 = default(bool);
Val p_73 = default(Val);
double k_77 = default(double);
parts_70 = J.A();
awake_71 = !!(J.T(J.Get(q_69, N.flag, ref S[47])) && J.T(J.GetK(s_18, J.Get(q_69, N.flag, ref S[48]))));
Val g_72 = M_backdrop.rock_21(J.Gn(q_69, N.r, ref S[49]), J.Get(q_69, N.up, ref S[50]), J.Get(q_69, N.down, ref S[51]), J.Get(q_69, N.seed, ref S[52]));
p_73 = J.Get(J.Get(g_72, N.attributes, ref S[53]), N.position, ref S[54]);
double top_74(double x_81, double z_82) { double y_83 = (-1000000000d);
double d_84 = 1000000000d;
{ double i_85 = 0d;
for (; (i_85 < J.N(J.Get(p_73, N.count, ref S[56]))); i_85++) { { double e_86 = (Math.Pow((J.N(J.M(p_73, N.getX, ref S[57], i_85)) - x_81), 2d) + Math.Pow((J.N(J.M(p_73, N.getZ, ref S[58], i_85)) - z_82), 2d));
if (((e_86 < d_84) && (J.N(J.M(p_73, N.getY, ref S[61], i_85)) > ((-0.02d) * J.N(J.Get(q_69, N.down, ref S[62])))))) { _ = (d_84 = e_86);
_ = (y_83 = J.N(J.M(p_73, N.getY, ref S[63], i_85)));
}
} } }
return y_83;
}
_ = J.M(parts_70, N.push, ref S[64], J.A(J.M(g_72, N.toNonIndexed, ref S[65]), Val.Null, 0d));
if (J.T(J.Get(q_69, N.mark, ref S[66]))) { { double i_87 = 0d;
for (; (i_87 < 46d); i_87++) { { double a_88 = (J.N(J.C(R_22)) * 6.283d);
double d_89 = (J.Gn(q_69, N.r, ref S[67]) * (0.25d + (0.6d * Math.Sqrt(J.N(J.C(R_22))))));
double x_90 = (Lib.Cos(a_88) * d_89);
double z_91 = (Lib.Sin(a_88) * d_89);
double h_92 = ((0.9d + (J.N(J.C(R_22)) * 1.1d)) * (0.6d + (J.Gn(q_69, N.r, ref S[68]) * 0.028d)));
if ((!J.Eq(J.Get(q_69, N.mark, ref S[69]), (Val)("peak")) && (Lib.Hypot(x_90, z_91) < (J.Gn(q_69, N.r, ref S[71]) * 0.3d)))) { continue;
}
_ = cone_29(parts_70, x_90, (top_74(x_90, z_91) - 0.15d), z_91, (h_92 * 0.3d), h_92);
} } }
}
double lampY_75 = (top_74(0d, 0d) + 1d);
Val tall_76(double rt_93, double rb_94, double h_95, double y_96, double c_97, double x_98) { Val m_99 = J.M((Val)new Three.CylinderGeometry(rt_93, rb_94, h_95, 10d), N.toNonIndexed, ref S[72]);
_ = J.M(m_99, N.translate, ref S[73], x_98, (y_96 + (h_95 / 2d)), 0d);
_ = J.M(parts_70, N.push, ref S[74], J.A(m_99, c_97, 1d));
return default(Val);
}
if (J.Eq(J.Get(q_69, N.mark, ref S[75]), (Val)("light"))) { double y_100 = (top_74(0d, 0d) - 0.3d);
_ = tall_76(0.42d, 0.62d, 4.2d, y_100, 9082020d, 0d);
_ = tall_76(0.7d, 0.62d, 0.22d, (y_100 + 4.2d), 4871268d, 0d);
_ = tall_76(0.4d, 0.4d, 0.75d, (y_100 + 4.4d), (awake_71 ? 16769184d : 3819094d), 0d);
_ = tall_76(0.05d, 0.62d, 0.6d, (y_100 + 5.15d), 5913140d, 0d);
_ = tall_76(0.9d, 0.9d, 1d, (top_74(2.6d, 0d) - 0.2d), 5917256d, 2.6d);
_ = tall_76(0.05d, 1.25d, 0.9d, (top_74(2.6d, 0d) + 0.8d), 5913140d, 2.6d);
_ = (lampY_75 = (y_100 + 4.8d));
}
if (J.Eq(J.Get(q_69, N.mark, ref S[76]), (Val)("tower"))) { double y_101 = (top_74(0d, 0d) - 0.6d);
_ = tall_76(1.5d, 2.1d, 7d, y_101, 5920352d, 0d);
_ = tall_76(2d, 1.6d, 0.6d, (y_101 + 7d), 4867664d, 0d);
_ = tall_76(1.1d, 1.35d, 3d, (y_101 + 7.6d), 5920352d, 0d);
_ = tall_76(0.05d, 1.7d, 2.4d, (y_101 + 10.6d), 6961712d, 0d);
_ = (lampY_75 = (y_101 + 9d));
}
k_77 = Lib.Min(0.86d, Math.Pow(((-J.Zn(q_69, ref S[77])) / 430d), 0.8d));
Val all_78 = J.M(parts_70, N.map, ref S[78], J.F1((_10, p10_0) => { Val o_102 = J.At(p10_0, 0d);
Val c_103 = J.At(p10_0, 1d);
Val n_104 = J.Get(J.Get(o_102, N.attributes, ref S[79]), N.normal, ref S[80]);
Val P_105 = J.Get(J.Get(o_102, N.attributes, ref S[81]), N.position, ref S[82]);
Val col_106 = Lib.New_Float32Array((J.N(J.Get(P_105, N.count, ref S[83])) * 3d));
if (J.T(J.Get(J.Get(o_102, N.attributes, ref S[84]), N.uv, ref S[85]))) { _ = J.M(o_102, N.deleteAttribute, ref S[86], "uv");
}
_ = J.M(o_102, N.computeVertexNormals, ref S[87]);
{ double i_107 = 0d;
for (; (i_107 < J.N(J.Get(P_105, N.count, ref S[89]))); i_107++) { { double y_108 = J.N(J.M(P_105, N.getY, ref S[90], i_107));
double up_109 = J.N(J.M(n_104, N.getY, ref S[91], i_107));
double back_110 = Lib.Max(0d, (-J.N(J.M(n_104, N.getZ, ref S[92], i_107))));
if (!J.Eq(c_103, Val.Null)) { _ = J.M(A_14, N.set, ref S[93], c_103);
} else { _ = J.M(A_14, N.set, ref S[94], (((up_109 > 0.45d) && (y_108 > ((-J.N(J.Get(q_69, N.down, ref S[96]))) * 0.05d))) ? 3561804d : 2242126d));
}
if ((awake_71 && (J.Eq(c_103, Val.Null) ? ((up_109 > 0.45d) && (y_108 > ((-J.N(J.Get(q_69, N.down, ref S[98]))) * 0.05d))) : J.Eq(c_103, (Val)(2379850d))))) { _ = J.M(A_14, N.lerp, ref S[99], J.M(B_15, N.set, ref S[100], J.Get(q_69, N.turf, ref S[101])), (J.Eq(c_103, Val.Null) ? 0.75d : 0.4d));
}
_ = J.M(A_14, N.multiplyScalar, ref S[102], ((0.34d + (0.3d * Lib.Max(0d, up_109))) + (day_19 ? 0.5d : 0.12d)));
_ = J.M(A_14, N.lerp, ref S[103], J.M(B_15, N.set, ref S[104], (day_19 ? 16765088d : 15773808d)), Lib.Min(0.5d, ((back_110 * Lib.Max(0d, (up_109 + 0.25d))) * 0.55d)));
if ((y_108 < 0d)) { _ = J.M(A_14, N.lerp, ref S[105], J.M(B_15, N.set, ref S[106], haze_21), Lib.Min(0.55d, (((-y_108) / J.N(J.Get(q_69, N.down, ref S[107]))) * 0.5d)));
}
_ = J.M(A_14, N.lerp, ref S[108], J.M(B_15, N.set, ref S[109], haze_21), k_77);
_ = J.M(col_106, N.set, ref S[110], J.A(J.Get(A_14, N.r, ref S[111]), J.Get(A_14, N.g, ref S[112]), J.Get(A_14, N.b, ref S[113])), (i_107 * 3d));
} } }
_ = J.M(o_102, N.setAttribute, ref S[114], "color", (Val)new Three.BufferAttribute(col_106, 3d));
return o_102;
}));
Val m_79 = add_23((Val)new Three.Mesh(Three.mergeGeometries(all_78, false), (Val)new Three.MeshBasicMaterial(J.O(L5, true, false))), default(Val));
_ = J.M(J.Get(m_79, N.position, ref S[115]), N.set, ref S[116], J.X(q_69, ref S[117]), J.Y(q_69, ref S[118]), J.Z(q_69, ref S[119]));
_ = J.Set(J.Get(m_79, N.rotation, ref S[122]), N.y, ref S[123], J.Get(q_69, N.seed, ref S[121]));
Val at2_80 = J.O(L6, q_69, m_79, Val.Null);
if (awake_71) { Val l_111 = J.Set(at2_80, N.lamp, ref S[125], sheet_24(soft_25, J.Get(q_69, N.lamp, ref S[124]), J.O(L4, Three.AdditiveBlending)));
_ = J.M(J.Get(l_111, N.position, ref S[126]), N.set, ref S[127], J.X(q_69, ref S[128]), (J.Yn(q_69, ref S[129]) + lampY_75), (J.Zn(q_69, ref S[130]) + 1.5d));
_ = J.M(J.Get(l_111, N.scale, ref S[131]), N.setScalar, ref S[132], (J.Eq(J.Get(q_69, N.mark, ref S[133]), (Val)("peak")) ? (J.Gn(q_69, N.r, ref S[134]) * 0.6d) : 5d));
_ = add_23(l_111, (Val)(6d));
}
return at2_80;
})));
Val fogTex_30 = M_backdrop.radial_15(J.A(J.A(0d, "rgba(255,255,255,1)"), J.A(0.3d, "rgba(255,255,255,0.62)"), J.A(0.65d, "rgba(255,255,255,0.2)"), J.A(1d, "rgba(255,255,255,0)")), 128d);
_ = J.Set(self, N.mist, ref S[136], J.A());
{ double i_112 = 0d;
for (; (i_112 < 26d); i_112++) { { double z_113 = ((-55d) - (Math.Pow((i_112 / 26d), 1.6d) * 430d));
double w_114 = ((-z_113) * (0.9d + (J.N(J.C(R_22)) * 0.9d)));
double near_115 = (1d - Lib.Min(1d, ((-z_113) / 480d)));
Val m_116 = sheet_24(fogTex_30, J.M(J.M(J.M(A_14, N.set, ref S[137], haze_21), N.lerp, ref S[138], J.M(B_15, N.set, ref S[139], (day_19 ? 16769216d : 2379900d)), (near_115 * 0.6d)), N.getHex, ref S[140]), J.O(L7, (0.1d + (0.2d * J.N(J.C(R_22))))));
_ = J.M(J.Get(m_116, N.position, ref S[141]), N.set, ref S[142], (((J.N(J.C(R_22)) - 0.5d) * (-z_113)) * 1.9d), (((z_113 * (0.1d + (0.05d * near_115))) - 3d) + (J.N(J.C(R_22)) * 3d)), z_113);
_ = J.M(J.Get(m_116, N.scale, ref S[143]), N.set, ref S[144], w_114, (w_114 * 0.16d), 1d);
_ = add_23(m_116, (Val)((2d + ((z_113 + 500d) / 200d))));
_ = J.M(J.Get(self, N.mist, ref S[145]), N.push, ref S[146], J.O(L8, m_116, ((0.25d + (J.N(J.C(R_22)) * 0.5d)) * (J.T((i_112 % 2d)) ? 1d : (-1d))), ((-z_113) * 1.3d)));
} } }
_ = J.Set(self, N.ship, ref S[147], M_voyage.buildShip_20());
seen_31 = Lib.New_Map();
_ = J.M(J.Get(self, N.ship, ref S[148]), N.traverse, ref S[149], J.F1((_11, o_117) => { if (J.T(J.Get(o_117, N.isMesh, ref S[150]))) { _ = J.Set(o_117, N.castShadow, ref S[152], J.Set(o_117, N.receiveShadow, ref S[151], false));
_ = J.Set(o_117, N.frustumCulled, ref S[153], false);
if (!J.T(J.M(seen_31, N.has, ref S[154], J.Get(o_117, N.material, ref S[155])))) { Val c_118 = J.M(J.Get(J.Get(o_117, N.material, ref S[156]), N.color, ref S[157]), N.clone, ref S[158]);
double g_119 = (((J.Gn(c_118, N.r, ref S[159]) * 0.4d) + (J.N(J.Get(c_118, N.g, ref S[160])) * 0.5d)) + (J.N(J.Get(c_118, N.b, ref S[161])) * 0.1d));
_ = J.M(J.M(J.M(c_118, N.lerp, ref S[162], J.M(B_15, N.setRGB, ref S[163], g_119, g_119, g_119), (day_19 ? 0.1d : 0.45d)), N.multiplyScalar, ref S[164], (day_19 ? 0.8d : 0.32d)), N.lerp, ref S[165], J.M(B_15, N.set, ref S[166], haze_21), (day_19 ? 0.2d : 0.3d));
_ = J.M(seen_31, N.set, ref S[167], J.Get(o_117, N.material, ref S[168]), (Val)new Three.MeshBasicMaterial(J.O(L9, c_118, (J.T(out Val t6, J.Get(J.Get(o_117, N.material, ref S[169]), N.map, ref S[170])) ? t6 : Val.Null), J.Get(J.Get(o_117, N.material, ref S[171]), N.side, ref S[172]), false)));
}
_ = J.Set(o_117, N.material, ref S[175], J.M(seen_31, N.get, ref S[173], J.Get(o_117, N.material, ref S[174])));
}
return default(Val);
}));
_ = add_23(J.Get(self, N.ship, ref S[176]), default(Val));
_ = J.M(J.Get(J.Get(self, N.ship, ref S[177]), N.scale, ref S[178]), N.setScalar, ref S[179], 0.5d);
_ = J.M(J.Get(self, N.camera, ref S[180]), N.updateProjectionMatrix, ref S[181]);
_ = J.M(self, N.update, ref S[182], 0d);
return default(Val);
}
public static Val Vista_16_update(Val self, Val dt_120) { Val t_121 = J.Set(self, N.t, ref S[184], J.Add(J.Get(self, N.t, ref S[183]), dt_120));
Val c_122 = J.Get(self, N.camera, ref S[185]);
double asp_123 = (J.N(Lib.g_innerWidth) / J.N(Lib.g_innerHeight));
if ((Math.Abs((J.Gn(c_122, N.aspect, ref S[187]) - asp_123)) > 0.001d)) { _ = J.Set(c_122, N.aspect, ref S[188], asp_123);
_ = J.M(c_122, N.updateProjectionMatrix, ref S[189]);
}
_ = J.M(J.Get(c_122, N.position, ref S[190]), N.set, ref S[191], (Lib.Sin((J.N(t_121) * 0.07d)) * 1.6d), (1.5d + (Lib.Sin((J.N(t_121) * 0.11d)) * 0.4d)), 0d);
_ = J.M(c_122, N.lookAt, ref S[192], (J.Xn(J.Get(c_122, N.position, ref S[193]), ref S[194]) * 0.4d), 14.5d, (-100d));
double beat_124 = (1d + (Lib.Sin((J.N(t_121) * 0.9d)) * 0.05d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[197]), N.material, ref S[198]), N.opacity, ref S[199], (0.75d * beat_124));
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[202]), N.material, ref S[203]), N.opacity, ref S[204], (0.8d * beat_124));
{ Arr t9 = J.It(J.Get(self, N.isles, ref S[205])); for (int it9 = 0; it9 < t9.n; it9++) { Val i_127 = t9.a[it9];
{ double y_128 = (J.Yn(J.Get(i_127, N.q, ref S[206]), ref S[207]) + ((Lib.Sin(J.N(J.Add((Val)((J.N(t_121) * 0.35d)), J.Get(J.Get(i_127, N.q, ref S[208]), N.seed, ref S[209])))) * J.Gn(J.Get(i_127, N.q, ref S[210]), N.r, ref S[211])) * 0.018d));
if (J.T(J.Get(i_127, N.lamp, ref S[212]))) { _ = J.Set(J.Tmp(out Val t10, J.Get(J.Get(i_127, N.lamp, ref S[213]), N.position, ref S[214])), N.y, ref S[219], (J.Yn(t10, ref S[215]) + (y_128 - J.Yn(J.Get(J.Get(i_127, N.m, ref S[216]), N.position, ref S[217]), ref S[218]))));
_ = J.Set(J.Get(J.Get(i_127, N.lamp, ref S[224]), N.material, ref S[225]), N.opacity, ref S[226], (0.75d + (0.15d * Lib.Sin(J.N(J.Add((Val)((J.N(t_121) * 2.1d)), J.Get(J.Get(i_127, N.q, ref S[222]), N.seed, ref S[223])))))));
}
_ = J.Set(J.Get(J.Get(i_127, N.m, ref S[229]), N.position, ref S[230]), N.y, ref S[231], y_128);
} } }
{ Arr t13 = J.It(J.Get(self, N.mist, ref S[232])); for (int it13 = 0; it13 < t13.n; it13++) { Val q_129 = t13.a[it13];
{ _ = J.Set(J.Tmp(out Val t14, J.Get(J.Get(q_129, N.m, ref S[233]), N.position, ref S[234])), N.x, ref S[237], (J.Xn(t14, ref S[235]) + (J.N(J.Get(q_129, N.v, ref S[236])) * J.N(dt_120))));
if ((Math.Abs(J.Xn(J.Get(J.Get(q_129, N.m, ref S[242]), N.position, ref S[243]), ref S[244])) > J.N(J.Get(q_129, N.w, ref S[245])))) { _ = J.Set(J.Get(J.Get(q_129, N.m, ref S[250]), N.position, ref S[251]), N.x, ref S[252], ((-Lib.Sign(J.N(J.Get(q_129, N.v, ref S[248])))) * J.N(J.Get(q_129, N.w, ref S[249]))));
}
} } }
double x_125 = ((((J.N(t_121) * 0.55d) + 74d) % 150d) - 60d);
Val s_126 = J.Get(self, N.ship, ref S[253]);
_ = J.M(J.Get(s_126, N.position, ref S[254]), N.set, ref S[255], x_125, (11.5d + (Lib.Sin((J.N(t_121) * 0.5d)) * 0.4d)), (-118d));
_ = J.M(J.Get(s_126, N.rotation, ref S[256]), N.set, ref S[257], (Lib.Sin((J.N(t_121) * 0.6d)) * 0.03d), ((Math.PI / 2d) + 0.35d), (Lib.Sin((J.N(t_121) * 0.45d)) * 0.03d));
_ = J.Set(J.Tmp(out Val t16, J.Get(J.Get(J.Get(s_126, N.userData, ref S[258]), N.prop, ref S[259]), N.rotation, ref S[260])), N.z, ref S[262], (J.Zn(t16, ref S[261]) + (J.N(dt_120) * 6d)));
return default(Val);
}
public static Val Vista_16_drop(Val self) { _ = J.M(J.Get(self, N.scene, ref S[263]), N.traverse, ref S[264], J.F1((_14, o_130) => { if ((J.T(J.Get(o_130, N.geometry, ref S[265])) && !J.T(J.Get(o_130, N.isSprite, ref S[266])))) { _ = J.M(J.Get(o_130, N.geometry, ref S[267]), N.dispose, ref S[268]);
}
if (J.T(J.Get(o_130, N.material, ref S[269]))) { if ((J.T(J.Get(J.Get(o_130, N.material, ref S[270]), N.map, ref S[271])) && !J.T(J.Get(o_130, N.isSprite, ref S[272])))) { _ = J.M(J.Get(J.Get(o_130, N.material, ref S[273]), N.map, ref S[274]), N.dispose, ref S[275]);
}
_ = J.M(J.Get(o_130, N.material, ref S[276]), N.dispose, ref S[277]);
}
return default(Val);
}));
return default(Val);
}
}
}

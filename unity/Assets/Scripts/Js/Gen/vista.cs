// Written by unity/tools/translate from src/vista.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_vista {
static readonly Site[] S = new Site[126];
static readonly Lit L0 = new Lit(N.map, N.color, N.side);
static readonly Lit L1 = new Lit(N.map, N.color, N.blending);
static readonly Lit L2 = new Lit(N.m, N.k, N.i);
static readonly Lit L3 = new Lit(N.length);
static readonly Lit L4 = new Lit(N.map, N.color, N.opacity);
static readonly Lit L5 = new Lit(N.m, N.v);
public static double HIGH_3;
public static double U_4;
public static double SCALE_5;
public static Val SUN_6;
public static Val STARS_7;
public static readonly Cls Vista_10 = new Cls("Vista");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; HIGH_3 = default(double); U_4 = default(double); SCALE_5 = default(double); SUN_6 = default(Val); STARS_7 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_backdrop.Init();
Main();
}
static Val Main() { Val self = default(Val);
HIGH_3 = 60d;
U_4 = (HIGH_3 / 1125d);
SCALE_5 = 4d;
SUN_6 = J.A(1164d, 926d, 61.5d);
STARS_7 = J.A(J.A(984d, 186d, 1d), J.A(1152d, 180d, 0.9d), J.A(1483d, 118d, 0.9d), J.A(1601d, 243d, 1d), J.A(444d, 358d, 1d), J.A(1468d, 328d, 0.8d), J.A(862d, 294d, 0.7d), J.A(727d, 259d, 0.7d), J.A(137d, 378d, 0.7d), J.A(1865d, 271d, 0.7d), J.A(1010d, 564d, 0.7d), J.A(220d, 494d, 0.7d), J.A(1467d, 566d, 0.6d), J.A(315d, 244d, 0.7d));
Vista_10.Setup(default(Val));
Vista_10.ctor = (Fn)J.F2(Vista_10_ctor).o;
Vista_10.Method(N.update, J.F1(Vista_10_update));
Vista_10.Method(N.drop, J.F0(Vista_10_drop));
return default(Val);
}
public static Val Vista_10_ctor(Val self, Val G_13, Val model_14) { Val sc_16 = default(Val);
Val map_18 = default(Val);
Val soft_22 = default(Val);
Val sheet_23 = default(Val);
Val fog_25 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_13);
_ = J.Set(self, N.t, ref S[1], 0d);
Val s_15 = J.Get(G_13, N.state, ref S[2]);
sc_16 = J.Set(self, N.scene, ref S[3], (Val)new Three.Scene());
bool day_17 = !!J.T(J.Get(s_15, N.sunEnd, ref S[4]));
map_18 = (Val)J.O0();
_ = J.Set(sc_16, N.background, ref S[5], (Val)new Three.Color(724762d));
_ = J.M(J.Get(model_14, N.scene, ref S[6]), N.traverse, ref S[7], J.F1((_2, o_26) => { if (J.T(J.Get(o_26, N.material, ref S[8]))) { _ = J.SetK(map_18, J.Get(J.Get(o_26, N.material, ref S[9]), N.name, ref S[10]), J.Get(J.Get(o_26, N.material, ref S[11]), N.map, ref S[12]));
}
return default(Val);
}));
_ = J.Set(self, N.camera, ref S[13], (Val)new Three.PerspectiveCamera(36d, (16d / 9d), 1d, 400d));
double lit_19 = J.Set(self, N.lit, ref S[16], (day_17 ? 1d : Lib.Min(1d, (J.N((J.T(out Val t1, (J.NN(out Val t2, J.Get(G_13, N.missions, ref S[14])) && J.NN(out Val t3, J.Get(t2, N.count, ref S[15])) ? J.CS(t3, t2) : default(Val))) ? t1 : (Val)(0d))) / 60d))));
Val put_20(Val geo_27, Val mat_28, Val x_29, Val y_30, double ro_31) { Val m_32 = (Val)new Three.Mesh(geo_27, (Val)new Three.MeshBasicMaterial((Val)J.O0().Put(N.fog, false).Put(N.depthWrite, false).Put(N.depthTest, false).Put(N.transparent, true).Spread(mat_28)));
_ = J.M(J.Get(m_32, N.position, ref S[17]), N.set, ref S[18], X_8(x_29), Y_9(y_30), 0d);
_ = J.Set(m_32, N.renderOrder, ref S[19], ro_31);
_ = J.Set(m_32, N.frustumCulled, ref S[20], false);
_ = J.M(sc_16, N.add, ref S[21], m_32);
return m_32;
}
Val part_21(string name_33, double x0_34, double y0_35, double x1_36, double y1_37, double ro_38, Val p4_6) { Val o_39 = J.Def(p4_6) ? p4_6 : (Val)J.O0();
Val g_40 = (Val)new Three.PlaneGeometry(((x1_36 - x0_34) * U_4), ((y1_37 - y0_35) * U_4));
Val uv_41 = J.Get(J.Get(g_40, N.attributes, ref S[22]), N.uv, ref S[23]);
{ double i_42 = 0d;
for (; (i_42 < J.N(J.Get(uv_41, N.count, ref S[25]))); i_42++) { { _ = J.M(uv_41, N.setY, ref S[26], i_42, (1d - J.N(J.M(uv_41, N.getY, ref S[27], i_42))));
} } }
return put_20(g_40, (Val)J.O0().Put(N.map, J.GetK(map_18, name_33)).Put(N.color, (Val)new Three.Color(SCALE_5, SCALE_5, SCALE_5)).Spread(o_39), (Val)(((x0_34 + x1_36) / 2d)), (Val)(((y0_35 + y1_37) / 2d)), ro_38);
}
_ = J.Set(self, N.back, ref S[28], part_21("back", 0d, 0d, 2000d, 1125d, 0d, default(Val)));
_ = J.Set(self, N.boat, ref S[29], part_21("boat", 945d, 970d, 1035d, 1072d, 4d, default(Val)));
if ((lit_19 > 0d)) { Val t4 = SUN_6;
Val cx_43 = J.At(t4, 0d);
Val cy_44 = J.At(t4, 1d);
Val r_45 = J.At(t4, 2d);
double dark_46 = (J.N(r_45) * 0.97d);
double off_47 = (J.N(J.Add(r_45, (Val)(dark_46))) * lit_19);
double a_48 = (-0.6d);
double dx_49 = (Lib.Cos(a_48) * off_47);
double dy_50 = (Lib.Sin(a_48) * off_47);
Val out_51 = J.A();
double N_52 = 96d;
Val pos_53 = J.A();
Val uv_54 = J.A();
Val idx_55 = J.A();
if ((lit_19 >= 1d)) { _ = J.M(pos_53, N.push, ref S[30], cx_43, cy_44);
{ double i_58 = 0d;
for (; (i_58 <= N_52); i_58++) { { double b_59 = ((i_58 / N_52) * 6.28319d);
_ = J.M(out_51, N.push, ref S[31], J.A(J.Add(cx_43, (Val)((Lib.Cos(b_59) * J.N(J.Add(r_45, (Val)(1d)))))), J.Add(cy_44, (Val)((Lib.Sin(b_59) * J.N(J.Add(r_45, (Val)(1d))))))));
} } }
{ Arr t5 = J.It(out_51); for (int it5 = 0; it5 < t5.n; it5++) { Val p_60 = t5.a[it5];
{ _ = J.M(pos_53, N.push, ref S[32], J.At(p_60, 0d), J.At(p_60, 1d));
} } }
{ double i_61 = 1d;
for (; (i_61 <= N_52); i_61++) { { _ = J.M(idx_55, N.push, ref S[33], 0d, (i_61 + 1d), i_61);
} } }
} else { double d_62 = Lib.Max(off_47, 1d);
double half_63 = Math.Acos(Lib.Max((-1d), Lib.Min(1d, ((((d_62 * d_62) + (J.N(r_45) * J.N(r_45))) - (dark_46 * dark_46)) / ((2d * d_62) * J.N(r_45))))));
double half2_64 = Math.Acos(Lib.Max((-1d), Lib.Min(1d, ((((d_62 * d_62) + (dark_46 * dark_46)) - (J.N(r_45) * J.N(r_45))) / ((2d * d_62) * dark_46)))));
{ double i_65 = 0d;
for (; (i_65 <= N_52); i_65++) { { double k_66 = (i_65 / N_52);
double b_67 = ((a_48 + half_63) + (k_66 * (6.28319d - (2d * half_63))));
double c_68 = (((a_48 + Math.PI) - half2_64) + ((k_66 * 2d) * half2_64));
_ = J.M(pos_53, N.push, ref S[34], J.Add(cx_43, (Val)((Lib.Cos(b_67) * J.N(J.Add(r_45, (Val)(1d)))))), J.Add(cy_44, (Val)((Lib.Sin(b_67) * J.N(J.Add(r_45, (Val)(1d)))))), J.Add(J.Add(cx_43, (Val)(dx_49)), (Val)((Lib.Cos(c_68) * dark_46))), J.Add(J.Add(cy_44, (Val)(dy_50)), (Val)((Lib.Sin(c_68) * dark_46))));
if (J.T(i_65)) { _ = J.M(idx_55, N.push, ref S[35], ((i_65 * 2d) - 2d), ((i_65 * 2d) - 1d), (i_65 * 2d), ((i_65 * 2d) - 1d), ((i_65 * 2d) + 1d), (i_65 * 2d));
}
} } }
}
Val P_56 = J.A();
{ double i_69 = 0d;
for (; (i_69 < J.Len(pos_53)); _ = (i_69 += 2d)) { { _ = J.M(P_56, N.push, ref S[36], ((J.N(J.At(pos_53, i_69)) - J.N(cx_43)) * U_4), ((J.N(cy_44) - J.N(J.At(pos_53, (i_69 + 1d)))) * U_4), 0d);
_ = J.M(uv_54, N.push, ref S[37], ((J.N(J.At(pos_53, i_69)) - 1096d) / 136d), ((J.N(J.At(pos_53, (i_69 + 1d))) - 858d) / 136d));
} } }
Val g_57 = (Val)new Three.BufferGeometry();
_ = J.M(g_57, N.setAttribute, ref S[38], "position", (Val)new Three.Float32BufferAttribute(P_56, 3d));
_ = J.M(g_57, N.setAttribute, ref S[39], "uv", (Val)new Three.Float32BufferAttribute(uv_54, 2d));
_ = J.M(g_57, N.setIndex, ref S[40], idx_55);
_ = put_20(g_57, J.O(L0, J.Get(map_18, N.sun, ref S[41]), (Val)new Three.Color(SCALE_5, SCALE_5, SCALE_5), Three.DoubleSide), cx_43, cy_44, 1d);
}
soft_22 = M_backdrop.radial_15(J.A(J.A(0d, "rgba(255,255,255,1)"), J.A(0.25d, "rgba(255,255,255,0.45)"), J.A(0.6d, "rgba(255,255,255,0.12)"), J.A(1d, "rgba(255,255,255,0)")), 128d);
sheet_23 = (Val)new Three.PlaneGeometry(1d, 1d);
Val glow_24(Val x_70, Val y_71, double size_72, double color_73, double ro_74) { Val m_75 = put_20(sheet_23, J.O(L1, soft_22, color_73, Three.AdditiveBlending), x_70, y_71, ro_74);
_ = J.M(J.Get(m_75, N.scale, ref S[42]), N.setScalar, ref S[43], (size_72 * U_4));
return m_75;
}
_ = J.Set(self, N.glow, ref S[44], glow_24(J.At(SUN_6, 0d), (Val)((J.N(J.At(SUN_6, 1d)) - 10d)), (520d + (700d * lit_19)), 16751696d, 2d));
_ = J.Set(self, N.lamp, ref S[45], glow_24((Val)(1833d), (Val)(803d), 90d, 16756816d, 3d));
_ = J.Set(self, N.stars, ref S[47], J.M(STARS_7, N.map, ref S[46], J.F2((_6, p6_0, i_79) => { Val x_76 = J.At(p6_0, 0d);
Val y_77 = J.At(p6_0, 1d);
Val k_78 = J.At(p6_0, 2d);
return J.O(L2, glow_24(x_76, y_77, (26d * J.N(k_78)), 13624575d, 3d), k_78, i_79); })));
fog_25 = M_backdrop.radial_15(J.A(J.A(0d, "rgba(255,255,255,1)"), J.A(0.3d, "rgba(255,255,255,0.62)"), J.A(0.65d, "rgba(255,255,255,0.2)"), J.A(1d, "rgba(255,255,255,0)")), 128d);
_ = J.Set(self, N.mist, ref S[50], Lib.Array_from(J.O(L3, 9d), J.F2((_7, __80, i_81) => { Val m_82 = put_20(sheet_23, J.O(L4, fog_25, (J.T((J.N(i_81) % 3d)) ? 8361396d : 10724528d), (0.13d + (0.03d * (J.N(i_81) % 3d)))), (Val)((((J.N(i_81) * 613d) % 2400d) - 200d)), (Val)((1010d + ((J.N(i_81) * 37d) % 90d))), 5d);
_ = J.M(J.Get(m_82, N.scale, ref S[48]), N.set, ref S[49], ((620d + ((J.N(i_81) * 211d) % 420d)) * U_4), ((70d + ((J.N(i_81) * 29d) % 50d)) * U_4), 1d);
return J.O(L5, m_82, (((5d + ((J.N(i_81) * 7d) % 9d)) * U_4) * (J.T((J.N(i_81) % 2d)) ? 1d : (-1d))));
})));
_ = J.M(self, N.update, ref S[51], 0d);
return default(Val);
}
public static Val Vista_10_update(Val self, Val dt_83) { Val t_84 = J.Set(self, N.t, ref S[53], J.Add(J.Get(self, N.t, ref S[52]), dt_83));
Val c_85 = J.Get(self, N.camera, ref S[54]);
double asp_86 = (J.N(Lib.g_innerWidth) / J.N(Lib.g_innerHeight));
_ = J.Set(c_85, N.aspect, ref S[55], asp_86);
_ = J.M(c_85, N.updateProjectionMatrix, ref S[56]);
double tan_87 = Math.Tan(((J.N(J.Get(c_85, N.fov, ref S[57])) * Math.PI) / 360d));
double far_88 = (Lib.Min(((HIGH_3 / 2d) / tan_87), (((HIGH_3 * 8d) / 9d) / (tan_87 * asp_86))) * (0.975d + (0.012d * Lib.Sin((J.N(t_84) * 0.06d)))));
_ = J.M(J.Get(c_85, N.position, ref S[58]), N.set, ref S[59], (Lib.Sin((J.N(t_84) * 0.045d)) * 0.5d), (-0.25d), far_88);
_ = J.M(c_85, N.lookAt, ref S[60], J.X(J.Get(c_85, N.position, ref S[61]), ref S[62]), J.Y(J.Get(c_85, N.position, ref S[63]), ref S[64]), 0d);
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[68]), N.material, ref S[69]), N.opacity, ref S[70], ((0.2d + (0.16d * J.N(J.Get(self, N.lit, ref S[67])))) + (0.05d * Lib.Sin((J.N(t_84) * 0.7d)))));
_ = J.Set(J.Get(J.Get(self, N.lamp, ref S[73]), N.material, ref S[74]), N.opacity, ref S[75], ((0.42d + (0.06d * Lib.Sin((J.N(t_84) * 2.3d)))) + (0.04d * Lib.Sin((J.N(t_84) * 5.1d)))));
{ Arr t8 = J.It(J.Get(self, N.stars, ref S[76])); for (int it8 = 0; it8 < t8.n; it8++) { Val s_89 = t8.a[it8];
{ double b_90 = Lib.Max(0d, Lib.Sin(((J.N(t_84) * (0.5d + (0.11d * (J.N(J.Get(s_89, N.i, ref S[77])) % 5d)))) + (J.N(J.Get(s_89, N.i, ref S[78])) * 2.1d))));
_ = J.Set(J.Get(J.Get(s_89, N.m, ref S[82]), N.material, ref S[83]), N.opacity, ref S[84], (0.12d + (((0.6d * b_90) * b_90) * J.N(J.Get(s_89, N.k, ref S[81])))));
} } }
_ = J.Set(J.Get(J.Get(self, N.boat, ref S[87]), N.position, ref S[88]), N.y, ref S[89], (Y_9((Val)(1021d)) + ((Lib.Sin((J.N(t_84) * 0.9d)) * 1.1d) * U_4)));
_ = J.Set(J.Get(J.Get(self, N.boat, ref S[92]), N.rotation, ref S[93]), N.z, ref S[94], (Lib.Sin((J.N(t_84) * 0.63d)) * 0.012d));
{ Arr t12 = J.It(J.Get(self, N.mist, ref S[95])); for (int it12 = 0; it12 < t12.n; it12++) { Val q_91 = t12.a[it12];
{ _ = J.Set(J.Tmp(out Val t13, J.Get(J.Get(q_91, N.m, ref S[96]), N.position, ref S[97])), N.x, ref S[100], (J.Xn(t13, ref S[98]) + (J.N(J.Get(q_91, N.v, ref S[99])) * J.N(dt_83))));
if ((Math.Abs(J.Xn(J.Get(J.Get(q_91, N.m, ref S[104]), N.position, ref S[105]), ref S[106])) > (1400d * U_4))) { _ = J.Set(J.Get(J.Get(q_91, N.m, ref S[110]), N.position, ref S[111]), N.x, ref S[112], (((-Lib.Sign(J.N(J.Get(q_91, N.v, ref S[109])))) * 1400d) * U_4));
}
} } }
return default(Val);
}
public static Val Vista_10_drop(Val self) { _ = J.M(J.Get(self, N.scene, ref S[113]), N.traverse, ref S[114], J.F1((_10, o_92) => { if (J.T(J.Get(o_92, N.geometry, ref S[115]))) { _ = J.M(J.Get(o_92, N.geometry, ref S[116]), N.dispose, ref S[117]);
}
if (J.T(J.Get(o_92, N.material, ref S[118]))) { if (J.T(J.Get(J.Get(o_92, N.material, ref S[119]), N.map, ref S[120]))) { _ = J.M(J.Get(J.Get(o_92, N.material, ref S[121]), N.map, ref S[122]), N.dispose, ref S[123]);
}
_ = J.M(J.Get(o_92, N.material, ref S[124]), N.dispose, ref S[125]);
}
return default(Val);
}));
return default(Val);
}
public static double X_8(Val x_11) => ((J.N(x_11) - 1000d) * U_4);
public static double Y_9(Val y_12) => ((562.5d - J.N(y_12)) * U_4);
}
}

// Written by unity/tools/translate from src/shapes.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_shapes {
static readonly Site[] S = new Site[829];
static readonly Lit L0 = new Lit(N.side);
static readonly Lit L1 = new Lit(N.tex, N.side);
static readonly Lit L2 = new Lit(N.vertexColors);
static readonly Lit L3 = new Lit(N.name, N.parent, N.pivot, N.geos);
static readonly Lit L4 = new Lit(N.x, N.y, N.z);
static readonly Lit L5 = new Lit(N.color, N.life, N.size);
static readonly Lit L6 = new Lit(N.length);
public static double TAU_10;
public static double D_13;
public static Val HOT_20;
public static Val WHITE_21;
public static Val ICE_22;
public static Val kits_23;
public static readonly Cls Rig_24 = new Cls("Rig");
public static Val sv_29;
public static double BR_40;
public static Val LAMPS_42;
public static Val ROCK_44;
public static Val DK_46;
public static Val LT_47;
public static Val STACKS_50;
static Arr kept241;
static Arr kept242;
static Arr kept243;
static Arr kept244;
static Arr kept245;
static Arr kept246;
static Arr kept247;
static Arr kept248;
static Arr kept249;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; TAU_10 = default(double); D_13 = default(double); HOT_20 = default(Val); WHITE_21 = default(Val); ICE_22 = default(Val); kits_23 = default(Val); sv_29 = default(Val); BR_40 = default(double); LAMPS_42 = default(Val); ROCK_44 = default(Val); DK_46 = default(Val); LT_47 = default(Val); STACKS_50 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_beasts.Init();
M_fx.Init();
Main();
}
static Val Main() { Val self = default(Val);
TAU_10 = (Math.PI * 2d);
D_13 = 1d;
HOT_20 = (Val)new Three.Color(16738842d);
WHITE_21 = (Val)new Three.Color(16777215d);
ICE_22 = (Val)new Three.Color(2779802d);
kits_23 = (Val)J.O0();
Rig_24.Setup(default(Val));
Rig_24.ctor = (Fn)J.F1(Rig_24_ctor).o;
Rig_24.Method(N.tint, J.F2(Rig_24_tint));
sv_29 = (Val)new Three.Vector3();
BR_40 = 13144632d;
LAMPS_42 = J.A(J.A(0.42d, 0.18d, 1.12d, 1d), J.A((-0.43d), 0.14d, 1.06d, 1.15d), J.A(0.36d, (-0.25d), 1d, 0.9d));
ROCK_44 = J.A(6971226d, 8219744d, 5787212d, 9073764d);
DK_46 = J.A(3353128d, 8022108d);
LT_47 = J.A(5524036d, 10127482d);
STACKS_50 = J.A(J.A((-1.55d), (-0.35d), 1.7d, 0.36d, 0.14d), J.A(1.5d, (-0.45d), 1.15d, 0.42d, (-0.2d)), J.A(0.75d, (-0.95d), 1.9d, 0.3d, (-0.06d)));
return default(Val);
}
public static Val Rig_24_ctor(Val self, Val kit_96) { _ = J.Set(self, N.g, ref S[0], (Val)new Three.Group());
_ = J.Set(self, N.p, ref S[1], (Val)J.O0());
_ = J.Set(self, N.mats, ref S[2], J.A(M_beasts.skin_7(J.O(L0, Three.DoubleSide)), M_beasts.skin_7(J.O(L1, 4d, Three.DoubleSide)), (Val)new Three.MeshBasicMaterial(J.O(L2, true))));
Val piv_97 = (Val)J.O0();
{ Arr t1 = J.It(kit_96); for (int it1 = 0; it1 < t1.n; it1++) { Val k_98 = t1.a[it1];
{ Val o_99 = default(Val);
o_99 = (Val)new Three.Group();
Val par_100 = (J.T(J.Get(k_98, N.parent, ref S[3])) ? J.GetK(J.Get(self, N.p, ref S[4]), J.Get(k_98, N.parent, ref S[5])) : J.Get(self, N.g, ref S[6]));
Val q_101 = (J.T(J.Get(k_98, N.parent, ref S[7])) ? J.GetK(piv_97, J.Get(k_98, N.parent, ref S[8])) : J.A(0d, 0d, 0d));
_ = J.M(J.Get(o_99, N.position, ref S[9]), N.set, ref S[10], (J.N(J.At(J.Get(k_98, N.pivot, ref S[11]), 0d)) - J.N(J.At(q_101, 0d))), (J.N(J.At(J.Get(k_98, N.pivot, ref S[12]), 1d)) - J.N(J.At(q_101, 1d))), (J.N(J.At(J.Get(k_98, N.pivot, ref S[13]), 2d)) - J.N(J.At(q_101, 2d))));
_ = J.Set(J.Get(o_99, N.userData, ref S[17]), N.y, ref S[18], J.Y(J.Get(o_99, N.position, ref S[15]), ref S[16]));
_ = J.M(par_100, N.add, ref S[19], o_99);
_ = J.SetK(J.Get(self, N.p, ref S[22]), J.Get(k_98, N.name, ref S[21]), o_99);
_ = J.SetK(piv_97, J.Get(k_98, N.name, ref S[23]), J.Get(k_98, N.pivot, ref S[24]));
_ = J.M(J.Get(k_98, N.geos, ref S[25]), N.forEach, ref S[26], J.F2((_2, geo_102, i_103) => { if (!J.T(geo_102)) { return default(Val);
}
Val m_104 = (Val)new Three.Mesh(geo_102, J.GetK(J.Get(self, N.mats, ref S[27]), i_103));
_ = J.Set(m_104, N.castShadow, ref S[28], (J.N(i_103) < 2d));
_ = J.Set(J.Get(m_104, N.userData, ref S[30]), N.crisp, ref S[31], true);
_ = J.M(o_99, N.add, ref S[32], m_104);
return default(Val);
}));
} } }
return default(Val);
}
public static Val Rig_24_tint(Val self, Val f_105, Val p3_1) { Val heat_106 = J.Def(p3_1) ? p3_1 : (Val)(0d);
Val e_107 = J.Get(J.At(J.Get(self, N.mats, ref S[33]), 0d), N.emissive, ref S[34]);
if ((J.Gn(f_105, N.hitT, ref S[36]) > 0.06d)) { _ = J.M(J.M(e_107, N.copy, ref S[37], WHITE_21), N.multiplyScalar, ref S[38], 0.75d);
} else { _ = J.M(J.M(e_107, N.copy, ref S[39], HOT_20), N.multiplyScalar, ref S[40], (J.N(heat_106) * 0.13d));
if ((J.Gn(f_105, N.soak, ref S[42]) > 0d)) { _ = J.M(e_107, N.lerp, ref S[43], ICE_22, 0.35d);
}
}
_ = J.M(J.Get(J.At(J.Get(self, N.mats, ref S[44]), 1d), N.emissive, ref S[45]), N.copy, ref S[46], e_107);
return default(Val);
}
public static Val C_9(Val h_52) => (Val)new Three.Color(h_52);
public static double R_11(double i_53) { double q_54 = (Lib.Sin(((i_53 * 127.1d) + 3.7d)) * 43758.5d);
return (q_54 - Math.Floor(q_54));
}
public static Val grad_12(Val a_55, Val b_56, double y0_57, Val y1_58, Val k_59) { Val A_60 = default(Val);
Val B_61 = default(Val);
Val o_62 = default(Val);
bool z_63 = default(bool);
A_60 = C_9(a_55);
B_61 = C_9(b_56);
o_62 = (Val)new Three.Color();
z_63 = J.Eq(k_59, (Val)("z"));
return J.F1((_7, v_64) => J.M(J.M(o_62, N.copy, ref S[47], A_60), N.lerp, ref S[48], B_61, Lib.Max(0d, Lib.Min(1d, (((z_63 ? J.Zn(v_64, ref S[49]) : J.Yn(v_64, ref S[50])) - y0_57) / (J.N(y1_58) - y0_57))))));
}
public static Val E_14(Val a_65, Val b_66, Val c_67, Val f_68, double n_69, double sq_70) => M_beasts.egg_8(J.N(a_65), J.N(b_66), J.N(c_67), f_68, Lib.Max(7d, Lib.Round((n_69 * D_13))), sq_70);
public static Val T_15(Val p_71, Val r_72, double sides_73, double steps_74, Val ring_75) => M_beasts.tube_10(p_71, r_72, Lib.Max(5d, Lib.Round((sides_73 * D_13))), Lib.Max(3d, Lib.Round(((J.T(out double t5, steps_74) ? t5 : (J.Len(p_71) * 5d)) * D_13))), ring_75);
public static Val L_16(Val p_76, Val f_77, double n_78) => M_beasts.lathe_11(p_76, f_77, Lib.Max(9d, Lib.Round((n_78 * D_13))));
public static Val O_17(double r_79, double t_80, double a_81, double b_82) => (Val)new Three.TorusGeometry(r_79, t_80, Lib.Max(4d, Lib.Round((a_81 * D_13))), Lib.Max(9d, Lib.Round((b_82 * D_13))));
public static Val at_18(Val p_83, Val r_84, double s_85) => J.M((Val)new Three.Matrix4(), N.compose, ref S[51], (Val)new Three.Vector3(J.At(p_83, 0d), J.At(p_83, 1d), J.At(p_83, 2d)), J.M((Val)new Three.Quaternion(), N.setFromEuler, ref S[52], (Val)new Three.Euler(J.At(r_84, 0d), J.At(r_84, 1d), J.At(r_84, 2d))), (Val)new Three.Vector3(s_85, s_85, s_85));
public static Val hand_19(Val s_86, Val p_87, double col_88, double r_89, double curl_90, Val p13_5) { Val rot_91 = J.Def(p13_5) ? p13_5 : J.A(0d, 0d, 0d);
Val g_92 = at_18(p_87, rot_91, r_89);
double c_93 = curl_90;
_ = J.M(s_86, N.put, ref S[53], E_14((Val)(0.1d), (Val)(0.07d), (Val)(0.13d), Val.Null, 14d, 2d), C_9((Val)(col_88)), g_92);
{ double i_94 = 0d;
for (; (i_94 < 4d); i_94++) { { double x_95 = ((-0.075d) + (i_94 * 0.05d));
_ = J.M(s_86, N.put, ref S[54], T_15(J.A(J.A(x_95, 0d, 0.09d), J.A((x_95 * 1.1d), (0.05d - (0.02d * c_93)), 0.22d), J.A((x_95 * 1.1d), (0.03d - (0.13d * c_93)), (0.3d - (0.05d * c_93))), J.A(x_95, (0d - (0.2d * c_93)), (0.34d - (0.18d * c_93)))), J.A(0.034d, 0.03d, 0.026d, 0.014d), 7d, 10d, default(Val)), C_9((Val)(col_88)), g_92);
} } }
_ = J.M(s_86, N.put, ref S[55], T_15(J.A(J.A((-0.09d), 0d, (-0.02d)), J.A((-0.15d), (-0.05d), 0.09d), J.A((-0.09d), (-0.12d), 0.15d)), J.A(0.036d, 0.03d, 0.016d), 7d, 8d, default(Val)), C_9((Val)(col_88)), g_92);
return default(Val);
}
public static Val rig_25(string key_108, double detail_109, Val defs_110) { Val kit_111 = J.GetK(kits_23, key_108);
if (!J.T(kit_111)) { _ = (D_13 = detail_109);
_ = (kit_111 = J.SetK(kits_23, key_108, J.M(defs_110, N.map, ref S[56], J.F1((_15, p15_0) => { Val name_112 = J.At(p15_0, 0d);
Val parent_113 = J.At(p15_0, 1d);
Val pivot_114 = J.At(p15_0, 2d);
Val layers_115 = J.At(p15_0, 3d);
Val fn_116 = J.At(p15_0, 4d);
Val a_117 = J.New((Val)M_beasts.Sculpt_13);
Val b_118 = J.New((Val)M_beasts.Sculpt_13);
Val c_119 = J.New((Val)M_beasts.Sculpt_13);
_ = J.C(fn_116, a_117, b_118, c_119);
Val cut_120(Val s_121, string l_122) { if (!J.T(J.M(layers_115, N.includes, ref S[57], l_122))) { return Val.Null;
}
Val q_123 = J.M(s_121, N.geo, ref S[58]);
_ = J.M(q_123, N.translate, ref S[59], (-J.N(J.At(pivot_114, 0d))), (-J.N(J.At(pivot_114, 1d))), (-J.N(J.At(pivot_114, 2d))));
return q_123;
}
return J.O(L3, name_112, parent_113, pivot_114, J.A(cut_120(a_117, "s"), cut_120(b_118, "m"), cut_120(c_119, "g")));
}))));
_ = (D_13 = 1d);
}
return J.New((Val)Rig_24, kit_111);
}
public static double pace_26(Val f_124, Val dt_125) { Val p_126 = J.Get(f_124, N.pos, ref S[60]);
Val q_127 = J.Get(f_124, N.was, ref S[61]);
if (!J.T(q_127)) { _ = J.Set(f_124, N.was, ref S[63], J.M(p_126, N.clone, ref S[62]));
_ = J.Set(f_124, N.gait, ref S[64], 0d);
_ = J.Set(f_124, N.stepT, ref S[65], (Lib.Random() * 6d));
return 0d;
}
double sp_128 = (Lib.Hypot((J.Xn(p_126, ref S[66]) - J.Xn(q_127, ref S[67])), (J.Zn(p_126, ref S[68]) - J.Zn(q_127, ref S[69]))) / Lib.Max(J.N(dt_125), 0.001d));
_ = J.M(q_127, N.copy, ref S[70], p_126);
_ = J.Set(f_124, N.gait, ref S[73], (J.Gn(f_124, N.gait, ref S[71]) + ((Lib.Min(14d, sp_128) - J.Gn(f_124, N.gait, ref S[72])) * Lib.Min(1d, (J.N(dt_125) * 12d)))));
_ = J.Set(f_124, N.stepT, ref S[76], (J.Gn(f_124, N.stepT, ref S[74]) + (J.Gn(f_124, N.gait, ref S[75]) * J.N(dt_125))));
return J.Gn(f_124, N.gait, ref S[77]);
}
public static Val ease_27(Val o_129, double x_130, double y_131, double z_132, double k_133) { _ = J.Set(J.Tmp(out Val t6, J.Get(o_129, N.rotation, ref S[78])), N.x, ref S[82], (J.Xn(t6, ref S[79]) + ((x_130 - J.Xn(J.Get(o_129, N.rotation, ref S[80]), ref S[81])) * k_133)));
_ = J.Set(J.Tmp(out Val t7, J.Get(o_129, N.rotation, ref S[83])), N.y, ref S[87], (J.Yn(t7, ref S[84]) + ((y_131 - J.Yn(J.Get(o_129, N.rotation, ref S[85]), ref S[86])) * k_133)));
_ = J.Set(J.Tmp(out Val t8, J.Get(o_129, N.rotation, ref S[88])), N.z, ref S[92], (J.Zn(t8, ref S[89]) + ((z_132 - J.Zn(J.Get(o_129, N.rotation, ref S[90]), ref S[91])) * k_133)));
return default(Val);
}
public static Val stars_28(Val f_134, double h_135, double r_136) { double a_137 = (J.N(J.Get(f_134, N.t, ref S[93])) * 5d);
Val p_138 = J.Get(f_134, N.pos, ref S[94]);
_ = M_fx.spawn_19(J.M(sv_29, N.set, ref S[95], (J.Xn(p_138, ref S[96]) + (Lib.Cos(a_137) * r_136)), (J.Yn(p_138, ref S[97]) + h_135), (J.Zn(p_138, ref S[98]) + (Lib.Sin(a_137) * r_136))), J.O(L4, 0d, 0.4d, 0d), J.O(L5, 16769146d, 0.5d, 0.4d));
return default(Val);
}
public static Val sootling_30() => rig_25("sootling", 0.46d, (Val)J.A0().Add(J.A("hips", Val.Null, J.A(0d, 0.62d, 0d), "s", J.F1((_21, s_139) => { _ = J.M(s_139, N.add, ref S[99], L_16(J.A(J.A(0.36d, 0.42d), J.A(0.31d, 0.58d), J.A(0.27d, 0.7d)), J.F3((_22, v_140, a_141, k_142) => { if ((J.N(k_142) < 0.1d)) { _ = J.Set(v_140, N.y, ref S[101], (J.Yn(v_140, ref S[100]) + (0.14d * Math.Abs(Lib.Sin((J.N(a_141) * 3.5d))))));
}
_ = J.Set(v_140, N.x, ref S[103], (J.Xn(v_140, ref S[102]) * (1d + (0.06d * Lib.Sin((J.N(a_141) * 9d))))));
return default(Val);
}), 44d), grad_12((Val)(8012326d), (Val)(11035194d), 0.4d, (Val)(0.7d), default(Val)));
_ = J.M(s_139, N.add, ref S[104], T_15(Lib.Array_from(J.O(L6, 13d), J.F2((_23, __143, i_144) => J.A((Lib.Sin(((J.N(i_144) / 12d) * TAU_10)) * 0.28d), 0.69d, (Lib.Cos(((J.N(i_144) / 12d) * TAU_10)) * 0.26d)))), J.M(Lib.Array(13d), N.fill, ref S[105], 0.03d), 7d, 36d, default(Val)), 12623984d);
return default(Val);
}))).AddAll(J.M(J.A((-1d), 1d), N.map, ref S[106], J.F1((_24, e_145) => J.A(((J.N(e_145) < 0d) ? "legL" : "legR"), "hips", J.A((J.N(e_145) * 0.15d), 0.6d, 0d), "s", J.F1((_25, s_146) => { Val b_147 = grad_12((Val)(1841180d), (Val)(4866632d), 0.3d, (Val)(1.5d), default(Val));
_ = J.M(s_146, N.add, ref S[107], T_15(J.A(J.A((J.N(e_145) * 0.14d), 0.62d, 0d), J.A((J.N(e_145) * 0.3d), 0.45d, 0.1d), J.A((J.N(e_145) * 0.25d), 0.24d, (-0.05d)), J.A((J.N(e_145) * 0.27d), 0.07d, 0.02d)), J.A(0.1d, 0.085d, 0.06d, 0.065d), 10d, 20d, default(Val)), b_147);
{ double i_148 = (-1d);
for (; (i_148 < 2d); i_148++) { { _ = J.M(s_146, N.add, ref S[108], T_15(J.A(J.A((J.N(e_145) * 0.27d), 0.07d, 0d), J.A(((J.N(e_145) * 0.27d) + (i_148 * 0.07d)), 0.07d, 0.15d), J.A(((J.N(e_145) * 0.27d) + (i_148 * 0.1d)), 0.02d, 0.26d)), J.A(0.05d, 0.045d, 0.01d), 7d, 8d, default(Val)), 1841180d);
} } }
return default(Val);
}))))).Add(J.A("body", "hips", J.A(0d, 0.7d, 0d), "s", J.F1((_26, s_149) => { _ = J.M(s_149, N.add, ref S[109], E_14((Val)(0.27d), (Val)(0.3d), (Val)(0.24d), J.F2((_27, v_150, u_151) => { if (((J.Yn(u_151, ref S[111]) < 0d) && (J.Zn(u_151, ref S[113]) > 0d))) { _ = J.Set(v_150, N.z, ref S[115], (J.Zn(v_150, ref S[114]) + 0.07d));
}
return default(Val);
}), 28d, 2d), grad_12((Val)(1841180d), (Val)(4866632d), (-0.3d), (Val)(0.4d), default(Val)), J.A(0d, 0.82d, 0d));
{ double i_152_o = 0d;
for (; (i_152_o < 3d); i_152_o++) { double i_152 = i_152_o;
{ _ = J.M(s_149, N.pair, ref S[116], J.F1((_28, e_153) => J.M(s_149, N.add, ref S[117], T_15(J.A(J.A(0d, (0.98d - (i_152 * 0.07d)), (0.23d + (i_152 * 0.03d))), J.A((J.N(e_153) * 0.13d), (0.95d - (i_152 * 0.07d)), (0.205d + (i_152 * 0.03d))), J.A((J.N(e_153) * 0.21d), (1d - (i_152 * 0.07d)), 0.09d)), J.A(0.012d, 0.018d, 0.006d), 6d, 10d, default(Val)), 12102820d)));
} } }
_ = J.M(s_149, N.add, ref S[118], L_16(J.A(J.A(0.42d, 0.88d), J.A(0.36d, 1.04d), J.A(0.2d, 1.16d)), J.F3((_29, v_154, a_155, k_156) => { if ((J.N(k_156) < 0.1d)) { _ = J.Set(v_154, N.y, ref S[120], (J.Yn(v_154, ref S[119]) + (0.12d * Math.Abs(Lib.Sin((J.N(a_155) * 4d))))));
}
_ = J.Set(v_154, N.z, ref S[122], (J.Zn(v_154, ref S[121]) - 0.03d));
return default(Val);
}), 44d), grad_12((Val)(9057316d), (Val)(12603444d), 0.9d, (Val)(1.15d), default(Val)));
return default(Val);
}))).Add(J.A("head", "body", J.A(0d, 1.14d, 0.05d), "sg", J.F3((_30, s_157, m_158, g_159) => { _ = J.M(s_157, N.add, ref S[123], E_14((Val)(0.36d), (Val)(0.28d), (Val)(0.3d), J.F2((_31, v_160, u_161) => { if ((J.Yn(u_161, ref S[125]) < 0d)) { _ = J.Set(v_160, N.x, ref S[127], (J.Xn(v_160, ref S[126]) * 1.06d));
}
if ((((J.Zn(u_161, ref S[129]) > 0.4d) && (J.Yn(u_161, ref S[131]) > 0d)) && (J.Yn(u_161, ref S[133]) < 0.5d))) { _ = J.Set(v_160, N.z, ref S[135], (J.Zn(v_160, ref S[134]) - 0.03d));
}
return default(Val);
}), 36d, 2d), grad_12((Val)(2367012d), (Val)(5918808d), (-0.25d), (Val)(0.28d), default(Val)), J.A(0d, 1.36d, 0.1d));
_ = J.M(s_157, N.pair, ref S[136], J.F1((_32, e_162) => { _ = J.M(s_157, N.add, ref S[137], M_beasts.blade_12((Val)(0.6d), 0.3d, 0.2d, 0.9d), 3813944d, J.A((J.N(e_162) * 0.28d), 1.42d, 0.02d), J.A(0.15d, ((-J.N(e_162)) * 0.5d), ((-J.N(e_162)) * 1.15d)));
_ = J.M(s_157, N.add, ref S[138], M_beasts.blade_12((Val)(0.44d), 0.17d, 0.2d, 0.9d), 10113602d, J.A((J.N(e_162) * 0.3d), 1.425d, 0.05d), J.A(0.15d, ((-J.N(e_162)) * 0.5d), ((-J.N(e_162)) * 1.15d)));
_ = J.M(s_157, N.add, ref S[139], T_15(J.A(J.A((J.N(e_162) * 0.03d), 1.49d, 0.39d), J.A((J.N(e_162) * 0.15d), 1.55d, 0.385d), J.A((J.N(e_162) * 0.3d), 1.5d, 0.27d)), J.A(0.02d, 0.05d, 0.015d), 8d, 12d, default(Val)), 1183506d);
_ = J.M(s_157, N.add, ref S[140], E_14((Val)(0.1d), (Val)(0.075d), (Val)(0.05d), Val.Null, 16d, 2d), 12102820d, J.A((J.N(e_162) * 0.15d), 1.42d, 0.355d), J.A(0d, (J.N(e_162) * 0.35d), (J.N(e_162) * 0.15d)));
_ = J.M(g_159, N.add, ref S[141], E_14((Val)(0.042d), (Val)(0.042d), (Val)(0.025d), Val.Null, 14d, 2d), 16760896d, J.A((J.N(e_162) * 0.145d), 1.42d, 0.4d));
return default(Val);
}));
_ = J.M(s_157, N.add, ref S[142], E_14((Val)(0.035d), (Val)(0.07d), (Val)(0.07d), Val.Null, 12d, 2d), 3813944d, J.A(0d, 1.37d, 0.41d));
_ = J.M(s_157, N.add, ref S[143], E_14((Val)(0.25d), (Val)(0.07d), (Val)(0.06d), J.F2((_33, v_163, u_164) => { _ = J.Set(v_163, N.y, ref S[147], (J.Yn(v_163, ref S[144]) + ((Math.Abs(J.Xn(u_164, ref S[145])) * Math.Abs(J.Xn(u_164, ref S[146]))) * 0.1d)));
return default(Val);
}), 24d, 2d), 3804684d, J.A(0d, 1.225d, 0.335d));
{ double i_165 = 0d;
for (; (i_165 < 9d); i_165++) { { double u_166 = ((i_165 - 4d) / 4d);
{ Arr t9 = (kept241 ??= J.It(J.A((-1d), 1d))); for (int it9 = 0; it9 < t9.n; it9++) { Val d_167 = t9.a[it9];
{ _ = J.M(s_157, N.add, ref S[148], (Val)new Three.ConeGeometry(0.024d, 0.07d, 4d), 15260864d, J.A((u_166 * 0.21d), ((1.225d + ((u_166 * u_166) * 0.08d)) - (J.N(d_167) * 0.035d)), (0.395d - ((u_166 * u_166) * 0.08d))), J.A(((J.N(d_167) > 0d) ? 0d : Math.PI), 0d, 0d));
} } }
} } }
{ double i_168 = 0d;
for (; (i_168 < 7d); i_168++) { { _ = J.M(s_157, N.add, ref S[149], M_beasts.blade_12((Val)((0.26d + (0.12d * R_11(i_168)))), 0.07d, (-0.3d), 0.9d), 2761768d, J.A(((i_168 - 3d) * 0.05d), 1.6d, (0.05d - (0.05d * Math.Abs((i_168 - 3d))))), J.A((-0.5d), 0d, ((-(i_168 - 3d)) * 0.22d)));
} } }
return default(Val);
}))).Add(J.A("arms", "body", J.A(0d, 1.02d, 0.05d), "s", J.F1((_34, s_169) => { Val b_170 = grad_12((Val)(1841180d), (Val)(4866632d), 0.3d, (Val)(1.5d), default(Val));
_ = J.M(s_169, N.add, ref S[150], T_15(J.A(J.A((-0.24d), 1.02d, 0d), J.A((-0.55d), 0.85d, 0.02d), J.A((-0.5d), 0.95d, 0.35d)), J.A(0.075d, 0.055d, 0.045d), 9d, 18d, default(Val)), b_170);
_ = J.M(s_169, N.add, ref S[151], T_15(J.A(J.A(0.24d, 1.02d, 0d), J.A(0.58d, 1.05d, (-0.05d)), J.A(0.62d, 1.35d, 0.15d)), J.A(0.075d, 0.055d, 0.045d), 9d, 18d, default(Val)), b_170);
_ = hand_19(s_169, J.A((-0.47d), 0.97d, 0.42d), 1841180d, 0.8d, 1d, J.A(0d, 0.4d, 0.6d));
_ = hand_19(s_169, J.A(0.6d, 1.4d, 0.24d), 1841180d, 0.8d, 1d, J.A(0d, (-0.4d), 0.6d));
return default(Val);
}))).Add(J.A("match", "arms", J.A(0.1d, 1.2d, 0.46d), "s", J.F1((_35, s_171) => { _ = J.M(s_171, N.add, ref S[152], T_15(J.A(J.A((-1.1d), 0.72d, 0.5d), J.A(0.1d, 1.2d, 0.46d), J.A(1.25d, 1.68d, 0.42d)), J.A(0.05d, 0.05d, 0.05d), 8d, 10d, default(Val)), 14729356d);
_ = J.M(s_171, N.add, ref S[153], E_14((Val)(0.13d), (Val)(0.13d), (Val)(0.19d), Val.Null, 18d, 2d), 9053208d, J.A(1.33d, 1.72d, 0.42d), J.A(0d, (Math.PI / 2d), 0d));
_ = J.M(s_171, N.add, ref S[154], T_15(J.A(J.A(1d, 1.58d, 0.43d), J.A(1.25d, 1.68d, 0.42d)), J.A(0.055d, 0.057d), 8d, 4d, default(Val)), 1840660d);
return default(Val);
}))));
public static Val poseSootling_31(Val f_172, Val dt_173) { Val q_174 = J.Get(J.Get(f_172, N.rig, ref S[155]), N.p, ref S[156]);
Val m_175 = J.Get(f_172, N.mode, ref S[157]);
Val o_176 = J.Get(f_172, N.obj, ref S[158]);
double sp_177 = pace_26(f_172, dt_173);
Val up_178 = (J.T(out Val t10, J.Get(f_172, N.air, ref S[159])) ? t10 : (Val)((J.Gn(f_172, N.stun, ref S[161]) > 0d)));
double w_179 = (J.Gn(f_172, N.stepT, ref S[162]) * 2.6d);
double run_180 = Lib.Min(1d, (sp_177 / 5d));
double k_181 = Lib.Min(1d, (J.N(dt_173) * 16d));
_ = J.Set(f_172, N.hopT, ref S[164], Lib.Max(0d, ((J.T(out double t11, J.Gn(f_172, N.hopT, ref S[163])) ? t11 : 0d) - J.N(dt_173))));
double heat_182 = (J.Eq(m_175, (Val)("tell")) ? (1d - (Lib.Max(0d, J.N(J.Get(f_172, N.mt, ref S[165]))) / J.Gn(f_172, N.tellT, ref S[166]))) : ((J.Eq(m_175, (Val)("lunge")) || J.Eq(m_175, (Val)("whack"))) ? 1d : 0d));
double y_183 = 0d;
double lean_184 = (run_180 * 0.22d);
double shake_185 = 0d;
double swing_186 = (J.T(up_178) ? (Lib.Sin((J.N(J.Get(f_172, N.t, ref S[167])) * 22d)) * 0.9d) : ((Lib.Sin(w_179) * 0.85d) * run_180));
_ = ease_27(J.Get(q_174, N.legL, ref S[168]), swing_186, 0d, 0d, (J.T(up_178) ? 1d : (k_181 * 1.5d)));
_ = ease_27(J.Get(q_174, N.legR, ref S[169]), (-swing_186), 0d, 0d, (J.T(up_178) ? 1d : (k_181 * 1.5d)));
if (J.Eq(m_175, (Val)("tell"))) { _ = (shake_185 = (0.04d * heat_182));
if (J.T(J.Get(f_172, N.whack, ref S[170]))) { _ = ease_27(J.Get(q_174, N.arms, ref S[171]), (-1.9d), (-0.7d), 0d, k_181);
_ = (lean_184 = (-0.25d));
} else { _ = ease_27(J.Get(q_174, N.arms, ref S[172]), 0.15d, (-2.1d), 0.25d, k_181);
_ = (lean_184 = 0.3d);
_ = (y_183 = (-0.14d));
}
} else if (J.Eq(m_175, (Val)("lunge"))) { _ = ease_27(J.Get(q_174, N.arms, ref S[173]), 0.35d, (-1.45d), 0d, 0.7d);
_ = (lean_184 = 0.55d);
_ = ease_27(J.Get(q_174, N.legL, ref S[174]), (-0.9d), 0d, 0d, 0.5d);
_ = ease_27(J.Get(q_174, N.legR, ref S[175]), 1.1d, 0d, 0d, 0.5d);
_ = (y_183 = (Lib.Sin((Lib.Max(0d, Lib.Min(1d, (1d - (J.N(J.Get(f_172, N.mt, ref S[176])) / 0.5d)))) * Math.PI)) * 0.5d));
} else if (J.Eq(m_175, (Val)("whack"))) { _ = ease_27(J.Get(q_174, N.arms, ref S[177]), 1.35d, (-1.3d), 0d, 0.6d);
_ = (lean_184 = 0.5d);
} else if (J.Eq(m_175, (Val)("down"))) { _ = ease_27(J.Get(q_174, N.arms, ref S[178]), 0.7d, 0d, 0.2d, k_181);
_ = (lean_184 = 0.1d);
if ((Lib.Random() < (J.N(dt_173) * 11d))) { _ = stars_28(f_172, 1.9d, 0.6d);
}
} else if (J.Eq(m_175, (Val)("rest"))) { _ = ease_27(J.Get(q_174, N.arms, ref S[179]), 0.5d, (-0.9d), 0d, (k_181 * 0.5d));
_ = (lean_184 = (0.35d + (Lib.Sin((J.N(J.Get(f_172, N.t, ref S[180])) * 9d)) * 0.05d)));
} else { _ = ease_27(J.Get(q_174, N.arms, ref S[181]), (0.1d + ((Lib.Sin(w_179) * 0.12d) * run_180)), (J.Eq(J.Get(f_172, N.mode, ref S[182]), (Val)("roam")) ? 0d : (-0.7d)), (Lib.Sin((J.N(J.Get(f_172, N.t, ref S[183])) * 2.3d)) * 0.06d), (k_181 * 0.6d));
_ = (y_183 = ((Math.Abs(Lib.Sin(w_179)) * 0.12d) * run_180));
}




if ((J.Gn(f_172, N.hopT, ref S[185]) > 0d)) { _ = (y_183 += (Lib.Sin(((J.Gn(f_172, N.hopT, ref S[186]) / 0.35d) * Math.PI)) * 0.7d));
}
double dz_187 = (J.Eq(m_175, (Val)("down")) ? (Lib.Sin((J.N(J.Get(f_172, N.t, ref S[187])) * 5.5d)) * 0.28d) : 0d);
_ = J.Set(J.Tmp(out Val t12, J.Get(J.Get(q_174, N.body, ref S[188]), N.rotation, ref S[189])), N.x, ref S[194], (J.Xn(t12, ref S[190]) + ((lean_184 - J.Xn(J.Get(J.Get(q_174, N.body, ref S[191]), N.rotation, ref S[192]), ref S[193])) * k_181)));
_ = J.Set(J.Tmp(out Val t13, J.Get(J.Get(q_174, N.body, ref S[195]), N.rotation, ref S[196])), N.z, ref S[201], (J.Zn(t13, ref S[197]) + ((dz_187 - J.Zn(J.Get(J.Get(q_174, N.body, ref S[198]), N.rotation, ref S[199]), ref S[200])) * k_181)));
_ = J.Set(J.Get(J.Get(q_174, N.head, ref S[207]), N.rotation, ref S[208]), N.x, ref S[209], ((-J.Xn(J.Get(J.Get(q_174, N.body, ref S[204]), N.rotation, ref S[205]), ref S[206])) * 0.7d));
_ = J.Set(J.Get(J.Get(q_174, N.head, ref S[214]), N.rotation, ref S[215]), N.z, ref S[216], (J.Eq(m_175, (Val)("down")) ? (Lib.Sin(((J.N(J.Get(f_172, N.t, ref S[212])) * 5.5d) + 1d)) * 0.3d) : (J.Eq(m_175, (Val)("roam")) ? (Lib.Sin((J.N(J.Get(f_172, N.t, ref S[213])) * 0.9d)) * 0.16d) : 0d)));
_ = J.Set(J.Get(J.Get(q_174, N.head, ref S[220]), N.rotation, ref S[221]), N.y, ref S[222], (J.Eq(m_175, (Val)("roam")) ? (Lib.Sin((J.N(J.Get(f_172, N.t, ref S[219])) * 0.7d)) * 0.6d) : 0d));
if ((J.Gn(f_172, N.hitT, ref S[224]) > 0d)) { _ = J.Set(J.Get(J.Get(q_174, N.body, ref S[227]), N.rotation, ref S[228]), N.x, ref S[229], (-0.35d));
_ = J.Set(J.Get(J.Get(q_174, N.head, ref S[232]), N.rotation, ref S[233]), N.x, ref S[234], (-0.3d));
}
_ = J.Set(J.Get(J.Get(q_174, N.hips, ref S[241]), N.position, ref S[242]), N.y, ref S[243], (J.Yn(J.Get(J.Get(q_174, N.hips, ref S[237]), N.userData, ref S[238]), ref S[239]) + ((J.Eq(m_175, (Val)("tell")) && !J.T(J.Get(f_172, N.whack, ref S[240]))) ? (-0.1d) : 0d)));
_ = J.M(J.Get(o_176, N.position, ref S[244]), N.set, ref S[245], (J.Xn(J.Get(f_172, N.pos, ref S[246]), ref S[247]) + ((Lib.Random() - 0.5d) * shake_185)), (J.Yn(J.Get(f_172, N.pos, ref S[248]), ref S[249]) + y_183), (J.Zn(J.Get(f_172, N.pos, ref S[250]), ref S[251]) + ((Lib.Random() - 0.5d) * shake_185)));
_ = J.M(J.Get(f_172, N.rig, ref S[252]), N.tint, ref S[253], f_172, heat_182);
return default(Val);
}
public static Val SH_32() => grad_12((Val)(5906480d), (Val)(13128254d), 0d, (Val)(1.2d), default(Val));
public static Val claw_33(Val s_188, double e_189, double k_190, Val p_191, double up_192) { Val m_194 = default(Val);
Val sh_193 = SH_32();
m_194 = at_18(p_191, J.A(up_192, ((-e_189) * 0.5d), 0d), k_190);
Val mv_195(double x_196, double y_197, double z_198) => J.M(J.M(m_194, N.clone, ref S[254]), N.multiply, ref S[255], J.M((Val)new Three.Matrix4(), N.makeTranslation, ref S[256], x_196, y_197, z_198));
_ = J.M(s_188, N.add, ref S[257], T_15(J.A(J.A((e_189 * 0.42d), 0.6d, 0.45d), J.A((e_189 * 0.95d), 0.7d, 0.6d), p_191), J.A(0.14d, 0.13d, (0.16d * k_190)), 12d, 20d, default(Val)), sh_193);
_ = J.M(s_188, N.put, ref S[258], E_14((Val)(0.27d), (Val)(0.22d), (Val)(0.34d), Val.Null, 24d, 2d), sh_193, mv_195(0d, 0d, 0.22d));
_ = J.M(s_188, N.put, ref S[259], T_15(J.A(J.A((0.1d * e_189), 0.05d, 0.4d), J.A((0.2d * e_189), 0.08d, 0.7d), J.A((0.02d * e_189), 0.05d, 0.98d)), J.A(0.15d, 0.12d, 0.02d), 12d, 16d, default(Val)), sh_193, m_194);
_ = J.M(s_188, N.put, ref S[260], T_15(J.A(J.A(((-0.14d) * e_189), 0d, 0.36d), J.A(((-0.24d) * e_189), 0d, 0.6d), J.A(((-0.08d) * e_189), 0d, 0.86d)), J.A(0.11d, 0.09d, 0.015d), 12d, 16d, default(Val)), C_9((Val)(15239770d)), m_194);
{ double i_199 = 0d;
for (; (i_199 < 4d); i_199++) { { _ = J.M(s_188, N.put, ref S[261], E_14((Val)(0.03d), (Val)(0.035d), (Val)(0.035d), Val.Null, 8d, 2d), C_9((Val)(15785152d)), mv_195(((0.07d - (i_199 * 0.012d)) * e_189), 0.05d, (0.52d + (i_199 * 0.1d))));
} } }
return default(Val);
}
public static Val potCrab_34() => rig_25("pot", 0.52d, (Val)J.A0().Add(J.A("body", Val.Null, J.A(0d, 0.5d, 0.1d), "sg", J.F3((_41, s_200, m_201, g_202) => { Val sh_203 = default(Val);
sh_203 = SH_32();
_ = J.M(s_200, N.add, ref S[262], E_14((Val)(0.55d), (Val)(0.38d), (Val)(0.5d), Val.Null, 28d, 2d), sh_203, J.A(0d, 0.55d, 0.25d));
_ = J.M(s_200, N.add, ref S[263], T_15(J.A(J.A(0d, 0.55d, (-0.1d)), J.A(0.05d, 0.75d, (-0.5d)), J.A(0.2d, 1d, (-0.7d)), J.A(0.35d, 1.1d, (-0.5d))), J.A(0.42d, 0.36d, 0.24d, 0.05d), 14d, 22d, J.F1((_42, t_204) => (Val)((1d + (0.07d * Lib.Sin((J.N(t_204) * 40d))))))), 15771792d);
{ double i_205 = 0d;
for (; (i_205 < 4d); i_205++) { { _ = J.M(s_200, N.add, ref S[264], T_15(J.A(J.A((-0.34d), (0.5d + (i_205 * 0.07d)), (0.62d - (i_205 * 0.02d))), J.A(0d, (0.46d + (i_205 * 0.07d)), (0.77d - (i_205 * 0.02d))), J.A(0.34d, (0.5d + (i_205 * 0.07d)), (0.62d - (i_205 * 0.02d)))), J.A(0.03d, 0.045d, 0.03d), 7d, 12d, default(Val)), 3806752d);
} } }
_ = J.M(s_200, N.pair, ref S[265], J.F1((_43, e_206) => { { double i_207 = 0d;
for (; (i_207 < 3d); i_207++) { { _ = J.M(s_200, N.add, ref S[266], T_15(J.A(J.A((J.N(e_206) * (0.06d + (i_207 * 0.07d))), 0.45d, 0.72d), J.A((J.N(e_206) * (0.1d + (i_207 * 0.08d))), 0.28d, 0.86d), J.A((J.N(e_206) * (0.05d + (i_207 * 0.06d))), 0.2d, 0.8d)), J.A(0.04d, 0.03d, 0.01d), 7d, 10d, default(Val)), 14719592d);
} } }
_ = J.M(s_200, N.add, ref S[267], T_15(J.A(J.A((J.N(e_206) * 0.16d), 0.75d, 0.6d), J.A((J.N(e_206) * 0.22d), 1d, 0.82d), J.A((J.N(e_206) * 0.24d), 1.12d, 0.9d)), J.A(0.055d, 0.045d, 0.06d), 10d, 10d, default(Val)), sh_203);
_ = J.M(s_200, N.add, ref S[268], E_14((Val)(0.12d), (Val)(0.12d), (Val)(0.12d), Val.Null, 18d, 2d), 1707024d, J.A((J.N(e_206) * 0.24d), 1.18d, 0.92d));
_ = J.M(s_200, N.add, ref S[269], E_14((Val)(0.14d), (Val)(0.09d), (Val)(0.14d), J.F2((_44, v_208, u_209) => { if ((J.Yn(u_209, ref S[271]) < 0d)) { _ = J.Set(v_208, N.y, ref S[273], (J.Yn(v_208, ref S[272]) * 0.2d));
}
return default(Val);
}), 18d, 2d), sh_203, J.A((J.N(e_206) * 0.24d), 1.23d, 0.91d), J.A(0.25d, 0d, (J.N(e_206) * 0.35d)));
_ = J.M(g_202, N.add, ref S[274], E_14((Val)(0.05d), (Val)(0.05d), (Val)(0.03d), Val.Null, 14d, 2d), 16765024d, J.A((J.N(e_206) * 0.24d), 1.17d, 1.02d));
return default(Val);
}));
return default(Val);
}))).AddAll(J.M(J.A(0d, 1d), N.map, ref S[275], J.F1((_45, n_210) => J.A((J.T(n_210) ? "legsB" : "legsA"), Val.Null, J.A(0d, 0.55d, 0d), "s", J.F1((_46, s_211) => { { Arr t20 = (kept242 ??= J.It(J.A((-1d), 1d))); for (int it20 = 0; it20 < t20.n; it20++) { Val e_212 = t20.a[it20];
{ { double i_213 = 0d;
for (; (i_213 < 3d); i_213++) { { if (J.Eq((Val)(((i_213 + ((J.N(e_212) > 0d) ? 1d : 0d)) % 2d)), n_210)) { double a_214 = (J.N(e_212) * (1d + (i_213 * 0.5d)));
double x_215 = Lib.Sin(a_214);
double z_216 = (Lib.Cos(a_214) * 0.9d);
_ = J.M(s_211, N.add, ref S[276], T_15(J.A(J.A((x_215 * 0.4d), 0.5d, (z_216 * 0.4d)), J.A((x_215 * 0.95d), (0.85d - (i_213 * 0.06d)), (z_216 * 0.95d)), J.A((x_215 * 1.2d), 0.4d, (z_216 * 1.2d)), J.A((x_215 * 1.35d), 0.02d, (z_216 * 1.38d))), J.A(0.11d, 0.1d, 0.07d, 0.015d), 10d, 22d, default(Val)), SH_32());
}
} } }
} } }
return default(Val);
}))))).Add(J.A("clawR", "body", J.A(0.42d, 0.6d, 0.45d), "s", J.F1((_47, s_217) => claw_33(s_217, 1d, 1.35d, J.A(1.05d, 0.98d, 1d), (-0.35d))))).Add(J.A("clawL", "body", J.A((-0.42d), 0.6d, 0.45d), "s", J.F1((_48, s_218) => claw_33(s_218, (-1d), 0.95d, J.A((-0.95d), 0.6d, 1.1d), 0.05d)))).Add(J.A("pot", "body", J.A(0d, 0.92d, (-0.32d)), "m", J.F2((_49, s_219, i0_220) => { Val m_221 = default(Val);
m_221 = at_18(J.A(0d, 0.92d, (-0.32d)), J.A((-0.32d), 0d, 0.08d), 1d);
Val mv_222(double x_223, double y_224, double z_225) => J.M(J.M(m_221, N.clone, ref S[277]), N.multiply, ref S[278], J.M((Val)new Three.Matrix4(), N.makeTranslation, ref S[279], x_223, y_224, z_225));
_ = J.M(i0_220, N.put, ref S[280], L_16(J.A(J.A(0.1d, (-0.62d)), J.A(0.5d, (-0.55d)), J.A(0.78d, (-0.25d)), J.A(0.86d, 0.08d), J.A(0.78d, 0.4d), J.A(0.64d, 0.58d), J.A(0.72d, 0.66d), J.A(0.76d, 0.72d), J.A(0.68d, 0.76d), J.A(0.6d, 0.7d)), Val.Null, 50d), grad_12((Val)(2500654d), (Val)(6711924d), (-0.6d), (Val)(0.7d), default(Val)), m_221);
_ = J.M(i0_220, N.put, ref S[281], L_16(J.A(J.A(0.865d, 0d), J.A(0.9d, 0.05d), J.A(0.865d, 0.1d)), Val.Null, 50d), C_9((Val)(9065520d)), m_221);
{ double i_226 = 0d;
for (; (i_226 < 12d); i_226++) { { _ = J.M(i0_220, N.put, ref S[282], E_14((Val)(0.035d), (Val)(0.035d), (Val)(0.035d), Val.Null, 8d, 2d), C_9((Val)(12088894d)), mv_222((Lib.Sin(((i_226 / 12d) * TAU_10)) * 0.9d), 0.05d, (Lib.Cos(((i_226 / 12d) * TAU_10)) * 0.9d)));
} } }
{ Arr t21 = (kept243 ??= J.It(J.A((-1d), 1d))); for (int it21 = 0; it21 < t21.n; it21++) { Val e_227 = t21.a[it21];
{ _ = J.M(i0_220, N.put, ref S[283], O_17(0.16d, 0.035d, 8d, 20d), C_9((Val)(9065520d)), mv_222((J.N(e_227) * 0.94d), 0.28d, 0d));
} } }
_ = J.M(i0_220, N.add, ref S[284], L_16(J.A(J.A(0.74d, 0d), J.A(0.72d, 0.05d), J.A(0.4d, 0.17d), J.A(0.1d, 0.2d), J.A(0.07d, 0.3d), J.A(0.12d, 0.36d), J.A(0d, 0.4d)), Val.Null, 40d), grad_12((Val)(4342858d), (Val)(8817300d), 0d, (Val)(0.3d), default(Val)), J.A(0.12d, 1.66d, (-0.6d)), J.A((-0.2d), 0d, (-0.3d)));
_ = J.M(i0_220, N.put, ref S[285], T_15(J.A(J.A(0.2d, 0.62d, 0.6d), J.A(0.3d, 0.35d, 0.79d), J.A(0.16d, 0.2d, 0.85d), J.A(0.28d, 0d, 0.84d)), J.A(0.02d, 0.022d, 0.018d, 0.004d), 5d, 16d, default(Val)), C_9((Val)(526346d)), m_221);
return default(Val);
}))));
public static Val posePot_35(Val f_228, Val dt_229) { Val q_230 = J.Get(J.Get(f_228, N.rig, ref S[286]), N.p, ref S[287]);
Val m_231 = J.Get(f_228, N.mode, ref S[288]);
double sp_232 = pace_26(f_228, dt_229);
double w_233 = (J.Gn(f_228, N.stepT, ref S[289]) * 3.2d);
double run_234 = Lib.Min(1d, (sp_232 / 3d));
double k_235 = Lib.Min(1d, (J.N(dt_229) * 14d));
Val up_236 = (J.T(out Val t22, J.Get(f_228, N.air, ref S[290])) ? t22 : (Val)((J.Gn(f_228, N.stun, ref S[292]) > 0d)));
double heat_237 = (J.Eq(m_231, (Val)("tell")) ? (1d - (Lib.Max(0d, J.N(J.Get(f_228, N.mt, ref S[293]))) / J.Gn(f_228, N.tellT, ref S[294]))) : (J.Eq(m_231, (Val)("lunge")) ? 1d : 0d));
double a_238 = (J.T(up_236) ? (Lib.Sin((J.N(J.Get(f_228, N.t, ref S[295])) * 20d)) * 0.3d) : ((Lib.Sin(w_233) * 0.2d) * run_234));
_ = J.M(J.Get(J.Get(q_230, N.legsA, ref S[296]), N.rotation, ref S[297]), N.set, ref S[298], a_238, (a_238 * 0.8d), 0d);
_ = J.M(J.Get(J.Get(q_230, N.legsB, ref S[299]), N.rotation, ref S[300]), N.set, ref S[301], (-a_238), ((-a_238) * 0.8d), 0d);
_ = J.Set(J.Get(J.Get(q_230, N.legsA, ref S[307]), N.position, ref S[308]), N.y, ref S[309], (J.Yn(J.Get(J.Get(q_230, N.legsA, ref S[304]), N.userData, ref S[305]), ref S[306]) + ((Lib.Max(0d, Lib.Cos(w_233)) * 0.1d) * run_234)));
_ = J.Set(J.Get(J.Get(q_230, N.legsB, ref S[315]), N.position, ref S[316]), N.y, ref S[317], (J.Yn(J.Get(J.Get(q_230, N.legsB, ref S[312]), N.userData, ref S[313]), ref S[314]) + ((Lib.Max(0d, (-Lib.Cos(w_233))) * 0.1d) * run_234)));
_ = J.Set(f_228, N.jolt, ref S[319], Lib.Max(0d, ((J.T(out double t25, J.Gn(f_228, N.jolt, ref S[318])) ? t25 : 0d) - J.N(dt_229))));
double by_239 = 0d;
double bx_240 = 0d;
if (J.Eq(m_231, (Val)("tell"))) { _ = ease_27(J.Get(q_230, N.clawR, ref S[320]), (-1.1d), 0.25d, 0d, k_235);
_ = ease_27(J.Get(q_230, N.clawL, ref S[321]), (-0.9d), (-0.25d), 0d, k_235);
_ = (bx_240 = (-0.28d));
_ = (by_239 = (-0.12d));
} else if (J.Eq(m_231, (Val)("lunge"))) { _ = ease_27(J.Get(q_230, N.clawR, ref S[322]), 0.35d, (-0.55d), 0d, 0.5d);
_ = ease_27(J.Get(q_230, N.clawL, ref S[323]), 0.1d, 0.55d, 0d, 0.5d);
_ = (bx_240 = 0.15d);
} else if (J.Eq(m_231, (Val)("down"))) { _ = ease_27(J.Get(q_230, N.clawR, ref S[324]), 0.5d, 0.5d, 0d, k_235);
_ = ease_27(J.Get(q_230, N.clawL, ref S[325]), 0.5d, (-0.5d), 0d, k_235);
_ = (by_239 = (-0.25d));
if ((Lib.Random() < (J.N(dt_229) * 11d))) { _ = stars_28(f_228, 2d, 0.8d);
}
} else { _ = ease_27(J.Get(q_230, N.clawR, ref S[326]), (Lib.Sin((J.N(J.Get(f_228, N.t, ref S[327])) * 2.1d)) * 0.12d), 0d, 0d, k_235);
_ = ease_27(J.Get(q_230, N.clawL, ref S[328]), (Lib.Sin(((J.N(J.Get(f_228, N.t, ref S[329])) * 1.7d) + 1d)) * 0.12d), 0d, 0d, k_235);
_ = (by_239 = (Lib.Sin((J.N(J.Get(f_228, N.t, ref S[330])) * 3d)) * 0.03d));
}


_ = J.Set(J.Tmp(out Val t26, J.Get(J.Get(q_230, N.body, ref S[331]), N.position, ref S[332])), N.y, ref S[340], (J.Yn(t26, ref S[333]) + (((J.Yn(J.Get(J.Get(q_230, N.body, ref S[334]), N.userData, ref S[335]), ref S[336]) + by_239) - J.Yn(J.Get(J.Get(q_230, N.body, ref S[337]), N.position, ref S[338]), ref S[339])) * k_235)));
_ = J.Set(J.Tmp(out Val t27, J.Get(J.Get(q_230, N.body, ref S[341]), N.rotation, ref S[342])), N.x, ref S[347], (J.Xn(t27, ref S[343]) + ((bx_240 - J.Xn(J.Get(J.Get(q_230, N.body, ref S[344]), N.rotation, ref S[345]), ref S[346])) * k_235)));
_ = J.Set(J.Get(J.Get(q_230, N.body, ref S[351]), N.rotation, ref S[352]), N.z, ref S[353], (J.Eq(m_231, (Val)("down")) ? (Lib.Sin((J.N(J.Get(f_228, N.t, ref S[350])) * 5d)) * 0.15d) : ((Lib.Sin(w_233) * 0.05d) * run_234)));
if ((J.Gn(f_228, N.shellHp, ref S[355]) > 0d)) { _ = J.Set(J.Get(J.Get(q_230, N.pot, ref S[360]), N.rotation, ref S[361]), N.z, ref S[362], ((Lib.Sin((J.N(J.Get(f_228, N.t, ref S[358])) * 40d)) * J.Gn(f_228, N.jolt, ref S[359])) * 0.7d));
_ = J.Set(J.Get(J.Get(q_230, N.pot, ref S[369]), N.position, ref S[370]), N.y, ref S[371], (J.Yn(J.Get(J.Get(q_230, N.pot, ref S[365]), N.userData, ref S[366]), ref S[367]) + (J.Gn(f_228, N.jolt, ref S[368]) * 0.4d)));
}
_ = J.M(J.Get(J.Get(f_228, N.obj, ref S[372]), N.position, ref S[373]), N.set, ref S[374], J.X(J.Get(f_228, N.pos, ref S[375]), ref S[376]), (J.Yn(J.Get(f_228, N.pos, ref S[377]), ref S[378]) + ((J.Gn(f_228, N.hopT, ref S[380]) > 0d) ? (Lib.Sin(((J.Gn(f_228, N.hopT, ref S[381]) / 0.35d) * Math.PI)) * 0.4d) : 0d)), J.Z(J.Get(f_228, N.pos, ref S[382]), ref S[383]));
_ = J.Set(f_228, N.hopT, ref S[385], Lib.Max(0d, ((J.T(out double t31, J.Gn(f_228, N.hopT, ref S[384])) ? t31 : 0d) - J.N(dt_229))));
_ = J.M(J.Get(f_228, N.rig, ref S[386]), N.tint, ref S[387], f_228, heat_237);
return default(Val);
}
public static Val wingAt_36(Val s_241, Val e_242, bool up_243, double span_244, double h_245, Val p_246, Val r_247, Val spot_248) { Val col_252 = default(Val);
double k_259 = default(double);
Val c_260 = default(Val);
double n_249 = Lib.Round((26d * D_13));
double m_250 = Lib.Round((16d * D_13));
Val pos_251 = J.A();
col_252 = J.A();
Val idx_253 = J.A();
Val W_254 = (Val)new Three.Color();
Val base_255 = C_9((Val)(3354452d));
Val mid_256 = C_9((Val)(8021664d));
Val rim_257 = C_9((Val)(14727288d));
{ double i_261 = 0d;
for (; (i_261 <= n_249); i_261++) { { { double j_262 = 0d;
for (; (j_262 <= m_250); j_262++) { { double t_263 = (i_261 / n_249);
double u_264 = (((j_262 / m_250) * 2d) - 1d);
double top_265 = ((h_245 * Lib.Pow(Lib.Max(0d, Lib.Sin((Math.PI * Lib.Min(1d, (0.12d + (t_263 * 0.9d)))))), 0.6d)) * (up_243 ? (0.55d + (0.6d * t_263)) : (1d - (0.25d * t_263))));
double edge_266 = (1d - ((0.07d * Math.Abs(Lib.Sin(((t_263 * 19d) + (u_264 * 3d))))) * ((t_263 > 0.5d) ? 1d : 0.4d)));
double y_267 = ((u_264 * top_265) * edge_266);
_ = J.M(pos_251, N.push, ref S[388], (((J.N(e_242) * t_263) * span_244) * (1d - (((0.14d * u_264) * u_264) * (up_243 ? 1d : (-0.5d))))), y_267, ((((-0.25d) * t_263) * t_263) + ((0.06d * Lib.Sin((u_264 * 9d))) * t_263)));
double d_268 = Lib.Hypot(((t_263 - J.N(J.At(spot_248, 0d))) * span_244), (y_267 - J.N(J.At(spot_248, 1d))));
_ = J.M(J.M(W_254, N.copy, ref S[389], base_255), N.lerp, ref S[390], mid_256, (Lib.Max(0d, Lib.Sin(((t_263 * 11d) + (Math.Abs(u_264) * 3d)))) * 0.7d));
if (((t_263 > 0.9d) || (Math.Abs(u_264) > 0.92d))) { _ = J.M(J.M(W_254, N.copy, ref S[391], rim_257), N.multiplyScalar, ref S[392], 0.8d);
}
if ((d_268 < 0.34d)) { _ = J.M(W_254, N.copy, ref S[393], rim_257);
}
if ((d_268 < 0.25d)) { _ = J.M(W_254, N.set, ref S[394], 1182748d);
}
if ((d_268 < 0.12d)) { _ = J.M(W_254, N.set, ref S[395], 16751162d);
}
_ = J.M(col_252, N.push, ref S[396], J.Get(W_254, N.r, ref S[397]), J.Get(W_254, N.g, ref S[398]), J.Get(W_254, N.b, ref S[399]));
} } }
} } }
{ double i_269 = 0d;
for (; (i_269 < n_249); i_269++) { { { double j_270 = 0d;
for (; (j_270 < m_250); j_270++) { { double a_271 = ((i_269 * (m_250 + 1d)) + j_270);
double b_272 = ((a_271 + m_250) + 1d);
_ = J.M(idx_253, N.push, ref S[400], a_271, b_272, (a_271 + 1d), (a_271 + 1d), b_272, (b_272 + 1d));
} } }
} } }
Val q_258 = (Val)new Three.BufferGeometry();
_ = J.M(q_258, N.setAttribute, ref S[401], "position", (Val)new Three.Float32BufferAttribute(pos_251, 3d));
_ = J.M(q_258, N.setIndex, ref S[402], idx_253);
_ = J.M(q_258, N.computeVertexNormals, ref S[403]);
k_259 = 0d;
c_260 = (Val)new Three.Color();
_ = J.M(s_241, N.add, ref S[404], q_258, J.F0((_53) => { _ = J.M(c_260, N.setRGB, ref S[405], J.At(col_252, k_259), J.At(col_252, (k_259 + 1d)), J.At(col_252, (k_259 + 2d)));
_ = (k_259 += 3d);
return c_260;
}), p_246, r_247);
return default(Val);
}
public static Val lampMoth_37() => rig_25("moth", 0.62d, (Val)J.A0().Add(J.A("body", Val.Null, J.A(0d, 1.8d, 0d), "sg", J.F3((_55, s_273, m_274, g_275) => { _ = J.M(s_273, N.add, ref S[406], E_14((Val)(0.26d), (Val)(0.32d), (Val)(0.26d), Val.Null, 24d, 2d), 5918824d, J.A(0d, 1.8d, 0d));
_ = J.MN(s_273, N.shag, ref S[407], J.L(J.A(0d, 1.82d, 0d), J.A(0.29d, 0.34d, 0.29d), 130d, 0.22d, 0.11d, J.F1((_56, u_276) => C_9((Val)(((J.Zn(u_276, ref S[409]) > 0.3d) ? 14733504d : 8023176d)))), 0.55d, Val.Null, 4d));
_ = J.M(s_273, N.add, ref S[410], E_14((Val)(0.2d), (Val)(0.55d), (Val)(0.19d), J.F2((_57, v_277, u_278) => { _ = J.M(v_277, N.multiplyScalar, ref S[411], (1d + (0.07d * Lib.Sin((J.Yn(u_278, ref S[412]) * 22d)))));
_ = J.Set(v_277, N.z, ref S[418], (J.Zn(v_277, ref S[413]) - ((J.Yn(u_278, ref S[415]) < 0d) ? ((J.Yn(u_278, ref S[416]) * J.Yn(u_278, ref S[417])) * 0.3d) : 0d)));
return default(Val);
}), 34d, 2d), grad_12((Val)(12618306d), (Val)(3813448d), (-0.5d), (Val)(0.3d), default(Val)), J.A(0d, 1.3d, (-0.1d)));
_ = J.M(s_273, N.add, ref S[419], E_14((Val)(0.2d), (Val)(0.18d), (Val)(0.18d), Val.Null, 24d, 2d), 3813958d, J.A(0d, 2.17d, 0.14d));
_ = J.M(s_273, N.pair, ref S[420], J.F1((_58, e_279) => { _ = J.M(s_273, N.add, ref S[421], E_14((Val)(0.11d), (Val)(0.13d), (Val)(0.09d), Val.Null, 18d, 2d), 788496d, J.A((J.N(e_279) * 0.11d), 2.2d, 0.24d), J.A(0d, (J.N(e_279) * 0.5d), 0d));
_ = J.M(g_275, N.add, ref S[422], E_14((Val)(0.035d), (Val)(0.035d), (Val)(0.02d), Val.Null, 12d, 2d), 16756816d, J.A((J.N(e_279) * 0.14d), 2.23d, 0.33d));
_ = J.M(s_273, N.add, ref S[423], T_15(J.A(J.A((J.N(e_279) * 0.06d), 2.33d, 0.18d), J.A((J.N(e_279) * 0.25d), 2.62d, 0.3d), J.A((J.N(e_279) * 0.6d), 2.72d, 0.35d)), J.A(0.022d, 0.016d, 0.005d), 6d, 12d, default(Val)), 14200944d);
{ double i_280 = 1d;
for (; (i_280 < 7d); i_280++) { { double t_281 = (i_280 / 7d);
{ Arr t32 = (kept244 ??= J.It(J.A((-1d), 1d))); for (int it32 = 0; it32 < t32.n; it32++) { Val d_282 = t32.a[it32];
{ _ = J.M(s_273, N.add, ref S[424], M_beasts.blade_12((Val)((0.16d * (1d - (t_281 * 0.5d)))), 0.035d, 0d, 1d), 14200944d, J.A((J.N(e_279) * (0.06d + (0.54d * t_281))), (2.33d + (0.39d * Math.Sqrt(t_281))), (0.2d + (0.14d * t_281))), J.A(0d, 0d, (((-J.N(e_279)) * 0.9d) + (J.N(d_282) * 0.9d))));
} } }
} } }
return default(Val);
}));
return default(Val);
}))).Add(J.A("legs", "body", J.A(0d, 1.65d, 0.16d), "s", J.F1((_59, s_283) => J.M(s_283, N.pair, ref S[425], J.F1((_60, e_284) => { { double i_285 = 0d;
for (; (i_285 < 3d); i_285++) { { _ = J.M(s_283, N.add, ref S[426], T_15(J.A(J.A((J.N(e_284) * 0.16d), (1.72d - (i_285 * 0.12d)), 0.16d), J.A((J.N(e_284) * (0.42d + (i_285 * 0.06d))), (1.5d - (i_285 * 0.16d)), 0.42d), J.A((J.N(e_284) * 0.3d), (1.15d - (i_285 * 0.2d)), 0.5d), J.A((J.N(e_284) * 0.2d), (0.92d - (i_285 * 0.2d)), 0.34d)), J.A(0.05d, 0.04d, 0.03d, 0.006d), 8d, 16d, default(Val)), 1972776d);
} } }
return default(Val);
}))))).AddAll(J.M(J.A((-1d), 1d), N.map, ref S[427], J.F1((_61, e_286) => J.A(((J.N(e_286) < 0d) ? "wingL" : "wingR"), "body", J.A((J.N(e_286) * 0.14d), 1.85d, (-0.1d)), "s", J.F1((_62, s_287) => { _ = wingAt_36(s_287, e_286, true, 1.75d, 0.72d, J.A((J.N(e_286) * 0.14d), 1.95d, (-0.08d)), J.A(0d, (J.N(e_286) * 0.3d), (J.N(e_286) * 0.45d)), J.A(0.62d, 0.05d));
_ = wingAt_36(s_287, e_286, false, 1.15d, 0.5d, J.A((J.N(e_286) * 0.14d), 1.6d, (-0.12d)), J.A(0d, (J.N(e_286) * 0.25d), ((-J.N(e_286)) * 0.55d)), J.A(0.6d, 0d));
{ double i_288 = 0d;
for (; (i_288 < 4d); i_288++) { { _ = J.M(s_287, N.add, ref S[428], T_15(J.A(J.A(0d, 0d, 0.03d), J.A((J.N(e_286) * 0.8d), ((i_288 - 1.5d) * 0.16d), 0.02d), J.A((J.N(e_286) * 1.3d), ((i_288 - 1.5d) * 0.24d), (-0.13d))), J.A(0.03d, 0.018d, 0.004d), 6d, 10d, default(Val)), 1314844d, J.A((J.N(e_286) * 0.14d), 1.95d, (-0.07d)), J.A(0d, (J.N(e_286) * 0.3d), (J.N(e_286) * 0.45d)));
} } }
return default(Val);
}))))));
public static Val poseMoth_38(Val f_289, Val dt_290) { Val q_291 = J.Get(J.Get(f_289, N.rig, ref S[429]), N.p, ref S[430]);
Val m_292 = J.Get(f_289, N.mode, ref S[431]);
Val lame_293 = (J.T(out Val t33, J.Get(f_289, N.air, ref S[432])) ? t33 : (Val)((J.Gn(f_289, N.stun, ref S[434]) > 0d)));
double fl_294 = (J.T(lame_293) ? (0.9d + (Lib.Sin((J.N(J.Get(f_289, N.t, ref S[435])) * 30d)) * 0.1d)) : (J.Eq(m_292, (Val)("dive")) ? 1d : (J.Eq(m_292, (Val)("aim")) ? ((-0.35d) + (Lib.Sin((J.N(J.Get(f_289, N.t, ref S[436])) * 34d)) * 0.15d)) : (0.25d + (Lib.Sin((J.N(J.Get(f_289, N.t, ref S[437])) * 9d)) * 0.65d)))));
double k_295 = Lib.Min(1d, (J.N(dt_290) * 10d));
double x_296 = (J.T(lame_293) ? 0d : (J.Eq(m_292, (Val)("dive")) ? 1.25d : (J.Eq(m_292, (Val)("aim")) ? (-0.45d) : 0.25d)));
_ = J.Set(J.Tmp(out Val t34, J.Get(J.Get(q_291, N.wingL, ref S[438]), N.rotation, ref S[439])), N.y, ref S[444], (J.Yn(t34, ref S[440]) + (((-fl_294) - J.Yn(J.Get(J.Get(q_291, N.wingL, ref S[441]), N.rotation, ref S[442]), ref S[443])) * Lib.Min(1d, (J.N(dt_290) * 30d)))));
_ = J.Set(J.Tmp(out Val t35, J.Get(J.Get(q_291, N.wingR, ref S[445]), N.rotation, ref S[446])), N.y, ref S[451], (J.Yn(t35, ref S[447]) + ((fl_294 - J.Yn(J.Get(J.Get(q_291, N.wingR, ref S[448]), N.rotation, ref S[449]), ref S[450])) * Lib.Min(1d, (J.N(dt_290) * 30d)))));
_ = J.Set(J.Tmp(out Val t36, J.Get(J.Get(q_291, N.body, ref S[452]), N.rotation, ref S[453])), N.x, ref S[458], (J.Xn(t36, ref S[454]) + ((x_296 - J.Xn(J.Get(J.Get(q_291, N.body, ref S[455]), N.rotation, ref S[456]), ref S[457])) * k_295)));
_ = J.Set(J.Get(J.Get(q_291, N.legs, ref S[462]), N.rotation, ref S[463]), N.x, ref S[464], (J.Eq(m_292, (Val)("dive")) ? (-0.9d) : (J.Eq(m_292, (Val)("aim")) ? (-0.6d) : (Lib.Sin((J.N(J.Get(f_289, N.t, ref S[461])) * 3d)) * 0.12d))));
_ = J.Set(J.Get(J.Get(q_291, N.body, ref S[468]), N.rotation, ref S[469]), N.z, ref S[470], (J.T(lame_293) ? (Lib.Sin((J.N(J.Get(f_289, N.t, ref S[467])) * 9d)) * 0.2d) : 0d));
_ = J.M(J.Get(J.Get(f_289, N.obj, ref S[471]), N.position, ref S[472]), N.set, ref S[473], J.X(J.Get(f_289, N.pos, ref S[474]), ref S[475]), ((J.Yn(J.Get(f_289, N.pos, ref S[476]), ref S[477]) - (J.T(lame_293) ? 1.35d : 1d)) + (J.Eq(m_292, (Val)("drift")) ? (Lib.Sin(((J.N(J.Get(f_289, N.t, ref S[478])) * 9d) + 2d)) * 0.12d) : 0d)), J.Z(J.Get(f_289, N.pos, ref S[479]), ref S[480]));
_ = J.M(J.Get(f_289, N.rig, ref S[481]), N.tint, ref S[482], f_289, (J.Eq(m_292, (Val)("aim")) ? 1d : (J.Eq(m_292, (Val)("dive")) ? 0.7d : 0d)));
return default(Val);
}
public static Val bend_39(double k_297, double y0_298) => J.F1((_65, v_299) => { double d_300 = Lib.Max(0d, (J.Yn(v_299, ref S[483]) - y0_298));
_ = J.Set(v_299, N.z, ref S[485], (J.Zn(v_299, ref S[484]) + ((d_300 * d_300) * k_297)));
return default(Val);
});
public static Val lamplighter_41() => rig_25("lamplighter", 0.6d, (Val)J.A0().AddAll(J.M(J.A((-1d), 1d), N.map, ref S[486], J.F1((_67, e_301) => J.A(((J.N(e_301) < 0d) ? "legL" : "legR"), Val.Null, J.A((J.N(e_301) * 0.2d), 1.3d, 0d), "s", J.F1((_68, s_302) => { _ = J.M(s_302, N.add, ref S[487], T_15(J.A(J.A((J.N(e_301) * 0.2d), 1.35d, 0d), J.A((J.N(e_301) * 0.27d), 0.8d, 0.1d), J.A((J.N(e_301) * 0.28d), 0.3d, (-0.05d)), J.A((J.N(e_301) * 0.3d), 0.08d, 0d)), J.A(0.13d, 0.1d, 0.075d, 0.1d), 12d, 20d, default(Val)), 2367786d);
_ = J.M(s_302, N.add, ref S[488], E_14((Val)(0.12d), (Val)(0.09d), (Val)(0.3d), Val.Null, 18d, 2.6d), 4863270d, J.A((J.N(e_301) * 0.3d), 0.08d, 0.13d));
return default(Val);
}))))).Add(J.A("top", Val.Null, J.A(0d, 1.35d, 0d), "sm", J.F2((_69, s_303, m_304) => { Val B_305 = default(Val);
B_305 = bend_39(0.17d, 1.2d);
_ = J.M(s_303, N.add, ref S[489], L_16(J.A(J.A(0.72d, 0.42d), J.A(0.62d, 0.7d), J.A(0.5d, 1.05d), J.A(0.35d, 1.38d), J.A(0.32d, 1.55d), J.A(0.4d, 1.85d), J.A(0.47d, 2.15d), J.A(0.44d, 2.4d), J.A(0.24d, 2.58d), J.A(0.12d, 2.64d)), J.F3((_70, v_306, a_307, k_308) => { double low_309 = Lib.Max(0d, (1d - (J.N(k_308) * 2.1d)));
double f_310 = (((0.09d * low_309) * Lib.Sin((J.N(a_307) * 7d))) + ((0.03d * Lib.Sin((J.N(a_307) * 13d))) * low_309));
_ = J.Set(v_306, N.x, ref S[491], (J.Xn(v_306, ref S[490]) * (1d + f_310)));
_ = J.Set(v_306, N.z, ref S[493], (J.Zn(v_306, ref S[492]) * (1d + f_310)));
if ((J.N(k_308) < 0.02d)) { _ = J.Set(v_306, N.y, ref S[495], (J.Yn(v_306, ref S[494]) + ((0.2d * Math.Abs(Lib.Sin((J.N(a_307) * 4.5d)))) + (0.16d * Math.Abs(Lib.Sin((J.N(a_307) * 11.3d)))))));
}
_ = J.Set(v_306, N.x, ref S[497], (J.Xn(v_306, ref S[496]) - ((low_309 * low_309) * 0.3d)));
_ = J.Set(v_306, N.z, ref S[499], (J.Zn(v_306, ref S[498]) - ((low_309 * low_309) * 0.25d)));
double fr_311 = (Math.Pow(Lib.Max(0d, Lib.Cos(J.N(a_307))), 10d) * low_309);
_ = J.Set(v_306, N.z, ref S[501], (J.Zn(v_306, ref S[500]) - (fr_311 * 0.45d)));
_ = J.Set(v_306, N.x, ref S[503], (J.Xn(v_306, ref S[502]) * (1d - (fr_311 * 0.1d))));
_ = J.C(B_305, v_306);
return default(Val);
}), 64d), grad_12((Val)(2631222d), (Val)(5656686d), 0.5d, (Val)(2.6d), default(Val)));
_ = J.M(s_303, N.add, ref S[504], L_16(J.A(J.A(0.36d, 1.43d), J.A(0.385d, 1.48d), J.A(0.36d, 1.53d)), B_305, 36d), 6965292d);
_ = J.M(m_304, N.add, ref S[505], E_14((Val)(0.09d), (Val)(0.08d), (Val)(0.03d), Val.Null, 14d, 5d), BR_40, J.A(0d, 1.48d, 0.38d));
_ = J.M(s_303, N.add, ref S[506], L_16(J.A(J.A(0.66d, 1.98d), J.A(0.63d, 2.12d), J.A(0.5d, 2.36d), J.A(0.22d, 2.6d)), J.F3((_71, v_312, a_313, k_314) => { if ((J.N(k_314) < 0.05d)) { _ = J.Set(v_312, N.y, ref S[508], (J.Yn(v_312, ref S[507]) + (0.07d * Math.Abs(Lib.Sin((J.N(a_313) * 8d))))));
}
double w_315 = (1d + ((0.05d * (1d - J.N(k_314))) * Lib.Sin((J.N(a_313) * 9d))));
_ = J.Set(v_312, N.x, ref S[510], (J.Xn(v_312, ref S[509]) * (w_315 * 1.08d)));
_ = J.Set(v_312, N.z, ref S[512], (J.Zn(v_312, ref S[511]) * (w_315 * 0.9d)));
_ = J.C(B_305, v_312);
return default(Val);
}), 60d), grad_12((Val)(2368046d), (Val)(5656688d), 1.9d, (Val)(2.6d), default(Val)));
_ = J.M(s_303, N.add, ref S[513], L_16(J.A(J.A(0.25d, 2.5d), J.A(0.33d, 2.72d), J.A(0.45d, 2.98d)), J.F3((_72, v_316, a_317, k_318) => { _ = J.Set(v_316, N.y, ref S[515], (J.Yn(v_316, ref S[514]) - ((Math.Pow(Lib.Max(0d, Lib.Cos(J.N(a_317))), 2d) * 0.42d) * J.N(k_318))));
_ = J.C(B_305, v_316);
return default(Val);
}), 40d), grad_12((Val)(2762294d), (Val)(9058872d), 2.55d, (Val)(3d), default(Val)));
{ double i_319 = 0d;
for (; (i_319 < 4d); i_319++) { { double y_320 = (1.68d + (i_319 * 0.16d));
{ Arr t39 = (kept245 ??= J.It(J.A((-1d), 1d))); for (int it39 = 0; it39 < t39.n; it39++) { Val e_321 = t39.a[it39];
{ _ = J.M(m_304, N.add, ref S[516], E_14((Val)(0.03d), (Val)(0.03d), (Val)(0.02d), Val.Null, 10d, 2d), BR_40, J.A((J.N(e_321) * 0.1d), y_320, ((0.37d + (0.17d * Math.Pow((y_320 - 1.2d), 2d))) + ((i_319 > 1d) ? 0.07d : 0.03d))));
} } }
} } }
{ Arr t40 = J.It(LAMPS_42); for (int it40 = 0; it40 < t40.n; it40++) { Val x_322 = J.At(t40.a[it40], 0d);
Val z_323 = J.At(t40.a[it40], 1d);
Val y_324 = J.At(t40.a[it40], 2d);
Val r_325 = J.At(t40.a[it40], 3d);
{ _ = J.M(m_304, N.add, ref S[517], L_16(J.A(J.A(0.02d, 0.2d), J.A(0.1d, 0.13d), J.A(0.11d, 0.1d), J.A(0.085d, 0.09d)), Val.Null, 16d), BR_40, J.A(x_322, y_324, z_323), J.A(0d, 0d, 0d), r_325);
_ = J.M(m_304, N.add, ref S[518], L_16(J.A(J.A(0d, (-0.13d)), J.A(0.11d, (-0.13d)), J.A(0.11d, (-0.09d)), J.A(0.08d, (-0.08d))), Val.Null, 16d), BR_40, J.A(x_322, y_324, z_323), J.A(0d, 0d, 0d), r_325);
_ = J.M(m_304, N.add, ref S[519], L_16(J.A(J.A(0.075d, (-0.08d)), J.A(0.085d, 0d), J.A(0.075d, 0.09d)), Val.Null, 12d), 2764856d, J.A(x_322, y_324, z_323), J.A(0d, 0d, 0d), r_325);
} } }
return default(Val);
}))).AddAll(J.M(J.A(0d, 1d, 2d), N.map, ref S[520], J.F1((_73, i_326) => J.A(("lamp" + J.S(i_326)), "top", J.A(J.At(J.GetK(LAMPS_42, i_326), 0d), J.At(J.GetK(LAMPS_42, i_326), 2d), J.At(J.GetK(LAMPS_42, i_326), 1d)), "g", J.F3((_74, s_327, m_328, g_329) => J.M(g_329, N.add, ref S[521], E_14((Val)(0.115d), (Val)(0.13d), (Val)(0.115d), Val.Null, 14d, 2d), 16761946d, J.A(J.At(J.GetK(LAMPS_42, i_326), 0d), J.At(J.GetK(LAMPS_42, i_326), 2d), J.At(J.GetK(LAMPS_42, i_326), 1d)))))))).Add(J.A("head", "top", J.A(0d, 2.6d, 0.5d), "sg", J.F3((_75, s_330, m_331, g_332) => { double hy_333 = default(double);
double hz_334 = default(double);
hy_333 = 2.72d;
hz_334 = 0.72d;
_ = J.M(s_330, N.add, ref S[522], E_14((Val)(0.2d), (Val)(0.25d), (Val)(0.24d), Val.Null, 24d, 2d), grad_12((Val)(2761760d), (Val)(6181446d), (-0.2d), (Val)(0.25d), default(Val)), J.A(0d, hy_333, hz_334));
_ = J.M(s_330, N.add, ref S[523], T_15(J.A(J.A(0d, (hy_333 - 0.02d), (hz_334 + 0.1d)), J.A(0d, (hy_333 - 0.04d), (hz_334 + 0.34d)), J.A(0d, (hy_333 - 0.17d), (hz_334 + 0.62d)), J.A(0.01d, (hy_333 - 0.4d), (hz_334 + 0.78d))), J.A(0.17d, 0.12d, 0.07d, 0.015d), 14d, 24d, default(Val)), grad_12((Val)(1511951d), (Val)(7232072d), (hz_334 + 0.9d), (Val)(hz_334), (Val)("z")));
_ = J.M(s_330, N.pair, ref S[524], J.F1((_76, e_336) => { _ = J.M(s_330, N.add, ref S[525], T_15(J.A(J.A((J.N(e_336) * 0.03d), (hy_333 + 0.1d), (hz_334 + 0.24d)), J.A((J.N(e_336) * 0.13d), (hy_333 + 0.13d), (hz_334 + 0.19d)), J.A((J.N(e_336) * 0.21d), (hy_333 + 0.05d), (hz_334 + 0.05d))), J.A(0.03d, 0.045d, 0.02d), 8d, 10d, default(Val)), 1511951d);
_ = J.M(g_332, N.add, ref S[526], E_14((Val)(0.055d), (Val)(0.034d), (Val)(0.036d), Val.Null, 12d, 2d), 16752714d, J.A((J.N(e_336) * 0.115d), (hy_333 + 0.045d), (hz_334 + 0.2d)));
return default(Val);
}));
Val h_335 = at_18(J.A(0.02d, (hy_333 + 0.17d), (hz_334 - 0.05d)), J.A(0.1d, 0d, (-0.16d)), 1d);
_ = J.M(s_330, N.put, ref S[527], L_16(J.A(J.A(0.24d, 0.02d), J.A(0.44d, (-0.02d)), J.A(0.46d, 0.02d), J.A(0.25d, 0.05d), J.A(0.22d, 0.12d), J.A(0.2d, 0.4d), J.A(0.235d, 0.72d), J.A(0.24d, 0.76d), J.A(0.12d, 0.78d), J.A(0d, 0.77d)), J.F3((_77, v_337, a_338, k_339) => { if ((J.N(k_339) > 0.45d)) { _ = J.Set(v_337, N.x, ref S[530], (J.Xn(v_337, ref S[528]) + ((0.06d * (J.Yn(v_337, ref S[529]) - 0.3d)) * 2d)));
_ = J.Set(v_337, N.z, ref S[533], (J.Zn(v_337, ref S[531]) - ((0.09d * Lib.Sin((J.Yn(v_337, ref S[532]) * 7d))) * J.N(k_339))));
}
if ((J.N(k_339) < 0.3d)) { _ = J.Set(v_337, N.y, ref S[535], (J.Yn(v_337, ref S[534]) + (0.05d * Lib.Cos((J.N(a_338) * 2d)))));
}
return default(Val);
}), 40d), grad_12((Val)(1841700d), (Val)(3946568d), 0d, (Val)(0.8d), default(Val)), h_335);
_ = J.M(s_330, N.put, ref S[536], L_16(J.A(J.A(0.232d, 0.08d), J.A(0.24d, 0.12d), J.A(0.225d, 0.17d)), Val.Null, 36d), C_9((Val)(10107442d)), h_335);
{ Arr t41 = (kept246 ??= J.It(J.A(J.A(0.6d, 0.16d), J.A(1.05d, 0.1d), J.A((-2.3d), 0.13d)))); for (int it41 = 0; it41 < t41.n; it41++) { Val a_340 = J.At(t41.a[it41], 0d);
Val q_341 = J.At(t41.a[it41], 1d);
{ _ = J.M(s_330, N.put, ref S[537], T_15(J.A(J.A((Lib.Sin(J.N(a_340)) * 0.36d), 0d, (Lib.Cos(J.N(a_340)) * 0.36d)), J.A((Lib.Sin(J.N(a_340)) * 0.36d), q_341, (Lib.Cos(J.N(a_340)) * 0.36d))), J.A(0.05d, 0.045d), 8d, 4d, default(Val)), C_9((Val)(13616296d)), h_335);
} } }
return default(Val);
}))).Add(J.A("arms", "top", J.A(0d, 2.25d, 0.15d), "sm", J.F2((_78, s_342, m_343) => { Val a_345 = default(Val);
Val b_346 = default(Val);
Val sl_344 = grad_12((Val)(2368046d), (Val)(4867424d), 1.2d, (Val)(2.3d), default(Val));
_ = J.M(s_342, N.add, ref S[538], T_15(J.A(J.A((-0.42d), 2.3d, 0.12d), J.A((-0.85d), 1.95d, 0.2d), J.A((-0.72d), 1.62d, 0.72d), J.A((-0.55d), 1.58d, 0.95d)), J.A(0.15d, 0.12d, 0.13d, 0.17d), 14d, 24d, default(Val)), sl_344);
_ = J.M(s_342, N.add, ref S[539], T_15(J.A(J.A(0.42d, 2.3d, 0.12d), J.A(0.98d, 2.18d, 0.05d), J.A(1d, 2.5d, 0.55d), J.A(0.86d, 2.62d, 0.78d)), J.A(0.15d, 0.12d, 0.13d, 0.17d), 14d, 24d, default(Val)), sl_344);
_ = hand_19(s_342, J.A((-0.46d), 1.58d, 1.05d), 3813418d, 1.25d, 1d, J.A(0d, 0.4d, 0.7d));
_ = hand_19(s_342, J.A(0.78d, 2.66d, 0.9d), 3813418d, 1.25d, 1d, J.A(0d, (-0.4d), 0.7d));
a_345 = J.A((-1.35d), 0.85d, 1.1d);
b_346 = J.A(1.95d, 3.62d, 1.05d);
Val q_347(Val t_350) => J.M(a_345, N.map, ref S[540], J.F2((_80, x_351, i_352) => J.Add(x_351, (Val)(((J.N(J.GetK(b_346, i_352)) - J.N(x_351)) * J.N(t_350))))));
_ = J.M(s_342, N.add, ref S[541], T_15(J.A(q_347((Val)(0d)), q_347((Val)(0.5d)), q_347((Val)(1d))), J.A(0.045d, 0.05d, 0.045d), 10d, 12d, default(Val)), 6965040d);
{ Arr t42 = (kept247 ??= J.It(J.A(0.1d, 0.5d, 0.92d))); for (int it42 = 0; it42 < t42.n; it42++) { Val t_353 = t42.a[it42];
{ _ = J.M(m_343, N.add, ref S[542], T_15(J.A(q_347(t_353), q_347(J.Add(t_353, (Val)(0.05d)))), J.A(0.07d, 0.07d), 12d, 4d, default(Val)), BR_40);
} } }
Val bp_348 = J.A(2.02d, 3.02d, 1.05d);
Val r_349 = J.A(0.15d, 0d, 0.35d);
_ = J.M(m_343, N.add, ref S[543], L_16(J.A(J.A(0.5d, (-0.5d)), J.A(0.54d, (-0.46d)), J.A(0.47d, (-0.38d)), J.A(0.36d, 0d), J.A(0.24d, 0.35d), J.A(0.1d, 0.58d), J.A(0.05d, 0.66d)), Val.Null, 44d), grad_12((Val)(9067042d), (Val)(16041572d), (-0.5d), (Val)(0.5d), default(Val)), bp_348, r_349);
_ = J.M(m_343, N.add, ref S[544], L_16(J.A(J.A(0.02d, (-0.1d)), J.A(0.45d, (-0.47d))), Val.Null, 36d), 1182728d, bp_348, r_349);
_ = J.M(m_343, N.add, ref S[545], L_16(J.A(J.A(0.4d, (-0.12d)), J.A(0.43d, (-0.09d)), J.A(0.38d, (-0.05d))), Val.Null, 44d), 10118696d, bp_348, r_349);
return default(Val);
}))));
public static Val poseLamplighter_43(Val f_354, Val dt_355) { Val q_356 = J.Get(J.Get(f_354, N.rig, ref S[546]), N.p, ref S[547]);
Val m_357 = J.Get(f_354, N.mode, ref S[548]);
Val a_358 = J.Get(f_354, N.att, ref S[549]);
double sp_359 = pace_26(f_354, dt_355);
double w_360 = (J.Gn(f_354, N.stepT, ref S[550]) * 1.5d);
double run_361 = Lib.Min(1d, (sp_359 / 3d));
double k_362 = Lib.Min(1d, (J.N(dt_355) * 9d));
double heat_363 = (J.Eq(m_357, (Val)("tell")) ? (1d - (Lib.Max(0d, J.N(J.Get(f_354, N.mt, ref S[551]))) / J.Gn(f_354, N.tellT, ref S[552]))) : (J.Eq(m_357, (Val)("swing")) ? 1d : 0d));
double lean_364 = 0.06d;
double y_365 = 0d;
double tw_366 = 0d;
double st_367 = ((J.T(J.Get(f_354, N.air, ref S[553])) || ((J.Gn(f_354, N.stun, ref S[555]) > 0d) && !J.Eq(m_357, (Val)("glare")))) ? (Lib.Sin((J.N(J.Get(f_354, N.t, ref S[556])) * 18d)) * 0.3d) : ((Lib.Sin(w_360) * 0.6d) * run_361));
_ = ease_27(J.Get(q_356, N.legL, ref S[557]), st_367, 0d, 0d, (k_362 * 1.5d));
_ = ease_27(J.Get(q_356, N.legR, ref S[558]), (-st_367), 0d, 0d, (k_362 * 1.5d));
if ((J.Eq(m_357, (Val)("tell")) && J.Eq(a_358, (Val)("slam")))) { _ = ease_27(J.Get(q_356, N.arms, ref S[559]), (-1.05d), (-1.25d), 0d, k_362);
_ = (lean_364 = (-0.28d));
} else if (J.Eq(m_357, (Val)("tell"))) { _ = ease_27(J.Get(q_356, N.arms, ref S[560]), 0.5d, 1.1d, 0d, k_362);
_ = (tw_366 = 0.9d);
_ = (lean_364 = 0.2d);
} else if ((J.Eq(m_357, (Val)("swing")) && J.Eq(a_358, (Val)("slam")))) { _ = ease_27(J.Get(q_356, N.arms, ref S[561]), 1.05d, (-1.3d), 0d, 0.5d);
_ = (lean_364 = 0.55d);
} else if (J.Eq(m_357, (Val)("swing"))) { _ = J.Set(J.Get(J.Get(q_356, N.arms, ref S[564]), N.rotation, ref S[565]), N.x, ref S[566], 0.85d);
_ = J.Set(J.Tmp(out Val t44, J.Get(J.Get(q_356, N.arms, ref S[567]), N.rotation, ref S[568])), N.y, ref S[573], (J.Yn(t44, ref S[569]) + (((-2.7d) - J.Yn(J.Get(J.Get(q_356, N.arms, ref S[570]), N.rotation, ref S[571]), ref S[572])) * Lib.Min(1d, (J.N(dt_355) * 11d)))));
_ = (tw_366 = (-1d));
_ = (lean_364 = 0.25d);
} else if (J.Eq(m_357, (Val)("stuck"))) { _ = ease_27(J.Get(q_356, N.arms, ref S[574]), (1.05d + (Lib.Sin((J.N(J.Get(f_354, N.t, ref S[575])) * 26d)) * 0.05d)), (-1.3d), 0d, 0.5d);
_ = (lean_364 = (0.5d + (Lib.Sin((J.N(J.Get(f_354, N.t, ref S[576])) * 13d)) * 0.05d)));
_ = (y_365 = (-0.05d));
} else if (J.Eq(m_357, (Val)("glare"))) { _ = ease_27(J.Get(q_356, N.arms, ref S[577]), 0.3d, 0.4d, 0d, k_362);
_ = (lean_364 = (0.15d + (Lib.Sin((J.N(J.Get(f_354, N.t, ref S[578])) * 15d)) * 0.18d)));
_ = (tw_366 = (Lib.Sin((J.N(J.Get(f_354, N.t, ref S[579])) * 9d)) * 0.9d));
if ((Lib.Random() < (J.N(dt_355) * 8d))) { _ = stars_28(f_354, 3.5d, 0.6d);
}
} else if (J.Eq(m_357, (Val)("down"))) { _ = ease_27(J.Get(q_356, N.arms, ref S[580]), 0.7d, 0.2d, 0d, k_362);
_ = (lean_364 = (0.35d + (Lib.Sin((J.N(J.Get(f_354, N.t, ref S[581])) * 6d)) * 0.1d)));
if ((Lib.Random() < (J.N(dt_355) * 10d))) { _ = stars_28(f_354, 3.5d, 0.6d);
}
} else { _ = ease_27(J.Get(q_356, N.arms, ref S[582]), (Lib.Sin((J.N(J.Get(f_354, N.t, ref S[583])) * 1.4d)) * 0.05d), (J.Eq(m_357, (Val)("roam")) ? 0d : (-0.35d)), 0d, (k_362 * 0.5d));
_ = (lean_364 = (0.06d + (run_361 * 0.14d)));
_ = (y_365 = ((Math.Abs(Lib.Sin(w_360)) * 0.06d) * run_361));
}






_ = J.Set(J.Tmp(out Val t45, J.Get(J.Get(q_356, N.top, ref S[584]), N.rotation, ref S[585])), N.x, ref S[590], (J.Xn(t45, ref S[586]) + ((lean_364 - J.Xn(J.Get(J.Get(q_356, N.top, ref S[587]), N.rotation, ref S[588]), ref S[589])) * k_362)));
_ = J.Set(J.Tmp(out Val t46, J.Get(J.Get(q_356, N.top, ref S[591]), N.rotation, ref S[592])), N.y, ref S[597], (J.Yn(t46, ref S[593]) + ((tw_366 - J.Yn(J.Get(J.Get(q_356, N.top, ref S[594]), N.rotation, ref S[595]), ref S[596])) * (J.Eq(m_357, (Val)("swing")) ? Lib.Min(1d, (J.N(dt_355) * 14d)) : k_362))));
_ = J.Set(J.Get(J.Get(q_356, N.top, ref S[600]), N.rotation, ref S[601]), N.z, ref S[602], ((Lib.Sin(w_360) * 0.05d) * run_361));
_ = J.Set(J.Get(J.Get(q_356, N.head, ref S[608]), N.rotation, ref S[609]), N.x, ref S[610], ((-J.Xn(J.Get(J.Get(q_356, N.top, ref S[605]), N.rotation, ref S[606]), ref S[607])) * 0.6d));
_ = J.Set(J.Get(J.Get(q_356, N.head, ref S[617]), N.rotation, ref S[618]), N.y, ref S[619], (((-J.Yn(J.Get(J.Get(q_356, N.top, ref S[613]), N.rotation, ref S[614]), ref S[615])) * 0.7d) + (J.Eq(m_357, (Val)("roam")) ? (Lib.Sin((J.N(J.Get(f_354, N.t, ref S[616])) * 0.6d)) * 0.5d) : 0d)));
if ((J.Gn(f_354, N.hitT, ref S[621]) > 0.08d)) { _ = J.Set(J.Tmp(out Val t50, J.Get(J.Get(q_356, N.top, ref S[622]), N.rotation, ref S[623])), N.x, ref S[625], (J.Xn(t50, ref S[624]) - 0.07d));
_ = J.Set(J.Tmp(out Val t51, J.Get(J.Get(q_356, N.head, ref S[626]), N.rotation, ref S[627])), N.x, ref S[629], (J.Xn(t51, ref S[628]) - 0.25d));
}
{ double i_368 = 0d;
for (; (i_368 < 3d); i_368++) { { Val l_369 = ((i_368 == 0d) ? J.Get(q_356, N.lamp0, ref S[630]) : ((i_368 == 1d) ? J.Get(q_356, N.lamp1, ref S[631]) : J.Get(q_356, N.lamp2, ref S[632])));
_ = J.Set(l_369, N.visible, ref S[635], (i_368 < J.Gn(f_354, N.lit0, ref S[634])));
_ = J.M(J.Get(l_369, N.scale, ref S[636]), N.setScalar, ref S[637], (1d + (Lib.Sin(((J.N(J.Get(f_354, N.t, ref S[638])) * 20d) + i_368)) * 0.1d)));
} } }
_ = J.M(J.Get(J.Get(f_354, N.obj, ref S[639]), N.position, ref S[640]), N.set, ref S[641], J.X(J.Get(f_354, N.pos, ref S[642]), ref S[643]), (J.Yn(J.Get(f_354, N.pos, ref S[644]), ref S[645]) + y_365), J.Z(J.Get(f_354, N.pos, ref S[646]), ref S[647]));
_ = J.M(J.Get(f_354, N.rig, ref S[648]), N.tint, ref S[649], f_354, heat_363);
return default(Val);
}
public static Val rock_45(Val s_370, Val p_371, Val r_372, Val k_373, Val c0_374, Val c1_375) => J.M(s_370, N.add, ref S[650], E_14(J.At(r_372, 0d), J.At(r_372, 1d), J.At(r_372, 2d), J.F2((_83, v_376, u_377) => { _ = J.M(v_376, N.multiplyScalar, ref S[651], ((1d + ((0.05d * Lib.Sin(J.N(J.Add((Val)((J.Xn(u_377, ref S[652]) * 8d)), k_373)))) * Lib.Sin((J.Yn(u_377, ref S[653]) * 9d)))) + (0.03d * Lib.Sin(J.N(J.Add((Val)((J.Zn(u_377, ref S[654]) * 17d)), k_373))))));
return default(Val);
}), 28d, 3.2d), grad_12(c0_374, c1_375, (-J.N(J.At(r_372, 1d))), J.At(r_372, 1d), default(Val)), p_371, J.A((0.2d * Lib.Sin(J.N(k_373))), (0.3d * Lib.Sin((J.N(k_373) * 2d))), (0.15d * Lib.Sin((J.N(k_373) * 3d)))));
public static Val arm_48(double e_378) => J.A(((e_378 < 0d) ? "armL" : "armR"), "body", J.A((e_378 * 1.75d), 4.05d, 0d), "sm", J.F2((_85, s_379, m_380) => { _ = J.M(s_379, N.add, ref S[655], E_14((Val)(0.78d), (Val)(0.62d), (Val)(0.75d), J.F2((_86, v_381, u_382) => { _ = J.M(v_381, N.multiplyScalar, ref S[656], (1d + ((0.05d * Lib.Sin((J.Xn(u_382, ref S[657]) * 9d))) * Lib.Sin(((J.Zn(u_382, ref S[658]) * 8d) + (J.Yn(u_382, ref S[659]) * 7d))))));
return default(Val);
}), 28d, 3d), grad_12((Val)(4602936d), (Val)(9799034d), (-0.6d), (Val)(0.6d), default(Val)), J.A((e_378 * 1.78d), 4.05d, 0d), J.A(0d, 0d, ((-e_378) * 0.3d)));
_ = rock_45(s_379, J.A((e_378 * 2.35d), 3.25d, 0.1d), J.A(0.46d, 0.6d, 0.46d), (Val)(1d), J.At(LT_47, 0d), J.At(LT_47, 1d));
_ = rock_45(s_379, J.A((e_378 * 2.5d), 2.3d, 0.2d), J.A(0.52d, 0.62d, 0.52d), (Val)(2d), J.At(LT_47, 0d), J.At(LT_47, 1d));
_ = J.M(m_380, N.add, ref S[660], O_17(0.56d, 0.1d, 9d, 26d), 6967360d, J.A((e_378 * 2.52d), 1.95d, 0.22d), J.A((Math.PI / 2d), 0d, 0d));
_ = rock_45(s_379, J.A((e_378 * 2.55d), 1.25d, 0.28d), J.A(0.75d, 0.62d, 0.72d), (Val)(3d), J.At(DK_46, 0d), J.At(DK_46, 1d));
{ double i_383 = 0d;
for (; (i_383 < 4d); i_383++) { { _ = rock_45(s_379, J.A((((e_378 * 2.55d) - 0.5d) + (i_383 * 0.34d)), 0.92d, 0.82d), J.A(0.2d, 0.34d, 0.26d), (Val)((5d + i_383)), J.At(DK_46, 0d), J.At(DK_46, 1d));
} } }
return default(Val);
}));
public static Val furnace_49() => rig_25("furnace", 0.62d, (Val)J.A0().AddAll(J.M(J.A((-1d), 1d), N.map, ref S[661], J.F1((_88, e_384) => J.A(((J.N(e_384) < 0d) ? "legL" : "legR"), Val.Null, J.A((J.N(e_384) * 0.82d), 1.5d, 0d), "s", J.F1((_89, s_385) => { _ = rock_45(s_385, J.A((J.N(e_384) * 0.82d), 1.15d, 0d), J.A(0.55d, 0.6d, 0.55d), J.Add((Val)(20d), e_384), J.At(LT_47, 0d), J.At(LT_47, 1d));
_ = rock_45(s_385, J.A((J.N(e_384) * 0.95d), 0.38d, 0.18d), J.A(0.66d, 0.42d, 0.82d), J.Add((Val)(24d), e_384), J.At(DK_46, 0d), J.At(DK_46, 1d));
return default(Val);
}))))).Add(J.A("body", Val.Null, J.A(0d, 1.6d, 0d), "sm", J.F2((_90, s_386, m_387) => { _ = J.M(s_386, N.add, ref S[662], E_14((Val)(1.42d), (Val)(1.5d), (Val)(1.12d), Val.Null, 26d, 3d), 1708560d, J.A(0d, 3d, (-0.12d)));
Val r_388 = J.A(1.6d, 1.65d, 1.35d);
{ double j_390 = 0d;
for (; (j_390 < 8d); j_390++) { { double y_391 = ((-1d) + ((2d * (j_390 + 0.5d)) / 8d));
double h_392 = Math.Sqrt((1d - ((y_391 * y_391) * 0.72d)));
double n_393 = Lib.Round((17d * h_392));
{ double i_394 = 0d;
for (; (i_394 < n_393); i_394++) { { double a_395 = (((i_394 + ((j_390 % 2d) * 0.5d)) / n_393) * TAU_10);
double k_396 = ((j_390 * 31d) + i_394);
if ((((Lib.Cos(a_395) > 0.72d) && (y_391 > (-0.55d))) && (y_391 < 0.38d))) { continue;
}
_ = J.M(s_386, N.add, ref S[663], E_14((Val)(((((Math.PI * J.N(J.At(r_388, 0d))) * h_392) / n_393) * 1.04d)), (Val)((J.N(J.At(r_388, 1d)) / 8d)), (Val)(0.2d), Val.Null, 12d, 5d), J.M(C_9(J.At(ROCK_44, (k_396 % 4d))), N.lerp, ref S[664], C_9((Val)(1840660d)), (0.1d + (0.25d * R_11(k_396)))), J.A(((Lib.Sin(a_395) * J.N(J.At(r_388, 0d))) * h_392), (3d + (y_391 * J.N(J.At(r_388, 1d)))), ((Lib.Cos(a_395) * J.N(J.At(r_388, 2d))) * h_392)), J.A(((-y_391) * 0.5d), a_395, (0.05d * (R_11((k_396 + 9d)) - 0.5d))), (1d + (0.1d * (R_11((k_396 + 4d)) - 0.5d))));
} } }
} } }
Val arch_389 = J.A();
{ double i_397 = 0d;
for (; (i_397 <= 10d); i_397++) { { double a_398 = ((Math.PI * i_397) / 10d);
_ = J.M(arch_389, N.push, ref S[665], J.A((Lib.Cos(a_398) * 0.78d), (3.05d + (Lib.Sin(a_398) * 0.62d)), 1.38d));
} } }
_ = J.M(m_387, N.add, ref S[666], T_15((Val)J.A0().Add(J.A(0.78d, 2.15d, 1.36d)).AddAll(arch_389).Add(J.A((-0.78d), 2.15d, 1.36d)), J.M(Lib.Array(13d), N.fill, ref S[667], 0.11d), 10d, 44d, default(Val)), 5523532d);
_ = J.M(m_387, N.add, ref S[668], T_15(J.A(J.A((-0.9d), 2.12d, 1.4d), J.A(0.9d, 2.12d, 1.4d)), J.A(0.12d, 0.12d), 10d, 6d, default(Val)), 5523532d);
{ Arr t52 = (kept248 ??= J.It(J.A(1.75d, 3.98d))); for (int it52 = 0; it52 < t52.n; it52++) { Val y_399 = t52.a[it52];
{ _ = J.M(m_387, N.add, ref S[669], T_15(Lib.Array_from(J.O(L6, 21d), J.F2((_91, __400, i_401) => { double a_402 = ((J.N(i_401) / 20d) * TAU_10);
double k_403 = ((J.N(y_399) > 3d) ? 1.36d : 1.3d);
return J.A(((Lib.Sin(a_402) * k_403) * 1.1d), y_399, ((Lib.Cos(a_402) * k_403) * 0.96d));
})), J.M(Lib.Array(21d), N.fill, ref S[670], 0.09d), 8d, 56d, default(Val)), 6967360d);
} } }
{ Arr t53 = J.It(STACKS_50); for (int it53 = 0; it53 < t53.n; it53++) { Val x_404 = J.At(t53.a[it53], 0d);
Val z_405 = J.At(t53.a[it53], 1d);
Val h_406 = J.At(t53.a[it53], 2d);
Val q_407 = J.At(t53.a[it53], 3d);
Val t_408 = J.At(t53.a[it53], 4d);
{ double n_409 = Lib.Round((J.N(h_406) / 0.24d));
{ double j_410 = 0d;
for (; (j_410 < n_409); j_410++) { { { double i_411 = 0d;
for (; (i_411 < 8d); i_411++) { { double a_412 = (((i_411 + ((j_410 % 2d) / 2d)) / 8d) * TAU_10);
double rr_413 = (J.N(q_407) * (1d - (j_410 * 0.035d)));
_ = J.M(s_386, N.add, ref S[671], E_14((Val)((rr_413 * 0.42d)), (Val)(0.125d), (Val)(0.1d), Val.Null, 9d, 5d), J.M(C_9(J.At(J.A(9065024d, 10248266d, 7619638d), ((i_411 + (j_410 * 2d)) % 3d))), N.lerp, ref S[672], C_9((Val)(1708560d)), ((j_410 / n_409) * 0.7d)), J.A((J.N(J.Add(x_404, (Val)((Lib.Sin(a_412) * rr_413)))) - ((J.N(t_408) * j_410) * 0.24d)), (4.3d + (j_410 * 0.245d)), J.Add(z_405, (Val)((Lib.Cos(a_412) * rr_413)))), J.A(0d, a_412, 0d));
} } }
} } }
_ = J.M(m_387, N.add, ref S[673], O_17((J.N(q_407) * 0.86d), 0.07d, 8d, 20d), 3420206d, J.A((J.N(x_404) - (J.N(t_408) * J.N(h_406))), J.Add((Val)(4.3d), h_406), z_405), J.A((Math.PI / 2d), 0d, 0d));
} } }
return default(Val);
}))).Add(J.A("coals", "body", J.A(0d, 2.75d, 1.05d), "g", J.F3((_92, s_414, m_415, g_416) => { _ = J.M(g_416, N.add, ref S[674], E_14((Val)(0.74d), (Val)(0.62d), (Val)(0.2d), Val.Null, 22d, 2d), 12073488d, J.A(0d, 2.8d, 1.02d));
{ double i_417 = 0d;
for (; (i_417 < 22d); i_417++) { { _ = J.M(g_416, N.add, ref S[675], E_14((Val)((0.1d + (0.1d * R_11(i_417)))), (Val)((0.08d + (0.08d * R_11(i_417)))), (Val)(0.12d), Val.Null, 10d, 2d), J.At(J.A(16742942d, 16757575d, 14174738d, 3807760d), (i_417 % 4d)), J.A(((R_11((i_417 + 50d)) - 0.5d) * 1.3d), (2.25d + (R_11((i_417 + 80d)) * 0.45d)), (1.2d + (0.1d * R_11(i_417)))));
} } }
return default(Val);
}))).Add(J.A("door", "body", J.A((-0.8d), 2.85d, 1.46d), "m", J.F2((_93, s_418, m_419) => { { double i_420 = (-2d);
for (; (i_420 < 3d); i_420++) { { _ = J.M(m_419, N.add, ref S[676], T_15(J.A(J.A((i_420 * 0.27d), 2.2d, 1.48d), J.A((i_420 * 0.27d), (3.55d - (Math.Abs(i_420) * 0.12d)), 1.48d)), J.A(0.055d, 0.055d), 8d, 6d, default(Val)), 4077626d);
} } }
{ Arr t54 = (kept249 ??= J.It(J.A(2.35d, 3.15d))); for (int it54 = 0; it54 < t54.n; it54++) { Val y_421 = t54.a[it54];
{ _ = J.M(m_419, N.add, ref S[677], T_15(J.A(J.A((-0.72d), y_421, 1.49d), J.A(0.72d, y_421, 1.49d)), J.A(0.06d, 0.06d), 8d, 6d, default(Val)), 4077626d);
} } }
_ = J.M(m_419, N.add, ref S[678], E_14((Val)(0.1d), (Val)(0.1d), (Val)(0.1d), Val.Null, 12d, 2d), 12088894d, J.A(0.62d, 2.75d, 1.58d));
return default(Val);
}))).Add(J.A("head", "body", J.A(0d, 4.35d, 0.6d), "sg", J.F3((_94, s_422, m_423, g_424) => { _ = J.M(s_422, N.add, ref S[679], E_14((Val)(0.52d), (Val)(0.6d), (Val)(0.5d), J.F2((_95, v_425, u_426) => { if ((((J.Yn(u_426, ref S[681]) > 0.1d) && (J.Yn(u_426, ref S[683]) < 0.45d)) && (J.Zn(u_426, ref S[685]) > 0.3d))) { _ = J.Set(v_425, N.z, ref S[687], (J.Zn(v_425, ref S[686]) + 0.1d));
}
if (((((J.Yn(u_426, ref S[689]) < 0.12d) && (J.Yn(u_426, ref S[691]) > (-0.12d))) && (Math.Abs(J.Xn(u_426, ref S[693])) > 0.15d)) && (J.Zn(u_426, ref S[695]) > 0.3d))) { _ = J.Set(v_425, N.z, ref S[697], (J.Zn(v_425, ref S[696]) - 0.12d));
}
return default(Val);
}), 40d, 3d), grad_12((Val)(6707280d), (Val)(11574924d), (-0.5d), (Val)(0.5d), default(Val)), J.A(0d, 4.72d, 0.75d));
_ = J.M(s_422, N.add, ref S[698], E_14((Val)(0.11d), (Val)(0.2d), (Val)(0.15d), Val.Null, 16d, 2.6d), 10127480d, J.A(0d, 4.66d, 1.28d), J.A((-0.2d), 0d, 0d));
_ = J.M(s_422, N.pair, ref S[699], J.F1((_96, e_427) => { _ = J.M(s_422, N.add, ref S[700], T_15(J.A(J.A((J.N(e_427) * 0.04d), 4.9d, 1.26d), J.A((J.N(e_427) * 0.24d), 4.97d, 1.24d), J.A((J.N(e_427) * 0.48d), 4.8d, 1.02d)), J.A(0.06d, 0.1d, 0.05d), 10d, 12d, default(Val)), 3813420d);
_ = J.M(g_424, N.add, ref S[701], E_14((Val)(0.09d), (Val)(0.04d), (Val)(0.045d), Val.Null, 12d, 2d), 16752714d, J.A((J.N(e_427) * 0.2d), 4.77d, 1.18d));
return default(Val);
}));
{ double i_428 = 0d;
for (; (i_428 < 15d); i_428++) { { double u_429 = ((i_428 - 7d) / 7d);
double l_430 = ((0.75d + (0.5d * (1d - (u_429 * u_429)))) + (0.15d * R_11(i_428)));
_ = J.M(s_422, N.add, ref S[702], T_15(J.A(J.A((u_429 * 0.44d), (4.5d - ((0.06d * u_429) * u_429)), (1.2d - ((0.22d * u_429) * u_429))), J.A((u_429 * 0.52d), 4.25d, (1.36d - ((0.2d * u_429) * u_429))), J.A(((u_429 * 0.45d) + (0.06d * Lib.Sin((i_428 * 3d)))), (4.4d - l_430), (1.36d - ((0.1d * u_429) * u_429)))), J.A(0.1d, 0.12d, 0.03d), 9d, 12d, default(Val)), (J.T((i_428 % 3d)) ? 3682348d : 5916732d));
} } }
return default(Val);
}))).Add(arm_48((-1d))).Add(arm_48(1d)));
public static Val poseFurnace_51(Val f_431, Val dt_432) { Val q_433 = J.Get(J.Get(f_431, N.rig, ref S[703]), N.p, ref S[704]);
Val m_434 = J.Get(f_431, N.mode, ref S[705]);
Val a_435 = J.Get(f_431, N.att, ref S[706]);
double sp_436 = pace_26(f_431, dt_432);
double w_437 = (J.Gn(f_431, N.stepT, ref S[707]) * 0.75d);
double run_438 = Lib.Min(1d, (sp_436 / 2.4d));
double k_439 = Lib.Min(1d, (J.N(dt_432) * 7d));
double fast_440 = 0.45d;
Val R0_441 = ((J.Gn(f_431, N.armK, ref S[709]) > 0d) ? J.Get(q_433, N.armR, ref S[710]) : J.Get(q_433, N.armL, ref S[711]));
Val L0_442 = ((J.Gn(f_431, N.armK, ref S[713]) > 0d) ? J.Get(q_433, N.armL, ref S[714]) : J.Get(q_433, N.armR, ref S[715]));
double lean_443 = 0d;
double tw_444 = 0d;
double y_445 = 0d;
double nod_446 = 0d;
double st_447 = ((Lib.Sin(w_437) * 0.5d) * run_438);
bool sit_448 = ((J.Eq(m_434, (Val)("sit")) || J.Eq(m_434, (Val)("calm"))) || J.Eq(m_434, (Val)("kneel")));
_ = ease_27(J.Get(q_433, N.legL, ref S[716]), (sit_448 ? (-1.35d) : st_447), 0d, 0d, k_439);
_ = ease_27(J.Get(q_433, N.legR, ref S[717]), (sit_448 ? (-1.35d) : (-st_447)), 0d, 0d, k_439);
if ((J.Eq(m_434, (Val)("tell")) && J.Eq(a_435, (Val)("fist")))) { _ = ease_27(R0_441, (-2.75d), 0d, (J.Gn(f_431, N.armK, ref S[718]) * 0.15d), k_439);
_ = ease_27(L0_442, 0.35d, 0d, 0d, k_439);
_ = (lean_443 = (-0.14d));
_ = (tw_444 = ((-J.Gn(f_431, N.armK, ref S[719])) * 0.4d));
} else if ((J.Eq(m_434, (Val)("hit")) && J.Eq(a_435, (Val)("fist")))) { _ = ease_27(R0_441, (-0.95d), ((-J.Gn(f_431, N.armK, ref S[720])) * 0.25d), 0d, fast_440);
_ = (lean_443 = 0.34d);
_ = (tw_444 = (J.Gn(f_431, N.armK, ref S[721]) * 0.4d));
_ = (y_445 = (-0.15d));
} else if ((J.Eq(m_434, (Val)("tell")) && J.Eq(a_435, (Val)("both")))) { _ = ease_27(J.Get(q_433, N.armL, ref S[722]), (-2.85d), 0d, 0.1d, k_439);
_ = ease_27(J.Get(q_433, N.armR, ref S[723]), (-2.85d), 0d, (-0.1d), k_439);
_ = (lean_443 = (-0.22d));
} else if ((J.Eq(m_434, (Val)("hit")) && J.Eq(a_435, (Val)("both")))) { _ = ease_27(J.Get(q_433, N.armL, ref S[724]), (-0.95d), 0.15d, 0d, fast_440);
_ = ease_27(J.Get(q_433, N.armR, ref S[725]), (-0.95d), (-0.15d), 0d, fast_440);
_ = (lean_443 = 0.42d);
_ = (y_445 = (-0.25d));
} else if ((J.Eq(m_434, (Val)("tell")) && J.Eq(a_435, (Val)("rush")))) { _ = ease_27(J.Get(q_433, N.armL, ref S[726]), 0.7d, 0d, 0.3d, k_439);
_ = ease_27(J.Get(q_433, N.armR, ref S[727]), 0.7d, 0d, (-0.3d), k_439);
_ = (lean_443 = 0.5d);
_ = (y_445 = (-0.3d));
_ = (nod_446 = (-0.35d));
} else if (J.Eq(m_434, (Val)("rush"))) { _ = ease_27(J.Get(q_433, N.armL, ref S[728]), ((-0.7d) + (Lib.Sin((w_437 * 2d)) * 0.5d)), 0d, 0.35d, fast_440);
_ = ease_27(J.Get(q_433, N.armR, ref S[729]), ((-0.7d) - (Lib.Sin((w_437 * 2d)) * 0.5d)), 0d, (-0.35d), fast_440);
_ = (lean_443 = 0.5d);
_ = (nod_446 = (-0.35d));
} else if ((J.Eq(m_434, (Val)("tell")) && J.Eq(a_435, (Val)("coals")))) { _ = ease_27(J.Get(q_433, N.armL, ref S[730]), 0.5d, 0d, (-0.55d), k_439);
_ = ease_27(J.Get(q_433, N.armR, ref S[731]), 0.5d, 0d, 0.55d, k_439);
_ = (lean_443 = (-0.2d));
_ = (nod_446 = (-0.3d));
} else if (J.Eq(m_434, (Val)("spit"))) { _ = ease_27(J.Get(q_433, N.armL, ref S[732]), 0.6d, 0d, (-0.6d), k_439);
_ = ease_27(J.Get(q_433, N.armR, ref S[733]), 0.6d, 0d, 0.6d, k_439);
_ = (lean_443 = (0.18d + (Lib.Sin((J.N(J.Get(f_431, N.t, ref S[734])) * 30d)) * 0.02d)));
_ = (nod_446 = 0.1d);
} else if ((J.Eq(m_434, (Val)("tell")) || J.Eq(m_434, (Val)("rain")))) { _ = ease_27(J.Get(q_433, N.armL, ref S[735]), (-0.4d), 0d, (-0.9d), k_439);
_ = ease_27(J.Get(q_433, N.armR, ref S[736]), (-0.4d), 0d, 0.9d, k_439);
_ = (lean_443 = (0.1d + (Lib.Sin((J.N(J.Get(f_431, N.t, ref S[737])) * 28d)) * 0.05d)));
_ = (nod_446 = (-0.3d));
} else if (J.Eq(m_434, (Val)("down"))) { _ = ease_27(J.Get(q_433, N.armL, ref S[738]), (-0.35d), 0d, (-0.15d), k_439);
_ = ease_27(J.Get(q_433, N.armR, ref S[739]), (-0.35d), 0d, 0.15d, k_439);
_ = (lean_443 = (0.3d + (Lib.Sin((J.N(J.Get(f_431, N.t, ref S[740])) * 5d)) * 0.05d)));
_ = (y_445 = (-0.5d));
_ = (nod_446 = (0.3d + (Lib.Sin((J.N(J.Get(f_431, N.t, ref S[741])) * 5d)) * 0.12d)));
if ((Lib.Random() < (J.N(dt_432) * 12d))) { _ = stars_28(f_431, 5.4d, 1.2d);
}
} else if (J.Eq(m_434, (Val)("kneel"))) { _ = ease_27(J.Get(q_433, N.armL, ref S[742]), (-0.5d), 0d, 0d, k_439);
_ = ease_27(J.Get(q_433, N.armR, ref S[743]), (-0.5d), 0d, 0d, k_439);
_ = (lean_443 = (0.22d + (Lib.Sin((J.N(J.Get(f_431, N.t, ref S[744])) * 1.6d)) * 0.03d)));
_ = (y_445 = (-0.95d));
_ = (nod_446 = 0.4d);
} else if ((J.Eq(m_434, (Val)("sit")) || J.Eq(m_434, (Val)("calm")))) { _ = ease_27(J.Get(q_433, N.armL, ref S[745]), (-0.75d), 0d, 0.25d, k_439);
_ = ease_27(J.Get(q_433, N.armR, ref S[746]), (-0.75d), 0d, (-0.25d), k_439);
_ = (lean_443 = (Lib.Sin((J.N(J.Get(f_431, N.t, ref S[747])) * 1.2d)) * 0.02d));
_ = (y_445 = (-0.95d));
_ = (nod_446 = (J.Eq(m_434, (Val)("sit")) ? 0.35d : (0.05d + (Lib.Sin((J.N(J.Get(f_431, N.t, ref S[748])) * 0.7d)) * 0.08d))));
_ = (tw_444 = (J.Eq(m_434, (Val)("calm")) ? (Lib.Sin((J.N(J.Get(f_431, N.t, ref S[749])) * 0.4d)) * 0.06d) : 0d));
} else if (J.Eq(m_434, (Val)("wake"))) { _ = ease_27(J.Get(q_433, N.armL, ref S[750]), (-1.2d), 0d, (-0.9d), k_439);
_ = ease_27(J.Get(q_433, N.armR, ref S[751]), (-1.2d), 0d, 0.9d, k_439);
_ = (lean_443 = (-0.25d));
_ = (nod_446 = ((-0.4d) + (Lib.Sin((J.N(J.Get(f_431, N.t, ref S[752])) * 40d)) * 0.05d)));
} else { _ = ease_27(J.Get(q_433, N.armL, ref S[753]), ((-st_447) * 0.6d), 0d, (-0.08d), k_439);
_ = ease_27(J.Get(q_433, N.armR, ref S[754]), (st_447 * 0.6d), 0d, 0.08d, k_439);
_ = (lean_443 = 0.05d);
_ = (y_445 = ((Math.Abs(Lib.Cos(w_437)) * 0.1d) * run_438));
_ = J.Set(J.Get(J.Get(q_433, N.body, ref S[757]), N.rotation, ref S[758]), N.z, ref S[759], ((Lib.Sin(w_437) * 0.06d) * run_438));
}












_ = J.Set(J.Tmp(out Val t56, J.Get(J.Get(q_433, N.body, ref S[760]), N.rotation, ref S[761])), N.x, ref S[766], (J.Xn(t56, ref S[762]) + ((lean_443 - J.Xn(J.Get(J.Get(q_433, N.body, ref S[763]), N.rotation, ref S[764]), ref S[765])) * (J.Eq(m_434, (Val)("hit")) ? 0.4d : k_439))));
_ = J.Set(J.Tmp(out Val t57, J.Get(J.Get(q_433, N.body, ref S[767]), N.rotation, ref S[768])), N.y, ref S[773], (J.Yn(t57, ref S[769]) + ((tw_444 - J.Yn(J.Get(J.Get(q_433, N.body, ref S[770]), N.rotation, ref S[771]), ref S[772])) * (J.Eq(m_434, (Val)("hit")) ? 0.4d : k_439))));
_ = J.Set(J.Tmp(out Val t58, J.Get(J.Get(q_433, N.head, ref S[774]), N.rotation, ref S[775])), N.x, ref S[783], (J.Xn(t58, ref S[776]) + (((nod_446 - (J.Xn(J.Get(J.Get(q_433, N.body, ref S[777]), N.rotation, ref S[778]), ref S[779]) * 0.5d)) - J.Xn(J.Get(J.Get(q_433, N.head, ref S[780]), N.rotation, ref S[781]), ref S[782])) * k_439)));
if ((J.Gn(f_431, N.hitT, ref S[785]) > 0.1d)) { _ = J.Set(J.Tmp(out Val t59, J.Get(J.Get(q_433, N.head, ref S[786]), N.rotation, ref S[787])), N.x, ref S[789], (J.Xn(t59, ref S[788]) - 0.08d));
}
_ = J.Set(f_431, N.doorK, ref S[793], (J.Gn(f_431, N.doorK, ref S[790]) + (((J.T(out double t60, J.Gn(f_431, N.doorWant, ref S[791])) ? t60 : 0d) - J.Gn(f_431, N.doorK, ref S[792])) * Lib.Min(1d, (J.N(dt_432) * 9d)))));
_ = J.Set(J.Get(J.Get(q_433, N.door, ref S[797]), N.rotation, ref S[798]), N.y, ref S[799], ((-J.Gn(f_431, N.doorK, ref S[796])) * 2.1d));
double g_449 = (J.N(J.Get(f_431, N.glow, ref S[800])) * (0.9d + ((0.1d * Lib.Sin((J.N(J.Get(f_431, N.t, ref S[801])) * 13d))) * Lib.Sin((J.N(J.Get(f_431, N.t, ref S[802])) * 7d)))));
Val c_450 = J.Get(J.At(J.Get(J.Get(f_431, N.rig, ref S[803]), N.mats, ref S[804]), 2d), N.color, ref S[805]);
_ = J.M(c_450, N.setRGB, ref S[806], g_449, g_449, g_449);
_ = J.M(J.Get(J.Get(q_433, N.coals, ref S[807]), N.scale, ref S[808]), N.setScalar, ref S[809], (0.96d + (0.04d * Lib.Sin((J.N(J.Get(f_431, N.t, ref S[810])) * 9d)))));
_ = J.Set(f_431, N.yOff, ref S[813], ((J.T(out double t62, J.Gn(f_431, N.yOff, ref S[811])) ? t62 : 0d) + ((y_445 - (J.T(out double t63, J.Gn(f_431, N.yOff, ref S[812])) ? t63 : 0d)) * k_439)));
_ = J.M(J.Get(J.Get(f_431, N.obj, ref S[814]), N.position, ref S[815]), N.set, ref S[816], J.X(J.Get(f_431, N.pos, ref S[817]), ref S[818]), (J.Yn(J.Get(f_431, N.pos, ref S[819]), ref S[820]) + (J.Gn(f_431, N.yOff, ref S[821]) * J.Yn(J.Get(J.Get(f_431, N.obj, ref S[822]), N.scale, ref S[823]), ref S[824]))), J.Z(J.Get(f_431, N.pos, ref S[825]), ref S[826]));
_ = J.M(J.Get(f_431, N.rig, ref S[827]), N.tint, ref S[828], f_431, (J.Eq(m_434, (Val)("tell")) ? 0.7d : 0d));
return default(Val);
}
}
}

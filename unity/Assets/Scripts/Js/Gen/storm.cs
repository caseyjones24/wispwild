// Written by unity/tools/translate from src/storm.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_storm {
static readonly Site[] S = new Site[751];
static readonly Lit L0 = new Lit(N.x, N.z, N.h);
static readonly Lit L1 = new Lit(N.color, N.flatShading);
static readonly Lit L2 = new Lit(N.color, N.emissive);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L5 = new Lit(N.i, N.pos, N.top, N.g, N.glow, N.lit, N.ball, N.radius);
static readonly Lit L6 = new Lit(N.color);
static readonly Lit L7 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vx, N.vz, N.cloud);
static readonly Lit L8 = new Lit(N.i, N.home, N.pos, N.vel, N.alt, N.rest, N.g, N.plat, N.spark, N.wet, N.thunder, N.strikeT, N.bolt, N.idle);
static readonly Lit L9 = new Lit(N.x, N.z);
static readonly Lit L10 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L11 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L12 = new Lit(N.x, N.z, N.top, N.bottom, N.vx, N.vz, N.vy);
static readonly Lit L13 = new Lit(N.x, N.y, N.z);
static readonly Lit L14 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L15 = new Lit(N.color, N.life, N.size);
public static Val v3_22;
public static double THUNDER_SECS_23;
public static double RISE_24;
public static double SINK_25;
public static double LIFT_H_26;
public static double BOUND_27;
public static double STRIKE_EVERY_28;
public static Val RODS_29;
public static Val BOWLS_30;
public static Val CLOUDS_31;
public static readonly Cls Storm_32 = new Cls("Storm");
static Arr kept169;
internal static bool begun;
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_flora.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_levels.Init();
M_quests.Init();
Main();
}
static Val Main() { Val self = default(Val);
v3_22 = (Val)new Three.Vector3();
THUNDER_SECS_23 = 45d;
RISE_24 = 3.2d;
SINK_25 = 0.6d;
LIFT_H_26 = 24d;
BOUND_27 = 135d;
STRIKE_EVERY_28 = 2.6d;
RODS_29 = J.A(J.O(L0, 24d, 10d, 7d), J.O(L0, 0d, (-30d), 16d), Val.Null);
BOWLS_30 = J.A(J.A(13d, 16d), J.A(0d, (-19d)), J.A((-30d), 4d));
CLOUDS_31 = J.A(J.A(6d, 22d), J.A((-8d), (-12d)), J.A((-24d), 14d), J.A(18d, (-8d)), J.A((-14d), 28d));
Storm_32.Setup(default(Val));
Storm_32.ctor = (Fn)J.F1(Storm_32_ctor).o;
Storm_32.Method(N.lights, J.F0(Storm_32_lights));
Storm_32.Method(N.restore, J.F0(Storm_32_restore));
Storm_32.Method(N.cloudAt, J.F2(Storm_32_cloudAt));
Storm_32.Method(N.strikeRod, J.F2(Storm_32_strikeRod));
Storm_32.Method(N.zap, J.F2(Storm_32_zap));
Storm_32.Method(N.fireAt, J.F2(Storm_32_fireAt));
Storm_32.Method(N.waterAt, J.F2(Storm_32_waterAt));
Storm_32.Method(N.gust, J.F2(Storm_32_gust));
Storm_32.Method(N.targets, J.F3(Storm_32_targets));
Storm_32.Method(N.solidHit, J.F1(Storm_32_solidHit));
Storm_32.Method(N.interact, J.F0(Storm_32_interact));
Storm_32.Method(N.update, J.F1(Storm_32_update));
return default(Val);
}
public static Val Storm_32_ctor(Val self, Val G_34) { Val s_35 = default(Val);
Val slate_40 = default(Val);
Val slateD_41 = default(Val);
Val copper_42 = default(Val);
Val isle_43 = default(Val);
Val puff_44 = default(Val);
Val R_45 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_34);
s_35 = J.Get(G_34, N.scene, ref S[1]);
Val st_36 = J.Get(G_34, N.state, ref S[2]);
_ = J.Set(st_36, N.storm, ref S[4], (J.T(out Val t1, J.Get(st_36, N.storm, ref S[3])) ? t1 : (Val)J.O0()));
Val S_37 = J.Get(st_36, N.storm, ref S[5]);
_ = J.Set(S_37, N.rods, ref S[7], (J.T(out Val t2, J.Get(S_37, N.rods, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(S_37, N.fires, ref S[9], (J.T(out Val t3, J.Get(S_37, N.fires, ref S[8])) ? t3 : J.A(0d, 0d, 0d)));
Val I_38 = J.Set(self, N.isl, ref S[12], J.M(M_world.ISLANDS_116, N.find, ref S[10], J.F1((_2, i_50) => (Val)(J.Eq(J.Get(i_50, N.id, ref S[11]), (Val)("storm"))))));
_ = J.Set(self, N.cy, ref S[14], J.Get(I_38, N.cy, ref S[13]));
_ = J.Set(self, N.C, ref S[15], M_world.P_134((Val)("storm"), 0d, 0d, 0d));
Val lv_39(Val o_51) { _ = J.Set(J.Get(o_51, N.userData, ref S[17]), N.level, ref S[18], "storm");
_ = J.M(s_35, N.add, ref S[19], o_51);
return o_51;
}
slate_40 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 6975616d, true)));
slateD_41 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 4870240d, true)));
copper_42 = (Val)new Three.MeshLambertMaterial(J.O(L2, 12614216d, 2757640d));
isle_43 = J.M(M_world.ISLANDS_116, N.find, ref S[20], J.F1((_4, i_52) => (Val)(J.Eq(J.Get(i_52, N.id, ref S[21]), (Val)("stormW")))));
_ = J.Set(self, N.rods, ref S[75], J.M(RODS_29, N.map, ref S[22], J.F2((_5, d_53, i_54) => { Val base_55 = default(Val);
if (J.T(d_53)) { Val p_60 = M_world.P_134((Val)("storm"), J.Xn(d_53, ref S[23]), J.Zn(d_53, ref S[24]), 0d);
double r_61 = (J.T(i_54) ? 5.5d : 3.2d);
_ = (base_55 = J.M(p_60, N.clone, ref S[25]));
_ = J.Set(J.Tmp(out Val t5, base_55), N.y, ref S[28], J.Add(J.Y(t5, ref S[26]), J.Get(d_53, N.h, ref S[27])));
Val m_62 = lv_39((Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_61, (r_61 * 1.25d), J.Add(J.Get(d_53, N.h, ref S[29]), (Val)(3d)), 9d), (J.T(i_54) ? slateD_41 : slate_40)));
_ = J.M(J.M(J.Get(m_62, N.position, ref S[30]), N.copy, ref S[31], p_60), N.setY, ref S[32], (J.Yn(p_60, ref S[33]) + ((J.N(J.Get(d_53, N.h, ref S[34])) - 3d) / 2d)));
_ = J.M(J.Get(G_34, N.platforms, ref S[35]), N.push, ref S[36], J.O(L3, J.X(p_60, ref S[37]), J.Z(p_60, ref S[38]), r_61, J.Y(base_55, ref S[39]), (J.Yn(p_60, ref S[40]) - 3d), true));
} else { _ = (base_55 = (Val)new Three.Vector3(J.Get(isle_43, N.cx, ref S[41]), 0d, J.Get(isle_43, N.cz, ref S[42])));
_ = J.Set(base_55, N.y, ref S[46], M_world.groundAt_132(J.Xn(base_55, ref S[43]), J.Zn(base_55, ref S[44]), (J.Gn(isle_43, N.cy, ref S[45]) + 10d)));
}
Val g_56 = lv_39((Val)new Three.Group());
_ = J.M(J.Get(g_56, N.position, ref S[47]), N.copy, ref S[48], base_55);
Val pole_57 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.12d, 0.2d, 4.2d, 6d), copper_42);
_ = J.Set(J.Get(pole_57, N.position, ref S[50]), N.y, ref S[51], 2.1d);
_ = J.M(g_56, N.add, ref S[52], pole_57);
Val ball_58 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.42d, 12d, 8d), copper_42);
_ = J.Set(J.Get(ball_58, N.position, ref S[54]), N.y, ref S[55], 4.3d);
_ = J.M(g_56, N.add, ref S[56], ball_58);
{ Arr t9 = (kept169 ??= J.It(J.A(0d, 1d, 2d))); for (int it9 = 0; it9 < t9.n; it9++) { Val k_63 = t9.a[it9];
{ Val fin_64 = (Val)new Three.Mesh((Val)new Three.BoxGeometry((1.2d - (J.N(k_63) * 0.3d)), 0.08d, 0.08d), copper_42);
_ = J.Set(J.Get(fin_64, N.position, ref S[58]), N.y, ref S[59], (1.4d + (J.N(k_63) * 0.9d)));
_ = J.Set(J.Get(fin_64, N.rotation, ref S[61]), N.y, ref S[62], k_63);
_ = J.M(g_56, N.add, ref S[63], fin_64);
} } }
Val glow_59 = M_fx.glowSprite_24((Val)(12572927d), 0.01d, 0.95d);
_ = J.Set(J.Get(glow_59, N.position, ref S[65]), N.y, ref S[66], 4.3d);
_ = J.M(g_56, N.add, ref S[67], glow_59);
_ = J.M(M_world.colliders_141, N.push, ref S[68], J.O(L4, J.X(base_55, ref S[69]), J.Z(base_55, ref S[70]), 0.5d, (J.Yn(base_55, ref S[71]) + 4.4d)));
return J.O(L5, i_54, base_55, J.M(J.M(base_55, N.clone, ref S[72]), N.setY, ref S[73], (J.Yn(base_55, ref S[74]) + 4.4d)), g_56, glow_59, false, ball_58, 0d);
})));
_ = J.Set(self, N.bowls, ref S[84], J.M(BOWLS_30, N.map, ref S[76], J.F2((_6, p6_0, i_67) => { Val lx_65 = J.At(p6_0, 0d);
Val lz_66 = J.At(p6_0, 1d);
Val p_68 = M_world.P_134((Val)("storm"), J.N(lx_65), J.N(lz_66), 0d);
Val b_69 = J.New((Val)M_entities.Brazier_49, ("storm" + J.S(i_67)), p_68, s_35);
_ = J.Set(J.Get(J.Get(b_69, N.obj, ref S[79]), N.userData, ref S[80]), N.level, ref S[81], "storm");
_ = J.Set(b_69, N.isle, ref S[82], "storm");
_ = J.Set(b_69, N.si, ref S[83], i_67);
return b_69;
})));
_ = J.Set(self, N.cloudM, ref S[85], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L6, 15922426d))));
_ = J.Set(self, N.darkM, ref S[86], (Val)new Three.MeshLambertMaterial(J.O(L2, 4869734d, 1316912d)));
puff_44 = (Val)new Three.IcosahedronGeometry(1d, 2d);
R_45 = mulberry_33(1616d);
_ = J.Set(self, N.clouds, ref S[112], J.M(CLOUDS_31, N.map, ref S[87], J.F2((_7, p7_0, i_72) => { Val lx_70 = J.At(p7_0, 0d);
Val lz_71 = J.At(p7_0, 1d);
Val p_73 = M_world.P_134((Val)("storm"), J.N(lx_70), J.N(lz_71), 0d);
_ = J.Set(p_73, N.y, ref S[89], (J.Yn(p_73, ref S[88]) + 2.4d));
Val g_74 = lv_39((Val)new Three.Group());
_ = J.M(J.Get(g_74, N.position, ref S[90]), N.copy, ref S[91], p_73);
{ double k_77 = 0d;
for (; (k_77 < 7d); k_77++) { { Val m_78 = (Val)new Three.Mesh(puff_44, J.Get(self, N.cloudM, ref S[92]));
double a_79 = ((k_77 / 7d) * 6.283d);
double d_80 = (J.T(k_77) ? (1.5d + (J.N(J.C(R_45)) * 0.6d)) : 0d);
_ = J.M(J.Get(m_78, N.position, ref S[93]), N.set, ref S[94], (Lib.Cos(a_79) * d_80), ((J.N(J.C(R_45)) - 0.3d) * 0.5d), (Lib.Sin(a_79) * d_80));
_ = J.M(J.Get(m_78, N.scale, ref S[95]), N.set, ref S[96], (1.5d + (J.N(J.C(R_45)) * 0.6d)), (0.8d + (J.N(J.C(R_45)) * 0.4d)), (1.5d + (J.N(J.C(R_45)) * 0.6d)));
_ = J.M(g_74, N.add, ref S[97], m_78);
} } }
Val spark_75 = M_fx.glowSprite_24((Val)(12572927d), 0.01d, 0.9d);
_ = J.Set(J.Get(spark_75, N.position, ref S[99]), N.y, ref S[100], (-0.6d));
_ = J.M(g_74, N.add, ref S[101], spark_75);
Val plat_76 = J.O(L7, J.X(p_73, ref S[102]), J.Z(p_73, ref S[103]), 2.7d, (J.Yn(p_73, ref S[104]) + 0.7d), (J.Yn(p_73, ref S[105]) + 0.3d), true, 0d, 0d, true);
_ = J.M(J.Get(G_34, N.platforms, ref S[106]), N.push, ref S[107], plat_76);
return J.O(L8, i_72, J.M(p_73, N.clone, ref S[108]), J.M(p_73, N.clone, ref S[109]), (Val)new Three.Vector3(), J.Y(p_73, ref S[110]), J.Y(p_73, ref S[111]), g_74, plat_76, spark_75, 0d, 0d, 1d, Val.Null, 0d);
})));
_ = J.Set(self, N.boltGeo, ref S[113], (Val)new Three.BufferGeometry());
_ = J.M(J.Get(self, N.boltGeo, ref S[114]), N.setAttribute, ref S[115], "position", (Val)new Three.BufferAttribute(Lib.New_Float32Array((3d * 9d)), 3d));
_ = J.Set(self, N.bolt, ref S[117], lv_39((Val)new Three.Line(J.Get(self, N.boltGeo, ref S[116]), (Val)new Three.LineBasicMaterial(J.O(L6, 15660287d)))));
_ = J.Set(J.Get(self, N.bolt, ref S[119]), N.visible, ref S[120], false);
_ = J.Set(J.Get(self, N.bolt, ref S[122]), N.frustumCulled, ref S[123], false);
_ = J.Set(self, N.boltT, ref S[124], 0d);
_ = J.Set(self, N.heart, ref S[125], J.New((Val)M_entities.Heart_88, M_world.P_134((Val)("storm"), 0d, 0d, 0d), s_35, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[126]), N.mat, ref S[127]), N.color, ref S[128]), N.setHex, ref S[129], 10139903d);
Val trunk_46 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 5917248d, true)));
Val needle_47 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 3824208d, true)));
Val pines_48 = J.A();
{ double i_81 = 0d;
for (; (i_81 < 34d); i_81++) { { double lx_84 = default(double);
double lz_85 = default(double);
double a_82 = (J.N(J.C(R_45)) * 6.283d);
double dd_83 = (9d + (J.N(J.C(R_45)) * 33d));
lx_84 = (Lib.Cos(a_82) * dd_83);
lz_85 = (Lib.Sin(a_82) * dd_83);
if ((J.T(J.M((Val)J.A0().AddAll(J.M(RODS_29, N.filter, ref S[130], Lib.g_Boolean)).AddAll(J.M(BOWLS_30, N.map, ref S[131], J.F1((_8, p8_0) => { Val x_88 = J.At(p8_0, 0d);
Val z_89 = J.At(p8_0, 1d);
return J.O(L9, x_88, z_89); }))).AddAll(J.M(CLOUDS_31, N.map, ref S[132], J.F1((_9, p9_0) => { Val x_90 = J.At(p9_0, 0d);
Val z_91 = J.At(p9_0, 1d);
return J.O(L9, x_90, z_91); }))), N.some, ref S[133], J.F1((_10, q_92) => (Val)((Lib.Hypot((lx_84 - J.Xn(q_92, ref S[136])), (lz_85 - J.Zn(q_92, ref S[137]))) < 7d))))) || ((Math.Abs(lx_84) < 4d) && (lz_85 > 4d)))) { continue;
}
Val p_86 = M_world.P_134((Val)("storm"), lx_84, lz_85, 0d);
Val g_87 = lv_39((Val)new Three.Group());
_ = J.M(J.Get(g_87, N.position, ref S[138]), N.copy, ref S[139], p_86);
_ = J.Set(J.Get(g_87, N.rotation, ref S[141]), N.z, ref S[142], (-0.22d));
_ = J.Set(J.Get(g_87, N.rotation, ref S[144]), N.y, ref S[145], 0.4d);
if (J.T((i_81 % 4d))) { double h_93 = (2.4d + (J.N(J.C(R_45)) * 2d));
_ = J.M(g_87, N.updateMatrix, ref S[146]);
_ = J.M(pines_48, N.push, ref S[147], J.M(J.M(J.Get(g_87, N.matrix, ref S[148]), N.clone, ref S[149]), N.scale, ref S[150], J.M((Val)new Three.Vector3(1d, 1d, 1d), N.multiplyScalar, ref S[151], ((h_93 * 0.55d) + 3.4d))));
_ = J.M(M_world.colliders_141, N.push, ref S[152], J.O(L4, J.X(p_86, ref S[153]), J.Z(p_86, ref S[154]), 0.5d, ((J.Yn(p_86, ref S[155]) + h_93) + 2d)));
} else { double h_94 = (1.6d + (J.N(J.C(R_45)) * 2.2d));
Val m_95 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.9d, h_94, 0.5d), slate_40);
_ = J.Set(J.Get(m_95, N.position, ref S[157]), N.y, ref S[158], (h_94 / 2d));
_ = J.M(g_87, N.add, ref S[159], m_95);
_ = J.Set(J.Get(g_87, N.rotation, ref S[161]), N.z, ref S[162], 0.1d);
_ = J.M(M_world.colliders_141, N.push, ref S[163], J.O(L4, J.X(p_86, ref S[164]), J.Z(p_86, ref S[165]), 0.6d, (J.Yn(p_86, ref S[166]) + h_94)));
}
} } }
{ Arr t21 = J.It(M_flora.plant_22(s_35, "pine", pines_48, J.A(4155996d, 4879462d, 3496014d), mulberry_33(5151d), (J.NN(out Val t22, J.Get(G_34, N.quality, ref S[167])) ? J.N(t22) : 1d), false)); for (int it21 = 0; it21 < t21.n; it21++) { Val m_96 = t21.a[it21];
{ _ = lv_39(m_96);
} } }
{ Val Q_97 = J.Get(G_34, N.quests, ref S[168]);
Val r_98 = J.At(J.Get(self, N.rods, ref S[169]), 1d);
Val p_99 = J.M(J.M(J.Get(r_98, N.pos, ref S[170]), N.clone, ref S[171]), N.add, ref S[172], (Val)new Three.Vector3(2.6d, 0d, 1.6d));
_ = J.SetK(J.Get(Q_97, N.blossoms, ref S[177]), "storm-mesa", J.New((Val)M_quests.Blossom_17, "storm-mesa", "storm", J.M(J.M(p_99, N.clone, ref S[174]), N.setY, ref S[175], (J.Yn(p_99, ref S[176]) + 1.3d)), s_35));
_ = J.M(J.Get(Q_97, N.summits, ref S[178]), N.push, ref S[179], J.New((Val)M_quests.Summit_26, "storm-mesa", p_99, 1.8d));
_ = J.Set(Q_97, N.all, ref S[181], Lib.Object_values(J.Get(Q_97, N.blossoms, ref S[180])));
}
Val foes_49 = J.M(J.A(J.A(16d, 26d, 0d), J.A((-18d), 20d, 0d), J.A(20d, (-20d), 1d), J.A((-22d), (-16d), 1d), J.A(0d, (-10d), 1d), J.A(30d, (-2d), 0d)), N.map, ref S[182], J.F1((_11, p11_0) => { Val x_100 = J.At(p11_0, 0d);
Val z_101 = J.At(p11_0, 1d);
Val k_102 = J.At(p11_0, 2d);
Val g_103 = (J.T(k_102) ? J.New((Val)M_entities.Gloomwing_78, M_world.P_134((Val)("storm"), J.N(x_100), J.N(z_101), 3d), s_35, "storm") : J.New((Val)M_entities.Gloomling_70, M_world.P_134((Val)("storm"), J.N(x_100), J.N(z_101), 0d), s_35, "storm"));
_ = J.Set(J.Get(J.Get(g_103, N.obj, ref S[185]), N.userData, ref S[186]), N.level, ref S[187], "storm");
return g_103;
}));
_ = J.MN(J.Get(G_34, N.gloomlings, ref S[188]), N.push, ref S[189], J.A0().AddAll(foes_49));
_ = J.Set(self, N.t, ref S[190], 0d);
return default(Val);
}
public static Val Storm_32_lights(Val self) { return J.Get(self, N.bowls, ref S[191]);
}
public static Val Storm_32_restore(Val self) { Val G_104 = default(Val);
Val S_105 = default(Val);
G_104 = J.Get(self, N.G, ref S[192]);
S_105 = J.Get(J.Get(G_104, N.state, ref S[193]), N.storm, ref S[194]);
_ = J.M(J.Get(self, N.bowls, ref S[195]), N.forEach, ref S[196], J.F2((_14, b_106, i_107) => { if (J.T(J.GetK(J.Get(S_105, N.fires, ref S[197]), i_107))) { _ = J.M(b_106, N.light, ref S[198], G_104, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.rods, ref S[199]), N.forEach, ref S[200], J.F2((_15, r_108, i_109) => { if (J.T(J.GetK(J.Get(S_105, N.rods, ref S[201]), i_109))) { _ = J.M(self, N.strikeRod, ref S[202], r_108, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[203]), N.setProgress, ref S[204], J.Len(J.M(J.Get(S_105, N.rods, ref S[205]), N.filter, ref S[206], Lib.g_Boolean)));
return default(Val);
}
public static Val Storm_32_cloudAt(Val self, Val pos_110, Val p16_1) { Val pad_111 = J.Def(p16_1) ? p16_1 : (Val)(0d);
return (J.T(out Val t25, J.M(J.Get(self, N.clouds, ref S[207]), N.find, ref S[208], J.F1((_17, c_112) => (Val)(((Lib.Hypot((J.Xn(pos_110, ref S[215]) - J.Xn(J.Get(c_112, N.pos, ref S[216]), ref S[217])), (J.Zn(pos_110, ref S[218]) - J.Zn(J.Get(c_112, N.pos, ref S[219]), ref S[220]))) < J.N(J.Add((Val)(2.8d), pad_111))) && (Math.Abs(((J.Yn(pos_110, ref S[224]) - J.Yn(J.Get(c_112, N.pos, ref S[225]), ref S[226])) - 0.3d)) < J.N(J.Add((Val)(1.6d), pad_111)))))))) ? t25 : Val.Null);
}
public static Val Storm_32_strikeRod(Val self, Val r_113, Val quiet_114) { Val G_115 = J.Get(self, N.G, ref S[227]);
Val S_116 = J.Get(J.Get(G_115, N.state, ref S[228]), N.storm, ref S[229]);
_ = J.Set(r_113, N.lit, ref S[230], true);
_ = J.Set(r_113, N.radius, ref S[231], 14d);
_ = J.Set(J.Get(r_113, N.ball, ref S[233]), N.material, ref S[234], (Val)new Three.MeshBasicMaterial(J.O(L6, 14674687d)));
_ = J.SetK(J.Get(S_116, N.rods, ref S[237]), J.Get(r_113, N.i, ref S[236]), 1d);
if (J.T(quiet_114)) { return default(Val);
}
double n_117 = J.Len(J.M(J.Get(S_116, N.rods, ref S[238]), N.filter, ref S[239], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[240]), N.setProgress, ref S[241], n_117);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_input.rumble_8(1d, 0.8d, 400d);
_ = M_fx.burst_22(J.Get(r_113, N.top, ref S[242]), J.O(L10, 70d, 12572927d, 8d, 1d, 0.5d, 3d));
if ((n_117 < 3d)) { _ = J.M(J.Get(G_115, N.ui, ref S[243]), N.banner, ref S[244], "a lightning rod wakes", string.Concat(J.S(n_117), " of 3"), "The storm listens");
_ = J.M(J.Get(G_115, N.ui, ref S[245]), N.objective, ref S[246], string.Concat("Strike the three lightning rods of Stormcrest &nbsp; ", J.S(n_117), " / 3"), 9d);
} else { _ = J.M(J.Get(G_115, N.ui, ref S[247]), N.banner, ref S[248], "all three ring", "The Storm Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_115, N.ui, ref S[249]), N.objective, ref S[250], "Wake the Storm Heart", 14d);
}
_ = J.M(G_115, N.save, ref S[251]);
return default(Val);
}
public static Val Storm_32_zap(Val self, Val from_118, Val to_119) { Val a_120 = J.Get(J.Get(J.Get(self, N.boltGeo, ref S[252]), N.attributes, ref S[253]), N.position, ref S[254]);
{ double k_121 = 0d;
for (; (k_121 < 9d); k_121++) { { double t_122 = (k_121 / 8d);
_ = J.M(v3_22, N.lerpVectors, ref S[255], from_118, to_119, t_122);
if ((J.T(k_121) && (k_121 < 8d))) { _ = J.Set(v3_22, N.x, ref S[257], (J.Xn(v3_22, ref S[256]) + ((Lib.Random() - 0.5d) * 1.4d)));
_ = J.Set(v3_22, N.z, ref S[259], (J.Zn(v3_22, ref S[258]) + ((Lib.Random() - 0.5d) * 1.4d)));
}
_ = J.M(a_120, N.setXYZ, ref S[260], k_121, J.X(v3_22, ref S[261]), J.Y(v3_22, ref S[262]), J.Z(v3_22, ref S[263]));
} } }
_ = J.Set(a_120, N.needsUpdate, ref S[264], true);
_ = J.Set(J.Get(self, N.bolt, ref S[266]), N.visible, ref S[267], true);
_ = J.Set(self, N.boltT, ref S[268], 0.25d);
_ = M_audio.sfx_20((Val)("thunder"), 0.7d);
_ = M_fx.burst_22(to_119, J.O(L10, 30d, 14674687d, 6d, 0.5d, 0.45d, 2d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[269]), N.ui, ref S[270]), N.flash, ref S[271], 0.18d, "#dfe6ff");
return default(Val);
}
public static Val Storm_32_fireAt(Val self, Val pos_123, Val r_124) { Val G_125 = J.Get(self, N.G, ref S[272]);
if (!J.Eq(J.Get(G_125, N.level, ref S[273]), (Val)("storm"))) { return (Val)(false);
}
bool hit_126 = false;
{ Arr t30 = J.It(J.Get(self, N.bowls, ref S[274])); for (int it30 = 0; it30 < t30.n; it30++) { Val b_128 = t30.a[it30];
{ if ((!J.T(J.Get(b_128, N.lit, ref S[275])) && (J.N(J.M(J.Get(b_128, N.top, ref S[278]), N.distanceTo, ref S[279], pos_123)) < J.N(J.Add(r_124, (Val)(1.6d)))))) { _ = J.M(b_128, N.light, ref S[280], G_125, true);
_ = J.Set(b_128, N.grow, ref S[281], 0d);
_ = M_fx.burst_22(J.Get(b_128, N.top, ref S[282]), J.O(L10, 50d, 16756832d, 8d, 1.2d, 0.5d, 3d));
_ = J.SetK(J.Get(J.Get(J.Get(G_125, N.state, ref S[287]), N.storm, ref S[288]), N.fires, ref S[289]), J.Get(b_128, N.si, ref S[286]), 1d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = J.M(G_125, N.save, ref S[290]);
_ = J.M(G_125, N.hintOnce, ref S[291], "storm-hot", "Hot air rises off the bowl. A cloud pushed over it will rise too.", 8d);
_ = (hit_126 = true);
}
} } }
Val c_127 = J.M(self, N.cloudAt, ref S[292], pos_123, (J.N(r_124) * 0.5d));
if (J.T(c_127)) { if ((J.Gn(c_127, N.thunder, ref S[294]) > 0d)) { _ = J.Set(c_127, N.thunder, ref S[295], 0d);
_ = J.Set(c_127, N.wet, ref S[296], 0d);
_ = M_audio.sfx_20((Val)("gust"), 1d);
}
_ = M_fx.burst_22(pos_123, J.O(L10, 24d, 16777215d, 4d, 0.8d, 0.6d, 2d));
_ = (hit_126 = true);
}
return (Val)(hit_126);
}
public static Val Storm_32_waterAt(Val self, Val pos_129, Val r_130) { Val G_131 = J.Get(self, N.G, ref S[297]);
if (!J.Eq(J.Get(G_131, N.level, ref S[298]), (Val)("storm"))) { return (Val)(false);
}
Val c_132 = J.M(self, N.cloudAt, ref S[299], pos_129, (J.N(r_130) * 0.5d));
if (!J.T(c_132)) { return (Val)(false);
}
_ = J.Set(c_132, N.wet, ref S[301], J.Add(J.Get(c_132, N.wet, ref S[300]), (Val)(1d)));
_ = M_fx.burst_22(pos_129, J.O(L11, 20d, 10143999d, 4d, 0.7d, 0.45d));
if ((J.N(J.Get(c_132, N.wet, ref S[303])) >= 3d)) { if ((J.Gn(c_132, N.thunder, ref S[305]) <= 0d)) { _ = M_audio.sfx_20((Val)("thunder"), 0.5d);
_ = J.M(G_131, N.hintOnce, ref S[306], "storm-thunder", "A thundercloud! It strikes whatever it passes over, lightning rods too.", 9d);
}
_ = J.Set(c_132, N.thunder, ref S[307], THUNDER_SECS_23);
_ = J.Set(c_132, N.strikeT, ref S[308], 1.5d);
} else { _ = J.M(G_131, N.hintOnce, ref S[309], "storm-wet", "The cloud swells. Soak it again.", 5d);
}
return (Val)(true);
}
public static Val Storm_32_gust(Val self, Val pl_133, Val f_134) { Val G_135 = J.Get(self, N.G, ref S[310]);
if (!J.Eq(J.Get(G_135, N.level, ref S[311]), (Val)("storm"))) { return default(Val);
}
{ Arr t32 = J.It(J.Get(self, N.clouds, ref S[312])); for (int it32 = 0; it32 < t32.n; it32++) { Val c_136 = t32.a[it32];
{ if (J.Eq(J.Get(pl_133, N.standingOn, ref S[313]), J.Get(c_136, N.plat, ref S[314]))) { _ = J.Set(J.Tmp(out Val t33, J.Get(c_136, N.vel, ref S[315])), N.x, ref S[318], (J.Xn(t33, ref S[316]) + (J.Xn(f_134, ref S[317]) * 7.5d)));
_ = J.Set(J.Tmp(out Val t34, J.Get(c_136, N.vel, ref S[319])), N.z, ref S[322], (J.Zn(t34, ref S[320]) + (J.Zn(f_134, ref S[321]) * 7.5d)));
_ = J.Set(c_136, N.idle, ref S[323], 0d);
_ = J.M(G_135, N.hintOnce, ref S[324], "storm-sail", "A gust from on top sails the cloud along.", 7d);
continue;
}
double dx_137 = (J.Xn(J.Get(c_136, N.pos, ref S[325]), ref S[326]) - J.Xn(J.Get(pl_133, N.pos, ref S[327]), ref S[328]));
double dz_138 = (J.Zn(J.Get(c_136, N.pos, ref S[329]), ref S[330]) - J.Zn(J.Get(pl_133, N.pos, ref S[331]), ref S[332]));
double d_139 = Lib.Hypot(dx_137, dz_138);
if ((((d_139 < 13d) && (Math.Abs((J.Yn(J.Get(c_136, N.pos, ref S[337]), ref S[338]) - J.Yn(J.Get(pl_133, N.pos, ref S[339]), ref S[340]))) < 18d)) && ((d_139 < 3d) || ((((dx_137 * J.Xn(f_134, ref S[343])) + (dz_138 * J.Zn(f_134, ref S[344]))) / d_139) > 0.55d)))) { _ = J.Set(J.Tmp(out Val t35, J.Get(c_136, N.vel, ref S[345])), N.x, ref S[348], (J.Xn(t35, ref S[346]) + (J.Xn(f_134, ref S[347]) * 6d)));
_ = J.Set(J.Tmp(out Val t36, J.Get(c_136, N.vel, ref S[349])), N.z, ref S[352], (J.Zn(t36, ref S[350]) + (J.Zn(f_134, ref S[351]) * 6d)));
_ = J.Set(c_136, N.idle, ref S[353], 0d);
}
} } }
return default(Val);
}
public static Val Storm_32_targets(Val self, Val consider_140, Val wantFire_141, Val wantWater_142) { Val G_143 = J.Get(self, N.G, ref S[354]);
if (!J.Eq(J.Get(G_143, N.level, ref S[355]), (Val)("storm"))) { return default(Val);
}
Val pl_144 = J.Get(G_143, N.player, ref S[356]);
if (J.T(wantFire_141)) { { Arr t37 = J.It(J.Get(self, N.bowls, ref S[357])); for (int it37 = 0; it37 < t37.n; it37++) { Val b_145 = t37.a[it37];
{ if (!J.T(J.Get(b_145, N.lit, ref S[358]))) { _ = J.C(consider_140, J.Get(b_145, N.top, ref S[359]), 0.3d);
}
} } }
}
if (J.T(wantWater_142)) { { Arr t38 = J.It(J.Get(self, N.clouds, ref S[360])); for (int it38 = 0; it38 < t38.n; it38++) { Val c_146 = t38.a[it38];
{ if ((!J.Eq(J.Get(pl_144, N.standingOn, ref S[361]), J.Get(c_146, N.plat, ref S[362])) && (J.Gn(c_146, N.thunder, ref S[364]) <= 0d))) { _ = J.C(consider_140, J.Get(c_146, N.pos, ref S[365]), 0.25d);
}
} } }
}
return default(Val);
}
public static Val Storm_32_solidHit(Val self, Val p_147) { return (Val)((J.Eq(J.Get(J.Get(self, N.G, ref S[366]), N.level, ref S[367]), (Val)("storm")) && !!J.T(J.M(self, N.cloudAt, ref S[368], p_147))));
}
public static Val Storm_32_interact(Val self) { return Val.Null;
}
public static Val Storm_32_update(Val self, Val dt_148) { Val pl_150 = default(Val);
Val G_149 = J.Get(self, N.G, ref S[369]);
_ = J.Set(self, N.t, ref S[371], J.Add(J.Get(self, N.t, ref S[370]), dt_148));
if (!J.Eq(J.Get(G_149, N.level, ref S[372]), (Val)("storm"))) { return default(Val);
}
pl_150 = J.Get(G_149, N.player, ref S[373]);
Val p_151 = J.Get(pl_150, N.pos, ref S[374]);
{ Arr t40 = J.It(J.Get(self, N.bowls, ref S[375])); for (int it40 = 0; it40 < t40.n; it40++) { Val b_152 = t40.a[it40];
{ _ = J.M(b_152, N.update, ref S[376], dt_148, G_149);
} } }
{ Arr t41 = J.It(J.Get(self, N.rods, ref S[377])); for (int it41 = 0; it41 < t41.n; it41++) { Val r_153 = t41.a[it41];
{ _ = J.M(J.Get(J.Get(r_153, N.glow, ref S[378]), N.scale, ref S[379]), N.setScalar, ref S[380], (J.T(J.Get(r_153, N.lit, ref S[381])) ? (4d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[382])) * 5d)), J.Get(r_153, N.i, ref S[383])))) * 0.6d)) : 0.01d));
} } }
if (((J.Gn(self, N.boltT, ref S[385]) > 0d) && (J.Set(self, N.boltT, ref S[389], (J.Gn(self, N.boltT, ref S[388]) - J.N(dt_148))) <= 0d))) { _ = J.Set(J.Get(self, N.bolt, ref S[391]), N.visible, ref S[392], false);
}
{ Arr t43 = J.It(J.Get(self, N.clouds, ref S[393])); for (int it43 = 0; it43 < t43.n; it43++) { Val c_154 = t43.a[it43];
{ bool dark_160 = default(bool);
Val hot_155 = J.M(J.Get(self, N.bowls, ref S[394]), N.find, ref S[395], J.F1((_27, b_161) => (J.T(out Val t44, J.Get(b_161, N.lit, ref S[396])) ? (Val)((Lib.Hypot((J.Xn(J.Get(c_154, N.pos, ref S[405]), ref S[406]) - J.Xn(J.Get(b_161, N.pos, ref S[407]), ref S[408])), (J.Zn(J.Get(c_154, N.pos, ref S[409]), ref S[410]) - J.Zn(J.Get(b_161, N.pos, ref S[411]), ref S[412]))) < 4d)) : t44)));
double floor_156 = Lib.Max((J.N(J.Get(c_154, N.rest, ref S[413])) - 0.5d), ((J.T(out double t45, M_world.groundAt_132(J.Xn(J.Get(c_154, N.pos, ref S[414]), ref S[415]), J.Zn(J.Get(c_154, N.pos, ref S[416]), ref S[417]), J.Yn(J.Get(c_154, N.pos, ref S[418]), ref S[419]))) ? t45 : (-1000000000d)) + 1.6d));
if (J.T(hot_155)) { double topY_162 = (J.Yn(J.Get(hot_155, N.pos, ref S[420]), ref S[421]) + LIFT_H_26);
_ = J.Set(c_154, N.alt, ref S[423], Lib.Min(topY_162, (J.Gn(c_154, N.alt, ref S[422]) + (RISE_24 * J.N(dt_148)))));
if ((J.Gn(c_154, N.alt, ref S[425]) < (topY_162 - 0.5d))) { double k_163 = Math.Exp(((-3d) * J.N(dt_148)));
_ = J.Set(J.Get(c_154, N.vel, ref S[433]), N.x, ref S[434], ((J.Xn(J.Get(c_154, N.vel, ref S[427]), ref S[428]) * k_163) + (((J.Xn(J.Get(hot_155, N.pos, ref S[429]), ref S[430]) - J.Xn(J.Get(c_154, N.pos, ref S[431]), ref S[432])) * 0.8d) * J.N(dt_148))));
_ = J.Set(J.Get(c_154, N.vel, ref S[442]), N.z, ref S[443], ((J.Zn(J.Get(c_154, N.vel, ref S[436]), ref S[437]) * k_163) + (((J.Zn(J.Get(hot_155, N.pos, ref S[438]), ref S[439]) - J.Zn(J.Get(c_154, N.pos, ref S[440]), ref S[441])) * 0.8d) * J.N(dt_148))));
}
} else { _ = J.Set(c_154, N.alt, ref S[445], Lib.Max(floor_156, (J.Gn(c_154, N.alt, ref S[444]) - (SINK_25 * J.N(dt_148)))));
}
_ = J.M(J.Get(c_154, N.vel, ref S[446]), N.multiplyScalar, ref S[447], Math.Exp(((-0.45d) * J.N(dt_148))));
double away_157 = Lib.Hypot((J.Xn(p_151, ref S[448]) - J.Xn(J.Get(c_154, N.pos, ref S[449]), ref S[450])), (J.Zn(p_151, ref S[451]) - J.Zn(J.Get(c_154, N.pos, ref S[452]), ref S[453])));
_ = J.Set(c_154, N.idle, ref S[455], J.Add(J.Get(c_154, N.idle, ref S[454]), dt_148));
if ((((J.N(J.Get(c_154, N.idle, ref S[457])) > 25d) && (away_157 > 40d)) && !J.T(hot_155))) { _ = J.M(J.M(v3_22, N.subVectors, ref S[458], J.Get(c_154, N.home, ref S[459]), J.Get(c_154, N.pos, ref S[460])), N.setY, ref S[461], 0d);
if ((J.N(J.M(v3_22, N.length, ref S[463])) > 2d)) { _ = J.M(v3_22, N.setLength, ref S[464], 1.5d);
_ = J.Set(J.Tmp(out Val t48, J.Get(c_154, N.vel, ref S[465])), N.x, ref S[470], (J.Xn(t48, ref S[466]) + ((J.Xn(v3_22, ref S[467]) - J.Xn(J.Get(c_154, N.vel, ref S[468]), ref S[469])) * J.N(dt_148))));
_ = J.Set(J.Tmp(out Val t49, J.Get(c_154, N.vel, ref S[471])), N.z, ref S[476], (J.Zn(t49, ref S[472]) + ((J.Zn(v3_22, ref S[473]) - J.Zn(J.Get(c_154, N.vel, ref S[474]), ref S[475])) * J.N(dt_148))));
}
}
double sp_158 = Lib.Hypot(J.Xn(J.Get(c_154, N.vel, ref S[477]), ref S[478]), J.Zn(J.Get(c_154, N.vel, ref S[479]), ref S[480]));
if ((sp_158 > 9d)) { _ = J.Set(J.Tmp(out Val t50, J.Get(c_154, N.vel, ref S[481])), N.x, ref S[483], (J.Xn(t50, ref S[482]) * (9d / sp_158)));
_ = J.Set(J.Tmp(out Val t51, J.Get(c_154, N.vel, ref S[484])), N.z, ref S[486], (J.Zn(t51, ref S[485]) * (9d / sp_158)));
}
_ = J.Set(J.Tmp(out Val t52, J.Get(c_154, N.pos, ref S[487])), N.x, ref S[491], (J.Xn(t52, ref S[488]) + (J.Xn(J.Get(c_154, N.vel, ref S[489]), ref S[490]) * J.N(dt_148))));
_ = J.Set(J.Tmp(out Val t53, J.Get(c_154, N.pos, ref S[492])), N.z, ref S[496], (J.Zn(t53, ref S[493]) + (J.Zn(J.Get(c_154, N.vel, ref S[494]), ref S[495]) * J.N(dt_148))));
{ double dx_164 = (J.Xn(J.Get(c_154, N.pos, ref S[497]), ref S[498]) - J.Xn(J.Get(self, N.C, ref S[499]), ref S[500]));
double dz_165 = (J.Zn(J.Get(c_154, N.pos, ref S[501]), ref S[502]) - J.Zn(J.Get(self, N.C, ref S[503]), ref S[504]));
double d_166 = Lib.Hypot(dx_164, dz_165);
if ((d_166 > BOUND_27)) { _ = J.Set(J.Get(c_154, N.pos, ref S[508]), N.x, ref S[509], (J.Xn(J.Get(self, N.C, ref S[506]), ref S[507]) + ((dx_164 / d_166) * BOUND_27)));
_ = J.Set(J.Get(c_154, N.pos, ref S[513]), N.z, ref S[514], (J.Zn(J.Get(self, N.C, ref S[511]), ref S[512]) + ((dz_165 / d_166) * BOUND_27)));
_ = J.Set(J.Tmp(out Val t56, J.Get(c_154, N.vel, ref S[515])), N.x, ref S[517], (J.Xn(t56, ref S[516]) - ((dx_164 / d_166) * 2d)));
_ = J.Set(J.Tmp(out Val t57, J.Get(c_154, N.vel, ref S[518])), N.z, ref S[520], (J.Zn(t57, ref S[519]) - ((dz_165 / d_166) * 2d)));
}
}
{ Arr t58 = J.It(J.M(J.Get(self, N.rods, ref S[521]), N.slice, ref S[522], 0d, 2d)); for (int it58 = 0; it58 < t58.n; it58++) { Val r_167 = t58.a[it58];
{ Val q_168 = J.Get(r_167, N.pos, ref S[523]);
double rr_169 = (J.T(J.Get(r_167, N.i, ref S[524])) ? 5.5d : 3.2d);
double dx_170 = (J.Xn(J.Get(c_154, N.pos, ref S[525]), ref S[526]) - J.Xn(q_168, ref S[527]));
double dz_171 = (J.Zn(J.Get(c_154, N.pos, ref S[528]), ref S[529]) - J.Zn(q_168, ref S[530]));
double d_172 = Lib.Hypot(dx_170, dz_171);
if (((d_172 < (rr_169 + 2.4d)) && (J.Gn(c_154, N.alt, ref S[533]) < (J.Yn(q_168, ref S[534]) + 0.4d)))) { _ = J.Set(J.Get(c_154, N.pos, ref S[537]), N.x, ref S[538], (J.Xn(q_168, ref S[536]) + ((dx_170 / (J.T(out double t60, d_172) ? t60 : 1d)) * (rr_169 + 2.4d))));
_ = J.Set(J.Get(c_154, N.pos, ref S[541]), N.z, ref S[542], (J.Zn(q_168, ref S[540]) + ((dz_171 / (J.T(out double t62, d_172) ? t62 : 1d)) * (rr_169 + 2.4d))));
_ = J.M(J.Get(c_154, N.vel, ref S[543]), N.multiplyScalar, ref S[544], 0.5d);
}
} } }
double dy_159 = (J.Gn(c_154, N.alt, ref S[545]) - J.Yn(J.Get(c_154, N.pos, ref S[546]), ref S[547]));
_ = J.Set(J.Get(c_154, N.pos, ref S[550]), N.y, ref S[551], J.Get(c_154, N.alt, ref S[549]));
_ = J.M(J.Get(J.Get(c_154, N.g, ref S[552]), N.position, ref S[553]), N.copy, ref S[554], J.Get(c_154, N.pos, ref S[555]));
_ = J.Set(J.Tmp(out Val t64, J.Get(J.Get(c_154, N.g, ref S[556]), N.position, ref S[557])), N.y, ref S[561], (J.Yn(t64, ref S[558]) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[559])) * 1.3d)), J.Get(c_154, N.i, ref S[560])))) * 0.08d)));
_ = Lib.Object_assign(J.Get(c_154, N.plat, ref S[562]), J.O(L12, J.X(J.Get(c_154, N.pos, ref S[563]), ref S[564]), J.Z(J.Get(c_154, N.pos, ref S[565]), ref S[566]), (J.Yn(J.Get(c_154, N.pos, ref S[567]), ref S[568]) + 0.7d), (J.Yn(J.Get(c_154, N.pos, ref S[569]), ref S[570]) + 0.3d), J.X(J.Get(c_154, N.vel, ref S[571]), ref S[572]), J.Z(J.Get(c_154, N.vel, ref S[573]), ref S[574]), (dy_159 / Lib.Max(J.N(dt_148), 0.001d))));
dark_160 = (J.Gn(c_154, N.thunder, ref S[576]) > 0d);
if (!J.Eq((Val)(dark_160), J.Get(c_154, N.dark, ref S[577]))) { _ = J.Set(c_154, N.dark, ref S[578], dark_160);
_ = J.M(J.Get(J.Get(c_154, N.g, ref S[579]), N.children, ref S[580]), N.forEach, ref S[581], J.F1((_28, m_173) => { if (J.T(J.Get(m_173, N.isMesh, ref S[582]))) { _ = J.Set(m_173, N.material, ref S[585], (dark_160 ? J.Get(self, N.darkM, ref S[583]) : J.Get(self, N.cloudM, ref S[584])));
}
return default(Val);
}));
}
_ = J.M(J.Get(J.Get(c_154, N.spark, ref S[586]), N.scale, ref S[587]), N.setScalar, ref S[588], (dark_160 ? (2d + (Lib.Random() * 2d)) : 0.01d));
if (dark_160) { _ = J.Set(c_154, N.thunder, ref S[590], (J.Gn(c_154, N.thunder, ref S[589]) - J.N(dt_148)));
{ Arr t65 = J.It(J.Get(self, N.rods, ref S[591])); for (int it65 = 0; it65 < t65.n; it65++) { Val r_174 = t65.a[it65];
{ if ((((!J.T(J.Get(r_174, N.lit, ref S[592])) && (Lib.Hypot((J.Xn(J.Get(c_154, N.pos, ref S[601]), ref S[602]) - J.Xn(J.Get(r_174, N.pos, ref S[603]), ref S[604])), (J.Zn(J.Get(c_154, N.pos, ref S[605]), ref S[606]) - J.Zn(J.Get(r_174, N.pos, ref S[607]), ref S[608]))) < 4.2d)) && (J.Yn(J.Get(c_154, N.pos, ref S[613]), ref S[614]) > (J.Yn(J.Get(r_174, N.top, ref S[615]), ref S[616]) - 1.5d))) && (J.Yn(J.Get(c_154, N.pos, ref S[621]), ref S[622]) < (J.Yn(J.Get(r_174, N.top, ref S[623]), ref S[624]) + 14d)))) { _ = J.M(self, N.zap, ref S[625], J.Get(c_154, N.pos, ref S[626]), J.Get(r_174, N.top, ref S[627]));
_ = J.M(self, N.strikeRod, ref S[628], r_174);
}
} } }
if ((J.Set(c_154, N.strikeT, ref S[632], (J.Gn(c_154, N.strikeT, ref S[631]) - J.N(dt_148))) <= 0d)) { _ = J.Set(c_154, N.strikeT, ref S[633], STRIKE_EVERY_28);
Val below_175 = J.M(J.Get(c_154, N.pos, ref S[634]), N.clone, ref S[635]);
_ = J.Set(below_175, N.y, ref S[640], M_world.groundAt_132(J.Xn(below_175, ref S[636]), J.Zn(below_175, ref S[637]), (J.Yn(J.Get(c_154, N.pos, ref S[638]), ref S[639]) - 0.5d)));
if (!Lib.isFinite(J.Y(below_175, ref S[641]))) { _ = J.Set(below_175, N.y, ref S[644], (J.Yn(J.Get(c_154, N.pos, ref S[642]), ref S[643]) - 20d));
}
Val foe_176 = J.M(J.Get(G_149, N.gloomlings, ref S[645]), N.find, ref S[646], J.F1((_29, g_177) => (Val)((((!J.T(J.Get(g_177, N.dead, ref S[647])) && J.Eq(J.Get(g_177, N.isle, ref S[648]), (Val)("storm"))) && (Lib.Hypot((J.Xn(J.Get(g_177, N.pos, ref S[657]), ref S[658]) - J.Xn(J.Get(c_154, N.pos, ref S[659]), ref S[660])), (J.Zn(J.Get(g_177, N.pos, ref S[661]), ref S[662]) - J.Zn(J.Get(c_154, N.pos, ref S[663]), ref S[664]))) < 3.4d)) && (J.Yn(J.Get(g_177, N.pos, ref S[669]), ref S[670]) < J.Yn(J.Get(c_154, N.pos, ref S[671]), ref S[672]))))));
if (J.T(foe_176)) { _ = J.M(self, N.zap, ref S[673], J.Get(c_154, N.pos, ref S[674]), J.M(J.M(J.Get(foe_176, N.pos, ref S[675]), N.clone, ref S[676]), N.setY, ref S[677], (J.Yn(J.Get(foe_176, N.pos, ref S[678]), ref S[679]) + 0.8d)));
_ = J.M(foe_176, N.damage, ref S[680], 2d, J.Get(c_154, N.pos, ref S[681]), G_149, 6d, true);
} else if ((((!J.Eq(J.Get(pl_150, N.standingOn, ref S[682]), J.Get(c_154, N.plat, ref S[683])) && (Lib.Hypot((J.Xn(p_151, ref S[690]) - J.Xn(J.Get(c_154, N.pos, ref S[691]), ref S[692])), (J.Zn(p_151, ref S[693]) - J.Zn(J.Get(c_154, N.pos, ref S[694]), ref S[695]))) < 2.4d)) && (J.Yn(p_151, ref S[699]) < J.Yn(J.Get(c_154, N.pos, ref S[700]), ref S[701]))) && !J.T(J.Get(G_149, N.cut, ref S[702])))) { _ = J.M(self, N.zap, ref S[703], J.Get(c_154, N.pos, ref S[704]), J.M(J.M(p_151, N.clone, ref S[705]), N.setY, ref S[706], (J.Yn(p_151, ref S[707]) + 1d)));
_ = J.M(pl_150, N.hurt, ref S[708], J.Get(c_154, N.pos, ref S[709]), G_149);
} else if ((Lib.Random() < 0.4d)) { _ = J.M(self, N.zap, ref S[710], J.Get(c_154, N.pos, ref S[711]), below_175);
}


}
if ((Lib.Random() < (J.N(dt_148) * 30d))) { _ = M_fx.spawn_19(J.M(v3_22, N.set, ref S[712], (J.Xn(J.Get(c_154, N.pos, ref S[713]), ref S[714]) + ((Lib.Random() - 0.5d) * 4d)), (J.Yn(J.Get(c_154, N.pos, ref S[715]), ref S[716]) - 0.6d), (J.Zn(J.Get(c_154, N.pos, ref S[717]), ref S[718]) + ((Lib.Random() - 0.5d) * 4d))), J.O(L13, 0d, (-9d), 0d), J.O(L14, 10141951d, 0.6d, 0.18d, 0d));
}
} else if ((J.N(J.Get(c_154, N.wet, ref S[720])) > 0d)) { if ((Lib.Random() < (J.N(dt_148) * 0.05d))) { _ = J.Set(c_154, N.wet, ref S[722], (J.N(J.Get(c_154, N.wet, ref S[721])) - 1d));
}
if ((Lib.Random() < (J.N(dt_148) * 14d))) { _ = M_fx.spawn_19(J.M(v3_22, N.set, ref S[723], (J.Xn(J.Get(c_154, N.pos, ref S[724]), ref S[725]) + ((Lib.Random() - 0.5d) * 3.6d)), (J.Yn(J.Get(c_154, N.pos, ref S[726]), ref S[727]) - 0.6d), (J.Zn(J.Get(c_154, N.pos, ref S[728]), ref S[729]) + ((Lib.Random() - 0.5d) * 3.6d))), J.O(L13, 0d, (-8d), 0d), J.O(L14, 12114175d, 0.7d, 0.14d, 0d));
}
}

if ((J.T(hot_155) && (Lib.Random() < (J.N(dt_148) * 8d)))) { _ = M_fx.spawn_19(J.M(v3_22, N.set, ref S[730], (J.Xn(J.Get(c_154, N.pos, ref S[731]), ref S[732]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(J.Get(c_154, N.pos, ref S[733]), ref S[734]) - 1d), (J.Zn(J.Get(c_154, N.pos, ref S[735]), ref S[736]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L13, 0d, 3d, 0d), J.O(L15, 16760960d, 0.6d, 0.3d));
}
} } }
if ((!J.T((J.NN(out Val t67, J.Get(J.Get(G_149, N.state, ref S[737]), N.seen, ref S[738])) ? J.Get(t67, N.stormRide, ref S[739]) : default(Val))) && J.T(J.M(J.Get(self, N.clouds, ref S[740]), N.some, ref S[741], J.F1((_30, c_178) => (Val)(J.Eq(J.Get(pl_150, N.standingOn, ref S[742]), J.Get(c_178, N.plat, ref S[743])))))))) { _ = J.Set(J.Get(J.Get(G_149, N.state, ref S[746]), N.seen, ref S[747]), N.stormRide, ref S[748], 1d);
_ = J.M(J.Get(G_149, N.ui, ref S[749]), N.hint, ref S[750], "You are riding a cloud. Gust to sail it; fire bowls lift it.", 8d);
}
return default(Val);
}
public static Val mulberry_33(double seed_179) { double a_180 = default(double);
a_180 = (double)((uint)J.I(seed_179) >> (J.I(0d) & 31));
return J.F0((_32) => { _ = (a_180 = (double)(J.I((a_180 + 1831565813d)) | J.I(0d)));
double t_181 = Lib.Imul((double)(J.I(a_180) ^ J.I((double)((uint)J.I(a_180) >> (J.I(15d) & 31)))), (double)(J.I(1d) | J.I(a_180)));
_ = (t_181 = (double)(J.I((t_181 + Lib.Imul((double)(J.I(t_181) ^ J.I((double)((uint)J.I(t_181) >> (J.I(7d) & 31)))), (double)(J.I(61d) | J.I(t_181))))) ^ J.I(t_181)));
return (Val)(((double)((uint)J.I((double)(J.I(t_181) ^ J.I((double)((uint)J.I(t_181) >> (J.I(14d) & 31))))) >> (J.I(0d) & 31)) / 4294967296d));
});
}
}
}

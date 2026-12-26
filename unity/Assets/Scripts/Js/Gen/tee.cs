// Written by unity/tools/translate from src/tee.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_tee {
static readonly Site[] S = new Site[865];
static readonly Lit L0 = new Lit(N.color, N.flatShading);
static readonly Lit L1 = new Lit(N.color);
static readonly Lit L2 = new Lit(N.color, N.emissive, N.transparent, N.opacity);
static readonly Lit L3 = new Lit(N.@base);
static readonly Lit L4 = new Lit(N.@base, N.rope, N.to);
static readonly Lit L5 = new Lit(N.stone);
static readonly Lit L6 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L7 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L9 = new Lit(N.pivot, N.dir, N.side, N.s, N.@base, N.water, N.stone, N.extra, N.rope, N.tied, N.tieT, N.snapT, N.ghostT, N.to, N.pans, N.chains);
static readonly Lit L10 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vy);
static readonly Lit L11 = new Lit(N.at, N.g, N.water, N.stone, N.plat, N.label);
static readonly Lit L12 = new Lit(N.c, N.i, N.a);
static readonly Lit L13 = new Lit(N.top, N.bottom, N.vy, N.solid);
static readonly Lit L14 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L15 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L16 = new Lit(N.map, N.transparent, N.depthTest);
static readonly Lit L17 = new Lit(N.sp, N.set);
static readonly Lit L18 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L19 = new Lit(N.x, N.y, N.z);
static readonly Lit L20 = new Lit(N.color, N.life, N.size);
public static double W_YOU_18;
public static double W_WATER_19;
public static double W_STONE_20;
public static double LP_21;
public static double L_22;
public static double THM_23;
public static double CH_24;
public static double DROP_25;
public static double SWING_26;
public static double SNAP_27;
public static Val UP_28;
public static Val v3_29;
public static Val v3b_30;
public static Val v3c_31;
public static readonly Cls Tee_33 = new Cls("Tee");
static Arr kept175;
static Arr kept176;
static Arr kept177;
static Arr kept178;
static Arr kept179;
static Arr kept180;
static Arr kept181;
static Arr kept182;
static Arr kept183;
static Arr kept184;
internal static bool begun;
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_quests.Init();
Main();
}
static Val Main() { Val self = default(Val);
W_YOU_18 = 1.5d;
W_WATER_19 = 1d;
W_STONE_20 = 2d;
LP_21 = 4.6d;
L_22 = 5.5d;
THM_23 = 0.75d;
CH_24 = 2d;
DROP_25 = (L_22 * Lib.Sin(THM_23));
SWING_26 = 1.1d;
SNAP_27 = 7d;
UP_28 = (Val)new Three.Vector3(0d, 1d, 0d);
v3_29 = (Val)new Three.Vector3();
v3b_30 = (Val)new Three.Vector3();
v3c_31 = (Val)new Three.Vector3();
Tee_33.Setup(default(Val));
Tee_33.ctor = (Fn)J.F1(Tee_33_ctor).o;
Tee_33.Getter(N.LIFT, J.F0(Tee_33_get_LIFT));
Tee_33.Method(N.pivotOver, J.F1(Tee_33_pivotOver));
Tee_33.Method(N.panPosAt, J.F2(Tee_33_panPosAt));
Tee_33.Method(N.pillar, J.F3(Tee_33_pillar));
Tee_33.Method(N.addScale, J.F3(Tee_33_addScale));
Tee_33.Method(N.weight, J.F2(Tee_33_weight));
Tee_33.Method(N.target, J.F1(Tee_33_target));
Tee_33.Method(N.panTop, J.F3(Tee_33_panTop));
Tee_33.Method(N.pose, J.F2(Tee_33_pose));
Tee_33.Method(N.release, J.F1(Tee_33_release));
Tee_33.Method(N.fling, J.F2(Tee_33_fling));
Tee_33.Method(N.label, J.F0(Tee_33_label));
Tee_33.Method(N.throwV, J.F1(Tee_33_throwV));
Tee_33.Method(N.lights, J.F0(Tee_33_lights));
Tee_33.Method(N.restore, J.F0(Tee_33_restore));
Tee_33.Method(N.lit, J.F1(Tee_33_lit));
Tee_33.Method(N.aimAt, J.F2(Tee_33_aimAt));
Tee_33.Method(N.fireAt, J.F2(Tee_33_fireAt));
Tee_33.Method(N.waterAt, J.F2(Tee_33_waterAt));
Tee_33.Method(N.terraAt, J.F1(Tee_33_terraAt));
Tee_33.Method(N.gust, J.F2(Tee_33_gust));
Tee_33.Method(N.targets, J.F3(Tee_33_targets));
Tee_33.Method(N.solidHit, J.F1(Tee_33_solidHit));
Tee_33.Method(N.interact, J.F0(Tee_33_interact));
Tee_33.Method(N.update, J.F1(Tee_33_update));
return default(Val);
}
public static Val Tee_33_ctor(Val self, Val G_40) { Val s_41 = default(Val);
Val lv_44 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_40);
s_41 = J.Get(G_40, N.scene, ref S[1]);
Val st_42 = J.Get(G_40, N.state, ref S[2]);
_ = J.Set(st_42, N.tee, ref S[4], (J.T(out Val t1, J.Get(st_42, N.tee, ref S[3])) ? t1 : (Val)J.O0()));
Val S_43 = J.Get(st_42, N.tee, ref S[5]);
_ = J.Set(S_43, N.lamps, ref S[7], (J.T(out Val t2, J.Get(S_43, N.lamps, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(self, N.t, ref S[8], 0d);
_ = J.Set(self, N.scales, ref S[9], J.A());
lv_44 = J.Set(self, N.lv, ref S[14], J.F1((_2, o_54) => { _ = J.Set(J.Get(o_54, N.userData, ref S[11]), N.level, ref S[12], "tee");
_ = J.M(s_41, N.add, ref S[13], o_54);
return o_54;
}));
_ = J.Set(self, N.woodM, ref S[15], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 9068600d, true))));
_ = J.Set(self, N.brassM, ref S[16], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 13148240d, true))));
_ = J.Set(self, N.rockM, ref S[17], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 10521200d, true))));
_ = J.Set(self, N.ropeM, ref S[18], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 13152392d))));
_ = J.Set(self, N.waterM, ref S[19], (Val)new Three.MeshLambertMaterial(J.O(L2, 5943528d, 1060938d, true, 0.8d)));
_ = J.Set(self, N.stoneM, ref S[20], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 8026736d, true))));
Val snap_45(Val p_55) { _ = J.Set(p_55, N.y, ref S[24], M_world.groundAt_132(J.Xn(p_55, ref S[21]), J.Zn(p_55, ref S[22]), (J.Yn(p_55, ref S[23]) + 8d)));
return p_55;
}
Val X_46 = (Val)new Three.Vector3(1d, 0d, 0d);
Val Z_47 = (Val)new Three.Vector3(0d, 0d, 1d);
Val E_48 = snap_45(M_world.P_134((Val)("tee"), 30d, 0d, 0d));
{ Val pv_56 = snap_45(J.M(J.M(E_48, N.clone, ref S[25]), N.add, ref S[26], J.M(v3_29, N.set, ref S[27], ((-5d) - LP_21), 0d, 0d)));
double lowTop_57 = (J.Yn(pv_56, ref S[28]) + 0.35d);
double eTop_58 = (lowTop_57 + (2d * DROP_25));
_ = J.Set(self, N.eTop, ref S[31], J.M(self, N.pillar, ref S[29], E_48, 3.2d, (eTop_58 - J.Yn(E_48, ref S[30]))));
_ = J.M(self, N.addScale, ref S[32], J.M(J.M(pv_56, N.clone, ref S[33]), N.setY, ref S[34], ((lowTop_57 + CH_24) + DROP_25)), X_46, J.O(L3, J.A(0d, 1d)));
}
Val isl_49 = J.M(M_world.ISLANDS_116, N.find, ref S[35], J.F1((_4, i_59) => (Val)(J.Eq(J.Get(i_59, N.id, ref S[36]), (Val)("teeW")))));
Val wC_50 = snap_45((Val)new Three.Vector3(J.Get(isl_49, N.cx, ref S[37]), (J.Gn(isl_49, N.cy, ref S[38]) + 4d), J.Get(isl_49, N.cz, ref S[39])));
{ Val pv_60 = snap_45(M_world.P_134((Val)("tee"), (-36d), 0d, 0d));
Val land_61 = snap_45(M_world.P_134((Val)("tee"), (-24d), 0d, 0d));
_ = J.M(self, N.addScale, ref S[40], J.M(J.M(pv_60, N.clone, ref S[41]), N.setY, ref S[42], (((J.Yn(pv_60, ref S[43]) + 0.35d) + CH_24) + DROP_25)), X_46, J.O(L4, J.A(1d, 0d), 0d, J.M(J.M(wC_50, N.clone, ref S[44]), N.add, ref S[45], J.M(v3_29, N.set, ref S[46], 0d, 0d, (-2d)))));
Val ip_62 = snap_45(J.M(J.M(wC_50, N.clone, ref S[47]), N.add, ref S[48], J.M(v3_29, N.set, ref S[49], 0d, 0d, 3d)));
_ = J.M(self, N.addScale, ref S[50], J.M(J.M(ip_62, N.clone, ref S[51]), N.setY, ref S[52], (((J.Yn(ip_62, ref S[53]) + 0.35d) + CH_24) + DROP_25)), J.M(J.M(X_46, N.clone, ref S[54]), N.negate, ref S[55]), J.O(L4, J.A(1d, 0d), 0d, land_61));
_ = J.Set(self, N.wTop, ref S[59], snap_45(J.M(J.M(wC_50, N.clone, ref S[56]), N.add, ref S[57], J.M(v3_29, N.set, ref S[58], (-2d), 0d, (-5d)))));
}
{ Val ledge_63 = snap_45(M_world.P_134((Val)("tee"), 0d, (-32d), 0d));
double lTop_64 = ((J.Yn(ledge_63, ref S[60]) + (2d * DROP_25)) + 0.4d);
_ = J.Set(self, N.ledge, ref S[63], J.M(self, N.pillar, ref S[61], ledge_63, 3.4d, (lTop_64 - J.Yn(ledge_63, ref S[62]))));
Val cp_65 = snap_45(J.M(J.M(ledge_63, N.clone, ref S[64]), N.add, ref S[65], J.M(v3_29, N.set, ref S[66], 0d, 0d, ((3.4d + 1.8d) + LP_21))));
_ = J.M(self, N.addScale, ref S[67], J.M(J.M(cp_65, N.clone, ref S[68]), N.setY, ref S[69], (((J.Yn(cp_65, ref S[70]) + 0.35d) + CH_24) + DROP_25)), Z_47, J.O(L4, J.A(1d, 0d), 0d, J.M(J.M(J.M(ledge_63, N.clone, ref S[71]), N.setY, ref S[72], lTop_64), N.add, ref S[73], J.M(v3_29, N.set, ref S[74], (-1d), 0d, (-0.5d)))));
Val panC_66 = J.M(J.M(ledge_63, N.clone, ref S[75]), N.add, ref S[76], J.M(v3_29, N.set, ref S[77], (3.4d + 1.8d), 0d, 0d));
Val pv_67 = J.M(J.M(panC_66, N.clone, ref S[78]), N.add, ref S[79], J.M(v3_29, N.set, ref S[80], 0d, 0d, LP_21));
_ = J.Set(pv_67, N.y, ref S[81], ((lTop_64 + CH_24) + DROP_25));
_ = J.M(self, N.addScale, ref S[82], pv_67, J.M(J.M(Z_47, N.clone, ref S[83]), N.negate, ref S[84]), J.O(L5, J.A(1d, 0d)));
Val lampP_68 = snap_45(J.M(J.M(panC_66, N.clone, ref S[85]), N.add, ref S[86], J.M(v3_29, N.set, ref S[87], ((1.6d + 0.3d) + 2.4d), 0d, 0d)));
_ = J.Set(self, N.nTop, ref S[90], J.M(self, N.pillar, ref S[88], lampP_68, 2.4d, ((lTop_64 + (2d * DROP_25)) - J.Yn(lampP_68, ref S[89]))));
}
{ Val BP_69 = snap_45(M_world.P_134((Val)("tee"), (-16d), 24d, 0d));
Val bTop_70 = J.M(self, N.pillar, ref S[91], BP_69, 2.2d, 12.5d);
Val cp_71 = snap_45(J.M(J.M(BP_69, N.clone, ref S[92]), N.add, ref S[93], J.M(v3_29, N.set, ref S[94], ((2.2d + 4d) + LP_21), 0d, 0d)));
_ = J.M(self, N.addScale, ref S[95], J.M(J.M(cp_71, N.clone, ref S[96]), N.setY, ref S[97], (((J.Yn(cp_71, ref S[98]) + 0.35d) + CH_24) + DROP_25)), X_46, J.O(L4, J.A(1d, 0d), 0d, J.M(J.M(bTop_70, N.clone, ref S[99]), N.add, ref S[100], J.M(v3_29, N.set, ref S[101], 0.6d, 0d, 0d))));
Val Qs_72 = J.Get(G_40, N.quests, ref S[102]);
_ = J.SetK(J.Get(Qs_72, N.blossoms, ref S[107]), "tee-high", J.New((Val)M_quests.Blossom_17, "tee-high", "tee", J.M(J.M(bTop_70, N.clone, ref S[104]), N.setY, ref S[105], (J.Yn(bTop_70, ref S[106]) + 1.3d)), s_41));
_ = J.M(J.Get(Qs_72, N.summits, ref S[108]), N.push, ref S[109], J.New((Val)M_quests.Summit_26, "tee-high", bTop_70, 1.6d));
_ = J.Set(Qs_72, N.all, ref S[111], Lib.Object_values(J.Get(Qs_72, N.blossoms, ref S[110])));
}
_ = J.Set(self, N.lamps, ref S[122], J.M(J.A(J.Get(self, N.eTop, ref S[112]), J.Get(self, N.wTop, ref S[113]), J.Get(self, N.nTop, ref S[114])), N.map, ref S[115], J.F2((_5, p_73, i_74) => { Val b_75 = J.New((Val)M_entities.Brazier_49, ("tee" + J.S(i_74)), p_73, s_41);
_ = J.Set(b_75, N.i, ref S[116], i_74);
_ = J.Set(J.Get(J.Get(b_75, N.obj, ref S[119]), N.userData, ref S[120]), N.level, ref S[121], "tee");
return b_75;
})));
_ = J.Set(self, N.lampIx, ref S[125], Lib.New_Map(J.M(J.Get(self, N.lamps, ref S[123]), N.map, ref S[124], J.F2((_6, b_76, i_77) => J.A(b_76, i_77)))));
_ = J.Set(self, N.heart, ref S[126], J.New((Val)M_entities.Heart_88, M_world.P_134((Val)("tee"), 0d, 0d, 0d), s_41, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[127]), N.mat, ref S[128]), N.color, ref S[129]), N.setHex, ref S[130], 15253600d);
Val R_51 = mulberry_36(2711d);
Val keep_52 = J.A(J.A(30d, 0d), J.A((-36d), 0d), J.A(0d, (-32d)), J.A((-16d), 24d), J.A(0d, 0d), J.A(0d, 38d), J.A((-24d), 0d), J.A(16d, (-12d)));
{ double i_78 = 0d;
for (; (i_78 < 26d); i_78++) { { double lx_81 = default(double);
double lz_82 = default(double);
double a_79 = (J.N(J.C(R_51)) * 6.283d);
double dd_80 = (10d + (J.N(J.C(R_51)) * 32d));
lx_81 = (Lib.Cos(a_79) * dd_80);
lz_82 = (Lib.Sin(a_79) * dd_80);
if (J.T(J.M(keep_52, N.some, ref S[131], J.F1((_7, p7_0) => { Val x_85 = J.At(p7_0, 0d);
Val z_86 = J.At(p7_0, 1d);
return (Val)((Lib.Hypot((lx_81 - J.N(x_85)), (lz_82 - J.N(z_86))) < 11d)); })))) { continue;
}
Val p_83 = snap_45(M_world.P_134((Val)("tee"), lx_81, lz_82, 0d));
Val g_84 = J.C(lv_44, (Val)new Three.Group());
_ = J.M(J.Get(g_84, N.position, ref S[132]), N.copy, ref S[133], p_83);
_ = J.Set(J.Get(g_84, N.rotation, ref S[135]), N.y, ref S[136], (J.N(J.C(R_51)) * 6.283d));
if ((J.N(J.C(R_51)) < 0.6d)) { Val h_87 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.9d, 0.9d, 1.3d, 10d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 14202976d, true))));
_ = J.Set(J.Get(h_87, N.rotation, ref S[138]), N.z, ref S[139], (Math.PI / 2d));
_ = J.Set(J.Get(h_87, N.position, ref S[141]), N.y, ref S[142], 0.9d);
_ = J.M(g_84, N.add, ref S[143], h_87);
_ = J.M(M_world.colliders_141, N.push, ref S[144], J.O(L6, J.X(p_83, ref S[145]), J.Z(p_83, ref S[146]), 0.9d, (J.Yn(p_83, ref S[147]) + 1.8d)));
} else { { double k_89 = (-1d);
for (; (k_89 <= 1d); k_89++) { { Val post_90 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.16d, 1.1d, 0.16d), J.Get(self, N.woodM, ref S[148]));
_ = J.M(J.Get(post_90, N.position, ref S[149]), N.set, ref S[150], (k_89 * 1.4d), 0.55d, 0d);
_ = J.M(g_84, N.add, ref S[151], post_90);
} } }
Val rail_88 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(3d, 0.12d, 0.1d), J.Get(self, N.woodM, ref S[152]));
_ = J.Set(J.Get(rail_88, N.position, ref S[154]), N.y, ref S[155], 0.8d);
_ = J.M(g_84, N.add, ref S[156], rail_88);
}
} } }
_ = J.Set(self, N.mills, ref S[188], J.M(J.A(J.A(22d, 26d), J.A((-30d), (-22d)), J.A(34d, (-24d))), N.map, ref S[157], J.F2((_8, p8_0, i_93) => { Val x_91 = J.At(p8_0, 0d);
Val z_92 = J.At(p8_0, 1d);
Val p_94 = snap_45(M_world.P_134((Val)("tee"), J.N(x_91), J.N(z_92), 0d));
Val g_95 = J.C(lv_44, (Val)new Three.Group());
_ = J.M(J.Get(g_95, N.position, ref S[158]), N.copy, ref S[159], p_94);
Val tw_96 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.9d, 1.4d, 6d, 8d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 15260864d, true))));
_ = J.Set(J.Get(tw_96, N.position, ref S[161]), N.y, ref S[162], 3d);
_ = J.M(g_95, N.add, ref S[163], tw_96);
Val roof_97 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(1.2d, 1.4d, 8d), J.Get(self, N.woodM, ref S[164]));
_ = J.Set(J.Get(roof_97, N.position, ref S[166]), N.y, ref S[167], 6.7d);
_ = J.M(g_95, N.add, ref S[168], roof_97);
Val hub_98 = (Val)new Three.Group();
_ = J.M(J.Get(hub_98, N.position, ref S[169]), N.set, ref S[170], 0d, 5.6d, 1.2d);
_ = J.M(g_95, N.add, ref S[171], hub_98);
{ double k_99 = 0d;
for (; (k_99 < 4d); k_99++) { { Val b_100 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.5d, 3.6d, 0.08d), J.Get(self, N.woodM, ref S[172]));
_ = J.Set(J.Get(b_100, N.position, ref S[174]), N.y, ref S[175], 1.8d);
Val arm_101 = (Val)new Three.Group();
_ = J.Set(J.Get(arm_101, N.rotation, ref S[177]), N.z, ref S[178], ((k_99 * Math.PI) / 2d));
_ = J.M(arm_101, N.add, ref S[179], b_100);
_ = J.M(hub_98, N.add, ref S[180], arm_101);
} } }
_ = J.Set(J.Get(g_95, N.rotation, ref S[182]), N.y, ref S[183], (J.N(i_93) * 2d));
_ = J.M(M_world.colliders_141, N.push, ref S[184], J.O(L6, J.X(p_94, ref S[185]), J.Z(p_94, ref S[186]), 1.4d, (J.Yn(p_94, ref S[187]) + 6d)));
return hub_98;
})));
Val foes_53 = J.M(J.A(J.A(16d, 20d, 0d), J.A((-22d), 12d, 0d), J.A(20d, (-16d), 1d), J.A((-26d), (-14d), 1d), J.A(10d, (-10d), 0d), J.A(36d, 14d, 0d)), N.map, ref S[189], J.F1((_9, p9_0) => { Val x_102 = J.At(p9_0, 0d);
Val z_103 = J.At(p9_0, 1d);
Val k_104 = J.At(p9_0, 2d);
Val g_105 = (J.T(k_104) ? J.New((Val)M_entities.Gloomwing_78, M_world.P_134((Val)("tee"), J.N(x_102), J.N(z_103), 3d), s_41, "tee") : J.New((Val)M_entities.Gloomling_70, M_world.P_134((Val)("tee"), J.N(x_102), J.N(z_103), 0d), s_41, "tee"));
_ = J.Set(J.Get(J.Get(g_105, N.obj, ref S[192]), N.userData, ref S[193]), N.level, ref S[194], "tee");
return g_105;
}));
_ = J.MN(J.Get(G_40, N.gloomlings, ref S[195]), N.push, ref S[196], J.A0().AddAll(foes_53));
return default(Val);
}
public static Val Tee_33_get_LIFT(Val self) { return (Val)(((0.35d + CH_24) + DROP_25));
}
public static Val Tee_33_pivotOver(Val self, Val p_106) { Val q_107 = J.M(p_106, N.clone, ref S[197]);
_ = J.Set(q_107, N.y, ref S[201], (((M_world.groundAt_132(J.Xn(q_107, ref S[198]), J.Zn(q_107, ref S[199]), (J.Yn(q_107, ref S[200]) + 6d)) + 0.35d) + CH_24) + DROP_25));
return q_107;
}
public static Val Tee_33_panPosAt(Val self, Val sc_108, Val i_109) { return J.M(J.M(J.Get(J.GetK(J.Get(sc_108, N.pans, ref S[202]), i_109), N.at, ref S[203]), N.clone, ref S[204]), N.setY, ref S[205], J.M(self, N.panTop, ref S[206], sc_108, i_109));
}
public static Val Tee_33_pillar(Val self, Val p_110, Val r_111, Val h_112) { Val G_113 = J.Get(self, N.G, ref S[207]);
Val m_114 = J.M(self, N.lv, ref S[208], (Val)new Three.Mesh((Val)new Three.CylinderGeometry((J.N(r_111) * 0.9d), (J.N(r_111) * 1.15d), J.Add(h_112, (Val)(3d)), 9d), J.Get(self, N.rockM, ref S[209])));
_ = J.M(J.M(J.Get(m_114, N.position, ref S[210]), N.copy, ref S[211], p_110), N.setY, ref S[212], (J.Yn(p_110, ref S[213]) + ((J.N(h_112) - 3d) / 2d)));
_ = J.Set(m_114, N.castShadow, ref S[214], true);
_ = J.M(J.Get(G_113, N.platforms, ref S[215]), N.push, ref S[216], J.O(L7, J.X(p_110, ref S[217]), J.Z(p_110, ref S[218]), r_111, J.Add(J.Y(p_110, ref S[219]), h_112), (J.Yn(p_110, ref S[220]) - 3d), true));
_ = J.M(M_world.colliders_141, N.push, ref S[221], J.O(L8, J.X(p_110, ref S[222]), J.Z(p_110, ref S[223]), r_111, J.Add(J.Y(p_110, ref S[224]), h_112), true));
return J.M(J.M(p_110, N.clone, ref S[225]), N.setY, ref S[226], J.Add(J.Y(p_110, ref S[227]), h_112));
}
public static Val Tee_33_addScale(Val self, Val pivot_115, Val dir_116, Val p14_2) { Val o_117 = J.Def(p14_2) ? p14_2 : (Val)J.O0();
Val G_118 = J.Get(self, N.G, ref S[228]);
Val side_119 = (Val)new Three.Vector3((-J.Zn(dir_116, ref S[229])), 0d, J.X(dir_116, ref S[230]));
double gy_120 = (J.NN(out Val t16, J.Get(o_117, N.floorY, ref S[231])) ? J.N(t16) : M_world.groundAt_132(J.Xn(pivot_115, ref S[232]), J.Zn(pivot_115, ref S[233]), J.Yn(pivot_115, ref S[234])));
Val sc_121 = J.O(L9, pivot_115, dir_116, side_119, 0d, (J.T(out Val t17, J.Get(o_117, N.@base, ref S[235])) ? t17 : J.A(0d, 0d)), (J.T(J.Get(o_117, N.water, ref S[236])) ? (Val)J.A0().AddAll(J.Get(o_117, N.water, ref S[237])) : J.A(0d, 0d)), (J.T(J.Get(o_117, N.stone, ref S[238])) ? (Val)J.A0().AddAll(J.Get(o_117, N.stone, ref S[239])) : J.A(0d, 0d)), J.A(0d, 0d), (J.NN(out Val t18, J.Get(o_117, N.rope, ref S[240])) ? t18 : (Val)((-1d))), !J.Eq(J.Get(o_117, N.rope, ref S[241]), default(Val)), 0d, 0d, 0d, (J.T(out Val t19, J.Get(o_117, N.to, ref S[242])) ? t19 : Val.Null), J.A(), J.A());
Val post_122 = J.M(self, N.lv, ref S[243], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.3d, 0.45d, ((J.Yn(pivot_115, ref S[244]) - gy_120) + 0.3d), 8d), J.Get(self, N.woodM, ref S[245])));
_ = J.M(J.Get(post_122, N.position, ref S[246]), N.set, ref S[247], J.X(pivot_115, ref S[248]), ((J.Yn(pivot_115, ref S[249]) + gy_120) / 2d), J.Z(pivot_115, ref S[250]));
_ = J.M(M_world.colliders_141, N.push, ref S[251], J.O(L6, J.X(pivot_115, ref S[252]), J.Z(pivot_115, ref S[253]), 0.45d, J.Y(pivot_115, ref S[254])));
_ = J.Set(sc_121, N.beam, ref S[256], J.M(self, N.lv, ref S[255], (Val)new Three.Group()));
_ = J.M(J.Get(J.Get(sc_121, N.beam, ref S[257]), N.position, ref S[258]), N.copy, ref S[259], pivot_115);
Val bm_123 = (Val)new Three.Mesh((Val)new Three.BoxGeometry((2d * L_22), 0.36d, 0.36d), J.Get(self, N.woodM, ref S[260]));
_ = J.M(J.Get(sc_121, N.beam, ref S[261]), N.add, ref S[262], bm_123);
{ Arr t20 = (kept175 ??= J.It(J.A((-1d), 1d))); for (int it20 = 0; it20 < t20.n; it20++) { Val e_125 = t20.a[it20];
{ Val cap_126 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.32d, 8d, 6d), J.Get(self, N.brassM, ref S[263]));
_ = J.Set(J.Get(cap_126, N.position, ref S[265]), N.x, ref S[266], (J.N(e_125) * L_22));
_ = J.M(J.Get(sc_121, N.beam, ref S[267]), N.add, ref S[268], cap_126);
} } }
Val hub_124 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.42d, 0.42d, 0.6d, 10d), J.Get(self, N.brassM, ref S[269]));
_ = J.Set(J.Get(hub_124, N.rotation, ref S[271]), N.x, ref S[272], (Math.PI / 2d));
_ = J.M(J.Get(sc_121, N.beam, ref S[273]), N.add, ref S[274], hub_124);
_ = J.Set(sc_121, N.yaw, ref S[277], Lib.Atan2((-J.Zn(dir_116, ref S[275])), J.Xn(dir_116, ref S[276])));
{ Arr t23 = (kept176 ??= J.It(J.A(0d, 1d))); for (int it23 = 0; it23 < t23.n; it23++) { Val i_127 = t23.a[it23];
{ Val at_128 = J.M(J.M(pivot_115, N.clone, ref S[278]), N.addScaledVector, ref S[279], dir_116, (J.T(i_127) ? LP_21 : (-LP_21)));
Val g_129 = J.M(self, N.lv, ref S[280], (Val)new Three.Group());
Val bowl_130 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.65d, 1.25d, 0.45d, 16d), J.Get(self, N.brassM, ref S[281]));
_ = J.Set(J.Get(bowl_130, N.position, ref S[283]), N.y, ref S[284], (-0.22d));
_ = J.M(g_129, N.add, ref S[285], bowl_130);
Val water_131 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.45d, 1.45d, 0.12d, 16d), J.Get(self, N.waterM, ref S[286]));
_ = J.Set(J.Get(water_131, N.position, ref S[288]), N.y, ref S[289], 0.04d);
_ = J.M(g_129, N.add, ref S[290], water_131);
Val stone_132 = (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(0.72d), J.Get(self, N.stoneM, ref S[291]));
_ = J.M(J.Get(stone_132, N.position, ref S[292]), N.set, ref S[293], 0.7d, 0.6d, 0.3d);
_ = J.M(g_129, N.add, ref S[294], stone_132);
Val plat_133 = J.O(L10, J.X(at_128, ref S[295]), J.Z(at_128, ref S[296]), 1.5d, J.Y(at_128, ref S[297]), (J.Yn(at_128, ref S[298]) - 0.4d), true, 0d);
_ = J.M(J.Get(G_118, N.platforms, ref S[299]), N.push, ref S[300], plat_133);
_ = J.M(J.Get(sc_121, N.pans, ref S[301]), N.push, ref S[302], J.O(L11, at_128, g_129, water_131, stone_132, plat_133, J.M(self, N.label, ref S[303])));
{ double k_134 = 0d;
for (; (k_134 < 3d); k_134++) { { Val c_135 = J.M(self, N.lv, ref S[304], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.045d, 0.045d, 1d, 4d), J.Get(self, N.ropeM, ref S[305])));
_ = J.M(J.Get(sc_121, N.chains, ref S[306]), N.push, ref S[307], J.O(L12, c_135, i_127, ((k_134 * 2.094d) + 0.5d)));
} } }
} } }
if ((J.N(J.Get(sc_121, N.rope, ref S[309])) >= 0d)) { Val p_136 = J.Get(J.GetK(J.Get(sc_121, N.pans, ref S[310]), J.Get(sc_121, N.rope, ref S[311])), N.at, ref S[312]);
Val stake_137 = J.M(J.M(J.M(p_136, N.clone, ref S[313]), N.addScaledVector, ref S[314], dir_116, (J.T(J.Get(sc_121, N.rope, ref S[315])) ? 1.6d : (-1.6d))), N.addScaledVector, ref S[316], side_119, 1.2d);
if (!J.Eq(J.Get(o_117, N.floorY, ref S[317]), default(Val))) { _ = J.Set(stake_137, N.y, ref S[319], J.Get(o_117, N.floorY, ref S[318]));
} else { _ = snap2_35(stake_137);
}
_ = J.Set(sc_121, N.stake, ref S[320], stake_137);
Val st_138 = J.M(self, N.lv, ref S[321], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.12d, 0.16d, 0.9d, 6d), J.Get(self, N.woodM, ref S[322])));
_ = J.M(J.M(J.Get(st_138, N.position, ref S[323]), N.copy, ref S[324], stake_137), N.setY, ref S[325], (J.Yn(stake_137, ref S[326]) + 0.45d));
_ = J.Set(sc_121, N.ropeM, ref S[329], J.M(self, N.lv, ref S[327], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.07d, 0.07d, 1d, 5d), J.Get(self, N.ropeM, ref S[328]))));
}
_ = J.Set(sc_121, N.s, ref S[331], J.M(self, N.target, ref S[330], sc_121));
_ = J.M(self, N.pose, ref S[332], sc_121, 0d);
_ = J.M(J.Get(self, N.scales, ref S[333]), N.push, ref S[334], sc_121);
return sc_121;
}
public static Val Tee_33_weight(Val self, Val sc_139, Val i_140) { Val pl_141 = J.Get(J.Get(self, N.G, ref S[335]), N.player, ref S[336]);
return J.Add(J.Add(J.Add(J.Add(J.GetK(J.Get(sc_139, N.@base, ref S[337]), i_140), (Val)((J.N(J.GetK(J.Get(sc_139, N.water, ref S[338]), i_140)) * W_WATER_19))), (Val)((J.N(J.GetK(J.Get(sc_139, N.stone, ref S[339]), i_140)) * W_STONE_20))), J.GetK(J.Get(sc_139, N.extra, ref S[340]), i_140)), (Val)((J.Eq(J.Get(pl_141, N.standingOn, ref S[341]), J.Get(J.GetK(J.Get(sc_139, N.pans, ref S[342]), i_140), N.plat, ref S[343])) ? W_YOU_18 : 0d)));
}
public static Val Tee_33_target(Val self, Val sc_142) { if ((J.T(J.Get(sc_142, N.tied, ref S[344])) && (J.N(J.Get(sc_142, N.rope, ref S[346])) >= 0d))) { return (Val)((J.Eq(J.Get(sc_142, N.rope, ref S[347]), (Val)(0d)) ? 1d : (-1d)));
}
double d_143 = (J.N(J.M(self, N.weight, ref S[348], sc_142, 0d)) - J.N(J.M(self, N.weight, ref S[349], sc_142, 1d)));
return (Val)(((d_143 >= 0.5d) ? 1d : ((d_143 <= (-0.5d)) ? (-1d) : 0d)));
}
public static Val Tee_33_panTop(Val self, Val sc_144, Val i_145, Val p17_2) { Val s_146 = J.Def(p17_2) ? p17_2 : J.Get(sc_144, N.s, ref S[350]);
return (Val)(((J.Yn(J.Get(sc_144, N.pivot, ref S[351]), ref S[352]) - CH_24) - (((J.T(i_145) ? (-1d) : 1d) * L_22) * Lib.Sin((J.N(s_146) * THM_23)))));
}
public static Val Tee_33_pose(Val self, Val sc_147, Val dt_148) { double th_149 = (J.N(J.Get(sc_147, N.s, ref S[353])) * THM_23);
_ = J.M(J.Get(J.Get(sc_147, N.beam, ref S[354]), N.rotation, ref S[355]), N.set, ref S[356], 0d, J.Get(sc_147, N.yaw, ref S[357]), th_149);
{ Arr t26 = (kept177 ??= J.It(J.A(0d, 1d))); for (int it26 = 0; it26 < t26.n; it26++) { Val i_151 = t26.a[it26];
{ Val pn_152 = J.GetK(J.Get(sc_147, N.pans, ref S[358]), i_151);
double y_153 = J.N(J.M(self, N.panTop, ref S[359], sc_147, i_151));
Val old_154 = J.Get(J.Get(pn_152, N.plat, ref S[360]), N.top, ref S[361]);
_ = J.M(J.Get(J.Get(pn_152, N.g, ref S[362]), N.position, ref S[363]), N.set, ref S[364], J.X(J.Get(pn_152, N.at, ref S[365]), ref S[366]), y_153, J.Z(J.Get(pn_152, N.at, ref S[367]), ref S[368]));
_ = Lib.Object_assign(J.Get(pn_152, N.plat, ref S[369]), J.O(L13, y_153, (y_153 - 0.4d), ((J.N(dt_148) > 0d) ? ((y_153 - J.N(old_154)) / J.N(dt_148)) : 0d), (J.Gn(sc_147, N.ghostT, ref S[371]) <= 0d)));
_ = J.Set(J.Get(pn_152, N.water, ref S[375]), N.visible, ref S[376], (J.N(J.GetK(J.Get(sc_147, N.water, ref S[374]), i_151)) > 0d));
_ = J.Set(J.Get(J.Get(pn_152, N.water, ref S[380]), N.scale, ref S[381]), N.y, ref S[382], (1d + (J.N(J.GetK(J.Get(sc_147, N.water, ref S[379]), i_151)) * 1.6d)));
_ = J.Set(J.Get(J.Get(pn_152, N.water, ref S[386]), N.position, ref S[387]), N.y, ref S[388], (0.04d + (J.N(J.GetK(J.Get(sc_147, N.water, ref S[385]), i_151)) * 0.08d)));
_ = J.Set(J.Get(pn_152, N.stone, ref S[391]), N.visible, ref S[392], !!J.T(J.GetK(J.Get(sc_147, N.stone, ref S[390]), i_151)));
} } }
{ Arr t31 = J.It(J.Get(sc_147, N.chains, ref S[393])); for (int it31 = 0; it31 < t31.n; it31++) { Val ch_155 = t31.a[it31];
{ Val end_156 = J.M(J.M(v3_29, N.copy, ref S[394], J.Get(sc_147, N.pivot, ref S[395])), N.addScaledVector, ref S[396], J.Get(sc_147, N.dir, ref S[397]), (((J.T(J.Get(ch_155, N.i, ref S[398])) ? 1d : (-1d)) * L_22) * Lib.Cos(th_149)));
_ = J.Set(end_156, N.y, ref S[401], (J.N(J.M(self, N.panTop, ref S[399], sc_147, J.Get(ch_155, N.i, ref S[400]))) + CH_24));
Val pn_157 = J.GetK(J.Get(sc_147, N.pans, ref S[402]), J.Get(ch_155, N.i, ref S[403]));
Val rim_158 = J.M(v3b_30, N.set, ref S[404], (J.Xn(J.Get(J.Get(pn_157, N.g, ref S[405]), N.position, ref S[406]), ref S[407]) + (Lib.Cos(J.N(J.Get(ch_155, N.a, ref S[408]))) * 1.5d)), J.Y(J.Get(J.Get(pn_157, N.g, ref S[409]), N.position, ref S[410]), ref S[411]), (J.Zn(J.Get(J.Get(pn_157, N.g, ref S[412]), N.position, ref S[413]), ref S[414]) + (Lib.Sin(J.N(J.Get(ch_155, N.a, ref S[415]))) * 1.5d)));
_ = orient_34(J.Get(ch_155, N.c, ref S[416]), end_156, rim_158);
} } }
bool near_150 = (J.N(J.M(J.Get(J.Get(J.Get(self, N.G, ref S[422]), N.player, ref S[423]), N.pos, ref S[424]), N.distanceTo, ref S[425], J.Get(sc_147, N.pivot, ref S[426]))) < 18d);
{ Arr t32 = (kept178 ??= J.It(J.A(0d, 1d))); for (int it32 = 0; it32 < t32.n; it32++) { Val i_159 = t32.a[it32];
{ Val lb_160 = J.Get(J.GetK(J.Get(sc_147, N.pans, ref S[427]), i_159), N.label, ref S[428]);
_ = J.Set(J.Get(lb_160, N.sp, ref S[430]), N.visible, ref S[431], near_150);
if (near_150) { _ = J.M(lb_160, N.set, ref S[432], fmt_32(J.M(self, N.weight, ref S[433], sc_147, i_159)));
_ = J.M(J.M(J.Get(J.Get(lb_160, N.sp, ref S[434]), N.position, ref S[435]), N.copy, ref S[436], J.Get(J.Get(J.GetK(J.Get(sc_147, N.pans, ref S[437]), i_159), N.g, ref S[438]), N.position, ref S[439])), N.setY, ref S[440], (J.Yn(J.Get(J.Get(J.GetK(J.Get(sc_147, N.pans, ref S[441]), i_159), N.g, ref S[442]), N.position, ref S[443]), ref S[444]) + 2.6d));
}
} } }
if (J.T(J.Get(sc_147, N.ropeM, ref S[445]))) { _ = J.Set(J.Get(sc_147, N.ropeM, ref S[448]), N.visible, ref S[449], J.Get(sc_147, N.tied, ref S[447]));
if (J.T(J.Get(sc_147, N.tied, ref S[450]))) { Val pn_161 = J.GetK(J.Get(sc_147, N.pans, ref S[451]), J.Get(sc_147, N.rope, ref S[452]));
_ = orient_34(J.Get(sc_147, N.ropeM, ref S[453]), J.M(J.M(v3_29, N.copy, ref S[454], J.Get(J.Get(pn_161, N.g, ref S[455]), N.position, ref S[456])), N.setY, ref S[457], (J.Yn(J.Get(J.Get(pn_161, N.g, ref S[458]), N.position, ref S[459]), ref S[460]) - 0.4d)), J.M(J.M(v3b_30, N.copy, ref S[461], J.Get(sc_147, N.stake, ref S[462])), N.setY, ref S[463], (J.Yn(J.Get(sc_147, N.stake, ref S[464]), ref S[465]) + 0.8d)));
}
}
return default(Val);
}
public static Val Tee_33_release(Val self, Val sc_162) { Val G_163 = J.Get(self, N.G, ref S[466]);
Val pl_164 = J.Get(G_163, N.player, ref S[467]);
Val n_165 = J.Get(sc_162, N.rope, ref S[468]);
double f_166 = (1d - J.N(n_165));
Val near_167 = J.M(self, N.weight, ref S[469], sc_162, n_165);
Val far_168 = J.M(self, N.weight, ref S[470], sc_162, f_166);
bool riding_169 = J.Eq(J.Get(pl_164, N.standingOn, ref S[471]), J.Get(J.GetK(J.Get(sc_162, N.pans, ref S[472]), n_165), N.plat, ref S[473]));
_ = J.Set(sc_162, N.tied, ref S[474], false);
_ = J.Set(sc_162, N.tieT, ref S[475], 0d);
_ = M_audio.sfx_20((Val)("burn"), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(sc_162, N.stake, ref S[476]), N.clone, ref S[477]), N.setY, ref S[478], (J.Yn(J.Get(sc_162, N.stake, ref S[479]), ref S[480]) + 0.8d)), J.O(L14, 26d, 16751168d, 4d, 0.6d, 0.4d, 2d));
if (((J.N(far_168) - J.N(near_167)) < 0.5d)) { _ = J.M(G_163, N.hintOnce, ref S[481], "tee-light", "The far pan is not heavier, so the catapult does not throw. Load it first.", 7d);
return default(Val);
}
_ = J.Set(sc_162, N.snapT, ref S[482], 0.5d);
_ = J.Set(sc_162, N.dumpT, ref S[483], 0.35d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = M_input.rumble_8(0.7d, 0.6d, 250d);
if (J.NN(out Val t35, J.Get(G_163, N.shake, ref S[484]))) { _ = J.CS(t35, G_163, 0.35d); }
if (riding_169) { _ = J.M(self, N.fling, ref S[485], sc_162, (J.N(far_168) - J.N(near_167)));
}
if ((riding_169 && (J.N(far_168) >= 5d))) { _ = J.Set(self, N.fullThrow, ref S[487], J.Get(G_163, N.time, ref S[486]));
}
return default(Val);
}
public static Val Tee_33_fling(Val self, Val sc_170, Val diff_171) { Val G_172 = J.Get(self, N.G, ref S[488]);
Val pl_173 = J.Get(G_172, N.player, ref S[489]);
double gk_174 = (J.T(out double t36, J.Gn(G_172, N.gravK, ref S[490])) ? t36 : 1d);
double vy_175 = J.N(J.M(self, N.throwV, ref S[491], diff_171));
double apex_176 = ((vy_175 * vy_175) / ((2d * 31d) * gk_174));
Val p_177 = J.Get(pl_173, N.pos, ref S[492]);
_ = J.Set(sc_170, N.ghostT, ref S[493], 0.6d);
_ = J.Set(pl_173, N.grounded, ref S[494], false);
_ = J.Set(pl_173, N.standingOn, ref S[495], Val.Null);
_ = J.Set(pl_173, N.launched, ref S[496], true);
_ = J.Set(pl_173, N.gliding, ref S[497], false);
_ = J.M(J.Get(pl_173, N.vel, ref S[498]), N.set, ref S[499], 0d, vy_175, 0d);
if ((J.T(J.Get(sc_170, N.to, ref S[500])) && ((J.Yn(p_177, ref S[504]) + apex_176) >= (J.Yn(J.Get(sc_170, N.to, ref S[505]), ref S[506]) + 0.8d)))) { double t1_178 = (vy_175 / (31d * gk_174));
double t2_179 = Math.Sqrt(((2d * ((J.Yn(p_177, ref S[507]) + apex_176) - J.Yn(J.Get(sc_170, N.to, ref S[508]), ref S[509]))) / (44d * gk_174)));
double T_180 = (t1_178 + t2_179);
double dx_181 = (J.Xn(J.Get(sc_170, N.to, ref S[510]), ref S[511]) - J.Xn(p_177, ref S[512]));
double dz_182 = (J.Zn(J.Get(sc_170, N.to, ref S[513]), ref S[514]) - J.Zn(p_177, ref S[515]));
_ = J.Set(J.Get(pl_173, N.vel, ref S[517]), N.x, ref S[518], (dx_181 / T_180));
_ = J.Set(J.Get(pl_173, N.vel, ref S[520]), N.z, ref S[521], (dz_182 / T_180));
_ = J.Set(pl_173, N.cannonT, ref S[522], (T_180 + 0.4d));
_ = J.Set(pl_173, N.yaw, ref S[523], Lib.Atan2(dx_181, dz_182));
} else { _ = J.Set(pl_173, N.cannonT, ref S[524], ((2d * vy_175) / (31d * gk_174)));
if (J.T(J.Get(sc_170, N.to, ref S[525]))) { _ = J.M(G_172, N.hintOnce, ref S[526], "tee-short", "Not heavy enough to reach! The heavier the far pan, the harder the throw.", 8d);
}
}
_ = M_fx.burst_22(J.M(J.M(p_177, N.clone, ref S[527]), N.setY, ref S[528], (J.Yn(p_177, ref S[529]) + 0.4d)), J.O(L15, 30d, 15784080d, 7d, 0.6d, 0.45d, true));
return default(Val);
}
public static Val Tee_33_label(Val self) { Val ctx_184 = default(Val);
Val tex_185 = default(Val);
Val cur_187 = default(Val);
Val cv_183 = J.M(Lib.g_document, N.createElement, ref S[530], "canvas");
_ = J.Set(cv_183, N.width, ref S[531], 128d);
_ = J.Set(cv_183, N.height, ref S[532], 64d);
ctx_184 = J.M(cv_183, N.getContext, ref S[533], "2d");
tex_185 = (Val)new Three.CanvasTexture(cv_183);
Val sp_186 = J.M(self, N.lv, ref S[534], (Val)new Three.Sprite((Val)new Three.SpriteMaterial(J.O(L16, tex_185, true, false))));
_ = J.M(J.Get(sp_186, N.scale, ref S[535]), N.set, ref S[536], 1.6d, 0.8d, 1d);
_ = J.Set(sp_186, N.renderOrder, ref S[537], 5d);
_ = J.Set(sp_186, N.visible, ref S[538], false);
cur_187 = Val.Null;
return J.O(L17, sp_186, J.F1((_22, t_188) => { if (J.Eq(t_188, cur_187)) { return default(Val);
}
_ = (cur_187 = t_188);
_ = J.M(ctx_184, N.clearRect, ref S[539], 0d, 0d, 128d, 64d);
_ = J.Set(ctx_184, N.fillStyle, ref S[540], "rgba(20,16,10,0.72)");
_ = J.M(ctx_184, N.beginPath, ref S[541]);
_ = J.M(ctx_184, N.roundRect, ref S[542], 14d, 6d, 100d, 52d, 14d);
_ = J.M(ctx_184, N.fill, ref S[543]);
_ = J.Set(ctx_184, N.fillStyle, ref S[544], "#f6e6b8");
_ = J.Set(ctx_184, N.font, ref S[545], "600 40px Alegreya, Georgia, serif");
_ = J.Set(ctx_184, N.textAlign, ref S[546], "center");
_ = J.Set(ctx_184, N.textBaseline, ref S[547], "middle");
_ = J.M(ctx_184, N.fillText, ref S[548], t_188, 64d, 34d);
_ = J.Set(tex_185, N.needsUpdate, ref S[549], true);
return default(Val);
}));
}
public static Val Tee_33_throwV(Val self, Val diff_189) { return (Val)((14d + (6d * Lib.Min(J.N(diff_189), 3d))));
}
public static Val Tee_33_lights(Val self) { return J.Get(self, N.lamps, ref S[550]);
}
public static Val Tee_33_restore(Val self) { Val S_190 = default(Val);
S_190 = J.Get(J.Get(J.Get(self, N.G, ref S[551]), N.state, ref S[552]), N.tee, ref S[553]);
_ = J.M(J.Get(self, N.lamps, ref S[554]), N.forEach, ref S[555], J.F2((_26, l_191, i_192) => { if (J.T(J.GetK(J.Get(S_190, N.lamps, ref S[556]), i_192))) { _ = J.M(l_191, N.light, ref S[557], J.Get(self, N.G, ref S[558]), true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[559]), N.setProgress, ref S[560], J.Len(J.M(J.Get(S_190, N.lamps, ref S[561]), N.filter, ref S[562], Lib.g_Boolean)));
return default(Val);
}
public static Val Tee_33_lit(Val self, Val l_193) { Val G_194 = J.Get(self, N.G, ref S[563]);
Val S_195 = J.Get(J.Get(G_194, N.state, ref S[564]), N.tee, ref S[565]);
Val i_196 = J.M(J.Get(self, N.lampIx, ref S[566]), N.get, ref S[567], l_193);
if (J.T(J.GetK(J.Get(S_195, N.lamps, ref S[568]), i_196))) { return default(Val);
}
_ = J.SetK(J.Get(S_195, N.lamps, ref S[570]), i_196, 1d);
double n_197 = J.Len(J.M(J.Get(S_195, N.lamps, ref S[571]), N.filter, ref S[572], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[573]), N.setProgress, ref S[574], n_197);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_input.rumble_8(0.8d, 0.7d, 300d);
if ((n_197 < 3d)) { _ = J.M(J.Get(G_194, N.ui, ref S[575]), N.banner, ref S[576], "a brass lamp shines", string.Concat(J.S(n_197), " of 3"), "Its light finds the heart");
_ = J.M(J.Get(G_194, N.ui, ref S[577]), N.objective, ref S[578], string.Concat("Light the three brass lamps of Teeterfall &nbsp; ", J.S(n_197), " / 3"), 9d);
} else { _ = J.M(J.Get(G_194, N.ui, ref S[579]), N.banner, ref S[580], "all three shine", "The Scale Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_194, N.ui, ref S[581]), N.objective, ref S[582], "Wake the Scale Heart", 14d);
}
_ = J.M(G_194, N.save, ref S[583]);
return default(Val);
}
public static Val Tee_33_aimAt(Val self, Val sc_198, Val i_199) { return J.M(J.M(J.Get(J.Get(J.GetK(J.Get(sc_198, N.pans, ref S[584]), i_199), N.g, ref S[585]), N.position, ref S[586]), N.clone, ref S[587]), N.setY, ref S[588], (J.Yn(J.Get(J.Get(J.GetK(J.Get(sc_198, N.pans, ref S[589]), i_199), N.g, ref S[590]), N.position, ref S[591]), ref S[592]) + 0.6d));
}
public static Val Tee_33_fireAt(Val self, Val pos_200, Val r_201) { Val G_202 = J.Get(self, N.G, ref S[593]);
if (!J.Eq(J.Get(G_202, N.level, ref S[594]), (Val)("tee"))) { return (Val)(false);
}
bool hit_203 = false;
{ Arr t40 = J.It(J.Get(self, N.scales, ref S[595])); for (int it40 = 0; it40 < t40.n; it40++) { Val sc_204 = t40.a[it40];
{ { Arr t41 = (kept179 ??= J.It(J.A(0d, 1d))); for (int it41 = 0; it41 < t41.n; it41++) { Val i_205 = t41.a[it41];
{ Val q_206 = J.Get(J.Get(J.GetK(J.Get(sc_204, N.pans, ref S[596]), i_205), N.g, ref S[597]), N.position, ref S[598]);
if ((((J.N(J.GetK(J.Get(sc_204, N.water, ref S[600]), i_205)) > 0d) && (Lib.Hypot((J.Xn(q_206, ref S[605]) - J.Xn(pos_200, ref S[606])), (J.Zn(q_206, ref S[607]) - J.Zn(pos_200, ref S[608]))) < J.N(J.Add(r_201, (Val)(1.6d))))) && (Math.Abs((J.Yn(q_206, ref S[611]) - J.Yn(pos_200, ref S[612]))) < J.N(J.Add((Val)(2.5d), r_201))))) { _ = J.SetK(J.Get(sc_204, N.water, ref S[614]), i_205, 0d);
_ = M_audio.sfx_20((Val)("burn"), 1d);
_ = M_fx.burst_22(J.M(J.M(q_206, N.clone, ref S[615]), N.setY, ref S[616], (J.Yn(q_206, ref S[617]) + 0.5d)), J.O(L14, 30d, 15266040d, 4d, 0.9d, 0.6d, 3d));
_ = J.M(G_202, N.hintOnce, ref S[618], "tee-boil", "Fire boils the water out of a pan.", 6d);
_ = (hit_203 = true);
}
} } }
if ((J.T(J.Get(sc_204, N.tied, ref S[619])) && J.T(J.Get(sc_204, N.ropeM, ref S[620])))) { Val m_207 = J.M(J.M(J.M(v3_29, N.copy, ref S[621], J.Get(J.Get(J.GetK(J.Get(sc_204, N.pans, ref S[622]), J.Get(sc_204, N.rope, ref S[623])), N.g, ref S[624]), N.position, ref S[625])), N.add, ref S[626], J.Get(sc_204, N.stake, ref S[627])), N.multiplyScalar, ref S[628], 0.5d);
if ((J.N(J.M(m_207, N.distanceTo, ref S[630], pos_200)) < J.N(J.Add(r_201, (Val)(1.6d))))) { _ = J.M(self, N.release, ref S[631], sc_204);
_ = (hit_203 = true);
}
}
} } }
{ Arr t43 = J.It(J.Get(self, N.lamps, ref S[632])); for (int it43 = 0; it43 < t43.n; it43++) { Val l_208 = t43.a[it43];
{ if ((!J.T(J.Get(l_208, N.lit, ref S[633])) && (J.N(J.M(J.Get(l_208, N.top, ref S[636]), N.distanceTo, ref S[637], pos_200)) < J.N(J.Add(r_201, (Val)(1.6d)))))) { _ = J.M(l_208, N.light, ref S[638], G_202, true);
_ = J.Set(l_208, N.grow, ref S[639], 0d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.Get(l_208, N.top, ref S[640]), J.O(L14, 50d, 16756832d, 8d, 1.2d, 0.5d, 3d));
_ = J.M(self, N.lit, ref S[641], l_208);
_ = (hit_203 = true);
}
} } }
return (Val)(hit_203);
}
public static Val Tee_33_waterAt(Val self, Val pos_209, Val r_210) { Val G_211 = J.Get(self, N.G, ref S[642]);
if (!J.Eq(J.Get(G_211, N.level, ref S[643]), (Val)("tee"))) { return (Val)(false);
}
bool hit_212 = false;
{ Arr t44 = J.It(J.Get(self, N.scales, ref S[644])); for (int it44 = 0; it44 < t44.n; it44++) { Val sc_213 = t44.a[it44];
{ { Arr t45 = (kept180 ??= J.It(J.A(0d, 1d))); for (int it45 = 0; it45 < t45.n; it45++) { Val i_214 = t45.a[it45];
{ Val q_215 = J.Get(J.Get(J.GetK(J.Get(sc_213, N.pans, ref S[645]), i_214), N.g, ref S[646]), N.position, ref S[647]);
if (((Lib.Hypot((J.Xn(q_215, ref S[652]) - J.Xn(pos_209, ref S[653])), (J.Zn(q_215, ref S[654]) - J.Zn(pos_209, ref S[655]))) < J.N(J.Add(r_210, (Val)(1.6d)))) && (Math.Abs((J.Yn(q_215, ref S[658]) - J.Yn(pos_209, ref S[659]))) < 3d))) { if ((J.N(J.GetK(J.Get(sc_213, N.water, ref S[661]), i_214)) < 3d)) { _ = (J.N(J.SetK(J.Tmp(out Val t46, J.Get(sc_213, N.water, ref S[662])), J.Tmp(out Val t47, i_214), J.N(J.GetK(t46, t47)) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("splash"), 1d);
}
_ = M_fx.burst_22(J.M(J.M(q_215, N.clone, ref S[663]), N.setY, ref S[664], (J.Yn(q_215, ref S[665]) + 0.4d)), J.O(L18, 20d, 9097471d, 4d, 0.5d, 0.4d));
_ = J.M(G_211, N.hintOnce, ref S[666], "tee-water", "A splash of water weighs one; a pan holds three. You weigh one and a half, a stone two.", 8d);
_ = (hit_212 = true);
}
} } }
} } }
return (Val)(hit_212);
}
public static Val Tee_33_terraAt(Val self, Val t_216) { Val G_217 = J.Get(self, N.G, ref S[667]);
if (!J.Eq(J.Get(G_217, N.level, ref S[668]), (Val)("tee"))) { return (Val)(false);
}
{ Arr t48 = J.It(J.Get(self, N.scales, ref S[669])); for (int it48 = 0; it48 < t48.n; it48++) { Val sc_218 = t48.a[it48];
{ { Arr t49 = (kept181 ??= J.It(J.A(0d, 1d))); for (int it49 = 0; it49 < t49.n; it49++) { Val i_219 = t49.a[it49];
{ if ((!J.T(J.GetK(J.Get(sc_218, N.stone, ref S[670]), i_219)) && (J.N(J.M(J.M(self, N.aimAt, ref S[673], sc_218, i_219), N.distanceTo, ref S[674], t_216)) < 0.4d))) { _ = J.SetK(J.Get(sc_218, N.stone, ref S[676]), i_219, 1d);
_ = M_audio.sfx_20((Val)("terra"), 1d);
Val q_220 = J.Get(J.Get(J.GetK(J.Get(sc_218, N.pans, ref S[677]), i_219), N.g, ref S[678]), N.position, ref S[679]);
_ = M_fx.burst_22(J.M(J.M(q_220, N.clone, ref S[680]), N.setY, ref S[681], (J.Yn(q_220, ref S[682]) + 1d)), J.O(L18, 24d, 11985770d, 4d, 0.5d, 0.4d));
_ = J.M(G_217, N.hintOnce, ref S[683], "tee-stone", "Terra drops a stone into a pan: it weighs two. A gust knocks it out again.", 8d);
return (Val)(true);
}
} } }
} } }
return (Val)(false);
}
public static Val Tee_33_gust(Val self, Val pl_221, Val f_222) { Val G_223 = J.Get(self, N.G, ref S[684]);
if (!J.Eq(J.Get(G_223, N.level, ref S[685]), (Val)("tee"))) { return default(Val);
}
{ Arr t51 = J.It(J.Get(self, N.scales, ref S[686])); for (int it51 = 0; it51 < t51.n; it51++) { Val sc_224 = t51.a[it51];
{ { Arr t52 = (kept182 ??= J.It(J.A(0d, 1d))); for (int it52 = 0; it52 < t52.n; it52++) { Val i_225 = t52.a[it52];
{ if (!J.T(J.GetK(J.Get(sc_224, N.stone, ref S[687]), i_225))) { continue;
}
Val q_226 = J.Get(J.Get(J.GetK(J.Get(sc_224, N.pans, ref S[688]), i_225), N.g, ref S[689]), N.position, ref S[690]);
double dx_227 = (J.Xn(q_226, ref S[691]) - J.Xn(J.Get(pl_221, N.pos, ref S[692]), ref S[693]));
double dz_228 = (J.Zn(q_226, ref S[694]) - J.Zn(J.Get(pl_221, N.pos, ref S[695]), ref S[696]));
double d_229 = Lib.Hypot(dx_227, dz_228);
if ((J.Eq(J.Get(pl_221, N.standingOn, ref S[697]), J.Get(J.GetK(J.Get(sc_224, N.pans, ref S[698]), i_225), N.plat, ref S[699])) || (((d_229 < 14d) && (Math.Abs((J.Yn(q_226, ref S[703]) - J.Yn(J.Get(pl_221, N.pos, ref S[704]), ref S[705]))) < 9d)) && ((((dx_227 * J.Xn(f_222, ref S[708])) + (dz_228 * J.Zn(f_222, ref S[709]))) / Lib.Max(d_229, 0.01d)) > 0.5d)))) { _ = J.SetK(J.Get(sc_224, N.stone, ref S[711]), i_225, 0d);
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = M_fx.burst_22(J.M(J.M(q_226, N.clone, ref S[712]), N.setY, ref S[713], (J.Yn(q_226, ref S[714]) + 0.8d)), J.O(L18, 26d, 10525320d, 6d, 0.6d, 0.45d));
}
} } }
} } }
return default(Val);
}
public static Val Tee_33_targets(Val self, Val consider_230, Val wantFire_231, Val wantWater_232) { Val on_234 = default(Val);
Val G_233 = J.Get(self, N.G, ref S[715]);
if (!J.Eq(J.Get(G_233, N.level, ref S[716]), (Val)("tee"))) { return default(Val);
}
on_234 = J.Get(J.Get(G_233, N.player, ref S[717]), N.standingOn, ref S[718]);
double mine_235(Val sc_236) => (J.T(J.M(J.Get(sc_236, N.pans, ref S[719]), N.some, ref S[720], J.F1((_35, pn_237) => (Val)(J.Eq(J.Get(pn_237, N.plat, ref S[721]), on_234))))) ? 0.45d : 0d);
if (J.Eq(J.Get(J.Get(G_233, N.spells, ref S[722]), N.kind, ref S[723]), (Val)("terra"))) { { Arr t54 = J.It(J.Get(self, N.scales, ref S[724])); for (int it54 = 0; it54 < t54.n; it54++) { Val sc_238 = t54.a[it54];
{ { Arr t55 = (kept183 ??= J.It(J.A(0d, 1d))); for (int it55 = 0; it55 < t55.n; it55++) { Val i_239 = t55.a[it55];
{ if ((!J.T(J.GetK(J.Get(sc_238, N.stone, ref S[725]), i_239)) && !J.Eq(on_234, J.Get(J.GetK(J.Get(sc_238, N.pans, ref S[726]), i_239), N.plat, ref S[727])))) { _ = J.C(consider_230, J.M(self, N.aimAt, ref S[728], sc_238, i_239), (0.6d + mine_235(sc_238)));
}
} } }
} } }
}
if (J.T(wantWater_232)) { { Arr t56 = J.It(J.Get(self, N.scales, ref S[729])); for (int it56 = 0; it56 < t56.n; it56++) { Val sc_240 = t56.a[it56];
{ { Arr t57 = (kept184 ??= J.It(J.A(0d, 1d))); for (int it57 = 0; it57 < t57.n; it57++) { Val i_241 = t57.a[it57];
{ if (((J.N(J.GetK(J.Get(sc_240, N.water, ref S[731]), i_241)) < 3d) && !J.Eq(on_234, J.Get(J.GetK(J.Get(sc_240, N.pans, ref S[732]), i_241), N.plat, ref S[733])))) { _ = J.C(consider_230, J.M(self, N.aimAt, ref S[734], sc_240, i_241), (0.3d + mine_235(sc_240)));
}
} } }
} } }
}
if (J.T(wantFire_231)) { { Arr t58 = J.It(J.Get(self, N.lamps, ref S[735])); for (int it58 = 0; it58 < t58.n; it58++) { Val l_242 = t58.a[it58];
{ if (!J.T(J.Get(l_242, N.lit, ref S[736]))) { _ = J.C(consider_230, J.Get(l_242, N.top, ref S[737]), 0.2d);
}
} } }
{ Arr t59 = J.It(J.Get(self, N.scales, ref S[738])); for (int it59 = 0; it59 < t59.n; it59++) { Val sc_243 = t59.a[it59];
{ if ((J.T(J.Get(sc_243, N.tied, ref S[739])) && J.T(J.Get(sc_243, N.ropeM, ref S[740])))) { _ = J.C(consider_230, J.M(J.M(J.M(J.M(v3_29, N.copy, ref S[741], J.Get(J.Get(J.GetK(J.Get(sc_243, N.pans, ref S[742]), J.Get(sc_243, N.rope, ref S[743])), N.g, ref S[744]), N.position, ref S[745])), N.add, ref S[746], J.Get(sc_243, N.stake, ref S[747])), N.multiplyScalar, ref S[748], 0.5d), N.clone, ref S[749]), 0.3d);
}
} } }
}
return default(Val);
}
public static Val Tee_33_solidHit(Val self, Val pos_244) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[750]), N.level, ref S[751]), (Val)("tee"))) { return (Val)(false);
}
{ Arr t60 = J.It(J.Get(self, N.scales, ref S[752])); for (int it60 = 0; it60 < t60.n; it60++) { Val sc_245 = t60.a[it60];
{ { Arr t61 = J.It(J.Get(sc_245, N.pans, ref S[753])); for (int it61 = 0; it61 < t61.n; it61++) { Val pn_246 = t61.a[it61];
{ Val q_247 = J.Get(J.Get(pn_246, N.g, ref S[754]), N.position, ref S[755]);
if ((((Lib.Hypot((J.Xn(q_247, ref S[760]) - J.Xn(pos_244, ref S[761])), (J.Zn(q_247, ref S[762]) - J.Zn(pos_244, ref S[763]))) < 1.7d) && (J.Yn(pos_244, ref S[766]) > (J.Yn(q_247, ref S[767]) - 0.6d))) && (J.Yn(pos_244, ref S[770]) < (J.Yn(q_247, ref S[771]) + 1d)))) { return (Val)(true);
}
} } }
} } }
return (Val)(false);
}
public static Val Tee_33_interact(Val self) { return Val.Null;
}
public static Val Tee_33_update(Val self, Val dt_248) { Val G_249 = J.Get(self, N.G, ref S[772]);
_ = J.Set(self, N.t, ref S[774], J.Add(J.Get(self, N.t, ref S[773]), dt_248));
_ = J.M(J.Get(self, N.heart, ref S[775]), N.update, ref S[776], dt_248, G_249);
{ Arr t62 = J.It(J.Get(self, N.lamps, ref S[777])); for (int it62 = 0; it62 < t62.n; it62++) { Val l_250 = t62.a[it62];
{ if (J.NN(out Val t63, J.Get(l_250, N.update, ref S[778]))) { _ = J.CS(t63, l_250, dt_248, G_249); }
} } }
{ Arr t64 = J.It(J.Get(self, N.mills, ref S[779])); for (int it64 = 0; it64 < t64.n; it64++) { Val h_251 = t64.a[it64];
{ _ = J.Set(J.Tmp(out Val t65, J.Get(h_251, N.rotation, ref S[780])), N.z, ref S[782], (J.Zn(t65, ref S[781]) + (J.N(dt_248) * 0.6d)));
} } }
{ Arr t66 = J.It(J.Get(self, N.scales, ref S[783])); for (int it66 = 0; it66 < t66.n; it66++) { Val sc_252 = t66.a[it66];
{ _ = J.Set(sc_252, N.ghostT, ref S[785], (J.Gn(sc_252, N.ghostT, ref S[784]) - J.N(dt_248)));
if (((J.Gn(sc_252, N.dumpT, ref S[787]) > 0d) && (J.Set(sc_252, N.dumpT, ref S[791], (J.Gn(sc_252, N.dumpT, ref S[790]) - J.N(dt_248))) <= 0d))) { double f_256 = (1d - J.N(J.Get(sc_252, N.rope, ref S[792])));
Val q_257 = J.Get(J.Get(J.At(J.Get(sc_252, N.pans, ref S[793]), f_256), N.g, ref S[794]), N.position, ref S[795]);
if ((J.T(J.At(J.Get(sc_252, N.water, ref S[796]), f_256)) || J.T(J.At(J.Get(sc_252, N.stone, ref S[797]), f_256)))) { _ = J.SetK(J.Get(sc_252, N.water, ref S[799]), f_256, 0d);
_ = J.SetK(J.Get(sc_252, N.stone, ref S[801]), f_256, 0d);
_ = M_fx.burst_22(J.M(J.M(q_257, N.clone, ref S[802]), N.setY, ref S[803], (J.Yn(q_257, ref S[804]) + 0.5d)), J.O(L18, 30d, 9097471d, 6d, 0.6d, 0.45d));
}
}
Val tgt_253 = J.M(self, N.target, ref S[805], sc_252);
double rate_254 = ((J.Gn(sc_252, N.snapT, ref S[807]) > 0d) ? SNAP_27 : SWING_26);
_ = J.Set(sc_252, N.snapT, ref S[809], (J.Gn(sc_252, N.snapT, ref S[808]) - J.N(dt_248)));
Val was_255 = J.Get(sc_252, N.s, ref S[810]);
_ = J.Set(sc_252, N.s, ref S[814], J.Add(J.Get(sc_252, N.s, ref S[811]), (Val)((Lib.Sign((J.N(tgt_253) - J.N(J.Get(sc_252, N.s, ref S[812])))) * Lib.Min(Math.Abs((J.N(tgt_253) - J.N(J.Get(sc_252, N.s, ref S[813])))), (rate_254 * J.N(dt_248)))))));
if (((!J.Eq(was_255, J.Get(sc_252, N.s, ref S[815])) && J.Eq(J.Get(sc_252, N.s, ref S[816]), tgt_253)) && !J.Eq(tgt_253, (Val)(0d)))) { _ = M_audio.sfx_20((Val)(((J.Gn(sc_252, N.snapT, ref S[818]) > (-0.1d)) ? "clang" : "step")), 1d);
}
if ((!J.T(J.Get(sc_252, N.tied, ref S[819])) && (J.N(J.Get(sc_252, N.rope, ref S[821])) >= 0d))) { double down_258 = (J.Eq(J.Get(sc_252, N.rope, ref S[822]), (Val)(0d)) ? 1d : (-1d));
if (((Math.Abs((J.N(J.Get(sc_252, N.s, ref S[824])) - down_258)) < 0.02d) && !J.Eq(J.Get(J.Get(G_249, N.player, ref S[825]), N.standingOn, ref S[826]), J.Get(J.At(J.Get(sc_252, N.pans, ref S[827]), (1d - J.N(J.Get(sc_252, N.rope, ref S[828])))), N.plat, ref S[829])))) { if ((J.N(J.Set(sc_252, N.tieT, ref S[833], J.Add(J.Get(sc_252, N.tieT, ref S[832]), dt_248))) > 0.8d)) { _ = J.Set(sc_252, N.tied, ref S[834], true);
_ = M_fx.burst_22(J.M(J.M(J.Get(sc_252, N.stake, ref S[835]), N.clone, ref S[836]), N.setY, ref S[837], (J.Yn(J.Get(sc_252, N.stake, ref S[838]), ref S[839]) + 0.8d)), J.O(L18, 12d, 15786160d, 2d, 0.4d, 0.3d));
}
} else { _ = J.Set(sc_252, N.tieT, ref S[840], 0d);
}
}
if (J.Eq(J.Get(G_249, N.level, ref S[841]), (Val)("tee"))) { _ = J.M(self, N.pose, ref S[842], sc_252, dt_248);
}
} } }
if (!J.Eq(J.Get(G_249, N.level, ref S[843]), (Val)("tee"))) { return default(Val);
}
if ((Lib.Random() < (J.N(dt_248) * 4d))) { double a_259 = (Lib.Random() * 6.283d);
double d_260 = (Lib.Random() * 30d);
Val p_261 = J.Get(J.Get(G_249, N.player, ref S[844]), N.pos, ref S[845]);
_ = M_fx.spawn_19(J.M(v3_29, N.set, ref S[846], (J.Xn(p_261, ref S[847]) + (Lib.Cos(a_259) * d_260)), (J.Yn(p_261, ref S[848]) + (Lib.Random() * 4d)), (J.Zn(p_261, ref S[849]) + (Lib.Sin(a_259) * d_260))), J.O(L19, 0.4d, 0.2d, 0.1d), J.O(L20, 16771232d, 2.5d, 0.14d));
}
return default(Val);
}
public static string fmt_32(Val w_37) { double n_38 = Math.Floor(J.N(J.Add(w_37, (Val)(0.01d))));
bool h_39 = ((J.N(w_37) - n_38) > 0.25d);
return ((J.T(n_38) || !h_39) ? string.Concat(J.S(n_38), (h_39 ? "½" : "")) : "½");
}
public static Val orient_34(Val m_262, Val a_263, Val b_264) { Val d_265 = J.M(J.M(v3c_31, N.copy, ref S[850], b_264), N.sub, ref S[851], a_263);
double len_266 = J.N(J.M(d_265, N.length, ref S[852]));
_ = J.M(J.M(J.Get(m_262, N.position, ref S[853]), N.copy, ref S[854], a_263), N.addScaledVector, ref S[855], d_265, 0.5d);
_ = J.M(J.Get(m_262, N.scale, ref S[856]), N.set, ref S[857], 1d, Lib.Max(0.01d, len_266), 1d);
if ((len_266 > 0.0001d)) { _ = J.M(J.Get(m_262, N.quaternion, ref S[858]), N.setFromUnitVectors, ref S[859], UP_28, J.M(d_265, N.multiplyScalar, ref S[860], (1d / len_266)));
}
return default(Val);
}
public static Val snap2_35(Val p_267) { _ = J.Set(p_267, N.y, ref S[864], M_world.groundAt_132(J.Xn(p_267, ref S[861]), J.Zn(p_267, ref S[862]), (J.Yn(p_267, ref S[863]) + 6d)));
return p_267;
}
public static Val mulberry_36(double seed_268) { double a_269 = default(double);
a_269 = (double)((uint)J.I(seed_268) >> (J.I(0d) & 31));
return J.F0((_43) => { _ = (a_269 = (double)(J.I((a_269 + 1831565813d)) | J.I(0d)));
double t_270 = Lib.Imul((double)(J.I(a_269) ^ J.I((double)((uint)J.I(a_269) >> (J.I(15d) & 31)))), (double)(J.I(1d) | J.I(a_269)));
_ = (t_270 = (double)(J.I((t_270 + Lib.Imul((double)(J.I(t_270) ^ J.I((double)((uint)J.I(t_270) >> (J.I(7d) & 31)))), (double)(J.I(61d) | J.I(t_270))))) ^ J.I(t_270)));
return (Val)(((double)((uint)J.I((double)(J.I(t_270) ^ J.I((double)((uint)J.I(t_270) >> (J.I(14d) & 31))))) >> (J.I(0d) & 31)) / 4294967296d));
});
}
}
}

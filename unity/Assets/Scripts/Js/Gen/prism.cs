// Written by unity/tools/translate from src/prism.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_prism {
static readonly Site[] S = new Site[620];
static readonly Lit L0 = new Lit(N.none, N.fire, N.wind, N.water, N.stone);
static readonly Lit L1 = new Lit(N.fire, N.wind, N.water, N.stone);
static readonly Lit L2 = new Lit(N.color, N.flatShading);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L5 = new Lit(N.color, N.emissive);
static readonly Lit L6 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L7 = new Lit(N.i, N.pos, N.top, N.g, N.gem, N.glow, N.beam, N.lit, N.radius);
static readonly Lit L8 = new Lit(N.p, N.kind);
static readonly Lit L9 = new Lit(N.p, N.kind, N.onLedge);
static readonly Lit L10 = new Lit(N.color, N.emissive, N.flatShading);
static readonly Lit L11 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L12 = new Lit(N.color);
static readonly Lit L13 = new Lit(N.color, N.transparent, N.opacity, N.emissive);
static readonly Lit L14 = new Lit(N.i, N.len, N.onLedge, N.@base, N.g, N.gem, N.glow, N.arrow, N.spout, N.col, N.kind, N.dir, N.h, N.sp, N.spT, N.colH, N.spoutP, N.colP);
static readonly Lit L15 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L16 = new Lit(N.top, N.vy, N.solid);
static readonly Lit L17 = new Lit(N.x, N.y, N.z);
static readonly Lit L18 = new Lit(N.color, N.life, N.size);
static readonly Lit L19 = new Lit(N.color, N.life, N.size, N.drag);
public static Val v3_19;
public static double LIFT_20;
public static double STREAM_21;
public static double SPOUT_22;
public static double COLUMN_23;
public static Val KIND_COL_24;
public static Val KIND_NAME_25;
public static readonly Cls Prism_26 = new Cls("Prism");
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
v3_19 = (Val)new Three.Vector3();
LIFT_20 = 17d;
STREAM_21 = 70d;
SPOUT_22 = 8.6d;
COLUMN_23 = 6.2d;
KIND_COL_24 = J.O(L0, 9077928d, 16742960d, 10152191d, 3836632d, 13150328d);
KIND_NAME_25 = J.O(L1, "ember", "gale", "tide", "stone");
Prism_26.Setup(default(Val));
Prism_26.ctor = (Fn)J.F1(Prism_26_ctor).o;
Prism_26.Method(N.addCrystal, J.F1(Prism_26_addCrystal));
Prism_26.Method(N.lights, J.F0(Prism_26_lights));
Prism_26.Method(N.restore, J.F0(Prism_26_restore));
Prism_26.Method(N.setKind, J.F4(Prism_26_setKind));
Prism_26.Method(N.lightLamp, J.F2(Prism_26_lightLamp));
Prism_26.Method(N.gemAt, J.F1(Prism_26_gemAt));
Prism_26.Method(N.fireAt, J.F2(Prism_26_fireAt));
Prism_26.Method(N.waterAt, J.F2(Prism_26_waterAt));
Prism_26.Method(N.gust, J.F2(Prism_26_gust));
Prism_26.Method(N.targets, J.F3(Prism_26_targets));
Prism_26.Method(N.solidHit, J.F1(Prism_26_solidHit));
Prism_26.Method(N.interact, J.F0(Prism_26_interact));
Prism_26.Method(N.update, J.F1(Prism_26_update));
return default(Val);
}
public static Val Prism_26_ctor(Val self, Val G_29) { Val s_30 = default(Val);
Val lv_34 = default(Val);
Val stone_35 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_29);
s_30 = J.Get(G_29, N.scene, ref S[1]);
Val st_31 = J.Get(G_29, N.state, ref S[2]);
_ = J.Set(st_31, N.prism, ref S[4], (J.T(out Val t1, J.Get(st_31, N.prism, ref S[3])) ? t1 : (Val)J.O0()));
Val S_32 = J.Get(st_31, N.prism, ref S[5]);
_ = J.Set(S_32, N.lamps, ref S[7], (J.T(out Val t2, J.Get(S_32, N.lamps, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
Val I_33 = J.Set(self, N.isl, ref S[10], J.M(M_world.ISLANDS_116, N.find, ref S[8], J.F1((_2, i_50) => (Val)(J.Eq(J.Get(i_50, N.id, ref S[9]), (Val)("prism"))))));
_ = J.Set(self, N.cy, ref S[12], J.Get(I_33, N.cy, ref S[11]));
_ = J.Set(self, N.C, ref S[13], M_world.P_134((Val)("prism"), 0d, 0d, 0d));
lv_34 = J.F1((_3, o_51) => { _ = J.Set(J.Get(o_51, N.userData, ref S[15]), N.level, ref S[16], "prism");
_ = J.M(s_30, N.add, ref S[17], o_51);
return o_51;
});
stone_35 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 6969994d, true)));
Val stoneD_36 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 4865638d, true)));
_ = J.Set(self, N.colM, ref S[18], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 13150328d, true))));
Val pillar_37(Val p_52, double r_53, double h_54, Val mat_55) { Val m_56 = J.C(lv_34, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_53, (r_53 * 1.2d), (h_54 + 3d), 9d), mat_55));
_ = J.M(J.M(J.Get(m_56, N.position, ref S[19]), N.copy, ref S[20], p_52), N.setY, ref S[21], (J.Yn(p_52, ref S[22]) + ((h_54 - 3d) / 2d)));
_ = J.Set(m_56, N.castShadow, ref S[23], true);
Val pl_57 = J.O(L3, J.X(p_52, ref S[24]), J.Z(p_52, ref S[25]), r_53, (J.Yn(p_52, ref S[26]) + h_54), (J.Yn(p_52, ref S[27]) - 3d), true);
_ = J.M(J.Get(G_29, N.platforms, ref S[28]), N.push, ref S[29], pl_57);
_ = J.M(M_world.colliders_141, N.push, ref S[30], J.O(L4, J.X(p_52, ref S[31]), J.Z(p_52, ref S[32]), r_53, (J.Yn(p_52, ref S[33]) + h_54), true));
return J.M(J.M(p_52, N.clone, ref S[34]), N.setY, ref S[35], (J.Yn(p_52, ref S[36]) + h_54));
}
Val E_38 = M_world.P_134((Val)("prism"), 30d, (-4d), 0d);
Val N_39 = M_world.P_134((Val)("prism"), 0d, (-32d), 0d);
Val B_40 = M_world.P_134((Val)("prism"), (-14d), 20d, 0d);
Val eTop_41 = pillar_37(E_38, 6d, 14d, stoneD_36);
Val nTop_42 = pillar_37(N_39, 3.5d, 15d, stoneD_36);
Val bTop_43 = pillar_37(B_40, 2.2d, 9.5d, stone_35);
Val ledge_44 = M_world.PW_135("prism", ((J.Xn(N_39, ref S[37]) - J.Xn(J.Get(self, N.C, ref S[38]), ref S[39])) - 4.6d), ((J.Zn(N_39, ref S[40]) - J.Zn(J.Get(self, N.C, ref S[41]), ref S[42])) + 2.6d), 0d);
_ = J.Set(ledge_44, N.y, ref S[44], (J.Yn(N_39, ref S[43]) + 8d));
{ Val m_58 = J.C(lv_34, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.9d, 1.2d, 1d, 8d), stone_35));
_ = J.M(J.M(J.Get(m_58, N.position, ref S[45]), N.copy, ref S[46], ledge_44), N.setY, ref S[47], (J.Yn(ledge_44, ref S[48]) - 0.5d));
_ = J.M(J.Get(G_29, N.platforms, ref S[49]), N.push, ref S[50], J.O(L3, J.X(ledge_44, ref S[51]), J.Z(ledge_44, ref S[52]), 1.9d, J.Y(ledge_44, ref S[53]), (J.Yn(ledge_44, ref S[54]) - 0.4d), true));
}
Val W_45 = J.M(M_world.ISLANDS_116, N.find, ref S[55], J.F1((_5, i_59) => (Val)(J.Eq(J.Get(i_59, N.id, ref S[56]), (Val)("prismW")))));
Val wTop_46 = (Val)new Three.Vector3(J.Get(W_45, N.cx, ref S[57]), 0d, J.Get(W_45, N.cz, ref S[58]));
_ = J.Set(wTop_46, N.y, ref S[62], M_world.groundAt_132(J.Xn(wTop_46, ref S[59]), J.Zn(wTop_46, ref S[60]), (J.Gn(W_45, N.cy, ref S[61]) + 10d)));
_ = J.Set(self, N.lamps, ref S[92], J.M(J.A(eTop_41, wTop_46, nTop_42), N.map, ref S[63], J.F2((_6, p_60, i_61) => { Val g_62 = J.C(lv_34, (Val)new Three.Group());
_ = J.M(J.Get(g_62, N.position, ref S[64]), N.copy, ref S[65], p_60);
Val ped_63 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.5d, 0.7d, 1.4d, 6d), stone_35);
_ = J.Set(J.Get(ped_63, N.position, ref S[67]), N.y, ref S[68], 0.7d);
_ = J.M(g_62, N.add, ref S[69], ped_63);
Val gem_64 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.6d, 0d), (Val)new Three.MeshLambertMaterial(J.O(L5, 6971528d, 1050648d)));
_ = J.Set(J.Get(gem_64, N.position, ref S[71]), N.y, ref S[72], 2d);
_ = J.Set(J.Get(gem_64, N.scale, ref S[74]), N.y, ref S[75], 1.5d);
_ = J.M(g_62, N.add, ref S[76], gem_64);
Val glow_65 = M_fx.glowSprite_24((Val)(14731519d), 0.01d, 0.95d);
_ = J.Set(J.Get(glow_65, N.position, ref S[78]), N.y, ref S[79], 2d);
_ = J.M(g_62, N.add, ref S[80], glow_65);
_ = J.M(M_world.colliders_141, N.push, ref S[81], J.O(L6, J.X(p_60, ref S[82]), J.Z(p_60, ref S[83]), 0.6d, (J.Yn(p_60, ref S[84]) + 2.8d), (J.Yn(p_60, ref S[85]) - 1d)));
Val beam_66 = M_fx.lightBeam_29((Val)(14731519d), 40d, 1d);
_ = J.M(J.Get(beam_66, N.position, ref S[86]), N.copy, ref S[87], p_60);
_ = J.Set(beam_66, N.visible, ref S[88], false);
_ = J.C(lv_34, beam_66);
return J.O(L7, i_61, p_60, J.M(J.M(p_60, N.clone, ref S[89]), N.setY, ref S[90], (J.Yn(p_60, ref S[91]) + 2d)), g_62, gem_64, glow_65, beam_66, false, 0d);
})));
Val specs_47 = J.A(J.O(L8, M_world.P_134((Val)("prism"), 21d, (-4d), 0d), "water"), J.O(L8, M_world.P_134((Val)("prism"), (-41.5d), 1d, 0d), "none"), J.O(L8, M_world.PW_135("prism", ((J.Xn(N_39, ref S[93]) - J.Xn(J.Get(self, N.C, ref S[94]), ref S[95])) - 8.5d), ((J.Zn(N_39, ref S[96]) - J.Zn(J.Get(self, N.C, ref S[97]), ref S[98])) + 5.2d), 0d), "none"), J.O(L9, J.M(ledge_44, N.clone, ref S[99]), "none", true), J.O(L8, M_world.P_134((Val)("prism"), (-14d), 24.2d, 0d), "none"), J.O(L8, M_world.P_134((Val)("prism"), 5d, 27d, 0d), "fire"));
_ = J.Set(S_32, N.kinds, ref S[101], (J.T(out Val t8, J.Get(S_32, N.kinds, ref S[100])) ? t8 : J.A()));
_ = J.Set(S_32, N.dirs, ref S[103], (J.T(out Val t9, J.Get(S_32, N.dirs, ref S[102])) ? t9 : J.A()));
_ = J.Set(self, N.lv, ref S[104], lv_34);
_ = J.Set(self, N.crystals, ref S[105], J.A());
_ = J.M(specs_47, N.forEach, ref S[106], J.F1((_7, q_67) => J.M(self, N.addCrystal, ref S[107], q_67)));
_ = J.Set(self, N.heart, ref S[108], J.New((Val)M_entities.Heart_88, M_world.P_134((Val)("prism"), 0d, 0d, 0d), s_30, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[109]), N.mat, ref S[110]), N.color, ref S[111]), N.setHex, ref S[112], 13150463d);
{ Val Q_68 = J.Get(G_29, N.quests, ref S[113]);
_ = J.SetK(J.Get(Q_68, N.blossoms, ref S[118]), "prism-high", J.New((Val)M_quests.Blossom_17, "prism-high", "prism", J.M(J.M(bTop_43, N.clone, ref S[115]), N.setY, ref S[116], (J.Yn(bTop_43, ref S[117]) + 1.3d)), s_30));
_ = J.M(J.Get(Q_68, N.summits, ref S[119]), N.push, ref S[120], J.New((Val)M_quests.Summit_26, "prism-high", bTop_43, 1.6d));
_ = J.Set(Q_68, N.all, ref S[122], Lib.Object_values(J.Get(Q_68, N.blossoms, ref S[121])));
}
Val R_48 = mulberry_28(1717d);
{ double i_69 = 0d;
for (; (i_69 < 40d); i_69++) { { double lx_72 = default(double);
double lz_73 = default(double);
double a_70 = (J.N(J.C(R_48)) * 6.283d);
double dd_71 = (9d + (J.N(J.C(R_48)) * 34d));
lx_72 = (Lib.Cos(a_70) * dd_71);
lz_73 = (Lib.Sin(a_70) * dd_71);
if ((J.T(J.M(J.A(J.A(30d, (-4d)), J.A(0d, (-32d)), J.A((-14d), 20d), J.A(21d, (-4d)), J.A((-41.5d), 1d), J.A(5d, 27d)), N.some, ref S[123], J.F1((_8, p8_0) => { Val x_77 = J.At(p8_0, 0d);
Val z_78 = J.At(p8_0, 1d);
return (Val)((Lib.Hypot((lx_72 - J.N(x_77)), (lz_73 - J.N(z_78))) < 8d)); }))) || ((Math.Abs(lx_72) < 4d) && (lz_73 > 4d)))) { continue;
}
Val p_74 = M_world.P_134((Val)("prism"), lx_72, lz_73, 0d);
double h_75 = (1.2d + (J.N(J.C(R_48)) * 3.4d));
Val m_76 = J.C(lv_34, (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(1d, 0d), (Val)new Three.MeshLambertMaterial(J.O(L10, (J.T((i_69 % 3d)) ? 9075384d : 6998216d), 657428d, true))));
_ = J.M(J.Get(m_76, N.scale, ref S[124]), N.set, ref S[125], (0.6d + (J.N(J.C(R_48)) * 0.4d)), h_75, (0.6d + (J.N(J.C(R_48)) * 0.4d)));
_ = J.M(J.Get(m_76, N.position, ref S[126]), N.set, ref S[127], J.X(p_74, ref S[128]), (J.Yn(p_74, ref S[129]) + (h_75 * 0.7d)), J.Z(p_74, ref S[130]));
_ = J.M(J.Get(m_76, N.rotation, ref S[131]), N.set, ref S[132], ((J.N(J.C(R_48)) - 0.5d) * 0.5d), (J.N(J.C(R_48)) * 6d), ((J.N(J.C(R_48)) - 0.5d) * 0.5d));
_ = J.M(M_world.colliders_141, N.push, ref S[133], J.O(L11, J.X(p_74, ref S[134]), J.Z(p_74, ref S[135]), 0.7d, (J.Yn(p_74, ref S[136]) + (h_75 * 1.4d))));
} } }
Val foes_49 = J.M(J.A(J.A(16d, 26d, 0d), J.A((-18d), 14d, 0d), J.A(20d, (-22d), 1d), J.A((-22d), (-16d), 1d), J.A(8d, (-12d), 0d), J.A(34d, 10d, 0d)), N.map, ref S[137], J.F1((_9, p9_0) => { Val x_79 = J.At(p9_0, 0d);
Val z_80 = J.At(p9_0, 1d);
Val k_81 = J.At(p9_0, 2d);
Val g_82 = (J.T(k_81) ? J.New((Val)M_entities.Gloomwing_78, M_world.P_134((Val)("prism"), J.N(x_79), J.N(z_80), 3d), s_30, "prism") : J.New((Val)M_entities.Gloomling_70, M_world.P_134((Val)("prism"), J.N(x_79), J.N(z_80), 0d), s_30, "prism"));
_ = J.Set(J.Get(J.Get(g_82, N.obj, ref S[140]), N.userData, ref S[141]), N.level, ref S[142], "prism");
return g_82;
}));
_ = J.MN(J.Get(G_29, N.gloomlings, ref S[143]), N.push, ref S[144], J.A0().AddAll(foes_49));
_ = J.Set(self, N.t, ref S[145], 0d);
return default(Val);
}
public static Val Prism_26_addCrystal(Val self, Val q_83) { Val G_84 = J.Get(self, N.G, ref S[146]);
Val S_85 = J.Get(J.Get(G_84, N.state, ref S[147]), N.prism, ref S[148]);
Val lv_86 = J.Get(self, N.lv, ref S[149]);
double i_87 = J.Len(J.Get(self, N.crystals, ref S[150]));
Val base_88 = J.M(J.Get(q_83, N.p, ref S[151]), N.clone, ref S[152]);
if (!J.T(J.Get(q_83, N.onLedge, ref S[153]))) { _ = J.Set(base_88, N.y, ref S[157], M_world.groundAt_132(J.Xn(base_88, ref S[154]), J.Zn(base_88, ref S[155]), (J.Yn(base_88, ref S[156]) + 3d)));
}
Val g_89 = J.C(lv_86, (Val)new Three.Group());
_ = J.M(J.Get(g_89, N.position, ref S[158]), N.copy, ref S[159], base_88);
Val gem_90 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.75d, 0d), (Val)new Three.MeshLambertMaterial(J.O(L10, J.Get(KIND_COL_24, N.none, ref S[160]), 1050648d, true)));
_ = J.M(J.Get(gem_90, N.scale, ref S[161]), N.set, ref S[162], 0.9d, 2d, 0.9d);
_ = J.Set(J.Get(gem_90, N.position, ref S[164]), N.y, ref S[165], 1.6d);
_ = J.M(g_89, N.add, ref S[166], gem_90);
{ double k_97 = 0d;
for (; (k_97 < 3d); k_97++) { { Val sh_98 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.35d, 0d), J.Get(gem_90, N.material, ref S[167]));
_ = J.M(J.Get(sh_98, N.scale, ref S[168]), N.set, ref S[169], 0.8d, 1.8d, 0.8d);
double a_99 = (k_97 * 2.1d);
_ = J.M(J.Get(sh_98, N.position, ref S[170]), N.set, ref S[171], (Lib.Cos(a_99) * 0.7d), 0.6d, (Lib.Sin(a_99) * 0.7d));
_ = J.Set(J.Get(sh_98, N.rotation, ref S[173]), N.z, ref S[174], (Lib.Cos(a_99) * 0.4d));
_ = J.Set(J.Get(sh_98, N.rotation, ref S[176]), N.x, ref S[177], (Lib.Sin(a_99) * 0.4d));
_ = J.M(g_89, N.add, ref S[178], sh_98);
} } }
Val glow_91 = M_fx.glowSprite_24((Val)(16777215d), 1.8d, 0.7d);
_ = J.Set(J.Get(glow_91, N.position, ref S[180]), N.y, ref S[181], 1.6d);
_ = J.M(g_89, N.add, ref S[182], glow_91);
Val arrow_92 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.3d, 1d, 4d), (Val)new Three.MeshBasicMaterial(J.O(L12, J.Get(KIND_COL_24, N.wind, ref S[183]))));
_ = J.Set(J.Get(arrow_92, N.rotation, ref S[185]), N.x, ref S[186], (Math.PI / 2d));
_ = J.Set(J.Get(arrow_92, N.position, ref S[188]), N.y, ref S[189], 3.4d);
_ = J.Set(arrow_92, N.visible, ref S[190], false);
_ = J.M(g_89, N.add, ref S[191], arrow_92);
Val spout_93 = J.C(lv_86, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.9d, 1.5d, 1d, 12d, 1d, true), (Val)new Three.MeshLambertMaterial(J.O(L13, 6994175d, true, 0.6d, 666186d))));
_ = J.Set(spout_93, N.visible, ref S[192], false);
Val col_94 = J.C(lv_86, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.25d, 1.45d, 1d, 8d), J.Get(self, N.colM, ref S[193])));
_ = J.Set(col_94, N.visible, ref S[194], false);
_ = J.M(M_world.colliders_141, N.push, ref S[195], J.O(L6, J.X(base_88, ref S[196]), J.Z(base_88, ref S[197]), 0.55d, (J.Yn(base_88, ref S[198]) + 2.6d), (J.Yn(base_88, ref S[199]) - 1d)));
Val c_95 = J.O(L14, i_87, (J.T(out double t18, J.Gn(q_83, N.len, ref S[200])) ? t18 : STREAM_21), !!J.T(J.Get(q_83, N.onLedge, ref S[201])), base_88, g_89, gem_90, glow_91, arrow_92, spout_93, col_94, "none", (Val)new Three.Vector3(1d, 0d, 0d), 0d, 0d, 0d, 0d, J.O(L3, J.X(base_88, ref S[202]), J.Z(base_88, ref S[203]), 2.1d, J.Y(base_88, ref S[204]), (J.Yn(base_88, ref S[205]) - 0.4d), true), J.O(L3, J.X(base_88, ref S[206]), J.Z(base_88, ref S[207]), 1.3d, J.Y(base_88, ref S[208]), (J.Yn(base_88, ref S[209]) - 1d), true));
_ = J.M(J.Get(G_84, N.platforms, ref S[210]), N.push, ref S[211], J.Get(c_95, N.spoutP, ref S[212]), J.Get(c_95, N.colP, ref S[213]));
Val dd_96 = (J.T(out Val t19, J.At(J.Get(S_85, N.dirs, ref S[214]), i_87)) ? t19 : J.A(1d, 0d));
_ = J.M(self, N.setKind, ref S[215], c_95, (J.NN(out Val t20, J.At(J.Get(S_85, N.kinds, ref S[216]), i_87)) ? t20 : J.Get(q_83, N.kind, ref S[217])), (Val)new Three.Vector3(J.At(dd_96, 0d), 0d, J.At(dd_96, 1d)), true);
_ = J.M(J.Get(self, N.crystals, ref S[218]), N.push, ref S[219], c_95);
return c_95;
}
public static Val Prism_26_lights(Val self) { return J.Get(self, N.lamps, ref S[220]);
}
public static Val Prism_26_restore(Val self) { Val S_100 = default(Val);
S_100 = J.Get(J.Get(J.Get(self, N.G, ref S[221]), N.state, ref S[222]), N.prism, ref S[223]);
_ = J.M(J.Get(self, N.lamps, ref S[224]), N.forEach, ref S[225], J.F2((_13, l_101, i_102) => { if (J.T(J.GetK(J.Get(S_100, N.lamps, ref S[226]), i_102))) { _ = J.M(self, N.lightLamp, ref S[227], l_101, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[228]), N.setProgress, ref S[229], J.Len(J.M(J.Get(S_100, N.lamps, ref S[230]), N.filter, ref S[231], Lib.g_Boolean)));
return default(Val);
}
public static Val Prism_26_setKind(Val self, Val c_103, Val kind_104, Val dir_105, Val quiet_106) { Val S_107 = J.Get(J.Get(J.Get(self, N.G, ref S[232]), N.state, ref S[233]), N.prism, ref S[234]);
if ((J.Eq(J.Get(c_103, N.kind, ref S[235]), kind_104) && !J.Eq(kind_104, (Val)("wind")))) { return default(Val);
}
_ = J.Set(c_103, N.kind, ref S[236], kind_104);
_ = J.SetK(J.Get(S_107, N.kinds, ref S[239]), J.Get(c_103, N.i, ref S[238]), kind_104);
if (J.T(dir_105)) { _ = J.M(J.M(J.M(J.Get(c_103, N.dir, ref S[240]), N.copy, ref S[241], dir_105), N.setY, ref S[242], 0d), N.normalize, ref S[243]);
_ = J.SetK(J.Get(S_107, N.dirs, ref S[252]), J.Get(c_103, N.i, ref S[245]), J.A(J.N(J.M(J.X(J.Get(c_103, N.dir, ref S[246]), ref S[247]), N.toFixed, ref S[248], 3d)), J.N(J.M(J.Z(J.Get(c_103, N.dir, ref S[249]), ref S[250]), N.toFixed, ref S[251], 3d))));
}
Val col_108 = J.GetK(KIND_COL_24, kind_104);
_ = J.M(J.Get(J.Get(J.Get(c_103, N.gem, ref S[253]), N.material, ref S[254]), N.color, ref S[255]), N.setHex, ref S[256], col_108);
_ = J.M(J.Get(J.Get(J.Get(c_103, N.gem, ref S[257]), N.material, ref S[258]), N.emissive, ref S[259]), N.setHex, ref S[260], (J.Eq(kind_104, (Val)("none")) ? 1050648d : J.N(J.M(J.M((Val)new Three.Color(col_108), N.multiplyScalar, ref S[261], 0.35d), N.getHex, ref S[262]))));
_ = J.M(J.Get(J.Get(J.Get(c_103, N.glow, ref S[263]), N.material, ref S[264]), N.color, ref S[265]), N.setHex, ref S[266], col_108);
_ = J.Set(J.Get(c_103, N.arrow, ref S[268]), N.visible, ref S[269], J.Eq(kind_104, (Val)("wind")));
if (J.Eq(kind_104, (Val)("wind"))) { _ = J.M(J.Get(J.Get(c_103, N.arrow, ref S[270]), N.position, ref S[271]), N.set, ref S[272], 0d, 3.4d, 0d);
_ = J.M(J.Get(J.Get(c_103, N.arrow, ref S[273]), N.quaternion, ref S[274]), N.setFromUnitVectors, ref S[275], (Val)new Three.Vector3(0d, 1d, 0d), J.Get(c_103, N.dir, ref S[276]));
}
if (J.T(quiet_106)) { return default(Val);
}
_ = M_audio.sfx_20((J.T(out Val t24, J.GetK(J.O(L1, "brazier", "gust", "splash", "terra"), kind_104)) ? t24 : (Val)("chime")), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(c_103, N.g, ref S[277]), N.position, ref S[278]), N.clone, ref S[279]), N.setY, ref S[280], (J.Yn(J.Get(J.Get(c_103, N.g, ref S[281]), N.position, ref S[282]), ref S[283]) + 1.6d)), J.O(L15, 40d, col_108, 6d, 0.8d, 0.5d, 3d));
_ = J.M(J.Get(self, N.G, ref S[284]), N.hintOnce, ref S[285], ("prism-" + J.S(kind_104)), J.GetK(J.O(L1, "An ember crystal: its hot air carries you up.", "A gale crystal blows the way you gusted it. Glide on its wind.", "A tide crystal: ride its spout.", "A stone crystal grows a column and rides up on it."), kind_104), 7d);
_ = J.M(J.Get(self, N.G, ref S[286]), N.save, ref S[287]);
return default(Val);
}
public static Val Prism_26_lightLamp(Val self, Val l_109, Val quiet_110) { Val G_111 = J.Get(self, N.G, ref S[288]);
Val S_112 = J.Get(J.Get(G_111, N.state, ref S[289]), N.prism, ref S[290]);
_ = J.Set(l_109, N.lit, ref S[291], true);
_ = J.Set(l_109, N.radius, ref S[292], 15d);
_ = J.Set(J.Get(l_109, N.gem, ref S[294]), N.material, ref S[295], (Val)new Three.MeshBasicMaterial(J.O(L12, 15786239d)));
_ = J.Set(J.Get(l_109, N.beam, ref S[297]), N.visible, ref S[298], true);
_ = J.SetK(J.Get(S_112, N.lamps, ref S[301]), J.Get(l_109, N.i, ref S[300]), 1d);
if (J.T(quiet_110)) { return default(Val);
}
double n_113 = J.Len(J.M(J.Get(S_112, N.lamps, ref S[302]), N.filter, ref S[303], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[304]), N.setProgress, ref S[305], n_113);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_input.rumble_8(0.8d, 0.7d, 300d);
_ = M_fx.burst_22(J.Get(l_109, N.top, ref S[306]), J.O(L15, 70d, 14731519d, 8d, 1d, 0.5d, 3d));
if ((n_113 < 3d)) { _ = J.M(J.Get(G_111, N.ui, ref S[307]), N.banner, ref S[308], "a prism lamp shines", string.Concat(J.S(n_113), " of 3"), "Its light finds the heart");
_ = J.M(J.Get(G_111, N.ui, ref S[309]), N.objective, ref S[310], string.Concat("Light the three prism lamps of Prismhold &nbsp; ", J.S(n_113), " / 3"), 9d);
} else { _ = J.M(J.Get(G_111, N.ui, ref S[311]), N.banner, ref S[312], "all three shine", "The Prism Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_111, N.ui, ref S[313]), N.objective, ref S[314], "Wake the Prism Heart", 14d);
}
_ = J.M(G_111, N.save, ref S[315]);
return default(Val);
}
public static Val Prism_26_gemAt(Val self, Val c_114) { return J.M(J.M(J.Get(J.Get(c_114, N.g, ref S[316]), N.position, ref S[317]), N.clone, ref S[318]), N.setY, ref S[319], (J.Yn(J.Get(J.Get(c_114, N.g, ref S[320]), N.position, ref S[321]), ref S[322]) + 1.6d));
}
public static Val Prism_26_fireAt(Val self, Val pos_115, Val r_116) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[323]), N.level, ref S[324]), (Val)("prism"))) { return (Val)(false);
}
bool hit_117 = false;
{ Arr t28 = J.It(J.Get(self, N.lamps, ref S[325])); for (int it28 = 0; it28 < t28.n; it28++) { Val l_118 = t28.a[it28];
{ if ((!J.T(J.Get(l_118, N.lit, ref S[326])) && (J.N(J.M(J.Get(l_118, N.top, ref S[329]), N.distanceTo, ref S[330], pos_115)) < J.N(J.Add(r_116, (Val)(1.7d)))))) { _ = J.M(self, N.lightLamp, ref S[331], l_118);
_ = (hit_117 = true);
}
} } }
{ Arr t29 = J.It(J.Get(self, N.crystals, ref S[332])); for (int it29 = 0; it29 < t29.n; it29++) { Val c_119 = t29.a[it29];
{ if ((J.N(J.M(J.M(self, N.gemAt, ref S[335], c_119), N.distanceTo, ref S[336], pos_115)) < J.N(J.Add(r_116, (Val)(1.4d))))) { _ = J.M(self, N.setKind, ref S[337], c_119, "fire");
_ = (hit_117 = true);
}
} } }
return (Val)(hit_117);
}
public static Val Prism_26_waterAt(Val self, Val pos_120, Val r_121) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[338]), N.level, ref S[339]), (Val)("prism"))) { return (Val)(false);
}
bool hit_122 = false;
{ Arr t30 = J.It(J.Get(self, N.crystals, ref S[340])); for (int it30 = 0; it30 < t30.n; it30++) { Val c_123 = t30.a[it30];
{ if ((J.N(J.M(J.M(self, N.gemAt, ref S[343], c_123), N.distanceTo, ref S[344], pos_120)) < J.N(J.Add(r_121, (Val)(1.4d))))) { _ = J.M(self, N.setKind, ref S[345], c_123, "water");
_ = (hit_122 = true);
}
} } }
return (Val)(hit_122);
}
public static Val Prism_26_gust(Val self, Val pl_124, Val f_125) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[346]), N.level, ref S[347]), (Val)("prism"))) { return default(Val);
}
{ Arr t31 = J.It(J.Get(self, N.crystals, ref S[348])); for (int it31 = 0; it31 < t31.n; it31++) { Val c_126 = t31.a[it31];
{ Val q_127 = J.M(self, N.gemAt, ref S[349], c_126);
double dx_128 = (J.Xn(q_127, ref S[350]) - J.Xn(J.Get(pl_124, N.pos, ref S[351]), ref S[352]));
double dz_129 = (J.Zn(q_127, ref S[353]) - J.Zn(J.Get(pl_124, N.pos, ref S[354]), ref S[355]));
double d_130 = Lib.Hypot(dx_128, dz_129);
if ((((d_130 < 9d) && (Math.Abs(((J.Yn(q_127, ref S[359]) - J.Yn(J.Get(pl_124, N.pos, ref S[360]), ref S[361])) - 1d)) < 4d)) && ((d_130 < 2.5d) || ((((dx_128 * J.Xn(f_125, ref S[364])) + (dz_129 * J.Zn(f_125, ref S[365]))) / d_130) > 0.6d)))) { _ = J.M(self, N.setKind, ref S[366], c_126, "wind", (Val)new Three.Vector3(J.X(f_125, ref S[367]), 0d, J.Z(f_125, ref S[368])));
}
} } }
return default(Val);
}
public static Val Prism_26_targets(Val self, Val consider_131, Val wantFire_132, Val wantWater_133) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[369]), N.level, ref S[370]), (Val)("prism"))) { return default(Val);
}
Val p_134 = J.Get(J.Get(J.Get(self, N.G, ref S[371]), N.player, ref S[372]), N.pos, ref S[373]);
if (J.T(wantFire_132)) { { Arr t32 = J.It(J.Get(self, N.lamps, ref S[374])); for (int it32 = 0; it32 < t32.n; it32++) { Val l_135 = t32.a[it32];
{ if (!J.T(J.Get(l_135, N.lit, ref S[375]))) { _ = J.C(consider_131, J.Get(l_135, N.top, ref S[376]), 0.3d);
}
} } }
}
{ Arr t33 = J.It(J.Get(self, N.crystals, ref S[377])); for (int it33 = 0; it33 < t33.n; it33++) { Val c_136 = t33.a[it33];
{ Val q_137 = J.M(self, N.gemAt, ref S[378], c_136);
if ((Math.Abs((J.Yn(q_137, ref S[381]) - J.Yn(p_134, ref S[382]))) > 6d)) { continue;
}
if ((J.T(wantFire_132) && !J.Eq(J.Get(c_136, N.kind, ref S[383]), (Val)("fire")))) { _ = J.C(consider_131, q_137, 0.12d);
}
if ((J.T(wantWater_133) && !J.Eq(J.Get(c_136, N.kind, ref S[384]), (Val)("water")))) { _ = J.C(consider_131, q_137, 0.12d);
}
if (((((!J.T(wantFire_132) && !J.T(wantWater_133)) && J.Eq(G_KIND_27(J.Get(self, N.G, ref S[385])), (Val)("terra"))) && !J.Eq(J.Get(c_136, N.kind, ref S[386]), (Val)("stone"))) && !J.T(J.Get(c_136, N.onLedge, ref S[387])))) { _ = J.C(consider_131, J.Get(c_136, N.@base, ref S[388]), 0.15d);
}
} } }
return default(Val);
}
public static Val Prism_26_solidHit(Val self, Val p_138) { return (J.T(out Val t34, (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[389]), N.level, ref S[390]), (Val)("prism")))) ? J.M(J.Get(self, N.crystals, ref S[391]), N.some, ref S[392], J.F1((_22, c_139) => (Val)((J.N(J.M(J.M(self, N.gemAt, ref S[395], c_139), N.distanceTo, ref S[396], p_138)) < 1d)))) : t34);
}
public static Val Prism_26_interact(Val self) { return Val.Null;
}
public static Val Prism_26_update(Val self, Val dt_140) { Val G_141 = J.Get(self, N.G, ref S[397]);
_ = J.Set(self, N.t, ref S[399], J.Add(J.Get(self, N.t, ref S[398]), dt_140));
_ = J.M(J.Get(self, N.heart, ref S[400]), N.update, ref S[401], dt_140, G_141);
if (!J.Eq(J.Get(G_141, N.level, ref S[402]), (Val)("prism"))) { return default(Val);
}
Val pl_142 = J.Get(G_141, N.player, ref S[403]);
Val p_143 = J.Get(pl_142, N.pos, ref S[404]);
{ Arr t35 = J.It(J.Get(self, N.lamps, ref S[405])); for (int it35 = 0; it35 < t35.n; it35++) { Val l_144 = t35.a[it35];
{ _ = J.M(J.Get(J.Get(l_144, N.glow, ref S[406]), N.scale, ref S[407]), N.setScalar, ref S[408], (J.T(J.Get(l_144, N.lit, ref S[409])) ? (4d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[410])) * 3d)), J.Get(l_144, N.i, ref S[411])))) * 0.4d)) : 0.01d));
_ = J.Set(J.Tmp(out Val t36, J.Get(J.Get(l_144, N.gem, ref S[412]), N.rotation, ref S[413])), N.y, ref S[416], (J.Yn(t36, ref S[414]) + (J.N(dt_140) * (J.T(J.Get(l_144, N.lit, ref S[415])) ? 1.4d : 0.2d))));
} } }
{ Arr t37 = J.It(J.Get(J.Get(G_141, N.spells, ref S[417]), N.pillars, ref S[418])); for (int it37 = 0; it37 < t37.n; it37++) { Val q_145 = t37.a[it37];
{ if (((J.Gn(q_145, N.life, ref S[420]) > 0d) && !J.T(J.Get(q_145, N.prismSeen, ref S[421])))) { _ = J.Set(q_145, N.prismSeen, ref S[422], true);
{ Arr t38 = J.It(J.Get(self, N.crystals, ref S[423])); for (int it38 = 0; it38 < t38.n; it38++) { Val c_146 = t38.a[it38];
{ if (((Lib.Hypot((J.Xn(q_145, ref S[431]) - J.Xn(J.Get(c_146, N.@base, ref S[432]), ref S[433])), (J.Zn(q_145, ref S[434]) - J.Zn(J.Get(c_146, N.@base, ref S[435]), ref S[436]))) < (J.Gn(q_145, N.r, ref S[437]) + 2.2d)) && (J.N(J.Get(q_145, N.target, ref S[441])) > (J.Yn(J.Get(c_146, N.@base, ref S[442]), ref S[443]) - 3d)))) { _ = J.M(self, N.setKind, ref S[444], c_146, "stone");
}
} } }
}
} } }
{ Arr t39 = J.It(J.Get(self, N.crystals, ref S[445])); for (int it39 = 0; it39 < t39.n; it39++) { Val c_147 = t39.a[it39];
{ double wantCol_148 = (J.Eq(J.Get(c_147, N.kind, ref S[446]), (Val)("stone")) ? COLUMN_23 : 0d);
double before_149 = J.Gn(c_147, N.colH, ref S[447]);
_ = J.Set(c_147, N.colH, ref S[451], (J.Gn(c_147, N.colH, ref S[448]) + (Lib.Sign((wantCol_148 - J.Gn(c_147, N.colH, ref S[449]))) * Lib.Min(Math.Abs((wantCol_148 - J.Gn(c_147, N.colH, ref S[450]))), (J.N(dt_140) * 3.2d)))));
_ = J.Set(J.Get(c_147, N.col, ref S[455]), N.visible, ref S[456], (J.Gn(c_147, N.colH, ref S[454]) > 0.05d));
if (J.T(J.Get(J.Get(c_147, N.col, ref S[457]), N.visible, ref S[458]))) { _ = J.Set(J.Get(J.Get(c_147, N.col, ref S[462]), N.scale, ref S[463]), N.y, ref S[464], J.Get(c_147, N.colH, ref S[461]));
_ = J.M(J.Get(J.Get(c_147, N.col, ref S[465]), N.position, ref S[466]), N.set, ref S[467], J.X(J.Get(c_147, N.@base, ref S[468]), ref S[469]), (J.Yn(J.Get(c_147, N.@base, ref S[470]), ref S[471]) + (J.Gn(c_147, N.colH, ref S[472]) / 2d)), J.Z(J.Get(c_147, N.@base, ref S[473]), ref S[474]));
}
_ = Lib.Object_assign(J.Get(c_147, N.colP, ref S[475]), J.O(L16, (J.Yn(J.Get(c_147, N.@base, ref S[476]), ref S[477]) + J.Gn(c_147, N.colH, ref S[478])), ((J.Gn(c_147, N.colH, ref S[479]) - before_149) / Lib.Max(J.N(dt_140), 0.001d)), (J.Gn(c_147, N.colH, ref S[481]) > 0.3d)));
_ = J.Set(J.Get(J.Get(c_147, N.g, ref S[487]), N.position, ref S[488]), N.y, ref S[489], (J.Yn(J.Get(c_147, N.@base, ref S[484]), ref S[485]) + J.Gn(c_147, N.colH, ref S[486])));
if (J.Eq(J.Get(c_147, N.kind, ref S[490]), (Val)("water"))) { _ = J.Set(c_147, N.spT, ref S[492], J.Add(J.Get(c_147, N.spT, ref S[491]), dt_140));
double u_151 = (J.N(J.Get(c_147, N.spT, ref S[493])) % 8d);
double k_152 = ((u_151 < 3d) ? (u_151 / 3d) : ((u_151 < 6d) ? 1d : ((u_151 < 7.5d) ? (1d - ((u_151 - 6d) / 1.5d)) : 0d)));
double h_153 = (0.05d + ((((SPOUT_22 - 0.05d) * k_152) * k_152) * (3d - (2d * k_152))));
Val was_154 = J.Get(c_147, N.sp, ref S[494]);
_ = J.Set(c_147, N.sp, ref S[495], h_153);
_ = J.Set(J.Get(c_147, N.spout, ref S[497]), N.visible, ref S[498], true);
_ = J.Set(J.Get(J.Get(c_147, N.spout, ref S[501]), N.scale, ref S[502]), N.y, ref S[503], h_153);
_ = J.M(J.Get(J.Get(c_147, N.spout, ref S[504]), N.position, ref S[505]), N.set, ref S[506], J.X(J.Get(c_147, N.@base, ref S[507]), ref S[508]), (J.Yn(J.Get(c_147, N.@base, ref S[509]), ref S[510]) + (h_153 / 2d)), J.Z(J.Get(c_147, N.@base, ref S[511]), ref S[512]));
_ = Lib.Object_assign(J.Get(c_147, N.spoutP, ref S[513]), J.O(L16, ((J.Yn(J.Get(c_147, N.@base, ref S[514]), ref S[515]) + h_153) + J.Gn(c_147, N.colH, ref S[516])), ((h_153 - J.N(was_154)) / Lib.Max(J.N(dt_140), 0.001d)), true));
if ((Lib.Random() < (J.N(dt_140) * 20d))) { _ = M_fx.spawn_19(J.M(v3_19, N.set, ref S[517], (J.Xn(J.Get(c_147, N.@base, ref S[518]), ref S[519]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(J.Get(c_147, N.@base, ref S[520]), ref S[521]) + h_153), (J.Zn(J.Get(c_147, N.@base, ref S[522]), ref S[523]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L17, ((Lib.Random() - 0.5d) * 3d), 3d, ((Lib.Random() - 0.5d) * 3d)), J.O(L18, 10146047d, 0.6d, 0.3d));
}
} else { _ = J.Set(J.Get(c_147, N.spout, ref S[525]), N.visible, ref S[526], false);
_ = J.Set(J.Get(c_147, N.spoutP, ref S[528]), N.solid, ref S[529], false);
_ = J.Set(J.Get(c_147, N.spoutP, ref S[533]), N.top, ref S[534], (J.Yn(J.Get(c_147, N.@base, ref S[531]), ref S[532]) - 5d));
_ = J.Set(c_147, N.spT, ref S[535], 0d);
}
Val q_150 = J.M(self, N.gemAt, ref S[536], c_147);
if (J.Eq(J.Get(c_147, N.kind, ref S[537]), (Val)("fire"))) { if ((Lib.Random() < (J.N(dt_140) * 14d))) { _ = M_fx.spawn_19(J.M(v3_19, N.set, ref S[538], (J.Xn(q_150, ref S[539]) + ((Lib.Random() - 0.5d) * 2.4d)), (J.Yn(q_150, ref S[540]) + (Lib.Random() * 3d)), (J.Zn(q_150, ref S[541]) + ((Lib.Random() - 0.5d) * 2.4d))), J.O(L17, 0d, (7d + (Lib.Random() * 4d)), 0d), J.O(L18, 16752720d, 1.4d, 0.35d));
}
if ((((Lib.Hypot((J.Xn(p_143, ref S[546]) - J.Xn(q_150, ref S[547])), (J.Zn(p_143, ref S[548]) - J.Zn(q_150, ref S[549]))) < 2.6d) && (J.Yn(p_143, ref S[552]) > (J.Yn(q_150, ref S[553]) - 1.5d))) && (J.Yn(p_143, ref S[556]) < (J.Yn(q_150, ref S[557]) + LIFT_20)))) { _ = J.Set(pl_142, N.lift, ref S[559], Lib.Max(J.N((J.T(out Val t48, J.Get(pl_142, N.lift, ref S[558])) ? t48 : (Val)(0d))), 11d));
_ = J.M(G_141, N.hintOnce, ref S[560], "prism-rise", "Hold jump to glide in the hot air: it carries you up.", 6d);
}
}
if (J.Eq(J.Get(c_147, N.kind, ref S[561]), (Val)("wind"))) { double dx_155 = (J.Xn(p_143, ref S[562]) - J.Xn(q_150, ref S[563]));
double dz_156 = (J.Zn(p_143, ref S[564]) - J.Zn(q_150, ref S[565]));
double along_157 = ((dx_155 * J.Xn(J.Get(c_147, N.dir, ref S[566]), ref S[567])) + (dz_156 * J.Zn(J.Get(c_147, N.dir, ref S[568]), ref S[569])));
double across_158 = Math.Abs(((dx_155 * J.Zn(J.Get(c_147, N.dir, ref S[570]), ref S[571])) - (dz_156 * J.Xn(J.Get(c_147, N.dir, ref S[572]), ref S[573]))));
if ((Lib.Random() < (J.N(dt_140) * 24d))) { double a_159 = (Lib.Random() * J.Gn(c_147, N.len, ref S[574]));
_ = M_fx.spawn_19(J.M(v3_19, N.set, ref S[575], ((J.Xn(q_150, ref S[576]) + (J.Xn(J.Get(c_147, N.dir, ref S[577]), ref S[578]) * a_159)) + ((Lib.Random() - 0.5d) * 2.4d)), (J.Yn(q_150, ref S[579]) + ((Lib.Random() - 0.3d) * 2.4d)), ((J.Zn(q_150, ref S[580]) + (J.Zn(J.Get(c_147, N.dir, ref S[581]), ref S[582]) * a_159)) + ((Lib.Random() - 0.5d) * 2.4d))), J.O(L17, (J.Xn(J.Get(c_147, N.dir, ref S[583]), ref S[584]) * 12d), 0.3d, (J.Zn(J.Get(c_147, N.dir, ref S[585]), ref S[586]) * 12d)), J.O(L19, 14219007d, 0.9d, 0.18d, 0d));
}
if ((((((along_157 > (-1d)) && (along_157 < J.Gn(c_147, N.len, ref S[588]))) && (across_158 < 3.4d)) && (J.Yn(p_143, ref S[591]) > (J.Yn(q_150, ref S[592]) - 5d))) && (J.Yn(p_143, ref S[595]) < (J.Yn(q_150, ref S[596]) + 10d)))) { Val v_160 = J.Get(pl_142, N.vel, ref S[597]);
double push_161 = (J.T(J.Get(pl_142, N.grounded, ref S[598])) ? 3d : 10d);
double cur_162 = ((J.Xn(v_160, ref S[599]) * J.Xn(J.Get(c_147, N.dir, ref S[600]), ref S[601])) + (J.Zn(v_160, ref S[602]) * J.Zn(J.Get(c_147, N.dir, ref S[603]), ref S[604])));
if ((cur_162 < push_161)) { double k_163 = Lib.Min(1d, (J.N(dt_140) * (J.T(J.Get(pl_142, N.grounded, ref S[605])) ? 2d : 4d)));
_ = J.Set(v_160, N.x, ref S[609], (J.Xn(v_160, ref S[606]) + ((J.Xn(J.Get(c_147, N.dir, ref S[607]), ref S[608]) * (push_161 - cur_162)) * k_163)));
_ = J.Set(v_160, N.z, ref S[613], (J.Zn(v_160, ref S[610]) + ((J.Zn(J.Get(c_147, N.dir, ref S[611]), ref S[612]) * (push_161 - cur_162)) * k_163)));
}
if ((!J.T(J.Get(pl_142, N.grounded, ref S[614])) && J.T(J.Get(pl_142, N.gliding, ref S[615])))) { _ = J.Set(pl_142, N.lift, ref S[617], Lib.Max(J.N((J.T(out Val t49, J.Get(pl_142, N.lift, ref S[616])) ? t49 : (Val)(0d))), 7.6d));
}
}
}
} } }
return default(Val);
}
public static Val G_KIND_27(Val G_164) { return (J.NN(out Val t50, J.Get(G_164, N.spells, ref S[618])) ? J.Get(t50, N.kind, ref S[619]) : default(Val));
}
public static Val mulberry_28(double seed_165) { double a_166 = default(double);
a_166 = (double)((uint)J.I(seed_165) >> (J.I(0d) & 31));
return J.F0((_27) => { _ = (a_166 = (double)(J.I((a_166 + 1831565813d)) | J.I(0d)));
double t_167 = Lib.Imul((double)(J.I(a_166) ^ J.I((double)((uint)J.I(a_166) >> (J.I(15d) & 31)))), (double)(J.I(1d) | J.I(a_166)));
_ = (t_167 = (double)(J.I((t_167 + Lib.Imul((double)(J.I(t_167) ^ J.I((double)((uint)J.I(t_167) >> (J.I(7d) & 31)))), (double)(J.I(61d) | J.I(t_167))))) ^ J.I(t_167)));
return (Val)(((double)((uint)J.I((double)(J.I(t_167) ^ J.I((double)((uint)J.I(t_167) >> (J.I(14d) & 31))))) >> (J.I(0d) & 31)) / 4294967296d));
});
}
}
}

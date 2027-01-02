// Written by unity/tools/translate from src/bloom.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_bloom {
static readonly Site[] S = new Site[668];
static readonly Lit L0 = new Lit(N.color, N.flatShading);
static readonly Lit L1 = new Lit(N.color, N.flatShading, N.side);
static readonly Lit L2 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L4 = new Lit(N.color);
static readonly Lit L5 = new Lit(N.k, N.c, N.@base, N.top, N.f, N.head, N.petals, N.glow, N.dir, N.bud);
static readonly Lit L6 = new Lit(N.p, N.state, N.o, N.vine, N.grow, N.leaves, N.plats);
static readonly Lit L7 = new Lit(N.p, N.ball, N.t, N.seeds);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L9 = new Lit(N.color, N.emissive);
static readonly Lit L10 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L11 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L12 = new Lit(N.o, N.p, N.v, N.life);
static readonly Lit L13 = new Lit(N.x, N.y, N.z);
static readonly Lit L14 = new Lit(N.color, N.life, N.size, N.drag);
public static Val v3_19;
public static double MESA_H_20;
public static double MESA_R_21;
public static double LEAF_DY_22;
public static readonly Cls Bloom_24 = new Cls("Bloom");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_19 = default(Val); MESA_H_20 = default(double); MESA_R_21 = default(double); LEAF_DY_22 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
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
v3_19 = (Val)new Three.Vector3();
MESA_H_20 = 13d;
MESA_R_21 = 6.5d;
LEAF_DY_22 = 1.6d;
Bloom_24.Setup(default(Val));
Bloom_24.ctor = (Fn)J.F1(Bloom_24_ctor).o;
Bloom_24.Method(N.budMesh, J.F1(Bloom_24_budMesh));
Bloom_24.Method(N.restore, J.F0(Bloom_24_restore));
Bloom_24.Method(N.growVine, J.F1(Bloom_24_growVine));
Bloom_24.Method(N.burnVine, J.F1(Bloom_24_burnVine));
Bloom_24.Method(N.addLeaf, J.F2(Bloom_24_addLeaf));
Bloom_24.Method(N.open, J.F2(Bloom_24_open));
Bloom_24.Method(N.waterAt, J.F2(Bloom_24_waterAt));
Bloom_24.Method(N.fireAt, J.F2(Bloom_24_fireAt));
Bloom_24.Method(N.gust, J.F2(Bloom_24_gust));
Bloom_24.Method(N.targets, J.F3(Bloom_24_targets));
Bloom_24.Method(N.solidHit, J.F1(Bloom_24_solidHit));
Bloom_24.Method(N.interact, J.F0(Bloom_24_interact));
Bloom_24.Method(N.update, J.F1(Bloom_24_update));
return default(Val);
}
public static Val Bloom_24_ctor(Val self, Val G_26) { Val s_27 = default(Val);
Val I_30 = default(Val);
Val rock_32 = default(Val);
Val moss_33 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_26);
s_27 = J.Get(G_26, N.scene, ref S[1]);
Val st_28 = J.Get(G_26, N.state, ref S[2]);
_ = J.Set(st_28, N.bloom, ref S[4], (J.T(out Val t1, J.Get(st_28, N.bloom, ref S[3])) ? t1 : (Val)J.O0()));
Val B_29 = J.Get(st_28, N.bloom, ref S[5]);
_ = J.Set(B_29, N.flowers, ref S[7], (J.T(out Val t2, J.Get(B_29, N.flowers, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
I_30 = J.Set(self, N.isl, ref S[10], J.M(M_world.ISLANDS_128, N.find, ref S[8], J.F1((_2, i_37) => (Val)(J.Eq(J.Get(i_37, N.id, ref S[9]), (Val)("bloom"))))));
_ = J.Set(self, N.cy, ref S[12], J.Get(I_30, N.cy, ref S[11]));
Val lv_31(Val o_38) { _ = J.Set(J.Get(o_38, N.userData, ref S[14]), N.level, ref S[15], "bloom");
_ = J.M(s_27, N.add, ref S[16], o_38);
return o_38;
}
rock_32 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 9075304d, true)));
moss_33 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 4885050d, true)));
_ = J.Set(self, N.stem, ref S[17], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 3832362d, true))));
_ = J.Set(self, N.leafM, ref S[18], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 5943360d, true, Three.DoubleSide))));
_ = J.Set(self, N.leafGeo, ref S[19], (Val)new Three.CircleGeometry(1.15d, 7d));
_ = J.M(J.Get(self, N.leafGeo, ref S[20]), N.rotateX, ref S[21], ((-Math.PI) / 2d));
_ = J.M(J.Get(self, N.leafGeo, ref S[22]), N.scale, ref S[23], 1d, 1d, 0.75d);
_ = J.Set(self, N.mesas, ref S[94], J.M(M_world.BMESAS_39, N.map, ref S[24], J.F2((_4, m_39, k_40) => { Val c_41 = M_world.P_148((Val)("bloom"), J.Xn(m_39, ref S[25]), J.Zn(m_39, ref S[26]), 0d);
double base_42 = J.Yn(c_41, ref S[27]);
double top_43 = (base_42 + MESA_H_20);
Val g_44 = lv_31((Val)new Three.Group());
_ = J.M(J.Get(g_44, N.position, ref S[28]), N.set, ref S[29], J.X(c_41, ref S[30]), base_42, J.Z(c_41, ref S[31]));
Val col_45 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((MESA_R_21 * 0.95d), (MESA_R_21 * 1.1d), (MESA_H_20 + 3d), 12d, 4d), rock_32);
_ = J.Set(J.Get(col_45, N.position, ref S[33]), N.y, ref S[34], ((MESA_H_20 - 3d) / 2d));
_ = J.Set(col_45, N.castShadow, ref S[35], true);
_ = J.M(g_44, N.add, ref S[36], col_45);
{ Val pa_55 = J.Get(J.Get(J.Get(col_45, N.geometry, ref S[37]), N.attributes, ref S[38]), N.position, ref S[39]);
Val R2_56 = rngf_23(((J.N(k_40) * 31d) + 5d));
{ double i_57 = 0d;
for (; (i_57 < J.N(J.Get(pa_55, N.count, ref S[41]))); i_57++) { { double q_58 = (1d + ((J.N(J.C(R2_56)) - 0.5d) * 0.14d));
_ = J.M(pa_55, N.setX, ref S[42], i_57, (J.N(J.M(pa_55, N.getX, ref S[43], i_57)) * q_58));
_ = J.M(pa_55, N.setZ, ref S[44], i_57, (J.N(J.M(pa_55, N.getZ, ref S[45], i_57)) * q_58));
} } }
_ = J.M(J.Get(col_45, N.geometry, ref S[46]), N.computeVertexNormals, ref S[47]);
}
Val cap_46 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((MESA_R_21 * 1.02d), (MESA_R_21 * 0.95d), 0.6d, 12d), moss_33);
_ = J.Set(J.Get(cap_46, N.position, ref S[49]), N.y, ref S[50], (MESA_H_20 - 0.25d));
_ = J.M(g_44, N.add, ref S[51], cap_46);
_ = J.M(J.Get(G_26, N.platforms, ref S[52]), N.push, ref S[53], J.O(L2, J.X(c_41, ref S[54]), J.Z(c_41, ref S[55]), MESA_R_21, top_43, (base_42 - 3d), true));
_ = J.M(M_world.colliders_155, N.push, ref S[56], J.O(L3, J.X(c_41, ref S[57]), J.Z(c_41, ref S[58]), MESA_R_21, top_43, true));
Val f_47 = (Val)new Three.Group();
_ = J.M(J.Get(f_47, N.position, ref S[59]), N.set, ref S[60], 0d, MESA_H_20, 0d);
_ = J.M(g_44, N.add, ref S[61], f_47);
Val stalk_48 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.14d, 0.2d, 2.4d, 6d), J.Get(self, N.stem, ref S[62]));
_ = J.Set(J.Get(stalk_48, N.position, ref S[64]), N.y, ref S[65], 1.2d);
_ = J.M(f_47, N.add, ref S[66], stalk_48);
Val head_49 = (Val)new Three.Group();
_ = J.Set(J.Get(head_49, N.position, ref S[68]), N.y, ref S[69], 2.6d);
_ = J.M(f_47, N.add, ref S[70], head_49);
Val disc_50 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.55d, 10d, 8d), (Val)new Three.MeshLambertMaterial(J.O(L4, 5913114d)));
_ = J.Set(J.Get(disc_50, N.scale, ref S[72]), N.z, ref S[73], 0.5d);
_ = J.M(head_49, N.add, ref S[74], disc_50);
Val petals_51 = J.A();
{ double i_59 = 0d;
for (; (i_59 < 12d); i_59++) { { Val p_60 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.28d, 1.3d, 4d), (Val)new Three.MeshLambertMaterial(J.O(L4, 5933626d)));
_ = J.M(J.Get(p_60, N.geometry, ref S[75]), N.translate, ref S[76], 0d, 0.65d, 0d);
double a_61 = ((i_59 / 12d) * 6.283d);
Val piv_62 = (Val)new Three.Group();
_ = J.Set(J.Get(piv_62, N.rotation, ref S[78]), N.z, ref S[79], a_61);
_ = J.M(head_49, N.add, ref S[80], piv_62);
_ = J.M(piv_62, N.add, ref S[81], p_60);
_ = J.M(petals_51, N.push, ref S[82], p_60);
} } }
Val glow_52 = M_fx.glowSprite_24((Val)(16764992d), 0.01d, 0.9d);
_ = J.M(head_49, N.add, ref S[83], glow_52);
Val dir_53 = J.M((Val)new Three.Vector3(((-J.Xn(c_41, ref S[84])) + J.Gn(I_30, N.cx, ref S[85])), 0d, J.Add((Val)((-J.Zn(c_41, ref S[86]))), J.Get(I_30, N.cz, ref S[87]))), N.normalize, ref S[88]);
Val bp_54 = J.M(J.M(c_41, N.clone, ref S[89]), N.addScaledVector, ref S[90], dir_53, (MESA_R_21 + 1.4d));
_ = J.Set(bp_54, N.y, ref S[93], M_world.groundAt_145(J.Xn(bp_54, ref S[91]), J.Zn(bp_54, ref S[92]), (base_42 + 4d)));
return J.O(L5, k_40, c_41, base_42, top_43, f_47, head_49, petals_51, glow_52, dir_53, J.O(L6, bp_54, (J.Eq(k_40, (Val)(2d)) ? "soil" : "bud"), Val.Null, Val.Null, 0d, J.A(), J.A()));
})));
_ = J.M(J.Get(self, N.mesas, ref S[95]), N.forEach, ref S[96], J.F1((_5, m_63) => { _ = J.Set(J.Get(m_63, N.bud, ref S[101]), N.o, ref S[102], J.M(self, N.budMesh, ref S[98], J.Get(J.Get(m_63, N.bud, ref S[99]), N.p, ref S[100])));
return default(Val);
}));
{ Val m_64 = J.At(J.Get(self, N.mesas, ref S[103]), 1d);
Val g_65 = lv_31((Val)new Three.Group());
_ = J.M(J.Get(g_65, N.position, ref S[104]), N.copy, ref S[105], J.Get(J.Get(m_64, N.bud, ref S[106]), N.p, ref S[107]));
Val thornM_66 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 4860474d, true)));
{ double i_68 = 0d;
for (; (i_68 < 9d); i_68++) { { Val t_69 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.22d, 2.2d, 4d), thornM_66);
double a_70 = ((i_68 / 9d) * 6.283d);
_ = J.M(J.Get(t_69, N.position, ref S[108]), N.set, ref S[109], (Lib.Cos(a_70) * 0.9d), 0.9d, (Lib.Sin(a_70) * 0.9d));
_ = J.M(J.Get(t_69, N.rotation, ref S[110]), N.set, ref S[111], (Lib.Sin(a_70) * 0.6d), 0d, ((-Lib.Cos(a_70)) * 0.6d));
_ = J.M(g_65, N.add, ref S[112], t_69);
} } }
Val tangle_67 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1d, 0.22d, 5d, 10d), thornM_66);
_ = J.Set(J.Get(tangle_67, N.rotation, ref S[114]), N.x, ref S[115], (Math.PI / 2d));
_ = J.Set(J.Get(tangle_67, N.position, ref S[117]), N.y, ref S[118], 0.6d);
_ = J.M(g_65, N.add, ref S[119], tangle_67);
_ = J.Set(self, N.thorns, ref S[120], g_65);
}
{ Val m_71 = J.At(J.Get(self, N.mesas, ref S[121]), 2d);
Val p_72 = J.M(J.M(J.Get(J.Get(m_71, N.bud, ref S[122]), N.p, ref S[123]), N.clone, ref S[124]), N.addScaledVector, ref S[125], J.Get(m_71, N.dir, ref S[126]), 11d);
_ = J.Set(p_72, N.y, ref S[130], M_world.groundAt_145(J.Xn(p_72, ref S[127]), J.Zn(p_72, ref S[128]), (J.Yn(p_72, ref S[129]) + 8d)));
Val g_73 = lv_31((Val)new Three.Group());
_ = J.M(J.Get(g_73, N.position, ref S[131]), N.copy, ref S[132], p_72);
Val st2_74 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.12d, 0.18d, 1.4d, 6d), J.Get(self, N.stem, ref S[133]));
_ = J.Set(J.Get(st2_74, N.position, ref S[135]), N.y, ref S[136], 0.7d);
_ = J.M(g_73, N.add, ref S[137], st2_74);
Val ball_75 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(0.75d, 1d), (Val)new Three.MeshLambertMaterial(J.O(L0, 16052448d, true)));
_ = J.Set(J.Get(ball_75, N.position, ref S[139]), N.y, ref S[140], 1.8d);
_ = J.M(g_73, N.add, ref S[141], ball_75);
_ = J.Set(self, N.puff, ref S[145], J.O(L7, J.M(J.M(p_72, N.clone, ref S[142]), N.setY, ref S[143], (J.Yn(p_72, ref S[144]) + 1.8d)), ball_75, 0d, J.A()));
_ = J.M(M_world.colliders_155, N.push, ref S[146], J.O(L8, J.X(p_72, ref S[147]), J.Z(p_72, ref S[148]), 0.5d, (J.Yn(p_72, ref S[149]) + 2d)));
}
_ = J.Set(self, N.heart, ref S[150], J.New((Val)M_entities.Heart_92, M_world.P_148((Val)("bloom"), 0d, 0d, 0d), s_27, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[151]), N.mat, ref S[152]), N.color, ref S[153]), N.setHex, ref S[154], 7000128d);
Val R_34 = rngf_23(1313d);
Val petalC_35 = J.A(16738970d, 16760896d, 11561727d, 16747066d);
{ double i_76 = 0d;
for (; (i_76 < 26d); i_76++) { { double lx_79 = default(double);
double lz_80 = default(double);
double a_77 = (J.N(J.C(R_34)) * 6.283d);
double d_78 = (10d + (J.N(J.C(R_34)) * 34d));
lx_79 = (Lib.Cos(a_77) * d_78);
lz_80 = (Lib.Sin(a_77) * d_78);
if ((J.T(J.M(M_world.BMESAS_39, N.some, ref S[155], J.F1((_6, m_89) => (Val)((Lib.Hypot((lx_79 - J.Xn(m_89, ref S[158])), (lz_80 - J.Zn(m_89, ref S[159]))) < 9d))))) || ((Math.Abs(lx_79) < 4d) && (lz_80 > 6d)))) { continue;
}
Val p_81 = M_world.P_148((Val)("bloom"), lx_79, lz_80, 0d);
Val g_82 = lv_31((Val)new Three.Group());
_ = J.M(J.Get(g_82, N.position, ref S[160]), N.copy, ref S[161], p_81);
double h_83 = (3d + (J.N(J.C(R_34)) * 4d));
Val st3_84 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.16d, 0.3d, h_83, 6d), J.Get(self, N.stem, ref S[162]));
_ = J.Set(J.Get(st3_84, N.position, ref S[164]), N.y, ref S[165], (h_83 / 2d));
_ = J.M(g_82, N.add, ref S[166], st3_84);
Val col_85 = J.At(petalC_35, (i_76 % 4d));
Val pm_86 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, col_85, true, Three.DoubleSide)));
Val head_87 = (Val)new Three.Group();
_ = J.Set(J.Get(head_87, N.position, ref S[168]), N.y, ref S[169], h_83);
_ = J.Set(J.Get(head_87, N.rotation, ref S[171]), N.x, ref S[172], ((J.N(J.C(R_34)) - 0.5d) * 0.6d));
_ = J.M(g_82, N.add, ref S[173], head_87);
{ double j_90 = 0d;
for (; (j_90 < 6d); j_90++) { { Val pe_91 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.9d, 6d, 4d), pm_86);
_ = J.M(J.Get(pe_91, N.scale, ref S[174]), N.set, ref S[175], 0.5d, 0.15d, 1d);
double aa_92 = ((j_90 / 6d) * 6.283d);
_ = J.M(J.Get(pe_91, N.position, ref S[176]), N.set, ref S[177], (Lib.Cos(aa_92) * 0.8d), 0d, (Lib.Sin(aa_92) * 0.8d));
_ = J.Set(J.Get(pe_91, N.rotation, ref S[179]), N.y, ref S[180], (-aa_92));
_ = J.M(head_87, N.add, ref S[181], pe_91);
} } }
Val c2_88 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.4d, 8d, 6d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L4, 16769120d))));
_ = J.M(head_87, N.add, ref S[182], c2_88);
_ = J.M(M_world.colliders_155, N.push, ref S[183], J.O(L8, J.X(p_81, ref S[184]), J.Z(p_81, ref S[185]), 0.4d, (J.Yn(p_81, ref S[186]) + h_83)));
} } }
{ Val m_93 = J.At(J.Get(self, N.mesas, ref S[187]), 1d);
Val Q_94 = J.Get(G_26, N.quests, ref S[188]);
Val p_95 = J.M(J.M(J.Get(m_93, N.c, ref S[189]), N.clone, ref S[190]), N.addScaledVector, ref S[191], J.Get(m_93, N.dir, ref S[192]), (-3.4d));
_ = J.Set(p_95, N.y, ref S[194], J.Get(m_93, N.top, ref S[193]));
_ = J.SetK(J.Get(Q_94, N.blossoms, ref S[199]), "bloom-west", J.New((Val)M_quests.Blossom_17, "bloom-west", "bloom", J.M(J.M(p_95, N.clone, ref S[196]), N.setY, ref S[197], (J.Yn(p_95, ref S[198]) + 1.3d)), s_27));
_ = J.M(J.Get(Q_94, N.summits, ref S[200]), N.push, ref S[201], J.New((Val)M_quests.Summit_26, "bloom-west", p_95, 1.8d));
_ = J.Set(Q_94, N.all, ref S[203], Lib.Object_values(J.Get(Q_94, N.blossoms, ref S[202])));
}
Val foes_36 = J.M(J.A(J.A((-14d), 20d, 0d), J.A(16d, 22d, 0d), J.A((-30d), (-14d), 0d), J.A(30d, (-16d), 0d), J.A(10d, (-38d), 0d), J.A((-20d), 30d, 1d), J.A(22d, (-2d), 1d)), N.map, ref S[204], J.F1((_7, p7_0) => { Val x_96 = J.At(p7_0, 0d);
Val z_97 = J.At(p7_0, 1d);
Val k_98 = J.At(p7_0, 2d);
Val g_99 = (J.T(k_98) ? J.New((Val)M_entities.Gloomshell_84, M_world.P_148((Val)("bloom"), J.N(x_96), J.N(z_97), 0d), s_27, "bloom") : J.New((Val)M_entities.Gloomling_79, M_world.P_148((Val)("bloom"), J.N(x_96), J.N(z_97), 0d), s_27, "bloom"));
_ = J.Set(J.Get(J.Get(g_99, N.obj, ref S[207]), N.userData, ref S[208]), N.level, ref S[209], "bloom");
return g_99;
}));
_ = J.MN(J.Get(G_26, N.gloomlings, ref S[210]), N.push, ref S[211], J.A0().AddAll(foes_36));
_ = J.Set(self, N.t, ref S[212], 0d);
return default(Val);
}
public static Val Bloom_24_budMesh(Val self, Val p_100) { Val g_101 = (Val)new Three.Group();
_ = J.M(J.Get(g_101, N.position, ref S[213]), N.copy, ref S[214], p_100);
_ = J.Set(J.Get(g_101, N.userData, ref S[216]), N.level, ref S[217], "bloom");
Val b_102 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.45d, 8d, 6d), (Val)new Three.MeshLambertMaterial(J.O(L9, 8048714d, 1718794d)));
_ = J.Set(J.Get(b_102, N.scale, ref S[219]), N.y, ref S[220], 1.3d);
_ = J.Set(J.Get(b_102, N.position, ref S[222]), N.y, ref S[223], 0.4d);
_ = J.M(g_101, N.add, ref S[224], b_102);
Val soil_103 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1d, 1.1d, 0.2d, 10d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L4, 5913124d))));
_ = J.Set(J.Get(soil_103, N.position, ref S[226]), N.y, ref S[227], 0.05d);
_ = J.M(g_101, N.add, ref S[228], soil_103);
_ = J.M(J.Get(J.Get(self, N.G, ref S[229]), N.scene, ref S[230]), N.add, ref S[231], g_101);
_ = M_levels.placeNew_13(g_101);
return g_101;
}
public static Val Bloom_24_restore(Val self) { Val B_104 = default(Val);
B_104 = J.Get(J.Get(J.Get(self, N.G, ref S[232]), N.state, ref S[233]), N.bloom, ref S[234]);
if (J.T(J.Get(B_104, N.thorns, ref S[235]))) { _ = J.Set(J.Get(self, N.thorns, ref S[237]), N.visible, ref S[238], false);
}
if (J.T(J.Get(B_104, N.planted, ref S[239]))) { _ = J.Set(J.Get(J.At(J.Get(self, N.mesas, ref S[242]), 2d), N.bud, ref S[243]), N.state, ref S[244], "bud");
}
_ = J.M(J.Get(self, N.mesas, ref S[245]), N.forEach, ref S[246], J.F1((_10, m_105) => { _ = J.Set(J.At(J.Get(J.Get(J.Get(m_105, N.bud, ref S[252]), N.o, ref S[253]), N.children, ref S[254]), 0d), N.visible, ref S[255], !J.Eq(J.Get(J.Get(m_105, N.bud, ref S[250]), N.state, ref S[251]), (Val)("soil")));
if (J.T(J.GetK(J.Get(B_104, N.flowers, ref S[256]), J.Get(m_105, N.k, ref S[257])))) { _ = J.M(self, N.open, ref S[258], m_105, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[259]), N.setProgress, ref S[260], J.Len(J.M(J.Get(B_104, N.flowers, ref S[261]), N.filter, ref S[262], Lib.g_Boolean)));
return default(Val);
}
public static Val Bloom_24_growVine(Val self, Val m_106) { Val b_107 = J.Get(m_106, N.bud, ref S[263]);
if (!J.Eq(J.Get(b_107, N.state, ref S[264]), (Val)("bud"))) { return default(Val);
}
_ = J.Set(b_107, N.state, ref S[265], "growing");
_ = J.Set(b_107, N.grow, ref S[266], 0d);
_ = M_audio.sfx_20((Val)("tide"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[267]), N.hintOnce, ref S[268], "bloom-vine", "The vine climbs. Its leaves hold your weight.", 5d);
return default(Val);
}
public static Val Bloom_24_burnVine(Val self, Val m_108) { Val b_109 = J.Get(m_108, N.bud, ref S[269]);
if ((!J.Eq(J.Get(b_109, N.state, ref S[270]), (Val)("growing")) && !J.Eq(J.Get(b_109, N.state, ref S[271]), (Val)("grown")))) { return default(Val);
}
{ Arr t28 = J.It(J.Get(b_109, N.leaves, ref S[272])); for (int it28 = 0; it28 < t28.n; it28++) { Val o_110 = t28.a[it28];
{ _ = J.M(J.Get(J.Get(self, N.G, ref S[273]), N.scene, ref S[274]), N.remove, ref S[275], o_110);
} } }
{ Arr t29 = J.It(J.Get(b_109, N.plats, ref S[276])); for (int it29 = 0; it29 < t29.n; it29++) { Val p_111 = t29.a[it29];
{ double i_112 = J.N(J.M(J.Get(J.Get(self, N.G, ref S[277]), N.platforms, ref S[278]), N.indexOf, ref S[279], p_111));
if ((i_112 >= 0d)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[280]), N.platforms, ref S[281]), N.splice, ref S[282], i_112, 1d);
}
} } }
if (J.T(J.Get(b_109, N.vine, ref S[283]))) { _ = J.M(J.Get(J.Get(self, N.G, ref S[284]), N.scene, ref S[285]), N.remove, ref S[286], J.Get(b_109, N.vine, ref S[287]));
}
_ = J.Set(b_109, N.leaves, ref S[288], J.A());
_ = J.Set(b_109, N.plats, ref S[289], J.A());
_ = J.Set(b_109, N.vine, ref S[290], Val.Null);
_ = J.Set(b_109, N.state, ref S[291], "bud");
_ = M_fx.burst_22(J.M(J.M(J.Get(b_109, N.p, ref S[292]), N.clone, ref S[293]), N.setY, ref S[294], (J.Yn(J.Get(b_109, N.p, ref S[295]), ref S[296]) + 4d)), J.O(L10, 40d, 16744496d, 5d, 0.8d, 0.5d, 3d));
_ = M_audio.sfx_20((Val)("burn"), default(Val));
return default(Val);
}
public static Val Bloom_24_addLeaf(Val self, Val m_113, Val i_114) { Val b_115 = J.Get(m_113, N.bud, ref S[297]);
double side_116 = (J.T((J.N(i_114) % 2d)) ? 1d : (-1d));
Val perp_117 = (Val)new Three.Vector3((-J.Zn(J.Get(m_113, N.dir, ref S[298]), ref S[299])), 0d, J.X(J.Get(m_113, N.dir, ref S[300]), ref S[301]));
double y_118 = ((J.Yn(J.Get(b_115, N.p, ref S[302]), ref S[303]) + 0.9d) + (J.N(i_114) * LEAF_DY_22));
Val top_119 = J.Add(J.Get(m_113, N.top, ref S[304]), (Val)(0.2d));
bool last_120 = (y_118 >= (J.N(top_119) - 0.3d));
Val p_121 = J.M(J.M(J.M(J.Get(b_115, N.p, ref S[305]), N.clone, ref S[306]), N.addScaledVector, ref S[307], perp_117, (last_120 ? 0d : (side_116 * 0.75d))), N.addScaledVector, ref S[308], J.Get(m_113, N.dir, ref S[309]), (last_120 ? (-1.2d) : 0d));
_ = J.Set(p_121, N.y, ref S[310], Lib.Min(y_118, J.N(top_119)));
Val leaf_122 = (Val)new Three.Mesh(J.Get(self, N.leafGeo, ref S[311]), J.Get(self, N.leafM, ref S[312]));
_ = J.M(J.Get(leaf_122, N.position, ref S[313]), N.copy, ref S[314], p_121);
_ = J.Set(J.Get(leaf_122, N.rotation, ref S[318]), N.y, ref S[319], (Lib.Atan2(J.Xn(perp_117, ref S[316]), J.Zn(perp_117, ref S[317])) * side_116));
_ = J.Set(J.Get(leaf_122, N.userData, ref S[321]), N.level, ref S[322], "bloom");
_ = J.M(J.Get(J.Get(self, N.G, ref S[323]), N.scene, ref S[324]), N.add, ref S[325], leaf_122);
_ = M_levels.placeNew_13(leaf_122);
_ = J.M(J.Get(b_115, N.leaves, ref S[326]), N.push, ref S[327], leaf_122);
Val pl_123 = J.O(L2, J.X(p_121, ref S[328]), J.Z(p_121, ref S[329]), 1.15d, J.Y(p_121, ref S[330]), (J.Yn(p_121, ref S[331]) - 0.4d), true);
_ = J.M(J.Get(J.Get(self, N.G, ref S[332]), N.platforms, ref S[333]), N.push, ref S[334], pl_123);
_ = J.M(J.Get(b_115, N.plats, ref S[335]), N.push, ref S[336], pl_123);
return (Val)(last_120);
}
public static Val Bloom_24_open(Val self, Val m_124, Val quiet_125) { Val G_126 = J.Get(self, N.G, ref S[337]);
Val B_127 = J.Get(J.Get(G_126, N.state, ref S[338]), N.bloom, ref S[339]);
_ = J.SetK(J.Get(B_127, N.flowers, ref S[342]), J.Get(m_124, N.k, ref S[341]), 1d);
_ = J.M(J.Get(m_124, N.petals, ref S[343]), N.forEach, ref S[344], J.F1((_15, p_129) => J.M(J.Get(J.Get(p_129, N.material, ref S[345]), N.color, ref S[346]), N.setHex, ref S[347], 16760880d)));
_ = J.M(J.Get(J.Get(m_124, N.glow, ref S[348]), N.scale, ref S[349]), N.setScalar, ref S[350], 4d);
_ = J.Set(m_124, N.opened, ref S[351], true);
if (J.T(quiet_125)) { return default(Val);
}
double n_128 = J.Len(J.M(J.Get(B_127, N.flowers, ref S[352]), N.filter, ref S[353], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[354]), N.setProgress, ref S[355], n_128);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_input.rumble_8(0.7d, 0.6d, 300d);
_ = M_fx.burst_22(J.M(J.M(J.Get(m_124, N.head, ref S[356]), N.getWorldPosition, ref S[357], v3_19), N.clone, ref S[358]), J.O(L11, 70d, 16764992d, 7d, 1.1d, 0.55d));
if ((n_128 < 3d)) { _ = J.M(J.Get(G_126, N.ui, ref S[359]), N.banner, ref S[360], "a sunflower opens", string.Concat(J.S(n_128), " of 3"), "The jungle stirs");
_ = J.M(J.Get(G_126, N.ui, ref S[361]), N.objective, ref S[362], string.Concat("Open the three sunflowers of Bloomreach &nbsp; ", J.S(n_128), " / 3"), 9d);
} else { _ = J.M(J.Get(G_126, N.ui, ref S[363]), N.banner, ref S[364], "all three open", "The Bloom Heart stirs", "Go to the heart on the hill");
_ = J.M(J.Get(G_126, N.ui, ref S[365]), N.objective, ref S[366], "Wake the Bloom Heart", 14d);
}
_ = J.M(G_126, N.save, ref S[367]);
return default(Val);
}
public static Val Bloom_24_waterAt(Val self, Val pos_130, Val r_131) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[368]), N.level, ref S[369]), (Val)("bloom"))) { return (Val)(false);
}
bool hit_132 = false;
{ Arr t33 = J.It(J.Get(self, N.mesas, ref S[370])); for (int it33 = 0; it33 < t33.n; it33++) { Val m_133 = t33.a[it33];
{ if (((J.Eq(J.Get(J.Get(m_133, N.bud, ref S[371]), N.state, ref S[372]), (Val)("bud")) && !(J.Eq(J.Get(m_133, N.k, ref S[373]), (Val)(1d)) && !J.T(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[374]), N.state, ref S[375]), N.bloom, ref S[376]), N.thorns, ref S[377])))) && (J.N(J.M(J.Get(J.Get(m_133, N.bud, ref S[381]), N.p, ref S[382]), N.distanceTo, ref S[383], pos_130)) < J.N(J.Add(r_131, (Val)(1.8d)))))) { _ = J.M(self, N.growVine, ref S[384], m_133);
_ = (hit_132 = true);
}
} } }
return (Val)(hit_132);
}
public static Val Bloom_24_fireAt(Val self, Val pos_134, Val r_135) { Val G_136 = J.Get(self, N.G, ref S[385]);
if (!J.Eq(J.Get(G_136, N.level, ref S[386]), (Val)("bloom"))) { return (Val)(false);
}
bool hit_137 = false;
if ((!J.T(J.Get(J.Get(J.Get(G_136, N.state, ref S[387]), N.bloom, ref S[388]), N.thorns, ref S[389])) && (J.N(J.M(J.Get(J.Get(self, N.thorns, ref S[393]), N.position, ref S[394]), N.distanceTo, ref S[395], pos_134)) < J.N(J.Add(r_135, (Val)(2d)))))) { _ = J.Set(J.Get(J.Get(G_136, N.state, ref S[398]), N.bloom, ref S[399]), N.thorns, ref S[400], 1d);
_ = J.Set(J.Get(self, N.thorns, ref S[402]), N.visible, ref S[403], false);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(self, N.thorns, ref S[404]), N.position, ref S[405]), N.clone, ref S[406]), N.setY, ref S[407], (J.Yn(J.Get(J.Get(self, N.thorns, ref S[408]), N.position, ref S[409]), ref S[410]) + 1d)), J.O(L10, 50d, 16740384d, 5d, 0.9d, 0.5d, 3d));
_ = J.M(G_136, N.save, ref S[411]);
_ = (hit_137 = true);
}
{ Arr t36 = J.It(J.Get(self, N.mesas, ref S[412])); for (int it36 = 0; it36 < t36.n; it36++) { Val m_138 = t36.a[it36];
{ Val hp_139 = J.M(J.Get(m_138, N.head, ref S[413]), N.getWorldPosition, ref S[414], v3_19);
if ((!J.T(J.Get(m_138, N.opened, ref S[415])) && (J.N(J.M(hp_139, N.distanceTo, ref S[417], pos_134)) < J.N(J.Add(r_135, (Val)(1.6d)))))) { _ = J.M(self, N.open, ref S[418], m_138);
_ = (hit_137 = true);
} else if (J.T(J.M(J.Get(J.Get(m_138, N.bud, ref S[419]), N.leaves, ref S[420]), N.some, ref S[421], J.F1((_18, l_140) => (Val)((J.N(J.M(J.Get(l_140, N.position, ref S[424]), N.distanceTo, ref S[425], pos_134)) < J.N(J.Add(r_135, (Val)(0.8d))))))))) { _ = J.M(self, N.burnVine, ref S[426], m_138);
_ = (hit_137 = true);
}

} } }
return (Val)(hit_137);
}
public static Val Bloom_24_gust(Val self, Val pl_141, Val f_142) { Val G_143 = J.Get(self, N.G, ref S[427]);
if (!J.Eq(J.Get(G_143, N.level, ref S[428]), (Val)("bloom"))) { return default(Val);
}
Val pf_144 = J.Get(self, N.puff, ref S[429]);
double d_145 = Lib.Hypot((J.Xn(J.Get(pf_144, N.p, ref S[430]), ref S[431]) - J.Xn(J.Get(pl_141, N.pos, ref S[432]), ref S[433])), (J.Zn(J.Get(pf_144, N.p, ref S[434]), ref S[435]) - J.Zn(J.Get(pl_141, N.pos, ref S[436]), ref S[437])));
if (((d_145 < 10d) && (J.N(J.Get(pf_144, N.t, ref S[439])) <= 0d))) { _ = J.Set(pf_144, N.t, ref S[440], 3d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
{ double i_146 = 0d;
for (; (i_146 < 5d); i_146++) { { Val o_147 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.12d, 5d, 4d), (Val)new Three.MeshBasicMaterial(J.O(L4, 16777215d)));
_ = J.M(o_147, N.add, ref S[441], M_fx.glowSprite_24((Val)(16777200d), 0.8d, 0.5d));
_ = J.Set(J.Get(o_147, N.userData, ref S[443]), N.level, ref S[444], "bloom");
_ = J.M(J.Get(G_143, N.scene, ref S[445]), N.add, ref S[446], o_147);
_ = M_levels.placeNew_13(o_147);
_ = J.M(J.Get(pf_144, N.seeds, ref S[447]), N.push, ref S[448], J.O(L12, o_147, J.M(J.Get(pf_144, N.p, ref S[449]), N.clone, ref S[450]), (Val)new Three.Vector3(((J.Xn(f_142, ref S[451]) * (5d + (i_146 * 0.6d))) + (Lib.Random() - 0.5d)), (1.2d + Lib.Random()), ((J.Zn(f_142, ref S[452]) * (5d + (i_146 * 0.6d))) + (Lib.Random() - 0.5d))), 4d));
} } }
}
return default(Val);
}
public static Val Bloom_24_targets(Val self, Val consider_148, Val wantFire_149, Val wantWater_150) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[453]), N.level, ref S[454]), (Val)("bloom"))) { return default(Val);
}
{ Arr t38 = J.It(J.Get(self, N.mesas, ref S[455])); for (int it38 = 0; it38 < t38.n; it38++) { Val m_151 = t38.a[it38];
{ if (((J.T(wantWater_150) && J.Eq(J.Get(J.Get(m_151, N.bud, ref S[456]), N.state, ref S[457]), (Val)("bud"))) && !(J.Eq(J.Get(m_151, N.k, ref S[458]), (Val)(1d)) && !J.T(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[459]), N.state, ref S[460]), N.bloom, ref S[461]), N.thorns, ref S[462]))))) { _ = J.C(consider_148, J.M(J.M(J.Get(J.Get(m_151, N.bud, ref S[463]), N.p, ref S[464]), N.clone, ref S[465]), N.setY, ref S[466], (J.Yn(J.Get(J.Get(m_151, N.bud, ref S[467]), N.p, ref S[468]), ref S[469]) + 0.5d)), 0.15d);
}
if ((J.T(wantFire_149) && !J.T(J.Get(m_151, N.opened, ref S[470])))) { _ = J.C(consider_148, J.M(J.Get(m_151, N.head, ref S[471]), N.getWorldPosition, ref S[472], (Val)new Three.Vector3()), 0.1d);
}
} } }
if ((J.T(wantFire_149) && !J.T(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[473]), N.state, ref S[474]), N.bloom, ref S[475]), N.thorns, ref S[476])))) { _ = J.C(consider_148, J.M(J.M(J.Get(J.Get(self, N.thorns, ref S[477]), N.position, ref S[478]), N.clone, ref S[479]), N.setY, ref S[480], (J.Yn(J.Get(J.Get(self, N.thorns, ref S[481]), N.position, ref S[482]), ref S[483]) + 0.8d)), 0.15d);
}
return default(Val);
}
public static Val Bloom_24_solidHit(Val self, Val p_152) { return J.M(J.Get(self, N.mesas, ref S[484]), N.some, ref S[485], J.F1((_22, m_153) => (Val)((!J.T(J.Get(m_153, N.opened, ref S[486])) && (J.N(J.M(J.M(J.Get(m_153, N.head, ref S[490]), N.getWorldPosition, ref S[491], v3_19), N.distanceTo, ref S[492], p_152)) < 1.2d)))));
}
public static Val Bloom_24_interact(Val self) { return Val.Null;
}
public static Val Bloom_24_update(Val self, Val dt_154) { Val G_155 = J.Get(self, N.G, ref S[493]);
_ = J.Set(self, N.t, ref S[495], J.Add(J.Get(self, N.t, ref S[494]), dt_154));
if (!J.Eq(J.Get(G_155, N.level, ref S[496]), (Val)("bloom"))) { return default(Val);
}
{ Arr t40 = J.It(J.Get(self, N.mesas, ref S[497])); for (int it40 = 0; it40 < t40.n; it40++) { Val m_157 = t40.a[it40];
{ Val b_158 = J.Get(m_157, N.bud, ref S[498]);
_ = J.M(J.Get(J.At(J.Get(J.Get(b_158, N.o, ref S[499]), N.children, ref S[500]), 0d), N.scale, ref S[501]), N.setScalar, ref S[502], (J.Eq(J.Get(b_158, N.state, ref S[503]), (Val)("bud")) ? (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[504])) * 3d)) * 0.08d)) : 0.6d));
_ = J.Set(J.At(J.Get(J.Get(b_158, N.o, ref S[508]), N.children, ref S[509]), 0d), N.visible, ref S[510], !J.Eq(J.Get(b_158, N.state, ref S[507]), (Val)("soil")));
if (J.Eq(J.Get(b_158, N.state, ref S[511]), (Val)("growing"))) { _ = J.Set(b_158, N.grow, ref S[513], J.Add(J.Get(b_158, N.grow, ref S[512]), dt_154));
double want_159 = Math.Floor((J.N(J.Get(b_158, N.grow, ref S[514])) / 0.22d));
if (!J.T(J.Get(b_158, N.vine, ref S[515]))) { _ = J.Set(b_158, N.vine, ref S[517], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.2d, 0.3d, 1d, 6d), J.Get(self, N.stem, ref S[516])));
_ = J.M(J.Get(J.Get(b_158, N.vine, ref S[518]), N.geometry, ref S[519]), N.translate, ref S[520], 0d, 0.5d, 0d);
_ = J.M(J.Get(J.Get(b_158, N.vine, ref S[521]), N.position, ref S[522]), N.copy, ref S[523], J.Get(b_158, N.p, ref S[524]));
_ = J.Set(J.Get(J.Get(b_158, N.vine, ref S[527]), N.userData, ref S[528]), N.level, ref S[529], "bloom");
_ = J.M(J.Get(G_155, N.scene, ref S[530]), N.add, ref S[531], J.Get(b_158, N.vine, ref S[532]));
_ = M_levels.placeNew_13(J.Get(b_158, N.vine, ref S[533]));
}
while (((J.Len(J.Get(b_158, N.leaves, ref S[535])) < want_159) && J.Eq(J.Get(b_158, N.state, ref S[536]), (Val)("growing")))) { if (J.T(J.M(self, N.addLeaf, ref S[537], m_157, J.Len(J.Get(b_158, N.leaves, ref S[538]))))) { _ = J.Set(b_158, N.state, ref S[539], "grown");
}
_ = M_audio.sfx_20((Val)("pop"), 0.4d);
}
_ = J.Set(J.Get(J.Get(b_158, N.vine, ref S[546]), N.scale, ref S[547]), N.y, ref S[548], Lib.Max(0.1d, Lib.Min(((J.N(J.Get(m_157, N.top, ref S[542])) - J.Yn(J.Get(b_158, N.p, ref S[543]), ref S[544])) + 0.4d), ((J.Len(J.Get(b_158, N.leaves, ref S[545])) * LEAF_DY_22) + 0.6d))));
}
if (!J.T(J.Get(m_157, N.opened, ref S[549]))) { _ = J.Set(J.Tmp(out Val t44, J.Get(J.Get(m_157, N.head, ref S[550]), N.rotation, ref S[551])), N.y, ref S[553], (J.Yn(t44, ref S[552]) + (J.N(dt_154) * 0.3d)));
_ = J.M(J.Get(m_157, N.petals, ref S[554]), N.forEach, ref S[555], J.F2((_25, p_160, i_161) => { _ = J.Set(J.Get(J.Get(p_160, N.parent, ref S[559]), N.rotation, ref S[560]), N.x, ref S[561], (0.9d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[558])) * 1.5d)), i_161))) * 0.05d)));
return default(Val);
}));
} else { _ = J.M(J.Get(m_157, N.petals, ref S[562]), N.forEach, ref S[563], J.F1((_26, p_162) => { _ = J.Set(J.Tmp(out Val t46, J.Get(J.Get(p_162, N.parent, ref S[564]), N.rotation, ref S[565])), N.x, ref S[570], (J.Xn(t46, ref S[566]) + ((0d - J.Xn(J.Get(J.Get(p_162, N.parent, ref S[567]), N.rotation, ref S[568]), ref S[569])) * Lib.Min(1d, (J.N(dt_154) * 3d)))));
return default(Val);
}));
}
} } }
Val pf_156 = J.Get(self, N.puff, ref S[571]);
_ = J.Set(pf_156, N.t, ref S[573], (J.N(J.Get(pf_156, N.t, ref S[572])) - J.N(dt_154)));
_ = J.M(J.Get(J.Get(pf_156, N.ball, ref S[574]), N.scale, ref S[575]), N.setScalar, ref S[576], ((J.N(J.Get(pf_156, N.t, ref S[578])) > 0d) ? (0.6d + ((3d - J.N(J.Get(pf_156, N.t, ref S[579]))) * 0.13d)) : 1d));
{ Arr t47 = J.It(J.Get(pf_156, N.seeds, ref S[580])); for (int it47 = 0; it47 < t47.n; it47++) { Val sd_163 = t47.a[it47];
{ _ = J.Set(sd_163, N.life, ref S[582], (J.Gn(sd_163, N.life, ref S[581]) - J.N(dt_154)));
_ = J.Set(J.Tmp(out Val t48, J.Get(sd_163, N.v, ref S[583])), N.y, ref S[585], (J.Yn(t48, ref S[584]) - (J.N(dt_154) * 0.8d)));
_ = J.M(J.Get(sd_163, N.p, ref S[586]), N.addScaledVector, ref S[587], J.Get(sd_163, N.v, ref S[588]), dt_154);
_ = J.M(J.Get(J.Get(sd_163, N.o, ref S[589]), N.position, ref S[590]), N.copy, ref S[591], J.Get(sd_163, N.p, ref S[592]));
Val m_164 = J.At(J.Get(self, N.mesas, ref S[593]), 2d);
if ((J.Eq(J.Get(J.Get(m_164, N.bud, ref S[594]), N.state, ref S[595]), (Val)("soil")) && (Lib.Hypot((J.Xn(J.Get(sd_163, N.p, ref S[606]), ref S[607]) - J.Xn(J.Get(J.Get(m_164, N.bud, ref S[608]), N.p, ref S[609]), ref S[610])), (J.Zn(J.Get(sd_163, N.p, ref S[611]), ref S[612]) - J.Zn(J.Get(J.Get(m_164, N.bud, ref S[613]), N.p, ref S[614]), ref S[615]))) < 2.6d))) { _ = J.Set(J.Get(m_164, N.bud, ref S[617]), N.state, ref S[618], "bud");
_ = J.Set(J.Get(J.Get(G_155, N.state, ref S[621]), N.bloom, ref S[622]), N.planted, ref S[623], 1d);
_ = J.Set(sd_163, N.life, ref S[624], 0d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(m_164, N.bud, ref S[625]), N.p, ref S[626]), J.O(L10, 24d, 10157930d, 3d, 0.7d, 0.4d, 2d));
_ = J.M(J.Get(G_155, N.ui, ref S[627]), N.hint, ref S[628], "A seed takes root in the soil.", 4d);
_ = J.M(G_155, N.save, ref S[629]);
}
if ((J.Yn(J.Get(sd_163, N.p, ref S[638]), ref S[639]) < M_world.groundAt_145(J.Xn(J.Get(sd_163, N.p, ref S[640]), ref S[641]), J.Zn(J.Get(sd_163, N.p, ref S[642]), ref S[643]), (J.Yn(J.Get(sd_163, N.p, ref S[644]), ref S[645]) + 2d)))) { _ = J.Set(sd_163, N.life, ref S[646], 0d);
}
} } }
{ Arr t51 = J.It(J.Get(pf_156, N.seeds, ref S[647])); for (int it51 = 0; it51 < t51.n; it51++) { Val sd_165 = t51.a[it51];
{ if ((J.Gn(sd_165, N.life, ref S[649]) <= 0d)) { _ = J.M(J.Get(G_155, N.scene, ref S[650]), N.remove, ref S[651], J.Get(sd_165, N.o, ref S[652]));
}
} } }
_ = J.Set(pf_156, N.seeds, ref S[657], J.M(J.Get(pf_156, N.seeds, ref S[653]), N.filter, ref S[654], J.F1((_27, sd_166) => (Val)((J.Gn(sd_166, N.life, ref S[656]) > 0d)))));
if ((Lib.Random() < (J.N(dt_154) * 2d))) { _ = M_fx.spawn_19(J.M(v3_19, N.set, ref S[658], (J.Xn(J.Get(J.Get(G_155, N.player, ref S[659]), N.pos, ref S[660]), ref S[661]) + ((Lib.Random() - 0.5d) * 30d)), ((J.Yn(J.Get(J.Get(G_155, N.player, ref S[662]), N.pos, ref S[663]), ref S[664]) + 2d) + (Lib.Random() * 6d)), (J.Zn(J.Get(J.Get(G_155, N.player, ref S[665]), N.pos, ref S[666]), ref S[667]) + ((Lib.Random() - 0.5d) * 30d))), J.O(L13, 0.3d, 0.2d, 0d), J.O(L14, ((Lib.Random() < 0.5d) ? 16751312d : 16773280d), 3d, 0.25d, 0.1d));
}
return default(Val);
}
public static Val rngf_23(double seed_25) { return Lib.Quick_dice(seed_25);
}
}
}

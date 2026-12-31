// Written by unity/tools/translate from src/rime.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_rime {
static readonly Site[] S = new Site[1055];
static readonly Lit L0 = new Lit(N.period, N.on, N.push);
static readonly Lit L1 = new Lit(N.color, N.emissive, N.flatShading);
static readonly Lit L2 = new Lit(N.color, N.flatShading);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.isle, N.y);
static readonly Lit L4 = new Lit(N.color, N.transparent, N.opacity);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L6 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L7 = new Lit(N.x, N.z, N.r, N.@base, N.top, N.step);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L9 = new Lit(N.x, N.z, N.w);
static readonly Lit L10 = new Lit(N.x0, N.x1, N.z0, N.z1);
static readonly Lit L11 = new Lit(N.color);
static readonly Lit L12 = new Lit(N.html, N.act);
static readonly Lit L13 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L14 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L15 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.mesh, N.life, N.ledge);
static readonly Lit L16 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.mesh, N.life, N.floe);
static readonly Lit L17 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L18 = new Lit(N.transparent, N.depthWrite, N.blending, N.side, N.fog, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L19 = new Lit(N.uT, N.uK, N.uSeed);
static readonly Lit L20 = new Lit(N.value);
public static Val v3_21;
public static double WARM_SECS_22;
public static double GUST_DRAIN_23;
public static double BOWL_SECS_24;
public static double LEDGE_SECS_25;
public static double FLOE_SECS_26;
public static double MAX_ICE_27;
public static Val STONES_28;
public static Val BOWLS_29;
public static Val FIRES_30;
public static Val SPRING_31;
public static Val GUST_32;
public static readonly Cls Rime_35 = new Cls("Rime");
static Arr kept226;
static Arr kept227;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_21 = default(Val); WARM_SECS_22 = default(double); GUST_DRAIN_23 = default(double); BOWL_SECS_24 = default(double); LEDGE_SECS_25 = default(double); FLOE_SECS_26 = default(double); MAX_ICE_27 = default(double); STONES_28 = default(Val); BOWLS_29 = default(Val); FIRES_30 = default(Val); SPRING_31 = default(Val); GUST_32 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_flora.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_quests.Init();
Main();
}
static Val Main() { Val self = default(Val);
v3_21 = (Val)new Three.Vector3();
WARM_SECS_22 = 20d;
GUST_DRAIN_23 = 2.6d;
BOWL_SECS_24 = 34d;
LEDGE_SECS_25 = 45d;
FLOE_SECS_26 = 32d;
MAX_ICE_27 = 10d;
STONES_28 = J.A(J.A((-3d), (-16d)), J.A(3d, (-23d)), J.A((-3d), (-30d)), J.A(2d, (-36d)));
BOWLS_29 = (Val)J.A0().Add(J.A(4d, (-9d))).AddAll(J.M(STONES_28, N.map, ref S[0], J.F1((_1, p1_0) => { Val x_36 = J.At(p1_0, 0d);
Val z_37 = J.At(p1_0, 1d);
return J.A(x_36, J.Add(z_37, (Val)(3d))); }))).Add(J.A(14d, 6d)).Add(J.A((-15d), (-1d))).Add(J.A((-12d), 17d));
FIRES_30 = J.A(J.A(0d, (-41d)), J.A(J.X(M_world.RMESA_75, ref S[1]), J.Z(M_world.RMESA_75, ref S[2])), J.A(J.X(M_world.RLAKE_74, ref S[3]), J.Z(M_world.RLAKE_74, ref S[4])));
SPRING_31 = J.A(8d, 33d);
GUST_32 = J.O(L0, 8d, 3.6d, 7d);
Rime_35.Setup(default(Val));
Rime_35.ctor = (Fn)J.F1(Rime_35_ctor).o;
Rime_35.Method(N.hud, J.F0(Rime_35_hud));
Rime_35.Method(N.restore, J.F0(Rime_35_restore));
Rime_35.Method(N.interact, J.F1(Rime_35_interact));
Rime_35.Method(N.kindle, J.F2(Rime_35_kindle));
Rime_35.Method(N.inLake, J.F2(Rime_35_inLake));
Rime_35.Method(N.addIce, J.F1(Rime_35_addIce));
Rime_35.Method(N.melt, J.F1(Rime_35_melt));
Rime_35.Method(N.waterAt, J.F2(Rime_35_waterAt));
Rime_35.Method(N.fireAt, J.F2(Rime_35_fireAt));
Rime_35.Method(N.targets, J.F3(Rime_35_targets));
Rime_35.Method(N.solidHit, J.F1(Rime_35_solidHit));
Rime_35.Method(N.heat, J.F1(Rime_35_heat));
Rime_35.Method(N.update, J.F1(Rime_35_update));
Rime_35.Method(N.chill, J.F2(Rime_35_chill));
return default(Val);
}
public static Val Rime_35_ctor(Val self, Val G_45) { Val s_46 = default(Val);
Val I_51 = default(Val);
Val rock_53 = default(Val);
Val snowM_55 = default(Val);
_ = J.Set(self, N.G, ref S[5], G_45);
s_46 = J.Get(G_45, N.scene, ref S[6]);
Val Q_47 = J.Get(G_45, N.quests, ref S[7]);
Val st_48 = J.Get(G_45, N.state, ref S[8]);
_ = J.Set(st_48, N.rime, ref S[10], (J.T(out Val t1, J.Get(st_48, N.rime, ref S[9])) ? t1 : (Val)J.O0()));
Val R_49 = J.Get(st_48, N.rime, ref S[11]);
_ = J.Set(R_49, N.fires, ref S[13], (J.T(out Val t2, J.Get(R_49, N.fires, ref S[12])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(self, N.isl, ref S[16], J.M(M_world.ISLANDS_128, N.find, ref S[14], J.F1((_3, i_57) => (Val)(J.Eq(J.Get(i_57, N.id, ref S[15]), (Val)("rime"))))));
Val S_50 = J.Get(J.Get(self, N.isl, ref S[17]), N.S, ref S[18]);
I_51 = J.Get(self, N.isl, ref S[19]);
_ = J.Set(self, N.warmth, ref S[20], 1d);
_ = J.Set(self, N.ice, ref S[21], J.A());
_ = J.Set(self, N.gusting, ref S[22], false);
_ = J.Set(self, N.warmSpot, ref S[23], Val.Null);
_ = J.Set(self, N.safe, ref S[24], Val.Null);
Val ice_52 = J.Set(self, N.iceMat, ref S[25], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 12576511d, 1718872d, true))));
rock_53 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 6977680d, true)));
Val frost_54 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 10275818d, 1058362d, true)));
snowM_55 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 16054527d, true)));
{ Val c_58 = M_world.P_148((Val)("rime"), J.Xn(M_world.RLAKE_74, ref S[26]), J.Zn(M_world.RLAKE_74, ref S[27]), 0d);
_ = J.Set(self, N.lake, ref S[33], J.O(L3, J.X(c_58, ref S[28]), J.Z(c_58, ref S[29]), ((J.Gn(M_world.RLAKE_74, N.r, ref S[30]) * J.N(S_50)) + 1.6d), ((J.N(J.Get(M_world.RLAKE_74, N.isle, ref S[31])) * J.N(S_50)) + 0.2d), (J.Gn(I_51, N.cy, ref S[32]) - 1.6d)));
Val water_59 = (Val)new Three.Mesh(J.M((Val)new Three.RingGeometry((J.N(J.Get(J.Get(self, N.lake, ref S[34]), N.isle, ref S[35])) - 0.6d), ((J.Gn(M_world.RLAKE_74, N.r, ref S[36]) * J.N(S_50)) + 2.4d), 72d, 2d), N.rotateX, ref S[37], ((-Math.PI) / 2d)), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L4, 1983590d, true, 0.88d))));
_ = J.M(J.Get(water_59, N.position, ref S[38]), N.set, ref S[39], J.X(c_58, ref S[40]), J.Y(J.Get(self, N.lake, ref S[41]), ref S[42]), J.Z(c_58, ref S[43]));
_ = J.Set(J.Get(water_59, N.userData, ref S[45]), N.level, ref S[46], "rime");
_ = J.M(s_46, N.add, ref S[47], water_59);
_ = J.Set(self, N.water, ref S[48], water_59);
}
_ = J.Set(self, N.walls, ref S[49], J.A());
{ Arr t4 = J.It(J.A(J.A(M_world.RMESA_75, 9d, 11d), J.A(M_world.RSPIRE_76, 2.4d, 17d))); for (int it4 = 0; it4 < t4.n; it4++) { Val w_60 = J.At(t4.a[it4], 0d);
Val r_61 = J.At(t4.a[it4], 1d);
Val h_62 = J.At(t4.a[it4], 2d);
{ Val c_63 = M_world.P_148((Val)("rime"), J.Xn(w_60, ref S[50]), J.Zn(w_60, ref S[51]), 0d);
double base_64 = J.Yn(c_63, ref S[52]);
Val top_65 = J.Add((Val)(base_64), h_62);
Val g_66 = (Val)new Three.Group();
_ = J.M(J.Get(g_66, N.position, ref S[53]), N.set, ref S[54], J.X(c_63, ref S[55]), base_64, J.Z(c_63, ref S[56]));
_ = J.Set(J.Get(g_66, N.userData, ref S[58]), N.level, ref S[59], "rime");
_ = J.M(s_46, N.add, ref S[60], g_66);
Val col_67 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((J.N(r_61) * 0.96d), (J.N(r_61) * 1.06d), J.Add(h_62, (Val)(3d)), ((J.N(r_61) > 5d) ? 14d : 8d), 4d), frost_54);
_ = J.Set(J.Get(col_67, N.position, ref S[62]), N.y, ref S[63], ((J.N(h_62) - 3d) / 2d));
_ = J.Set(col_67, N.castShadow, ref S[65], J.Set(col_67, N.receiveShadow, ref S[64], true));
_ = J.M(g_66, N.add, ref S[66], col_67);
{ Val pa_70 = J.Get(J.Get(J.Get(col_67, N.geometry, ref S[67]), N.attributes, ref S[68]), N.position, ref S[69]);
Val R2_71 = rngf_33((J.N(r_61) * 13d));
{ double i_72 = 0d;
for (; (i_72 < J.N(J.Get(pa_70, N.count, ref S[71]))); i_72++) { { double k_73 = (1d + ((J.N(J.C(R2_71)) - 0.5d) * 0.12d));
_ = J.M(pa_70, N.setX, ref S[72], i_72, (J.N(J.M(pa_70, N.getX, ref S[73], i_72)) * k_73));
_ = J.M(pa_70, N.setZ, ref S[74], i_72, (J.N(J.M(pa_70, N.getZ, ref S[75], i_72)) * k_73));
} } }
_ = J.M(J.Get(col_67, N.geometry, ref S[76]), N.computeVertexNormals, ref S[77]);
}
Val cap_68 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((J.N(r_61) * 1.02d), (J.N(r_61) * 0.96d), 0.7d, ((J.N(r_61) > 5d) ? 14d : 8d)), snowM_55);
_ = J.Set(J.Get(cap_68, N.position, ref S[79]), N.y, ref S[80], (J.N(h_62) - 0.3d));
_ = J.Set(cap_68, N.receiveShadow, ref S[81], true);
_ = J.M(g_66, N.add, ref S[82], cap_68);
Val p_69 = J.O(L5, J.X(c_63, ref S[83]), J.Z(c_63, ref S[84]), r_61, top_65, (base_64 - 3d), true);
_ = J.M(J.Get(G_45, N.platforms, ref S[85]), N.push, ref S[86], p_69);
_ = J.M(M_world.colliders_155, N.push, ref S[87], J.O(L6, J.X(c_63, ref S[88]), J.Z(c_63, ref S[89]), r_61, top_65, true));
_ = J.M(J.Get(self, N.walls, ref S[90]), N.push, ref S[91], J.O(L7, J.X(c_63, ref S[92]), J.Z(c_63, ref S[93]), r_61, base_64, top_65, ((J.N(r_61) > 5d) ? 0.25d : 0.8d)));
} } }
{ Val sp_74 = J.At(J.Get(self, N.walls, ref S[94]), 1d);
_ = J.SetK(J.Get(Q_47, N.blossoms, ref S[99]), "rime-spire", J.New((Val)M_quests.Blossom_17, "rime-spire", "rime", (Val)new Three.Vector3(J.X(sp_74, ref S[96]), J.Add(J.Get(sp_74, N.top, ref S[97]), (Val)(1.3d)), J.Z(sp_74, ref S[98])), s_46));
_ = J.M(J.Get(Q_47, N.summits, ref S[100]), N.push, ref S[101], J.New((Val)M_quests.Summit_26, "rime-spire", (Val)new Three.Vector3(J.X(sp_74, ref S[102]), J.Get(sp_74, N.top, ref S[103]), J.Z(sp_74, ref S[104])), 2.6d));
_ = J.Set(Q_47, N.all, ref S[106], Lib.Object_values(J.Get(Q_47, N.blossoms, ref S[105])));
}
_ = J.Set(self, N.stones, ref S[143], J.M(STONES_28, N.map, ref S[107], J.F2((_4, p4_0, i_77) => { Val lx_75 = J.At(p4_0, 0d);
Val lz_76 = J.At(p4_0, 1d);
Val p_78 = M_world.P_148((Val)("rime"), J.N(lx_75), J.N(lz_76), 0d);
Val m_79 = (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(1d, 0d), rock_53);
_ = J.M(J.Get(m_79, N.scale, ref S[108]), N.set, ref S[109], 3d, 2.4d, 1.6d);
_ = J.M(J.Get(m_79, N.position, ref S[110]), N.set, ref S[111], J.X(p_78, ref S[112]), (J.Yn(p_78, ref S[113]) + 1.2d), J.Z(p_78, ref S[114]));
_ = J.Set(J.Get(m_79, N.rotation, ref S[116]), N.y, ref S[117], (J.N(i_77) * 0.7d));
_ = J.Set(m_79, N.castShadow, ref S[118], true);
_ = J.Set(J.Get(m_79, N.userData, ref S[120]), N.level, ref S[121], "rime");
_ = J.M(s_46, N.add, ref S[122], m_79);
Val sn_80 = (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(1d, 0d), snowM_55);
_ = J.M(J.Get(sn_80, N.scale, ref S[123]), N.set, ref S[124], 2.6d, 0.7d, 1.4d);
_ = J.M(J.Get(sn_80, N.position, ref S[125]), N.set, ref S[126], J.X(p_78, ref S[127]), (J.Yn(p_78, ref S[128]) + 3d), J.Z(p_78, ref S[129]));
_ = J.Set(J.Get(sn_80, N.rotation, ref S[131]), N.y, ref S[132], (J.N(i_77) * 0.7d));
_ = J.Set(J.Get(sn_80, N.userData, ref S[134]), N.level, ref S[135], "rime");
_ = J.M(s_46, N.add, ref S[136], sn_80);
_ = J.M(M_world.colliders_155, N.push, ref S[137], J.O(L8, J.X(p_78, ref S[138]), J.Z(p_78, ref S[139]), 2.2d, (J.Yn(p_78, ref S[140]) + 3.3d)));
return J.O(L9, J.X(p_78, ref S[141]), J.Z(p_78, ref S[142]), 3.2d);
})));
{ Val a_81 = M_world.P_148((Val)("rime"), (-20d), (-12d), 0d);
Val b_82 = M_world.P_148((Val)("rime"), 20d, (-46d), 0d);
_ = J.Set(self, N.field, ref S[148], J.O(L10, J.X(a_81, ref S[144]), J.X(b_82, ref S[145]), J.Z(b_82, ref S[146]), J.Z(a_81, ref S[147])));
}
Val mk_56(Val lx_83, Val lz_84, double sc_85, Val id_86) { Val p_87 = M_world.P_148((Val)("rime"), J.N(lx_83), J.N(lz_84), 0d);
Val b_88 = J.New((Val)M_entities.Brazier_49, id_86, p_87, s_46);
_ = J.M(J.Get(J.Get(b_88, N.obj, ref S[149]), N.scale, ref S[150]), N.setScalar, ref S[151], sc_85);
_ = J.Set(J.Get(b_88, N.top, ref S[154]), N.y, ref S[155], (J.Yn(p_87, ref S[153]) + (2.6d * sc_85)));
_ = J.Set(J.Get(J.Get(b_88, N.obj, ref S[158]), N.userData, ref S[159]), N.level, ref S[160], "rime");
_ = J.Set(b_88, N.isle, ref S[161], "rime");
return b_88;
}
_ = J.Set(self, N.bowls, ref S[167], J.M(BOWLS_29, N.map, ref S[162], J.F2((_6, p6_0, i_91) => { Val lx_89 = J.At(p6_0, 0d);
Val lz_90 = J.At(p6_0, 1d);
Val b_92 = mk_56(lx_89, lz_90, 0.72d, i_91);
_ = J.Set(J.Get(b_92, N.beacon, ref S[164]), N.visible, ref S[165], false);
_ = J.Set(b_92, N.life, ref S[166], 0d);
return b_92;
})));
_ = J.Set(self, N.fires, ref S[194], J.M(FIRES_30, N.map, ref S[168], J.F2((_7, p7_0, i_95) => { Val lx_93 = J.At(p7_0, 0d);
Val lz_94 = J.At(p7_0, 1d);
Val b_96 = default(Val);
if (J.Eq(i_95, (Val)(1d))) { Val w_97 = J.At(J.Get(self, N.walls, ref S[169]), 0d);
_ = (b_96 = J.New((Val)M_entities.Brazier_49, i_95, (Val)new Three.Vector3(J.X(w_97, ref S[170]), J.Get(w_97, N.top, ref S[171]), J.Z(w_97, ref S[172])), s_46));
_ = J.M(J.Get(J.Get(b_96, N.obj, ref S[173]), N.scale, ref S[174]), N.setScalar, ref S[175], 1.5d);
_ = J.Set(J.Get(b_96, N.top, ref S[178]), N.y, ref S[179], J.Add(J.Get(w_97, N.top, ref S[177]), (Val)(3.9d)));
_ = J.Set(J.Get(J.Get(b_96, N.obj, ref S[182]), N.userData, ref S[183]), N.level, ref S[184], "rime");
_ = J.Set(b_96, N.isle, ref S[185], "rime");
} else { _ = (b_96 = mk_56(lx_93, lz_94, 1.5d, i_95));
_ = J.M(M_world.colliders_155, N.push, ref S[186], J.O(L8, J.X(J.Get(b_96, N.pos, ref S[187]), ref S[188]), J.Z(J.Get(b_96, N.pos, ref S[189]), ref S[190]), 1.5d, (J.Yn(J.Get(b_96, N.pos, ref S[191]), ref S[192]) + 3.4d)));
}
_ = J.Set(b_96, N.watch, ref S[193], true);
return b_96;
})));
_ = J.MN(J.Get(G_45, N.allLamps, ref S[197]), N.push, ref S[198], J.A0().AddAll(J.Get(self, N.bowls, ref S[195])).AddAll(J.Get(self, N.fires, ref S[196])));
{ Val p_98 = M_world.P_148((Val)("rime"), J.N(J.At(SPRING_31, 0d)), J.N(J.At(SPRING_31, 1d)), 0d);
_ = J.Set(self, N.spring, ref S[199], p_98);
Val pool_99 = (Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(2.6d, 24d), N.rotateX, ref S[200], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L11, (Val)new Three.Color(0.55d, 0.9d, 1d))));
_ = J.M(J.Get(pool_99, N.position, ref S[201]), N.set, ref S[202], J.X(p_98, ref S[203]), (J.Yn(p_98, ref S[204]) + 0.06d), J.Z(p_98, ref S[205]));
_ = J.Set(J.Get(pool_99, N.userData, ref S[207]), N.level, ref S[208], "rime");
_ = J.M(s_46, N.add, ref S[209], pool_99);
Val rim_100 = (Val)new Three.Mesh(J.M((Val)new Three.TorusGeometry(2.7d, 0.45d, 6d, 20d), N.rotateX, ref S[210], (Math.PI / 2d)), rock_53);
_ = J.M(J.Get(rim_100, N.position, ref S[211]), N.set, ref S[212], J.X(p_98, ref S[213]), (J.Yn(p_98, ref S[214]) + 0.1d), J.Z(p_98, ref S[215]));
_ = J.Set(J.Get(rim_100, N.userData, ref S[217]), N.level, ref S[218], "rime");
_ = J.M(s_46, N.add, ref S[219], rim_100);
Val gl_101 = M_fx.glowSprite_24((Val)(10479871d), 7d, 0.4d);
_ = J.M(J.Get(gl_101, N.position, ref S[220]), N.set, ref S[221], J.X(p_98, ref S[222]), (J.Yn(p_98, ref S[223]) + 0.8d), J.Z(p_98, ref S[224]));
_ = J.Set(J.Get(gl_101, N.userData, ref S[226]), N.level, ref S[227], "rime");
_ = J.M(s_46, N.add, ref S[228], gl_101);
}
_ = J.Set(self, N.heart, ref S[229], J.New((Val)M_entities.Heart_88, M_world.P_148((Val)("rime"), 0d, 0d, 0d), s_46, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[230]), N.mat, ref S[231]), N.color, ref S[232]), N.setHex, ref S[233], 9418976d);
_ = J.Set(self, N.sky, ref S[234], aurora_34());
_ = J.M(J.Get(J.Get(self, N.sky, ref S[235]), N.position, ref S[236]), N.set, ref S[237], J.Get(I_51, N.cx, ref S[238]), J.Get(I_51, N.cy, ref S[239]), J.Get(I_51, N.cz, ref S[240]));
_ = J.Set(J.Get(J.Get(self, N.sky, ref S[243]), N.userData, ref S[244]), N.level, ref S[245], "rime");
_ = J.M(s_46, N.add, ref S[246], J.Get(self, N.sky, ref S[247]));
{ Val segs_103 = default(Val);
Val RR_102 = rngf_33(71d);
segs_103 = J.M(J.Get(I_51, N.paths, ref S[248]), N.flatMap, ref S[249], J.F1((_8, p_118) => J.M(J.M(p_118, N.slice, ref S[250], 1d), N.map, ref S[251], J.F2((_9, b_119, k_120) => J.A(J.GetK(p_118, k_120), b_119)))));
Val segD_104(double x_121, double z_122) => Lib.Math_minN(J.A0().AddAll(J.M(segs_103, N.map, ref S[252], J.F1((_11, p11_0) => { Val a_123 = J.At(p11_0, 0d);
Val b_124 = J.At(p11_0, 1d);
double dx_125 = (J.N(J.At(b_124, 0d)) - J.N(J.At(a_123, 0d)));
double dz_126 = (J.N(J.At(b_124, 1d)) - J.N(J.At(a_123, 1d)));
double t_127 = Lib.Max(0d, Lib.Min(1d, ((((x_121 - J.N(J.At(a_123, 0d))) * dx_125) + ((z_122 - J.N(J.At(a_123, 1d))) * dz_126)) / ((dx_125 * dx_125) + (dz_126 * dz_126)))));
return (Val)(Lib.Hypot(((x_121 - J.N(J.At(a_123, 0d))) - (dx_125 * t_127)), ((z_122 - J.N(J.At(a_123, 1d))) - (dz_126 * t_127))));
}))));
Val near_105(double lx_128, double lz_129, Val pts_130, double d_131) => J.M(pts_130, N.some, ref S[253], J.F1((_13, p13_0) => { Val x_132 = J.At(p13_0, 0d);
Val z_133 = J.At(p13_0, 1d);
return (Val)((Lib.Hypot((lx_128 - J.N(x_132)), (lz_129 - J.N(z_133))) < d_131)); }));
bool ok_106(double lx_134, double lz_135) { double d_136 = Lib.Hypot(lx_134, lz_135);
return (((((((((d_136 < (J.N(J.Get(I_51, N.R, ref S[255])) * 0.9d)) && (d_136 > 9d)) && (J.N(segD_104(lx_134, lz_135)) > 3d)) && (Lib.Hypot((lx_134 - J.Xn(M_world.RLAKE_74, ref S[259])), (lz_135 - J.Zn(M_world.RLAKE_74, ref S[260]))) > (J.Gn(M_world.RLAKE_74, N.r, ref S[261]) + 3d))) && !J.T(near_105(lx_134, lz_135, J.A(J.A(J.X(M_world.RMESA_75, ref S[262]), J.Z(M_world.RMESA_75, ref S[263]))), 9d))) && !J.T(near_105(lx_134, lz_135, J.A(J.A(J.X(M_world.RSPIRE_76, ref S[264]), J.Z(M_world.RSPIRE_76, ref S[265]))), 4d))) && !J.T(near_105(lx_134, lz_135, J.M(STONES_28, N.concat, ref S[266], BOWLS_29, FIRES_30, J.A(SPRING_31)), 4.5d))) && !((Math.Abs(lx_134) < 22d) && (lz_135 < (-12d)))) && (Lib.Hypot(lx_134, (lz_135 - 40d)) > 9d));
}
double N_107 = 110d;
Val pines_108 = J.A();
Val rocks_109 = (Val)new Three.InstancedMesh((Val)new Three.DodecahedronGeometry(1d, 0d), rock_53, 60d);
Val crys_110 = (Val)new Three.InstancedMesh((Val)new Three.OctahedronGeometry(0.55d, 0d), ice_52, 90d);
Val m4_111 = (Val)new Three.Matrix4();
Val q_112 = (Val)new Three.Quaternion();
Val sc_113 = (Val)new Three.Vector3();
Val up_114 = (Val)new Three.Vector3(0d, 1d, 0d);
double nt_115 = 0d;
double nr_116 = 0d;
double nc_117 = 0d;
{ double tries_137 = 0d;
for (; ((tries_137 < 3000d) && (((nt_115 < N_107) || (nr_116 < 60d)) || (nc_117 < 90d))); tries_137++) { { double lx_138 = (((J.N(J.C(RR_102)) * 2d) - 1d) * J.N(J.Get(I_51, N.R, ref S[267])));
double lz_139 = (((J.N(J.C(RR_102)) * 2d) - 1d) * J.N(J.Get(I_51, N.R, ref S[268])));
if (!ok_106(lx_138, lz_139)) { continue;
}
Val p_140 = M_world.P_148((Val)("rime"), lx_138, lz_139, 0d);
Val kind_141 = J.C(RR_102);
if (((J.N(kind_141) < 0.6d) && (nt_115 < N_107))) { double k_142 = (0.8d + (J.N(J.C(RR_102)) * 0.7d));
_ = J.M(q_112, N.setFromAxisAngle, ref S[269], up_114, (J.N(J.C(RR_102)) * 6d));
_ = J.M(m4_111, N.compose, ref S[270], J.M(v3_21, N.set, ref S[271], J.X(p_140, ref S[272]), (J.Yn(p_140, ref S[273]) - 0.1d), J.Z(p_140, ref S[274])), q_112, J.M(sc_113, N.set, ref S[275], k_142, (k_142 * (0.9d + (J.N(J.C(RR_102)) * 0.4d))), k_142));
_ = J.M(pines_108, N.push, ref S[276], J.M(J.M(m4_111, N.clone, ref S[277]), N.scale, ref S[278], J.M(sc_113, N.setScalar, ref S[279], 6.2d)));
nt_115++;
_ = J.M(M_world.colliders_155, N.push, ref S[280], J.O(L8, J.X(p_140, ref S[281]), J.Z(p_140, ref S[282]), (0.5d * k_142), (J.Yn(p_140, ref S[283]) + (5d * k_142))));
} else if (((J.N(kind_141) < 0.8d) && (nr_116 < 60d))) { _ = J.M(q_112, N.setFromEuler, ref S[284], (Val)new Three.Euler(J.C(RR_102), (J.N(J.C(RR_102)) * 6d), J.C(RR_102)));
_ = J.M(m4_111, N.compose, ref S[285], J.M(v3_21, N.set, ref S[286], J.X(p_140, ref S[287]), (J.Yn(p_140, ref S[288]) + 0.1d), J.Z(p_140, ref S[289])), q_112, J.M(sc_113, N.set, ref S[290], (0.7d + (J.N(J.C(RR_102)) * 1.2d)), (0.5d + (J.N(J.C(RR_102)) * 0.8d)), (0.7d + (J.N(J.C(RR_102)) * 1.1d))));
_ = J.M(rocks_109, N.setMatrixAt, ref S[291], nr_116++, m4_111);
} else if ((nc_117 < 90d)) { { double j_143 = 0d;
for (; ((j_143 < 3d) && (nc_117 < 90d)); j_143++) { { double x_144 = (J.Xn(p_140, ref S[292]) + ((J.N(J.C(RR_102)) - 0.5d) * 2.4d));
double z_145 = (J.Zn(p_140, ref S[293]) + ((J.N(J.C(RR_102)) - 0.5d) * 2.4d));
double y_146 = M_world.groundAt_145(x_144, z_145, (J.Yn(p_140, ref S[294]) + 3d));
double h_147 = (0.8d + (J.N(J.C(RR_102)) * 1.8d));
_ = J.M(q_112, N.setFromEuler, ref S[295], (Val)new Three.Euler(((J.N(J.C(RR_102)) - 0.5d) * 0.6d), (J.N(J.C(RR_102)) * 6d), ((J.N(J.C(RR_102)) - 0.5d) * 0.6d)));
_ = J.M(m4_111, N.compose, ref S[296], J.M(v3_21, N.set, ref S[297], x_144, (y_146 + (h_147 * 0.35d)), z_145), q_112, J.M(sc_113, N.set, ref S[298], (0.6d + (J.N(J.C(RR_102)) * 0.4d)), h_147, (0.6d + (J.N(J.C(RR_102)) * 0.4d))));
_ = J.M(crys_110, N.setMatrixAt, ref S[299], nc_117++, m4_111);
} } }
}


} } }
_ = J.Set(rocks_109, N.count, ref S[300], nr_116);
_ = J.Set(crys_110, N.count, ref S[301], nc_117);
_ = J.Set(rocks_109, N.castShadow, ref S[303], J.Set(crys_110, N.castShadow, ref S[302], true));
{ Arr t24 = J.It((Val)J.A0().AddAll(M_flora.plant_22(s_46, "pine", pines_108, J.A(16777215d, 15922938d, 15134452d), rngf_33(72d), (J.NN(out Val t25, J.Get(G_45, N.quality, ref S[304])) ? J.N(t25) : 1d), true)).Add(rocks_109).Add(crys_110)); for (int it24 = 0; it24 < t24.n; it24++) { Val im_148 = t24.a[it24];
{ _ = J.Set(J.Get(im_148, N.userData, ref S[306]), N.level, ref S[307], "rime");
_ = J.M(s_46, N.add, ref S[308], im_148);
} } }
}
{ Arr t27 = (kept226 ??= J.It(J.A(J.A(0d, (-13d), 1.2d), J.A((-1d), (-20d), 1.2d), J.A(1d, (-27d), 1.2d), J.A(0d, (-33d), 1.2d), J.A((-12d), 8d, 1.2d), J.A((-20d), 12d, 1.2d), J.A(16d, (-6d), 1.2d), J.A(18d, 12d, 1.2d), J.A(8d, 26d, 1.2d), J.A((-8d), 30d, 1.2d)))); for (int it27 = 0; it27 < t27.n; it27++) { Val lx_149 = J.At(t27.a[it27], 0d);
Val lz_150 = J.At(t27.a[it27], 1d);
Val up_151 = J.At(t27.a[it27], 2d);
{ _ = J.M(J.Get(G_45, N.motes, ref S[309]), N.add, ref S[310], M_world.P_148((Val)("rime"), J.N(lx_149), J.N(lz_150), J.N(up_151)));
} } }
{ Arr t28 = J.It(J.Get(self, N.walls, ref S[311])); for (int it28 = 0; it28 < t28.n; it28++) { Val w_152 = t28.a[it28];
{ { double k_153 = 1d;
for (; (k_153 <= 3d); k_153++) { { double a_154 = (k_153 * 1.9d);
_ = J.M(J.Get(G_45, N.motes, ref S[312]), N.add, ref S[313], (Val)new Three.Vector3((J.Xn(w_152, ref S[314]) + (Lib.Cos(a_154) * (J.Gn(w_152, N.r, ref S[315]) + 1d))), J.Add(J.Add(J.Get(w_152, N.@base, ref S[316]), (Val)((((J.N(J.Get(w_152, N.top, ref S[317])) - J.N(J.Get(w_152, N.@base, ref S[318]))) * k_153) / 4d))), (Val)(1d)), (J.Zn(w_152, ref S[319]) + (Lib.Sin(a_154) * (J.Gn(w_152, N.r, ref S[320]) + 1d)))));
} } }
} } }
{ double k_155 = 0d;
for (; (k_155 < 4d); k_155++) { { double a_156 = (((k_155 * Math.PI) / 2d) + 0.4d);
double d_157 = (J.N(J.Add(J.Get(J.Get(self, N.lake, ref S[321]), N.r, ref S[322]), J.Get(J.Get(self, N.lake, ref S[323]), N.isle, ref S[324]))) / 2d);
_ = J.M(J.Get(G_45, N.motes, ref S[325]), N.add, ref S[326], (Val)new Three.Vector3((J.Xn(J.Get(self, N.lake, ref S[327]), ref S[328]) + (Lib.Cos(a_156) * d_157)), (J.Yn(J.Get(self, N.lake, ref S[329]), ref S[330]) + 1.4d), (J.Zn(J.Get(self, N.lake, ref S[331]), ref S[332]) + (Lib.Sin(a_156) * d_157))));
} } }
_ = J.M(self, N.hud, ref S[333]);
_ = J.Set(self, N.watchS, ref S[334], 0d);
return default(Val);
}
public static Val Rime_35_hud(Val self) { Val bar_158 = J.M(Lib.g_document, N.createElement, ref S[335], "div");
_ = J.Set(J.Get(bar_158, N.style, ref S[337]), N.cssText, ref S[338], "position:absolute;left:0;top:10.5vh;display:none;align-items:center;gap:1vh;font:2.2vh sans-serif;color:#dff2ff;text-shadow:0 1px 3px #000");
_ = J.Set(bar_158, N.innerHTML, ref S[339], "<span style=\"font-size:3vh\">&#10052;</span><div style=\"width:18vh;height:1.2vh;background:rgba(11,13,22,.75);overflow:hidden;border:.2vh solid rgba(241,228,194,.45)\"><div class=\"rfill\" style=\"height:100%;width:100%;background:#e8a03c\"></div></div>");
_ = J.M((J.T(out Val t30, J.M(Lib.g_document, N.getElementById, ref S[340], "hud")) ? t30 : J.Get(Lib.g_document, N.body, ref S[341])), N.appendChild, ref S[342], bar_158);
_ = J.Set(self, N.bar, ref S[343], bar_158);
_ = J.Set(self, N.fill, ref S[345], J.M(bar_158, N.querySelector, ref S[344], ".rfill"));
Val fr_159 = J.M(Lib.g_document, N.createElement, ref S[346], "div");
_ = J.Set(J.Get(fr_159, N.style, ref S[348]), N.cssText, ref S[349], "position:fixed;inset:0;pointer-events:none;opacity:0;z-index:4;background:radial-gradient(ellipse at center, rgba(200,230,255,0) 45%, rgba(210,235,255,.55) 78%, rgba(235,248,255,.95) 100%)");
_ = J.M(J.Get(Lib.g_document, N.body, ref S[350]), N.appendChild, ref S[351], fr_159);
_ = J.Set(self, N.frost, ref S[352], fr_159);
return default(Val);
}
public static Val Rime_35_restore(Val self) { Val R_160 = default(Val);
R_160 = J.Get(J.Get(J.Get(self, N.G, ref S[353]), N.state, ref S[354]), N.rime, ref S[355]);
_ = J.M(J.Get(self, N.fires, ref S[356]), N.forEach, ref S[357], J.F2((_17, f_161, i_162) => { if (J.T(J.GetK(J.Get(R_160, N.fires, ref S[358]), i_162))) { _ = J.M(self, N.kindle, ref S[359], f_161, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[360]), N.setProgress, ref S[361], Lib.Min((J.T((J.NN(out Val t32, J.Get(J.Get(self, N.G, ref S[362]), N.flame, ref S[363])) ? J.Get(t32, N.due, ref S[364]) : default(Val))) ? 2d : 3d), J.Len(J.M(J.Get(R_160, N.fires, ref S[365]), N.filter, ref S[366], Lib.g_Boolean))));
return default(Val);
}
public static Val Rime_35_interact(Val self, Val pl_163) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[367]), N.level, ref S[368]), (Val)("rime"))) { return Val.Null;
}
{ Arr t33 = J.It(J.Get(self, N.fires, ref S[369])); for (int it33 = 0; it33 < t33.n; it33++) { Val f_164 = t33.a[it33];
{ if ((((!J.T(J.Get(f_164, N.lit, ref S[370])) && !J.T((J.NN(out Val t34, J.Get(J.Get(self, N.G, ref S[371]), N.flame, ref S[372])) ? J.Get(t34, N.on, ref S[373]) : default(Val)))) && (Lib.Hypot((J.Xn(J.Get(f_164, N.pos, ref S[380]), ref S[381]) - J.Xn(pl_163, ref S[382])), (J.Zn(J.Get(f_164, N.pos, ref S[383]), ref S[384]) - J.Zn(pl_163, ref S[385]))) < 4d)) && (Math.Abs((J.Yn(J.Get(f_164, N.pos, ref S[389]), ref S[390]) - J.Yn(pl_163, ref S[391]))) < 3d))) { return J.O(L12, "<span class=\"btn x\">X</span> Kindle the watchfire", J.F0((_19) => J.M(self, N.kindle, ref S[392], f_164, false)));
}
} } }
return Val.Null;
}
public static Val Rime_35_kindle(Val self, Val f_165, Val quiet_166) { Val G_167 = J.Get(self, N.G, ref S[393]);
_ = J.M(f_165, N.light, ref S[394], G_167, true);
if (J.T(quiet_166)) { _ = J.Set(f_165, N.grow, ref S[395], 1d);
} else { _ = J.Set(f_165, N.grow, ref S[396], 0d);
}
_ = J.SetK(J.Get(J.Get(J.Get(G_167, N.state, ref S[401]), N.rime, ref S[402]), N.fires, ref S[403]), J.Get(f_165, N.id, ref S[400]), 1d);
double n_168 = J.Len(J.M(J.Get(J.Get(J.Get(G_167, N.state, ref S[404]), N.rime, ref S[405]), N.fires, ref S[406]), N.filter, ref S[407], Lib.g_Boolean));
Val run_169 = (J.NN(out Val t36, J.Get(J.Get(self, N.G, ref S[408]), N.flame, ref S[409])) ? J.Get(t36, N.due, ref S[410]) : default(Val));
_ = J.M(J.Get(self, N.heart, ref S[411]), N.setProgress, ref S[412], (J.T(run_169) ? 2d : n_168));
if (J.T(quiet_166)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = M_input.rumble_8(0.7d, 0.6d, 400d);
_ = M_fx.burst_22(J.Get(f_165, N.top, ref S[413]), J.O(L13, 70d, 16756832d, 9d, 1.4d, 0.6d, 4d));
_ = J.Set(self, N.warmth, ref S[414], 1d);
if ((n_168 < 3d)) { _ = J.M(J.Get(G_167, N.ui, ref S[415]), N.banner, ref S[416], "a watchfire burns", string.Concat(J.S(n_168), " of 3"), "Its warmth reaches a long way");
_ = J.M(J.Get(G_167, N.ui, ref S[417]), N.objective, ref S[418], string.Concat("Light the three watchfires of Rimehollow &nbsp; ", J.S(n_168), " / 3"), 9d);
} else if (J.T(run_169)) { _ = J.M(J.Get(G_167, N.flame, ref S[419]), N.asked, ref S[420]);
} else { _ = J.M(J.Get(G_167, N.ui, ref S[421]), N.banner, ref S[422], "all three burn", "The Rime Heart stirs", "Go to the heart in the middle of the isle");
_ = J.M(J.Get(G_167, N.ui, ref S[423]), N.objective, ref S[424], "Wake the Rime Heart", 14d);
}

_ = J.M(G_167, N.save, ref S[425]);
return default(Val);
}
public static Val Rime_35_inLake(Val self, Val x_170, Val z_171) { double d_172 = Lib.Hypot((J.N(x_170) - J.Xn(J.Get(self, N.lake, ref S[426]), ref S[427])), (J.N(z_171) - J.Zn(J.Get(self, N.lake, ref S[428]), ref S[429])));
return (Val)(((d_172 < J.Gn(J.Get(self, N.lake, ref S[432]), N.r, ref S[433])) && (d_172 > J.N(J.Get(J.Get(self, N.lake, ref S[436]), N.isle, ref S[437])))));
}
public static Val Rime_35_addIce(Val self, Val p_173) { _ = J.Set(self, N.made, ref S[439], ((J.T(out double t38, J.Gn(self, N.made, ref S[438])) ? t38 : 0d) + 1d));
_ = J.M(J.Get(self, N.ice, ref S[440]), N.push, ref S[441], p_173);
_ = J.M(J.Get(J.Get(self, N.G, ref S[442]), N.platforms, ref S[443]), N.push, ref S[444], p_173);
_ = J.M(J.Get(J.Get(self, N.G, ref S[445]), N.scene, ref S[446]), N.add, ref S[447], J.Get(p_173, N.mesh, ref S[448]));
if ((J.Len(J.Get(self, N.ice, ref S[450])) > MAX_ICE_27)) { _ = J.M(self, N.melt, ref S[451], J.At(J.Get(self, N.ice, ref S[452]), 0d));
}
return default(Val);
}
public static Val Rime_35_melt(Val self, Val p_174) { double i_175 = J.N(J.M(J.Get(self, N.ice, ref S[453]), N.indexOf, ref S[454], p_174));
if ((i_175 < 0d)) { return default(Val);
}
_ = J.M(J.Get(self, N.ice, ref S[455]), N.splice, ref S[456], i_175, 1d);
double j_176 = J.N(J.M(J.Get(J.Get(self, N.G, ref S[457]), N.platforms, ref S[458]), N.indexOf, ref S[459], p_174));
if ((j_176 >= 0d)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[460]), N.platforms, ref S[461]), N.splice, ref S[462], j_176, 1d);
}
_ = J.M(J.Get(J.Get(self, N.G, ref S[463]), N.scene, ref S[464]), N.remove, ref S[465], J.Get(p_174, N.mesh, ref S[466]));
_ = M_fx.burst_22(J.M(v3_21, N.set, ref S[467], J.X(p_174, ref S[468]), J.Get(p_174, N.top, ref S[469]), J.Z(p_174, ref S[470])), J.O(L14, 16d, 14677247d, 3d, 0.6d, 0.4d));
return default(Val);
}
public static Val Rime_35_waterAt(Val self, Val pos_177, Val r_178) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[471]), N.level, ref S[472]), (Val)("rime"))) { return (Val)(false);
}
bool hit_179 = false;
Val G_180 = J.Get(self, N.G, ref S[473]);
Val pl_181 = J.Get(J.Get(G_180, N.player, ref S[474]), N.pos, ref S[475]);
{ Arr t39 = J.It(J.Get(self, N.bowls, ref S[476])); for (int it39 = 0; it39 < t39.n; it39++) { Val b_182 = t39.a[it39];
{ if ((J.T(J.Get(b_182, N.lit, ref S[477])) && (J.N(J.M(J.Get(b_182, N.top, ref S[480]), N.distanceTo, ref S[481], pos_177)) < J.N(J.Add(r_178, (Val)(0.8d)))))) { _ = J.M(b_182, N.snuff, ref S[482]);
_ = J.Set(b_182, N.life, ref S[483], 0d);
_ = (hit_179 = true);
_ = J.M(G_180, N.hintOnce, ref S[484], "rime-douse", "Water puts the fire bowls out. Mind where you throw it.", 7d);
}
} } }
{ Arr t40 = J.It(J.Get(self, N.walls, ref S[485])); for (int it40 = 0; it40 < t40.n; it40++) { Val w_183 = t40.a[it40];
{ double y_187 = default(double);
double cx_189 = default(double);
double cz_190 = default(double);
double dx_184 = (J.Xn(pos_177, ref S[486]) - J.Xn(w_183, ref S[487]));
double dz_185 = (J.Zn(pos_177, ref S[488]) - J.Zn(w_183, ref S[489]));
double d_186 = Lib.Hypot(dx_184, dz_185);
if ((((d_186 > (J.Gn(w_183, N.r, ref S[491]) + 1.8d)) || (J.Yn(pos_177, ref S[494]) < J.N(J.Add(J.Get(w_183, N.@base, ref S[495]), (Val)(0.6d))))) || (J.Yn(pos_177, ref S[498]) > (J.N(J.Get(w_183, N.top, ref S[499])) - 0.3d)))) { continue;
}
y_187 = Lib.Min(J.Yn(pos_177, ref S[500]), (J.N(J.Get(w_183, N.top, ref S[501])) - 0.4d));
if ((Lib.Hypot((J.Xn(pl_181, ref S[507]) - J.Xn(w_183, ref S[508])), (J.Zn(pl_181, ref S[509]) - J.Zn(w_183, ref S[510]))) < (J.Gn(w_183, N.r, ref S[511]) + 6d))) { _ = (y_187 = Lib.Min(y_187, (J.Yn(pl_181, ref S[512]) + 2.5d)));
}
_ = (y_187 = Lib.Max(y_187, J.N(J.Add(J.Get(w_183, N.@base, ref S[513]), (Val)(1d)))));
double a_188 = Lib.Atan2(dz_185, dx_184);
cx_189 = (J.Xn(w_183, ref S[514]) + (Lib.Cos(a_188) * (J.Gn(w_183, N.r, ref S[515]) + 0.95d)));
cz_190 = (J.Zn(w_183, ref S[516]) + (Lib.Sin(a_188) * (J.Gn(w_183, N.r, ref S[517]) + 0.95d)));
Val old_191 = J.M(J.Get(self, N.ice, ref S[518]), N.find, ref S[519], J.F1((_25, p_194) => (Val)(((Lib.Hypot((J.Xn(p_194, ref S[522]) - cx_189), (J.Zn(p_194, ref S[523]) - cz_190)) < 2.2d) && (Math.Abs((J.N(J.Get(p_194, N.top, ref S[525])) - y_187)) < 1.4d)))));
if (J.T(old_191)) { _ = J.Set(old_191, N.life, ref S[526], LEDGE_SECS_25);
return (Val)(true);
}
Val mesh_192 = (Val)new Three.Group();
_ = J.M(J.Get(mesh_192, N.position, ref S[527]), N.set, ref S[528], cx_189, y_187, cz_190);
_ = J.Set(J.Get(mesh_192, N.rotation, ref S[530]), N.y, ref S[531], (-a_188));
Val slab_193 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.4d, 1.1d, 0.45d, 7d), J.Get(self, N.iceMat, ref S[532]));
_ = J.Set(J.Get(slab_193, N.position, ref S[534]), N.y, ref S[535], (-0.22d));
_ = J.Set(slab_193, N.castShadow, ref S[536], true);
_ = J.M(mesh_192, N.add, ref S[537], slab_193);
{ double k_195 = 0d;
for (; (k_195 < 4d); k_195++) { { Val ic_196 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.16d, (0.9d + ((k_195 % 2d) * 0.5d)), 5d), J.Get(self, N.iceMat, ref S[538]));
_ = J.Set(J.Get(ic_196, N.rotation, ref S[540]), N.x, ref S[541], Math.PI);
_ = J.M(J.Get(ic_196, N.position, ref S[542]), N.set, ref S[543], ((k_195 - 1.5d) * 0.55d), (-0.85d), (0.3d * (k_195 % 2d)));
_ = J.M(mesh_192, N.add, ref S[544], ic_196);
} } }
_ = J.Set(J.Get(mesh_192, N.userData, ref S[546]), N.level, ref S[547], "rime");
_ = J.M(self, N.addIce, ref S[548], J.O(L15, cx_189, cz_190, 1.35d, y_187, (y_187 - 0.5d), true, mesh_192, LEDGE_SECS_25, true));
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_fx.burst_22(J.M(v3_21, N.set, ref S[549], cx_189, y_187, cz_190), J.O(L14, 24d, 14677759d, 4d, 0.7d, 0.45d));
_ = J.M(G_180, N.hintOnce, ref S[550], "rime-ledge", "Water freezes on the frost wall. Throw it a little above you and climb.", 9d);
return (Val)(true);
} } }
if ((J.T(J.M(self, N.inLake, ref S[551], J.X(pos_177, ref S[552]), J.Z(pos_177, ref S[553]))) && (Math.Abs((J.Yn(pos_177, ref S[557]) - J.Yn(J.Get(self, N.lake, ref S[558]), ref S[559]))) < 3d))) { Val old_197 = J.M(J.Get(self, N.ice, ref S[560]), N.find, ref S[561], J.F1((_26, p_199) => (Val)((!J.T(J.Get(p_199, N.ledge, ref S[562])) && (Lib.Hypot((J.Xn(p_199, ref S[567]) - J.Xn(pos_177, ref S[568])), (J.Zn(p_199, ref S[569]) - J.Zn(pos_177, ref S[570]))) < 2.8d)))));
if (J.T(old_197)) { _ = J.Set(old_197, N.life, ref S[571], FLOE_SECS_26);
return (Val)(true);
}
Val mesh_198 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.95d, 1.6d, 0.5d, 8d), J.Get(self, N.iceMat, ref S[572]));
_ = J.M(J.Get(mesh_198, N.position, ref S[573]), N.set, ref S[574], J.X(pos_177, ref S[575]), (J.Yn(J.Get(self, N.lake, ref S[576]), ref S[577]) + 0.05d), J.Z(pos_177, ref S[578]));
_ = J.Set(J.Get(mesh_198, N.rotation, ref S[580]), N.y, ref S[581], (Lib.Random() * 3d));
_ = J.Set(mesh_198, N.receiveShadow, ref S[582], true);
_ = J.Set(J.Get(mesh_198, N.userData, ref S[584]), N.level, ref S[585], "rime");
_ = J.M(self, N.addIce, ref S[586], J.O(L16, J.X(pos_177, ref S[587]), J.Z(pos_177, ref S[588]), 1.95d, (J.Yn(J.Get(self, N.lake, ref S[589]), ref S[590]) + 0.3d), (J.Yn(J.Get(self, N.lake, ref S[591]), ref S[592]) - 0.6d), true, mesh_198, FLOE_SECS_26, true));
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_fx.burst_22(J.M(v3_21, N.set, ref S[593], J.X(pos_177, ref S[594]), (J.Yn(J.Get(self, N.lake, ref S[595]), ref S[596]) + 0.3d), J.Z(pos_177, ref S[597])), J.O(L17, 24d, 14677759d, 4d, 0.7d, 0.45d, true));
_ = J.M(G_180, N.hintOnce, ref S[598], "rime-floe", "The lake freezes where the water lands. A floe holds for a while.", 9d);
return (Val)(true);
}
return (Val)(hit_179);
}
public static Val Rime_35_fireAt(Val self, Val pos_200, Val r_201) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[599]), N.level, ref S[600]), (Val)("rime"))) { return (Val)(false);
}
bool hit_202 = false;
{ Arr t49 = J.It(J.Get(self, N.bowls, ref S[601])); for (int it49 = 0; it49 < t49.n; it49++) { Val b_203 = t49.a[it49];
{ if ((!J.T(J.Get(b_203, N.lit, ref S[602])) && (J.N(J.M(J.Get(b_203, N.top, ref S[605]), N.distanceTo, ref S[606], pos_200)) < J.N(J.Add(r_201, (Val)(1.4d)))))) { _ = J.M(b_203, N.light, ref S[607], J.Get(self, N.G, ref S[608]), true);
_ = J.Set(b_203, N.grow, ref S[609], 0d);
_ = J.Set(b_203, N.life, ref S[610], BOWL_SECS_24);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(b_203, N.top, ref S[611]), J.O(L13, 40d, 16756832d, 7d, 1d, 0.5d, 3d));
_ = (hit_202 = true);
_ = J.M(J.Get(self, N.G, ref S[612]), N.hintOnce, ref S[613], "rime-bowl", "A fire bowl. Stand close to warm up. It burns out after a while; light it again.", 9d);
} else if ((J.T(J.Get(b_203, N.lit, ref S[614])) && (J.N(J.M(J.Get(b_203, N.top, ref S[617]), N.distanceTo, ref S[618], pos_200)) < J.N(J.Add(r_201, (Val)(1.4d)))))) { _ = J.Set(b_203, N.life, ref S[619], BOWL_SECS_24);
_ = (hit_202 = true);
}

} } }
{ Arr t50 = J.It(J.Get(self, N.fires, ref S[620])); for (int it50 = 0; it50 < t50.n; it50++) { Val f_204 = t50.a[it50];
{ if ((!J.T(J.Get(f_204, N.lit, ref S[621])) && (J.N(J.M(J.Get(f_204, N.top, ref S[624]), N.distanceTo, ref S[625], pos_200)) < J.N(J.Add(r_201, (Val)(1.6d)))))) { _ = (hit_202 = true);
_ = J.M(J.Get(self, N.G, ref S[626]), N.hintOnce, ref S[627], "rime-watch", "The watchfire's wood is frozen through. Kindle it by hand: walk up to it.", 8d);
}
} } }
{ Arr t51 = J.It((Val)J.A0().AddAll(J.Get(self, N.ice, ref S[628]))); for (int it51 = 0; it51 < t51.n; it51++) { Val p_205 = t51.a[it51];
{ if (((Lib.Hypot((J.Xn(p_205, ref S[634]) - J.Xn(pos_200, ref S[635])), (J.Zn(p_205, ref S[636]) - J.Zn(pos_200, ref S[637]))) < J.N(J.Add(r_201, J.Get(p_205, N.r, ref S[638])))) && (Math.Abs((J.N(J.Get(p_205, N.top, ref S[641])) - J.Yn(pos_200, ref S[642]))) < J.N(J.Add(r_201, (Val)(1d)))))) { _ = J.M(self, N.melt, ref S[643], p_205);
_ = (hit_202 = true);
}
} } }
return (Val)(hit_202);
}
public static Val Rime_35_targets(Val self, Val consider_206, Val wantFire_207, Val wantWater_208) { Val G_209 = J.Get(self, N.G, ref S[644]);
if (!J.Eq(J.Get(G_209, N.level, ref S[645]), (Val)("rime"))) { return default(Val);
}
Val pl_210 = J.Get(G_209, N.player, ref S[646]);
if (J.T(wantFire_207)) { { Arr t52 = J.It(J.Get(self, N.bowls, ref S[647])); for (int it52 = 0; it52 < t52.n; it52++) { Val b_211 = t52.a[it52];
{ if (!J.T(J.Get(b_211, N.lit, ref S[648]))) { _ = J.C(consider_206, J.Get(b_211, N.top, ref S[649]), 0.05d);
}
} } }
}
if (!J.T(wantWater_208)) { return default(Val);
}
{ Arr t53 = J.It(J.Get(self, N.walls, ref S[650])); for (int it53 = 0; it53 < t53.n; it53++) { Val w_212 = t53.a[it53];
{ double y_217 = default(double);
double cx_218 = default(double);
double cz_219 = default(double);
double dx_213 = (J.Xn(J.Get(pl_210, N.pos, ref S[651]), ref S[652]) - J.Xn(w_212, ref S[653]));
double dz_214 = (J.Zn(J.Get(pl_210, N.pos, ref S[654]), ref S[655]) - J.Zn(w_212, ref S[656]));
double d_215 = Lib.Hypot(dx_213, dz_214);
if (((d_215 > (J.Gn(w_212, N.r, ref S[658]) + 7d)) || (J.Yn(J.Get(pl_210, N.pos, ref S[662]), ref S[663]) > (J.N(J.Get(w_212, N.top, ref S[664])) - 1.2d)))) { continue;
}
Val a_216 = J.Add((Val)(Lib.Atan2(dz_214, dx_213)), J.Get(w_212, N.step, ref S[665]));
y_217 = Lib.Min((J.Yn(J.Get(pl_210, N.pos, ref S[666]), ref S[667]) + 2.4d), (J.N(J.Get(w_212, N.top, ref S[668])) - 0.4d));
cx_218 = (J.Xn(w_212, ref S[669]) + (Lib.Cos(J.N(a_216)) * (J.Gn(w_212, N.r, ref S[670]) + 0.95d)));
cz_219 = (J.Zn(w_212, ref S[671]) + (Lib.Sin(J.N(a_216)) * (J.Gn(w_212, N.r, ref S[672]) + 0.95d)));
if (J.T(J.M(J.Get(self, N.ice, ref S[673]), N.some, ref S[674], J.F1((_29, p_220) => (Val)(((Lib.Hypot((J.Xn(p_220, ref S[677]) - cx_218), (J.Zn(p_220, ref S[678]) - cz_219)) < 2d) && (Math.Abs((J.N(J.Get(p_220, N.top, ref S[680])) - y_217)) < 1.2d))))))) { continue;
}
_ = J.C(consider_206, (Val)new Three.Vector3((J.Xn(w_212, ref S[681]) + (Lib.Cos(J.N(a_216)) * (J.Gn(w_212, N.r, ref S[682]) + 0.2d))), y_217, (J.Zn(w_212, ref S[683]) + (Lib.Sin(J.N(a_216)) * (J.Gn(w_212, N.r, ref S[684]) + 0.2d)))), 0.4d);
} } }
if ((Lib.Hypot((J.Xn(J.Get(pl_210, N.pos, ref S[695]), ref S[696]) - J.Xn(J.Get(self, N.lake, ref S[697]), ref S[698])), (J.Zn(J.Get(pl_210, N.pos, ref S[699]), ref S[700]) - J.Zn(J.Get(self, N.lake, ref S[701]), ref S[702]))) < (J.Gn(J.Get(self, N.lake, ref S[703]), N.r, ref S[704]) + 6d))) { double fx_221 = Lib.Sin(J.Gn(pl_210, N.yaw, ref S[705]));
double fz_222 = Lib.Cos(J.Gn(pl_210, N.yaw, ref S[706]));
{ Arr t55 = (kept227 ??= J.It(J.A(3.4d, 4.6d, 5.8d))); for (int it55 = 0; it55 < t55.n; it55++) { Val k_223 = t55.a[it55];
{ double x_224 = default(double);
double z_225 = default(double);
x_224 = (J.Xn(J.Get(pl_210, N.pos, ref S[707]), ref S[708]) + (fx_221 * J.N(k_223)));
z_225 = (J.Zn(J.Get(pl_210, N.pos, ref S[709]), ref S[710]) + (fz_222 * J.N(k_223)));
if (!J.T(J.M(self, N.inLake, ref S[711], x_224, z_225))) { continue;
}
if (!J.T(J.M(J.Get(self, N.ice, ref S[712]), N.some, ref S[713], J.F1((_30, p_226) => (J.T(out Val t56, J.Get(p_226, N.floe, ref S[714])) ? (Val)((Lib.Hypot((J.Xn(p_226, ref S[717]) - x_224), (J.Zn(p_226, ref S[718]) - z_225)) < 2.6d)) : t56))))) { _ = J.C(consider_206, (Val)new Three.Vector3(x_224, J.Y(J.Get(self, N.lake, ref S[719]), ref S[720]), z_225), 0.45d);
}
break;
} } }
}
return default(Val);
}
public static Val Rime_35_solidHit(Val self, Val p_227) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[721]), N.level, ref S[722]), (Val)("rime"))) { return (Val)(false);
}
return (J.T(out Val t57, J.M(J.Get(self, N.walls, ref S[723]), N.some, ref S[724], J.F1((_32, w_228) => (Val)((((Lib.Hypot((J.Xn(p_227, ref S[730]) - J.Xn(w_228, ref S[731])), (J.Zn(p_227, ref S[732]) - J.Zn(w_228, ref S[733]))) < (J.Gn(w_228, N.r, ref S[734]) + 0.5d)) && (J.Yn(p_227, ref S[737]) < J.N(J.Get(w_228, N.top, ref S[738])))) && (J.Yn(p_227, ref S[741]) > J.N(J.Get(w_228, N.@base, ref S[742])))))))) ? t57 : (J.T(out Val t59, J.M(self, N.inLake, ref S[743], J.X(p_227, ref S[744]), J.Z(p_227, ref S[745]))) ? (Val)((J.Yn(p_227, ref S[749]) < (J.Yn(J.Get(self, N.lake, ref S[750]), ref S[751]) + 0.25d))) : t59));
}
public static Val Rime_35_heat(Val self, Val p_229) { if (J.T(J.M(J.Get(self, N.bowls, ref S[752]), N.some, ref S[753], J.F1((_34, b_231) => (J.T(out Val t60, (J.T(out Val t61, J.Get(b_231, N.lit, ref S[754])) ? (Val)((Lib.Hypot((J.Xn(J.Get(b_231, N.pos, ref S[761]), ref S[762]) - J.Xn(p_229, ref S[763])), (J.Zn(J.Get(b_231, N.pos, ref S[764]), ref S[765]) - J.Zn(p_229, ref S[766]))) < 6.5d)) : t61)) ? (Val)((Math.Abs((J.Yn(J.Get(b_231, N.pos, ref S[770]), ref S[771]) - J.Yn(p_229, ref S[772]))) < 5d)) : t60))))) { return (Val)(true);
}
if (J.T(J.M(J.Get(self, N.fires, ref S[773]), N.some, ref S[774], J.F1((_35, b_232) => (J.T(out Val t62, (J.T(out Val t63, J.Get(b_232, N.lit, ref S[775])) ? (Val)((Lib.Hypot((J.Xn(J.Get(b_232, N.pos, ref S[782]), ref S[783]) - J.Xn(p_229, ref S[784])), (J.Zn(J.Get(b_232, N.pos, ref S[785]), ref S[786]) - J.Zn(p_229, ref S[787]))) < 11d)) : t63)) ? (Val)((Math.Abs((J.Yn(J.Get(b_232, N.pos, ref S[791]), ref S[792]) - J.Yn(p_229, ref S[793]))) < 8d)) : t62))))) { return (Val)(true);
}
if ((Lib.Hypot((J.Xn(J.Get(self, N.spring, ref S[800]), ref S[801]) - J.Xn(p_229, ref S[802])), (J.Zn(J.Get(self, N.spring, ref S[803]), ref S[804]) - J.Zn(p_229, ref S[805]))) < 6d)) { return (Val)(true);
}
Val v_230 = J.Get(J.Get(self, N.G, ref S[806]), N.voyage, ref S[807]);
return (Val)(!!((J.T((J.NN(out Val t64, v_230) ? J.Get(J.Get(t64, N.ship, ref S[808]), N.visible, ref S[809]) : default(Val))) && J.Eq(J.Get(v_230, N.at, ref S[810]), (Val)("rime"))) && (J.N(J.M(J.M(v_230, N.helmPos, ref S[813]), N.distanceTo, ref S[814], p_229)) < 9d)));
}
public static Val Rime_35_update(Val self, Val dt_233) { Val p_240 = default(Val);
Val G_234 = J.Get(self, N.G, ref S[815]);
Val pl_235 = J.Get(G_234, N.player, ref S[816]);
bool here_236 = J.Eq(J.Get(G_234, N.level, ref S[817]), (Val)("rime"));
_ = J.M(J.Get(self, N.heart, ref S[818]), N.update, ref S[819], dt_233, G_234);
bool awake_237 = !!J.T(J.Get(J.Get(G_234, N.state, ref S[820]), N.heart10, ref S[821]));
{ Arr t65 = J.It(J.Get(J.Get(J.Get(self, N.sky, ref S[822]), N.userData, ref S[823]), N.mats, ref S[824])); for (int it65 = 0; it65 < t65.n; it65++) { Val m_247 = t65.a[it65];
{ _ = J.Set(J.Get(J.Get(m_247, N.uniforms, ref S[828]), N.uT, ref S[829]), N.value, ref S[830], J.Get(G_234, N.time, ref S[827]));
_ = J.Set(J.Tmp(out Val t67, J.Get(J.Get(m_247, N.uniforms, ref S[831]), N.uK, ref S[832])), N.value, ref S[838], J.Add(J.Get(t67, N.value, ref S[833]), (Val)((((awake_237 ? 1d : (0.15d + (0.85d * J.N(J.Get(G_234, N.warm, ref S[834]))))) - J.N(J.Get(J.Get(J.Get(m_247, N.uniforms, ref S[835]), N.uK, ref S[836]), N.value, ref S[837]))) * Lib.Min(1d, J.N(dt_233))))));
} } }
if ((here_236 || ((J.Set(self, N.farT, ref S[840], ((J.T(out double t68, J.Gn(self, N.farT, ref S[839])) ? t68 : 0d) + 1d)) % 8d) == 0d))) { { Arr t69 = J.It(J.Get(self, N.bowls, ref S[841])); for (int it69 = 0; it69 < t69.n; it69++) { Val b_248 = t69.a[it69];
{ _ = J.M(b_248, N.update, ref S[842], dt_233, G_234);
} } }
{ Arr t70 = J.It(J.Get(self, N.fires, ref S[843])); for (int it70 = 0; it70 < t70.n; it70++) { Val b_249 = t70.a[it70];
{ _ = J.M(b_249, N.update, ref S[844], dt_233, G_234);
} } }
}
if (!here_236) { _ = J.Set(J.Get(J.Get(self, N.bar, ref S[847]), N.style, ref S[848]), N.display, ref S[849], "none");
_ = J.Set(J.Get(J.Get(self, N.frost, ref S[852]), N.style, ref S[853]), N.opacity, ref S[854], 0d);
_ = J.Set(self, N.gusting, ref S[855], false);
return default(Val);
}
{ Arr t73 = J.It(J.Get(self, N.bowls, ref S[856])); for (int it73 = 0; it73 < t73.n; it73++) { Val b_250 = t73.a[it73];
{ if ((J.T(J.Get(b_250, N.lit, ref S[857])) && (J.Set(b_250, N.life, ref S[861], (J.Gn(b_250, N.life, ref S[860]) - J.N(dt_233))) <= 0d))) { _ = J.M(b_250, N.snuff, ref S[862]);
}
} } }
{ Arr t74 = J.It((Val)J.A0().AddAll(J.Get(self, N.ice, ref S[863]))); for (int it74 = 0; it74 < t74.n; it74++) { Val p_251 = t74.a[it74];
{ _ = J.Set(p_251, N.life, ref S[865], (J.Gn(p_251, N.life, ref S[864]) - J.N(dt_233)));
_ = J.Set(J.Get(p_251, N.mesh, ref S[871]), N.visible, ref S[872], ((J.Gn(p_251, N.life, ref S[868]) > 4d) || (Lib.Sin((J.N(J.Get(G_234, N.time, ref S[870])) * 16d)) > (-0.3d))));
if ((J.Gn(p_251, N.life, ref S[874]) <= 0d)) { _ = J.M(self, N.melt, ref S[875], p_251);
}
} } }
{ Arr t77 = J.It(J.Get(self, N.fires, ref S[876])); for (int it77 = 0; it77 < t77.n; it77++) { Val f_252 = t77.a[it77];
{ _ = J.Set(J.Get(f_252, N.beacon, ref S[879]), N.visible, ref S[880], !J.T(J.Get(f_252, N.lit, ref S[878])));
} } }
double t_238 = (J.N(J.Get(G_234, N.time, ref S[881])) % J.Gn(GUST_32, N.period, ref S[882]));
Val F_239 = J.Get(self, N.field, ref S[883]);
p_240 = J.Get(pl_235, N.pos, ref S[884]);
bool inField_241 = ((((((J.Xn(p_240, ref S[887]) > J.Gn(F_239, N.x0, ref S[888])) && (J.Xn(p_240, ref S[891]) < J.Gn(F_239, N.x1, ref S[892]))) && (J.Zn(p_240, ref S[895]) > J.Gn(F_239, N.z0, ref S[896]))) && (J.Zn(p_240, ref S[899]) < J.Gn(F_239, N.z1, ref S[900]))) && !awake_237) && !J.T((J.NN(out Val t79, J.Get(G_234, N.flame, ref S[901])) ? J.Get(t79, N.due, ref S[902]) : default(Val))));
Val wasGust_242 = J.Get(self, N.gusting, ref S[903]);
_ = J.Set(self, N.gusting, ref S[906], (inField_241 && (t_238 < J.N(J.Get(GUST_32, N.on, ref S[905])))));
if ((J.T(J.Get(self, N.gusting, ref S[907])) && !J.T(wasGust_242))) { _ = M_audio.sfx_20((Val)("glide"), default(Val));
_ = J.M(G_234, N.hintOnce, ref S[908], "rime-blizzard", "The blizzard comes in gusts. Shelter behind the stones until it passes.", 9d);
}
Val sheltered_243 = J.M(J.Get(self, N.stones, ref S[909]), N.some, ref S[910], J.F1((_37, s_253) => (Val)((((Math.Abs((J.Xn(s_253, ref S[914]) - J.Xn(p_240, ref S[915]))) < J.N(J.Get(s_253, N.w, ref S[916]))) && ((J.Zn(p_240, ref S[919]) - J.Zn(s_253, ref S[920])) > 0.5d)) && ((J.Zn(p_240, ref S[923]) - J.Zn(s_253, ref S[924])) < 5.5d)))));
if (((J.T(J.Get(self, N.gusting, ref S[925])) && !J.T(sheltered_243)) && !J.T(J.Get(pl_235, N.frozen, ref S[926])))) { _ = J.Set(p_240, N.z, ref S[930], (J.Zn(p_240, ref S[927]) + ((J.N(J.Get(GUST_32, N.push, ref S[928])) * J.N(dt_233)) * (J.T(J.Get(pl_235, N.grounded, ref S[929])) ? 1d : 1.4d))));
}
Val busy_244 = (J.T(out Val t82, (J.T(out Val t83, (J.T(out Val t84, J.Get(pl_235, N.frozen, ref S[931])) ? t84 : J.Get(G_234, N.cut, ref S[932]))) ? t83 : (J.NN(out Val t85, J.Get(G_234, N.voyage, ref S[933])) ? J.Get(t85, N.travel, ref S[934]) : default(Val)))) ? t82 : (Val)(!J.Eq(J.Get(G_234, N.mode, ref S[935]), (Val)("play"))));
bool deep_245 = !!J.T((J.NN(out Val t86, J.Get(self, N.deepCold, ref S[936])) ? J.CS(t86, self, p_240) : default(Val)));
if ((awake_237 && !deep_245)) { _ = J.Set(self, N.warmth, ref S[937], 1d);
} else if (!J.T(busy_244)) { if (J.T(J.M(self, N.heat, ref S[938], p_240))) { _ = J.Set(self, N.warmth, ref S[940], Lib.Min(1d, (J.Gn(self, N.warmth, ref S[939]) + (J.N(dt_233) * 0.6d))));
if (J.T(J.Get(pl_235, N.grounded, ref S[941]))) { _ = J.M((J.NN(out Val t87, J.Get(self, N.warmSpot, ref S[942])) ? t87 : (Val)J.Set(self, N.warmSpot, ref S[944], J.M(p_240, N.clone, ref S[943]))), N.copy, ref S[945], p_240);
}
} else { _ = J.Set(self, N.warmth, ref S[951], (J.Gn(self, N.warmth, ref S[946]) - (((J.N(dt_233) / WARM_SECS_22) * ((J.T(J.Get(self, N.gusting, ref S[947])) && !J.T(sheltered_243)) ? GUST_DRAIN_23 : 1d)) * (J.T((J.NN(out Val t88, J.Get(J.Get(self, N.G, ref S[948]), N.charms, ref S[949])) ? J.M(t88, N.on, ref S[950], "rime") : default(Val))) ? 0.5d : 1d))));
}
if ((J.Gn(self, N.warmth, ref S[953]) < 0.35d)) { _ = J.M(G_234, N.hintOnce, ref S[954], "rime-cold", "The cold is getting in. Get to a fire: light a bowl with Ember, or find the hot spring.", 9d);
}
if ((J.Gn(self, N.warmth, ref S[956]) <= 0d)) { _ = J.M(self, N.chill, ref S[957], "The cold drove you back to the last fire.");
}
}

if ((((J.T(J.Get(pl_235, N.grounded, ref S[958])) && !J.T(J.Get(pl_235, N.standingOn, ref S[959]))) && !J.T(J.M(self, N.inLake, ref S[960], J.X(p_240, ref S[961]), J.Z(p_240, ref S[962])))) && (J.Yn(p_240, ref S[966]) > (J.Yn(J.Get(self, N.lake, ref S[967]), ref S[968]) + 0.4d)))) { _ = J.M((J.NN(out Val t89, J.Get(self, N.safe, ref S[969])) ? t89 : (Val)J.Set(self, N.safe, ref S[971], J.M(p_240, N.clone, ref S[970]))), N.copy, ref S[972], p_240);
}
if ((((!J.T(busy_244) && J.T(J.M(self, N.inLake, ref S[973], J.X(p_240, ref S[974]), J.Z(p_240, ref S[975])))) && !J.T(J.Get(pl_235, N.standingOn, ref S[976]))) && (J.Yn(p_240, ref S[980]) < (J.Yn(J.Get(self, N.lake, ref S[981]), ref S[982]) + 0.2d)))) { _ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(v3_21, N.set, ref S[983], J.X(p_240, ref S[984]), J.Y(J.Get(self, N.lake, ref S[985]), ref S[986]), J.Z(p_240, ref S[987])), J.O(L13, 30d, 13626111d, 5d, 0.8d, 0.5d, 3d));
_ = J.M(self, N.chill, ref S[988], "The water is ice-cold. Freeze a way across with Tide.", J.Get(self, N.safe, ref S[989]));
}
_ = J.Set(J.Get(J.Get(self, N.bar, ref S[992]), N.style, ref S[993]), N.display, ref S[994], ((awake_237 && !deep_245) ? "none" : "flex"));
_ = J.Set(J.Get(J.Get(self, N.fill, ref S[998]), N.style, ref S[999]), N.width, ref S[1000], string.Concat(J.S((Lib.Max(0d, J.Gn(self, N.warmth, ref S[997])) * 100d)), "%"));
_ = J.Set(J.Get(J.Get(self, N.fill, ref S[1005]), N.style, ref S[1006]), N.background, ref S[1007], ((J.Gn(self, N.warmth, ref S[1004]) < 0.3d) ? "#9fd6f2" : "#e8a03c"));
double cold_246 = Lib.Max(0d, (1d - (J.Gn(self, N.warmth, ref S[1008]) / 0.6d)));
_ = J.Set(J.Get(J.Get(self, N.frost, ref S[1012]), N.style, ref S[1013]), N.opacity, ref S[1014], J.M((Val)(((cold_246 * cold_246) * 0.9d)), N.toFixed, ref S[1011], 3d));
return default(Val);
}
public static Val Rime_35_chill(Val self, Val msg_254, Val to_255) { Val G_256 = J.Get(self, N.G, ref S[1015]);
Val pl_257 = J.Get(G_256, N.player, ref S[1016]);
_ = J.Set(self, N.warmth, ref S[1017], 0.6d);
if ((J.Gn(pl_257, N.iframes, ref S[1019]) > 0d)) { return default(Val);
}
_ = J.M(pl_257, N.hurt, ref S[1020], J.M(J.M(J.Get(pl_257, N.pos, ref S[1021]), N.clone, ref S[1022]), N.add, ref S[1023], J.M(v3_21, N.set, ref S[1024], 0d, 0d, (-1d))), G_256);
if ((J.Gn(pl_257, N.hp, ref S[1026]) > 0d)) { Val dest_258 = (J.T(out Val t94, (J.T(out Val t95, to_255) ? t95 : J.Get(self, N.warmSpot, ref S[1027]))) ? t94 : J.M(J.M(J.M(J.Get(self, N.spring, ref S[1028]), N.clone, ref S[1029]), N.setY, ref S[1030], (J.Yn(J.Get(self, N.spring, ref S[1031]), ref S[1032]) + 0.5d)), N.add, ref S[1033], J.M(v3_21, N.set, ref S[1034], 3d, 0d, 0d)));
_ = J.M(pl_257, N.teleport, ref S[1035], J.M(dest_258, N.clone, ref S[1036]));
_ = J.M(J.Get(pl_257, N.vel, ref S[1037]), N.set, ref S[1038], 0d, 0d, 0d);
_ = J.Set(pl_257, N.iframes, ref S[1039], 1.4d);
_ = J.M(J.Get(G_256, N.ui, ref S[1040]), N.flash, ref S[1041], 0.5d, "#dff2ff");
_ = J.M(G_256, N.snapCamera, ref S[1042]);
_ = J.M(J.Get(G_256, N.ui, ref S[1043]), N.hint, ref S[1044], msg_254, 6d);
}
return default(Val);
}
public static Val rngf_33(double seed_38) { return Lib.Quick_dice(seed_38);
}
public static Val aurora_34() { Val g_39 = (Val)new Three.Group();
Val mats_40 = J.A();
{ double k_41 = 0d;
for (; (k_41 < 3d); k_41++) { { Val geo_42 = (Val)new Three.PlaneGeometry(520d, 70d, 90d, 1d);
Val m_43 = (Val)new Three.ShaderMaterial(J.O(L18, true, false, Three.AdditiveBlending, Three.DoubleSide, false, J.O(L19, J.O(L20, 0d), J.O(L20, 0d), J.O(L20, (k_41 * 1.7d))), "uniform float uT; uniform float uSeed; varying vec2 vUv; void main(){ vUv = uv; vec3 p = position; p.z += sin(p.x * 0.012 + uT * 0.15 + uSeed) * 40.0 + sin(p.x * 0.031 - uT * 0.22 + uSeed * 2.0) * 14.0; p.y += sin(p.x * 0.02 + uT * 0.3 + uSeed) * 6.0; gl_Position = projectionMatrix * modelViewMatrix * vec4(p, 1.0); }", "uniform float uT; uniform float uK; uniform float uSeed; varying vec2 vUv; void main(){ float edge = smoothstep(0.0, 0.18, vUv.x) * smoothstep(1.0, 0.82, vUv.x); float band = smoothstep(0.0, 0.25, vUv.y) * pow(1.0 - vUv.y, 1.6); float flick = 0.65 + 0.35 * sin(vUv.x * 60.0 + uT * 1.3 + uSeed * 5.0) * sin(vUv.x * 23.0 - uT * 0.7); vec3 asleep = vec3(0.35, 0.5, 0.48); vec3 awake = mix(vec3(0.2, 1.0, 0.55), vec3(0.65, 0.35, 1.0), vUv.y); vec3 c = mix(asleep, awake, uK); gl_FragColor = vec4(c * edge * band * flick * (0.32 + 0.45 * uK), 1.0); }"));
Val mesh_44 = (Val)new Three.Mesh(geo_42, m_43);
_ = J.M(J.Get(mesh_44, N.position, ref S[1045]), N.set, ref S[1046], ((k_41 - 1d) * 120d), (150d + (k_41 * 22d)), ((-170d) + (k_41 * 90d)));
_ = J.Set(J.Get(mesh_44, N.rotation, ref S[1048]), N.y, ref S[1049], ((k_41 - 1d) * 0.5d));
_ = J.M(g_39, N.add, ref S[1050], mesh_44);
_ = J.M(mats_40, N.push, ref S[1051], m_43);
} } }
_ = J.Set(J.Get(g_39, N.userData, ref S[1053]), N.mats, ref S[1054], mats_40);
return g_39;
}
}
}

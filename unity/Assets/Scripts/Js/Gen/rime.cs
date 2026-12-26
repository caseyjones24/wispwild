// Written by unity/tools/translate from src/rime.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_rime {
static readonly Site[] S = new Site[1039];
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
static Arr kept131;
static Arr kept132;
internal static bool begun;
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
FIRES_30 = J.A(J.A(0d, (-41d)), J.A(J.X(M_world.RMESA_74, ref S[1]), J.Z(M_world.RMESA_74, ref S[2])), J.A(J.X(M_world.RLAKE_73, ref S[3]), J.Z(M_world.RLAKE_73, ref S[4])));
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
public static Val Rime_35_ctor(Val self, Val G_47) { Val s_48 = default(Val);
Val I_53 = default(Val);
Val rock_55 = default(Val);
Val snowM_57 = default(Val);
_ = J.Set(self, N.G, ref S[5], G_47);
s_48 = J.Get(G_47, N.scene, ref S[6]);
Val Q_49 = J.Get(G_47, N.quests, ref S[7]);
Val st_50 = J.Get(G_47, N.state, ref S[8]);
_ = J.Set(st_50, N.rime, ref S[10], (J.T(out Val t1, J.Get(st_50, N.rime, ref S[9])) ? t1 : (Val)J.O0()));
Val R_51 = J.Get(st_50, N.rime, ref S[11]);
_ = J.Set(R_51, N.fires, ref S[13], (J.T(out Val t2, J.Get(R_51, N.fires, ref S[12])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(self, N.isl, ref S[16], J.M(M_world.ISLANDS_116, N.find, ref S[14], J.F1((_3, i_59) => (Val)(J.Eq(J.Get(i_59, N.id, ref S[15]), (Val)("rime"))))));
Val S_52 = J.Get(J.Get(self, N.isl, ref S[17]), N.S, ref S[18]);
I_53 = J.Get(self, N.isl, ref S[19]);
_ = J.Set(self, N.warmth, ref S[20], 1d);
_ = J.Set(self, N.ice, ref S[21], J.A());
_ = J.Set(self, N.gusting, ref S[22], false);
_ = J.Set(self, N.warmSpot, ref S[23], Val.Null);
_ = J.Set(self, N.safe, ref S[24], Val.Null);
Val ice_54 = J.Set(self, N.iceMat, ref S[25], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 12576511d, 1718872d, true))));
rock_55 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 6977680d, true)));
Val frost_56 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 10275818d, 1058362d, true)));
snowM_57 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 16054527d, true)));
{ Val c_60 = M_world.P_134((Val)("rime"), J.Xn(M_world.RLAKE_73, ref S[26]), J.Zn(M_world.RLAKE_73, ref S[27]), 0d);
_ = J.Set(self, N.lake, ref S[33], J.O(L3, J.X(c_60, ref S[28]), J.Z(c_60, ref S[29]), ((J.Gn(M_world.RLAKE_73, N.r, ref S[30]) * J.N(S_52)) + 1.6d), ((J.N(J.Get(M_world.RLAKE_73, N.isle, ref S[31])) * J.N(S_52)) + 0.2d), (J.Gn(I_53, N.cy, ref S[32]) - 1.6d)));
Val water_61 = (Val)new Three.Mesh(J.M((Val)new Three.RingGeometry((J.N(J.Get(J.Get(self, N.lake, ref S[34]), N.isle, ref S[35])) - 0.6d), ((J.Gn(M_world.RLAKE_73, N.r, ref S[36]) * J.N(S_52)) + 2.4d), 72d, 2d), N.rotateX, ref S[37], ((-Math.PI) / 2d)), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L4, 1983590d, true, 0.88d))));
_ = J.M(J.Get(water_61, N.position, ref S[38]), N.set, ref S[39], J.X(c_60, ref S[40]), J.Y(J.Get(self, N.lake, ref S[41]), ref S[42]), J.Z(c_60, ref S[43]));
_ = J.Set(J.Get(water_61, N.userData, ref S[45]), N.level, ref S[46], "rime");
_ = J.M(s_48, N.add, ref S[47], water_61);
_ = J.Set(self, N.water, ref S[48], water_61);
}
_ = J.Set(self, N.walls, ref S[49], J.A());
{ Arr t4 = J.It(J.A(J.A(M_world.RMESA_74, 9d, 11d), J.A(M_world.RSPIRE_75, 2.4d, 17d))); for (int it4 = 0; it4 < t4.n; it4++) { Val w_62 = J.At(t4.a[it4], 0d);
Val r_63 = J.At(t4.a[it4], 1d);
Val h_64 = J.At(t4.a[it4], 2d);
{ Val c_65 = M_world.P_134((Val)("rime"), J.Xn(w_62, ref S[50]), J.Zn(w_62, ref S[51]), 0d);
double base_66 = J.Yn(c_65, ref S[52]);
Val top_67 = J.Add((Val)(base_66), h_64);
Val g_68 = (Val)new Three.Group();
_ = J.M(J.Get(g_68, N.position, ref S[53]), N.set, ref S[54], J.X(c_65, ref S[55]), base_66, J.Z(c_65, ref S[56]));
_ = J.Set(J.Get(g_68, N.userData, ref S[58]), N.level, ref S[59], "rime");
_ = J.M(s_48, N.add, ref S[60], g_68);
Val col_69 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((J.N(r_63) * 0.96d), (J.N(r_63) * 1.06d), J.Add(h_64, (Val)(3d)), ((J.N(r_63) > 5d) ? 14d : 8d), 4d), frost_56);
_ = J.Set(J.Get(col_69, N.position, ref S[62]), N.y, ref S[63], ((J.N(h_64) - 3d) / 2d));
_ = J.Set(col_69, N.castShadow, ref S[65], J.Set(col_69, N.receiveShadow, ref S[64], true));
_ = J.M(g_68, N.add, ref S[66], col_69);
{ Val pa_72 = J.Get(J.Get(J.Get(col_69, N.geometry, ref S[67]), N.attributes, ref S[68]), N.position, ref S[69]);
Val R2_73 = rngf_33((J.N(r_63) * 13d));
{ double i_74 = 0d;
for (; (i_74 < J.N(J.Get(pa_72, N.count, ref S[71]))); i_74++) { { double k_75 = (1d + ((J.N(J.C(R2_73)) - 0.5d) * 0.12d));
_ = J.M(pa_72, N.setX, ref S[72], i_74, (J.N(J.M(pa_72, N.getX, ref S[73], i_74)) * k_75));
_ = J.M(pa_72, N.setZ, ref S[74], i_74, (J.N(J.M(pa_72, N.getZ, ref S[75], i_74)) * k_75));
} } }
_ = J.M(J.Get(col_69, N.geometry, ref S[76]), N.computeVertexNormals, ref S[77]);
}
Val cap_70 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((J.N(r_63) * 1.02d), (J.N(r_63) * 0.96d), 0.7d, ((J.N(r_63) > 5d) ? 14d : 8d)), snowM_57);
_ = J.Set(J.Get(cap_70, N.position, ref S[79]), N.y, ref S[80], (J.N(h_64) - 0.3d));
_ = J.Set(cap_70, N.receiveShadow, ref S[81], true);
_ = J.M(g_68, N.add, ref S[82], cap_70);
Val p_71 = J.O(L5, J.X(c_65, ref S[83]), J.Z(c_65, ref S[84]), r_63, top_67, (base_66 - 3d), true);
_ = J.M(J.Get(G_47, N.platforms, ref S[85]), N.push, ref S[86], p_71);
_ = J.M(M_world.colliders_141, N.push, ref S[87], J.O(L6, J.X(c_65, ref S[88]), J.Z(c_65, ref S[89]), r_63, top_67, true));
_ = J.M(J.Get(self, N.walls, ref S[90]), N.push, ref S[91], J.O(L7, J.X(c_65, ref S[92]), J.Z(c_65, ref S[93]), r_63, base_66, top_67, ((J.N(r_63) > 5d) ? 0.25d : 0.8d)));
} } }
{ Val sp_76 = J.At(J.Get(self, N.walls, ref S[94]), 1d);
_ = J.SetK(J.Get(Q_49, N.blossoms, ref S[99]), "rime-spire", J.New((Val)M_quests.Blossom_17, "rime-spire", "rime", (Val)new Three.Vector3(J.X(sp_76, ref S[96]), J.Add(J.Get(sp_76, N.top, ref S[97]), (Val)(1.3d)), J.Z(sp_76, ref S[98])), s_48));
_ = J.M(J.Get(Q_49, N.summits, ref S[100]), N.push, ref S[101], J.New((Val)M_quests.Summit_26, "rime-spire", (Val)new Three.Vector3(J.X(sp_76, ref S[102]), J.Get(sp_76, N.top, ref S[103]), J.Z(sp_76, ref S[104])), 2.6d));
_ = J.Set(Q_49, N.all, ref S[106], Lib.Object_values(J.Get(Q_49, N.blossoms, ref S[105])));
}
_ = J.Set(self, N.stones, ref S[143], J.M(STONES_28, N.map, ref S[107], J.F2((_4, p4_0, i_79) => { Val lx_77 = J.At(p4_0, 0d);
Val lz_78 = J.At(p4_0, 1d);
Val p_80 = M_world.P_134((Val)("rime"), J.N(lx_77), J.N(lz_78), 0d);
Val m_81 = (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(1d, 0d), rock_55);
_ = J.M(J.Get(m_81, N.scale, ref S[108]), N.set, ref S[109], 3d, 2.4d, 1.6d);
_ = J.M(J.Get(m_81, N.position, ref S[110]), N.set, ref S[111], J.X(p_80, ref S[112]), (J.Yn(p_80, ref S[113]) + 1.2d), J.Z(p_80, ref S[114]));
_ = J.Set(J.Get(m_81, N.rotation, ref S[116]), N.y, ref S[117], (J.N(i_79) * 0.7d));
_ = J.Set(m_81, N.castShadow, ref S[118], true);
_ = J.Set(J.Get(m_81, N.userData, ref S[120]), N.level, ref S[121], "rime");
_ = J.M(s_48, N.add, ref S[122], m_81);
Val sn_82 = (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(1d, 0d), snowM_57);
_ = J.M(J.Get(sn_82, N.scale, ref S[123]), N.set, ref S[124], 2.6d, 0.7d, 1.4d);
_ = J.M(J.Get(sn_82, N.position, ref S[125]), N.set, ref S[126], J.X(p_80, ref S[127]), (J.Yn(p_80, ref S[128]) + 3d), J.Z(p_80, ref S[129]));
_ = J.Set(J.Get(sn_82, N.rotation, ref S[131]), N.y, ref S[132], (J.N(i_79) * 0.7d));
_ = J.Set(J.Get(sn_82, N.userData, ref S[134]), N.level, ref S[135], "rime");
_ = J.M(s_48, N.add, ref S[136], sn_82);
_ = J.M(M_world.colliders_141, N.push, ref S[137], J.O(L8, J.X(p_80, ref S[138]), J.Z(p_80, ref S[139]), 2.2d, (J.Yn(p_80, ref S[140]) + 3.3d)));
return J.O(L9, J.X(p_80, ref S[141]), J.Z(p_80, ref S[142]), 3.2d);
})));
{ Val a_83 = M_world.P_134((Val)("rime"), (-20d), (-12d), 0d);
Val b_84 = M_world.P_134((Val)("rime"), 20d, (-46d), 0d);
_ = J.Set(self, N.field, ref S[148], J.O(L10, J.X(a_83, ref S[144]), J.X(b_84, ref S[145]), J.Z(b_84, ref S[146]), J.Z(a_83, ref S[147])));
}
Val mk_58(Val lx_85, Val lz_86, double sc_87, Val id_88) { Val p_89 = M_world.P_134((Val)("rime"), J.N(lx_85), J.N(lz_86), 0d);
Val b_90 = J.New((Val)M_entities.Brazier_49, id_88, p_89, s_48);
_ = J.M(J.Get(J.Get(b_90, N.obj, ref S[149]), N.scale, ref S[150]), N.setScalar, ref S[151], sc_87);
_ = J.Set(J.Get(b_90, N.top, ref S[154]), N.y, ref S[155], (J.Yn(p_89, ref S[153]) + (2.6d * sc_87)));
_ = J.Set(J.Get(J.Get(b_90, N.obj, ref S[158]), N.userData, ref S[159]), N.level, ref S[160], "rime");
_ = J.Set(b_90, N.isle, ref S[161], "rime");
return b_90;
}
_ = J.Set(self, N.bowls, ref S[167], J.M(BOWLS_29, N.map, ref S[162], J.F2((_6, p6_0, i_93) => { Val lx_91 = J.At(p6_0, 0d);
Val lz_92 = J.At(p6_0, 1d);
Val b_94 = mk_58(lx_91, lz_92, 0.72d, i_93);
_ = J.Set(J.Get(b_94, N.beacon, ref S[164]), N.visible, ref S[165], false);
_ = J.Set(b_94, N.life, ref S[166], 0d);
return b_94;
})));
_ = J.Set(self, N.fires, ref S[194], J.M(FIRES_30, N.map, ref S[168], J.F2((_7, p7_0, i_97) => { Val lx_95 = J.At(p7_0, 0d);
Val lz_96 = J.At(p7_0, 1d);
Val b_98 = default(Val);
if (J.Eq(i_97, (Val)(1d))) { Val w_99 = J.At(J.Get(self, N.walls, ref S[169]), 0d);
_ = (b_98 = J.New((Val)M_entities.Brazier_49, i_97, (Val)new Three.Vector3(J.X(w_99, ref S[170]), J.Get(w_99, N.top, ref S[171]), J.Z(w_99, ref S[172])), s_48));
_ = J.M(J.Get(J.Get(b_98, N.obj, ref S[173]), N.scale, ref S[174]), N.setScalar, ref S[175], 1.5d);
_ = J.Set(J.Get(b_98, N.top, ref S[178]), N.y, ref S[179], J.Add(J.Get(w_99, N.top, ref S[177]), (Val)(3.9d)));
_ = J.Set(J.Get(J.Get(b_98, N.obj, ref S[182]), N.userData, ref S[183]), N.level, ref S[184], "rime");
_ = J.Set(b_98, N.isle, ref S[185], "rime");
} else { _ = (b_98 = mk_58(lx_95, lz_96, 1.5d, i_97));
_ = J.M(M_world.colliders_141, N.push, ref S[186], J.O(L8, J.X(J.Get(b_98, N.pos, ref S[187]), ref S[188]), J.Z(J.Get(b_98, N.pos, ref S[189]), ref S[190]), 1.5d, (J.Yn(J.Get(b_98, N.pos, ref S[191]), ref S[192]) + 3.4d)));
}
_ = J.Set(b_98, N.watch, ref S[193], true);
return b_98;
})));
_ = J.MN(J.Get(G_47, N.allLamps, ref S[197]), N.push, ref S[198], J.A0().AddAll(J.Get(self, N.bowls, ref S[195])).AddAll(J.Get(self, N.fires, ref S[196])));
{ Val p_100 = M_world.P_134((Val)("rime"), J.N(J.At(SPRING_31, 0d)), J.N(J.At(SPRING_31, 1d)), 0d);
_ = J.Set(self, N.spring, ref S[199], p_100);
Val pool_101 = (Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(2.6d, 24d), N.rotateX, ref S[200], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L11, (Val)new Three.Color(0.55d, 0.9d, 1d))));
_ = J.M(J.Get(pool_101, N.position, ref S[201]), N.set, ref S[202], J.X(p_100, ref S[203]), (J.Yn(p_100, ref S[204]) + 0.06d), J.Z(p_100, ref S[205]));
_ = J.Set(J.Get(pool_101, N.userData, ref S[207]), N.level, ref S[208], "rime");
_ = J.M(s_48, N.add, ref S[209], pool_101);
Val rim_102 = (Val)new Three.Mesh(J.M((Val)new Three.TorusGeometry(2.7d, 0.45d, 6d, 20d), N.rotateX, ref S[210], (Math.PI / 2d)), rock_55);
_ = J.M(J.Get(rim_102, N.position, ref S[211]), N.set, ref S[212], J.X(p_100, ref S[213]), (J.Yn(p_100, ref S[214]) + 0.1d), J.Z(p_100, ref S[215]));
_ = J.Set(J.Get(rim_102, N.userData, ref S[217]), N.level, ref S[218], "rime");
_ = J.M(s_48, N.add, ref S[219], rim_102);
Val gl_103 = M_fx.glowSprite_24((Val)(10479871d), 7d, 0.4d);
_ = J.M(J.Get(gl_103, N.position, ref S[220]), N.set, ref S[221], J.X(p_100, ref S[222]), (J.Yn(p_100, ref S[223]) + 0.8d), J.Z(p_100, ref S[224]));
_ = J.Set(J.Get(gl_103, N.userData, ref S[226]), N.level, ref S[227], "rime");
_ = J.M(s_48, N.add, ref S[228], gl_103);
}
_ = J.Set(self, N.heart, ref S[229], J.New((Val)M_entities.Heart_88, M_world.P_134((Val)("rime"), 0d, 0d, 0d), s_48, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[230]), N.mat, ref S[231]), N.color, ref S[232]), N.setHex, ref S[233], 9418976d);
_ = J.Set(self, N.sky, ref S[234], aurora_34());
_ = J.M(J.Get(J.Get(self, N.sky, ref S[235]), N.position, ref S[236]), N.set, ref S[237], J.Get(I_53, N.cx, ref S[238]), J.Get(I_53, N.cy, ref S[239]), J.Get(I_53, N.cz, ref S[240]));
_ = J.Set(J.Get(J.Get(self, N.sky, ref S[243]), N.userData, ref S[244]), N.level, ref S[245], "rime");
_ = J.M(s_48, N.add, ref S[246], J.Get(self, N.sky, ref S[247]));
{ Val segs_105 = default(Val);
Val RR_104 = rngf_33(71d);
segs_105 = J.M(J.Get(I_53, N.paths, ref S[248]), N.flatMap, ref S[249], J.F1((_8, p_120) => J.M(J.M(p_120, N.slice, ref S[250], 1d), N.map, ref S[251], J.F2((_9, b_121, k_122) => J.A(J.GetK(p_120, k_122), b_121)))));
Val segD_106(double x_123, double z_124) => Lib.Math_minN(J.A0().AddAll(J.M(segs_105, N.map, ref S[252], J.F1((_11, p11_0) => { Val a_125 = J.At(p11_0, 0d);
Val b_126 = J.At(p11_0, 1d);
double dx_127 = (J.N(J.At(b_126, 0d)) - J.N(J.At(a_125, 0d)));
double dz_128 = (J.N(J.At(b_126, 1d)) - J.N(J.At(a_125, 1d)));
double t_129 = Lib.Max(0d, Lib.Min(1d, ((((x_123 - J.N(J.At(a_125, 0d))) * dx_127) + ((z_124 - J.N(J.At(a_125, 1d))) * dz_128)) / ((dx_127 * dx_127) + (dz_128 * dz_128)))));
return (Val)(Lib.Hypot(((x_123 - J.N(J.At(a_125, 0d))) - (dx_127 * t_129)), ((z_124 - J.N(J.At(a_125, 1d))) - (dz_128 * t_129))));
}))));
Val near_107(double lx_130, double lz_131, Val pts_132, double d_133) => J.M(pts_132, N.some, ref S[253], J.F1((_13, p13_0) => { Val x_134 = J.At(p13_0, 0d);
Val z_135 = J.At(p13_0, 1d);
return (Val)((Lib.Hypot((lx_130 - J.N(x_134)), (lz_131 - J.N(z_135))) < d_133)); }));
bool ok_108(double lx_136, double lz_137) { double d_138 = Lib.Hypot(lx_136, lz_137);
return (((((((((d_138 < (J.N(J.Get(I_53, N.R, ref S[255])) * 0.9d)) && (d_138 > 9d)) && (J.N(segD_106(lx_136, lz_137)) > 3d)) && (Lib.Hypot((lx_136 - J.Xn(M_world.RLAKE_73, ref S[259])), (lz_137 - J.Zn(M_world.RLAKE_73, ref S[260]))) > (J.Gn(M_world.RLAKE_73, N.r, ref S[261]) + 3d))) && !J.T(near_107(lx_136, lz_137, J.A(J.A(J.X(M_world.RMESA_74, ref S[262]), J.Z(M_world.RMESA_74, ref S[263]))), 9d))) && !J.T(near_107(lx_136, lz_137, J.A(J.A(J.X(M_world.RSPIRE_75, ref S[264]), J.Z(M_world.RSPIRE_75, ref S[265]))), 4d))) && !J.T(near_107(lx_136, lz_137, J.M(STONES_28, N.concat, ref S[266], BOWLS_29, FIRES_30, J.A(SPRING_31)), 4.5d))) && !((Math.Abs(lx_136) < 22d) && (lz_137 < (-12d)))) && (Lib.Hypot(lx_136, (lz_137 - 40d)) > 9d));
}
double N_109 = 110d;
Val pines_110 = J.A();
Val rocks_111 = (Val)new Three.InstancedMesh((Val)new Three.DodecahedronGeometry(1d, 0d), rock_55, 60d);
Val crys_112 = (Val)new Three.InstancedMesh((Val)new Three.OctahedronGeometry(0.55d, 0d), ice_54, 90d);
Val m4_113 = (Val)new Three.Matrix4();
Val q_114 = (Val)new Three.Quaternion();
Val sc_115 = (Val)new Three.Vector3();
Val up_116 = (Val)new Three.Vector3(0d, 1d, 0d);
double nt_117 = 0d;
double nr_118 = 0d;
double nc_119 = 0d;
{ double tries_139 = 0d;
for (; ((tries_139 < 3000d) && (((nt_117 < N_109) || (nr_118 < 60d)) || (nc_119 < 90d))); tries_139++) { { double lx_140 = (((J.N(J.C(RR_104)) * 2d) - 1d) * J.N(J.Get(I_53, N.R, ref S[267])));
double lz_141 = (((J.N(J.C(RR_104)) * 2d) - 1d) * J.N(J.Get(I_53, N.R, ref S[268])));
if (!ok_108(lx_140, lz_141)) { continue;
}
Val p_142 = M_world.P_134((Val)("rime"), lx_140, lz_141, 0d);
Val kind_143 = J.C(RR_104);
if (((J.N(kind_143) < 0.6d) && (nt_117 < N_109))) { double k_144 = (0.8d + (J.N(J.C(RR_104)) * 0.7d));
_ = J.M(q_114, N.setFromAxisAngle, ref S[269], up_116, (J.N(J.C(RR_104)) * 6d));
_ = J.M(m4_113, N.compose, ref S[270], J.M(v3_21, N.set, ref S[271], J.X(p_142, ref S[272]), (J.Yn(p_142, ref S[273]) - 0.1d), J.Z(p_142, ref S[274])), q_114, J.M(sc_115, N.set, ref S[275], k_144, (k_144 * (0.9d + (J.N(J.C(RR_104)) * 0.4d))), k_144));
_ = J.M(pines_110, N.push, ref S[276], J.M(J.M(m4_113, N.clone, ref S[277]), N.scale, ref S[278], J.M(sc_115, N.setScalar, ref S[279], 6.2d)));
nt_117++;
_ = J.M(M_world.colliders_141, N.push, ref S[280], J.O(L8, J.X(p_142, ref S[281]), J.Z(p_142, ref S[282]), (0.5d * k_144), (J.Yn(p_142, ref S[283]) + (5d * k_144))));
} else if (((J.N(kind_143) < 0.8d) && (nr_118 < 60d))) { _ = J.M(q_114, N.setFromEuler, ref S[284], (Val)new Three.Euler(J.C(RR_104), (J.N(J.C(RR_104)) * 6d), J.C(RR_104)));
_ = J.M(m4_113, N.compose, ref S[285], J.M(v3_21, N.set, ref S[286], J.X(p_142, ref S[287]), (J.Yn(p_142, ref S[288]) + 0.1d), J.Z(p_142, ref S[289])), q_114, J.M(sc_115, N.set, ref S[290], (0.7d + (J.N(J.C(RR_104)) * 1.2d)), (0.5d + (J.N(J.C(RR_104)) * 0.8d)), (0.7d + (J.N(J.C(RR_104)) * 1.1d))));
_ = J.M(rocks_111, N.setMatrixAt, ref S[291], nr_118++, m4_113);
} else if ((nc_119 < 90d)) { { double j_145 = 0d;
for (; ((j_145 < 3d) && (nc_119 < 90d)); j_145++) { { double x_146 = (J.Xn(p_142, ref S[292]) + ((J.N(J.C(RR_104)) - 0.5d) * 2.4d));
double z_147 = (J.Zn(p_142, ref S[293]) + ((J.N(J.C(RR_104)) - 0.5d) * 2.4d));
double y_148 = M_world.groundAt_132(x_146, z_147, (J.Yn(p_142, ref S[294]) + 3d));
double h_149 = (0.8d + (J.N(J.C(RR_104)) * 1.8d));
_ = J.M(q_114, N.setFromEuler, ref S[295], (Val)new Three.Euler(((J.N(J.C(RR_104)) - 0.5d) * 0.6d), (J.N(J.C(RR_104)) * 6d), ((J.N(J.C(RR_104)) - 0.5d) * 0.6d)));
_ = J.M(m4_113, N.compose, ref S[296], J.M(v3_21, N.set, ref S[297], x_146, (y_148 + (h_149 * 0.35d)), z_147), q_114, J.M(sc_115, N.set, ref S[298], (0.6d + (J.N(J.C(RR_104)) * 0.4d)), h_149, (0.6d + (J.N(J.C(RR_104)) * 0.4d))));
_ = J.M(crys_112, N.setMatrixAt, ref S[299], nc_119++, m4_113);
} } }
}


} } }
_ = J.Set(rocks_111, N.count, ref S[300], nr_118);
_ = J.Set(crys_112, N.count, ref S[301], nc_119);
_ = J.Set(rocks_111, N.castShadow, ref S[303], J.Set(crys_112, N.castShadow, ref S[302], true));
{ Arr t24 = J.It((Val)J.A0().AddAll(M_flora.plant_22(s_48, "pine", pines_110, J.A(16777215d, 15922938d, 15134452d), rngf_33(72d), (J.NN(out Val t25, J.Get(G_47, N.quality, ref S[304])) ? J.N(t25) : 1d), true)).Add(rocks_111).Add(crys_112)); for (int it24 = 0; it24 < t24.n; it24++) { Val im_150 = t24.a[it24];
{ _ = J.Set(J.Get(im_150, N.userData, ref S[306]), N.level, ref S[307], "rime");
_ = J.M(s_48, N.add, ref S[308], im_150);
} } }
}
{ Arr t27 = (kept131 ??= J.It(J.A(J.A(0d, (-13d), 1.2d), J.A((-1d), (-20d), 1.2d), J.A(1d, (-27d), 1.2d), J.A(0d, (-33d), 1.2d), J.A((-12d), 8d, 1.2d), J.A((-20d), 12d, 1.2d), J.A(16d, (-6d), 1.2d), J.A(18d, 12d, 1.2d), J.A(8d, 26d, 1.2d), J.A((-8d), 30d, 1.2d)))); for (int it27 = 0; it27 < t27.n; it27++) { Val lx_151 = J.At(t27.a[it27], 0d);
Val lz_152 = J.At(t27.a[it27], 1d);
Val up_153 = J.At(t27.a[it27], 2d);
{ _ = J.M(J.Get(G_47, N.motes, ref S[309]), N.add, ref S[310], M_world.P_134((Val)("rime"), J.N(lx_151), J.N(lz_152), J.N(up_153)));
} } }
{ Arr t28 = J.It(J.Get(self, N.walls, ref S[311])); for (int it28 = 0; it28 < t28.n; it28++) { Val w_154 = t28.a[it28];
{ { double k_155 = 1d;
for (; (k_155 <= 3d); k_155++) { { double a_156 = (k_155 * 1.9d);
_ = J.M(J.Get(G_47, N.motes, ref S[312]), N.add, ref S[313], (Val)new Three.Vector3((J.Xn(w_154, ref S[314]) + (Lib.Cos(a_156) * (J.Gn(w_154, N.r, ref S[315]) + 1d))), J.Add(J.Add(J.Get(w_154, N.@base, ref S[316]), (Val)((((J.N(J.Get(w_154, N.top, ref S[317])) - J.N(J.Get(w_154, N.@base, ref S[318]))) * k_155) / 4d))), (Val)(1d)), (J.Zn(w_154, ref S[319]) + (Lib.Sin(a_156) * (J.Gn(w_154, N.r, ref S[320]) + 1d)))));
} } }
} } }
{ double k_157 = 0d;
for (; (k_157 < 4d); k_157++) { { double a_158 = (((k_157 * Math.PI) / 2d) + 0.4d);
double d_159 = (J.N(J.Add(J.Get(J.Get(self, N.lake, ref S[321]), N.r, ref S[322]), J.Get(J.Get(self, N.lake, ref S[323]), N.isle, ref S[324]))) / 2d);
_ = J.M(J.Get(G_47, N.motes, ref S[325]), N.add, ref S[326], (Val)new Three.Vector3((J.Xn(J.Get(self, N.lake, ref S[327]), ref S[328]) + (Lib.Cos(a_158) * d_159)), (J.Yn(J.Get(self, N.lake, ref S[329]), ref S[330]) + 1.4d), (J.Zn(J.Get(self, N.lake, ref S[331]), ref S[332]) + (Lib.Sin(a_158) * d_159))));
} } }
_ = J.M(self, N.hud, ref S[333]);
_ = J.Set(self, N.watchS, ref S[334], 0d);
return default(Val);
}
public static Val Rime_35_hud(Val self) { Val bar_160 = J.M(Lib.g_document, N.createElement, ref S[335], "div");
_ = J.Set(J.Get(bar_160, N.style, ref S[337]), N.cssText, ref S[338], "position:absolute;left:0;top:10.5vh;display:none;align-items:center;gap:1vh;font:2.2vh sans-serif;color:#dff2ff;text-shadow:0 1px 3px #000");
_ = J.Set(bar_160, N.innerHTML, ref S[339], "<span style=\"font-size:3vh\">&#10052;</span><div style=\"width:18vh;height:1.2vh;background:rgba(11,13,22,.75);overflow:hidden;border:.2vh solid rgba(241,228,194,.45)\"><div class=\"rfill\" style=\"height:100%;width:100%;background:#e8a03c\"></div></div>");
_ = J.M((J.T(out Val t30, J.M(Lib.g_document, N.getElementById, ref S[340], "hud")) ? t30 : J.Get(Lib.g_document, N.body, ref S[341])), N.appendChild, ref S[342], bar_160);
_ = J.Set(self, N.bar, ref S[343], bar_160);
_ = J.Set(self, N.fill, ref S[345], J.M(bar_160, N.querySelector, ref S[344], ".rfill"));
Val fr_161 = J.M(Lib.g_document, N.createElement, ref S[346], "div");
_ = J.Set(J.Get(fr_161, N.style, ref S[348]), N.cssText, ref S[349], "position:fixed;inset:0;pointer-events:none;opacity:0;z-index:4;background:radial-gradient(ellipse at center, rgba(200,230,255,0) 45%, rgba(210,235,255,.55) 78%, rgba(235,248,255,.95) 100%)");
_ = J.M(J.Get(Lib.g_document, N.body, ref S[350]), N.appendChild, ref S[351], fr_161);
_ = J.Set(self, N.frost, ref S[352], fr_161);
return default(Val);
}
public static Val Rime_35_restore(Val self) { Val R_162 = default(Val);
R_162 = J.Get(J.Get(J.Get(self, N.G, ref S[353]), N.state, ref S[354]), N.rime, ref S[355]);
_ = J.M(J.Get(self, N.fires, ref S[356]), N.forEach, ref S[357], J.F2((_17, f_163, i_164) => { if (J.T(J.GetK(J.Get(R_162, N.fires, ref S[358]), i_164))) { _ = J.M(self, N.kindle, ref S[359], f_163, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[360]), N.setProgress, ref S[361], J.Len(J.M(J.Get(R_162, N.fires, ref S[362]), N.filter, ref S[363], Lib.g_Boolean)));
return default(Val);
}
public static Val Rime_35_interact(Val self, Val pl_165) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[364]), N.level, ref S[365]), (Val)("rime"))) { return Val.Null;
}
{ Arr t32 = J.It(J.Get(self, N.fires, ref S[366])); for (int it32 = 0; it32 < t32.n; it32++) { Val f_166 = t32.a[it32];
{ if (((!J.T(J.Get(f_166, N.lit, ref S[367])) && (Lib.Hypot((J.Xn(J.Get(f_166, N.pos, ref S[374]), ref S[375]) - J.Xn(pl_165, ref S[376])), (J.Zn(J.Get(f_166, N.pos, ref S[377]), ref S[378]) - J.Zn(pl_165, ref S[379]))) < 4d)) && (Math.Abs((J.Yn(J.Get(f_166, N.pos, ref S[383]), ref S[384]) - J.Yn(pl_165, ref S[385]))) < 3d))) { return J.O(L12, "<span class=\"btn x\">X</span> Kindle the watchfire", J.F0((_19) => J.M(self, N.kindle, ref S[386], f_166, false)));
}
} } }
return Val.Null;
}
public static Val Rime_35_kindle(Val self, Val f_167, Val quiet_168) { Val G_169 = J.Get(self, N.G, ref S[387]);
_ = J.M(f_167, N.light, ref S[388], G_169, true);
if (J.T(quiet_168)) { _ = J.Set(f_167, N.grow, ref S[389], 1d);
} else { _ = J.Set(f_167, N.grow, ref S[390], 0d);
}
_ = J.SetK(J.Get(J.Get(J.Get(G_169, N.state, ref S[395]), N.rime, ref S[396]), N.fires, ref S[397]), J.Get(f_167, N.id, ref S[394]), 1d);
double n_170 = J.Len(J.M(J.Get(J.Get(J.Get(G_169, N.state, ref S[398]), N.rime, ref S[399]), N.fires, ref S[400]), N.filter, ref S[401], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[402]), N.setProgress, ref S[403], n_170);
if (J.T(quiet_168)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_input.rumble_8(0.7d, 0.6d, 400d);
_ = M_fx.burst_22(J.Get(f_167, N.top, ref S[404]), J.O(L13, 70d, 16756832d, 9d, 1.4d, 0.6d, 4d));
_ = J.Set(self, N.warmth, ref S[405], 1d);
if ((n_170 < 3d)) { _ = J.M(J.Get(G_169, N.ui, ref S[406]), N.banner, ref S[407], "a watchfire burns", string.Concat(J.S(n_170), " of 3"), "Its warmth reaches a long way");
_ = J.M(J.Get(G_169, N.ui, ref S[408]), N.objective, ref S[409], string.Concat("Light the three watchfires of Rimehollow &nbsp; ", J.S(n_170), " / 3"), 9d);
} else { _ = J.M(J.Get(G_169, N.ui, ref S[410]), N.banner, ref S[411], "all three burn", "The Rime Heart stirs", "Go to the heart in the middle of the isle");
_ = J.M(J.Get(G_169, N.ui, ref S[412]), N.objective, ref S[413], "Wake the Rime Heart", 14d);
}
_ = J.M(G_169, N.save, ref S[414]);
return default(Val);
}
public static Val Rime_35_inLake(Val self, Val x_171, Val z_172) { double d_173 = Lib.Hypot((J.N(x_171) - J.Xn(J.Get(self, N.lake, ref S[415]), ref S[416])), (J.N(z_172) - J.Zn(J.Get(self, N.lake, ref S[417]), ref S[418])));
return (Val)(((d_173 < J.Gn(J.Get(self, N.lake, ref S[421]), N.r, ref S[422])) && (d_173 > J.N(J.Get(J.Get(self, N.lake, ref S[425]), N.isle, ref S[426])))));
}
public static Val Rime_35_addIce(Val self, Val p_174) { _ = J.Set(self, N.made, ref S[428], ((J.T(out double t35, J.Gn(self, N.made, ref S[427])) ? t35 : 0d) + 1d));
_ = J.M(J.Get(self, N.ice, ref S[429]), N.push, ref S[430], p_174);
_ = J.M(J.Get(J.Get(self, N.G, ref S[431]), N.platforms, ref S[432]), N.push, ref S[433], p_174);
_ = J.M(J.Get(J.Get(self, N.G, ref S[434]), N.scene, ref S[435]), N.add, ref S[436], J.Get(p_174, N.mesh, ref S[437]));
if ((J.Len(J.Get(self, N.ice, ref S[439])) > MAX_ICE_27)) { _ = J.M(self, N.melt, ref S[440], J.At(J.Get(self, N.ice, ref S[441]), 0d));
}
return default(Val);
}
public static Val Rime_35_melt(Val self, Val p_175) { double i_176 = J.N(J.M(J.Get(self, N.ice, ref S[442]), N.indexOf, ref S[443], p_175));
if ((i_176 < 0d)) { return default(Val);
}
_ = J.M(J.Get(self, N.ice, ref S[444]), N.splice, ref S[445], i_176, 1d);
double j_177 = J.N(J.M(J.Get(J.Get(self, N.G, ref S[446]), N.platforms, ref S[447]), N.indexOf, ref S[448], p_175));
if ((j_177 >= 0d)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[449]), N.platforms, ref S[450]), N.splice, ref S[451], j_177, 1d);
}
_ = J.M(J.Get(J.Get(self, N.G, ref S[452]), N.scene, ref S[453]), N.remove, ref S[454], J.Get(p_175, N.mesh, ref S[455]));
_ = M_fx.burst_22(J.M(v3_21, N.set, ref S[456], J.X(p_175, ref S[457]), J.Get(p_175, N.top, ref S[458]), J.Z(p_175, ref S[459])), J.O(L14, 16d, 14677247d, 3d, 0.6d, 0.4d));
return default(Val);
}
public static Val Rime_35_waterAt(Val self, Val pos_178, Val r_179) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[460]), N.level, ref S[461]), (Val)("rime"))) { return (Val)(false);
}
bool hit_180 = false;
Val G_181 = J.Get(self, N.G, ref S[462]);
Val pl_182 = J.Get(J.Get(G_181, N.player, ref S[463]), N.pos, ref S[464]);
{ Arr t36 = J.It(J.Get(self, N.bowls, ref S[465])); for (int it36 = 0; it36 < t36.n; it36++) { Val b_183 = t36.a[it36];
{ if ((J.T(J.Get(b_183, N.lit, ref S[466])) && (J.N(J.M(J.Get(b_183, N.top, ref S[469]), N.distanceTo, ref S[470], pos_178)) < J.N(J.Add(r_179, (Val)(0.8d)))))) { _ = J.M(b_183, N.snuff, ref S[471]);
_ = J.Set(b_183, N.life, ref S[472], 0d);
_ = (hit_180 = true);
_ = J.M(G_181, N.hintOnce, ref S[473], "rime-douse", "Water puts the fire bowls out. Mind where you throw it.", 7d);
}
} } }
{ Arr t37 = J.It(J.Get(self, N.walls, ref S[474])); for (int it37 = 0; it37 < t37.n; it37++) { Val w_184 = t37.a[it37];
{ double y_188 = default(double);
double cx_190 = default(double);
double cz_191 = default(double);
double dx_185 = (J.Xn(pos_178, ref S[475]) - J.Xn(w_184, ref S[476]));
double dz_186 = (J.Zn(pos_178, ref S[477]) - J.Zn(w_184, ref S[478]));
double d_187 = Lib.Hypot(dx_185, dz_186);
if ((((d_187 > (J.Gn(w_184, N.r, ref S[480]) + 1.8d)) || (J.Yn(pos_178, ref S[483]) < J.N(J.Add(J.Get(w_184, N.@base, ref S[484]), (Val)(0.6d))))) || (J.Yn(pos_178, ref S[487]) > (J.N(J.Get(w_184, N.top, ref S[488])) - 0.3d)))) { continue;
}
y_188 = Lib.Min(J.Yn(pos_178, ref S[489]), (J.N(J.Get(w_184, N.top, ref S[490])) - 0.4d));
if ((Lib.Hypot((J.Xn(pl_182, ref S[496]) - J.Xn(w_184, ref S[497])), (J.Zn(pl_182, ref S[498]) - J.Zn(w_184, ref S[499]))) < (J.Gn(w_184, N.r, ref S[500]) + 6d))) { _ = (y_188 = Lib.Min(y_188, (J.Yn(pl_182, ref S[501]) + 2.5d)));
}
_ = (y_188 = Lib.Max(y_188, J.N(J.Add(J.Get(w_184, N.@base, ref S[502]), (Val)(1d)))));
double a_189 = Lib.Atan2(dz_186, dx_185);
cx_190 = (J.Xn(w_184, ref S[503]) + (Lib.Cos(a_189) * (J.Gn(w_184, N.r, ref S[504]) + 0.95d)));
cz_191 = (J.Zn(w_184, ref S[505]) + (Lib.Sin(a_189) * (J.Gn(w_184, N.r, ref S[506]) + 0.95d)));
Val old_192 = J.M(J.Get(self, N.ice, ref S[507]), N.find, ref S[508], J.F1((_25, p_195) => (Val)(((Lib.Hypot((J.Xn(p_195, ref S[511]) - cx_190), (J.Zn(p_195, ref S[512]) - cz_191)) < 2.2d) && (Math.Abs((J.N(J.Get(p_195, N.top, ref S[514])) - y_188)) < 1.4d)))));
if (J.T(old_192)) { _ = J.Set(old_192, N.life, ref S[515], LEDGE_SECS_25);
return (Val)(true);
}
Val mesh_193 = (Val)new Three.Group();
_ = J.M(J.Get(mesh_193, N.position, ref S[516]), N.set, ref S[517], cx_190, y_188, cz_191);
_ = J.Set(J.Get(mesh_193, N.rotation, ref S[519]), N.y, ref S[520], (-a_189));
Val slab_194 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.4d, 1.1d, 0.45d, 7d), J.Get(self, N.iceMat, ref S[521]));
_ = J.Set(J.Get(slab_194, N.position, ref S[523]), N.y, ref S[524], (-0.22d));
_ = J.Set(slab_194, N.castShadow, ref S[525], true);
_ = J.M(mesh_193, N.add, ref S[526], slab_194);
{ double k_196 = 0d;
for (; (k_196 < 4d); k_196++) { { Val ic_197 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.16d, (0.9d + ((k_196 % 2d) * 0.5d)), 5d), J.Get(self, N.iceMat, ref S[527]));
_ = J.Set(J.Get(ic_197, N.rotation, ref S[529]), N.x, ref S[530], Math.PI);
_ = J.M(J.Get(ic_197, N.position, ref S[531]), N.set, ref S[532], ((k_196 - 1.5d) * 0.55d), (-0.85d), (0.3d * (k_196 % 2d)));
_ = J.M(mesh_193, N.add, ref S[533], ic_197);
} } }
_ = J.Set(J.Get(mesh_193, N.userData, ref S[535]), N.level, ref S[536], "rime");
_ = J.M(self, N.addIce, ref S[537], J.O(L15, cx_190, cz_191, 1.35d, y_188, (y_188 - 0.5d), true, mesh_193, LEDGE_SECS_25, true));
_ = M_audio.sfx_20((Val)("ice"), 1d);
_ = M_fx.burst_22(J.M(v3_21, N.set, ref S[538], cx_190, y_188, cz_191), J.O(L14, 24d, 14677759d, 4d, 0.7d, 0.45d));
_ = J.M(G_181, N.hintOnce, ref S[539], "rime-ledge", "Water freezes on the frost wall. Throw it a little above you and climb.", 9d);
return (Val)(true);
} } }
if ((J.T(J.M(self, N.inLake, ref S[540], J.X(pos_178, ref S[541]), J.Z(pos_178, ref S[542]))) && (Math.Abs((J.Yn(pos_178, ref S[546]) - J.Yn(J.Get(self, N.lake, ref S[547]), ref S[548]))) < 3d))) { Val old_198 = J.M(J.Get(self, N.ice, ref S[549]), N.find, ref S[550], J.F1((_26, p_200) => (Val)((!J.T(J.Get(p_200, N.ledge, ref S[551])) && (Lib.Hypot((J.Xn(p_200, ref S[556]) - J.Xn(pos_178, ref S[557])), (J.Zn(p_200, ref S[558]) - J.Zn(pos_178, ref S[559]))) < 2.8d)))));
if (J.T(old_198)) { _ = J.Set(old_198, N.life, ref S[560], FLOE_SECS_26);
return (Val)(true);
}
Val mesh_199 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.95d, 1.6d, 0.5d, 8d), J.Get(self, N.iceMat, ref S[561]));
_ = J.M(J.Get(mesh_199, N.position, ref S[562]), N.set, ref S[563], J.X(pos_178, ref S[564]), (J.Yn(J.Get(self, N.lake, ref S[565]), ref S[566]) + 0.05d), J.Z(pos_178, ref S[567]));
_ = J.Set(J.Get(mesh_199, N.rotation, ref S[569]), N.y, ref S[570], (Lib.Random() * 3d));
_ = J.Set(mesh_199, N.receiveShadow, ref S[571], true);
_ = J.Set(J.Get(mesh_199, N.userData, ref S[573]), N.level, ref S[574], "rime");
_ = J.M(self, N.addIce, ref S[575], J.O(L16, J.X(pos_178, ref S[576]), J.Z(pos_178, ref S[577]), 1.95d, (J.Yn(J.Get(self, N.lake, ref S[578]), ref S[579]) + 0.3d), (J.Yn(J.Get(self, N.lake, ref S[580]), ref S[581]) - 0.6d), true, mesh_199, FLOE_SECS_26, true));
_ = M_audio.sfx_20((Val)("ice"), 1d);
_ = M_fx.burst_22(J.M(v3_21, N.set, ref S[582], J.X(pos_178, ref S[583]), (J.Yn(J.Get(self, N.lake, ref S[584]), ref S[585]) + 0.3d), J.Z(pos_178, ref S[586])), J.O(L17, 24d, 14677759d, 4d, 0.7d, 0.45d, true));
_ = J.M(G_181, N.hintOnce, ref S[587], "rime-floe", "The lake freezes where the water lands. A floe holds for a while.", 9d);
return (Val)(true);
}
return (Val)(hit_180);
}
public static Val Rime_35_fireAt(Val self, Val pos_201, Val r_202) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[588]), N.level, ref S[589]), (Val)("rime"))) { return (Val)(false);
}
bool hit_203 = false;
{ Arr t46 = J.It(J.Get(self, N.bowls, ref S[590])); for (int it46 = 0; it46 < t46.n; it46++) { Val b_204 = t46.a[it46];
{ if ((!J.T(J.Get(b_204, N.lit, ref S[591])) && (J.N(J.M(J.Get(b_204, N.top, ref S[594]), N.distanceTo, ref S[595], pos_201)) < J.N(J.Add(r_202, (Val)(1.4d)))))) { _ = J.M(b_204, N.light, ref S[596], J.Get(self, N.G, ref S[597]), true);
_ = J.Set(b_204, N.grow, ref S[598], 0d);
_ = J.Set(b_204, N.life, ref S[599], BOWL_SECS_24);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.Get(b_204, N.top, ref S[600]), J.O(L13, 40d, 16756832d, 7d, 1d, 0.5d, 3d));
_ = (hit_203 = true);
_ = J.M(J.Get(self, N.G, ref S[601]), N.hintOnce, ref S[602], "rime-bowl", "A fire bowl. Stand close to warm up. It burns out after a while; light it again.", 9d);
} else if ((J.T(J.Get(b_204, N.lit, ref S[603])) && (J.N(J.M(J.Get(b_204, N.top, ref S[606]), N.distanceTo, ref S[607], pos_201)) < J.N(J.Add(r_202, (Val)(1.4d)))))) { _ = J.Set(b_204, N.life, ref S[608], BOWL_SECS_24);
_ = (hit_203 = true);
}

} } }
{ Arr t47 = J.It(J.Get(self, N.fires, ref S[609])); for (int it47 = 0; it47 < t47.n; it47++) { Val f_205 = t47.a[it47];
{ if ((!J.T(J.Get(f_205, N.lit, ref S[610])) && (J.N(J.M(J.Get(f_205, N.top, ref S[613]), N.distanceTo, ref S[614], pos_201)) < J.N(J.Add(r_202, (Val)(1.6d)))))) { _ = (hit_203 = true);
_ = J.M(J.Get(self, N.G, ref S[615]), N.hintOnce, ref S[616], "rime-watch", "The watchfire's wood is frozen through. Kindle it by hand: walk up to it.", 8d);
}
} } }
{ Arr t48 = J.It((Val)J.A0().AddAll(J.Get(self, N.ice, ref S[617]))); for (int it48 = 0; it48 < t48.n; it48++) { Val p_206 = t48.a[it48];
{ if (((Lib.Hypot((J.Xn(p_206, ref S[623]) - J.Xn(pos_201, ref S[624])), (J.Zn(p_206, ref S[625]) - J.Zn(pos_201, ref S[626]))) < J.N(J.Add(r_202, J.Get(p_206, N.r, ref S[627])))) && (Math.Abs((J.N(J.Get(p_206, N.top, ref S[630])) - J.Yn(pos_201, ref S[631]))) < J.N(J.Add(r_202, (Val)(1d)))))) { _ = J.M(self, N.melt, ref S[632], p_206);
_ = (hit_203 = true);
}
} } }
return (Val)(hit_203);
}
public static Val Rime_35_targets(Val self, Val consider_207, Val wantFire_208, Val wantWater_209) { Val G_210 = J.Get(self, N.G, ref S[633]);
if (!J.Eq(J.Get(G_210, N.level, ref S[634]), (Val)("rime"))) { return default(Val);
}
Val pl_211 = J.Get(G_210, N.player, ref S[635]);
if (J.T(wantFire_208)) { { Arr t49 = J.It(J.Get(self, N.bowls, ref S[636])); for (int it49 = 0; it49 < t49.n; it49++) { Val b_212 = t49.a[it49];
{ if (!J.T(J.Get(b_212, N.lit, ref S[637]))) { _ = J.C(consider_207, J.Get(b_212, N.top, ref S[638]), 0.05d);
}
} } }
}
if (!J.T(wantWater_209)) { return default(Val);
}
{ Arr t50 = J.It(J.Get(self, N.walls, ref S[639])); for (int it50 = 0; it50 < t50.n; it50++) { Val w_213 = t50.a[it50];
{ double y_218 = default(double);
double cx_219 = default(double);
double cz_220 = default(double);
double dx_214 = (J.Xn(J.Get(pl_211, N.pos, ref S[640]), ref S[641]) - J.Xn(w_213, ref S[642]));
double dz_215 = (J.Zn(J.Get(pl_211, N.pos, ref S[643]), ref S[644]) - J.Zn(w_213, ref S[645]));
double d_216 = Lib.Hypot(dx_214, dz_215);
if (((d_216 > (J.Gn(w_213, N.r, ref S[647]) + 7d)) || (J.Yn(J.Get(pl_211, N.pos, ref S[651]), ref S[652]) > (J.N(J.Get(w_213, N.top, ref S[653])) - 1.2d)))) { continue;
}
Val a_217 = J.Add((Val)(Lib.Atan2(dz_215, dx_214)), J.Get(w_213, N.step, ref S[654]));
y_218 = Lib.Min((J.Yn(J.Get(pl_211, N.pos, ref S[655]), ref S[656]) + 2.4d), (J.N(J.Get(w_213, N.top, ref S[657])) - 0.4d));
cx_219 = (J.Xn(w_213, ref S[658]) + (Lib.Cos(J.N(a_217)) * (J.Gn(w_213, N.r, ref S[659]) + 0.95d)));
cz_220 = (J.Zn(w_213, ref S[660]) + (Lib.Sin(J.N(a_217)) * (J.Gn(w_213, N.r, ref S[661]) + 0.95d)));
if (J.T(J.M(J.Get(self, N.ice, ref S[662]), N.some, ref S[663], J.F1((_29, p_221) => (Val)(((Lib.Hypot((J.Xn(p_221, ref S[666]) - cx_219), (J.Zn(p_221, ref S[667]) - cz_220)) < 2d) && (Math.Abs((J.N(J.Get(p_221, N.top, ref S[669])) - y_218)) < 1.2d))))))) { continue;
}
_ = J.C(consider_207, (Val)new Three.Vector3((J.Xn(w_213, ref S[670]) + (Lib.Cos(J.N(a_217)) * (J.Gn(w_213, N.r, ref S[671]) + 0.2d))), y_218, (J.Zn(w_213, ref S[672]) + (Lib.Sin(J.N(a_217)) * (J.Gn(w_213, N.r, ref S[673]) + 0.2d)))), 0.4d);
} } }
if ((Lib.Hypot((J.Xn(J.Get(pl_211, N.pos, ref S[684]), ref S[685]) - J.Xn(J.Get(self, N.lake, ref S[686]), ref S[687])), (J.Zn(J.Get(pl_211, N.pos, ref S[688]), ref S[689]) - J.Zn(J.Get(self, N.lake, ref S[690]), ref S[691]))) < (J.Gn(J.Get(self, N.lake, ref S[692]), N.r, ref S[693]) + 6d))) { double fx_222 = Lib.Sin(J.Gn(pl_211, N.yaw, ref S[694]));
double fz_223 = Lib.Cos(J.Gn(pl_211, N.yaw, ref S[695]));
{ Arr t52 = (kept132 ??= J.It(J.A(3.4d, 4.6d, 5.8d))); for (int it52 = 0; it52 < t52.n; it52++) { Val k_224 = t52.a[it52];
{ double x_225 = default(double);
double z_226 = default(double);
x_225 = (J.Xn(J.Get(pl_211, N.pos, ref S[696]), ref S[697]) + (fx_222 * J.N(k_224)));
z_226 = (J.Zn(J.Get(pl_211, N.pos, ref S[698]), ref S[699]) + (fz_223 * J.N(k_224)));
if (!J.T(J.M(self, N.inLake, ref S[700], x_225, z_226))) { continue;
}
if (!J.T(J.M(J.Get(self, N.ice, ref S[701]), N.some, ref S[702], J.F1((_30, p_227) => (J.T(out Val t53, J.Get(p_227, N.floe, ref S[703])) ? (Val)((Lib.Hypot((J.Xn(p_227, ref S[706]) - x_225), (J.Zn(p_227, ref S[707]) - z_226)) < 2.6d)) : t53))))) { _ = J.C(consider_207, (Val)new Three.Vector3(x_225, J.Y(J.Get(self, N.lake, ref S[708]), ref S[709]), z_226), 0.45d);
}
break;
} } }
}
return default(Val);
}
public static Val Rime_35_solidHit(Val self, Val p_228) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[710]), N.level, ref S[711]), (Val)("rime"))) { return (Val)(false);
}
return (J.T(out Val t54, J.M(J.Get(self, N.walls, ref S[712]), N.some, ref S[713], J.F1((_32, w_229) => (Val)((((Lib.Hypot((J.Xn(p_228, ref S[719]) - J.Xn(w_229, ref S[720])), (J.Zn(p_228, ref S[721]) - J.Zn(w_229, ref S[722]))) < (J.Gn(w_229, N.r, ref S[723]) + 0.5d)) && (J.Yn(p_228, ref S[726]) < J.N(J.Get(w_229, N.top, ref S[727])))) && (J.Yn(p_228, ref S[730]) > J.N(J.Get(w_229, N.@base, ref S[731])))))))) ? t54 : (J.T(out Val t56, J.M(self, N.inLake, ref S[732], J.X(p_228, ref S[733]), J.Z(p_228, ref S[734]))) ? (Val)((J.Yn(p_228, ref S[738]) < (J.Yn(J.Get(self, N.lake, ref S[739]), ref S[740]) + 0.25d))) : t56));
}
public static Val Rime_35_heat(Val self, Val p_230) { if (J.T(J.M(J.Get(self, N.bowls, ref S[741]), N.some, ref S[742], J.F1((_34, b_232) => (J.T(out Val t57, (J.T(out Val t58, J.Get(b_232, N.lit, ref S[743])) ? (Val)((Lib.Hypot((J.Xn(J.Get(b_232, N.pos, ref S[750]), ref S[751]) - J.Xn(p_230, ref S[752])), (J.Zn(J.Get(b_232, N.pos, ref S[753]), ref S[754]) - J.Zn(p_230, ref S[755]))) < 6.5d)) : t58)) ? (Val)((Math.Abs((J.Yn(J.Get(b_232, N.pos, ref S[759]), ref S[760]) - J.Yn(p_230, ref S[761]))) < 5d)) : t57))))) { return (Val)(true);
}
if (J.T(J.M(J.Get(self, N.fires, ref S[762]), N.some, ref S[763], J.F1((_35, b_233) => (J.T(out Val t59, (J.T(out Val t60, J.Get(b_233, N.lit, ref S[764])) ? (Val)((Lib.Hypot((J.Xn(J.Get(b_233, N.pos, ref S[771]), ref S[772]) - J.Xn(p_230, ref S[773])), (J.Zn(J.Get(b_233, N.pos, ref S[774]), ref S[775]) - J.Zn(p_230, ref S[776]))) < 11d)) : t60)) ? (Val)((Math.Abs((J.Yn(J.Get(b_233, N.pos, ref S[780]), ref S[781]) - J.Yn(p_230, ref S[782]))) < 8d)) : t59))))) { return (Val)(true);
}
if ((Lib.Hypot((J.Xn(J.Get(self, N.spring, ref S[789]), ref S[790]) - J.Xn(p_230, ref S[791])), (J.Zn(J.Get(self, N.spring, ref S[792]), ref S[793]) - J.Zn(p_230, ref S[794]))) < 6d)) { return (Val)(true);
}
Val v_231 = J.Get(J.Get(self, N.G, ref S[795]), N.voyage, ref S[796]);
return (Val)(!!((J.T((J.NN(out Val t61, v_231) ? J.Get(J.Get(t61, N.ship, ref S[797]), N.visible, ref S[798]) : default(Val))) && J.Eq(J.Get(v_231, N.at, ref S[799]), (Val)("rime"))) && (J.N(J.M(J.M(v_231, N.helmPos, ref S[802]), N.distanceTo, ref S[803], p_230)) < 9d)));
}
public static Val Rime_35_update(Val self, Val dt_234) { Val p_241 = default(Val);
Val G_235 = J.Get(self, N.G, ref S[804]);
Val pl_236 = J.Get(G_235, N.player, ref S[805]);
bool here_237 = J.Eq(J.Get(G_235, N.level, ref S[806]), (Val)("rime"));
_ = J.M(J.Get(self, N.heart, ref S[807]), N.update, ref S[808], dt_234, G_235);
bool awake_238 = !!J.T(J.Get(J.Get(G_235, N.state, ref S[809]), N.heart10, ref S[810]));
{ Arr t62 = J.It(J.Get(J.Get(J.Get(self, N.sky, ref S[811]), N.userData, ref S[812]), N.mats, ref S[813])); for (int it62 = 0; it62 < t62.n; it62++) { Val m_248 = t62.a[it62];
{ _ = J.Set(J.Get(J.Get(m_248, N.uniforms, ref S[817]), N.uT, ref S[818]), N.value, ref S[819], J.Get(G_235, N.time, ref S[816]));
_ = J.Set(J.Tmp(out Val t64, J.Get(J.Get(m_248, N.uniforms, ref S[820]), N.uK, ref S[821])), N.value, ref S[827], J.Add(J.Get(t64, N.value, ref S[822]), (Val)((((awake_238 ? 1d : (0.15d + (0.85d * J.Gn(G_235, N.warm, ref S[823])))) - J.N(J.Get(J.Get(J.Get(m_248, N.uniforms, ref S[824]), N.uK, ref S[825]), N.value, ref S[826]))) * Lib.Min(1d, J.N(dt_234))))));
} } }
{ Arr t65 = J.It((Val)J.A0().AddAll(J.Get(self, N.bowls, ref S[828])).AddAll(J.Get(self, N.fires, ref S[829]))); for (int it65 = 0; it65 < t65.n; it65++) { Val b_249 = t65.a[it65];
{ _ = J.M(b_249, N.update, ref S[830], dt_234, G_235);
} } }
if (!here_237) { _ = J.Set(J.Get(J.Get(self, N.bar, ref S[833]), N.style, ref S[834]), N.display, ref S[835], "none");
_ = J.Set(J.Get(J.Get(self, N.frost, ref S[838]), N.style, ref S[839]), N.opacity, ref S[840], 0d);
_ = J.Set(self, N.gusting, ref S[841], false);
return default(Val);
}
{ Arr t68 = J.It(J.Get(self, N.bowls, ref S[842])); for (int it68 = 0; it68 < t68.n; it68++) { Val b_250 = t68.a[it68];
{ if ((J.T(J.Get(b_250, N.lit, ref S[843])) && (J.Set(b_250, N.life, ref S[847], (J.Gn(b_250, N.life, ref S[846]) - J.N(dt_234))) <= 0d))) { _ = J.M(b_250, N.snuff, ref S[848]);
}
} } }
{ Arr t69 = J.It((Val)J.A0().AddAll(J.Get(self, N.ice, ref S[849]))); for (int it69 = 0; it69 < t69.n; it69++) { Val p_251 = t69.a[it69];
{ _ = J.Set(p_251, N.life, ref S[851], (J.Gn(p_251, N.life, ref S[850]) - J.N(dt_234)));
_ = J.Set(J.Get(p_251, N.mesh, ref S[857]), N.visible, ref S[858], ((J.Gn(p_251, N.life, ref S[854]) > 4d) || (Lib.Sin((J.N(J.Get(G_235, N.time, ref S[856])) * 16d)) > (-0.3d))));
if ((J.Gn(p_251, N.life, ref S[860]) <= 0d)) { _ = J.M(self, N.melt, ref S[861], p_251);
}
} } }
{ Arr t72 = J.It(J.Get(self, N.fires, ref S[862])); for (int it72 = 0; it72 < t72.n; it72++) { Val f_252 = t72.a[it72];
{ _ = J.Set(J.Get(f_252, N.beacon, ref S[865]), N.visible, ref S[866], !J.T(J.Get(f_252, N.lit, ref S[864])));
} } }
double t_239 = (J.N(J.Get(G_235, N.time, ref S[867])) % J.Gn(GUST_32, N.period, ref S[868]));
Val F_240 = J.Get(self, N.field, ref S[869]);
p_241 = J.Get(pl_236, N.pos, ref S[870]);
bool inField_242 = (((((J.Xn(p_241, ref S[873]) > J.Gn(F_240, N.x0, ref S[874])) && (J.Xn(p_241, ref S[877]) < J.Gn(F_240, N.x1, ref S[878]))) && (J.Zn(p_241, ref S[881]) > J.Gn(F_240, N.z0, ref S[882]))) && (J.Zn(p_241, ref S[885]) < J.Gn(F_240, N.z1, ref S[886]))) && !awake_238);
Val wasGust_243 = J.Get(self, N.gusting, ref S[887]);
_ = J.Set(self, N.gusting, ref S[890], (inField_242 && (t_239 < J.N(J.Get(GUST_32, N.on, ref S[889])))));
if ((J.T(J.Get(self, N.gusting, ref S[891])) && !J.T(wasGust_243))) { _ = M_audio.sfx_20((Val)("glide"), 1d);
_ = J.M(G_235, N.hintOnce, ref S[892], "rime-blizzard", "The blizzard comes in gusts. Shelter behind the stones until it passes.", 9d);
}
Val sheltered_244 = J.M(J.Get(self, N.stones, ref S[893]), N.some, ref S[894], J.F1((_37, s_253) => (Val)((((Math.Abs((J.Xn(s_253, ref S[898]) - J.Xn(p_241, ref S[899]))) < J.N(J.Get(s_253, N.w, ref S[900]))) && ((J.Zn(p_241, ref S[903]) - J.Zn(s_253, ref S[904])) > 0.5d)) && ((J.Zn(p_241, ref S[907]) - J.Zn(s_253, ref S[908])) < 5.5d)))));
if (((J.T(J.Get(self, N.gusting, ref S[909])) && !J.T(sheltered_244)) && !J.T(J.Get(pl_236, N.frozen, ref S[910])))) { _ = J.Set(p_241, N.z, ref S[914], (J.Zn(p_241, ref S[911]) + ((J.N(J.Get(GUST_32, N.push, ref S[912])) * J.N(dt_234)) * (J.T(J.Get(pl_236, N.grounded, ref S[913])) ? 1d : 1.4d))));
}
Val busy_245 = (J.T(out Val t76, (J.T(out Val t77, (J.T(out Val t78, J.Get(pl_236, N.frozen, ref S[915])) ? t78 : J.Get(G_235, N.cut, ref S[916]))) ? t77 : (J.NN(out Val t79, J.Get(G_235, N.voyage, ref S[917])) ? J.Get(t79, N.travel, ref S[918]) : default(Val)))) ? t76 : (Val)(!J.Eq(J.Get(G_235, N.mode, ref S[919]), (Val)("play"))));
bool deep_246 = !!J.T((J.NN(out Val t80, J.Get(self, N.deepCold, ref S[920])) ? J.CS(t80, self, p_241) : default(Val)));
if ((awake_238 && !deep_246)) { _ = J.Set(self, N.warmth, ref S[921], 1d);
} else if (!J.T(busy_245)) { if (J.T(J.M(self, N.heat, ref S[922], p_241))) { _ = J.Set(self, N.warmth, ref S[924], Lib.Min(1d, (J.Gn(self, N.warmth, ref S[923]) + (J.N(dt_234) * 0.6d))));
if (J.T(J.Get(pl_236, N.grounded, ref S[925]))) { _ = J.M((J.NN(out Val t81, J.Get(self, N.warmSpot, ref S[926])) ? t81 : (Val)J.Set(self, N.warmSpot, ref S[928], J.M(p_241, N.clone, ref S[927]))), N.copy, ref S[929], p_241);
}
} else { _ = J.Set(self, N.warmth, ref S[935], (J.Gn(self, N.warmth, ref S[930]) - (((J.N(dt_234) / WARM_SECS_22) * ((J.T(J.Get(self, N.gusting, ref S[931])) && !J.T(sheltered_244)) ? GUST_DRAIN_23 : 1d)) * (J.T((J.NN(out Val t82, J.Get(J.Get(self, N.G, ref S[932]), N.charms, ref S[933])) ? J.M(t82, N.on, ref S[934], "rime") : default(Val))) ? 0.5d : 1d))));
}
if ((J.Gn(self, N.warmth, ref S[937]) < 0.35d)) { _ = J.M(G_235, N.hintOnce, ref S[938], "rime-cold", "The cold is getting in. Get to a fire: light a bowl with Ember, or find the hot spring.", 9d);
}
if ((J.Gn(self, N.warmth, ref S[940]) <= 0d)) { _ = J.M(self, N.chill, ref S[941], "The cold drove you back to the last fire.");
}
}

if ((((J.T(J.Get(pl_236, N.grounded, ref S[942])) && !J.T(J.Get(pl_236, N.standingOn, ref S[943]))) && !J.T(J.M(self, N.inLake, ref S[944], J.X(p_241, ref S[945]), J.Z(p_241, ref S[946])))) && (J.Yn(p_241, ref S[950]) > (J.Yn(J.Get(self, N.lake, ref S[951]), ref S[952]) + 0.4d)))) { _ = J.M((J.NN(out Val t83, J.Get(self, N.safe, ref S[953])) ? t83 : (Val)J.Set(self, N.safe, ref S[955], J.M(p_241, N.clone, ref S[954]))), N.copy, ref S[956], p_241);
}
if ((((!J.T(busy_245) && J.T(J.M(self, N.inLake, ref S[957], J.X(p_241, ref S[958]), J.Z(p_241, ref S[959])))) && !J.T(J.Get(pl_236, N.standingOn, ref S[960]))) && (J.Yn(p_241, ref S[964]) < (J.Yn(J.Get(self, N.lake, ref S[965]), ref S[966]) + 0.2d)))) { _ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_fx.burst_22(J.M(v3_21, N.set, ref S[967], J.X(p_241, ref S[968]), J.Y(J.Get(self, N.lake, ref S[969]), ref S[970]), J.Z(p_241, ref S[971])), J.O(L13, 30d, 13626111d, 5d, 0.8d, 0.5d, 3d));
_ = J.M(self, N.chill, ref S[972], "The water is ice-cold. Freeze a way across with Tide.", J.Get(self, N.safe, ref S[973]));
}
_ = J.Set(J.Get(J.Get(self, N.bar, ref S[976]), N.style, ref S[977]), N.display, ref S[978], ((awake_238 && !deep_246) ? "none" : "flex"));
_ = J.Set(J.Get(J.Get(self, N.fill, ref S[982]), N.style, ref S[983]), N.width, ref S[984], string.Concat(J.S((Lib.Max(0d, J.Gn(self, N.warmth, ref S[981])) * 100d)), "%"));
_ = J.Set(J.Get(J.Get(self, N.fill, ref S[989]), N.style, ref S[990]), N.background, ref S[991], ((J.Gn(self, N.warmth, ref S[988]) < 0.3d) ? "#9fd6f2" : "#e8a03c"));
double cold_247 = Lib.Max(0d, (1d - (J.Gn(self, N.warmth, ref S[992]) / 0.6d)));
_ = J.Set(J.Get(J.Get(self, N.frost, ref S[996]), N.style, ref S[997]), N.opacity, ref S[998], J.M((Val)(((cold_247 * cold_247) * 0.9d)), N.toFixed, ref S[995], 3d));
return default(Val);
}
public static Val Rime_35_chill(Val self, Val msg_254, Val to_255) { Val G_256 = J.Get(self, N.G, ref S[999]);
Val pl_257 = J.Get(G_256, N.player, ref S[1000]);
_ = J.Set(self, N.warmth, ref S[1001], 0.6d);
if ((J.Gn(pl_257, N.iframes, ref S[1003]) > 0d)) { return default(Val);
}
_ = J.M(pl_257, N.hurt, ref S[1004], J.M(J.M(J.Get(pl_257, N.pos, ref S[1005]), N.clone, ref S[1006]), N.add, ref S[1007], J.M(v3_21, N.set, ref S[1008], 0d, 0d, (-1d))), G_256);
if ((J.Gn(pl_257, N.hp, ref S[1010]) > 0d)) { Val dest_258 = (J.T(out Val t88, (J.T(out Val t89, to_255) ? t89 : J.Get(self, N.warmSpot, ref S[1011]))) ? t88 : J.M(J.M(J.M(J.Get(self, N.spring, ref S[1012]), N.clone, ref S[1013]), N.setY, ref S[1014], (J.Yn(J.Get(self, N.spring, ref S[1015]), ref S[1016]) + 0.5d)), N.add, ref S[1017], J.M(v3_21, N.set, ref S[1018], 3d, 0d, 0d)));
_ = J.M(pl_257, N.teleport, ref S[1019], J.M(dest_258, N.clone, ref S[1020]));
_ = J.M(J.Get(pl_257, N.vel, ref S[1021]), N.set, ref S[1022], 0d, 0d, 0d);
_ = J.Set(pl_257, N.iframes, ref S[1023], 1.4d);
_ = J.M(J.Get(G_256, N.ui, ref S[1024]), N.flash, ref S[1025], 0.5d, "#dff2ff");
_ = J.M(G_256, N.snapCamera, ref S[1026]);
_ = J.M(J.Get(G_256, N.ui, ref S[1027]), N.hint, ref S[1028], msg_254, 6d);
}
return default(Val);
}
public static Val rngf_33(double seed_38) { double a_39 = default(double);
a_39 = (double)((uint)J.I(seed_38) >> (J.I(0d) & 31));
return J.F0((_40) => { _ = (a_39 = (double)(J.I((a_39 + 1831565813d)) | J.I(0d)));
double t_40 = Lib.Imul((double)(J.I(a_39) ^ J.I((double)((uint)J.I(a_39) >> (J.I(15d) & 31)))), (double)(J.I(1d) | J.I(a_39)));
_ = (t_40 = (double)(J.I((t_40 + Lib.Imul((double)(J.I(t_40) ^ J.I((double)((uint)J.I(t_40) >> (J.I(7d) & 31)))), (double)(J.I(61d) | J.I(t_40))))) ^ J.I(t_40)));
return (Val)(((double)((uint)J.I((double)(J.I(t_40) ^ J.I((double)((uint)J.I(t_40) >> (J.I(14d) & 31))))) >> (J.I(0d) & 31)) / 4294967296d));
});
}
public static Val aurora_34() { Val g_41 = (Val)new Three.Group();
Val mats_42 = J.A();
{ double k_43 = 0d;
for (; (k_43 < 3d); k_43++) { { Val geo_44 = (Val)new Three.PlaneGeometry(520d, 70d, 90d, 1d);
Val m_45 = (Val)new Three.ShaderMaterial(J.O(L18, true, false, Three.AdditiveBlending, Three.DoubleSide, false, J.O(L19, J.O(L20, 0d), J.O(L20, 0d), J.O(L20, (k_43 * 1.7d))), "uniform float uT; uniform float uSeed; varying vec2 vUv; void main(){ vUv = uv; vec3 p = position; p.z += sin(p.x * 0.012 + uT * 0.15 + uSeed) * 40.0 + sin(p.x * 0.031 - uT * 0.22 + uSeed * 2.0) * 14.0; p.y += sin(p.x * 0.02 + uT * 0.3 + uSeed) * 6.0; gl_Position = projectionMatrix * modelViewMatrix * vec4(p, 1.0); }", "uniform float uT; uniform float uK; uniform float uSeed; varying vec2 vUv; void main(){ float edge = smoothstep(0.0, 0.18, vUv.x) * smoothstep(1.0, 0.82, vUv.x); float band = smoothstep(0.0, 0.25, vUv.y) * pow(1.0 - vUv.y, 1.6); float flick = 0.65 + 0.35 * sin(vUv.x * 60.0 + uT * 1.3 + uSeed * 5.0) * sin(vUv.x * 23.0 - uT * 0.7); vec3 asleep = vec3(0.35, 0.5, 0.48); vec3 awake = mix(vec3(0.2, 1.0, 0.55), vec3(0.65, 0.35, 1.0), vUv.y); vec3 c = mix(asleep, awake, uK); gl_FragColor = vec4(c * edge * band * flick * (0.32 + 0.45 * uK), 1.0); }"));
Val mesh_46 = (Val)new Three.Mesh(geo_44, m_45);
_ = J.M(J.Get(mesh_46, N.position, ref S[1029]), N.set, ref S[1030], ((k_43 - 1d) * 120d), (150d + (k_43 * 22d)), ((-170d) + (k_43 * 90d)));
_ = J.Set(J.Get(mesh_46, N.rotation, ref S[1032]), N.y, ref S[1033], ((k_43 - 1d) * 0.5d));
_ = J.M(g_41, N.add, ref S[1034], mesh_46);
_ = J.M(mats_42, N.push, ref S[1035], m_45);
} } }
_ = J.Set(J.Get(g_41, N.userData, ref S[1037]), N.mats, ref S[1038], mats_42);
return g_41;
}
}
}

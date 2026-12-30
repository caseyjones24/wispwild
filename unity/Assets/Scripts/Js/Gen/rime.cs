// Written by unity/tools/translate from src/rime.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_rime {
static readonly Site[] S = new Site[1042];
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
static Arr kept208;
static Arr kept209;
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
{ Val c_58 = M_world.P_147((Val)("rime"), J.Xn(M_world.RLAKE_74, ref S[26]), J.Zn(M_world.RLAKE_74, ref S[27]), 0d);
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
{ Val c_63 = M_world.P_147((Val)("rime"), J.Xn(w_60, ref S[50]), J.Zn(w_60, ref S[51]), 0d);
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
_ = J.M(M_world.colliders_154, N.push, ref S[87], J.O(L6, J.X(c_63, ref S[88]), J.Z(c_63, ref S[89]), r_61, top_65, true));
_ = J.M(J.Get(self, N.walls, ref S[90]), N.push, ref S[91], J.O(L7, J.X(c_63, ref S[92]), J.Z(c_63, ref S[93]), r_61, base_64, top_65, ((J.N(r_61) > 5d) ? 0.25d : 0.8d)));
} } }
{ Val sp_74 = J.At(J.Get(self, N.walls, ref S[94]), 1d);
_ = J.SetK(J.Get(Q_47, N.blossoms, ref S[99]), "rime-spire", J.New((Val)M_quests.Blossom_17, "rime-spire", "rime", (Val)new Three.Vector3(J.X(sp_74, ref S[96]), J.Add(J.Get(sp_74, N.top, ref S[97]), (Val)(1.3d)), J.Z(sp_74, ref S[98])), s_46));
_ = J.M(J.Get(Q_47, N.summits, ref S[100]), N.push, ref S[101], J.New((Val)M_quests.Summit_26, "rime-spire", (Val)new Three.Vector3(J.X(sp_74, ref S[102]), J.Get(sp_74, N.top, ref S[103]), J.Z(sp_74, ref S[104])), 2.6d));
_ = J.Set(Q_47, N.all, ref S[106], Lib.Object_values(J.Get(Q_47, N.blossoms, ref S[105])));
}
_ = J.Set(self, N.stones, ref S[143], J.M(STONES_28, N.map, ref S[107], J.F2((_4, p4_0, i_77) => { Val lx_75 = J.At(p4_0, 0d);
Val lz_76 = J.At(p4_0, 1d);
Val p_78 = M_world.P_147((Val)("rime"), J.N(lx_75), J.N(lz_76), 0d);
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
_ = J.M(M_world.colliders_154, N.push, ref S[137], J.O(L8, J.X(p_78, ref S[138]), J.Z(p_78, ref S[139]), 2.2d, (J.Yn(p_78, ref S[140]) + 3.3d)));
return J.O(L9, J.X(p_78, ref S[141]), J.Z(p_78, ref S[142]), 3.2d);
})));
{ Val a_81 = M_world.P_147((Val)("rime"), (-20d), (-12d), 0d);
Val b_82 = M_world.P_147((Val)("rime"), 20d, (-46d), 0d);
_ = J.Set(self, N.field, ref S[148], J.O(L10, J.X(a_81, ref S[144]), J.X(b_82, ref S[145]), J.Z(b_82, ref S[146]), J.Z(a_81, ref S[147])));
}
Val mk_56(Val lx_83, Val lz_84, double sc_85, Val id_86) { Val p_87 = M_world.P_147((Val)("rime"), J.N(lx_83), J.N(lz_84), 0d);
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
_ = J.M(M_world.colliders_154, N.push, ref S[186], J.O(L8, J.X(J.Get(b_96, N.pos, ref S[187]), ref S[188]), J.Z(J.Get(b_96, N.pos, ref S[189]), ref S[190]), 1.5d, (J.Yn(J.Get(b_96, N.pos, ref S[191]), ref S[192]) + 3.4d)));
}
_ = J.Set(b_96, N.watch, ref S[193], true);
return b_96;
})));
_ = J.MN(J.Get(G_45, N.allLamps, ref S[197]), N.push, ref S[198], J.A0().AddAll(J.Get(self, N.bowls, ref S[195])).AddAll(J.Get(self, N.fires, ref S[196])));
{ Val p_98 = M_world.P_147((Val)("rime"), J.N(J.At(SPRING_31, 0d)), J.N(J.At(SPRING_31, 1d)), 0d);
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
_ = J.Set(self, N.heart, ref S[229], J.New((Val)M_entities.Heart_88, M_world.P_147((Val)("rime"), 0d, 0d, 0d), s_46, 1d));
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
Val p_140 = M_world.P_147((Val)("rime"), lx_138, lz_139, 0d);
Val kind_141 = J.C(RR_102);
if (((J.N(kind_141) < 0.6d) && (nt_115 < N_107))) { double k_142 = (0.8d + (J.N(J.C(RR_102)) * 0.7d));
_ = J.M(q_112, N.setFromAxisAngle, ref S[269], up_114, (J.N(J.C(RR_102)) * 6d));
_ = J.M(m4_111, N.compose, ref S[270], J.M(v3_21, N.set, ref S[271], J.X(p_140, ref S[272]), (J.Yn(p_140, ref S[273]) - 0.1d), J.Z(p_140, ref S[274])), q_112, J.M(sc_113, N.set, ref S[275], k_142, (k_142 * (0.9d + (J.N(J.C(RR_102)) * 0.4d))), k_142));
_ = J.M(pines_108, N.push, ref S[276], J.M(J.M(m4_111, N.clone, ref S[277]), N.scale, ref S[278], J.M(sc_113, N.setScalar, ref S[279], 6.2d)));
nt_115++;
_ = J.M(M_world.colliders_154, N.push, ref S[280], J.O(L8, J.X(p_140, ref S[281]), J.Z(p_140, ref S[282]), (0.5d * k_142), (J.Yn(p_140, ref S[283]) + (5d * k_142))));
} else if (((J.N(kind_141) < 0.8d) && (nr_116 < 60d))) { _ = J.M(q_112, N.setFromEuler, ref S[284], (Val)new Three.Euler(J.C(RR_102), (J.N(J.C(RR_102)) * 6d), J.C(RR_102)));
_ = J.M(m4_111, N.compose, ref S[285], J.M(v3_21, N.set, ref S[286], J.X(p_140, ref S[287]), (J.Yn(p_140, ref S[288]) + 0.1d), J.Z(p_140, ref S[289])), q_112, J.M(sc_113, N.set, ref S[290], (0.7d + (J.N(J.C(RR_102)) * 1.2d)), (0.5d + (J.N(J.C(RR_102)) * 0.8d)), (0.7d + (J.N(J.C(RR_102)) * 1.1d))));
_ = J.M(rocks_109, N.setMatrixAt, ref S[291], nr_116++, m4_111);
} else if ((nc_117 < 90d)) { { double j_143 = 0d;
for (; ((j_143 < 3d) && (nc_117 < 90d)); j_143++) { { double x_144 = (J.Xn(p_140, ref S[292]) + ((J.N(J.C(RR_102)) - 0.5d) * 2.4d));
double z_145 = (J.Zn(p_140, ref S[293]) + ((J.N(J.C(RR_102)) - 0.5d) * 2.4d));
double y_146 = M_world.groundAt_144(x_144, z_145, (J.Yn(p_140, ref S[294]) + 3d));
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
{ Arr t27 = (kept208 ??= J.It(J.A(J.A(0d, (-13d), 1.2d), J.A((-1d), (-20d), 1.2d), J.A(1d, (-27d), 1.2d), J.A(0d, (-33d), 1.2d), J.A((-12d), 8d, 1.2d), J.A((-20d), 12d, 1.2d), J.A(16d, (-6d), 1.2d), J.A(18d, 12d, 1.2d), J.A(8d, 26d, 1.2d), J.A((-8d), 30d, 1.2d)))); for (int it27 = 0; it27 < t27.n; it27++) { Val lx_149 = J.At(t27.a[it27], 0d);
Val lz_150 = J.At(t27.a[it27], 1d);
Val up_151 = J.At(t27.a[it27], 2d);
{ _ = J.M(J.Get(G_45, N.motes, ref S[309]), N.add, ref S[310], M_world.P_147((Val)("rime"), J.N(lx_149), J.N(lz_150), J.N(up_151)));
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
_ = J.M(J.Get(self, N.heart, ref S[360]), N.setProgress, ref S[361], J.Len(J.M(J.Get(R_160, N.fires, ref S[362]), N.filter, ref S[363], Lib.g_Boolean)));
return default(Val);
}
public static Val Rime_35_interact(Val self, Val pl_163) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[364]), N.level, ref S[365]), (Val)("rime"))) { return Val.Null;
}
{ Arr t32 = J.It(J.Get(self, N.fires, ref S[366])); for (int it32 = 0; it32 < t32.n; it32++) { Val f_164 = t32.a[it32];
{ if (((!J.T(J.Get(f_164, N.lit, ref S[367])) && (Lib.Hypot((J.Xn(J.Get(f_164, N.pos, ref S[374]), ref S[375]) - J.Xn(pl_163, ref S[376])), (J.Zn(J.Get(f_164, N.pos, ref S[377]), ref S[378]) - J.Zn(pl_163, ref S[379]))) < 4d)) && (Math.Abs((J.Yn(J.Get(f_164, N.pos, ref S[383]), ref S[384]) - J.Yn(pl_163, ref S[385]))) < 3d))) { return J.O(L12, "<span class=\"btn x\">X</span> Kindle the watchfire", J.F0((_19) => J.M(self, N.kindle, ref S[386], f_164, false)));
}
} } }
return Val.Null;
}
public static Val Rime_35_kindle(Val self, Val f_165, Val quiet_166) { Val G_167 = J.Get(self, N.G, ref S[387]);
_ = J.M(f_165, N.light, ref S[388], G_167, true);
if (J.T(quiet_166)) { _ = J.Set(f_165, N.grow, ref S[389], 1d);
} else { _ = J.Set(f_165, N.grow, ref S[390], 0d);
}
_ = J.SetK(J.Get(J.Get(J.Get(G_167, N.state, ref S[395]), N.rime, ref S[396]), N.fires, ref S[397]), J.Get(f_165, N.id, ref S[394]), 1d);
double n_168 = J.Len(J.M(J.Get(J.Get(J.Get(G_167, N.state, ref S[398]), N.rime, ref S[399]), N.fires, ref S[400]), N.filter, ref S[401], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[402]), N.setProgress, ref S[403], n_168);
if (J.T(quiet_166)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_input.rumble_8(0.7d, 0.6d, 400d);
_ = M_fx.burst_22(J.Get(f_165, N.top, ref S[404]), J.O(L13, 70d, 16756832d, 9d, 1.4d, 0.6d, 4d));
_ = J.Set(self, N.warmth, ref S[405], 1d);
if ((n_168 < 3d)) { _ = J.M(J.Get(G_167, N.ui, ref S[406]), N.banner, ref S[407], "a watchfire burns", string.Concat(J.S(n_168), " of 3"), "Its warmth reaches a long way");
_ = J.M(J.Get(G_167, N.ui, ref S[408]), N.objective, ref S[409], string.Concat("Light the three watchfires of Rimehollow &nbsp; ", J.S(n_168), " / 3"), 9d);
} else { _ = J.M(J.Get(G_167, N.ui, ref S[410]), N.banner, ref S[411], "all three burn", "The Rime Heart stirs", "Go to the heart in the middle of the isle");
_ = J.M(J.Get(G_167, N.ui, ref S[412]), N.objective, ref S[413], "Wake the Rime Heart", 14d);
}
_ = J.M(G_167, N.save, ref S[414]);
return default(Val);
}
public static Val Rime_35_inLake(Val self, Val x_169, Val z_170) { double d_171 = Lib.Hypot((J.N(x_169) - J.Xn(J.Get(self, N.lake, ref S[415]), ref S[416])), (J.N(z_170) - J.Zn(J.Get(self, N.lake, ref S[417]), ref S[418])));
return (Val)(((d_171 < J.Gn(J.Get(self, N.lake, ref S[421]), N.r, ref S[422])) && (d_171 > J.N(J.Get(J.Get(self, N.lake, ref S[425]), N.isle, ref S[426])))));
}
public static Val Rime_35_addIce(Val self, Val p_172) { _ = J.Set(self, N.made, ref S[428], ((J.T(out double t35, J.Gn(self, N.made, ref S[427])) ? t35 : 0d) + 1d));
_ = J.M(J.Get(self, N.ice, ref S[429]), N.push, ref S[430], p_172);
_ = J.M(J.Get(J.Get(self, N.G, ref S[431]), N.platforms, ref S[432]), N.push, ref S[433], p_172);
_ = J.M(J.Get(J.Get(self, N.G, ref S[434]), N.scene, ref S[435]), N.add, ref S[436], J.Get(p_172, N.mesh, ref S[437]));
if ((J.Len(J.Get(self, N.ice, ref S[439])) > MAX_ICE_27)) { _ = J.M(self, N.melt, ref S[440], J.At(J.Get(self, N.ice, ref S[441]), 0d));
}
return default(Val);
}
public static Val Rime_35_melt(Val self, Val p_173) { double i_174 = J.N(J.M(J.Get(self, N.ice, ref S[442]), N.indexOf, ref S[443], p_173));
if ((i_174 < 0d)) { return default(Val);
}
_ = J.M(J.Get(self, N.ice, ref S[444]), N.splice, ref S[445], i_174, 1d);
double j_175 = J.N(J.M(J.Get(J.Get(self, N.G, ref S[446]), N.platforms, ref S[447]), N.indexOf, ref S[448], p_173));
if ((j_175 >= 0d)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[449]), N.platforms, ref S[450]), N.splice, ref S[451], j_175, 1d);
}
_ = J.M(J.Get(J.Get(self, N.G, ref S[452]), N.scene, ref S[453]), N.remove, ref S[454], J.Get(p_173, N.mesh, ref S[455]));
_ = M_fx.burst_22(J.M(v3_21, N.set, ref S[456], J.X(p_173, ref S[457]), J.Get(p_173, N.top, ref S[458]), J.Z(p_173, ref S[459])), J.O(L14, 16d, 14677247d, 3d, 0.6d, 0.4d));
return default(Val);
}
public static Val Rime_35_waterAt(Val self, Val pos_176, Val r_177) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[460]), N.level, ref S[461]), (Val)("rime"))) { return (Val)(false);
}
bool hit_178 = false;
Val G_179 = J.Get(self, N.G, ref S[462]);
Val pl_180 = J.Get(J.Get(G_179, N.player, ref S[463]), N.pos, ref S[464]);
{ Arr t36 = J.It(J.Get(self, N.bowls, ref S[465])); for (int it36 = 0; it36 < t36.n; it36++) { Val b_181 = t36.a[it36];
{ if ((J.T(J.Get(b_181, N.lit, ref S[466])) && (J.N(J.M(J.Get(b_181, N.top, ref S[469]), N.distanceTo, ref S[470], pos_176)) < J.N(J.Add(r_177, (Val)(0.8d)))))) { _ = J.M(b_181, N.snuff, ref S[471]);
_ = J.Set(b_181, N.life, ref S[472], 0d);
_ = (hit_178 = true);
_ = J.M(G_179, N.hintOnce, ref S[473], "rime-douse", "Water puts the fire bowls out. Mind where you throw it.", 7d);
}
} } }
{ Arr t37 = J.It(J.Get(self, N.walls, ref S[474])); for (int it37 = 0; it37 < t37.n; it37++) { Val w_182 = t37.a[it37];
{ double y_186 = default(double);
double cx_188 = default(double);
double cz_189 = default(double);
double dx_183 = (J.Xn(pos_176, ref S[475]) - J.Xn(w_182, ref S[476]));
double dz_184 = (J.Zn(pos_176, ref S[477]) - J.Zn(w_182, ref S[478]));
double d_185 = Lib.Hypot(dx_183, dz_184);
if ((((d_185 > (J.Gn(w_182, N.r, ref S[480]) + 1.8d)) || (J.Yn(pos_176, ref S[483]) < J.N(J.Add(J.Get(w_182, N.@base, ref S[484]), (Val)(0.6d))))) || (J.Yn(pos_176, ref S[487]) > (J.N(J.Get(w_182, N.top, ref S[488])) - 0.3d)))) { continue;
}
y_186 = Lib.Min(J.Yn(pos_176, ref S[489]), (J.N(J.Get(w_182, N.top, ref S[490])) - 0.4d));
if ((Lib.Hypot((J.Xn(pl_180, ref S[496]) - J.Xn(w_182, ref S[497])), (J.Zn(pl_180, ref S[498]) - J.Zn(w_182, ref S[499]))) < (J.Gn(w_182, N.r, ref S[500]) + 6d))) { _ = (y_186 = Lib.Min(y_186, (J.Yn(pl_180, ref S[501]) + 2.5d)));
}
_ = (y_186 = Lib.Max(y_186, J.N(J.Add(J.Get(w_182, N.@base, ref S[502]), (Val)(1d)))));
double a_187 = Lib.Atan2(dz_184, dx_183);
cx_188 = (J.Xn(w_182, ref S[503]) + (Lib.Cos(a_187) * (J.Gn(w_182, N.r, ref S[504]) + 0.95d)));
cz_189 = (J.Zn(w_182, ref S[505]) + (Lib.Sin(a_187) * (J.Gn(w_182, N.r, ref S[506]) + 0.95d)));
Val old_190 = J.M(J.Get(self, N.ice, ref S[507]), N.find, ref S[508], J.F1((_25, p_193) => (Val)(((Lib.Hypot((J.Xn(p_193, ref S[511]) - cx_188), (J.Zn(p_193, ref S[512]) - cz_189)) < 2.2d) && (Math.Abs((J.N(J.Get(p_193, N.top, ref S[514])) - y_186)) < 1.4d)))));
if (J.T(old_190)) { _ = J.Set(old_190, N.life, ref S[515], LEDGE_SECS_25);
return (Val)(true);
}
Val mesh_191 = (Val)new Three.Group();
_ = J.M(J.Get(mesh_191, N.position, ref S[516]), N.set, ref S[517], cx_188, y_186, cz_189);
_ = J.Set(J.Get(mesh_191, N.rotation, ref S[519]), N.y, ref S[520], (-a_187));
Val slab_192 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.4d, 1.1d, 0.45d, 7d), J.Get(self, N.iceMat, ref S[521]));
_ = J.Set(J.Get(slab_192, N.position, ref S[523]), N.y, ref S[524], (-0.22d));
_ = J.Set(slab_192, N.castShadow, ref S[525], true);
_ = J.M(mesh_191, N.add, ref S[526], slab_192);
{ double k_194 = 0d;
for (; (k_194 < 4d); k_194++) { { Val ic_195 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.16d, (0.9d + ((k_194 % 2d) * 0.5d)), 5d), J.Get(self, N.iceMat, ref S[527]));
_ = J.Set(J.Get(ic_195, N.rotation, ref S[529]), N.x, ref S[530], Math.PI);
_ = J.M(J.Get(ic_195, N.position, ref S[531]), N.set, ref S[532], ((k_194 - 1.5d) * 0.55d), (-0.85d), (0.3d * (k_194 % 2d)));
_ = J.M(mesh_191, N.add, ref S[533], ic_195);
} } }
_ = J.Set(J.Get(mesh_191, N.userData, ref S[535]), N.level, ref S[536], "rime");
_ = J.M(self, N.addIce, ref S[537], J.O(L15, cx_188, cz_189, 1.35d, y_186, (y_186 - 0.5d), true, mesh_191, LEDGE_SECS_25, true));
_ = M_audio.sfx_20((Val)("ice"), 1d);
_ = M_fx.burst_22(J.M(v3_21, N.set, ref S[538], cx_188, y_186, cz_189), J.O(L14, 24d, 14677759d, 4d, 0.7d, 0.45d));
_ = J.M(G_179, N.hintOnce, ref S[539], "rime-ledge", "Water freezes on the frost wall. Throw it a little above you and climb.", 9d);
return (Val)(true);
} } }
if ((J.T(J.M(self, N.inLake, ref S[540], J.X(pos_176, ref S[541]), J.Z(pos_176, ref S[542]))) && (Math.Abs((J.Yn(pos_176, ref S[546]) - J.Yn(J.Get(self, N.lake, ref S[547]), ref S[548]))) < 3d))) { Val old_196 = J.M(J.Get(self, N.ice, ref S[549]), N.find, ref S[550], J.F1((_26, p_198) => (Val)((!J.T(J.Get(p_198, N.ledge, ref S[551])) && (Lib.Hypot((J.Xn(p_198, ref S[556]) - J.Xn(pos_176, ref S[557])), (J.Zn(p_198, ref S[558]) - J.Zn(pos_176, ref S[559]))) < 2.8d)))));
if (J.T(old_196)) { _ = J.Set(old_196, N.life, ref S[560], FLOE_SECS_26);
return (Val)(true);
}
Val mesh_197 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.95d, 1.6d, 0.5d, 8d), J.Get(self, N.iceMat, ref S[561]));
_ = J.M(J.Get(mesh_197, N.position, ref S[562]), N.set, ref S[563], J.X(pos_176, ref S[564]), (J.Yn(J.Get(self, N.lake, ref S[565]), ref S[566]) + 0.05d), J.Z(pos_176, ref S[567]));
_ = J.Set(J.Get(mesh_197, N.rotation, ref S[569]), N.y, ref S[570], (Lib.Random() * 3d));
_ = J.Set(mesh_197, N.receiveShadow, ref S[571], true);
_ = J.Set(J.Get(mesh_197, N.userData, ref S[573]), N.level, ref S[574], "rime");
_ = J.M(self, N.addIce, ref S[575], J.O(L16, J.X(pos_176, ref S[576]), J.Z(pos_176, ref S[577]), 1.95d, (J.Yn(J.Get(self, N.lake, ref S[578]), ref S[579]) + 0.3d), (J.Yn(J.Get(self, N.lake, ref S[580]), ref S[581]) - 0.6d), true, mesh_197, FLOE_SECS_26, true));
_ = M_audio.sfx_20((Val)("ice"), 1d);
_ = M_fx.burst_22(J.M(v3_21, N.set, ref S[582], J.X(pos_176, ref S[583]), (J.Yn(J.Get(self, N.lake, ref S[584]), ref S[585]) + 0.3d), J.Z(pos_176, ref S[586])), J.O(L17, 24d, 14677759d, 4d, 0.7d, 0.45d, true));
_ = J.M(G_179, N.hintOnce, ref S[587], "rime-floe", "The lake freezes where the water lands. A floe holds for a while.", 9d);
return (Val)(true);
}
return (Val)(hit_178);
}
public static Val Rime_35_fireAt(Val self, Val pos_199, Val r_200) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[588]), N.level, ref S[589]), (Val)("rime"))) { return (Val)(false);
}
bool hit_201 = false;
{ Arr t46 = J.It(J.Get(self, N.bowls, ref S[590])); for (int it46 = 0; it46 < t46.n; it46++) { Val b_202 = t46.a[it46];
{ if ((!J.T(J.Get(b_202, N.lit, ref S[591])) && (J.N(J.M(J.Get(b_202, N.top, ref S[594]), N.distanceTo, ref S[595], pos_199)) < J.N(J.Add(r_200, (Val)(1.4d)))))) { _ = J.M(b_202, N.light, ref S[596], J.Get(self, N.G, ref S[597]), true);
_ = J.Set(b_202, N.grow, ref S[598], 0d);
_ = J.Set(b_202, N.life, ref S[599], BOWL_SECS_24);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.Get(b_202, N.top, ref S[600]), J.O(L13, 40d, 16756832d, 7d, 1d, 0.5d, 3d));
_ = (hit_201 = true);
_ = J.M(J.Get(self, N.G, ref S[601]), N.hintOnce, ref S[602], "rime-bowl", "A fire bowl. Stand close to warm up. It burns out after a while; light it again.", 9d);
} else if ((J.T(J.Get(b_202, N.lit, ref S[603])) && (J.N(J.M(J.Get(b_202, N.top, ref S[606]), N.distanceTo, ref S[607], pos_199)) < J.N(J.Add(r_200, (Val)(1.4d)))))) { _ = J.Set(b_202, N.life, ref S[608], BOWL_SECS_24);
_ = (hit_201 = true);
}

} } }
{ Arr t47 = J.It(J.Get(self, N.fires, ref S[609])); for (int it47 = 0; it47 < t47.n; it47++) { Val f_203 = t47.a[it47];
{ if ((!J.T(J.Get(f_203, N.lit, ref S[610])) && (J.N(J.M(J.Get(f_203, N.top, ref S[613]), N.distanceTo, ref S[614], pos_199)) < J.N(J.Add(r_200, (Val)(1.6d)))))) { _ = (hit_201 = true);
_ = J.M(J.Get(self, N.G, ref S[615]), N.hintOnce, ref S[616], "rime-watch", "The watchfire's wood is frozen through. Kindle it by hand: walk up to it.", 8d);
}
} } }
{ Arr t48 = J.It((Val)J.A0().AddAll(J.Get(self, N.ice, ref S[617]))); for (int it48 = 0; it48 < t48.n; it48++) { Val p_204 = t48.a[it48];
{ if (((Lib.Hypot((J.Xn(p_204, ref S[623]) - J.Xn(pos_199, ref S[624])), (J.Zn(p_204, ref S[625]) - J.Zn(pos_199, ref S[626]))) < J.N(J.Add(r_200, J.Get(p_204, N.r, ref S[627])))) && (Math.Abs((J.N(J.Get(p_204, N.top, ref S[630])) - J.Yn(pos_199, ref S[631]))) < J.N(J.Add(r_200, (Val)(1d)))))) { _ = J.M(self, N.melt, ref S[632], p_204);
_ = (hit_201 = true);
}
} } }
return (Val)(hit_201);
}
public static Val Rime_35_targets(Val self, Val consider_205, Val wantFire_206, Val wantWater_207) { Val G_208 = J.Get(self, N.G, ref S[633]);
if (!J.Eq(J.Get(G_208, N.level, ref S[634]), (Val)("rime"))) { return default(Val);
}
Val pl_209 = J.Get(G_208, N.player, ref S[635]);
if (J.T(wantFire_206)) { { Arr t49 = J.It(J.Get(self, N.bowls, ref S[636])); for (int it49 = 0; it49 < t49.n; it49++) { Val b_210 = t49.a[it49];
{ if (!J.T(J.Get(b_210, N.lit, ref S[637]))) { _ = J.C(consider_205, J.Get(b_210, N.top, ref S[638]), 0.05d);
}
} } }
}
if (!J.T(wantWater_207)) { return default(Val);
}
{ Arr t50 = J.It(J.Get(self, N.walls, ref S[639])); for (int it50 = 0; it50 < t50.n; it50++) { Val w_211 = t50.a[it50];
{ double y_216 = default(double);
double cx_217 = default(double);
double cz_218 = default(double);
double dx_212 = (J.Xn(J.Get(pl_209, N.pos, ref S[640]), ref S[641]) - J.Xn(w_211, ref S[642]));
double dz_213 = (J.Zn(J.Get(pl_209, N.pos, ref S[643]), ref S[644]) - J.Zn(w_211, ref S[645]));
double d_214 = Lib.Hypot(dx_212, dz_213);
if (((d_214 > (J.Gn(w_211, N.r, ref S[647]) + 7d)) || (J.Yn(J.Get(pl_209, N.pos, ref S[651]), ref S[652]) > (J.N(J.Get(w_211, N.top, ref S[653])) - 1.2d)))) { continue;
}
Val a_215 = J.Add((Val)(Lib.Atan2(dz_213, dx_212)), J.Get(w_211, N.step, ref S[654]));
y_216 = Lib.Min((J.Yn(J.Get(pl_209, N.pos, ref S[655]), ref S[656]) + 2.4d), (J.N(J.Get(w_211, N.top, ref S[657])) - 0.4d));
cx_217 = (J.Xn(w_211, ref S[658]) + (Lib.Cos(J.N(a_215)) * (J.Gn(w_211, N.r, ref S[659]) + 0.95d)));
cz_218 = (J.Zn(w_211, ref S[660]) + (Lib.Sin(J.N(a_215)) * (J.Gn(w_211, N.r, ref S[661]) + 0.95d)));
if (J.T(J.M(J.Get(self, N.ice, ref S[662]), N.some, ref S[663], J.F1((_29, p_219) => (Val)(((Lib.Hypot((J.Xn(p_219, ref S[666]) - cx_217), (J.Zn(p_219, ref S[667]) - cz_218)) < 2d) && (Math.Abs((J.N(J.Get(p_219, N.top, ref S[669])) - y_216)) < 1.2d))))))) { continue;
}
_ = J.C(consider_205, (Val)new Three.Vector3((J.Xn(w_211, ref S[670]) + (Lib.Cos(J.N(a_215)) * (J.Gn(w_211, N.r, ref S[671]) + 0.2d))), y_216, (J.Zn(w_211, ref S[672]) + (Lib.Sin(J.N(a_215)) * (J.Gn(w_211, N.r, ref S[673]) + 0.2d)))), 0.4d);
} } }
if ((Lib.Hypot((J.Xn(J.Get(pl_209, N.pos, ref S[684]), ref S[685]) - J.Xn(J.Get(self, N.lake, ref S[686]), ref S[687])), (J.Zn(J.Get(pl_209, N.pos, ref S[688]), ref S[689]) - J.Zn(J.Get(self, N.lake, ref S[690]), ref S[691]))) < (J.Gn(J.Get(self, N.lake, ref S[692]), N.r, ref S[693]) + 6d))) { double fx_220 = Lib.Sin(J.Gn(pl_209, N.yaw, ref S[694]));
double fz_221 = Lib.Cos(J.Gn(pl_209, N.yaw, ref S[695]));
{ Arr t52 = (kept209 ??= J.It(J.A(3.4d, 4.6d, 5.8d))); for (int it52 = 0; it52 < t52.n; it52++) { Val k_222 = t52.a[it52];
{ double x_223 = default(double);
double z_224 = default(double);
x_223 = (J.Xn(J.Get(pl_209, N.pos, ref S[696]), ref S[697]) + (fx_220 * J.N(k_222)));
z_224 = (J.Zn(J.Get(pl_209, N.pos, ref S[698]), ref S[699]) + (fz_221 * J.N(k_222)));
if (!J.T(J.M(self, N.inLake, ref S[700], x_223, z_224))) { continue;
}
if (!J.T(J.M(J.Get(self, N.ice, ref S[701]), N.some, ref S[702], J.F1((_30, p_225) => (J.T(out Val t53, J.Get(p_225, N.floe, ref S[703])) ? (Val)((Lib.Hypot((J.Xn(p_225, ref S[706]) - x_223), (J.Zn(p_225, ref S[707]) - z_224)) < 2.6d)) : t53))))) { _ = J.C(consider_205, (Val)new Three.Vector3(x_223, J.Y(J.Get(self, N.lake, ref S[708]), ref S[709]), z_224), 0.45d);
}
break;
} } }
}
return default(Val);
}
public static Val Rime_35_solidHit(Val self, Val p_226) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[710]), N.level, ref S[711]), (Val)("rime"))) { return (Val)(false);
}
return (J.T(out Val t54, J.M(J.Get(self, N.walls, ref S[712]), N.some, ref S[713], J.F1((_32, w_227) => (Val)((((Lib.Hypot((J.Xn(p_226, ref S[719]) - J.Xn(w_227, ref S[720])), (J.Zn(p_226, ref S[721]) - J.Zn(w_227, ref S[722]))) < (J.Gn(w_227, N.r, ref S[723]) + 0.5d)) && (J.Yn(p_226, ref S[726]) < J.N(J.Get(w_227, N.top, ref S[727])))) && (J.Yn(p_226, ref S[730]) > J.N(J.Get(w_227, N.@base, ref S[731])))))))) ? t54 : (J.T(out Val t56, J.M(self, N.inLake, ref S[732], J.X(p_226, ref S[733]), J.Z(p_226, ref S[734]))) ? (Val)((J.Yn(p_226, ref S[738]) < (J.Yn(J.Get(self, N.lake, ref S[739]), ref S[740]) + 0.25d))) : t56));
}
public static Val Rime_35_heat(Val self, Val p_228) { if (J.T(J.M(J.Get(self, N.bowls, ref S[741]), N.some, ref S[742], J.F1((_34, b_230) => (J.T(out Val t57, (J.T(out Val t58, J.Get(b_230, N.lit, ref S[743])) ? (Val)((Lib.Hypot((J.Xn(J.Get(b_230, N.pos, ref S[750]), ref S[751]) - J.Xn(p_228, ref S[752])), (J.Zn(J.Get(b_230, N.pos, ref S[753]), ref S[754]) - J.Zn(p_228, ref S[755]))) < 6.5d)) : t58)) ? (Val)((Math.Abs((J.Yn(J.Get(b_230, N.pos, ref S[759]), ref S[760]) - J.Yn(p_228, ref S[761]))) < 5d)) : t57))))) { return (Val)(true);
}
if (J.T(J.M(J.Get(self, N.fires, ref S[762]), N.some, ref S[763], J.F1((_35, b_231) => (J.T(out Val t59, (J.T(out Val t60, J.Get(b_231, N.lit, ref S[764])) ? (Val)((Lib.Hypot((J.Xn(J.Get(b_231, N.pos, ref S[771]), ref S[772]) - J.Xn(p_228, ref S[773])), (J.Zn(J.Get(b_231, N.pos, ref S[774]), ref S[775]) - J.Zn(p_228, ref S[776]))) < 11d)) : t60)) ? (Val)((Math.Abs((J.Yn(J.Get(b_231, N.pos, ref S[780]), ref S[781]) - J.Yn(p_228, ref S[782]))) < 8d)) : t59))))) { return (Val)(true);
}
if ((Lib.Hypot((J.Xn(J.Get(self, N.spring, ref S[789]), ref S[790]) - J.Xn(p_228, ref S[791])), (J.Zn(J.Get(self, N.spring, ref S[792]), ref S[793]) - J.Zn(p_228, ref S[794]))) < 6d)) { return (Val)(true);
}
Val v_229 = J.Get(J.Get(self, N.G, ref S[795]), N.voyage, ref S[796]);
return (Val)(!!((J.T((J.NN(out Val t61, v_229) ? J.Get(J.Get(t61, N.ship, ref S[797]), N.visible, ref S[798]) : default(Val))) && J.Eq(J.Get(v_229, N.at, ref S[799]), (Val)("rime"))) && (J.N(J.M(J.M(v_229, N.helmPos, ref S[802]), N.distanceTo, ref S[803], p_228)) < 9d)));
}
public static Val Rime_35_update(Val self, Val dt_232) { Val p_239 = default(Val);
Val G_233 = J.Get(self, N.G, ref S[804]);
Val pl_234 = J.Get(G_233, N.player, ref S[805]);
bool here_235 = J.Eq(J.Get(G_233, N.level, ref S[806]), (Val)("rime"));
_ = J.M(J.Get(self, N.heart, ref S[807]), N.update, ref S[808], dt_232, G_233);
bool awake_236 = !!J.T(J.Get(J.Get(G_233, N.state, ref S[809]), N.heart10, ref S[810]));
{ Arr t62 = J.It(J.Get(J.Get(J.Get(self, N.sky, ref S[811]), N.userData, ref S[812]), N.mats, ref S[813])); for (int it62 = 0; it62 < t62.n; it62++) { Val m_246 = t62.a[it62];
{ _ = J.Set(J.Get(J.Get(m_246, N.uniforms, ref S[817]), N.uT, ref S[818]), N.value, ref S[819], J.Get(G_233, N.time, ref S[816]));
_ = J.Set(J.Tmp(out Val t64, J.Get(J.Get(m_246, N.uniforms, ref S[820]), N.uK, ref S[821])), N.value, ref S[827], J.Add(J.Get(t64, N.value, ref S[822]), (Val)((((awake_236 ? 1d : (0.15d + (0.85d * J.N(J.Get(G_233, N.warm, ref S[823]))))) - J.N(J.Get(J.Get(J.Get(m_246, N.uniforms, ref S[824]), N.uK, ref S[825]), N.value, ref S[826]))) * Lib.Min(1d, J.N(dt_232))))));
} } }
if ((here_235 || ((J.Set(self, N.farT, ref S[829], ((J.T(out double t65, J.Gn(self, N.farT, ref S[828])) ? t65 : 0d) + 1d)) % 8d) == 0d))) { { Arr t66 = J.It(J.Get(self, N.bowls, ref S[830])); for (int it66 = 0; it66 < t66.n; it66++) { Val b_247 = t66.a[it66];
{ _ = J.M(b_247, N.update, ref S[831], dt_232, G_233);
} } }
{ Arr t67 = J.It(J.Get(self, N.fires, ref S[832])); for (int it67 = 0; it67 < t67.n; it67++) { Val b_248 = t67.a[it67];
{ _ = J.M(b_248, N.update, ref S[833], dt_232, G_233);
} } }
}
if (!here_235) { _ = J.Set(J.Get(J.Get(self, N.bar, ref S[836]), N.style, ref S[837]), N.display, ref S[838], "none");
_ = J.Set(J.Get(J.Get(self, N.frost, ref S[841]), N.style, ref S[842]), N.opacity, ref S[843], 0d);
_ = J.Set(self, N.gusting, ref S[844], false);
return default(Val);
}
{ Arr t70 = J.It(J.Get(self, N.bowls, ref S[845])); for (int it70 = 0; it70 < t70.n; it70++) { Val b_249 = t70.a[it70];
{ if ((J.T(J.Get(b_249, N.lit, ref S[846])) && (J.Set(b_249, N.life, ref S[850], (J.Gn(b_249, N.life, ref S[849]) - J.N(dt_232))) <= 0d))) { _ = J.M(b_249, N.snuff, ref S[851]);
}
} } }
{ Arr t71 = J.It((Val)J.A0().AddAll(J.Get(self, N.ice, ref S[852]))); for (int it71 = 0; it71 < t71.n; it71++) { Val p_250 = t71.a[it71];
{ _ = J.Set(p_250, N.life, ref S[854], (J.Gn(p_250, N.life, ref S[853]) - J.N(dt_232)));
_ = J.Set(J.Get(p_250, N.mesh, ref S[860]), N.visible, ref S[861], ((J.Gn(p_250, N.life, ref S[857]) > 4d) || (Lib.Sin((J.N(J.Get(G_233, N.time, ref S[859])) * 16d)) > (-0.3d))));
if ((J.Gn(p_250, N.life, ref S[863]) <= 0d)) { _ = J.M(self, N.melt, ref S[864], p_250);
}
} } }
{ Arr t74 = J.It(J.Get(self, N.fires, ref S[865])); for (int it74 = 0; it74 < t74.n; it74++) { Val f_251 = t74.a[it74];
{ _ = J.Set(J.Get(f_251, N.beacon, ref S[868]), N.visible, ref S[869], !J.T(J.Get(f_251, N.lit, ref S[867])));
} } }
double t_237 = (J.N(J.Get(G_233, N.time, ref S[870])) % J.Gn(GUST_32, N.period, ref S[871]));
Val F_238 = J.Get(self, N.field, ref S[872]);
p_239 = J.Get(pl_234, N.pos, ref S[873]);
bool inField_240 = (((((J.Xn(p_239, ref S[876]) > J.Gn(F_238, N.x0, ref S[877])) && (J.Xn(p_239, ref S[880]) < J.Gn(F_238, N.x1, ref S[881]))) && (J.Zn(p_239, ref S[884]) > J.Gn(F_238, N.z0, ref S[885]))) && (J.Zn(p_239, ref S[888]) < J.Gn(F_238, N.z1, ref S[889]))) && !awake_236);
Val wasGust_241 = J.Get(self, N.gusting, ref S[890]);
_ = J.Set(self, N.gusting, ref S[893], (inField_240 && (t_237 < J.N(J.Get(GUST_32, N.on, ref S[892])))));
if ((J.T(J.Get(self, N.gusting, ref S[894])) && !J.T(wasGust_241))) { _ = M_audio.sfx_20((Val)("glide"), 1d);
_ = J.M(G_233, N.hintOnce, ref S[895], "rime-blizzard", "The blizzard comes in gusts. Shelter behind the stones until it passes.", 9d);
}
Val sheltered_242 = J.M(J.Get(self, N.stones, ref S[896]), N.some, ref S[897], J.F1((_37, s_252) => (Val)((((Math.Abs((J.Xn(s_252, ref S[901]) - J.Xn(p_239, ref S[902]))) < J.N(J.Get(s_252, N.w, ref S[903]))) && ((J.Zn(p_239, ref S[906]) - J.Zn(s_252, ref S[907])) > 0.5d)) && ((J.Zn(p_239, ref S[910]) - J.Zn(s_252, ref S[911])) < 5.5d)))));
if (((J.T(J.Get(self, N.gusting, ref S[912])) && !J.T(sheltered_242)) && !J.T(J.Get(pl_234, N.frozen, ref S[913])))) { _ = J.Set(p_239, N.z, ref S[917], (J.Zn(p_239, ref S[914]) + ((J.N(J.Get(GUST_32, N.push, ref S[915])) * J.N(dt_232)) * (J.T(J.Get(pl_234, N.grounded, ref S[916])) ? 1d : 1.4d))));
}
Val busy_243 = (J.T(out Val t78, (J.T(out Val t79, (J.T(out Val t80, J.Get(pl_234, N.frozen, ref S[918])) ? t80 : J.Get(G_233, N.cut, ref S[919]))) ? t79 : (J.NN(out Val t81, J.Get(G_233, N.voyage, ref S[920])) ? J.Get(t81, N.travel, ref S[921]) : default(Val)))) ? t78 : (Val)(!J.Eq(J.Get(G_233, N.mode, ref S[922]), (Val)("play"))));
bool deep_244 = !!J.T((J.NN(out Val t82, J.Get(self, N.deepCold, ref S[923])) ? J.CS(t82, self, p_239) : default(Val)));
if ((awake_236 && !deep_244)) { _ = J.Set(self, N.warmth, ref S[924], 1d);
} else if (!J.T(busy_243)) { if (J.T(J.M(self, N.heat, ref S[925], p_239))) { _ = J.Set(self, N.warmth, ref S[927], Lib.Min(1d, (J.Gn(self, N.warmth, ref S[926]) + (J.N(dt_232) * 0.6d))));
if (J.T(J.Get(pl_234, N.grounded, ref S[928]))) { _ = J.M((J.NN(out Val t83, J.Get(self, N.warmSpot, ref S[929])) ? t83 : (Val)J.Set(self, N.warmSpot, ref S[931], J.M(p_239, N.clone, ref S[930]))), N.copy, ref S[932], p_239);
}
} else { _ = J.Set(self, N.warmth, ref S[938], (J.Gn(self, N.warmth, ref S[933]) - (((J.N(dt_232) / WARM_SECS_22) * ((J.T(J.Get(self, N.gusting, ref S[934])) && !J.T(sheltered_242)) ? GUST_DRAIN_23 : 1d)) * (J.T((J.NN(out Val t84, J.Get(J.Get(self, N.G, ref S[935]), N.charms, ref S[936])) ? J.M(t84, N.on, ref S[937], "rime") : default(Val))) ? 0.5d : 1d))));
}
if ((J.Gn(self, N.warmth, ref S[940]) < 0.35d)) { _ = J.M(G_233, N.hintOnce, ref S[941], "rime-cold", "The cold is getting in. Get to a fire: light a bowl with Ember, or find the hot spring.", 9d);
}
if ((J.Gn(self, N.warmth, ref S[943]) <= 0d)) { _ = J.M(self, N.chill, ref S[944], "The cold drove you back to the last fire.");
}
}

if ((((J.T(J.Get(pl_234, N.grounded, ref S[945])) && !J.T(J.Get(pl_234, N.standingOn, ref S[946]))) && !J.T(J.M(self, N.inLake, ref S[947], J.X(p_239, ref S[948]), J.Z(p_239, ref S[949])))) && (J.Yn(p_239, ref S[953]) > (J.Yn(J.Get(self, N.lake, ref S[954]), ref S[955]) + 0.4d)))) { _ = J.M((J.NN(out Val t85, J.Get(self, N.safe, ref S[956])) ? t85 : (Val)J.Set(self, N.safe, ref S[958], J.M(p_239, N.clone, ref S[957]))), N.copy, ref S[959], p_239);
}
if ((((!J.T(busy_243) && J.T(J.M(self, N.inLake, ref S[960], J.X(p_239, ref S[961]), J.Z(p_239, ref S[962])))) && !J.T(J.Get(pl_234, N.standingOn, ref S[963]))) && (J.Yn(p_239, ref S[967]) < (J.Yn(J.Get(self, N.lake, ref S[968]), ref S[969]) + 0.2d)))) { _ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_fx.burst_22(J.M(v3_21, N.set, ref S[970], J.X(p_239, ref S[971]), J.Y(J.Get(self, N.lake, ref S[972]), ref S[973]), J.Z(p_239, ref S[974])), J.O(L13, 30d, 13626111d, 5d, 0.8d, 0.5d, 3d));
_ = J.M(self, N.chill, ref S[975], "The water is ice-cold. Freeze a way across with Tide.", J.Get(self, N.safe, ref S[976]));
}
_ = J.Set(J.Get(J.Get(self, N.bar, ref S[979]), N.style, ref S[980]), N.display, ref S[981], ((awake_236 && !deep_244) ? "none" : "flex"));
_ = J.Set(J.Get(J.Get(self, N.fill, ref S[985]), N.style, ref S[986]), N.width, ref S[987], string.Concat(J.S((Lib.Max(0d, J.Gn(self, N.warmth, ref S[984])) * 100d)), "%"));
_ = J.Set(J.Get(J.Get(self, N.fill, ref S[992]), N.style, ref S[993]), N.background, ref S[994], ((J.Gn(self, N.warmth, ref S[991]) < 0.3d) ? "#9fd6f2" : "#e8a03c"));
double cold_245 = Lib.Max(0d, (1d - (J.Gn(self, N.warmth, ref S[995]) / 0.6d)));
_ = J.Set(J.Get(J.Get(self, N.frost, ref S[999]), N.style, ref S[1000]), N.opacity, ref S[1001], J.M((Val)(((cold_245 * cold_245) * 0.9d)), N.toFixed, ref S[998], 3d));
return default(Val);
}
public static Val Rime_35_chill(Val self, Val msg_253, Val to_254) { Val G_255 = J.Get(self, N.G, ref S[1002]);
Val pl_256 = J.Get(G_255, N.player, ref S[1003]);
_ = J.Set(self, N.warmth, ref S[1004], 0.6d);
if ((J.Gn(pl_256, N.iframes, ref S[1006]) > 0d)) { return default(Val);
}
_ = J.M(pl_256, N.hurt, ref S[1007], J.M(J.M(J.Get(pl_256, N.pos, ref S[1008]), N.clone, ref S[1009]), N.add, ref S[1010], J.M(v3_21, N.set, ref S[1011], 0d, 0d, (-1d))), G_255);
if ((J.Gn(pl_256, N.hp, ref S[1013]) > 0d)) { Val dest_257 = (J.T(out Val t90, (J.T(out Val t91, to_254) ? t91 : J.Get(self, N.warmSpot, ref S[1014]))) ? t90 : J.M(J.M(J.M(J.Get(self, N.spring, ref S[1015]), N.clone, ref S[1016]), N.setY, ref S[1017], (J.Yn(J.Get(self, N.spring, ref S[1018]), ref S[1019]) + 0.5d)), N.add, ref S[1020], J.M(v3_21, N.set, ref S[1021], 3d, 0d, 0d)));
_ = J.M(pl_256, N.teleport, ref S[1022], J.M(dest_257, N.clone, ref S[1023]));
_ = J.M(J.Get(pl_256, N.vel, ref S[1024]), N.set, ref S[1025], 0d, 0d, 0d);
_ = J.Set(pl_256, N.iframes, ref S[1026], 1.4d);
_ = J.M(J.Get(G_255, N.ui, ref S[1027]), N.flash, ref S[1028], 0.5d, "#dff2ff");
_ = J.M(G_255, N.snapCamera, ref S[1029]);
_ = J.M(J.Get(G_255, N.ui, ref S[1030]), N.hint, ref S[1031], msg_253, 6d);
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
_ = J.M(J.Get(mesh_44, N.position, ref S[1032]), N.set, ref S[1033], ((k_41 - 1d) * 120d), (150d + (k_41 * 22d)), ((-170d) + (k_41 * 90d)));
_ = J.Set(J.Get(mesh_44, N.rotation, ref S[1035]), N.y, ref S[1036], ((k_41 - 1d) * 0.5d));
_ = J.M(g_39, N.add, ref S[1037], mesh_44);
_ = J.M(mats_40, N.push, ref S[1038], m_43);
} } }
_ = J.Set(J.Get(g_39, N.userData, ref S[1040]), N.mats, ref S[1041], mats_40);
return g_39;
}
}
}

// Written by unity/tools/translate from src/bub.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_bub {
static readonly Site[] S = new Site[523];
static readonly Lit L0 = new Lit(N.color, N.flatShading);
static readonly Lit L1 = new Lit(N.color, N.emissive, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L2 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L4 = new Lit(N.color, N.emissive);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L6 = new Lit(N.pos, N.h, N.g, N.arms, N.bubble, N.puff);
static readonly Lit L7 = new Lit(N.pos, N.g, N.burnt);
static readonly Lit L8 = new Lit(N.w, N.pos, N.vel, N.life, N.mesh, N.plat);
static readonly Lit L9 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L10 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L11 = new Lit(N.x, N.z, N.top, N.bottom, N.vx, N.vz, N.vy);
static readonly Lit L12 = new Lit(N.x, N.y, N.z);
static readonly Lit L13 = new Lit(N.color, N.life, N.size);
public static double RISE_19;
public static double LIFE_20;
public static double BR_21;
public static double PUSH_22;
public static double DRAG_23;
public static Val v3_24;
public static readonly Cls Bub_25 = new Cls("Bub");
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
RISE_19 = 4.5d;
LIFE_20 = 18d;
BR_21 = 1.7d;
PUSH_22 = 6d;
DRAG_23 = 0.45d;
v3_24 = (Val)new Three.Vector3();
Bub_25.Setup(default(Val));
Bub_25.ctor = (Fn)J.F1(Bub_25_ctor).o;
Bub_25.Method(N.pillar, J.F3(Bub_25_pillar));
Bub_25.Method(N.addWell, J.F2(Bub_25_addWell));
Bub_25.Method(N.makeKelp, J.F1(Bub_25_makeKelp));
Bub_25.Method(N.blow, J.F1(Bub_25_blow));
Bub_25.Method(N.pop, J.F2(Bub_25_pop));
Bub_25.Method(N.lights, J.F0(Bub_25_lights));
Bub_25.Method(N.restore, J.F0(Bub_25_restore));
Bub_25.Method(N.lit, J.F1(Bub_25_lit));
Bub_25.Method(N.fireAt, J.F2(Bub_25_fireAt));
Bub_25.Method(N.waterAt, J.F2(Bub_25_waterAt));
Bub_25.Method(N.gust, J.F2(Bub_25_gust));
Bub_25.Method(N.targets, J.F3(Bub_25_targets));
Bub_25.Method(N.solidHit, J.F0(Bub_25_solidHit));
Bub_25.Method(N.interact, J.F0(Bub_25_interact));
Bub_25.Method(N.update, J.F1(Bub_25_update));
return default(Val);
}
public static Val Bub_25_ctor(Val self, Val G_28) { Val s_29 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_28);
s_29 = J.Get(G_28, N.scene, ref S[1]);
Val st_30 = J.Get(G_28, N.state, ref S[2]);
_ = J.Set(st_30, N.bub, ref S[4], (J.T(out Val t1, J.Get(st_30, N.bub, ref S[3])) ? t1 : (Val)J.O0()));
Val S_31 = J.Get(st_30, N.bub, ref S[5]);
_ = J.Set(S_31, N.lamps, ref S[7], (J.T(out Val t2, J.Get(S_31, N.lamps, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(self, N.t, ref S[8], 0d);
_ = J.Set(self, N.wells, ref S[9], J.A());
_ = J.Set(self, N.bubbles, ref S[10], J.A());
Val lv_32 = J.Set(self, N.lv, ref S[15], J.F1((_2, o_45) => { _ = J.Set(J.Get(o_45, N.userData, ref S[12]), N.level, ref S[13], "bub");
_ = J.M(s_29, N.add, ref S[14], o_45);
return o_45;
}));
_ = J.Set(self, N.rockM, ref S[16], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 5933710d, true))));
_ = J.Set(self, N.coralM, ref S[17], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 14711434d, true))));
_ = J.Set(self, N.bubM, ref S[18], (Val)new Three.MeshLambertMaterial(J.O(L1, 13169919d, 2779776d, true, 0.38d, false)));
Val W_33(Val a_46, double dx_47, double dz_48) => J.M(J.M(a_46, N.clone, ref S[19]), N.add, ref S[20], (Val)new Three.Vector3(dx_47, 0d, dz_48));
Val snap_34(Val p_49) { _ = J.Set(p_49, N.y, ref S[24], M_world.groundAt_132(J.Xn(p_49, ref S[21]), J.Zn(p_49, ref S[22]), (J.Yn(p_49, ref S[23]) + 8d)));
return p_49;
}
Val E_35 = M_world.P_134((Val)("bub"), 30d, 4d, 0d);
Val eTop_36 = J.M(self, N.pillar, ref S[25], E_35, 3.2d, 15d);
_ = J.M(self, N.addWell, ref S[26], snap_34(W_33(E_35, (-6.5d), 0d)), 17d);
Val isl_37 = J.M(M_world.ISLANDS_116, N.find, ref S[27], J.F1((_5, i_50) => (Val)(J.Eq(J.Get(i_50, N.id, ref S[28]), (Val)("bubW")))));
Val wTop_38 = snap_34((Val)new Three.Vector3(J.Get(isl_37, N.cx, ref S[29]), (J.Gn(isl_37, N.cy, ref S[30]) + 4d), J.Get(isl_37, N.cz, ref S[31])));
_ = J.M(self, N.addWell, ref S[32], snap_34(M_world.P_134((Val)("bub"), (-38d), 0d, 0d)), ((J.Gn(isl_37, N.cy, ref S[33]) - BUB_Y_26(self)) + 2.4d));
Val NP_39 = M_world.P_134((Val)("bub"), 0d, (-32d), 0d);
Val nTop_40 = J.M(self, N.pillar, ref S[34], NP_39, 2.4d, 22d);
Val nw_41 = J.M(self, N.addWell, ref S[35], snap_34(W_33(NP_39, 4.2d, 0d)), 24d);
_ = J.Set(self, N.kelp, ref S[41], J.M(self, N.makeKelp, ref S[36], J.M(W_33(J.Get(nw_41, N.pos, ref S[37]), 0d, 0d), N.setY, ref S[38], (J.Yn(J.Get(nw_41, N.pos, ref S[39]), ref S[40]) + 8d))));
{ Val BP_51 = M_world.P_134((Val)("bub"), (-14d), 22d, 0d);
Val bTop_52 = J.M(self, N.pillar, ref S[42], BP_51, 2d, 19d);
_ = J.M(self, N.addWell, ref S[43], snap_34(W_33(BP_51, 4d, 0d)), 21d);
Val Qs_53 = J.Get(G_28, N.quests, ref S[44]);
_ = J.SetK(J.Get(Qs_53, N.blossoms, ref S[49]), "bub-high", J.New((Val)M_quests.Blossom_17, "bub-high", "bub", J.M(J.M(bTop_52, N.clone, ref S[46]), N.setY, ref S[47], (J.Yn(bTop_52, ref S[48]) + 1.3d)), s_29));
_ = J.M(J.Get(Qs_53, N.summits, ref S[50]), N.push, ref S[51], J.New((Val)M_quests.Summit_26, "bub-high", bTop_52, 1.6d));
_ = J.Set(Qs_53, N.all, ref S[53], Lib.Object_values(J.Get(Qs_53, N.blossoms, ref S[52])));
}
_ = J.Set(self, N.lamps, ref S[61], J.M(J.A(eTop_36, wTop_38, nTop_40), N.map, ref S[54], J.F2((_6, p_54, i_55) => { Val b_56 = J.New((Val)M_entities.Brazier_49, ("bub" + J.S(i_55)), p_54, s_29);
_ = J.Set(b_56, N.pearl, ref S[55], i_55);
_ = J.Set(J.Get(J.Get(b_56, N.obj, ref S[58]), N.userData, ref S[59]), N.level, ref S[60], "bub");
return b_56;
})));
_ = J.Set(self, N.lampIx, ref S[64], Lib.New_Map(J.M(J.Get(self, N.lamps, ref S[62]), N.map, ref S[63], J.F2((_7, b_57, i_58) => J.A(b_57, i_58)))));
_ = J.Set(self, N.heart, ref S[65], J.New((Val)M_entities.Heart_88, M_world.P_134((Val)("bub"), 0d, 0d, 0d), s_29, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[66]), N.mat, ref S[67]), N.color, ref S[68]), N.setHex, ref S[69], 10152191d);
Val R_42 = mulberry_27(2501d);
Val keep_43 = J.A(J.A(30d, 4d), J.A((-38d), 0d), J.A(0d, (-32d)), J.A((-14d), 22d), J.A(0d, 0d));
{ double i_59 = 0d;
for (; (i_59 < 36d); i_59++) { { double lx_62 = default(double);
double lz_63 = default(double);
double a_60 = (J.N(J.C(R_42)) * 6.283d);
double dd_61 = (8d + (J.N(J.C(R_42)) * 34d));
lx_62 = (Lib.Cos(a_60) * dd_61);
lz_63 = (Lib.Sin(a_60) * dd_61);
if ((J.T(J.M(keep_43, N.some, ref S[70], J.F1((_8, p8_0) => { Val x_68 = J.At(p8_0, 0d);
Val z_69 = J.At(p8_0, 1d);
return (Val)((Lib.Hypot((lx_62 - J.N(x_68)), (lz_63 - J.N(z_69))) < 8d)); }))) || ((Math.Abs(lx_62) < 4d) && (lz_63 > 4d)))) { continue;
}
Val p_64 = M_world.P_134((Val)("bub"), lx_62, lz_63, 0d);
Val g_65 = J.C(lv_32, (Val)new Three.Group());
_ = J.M(J.Get(g_65, N.position, ref S[71]), N.copy, ref S[72], p_64);
double n_66 = (3d + Math.Floor((J.N(J.C(R_42)) * 4d)));
double sc_67 = (0.6d + (J.N(J.C(R_42)) * 0.9d));
{ double k_70 = 0d;
for (; (k_70 < n_66); k_70++) { { double h_71 = ((1d + (J.N(J.C(R_42)) * 2.4d)) * sc_67);
Val c_72 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((0.08d * sc_67), (0.22d * sc_67), h_71, 5d), J.Get(self, N.coralM, ref S[73]));
double an_73 = (J.N(J.C(R_42)) * 6.283d);
_ = J.M(J.Get(c_72, N.position, ref S[74]), N.set, ref S[75], ((Lib.Cos(an_73) * 0.4d) * sc_67), (h_71 / 2d), ((Lib.Sin(an_73) * 0.4d) * sc_67));
_ = J.M(J.Get(c_72, N.rotation, ref S[76]), N.set, ref S[77], ((J.N(J.C(R_42)) * 0.6d) - 0.3d), 0d, ((J.N(J.C(R_42)) * 0.6d) - 0.3d));
_ = J.M(g_65, N.add, ref S[78], c_72);
} } }
} } }
Val foes_44 = J.M(J.A(J.A(16d, 22d, 0d), J.A((-22d), 10d, 0d), J.A(20d, (-16d), 1d), J.A((-24d), (-16d), 1d), J.A(10d, (-12d), 0d), J.A(36d, 16d, 0d)), N.map, ref S[79], J.F1((_9, p9_0) => { Val x_74 = J.At(p9_0, 0d);
Val z_75 = J.At(p9_0, 1d);
Val k_76 = J.At(p9_0, 2d);
Val g_77 = (J.T(k_76) ? J.New((Val)M_entities.Gloomwing_78, M_world.P_134((Val)("bub"), J.N(x_74), J.N(z_75), 3d), s_29, "bub") : J.New((Val)M_entities.Gloomling_70, M_world.P_134((Val)("bub"), J.N(x_74), J.N(z_75), 0d), s_29, "bub"));
_ = J.Set(J.Get(J.Get(g_77, N.obj, ref S[82]), N.userData, ref S[83]), N.level, ref S[84], "bub");
return g_77;
}));
_ = J.MN(J.Get(G_28, N.gloomlings, ref S[85]), N.push, ref S[86], J.A0().AddAll(foes_44));
return default(Val);
}
public static Val Bub_25_pillar(Val self, Val p_78, Val r_79, Val h_80) { Val G_81 = J.Get(self, N.G, ref S[87]);
Val m_82 = J.M(self, N.lv, ref S[88], (Val)new Three.Mesh((Val)new Three.CylinderGeometry((J.N(r_79) * 0.85d), (J.N(r_79) * 1.2d), J.Add(h_80, (Val)(3d)), 9d), J.Get(self, N.rockM, ref S[89])));
_ = J.M(J.M(J.Get(m_82, N.position, ref S[90]), N.copy, ref S[91], p_78), N.setY, ref S[92], (J.Yn(p_78, ref S[93]) + ((J.N(h_80) - 3d) / 2d)));
_ = J.Set(m_82, N.castShadow, ref S[94], true);
_ = J.M(J.Get(G_81, N.platforms, ref S[95]), N.push, ref S[96], J.O(L2, J.X(p_78, ref S[97]), J.Z(p_78, ref S[98]), r_79, J.Add(J.Y(p_78, ref S[99]), h_80), (J.Yn(p_78, ref S[100]) - 3d), true));
_ = J.M(M_world.colliders_141, N.push, ref S[101], J.O(L3, J.X(p_78, ref S[102]), J.Z(p_78, ref S[103]), r_79, J.Add(J.Y(p_78, ref S[104]), h_80), true));
return J.M(J.M(p_78, N.clone, ref S[105]), N.setY, ref S[106], J.Add(J.Y(p_78, ref S[107]), h_80));
}
public static Val Bub_25_addWell(Val self, Val pos_83, Val h_84) { Val g_85 = J.M(self, N.lv, ref S[108], (Val)new Three.Group());
_ = J.M(J.Get(g_85, N.position, ref S[109]), N.copy, ref S[110], pos_83);
Val base_86 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.7d, 1d, 0.8d, 10d), J.Get(self, N.coralM, ref S[111]));
_ = J.Set(J.Get(base_86, N.position, ref S[113]), N.y, ref S[114], 0.4d);
_ = J.M(g_85, N.add, ref S[115], base_86);
Val arms_87 = J.A();
{ double k_89 = 0d;
for (; (k_89 < 9d); k_89++) { { double a_90 = ((k_89 / 9d) * 6.283d);
Val c_91 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.14d, 1.1d, 5d), (Val)new Three.MeshLambertMaterial(J.O(L4, 16754880d, 3805216d)));
_ = J.M(J.Get(c_91, N.position, ref S[116]), N.set, ref S[117], (Lib.Cos(a_90) * 0.55d), 1.2d, (Lib.Sin(a_90) * 0.55d));
_ = J.M(J.Get(c_91, N.rotation, ref S[118]), N.set, ref S[119], (Lib.Sin(a_90) * 0.5d), 0d, ((-Lib.Cos(a_90)) * 0.5d));
_ = J.M(g_85, N.add, ref S[120], c_91);
_ = J.M(arms_87, N.push, ref S[121], c_91);
} } }
_ = J.M(M_world.colliders_141, N.push, ref S[122], J.O(L5, J.X(pos_83, ref S[123]), J.Z(pos_83, ref S[124]), 0.8d, (J.Yn(pos_83, ref S[125]) + 0.8d)));
Val w_88 = J.O(L6, pos_83, h_84, g_85, arms_87, Val.Null, 0d);
_ = J.M(J.Get(self, N.wells, ref S[126]), N.push, ref S[127], w_88);
return w_88;
}
public static Val Bub_25_makeKelp(Val self, Val at_92) { Val G_93 = J.Get(self, N.G, ref S[128]);
Val g_94 = J.M(self, N.lv, ref S[129], (Val)new Three.Group());
_ = J.M(J.Get(g_94, N.position, ref S[130]), N.copy, ref S[131], at_92);
Val km_95 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 4885066d, true)));
Val d_96 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(3.4d, 3d, 0.5d, 12d), km_95);
_ = J.M(g_94, N.add, ref S[132], d_96);
{ double k_98 = 0d;
for (; (k_98 < 14d); k_98++) { { double a_99 = (k_98 * 2.4d);
double r_100 = (0.6d + ((k_98 % 4d) * 0.8d));
Val c_101 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.25d, 2.4d, 5d), km_95);
_ = J.M(J.Get(c_101, N.position, ref S[133]), N.set, ref S[134], (Lib.Cos(a_99) * r_100), (-1.3d), (Lib.Sin(a_99) * r_100));
_ = J.Set(J.Get(c_101, N.rotation, ref S[136]), N.x, ref S[137], Math.PI);
_ = J.M(g_94, N.add, ref S[138], c_101);
} } }
Val k_97 = J.O(L7, J.M(at_92, N.clone, ref S[139]), g_94, !!J.T(J.Get(J.Get(J.Get(G_93, N.state, ref S[140]), N.bub, ref S[141]), N.kelp, ref S[142])));
_ = J.Set(g_94, N.visible, ref S[144], !J.T(J.Get(k_97, N.burnt, ref S[143])));
return k_97;
}
public static Val Bub_25_blow(Val self, Val w_102) { if (J.T(J.Get(w_102, N.bubble, ref S[145]))) { _ = J.M(self, N.pop, ref S[146], J.Get(w_102, N.bubble, ref S[147]), true);
}
Val G_103 = J.Get(self, N.G, ref S[148]);
Val pos_104 = J.M(J.M(J.Get(w_102, N.pos, ref S[149]), N.clone, ref S[150]), N.setY, ref S[151], ((J.Yn(J.Get(w_102, N.pos, ref S[152]), ref S[153]) + 1.6d) + BR_21));
Val mesh_105 = J.M(self, N.lv, ref S[154], (Val)new Three.Mesh((Val)new Three.SphereGeometry(BR_21, 20d, 14d), J.Get(self, N.bubM, ref S[155])));
_ = J.M(J.Get(mesh_105, N.position, ref S[156]), N.copy, ref S[157], pos_104);
Val glow_106 = M_fx.glowSprite_24((Val)(10152191d), 2.4d, 0.35d);
_ = J.M(mesh_105, N.add, ref S[158], glow_106);
Val b_107 = J.O(L8, w_102, pos_104, (Val)new Three.Vector3(), LIFE_20, mesh_105, J.O(L2, J.X(pos_104, ref S[159]), J.Z(pos_104, ref S[160]), (BR_21 * 0.8d), (J.Yn(pos_104, ref S[161]) + (BR_21 * 0.8d)), (J.Yn(pos_104, ref S[162]) + (BR_21 * 0.4d)), true));
_ = J.M(J.Get(G_103, N.platforms, ref S[163]), N.push, ref S[164], J.Get(b_107, N.plat, ref S[165]));
_ = J.M(J.Get(self, N.bubbles, ref S[166]), N.push, ref S[167], b_107);
_ = J.Set(w_102, N.bubble, ref S[168], b_107);
_ = J.Set(w_102, N.puff, ref S[169], 0.4d);
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_fx.burst_22(pos_104, J.O(L9, 16d, 13169919d, 3d, 0.5d, 0.35d));
_ = J.M(G_103, N.hintOnce, ref S[170], "bub-ride", "A bubble! Stand on it and it carries you up. A gust pushes it, even from on top.", 7d);
return b_107;
}
public static Val Bub_25_pop(Val self, Val b_108, Val quiet_109) { Val G_110 = J.Get(self, N.G, ref S[171]);
double i_111 = J.N(J.M(J.Get(self, N.bubbles, ref S[172]), N.indexOf, ref S[173], b_108));
if ((i_111 < 0d)) { return default(Val);
}
_ = J.M(J.Get(self, N.bubbles, ref S[174]), N.splice, ref S[175], i_111, 1d);
_ = J.Set(J.Get(b_108, N.w, ref S[177]), N.bubble, ref S[178], Val.Null);
_ = J.M(J.Get(G_110, N.scene, ref S[179]), N.remove, ref S[180], J.Get(b_108, N.mesh, ref S[181]));
_ = J.M(J.Get(J.Get(b_108, N.mesh, ref S[182]), N.geometry, ref S[183]), N.dispose, ref S[184]);
double k_112 = J.N(J.M(J.Get(G_110, N.platforms, ref S[185]), N.indexOf, ref S[186], J.Get(b_108, N.plat, ref S[187])));
if ((k_112 >= 0d)) { _ = J.M(J.Get(G_110, N.platforms, ref S[188]), N.splice, ref S[189], k_112, 1d);
}
if (!J.T(quiet_109)) { _ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_fx.burst_22(J.Get(b_108, N.pos, ref S[190]), J.O(L9, 30d, 13169919d, 5d, 0.5d, 0.4d));
}
return default(Val);
}
public static Val Bub_25_lights(Val self) { return J.Get(self, N.lamps, ref S[191]);
}
public static Val Bub_25_restore(Val self) { Val S_113 = default(Val);
S_113 = J.Get(J.Get(J.Get(self, N.G, ref S[192]), N.state, ref S[193]), N.bub, ref S[194]);
_ = J.M(J.Get(self, N.lamps, ref S[195]), N.forEach, ref S[196], J.F2((_17, l_114, i_115) => { if (J.T(J.GetK(J.Get(S_113, N.lamps, ref S[197]), i_115))) { _ = J.M(l_114, N.light, ref S[198], J.Get(self, N.G, ref S[199]), true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[200]), N.setProgress, ref S[201], J.Len(J.M(J.Get(S_113, N.lamps, ref S[202]), N.filter, ref S[203], Lib.g_Boolean)));
return default(Val);
}
public static Val Bub_25_lit(Val self, Val l_116) { Val G_117 = J.Get(self, N.G, ref S[204]);
Val S_118 = J.Get(J.Get(G_117, N.state, ref S[205]), N.bub, ref S[206]);
Val i_119 = J.M(J.Get(self, N.lampIx, ref S[207]), N.get, ref S[208], l_116);
if (J.T(J.GetK(J.Get(S_118, N.lamps, ref S[209]), i_119))) { return default(Val);
}
_ = J.SetK(J.Get(S_118, N.lamps, ref S[211]), i_119, 1d);
double n_120 = J.Len(J.M(J.Get(S_118, N.lamps, ref S[212]), N.filter, ref S[213], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[214]), N.setProgress, ref S[215], n_120);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_input.rumble_8(0.8d, 0.7d, 300d);
if ((n_120 < 3d)) { _ = J.M(J.Get(G_117, N.ui, ref S[216]), N.banner, ref S[217], "a pearl lamp shines", string.Concat(J.S(n_120), " of 3"), "Its light finds the heart");
_ = J.M(J.Get(G_117, N.ui, ref S[218]), N.objective, ref S[219], string.Concat("Light the three pearl lamps of Bubblemere &nbsp; ", J.S(n_120), " / 3"), 9d);
} else { _ = J.M(J.Get(G_117, N.ui, ref S[220]), N.banner, ref S[221], "all three shine", "The Bubble Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_117, N.ui, ref S[222]), N.objective, ref S[223], "Wake the Bubble Heart", 14d);
}
_ = J.M(G_117, N.save, ref S[224]);
return default(Val);
}
public static Val Bub_25_fireAt(Val self, Val pos_121, Val r_122) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[225]), N.level, ref S[226]), (Val)("bub"))) { return (Val)(false);
}
bool hit_123 = false;
{ Arr t11 = J.It((Val)J.A0().AddAll(J.Get(self, N.bubbles, ref S[227]))); for (int it11 = 0; it11 < t11.n; it11++) { Val b_124 = t11.a[it11];
{ if ((J.N(J.M(J.Get(b_124, N.pos, ref S[230]), N.distanceTo, ref S[231], pos_121)) < J.N(J.Add(J.Add(r_122, (Val)(BR_21)), (Val)(0.3d))))) { _ = J.M(self, N.pop, ref S[232], b_124);
_ = (hit_123 = true);
}
} } }
if (((!J.T(J.Get(J.Get(self, N.kelp, ref S[233]), N.burnt, ref S[234])) && (Lib.Hypot((J.Xn(pos_121, ref S[243]) - J.Xn(J.Get(J.Get(self, N.kelp, ref S[244]), N.pos, ref S[245]), ref S[246])), (J.Zn(pos_121, ref S[247]) - J.Zn(J.Get(J.Get(self, N.kelp, ref S[248]), N.pos, ref S[249]), ref S[250]))) < J.N(J.Add((Val)(3.4d), r_122)))) && (Math.Abs((J.Yn(pos_121, ref S[255]) - J.Yn(J.Get(J.Get(self, N.kelp, ref S[256]), N.pos, ref S[257]), ref S[258]))) < J.N(J.Add((Val)(3d), r_122))))) { _ = J.Set(J.Get(self, N.kelp, ref S[260]), N.burnt, ref S[261], true);
_ = J.Set(J.Get(J.Get(self, N.kelp, ref S[264]), N.g, ref S[265]), N.visible, ref S[266], false);
_ = J.Set(J.Get(J.Get(J.Get(self, N.G, ref S[270]), N.state, ref S[271]), N.bub, ref S[272]), N.kelp, ref S[273], 1d);
_ = M_audio.sfx_20((Val)("burn"), 1d);
_ = M_fx.burst_22(J.Get(J.Get(self, N.kelp, ref S[274]), N.pos, ref S[275]), J.O(L10, 60d, 16747072d, 6d, 0.8d, 0.5d, 2d));
_ = J.M(J.Get(self, N.G, ref S[276]), N.save, ref S[277]);
_ = (hit_123 = true);
}
{ Arr t15 = J.It(J.Get(self, N.lamps, ref S[278])); for (int it15 = 0; it15 < t15.n; it15++) { Val l_125 = t15.a[it15];
{ if ((!J.T(J.Get(l_125, N.lit, ref S[279])) && (J.N(J.M(J.Get(l_125, N.top, ref S[282]), N.distanceTo, ref S[283], pos_121)) < J.N(J.Add(r_122, (Val)(1.6d)))))) { _ = J.M(l_125, N.light, ref S[284], J.Get(self, N.G, ref S[285]), true);
_ = J.Set(l_125, N.grow, ref S[286], 0d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.Get(l_125, N.top, ref S[287]), J.O(L10, 50d, 16756832d, 8d, 1.2d, 0.5d, 3d));
_ = J.M(self, N.lit, ref S[288], l_125);
_ = (hit_123 = true);
}
} } }
return (Val)(hit_123);
}
public static Val Bub_25_waterAt(Val self, Val pos_126, Val r_127) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[289]), N.level, ref S[290]), (Val)("bub"))) { return (Val)(false);
}
{ Arr t16 = J.It(J.Get(self, N.wells, ref S[291])); for (int it16 = 0; it16 < t16.n; it16++) { Val w_128 = t16.a[it16];
{ if ((J.N(J.M(J.Get(w_128, N.pos, ref S[294]), N.distanceTo, ref S[295], pos_126)) < J.N(J.Add(r_127, (Val)(1.8d))))) { _ = J.M(self, N.blow, ref S[296], w_128);
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Bub_25_gust(Val self, Val pl_129, Val f_130) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[297]), N.level, ref S[298]), (Val)("bub"))) { return default(Val);
}
{ Arr t17 = J.It(J.Get(self, N.bubbles, ref S[299])); for (int it17 = 0; it17 < t17.n; it17++) { Val b_131 = t17.a[it17];
{ bool riding_132 = J.Eq(J.Get(pl_129, N.standingOn, ref S[300]), J.Get(b_131, N.plat, ref S[301]));
double dx_133 = (J.Xn(J.Get(b_131, N.pos, ref S[302]), ref S[303]) - J.Xn(J.Get(pl_129, N.pos, ref S[304]), ref S[305]));
double dz_134 = (J.Zn(J.Get(b_131, N.pos, ref S[306]), ref S[307]) - J.Zn(J.Get(pl_129, N.pos, ref S[308]), ref S[309]));
double d_135 = Lib.Hypot(dx_133, dz_134);
if ((riding_132 || (((d_135 < 11d) && (Math.Abs((J.Yn(J.Get(b_131, N.pos, ref S[314]), ref S[315]) - J.Yn(J.Get(pl_129, N.pos, ref S[316]), ref S[317]))) < 6d)) && ((((dx_133 * J.Xn(f_130, ref S[320])) + (dz_134 * J.Zn(f_130, ref S[321]))) / Lib.Max(d_135, 0.01d)) > 0.6d)))) { _ = J.Set(J.Get(b_131, N.vel, ref S[324]), N.x, ref S[325], (J.Xn(f_130, ref S[323]) * PUSH_22));
_ = J.Set(J.Get(b_131, N.vel, ref S[328]), N.z, ref S[329], (J.Zn(f_130, ref S[327]) * PUSH_22));
_ = M_fx.burst_22(J.Get(b_131, N.pos, ref S[330]), J.O(L9, 14d, 10152191d, 4d, 0.4d, 0.35d));
if (riding_132) { _ = J.M(J.Get(self, N.G, ref S[331]), N.hintOnce, ref S[332], "bub-sail", "Gust from on top to sail the bubble you ride.", 6d);
}
}
} } }
return default(Val);
}
public static Val Bub_25_targets(Val self, Val consider_136, Val wantFire_137, Val wantWater_138) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[333]), N.level, ref S[334]), (Val)("bub"))) { return default(Val);
}
Val p_139 = J.Get(J.Get(J.Get(self, N.G, ref S[335]), N.player, ref S[336]), N.pos, ref S[337]);
if (J.T(wantWater_138)) { { Arr t20 = J.It(J.Get(self, N.wells, ref S[338])); for (int it20 = 0; it20 < t20.n; it20++) { Val w_140 = t20.a[it20];
{ if ((!J.T(J.Get(w_140, N.bubble, ref S[339])) && (Math.Abs((J.Yn(J.Get(w_140, N.pos, ref S[343]), ref S[344]) - J.Yn(p_139, ref S[345]))) < 6d))) { _ = J.C(consider_136, J.M(J.M(J.Get(w_140, N.pos, ref S[346]), N.clone, ref S[347]), N.setY, ref S[348], (J.Yn(J.Get(w_140, N.pos, ref S[349]), ref S[350]) + 1d)), 0.15d);
}
} } }
}
if (J.T(wantFire_137)) { { Arr t21 = J.It(J.Get(self, N.lamps, ref S[351])); for (int it21 = 0; it21 < t21.n; it21++) { Val l_141 = t21.a[it21];
{ if (!J.T(J.Get(l_141, N.lit, ref S[352]))) { _ = J.C(consider_136, J.Get(l_141, N.top, ref S[353]), 0.2d);
}
} } }
if (!J.T(J.Get(J.Get(self, N.kelp, ref S[354]), N.burnt, ref S[355]))) { _ = J.C(consider_136, J.Get(J.Get(self, N.kelp, ref S[356]), N.pos, ref S[357]), 0.1d);
}
}
return default(Val);
}
public static Val Bub_25_solidHit(Val self) { return (Val)(false);
}
public static Val Bub_25_interact(Val self) { return Val.Null;
}
public static Val Bub_25_update(Val self, Val dt_142) { Val G_143 = J.Get(self, N.G, ref S[358]);
_ = J.Set(self, N.t, ref S[360], J.Add(J.Get(self, N.t, ref S[359]), dt_142));
_ = J.M(J.Get(self, N.heart, ref S[361]), N.update, ref S[362], dt_142, G_143);
{ Arr t22 = J.It(J.Get(self, N.lamps, ref S[363])); for (int it22 = 0; it22 < t22.n; it22++) { Val l_144 = t22.a[it22];
{ if (J.NN(out Val t23, J.Get(l_144, N.update, ref S[364]))) { _ = J.CS(t23, l_144, dt_142, G_143); }
} } }
if (J.T(J.Get(J.Get(G_143, N.player, ref S[365]), N.grounded, ref S[366]))) { _ = J.Set(J.Get(G_143, N.player, ref S[368]), N.bubbleHop, ref S[369], false);
}
{ Arr t25 = J.It(J.Get(self, N.wells, ref S[370])); for (int it25 = 0; it25 < t25.n; it25++) { Val w_145 = t25.a[it25];
{ _ = J.Set(w_145, N.puff, ref S[372], Lib.Max(0d, (J.N(J.Get(w_145, N.puff, ref S[371])) - J.N(dt_142))));
double sq_146 = (1d + (J.N(J.Get(w_145, N.puff, ref S[373])) * 0.8d));
{ Arr t26 = J.It(J.Get(w_145, N.arms, ref S[374])); for (int it26 = 0; it26 < t26.n; it26++) { Val a_147 = t26.a[it26];
{ _ = J.M(J.Get(a_147, N.scale, ref S[375]), N.set, ref S[376], 1d, sq_146, 1d);
} } }
} } }
{ Arr t27 = J.It((Val)J.A0().AddAll(J.Get(self, N.bubbles, ref S[377]))); for (int it27 = 0; it27 < t27.n; it27++) { Val b_148 = t27.a[it27];
{ if (J.T(J.Get(b_148, N.held, ref S[378]))) { _ = J.Set(b_148, N.life, ref S[379], LIFE_20);
_ = J.M(J.Get(b_148, N.vel, ref S[380]), N.set, ref S[381], 0d, 0d, 0d);
_ = J.M(J.Get(b_148, N.pos, ref S[382]), N.copy, ref S[383], J.Get(b_148, N.held, ref S[384]));
_ = Lib.Object_assign(J.Get(b_148, N.plat, ref S[385]), J.O(L11, J.X(J.Get(b_148, N.pos, ref S[386]), ref S[387]), J.Z(J.Get(b_148, N.pos, ref S[388]), ref S[389]), (J.Yn(J.Get(b_148, N.pos, ref S[390]), ref S[391]) + (BR_21 * 0.8d)), (J.Yn(J.Get(b_148, N.pos, ref S[392]), ref S[393]) + (BR_21 * 0.4d)), 0d, 0d, 0d));
_ = J.M(J.Get(J.Get(b_148, N.mesh, ref S[394]), N.position, ref S[395]), N.copy, ref S[396], J.Get(b_148, N.pos, ref S[397]));
continue;
}
Val top_149 = J.Add(J.Y(J.Get(J.Get(b_148, N.w, ref S[398]), N.pos, ref S[399]), ref S[400]), J.Get(J.Get(b_148, N.w, ref S[401]), N.h, ref S[402]));
if ((J.Yn(J.Get(b_148, N.pos, ref S[405]), ref S[406]) < J.N(top_149))) { _ = J.Set(J.Get(b_148, N.pos, ref S[410]), N.y, ref S[411], Lib.Min(J.N(top_149), (J.Yn(J.Get(b_148, N.pos, ref S[408]), ref S[409]) + (RISE_19 * J.N(dt_142)))));
}
double vy_150 = ((J.Yn(J.Get(b_148, N.pos, ref S[414]), ref S[415]) < J.N(top_149)) ? RISE_19 : 0d);
_ = J.Set(J.Tmp(out Val t29, J.Get(b_148, N.pos, ref S[416])), N.x, ref S[420], (J.Xn(t29, ref S[417]) + (J.Xn(J.Get(b_148, N.vel, ref S[418]), ref S[419]) * J.N(dt_142))));
_ = J.Set(J.Tmp(out Val t30, J.Get(b_148, N.pos, ref S[421])), N.z, ref S[425], (J.Zn(t30, ref S[422]) + (J.Zn(J.Get(b_148, N.vel, ref S[423]), ref S[424]) * J.N(dt_142))));
double k_151 = Math.Exp(((-DRAG_23) * J.N(dt_142)));
_ = J.Set(J.Tmp(out Val t31, J.Get(b_148, N.vel, ref S[426])), N.x, ref S[428], (J.Xn(t31, ref S[427]) * k_151));
_ = J.Set(J.Tmp(out Val t32, J.Get(b_148, N.vel, ref S[429])), N.z, ref S[431], (J.Zn(t32, ref S[430]) * k_151));
_ = J.Set(b_148, N.life, ref S[433], (J.Gn(b_148, N.life, ref S[432]) - J.N(dt_142)));
double gy_152 = M_world.groundAt_132(J.Xn(J.Get(b_148, N.pos, ref S[434]), ref S[435]), J.Zn(J.Get(b_148, N.pos, ref S[436]), ref S[437]), J.Yn(J.Get(b_148, N.pos, ref S[438]), ref S[439]));
if (((J.Yn(J.Get(b_148, N.pos, ref S[442]), ref S[443]) - BR_21) < gy_152)) { _ = J.Set(J.Get(b_148, N.pos, ref S[445]), N.y, ref S[446], (gy_152 + BR_21));
}
bool kelpHit_153 = ((!J.T(J.Get(J.Get(self, N.kelp, ref S[447]), N.burnt, ref S[448])) && (Lib.Hypot((J.Xn(J.Get(b_148, N.pos, ref S[459]), ref S[460]) - J.Xn(J.Get(J.Get(self, N.kelp, ref S[461]), N.pos, ref S[462]), ref S[463])), (J.Zn(J.Get(b_148, N.pos, ref S[464]), ref S[465]) - J.Zn(J.Get(J.Get(self, N.kelp, ref S[466]), N.pos, ref S[467]), ref S[468]))) < 3.4d)) && ((J.Yn(J.Get(b_148, N.pos, ref S[474]), ref S[475]) + BR_21) > (J.Yn(J.Get(J.Get(self, N.kelp, ref S[476]), N.pos, ref S[477]), ref S[478]) - 2.4d)));
if (((J.Gn(b_148, N.life, ref S[480]) <= 0d) || kelpHit_153)) { if (kelpHit_153) { _ = J.M(G_143, N.hintOnce, ref S[481], "bub-kelp", "The kelp pops every bubble. Kelp burns.", 7d);
}
_ = J.M(self, N.pop, ref S[482], b_148);
continue;
}
_ = Lib.Object_assign(J.Get(b_148, N.plat, ref S[483]), J.O(L11, J.X(J.Get(b_148, N.pos, ref S[484]), ref S[485]), J.Z(J.Get(b_148, N.pos, ref S[486]), ref S[487]), (J.Yn(J.Get(b_148, N.pos, ref S[488]), ref S[489]) + (BR_21 * 0.8d)), (J.Yn(J.Get(b_148, N.pos, ref S[490]), ref S[491]) + (BR_21 * 0.4d)), J.X(J.Get(b_148, N.vel, ref S[492]), ref S[493]), J.Z(J.Get(b_148, N.vel, ref S[494]), ref S[495]), vy_150));
double wob_154 = (1d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[496])) * 5d)), J.Get(J.Get(b_148, N.w, ref S[497]), N.h, ref S[498])))) * 0.04d));
_ = J.M(J.Get(J.Get(b_148, N.mesh, ref S[499]), N.position, ref S[500]), N.copy, ref S[501], J.Get(b_148, N.pos, ref S[502]));
_ = J.M(J.Get(J.Get(b_148, N.mesh, ref S[503]), N.scale, ref S[504]), N.set, ref S[505], wob_154, (2d - wob_154), wob_154);
_ = J.Set(J.Get(b_148, N.mesh, ref S[511]), N.visible, ref S[512], ((J.Gn(b_148, N.life, ref S[508]) > 3d) || (Lib.Sin((J.Gn(b_148, N.life, ref S[510]) * 18d)) > (-0.3d))));
} } }
if (!J.Eq(J.Get(G_143, N.level, ref S[513]), (Val)("bub"))) { return default(Val);
}
if ((Lib.Random() < (J.N(dt_142) * 5d))) { double a_155 = (Lib.Random() * 6.283d);
double d_156 = (Lib.Random() * 30d);
Val p_157 = J.Get(J.Get(G_143, N.player, ref S[514]), N.pos, ref S[515]);
_ = M_fx.spawn_19(J.M(v3_24, N.set, ref S[516], (J.Xn(p_157, ref S[517]) + (Lib.Cos(a_155) * d_156)), (J.Yn(p_157, ref S[518]) + (Lib.Random() * 3d)), (J.Zn(p_157, ref S[519]) + (Lib.Sin(a_155) * d_156))), J.O(L12, 0d, 1.2d, 0d), J.O(L13, 13169919d, 2.5d, 0.2d));
}
return default(Val);
}
public static double BUB_Y_26(Val b_158) => J.Gn(J.M(M_world.ISLANDS_116, N.find, ref S[520], J.F1((_27, i_159) => (Val)(J.Eq(J.Get(i_159, N.id, ref S[521]), (Val)("bub"))))), N.cy, ref S[522]);
public static Val mulberry_27(double seed_160) { double a_161 = default(double);
a_161 = (double)((uint)J.I(seed_160) >> (J.I(0d) & 31));
return J.F0((_29) => { _ = (a_161 = (double)(J.I((a_161 + 1831565813d)) | J.I(0d)));
double t_162 = Lib.Imul((double)(J.I(a_161) ^ J.I((double)((uint)J.I(a_161) >> (J.I(15d) & 31)))), (double)(J.I(1d) | J.I(a_161)));
_ = (t_162 = (double)(J.I((t_162 + Lib.Imul((double)(J.I(t_162) ^ J.I((double)((uint)J.I(t_162) >> (J.I(7d) & 31)))), (double)(J.I(61d) | J.I(t_162))))) ^ J.I(t_162)));
return (Val)(((double)((uint)J.I((double)(J.I(t_162) ^ J.I((double)((uint)J.I(t_162) >> (J.I(14d) & 31))))) >> (J.I(0d) & 31)) / 4294967296d));
});
}
}
}

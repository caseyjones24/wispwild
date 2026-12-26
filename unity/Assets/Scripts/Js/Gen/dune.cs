// Written by unity/tools/translate from src/dune.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_dune {
static readonly Site[] S = new Site[536];
static readonly Lit L0 = new Lit(N.color);
static readonly Lit L1 = new Lit(N.color, N.transparent, N.opacity);
static readonly Lit L2 = new Lit(N.c, N.R, N.g, N.sw);
static readonly Lit L3 = new Lit(N.color, N.emissive, N.roughness, N.metalness, N.transparent, N.opacity);
static readonly Lit L4 = new Lit(N.color, N.flatShading);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L6 = new Lit(N.i, N.pos, N.g, N.glow, N.top, N.lit, N.radius, N.face);
static readonly Lit L7 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L8 = new Lit(N.m, N.plat);
static readonly Lit L9 = new Lit(N.x, N.z, N.m, N.t, N.glass);
static readonly Lit L10 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L11 = new Lit(N.x, N.y, N.z);
static readonly Lit L12 = new Lit(N.color, N.life, N.size);
static readonly Lit L13 = new Lit(N.color, N.life, N.size, N.drag);
public static Val v3_22;
public static double PATCH_R_23;
public static double WET_SECS_24;
public static double SINK_SECS_25;
public static double MAX_GLASS_26;
public static readonly Cls Dune_27 = new Cls("Dune");
static Arr kept48;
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
PATCH_R_23 = 2.5d;
WET_SECS_24 = 12d;
SINK_SECS_25 = 2.2d;
MAX_GLASS_26 = 40d;
Dune_27.Setup(default(Val));
Dune_27.ctor = (Fn)J.F1(Dune_27_ctor).o;
Dune_27.Method(N.lights, J.F0(Dune_27_lights));
Dune_27.Method(N.restore, J.F0(Dune_27_restore));
Dune_27.Method(N.setMound, J.F2(Dune_27_setMound));
Dune_27.Method(N.pitAt, J.F2(Dune_27_pitAt));
Dune_27.Method(N.firmAt, J.F2(Dune_27_firmAt));
Dune_27.Method(N.addPatch, J.F4(Dune_27_addPatch));
Dune_27.Method(N.wake, J.F2(Dune_27_wake));
Dune_27.Method(N.waterAt, J.F2(Dune_27_waterAt));
Dune_27.Method(N.fireAt, J.F2(Dune_27_fireAt));
Dune_27.Method(N.gust, J.F2(Dune_27_gust));
Dune_27.Method(N.targets, J.F3(Dune_27_targets));
Dune_27.Method(N.solidHit, J.F0(Dune_27_solidHit));
Dune_27.Method(N.interact, J.F0(Dune_27_interact));
Dune_27.Method(N.update, J.F1(Dune_27_update));
return default(Val);
}
public static Val Dune_27_ctor(Val self, Val G_29) { Val s_30 = default(Val);
Val I_33 = default(Val);
Val stone_35 = default(Val);
Val dark_36 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_29);
s_30 = J.Get(G_29, N.scene, ref S[1]);
Val st_31 = J.Get(G_29, N.state, ref S[2]);
_ = J.Set(st_31, N.dune, ref S[4], (J.T(out Val t1, J.Get(st_31, N.dune, ref S[3])) ? t1 : (Val)J.O0()));
Val D_32 = J.Get(st_31, N.dune, ref S[5]);
_ = J.Set(D_32, N.dials, ref S[7], (J.T(out Val t2, J.Get(D_32, N.dials, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(D_32, N.mound, ref S[9], (J.T(out Val t3, J.Get(D_32, N.mound, ref S[8])) ? t3 : (Val)(0d)));
_ = J.Set(D_32, N.glass, ref S[11], (J.T(out Val t4, J.Get(D_32, N.glass, ref S[10])) ? t4 : J.A()));
I_33 = J.Set(self, N.isl, ref S[14], J.M(M_world.ISLANDS_116, N.find, ref S[12], J.F1((_2, i_43) => (Val)(J.Eq(J.Get(i_43, N.id, ref S[13]), (Val)("dune"))))));
_ = J.Set(self, N.cy, ref S[16], J.Get(I_33, N.cy, ref S[15]));
Val lv_34(Val o_44) { _ = J.Set(J.Get(o_44, N.userData, ref S[18]), N.level, ref S[19], "dune");
_ = J.M(s_30, N.add, ref S[20], o_44);
return o_44;
}
_ = J.Set(self, N.pits, ref S[46], J.M(M_world.DPITS_44, N.map, ref S[21], J.F1((_4, d_45) => { Val c_46 = M_world.P_134((Val)("dune"), J.Xn(d_45, ref S[22]), J.Zn(d_45, ref S[23]), 0d);
double R_47 = (J.Gn(d_45, N.r, ref S[24]) * J.N(J.Get(I_33, N.S, ref S[25])));
Val g_48 = lv_34((Val)new Three.Group());
_ = J.M(J.Get(g_48, N.position, ref S[26]), N.set, ref S[27], J.X(c_46, ref S[28]), (J.Yn(c_46, ref S[29]) + 0.06d), J.Z(c_46, ref S[30]));
Val disc_49 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(R_47, 40d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 10122312d))));
_ = J.Set(J.Get(disc_49, N.rotation, ref S[32]), N.x, ref S[33], ((-Math.PI) / 2d));
_ = J.M(g_48, N.add, ref S[34], disc_49);
Val sw_50 = (Val)new Three.Group();
_ = J.M(g_48, N.add, ref S[35], sw_50);
{ double k_51 = 1d;
for (; (k_51 <= 4d); k_51++) { { Val ring_52 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(((R_47 * k_51) / 4.6d), 0.08d, 4d, 40d, 4.6d), (Val)new Three.MeshBasicMaterial(J.O(L1, 6965800d, true, 0.6d)));
_ = J.Set(J.Get(ring_52, N.rotation, ref S[37]), N.x, ref S[38], (Math.PI / 2d));
_ = J.Set(J.Get(ring_52, N.position, ref S[40]), N.y, ref S[41], (0.02d * k_51));
_ = J.Set(J.Get(ring_52, N.rotation, ref S[43]), N.z, ref S[44], k_51);
_ = J.M(sw_50, N.add, ref S[45], ring_52);
} } }
return J.O(L2, c_46, R_47, g_48, sw_50);
})));
_ = J.Set(self, N.patchGeo, ref S[47], (Val)new Three.CircleGeometry(PATCH_R_23, 18d));
_ = J.M(J.Get(self, N.patchGeo, ref S[48]), N.rotateX, ref S[49], ((-Math.PI) / 2d));
_ = J.Set(self, N.wetM, ref S[50], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 6967348d))));
_ = J.Set(self, N.glassM, ref S[51], M_shaders.shiny_9(J.O(L3, 16760944d, 6961680d, 0.1d, 0.2d, true, 0.85d)));
_ = J.Set(self, N.patches, ref S[52], J.A());
stone_35 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L4, 13150328d, true)));
dark_36 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L4, 8018490d, true)));
Val SPOTS_37 = J.A(J.A(0d, (-32d)), J.A(J.X(J.At(M_world.DPITS_44, 1d), ref S[53]), J.Z(J.At(M_world.DPITS_44, 1d), ref S[54])), J.A(J.X(J.At(M_world.DPITS_44, 0d), ref S[55]), J.Z(J.At(M_world.DPITS_44, 0d), ref S[56])));
_ = J.Set(self, N.dials, ref S[87], J.M(SPOTS_37, N.map, ref S[57], J.F2((_5, p5_0, i_55) => { Val lx_53 = J.At(p5_0, 0d);
Val lz_54 = J.At(p5_0, 1d);
Val p_56 = M_world.P_134((Val)("dune"), J.N(lx_53), J.N(lz_54), 0d);
if (J.T(i_55)) { _ = J.Set(p_56, N.y, ref S[59], (J.Yn(p_56, ref S[58]) + 1.2d));
}
Val g_57 = lv_34((Val)new Three.Group());
_ = J.M(J.Get(g_57, N.position, ref S[60]), N.copy, ref S[61], p_56);
Val base_58 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.5d, 1.8d, 1d, 10d), stone_35);
_ = J.Set(J.Get(base_58, N.position, ref S[63]), N.y, ref S[64], 0.5d);
_ = J.M(g_57, N.add, ref S[65], base_58);
Val face_59 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.35d, 1.35d, 0.12d, 24d), dark_36);
_ = J.Set(J.Get(face_59, N.position, ref S[67]), N.y, ref S[68], 1.05d);
_ = J.M(g_57, N.add, ref S[69], face_59);
Val gn_60 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.5d, 1.6d, 3d), stone_35);
_ = J.M(J.Get(gn_60, N.position, ref S[70]), N.set, ref S[71], 0d, 1.6d, 0d);
_ = J.Set(J.Get(gn_60, N.rotation, ref S[73]), N.z, ref S[74], 0.5d);
_ = J.M(g_57, N.add, ref S[75], gn_60);
Val glow_61 = M_fx.glowSprite_24((Val)(16760928d), 0.01d, 0.9d);
_ = J.Set(J.Get(glow_61, N.position, ref S[77]), N.y, ref S[78], 1.8d);
_ = J.M(g_57, N.add, ref S[79], glow_61);
_ = J.M(M_world.colliders_141, N.push, ref S[80], J.O(L5, J.X(p_56, ref S[81]), J.Z(p_56, ref S[82]), 1.6d, (J.Yn(p_56, ref S[83]) + 1.1d)));
return J.O(L6, i_55, p_56, g_57, glow_61, J.M(J.M(p_56, N.clone, ref S[84]), N.setY, ref S[85], (J.Yn(p_56, ref S[86]) + 1.4d)), false, 0d, face_59);
})));
{ Arr t14 = J.It(J.M(J.Get(self, N.dials, ref S[88]), N.slice, ref S[89], 1d)); for (int it14 = 0; it14 < t14.n; it14++) { Val d_62 = t14.a[it14];
{ Val rock_63 = lv_34((Val)new Three.Mesh((Val)new Three.CylinderGeometry(3d, 3.6d, 3d, 9d), stone_35));
_ = J.M(J.M(J.Get(rock_63, N.position, ref S[90]), N.copy, ref S[91], J.Get(d_62, N.pos, ref S[92])), N.setY, ref S[93], (J.Yn(J.Get(d_62, N.pos, ref S[94]), ref S[95]) - 1.5d));
_ = J.M(J.Get(G_29, N.platforms, ref S[96]), N.push, ref S[97], J.O(L7, J.X(J.Get(d_62, N.pos, ref S[98]), ref S[99]), J.Z(J.Get(d_62, N.pos, ref S[100]), ref S[101]), 3d, J.Y(J.Get(d_62, N.pos, ref S[102]), ref S[103]), (J.Yn(J.Get(d_62, N.pos, ref S[104]), ref S[105]) - 3d), true));
} } }
{ Val d_64 = J.At(J.Get(self, N.dials, ref S[106]), 0d);
Val m_65 = lv_34((Val)new Three.Mesh((Val)new Three.SphereGeometry(6d, 18d, 10d, 0d, 6.283d, 0d, 1.45d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L4, 14727288d, true)))));
_ = J.M(J.M(J.Get(m_65, N.position, ref S[107]), N.copy, ref S[108], J.Get(d_64, N.pos, ref S[109])), N.setY, ref S[110], (J.Yn(J.Get(d_64, N.pos, ref S[111]), ref S[112]) - 1.2d));
_ = J.Set(J.Get(m_65, N.scale, ref S[114]), N.y, ref S[115], 0.75d);
_ = J.Set(self, N.mound, ref S[124], J.O(L8, m_65, J.O(L7, J.X(J.Get(d_64, N.pos, ref S[116]), ref S[117]), J.Z(J.Get(d_64, N.pos, ref S[118]), ref S[119]), 5.4d, (J.Yn(J.Get(d_64, N.pos, ref S[120]), ref S[121]) + 3d), (J.Yn(J.Get(d_64, N.pos, ref S[122]), ref S[123]) - 2d), true)));
_ = J.M(J.Get(G_29, N.platforms, ref S[125]), N.push, ref S[126], J.Get(J.Get(self, N.mound, ref S[127]), N.plat, ref S[128]));
}
_ = J.Set(self, N.heart, ref S[129], J.New((Val)M_entities.Heart_88, M_world.P_134((Val)("dune"), 0d, 0d, 0d), s_30, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[130]), N.mat, ref S[131]), N.color, ref S[132]), N.setHex, ref S[133], 16756800d);
Val R_38 = mulberry_28(4040d);
Val cactus_39 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L4, 5933642d, true)));
Val trunk_40 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L4, 9071178d, true)));
Val frond_41 = M_flora.leafMat_17(J.O(L0, 8040522d));
{ double i_66 = 0d;
for (; (i_66 < 30d); i_66++) { { double lx_69 = default(double);
double lz_70 = default(double);
double a_67 = (J.N(J.C(R_38)) * 6.283d);
double dd_68 = (9d + (J.N(J.C(R_38)) * 34d));
lx_69 = (Lib.Cos(a_67) * dd_68);
lz_70 = (Lib.Sin(a_67) * dd_68);
if (((J.T(J.M(M_world.DPITS_44, N.some, ref S[134], J.F1((_6, q_73) => (Val)((Lib.Hypot((lx_69 - J.Xn(q_73, ref S[138])), (lz_70 - J.Zn(q_73, ref S[139]))) < (J.Gn(q_73, N.r, ref S[140]) + 3d)))))) || J.T(J.M(SPOTS_37, N.some, ref S[141], J.F1((_7, p7_0) => { Val x_74 = J.At(p7_0, 0d);
Val z_75 = J.At(p7_0, 1d);
return (Val)((Lib.Hypot((lx_69 - J.N(x_74)), (lz_70 - J.N(z_75))) < 8d)); })))) || ((Math.Abs(lx_69) < 4d) && (lz_70 > 4d)))) { continue;
}
Val p_71 = M_world.P_134((Val)("dune"), lx_69, lz_70, 0d);
Val g_72 = lv_34((Val)new Three.Group());
_ = J.M(J.Get(g_72, N.position, ref S[142]), N.copy, ref S[143], p_71);
if (J.T((i_66 % 3d))) { double h_76 = (1.6d + (J.N(J.C(R_38)) * 1.4d));
Val c_77 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.35d, 0.4d, h_76, 7d), cactus_39);
_ = J.Set(J.Get(c_77, N.position, ref S[145]), N.y, ref S[146], (h_76 / 2d));
_ = J.M(g_72, N.add, ref S[147], c_77);
{ Arr t17 = (kept48 ??= J.It(J.A((-1d), 1d))); for (int it17 = 0; it17 < t17.n; it17++) { Val sd_78 = t17.a[it17];
{ if ((J.N(J.C(R_38)) < 0.7d)) { Val arm_79 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.2d, 0.22d, 0.9d, 6d), cactus_39);
_ = J.M(J.Get(arm_79, N.position, ref S[148]), N.set, ref S[149], (J.N(sd_78) * 0.55d), (h_76 * 0.6d), 0d);
_ = J.M(g_72, N.add, ref S[150], arm_79);
Val el_80 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.2d, 0.2d, 0.6d, 6d), cactus_39);
_ = J.Set(J.Get(el_80, N.rotation, ref S[152]), N.z, ref S[153], (Math.PI / 2d));
_ = J.M(J.Get(el_80, N.position, ref S[154]), N.set, ref S[155], (J.N(sd_78) * 0.35d), (h_76 * 0.45d), 0d);
_ = J.M(g_72, N.add, ref S[156], el_80);
}
} } }
_ = J.M(M_world.colliders_141, N.push, ref S[157], J.O(L5, J.X(p_71, ref S[158]), J.Z(p_71, ref S[159]), 0.5d, (J.Yn(p_71, ref S[160]) + h_76)));
} else { double h_81 = (5d + (J.N(J.C(R_38)) * 3d));
Val t_82 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.22d, 0.35d, h_81, 6d), trunk_40);
_ = J.Set(J.Get(t_82, N.position, ref S[162]), N.y, ref S[163], (h_81 / 2d));
_ = J.Set(J.Get(t_82, N.rotation, ref S[165]), N.z, ref S[166], ((J.N(J.C(R_38)) - 0.5d) * 0.3d));
_ = J.M(g_72, N.add, ref S[167], t_82);
{ double k_83 = 0d;
for (; (k_83 < 11d); k_83++) { { Val f_84 = (Val)new Three.Mesh(M_flora.frondGeo_33(), frond_41);
_ = J.M(J.Get(f_84, N.position, ref S[168]), N.set, ref S[169], (((-Lib.Sin(J.Zn(J.Get(t_82, N.rotation, ref S[170]), ref S[171]))) * h_81) / 2d), ((h_81 * (0.5d + (Lib.Cos(J.Zn(J.Get(t_82, N.rotation, ref S[172]), ref S[173])) / 2d))) - 0.1d), 0d);
_ = J.M(J.Get(f_84, N.rotation, ref S[174]), N.set, ref S[175], ((k_83 < 7d) ? 0.95d : 0.45d), (((k_83 / 7d) * 6.283d) + ((k_83 > 6d) ? 0.5d : 0d)), 0d, "YXZ");
_ = J.Set(f_84, N.castShadow, ref S[176], true);
_ = J.M(g_72, N.add, ref S[177], f_84);
} } }
_ = J.M(M_world.colliders_141, N.push, ref S[178], J.O(L5, J.X(p_71, ref S[179]), J.Z(p_71, ref S[180]), 0.4d, (J.Yn(p_71, ref S[181]) + h_81)));
}
} } }
{ Val Q_85 = J.Get(G_29, N.quests, ref S[182]);
Val pit_86 = J.At(J.Get(self, N.pits, ref S[183]), 2d);
Val p_87 = J.M(J.M(J.Get(pit_86, N.c, ref S[184]), N.clone, ref S[185]), N.add, ref S[186], (Val)new Three.Vector3((J.N(J.Get(pit_86, N.R, ref S[187])) * 0.55d), 0.6d, 0d));
Val m_88 = lv_34((Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.9d, 1.1d, 1d, 8d), stone_35));
_ = J.M(J.M(J.Get(m_88, N.position, ref S[188]), N.copy, ref S[189], p_87), N.setY, ref S[190], (J.Yn(p_87, ref S[191]) - 0.5d));
_ = J.M(J.Get(G_29, N.platforms, ref S[192]), N.push, ref S[193], J.O(L7, J.X(p_87, ref S[194]), J.Z(p_87, ref S[195]), 0.9d, J.Y(p_87, ref S[196]), (J.Yn(p_87, ref S[197]) - 0.4d), true));
_ = J.SetK(J.Get(Q_85, N.blossoms, ref S[202]), "dune-sink", J.New((Val)M_quests.Blossom_17, "dune-sink", "dune", J.M(J.M(p_87, N.clone, ref S[199]), N.setY, ref S[200], (J.Yn(p_87, ref S[201]) + 1.3d)), s_30));
_ = J.M(J.Get(Q_85, N.summits, ref S[203]), N.push, ref S[204], J.New((Val)M_quests.Summit_26, "dune-sink", p_87, 1d));
_ = J.Set(Q_85, N.all, ref S[206], Lib.Object_values(J.Get(Q_85, N.blossoms, ref S[205])));
}
Val foes_42 = J.M(J.A(J.A((-12d), 22d, 0d), J.A(14d, 24d, 0d), J.A((-34d), (-16d), 0d), J.A(10d, (-24d), 0d), J.A((-20d), (-30d), 1d), J.A(34d, 16d, 1d)), N.map, ref S[207], J.F1((_8, p8_0) => { Val x_89 = J.At(p8_0, 0d);
Val z_90 = J.At(p8_0, 1d);
Val k_91 = J.At(p8_0, 2d);
Val g_92 = (J.T(k_91) ? J.New((Val)M_entities.Gloomshell_75, M_world.P_134((Val)("dune"), J.N(x_89), J.N(z_90), 0d), s_30, "dune") : J.New((Val)M_entities.Gloomling_70, M_world.P_134((Val)("dune"), J.N(x_89), J.N(z_90), 0d), s_30, "dune"));
_ = J.Set(J.Get(J.Get(g_92, N.obj, ref S[210]), N.userData, ref S[211]), N.level, ref S[212], "dune");
return g_92;
}));
_ = J.MN(J.Get(G_29, N.gloomlings, ref S[213]), N.push, ref S[214], J.A0().AddAll(foes_42));
_ = J.Set(self, N.sink, ref S[215], 0d);
_ = J.Set(self, N.safe, ref S[216], Val.Null);
_ = J.Set(self, N.t, ref S[217], 0d);
return default(Val);
}
public static Val Dune_27_lights(Val self) { return J.Get(self, N.dials, ref S[218]);
}
public static Val Dune_27_restore(Val self) { Val D_93 = default(Val);
D_93 = J.Get(J.Get(J.Get(self, N.G, ref S[219]), N.state, ref S[220]), N.dune, ref S[221]);
{ Arr t23 = J.It(J.Get(D_93, N.glass, ref S[222])); for (int it23 = 0; it23 < t23.n; it23++) { Val x_94 = J.At(t23.a[it23], 0d);
Val z_95 = J.At(t23.a[it23], 1d);
{ _ = J.M(self, N.addPatch, ref S[223], x_94, z_95, true, true);
} } }
_ = J.M(self, N.setMound, ref S[224], J.Get(D_93, N.mound, ref S[225]), true);
_ = J.M(J.Get(self, N.dials, ref S[226]), N.forEach, ref S[227], J.F2((_11, d_96, i_97) => { if (J.T(J.GetK(J.Get(D_93, N.dials, ref S[228]), i_97))) { _ = J.M(self, N.wake, ref S[229], d_96, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[230]), N.setProgress, ref S[231], J.Len(J.M(J.Get(D_93, N.dials, ref S[232]), N.filter, ref S[233], Lib.g_Boolean)));
return default(Val);
}
public static Val Dune_27_setMound(Val self, Val n_98, Val quiet_99) { Val m_100 = J.Get(self, N.mound, ref S[234]);
double k_101 = Lib.Max(0d, (1d - (J.N(n_98) / 3d)));
_ = J.M(J.Get(J.Get(m_100, N.m, ref S[235]), N.scale, ref S[236]), N.set, ref S[237], k_101, (0.75d * k_101), k_101);
_ = J.Set(J.Get(m_100, N.m, ref S[239]), N.visible, ref S[240], (k_101 > 0d));
_ = J.Set(J.Get(m_100, N.plat, ref S[245]), N.top, ref S[246], (J.Yn(J.Get(J.At(J.Get(self, N.dials, ref S[242]), 0d), N.pos, ref S[243]), ref S[244]) + (3d * k_101)));
_ = J.Set(J.Get(m_100, N.plat, ref S[248]), N.r, ref S[249], (5.4d * k_101));
if ((k_101 <= 0d)) { double i_102 = J.N(J.M(J.Get(J.Get(self, N.G, ref S[250]), N.platforms, ref S[251]), N.indexOf, ref S[252], J.Get(m_100, N.plat, ref S[253])));
if ((i_102 >= 0d)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[254]), N.platforms, ref S[255]), N.splice, ref S[256], i_102, 1d);
}
if (!J.T(quiet_99)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[257]), N.ui, ref S[258]), N.hint, ref S[259], "The dune is gone. A sundial was asleep under it.", 6d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
}
}
return default(Val);
}
public static Val Dune_27_pitAt(Val self, Val x_103, Val z_104) { return (J.T(out Val t27, J.M(J.Get(self, N.pits, ref S[260]), N.find, ref S[261], J.F1((_14, p_105) => (Val)((Lib.Hypot((J.N(x_103) - J.Xn(J.Get(p_105, N.c, ref S[267]), ref S[268])), (J.N(z_104) - J.Zn(J.Get(p_105, N.c, ref S[269]), ref S[270]))) < J.N(J.Get(p_105, N.R, ref S[271]))))))) ? t27 : Val.Null);
}
public static Val Dune_27_firmAt(Val self, Val x_106, Val z_107) { return J.M(J.Get(self, N.patches, ref S[272]), N.some, ref S[273], J.F1((_16, q_108) => (Val)((Lib.Hypot((J.N(x_106) - J.Xn(q_108, ref S[276])), (J.N(z_107) - J.Zn(q_108, ref S[277]))) < PATCH_R_23))));
}
public static Val Dune_27_addPatch(Val self, Val x_109, Val z_110, Val glass_111, Val quiet_112) { Val pit_113 = J.M(self, N.pitAt, ref S[278], x_109, z_110);
if (!J.T(pit_113)) { return Val.Null;
}
Val q_114 = J.M(J.Get(self, N.patches, ref S[279]), N.find, ref S[280], J.F1((_18, o_115) => (Val)((Lib.Hypot((J.N(x_109) - J.Xn(o_115, ref S[283])), (J.N(z_110) - J.Zn(o_115, ref S[284]))) < (PATCH_R_23 * 0.6d)))));
if (!J.T(q_114)) { Val m_116 = (Val)new Three.Mesh(J.Get(self, N.patchGeo, ref S[285]), (J.T(glass_111) ? J.Get(self, N.glassM, ref S[286]) : J.Get(self, N.wetM, ref S[287])));
_ = J.M(J.Get(m_116, N.position, ref S[288]), N.set, ref S[289], x_109, (J.Yn(J.Get(pit_113, N.c, ref S[290]), ref S[291]) + 0.1d), z_110);
_ = J.Set(J.Get(m_116, N.userData, ref S[293]), N.level, ref S[294], "dune");
_ = J.M(J.Get(J.Get(self, N.G, ref S[295]), N.scene, ref S[296]), N.add, ref S[297], m_116);
if (!J.T(quiet_112)) { _ = M_levels.placeNew_13(m_116);
}
_ = (q_114 = J.O(L9, x_109, z_110, m_116, WET_SECS_24, glass_111));
_ = J.M(J.Get(self, N.patches, ref S[298]), N.push, ref S[299], q_114);
} else { _ = J.Set(q_114, N.t, ref S[300], WET_SECS_24);
}
if ((J.T(glass_111) && !J.T(J.Get(q_114, N.glass, ref S[301])))) { _ = J.Set(q_114, N.glass, ref S[302], true);
_ = J.Set(J.Get(q_114, N.m, ref S[305]), N.material, ref S[306], J.Get(self, N.glassM, ref S[304]));
}
return q_114;
}
public static Val Dune_27_wake(Val self, Val d_117, Val quiet_118) { Val G_119 = J.Get(self, N.G, ref S[307]);
Val D_120 = J.Get(J.Get(G_119, N.state, ref S[308]), N.dune, ref S[309]);
_ = J.Set(d_117, N.lit, ref S[310], true);
_ = J.Set(d_117, N.radius, ref S[311], 15d);
_ = J.Set(J.Get(d_117, N.face, ref S[313]), N.material, ref S[314], (Val)new Three.MeshBasicMaterial(J.O(L0, 16765056d)));
_ = J.SetK(J.Get(D_120, N.dials, ref S[317]), J.Get(d_117, N.i, ref S[316]), 1d);
if (J.T(quiet_118)) { return default(Val);
}
double n_121 = J.Len(J.M(J.Get(D_120, N.dials, ref S[318]), N.filter, ref S[319], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[320]), N.setProgress, ref S[321], n_121);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_input.rumble_8(0.7d, 0.6d, 300d);
_ = M_fx.burst_22(J.Get(d_117, N.top, ref S[322]), J.O(L10, 60d, 16760928d, 7d, 1d, 0.5d, 3d));
if ((n_121 < 3d)) { _ = J.M(J.Get(G_119, N.ui, ref S[323]), N.banner, ref S[324], "a sundial wakes", string.Concat(J.S(n_121), " of 3"), "Its shadow points to the heart");
_ = J.M(J.Get(G_119, N.ui, ref S[325]), N.objective, ref S[326], string.Concat("Wake the three sundials of Dunereach &nbsp; ", J.S(n_121), " / 3"), 9d);
} else { _ = J.M(J.Get(G_119, N.ui, ref S[327]), N.banner, ref S[328], "all three wake", "The Dune Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_119, N.ui, ref S[329]), N.objective, ref S[330], "Wake the Dune Heart", 14d);
}
_ = J.M(G_119, N.save, ref S[331]);
return default(Val);
}
public static Val Dune_27_waterAt(Val self, Val pos_122, Val r_123) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[332]), N.level, ref S[333]), (Val)("dune"))) { return (Val)(false);
}
Val pit_124 = J.M(self, N.pitAt, ref S[334], J.X(pos_122, ref S[335]), J.Z(pos_122, ref S[336]));
if ((!J.T(pit_124) || (J.Yn(pos_122, ref S[340]) > (J.Yn(J.Get(pit_124, N.c, ref S[341]), ref S[342]) + 2.5d)))) { return (Val)(false);
}
Val q_125 = J.M(self, N.addPatch, ref S[343], J.X(pos_122, ref S[344]), J.Z(pos_122, ref S[345]), false);
if (J.T(q_125)) { _ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_fx.burst_22(J.M(v3_22, N.set, ref S[346], J.X(pos_122, ref S[347]), (J.Yn(J.Get(pit_124, N.c, ref S[348]), ref S[349]) + 0.3d), J.Z(pos_122, ref S[350])), J.O(L10, 20d, 10518624d, 3d, 0.6d, 0.4d, 1d));
_ = J.M(J.Get(self, N.G, ref S[351]), N.hintOnce, ref S[352], "dune-wet", "Wet sand holds your weight, for a while. Fire bakes it into glass.", 6d);
}
return (Val)(!!J.T(q_125));
}
public static Val Dune_27_fireAt(Val self, Val pos_126, Val r_127) { Val G_128 = J.Get(self, N.G, ref S[353]);
if (!J.Eq(J.Get(G_128, N.level, ref S[354]), (Val)("dune"))) { return (Val)(false);
}
bool hit_129 = false;
{ Arr t34 = J.It(J.Get(self, N.dials, ref S[355])); for (int it34 = 0; it34 < t34.n; it34++) { Val d_130 = t34.a[it34];
{ if (((!J.T(J.Get(d_130, N.lit, ref S[356])) && (J.N(J.M(J.Get(d_130, N.top, ref S[359]), N.distanceTo, ref S[360], pos_126)) < J.N(J.Add(r_127, (Val)(1.6d))))) && !(J.Eq(J.Get(d_130, N.i, ref S[361]), (Val)(0d)) && (J.N(J.Get(J.Get(J.Get(G_128, N.state, ref S[365]), N.dune, ref S[366]), N.mound, ref S[367])) < 3d)))) { _ = J.M(self, N.wake, ref S[368], d_130);
_ = (hit_129 = true);
}
} } }
{ Arr t35 = J.It(J.Get(self, N.patches, ref S[369])); for (int it35 = 0; it35 < t35.n; it35++) { Val q_131 = t35.a[it35];
{ if (((!J.T(J.Get(q_131, N.glass, ref S[370])) && (Lib.Hypot((J.Xn(pos_126, ref S[375]) - J.Xn(q_131, ref S[376])), (J.Zn(pos_126, ref S[377]) - J.Zn(q_131, ref S[378]))) < (PATCH_R_23 + (J.N(r_127) * 0.5d)))) && (J.Yn(pos_126, ref S[381]) < (J.Gn(self, N.cy, ref S[382]) + 6d)))) { _ = J.Set(q_131, N.glass, ref S[383], true);
_ = J.Set(J.Get(q_131, N.m, ref S[386]), N.material, ref S[387], J.Get(self, N.glassM, ref S[385]));
_ = M_audio.sfx_20((Val)("ice"), 1d);
_ = M_fx.burst_22(J.M(v3_22, N.set, ref S[388], J.X(q_131, ref S[389]), (J.Yn(J.Get(J.Get(q_131, N.m, ref S[390]), N.position, ref S[391]), ref S[392]) + 0.2d), J.Z(q_131, ref S[393])), J.O(L10, 30d, 16760944d, 4d, 0.7d, 0.45d, 2d));
Val D_132 = J.Get(J.Get(G_128, N.state, ref S[394]), N.dune, ref S[395]);
if ((J.Len(J.Get(D_132, N.glass, ref S[397])) < MAX_GLASS_26)) { _ = J.M(J.Get(D_132, N.glass, ref S[398]), N.push, ref S[399], J.A(J.N(J.M(J.X(q_131, ref S[400]), N.toFixed, ref S[401], 2d)), J.N(J.M(J.Z(q_131, ref S[402]), N.toFixed, ref S[403], 2d))));
}
_ = J.M(G_128, N.hintOnce, ref S[404], "dune-glass", "Glass! It will not sink again.", 5d);
_ = J.M(G_128, N.save, ref S[405]);
_ = (hit_129 = true);
}
} } }
return (Val)(hit_129);
}
public static Val Dune_27_gust(Val self, Val pl_133, Val f_134) { Val G_135 = J.Get(self, N.G, ref S[406]);
if (!J.Eq(J.Get(G_135, N.level, ref S[407]), (Val)("dune"))) { return default(Val);
}
Val D_136 = J.Get(J.Get(G_135, N.state, ref S[408]), N.dune, ref S[409]);
Val m_137 = J.Get(self, N.mound, ref S[410]);
if ((J.N(J.Get(D_136, N.mound, ref S[412])) >= 3d)) { return default(Val);
}
Val c_138 = J.Get(J.At(J.Get(self, N.dials, ref S[413]), 0d), N.pos, ref S[414]);
double dx_139 = (J.Xn(c_138, ref S[415]) - J.Xn(J.Get(pl_133, N.pos, ref S[416]), ref S[417]));
double dz_140 = (J.Zn(c_138, ref S[418]) - J.Zn(J.Get(pl_133, N.pos, ref S[419]), ref S[420]));
double d_141 = (J.T(out double t37, Lib.Hypot(dx_139, dz_140)) ? t37 : 1d);
if (((d_141 < 14d) && ((((dx_139 * J.Xn(f_134, ref S[423])) + (dz_140 * J.Zn(f_134, ref S[424]))) / d_141) > 0.5d))) { _ = (J.N(J.Set(D_136, N.mound, ref S[426], J.N(J.Get(D_136, N.mound, ref S[425])) + 1d)) - 1d);
_ = J.M(self, N.setMound, ref S[427], J.Get(D_136, N.mound, ref S[428]));
_ = M_audio.sfx_20((Val)("gust"), 1d);
_ = M_fx.burst_22(J.M(J.M(v3_22, N.copy, ref S[429], c_138), N.setY, ref S[430], (J.Yn(c_138, ref S[431]) + 2d)), J.O(L10, 60d, 14729344d, 8d, 1.2d, 0.6d, 2d));
_ = J.M(G_135, N.save, ref S[432]);
}
return default(Val);
}
public static Val Dune_27_targets(Val self, Val consider_142, Val wantFire_143, Val wantWater_144) { Val G_145 = J.Get(self, N.G, ref S[433]);
if (!J.Eq(J.Get(G_145, N.level, ref S[434]), (Val)("dune"))) { return default(Val);
}
if (J.T(wantFire_143)) { { Arr t38 = J.It(J.Get(self, N.dials, ref S[435])); for (int it38 = 0; it38 < t38.n; it38++) { Val d_146 = t38.a[it38];
{ if ((!J.T(J.Get(d_146, N.lit, ref S[436])) && !(J.Eq(J.Get(d_146, N.i, ref S[437]), (Val)(0d)) && (J.N(J.Get(J.Get(J.Get(G_145, N.state, ref S[441]), N.dune, ref S[442]), N.mound, ref S[443])) < 3d)))) { _ = J.C(consider_142, J.Get(d_146, N.top, ref S[444]), 0.15d);
}
} } }
}
return default(Val);
}
public static Val Dune_27_solidHit(Val self) { return (Val)(false);
}
public static Val Dune_27_interact(Val self) { return Val.Null;
}
public static Val Dune_27_update(Val self, Val dt_147) { Val G_148 = J.Get(self, N.G, ref S[445]);
_ = J.Set(self, N.t, ref S[447], J.Add(J.Get(self, N.t, ref S[446]), dt_147));
if (!J.Eq(J.Get(G_148, N.level, ref S[448]), (Val)("dune"))) { _ = J.Set(G_148, N.sandMul, ref S[449], 1d);
return default(Val);
}
Val pl_149 = J.Get(G_148, N.player, ref S[450]);
Val p_150 = J.Get(pl_149, N.pos, ref S[451]);
{ Arr t39 = J.It(J.Get(self, N.pits, ref S[452])); for (int it39 = 0; it39 < t39.n; it39++) { Val pit_153 = t39.a[it39];
{ _ = J.Set(J.Tmp(out Val t40, J.Get(J.Get(pit_153, N.sw, ref S[453]), N.rotation, ref S[454])), N.y, ref S[456], (J.Yn(t40, ref S[455]) + (J.N(dt_147) * 0.4d)));
} } }
{ double i_154 = (J.Len(J.Get(self, N.patches, ref S[457])) - 1d);
for (; (i_154 >= 0d); i_154--) { { Val q_155 = J.At(J.Get(self, N.patches, ref S[458]), i_154);
if (J.T(J.Get(q_155, N.glass, ref S[459]))) { continue;
}
_ = J.Set(q_155, N.t, ref S[461], (J.N(J.Get(q_155, N.t, ref S[460])) - J.N(dt_147)));
_ = J.Set(J.Get(J.Get(q_155, N.m, ref S[464]), N.material, ref S[465]), N.opacity, ref S[466], 1d);
if ((J.N(J.Get(q_155, N.t, ref S[468])) <= 0d)) { _ = J.M(J.Get(G_148, N.scene, ref S[469]), N.remove, ref S[470], J.Get(q_155, N.m, ref S[471]));
_ = J.M(J.Get(self, N.patches, ref S[472]), N.splice, ref S[473], i_154, 1d);
} else { _ = J.M(J.Get(J.Get(q_155, N.m, ref S[474]), N.scale, ref S[475]), N.setScalar, ref S[476], ((J.N(J.Get(q_155, N.t, ref S[478])) < 2d) ? (0.6d + (J.N(J.Get(q_155, N.t, ref S[479])) * 0.2d)) : 1d));
}
} } }
{ Arr t42 = J.It(J.Get(self, N.dials, ref S[480])); for (int it42 = 0; it42 < t42.n; it42++) { Val d_156 = t42.a[it42];
{ _ = J.M(J.Get(J.Get(d_156, N.glow, ref S[481]), N.scale, ref S[482]), N.setScalar, ref S[483], (J.T(J.Get(d_156, N.lit, ref S[484])) ? (4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[485])) * 3d)) * 0.3d)) : 0.01d));
} } }
Val pit_151 = J.M(self, N.pitAt, ref S[486], J.X(p_150, ref S[487]), J.Z(p_150, ref S[488]));
Val inSand_152 = (J.T(out Val t43, (J.T(out Val t44, (J.T(out Val t45, pit_151) ? (Val)(!J.T(J.Get(pl_149, N.standingOn, ref S[489]))) : t45)) ? (Val)((J.Yn(p_150, ref S[493]) < (J.Yn(J.Get(pit_151, N.c, ref S[494]), ref S[495]) + 0.4d))) : t44)) ? (Val)(!J.T(J.M(self, N.firmAt, ref S[496], J.X(p_150, ref S[497]), J.Z(p_150, ref S[498])))) : t43);
if (J.T(inSand_152)) { _ = J.Set(G_148, N.sandMul, ref S[501], (J.T((J.NN(out Val t46, J.Get(G_148, N.charms, ref S[499])) ? J.M(t46, N.on, ref S[500], "scarab") : default(Val))) ? 0.8d : 0.35d));
_ = J.Set(self, N.sink, ref S[503], J.Add(J.Get(self, N.sink, ref S[502]), dt_147));
if ((Lib.Random() < (J.N(dt_147) * 20d))) { _ = M_fx.spawn_19(J.M(v3_22, N.set, ref S[504], (J.Xn(p_150, ref S[505]) + (Lib.Random() - 0.5d)), (J.Yn(J.Get(pit_151, N.c, ref S[506]), ref S[507]) + 0.2d), (J.Zn(p_150, ref S[508]) + (Lib.Random() - 0.5d))), J.O(L11, 0d, 1d, 0d), J.O(L12, 13148272d, 0.5d, 0.35d));
}
_ = J.M(G_148, N.hintOnce, ref S[509], "dune-sink", "Quicksand! Get out, or firm it with water.", 5d);
if ((J.N(J.Get(self, N.sink, ref S[511])) > SINK_SECS_25)) { _ = J.Set(self, N.sink, ref S[512], 0d);
_ = J.M(pl_149, N.hurt, ref S[513], p_150, G_148);
Val dest_157 = (J.T(out Val t47, J.Get(self, N.safe, ref S[514])) ? t47 : M_world.P_134((Val)("dune"), 0d, 36d, 0d));
_ = J.M(pl_149, N.teleport, ref S[515], J.M(J.M(dest_157, N.clone, ref S[516]), N.setY, ref S[517], (J.Yn(dest_157, ref S[518]) + 0.3d)));
_ = J.M(J.Get(pl_149, N.vel, ref S[519]), N.set, ref S[520], 0d, 0d, 0d);
_ = J.M(J.Get(G_148, N.ui, ref S[521]), N.flash, ref S[522], 0.4d, "#e0c080");
if (J.NN(out Val t48, J.Get(G_148, N.snapCamera, ref S[523]))) { _ = J.CS(t48, G_148); }
_ = M_audio.sfx_20((Val)("fall"), 1d);
}
} else { _ = J.Set(G_148, N.sandMul, ref S[524], 1d);
_ = J.Set(self, N.sink, ref S[526], Lib.Max(0d, (J.N(J.Get(self, N.sink, ref S[525])) - (J.N(dt_147) * 2d))));
if (((J.T(J.Get(pl_149, N.grounded, ref S[527])) && !J.T(pit_151)) && !J.T(J.Get(pl_149, N.standingOn, ref S[528])))) { _ = J.M(J.Set(self, N.safe, ref S[530], (J.T(out Val t49, J.Get(self, N.safe, ref S[529])) ? t49 : (Val)new Three.Vector3())), N.copy, ref S[531], p_150);
}
}
if ((Lib.Random() < (J.N(dt_147) * 4d))) { _ = M_fx.spawn_19(J.M(v3_22, N.set, ref S[532], (J.Xn(p_150, ref S[533]) + ((Lib.Random() - 0.5d) * 30d)), ((J.Yn(p_150, ref S[534]) + 0.3d) + (Lib.Random() * 2d)), (J.Zn(p_150, ref S[535]) + ((Lib.Random() - 0.5d) * 30d))), J.O(L11, 2.5d, 0.1d, 0.4d), J.O(L13, 15255696d, 2d, 0.2d, 0d));
}
return default(Val);
}
public static Val mulberry_28(double seed_158) { double a_159 = default(double);
a_159 = (double)((uint)J.I(seed_158) >> (J.I(0d) & 31));
return J.F0((_28) => { _ = (a_159 = (double)(J.I((a_159 + 1831565813d)) | J.I(0d)));
double t_160 = Lib.Imul((double)(J.I(a_159) ^ J.I((double)((uint)J.I(a_159) >> (J.I(15d) & 31)))), (double)(J.I(1d) | J.I(a_159)));
_ = (t_160 = (double)(J.I((t_160 + Lib.Imul((double)(J.I(t_160) ^ J.I((double)((uint)J.I(t_160) >> (J.I(7d) & 31)))), (double)(J.I(61d) | J.I(t_160))))) ^ J.I(t_160)));
return (Val)(((double)((uint)J.I((double)(J.I(t_160) ^ J.I((double)((uint)J.I(t_160) >> (J.I(14d) & 31))))) >> (J.I(0d) & 31)) / 4294967296d));
});
}
}
}

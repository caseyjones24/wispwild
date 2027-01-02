// Written by unity/tools/translate from src/cinder.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_cinder {
static readonly Site[] S = new Site[588];
static readonly Lit L0 = new Lit(N.x, N.z, N.y, N.cool, N.isle, N.rot);
static readonly Lit L1 = new Lit(N.map, N.color, N.fog);
static readonly Lit L2 = new Lit(N.color, N.flatShading);
static readonly Lit L3 = new Lit(N.color);
static readonly Lit L4 = new Lit(N.map, N.color, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L6 = new Lit(N.i, N.pos, N.top, N.throat, N.glow, N.plug, N.puffs, N.quench, N.capped);
static readonly Lit L7 = new Lit(N.color, N.emissive, N.flatShading);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L9 = new Lit(N.x, N.y, N.z);
static readonly Lit L10 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L11 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L12 = new Lit(N.color, N.life, N.size, N.gravity);
public static Val v3_18;
public static Val m4_19;
public static Val q4_20;
public static Val sc3_21;
public static Val up_22;
public static Val HOT_23;
public static Val WARN_24;
public static Val COOL_25;
public static double COOL_SECS_26;
public static double SCORCH_27;
public static Val VENTS_28;
public static readonly Cls Cinder_31 = new Cls("Cinder");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_18 = default(Val); m4_19 = default(Val); q4_20 = default(Val); sc3_21 = default(Val); up_22 = default(Val); HOT_23 = default(Val); WARN_24 = default(Val); COOL_25 = default(Val); COOL_SECS_26 = default(double); SCORCH_27 = default(double); VENTS_28 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_cisles.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_quests.Init();
Main();
}
static Val Main() { Val self = default(Val);
v3_18 = (Val)new Three.Vector3();
m4_19 = (Val)new Three.Matrix4();
q4_20 = (Val)new Three.Quaternion();
sc3_21 = (Val)new Three.Vector3();
up_22 = (Val)new Three.Vector3(0d, 1d, 0d);
HOT_23 = (Val)new Three.Color(1.9d, 0.75d, 0.22d);
WARN_24 = (Val)new Three.Color(1.2d, 0.35d, 0.15d);
COOL_25 = (Val)new Three.Color(0.2d, 0.17d, 0.24d);
COOL_SECS_26 = 18d;
SCORCH_27 = 2.4d;
VENTS_28 = J.A(J.A((-26d), (-14d)), J.A(26d, (-14d)), J.A(0d, (-32d)));
Cinder_31.Setup(default(Val));
Cinder_31.ctor = (Fn)J.F1(Cinder_31_ctor).o;
Cinder_31.Method(N.setCell, J.F1(Cinder_31_setCell));
Cinder_31.Method(N.cellsNear, J.F3(Cinder_31_cellsNear));
Cinder_31.Method(N.restore, J.F0(Cinder_31_restore));
Cinder_31.Method(N.waterAt, J.F2(Cinder_31_waterAt));
Cinder_31.Method(N.fireAt, J.F2(Cinder_31_fireAt));
Cinder_31.Method(N.targets, J.F3(Cinder_31_targets));
Cinder_31.Method(N.solidHit, J.F1(Cinder_31_solidHit));
Cinder_31.Method(N.goal, J.F0(Cinder_31_goal));
Cinder_31.Method(N.cap, J.F2(Cinder_31_cap));
Cinder_31.Method(N.interact, J.F0(Cinder_31_interact));
Cinder_31.Method(N.update, J.F1(Cinder_31_update));
return default(Val);
}
public static Val Cinder_31_ctor(Val self, Val G_42) { Val s_43 = default(Val);
Val S_47 = default(Val);
Val basalt_53 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_42);
s_43 = J.Get(G_42, N.scene, ref S[1]);
Val Q_44 = J.Get(G_42, N.quests, ref S[2]);
Val st_45 = J.Get(G_42, N.state, ref S[3]);
_ = J.Set(st_45, N.cinder, ref S[5], (J.T(out Val t1, J.Get(st_45, N.cinder, ref S[4])) ? t1 : (Val)J.O0()));
Val C_46 = J.Get(st_45, N.cinder, ref S[6]);
_ = J.Set(C_46, N.vents, ref S[8], (J.T(out Val t2, J.Get(C_46, N.vents, ref S[7])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(self, N.isl, ref S[11], J.M(M_world.ISLANDS_128, N.find, ref S[9], J.F1((_2, i_54) => (Val)(J.Eq(J.Get(i_54, N.id, ref S[10]), (Val)("cinder"))))));
_ = J.Set(self, N.cells, ref S[12], J.A());
_ = J.Set(self, N.grid, ref S[13], Lib.New_Map());
_ = J.Set(self, N.vents, ref S[14], J.A());
_ = J.Set(self, N.seen, ref S[15], Lib.New_WeakSet());
S_47 = J.Get(J.Get(self, N.isl, ref S[16]), N.S, ref S[17]);
bool inLava_48(double lx_55, double lz_56) { if (((Math.Abs((lz_56 - 21d)) < 2.2d) && (Math.Abs(lx_55) < 30d))) { return true;
}
{ Arr t3 = J.It(VENTS_28); for (int it3 = 0; it3 < t3.n; it3++) { Val vx_57 = J.At(t3.a[it3], 0d);
Val vz_58 = J.At(t3.a[it3], 1d);
{ double d_59 = (Lib.Hypot((lx_55 - J.N(vx_57)), (lz_56 - J.N(vz_58))) * J.N(S_47));
if (((d_59 > 4.2d) && (d_59 < 7.4d))) { return true;
}
} } }
return false;
}
double d_49 = 1.6d;
Val rows_50 = J.A();
{ Arr t4 = J.It(M_world.CINDER_ISLES_34); for (int it4 = 0; it4 < t4.n; it4++) { Val id_60 = t4.a[it4];
{ Val IS_62 = default(Val);
Val I_61 = J.M(M_world.ISLANDS_128, N.find, ref S[18], J.F1((_4, i_64) => (Val)(J.Eq(J.Get(i_64, N.id, ref S[19]), id_60))));
IS_62 = (J.T(out Val t5, J.Get(I_61, N.S, ref S[20])) ? t5 : (Val)(1d));
Val test_63 = (J.Eq(id_60, (Val)("cinder")) ? J.F2((_5, wx_65, wz_66) => (Val)(inLava_48((J.N(wx_65) / J.N(IS_62)), (J.N(wz_66) / J.N(IS_62))))) : J.F2((_6, wx_67, wz_68) => M_cisles.lavaAt_41(id_60, wx_67, wz_68)));
{ double wz_69 = ((-J.N(J.Get(I_61, N.R, ref S[21]))) * J.N(IS_62));
for (; (wz_69 <= (J.N(J.Get(I_61, N.R, ref S[23])) * J.N(IS_62))); _ = (wz_69 += (d_49 * 0.866d))) { { double row_70 = Lib.Round((wz_69 / (d_49 * 0.866d)));
{ double wx_71 = (((-J.N(J.Get(I_61, N.R, ref S[24]))) * J.N(IS_62)) + (J.T((double)(J.I(row_70) & J.I(1d))) ? (d_49 / 2d) : 0d));
for (; (wx_71 <= (J.N(J.Get(I_61, N.R, ref S[26])) * J.N(IS_62))); _ = (wx_71 += d_49)) { { if (!J.T(J.C(test_63, wx_71, wz_69))) { continue;
}
double x_72 = (J.Gn(I_61, N.cx, ref S[27]) + wx_71);
Val z_73 = J.Add(J.Get(I_61, N.cz, ref S[28]), (Val)(wz_69));
double y_74 = M_world.groundAt_145(x_72, J.N(z_73), (J.Gn(I_61, N.cy, ref S[29]) + 20d));
if ((y_74 == (-double.PositiveInfinity))) { continue;
}
_ = J.M(rows_50, N.push, ref S[30], J.O(L0, x_72, z_73, y_74, 0d, id_60, (Math.Abs(Lib.Sin(((x_72 * 12.9d) + (J.N(z_73) * 78.2d)))) * 6d)));
} } }
} } }
} } }
Val geo_51 = (Val)new Three.CylinderGeometry(0.94d, 0.94d, 1d, 6d);
_ = J.M(geo_51, N.translate, ref S[31], 0d, 0.5d, 0d);
_ = J.Set(self, N.tex, ref S[32], lavaTexture_30());
Val mat_52 = (Val)new Three.MeshBasicMaterial(J.O(L1, J.Get(self, N.tex, ref S[33]), 16777215d, true));
_ = J.Set(self, N.lava, ref S[34], (Val)new Three.InstancedMesh(geo_51, mat_52, J.Len(rows_50)));
_ = J.Set(J.Get(J.Get(self, N.lava, ref S[37]), N.userData, ref S[38]), N.global, ref S[39], true);
_ = J.Set(J.Get(self, N.lava, ref S[41]), N.frustumCulled, ref S[42], false);
_ = J.M(rows_50, N.forEach, ref S[43], J.F2((_7, c_75, i_76) => { _ = J.Set(c_75, N.i, ref S[44], i_76);
_ = J.M(J.Get(self, N.cells, ref S[45]), N.push, ref S[46], c_75);
string k_77 = string.Concat(J.S(Math.Floor((J.Xn(c_75, ref S[47]) / 2d))), ",", J.S(Math.Floor((J.Zn(c_75, ref S[48]) / 2d))));
_ = J.M((J.T(out Val t8, J.M(J.Get(self, N.grid, ref S[49]), N.get, ref S[50], k_77)) ? t8 : J.M(J.M(J.Get(self, N.grid, ref S[51]), N.set, ref S[52], k_77, J.A()), N.get, ref S[53], k_77)), N.push, ref S[54], c_75);
_ = J.M(self, N.setCell, ref S[55], c_75);
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.lava, ref S[58]), N.instanceMatrix, ref S[59]), N.needsUpdate, ref S[60], true);
_ = J.Set(J.Get(J.Get(self, N.lava, ref S[63]), N.instanceColor, ref S[64]), N.needsUpdate, ref S[65], true);
_ = J.M(s_43, N.add, ref S[66], J.Get(self, N.lava, ref S[67]));
_ = J.Set(self, N.lavaGlow, ref S[68], J.A());
{ double i_78 = 0d;
for (; (i_78 < J.Len(rows_50)); _ = (i_78 += 9d)) { { Val g_79 = M_fx.glowSprite_24((Val)(16738848d), 7d, 0.35d);
_ = J.M(J.Get(g_79, N.position, ref S[69]), N.set, ref S[70], J.X(J.At(rows_50, i_78), ref S[71]), (J.Yn(J.At(rows_50, i_78), ref S[72]) + 0.6d), J.Z(J.At(rows_50, i_78), ref S[73]));
_ = J.Set(J.Get(g_79, N.userData, ref S[76]), N.level, ref S[77], J.Get(J.At(rows_50, i_78), N.isle, ref S[75]));
_ = J.M(s_43, N.add, ref S[78], g_79);
_ = J.M(J.Get(self, N.lavaGlow, ref S[79]), N.push, ref S[80], g_79);
} } }
basalt_53 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 3814464d, true)));
_ = J.M(VENTS_28, N.forEach, ref S[81], J.F2((_8, p8_0, i_82) => { Val lx_80 = J.At(p8_0, 0d);
Val lz_81 = J.At(p8_0, 1d);
Val p_83 = M_world.P_148((Val)("cinder"), J.N(lx_80), J.N(lz_81), 0d);
Val g_84 = (Val)new Three.Group();
_ = J.M(J.Get(g_84, N.position, ref S[82]), N.copy, ref S[83], p_83);
_ = J.M(s_43, N.add, ref S[84], g_84);
Val cone_85 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.2d, 3.2d, 4.5d, 9d), basalt_53);
_ = J.Set(J.Get(cone_85, N.position, ref S[86]), N.y, ref S[87], 2.25d);
_ = J.Set(cone_85, N.castShadow, ref S[88], true);
_ = J.M(g_84, N.add, ref S[89], cone_85);
Val throat_86 = (Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(1.05d, 12d), N.rotateX, ref S[90], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L3, (Val)new Three.Color(2d, 0.7d, 0.2d))));
_ = J.Set(J.Get(throat_86, N.position, ref S[92]), N.y, ref S[93], 4.52d);
_ = J.M(g_84, N.add, ref S[94], throat_86);
Val glow_87 = M_fx.glowSprite_24((Val)(16742960d), 6d, 0.8d);
_ = J.Set(J.Get(glow_87, N.position, ref S[96]), N.y, ref S[97], 5d);
_ = J.M(g_84, N.add, ref S[98], glow_87);
Val plug_88 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.35d, 1.2d, 1.2d, 7d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 9273208d, true))));
_ = J.Set(J.Get(plug_88, N.position, ref S[100]), N.y, ref S[101], 4.9d);
_ = J.Set(plug_88, N.visible, ref S[102], false);
_ = J.M(g_84, N.add, ref S[103], plug_88);
Val puffs_89 = J.A();
{ double k_90 = 0d;
for (; (k_90 < 7d); k_90++) { { Val sp_91 = (Val)new Three.Sprite((Val)new Three.SpriteMaterial(J.O(L4, J.Get(M_fx.GLOW_15, N.tex, ref S[104]), 2761256d, true, 0.6d, false)));
_ = J.Set(J.Get(sp_91, N.userData, ref S[106]), N.t, ref S[107], (k_90 / 7d));
_ = J.M(g_84, N.add, ref S[108], sp_91);
_ = J.M(puffs_89, N.push, ref S[109], sp_91);
} } }
_ = J.M(M_world.colliders_155, N.push, ref S[110], J.O(L5, J.X(p_83, ref S[111]), J.Z(p_83, ref S[112]), 2.4d, (J.Yn(p_83, ref S[113]) + 4.5d)));
_ = J.M(J.Get(self, N.vents, ref S[114]), N.push, ref S[115], J.O(L6, i_82, p_83, J.M(J.M(p_83, N.clone, ref S[116]), N.setY, ref S[117], (J.Yn(p_83, ref S[118]) + 4.6d)), throat_86, glow_87, plug_88, puffs_89, 0d, false));
return default(Val);
}));
_ = J.Set(self, N.heart, ref S[119], J.New((Val)M_entities.Heart_92, M_world.P_148((Val)("cinder"), 0d, 0d, 0d), s_43, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[120]), N.mat, ref S[121]), N.color, ref S[122]), N.setHex, ref S[123], 4864618d);
_ = J.Set(G_42, N.cinderHeart, ref S[125], J.Get(self, N.heart, ref S[124]));
{ Val top_92 = M_world.P_148((Val)("cinder"), (-30d), (-22d), 0d);
_ = J.SetK(J.Get(Q_44, N.blossoms, ref S[130]), "cinder-ridge", J.New((Val)M_quests.Blossom_17, "cinder-ridge", "cinder", J.M(J.M(top_92, N.clone, ref S[127]), N.setY, ref S[128], (J.Yn(top_92, ref S[129]) + 1.3d)), s_43));
_ = J.M(J.Get(Q_44, N.summits, ref S[131]), N.push, ref S[132], J.New((Val)M_quests.Summit_26, "cinder-ridge", top_92, 4d));
_ = J.Set(Q_44, N.all, ref S[134], Lib.Object_values(J.Get(Q_44, N.blossoms, ref S[133])));
}
{ Val segs_94 = default(Val);
Val R_93 = rngf_29(61d);
segs_94 = J.M(J.Get(J.Get(self, N.isl, ref S[135]), N.paths, ref S[136]), N.flatMap, ref S[137], J.F1((_9, p_101) => J.M(J.M(p_101, N.slice, ref S[138], 1d), N.map, ref S[139], J.F2((_10, b_102, k_103) => J.A(J.GetK(p_101, k_103), b_102)))));
Val segD_95(double x_104, double z_105) => Lib.Math_minN(J.A0().AddAll(J.M(segs_94, N.map, ref S[140], J.F1((_12, p12_0) => { Val a_106 = J.At(p12_0, 0d);
Val b_107 = J.At(p12_0, 1d);
double dx_108 = (J.N(J.At(b_107, 0d)) - J.N(J.At(a_106, 0d)));
double dz_109 = (J.N(J.At(b_107, 1d)) - J.N(J.At(a_106, 1d)));
double t_110 = Lib.Max(0d, Lib.Min(1d, ((((x_104 - J.N(J.At(a_106, 0d))) * dx_108) + ((z_105 - J.N(J.At(a_106, 1d))) * dz_109)) / ((dx_108 * dx_108) + (dz_109 * dz_109)))));
return (Val)(Lib.Hypot(((x_104 - J.N(J.At(a_106, 0d))) - (dx_108 * t_110)), ((z_105 - J.N(J.At(a_106, 1d))) - (dz_109 * t_110))));
}))));
bool ok_96(double lx_111, double lz_112) => (((((((Lib.Hypot(lx_111, lz_112) < (J.N(J.Get(J.Get(self, N.isl, ref S[143]), N.R, ref S[144])) * 0.9d)) && (Lib.Hypot(lx_111, lz_112) > 9d)) && (J.N(segD_95(lx_111, lz_112)) > 3.2d)) && !inLava_48(lx_111, lz_112)) && !J.T(J.M(VENTS_28, N.some, ref S[145], J.F1((_14, p14_0) => { Val vx_113 = J.At(p14_0, 0d);
Val vz_114 = J.At(p14_0, 1d);
return (Val)((Lib.Hypot((lx_111 - J.N(vx_113)), (lz_112 - J.N(vz_114))) < 8d)); })))) && (Math.Abs((lz_112 - 21d)) > 4d)) && (Lib.Hypot(lx_111, (lz_112 - 40d)) > 8d));
Val crystal_97 = (Val)new Three.InstancedMesh((Val)new Three.OctahedronGeometry(0.6d, 0d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L7, 10124008d, 2758216d, true))), 140d);
Val column_98 = (Val)new Three.InstancedMesh(J.M((Val)new Three.CylinderGeometry(0.7d, 0.75d, 1d, 6d), N.translate, ref S[146], 0d, 0.5d, 0d), basalt_53, 110d);
double nc_99 = 0d;
double nb_100 = 0d;
{ double tries_115 = 0d;
for (; ((tries_115 < 2000d) && ((nc_99 < 140d) || (nb_100 < 110d))); tries_115++) { { double lx_116 = (((J.N(J.C(R_93)) * 2d) - 1d) * J.N(J.Get(J.Get(self, N.isl, ref S[147]), N.R, ref S[148])));
double lz_117 = (((J.N(J.C(R_93)) * 2d) - 1d) * J.N(J.Get(J.Get(self, N.isl, ref S[149]), N.R, ref S[150])));
if (!ok_96(lx_116, lz_117)) { continue;
}
Val p_118 = M_world.P_148((Val)("cinder"), lx_116, lz_117, 0d);
double clump_119 = (2d + Math.Floor((J.N(J.C(R_93)) * 4d)));
{ double k_120 = 0d;
for (; (k_120 < clump_119); k_120++) { { double x_121 = (J.Xn(p_118, ref S[151]) + ((J.N(J.C(R_93)) - 0.5d) * 3d));
double z_122 = (J.Zn(p_118, ref S[152]) + ((J.N(J.C(R_93)) - 0.5d) * 3d));
double y_123 = M_world.groundAt_145(x_121, z_122, (J.Yn(p_118, ref S[153]) + 5d));
if (((J.N(J.C(R_93)) < 0.55d) && (nc_99 < 140d))) { double h_124 = (1d + (J.N(J.C(R_93)) * 2.6d));
_ = J.M(q4_20, N.setFromEuler, ref S[154], (Val)new Three.Euler(((J.N(J.C(R_93)) - 0.5d) * 0.7d), (J.N(J.C(R_93)) * 6d), ((J.N(J.C(R_93)) - 0.5d) * 0.7d)));
_ = J.M(m4_19, N.compose, ref S[155], J.M(v3_18, N.set, ref S[156], x_121, (y_123 + (h_124 * 0.4d)), z_122), q4_20, J.M(sc3_21, N.set, ref S[157], (0.7d + (J.N(J.C(R_93)) * 0.5d)), h_124, (0.7d + (J.N(J.C(R_93)) * 0.5d))));
_ = J.M(crystal_97, N.setMatrixAt, ref S[158], nc_99++, m4_19);
} else if ((nb_100 < 110d)) { _ = J.M(q4_20, N.setFromAxisAngle, ref S[159], up_22, (J.N(J.C(R_93)) * 6d));
_ = J.M(m4_19, N.compose, ref S[160], J.M(v3_18, N.set, ref S[161], x_121, (y_123 - 0.2d), z_122), q4_20, J.M(sc3_21, N.set, ref S[162], 1d, (0.6d + (J.N(J.C(R_93)) * 3d)), 1d));
_ = J.M(column_98, N.setMatrixAt, ref S[163], nb_100++, m4_19);
_ = J.M(M_world.colliders_155, N.push, ref S[164], J.O(L8, x_121, z_122, 0.75d, (y_123 + 0.4d), true));
}

} } }
} } }
_ = J.Set(crystal_97, N.count, ref S[165], nc_99);
_ = J.Set(column_98, N.count, ref S[166], nb_100);
_ = J.Set(crystal_97, N.castShadow, ref S[168], J.Set(column_98, N.castShadow, ref S[167], true));
_ = J.Set(J.Get(crystal_97, N.userData, ref S[173]), N.level, ref S[174], J.Set(J.Get(column_98, N.userData, ref S[171]), N.level, ref S[172], "cinder"));
_ = J.M(s_43, N.add, ref S[175], crystal_97, column_98);
}
return default(Val);
}
public static Val Cinder_31_setCell(Val self, Val c_125) { bool cooled_126 = (J.Gn(c_125, N.cool, ref S[177]) > 0d);
double h_127 = (cooled_126 ? 0.32d : 0.1d);
_ = J.M(q4_20, N.setFromAxisAngle, ref S[178], up_22, J.Get(c_125, N.rot, ref S[179]));
_ = J.M(m4_19, N.compose, ref S[180], J.M(v3_18, N.set, ref S[181], J.X(c_125, ref S[182]), (J.Yn(c_125, ref S[183]) - 0.04d), J.Z(c_125, ref S[184])), q4_20, J.M(sc3_21, N.set, ref S[185], 1d, h_127, 1d));
_ = J.M(J.Get(self, N.lava, ref S[186]), N.setMatrixAt, ref S[187], J.Get(c_125, N.i, ref S[188]), m4_19);
_ = J.M(J.Get(self, N.lava, ref S[189]), N.setColorAt, ref S[190], J.Get(c_125, N.i, ref S[191]), (cooled_126 ? (((J.Gn(c_125, N.cool, ref S[193]) < 3d) && (Lib.Sin((J.N(J.Get(J.Get(self, N.G, ref S[196]), N.time, ref S[197])) * 14d)) > 0d)) ? WARN_24 : COOL_25) : HOT_23));
return default(Val);
}
public static Val Cinder_31_cellsNear(Val self, Val x_128, Val z_129, Val r_130) { Val out_131 = J.A();
{ double ix_132 = Math.Floor(((J.N(x_128) - J.N(r_130)) / 2d));
for (; (ix_132 <= Math.Floor((J.N(J.Add(x_128, r_130)) / 2d))); ix_132++) { { { double iz_133 = Math.Floor(((J.N(z_129) - J.N(r_130)) / 2d));
for (; (iz_133 <= Math.Floor((J.N(J.Add(z_129, r_130)) / 2d))); iz_133++) { { Val l_134 = J.M(J.Get(self, N.grid, ref S[198]), N.get, ref S[199], string.Concat(J.S(ix_132), ",", J.S(iz_133)));
if (J.T(l_134)) { { Arr t20 = J.It(l_134); for (int it20 = 0; it20 < t20.n; it20++) { Val c_135 = t20.a[it20];
{ if ((Lib.Hypot((J.Xn(c_135, ref S[202]) - J.N(x_128)), (J.Zn(c_135, ref S[203]) - J.N(z_129))) < J.N(r_130))) { _ = J.M(out_131, N.push, ref S[204], c_135);
}
} } }
}
} } }
} } }
return out_131;
}
public static Val Cinder_31_restore(Val self) { Val C_136 = default(Val);
C_136 = J.Get(J.Get(J.Get(self, N.G, ref S[205]), N.state, ref S[206]), N.cinder, ref S[207]);
_ = J.M(J.Get(self, N.vents, ref S[208]), N.forEach, ref S[209], J.F2((_18, v_137, i_138) => { if (J.T(J.GetK(J.Get(C_136, N.vents, ref S[210]), i_138))) { _ = J.M(self, N.cap, ref S[211], v_137, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[212]), N.setProgress, ref S[213], J.Len(J.M(J.Get(C_136, N.vents, ref S[214]), N.filter, ref S[215], Lib.g_Boolean)));
return default(Val);
}
public static Val Cinder_31_waterAt(Val self, Val pos_139, Val r_140) { bool hit_141 = false;
Val cs_142 = J.M(J.M(self, N.cellsNear, ref S[216], J.X(pos_139, ref S[217]), J.Z(pos_139, ref S[218]), J.Add(r_140, (Val)(2.2d))), N.filter, ref S[219], J.F1((_20, c_143) => (Val)((Math.Abs((J.Yn(c_143, ref S[222]) - J.Yn(pos_139, ref S[223]))) < 4d))));
{ Arr t21 = J.It(cs_142); for (int it21 = 0; it21 < t21.n; it21++) { Val c_144 = t21.a[it21];
{ bool was_145 = (J.Gn(c_144, N.cool, ref S[225]) > 0d);
_ = J.Set(c_144, N.cool, ref S[226], COOL_SECS_26);
_ = J.M(self, N.setCell, ref S[227], c_144);
if ((!was_145 && (Lib.Random() < 0.5d))) { _ = M_fx.spawn_19(J.M(v3_18, N.set, ref S[228], J.X(c_144, ref S[229]), (J.Yn(c_144, ref S[230]) + 0.3d), J.Z(c_144, ref S[231])), J.O(L9, 0d, 2.5d, 0d), J.O(L10, 13158608d, 1d, 0.6d, 0.6d));
}
_ = (hit_141 = true);
} } }
if (J.T(J.Len(cs_142))) { _ = J.Set(J.Get(J.Get(self, N.lava, ref S[234]), N.instanceMatrix, ref S[235]), N.needsUpdate, ref S[236], true);
_ = J.Set(J.Get(J.Get(self, N.lava, ref S[239]), N.instanceColor, ref S[240]), N.needsUpdate, ref S[241], true);
_ = M_audio.sfx_20((Val)("burn"), 0.6d);
_ = J.M(J.Get(self, N.G, ref S[242]), N.hintOnce, ref S[243], "lava", "Water cools lava into stone you can walk on, but not for long. Fire melts it again.", 9d);
}
{ Arr t24 = J.It(J.Get(self, N.vents, ref S[244])); for (int it24 = 0; it24 < t24.n; it24++) { Val v_146 = t24.a[it24];
{ if (((!J.T(J.Get(v_146, N.capped, ref S[245])) && (Lib.Hypot((J.Xn(J.Get(v_146, N.pos, ref S[252]), ref S[253]) - J.Xn(pos_139, ref S[254])), (J.Zn(J.Get(v_146, N.pos, ref S[255]), ref S[256]) - J.Zn(pos_139, ref S[257]))) < J.N(J.Add(r_140, (Val)(3.2d))))) && (Math.Abs((J.Yn(J.Get(v_146, N.top, ref S[261]), ref S[262]) - J.Yn(pos_139, ref S[263]))) < 6d))) { if ((J.N(J.Get(v_146, N.quench, ref S[265])) <= 0d)) { _ = M_fx.burst_22(J.Get(v_146, N.top, ref S[266]), J.O(L11, 40d, 14211296d, 5d, 1.2d, 0.7d, 4d));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[267]), N.hintOnce, ref S[268], "vent", "The vent is cool for a moment. Hit it with water again before it heats up, and it will set hard.", 9d);
}
if (((J.N(J.Get(v_146, N.quench, ref S[270])) > 0d) && (J.N(J.Get(v_146, N.quench, ref S[272])) < 6.6d))) { _ = J.M(self, N.cap, ref S[273], v_146, false);
return (Val)(true);
}
_ = J.Set(v_146, N.quench, ref S[274], 7d);
_ = (hit_141 = true);
}
} } }
return (Val)(hit_141);
}
public static Val Cinder_31_fireAt(Val self, Val pos_147, Val r_148) { bool hit_149 = false;
{ Arr t25 = J.It(J.M(self, N.cellsNear, ref S[275], J.X(pos_147, ref S[276]), J.Z(pos_147, ref S[277]), J.Add(r_148, (Val)(0.8d)))); for (int it25 = 0; it25 < t25.n; it25++) { Val c_150 = t25.a[it25];
{ if (((J.Gn(c_150, N.cool, ref S[279]) > 0d) && (Math.Abs((J.Yn(c_150, ref S[282]) - J.Yn(pos_147, ref S[283]))) < 3d))) { _ = J.Set(c_150, N.cool, ref S[284], 0d);
_ = J.M(self, N.setCell, ref S[285], c_150);
_ = (hit_149 = true);
}
} } }
if (hit_149) { _ = J.Set(J.Get(J.Get(self, N.lava, ref S[288]), N.instanceMatrix, ref S[289]), N.needsUpdate, ref S[290], true);
_ = J.Set(J.Get(J.Get(self, N.lava, ref S[293]), N.instanceColor, ref S[294]), N.needsUpdate, ref S[295], true);
}
return (Val)(hit_149);
}
public static Val Cinder_31_targets(Val self, Val consider_151, Val wantFire_152, Val wantWater_153) { { Arr t28 = J.It(J.Get(self, N.vents, ref S[296])); for (int it28 = 0; it28 < t28.n; it28++) { Val v_154 = t28.a[it28];
{ if (!J.T(J.Get(v_154, N.capped, ref S[297]))) { if (J.T(wantWater_153)) { _ = J.C(consider_151, J.Get(v_154, N.top, ref S[298]), ((J.N(J.Get(v_154, N.quench, ref S[300])) > 0d) ? 0.45d : 0.3d));
}
if (((!J.T(wantFire_152) && !J.T(wantWater_153)) && (J.N(J.Get(v_154, N.quench, ref S[302])) > 0d))) { Val p_155 = J.Get(J.Get(J.Get(self, N.G, ref S[303]), N.player, ref S[304]), N.pos, ref S[305]);
double d_156 = (J.T(out double t29, Lib.Hypot((J.Xn(p_155, ref S[306]) - J.Xn(J.Get(v_154, N.pos, ref S[307]), ref S[308])), (J.Zn(p_155, ref S[309]) - J.Zn(J.Get(v_154, N.pos, ref S[310]), ref S[311])))) ? t29 : 1d);
_ = J.C(consider_151, J.M(J.M(J.Get(v_154, N.pos, ref S[312]), N.clone, ref S[313]), N.set, ref S[314], (J.Xn(J.Get(v_154, N.pos, ref S[315]), ref S[316]) + (((J.Xn(p_155, ref S[317]) - J.Xn(J.Get(v_154, N.pos, ref S[318]), ref S[319])) / d_156) * 2d)), (J.Yn(J.Get(v_154, N.pos, ref S[320]), ref S[321]) + 1d), (J.Zn(J.Get(v_154, N.pos, ref S[322]), ref S[323]) + (((J.Zn(p_155, ref S[324]) - J.Zn(J.Get(v_154, N.pos, ref S[325]), ref S[326])) / d_156) * 2d))), 0.6d);
}
}
} } }
return default(Val);
}
public static Val Cinder_31_solidHit(Val self, Val p_157) { return J.M(J.Get(self, N.vents, ref S[327]), N.some, ref S[328], J.F1((_24, v_158) => (Val)((!J.T(J.Get(v_158, N.capped, ref S[329])) && (J.N(J.M(J.Get(v_158, N.top, ref S[332]), N.distanceTo, ref S[333], p_157)) < 1.4d)))));
}
public static Val Cinder_31_goal(Val self) { double n_159 = J.Len(J.M(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[334]), N.state, ref S[335]), N.cinder, ref S[336]), N.vents, ref S[337]), N.filter, ref S[338], Lib.g_Boolean));
return (Val)(((n_159 < 3d) ? string.Concat("Choke the three vents that feed the furnace &nbsp; ", J.S(n_159), " / 3") : "Put the furnace out"));
}
public static Val Cinder_31_cap(Val self, Val v_160, Val quiet_161) { Val G_162 = J.Get(self, N.G, ref S[339]);
_ = J.Set(v_160, N.capped, ref S[340], true);
_ = J.Set(J.Get(v_160, N.plug, ref S[342]), N.visible, ref S[343], true);
_ = J.Set(J.Get(v_160, N.glow, ref S[345]), N.visible, ref S[346], false);
_ = J.Set(J.Get(v_160, N.throat, ref S[348]), N.visible, ref S[349], false);
_ = J.M(J.Get(v_160, N.puffs, ref S[350]), N.forEach, ref S[351], J.F1((_27, p_164) => { _ = J.Set(p_164, N.visible, ref S[352], false);
return default(Val);
}));
_ = J.SetK(J.Get(J.Get(J.Get(G_162, N.state, ref S[357]), N.cinder, ref S[358]), N.vents, ref S[359]), J.Get(v_160, N.i, ref S[356]), 1d);
double n_163 = J.Len(J.M(J.Get(J.Get(J.Get(G_162, N.state, ref S[360]), N.cinder, ref S[361]), N.vents, ref S[362]), N.filter, ref S[363], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[364]), N.setProgress, ref S[365], n_163);
if (J.T(quiet_161)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_input.rumble_8(0.8d, 0.6d, 400d);
_ = J.M(G_162, N.shake, ref S[366], 0.5d);
_ = M_fx.burst_22(J.Get(v_160, N.top, ref S[367]), J.O(L11, 50d, 16756848d, 7d, 1d, 0.6d, 3d));
if ((n_163 < 3d)) { _ = J.M(J.Get(G_162, N.ui, ref S[368]), N.banner, ref S[369], "a vent is choked", string.Concat(J.S(n_163), " of 3"), "The furnace coughs");
_ = J.M(J.Get(G_162, N.ui, ref S[370]), N.objective, ref S[371], J.M(self, N.goal, ref S[372]), 9d);
} else { _ = J.M(J.Get(G_162, N.ui, ref S[373]), N.banner, ref S[374], "the vents are choked", "The furnace is starving", "Go and put it out");
_ = J.M(J.Get(G_162, N.ui, ref S[375]), N.objective, ref S[376], "Put the furnace out", 14d);
}
_ = J.M(G_162, N.save, ref S[377]);
return default(Val);
}
public static Val Cinder_31_interact(Val self) { return Val.Null;
}
public static Val Cinder_31_update(Val self, Val dt_165) { Val pl_167 = default(Val);
Val G_166 = J.Get(self, N.G, ref S[378]);
pl_167 = J.Get(G_166, N.player, ref S[379]);
_ = J.Set(J.Tmp(out Val t35, J.Get(J.Get(self, N.tex, ref S[380]), N.offset, ref S[381])), N.x, ref S[383], (J.Xn(t35, ref S[382]) + (J.N(dt_165) * 0.03d)));
_ = J.Set(J.Tmp(out Val t36, J.Get(J.Get(self, N.tex, ref S[384]), N.offset, ref S[385])), N.y, ref S[387], (J.Yn(t36, ref S[386]) + (J.N(dt_165) * 0.017d)));
_ = J.M(J.Get(self, N.heart, ref S[388]), N.update, ref S[389], dt_165, G_166);
_ = J.Set(J.Get(self, N.lava, ref S[393]), N.visible, ref S[394], J.M(M_world.CINDER_ISLES_34, N.includes, ref S[391], J.Get(G_166, N.level, ref S[392])));
if (!J.T(J.Get(J.Get(self, N.lava, ref S[395]), N.visible, ref S[396]))) { return default(Val);
}
bool dirty_168 = false;
{ Arr t38 = J.It(J.Get(self, N.cells, ref S[397])); for (int it38 = 0; it38 < t38.n; it38++) { Val c_172 = t38.a[it38];
{ if ((J.Gn(c_172, N.cool, ref S[399]) > 0d)) { _ = J.Set(c_172, N.cool, ref S[401], (J.Gn(c_172, N.cool, ref S[400]) - J.N(dt_165)));
if ((J.Gn(c_172, N.cool, ref S[403]) <= 0d)) { _ = J.Set(c_172, N.cool, ref S[404], 0d);
}
if ((J.Gn(c_172, N.cool, ref S[406]) < 3d)) { _ = J.M(self, N.setCell, ref S[407], c_172);
_ = (dirty_168 = true);
}
}
} } }
if (dirty_168) { _ = J.Set(J.Get(J.Get(self, N.lava, ref S[410]), N.instanceMatrix, ref S[411]), N.needsUpdate, ref S[412], true);
_ = J.Set(J.Get(J.Get(self, N.lava, ref S[415]), N.instanceColor, ref S[416]), N.needsUpdate, ref S[417], true);
}
Val near_169 = J.M(self, N.cellsNear, ref S[418], J.X(J.Get(pl_167, N.pos, ref S[419]), ref S[420]), J.Z(J.Get(pl_167, N.pos, ref S[421]), ref S[422]), 2.6d);
Val shield_170 = (J.T(out Val t41, J.Get(pl_167, N.standingOn, ref S[423])) ? t41 : J.M(J.Get(G_166, N.platforms, ref S[424]), N.some, ref S[425], J.F1((_30, q_173) => (J.T(out Val t42, (J.T(out Val t43, (J.T(out Val t44, J.Get(q_173, N.solid, ref S[426])) ? (Val)((J.N(J.Get(q_173, N.top, ref S[428])) > (-1000d))) : t44)) ? (Val)((J.Yn(J.Get(pl_167, N.pos, ref S[432]), ref S[433]) >= (J.N(J.Get(q_173, N.top, ref S[434])) - 0.3d))) : t43)) ? (Val)((Lib.Hypot((J.Xn(q_173, ref S[442]) - J.Xn(J.Get(pl_167, N.pos, ref S[443]), ref S[444])), (J.Zn(q_173, ref S[445]) - J.Zn(J.Get(pl_167, N.pos, ref S[446]), ref S[447]))) < J.Gn(q_173, N.r, ref S[448]))) : t42))));
Val under_171 = (J.T(shield_170) ? J.A() : J.M(near_169, N.filter, ref S[449], J.F1((_31, c_174) => (Val)(((((J.Gn(c_174, N.cool, ref S[451]) <= 0d) && (Lib.Hypot((J.Xn(c_174, ref S[458]) - J.Xn(J.Get(pl_167, N.pos, ref S[459]), ref S[460])), (J.Zn(c_174, ref S[461]) - J.Zn(J.Get(pl_167, N.pos, ref S[462]), ref S[463]))) < 0.7d)) && ((J.Yn(J.Get(pl_167, N.pos, ref S[467]), ref S[468]) - J.Yn(c_174, ref S[469])) < SCORCH_27)) && ((J.Yn(J.Get(pl_167, N.pos, ref S[473]), ref S[474]) - J.Yn(c_174, ref S[475])) > (-1d)))))));
if (((J.T(J.Get(pl_167, N.grounded, ref S[476])) && !J.T(J.Get(pl_167, N.standingOn, ref S[477]))) && !J.T(J.Len(near_169)))) { _ = J.M((J.NN(out Val t46, J.Get(self, N.safe, ref S[478])) ? t46 : (Val)J.Set(self, N.safe, ref S[481], J.M(J.Get(pl_167, N.pos, ref S[479]), N.clone, ref S[480]))), N.copy, ref S[482], J.Get(pl_167, N.pos, ref S[483]));
}
if (((J.T(J.Len(under_171)) && (J.Gn(pl_167, N.iframes, ref S[485]) <= 0d)) && !J.T(J.Get(pl_167, N.frozen, ref S[486])))) { if (J.T(J.M(pl_167, N.hurt, ref S[487], J.M(v3_18, N.set, ref S[488], J.X(J.At(under_171, 0d), ref S[489]), J.Y(J.Get(pl_167, N.pos, ref S[490]), ref S[491]), J.Z(J.At(under_171, 0d), ref S[492])), G_166))) { _ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = J.M(G_166, N.hintOnce, ref S[493], "lava-burn", "Lava burns, even a little above it. Cool a way across with water, or find a way over.", 9d);
if ((J.T(J.Get(self, N.safe, ref S[494])) && (J.Gn(pl_167, N.hp, ref S[496]) > 0d))) { _ = J.M(pl_167, N.teleport, ref S[497], J.M(J.Get(self, N.safe, ref S[498]), N.clone, ref S[499]));
_ = J.Set(pl_167, N.iframes, ref S[500], 1.2d);
_ = J.M(J.Get(G_166, N.ui, ref S[501]), N.flash, ref S[502], 0.45d, "#ff7a30");
_ = J.M(G_166, N.snapCamera, ref S[503]);
}
}
}
{ Arr t47 = J.It(J.Get(self, N.vents, ref S[504])); for (int it47 = 0; it47 < t47.n; it47++) { Val v_175 = t47.a[it47];
{ if (J.T(J.Get(v_175, N.capped, ref S[505]))) { continue;
}
_ = J.Set(v_175, N.quench, ref S[507], Lib.Max(0d, (J.N(J.Get(v_175, N.quench, ref S[506])) - J.N(dt_165))));
bool hot_176 = (J.N(J.Get(v_175, N.quench, ref S[509])) <= 0d);
_ = J.M(J.Get(J.Get(J.Get(v_175, N.throat, ref S[510]), N.material, ref S[511]), N.color, ref S[512]), N.setRGB, ref S[513], (hot_176 ? 2d : 0.4d), (hot_176 ? 0.7d : 0.3d), (hot_176 ? 0.2d : 0.35d));
_ = J.M(J.Get(J.Get(v_175, N.glow, ref S[514]), N.scale, ref S[515]), N.setScalar, ref S[516], (hot_176 ? (6d + (Lib.Sin((J.N(J.Get(G_166, N.time, ref S[517])) * 6d)) * 0.6d)) : 1.5d));
{ Arr t48 = J.It(J.Get(v_175, N.puffs, ref S[518])); for (int it48 = 0; it48 < t48.n; it48++) { Val p_177 = t48.a[it48];
{ _ = J.Set(J.Get(p_177, N.userData, ref S[522]), N.t, ref S[523], (J.N(J.Add(J.Get(J.Get(p_177, N.userData, ref S[520]), N.t, ref S[521]), (Val)((J.N(dt_165) * 0.12d)))) % 1d));
Val t_178 = J.Get(J.Get(p_177, N.userData, ref S[524]), N.t, ref S[525]);
_ = J.M(J.Get(p_177, N.position, ref S[526]), N.set, ref S[527], ((Lib.Sin(J.N(J.Add((Val)((J.N(t_178) * 9d)), J.Get(v_175, N.i, ref S[528])))) * J.N(t_178)) * 2d), (5d + (J.N(t_178) * 22d)), ((Lib.Cos((J.N(t_178) * 7d)) * J.N(t_178)) * 2d));
_ = J.M(J.Get(p_177, N.scale, ref S[529]), N.setScalar, ref S[530], (2d + (J.N(t_178) * 9d)));
_ = J.Set(J.Get(p_177, N.material, ref S[534]), N.opacity, ref S[535], (hot_176 ? (0.55d * (1d - J.N(t_178))) : Lib.Max(0d, (J.N(J.Get(J.Get(p_177, N.material, ref S[532]), N.opacity, ref S[533])) - J.N(dt_165)))));
} } }
if ((hot_176 && (Lib.Random() < (J.N(dt_165) * 12d)))) { _ = M_fx.spawn_19(J.M(v3_18, N.set, ref S[536], J.X(J.Get(v_175, N.top, ref S[537]), ref S[538]), J.Y(J.Get(v_175, N.top, ref S[539]), ref S[540]), J.Z(J.Get(v_175, N.top, ref S[541]), ref S[542])), J.O(L9, ((Lib.Random() - 0.5d) * 3d), (6d + (Lib.Random() * 5d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L12, 16747066d, 1.4d, 0.35d, 5d));
}
{ Arr t51 = J.It(J.Get(J.Get(G_166, N.spells, ref S[543]), N.pillars, ref S[544])); for (int it51 = 0; it51 < t51.n; it51++) { Val pp_179 = t51.a[it51];
{ if ((J.T(J.M(J.Get(self, N.seen, ref S[545]), N.has, ref S[546], pp_179)) || (Lib.Hypot((J.Xn(pp_179, ref S[553]) - J.Xn(J.Get(v_175, N.pos, ref S[554]), ref S[555])), (J.Zn(pp_179, ref S[556]) - J.Zn(J.Get(v_175, N.pos, ref S[557]), ref S[558]))) > 2.2d))) { continue;
}
_ = J.M(J.Get(self, N.seen, ref S[559]), N.add, ref S[560], pp_179);
if (hot_176) { _ = J.Set(pp_179, N.life, ref S[562], Lib.Min(J.Gn(pp_179, N.life, ref S[561]), 0.4d));
_ = M_fx.burst_22(J.Get(v_175, N.top, ref S[563]), J.O(L11, 30d, 16742960d, 5d, 0.8d, 0.5d, 3d));
_ = J.M(J.Get(G_166, N.ui, ref S[564]), N.hint, ref S[565], "The vent melts the stone. Cool its throat with water first.", 6d);
} else { _ = J.Set(pp_179, N.life, ref S[567], Lib.Min(J.Gn(pp_179, N.life, ref S[566]), 0.6d));
_ = J.M(self, N.cap, ref S[568], v_175, false);
}
} } }
} } }
return default(Val);
}
public static Val rngf_29(double seed_32) { return Lib.Quick_dice(seed_32);
}
public static Val lavaTexture_30() { Val c_33 = J.M(Lib.g_document, N.createElement, ref S[569], "canvas");
_ = J.Set(c_33, N.width, ref S[571], J.Set(c_33, N.height, ref S[570], 128d));
Val x_34 = J.M(c_33, N.getContext, ref S[572], "2d");
Val R_35 = rngf_29(7d);
_ = J.Set(x_34, N.fillStyle, ref S[573], "#b83a10");
_ = J.M(x_34, N.fillRect, ref S[574], 0d, 0d, 128d, 128d);
{ double i_37 = 0d;
for (; (i_37 < 60d); i_37++) { { _ = J.Set(x_34, N.fillStyle, ref S[575], string.Concat(new string[] { "rgba(255,", J.S((double)(J.I((120d + (J.N(J.C(R_35)) * 110d))) | J.I(0d))), ",40,", J.S((0.25d + (J.N(J.C(R_35)) * 0.5d))), ")" }));
_ = J.M(x_34, N.beginPath, ref S[576]);
_ = J.M(x_34, N.arc, ref S[577], (J.N(J.C(R_35)) * 128d), (J.N(J.C(R_35)) * 128d), (4d + (J.N(J.C(R_35)) * 16d)), 0d, 6.3d);
_ = J.M(x_34, N.fill, ref S[578]);
} } }
_ = J.Set(x_34, N.strokeStyle, ref S[579], "rgba(60,10,10,0.6)");
_ = J.Set(x_34, N.lineWidth, ref S[580], 2d);
{ double i_38 = 0d;
for (; (i_38 < 14d); i_38++) { { _ = J.M(x_34, N.beginPath, ref S[581]);
double px_39 = (J.N(J.C(R_35)) * 128d);
double py_40 = (J.N(J.C(R_35)) * 128d);
_ = J.M(x_34, N.moveTo, ref S[582], px_39, py_40);
{ double j_41 = 0d;
for (; (j_41 < 4d); j_41++) { { _ = (px_39 += ((J.N(J.C(R_35)) - 0.5d) * 40d));
_ = (py_40 += ((J.N(J.C(R_35)) - 0.5d) * 40d));
_ = J.M(x_34, N.lineTo, ref S[583], px_39, py_40);
} } }
_ = J.M(x_34, N.stroke, ref S[584]);
} } }
Val t_36 = (Val)new Three.CanvasTexture(c_33);
_ = J.Set(t_36, N.colorSpace, ref S[585], Three.SRGBColorSpace);
_ = J.Set(t_36, N.wrapS, ref S[587], J.Set(t_36, N.wrapT, ref S[586], Three.RepeatWrapping));
return t_36;
}
}
}

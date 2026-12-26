// Written by unity/tools/translate from src/cinder.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_cinder {
static readonly Site[] S = new Site[577];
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
Cinder_31.Method(N.cap, J.F2(Cinder_31_cap));
Cinder_31.Method(N.interact, J.F0(Cinder_31_interact));
Cinder_31.Method(N.update, J.F1(Cinder_31_update));
return default(Val);
}
public static Val Cinder_31_ctor(Val self, Val G_44) { Val s_45 = default(Val);
Val S_49 = default(Val);
Val basalt_55 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_44);
s_45 = J.Get(G_44, N.scene, ref S[1]);
Val Q_46 = J.Get(G_44, N.quests, ref S[2]);
Val st_47 = J.Get(G_44, N.state, ref S[3]);
_ = J.Set(st_47, N.cinder, ref S[5], (J.T(out Val t1, J.Get(st_47, N.cinder, ref S[4])) ? t1 : (Val)J.O0()));
Val C_48 = J.Get(st_47, N.cinder, ref S[6]);
_ = J.Set(C_48, N.vents, ref S[8], (J.T(out Val t2, J.Get(C_48, N.vents, ref S[7])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(self, N.isl, ref S[11], J.M(M_world.ISLANDS_116, N.find, ref S[9], J.F1((_2, i_56) => (Val)(J.Eq(J.Get(i_56, N.id, ref S[10]), (Val)("cinder"))))));
_ = J.Set(self, N.cells, ref S[12], J.A());
_ = J.Set(self, N.grid, ref S[13], Lib.New_Map());
_ = J.Set(self, N.vents, ref S[14], J.A());
_ = J.Set(self, N.seen, ref S[15], Lib.New_WeakSet());
S_49 = J.Get(J.Get(self, N.isl, ref S[16]), N.S, ref S[17]);
bool inLava_50(double lx_57, double lz_58) { if (((Math.Abs((lz_58 - 21d)) < 2.2d) && (Math.Abs(lx_57) < 30d))) { return true;
}
{ Arr t3 = J.It(VENTS_28); for (int it3 = 0; it3 < t3.n; it3++) { Val vx_59 = J.At(t3.a[it3], 0d);
Val vz_60 = J.At(t3.a[it3], 1d);
{ double d_61 = (Lib.Hypot((lx_57 - J.N(vx_59)), (lz_58 - J.N(vz_60))) * J.N(S_49));
if (((d_61 > 4.2d) && (d_61 < 7.4d))) { return true;
}
} } }
return false;
}
double d_51 = 1.6d;
Val rows_52 = J.A();
{ Arr t4 = J.It(M_world.CINDER_ISLES_34); for (int it4 = 0; it4 < t4.n; it4++) { Val id_62 = t4.a[it4];
{ Val IS_64 = default(Val);
Val I_63 = J.M(M_world.ISLANDS_116, N.find, ref S[18], J.F1((_4, i_66) => (Val)(J.Eq(J.Get(i_66, N.id, ref S[19]), id_62))));
IS_64 = (J.T(out Val t5, J.Get(I_63, N.S, ref S[20])) ? t5 : (Val)(1d));
Val test_65 = (J.Eq(id_62, (Val)("cinder")) ? J.F2((_5, wx_67, wz_68) => (Val)(inLava_50((J.N(wx_67) / J.N(IS_64)), (J.N(wz_68) / J.N(IS_64))))) : J.F2((_6, wx_69, wz_70) => M_cisles.lavaAt_41(id_62, wx_69, wz_70)));
{ double wz_71 = ((-J.N(J.Get(I_63, N.R, ref S[21]))) * J.N(IS_64));
for (; (wz_71 <= (J.N(J.Get(I_63, N.R, ref S[23])) * J.N(IS_64))); _ = (wz_71 += (d_51 * 0.866d))) { { double row_72 = Lib.Round((wz_71 / (d_51 * 0.866d)));
{ double wx_73 = (((-J.N(J.Get(I_63, N.R, ref S[24]))) * J.N(IS_64)) + (J.T((double)(J.I(row_72) & J.I(1d))) ? (d_51 / 2d) : 0d));
for (; (wx_73 <= (J.N(J.Get(I_63, N.R, ref S[26])) * J.N(IS_64))); _ = (wx_73 += d_51)) { { if (!J.T(J.C(test_65, wx_73, wz_71))) { continue;
}
double x_74 = (J.Gn(I_63, N.cx, ref S[27]) + wx_73);
double z_75 = (J.Gn(I_63, N.cz, ref S[28]) + wz_71);
double y_76 = M_world.groundAt_132(x_74, z_75, (J.Gn(I_63, N.cy, ref S[29]) + 20d));
if ((y_76 == (-double.PositiveInfinity))) { continue;
}
_ = J.M(rows_52, N.push, ref S[30], J.O(L0, x_74, z_75, y_76, 0d, id_62, (Math.Abs(Lib.Sin(((x_74 * 12.9d) + (z_75 * 78.2d)))) * 6d)));
} } }
} } }
} } }
Val geo_53 = (Val)new Three.CylinderGeometry(0.94d, 0.94d, 1d, 6d);
_ = J.M(geo_53, N.translate, ref S[31], 0d, 0.5d, 0d);
_ = J.Set(self, N.tex, ref S[32], lavaTexture_30());
Val mat_54 = (Val)new Three.MeshBasicMaterial(J.O(L1, J.Get(self, N.tex, ref S[33]), 16777215d, true));
_ = J.Set(self, N.lava, ref S[34], (Val)new Three.InstancedMesh(geo_53, mat_54, J.Len(rows_52)));
_ = J.Set(J.Get(J.Get(self, N.lava, ref S[37]), N.userData, ref S[38]), N.global, ref S[39], true);
_ = J.Set(J.Get(self, N.lava, ref S[41]), N.frustumCulled, ref S[42], false);
_ = J.M(rows_52, N.forEach, ref S[43], J.F2((_7, c_77, i_78) => { _ = J.Set(c_77, N.i, ref S[44], i_78);
_ = J.M(J.Get(self, N.cells, ref S[45]), N.push, ref S[46], c_77);
string k_79 = string.Concat(J.S(Math.Floor((J.Xn(c_77, ref S[47]) / 2d))), ",", J.S(Math.Floor((J.Zn(c_77, ref S[48]) / 2d))));
_ = J.M((J.T(out Val t8, J.M(J.Get(self, N.grid, ref S[49]), N.get, ref S[50], k_79)) ? t8 : J.M(J.M(J.Get(self, N.grid, ref S[51]), N.set, ref S[52], k_79, J.A()), N.get, ref S[53], k_79)), N.push, ref S[54], c_77);
_ = J.M(self, N.setCell, ref S[55], c_77);
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.lava, ref S[58]), N.instanceMatrix, ref S[59]), N.needsUpdate, ref S[60], true);
_ = J.Set(J.Get(J.Get(self, N.lava, ref S[63]), N.instanceColor, ref S[64]), N.needsUpdate, ref S[65], true);
_ = J.M(s_45, N.add, ref S[66], J.Get(self, N.lava, ref S[67]));
_ = J.Set(self, N.lavaGlow, ref S[68], J.A());
{ double i_80 = 0d;
for (; (i_80 < J.Len(rows_52)); _ = (i_80 += 9d)) { { Val g_81 = M_fx.glowSprite_24((Val)(16738848d), 7d, 0.35d);
_ = J.M(J.Get(g_81, N.position, ref S[69]), N.set, ref S[70], J.X(J.At(rows_52, i_80), ref S[71]), (J.Yn(J.At(rows_52, i_80), ref S[72]) + 0.6d), J.Z(J.At(rows_52, i_80), ref S[73]));
_ = J.Set(J.Get(g_81, N.userData, ref S[76]), N.level, ref S[77], J.Get(J.At(rows_52, i_80), N.isle, ref S[75]));
_ = J.M(s_45, N.add, ref S[78], g_81);
_ = J.M(J.Get(self, N.lavaGlow, ref S[79]), N.push, ref S[80], g_81);
} } }
basalt_55 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 3814464d, true)));
_ = J.M(VENTS_28, N.forEach, ref S[81], J.F2((_8, p8_0, i_84) => { Val lx_82 = J.At(p8_0, 0d);
Val lz_83 = J.At(p8_0, 1d);
Val p_85 = M_world.P_134((Val)("cinder"), J.N(lx_82), J.N(lz_83), 0d);
Val g_86 = (Val)new Three.Group();
_ = J.M(J.Get(g_86, N.position, ref S[82]), N.copy, ref S[83], p_85);
_ = J.M(s_45, N.add, ref S[84], g_86);
Val cone_87 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.2d, 3.2d, 4.5d, 9d), basalt_55);
_ = J.Set(J.Get(cone_87, N.position, ref S[86]), N.y, ref S[87], 2.25d);
_ = J.Set(cone_87, N.castShadow, ref S[88], true);
_ = J.M(g_86, N.add, ref S[89], cone_87);
Val throat_88 = (Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(1.05d, 12d), N.rotateX, ref S[90], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L3, (Val)new Three.Color(2d, 0.7d, 0.2d))));
_ = J.Set(J.Get(throat_88, N.position, ref S[92]), N.y, ref S[93], 4.52d);
_ = J.M(g_86, N.add, ref S[94], throat_88);
Val glow_89 = M_fx.glowSprite_24((Val)(16742960d), 6d, 0.8d);
_ = J.Set(J.Get(glow_89, N.position, ref S[96]), N.y, ref S[97], 5d);
_ = J.M(g_86, N.add, ref S[98], glow_89);
Val plug_90 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.35d, 1.2d, 1.2d, 7d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 9273208d, true))));
_ = J.Set(J.Get(plug_90, N.position, ref S[100]), N.y, ref S[101], 4.9d);
_ = J.Set(plug_90, N.visible, ref S[102], false);
_ = J.M(g_86, N.add, ref S[103], plug_90);
Val puffs_91 = J.A();
{ double k_92 = 0d;
for (; (k_92 < 7d); k_92++) { { Val sp_93 = (Val)new Three.Sprite((Val)new Three.SpriteMaterial(J.O(L4, J.Get(M_fx.GLOW_15, N.tex, ref S[104]), 2761256d, true, 0.6d, false)));
_ = J.Set(J.Get(sp_93, N.userData, ref S[106]), N.t, ref S[107], (k_92 / 7d));
_ = J.M(g_86, N.add, ref S[108], sp_93);
_ = J.M(puffs_91, N.push, ref S[109], sp_93);
} } }
_ = J.M(M_world.colliders_141, N.push, ref S[110], J.O(L5, J.X(p_85, ref S[111]), J.Z(p_85, ref S[112]), 2.4d, (J.Yn(p_85, ref S[113]) + 4.5d)));
_ = J.M(J.Get(self, N.vents, ref S[114]), N.push, ref S[115], J.O(L6, i_84, p_85, J.M(J.M(p_85, N.clone, ref S[116]), N.setY, ref S[117], (J.Yn(p_85, ref S[118]) + 4.6d)), throat_88, glow_89, plug_90, puffs_91, 0d, false));
return default(Val);
}));
_ = J.Set(self, N.heart, ref S[119], J.New((Val)M_entities.Heart_88, M_world.P_134((Val)("cinder"), 0d, 0d, 0d), s_45, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[120]), N.mat, ref S[121]), N.color, ref S[122]), N.setHex, ref S[123], 4864618d);
_ = J.Set(G_44, N.cinderHeart, ref S[125], J.Get(self, N.heart, ref S[124]));
{ Val top_94 = M_world.P_134((Val)("cinder"), (-30d), (-22d), 0d);
_ = J.SetK(J.Get(Q_46, N.blossoms, ref S[130]), "cinder-ridge", J.New((Val)M_quests.Blossom_17, "cinder-ridge", "cinder", J.M(J.M(top_94, N.clone, ref S[127]), N.setY, ref S[128], (J.Yn(top_94, ref S[129]) + 1.3d)), s_45));
_ = J.M(J.Get(Q_46, N.summits, ref S[131]), N.push, ref S[132], J.New((Val)M_quests.Summit_26, "cinder-ridge", top_94, 4d));
_ = J.Set(Q_46, N.all, ref S[134], Lib.Object_values(J.Get(Q_46, N.blossoms, ref S[133])));
}
{ Val segs_96 = default(Val);
Val R_95 = rngf_29(61d);
segs_96 = J.M(J.Get(J.Get(self, N.isl, ref S[135]), N.paths, ref S[136]), N.flatMap, ref S[137], J.F1((_9, p_103) => J.M(J.M(p_103, N.slice, ref S[138], 1d), N.map, ref S[139], J.F2((_10, b_104, k_105) => J.A(J.GetK(p_103, k_105), b_104)))));
Val segD_97(double x_106, double z_107) => Lib.Math_minN(J.A0().AddAll(J.M(segs_96, N.map, ref S[140], J.F1((_12, p12_0) => { Val a_108 = J.At(p12_0, 0d);
Val b_109 = J.At(p12_0, 1d);
double dx_110 = (J.N(J.At(b_109, 0d)) - J.N(J.At(a_108, 0d)));
double dz_111 = (J.N(J.At(b_109, 1d)) - J.N(J.At(a_108, 1d)));
double t_112 = Lib.Max(0d, Lib.Min(1d, ((((x_106 - J.N(J.At(a_108, 0d))) * dx_110) + ((z_107 - J.N(J.At(a_108, 1d))) * dz_111)) / ((dx_110 * dx_110) + (dz_111 * dz_111)))));
return (Val)(Lib.Hypot(((x_106 - J.N(J.At(a_108, 0d))) - (dx_110 * t_112)), ((z_107 - J.N(J.At(a_108, 1d))) - (dz_111 * t_112))));
}))));
bool ok_98(double lx_113, double lz_114) => (((((((Lib.Hypot(lx_113, lz_114) < (J.N(J.Get(J.Get(self, N.isl, ref S[143]), N.R, ref S[144])) * 0.9d)) && (Lib.Hypot(lx_113, lz_114) > 9d)) && (J.N(segD_97(lx_113, lz_114)) > 3.2d)) && !inLava_50(lx_113, lz_114)) && !J.T(J.M(VENTS_28, N.some, ref S[145], J.F1((_14, p14_0) => { Val vx_115 = J.At(p14_0, 0d);
Val vz_116 = J.At(p14_0, 1d);
return (Val)((Lib.Hypot((lx_113 - J.N(vx_115)), (lz_114 - J.N(vz_116))) < 8d)); })))) && (Math.Abs((lz_114 - 21d)) > 4d)) && (Lib.Hypot(lx_113, (lz_114 - 40d)) > 8d));
Val crystal_99 = (Val)new Three.InstancedMesh((Val)new Three.OctahedronGeometry(0.6d, 0d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L7, 10124008d, 2758216d, true))), 140d);
Val column_100 = (Val)new Three.InstancedMesh(J.M((Val)new Three.CylinderGeometry(0.7d, 0.75d, 1d, 6d), N.translate, ref S[146], 0d, 0.5d, 0d), basalt_55, 110d);
double nc_101 = 0d;
double nb_102 = 0d;
{ double tries_117 = 0d;
for (; ((tries_117 < 2000d) && ((nc_101 < 140d) || (nb_102 < 110d))); tries_117++) { { double lx_118 = (((J.N(J.C(R_95)) * 2d) - 1d) * J.N(J.Get(J.Get(self, N.isl, ref S[147]), N.R, ref S[148])));
double lz_119 = (((J.N(J.C(R_95)) * 2d) - 1d) * J.N(J.Get(J.Get(self, N.isl, ref S[149]), N.R, ref S[150])));
if (!ok_98(lx_118, lz_119)) { continue;
}
Val p_120 = M_world.P_134((Val)("cinder"), lx_118, lz_119, 0d);
double clump_121 = (2d + Math.Floor((J.N(J.C(R_95)) * 4d)));
{ double k_122 = 0d;
for (; (k_122 < clump_121); k_122++) { { double x_123 = (J.Xn(p_120, ref S[151]) + ((J.N(J.C(R_95)) - 0.5d) * 3d));
double z_124 = (J.Zn(p_120, ref S[152]) + ((J.N(J.C(R_95)) - 0.5d) * 3d));
double y_125 = M_world.groundAt_132(x_123, z_124, (J.Yn(p_120, ref S[153]) + 5d));
if (((J.N(J.C(R_95)) < 0.55d) && (nc_101 < 140d))) { double h_126 = (1d + (J.N(J.C(R_95)) * 2.6d));
_ = J.M(q4_20, N.setFromEuler, ref S[154], (Val)new Three.Euler(((J.N(J.C(R_95)) - 0.5d) * 0.7d), (J.N(J.C(R_95)) * 6d), ((J.N(J.C(R_95)) - 0.5d) * 0.7d)));
_ = J.M(m4_19, N.compose, ref S[155], J.M(v3_18, N.set, ref S[156], x_123, (y_125 + (h_126 * 0.4d)), z_124), q4_20, J.M(sc3_21, N.set, ref S[157], (0.7d + (J.N(J.C(R_95)) * 0.5d)), h_126, (0.7d + (J.N(J.C(R_95)) * 0.5d))));
_ = J.M(crystal_99, N.setMatrixAt, ref S[158], nc_101++, m4_19);
} else if ((nb_102 < 110d)) { _ = J.M(q4_20, N.setFromAxisAngle, ref S[159], up_22, (J.N(J.C(R_95)) * 6d));
_ = J.M(m4_19, N.compose, ref S[160], J.M(v3_18, N.set, ref S[161], x_123, (y_125 - 0.2d), z_124), q4_20, J.M(sc3_21, N.set, ref S[162], 1d, (0.6d + (J.N(J.C(R_95)) * 3d)), 1d));
_ = J.M(column_100, N.setMatrixAt, ref S[163], nb_102++, m4_19);
_ = J.M(M_world.colliders_141, N.push, ref S[164], J.O(L8, x_123, z_124, 0.75d, (y_125 + 0.4d), true));
}

} } }
} } }
_ = J.Set(crystal_99, N.count, ref S[165], nc_101);
_ = J.Set(column_100, N.count, ref S[166], nb_102);
_ = J.Set(crystal_99, N.castShadow, ref S[168], J.Set(column_100, N.castShadow, ref S[167], true));
_ = J.Set(J.Get(crystal_99, N.userData, ref S[173]), N.level, ref S[174], J.Set(J.Get(column_100, N.userData, ref S[171]), N.level, ref S[172], "cinder"));
_ = J.M(s_45, N.add, ref S[175], crystal_99, column_100);
}
return default(Val);
}
public static Val Cinder_31_setCell(Val self, Val c_127) { bool cooled_128 = (J.Gn(c_127, N.cool, ref S[177]) > 0d);
double h_129 = (cooled_128 ? 0.32d : 0.1d);
_ = J.M(q4_20, N.setFromAxisAngle, ref S[178], up_22, J.Get(c_127, N.rot, ref S[179]));
_ = J.M(m4_19, N.compose, ref S[180], J.M(v3_18, N.set, ref S[181], J.X(c_127, ref S[182]), (J.Yn(c_127, ref S[183]) - 0.04d), J.Z(c_127, ref S[184])), q4_20, J.M(sc3_21, N.set, ref S[185], 1d, h_129, 1d));
_ = J.M(J.Get(self, N.lava, ref S[186]), N.setMatrixAt, ref S[187], J.Get(c_127, N.i, ref S[188]), m4_19);
_ = J.M(J.Get(self, N.lava, ref S[189]), N.setColorAt, ref S[190], J.Get(c_127, N.i, ref S[191]), (cooled_128 ? (((J.Gn(c_127, N.cool, ref S[193]) < 3d) && (Lib.Sin((J.N(J.Get(J.Get(self, N.G, ref S[196]), N.time, ref S[197])) * 14d)) > 0d)) ? WARN_24 : COOL_25) : HOT_23));
return default(Val);
}
public static Val Cinder_31_cellsNear(Val self, Val x_130, Val z_131, Val r_132) { Val out_133 = J.A();
{ double ix_134 = Math.Floor(((J.N(x_130) - J.N(r_132)) / 2d));
for (; (ix_134 <= Math.Floor((J.N(J.Add(x_130, r_132)) / 2d))); ix_134++) { { { double iz_135 = Math.Floor(((J.N(z_131) - J.N(r_132)) / 2d));
for (; (iz_135 <= Math.Floor((J.N(J.Add(z_131, r_132)) / 2d))); iz_135++) { { Val l_136 = J.M(J.Get(self, N.grid, ref S[198]), N.get, ref S[199], string.Concat(J.S(ix_134), ",", J.S(iz_135)));
if (J.T(l_136)) { { Arr t20 = J.It(l_136); for (int it20 = 0; it20 < t20.n; it20++) { Val c_137 = t20.a[it20];
{ if ((Lib.Hypot((J.Xn(c_137, ref S[202]) - J.N(x_130)), (J.Zn(c_137, ref S[203]) - J.N(z_131))) < J.N(r_132))) { _ = J.M(out_133, N.push, ref S[204], c_137);
}
} } }
}
} } }
} } }
return out_133;
}
public static Val Cinder_31_restore(Val self) { Val C_138 = default(Val);
C_138 = J.Get(J.Get(J.Get(self, N.G, ref S[205]), N.state, ref S[206]), N.cinder, ref S[207]);
_ = J.M(J.Get(self, N.vents, ref S[208]), N.forEach, ref S[209], J.F2((_18, v_139, i_140) => { if (J.T(J.GetK(J.Get(C_138, N.vents, ref S[210]), i_140))) { _ = J.M(self, N.cap, ref S[211], v_139, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[212]), N.setProgress, ref S[213], J.Len(J.M(J.Get(C_138, N.vents, ref S[214]), N.filter, ref S[215], Lib.g_Boolean)));
return default(Val);
}
public static Val Cinder_31_waterAt(Val self, Val pos_141, Val r_142) { bool hit_143 = false;
Val cs_144 = J.M(J.M(self, N.cellsNear, ref S[216], J.X(pos_141, ref S[217]), J.Z(pos_141, ref S[218]), J.Add(r_142, (Val)(2.2d))), N.filter, ref S[219], J.F1((_20, c_145) => (Val)((Math.Abs((J.Yn(c_145, ref S[222]) - J.Yn(pos_141, ref S[223]))) < 4d))));
{ Arr t21 = J.It(cs_144); for (int it21 = 0; it21 < t21.n; it21++) { Val c_146 = t21.a[it21];
{ bool was_147 = (J.Gn(c_146, N.cool, ref S[225]) > 0d);
_ = J.Set(c_146, N.cool, ref S[226], COOL_SECS_26);
_ = J.M(self, N.setCell, ref S[227], c_146);
if ((!was_147 && (Lib.Random() < 0.5d))) { _ = M_fx.spawn_19(J.M(v3_18, N.set, ref S[228], J.X(c_146, ref S[229]), (J.Yn(c_146, ref S[230]) + 0.3d), J.Z(c_146, ref S[231])), J.O(L9, 0d, 2.5d, 0d), J.O(L10, 13158608d, 1d, 0.6d, 0.6d));
}
_ = (hit_143 = true);
} } }
if (J.T(J.Len(cs_144))) { _ = J.Set(J.Get(J.Get(self, N.lava, ref S[234]), N.instanceMatrix, ref S[235]), N.needsUpdate, ref S[236], true);
_ = J.Set(J.Get(J.Get(self, N.lava, ref S[239]), N.instanceColor, ref S[240]), N.needsUpdate, ref S[241], true);
_ = M_audio.sfx_20((Val)("burn"), 0.6d);
_ = J.M(J.Get(self, N.G, ref S[242]), N.hintOnce, ref S[243], "lava", "Water cools lava into stone you can walk on, but not for long. Fire melts it again.", 9d);
}
{ Arr t24 = J.It(J.Get(self, N.vents, ref S[244])); for (int it24 = 0; it24 < t24.n; it24++) { Val v_148 = t24.a[it24];
{ if (((!J.T(J.Get(v_148, N.capped, ref S[245])) && (Lib.Hypot((J.Xn(J.Get(v_148, N.pos, ref S[252]), ref S[253]) - J.Xn(pos_141, ref S[254])), (J.Zn(J.Get(v_148, N.pos, ref S[255]), ref S[256]) - J.Zn(pos_141, ref S[257]))) < J.N(J.Add(r_142, (Val)(3.2d))))) && (Math.Abs((J.Yn(J.Get(v_148, N.top, ref S[261]), ref S[262]) - J.Yn(pos_141, ref S[263]))) < 6d))) { if ((J.N(J.Get(v_148, N.quench, ref S[265])) <= 0d)) { _ = M_fx.burst_22(J.Get(v_148, N.top, ref S[266]), J.O(L11, 40d, 14211296d, 5d, 1.2d, 0.7d, 4d));
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = J.M(J.Get(self, N.G, ref S[267]), N.hintOnce, ref S[268], "vent", "The vent is cool for a moment. Plug it with a stone pillar before it heats up again.", 9d);
}
_ = J.Set(v_148, N.quench, ref S[269], 7d);
_ = (hit_143 = true);
}
} } }
return (Val)(hit_143);
}
public static Val Cinder_31_fireAt(Val self, Val pos_149, Val r_150) { bool hit_151 = false;
{ Arr t25 = J.It(J.M(self, N.cellsNear, ref S[270], J.X(pos_149, ref S[271]), J.Z(pos_149, ref S[272]), J.Add(r_150, (Val)(0.8d)))); for (int it25 = 0; it25 < t25.n; it25++) { Val c_152 = t25.a[it25];
{ if (((J.Gn(c_152, N.cool, ref S[274]) > 0d) && (Math.Abs((J.Yn(c_152, ref S[277]) - J.Yn(pos_149, ref S[278]))) < 3d))) { _ = J.Set(c_152, N.cool, ref S[279], 0d);
_ = J.M(self, N.setCell, ref S[280], c_152);
_ = (hit_151 = true);
}
} } }
if (hit_151) { _ = J.Set(J.Get(J.Get(self, N.lava, ref S[283]), N.instanceMatrix, ref S[284]), N.needsUpdate, ref S[285], true);
_ = J.Set(J.Get(J.Get(self, N.lava, ref S[288]), N.instanceColor, ref S[289]), N.needsUpdate, ref S[290], true);
}
return (Val)(hit_151);
}
public static Val Cinder_31_targets(Val self, Val consider_153, Val wantFire_154, Val wantWater_155) { { Arr t28 = J.It(J.Get(self, N.vents, ref S[291])); for (int it28 = 0; it28 < t28.n; it28++) { Val v_156 = t28.a[it28];
{ if (!J.T(J.Get(v_156, N.capped, ref S[292]))) { if ((J.T(wantWater_155) && (J.N(J.Get(v_156, N.quench, ref S[294])) <= 0d))) { _ = J.C(consider_153, J.Get(v_156, N.top, ref S[295]), 0.3d);
}
if (((!J.T(wantFire_154) && !J.T(wantWater_155)) && (J.N(J.Get(v_156, N.quench, ref S[297])) > 0d))) { Val p_157 = J.Get(J.Get(J.Get(self, N.G, ref S[298]), N.player, ref S[299]), N.pos, ref S[300]);
double d_158 = (J.T(out double t29, Lib.Hypot((J.Xn(p_157, ref S[301]) - J.Xn(J.Get(v_156, N.pos, ref S[302]), ref S[303])), (J.Zn(p_157, ref S[304]) - J.Zn(J.Get(v_156, N.pos, ref S[305]), ref S[306])))) ? t29 : 1d);
_ = J.C(consider_153, J.M(J.M(J.Get(v_156, N.pos, ref S[307]), N.clone, ref S[308]), N.set, ref S[309], (J.Xn(J.Get(v_156, N.pos, ref S[310]), ref S[311]) + (((J.Xn(p_157, ref S[312]) - J.Xn(J.Get(v_156, N.pos, ref S[313]), ref S[314])) / d_158) * 2d)), (J.Yn(J.Get(v_156, N.pos, ref S[315]), ref S[316]) + 1d), (J.Zn(J.Get(v_156, N.pos, ref S[317]), ref S[318]) + (((J.Zn(p_157, ref S[319]) - J.Zn(J.Get(v_156, N.pos, ref S[320]), ref S[321])) / d_158) * 2d))), 0.6d);
}
}
} } }
return default(Val);
}
public static Val Cinder_31_solidHit(Val self, Val p_159) { return J.M(J.Get(self, N.vents, ref S[322]), N.some, ref S[323], J.F1((_24, v_160) => (Val)((!J.T(J.Get(v_160, N.capped, ref S[324])) && (J.N(J.M(J.Get(v_160, N.top, ref S[327]), N.distanceTo, ref S[328], p_159)) < 1.4d)))));
}
public static Val Cinder_31_cap(Val self, Val v_161, Val quiet_162) { Val G_163 = J.Get(self, N.G, ref S[329]);
_ = J.Set(v_161, N.capped, ref S[330], true);
_ = J.Set(J.Get(v_161, N.plug, ref S[332]), N.visible, ref S[333], true);
_ = J.Set(J.Get(v_161, N.glow, ref S[335]), N.visible, ref S[336], false);
_ = J.Set(J.Get(v_161, N.throat, ref S[338]), N.visible, ref S[339], false);
_ = J.M(J.Get(v_161, N.puffs, ref S[340]), N.forEach, ref S[341], J.F1((_26, p_165) => { _ = J.Set(p_165, N.visible, ref S[342], false);
return default(Val);
}));
_ = J.SetK(J.Get(J.Get(J.Get(G_163, N.state, ref S[347]), N.cinder, ref S[348]), N.vents, ref S[349]), J.Get(v_161, N.i, ref S[346]), 1d);
double n_164 = J.Len(J.M(J.Get(J.Get(J.Get(G_163, N.state, ref S[350]), N.cinder, ref S[351]), N.vents, ref S[352]), N.filter, ref S[353], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[354]), N.setProgress, ref S[355], n_164);
if (J.T(quiet_162)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_input.rumble_8(0.8d, 0.6d, 400d);
_ = J.M(G_163, N.shake, ref S[356], 0.5d);
_ = M_fx.burst_22(J.Get(v_161, N.top, ref S[357]), J.O(L11, 50d, 16756848d, 7d, 1d, 0.6d, 3d));
if ((n_164 < 3d)) { _ = J.M(J.Get(G_163, N.ui, ref S[358]), N.banner, ref S[359], "a vent is sealed", string.Concat(J.S(n_164), " of 3"), "The ash thins");
_ = J.M(J.Get(G_163, N.ui, ref S[360]), N.objective, ref S[361], string.Concat("Seal the three ash vents of Cinderglass &nbsp; ", J.S(n_164), " / 3"), 9d);
} else { _ = J.M(J.Get(G_163, N.ui, ref S[362]), N.banner, ref S[363], "the ash clears", "The Glass Heart stirs", "Go to the heart in the middle of the isle");
_ = J.M(J.Get(G_163, N.ui, ref S[364]), N.objective, ref S[365], "Wake the Glass Heart", 14d);
}
_ = J.M(G_163, N.save, ref S[366]);
return default(Val);
}
public static Val Cinder_31_interact(Val self) { return Val.Null;
}
public static Val Cinder_31_update(Val self, Val dt_166) { Val pl_168 = default(Val);
Val G_167 = J.Get(self, N.G, ref S[367]);
pl_168 = J.Get(G_167, N.player, ref S[368]);
_ = J.Set(J.Tmp(out Val t35, J.Get(J.Get(self, N.tex, ref S[369]), N.offset, ref S[370])), N.x, ref S[372], (J.Xn(t35, ref S[371]) + (J.N(dt_166) * 0.03d)));
_ = J.Set(J.Tmp(out Val t36, J.Get(J.Get(self, N.tex, ref S[373]), N.offset, ref S[374])), N.y, ref S[376], (J.Yn(t36, ref S[375]) + (J.N(dt_166) * 0.017d)));
_ = J.M(J.Get(self, N.heart, ref S[377]), N.update, ref S[378], dt_166, G_167);
_ = J.Set(J.Get(self, N.lava, ref S[382]), N.visible, ref S[383], J.M(M_world.CINDER_ISLES_34, N.includes, ref S[380], J.Get(G_167, N.level, ref S[381])));
if (!J.T(J.Get(J.Get(self, N.lava, ref S[384]), N.visible, ref S[385]))) { return default(Val);
}
bool dirty_169 = false;
{ Arr t38 = J.It(J.Get(self, N.cells, ref S[386])); for (int it38 = 0; it38 < t38.n; it38++) { Val c_173 = t38.a[it38];
{ if ((J.Gn(c_173, N.cool, ref S[388]) > 0d)) { _ = J.Set(c_173, N.cool, ref S[390], (J.Gn(c_173, N.cool, ref S[389]) - J.N(dt_166)));
if ((J.Gn(c_173, N.cool, ref S[392]) <= 0d)) { _ = J.Set(c_173, N.cool, ref S[393], 0d);
}
if ((J.Gn(c_173, N.cool, ref S[395]) < 3d)) { _ = J.M(self, N.setCell, ref S[396], c_173);
_ = (dirty_169 = true);
}
}
} } }
if (dirty_169) { _ = J.Set(J.Get(J.Get(self, N.lava, ref S[399]), N.instanceMatrix, ref S[400]), N.needsUpdate, ref S[401], true);
_ = J.Set(J.Get(J.Get(self, N.lava, ref S[404]), N.instanceColor, ref S[405]), N.needsUpdate, ref S[406], true);
}
Val near_170 = J.M(self, N.cellsNear, ref S[407], J.X(J.Get(pl_168, N.pos, ref S[408]), ref S[409]), J.Z(J.Get(pl_168, N.pos, ref S[410]), ref S[411]), 2.6d);
Val shield_171 = (J.T(out Val t41, J.Get(pl_168, N.standingOn, ref S[412])) ? t41 : J.M(J.Get(G_167, N.platforms, ref S[413]), N.some, ref S[414], J.F1((_29, q_174) => (J.T(out Val t42, (J.T(out Val t43, (J.T(out Val t44, J.Get(q_174, N.solid, ref S[415])) ? (Val)((J.N(J.Get(q_174, N.top, ref S[417])) > (-1000d))) : t44)) ? (Val)((J.Yn(J.Get(pl_168, N.pos, ref S[421]), ref S[422]) >= (J.N(J.Get(q_174, N.top, ref S[423])) - 0.3d))) : t43)) ? (Val)((Lib.Hypot((J.Xn(q_174, ref S[431]) - J.Xn(J.Get(pl_168, N.pos, ref S[432]), ref S[433])), (J.Zn(q_174, ref S[434]) - J.Zn(J.Get(pl_168, N.pos, ref S[435]), ref S[436]))) < J.Gn(q_174, N.r, ref S[437]))) : t42))));
Val under_172 = (J.T(shield_171) ? J.A() : J.M(near_170, N.filter, ref S[438], J.F1((_30, c_175) => (Val)(((((J.Gn(c_175, N.cool, ref S[440]) <= 0d) && (Lib.Hypot((J.Xn(c_175, ref S[447]) - J.Xn(J.Get(pl_168, N.pos, ref S[448]), ref S[449])), (J.Zn(c_175, ref S[450]) - J.Zn(J.Get(pl_168, N.pos, ref S[451]), ref S[452]))) < 0.7d)) && ((J.Yn(J.Get(pl_168, N.pos, ref S[456]), ref S[457]) - J.Yn(c_175, ref S[458])) < SCORCH_27)) && ((J.Yn(J.Get(pl_168, N.pos, ref S[462]), ref S[463]) - J.Yn(c_175, ref S[464])) > (-1d)))))));
if (((J.T(J.Get(pl_168, N.grounded, ref S[465])) && !J.T(J.Get(pl_168, N.standingOn, ref S[466]))) && !J.T(J.Len(near_170)))) { _ = J.M((J.NN(out Val t46, J.Get(self, N.safe, ref S[467])) ? t46 : (Val)J.Set(self, N.safe, ref S[470], J.M(J.Get(pl_168, N.pos, ref S[468]), N.clone, ref S[469]))), N.copy, ref S[471], J.Get(pl_168, N.pos, ref S[472]));
}
if (((J.T(J.Len(under_172)) && (J.Gn(pl_168, N.iframes, ref S[474]) <= 0d)) && !J.T(J.Get(pl_168, N.frozen, ref S[475])))) { if (J.T(J.M(pl_168, N.hurt, ref S[476], J.M(v3_18, N.set, ref S[477], J.X(J.At(under_172, 0d), ref S[478]), J.Y(J.Get(pl_168, N.pos, ref S[479]), ref S[480]), J.Z(J.At(under_172, 0d), ref S[481])), G_167))) { _ = M_audio.sfx_20((Val)("burn"), 1d);
_ = J.M(G_167, N.hintOnce, ref S[482], "lava-burn", "Lava burns, even a little above it. Cool a way across with water, or find a way over.", 9d);
if ((J.T(J.Get(self, N.safe, ref S[483])) && (J.Gn(pl_168, N.hp, ref S[485]) > 0d))) { _ = J.M(pl_168, N.teleport, ref S[486], J.M(J.Get(self, N.safe, ref S[487]), N.clone, ref S[488]));
_ = J.Set(pl_168, N.iframes, ref S[489], 1.2d);
_ = J.M(J.Get(G_167, N.ui, ref S[490]), N.flash, ref S[491], 0.45d, "#ff7a30");
_ = J.M(G_167, N.snapCamera, ref S[492]);
}
}
}
{ Arr t47 = J.It(J.Get(self, N.vents, ref S[493])); for (int it47 = 0; it47 < t47.n; it47++) { Val v_176 = t47.a[it47];
{ if (J.T(J.Get(v_176, N.capped, ref S[494]))) { continue;
}
_ = J.Set(v_176, N.quench, ref S[496], Lib.Max(0d, (J.N(J.Get(v_176, N.quench, ref S[495])) - J.N(dt_166))));
bool hot_177 = (J.N(J.Get(v_176, N.quench, ref S[498])) <= 0d);
_ = J.M(J.Get(J.Get(J.Get(v_176, N.throat, ref S[499]), N.material, ref S[500]), N.color, ref S[501]), N.setRGB, ref S[502], (hot_177 ? 2d : 0.4d), (hot_177 ? 0.7d : 0.3d), (hot_177 ? 0.2d : 0.35d));
_ = J.M(J.Get(J.Get(v_176, N.glow, ref S[503]), N.scale, ref S[504]), N.setScalar, ref S[505], (hot_177 ? (6d + (Lib.Sin((J.N(J.Get(G_167, N.time, ref S[506])) * 6d)) * 0.6d)) : 1.5d));
{ Arr t48 = J.It(J.Get(v_176, N.puffs, ref S[507])); for (int it48 = 0; it48 < t48.n; it48++) { Val p_178 = t48.a[it48];
{ _ = J.Set(J.Get(p_178, N.userData, ref S[511]), N.t, ref S[512], (J.N(J.Add(J.Get(J.Get(p_178, N.userData, ref S[509]), N.t, ref S[510]), (Val)((J.N(dt_166) * 0.12d)))) % 1d));
Val t_179 = J.Get(J.Get(p_178, N.userData, ref S[513]), N.t, ref S[514]);
_ = J.M(J.Get(p_178, N.position, ref S[515]), N.set, ref S[516], ((Lib.Sin(J.N(J.Add((Val)((J.N(t_179) * 9d)), J.Get(v_176, N.i, ref S[517])))) * J.N(t_179)) * 2d), (5d + (J.N(t_179) * 22d)), ((Lib.Cos((J.N(t_179) * 7d)) * J.N(t_179)) * 2d));
_ = J.M(J.Get(p_178, N.scale, ref S[518]), N.setScalar, ref S[519], (2d + (J.N(t_179) * 9d)));
_ = J.Set(J.Get(p_178, N.material, ref S[523]), N.opacity, ref S[524], (hot_177 ? (0.55d * (1d - J.N(t_179))) : Lib.Max(0d, (J.N(J.Get(J.Get(p_178, N.material, ref S[521]), N.opacity, ref S[522])) - J.N(dt_166)))));
} } }
if ((hot_177 && (Lib.Random() < (J.N(dt_166) * 12d)))) { _ = M_fx.spawn_19(J.M(v3_18, N.set, ref S[525], J.X(J.Get(v_176, N.top, ref S[526]), ref S[527]), J.Y(J.Get(v_176, N.top, ref S[528]), ref S[529]), J.Z(J.Get(v_176, N.top, ref S[530]), ref S[531])), J.O(L9, ((Lib.Random() - 0.5d) * 3d), (6d + (Lib.Random() * 5d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L12, 16747066d, 1.4d, 0.35d, 5d));
}
{ Arr t51 = J.It(J.Get(J.Get(G_167, N.spells, ref S[532]), N.pillars, ref S[533])); for (int it51 = 0; it51 < t51.n; it51++) { Val pp_180 = t51.a[it51];
{ if ((J.T(J.M(J.Get(self, N.seen, ref S[534]), N.has, ref S[535], pp_180)) || (Lib.Hypot((J.Xn(pp_180, ref S[542]) - J.Xn(J.Get(v_176, N.pos, ref S[543]), ref S[544])), (J.Zn(pp_180, ref S[545]) - J.Zn(J.Get(v_176, N.pos, ref S[546]), ref S[547]))) > 2.2d))) { continue;
}
_ = J.M(J.Get(self, N.seen, ref S[548]), N.add, ref S[549], pp_180);
if (hot_177) { _ = J.Set(pp_180, N.life, ref S[551], Lib.Min(J.Gn(pp_180, N.life, ref S[550]), 0.4d));
_ = M_fx.burst_22(J.Get(v_176, N.top, ref S[552]), J.O(L11, 30d, 16742960d, 5d, 0.8d, 0.5d, 3d));
_ = J.M(J.Get(G_167, N.ui, ref S[553]), N.hint, ref S[554], "The vent melts the stone. Cool its throat with water first.", 6d);
} else { _ = J.Set(pp_180, N.life, ref S[556], Lib.Min(J.Gn(pp_180, N.life, ref S[555]), 0.6d));
_ = J.M(self, N.cap, ref S[557], v_176, false);
}
} } }
} } }
return default(Val);
}
public static Val rngf_29(double seed_32) { double a_33 = default(double);
a_33 = (double)((uint)J.I(seed_32) >> (J.I(0d) & 31));
return J.F0((_32) => { _ = (a_33 = (double)(J.I((a_33 + 1831565813d)) | J.I(0d)));
double t_34 = Lib.Imul((double)(J.I(a_33) ^ J.I((double)((uint)J.I(a_33) >> (J.I(15d) & 31)))), (double)(J.I(1d) | J.I(a_33)));
_ = (t_34 = (double)(J.I((t_34 + Lib.Imul((double)(J.I(t_34) ^ J.I((double)((uint)J.I(t_34) >> (J.I(7d) & 31)))), (double)(J.I(61d) | J.I(t_34))))) ^ J.I(t_34)));
return (Val)(((double)((uint)J.I((double)(J.I(t_34) ^ J.I((double)((uint)J.I(t_34) >> (J.I(14d) & 31))))) >> (J.I(0d) & 31)) / 4294967296d));
});
}
public static Val lavaTexture_30() { Val c_35 = J.M(Lib.g_document, N.createElement, ref S[558], "canvas");
_ = J.Set(c_35, N.width, ref S[560], J.Set(c_35, N.height, ref S[559], 128d));
Val x_36 = J.M(c_35, N.getContext, ref S[561], "2d");
Val R_37 = rngf_29(7d);
_ = J.Set(x_36, N.fillStyle, ref S[562], "#b83a10");
_ = J.M(x_36, N.fillRect, ref S[563], 0d, 0d, 128d, 128d);
{ double i_39 = 0d;
for (; (i_39 < 60d); i_39++) { { _ = J.Set(x_36, N.fillStyle, ref S[564], string.Concat(new string[] { "rgba(255,", J.S((double)(J.I((120d + (J.N(J.C(R_37)) * 110d))) | J.I(0d))), ",40,", J.S((0.25d + (J.N(J.C(R_37)) * 0.5d))), ")" }));
_ = J.M(x_36, N.beginPath, ref S[565]);
_ = J.M(x_36, N.arc, ref S[566], (J.N(J.C(R_37)) * 128d), (J.N(J.C(R_37)) * 128d), (4d + (J.N(J.C(R_37)) * 16d)), 0d, 6.3d);
_ = J.M(x_36, N.fill, ref S[567]);
} } }
_ = J.Set(x_36, N.strokeStyle, ref S[568], "rgba(60,10,10,0.6)");
_ = J.Set(x_36, N.lineWidth, ref S[569], 2d);
{ double i_40 = 0d;
for (; (i_40 < 14d); i_40++) { { _ = J.M(x_36, N.beginPath, ref S[570]);
double px_41 = (J.N(J.C(R_37)) * 128d);
double py_42 = (J.N(J.C(R_37)) * 128d);
_ = J.M(x_36, N.moveTo, ref S[571], px_41, py_42);
{ double j_43 = 0d;
for (; (j_43 < 4d); j_43++) { { _ = (px_41 += ((J.N(J.C(R_37)) - 0.5d) * 40d));
_ = (py_42 += ((J.N(J.C(R_37)) - 0.5d) * 40d));
_ = J.M(x_36, N.lineTo, ref S[572], px_41, py_42);
} } }
_ = J.M(x_36, N.stroke, ref S[573]);
} } }
Val t_38 = (Val)new Three.CanvasTexture(c_35);
_ = J.Set(t_38, N.colorSpace, ref S[574], Three.SRGBColorSpace);
_ = J.Set(t_38, N.wrapS, ref S[576], J.Set(t_38, N.wrapT, ref S[575], Three.RepeatWrapping));
return t_38;
}
}
}

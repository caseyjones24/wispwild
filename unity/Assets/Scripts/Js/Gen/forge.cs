// Written by unity/tools/translate from src/forge.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_forge {
static readonly Site[] S = new Site[840];
static readonly Lit L0 = new Lit(N.color, N.flatShading);
static readonly Lit L1 = new Lit(N.color, N.emissive, N.flatShading);
static readonly Lit L2 = new Lit(N.color);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L5 = new Lit(N.p, N.m, N.cool);
static readonly Lit L6 = new Lit(N.k, N.p, N.h, N.fall, N.col, N.frozen, N.plat);
static readonly Lit L7 = new Lit(N.color, N.emissive);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L9 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L10 = new Lit(N.html, N.act);
static readonly Lit L11 = new Lit(N.x, N.y, N.z);
static readonly Lit L12 = new Lit(N.color, N.life, N.size);
public static Val FLOOR_16;
public static double COOL_SECS_17;
public static double FREEZE_SECS_18;
public static double BLAST_SECS_19;
public static double CELL_R_20;
public static Val v3_21;
public static readonly Cls Forge_22 = new Cls("Forge");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; FLOOR_16 = default(Val); COOL_SECS_17 = default(double); FREEZE_SECS_18 = default(double); BLAST_SECS_19 = default(double); CELL_R_20 = default(double); v3_21 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_levels.Init();
Main();
}
static Val Main() { Val self = default(Val);
FLOOR_16 = J.A(0d, 12d, 24d);
COOL_SECS_17 = 18d;
FREEZE_SECS_18 = 12d;
BLAST_SECS_19 = 9d;
CELL_R_20 = 1.75d;
v3_21 = (Val)new Three.Vector3();
Forge_22.Setup(default(Val));
Forge_22.ctor = (Fn)J.F1(Forge_22_ctor).o;
Forge_22.Method(N.restore, J.F0(Forge_22_restore));
Forge_22.Method(N.light, J.F1(Forge_22_light));
Forge_22.Method(N.openChest, J.F1(Forge_22_openChest));
Forge_22.Method(N.spawnGuards, J.F0(Forge_22_spawnGuards));
Forge_22.Method(N.cellAt, J.F2(Forge_22_cellAt));
Forge_22.Method(N.fireAt, J.F2(Forge_22_fireAt));
Forge_22.Method(N.waterAt, J.F2(Forge_22_waterAt));
Forge_22.Method(N.gust, J.F2(Forge_22_gust));
Forge_22.Method(N.targets, J.F3(Forge_22_targets));
Forge_22.Method(N.solidHit, J.F1(Forge_22_solidHit));
Forge_22.Method(N.interact, J.F1(Forge_22_interact));
Forge_22.Method(N.update, J.F1(Forge_22_update));
return default(Val);
}
public static Val Forge_22_ctor(Val self, Val G_23) { Val s_24 = default(Val);
Val C_26 = default(Val);
double y0_27 = default(double);
Val basalt_29 = default(Val);
Val dir_32 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_23);
s_24 = J.Get(G_23, N.scene, ref S[1]);
_ = J.Set(J.Get(G_23, N.state, ref S[5]), N.forge, ref S[6], (J.T(out Val t2, J.Get(J.Get(G_23, N.state, ref S[3]), N.forge, ref S[4])) ? t2 : (Val)J.O0()));
Val I_25 = J.M(M_world.ISLANDS_128, N.find, ref S[7], J.F1((_2, i_41) => (Val)(J.Eq(J.Get(i_41, N.id, ref S[8]), (Val)("cforge")))));
C_26 = J.Set(self, N.C, ref S[11], (Val)new Three.Vector3(J.Get(I_25, N.cx, ref S[9]), 0d, J.Get(I_25, N.cz, ref S[10])));
_ = J.Set(C_26, N.y, ref S[15], M_world.groundAt_145(J.Xn(C_26, ref S[12]), J.Zn(C_26, ref S[13]), (J.Gn(I_25, N.cy, ref S[14]) + 10d)));
y0_27 = J.N(J.Set(self, N.y0, ref S[17], J.Y(C_26, ref S[16])));
Val lv_28(Val o_42) { _ = J.Set(J.Get(o_42, N.userData, ref S[19]), N.level, ref S[20], "cinder");
_ = J.M(s_24, N.add, ref S[21], o_42);
return o_42;
}
basalt_29 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 3814464d, true)));
Val iron_30 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 5917256d, 1312772d, true)));
_ = J.Set(self, N.lavaM, ref S[22], (Val)new Three.MeshBasicMaterial(J.O(L2, 16738848d)));
_ = J.Set(self, N.crustM, ref S[23], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 4864570d, true))));
Val hub_31 = J.M(M_world.ISLANDS_128, N.find, ref S[24], J.F1((_4, i_43) => (Val)(J.Eq(J.Get(i_43, N.id, ref S[25]), (Val)("cinder")))));
dir_32 = J.Set(self, N.dir, ref S[31], J.M((Val)new Three.Vector3((J.Xn(C_26, ref S[26]) - J.Gn(hub_31, N.cx, ref S[27])), 0d, (J.Zn(C_26, ref S[28]) - J.N(J.Get(hub_31, N.cz, ref S[29])))), N.normalize, ref S[30]));
double reach_33 = 0d;
{ double d_44 = 20d;
for (; (d_44 < ((J.N(J.Get(hub_31, N.R, ref S[34])) * J.N(J.Get(hub_31, N.S, ref S[35]))) + 4d)); _ = (d_44 += 0.5d)) { { Val q_45 = J.M((Val)new Three.Vector3(J.Get(hub_31, N.cx, ref S[36]), 0d, J.Get(hub_31, N.cz, ref S[37])), N.addScaledVector, ref S[38], dir_32, d_44);
if ((M_world.groundAt_145(J.Xn(q_45, ref S[43]), J.Zn(q_45, ref S[44]), (J.Gn(hub_31, N.cy, ref S[45]) + 14d)) > (J.Gn(hub_31, N.cy, ref S[46]) - 2.5d))) { _ = (reach_33 = d_44);
}
} } }
Val a_34 = J.M((Val)new Three.Vector3(J.Get(hub_31, N.cx, ref S[47]), 0d, J.Get(hub_31, N.cz, ref S[48])), N.addScaledVector, ref S[49], dir_32, (reach_33 - 1.5d));
Val b_35 = J.M(J.M(C_26, N.clone, ref S[50]), N.addScaledVector, ref S[51], dir_32, ((-J.N(J.Get(I_25, N.R, ref S[52]))) + 1.5d));
_ = J.Set(a_34, N.y, ref S[56], M_world.groundAt_145(J.Xn(a_34, ref S[53]), J.Zn(a_34, ref S[54]), (J.Gn(hub_31, N.cy, ref S[55]) + 12d)));
if (!Lib.isFinite(J.Y(a_34, ref S[57]))) { _ = J.Set(a_34, N.y, ref S[59], J.Get(hub_31, N.cy, ref S[58]));
}
_ = J.Set(self, N.from, ref S[60], a_34);
double ns_36 = Math.Ceiling((Lib.Hypot((J.Xn(b_35, ref S[61]) - J.Xn(a_34, ref S[62])), (J.Zn(b_35, ref S[63]) - J.Zn(a_34, ref S[64]))) / 2.9d));
{ double k_46 = 1d;
for (; (k_46 < ns_36); k_46++) { { Val p_47 = J.M(J.M(a_34, N.clone, ref S[65]), N.lerp, ref S[66], b_35, (k_46 / ns_36));
_ = J.Set(p_47, N.y, ref S[69], ((J.Yn(a_34, ref S[67]) + (((y0_27 - J.Yn(a_34, ref S[68])) * k_46) / ns_36)) + 0.2d));
Val m_48 = lv_28((Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.6d, 1.2d, 1.4d, 7d), basalt_29));
_ = J.M(J.M(J.Get(m_48, N.position, ref S[70]), N.copy, ref S[71], p_47), N.setY, ref S[72], (J.Yn(p_47, ref S[73]) - 0.7d));
_ = J.M(J.Get(G_23, N.platforms, ref S[74]), N.push, ref S[75], J.O(L3, J.X(p_47, ref S[76]), J.Z(p_47, ref S[77]), 1.6d, J.Y(p_47, ref S[78]), (J.Yn(p_47, ref S[79]) - 0.4d), true));
} } }
_ = J.Set(self, N.floors, ref S[99], J.M(J.A(1d, 2d), N.map, ref S[80], J.F1((_5, k_49) => { Val y_50 = J.Add((Val)(y0_27), J.GetK(FLOOR_16, k_49));
double r_51 = 10d;
Val g_52 = lv_28((Val)new Three.Group());
_ = J.M(J.Get(g_52, N.position, ref S[81]), N.set, ref S[82], J.X(C_26, ref S[83]), y_50, J.Z(C_26, ref S[84]));
Val disc_53 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_51, (r_51 * 0.88d), 1.2d, 24d), basalt_29);
_ = J.Set(J.Get(disc_53, N.position, ref S[86]), N.y, ref S[87], (-0.6d));
_ = J.Set(disc_53, N.castShadow, ref S[88], true);
_ = J.Set(disc_53, N.receiveShadow, ref S[89], true);
_ = J.M(g_52, N.add, ref S[90], disc_53);
Val rim_54 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(r_51, 0.22d, 5d, 32d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16747066d)));
_ = J.Set(J.Get(rim_54, N.rotation, ref S[92]), N.x, ref S[93], (Math.PI / 2d));
_ = J.M(g_52, N.add, ref S[94], rim_54);
_ = J.M(J.Get(G_23, N.platforms, ref S[95]), N.push, ref S[96], J.O(L3, J.X(C_26, ref S[97]), J.Z(C_26, ref S[98]), r_51, y_50, (J.N(y_50) - 0.4d), true));
return y_50;
})));
{ double k_55 = 0d;
for (; (k_55 < 5d); k_55++) { { double an_56 = (((k_55 / 5d) * 6.283d) + 0.3d);
double x_57 = (J.Xn(C_26, ref S[100]) + (Lib.Cos(an_56) * 10.4d));
double z_58 = (J.Zn(C_26, ref S[101]) + (Lib.Sin(an_56) * 10.4d));
Val col_59 = lv_28((Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.8d, 1d, J.Add(J.At(FLOOR_16, 2d), (Val)(2d)), 6d), basalt_29));
_ = J.M(J.Get(col_59, N.position, ref S[102]), N.set, ref S[103], x_57, (y0_27 + (J.N(J.At(FLOOR_16, 2d)) / 2d)), z_58);
_ = J.M(M_world.colliders_155, N.push, ref S[104], J.O(L4, x_57, z_58, 1d, J.Add(J.Add((Val)(y0_27), J.At(FLOOR_16, 2d)), (Val)(1d))));
} } }
Val beam_37 = M_fx.lightBeam_29((Val)(16751184d), 30d, 1.2d);
_ = J.M(J.Get(beam_37, N.position, ref S[105]), N.set, ref S[106], J.X(C_26, ref S[107]), J.Add((Val)(y0_27), J.At(FLOOR_16, 2d)), J.Z(C_26, ref S[108]));
_ = J.Set(J.Get(beam_37, N.userData, ref S[110]), N.level, ref S[111], "cinder");
_ = J.M(s_24, N.add, ref S[112], beam_37);
Val side_38 = (Val)new Three.Vector3((-J.Zn(dir_32, ref S[113])), 0d, J.X(dir_32, ref S[114]));
_ = J.Set(self, N.cells, ref S[115], J.A());
{ double i_60 = 0d;
for (; (i_60 < 3d); i_60++) { { { double j_61 = (-3d);
for (; (j_61 <= 3d); j_61++) { { Val p_62 = J.M(J.M(J.M(C_26, N.clone, ref S[116]), N.addScaledVector, ref S[117], dir_32, (((-5d) - (i_60 * 2.9d)) + 2.6d)), N.addScaledVector, ref S[118], side_38, (j_61 * 2.9d));
_ = J.Set(p_62, N.y, ref S[121], (M_world.groundAt_145(J.Xn(p_62, ref S[119]), J.Zn(p_62, ref S[120]), (y0_27 + 3d)) + 0.05d));
Val m_63 = lv_28((Val)new Three.Mesh((Val)new Three.CircleGeometry(CELL_R_20, 6d), J.Get(self, N.lavaM, ref S[122])));
_ = J.Set(J.Get(m_63, N.rotation, ref S[124]), N.x, ref S[125], ((-Math.PI) / 2d));
_ = J.M(J.Get(m_63, N.position, ref S[126]), N.copy, ref S[127], p_62);
_ = J.M(J.Get(self, N.cells, ref S[128]), N.push, ref S[129], J.O(L5, p_62, m_63, 0d));
} } }
} } }
_ = J.Set(self, N.lavaGlow, ref S[130], lv_28(M_fx.glowSprite_24((Val)(16742960d), 9d, 0.5d)));
_ = J.M(J.M(J.Get(J.Get(self, N.lavaGlow, ref S[131]), N.position, ref S[132]), N.copy, ref S[133], J.M(J.M(C_26, N.clone, ref S[134]), N.addScaledVector, ref S[135], dir_32, (-6.5d))), N.setY, ref S[136], (y0_27 + 1d));
Val F_39 = J.M(J.M(C_26, N.clone, ref S[137]), N.addScaledVector, ref S[138], dir_32, 2.5d);
_ = J.Set(F_39, N.y, ref S[139], y0_27);
_ = J.Set(self, N.forgeAt, ref S[140], F_39);
{ Val g_64 = lv_28((Val)new Three.Group());
_ = J.M(J.Get(g_64, N.position, ref S[141]), N.copy, ref S[142], F_39);
Val body_65 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(2.2d, 2.6d, 1.6d, 10d), iron_30);
_ = J.Set(J.Get(body_65, N.position, ref S[144]), N.y, ref S[145], 0.8d);
_ = J.M(g_64, N.add, ref S[146], body_65);
_ = J.Set(self, N.coal, ref S[147], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.8d, 1.8d, 0.2d, 10d), (Val)new Three.MeshLambertMaterial(J.O(L2, 2759188d))));
_ = J.Set(J.Get(J.Get(self, N.coal, ref S[150]), N.position, ref S[151]), N.y, ref S[152], 1.65d);
_ = J.M(g_64, N.add, ref S[153], J.Get(self, N.coal, ref S[154]));
_ = J.Set(self, N.flame, ref S[155], M_fx.glowSprite_24((Val)(16747056d), 0.01d, 1d));
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[158]), N.position, ref S[159]), N.y, ref S[160], 2.6d);
_ = J.M(g_64, N.add, ref S[161], J.Get(self, N.flame, ref S[162]));
_ = J.M(J.Get(G_23, N.platforms, ref S[163]), N.push, ref S[164], J.O(L3, J.X(F_39, ref S[165]), J.Z(F_39, ref S[166]), 2.2d, (y0_27 + 1.6d), y0_27, true));
_ = J.Set(self, N.top, ref S[169], J.M(J.M(F_39, N.clone, ref S[167]), N.setY, ref S[168], (y0_27 + 2.2d)));
}
{ Val B_66 = J.M(J.M(F_39, N.clone, ref S[170]), N.addScaledVector, ref S[171], side_38, 3.6d);
_ = J.Set(B_66, N.y, ref S[172], y0_27);
_ = J.Set(self, N.bellowsAt, ref S[173], B_66);
Val g_67 = J.Set(self, N.bellows, ref S[174], lv_28((Val)new Three.Group()));
_ = J.M(J.Get(g_67, N.position, ref S[175]), N.copy, ref S[176], B_66);
_ = J.Set(J.Get(g_67, N.rotation, ref S[180]), N.y, ref S[181], Lib.Atan2((-J.Xn(side_38, ref S[178])), (-J.Zn(side_38, ref S[179]))));
Val bag_68 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.6d, 0.9d, 2d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 8014378d, true))));
_ = J.Set(J.Get(bag_68, N.position, ref S[183]), N.y, ref S[184], 0.9d);
_ = J.M(g_67, N.add, ref S[185], bag_68);
_ = J.Set(self, N.bag, ref S[186], bag_68);
Val noz_69 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.3d, 1.2d, 6d), iron_30);
_ = J.Set(J.Get(noz_69, N.rotation, ref S[188]), N.x, ref S[189], (Math.PI / 2d));
_ = J.M(J.Get(noz_69, N.position, ref S[190]), N.set, ref S[191], 0d, 0.9d, 1.4d);
_ = J.M(g_67, N.add, ref S[192], noz_69);
_ = J.M(M_world.colliders_155, N.push, ref S[193], J.O(L4, J.X(B_66, ref S[194]), J.Z(B_66, ref S[195]), 1.1d, (y0_27 + 1.6d)));
}
_ = J.Set(self, N.falls, ref S[216], J.M(J.A(0d, 1d, 2d, 3d), N.map, ref S[196], J.F1((_6, k_70) => { double an_71 = ((Lib.Atan2((-J.Zn(dir_32, ref S[197])), (-J.Xn(dir_32, ref S[198]))) + 0.6d) + (J.N(k_70) * 0.62d));
Val p_72 = (Val)new Three.Vector3((J.Xn(C_26, ref S[199]) + (Lib.Cos(an_71) * 6.8d)), J.Add((Val)(y0_27), J.At(FLOOR_16, 1d)), (J.Zn(C_26, ref S[200]) + (Lib.Sin(an_71) * 6.8d)));
double h_73 = (2.4d * J.N(J.Add(k_70, (Val)(1d))));
Val fall_74 = lv_28((Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.9d, 1.1d, (J.N(J.At(FLOOR_16, 2d)) - J.N(J.At(FLOOR_16, 1d))), 8d, 1d, true), J.Get(self, N.lavaM, ref S[201])));
_ = J.M(J.M(J.Get(fall_74, N.position, ref S[202]), N.copy, ref S[203], p_72), N.setY, ref S[204], (J.Yn(p_72, ref S[205]) + ((J.N(J.At(FLOOR_16, 2d)) - J.N(J.At(FLOOR_16, 1d))) / 2d)));
Val col_75 = lv_28((Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.3d, 1.4d, h_73, 8d), J.Get(self, N.crustM, ref S[206])));
_ = J.M(J.M(J.Get(col_75, N.position, ref S[207]), N.copy, ref S[208], p_72), N.setY, ref S[209], (J.Yn(p_72, ref S[210]) + (h_73 / 2d)));
_ = J.Set(col_75, N.visible, ref S[211], false);
return J.O(L6, k_70, p_72, h_73, fall_74, col_75, 0d, J.O(L3, J.X(p_72, ref S[212]), J.Z(p_72, ref S[213]), 1.3d, (J.Yn(p_72, ref S[214]) + h_73), J.Y(p_72, ref S[215]), true));
})));
Val yc_40 = J.Add((Val)(y0_27), J.At(FLOOR_16, 2d));
_ = J.Set(self, N.chest, ref S[217], lv_28((Val)new Three.Group()));
_ = J.M(J.Get(J.Get(self, N.chest, ref S[218]), N.position, ref S[219]), N.set, ref S[220], J.X(C_26, ref S[221]), yc_40, J.Z(C_26, ref S[222]));
{ Val wood_76 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 3811882d, true)));
Val gold_77 = (Val)new Three.MeshLambertMaterial(J.O(L7, 16751178d, 4856324d));
Val box_78 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, 1d, 1.2d), wood_76);
_ = J.Set(J.Get(box_78, N.position, ref S[224]), N.y, ref S[225], 0.5d);
_ = J.M(J.Get(self, N.chest, ref S[226]), N.add, ref S[227], box_78);
_ = J.Set(self, N.lid, ref S[228], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.lid, ref S[229]), N.position, ref S[230]), N.set, ref S[231], 0d, 1d, (-0.6d));
_ = J.M(J.Get(self, N.chest, ref S[232]), N.add, ref S[233], J.Get(self, N.lid, ref S[234]));
Val lid_79 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, 0.4d, 1.2d), wood_76);
_ = J.M(J.Get(lid_79, N.position, ref S[235]), N.set, ref S[236], 0d, 0.2d, 0.6d);
_ = J.M(J.Get(self, N.lid, ref S[237]), N.add, ref S[238], lid_79);
Val band_80 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.86d, 0.12d, 1.26d), gold_77);
_ = J.M(J.Get(band_80, N.position, ref S[239]), N.set, ref S[240], 0d, 0.42d, 0.6d);
_ = J.M(J.Get(self, N.lid, ref S[241]), N.add, ref S[242], band_80);
_ = J.Set(self, N.glow, ref S[243], M_fx.glowSprite_24((Val)(16756832d), 0.01d, 0.8d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[246]), N.position, ref S[247]), N.y, ref S[248], 1.4d);
_ = J.M(J.Get(self, N.chest, ref S[249]), N.add, ref S[250], J.Get(self, N.glow, ref S[251]));
_ = J.M(M_world.colliders_155, N.push, ref S[252], J.O(L8, J.X(C_26, ref S[253]), J.Z(C_26, ref S[254]), 1.1d, J.Add(yc_40, (Val)(1.2d)), (J.N(yc_40) - 1d)));
}
_ = J.Set(self, N.guards, ref S[255], J.A());
_ = J.Set(self, N.blast, ref S[256], 0d);
_ = J.Set(self, N.t, ref S[257], 0d);
_ = J.Set(self, N.safe, ref S[258], Val.Null);
_ = J.Set(self, N.burnT, ref S[259], 0d);
_ = J.M(J.Get(G_23, N.missions, ref S[260]), N.extra, ref S[261], "cinder", "forge", "Fire the Ember Forge", J.F0((_7) => (Val)(!!J.T(J.Get(J.Get(J.Get(G_23, N.state, ref S[262]), N.forge, ref S[263]), N.seen, ref S[264])))));
return default(Val);
}
public static Val Forge_22_restore(Val self) { Val F_81 = J.Get(J.Get(J.Get(self, N.G, ref S[265]), N.state, ref S[266]), N.forge, ref S[267]);
if (J.T(J.Get(F_81, N.lit, ref S[268]))) { _ = J.M(self, N.light, ref S[269], true);
}
if (J.T(J.Get(F_81, N.done, ref S[270]))) { _ = J.M(self, N.openChest, ref S[271], true);
}
return default(Val);
}
public static Val Forge_22_light(Val self, Val quiet_82) { _ = J.Set(J.Get(J.Get(J.Get(self, N.G, ref S[275]), N.state, ref S[276]), N.forge, ref S[277]), N.lit, ref S[278], 1d);
_ = J.Set(J.Get(self, N.coal, ref S[280]), N.material, ref S[281], (Val)new Three.MeshBasicMaterial(J.O(L2, 16752704d)));
if (J.T(quiet_82)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(self, N.top, ref S[282]), J.O(L9, 60d, 16752704d, 8d, 1d, 0.5d, 3d));
_ = J.M(J.Get(self, N.G, ref S[283]), N.hintOnce, ref S[284], "forge-lit", "The forge burns. Now a good gust into the bellows.", 8d);
_ = J.M(J.Get(self, N.G, ref S[285]), N.save, ref S[286]);
return default(Val);
}
public static Val Forge_22_openChest(Val self, Val quiet_83) { Val G_84 = default(Val);
G_84 = J.Get(self, N.G, ref S[287]);
_ = J.Set(J.Get(J.Get(G_84, N.state, ref S[290]), N.forge, ref S[291]), N.done, ref S[292], 1d);
_ = J.Set(J.Get(J.Get(self, N.lid, ref S[295]), N.rotation, ref S[296]), N.x, ref S[297], (-1.8d));
if (J.NN(out Val t20, J.Get(G_84, N.applyUpgrades, ref S[298]))) { _ = J.CS(t20, G_84); }
if (J.T(quiet_83)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = M_input.rumble_8(1d, 1d, 600d);
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(self, N.chest, ref S[299]), N.position, ref S[300]), N.clone, ref S[301]), N.setY, ref S[302], (J.Yn(J.Get(J.Get(self, N.chest, ref S[303]), N.position, ref S[304]), ref S[305]) + 1.5d)), J.O(L9, 120d, 16756832d, 9d, 1.4d, 0.6d, 4d));
if (J.NN(out Val t21, J.Get(G_84, N.celebrate, ref S[306]))) { _ = J.CS(t21, G_84, "from the forge chest", "The Forge Gauntlet", "Every spell recharges a quarter faster"); }
_ = Lib.setTimeout(J.F0((_11) => J.M(J.Get(G_84, N.missions, ref S[307]), N.win, ref S[308], "cinder", "forge", J.M(J.M(J.Get(J.Get(self, N.chest, ref S[309]), N.position, ref S[310]), N.clone, ref S[311]), N.add, ref S[312], (Val)new Three.Vector3(0d, 0d, 2.5d)))), 10d);
_ = J.M(G_84, N.save, ref S[313]);
return default(Val);
}
public static Val Forge_22_spawnGuards(Val self) { Val G_85 = default(Val);
Val yc_86 = default(Val);
Val s_87 = default(Val);
G_85 = J.Get(self, N.G, ref S[314]);
yc_86 = J.Add(J.Get(self, N.y0, ref S[315]), J.At(FLOOR_16, 2d));
s_87 = J.Get(G_85, N.scene, ref S[316]);
if (J.T(J.Len(J.Get(self, N.guards, ref S[317])))) { return default(Val);
}
Val mk_88(Val Cls_89, double an_90, double r_91, double up_92) { Val p_93 = (Val)new Three.Vector3((J.Xn(J.Get(self, N.C, ref S[318]), ref S[319]) + (Lib.Cos(an_90) * r_91)), J.Add(yc_86, (Val)(up_92)), (J.Zn(J.Get(self, N.C, ref S[320]), ref S[321]) + (Lib.Sin(an_90) * r_91)));
Val g_94 = J.New(Cls_89, p_93, s_87, "cinder");
_ = J.Set(J.Get(J.Get(g_94, N.obj, ref S[324]), N.userData, ref S[325]), N.level, ref S[326], "cinder");
_ = M_levels.placeNew_13(J.Get(g_94, N.obj, ref S[327]));
_ = J.Set(g_94, N.fearless, ref S[328], true);
_ = J.M(J.Get(G_85, N.gloomlings, ref S[329]), N.push, ref S[330], g_94);
return g_94;
}
_ = J.Set(self, N.guards, ref S[331], J.A(mk_88((Val)M_entities.Gloomshell_82, 0.4d, 6d, 0d), mk_88((Val)M_entities.Gloomshell_82, 3.3d, 6d, 0d), mk_88((Val)M_entities.Gloomling_73, 1.8d, 7d, 0d), mk_88((Val)M_entities.Gloomling_73, 4.9d, 6.5d, 0d), mk_88((Val)M_entities.Gloomwing_85, 1d, 7d, 3d), mk_88((Val)M_entities.Gloomwing_85, 4.2d, 7d, 3d)));
_ = J.M(J.Get(G_85, N.ui, ref S[332]), N.banner, ref S[333], "the top of the forge", "The forge garrison", "Clear them all");
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
return default(Val);
}
public static Val Forge_22_cellAt(Val self, Val x_95, Val z_96) { return (J.T(out Val t23, J.M(J.Get(self, N.cells, ref S[334]), N.find, ref S[335], J.F1((_15, c_97) => (Val)((Lib.Hypot((J.N(x_95) - J.Xn(J.Get(c_97, N.p, ref S[340]), ref S[341])), (J.N(z_96) - J.Zn(J.Get(c_97, N.p, ref S[342]), ref S[343]))) < CELL_R_20))))) ? t23 : Val.Null);
}
public static Val Forge_22_fireAt(Val self, Val pos_98, Val r_99) { Val G_100 = J.Get(self, N.G, ref S[344]);
if (!J.Eq(J.Get(G_100, N.level, ref S[345]), (Val)("cinder"))) { return (Val)(false);
}
bool hit_101 = false;
if ((!J.T(J.Get(J.Get(J.Get(G_100, N.state, ref S[346]), N.forge, ref S[347]), N.lit, ref S[348])) && (J.N(J.M(pos_98, N.distanceTo, ref S[351], J.Get(self, N.top, ref S[352]))) < J.N(J.Add(r_99, (Val)(2.4d)))))) { _ = J.M(self, N.light, ref S[353]);
_ = (hit_101 = true);
}
{ Arr t24 = J.It(J.Get(self, N.cells, ref S[354])); for (int it24 = 0; it24 < t24.n; it24++) { Val c_102 = t24.a[it24];
{ if ((((J.Gn(c_102, N.cool, ref S[356]) > 0d) && (Lib.Hypot((J.Xn(pos_98, ref S[363]) - J.Xn(J.Get(c_102, N.p, ref S[364]), ref S[365])), (J.Zn(pos_98, ref S[366]) - J.Zn(J.Get(c_102, N.p, ref S[367]), ref S[368]))) < J.N(J.Add(r_99, (Val)(CELL_R_20))))) && (Math.Abs((J.Yn(pos_98, ref S[372]) - J.Yn(J.Get(c_102, N.p, ref S[373]), ref S[374]))) < 2d))) { _ = J.Set(c_102, N.cool, ref S[375], 0d);
_ = (hit_101 = true);
}
} } }
{ Arr t25 = J.It(J.Get(self, N.falls, ref S[376])); for (int it25 = 0; it25 < t25.n; it25++) { Val f_103 = t25.a[it25];
{ if (((((J.N(J.Get(f_103, N.frozen, ref S[378])) > 0d) && (Lib.Hypot((J.Xn(pos_98, ref S[385]) - J.Xn(J.Get(f_103, N.p, ref S[386]), ref S[387])), (J.Zn(pos_98, ref S[388]) - J.Zn(J.Get(f_103, N.p, ref S[389]), ref S[390]))) < J.N(J.Add(r_99, (Val)(1.6d))))) && (J.Yn(pos_98, ref S[394]) > (J.Yn(J.Get(f_103, N.p, ref S[395]), ref S[396]) - 1d))) && (J.Yn(pos_98, ref S[399]) < J.N(J.Add(J.Get(self, N.y0, ref S[400]), J.At(FLOOR_16, 2d)))))) { _ = J.Set(f_103, N.frozen, ref S[401], 0.01d);
_ = (hit_101 = true);
}
} } }
return (Val)(hit_101);
}
public static Val Forge_22_waterAt(Val self, Val pos_104, Val r_105) { Val G_106 = J.Get(self, N.G, ref S[402]);
if (!J.Eq(J.Get(G_106, N.level, ref S[403]), (Val)("cinder"))) { return (Val)(false);
}
bool hit_107 = false;
{ Arr t26 = J.It(J.Get(self, N.cells, ref S[404])); for (int it26 = 0; it26 < t26.n; it26++) { Val c_108 = t26.a[it26];
{ if (((Lib.Hypot((J.Xn(pos_104, ref S[411]) - J.Xn(J.Get(c_108, N.p, ref S[412]), ref S[413])), (J.Zn(pos_104, ref S[414]) - J.Zn(J.Get(c_108, N.p, ref S[415]), ref S[416]))) < J.N(J.Add(r_105, (Val)(CELL_R_20)))) && (Math.Abs((J.Yn(pos_104, ref S[420]) - J.Yn(J.Get(c_108, N.p, ref S[421]), ref S[422]))) < 2.5d))) { if ((J.Gn(c_108, N.cool, ref S[424]) <= 0d)) { _ = M_fx.burst_22(J.Get(c_108, N.p, ref S[425]), J.O(L9, 14d, 14540253d, 3d, 0.8d, 0.6d, 2d));
}
_ = J.Set(c_108, N.cool, ref S[426], COOL_SECS_17);
_ = (hit_107 = true);
}
} } }
{ Arr t27 = J.It(J.Get(self, N.falls, ref S[427])); for (int it27 = 0; it27 < t27.n; it27++) { Val f_109 = t27.a[it27];
{ if ((((Lib.Hypot((J.Xn(pos_104, ref S[434]) - J.Xn(J.Get(f_109, N.p, ref S[435]), ref S[436])), (J.Zn(pos_104, ref S[437]) - J.Zn(J.Get(f_109, N.p, ref S[438]), ref S[439]))) < J.N(J.Add(r_105, (Val)(1.6d)))) && (J.Yn(pos_104, ref S[443]) > (J.Yn(J.Get(f_109, N.p, ref S[444]), ref S[445]) - 1d))) && (J.Yn(pos_104, ref S[448]) < J.N(J.Add(J.Get(self, N.y0, ref S[449]), J.At(FLOOR_16, 2d)))))) { if ((J.N(J.Get(f_109, N.frozen, ref S[451])) <= 0d)) { _ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(f_109, N.p, ref S[452]), N.clone, ref S[453]), N.setY, ref S[454], J.Add(J.Y(J.Get(f_109, N.p, ref S[455]), ref S[456]), J.Get(f_109, N.h, ref S[457]))), J.O(L9, 30d, 14540253d, 4d, 1d, 0.6d, 3d));
_ = J.M(G_106, N.hintOnce, ref S[458], "forge-fall", "Water sets a lavafall into a stone column for a while. Climb!", 8d);
}
_ = J.Set(f_109, N.frozen, ref S[459], FREEZE_SECS_18);
_ = (hit_107 = true);
}
} } }
if (hit_107) { _ = M_audio.sfx_20((Val)("splash"), default(Val));
}
return (Val)(hit_107);
}
public static Val Forge_22_gust(Val self, Val pl_110, Val f_111) { Val G_112 = J.Get(self, N.G, ref S[460]);
if (!J.Eq(J.Get(G_112, N.level, ref S[461]), (Val)("cinder"))) { return default(Val);
}
Val B_113 = J.Get(self, N.bellowsAt, ref S[462]);
double dx_114 = (J.Xn(B_113, ref S[463]) - J.Xn(J.Get(pl_110, N.pos, ref S[464]), ref S[465]));
double dz_115 = (J.Zn(B_113, ref S[466]) - J.Zn(J.Get(pl_110, N.pos, ref S[467]), ref S[468]));
double d_116 = Lib.Hypot(dx_114, dz_115);
if ((((d_116 < 10d) && (Math.Abs((J.Yn(B_113, ref S[472]) - J.Yn(J.Get(pl_110, N.pos, ref S[473]), ref S[474]))) < 4d)) && ((d_116 < 2.5d) || ((((dx_114 * J.Xn(f_111, ref S[477])) + (dz_115 * J.Zn(f_111, ref S[478]))) / d_116) > 0.5d)))) { _ = J.Set(J.Get(J.Get(self, N.bag, ref S[481]), N.scale, ref S[482]), N.y, ref S[483], 0.4d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
if (J.T(J.Get(J.Get(J.Get(G_112, N.state, ref S[484]), N.forge, ref S[485]), N.lit, ref S[486]))) { _ = J.Set(self, N.blast, ref S[487], BLAST_SECS_19);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_input.rumble_8(0.6d, 0.5d, 300d);
_ = J.M(G_112, N.hintOnce, ref S[488], "forge-blast", "The forge roars! Stand in its hot air.", 6d);
} else { _ = J.M(G_112, N.hintOnce, ref S[489], "forge-cold", "The bellows wheeze into a cold forge. Light it first.", 6d);
}
}
return default(Val);
}
public static Val Forge_22_targets(Val self, Val consider_117, Val wantFire_118, Val wantWater_119) { Val G_120 = J.Get(self, N.G, ref S[490]);
if (!J.Eq(J.Get(G_120, N.level, ref S[491]), (Val)("cinder"))) { return default(Val);
}
Val p_121 = J.Get(J.Get(G_120, N.player, ref S[492]), N.pos, ref S[493]);
if ((Lib.Hypot((J.Xn(p_121, ref S[500]) - J.Xn(J.Get(self, N.C, ref S[501]), ref S[502])), (J.Zn(p_121, ref S[503]) - J.Zn(J.Get(self, N.C, ref S[504]), ref S[505]))) > 30d)) { return default(Val);
}
if ((J.T(wantFire_118) && !J.T(J.Get(J.Get(J.Get(G_120, N.state, ref S[506]), N.forge, ref S[507]), N.lit, ref S[508])))) { _ = J.C(consider_117, J.Get(self, N.top, ref S[509]), 0.3d);
}
if (J.T(wantWater_119)) { { Arr t29 = J.It(J.Get(self, N.cells, ref S[510])); for (int it29 = 0; it29 < t29.n; it29++) { Val c_122 = t29.a[it29];
{ if (((J.Gn(c_122, N.cool, ref S[512]) <= 0d) && (Math.Abs((J.Yn(J.Get(c_122, N.p, ref S[516]), ref S[517]) - J.Yn(p_121, ref S[518]))) < 3d))) { _ = J.C(consider_117, J.Get(c_122, N.p, ref S[519]), 0.15d);
}
} } }
{ Arr t30 = J.It(J.Get(self, N.falls, ref S[520])); for (int it30 = 0; it30 < t30.n; it30++) { Val f_123 = t30.a[it30];
{ if (((J.N(J.Get(f_123, N.frozen, ref S[522])) <= 0d) && (Math.Abs((J.Yn(J.Get(f_123, N.p, ref S[526]), ref S[527]) - J.Yn(p_121, ref S[528]))) < 4d))) { _ = J.C(consider_117, J.M(J.M(J.Get(f_123, N.p, ref S[529]), N.clone, ref S[530]), N.setY, ref S[531], Lib.Max((J.Yn(J.Get(f_123, N.p, ref S[532]), ref S[533]) + 1d), (J.Yn(p_121, ref S[534]) + 0.5d))), 0.3d);
}
} } }
}
if (((!J.T(wantFire_118) && !J.T(wantWater_119)) && (Lib.Hypot((J.Xn(p_121, ref S[541]) - J.Xn(J.Get(self, N.bellowsAt, ref S[542]), ref S[543])), (J.Zn(p_121, ref S[544]) - J.Zn(J.Get(self, N.bellowsAt, ref S[545]), ref S[546]))) < 10d))) { _ = J.C(consider_117, J.M(J.M(J.Get(self, N.bellowsAt, ref S[547]), N.clone, ref S[548]), N.setY, ref S[549], (J.Gn(self, N.y0, ref S[550]) + 1d)), 0.3d);
}
return default(Val);
}
public static Val Forge_22_solidHit(Val self, Val p_124) { return (J.T(out Val t31, (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[551]), N.level, ref S[552]), (Val)("cinder")))) ? J.M(J.Get(self, N.falls, ref S[553]), N.some, ref S[554], J.F1((_21, f_125) => (Val)(((((J.N(J.Get(f_125, N.frozen, ref S[556])) <= 0d) && (Lib.Hypot((J.Xn(p_124, ref S[563]) - J.Xn(J.Get(f_125, N.p, ref S[564]), ref S[565])), (J.Zn(p_124, ref S[566]) - J.Zn(J.Get(f_125, N.p, ref S[567]), ref S[568]))) < 1.4d)) && (J.Yn(p_124, ref S[572]) > J.Yn(J.Get(f_125, N.p, ref S[573]), ref S[574]))) && (J.Yn(p_124, ref S[577]) < (J.N(J.Add(J.Get(self, N.y0, ref S[578]), J.At(FLOOR_16, 2d))) - 1d)))))) : t31);
}
public static Val Forge_22_interact(Val self, Val pl_126) { Val G_127 = J.Get(self, N.G, ref S[579]);
if ((!J.Eq(J.Get(G_127, N.level, ref S[580]), (Val)("cinder")) || J.T(J.Get(J.Get(J.Get(G_127, N.state, ref S[581]), N.forge, ref S[582]), N.done, ref S[583])))) { return Val.Null;
}
Val c_128 = J.Get(J.Get(self, N.chest, ref S[584]), N.position, ref S[585]);
if (((Lib.Hypot((J.Xn(pl_126, ref S[590]) - J.Xn(c_128, ref S[591])), (J.Zn(pl_126, ref S[592]) - J.Zn(c_128, ref S[593]))) > 2.6d) || (Math.Abs((J.Yn(pl_126, ref S[596]) - J.Yn(c_128, ref S[597]))) > 2d))) { return Val.Null;
}
if (J.T(J.M(J.Get(self, N.guards, ref S[598]), N.some, ref S[599], J.F1((_23, g_129) => (Val)(!J.T(J.Get(g_129, N.dead, ref S[600]))))))) { return J.O(L10, "The chest is sealed while the garrison stands", J.F0((_24) => { return default(Val);
}));
}
return J.O(L10, "<span class=\"btn x\">X</span> Open the chest", J.F0((_25) => J.M(self, N.openChest, ref S[601])));
}
public static Val Forge_22_update(Val self, Val dt_130) { Val G_131 = J.Get(self, N.G, ref S[602]);
if (!J.Eq(J.Get(G_131, N.level, ref S[603]), (Val)("cinder"))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[605], J.Add(J.Get(self, N.t, ref S[604]), dt_130));
Val pl_132 = J.Get(G_131, N.player, ref S[606]);
Val p_133 = J.Get(pl_132, N.pos, ref S[607]);
Val F_134 = J.Get(J.Get(G_131, N.state, ref S[608]), N.forge, ref S[609]);
double y0_135 = J.Gn(self, N.y0, ref S[610]);
bool near_136 = (Lib.Hypot((J.Xn(p_133, ref S[617]) - J.Xn(J.Get(self, N.C, ref S[618]), ref S[619])), (J.Zn(p_133, ref S[620]) - J.Zn(J.Get(self, N.C, ref S[621]), ref S[622]))) < 13d);
if (((!J.T(J.Get(F_134, N.seen, ref S[623])) && near_136) && (J.Yn(p_133, ref S[625]) > (y0_135 - 1d)))) { _ = J.Set(F_134, N.seen, ref S[626], 1d);
_ = J.M(J.Get(G_131, N.ui, ref S[627]), N.banner, ref S[628], "south-east of the hub", "The Ember Forge", "Cool, kindle, blow, climb");
_ = J.M(G_131, N.save, ref S[629]);
}
{ Arr t33 = J.It(J.Get(self, N.cells, ref S[630])); for (int it33 = 0; it33 < t33.n; it33++) { Val c_139 = t33.a[it33];
{ if ((J.Gn(c_139, N.cool, ref S[632]) > 0d)) { _ = J.Set(c_139, N.cool, ref S[634], (J.Gn(c_139, N.cool, ref S[633]) - J.N(dt_130)));
if ((J.Gn(c_139, N.cool, ref S[636]) <= 0d)) { _ = M_audio.sfx_20((Val)("burn"), default(Val));
}
}
bool hot_140 = (J.Gn(c_139, N.cool, ref S[638]) <= 0d);
_ = J.Set(J.Get(c_139, N.m, ref S[642]), N.material, ref S[643], (hot_140 ? J.Get(self, N.lavaM, ref S[640]) : J.Get(self, N.crustM, ref S[641])));
if ((hot_140 && (Lib.Random() < (J.N(dt_130) * 0.6d)))) { _ = M_fx.spawn_19(J.M(v3_21, N.set, ref S[644], (J.Xn(J.Get(c_139, N.p, ref S[645]), ref S[646]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(J.Get(c_139, N.p, ref S[647]), ref S[648]) + 0.1d), (J.Zn(J.Get(c_139, N.p, ref S[649]), ref S[650]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L11, 0d, 2d, 0d), J.O(L12, 16747056d, 0.7d, 0.3d));
}
} } }
Val cell_137 = (((near_136 && J.T(J.Get(pl_132, N.grounded, ref S[651]))) && !J.T(J.Get(pl_132, N.standingOn, ref S[652]))) ? J.M(self, N.cellAt, ref S[653], J.X(p_133, ref S[654]), J.Z(p_133, ref S[655])) : Val.Null);
if (((J.T(cell_137) && (J.Gn(cell_137, N.cool, ref S[657]) <= 0d)) && (J.Yn(p_133, ref S[661]) < (J.Yn(J.Get(cell_137, N.p, ref S[662]), ref S[663]) + 0.6d)))) { if ((J.Set(self, N.burnT, ref S[667], (J.Gn(self, N.burnT, ref S[666]) - J.N(dt_130))) <= 0d)) { _ = J.Set(self, N.burnT, ref S[668], 0.6d);
_ = J.M(pl_132, N.hurt, ref S[669], p_133, G_131);
_ = J.M(G_131, N.hintOnce, ref S[670], "forge-lava", "Lava! Water cools it to stone for a while.", 6d);
Val d_141 = (J.T(out Val t35, J.Get(self, N.safe, ref S[671])) ? t35 : J.Get(self, N.from, ref S[672]));
_ = J.M(pl_132, N.teleport, ref S[673], J.M(J.M(d_141, N.clone, ref S[674]), N.setY, ref S[675], (J.Yn(d_141, ref S[676]) + 0.3d)));
_ = J.M(J.Get(pl_132, N.vel, ref S[677]), N.set, ref S[678], 0d, 0d, 0d);
if (J.NN(out Val t36, J.Get(G_131, N.snapCamera, ref S[679]))) { _ = J.CS(t36, G_131); }
}
} else if (((((near_136 && J.T(J.Get(pl_132, N.grounded, ref S[680]))) && !J.T(J.Get(pl_132, N.standingOn, ref S[681]))) && !J.T(J.M(self, N.cellAt, ref S[682], J.X(p_133, ref S[683]), J.Z(p_133, ref S[684])))) && (J.Yn(p_133, ref S[686]) < (y0_135 + 2d)))) { _ = J.M(J.Set(self, N.safe, ref S[688], (J.T(out Val t37, J.Get(self, N.safe, ref S[687])) ? t37 : (Val)new Three.Vector3())), N.copy, ref S[689], p_133);
}

bool lit_138 = !!J.T(J.Get(F_134, N.lit, ref S[690]));
_ = J.M(J.Get(J.Get(self, N.flame, ref S[691]), N.scale, ref S[692]), N.setScalar, ref S[693], (lit_138 ? ((J.Gn(self, N.blast, ref S[695]) > 0d) ? (6d + Lib.Sin((J.N(J.Get(self, N.t, ref S[696])) * 20d))) : (2.6d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[697])) * 7d)) * 0.3d))) : 0.01d));
_ = J.Set(J.Tmp(out Val t38, J.Get(J.Get(self, N.bag, ref S[698]), N.scale, ref S[699])), N.y, ref S[704], (J.Yn(t38, ref S[700]) + ((1d - J.Yn(J.Get(J.Get(self, N.bag, ref S[701]), N.scale, ref S[702]), ref S[703])) * Lib.Min(1d, (J.N(dt_130) * 3d)))));
if ((J.Gn(self, N.blast, ref S[706]) > 0d)) { _ = J.Set(self, N.blast, ref S[708], (J.Gn(self, N.blast, ref S[707]) - J.N(dt_130)));
if ((Lib.Random() < (J.N(dt_130) * 40d))) { _ = M_fx.spawn_19(J.M(v3_21, N.set, ref S[709], (J.Xn(J.Get(self, N.forgeAt, ref S[710]), ref S[711]) + ((Lib.Random() - 0.5d) * 3d)), (y0_135 + 2d), (J.Zn(J.Get(self, N.forgeAt, ref S[712]), ref S[713]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L11, 0d, (9d + (Lib.Random() * 4d)), 0d), J.O(L12, 16752704d, 1.2d, 0.45d));
}
if ((((Lib.Hypot((J.Xn(p_133, ref S[720]) - J.Xn(J.Get(self, N.forgeAt, ref S[721]), ref S[722])), (J.Zn(p_133, ref S[723]) - J.Zn(J.Get(self, N.forgeAt, ref S[724]), ref S[725]))) < 2.6d) && (J.Yn(p_133, ref S[727]) > (y0_135 + 0.8d))) && (J.Yn(p_133, ref S[729]) < J.N(J.Add(J.Add((Val)(y0_135), J.At(FLOOR_16, 1d)), (Val)(3d)))))) { _ = J.Set(pl_132, N.lift, ref S[731], Lib.Max(J.N(J.Get(pl_132, N.lift, ref S[730])), 11d));
}
}
{ Arr t39 = J.It(J.Get(self, N.falls, ref S[732])); for (int it39 = 0; it39 < t39.n; it39++) { Val f_142 = t39.a[it39];
{ if ((J.N(J.Get(f_142, N.frozen, ref S[734])) > 0d)) { _ = J.Set(f_142, N.frozen, ref S[736], (J.N(J.Get(f_142, N.frozen, ref S[735])) - J.N(dt_130)));
if ((J.N(J.Get(f_142, N.frozen, ref S[738])) <= 0d)) { _ = M_audio.sfx_20((Val)("burn"), default(Val));
bool on_145 = J.Eq(J.Get(pl_132, N.standingOn, ref S[739]), J.Get(f_142, N.plat, ref S[740]));
if (on_145) { _ = J.Set(J.Get(pl_132, N.vel, ref S[742]), N.y, ref S[743], 6d);
}
}
}
bool fr_143 = (J.N(J.Get(f_142, N.frozen, ref S[745])) > 0d);
double i_144 = J.N(J.M(J.Get(G_131, N.platforms, ref S[746]), N.indexOf, ref S[747], J.Get(f_142, N.plat, ref S[748])));
if ((fr_143 && (i_144 < 0d))) { _ = J.M(J.Get(G_131, N.platforms, ref S[749]), N.push, ref S[750], J.Get(f_142, N.plat, ref S[751]));
}
if ((!fr_143 && (i_144 >= 0d))) { _ = J.M(J.Get(G_131, N.platforms, ref S[752]), N.splice, ref S[753], i_144, 1d);
}
_ = J.Set(J.Get(f_142, N.col, ref S[755]), N.visible, ref S[756], fr_143);
_ = J.Set(J.Get(f_142, N.fall, ref S[760]), N.visible, ref S[761], (!fr_143 || (J.N(J.Get(f_142, N.frozen, ref S[759])) < 0d)));
_ = J.Set(J.Get(J.Get(f_142, N.fall, ref S[764]), N.scale, ref S[765]), N.y, ref S[766], 1d);
if (fr_143) { _ = J.Set(J.Get(f_142, N.fall, ref S[768]), N.visible, ref S[769], false);
}
if (((((!fr_143 && (Lib.Hypot((J.Xn(p_133, ref S[776]) - J.Xn(J.Get(f_142, N.p, ref S[777]), ref S[778])), (J.Zn(p_133, ref S[779]) - J.Zn(J.Get(f_142, N.p, ref S[780]), ref S[781]))) < 1.5d)) && (J.Yn(p_133, ref S[785]) > (J.Yn(J.Get(f_142, N.p, ref S[786]), ref S[787]) - 0.5d))) && (J.Yn(p_133, ref S[789]) < (J.N(J.Add((Val)(y0_135), J.At(FLOOR_16, 2d))) - 1d))) && (J.Set(self, N.burnT, ref S[793], (J.Gn(self, N.burnT, ref S[792]) - J.N(dt_130))) <= 0d))) { _ = J.Set(self, N.burnT, ref S[794], 0.8d);
_ = J.M(pl_132, N.hurt, ref S[795], J.Get(f_142, N.p, ref S[796]), G_131);
double dx_146 = (J.Xn(p_133, ref S[797]) - J.Xn(J.Get(f_142, N.p, ref S[798]), ref S[799]));
double dz_147 = (J.Zn(p_133, ref S[800]) - J.Zn(J.Get(f_142, N.p, ref S[801]), ref S[802]));
double d_148 = (J.T(out double t46, Lib.Hypot(dx_146, dz_147)) ? t46 : 1d);
_ = J.Set(J.Get(pl_132, N.vel, ref S[804]), N.x, ref S[805], ((dx_146 / d_148) * 8d));
_ = J.Set(J.Get(pl_132, N.vel, ref S[807]), N.z, ref S[808], ((dz_147 / d_148) * 8d));
}
} } }
if (((!J.T(J.Get(F_134, N.done, ref S[809])) && near_136) && (J.Yn(p_133, ref S[811]) > (J.N(J.Add((Val)(y0_135), J.At(FLOOR_16, 2d))) - 1d)))) { _ = J.M(self, N.spawnGuards, ref S[812]);
if (((J.T(J.Len(J.Get(self, N.guards, ref S[813]))) && J.T(J.M(J.Get(self, N.guards, ref S[814]), N.every, ref S[815], J.F1((_27, g_149) => J.Get(g_149, N.dead, ref S[816]))))) && !J.T(J.Get(self, N.cleared, ref S[817])))) { _ = J.Set(self, N.cleared, ref S[818], true);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(G_131, N.ui, ref S[819]), N.banner, ref S[820], "the garrison falls", "The chest unseals", "");
}
}
if (((((J.Yn(p_133, ref S[822]) < (J.N(J.Add((Val)(y0_135), J.At(FLOOR_16, 2d))) - 6d)) && J.T(J.Len(J.Get(self, N.guards, ref S[823])))) && !J.T(J.Get(F_134, N.done, ref S[824]))) && J.T(J.M(J.Get(self, N.guards, ref S[825]), N.some, ref S[826], J.F1((_28, g_150) => (Val)(!J.T(J.Get(g_150, N.dead, ref S[827])))))))) { { Arr t49 = J.It(J.Get(self, N.guards, ref S[828])); for (int it49 = 0; it49 < t49.n; it49++) { Val g_151 = t49.a[it49];
{ _ = J.Set(g_151, N.dead, ref S[829], true);
_ = J.Set(J.Get(g_151, N.obj, ref S[831]), N.visible, ref S[832], false);
} } }
_ = J.Set(self, N.guards, ref S[833], J.A());
}
_ = J.M(J.Get(J.Get(self, N.glow, ref S[834]), N.scale, ref S[835]), N.setScalar, ref S[836], ((!J.T(J.Get(F_134, N.done, ref S[837])) && J.T(J.Get(self, N.cleared, ref S[838]))) ? (4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[839])) * 3d)) * 0.5d)) : 0.01d));
return default(Val);
}
}
}

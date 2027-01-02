// Written by unity/tools/translate from src/vault.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_vault {
static readonly Site[] S = new Site[451];
static readonly Lit L0 = new Lit(N.color, N.flatShading);
static readonly Lit L1 = new Lit(N.color, N.transparent, N.opacity, N.emissive);
static readonly Lit L2 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.@base, N.top, N.step);
static readonly Lit L6 = new Lit(N.at, N.@base, N.top, N.w, N.bowl);
static readonly Lit L7 = new Lit(N.p, N.m, N.col, N.hp);
static readonly Lit L8 = new Lit(N.color, N.emissive);
static readonly Lit L9 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L10 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L11 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L12 = new Lit(N.html, N.act);
public static Val FLOOR_16;
public static readonly Cls Vault_17 = new Cls("Vault");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; FLOOR_16 = default(Val); }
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
Vault_17.Setup(default(Val));
Vault_17.ctor = (Fn)J.F1(Vault_17_ctor).o;
Vault_17.Method(N.melt, J.F0(Vault_17_melt));
Vault_17.Method(N.restore, J.F0(Vault_17_restore));
Vault_17.Method(N.openChest, J.F1(Vault_17_openChest));
Vault_17.Method(N.spawnGuards, J.F0(Vault_17_spawnGuards));
Vault_17.Method(N.fireAt, J.F2(Vault_17_fireAt));
Vault_17.Method(N.waterAt, J.F0(Vault_17_waterAt));
Vault_17.Method(N.gust, J.F0(Vault_17_gust));
Vault_17.Method(N.solidHit, J.F1(Vault_17_solidHit));
Vault_17.Method(N.targets, J.F2(Vault_17_targets));
Vault_17.Method(N.interact, J.F1(Vault_17_interact));
Vault_17.Method(N.update, J.F1(Vault_17_update));
return default(Val);
}
public static Val Vault_17_ctor(Val self, Val G_18) { Val s_19 = default(Val);
Val R_20 = default(Val);
Val C_22 = default(Val);
double y0_23 = default(double);
Val stone_25 = default(Val);
Val frost_26 = default(Val);
Val dir_29 = default(Val);
Val side_35 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_18);
s_19 = J.Get(G_18, N.scene, ref S[1]);
R_20 = J.Get(G_18, N.rime, ref S[2]);
_ = J.Set(J.Get(G_18, N.state, ref S[6]), N.vault, ref S[7], (J.T(out Val t2, J.Get(J.Get(G_18, N.state, ref S[4]), N.vault, ref S[5])) ? t2 : (Val)J.O0()));
Val I_21 = J.M(M_world.ISLANDS_128, N.find, ref S[8], J.F1((_2, i_37) => (Val)(J.Eq(J.Get(i_37, N.id, ref S[9]), (Val)("rvault")))));
C_22 = J.Set(self, N.C, ref S[12], (Val)new Three.Vector3(J.Get(I_21, N.cx, ref S[10]), 0d, J.Get(I_21, N.cz, ref S[11])));
_ = J.Set(C_22, N.y, ref S[16], M_world.groundAt_145(J.Xn(C_22, ref S[13]), J.Zn(C_22, ref S[14]), (J.Gn(I_21, N.cy, ref S[15]) + 10d)));
y0_23 = J.N(J.Set(self, N.y0, ref S[18], J.Y(C_22, ref S[17])));
Val lv_24(Val o_38) { _ = J.Set(J.Get(o_38, N.userData, ref S[20]), N.level, ref S[21], "rime");
_ = J.M(s_19, N.add, ref S[22], o_38);
return o_38;
}
stone_25 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 9082536d, true)));
frost_26 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 13625076d, true)));
Val iceM_27 = (Val)new Three.MeshLambertMaterial(J.O(L1, 12577023d, true, 0.75d, 1718858d));
Val home_28 = J.M(M_world.ISLANDS_128, N.find, ref S[23], J.F1((_4, i_39) => (Val)(J.Eq(J.Get(i_39, N.id, ref S[24]), (Val)("rime")))));
dir_29 = J.M((Val)new Three.Vector3((J.Xn(C_22, ref S[25]) - J.Gn(home_28, N.cx, ref S[26])), 0d, (J.Zn(C_22, ref S[27]) - J.N(J.Get(home_28, N.cz, ref S[28])))), N.normalize, ref S[29]);
double reach_30 = 0d;
{ double d_40 = 20d;
for (; (d_40 < ((J.N(J.Get(home_28, N.R, ref S[32])) * J.N(J.Get(home_28, N.S, ref S[33]))) + 4d)); _ = (d_40 += 0.5d)) { { Val q_41 = J.M((Val)new Three.Vector3(J.Get(home_28, N.cx, ref S[34]), 0d, J.Get(home_28, N.cz, ref S[35])), N.addScaledVector, ref S[36], dir_29, d_40);
if ((M_world.groundAt_145(J.Xn(q_41, ref S[41]), J.Zn(q_41, ref S[42]), (J.Gn(home_28, N.cy, ref S[43]) + 14d)) > (J.Gn(home_28, N.cy, ref S[44]) - 2.5d))) { _ = (reach_30 = d_40);
}
} } }
Val a_31 = J.M((Val)new Three.Vector3(J.Get(home_28, N.cx, ref S[45]), 0d, J.Get(home_28, N.cz, ref S[46])), N.addScaledVector, ref S[47], dir_29, (reach_30 - 1.5d));
Val b_32 = J.M(J.M(C_22, N.clone, ref S[48]), N.addScaledVector, ref S[49], dir_29, ((-J.N(J.Get(I_21, N.R, ref S[50]))) + 1.5d));
_ = J.Set(a_31, N.y, ref S[54], M_world.groundAt_145(J.Xn(a_31, ref S[51]), J.Zn(a_31, ref S[52]), (J.Gn(home_28, N.cy, ref S[53]) + 14d)));
if (!Lib.isFinite(J.Y(a_31, ref S[55]))) { _ = J.Set(a_31, N.y, ref S[57], J.Get(home_28, N.cy, ref S[56]));
}
_ = J.Set(self, N.from, ref S[58], a_31);
double ns_33 = Math.Ceiling((Lib.Hypot((J.Xn(b_32, ref S[59]) - J.Xn(a_31, ref S[60])), (J.Zn(b_32, ref S[61]) - J.Zn(a_31, ref S[62]))) / 2.9d));
{ double k_42 = 1d;
for (; (k_42 < ns_33); k_42++) { { Val p_43 = J.M(J.M(a_31, N.clone, ref S[63]), N.lerp, ref S[64], b_32, (k_42 / ns_33));
_ = J.Set(p_43, N.y, ref S[67], ((J.Yn(a_31, ref S[65]) + (((y0_23 - J.Yn(a_31, ref S[66])) * k_42) / ns_33)) + 0.2d));
Val m_44 = lv_24((Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.6d, 1.2d, 1.4d, 7d), stone_25));
_ = J.M(J.M(J.Get(m_44, N.position, ref S[68]), N.copy, ref S[69], p_43), N.setY, ref S[70], (J.Yn(p_43, ref S[71]) - 0.7d));
_ = J.M(J.Get(G_18, N.platforms, ref S[72]), N.push, ref S[73], J.O(L2, J.X(p_43, ref S[74]), J.Z(p_43, ref S[75]), 1.6d, J.Y(p_43, ref S[76]), (J.Yn(p_43, ref S[77]) - 0.4d), true));
} } }
_ = J.M(J.A(1d, 2d), N.forEach, ref S[78], J.F1((_5, k_45) => { Val y_46 = J.Add((Val)(y0_23), J.GetK(FLOOR_16, k_45));
double r_47 = 10d;
Val g_48 = lv_24((Val)new Three.Group());
_ = J.M(J.Get(g_48, N.position, ref S[79]), N.set, ref S[80], J.X(C_22, ref S[81]), y_46, J.Z(C_22, ref S[82]));
Val disc_49 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_47, (r_47 * 0.88d), 1.2d, 24d), stone_25);
_ = J.Set(J.Get(disc_49, N.position, ref S[84]), N.y, ref S[85], (-0.6d));
_ = J.Set(disc_49, N.castShadow, ref S[87], J.Set(disc_49, N.receiveShadow, ref S[86], true));
_ = J.M(g_48, N.add, ref S[88], disc_49);
Val rim_50 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(r_47, 0.25d, 5d, 32d), frost_26);
_ = J.Set(J.Get(rim_50, N.rotation, ref S[90]), N.x, ref S[91], (Math.PI / 2d));
_ = J.M(g_48, N.add, ref S[92], rim_50);
_ = J.M(J.Get(G_18, N.platforms, ref S[93]), N.push, ref S[94], J.O(L2, J.X(C_22, ref S[95]), J.Z(C_22, ref S[96]), r_47, y_46, (J.N(y_46) - 0.4d), true));
return default(Val);
}));
{ double k_51 = 0d;
for (; (k_51 < 5d); k_51++) { { double an_52 = (((k_51 / 5d) * 6.283d) + 0.5d);
double x_53 = (J.Xn(C_22, ref S[97]) + (Lib.Cos(an_52) * 10.4d));
double z_54 = (J.Zn(C_22, ref S[98]) + (Lib.Sin(an_52) * 10.4d));
Val col_55 = lv_24((Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.8d, 1d, J.Add(J.At(FLOOR_16, 2d), (Val)(2d)), 6d), frost_26));
_ = J.M(J.Get(col_55, N.position, ref S[99]), N.set, ref S[100], x_53, (y0_23 + (J.N(J.At(FLOOR_16, 2d)) / 2d)), z_54);
_ = J.M(M_world.colliders_155, N.push, ref S[101], J.O(L3, x_53, z_54, 1d, J.Add(J.Add((Val)(y0_23), J.At(FLOOR_16, 2d)), (Val)(1d))));
} } }
Val beam_34 = M_fx.lightBeam_29((Val)(12577023d), 30d, 1.2d);
_ = J.M(J.Get(beam_34, N.position, ref S[102]), N.set, ref S[103], J.X(C_22, ref S[104]), J.Add((Val)(y0_23), J.At(FLOOR_16, 2d)), J.Z(C_22, ref S[105]));
_ = J.Set(J.Get(beam_34, N.userData, ref S[107]), N.level, ref S[108], "rime");
_ = J.M(s_19, N.add, ref S[109], beam_34);
side_35 = (Val)new Three.Vector3((-J.Zn(dir_29, ref S[110])), 0d, J.X(dir_29, ref S[111]));
_ = J.Set(self, N.pillars, ref S[155], J.M(J.A(0d, 1d), N.map, ref S[112], J.F1((_6, k_56) => { Val at_57 = J.M(J.M(J.M(C_22, N.clone, ref S[113]), N.addScaledVector, ref S[114], side_35, (J.T(k_56) ? (-4.5d) : 4.5d)), N.addScaledVector, ref S[115], dir_29, (J.T(k_56) ? (-2d) : 2d));
Val base_58 = J.Add((Val)(y0_23), J.GetK(FLOOR_16, k_56));
Val top_59 = J.Add((Val)(y0_23), J.GetK(FLOOR_16, J.Add(k_56, (Val)(1d))));
double r_60 = 2.4d;
Val col_61 = lv_24((Val)new Three.Mesh((Val)new Three.CylinderGeometry((r_60 * 0.96d), (r_60 * 1.06d), (J.N(top_59) - J.N(base_58)), 8d, 4d), frost_26));
_ = J.M(J.Get(col_61, N.position, ref S[116]), N.set, ref S[117], J.X(at_57, ref S[118]), (J.N(J.Add(base_58, top_59)) / 2d), J.Z(at_57, ref S[119]));
_ = J.Set(col_61, N.castShadow, ref S[120], true);
_ = J.M(J.Get(G_18, N.platforms, ref S[121]), N.push, ref S[122], J.O(L2, J.X(at_57, ref S[123]), J.Z(at_57, ref S[124]), r_60, top_59, base_58, true));
_ = J.M(M_world.colliders_155, N.push, ref S[125], J.O(L4, J.X(at_57, ref S[126]), J.Z(at_57, ref S[127]), r_60, top_59, true));
Val w_62 = J.O(L5, J.X(at_57, ref S[128]), J.Z(at_57, ref S[129]), r_60, base_58, top_59, 0.8d);
_ = J.M(J.Get(R_20, N.walls, ref S[130]), N.push, ref S[131], w_62);
Val bp_63 = J.M(J.M(at_57, N.clone, ref S[132]), N.addScaledVector, ref S[133], dir_29, 3.4d);
_ = J.Set(bp_63, N.y, ref S[134], base_58);
Val bowl_64 = J.New((Val)M_entities.Brazier_53, ("vault" + J.S(k_56)), bp_63, s_19);
_ = J.M(J.Get(J.Get(bowl_64, N.obj, ref S[135]), N.scale, ref S[136]), N.setScalar, ref S[137], 0.72d);
_ = J.Set(J.Get(bowl_64, N.top, ref S[139]), N.y, ref S[140], J.Add(base_58, (Val)((2.6d * 0.72d))));
_ = J.Set(J.Get(J.Get(bowl_64, N.obj, ref S[143]), N.userData, ref S[144]), N.level, ref S[145], "rime");
_ = J.Set(bowl_64, N.isle, ref S[146], "rime");
_ = J.Set(J.Get(bowl_64, N.beacon, ref S[148]), N.visible, ref S[149], false);
_ = J.Set(bowl_64, N.life, ref S[150], 0d);
_ = J.M(J.Get(R_20, N.bowls, ref S[151]), N.push, ref S[152], bowl_64);
_ = J.M(J.Get(G_18, N.allLamps, ref S[153]), N.push, ref S[154], bowl_64);
return J.O(L6, at_57, base_58, top_59, w_62, bowl_64);
})));
{ Val p_65 = J.M(J.M(J.Get(J.At(J.Get(self, N.pillars, ref S[156]), 1d), N.at, ref S[157]), N.clone, ref S[158]), N.addScaledVector, ref S[159], dir_29, (3.4d + 2.6d));
_ = J.Set(p_65, N.y, ref S[160], J.Add((Val)(y0_23), J.At(FLOOR_16, 1d)));
Val m_66 = lv_24((Val)new Three.Mesh((Val)new Three.BoxGeometry(6d, 3.6d, 1.2d), iceM_27));
_ = J.M(J.M(J.Get(m_66, N.position, ref S[161]), N.copy, ref S[162], p_65), N.setY, ref S[163], (J.Yn(p_65, ref S[164]) + 1.8d));
_ = J.Set(J.Get(m_66, N.rotation, ref S[168]), N.y, ref S[169], Lib.Atan2(J.Xn(dir_29, ref S[166]), J.Zn(dir_29, ref S[167])));
Val glow_67 = M_fx.glowSprite_24((Val)(12577023d), 3d, 0.4d);
_ = J.M(m_66, N.add, ref S[170], glow_67);
_ = J.Set(self, N.block, ref S[174], J.O(L7, p_65, m_66, J.O(L3, J.X(p_65, ref S[171]), J.Z(p_65, ref S[172]), 2.6d, (J.Yn(p_65, ref S[173]) + 3.6d)), 3d));
_ = J.M(M_world.colliders_155, N.push, ref S[175], J.Get(J.Get(self, N.block, ref S[176]), N.col, ref S[177]));
}
Val yc_36 = J.Add((Val)(y0_23), J.At(FLOOR_16, 2d));
_ = J.Set(self, N.chest, ref S[178], lv_24((Val)new Three.Group()));
_ = J.M(J.Get(J.Get(self, N.chest, ref S[179]), N.position, ref S[180]), N.set, ref S[181], J.X(C_22, ref S[182]), yc_36, J.Z(C_22, ref S[183]));
{ Val wood_68 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 4866128d, true)));
Val silver_69 = (Val)new Three.MeshLambertMaterial(J.O(L8, 14674687d, 1714746d));
Val box_70 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, 1d, 1.2d), wood_68);
_ = J.Set(J.Get(box_70, N.position, ref S[185]), N.y, ref S[186], 0.5d);
_ = J.M(J.Get(self, N.chest, ref S[187]), N.add, ref S[188], box_70);
_ = J.Set(self, N.lid, ref S[189], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.lid, ref S[190]), N.position, ref S[191]), N.set, ref S[192], 0d, 1d, (-0.6d));
_ = J.M(J.Get(self, N.chest, ref S[193]), N.add, ref S[194], J.Get(self, N.lid, ref S[195]));
Val lid_71 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, 0.4d, 1.2d), wood_68);
_ = J.M(J.Get(lid_71, N.position, ref S[196]), N.set, ref S[197], 0d, 0.2d, 0.6d);
_ = J.M(J.Get(self, N.lid, ref S[198]), N.add, ref S[199], lid_71);
Val band_72 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.86d, 0.12d, 1.26d), silver_69);
_ = J.M(J.Get(band_72, N.position, ref S[200]), N.set, ref S[201], 0d, 0.42d, 0.6d);
_ = J.M(J.Get(self, N.lid, ref S[202]), N.add, ref S[203], band_72);
_ = J.Set(self, N.glow, ref S[204], M_fx.glowSprite_24((Val)(12577023d), 0.01d, 0.8d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[207]), N.position, ref S[208]), N.y, ref S[209], 1.4d);
_ = J.M(J.Get(self, N.chest, ref S[210]), N.add, ref S[211], J.Get(self, N.glow, ref S[212]));
_ = J.M(M_world.colliders_155, N.push, ref S[213], J.O(L9, J.X(C_22, ref S[214]), J.Z(C_22, ref S[215]), 1.1d, J.Add(yc_36, (Val)(1.2d)), (J.N(yc_36) - 1d)));
}
_ = J.Set(self, N.guards, ref S[216], J.A());
_ = J.Set(self, N.t, ref S[217], 0d);
_ = J.Set(R_20, N.deepCold, ref S[228], J.F1((_7, p_73) => (Val)(((Lib.Hypot((J.Xn(p_73, ref S[222]) - J.Xn(C_22, ref S[223])), (J.Zn(p_73, ref S[224]) - J.Zn(C_22, ref S[225]))) < 15d) && (J.Yn(p_73, ref S[227]) > (y0_23 - 6d))))));
_ = J.M(J.Get(G_18, N.missions, ref S[229]), N.extra, ref S[230], "rime", "vault", "Brave the Frost Vault", J.F0((_8) => (Val)(!!J.T(J.Get(J.Get(J.Get(G_18, N.state, ref S[231]), N.vault, ref S[232]), N.seen, ref S[233])))));
return default(Val);
}
public static Val Vault_17_melt(Val self) { Val B_74 = J.Get(self, N.block, ref S[234]);
if (!J.T(J.Get(J.Get(B_74, N.m, ref S[235]), N.visible, ref S[236]))) { return default(Val);
}
_ = J.Set(J.Get(B_74, N.m, ref S[238]), N.visible, ref S[239], false);
double i_75 = J.N(J.M(M_world.colliders_155, N.indexOf, ref S[240], J.Get(B_74, N.col, ref S[241])));
if ((i_75 >= 0d)) { _ = J.M(M_world.colliders_155, N.splice, ref S[242], i_75, 1d);
}
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(B_74, N.m, ref S[243]), N.position, ref S[244]), J.O(L10, 40d, 12577023d, 6d, 0.9d, 0.5d, 2d));
return default(Val);
}
public static Val Vault_17_restore(Val self) { if (J.T(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[245]), N.state, ref S[246]), N.vault, ref S[247]), N.ice, ref S[248]))) { _ = J.M(self, N.melt, ref S[249]);
}
if (J.T(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[250]), N.state, ref S[251]), N.vault, ref S[252]), N.done, ref S[253]))) { _ = J.M(self, N.openChest, ref S[254], true);
}
return default(Val);
}
public static Val Vault_17_openChest(Val self, Val quiet_76) { Val G_77 = default(Val);
G_77 = J.Get(self, N.G, ref S[255]);
Val V_78 = J.Get(J.Get(G_77, N.state, ref S[256]), N.vault, ref S[257]);
bool first_79 = !J.T(J.Get(V_78, N.done, ref S[258]));
_ = J.Set(V_78, N.done, ref S[259], 1d);
_ = J.Set(J.Get(J.Get(self, N.lid, ref S[262]), N.rotation, ref S[263]), N.x, ref S[264], (-1.8d));
if (J.T(quiet_76)) { return default(Val);
}
if (first_79) { _ = J.Set(J.Tmp(out Val t16, J.Get(G_77, N.state, ref S[265])), N.maxHp, ref S[267], (J.Gn(t16, N.maxHp, ref S[266]) + 1d));
_ = J.Set(J.Get(G_77, N.player, ref S[271]), N.maxHp, ref S[272], J.Get(J.Get(G_77, N.state, ref S[269]), N.maxHp, ref S[270]));
_ = J.Set(J.Get(G_77, N.player, ref S[276]), N.hp, ref S[277], J.Get(J.Get(G_77, N.player, ref S[274]), N.maxHp, ref S[275]));
}
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = M_input.rumble_8(1d, 1d, 600d);
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(self, N.chest, ref S[278]), N.position, ref S[279]), N.clone, ref S[280]), N.setY, ref S[281], (J.Yn(J.Get(J.Get(self, N.chest, ref S[282]), N.position, ref S[283]), ref S[284]) + 1.5d)), J.O(L10, 120d, 12577023d, 9d, 1.4d, 0.6d, 4d));
if (J.NN(out Val t19, J.Get(G_77, N.celebrate, ref S[285]))) { _ = J.CS(t19, G_77, "from the vault chest", "The Hearth Amulet", "One more heart, warm against the cold"); }
_ = Lib.setTimeout(J.F0((_12) => J.M(J.Get(G_77, N.missions, ref S[286]), N.win, ref S[287], "rime", "vault", J.M(J.M(J.Get(J.Get(self, N.chest, ref S[288]), N.position, ref S[289]), N.clone, ref S[290]), N.add, ref S[291], (Val)new Three.Vector3(0d, 0d, 2.5d)))), 10d);
_ = J.M(G_77, N.save, ref S[292]);
return default(Val);
}
public static Val Vault_17_spawnGuards(Val self) { Val G_80 = default(Val);
Val yc_81 = default(Val);
Val s_82 = default(Val);
G_80 = J.Get(self, N.G, ref S[293]);
yc_81 = J.Add(J.Get(self, N.y0, ref S[294]), J.At(FLOOR_16, 2d));
s_82 = J.Get(G_80, N.scene, ref S[295]);
if (J.T(J.Len(J.Get(self, N.guards, ref S[296])))) { return default(Val);
}
Val mk_83(Val Cls_84, double an_85, double r_86, double up_87) { Val p_88 = (Val)new Three.Vector3((J.Xn(J.Get(self, N.C, ref S[297]), ref S[298]) + (Lib.Cos(an_85) * r_86)), J.Add(yc_81, (Val)(up_87)), (J.Zn(J.Get(self, N.C, ref S[299]), ref S[300]) + (Lib.Sin(an_85) * r_86)));
Val g_89 = J.New(Cls_84, p_88, s_82, "rime");
_ = J.Set(J.Get(J.Get(g_89, N.obj, ref S[303]), N.userData, ref S[304]), N.level, ref S[305], "rime");
_ = M_levels.placeNew_13(J.Get(g_89, N.obj, ref S[306]));
_ = J.Set(g_89, N.fearless, ref S[307], true);
_ = J.M(J.Get(G_80, N.gloomlings, ref S[308]), N.push, ref S[309], g_89);
return g_89;
}
_ = J.Set(self, N.guards, ref S[310], J.A(mk_83((Val)M_entities.Gloomshell_82, 0.4d, 6d, 0d), mk_83((Val)M_entities.Gloomshell_82, 3.3d, 6d, 0d), mk_83((Val)M_entities.Gloomling_73, 1.8d, 7d, 0d), mk_83((Val)M_entities.Gloomling_73, 4.9d, 6.5d, 0d), mk_83((Val)M_entities.Gloomwing_85, 1d, 7d, 3d), mk_83((Val)M_entities.Gloomwing_85, 4.2d, 7d, 3d)));
_ = J.M(J.Get(G_80, N.ui, ref S[311]), N.banner, ref S[312], "the top of the vault", "The frozen garrison", "Clear them all");
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
return default(Val);
}
public static Val Vault_17_fireAt(Val self, Val pos_90, Val r_91) { Val B_92 = J.Get(self, N.block, ref S[313]);
if ((!J.Eq(J.Get(J.Get(self, N.G, ref S[314]), N.level, ref S[315]), (Val)("rime")) || !J.T(J.Get(J.Get(B_92, N.m, ref S[316]), N.visible, ref S[317])))) { return (Val)(false);
}
if ((J.N(J.M(pos_90, N.distanceTo, ref S[321], J.Get(J.Get(B_92, N.m, ref S[322]), N.position, ref S[323]))) > J.N(J.Add(r_91, (Val)(3.2d))))) { return (Val)(false);
}
if ((J.N(J.Set(B_92, N.hp, ref S[327], J.Gn(B_92, N.hp, ref S[326]) - 1d)) <= 0d)) { _ = J.M(self, N.melt, ref S[328]);
_ = J.Set(J.Get(J.Get(J.Get(self, N.G, ref S[332]), N.state, ref S[333]), N.vault, ref S[334]), N.ice, ref S[335], 1d);
_ = J.M(J.Get(self, N.G, ref S[336]), N.save, ref S[337]);
} else { _ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(pos_90, J.O(L11, 16d, 13626111d, 4d, 0.6d, 0.4d));
_ = J.M(J.Get(self, N.G, ref S[338]), N.hintOnce, ref S[339], "vault-ice", "The ice is thick. Keep the fire coming.", 5d);
}
return (Val)(true);
}
public static Val Vault_17_waterAt(Val self) { return (Val)(false);
}
public static Val Vault_17_gust(Val self) { return default(Val);
}
public static Val Vault_17_solidHit(Val self, Val p_93) { Val B_94 = J.Get(self, N.block, ref S[340]);
return (J.T(out Val t22, (J.T(out Val t23, J.Get(J.Get(B_94, N.m, ref S[341]), N.visible, ref S[342])) ? (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[343]), N.level, ref S[344]), (Val)("rime"))) : t23)) ? (Val)((J.N(J.M(p_93, N.distanceTo, ref S[348], J.Get(J.Get(B_94, N.m, ref S[349]), N.position, ref S[350]))) < 2.4d)) : t22);
}
public static Val Vault_17_targets(Val self, Val consider_95, Val wantFire_96) { Val G_97 = J.Get(self, N.G, ref S[351]);
Val B_98 = J.Get(self, N.block, ref S[352]);
if (((!J.Eq(J.Get(G_97, N.level, ref S[353]), (Val)("rime")) || !J.T(wantFire_96)) || !J.T(J.Get(J.Get(B_98, N.m, ref S[354]), N.visible, ref S[355])))) { return default(Val);
}
if ((Math.Abs((J.Yn(J.Get(B_98, N.p, ref S[361]), ref S[362]) - J.Yn(J.Get(J.Get(G_97, N.player, ref S[363]), N.pos, ref S[364]), ref S[365]))) < 4d)) { _ = J.C(consider_95, J.Get(J.Get(B_98, N.m, ref S[366]), N.position, ref S[367]), 0.3d);
}
return default(Val);
}
public static Val Vault_17_interact(Val self, Val pl_99) { Val G_100 = J.Get(self, N.G, ref S[368]);
if ((!J.Eq(J.Get(G_100, N.level, ref S[369]), (Val)("rime")) || J.T(J.Get(J.Get(J.Get(G_100, N.state, ref S[370]), N.vault, ref S[371]), N.done, ref S[372])))) { return Val.Null;
}
Val c_101 = J.Get(J.Get(self, N.chest, ref S[373]), N.position, ref S[374]);
if (((Lib.Hypot((J.Xn(pl_99, ref S[379]) - J.Xn(c_101, ref S[380])), (J.Zn(pl_99, ref S[381]) - J.Zn(c_101, ref S[382]))) > 2.6d) || (Math.Abs((J.Yn(pl_99, ref S[385]) - J.Yn(c_101, ref S[386]))) > 2d))) { return Val.Null;
}
if (J.T(J.M(J.Get(self, N.guards, ref S[387]), N.some, ref S[388], J.F1((_21, g_102) => (Val)(!J.T(J.Get(g_102, N.dead, ref S[389]))))))) { return J.O(L12, "The chest is frozen shut while the garrison stands", J.F0((_22) => { return default(Val);
}));
}
return J.O(L12, "<span class=\"btn x\">X</span> Open the chest", J.F0((_23) => J.M(self, N.openChest, ref S[390])));
}
public static Val Vault_17_update(Val self, Val dt_103) { Val G_104 = J.Get(self, N.G, ref S[391]);
if (!J.Eq(J.Get(G_104, N.level, ref S[392]), (Val)("rime"))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[394], J.Add(J.Get(self, N.t, ref S[393]), dt_103));
Val p_105 = J.Get(J.Get(G_104, N.player, ref S[395]), N.pos, ref S[396]);
Val V_106 = J.Get(J.Get(G_104, N.state, ref S[397]), N.vault, ref S[398]);
double y0_107 = J.Gn(self, N.y0, ref S[399]);
bool near_108 = (Lib.Hypot((J.Xn(p_105, ref S[406]) - J.Xn(J.Get(self, N.C, ref S[407]), ref S[408])), (J.Zn(p_105, ref S[409]) - J.Zn(J.Get(self, N.C, ref S[410]), ref S[411]))) < 13d);
if (((!J.T(J.Get(V_106, N.seen, ref S[412])) && near_108) && (J.Yn(p_105, ref S[414]) > (y0_107 - 1d)))) { _ = J.Set(V_106, N.seen, ref S[415], 1d);
_ = J.M(J.Get(G_104, N.ui, ref S[416]), N.banner, ref S[417], "north-west of Rimehollow", "The Frost Vault", "The cold here never lifts");
_ = J.M(G_104, N.hintOnce, ref S[418], "vault-in", "Light the bowl, then freeze ledges up the pillar with Tide.", 9d);
_ = J.M(G_104, N.save, ref S[419]);
}
if (((!J.T(J.Get(V_106, N.done, ref S[420])) && near_108) && (J.Yn(p_105, ref S[422]) > (J.N(J.Add((Val)(y0_107), J.At(FLOOR_16, 2d))) - 1d)))) { _ = J.M(self, N.spawnGuards, ref S[423]);
if (((J.T(J.Len(J.Get(self, N.guards, ref S[424]))) && J.T(J.M(J.Get(self, N.guards, ref S[425]), N.every, ref S[426], J.F1((_25, g_109) => J.Get(g_109, N.dead, ref S[427]))))) && !J.T(J.Get(self, N.cleared, ref S[428])))) { _ = J.Set(self, N.cleared, ref S[429], true);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(G_104, N.ui, ref S[430]), N.banner, ref S[431], "the garrison falls", "The chest thaws", "");
}
}
if (((((J.Yn(p_105, ref S[433]) < (J.N(J.Add((Val)(y0_107), J.At(FLOOR_16, 2d))) - 6d)) && J.T(J.Len(J.Get(self, N.guards, ref S[434])))) && !J.T(J.Get(V_106, N.done, ref S[435]))) && J.T(J.M(J.Get(self, N.guards, ref S[436]), N.some, ref S[437], J.F1((_26, g_110) => (Val)(!J.T(J.Get(g_110, N.dead, ref S[438])))))))) { { Arr t24 = J.It(J.Get(self, N.guards, ref S[439])); for (int it24 = 0; it24 < t24.n; it24++) { Val g_111 = t24.a[it24];
{ _ = J.Set(g_111, N.dead, ref S[440], true);
_ = J.Set(J.Get(g_111, N.obj, ref S[442]), N.visible, ref S[443], false);
} } }
_ = J.Set(self, N.guards, ref S[444], J.A());
}
_ = J.M(J.Get(J.Get(self, N.glow, ref S[445]), N.scale, ref S[446]), N.setScalar, ref S[447], ((!J.T(J.Get(V_106, N.done, ref S[448])) && J.T(J.Get(self, N.cleared, ref S[449]))) ? (4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[450])) * 3d)) * 0.5d)) : 0.01d));
return default(Val);
}
}
}

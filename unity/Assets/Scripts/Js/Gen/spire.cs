// Written by unity/tools/translate from src/spire.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_spire {
static readonly Site[] S = new Site[451];
static readonly Lit L0 = new Lit(N.color, N.flatShading);
static readonly Lit L1 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L2 = new Lit(N.k, N.y, N.r, N.g, N.plat);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L4 = new Lit(N.length);
static readonly Lit L5 = new Lit(N.p, N.m, N.plat);
static readonly Lit L6 = new Lit(N.color, N.emissive);
static readonly Lit L7 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L8 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L9 = new Lit(N.html, N.act);
static readonly Lit L10 = new Lit(N.x, N.y, N.z);
static readonly Lit L11 = new Lit(N.color, N.life, N.size);
public static Val v3_21;
public static Val FLOOR_22;
public static readonly Cls Spire_23 = new Cls("Spire");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_21 = default(Val); FLOOR_22 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_quests.Init();
M_entities.Init();
M_levels.Init();
Main();
}
static Val Main() { Val self = default(Val);
v3_21 = (Val)new Three.Vector3();
FLOOR_22 = J.A(0d, 14d, 27.5d, 41d);
Spire_23.Setup(default(Val));
Spire_23.ctor = (Fn)J.F1(Spire_23_ctor).o;
Spire_23.Method(N.restore, J.F0(Spire_23_restore));
Spire_23.Method(N.open, J.F2(Spire_23_open));
Spire_23.Method(N.spawnGuards, J.F0(Spire_23_spawnGuards));
Spire_23.Method(N.openChest, J.F1(Spire_23_openChest));
Spire_23.Method(N.fireAt, J.F2(Spire_23_fireAt));
Spire_23.Method(N.waterAt, J.F2(Spire_23_waterAt));
Spire_23.Method(N.gust, J.F2(Spire_23_gust));
Spire_23.Method(N.targets, J.F3(Spire_23_targets));
Spire_23.Method(N.solidHit, J.F1(Spire_23_solidHit));
Spire_23.Method(N.interact, J.F1(Spire_23_interact));
Spire_23.Method(N.update, J.F1(Spire_23_update));
return default(Val);
}
public static Val Spire_23_ctor(Val self, Val G_24) { Val s_25 = default(Val);
Val C_28 = default(Val);
double y0_29 = default(double);
Val stone_31 = default(Val);
Val trim_32 = default(Val);
Val y2_34 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_24);
s_25 = J.Get(G_24, N.scene, ref S[1]);
Val st_26 = J.Get(G_24, N.state, ref S[2]);
_ = J.Set(st_26, N.spire, ref S[4], (J.T(out Val t1, J.Get(st_26, N.spire, ref S[3])) ? t1 : (Val)J.O0()));
Val S_27 = J.Get(st_26, N.spire, ref S[5]);
C_28 = J.Set(self, N.C, ref S[6], M_world.P_148((Val)("spire"), 0d, 0d, 0d));
y0_29 = J.N(J.Set(self, N.y0, ref S[8], J.Y(C_28, ref S[7])));
Val lv_30(Val o_37) { _ = J.Set(J.Get(o_37, N.userData, ref S[10]), N.level, ref S[11], "spire");
_ = J.M(s_25, N.add, ref S[12], o_37);
return o_37;
}
stone_31 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 12104904d, true)));
trim_32 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 6978216d, true)));
_ = J.Set(self, N.floors, ref S[32], J.M(J.A(1d, 2d, 3d), N.map, ref S[13], J.F1((_3, k_38) => { Val y_39 = J.Add((Val)(y0_29), J.GetK(FLOOR_22, k_38));
double r_40 = (J.Eq(k_38, (Val)(3d)) ? 11d : 9.5d);
Val g_41 = lv_30((Val)new Three.Group());
_ = J.M(J.Get(g_41, N.position, ref S[14]), N.set, ref S[15], J.X(C_28, ref S[16]), y_39, J.Z(C_28, ref S[17]));
Val disc_42 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_40, (r_40 * 0.85d), 1.2d, 24d), stone_31);
_ = J.Set(J.Get(disc_42, N.position, ref S[19]), N.y, ref S[20], (-0.6d));
_ = J.Set(disc_42, N.receiveShadow, ref S[21], true);
_ = J.Set(disc_42, N.castShadow, ref S[22], true);
_ = J.M(g_41, N.add, ref S[23], disc_42);
Val rim_43 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(r_40, 0.18d, 5d, 32d), trim_32);
_ = J.Set(J.Get(rim_43, N.rotation, ref S[25]), N.x, ref S[26], (Math.PI / 2d));
_ = J.M(g_41, N.add, ref S[27], rim_43);
Val plat_44 = J.O(L1, J.X(C_28, ref S[28]), J.Z(C_28, ref S[29]), r_40, y_39, (J.N(y_39) - 0.4d), true);
_ = J.M(J.Get(G_24, N.platforms, ref S[30]), N.push, ref S[31], plat_44);
return J.O(L2, k_38, y_39, r_40, g_41, plat_44);
})));
{ Val col_45 = lv_30((Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.9d, 1.3d, J.Add(J.At(FLOOR_22, 3d), (Val)(6d)), 8d), trim_32));
_ = J.M(J.Get(col_45, N.position, ref S[33]), N.set, ref S[34], (J.Xn(C_28, ref S[35]) + 6.5d), ((y0_29 + (J.N(J.Add(J.At(FLOOR_22, 3d), (Val)(6d))) / 2d)) - 3d), (J.Zn(C_28, ref S[36]) - 6.5d));
_ = J.M(M_world.colliders_155, N.push, ref S[37], J.O(L3, J.X(J.Get(col_45, N.position, ref S[38]), ref S[39]), J.Z(J.Get(col_45, N.position, ref S[40]), ref S[41]), 1.2d, J.Add(J.Add((Val)(y0_29), J.At(FLOOR_22, 3d)), (Val)(3d))));
}
Val ring_33(double n_46, double r_47, Val y_48, double a0_49) => Lib.Array_from(J.O(L4, n_46), J.F2((_5, __50, i_51) => { double a_52 = (a0_49 + ((J.N(i_51) / n_46) * 6.283d));
return (Val)new Three.Vector3((J.Xn(C_28, ref S[42]) + (Lib.Cos(a_52) * r_47)), y_48, (J.Zn(C_28, ref S[43]) + (Lib.Sin(a_52) * r_47)));
}));
_ = J.Set(self, N.torches, ref S[53], J.M(ring_33(3d, 7d, (Val)(0d), 0.5d), N.map, ref S[44], J.F1((_6, p_53) => { _ = J.Set(p_53, N.y, ref S[47], M_world.groundAt_145(J.Xn(p_53, ref S[45]), J.Zn(p_53, ref S[46]), (y0_29 + 5d)));
Val c_54 = J.New((Val)M_quests.Charge_19, "fire", p_53, 14d, s_25);
_ = J.Set(J.Get(J.Get(c_54, N.obj, ref S[50]), N.userData, ref S[51]), N.level, ref S[52], "spire");
return c_54;
})));
_ = J.Set(self, N.g1, ref S[56], J.New((Val)M_quests.ChargeGroup_20, "spire1", J.Get(self, N.torches, ref S[54]), J.F2((_7, G2_55, quiet_56) => J.M(self, N.open, ref S[55], 1d, quiet_56))));
{ Val b_57 = lv_30((Val)new Three.Group());
_ = J.M(J.Get(b_57, N.position, ref S[57]), N.set, ref S[58], J.X(C_28, ref S[59]), M_world.groundAt_145(J.Xn(C_28, ref S[60]), J.Zn(C_28, ref S[61]), (y0_29 + 5d)), J.Z(C_28, ref S[62]));
Val bowl_58 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.6d, 0.9d, 1d, 10d), trim_32);
_ = J.Set(J.Get(bowl_58, N.position, ref S[64]), N.y, ref S[65], 0.5d);
_ = J.M(b_57, N.add, ref S[66], bowl_58);
_ = J.Set(self, N.flame, ref S[67], M_fx.glowSprite_24((Val)(16752704d), 0.01d, 1d));
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[70]), N.position, ref S[71]), N.y, ref S[72], 2d);
_ = J.M(b_57, N.add, ref S[73], J.Get(self, N.flame, ref S[74]));
_ = J.Set(self, N.brazier, ref S[75], b_57);
_ = J.M(M_world.colliders_155, N.push, ref S[76], J.O(L3, J.X(C_28, ref S[77]), J.Z(C_28, ref S[78]), 1.4d, (J.Yn(J.Get(b_57, N.position, ref S[79]), ref S[80]) + 1d)));
}
y2_34 = J.Add((Val)(y0_29), J.At(FLOOR_22, 1d));
Val hs_35 = J.A(2.4d, 4.8d, 7.2d, 9.6d, 12d);
_ = J.Set(self, N.saplings, ref S[95], J.M(hs_35, N.map, ref S[81], J.F2((_8, h_59, i_60) => { double a_61 = ((-1.2d) + (J.N(i_60) * 0.75d));
Val p_62 = (Val)new Three.Vector3((J.Xn(C_28, ref S[82]) + (Lib.Cos(a_61) * 6.2d)), ((J.N(y2_34) - 0d) + 0d), (J.Zn(C_28, ref S[83]) + (Lib.Sin(a_61) * 6.2d)));
_ = J.Set(p_62, N.y, ref S[84], y2_34);
Val sp_63 = J.New((Val)M_quests.Sapling_28, p_62, J.Add(h_59, (Val)(0.6d)), s_25, G_24);
_ = J.Set(J.Get(sp_63, N.plat, ref S[88]), N.bottom, ref S[89], (J.N(J.Get(J.Get(sp_63, N.plat, ref S[86]), N.top, ref S[87])) - 0.4d));
_ = J.Set(J.Get(J.Get(sp_63, N.obj, ref S[92]), N.userData, ref S[93]), N.level, ref S[94], "spire");
return sp_63;
})));
_ = J.Set(self, N.wheels, ref S[102], J.M(ring_33(3d, 6.5d, J.Add((Val)(y0_29), J.At(FLOOR_22, 2d)), 2.2d), N.map, ref S[96], J.F1((_9, p_64) => { Val c_65 = J.New((Val)M_quests.Charge_19, "wind", p_64, 6d, s_25);
_ = J.Set(J.Get(J.Get(c_65, N.obj, ref S[99]), N.userData, ref S[100]), N.level, ref S[101], "spire");
return c_65;
})));
_ = J.Set(self, N.g3, ref S[105], J.New((Val)M_quests.ChargeGroup_20, "spire3", J.Get(self, N.wheels, ref S[103]), J.F2((_10, G2_66, quiet_67) => J.M(self, N.open, ref S[104], 3d, quiet_67))));
_ = J.Set(self, N.steps, ref S[117], Lib.Array_from(J.O(L4, 6d), J.F2((_11, __68, i_69) => { double a_70 = (3.4d + (J.N(i_69) * 0.5d));
Val p_71 = (Val)new Three.Vector3((J.Xn(C_28, ref S[106]) + (Lib.Cos(a_70) * 8.3d)), J.Add(J.Add((Val)(y0_29), J.At(FLOOR_22, 2d)), (Val)((2.2d * J.N(J.Add(i_69, (Val)(1d)))))), (J.Zn(C_28, ref S[107]) + (Lib.Sin(a_70) * 8.3d)));
Val m_72 = lv_30((Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.4d, 1.2d, 0.6d, 9d), stone_31));
_ = J.M(J.M(J.Get(m_72, N.position, ref S[108]), N.copy, ref S[109], p_71), N.setY, ref S[110], (J.Yn(p_71, ref S[111]) - 0.3d));
_ = J.Set(m_72, N.visible, ref S[112], false);
return J.O(L5, p_71, m_72, J.O(L1, J.X(p_71, ref S[113]), J.Z(p_71, ref S[114]), 1.4d, J.Y(p_71, ref S[115]), (J.Yn(p_71, ref S[116]) - 0.4d), true));
})));
Val yc_36 = J.Add((Val)(y0_29), J.At(FLOOR_22, 3d));
_ = J.Set(self, N.chest, ref S[118], lv_30((Val)new Three.Group()));
_ = J.M(J.Get(J.Get(self, N.chest, ref S[119]), N.position, ref S[120]), N.set, ref S[121], J.X(C_28, ref S[122]), yc_36, J.Z(C_28, ref S[123]));
{ Val wood_73 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 8014378d, true)));
Val gold_74 = (Val)new Three.MeshLambertMaterial(J.O(L6, 15251530d, 3811848d));
Val box_75 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, 1d, 1.2d), wood_73);
_ = J.Set(J.Get(box_75, N.position, ref S[125]), N.y, ref S[126], 0.5d);
_ = J.M(J.Get(self, N.chest, ref S[127]), N.add, ref S[128], box_75);
_ = J.Set(self, N.lid, ref S[129], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.lid, ref S[130]), N.position, ref S[131]), N.set, ref S[132], 0d, 1d, (-0.6d));
_ = J.M(J.Get(self, N.chest, ref S[133]), N.add, ref S[134], J.Get(self, N.lid, ref S[135]));
Val lid_76 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, 0.4d, 1.2d), wood_73);
_ = J.M(J.Get(lid_76, N.position, ref S[136]), N.set, ref S[137], 0d, 0.2d, 0.6d);
_ = J.M(J.Get(self, N.lid, ref S[138]), N.add, ref S[139], lid_76);
Val band_77 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.86d, 0.12d, 1.26d), gold_74);
_ = J.M(J.Get(band_77, N.position, ref S[140]), N.set, ref S[141], 0d, 0.42d, 0.6d);
_ = J.M(J.Get(self, N.lid, ref S[142]), N.add, ref S[143], band_77);
_ = J.Set(self, N.chestGlow, ref S[144], M_fx.glowSprite_24((Val)(16769162d), 0.01d, 0.8d));
_ = J.Set(J.Get(J.Get(self, N.chestGlow, ref S[147]), N.position, ref S[148]), N.y, ref S[149], 1.4d);
_ = J.M(J.Get(self, N.chest, ref S[150]), N.add, ref S[151], J.Get(self, N.chestGlow, ref S[152]));
_ = J.M(M_world.colliders_155, N.push, ref S[153], J.O(L7, J.X(C_28, ref S[154]), J.Z(C_28, ref S[155]), 1.1d, J.Add(yc_36, (Val)(1.2d)), (J.N(yc_36) - 1d)));
}
_ = J.Set(self, N.guards, ref S[156], J.A());
_ = J.Set(self, N.t, ref S[157], 0d);
_ = J.Set(self, N.beam, ref S[158], M_fx.lightBeam_29((Val)(12574975d), 70d, 1.4d));
if (J.T(J.Get(self, N.beam, ref S[159]))) { _ = J.M(J.Get(J.Get(self, N.beam, ref S[160]), N.position, ref S[161]), N.set, ref S[162], J.X(C_28, ref S[163]), y0_29, J.Z(C_28, ref S[164]));
_ = J.Set(J.Get(J.Get(self, N.beam, ref S[167]), N.userData, ref S[168]), N.global, ref S[169], true);
_ = J.M(s_25, N.add, ref S[170], J.Get(self, N.beam, ref S[171]));
}
_ = J.M(J.Get(G_24, N.missions, ref S[172]), N.extra, ref S[173], "gale", "spire", "Climb the Windward Spire", J.F0((_12) => (Val)(!!J.T((J.NN(out Val t14, J.Get(J.Get(G_24, N.state, ref S[174]), N.spire, ref S[175])) ? J.Get(t14, N.seen, ref S[176]) : default(Val))))));
return default(Val);
}
public static Val Spire_23_restore(Val self) { Val S_78 = J.Get(J.Get(J.Get(self, N.G, ref S[177]), N.state, ref S[178]), N.spire, ref S[179]);
if (J.T(J.Get(S_78, N.f1, ref S[180]))) { _ = J.M(J.Get(self, N.g1, ref S[181]), N.solve, ref S[182], J.Get(self, N.G, ref S[183]), true);
}
if (J.T(J.Get(S_78, N.f3, ref S[184]))) { _ = J.M(J.Get(self, N.g3, ref S[185]), N.solve, ref S[186], J.Get(self, N.G, ref S[187]), true);
}
if (J.T(J.Get(S_78, N.done, ref S[188]))) { _ = J.M(self, N.openChest, ref S[189], true);
}
return default(Val);
}
public static Val Spire_23_open(Val self, Val k_79, Val quiet_80) { Val G_81 = J.Get(self, N.G, ref S[190]);
Val S_82 = J.Get(J.Get(G_81, N.state, ref S[191]), N.spire, ref S[192]);
_ = J.SetK(S_82, ("f" + J.S(k_79)), 1d);
if (J.Eq(k_79, (Val)(1d))) { _ = J.M(J.Get(J.Get(self, N.flame, ref S[193]), N.scale, ref S[194]), N.set, ref S[195], 4d, 6d, 1d);
if (!J.T(quiet_80)) { _ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_input.rumble_8(0.6d, 0.5d, 300d);
_ = J.M(J.Get(G_81, N.ui, ref S[196]), N.banner, ref S[197], "the great brazier", "burns again", "Ride its hot air up");
}
}
if (J.Eq(k_79, (Val)(3d))) { { Arr t15 = J.It(J.Get(self, N.steps, ref S[198])); for (int it15 = 0; it15 < t15.n; it15++) { Val st_83 = t15.a[it15];
{ _ = J.Set(J.Get(st_83, N.m, ref S[200]), N.visible, ref S[201], true);
if (!J.T(J.M(J.Get(G_81, N.platforms, ref S[202]), N.includes, ref S[203], J.Get(st_83, N.plat, ref S[204])))) { _ = J.M(J.Get(G_81, N.platforms, ref S[205]), N.push, ref S[206], J.Get(st_83, N.plat, ref S[207]));
}
} } }
if (!J.T(quiet_80)) { _ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_81, N.shake, ref S[208], 0.4d);
_ = J.M(J.Get(G_81, N.ui, ref S[209]), N.banner, ref S[210], "a stair of stones", "rises", "Up to the crown");
}
}
if (!J.T(quiet_80)) { _ = J.M(G_81, N.save, ref S[211]);
}
return default(Val);
}
public static Val Spire_23_spawnGuards(Val self) { Val G_84 = default(Val);
Val yc_85 = default(Val);
Val s_86 = default(Val);
G_84 = J.Get(self, N.G, ref S[212]);
yc_85 = J.Add(J.Get(self, N.y0, ref S[213]), J.At(FLOOR_22, 3d));
s_86 = J.Get(G_84, N.scene, ref S[214]);
if (J.T(J.Len(J.Get(self, N.guards, ref S[215])))) { return default(Val);
}
Val mk_87(Val Cls_88, double a_89, double r_90, double up_91) { Val p_92 = (Val)new Three.Vector3((J.Xn(J.Get(self, N.C, ref S[216]), ref S[217]) + (Lib.Cos(a_89) * r_90)), J.Add(yc_85, (Val)(up_91)), (J.Zn(J.Get(self, N.C, ref S[218]), ref S[219]) + (Lib.Sin(a_89) * r_90)));
Val g_93 = J.New(Cls_88, p_92, s_86, "spire");
_ = J.Set(J.Get(J.Get(g_93, N.obj, ref S[222]), N.userData, ref S[223]), N.level, ref S[224], "spire");
_ = M_levels.placeNew_13(J.Get(g_93, N.obj, ref S[225]));
_ = J.Set(g_93, N.fearless, ref S[226], true);
_ = J.M(J.Get(G_84, N.gloomlings, ref S[227]), N.push, ref S[228], g_93);
return g_93;
}
_ = J.Set(self, N.guards, ref S[229], J.A(mk_87((Val)M_entities.Gloomshell_82, 0.3d, 6d, 0d), mk_87((Val)M_entities.Gloomshell_82, 2.4d, 6d, 0d), mk_87((Val)M_entities.Gloomling_73, 4.2d, 7d, 0d), mk_87((Val)M_entities.Gloomling_73, 5.3d, 6d, 0d), mk_87((Val)M_entities.Gloomwing_85, 1.4d, 7d, 3d), mk_87((Val)M_entities.Gloomwing_85, 3.6d, 7d, 3d)));
_ = J.M(J.Get(G_84, N.ui, ref S[230]), N.banner, ref S[231], "the crown of the spire", "The last garrison", "Clear them all");
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
return default(Val);
}
public static Val Spire_23_openChest(Val self, Val quiet_94) { Val G_95 = default(Val);
G_95 = J.Get(self, N.G, ref S[232]);
Val S_96 = J.Get(J.Get(G_95, N.state, ref S[233]), N.spire, ref S[234]);
_ = J.Set(S_96, N.done, ref S[235], 1d);
_ = J.Set(J.Get(J.Get(self, N.lid, ref S[238]), N.rotation, ref S[239]), N.x, ref S[240], (-1.8d));
_ = J.M(J.Get(J.Get(self, N.chestGlow, ref S[241]), N.scale, ref S[242]), N.setScalar, ref S[243], (J.T(quiet_94) ? 0.01d : 5d));
_ = J.Set(G_95, N.glideMul, ref S[244], 0.6d);
_ = J.Set(G_95, N.glideSpeedMul, ref S[245], 1.2d);
if (J.T(quiet_94)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = M_input.rumble_8(1d, 1d, 600d);
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(self, N.chest, ref S[246]), N.position, ref S[247]), N.clone, ref S[248]), N.setY, ref S[249], (J.Yn(J.Get(J.Get(self, N.chest, ref S[250]), N.position, ref S[251]), ref S[252]) + 1.5d)), J.O(L8, 120d, 16769162d, 9d, 1.4d, 0.6d, 4d));
if (J.NN(out Val t19, J.Get(G_95, N.celebrate, ref S[253]))) { _ = J.CS(t19, G_95, "from the chest", "The Wayfarer's Cloak", "You sink slower and glide faster, everywhere"); }
_ = Lib.setTimeout(J.F0((_18) => J.M(J.Get(G_95, N.missions, ref S[254]), N.win, ref S[255], "gale", "spire", J.M(J.M(J.Get(J.Get(self, N.chest, ref S[256]), N.position, ref S[257]), N.clone, ref S[258]), N.add, ref S[259], (Val)new Three.Vector3(0d, 0d, 2.5d)))), 10d);
_ = J.M(G_95, N.save, ref S[260]);
return default(Val);
}
public static Val Spire_23_fireAt(Val self, Val pos_97, Val r_98) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[261]), N.level, ref S[262]), (Val)("spire"))) { return (Val)(false);
}
bool hit_99 = false;
{ Arr t20 = J.It(J.Get(self, N.torches, ref S[263])); for (int it20 = 0; it20 < t20.n; it20++) { Val c_100 = t20.a[it20];
{ if ((J.N(J.M(J.Get(c_100, N.top, ref S[266]), N.distanceTo, ref S[267], pos_97)) < J.N(J.Add(r_98, (Val)(1.2d))))) { _ = J.M(c_100, N.fill, ref S[268], J.Get(self, N.G, ref S[269]));
_ = J.M(J.Get(self, N.g1, ref S[270]), N.check, ref S[271], J.Get(self, N.G, ref S[272]));
_ = (hit_99 = true);
}
} } }
return (Val)(hit_99);
}
public static Val Spire_23_waterAt(Val self, Val pos_101, Val r_102) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[273]), N.level, ref S[274]), (Val)("spire"))) { return (Val)(false);
}
bool hit_103 = false;
{ Arr t21 = J.It(J.Get(self, N.saplings, ref S[275])); for (int it21 = 0; it21 < t21.n; it21++) { Val sp_104 = t21.a[it21];
{ if ((J.N(J.M(J.Get(sp_104, N.top, ref S[278]), N.distanceTo, ref S[279], pos_101)) < J.N(J.Add(r_102, (Val)(1.4d))))) { _ = J.M(sp_104, N.water, ref S[280], J.Get(self, N.G, ref S[281]));
_ = (hit_103 = true);
}
} } }
return (Val)(hit_103);
}
public static Val Spire_23_gust(Val self, Val pl_105, Val f_106) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[282]), N.level, ref S[283]), (Val)("spire"))) { return default(Val);
}
{ Arr t22 = J.It(J.Get(self, N.wheels, ref S[284])); for (int it22 = 0; it22 < t22.n; it22++) { Val c_107 = t22.a[it22];
{ double dx_108 = (J.Xn(J.Get(c_107, N.pos, ref S[285]), ref S[286]) - J.Xn(J.Get(pl_105, N.pos, ref S[287]), ref S[288]));
double dz_109 = (J.Zn(J.Get(c_107, N.pos, ref S[289]), ref S[290]) - J.Zn(J.Get(pl_105, N.pos, ref S[291]), ref S[292]));
double d_110 = (J.T(out double t23, Lib.Hypot(dx_108, dz_109)) ? t23 : 1d);
if ((((d_110 < 12d) && ((((dx_108 * J.Xn(f_106, ref S[295])) + (dz_109 * J.Zn(f_106, ref S[296]))) / d_110) > 0.5d)) && (Math.Abs((J.Yn(J.Get(c_107, N.pos, ref S[301]), ref S[302]) - J.Yn(J.Get(pl_105, N.pos, ref S[303]), ref S[304]))) < 4d))) { _ = J.M(c_107, N.fill, ref S[305], J.Get(self, N.G, ref S[306]));
_ = J.M(J.Get(self, N.g3, ref S[307]), N.check, ref S[308], J.Get(self, N.G, ref S[309]));
}
} } }
return default(Val);
}
public static Val Spire_23_targets(Val self, Val consider_111, Val wantFire_112, Val wantWater_113) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[310]), N.level, ref S[311]), (Val)("spire"))) { return default(Val);
}
if (J.T(wantFire_112)) { { Arr t24 = J.It(J.Get(self, N.torches, ref S[312])); for (int it24 = 0; it24 < t24.n; it24++) { Val c_114 = t24.a[it24];
{ if (!J.T(J.Get(c_114, N.lit, ref S[313]))) { _ = J.C(consider_111, J.Get(c_114, N.top, ref S[314]), 0.15d);
}
} } }
}
if (J.T(wantWater_113)) { { Arr t25 = J.It(J.Get(self, N.saplings, ref S[315])); for (int it25 = 0; it25 < t25.n; it25++) { Val sp_115 = t25.a[it25];
{ if (!J.T(J.Get(sp_115, N.grown, ref S[316]))) { _ = J.C(consider_111, J.Get(sp_115, N.top, ref S[317]), 0.1d);
}
} } }
}
return default(Val);
}
public static Val Spire_23_solidHit(Val self, Val pos_116) { return (J.T(out Val t26, (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[318]), N.level, ref S[319]), (Val)("spire")))) ? J.M(J.Get(self, N.saplings, ref S[320]), N.some, ref S[321], J.F1((_24, s_117) => (Val)((J.N(J.M(J.Get(s_117, N.top, ref S[324]), N.distanceTo, ref S[325], pos_116)) < 1.5d)))) : t26);
}
public static Val Spire_23_interact(Val self, Val pl_118) { Val G_119 = J.Get(self, N.G, ref S[326]);
if ((!J.Eq(J.Get(G_119, N.level, ref S[327]), (Val)("spire")) || J.T(J.Get(J.Get(J.Get(G_119, N.state, ref S[328]), N.spire, ref S[329]), N.done, ref S[330])))) { return Val.Null;
}
Val c_120 = J.Get(J.Get(self, N.chest, ref S[331]), N.position, ref S[332]);
if (((Lib.Hypot((J.Xn(pl_118, ref S[337]) - J.Xn(c_120, ref S[338])), (J.Zn(pl_118, ref S[339]) - J.Zn(c_120, ref S[340]))) > 2.6d) || (Math.Abs((J.Yn(pl_118, ref S[343]) - J.Yn(c_120, ref S[344]))) > 2d))) { return Val.Null;
}
if (J.T(J.M(J.Get(self, N.guards, ref S[345]), N.some, ref S[346], J.F1((_26, g_121) => (Val)(!J.T(J.Get(g_121, N.dead, ref S[347]))))))) { return J.O(L9, "The chest is sealed while the garrison stands", J.F0((_27) => { return default(Val);
}));
}
return J.O(L9, "<span class=\"btn x\">X</span> Open the chest", J.F0((_28) => J.M(self, N.openChest, ref S[348])));
}
public static Val Spire_23_update(Val self, Val dt_122) { Val G_123 = J.Get(self, N.G, ref S[349]);
_ = J.Set(self, N.t, ref S[351], J.Add(J.Get(self, N.t, ref S[350]), dt_122));
if (!J.Eq(J.Get(G_123, N.level, ref S[352]), (Val)("spire"))) { return default(Val);
}
Val pl_124 = J.Get(G_123, N.player, ref S[353]);
Val p_125 = J.Get(pl_124, N.pos, ref S[354]);
Val S_126 = J.Get(J.Get(G_123, N.state, ref S[355]), N.spire, ref S[356]);
if (!J.T(J.Get(S_126, N.seen, ref S[357]))) { _ = J.Set(S_126, N.seen, ref S[358], 1d);
_ = J.M(J.Get(G_123, N.ui, ref S[359]), N.objective, ref S[360], "The Windward Spire: climb to the crown", 12d);
_ = J.M(J.Get(G_123, N.ui, ref S[361]), N.hint, ref S[362], "Every floor wants one element. Light, water, wind: then the crown.", 10d);
_ = J.M(G_123, N.save, ref S[363]);
}
{ Arr t27 = J.It(J.Get(self, N.torches, ref S[364])); for (int it27 = 0; it27 < t27.n; it27++) { Val c_127 = t27.a[it27];
{ _ = J.M(c_127, N.update, ref S[365], dt_122, G_123);
} } }
{ Arr t28 = J.It(J.Get(self, N.wheels, ref S[366])); for (int it28 = 0; it28 < t28.n; it28++) { Val c_128 = t28.a[it28];
{ _ = J.M(c_128, N.update, ref S[367], dt_122, G_123);
} } }
{ Arr t29 = J.It(J.Get(self, N.saplings, ref S[368])); for (int it29 = 0; it29 < t29.n; it29++) { Val sp_129 = t29.a[it29];
{ _ = J.M(sp_129, N.update, ref S[369], dt_122);
} } }
if (J.T(J.Get(S_126, N.f1, ref S[370]))) { _ = J.M(J.Get(J.Get(self, N.flame, ref S[371]), N.scale, ref S[372]), N.set, ref S[373], (4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[374])) * 9d)) * 0.4d)), (6d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[375])) * 7d)) * 0.5d)), 1d);
if ((Lib.Random() < (J.N(dt_122) * 30d))) { _ = M_fx.spawn_19(J.M(v3_21, N.set, ref S[376], (J.Xn(J.Get(self, N.C, ref S[377]), ref S[378]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(J.Get(J.Get(self, N.brazier, ref S[379]), N.position, ref S[380]), ref S[381]) + 1.5d), (J.Zn(J.Get(self, N.C, ref S[382]), ref S[383]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L10, 0d, (7d + (Lib.Random() * 4d)), 0d), J.O(L11, ((Lib.Random() < 0.5d) ? 16752704d : 16765056d), 1.4d, 0.5d));
}
if ((((Lib.Hypot((J.Xn(p_125, ref S[390]) - J.Xn(J.Get(self, N.C, ref S[391]), ref S[392])), (J.Zn(p_125, ref S[393]) - J.Zn(J.Get(self, N.C, ref S[394]), ref S[395]))) < 2.6d) && (J.Yn(p_125, ref S[400]) > (J.Yn(J.Get(J.Get(self, N.brazier, ref S[401]), N.position, ref S[402]), ref S[403]) + 0.8d))) && (J.Yn(p_125, ref S[406]) < J.N(J.Add(J.Add(J.Get(self, N.y0, ref S[407]), J.At(FLOOR_22, 1d)), (Val)(3d)))))) { _ = J.Set(pl_124, N.lift, ref S[409], Lib.Max(J.N(J.Get(pl_124, N.lift, ref S[408])), 11d));
}
}
if (((!J.T(J.Get(S_126, N.done, ref S[410])) && (J.Yn(p_125, ref S[413]) > (J.N(J.Add(J.Get(self, N.y0, ref S[414]), J.At(FLOOR_22, 3d))) - 1d))) && (Lib.Hypot((J.Xn(p_125, ref S[421]) - J.Xn(J.Get(self, N.C, ref S[422]), ref S[423])), (J.Zn(p_125, ref S[424]) - J.Zn(J.Get(self, N.C, ref S[425]), ref S[426]))) < 12d))) { _ = J.M(self, N.spawnGuards, ref S[427]);
if (((J.T(J.Len(J.Get(self, N.guards, ref S[428]))) && J.T(J.M(J.Get(self, N.guards, ref S[429]), N.every, ref S[430], J.F1((_30, g_130) => J.Get(g_130, N.dead, ref S[431]))))) && !J.T(J.Get(self, N.cleared, ref S[432])))) { _ = J.Set(self, N.cleared, ref S[433], true);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(G_123, N.ui, ref S[434]), N.banner, ref S[435], "the garrison falls", "The chest unseals", "");
}
}
if (((((J.Yn(p_125, ref S[438]) < (J.N(J.Add(J.Get(self, N.y0, ref S[439]), J.At(FLOOR_22, 3d))) - 6d)) && J.T(J.Len(J.Get(self, N.guards, ref S[440])))) && !J.T(J.Get(S_126, N.done, ref S[441]))) && J.T(J.M(J.Get(self, N.guards, ref S[442]), N.some, ref S[443], J.F1((_31, g_131) => (Val)(!J.T(J.Get(g_131, N.dead, ref S[444])))))))) { { Arr t30 = J.It(J.Get(self, N.guards, ref S[445])); for (int it30 = 0; it30 < t30.n; it30++) { Val g_132 = t30.a[it30];
{ _ = J.Set(g_132, N.dead, ref S[446], true);
_ = J.Set(J.Get(g_132, N.obj, ref S[448]), N.visible, ref S[449], false);
} } }
_ = J.Set(self, N.guards, ref S[450], J.A());
}
return default(Val);
}
}
}

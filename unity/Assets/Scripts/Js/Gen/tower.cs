// Written by unity/tools/translate from src/tower.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_tower {
static readonly Site[] S = new Site[570];
static readonly Lit L0 = new Lit(N.color, N.flatShading);
static readonly Lit L1 = new Lit(N.color, N.emissive, N.flatShading);
static readonly Lit L2 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L3 = new Lit(N.y, N.r, N.plat);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L5 = new Lit(N.color, N.emissive);
static readonly Lit L6 = new Lit(N.color);
static readonly Lit L7 = new Lit(N.i, N.pos, N.g, N.w, N.spin);
static readonly Lit L8 = new Lit(N.p, N.m, N.plat, N.on);
static readonly Lit L9 = new Lit(N.p, N.low, N.high, N.t);
static readonly Lit L10 = new Lit(N.k, N.p, N.m, N.top, N.@base, N.plat);
static readonly Lit L11 = new Lit(N.p, N.m, N.plat, N.k, N.on);
static readonly Lit L12 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L13 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L14 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L15 = new Lit(N.html, N.act);
public static Val FLOOR_18;
public static Val SPIN_19;
public static Val v3_20;
public static readonly Cls Tower_21 = new Cls("Tower");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; FLOOR_18 = default(Val); SPIN_19 = default(Val); v3_20 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_levels.Init();
M_clock.Init();
Main();
}
static Val Main() { Val self = default(Val);
FLOOR_18 = J.A(0d, 12d, 24d, 36d);
SPIN_19 = J.A(14d, 10d, 11d, 12d);
v3_20 = (Val)new Three.Vector3();
Tower_21.Setup(default(Val));
Tower_21.ctor = (Fn)J.F1(Tower_21_ctor).o;
Tower_21.Method(N.restore, J.F0(Tower_21_restore));
Tower_21.Method(N.openChest, J.F1(Tower_21_openChest));
Tower_21.Method(N.spawnGuards, J.F0(Tower_21_spawnGuards));
Tower_21.Method(N.fireAt, J.F0(Tower_21_fireAt));
Tower_21.Method(N.waterAt, J.F0(Tower_21_waterAt));
Tower_21.Method(N.solidHit, J.F0(Tower_21_solidHit));
Tower_21.Method(N.gust, J.F2(Tower_21_gust));
Tower_21.Method(N.targets, J.F3(Tower_21_targets));
Tower_21.Method(N.interact, J.F1(Tower_21_interact));
Tower_21.Method(N.setOn, J.F2(Tower_21_setOn));
Tower_21.Method(N.update, J.F1(Tower_21_update));
return default(Val);
}
public static Val Tower_21_ctor(Val self, Val G_22) { Val s_23 = default(Val);
Val C_25 = default(Val);
double y0_26 = default(double);
Val stone_28 = default(Val);
Val brass_29 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_22);
s_23 = J.Get(G_22, N.scene, ref S[1]);
_ = J.Set(J.Get(G_22, N.state, ref S[5]), N.tower, ref S[6], (J.T(out Val t2, J.Get(J.Get(G_22, N.state, ref S[3]), N.tower, ref S[4])) ? t2 : (Val)J.O0()));
Val I_24 = J.M(M_world.ISLANDS_128, N.find, ref S[7], J.F1((_2, i_40) => (Val)(J.Eq(J.Get(i_40, N.id, ref S[8]), (Val)("ctower")))));
C_25 = J.Set(self, N.C, ref S[11], (Val)new Three.Vector3(J.Get(I_24, N.cx, ref S[9]), 0d, J.Get(I_24, N.cz, ref S[10])));
_ = J.Set(C_25, N.y, ref S[15], M_world.groundAt_145(J.Xn(C_25, ref S[12]), J.Zn(C_25, ref S[13]), (J.Gn(I_24, N.cy, ref S[14]) + 10d)));
y0_26 = J.N(J.Set(self, N.y0, ref S[17], J.Y(C_25, ref S[16])));
Val lv_27(Val o_41) { _ = J.Set(J.Get(o_41, N.userData, ref S[19]), N.level, ref S[20], "clock");
_ = J.M(s_23, N.add, ref S[21], o_41);
return o_41;
}
stone_28 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 10127986d, true)));
brass_29 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 13148240d, 2759174d, true)));
_ = J.Set(self, N.brass, ref S[22], brass_29);
_ = J.Set(self, N.floors, ref S[42], J.M(J.A(1d, 2d, 3d), N.map, ref S[23], J.F1((_4, k_42) => { Val y_43 = J.Add((Val)(y0_26), J.GetK(FLOOR_18, k_42));
double r_44 = (J.Eq(k_42, (Val)(3d)) ? 10.5d : 9.5d);
Val g_45 = lv_27((Val)new Three.Group());
_ = J.M(J.Get(g_45, N.position, ref S[24]), N.set, ref S[25], J.X(C_25, ref S[26]), y_43, J.Z(C_25, ref S[27]));
Val disc_46 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_44, (r_44 * 0.88d), 1.2d, 24d), stone_28);
_ = J.Set(J.Get(disc_46, N.position, ref S[29]), N.y, ref S[30], (-0.6d));
_ = J.Set(disc_46, N.castShadow, ref S[31], true);
_ = J.Set(disc_46, N.receiveShadow, ref S[32], true);
_ = J.M(g_45, N.add, ref S[33], disc_46);
Val rim_47 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(r_44, 0.2d, 5d, 32d), brass_29);
_ = J.Set(J.Get(rim_47, N.rotation, ref S[35]), N.x, ref S[36], (Math.PI / 2d));
_ = J.M(g_45, N.add, ref S[37], rim_47);
Val plat_48 = J.O(L2, J.X(C_25, ref S[38]), J.Z(C_25, ref S[39]), r_44, y_43, (J.N(y_43) - 0.4d), true);
_ = J.M(J.Get(G_22, N.platforms, ref S[40]), N.push, ref S[41], plat_48);
return J.O(L3, y_43, r_44, plat_48);
})));
{ double k_49 = 0d;
for (; (k_49 < 4d); k_49++) { { double a_50 = (((k_49 / 4d) * 6.283d) + 0.785d);
double x_51 = (J.Xn(C_25, ref S[43]) + (Lib.Cos(a_50) * 9.8d));
double z_52 = (J.Zn(C_25, ref S[44]) + (Lib.Sin(a_50) * 9.8d));
Val col_53 = lv_27((Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.7d, 0.9d, J.Add(J.At(FLOOR_18, 3d), (Val)(2d)), 8d), stone_28));
_ = J.M(J.Get(col_53, N.position, ref S[45]), N.set, ref S[46], x_51, ((y0_26 + (J.N(J.Add(J.At(FLOOR_18, 3d), (Val)(2d))) / 2d)) - 1d), z_52);
_ = J.M(M_world.colliders_155, N.push, ref S[47], J.O(L4, x_51, z_52, 0.9d, J.Add(J.Add((Val)(y0_26), J.At(FLOOR_18, 3d)), (Val)(1d))));
} } }
{ Val face_54 = lv_27((Val)new Three.Mesh((Val)new Three.CylinderGeometry(4d, 4d, 0.4d, 32d), (Val)new Three.MeshLambertMaterial(J.O(L5, 15787720d, 3813408d))));
_ = J.Set(J.Get(face_54, N.rotation, ref S[49]), N.z, ref S[50], (Math.PI / 2d));
_ = J.M(J.Get(face_54, N.position, ref S[51]), N.set, ref S[52], (J.Xn(C_25, ref S[53]) - 10.6d), J.Add(J.Add((Val)(y0_26), J.At(FLOOR_18, 3d)), (Val)(5d)), J.Z(C_25, ref S[54]));
_ = J.Set(self, N.hand, ref S[55], lv_27((Val)new Three.Mesh((Val)new Three.BoxGeometry(0.3d, 3.2d, 0.3d), (Val)new Three.MeshLambertMaterial(J.O(L6, 2760728d)))));
_ = J.M(J.Get(J.Get(self, N.hand, ref S[56]), N.position, ref S[57]), N.set, ref S[58], (J.Xn(C_25, ref S[59]) - 10.85d), J.Add(J.Add((Val)(y0_26), J.At(FLOOR_18, 3d)), (Val)(5d)), J.Z(C_25, ref S[60]));
_ = J.M(J.Get(J.Get(self, N.hand, ref S[61]), N.geometry, ref S[62]), N.translate, ref S[63], 0d, 1.4d, 0d);
}
Val beam_30 = M_fx.lightBeam_29((Val)(16767120d), 30d, 1.2d);
_ = J.M(J.Get(beam_30, N.position, ref S[64]), N.set, ref S[65], J.X(C_25, ref S[66]), J.Add((Val)(y0_26), J.At(FLOOR_18, 3d)), J.Z(C_25, ref S[67]));
_ = J.Set(J.Get(beam_30, N.userData, ref S[69]), N.level, ref S[70], "clock");
_ = J.M(s_23, N.add, ref S[71], beam_30);
Val mkGear_31(Val pos_55, double i_56) { Val g_57 = lv_27((Val)new Three.Group());
_ = J.M(J.Get(g_57, N.position, ref S[72]), N.copy, ref S[73], pos_55);
Val post_58 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.3d, 0.4d, 2.7d, 6d), stone_28);
_ = J.Set(J.Get(post_58, N.position, ref S[75]), N.y, ref S[76], 1.35d);
_ = J.M(g_57, N.add, ref S[77], post_58);
Val w_59 = M_clock.gearMesh_24(1.4d, 12d, 0.5d, brass_29);
_ = J.Set(J.Get(w_59, N.position, ref S[79]), N.y, ref S[80], 2.7d);
_ = J.M(g_57, N.add, ref S[81], w_59);
_ = J.M(M_world.colliders_155, N.push, ref S[82], J.O(L4, J.X(pos_55, ref S[83]), J.Z(pos_55, ref S[84]), 0.6d, (J.Yn(pos_55, ref S[85]) + 4d)));
return J.O(L7, i_56, pos_55, g_57, w_59, 0d);
}
Val isl_32 = J.M(M_world.ISLANDS_128, N.find, ref S[86], J.F1((_6, i_60) => (Val)(J.Eq(J.Get(i_60, N.id, ref S[87]), (Val)("clock")))));
Val dir_33 = J.M((Val)new Three.Vector3((J.Xn(C_25, ref S[88]) - J.Gn(isl_32, N.cx, ref S[89])), 0d, (J.Zn(C_25, ref S[90]) - J.N(J.Get(isl_32, N.cz, ref S[91])))), N.normalize, ref S[92]);
Val a_34 = J.M((Val)new Three.Vector3(J.Get(isl_32, N.cx, ref S[93]), 0d, J.Get(isl_32, N.cz, ref S[94])), N.addScaledVector, ref S[95], dir_33, ((J.N(J.Get(isl_32, N.R, ref S[96])) * J.N(J.Get(isl_32, N.S, ref S[97]))) - 3d));
_ = J.Set(a_34, N.y, ref S[101], M_world.groundAt_145(J.Xn(a_34, ref S[98]), J.Zn(a_34, ref S[99]), (J.Gn(isl_32, N.cy, ref S[100]) + 12d)));
Val b_35 = J.M(J.M(C_25, N.clone, ref S[102]), N.addScaledVector, ref S[103], dir_33, ((-J.N(J.Get(I_24, N.R, ref S[104]))) + 2d));
_ = J.Set(b_35, N.y, ref S[108], M_world.groundAt_145(J.Xn(b_35, ref S[105]), J.Zn(b_35, ref S[106]), (J.Gn(I_24, N.cy, ref S[107]) + 10d)));
double len_36 = Lib.Hypot((J.Xn(b_35, ref S[109]) - J.Xn(a_34, ref S[110])), (J.Zn(b_35, ref S[111]) - J.Zn(a_34, ref S[112])));
double n_37 = Math.Ceiling((len_36 / 2.6d));
_ = J.Set(self, N.slabs, ref S[113], J.A());
{ double i_61 = 1d;
for (; (i_61 < n_37); i_61++) { { Val p_62 = J.M(J.M(a_34, N.clone, ref S[114]), N.lerp, ref S[115], b_35, (i_61 / n_37));
Val m_63 = lv_27((Val)new Three.Mesh((Val)new Three.BoxGeometry(2.4d, 0.35d, 2.5d), brass_29));
_ = J.M(J.M(J.Get(m_63, N.position, ref S[116]), N.copy, ref S[117], p_62), N.setY, ref S[118], (J.Yn(p_62, ref S[119]) - 0.18d));
_ = J.Set(J.Get(m_63, N.rotation, ref S[123]), N.y, ref S[124], Lib.Atan2(J.Xn(dir_33, ref S[121]), J.Zn(dir_33, ref S[122])));
_ = J.Set(m_63, N.visible, ref S[125], false);
_ = J.M(J.Get(self, N.slabs, ref S[126]), N.push, ref S[127], J.O(L8, p_62, m_63, J.O(L2, J.X(p_62, ref S[128]), J.Z(p_62, ref S[129]), 1.4d, J.Y(p_62, ref S[130]), (J.Yn(p_62, ref S[131]) - 0.4d), true), false));
} } }
_ = J.Set(self, N.gears, ref S[136], J.A(mkGear_31(J.M(J.M(a_34, N.clone, ref S[132]), N.add, ref S[133], (Val)new Three.Vector3(((-J.Zn(dir_33, ref S[134])) * 3d), 0d, (J.Xn(dir_33, ref S[135]) * 3d))), 0d)));
_ = J.Set(self, N.bridgeAt, ref S[137], a_34);
Val lp_38 = J.M(J.M(C_25, N.clone, ref S[138]), N.add, ref S[139], (Val)new Three.Vector3(0d, 0d, 6.2d));
_ = J.Set(self, N.lift, ref S[142], J.O(L9, J.O(L2, J.X(lp_38, ref S[140]), J.Z(lp_38, ref S[141]), 1.9d, (y0_26 + 0.4d), y0_26, true), (y0_26 + 0.4d), J.Add(J.Add((Val)(y0_26), J.At(FLOOR_18, 1d)), (Val)(0.05d)), 0d));
_ = J.Set(self, N.liftM, ref S[143], lv_27((Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.9d, 1.9d, 0.5d, 16d), brass_29)));
_ = J.M(J.Get(G_22, N.platforms, ref S[144]), N.push, ref S[145], J.Get(J.Get(self, N.lift, ref S[146]), N.p, ref S[147]));
_ = J.M(J.Get(self, N.gears, ref S[148]), N.push, ref S[149], mkGear_31(J.M(J.M(C_25, N.clone, ref S[150]), N.add, ref S[151], (Val)new Three.Vector3(3.6d, 0d, 4.2d)), 1d));
_ = J.Set(self, N.pistons, ref S[162], J.M(J.A(0d, 1d, 2d, 3d, 4d), N.map, ref S[152], J.F1((_7, k_64) => { double ang_65 = ((-0.5d) - (J.N(k_64) * 0.68d));
Val p_66 = (Val)new Three.Vector3((J.Xn(C_25, ref S[153]) + (Lib.Cos(ang_65) * 6.2d)), J.Add((Val)(y0_26), J.At(FLOOR_18, 1d)), (J.Zn(C_25, ref S[154]) + (Lib.Sin(ang_65) * 6.2d)));
Val m_67 = lv_27((Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.25d, 1.25d, 1d, 10d), brass_29));
_ = J.M(J.Get(m_67, N.geometry, ref S[155]), N.translate, ref S[156], 0d, (-0.5d), 0d);
return J.O(L10, k_64, p_66, m_67, J.Y(p_66, ref S[157]), (0.6d + (J.N(k_64) * 2.2d)), J.O(L2, J.X(p_66, ref S[158]), J.Z(p_66, ref S[159]), 1.25d, J.Y(p_66, ref S[160]), (J.Yn(p_66, ref S[161]) - 0.4d), true));
})));
{ Arr t11 = J.It(J.Get(self, N.pistons, ref S[163])); for (int it11 = 0; it11 < t11.n; it11++) { Val q_68 = t11.a[it11];
{ _ = J.M(J.Get(G_22, N.platforms, ref S[164]), N.push, ref S[165], J.Get(q_68, N.plat, ref S[166]));
} } }
_ = J.M(J.Get(self, N.gears, ref S[167]), N.push, ref S[168], mkGear_31((Val)new Three.Vector3((J.Xn(C_25, ref S[169]) - 5d), J.Add((Val)(y0_26), J.At(FLOOR_18, 1d)), (J.Zn(C_25, ref S[170]) + 3.5d)), 2d));
_ = J.Set(self, N.cogs, ref S[171], J.A());
{ double k_69 = 0d;
for (; (k_69 < 9d); k_69++) { { double ang_70 = (1.2d + (k_69 * 0.62d));
Val p_71 = (Val)new Three.Vector3((J.Xn(C_25, ref S[172]) + (Lib.Cos(ang_70) * 7.4d)), J.Add(J.Add((Val)(y0_26), J.At(FLOOR_18, 2d)), (Val)((1.3d * (k_69 + 1d)))), (J.Zn(C_25, ref S[173]) + (Lib.Sin(ang_70) * 7.4d)));
Val m_72 = lv_27(M_clock.gearMesh_24(1.3d, 10d, 0.4d, brass_29));
_ = J.Set(J.Get(m_72, N.rotation, ref S[175]), N.x, ref S[176], (Math.PI / 2d));
_ = J.M(J.M(J.Get(m_72, N.position, ref S[177]), N.copy, ref S[178], p_71), N.setY, ref S[179], (J.Yn(p_71, ref S[180]) - 0.2d));
_ = J.M(J.Get(m_72, N.scale, ref S[181]), N.setScalar, ref S[182], 0.01d);
_ = J.M(J.Get(self, N.cogs, ref S[183]), N.push, ref S[184], J.O(L11, p_71, m_72, J.O(L2, J.X(p_71, ref S[185]), J.Z(p_71, ref S[186]), 1.3d, J.Y(p_71, ref S[187]), (J.Yn(p_71, ref S[188]) - 0.4d), true), 0d, false));
} } }
_ = J.M(J.Get(self, N.gears, ref S[189]), N.push, ref S[190], mkGear_31((Val)new Three.Vector3((J.Xn(C_25, ref S[191]) + 3d), J.Add((Val)(y0_26), J.At(FLOOR_18, 2d)), (J.Zn(C_25, ref S[192]) - 4d)), 3d));
Val yc_39 = J.Add((Val)(y0_26), J.At(FLOOR_18, 3d));
_ = J.Set(self, N.chest, ref S[193], lv_27((Val)new Three.Group()));
_ = J.M(J.Get(J.Get(self, N.chest, ref S[194]), N.position, ref S[195]), N.set, ref S[196], (J.Xn(C_25, ref S[197]) + 2d), yc_39, J.Z(C_25, ref S[198]));
{ Val wood_73 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 5913122d, true)));
Val gold_74 = (Val)new Three.MeshLambertMaterial(J.O(L5, 15251530d, 3811848d));
Val box_75 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, 1d, 1.2d), wood_73);
_ = J.Set(J.Get(box_75, N.position, ref S[200]), N.y, ref S[201], 0.5d);
_ = J.M(J.Get(self, N.chest, ref S[202]), N.add, ref S[203], box_75);
_ = J.Set(self, N.lid, ref S[204], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.lid, ref S[205]), N.position, ref S[206]), N.set, ref S[207], 0d, 1d, (-0.6d));
_ = J.M(J.Get(self, N.chest, ref S[208]), N.add, ref S[209], J.Get(self, N.lid, ref S[210]));
Val lid_76 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, 0.4d, 1.2d), wood_73);
_ = J.M(J.Get(lid_76, N.position, ref S[211]), N.set, ref S[212], 0d, 0.2d, 0.6d);
_ = J.M(J.Get(self, N.lid, ref S[213]), N.add, ref S[214], lid_76);
Val band_77 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.86d, 0.12d, 1.26d), gold_74);
_ = J.M(J.Get(band_77, N.position, ref S[215]), N.set, ref S[216], 0d, 0.42d, 0.6d);
_ = J.M(J.Get(self, N.lid, ref S[217]), N.add, ref S[218], band_77);
_ = J.Set(self, N.glow, ref S[219], M_fx.glowSprite_24((Val)(16769162d), 0.01d, 0.8d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[222]), N.position, ref S[223]), N.y, ref S[224], 1.4d);
_ = J.M(J.Get(self, N.chest, ref S[225]), N.add, ref S[226], J.Get(self, N.glow, ref S[227]));
_ = J.M(M_world.colliders_155, N.push, ref S[228], J.O(L12, (J.Xn(C_25, ref S[229]) + 2d), J.Z(C_25, ref S[230]), 1.1d, J.Add(yc_39, (Val)(1.2d)), (J.N(yc_39) - 1d)));
}
_ = J.Set(self, N.guards, ref S[231], J.A());
_ = J.Set(self, N.t, ref S[232], 0d);
_ = J.M(J.Get(G_22, N.missions, ref S[233]), N.extra, ref S[234], "clock", "tower", "Climb the Clocktower", J.F0((_8) => (Val)(!!J.T(J.Get(J.Get(J.Get(G_22, N.state, ref S[235]), N.tower, ref S[236]), N.seen, ref S[237])))));
return default(Val);
}
public static Val Tower_21_restore(Val self) { if (J.T(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[238]), N.state, ref S[239]), N.tower, ref S[240]), N.done, ref S[241]))) { _ = J.M(self, N.openChest, ref S[242], true);
}
return default(Val);
}
public static Val Tower_21_openChest(Val self, Val quiet_78) { Val G_79 = default(Val);
G_79 = J.Get(self, N.G, ref S[243]);
_ = J.Set(J.Get(J.Get(G_79, N.state, ref S[246]), N.tower, ref S[247]), N.done, ref S[248], 1d);
_ = J.Set(J.Get(J.Get(self, N.lid, ref S[251]), N.rotation, ref S[252]), N.x, ref S[253], (-1.8d));
if (J.T(quiet_78)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = M_input.rumble_8(1d, 1d, 600d);
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(self, N.chest, ref S[254]), N.position, ref S[255]), N.clone, ref S[256]), N.setY, ref S[257], (J.Yn(J.Get(J.Get(self, N.chest, ref S[258]), N.position, ref S[259]), ref S[260]) + 1.5d)), J.O(L13, 120d, 16769162d, 9d, 1.4d, 0.6d, 4d));
if (J.NN(out Val t17, J.Get(G_79, N.celebrate, ref S[261]))) { _ = J.CS(t17, G_79, "from the chest", "The Wayfarer's Compass", "Your map now marks every chief, and everybody who could use a hand"); }
_ = Lib.setTimeout(J.F0((_11) => J.M(J.Get(G_79, N.missions, ref S[262]), N.win, ref S[263], "clock", "tower", J.M(J.M(J.Get(J.Get(self, N.chest, ref S[264]), N.position, ref S[265]), N.clone, ref S[266]), N.add, ref S[267], (Val)new Three.Vector3(0d, 0d, 2.5d)))), 10d);
_ = J.M(G_79, N.save, ref S[268]);
return default(Val);
}
public static Val Tower_21_spawnGuards(Val self) { Val G_80 = default(Val);
Val yc_81 = default(Val);
Val s_82 = default(Val);
G_80 = J.Get(self, N.G, ref S[269]);
yc_81 = J.Add(J.Get(self, N.y0, ref S[270]), J.At(FLOOR_18, 3d));
s_82 = J.Get(G_80, N.scene, ref S[271]);
if (J.T(J.Len(J.Get(self, N.guards, ref S[272])))) { return default(Val);
}
Val mk_83(Val Cls_84, double a_85, double r_86, double up_87) { Val p_88 = (Val)new Three.Vector3((J.Xn(J.Get(self, N.C, ref S[273]), ref S[274]) + (Lib.Cos(a_85) * r_86)), J.Add(yc_81, (Val)(up_87)), (J.Zn(J.Get(self, N.C, ref S[275]), ref S[276]) + (Lib.Sin(a_85) * r_86)));
Val g_89 = J.New(Cls_84, p_88, s_82, "clock");
_ = J.Set(J.Get(J.Get(g_89, N.obj, ref S[279]), N.userData, ref S[280]), N.level, ref S[281], "clock");
_ = M_levels.placeNew_13(J.Get(g_89, N.obj, ref S[282]));
_ = J.Set(g_89, N.fearless, ref S[283], true);
_ = J.M(J.Get(G_80, N.gloomlings, ref S[284]), N.push, ref S[285], g_89);
return g_89;
}
_ = J.Set(self, N.guards, ref S[286], J.A(mk_83((Val)M_entities.Gloomshell_78, 0.5d, 6d, 0d), mk_83((Val)M_entities.Gloomshell_78, 3.4d, 6d, 0d), mk_83((Val)M_entities.Gloomling_69, 2d, 7d, 0d), mk_83((Val)M_entities.Gloomling_69, 5d, 6.5d, 0d), mk_83((Val)M_entities.Gloomwing_81, 1.2d, 7d, 3d), mk_83((Val)M_entities.Gloomwing_81, 4.4d, 7d, 3d)));
_ = J.M(J.Get(G_80, N.ui, ref S[287]), N.banner, ref S[288], "the top of the tower", "The clockwork garrison", "Clear them all");
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
return default(Val);
}
public static Val Tower_21_fireAt(Val self) { return (Val)(false);
}
public static Val Tower_21_waterAt(Val self) { return (Val)(false);
}
public static Val Tower_21_solidHit(Val self) { return (Val)(false);
}
public static Val Tower_21_gust(Val self, Val pl_90, Val f_91) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[289]), N.level, ref S[290]), (Val)("clock"))) { return default(Val);
}
{ Arr t19 = J.It(J.Get(self, N.gears, ref S[291])); for (int it19 = 0; it19 < t19.n; it19++) { Val g_92 = t19.a[it19];
{ double dx_93 = (J.Xn(J.Get(g_92, N.pos, ref S[292]), ref S[293]) - J.Xn(J.Get(pl_90, N.pos, ref S[294]), ref S[295]));
double dz_94 = (J.Zn(J.Get(g_92, N.pos, ref S[296]), ref S[297]) - J.Zn(J.Get(pl_90, N.pos, ref S[298]), ref S[299]));
double d_95 = Lib.Hypot(dx_93, dz_94);
if ((((d_95 < 12d) && (Math.Abs((J.Yn(J.Get(g_92, N.pos, ref S[304]), ref S[305]) - J.Yn(J.Get(pl_90, N.pos, ref S[306]), ref S[307]))) < 6d)) && ((d_95 < 2.5d) || ((((dx_93 * J.Xn(f_91, ref S[310])) + (dz_94 * J.Zn(f_91, ref S[311]))) / d_95) > 0.45d)))) { if ((J.N(J.Get(g_92, N.spin, ref S[313])) < 0.2d)) { _ = M_fx.burst_22(J.M(J.M(J.Get(g_92, N.pos, ref S[314]), N.clone, ref S[315]), N.setY, ref S[316], (J.Yn(J.Get(g_92, N.pos, ref S[317]), ref S[318]) + 2.7d)), J.O(L14, 20d, 16767120d, 4d, 0.6d, 0.4d));
}
_ = J.Set(g_92, N.spin, ref S[320], J.GetK(SPIN_19, J.Get(g_92, N.i, ref S[319])));
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[321]), N.hintOnce, ref S[322], ("tower-gear" + J.S(J.Get(g_92, N.i, ref S[323]))), J.GetK(J.A("The bridge folds out while its gear turns. Run!", "The lift rises a moment after its gear starts.", "The pistons pump while their gear turns. Ride the wave up.", "The cog steps fold out of the wall while their gear turns, and fold away from the bottom when it stops."), J.Get(g_92, N.i, ref S[324])), 8d);
}
} } }
return default(Val);
}
public static Val Tower_21_targets(Val self, Val consider_96, Val wantFire_97, Val wantWater_98) { Val G_99 = J.Get(self, N.G, ref S[325]);
if (((!J.Eq(J.Get(G_99, N.level, ref S[326]), (Val)("clock")) || J.T(wantFire_97)) || J.T(wantWater_98))) { return default(Val);
}
Val p_100 = J.Get(J.Get(G_99, N.player, ref S[327]), N.pos, ref S[328]);
{ Arr t20 = J.It(J.Get(self, N.gears, ref S[329])); for (int it20 = 0; it20 < t20.n; it20++) { Val g_101 = t20.a[it20];
{ if (((J.N(J.Get(g_101, N.spin, ref S[331])) <= 0d) && (Math.Abs((J.Yn(J.Get(g_101, N.pos, ref S[335]), ref S[336]) - J.Yn(p_100, ref S[337]))) < 6d))) { _ = J.C(consider_96, J.M(J.M(J.Get(g_101, N.pos, ref S[338]), N.clone, ref S[339]), N.setY, ref S[340], (J.Yn(J.Get(g_101, N.pos, ref S[341]), ref S[342]) + 2.7d)), 0.3d);
}
} } }
return default(Val);
}
public static Val Tower_21_interact(Val self, Val pl_102) { Val G_103 = J.Get(self, N.G, ref S[343]);
if ((!J.Eq(J.Get(G_103, N.level, ref S[344]), (Val)("clock")) || J.T(J.Get(J.Get(J.Get(G_103, N.state, ref S[345]), N.tower, ref S[346]), N.done, ref S[347])))) { return Val.Null;
}
Val c_104 = J.Get(J.Get(self, N.chest, ref S[348]), N.position, ref S[349]);
if (((Lib.Hypot((J.Xn(pl_102, ref S[354]) - J.Xn(c_104, ref S[355])), (J.Zn(pl_102, ref S[356]) - J.Zn(c_104, ref S[357]))) > 2.6d) || (Math.Abs((J.Yn(pl_102, ref S[360]) - J.Yn(c_104, ref S[361]))) > 2d))) { return Val.Null;
}
if (J.T(J.M(J.Get(self, N.guards, ref S[362]), N.some, ref S[363], J.F1((_20, g_105) => (Val)(!J.T(J.Get(g_105, N.dead, ref S[364]))))))) { return J.O(L15, "The chest is locked while the garrison stands", J.F0((_21) => { return default(Val);
}));
}
return J.O(L15, "<span class=\"btn x\">X</span> Open the chest", J.F0((_22) => J.M(self, N.openChest, ref S[365])));
}
public static Val Tower_21_setOn(Val self, Val x_106, Val on_107) { if (J.Eq(J.Get(x_106, N.on, ref S[366]), on_107)) { return default(Val);
}
_ = J.Set(x_106, N.on, ref S[367], on_107);
double i_108 = J.N(J.M(J.Get(J.Get(self, N.G, ref S[368]), N.platforms, ref S[369]), N.indexOf, ref S[370], J.Get(x_106, N.plat, ref S[371])));
if ((J.T(on_107) && (i_108 < 0d))) { _ = J.M(J.Get(J.Get(self, N.G, ref S[372]), N.platforms, ref S[373]), N.push, ref S[374], J.Get(x_106, N.plat, ref S[375]));
}
if ((!J.T(on_107) && (i_108 >= 0d))) { _ = J.M(J.Get(J.Get(self, N.G, ref S[376]), N.platforms, ref S[377]), N.splice, ref S[378], i_108, 1d);
}
return default(Val);
}
public static Val Tower_21_update(Val self, Val dt_109) { Val G_110 = J.Get(self, N.G, ref S[379]);
if (!J.Eq(J.Get(G_110, N.level, ref S[380]), (Val)("clock"))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[382], J.Add(J.Get(self, N.t, ref S[381]), dt_109));
Val pl_111 = J.Get(G_110, N.player, ref S[383]);
Val p_112 = J.Get(pl_111, N.pos, ref S[384]);
Val T_113 = J.Get(J.Get(G_110, N.state, ref S[385]), N.tower, ref S[386]);
double y0_114 = J.Gn(self, N.y0, ref S[387]);
{ Arr t21 = J.It(J.Get(self, N.gears, ref S[388])); for (int it21 = 0; it21 < t21.n; it21++) { Val g_116 = t21.a[it21];
{ if ((J.N(J.Get(g_116, N.spin, ref S[390])) > 0d)) { _ = J.Set(g_116, N.spin, ref S[392], (J.N(J.Get(g_116, N.spin, ref S[391])) - J.N(dt_109)));
_ = J.Set(J.Tmp(out Val t22, J.Get(J.Get(g_116, N.w, ref S[393]), N.rotation, ref S[394])), N.y, ref S[396], (J.Yn(t22, ref S[395]) + (J.N(dt_109) * 3d)));
}
} } }
_ = J.Set(J.Get(J.Get(self, N.hand, ref S[400]), N.rotation, ref S[401]), N.x, ref S[402], ((-J.N(J.Get(self, N.t, ref S[399]))) * 0.4d));
{ Val g_117 = default(Val);
double k_118 = default(double);
g_117 = J.At(J.Get(self, N.gears, ref S[403]), 0d);
k_118 = ((J.N(J.Get(g_117, N.spin, ref S[405])) > 0d) ? Lib.Min(J.Len(J.Get(self, N.slabs, ref S[406])), Math.Floor(((J.N(J.At(SPIN_19, 0d)) - J.N(J.Get(g_117, N.spin, ref S[407]))) / 0.12d))) : 0d);
_ = J.M(J.Get(self, N.slabs, ref S[408]), N.forEach, ref S[409], J.F2((_25, sl_119, i_120) => { bool on_121 = ((J.N(J.Get(g_117, N.spin, ref S[411])) > 0d) ? (J.N(i_120) < k_118) : false);
_ = J.M(self, N.setOn, ref S[412], sl_119, on_121);
_ = J.Set(J.Get(sl_119, N.m, ref S[414]), N.visible, ref S[415], on_121);
return default(Val);
}));
}
{ Val L_122 = J.Get(self, N.lift, ref S[416]);
Val g_123 = J.At(J.Get(self, N.gears, ref S[417]), 1d);
bool up_124 = ((J.N(J.Get(g_123, N.spin, ref S[419])) > 0d) && (J.N(J.Get(g_123, N.spin, ref S[421])) < (J.N(J.At(SPIN_19, 1d)) - 1.2d)));
Val want_125 = (up_124 ? J.Get(L_122, N.high, ref S[422]) : J.Get(L_122, N.low, ref S[423]));
Val before_126 = J.Get(J.Get(L_122, N.p, ref S[424]), N.top, ref S[425]);
_ = J.Set(J.Tmp(out Val t25, J.Get(L_122, N.p, ref S[426])), N.top, ref S[432], J.Add(J.Get(t25, N.top, ref S[427]), (Val)((Lib.Sign((J.N(want_125) - J.N(J.Get(J.Get(L_122, N.p, ref S[428]), N.top, ref S[429])))) * Lib.Min(Math.Abs((J.N(want_125) - J.N(J.Get(J.Get(L_122, N.p, ref S[430]), N.top, ref S[431])))), (3.2d * J.N(dt_109)))))));
_ = J.Set(J.Get(L_122, N.p, ref S[436]), N.bottom, ref S[437], (J.N(J.Get(J.Get(L_122, N.p, ref S[434]), N.top, ref S[435])) - 0.5d));
_ = J.Set(J.Get(L_122, N.p, ref S[441]), N.vy, ref S[442], ((J.N(J.Get(J.Get(L_122, N.p, ref S[439]), N.top, ref S[440])) - J.N(before_126)) / Lib.Max(J.N(dt_109), 0.001d)));
_ = J.M(J.Get(J.Get(self, N.liftM, ref S[443]), N.position, ref S[444]), N.set, ref S[445], J.X(J.Get(L_122, N.p, ref S[446]), ref S[447]), (J.N(J.Get(J.Get(L_122, N.p, ref S[448]), N.top, ref S[449])) - 0.25d), J.Z(J.Get(L_122, N.p, ref S[450]), ref S[451]));
}
{ Val g_127 = J.At(J.Get(self, N.gears, ref S[452]), 2d);
{ Arr t28 = J.It(J.Get(self, N.pistons, ref S[453])); for (int it28 = 0; it28 < t28.n; it28++) { Val q_128 = t28.a[it28];
{ Val want_129 = ((J.N(J.Get(g_127, N.spin, ref S[455])) > 0d) ? J.Add(J.Add(J.Y(J.Get(q_128, N.p, ref S[456]), ref S[457]), J.Get(q_128, N.@base, ref S[458])), (Val)((1.6d * (0.5d + (0.5d * Lib.Sin(((J.N(J.Get(self, N.t, ref S[459])) * 1.7d) - (J.N(J.Get(q_128, N.k, ref S[460])) * 0.35d)))))))) : (Val)((J.Yn(J.Get(q_128, N.p, ref S[461]), ref S[462]) + 0.3d)));
Val before_130 = J.Get(J.Get(q_128, N.plat, ref S[463]), N.top, ref S[464]);
_ = J.Set(J.Tmp(out Val t29, J.Get(q_128, N.plat, ref S[465])), N.top, ref S[469], J.Add(J.Get(t29, N.top, ref S[466]), (Val)(((J.N(want_129) - J.N(J.Get(J.Get(q_128, N.plat, ref S[467]), N.top, ref S[468]))) * Lib.Min(1d, (J.N(dt_109) * 4d))))));
_ = J.Set(J.Get(q_128, N.plat, ref S[473]), N.bottom, ref S[474], (J.N(J.Get(J.Get(q_128, N.plat, ref S[471]), N.top, ref S[472])) - 0.4d));
_ = J.Set(J.Get(q_128, N.plat, ref S[478]), N.vy, ref S[479], ((J.N(J.Get(J.Get(q_128, N.plat, ref S[476]), N.top, ref S[477])) - J.N(before_130)) / Lib.Max(J.N(dt_109), 0.001d)));
_ = J.M(J.Get(J.Get(q_128, N.m, ref S[480]), N.position, ref S[481]), N.set, ref S[482], J.X(J.Get(q_128, N.p, ref S[483]), ref S[484]), J.Get(J.Get(q_128, N.plat, ref S[485]), N.top, ref S[486]), J.Z(J.Get(q_128, N.p, ref S[487]), ref S[488]));
_ = J.Set(J.Get(J.Get(q_128, N.m, ref S[495]), N.scale, ref S[496]), N.y, ref S[497], Lib.Max(0.3d, (J.N(J.Get(J.Get(q_128, N.plat, ref S[491]), N.top, ref S[492])) - J.Yn(J.Get(q_128, N.p, ref S[493]), ref S[494]))));
} } }
}
{ Val g_131 = default(Val);
g_131 = J.At(J.Get(self, N.gears, ref S[498]), 3d);
double n_132 = J.Len(J.Get(self, N.cogs, ref S[499]));
_ = J.M(J.Get(self, N.cogs, ref S[500]), N.forEach, ref S[501], J.F2((_26, c_133, i_134) => { bool on_135 = ((J.N(J.Get(g_131, N.spin, ref S[503])) > 0d) ? ((J.N(J.At(SPIN_19, 3d)) - J.N(J.Get(g_131, N.spin, ref S[505]))) > (J.N(i_134) * 0.18d)) : false);
_ = J.Set(c_133, N.k, ref S[508], J.Add(J.Get(c_133, N.k, ref S[506]), (Val)((((on_135 ? 1d : 0d) - J.N(J.Get(c_133, N.k, ref S[507]))) * Lib.Min(1d, (J.N(dt_109) * 8d))))));
_ = J.M(J.Get(J.Get(c_133, N.m, ref S[509]), N.scale, ref S[510]), N.setScalar, ref S[511], Lib.Max(0.01d, J.N(J.Get(c_133, N.k, ref S[512]))));
if (on_135) { _ = J.Set(J.Tmp(out Val t33, J.Get(J.Get(c_133, N.m, ref S[513]), N.rotation, ref S[514])), N.z, ref S[516], (J.Zn(t33, ref S[515]) + (J.N(dt_109) * 2d)));
}
_ = J.M(self, N.setOn, ref S[517], c_133, (on_135 && (J.N(J.Get(c_133, N.k, ref S[519])) > 0.6d)));
return default(Val);
}));
}
bool near_115 = (Lib.Hypot((J.Xn(p_112, ref S[526]) - J.Xn(J.Get(self, N.C, ref S[527]), ref S[528])), (J.Zn(p_112, ref S[529]) - J.Zn(J.Get(self, N.C, ref S[530]), ref S[531]))) < 12d);
if (((!J.T(J.Get(T_113, N.seen, ref S[532])) && near_115) && (J.Yn(p_112, ref S[534]) > (y0_114 - 1d)))) { _ = J.Set(T_113, N.seen, ref S[535], 1d);
_ = J.M(J.Get(G_110, N.ui, ref S[536]), N.banner, ref S[537], "east of Clockroot", "The Clocktower", "Every machine runs only while its gear turns");
_ = J.M(G_110, N.save, ref S[538]);
}
if (((!J.T(J.Get(T_113, N.done, ref S[539])) && near_115) && (J.Yn(p_112, ref S[541]) > (J.N(J.Add((Val)(y0_114), J.At(FLOOR_18, 3d))) - 1d)))) { _ = J.M(self, N.spawnGuards, ref S[542]);
if (((J.T(J.Len(J.Get(self, N.guards, ref S[543]))) && J.T(J.M(J.Get(self, N.guards, ref S[544]), N.every, ref S[545], J.F1((_27, g_136) => J.Get(g_136, N.dead, ref S[546]))))) && !J.T(J.Get(self, N.cleared, ref S[547])))) { _ = J.Set(self, N.cleared, ref S[548], true);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(G_110, N.ui, ref S[549]), N.banner, ref S[550], "the garrison falls", "The chest unlocks", "");
}
}
if (((((J.Yn(p_112, ref S[552]) < (J.N(J.Add((Val)(y0_114), J.At(FLOOR_18, 3d))) - 6d)) && J.T(J.Len(J.Get(self, N.guards, ref S[553])))) && !J.T(J.Get(T_113, N.done, ref S[554]))) && J.T(J.M(J.Get(self, N.guards, ref S[555]), N.some, ref S[556], J.F1((_28, g_137) => (Val)(!J.T(J.Get(g_137, N.dead, ref S[557])))))))) { { Arr t35 = J.It(J.Get(self, N.guards, ref S[558])); for (int it35 = 0; it35 < t35.n; it35++) { Val g_138 = t35.a[it35];
{ _ = J.Set(g_138, N.dead, ref S[559], true);
_ = J.Set(J.Get(g_138, N.obj, ref S[561]), N.visible, ref S[562], false);
} } }
_ = J.Set(self, N.guards, ref S[563], J.A());
}
_ = J.M(J.Get(J.Get(self, N.glow, ref S[564]), N.scale, ref S[565]), N.setScalar, ref S[566], ((!J.T(J.Get(T_113, N.done, ref S[567])) && J.T(J.Get(self, N.cleared, ref S[568]))) ? (4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[569])) * 3d)) * 0.5d)) : 0.01d));
return default(Val);
}
}
}

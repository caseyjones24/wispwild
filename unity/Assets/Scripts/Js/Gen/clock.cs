// Written by unity/tools/translate from src/clock.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_clock {
static readonly Site[] S = new Site[705];
static readonly Lit L0 = new Lit(N.color, N.emissive, N.flatShading);
static readonly Lit L1 = new Lit(N.color, N.flatShading);
static readonly Lit L2 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L3 = new Lit(N.i, N.pos, N.wheel, N.flat, N.glow, N.spin, N.angle);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L6 = new Lit(N.x, N.z, N.@base, N.top);
static readonly Lit L7 = new Lit(N.p, N.low, N.high, N.mesh);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vy);
static readonly Lit L9 = new Lit(N.p, N.mesh, N.wheel, N.y0, N.y1, N.k);
static readonly Lit L10 = new Lit(N.pv, N.A, N.rot, N.ang, N.y, N.p);
static readonly Lit L11 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vx, N.vz);
static readonly Lit L12 = new Lit(N.color);
static readonly Lit L13 = new Lit(N.i, N.pos, N.hr, N.mn, N.glow, N.set, N.t, N.lit, N.beacon, N.radius);
static readonly Lit L14 = new Lit(N.get);
static readonly Lit L15 = new Lit(N.color, N.transparent, N.opacity, N.fog, N.depthWrite);
static readonly Lit L16 = new Lit(N.html, N.act);
static readonly Lit L17 = new Lit(N.n, N.color, N.speed, N.life, N.size);
public static Val v3_16;
public static double TOWER_R_17;
public static double TOWER_H_18;
public static double COGS_19;
public static double LIFT_SPEED_20;
public static double ARM_W_21;
public static Val SPIN_22;
public static readonly Cls Clock_25 = new Cls("Clock");
static Arr kept47;
static Arr kept48;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_16 = default(Val); TOWER_R_17 = default(double); TOWER_H_18 = default(double); COGS_19 = default(double); LIFT_SPEED_20 = default(double); ARM_W_21 = default(double); SPIN_22 = default(Val); }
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
v3_16 = (Val)new Three.Vector3();
TOWER_R_17 = 4d;
TOWER_H_18 = 12d;
COGS_19 = 6d;
LIFT_SPEED_20 = 2.6d;
ARM_W_21 = 0.42d;
SPIN_22 = J.A(10d, 7.5d, 13d);
Clock_25.Setup(default(Val));
Clock_25.ctor = (Fn)J.F1(Clock_25_ctor).o;
Clock_25.Method(N.restore, J.F0(Clock_25_restore));
Clock_25.Method(N.interact, J.F1(Clock_25_interact));
Clock_25.Method(N.setClock, J.F2(Clock_25_setClock));
Clock_25.Method(N.gust, J.F2(Clock_25_gust));
Clock_25.Method(N.targets, J.F3(Clock_25_targets));
Clock_25.Method(N.waterAt, J.F0(Clock_25_waterAt));
Clock_25.Method(N.fireAt, J.F0(Clock_25_fireAt));
Clock_25.Method(N.solidHit, J.F0(Clock_25_solidHit));
Clock_25.Method(N.update, J.F1(Clock_25_update));
return default(Val);
}
public static Val Clock_25_ctor(Val self, Val G_38) { Val s_39 = default(Val);
Val I_42 = default(Val);
Val brass_44 = default(Val);
Val stone_45 = default(Val);
Val bark_46 = default(Val);
Val moss_47 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_38);
s_39 = J.Get(G_38, N.scene, ref S[1]);
Val Q_40 = J.Get(G_38, N.quests, ref S[2]);
Val st_41 = J.Get(G_38, N.state, ref S[3]);
_ = J.Set(st_41, N.clock, ref S[5], (J.T(out Val t1, J.Get(st_41, N.clock, ref S[4])) ? t1 : (Val)J.O0()));
_ = J.Set(J.Get(st_41, N.clock, ref S[9]), N.clocks, ref S[10], (J.T(out Val t3, J.Get(J.Get(st_41, N.clock, ref S[7]), N.clocks, ref S[8])) ? t3 : J.A(0d, 0d, 0d)));
I_42 = J.Set(self, N.isl, ref S[13], J.M(M_world.ISLANDS_128, N.find, ref S[11], J.F1((_2, i_51) => (Val)(J.Eq(J.Get(i_51, N.id, ref S[12]), (Val)("clock"))))));
Val S_43 = J.Get(I_42, N.S, ref S[14]);
brass_44 = J.Set(self, N.brass, ref S[15], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 13146696d, 2759174d, true))));
stone_45 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 9077364d, true)));
bark_46 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 6965808d, true)));
moss_47 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 6261300d, true)));
Val lv_48(Val o_52) { _ = J.Set(J.Get(o_52, N.userData, ref S[17]), N.level, ref S[18], "clock");
_ = J.M(s_39, N.add, ref S[19], o_52);
return o_52;
}
Val gear_49(Val pos_53, double r_54, double axisYaw_55, double i_56, Val flat_57) { Val g_58 = (Val)new Three.Group();
_ = J.M(J.Get(g_58, N.position, ref S[20]), N.copy, ref S[21], pos_53);
_ = lv_48(g_58);
if (!J.T(flat_57)) { Val post_61 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.3d, 0.4d, (r_54 + 1.2d), 6d), stone_45);
_ = J.Set(J.Get(post_61, N.position, ref S[23]), N.y, ref S[24], ((r_54 + 1.2d) / 2d));
_ = J.Set(post_61, N.castShadow, ref S[25], true);
_ = J.M(g_58, N.add, ref S[26], post_61);
}
Val w_59 = gearMesh_24(r_54, 12d, 0.5d, brass_44);
if (J.T(flat_57)) { _ = J.Set(J.Get(w_59, N.rotation, ref S[28]), N.x, ref S[29], (Math.PI / 2d));
_ = J.Set(J.Get(w_59, N.position, ref S[31]), N.y, ref S[32], 0.3d);
} else { _ = J.Set(J.Get(w_59, N.position, ref S[34]), N.y, ref S[35], (r_54 + 1.2d));
_ = J.Set(J.Get(w_59, N.rotation, ref S[37]), N.y, ref S[38], axisYaw_55);
}
_ = J.M(g_58, N.add, ref S[39], w_59);
Val glow_60 = M_fx.glowSprite_24((Val)(16762992d), 3d, 0d);
_ = J.Set(J.Get(glow_60, N.position, ref S[41]), N.y, ref S[42], (J.T(flat_57) ? 0.6d : (r_54 + 1.2d)));
_ = J.M(g_58, N.add, ref S[43], glow_60);
if (!J.T(flat_57)) { _ = J.M(M_world.colliders_154, N.push, ref S[44], J.O(L2, J.X(pos_53, ref S[45]), J.Z(pos_53, ref S[46]), 0.6d, ((J.Yn(pos_53, ref S[47]) + (r_54 * 2d)) + 1.2d)));
}
return J.O(L3, i_56, J.M(J.M(pos_53, N.clone, ref S[48]), N.setY, ref S[49], (J.Yn(pos_53, ref S[50]) + (J.T(flat_57) ? 0.5d : (r_54 + 1.2d)))), w_59, flat_57, glow_60, 0d, 0d);
}
_ = J.Set(self, N.towers, ref S[95], J.M(M_world.CTOWERS_72, N.map, ref S[51], J.F2((_5, t_62, i_63) => { Val c_64 = M_world.P_147((Val)("clock"), J.Xn(t_62, ref S[52]), J.Zn(t_62, ref S[53]), 0d);
double base_65 = J.Yn(c_64, ref S[54]);
double top_66 = (base_65 + TOWER_H_18);
Val g_67 = (Val)new Three.Group();
_ = J.M(J.Get(g_67, N.position, ref S[55]), N.set, ref S[56], J.X(c_64, ref S[57]), base_65, J.Z(c_64, ref S[58]));
_ = lv_48(g_67);
Val col_68 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((TOWER_R_17 * 0.95d), (TOWER_R_17 * 1.08d), (TOWER_H_18 + 2d), 10d, 3d), stone_45);
_ = J.Set(J.Get(col_68, N.position, ref S[60]), N.y, ref S[61], ((TOWER_H_18 / 2d) - 1d));
_ = J.Set(J.Get(col_68, N.userData, ref S[63]), N.look, ref S[64], "brick");
_ = J.Set(col_68, N.castShadow, ref S[66], J.Set(col_68, N.receiveShadow, ref S[65], true));
_ = J.M(g_67, N.add, ref S[67], col_68);
{ Arr t13 = J.It(J.A(2.5d, 7d, (TOWER_H_18 - 0.3d))); for (int it13 = 0; it13 < t13.n; it13++) { Val y_70 = t13.a[it13];
{ Val band_71 = (Val)new Three.Mesh((Val)new Three.TorusGeometry((TOWER_R_17 * 1.02d), 0.18d, 5d, 20d), brass_44);
_ = J.Set(J.Get(band_71, N.rotation, ref S[69]), N.x, ref S[70], (Math.PI / 2d));
_ = J.Set(J.Get(band_71, N.position, ref S[72]), N.y, ref S[73], y_70);
_ = J.M(g_67, N.add, ref S[74], band_71);
} } }
Val cap_69 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((TOWER_R_17 * 1.04d), TOWER_R_17, 0.5d, 10d), moss_47);
_ = J.Set(J.Get(cap_69, N.position, ref S[76]), N.y, ref S[77], (TOWER_H_18 - 0.2d));
_ = J.Set(cap_69, N.receiveShadow, ref S[78], true);
_ = J.M(g_67, N.add, ref S[79], cap_69);
{ double k_72 = 0d;
for (; (k_72 < 3d); k_72++) { { Val root_73 = (Val)new Three.Mesh((Val)new Three.TorusGeometry((TOWER_R_17 * 0.9d), 0.5d, 5d, 12d, (Math.PI * 0.7d)), bark_46);
_ = J.Set(J.Get(root_73, N.position, ref S[81]), N.y, ref S[82], (0.6d + (k_72 * 0.3d)));
_ = J.M(J.Get(root_73, N.rotation, ref S[83]), N.set, ref S[84], ((Math.PI / 2d) + 0.3d), (k_72 * 2.1d), 0d);
_ = J.M(g_67, N.add, ref S[85], root_73);
} } }
_ = J.M(J.Get(G_38, N.platforms, ref S[86]), N.push, ref S[87], J.O(L4, J.X(c_64, ref S[88]), J.Z(c_64, ref S[89]), TOWER_R_17, top_66, (base_65 - 2d), true));
_ = J.M(M_world.colliders_154, N.push, ref S[90], J.O(L5, J.X(c_64, ref S[91]), J.Z(c_64, ref S[92]), TOWER_R_17, top_66, true));
return J.O(L6, J.X(c_64, ref S[93]), J.Z(c_64, ref S[94]), base_65, top_66);
})));
{ Val t_74 = J.At(J.Get(self, N.towers, ref S[96]), 0d);
double h_75 = 3.6d;
Val b_76 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1d, 1.2d, h_75, 8d), stone_45);
_ = J.M(J.Get(b_76, N.position, ref S[97]), N.set, ref S[98], J.X(t_74, ref S[99]), J.Add(J.Get(t_74, N.top, ref S[100]), (Val)((h_75 / 2d))), J.Z(t_74, ref S[101]));
_ = J.Set(b_76, N.castShadow, ref S[102], true);
_ = lv_48(b_76);
Val bell_77 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.8d, 12d, 8d, 0d, (Math.PI * 2d), 0d, (Math.PI / 1.6d)), brass_44);
_ = J.M(J.Get(bell_77, N.position, ref S[103]), N.set, ref S[104], J.X(t_74, ref S[105]), J.Add(J.Add(J.Get(t_74, N.top, ref S[106]), (Val)(h_75)), (Val)(1.6d)), J.Z(t_74, ref S[107]));
_ = J.Set(J.Get(bell_77, N.rotation, ref S[109]), N.x, ref S[110], Math.PI);
_ = lv_48(bell_77);
_ = J.M(J.Get(G_38, N.platforms, ref S[111]), N.push, ref S[112], J.O(L4, J.X(t_74, ref S[113]), J.Z(t_74, ref S[114]), 1.2d, J.Add(J.Get(t_74, N.top, ref S[115]), (Val)(h_75)), (J.N(J.Get(t_74, N.top, ref S[116])) - 0.5d), true));
_ = J.SetK(J.Get(Q_40, N.blossoms, ref S[121]), "clock-bell", J.New((Val)M_quests.Blossom_17, "clock-bell", "clock", (Val)new Three.Vector3((J.Xn(t_74, ref S[118]) + 0.6d), J.Add(J.Add(J.Get(t_74, N.top, ref S[119]), (Val)(h_75)), (Val)(1.3d)), J.Z(t_74, ref S[120])), s_39));
_ = J.M(J.Get(Q_40, N.summits, ref S[122]), N.push, ref S[123], J.New((Val)M_quests.Summit_26, "clock-bell", (Val)new Three.Vector3(J.X(t_74, ref S[124]), J.Add(J.Get(t_74, N.top, ref S[125]), (Val)(h_75)), J.Z(t_74, ref S[126])), 1.6d));
_ = J.Set(Q_40, N.all, ref S[128], Lib.Object_values(J.Get(Q_40, N.blossoms, ref S[127])));
}
{ Val t_78 = J.At(J.Get(self, N.towers, ref S[129]), 0d);
double dx_79 = (J.Gn(I_42, N.cx, ref S[130]) - J.Xn(t_78, ref S[131]));
double dz_80 = (J.N(J.Get(I_42, N.cz, ref S[132])) - J.Zn(t_78, ref S[133]));
double d_81 = Lib.Hypot(dx_79, dz_80);
double ux_82 = (dx_79 / d_81);
double uz_83 = (dz_80 / d_81);
double lx_84 = (J.Xn(t_78, ref S[134]) + (ux_82 * (TOWER_R_17 + 1.7d)));
double lz_85 = (J.Zn(t_78, ref S[135]) + (uz_83 * (TOWER_R_17 + 1.7d)));
double ly_86 = (M_world.groundAt_144(lx_84, lz_85, J.N(J.Add(J.Get(t_78, N.@base, ref S[136]), (Val)(3d)))) + 0.25d);
Val mesh_87 = gearMesh_24(1.6d, 10d, 0.4d, brass_44);
_ = J.Set(J.Get(mesh_87, N.rotation, ref S[138]), N.x, ref S[139], (Math.PI / 2d));
Val holder_88 = lv_48((Val)new Three.Group());
_ = J.M(holder_88, N.add, ref S[140], mesh_87);
_ = J.M(J.Get(holder_88, N.position, ref S[141]), N.set, ref S[142], lx_84, ly_86, lz_85);
{ Arr t21 = (kept47 ??= J.It(J.A((-1d), 1d))); for (int it21 = 0; it21 < t21.n; it21++) { Val sx_91 = t21.a[it21];
{ Val rail_92 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.25d, (TOWER_H_18 + 1d), 0.25d), bark_46);
_ = J.M(J.Get(rail_92, N.position, ref S[143]), N.set, ref S[144], (lx_84 + ((uz_83 * 1.9d) * J.N(sx_91))), J.Add(J.Get(t_78, N.@base, ref S[145]), (Val)((TOWER_H_18 / 2d))), (lz_85 - ((ux_82 * 1.9d) * J.N(sx_91))));
_ = J.Set(rail_92, N.castShadow, ref S[146], true);
_ = lv_48(rail_92);
} } }
_ = J.Set(self, N.lift, ref S[148], J.O(L7, J.O(L8, lx_84, lz_85, 1.6d, ly_86, (ly_86 - 0.6d), true, 0d), ly_86, J.Get(t_78, N.top, ref S[147]), holder_88));
_ = J.M(J.Get(G_38, N.platforms, ref S[149]), N.push, ref S[150], J.Get(J.Get(self, N.lift, ref S[151]), N.p, ref S[152]));
double gx_89 = ((lx_84 + (ux_82 * 4.6d)) + (uz_83 * 1.5d));
double gz_90 = ((lz_85 + (uz_83 * 4.6d)) - (ux_82 * 1.5d));
_ = J.Set(self, N.gears, ref S[154], J.A(gear_49((Val)new Three.Vector3(gx_89, M_world.groundAt_144(gx_89, gz_90, J.N(J.Add(J.Get(t_78, N.@base, ref S[153]), (Val)(4d)))), gz_90), 1.5d, Lib.Atan2(ux_82, uz_83), 0d, default(Val))));
}
{ Val t_93 = J.At(J.Get(self, N.towers, ref S[155]), 1d);
_ = J.Set(self, N.cogs, ref S[156], J.A());
{ double k_94 = 0d;
for (; (k_94 < COGS_19); k_94++) { { double a_95 = ((Math.PI * 0.75d) + (k_94 * 0.95d));
double x_96 = (J.Xn(t_93, ref S[157]) + (Lib.Cos(a_95) * (TOWER_R_17 + 1.5d)));
double z_97 = (J.Zn(t_93, ref S[158]) + (Lib.Sin(a_95) * (TOWER_R_17 + 1.5d)));
double y0_98 = (M_world.groundAt_144(x_96, z_97, J.N(J.Add(J.Get(t_93, N.@base, ref S[159]), (Val)(3d)))) - 0.6d);
double y1_99 = (J.N(J.Add(J.Get(t_93, N.@base, ref S[160]), (Val)((2d * (k_94 + 1d))))) - ((k_94 == (COGS_19 - 1d)) ? 0.3d : 0d));
Val m_100 = gearMesh_24(1.45d, 9d, 0.45d, brass_44);
_ = J.Set(J.Get(m_100, N.rotation, ref S[162]), N.x, ref S[163], (Math.PI / 2d));
Val h_101 = lv_48((Val)new Three.Group());
_ = J.M(h_101, N.add, ref S[164], m_100);
_ = J.M(J.Get(h_101, N.position, ref S[165]), N.set, ref S[166], x_96, y0_98, z_97);
Val p_102 = J.O(L8, x_96, z_97, 1.5d, y0_98, (y0_98 - 0.6d), true, 0d);
_ = J.M(J.Get(G_38, N.platforms, ref S[167]), N.push, ref S[168], p_102);
_ = J.M(J.Get(self, N.cogs, ref S[169]), N.push, ref S[170], J.O(L9, p_102, h_101, m_100, y0_98, y1_99, 0d));
} } }
_ = J.M(J.Get(self, N.gears, ref S[171]), N.push, ref S[172], gear_49(M_world.P_147((Val)("clock"), 14d, 6d, 0d), 1.5d, (Math.PI / 2d), 1d, default(Val)));
}
{ Val pv_103 = M_world.P_147((Val)("clock"), J.Xn(M_world.CPIVOT_73, ref S[173]), J.Zn(M_world.CPIVOT_73, ref S[174]), 0d);
Val A_104 = J.Get(M_world.CPIVOT_73, N.arm, ref S[175]);
Val g_105 = lv_48((Val)new Three.Group());
_ = J.M(J.Get(g_105, N.position, ref S[176]), N.copy, ref S[177], pv_103);
Val post_106 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.8d, 1.1d, 2.2d, 8d), stone_45);
_ = J.Set(J.Get(post_106, N.position, ref S[179]), N.y, ref S[180], 1.1d);
_ = J.Set(post_106, N.castShadow, ref S[181], true);
_ = J.M(g_105, N.add, ref S[182], post_106);
_ = J.M(M_world.colliders_154, N.push, ref S[183], J.O(L2, J.X(pv_103, ref S[184]), J.Z(pv_103, ref S[185]), 1.2d, (J.Yn(pv_103, ref S[186]) + 2.2d)));
double ay_107 = (M_world.groundAt_144(J.Xn(pv_103, ref S[187]), J.N(J.Add(J.Z(pv_103, ref S[188]), A_104)), (J.Yn(pv_103, ref S[189]) + 5d)) + 0.9d);
Val rot_108 = (Val)new Three.Group();
_ = J.Set(J.Get(rot_108, N.position, ref S[191]), N.y, ref S[192], 2.2d);
_ = J.M(g_105, N.add, ref S[193], rot_108);
Val beam_109 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(ARM_W_21, 0.35d, A_104), bark_46);
_ = J.M(J.Get(beam_109, N.position, ref S[194]), N.set, ref S[195], 0d, (((ay_107 - J.Yn(pv_103, ref S[196])) - 2.2d) + 0.4d), (J.N(A_104) / 2d));
_ = J.Set(beam_109, N.castShadow, ref S[197], true);
_ = J.M(rot_108, N.add, ref S[198], beam_109);
Val end_110 = gearMesh_24(1.8d, 12d, 0.45d, brass_44);
_ = J.Set(J.Get(end_110, N.rotation, ref S[200]), N.x, ref S[201], (Math.PI / 2d));
_ = J.M(J.Get(end_110, N.position, ref S[202]), N.set, ref S[203], 0d, ((ay_107 - J.Yn(pv_103, ref S[204])) - 2.2d), A_104);
_ = J.M(rot_108, N.add, ref S[205], end_110);
Val top_111 = gear_49((Val)new Three.Vector3(J.X(pv_103, ref S[206]), (J.Yn(pv_103, ref S[207]) + 2.3d), J.Z(pv_103, ref S[208])), 1.3d, 0d, 2d, (Val)(true));
_ = J.M(J.Get(self, N.gears, ref S[209]), N.push, ref S[210], top_111);
_ = J.Set(self, N.arm, ref S[213], J.O(L10, pv_103, A_104, rot_108, (Math.PI / 2d), ay_107, J.O(L11, J.X(pv_103, ref S[211]), J.Add(J.Z(pv_103, ref S[212]), A_104), 1.8d, (ay_107 + 0.22d), (ay_107 - 0.5d), true, 0d, 0d)));
_ = J.M(J.Get(G_38, N.platforms, ref S[214]), N.push, ref S[215], J.Get(J.Get(self, N.arm, ref S[216]), N.p, ref S[217]));
}
Val isle_50 = J.M(M_world.ISLANDS_128, N.find, ref S[218], J.F1((_6, i_112) => (Val)(J.Eq(J.Get(i_112, N.id, ref S[219]), (Val)("clockisle")))));
_ = J.Set(self, N.clocks, ref S[280], J.M(J.A(J.A(J.X(J.At(J.Get(self, N.towers, ref S[220]), 0d), ref S[221]), J.Get(J.At(J.Get(self, N.towers, ref S[222]), 0d), N.top, ref S[223]), J.Z(J.At(J.Get(self, N.towers, ref S[224]), 0d), ref S[225]), 1d), J.A(J.X(J.At(J.Get(self, N.towers, ref S[226]), 1d), ref S[227]), J.Get(J.At(J.Get(self, N.towers, ref S[228]), 1d), N.top, ref S[229]), J.Z(J.At(J.Get(self, N.towers, ref S[230]), 1d), ref S[231]), 1d), J.A(J.Get(isle_50, N.cx, ref S[232]), M_world.groundAt_144(J.Gn(isle_50, N.cx, ref S[233]), J.N(J.Get(isle_50, N.cz, ref S[234])), (J.Gn(isle_50, N.cy, ref S[235]) + 5d)), J.Get(isle_50, N.cz, ref S[236]), 0d)), N.map, ref S[237], J.F2((_7, p7_0, i_117) => { Val x_113 = J.At(p7_0, 0d);
Val y_114 = J.At(p7_0, 1d);
Val z_115 = J.At(p7_0, 2d);
Val onTower_116 = J.At(p7_0, 3d);
Val g_122 = default(Val);
double off_118 = (J.T(onTower_116) ? 2.2d : 0d);
double ox_119 = (J.T(onTower_116) ? ((J.Gn(I_42, N.cx, ref S[238]) - J.N(x_113)) / Lib.Hypot((J.Gn(I_42, N.cx, ref S[239]) - J.N(x_113)), (J.N(J.Get(I_42, N.cz, ref S[240])) - J.N(z_115)))) : 0d);
double oz_120 = (J.T(onTower_116) ? ((J.N(J.Get(I_42, N.cz, ref S[241])) - J.N(z_115)) / Lib.Hypot((J.Gn(I_42, N.cx, ref S[242]) - J.N(x_113)), (J.N(J.Get(I_42, N.cz, ref S[243])) - J.N(z_115)))) : 1d);
Val p_121 = (Val)new Three.Vector3(J.Add(x_113, (Val)((ox_119 * off_118))), y_114, J.Add(z_115, (Val)((oz_120 * off_118))));
g_122 = lv_48((Val)new Three.Group());
_ = J.M(J.Get(g_122, N.position, ref S[244]), N.copy, ref S[245], p_121);
_ = J.Set(J.Get(g_122, N.rotation, ref S[247]), N.y, ref S[248], Lib.Atan2(ox_119, oz_120));
Val ped_123 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.35d, 0.5d, 1.6d, 6d), stone_45);
_ = J.Set(J.Get(ped_123, N.position, ref S[250]), N.y, ref S[251], 0.8d);
_ = J.M(g_122, N.add, ref S[252], ped_123);
Val face_124 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.25d, 24d), (Val)new Three.MeshBasicMaterial(J.O(L12, 15260864d)));
_ = J.M(J.Get(face_124, N.position, ref S[253]), N.set, ref S[254], 0d, 2.6d, 0.12d);
_ = J.M(g_122, N.add, ref S[255], face_124);
Val back_125 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.4d, 1.4d, 0.22d, 24d), brass_44);
_ = J.Set(J.Get(back_125, N.rotation, ref S[257]), N.x, ref S[258], (Math.PI / 2d));
_ = J.Set(J.Get(back_125, N.position, ref S[260]), N.y, ref S[261], 2.6d);
_ = J.M(g_122, N.add, ref S[262], back_125);
Val hand_126(double len_130, double w_131) { Val h_132 = (Val)new Three.Group();
Val m_133 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(w_131, len_130, 0.05d), (Val)new Three.MeshBasicMaterial(J.O(L12, 2760728d)));
_ = J.Set(J.Get(m_133, N.position, ref S[264]), N.y, ref S[265], (len_130 / 2d));
_ = J.M(h_132, N.add, ref S[266], m_133);
_ = J.M(J.Get(h_132, N.position, ref S[267]), N.set, ref S[268], 0d, 2.6d, 0.2d);
_ = J.M(g_122, N.add, ref S[269], h_132);
return h_132;
}
Val hr_127 = hand_126(0.7d, 0.12d);
Val mn_128 = hand_126(1.05d, 0.08d);
_ = J.Set(J.Get(hr_127, N.rotation, ref S[271]), N.z, ref S[272], J.Add((Val)(2.1d), i_117));
_ = J.Set(J.Get(mn_128, N.rotation, ref S[274]), N.z, ref S[275], ((-1.2d) - (J.N(i_117) * 2d)));
Val glow_129 = M_fx.glowSprite_24((Val)(16767120d), 5d, 0d);
_ = J.Set(J.Get(glow_129, N.position, ref S[277]), N.y, ref S[278], 2.6d);
_ = J.M(g_122, N.add, ref S[279], glow_129);
return J.O(L13, i_117, p_121, hr_127, mn_128, glow_129, false, 0d, false, Val.Null, 0d);
})));
_ = J.MN(J.Get(G_38, N.allLamps, ref S[282]), N.push, ref S[283], J.A0().AddAll(J.Get(self, N.clocks, ref S[281])));
{ Arr t34 = J.It(J.Get(self, N.clocks, ref S[284])); for (int it34 = 0; it34 < t34.n; it34++) { Val c_134 = t34.a[it34];
{ _ = Lib.Object_defineProperty(c_134, "radius", J.O(L14, J.F0((_9) => (Val)((J.T(J.Get(c_134, N.set, ref S[285])) ? 15d : 0d)))));
} } }
{ Arr t35 = J.It(J.Get(self, N.clocks, ref S[286])); for (int it35 = 0; it35 < t35.n; it35++) { Val c_135 = t35.a[it35];
{ _ = Lib.Object_defineProperty(c_135, "lit", J.O(L14, J.F0((_10) => J.Get(c_135, N.set, ref S[287]))));
} } }
_ = J.Set(self, N.heart, ref S[288], J.New((Val)M_entities.Heart_88, M_world.P_147((Val)("clock"), 0d, 0d, 0d), s_39, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[289]), N.mat, ref S[290]), N.color, ref S[291]), N.setHex, ref S[292], 12098138d);
_ = J.Set(self, N.rings, ref S[293], lv_48((Val)new Three.Group()));
_ = J.M(J.Get(J.Get(self, N.rings, ref S[294]), N.position, ref S[295]), N.set, ref S[296], J.Get(I_42, N.cx, ref S[297]), (J.Gn(I_42, N.cy, ref S[298]) + 190d), (J.N(J.Get(I_42, N.cz, ref S[299])) - 40d));
{ double k_136 = 0d;
for (; (k_136 < 3d); k_136++) { { Val r_137 = (Val)new Three.Mesh((Val)new Three.TorusGeometry((170d + (k_136 * 70d)), (1.6d + (k_136 * 0.6d)), 6d, 120d), (Val)new Three.MeshBasicMaterial(J.O(L15, (Val)new Three.Color(0.9d, 0.7d, 0.35d), true, 0.35d, false, false)));
_ = J.M(J.Get(r_137, N.rotation, ref S[300]), N.set, ref S[301], (1.2d + (k_136 * 0.25d)), (k_136 * 0.9d), (0.3d * k_136));
_ = J.M(J.Get(self, N.rings, ref S[302]), N.add, ref S[303], r_137);
} } }
{ Val segs_139 = default(Val);
Val keep_141 = default(Val);
Val RR_138 = rngf_23(81d);
segs_139 = J.M(J.Get(I_42, N.paths, ref S[304]), N.flatMap, ref S[305], J.F1((_11, p_154) => J.M(J.M(p_154, N.slice, ref S[306], 1d), N.map, ref S[307], J.F2((_12, b_155, k_156) => J.A(J.GetK(p_154, k_156), b_155)))));
Val segD_140(double x_157, double z_158) => Lib.Math_minN(J.A0().AddAll(J.M(segs_139, N.map, ref S[308], J.F1((_14, p14_0) => { Val a_159 = J.At(p14_0, 0d);
Val b_160 = J.At(p14_0, 1d);
double dx_161 = (J.N(J.At(b_160, 0d)) - J.N(J.At(a_159, 0d)));
double dz_162 = (J.N(J.At(b_160, 1d)) - J.N(J.At(a_159, 1d)));
double t_163 = Lib.Max(0d, Lib.Min(1d, ((((x_157 - J.N(J.At(a_159, 0d))) * dx_161) + ((z_158 - J.N(J.At(a_159, 1d))) * dz_162)) / ((dx_161 * dx_161) + (dz_162 * dz_162)))));
return (Val)(Lib.Hypot(((x_157 - J.N(J.At(a_159, 0d))) - (dx_161 * t_163)), ((z_158 - J.N(J.At(a_159, 1d))) - (dz_162 * t_163))));
}))));
keep_141 = J.A(J.A(J.X(J.At(M_world.CTOWERS_72, 0d), ref S[309]), J.Z(J.At(M_world.CTOWERS_72, 0d), ref S[310]), 11d), J.A(J.X(J.At(M_world.CTOWERS_72, 1d), ref S[311]), J.Z(J.At(M_world.CTOWERS_72, 1d), ref S[312]), 9d), J.A(J.X(M_world.CPIVOT_73, ref S[313]), J.Z(M_world.CPIVOT_73, ref S[314]), 11d), J.A((-14d), 4d, 4d), J.A(14d, 6d, 4d), J.A(0d, 0d, 8d), J.A(0d, 38d, 8d));
bool ok_142(double lx_164, double lz_165) => (((Lib.Hypot(lx_164, lz_165) < (J.N(J.Get(I_42, N.R, ref S[316])) * 0.9d)) && (J.N(segD_140(lx_164, lz_165)) > 3d)) && !J.T(J.M(keep_141, N.some, ref S[317], J.F1((_16, p16_0) => { Val x_166 = J.At(p16_0, 0d);
Val z_167 = J.At(p16_0, 1d);
Val r_168 = J.At(p16_0, 2d);
return (Val)((Lib.Hypot((lx_164 - J.N(x_166)), (lz_165 - J.N(z_167))) < J.N(r_168))); }))));
double N_143 = 40d;
Val arch_144 = (Val)new Three.InstancedMesh((Val)new Three.TorusGeometry(2.4d, 0.42d, 6d, 14d, Math.PI), bark_46, N_143);
Val stem_145 = (Val)new Three.InstancedMesh(J.M((Val)new Three.CylinderGeometry(0.18d, 0.24d, 1d, 6d), N.translate, ref S[318], 0d, 0.5d, 0d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L12, 15260864d))), 60d);
Val cap_146 = (Val)new Three.InstancedMesh((Val)new Three.SphereGeometry(0.6d, 10d, 6d, 0d, (Math.PI * 2d), 0d, (Math.PI / 2d)), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L12, 13653306d))), 60d);
Val cog_147 = (Val)new Three.InstancedMesh((Val)new Three.CylinderGeometry(1d, 1d, 0.25d, 12d), brass_44, 30d);
Val m4_148 = (Val)new Three.Matrix4();
Val q_149 = (Val)new Three.Quaternion();
Val sc_150 = (Val)new Three.Vector3();
double na_151 = 0d;
double nm_152 = 0d;
double nc_153 = 0d;
{ double tries_169 = 0d;
for (; ((tries_169 < 3000d) && (((na_151 < N_143) || (nm_152 < 60d)) || (nc_153 < 30d))); tries_169++) { { double lx_170 = (((J.N(J.C(RR_138)) * 2d) - 1d) * J.N(J.Get(I_42, N.R, ref S[319])));
double lz_171 = (((J.N(J.C(RR_138)) * 2d) - 1d) * J.N(J.Get(I_42, N.R, ref S[320])));
if (!ok_142(lx_170, lz_171)) { continue;
}
Val p_172 = M_world.P_147((Val)("clock"), lx_170, lz_171, 0d);
Val kind_173 = J.C(RR_138);
if (((J.N(kind_173) < 0.35d) && (na_151 < N_143))) { double k_174 = (0.8d + (J.N(J.C(RR_138)) * 1.1d));
_ = J.M(q_149, N.setFromEuler, ref S[321], (Val)new Three.Euler(0d, (J.N(J.C(RR_138)) * 6d), 0d));
_ = J.M(m4_148, N.compose, ref S[322], J.M(v3_16, N.set, ref S[323], J.X(p_172, ref S[324]), (J.Yn(p_172, ref S[325]) - 0.4d), J.Z(p_172, ref S[326])), q_149, J.M(sc_150, N.set, ref S[327], k_174, k_174, k_174));
_ = J.M(arch_144, N.setMatrixAt, ref S[328], na_151++, m4_148);
} else if (((J.N(kind_173) < 0.75d) && (nm_152 < 60d))) { { double j_175 = 0d;
for (; ((j_175 < 3d) && (nm_152 < 60d)); j_175++) { { double x_176 = (J.Xn(p_172, ref S[329]) + ((J.N(J.C(RR_138)) - 0.5d) * 2d));
double z_177 = (J.Zn(p_172, ref S[330]) + ((J.N(J.C(RR_138)) - 0.5d) * 2d));
double y_178 = M_world.groundAt_144(x_176, z_177, (J.Yn(p_172, ref S[331]) + 3d));
double h_179 = (0.5d + (J.N(J.C(RR_138)) * 1.2d));
double w_180 = (0.6d + (J.N(J.C(RR_138)) * 0.9d));
_ = J.M(q_149, N.identity, ref S[332]);
_ = J.M(m4_148, N.compose, ref S[333], J.M(v3_16, N.set, ref S[334], x_176, y_178, z_177), q_149, J.M(sc_150, N.set, ref S[335], w_180, h_179, w_180));
_ = J.M(stem_145, N.setMatrixAt, ref S[336], nm_152, m4_148);
_ = J.M(m4_148, N.compose, ref S[337], J.M(v3_16, N.set, ref S[338], x_176, (y_178 + h_179), z_177), q_149, J.M(sc_150, N.set, ref S[339], w_180, w_180, w_180));
_ = J.M(cap_146, N.setMatrixAt, ref S[340], nm_152++, m4_148);
} } }
} else if ((nc_153 < 30d)) { _ = J.M(q_149, N.setFromEuler, ref S[341], (Val)new Three.Euler(((J.N(J.C(RR_138)) - 0.5d) * 0.5d), 0d, ((J.N(J.C(RR_138)) - 0.5d) * 0.5d)));
double k_181 = (0.6d + (J.N(J.C(RR_138)) * 1.2d));
_ = J.M(m4_148, N.compose, ref S[342], J.M(v3_16, N.set, ref S[343], J.X(p_172, ref S[344]), (J.Yn(p_172, ref S[345]) + 0.05d), J.Z(p_172, ref S[346])), q_149, J.M(sc_150, N.set, ref S[347], k_181, 1d, k_181));
_ = J.M(cog_147, N.setMatrixAt, ref S[348], nc_153++, m4_148);
}


} } }
_ = J.Set(arch_144, N.count, ref S[349], na_151);
_ = J.Set(stem_145, N.count, ref S[351], J.Set(cap_146, N.count, ref S[350], nm_152));
_ = J.Set(cog_147, N.count, ref S[352], nc_153);
{ Arr t36 = J.It(J.A(arch_144, stem_145, cap_146, cog_147)); for (int it36 = 0; it36 < t36.n; it36++) { Val im_182 = t36.a[it36];
{ _ = J.Set(im_182, N.castShadow, ref S[353], true);
_ = lv_48(im_182);
} } }
}
{ Arr t37 = (kept48 ??= J.It(J.A(J.A((-8d), 12d), J.A(8d, 12d), J.A((-20d), 6d), J.A(20d, 8d), J.A((-6d), (-16d)), J.A(6d, (-22d)), J.A((-26d), 14d), J.A(26d, 16d), J.A(0d, 28d), J.A((-14d), (-20d)), J.A(14d, (-18d))))); for (int it37 = 0; it37 < t37.n; it37++) { Val lx_183 = J.At(t37.a[it37], 0d);
Val lz_184 = J.At(t37.a[it37], 1d);
{ _ = J.M(J.Get(G_38, N.motes, ref S[354]), N.add, ref S[355], M_world.P_147((Val)("clock"), J.N(lx_183), J.N(lz_184), 1.2d));
} } }
{ Arr t38 = J.It(J.Get(self, N.cogs, ref S[356])); for (int it38 = 0; it38 < t38.n; it38++) { Val c_185 = t38.a[it38];
{ _ = J.M(J.Get(G_38, N.motes, ref S[357]), N.add, ref S[358], (Val)new Three.Vector3(J.X(J.Get(c_185, N.p, ref S[359]), ref S[360]), J.Add(J.Get(c_185, N.y1, ref S[361]), (Val)(1.4d)), J.Z(J.Get(c_185, N.p, ref S[362]), ref S[363])));
} } }
_ = J.M(J.Get(G_38, N.motes, ref S[364]), N.add, ref S[365], (Val)new Three.Vector3(J.X(J.Get(J.Get(self, N.lift, ref S[366]), N.p, ref S[367]), ref S[368]), (J.N(J.Get(J.Get(self, N.lift, ref S[369]), N.high, ref S[370])) - 4d), J.Z(J.Get(J.Get(self, N.lift, ref S[371]), N.p, ref S[372]), ref S[373])));
return default(Val);
}
public static Val Clock_25_restore(Val self) { Val C_186 = default(Val);
C_186 = J.Get(J.Get(J.Get(self, N.G, ref S[374]), N.state, ref S[375]), N.clock, ref S[376]);
_ = J.M(J.Get(self, N.clocks, ref S[377]), N.forEach, ref S[378], J.F2((_18, c_187, i_188) => { if (J.T(J.GetK(J.Get(C_186, N.clocks, ref S[379]), i_188))) { _ = J.M(self, N.setClock, ref S[380], c_187, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[381]), N.setProgress, ref S[382], Lib.Min((J.T((J.NN(out Val t39, J.Get(J.Get(self, N.G, ref S[383]), N.toll, ref S[384])) ? J.Get(t39, N.due, ref S[385]) : default(Val))) ? 2d : 3d), J.Len(J.M(J.Get(C_186, N.clocks, ref S[386]), N.filter, ref S[387], Lib.g_Boolean))));
return default(Val);
}
public static Val Clock_25_interact(Val self, Val pl_189) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[388]), N.level, ref S[389]), (Val)("clock"))) { return Val.Null;
}
{ Arr t40 = J.It(J.Get(self, N.clocks, ref S[390])); for (int it40 = 0; it40 < t40.n; it40++) { Val c_190 = t40.a[it40];
{ if ((!J.T(J.Get(c_190, N.set, ref S[391])) && (J.N(J.M(J.Get(c_190, N.pos, ref S[394]), N.distanceTo, ref S[395], pl_189)) < 3.4d))) { return J.O(L16, "<span class=\"btn x\">X</span> Wind the clock", J.F0((_20) => J.M(self, N.setClock, ref S[396], c_190, false)));
}
} } }
return Val.Null;
}
public static Val Clock_25_setClock(Val self, Val c_191, Val quiet_192) { Val G_193 = J.Get(self, N.G, ref S[397]);
_ = J.Set(c_191, N.set, ref S[398], true);
_ = J.Set(c_191, N.spinT, ref S[399], (J.T(quiet_192) ? 0d : 2d));
_ = J.Set(J.Get(J.Get(c_191, N.glow, ref S[402]), N.material, ref S[403]), N.opacity, ref S[404], 0.7d);
_ = J.SetK(J.Get(J.Get(J.Get(G_193, N.state, ref S[409]), N.clock, ref S[410]), N.clocks, ref S[411]), J.Get(c_191, N.i, ref S[408]), 1d);
double n_194 = J.Len(J.M(J.Get(J.Get(J.Get(G_193, N.state, ref S[412]), N.clock, ref S[413]), N.clocks, ref S[414]), N.filter, ref S[415], Lib.g_Boolean));
Val ours_195 = (J.T(out Val t43, (Val)(!J.T(quiet_192))) ? (J.NN(out Val t44, J.Get(J.Get(self, N.G, ref S[416]), N.toll, ref S[417])) ? J.Get(t44, N.story, ref S[418]) : default(Val)) : t43);
_ = J.M(J.Get(self, N.heart, ref S[419]), N.setProgress, ref S[420], (J.T(ours_195) ? Lib.Min(2d, n_194) : n_194));
if (J.T(quiet_192)) { _ = J.Set(J.Get(J.Get(c_191, N.hr, ref S[423]), N.rotation, ref S[424]), N.z, ref S[425], 0d);
_ = J.Set(J.Get(J.Get(c_191, N.mn, ref S[428]), N.rotation, ref S[429]), N.z, ref S[430], 0d);
return default(Val);
}
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = M_input.rumble_8(0.6d, 0.5d, 300d);
_ = M_fx.burst_22(J.M(J.M(J.Get(c_191, N.pos, ref S[431]), N.clone, ref S[432]), N.setY, ref S[433], (J.Yn(J.Get(c_191, N.pos, ref S[434]), ref S[435]) + 2.6d)), J.O(L17, 60d, 16767120d, 7d, 1.2d, 0.5d));
if ((J.T(ours_195) && J.T(J.M(J.Get(G_193, N.toll, ref S[436]), N.wound, ref S[437], n_194)))) { _ = J.M(G_193, N.save, ref S[438]);
return default(Val);
}
if ((n_194 < 3d)) { _ = J.M(J.Get(G_193, N.ui, ref S[439]), N.banner, ref S[440], "a clock strikes", string.Concat(J.S(n_194), " of 3"), "The roots remember the hour");
_ = J.M(J.Get(G_193, N.ui, ref S[441]), N.objective, ref S[442], string.Concat("Wind the three clocks of Clockroot &nbsp; ", J.S(n_194), " / 3"), 9d);
} else { _ = J.M(J.Get(G_193, N.ui, ref S[443]), N.banner, ref S[444], "all three strike", "The Root Heart stirs", "Go to the heart in the middle of the isle");
_ = J.M(J.Get(G_193, N.ui, ref S[445]), N.objective, ref S[446], "Wake the Root Heart", 14d);
}
_ = J.M(G_193, N.save, ref S[447]);
return default(Val);
}
public static Val Clock_25_gust(Val self, Val pl_196, Val f_197) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[448]), N.level, ref S[449]), (Val)("clock"))) { return default(Val);
}
{ Arr t47 = J.It(J.Get(self, N.gears, ref S[450])); for (int it47 = 0; it47 < t47.n; it47++) { Val g_198 = t47.a[it47];
{ double dx_199 = (J.Xn(J.Get(g_198, N.pos, ref S[451]), ref S[452]) - J.Xn(J.Get(pl_196, N.pos, ref S[453]), ref S[454]));
double dz_200 = (J.Zn(J.Get(g_198, N.pos, ref S[455]), ref S[456]) - J.Zn(J.Get(pl_196, N.pos, ref S[457]), ref S[458]));
double d_201 = Lib.Hypot(dx_199, dz_200);
double far_202 = (J.T(J.Get(g_198, N.flat, ref S[459])) ? 17d : 12d);
if ((((d_201 < far_202) && (Math.Abs((J.Yn(J.Get(g_198, N.pos, ref S[464]), ref S[465]) - J.Yn(J.Get(pl_196, N.pos, ref S[466]), ref S[467]))) < 8d)) && ((d_201 < 2.5d) || ((((dx_199 * J.Xn(f_197, ref S[470])) + (dz_200 * J.Zn(f_197, ref S[471]))) / d_201) > 0.45d)))) { Val was_203 = J.Get(g_198, N.spin, ref S[472]);
_ = J.Set(g_198, N.spin, ref S[473], 1d);
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
if ((J.N(was_203) < 0.2d)) { _ = M_fx.burst_22(J.Get(g_198, N.pos, ref S[474]), J.O(L17, 20d, 16767120d, 4d, 0.6d, 0.4d));
}
_ = J.M(J.Get(self, N.G, ref S[475]), N.hintOnce, ref S[476], "gear", J.GetK(J.A("The lift rises a moment after its gear starts turning, and sinks when it stops. Gust it and step aboard.", "The cog steps rise while their gear turns, and sink when it stops. Be quick.", "The arm swings while the gear on its post turns. Ride it out to the islet."), J.Get(g_198, N.i, ref S[477])), 9d);
}
} } }
return default(Val);
}
public static Val Clock_25_targets(Val self, Val consider_204, Val wantFire_205, Val wantWater_206) { Val G_207 = J.Get(self, N.G, ref S[478]);
if (((!J.Eq(J.Get(G_207, N.level, ref S[479]), (Val)("clock")) || J.T(wantFire_205)) || J.T(wantWater_206))) { return default(Val);
}
Val pl_208 = J.Get(J.Get(G_207, N.player, ref S[480]), N.pos, ref S[481]);
{ Arr t48 = J.It(J.Get(self, N.gears, ref S[482])); for (int it48 = 0; it48 < t48.n; it48++) { Val g_209 = t48.a[it48];
{ if (((J.N(J.Get(g_209, N.spin, ref S[484])) < 0.5d) && (Lib.Hypot((J.Xn(J.Get(g_209, N.pos, ref S[492]), ref S[493]) - J.Xn(pl_208, ref S[494])), (J.Zn(J.Get(g_209, N.pos, ref S[495]), ref S[496]) - J.Zn(pl_208, ref S[497]))) < (J.T(J.Get(g_209, N.flat, ref S[498])) ? 17d : 12d)))) { _ = J.C(consider_204, J.Get(g_209, N.pos, ref S[499]), 0.3d);
}
} } }
return default(Val);
}
public static Val Clock_25_waterAt(Val self) { return (Val)(false);
}
public static Val Clock_25_fireAt(Val self) { return (Val)(false);
}
public static Val Clock_25_solidHit(Val self) { return (Val)(false);
}
public static Val Clock_25_update(Val self, Val dt_210) { bool awake_212 = default(bool);
Val G_211 = J.Get(self, N.G, ref S[500]);
awake_212 = !!J.T(J.Get(J.Get(G_211, N.state, ref S[501]), N.heart11, ref S[502]));
_ = J.M(J.Get(self, N.heart, ref S[503]), N.update, ref S[504], dt_210, G_211);
_ = J.M(J.Get(J.Get(self, N.rings, ref S[505]), N.children, ref S[506]), N.forEach, ref S[507], J.F2((_28, r_213, k_214) => { _ = J.Set(J.Tmp(out Val t49, J.Get(r_213, N.rotation, ref S[508])), N.z, ref S[510], (J.Zn(t49, ref S[509]) + ((J.N(dt_210) * (0.02d + (J.N(k_214) * 0.012d))) * (J.T((J.N(k_214) % 2d)) ? (-1d) : 1d))));
return default(Val);
}));
{ Arr t50 = J.It(J.Get(self, N.clocks, ref S[511])); for (int it50 = 0; it50 < t50.n; it50++) { Val c_215 = t50.a[it50];
{ if ((J.Gn(c_215, N.spinT, ref S[513]) > 0d)) { _ = J.Set(c_215, N.spinT, ref S[515], (J.Gn(c_215, N.spinT, ref S[514]) - J.N(dt_210)));
_ = J.Set(J.Tmp(out Val t51, J.Get(J.Get(c_215, N.mn, ref S[516]), N.rotation, ref S[517])), N.z, ref S[519], (J.Zn(t51, ref S[518]) - (J.N(dt_210) * 14d)));
_ = J.Set(J.Tmp(out Val t52, J.Get(J.Get(c_215, N.hr, ref S[520]), N.rotation, ref S[521])), N.z, ref S[523], (J.Zn(t52, ref S[522]) - (J.N(dt_210) * 1.2d)));
if ((J.Gn(c_215, N.spinT, ref S[525]) <= 0d)) { _ = J.Set(J.Get(J.Get(c_215, N.mn, ref S[528]), N.rotation, ref S[529]), N.z, ref S[530], 0d);
_ = J.Set(J.Get(J.Get(c_215, N.hr, ref S[533]), N.rotation, ref S[534]), N.z, ref S[535], 0d);
}
} else if (J.T(J.Get(c_215, N.set, ref S[536]))) { _ = J.Set(J.Get(J.Get(c_215, N.mn, ref S[540]), N.rotation, ref S[541]), N.z, ref S[542], ((-Math.Floor(J.N(J.Get(G_211, N.time, ref S[539])))) * 0.105d));
}

} } }
if (!J.Eq(J.Get(G_211, N.level, ref S[543]), (Val)("clock"))) { return default(Val);
}
_ = J.M(J.Get(self, N.gears, ref S[544]), N.forEach, ref S[545], J.F2((_29, g_216, i_217) => { _ = J.Set(g_216, N.spin, ref S[547], Lib.Max(0d, (J.N(J.Get(g_216, N.spin, ref S[546])) - ((J.N(dt_210) / J.N(J.GetK(SPIN_22, i_217))) * (awake_212 ? 0d : 1d)))));
if (awake_212) { _ = J.Set(g_216, N.spin, ref S[549], Lib.Max(J.N(J.Get(g_216, N.spin, ref S[548])), 0.6d));
}
double sp_218 = ((J.N(J.Get(g_216, N.spin, ref S[551])) > 0d) ? 1d : 0d);
_ = J.Set(g_216, N.angle, ref S[553], (J.Gn(g_216, N.angle, ref S[552]) + ((J.N(dt_210) * 2.2d) * sp_218)));
if (J.T(J.Get(g_216, N.flat, ref S[554]))) { _ = J.Set(J.Get(J.Get(g_216, N.wheel, ref S[558]), N.rotation, ref S[559]), N.z, ref S[560], J.Get(g_216, N.angle, ref S[557]));
} else { _ = J.Set(J.Get(J.Get(g_216, N.wheel, ref S[564]), N.rotation, ref S[565]), N.z, ref S[566], J.Get(g_216, N.angle, ref S[563]));
}
_ = J.Set(J.Get(J.Get(g_216, N.glow, ref S[569]), N.material, ref S[570]), N.opacity, ref S[571], (sp_218 * 0.5d));
return default(Val);
}));
{ Val L_219 = J.Get(self, N.lift, ref S[572]);
Val p_220 = J.Get(L_219, N.p, ref S[573]);
bool on_221 = ((J.N(J.Get(J.At(J.Get(self, N.gears, ref S[576]), 0d), N.spin, ref S[577])) > 0d) && (J.N(J.Get(J.At(J.Get(self, N.gears, ref S[580]), 0d), N.spin, ref S[581])) < (1d - (1.2d / J.N(J.At(SPIN_22, 0d))))));
Val want_222 = (on_221 ? J.Get(L_219, N.high, ref S[582]) : J.Get(L_219, N.low, ref S[583]));
Val before_223 = J.Get(p_220, N.top, ref S[584]);
_ = J.Set(p_220, N.top, ref S[588], J.Add(J.Get(p_220, N.top, ref S[585]), (Val)((Lib.Sign((J.N(want_222) - J.N(J.Get(p_220, N.top, ref S[586])))) * Lib.Min(Math.Abs((J.N(want_222) - J.N(J.Get(p_220, N.top, ref S[587])))), ((on_221 ? LIFT_SPEED_20 : (LIFT_SPEED_20 * 1.4d)) * J.N(dt_210)))))));
_ = J.Set(p_220, N.bottom, ref S[590], (J.N(J.Get(p_220, N.top, ref S[589])) - 0.6d));
_ = J.Set(p_220, N.vy, ref S[592], (J.T(out double t59, ((J.N(J.Get(p_220, N.top, ref S[591])) - J.N(before_223)) / Lib.Max(J.N(dt_210), 0.0001d))) ? t59 : 0.000001d));
_ = J.Set(J.Get(J.Get(L_219, N.mesh, ref S[596]), N.position, ref S[597]), N.y, ref S[598], (J.N(J.Get(p_220, N.top, ref S[595])) - 0.2d));
_ = J.Set(J.Tmp(out Val t61, J.Get(J.Get(L_219, N.mesh, ref S[599]), N.rotation, ref S[600])), N.y, ref S[603], (J.Yn(t61, ref S[601]) + ((J.N(J.Get(p_220, N.top, ref S[602])) - J.N(before_223)) * 0.8d)));
}
{ bool on_224 = (J.N(J.Get(J.At(J.Get(self, N.gears, ref S[606]), 1d), N.spin, ref S[607])) > 0d);
{ Arr t62 = J.It(J.Get(self, N.cogs, ref S[608])); for (int it62 = 0; it62 < t62.n; it62++) { Val c_225 = t62.a[it62];
{ Val before_226 = J.Get(J.Get(c_225, N.p, ref S[609]), N.top, ref S[610]);
_ = J.Set(c_225, N.k, ref S[613], J.Add(J.Get(c_225, N.k, ref S[611]), (Val)((((on_224 ? 1d : 0d) - J.N(J.Get(c_225, N.k, ref S[612]))) * Lib.Min(1d, (J.N(dt_210) * (on_224 ? 2.5d : 1.6d)))))));
_ = J.Set(J.Get(c_225, N.p, ref S[619]), N.top, ref S[620], (J.Gn(c_225, N.y0, ref S[615]) + ((J.N(J.Get(c_225, N.y1, ref S[616])) - J.Gn(c_225, N.y0, ref S[617])) * J.N(J.Get(c_225, N.k, ref S[618])))));
_ = J.Set(J.Get(c_225, N.p, ref S[624]), N.bottom, ref S[625], (J.N(J.Get(J.Get(c_225, N.p, ref S[622]), N.top, ref S[623])) - 0.6d));
_ = J.Set(J.Get(c_225, N.p, ref S[629]), N.vy, ref S[630], (J.T(out double t66, ((J.N(J.Get(J.Get(c_225, N.p, ref S[627]), N.top, ref S[628])) - J.N(before_226)) / Lib.Max(J.N(dt_210), 0.0001d))) ? t66 : 0.000001d));
_ = J.Set(J.Get(J.Get(c_225, N.mesh, ref S[635]), N.position, ref S[636]), N.y, ref S[637], (J.N(J.Get(J.Get(c_225, N.p, ref S[633]), N.top, ref S[634])) - 0.22d));
_ = J.Set(J.Tmp(out Val t68, J.Get(J.Get(c_225, N.wheel, ref S[638]), N.rotation, ref S[639])), N.z, ref S[643], (J.Zn(t68, ref S[640]) + ((J.N(J.Get(J.Get(c_225, N.p, ref S[641]), N.top, ref S[642])) - J.N(before_226)) * 0.9d)));
} } }
}
{ Val a_227 = J.Get(self, N.arm, ref S[644]);
bool on_228 = (J.N(J.Get(J.At(J.Get(self, N.gears, ref S[647]), 2d), N.spin, ref S[648])) > 0d);
double ox_229 = J.Xn(J.Get(a_227, N.p, ref S[649]), ref S[650]);
double oz_230 = J.Zn(J.Get(a_227, N.p, ref S[651]), ref S[652]);
if (on_228) { _ = J.Set(a_227, N.ang, ref S[654], (J.Gn(a_227, N.ang, ref S[653]) + (J.N(dt_210) * 0.42d)));
}
_ = J.Set(J.Get(J.Get(a_227, N.rot, ref S[658]), N.rotation, ref S[659]), N.y, ref S[660], (J.Gn(a_227, N.ang, ref S[657]) - (Math.PI / 2d)));
_ = J.Set(J.Get(a_227, N.p, ref S[668]), N.x, ref S[669], (J.Xn(J.Get(a_227, N.pv, ref S[662]), ref S[663]) + (Lib.Sin(J.Yn(J.Get(J.Get(a_227, N.rot, ref S[664]), N.rotation, ref S[665]), ref S[666])) * J.N(J.Get(a_227, N.A, ref S[667])))));
_ = J.Set(J.Get(a_227, N.p, ref S[677]), N.z, ref S[678], (J.Zn(J.Get(a_227, N.pv, ref S[671]), ref S[672]) + (Lib.Cos(J.Yn(J.Get(J.Get(a_227, N.rot, ref S[673]), N.rotation, ref S[674]), ref S[675])) * J.N(J.Get(a_227, N.A, ref S[676])))));
_ = J.Set(J.Get(a_227, N.p, ref S[682]), N.vx, ref S[683], ((J.Xn(J.Get(a_227, N.p, ref S[680]), ref S[681]) - ox_229) / Lib.Max(J.N(dt_210), 0.0001d)));
_ = J.Set(J.Get(a_227, N.p, ref S[687]), N.vz, ref S[688], ((J.Zn(J.Get(a_227, N.p, ref S[685]), ref S[686]) - oz_230) / Lib.Max(J.N(dt_210), 0.0001d)));
}
return default(Val);
}
public static Val rngf_23(double seed_26) { return Lib.Quick_dice(seed_26);
}
public static Val gearMesh_24(double r_27, double teeth_28, double thick_29, Val mat_30) { Val g_31 = (Val)new Three.Group();
Val rim_32 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_27, r_27, thick_29, 24d), mat_30);
_ = J.Set(J.Get(rim_32, N.rotation, ref S[690]), N.x, ref S[691], (Math.PI / 2d));
_ = J.M(g_31, N.add, ref S[692], rim_32);
{ double k_34 = 0d;
for (; (k_34 < teeth_28); k_34++) { { double a_35 = (((k_34 / teeth_28) * Math.PI) * 2d);
Val t_36 = (Val)new Three.Mesh((Val)new Three.BoxGeometry((r_27 * 0.28d), (r_27 * 0.3d), thick_29), mat_30);
_ = J.M(J.Get(t_36, N.position, ref S[693]), N.set, ref S[694], (Lib.Cos(a_35) * (r_27 + (r_27 * 0.12d))), (Lib.Sin(a_35) * (r_27 + (r_27 * 0.12d))), 0d);
_ = J.Set(J.Get(t_36, N.rotation, ref S[696]), N.z, ref S[697], a_35);
_ = J.M(g_31, N.add, ref S[698], t_36);
} } }
Val hub_33 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((r_27 * 0.25d), (r_27 * 0.25d), (thick_29 * 1.6d), 10d), mat_30);
_ = J.Set(J.Get(hub_33, N.rotation, ref S[700]), N.x, ref S[701], (Math.PI / 2d));
_ = J.M(g_31, N.add, ref S[702], hub_33);
{ Arr t77 = J.It(J.Get(g_31, N.children, ref S[703])); for (int it77 = 0; it77 < t77.n; it77++) { Val m_37 = t77.a[it77];
{ _ = J.Set(m_37, N.castShadow, ref S[704], true);
} } }
return g_31;
}
}
}

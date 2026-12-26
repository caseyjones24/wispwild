// Written by unity/tools/translate from src/clock.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_clock {
static readonly Site[] S = new Site[696];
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
static Arr kept43;
static Arr kept44;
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
public static Val Clock_25_ctor(Val self, Val G_40) { Val s_41 = default(Val);
Val I_44 = default(Val);
Val brass_46 = default(Val);
Val stone_47 = default(Val);
Val bark_48 = default(Val);
Val moss_49 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_40);
s_41 = J.Get(G_40, N.scene, ref S[1]);
Val Q_42 = J.Get(G_40, N.quests, ref S[2]);
Val st_43 = J.Get(G_40, N.state, ref S[3]);
_ = J.Set(st_43, N.clock, ref S[5], (J.T(out Val t1, J.Get(st_43, N.clock, ref S[4])) ? t1 : (Val)J.O0()));
_ = J.Set(J.Get(st_43, N.clock, ref S[9]), N.clocks, ref S[10], (J.T(out Val t3, J.Get(J.Get(st_43, N.clock, ref S[7]), N.clocks, ref S[8])) ? t3 : J.A(0d, 0d, 0d)));
I_44 = J.Set(self, N.isl, ref S[13], J.M(M_world.ISLANDS_116, N.find, ref S[11], J.F1((_2, i_53) => (Val)(J.Eq(J.Get(i_53, N.id, ref S[12]), (Val)("clock"))))));
Val S_45 = J.Get(I_44, N.S, ref S[14]);
brass_46 = J.Set(self, N.brass, ref S[15], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 13146696d, 2759174d, true))));
stone_47 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 9077364d, true)));
bark_48 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 6965808d, true)));
moss_49 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 6261300d, true)));
Val lv_50(Val o_54) { _ = J.Set(J.Get(o_54, N.userData, ref S[17]), N.level, ref S[18], "clock");
_ = J.M(s_41, N.add, ref S[19], o_54);
return o_54;
}
Val gear_51(Val pos_55, double r_56, double axisYaw_57, double i_58, Val flat_59) { Val g_60 = (Val)new Three.Group();
_ = J.M(J.Get(g_60, N.position, ref S[20]), N.copy, ref S[21], pos_55);
_ = lv_50(g_60);
if (!J.T(flat_59)) { Val post_63 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.3d, 0.4d, (r_56 + 1.2d), 6d), stone_47);
_ = J.Set(J.Get(post_63, N.position, ref S[23]), N.y, ref S[24], ((r_56 + 1.2d) / 2d));
_ = J.Set(post_63, N.castShadow, ref S[25], true);
_ = J.M(g_60, N.add, ref S[26], post_63);
}
Val w_61 = gearMesh_24(r_56, 12d, 0.5d, brass_46);
if (J.T(flat_59)) { _ = J.Set(J.Get(w_61, N.rotation, ref S[28]), N.x, ref S[29], (Math.PI / 2d));
_ = J.Set(J.Get(w_61, N.position, ref S[31]), N.y, ref S[32], 0.3d);
} else { _ = J.Set(J.Get(w_61, N.position, ref S[34]), N.y, ref S[35], (r_56 + 1.2d));
_ = J.Set(J.Get(w_61, N.rotation, ref S[37]), N.y, ref S[38], axisYaw_57);
}
_ = J.M(g_60, N.add, ref S[39], w_61);
Val glow_62 = M_fx.glowSprite_24((Val)(16762992d), 3d, 0d);
_ = J.Set(J.Get(glow_62, N.position, ref S[41]), N.y, ref S[42], (J.T(flat_59) ? 0.6d : (r_56 + 1.2d)));
_ = J.M(g_60, N.add, ref S[43], glow_62);
if (!J.T(flat_59)) { _ = J.M(M_world.colliders_141, N.push, ref S[44], J.O(L2, J.X(pos_55, ref S[45]), J.Z(pos_55, ref S[46]), 0.6d, ((J.Yn(pos_55, ref S[47]) + (r_56 * 2d)) + 1.2d)));
}
return J.O(L3, i_58, J.M(J.M(pos_55, N.clone, ref S[48]), N.setY, ref S[49], (J.Yn(pos_55, ref S[50]) + (J.T(flat_59) ? 0.5d : (r_56 + 1.2d)))), w_61, flat_59, glow_62, 0d, 0d);
}
_ = J.Set(self, N.towers, ref S[95], J.M(M_world.CTOWERS_71, N.map, ref S[51], J.F2((_5, t_64, i_65) => { Val c_66 = M_world.P_134((Val)("clock"), J.Xn(t_64, ref S[52]), J.Zn(t_64, ref S[53]), 0d);
double base_67 = J.Yn(c_66, ref S[54]);
double top_68 = (base_67 + TOWER_H_18);
Val g_69 = (Val)new Three.Group();
_ = J.M(J.Get(g_69, N.position, ref S[55]), N.set, ref S[56], J.X(c_66, ref S[57]), base_67, J.Z(c_66, ref S[58]));
_ = lv_50(g_69);
Val col_70 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((TOWER_R_17 * 0.95d), (TOWER_R_17 * 1.08d), (TOWER_H_18 + 2d), 10d, 3d), stone_47);
_ = J.Set(J.Get(col_70, N.position, ref S[60]), N.y, ref S[61], ((TOWER_H_18 / 2d) - 1d));
_ = J.Set(J.Get(col_70, N.userData, ref S[63]), N.look, ref S[64], "brick");
_ = J.Set(col_70, N.castShadow, ref S[66], J.Set(col_70, N.receiveShadow, ref S[65], true));
_ = J.M(g_69, N.add, ref S[67], col_70);
{ Arr t13 = J.It(J.A(2.5d, 7d, (TOWER_H_18 - 0.3d))); for (int it13 = 0; it13 < t13.n; it13++) { Val y_72 = t13.a[it13];
{ Val band_73 = (Val)new Three.Mesh((Val)new Three.TorusGeometry((TOWER_R_17 * 1.02d), 0.18d, 5d, 20d), brass_46);
_ = J.Set(J.Get(band_73, N.rotation, ref S[69]), N.x, ref S[70], (Math.PI / 2d));
_ = J.Set(J.Get(band_73, N.position, ref S[72]), N.y, ref S[73], y_72);
_ = J.M(g_69, N.add, ref S[74], band_73);
} } }
Val cap_71 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((TOWER_R_17 * 1.04d), TOWER_R_17, 0.5d, 10d), moss_49);
_ = J.Set(J.Get(cap_71, N.position, ref S[76]), N.y, ref S[77], (TOWER_H_18 - 0.2d));
_ = J.Set(cap_71, N.receiveShadow, ref S[78], true);
_ = J.M(g_69, N.add, ref S[79], cap_71);
{ double k_74 = 0d;
for (; (k_74 < 3d); k_74++) { { Val root_75 = (Val)new Three.Mesh((Val)new Three.TorusGeometry((TOWER_R_17 * 0.9d), 0.5d, 5d, 12d, (Math.PI * 0.7d)), bark_48);
_ = J.Set(J.Get(root_75, N.position, ref S[81]), N.y, ref S[82], (0.6d + (k_74 * 0.3d)));
_ = J.M(J.Get(root_75, N.rotation, ref S[83]), N.set, ref S[84], ((Math.PI / 2d) + 0.3d), (k_74 * 2.1d), 0d);
_ = J.M(g_69, N.add, ref S[85], root_75);
} } }
_ = J.M(J.Get(G_40, N.platforms, ref S[86]), N.push, ref S[87], J.O(L4, J.X(c_66, ref S[88]), J.Z(c_66, ref S[89]), TOWER_R_17, top_68, (base_67 - 2d), true));
_ = J.M(M_world.colliders_141, N.push, ref S[90], J.O(L5, J.X(c_66, ref S[91]), J.Z(c_66, ref S[92]), TOWER_R_17, top_68, true));
return J.O(L6, J.X(c_66, ref S[93]), J.Z(c_66, ref S[94]), base_67, top_68);
})));
{ Val t_76 = J.At(J.Get(self, N.towers, ref S[96]), 0d);
double h_77 = 3.6d;
Val b_78 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1d, 1.2d, h_77, 8d), stone_47);
_ = J.M(J.Get(b_78, N.position, ref S[97]), N.set, ref S[98], J.X(t_76, ref S[99]), J.Add(J.Get(t_76, N.top, ref S[100]), (Val)((h_77 / 2d))), J.Z(t_76, ref S[101]));
_ = J.Set(b_78, N.castShadow, ref S[102], true);
_ = lv_50(b_78);
Val bell_79 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.8d, 12d, 8d, 0d, (Math.PI * 2d), 0d, (Math.PI / 1.6d)), brass_46);
_ = J.M(J.Get(bell_79, N.position, ref S[103]), N.set, ref S[104], J.X(t_76, ref S[105]), J.Add(J.Add(J.Get(t_76, N.top, ref S[106]), (Val)(h_77)), (Val)(1.6d)), J.Z(t_76, ref S[107]));
_ = J.Set(J.Get(bell_79, N.rotation, ref S[109]), N.x, ref S[110], Math.PI);
_ = lv_50(bell_79);
_ = J.M(J.Get(G_40, N.platforms, ref S[111]), N.push, ref S[112], J.O(L4, J.X(t_76, ref S[113]), J.Z(t_76, ref S[114]), 1.2d, J.Add(J.Get(t_76, N.top, ref S[115]), (Val)(h_77)), (J.N(J.Get(t_76, N.top, ref S[116])) - 0.5d), true));
_ = J.SetK(J.Get(Q_42, N.blossoms, ref S[121]), "clock-bell", J.New((Val)M_quests.Blossom_17, "clock-bell", "clock", (Val)new Three.Vector3((J.Xn(t_76, ref S[118]) + 0.6d), J.Add(J.Add(J.Get(t_76, N.top, ref S[119]), (Val)(h_77)), (Val)(1.3d)), J.Z(t_76, ref S[120])), s_41));
_ = J.M(J.Get(Q_42, N.summits, ref S[122]), N.push, ref S[123], J.New((Val)M_quests.Summit_26, "clock-bell", (Val)new Three.Vector3(J.X(t_76, ref S[124]), J.Add(J.Get(t_76, N.top, ref S[125]), (Val)(h_77)), J.Z(t_76, ref S[126])), 1.6d));
_ = J.Set(Q_42, N.all, ref S[128], Lib.Object_values(J.Get(Q_42, N.blossoms, ref S[127])));
}
{ Val t_80 = J.At(J.Get(self, N.towers, ref S[129]), 0d);
double dx_81 = (J.Gn(I_44, N.cx, ref S[130]) - J.Xn(t_80, ref S[131]));
double dz_82 = (J.Gn(I_44, N.cz, ref S[132]) - J.Zn(t_80, ref S[133]));
double d_83 = Lib.Hypot(dx_81, dz_82);
double ux_84 = (dx_81 / d_83);
double uz_85 = (dz_82 / d_83);
double lx_86 = (J.Xn(t_80, ref S[134]) + (ux_84 * (TOWER_R_17 + 1.7d)));
double lz_87 = (J.Zn(t_80, ref S[135]) + (uz_85 * (TOWER_R_17 + 1.7d)));
double ly_88 = (M_world.groundAt_132(lx_86, lz_87, J.N(J.Add(J.Get(t_80, N.@base, ref S[136]), (Val)(3d)))) + 0.25d);
Val mesh_89 = gearMesh_24(1.6d, 10d, 0.4d, brass_46);
_ = J.Set(J.Get(mesh_89, N.rotation, ref S[138]), N.x, ref S[139], (Math.PI / 2d));
Val holder_90 = lv_50((Val)new Three.Group());
_ = J.M(holder_90, N.add, ref S[140], mesh_89);
_ = J.M(J.Get(holder_90, N.position, ref S[141]), N.set, ref S[142], lx_86, ly_88, lz_87);
{ Arr t21 = (kept43 ??= J.It(J.A((-1d), 1d))); for (int it21 = 0; it21 < t21.n; it21++) { Val sx_93 = t21.a[it21];
{ Val rail_94 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.25d, (TOWER_H_18 + 1d), 0.25d), bark_48);
_ = J.M(J.Get(rail_94, N.position, ref S[143]), N.set, ref S[144], (lx_86 + ((uz_85 * 1.9d) * J.N(sx_93))), J.Add(J.Get(t_80, N.@base, ref S[145]), (Val)((TOWER_H_18 / 2d))), (lz_87 - ((ux_84 * 1.9d) * J.N(sx_93))));
_ = J.Set(rail_94, N.castShadow, ref S[146], true);
_ = lv_50(rail_94);
} } }
_ = J.Set(self, N.lift, ref S[148], J.O(L7, J.O(L8, lx_86, lz_87, 1.6d, ly_88, (ly_88 - 0.6d), true, 0d), ly_88, J.Get(t_80, N.top, ref S[147]), holder_90));
_ = J.M(J.Get(G_40, N.platforms, ref S[149]), N.push, ref S[150], J.Get(J.Get(self, N.lift, ref S[151]), N.p, ref S[152]));
double gx_91 = ((lx_86 + (ux_84 * 4.6d)) + (uz_85 * 1.5d));
double gz_92 = ((lz_87 + (uz_85 * 4.6d)) - (ux_84 * 1.5d));
_ = J.Set(self, N.gears, ref S[154], J.A(gear_51((Val)new Three.Vector3(gx_91, M_world.groundAt_132(gx_91, gz_92, J.N(J.Add(J.Get(t_80, N.@base, ref S[153]), (Val)(4d)))), gz_92), 1.5d, Lib.Atan2(ux_84, uz_85), 0d, default(Val))));
}
{ Val t_95 = J.At(J.Get(self, N.towers, ref S[155]), 1d);
_ = J.Set(self, N.cogs, ref S[156], J.A());
{ double k_96 = 0d;
for (; (k_96 < COGS_19); k_96++) { { double a_97 = ((Math.PI * 0.75d) + (k_96 * 0.95d));
double x_98 = (J.Xn(t_95, ref S[157]) + (Lib.Cos(a_97) * (TOWER_R_17 + 1.5d)));
double z_99 = (J.Zn(t_95, ref S[158]) + (Lib.Sin(a_97) * (TOWER_R_17 + 1.5d)));
double y0_100 = (M_world.groundAt_132(x_98, z_99, J.N(J.Add(J.Get(t_95, N.@base, ref S[159]), (Val)(3d)))) - 0.6d);
double y1_101 = (J.N(J.Add(J.Get(t_95, N.@base, ref S[160]), (Val)((2d * (k_96 + 1d))))) - ((k_96 == (COGS_19 - 1d)) ? 0.3d : 0d));
Val m_102 = gearMesh_24(1.45d, 9d, 0.45d, brass_46);
_ = J.Set(J.Get(m_102, N.rotation, ref S[162]), N.x, ref S[163], (Math.PI / 2d));
Val h_103 = lv_50((Val)new Three.Group());
_ = J.M(h_103, N.add, ref S[164], m_102);
_ = J.M(J.Get(h_103, N.position, ref S[165]), N.set, ref S[166], x_98, y0_100, z_99);
Val p_104 = J.O(L8, x_98, z_99, 1.5d, y0_100, (y0_100 - 0.6d), true, 0d);
_ = J.M(J.Get(G_40, N.platforms, ref S[167]), N.push, ref S[168], p_104);
_ = J.M(J.Get(self, N.cogs, ref S[169]), N.push, ref S[170], J.O(L9, p_104, h_103, m_102, y0_100, y1_101, 0d));
} } }
_ = J.M(J.Get(self, N.gears, ref S[171]), N.push, ref S[172], gear_51(M_world.P_134((Val)("clock"), 14d, 6d, 0d), 1.5d, (Math.PI / 2d), 1d, default(Val)));
}
{ Val pv_105 = M_world.P_134((Val)("clock"), J.Xn(M_world.CPIVOT_72, ref S[173]), J.Zn(M_world.CPIVOT_72, ref S[174]), 0d);
Val A_106 = J.Get(M_world.CPIVOT_72, N.arm, ref S[175]);
Val g_107 = lv_50((Val)new Three.Group());
_ = J.M(J.Get(g_107, N.position, ref S[176]), N.copy, ref S[177], pv_105);
Val post_108 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.8d, 1.1d, 2.2d, 8d), stone_47);
_ = J.Set(J.Get(post_108, N.position, ref S[179]), N.y, ref S[180], 1.1d);
_ = J.Set(post_108, N.castShadow, ref S[181], true);
_ = J.M(g_107, N.add, ref S[182], post_108);
_ = J.M(M_world.colliders_141, N.push, ref S[183], J.O(L2, J.X(pv_105, ref S[184]), J.Z(pv_105, ref S[185]), 1.2d, (J.Yn(pv_105, ref S[186]) + 2.2d)));
double ay_109 = (M_world.groundAt_132(J.Xn(pv_105, ref S[187]), J.N(J.Add(J.Z(pv_105, ref S[188]), A_106)), (J.Yn(pv_105, ref S[189]) + 5d)) + 0.9d);
Val rot_110 = (Val)new Three.Group();
_ = J.Set(J.Get(rot_110, N.position, ref S[191]), N.y, ref S[192], 2.2d);
_ = J.M(g_107, N.add, ref S[193], rot_110);
Val beam_111 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(ARM_W_21, 0.35d, A_106), bark_48);
_ = J.M(J.Get(beam_111, N.position, ref S[194]), N.set, ref S[195], 0d, (((ay_109 - J.Yn(pv_105, ref S[196])) - 2.2d) + 0.4d), (J.N(A_106) / 2d));
_ = J.Set(beam_111, N.castShadow, ref S[197], true);
_ = J.M(rot_110, N.add, ref S[198], beam_111);
Val end_112 = gearMesh_24(1.8d, 12d, 0.45d, brass_46);
_ = J.Set(J.Get(end_112, N.rotation, ref S[200]), N.x, ref S[201], (Math.PI / 2d));
_ = J.M(J.Get(end_112, N.position, ref S[202]), N.set, ref S[203], 0d, ((ay_109 - J.Yn(pv_105, ref S[204])) - 2.2d), A_106);
_ = J.M(rot_110, N.add, ref S[205], end_112);
Val top_113 = gear_51((Val)new Three.Vector3(J.X(pv_105, ref S[206]), (J.Yn(pv_105, ref S[207]) + 2.3d), J.Z(pv_105, ref S[208])), 1.3d, 0d, 2d, (Val)(true));
_ = J.M(J.Get(self, N.gears, ref S[209]), N.push, ref S[210], top_113);
_ = J.Set(self, N.arm, ref S[213], J.O(L10, pv_105, A_106, rot_110, (Math.PI / 2d), ay_109, J.O(L11, J.X(pv_105, ref S[211]), J.Add(J.Z(pv_105, ref S[212]), A_106), 1.8d, (ay_109 + 0.22d), (ay_109 - 0.5d), true, 0d, 0d)));
_ = J.M(J.Get(G_40, N.platforms, ref S[214]), N.push, ref S[215], J.Get(J.Get(self, N.arm, ref S[216]), N.p, ref S[217]));
}
Val isle_52 = J.M(M_world.ISLANDS_116, N.find, ref S[218], J.F1((_6, i_114) => (Val)(J.Eq(J.Get(i_114, N.id, ref S[219]), (Val)("clockisle")))));
_ = J.Set(self, N.clocks, ref S[280], J.M(J.A(J.A(J.X(J.At(J.Get(self, N.towers, ref S[220]), 0d), ref S[221]), J.Get(J.At(J.Get(self, N.towers, ref S[222]), 0d), N.top, ref S[223]), J.Z(J.At(J.Get(self, N.towers, ref S[224]), 0d), ref S[225]), 1d), J.A(J.X(J.At(J.Get(self, N.towers, ref S[226]), 1d), ref S[227]), J.Get(J.At(J.Get(self, N.towers, ref S[228]), 1d), N.top, ref S[229]), J.Z(J.At(J.Get(self, N.towers, ref S[230]), 1d), ref S[231]), 1d), J.A(J.Get(isle_52, N.cx, ref S[232]), M_world.groundAt_132(J.Gn(isle_52, N.cx, ref S[233]), J.Gn(isle_52, N.cz, ref S[234]), (J.Gn(isle_52, N.cy, ref S[235]) + 5d)), J.Get(isle_52, N.cz, ref S[236]), 0d)), N.map, ref S[237], J.F2((_7, p7_0, i_119) => { Val x_115 = J.At(p7_0, 0d);
Val y_116 = J.At(p7_0, 1d);
Val z_117 = J.At(p7_0, 2d);
Val onTower_118 = J.At(p7_0, 3d);
Val g_124 = default(Val);
double off_120 = (J.T(onTower_118) ? 2.2d : 0d);
double ox_121 = (J.T(onTower_118) ? ((J.Gn(I_44, N.cx, ref S[238]) - J.N(x_115)) / Lib.Hypot((J.Gn(I_44, N.cx, ref S[239]) - J.N(x_115)), (J.Gn(I_44, N.cz, ref S[240]) - J.N(z_117)))) : 0d);
double oz_122 = (J.T(onTower_118) ? ((J.Gn(I_44, N.cz, ref S[241]) - J.N(z_117)) / Lib.Hypot((J.Gn(I_44, N.cx, ref S[242]) - J.N(x_115)), (J.Gn(I_44, N.cz, ref S[243]) - J.N(z_117)))) : 1d);
Val p_123 = (Val)new Three.Vector3(J.Add(x_115, (Val)((ox_121 * off_120))), y_116, J.Add(z_117, (Val)((oz_122 * off_120))));
g_124 = lv_50((Val)new Three.Group());
_ = J.M(J.Get(g_124, N.position, ref S[244]), N.copy, ref S[245], p_123);
_ = J.Set(J.Get(g_124, N.rotation, ref S[247]), N.y, ref S[248], Lib.Atan2(ox_121, oz_122));
Val ped_125 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.35d, 0.5d, 1.6d, 6d), stone_47);
_ = J.Set(J.Get(ped_125, N.position, ref S[250]), N.y, ref S[251], 0.8d);
_ = J.M(g_124, N.add, ref S[252], ped_125);
Val face_126 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.25d, 24d), (Val)new Three.MeshBasicMaterial(J.O(L12, 15260864d)));
_ = J.M(J.Get(face_126, N.position, ref S[253]), N.set, ref S[254], 0d, 2.6d, 0.12d);
_ = J.M(g_124, N.add, ref S[255], face_126);
Val back_127 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.4d, 1.4d, 0.22d, 24d), brass_46);
_ = J.Set(J.Get(back_127, N.rotation, ref S[257]), N.x, ref S[258], (Math.PI / 2d));
_ = J.Set(J.Get(back_127, N.position, ref S[260]), N.y, ref S[261], 2.6d);
_ = J.M(g_124, N.add, ref S[262], back_127);
Val hand_128(double len_132, double w_133) { Val h_134 = (Val)new Three.Group();
Val m_135 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(w_133, len_132, 0.05d), (Val)new Three.MeshBasicMaterial(J.O(L12, 2760728d)));
_ = J.Set(J.Get(m_135, N.position, ref S[264]), N.y, ref S[265], (len_132 / 2d));
_ = J.M(h_134, N.add, ref S[266], m_135);
_ = J.M(J.Get(h_134, N.position, ref S[267]), N.set, ref S[268], 0d, 2.6d, 0.2d);
_ = J.M(g_124, N.add, ref S[269], h_134);
return h_134;
}
Val hr_129 = hand_128(0.7d, 0.12d);
Val mn_130 = hand_128(1.05d, 0.08d);
_ = J.Set(J.Get(hr_129, N.rotation, ref S[271]), N.z, ref S[272], J.Add((Val)(2.1d), i_119));
_ = J.Set(J.Get(mn_130, N.rotation, ref S[274]), N.z, ref S[275], ((-1.2d) - (J.N(i_119) * 2d)));
Val glow_131 = M_fx.glowSprite_24((Val)(16767120d), 5d, 0d);
_ = J.Set(J.Get(glow_131, N.position, ref S[277]), N.y, ref S[278], 2.6d);
_ = J.M(g_124, N.add, ref S[279], glow_131);
return J.O(L13, i_119, p_123, hr_129, mn_130, glow_131, false, 0d, false, Val.Null, 0d);
})));
_ = J.MN(J.Get(G_40, N.allLamps, ref S[282]), N.push, ref S[283], J.A0().AddAll(J.Get(self, N.clocks, ref S[281])));
{ Arr t34 = J.It(J.Get(self, N.clocks, ref S[284])); for (int it34 = 0; it34 < t34.n; it34++) { Val c_136 = t34.a[it34];
{ _ = Lib.Object_defineProperty(c_136, "radius", J.O(L14, J.F0((_9) => (Val)((J.T(J.Get(c_136, N.set, ref S[285])) ? 15d : 0d)))));
} } }
{ Arr t35 = J.It(J.Get(self, N.clocks, ref S[286])); for (int it35 = 0; it35 < t35.n; it35++) { Val c_137 = t35.a[it35];
{ _ = Lib.Object_defineProperty(c_137, "lit", J.O(L14, J.F0((_10) => J.Get(c_137, N.set, ref S[287]))));
} } }
_ = J.Set(self, N.heart, ref S[288], J.New((Val)M_entities.Heart_88, M_world.P_134((Val)("clock"), 0d, 0d, 0d), s_41, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[289]), N.mat, ref S[290]), N.color, ref S[291]), N.setHex, ref S[292], 12098138d);
_ = J.Set(self, N.rings, ref S[293], lv_50((Val)new Three.Group()));
_ = J.M(J.Get(J.Get(self, N.rings, ref S[294]), N.position, ref S[295]), N.set, ref S[296], J.Get(I_44, N.cx, ref S[297]), (J.Gn(I_44, N.cy, ref S[298]) + 190d), (J.Gn(I_44, N.cz, ref S[299]) - 40d));
{ double k_138 = 0d;
for (; (k_138 < 3d); k_138++) { { Val r_139 = (Val)new Three.Mesh((Val)new Three.TorusGeometry((170d + (k_138 * 70d)), (1.6d + (k_138 * 0.6d)), 6d, 120d), (Val)new Three.MeshBasicMaterial(J.O(L15, (Val)new Three.Color(0.9d, 0.7d, 0.35d), true, 0.35d, false, false)));
_ = J.M(J.Get(r_139, N.rotation, ref S[300]), N.set, ref S[301], (1.2d + (k_138 * 0.25d)), (k_138 * 0.9d), (0.3d * k_138));
_ = J.M(J.Get(self, N.rings, ref S[302]), N.add, ref S[303], r_139);
} } }
{ Val segs_141 = default(Val);
Val keep_143 = default(Val);
Val RR_140 = rngf_23(81d);
segs_141 = J.M(J.Get(I_44, N.paths, ref S[304]), N.flatMap, ref S[305], J.F1((_11, p_156) => J.M(J.M(p_156, N.slice, ref S[306], 1d), N.map, ref S[307], J.F2((_12, b_157, k_158) => J.A(J.GetK(p_156, k_158), b_157)))));
Val segD_142(double x_159, double z_160) => Lib.Math_minN(J.A0().AddAll(J.M(segs_141, N.map, ref S[308], J.F1((_14, p14_0) => { Val a_161 = J.At(p14_0, 0d);
Val b_162 = J.At(p14_0, 1d);
double dx_163 = (J.N(J.At(b_162, 0d)) - J.N(J.At(a_161, 0d)));
double dz_164 = (J.N(J.At(b_162, 1d)) - J.N(J.At(a_161, 1d)));
double t_165 = Lib.Max(0d, Lib.Min(1d, ((((x_159 - J.N(J.At(a_161, 0d))) * dx_163) + ((z_160 - J.N(J.At(a_161, 1d))) * dz_164)) / ((dx_163 * dx_163) + (dz_164 * dz_164)))));
return (Val)(Lib.Hypot(((x_159 - J.N(J.At(a_161, 0d))) - (dx_163 * t_165)), ((z_160 - J.N(J.At(a_161, 1d))) - (dz_164 * t_165))));
}))));
keep_143 = J.A(J.A(J.X(J.At(M_world.CTOWERS_71, 0d), ref S[309]), J.Z(J.At(M_world.CTOWERS_71, 0d), ref S[310]), 11d), J.A(J.X(J.At(M_world.CTOWERS_71, 1d), ref S[311]), J.Z(J.At(M_world.CTOWERS_71, 1d), ref S[312]), 9d), J.A(J.X(M_world.CPIVOT_72, ref S[313]), J.Z(M_world.CPIVOT_72, ref S[314]), 11d), J.A((-14d), 4d, 4d), J.A(14d, 6d, 4d), J.A(0d, 0d, 8d), J.A(0d, 38d, 8d));
bool ok_144(double lx_166, double lz_167) => (((Lib.Hypot(lx_166, lz_167) < (J.N(J.Get(I_44, N.R, ref S[316])) * 0.9d)) && (J.N(segD_142(lx_166, lz_167)) > 3d)) && !J.T(J.M(keep_143, N.some, ref S[317], J.F1((_16, p16_0) => { Val x_168 = J.At(p16_0, 0d);
Val z_169 = J.At(p16_0, 1d);
Val r_170 = J.At(p16_0, 2d);
return (Val)((Lib.Hypot((lx_166 - J.N(x_168)), (lz_167 - J.N(z_169))) < J.N(r_170))); }))));
double N_145 = 40d;
Val arch_146 = (Val)new Three.InstancedMesh((Val)new Three.TorusGeometry(2.4d, 0.42d, 6d, 14d, Math.PI), bark_48, N_145);
Val stem_147 = (Val)new Three.InstancedMesh(J.M((Val)new Three.CylinderGeometry(0.18d, 0.24d, 1d, 6d), N.translate, ref S[318], 0d, 0.5d, 0d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L12, 15260864d))), 60d);
Val cap_148 = (Val)new Three.InstancedMesh((Val)new Three.SphereGeometry(0.6d, 10d, 6d, 0d, (Math.PI * 2d), 0d, (Math.PI / 2d)), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L12, 13653306d))), 60d);
Val cog_149 = (Val)new Three.InstancedMesh((Val)new Three.CylinderGeometry(1d, 1d, 0.25d, 12d), brass_46, 30d);
Val m4_150 = (Val)new Three.Matrix4();
Val q_151 = (Val)new Three.Quaternion();
Val sc_152 = (Val)new Three.Vector3();
double na_153 = 0d;
double nm_154 = 0d;
double nc_155 = 0d;
{ double tries_171 = 0d;
for (; ((tries_171 < 3000d) && (((na_153 < N_145) || (nm_154 < 60d)) || (nc_155 < 30d))); tries_171++) { { double lx_172 = (((J.N(J.C(RR_140)) * 2d) - 1d) * J.N(J.Get(I_44, N.R, ref S[319])));
double lz_173 = (((J.N(J.C(RR_140)) * 2d) - 1d) * J.N(J.Get(I_44, N.R, ref S[320])));
if (!ok_144(lx_172, lz_173)) { continue;
}
Val p_174 = M_world.P_134((Val)("clock"), lx_172, lz_173, 0d);
Val kind_175 = J.C(RR_140);
if (((J.N(kind_175) < 0.35d) && (na_153 < N_145))) { double k_176 = (0.8d + (J.N(J.C(RR_140)) * 1.1d));
_ = J.M(q_151, N.setFromEuler, ref S[321], (Val)new Three.Euler(0d, (J.N(J.C(RR_140)) * 6d), 0d));
_ = J.M(m4_150, N.compose, ref S[322], J.M(v3_16, N.set, ref S[323], J.X(p_174, ref S[324]), (J.Yn(p_174, ref S[325]) - 0.4d), J.Z(p_174, ref S[326])), q_151, J.M(sc_152, N.set, ref S[327], k_176, k_176, k_176));
_ = J.M(arch_146, N.setMatrixAt, ref S[328], na_153++, m4_150);
} else if (((J.N(kind_175) < 0.75d) && (nm_154 < 60d))) { { double j_177 = 0d;
for (; ((j_177 < 3d) && (nm_154 < 60d)); j_177++) { { double x_178 = (J.Xn(p_174, ref S[329]) + ((J.N(J.C(RR_140)) - 0.5d) * 2d));
double z_179 = (J.Zn(p_174, ref S[330]) + ((J.N(J.C(RR_140)) - 0.5d) * 2d));
double y_180 = M_world.groundAt_132(x_178, z_179, (J.Yn(p_174, ref S[331]) + 3d));
double h_181 = (0.5d + (J.N(J.C(RR_140)) * 1.2d));
double w_182 = (0.6d + (J.N(J.C(RR_140)) * 0.9d));
_ = J.M(q_151, N.identity, ref S[332]);
_ = J.M(m4_150, N.compose, ref S[333], J.M(v3_16, N.set, ref S[334], x_178, y_180, z_179), q_151, J.M(sc_152, N.set, ref S[335], w_182, h_181, w_182));
_ = J.M(stem_147, N.setMatrixAt, ref S[336], nm_154, m4_150);
_ = J.M(m4_150, N.compose, ref S[337], J.M(v3_16, N.set, ref S[338], x_178, (y_180 + h_181), z_179), q_151, J.M(sc_152, N.set, ref S[339], w_182, w_182, w_182));
_ = J.M(cap_148, N.setMatrixAt, ref S[340], nm_154++, m4_150);
} } }
} else if ((nc_155 < 30d)) { _ = J.M(q_151, N.setFromEuler, ref S[341], (Val)new Three.Euler(((J.N(J.C(RR_140)) - 0.5d) * 0.5d), 0d, ((J.N(J.C(RR_140)) - 0.5d) * 0.5d)));
double k_183 = (0.6d + (J.N(J.C(RR_140)) * 1.2d));
_ = J.M(m4_150, N.compose, ref S[342], J.M(v3_16, N.set, ref S[343], J.X(p_174, ref S[344]), (J.Yn(p_174, ref S[345]) + 0.05d), J.Z(p_174, ref S[346])), q_151, J.M(sc_152, N.set, ref S[347], k_183, 1d, k_183));
_ = J.M(cog_149, N.setMatrixAt, ref S[348], nc_155++, m4_150);
}


} } }
_ = J.Set(arch_146, N.count, ref S[349], na_153);
_ = J.Set(stem_147, N.count, ref S[351], J.Set(cap_148, N.count, ref S[350], nm_154));
_ = J.Set(cog_149, N.count, ref S[352], nc_155);
{ Arr t36 = J.It(J.A(arch_146, stem_147, cap_148, cog_149)); for (int it36 = 0; it36 < t36.n; it36++) { Val im_184 = t36.a[it36];
{ _ = J.Set(im_184, N.castShadow, ref S[353], true);
_ = lv_50(im_184);
} } }
}
{ Arr t37 = (kept44 ??= J.It(J.A(J.A((-8d), 12d), J.A(8d, 12d), J.A((-20d), 6d), J.A(20d, 8d), J.A((-6d), (-16d)), J.A(6d, (-22d)), J.A((-26d), 14d), J.A(26d, 16d), J.A(0d, 28d), J.A((-14d), (-20d)), J.A(14d, (-18d))))); for (int it37 = 0; it37 < t37.n; it37++) { Val lx_185 = J.At(t37.a[it37], 0d);
Val lz_186 = J.At(t37.a[it37], 1d);
{ _ = J.M(J.Get(G_40, N.motes, ref S[354]), N.add, ref S[355], M_world.P_134((Val)("clock"), J.N(lx_185), J.N(lz_186), 1.2d));
} } }
{ Arr t38 = J.It(J.Get(self, N.cogs, ref S[356])); for (int it38 = 0; it38 < t38.n; it38++) { Val c_187 = t38.a[it38];
{ _ = J.M(J.Get(G_40, N.motes, ref S[357]), N.add, ref S[358], (Val)new Three.Vector3(J.X(J.Get(c_187, N.p, ref S[359]), ref S[360]), J.Add(J.Get(c_187, N.y1, ref S[361]), (Val)(1.4d)), J.Z(J.Get(c_187, N.p, ref S[362]), ref S[363])));
} } }
_ = J.M(J.Get(G_40, N.motes, ref S[364]), N.add, ref S[365], (Val)new Three.Vector3(J.X(J.Get(J.Get(self, N.lift, ref S[366]), N.p, ref S[367]), ref S[368]), (J.N(J.Get(J.Get(self, N.lift, ref S[369]), N.high, ref S[370])) - 4d), J.Z(J.Get(J.Get(self, N.lift, ref S[371]), N.p, ref S[372]), ref S[373])));
return default(Val);
}
public static Val Clock_25_restore(Val self) { Val C_188 = default(Val);
C_188 = J.Get(J.Get(J.Get(self, N.G, ref S[374]), N.state, ref S[375]), N.clock, ref S[376]);
_ = J.M(J.Get(self, N.clocks, ref S[377]), N.forEach, ref S[378], J.F2((_18, c_189, i_190) => { if (J.T(J.GetK(J.Get(C_188, N.clocks, ref S[379]), i_190))) { _ = J.M(self, N.setClock, ref S[380], c_189, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[381]), N.setProgress, ref S[382], J.Len(J.M(J.Get(C_188, N.clocks, ref S[383]), N.filter, ref S[384], Lib.g_Boolean)));
return default(Val);
}
public static Val Clock_25_interact(Val self, Val pl_191) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[385]), N.level, ref S[386]), (Val)("clock"))) { return Val.Null;
}
{ Arr t39 = J.It(J.Get(self, N.clocks, ref S[387])); for (int it39 = 0; it39 < t39.n; it39++) { Val c_192 = t39.a[it39];
{ if ((!J.T(J.Get(c_192, N.set, ref S[388])) && (J.N(J.M(J.Get(c_192, N.pos, ref S[391]), N.distanceTo, ref S[392], pl_191)) < 3.4d))) { return J.O(L16, "<span class=\"btn x\">X</span> Wind the clock", J.F0((_20) => J.M(self, N.setClock, ref S[393], c_192, false)));
}
} } }
return Val.Null;
}
public static Val Clock_25_setClock(Val self, Val c_193, Val quiet_194) { Val G_195 = J.Get(self, N.G, ref S[394]);
_ = J.Set(c_193, N.set, ref S[395], true);
_ = J.Set(c_193, N.spinT, ref S[396], (J.T(quiet_194) ? 0d : 2d));
_ = J.Set(J.Get(J.Get(c_193, N.glow, ref S[399]), N.material, ref S[400]), N.opacity, ref S[401], 0.7d);
_ = J.SetK(J.Get(J.Get(J.Get(G_195, N.state, ref S[406]), N.clock, ref S[407]), N.clocks, ref S[408]), J.Get(c_193, N.i, ref S[405]), 1d);
double n_196 = J.Len(J.M(J.Get(J.Get(J.Get(G_195, N.state, ref S[409]), N.clock, ref S[410]), N.clocks, ref S[411]), N.filter, ref S[412], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[413]), N.setProgress, ref S[414], n_196);
if (J.T(quiet_194)) { _ = J.Set(J.Get(J.Get(c_193, N.hr, ref S[417]), N.rotation, ref S[418]), N.z, ref S[419], 0d);
_ = J.Set(J.Get(J.Get(c_193, N.mn, ref S[422]), N.rotation, ref S[423]), N.z, ref S[424], 0d);
return default(Val);
}
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_input.rumble_8(0.6d, 0.5d, 300d);
_ = M_fx.burst_22(J.M(J.M(J.Get(c_193, N.pos, ref S[425]), N.clone, ref S[426]), N.setY, ref S[427], (J.Yn(J.Get(c_193, N.pos, ref S[428]), ref S[429]) + 2.6d)), J.O(L17, 60d, 16767120d, 7d, 1.2d, 0.5d));
if ((n_196 < 3d)) { _ = J.M(J.Get(G_195, N.ui, ref S[430]), N.banner, ref S[431], "a clock strikes", string.Concat(J.S(n_196), " of 3"), "The roots remember the hour");
_ = J.M(J.Get(G_195, N.ui, ref S[432]), N.objective, ref S[433], string.Concat("Wind the three clocks of Clockroot &nbsp; ", J.S(n_196), " / 3"), 9d);
} else { _ = J.M(J.Get(G_195, N.ui, ref S[434]), N.banner, ref S[435], "all three strike", "The Root Heart stirs", "Go to the heart in the middle of the isle");
_ = J.M(J.Get(G_195, N.ui, ref S[436]), N.objective, ref S[437], "Wake the Root Heart", 14d);
}
_ = J.M(G_195, N.save, ref S[438]);
return default(Val);
}
public static Val Clock_25_gust(Val self, Val pl_197, Val f_198) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[439]), N.level, ref S[440]), (Val)("clock"))) { return default(Val);
}
{ Arr t44 = J.It(J.Get(self, N.gears, ref S[441])); for (int it44 = 0; it44 < t44.n; it44++) { Val g_199 = t44.a[it44];
{ double dx_200 = (J.Xn(J.Get(g_199, N.pos, ref S[442]), ref S[443]) - J.Xn(J.Get(pl_197, N.pos, ref S[444]), ref S[445]));
double dz_201 = (J.Zn(J.Get(g_199, N.pos, ref S[446]), ref S[447]) - J.Zn(J.Get(pl_197, N.pos, ref S[448]), ref S[449]));
double d_202 = Lib.Hypot(dx_200, dz_201);
double far_203 = (J.T(J.Get(g_199, N.flat, ref S[450])) ? 17d : 12d);
if ((((d_202 < far_203) && (Math.Abs((J.Yn(J.Get(g_199, N.pos, ref S[455]), ref S[456]) - J.Yn(J.Get(pl_197, N.pos, ref S[457]), ref S[458]))) < 8d)) && ((d_202 < 2.5d) || ((((dx_200 * J.Xn(f_198, ref S[461])) + (dz_201 * J.Zn(f_198, ref S[462]))) / d_202) > 0.45d)))) { Val was_204 = J.Get(g_199, N.spin, ref S[463]);
_ = J.Set(g_199, N.spin, ref S[464], 1d);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
if ((J.N(was_204) < 0.2d)) { _ = M_fx.burst_22(J.Get(g_199, N.pos, ref S[465]), J.O(L17, 20d, 16767120d, 4d, 0.6d, 0.4d));
}
_ = J.M(J.Get(self, N.G, ref S[466]), N.hintOnce, ref S[467], "gear", J.GetK(J.A("The lift rises a moment after its gear starts turning, and sinks when it stops. Gust it and step aboard.", "The cog steps rise while their gear turns, and sink when it stops. Be quick.", "The arm swings while the gear on its post turns. Ride it out to the islet."), J.Get(g_199, N.i, ref S[468])), 9d);
}
} } }
return default(Val);
}
public static Val Clock_25_targets(Val self, Val consider_205, Val wantFire_206, Val wantWater_207) { Val G_208 = J.Get(self, N.G, ref S[469]);
if (((!J.Eq(J.Get(G_208, N.level, ref S[470]), (Val)("clock")) || J.T(wantFire_206)) || J.T(wantWater_207))) { return default(Val);
}
Val pl_209 = J.Get(J.Get(G_208, N.player, ref S[471]), N.pos, ref S[472]);
{ Arr t45 = J.It(J.Get(self, N.gears, ref S[473])); for (int it45 = 0; it45 < t45.n; it45++) { Val g_210 = t45.a[it45];
{ if (((J.N(J.Get(g_210, N.spin, ref S[475])) < 0.5d) && (Lib.Hypot((J.Xn(J.Get(g_210, N.pos, ref S[483]), ref S[484]) - J.Xn(pl_209, ref S[485])), (J.Zn(J.Get(g_210, N.pos, ref S[486]), ref S[487]) - J.Zn(pl_209, ref S[488]))) < (J.T(J.Get(g_210, N.flat, ref S[489])) ? 17d : 12d)))) { _ = J.C(consider_205, J.Get(g_210, N.pos, ref S[490]), 0.3d);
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
public static Val Clock_25_update(Val self, Val dt_211) { bool awake_213 = default(bool);
Val G_212 = J.Get(self, N.G, ref S[491]);
awake_213 = !!J.T(J.Get(J.Get(G_212, N.state, ref S[492]), N.heart11, ref S[493]));
_ = J.M(J.Get(self, N.heart, ref S[494]), N.update, ref S[495], dt_211, G_212);
_ = J.M(J.Get(J.Get(self, N.rings, ref S[496]), N.children, ref S[497]), N.forEach, ref S[498], J.F2((_28, r_214, k_215) => { _ = J.Set(J.Tmp(out Val t46, J.Get(r_214, N.rotation, ref S[499])), N.z, ref S[501], (J.Zn(t46, ref S[500]) + ((J.N(dt_211) * (0.02d + (J.N(k_215) * 0.012d))) * (J.T((J.N(k_215) % 2d)) ? (-1d) : 1d))));
return default(Val);
}));
{ Arr t47 = J.It(J.Get(self, N.clocks, ref S[502])); for (int it47 = 0; it47 < t47.n; it47++) { Val c_216 = t47.a[it47];
{ if ((J.Gn(c_216, N.spinT, ref S[504]) > 0d)) { _ = J.Set(c_216, N.spinT, ref S[506], (J.Gn(c_216, N.spinT, ref S[505]) - J.N(dt_211)));
_ = J.Set(J.Tmp(out Val t48, J.Get(J.Get(c_216, N.mn, ref S[507]), N.rotation, ref S[508])), N.z, ref S[510], (J.Zn(t48, ref S[509]) - (J.N(dt_211) * 14d)));
_ = J.Set(J.Tmp(out Val t49, J.Get(J.Get(c_216, N.hr, ref S[511]), N.rotation, ref S[512])), N.z, ref S[514], (J.Zn(t49, ref S[513]) - (J.N(dt_211) * 1.2d)));
if ((J.Gn(c_216, N.spinT, ref S[516]) <= 0d)) { _ = J.Set(J.Get(J.Get(c_216, N.mn, ref S[519]), N.rotation, ref S[520]), N.z, ref S[521], 0d);
_ = J.Set(J.Get(J.Get(c_216, N.hr, ref S[524]), N.rotation, ref S[525]), N.z, ref S[526], 0d);
}
} else if (J.T(J.Get(c_216, N.set, ref S[527]))) { _ = J.Set(J.Get(J.Get(c_216, N.mn, ref S[531]), N.rotation, ref S[532]), N.z, ref S[533], ((-Math.Floor(J.N(J.Get(G_212, N.time, ref S[530])))) * 0.105d));
}

} } }
if (!J.Eq(J.Get(G_212, N.level, ref S[534]), (Val)("clock"))) { return default(Val);
}
_ = J.M(J.Get(self, N.gears, ref S[535]), N.forEach, ref S[536], J.F2((_29, g_217, i_218) => { _ = J.Set(g_217, N.spin, ref S[538], Lib.Max(0d, (J.N(J.Get(g_217, N.spin, ref S[537])) - ((J.N(dt_211) / J.N(J.GetK(SPIN_22, i_218))) * (awake_213 ? 0d : 1d)))));
if (awake_213) { _ = J.Set(g_217, N.spin, ref S[540], Lib.Max(J.N(J.Get(g_217, N.spin, ref S[539])), 0.6d));
}
double sp_219 = ((J.N(J.Get(g_217, N.spin, ref S[542])) > 0d) ? 1d : 0d);
_ = J.Set(g_217, N.angle, ref S[544], (J.Gn(g_217, N.angle, ref S[543]) + ((J.N(dt_211) * 2.2d) * sp_219)));
if (J.T(J.Get(g_217, N.flat, ref S[545]))) { _ = J.Set(J.Get(J.Get(g_217, N.wheel, ref S[549]), N.rotation, ref S[550]), N.z, ref S[551], J.Get(g_217, N.angle, ref S[548]));
} else { _ = J.Set(J.Get(J.Get(g_217, N.wheel, ref S[555]), N.rotation, ref S[556]), N.z, ref S[557], J.Get(g_217, N.angle, ref S[554]));
}
_ = J.Set(J.Get(J.Get(g_217, N.glow, ref S[560]), N.material, ref S[561]), N.opacity, ref S[562], (sp_219 * 0.5d));
return default(Val);
}));
{ Val L_220 = J.Get(self, N.lift, ref S[563]);
Val p_221 = J.Get(L_220, N.p, ref S[564]);
bool on_222 = ((J.N(J.Get(J.At(J.Get(self, N.gears, ref S[567]), 0d), N.spin, ref S[568])) > 0d) && (J.N(J.Get(J.At(J.Get(self, N.gears, ref S[571]), 0d), N.spin, ref S[572])) < (1d - (1.2d / J.N(J.At(SPIN_22, 0d))))));
Val want_223 = (on_222 ? J.Get(L_220, N.high, ref S[573]) : J.Get(L_220, N.low, ref S[574]));
Val before_224 = J.Get(p_221, N.top, ref S[575]);
_ = J.Set(p_221, N.top, ref S[579], J.Add(J.Get(p_221, N.top, ref S[576]), (Val)((Lib.Sign((J.N(want_223) - J.N(J.Get(p_221, N.top, ref S[577])))) * Lib.Min(Math.Abs((J.N(want_223) - J.N(J.Get(p_221, N.top, ref S[578])))), ((on_222 ? LIFT_SPEED_20 : (LIFT_SPEED_20 * 1.4d)) * J.N(dt_211)))))));
_ = J.Set(p_221, N.bottom, ref S[581], (J.N(J.Get(p_221, N.top, ref S[580])) - 0.6d));
_ = J.Set(p_221, N.vy, ref S[583], (J.T(out double t56, ((J.N(J.Get(p_221, N.top, ref S[582])) - J.N(before_224)) / Lib.Max(J.N(dt_211), 0.0001d))) ? t56 : 0.000001d));
_ = J.Set(J.Get(J.Get(L_220, N.mesh, ref S[587]), N.position, ref S[588]), N.y, ref S[589], (J.N(J.Get(p_221, N.top, ref S[586])) - 0.2d));
_ = J.Set(J.Tmp(out Val t58, J.Get(J.Get(L_220, N.mesh, ref S[590]), N.rotation, ref S[591])), N.y, ref S[594], (J.Yn(t58, ref S[592]) + ((J.N(J.Get(p_221, N.top, ref S[593])) - J.N(before_224)) * 0.8d)));
}
{ bool on_225 = (J.N(J.Get(J.At(J.Get(self, N.gears, ref S[597]), 1d), N.spin, ref S[598])) > 0d);
{ Arr t59 = J.It(J.Get(self, N.cogs, ref S[599])); for (int it59 = 0; it59 < t59.n; it59++) { Val c_226 = t59.a[it59];
{ Val before_227 = J.Get(J.Get(c_226, N.p, ref S[600]), N.top, ref S[601]);
_ = J.Set(c_226, N.k, ref S[604], J.Add(J.Get(c_226, N.k, ref S[602]), (Val)((((on_225 ? 1d : 0d) - J.N(J.Get(c_226, N.k, ref S[603]))) * Lib.Min(1d, (J.N(dt_211) * (on_225 ? 2.5d : 1.6d)))))));
_ = J.Set(J.Get(c_226, N.p, ref S[610]), N.top, ref S[611], (J.Gn(c_226, N.y0, ref S[606]) + ((J.N(J.Get(c_226, N.y1, ref S[607])) - J.Gn(c_226, N.y0, ref S[608])) * J.N(J.Get(c_226, N.k, ref S[609])))));
_ = J.Set(J.Get(c_226, N.p, ref S[615]), N.bottom, ref S[616], (J.N(J.Get(J.Get(c_226, N.p, ref S[613]), N.top, ref S[614])) - 0.6d));
_ = J.Set(J.Get(c_226, N.p, ref S[620]), N.vy, ref S[621], (J.T(out double t63, ((J.N(J.Get(J.Get(c_226, N.p, ref S[618]), N.top, ref S[619])) - J.N(before_227)) / Lib.Max(J.N(dt_211), 0.0001d))) ? t63 : 0.000001d));
_ = J.Set(J.Get(J.Get(c_226, N.mesh, ref S[626]), N.position, ref S[627]), N.y, ref S[628], (J.N(J.Get(J.Get(c_226, N.p, ref S[624]), N.top, ref S[625])) - 0.22d));
_ = J.Set(J.Tmp(out Val t65, J.Get(J.Get(c_226, N.wheel, ref S[629]), N.rotation, ref S[630])), N.z, ref S[634], (J.Zn(t65, ref S[631]) + ((J.N(J.Get(J.Get(c_226, N.p, ref S[632]), N.top, ref S[633])) - J.N(before_227)) * 0.9d)));
} } }
}
{ Val a_228 = J.Get(self, N.arm, ref S[635]);
bool on_229 = (J.N(J.Get(J.At(J.Get(self, N.gears, ref S[638]), 2d), N.spin, ref S[639])) > 0d);
double ox_230 = J.Xn(J.Get(a_228, N.p, ref S[640]), ref S[641]);
double oz_231 = J.Zn(J.Get(a_228, N.p, ref S[642]), ref S[643]);
if (on_229) { _ = J.Set(a_228, N.ang, ref S[645], (J.Gn(a_228, N.ang, ref S[644]) + (J.N(dt_211) * 0.42d)));
}
_ = J.Set(J.Get(J.Get(a_228, N.rot, ref S[649]), N.rotation, ref S[650]), N.y, ref S[651], (J.Gn(a_228, N.ang, ref S[648]) - (Math.PI / 2d)));
_ = J.Set(J.Get(a_228, N.p, ref S[659]), N.x, ref S[660], (J.Xn(J.Get(a_228, N.pv, ref S[653]), ref S[654]) + (Lib.Sin(J.Yn(J.Get(J.Get(a_228, N.rot, ref S[655]), N.rotation, ref S[656]), ref S[657])) * J.N(J.Get(a_228, N.A, ref S[658])))));
_ = J.Set(J.Get(a_228, N.p, ref S[668]), N.z, ref S[669], (J.Zn(J.Get(a_228, N.pv, ref S[662]), ref S[663]) + (Lib.Cos(J.Yn(J.Get(J.Get(a_228, N.rot, ref S[664]), N.rotation, ref S[665]), ref S[666])) * J.N(J.Get(a_228, N.A, ref S[667])))));
_ = J.Set(J.Get(a_228, N.p, ref S[673]), N.vx, ref S[674], ((J.Xn(J.Get(a_228, N.p, ref S[671]), ref S[672]) - ox_230) / Lib.Max(J.N(dt_211), 0.0001d)));
_ = J.Set(J.Get(a_228, N.p, ref S[678]), N.vz, ref S[679], ((J.Zn(J.Get(a_228, N.p, ref S[676]), ref S[677]) - oz_231) / Lib.Max(J.N(dt_211), 0.0001d)));
}
return default(Val);
}
public static Val rngf_23(double seed_26) { double a_27 = default(double);
a_27 = (double)((uint)J.I(seed_26) >> (J.I(0d) & 31));
return J.F0((_31) => { _ = (a_27 = (double)(J.I((a_27 + 1831565813d)) | J.I(0d)));
double t_28 = Lib.Imul((double)(J.I(a_27) ^ J.I((double)((uint)J.I(a_27) >> (J.I(15d) & 31)))), (double)(J.I(1d) | J.I(a_27)));
_ = (t_28 = (double)(J.I((t_28 + Lib.Imul((double)(J.I(t_28) ^ J.I((double)((uint)J.I(t_28) >> (J.I(7d) & 31)))), (double)(J.I(61d) | J.I(t_28))))) ^ J.I(t_28)));
return (Val)(((double)((uint)J.I((double)(J.I(t_28) ^ J.I((double)((uint)J.I(t_28) >> (J.I(14d) & 31))))) >> (J.I(0d) & 31)) / 4294967296d));
});
}
public static Val gearMesh_24(double r_29, double teeth_30, double thick_31, Val mat_32) { Val g_33 = (Val)new Three.Group();
Val rim_34 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_29, r_29, thick_31, 24d), mat_32);
_ = J.Set(J.Get(rim_34, N.rotation, ref S[681]), N.x, ref S[682], (Math.PI / 2d));
_ = J.M(g_33, N.add, ref S[683], rim_34);
{ double k_36 = 0d;
for (; (k_36 < teeth_30); k_36++) { { double a_37 = (((k_36 / teeth_30) * Math.PI) * 2d);
Val t_38 = (Val)new Three.Mesh((Val)new Three.BoxGeometry((r_29 * 0.28d), (r_29 * 0.3d), thick_31), mat_32);
_ = J.M(J.Get(t_38, N.position, ref S[684]), N.set, ref S[685], (Lib.Cos(a_37) * (r_29 + (r_29 * 0.12d))), (Lib.Sin(a_37) * (r_29 + (r_29 * 0.12d))), 0d);
_ = J.Set(J.Get(t_38, N.rotation, ref S[687]), N.z, ref S[688], a_37);
_ = J.M(g_33, N.add, ref S[689], t_38);
} } }
Val hub_35 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((r_29 * 0.25d), (r_29 * 0.25d), (thick_31 * 1.6d), 10d), mat_32);
_ = J.Set(J.Get(hub_35, N.rotation, ref S[691]), N.x, ref S[692], (Math.PI / 2d));
_ = J.M(g_33, N.add, ref S[693], hub_35);
{ Arr t74 = J.It(J.Get(g_33, N.children, ref S[694])); for (int it74 = 0; it74 < t74.n; it74++) { Val m_39 = t74.a[it74];
{ _ = J.Set(m_39, N.castShadow, ref S[695], true);
} } }
return g_33;
}
}
}

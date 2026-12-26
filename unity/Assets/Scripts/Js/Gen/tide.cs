// Written by unity/tools/translate from src/tide.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_tide {
static readonly Site[] S = new Site[550];
static readonly Lit L0 = new Lit(N.low, N.rise, N.high, N.fall);
static readonly Lit L1 = new Lit(N.color, N.flatShading);
static readonly Lit L2 = new Lit(N.color, N.emissive, N.flatShading);
static readonly Lit L3 = new Lit(N.i, N.pos, N.conch, N.glow, N.beacon, N.set, N.t);
static readonly Lit L4 = new Lit(N.get);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vy);
static readonly Lit L6 = new Lit(N.p, N.mesh, N.bed);
static readonly Lit L7 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L8 = new Lit(N.x, N.z, N.top);
static readonly Lit L9 = new Lit(N.pos, N.gl);
static readonly Lit L10 = new Lit(N.color, N.side);
static readonly Lit L11 = new Lit(N.r, N.a, N.y, N.sp);
static readonly Lit L12 = new Lit(N.html, N.act);
static readonly Lit L13 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L14 = new Lit(N.low, N.rising, N.high, N.falling);
static readonly Lit L15 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L16 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
public static Val v3_17;
public static Val TIDE_T_18;
public static Val PERIOD_19;
public static double DEEP_20;
public static Val STUMPS_21;
public static Val RAFTS_22;
public static readonly Cls Tide_25 = new Cls("Tide");
static Arr kept185;
static Arr kept186;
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
v3_17 = (Val)new Three.Vector3();
TIDE_T_18 = J.O(L0, 18d, 8d, 18d, 8d);
PERIOD_19 = J.Add(J.Add(J.Add(J.Get(TIDE_T_18, N.low, ref S[0]), J.Get(TIDE_T_18, N.rise, ref S[1])), J.Get(TIDE_T_18, N.high, ref S[2])), J.Get(TIDE_T_18, N.fall, ref S[3]));
DEEP_20 = 1d;
STUMPS_21 = J.A(17d, 22d, 27d);
RAFTS_22 = J.A(J.A(0d, (-11d)), J.A(0d, (-14.5d)), J.A(0.5d, (-18d)), J.A(0.5d, (-21d)));
Tide_25.Setup(default(Val));
Tide_25.ctor = (Fn)J.F1(Tide_25_ctor).o;
Tide_25.Method(N.hud, J.F0(Tide_25_hud));
Tide_25.Method(N.restore, J.F0(Tide_25_restore));
Tide_25.Method(N.interact, J.F1(Tide_25_interact));
Tide_25.Method(N.sound, J.F2(Tide_25_sound));
Tide_25.Method(N.targets, J.F1(Tide_25_targets));
Tide_25.Method(N.gust, J.F0(Tide_25_gust));
Tide_25.Method(N.waterAt, J.F0(Tide_25_waterAt));
Tide_25.Method(N.fireAt, J.F0(Tide_25_fireAt));
Tide_25.Method(N.solidHit, J.F0(Tide_25_solidHit));
Tide_25.Getter(N.seaY, J.F0(Tide_25_get_seaY));
Tide_25.Method(N.tideK, J.F1(Tide_25_tideK));
Tide_25.Method(N.update, J.F1(Tide_25_update));
Tide_25.Method(N.sweep, J.F0(Tide_25_sweep));
return default(Val);
}
public static Val Tide_25_ctor(Val self, Val G_33) { Val s_34 = default(Val);
Val I_37 = default(Val);
Val S_38 = default(Val);
Val rock_39 = default(Val);
Val wood_40 = default(Val);
Val shell_41 = default(Val);
_ = J.Set(self, N.G, ref S[4], G_33);
s_34 = J.Get(G_33, N.scene, ref S[5]);
Val Q_35 = J.Get(G_33, N.quests, ref S[6]);
Val st_36 = J.Get(G_33, N.state, ref S[7]);
_ = J.Set(st_36, N.tide, ref S[9], (J.T(out Val t1, J.Get(st_36, N.tide, ref S[8])) ? t1 : (Val)J.O0()));
_ = J.Set(J.Get(st_36, N.tide, ref S[13]), N.shrines, ref S[14], (J.T(out Val t3, J.Get(J.Get(st_36, N.tide, ref S[11]), N.shrines, ref S[12])) ? t3 : J.A(0d, 0d, 0d)));
I_37 = J.Set(self, N.isl, ref S[17], J.M(M_world.ISLANDS_116, N.find, ref S[15], J.F1((_2, i_43) => (Val)(J.Eq(J.Get(i_43, N.id, ref S[16]), (Val)("tide"))))));
S_38 = J.Get(I_37, N.S, ref S[18]);
_ = J.Set(self, N.cy, ref S[20], J.Get(I_37, N.cy, ref S[19]));
rock_39 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 8026754d, true)));
wood_40 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 9071176d, true)));
shell_41 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 15784136d, 2758672d, true)));
Val lv_42(Val o_44) { _ = J.Set(J.Get(o_44, N.userData, ref S[22]), N.level, ref S[23], "tide");
_ = J.M(s_34, N.add, ref S[24], o_44);
return o_44;
}
_ = J.Set(self, N.level, ref S[26], J.Get(M_world.TSEA_70, N.low, ref S[25]));
_ = J.Set(self, N.phase, ref S[27], "low");
_ = J.Set(self, N.sea, ref S[28], lv_42(M_shaders.makeWater_36((36.5d * J.N(S_38)))));
_ = J.M(J.Get(J.Get(self, N.sea, ref S[29]), N.position, ref S[30]), N.set, ref S[31], J.Get(I_37, N.cx, ref S[32]), J.Add(J.Get(self, N.cy, ref S[33]), J.Get(self, N.level, ref S[34])), J.Get(I_37, N.cz, ref S[35]));
_ = J.Set(J.Get(self, N.sea, ref S[37]), N.renderOrder, ref S[38], 2d);
_ = J.Set(J.Get(J.Get(self, N.sea, ref S[41]), N.material, ref S[42]), N.side, ref S[43], Three.DoubleSide);
_ = J.Set(self, N.shrines, ref S[92], J.M(M_world.TSHRINES_68, N.map, ref S[44], J.F2((_4, t_45, i_46) => { Val p_47 = M_world.P_134((Val)("tide"), J.Xn(t_45, ref S[45]), J.Zn(t_45, ref S[46]), 0d);
Val g_48 = lv_42((Val)new Three.Group());
_ = J.M(J.Get(g_48, N.position, ref S[47]), N.copy, ref S[48], p_47);
_ = J.Set(J.Get(g_48, N.rotation, ref S[54]), N.y, ref S[55], Lib.Atan2((J.Gn(I_37, N.cx, ref S[50]) - J.Xn(p_47, ref S[51])), (J.Gn(I_37, N.cz, ref S[52]) - J.Zn(p_47, ref S[53]))));
Val ped_49 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.5d, 0.75d, 1.3d, 7d), rock_39);
_ = J.Set(J.Get(ped_49, N.position, ref S[57]), N.y, ref S[58], 0.65d);
_ = J.Set(ped_49, N.castShadow, ref S[59], true);
_ = J.M(g_48, N.add, ref S[60], ped_49);
Val conch_50 = (Val)new Three.Group();
_ = J.Set(J.Get(conch_50, N.position, ref S[62]), N.y, ref S[63], 1.75d);
_ = J.Set(J.Get(conch_50, N.rotation, ref S[65]), N.z, ref S[66], (Math.PI / 2.3d));
_ = J.M(g_48, N.add, ref S[67], conch_50);
{ double k_55 = 0d;
for (; (k_55 < 5d); k_55++) { { Val m_56 = (Val)new Three.Mesh((Val)new Three.SphereGeometry((0.5d - (k_55 * 0.08d)), 10d, 8d), shell_41);
_ = J.M(J.Get(m_56, N.position, ref S[68]), N.set, ref S[69], 0d, (k_55 * 0.22d), 0d);
_ = J.M(J.Get(m_56, N.scale, ref S[70]), N.set, ref S[71], 1d, 0.8d, 1d);
_ = J.M(conch_50, N.add, ref S[72], m_56);
} } }
Val lip_51 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.42d, 0.9d, 10d, 1d, true), shell_41);
_ = J.Set(J.Get(lip_51, N.position, ref S[74]), N.y, ref S[75], (-0.4d));
_ = J.Set(J.Get(lip_51, N.rotation, ref S[77]), N.x, ref S[78], Math.PI);
_ = J.M(conch_50, N.add, ref S[79], lip_51);
Val arch_52 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.6d, 0.2d, 6d, 18d, Math.PI), rock_39);
_ = J.Set(J.Get(arch_52, N.position, ref S[81]), N.y, ref S[82], 0.1d);
_ = J.M(g_48, N.add, ref S[83], arch_52);
Val glow_53 = M_fx.glowSprite_24((Val)(10152191d), 5d, 0d);
_ = J.Set(J.Get(glow_53, N.position, ref S[85]), N.y, ref S[86], 1.9d);
_ = J.M(g_48, N.add, ref S[87], glow_53);
Val beacon_54 = M_fx.glowSprite_24((Val)(10152191d), 2.2d, 0.55d);
_ = J.Set(J.Get(beacon_54, N.position, ref S[89]), N.y, ref S[90], 3.6d);
_ = J.M(g_48, N.add, ref S[91], beacon_54);
return J.O(L3, i_46, p_47, conch_50, glow_53, beacon_54, false, 0d);
})));
_ = J.MN(J.Get(G_33, N.allLamps, ref S[94]), N.push, ref S[95], J.A0().AddAll(J.Get(self, N.shrines, ref S[93])));
{ Arr t16 = J.It(J.Get(self, N.shrines, ref S[96])); for (int it16 = 0; it16 < t16.n; it16++) { Val c_57 = t16.a[it16];
{ _ = Lib.Object_defineProperty(c_57, "radius", J.O(L4, J.F0((_5) => (Val)((J.T(J.Get(c_57, N.set, ref S[97])) ? 15d : 0d)))));
_ = Lib.Object_defineProperty(c_57, "lit", J.O(L4, J.F0((_6) => J.Get(c_57, N.set, ref S[98]))));
} } }
_ = J.Set(self, N.rafts, ref S[120], J.M(RAFTS_22, N.map, ref S[99], J.F2((_7, p7_0, k_60) => { Val lx_58 = J.At(p7_0, 0d);
Val lz_59 = J.At(p7_0, 1d);
double x_61 = (J.Gn(I_37, N.cx, ref S[100]) + (J.N(lx_58) * J.N(S_38)));
double z_62 = (J.Gn(I_37, N.cz, ref S[101]) + (J.N(lz_59) * J.N(S_38)));
double bed_63 = M_world.groundAt_132(x_61, z_62, (J.Gn(self, N.cy, ref S[102]) + 10d));
Val g_64 = lv_42((Val)new Three.Group());
{ double j_67 = (-2d);
for (; (j_67 <= 2d); j_67++) { { Val log_68 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.3d, 0.3d, 3.2d, 7d), wood_40);
_ = J.Set(J.Get(log_68, N.rotation, ref S[104]), N.z, ref S[105], (Math.PI / 2d));
_ = J.Set(J.Get(log_68, N.position, ref S[107]), N.z, ref S[108], (j_67 * 0.62d));
_ = J.Set(log_68, N.castShadow, ref S[109], true);
_ = J.M(g_64, N.add, ref S[110], log_68);
} } }
Val tie_65 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.2d, 0.25d, 3.2d), wood_40);
_ = J.Set(J.Get(tie_65, N.position, ref S[112]), N.y, ref S[113], 0.25d);
_ = J.M(g_64, N.add, ref S[114], tie_65);
_ = J.Set(J.Get(g_64, N.rotation, ref S[116]), N.y, ref S[117], (J.N(k_60) * 0.7d));
Val p_66 = J.O(L5, x_61, z_62, 1.6d, (bed_63 + 0.35d), (bed_63 - 0.4d), true, 0d);
_ = J.M(J.Get(G_33, N.platforms, ref S[118]), N.push, ref S[119], p_66);
return J.O(L6, p_66, g_64, bed_63);
})));
{ double lx_69 = 3.4d;
double lz_70 = (-16d);
double x_71 = (J.Gn(I_37, N.cx, ref S[121]) + (lx_69 * J.N(S_38)));
double z_72 = (J.Gn(I_37, N.cz, ref S[122]) + (lz_70 * J.N(S_38)));
double bed_73 = M_world.groundAt_132(x_71, z_72, (J.Gn(self, N.cy, ref S[123]) + 10d));
Val top_74 = J.Add(J.Add(J.Add(J.Get(self, N.cy, ref S[124]), J.Get(M_world.TSEA_70, N.high, ref S[125])), (Val)(0.35d)), (Val)(3.1d));
double h_75 = (J.N(top_74) - bed_73);
Val col_76 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.25d, 1.7d, (h_75 + 1d), 8d, 3d), rock_39);
_ = J.M(J.Get(col_76, N.position, ref S[126]), N.set, ref S[127], x_71, (bed_73 + ((h_75 - 1d) / 2d)), z_72);
_ = J.Set(col_76, N.castShadow, ref S[129], J.Set(col_76, N.receiveShadow, ref S[128], true));
_ = lv_42(col_76);
_ = J.M(J.Get(G_33, N.platforms, ref S[130]), N.push, ref S[131], J.O(L7, x_71, z_72, 1.35d, top_74, (bed_73 - 1d), true));
_ = J.Set(self, N.stack, ref S[132], J.O(L8, x_71, z_72, top_74));
_ = J.SetK(J.Get(Q_35, N.blossoms, ref S[134]), "tide-stack", J.New((Val)M_quests.Blossom_17, "tide-stack", "tide", (Val)new Three.Vector3((x_71 + 0.5d), J.Add(top_74, (Val)(1.3d)), z_72), s_34));
_ = J.M(J.Get(Q_35, N.summits, ref S[135]), N.push, ref S[136], J.New((Val)M_quests.Summit_26, "tide-stack", (Val)new Three.Vector3(x_71, top_74, z_72), 1.4d));
_ = J.Set(Q_35, N.all, ref S[138], Lib.Object_values(J.Get(Q_35, N.blossoms, ref S[137])));
}
{ double ux_81 = default(double);
double uz_82 = default(double);
Val W_77 = M_world.P_134((Val)("tide"), J.Xn(J.At(M_world.TSHRINES_68, 1d), ref S[139]), J.Zn(J.At(M_world.TSHRINES_68, 1d), ref S[140]), 0d);
double dx_78 = (J.Xn(W_77, ref S[141]) - J.Gn(I_37, N.cx, ref S[142]));
double dz_79 = (J.Zn(W_77, ref S[143]) - J.Gn(I_37, N.cz, ref S[144]));
double d_80 = Lib.Hypot(dx_78, dz_79);
ux_81 = (dx_78 / d_80);
uz_82 = (dz_79 / d_80);
_ = J.Set(self, N.stumps, ref S[156], J.M(STUMPS_21, N.map, ref S[145], J.F1((_8, r_83) => { double x_84 = (J.Gn(I_37, N.cx, ref S[146]) + (ux_81 * J.N(r_83)));
double z_85 = (J.Gn(I_37, N.cz, ref S[147]) + (uz_82 * J.N(r_83)));
double y_86 = M_world.groundAt_132(x_84, z_85, (J.Gn(self, N.cy, ref S[148]) + 10d));
Val ring_87 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.5d, 0.28d, 6d, 14d), rock_39);
_ = J.Set(J.Get(ring_87, N.rotation, ref S[150]), N.x, ref S[151], (Math.PI / 2d));
_ = J.M(J.Get(ring_87, N.position, ref S[152]), N.set, ref S[153], x_84, (y_86 + 0.1d), z_85);
_ = lv_42(ring_87);
Val gl_88 = M_fx.glowSprite_24((Val)(13172696d), 2.6d, 0.5d);
_ = J.M(J.Get(gl_88, N.position, ref S[154]), N.set, ref S[155], x_84, (y_86 + 0.6d), z_85);
_ = lv_42(gl_88);
return J.O(L9, (Val)new Three.Vector3(x_84, (y_86 + 0.3d), z_85), gl_88);
})));
}
_ = J.Set(self, N.heart, ref S[157], J.New((Val)M_entities.Heart_88, M_world.P_134((Val)("tide"), 0d, 0d, 0d), s_34, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[158]), N.mat, ref S[159]), N.color, ref S[160]), N.setHex, ref S[161], 4894936d);
_ = J.Set(self, N.gulls, ref S[162], lv_42((Val)new Three.Group()));
_ = J.M(J.Get(J.Get(self, N.gulls, ref S[163]), N.position, ref S[164]), N.set, ref S[165], J.Get(I_37, N.cx, ref S[166]), (J.Gn(self, N.cy, ref S[167]) + 22d), J.Get(I_37, N.cz, ref S[168]));
{ Val gm_89 = (Val)new Three.MeshBasicMaterial(J.O(L10, 16054522d, Three.DoubleSide));
{ double k_90 = 0d;
for (; (k_90 < 7d); k_90++) { { Val b_91 = (Val)new Three.Group();
{ Arr t23 = (kept185 ??= J.It(J.A((-1d), 1d))); for (int it23 = 0; it23 < t23.n; it23++) { Val sx_92 = t23.a[it23];
{ Val w_93 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(1.1d, 0.28d), gm_89);
_ = J.Set(J.Get(w_93, N.position, ref S[170]), N.x, ref S[171], (J.N(sx_92) * 0.5d));
_ = J.Set(J.Get(w_93, N.rotation, ref S[173]), N.z, ref S[174], (J.N(sx_92) * 0.35d));
_ = J.M(b_91, N.add, ref S[175], w_93);
} } }
_ = J.Set(b_91, N.userData, ref S[176], J.O(L11, (14d + (k_90 * 6d)), (k_90 * 0.9d), ((k_90 % 3d) * 3d), (0.18d + ((k_90 % 4d) * 0.05d))));
_ = J.M(J.Get(self, N.gulls, ref S[177]), N.add, ref S[178], b_91);
} } }
}
{ Val keep_95 = default(Val);
Val RR_94 = rngf_23(91d);
keep_95 = (Val)J.A0().AddAll(J.M(M_world.TSHRINES_68, N.map, ref S[179], J.F1((_9, t_109) => J.A(J.X(t_109, ref S[180]), J.Z(t_109, ref S[181]), 6d)))).Add(J.A(0d, 0d, 6d)).AddAll(J.M(RAFTS_22, N.map, ref S[182], J.F1((_10, p10_0) => { Val x_110 = J.At(p10_0, 0d);
Val z_111 = J.At(p10_0, 1d);
return J.A(x_110, z_111, 2.5d); }))).Add(J.A(3.4d, (-16d), 3d));
Val nearBar_96(double x_112, double z_113) => (J.T(out Val t26, J.M(M_world.TBARS_69, N.some, ref S[183], J.F1((_12, b_114) => J.M(b_114, N.some, ref S[184], J.F1((_13, q_115) => (Val)((Lib.Hypot((x_112 - J.N(J.At(q_115, 0d))), (z_113 - J.N(J.At(q_115, 1d)))) < 2.5d))))))) ? t26 : (Val)(((Math.Abs(x_112) < 2.6d) && (z_113 > 10d))));
bool ok_97(double lx_116, double lz_117) => (((Lib.Hypot(lx_116, lz_117) < 37d) && !J.T(nearBar_96(lx_116, lz_117))) && !J.T(J.M(keep_95, N.some, ref S[185], J.F1((_15, p15_0) => { Val x_118 = J.At(p15_0, 0d);
Val z_119 = J.At(p15_0, 1d);
Val r_120 = J.At(p15_0, 2d);
return (Val)((Lib.Hypot((lx_116 - J.N(x_118)), (lz_117 - J.N(z_119))) < J.N(r_120))); }))));
Val shellM_98 = (Val)new Three.InstancedMesh((Val)new Three.ConeGeometry(0.22d, 0.4d, 7d), shell_41, 80d);
Val weed_99 = (Val)new Three.InstancedMesh(J.M((Val)new Three.ConeGeometry(0.15d, 1.6d, 4d), N.translate, ref S[186], 0d, 0.8d, 0d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 4164182d, true))), 120d);
Val stoneM_100 = (Val)new Three.InstancedMesh((Val)new Three.DodecahedronGeometry(1d, 0d), rock_39, 40d);
Val logM_101 = (Val)new Three.InstancedMesh((Val)new Three.CylinderGeometry(0.22d, 0.28d, 3d, 6d), wood_40, 16d);
Val m4_102 = (Val)new Three.Matrix4();
Val q_103 = (Val)new Three.Quaternion();
Val sc_104 = (Val)new Three.Vector3();
double ns_105 = 0d;
double nw_106 = 0d;
double nr_107 = 0d;
double nl_108 = 0d;
{ double tries_121 = 0d;
for (; ((tries_121 < 4000d) && ((((ns_105 < 80d) || (nw_106 < 120d)) || (nr_107 < 40d)) || (nl_108 < 16d))); tries_121++) { { double lx_122 = (((J.N(J.C(RR_94)) * 2d) - 1d) * 38d);
double lz_123 = (((J.N(J.C(RR_94)) * 2d) - 1d) * 38d);
if (!ok_97(lx_122, lz_123)) { continue;
}
Val p_124 = M_world.P_134((Val)("tide"), lx_122, lz_123, 0d);
double hy_125 = (J.Yn(p_124, ref S[187]) - J.Gn(self, N.cy, ref S[188]));
Val k_126 = J.C(RR_94);
if (((hy_125 < (J.N(J.Get(M_world.TSEA_70, N.low, ref S[190])) - 0.3d)) && (nw_106 < 120d))) { { double j_127 = 0d;
for (; ((j_127 < 4d) && (nw_106 < 120d)); j_127++) { { _ = J.M(q_103, N.setFromEuler, ref S[191], (Val)new Three.Euler(((J.N(J.C(RR_94)) - 0.5d) * 0.4d), 0d, ((J.N(J.C(RR_94)) - 0.5d) * 0.4d)));
double h_128 = (0.6d + (J.N(J.C(RR_94)) * 1.2d));
_ = J.M(m4_102, N.compose, ref S[192], J.M(v3_17, N.set, ref S[193], (J.Xn(p_124, ref S[194]) + ((J.N(J.C(RR_94)) - 0.5d) * 1.5d)), (J.Yn(p_124, ref S[195]) - 0.1d), (J.Zn(p_124, ref S[196]) + ((J.N(J.C(RR_94)) - 0.5d) * 1.5d))), q_103, J.M(sc_104, N.set, ref S[197], 1d, h_128, 1d));
_ = J.M(weed_99, N.setMatrixAt, ref S[198], nw_106++, m4_102);
} } }
} else if (((J.N(k_126) < 0.45d) && (ns_105 < 80d))) { _ = J.M(q_103, N.setFromEuler, ref S[199], (Val)new Three.Euler((Math.PI / 2d), (J.N(J.C(RR_94)) * 6d), 0d));
_ = J.M(m4_102, N.compose, ref S[200], J.M(v3_17, N.set, ref S[201], J.X(p_124, ref S[202]), (J.Yn(p_124, ref S[203]) + 0.15d), J.Z(p_124, ref S[204])), q_103, J.M(sc_104, N.setScalar, ref S[205], (0.7d + (J.N(J.C(RR_94)) * 0.8d))));
_ = J.M(shellM_98, N.setMatrixAt, ref S[206], ns_105++, m4_102);
} else if (((J.N(k_126) < 0.75d) && (nr_107 < 40d))) { _ = J.M(q_103, N.setFromEuler, ref S[207], (Val)new Three.Euler(J.C(RR_94), (J.N(J.C(RR_94)) * 6d), J.C(RR_94)));
double r_129 = (0.5d + (J.N(J.C(RR_94)) * 1.3d));
_ = J.M(m4_102, N.compose, ref S[208], J.M(v3_17, N.set, ref S[209], J.X(p_124, ref S[210]), (J.Yn(p_124, ref S[211]) + (r_129 * 0.2d)), J.Z(p_124, ref S[212])), q_103, J.M(sc_104, N.set, ref S[213], r_129, (r_129 * 0.7d), r_129));
_ = J.M(stoneM_100, N.setMatrixAt, ref S[214], nr_107++, m4_102);
} else if (((nl_108 < 16d) && (hy_125 > J.N(J.Get(M_world.TSEA_70, N.low, ref S[216]))))) { _ = J.M(q_103, N.setFromEuler, ref S[217], (Val)new Three.Euler(0d, (J.N(J.C(RR_94)) * 6d), (Math.PI / 2d)));
_ = J.M(m4_102, N.compose, ref S[218], J.M(v3_17, N.set, ref S[219], J.X(p_124, ref S[220]), (J.Yn(p_124, ref S[221]) + 0.2d), J.Z(p_124, ref S[222])), q_103, J.M(sc_104, N.setScalar, ref S[223], (0.8d + (J.N(J.C(RR_94)) * 0.5d))));
_ = J.M(logM_101, N.setMatrixAt, ref S[224], nl_108++, m4_102);
}



} } }
_ = J.Set(shellM_98, N.count, ref S[225], ns_105);
_ = J.Set(weed_99, N.count, ref S[226], nw_106);
_ = J.Set(stoneM_100, N.count, ref S[227], nr_107);
_ = J.Set(logM_101, N.count, ref S[228], nl_108);
{ Arr t28 = J.It(J.A(shellM_98, weed_99, stoneM_100, logM_101)); for (int it28 = 0; it28 < t28.n; it28++) { Val im_130 = t28.a[it28];
{ _ = J.Set(im_130, N.castShadow, ref S[229], true);
_ = lv_42(im_130);
} } }
}
{ Arr t29 = J.It(M_world.TBARS_69); for (int it29 = 0; it29 < t29.n; it29++) { Val b_131 = t29.a[it29];
{ { double k_132 = 1d;
for (; (k_132 < J.Len(b_131)); k_132++) { { _ = J.M(J.Get(G_33, N.motes, ref S[230]), N.add, ref S[231], M_world.P_134((Val)("tide"), (J.N(J.Add(J.At(J.At(b_131, (k_132 - 1d)), 0d), J.At(J.At(b_131, k_132), 0d))) / 2d), (J.N(J.Add(J.At(J.At(b_131, (k_132 - 1d)), 1d), J.At(J.At(b_131, k_132), 1d))) / 2d), 1.2d));
} } }
} } }
{ Arr t30 = (kept186 ??= J.It(J.A(J.A(0d, 30d), J.A(0d, 20d), J.A((-34d), 0d), J.A(34d, 4d), J.A((-24d), 26d), J.A(24d, 26d), J.A((-20d), (-26d)), J.A(20d, (-24d))))); for (int it30 = 0; it30 < t30.n; it30++) { Val lx_133 = J.At(t30.a[it30], 0d);
Val lz_134 = J.At(t30.a[it30], 1d);
{ _ = J.M(J.Get(G_33, N.motes, ref S[232]), N.add, ref S[233], M_world.P_134((Val)("tide"), J.N(lx_133), J.N(lz_134), 1.2d));
} } }
{ Arr t31 = J.It(J.Get(self, N.stumps, ref S[234])); for (int it31 = 0; it31 < t31.n; it31++) { Val st_135 = t31.a[it31];
{ _ = J.M(J.Get(G_33, N.motes, ref S[235]), N.add, ref S[236], J.M(J.M(J.Get(st_135, N.pos, ref S[237]), N.clone, ref S[238]), N.setY, ref S[239], J.Add(J.Add(J.Get(self, N.cy, ref S[240]), J.Get(M_world.TSEA_70, N.high, ref S[241])), (Val)(3.6d))));
} } }
{ Arr t32 = J.It(J.M(J.Get(self, N.rafts, ref S[242]), N.slice, ref S[243], 1d, 3d)); for (int it32 = 0; it32 < t32.n; it32++) { Val r_136 = t32.a[it32];
{ _ = J.M(J.Get(G_33, N.motes, ref S[244]), N.add, ref S[245], (Val)new Three.Vector3(J.X(J.Get(r_136, N.p, ref S[246]), ref S[247]), J.Add(J.Add(J.Get(self, N.cy, ref S[248]), J.Get(M_world.TSEA_70, N.high, ref S[249])), (Val)(2.2d)), J.Z(J.Get(r_136, N.p, ref S[250]), ref S[251])));
} } }
_ = J.M(self, N.hud, ref S[252]);
_ = J.Set(self, N.safe, ref S[253], Val.Null);
return default(Val);
}
public static Val Tide_25_hud(Val self) { Val bar_137 = J.M(Lib.g_document, N.createElement, ref S[254], "div");
_ = J.Set(J.Get(bar_137, N.style, ref S[256]), N.cssText, ref S[257], "position:absolute;left:0;top:10.5vh;display:none;align-items:center;gap:1vh;font:2.2vh sans-serif;color:#e0f6ff;text-shadow:0 1px 3px #000");
_ = J.Set(bar_137, N.innerHTML, ref S[258], "<span style=\"font-size:3vh\">&#8776;</span><div style=\"width:18vh;height:1.2vh;background:rgba(11,13,22,.75);overflow:hidden;border:.2vh solid rgba(241,228,194,.45)\"><div class=\"tfill\" style=\"height:100%;width:0;background:#4fa6d6\"></div></div><span class=\"tlab\"></span>");
_ = J.M((J.T(out Val t34, J.M(Lib.g_document, N.getElementById, ref S[259], "hud")) ? t34 : J.Get(Lib.g_document, N.body, ref S[260])), N.appendChild, ref S[261], bar_137);
_ = J.Set(self, N.bar, ref S[262], bar_137);
_ = J.Set(self, N.fill, ref S[264], J.M(bar_137, N.querySelector, ref S[263], ".tfill"));
_ = J.Set(self, N.lab, ref S[266], J.M(bar_137, N.querySelector, ref S[265], ".tlab"));
return default(Val);
}
public static Val Tide_25_restore(Val self) { Val T_138 = default(Val);
T_138 = J.Get(J.Get(J.Get(self, N.G, ref S[267]), N.state, ref S[268]), N.tide, ref S[269]);
_ = J.M(J.Get(self, N.shrines, ref S[270]), N.forEach, ref S[271], J.F2((_18, c_139, i_140) => { if (J.T(J.GetK(J.Get(T_138, N.shrines, ref S[272]), i_140))) { _ = J.M(self, N.sound, ref S[273], c_139, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[274]), N.setProgress, ref S[275], J.Len(J.M(J.Get(T_138, N.shrines, ref S[276]), N.filter, ref S[277], Lib.g_Boolean)));
return default(Val);
}
public static Val Tide_25_interact(Val self, Val pl_141) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[278]), N.level, ref S[279]), (Val)("tide"))) { return Val.Null;
}
{ Arr t35 = J.It(J.Get(self, N.shrines, ref S[280])); for (int it35 = 0; it35 < t35.n; it35++) { Val c_142 = t35.a[it35];
{ if ((!J.T(J.Get(c_142, N.set, ref S[281])) && (J.N(J.M(J.Get(c_142, N.pos, ref S[284]), N.distanceTo, ref S[285], pl_141)) < 3.4d))) { return J.O(L12, "<span class=\"btn x\">X</span> Sound the conch", J.F0((_20) => J.M(self, N.sound, ref S[286], c_142, false)));
}
} } }
return Val.Null;
}
public static Val Tide_25_sound(Val self, Val c_143, Val quiet_144) { Val G_145 = J.Get(self, N.G, ref S[287]);
_ = J.Set(c_143, N.set, ref S[288], true);
_ = J.Set(J.Get(J.Get(c_143, N.glow, ref S[291]), N.material, ref S[292]), N.opacity, ref S[293], 0.7d);
_ = J.Set(J.Get(c_143, N.beacon, ref S[295]), N.visible, ref S[296], false);
_ = J.SetK(J.Get(J.Get(J.Get(G_145, N.state, ref S[301]), N.tide, ref S[302]), N.shrines, ref S[303]), J.Get(c_143, N.i, ref S[300]), 1d);
double n_146 = J.Len(J.M(J.Get(J.Get(J.Get(G_145, N.state, ref S[304]), N.tide, ref S[305]), N.shrines, ref S[306]), N.filter, ref S[307], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[308]), N.setProgress, ref S[309], n_146);
if (J.T(quiet_144)) { return default(Val);
}
_ = J.Set(c_143, N.t, ref S[310], 2.5d);
_ = M_audio.sfx_20((Val)("horn"), 1d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_input.rumble_8(0.6d, 0.5d, 400d);
_ = M_fx.burst_22(J.M(J.M(J.Get(c_143, N.pos, ref S[311]), N.clone, ref S[312]), N.setY, ref S[313], (J.Yn(J.Get(c_143, N.pos, ref S[314]), ref S[315]) + 1.8d)), J.O(L13, 70d, 10152191d, 7d, 1.3d, 0.5d));
if ((n_146 < 3d)) { _ = J.M(J.Get(G_145, N.ui, ref S[316]), N.banner, ref S[317], "the conch sounds", string.Concat(J.S(n_146), " of 3"), "The sea answers");
_ = J.M(J.Get(G_145, N.ui, ref S[318]), N.objective, ref S[319], string.Concat("Sound the three conch shrines of Tidewell &nbsp; ", J.S(n_146), " / 3"), 9d);
} else { _ = J.M(J.Get(G_145, N.ui, ref S[320]), N.banner, ref S[321], "all three sound", "The Tide Heart stirs", "Go to the heart on the dune");
_ = J.M(J.Get(G_145, N.ui, ref S[322]), N.objective, ref S[323], "Wake the Tide Heart", 14d);
}
_ = J.M(G_145, N.save, ref S[324]);
return default(Val);
}
public static Val Tide_25_targets(Val self, Val consider_147) { Val G_148 = J.Get(self, N.G, ref S[325]);
if ((!J.Eq(J.Get(G_148, N.level, ref S[326]), (Val)("tide")) || !J.Eq(J.Get(J.Get(G_148, N.spells, ref S[327]), N.kind, ref S[328]), (Val)("terra")))) { return default(Val);
}
Val pl_149 = J.Get(J.Get(G_148, N.player, ref S[329]), N.pos, ref S[330]);
{ Arr t39 = J.It(J.Get(self, N.stumps, ref S[331])); for (int it39 = 0; it39 < t39.n; it39++) { Val st_150 = t39.a[it39];
{ double d_151 = Lib.Hypot((J.Xn(J.Get(st_150, N.pos, ref S[332]), ref S[333]) - J.Xn(pl_149, ref S[334])), (J.Zn(J.Get(st_150, N.pos, ref S[335]), ref S[336]) - J.Zn(pl_149, ref S[337])));
if ((d_151 > 2d)) { _ = J.C(consider_147, J.Get(st_150, N.pos, ref S[338]), 0.6d);
}
} } }
return default(Val);
}
public static Val Tide_25_gust(Val self) { return default(Val);
}
public static Val Tide_25_waterAt(Val self) { return (Val)(false);
}
public static Val Tide_25_fireAt(Val self) { return (Val)(false);
}
public static Val Tide_25_solidHit(Val self) { return (Val)(false);
}
public static Val Tide_25_get_seaY(Val self) { return J.Add(J.Get(self, N.cy, ref S[339]), J.Get(self, N.level, ref S[340]));
}
public static Val Tide_25_tideK(Val self, Val t_152) { Val T_153 = TIDE_T_18;
double u_154 = (J.N(t_152) % J.N(PERIOD_19));
if ((u_154 < J.N(J.Get(T_153, N.low, ref S[342])))) { return (Val)(0d);
}
if ((u_154 < J.N(J.Add(J.Get(T_153, N.low, ref S[345]), J.Get(T_153, N.rise, ref S[346]))))) { return (Val)(sstep_24(0d, 1d, ((u_154 - J.N(J.Get(T_153, N.low, ref S[347]))) / J.Gn(T_153, N.rise, ref S[348]))));
}
if ((u_154 < J.N(J.Add(J.Add(J.Get(T_153, N.low, ref S[352]), J.Get(T_153, N.rise, ref S[353])), J.Get(T_153, N.high, ref S[354]))))) { return (Val)(1d);
}
return (Val)((1d - sstep_24(0d, 1d, ((((u_154 - J.N(J.Get(T_153, N.low, ref S[355]))) - J.Gn(T_153, N.rise, ref S[356])) - J.N(J.Get(T_153, N.high, ref S[357]))) / J.N(J.Get(T_153, N.fall, ref S[358]))))));
}
public static Val Tide_25_update(Val self, Val dt_155) { Val G_156 = default(Val);
G_156 = J.Get(self, N.G, ref S[359]);
Val pl_157 = J.Get(G_156, N.player, ref S[360]);
bool here_158 = J.Eq(J.Get(G_156, N.level, ref S[361]), (Val)("tide"));
_ = J.M(J.Get(self, N.heart, ref S[362]), N.update, ref S[363], dt_155, G_156);
if (!here_158) { _ = J.Set(J.Get(J.Get(self, N.bar, ref S[366]), N.style, ref S[367]), N.display, ref S[368], "none");
return default(Val);
}
double u_159 = (J.N(J.Get(G_156, N.time, ref S[369])) % J.N(PERIOD_19));
Val T_160 = TIDE_T_18;
double k_161 = J.N(J.M(self, N.tideK, ref S[370], J.Get(G_156, N.time, ref S[371])));
Val was_162 = J.Get(self, N.phase, ref S[372]);
_ = J.Set(self, N.phase, ref S[385], ((u_159 < J.N(J.Get(T_160, N.low, ref S[374]))) ? "low" : ((u_159 < J.N(J.Add(J.Get(T_160, N.low, ref S[377]), J.Get(T_160, N.rise, ref S[378])))) ? "rising" : ((u_159 < J.N(J.Add(J.Add(J.Get(T_160, N.low, ref S[382]), J.Get(T_160, N.rise, ref S[383])), J.Get(T_160, N.high, ref S[384])))) ? "high" : "falling"))));
_ = J.Set(self, N.level, ref S[389], J.Add(J.Get(M_world.TSEA_70, N.low, ref S[386]), (Val)(((J.N(J.Get(M_world.TSEA_70, N.high, ref S[387])) - J.N(J.Get(M_world.TSEA_70, N.low, ref S[388]))) * k_161))));
Val sy_163 = J.Get(self, N.seaY, ref S[390]);
_ = J.Set(J.Get(J.Get(self, N.sea, ref S[394]), N.position, ref S[395]), N.y, ref S[396], J.Add(sy_163, (Val)((Lib.Sin((J.N(J.Get(G_156, N.time, ref S[393])) * 0.9d)) * 0.04d))));
_ = J.Set(J.Get(J.Get(self, N.bar, ref S[399]), N.style, ref S[400]), N.display, ref S[401], "flex");
_ = J.Set(J.Get(J.Get(self, N.fill, ref S[405]), N.style, ref S[406]), N.width, ref S[407], string.Concat(J.S(J.M((Val)((k_161 * 100d)), N.toFixed, ref S[404], 1d)), "%"));
_ = J.Set(J.Get(self, N.lab, ref S[410]), N.textContent, ref S[411], J.GetK(J.O(L14, "low tide", "rising", "high tide", "ebbing"), J.Get(self, N.phase, ref S[409])));
if ((!J.Eq(was_162, J.Get(self, N.phase, ref S[412])) && (J.Eq(J.Get(self, N.phase, ref S[413]), (Val)("rising")) || J.Eq(J.Get(self, N.phase, ref S[414]), (Val)("falling"))))) { _ = M_audio.sfx_20((Val)("splash"), 1d);
if (J.Eq(J.Get(self, N.phase, ref S[415]), (Val)("rising"))) { _ = J.M(G_156, N.hintOnce, ref S[416], "tide-turn", "The tide is turning. The sandbars will drown soon: get to high ground.", 7d);
}
}
{ Arr t45 = J.It(J.Get(self, N.rafts, ref S[417])); for (int it45 = 0; it45 < t45.n; it45++) { Val r_166 = t45.a[it45];
{ Val p_167 = J.Get(r_166, N.p, ref S[418]);
Val before_168 = J.Get(p_167, N.top, ref S[419]);
_ = J.Set(p_167, N.top, ref S[421], (Lib.Max(J.N(sy_163), J.N(J.Get(r_166, N.bed, ref S[420]))) + 0.35d));
_ = J.Set(p_167, N.bottom, ref S[423], (J.N(J.Get(p_167, N.top, ref S[422])) - 0.7d));
_ = J.Set(p_167, N.vy, ref S[425], (J.T(out double t46, ((J.N(J.Get(p_167, N.top, ref S[424])) - J.N(before_168)) / Lib.Max(J.N(dt_155), 0.0001d))) ? t46 : 0.000001d));
_ = J.M(J.Get(J.Get(r_166, N.mesh, ref S[426]), N.position, ref S[427]), N.set, ref S[428], J.X(p_167, ref S[429]), (J.N(J.Get(p_167, N.top, ref S[430])) - 0.3d), J.Z(p_167, ref S[431]));
_ = J.Set(J.Get(J.Get(r_166, N.mesh, ref S[438]), N.rotation, ref S[439]), N.x, ref S[440], (Lib.Sin(((J.N(J.Get(G_156, N.time, ref S[434])) * 1.2d) + J.Xn(p_167, ref S[435]))) * (J.Gt(sy_163, J.Get(r_166, N.bed, ref S[437])) ? 0.04d : 0d)));
} } }
{ Arr t48 = J.It(J.Get(self, N.stumps, ref S[441])); for (int it48 = 0; it48 < t48.n; it48++) { Val st_169 = t48.a[it48];
{ _ = J.Set(J.Get(J.Get(st_169, N.gl, ref S[447]), N.material, ref S[448]), N.opacity, ref S[449], (0.35d + (0.2d * Lib.Sin(((J.N(J.Get(G_156, N.time, ref S[444])) * 2d) + J.Xn(J.Get(st_169, N.pos, ref S[445]), ref S[446]))))));
} } }
{ Arr t50 = J.It(J.Get(self, N.shrines, ref S[450])); for (int it50 = 0; it50 < t50.n; it50++) { Val c_170 = t50.a[it50];
{ _ = J.M(J.Get(J.Get(c_170, N.beacon, ref S[451]), N.scale, ref S[452]), N.setScalar, ref S[453], (2.2d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(G_156, N.time, ref S[454])) * 3d)), J.Get(c_170, N.i, ref S[455])))) * 0.3d)));
if ((J.N(J.Get(c_170, N.t, ref S[457])) > 0d)) { _ = J.Set(c_170, N.t, ref S[459], (J.N(J.Get(c_170, N.t, ref S[458])) - J.N(dt_155)));
_ = J.Set(J.Tmp(out Val t51, J.Get(J.Get(c_170, N.conch, ref S[460]), N.rotation, ref S[461])), N.y, ref S[463], (J.Yn(t51, ref S[462]) + (J.N(dt_155) * 6d)));
}
} } }
{ Arr t52 = J.It(J.Get(J.Get(self, N.gulls, ref S[464]), N.children, ref S[465])); for (int it52 = 0; it52 < t52.n; it52++) { Val b_171 = t52.a[it52];
{ Val d_172 = default(Val);
d_172 = J.Get(b_171, N.userData, ref S[466]);
_ = J.Set(d_172, N.a, ref S[469], J.Add(J.Get(d_172, N.a, ref S[467]), (Val)((J.N(dt_155) * J.N(J.Get(d_172, N.sp, ref S[468]))))));
_ = J.M(J.Get(b_171, N.position, ref S[470]), N.set, ref S[471], (Lib.Cos(J.N(J.Get(d_172, N.a, ref S[472]))) * J.Gn(d_172, N.r, ref S[473])), (J.Yn(d_172, ref S[474]) + (Lib.Sin((J.N(J.Get(d_172, N.a, ref S[475])) * 2d)) * 1.5d)), (Lib.Sin(J.N(J.Get(d_172, N.a, ref S[476]))) * J.Gn(d_172, N.r, ref S[477])));
_ = J.Set(J.Get(b_171, N.rotation, ref S[480]), N.y, ref S[481], (-J.N(J.Get(d_172, N.a, ref S[479]))));
_ = J.M(J.Get(b_171, N.children, ref S[482]), N.forEach, ref S[483], J.F2((_30, w_173, j_174) => { _ = J.Set(J.Get(w_173, N.rotation, ref S[487]), N.z, ref S[488], ((J.T(j_174) ? 1d : (-1d)) * (0.35d + (Lib.Sin(((J.N(J.Get(G_156, N.time, ref S[485])) * 5d) + J.Gn(d_172, N.r, ref S[486]))) * 0.3d))));
return default(Val);
}));
} } }
Val p_164 = J.Get(pl_157, N.pos, ref S[489]);
Val busy_165 = (J.T(out Val t55, (J.T(out Val t56, J.Get(G_156, N.cut, ref S[490])) ? t56 : J.Get(J.Get(G_156, N.voyage, ref S[491]), N.travel, ref S[492]))) ? t55 : J.Get(pl_157, N.frozen, ref S[493]));
if (((J.T(J.Get(pl_157, N.grounded, ref S[494])) && !J.T(J.Get(pl_157, N.standingOn, ref S[495]))) && (J.Yn(p_164, ref S[499]) > J.N(J.Add(J.Add(J.Get(self, N.cy, ref S[500]), J.Get(M_world.TSEA_70, N.high, ref S[501])), (Val)(0.3d)))))) { _ = J.M(J.Set(self, N.safe, ref S[503], (J.T(out Val t57, J.Get(self, N.safe, ref S[502])) ? t57 : (Val)new Three.Vector3())), N.copy, ref S[504], p_164);
}
if (((!J.T(busy_165) && (J.Yn(p_164, ref S[506]) < (J.N(sy_163) - DEEP_20))) && (Lib.Hypot((J.Xn(p_164, ref S[515]) - J.Gn(J.Get(self, N.isl, ref S[516]), N.cx, ref S[517])), (J.Zn(p_164, ref S[518]) - J.Gn(J.Get(self, N.isl, ref S[519]), N.cz, ref S[520]))) < (36.5d * J.N(J.Get(J.Get(self, N.isl, ref S[521]), N.S, ref S[522])))))) { _ = J.M(self, N.sweep, ref S[523]);
} else if ((((!J.T(busy_165) && J.T(J.Get(pl_157, N.grounded, ref S[524]))) && (J.Yn(p_164, ref S[526]) < (J.N(sy_163) - 0.2d))) && (Lib.Random() < (J.N(dt_155) * 4d)))) { _ = M_fx.burst_22(J.M(v3_17, N.set, ref S[527], J.X(p_164, ref S[528]), sy_163, J.Z(p_164, ref S[529])), J.O(L15, 4d, 14677247d, 2d, 0.5d, 0.3d, true));
}

return default(Val);
}
public static Val Tide_25_sweep(Val self) { Val G_175 = J.Get(self, N.G, ref S[530]);
Val pl_176 = J.Get(G_175, N.player, ref S[531]);
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_fx.burst_22(J.M(v3_17, N.set, ref S[532], J.X(J.Get(pl_176, N.pos, ref S[533]), ref S[534]), J.Get(self, N.seaY, ref S[535]), J.Z(J.Get(pl_176, N.pos, ref S[536]), ref S[537])), J.O(L16, 36d, 14677247d, 6d, 0.9d, 0.55d, 3d));
Val dest_177 = (J.T(out Val t58, J.Get(self, N.safe, ref S[538])) ? t58 : M_world.P_134((Val)("tide"), 0d, 34d, 0.5d));
_ = J.M(pl_176, N.teleport, ref S[539], J.M(J.M(dest_177, N.clone, ref S[540]), N.setY, ref S[541], (J.Yn(dest_177, ref S[542]) + 0.3d)));
_ = J.M(J.Get(pl_176, N.vel, ref S[543]), N.set, ref S[544], 0d, 0d, 0d);
_ = J.Set(pl_176, N.iframes, ref S[545], 1d);
_ = J.M(J.Get(G_175, N.ui, ref S[546]), N.flash, ref S[547], 0.4d, "#cfefff");
_ = J.M(G_175, N.snapCamera, ref S[548]);
_ = J.M(G_175, N.hintOnce, ref S[549], "tide-sweep", "The deep water swept you back to the shore. Watch the tide: the sandbars only show at low water.", 8d);
return default(Val);
}
public static Val rngf_23(double seed_26) { double a_27 = default(double);
a_27 = (double)((uint)J.I(seed_26) >> (J.I(0d) & 31));
return J.F0((_33) => { _ = (a_27 = (double)(J.I((a_27 + 1831565813d)) | J.I(0d)));
double t_28 = Lib.Imul((double)(J.I(a_27) ^ J.I((double)((uint)J.I(a_27) >> (J.I(15d) & 31)))), (double)(J.I(1d) | J.I(a_27)));
_ = (t_28 = (double)(J.I((t_28 + Lib.Imul((double)(J.I(t_28) ^ J.I((double)((uint)J.I(t_28) >> (J.I(7d) & 31)))), (double)(J.I(61d) | J.I(t_28))))) ^ J.I(t_28)));
return (Val)(((double)((uint)J.I((double)(J.I(t_28) ^ J.I((double)((uint)J.I(t_28) >> (J.I(14d) & 31))))) >> (J.I(0d) & 31)) / 4294967296d));
});
}
public static double sstep_24(double a_29, double b_30, double x_31) { double t_32 = Lib.Min(1d, Lib.Max(0d, ((x_31 - a_29) / (b_30 - a_29))));
return ((t_32 * t_32) * (3d - (2d * t_32)));
}
}
}

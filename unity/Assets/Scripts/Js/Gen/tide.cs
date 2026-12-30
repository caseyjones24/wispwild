// Written by unity/tools/translate from src/tide.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_tide {
static readonly Site[] S = new Site[560];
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
static Arr kept280;
static Arr kept281;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_17 = default(Val); TIDE_T_18 = default(Val); PERIOD_19 = default(Val); DEEP_20 = default(double); STUMPS_21 = default(Val); RAFTS_22 = default(Val); }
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
public static Val Tide_25_ctor(Val self, Val G_31) { Val s_32 = default(Val);
Val I_35 = default(Val);
Val S_36 = default(Val);
Val rock_37 = default(Val);
Val wood_38 = default(Val);
Val shell_39 = default(Val);
_ = J.Set(self, N.G, ref S[4], G_31);
s_32 = J.Get(G_31, N.scene, ref S[5]);
Val Q_33 = J.Get(G_31, N.quests, ref S[6]);
Val st_34 = J.Get(G_31, N.state, ref S[7]);
_ = J.Set(st_34, N.tide, ref S[9], (J.T(out Val t1, J.Get(st_34, N.tide, ref S[8])) ? t1 : (Val)J.O0()));
_ = J.Set(J.Get(st_34, N.tide, ref S[13]), N.shrines, ref S[14], (J.T(out Val t3, J.Get(J.Get(st_34, N.tide, ref S[11]), N.shrines, ref S[12])) ? t3 : J.A(0d, 0d, 0d)));
I_35 = J.Set(self, N.isl, ref S[17], J.M(M_world.ISLANDS_128, N.find, ref S[15], J.F1((_2, i_41) => (Val)(J.Eq(J.Get(i_41, N.id, ref S[16]), (Val)("tide"))))));
S_36 = J.Get(I_35, N.S, ref S[18]);
_ = J.Set(self, N.cy, ref S[20], J.Get(I_35, N.cy, ref S[19]));
rock_37 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 8026754d, true)));
wood_38 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 9071176d, true)));
shell_39 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 15784136d, 2758672d, true)));
Val lv_40(Val o_42) { _ = J.Set(J.Get(o_42, N.userData, ref S[22]), N.level, ref S[23], "tide");
_ = J.M(s_32, N.add, ref S[24], o_42);
return o_42;
}
_ = J.Set(self, N.level, ref S[26], J.Get(M_world.TSEA_71, N.low, ref S[25]));
_ = J.Set(self, N.phase, ref S[27], "low");
_ = J.Set(self, N.sea, ref S[28], lv_40(M_shaders.makeWater_36((36.5d * J.N(S_36)))));
_ = J.M(J.Get(J.Get(self, N.sea, ref S[29]), N.position, ref S[30]), N.set, ref S[31], J.Get(I_35, N.cx, ref S[32]), J.Add(J.Get(self, N.cy, ref S[33]), J.Get(self, N.level, ref S[34])), J.Get(I_35, N.cz, ref S[35]));
_ = J.Set(J.Get(self, N.sea, ref S[37]), N.renderOrder, ref S[38], 2d);
_ = J.Set(J.Get(J.Get(self, N.sea, ref S[41]), N.material, ref S[42]), N.side, ref S[43], Three.DoubleSide);
_ = J.Set(self, N.shrines, ref S[92], J.M(M_world.TSHRINES_69, N.map, ref S[44], J.F2((_4, t_43, i_44) => { Val p_45 = M_world.P_147((Val)("tide"), J.Xn(t_43, ref S[45]), J.Zn(t_43, ref S[46]), 0d);
Val g_46 = lv_40((Val)new Three.Group());
_ = J.M(J.Get(g_46, N.position, ref S[47]), N.copy, ref S[48], p_45);
_ = J.Set(J.Get(g_46, N.rotation, ref S[54]), N.y, ref S[55], Lib.Atan2((J.Gn(I_35, N.cx, ref S[50]) - J.Xn(p_45, ref S[51])), (J.N(J.Get(I_35, N.cz, ref S[52])) - J.Zn(p_45, ref S[53]))));
Val ped_47 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.5d, 0.75d, 1.3d, 7d), rock_37);
_ = J.Set(J.Get(ped_47, N.position, ref S[57]), N.y, ref S[58], 0.65d);
_ = J.Set(ped_47, N.castShadow, ref S[59], true);
_ = J.M(g_46, N.add, ref S[60], ped_47);
Val conch_48 = (Val)new Three.Group();
_ = J.Set(J.Get(conch_48, N.position, ref S[62]), N.y, ref S[63], 1.75d);
_ = J.Set(J.Get(conch_48, N.rotation, ref S[65]), N.z, ref S[66], (Math.PI / 2.3d));
_ = J.M(g_46, N.add, ref S[67], conch_48);
{ double k_53 = 0d;
for (; (k_53 < 5d); k_53++) { { Val m_54 = (Val)new Three.Mesh((Val)new Three.SphereGeometry((0.5d - (k_53 * 0.08d)), 10d, 8d), shell_39);
_ = J.M(J.Get(m_54, N.position, ref S[68]), N.set, ref S[69], 0d, (k_53 * 0.22d), 0d);
_ = J.M(J.Get(m_54, N.scale, ref S[70]), N.set, ref S[71], 1d, 0.8d, 1d);
_ = J.M(conch_48, N.add, ref S[72], m_54);
} } }
Val lip_49 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.42d, 0.9d, 10d, 1d, true), shell_39);
_ = J.Set(J.Get(lip_49, N.position, ref S[74]), N.y, ref S[75], (-0.4d));
_ = J.Set(J.Get(lip_49, N.rotation, ref S[77]), N.x, ref S[78], Math.PI);
_ = J.M(conch_48, N.add, ref S[79], lip_49);
Val arch_50 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.6d, 0.2d, 6d, 18d, Math.PI), rock_37);
_ = J.Set(J.Get(arch_50, N.position, ref S[81]), N.y, ref S[82], 0.1d);
_ = J.M(g_46, N.add, ref S[83], arch_50);
Val glow_51 = M_fx.glowSprite_24((Val)(10152191d), 5d, 0d);
_ = J.Set(J.Get(glow_51, N.position, ref S[85]), N.y, ref S[86], 1.9d);
_ = J.M(g_46, N.add, ref S[87], glow_51);
Val beacon_52 = M_fx.glowSprite_24((Val)(10152191d), 2.2d, 0.55d);
_ = J.Set(J.Get(beacon_52, N.position, ref S[89]), N.y, ref S[90], 3.6d);
_ = J.M(g_46, N.add, ref S[91], beacon_52);
return J.O(L3, i_44, p_45, conch_48, glow_51, beacon_52, false, 0d);
})));
_ = J.MN(J.Get(G_31, N.allLamps, ref S[94]), N.push, ref S[95], J.A0().AddAll(J.Get(self, N.shrines, ref S[93])));
{ Arr t16 = J.It(J.Get(self, N.shrines, ref S[96])); for (int it16 = 0; it16 < t16.n; it16++) { Val c_55 = t16.a[it16];
{ _ = Lib.Object_defineProperty(c_55, "radius", J.O(L4, J.F0((_5) => (Val)((J.T(J.Get(c_55, N.set, ref S[97])) ? 15d : 0d)))));
_ = Lib.Object_defineProperty(c_55, "lit", J.O(L4, J.F0((_6) => J.Get(c_55, N.set, ref S[98]))));
} } }
_ = J.Set(self, N.rafts, ref S[120], J.M(RAFTS_22, N.map, ref S[99], J.F2((_7, p7_0, k_58) => { Val lx_56 = J.At(p7_0, 0d);
Val lz_57 = J.At(p7_0, 1d);
double x_59 = (J.Gn(I_35, N.cx, ref S[100]) + (J.N(lx_56) * J.N(S_36)));
Val z_60 = J.Add(J.Get(I_35, N.cz, ref S[101]), (Val)((J.N(lz_57) * J.N(S_36))));
double bed_61 = M_world.groundAt_144(x_59, J.N(z_60), (J.Gn(self, N.cy, ref S[102]) + 10d));
Val g_62 = lv_40((Val)new Three.Group());
{ double j_65 = (-2d);
for (; (j_65 <= 2d); j_65++) { { Val log_66 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.3d, 0.3d, 3.2d, 7d), wood_38);
_ = J.Set(J.Get(log_66, N.rotation, ref S[104]), N.z, ref S[105], (Math.PI / 2d));
_ = J.Set(J.Get(log_66, N.position, ref S[107]), N.z, ref S[108], (j_65 * 0.62d));
_ = J.Set(log_66, N.castShadow, ref S[109], true);
_ = J.M(g_62, N.add, ref S[110], log_66);
} } }
Val tie_63 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.2d, 0.25d, 3.2d), wood_38);
_ = J.Set(J.Get(tie_63, N.position, ref S[112]), N.y, ref S[113], 0.25d);
_ = J.M(g_62, N.add, ref S[114], tie_63);
_ = J.Set(J.Get(g_62, N.rotation, ref S[116]), N.y, ref S[117], (J.N(k_58) * 0.7d));
Val p_64 = J.O(L5, x_59, z_60, 1.6d, (bed_61 + 0.35d), (bed_61 - 0.4d), true, 0d);
_ = J.M(J.Get(G_31, N.platforms, ref S[118]), N.push, ref S[119], p_64);
return J.O(L6, p_64, g_62, bed_61);
})));
{ double lx_67 = 3.4d;
double lz_68 = (-16d);
double x_69 = (J.Gn(I_35, N.cx, ref S[121]) + (lx_67 * J.N(S_36)));
Val z_70 = J.Add(J.Get(I_35, N.cz, ref S[122]), (Val)((lz_68 * J.N(S_36))));
double bed_71 = M_world.groundAt_144(x_69, J.N(z_70), (J.Gn(self, N.cy, ref S[123]) + 10d));
Val top_72 = J.Add(J.Add(J.Add(J.Get(self, N.cy, ref S[124]), J.Get(M_world.TSEA_71, N.high, ref S[125])), (Val)(0.35d)), (Val)(3.1d));
double h_73 = (J.N(top_72) - bed_71);
Val col_74 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.25d, 1.7d, (h_73 + 1d), 8d, 3d), rock_37);
_ = J.M(J.Get(col_74, N.position, ref S[126]), N.set, ref S[127], x_69, (bed_71 + ((h_73 - 1d) / 2d)), z_70);
_ = J.Set(col_74, N.castShadow, ref S[129], J.Set(col_74, N.receiveShadow, ref S[128], true));
_ = lv_40(col_74);
_ = J.M(J.Get(G_31, N.platforms, ref S[130]), N.push, ref S[131], J.O(L7, x_69, z_70, 1.35d, top_72, (bed_71 - 1d), true));
_ = J.Set(self, N.stack, ref S[132], J.O(L8, x_69, z_70, top_72));
_ = J.SetK(J.Get(Q_33, N.blossoms, ref S[134]), "tide-stack", J.New((Val)M_quests.Blossom_17, "tide-stack", "tide", (Val)new Three.Vector3((x_69 + 0.5d), J.Add(top_72, (Val)(1.3d)), z_70), s_32));
_ = J.M(J.Get(Q_33, N.summits, ref S[135]), N.push, ref S[136], J.New((Val)M_quests.Summit_26, "tide-stack", (Val)new Three.Vector3(x_69, top_72, z_70), 1.4d));
_ = J.Set(Q_33, N.all, ref S[138], Lib.Object_values(J.Get(Q_33, N.blossoms, ref S[137])));
}
{ double ux_79 = default(double);
double uz_80 = default(double);
Val W_75 = M_world.P_147((Val)("tide"), J.Xn(J.At(M_world.TSHRINES_69, 1d), ref S[139]), J.Zn(J.At(M_world.TSHRINES_69, 1d), ref S[140]), 0d);
double dx_76 = (J.Xn(W_75, ref S[141]) - J.Gn(I_35, N.cx, ref S[142]));
double dz_77 = (J.Zn(W_75, ref S[143]) - J.N(J.Get(I_35, N.cz, ref S[144])));
double d_78 = Lib.Hypot(dx_76, dz_77);
ux_79 = (dx_76 / d_78);
uz_80 = (dz_77 / d_78);
_ = J.Set(self, N.stumps, ref S[156], J.M(STUMPS_21, N.map, ref S[145], J.F1((_8, r_81) => { double x_82 = (J.Gn(I_35, N.cx, ref S[146]) + (ux_79 * J.N(r_81)));
Val z_83 = J.Add(J.Get(I_35, N.cz, ref S[147]), (Val)((uz_80 * J.N(r_81))));
double y_84 = M_world.groundAt_144(x_82, J.N(z_83), (J.Gn(self, N.cy, ref S[148]) + 10d));
Val ring_85 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.5d, 0.28d, 6d, 14d), rock_37);
_ = J.Set(J.Get(ring_85, N.rotation, ref S[150]), N.x, ref S[151], (Math.PI / 2d));
_ = J.M(J.Get(ring_85, N.position, ref S[152]), N.set, ref S[153], x_82, (y_84 + 0.1d), z_83);
_ = lv_40(ring_85);
Val gl_86 = M_fx.glowSprite_24((Val)(13172696d), 2.6d, 0.5d);
_ = J.M(J.Get(gl_86, N.position, ref S[154]), N.set, ref S[155], x_82, (y_84 + 0.6d), z_83);
_ = lv_40(gl_86);
return J.O(L9, (Val)new Three.Vector3(x_82, (y_84 + 0.3d), z_83), gl_86);
})));
}
_ = J.Set(self, N.heart, ref S[157], J.New((Val)M_entities.Heart_88, M_world.P_147((Val)("tide"), 0d, 0d, 0d), s_32, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[158]), N.mat, ref S[159]), N.color, ref S[160]), N.setHex, ref S[161], 4894936d);
_ = J.Set(self, N.gulls, ref S[162], lv_40((Val)new Three.Group()));
_ = J.M(J.Get(J.Get(self, N.gulls, ref S[163]), N.position, ref S[164]), N.set, ref S[165], J.Get(I_35, N.cx, ref S[166]), (J.Gn(self, N.cy, ref S[167]) + 22d), J.Get(I_35, N.cz, ref S[168]));
{ Val gm_87 = (Val)new Three.MeshBasicMaterial(J.O(L10, 16054522d, Three.DoubleSide));
{ double k_88 = 0d;
for (; (k_88 < 7d); k_88++) { { Val b_89 = (Val)new Three.Group();
{ Arr t23 = (kept280 ??= J.It(J.A((-1d), 1d))); for (int it23 = 0; it23 < t23.n; it23++) { Val sx_90 = t23.a[it23];
{ Val w_91 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(1.1d, 0.28d), gm_87);
_ = J.Set(J.Get(w_91, N.position, ref S[170]), N.x, ref S[171], (J.N(sx_90) * 0.5d));
_ = J.Set(J.Get(w_91, N.rotation, ref S[173]), N.z, ref S[174], (J.N(sx_90) * 0.35d));
_ = J.M(b_89, N.add, ref S[175], w_91);
} } }
_ = J.Set(b_89, N.userData, ref S[176], J.O(L11, (14d + (k_88 * 6d)), (k_88 * 0.9d), ((k_88 % 3d) * 3d), (0.18d + ((k_88 % 4d) * 0.05d))));
_ = J.M(J.Get(self, N.gulls, ref S[177]), N.add, ref S[178], b_89);
} } }
}
{ Val keep_93 = default(Val);
Val RR_92 = rngf_23(91d);
keep_93 = (Val)J.A0().AddAll(J.M(M_world.TSHRINES_69, N.map, ref S[179], J.F1((_9, t_107) => J.A(J.X(t_107, ref S[180]), J.Z(t_107, ref S[181]), 6d)))).Add(J.A(0d, 0d, 6d)).AddAll(J.M(RAFTS_22, N.map, ref S[182], J.F1((_10, p10_0) => { Val x_108 = J.At(p10_0, 0d);
Val z_109 = J.At(p10_0, 1d);
return J.A(x_108, z_109, 2.5d); }))).Add(J.A(3.4d, (-16d), 3d));
Val nearBar_94(double x_110, double z_111) => (J.T(out Val t26, J.M(M_world.TBARS_70, N.some, ref S[183], J.F1((_12, b_112) => J.M(b_112, N.some, ref S[184], J.F1((_13, q_113) => (Val)((Lib.Hypot((x_110 - J.N(J.At(q_113, 0d))), (z_111 - J.N(J.At(q_113, 1d)))) < 2.5d))))))) ? t26 : (Val)(((Math.Abs(x_110) < 2.6d) && (z_111 > 10d))));
bool ok_95(double lx_114, double lz_115) => (((Lib.Hypot(lx_114, lz_115) < 37d) && !J.T(nearBar_94(lx_114, lz_115))) && !J.T(J.M(keep_93, N.some, ref S[185], J.F1((_15, p15_0) => { Val x_116 = J.At(p15_0, 0d);
Val z_117 = J.At(p15_0, 1d);
Val r_118 = J.At(p15_0, 2d);
return (Val)((Lib.Hypot((lx_114 - J.N(x_116)), (lz_115 - J.N(z_117))) < J.N(r_118))); }))));
Val shellM_96 = (Val)new Three.InstancedMesh((Val)new Three.ConeGeometry(0.22d, 0.4d, 7d), shell_39, 80d);
Val weed_97 = (Val)new Three.InstancedMesh(J.M((Val)new Three.ConeGeometry(0.15d, 1.6d, 4d), N.translate, ref S[186], 0d, 0.8d, 0d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 4164182d, true))), 120d);
Val stoneM_98 = (Val)new Three.InstancedMesh((Val)new Three.DodecahedronGeometry(1d, 0d), rock_37, 40d);
Val logM_99 = (Val)new Three.InstancedMesh((Val)new Three.CylinderGeometry(0.22d, 0.28d, 3d, 6d), wood_38, 16d);
Val m4_100 = (Val)new Three.Matrix4();
Val q_101 = (Val)new Three.Quaternion();
Val sc_102 = (Val)new Three.Vector3();
double ns_103 = 0d;
double nw_104 = 0d;
double nr_105 = 0d;
double nl_106 = 0d;
{ double tries_119 = 0d;
for (; ((tries_119 < 4000d) && ((((ns_103 < 80d) || (nw_104 < 120d)) || (nr_105 < 40d)) || (nl_106 < 16d))); tries_119++) { { double lx_120 = (((J.N(J.C(RR_92)) * 2d) - 1d) * 38d);
double lz_121 = (((J.N(J.C(RR_92)) * 2d) - 1d) * 38d);
if (!ok_95(lx_120, lz_121)) { continue;
}
Val p_122 = M_world.P_147((Val)("tide"), lx_120, lz_121, 0d);
double hy_123 = (J.Yn(p_122, ref S[187]) - J.Gn(self, N.cy, ref S[188]));
Val k_124 = J.C(RR_92);
if (((hy_123 < (J.N(J.Get(M_world.TSEA_71, N.low, ref S[190])) - 0.3d)) && (nw_104 < 120d))) { { double j_125 = 0d;
for (; ((j_125 < 4d) && (nw_104 < 120d)); j_125++) { { _ = J.M(q_101, N.setFromEuler, ref S[191], (Val)new Three.Euler(((J.N(J.C(RR_92)) - 0.5d) * 0.4d), 0d, ((J.N(J.C(RR_92)) - 0.5d) * 0.4d)));
double h_126 = (0.6d + (J.N(J.C(RR_92)) * 1.2d));
_ = J.M(m4_100, N.compose, ref S[192], J.M(v3_17, N.set, ref S[193], (J.Xn(p_122, ref S[194]) + ((J.N(J.C(RR_92)) - 0.5d) * 1.5d)), (J.Yn(p_122, ref S[195]) - 0.1d), (J.Zn(p_122, ref S[196]) + ((J.N(J.C(RR_92)) - 0.5d) * 1.5d))), q_101, J.M(sc_102, N.set, ref S[197], 1d, h_126, 1d));
_ = J.M(weed_97, N.setMatrixAt, ref S[198], nw_104++, m4_100);
} } }
} else if (((J.N(k_124) < 0.45d) && (ns_103 < 80d))) { _ = J.M(q_101, N.setFromEuler, ref S[199], (Val)new Three.Euler((Math.PI / 2d), (J.N(J.C(RR_92)) * 6d), 0d));
_ = J.M(m4_100, N.compose, ref S[200], J.M(v3_17, N.set, ref S[201], J.X(p_122, ref S[202]), (J.Yn(p_122, ref S[203]) + 0.15d), J.Z(p_122, ref S[204])), q_101, J.M(sc_102, N.setScalar, ref S[205], (0.7d + (J.N(J.C(RR_92)) * 0.8d))));
_ = J.M(shellM_96, N.setMatrixAt, ref S[206], ns_103++, m4_100);
} else if (((J.N(k_124) < 0.75d) && (nr_105 < 40d))) { _ = J.M(q_101, N.setFromEuler, ref S[207], (Val)new Three.Euler(J.C(RR_92), (J.N(J.C(RR_92)) * 6d), J.C(RR_92)));
double r_127 = (0.5d + (J.N(J.C(RR_92)) * 1.3d));
_ = J.M(m4_100, N.compose, ref S[208], J.M(v3_17, N.set, ref S[209], J.X(p_122, ref S[210]), (J.Yn(p_122, ref S[211]) + (r_127 * 0.2d)), J.Z(p_122, ref S[212])), q_101, J.M(sc_102, N.set, ref S[213], r_127, (r_127 * 0.7d), r_127));
_ = J.M(stoneM_98, N.setMatrixAt, ref S[214], nr_105++, m4_100);
} else if (((nl_106 < 16d) && (hy_123 > J.N(J.Get(M_world.TSEA_71, N.low, ref S[216]))))) { _ = J.M(q_101, N.setFromEuler, ref S[217], (Val)new Three.Euler(0d, (J.N(J.C(RR_92)) * 6d), (Math.PI / 2d)));
_ = J.M(m4_100, N.compose, ref S[218], J.M(v3_17, N.set, ref S[219], J.X(p_122, ref S[220]), (J.Yn(p_122, ref S[221]) + 0.2d), J.Z(p_122, ref S[222])), q_101, J.M(sc_102, N.setScalar, ref S[223], (0.8d + (J.N(J.C(RR_92)) * 0.5d))));
_ = J.M(logM_99, N.setMatrixAt, ref S[224], nl_106++, m4_100);
}



} } }
_ = J.Set(shellM_96, N.count, ref S[225], ns_103);
_ = J.Set(weed_97, N.count, ref S[226], nw_104);
_ = J.Set(stoneM_98, N.count, ref S[227], nr_105);
_ = J.Set(logM_99, N.count, ref S[228], nl_106);
{ Arr t28 = J.It(J.A(shellM_96, weed_97, stoneM_98, logM_99)); for (int it28 = 0; it28 < t28.n; it28++) { Val im_128 = t28.a[it28];
{ _ = J.Set(im_128, N.castShadow, ref S[229], true);
_ = lv_40(im_128);
} } }
}
{ Arr t29 = J.It(M_world.TBARS_70); for (int it29 = 0; it29 < t29.n; it29++) { Val b_129 = t29.a[it29];
{ { double k_130 = 1d;
for (; (k_130 < J.Len(b_129)); k_130++) { { _ = J.M(J.Get(G_31, N.motes, ref S[230]), N.add, ref S[231], M_world.P_147((Val)("tide"), (J.N(J.Add(J.At(J.At(b_129, (k_130 - 1d)), 0d), J.At(J.At(b_129, k_130), 0d))) / 2d), (J.N(J.Add(J.At(J.At(b_129, (k_130 - 1d)), 1d), J.At(J.At(b_129, k_130), 1d))) / 2d), 1.2d));
} } }
} } }
{ Arr t30 = (kept281 ??= J.It(J.A(J.A(0d, 30d), J.A(0d, 20d), J.A((-34d), 0d), J.A(34d, 4d), J.A((-24d), 26d), J.A(24d, 26d), J.A((-20d), (-26d)), J.A(20d, (-24d))))); for (int it30 = 0; it30 < t30.n; it30++) { Val lx_131 = J.At(t30.a[it30], 0d);
Val lz_132 = J.At(t30.a[it30], 1d);
{ _ = J.M(J.Get(G_31, N.motes, ref S[232]), N.add, ref S[233], M_world.P_147((Val)("tide"), J.N(lx_131), J.N(lz_132), 1.2d));
} } }
{ Arr t31 = J.It(J.Get(self, N.stumps, ref S[234])); for (int it31 = 0; it31 < t31.n; it31++) { Val st_133 = t31.a[it31];
{ _ = J.M(J.Get(G_31, N.motes, ref S[235]), N.add, ref S[236], J.M(J.M(J.Get(st_133, N.pos, ref S[237]), N.clone, ref S[238]), N.setY, ref S[239], J.Add(J.Add(J.Get(self, N.cy, ref S[240]), J.Get(M_world.TSEA_71, N.high, ref S[241])), (Val)(3.6d))));
} } }
{ Arr t32 = J.It(J.M(J.Get(self, N.rafts, ref S[242]), N.slice, ref S[243], 1d, 3d)); for (int it32 = 0; it32 < t32.n; it32++) { Val r_134 = t32.a[it32];
{ _ = J.M(J.Get(G_31, N.motes, ref S[244]), N.add, ref S[245], (Val)new Three.Vector3(J.X(J.Get(r_134, N.p, ref S[246]), ref S[247]), J.Add(J.Add(J.Get(self, N.cy, ref S[248]), J.Get(M_world.TSEA_71, N.high, ref S[249])), (Val)(2.2d)), J.Z(J.Get(r_134, N.p, ref S[250]), ref S[251])));
} } }
_ = J.M(self, N.hud, ref S[252]);
_ = J.Set(self, N.safe, ref S[253], Val.Null);
return default(Val);
}
public static Val Tide_25_hud(Val self) { Val bar_135 = J.M(Lib.g_document, N.createElement, ref S[254], "div");
_ = J.Set(J.Get(bar_135, N.style, ref S[256]), N.cssText, ref S[257], "position:absolute;left:0;top:10.5vh;display:none;align-items:center;gap:1vh;font:2.2vh sans-serif;color:#e0f6ff;text-shadow:0 1px 3px #000");
_ = J.Set(bar_135, N.innerHTML, ref S[258], "<span style=\"font-size:3vh\">&#8776;</span><div style=\"width:18vh;height:1.2vh;background:rgba(11,13,22,.75);overflow:hidden;border:.2vh solid rgba(241,228,194,.45)\"><div class=\"tfill\" style=\"height:100%;width:0;background:#4fa6d6\"></div></div><span class=\"tlab\"></span>");
_ = J.M((J.T(out Val t34, J.M(Lib.g_document, N.getElementById, ref S[259], "hud")) ? t34 : J.Get(Lib.g_document, N.body, ref S[260])), N.appendChild, ref S[261], bar_135);
_ = J.Set(self, N.bar, ref S[262], bar_135);
_ = J.Set(self, N.fill, ref S[264], J.M(bar_135, N.querySelector, ref S[263], ".tfill"));
_ = J.Set(self, N.lab, ref S[266], J.M(bar_135, N.querySelector, ref S[265], ".tlab"));
return default(Val);
}
public static Val Tide_25_restore(Val self) { Val T_136 = default(Val);
T_136 = J.Get(J.Get(J.Get(self, N.G, ref S[267]), N.state, ref S[268]), N.tide, ref S[269]);
_ = J.M(J.Get(self, N.shrines, ref S[270]), N.forEach, ref S[271], J.F2((_18, c_137, i_138) => { if (J.T(J.GetK(J.Get(T_136, N.shrines, ref S[272]), i_138))) { _ = J.M(self, N.sound, ref S[273], c_137, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[274]), N.setProgress, ref S[275], Lib.Min((J.T((J.NN(out Val t35, J.Get(J.Get(self, N.G, ref S[276]), N.deep, ref S[277])) ? J.Get(t35, N.due, ref S[278]) : default(Val))) ? 2d : 3d), J.Len(J.M(J.Get(T_136, N.shrines, ref S[279]), N.filter, ref S[280], Lib.g_Boolean))));
return default(Val);
}
public static Val Tide_25_interact(Val self, Val pl_139) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[281]), N.level, ref S[282]), (Val)("tide"))) { return Val.Null;
}
{ Arr t36 = J.It(J.Get(self, N.shrines, ref S[283])); for (int it36 = 0; it36 < t36.n; it36++) { Val c_140 = t36.a[it36];
{ if ((!J.T(J.Get(c_140, N.set, ref S[284])) && (J.N(J.M(J.Get(c_140, N.pos, ref S[287]), N.distanceTo, ref S[288], pl_139)) < 3.4d))) { return J.O(L12, "<span class=\"btn x\">X</span> Sound the conch", J.F0((_20) => J.M(self, N.sound, ref S[289], c_140, false)));
}
} } }
return Val.Null;
}
public static Val Tide_25_sound(Val self, Val c_141, Val quiet_142) { Val G_143 = J.Get(self, N.G, ref S[290]);
_ = J.Set(c_141, N.set, ref S[291], true);
_ = J.Set(J.Get(J.Get(c_141, N.glow, ref S[294]), N.material, ref S[295]), N.opacity, ref S[296], 0.7d);
_ = J.Set(J.Get(c_141, N.beacon, ref S[298]), N.visible, ref S[299], false);
_ = J.SetK(J.Get(J.Get(J.Get(G_143, N.state, ref S[304]), N.tide, ref S[305]), N.shrines, ref S[306]), J.Get(c_141, N.i, ref S[303]), 1d);
double n_144 = J.Len(J.M(J.Get(J.Get(J.Get(G_143, N.state, ref S[307]), N.tide, ref S[308]), N.shrines, ref S[309]), N.filter, ref S[310], Lib.g_Boolean));
Val ours_145 = (J.T(out Val t40, (Val)(!J.T(quiet_142))) ? (J.NN(out Val t41, J.Get(J.Get(self, N.G, ref S[311]), N.deep, ref S[312])) ? J.Get(t41, N.story, ref S[313]) : default(Val)) : t40);
_ = J.M(J.Get(self, N.heart, ref S[314]), N.setProgress, ref S[315], (J.T(ours_145) ? Lib.Min(2d, n_144) : n_144));
if (J.T(quiet_142)) { return default(Val);
}
_ = J.Set(c_141, N.t, ref S[316], 2.5d);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = M_input.rumble_8(0.6d, 0.5d, 400d);
_ = M_fx.burst_22(J.M(J.M(J.Get(c_141, N.pos, ref S[317]), N.clone, ref S[318]), N.setY, ref S[319], (J.Yn(J.Get(c_141, N.pos, ref S[320]), ref S[321]) + 1.8d)), J.O(L13, 70d, 10152191d, 7d, 1.3d, 0.5d));
if ((J.T(ours_145) && J.T(J.M(J.Get(G_143, N.deep, ref S[322]), N.sounded, ref S[323], n_144)))) { return default(Val);
}
if ((n_144 < 3d)) { _ = J.M(J.Get(G_143, N.ui, ref S[324]), N.banner, ref S[325], "the conch sounds", string.Concat(J.S(n_144), " of 3"), "The sea answers");
_ = J.M(J.Get(G_143, N.ui, ref S[326]), N.objective, ref S[327], string.Concat("Sound the three conch shrines of Tidewell &nbsp; ", J.S(n_144), " / 3"), 9d);
} else { _ = J.M(J.Get(G_143, N.ui, ref S[328]), N.banner, ref S[329], "all three sound", "The Tide Heart stirs", "Go to the heart on the dune");
_ = J.M(J.Get(G_143, N.ui, ref S[330]), N.objective, ref S[331], "Wake the Tide Heart", 14d);
}
_ = J.M(G_143, N.save, ref S[332]);
return default(Val);
}
public static Val Tide_25_targets(Val self, Val consider_146) { Val G_147 = J.Get(self, N.G, ref S[333]);
if ((!J.Eq(J.Get(G_147, N.level, ref S[334]), (Val)("tide")) || !J.Eq(J.Get(J.Get(G_147, N.spells, ref S[335]), N.kind, ref S[336]), (Val)("terra")))) { return default(Val);
}
Val pl_148 = J.Get(J.Get(G_147, N.player, ref S[337]), N.pos, ref S[338]);
{ Arr t42 = J.It(J.Get(self, N.stumps, ref S[339])); for (int it42 = 0; it42 < t42.n; it42++) { Val st_149 = t42.a[it42];
{ double d_150 = Lib.Hypot((J.Xn(J.Get(st_149, N.pos, ref S[340]), ref S[341]) - J.Xn(pl_148, ref S[342])), (J.Zn(J.Get(st_149, N.pos, ref S[343]), ref S[344]) - J.Zn(pl_148, ref S[345])));
if ((d_150 > 2d)) { _ = J.C(consider_146, J.Get(st_149, N.pos, ref S[346]), 0.6d);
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
public static Val Tide_25_get_seaY(Val self) { return J.Add(J.Get(self, N.cy, ref S[347]), J.Get(self, N.level, ref S[348]));
}
public static Val Tide_25_tideK(Val self, Val t_151) { Val T_152 = TIDE_T_18;
double u_153 = (J.N(t_151) % J.N(PERIOD_19));
if ((u_153 < J.N(J.Get(T_152, N.low, ref S[350])))) { return (Val)(0d);
}
if ((u_153 < J.N(J.Add(J.Get(T_152, N.low, ref S[353]), J.Get(T_152, N.rise, ref S[354]))))) { return (Val)(sstep_24(0d, 1d, ((u_153 - J.N(J.Get(T_152, N.low, ref S[355]))) / J.Gn(T_152, N.rise, ref S[356]))));
}
if ((u_153 < J.N(J.Add(J.Add(J.Get(T_152, N.low, ref S[360]), J.Get(T_152, N.rise, ref S[361])), J.Get(T_152, N.high, ref S[362]))))) { return (Val)(1d);
}
return (Val)((1d - sstep_24(0d, 1d, ((((u_153 - J.N(J.Get(T_152, N.low, ref S[363]))) - J.Gn(T_152, N.rise, ref S[364])) - J.N(J.Get(T_152, N.high, ref S[365]))) / J.N(J.Get(T_152, N.fall, ref S[366]))))));
}
public static Val Tide_25_update(Val self, Val dt_154) { Val G_155 = default(Val);
G_155 = J.Get(self, N.G, ref S[367]);
Val pl_156 = J.Get(G_155, N.player, ref S[368]);
bool here_157 = J.Eq(J.Get(G_155, N.level, ref S[369]), (Val)("tide"));
_ = J.M(J.Get(self, N.heart, ref S[370]), N.update, ref S[371], dt_154, G_155);
if (!here_157) { _ = J.Set(J.Get(J.Get(self, N.bar, ref S[374]), N.style, ref S[375]), N.display, ref S[376], "none");
return default(Val);
}
bool out_158 = !!J.T((J.NN(out Val t44, J.Get(G_155, N.deep, ref S[377])) ? J.Get(t44, N.low, ref S[378]) : default(Val)));
double u_159 = (out_158 ? 0d : (J.N(J.Get(G_155, N.time, ref S[379])) % J.N(PERIOD_19)));
Val T_160 = TIDE_T_18;
double k_161 = (out_158 ? 0d : J.N(J.M(self, N.tideK, ref S[380], J.Get(G_155, N.time, ref S[381]))));
Val was_162 = J.Get(self, N.phase, ref S[382]);
_ = J.Set(self, N.phase, ref S[395], ((u_159 < J.N(J.Get(T_160, N.low, ref S[384]))) ? "low" : ((u_159 < J.N(J.Add(J.Get(T_160, N.low, ref S[387]), J.Get(T_160, N.rise, ref S[388])))) ? "rising" : ((u_159 < J.N(J.Add(J.Add(J.Get(T_160, N.low, ref S[392]), J.Get(T_160, N.rise, ref S[393])), J.Get(T_160, N.high, ref S[394])))) ? "high" : "falling"))));
_ = J.Set(self, N.level, ref S[399], J.Add(J.Get(M_world.TSEA_71, N.low, ref S[396]), (Val)(((J.N(J.Get(M_world.TSEA_71, N.high, ref S[397])) - J.N(J.Get(M_world.TSEA_71, N.low, ref S[398]))) * k_161))));
Val sy_163 = J.Get(self, N.seaY, ref S[400]);
_ = J.Set(J.Get(J.Get(self, N.sea, ref S[404]), N.position, ref S[405]), N.y, ref S[406], J.Add(sy_163, (Val)((Lib.Sin((J.N(J.Get(G_155, N.time, ref S[403])) * 0.9d)) * 0.04d))));
_ = J.Set(J.Get(J.Get(self, N.bar, ref S[409]), N.style, ref S[410]), N.display, ref S[411], "flex");
_ = J.Set(J.Get(J.Get(self, N.fill, ref S[415]), N.style, ref S[416]), N.width, ref S[417], string.Concat(J.S(J.M((Val)((k_161 * 100d)), N.toFixed, ref S[414], 1d)), "%"));
_ = J.Set(J.Get(self, N.lab, ref S[420]), N.textContent, ref S[421], J.GetK(J.O(L14, "low tide", "rising", "high tide", "ebbing"), J.Get(self, N.phase, ref S[419])));
if ((!J.Eq(was_162, J.Get(self, N.phase, ref S[422])) && (J.Eq(J.Get(self, N.phase, ref S[423]), (Val)("rising")) || J.Eq(J.Get(self, N.phase, ref S[424]), (Val)("falling"))))) { _ = M_audio.sfx_20((Val)("splash"), default(Val));
if (J.Eq(J.Get(self, N.phase, ref S[425]), (Val)("rising"))) { _ = J.M(G_155, N.hintOnce, ref S[426], "tide-turn", "The tide is turning. The sandbars will drown soon: get to high ground.", 7d);
}
}
{ Arr t49 = J.It(J.Get(self, N.rafts, ref S[427])); for (int it49 = 0; it49 < t49.n; it49++) { Val r_166 = t49.a[it49];
{ Val p_167 = J.Get(r_166, N.p, ref S[428]);
Val before_168 = J.Get(p_167, N.top, ref S[429]);
_ = J.Set(p_167, N.top, ref S[431], (Lib.Max(J.N(sy_163), J.N(J.Get(r_166, N.bed, ref S[430]))) + 0.35d));
_ = J.Set(p_167, N.bottom, ref S[433], (J.N(J.Get(p_167, N.top, ref S[432])) - 0.7d));
_ = J.Set(p_167, N.vy, ref S[435], (J.T(out double t50, ((J.N(J.Get(p_167, N.top, ref S[434])) - J.N(before_168)) / Lib.Max(J.N(dt_154), 0.0001d))) ? t50 : 0.000001d));
_ = J.M(J.Get(J.Get(r_166, N.mesh, ref S[436]), N.position, ref S[437]), N.set, ref S[438], J.X(p_167, ref S[439]), (J.N(J.Get(p_167, N.top, ref S[440])) - 0.3d), J.Z(p_167, ref S[441]));
_ = J.Set(J.Get(J.Get(r_166, N.mesh, ref S[448]), N.rotation, ref S[449]), N.x, ref S[450], (Lib.Sin(((J.N(J.Get(G_155, N.time, ref S[444])) * 1.2d) + J.Xn(p_167, ref S[445]))) * (J.Gt(sy_163, J.Get(r_166, N.bed, ref S[447])) ? 0.04d : 0d)));
} } }
{ Arr t52 = J.It(J.Get(self, N.stumps, ref S[451])); for (int it52 = 0; it52 < t52.n; it52++) { Val st_169 = t52.a[it52];
{ _ = J.Set(J.Get(J.Get(st_169, N.gl, ref S[457]), N.material, ref S[458]), N.opacity, ref S[459], (0.35d + (0.2d * Lib.Sin(((J.N(J.Get(G_155, N.time, ref S[454])) * 2d) + J.Xn(J.Get(st_169, N.pos, ref S[455]), ref S[456]))))));
} } }
{ Arr t54 = J.It(J.Get(self, N.shrines, ref S[460])); for (int it54 = 0; it54 < t54.n; it54++) { Val c_170 = t54.a[it54];
{ _ = J.M(J.Get(J.Get(c_170, N.beacon, ref S[461]), N.scale, ref S[462]), N.setScalar, ref S[463], (2.2d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(G_155, N.time, ref S[464])) * 3d)), J.Get(c_170, N.i, ref S[465])))) * 0.3d)));
if ((J.N(J.Get(c_170, N.t, ref S[467])) > 0d)) { _ = J.Set(c_170, N.t, ref S[469], (J.N(J.Get(c_170, N.t, ref S[468])) - J.N(dt_154)));
_ = J.Set(J.Tmp(out Val t55, J.Get(J.Get(c_170, N.conch, ref S[470]), N.rotation, ref S[471])), N.y, ref S[473], (J.Yn(t55, ref S[472]) + (J.N(dt_154) * 6d)));
}
} } }
{ Arr t56 = J.It(J.Get(J.Get(self, N.gulls, ref S[474]), N.children, ref S[475])); for (int it56 = 0; it56 < t56.n; it56++) { Val b_171 = t56.a[it56];
{ Val d_172 = default(Val);
d_172 = J.Get(b_171, N.userData, ref S[476]);
_ = J.Set(d_172, N.a, ref S[479], J.Add(J.Get(d_172, N.a, ref S[477]), (Val)((J.N(dt_154) * J.N(J.Get(d_172, N.sp, ref S[478]))))));
_ = J.M(J.Get(b_171, N.position, ref S[480]), N.set, ref S[481], (Lib.Cos(J.N(J.Get(d_172, N.a, ref S[482]))) * J.Gn(d_172, N.r, ref S[483])), (J.Yn(d_172, ref S[484]) + (Lib.Sin((J.N(J.Get(d_172, N.a, ref S[485])) * 2d)) * 1.5d)), (Lib.Sin(J.N(J.Get(d_172, N.a, ref S[486]))) * J.Gn(d_172, N.r, ref S[487])));
_ = J.Set(J.Get(b_171, N.rotation, ref S[490]), N.y, ref S[491], (-J.N(J.Get(d_172, N.a, ref S[489]))));
_ = J.M(J.Get(b_171, N.children, ref S[492]), N.forEach, ref S[493], J.F2((_30, w_173, j_174) => { _ = J.Set(J.Get(w_173, N.rotation, ref S[497]), N.z, ref S[498], ((J.T(j_174) ? 1d : (-1d)) * (0.35d + (Lib.Sin(((J.N(J.Get(G_155, N.time, ref S[495])) * 5d) + J.Gn(d_172, N.r, ref S[496]))) * 0.3d))));
return default(Val);
}));
} } }
Val p_164 = J.Get(pl_156, N.pos, ref S[499]);
Val busy_165 = (J.T(out Val t59, (J.T(out Val t60, J.Get(G_155, N.cut, ref S[500])) ? t60 : J.Get(J.Get(G_155, N.voyage, ref S[501]), N.travel, ref S[502]))) ? t59 : J.Get(pl_156, N.frozen, ref S[503]));
if (((J.T(J.Get(pl_156, N.grounded, ref S[504])) && !J.T(J.Get(pl_156, N.standingOn, ref S[505]))) && (J.Yn(p_164, ref S[509]) > J.N(J.Add(J.Add(J.Get(self, N.cy, ref S[510]), J.Get(M_world.TSEA_71, N.high, ref S[511])), (Val)(0.3d)))))) { _ = J.M(J.Set(self, N.safe, ref S[513], (J.T(out Val t61, J.Get(self, N.safe, ref S[512])) ? t61 : (Val)new Three.Vector3())), N.copy, ref S[514], p_164);
}
if (((!J.T(busy_165) && (J.Yn(p_164, ref S[516]) < (J.N(sy_163) - DEEP_20))) && (Lib.Hypot((J.Xn(p_164, ref S[525]) - J.Gn(J.Get(self, N.isl, ref S[526]), N.cx, ref S[527])), (J.Zn(p_164, ref S[528]) - J.N(J.Get(J.Get(self, N.isl, ref S[529]), N.cz, ref S[530])))) < (36.5d * J.N(J.Get(J.Get(self, N.isl, ref S[531]), N.S, ref S[532])))))) { _ = J.M(self, N.sweep, ref S[533]);
} else if ((((!J.T(busy_165) && J.T(J.Get(pl_156, N.grounded, ref S[534]))) && (J.Yn(p_164, ref S[536]) < (J.N(sy_163) - 0.2d))) && (Lib.Random() < (J.N(dt_154) * 4d)))) { _ = M_fx.burst_22(J.M(v3_17, N.set, ref S[537], J.X(p_164, ref S[538]), sy_163, J.Z(p_164, ref S[539])), J.O(L15, 4d, 14677247d, 2d, 0.5d, 0.3d, true));
}

return default(Val);
}
public static Val Tide_25_sweep(Val self) { Val G_175 = J.Get(self, N.G, ref S[540]);
Val pl_176 = J.Get(G_175, N.player, ref S[541]);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(v3_17, N.set, ref S[542], J.X(J.Get(pl_176, N.pos, ref S[543]), ref S[544]), J.Get(self, N.seaY, ref S[545]), J.Z(J.Get(pl_176, N.pos, ref S[546]), ref S[547])), J.O(L16, 36d, 14677247d, 6d, 0.9d, 0.55d, 3d));
Val dest_177 = (J.T(out Val t62, J.Get(self, N.safe, ref S[548])) ? t62 : M_world.P_147((Val)("tide"), 0d, 34d, 0.5d));
_ = J.M(pl_176, N.teleport, ref S[549], J.M(J.M(dest_177, N.clone, ref S[550]), N.setY, ref S[551], (J.Yn(dest_177, ref S[552]) + 0.3d)));
_ = J.M(J.Get(pl_176, N.vel, ref S[553]), N.set, ref S[554], 0d, 0d, 0d);
_ = J.Set(pl_176, N.iframes, ref S[555], 1d);
_ = J.M(J.Get(G_175, N.ui, ref S[556]), N.flash, ref S[557], 0.4d, "#cfefff");
_ = J.M(G_175, N.snapCamera, ref S[558]);
_ = J.M(G_175, N.hintOnce, ref S[559], "tide-sweep", "The deep water swept you back to the shore. Watch the tide: the sandbars only show at low water.", 8d);
return default(Val);
}
public static Val rngf_23(double seed_26) { return Lib.Quick_dice(seed_26);
}
public static double sstep_24(double a_27, double b_28, double x_29) { double t_30 = Lib.Min(1d, Lib.Max(0d, ((x_29 - a_27) / (b_28 - a_27))));
return ((t_30 * t_30) * (3d - (2d * t_30)));
}
}
}

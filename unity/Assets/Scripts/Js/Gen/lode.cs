// Written by unity/tools/translate from src/lode.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_lode {
static readonly Site[] S = new Site[1764];
static readonly Lit L0 = new Lit(N.PULL_R, N.PUSH);
static readonly Lit L1 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite, N.blending);
static readonly Lit L2 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L3 = new Lit(N.x, N.z);
static readonly Lit L4 = new Lit(N.color, N.transparent, N.opacity);
static readonly Lit L5 = new Lit(N.i, N.pos, N.top, N.mark, N.r, N.down);
static readonly Lit L6 = new Lit(N.h, N.dock, N.hot, N.bowl);
static readonly Lit L7 = new Lit(N.h, N.dock);
static readonly Lit L8 = new Lit(N.h);
static readonly Lit L9 = new Lit(N.A, N.B, N.C);
static readonly Lit L10 = new Lit(N.held);
static readonly Lit L11 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L12 = new Lit(N.h, N.hot, N.bowl);
static readonly Lit L13 = new Lit(N.D0, N.B1, N.B2, N.N_);
static readonly Lit L14 = new Lit(N.socket, N.h, N.hot, N.bowl);
static readonly Lit L15 = new Lit(N.socket, N.h);
static readonly Lit L16 = new Lit(N.h, N.hot);
static readonly Lit L17 = new Lit(N.i, N.pos, N.lamp);
static readonly Lit L18 = new Lit(N.H, N.chests, N.at);
static readonly Lit L19 = new Lit(N.key, N.pos, N.y0, N.y1, N.r, N.dock, N.hot, N.init, N.held, N.g, N.socket);
static readonly Lit L20 = new Lit(N.color);
static readonly Lit L21 = new Lit(N.key, N.kind, N.crate, N.pos, N.vel, N.half, N.hh, N.g, N.held, N.home, N.homeMag, N.moving, N.idleT, N.only);
static readonly Lit L22 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.iron);
static readonly Lit L23 = new Lit(N.key, N.pillar, N.pos, N.y0, N.y1, N.r, N.dock);
static readonly Lit L24 = new Lit(N.x, N.y, N.z);
static readonly Lit L25 = new Lit(N.color, N.life, N.size);
static readonly Lit L26 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L27 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L28 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
public static double PULL_R_19;
public static double PULL_A_20;
public static double VMAX_21;
public static double BRAKE_22;
public static double FRIC_23;
public static double DRAG_24;
public static double PUSH_25;
public static double REST_26;
public static double GATE_H_27;
public static double WALL_H_28;
public static Val LODE_R_29;
public static Val v3_30;
public static Val v4_31;
public static Val v5_32;
public static readonly Cls Lode_33 = new Cls("Lode");
static Arr kept104;
static Arr kept105;
static Arr kept106;
static Arr kept107;
static Arr kept108;
static Arr kept109;
static Arr kept110;
static Arr kept111;
static Arr kept112;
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
PULL_R_19 = 16d;
PULL_A_20 = 16d;
VMAX_21 = 9d;
BRAKE_22 = 7d;
FRIC_23 = 7d;
DRAG_24 = 0.45d;
PUSH_25 = 7.5d;
REST_26 = 0.5d;
GATE_H_27 = 6.2d;
WALL_H_28 = 7d;
LODE_R_29 = J.O(L0, PULL_R_19, PUSH_25);
v3_30 = (Val)new Three.Vector3();
v4_31 = (Val)new Three.Vector3();
v5_32 = (Val)new Three.Vector3();
Lode_33.Setup(default(Val));
Lode_33.ctor = (Fn)J.F1(Lode_33_ctor).o;
Lode_33.Method(N.hobbSetup, J.F1(Lode_33_hobbSetup));
Lode_33.Method(N.clear, J.F2(Lode_33_clear));
Lode_33.Method(N.mag, J.F3(Lode_33_mag));
Lode_33.Method(N.look, J.F1(Lode_33_look));
Lode_33.Method(N.pullPt, J.F3(Lode_33_pullPt));
Lode_33.Method(N.aimPt, J.F1(Lode_33_aimPt));
Lode_33.Method(N.iron, J.F4(Lode_33_iron));
Lode_33.Method(N.place, J.F1(Lode_33_place));
Lode_33.Method(N.rider, J.F0(Lode_33_rider));
Lode_33.Method(N.actives, J.F0(Lode_33_actives));
Lode_33.Method(N.targetFor, J.F2(Lode_33_targetFor));
Lode_33.Method(N.goalFor, J.F3(Lode_33_goalFor));
Lode_33.Method(N.stepIron, J.F3(Lode_33_stepIron));
Lode_33.Method(N.home, J.F1(Lode_33_home));
Lode_33.Method(N.here, J.F0(Lode_33_here));
Lode_33.Method(N.heat, J.F1(Lode_33_heat));
Lode_33.Method(N.quench, J.F1(Lode_33_quench));
Lode_33.Method(N.hitMag, J.F3(Lode_33_hitMag));
Lode_33.Method(N.pillarHit, J.F3(Lode_33_pillarHit));
Lode_33.Method(N.fireAt, J.F2(Lode_33_fireAt));
Lode_33.Method(N.waterAt, J.F2(Lode_33_waterAt));
Lode_33.Method(N.gust, J.F2(Lode_33_gust));
Lode_33.Method(N.terraAt, J.F0(Lode_33_terraAt));
Lode_33.Method(N.targets, J.F3(Lode_33_targets));
Lode_33.Method(N.solidHit, J.F1(Lode_33_solidHit));
Lode_33.Method(N.pound, J.F0(Lode_33_pound));
Lode_33.Method(N.interact, J.F0(Lode_33_interact));
Lode_33.Method(N.lights, J.F0(Lode_33_lights));
Lode_33.Method(N.lightLamp, J.F1(Lode_33_lightLamp));
Lode_33.Method(N.restore, J.F0(Lode_33_restore));
Lode_33.Method(N.inFlight, J.F0(Lode_33_inFlight));
Lode_33.Method(N.pillarPull, J.F0(Lode_33_pillarPull));
Lode_33.Method(N.platePressed, J.F1(Lode_33_platePressed));
Lode_33.Method(N.inCourt, J.F1(Lode_33_inCourt));
Lode_33.Method(N.update, J.F1(Lode_33_update));
return default(Val);
}
public static Val Lode_33_ctor(Val self, Val G_35) { Val s_36 = default(Val);
Val Sc_40 = default(Val);
Val lv_42 = default(Val);
Val gy_44 = default(Val);
Val W_45 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_35);
s_36 = J.Get(G_35, N.scene, ref S[1]);
Val st_37 = J.Get(G_35, N.state, ref S[2]);
_ = J.Set(st_37, N.lode, ref S[4], (J.T(out Val t1, J.Get(st_37, N.lode, ref S[3])) ? t1 : (Val)J.O0()));
Val S_38 = J.Get(st_37, N.lode, ref S[5]);
_ = J.Set(S_38, N.lamps, ref S[7], (J.T(out Val t2, J.Get(S_38, N.lamps, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(self, N.t, ref S[8], 0d);
_ = J.Set(self, N.lamps, ref S[9], J.A());
_ = J.Set(self, N.mags, ref S[10], J.A());
_ = J.Set(self, N.irons, ref S[11], J.A());
_ = J.Set(self, N.rings, ref S[12], J.A());
_ = J.Set(self, N.decks, ref S[13], J.A());
Val isl_39 = J.Set(self, N.isl, ref S[16], J.M(M_world.ISLANDS_116, N.find, ref S[14], J.F1((_2, i_50) => (Val)(J.Eq(J.Get(i_50, N.id, ref S[15]), (Val)("lode"))))));
Sc_40 = J.Get(isl_39, N.S, ref S[17]);
Val NI_41 = J.M(M_world.ISLANDS_116, N.find, ref S[18], J.F1((_3, i_51) => (Val)(J.Eq(J.Get(i_51, N.id, ref S[19]), (Val)("lodeN")))));
lv_42 = J.Set(self, N.lv, ref S[24], J.F1((_4, o_52) => { _ = J.Set(J.Get(o_52, N.userData, ref S[21]), N.level, ref S[22], "lode");
_ = J.M(s_36, N.add, ref S[23], o_52);
return o_52;
}));
Val L_43(double c_53, Val p5_1) { Val o_54 = J.Def(p5_1) ? p5_1 : (Val)J.O0();
return M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, c_53).Put(N.flatShading, true).Spread(o_54))); }
_ = J.Set(self, N.slateM, ref S[25], L_43(4870754d, default(Val)));
_ = J.Set(self, N.darkM, ref S[26], L_43(3027776d, default(Val)));
_ = J.Set(self, N.ironM, ref S[27], L_43(6712440d, default(Val)));
_ = J.Set(self, N.rustM, ref S[28], L_43(9068108d, default(Val)));
_ = J.Set(self, N.brassM, ref S[29], L_43(13148240d, default(Val)));
_ = J.Set(self, N.woodM, ref S[30], L_43(6965810d, default(Val)));
_ = J.Set(self, N.stoneM, ref S[31], L_43(9079440d, default(Val)));
gy_44 = J.Set(self, N.gy, ref S[45], J.F3((_6, x_55, z_56, p6_2) => { Val y_57 = J.Def(p6_2) ? p6_2 : (Val)((J.Yn(M_world.LODE_52, ref S[32]) + 30d));
Val g_58 = (Val)(M_world.groundAt_132(J.N(x_55), J.N(z_56), J.N(y_57)));
{ Arr t4 = J.It(J.Get(self, N.decks, ref S[33])); for (int it4 = 0; it4 < t4.n; it4++) { Val d_59 = t4.a[it4];
{ if (((J.Le(J.Get(d_59, N.top, ref S[35]), J.Add(y_57, (Val)(0.5d))) && J.Gt(J.Get(d_59, N.top, ref S[37]), g_58)) && (Lib.Hypot((J.N(x_55) - J.Xn(d_59, ref S[41])), (J.N(z_56) - J.Zn(d_59, ref S[42]))) < J.Gn(d_59, N.r, ref S[43])))) { _ = (g_58 = J.Get(d_59, N.top, ref S[44]));
}
} } }
return g_58;
}));
W_45 = J.Set(self, N.W, ref S[51], J.F2((_7, dx_60, dz_61) => { Val p_62 = (Val)new Three.Vector3(J.Add(J.X(M_world.LODE_52, ref S[46]), dx_60), 0d, J.Add(J.Z(M_world.LODE_52, ref S[47]), dz_61));
_ = J.Set(p_62, N.y, ref S[50], J.C(gy_44, J.X(p_62, ref S[48]), J.Z(p_62, ref S[49])));
return p_62;
}));
Val Lp_46(double lx_63, double lz_64) => J.C(W_45, (lx_63 * J.N(Sc_40)), (lz_64 * J.N(Sc_40)));
Val edge_47(Val from_65, double dx_66, double dz_67, double yRef_68) { Val last_69 = J.M(from_65, N.clone, ref S[52]);
{ double k_70 = 0d;
for (; (k_70 < 200d); k_70++) { { double x_71 = (J.Xn(from_65, ref S[53]) + ((dx_66 * k_70) * 0.5d));
double z_72 = (J.Zn(from_65, ref S[54]) + ((dz_67 * k_70) * 0.5d));
double y_73 = M_world.groundAt_132(x_71, z_72, yRef_68);
if (((y_73 == (-double.PositiveInfinity)) || (y_73 < (yRef_68 - 12d)))) { break;
}
_ = (last_69 = (Val)new Three.Vector3(x_71, y_73, z_72));
} } }
return last_69;
}
_ = J.Set(self, N.stoneGeo, ref S[55], (Val)new Three.CylinderGeometry(0.62d, 0.85d, 1d, 6d));
_ = J.Set(self, N.veinGeo, ref S[56], (Val)new Three.BoxGeometry(0.16d, 1d, 0.16d));
_ = J.Set(self, N.ringGeo, ref S[58], J.M((Val)new Three.RingGeometry((PULL_R_19 - 0.22d), PULL_R_19, 72d), N.rotateX, ref S[57], ((-Math.PI) / 2d)));
_ = J.Set(self, N.ringM, ref S[59], (Val)new Three.MeshBasicMaterial(J.O(L1, 8041727d, true, 0d, false, Three.AdditiveBlending)));
{ Val K_74 = default(Val);
double h_75 = default(double);
double y0_76 = default(double);
Val wallM_77 = default(Val);
Val capM_78 = default(Val);
K_74 = J.Set(self, N.court, ref S[64], Lp_46(J.Xn(J.Get(M_world.LD_95, N.court, ref S[60]), ref S[61]), J.Zn(J.Get(M_world.LD_95, N.court, ref S[62]), ref S[63])));
h_75 = (J.Gn(J.Get(M_world.LD_95, N.court, ref S[65]), N.half, ref S[66]) * J.N(Sc_40));
y0_76 = J.Yn(K_74, ref S[67]);
_ = J.Set(self, N.courtH, ref S[68], h_75);
wallM_77 = L_43(5922928d, default(Val));
capM_78 = L_43(4080722d, default(Val));
Val wall_79(double x0_90, double z0_91, double x1_92, double z1_93) { double len_94 = Lib.Hypot((x1_92 - x0_90), (z1_93 - z0_91));
Val m_95 = J.C(lv_42, (Val)new Three.Mesh((Val)new Three.BoxGeometry(len_94, WALL_H_28, 1.3d), wallM_77));
_ = J.M(J.Get(m_95, N.position, ref S[69]), N.set, ref S[70], ((x0_90 + x1_92) / 2d), ((y0_76 + (WALL_H_28 / 2d)) - 0.4d), ((z0_91 + z1_93) / 2d));
_ = J.Set(J.Get(m_95, N.rotation, ref S[72]), N.y, ref S[73], (-Lib.Atan2((z1_93 - z0_91), (x1_92 - x0_90))));
_ = J.Set(m_95, N.castShadow, ref S[75], J.Set(m_95, N.receiveShadow, ref S[74], true));
Val c_96 = J.C(lv_42, (Val)new Three.Mesh((Val)new Three.BoxGeometry((len_94 + 0.4d), 0.4d, 1.7d), capM_78));
_ = J.M(J.Get(c_96, N.position, ref S[76]), N.set, ref S[77], J.X(J.Get(m_95, N.position, ref S[78]), ref S[79]), ((y0_76 + WALL_H_28) - 0.2d), J.Z(J.Get(m_95, N.position, ref S[80]), ref S[81]));
_ = J.Set(J.Get(c_96, N.rotation, ref S[85]), N.y, ref S[86], J.Y(J.Get(m_95, N.rotation, ref S[83]), ref S[84]));
double n_97 = Math.Ceiling((len_94 / 1.1d));
{ double k_98 = 0d;
for (; (k_98 <= n_97); k_98++) { { double t_99 = (k_98 / n_97);
_ = J.M(M_world.colliders_141, N.push, ref S[87], J.O(L2, (x0_90 + ((x1_92 - x0_90) * t_99)), (z0_91 + ((z1_93 - z0_91) * t_99)), 0.75d, (y0_76 + WALL_H_28)));
} } }
return default(Val);
}
double xw_80 = (J.Xn(K_74, ref S[88]) - h_75);
double xe_81 = (J.Xn(K_74, ref S[89]) + h_75);
double zn_82 = (J.Zn(K_74, ref S[90]) - h_75);
double zs_83 = (J.Zn(K_74, ref S[91]) + h_75);
double gw_84 = 3.2d;
_ = wall_79(xw_80, zn_82, xe_81, zn_82);
_ = wall_79(xe_81, zn_82, xe_81, zs_83);
_ = wall_79(xe_81, zs_83, xw_80, zs_83);
_ = wall_79(xw_80, zs_83, xw_80, (J.Zn(K_74, ref S[92]) + gw_84));
_ = wall_79(xw_80, (J.Zn(K_74, ref S[93]) - gw_84), xw_80, zn_82);
{ Arr t7 = (kept104 ??= J.It(J.A((-1d), 1d))); for (int it7 = 0; it7 < t7.n; it7++) { Val sz_100 = t7.a[it7];
{ Val t_101 = J.C(lv_42, (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.4d, (WALL_H_28 + 2d), 2.4d), capM_78));
_ = J.M(J.Get(t_101, N.position, ref S[94]), N.set, ref S[95], xw_80, ((y0_76 + ((WALL_H_28 + 2d) / 2d)) - 0.4d), (J.Zn(K_74, ref S[96]) + (J.N(sz_100) * (gw_84 + 0.6d))));
_ = J.Set(t_101, N.castShadow, ref S[97], true);
_ = J.M(M_world.colliders_141, N.push, ref S[98], J.O(L2, xw_80, (J.Zn(K_74, ref S[99]) + (J.N(sz_100) * (gw_84 + 0.6d))), 1.4d, ((y0_76 + WALL_H_28) + 2d)));
} } }
Val lin_85 = J.C(lv_42, (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, 1.4d, ((gw_84 * 2d) + 3d)), capM_78));
_ = J.M(J.Get(lin_85, N.position, ref S[100]), N.set, ref S[101], xw_80, ((y0_76 + WALL_H_28) + 0.6d), J.Z(K_74, ref S[102]));
Val pc_86 = J.Set(self, N.portcullis, ref S[103], J.C(lv_42, (Val)new Three.Group()));
_ = J.M(J.Get(pc_86, N.position, ref S[104]), N.set, ref S[105], xw_80, y0_76, J.Z(K_74, ref S[106]));
{ double k_102 = (-3d);
for (; (k_102 <= 3d); k_102++) { { Val b_103 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.22d, GATE_H_27, 0.22d), J.Get(self, N.ironM, ref S[107]));
_ = J.M(J.Get(b_103, N.position, ref S[108]), N.set, ref S[109], 0d, (GATE_H_27 / 2d), (k_102 * 0.95d));
_ = J.M(pc_86, N.add, ref S[110], b_103);
Val sp_104 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.16d, 0.5d, 4d), J.Get(self, N.ironM, ref S[111]));
_ = J.M(J.Get(sp_104, N.position, ref S[112]), N.set, ref S[113], 0d, (-0.2d), (k_102 * 0.95d));
_ = J.Set(J.Get(sp_104, N.rotation, ref S[115]), N.x, ref S[116], Math.PI);
_ = J.M(pc_86, N.add, ref S[117], sp_104);
} } }
{ Arr t9 = (kept105 ??= J.It(J.A(1.2d, 3d, 4.8d))); for (int it9 = 0; it9 < t9.n; it9++) { Val y_105 = t9.a[it9];
{ Val b_106 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.2d, 0.2d, (gw_84 * 2d)), J.Get(self, N.ironM, ref S[118]));
_ = J.Set(J.Get(b_106, N.position, ref S[120]), N.y, ref S[121], y_105);
_ = J.M(pc_86, N.add, ref S[122], b_106);
} } }
_ = J.Set(self, N.gateCols, ref S[123], J.A());
{ double k_107 = (-3d);
for (; (k_107 <= 3d); k_107++) { { Val c_108 = J.O(L2, xw_80, (J.Zn(K_74, ref S[124]) + (k_107 * 0.95d)), 0.6d, (y0_76 + GATE_H_27));
_ = J.M(M_world.colliders_141, N.push, ref S[125], c_108);
_ = J.M(J.Get(self, N.gateCols, ref S[126]), N.push, ref S[127], c_108);
} } }
_ = J.Set(self, N.gateK, ref S[128], 0d);
_ = J.Set(self, N.gate, ref S[130], J.O(L3, xw_80, J.Z(K_74, ref S[129])));
_ = J.Set(self, N.plates, ref S[152], J.M(J.A((-1d), 1d), N.map, ref S[131], J.F2((_11, sz_109, i_110) => { Val p_111 = J.C(W_45, (((J.Xn(K_74, ref S[132]) - h_75) - 4.4d) - J.Xn(M_world.LODE_52, ref S[133])), ((J.Zn(K_74, ref S[134]) + (J.N(sz_109) * 6d)) - J.Zn(M_world.LODE_52, ref S[135])));
Val g_112 = J.C(lv_42, (Val)new Three.Group());
_ = J.M(J.Get(g_112, N.position, ref S[136]), N.copy, ref S[137], p_111);
Val ring_113 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.9d, 2d, 0.2d, 16d), capM_78);
_ = J.Set(J.Get(ring_113, N.position, ref S[139]), N.y, ref S[140], 0.05d);
_ = J.M(g_112, N.add, ref S[141], ring_113);
Val top_114 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.6d, 1.6d, 0.18d, 16d), J.Get(self, N.ironM, ref S[142]));
_ = J.Set(J.Get(top_114, N.position, ref S[144]), N.y, ref S[145], 0.2d);
_ = J.M(g_112, N.add, ref S[146], top_114);
Val mark_115 = (Val)new Three.Mesh(J.M((Val)new Three.RingGeometry(0.6d, 0.9d, 16d), N.rotateX, ref S[147], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L4, 8041727d, true, 0.6d)));
_ = J.Set(J.Get(mark_115, N.position, ref S[149]), N.y, ref S[150], 0.3d);
_ = J.M(g_112, N.add, ref S[151], mark_115);
return J.O(L5, i_110, p_111, top_114, mark_115, 1.7d, false);
})));
Val B_87 = J.M(self, N.mag, ref S[153], "B", J.C(W_45, (((J.Xn(K_74, ref S[154]) - h_75) - 4.4d) - J.Xn(M_world.LODE_52, ref S[155])), ((J.Zn(K_74, ref S[156]) - 9.6d) - J.Zn(M_world.LODE_52, ref S[157]))), J.O(L6, 3.2d, J.M(J.Get(J.At(J.Get(self, N.plates, ref S[158]), 0d), N.pos, ref S[159]), N.clone, ref S[160]), true, true));
Val C_88 = J.M(self, N.mag, ref S[161], "C", J.C(W_45, (((J.Xn(K_74, ref S[162]) - h_75) - 4.4d) - J.Xn(M_world.LODE_52, ref S[163])), ((J.Zn(K_74, ref S[164]) + 9.6d) - J.Zn(M_world.LODE_52, ref S[165]))), J.O(L7, 3.2d, J.M(J.Get(J.At(J.Get(self, N.plates, ref S[166]), 1d), N.pos, ref S[167]), N.clone, ref S[168])));
Val A_89 = J.M(self, N.mag, ref S[169], "A", J.C(W_45, ((J.Xn(K_74, ref S[170]) - 30d) - J.Xn(M_world.LODE_52, ref S[171])), ((J.Zn(K_74, ref S[172]) - 14d) - J.Zn(M_world.LODE_52, ref S[173]))), J.O(L8, 3.4d));
_ = J.Set(A_89, N.dock, ref S[183], J.M(J.M(J.Get(A_89, N.pos, ref S[174]), N.clone, ref S[175]), N.addScaledVector, ref S[176], J.M(J.M(J.M(J.M(v3_30, N.copy, ref S[177], J.Get(B_87, N.pos, ref S[178])), N.sub, ref S[179], J.Get(A_89, N.pos, ref S[180])), N.setY, ref S[181], 0d), N.normalize, ref S[182]), 2.5d));
_ = J.Set(J.Get(A_89, N.dock, ref S[189]), N.y, ref S[190], J.C(gy_44, J.X(J.Get(A_89, N.dock, ref S[185]), ref S[186]), J.Z(J.Get(A_89, N.dock, ref S[187]), ref S[188])));
_ = J.Set(self, N.courtStones, ref S[191], J.O(L9, A_89, B_87, C_88));
_ = J.M(self, N.iron, ref S[192], "crate1", "crate", J.M(J.Get(A_89, N.dock, ref S[193]), N.clone, ref S[194]), J.O(L10, A_89));
_ = J.M(self, N.iron, ref S[195], "crate2", "crate", J.C(W_45, ((J.Xn(K_74, ref S[196]) - 34d) - J.Xn(M_world.LODE_52, ref S[197])), ((J.Zn(K_74, ref S[198]) + 14d) - J.Zn(M_world.LODE_52, ref S[199]))));
}
{ double yA_122 = default(double);
double yB_123 = default(double);
Val nE_116 = J.Set(self, N.nEdge, ref S[201], edge_47(Lp_46(0d, (-36d)), 0d, (-1d), (J.Yn(M_world.LODE_52, ref S[200]) + 6d)));
Val NC_117 = (Val)new Three.Vector3(J.Get(NI_41, N.cx, ref S[202]), J.Get(NI_41, N.cy, ref S[203]), J.Get(NI_41, N.cz, ref S[204]));
Val sE_118 = J.Set(self, N.sEdge, ref S[206], edge_47(NC_117, 0d, 1d, (J.Gn(NI_41, N.cy, ref S[205]) + 4d)));
double g_119 = (J.Zn(nE_116, ref S[207]) - J.Zn(sE_118, ref S[208]));
Val D0_120 = J.M(self, N.mag, ref S[209], "D0", J.M((Val)new Three.Vector3(J.X(nE_116, ref S[210]), J.Y(nE_116, ref S[211]), (J.Zn(nE_116, ref S[212]) + 2.8d)), N.setY, ref S[213], J.C(gy_44, J.X(nE_116, ref S[214]), (J.Zn(nE_116, ref S[215]) + 2.8d))), J.O(L8, 3.2d));
_ = J.Set(D0_120, N.dock, ref S[219], (Val)new Three.Vector3(J.X(nE_116, ref S[216]), (J.Yn(nE_116, ref S[217]) + 0.3d), (J.Zn(nE_116, ref S[218]) - 2.4d)));
Val stack_121(double x_130, double z_131, double top_132) { Val m_133 = J.C(lv_42, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.5d, 2.6d, 34d, 7d), J.Get(self, N.slateM, ref S[220])));
_ = J.M(J.Get(m_133, N.position, ref S[221]), N.set, ref S[222], x_130, (top_132 - 17d), z_131);
_ = J.Set(m_133, N.castShadow, ref S[223], true);
_ = J.M(J.Get(J.Get(self, N.G, ref S[224]), N.platforms, ref S[225]), N.push, ref S[226], J.O(L11, x_130, z_131, 1.5d, top_132, (top_132 - 0.45d), true));
_ = J.M(M_world.colliders_141, N.push, ref S[227], J.O(L2, x_130, z_131, 1.5d, (top_132 - 0.5d)));
return (Val)new Three.Vector3(x_130, top_132, z_131);
}
yA_122 = (J.Yn(nE_116, ref S[228]) + 0.3d);
yB_123 = (J.Yn(sE_118, ref S[229]) + 0.3d);
double ys_124(double k_134) => (yA_122 + ((yB_123 - yA_122) * k_134));
Val s1_125 = stack_121((J.Xn(nE_116, ref S[230]) - 3.4d), (J.Zn(nE_116, ref S[231]) - (g_119 / 3d)), (ys_124((1d / 3d)) + 0.4d));
Val s2_126 = stack_121((J.Xn(nE_116, ref S[232]) + 3.4d), (J.Zn(nE_116, ref S[233]) - ((g_119 * 2d) / 3d)), (ys_124((2d / 3d)) + 0.4d));
Val B1_127 = J.M(self, N.mag, ref S[234], "B1", s1_125, J.O(L8, 3d));
_ = J.Set(B1_127, N.dock, ref S[237], (Val)new Three.Vector3((J.Xn(nE_116, ref S[235]) - 0.3d), ys_124((1d / 3d)), J.Z(s1_125, ref S[236])));
Val B2_128 = J.M(self, N.mag, ref S[238], "B2", s2_126, J.O(L12, 3d, true, (Val)new Three.Vector3(1.15d, 0d, 0d)));
_ = J.Set(B2_128, N.dock, ref S[241], (Val)new Three.Vector3((J.Xn(nE_116, ref S[239]) + 0.3d), ys_124((2d / 3d)), J.Z(s2_126, ref S[240])));
Val N_129 = J.M(self, N.mag, ref S[242], "N", (Val)new Three.Vector3(J.X(sE_118, ref S[243]), J.C(gy_44, J.X(sE_118, ref S[244]), (J.Zn(sE_118, ref S[245]) - 0.4d), (J.Gn(NI_41, N.cy, ref S[246]) + 6d)), (J.Zn(sE_118, ref S[247]) - 0.4d)), J.O(L8, 3.2d));
_ = J.Set(N_129, N.dock, ref S[250], (Val)new Three.Vector3(J.X(sE_118, ref S[248]), yB_123, (J.Zn(sE_118, ref S[249]) + 2.4d)));
_ = J.Set(self, N.ferry, ref S[251], J.O(L13, D0_120, B1_127, B2_128, N_129));
{ Arr t15 = J.It(J.A(D0_120, B1_127, B2_128, N_129)); for (int it15 = 0; it15 < t15.n; it15++) { Val m_135 = t15.a[it15];
{ _ = J.Set(J.Tmp(out Val t16, J.Get(m_135, N.dock, ref S[252])), N.y, ref S[254], (J.Yn(t16, ref S[253]) - 0.25d));
} } }
_ = J.M(self, N.iron, ref S[255], "skiff", "skiff", J.M(J.Get(D0_120, N.dock, ref S[256]), N.clone, ref S[257]), J.O(L10, D0_120));
}
{ Val Kc_136 = default(Val);
double R_137 = default(double);
Val base_138 = default(Val);
Kc_136 = J.Set(self, N.crag, ref S[262], Lp_46(J.Xn(J.Get(M_world.LD_95, N.crag, ref S[258]), ref S[259]), J.Zn(J.Get(M_world.LD_95, N.crag, ref S[260]), ref S[261])));
R_137 = (J.Gn(J.Get(M_world.LD_95, N.crag, ref S[263]), N.r, ref S[264]) * J.N(Sc_40));
base_138 = J.Add(J.Y(M_world.LODE_52, ref S[265]), J.Get(M_world.LD_95, N.@base, ref S[266]));
Val top_139 = J.Add(base_138, J.Get(J.Get(M_world.LD_95, N.crag, ref S[267]), N.h, ref S[268]));
_ = J.Set(self, N.cragTop, ref S[269], top_139);
_ = J.Set(Kc_136, N.y, ref S[270], top_139);
{ double n_141 = Math.Ceiling((((R_137 + 0.4d) * 6.283d) / 1.1d));
{ double k_142 = 0d;
for (; (k_142 < n_141); k_142++) { { double a_143 = ((k_142 / n_141) * 6.283d);
_ = J.M(M_world.colliders_141, N.push, ref S[271], J.O(L2, (J.Xn(Kc_136, ref S[272]) + (Lib.Cos(a_143) * (R_137 + 0.4d))), (J.Zn(Kc_136, ref S[273]) + (Lib.Sin(a_143) * (R_137 + 0.4d))), 0.6d, (J.N(top_139) - 0.4d)));
} } }
}
Val at_140(Val a_144, double r_145, double y_146) => (Val)new Three.Vector3((J.Xn(Kc_136, ref S[274]) + (Lib.Cos(J.N(a_144)) * r_145)), y_146, (J.Zn(Kc_136, ref S[275]) + (Lib.Sin(J.N(a_144)) * r_145)));
_ = J.Set(self, N.sockets, ref S[279], J.M(J.A(J.A((-0.32d), 2.2d), J.A(0d, 4.4d, true), J.A(0.32d, 6.6d)), N.map, ref S[276], J.F2((_15, p15_0, i_150) => { Val a_147 = J.At(p15_0, 0d);
Val h_148 = J.At(p15_0, 1d);
Val hot_149 = J.At(p15_0, 2d);
Val m_151 = J.M(self, N.mag, ref S[277], ("S" + J.S(i_150)), at_140(a_147, (R_137 + 0.1d), (J.N(J.Add(base_138, h_148)) - 1.25d)), J.O(L14, a_147, 0.9d, !!J.T(hot_149), !!J.T(hot_149)));
_ = J.Set(m_151, N.dock, ref S[278], at_140(a_147, (R_137 + 1.65d), (J.N(J.Add(base_138, h_148)) - 0.22d)));
return m_151;
})));
_ = J.Set(self, N.keepers, ref S[293], J.M(J.A((-0.62d), 0.62d), N.map, ref S[280], J.F2((_16, a_152, i_153) => { Val p_154 = at_140(a_152, (R_137 + 9.5d), 0d);
_ = J.Set(p_154, N.y, ref S[283], J.C(gy_44, J.X(p_154, ref S[281]), J.Z(p_154, ref S[282])));
Val m_155 = J.M(self, N.mag, ref S[284], ("K" + J.S(i_153)), p_154, J.O(L8, 3d));
_ = J.Set(m_155, N.dock, ref S[285], at_140(a_152, (R_137 + 7.2d), 0d));
_ = J.Set(J.Get(m_155, N.dock, ref S[291]), N.y, ref S[292], (J.N(J.Add(J.C(gy_44, J.X(J.Get(m_155, N.dock, ref S[287]), ref S[288]), J.Z(J.Get(m_155, N.dock, ref S[289]), ref S[290])), (Val)(REST_26))) - 0.22d));
return m_155;
})));
_ = J.M(J.Get(self, N.keepers, ref S[294]), N.forEach, ref S[295], J.F2((_17, m_156, i_157) => J.M(self, N.iron, ref S[296], ("slab" + J.S(i_157)), "slab", J.M(J.Get(m_156, N.dock, ref S[297]), N.clone, ref S[298]), J.O(L10, m_156))));
{ Val p_158 = at_140((Val)(0d), (R_137 + 16.8d), 0d);
_ = J.Set(p_158, N.y, ref S[301], (J.N(J.Add(J.C(gy_44, J.X(p_158, ref S[299]), J.Z(p_158, ref S[300])), (Val)(REST_26))) - 0.22d));
_ = J.M(self, N.iron, ref S[302], "slab2", "slab", p_158);
}
}
{ Val A_159 = J.Set(self, N.arch, ref S[307], Lp_46(J.Xn(J.Get(M_world.LD_95, N.arch, ref S[303]), ref S[304]), J.Zn(J.Get(M_world.LD_95, N.arch, ref S[305]), ref S[306])));
double y0_160 = J.Yn(A_159, ref S[308]);
double H_161 = 9d;
Val archM_162 = L_43(6055028d, default(Val));
{ Arr t18 = (kept106 ??= J.It(J.A((-1d), 1d))); for (int it18 = 0; it18 < t18.n; it18++) { Val sx_167 = t18.a[it18];
{ Val leg_168 = J.C(lv_42, (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, H_161, 2d), archM_162));
_ = J.M(J.Get(leg_168, N.position, ref S[309]), N.set, ref S[310], (J.Xn(A_159, ref S[311]) + (J.N(sx_167) * 4.2d)), ((y0_160 + (H_161 / 2d)) - 0.5d), J.Z(A_159, ref S[312]));
_ = J.Set(leg_168, N.castShadow, ref S[313], true);
_ = J.M(M_world.colliders_141, N.push, ref S[314], J.O(L2, (J.Xn(A_159, ref S[315]) + (J.N(sx_167) * 4.2d)), J.Z(A_159, ref S[316]), 1.3d, ((y0_160 + H_161) - 0.4d)));
} } }
Val lin_163 = J.C(lv_42, (Val)new Three.Mesh((Val)new Three.BoxGeometry(10.6d, 1.6d, 2.2d), archM_162));
_ = J.M(J.Get(lin_163, N.position, ref S[317]), N.set, ref S[318], J.X(A_159, ref S[319]), ((y0_160 + H_161) - 0.8d), J.Z(A_159, ref S[320]));
_ = J.Set(lin_163, N.castShadow, ref S[321], true);
_ = J.M(J.Get(J.Get(self, N.G, ref S[322]), N.platforms, ref S[323]), N.push, ref S[324], J.O(L11, (J.Xn(A_159, ref S[325]) - 2.6d), J.Z(A_159, ref S[326]), 1.15d, (y0_160 + H_161), ((y0_160 + H_161) - 0.45d), true), J.O(L11, J.X(A_159, ref S[327]), J.Z(A_159, ref S[328]), 1.15d, (y0_160 + H_161), ((y0_160 + H_161) - 0.45d), true), J.O(L11, (J.Xn(A_159, ref S[329]) + 2.6d), J.Z(A_159, ref S[330]), 1.15d, (y0_160 + H_161), ((y0_160 + H_161) - 0.45d), true));
Val m_164 = J.M(self, N.mag, ref S[331], "L", (Val)new Three.Vector3(J.X(A_159, ref S[332]), ((y0_160 + H_161) - 1.3d), (J.Zn(A_159, ref S[333]) + 1.1d)), J.O(L15, (Math.PI / 2d), 0.9d));
_ = J.Set(m_164, N.dock, ref S[336], (Val)new Three.Vector3(J.X(A_159, ref S[334]), ((y0_160 + H_161) - 0.22d), (J.Zn(A_159, ref S[335]) + 2.45d)));
_ = J.Set(self, N.lintel, ref S[337], m_164);
Val Q_165 = J.Get(G_35, N.quests, ref S[338]);
_ = J.SetK(J.Get(Q_165, N.blossoms, ref S[342]), "lode-arch", J.New((Val)M_quests.Blossom_17, "lode-arch", "lode", (Val)new Three.Vector3(J.X(A_159, ref S[340]), ((y0_160 + H_161) + 1.1d), J.Z(A_159, ref S[341])), s_36));
_ = J.M(J.GetK(J.Get(Q_165, N.blossoms, ref S[343]), "lode-arch"), N.show, ref S[344], true);
_ = J.Set(Q_165, N.all, ref S[346], Lib.Object_values(J.Get(Q_165, N.blossoms, ref S[345])));
Val p_166 = Lp_46((J.Xn(J.Get(M_world.LD_95, N.arch, ref S[347]), ref S[348]) - 9d), (J.Zn(J.Get(M_world.LD_95, N.arch, ref S[349]), ref S[350]) + 12.5d));
_ = J.Set(p_166, N.y, ref S[352], (J.Yn(p_166, ref S[351]) + (REST_26 - 0.22d)));
_ = J.M(self, N.iron, ref S[353], "slabA", "slab", p_166);
}
{ Val h_169 = default(Val);
h_169 = J.Set(self, N.ramHome, ref S[358], Lp_46(J.Xn(J.Get(M_world.LD_95, N.guard, ref S[354]), ref S[355]), J.Zn(J.Get(M_world.LD_95, N.guard, ref S[356]), ref S[357])));
_ = J.Set(self, N.ramStones, ref S[366], J.M(J.A(0d, 1d, 2d, 3d), N.map, ref S[359], J.F1((_18, k_170) => { double a_171 = (((J.N(k_170) * Math.PI) / 2d) + (Math.PI / 4d));
Val m_172 = J.M(self, N.mag, ref S[360], ("R" + J.S(k_170)), J.C(W_45, ((J.Xn(h_169, ref S[361]) - J.Xn(M_world.LODE_52, ref S[362])) + (Lib.Cos(a_171) * 11d)), ((J.Zn(h_169, ref S[363]) - J.Zn(M_world.LODE_52, ref S[364])) + (Lib.Sin(a_171) * 11d))), J.O(L16, 3.4d, true));
_ = J.Set(m_172, N.ram, ref S[365], true);
return m_172;
})));
}
Val beacon_48(double i_173, Val p_174) { Val b_175 = J.New((Val)M_entities.Brazier_49, ("lode" + J.S(i_173)), p_174, s_36);
_ = J.Set(J.Get(J.Get(b_175, N.obj, ref S[369]), N.userData, ref S[370]), N.level, ref S[371], "lode");
_ = J.SetK(J.Get(self, N.lamps, ref S[373]), i_173, J.O(L17, i_173, p_174, b_175));
return default(Val);
}
_ = beacon_48(0d, J.C(W_45, ((J.Xn(J.Get(self, N.court, ref S[374]), ref S[375]) + 3d) - J.Xn(M_world.LODE_52, ref S[376])), (J.Zn(J.Get(self, N.court, ref S[377]), ref S[378]) - J.Zn(M_world.LODE_52, ref S[379]))));
{ Val p_176 = (Val)new Three.Vector3(J.Get(NI_41, N.cx, ref S[380]), 0d, (J.Gn(NI_41, N.cz, ref S[381]) - 3d));
_ = J.Set(p_176, N.y, ref S[385], M_world.groundAt_132(J.Xn(p_176, ref S[382]), J.Zn(p_176, ref S[383]), (J.Gn(NI_41, N.cy, ref S[384]) + 6d)));
_ = beacon_48(1d, p_176);
}
_ = beacon_48(2d, (Val)new Three.Vector3((J.Xn(J.Get(self, N.crag, ref S[386]), ref S[387]) - 3d), J.Get(self, N.cragTop, ref S[388]), J.Z(J.Get(self, N.crag, ref S[389]), ref S[390])));
{ Val R_177 = mulberry_34(3711d);
Val sm_178 = J.Get(self, N.slateM, ref S[391]);
Val rm_179 = J.Get(self, N.rustM, ref S[392]);
{ double k_180 = 0d;
for (; (k_180 < 40d); k_180++) { { double a_181 = (J.N(J.C(R_177)) * 6.283d);
double d_182 = ((8d + (J.N(J.C(R_177)) * 32d)) * J.N(Sc_40));
Val p_183 = (Val)new Three.Vector3((J.Gn(isl_39, N.cx, ref S[393]) + (Lib.Cos(a_181) * d_182)), 0d, (J.Gn(isl_39, N.cz, ref S[394]) + (Lib.Sin(a_181) * d_182)));
_ = J.Set(p_183, N.y, ref S[397], J.C(gy_44, J.X(p_183, ref S[395]), J.Z(p_183, ref S[396])));
if ((J.Yn(p_183, ref S[398]) == (-double.PositiveInfinity))) { continue;
}
if (J.T(J.M(self, N.clear, ref S[399], p_183, 5d))) { continue;
}
bool tall_184 = ((k_180 % 4d) == 0d);
Val m_185 = J.C(lv_42, (Val)new Three.Mesh((tall_184 ? (Val)new Three.CylinderGeometry(0.3d, 0.5d, (1.6d + (J.N(J.C(R_177)) * 1.4d)), 5d) : (Val)new Three.DodecahedronGeometry((0.4d + (J.N(J.C(R_177)) * 0.7d)), 0d)), (((k_180 % 5d) == 0d) ? rm_179 : sm_178)));
_ = J.M(J.M(J.Get(m_185, N.position, ref S[400]), N.copy, ref S[401], p_183), N.setY, ref S[402], (J.Yn(p_183, ref S[403]) + (tall_184 ? 0.6d : 0.1d)));
_ = J.M(J.Get(m_185, N.rotation, ref S[404]), N.set, ref S[405], ((J.N(J.C(R_177)) - 0.5d) * 0.3d), (J.N(J.C(R_177)) * 6d), ((J.N(J.C(R_177)) - 0.5d) * 0.3d));
if (!tall_184) { _ = J.Set(J.Get(m_185, N.scale, ref S[407]), N.y, ref S[408], 0.6d);
}
_ = J.Set(m_185, N.castShadow, ref S[409], true);
} } }
}
{ Val hp_186 = Lp_46(J.Xn(J.Get(M_world.LD_95, N.heart, ref S[410]), ref S[411]), J.Zn(J.Get(M_world.LD_95, N.heart, ref S[412]), ref S[413]));
_ = J.Set(self, N.heart, ref S[414], J.New((Val)M_entities.Heart_88, hp_186, s_36, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[415]), N.mat, ref S[416]), N.color, ref S[417]), N.setHex, ref S[418], 10141951d);
}
Val foes_49 = J.M(J.A(J.A((-12d), 2d, 0d), J.A(8d, (-14d), 0d), J.A(4d, 14d, 1d), J.A((-32d), 26d, 0d), J.A((-4d), (-30d), 1d), J.A(30d, 14d, 0d)), N.map, ref S[419], J.F1((_20, p20_0) => { Val x_187 = J.At(p20_0, 0d);
Val z_188 = J.At(p20_0, 1d);
Val k_189 = J.At(p20_0, 2d);
Val g_190 = (J.T(k_189) ? J.New((Val)M_entities.Gloomwing_78, M_world.P_134((Val)("lode"), J.N(x_187), J.N(z_188), 3d), s_36, "lode") : J.New((Val)M_entities.Gloomling_70, M_world.P_134((Val)("lode"), J.N(x_187), J.N(z_188), 0d), s_36, "lode"));
_ = J.Set(J.Get(J.Get(g_190, N.obj, ref S[422]), N.userData, ref S[423]), N.level, ref S[424], "lode");
return g_190;
}));
_ = J.MN(J.Get(G_35, N.gloomlings, ref S[425]), N.push, ref S[426], J.A0().AddAll(foes_49));
_ = J.Set(self, N.foes, ref S[427], foes_49);
return default(Val);
}
public static Val Lode_33_hobbSetup(Val self, Val at_191) { Val G_192 = J.Get(self, N.G, ref S[428]);
Val g_193 = J.M(self, N.lv, ref S[429], (Val)new Three.Group());
_ = J.M(J.Get(g_193, N.position, ref S[430]), N.copy, ref S[431], at_191);
Val tub_194 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.5d, 1.1d, 0.8d, 10d, 1d, true), J.Get(self, N.ironM, ref S[432]));
_ = J.Set(J.Get(tub_194, N.position, ref S[434]), N.y, ref S[435], 0.6d);
_ = J.Set(J.Get(tub_194, N.material, ref S[437]), N.side, ref S[438], Three.DoubleSide);
_ = J.M(g_193, N.add, ref S[439], tub_194);
Val bot_195 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.1d, 1.1d, 0.12d, 10d), J.Get(self, N.darkM, ref S[440]));
_ = J.Set(J.Get(bot_195, N.position, ref S[442]), N.y, ref S[443], 0.22d);
_ = J.M(g_193, N.add, ref S[444], bot_195);
{ Arr t27 = (kept107 ??= J.It(J.A((-1d), 1d))); for (int it27 = 0; it27 < t27.n; it27++) { Val sx_199 = t27.a[it27];
{ Val h_200 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.12d, 0.12d, 2.2d), J.Get(self, N.woodM, ref S[445]));
_ = J.M(J.Get(h_200, N.position, ref S[446]), N.set, ref S[447], (J.N(sx_199) * 0.7d), 0.7d, (-1.9d));
_ = J.M(g_193, N.add, ref S[448], h_200);
} } }
Val wh_196 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.4d, 0.4d, 0.16d, 10d), J.Get(self, N.darkM, ref S[449]));
_ = J.Set(J.Get(wh_196, N.rotation, ref S[451]), N.z, ref S[452], (Math.PI / 2d));
_ = J.M(J.Get(wh_196, N.position, ref S[453]), N.set, ref S[454], 0d, 0.4d, 1.5d);
_ = J.M(g_193, N.add, ref S[455], wh_196);
Val H_197 = J.M(self, N.mag, ref S[456], "H", J.M(J.M(at_191, N.clone, ref S[457]), N.setY, ref S[458], (J.Yn(at_191, ref S[459]) + 0.3d)), J.O(L12, 1d, true, (Val)new Three.Vector3((-2.4d), 0d, 0.6d)));
Val chests_198 = J.M(J.A((-2.2d), (-1.57d), (-0.9d)), N.map, ref S[460], J.F2((_22, a_201, i_202) => J.M(self, N.iron, ref S[461], ("chest" + J.S(i_202)), "chest", (Val)new Three.Vector3((J.Xn(at_191, ref S[462]) + (Lib.Cos(J.N(a_201)) * 18.5d)), J.Y(at_191, ref S[463]), (J.Zn(at_191, ref S[464]) + (Lib.Sin(J.N(a_201)) * 18.5d))))));
_ = J.Set(self, N.hobb, ref S[466], J.O(L18, H_197, chests_198, J.M(at_191, N.clone, ref S[465])));
return default(Val);
}
public static Val Lode_33_clear(Val self, Val p_203, Val r_204) { { Arr t29 = J.It(J.Get(self, N.mags, ref S[467])); for (int it29 = 0; it29 < t29.n; it29++) { Val m_207 = t29.a[it29];
{ if ((Lib.Hypot((J.Xn(p_203, ref S[474]) - J.Xn(J.Get(m_207, N.pos, ref S[475]), ref S[476])), (J.Zn(p_203, ref S[477]) - J.Zn(J.Get(m_207, N.pos, ref S[478]), ref S[479]))) < J.N(J.Add(r_204, (Val)(1d))))) { return (Val)(true);
}
} } }
{ Arr t30 = J.It(J.Get(self, N.irons, ref S[480])); for (int it30 = 0; it30 < t30.n; it30++) { Val it_208 = t30.a[it30];
{ if ((Lib.Hypot((J.Xn(p_203, ref S[487]) - J.Xn(J.Get(it_208, N.pos, ref S[488]), ref S[489])), (J.Zn(p_203, ref S[490]) - J.Zn(J.Get(it_208, N.pos, ref S[491]), ref S[492]))) < J.N(J.Add(r_204, (Val)(1d))))) { return (Val)(true);
}
} } }
Val K_205 = J.Get(self, N.court, ref S[493]);
double h_206 = J.Gn(self, N.courtH, ref S[494]);
if (((Math.Abs((J.Xn(p_203, ref S[497]) - J.Xn(K_205, ref S[498]))) < (h_206 + 7d)) && (Math.Abs((J.Zn(p_203, ref S[501]) - J.Zn(K_205, ref S[502]))) < (h_206 + 7d)))) { return (Val)(true);
}
if ((Lib.Hypot((J.Xn(p_203, ref S[513]) - J.Xn(J.Get(self, N.crag, ref S[514]), ref S[515])), (J.Zn(p_203, ref S[516]) - J.Zn(J.Get(self, N.crag, ref S[517]), ref S[518]))) < ((J.Gn(J.Get(M_world.LD_95, N.crag, ref S[519]), N.r, ref S[520]) * J.N(J.Get(J.Get(self, N.isl, ref S[521]), N.S, ref S[522]))) + 4d))) { return (Val)(true);
}
if ((Lib.Hypot((J.Xn(p_203, ref S[529]) - J.Xn(J.Get(self, N.arch, ref S[530]), ref S[531])), (J.Zn(p_203, ref S[532]) - J.Zn(J.Get(self, N.arch, ref S[533]), ref S[534]))) < 8d)) { return (Val)(true);
}
if ((Lib.Hypot((J.Xn(p_203, ref S[541]) - J.Xn(J.Get(self, N.ramHome, ref S[542]), ref S[543])), (J.Zn(p_203, ref S[544]) - J.Zn(J.Get(self, N.ramHome, ref S[545]), ref S[546]))) < 15d)) { return (Val)(true);
}
return (Val)(false);
}
public static Val Lode_33_mag(Val self, Val key_209, Val pos_210, Val p24_2) { Val o_211 = J.Def(p24_2) ? p24_2 : (Val)J.O0();
Val G_212 = J.Get(self, N.G, ref S[547]);
Val g_213 = J.M(self, N.lv, ref S[548], (Val)new Three.Group());
Val h_214 = (J.NN(out Val t31, J.Get(o_211, N.h, ref S[549])) ? t31 : (Val)(3d));
_ = J.M(J.Get(g_213, N.position, ref S[550]), N.copy, ref S[551], pos_210);
Val m_215 = J.O(L19, key_209, J.M(pos_210, N.clone, ref S[552]), J.Y(pos_210, ref S[553]), J.Add(J.Y(pos_210, ref S[554]), h_214), (!J.Eq(J.Get(o_211, N.socket, ref S[555]), default(Val)) ? 0.7d : 0.8d), (J.T(out Val t32, J.Get(o_211, N.dock, ref S[556])) ? t32 : Val.Null), !!J.T(J.Get(o_211, N.hot, ref S[557])), !!J.T(J.Get(o_211, N.hot, ref S[558])), Val.Null, g_213, J.Get(o_211, N.socket, ref S[559]));
Val veinM_216 = (Val)new Three.MeshBasicMaterial(J.O(L20, 8041727d));
_ = J.Set(m_215, N.veinM, ref S[560], veinM_216);
if (!J.Eq(J.Get(o_211, N.socket, ref S[561]), default(Val))) { Val b_217 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.75d, 0.9d, 0.7d, 10d), J.Get(self, N.darkM, ref S[562]));
_ = J.Set(J.Get(b_217, N.rotation, ref S[564]), N.z, ref S[565], (Math.PI / 2d));
_ = J.Set(J.Get(b_217, N.rotation, ref S[568]), N.y, ref S[569], (-J.N(J.Get(o_211, N.socket, ref S[567]))));
_ = J.Set(J.Get(b_217, N.position, ref S[571]), N.y, ref S[572], (J.N(h_214) / 2d));
_ = J.M(g_213, N.add, ref S[573], b_217);
Val v_218 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.5d, 0.09d, 6d, 14d), veinM_216);
_ = J.M(J.Get(v_218, N.position, ref S[574]), N.set, ref S[575], (Lib.Cos(J.N(J.Get(o_211, N.socket, ref S[576]))) * 0.38d), (J.N(h_214) / 2d), (Lib.Sin(J.N(J.Get(o_211, N.socket, ref S[577]))) * 0.38d));
_ = J.Set(J.Get(v_218, N.rotation, ref S[580]), N.y, ref S[581], ((Math.PI / 2d) - J.N(J.Get(o_211, N.socket, ref S[579]))));
_ = J.M(g_213, N.add, ref S[582], v_218);
_ = J.Set(m_215, N.glow, ref S[583], M_fx.glowSprite_24((Val)(8041727d), 1.6d, 0.8d));
_ = J.M(J.Get(J.Get(m_215, N.glow, ref S[584]), N.position, ref S[585]), N.set, ref S[586], (Lib.Cos(J.N(J.Get(o_211, N.socket, ref S[587]))) * 0.6d), (J.N(h_214) / 2d), (Lib.Sin(J.N(J.Get(o_211, N.socket, ref S[588]))) * 0.6d));
_ = J.M(g_213, N.add, ref S[589], J.Get(m_215, N.glow, ref S[590]));
} else { Val st_219 = (Val)new Three.Mesh(J.Get(self, N.stoneGeo, ref S[591]), J.Get(self, N.slateM, ref S[592]));
_ = J.M(J.Get(st_219, N.scale, ref S[593]), N.set, ref S[594], 1d, h_214, 1d);
_ = J.Set(J.Get(st_219, N.position, ref S[596]), N.y, ref S[597], (J.N(h_214) / 2d));
_ = J.Set(J.Get(st_219, N.rotation, ref S[600]), N.y, ref S[601], (J.Xn(pos_210, ref S[599]) * 0.37d));
_ = J.Set(st_219, N.castShadow, ref S[602], true);
_ = J.M(g_213, N.add, ref S[603], st_219);
{ Arr t39 = (kept108 ??= J.It(J.A(0d, 2.1d, 4.2d))); for (int it39 = 0; it39 < t39.n; it39++) { Val a_222 = t39.a[it39];
{ Val v_223 = (Val)new Three.Mesh(J.Get(self, N.veinGeo, ref S[604]), veinM_216);
_ = J.Set(J.Get(v_223, N.scale, ref S[606]), N.y, ref S[607], (J.N(h_214) * 0.78d));
_ = J.M(J.Get(v_223, N.position, ref S[608]), N.set, ref S[609], (Lib.Cos(J.N(J.Add(a_222, J.Y(J.Get(st_219, N.rotation, ref S[610]), ref S[611])))) * 0.66d), (J.N(h_214) * 0.45d), (Lib.Sin(J.N(J.Add(a_222, J.Y(J.Get(st_219, N.rotation, ref S[612]), ref S[613])))) * 0.66d));
_ = J.M(g_213, N.add, ref S[614], v_223);
} } }
Val cap_220 = (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(0.55d, 0d), J.Get(self, N.darkM, ref S[615]));
_ = J.Set(J.Get(cap_220, N.position, ref S[617]), N.y, ref S[618], J.Add(h_214, (Val)(0.1d)));
_ = J.M(g_213, N.add, ref S[619], cap_220);
_ = J.Set(m_215, N.glow, ref S[620], M_fx.glowSprite_24((Val)(8041727d), 2.2d, 0.8d));
_ = J.Set(J.Get(J.Get(m_215, N.glow, ref S[623]), N.position, ref S[624]), N.y, ref S[625], J.Add(h_214, (Val)(0.3d)));
_ = J.M(g_213, N.add, ref S[626], J.Get(m_215, N.glow, ref S[627]));
_ = J.M(M_world.colliders_141, N.push, ref S[628], J.O(L2, J.X(pos_210, ref S[629]), J.Z(pos_210, ref S[630]), 0.9d, J.Add(J.Y(pos_210, ref S[631]), h_214)));
_ = J.Set(m_215, N.top, ref S[633], J.Add(J.Add(J.Y(pos_210, ref S[632]), h_214), (Val)(0.3d)));
_ = J.M(J.Get(G_212, N.platforms, ref S[634]), N.push, ref S[635], J.O(L11, J.X(pos_210, ref S[636]), J.Z(pos_210, ref S[637]), 0.8d, J.Add(J.Add(J.Y(pos_210, ref S[638]), h_214), (Val)(0.3d)), (J.N(J.Add(J.Y(pos_210, ref S[639]), h_214)) - 0.15d), true));
Val ring_221 = J.M(self, N.lv, ref S[640], (Val)new Three.Mesh(J.Get(self, N.ringGeo, ref S[641]), J.M(J.Get(self, N.ringM, ref S[642]), N.clone, ref S[643])));
_ = J.M(J.Get(ring_221, N.position, ref S[644]), N.set, ref S[645], J.X(pos_210, ref S[646]), (J.Yn(pos_210, ref S[647]) + 0.15d), J.Z(pos_210, ref S[648]));
_ = J.Set(ring_221, N.renderOrder, ref S[649], 2d);
_ = J.Set(m_215, N.ring, ref S[650], ring_221);
_ = J.M(J.Get(self, N.rings, ref S[651]), N.push, ref S[652], m_215);
}
if (J.T(J.Get(o_211, N.bowl, ref S[653]))) { Val off_224 = (J.T(J.Get(J.Get(o_211, N.bowl, ref S[654]), N.isVector3, ref S[655])) ? J.Get(o_211, N.bowl, ref S[656]) : (!J.Eq(J.Get(o_211, N.socket, ref S[657]), default(Val)) ? (Val)new Three.Vector3((Lib.Cos(J.N(J.Get(o_211, N.socket, ref S[658]))) * 3d), 0d, (Lib.Sin(J.N(J.Get(o_211, N.socket, ref S[659]))) * 3d)) : (Val)new Three.Vector3(0.6d, 0d, (-1.7d))));
Val bp_225 = J.M(J.M(pos_210, N.clone, ref S[660]), N.add, ref S[661], off_224);
Val g0_226 = J.M(self, N.gy, ref S[662], J.X(bp_225, ref S[663]), J.Z(bp_225, ref S[664]), (J.Yn(pos_210, ref S[665]) + 2d));
_ = J.Set(bp_225, N.y, ref S[669], ((J.Eq(g0_226, (Val)((-double.PositiveInfinity))) || (J.N(g0_226) < (J.Yn(pos_210, ref S[667]) - 8d))) ? J.Y(pos_210, ref S[668]) : g0_226));
Val b_227 = J.New((Val)M_entities.Brazier_49, ("lodebowl-" + J.S(key_209)), bp_225, J.Get(J.Get(self, N.G, ref S[670]), N.scene, ref S[671]));
_ = J.Set(J.Get(J.Get(b_227, N.obj, ref S[674]), N.userData, ref S[675]), N.level, ref S[676], "lode");
_ = J.M(J.Get(J.Get(b_227, N.obj, ref S[677]), N.scale, ref S[678]), N.setScalar, ref S[679], 0.6d);
_ = J.M(J.M(J.Get(b_227, N.top, ref S[680]), N.copy, ref S[681], bp_225), N.setY, ref S[682], (J.Yn(bp_225, ref S[683]) + 1.3d));
_ = J.M(b_227, N.light, ref S[684], J.Get(self, N.G, ref S[685]), true);
_ = J.Set(m_215, N.bowl, ref S[686], b_227);
}
_ = J.M(J.Get(self, N.mags, ref S[687]), N.push, ref S[688], m_215);
_ = J.M(self, N.look, ref S[689], m_215);
return m_215;
}
public static Val Lode_33_look(Val self, Val m_228) { _ = J.M(J.Get(J.Get(m_228, N.veinM, ref S[690]), N.color, ref S[691]), N.setHex, ref S[692], (J.T(J.Get(m_228, N.hot, ref S[693])) ? 16742960d : 8041727d));
_ = J.M(J.Get(J.Get(J.Get(m_228, N.glow, ref S[694]), N.material, ref S[695]), N.color, ref S[696]), N.setHex, ref S[697], (J.T(J.Get(m_228, N.hot, ref S[698])) ? 16742960d : 8041727d));
return default(Val);
}
public static Val Lode_33_pullPt(Val self, Val m_229, Val q_230, Val out_231) { return J.M(out_231, N.set, ref S[699], J.X(J.Get(m_229, N.pos, ref S[700]), ref S[701]), Lib.Max(J.Gn(m_229, N.y0, ref S[702]), Lib.Min(J.N(J.Get(m_229, N.y1, ref S[703])), J.Yn(q_230, ref S[704]))), J.Z(J.Get(m_229, N.pos, ref S[705]), ref S[706]));
}
public static Val Lode_33_aimPt(Val self, Val m_232) { return (Val)new Three.Vector3(J.X(J.Get(m_232, N.pos, ref S[707]), ref S[708]), (!J.Eq(J.Get(m_232, N.socket, ref S[709]), default(Val)) ? (J.Yn(J.Get(m_232, N.pos, ref S[710]), ref S[711]) + 0.45d) : (J.Gn(m_232, N.y0, ref S[712]) + ((J.N(J.Get(m_232, N.y1, ref S[713])) - J.Gn(m_232, N.y0, ref S[714])) * 0.6d))), J.Z(J.Get(m_232, N.pos, ref S[715]), ref S[716]));
}
public static Val Lode_33_iron(Val self, Val key_233, Val kind_234, Val pos_235, Val p28_3) { Val o_236 = J.Def(p28_3) ? p28_3 : (Val)J.O0();
Val g_237 = J.M(self, N.lv, ref S[717], (Val)new Three.Group());
bool crate_238 = (J.Eq(kind_234, (Val)("crate")) || J.Eq(kind_234, (Val)("chest")));
double half_239 = (J.Eq(kind_234, (Val)("skiff")) ? 1.75d : (J.Eq(kind_234, (Val)("slab")) ? 1.2d : (J.Eq(kind_234, (Val)("chest")) ? 0.55d : 0.9d)));
double hh_240 = (J.Eq(kind_234, (Val)("skiff")) ? 0.28d : (J.Eq(kind_234, (Val)("slab")) ? 0.22d : half_239));
if (crate_238) { Val b_242 = (Val)new Three.Mesh((Val)new Three.BoxGeometry((half_239 * 2d), (hh_240 * 2d), (half_239 * 2d)), (J.Eq(kind_234, (Val)("chest")) ? J.Get(self, N.woodM, ref S[718]) : J.Get(self, N.rustM, ref S[719])));
_ = J.Set(b_242, N.castShadow, ref S[720], true);
_ = J.M(g_237, N.add, ref S[721], b_242);
{ Arr t44 = (kept109 ??= J.It(J.A((-0.7d), 0d, 0.7d))); for (int it44 = 0; it44 < t44.n; it44++) { Val y_243 = t44.a[it44];
{ Val band_244 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(((half_239 * 2d) + 0.08d), 0.16d, ((half_239 * 2d) + 0.08d)), (J.Eq(kind_234, (Val)("chest")) ? J.Get(self, N.brassM, ref S[722]) : J.Get(self, N.ironM, ref S[723])));
_ = J.Set(J.Get(band_244, N.position, ref S[725]), N.y, ref S[726], (J.N(y_243) * hh_240));
_ = J.M(g_237, N.add, ref S[727], band_244);
} } }
} else { double w_245 = (half_239 * 2d);
double d_246 = (J.Eq(kind_234, (Val)("skiff")) ? 2.5d : w_245);
Val b_247 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(w_245, (hh_240 * 2d), d_246), J.Get(self, N.ironM, ref S[728]));
_ = J.Set(b_247, N.castShadow, ref S[729], true);
_ = J.M(g_237, N.add, ref S[730], b_247);
{ Arr t46 = (kept110 ??= J.It(J.A(J.A((-1d), (-1d)), J.A(1d, (-1d)), J.A((-1d), 1d), J.A(1d, 1d)))); for (int it46 = 0; it46 < t46.n; it46++) { Val x_249 = J.At(t46.a[it46], 0d);
Val z_250 = J.At(t46.a[it46], 1d);
{ Val r_251 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.1d, 0.1d, 0.06d, 6d), J.Get(self, N.brassM, ref S[731]));
_ = J.M(J.Get(r_251, N.position, ref S[732]), N.set, ref S[733], (J.N(x_249) * ((w_245 / 2d) - 0.25d)), (hh_240 + 0.02d), (J.N(z_250) * ((d_246 / 2d) - 0.25d)));
_ = J.M(g_237, N.add, ref S[734], r_251);
} } }
if (J.Eq(kind_234, (Val)("skiff"))) { { Arr t47 = (kept111 ??= J.It(J.A((-1d), 1d))); for (int it47 = 0; it47 < t47.n; it47++) { Val sz_252 = t47.a[it47];
{ Val rail_253 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(w_245, 0.12d, 0.12d), J.Get(self, N.brassM, ref S[735]));
_ = J.M(J.Get(rail_253, N.position, ref S[736]), N.set, ref S[737], 0d, (hh_240 + 0.5d), (J.N(sz_252) * ((d_246 / 2d) - 0.1d)));
_ = J.M(g_237, N.add, ref S[738], rail_253);
{ Arr t48 = (kept112 ??= J.It(J.A((-1.4d), 0d, 1.4d))); for (int it48 = 0; it48 < t48.n; it48++) { Val x_254 = t48.a[it48];
{ Val post_255 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.1d, 0.5d, 0.1d), J.Get(self, N.brassM, ref S[739]));
_ = J.M(J.Get(post_255, N.position, ref S[740]), N.set, ref S[741], x_254, (hh_240 + 0.25d), (J.N(sz_252) * ((d_246 / 2d) - 0.1d)));
_ = J.M(g_237, N.add, ref S[742], post_255);
} } }
} } }
}
Val glow_248 = M_fx.glowSprite_24((Val)(8041727d), (w_245 * 1.3d), 0.5d);
_ = J.Set(J.Get(glow_248, N.position, ref S[744]), N.y, ref S[745], ((-hh_240) - 0.25d));
_ = J.M(g_237, N.add, ref S[746], glow_248);
}
if (J.Eq(kind_234, (Val)("skiff"))) { _ = J.Set(J.Get(g_237, N.rotation, ref S[748]), N.y, ref S[749], (Math.PI / 2d));
}
Val it_241 = J.O(L21, key_233, kind_234, crate_238, J.M(pos_235, N.clone, ref S[750]), (Val)new Three.Vector3(), half_239, hh_240, g_237, (J.T(out Val t51, J.Get(o_236, N.held, ref S[751])) ? t51 : Val.Null), J.M(pos_235, N.clone, ref S[752]), (J.T(out Val t52, J.Get(o_236, N.held, ref S[753])) ? t52 : Val.Null), false, 0d, (J.T(out Val t53, J.Get(o_236, N.only, ref S[754])) ? t53 : Val.Null));
if (crate_238) { _ = J.Set(J.Get(it_241, N.pos, ref S[760]), N.y, ref S[761], J.Add(J.M(self, N.gy, ref S[756], J.X(pos_235, ref S[757]), J.Z(pos_235, ref S[758]), (J.Yn(pos_235, ref S[759]) + 2d)), (Val)(hh_240)));
_ = J.M(J.Get(it_241, N.home, ref S[762]), N.copy, ref S[763], J.Get(it_241, N.pos, ref S[764]));
}
if (J.T((J.NN(out Val t55, J.Get(it_241, N.held, ref S[765])) ? J.Get(t55, N.dock, ref S[766]) : default(Val)))) { _ = J.Set(J.Get(it_241, N.held, ref S[768]), N.held, ref S[769], it_241);
}
_ = J.Set(it_241, N.pf, ref S[778], J.O(L22, J.X(J.Get(it_241, N.pos, ref S[770]), ref S[771]), J.Z(J.Get(it_241, N.pos, ref S[772]), ref S[773]), (half_239 * (J.Eq(kind_234, (Val)("skiff")) ? 1.05d : 1.12d)), (J.Yn(J.Get(it_241, N.pos, ref S[774]), ref S[775]) + hh_240), ((J.Yn(J.Get(it_241, N.pos, ref S[776]), ref S[777]) + hh_240) - 0.42d), true, it_241));
_ = J.M(J.Get(J.Get(self, N.G, ref S[779]), N.platforms, ref S[780]), N.push, ref S[781], J.Get(it_241, N.pf, ref S[782]));
_ = J.M(J.Get(self, N.irons, ref S[783]), N.push, ref S[784], it_241);
_ = J.M(self, N.place, ref S[785], it_241);
return it_241;
}
public static Val Lode_33_place(Val self, Val it_256) { _ = J.M(J.Get(J.Get(it_256, N.g, ref S[786]), N.position, ref S[787]), N.copy, ref S[788], J.Get(it_256, N.pos, ref S[789]));
Val pf_257 = J.Get(it_256, N.pf, ref S[790]);
_ = J.Set(pf_257, N.x, ref S[793], J.X(J.Get(it_256, N.pos, ref S[791]), ref S[792]));
_ = J.Set(pf_257, N.z, ref S[796], J.Z(J.Get(it_256, N.pos, ref S[794]), ref S[795]));
_ = J.Set(pf_257, N.top, ref S[800], (J.Yn(J.Get(it_256, N.pos, ref S[797]), ref S[798]) + J.Gn(it_256, N.hh, ref S[799])));
_ = J.Set(pf_257, N.bottom, ref S[802], (J.N(J.Get(pf_257, N.top, ref S[801])) - 0.42d));
_ = J.Set(pf_257, N.vx, ref S[805], J.X(J.Get(it_256, N.vel, ref S[803]), ref S[804]));
_ = J.Set(pf_257, N.vz, ref S[808], J.Z(J.Get(it_256, N.vel, ref S[806]), ref S[807]));
_ = J.Set(pf_257, N.vy, ref S[815], ((Math.Abs(J.Yn(J.Get(it_256, N.vel, ref S[811]), ref S[812])) > 0.05d) ? J.Yn(J.Get(it_256, N.vel, ref S[813]), ref S[814]) : 0d));
return default(Val);
}
public static Val Lode_33_rider(Val self) { Val on_258 = J.Get(J.Get(J.Get(self, N.G, ref S[816]), N.player, ref S[817]), N.standingOn, ref S[818]);
return (J.T(out Val t57, (J.NN(out Val t58, on_258) ? J.Get(t58, N.iron, ref S[819]) : default(Val))) ? t57 : Val.Null);
}
public static Val Lode_33_actives(Val self) { Val out_259 = J.A();
{ Arr t59 = J.It(J.Get(self, N.mags, ref S[820])); for (int it59 = 0; it59 < t59.n; it59++) { Val m_260 = t59.a[it59];
{ if (!J.T(J.Get(m_260, N.hot, ref S[821]))) { _ = J.M(out_259, N.push, ref S[822], m_260);
}
} } }
{ Arr t60 = J.It((J.T(out Val t61, (J.NN(out Val t62, J.Get(J.Get(self, N.G, ref S[823]), N.spells, ref S[824])) ? J.Get(t62, N.pillars, ref S[825]) : default(Val))) ? t61 : J.A())); for (int it60 = 0; it60 < t60.n; it60++) { Val p_261 = t60.a[it60];
{ if (((!(J.Gn(p_261, N.life, ref S[827]) > 0d) || J.T(J.Get(p_261, N.lodeHot, ref S[828]))) || (Lib.Hypot((J.Xn(p_261, ref S[833]) - J.Xn(M_world.LODE_52, ref S[834])), (J.Zn(p_261, ref S[835]) - J.Zn(M_world.LODE_52, ref S[836]))) > 200d))) { continue;
}
Val m_262 = (J.T(out Val t63, J.Get(p_261, N.lodeMag, ref S[837])) ? t63 : J.Set(p_261, N.lodeMag, ref S[844], J.O(L23, "pillar", p_261, (Val)new Three.Vector3(J.X(p_261, ref S[838]), J.Get(p_261, N.@base, ref S[839]), J.Z(p_261, ref S[840])), J.Get(p_261, N.@base, ref S[841]), J.Get(p_261, N.top, ref S[842]), J.Get(p_261, N.r, ref S[843]), Val.Null)));
_ = J.Set(m_262, N.y1, ref S[847], Lib.Max(J.N(J.Add(J.Get(p_261, N.@base, ref S[845]), (Val)(0.5d))), (J.N(J.Get(p_261, N.top, ref S[846])) - 0.3d)));
_ = J.M(out_259, N.push, ref S[848], m_262);
} } }
return out_259;
}
public static Val Lode_33_targetFor(Val self, Val it_263, Val act_264) { Val best_265 = Val.Null;
double bd_266 = PULL_R_19;
{ Arr t64 = J.It(act_264); for (int it64 = 0; it64 < t64.n; it64++) { Val m_267 = t64.a[it64];
{ if (((J.T(J.Get(m_267, N.dock, ref S[849])) && J.T(J.Get(m_267, N.held, ref S[850]))) && !J.Eq(J.Get(m_267, N.held, ref S[851]), it_263))) { continue;
}
if ((J.T(J.Get(it_263, N.crate, ref S[852])) && !J.Eq(J.Get(m_267, N.socket, ref S[853]), default(Val)))) { continue;
}
if ((J.T(J.Get(it_263, N.only, ref S[854])) && !J.T(J.M(it_263, N.only, ref S[855], m_267)))) { continue;
}
double d_268 = J.N(J.M(J.M(self, N.pullPt, ref S[856], m_267, J.Get(it_263, N.pos, ref S[857]), v5_32), N.distanceTo, ref S[858], J.Get(it_263, N.pos, ref S[859])));
if ((d_268 < bd_266)) { _ = (bd_266 = d_268);
_ = (best_265 = m_267);
}
} } }
return best_265;
}
public static Val Lode_33_goalFor(Val self, Val it_269, Val m_270, Val out_271) { if (J.T(J.Get(m_270, N.dock, ref S[860]))) { _ = J.M(out_271, N.copy, ref S[861], J.Get(m_270, N.dock, ref S[862]));
if (J.T(J.Get(it_269, N.crate, ref S[863]))) { _ = J.Set(out_271, N.y, ref S[869], J.Add(J.M(self, N.gy, ref S[864], J.X(out_271, ref S[865]), J.Z(out_271, ref S[866]), (J.Yn(out_271, ref S[867]) + 2d)), J.Get(it_269, N.hh, ref S[868])));
}
return out_271;
}
Val pp_272 = J.M(self, N.pullPt, ref S[870], m_270, J.Get(it_269, N.pos, ref S[871]), out_271);
double dx_273 = (J.Xn(J.Get(it_269, N.pos, ref S[872]), ref S[873]) - J.Xn(pp_272, ref S[874]));
double dz_274 = (J.Zn(J.Get(it_269, N.pos, ref S[875]), ref S[876]) - J.Zn(pp_272, ref S[877]));
double d_275 = (J.T(out double t65, Lib.Hypot(dx_273, dz_274)) ? t65 : 1d);
double rr_276 = ((J.Gn(m_270, N.r, ref S[878]) + J.Gn(it_269, N.half, ref S[879])) + 0.15d);
_ = J.M(out_271, N.set, ref S[880], (J.Xn(pp_272, ref S[881]) + ((dx_273 / d_275) * rr_276)), (J.T(J.Get(it_269, N.crate, ref S[882])) ? 0d : J.Yn(pp_272, ref S[883])), (J.Zn(pp_272, ref S[884]) + ((dz_274 / d_275) * rr_276)));
if (J.T(J.Get(it_269, N.crate, ref S[885]))) { _ = J.Set(out_271, N.y, ref S[892], J.Add(J.M(self, N.gy, ref S[886], J.X(out_271, ref S[887]), J.Z(out_271, ref S[888]), (J.Yn(J.Get(it_269, N.pos, ref S[889]), ref S[890]) + 2d)), J.Get(it_269, N.hh, ref S[891])));
}
return out_271;
}
public static Val Lode_33_stepIron(Val self, Val it_277, Val dt_278, Val act_279) { Val G_280 = J.Get(self, N.G, ref S[893]);
Val m_281 = J.M(self, N.targetFor, ref S[894], it_277, act_279);
if ((J.T(J.Get(it_277, N.held, ref S[895])) && !J.Eq(J.Get(it_277, N.held, ref S[896]), m_281))) { if (J.Eq(J.Get(J.Get(it_277, N.held, ref S[897]), N.held, ref S[898]), it_277)) { _ = J.Set(J.Get(it_277, N.held, ref S[900]), N.held, ref S[901], Val.Null);
}
_ = J.Set(it_277, N.held, ref S[902], Val.Null);
}
if (J.T(m_281)) { _ = J.Set(it_277, N.held, ref S[903], m_281);
if (J.T(J.Get(m_281, N.dock, ref S[904]))) { _ = J.Set(m_281, N.held, ref S[905], it_277);
}
}
_ = J.Set(it_277, N.moving, ref S[906], false);
if (J.T(m_281)) { Val goal_282 = J.M(self, N.goalFor, ref S[907], it_277, m_281, v3_30);
Val d_283 = J.M(goal_282, N.sub, ref S[908], J.Get(it_277, N.pos, ref S[909]));
if (J.T(J.Get(it_277, N.crate, ref S[910]))) { _ = J.Set(d_283, N.y, ref S[911], 0d);
}
double Ld_284 = J.N(J.M(d_283, N.length, ref S[912]));
if ((Ld_284 < 0.05d)) { if (!J.T(J.Get(it_277, N.crate, ref S[913]))) { _ = J.M(J.Get(it_277, N.pos, ref S[914]), N.add, ref S[915], d_283);
}
_ = J.M(J.Get(it_277, N.vel, ref S[916]), N.set, ref S[917], 0d, 0d, 0d);
} else { double want_285 = Lib.Min(VMAX_21, Math.Sqrt(((2d * BRAKE_22) * Ld_284)));
_ = J.M(d_283, N.multiplyScalar, ref S[918], (want_285 / Ld_284));
Val dv_286 = J.M(d_283, N.sub, ref S[919], J.Get(it_277, N.vel, ref S[920]));
double dl_287 = J.N(J.M(dv_286, N.length, ref S[921]));
double mx_288 = ((PULL_A_20 * J.N(dt_278)) * 1.6d);
if ((dl_287 > mx_288)) { _ = J.M(dv_286, N.multiplyScalar, ref S[922], (mx_288 / dl_287));
}
_ = J.M(J.Get(it_277, N.vel, ref S[923]), N.add, ref S[924], dv_286);
_ = J.Set(it_277, N.moving, ref S[929], (J.N(J.M(J.Get(it_277, N.vel, ref S[927]), N.length, ref S[928])) > 0.6d));
if (((J.N(J.M(J.Get(it_277, N.vel, ref S[932]), N.length, ref S[933])) * J.N(dt_278)) >= Ld_284)) { _ = J.M(J.Get(it_277, N.pos, ref S[934]), N.add, ref S[935], J.M(J.M(J.M(v5_32, N.copy, ref S[936], J.Get(it_277, N.vel, ref S[937])), N.normalize, ref S[938]), N.multiplyScalar, ref S[939], Ld_284));
_ = J.M(J.Get(it_277, N.vel, ref S[940]), N.set, ref S[941], 0d, 0d, 0d);
} else { _ = J.M(J.Get(it_277, N.pos, ref S[942]), N.addScaledVector, ref S[943], J.Get(it_277, N.vel, ref S[944]), dt_278);
}
if ((J.T(J.Get(it_277, N.moving, ref S[945])) && (Lib.Random() < (J.N(dt_278) * 14d)))) { Val pp_289 = J.M(self, N.pullPt, ref S[946], m_281, J.Get(it_277, N.pos, ref S[947]), v5_32);
_ = M_fx.spawn_19(J.M(J.M(J.Get(it_277, N.pos, ref S[948]), N.clone, ref S[949]), N.lerp, ref S[950], pp_289, Lib.Random()), J.O(L24, 0d, 0.6d, 0d), J.O(L25, 10143999d, 0.35d, 0.35d));
}
}
} else { if (J.T(J.Get(it_277, N.crate, ref S[951]))) { double sp_290 = Lib.Hypot(J.Xn(J.Get(it_277, N.vel, ref S[952]), ref S[953]), J.Zn(J.Get(it_277, N.vel, ref S[954]), ref S[955]));
if ((sp_290 > 0d)) { double k_291 = (Lib.Max(0d, (sp_290 - (FRIC_23 * J.N(dt_278)))) / sp_290);
_ = J.Set(J.Tmp(out Val t67, J.Get(it_277, N.vel, ref S[956])), N.x, ref S[958], (J.Xn(t67, ref S[957]) * k_291));
_ = J.Set(J.Tmp(out Val t68, J.Get(it_277, N.vel, ref S[959])), N.z, ref S[961], (J.Zn(t68, ref S[960]) * k_291));
}
} else { _ = J.M(J.Get(it_277, N.vel, ref S[962]), N.multiplyScalar, ref S[963], Math.Exp(((-DRAG_24) * J.N(dt_278))));
}
_ = J.M(J.Get(it_277, N.pos, ref S[964]), N.addScaledVector, ref S[965], J.Get(it_277, N.vel, ref S[966]), dt_278);
}
if (J.T(J.Get(it_277, N.crate, ref S[967]))) { Val g_292 = J.M(self, N.gy, ref S[968], J.X(J.Get(it_277, N.pos, ref S[969]), ref S[970]), J.Z(J.Get(it_277, N.pos, ref S[971]), ref S[972]), (J.Yn(J.Get(it_277, N.pos, ref S[973]), ref S[974]) + 1.2d));
if ((J.Eq(g_292, (Val)((-double.PositiveInfinity))) || (J.N(g_292) < ((J.Yn(J.Get(it_277, N.pos, ref S[978]), ref S[979]) - J.Gn(it_277, N.hh, ref S[980])) - 1.5d)))) { _ = J.Set(it_277, N.fallV, ref S[982], ((J.T(out double t69, J.Gn(it_277, N.fallV, ref S[981])) ? t69 : 0d) + (30d * J.N(dt_278))));
_ = J.Set(J.Tmp(out Val t70, J.Get(it_277, N.pos, ref S[983])), N.y, ref S[986], (J.Yn(t70, ref S[984]) - (J.Gn(it_277, N.fallV, ref S[985]) * J.N(dt_278))));
if ((J.Yn(J.Get(it_277, N.pos, ref S[990]), ref S[991]) < (J.Yn(M_world.LODE_52, ref S[992]) - 20d))) { _ = J.M(self, N.home, ref S[993], it_277);
}
} else { _ = J.Set(it_277, N.fallV, ref S[994], 0d);
_ = J.Set(J.Get(it_277, N.pos, ref S[997]), N.y, ref S[998], J.Add(g_292, J.Get(it_277, N.hh, ref S[996])));
}
{ Arr t72 = J.It(J.Get(self, N.cols, ref S[999])); for (int it72 = 0; it72 < t72.n; it72++) { Val c_293 = t72.a[it72];
{ if ((J.N(J.Get(c_293, N.top, ref S[1004])) < ((J.Yn(J.Get(it_277, N.pos, ref S[1005]), ref S[1006]) - J.Gn(it_277, N.hh, ref S[1007])) + 0.3d))) { continue;
}
double dx_294 = (J.Xn(J.Get(it_277, N.pos, ref S[1008]), ref S[1009]) - J.Xn(c_293, ref S[1010]));
double dz_295 = (J.Zn(J.Get(it_277, N.pos, ref S[1011]), ref S[1012]) - J.Zn(c_293, ref S[1013]));
double rr_296 = (J.Gn(c_293, N.r, ref S[1014]) + (J.Gn(it_277, N.half, ref S[1015]) * 0.95d));
double d2_297 = ((dx_294 * dx_294) + (dz_295 * dz_295));
if (((d2_297 < (rr_296 * rr_296)) && (d2_297 > 0.000001d))) { double d_298 = Math.Sqrt(d2_297);
double nx_299 = (dx_294 / d_298);
double nz_300 = (dz_295 / d_298);
_ = J.Set(J.Get(it_277, N.pos, ref S[1018]), N.x, ref S[1019], (J.Xn(c_293, ref S[1017]) + (nx_299 * rr_296)));
_ = J.Set(J.Get(it_277, N.pos, ref S[1022]), N.z, ref S[1023], (J.Zn(c_293, ref S[1021]) + (nz_300 * rr_296)));
double vn_301 = ((J.Xn(J.Get(it_277, N.vel, ref S[1024]), ref S[1025]) * nx_299) + (J.Zn(J.Get(it_277, N.vel, ref S[1026]), ref S[1027]) * nz_300));
if ((vn_301 < 0d)) { _ = J.Set(J.Tmp(out Val t75, J.Get(it_277, N.vel, ref S[1028])), N.x, ref S[1030], (J.Xn(t75, ref S[1029]) - (vn_301 * nx_299)));
_ = J.Set(J.Tmp(out Val t76, J.Get(it_277, N.vel, ref S[1031])), N.z, ref S[1033], (J.Zn(t76, ref S[1032]) - (vn_301 * nz_300)));
}
}
} } }
} else { double g_302 = M_world.groundAt_132(J.Xn(J.Get(it_277, N.pos, ref S[1034]), ref S[1035]), J.Zn(J.Get(it_277, N.pos, ref S[1036]), ref S[1037]), (J.Yn(J.Get(it_277, N.pos, ref S[1038]), ref S[1039]) + 1d));
if (((g_302 != (-double.PositiveInfinity)) && ((J.Yn(J.Get(it_277, N.pos, ref S[1043]), ref S[1044]) - J.Gn(it_277, N.hh, ref S[1045])) < (g_302 + 0.05d)))) { _ = J.Set(J.Get(it_277, N.pos, ref S[1048]), N.y, ref S[1049], ((g_302 + J.Gn(it_277, N.hh, ref S[1047])) + 0.05d));
if ((J.Yn(J.Get(it_277, N.vel, ref S[1052]), ref S[1053]) < 0d)) { _ = J.Set(J.Get(it_277, N.vel, ref S[1055]), N.y, ref S[1056], 0d);
}
}
}
if (J.T(J.Get(it_277, N.crate, ref S[1057]))) { _ = J.Set(J.Get(it_277, N.vel, ref S[1059]), N.y, ref S[1060], 0d);
}
_ = J.M(self, N.place, ref S[1061], it_277);
return default(Val);
}
public static Val Lode_33_home(Val self, Val it_303) { if (J.Eq((J.NN(out Val t80, J.Get(it_303, N.held, ref S[1062])) ? J.Get(t80, N.held, ref S[1063]) : default(Val)), it_303)) { _ = J.Set(J.Get(it_303, N.held, ref S[1065]), N.held, ref S[1066], Val.Null);
}
_ = J.Set(it_303, N.held, ref S[1067], Val.Null);
_ = J.M(J.Get(it_303, N.pos, ref S[1068]), N.copy, ref S[1069], J.Get(it_303, N.home, ref S[1070]));
_ = J.M(J.Get(it_303, N.vel, ref S[1071]), N.set, ref S[1072], 0d, 0d, 0d);
_ = J.Set(it_303, N.fallV, ref S[1073], 0d);
if (J.T(J.Get(it_303, N.homeMag, ref S[1074]))) { _ = J.Set(J.Get(it_303, N.homeMag, ref S[1076]), N.hot, ref S[1077], false);
_ = J.M(self, N.look, ref S[1078], J.Get(it_303, N.homeMag, ref S[1079]));
}
if (J.T(J.Get(it_303, N.crate, ref S[1080]))) { _ = J.Set(J.Get(it_303, N.pos, ref S[1090]), N.y, ref S[1091], J.Add(J.M(self, N.gy, ref S[1082], J.X(J.Get(it_303, N.home, ref S[1083]), ref S[1084]), J.Z(J.Get(it_303, N.home, ref S[1085]), ref S[1086]), (J.Yn(J.Get(it_303, N.home, ref S[1087]), ref S[1088]) + 2d)), J.Get(it_303, N.hh, ref S[1089])));
}
_ = M_fx.burst_22(J.M(J.Get(it_303, N.pos, ref S[1092]), N.clone, ref S[1093]), J.O(L26, 20d, 10143999d, 4d, 0.6d, 0.5d));
_ = J.M(self, N.place, ref S[1094], it_303);
return default(Val);
}
public static Val Lode_33_here(Val self) { return (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[1095]), N.level, ref S[1096]), (Val)("lode")));
}
public static Val Lode_33_heat(Val self, Val m_304) { if (J.T(J.Get(m_304, N.hot, ref S[1097]))) { return default(Val);
}
_ = J.Set(m_304, N.hot, ref S[1098], true);
_ = J.M(self, N.look, ref S[1099], m_304);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.M(self, N.aimPt, ref S[1100], m_304), J.O(L26, 22d, 16747072d, 4d, 0.6d, 0.45d));
_ = J.M(J.Get(self, N.G, ref S[1101]), N.hintOnce, ref S[1102], "lode-heat", "The stone is hot: it lets its iron go, and pulls nothing until Tide cools it.", 8d);
return default(Val);
}
public static Val Lode_33_quench(Val self, Val m_305) { if (!J.T(J.Get(m_305, N.hot, ref S[1103]))) { return default(Val);
}
_ = J.Set(m_305, N.hot, ref S[1104], false);
_ = J.M(self, N.look, ref S[1105], m_305);
if (J.T((J.NN(out Val t84, J.Get(m_305, N.bowl, ref S[1106])) ? J.Get(t84, N.lit, ref S[1107]) : default(Val)))) { _ = J.M(J.Get(m_305, N.bowl, ref S[1108]), N.snuff, ref S[1109]);
}
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_fx.burst_22(J.M(self, N.aimPt, ref S[1110], m_305), J.O(L27, 26d, 15267071d, 4d, 0.8d, 0.6d, 2d));
_ = J.M(J.Get(self, N.G, ref S[1111]), N.hintOnce, ref S[1112], "lode-quench", "Quenched: the stone pulls again.", 6d);
return default(Val);
}
public static Val Lode_33_hitMag(Val self, Val m_306, Val pos_307, Val r_308) { if (!J.Eq(J.Get(m_306, N.socket, ref S[1113]), default(Val))) { return (Val)((J.N(J.M(pos_307, N.distanceTo, ref S[1122], J.M(v3_30, N.set, ref S[1123], J.X(J.Get(m_306, N.pos, ref S[1124]), ref S[1125]), (J.Yn(J.Get(m_306, N.pos, ref S[1126]), ref S[1127]) + 0.45d), J.Z(J.Get(m_306, N.pos, ref S[1128]), ref S[1129])))) < J.N(J.Add((Val)(1.1d), r_308))));
}
return (Val)((((Lib.Hypot((J.Xn(pos_307, ref S[1136]) - J.Xn(J.Get(m_306, N.pos, ref S[1137]), ref S[1138])), (J.Zn(pos_307, ref S[1139]) - J.Zn(J.Get(m_306, N.pos, ref S[1140]), ref S[1141]))) < J.N(J.Add((Val)(0.95d), r_308))) && (J.Yn(pos_307, ref S[1144]) > (J.Gn(m_306, N.y0, ref S[1145]) - 0.5d))) && (J.Yn(pos_307, ref S[1148]) < J.N(J.Add(J.Get(m_306, N.y1, ref S[1149]), (Val)(0.9d))))));
}
public static Val Lode_33_pillarHit(Val self, Val p_309, Val pos_310, Val r_311) { return (Val)((((Lib.Hypot((J.Xn(pos_310, ref S[1155]) - J.Xn(p_309, ref S[1156])), (J.Zn(pos_310, ref S[1157]) - J.Zn(p_309, ref S[1158]))) < J.N(J.Add(J.Add(J.Get(p_309, N.r, ref S[1159]), r_311), (Val)(0.3d)))) && (J.Yn(pos_310, ref S[1162]) > (J.N(J.Get(p_309, N.@base, ref S[1163])) - 0.5d))) && (J.Yn(pos_310, ref S[1166]) < J.N(J.Add(J.Get(p_309, N.top, ref S[1167]), (Val)(0.6d))))));
}
public static Val Lode_33_fireAt(Val self, Val pos_312, Val r_313) { if (!J.T(J.M(self, N.here, ref S[1168]))) { return (Val)(false);
}
Val G_314 = J.Get(self, N.G, ref S[1169]);
Val S_315 = J.Get(J.Get(G_314, N.state, ref S[1170]), N.lode, ref S[1171]);
{ Arr t87 = J.It(J.Get(self, N.lamps, ref S[1172])); for (int it87 = 0; it87 < t87.n; it87++) { Val l_316 = t87.a[it87];
{ if ((!J.T(J.GetK(J.Get(S_315, N.lamps, ref S[1173]), J.Get(l_316, N.i, ref S[1174]))) && (J.N(J.M(pos_312, N.distanceTo, ref S[1178], J.Get(J.Get(l_316, N.lamp, ref S[1179]), N.top, ref S[1180]))) < J.N(J.Add((Val)(1.6d), r_313))))) { _ = J.M(self, N.lightLamp, ref S[1181], J.Get(l_316, N.i, ref S[1182]));
return (Val)(true);
}
} } }
{ Arr t88 = J.It(J.Get(self, N.mags, ref S[1183])); for (int it88 = 0; it88 < t88.n; it88++) { Val m_317 = t88.a[it88];
{ if ((!J.T(J.Get(m_317, N.hot, ref S[1184])) && J.T(J.M(self, N.hitMag, ref S[1185], m_317, pos_312, r_313)))) { _ = J.M(self, N.heat, ref S[1186], m_317);
return (Val)(true);
}
} } }
{ Arr t89 = J.It((J.T(out Val t90, (J.NN(out Val t91, J.Get(G_314, N.spells, ref S[1187])) ? J.Get(t91, N.pillars, ref S[1188]) : default(Val))) ? t90 : J.A())); for (int it89 = 0; it89 < t89.n; it89++) { Val p_318 = t89.a[it89];
{ if ((((J.Gn(p_318, N.life, ref S[1190]) > 0d) && !J.T(J.Get(p_318, N.lodeHot, ref S[1191]))) && J.T(J.M(self, N.pillarHit, ref S[1192], p_318, pos_312, r_313)))) { _ = J.Set(p_318, N.lodeHot, ref S[1193], true);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.M(pos_312, N.clone, ref S[1194]), J.O(L26, 18d, 16747072d, 4d, 0.6d, 0.45d));
_ = J.M(G_314, N.hintOnce, ref S[1195], "lode-pillar-hot", "The pillar is hot now: it lets its iron go.", 7d);
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Lode_33_waterAt(Val self, Val pos_319, Val r_320) { if (!J.T(J.M(self, N.here, ref S[1196]))) { return (Val)(false);
}
Val G_321 = J.Get(self, N.G, ref S[1197]);
bool hit_322 = false;
{ Arr t92 = J.It(J.Get(self, N.mags, ref S[1198])); for (int it92 = 0; it92 < t92.n; it92++) { Val m_323 = t92.a[it92];
{ if ((J.T(J.Get(m_323, N.hot, ref S[1199])) && (J.T(J.M(self, N.hitMag, ref S[1200], m_323, pos_319, J.Add(r_320, (Val)(0.6d)))) || (J.T(J.Get(m_323, N.bowl, ref S[1201])) && (J.N(J.M(pos_319, N.distanceTo, ref S[1205], J.Get(J.Get(m_323, N.bowl, ref S[1206]), N.top, ref S[1207]))) < J.N(J.Add((Val)(1.6d), r_320))))))) { _ = J.M(self, N.quench, ref S[1208], m_323);
_ = (hit_322 = true);
}
} } }
{ Arr t93 = J.It((J.T(out Val t94, (J.NN(out Val t95, J.Get(G_321, N.spells, ref S[1209])) ? J.Get(t95, N.pillars, ref S[1210]) : default(Val))) ? t94 : J.A())); for (int it93 = 0; it93 < t93.n; it93++) { Val p_324 = t93.a[it93];
{ if ((((J.Gn(p_324, N.life, ref S[1212]) > 0d) && J.T(J.Get(p_324, N.lodeHot, ref S[1213]))) && J.T(J.M(self, N.pillarHit, ref S[1214], p_324, pos_319, J.Add(r_320, (Val)(0.4d)))))) { _ = J.Set(p_324, N.lodeHot, ref S[1215], false);
_ = (hit_322 = true);
_ = M_fx.burst_22(J.M(pos_319, N.clone, ref S[1216]), J.O(L26, 16d, 15267071d, 3d, 0.6d, 0.5d));
}
} } }
return (Val)(hit_322);
}
public static Val Lode_33_gust(Val self, Val pl_325, Val f_326) { if ((!J.T(J.M(self, N.here, ref S[1217])) || J.T((J.NN(out Val t96, J.Get(J.Get(self, N.G, ref S[1218]), N.ray, ref S[1219])) ? J.Get(t96, N.riding, ref S[1220]) : default(Val))))) { return default(Val);
}
Val G_327 = J.Get(self, N.G, ref S[1221]);
Val p_328 = J.Get(pl_325, N.pos, ref S[1222]);
Val it_329 = J.M(self, N.rider, ref S[1223]);
double push_330 = 1d;
if (!J.T(it_329)) { double bd_331 = 1000000000d;
{ Arr t97 = J.It(J.Get(self, N.irons, ref S[1224])); for (int it97 = 0; it97 < t97.n; it97++) { Val o_332 = t97.a[it97];
{ double dx_333 = (J.Xn(J.Get(o_332, N.pos, ref S[1225]), ref S[1226]) - J.Xn(p_328, ref S[1227]));
double dz_334 = (J.Zn(J.Get(o_332, N.pos, ref S[1228]), ref S[1229]) - J.Zn(p_328, ref S[1230]));
double d_335 = Lib.Hypot(dx_333, dz_334);
if (((((d_335 < 11d) && (d_335 < bd_331)) && (Math.Abs((J.Yn(J.Get(o_332, N.pos, ref S[1234]), ref S[1235]) - J.Yn(p_328, ref S[1236]))) < 5d)) && ((d_335 < 2.2d) || ((((dx_333 * J.Xn(f_326, ref S[1239])) + (dz_334 * J.Zn(f_326, ref S[1240]))) / d_335) > 0.5d)))) { _ = (bd_331 = d_335);
_ = (it_329 = o_332);
}
} } }
}
if (!J.T(it_329)) { return default(Val);
}
_ = J.Set(J.Tmp(out Val t98, J.Get(it_329, N.vel, ref S[1241])), N.x, ref S[1244], (J.Xn(t98, ref S[1242]) + ((J.Xn(f_326, ref S[1243]) * PUSH_25) * push_330)));
_ = J.Set(J.Tmp(out Val t99, J.Get(it_329, N.vel, ref S[1245])), N.z, ref S[1248], (J.Zn(t99, ref S[1246]) + ((J.Zn(f_326, ref S[1247]) * PUSH_25) * push_330)));
if (J.T(J.Get(it_329, N.crate, ref S[1249]))) { double sp_336 = Lib.Hypot(J.Xn(J.Get(it_329, N.vel, ref S[1250]), ref S[1251]), J.Zn(J.Get(it_329, N.vel, ref S[1252]), ref S[1253]));
if ((sp_336 > 10d)) { _ = J.Set(J.Tmp(out Val t100, J.Get(it_329, N.vel, ref S[1254])), N.x, ref S[1256], (J.Xn(t100, ref S[1255]) * (10d / sp_336)));
_ = J.Set(J.Tmp(out Val t101, J.Get(it_329, N.vel, ref S[1257])), N.z, ref S[1259], (J.Zn(t101, ref S[1258]) * (10d / sp_336)));
}
}
_ = M_fx.burst_22(J.M(J.M(J.Get(it_329, N.pos, ref S[1260]), N.clone, ref S[1261]), N.setY, ref S[1262], ((J.Yn(J.Get(it_329, N.pos, ref S[1263]), ref S[1264]) + J.Gn(it_329, N.hh, ref S[1265])) + 0.3d)), J.O(L28, 10d, 13629183d, 4d, 0.4d, 0.4d, true));
if ((J.T(J.Get(it_329, N.held, ref S[1266])) && J.T(J.M(J.M(self, N.actives, ref S[1267]), N.includes, ref S[1268], J.Get(it_329, N.held, ref S[1269]))))) { _ = J.M(G_327, N.hintOnce, ref S[1270], "lode-held", "The stone pulls it straight back. Heat the stone with Ember to make it let go.", 8d);
}
return default(Val);
}
public static Val Lode_33_terraAt(Val self) { return (Val)(false);
}
public static Val Lode_33_targets(Val self, Val consider_337, Val wantFire_338, Val wantWater_339) { Val p_341 = default(Val);
if (!J.T(J.M(self, N.here, ref S[1271]))) { return default(Val);
}
Val G_340 = J.Get(self, N.G, ref S[1272]);
p_341 = J.Get(J.Get(G_340, N.player, ref S[1273]), N.pos, ref S[1274]);
Val k_342 = (J.T(wantFire_338) ? (Val)("ember") : (J.T(wantWater_339) ? (Val)("tide") : J.Get(J.Get(G_340, N.spells, ref S[1275]), N.kind, ref S[1276])));
Val S_343 = J.Get(J.Get(G_340, N.state, ref S[1277]), N.lode, ref S[1278]);
Val ride_344 = J.M(self, N.rider, ref S[1279]);
bool near_345(Val q_346, double r_347) => ((Lib.Hypot((J.Xn(q_346, ref S[1284]) - J.Xn(p_341, ref S[1285])), (J.Zn(q_346, ref S[1286]) - J.Zn(p_341, ref S[1287]))) < r_347) && (Math.Abs((J.Yn(q_346, ref S[1290]) - J.Yn(p_341, ref S[1291]))) < 9d));
if ((J.Eq(k_342, (Val)("ember")) || J.Eq(k_342, (Val)("fire")))) { { Arr t102 = J.It(J.Get(self, N.lamps, ref S[1292])); for (int it102 = 0; it102 < t102.n; it102++) { Val l_348 = t102.a[it102];
{ if ((!J.T(J.GetK(J.Get(S_343, N.lamps, ref S[1293]), J.Get(l_348, N.i, ref S[1294]))) && near_345(J.Get(J.Get(l_348, N.lamp, ref S[1295]), N.top, ref S[1296]), 16d))) { _ = J.C(consider_337, J.M(J.Get(J.Get(l_348, N.lamp, ref S[1297]), N.top, ref S[1298]), N.clone, ref S[1299]), 0.3d);
}
} } }
{ Arr t103 = J.It(J.Get(self, N.mags, ref S[1300])); for (int it103 = 0; it103 < t103.n; it103++) { Val m_349 = t103.a[it103];
{ if ((!J.T(J.Get(m_349, N.hot, ref S[1301])) && near_345(J.Get(m_349, N.pos, ref S[1302]), 18d))) { Val mine_350 = (J.T(out Val t104, ride_344) ? (Val)(J.Eq(J.Get(ride_344, N.held, ref S[1303]), m_349)) : t104);
Val holds_351 = J.M(J.Get(self, N.irons, ref S[1304]), N.some, ref S[1305], J.F1((_47, o_352) => (Val)(J.Eq(J.Get(o_352, N.held, ref S[1306]), m_349))));
if ((J.T(mine_350) || J.T(holds_351))) { _ = J.C(consider_337, J.M(self, N.aimPt, ref S[1307], m_349), (J.T(mine_350) ? 2.2d : 0.25d));
}
}
} } }
{ Arr t105 = J.It((J.T(out Val t106, (J.NN(out Val t107, J.Get(G_340, N.spells, ref S[1308])) ? J.Get(t107, N.pillars, ref S[1309]) : default(Val))) ? t106 : J.A())); for (int it105 = 0; it105 < t105.n; it105++) { Val q_353 = t105.a[it105];
{ if (((((J.Gn(q_353, N.life, ref S[1311]) > 0d) && !J.T(J.Get(q_353, N.lodeHot, ref S[1312]))) && near_345(q_353, 14d)) && J.T(J.M(J.Get(self, N.irons, ref S[1313]), N.some, ref S[1314], J.F1((_48, o_354) => (Val)(J.Eq((J.NN(out Val t108, J.Get(o_354, N.held, ref S[1315])) ? J.Get(t108, N.pillar, ref S[1316]) : default(Val)), q_353))))))) { _ = J.C(consider_337, (Val)new Three.Vector3(J.X(q_353, ref S[1317]), (J.N(J.Get(q_353, N.top, ref S[1318])) - 1d), J.Z(q_353, ref S[1319])), (J.Eq((J.NN(out Val t110, ride_344) && J.NN(out Val t109, J.Get(t110, N.held, ref S[1320])) ? J.Get(t109, N.pillar, ref S[1321]) : default(Val)), q_353) ? 2.2d : 0.25d));
}
} } }
}
if ((J.Eq(k_342, (Val)("tide")) || J.Eq(k_342, (Val)("water")))) { { Arr t111 = J.It(J.Get(self, N.mags, ref S[1322])); for (int it111 = 0; it111 < t111.n; it111++) { Val m_355 = t111.a[it111];
{ if ((J.T(J.Get(m_355, N.hot, ref S[1323])) && near_345(J.Get(m_355, N.pos, ref S[1324]), 24d))) { _ = J.C(consider_337, J.M(self, N.aimPt, ref S[1325], m_355), 0.35d);
}
} } }
{ Arr t112 = J.It(J.Get(self, N.mags, ref S[1326])); for (int it112 = 0; it112 < t112.n; it112++) { Val m_356 = t112.a[it112];
{ if (((J.T(J.Get(m_356, N.hot, ref S[1327])) && J.T((J.NN(out Val t113, J.Get(m_356, N.bowl, ref S[1328])) ? J.Get(t113, N.lit, ref S[1329]) : default(Val)))) && near_345(J.Get(J.Get(m_356, N.bowl, ref S[1330]), N.top, ref S[1331]), 24d))) { _ = J.C(consider_337, J.M(J.Get(J.Get(m_356, N.bowl, ref S[1332]), N.top, ref S[1333]), N.clone, ref S[1334]), 0.3d);
}
} } }
{ Arr t114 = J.It((J.T(out Val t115, (J.NN(out Val t116, J.Get(G_340, N.spells, ref S[1335])) ? J.Get(t116, N.pillars, ref S[1336]) : default(Val))) ? t115 : J.A())); for (int it114 = 0; it114 < t114.n; it114++) { Val q_357 = t114.a[it114];
{ if ((((J.Gn(q_357, N.life, ref S[1338]) > 0d) && J.T(J.Get(q_357, N.lodeHot, ref S[1339]))) && near_345(q_357, 14d))) { _ = J.C(consider_337, (Val)new Three.Vector3(J.X(q_357, ref S[1340]), (J.N(J.Get(q_357, N.top, ref S[1341])) - 1d), J.Z(q_357, ref S[1342])), 0.3d);
}
} } }
}
if ((J.Eq(k_342, (Val)("gale")) && !J.T(ride_344))) { { Arr t117 = J.It(J.Get(self, N.irons, ref S[1343])); for (int it117 = 0; it117 < t117.n; it117++) { Val o_358 = t117.a[it117];
{ if ((near_345(J.Get(o_358, N.pos, ref S[1344]), 10d) && !(((J.T(J.Get(o_358, N.held, ref S[1345])) && !J.T(J.Get(J.Get(o_358, N.held, ref S[1346]), N.hot, ref S[1347]))) && !J.T(J.Get(J.Get(o_358, N.held, ref S[1348]), N.pillar, ref S[1349]))) && J.T(J.Get(J.Get(o_358, N.held, ref S[1350]), N.dock, ref S[1351]))))) { _ = J.C(consider_337, J.M(J.M(J.Get(o_358, N.pos, ref S[1352]), N.clone, ref S[1353]), N.setY, ref S[1354], (J.Yn(J.Get(o_358, N.pos, ref S[1355]), ref S[1356]) + J.Gn(o_358, N.hh, ref S[1357]))), 0.15d);
}
} } }
}
return default(Val);
}
public static Val Lode_33_solidHit(Val self, Val pos_359) { if (!J.T(J.M(self, N.here, ref S[1358]))) { return (Val)(false);
}
{ Arr t118 = J.It(J.Get(self, N.mags, ref S[1359])); for (int it118 = 0; it118 < t118.n; it118++) { Val m_360 = t118.a[it118];
{ if ((J.Eq(J.Get(m_360, N.socket, ref S[1360]), default(Val)) && J.T(J.M(self, N.hitMag, ref S[1361], m_360, pos_359, 0d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Lode_33_pound(Val self) { return default(Val);
}
public static Val Lode_33_interact(Val self) { return Val.Null;
}
public static Val Lode_33_lights(Val self) { return J.M(J.Get(self, N.lamps, ref S[1362]), N.map, ref S[1363], J.F1((_53, l_361) => J.Get(l_361, N.lamp, ref S[1364])));
}
public static Val Lode_33_lightLamp(Val self, Val i_362) { Val G_363 = J.Get(self, N.G, ref S[1365]);
Val S_364 = J.Get(J.Get(G_363, N.state, ref S[1366]), N.lode, ref S[1367]);
Val l_365 = J.GetK(J.Get(self, N.lamps, ref S[1368]), i_362);
if ((!J.T(l_365) || J.T(J.GetK(J.Get(S_364, N.lamps, ref S[1369]), i_362)))) { return default(Val);
}
_ = J.SetK(J.Get(S_364, N.lamps, ref S[1371]), i_362, 1d);
_ = J.M(J.Get(l_365, N.lamp, ref S[1372]), N.light, ref S[1373], G_363, true);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.Get(J.Get(l_365, N.lamp, ref S[1374]), N.top, ref S[1375]), J.O(L27, 60d, 10141951d, 8d, 1.1d, 0.5d, 3d));
double n_366 = J.Len(J.M(J.Get(S_364, N.lamps, ref S[1376]), N.filter, ref S[1377], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[1378]), N.setProgress, ref S[1379], n_366);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_input.rumble_8(0.8d, 0.6d, 300d);
if ((n_366 < 3d)) { _ = J.M(J.Get(G_363, N.ui, ref S[1380]), N.banner, ref S[1381], "a beacon burns", string.Concat(J.S(n_366), " of 3"), "Its light finds the heart");
_ = J.M(J.Get(G_363, N.ui, ref S[1382]), N.objective, ref S[1383], string.Concat("Light the three beacons of Lodemoor &nbsp; ", J.S(n_366), " / 3"), 9d);
} else { _ = J.M(J.Get(G_363, N.ui, ref S[1384]), N.banner, ref S[1385], "all three burn", "The Lode Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_363, N.ui, ref S[1386]), N.objective, ref S[1387], "The Lode Heart is ready: go to it", 12d);
}
_ = J.M(G_363, N.save, ref S[1388]);
return default(Val);
}
public static Val Lode_33_restore(Val self) { Val G_367 = default(Val);
Val S_368 = default(Val);
G_367 = J.Get(self, N.G, ref S[1389]);
S_368 = J.Get(J.Get(G_367, N.state, ref S[1390]), N.lode, ref S[1391]);
_ = J.M(J.Get(self, N.lamps, ref S[1392]), N.forEach, ref S[1393], J.F2((_56, l_369, i_370) => { if (J.T(J.GetK(J.Get(S_368, N.lamps, ref S[1394]), i_370))) { _ = J.M(J.Get(l_369, N.lamp, ref S[1395]), N.light, ref S[1396], G_367, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[1397]), N.setProgress, ref S[1398], J.Len(J.M(J.Get(S_368, N.lamps, ref S[1399]), N.filter, ref S[1400], Lib.g_Boolean)));
return default(Val);
}
public static Val Lode_33_inFlight(Val self) { return (Val)(J.Len(J.M(J.Get(self, N.irons, ref S[1401]), N.filter, ref S[1402], J.F1((_58, o_371) => J.Get(o_371, N.moving, ref S[1403])))));
}
public static Val Lode_33_pillarPull(Val self) { double best_372 = 0d;
Val n_373 = Lib.New_Map();
{ Arr t120 = J.It(J.Get(self, N.irons, ref S[1404])); for (int it120 = 0; it120 < t120.n; it120++) { Val o_374 = t120.a[it120];
{ if ((J.T((J.NN(out Val t121, J.Get(o_374, N.held, ref S[1405])) ? J.Get(t121, N.pillar, ref S[1406]) : default(Val))) && (J.T(J.Get(o_374, N.moving, ref S[1407])) || (J.N(J.M(J.Get(o_374, N.vel, ref S[1410]), N.lengthSq, ref S[1411])) < 0.01d)))) { _ = J.M(n_373, N.set, ref S[1412], J.Get(o_374, N.held, ref S[1413]), J.Add((J.T(out Val t122, J.M(n_373, N.get, ref S[1414], J.Get(o_374, N.held, ref S[1415]))) ? t122 : (Val)(0d)), (Val)(1d)));
}
} } }
{ Arr t123 = J.It(J.M(n_373, N.values, ref S[1416])); for (int it123 = 0; it123 < t123.n; it123++) { Val v_375 = t123.a[it123];
{ _ = (best_372 = Lib.Max(best_372, J.N(v_375)));
} } }
return (Val)(best_372);
}
public static Val Lode_33_platePressed(Val self, Val pl_376) { Val G_377 = J.Get(self, N.G, ref S[1417]);
Val p_378 = J.Get(J.Get(G_377, N.player, ref S[1418]), N.pos, ref S[1419]);
if (((J.T(J.Get(J.Get(G_377, N.player, ref S[1420]), N.grounded, ref S[1421])) && (Lib.Hypot((J.Xn(p_378, ref S[1429]) - J.Xn(J.Get(pl_376, N.pos, ref S[1430]), ref S[1431])), (J.Zn(p_378, ref S[1432]) - J.Zn(J.Get(pl_376, N.pos, ref S[1433]), ref S[1434]))) < J.Gn(pl_376, N.r, ref S[1435]))) && (Math.Abs((J.Yn(p_378, ref S[1439]) - J.Yn(J.Get(pl_376, N.pos, ref S[1440]), ref S[1441]))) < 1d))) { return (Val)(true);
}
return J.M(J.Get(self, N.irons, ref S[1442]), N.some, ref S[1443], J.F1((_61, o_379) => (J.T(out Val t124, (J.T(out Val t125, J.Get(o_379, N.crate, ref S[1444])) ? (Val)((Lib.Hypot((J.Xn(J.Get(o_379, N.pos, ref S[1454]), ref S[1455]) - J.Xn(J.Get(pl_376, N.pos, ref S[1456]), ref S[1457])), (J.Zn(J.Get(o_379, N.pos, ref S[1458]), ref S[1459]) - J.Zn(J.Get(pl_376, N.pos, ref S[1460]), ref S[1461]))) < J.Gn(pl_376, N.r, ref S[1462]))) : t125)) ? (Val)((Math.Abs(((J.Yn(J.Get(o_379, N.pos, ref S[1468]), ref S[1469]) - J.Gn(o_379, N.hh, ref S[1470])) - J.Yn(J.Get(pl_376, N.pos, ref S[1471]), ref S[1472]))) < 1d)) : t124)));
}
public static Val Lode_33_inCourt(Val self, Val p_380) { Val K_381 = J.Get(self, N.court, ref S[1473]);
double h_382 = J.Gn(self, N.courtH, ref S[1474]);
return (Val)(((Math.Abs((J.Xn(p_380, ref S[1477]) - J.Xn(K_381, ref S[1478]))) < h_382) && (Math.Abs((J.Zn(p_380, ref S[1481]) - J.Zn(K_381, ref S[1482]))) < h_382)));
}
public static Val Lode_33_update(Val self, Val dt_383) { Val p_387 = default(Val);
Val G_384 = J.Get(self, N.G, ref S[1483]);
_ = J.Set(self, N.t, ref S[1485], J.Add(J.Get(self, N.t, ref S[1484]), dt_383));
_ = J.M(J.Get(self, N.heart, ref S[1486]), N.update, ref S[1487], dt_383, G_384);
{ Arr t127 = J.It(J.Get(self, N.lamps, ref S[1488])); for (int it127 = 0; it127 < t127.n; it127++) { Val l_390 = t127.a[it127];
{ if (J.Is1(out Val t128, J.Get(l_390, N.lamp, ref S[1489])) && J.NN(out Val t129, J.Get(t128, N.update, ref S[1490]))) { _ = J.CS(t129, t128, dt_383, G_384); }
} } }
{ Arr t130 = J.It(J.Get(self, N.mags, ref S[1491])); for (int it130 = 0; it130 < t130.n; it130++) { Val m_391 = t130.a[it130];
{ if (J.NN(out Val t131, J.Get(m_391, N.bowl, ref S[1492])) && J.NN(out Val t132, J.Get(t131, N.update, ref S[1493]))) { _ = J.CS(t132, t131, dt_383, G_384); }
} } }
if (!J.T(J.M(self, N.here, ref S[1494]))) { return default(Val);
}
Val S_385 = J.Get(J.Get(G_384, N.state, ref S[1495]), N.lode, ref S[1496]);
Val pl_386 = J.Get(G_384, N.player, ref S[1497]);
p_387 = J.Get(pl_386, N.pos, ref S[1498]);
if (!J.T(J.Get(self, N.cols, ref S[1499]))) { _ = J.Set(self, N.cols, ref S[1510], J.M(M_world.colliders_141, N.filter, ref S[1500], J.F1((_64, c_392) => (Val)(((Lib.Hypot((J.Xn(c_392, ref S[1505]) - J.Xn(M_world.LODE_52, ref S[1506])), (J.Zn(c_392, ref S[1507]) - J.Zn(M_world.LODE_52, ref S[1508]))) < 130d) && !J.T(J.Get(c_392, N.camOnly, ref S[1509])))))));
}
Val act_388 = J.M(self, N.actives, ref S[1511]);
{ Arr t134 = J.It(J.Get(self, N.irons, ref S[1512])); for (int it134 = 0; it134 < t134.n; it134++) { Val it_393 = t134.a[it134];
{ _ = J.M(self, N.stepIron, ref S[1513], it_393, dt_383, act_388);
} } }
{ double a_394 = 0d;
for (; (a_394 < J.Len(J.Get(self, N.irons, ref S[1515]))); a_394++) { { Val A_395 = J.At(J.Get(self, N.irons, ref S[1516]), a_394);
if (!J.T(J.Get(A_395, N.crate, ref S[1517]))) { continue;
}
{ double b_396 = (a_394 + 1d);
for (; (b_396 < J.Len(J.Get(self, N.irons, ref S[1519]))); b_396++) { { Val B_397 = J.At(J.Get(self, N.irons, ref S[1520]), b_396);
if (!J.T(J.Get(B_397, N.crate, ref S[1521]))) { continue;
}
double dx_398 = (J.Xn(J.Get(B_397, N.pos, ref S[1522]), ref S[1523]) - J.Xn(J.Get(A_395, N.pos, ref S[1524]), ref S[1525]));
double dz_399 = (J.Zn(J.Get(B_397, N.pos, ref S[1526]), ref S[1527]) - J.Zn(J.Get(A_395, N.pos, ref S[1528]), ref S[1529]));
double rr_400 = ((J.Gn(A_395, N.half, ref S[1530]) + J.Gn(B_397, N.half, ref S[1531])) * 1.05d);
double d2_401 = ((dx_398 * dx_398) + (dz_399 * dz_399));
if (((d2_401 < (rr_400 * rr_400)) && (d2_401 > 0.000001d))) { double d_402 = Math.Sqrt(d2_401);
double k_403 = (((rr_400 - d_402) / 2d) / d_402);
_ = J.Set(J.Tmp(out Val t135, J.Get(A_395, N.pos, ref S[1532])), N.x, ref S[1534], (J.Xn(t135, ref S[1533]) - (dx_398 * k_403)));
_ = J.Set(J.Tmp(out Val t136, J.Get(A_395, N.pos, ref S[1535])), N.z, ref S[1537], (J.Zn(t136, ref S[1536]) - (dz_399 * k_403)));
_ = J.Set(J.Tmp(out Val t137, J.Get(B_397, N.pos, ref S[1538])), N.x, ref S[1540], (J.Xn(t137, ref S[1539]) + (dx_398 * k_403)));
_ = J.Set(J.Tmp(out Val t138, J.Get(B_397, N.pos, ref S[1541])), N.z, ref S[1543], (J.Zn(t138, ref S[1542]) + (dz_399 * k_403)));
_ = J.M(self, N.place, ref S[1544], A_395);
_ = J.M(self, N.place, ref S[1545], B_397);
}
} } }
if (((J.Yn(p_387, ref S[1549]) < (J.N(J.Get(J.Get(A_395, N.pf, ref S[1550]), N.top, ref S[1551])) - 0.35d)) && (J.Yn(p_387, ref S[1556]) > ((J.Yn(J.Get(A_395, N.pos, ref S[1557]), ref S[1558]) - J.Gn(A_395, N.hh, ref S[1559])) - 1.6d)))) { double dx_404 = (J.Xn(p_387, ref S[1560]) - J.Xn(J.Get(A_395, N.pos, ref S[1561]), ref S[1562]));
double dz_405 = (J.Zn(p_387, ref S[1563]) - J.Zn(J.Get(A_395, N.pos, ref S[1564]), ref S[1565]));
double rr_406 = ((J.Gn(A_395, N.half, ref S[1566]) * 1.15d) + 0.4d);
double d2_407 = ((dx_404 * dx_404) + (dz_405 * dz_405));
if (((d2_407 < (rr_406 * rr_406)) && (d2_407 > 0.000001d))) { double d_408 = Math.Sqrt(d2_407);
_ = J.Set(p_387, N.x, ref S[1569], (J.Xn(J.Get(A_395, N.pos, ref S[1567]), ref S[1568]) + ((dx_404 / d_408) * rr_406)));
_ = J.Set(p_387, N.z, ref S[1572], (J.Zn(J.Get(A_395, N.pos, ref S[1570]), ref S[1571]) + ((dz_405 / d_408) * rr_406)));
}
}
} } }
{ Arr t139 = J.It(J.Get(self, N.rings, ref S[1573])); for (int it139 = 0; it139 < t139.n; it139++) { Val m_409 = t139.a[it139];
{ double d_410 = Lib.Hypot((J.Xn(p_387, ref S[1574]) - J.Xn(J.Get(m_409, N.pos, ref S[1575]), ref S[1576])), (J.Zn(p_387, ref S[1577]) - J.Zn(J.Get(m_409, N.pos, ref S[1578]), ref S[1579])));
double want_411 = (J.T(J.Get(m_409, N.hot, ref S[1580])) ? 0d : (0.32d * (1d - Lib.Min(1d, Lib.Max(0d, ((d_410 - 18d) / 14d))))));
_ = J.Set(J.Tmp(out Val t140, J.Get(J.Get(m_409, N.ring, ref S[1581]), N.material, ref S[1582])), N.opacity, ref S[1587], J.Add(J.Get(t140, N.opacity, ref S[1583]), (Val)(((want_411 - J.N(J.Get(J.Get(J.Get(m_409, N.ring, ref S[1584]), N.material, ref S[1585]), N.opacity, ref S[1586]))) * Lib.Min(1d, (J.N(dt_383) * 4d))))));
_ = J.Set(J.Get(m_409, N.ring, ref S[1595]), N.visible, ref S[1596], (J.N(J.Get(J.Get(J.Get(m_409, N.ring, ref S[1592]), N.material, ref S[1593]), N.opacity, ref S[1594])) > 0.01d));
} } }
{ Arr t142 = J.It(J.Get(self, N.mags, ref S[1597])); for (int it142 = 0; it142 < t142.n; it142++) { Val m_412 = t142.a[it142];
{ double k_413 = (J.T(J.Get(m_412, N.hot, ref S[1598])) ? (0.9d + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[1599])) * 6d) + J.Xn(J.Get(m_412, N.pos, ref S[1600]), ref S[1601]))) * 0.15d)) : ((0.6d + (J.T(J.M(J.Get(self, N.irons, ref S[1602]), N.some, ref S[1603], J.F1((_65, o_414) => (J.T(out Val t143, (Val)(J.Eq(J.Get(o_414, N.held, ref S[1604]), m_412))) ? J.Get(o_414, N.moving, ref S[1605]) : t143)))) ? 0.5d : 0d)) + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[1606])) * 2d) + J.Zn(J.Get(m_412, N.pos, ref S[1607]), ref S[1608]))) * 0.1d)));
_ = J.Set(J.Get(J.Get(m_412, N.glow, ref S[1611]), N.material, ref S[1612]), N.opacity, ref S[1613], k_413);
} } }
{ bool both_415 = true;
{ Arr t145 = J.It(J.Get(self, N.plates, ref S[1614])); for (int it145 = 0; it145 < t145.n; it145++) { Val q_418 = t145.a[it145];
{ Val d_419 = J.M(self, N.platePressed, ref S[1615], q_418);
_ = J.Set(q_418, N.down, ref S[1616], d_419);
_ = J.Set(J.Get(J.Get(q_418, N.top, ref S[1619]), N.position, ref S[1620]), N.y, ref S[1621], (J.T(d_419) ? 0.08d : 0.2d));
_ = J.M(J.Get(J.Get(J.Get(q_418, N.mark, ref S[1622]), N.material, ref S[1623]), N.color, ref S[1624]), N.setHex, ref S[1625], (J.T(d_419) ? 16765024d : 8041727d));
if (!J.T(d_419)) { _ = (both_415 = false);
}
} } }
Val open_416 = (J.T(out Val t147, (J.T(out Val t148, (Val)(both_415)) ? t148 : J.At(J.Get(S_385, N.lamps, ref S[1626]), 0d))) ? t147 : J.M(self, N.inCourt, ref S[1627], p_387));
double was_417 = J.Gn(self, N.gateK, ref S[1628]);
_ = J.Set(self, N.gateK, ref S[1630], Lib.Max(0d, Lib.Min(1d, (J.Gn(self, N.gateK, ref S[1629]) + (J.N((J.T(open_416) ? dt_383 : (Val)((-J.N(dt_383))))) * 0.9d)))));
_ = J.Set(J.Get(J.Get(self, N.portcullis, ref S[1636]), N.position, ref S[1637]), N.y, ref S[1638], (J.Yn(J.Get(self, N.court, ref S[1633]), ref S[1634]) + (J.Gn(self, N.gateK, ref S[1635]) * (GATE_H_27 - 0.3d))));
{ Arr t150 = J.It(J.Get(self, N.gateCols, ref S[1639])); for (int it150 = 0; it150 < t150.n; it150++) { Val c_420 = t150.a[it150];
{ _ = J.Set(c_420, N.top, ref S[1644], ((J.Gn(self, N.gateK, ref S[1641]) > 0.75d) ? (-1000000000d) : (J.Yn(J.Get(self, N.court, ref S[1642]), ref S[1643]) + GATE_H_27)));
} } }
if (((was_417 == 0d) && (J.Gn(self, N.gateK, ref S[1646]) > 0d))) { _ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.M(G_384, N.hintOnce, ref S[1647], "lode-gate", "Both plates are held: the portcullis rises.", 7d);
}
}
{ Val sk_421 = J.M(J.Get(self, N.irons, ref S[1648]), N.find, ref S[1649], J.F1((_66, o_423) => (Val)(J.Eq(J.Get(o_423, N.key, ref S[1650]), (Val)("skiff")))));
bool atHome_422 = (J.Eq(J.Get(sk_421, N.held, ref S[1651]), J.Get(J.Get(self, N.ferry, ref S[1652]), N.D0, ref S[1653])) && (J.N(J.M(J.Get(sk_421, N.pos, ref S[1657]), N.distanceTo, ref S[1658], J.Get(sk_421, N.home, ref S[1659]))) < 0.3d));
if ((((!atHome_422 && !J.Eq(J.M(self, N.rider, ref S[1660]), sk_421)) && J.T(J.Get(pl_386, N.grounded, ref S[1661]))) && (J.N(J.M(J.Get(sk_421, N.pos, ref S[1664]), N.distanceTo, ref S[1665], p_387)) > 26d))) { _ = J.Set(sk_421, N.idleT, ref S[1667], J.Add(J.Get(sk_421, N.idleT, ref S[1666]), dt_383));
if ((J.N(J.Get(sk_421, N.idleT, ref S[1669])) > 4d)) { _ = J.Set(sk_421, N.idleT, ref S[1670], 0d);
_ = J.M(self, N.home, ref S[1671], sk_421);
}
} else { _ = J.Set(sk_421, N.idleT, ref S[1672], 0d);
}
}
{ Arr t151 = J.It(J.Get(self, N.irons, ref S[1673])); for (int it151 = 0; it151 < t151.n; it151++) { Val it_424 = t151.a[it151];
{ if ((((((!J.Eq(J.Get(it_424, N.key, ref S[1674]), (Val)("skiff")) && !J.T(J.Get(it_424, N.held, ref S[1675]))) && !J.T(J.Get(it_424, N.moving, ref S[1676]))) && (J.N(J.M(J.Get(it_424, N.vel, ref S[1679]), N.lengthSq, ref S[1680])) < 0.01d)) && (J.N(J.M(J.Get(it_424, N.pos, ref S[1684]), N.distanceTo, ref S[1685], J.Get(it_424, N.home, ref S[1686]))) > 3d)) && (J.N(J.M(J.Get(it_424, N.pos, ref S[1689]), N.distanceTo, ref S[1690], p_387)) > 40d))) { _ = J.Set(it_424, N.idleT, ref S[1692], J.Add(J.Get(it_424, N.idleT, ref S[1691]), dt_383));
if ((J.N(J.Get(it_424, N.idleT, ref S[1694])) > 8d)) { _ = J.Set(it_424, N.idleT, ref S[1695], 0d);
_ = J.M(self, N.home, ref S[1696], it_424);
}
} else if (!J.Eq(J.Get(it_424, N.key, ref S[1697]), (Val)("skiff"))) { _ = J.Set(it_424, N.idleT, ref S[1698], 0d);
}

} } }
if (((J.T(J.Get(self, N.hobb, ref S[1699])) && !J.T(J.Get(S_385, N.hobb, ref S[1700]))) && J.T(J.M(J.Get(J.Get(self, N.hobb, ref S[1701]), N.chests, ref S[1702]), N.every, ref S[1703], J.F1((_67, c_425) => (Val)(((J.Eq(J.Get(c_425, N.held, ref S[1704]), J.Get(J.Get(self, N.hobb, ref S[1705]), N.H, ref S[1706])) && !J.T(J.Get(c_425, N.moving, ref S[1707]))) && (J.N(J.M(J.Get(c_425, N.pos, ref S[1713]), N.distanceTo, ref S[1714], J.Get(J.Get(J.Get(self, N.hobb, ref S[1715]), N.H, ref S[1716]), N.pos, ref S[1717]))) < 2.8d)))))))) { _ = J.Set(S_385, N.hobb, ref S[1718], 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = J.M(G_384, N.save, ref S[1719]);
}
if ((J.N(J.M(self, N.pillarPull, ref S[1721])) >= 3d)) { _ = J.Set(self, N.drawAt, ref S[1723], J.Get(self, N.t, ref S[1722]));
}
Val near_389(Val q_426, double r_427, double dy_428) => (J.T(out Val t153, (J.T(out Val t154, q_426) ? (Val)((Lib.Hypot((J.Xn(p_387, ref S[1728]) - J.Xn(q_426, ref S[1729])), (J.Zn(p_387, ref S[1730]) - J.Zn(q_426, ref S[1731]))) < r_427)) : t154)) ? (Val)((Math.Abs((J.Yn(p_387, ref S[1734]) - J.Yn(q_426, ref S[1735]))) < dy_428)) : t153);
if (J.T(J.M(J.Get(self, N.mags, ref S[1736]), N.some, ref S[1737], J.F1((_69, m_429) => (J.T(out Val t155, J.Get(m_429, N.ring, ref S[1738])) ? near_389(J.Get(m_429, N.pos, ref S[1739]), 10d, 8d) : t155))))) { _ = J.M(G_384, N.hintOnce, ref S[1740], "lode-stone", "A lodestone. It pulls iron within its ring: crates slide to it, slabs float to it. Ember heats a stone and it lets go; Tide cools it again. A gust pushes iron.", 14d);
}
if ((!J.T(J.At(J.Get(S_385, N.lamps, ref S[1741]), 0d)) && J.T(near_389(J.Get(J.At(J.Get(self, N.plates, ref S[1742]), 0d), N.pos, ref S[1743]), 9d, 8d)))) { _ = J.M(G_384, N.hintOnce, ref S[1744], "lode-plates", "Two plates before the portcullis. A crate on each would hold them down. The fire beside that stone keeps it hot.", 10d);
}
if ((!J.T(J.At(J.Get(S_385, N.lamps, ref S[1745]), 1d)) && J.T(near_389(J.Get(J.Get(J.Get(self, N.ferry, ref S[1746]), N.D0, ref S[1747]), N.pos, ref S[1748]), 9d, 8d)))) { _ = J.M(G_384, N.hintOnce, ref S[1749], "lode-ferry", "An iron skiff, held by the stone at the edge. Stand on it and heat the stone that holds you: the next stone pulls you on.", 11d);
}
if ((!J.T(J.At(J.Get(S_385, N.lamps, ref S[1750]), 2d)) && J.T(near_389(J.Get(self, N.crag, ref S[1751]), ((J.Gn(J.Get(M_world.LD_95, N.crag, ref S[1752]), N.r, ref S[1753]) * J.N(J.Get(J.Get(self, N.isl, ref S[1754]), N.S, ref S[1755]))) + 10d), 12d)))) { _ = J.M(G_384, N.hintOnce, ref S[1756], "lode-crag", "No way up the crag, but three sockets in its face. Iron slabs pulled into them would make a stair.", 10d);
}
if (((J.T(J.Get(self, N.hobb, ref S[1757])) && !J.T(J.Get(S_385, N.hobb, ref S[1758]))) && J.T(near_389(J.Get(J.Get(self, N.hobb, ref S[1759]), N.at, ref S[1760]), 8d, 8d)))) { _ = J.M(G_384, N.hintOnce, ref S[1761], "lode-hobb", "Hobb's barrow stone is hot from his forge. Cool it, then bring his chests within its reach.", 9d);
}
if (J.T(near_389(J.Get(self, N.arch, ref S[1762]), 12d, 8d))) { _ = J.M(G_384, N.hintOnce, ref S[1763], "lode-arch", "A stone in the lintel, with a socket beside the top. A slab would carry you up, if it were near enough to be pulled.", 10d);
}
return default(Val);
}
public static Val mulberry_34(double seed_430) { double a_431 = default(double);
a_431 = (double)((uint)J.I(seed_430) >> (J.I(0d) & 31));
return J.F0((_71) => { _ = (a_431 = (double)(J.I((a_431 + 1831565813d)) | J.I(0d)));
double t_432 = Lib.Imul((double)(J.I(a_431) ^ J.I((double)((uint)J.I(a_431) >> (J.I(15d) & 31)))), (double)(J.I(1d) | J.I(a_431)));
_ = (t_432 = (double)(J.I((t_432 + Lib.Imul((double)(J.I(t_432) ^ J.I((double)((uint)J.I(t_432) >> (J.I(7d) & 31)))), (double)(J.I(61d) | J.I(t_432))))) ^ J.I(t_432)));
return (Val)(((double)((uint)J.I((double)(J.I(t_432) ^ J.I((double)((uint)J.I(t_432) >> (J.I(14d) & 31))))) >> (J.I(0d) & 31)) / 4294967296d));
});
}
}
}

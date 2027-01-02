// Written by unity/tools/translate from src/trun.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_trun {
static readonly Site[] S = new Site[1682];
static readonly Lit L0 = new Lit(N.STEAM_T, N.PUSH, N.KICK_UP, N.GR, N.RAIL_H, N.FLOOR, N.CART_R);
static readonly Lit L1 = new Lit(N.color, N.emissive);
static readonly Lit L2 = new Lit(N.color);
static readonly Lit L3 = new Lit(N.sw, N.opts);
static readonly Lit L4 = new Lit(N.rail, N.end);
static readonly Lit L5 = new Lit(N.s0, N.s1, N.mid);
static readonly Lit L6 = new Lit(N.tr, N.A, N.B, N.C, N.D);
static readonly Lit L7 = new Lit(N.E, N.T, N.K);
static readonly Lit L8 = new Lit(N.tub, N.side, N.end, N.wheel, N.kettle, N.chim);
static readonly Lit L9 = new Lit(N.parcels);
static readonly Lit L10 = new Lit(N.i, N.pos, N.lamp);
static readonly Lit L11 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L12 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L13 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L14 = new Lit(N.id, N.pts, N.cum, N.len, N.a, N.b);
static readonly Lit L15 = new Lit(N.k, N.m);
static readonly Lit L16 = new Lit(N.i, N.pos, N.arm, N.arrow, N.dirs, N.r);
static readonly Lit L17 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vx, N.vz, N.cart);
static readonly Lit L18 = new Lit(N.key, N.rail, N.s, N.v, N.held, N.home, N.water, N.steamT, N.dir, N.mesh, N.body, N.wheels, N.kettle, N.fire, N.glow, N.waterM, N.pf, N.off, N.pos, N.prev, N.yaw, N.rideT, N.roll, N.parcels, N.flat);
static readonly Lit L19 = new Lit(N.rail, N.s);
static readonly Lit L20 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L21 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L22 = new Lit(N.x, N.y, N.z);
static readonly Lit L23 = new Lit(N.color, N.life, N.size);
static readonly Lit L24 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
public static double GR_19;
public static double FRIC_20;
public static double STATIC_21;
public static double STEAM_T_22;
public static double STEAM_V_23;
public static double STEAM_A_24;
public static double PUSH_25;
public static double VMAX_26;
public static double KICK_UP_27;
public static double KICK_H_28;
public static double THROW_V_29;
public static double RAIL_H_30;
public static double FLOOR_31;
public static double CART_R_32;
public static double STEP_33;
public static Val RAIL_34;
public static Val v3_35;
public static Val v4_36;
public static Val q4_37;
public static Val m4_38;
public static Val sc3_39;
public static Val up3_40;
public static readonly Cls Trun_41 = new Cls("Trun");
static Arr kept296;
static Arr kept297;
static Arr kept298;
static Arr kept299;
static Arr kept300;
static Arr kept301;
static Arr kept302;
static Arr kept303;
static Arr kept304;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; GR_19 = default(double); FRIC_20 = default(double); STATIC_21 = default(double); STEAM_T_22 = default(double); STEAM_V_23 = default(double); STEAM_A_24 = default(double); PUSH_25 = default(double); VMAX_26 = default(double); KICK_UP_27 = default(double); KICK_H_28 = default(double); THROW_V_29 = default(double); RAIL_H_30 = default(double); FLOOR_31 = default(double); CART_R_32 = default(double); STEP_33 = default(double); RAIL_34 = default(Val); v3_35 = default(Val); v4_36 = default(Val); q4_37 = default(Val); m4_38 = default(Val); sc3_39 = default(Val); up3_40 = default(Val); }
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
GR_19 = 16d;
FRIC_20 = 0.35d;
STATIC_21 = 0.08d;
STEAM_T_22 = 22d;
STEAM_V_23 = 9d;
STEAM_A_24 = 12d;
PUSH_25 = 7d;
VMAX_26 = 22d;
KICK_UP_27 = 14d;
KICK_H_28 = 12d;
THROW_V_29 = 12.5d;
RAIL_H_30 = 0.35d;
FLOOR_31 = 0.6d;
CART_R_32 = 1.15d;
STEP_33 = 1d;
RAIL_34 = J.O(L0, STEAM_T_22, PUSH_25, KICK_UP_27, GR_19, RAIL_H_30, FLOOR_31, CART_R_32);
v3_35 = (Val)new Three.Vector3();
v4_36 = (Val)new Three.Vector3();
q4_37 = (Val)new Three.Quaternion();
m4_38 = (Val)new Three.Matrix4();
sc3_39 = (Val)new Three.Vector3();
up3_40 = (Val)new Three.Vector3(0d, 1d, 0d);
Trun_41.Setup(default(Val));
Trun_41.ctor = (Fn)J.F1(Trun_41_ctor).o;
Trun_41.Method(N.mkRail, J.F2(Trun_41_mkRail));
Trun_41.Method(N.drawRails, J.F2(Trun_41_drawRails));
Trun_41.Method(N.buffer, J.F2(Trun_41_buffer));
Trun_41.Method(N.lever, J.F4(Trun_41_lever));
Trun_41.Method(N.idx, J.F2(Trun_41_idx));
Trun_41.Method(N.at, J.F3(Trun_41_at));
Trun_41.Method(N.tan, J.F3(Trun_41_tan));
Trun_41.Method(N.sAt, J.F2(Trun_41_sAt));
Trun_41.Method(N.nearLine, J.F2(Trun_41_nearLine));
Trun_41.Method(N.cart, J.F4(Trun_41_cart));
Trun_41.Method(N.place, J.F1(Trun_41_place));
Trun_41.Method(N.kettleAt, J.F1(Trun_41_kettleAt));
Trun_41.Method(N.mine, J.F1(Trun_41_mine));
Trun_41.Method(N.riding, J.F1(Trun_41_riding));
Trun_41.Method(N.rider, J.F0(Trun_41_rider));
Trun_41.Method(N.steaming, J.F0(Trun_41_steaming));
Trun_41.Method(N.boil, J.F2(Trun_41_boil));
Trun_41.Method(N.endOpen, J.F2(Trun_41_endOpen));
Trun_41.Method(N.hitBuffer, J.F2(Trun_41_hitBuffer));
Trun_41.Method(N.derail, J.F2(Trun_41_derail));
Trun_41.Method(N.stepCart, J.F2(Trun_41_stepCart));
Trun_41.Method(N.propped, J.F0(Trun_41_propped));
Trun_41.Method(N.here, J.F0(Trun_41_here));
Trun_41.Method(N.fireAt, J.F2(Trun_41_fireAt));
Trun_41.Method(N.waterAt, J.F2(Trun_41_waterAt));
Trun_41.Method(N.gust, J.F2(Trun_41_gust));
Trun_41.Method(N.terraAt, J.F1(Trun_41_terraAt));
Trun_41.Method(N.targets, J.F3(Trun_41_targets));
Trun_41.Method(N.solidHit, J.F1(Trun_41_solidHit));
Trun_41.Method(N.pound, J.F0(Trun_41_pound));
Trun_41.Method(N.interact, J.F0(Trun_41_interact));
Trun_41.Method(N.lights, J.F0(Trun_41_lights));
Trun_41.Method(N.lightLamp, J.F1(Trun_41_lightLamp));
Trun_41.Method(N.mend, J.F0(Trun_41_mend));
Trun_41.Method(N.restore, J.F0(Trun_41_restore));
Trun_41.Method(N.update, J.F1(Trun_41_update));
return default(Val);
}
public static Val Trun_41_ctor(Val self, Val G_43) { Val s_44 = default(Val);
Val isl_47 = default(Val);
Val Sc_48 = default(Val);
Val gy_53 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_43);
s_44 = J.Get(G_43, N.scene, ref S[1]);
Val st_45 = J.Get(G_43, N.state, ref S[2]);
_ = J.Set(st_45, N.trun, ref S[4], (J.T(out Val t1, J.Get(st_45, N.trun, ref S[3])) ? t1 : (Val)J.O0()));
Val S_46 = J.Get(st_45, N.trun, ref S[5]);
_ = J.Set(S_46, N.lamps, ref S[7], (J.T(out Val t2, J.Get(S_46, N.lamps, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(S_46, N.sw, ref S[9], (J.T(out Val t3, J.Get(S_46, N.sw, ref S[8])) ? t3 : J.A(0d, 0d, 0d)));
_ = J.Set(self, N.t, ref S[10], 0d);
_ = J.Set(self, N.lamps, ref S[11], J.A());
_ = J.Set(self, N.rails, ref S[12], (Val)J.O0());
_ = J.Set(self, N.carts, ref S[13], J.A());
_ = J.Set(self, N.levers, ref S[14], J.A());
_ = J.Set(self, N.piers, ref S[15], J.A());
isl_47 = J.Set(self, N.isl, ref S[18], J.M(M_world.ISLANDS_128, N.find, ref S[16], J.F1((_2, i_74) => (Val)(J.Eq(J.Get(i_74, N.id, ref S[17]), (Val)("trun"))))));
Sc_48 = J.Get(isl_47, N.S, ref S[19]);
Val NI_49 = J.M(M_world.ISLANDS_128, N.find, ref S[20], J.F1((_3, i_75) => (Val)(J.Eq(J.Get(i_75, N.id, ref S[21]), (Val)("trunN")))));
Val WI_50 = J.M(M_world.ISLANDS_128, N.find, ref S[22], J.F1((_4, i_76) => (Val)(J.Eq(J.Get(i_76, N.id, ref S[23]), (Val)("trunW")))));
Val lv_51 = J.Set(self, N.lv, ref S[28], J.F1((_5, o_77) => { _ = J.Set(J.Get(o_77, N.userData, ref S[25]), N.level, ref S[26], "trun");
_ = J.M(s_44, N.add, ref S[27], o_77);
return o_77;
}));
Val L_52(double c_78, Val p6_1) { Val o_79 = J.Def(p6_1) ? p6_1 : (Val)J.O0();
return M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, c_78).Put(N.flatShading, true).Spread(o_79))); }
_ = J.Set(self, N.woodM, ref S[29], L_52(6965810d, default(Val)));
_ = J.Set(self, N.darkM, ref S[30], L_52(3814448d, default(Val)));
_ = J.Set(self, N.ironM, ref S[31], L_52(5921378d, default(Val)));
_ = J.Set(self, N.steelM, ref S[32], L_52(10132132d, default(Val)));
_ = J.Set(self, N.rustM, ref S[33], L_52(10115642d, default(Val)));
_ = J.Set(self, N.brassM, ref S[34], L_52(13148240d, default(Val)));
_ = J.Set(self, N.stoneM, ref S[35], L_52(10129544d, default(Val)));
_ = J.Set(self, N.waterM, ref S[36], (Val)new Three.MeshLambertMaterial(J.O(L1, 5941472d, 1194586d)));
_ = J.Set(self, N.fireM, ref S[37], (Val)new Three.MeshBasicMaterial(J.O(L2, 16752704d)));
gy_53 = J.F2((_7, x_80, z_81) => (Val)(M_world.groundAt_145(J.N(x_80), J.N(z_81), (J.Yn(M_world.TRUN_51, ref S[38]) + 30d))));
Val Lp_54(double lx_82, double lz_83, Val y_84) => (Val)new Three.Vector3((J.Gn(isl_47, N.cx, ref S[39]) + (lx_82 * J.N(Sc_48))), (J.Eq(y_84, default(Val)) ? (Val)(double.NaN) : J.Add(J.Y(M_world.TRUN_51, ref S[40]), y_84)), J.Add(J.Get(isl_47, N.cz, ref S[41]), (Val)((lz_83 * J.N(Sc_48)))));
Val Wp_55(Val dx_85, Val dz_86, Val y_87) => (Val)new Three.Vector3(J.Add(J.X(M_world.TRUN_51, ref S[42]), dx_85), (J.Eq(y_87, default(Val)) ? (Val)(double.NaN) : J.Add(J.Y(M_world.TRUN_51, ref S[43]), y_87)), J.Add(J.Z(M_world.TRUN_51, ref S[44]), dz_86));
Val edge_56(Val from_88, double dx_89, double dz_90) { Val last_91 = J.M(from_88, N.clone, ref S[45]);
{ double k_92 = 0d;
for (; (k_92 < 200d); k_92++) { { double x_93 = (J.Xn(from_88, ref S[46]) + ((dx_89 * k_92) * 0.5d));
double z_94 = (J.Zn(from_88, ref S[47]) + ((dz_90 * k_92) * 0.5d));
if ((J.Eq(J.C(gy_53, x_93, z_94), (Val)((-double.PositiveInfinity))) || (J.N(J.C(gy_53, x_93, z_94)) < (J.Yn(M_world.TRUN_51, ref S[49]) - 3d)))) { break;
}
_ = (last_91 = (Val)new Three.Vector3(x_93, J.C(gy_53, x_93, z_94), z_94));
} } }
return last_91;
}
_ = J.Set(self, N.gy, ref S[50], gy_53);
Val rail_57(string id_95, Val ctrl_96) => J.M(self, N.mkRail, ref S[51], id_95, ctrl_96);
Val E_58 = rail_57("E", J.A(Lp_54((-4d), 15.6d, default(Val)), Lp_54(0d, 13.2d, default(Val)), Lp_54(3d, 11.5d, default(Val)), Lp_54(17.5d, 2.6d, (Val)(12.2d)), Lp_54(20.5d, 1d, (Val)(12.2d))));
Val T_59 = rail_57("T", J.A(Lp_54(20.5d, 1d, (Val)(12.2d)), Lp_54(22.5d, (-0.6d), (Val)(12.2d)), Lp_54(24.5d, (-2.6d), (Val)(12.2d))));
Val K_60 = rail_57("K", J.A(Lp_54(20.5d, 1d, (Val)(12.2d)), Lp_54(23.2d, 2.4d, (Val)(12.2d)), Lp_54(25.6d, 4.2d, (Val)(12.2d)), Lp_54(27d, 6.2d, (Val)(12.2d)), Lp_54(27.6d, 9.4d, (Val)(8.2d)), Lp_54(28d, 13.2d, (Val)(3.9d)), Lp_54(28.2d, 15.6d, (Val)(3.9d)), Lp_54(28.4d, 18.2d, (Val)(5.6d))));
_ = J.Set(E_58, N.b, ref S[52], J.O(L3, 2d, J.A(J.O(L4, T_59, "a"), J.O(L4, K_60, "a"))));
_ = J.Set(T_59, N.a, ref S[53], J.O(L4, E_58, "b"));
_ = J.Set(K_60, N.a, ref S[54], J.O(L4, E_58, "b"));
_ = J.Set(K_60, N.b, ref S[55], "kick");
Val nA_61 = Lp_54(0d, (-31d), default(Val));
Val nE_62 = edge_56(Lp_54(0d, (-36d), default(Val)), 0d, (-1d));
Val nIs_63 = (Val)new Three.Vector3(J.Get(NI_49, N.cx, ref S[56]), ((J.Gn(NI_49, N.cy, ref S[57]) + 0.2d) + RAIL_H_30), J.Add(J.Get(NI_49, N.cz, ref S[58]), (Val)(4d)));
_ = J.Set(self, N.nEdge, ref S[59], nE_62);
Val N_64 = rail_57("N", J.A(nA_61, Lp_54(0d, (-36d), default(Val)), (Val)new Three.Vector3(J.X(nE_62, ref S[60]), double.NaN, (J.Zn(nE_62, ref S[61]) + 1.5d)), (Val)new Three.Vector3(J.X(nE_62, ref S[62]), ((J.Yn(nE_62, ref S[63]) + RAIL_H_30) + 0.4d), (J.Zn(nE_62, ref S[64]) - 2d)), nIs_63));
{ Val s0_97 = J.M(self, N.sAt, ref S[65], N_64, (J.Zn(nE_62, ref S[66]) - 1d));
Val s1_98 = J.Add(s0_97, (Val)(8d));
_ = J.Set(self, N.gap, ref S[67], J.O(L5, s0_97, s1_98, (J.N(J.Add(s0_97, s1_98)) / 2d)));
Val m_99 = J.M(self, N.at, ref S[68], N_64, J.Get(J.Get(self, N.gap, ref S[69]), N.mid, ref S[70]), (Val)new Three.Vector3());
_ = J.Set(self, N.stump, ref S[74], (Val)new Three.Vector3(J.X(m_99, ref S[71]), ((J.Yn(m_99, ref S[72]) - 0.25d) - 4.7d), J.Z(m_99, ref S[73])));
_ = J.Set(self, N.gapY, ref S[76], J.Y(m_99, ref S[75]));
}
Val tr_65 = rail_57("Y", J.A(Lp_54((-6d), (-12d), default(Val)), Lp_54((-10d), (-11d), default(Val)), Lp_54((-17d), (-8.4d), default(Val))));
Val A_66 = rail_57("A", J.A(Lp_54((-17d), (-8.4d), default(Val)), Lp_54((-21d), (-4d), default(Val)), Lp_54((-25d), 3d, default(Val)), Lp_54((-27d), 8.5d, default(Val))));
Val B_67 = rail_57("B", J.A(Lp_54((-17d), (-8.4d), default(Val)), Lp_54((-22d), (-7.6d), default(Val)), Lp_54((-28.5d), (-7d), default(Val))));
Val C_68 = rail_57("C", J.A(Lp_54((-28.5d), (-7d), default(Val)), Lp_54((-31.5d), (-10.5d), default(Val)), Lp_54((-34.5d), (-17d), default(Val))));
Val wE_69 = edge_56(Lp_54((-34d), (-7d), default(Val)), (-1d), 0d);
Val wIs_70 = (Val)new Three.Vector3((J.Gn(WI_50, N.cx, ref S[77]) + 4d), ((J.Gn(WI_50, N.cy, ref S[78]) + 0.2d) + RAIL_H_30), J.Get(WI_50, N.cz, ref S[79]));
_ = J.Set(self, N.wEdge, ref S[80], wE_69);
Val D_71 = rail_57("D", J.A(Lp_54((-28.5d), (-7d), default(Val)), Lp_54((-33d), (-7.2d), default(Val)), (Val)new Three.Vector3((J.Xn(wE_69, ref S[81]) + 1.5d), double.NaN, J.Z(wE_69, ref S[82])), (Val)new Three.Vector3((J.Xn(wE_69, ref S[83]) - 2d), ((J.Yn(wE_69, ref S[84]) + RAIL_H_30) + 0.3d), J.Z(wE_69, ref S[85])), wIs_70));
_ = J.Set(tr_65, N.b, ref S[86], J.O(L3, 0d, J.A(J.O(L4, A_66, "a"), J.O(L4, B_67, "a"))));
_ = J.Set(A_66, N.a, ref S[87], J.O(L4, tr_65, "b"));
_ = J.Set(B_67, N.a, ref S[88], J.O(L4, tr_65, "b"));
_ = J.Set(B_67, N.b, ref S[89], J.O(L3, 1d, J.A(J.O(L4, C_68, "a"), J.O(L4, D_71, "a"))));
_ = J.Set(C_68, N.a, ref S[90], J.O(L4, B_67, "b"));
_ = J.Set(D_71, N.a, ref S[91], J.O(L4, B_67, "b"));
_ = J.Set(self, N.trestle, ref S[92], N_64);
_ = J.Set(self, N.yard, ref S[93], J.O(L6, tr_65, A_66, B_67, C_68, D_71));
_ = J.Set(self, N.inc, ref S[94], J.O(L7, E_58, T_59, K_60));
_ = J.M(self, N.drawRails, ref S[95], Lib.Object_values(J.Get(self, N.rails, ref S[96])));
{ Arr t5 = J.It(J.A(J.A(E_58, "a"), J.A(T_59, "b"), J.A(N_64, "a"), J.A(N_64, "b"), J.A(tr_65, "a"), J.A(A_66, "b"), J.A(C_68, "b"), J.A(D_71, "b"), J.A(K_60, "b"))); for (int it5 = 0; it5 < t5.n; it5++) { Val r_100 = J.At(t5.a[it5], 0d);
Val end_101 = J.At(t5.a[it5], 1d);
{ _ = J.M(self, N.buffer, ref S[97], r_100, end_101);
} } }
_ = J.M(self, N.lever, ref S[98], 0d, tr_65, (-1d));
_ = J.M(self, N.lever, ref S[99], 1d, B_67, 1d);
_ = J.M(self, N.lever, ref S[100], 2d, E_58, (-1d));
_ = J.Set(self, N.cartGeo, ref S[101], J.O(L8, (Val)new Three.BoxGeometry(1.7d, 0.16d, 2.3d), (Val)new Three.BoxGeometry(0.12d, 0.6d, 2.3d), (Val)new Three.BoxGeometry(1.7d, 0.6d, 0.12d), (Val)new Three.CylinderGeometry(0.32d, 0.32d, 0.16d, 10d), (Val)new Three.CylinderGeometry(0.34d, 0.38d, 0.8d, 10d), (Val)new Three.CylinderGeometry(0.1d, 0.14d, 0.6d, 6d)));
_ = J.M(self, N.cart, ref S[102], "E", E_58, 1.6d);
_ = J.M(self, N.cart, ref S[103], "N", N_64, 1.6d);
_ = J.M(self, N.cart, ref S[104], "W", tr_65, 1.4d);
_ = J.M(self, N.cart, ref S[105], "bram", C_68, (J.Gn(C_68, N.len, ref S[106]) - 1.4d), J.O(L9, true));
Val beacon_72(double i_102, Val p_103) { _ = J.Set(p_103, N.y, ref S[109], J.C(gy_53, J.X(p_103, ref S[107]), J.Z(p_103, ref S[108])));
Val b_104 = J.New((Val)M_entities.Brazier_59, ("trun" + J.S(i_102)), p_103, s_44);
_ = J.Set(J.Get(J.Get(b_104, N.obj, ref S[112]), N.userData, ref S[113]), N.level, ref S[114], "trun");
_ = J.SetK(J.Get(self, N.lamps, ref S[116]), i_102, J.O(L10, i_102, p_103, b_104));
return default(Val);
}
_ = beacon_72(0d, Lp_54(24.5d, (-5.6d), default(Val)));
_ = beacon_72(1d, (Val)new Three.Vector3((J.Gn(NI_49, N.cx, ref S[117]) + 4d), 0d, (J.N(J.Get(NI_49, N.cz, ref S[118])) - 2d)));
_ = beacon_72(2d, (Val)new Three.Vector3((J.Gn(WI_50, N.cx, ref S[119]) - 2d), 0d, J.Add(J.Get(WI_50, N.cz, ref S[120]), (Val)(4d))));
{ Val M_105 = J.Get(M_world.TR_95, N.mesa, ref S[121]);
Val c_106 = Lp_54(J.Xn(M_105, ref S[122]), J.Zn(M_105, ref S[123]), default(Val));
double R_107 = ((J.Gn(M_105, N.r, ref S[124]) + 0.75d) * J.N(Sc_48));
double n_108 = Math.Ceiling(((R_107 * 6.283d) / 1.2d));
{ double k_109 = 0d;
for (; (k_109 < n_108); k_109++) { { double a_110 = ((k_109 / n_108) * 6.283d);
_ = J.M(M_world.colliders_155, N.push, ref S[125], J.O(L11, (J.Xn(c_106, ref S[126]) + (Lib.Cos(a_110) * R_107)), (J.Zn(c_106, ref S[127]) + (Lib.Sin(a_110) * R_107)), 0.8d, (J.N(J.Add(J.Y(M_world.TRUN_51, ref S[128]), J.Get(M_105, N.h, ref S[129]))) - 0.5d), false));
} } }
}
{ Val lip_111 = J.M(self, N.at, ref S[130], K_60, J.Get(K_60, N.len, ref S[131]), (Val)new Three.Vector3());
Val t_112 = J.M(self, N.tan, ref S[132], K_60, J.Get(K_60, N.len, ref S[133]), (Val)new Three.Vector3());
_ = J.Set(t_112, N.y, ref S[134], 0d);
_ = J.M(t_112, N.normalize, ref S[135]);
Val c_113 = J.M(J.M(lip_111, N.clone, ref S[136]), N.addScaledVector, ref S[137], t_112, 11.5d);
double top_114 = (J.Yn(lip_111, ref S[138]) + 1d);
Val base_115 = J.C(gy_53, J.X(c_113, ref S[139]), J.Z(c_113, ref S[140]));
_ = J.Set(self, N.needle, ref S[142], J.M(c_113, N.setY, ref S[141], top_114));
double h_116 = ((top_114 - J.N((J.Eq(base_115, (Val)((-double.PositiveInfinity))) ? (Val)((top_114 - 8d)) : base_115))) + 1d);
Val col_117 = J.C(lv_51, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.7d, 2.3d, h_116, 8d), J.Get(self, N.rustM, ref S[143])));
_ = J.M(J.Get(col_117, N.position, ref S[144]), N.set, ref S[145], J.X(c_113, ref S[146]), (top_114 - (h_116 / 2d)), J.Z(c_113, ref S[147]));
_ = J.Set(col_117, N.castShadow, ref S[148], true);
_ = J.M(J.Get(G_43, N.platforms, ref S[149]), N.push, ref S[150], J.O(L12, J.X(c_113, ref S[151]), J.Z(c_113, ref S[152]), 1.8d, top_114, (top_114 - 0.45d), true));
_ = J.M(M_world.colliders_155, N.push, ref S[153], J.O(L13, J.X(c_113, ref S[154]), J.Z(c_113, ref S[155]), 2.2d, (top_114 - 0.6d)));
Val Q_118 = J.Get(G_43, N.quests, ref S[156]);
_ = J.SetK(J.Get(Q_118, N.blossoms, ref S[160]), "trun-needle", J.New((Val)M_quests.Blossom_17, "trun-needle", "trun", J.M(J.M(c_113, N.clone, ref S[158]), N.setY, ref S[159], (top_114 + 1.1d)), s_44));
_ = J.M(J.GetK(J.Get(Q_118, N.blossoms, ref S[161]), "trun-needle"), N.show, ref S[162], true);
_ = J.Set(Q_118, N.all, ref S[164], Lib.Object_values(J.Get(Q_118, N.blossoms, ref S[163])));
}
{ Val c_119 = Lp_54((-2d), (-18d), default(Val));
_ = J.Set(c_119, N.y, ref S[167], J.C(gy_53, J.X(c_119, ref S[165]), J.Z(c_119, ref S[166])));
Val g_120 = J.C(lv_51, (Val)new Three.Group());
_ = J.M(J.Get(g_120, N.position, ref S[168]), N.copy, ref S[169], c_119);
Val roofM_121 = L_52(9062962d, default(Val));
{ Arr t9 = (kept296 ??= J.It(J.A(J.A((-3d), (-2d)), J.A(3d, (-2d)), J.A((-3d), 2d), J.A(3d, 2d)))); for (int it9 = 0; it9 < t9.n; it9++) { Val x_128 = J.At(t9.a[it9], 0d);
Val z_129 = J.At(t9.a[it9], 1d);
{ Val p_130 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.3d, 3.2d, 0.3d), J.Get(self, N.woodM, ref S[170]));
_ = J.M(J.Get(p_130, N.position, ref S[171]), N.set, ref S[172], x_128, 1.6d, z_129);
_ = J.M(g_120, N.add, ref S[173], p_130);
_ = J.M(M_world.colliders_155, N.push, ref S[174], J.O(L13, J.Add(J.X(c_119, ref S[175]), x_128), J.Add(J.Z(c_119, ref S[176]), z_129), 0.3d, (J.Yn(c_119, ref S[177]) + 3.2d)));
} } }
Val rf_122 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(7.4d, 0.25d, 5.2d), roofM_121);
_ = J.Set(J.Get(rf_122, N.position, ref S[179]), N.y, ref S[180], 3.3d);
_ = J.Set(J.Get(rf_122, N.rotation, ref S[182]), N.z, ref S[183], 0.08d);
_ = J.M(g_120, N.add, ref S[184], rf_122);
Val tw_123 = Lp_54(4d, (-20d), default(Val));
_ = J.Set(tw_123, N.y, ref S[187], J.C(gy_53, J.X(tw_123, ref S[185]), J.Z(tw_123, ref S[186])));
Val tg_124 = J.C(lv_51, (Val)new Three.Group());
_ = J.M(J.Get(tg_124, N.position, ref S[188]), N.copy, ref S[189], tw_123);
{ Arr t12 = (kept297 ??= J.It(J.A(J.A((-1d), (-1d)), J.A(1d, (-1d)), J.A((-1d), 1d), J.A(1d, 1d)))); for (int it12 = 0; it12 < t12.n; it12++) { Val x_131 = J.At(t12.a[it12], 0d);
Val z_132 = J.At(t12.a[it12], 1d);
{ Val p_133 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.25d, 4d, 0.25d), J.Get(self, N.woodM, ref S[190]));
_ = J.M(J.Get(p_133, N.position, ref S[191]), N.set, ref S[192], x_131, 2d, z_132);
_ = J.M(tg_124, N.add, ref S[193], p_133);
} } }
Val tank_125 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.6d, 1.6d, 2.2d, 10d), J.Get(self, N.woodM, ref S[194]));
_ = J.Set(J.Get(tank_125, N.position, ref S[196]), N.y, ref S[197], 5.1d);
_ = J.M(tg_124, N.add, ref S[198], tank_125);
Val cap_126 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(1.8d, 1d, 10d), roofM_121);
_ = J.Set(J.Get(cap_126, N.position, ref S[200]), N.y, ref S[201], 6.7d);
_ = J.M(tg_124, N.add, ref S[202], cap_126);
_ = J.M(M_world.colliders_155, N.push, ref S[203], J.O(L13, J.X(tw_123, ref S[204]), J.Z(tw_123, ref S[205]), 1.6d, (J.Yn(tw_123, ref S[206]) + 7d)));
Val R_127 = mulberry_42(2213d);
{ double k_134 = 0d;
for (; (k_134 < 34d); k_134++) { { double a_135 = (J.N(J.C(R_127)) * 6.283d);
double d_136 = ((10d + (J.N(J.C(R_127)) * 30d)) * J.N(Sc_48));
Val p_137 = (Val)new Three.Vector3((J.Gn(isl_47, N.cx, ref S[207]) + (Lib.Cos(a_135) * d_136)), 0d, J.Add(J.Get(isl_47, N.cz, ref S[208]), (Val)((Lib.Sin(a_135) * d_136))));
_ = J.Set(p_137, N.y, ref S[211], J.C(gy_53, J.X(p_137, ref S[209]), J.Z(p_137, ref S[210])));
if ((J.Yn(p_137, ref S[212]) == (-double.PositiveInfinity))) { continue;
}
if ((((J.T(J.M(self, N.nearLine, ref S[213], p_137, 4d)) || (Lib.Hypot((J.Xn(p_137, ref S[228]) - J.Xn(Lp_54(J.Xn(J.Get(M_world.TR_95, N.mesa, ref S[229]), ref S[230]), J.Zn(J.Get(M_world.TR_95, N.mesa, ref S[231]), ref S[232]), default(Val)), ref S[233])), (J.Zn(p_137, ref S[234]) - J.Zn(Lp_54(J.Xn(J.Get(M_world.TR_95, N.mesa, ref S[235]), ref S[236]), J.Zn(J.Get(M_world.TR_95, N.mesa, ref S[237]), ref S[238]), default(Val)), ref S[239]))) < ((J.Gn(J.Get(M_world.TR_95, N.mesa, ref S[240]), N.r, ref S[241]) + 3d) * J.N(Sc_48)))) || (Lib.Hypot((J.Xn(p_137, ref S[246]) - J.Gn(isl_47, N.cx, ref S[247])), (J.Zn(p_137, ref S[248]) - J.N(J.Add(J.Get(isl_47, N.cz, ref S[249]), (Val)((38d * J.N(Sc_48))))))) < 10d)) || (Lib.Hypot((J.Xn(p_137, ref S[263]) - J.Xn(Lp_54(J.Xn(J.Get(M_world.TR_95, N.guard, ref S[264]), ref S[265]), J.Zn(J.Get(M_world.TR_95, N.guard, ref S[266]), ref S[267]), default(Val)), ref S[268])), (J.Zn(p_137, ref S[269]) - J.Zn(Lp_54(J.Xn(J.Get(M_world.TR_95, N.guard, ref S[270]), ref S[271]), J.Zn(J.Get(M_world.TR_95, N.guard, ref S[272]), ref S[273]), default(Val)), ref S[274]))) < ((J.Gn(M_world.TR_95, N.loopR, ref S[275]) + 3d) * J.N(Sc_48))))) { continue;
}
Val m_138 = J.C(lv_51, (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry((0.5d + (J.N(J.C(R_127)) * 0.9d)), 0d), (J.T((k_134 % 3d)) ? J.Get(self, N.stoneM, ref S[276]) : J.Get(self, N.rustM, ref S[277]))));
_ = J.M(J.M(J.Get(m_138, N.position, ref S[278]), N.copy, ref S[279], p_137), N.setY, ref S[280], (J.Yn(p_137, ref S[281]) + 0.15d));
_ = J.Set(J.Get(m_138, N.scale, ref S[283]), N.y, ref S[284], 0.7d);
_ = J.Set(J.Get(m_138, N.rotation, ref S[286]), N.y, ref S[287], (J.N(J.C(R_127)) * 6d));
} } }
}
_ = J.Set(self, N.heart, ref S[303], J.New((Val)M_entities.Heart_92, J.M(Lp_54(J.Xn(J.Get(M_world.TR_95, N.heart, ref S[288]), ref S[289]), J.Zn(J.Get(M_world.TR_95, N.heart, ref S[290]), ref S[291]), default(Val)), N.setY, ref S[292], J.C(gy_53, J.X(Lp_54(J.Xn(J.Get(M_world.TR_95, N.heart, ref S[293]), ref S[294]), J.Zn(J.Get(M_world.TR_95, N.heart, ref S[295]), ref S[296]), default(Val)), ref S[297]), J.Z(Lp_54(J.Xn(J.Get(M_world.TR_95, N.heart, ref S[298]), ref S[299]), J.Zn(J.Get(M_world.TR_95, N.heart, ref S[300]), ref S[301]), default(Val)), ref S[302]))), s_44, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[304]), N.mat, ref S[305]), N.color, ref S[306]), N.setHex, ref S[307], 16760960d);
Val foes_73 = J.M(J.A(J.A((-14d), 4d, 0d), J.A(10d, (-14d), 0d), J.A((-30d), (-16d), 1d), J.A(12d, 24d, 0d), J.A((-2d), (-26d), 1d), J.A(30d, 24d, 0d)), N.map, ref S[308], J.F1((_13, p13_0) => { Val x_139 = J.At(p13_0, 0d);
Val z_140 = J.At(p13_0, 1d);
Val k_141 = J.At(p13_0, 2d);
Val g_142 = (J.T(k_141) ? J.New((Val)M_entities.Gloomwing_85, M_world.P_148((Val)("trun"), J.N(x_139), J.N(z_140), 3d), s_44, "trun") : J.New((Val)M_entities.Gloomling_79, M_world.P_148((Val)("trun"), J.N(x_139), J.N(z_140), 0d), s_44, "trun"));
_ = J.Set(J.Get(J.Get(g_142, N.obj, ref S[311]), N.userData, ref S[312]), N.level, ref S[313], "trun");
return g_142;
}));
_ = J.MN(J.Get(G_43, N.gloomlings, ref S[314]), N.push, ref S[315], J.A0().AddAll(foes_73));
_ = J.Set(self, N.foes, ref S[316], foes_73);
return default(Val);
}
public static Val Trun_41_mkRail(Val self, Val id_143, Val ctrl_144) { Val pts_145 = J.A();
Val gy_146 = J.Get(self, N.gy, ref S[317]);
{ double i_149 = 0d;
for (; (i_149 < (J.Len(ctrl_144) - 1d)); i_149++) { { Val a_150 = J.At(ctrl_144, i_149);
Val b_151 = J.At(ctrl_144, (i_149 + 1d));
double d_152 = Lib.Hypot((J.Xn(b_151, ref S[318]) - J.Xn(a_150, ref S[319])), (J.Zn(b_151, ref S[320]) - J.Zn(a_150, ref S[321])));
double n_153 = Lib.Max(1d, Math.Ceiling((d_152 / STEP_33)));
{ double k_154 = 0d;
for (; (k_154 < n_153); k_154++) { { double t_155 = (k_154 / n_153);
double x_156 = (J.Xn(a_150, ref S[322]) + ((J.Xn(b_151, ref S[323]) - J.Xn(a_150, ref S[324])) * t_155));
double z_157 = (J.Zn(a_150, ref S[325]) + ((J.Zn(b_151, ref S[326]) - J.Zn(a_150, ref S[327])) * t_155));
Val y_158 = default(Val);
if ((Lib.isNaN(J.Y(a_150, ref S[328])) && Lib.isNaN(J.Y(b_151, ref S[329])))) { _ = (y_158 = J.Add(J.C(gy_146, x_156, z_157), (Val)(RAIL_H_30)));
} else { Val ya_159 = (Lib.isNaN(J.Y(a_150, ref S[330])) ? J.Add(J.C(gy_146, J.X(a_150, ref S[331]), J.Z(a_150, ref S[332])), (Val)(RAIL_H_30)) : J.Y(a_150, ref S[333]));
Val yb_160 = (Lib.isNaN(J.Y(b_151, ref S[334])) ? J.Add(J.C(gy_146, J.X(b_151, ref S[335]), J.Z(b_151, ref S[336])), (Val)(RAIL_H_30)) : J.Y(b_151, ref S[337]));
_ = (y_158 = J.Add(ya_159, (Val)(((J.N(yb_160) - J.N(ya_159)) * t_155))));
}
_ = J.M(pts_145, N.push, ref S[338], (Val)new Three.Vector3(x_156, y_158, z_157));
} } }
} } }
{ Val b_161 = J.At(ctrl_144, (J.Len(ctrl_144) - 1d));
_ = J.M(pts_145, N.push, ref S[339], (Val)new Three.Vector3(J.X(b_161, ref S[340]), (Lib.isNaN(J.Y(b_161, ref S[341])) ? J.Add(J.C(gy_146, J.X(b_161, ref S[342]), J.Z(b_161, ref S[343])), (Val)(RAIL_H_30)) : J.Y(b_161, ref S[344])), J.Z(b_161, ref S[345])));
}
{ double pass_162 = 0d;
for (; (pass_162 < 4d); pass_162++) { { Val c_163 = J.M(pts_145, N.map, ref S[346], J.F1((_15, p_164) => J.M(p_164, N.clone, ref S[347])));
{ double i_165 = 1d;
for (; (i_165 < (J.Len(pts_145) - 1d)); i_165++) { { _ = J.M(J.At(pts_145, i_165), N.set, ref S[348], (((J.Xn(J.At(c_163, (i_165 - 1d)), ref S[349]) + (2d * J.Xn(J.At(c_163, i_165), ref S[350]))) + J.Xn(J.At(c_163, (i_165 + 1d)), ref S[351])) / 4d), (((J.Yn(J.At(c_163, (i_165 - 1d)), ref S[352]) + (2d * J.Yn(J.At(c_163, i_165), ref S[353]))) + J.Yn(J.At(c_163, (i_165 + 1d)), ref S[354])) / 4d), (((J.Zn(J.At(c_163, (i_165 - 1d)), ref S[355]) + (2d * J.Zn(J.At(c_163, i_165), ref S[356]))) + J.Zn(J.At(c_163, (i_165 + 1d)), ref S[357])) / 4d));
} } }
} } }
Val cum_147 = J.A(0d);
{ double i_166 = 1d;
for (; (i_166 < J.Len(pts_145)); i_166++) { { _ = J.M(cum_147, N.push, ref S[358], J.Add(J.At(cum_147, (i_166 - 1d)), J.M(J.At(pts_145, i_166), N.distanceTo, ref S[359], J.At(pts_145, (i_166 - 1d)))));
} } }
Val r_148 = J.O(L14, id_143, pts_145, cum_147, J.At(cum_147, (J.Len(cum_147) - 1d)), Val.Null, Val.Null);
_ = J.SetK(J.Get(self, N.rails, ref S[361]), id_143, r_148);
return r_148;
}
public static Val Trun_41_drawRails(Val self, Val list_167, Val p16_1) { Val o_168 = J.Def(p16_1) ? p16_1 : (Val)J.O0();
Val lv_170 = default(Val);
Val G_169 = J.Get(self, N.G, ref S[362]);
lv_170 = J.Get(self, N.lv, ref S[363]);
Val gy_171 = J.Get(self, N.gy, ref S[364]);
Val N_172 = J.Get(self, N.trestle, ref S[365]);
{ Val sl_173 = J.A();
Val rl_174 = J.A();
Val po_175 = J.A();
Val rk_176 = J.A();
Val span_177 = J.A();
{ Arr t19 = J.It(list_167); for (int it19 = 0; it19 < t19.n; it19++) { Val r_186 = t19.a[it19];
{ Val pts_187 = J.Get(r_186, N.pts, ref S[366]);
{ double i_188 = 0d;
for (; (i_188 < (J.Len(pts_187) - 1d)); i_188++) { { Val a_189 = J.At(pts_187, i_188);
Val b_190 = J.At(pts_187, (i_188 + 1d));
Val mid_191 = J.M(J.M(J.M(v3_35, N.copy, ref S[367], a_189), N.add, ref S[368], b_190), N.multiplyScalar, ref S[369], 0.5d);
Val d_192 = J.M(J.M(v4_36, N.copy, ref S[370], b_190), N.sub, ref S[371], a_189);
double len_193 = J.N(J.M(d_192, N.length, ref S[372]));
if ((len_193 < 0.0001d)) { continue;
}
double yaw_194 = Lib.Atan2(J.Xn(d_192, ref S[373]), J.Zn(d_192, ref S[374]));
double pitch_195 = (-Math.Asin((J.Yn(d_192, ref S[375]) / len_193)));
double sMid_196 = (J.N(J.Add(J.At(J.Get(r_186, N.cum, ref S[376]), i_188), J.At(J.Get(r_186, N.cum, ref S[377]), (i_188 + 1d)))) / 2d);
bool inGap_197 = (((J.Eq(r_186, N_172) && !!J.T(J.Get(self, N.gap, ref S[378]))) && (sMid_196 > J.N(J.Get(J.Get(self, N.gap, ref S[381]), N.s0, ref S[382])))) && (sMid_196 < J.N(J.Get(J.Get(self, N.gap, ref S[385]), N.s1, ref S[386]))));
Val qq_198 = J.M((Val)new Three.Quaternion(), N.setFromEuler, ref S[387], (Val)new Three.Euler(pitch_195, yaw_194, 0d, "YXZ"));
Val side_199 = J.M((Val)new Three.Vector3(1d, 0d, 0d), N.applyQuaternion, ref S[388], qq_198);
Val list_200 = (inGap_197 ? span_177 : Val.Null);
{ Arr t20 = (kept298 ??= J.It(J.A((-0.62d), 0.62d))); for (int it20 = 0; it20 < t20.n; it20++) { Val e_201 = t20.a[it20];
{ Val p_202 = J.M(J.M(mid_191, N.clone, ref S[389]), N.addScaledVector, ref S[390], side_199, e_201);
_ = J.Set(p_202, N.y, ref S[392], (J.Yn(p_202, ref S[391]) + 0.07d));
Val m_203 = J.M((Val)new Three.Matrix4(), N.compose, ref S[393], p_202, qq_198, (Val)new Three.Vector3(1d, 1d, (len_193 + 0.02d)));
_ = J.M((J.T(out Val t21, list_200) ? t21 : rl_174), N.push, ref S[394], (J.T(list_200) ? J.O(L15, "r", m_203) : m_203));
} } }
{ Val p_204 = J.M(mid_191, N.clone, ref S[395]);
_ = J.Set(p_204, N.y, ref S[397], (J.Yn(p_204, ref S[396]) - 0.12d));
Val m_205 = J.M((Val)new Three.Matrix4(), N.compose, ref S[398], p_204, qq_198, (Val)new Three.Vector3(1d, 1d, 1d));
_ = J.M((J.T(out Val t22, list_200) ? t22 : sl_173), N.push, ref S[399], (J.T(list_200) ? J.O(L15, "s", m_205) : m_205));
}
if (((((i_188 % 4d) == 0d) && !inGap_197) && !J.T(J.Get(o_168, N.noPosts, ref S[400])))) { Val g_206 = J.C(gy_171, J.X(mid_191, ref S[401]), J.Z(mid_191, ref S[402]));
Val base_207 = ((J.Eq(g_206, (Val)((-double.PositiveInfinity))) || (J.N(g_206) < (J.Yn(mid_191, ref S[404]) - 14d))) ? Val.Null : g_206);
if ((!J.Eq(base_207, Val.Null) && ((J.Yn(mid_191, ref S[406]) - J.N(base_207)) > 0.9d))) { { Arr t23 = (kept299 ??= J.It(J.A((-0.8d), 0.8d))); for (int it23 = 0; it23 < t23.n; it23++) { Val e_208 = t23.a[it23];
{ Val p_209 = J.M(J.M(mid_191, N.clone, ref S[407]), N.addScaledVector, ref S[408], side_199, e_208);
double h_210 = ((J.Yn(mid_191, ref S[409]) - 0.2d) - J.N(base_207));
_ = J.M(po_175, N.push, ref S[410], J.M((Val)new Three.Matrix4(), N.compose, ref S[411], J.M(v3_35, N.set, ref S[412], J.X(p_209, ref S[413]), J.Add(base_207, (Val)((h_210 / 2d))), J.Z(p_209, ref S[414])), J.M(q4_37, N.identity, ref S[415]), J.M(sc3_39, N.set, ref S[416], 1d, h_210, 1d)));
} } }
} else if (((J.Eq(base_207, Val.Null) && ((i_188 % 8d) == 0d)) && !(J.Eq(r_186, N_172) && (Math.Abs((sMid_196 - J.N(J.Get(J.Get(self, N.gap, ref S[419]), N.mid, ref S[420])))) <= 6d)))) { double h_211 = 5d;
_ = J.M(po_175, N.push, ref S[421], J.M((Val)new Three.Matrix4(), N.compose, ref S[422], J.M(v3_35, N.set, ref S[423], J.X(mid_191, ref S[424]), ((J.Yn(mid_191, ref S[425]) - 0.2d) - (h_211 / 2d)), J.Z(mid_191, ref S[426])), J.M(q4_37, N.identity, ref S[427]), J.M(sc3_39, N.set, ref S[428], 1.3d, h_211, 1.3d)));
_ = J.M(rk_176, N.push, ref S[429], J.M((Val)new Three.Matrix4(), N.compose, ref S[430], J.M(v3_35, N.set, ref S[431], J.X(mid_191, ref S[432]), (((J.Yn(mid_191, ref S[433]) - 0.2d) - h_211) - 0.8d), J.Z(mid_191, ref S[434])), J.M(q4_37, N.setFromEuler, ref S[435], (Val)new Three.Euler(i_188, (i_188 * 0.7d), 0d)), J.M(sc3_39, N.set, ref S[436], 1.6d, 1.2d, 1.6d)));
}

}
} } }
} } }
Val inst_178(Val geo_212, Val mat_213, Val ms_214) { Val m_215 = default(Val);
m_215 = J.C(lv_170, (Val)new Three.InstancedMesh(geo_212, mat_213, Lib.Max(1d, J.Len(ms_214))));
_ = J.M(ms_214, N.forEach, ref S[437], J.F2((_18, x_216, i_217) => J.M(m_215, N.setMatrixAt, ref S[438], i_217, x_216)));
_ = J.Set(m_215, N.count, ref S[439], J.Len(ms_214));
_ = J.Set(m_215, N.frustumCulled, ref S[440], false);
_ = J.Set(m_215, N.castShadow, ref S[441], true);
_ = J.Set(m_215, N.receiveShadow, ref S[442], true);
return m_215;
}
_ = inst_178((Val)new Three.BoxGeometry(2d, 0.16d, 0.5d), J.Get(self, N.woodM, ref S[443]), sl_173);
_ = inst_178((Val)new Three.BoxGeometry(0.13d, 0.14d, 1d), J.Get(self, N.steelM, ref S[444]), rl_174);
_ = inst_178((Val)new Three.BoxGeometry(0.3d, 1d, 0.3d), J.Get(self, N.woodM, ref S[445]), po_175);
_ = inst_178((Val)new Three.DodecahedronGeometry(1d, 0d), J.Get(self, N.stoneM, ref S[446]), rk_176);
if (!J.T(J.Len(span_177))) { return default(Val);
}
Val p0_179 = J.M(self, N.at, ref S[447], N_172, J.Get(J.Get(self, N.gap, ref S[448]), N.s0, ref S[449]), (Val)new Three.Vector3());
Val t0_180 = J.M(self, N.tan, ref S[450], N_172, J.Get(J.Get(self, N.gap, ref S[451]), N.s0, ref S[452]), (Val)new Three.Vector3());
Val g_181 = J.Set(self, N.spanG, ref S[453], J.C(lv_170, (Val)new Three.Group()));
_ = J.M(J.Get(g_181, N.position, ref S[454]), N.copy, ref S[455], p0_179);
_ = J.Set(J.Get(g_181, N.rotation, ref S[457]), N.order, ref S[458], "YXZ");
_ = J.Set(J.Get(g_181, N.rotation, ref S[462]), N.y, ref S[463], Lib.Atan2(J.Xn(t0_180, ref S[460]), J.Zn(t0_180, ref S[461])));
_ = J.Set(self, N.spanPitch, ref S[465], (-Math.Asin(J.Yn(t0_180, ref S[464]))));
_ = J.Set(J.Get(g_181, N.rotation, ref S[468]), N.x, ref S[469], J.Get(self, N.spanPitch, ref S[467]));
Val inv_182 = J.M(J.M((Val)new Three.Matrix4(), N.compose, ref S[470], p0_179, J.M((Val)new Three.Quaternion(), N.setFromEuler, ref S[471], (Val)new Three.Euler(J.Get(self, N.spanPitch, ref S[472]), J.Y(J.Get(g_181, N.rotation, ref S[473]), ref S[474]), 0d, "YXZ")), (Val)new Three.Vector3(1d, 1d, 1d)), N.invert, ref S[475]);
Val sg_183 = (Val)new Three.BoxGeometry(2d, 0.16d, 0.5d);
Val rg_184 = (Val)new Three.BoxGeometry(0.13d, 0.14d, 1d);
{ Arr t27 = J.It(span_177); for (int it27 = 0; it27 < t27.n; it27++) { Val e_218 = t27.a[it27];
{ Val m_219 = (Val)new Three.Mesh((J.Eq(J.Get(e_218, N.k, ref S[476]), (Val)("s")) ? sg_183 : rg_184), (J.Eq(J.Get(e_218, N.k, ref S[477]), (Val)("s")) ? J.Get(self, N.woodM, ref S[478]) : J.Get(self, N.steelM, ref S[479])));
_ = J.M(J.Get(e_218, N.m, ref S[480]), N.decompose, ref S[481], J.Get(m_219, N.position, ref S[482]), J.Get(m_219, N.quaternion, ref S[483]), J.Get(m_219, N.scale, ref S[484]));
_ = J.M(m_219, N.applyMatrix4, ref S[485], inv_182);
_ = J.M(g_181, N.add, ref S[486], m_219);
} } }
Val st_185 = J.C(lv_170, (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(1.6d, 0d), J.Get(self, N.stoneM, ref S[487])));
_ = J.M(J.M(J.Get(st_185, N.position, ref S[488]), N.copy, ref S[489], J.Get(self, N.stump, ref S[490])), N.setY, ref S[491], (J.Yn(J.Get(self, N.stump, ref S[492]), ref S[493]) - 1.1d));
_ = J.M(J.Get(st_185, N.scale, ref S[494]), N.set, ref S[495], 1.3d, 0.9d, 1.3d);
_ = J.Set(self, N.stumpPf, ref S[504], J.O(L12, J.X(J.Get(self, N.stump, ref S[496]), ref S[497]), J.Z(J.Get(self, N.stump, ref S[498]), ref S[499]), 1.5d, J.Y(J.Get(self, N.stump, ref S[500]), ref S[501]), (J.Yn(J.Get(self, N.stump, ref S[502]), ref S[503]) - 0.45d), true));
_ = J.M(J.Get(G_169, N.platforms, ref S[505]), N.push, ref S[506], J.Get(self, N.stumpPf, ref S[507]));
_ = J.Set(self, N.pier, ref S[509], J.C(lv_170, (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.4d, 4.7d, 1.4d), J.Get(self, N.stoneM, ref S[508]))));
_ = J.M(J.M(J.Get(J.Get(self, N.pier, ref S[510]), N.position, ref S[511]), N.copy, ref S[512], J.Get(self, N.stump, ref S[513])), N.setY, ref S[514], (J.Yn(J.Get(self, N.stump, ref S[515]), ref S[516]) + 2.35d));
_ = J.Set(J.Get(self, N.pier, ref S[518]), N.visible, ref S[519], false);
}
return default(Val);
}
public static Val Trun_41_buffer(Val self, Val r_220, Val end_221) { double s_222 = (J.Eq(end_221, (Val)("a")) ? 0d : J.Gn(r_220, N.len, ref S[520]));
Val p_223 = J.M(self, N.at, ref S[521], r_220, s_222, (Val)new Three.Vector3());
Val t_224 = J.M(J.M(self, N.tan, ref S[522], r_220, s_222, (Val)new Three.Vector3()), N.multiplyScalar, ref S[523], (J.Eq(end_221, (Val)("a")) ? (-1d) : 1d));
Val cn_225 = J.GetK(r_220, end_221);
Val g_226 = J.M(self, N.lv, ref S[524], (Val)new Three.Group());
_ = J.M(J.Get(g_226, N.position, ref S[525]), N.copy, ref S[526], p_223);
_ = J.Set(J.Get(g_226, N.rotation, ref S[530]), N.y, ref S[531], Lib.Atan2(J.Xn(t_224, ref S[528]), J.Zn(t_224, ref S[529])));
if ((J.Eq(cn_225, (Val)("kick")) || J.T((J.NN(out Val t30, cn_225) ? J.Get(t30, N.kick, ref S[532]) : default(Val))))) { Val lip_228 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.2d, 0.3d, 1.6d), J.Get(self, N.woodM, ref S[533]));
_ = J.M(J.Get(lip_228, N.position, ref S[534]), N.set, ref S[535], 0d, 0.2d, 0.4d);
_ = J.Set(J.Get(lip_228, N.rotation, ref S[537]), N.x, ref S[538], (-0.5d));
_ = J.M(g_226, N.add, ref S[539], lip_228);
return g_226;
}
Val beam_227 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.2d, 0.4d, 0.4d), J.Get(self, N.rustM, ref S[540]));
_ = J.M(J.Get(beam_227, N.position, ref S[541]), N.set, ref S[542], 0d, 0.8d, 0.6d);
_ = J.M(g_226, N.add, ref S[543], beam_227);
{ Arr t32 = (kept300 ??= J.It(J.A((-0.8d), 0.8d))); for (int it32 = 0; it32 < t32.n; it32++) { Val e_229 = t32.a[it32];
{ Val ps_230 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.3d, 1.2d, 0.3d), J.Get(self, N.woodM, ref S[544]));
_ = J.M(J.Get(ps_230, N.position, ref S[545]), N.set, ref S[546], e_229, 0.45d, 0.7d);
_ = J.M(g_226, N.add, ref S[547], ps_230);
} } }
return g_226;
}
public static Val Trun_41_lever(Val self, Val i_231, Val r_232, Val side_233, Val fy_234) { Val lv_235 = J.Get(self, N.lv, ref S[548]);
Val gy_236(double x_255, double z_256) => (J.NN(out Val t33, fy_234) ? t33 : J.M(self, N.gy, ref S[549], x_255, z_256));
Val p_237 = J.M(self, N.at, ref S[550], r_232, J.Get(r_232, N.len, ref S[551]), (Val)new Three.Vector3());
Val t_238 = J.M(self, N.tan, ref S[552], r_232, J.Get(r_232, N.len, ref S[553]), (Val)new Three.Vector3());
Val n_239 = J.M((Val)new Three.Vector3((-J.Zn(t_238, ref S[554])), 0d, J.X(t_238, ref S[555])), N.multiplyScalar, ref S[556], side_233);
Val at_240 = J.M(J.M(J.M(p_237, N.clone, ref S[557]), N.addScaledVector, ref S[558], n_239, 2.6d), N.addScaledVector, ref S[559], t_238, (-1.5d));
_ = J.Set(at_240, N.y, ref S[562], gy_236(J.Xn(at_240, ref S[560]), J.Zn(at_240, ref S[561])));
if ((J.Yn(at_240, ref S[563]) == (-double.PositiveInfinity))) { _ = J.Set(at_240, N.y, ref S[565], J.Y(p_237, ref S[564]));
}
Val g_241 = J.C(lv_235, (Val)new Three.Group());
_ = J.M(J.Get(g_241, N.position, ref S[566]), N.copy, ref S[567], at_240);
Val box_242 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.7d, 0.6d, 0.5d), J.Get(self, N.ironM, ref S[568]));
_ = J.Set(J.Get(box_242, N.position, ref S[570]), N.y, ref S[571], 0.3d);
_ = J.M(g_241, N.add, ref S[572], box_242);
Val arm_243 = (Val)new Three.Group();
_ = J.Set(J.Get(arm_243, N.position, ref S[574]), N.y, ref S[575], 0.6d);
_ = J.M(g_241, N.add, ref S[576], arm_243);
_ = J.Set(J.Get(g_241, N.rotation, ref S[580]), N.y, ref S[581], Lib.Atan2(J.Xn(t_238, ref S[578]), J.Zn(t_238, ref S[579])));
Val rod_244 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.12d, 1.4d, 0.12d), J.Get(self, N.rustM, ref S[582]));
_ = J.Set(J.Get(rod_244, N.position, ref S[584]), N.y, ref S[585], 0.7d);
_ = J.M(arm_243, N.add, ref S[586], rod_244);
Val knob_245 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.16d, 6d, 5d), J.Get(self, N.brassM, ref S[587]));
_ = J.Set(J.Get(knob_245, N.position, ref S[589]), N.y, ref S[590], 1.4d);
_ = J.M(arm_243, N.add, ref S[591], knob_245);
Val mast_246 = J.C(lv_235, (Val)new Three.Group());
Val mp_247 = J.M(J.M(J.M(p_237, N.clone, ref S[592]), N.addScaledVector, ref S[593], t_238, 1.2d), N.addScaledVector, ref S[594], n_239, 1.4d);
_ = J.M(J.M(J.Get(mast_246, N.position, ref S[595]), N.copy, ref S[596], mp_247), N.setY, ref S[597], Lib.Max(J.Yn(p_237, ref S[598]), J.N((J.Eq(gy_236(J.Xn(mp_247, ref S[599]), J.Zn(mp_247, ref S[600])), (Val)((-double.PositiveInfinity))) ? J.Y(p_237, ref S[601]) : gy_236(J.Xn(mp_247, ref S[602]), J.Zn(mp_247, ref S[603]))))));
Val pole_248 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.08d, 0.1d, 3.2d, 5d), J.Get(self, N.ironM, ref S[604]));
_ = J.Set(J.Get(pole_248, N.position, ref S[606]), N.y, ref S[607], 1.6d);
_ = J.M(mast_246, N.add, ref S[608], pole_248);
Val arrow_249 = (Val)new Three.Group();
_ = J.Set(J.Get(arrow_249, N.position, ref S[610]), N.y, ref S[611], 3.3d);
_ = J.M(mast_246, N.add, ref S[612], arrow_249);
Val am_250 = (Val)new Three.MeshBasicMaterial(J.O(L2, 16765024d));
Val sh_251 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.22d, 0.22d, 1.2d), am_250);
_ = J.M(arrow_249, N.add, ref S[613], sh_251);
Val hd_252 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.4d, 0.7d, 4d), am_250);
_ = J.Set(J.Get(hd_252, N.rotation, ref S[615]), N.x, ref S[616], (Math.PI / 2d));
_ = J.Set(J.Get(hd_252, N.position, ref S[618]), N.z, ref S[619], 0.9d);
_ = J.M(arrow_249, N.add, ref S[620], hd_252);
Val dirs_253 = J.M(J.Get(J.Get(r_232, N.b, ref S[621]), N.opts, ref S[622]), N.map, ref S[623], J.F1((_22, o_257) => { Val a_258 = J.M(self, N.at, ref S[624], J.Get(o_257, N.rail, ref S[625]), 0d, (Val)new Three.Vector3());
Val b_259 = J.M(self, N.at, ref S[626], J.Get(o_257, N.rail, ref S[627]), Lib.Min(J.Gn(J.Get(o_257, N.rail, ref S[628]), N.len, ref S[629]), 7d), (Val)new Three.Vector3());
return (Val)(Lib.Atan2((J.Xn(b_259, ref S[630]) - J.Xn(a_258, ref S[631])), (J.Zn(b_259, ref S[632]) - J.Zn(a_258, ref S[633]))));
}));
Val L2_254 = J.O(L16, i_231, at_240, arm_243, arrow_249, dirs_253, r_232);
_ = J.SetK(J.Get(self, N.levers, ref S[635]), i_231, L2_254);
return L2_254;
}
public static Val Trun_41_idx(Val self, Val r_260, Val s_261) { Val c_262 = J.Get(r_260, N.cum, ref S[636]);
double lo_263 = 0d;
double hi_264 = (J.Len(c_262) - 1d);
if ((J.N(s_261) <= 0d)) { return (Val)(0d);
}
if ((J.N(s_261) >= J.Gn(r_260, N.len, ref S[638]))) { return (Val)((J.Len(c_262) - 2d));
}
while (((hi_264 - lo_263) > 1d)) { double m_265 = (double)(J.I((lo_263 + hi_264)) >> (J.I(1d) & 31));
if (J.Le(J.At(c_262, m_265), s_261)) { _ = (lo_263 = m_265);
} else { _ = (hi_264 = m_265);
}
}
return (Val)(lo_263);
}
public static Val Trun_41_at(Val self, Val r_266, Val s_267, Val out_268) { Val i_269 = J.M(self, N.idx, ref S[639], r_266, s_267);
Val a_270 = J.GetK(J.Get(r_266, N.pts, ref S[640]), i_269);
Val b_271 = J.GetK(J.Get(r_266, N.pts, ref S[641]), J.Add(i_269, (Val)(1d)));
double t_272 = Lib.Max(0d, Lib.Min(1d, ((J.N(s_267) - J.N(J.GetK(J.Get(r_266, N.cum, ref S[642]), i_269))) / Lib.Max(0.000001d, (J.N(J.GetK(J.Get(r_266, N.cum, ref S[643]), J.Add(i_269, (Val)(1d)))) - J.N(J.GetK(J.Get(r_266, N.cum, ref S[644]), i_269)))))));
return J.M(J.M(out_268, N.copy, ref S[645], a_270), N.lerp, ref S[646], b_271, t_272);
}
public static Val Trun_41_tan(Val self, Val r_273, Val s_274, Val out_275) { Val i_276 = J.M(self, N.idx, ref S[647], r_273, s_274);
return J.M(J.M(J.M(out_275, N.copy, ref S[648], J.GetK(J.Get(r_273, N.pts, ref S[649]), J.Add(i_276, (Val)(1d)))), N.sub, ref S[650], J.GetK(J.Get(r_273, N.pts, ref S[651]), i_276)), N.normalize, ref S[652]);
}
public static Val Trun_41_sAt(Val self, Val r_277, Val z_278) { Val best_279 = (Val)(0d);
double bd_280 = 1000000000d;
{ double i_281 = 0d;
for (; (i_281 < J.Len(J.Get(r_277, N.pts, ref S[654]))); i_281++) { { double d_282 = Math.Abs((J.Zn(J.At(J.Get(r_277, N.pts, ref S[655]), i_281), ref S[656]) - J.N(z_278)));
if ((d_282 < bd_280)) { _ = (bd_280 = d_282);
_ = (best_279 = J.At(J.Get(r_277, N.cum, ref S[657]), i_281));
}
} } }
return best_279;
}
public static Val Trun_41_nearLine(Val self, Val p_283, Val d_284) { { Arr t44 = J.It(Lib.Object_values(J.Get(self, N.rails, ref S[658]))); for (int it44 = 0; it44 < t44.n; it44++) { Val r_285 = t44.a[it44];
{ { double i_286 = 0d;
for (; (i_286 < J.Len(J.Get(r_285, N.pts, ref S[660]))); _ = (i_286 += 2d)) { { if ((Lib.Hypot((J.Xn(J.At(J.Get(r_285, N.pts, ref S[667]), i_286), ref S[668]) - J.Xn(p_283, ref S[669])), (J.Zn(J.At(J.Get(r_285, N.pts, ref S[670]), i_286), ref S[671]) - J.Zn(p_283, ref S[672]))) < J.N(d_284))) { return (Val)(true);
}
} } }
} } }
return (Val)(false);
}
public static Val Trun_41_cart(Val self, Val key_287, Val r_288, Val s_289, Val p28_3) { Val o_290 = J.Def(p28_3) ? p28_3 : (Val)J.O0();
Val G_291 = J.Get(self, N.G, ref S[673]);
Val g_292 = J.M(self, N.lv, ref S[674], (Val)new Three.Group());
Val C_293 = J.Get(self, N.cartGeo, ref S[675]);
Val body_294 = (Val)new Three.Group();
_ = J.M(g_292, N.add, ref S[676], body_294);
Val tub_295 = (Val)new Three.Mesh(J.Get(C_293, N.tub, ref S[677]), J.Get(self, N.rustM, ref S[678]));
_ = J.Set(J.Get(tub_295, N.position, ref S[680]), N.y, ref S[681], 0.55d);
_ = J.M(body_294, N.add, ref S[682], tub_295);
{ Arr t46 = (kept301 ??= J.It(J.A((-0.83d), 0.83d))); for (int it46 = 0; it46 < t46.n; it46++) { Val e_304 = t46.a[it46];
{ Val m_305 = (Val)new Three.Mesh(J.Get(C_293, N.side, ref S[683]), J.Get(self, N.rustM, ref S[684]));
_ = J.M(J.Get(m_305, N.position, ref S[685]), N.set, ref S[686], e_304, 0.85d, 0d);
_ = J.M(body_294, N.add, ref S[687], m_305);
} } }
{ Arr t47 = (kept302 ??= J.It(J.A((-1.12d), 1.12d))); for (int it47 = 0; it47 < t47.n; it47++) { Val e_306 = t47.a[it47];
{ Val m_307 = (Val)new Three.Mesh(J.Get(C_293, N.end, ref S[688]), J.Get(self, N.rustM, ref S[689]));
_ = J.M(J.Get(m_307, N.position, ref S[690]), N.set, ref S[691], 0d, 0.85d, e_306);
_ = J.M(body_294, N.add, ref S[692], m_307);
} } }
Val wheels_296 = J.A();
{ Arr t48 = (kept303 ??= J.It(J.A(J.A((-0.9d), (-0.7d)), J.A(0.9d, (-0.7d)), J.A((-0.9d), 0.7d), J.A(0.9d, 0.7d)))); for (int it48 = 0; it48 < t48.n; it48++) { Val x_308 = J.At(t48.a[it48], 0d);
Val z_309 = J.At(t48.a[it48], 1d);
{ Val w_310 = (Val)new Three.Mesh(J.Get(C_293, N.wheel, ref S[693]), J.Get(self, N.darkM, ref S[694]));
_ = J.Set(J.Get(w_310, N.rotation, ref S[696]), N.z, ref S[697], (Math.PI / 2d));
_ = J.M(J.Get(w_310, N.position, ref S[698]), N.set, ref S[699], x_308, 0.32d, z_309);
_ = J.M(body_294, N.add, ref S[700], w_310);
_ = J.M(wheels_296, N.push, ref S[701], w_310);
} } }
Val kettle_297 = (Val)new Three.Mesh(J.Get(C_293, N.kettle, ref S[702]), J.Get(self, N.brassM, ref S[703]));
_ = J.M(J.Get(kettle_297, N.position, ref S[704]), N.set, ref S[705], 0d, 1.05d, 0.72d);
_ = J.M(body_294, N.add, ref S[706], kettle_297);
Val chim_298 = (Val)new Three.Mesh(J.Get(C_293, N.chim, ref S[707]), J.Get(self, N.darkM, ref S[708]));
_ = J.M(J.Get(chim_298, N.position, ref S[709]), N.set, ref S[710], 0d, 1.7d, 0.72d);
_ = J.M(body_294, N.add, ref S[711], chim_298);
Val fire_299 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.4d, 0.22d, 0.12d), J.Get(self, N.fireM, ref S[712]));
_ = J.M(J.Get(fire_299, N.position, ref S[713]), N.set, ref S[714], 0d, 0.85d, 1.12d);
_ = J.Set(fire_299, N.visible, ref S[715], false);
_ = J.M(body_294, N.add, ref S[716], fire_299);
Val glow_300 = M_fx.glowSprite_24((Val)(16752704d), 2.2d, 0.8d);
_ = J.M(J.Get(glow_300, N.position, ref S[717]), N.set, ref S[718], 0d, 1d, 1.2d);
_ = J.Set(glow_300, N.visible, ref S[719], false);
_ = J.M(body_294, N.add, ref S[720], glow_300);
Val water_301 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(0.3d, 10d), J.Get(self, N.waterM, ref S[721]));
_ = J.Set(J.Get(water_301, N.rotation, ref S[723]), N.x, ref S[724], ((-Math.PI) / 2d));
_ = J.M(J.Get(water_301, N.position, ref S[725]), N.set, ref S[726], 0d, 1.47d, 0.72d);
_ = J.Set(water_301, N.visible, ref S[727], false);
_ = J.M(body_294, N.add, ref S[728], water_301);
if (J.T(J.Get(o_290, N.flat, ref S[729]))) { _ = J.Set(kettle_297, N.visible, ref S[731], J.Set(chim_298, N.visible, ref S[730], false));
}
if (J.T(J.Get(o_290, N.parcels, ref S[732]))) { { Arr t51 = (kept304 ??= J.It(J.A(J.A((-0.4d), (-0.5d), 0.5d), J.A(0.4d, (-0.3d), 0.4d), J.A(0d, (-0.1d), 0.35d)))); for (int it51 = 0; it51 < t51.n; it51++) { Val x_311 = J.At(t51.a[it51], 0d);
Val z_312 = J.At(t51.a[it51], 1d);
Val h_313 = J.At(t51.a[it51], 2d);
{ Val b_314 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.6d, h_313, 0.55d), J.Get(self, N.woodM, ref S[733]));
_ = J.M(J.Get(b_314, N.position, ref S[734]), N.set, ref S[735], x_311, ((0.63d + (J.N(h_313) / 2d)) + ((J.N(z_312) > (-0.2d)) ? 0.45d : 0d)), z_312);
_ = J.M(body_294, N.add, ref S[736], b_314);
} } }
}
Val pf_302 = J.O(L17, 0d, 0d, CART_R_32, 0d, 0d, true, 0d, 0d, true);
if (!J.T(J.Get(o_290, N.parcels, ref S[737]))) { _ = J.M(J.Get(G_291, N.platforms, ref S[738]), N.push, ref S[739], pf_302);
}
Val c_303 = J.O(L18, key_287, r_288, s_289, 0d, true, J.O(L19, r_288, s_289), 0d, 0d, 1d, g_292, body_294, wheels_296, kettle_297, fire_299, glow_300, water_301, pf_302, false, (Val)new Three.Vector3(), (Val)new Three.Vector3(), 0d, 0d, 0d, !!J.T(J.Get(o_290, N.parcels, ref S[740])), !!J.T(J.Get(o_290, N.flat, ref S[741])));
_ = J.M(J.Get(self, N.carts, ref S[742]), N.push, ref S[743], c_303);
_ = J.M(self, N.place, ref S[744], c_303);
_ = J.M(J.Get(c_303, N.prev, ref S[745]), N.copy, ref S[746], J.Get(c_303, N.pos, ref S[747]));
return c_303;
}
public static Val Trun_41_place(Val self, Val c_315) { _ = J.M(self, N.at, ref S[748], J.Get(c_315, N.rail, ref S[749]), J.Get(c_315, N.s, ref S[750]), J.Get(c_315, N.pos, ref S[751]));
Val t_316 = J.M(self, N.tan, ref S[752], J.Get(c_315, N.rail, ref S[753]), J.Get(c_315, N.s, ref S[754]), v4_36);
_ = J.Set(c_315, N.yaw, ref S[757], Lib.Atan2(J.Xn(t_316, ref S[755]), J.Zn(t_316, ref S[756])));
_ = J.M(J.Get(J.Get(c_315, N.mesh, ref S[758]), N.position, ref S[759]), N.copy, ref S[760], J.Get(c_315, N.pos, ref S[761]));
_ = J.M(J.Get(J.Get(c_315, N.mesh, ref S[762]), N.rotation, ref S[763]), N.set, ref S[764], 0d, 0d, 0d);
_ = J.Set(J.Get(J.Get(c_315, N.mesh, ref S[767]), N.rotation, ref S[768]), N.order, ref S[769], "YXZ");
_ = J.Set(J.Get(J.Get(c_315, N.mesh, ref S[773]), N.rotation, ref S[774]), N.y, ref S[775], J.Get(c_315, N.yaw, ref S[772]));
_ = J.Set(J.Get(J.Get(c_315, N.mesh, ref S[779]), N.rotation, ref S[780]), N.x, ref S[781], (-Math.Asin(Lib.Max((-1d), Lib.Min(1d, J.Yn(t_316, ref S[778]))))));
Val pf_317 = J.Get(c_315, N.pf, ref S[782]);
_ = J.Set(pf_317, N.x, ref S[785], J.X(J.Get(c_315, N.pos, ref S[783]), ref S[784]));
_ = J.Set(pf_317, N.z, ref S[788], J.Z(J.Get(c_315, N.pos, ref S[786]), ref S[787]));
_ = J.Set(pf_317, N.top, ref S[791], (J.Yn(J.Get(c_315, N.pos, ref S[789]), ref S[790]) + FLOOR_31));
_ = J.Set(pf_317, N.bottom, ref S[793], (J.N(J.Get(pf_317, N.top, ref S[792])) - 0.45d));
return default(Val);
}
public static Val Trun_41_kettleAt(Val self, Val c_318) { return J.M(J.M(J.M(v3_35, N.set, ref S[794], 0d, 1.05d, 0.72d), N.applyEuler, ref S[795], J.Get(J.Get(c_318, N.mesh, ref S[796]), N.rotation, ref S[797])), N.add, ref S[798], J.Get(c_318, N.pos, ref S[799]));
}
public static Val Trun_41_mine(Val self, Val c_319) { Val p_320 = J.Get(J.Get(J.Get(self, N.G, ref S[800]), N.player, ref S[801]), N.pos, ref S[802]);
return (Val)((((Lib.Hypot((J.Xn(p_320, ref S[809]) - J.Xn(J.Get(c_319, N.pos, ref S[810]), ref S[811])), (J.Zn(p_320, ref S[812]) - J.Zn(J.Get(c_319, N.pos, ref S[813]), ref S[814]))) < 1.9d) && (J.Yn(p_320, ref S[818]) > (J.Yn(J.Get(c_319, N.pos, ref S[819]), ref S[820]) - 0.5d))) && (J.Yn(p_320, ref S[824]) < (J.Yn(J.Get(c_319, N.pos, ref S[825]), ref S[826]) + 3d))));
}
public static Val Trun_41_riding(Val self, Val c_321) { return (Val)((J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[827]), N.player, ref S[828]), N.standingOn, ref S[829]), J.Get(c_321, N.pf, ref S[830])) || (J.Gn(c_321, N.rideT, ref S[832]) > 0d)));
}
public static Val Trun_41_rider(Val self) { return J.M(J.Get(self, N.carts, ref S[833]), N.find, ref S[834], J.F1((_34, c_322) => (Val)((!J.T(J.Get(c_322, N.off, ref S[835])) && J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[836]), N.player, ref S[837]), N.standingOn, ref S[838]), J.Get(c_322, N.pf, ref S[839]))))));
}
public static Val Trun_41_steaming(Val self) { return (Val)(J.Len(J.M(J.Get(self, N.carts, ref S[840]), N.filter, ref S[841], J.F1((_36, c_323) => (Val)((!J.T(J.Get(c_323, N.off, ref S[842])) && (J.Gn(c_323, N.fireT, ref S[844]) > 0d)))))));
}
public static Val Trun_41_boil(Val self, Val c_324, Val from_325) { Val G_326 = J.Get(self, N.G, ref S[845]);
if (!J.T(J.Get(c_324, N.water, ref S[846]))) { _ = J.Set(c_324, N.fireT, ref S[847], STEAM_T_22);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.kettleAt, ref S[848], c_324), N.clone, ref S[849]), J.O(L20, 12d, 16752704d, 3d, 0.6d, 0.4d));
_ = J.M(G_326, N.hintOnce, ref S[850], "trun-dry", "The firebox is lit, but the kettle is dry. Water on a hot kettle makes steam.", 7d);
return default(Val);
}
Val t_327 = J.M(self, N.tan, ref S[851], J.Get(c_324, N.rail, ref S[852]), J.Get(c_324, N.s, ref S[853]), v4_36);
Val cy_328 = (J.NN(out Val t59, (J.NN(out Val t60, J.Get(G_326, N.cam, ref S[854])) ? J.Get(t60, N.yaw, ref S[855]) : default(Val))) ? t59 : (Val)(0d));
Val dir_329 = default(Val);
if (((J.N(J.Get(c_324, N.s, ref S[857])) < 3d) && !J.T(J.M(self, N.endOpen, ref S[858], J.Get(c_324, N.rail, ref S[859]), "a")))) { _ = (dir_329 = (Val)(1d));
} else if (((J.N(J.Get(c_324, N.s, ref S[863])) > (J.Gn(J.Get(c_324, N.rail, ref S[864]), N.len, ref S[865]) - 3d)) && !J.T(J.M(self, N.endOpen, ref S[866], J.Get(c_324, N.rail, ref S[867]), "b")))) { _ = (dir_329 = (Val)((-1d)));
} else if ((Math.Abs(J.N(J.Get(c_324, N.v, ref S[869]))) > 0.5d)) { _ = (dir_329 = (Val)(Lib.Sign(J.N(J.Get(c_324, N.v, ref S[870])))));
} else if (J.T(J.M(self, N.mine, ref S[871], c_324))) { _ = (dir_329 = (Val)((J.T(out double t61, Lib.Sign((((-Lib.Sin(J.N(cy_328))) * J.Xn(t_327, ref S[872])) - (Lib.Cos(J.N(cy_328)) * J.Zn(t_327, ref S[873]))))) ? t61 : 1d)));
} else { _ = (dir_329 = (Val)((J.T(out double t62, Lib.Sign((((J.Xn(J.Get(c_324, N.pos, ref S[874]), ref S[875]) - J.Xn(from_325, ref S[876])) * J.Xn(t_327, ref S[877])) + ((J.Zn(J.Get(c_324, N.pos, ref S[878]), ref S[879]) - J.Zn(from_325, ref S[880])) * J.Zn(t_327, ref S[881]))))) ? t62 : 1d)));
}



_ = J.Set(c_324, N.dir, ref S[882], dir_329);
_ = J.Set(c_324, N.steamT, ref S[883], STEAM_T_22);
_ = J.Set(c_324, N.fireT, ref S[885], Lib.Max((J.T(out double t63, J.Gn(c_324, N.fireT, ref S[884])) ? t63 : 0d), STEAM_T_22));
_ = J.Set(c_324, N.water, ref S[886], 0d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.kettleAt, ref S[887], c_324), N.clone, ref S[888]), J.O(L21, 30d, 15790320d, 5d, 0.9d, 0.6d, 3d));
_ = M_input.rumble_8(0.5d, 0.4d, 200d);
_ = J.M(G_326, N.hintOnce, ref S[889], "trun-steam", "Under steam! It runs until the end of the line, and climbs any grade.", 8d);
return default(Val);
}
public static Val Trun_41_endOpen(Val self, Val r_330, Val end_331) { Val c_332 = J.GetK(r_330, end_331);
return (Val)(((!!J.T(c_332) && !J.Eq(c_332, (Val)("kick"))) && !J.T(J.Get(c_332, N.kick, ref S[890]))));
}
public static Val Trun_41_hitBuffer(Val self, Val c_333, Val kick_334) { Val G_335 = J.Get(self, N.G, ref S[891]);
Val pl_336 = J.Get(G_335, N.player, ref S[892]);
double sp_337 = Math.Abs(J.N(J.Get(c_333, N.v, ref S[893])));
Val t_338 = J.M(J.M(self, N.tan, ref S[894], J.Get(c_333, N.rail, ref S[895]), J.Get(c_333, N.s, ref S[896]), v4_36), N.multiplyScalar, ref S[897], (J.T(out double t65, Lib.Sign(J.N(J.Get(c_333, N.v, ref S[898])))) ? t65 : 1d));
if ((J.T(J.M(self, N.riding, ref S[899], c_333)) && (J.T(kick_334) ? (sp_337 > 3d) : (sp_337 > THROW_V_29)))) { double h_340 = (J.T(kick_334) ? (J.N((J.T(J.Get(kick_334, N.@fixed, ref S[900])) ? J.Get(kick_334, N.h, ref S[901]) : (Val)(Lib.Min(sp_337, J.N((J.NN(out Val t66, J.Get(kick_334, N.h, ref S[902])) ? t66 : (Val)(KICK_H_28))))))) / (J.T(out double t67, Lib.Hypot(J.Xn(t_338, ref S[903]), J.Zn(t_338, ref S[904]))) ? t67 : 1d)) : (sp_337 * 0.55d));
_ = J.M(J.Get(pl_336, N.vel, ref S[905]), N.set, ref S[906], (J.Xn(t_338, ref S[907]) * h_340), (J.T(kick_334) ? (J.NN(out Val t68, J.Get(kick_334, N.up, ref S[908])) ? t68 : (Val)(KICK_UP_27)) : (Val)(8d)), (J.Zn(t_338, ref S[909]) * h_340));
_ = J.Set(pl_336, N.grounded, ref S[910], false);
_ = J.Set(pl_336, N.standingOn, ref S[911], Val.Null);
_ = J.Set(pl_336, N.launched, ref S[912], true);
if (J.T(kick_334)) { _ = J.Set(pl_336, N.cannonT, ref S[913], 2d);
_ = J.Set(self, N.kickAt, ref S[915], J.Get(self, N.t, ref S[914]));
_ = J.Set(self, N.kickV, ref S[916], sp_337);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
}
_ = J.Set(c_333, N.rideT, ref S[917], 0d);
}
if ((sp_337 > 2d)) { _ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.M(self, N.at, ref S[918], J.Get(c_333, N.rail, ref S[919]), J.Get(c_333, N.s, ref S[920]), v3_35), N.clone, ref S[921]), N.setY, ref S[922], (J.Yn(J.Get(c_333, N.pos, ref S[923]), ref S[924]) + 0.8d)), J.O(L20, 10d, 13680800d, 3d, 0.5d, 0.4d));
if ((sp_337 > 6d)) { _ = J.M(G_335, N.shake, ref S[925], 0.2d);
}
}
Val rode_339 = (J.T(out Val t69, J.M(self, N.mine, ref S[926], c_333)) ? (Val)(!J.T(J.Get(c_333, N.parcels, ref S[927]))) : t69);
_ = J.Set(c_333, N.v, ref S[931], ((!J.T(rode_339) && (Math.Abs(J.N(J.Get(c_333, N.v, ref S[929]))) > 1d)) ? ((-J.N(J.Get(c_333, N.v, ref S[930]))) * 0.15d) : 0d));
_ = J.Set(c_333, N.steamT, ref S[932], 0d);
if (J.T(rode_339)) { _ = J.Set(c_333, N.held, ref S[933], true);
}
return default(Val);
}
public static Val Trun_41_derail(Val self, Val c_341, Val hint_342) { Val G_343 = J.Get(self, N.G, ref S[934]);
_ = J.Set(c_341, N.off, ref S[935], true);
_ = J.Set(c_341, N.fallT, ref S[936], 2.6d);
Val t_344 = J.M(self, N.tan, ref S[937], J.Get(c_341, N.rail, ref S[938]), J.Get(c_341, N.s, ref S[939]), v4_36);
_ = J.Set(c_341, N.fv, ref S[944], (Val)new Three.Vector3((J.Xn(t_344, ref S[940]) * J.N(J.Get(c_341, N.v, ref S[941]))), 2d, (J.Zn(t_344, ref S[942]) * J.N(J.Get(c_341, N.v, ref S[943])))));
_ = J.Set(c_341, N.steamT, ref S[946], J.Set(c_341, N.fireT, ref S[945], 0d));
_ = J.Set(J.Get(c_341, N.pf, ref S[948]), N.top, ref S[949], (-1000000000d));
_ = J.Set(J.Get(c_341, N.pf, ref S[951]), N.bottom, ref S[952], ((-1000000000d) - 1d));
_ = J.Set(c_341, N.rideT, ref S[953], 0d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
if (J.T(hint_342)) { _ = J.M(G_343, N.hintOnce, ref S[954], J.At(hint_342, 0d), J.At(hint_342, 1d), 9d);
} else { _ = J.M(G_343, N.hintOnce, ref S[955], "trun-fell", "The span gave way. Prop it from the stump below first: Terra.", 8d);
}
return default(Val);
}
public static Val Trun_41_stepCart(Val self, Val c_345, Val dt_346) { Val G_347 = J.Get(self, N.G, ref S[956]);
Val S_348 = J.Get(J.Get(G_347, N.state, ref S[957]), N.trun, ref S[958]);
if (J.T(J.Get(c_345, N.off, ref S[959]))) { _ = J.Set(J.Tmp(out Val t72, J.Get(c_345, N.fv, ref S[960])), N.y, ref S[962], (J.Yn(t72, ref S[961]) - (30d * J.N(dt_346))));
_ = J.M(J.Get(c_345, N.pos, ref S[963]), N.addScaledVector, ref S[964], J.Get(c_345, N.fv, ref S[965]), dt_346);
_ = J.M(J.Get(J.Get(c_345, N.mesh, ref S[966]), N.position, ref S[967]), N.copy, ref S[968], J.Get(c_345, N.pos, ref S[969]));
_ = J.Set(J.Tmp(out Val t73, J.Get(J.Get(c_345, N.mesh, ref S[970]), N.rotation, ref S[971])), N.z, ref S[973], (J.Zn(t73, ref S[972]) + (J.N(dt_346) * 2d)));
if ((J.Set(c_345, N.fallT, ref S[977], (J.N(J.Get(c_345, N.fallT, ref S[976])) - J.N(dt_346))) <= 0d)) { _ = J.Set(c_345, N.off, ref S[978], false);
_ = J.Set(c_345, N.rail, ref S[981], J.Get(J.Get(c_345, N.home, ref S[979]), N.rail, ref S[980]));
_ = J.Set(c_345, N.s, ref S[984], J.Get(J.Get(c_345, N.home, ref S[982]), N.s, ref S[983]));
_ = J.Set(c_345, N.v, ref S[985], 0d);
_ = J.Set(c_345, N.held, ref S[986], true);
_ = J.Set(c_345, N.water, ref S[987], 0d);
_ = J.Set(c_345, N.steamT, ref S[989], J.Set(c_345, N.fireT, ref S[988], 0d));
_ = J.M(self, N.place, ref S[990], c_345);
_ = M_fx.burst_22(J.M(J.M(J.Get(c_345, N.pos, ref S[991]), N.clone, ref S[992]), N.setY, ref S[993], (J.Yn(J.Get(c_345, N.pos, ref S[994]), ref S[995]) + 1d)), J.O(L20, 20d, 16767136d, 4d, 0.6d, 0.5d));
}
return default(Val);
}
Val r_349 = J.Get(c_345, N.rail, ref S[996]);
Val t_350 = J.M(self, N.tan, ref S[997], r_349, J.Get(c_345, N.s, ref S[998]), v4_36);
double slope_351 = J.Yn(t_350, ref S[999]);
double a_352 = ((-GR_19) * slope_351);
_ = J.Set(c_345, N.fireT, ref S[1001], Lib.Max(0d, ((J.T(out double t74, J.Gn(c_345, N.fireT, ref S[1000])) ? t74 : 0d) - J.N(dt_346))));
if ((J.Gn(c_345, N.steamT, ref S[1003]) > 0d)) { _ = J.Set(c_345, N.steamT, ref S[1005], (J.Gn(c_345, N.steamT, ref S[1004]) - J.N(dt_346)));
if (((J.N(J.Get(c_345, N.v, ref S[1008])) * J.N(J.Get(c_345, N.dir, ref S[1009]))) < STEAM_V_23)) { _ = (a_352 += (STEAM_A_24 * J.N(J.Get(c_345, N.dir, ref S[1010]))));
}
if ((Lib.Random() < (J.N(dt_346) * 16d))) { _ = M_fx.spawn_19(J.M(J.M(J.M(v3_35, N.set, ref S[1011], 0d, 2d, 0.72d), N.applyEuler, ref S[1012], J.Get(J.Get(c_345, N.mesh, ref S[1013]), N.rotation, ref S[1014])), N.add, ref S[1015], J.Get(c_345, N.pos, ref S[1016])), J.O(L22, (Lib.Random() - 0.5d), (3d + (Lib.Random() * 2d)), (Lib.Random() - 0.5d)), J.O(L23, 16053492d, 1.1d, 0.7d));
}
}
if (J.T((J.NN(out Val t75, J.Get(c_345, N.drive, ref S[1017])) ? J.CS(t75, c_345, c_345, dt_346) : default(Val)))) { } else if (((J.T(J.Get(c_345, N.held, ref S[1018])) && !(J.Gn(c_345, N.steamT, ref S[1020]) > 0d)) && (Math.Abs(J.N(J.Get(c_345, N.v, ref S[1022]))) < 0.05d))) { _ = J.Set(c_345, N.v, ref S[1023], 0d);
} else if ((((Math.Abs(J.N(J.Get(c_345, N.v, ref S[1025]))) < 0.25d) && (Math.Abs(slope_351) < STATIC_21)) && !(J.Gn(c_345, N.steamT, ref S[1027]) > 0d))) { _ = J.Set(c_345, N.v, ref S[1028], 0d);
} else { _ = J.Set(c_345, N.v, ref S[1030], J.Add(J.Get(c_345, N.v, ref S[1029]), (Val)((a_352 * J.N(dt_346)))));
_ = J.Set(c_345, N.v, ref S[1034], (J.N(J.Get(c_345, N.v, ref S[1031])) - (Lib.Sign(J.N(J.Get(c_345, N.v, ref S[1032]))) * Lib.Min(Math.Abs(J.N(J.Get(c_345, N.v, ref S[1033]))), (FRIC_20 * J.N(dt_346))))));
}


_ = J.Set(c_345, N.v, ref S[1036], Lib.Max((-VMAX_26), Lib.Min(VMAX_26, J.N(J.Get(c_345, N.v, ref S[1035])))));
if ((Math.Abs(J.N(J.Get(c_345, N.v, ref S[1038]))) > 0.05d)) { _ = J.Set(c_345, N.held, ref S[1039], false);
}
if ((Math.Abs(J.N(J.Get(c_345, N.v, ref S[1041]))) > 0.05d)) { Val ahead_354 = J.M(self, N.at, ref S[1042], r_349, Lib.Max(0d, Lib.Min(J.Gn(r_349, N.len, ref S[1043]), J.N(J.Add(J.Get(c_345, N.s, ref S[1044]), (Val)((Lib.Sign(J.N(J.Get(c_345, N.v, ref S[1045]))) * 1.6d)))))), v3_35);
{ Arr t76 = J.It((J.T(out Val t77, (J.NN(out Val t78, J.Get(G_347, N.spells, ref S[1046])) ? J.Get(t78, N.pillars, ref S[1047]) : default(Val))) ? t77 : J.A())); for (int it76 = 0; it76 < t76.n; it76++) { Val p_355 = t76.a[it76];
{ if (((((J.Gn(p_355, N.life, ref S[1049]) > 0d) && (Lib.Hypot((J.Xn(ahead_354, ref S[1055]) - J.Xn(p_355, ref S[1056])), (J.Zn(ahead_354, ref S[1057]) - J.Zn(p_355, ref S[1058]))) < (J.Gn(p_355, N.r, ref S[1059]) + 0.4d))) && (J.N(J.Get(p_355, N.top, ref S[1062])) > (J.Yn(ahead_354, ref S[1063]) + 0.6d))) && ((J.N(J.Get(p_355, N.top, ref S[1066])) - 6d) < (J.Yn(ahead_354, ref S[1067]) + 1d)))) { _ = J.M(self, N.hitBuffer, ref S[1068], c_345, false);
break;
}
} } }
}
_ = J.Set(c_345, N.s, ref S[1071], J.Add(J.Get(c_345, N.s, ref S[1069]), (Val)((J.N(J.Get(c_345, N.v, ref S[1070])) * J.N(dt_346)))));
{ double guard_356 = 0d;
for (; ((guard_356 < 4d) && ((J.N(J.Get(c_345, N.s, ref S[1074])) > J.Gn(r_349, N.len, ref S[1075])) || (J.N(J.Get(c_345, N.s, ref S[1077])) < 0d))); guard_356++) { { string end_357 = ((J.N(J.Get(c_345, N.s, ref S[1080])) > J.Gn(r_349, N.len, ref S[1081])) ? "b" : "a");
double ov_358 = ((end_357 == "b") ? (J.N(J.Get(c_345, N.s, ref S[1082])) - J.Gn(r_349, N.len, ref S[1083])) : (-J.N(J.Get(c_345, N.s, ref S[1084]))));
Val cn_359 = J.GetK(r_349, end_357);
if ((J.T(cn_359) && !J.Eq(J.Get(cn_359, N.sw, ref S[1085]), default(Val)))) { _ = (cn_359 = J.GetK(J.Get(cn_359, N.opts, ref S[1086]), (J.T(out Val t79, J.GetK(J.Get(S_348, N.sw, ref S[1087]), J.Get(cn_359, N.sw, ref S[1088]))) ? t79 : (Val)(0d))));
}
if (J.T((J.NN(out Val t80, cn_359) ? J.Get(t80, N.broken, ref S[1089]) : default(Val)))) { _ = J.Set(c_345, N.s, ref S[1091], ((end_357 == "b") ? J.Gn(r_349, N.len, ref S[1090]) : 0d));
_ = J.M(self, N.derail, ref S[1092], c_345, J.Get(cn_359, N.hint, ref S[1093]));
return default(Val);
}
if (((!J.T(cn_359) || J.Eq(cn_359, (Val)("kick"))) || J.T(J.Get(cn_359, N.kick, ref S[1094])))) { _ = J.Set(c_345, N.s, ref S[1096], ((end_357 == "b") ? J.Gn(r_349, N.len, ref S[1095]) : 0d));
_ = J.M(self, N.hitBuffer, ref S[1097], c_345, (J.Eq(cn_359, (Val)("kick")) ? (Val)J.O0() : (J.T(out Val t81, (J.NN(out Val t82, cn_359) ? J.Get(t82, N.kick, ref S[1098]) : default(Val))) ? t81 : (Val)(false))));
break;
}
double sp_360 = Math.Abs(J.N(J.Get(c_345, N.v, ref S[1099])));
_ = (r_349 = J.Set(c_345, N.rail, ref S[1101], J.Get(cn_359, N.rail, ref S[1100])));
if (J.Eq(J.Get(cn_359, N.end, ref S[1102]), (Val)("a"))) { _ = J.Set(c_345, N.s, ref S[1103], ov_358);
_ = J.Set(c_345, N.v, ref S[1104], sp_360);
} else { _ = J.Set(c_345, N.s, ref S[1106], (J.Gn(r_349, N.len, ref S[1105]) - ov_358));
_ = J.Set(c_345, N.v, ref S[1107], (-sp_360));
}
if ((J.Gn(c_345, N.steamT, ref S[1109]) > 0d)) { _ = J.Set(c_345, N.dir, ref S[1111], Lib.Sign(J.N(J.Get(c_345, N.v, ref S[1110]))));
}
} } }
if ((((J.Eq(r_349, J.Get(self, N.trestle, ref S[1112])) && !J.T(J.M(self, N.propped, ref S[1113]))) && J.Gt(J.Get(c_345, N.s, ref S[1117]), J.Add(J.Get(J.Get(self, N.gap, ref S[1118]), N.s0, ref S[1119]), (Val)(0.5d)))) && (J.N(J.Get(c_345, N.s, ref S[1123])) < (J.N(J.Get(J.Get(self, N.gap, ref S[1124]), N.s1, ref S[1125])) - 0.5d)))) { _ = J.M(self, N.derail, ref S[1126], c_345);
return default(Val);
}
{ Arr t83 = J.It(J.Get(self, N.carts, ref S[1127])); for (int it83 = 0; it83 < t83.n; it83++) { Val o_361 = t83.a[it83];
{ if ((((!J.Eq(o_361, c_345) && !J.T(J.Get(o_361, N.off, ref S[1128]))) && J.Eq(J.Get(o_361, N.rail, ref S[1129]), J.Get(c_345, N.rail, ref S[1130]))) && (Math.Abs((J.N(J.Get(o_361, N.s, ref S[1133])) - J.N(J.Get(c_345, N.s, ref S[1134])))) < 2.4d))) { double d_362 = (J.T(out double t84, Lib.Sign((J.N(J.Get(o_361, N.s, ref S[1135])) - J.N(J.Get(c_345, N.s, ref S[1136]))))) ? t84 : 1d);
if ((((J.N(J.Get(c_345, N.v, ref S[1139])) - J.N(J.Get(o_361, N.v, ref S[1140]))) * d_362) > 0d)) { Val cv_363 = J.Get(c_345, N.v, ref S[1141]);
_ = J.Set(c_345, N.v, ref S[1143], J.Get(o_361, N.v, ref S[1142]));
_ = J.Set(o_361, N.v, ref S[1144], cv_363);
if ((J.Gn(c_345, N.steamT, ref S[1146]) > 0d)) { _ = J.Set(c_345, N.steamT, ref S[1147], 0d);
}
}
_ = J.Set(c_345, N.s, ref S[1149], (J.N(J.Get(o_361, N.s, ref S[1148])) - (d_362 * 2.4d)));
if (((J.N(J.Get(c_345, N.s, ref S[1151])) < 0d) || (J.N(J.Get(c_345, N.s, ref S[1155])) > J.Gn(J.Get(c_345, N.rail, ref S[1156]), N.len, ref S[1157])))) { _ = J.Set(c_345, N.s, ref S[1161], Lib.Max(0d, Lib.Min(J.Gn(J.Get(c_345, N.rail, ref S[1158]), N.len, ref S[1159]), J.N(J.Get(c_345, N.s, ref S[1160])))));
}
}
} } }
_ = J.M(J.Get(c_345, N.prev, ref S[1162]), N.copy, ref S[1163], J.Get(c_345, N.pos, ref S[1164]));
_ = J.M(self, N.place, ref S[1165], c_345);
double roll_353 = ((J.N(J.Get(c_345, N.v, ref S[1166])) * J.N(dt_346)) / 0.32d);
{ Arr t85 = J.It(J.Get(c_345, N.wheels, ref S[1167])); for (int it85 = 0; it85 < t85.n; it85++) { Val w_364 = t85.a[it85];
{ _ = J.Set(J.Tmp(out Val t86, J.Get(w_364, N.rotation, ref S[1168])), N.x, ref S[1170], (J.Xn(t86, ref S[1169]) + roll_353));
} } }
if (J.Eq(J.Get(J.Get(G_347, N.player, ref S[1171]), N.standingOn, ref S[1172]), J.Get(c_345, N.pf, ref S[1173]))) { _ = J.Set(c_345, N.rideT, ref S[1174], 0.15d);
} else { _ = J.Set(c_345, N.rideT, ref S[1176], (J.Gn(c_345, N.rideT, ref S[1175]) - J.N(dt_346)));
}
if (((J.Gn(c_345, N.rideT, ref S[1178]) > 0d) && !J.T(J.Get(c_345, N.parcels, ref S[1179])))) { Val pl_365 = J.Get(G_347, N.player, ref S[1180]);
if ((((Lib.Hypot((J.Xn(J.Get(pl_365, N.pos, ref S[1189]), ref S[1190]) - J.Xn(J.Get(c_345, N.prev, ref S[1191]), ref S[1192])), (J.Zn(J.Get(pl_365, N.pos, ref S[1193]), ref S[1194]) - J.Zn(J.Get(c_345, N.prev, ref S[1195]), ref S[1196]))) < (CART_R_32 + 0.6d)) && (J.Yn(J.Get(pl_365, N.pos, ref S[1201]), ref S[1202]) > (J.Yn(J.Get(c_345, N.prev, ref S[1203]), ref S[1204]) - 0.5d))) && (J.Yn(J.Get(pl_365, N.pos, ref S[1209]), ref S[1210]) < ((J.Yn(J.Get(c_345, N.prev, ref S[1211]), ref S[1212]) + FLOOR_31) + 1.2d)))) { _ = J.M(J.Get(pl_365, N.pos, ref S[1213]), N.add, ref S[1214], J.M(J.M(v3_35, N.copy, ref S[1215], J.Get(c_345, N.pos, ref S[1216])), N.sub, ref S[1217], J.Get(c_345, N.prev, ref S[1218])));
} else { _ = J.Set(c_345, N.rideT, ref S[1219], 0d);
}
}
_ = J.Set(J.Get(c_345, N.waterM, ref S[1222]), N.visible, ref S[1223], !!J.T(J.Get(c_345, N.water, ref S[1221])));
_ = J.Set(J.Get(c_345, N.fire, ref S[1230]), N.visible, ref S[1231], J.Set(J.Get(c_345, N.glow, ref S[1228]), N.visible, ref S[1229], (J.Gn(c_345, N.fireT, ref S[1227]) > 0d)));
return default(Val);
}
public static Val Trun_41_propped(Val self) { Val st_366 = default(Val);
if (J.T(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[1232]), N.state, ref S[1233]), N.trun, ref S[1234]), N.mended, ref S[1235]))) { return (Val)(true);
}
st_366 = J.Get(self, N.stump, ref S[1236]);
return J.M((J.T(out Val t90, (J.NN(out Val t91, J.Get(J.Get(self, N.G, ref S[1237]), N.spells, ref S[1238])) ? J.Get(t91, N.pillars, ref S[1239]) : default(Val))) ? t90 : J.A()), N.some, ref S[1240], J.F1((_43, p_367) => (Val)((((J.Gn(p_367, N.life, ref S[1242]) > 0d) && (Lib.Hypot((J.Xn(p_367, ref S[1247]) - J.Xn(st_366, ref S[1248])), (J.Zn(p_367, ref S[1249]) - J.Zn(st_366, ref S[1250]))) < 1.2d)) && (J.N(J.Get(p_367, N.top, ref S[1253])) > (J.Gn(self, N.gapY, ref S[1254]) - 1d))))));
}
public static Val Trun_41_here(Val self) { return (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[1255]), N.level, ref S[1256]), (Val)("trun")));
}
public static Val Trun_41_fireAt(Val self, Val pos_368, Val r_369) { if (!J.T(J.M(self, N.here, ref S[1257]))) { return (Val)(false);
}
Val G_370 = J.Get(self, N.G, ref S[1258]);
Val S_371 = J.Get(J.Get(G_370, N.state, ref S[1259]), N.trun, ref S[1260]);
bool hit_372 = false;
{ Arr t93 = J.It(J.Get(self, N.lamps, ref S[1261])); for (int it93 = 0; it93 < t93.n; it93++) { Val l_373 = t93.a[it93];
{ if ((!J.T(J.GetK(J.Get(S_371, N.lamps, ref S[1262]), J.Get(l_373, N.i, ref S[1263]))) && (J.N(J.M(pos_368, N.distanceTo, ref S[1267], J.Get(J.Get(l_373, N.lamp, ref S[1268]), N.top, ref S[1269]))) < J.N(J.Add((Val)(1.6d), r_369))))) { _ = J.M(self, N.lightLamp, ref S[1270], J.Get(l_373, N.i, ref S[1271]));
_ = (hit_372 = true);
}
} } }
if (!hit_372) { { Arr t94 = J.It(J.Get(self, N.carts, ref S[1272])); for (int it94 = 0; it94 < t94.n; it94++) { Val c_374 = t94.a[it94];
{ if (((((!J.T(J.Get(c_374, N.off, ref S[1273])) && !J.T(J.Get(c_374, N.flat, ref S[1274]))) && (J.N(J.M(pos_368, N.distanceTo, ref S[1277], J.M(self, N.kettleAt, ref S[1278], c_374))) < J.N(J.Add((Val)(1.5d), r_369)))) && !(J.Gn(c_374, N.steamT, ref S[1280]) > 0d)) && (!J.T(J.M(self, N.mine, ref S[1281], c_374)) || J.T(J.Get(c_374, N.water, ref S[1282]))))) { if ((!(J.Gn(c_374, N.fireT, ref S[1284]) > 0d) || J.T(J.Get(c_374, N.water, ref S[1285])))) { _ = J.M(self, N.boil, ref S[1286], c_374, J.Get(J.Get(G_370, N.player, ref S[1287]), N.pos, ref S[1288]));
}
_ = (hit_372 = true);
break;
}
} } }
}
return (Val)(hit_372);
}
public static Val Trun_41_waterAt(Val self, Val pos_375, Val r_376) { if (!J.T(J.M(self, N.here, ref S[1289]))) { return (Val)(false);
}
Val G_377 = J.Get(self, N.G, ref S[1290]);
bool hit_378 = false;
{ Arr t95 = J.It(J.Get(self, N.carts, ref S[1291])); for (int it95 = 0; it95 < t95.n; it95++) { Val c_379 = t95.a[it95];
{ if (((((!J.T(J.Get(c_379, N.off, ref S[1292])) && !J.T(J.Get(c_379, N.flat, ref S[1293]))) && (J.N(J.M(pos_375, N.distanceTo, ref S[1296], J.M(self, N.kettleAt, ref S[1297], c_379))) < J.N(J.Add((Val)(1.7d), r_376)))) && !(J.Gn(c_379, N.steamT, ref S[1299]) > 0d)) && (!J.T(J.M(self, N.mine, ref S[1300], c_379)) || !J.T(J.Get(c_379, N.water, ref S[1301]))))) { if ((J.Gn(c_379, N.fireT, ref S[1303]) > 0d)) { _ = J.Set(c_379, N.water, ref S[1304], 1d);
_ = J.M(self, N.boil, ref S[1305], c_379, J.Get(J.Get(G_377, N.player, ref S[1306]), N.pos, ref S[1307]));
} else if (!J.T(J.Get(c_379, N.water, ref S[1308]))) { _ = J.Set(c_379, N.water, ref S[1309], 1d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.kettleAt, ref S[1310], c_379), N.clone, ref S[1311]), J.O(L20, 16d, 9097471d, 3d, 0.6d, 0.4d));
_ = J.M(G_377, N.hintOnce, ref S[1312], "trun-fill", "The kettle is full. Now light it with Ember.", 7d);
}

_ = (hit_378 = true);
break;
}
} } }
return (Val)(hit_378);
}
public static Val Trun_41_gust(Val self, Val pl_380, Val f_381) { if ((!J.T(J.M(self, N.here, ref S[1313])) || J.T((J.NN(out Val t96, J.Get(J.Get(self, N.G, ref S[1314]), N.ray, ref S[1315])) ? J.Get(t96, N.riding, ref S[1316]) : default(Val))))) { return default(Val);
}
Val G_382 = J.Get(self, N.G, ref S[1317]);
Val S_383 = J.Get(J.Get(G_382, N.state, ref S[1318]), N.trun, ref S[1319]);
Val p_384 = J.Get(pl_380, N.pos, ref S[1320]);
Val lb_385 = Val.Null;
double ld_386 = 1000000000d;
{ Arr t97 = J.It(J.Get(self, N.levers, ref S[1321])); for (int it97 = 0; it97 < t97.n; it97++) { Val L_394 = t97.a[it97];
{ double dx_395 = (J.Xn(J.Get(L_394, N.pos, ref S[1322]), ref S[1323]) - J.Xn(p_384, ref S[1324]));
double dz_396 = (J.Zn(J.Get(L_394, N.pos, ref S[1325]), ref S[1326]) - J.Zn(p_384, ref S[1327]));
double d_397 = Lib.Hypot(dx_395, dz_396);
if (((((d_397 < 11d) && (Math.Abs((J.Yn(J.Get(L_394, N.pos, ref S[1331]), ref S[1332]) - J.Yn(p_384, ref S[1333]))) < 6d)) && ((d_397 < 2.5d) || ((((dx_395 * J.Xn(f_381, ref S[1336])) + (dz_396 * J.Zn(f_381, ref S[1337]))) / d_397) > 0.55d))) && (d_397 < ld_386))) { _ = (lb_385 = L_394);
_ = (ld_386 = d_397);
}
} } }
Val ride_387 = J.M(self, N.rider, ref S[1338]);
Val c_388 = ride_387;
double cd_389 = 1000000000d;
if (!J.T(c_388)) { { Arr t98 = J.It(J.Get(self, N.carts, ref S[1339])); for (int it98 = 0; it98 < t98.n; it98++) { Val o_398 = t98.a[it98];
{ if (J.T(J.Get(o_398, N.off, ref S[1340]))) { continue;
}
double dx_399 = (J.Xn(J.Get(o_398, N.pos, ref S[1341]), ref S[1342]) - J.Xn(p_384, ref S[1343]));
double dz_400 = (J.Zn(J.Get(o_398, N.pos, ref S[1344]), ref S[1345]) - J.Zn(p_384, ref S[1346]));
double d_401 = Lib.Hypot(dx_399, dz_400);
if (((((d_401 < 9d) && (d_401 < cd_389)) && (Math.Abs((J.Yn(J.Get(o_398, N.pos, ref S[1350]), ref S[1351]) - J.Yn(p_384, ref S[1352]))) < 4d)) && ((((dx_399 * J.Xn(f_381, ref S[1355])) + (dz_400 * J.Zn(f_381, ref S[1356]))) / (J.T(out double t100, d_401) ? t100 : 1d)) > 0.45d))) { _ = (cd_389 = d_401);
_ = (c_388 = o_398);
}
} } }
}
if (((J.T(lb_385) && !J.T(ride_387)) && (ld_386 < cd_389))) { _ = J.SetK(J.Get(S_383, N.sw, ref S[1361]), J.Get(lb_385, N.i, ref S[1358]), (J.T(J.GetK(J.Get(S_383, N.sw, ref S[1359]), J.Get(lb_385, N.i, ref S[1360]))) ? 0d : 1d));
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(lb_385, N.pos, ref S[1362]), N.clone, ref S[1363]), N.setY, ref S[1364], (J.Yn(J.Get(lb_385, N.pos, ref S[1365]), ref S[1366]) + 1.4d)), J.O(L20, 12d, 16765024d, 3d, 0.5d, 0.4d));
_ = J.M(G_382, N.hintOnce, ref S[1367], "trun-points", "The points are thrown: the arrow shows where a cart going down through them will go.", 8d);
_ = J.M(G_382, N.save, ref S[1368]);
return default(Val);
}
if (!J.T(c_388)) { return default(Val);
}
Val t_390 = J.M(self, N.tan, ref S[1369], J.Get(c_388, N.rail, ref S[1370]), J.Get(c_388, N.s, ref S[1371]), v4_36);
double d_391 = ((J.Xn(t_390, ref S[1372]) * J.Xn(f_381, ref S[1373])) + (J.Zn(t_390, ref S[1374]) * J.Zn(f_381, ref S[1375])));
if ((Math.Abs(d_391) < 0.2d)) { return default(Val);
}
double sg_392 = Lib.Sign(d_391);
double upK_393 = (1d - Lib.Max(0d, Lib.Min(0.9d, ((sg_392 * J.Yn(t_390, ref S[1376])) * 3d))));
_ = J.Set(J.Tmp(out Val t102, c_388), N.v, ref S[1378], J.Add(J.Get(t102, N.v, ref S[1377]), (Val)(((sg_392 * PUSH_25) * upK_393))));
_ = J.Set(c_388, N.v, ref S[1380], Lib.Max((-VMAX_26), Lib.Min(VMAX_26, J.N(J.Get(c_388, N.v, ref S[1379])))));
_ = M_fx.burst_22(J.M(J.M(J.Get(c_388, N.pos, ref S[1381]), N.clone, ref S[1382]), N.setY, ref S[1383], (J.Yn(J.Get(c_388, N.pos, ref S[1384]), ref S[1385]) + 1d)), J.O(L24, 10d, 13629183d, 4d, 0.4d, 0.4d, true));
if ((upK_393 < 0.5d)) { _ = J.M(G_382, N.hintOnce, ref S[1386], "trun-steep", "Too steep for the wind to push it up. Steam would climb it.", 7d);
}
return default(Val);
}
public static Val Trun_41_terraAt(Val self, Val t_402) { if ((!J.T(J.M(self, N.here, ref S[1387])) || J.T(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[1388]), N.state, ref S[1389]), N.trun, ref S[1390]), N.mended, ref S[1391])))) { return (Val)(false);
}
Val st_403 = J.Get(self, N.stump, ref S[1392]);
if (((Lib.Hypot((J.Xn(t_402, ref S[1397]) - J.Xn(st_403, ref S[1398])), (J.Zn(t_402, ref S[1399]) - J.Zn(st_403, ref S[1400]))) > 1.4d) || (Math.Abs((J.Yn(t_402, ref S[1403]) - J.Yn(st_403, ref S[1404]))) > 2d))) { return (Val)(false);
}
_ = J.M(J.Get(J.Get(self, N.G, ref S[1405]), N.spells, ref S[1406]), N.stone, ref S[1407], J.X(st_403, ref S[1408]), J.Y(st_403, ref S[1409]), J.Z(st_403, ref S[1410]));
_ = J.M(J.Get(self, N.G, ref S[1411]), N.hintOnce, ref S[1412], "trun-prop", "The pillar props the span. Quick, while it stands: ride a cart over.", 8d);
return (Val)(true);
}
public static Val Trun_41_targets(Val self, Val consider_404, Val wantFire_405, Val wantWater_406) { Val p_408 = default(Val);
if (!J.T(J.M(self, N.here, ref S[1413]))) { return default(Val);
}
Val G_407 = J.Get(self, N.G, ref S[1414]);
p_408 = J.Get(J.Get(G_407, N.player, ref S[1415]), N.pos, ref S[1416]);
Val k_409 = (J.T(wantFire_405) ? (Val)("ember") : (J.T(wantWater_406) ? (Val)("tide") : J.Get(J.Get(G_407, N.spells, ref S[1417]), N.kind, ref S[1418])));
Val S_410 = J.Get(J.Get(G_407, N.state, ref S[1419]), N.trun, ref S[1420]);
bool near_411(Val q_412, double r_413) => ((Lib.Hypot((J.Xn(q_412, ref S[1425]) - J.Xn(p_408, ref S[1426])), (J.Zn(q_412, ref S[1427]) - J.Zn(p_408, ref S[1428]))) < r_413) && (Math.Abs((J.Yn(q_412, ref S[1431]) - J.Yn(p_408, ref S[1432]))) < 7d));
if ((J.Eq(k_409, (Val)("ember")) || J.Eq(k_409, (Val)("fire")))) { { Arr t104 = J.It(J.Get(self, N.lamps, ref S[1433])); for (int it104 = 0; it104 < t104.n; it104++) { Val l_414 = t104.a[it104];
{ if ((!J.T(J.GetK(J.Get(S_410, N.lamps, ref S[1434]), J.Get(l_414, N.i, ref S[1435]))) && near_411(J.Get(J.Get(l_414, N.lamp, ref S[1436]), N.top, ref S[1437]), 14d))) { _ = J.C(consider_404, J.M(J.Get(J.Get(l_414, N.lamp, ref S[1438]), N.top, ref S[1439]), N.clone, ref S[1440]), 0.3d);
}
} } }
{ Arr t105 = J.It(J.Get(self, N.carts, ref S[1441])); for (int it105 = 0; it105 < t105.n; it105++) { Val c_415 = t105.a[it105];
{ if (((((!J.T(J.Get(c_415, N.off, ref S[1442])) && !J.T(J.Get(c_415, N.flat, ref S[1443]))) && J.T(J.Get(c_415, N.water, ref S[1444]))) && !(J.Gn(c_415, N.fireT, ref S[1446]) > 0d)) && near_411(J.Get(c_415, N.pos, ref S[1447]), 12d))) { _ = J.C(consider_404, J.M(J.M(self, N.kettleAt, ref S[1448], c_415), N.clone, ref S[1449]), (J.T(J.M(self, N.mine, ref S[1450], c_415)) ? 1.6d : 0.35d));
}
} } }
}
if ((J.Eq(k_409, (Val)("tide")) || J.Eq(k_409, (Val)("water")))) { { Arr t106 = J.It(J.Get(self, N.carts, ref S[1451])); for (int it106 = 0; it106 < t106.n; it106++) { Val c_416 = t106.a[it106];
{ if (((((!J.T(J.Get(c_416, N.off, ref S[1452])) && !J.T(J.Get(c_416, N.flat, ref S[1453]))) && !(J.Gn(c_416, N.steamT, ref S[1455]) > 0d)) && (!J.T(J.Get(c_416, N.water, ref S[1456])) || (J.Gn(c_416, N.fireT, ref S[1458]) > 0d))) && near_411(J.Get(c_416, N.pos, ref S[1459]), 12d))) { _ = J.C(consider_404, J.M(J.M(self, N.kettleAt, ref S[1460], c_416), N.clone, ref S[1461]), (J.T(J.M(self, N.mine, ref S[1462], c_416)) ? 1.6d : 0.3d));
}
} } }
}
if ((((J.Eq(k_409, (Val)("terra")) && !J.T(J.Get(S_410, N.mended, ref S[1463]))) && !J.T(J.M(self, N.propped, ref S[1464]))) && near_411(J.Get(self, N.stump, ref S[1465]), 10d))) { _ = J.C(consider_404, J.M(J.Get(self, N.stump, ref S[1466]), N.clone, ref S[1467]), 0.6d);
}
return default(Val);
}
public static Val Trun_41_solidHit(Val self, Val pos_417) { if (!J.T(J.M(self, N.here, ref S[1468]))) { return (Val)(false);
}
{ Arr t107 = J.It(J.Get(self, N.carts, ref S[1469])); for (int it107 = 0; it107 < t107.n; it107++) { Val c_418 = t107.a[it107];
{ if ((((!J.T(J.Get(c_418, N.off, ref S[1470])) && !J.T(J.Get(c_418, N.flat, ref S[1471]))) && !(J.T(J.M(self, N.mine, ref S[1472], c_418)) && J.T(J.Get(c_418, N.water, ref S[1473])))) && (J.N(J.M(pos_417, N.distanceTo, ref S[1476], J.M(self, N.kettleAt, ref S[1477], c_418))) < 1.1d))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Trun_41_pound(Val self) { return default(Val);
}
public static Val Trun_41_interact(Val self) { return Val.Null;
}
public static Val Trun_41_lights(Val self) { return J.M(J.Get(self, N.lamps, ref S[1478]), N.map, ref S[1479], J.F1((_55, l_419) => J.Get(l_419, N.lamp, ref S[1480])));
}
public static Val Trun_41_lightLamp(Val self, Val i_420) { Val G_421 = J.Get(self, N.G, ref S[1481]);
Val S_422 = J.Get(J.Get(G_421, N.state, ref S[1482]), N.trun, ref S[1483]);
Val l_423 = J.GetK(J.Get(self, N.lamps, ref S[1484]), i_420);
if ((!J.T(l_423) || J.T(J.GetK(J.Get(S_422, N.lamps, ref S[1485]), i_420)))) { return default(Val);
}
_ = J.SetK(J.Get(S_422, N.lamps, ref S[1487]), i_420, 1d);
_ = J.M(J.Get(l_423, N.lamp, ref S[1488]), N.light, ref S[1489], G_421, true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(l_423, N.lamp, ref S[1490]), N.top, ref S[1491]), J.O(L21, 60d, 16760960d, 8d, 1.1d, 0.5d, 3d));
double n_424 = J.Len(J.M(J.Get(S_422, N.lamps, ref S[1492]), N.filter, ref S[1493], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[1494]), N.setProgress, ref S[1495], n_424);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_input.rumble_8(0.8d, 0.6d, 300d);
if ((J.Eq(i_420, (Val)(1d)) && !J.T(J.Get(S_422, N.mended, ref S[1496])))) { _ = J.Set(S_422, N.mended, ref S[1497], 1d);
_ = J.M(self, N.mend, ref S[1498]);
_ = J.M(J.Get(G_421, N.ui, ref S[1499]), N.hint, ref S[1500], "The beacon's light sets a stone pier under the broken span. The trestle holds now.", 8d);
}
if ((n_424 < 3d)) { _ = J.M(J.Get(G_421, N.ui, ref S[1501]), N.banner, ref S[1502], "a beacon burns", string.Concat(J.S(n_424), " of 3"), "Its light finds the heart");
_ = J.M(J.Get(G_421, N.ui, ref S[1503]), N.objective, ref S[1504], string.Concat("Light the three beacons of Trundlewick &nbsp; ", J.S(n_424), " / 3"), 9d);
} else { _ = J.M(J.Get(G_421, N.ui, ref S[1505]), N.banner, ref S[1506], "all three burn", "The Rail Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_421, N.ui, ref S[1507]), N.objective, ref S[1508], "The Rail Heart is ready: go to it", 12d);
}
_ = J.M(G_421, N.save, ref S[1509]);
return default(Val);
}
public static Val Trun_41_mend(Val self) { _ = J.Set(J.Get(self, N.pier, ref S[1511]), N.visible, ref S[1512], true);
_ = J.Set(J.Get(J.Get(self, N.spanG, ref S[1516]), N.rotation, ref S[1517]), N.x, ref S[1518], J.Get(self, N.spanPitch, ref S[1515]));
return default(Val);
}
public static Val Trun_41_restore(Val self) { Val G_425 = default(Val);
Val S_426 = default(Val);
G_425 = J.Get(self, N.G, ref S[1519]);
S_426 = J.Get(J.Get(G_425, N.state, ref S[1520]), N.trun, ref S[1521]);
_ = J.M(J.Get(self, N.lamps, ref S[1522]), N.forEach, ref S[1523], J.F2((_59, l_427, i_428) => { if (J.T(J.GetK(J.Get(S_426, N.lamps, ref S[1524]), i_428))) { _ = J.M(J.Get(l_427, N.lamp, ref S[1525]), N.light, ref S[1526], G_425, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[1527]), N.setProgress, ref S[1528], J.Len(J.M(J.Get(S_426, N.lamps, ref S[1529]), N.filter, ref S[1530], Lib.g_Boolean)));
if (J.T(J.Get(S_426, N.mended, ref S[1531]))) { _ = J.M(self, N.mend, ref S[1532]);
}
if (J.T(J.Get(S_426, N.bram, ref S[1533]))) { Val c_429 = J.M(J.Get(self, N.carts, ref S[1534]), N.find, ref S[1535], J.F1((_60, q_430) => (Val)(J.Eq(J.Get(q_430, N.key, ref S[1536]), (Val)("bram")))));
_ = J.Set(c_429, N.rail, ref S[1539], J.Get(J.Get(self, N.yard, ref S[1537]), N.A, ref S[1538]));
_ = J.Set(c_429, N.s, ref S[1543], (J.Gn(J.Get(J.Get(self, N.yard, ref S[1540]), N.A, ref S[1541]), N.len, ref S[1542]) - 1.4d));
_ = J.Set(c_429, N.home, ref S[1546], J.O(L19, J.Get(c_429, N.rail, ref S[1544]), J.Get(c_429, N.s, ref S[1545])));
_ = J.M(self, N.place, ref S[1547], c_429);
}
return default(Val);
}
public static Val Trun_41_update(Val self, Val dt_431) { Val p_435 = default(Val);
Val G_432 = J.Get(self, N.G, ref S[1548]);
_ = J.Set(self, N.t, ref S[1550], J.Add(J.Get(self, N.t, ref S[1549]), dt_431));
_ = J.M(J.Get(self, N.heart, ref S[1551]), N.update, ref S[1552], dt_431, G_432);
{ Arr t111 = J.It(J.Get(self, N.lamps, ref S[1553])); for (int it111 = 0; it111 < t111.n; it111++) { Val l_438 = t111.a[it111];
{ if (J.Is1(out Val t112, J.Get(l_438, N.lamp, ref S[1554])) && J.NN(out Val t113, J.Get(t112, N.update, ref S[1555]))) { _ = J.CS(t113, t112, dt_431, G_432); }
} } }
if (!J.T(J.M(self, N.here, ref S[1556]))) { return default(Val);
}
Val S_433 = J.Get(J.Get(G_432, N.state, ref S[1557]), N.trun, ref S[1558]);
Val pl_434 = J.Get(G_432, N.player, ref S[1559]);
p_435 = J.Get(pl_434, N.pos, ref S[1560]);
{ Arr t114 = J.It(J.Get(self, N.carts, ref S[1561])); for (int it114 = 0; it114 < t114.n; it114++) { Val c_439 = t114.a[it114];
{ _ = J.M(self, N.stepCart, ref S[1562], c_439, dt_431);
} } }
Val pr_436 = J.M(self, N.propped, ref S[1563]);
if ((J.T(pr_436) && !J.T(J.Get(S_433, N.mended, ref S[1564])))) { { Arr t115 = J.It(J.Get(self, N.carts, ref S[1565])); for (int it115 = 0; it115 < t115.n; it115++) { Val c_440 = t115.a[it115];
{ if ((((!J.T(J.Get(c_440, N.off, ref S[1566])) && J.Eq(J.Get(c_440, N.rail, ref S[1567]), J.Get(self, N.trestle, ref S[1568]))) && (J.N(J.Get(c_440, N.s, ref S[1572])) > (J.N(J.Get(J.Get(self, N.gap, ref S[1573]), N.s0, ref S[1574])) - 10d))) && J.Lt(J.Get(c_440, N.s, ref S[1578]), J.Add(J.Get(J.Get(self, N.gap, ref S[1579]), N.s1, ref S[1580]), (Val)(10d))))) { { Arr t116 = J.It((J.T(out Val t117, (J.NN(out Val t118, J.Get(G_432, N.spells, ref S[1581])) ? J.Get(t118, N.pillars, ref S[1582]) : default(Val))) ? t117 : J.A())); for (int it116 = 0; it116 < t116.n; it116++) { Val q_441 = t116.a[it116];
{ if (((J.Gn(q_441, N.life, ref S[1584]) > 0d) && (Lib.Hypot((J.Xn(q_441, ref S[1591]) - J.Xn(J.Get(self, N.stump, ref S[1592]), ref S[1593])), (J.Zn(q_441, ref S[1594]) - J.Zn(J.Get(self, N.stump, ref S[1595]), ref S[1596]))) < 1.2d))) { _ = J.Set(q_441, N.life, ref S[1598], Lib.Max(J.Gn(q_441, N.life, ref S[1597]), 1.5d));
}
} } }
}
} } }
}
if (!J.T(J.Get(S_433, N.mended, ref S[1599]))) { double want_442 = (J.T(pr_436) ? J.Gn(self, N.spanPitch, ref S[1600]) : (J.Gn(self, N.spanPitch, ref S[1601]) + 0.42d));
_ = J.Set(J.Tmp(out Val t119, J.Get(J.Get(self, N.spanG, ref S[1602]), N.rotation, ref S[1603])), N.x, ref S[1608], (J.Xn(t119, ref S[1604]) + ((want_442 - J.Xn(J.Get(J.Get(self, N.spanG, ref S[1605]), N.rotation, ref S[1606]), ref S[1607])) * Lib.Min(1d, (J.N(dt_431) * 6d)))));
}
{ Arr t120 = J.It(J.Get(self, N.levers, ref S[1609])); for (int it120 = 0; it120 < t120.n; it120++) { Val L_443 = t120.a[it120];
{ Val k_444 = (J.T(out Val t121, J.GetK(J.Get(S_433, N.sw, ref S[1610]), J.Get(L_443, N.i, ref S[1611]))) ? t121 : (Val)(0d));
_ = J.Set(J.Tmp(out Val t122, J.Get(J.Get(L_443, N.arm, ref S[1612]), N.rotation, ref S[1613])), N.z, ref S[1618], (J.Zn(t122, ref S[1614]) + (((J.T(k_444) ? (-0.6d) : 0.6d) - J.Zn(J.Get(J.Get(L_443, N.arm, ref S[1615]), N.rotation, ref S[1616]), ref S[1617])) * Lib.Min(1d, (J.N(dt_431) * 10d)))));
Val want_445 = J.GetK(J.Get(L_443, N.dirs, ref S[1619]), k_444);
_ = J.Set(J.Tmp(out Val t123, J.Get(J.Get(L_443, N.arrow, ref S[1620]), N.rotation, ref S[1621])), N.y, ref S[1629], (J.Yn(t123, ref S[1622]) + (Lib.Atan2(Lib.Sin((J.N(want_445) - J.Yn(J.Get(J.Get(L_443, N.arrow, ref S[1623]), N.rotation, ref S[1624]), ref S[1625]))), Lib.Cos((J.N(want_445) - J.Yn(J.Get(J.Get(L_443, N.arrow, ref S[1626]), N.rotation, ref S[1627]), ref S[1628])))) * Lib.Min(1d, (J.N(dt_431) * 8d)))));
} } }
{ Val c_446 = J.M(J.Get(self, N.carts, ref S[1630]), N.find, ref S[1631], J.F1((_62, q_447) => (Val)(J.Eq(J.Get(q_447, N.key, ref S[1632]), (Val)("bram")))));
if ((((((!J.T(J.Get(S_433, N.bram, ref S[1633])) && J.T(c_446)) && !J.T(J.Get(c_446, N.off, ref S[1634]))) && J.Eq(J.Get(c_446, N.rail, ref S[1635]), J.Get(J.Get(self, N.yard, ref S[1636]), N.A, ref S[1637]))) && (J.N(J.Get(c_446, N.s, ref S[1641])) > (J.Gn(J.Get(c_446, N.rail, ref S[1642]), N.len, ref S[1643]) - 3d))) && (Math.Abs(J.N(J.Get(c_446, N.v, ref S[1645]))) < 0.6d))) { _ = J.Set(S_433, N.bram, ref S[1646], 1d);
_ = J.Set(c_446, N.home, ref S[1649], J.O(L19, J.Get(c_446, N.rail, ref S[1647]), J.Get(c_446, N.s, ref S[1648])));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(G_432, N.save, ref S[1650]);
}
}
if ((J.N(J.M(self, N.steaming, ref S[1652])) >= 3d)) { _ = J.Set(self, N.steamAt, ref S[1654], J.Get(self, N.t, ref S[1653]));
}
Val near_437(Val q_448, double r_449, double dy_450) => (J.T(out Val t124, (J.T(out Val t125, q_448) ? (Val)((Lib.Hypot((J.Xn(p_435, ref S[1659]) - J.Xn(q_448, ref S[1660])), (J.Zn(p_435, ref S[1661]) - J.Zn(q_448, ref S[1662]))) < r_449)) : t125)) ? (Val)((Math.Abs((J.Yn(p_435, ref S[1665]) - J.Yn(q_448, ref S[1666]))) < dy_450)) : t124);
if (J.T(J.M(J.Get(self, N.carts, ref S[1667]), N.some, ref S[1668], J.F1((_64, c_451) => near_437(J.Get(c_451, N.pos, ref S[1669]), 7d, 6d))))) { _ = J.M(G_432, N.hintOnce, ref S[1670], "trun-cart", "A cart on the old line. Stand in it and gust the way you face to roll. Its kettle: Tide fills it, then Ember boils it, and it runs under steam.", 13d);
}
if ((!J.T(J.At(J.Get(S_433, N.lamps, ref S[1671]), 0d)) && J.T(near_437(J.Get(J.At(J.Get(self, N.carts, ref S[1672]), 0d), N.pos, ref S[1673]), 9d, 6d)))) { _ = J.M(G_432, N.hintOnce, ref S[1674], "trun-incline", "The incline climbs the mesa: far too steep to push. Fill the kettle, light it, and ride.", 9d);
}
if ((!J.T(J.At(J.Get(S_433, N.lamps, ref S[1675]), 1d)) && J.T(near_437(J.Get(self, N.nEdge, ref S[1676]), 10d, 6d)))) { _ = J.M(G_432, N.hintOnce, ref S[1677], "trun-trestle", "The first span of the trestle has lost its pier. A stone stump is left under it: raise Terra on it to prop the span.", 10d);
}
if ((!J.T(J.At(J.Get(S_433, N.lamps, ref S[1678]), 2d)) && J.T(near_437(J.Get(J.At(J.Get(self, N.levers, ref S[1679]), 0d), N.pos, ref S[1680]), 9d, 6d)))) { _ = J.M(G_432, N.hintOnce, ref S[1681], "trun-yard", "Points! A gust at a lever throws them; the arrow shows the way. Two sets between here and the viaduct.", 10d);
}
return default(Val);
}
public static Val mulberry_42(double seed_452) { return Lib.Quick_dice(seed_452);
}
}
}

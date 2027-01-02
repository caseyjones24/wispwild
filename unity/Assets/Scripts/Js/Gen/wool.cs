// Written by unity/tools/translate from src/wool.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_wool {
static readonly Site[] S = new Site[2061];
static readonly Lit L0 = new Lit(N.REACH, N.FLEE_R);
static readonly Lit L1 = new Lit(N.color, N.emissive);
static readonly Lit L2 = new Lit(N.color, N.emissive, N.transparent, N.opacity);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L4 = new Lit(N.a, N.b, N.w);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L6 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L7 = new Lit(N.i, N.pos, N.lamp);
static readonly Lit L8 = new Lit(N.p, N.path, N.w, N.key, N.until);
static readonly Lit L9 = new Lit(N.pen);
static readonly Lit L10 = new Lit(N.x0, N.x1, N.z, N.gN, N.gS);
static readonly Lit L11 = new Lit(N.p, N.g, N.col);
static readonly Lit L12 = new Lit(N.b, N.top, N.to, N.lift, N.hint);
static readonly Lit L13 = new Lit(N.color);
static readonly Lit L14 = new Lit(N.color, N.emissive, N.flatShading);
static readonly Lit L15 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.bounce, N.vx, N.vz, N.lumb);
static readonly Lit L16 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L17 = new Lit(N.pos, N.path, N.trough, N.until, N.only);
static readonly Lit L18 = new Lit(N.pos, N.path, N.until);
static readonly Lit L19 = new Lit(N.mesh, N.lure, N.until);
static readonly Lit L20 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L21 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L22 = new Lit(N.x, N.y, N.z);
static readonly Lit L23 = new Lit(N.color, N.life, N.size);
public static double WANDER_20;
public static double LURE_V_21;
public static double FLEE_V_22;
public static double SHY_V_23;
public static double SHY_R_24;
public static double FLEE_R_25;
public static double WOLF_R_26;
public static double PUDDLE_T_27;
public static double TROUGH_T_28;
public static double REACH_29;
public static double DRAG_30;
public static double PUSH_31;
public static double RISE_32;
public static double LIFT_H_33;
public static double SINK_34;
public static double BOUNCE_35;
public static double HOT_R_36;
public static double DEN_T_37;
public static Val LUMB_38;
public static Val v3_39;
public static Val v4_40;
public static readonly Cls Wool_41 = new Cls("Wool");
static Arr kept343;
static Arr kept344;
static Arr kept345;
static Arr kept346;
static Arr kept347;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; WANDER_20 = default(double); LURE_V_21 = default(double); FLEE_V_22 = default(double); SHY_V_23 = default(double); SHY_R_24 = default(double); FLEE_R_25 = default(double); WOLF_R_26 = default(double); PUDDLE_T_27 = default(double); TROUGH_T_28 = default(double); REACH_29 = default(double); DRAG_30 = default(double); PUSH_31 = default(double); RISE_32 = default(double); LIFT_H_33 = default(double); SINK_34 = default(double); BOUNCE_35 = default(double); HOT_R_36 = default(double); DEN_T_37 = default(double); LUMB_38 = default(Val); v3_39 = default(Val); v4_40 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_quests.Init();
M_levels.Init();
Main();
}
static Val Main() { Val self = default(Val);
WANDER_20 = 1.1d;
LURE_V_21 = 3.6d;
FLEE_V_22 = 7d;
SHY_V_23 = 2.8d;
SHY_R_24 = 3.6d;
FLEE_R_25 = 7d;
WOLF_R_26 = 6d;
PUDDLE_T_27 = 10d;
TROUGH_T_28 = 30d;
REACH_29 = 20d;
DRAG_30 = 2.5d;
PUSH_31 = 9d;
RISE_32 = 3.2d;
LIFT_H_33 = 16d;
SINK_34 = 1.1d;
BOUNCE_35 = 24d;
HOT_R_36 = 3.3d;
DEN_T_37 = 15d;
LUMB_38 = J.O(L0, REACH_29, FLEE_R_25);
v3_39 = (Val)new Three.Vector3();
v4_40 = (Val)new Three.Vector3();
Wool_41.Setup(default(Val));
Wool_41.ctor = (Fn)J.F1(Wool_41_ctor).o;
Wool_41.Method(N.addLumb, J.F3(Wool_41_addLumb));
Wool_41.Method(N.here, J.F0(Wool_41_here));
Wool_41.Method(N.floorAt, J.F3(Wool_41_floorAt));
Wool_41.Method(N.wall, J.F3(Wool_41_wall));
Wool_41.Method(N.foldOf, J.F1(Wool_41_foldOf));
Wool_41.Method(N.floating, J.F0(Wool_41_floating));
Wool_41.Method(N.scare, J.F3(Wool_41_scare));
Wool_41.Method(N.fireAt, J.F2(Wool_41_fireAt));
Wool_41.Method(N.waterAt, J.F2(Wool_41_waterAt));
Wool_41.Method(N.puddle, J.F1(Wool_41_puddle));
Wool_41.Method(N.gust, J.F2(Wool_41_gust));
Wool_41.Method(N.targets, J.F3(Wool_41_targets));
Wool_41.Method(N.waiting, J.F0(Wool_41_waiting));
Wool_41.Method(N.solidHit, J.F1(Wool_41_solidHit));
Wool_41.Method(N.pound, J.F0(Wool_41_pound));
Wool_41.Method(N.interact, J.F0(Wool_41_interact));
Wool_41.Method(N.lights, J.F0(Wool_41_lights));
Wool_41.Method(N.burnGorse, J.F0(Wool_41_burnGorse));
Wool_41.Method(N.burnDen, J.F0(Wool_41_burnDen));
Wool_41.Method(N.lightLamp, J.F1(Wool_41_lightLamp));
Wool_41.Method(N.restore, J.F0(Wool_41_restore));
Wool_41.Method(N.stepLumb, J.F2(Wool_41_stepLumb));
Wool_41.Method(N.round, J.F2(Wool_41_round));
Wool_41.Method(N.foldAt, J.F1(Wool_41_foldAt));
Wool_41.Method(N.lost, J.F1(Wool_41_lost));
Wool_41.Method(N.update, J.F1(Wool_41_update));
return default(Val);
}
public static Val Wool_41_ctor(Val self, Val G_43) { Val s_44 = default(Val);
Val isl_47 = default(Val);
Val Sc_48 = default(Val);
Val W_49 = default(Val);
Val lv_50 = default(Val);
Val rB_56 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_43);
s_44 = J.Get(G_43, N.scene, ref S[1]);
Val st_45 = J.Get(G_43, N.state, ref S[2]);
_ = J.Set(st_45, N.wool, ref S[4], (J.T(out Val t1, J.Get(st_45, N.wool, ref S[3])) ? t1 : (Val)J.O0()));
Val S_46 = J.Get(st_45, N.wool, ref S[5]);
_ = J.Set(S_46, N.lamps, ref S[7], (J.T(out Val t2, J.Get(S_46, N.lamps, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(self, N.t, ref S[8], 0d);
_ = J.Set(self, N.lamps, ref S[9], J.A());
_ = J.Set(self, N.lumbs, ref S[10], J.A());
_ = J.Set(self, N.lures, ref S[11], J.A());
_ = J.Set(self, N.puddles, ref S[12], J.A());
_ = J.Set(self, N.folds, ref S[13], J.A());
_ = J.Set(self, N.troughs, ref S[14], J.A());
_ = J.Set(self, N.causeway, ref S[15], J.A());
_ = J.Set(self, N.decks, ref S[16], J.A());
isl_47 = J.Set(self, N.isl, ref S[19], J.M(M_world.ISLANDS_128, N.find, ref S[17], J.F1((_2, i_63) => (Val)(J.Eq(J.Get(i_63, N.id, ref S[18]), (Val)("wool"))))));
Sc_48 = J.Get(isl_47, N.S, ref S[20]);
W_49 = J.M(M_world.ISLANDS_128, N.find, ref S[21], J.F1((_3, i_64) => (Val)(J.Eq(J.Get(i_64, N.id, ref S[22]), (Val)("woolW")))));
lv_50 = J.Set(self, N.lv, ref S[27], J.F1((_4, o_65) => { _ = J.Set(J.Get(o_65, N.userData, ref S[24]), N.level, ref S[25], "wool");
_ = J.M(s_44, N.add, ref S[26], o_65);
return o_65;
}));
Val L_51(double c_66, Val p5_1) { Val o_67 = J.Def(p5_1) ? p5_1 : (Val)J.O0();
return M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, c_66).Put(N.flatShading, true).Spread(o_67))); }
_ = J.Set(self, N.stoneM, ref S[28], L_51(11577496d, default(Val)));
_ = J.Set(self, N.darkM, ref S[29], L_51(5919304d, default(Val)));
_ = J.Set(self, N.woodM, ref S[30], L_51(8018490d, default(Val)));
_ = J.Set(self, N.gorseM, ref S[31], L_51(4876842d, default(Val)));
_ = J.Set(self, N.flowerM, ref S[32], (Val)new Three.MeshLambertMaterial(J.O(L1, 15781952d, 4864512d)));
_ = J.Set(self, N.waterM, ref S[33], (Val)new Three.MeshLambertMaterial(J.O(L2, 5941472d, 1194586d, true, 0.85d)));
Val D_52(double lx_68, double lz_69) => M_world.P_148((Val)("wool"), lx_68, lz_69, 0d);
Val M_53 = J.Get(M_world.WO_93, N.mesa, ref S[34]);
Val Cg_54 = J.Get(M_world.WO_93, N.crag, ref S[35]);
_ = J.Set(self, N.mesaC, ref S[38], D_52(J.Xn(M_53, ref S[36]), J.Zn(M_53, ref S[37])));
_ = J.Set(J.Get(self, N.mesaC, ref S[42]), N.y, ref S[43], J.Add(J.Get(isl_47, N.cy, ref S[40]), J.Get(M_53, N.h, ref S[41])));
_ = J.Set(self, N.cragC, ref S[46], D_52(J.Xn(Cg_54, ref S[44]), J.Zn(Cg_54, ref S[45])));
_ = J.Set(J.Get(self, N.cragC, ref S[50]), N.y, ref S[51], J.Add(J.Get(isl_47, N.cy, ref S[48]), J.Get(Cg_54, N.h, ref S[49])));
Val ring_55(Val c_70, double R_71, Val top_72, Val p7_3) { Val skip_73 = J.Def(p7_3) ? p7_3 : J.F0((_8) => (Val)(false));
double n_74 = Math.Ceiling(((R_71 * 6.283d) / 1.4d));
{ double k_75 = 0d;
for (; (k_75 < n_74); k_75++) { { double a_76 = ((k_75 / n_74) * 6.283d);
double x_77 = (J.Xn(c_70, ref S[52]) + (Lib.Cos(a_76) * R_71));
double z_78 = (J.Zn(c_70, ref S[53]) + (Lib.Sin(a_76) * R_71));
if (J.T(J.C(skip_73, x_77, z_78, a_76))) { continue;
}
_ = J.M(M_world.colliders_155, N.push, ref S[54], J.O(L3, x_77, z_78, 0.9d, top_72));
} } }
return default(Val);
}
rB_56 = D_52(J.Xn(J.Get(M_world.WO_93, N.rampB, ref S[55]), ref S[56]), J.Zn(J.Get(M_world.WO_93, N.rampB, ref S[57]), ref S[58]));
Val rA_57 = D_52(J.Xn(J.Get(M_world.WO_93, N.rampA, ref S[59]), ref S[60]), J.Zn(J.Get(M_world.WO_93, N.rampA, ref S[61]), ref S[62]));
_ = J.Set(self, N.rampA, ref S[63], rA_57);
_ = J.Set(self, N.rampB, ref S[64], rB_56);
_ = ring_55(J.Get(self, N.mesaC, ref S[65]), (J.N(J.Add(J.Get(M_53, N.tr, ref S[66]), (Val)(0.4d))) * J.N(Sc_48)), J.Add(J.Add(J.Get(isl_47, N.cy, ref S[67]), J.Get(M_53, N.th, ref S[68])), (Val)(0.2d)), J.F2((_9, x_79, z_80) => (Val)((Lib.Hypot((J.N(x_79) - J.Xn(rB_56, ref S[71])), (J.N(z_80) - J.Zn(rB_56, ref S[72]))) < 4.6d))));
Val stair_58(Val lo_81, Val hi_82) { _ = J.M(M_world.ramps_156, N.push, ref S[73], J.O(L4, lo_81, hi_82, 1.5d));
Val d_83 = J.M(J.M(hi_82, N.clone, ref S[74]), N.sub, ref S[75], lo_81);
double n_84 = Math.Ceiling((J.N(J.M(d_83, N.length, ref S[76])) / 1.1d));
{ double k_85 = 0d;
for (; (k_85 < n_84); k_85++) { { Val p_86 = J.M(J.M(lo_81, N.clone, ref S[77]), N.addScaledVector, ref S[78], d_83, ((k_85 + 0.5d) / n_84));
Val m_87 = J.C(lv_50, (Val)new Three.Mesh((Val)new Three.BoxGeometry(3d, 0.5d, 1.1d), J.Get(self, N.stoneM, ref S[79])));
_ = J.M(J.M(J.Get(m_87, N.position, ref S[80]), N.copy, ref S[81], p_86), N.setY, ref S[82], (J.Yn(p_86, ref S[83]) - 0.25d));
_ = J.Set(J.Get(m_87, N.rotation, ref S[87]), N.y, ref S[88], Lib.Atan2(J.Xn(d_83, ref S[85]), J.Zn(d_83, ref S[86])));
_ = J.Set(m_87, N.receiveShadow, ref S[89], true);
} } }
return default(Val);
}
{ double a_88 = (-1.75d);
Val top_89 = J.M(J.M(J.Get(self, N.mesaC, ref S[90]), N.clone, ref S[91]), N.add, ref S[92], J.M(v3_39, N.set, ref S[93], ((Lib.Cos(a_88) * (J.Gn(M_53, N.r, ref S[94]) - 0.4d)) * J.N(Sc_48)), 0d, ((Lib.Sin(a_88) * (J.Gn(M_53, N.r, ref S[95]) - 0.4d)) * J.N(Sc_48))));
_ = J.Set(self, N.stairTop, ref S[97], J.M(top_89, N.clone, ref S[96]));
Val out_90 = (Val)new Three.Vector3(Lib.Cos(a_88), 0d, Lib.Sin(a_88));
Val tan_91 = (Val)new Three.Vector3((-J.Zn(out_90, ref S[98])), 0d, J.X(out_90, ref S[99]));
Val lo_92 = J.M(J.M(J.M(J.Get(self, N.mesaC, ref S[100]), N.clone, ref S[101]), N.addScaledVector, ref S[102], out_90, (J.N(J.Add(J.Get(M_53, N.tr, ref S[103]), (Val)(2.4d))) * J.N(Sc_48))), N.addScaledVector, ref S[104], tan_91, 22d);
_ = J.Set(lo_92, N.y, ref S[108], M_world.groundAt_145(J.Xn(lo_92, ref S[105]), J.Zn(lo_92, ref S[106]), (J.Gn(isl_47, N.cy, ref S[107]) + 8d)));
Val mid_93 = J.M(J.M(J.M(J.Get(self, N.mesaC, ref S[109]), N.clone, ref S[110]), N.addScaledVector, ref S[111], out_90, ((J.N(J.Get(M_53, N.tr, ref S[112])) - 1.5d) * J.N(Sc_48))), N.addScaledVector, ref S[113], tan_91, 4d);
_ = J.Set(mid_93, N.y, ref S[116], J.Add(J.Get(isl_47, N.cy, ref S[114]), J.Get(M_53, N.th, ref S[115])));
_ = stair_58(lo_92, mid_93);
Val hi_94 = J.M(top_89, N.clone, ref S[117]);
_ = J.Set(hi_94, N.y, ref S[120], J.Add(J.Get(isl_47, N.cy, ref S[118]), J.Get(M_53, N.h, ref S[119])));
_ = stair_58(J.M(J.M(mid_93, N.clone, ref S[121]), N.addScaledVector, ref S[122], out_90, 0.6d), hi_94);
}
_ = ring_55(J.Get(self, N.mesaC, ref S[123]), ((J.Gn(M_53, N.r, ref S[124]) + 0.35d) * J.N(Sc_48)), J.Add(J.Add(J.Get(isl_47, N.cy, ref S[125]), J.Get(M_53, N.h, ref S[126])), (Val)(0.1d)), J.F2((_11, x_95, z_96) => (Val)((Lib.Hypot((J.N(x_95) - J.Xn(J.Get(self, N.stairTop, ref S[131]), ref S[132])), (J.N(z_96) - J.Zn(J.Get(self, N.stairTop, ref S[133]), ref S[134]))) < 2.6d))));
{ Val top_100 = default(Val);
Val c_97 = J.Get(self, N.cragC, ref S[135]);
double R_98 = ((J.Gn(Cg_54, N.r, ref S[136]) + 0.35d) * J.N(Sc_48));
double a_99 = (Math.PI + 0.25d);
top_100 = J.M(J.M(c_97, N.clone, ref S[137]), N.add, ref S[138], J.M(v3_39, N.set, ref S[139], (Lib.Cos(a_99) * (R_98 - 1.4d)), 0d, (Lib.Sin(a_99) * (R_98 - 1.4d))));
_ = J.Set(top_100, N.y, ref S[141], J.Y(c_97, ref S[140]));
_ = ring_55(c_97, R_98, (Val)((J.Yn(c_97, ref S[142]) + 0.1d)), J.F2((_12, x_102, z_103) => (Val)((Lib.Hypot((J.N(x_102) - J.Xn(top_100, ref S[145])), (J.N(z_103) - J.Zn(top_100, ref S[146]))) < 2.4d))));
Val lo_101 = J.M(J.M(top_100, N.clone, ref S[147]), N.add, ref S[148], J.M(v3_39, N.set, ref S[149], (-3d), 0d, 19d));
_ = J.Set(lo_101, N.y, ref S[153], M_world.groundAt_145(J.Xn(lo_101, ref S[150]), J.Zn(lo_101, ref S[151]), (J.Gn(isl_47, N.cy, ref S[152]) + 6d)));
_ = stair_58(J.M(lo_101, N.clone, ref S[154]), J.M(J.M(top_100, N.clone, ref S[155]), N.add, ref S[156], J.M(v3_39, N.set, ref S[157], (-0.8d), 0d, 0.8d)));
}
{ Val t_104 = J.Set(self, N.torAt, ref S[162], D_52(J.Xn(J.Get(M_world.WO_93, N.tor, ref S[158]), ref S[159]), J.Zn(J.Get(M_world.WO_93, N.tor, ref S[160]), ref S[161])));
Val h_105 = J.Get(J.Get(M_world.WO_93, N.tor, ref S[163]), N.h, ref S[164]);
double r_106 = (J.Gn(J.Get(M_world.WO_93, N.tor, ref S[165]), N.r, ref S[166]) * J.N(Sc_48));
Val m_107 = J.C(lv_50, (Val)new Three.Mesh((Val)new Three.CylinderGeometry((r_106 * 0.85d), (r_106 * 1.15d), J.Add(h_105, (Val)(2d)), 7d), J.Get(self, N.stoneM, ref S[167])));
_ = J.M(J.M(J.Get(m_107, N.position, ref S[168]), N.copy, ref S[169], t_104), N.setY, ref S[170], ((J.Yn(t_104, ref S[171]) + (J.N(h_105) / 2d)) - 1d));
_ = J.Set(m_107, N.castShadow, ref S[172], true);
_ = J.M(M_world.colliders_155, N.push, ref S[173], J.O(L3, J.X(t_104, ref S[174]), J.Z(t_104, ref S[175]), r_106, J.Add(J.Y(t_104, ref S[176]), h_105)));
_ = J.M(J.Get(G_43, N.platforms, ref S[177]), N.push, ref S[178], J.O(L5, J.X(t_104, ref S[179]), J.Z(t_104, ref S[180]), (r_106 * 0.9d), J.Add(J.Y(t_104, ref S[181]), h_105), (J.N(J.Add(J.Y(t_104, ref S[182]), h_105)) - 0.5d), true));
Val Q_108 = J.Get(G_43, N.quests, ref S[183]);
_ = J.SetK(J.Get(Q_108, N.blossoms, ref S[188]), "wool-tor", J.New((Val)M_quests.Blossom_17, "wool-tor", "wool", J.M(J.M(t_104, N.clone, ref S[185]), N.setY, ref S[186], J.Add(J.Add(J.Y(t_104, ref S[187]), h_105), (Val)(1.1d))), s_44));
_ = J.M(J.GetK(J.Get(Q_108, N.blossoms, ref S[189]), "wool-tor"), N.show, ref S[190], true);
_ = J.Set(Q_108, N.all, ref S[192], Lib.Object_values(J.Get(Q_108, N.blossoms, ref S[191])));
}
{ Val a_109 = (Val)new Three.Vector3((J.Gn(isl_47, N.cx, ref S[193]) - ((J.N(J.Get(isl_47, N.R, ref S[194])) - 3d) * J.N(Sc_48))), 0d, J.Get(W_49, N.cz, ref S[195]));
Val b_110 = (Val)new Three.Vector3((J.N(J.Add(J.Get(W_49, N.cx, ref S[196]), J.Get(W_49, N.R, ref S[197]))) - 3d), 0d, J.Get(W_49, N.cz, ref S[198]));
_ = J.Set(a_109, N.y, ref S[202], (M_world.groundAt_145(J.Xn(a_109, ref S[199]), J.Zn(a_109, ref S[200]), (J.Gn(isl_47, N.cy, ref S[201]) + 8d)) + 0.05d));
_ = J.Set(b_110, N.y, ref S[206], (M_world.groundAt_145(J.Xn(b_110, ref S[203]), J.Zn(b_110, ref S[204]), (J.Gn(W_49, N.cy, ref S[205]) + 4d)) + 0.05d));
_ = J.Set(self, N.cwA, ref S[207], a_109);
_ = J.Set(self, N.cwB, ref S[208], b_110);
double len_111 = Lib.Hypot((J.Xn(b_110, ref S[209]) - J.Xn(a_109, ref S[210])), (J.Zn(b_110, ref S[211]) - J.Zn(a_109, ref S[212])));
double n_112 = Math.Ceiling((len_111 / 4d));
{ double k_113 = 0d;
for (; (k_113 < n_112); k_113++) { { Val p0_114 = J.M(J.M(a_109, N.clone, ref S[213]), N.lerp, ref S[214], b_110, (k_113 / n_112));
Val p1_115 = J.M(J.M(a_109, N.clone, ref S[215]), N.lerp, ref S[216], b_110, ((k_113 + 1d) / n_112));
Val mid_116 = J.M(J.M(p0_114, N.clone, ref S[217]), N.lerp, ref S[218], p1_115, 0.5d);
Val m_117 = J.C(lv_50, (Val)new Three.Mesh((Val)new Three.BoxGeometry(((len_111 / n_112) + 0.1d), 1.2d, 2.8d), J.Get(self, N.stoneM, ref S[219])));
_ = J.M(J.M(J.Get(m_117, N.position, ref S[220]), N.copy, ref S[221], mid_116), N.setY, ref S[222], (J.Yn(mid_116, ref S[223]) - 0.6d));
_ = J.Set(J.Get(m_117, N.rotation, ref S[231]), N.z, ref S[232], (Lib.Atan2((J.Yn(p0_114, ref S[225]) - J.Yn(p1_115, ref S[226])), (len_111 / n_112)) * ((J.Xn(b_110, ref S[229]) < J.Xn(a_109, ref S[230])) ? 1d : (-1d))));
_ = J.Set(m_117, N.receiveShadow, ref S[233], true);
} } }
{ double k_118 = 0d;
for (; (k_118 <= len_111); _ = (k_118 += 2.2d)) { { Val q_119 = J.M(J.M(a_109, N.clone, ref S[234]), N.lerp, ref S[235], b_110, (k_118 / len_111));
_ = J.M(J.Get(G_43, N.platforms, ref S[236]), N.push, ref S[237], J.O(L5, J.X(q_119, ref S[238]), J.Z(q_119, ref S[239]), 1.55d, J.Y(q_119, ref S[240]), (J.Yn(q_119, ref S[241]) - 0.4d), true));
} } }
{ double k_120 = 4d;
for (; (k_120 < (len_111 - 2d)); _ = (k_120 += 9d)) { { { Arr t9 = (kept343 ??= J.It(J.A((-1d), 1d))); for (int it9 = 0; it9 < t9.n; it9++) { Val sd_121 = t9.a[it9];
{ Val q_122 = J.M(J.M(a_109, N.clone, ref S[242]), N.lerp, ref S[243], b_110, (k_120 / len_111));
Val st_123 = J.C(lv_50, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.3d, 0.4d, 2.2d, 6d), J.Get(self, N.stoneM, ref S[244])));
_ = J.M(J.Get(st_123, N.position, ref S[245]), N.set, ref S[246], J.X(q_122, ref S[247]), (J.Yn(q_122, ref S[248]) + 0.8d), (J.Zn(q_122, ref S[249]) + (J.N(sd_121) * 1.55d)));
} } }
} } }
_ = J.M(J.Get(self, N.causeway, ref S[250]), N.push, ref S[251], J.O(L4, a_109, b_110, 1.4d));
}
Val fold_59 = J.Set(self, N.fold, ref S[285], J.F6((_13, i_124, c_125, r_126, need_127, gap_128, p13_5) => { Val o_129 = J.Def(p13_5) ? p13_5 : (Val)J.O0();
Val f_130 = (Val)J.O0().Put(N.i, i_124).Put(N.c, J.M(c_125, N.clone, ref S[252])).Put(N.r, r_126).Put(N.need, need_127).Put(N.gap, gap_128).Put(N.n, 0d).Spread(o_129);
double n_131 = Math.Ceiling(((J.N(r_126) * 6.283d) / 1.3d));
{ double k_132 = 0d;
for (; (k_132 < n_131); k_132++) { { double a_133 = ((k_132 / n_131) * 6.283d);
if ((!J.Eq(gap_128, Val.Null) && (Math.Abs(Lib.Atan2(Lib.Sin((a_133 - J.N(gap_128))), Lib.Cos((a_133 - J.N(gap_128))))) < 0.5d))) { continue;
}
double x_134 = (J.Xn(c_125, ref S[253]) + (Lib.Cos(a_133) * J.N(r_126)));
double z_135 = (J.Zn(c_125, ref S[254]) + (Lib.Sin(a_133) * J.N(r_126)));
double y_136 = Lib.Max(M_world.groundAt_145(x_134, z_135, (J.Yn(c_125, ref S[255]) + 3d)), J.N(J.M(self, N.floorAt, ref S[256], x_134, z_135, (J.Yn(c_125, ref S[257]) + 0.5d))));
Val h_137 = J.C(lv_50, (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.3d, 1d, 0.18d), J.Get(self, N.woodM, ref S[258])));
_ = J.M(J.Get(h_137, N.position, ref S[259]), N.set, ref S[260], x_134, (y_136 + 0.6d), z_135);
_ = J.Set(J.Get(h_137, N.rotation, ref S[262]), N.y, ref S[263], ((-a_133) + (Math.PI / 2d)));
Val hc_138 = J.O(L6, x_134, z_135, 0.6d, (y_136 + 1.3d), (y_136 - 1d));
_ = J.M(M_world.colliders_155, N.push, ref S[264], hc_138);
if (J.NN(out Val t11, J.Get(self, N.cols, ref S[265]))) { _ = J.M(t11, N.push, ref S[266], hc_138); }
} } }
if ((J.N(i_124) >= 0d)) { Val bp_139 = J.M(J.M(c_125, N.clone, ref S[267]), N.add, ref S[268], J.M(v3_39, N.set, ref S[269], (Lib.Cos(J.N(J.Add(gap_128, (Val)(Math.PI)))) * (J.N(r_126) - 1.4d)), 0d, (Lib.Sin(J.N(J.Add(gap_128, (Val)(Math.PI)))) * (J.N(r_126) - 1.4d))));
_ = J.Set(bp_139, N.y, ref S[273], M_world.groundAt_145(J.Xn(bp_139, ref S[270]), J.Zn(bp_139, ref S[271]), (J.Yn(c_125, ref S[272]) + 3d)));
Val b_140 = J.New((Val)M_entities.Brazier_59, ("wool" + J.S(i_124)), bp_139, s_44);
_ = J.Set(J.Get(J.Get(b_140, N.obj, ref S[276]), N.userData, ref S[277]), N.level, ref S[278], "wool");
_ = J.SetK(J.Get(self, N.lamps, ref S[280]), i_124, J.O(L7, i_124, bp_139, b_140));
_ = J.Set(f_130, N.lamp, ref S[282], J.GetK(J.Get(self, N.lamps, ref S[281]), i_124));
}
_ = J.M(J.Get(self, N.folds, ref S[283]), N.push, ref S[284], f_130);
return f_130;
}));
Val trough_60 = J.Set(self, N.trough, ref S[308], J.F3((_14, p_141, path_142, key_143) => { Val g_144 = J.C(lv_50, (Val)new Three.Group());
_ = J.M(J.Get(g_144, N.position, ref S[286]), N.copy, ref S[287], p_141);
Val box_145 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.4d, 0.7d, 1.1d), J.Get(self, N.woodM, ref S[288]));
_ = J.Set(J.Get(box_145, N.position, ref S[290]), N.y, ref S[291], 0.35d);
_ = J.M(g_144, N.add, ref S[292], box_145);
Val w_146 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.1d, 0.1d, 0.8d), J.Get(self, N.waterM, ref S[293]));
_ = J.Set(J.Get(w_146, N.position, ref S[295]), N.y, ref S[296], 0.62d);
_ = J.Set(w_146, N.visible, ref S[297], false);
_ = J.M(g_144, N.add, ref S[298], w_146);
Val tc_147 = J.O(L6, J.X(p_141, ref S[299]), J.Z(p_141, ref S[300]), 1d, (J.Yn(p_141, ref S[301]) + 0.7d), (J.Yn(p_141, ref S[302]) - 1d));
_ = J.M(M_world.colliders_155, N.push, ref S[303], tc_147);
if (J.NN(out Val t16, J.Get(self, N.cols, ref S[304]))) { _ = J.M(t16, N.push, ref S[305], tc_147); }
Val t_148 = J.O(L8, p_141, path_142, w_146, key_143, (-1d));
_ = J.M(J.Get(self, N.troughs, ref S[306]), N.push, ref S[307], t_148);
return t_148;
}));
{ Val c_149 = J.M(J.Get(self, N.mesaC, ref S[309]), N.clone, ref S[310]);
_ = J.Set(self, N.foldE, ref S[311], J.C(fold_59, 0d, c_149, 5.2d, 4d, ((Math.PI / 2d) + 0.25d)));
_ = J.Set(self, N.stepFoot, ref S[318], J.M(J.M(J.Get(self, N.mesaC, ref S[312]), N.clone, ref S[313]), N.add, ref S[314], J.M(v3_39, N.set, ref S[315], ((Lib.Cos(((Math.PI / 2d) + 0.25d)) * (J.Gn(M_53, N.r, ref S[316]) + 1.2d)) * J.N(Sc_48)), 0d, ((Lib.Sin(((Math.PI / 2d) + 0.25d)) * (J.Gn(M_53, N.r, ref S[317]) + 1.2d)) * J.N(Sc_48)))));
_ = J.Set(J.Get(self, N.stepFoot, ref S[322]), N.y, ref S[323], J.Add(J.Get(isl_47, N.cy, ref S[320]), J.Get(M_53, N.th, ref S[321])));
Val tp_150 = J.M(J.M(c_149, N.clone, ref S[324]), N.add, ref S[325], J.M(v3_39, N.set, ref S[326], 1.5d, 0d, (-1.2d)));
_ = J.Set(tp_150, N.y, ref S[328], J.Y(c_149, ref S[327]));
_ = J.Set(self, N.troughE, ref S[331], J.C(trough_60, tp_150, J.A(rA_57, rB_56, J.Get(self, N.stepFoot, ref S[329]), J.M(c_149, N.clone, ref S[330])), "E"));
}
{ Val c_151 = J.M(J.Get(self, N.cragC, ref S[332]), N.clone, ref S[333]);
_ = J.Set(self, N.foldN, ref S[334], J.C(fold_59, 1d, c_151, 6.2d, 3d, Val.Null));
}
{ Val c_152 = (Val)new Three.Vector3((J.Gn(W_49, N.cx, ref S[335]) - 1d), 0d, J.Get(W_49, N.cz, ref S[336]));
_ = J.Set(c_152, N.y, ref S[340], M_world.groundAt_145(J.Xn(c_152, ref S[337]), J.Zn(c_152, ref S[338]), (J.Gn(W_49, N.cy, ref S[339]) + 4d)));
_ = J.Set(self, N.foldW, ref S[341], J.C(fold_59, 2d, c_152, 5d, 3d, 0d));
Val tp_153 = J.M(J.M(c_152, N.clone, ref S[342]), N.add, ref S[343], J.M(v3_39, N.set, ref S[344], (-1.6d), 0d, 0.6d));
_ = J.Set(tp_153, N.y, ref S[346], J.Y(c_152, ref S[345]));
_ = J.Set(self, N.troughW, ref S[352], J.C(trough_60, tp_153, J.A(J.M(J.Get(self, N.cwA, ref S[347]), N.clone, ref S[348]), J.M(J.Get(self, N.cwB, ref S[349]), N.clone, ref S[350]), J.M(c_152, N.clone, ref S[351])), "W"));
}
{ Val c_154 = D_52(14d, 34d);
_ = J.Set(self, N.pen, ref S[353], J.C(fold_59, (-1d), c_154, 4.4d, 3d, ((-Math.PI) / 2d), J.O(L9, true)));
Val tp_155 = J.M(J.M(c_154, N.clone, ref S[354]), N.add, ref S[355], J.M(v3_39, N.set, ref S[356], 0d, 0d, 1.2d));
_ = J.Set(tp_155, N.y, ref S[360], M_world.groundAt_145(J.Xn(tp_155, ref S[357]), J.Zn(tp_155, ref S[358]), (J.Yn(c_154, ref S[359]) + 3d)));
Val out_156 = J.M(J.M(c_154, N.clone, ref S[361]), N.add, ref S[362], J.M(v3_39, N.set, ref S[363], 0d, 0d, (-5.4d)));
_ = J.Set(out_156, N.y, ref S[367], M_world.groundAt_145(J.Xn(out_156, ref S[364]), J.Zn(out_156, ref S[365]), (J.Yn(c_154, ref S[366]) + 3d)));
_ = J.Set(self, N.troughP, ref S[369], J.C(trough_60, tp_155, J.A(out_156, J.M(c_154, N.clone, ref S[368])), "P"));
_ = J.Set(J.Get(self, N.troughP, ref S[371]), N.only, ref S[372], "stray");
Val w0_157 = D_52(4d, 26d);
Val w1_158 = D_52(22d, 26d);
Val dw_159 = J.M(J.M(w1_158, N.clone, ref S[373]), N.sub, ref S[374], w0_157);
double n_160 = Math.Ceiling((J.N(J.M(dw_159, N.length, ref S[375])) / 1.2d));
{ double k_163 = 0d;
for (; (k_163 < n_160); k_163++) { { Val p_164 = J.M(J.M(w0_157, N.clone, ref S[376]), N.addScaledVector, ref S[377], dw_159, (k_163 / n_160));
if ((k_163 > (n_160 - 4d))) { continue;
}
_ = J.Set(p_164, N.y, ref S[381], M_world.groundAt_145(J.Xn(p_164, ref S[378]), J.Zn(p_164, ref S[379]), (J.Gn(isl_47, N.cy, ref S[380]) + 8d)));
Val st_165 = J.C(lv_50, (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.3d, 1.2d, 0.9d), J.Get(self, N.stoneM, ref S[382])));
_ = J.M(J.M(J.Get(st_165, N.position, ref S[383]), N.copy, ref S[384], p_164), N.setY, ref S[385], (J.Yn(p_164, ref S[386]) + 0.5d));
_ = J.Set(J.Get(st_165, N.rotation, ref S[390]), N.y, ref S[391], ((Lib.Atan2(J.Xn(dw_159, ref S[388]), J.Zn(dw_159, ref S[389])) + (Math.PI / 2d)) + (((k_163 % 3d) - 1d) * 0.08d)));
_ = J.M(M_world.colliders_155, N.push, ref S[392], J.O(L3, J.X(p_164, ref S[393]), J.Z(p_164, ref S[394]), 0.7d, (J.Yn(p_164, ref S[395]) + 1.25d)));
} } }
_ = J.Set(self, N.wallGap, ref S[398], J.M(J.M(w0_157, N.clone, ref S[396]), N.addScaledVector, ref S[397], dw_159, ((n_160 - 2d) / n_160)));
_ = J.Set(J.Get(self, N.wallGap, ref S[405]), N.y, ref S[406], M_world.groundAt_145(J.Xn(J.Get(self, N.wallGap, ref S[400]), ref S[401]), J.Zn(J.Get(self, N.wallGap, ref S[402]), ref S[403]), (J.Gn(isl_47, N.cy, ref S[404]) + 8d)));
Val gN_161 = J.M(J.M(J.Get(self, N.wallGap, ref S[407]), N.clone, ref S[408]), N.add, ref S[409], J.M(v3_39, N.set, ref S[410], 0d, 0d, (-2d)));
Val gS_162 = J.M(J.M(J.Get(self, N.wallGap, ref S[411]), N.clone, ref S[412]), N.add, ref S[413], J.M(v3_39, N.set, ref S[414], 0d, 0d, 2d));
_ = J.Set(gN_161, N.y, ref S[418], M_world.groundAt_145(J.Xn(gN_161, ref S[415]), J.Zn(gN_161, ref S[416]), (J.Gn(isl_47, N.cy, ref S[417]) + 8d)));
_ = J.Set(gS_162, N.y, ref S[422], M_world.groundAt_145(J.Xn(gS_162, ref S[419]), J.Zn(gS_162, ref S[420]), (J.Gn(isl_47, N.cy, ref S[421]) + 8d)));
_ = J.Set(J.Get(self, N.troughP, ref S[426]), N.path, ref S[427], (Val)J.A0().Add(gN_161).Add(gS_162).AddAll(J.Get(J.Get(self, N.troughP, ref S[424]), N.path, ref S[425])));
_ = J.Set(self, N.dry, ref S[431], J.O(L10, J.X(w0_157, ref S[428]), (J.Xn(gN_161, ref S[429]) - 1.6d), J.Z(w0_157, ref S[430]), gN_161, gS_162));
}
{ _ = J.Set(self, N.gorse, ref S[432], J.A());
Val d_166 = J.M(J.M(J.M(rB_56, N.clone, ref S[433]), N.sub, ref S[434], rA_57), N.normalize, ref S[435]);
Val side_167 = (Val)new Three.Vector3((-J.Zn(d_166, ref S[436])), 0d, J.X(d_166, ref S[437]));
Val at_168 = J.M(J.M(rA_57, N.clone, ref S[438]), N.addScaledVector, ref S[439], d_166, 3.2d);
{ Arr t22 = (kept344 ??= J.It(J.A((-1.6d), 0d, 1.6d))); for (int it22 = 0; it22 < t22.n; it22++) { Val k_169 = t22.a[it22];
{ Val p_170 = J.M(J.M(at_168, N.clone, ref S[440]), N.addScaledVector, ref S[441], side_167, k_169);
_ = J.Set(p_170, N.y, ref S[445], M_world.groundAt_145(J.Xn(p_170, ref S[442]), J.Zn(p_170, ref S[443]), (J.Gn(isl_47, N.cy, ref S[444]) + 8d)));
Val g_171 = J.C(lv_50, (Val)new Three.Group());
_ = J.M(J.Get(g_171, N.position, ref S[446]), N.copy, ref S[447], p_170);
{ double j_173 = 0d;
for (; (j_173 < 4d); j_173++) { { Val b_174 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry((0.6d + (j_173 * 0.08d)), 0d), J.Get(self, N.gorseM, ref S[448]));
_ = J.M(J.Get(b_174, N.position, ref S[449]), N.set, ref S[450], (((j_173 % 2d) - 0.5d) * 0.7d), (0.5d + (j_173 * 0.2d)), (((double)(J.I(j_173) >> (J.I(1d) & 31)) - 0.5d) * 0.7d));
_ = J.M(g_171, N.add, ref S[451], b_174);
Val fl_175 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.1d, 5d, 4d), J.Get(self, N.flowerM, ref S[452]));
_ = J.M(J.M(J.Get(fl_175, N.position, ref S[453]), N.copy, ref S[454], J.Get(b_174, N.position, ref S[455])), N.add, ref S[456], J.M(v3_39, N.set, ref S[457], 0d, 0.55d, 0d));
_ = J.M(g_171, N.add, ref S[458], fl_175);
} } }
Val col_172 = J.O(L3, J.X(p_170, ref S[459]), J.Z(p_170, ref S[460]), 1d, (J.Yn(p_170, ref S[461]) + 1.6d));
_ = J.M(M_world.colliders_155, N.push, ref S[462], col_172);
_ = J.M(J.Get(self, N.gorse, ref S[463]), N.push, ref S[464], J.O(L11, p_170, g_171, col_172));
} } }
}
{ Val p_176 = D_52(J.Xn(J.Get(M_world.WO_93, N.bowl, ref S[465]), ref S[466]), J.Zn(J.Get(M_world.WO_93, N.bowl, ref S[467]), ref S[468]));
_ = J.Set(self, N.bowl, ref S[469], J.New((Val)M_entities.Brazier_59, "woolbowl", p_176, s_44));
_ = J.Set(J.Get(J.Get(J.Get(self, N.bowl, ref S[473]), N.obj, ref S[474]), N.userData, ref S[475]), N.level, ref S[476], "wool");
_ = J.Set(self, N.bowlAt, ref S[477], p_176);
_ = J.Set(self, N.hots, ref S[481], J.A(J.O(L12, J.Get(self, N.bowl, ref S[478]), (J.Yn(p_176, ref S[479]) + LIFT_H_33), J.Get(self, N.cragC, ref S[480]), 13d, J.A("wool-bowl", "Its hot air rises past the crag's rim. A lumb in it would float up (they are that fluffy)."))));
}
{ Val p_177 = (Val)new Three.Vector3((J.Gn(W_49, N.cx, ref S[482]) - 6d), 0d, (J.N(J.Get(W_49, N.cz, ref S[483])) - 5d));
_ = J.Set(p_177, N.y, ref S[487], M_world.groundAt_145(J.Xn(p_177, ref S[484]), J.Zn(p_177, ref S[485]), (J.Gn(W_49, N.cy, ref S[486]) + 4d)));
Val g_178 = J.C(lv_50, (Val)new Three.Group());
_ = J.M(J.Get(g_178, N.position, ref S[488]), N.copy, ref S[489], p_177);
_ = J.Set(self, N.denAt, ref S[490], p_177);
{ double j_180 = 0d;
for (; (j_180 < 7d); j_180++) { { double a_181 = ((j_180 / 7d) * 6.283d);
Val b_182 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.5d, 2.4d, 5d), J.Get(self, N.darkM, ref S[491]));
_ = J.M(J.Get(b_182, N.position, ref S[492]), N.set, ref S[493], (Lib.Cos(a_181) * 1.3d), 0.9d, (Lib.Sin(a_181) * 1.3d));
_ = J.M(J.Get(b_182, N.rotation, ref S[494]), N.set, ref S[495], (Lib.Sin(a_181) * 0.5d), 0d, ((-Lib.Cos(a_181)) * 0.5d));
_ = J.M(g_178, N.add, ref S[496], b_182);
} } }
Val hole_179 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(1.1d, 8d, 6d), (Val)new Three.MeshBasicMaterial(J.O(L13, 1314842d)));
_ = J.Set(J.Get(hole_179, N.scale, ref S[498]), N.y, ref S[499], 0.6d);
_ = J.Set(J.Get(hole_179, N.position, ref S[501]), N.y, ref S[502], 0.4d);
_ = J.M(g_178, N.add, ref S[503], hole_179);
_ = J.Set(self, N.den, ref S[504], g_178);
_ = J.Set(self, N.denCol, ref S[508], J.O(L3, J.X(p_177, ref S[505]), J.Z(p_177, ref S[506]), 1.6d, (J.Yn(p_177, ref S[507]) + 2d)));
_ = J.M(M_world.colliders_155, N.push, ref S[509], J.Get(self, N.denCol, ref S[510]));
_ = J.Set(self, N.wolves, ref S[511], J.A());
_ = J.Set(self, N.wolfT, ref S[512], 0d);
}
_ = J.Set(self, N.bodyGeo, ref S[513], (Val)new Three.IcosahedronGeometry(0.72d, 1d));
_ = J.Set(self, N.headGeo, ref S[514], (Val)new Three.BoxGeometry(0.42d, 0.42d, 0.5d));
_ = J.Set(self, N.legGeo, ref S[515], (Val)new Three.CylinderGeometry(0.07d, 0.07d, 0.5d, 4d));
_ = J.Set(self, N.earGeo, ref S[516], (Val)new Three.BoxGeometry(0.28d, 0.08d, 0.14d));
_ = J.Set(self, N.woolM, ref S[517], (Val)new Three.MeshLambertMaterial(J.O(L14, 16774880d, 9075280d, true)));
_ = J.Set(self, N.faceM, ref S[518], (Val)new Three.MeshLambertMaterial(J.O(L13, 3813944d)));
Val flock_61(string grp_183, double cx_184, double cz_185, double n_186, double spread_187) { Val c_188 = D_52(cx_184, cz_185);
{ double k_189 = 0d;
for (; (k_189 < n_186); k_189++) { { double a_190 = (k_189 * 2.4d);
double d_191 = (spread_187 * Math.Sqrt(((k_189 + 0.5d) / n_186)));
_ = J.M(self, N.addLumb, ref S[519], grp_183, J.M(J.M(c_188, N.clone, ref S[520]), N.add, ref S[521], J.M(v3_39, N.set, ref S[522], (Lib.Cos(a_190) * d_191), 0d, (Lib.Sin(a_190) * d_191))));
} } }
return default(Val);
}
_ = flock_61("east", 6d, 22d, 5d, 2.6d);
_ = flock_61("north", 6d, (-15d), 5d, 2.6d);
_ = flock_61("west", (-36d), 6d, 4d, 2.2d);
_ = flock_61("hound", (-14d), 26d, 4d, 2.2d);
_ = flock_61("tor", 25d, 29d, 2d, 1.4d);
{ Val c_192 = D_52(12d, 20d);
{ Arr t26 = (kept345 ??= J.It(J.A(J.A((-3d), (-1d)), J.A(1d, (-2.6d)), J.A(3.4d, 0.4d)))); for (int it26 = 0; it26 < t26.n; it26++) { Val x_193 = J.At(t26.a[it26], 0d);
Val z_194 = J.At(t26.a[it26], 1d);
{ _ = J.M(self, N.addLumb, ref S[523], "stray", J.M(J.M(c_192, N.clone, ref S[524]), N.add, ref S[525], J.M(v3_39, N.set, ref S[526], x_193, 0d, z_194)));
} } }
}
{ Val R_195 = mulberry_42(1213d);
Val hm_196 = L_51(9071258d, default(Val));
Val sm_197 = J.Get(self, N.stoneM, ref S[527]);
{ double k_198 = 0d;
for (; (k_198 < 40d); k_198++) { { double a_199 = (J.N(J.C(R_195)) * 6.283d);
double d_200 = ((8d + (J.N(J.C(R_195)) * 32d)) * J.N(Sc_48));
Val p_201 = (J.T(isl_47) ? (Val)new Three.Vector3((J.Gn(isl_47, N.cx, ref S[528]) + (Lib.Cos(a_199) * d_200)), 0d, J.Add(J.Get(isl_47, N.cz, ref S[529]), (Val)((Lib.Sin(a_199) * d_200)))) : Val.Null);
_ = J.Set(p_201, N.y, ref S[533], M_world.groundAt_145(J.Xn(p_201, ref S[530]), J.Zn(p_201, ref S[531]), (J.Gn(isl_47, N.cy, ref S[532]) + 20d)));
if ((J.Yn(p_201, ref S[534]) == (-double.PositiveInfinity))) { continue;
}
if ((((Lib.Hypot((J.Xn(p_201, ref S[542]) - J.Xn(J.Get(self, N.mesaC, ref S[543]), ref S[544])), (J.Zn(p_201, ref S[545]) - J.Zn(J.Get(self, N.mesaC, ref S[546]), ref S[547]))) < (J.N(J.Add(J.Get(M_53, N.tr, ref S[548]), (Val)(2d))) * J.N(Sc_48))) || (Lib.Hypot((J.Xn(p_201, ref S[556]) - J.Xn(J.Get(self, N.cragC, ref S[557]), ref S[558])), (J.Zn(p_201, ref S[559]) - J.Zn(J.Get(self, N.cragC, ref S[560]), ref S[561]))) < ((J.Gn(Cg_54, N.r, ref S[562]) + 3d) * J.N(Sc_48)))) || (Lib.Hypot((J.Xn(p_201, ref S[567]) - J.Gn(isl_47, N.cx, ref S[568])), (J.Zn(p_201, ref S[569]) - J.N(J.Add(J.Get(isl_47, N.cz, ref S[570]), (Val)((38d * J.N(Sc_48))))))) < 10d))) { continue;
}
Val m_202 = J.C(lv_50, (Val)new Three.Mesh((J.T((k_198 % 4d)) ? (Val)new Three.IcosahedronGeometry((0.5d + (J.N(J.C(R_195)) * 0.5d)), 0d) : (Val)new Three.DodecahedronGeometry((0.7d + (J.N(J.C(R_195)) * 0.6d)), 0d)), (J.T((k_198 % 4d)) ? hm_196 : sm_197)));
_ = J.M(J.M(J.Get(m_202, N.position, ref S[571]), N.copy, ref S[572], p_201), N.setY, ref S[573], (J.Yn(p_201, ref S[574]) + 0.2d));
_ = J.Set(J.Get(m_202, N.scale, ref S[576]), N.y, ref S[577], (J.T((k_198 % 4d)) ? 0.6d : 0.8d));
} } }
}
_ = J.Set(self, N.heart, ref S[582], J.New((Val)M_entities.Heart_92, D_52(J.Xn(J.Get(M_world.WO_93, N.heart, ref S[578]), ref S[579]), J.Zn(J.Get(M_world.WO_93, N.heart, ref S[580]), ref S[581])), s_44, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[583]), N.mat, ref S[584]), N.color, ref S[585]), N.setHex, ref S[586], 16773312d);
Val foes_62 = J.M(J.A(J.A((-28d), (-10d), 0d), J.A(20d, (-18d), 0d), J.A((-6d), (-14d), 1d), J.A(30d, (-24d), 1d), J.A((-30d), 30d, 0d), J.A(8d, 6d, 0d)), N.map, ref S[587], J.F1((_16, p16_0) => { Val x_203 = J.At(p16_0, 0d);
Val z_204 = J.At(p16_0, 1d);
Val k_205 = J.At(p16_0, 2d);
Val g_206 = (J.T(k_205) ? J.New((Val)M_entities.Gloomwing_85, M_world.P_148((Val)("wool"), J.N(x_203), J.N(z_204), 3d), s_44, "wool") : J.New((Val)M_entities.Gloomling_79, M_world.P_148((Val)("wool"), J.N(x_203), J.N(z_204), 0d), s_44, "wool"));
_ = J.Set(J.Get(J.Get(g_206, N.obj, ref S[590]), N.userData, ref S[591]), N.level, ref S[592], "wool");
return g_206;
}));
_ = J.MN(J.Get(G_43, N.gloomlings, ref S[593]), N.push, ref S[594], J.A0().AddAll(foes_62));
_ = J.Set(self, N.foes, ref S[595], foes_62);
_ = J.Set(self, N.cols, ref S[617], J.M(M_world.colliders_155, N.filter, ref S[596], J.F1((_17, c_207) => (Val)(((Lib.Hypot((J.Xn(c_207, ref S[602]) - J.Gn(isl_47, N.cx, ref S[603])), (J.Zn(c_207, ref S[604]) - J.N(J.Get(isl_47, N.cz, ref S[605])))) < ((J.N(J.Get(isl_47, N.R, ref S[606])) * J.N(Sc_48)) + 20d)) || (Lib.Hypot((J.Xn(c_207, ref S[612]) - J.Gn(W_49, N.cx, ref S[613])), (J.Zn(c_207, ref S[614]) - J.N(J.Get(W_49, N.cz, ref S[615])))) < J.N(J.Add(J.Get(W_49, N.R, ref S[616]), (Val)(6d)))))))));
return default(Val);
}
public static Val Wool_41_addLumb(Val self, Val grp_208, Val at_209, Val p18_2) { Val o_210 = J.Def(p18_2) ? p18_2 : (Val)J.O0();
Val G_211 = J.Get(self, N.G, ref S[618]);
Val g_212 = J.M(self, N.lv, ref S[619], (Val)new Three.Group());
Val p_213 = J.M(at_209, N.clone, ref S[620]);
{ Val fy_220 = J.M(self, N.floorAt, ref S[621], J.X(p_213, ref S[622]), J.Z(p_213, ref S[623]), (J.Yn(p_213, ref S[624]) + 0.3d));
_ = J.Set(p_213, N.y, ref S[630], (((J.N(fy_220) > (-double.PositiveInfinity)) && (Math.Abs((J.N(fy_220) - J.Yn(at_209, ref S[626]))) < 1.5d)) ? fy_220 : (Val)(M_world.groundAt_145(J.Xn(p_213, ref S[627]), J.Zn(p_213, ref S[628]), (J.Yn(p_213, ref S[629]) + 20d)))));
}
Val body_214 = (Val)new Three.Mesh(J.Get(self, N.bodyGeo, ref S[631]), J.Get(self, N.woolM, ref S[632]));
_ = J.M(J.Get(body_214, N.scale, ref S[633]), N.set, ref S[634], 1d, 0.86d, 1.22d);
_ = J.Set(J.Get(body_214, N.position, ref S[636]), N.y, ref S[637], 0.78d);
_ = J.M(g_212, N.add, ref S[638], body_214);
Val head_215 = (Val)new Three.Mesh(J.Get(self, N.headGeo, ref S[639]), J.Get(self, N.faceM, ref S[640]));
_ = J.M(J.Get(head_215, N.position, ref S[641]), N.set, ref S[642], 0d, 0.95d, 0.92d);
_ = J.M(g_212, N.add, ref S[643], head_215);
{ Arr t31 = (kept346 ??= J.It(J.A((-1d), 1d))); for (int it31 = 0; it31 < t31.n; it31++) { Val e_221 = t31.a[it31];
{ Val ear_222 = (Val)new Three.Mesh(J.Get(self, N.earGeo, ref S[644]), J.Get(self, N.faceM, ref S[645]));
_ = J.M(J.Get(ear_222, N.position, ref S[646]), N.set, ref S[647], (J.N(e_221) * 0.27d), 1.12d, 0.82d);
_ = J.Set(J.Get(ear_222, N.rotation, ref S[649]), N.z, ref S[650], (J.N(e_221) * 0.4d));
_ = J.M(g_212, N.add, ref S[651], ear_222);
} } }
Val legs_216 = J.A();
{ Arr t33 = (kept347 ??= J.It(J.A(J.A((-0.3d), 0.45d), J.A(0.3d, 0.45d), J.A((-0.3d), (-0.45d)), J.A(0.3d, (-0.45d))))); for (int it33 = 0; it33 < t33.n; it33++) { Val x_223 = J.At(t33.a[it33], 0d);
Val z_224 = J.At(t33.a[it33], 1d);
{ Val l_225 = (Val)new Three.Mesh(J.Get(self, N.legGeo, ref S[652]), J.Get(self, N.faceM, ref S[653]));
_ = J.M(J.Get(l_225, N.position, ref S[654]), N.set, ref S[655], x_223, 0.25d, z_224);
_ = J.M(g_212, N.add, ref S[656], l_225);
_ = J.M(legs_216, N.push, ref S[657], l_225);
} } }
Val glow_217 = M_fx.glowSprite_24((Val)(16773312d), 2.4d, 0.35d);
_ = J.Set(J.Get(glow_217, N.position, ref S[659]), N.y, ref S[660], 0.8d);
_ = J.M(g_212, N.add, ref S[661], glow_217);
_ = J.M(J.Get(g_212, N.position, ref S[662]), N.copy, ref S[663], p_213);
Val pf_218 = J.O(L15, J.X(p_213, ref S[664]), J.Z(p_213, ref S[665]), 0.95d, (J.Yn(p_213, ref S[666]) + 1.3d), (J.Yn(p_213, ref S[667]) + 0.5d), true, BOUNCE_35, 0d, 0d, true);
_ = J.M(J.Get(G_211, N.platforms, ref S[668]), N.push, ref S[669], pf_218);
Val l_219 = (Val)J.O0().Put(N.i, J.Len(J.Get(self, N.lumbs, ref S[670]))).Put(N.grp, grp_208).Put(N.home, J.M(p_213, N.clone, ref S[671])).Put(N.pos, J.M(p_213, N.clone, ref S[672])).Put(N.vx, 0d).Put(N.vz, 0d).Put(N.px, 0d).Put(N.pz, 0d).Put(N.vy, 0d).Put(N.fleeT, 0d).Put(N.fx, 0d).Put(N.fz, 0d).Put(N.wt, (Lib.Random() * 3d)).Put(N.wx, 0d).Put(N.wz, 0d).Put(N.lure, Val.Null).Put(N.wp, 0d).Put(N.@float, false).Put(N.bowl, Val.Null).Put(N.mesh, g_212).Put(N.body, body_214).Put(N.legs, legs_216).Put(N.pf, pf_218).Put(N.yaw, (Lib.Random() * 6d)).Put(N.step, (Lib.Random() * 6d)).Spread(o_210);
_ = J.M(J.Get(self, N.lumbs, ref S[673]), N.push, ref S[674], l_219);
return l_219;
}
public static Val Wool_41_here(Val self) { return (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[675]), N.level, ref S[676]), (Val)("wool")));
}
public static Val Wool_41_floorAt(Val self, Val x_226, Val z_227, Val y_228) { Val f_229 = (Val)(M_world.groundAt_145(J.N(x_226), J.N(z_227), J.N(J.Add(y_228, (Val)(1.2d)))));
{ Arr t35 = J.It(J.Get(self, N.causeway, ref S[677])); for (int it35 = 0; it35 < t35.n; it35++) { Val c_230 = t35.a[it35];
{ double dx_231 = (J.Xn(J.Get(c_230, N.b, ref S[678]), ref S[679]) - J.Xn(J.Get(c_230, N.a, ref S[680]), ref S[681]));
double dz_232 = (J.Zn(J.Get(c_230, N.b, ref S[682]), ref S[683]) - J.Zn(J.Get(c_230, N.a, ref S[684]), ref S[685]));
double L2_233 = ((dx_231 * dx_231) + (dz_232 * dz_232));
double t_234 = ((((J.N(x_226) - J.Xn(J.Get(c_230, N.a, ref S[686]), ref S[687])) * dx_231) + ((J.N(z_227) - J.Zn(J.Get(c_230, N.a, ref S[688]), ref S[689])) * dz_232)) / L2_233);
if (((t_234 < 0d) || (t_234 > 1d))) { continue;
}
double cy_235 = (J.Yn(J.Get(c_230, N.a, ref S[690]), ref S[691]) + ((J.Yn(J.Get(c_230, N.b, ref S[692]), ref S[693]) - J.Yn(J.Get(c_230, N.a, ref S[694]), ref S[695])) * t_234));
if (((Lib.Hypot(((J.N(x_226) - J.Xn(J.Get(c_230, N.a, ref S[701]), ref S[702])) - (dx_231 * t_234)), ((J.N(z_227) - J.Zn(J.Get(c_230, N.a, ref S[703]), ref S[704])) - (dz_232 * t_234))) < J.N(J.Get(c_230, N.w, ref S[705]))) && (cy_235 <= J.N(J.Add(y_228, (Val)(1.2d)))))) { _ = (f_229 = (Val)(Lib.Max(J.N(f_229), cy_235)));
}
} } }
{ Arr t36 = J.It(J.Get(self, N.decks, ref S[706])); for (int it36 = 0; it36 < t36.n; it36++) { Val d_236 = t36.a[it36];
{ if ((((Lib.Hypot((J.N(x_226) - J.Xn(d_236, ref S[710])), (J.N(z_227) - J.Zn(d_236, ref S[711]))) < J.Gn(d_236, N.r, ref S[712])) && J.Le(J.Get(d_236, N.top, ref S[714]), J.Add(y_228, (Val)(1.2d)))) && J.Gt(J.Get(d_236, N.top, ref S[716]), f_229))) { _ = (f_229 = J.Get(d_236, N.top, ref S[717]));
}
} } }
{ Arr t37 = J.It((J.T(out Val t38, (J.NN(out Val t39, J.Get(J.Get(self, N.G, ref S[718]), N.spells, ref S[719])) ? J.Get(t39, N.pillars, ref S[720]) : default(Val))) ? t38 : J.A())); for (int it37 = 0; it37 < t37.n; it37++) { Val p_237 = t37.a[it37];
{ if (((((J.Gn(p_237, N.life, ref S[722]) > 0d) && (Lib.Hypot((J.N(x_226) - J.Xn(p_237, ref S[726])), (J.N(z_227) - J.Zn(p_237, ref S[727]))) < J.Gn(p_237, N.r, ref S[728]))) && J.Le(J.Get(p_237, N.top, ref S[730]), J.Add(y_228, (Val)(1.2d)))) && J.Gt(J.Get(p_237, N.top, ref S[732]), f_229))) { _ = (f_229 = J.Get(p_237, N.top, ref S[733]));
}
} } }
return f_229;
}
public static Val Wool_41_wall(Val self, Val x_238, Val z_239, Val y_240) { { Arr t40 = J.It(J.Get(self, N.cols, ref S[734])); for (int it40 = 0; it40 < t40.n; it40++) { Val c_241 = t40.a[it40];
{ if ((J.Le((J.NN(out Val t42, J.Get(c_241, N.top, ref S[736])) ? t42 : (Val)(1000000000d)), J.Add(y_240, (Val)(1.1d))) || J.Gt((J.NN(out Val t44, J.Get(c_241, N.bottom, ref S[738])) ? t44 : (Val)((-1000000000d))), J.Add(y_240, (Val)(1.5d))))) { continue;
}
if ((Lib.Hypot((J.N(x_238) - J.Xn(c_241, ref S[742])), (J.N(z_239) - J.Zn(c_241, ref S[743]))) < (J.Gn(c_241, N.r, ref S[744]) + 0.45d))) { return c_241;
}
} } }
{ Arr t45 = J.It((J.T(out Val t46, (J.NN(out Val t47, J.Get(J.Get(self, N.G, ref S[745]), N.spells, ref S[746])) ? J.Get(t47, N.pillars, ref S[747]) : default(Val))) ? t46 : J.A())); for (int it45 = 0; it45 < t45.n; it45++) { Val p_242 = t45.a[it45];
{ if (((((J.Gn(p_242, N.life, ref S[749]) > 0d) && J.Gt(J.Get(p_242, N.top, ref S[751]), J.Add(y_240, (Val)(1.1d)))) && J.Lt(J.Get(p_242, N.@base, ref S[753]), J.Add(y_240, (Val)(1d)))) && (Lib.Hypot((J.N(x_238) - J.Xn(p_242, ref S[757])), (J.N(z_239) - J.Zn(p_242, ref S[758]))) < (J.Gn(p_242, N.r, ref S[759]) + 0.4d)))) { return p_242;
}
} } }
return Val.Null;
}
public static Val Wool_41_foldOf(Val self, Val l_243) { { Arr t48 = J.It(J.Get(self, N.folds, ref S[760])); for (int it48 = 0; it48 < t48.n; it48++) { Val f_244 = t48.a[it48];
{ if (((Lib.Hypot((J.Xn(J.Get(l_243, N.pos, ref S[770]), ref S[771]) - J.Xn(J.Get(f_244, N.c, ref S[772]), ref S[773])), (J.Zn(J.Get(l_243, N.pos, ref S[774]), ref S[775]) - J.Zn(J.Get(f_244, N.c, ref S[776]), ref S[777]))) < (J.Gn(f_244, N.r, ref S[778]) - 0.45d)) && (Math.Abs((J.Yn(J.Get(l_243, N.pos, ref S[783]), ref S[784]) - J.Yn(J.Get(f_244, N.c, ref S[785]), ref S[786]))) < 2.5d))) { return f_244;
}
} } }
return Val.Null;
}
public static Val Wool_41_floating(Val self) { return (Val)(J.Len(J.M(J.Get(self, N.lumbs, ref S[787]), N.filter, ref S[788], J.F1((_24, l_245) => J.Get(l_245, N.@float, ref S[789])))));
}
public static Val Wool_41_scare(Val self, Val pos_246, Val p25_1, Val p25_2) { Val r_247 = J.Def(p25_1) ? p25_1 : (Val)(FLEE_R_25);
Val t_248 = J.Def(p25_2) ? p25_2 : (Val)(2.4d);
double n_249 = 0d;
{ Arr t49 = J.It(J.Get(self, N.lumbs, ref S[790])); for (int it49 = 0; it49 < t49.n; it49++) { Val l_250 = t49.a[it49];
{ if ((J.T(J.Get(l_250, N.@float, ref S[791])) || J.T(J.Get(l_250, N.pen, ref S[792])))) { continue;
}
double dx_251 = (J.Xn(J.Get(l_250, N.pos, ref S[793]), ref S[794]) - J.Xn(pos_246, ref S[795]));
double dz_252 = (J.Zn(J.Get(l_250, N.pos, ref S[796]), ref S[797]) - J.Zn(pos_246, ref S[798]));
double d_253 = Lib.Hypot(dx_251, dz_252);
if (((d_253 < J.N(r_247)) && (Math.Abs((J.Yn(J.Get(l_250, N.pos, ref S[802]), ref S[803]) - J.Yn(pos_246, ref S[804]))) < 4d))) { _ = J.Set(l_250, N.fleeT, ref S[805], t_248);
_ = J.Set(l_250, N.fx, ref S[806], (dx_251 / (J.T(out double t50, d_253) ? t50 : 1d)));
_ = J.Set(l_250, N.fz, ref S[807], (dz_252 / (J.T(out double t51, d_253) ? t51 : 1d)));
_ = J.Set(l_250, N.lure, ref S[808], Val.Null);
n_249++;
}
} } }
if (J.T(n_249)) { _ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[809]), N.hintOnce, ref S[810], "wool-scare", "Fire scares the lumbs: they bolt from it. Light things first, then call them back with water.", 7d);
}
return (Val)(n_249);
}
public static Val Wool_41_fireAt(Val self, Val pos_254, Val r_255) { if (!J.T(J.M(self, N.here, ref S[811]))) { return (Val)(false);
}
Val G_256 = J.Get(self, N.G, ref S[812]);
Val gy_257 = J.M(self, N.floorAt, ref S[813], J.X(pos_254, ref S[814]), J.Z(pos_254, ref S[815]), (J.Yn(pos_254, ref S[816]) + 0.8d));
bool hit_258 = false;
{ Arr t52 = J.It(J.Get(self, N.hots, ref S[817])); for (int it52 = 0; it52 < t52.n; it52++) { Val h_259 = t52.a[it52];
{ Val b_260 = J.Get(h_259, N.b, ref S[818]);
if ((!J.T(J.Get(b_260, N.lit, ref S[819])) && (J.N(J.M(J.Get(b_260, N.top, ref S[822]), N.distanceTo, ref S[823], pos_254)) < J.N(J.Add(r_255, (Val)(1.3d)))))) { _ = J.M(b_260, N.light, ref S[824], G_256, true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(b_260, N.top, ref S[825]), J.O(L16, 30d, 16752704d, 5d, 0.7d, 0.5d, 3d));
_ = (hit_258 = true);
if (J.T(J.Get(h_259, N.hint, ref S[826]))) { _ = J.M(G_256, N.hintOnce, ref S[827], J.At(J.Get(h_259, N.hint, ref S[828]), 0d), J.At(J.Get(h_259, N.hint, ref S[829]), 1d), 8d);
}
}
} } }
if (!J.T(J.Get(J.Get(J.Get(G_256, N.state, ref S[830]), N.wool, ref S[831]), N.gorse, ref S[832]))) { { Arr t53 = J.It(J.Get(self, N.gorse, ref S[833])); for (int it53 = 0; it53 < t53.n; it53++) { Val g_261 = t53.a[it53];
{ if (((Lib.Hypot((J.Xn(pos_254, ref S[840]) - J.Xn(J.Get(g_261, N.p, ref S[841]), ref S[842])), (J.Zn(pos_254, ref S[843]) - J.Zn(J.Get(g_261, N.p, ref S[844]), ref S[845]))) < J.N(J.Add(r_255, (Val)(1.4d)))) && (Math.Abs((J.Yn(pos_254, ref S[849]) - J.Yn(J.Get(g_261, N.p, ref S[850]), ref S[851]))) < 2.5d))) { _ = J.M(self, N.burnGorse, ref S[852]);
_ = (hit_258 = true);
break;
}
} } }
}
if (((!J.T(J.Get(J.Get(J.Get(G_256, N.state, ref S[853]), N.wool, ref S[854]), N.den, ref S[855])) && (Lib.Hypot((J.Xn(pos_254, ref S[862]) - J.Xn(J.Get(self, N.denAt, ref S[863]), ref S[864])), (J.Zn(pos_254, ref S[865]) - J.Zn(J.Get(self, N.denAt, ref S[866]), ref S[867]))) < J.N(J.Add(r_255, (Val)(1.8d))))) && (Math.Abs((J.Yn(pos_254, ref S[871]) - J.Yn(J.Get(self, N.denAt, ref S[872]), ref S[873]))) < 3d))) { _ = J.M(self, N.burnDen, ref S[874]);
_ = (hit_258 = true);
}
if ((hit_258 || ((J.Yn(pos_254, ref S[876]) - J.N(gy_257)) < 2.2d))) { _ = J.M(self, N.scare, ref S[877], pos_254);
}
return (Val)(hit_258);
}
public static Val Wool_41_waterAt(Val self, Val pos_262, Val r_263) { if (!J.T(J.M(self, N.here, ref S[878]))) { return (Val)(false);
}
Val G_264 = J.Get(self, N.G, ref S[879]);
{ Arr t54 = J.It(J.Get(self, N.hots, ref S[880])); for (int it54 = 0; it54 < t54.n; it54++) { Val h_266 = t54.a[it54];
{ if ((J.T(J.Get(J.Get(h_266, N.b, ref S[881]), N.lit, ref S[882])) && (J.N(J.M(J.Get(J.Get(h_266, N.b, ref S[886]), N.top, ref S[887]), N.distanceTo, ref S[888], pos_262)) < 1d))) { _ = J.M(J.Get(h_266, N.b, ref S[889]), N.snuff, ref S[890]);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
return (Val)(true);
}
} } }
{ Arr t55 = J.It(J.Get(self, N.troughs, ref S[891])); for (int it55 = 0; it55 < t55.n; it55++) { Val t_267 = t55.a[it55];
{ if (((Lib.Hypot((J.Xn(pos_262, ref S[898]) - J.Xn(J.Get(t_267, N.p, ref S[899]), ref S[900])), (J.Zn(pos_262, ref S[901]) - J.Zn(J.Get(t_267, N.p, ref S[902]), ref S[903]))) < J.N(J.Add(r_263, (Val)(1.4d)))) && (Math.Abs((J.Yn(pos_262, ref S[907]) - J.Yn(J.Get(t_267, N.p, ref S[908]), ref S[909]))) < 2.5d))) { _ = J.Set(t_267, N.until, ref S[911], J.Add(J.Get(self, N.t, ref S[910]), (Val)(TROUGH_T_28)));
_ = J.Set(J.Get(t_267, N.w, ref S[913]), N.visible, ref S[914], true);
_ = M_audio.sfx_20((Val)("splash"), 0.6d);
_ = J.Set(self, N.lures, ref S[918], J.M(J.Get(self, N.lures, ref S[915]), N.filter, ref S[916], J.F1((_28, q_268) => (Val)(!J.Eq(J.Get(q_268, N.trough, ref S[917]), t_267)))));
_ = J.M(J.Get(self, N.lures, ref S[919]), N.push, ref S[920], J.O(L17, J.M(J.Get(t_267, N.p, ref S[921]), N.clone, ref S[922]), J.Get(t_267, N.path, ref S[923]), t_267, J.Get(t_267, N.until, ref S[924]), J.Get(t_267, N.only, ref S[925])));
_ = J.M(G_264, N.hintOnce, ref S[926], "wool-trough", "A full trough: the lumbs nearby come to drink.", 6d);
return (Val)(true);
}
} } }
Val gy_265 = J.M(self, N.floorAt, ref S[927], J.X(pos_262, ref S[928]), J.Z(pos_262, ref S[929]), (J.Yn(pos_262, ref S[930]) + 0.5d));
if ((J.Eq(gy_265, (Val)((-double.PositiveInfinity))) || ((J.Yn(pos_262, ref S[932]) - J.N(gy_265)) > 1.5d))) { return (Val)(false);
}
_ = J.M(self, N.puddle, ref S[933], (Val)new Three.Vector3(J.X(pos_262, ref S[934]), gy_265, J.Z(pos_262, ref S[935])));
return (Val)(false);
}
public static Val Wool_41_puddle(Val self, Val p_269) { if ((J.Len(J.Get(self, N.puddles, ref S[937])) >= 4d)) { Val o_272 = default(Val);
o_272 = J.M(J.Get(self, N.puddles, ref S[938]), N.shift, ref S[939]);
_ = J.M(J.Get(J.Get(self, N.G, ref S[940]), N.scene, ref S[941]), N.remove, ref S[942], J.Get(o_272, N.mesh, ref S[943]));
_ = J.Set(self, N.lures, ref S[947], J.M(J.Get(self, N.lures, ref S[944]), N.filter, ref S[945], J.F1((_30, q_273) => (Val)(!J.Eq(q_273, J.Get(o_272, N.lure, ref S[946]))))));
}
Val m_270 = J.M(self, N.lv, ref S[948], (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.2d, 14d), J.Get(self, N.waterM, ref S[949])));
_ = J.Set(J.Get(m_270, N.rotation, ref S[951]), N.x, ref S[952], ((-Math.PI) / 2d));
_ = J.M(J.M(J.Get(m_270, N.position, ref S[953]), N.copy, ref S[954], p_269), N.setY, ref S[955], (J.Yn(p_269, ref S[956]) + 0.06d));
Val lure_271 = J.O(L18, J.M(p_269, N.clone, ref S[957]), Val.Null, J.Add(J.Get(self, N.t, ref S[958]), (Val)(PUDDLE_T_27)));
_ = J.M(J.Get(self, N.lures, ref S[959]), N.push, ref S[960], lure_271);
_ = J.M(J.Get(self, N.puddles, ref S[961]), N.push, ref S[962], J.O(L19, m_270, lure_271, J.Get(lure_271, N.until, ref S[963])));
_ = J.M(J.Get(self, N.G, ref S[964]), N.hintOnce, ref S[965], "wool-puddle", "A puddle: the lumbs nearby come to drink.", 6d);
return default(Val);
}
public static Val Wool_41_gust(Val self, Val pl_274, Val f_275) { if ((!J.T(J.M(self, N.here, ref S[966])) || J.T((J.NN(out Val t58, J.Get(J.Get(self, N.G, ref S[967]), N.ray, ref S[968])) ? J.Get(t58, N.riding, ref S[969]) : default(Val))))) { return default(Val);
}
Val p_276 = J.Get(pl_274, N.pos, ref S[970]);
double n_277 = 0d;
{ Arr t59 = J.It(J.Get(self, N.lumbs, ref S[971])); for (int it59 = 0; it59 < t59.n; it59++) { Val l_278 = t59.a[it59];
{ double dx_279 = (J.Xn(J.Get(l_278, N.pos, ref S[972]), ref S[973]) - J.Xn(p_276, ref S[974]));
double dz_280 = (J.Zn(J.Get(l_278, N.pos, ref S[975]), ref S[976]) - J.Zn(p_276, ref S[977]));
double d_281 = Lib.Hypot(dx_279, dz_280);
if ((((d_281 > 11d) || (Math.Abs((J.Yn(J.Get(l_278, N.pos, ref S[982]), ref S[983]) - J.Yn(p_276, ref S[984]))) > (J.T(J.Get(l_278, N.@float, ref S[985])) ? 8d : 4d))) || ((((dx_279 * J.Xn(f_275, ref S[988])) + (dz_280 * J.Zn(f_275, ref S[989]))) / (J.T(out double t61, d_281) ? t61 : 1d)) < 0.45d))) { continue;
}
double k_282 = (J.T(J.Get(l_278, N.@float, ref S[990])) ? 7d : PUSH_31);
_ = J.Set(l_278, N.px, ref S[993], (J.Gn(l_278, N.px, ref S[991]) + (J.Xn(f_275, ref S[992]) * k_282)));
_ = J.Set(l_278, N.pz, ref S[996], (J.Gn(l_278, N.pz, ref S[994]) + (J.Zn(f_275, ref S[995]) * k_282)));
_ = J.Set(l_278, N.lure, ref S[997], Val.Null);
n_277++;
} } }
if (J.T(n_277)) { _ = J.M(J.Get(self, N.G, ref S[998]), N.hintOnce, ref S[999], "wool-gust", "A gust pushes the lumbs in front of you. They will not walk off a drop.", 6d);
}
return default(Val);
}
public static Val Wool_41_targets(Val self, Val consider_283, Val wantFire_284, Val wantWater_285) { Val p_287 = default(Val);
if (!J.T(J.M(self, N.here, ref S[1000]))) { return default(Val);
}
Val G_286 = J.Get(self, N.G, ref S[1001]);
p_287 = J.Get(J.Get(G_286, N.player, ref S[1002]), N.pos, ref S[1003]);
Val k_288 = (J.T(wantFire_284) ? (Val)("fire") : (J.T(wantWater_285) ? (Val)("water") : J.Get(J.Get(G_286, N.spells, ref S[1004]), N.kind, ref S[1005])));
Val S_289 = J.Get(J.Get(G_286, N.state, ref S[1006]), N.wool, ref S[1007]);
bool near_290(Val q_291, double r_292) => ((Lib.Hypot((J.Xn(q_291, ref S[1012]) - J.Xn(p_287, ref S[1013])), (J.Zn(q_291, ref S[1014]) - J.Zn(p_287, ref S[1015]))) < r_292) && (Math.Abs((J.Yn(q_291, ref S[1018]) - J.Yn(p_287, ref S[1019]))) < 6d));
if ((J.Eq(k_288, (Val)("fire")) || J.Eq(k_288, (Val)("ember")))) { { Arr t62 = J.It(J.Get(self, N.hots, ref S[1020])); for (int it62 = 0; it62 < t62.n; it62++) { Val h_293 = t62.a[it62];
{ if ((!J.T(J.Get(J.Get(h_293, N.b, ref S[1021]), N.lit, ref S[1022])) && near_290(J.Get(J.Get(h_293, N.b, ref S[1023]), N.top, ref S[1024]), 14d))) { _ = J.C(consider_283, J.M(J.Get(J.Get(h_293, N.b, ref S[1025]), N.top, ref S[1026]), N.clone, ref S[1027]), 0.3d);
}
} } }
if (!J.T(J.Get(S_289, N.gorse, ref S[1028]))) { { Arr t63 = J.It(J.Get(self, N.gorse, ref S[1029])); for (int it63 = 0; it63 < t63.n; it63++) { Val g_294 = t63.a[it63];
{ if (near_290(J.Get(g_294, N.p, ref S[1030]), 12d)) { _ = J.C(consider_283, J.M(J.M(J.Get(g_294, N.p, ref S[1031]), N.clone, ref S[1032]), N.setY, ref S[1033], (J.Yn(J.Get(g_294, N.p, ref S[1034]), ref S[1035]) + 0.8d)), 0.25d);
}
} } }
}
if ((!J.T(J.Get(S_289, N.den, ref S[1036])) && near_290(J.Get(self, N.denAt, ref S[1037]), 12d))) { _ = J.C(consider_283, J.M(J.M(J.Get(self, N.denAt, ref S[1038]), N.clone, ref S[1039]), N.setY, ref S[1040], (J.Yn(J.Get(self, N.denAt, ref S[1041]), ref S[1042]) + 1d)), 0.25d);
}
}
if ((J.Eq(k_288, (Val)("water")) || J.Eq(k_288, (Val)("tide")))) { { Arr t64 = J.It(J.Get(self, N.troughs, ref S[1043])); for (int it64 = 0; it64 < t64.n; it64++) { Val t_295 = t64.a[it64];
{ if ((J.Lt(J.Get(t_295, N.until, ref S[1046]), J.Get(self, N.t, ref S[1047])) && near_290(J.Get(t_295, N.p, ref S[1048]), 10d))) { _ = J.C(consider_283, J.M(J.M(J.Get(t_295, N.p, ref S[1049]), N.clone, ref S[1050]), N.setY, ref S[1051], (J.Yn(J.Get(t_295, N.p, ref S[1052]), ref S[1053]) + 0.6d)), 0.3d);
}
} } }
}
if (J.Eq(k_288, (Val)("terra"))) { Val w_296 = J.M(self, N.waiting, ref S[1054]);
if (((J.T(w_296) && near_290(w_296, 8d)) && (Lib.Hypot((J.Xn(w_296, ref S[1059]) - J.Xn(p_287, ref S[1060])), (J.Zn(w_296, ref S[1061]) - J.Zn(p_287, ref S[1062]))) > 1.4d))) { _ = J.C(consider_283, w_296, 0.35d);
}
}
return default(Val);
}
public static Val Wool_41_waiting(Val self) { Val at_297 = J.M(J.Get(self, N.lumbs, ref S[1063]), N.filter, ref S[1064], J.F1((_35, l_303) => (Val)(((!J.T(J.Get(l_303, N.@float, ref S[1065])) && (Lib.Hypot((J.Xn(J.Get(l_303, N.pos, ref S[1074]), ref S[1075]) - J.Xn(J.Get(self, N.stepFoot, ref S[1076]), ref S[1077])), (J.Zn(J.Get(l_303, N.pos, ref S[1078]), ref S[1079]) - J.Zn(J.Get(self, N.stepFoot, ref S[1080]), ref S[1081]))) < 3.4d)) && (Math.Abs((J.Yn(J.Get(l_303, N.pos, ref S[1086]), ref S[1087]) - J.Yn(J.Get(self, N.stepFoot, ref S[1088]), ref S[1089]))) < 1d)))));
if (!J.T(J.Len(at_297))) { return Val.Null;
}
double dm_298(Val l_304) => Lib.Hypot((J.Xn(J.Get(l_304, N.pos, ref S[1090]), ref S[1091]) - J.Xn(J.Get(self, N.mesaC, ref S[1092]), ref S[1093])), (J.Zn(J.Get(l_304, N.pos, ref S[1094]), ref S[1095]) - J.Zn(J.Get(self, N.mesaC, ref S[1096]), ref S[1097])));
Val l_299 = J.M(at_297, N.reduce, ref S[1098], J.F2((_37, a_305, b_306) => ((dm_298(b_306) < dm_298(a_305)) ? b_306 : a_305)));
Val c_300 = J.M(J.Get(l_299, N.pos, ref S[1099]), N.clone, ref S[1100]);
double m_301 = dm_298(l_299);
double want_302 = ((J.Gn(J.Get(M_world.WO_93, N.mesa, ref S[1101]), N.r, ref S[1102]) * J.N(J.Get(J.Get(self, N.isl, ref S[1103]), N.S, ref S[1104]))) + 1d);
if ((m_301 > want_302)) { _ = J.M(c_300, N.addScaledVector, ref S[1105], J.M(J.M(J.M(J.M(v4_40, N.copy, ref S[1106], J.Get(self, N.mesaC, ref S[1107])), N.sub, ref S[1108], c_300), N.setY, ref S[1109], 0d), N.normalize, ref S[1110]), Lib.Min(1.1d, (m_301 - want_302)));
}
return c_300;
}
public static Val Wool_41_solidHit(Val self, Val pos_307) { if (!J.T(J.M(self, N.here, ref S[1111]))) { return (Val)(false);
}
{ Arr t66 = J.It(J.Get(self, N.decks, ref S[1112])); for (int it66 = 0; it66 < t66.n; it66++) { Val d_308 = t66.a[it66];
{ if ((((J.T(J.Get(d_308, N.hard, ref S[1113])) && (Lib.Hypot((J.Xn(pos_307, ref S[1119]) - J.Xn(d_308, ref S[1120])), (J.Zn(pos_307, ref S[1121]) - J.Zn(d_308, ref S[1122]))) < J.Gn(d_308, N.r, ref S[1123]))) && (J.Yn(pos_307, ref S[1126]) < J.N(J.Add(J.Get(d_308, N.top, ref S[1127]), (Val)(0.25d))))) && (J.Yn(pos_307, ref S[1130]) > (J.N(J.Get(d_308, N.top, ref S[1131])) - 0.9d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Wool_41_pound(Val self) { return default(Val);
}
public static Val Wool_41_interact(Val self) { return Val.Null;
}
public static Val Wool_41_lights(Val self) { return J.M(J.Get(self, N.lamps, ref S[1132]), N.map, ref S[1133], J.F1((_42, l_309) => J.Get(l_309, N.lamp, ref S[1134])));
}
public static Val Wool_41_burnGorse(Val self) { Val G_310 = J.Get(self, N.G, ref S[1135]);
_ = J.Set(J.Get(J.Get(G_310, N.state, ref S[1138]), N.wool, ref S[1139]), N.gorse, ref S[1140], 1d);
{ Arr t68 = J.It(J.Get(self, N.gorse, ref S[1141])); for (int it68 = 0; it68 < t68.n; it68++) { Val g_311 = t68.a[it68];
{ _ = M_fx.burst_22(J.M(J.M(J.Get(g_311, N.p, ref S[1142]), N.clone, ref S[1143]), N.setY, ref S[1144], (J.Yn(J.Get(g_311, N.p, ref S[1145]), ref S[1146]) + 1d)), J.O(L16, 30d, 16752704d, 5d, 0.8d, 0.5d, 3d));
_ = J.Set(J.Get(g_311, N.g, ref S[1148]), N.visible, ref S[1149], false);
_ = J.Set(J.Get(g_311, N.col, ref S[1151]), N.top, ref S[1152], (-1000000000d));
} } }
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = J.M(G_310, N.save, ref S[1153]);
return default(Val);
}
public static Val Wool_41_burnDen(Val self) { Val G_312 = J.Get(self, N.G, ref S[1154]);
_ = J.Set(J.Get(J.Get(G_312, N.state, ref S[1157]), N.wool, ref S[1158]), N.den, ref S[1159], 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.denAt, ref S[1160]), N.clone, ref S[1161]), N.setY, ref S[1162], (J.Yn(J.Get(self, N.denAt, ref S[1163]), ref S[1164]) + 1.4d)), J.O(L16, 70d, 16752704d, 7d, 1.1d, 0.6d, 4d));
_ = J.Set(J.Get(self, N.den, ref S[1166]), N.visible, ref S[1167], false);
_ = J.Set(J.Get(self, N.denCol, ref S[1169]), N.top, ref S[1170], (-1000000000d));
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = J.M(J.Get(G_312, N.ui, ref S[1171]), N.hint, ref S[1172], "The den burns. No more wolves will come from it.", 5d);
_ = J.M(G_312, N.save, ref S[1173]);
return default(Val);
}
public static Val Wool_41_lightLamp(Val self, Val i_313) { Val G_314 = J.Get(self, N.G, ref S[1174]);
Val S_315 = J.Get(J.Get(G_314, N.state, ref S[1175]), N.wool, ref S[1176]);
Val l_316 = J.GetK(J.Get(self, N.lamps, ref S[1177]), i_313);
if ((!J.T(l_316) || J.T(J.GetK(J.Get(S_315, N.lamps, ref S[1178]), i_313)))) { return default(Val);
}
_ = J.SetK(J.Get(S_315, N.lamps, ref S[1180]), i_313, 1d);
_ = J.M(J.Get(l_316, N.lamp, ref S[1181]), N.light, ref S[1182], G_314, true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(l_316, N.lamp, ref S[1183]), N.top, ref S[1184]), J.O(L16, 60d, 16773312d, 8d, 1.1d, 0.5d, 3d));
double n_317 = J.Len(J.M(J.Get(S_315, N.lamps, ref S[1185]), N.filter, ref S[1186], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[1187]), N.setProgress, ref S[1188], n_317);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_input.rumble_8(0.8d, 0.6d, 300d);
if ((n_317 < 3d)) { _ = J.M(J.Get(G_314, N.ui, ref S[1189]), N.banner, ref S[1190], "a fold is full", string.Concat(J.S(n_317), " of 3"), "Its beacon finds the heart");
_ = J.M(J.Get(G_314, N.ui, ref S[1191]), N.objective, ref S[1192], string.Concat("Light the three beacons of Woolbright &nbsp; ", J.S(n_317), " / 3"), 9d);
} else { _ = J.M(J.Get(G_314, N.ui, ref S[1193]), N.banner, ref S[1194], "all three burn", "The Wool Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_314, N.ui, ref S[1195]), N.objective, ref S[1196], "The Wool Heart is ready: go to it", 12d);
}
_ = J.M(G_314, N.save, ref S[1197]);
return default(Val);
}
public static Val Wool_41_restore(Val self) { Val G_318 = default(Val);
Val S_319 = default(Val);
G_318 = J.Get(self, N.G, ref S[1198]);
S_319 = J.Get(J.Get(G_318, N.state, ref S[1199]), N.wool, ref S[1200]);
_ = J.M(J.Get(self, N.lamps, ref S[1201]), N.forEach, ref S[1202], J.F2((_47, l_321, i_322) => { if (J.T(J.GetK(J.Get(S_319, N.lamps, ref S[1203]), i_322))) { _ = J.M(J.Get(l_321, N.lamp, ref S[1204]), N.light, ref S[1205], G_318, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[1206]), N.setProgress, ref S[1207], J.Len(J.M(J.Get(S_319, N.lamps, ref S[1208]), N.filter, ref S[1209], Lib.g_Boolean)));
if (J.T(J.Get(S_319, N.gorse, ref S[1210]))) { { Arr t75 = J.It(J.Get(self, N.gorse, ref S[1211])); for (int it75 = 0; it75 < t75.n; it75++) { Val g_323 = t75.a[it75];
{ _ = J.Set(J.Get(g_323, N.g, ref S[1213]), N.visible, ref S[1214], false);
_ = J.Set(J.Get(g_323, N.col, ref S[1216]), N.top, ref S[1217], (-1000000000d));
} } }
}
if (J.T(J.Get(S_319, N.den, ref S[1218]))) { _ = J.Set(J.Get(self, N.den, ref S[1220]), N.visible, ref S[1221], false);
_ = J.Set(J.Get(self, N.denCol, ref S[1223]), N.top, ref S[1224], (-1000000000d));
}
Val put_320(Val f_324, string grp_325) { Val ls_326 = default(Val);
ls_326 = J.M(J.M(J.Get(self, N.lumbs, ref S[1225]), N.filter, ref S[1226], J.F1((_49, l_327) => (Val)(J.Eq(J.Get(l_327, N.grp, ref S[1227]), (Val)(grp_325))))), N.slice, ref S[1228], 0d, J.Get(f_324, N.need, ref S[1229]));
_ = J.M(ls_326, N.forEach, ref S[1230], J.F2((_50, l_328, k_329) => { double a_330 = ((J.N(k_329) / J.Len(ls_326)) * 6.283d);
_ = J.M(J.Get(l_328, N.pos, ref S[1231]), N.set, ref S[1232], (J.Xn(J.Get(f_324, N.c, ref S[1233]), ref S[1234]) + (Lib.Cos(a_330) * 1.8d)), 0d, (J.Zn(J.Get(f_324, N.c, ref S[1235]), ref S[1236]) + (Lib.Sin(a_330) * 1.8d)));
_ = J.Set(J.Get(l_328, N.pos, ref S[1245]), N.y, ref S[1246], J.M(self, N.floorAt, ref S[1238], J.X(J.Get(l_328, N.pos, ref S[1239]), ref S[1240]), J.Z(J.Get(l_328, N.pos, ref S[1241]), ref S[1242]), (J.Yn(J.Get(f_324, N.c, ref S[1243]), ref S[1244]) + 1d)));
_ = J.Set(l_328, N.pen, ref S[1247], f_324);
return default(Val);
}));
return default(Val);
}
if (J.T(J.At(J.Get(S_319, N.lamps, ref S[1248]), 0d))) { _ = put_320(J.Get(self, N.foldE, ref S[1249]), "east");
}
if (J.T(J.At(J.Get(S_319, N.lamps, ref S[1250]), 1d))) { _ = put_320(J.Get(self, N.foldN, ref S[1251]), "north");
}
if (J.T(J.At(J.Get(S_319, N.lamps, ref S[1252]), 2d))) { _ = put_320(J.Get(self, N.foldW, ref S[1253]), "west");
}
if (J.T(J.Get(S_319, N.pen, ref S[1254]))) { _ = put_320(J.Get(self, N.pen, ref S[1255]), "stray");
}
return default(Val);
}
public static Val Wool_41_stepLumb(Val self, Val l_331, Val dt_332) { Val p_334 = default(Val);
Val G_333 = J.Get(self, N.G, ref S[1256]);
p_334 = J.Get(l_331, N.pos, ref S[1257]);
Val pl_335 = J.Get(J.Get(G_333, N.player, ref S[1258]), N.pos, ref S[1259]);
_ = J.Set(l_331, N.pen, ref S[1261], J.M(self, N.foldOf, ref S[1260], l_331));
if ((J.T(J.Get(l_331, N.pen, ref S[1262])) && !J.T(J.Get(l_331, N.@float, ref S[1263])))) { _ = J.Set(l_331, N.fleeT, ref S[1264], 0d);
if ((J.T(J.Get(l_331, N.lure, ref S[1265])) && !J.T(J.Get(J.Get(l_331, N.lure, ref S[1266]), N.trough, ref S[1267])))) { _ = J.Set(l_331, N.lure, ref S[1268], Val.Null);
}
}
Val inH_336 = J.F1((_52, h_352) => (J.T(out Val t81, (J.T(out Val t82, (J.T(out Val t83, (J.T(out Val t84, J.Get(J.Get(h_352, N.b, ref S[1269]), N.lit, ref S[1270])) ? (Val)((Lib.Hypot((J.Xn(p_334, ref S[1280]) - J.Xn(J.Get(J.Get(h_352, N.b, ref S[1281]), N.pos, ref S[1282]), ref S[1283])), (J.Zn(p_334, ref S[1284]) - J.Zn(J.Get(J.Get(h_352, N.b, ref S[1285]), N.pos, ref S[1286]), ref S[1287]))) < (J.NN(out Val t86, J.Get(h_352, N.r, ref S[1288])) ? J.N(t86) : HOT_R_36))) : t84)) ? (Val)((J.Yn(p_334, ref S[1291]) < J.N(J.Add(J.Get(h_352, N.top, ref S[1292]), (Val)(0.5d))))) : t83)) ? (Val)((J.Yn(p_334, ref S[1297]) > (J.Yn(J.Get(J.Get(h_352, N.b, ref S[1298]), N.pos, ref S[1299]), ref S[1300]) - 1.5d))) : t82)) ? (J.T(out Val t87, J.Get(l_331, N.@float, ref S[1301])) ? t87 : (Val)((J.Yn(p_334, ref S[1305]) < (J.Yn(J.Get(h_352, N.to, ref S[1306]), ref S[1307]) - 0.3d)))) : t81));
Val cur_337 = J.M(J.Get(self, N.hots, ref S[1308]), N.find, ref S[1309], inH_336);
bool inHot_338 = !!J.T(cur_337);
if (J.T(cur_337)) { _ = J.Set(l_331, N.hot, ref S[1310], cur_337);
}
Val H_339 = (J.T(out Val t88, J.Get(l_331, N.hot, ref S[1311])) ? t88 : J.At(J.Get(self, N.hots, ref S[1312]), 0d));
if ((inHot_338 && !J.T(J.Get(l_331, N.@float, ref S[1313])))) { _ = J.Set(l_331, N.@float, ref S[1314], true);
_ = J.Set(l_331, N.vy, ref S[1315], 0d);
_ = J.Set(l_331, N.lure, ref S[1316], Val.Null);
_ = M_audio.sfx_20((Val)("pop"), 0.5d);
}
if (J.T(J.Get(l_331, N.@float, ref S[1317]))) { Val top_353 = J.Get(H_339, N.top, ref S[1318]);
Val to_354 = J.Get(H_339, N.to, ref S[1319]);
if ((inHot_338 && (J.Yn(p_334, ref S[1321]) < (J.N(top_353) - 0.05d)))) { _ = J.Set(l_331, N.vy, ref S[1324], J.Add(J.Get(l_331, N.vy, ref S[1322]), (Val)(((RISE_32 - J.N(J.Get(l_331, N.vy, ref S[1323]))) * Lib.Min(1d, (J.N(dt_332) * 3d))))));
} else if ((inHot_338 && !J.T(J.Get(l_331, N.spill, ref S[1325])))) { _ = J.Set(l_331, N.vy, ref S[1326], 0d);
_ = J.Set(p_334, N.y, ref S[1327], top_353);
} else { _ = J.Set(l_331, N.vy, ref S[1330], J.Add(J.Get(l_331, N.vy, ref S[1328]), (Val)((((-SINK_34) - J.N(J.Get(l_331, N.vy, ref S[1329]))) * Lib.Min(1d, (J.N(dt_332) * 1.5d))))));
}

if ((inHot_338 && (J.Yn(p_334, ref S[1332]) >= (J.N(top_353) - 0.3d)))) { _ = J.Set(l_331, N.spill, ref S[1333], true);
}
if ((J.T(J.Get(l_331, N.spill, ref S[1334])) && (J.Yn(p_334, ref S[1337]) > (J.Yn(to_354, ref S[1338]) + 0.3d)))) { double dx_358 = (J.Xn(to_354, ref S[1339]) - J.Xn(p_334, ref S[1340]));
double dz_359 = (J.Zn(to_354, ref S[1341]) - J.Zn(p_334, ref S[1342]));
double d_360 = Lib.Hypot(dx_358, dz_359);
if (((d_360 > 1.2d) && (d_360 < 20d))) { _ = J.Set(p_334, N.x, ref S[1344], (J.Xn(p_334, ref S[1343]) + (((dx_358 / d_360) * 2.8d) * J.N(dt_332))));
_ = J.Set(p_334, N.z, ref S[1346], (J.Zn(p_334, ref S[1345]) + (((dz_359 / d_360) * 2.8d) * J.N(dt_332))));
}
}
double nx_355 = (J.Xn(p_334, ref S[1347]) + (J.Gn(l_331, N.px, ref S[1348]) * J.N(dt_332)));
double nz_356 = (J.Zn(p_334, ref S[1349]) + (J.Gn(l_331, N.pz, ref S[1350]) * J.N(dt_332)));
_ = J.Set(p_334, N.x, ref S[1351], nx_355);
_ = J.Set(p_334, N.z, ref S[1352], nz_356);
_ = J.Set(l_331, N.px, ref S[1354], (J.Gn(l_331, N.px, ref S[1353]) * Math.Exp((((-DRAG_30) * 0.4d) * J.N(dt_332)))));
_ = J.Set(l_331, N.pz, ref S[1356], (J.Gn(l_331, N.pz, ref S[1355]) * Math.Exp((((-DRAG_30) * 0.4d) * J.N(dt_332)))));
_ = J.Set(p_334, N.y, ref S[1359], (J.Yn(p_334, ref S[1357]) + (J.N(J.Get(l_331, N.vy, ref S[1358])) * J.N(dt_332))));
Val f_357 = J.M(self, N.floorAt, ref S[1360], J.X(p_334, ref S[1361]), J.Z(p_334, ref S[1362]), (J.Yn(p_334, ref S[1363]) + 0.3d));
if ((((J.N(J.Get(l_331, N.vy, ref S[1365])) <= 0d) && (J.N(f_357) > (-double.PositiveInfinity))) && (J.Yn(p_334, ref S[1367]) <= J.N(J.Add(f_357, (Val)(0.02d)))))) { _ = J.Set(p_334, N.y, ref S[1368], f_357);
_ = J.Set(l_331, N.@float, ref S[1369], false);
_ = J.Set(l_331, N.spill, ref S[1370], false);
_ = J.Set(l_331, N.hot, ref S[1371], Val.Null);
_ = J.Set(l_331, N.vy, ref S[1372], 0d);
_ = J.Set(l_331, N.px, ref S[1374], J.Set(l_331, N.pz, ref S[1373], 0d));
_ = M_audio.sfx_20((Val)("land"), 0.4d);
_ = M_fx.burst_22(J.M(v3_39, N.set, ref S[1375], J.X(p_334, ref S[1376]), (J.Yn(p_334, ref S[1377]) + 0.3d), J.Z(p_334, ref S[1378])), J.O(L20, 8d, 16774880d, 3d, 0.4d, 0.4d, true));
}
if ((J.Yn(p_334, ref S[1382]) < (J.Gn(J.Get(self, N.isl, ref S[1383]), N.cy, ref S[1384]) - 40d))) { _ = J.M(self, N.lost, ref S[1385], l_331);
}
return default(Val);
}
{ Arr t89 = J.It((J.T(out Val t90, (J.NN(out Val t91, J.Get(G_333, N.spells, ref S[1386])) ? J.Get(t91, N.pillars, ref S[1387]) : default(Val))) ? t90 : J.A())); for (int it89 = 0; it89 < t89.n; it89++) { Val q_361 = t89.a[it89];
{ if (((((J.Gn(q_361, N.life, ref S[1389]) > 0d) && (Lib.Hypot((J.Xn(p_334, ref S[1395]) - J.Xn(q_361, ref S[1396])), (J.Zn(p_334, ref S[1397]) - J.Zn(q_361, ref S[1398]))) < J.Gn(q_361, N.r, ref S[1399]))) && (J.N(J.Get(q_361, N.top, ref S[1402])) > (J.Yn(p_334, ref S[1403]) + 0.02d))) && (J.N(J.Get(q_361, N.top, ref S[1406])) < (J.Yn(p_334, ref S[1407]) + 1.2d)))) { _ = J.Set(p_334, N.y, ref S[1409], J.Get(q_361, N.top, ref S[1408]));
}
} } }
double wx_340 = 0d;
double wz_341 = 0d;
double sp_342 = 0d;
_ = J.Set(l_331, N.fleeT, ref S[1411], (J.N(J.Get(l_331, N.fleeT, ref S[1410])) - J.N(dt_332)));
_ = J.Set(l_331, N.drinking, ref S[1412], false);
Val wolf_343 = Val.Null;
if (!J.T(J.Get(l_331, N.pen, ref S[1413]))) { { Arr t92 = J.It(J.Get(G_333, N.gloomlings, ref S[1414])); for (int it92 = 0; it92 < t92.n; it92++) { Val g_362 = t92.a[it92];
{ if ((J.T(J.Get(g_362, N.dead, ref S[1415])) || !J.T(J.Get(J.Get(g_362, N.obj, ref S[1416]), N.visible, ref S[1417])))) { continue;
}
double d_363 = Lib.Hypot((J.Xn(J.Get(g_362, N.pos, ref S[1418]), ref S[1419]) - J.Xn(p_334, ref S[1420])), (J.Zn(J.Get(g_362, N.pos, ref S[1421]), ref S[1422]) - J.Zn(p_334, ref S[1423])));
if (((d_363 < WOLF_R_26) && (Math.Abs((J.Yn(J.Get(g_362, N.pos, ref S[1427]), ref S[1428]) - J.Yn(p_334, ref S[1429]))) < 4d))) { _ = (wolf_343 = g_362);
break;
}
} } }
}
if (J.T((J.NN(out Val t93, J.Get(G_333, N.guardians, ref S[1430])) ? J.Get(t93, N.all, ref S[1431]) : default(Val)))) { { Arr t94 = J.It(J.Get(J.Get(G_333, N.guardians, ref S[1432]), N.all, ref S[1433])); for (int it94 = 0; it94 < t94.n; it94++) { Val g_364 = t94.a[it94];
{ if (J.T((J.NN(out Val t95, J.Get(g_364, N.scares, ref S[1434])) ? J.CS(t95, g_364, p_334) : default(Val)))) { _ = (wolf_343 = g_364);
break;
}
} } }
}
if ((J.T(wolf_343) && !J.T(J.Get(l_331, N.pen, ref S[1435])))) { double dx_365 = (J.Xn(p_334, ref S[1436]) - J.Xn(J.Get(wolf_343, N.pos, ref S[1437]), ref S[1438]));
double dz_366 = (J.Zn(p_334, ref S[1439]) - J.Zn(J.Get(wolf_343, N.pos, ref S[1440]), ref S[1441]));
double d_367 = (J.T(out double t96, Lib.Hypot(dx_365, dz_366)) ? t96 : 1d);
_ = J.Set(l_331, N.fleeT, ref S[1443], Lib.Max(J.N(J.Get(l_331, N.fleeT, ref S[1442])), 0.6d));
_ = J.Set(l_331, N.fx, ref S[1444], (dx_365 / d_367));
_ = J.Set(l_331, N.fz, ref S[1445], (dz_366 / d_367));
_ = J.Set(l_331, N.lure, ref S[1446], Val.Null);
}
if ((J.N(J.Get(l_331, N.fleeT, ref S[1448])) > 0d)) { _ = (wx_340 = J.Gn(l_331, N.fx, ref S[1449]));
_ = (wz_341 = J.Gn(l_331, N.fz, ref S[1450]));
_ = (sp_342 = FLEE_V_22);
} else { if ((J.T(J.Get(l_331, N.lure, ref S[1451])) && (J.Lt(J.Get(J.Get(l_331, N.lure, ref S[1455]), N.until, ref S[1456]), J.Get(self, N.t, ref S[1457])) || (J.T(J.Get(l_331, N.pen, ref S[1458])) && !J.Eq(J.Get(l_331, N.pen, ref S[1459]), J.M(self, N.foldAt, ref S[1460], J.Get(J.Get(l_331, N.lure, ref S[1461]), N.pos, ref S[1462]))))))) { _ = J.Set(l_331, N.lure, ref S[1463], Val.Null);
}
if ((!J.T(J.Get(l_331, N.lure, ref S[1464])) && !(J.T(J.Get(l_331, N.pen, ref S[1465])) && (J.N(J.Get(J.Get(l_331, N.pen, ref S[1468]), N.i, ref S[1469])) >= 0d)))) { Val best_368 = Val.Null;
double bd_369 = REACH_29;
{ Arr t97 = J.It(J.Get(self, N.lures, ref S[1470])); for (int it97 = 0; it97 < t97.n; it97++) { Val q_370 = t97.a[it97];
{ if ((J.Lt(J.Get(q_370, N.until, ref S[1473]), J.Get(self, N.t, ref S[1474])) || (J.T(J.Get(q_370, N.only, ref S[1475])) && !J.Eq(J.Get(q_370, N.only, ref S[1476]), J.Get(l_331, N.grp, ref S[1477]))))) { continue;
}
{ Arr t98 = J.It((J.T(out Val t99, J.Get(q_370, N.path, ref S[1478])) ? t99 : J.A(J.Get(q_370, N.pos, ref S[1479])))); for (int it98 = 0; it98 < t98.n; it98++) { Val s0_371 = t98.a[it98];
{ double d_372 = Lib.Hypot((J.Xn(s0_371, ref S[1480]) - J.Xn(p_334, ref S[1481])), (J.Zn(s0_371, ref S[1482]) - J.Zn(p_334, ref S[1483])));
if (((d_372 < bd_369) && (Math.Abs((J.Yn(s0_371, ref S[1486]) - J.Yn(p_334, ref S[1487]))) < 8d))) { _ = (bd_369 = d_372);
_ = (best_368 = q_370);
}
} } }
} } }
if (J.T(best_368)) { _ = J.Set(l_331, N.lure, ref S[1488], best_368);
_ = J.Set(l_331, N.wp, ref S[1489], 0d);
if (J.T(J.Get(best_368, N.path, ref S[1490]))) { Val k_373 = default(Val);
double bdd_374 = default(double);
k_373 = (Val)(0d);
bdd_374 = 1000000000d;
_ = J.M(J.Get(best_368, N.path, ref S[1491]), N.forEach, ref S[1492], J.F2((_53, q_375, i_376) => { double d_377 = (Lib.Hypot((J.Xn(q_375, ref S[1493]) - J.Xn(p_334, ref S[1494])), (J.Zn(q_375, ref S[1495]) - J.Zn(p_334, ref S[1496]))) + (Math.Abs((J.Yn(q_375, ref S[1497]) - J.Yn(p_334, ref S[1498]))) * 3d));
if ((d_377 < bdd_374)) { _ = (bdd_374 = d_377);
_ = (k_373 = i_376);
}
return default(Val);
}));
_ = J.Set(l_331, N.wp, ref S[1500], Lib.Min(J.N(J.Add(k_373, (Val)(((bdd_374 < 2d) ? 1d : 0d)))), (J.Len(J.Get(best_368, N.path, ref S[1499])) - 1d)));
}
}
}
if (J.T(J.Get(l_331, N.lure, ref S[1501]))) { Val q_378 = J.M(self, N.round, ref S[1502], p_334, (J.T(J.Get(J.Get(l_331, N.lure, ref S[1503]), N.path, ref S[1504])) ? J.At(J.Get(J.Get(l_331, N.lure, ref S[1505]), N.path, ref S[1506]), Lib.Min(J.N(J.Get(l_331, N.wp, ref S[1507])), (J.Len(J.Get(J.Get(l_331, N.lure, ref S[1508]), N.path, ref S[1509])) - 1d))) : J.Get(J.Get(l_331, N.lure, ref S[1510]), N.pos, ref S[1511])));
double dx_379 = (J.Xn(q_378, ref S[1512]) - J.Xn(p_334, ref S[1513]));
double dz_380 = (J.Zn(q_378, ref S[1514]) - J.Zn(p_334, ref S[1515]));
double d_381 = Lib.Hypot(dx_379, dz_380);
_ = J.Set(l_331, N.drinking, ref S[1528], (J.T(out Val t100, (Val)(((!J.T(J.Get(J.Get(l_331, N.lure, ref S[1516]), N.path, ref S[1517])) && (d_381 < 1.3d)) && J.Eq(q_378, J.Get(J.Get(l_331, N.lure, ref S[1518]), N.pos, ref S[1519]))))) ? t100 : (J.T(out Val t102, (J.T(out Val t103, J.Get(J.Get(l_331, N.lure, ref S[1520]), N.path, ref S[1521])) ? (Val)((J.N(J.Get(l_331, N.wp, ref S[1525])) >= (J.Len(J.Get(J.Get(l_331, N.lure, ref S[1526]), N.path, ref S[1527])) - 1d))) : t103)) ? (Val)((d_381 < 2.2d)) : t102)));
if (((((J.T(J.Get(J.Get(l_331, N.lure, ref S[1529]), N.path, ref S[1530])) && J.Eq(q_378, J.GetK(J.Get(J.Get(l_331, N.lure, ref S[1531]), N.path, ref S[1532]), J.Get(l_331, N.wp, ref S[1533])))) && (J.N(J.Get(l_331, N.wp, ref S[1537])) < (J.Len(J.Get(J.Get(l_331, N.lure, ref S[1538]), N.path, ref S[1539])) - 1d))) && (d_381 < 1.3d)) && ((Math.Abs((J.Yn(q_378, ref S[1542]) - J.Yn(p_334, ref S[1543]))) < 1.5d) || (J.Yn(p_334, ref S[1546]) > J.Yn(q_378, ref S[1547]))))) { _ = (J.N(J.Set(l_331, N.wp, ref S[1549], J.N(J.Get(l_331, N.wp, ref S[1548])) + 1d)) - 1d);
} else if ((d_381 > (((J.T(J.Get(J.Get(l_331, N.lure, ref S[1556]), N.trough, ref S[1557])) && !J.Eq(q_378, J.Get(J.Get(self, N.dry, ref S[1558]), N.gN, ref S[1559]))) && !J.Eq(q_378, J.Get(J.Get(self, N.dry, ref S[1560]), N.gS, ref S[1561]))) ? 1.1d : 0.5d))) { _ = (wx_340 = (dx_379 / d_381));
_ = (wz_341 = (dz_380 / d_381));
_ = (sp_342 = LURE_V_21);
}

} else { if ((J.Set(l_331, N.wt, ref S[1565], (J.Gn(l_331, N.wt, ref S[1564]) - J.N(dt_332))) <= 0d)) { _ = J.Set(l_331, N.wt, ref S[1566], (2d + (Lib.Random() * 3d)));
double a_386 = (Lib.Random() * 6.283d);
bool still_387 = (Lib.Random() < 0.4d);
_ = J.Set(l_331, N.wx, ref S[1567], (still_387 ? 0d : Lib.Cos(a_386)));
_ = J.Set(l_331, N.wz, ref S[1568], (still_387 ? 0d : Lib.Sin(a_386)));
}
double cx_382 = 0d;
double cz_383 = 0d;
double n_384 = 0d;
{ Arr t104 = J.It(J.Get(self, N.lumbs, ref S[1569])); for (int it104 = 0; it104 < t104.n; it104++) { Val o_388 = t104.a[it104];
{ if (((J.Eq(o_388, l_331) || !J.Eq(J.Get(o_388, N.grp, ref S[1570]), J.Get(l_331, N.grp, ref S[1571]))) || J.T(J.Get(o_388, N.@float, ref S[1572])))) { continue;
}
double d_389 = Lib.Hypot((J.Xn(J.Get(o_388, N.pos, ref S[1573]), ref S[1574]) - J.Xn(p_334, ref S[1575])), (J.Zn(J.Get(o_388, N.pos, ref S[1576]), ref S[1577]) - J.Zn(p_334, ref S[1578])));
if ((d_389 < 10d)) { _ = (cx_382 += J.Xn(J.Get(o_388, N.pos, ref S[1579]), ref S[1580]));
_ = (cz_383 += J.Zn(J.Get(o_388, N.pos, ref S[1581]), ref S[1582]));
n_384++;
}
} } }
_ = (wx_340 = J.Gn(l_331, N.wx, ref S[1583]));
_ = (wz_341 = J.Gn(l_331, N.wz, ref S[1584]));
if (J.T(n_384)) { _ = (cx_382 = (cx_382 / n_384));
_ = (cz_383 = (cz_383 / n_384));
double d_390 = Lib.Hypot((cx_382 - J.Xn(p_334, ref S[1585])), (cz_383 - J.Zn(p_334, ref S[1586])));
if ((d_390 > 3.5d)) { _ = (wx_340 += (((cx_382 - J.Xn(p_334, ref S[1587])) / d_390) * 0.8d));
_ = (wz_341 += (((cz_383 - J.Zn(p_334, ref S[1588])) / d_390) * 0.8d));
}
}
{ double hd_391 = Lib.Hypot((J.Xn(J.Get(l_331, N.home, ref S[1589]), ref S[1590]) - J.Xn(p_334, ref S[1591])), (J.Zn(J.Get(l_331, N.home, ref S[1592]), ref S[1593]) - J.Zn(p_334, ref S[1594])));
if ((!J.T(J.Get(l_331, N.pen, ref S[1595])) && (hd_391 > 14d))) { _ = (wx_340 += (((J.Xn(J.Get(l_331, N.home, ref S[1596]), ref S[1597]) - J.Xn(p_334, ref S[1598])) / hd_391) * 1.2d));
_ = (wz_341 += (((J.Zn(J.Get(l_331, N.home, ref S[1599]), ref S[1600]) - J.Zn(p_334, ref S[1601])) / hd_391) * 1.2d));
}
}
double m_385 = Lib.Hypot(wx_340, wz_341);
if ((m_385 > 0.01d)) { _ = (wx_340 = (wx_340 / m_385));
_ = (wz_341 = (wz_341 / m_385));
_ = (sp_342 = WANDER_20);
}
}
}
if (((!J.T(J.Get(l_331, N.pen, ref S[1602])) && J.T(J.Get(J.Get(G_333, N.player, ref S[1603]), N.grounded, ref S[1604]))) && !J.T(J.Get(l_331, N.drinking, ref S[1605])))) { double dx_392 = (J.Xn(p_334, ref S[1606]) - J.Xn(pl_335, ref S[1607]));
double dz_393 = (J.Zn(p_334, ref S[1608]) - J.Zn(pl_335, ref S[1609]));
double d_394 = Lib.Hypot(dx_392, dz_393);
if ((((d_394 < SHY_R_24) && (Math.Abs((J.Yn(pl_335, ref S[1612]) - J.Yn(p_334, ref S[1613]))) < 3d)) && (J.N(J.Get(l_331, N.fleeT, ref S[1615])) <= 0d))) { double k_395 = ((SHY_R_24 - d_394) / SHY_R_24);
_ = (wx_340 = ((wx_340 * (1d - k_395)) + (((dx_392 / (J.T(out double t105, d_394) ? t105 : 1d)) * k_395) * 1.6d)));
_ = (wz_341 = ((wz_341 * (1d - k_395)) + (((dz_393 / (J.T(out double t106, d_394) ? t106 : 1d)) * k_395) * 1.6d)));
_ = (sp_342 = Lib.Max(sp_342, ((SHY_V_23 * k_395) + 0.6d)));
}
}
double sx_344 = 0d;
double sz_345 = 0d;
{ Arr t107 = J.It(J.Get(self, N.lumbs, ref S[1616])); for (int it107 = 0; it107 < t107.n; it107++) { Val o_396 = t107.a[it107];
{ if ((J.Eq(o_396, l_331) || J.T(J.Get(o_396, N.@float, ref S[1617])))) { continue;
}
double dx_397 = (J.Xn(p_334, ref S[1618]) - J.Xn(J.Get(o_396, N.pos, ref S[1619]), ref S[1620]));
double dz_398 = (J.Zn(p_334, ref S[1621]) - J.Zn(J.Get(o_396, N.pos, ref S[1622]), ref S[1623]));
double d_399 = Lib.Hypot(dx_397, dz_398);
if ((((d_399 < 1.5d) && (d_399 > 0.001d)) && (Math.Abs((J.Yn(J.Get(o_396, N.pos, ref S[1627]), ref S[1628]) - J.Yn(p_334, ref S[1629]))) < 1.5d))) { _ = (sx_344 += ((dx_397 / d_399) * (1.5d - d_399)));
_ = (sz_345 += ((dz_398 / d_399) * (1.5d - d_399)));
}
} } }
double k_346 = Lib.Min(1d, (J.N(dt_332) * 5d));
double sep_347 = (J.T(J.Get(l_331, N.lure, ref S[1630])) ? 1.3d : 2.2d);
_ = J.Set(l_331, N.vx, ref S[1633], J.Add(J.Get(l_331, N.vx, ref S[1631]), (Val)(((((wx_340 * sp_342) + (sx_344 * sep_347)) - J.N(J.Get(l_331, N.vx, ref S[1632]))) * k_346))));
_ = J.Set(l_331, N.vz, ref S[1636], (J.Gn(l_331, N.vz, ref S[1634]) + ((((wz_341 * sp_342) + (sz_345 * sep_347)) - J.Gn(l_331, N.vz, ref S[1635])) * k_346)));
double mx_348 = (J.N(J.Add(J.Get(l_331, N.vx, ref S[1637]), J.Get(l_331, N.px, ref S[1638]))) * J.N(dt_332));
double mz_349 = ((J.Gn(l_331, N.vz, ref S[1639]) + J.Gn(l_331, N.pz, ref S[1640])) * J.N(dt_332));
_ = J.Set(l_331, N.px, ref S[1642], (J.Gn(l_331, N.px, ref S[1641]) * Math.Exp(((-DRAG_30) * J.N(dt_332)))));
_ = J.Set(l_331, N.pz, ref S[1644], (J.Gn(l_331, N.pz, ref S[1643]) * Math.Exp(((-DRAG_30) * J.N(dt_332)))));
bool ok_350(double x_400, double z_401) { double m_402 = (J.T(out double t108, Lib.Hypot((x_400 - J.Xn(p_334, ref S[1645])), (z_401 - J.Zn(p_334, ref S[1646])))) ? t108 : 1d);
double ax_403 = (x_400 + (((x_400 - J.Xn(p_334, ref S[1647])) / m_402) * 0.5d));
double az_404 = (z_401 + (((z_401 - J.Zn(p_334, ref S[1648])) / m_402) * 0.5d));
Val f_405 = J.M(self, N.floorAt, ref S[1649], ax_403, az_404, J.Y(p_334, ref S[1650]));
Val f0_406 = J.M(self, N.floorAt, ref S[1651], x_400, z_401, J.Y(p_334, ref S[1652]));
if ((((J.Eq(f_405, (Val)((-double.PositiveInfinity))) || (J.N(f_405) > (J.Yn(p_334, ref S[1654]) + 0.95d))) || (J.N(f_405) < (J.Yn(p_334, ref S[1656]) - 1d))) || (J.N(f0_406) < (J.Yn(p_334, ref S[1658]) - 1d)))) { return false;
}
if (J.T(J.M(self, N.wall, ref S[1659], x_400, z_401, J.Y(p_334, ref S[1660])))) { return false;
}
if ((J.T(J.Get(l_331, N.pen, ref S[1661])) && (Lib.Hypot((x_400 - J.Xn(J.Get(J.Get(l_331, N.pen, ref S[1670]), N.c, ref S[1671]), ref S[1672])), (z_401 - J.Zn(J.Get(J.Get(l_331, N.pen, ref S[1673]), N.c, ref S[1674]), ref S[1675]))) > (J.Gn(J.Get(l_331, N.pen, ref S[1676]), N.r, ref S[1677]) - 0.7d)))) { return false;
}
return true;
}
if ((J.T(mx_348) || J.T(mz_349))) { Val c_407 = (J.T(out Val t109, (Val)(!ok_350((J.Xn(p_334, ref S[1678]) + mx_348), (J.Zn(p_334, ref S[1679]) + mz_349)))) ? J.M(self, N.wall, ref S[1680], (J.Xn(p_334, ref S[1681]) + mx_348), (J.Zn(p_334, ref S[1682]) + mz_349), J.Y(p_334, ref S[1683])) : t109);
if (J.T(c_407)) { double nx_408 = (J.Xn(p_334, ref S[1684]) - J.Xn(c_407, ref S[1685]));
double nz_409 = (J.Zn(p_334, ref S[1686]) - J.Zn(c_407, ref S[1687]));
double nl_410 = (J.T(out double t110, Lib.Hypot(nx_408, nz_409)) ? t110 : 1d);
double dot_411 = (((mx_348 * nx_408) + (mz_349 * nz_409)) / nl_410);
if ((dot_411 < 0d)) { _ = (mx_348 = (mx_348 - ((nx_408 / nl_410) * dot_411)));
_ = (mz_349 = (mz_349 - ((nz_409 / nl_410) * dot_411)));
}
}
if (ok_350((J.Xn(p_334, ref S[1688]) + mx_348), (J.Zn(p_334, ref S[1689]) + mz_349))) { _ = J.Set(p_334, N.x, ref S[1691], (J.Xn(p_334, ref S[1690]) + mx_348));
_ = J.Set(p_334, N.z, ref S[1693], (J.Zn(p_334, ref S[1692]) + mz_349));
} else if ((J.T(mx_348) && ok_350((J.Xn(p_334, ref S[1694]) + mx_348), J.Zn(p_334, ref S[1695])))) { _ = J.Set(p_334, N.x, ref S[1697], (J.Xn(p_334, ref S[1696]) + mx_348));
_ = J.Set(l_331, N.vz, ref S[1699], (J.Gn(l_331, N.vz, ref S[1698]) * (-0.3d)));
_ = J.Set(l_331, N.pz, ref S[1700], 0d);
} else if ((J.T(mz_349) && ok_350(J.Xn(p_334, ref S[1701]), (J.Zn(p_334, ref S[1702]) + mz_349)))) { _ = J.Set(p_334, N.z, ref S[1704], (J.Zn(p_334, ref S[1703]) + mz_349));
_ = J.Set(l_331, N.vx, ref S[1706], (J.N(J.Get(l_331, N.vx, ref S[1705])) * (-0.3d)));
_ = J.Set(l_331, N.px, ref S[1707], 0d);
} else { _ = J.Set(l_331, N.vx, ref S[1709], (J.N(J.Get(l_331, N.vx, ref S[1708])) * (-0.3d)));
_ = J.Set(l_331, N.vz, ref S[1711], (J.Gn(l_331, N.vz, ref S[1710]) * (-0.3d)));
_ = J.Set(l_331, N.px, ref S[1713], J.Set(l_331, N.pz, ref S[1712], 0d));
}


}
Val f_351 = J.M(self, N.floorAt, ref S[1714], J.X(p_334, ref S[1715]), J.Z(p_334, ref S[1716]), J.Y(p_334, ref S[1717]));
if (((J.N(f_351) > (-double.PositiveInfinity)) && (J.N(f_351) < (J.Yn(p_334, ref S[1719]) + 1.05d)))) { _ = J.Set(p_334, N.y, ref S[1722], (J.Yn(p_334, ref S[1720]) + ((J.N(f_351) - J.Yn(p_334, ref S[1721])) * Lib.Min(1d, (J.N(dt_332) * 14d)))));
} else if (J.Eq(f_351, (Val)((-double.PositiveInfinity)))) { _ = J.M(self, N.lost, ref S[1723], l_331);
}

return default(Val);
}
public static Val Wool_41_round(Val self, Val p_412, Val q_413) { Val w_414 = J.Get(self, N.dry, ref S[1724]);
if (((!J.T(w_414) || (J.Xn(p_412, ref S[1727]) < (J.Gn(w_414, N.x0, ref S[1728]) - 40d))) || (Math.Abs((J.Zn(p_412, ref S[1731]) - J.Zn(w_414, ref S[1732]))) > 24d))) { return q_413;
}
double a_415 = (J.Zn(p_412, ref S[1733]) - J.Zn(w_414, ref S[1734]));
double b_416 = (J.Zn(q_413, ref S[1735]) - J.Zn(w_414, ref S[1736]));
if (((a_415 * b_416) >= 0d)) { return q_413;
}
double x_417 = (J.Xn(p_412, ref S[1737]) + (((J.Xn(q_413, ref S[1738]) - J.Xn(p_412, ref S[1739])) * a_415) / (a_415 - b_416)));
return (((x_417 < (J.Gn(w_414, N.x0, ref S[1741]) - 1d)) || (x_417 > J.Gn(w_414, N.x1, ref S[1743]))) ? q_413 : ((a_415 > 0d) ? J.Get(w_414, N.gS, ref S[1744]) : J.Get(w_414, N.gN, ref S[1745])));
}
public static Val Wool_41_foldAt(Val self, Val pos_418) { { Arr t111 = J.It(J.Get(self, N.folds, ref S[1746])); for (int it111 = 0; it111 < t111.n; it111++) { Val f_419 = t111.a[it111];
{ if (((Lib.Hypot((J.Xn(pos_418, ref S[1754]) - J.Xn(J.Get(f_419, N.c, ref S[1755]), ref S[1756])), (J.Zn(pos_418, ref S[1757]) - J.Zn(J.Get(f_419, N.c, ref S[1758]), ref S[1759]))) < J.Gn(f_419, N.r, ref S[1760])) && (Math.Abs((J.Yn(pos_418, ref S[1764]) - J.Yn(J.Get(f_419, N.c, ref S[1765]), ref S[1766]))) < 2.5d))) { return f_419;
}
} } }
return Val.Null;
}
public static Val Wool_41_lost(Val self, Val l_420) { _ = J.M(J.Get(l_420, N.pos, ref S[1767]), N.copy, ref S[1768], J.Get(l_420, N.home, ref S[1769]));
_ = J.Set(l_420, N.@float, ref S[1770], false);
_ = J.Set(l_420, N.vy, ref S[1771], 0d);
_ = J.Set(l_420, N.px, ref S[1775], J.Set(l_420, N.pz, ref S[1774], J.Set(l_420, N.vx, ref S[1773], J.Set(l_420, N.vz, ref S[1772], 0d))));
_ = J.Set(l_420, N.lure, ref S[1776], Val.Null);
_ = J.Set(l_420, N.fleeT, ref S[1777], 0d);
_ = M_fx.burst_22(J.M(J.M(v3_39, N.copy, ref S[1778], J.Get(l_420, N.pos, ref S[1779])), N.setY, ref S[1780], (J.Yn(J.Get(l_420, N.pos, ref S[1781]), ref S[1782]) + 1d)), J.O(L21, 16d, 16773312d, 4d, 0.6d, 0.5d));
return default(Val);
}
public static Val Wool_41_update(Val self, Val dt_421) { Val p_425 = default(Val);
Val G_422 = J.Get(self, N.G, ref S[1783]);
_ = J.Set(self, N.t, ref S[1785], J.Add(J.Get(self, N.t, ref S[1784]), dt_421));
_ = J.M(J.Get(self, N.heart, ref S[1786]), N.update, ref S[1787], dt_421, G_422);
{ Arr t112 = J.It(J.Get(self, N.lamps, ref S[1788])); for (int it112 = 0; it112 < t112.n; it112++) { Val l_427 = t112.a[it112];
{ if (J.Is1(out Val t113, J.Get(l_427, N.lamp, ref S[1789])) && J.NN(out Val t114, J.Get(t113, N.update, ref S[1790]))) { _ = J.CS(t114, t113, dt_421, G_422); }
} } }
{ Arr t115 = J.It(J.Get(self, N.hots, ref S[1791])); for (int it115 = 0; it115 < t115.n; it115++) { Val h_428 = t115.a[it115];
{ if (J.Is1(out Val t116, J.Get(h_428, N.b, ref S[1792])) && J.NN(out Val t117, J.Get(t116, N.update, ref S[1793]))) { _ = J.CS(t117, t116, dt_421, G_422); }
} } }
if (!J.T(J.M(self, N.here, ref S[1794]))) { return default(Val);
}
Val S_423 = J.Get(J.Get(G_422, N.state, ref S[1795]), N.wool, ref S[1796]);
Val pl_424 = J.Get(G_422, N.player, ref S[1797]);
p_425 = J.Get(pl_424, N.pos, ref S[1798]);
{ double i_429 = (J.Len(J.Get(self, N.puddles, ref S[1799])) - 1d);
for (; (i_429 >= 0d); i_429--) { { Val q_430 = J.At(J.Get(self, N.puddles, ref S[1800]), i_429);
double k_431 = (J.N(J.Get(q_430, N.until, ref S[1801])) - J.N(J.Get(self, N.t, ref S[1802])));
_ = J.M(J.Get(J.Get(q_430, N.mesh, ref S[1803]), N.scale, ref S[1804]), N.setScalar, ref S[1805], Lib.Max(0.05d, Lib.Min(1d, (k_431 / 2d))));
if ((k_431 <= 0d)) { _ = J.M(J.Get(G_422, N.scene, ref S[1806]), N.remove, ref S[1807], J.Get(q_430, N.mesh, ref S[1808]));
_ = J.M(J.Get(self, N.puddles, ref S[1809]), N.splice, ref S[1810], i_429, 1d);
}
} } }
_ = J.Set(self, N.lures, ref S[1817], J.M(J.Get(self, N.lures, ref S[1811]), N.filter, ref S[1812], J.F1((_59, q_432) => (Val)(J.Gt(J.Get(q_432, N.until, ref S[1815]), J.Get(self, N.t, ref S[1816]))))));
{ Arr t118 = J.It(J.Get(self, N.troughs, ref S[1818])); for (int it118 = 0; it118 < t118.n; it118++) { Val t_433 = t118.a[it118];
{ _ = J.Set(J.Get(t_433, N.w, ref S[1824]), N.visible, ref S[1825], J.Gt(J.Get(t_433, N.until, ref S[1822]), J.Get(self, N.t, ref S[1823])));
} } }
{ Arr t120 = J.It(J.Get(self, N.lumbs, ref S[1826])); for (int it120 = 0; it120 < t120.n; it120++) { Val l_434 = t120.a[it120];
{ _ = J.M(self, N.stepLumb, ref S[1827], l_434, dt_421);
Val m_435 = J.Get(l_434, N.mesh, ref S[1828]);
double sp_436 = Lib.Hypot(J.N(J.Add(J.Get(l_434, N.vx, ref S[1829]), J.Get(l_434, N.px, ref S[1830]))), (J.Gn(l_434, N.vz, ref S[1831]) + J.Gn(l_434, N.pz, ref S[1832])));
if ((sp_436 > 0.3d)) { _ = J.Set(l_434, N.yaw, ref S[1844], (J.Gn(l_434, N.yaw, ref S[1833]) + (Lib.Atan2(Lib.Sin((Lib.Atan2(J.N(J.Add(J.Get(l_434, N.vx, ref S[1834]), J.Get(l_434, N.px, ref S[1835]))), (J.Gn(l_434, N.vz, ref S[1836]) + J.Gn(l_434, N.pz, ref S[1837]))) - J.Gn(l_434, N.yaw, ref S[1838]))), Lib.Cos((Lib.Atan2(J.N(J.Add(J.Get(l_434, N.vx, ref S[1839]), J.Get(l_434, N.px, ref S[1840]))), (J.Gn(l_434, N.vz, ref S[1841]) + J.Gn(l_434, N.pz, ref S[1842]))) - J.Gn(l_434, N.yaw, ref S[1843])))) * Lib.Min(1d, (J.N(dt_421) * 6d)))));
}
_ = J.Set(l_434, N.step, ref S[1846], J.Add(J.Get(l_434, N.step, ref S[1845]), (Val)((J.N(dt_421) * (2d + (sp_436 * 3d))))));
_ = J.M(J.Get(m_435, N.position, ref S[1847]), N.set, ref S[1848], J.X(J.Get(l_434, N.pos, ref S[1849]), ref S[1850]), (J.Yn(J.Get(l_434, N.pos, ref S[1851]), ref S[1852]) + (J.T(J.Get(l_434, N.@float, ref S[1853])) ? (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[1854])) * 2d)), J.Get(l_434, N.i, ref S[1855])))) * 0.15d) : (Math.Abs(Lib.Sin(J.N(J.Get(l_434, N.step, ref S[1856])))) * Lib.Min(0.18d, (sp_436 * 0.06d))))), J.Z(J.Get(l_434, N.pos, ref S[1857]), ref S[1858]));
_ = J.Set(J.Get(m_435, N.rotation, ref S[1861]), N.y, ref S[1862], J.Get(l_434, N.yaw, ref S[1860]));
{ double j_439 = 0d;
for (; (j_439 < 4d); j_439++) { { _ = J.Set(J.Get(J.At(J.Get(l_434, N.legs, ref S[1867]), j_439), N.rotation, ref S[1868]), N.x, ref S[1869], (J.T(J.Get(l_434, N.@float, ref S[1865])) ? 0.6d : (Lib.Sin(((J.N(J.Get(l_434, N.step, ref S[1866])) * 2d) + ((j_439 % 2d) * Math.PI))) * Lib.Min(0.6d, (sp_436 * 0.2d)))));
} } }
Val f_437 = J.Get(l_434, N.pf, ref S[1870]);
Val was_438 = J.Get(f_437, N.top, ref S[1871]);
_ = J.Set(f_437, N.x, ref S[1874], J.X(J.Get(l_434, N.pos, ref S[1872]), ref S[1873]));
_ = J.Set(f_437, N.z, ref S[1877], J.Z(J.Get(l_434, N.pos, ref S[1875]), ref S[1876]));
_ = J.Set(f_437, N.top, ref S[1880], (J.Yn(J.Get(l_434, N.pos, ref S[1878]), ref S[1879]) + 1.3d));
_ = J.Set(f_437, N.bottom, ref S[1883], (J.Yn(J.Get(l_434, N.pos, ref S[1881]), ref S[1882]) + 0.5d));
_ = J.Set(f_437, N.vx, ref S[1886], J.Add(J.Get(l_434, N.vx, ref S[1884]), J.Get(l_434, N.px, ref S[1885])));
_ = J.Set(f_437, N.vz, ref S[1889], (J.Gn(l_434, N.vz, ref S[1887]) + J.Gn(l_434, N.pz, ref S[1888])));
_ = J.Set(f_437, N.vy, ref S[1891], ((J.N(J.Get(f_437, N.top, ref S[1890])) - J.N(was_438)) / Lib.Max(J.N(dt_421), 0.0001d)));
} } }
{ Arr t123 = J.It(J.Get(self, N.folds, ref S[1892])); for (int it123 = 0; it123 < t123.n; it123++) { Val f_440 = t123.a[it123];
{ _ = J.Set(f_440, N.n, ref S[1899], J.Len(J.M(J.Get(self, N.lumbs, ref S[1893]), N.filter, ref S[1894], J.F1((_60, l_441) => (Val)(((!J.T(J.Get(l_441, N.@float, ref S[1895])) && J.Eq(J.M(self, N.foldOf, ref S[1896], l_441), f_440)) && (J.T(J.Get(f_440, N.pen, ref S[1897])) ? J.Eq(J.Get(l_441, N.grp, ref S[1898]), (Val)("stray")) : true)))))));
if ((((J.N(J.Get(f_440, N.i, ref S[1901])) >= 0d) && !J.T(J.GetK(J.Get(S_423, N.lamps, ref S[1902]), J.Get(f_440, N.i, ref S[1903])))) && J.Ge(J.Get(f_440, N.n, ref S[1906]), J.Get(f_440, N.need, ref S[1907])))) { _ = J.M(self, N.lightLamp, ref S[1908], J.Get(f_440, N.i, ref S[1909]));
}
if (((J.T(J.Get(f_440, N.pen, ref S[1910])) && !J.T(J.Get(S_423, N.pen, ref S[1911]))) && J.Ge(J.Get(f_440, N.n, ref S[1914]), J.Get(f_440, N.need, ref S[1915])))) { _ = J.Set(S_423, N.pen, ref S[1916], 1d);
_ = J.M(G_422, N.save, ref S[1917]);
}
if (((J.T(J.Get(f_440, N.onFull, ref S[1918])) && !J.T(J.Get(f_440, N.full, ref S[1919]))) && J.Ge(J.Get(f_440, N.n, ref S[1922]), J.Get(f_440, N.need, ref S[1923])))) { _ = J.Set(f_440, N.full, ref S[1924], true);
_ = J.M(f_440, N.onFull, ref S[1925], f_440);
}
} } }
if (!J.T(J.Get(S_423, N.den, ref S[1926]))) { _ = J.Set(self, N.wolves, ref S[1930], J.M(J.Get(self, N.wolves, ref S[1927]), N.filter, ref S[1928], J.F1((_61, g_442) => (Val)(!J.T(J.Get(g_442, N.dead, ref S[1929]))))));
if (((J.Len(J.Get(self, N.wolves, ref S[1932])) < 2d) && (J.Set(self, N.wolfT, ref S[1936], (J.Gn(self, N.wolfT, ref S[1935]) - J.N(dt_421))) <= 0d))) { _ = J.Set(self, N.wolfT, ref S[1937], DEN_T_37);
double a_443 = (Lib.Random() * 6.283d);
Val at_444 = J.M(J.M(J.Get(self, N.denAt, ref S[1938]), N.clone, ref S[1939]), N.add, ref S[1940], J.M(v3_39, N.set, ref S[1941], ((Lib.Cos(a_443) * 2.5d) + 3d), 0d, ((Lib.Sin(a_443) * 2.5d) + 4d)));
_ = J.Set(at_444, N.y, ref S[1946], M_world.groundAt_145(J.Xn(at_444, ref S[1942]), J.Zn(at_444, ref S[1943]), (J.Yn(J.Get(self, N.denAt, ref S[1944]), ref S[1945]) + 3d)));
Val g_445 = J.New((Val)M_entities.Gloomling_79, at_444, J.Get(G_422, N.scene, ref S[1947]), "wool");
_ = J.Set(J.Get(J.Get(g_445, N.obj, ref S[1950]), N.userData, ref S[1951]), N.level, ref S[1952], "wool");
_ = M_levels.placeNew_13(J.Get(g_445, N.obj, ref S[1953]));
_ = J.M(J.Get(G_422, N.gloomlings, ref S[1954]), N.push, ref S[1955], g_445);
_ = J.M(J.Get(self, N.wolves, ref S[1956]), N.push, ref S[1957], g_445);
}
}
{ Arr t126 = J.It(J.Get(self, N.hots, ref S[1958])); for (int it126 = 0; it126 < t126.n; it126++) { Val h_446 = t126.a[it126];
{ Val b_447 = J.Get(h_446, N.b, ref S[1959]);
if (J.T(J.Get(b_447, N.lit, ref S[1960]))) { if (((((Lib.Hypot((J.Xn(p_425, ref S[1968]) - J.Xn(J.Get(b_447, N.pos, ref S[1969]), ref S[1970])), (J.Zn(p_425, ref S[1971]) - J.Zn(J.Get(b_447, N.pos, ref S[1972]), ref S[1973]))) < (J.NN(out Val t128, J.Get(h_446, N.r, ref S[1974])) ? J.N(t128) : HOT_R_36)) && (J.Yn(p_425, ref S[1977]) < J.N(J.Add(J.Get(h_446, N.top, ref S[1978]), (Val)(1d))))) && (J.Yn(p_425, ref S[1982]) > (J.Yn(J.Get(b_447, N.pos, ref S[1983]), ref S[1984]) - 1.5d))) && !J.T((J.NN(out Val t129, J.Get(G_422, N.ray, ref S[1985])) ? J.Get(t129, N.riding, ref S[1986]) : default(Val))))) { _ = J.Set(pl_424, N.lift, ref S[1989], Lib.Max(J.N(J.Get(pl_424, N.lift, ref S[1987])), J.N(J.Get(h_446, N.lift, ref S[1988]))));
if ((J.T(J.Get(pl_424, N.grounded, ref S[1990])) && (J.Yn(p_425, ref S[1993]) < (J.N(J.Get(h_446, N.top, ref S[1994])) - 2d)))) { _ = J.Set(J.Get(pl_424, N.vel, ref S[1996]), N.y, ref S[1997], 9d);
_ = J.Set(pl_424, N.grounded, ref S[1998], false);
_ = J.Set(pl_424, N.standingOn, ref S[1999], Val.Null);
}
if ((!J.T(J.Get(pl_424, N.grounded, ref S[2000])) && (J.Yn(p_425, ref S[2003]) < J.N(J.Get(h_446, N.top, ref S[2004]))))) { double k_448 = Lib.Min(1d, (J.N(dt_421) * 2.5d));
_ = J.Set(p_425, N.x, ref S[2009], (J.Xn(p_425, ref S[2005]) + ((J.Xn(J.Get(b_447, N.pos, ref S[2006]), ref S[2007]) - J.Xn(p_425, ref S[2008])) * k_448)));
_ = J.Set(p_425, N.z, ref S[2014], (J.Zn(p_425, ref S[2010]) + ((J.Zn(J.Get(b_447, N.pos, ref S[2011]), ref S[2012]) - J.Zn(p_425, ref S[2013])) * k_448)));
_ = J.Set(J.Tmp(out Val t131, J.Get(pl_424, N.vel, ref S[2015])), N.x, ref S[2017], (J.Xn(t131, ref S[2016]) * (1d - k_448)));
_ = J.Set(J.Tmp(out Val t132, J.Get(pl_424, N.vel, ref S[2018])), N.z, ref S[2020], (J.Zn(t132, ref S[2019]) * (1d - k_448)));
}
}
if ((Lib.Random() < (J.N(dt_421) * 14d))) { _ = M_fx.spawn_19(J.M(v3_39, N.set, ref S[2021], (J.Xn(J.Get(b_447, N.pos, ref S[2022]), ref S[2023]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(J.Get(b_447, N.pos, ref S[2024]), ref S[2025]) + 1.5d), (J.Zn(J.Get(b_447, N.pos, ref S[2026]), ref S[2027]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L22, 0d, (7d + (Lib.Random() * 4d)), 0d), J.O(L23, 16767136d, 1.6d, 0.6d));
}
}
} } }
if ((J.N(J.M(self, N.floating, ref S[2029])) >= 7d)) { _ = J.Set(self, N.fiveAt, ref S[2031], J.Get(self, N.t, ref S[2030]));
}
Val near_426(Val q_449, double r_450, double dy_451) => (J.T(out Val t133, (J.T(out Val t134, q_449) ? (Val)((Lib.Hypot((J.Xn(p_425, ref S[2036]) - J.Xn(q_449, ref S[2037])), (J.Zn(p_425, ref S[2038]) - J.Zn(q_449, ref S[2039]))) < r_450)) : t134)) ? (Val)((Math.Abs((J.Yn(p_425, ref S[2042]) - J.Yn(q_449, ref S[2043]))) < dy_451)) : t133);
if (J.T(J.M(J.Get(self, N.lumbs, ref S[2044]), N.some, ref S[2045], J.F1((_63, l_452) => near_426(J.Get(l_452, N.pos, ref S[2046]), 8d, 6d))))) { _ = J.M(G_422, N.hintOnce, ref S[2047], "wool-flock", "Lumbs: they keep a step away from you, so walking behind them drives them. Fire scares them, water draws them, a gust pushes them.", 12d);
}
if ((!J.T(J.At(J.Get(S_423, N.lamps, ref S[2048]), 0d)) && J.T(near_426(J.Get(self, N.rampA, ref S[2049]), 10d, 6d)))) { _ = J.M(G_422, N.hintOnce, ref S[2050], "wool-ramp", "A ramp up to the mesa's terrace, and a fold on the top. Lumbs follow the way to a full trough.", 9d);
}
if (((!J.T(J.At(J.Get(S_423, N.lamps, ref S[2051]), 0d)) && J.T(near_426(J.Get(self, N.stepFoot, ref S[2052]), 8d, 3d))) && J.T(J.M(self, N.waiting, ref S[2053])))) { _ = J.M(G_422, N.hintOnce, ref S[2054], "wool-step", "The last step is too high for a lumb. Raise a Terra pillar under them: it carries them up.", 9d);
}
if ((!J.T(J.At(J.Get(S_423, N.lamps, ref S[2055]), 1d)) && J.T(near_426(J.Get(self, N.bowlAt, ref S[2056]), 12d, 6d)))) { _ = J.M(G_422, N.hintOnce, ref S[2057], "wool-crag", "A fold up on the crag, and a fire bowl at its foot. Hot air would float a lumb up.", 9d);
}
if ((!J.T(J.At(J.Get(S_423, N.lamps, ref S[2058]), 2d)) && J.T(near_426(J.Get(self, N.cwA, ref S[2059]), 12d, 6d)))) { _ = J.M(G_422, N.hintOnce, ref S[2060], "wool-causeway", "The causeway runs to the west islet. Wolves come from a den there, and lumbs run from wolves.", 9d);
}
return default(Val);
}
public static Val mulberry_42(double seed_453) { return Lib.Quick_dice(seed_453);
}
}
}

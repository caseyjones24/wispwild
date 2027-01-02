// Written by unity/tools/translate from src/weir.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_weir {
static readonly Site[] S = new Site[1659];
static readonly Lit L0 = new Lit(N.color, N.emissive, N.transparent, N.opacity);
static readonly Lit L1 = new Lit(N.a, N.b, N.w);
static readonly Lit L2 = new Lit(N.lo, N.b);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L4 = new Lit(N.src);
static readonly Lit L5 = new Lit(N.id, N.from, N.to, N.pts, N.q, N.want);
static readonly Lit L6 = new Lit(N.e, N.k, N.at, N.h, N.yaw);
static readonly Lit L7 = new Lit(N.e, N.a, N.b, N.y);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vy);
static readonly Lit L9 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L10 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.t);
static readonly Lit L11 = new Lit(N.dir, N.side, N.top, N.sheetR);
static readonly Lit L12 = new Lit(N.side);
static readonly Lit L13 = new Lit(N.s, N.v, N.push, N.wait, N.pf);
static readonly Lit L14 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vx, N.vy, N.vz);
static readonly Lit L15 = new Lit(N.i, N.p, N.w, N.fill);
static readonly Lit L16 = new Lit(N.color);
static readonly Lit L17 = new Lit(N.i, N.pos, N.how, N.lamp);
static readonly Lit L18 = new Lit(N.color, N.emissive, N.transparent, N.opacity, N.side);
static readonly Lit L19 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L20 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L21 = new Lit(N.x, N.y, N.z);
static readonly Lit L22 = new Lit(N.color, N.life, N.size);
public static double EASE_22;
public static double LOCK_H_23;
public static double FILL_24;
public static double DRAIN_25;
public static double FLUME_V_26;
public static double STEAM_T_27;
public static double STEAM_H_28;
public static double WHEEL_Q_29;
public static double FLOAT_Q_30;
public static double PIECE_31;
public static Val v3_32;
public static Val v4_33;
public static Val m4_34;
public static Val q4_35;
public static Val s3_36;
public static Val UP_37;
public static readonly Cls Weir_38 = new Cls("Weir");
static Arr kept302;
static Arr kept303;
static Arr kept304;
static Arr kept305;
static Arr kept306;
static Arr kept307;
static Arr kept308;
static Arr kept309;
static Arr kept310;
static Arr kept311;
static Arr kept312;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; EASE_22 = default(double); LOCK_H_23 = default(double); FILL_24 = default(double); DRAIN_25 = default(double); FLUME_V_26 = default(double); STEAM_T_27 = default(double); STEAM_H_28 = default(double); WHEEL_Q_29 = default(double); FLOAT_Q_30 = default(double); PIECE_31 = default(double); v3_32 = default(Val); v4_33 = default(Val); m4_34 = default(Val); q4_35 = default(Val); s3_36 = default(Val); UP_37 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_flora.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_quests.Init();
Main();
}
static Val Main() { Val self = default(Val);
EASE_22 = 1.4d;
LOCK_H_23 = 22d;
FILL_24 = 2.4d;
DRAIN_25 = 0.6d;
FLUME_V_26 = 13d;
STEAM_T_27 = 7d;
STEAM_H_28 = 34d;
WHEEL_Q_29 = 0.6d;
FLOAT_Q_30 = 0.45d;
PIECE_31 = 1.4d;
v3_32 = (Val)new Three.Vector3();
v4_33 = (Val)new Three.Vector3();
m4_34 = (Val)new Three.Matrix4();
q4_35 = (Val)new Three.Quaternion();
s3_36 = (Val)new Three.Vector3();
UP_37 = (Val)new Three.Vector3(0d, 1d, 0d);
Weir_38.Setup(default(Val));
Weir_38.ctor = (Fn)J.F1(Weir_38_ctor).o;
Weir_38.Method(N.edge, J.F1(Weir_38_edge));
Weir_38.Method(N.lamp, J.F3(Weir_38_lamp));
Weir_38.Method(N.buildChannels, J.F0(Weir_38_buildChannels));
Weir_38.Method(N.drawWater, J.F1(Weir_38_drawWater));
Weir_38.Method(N.dammed, J.F1(Weir_38_dammed));
Weir_38.Method(N.open, J.F1(Weir_38_open));
Weir_38.Method(N.flow, J.F1(Weir_38_flow));
Weir_38.Method(N.placeRaft, J.F1(Weir_38_placeRaft));
Weir_38.Method(N.here, J.F0(Weir_38_here));
Weir_38.Method(N.fireAt, J.F2(Weir_38_fireAt));
Weir_38.Method(N.waterAt, J.F0(Weir_38_waterAt));
Weir_38.Method(N.gust, J.F2(Weir_38_gust));
Weir_38.Method(N.targets, J.F3(Weir_38_targets));
Weir_38.Method(N.solidHit, J.F0(Weir_38_solidHit));
Weir_38.Method(N.pound, J.F0(Weir_38_pound));
Weir_38.Method(N.interact, J.F0(Weir_38_interact));
Weir_38.Method(N.lights, J.F0(Weir_38_lights));
Weir_38.Method(N.lightLamp, J.F1(Weir_38_lightLamp));
Weir_38.Method(N.restore, J.F0(Weir_38_restore));
Weir_38.Method(N.update, J.F1(Weir_38_update));
return default(Val);
}
public static Val Weir_38_ctor(Val self, Val G_40) { Val s_41 = default(Val);
Val S_43 = default(Val);
Val isl_44 = default(Val);
Val Sc_45 = default(Val);
Val lv_46 = default(Val);
Val cW_50 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_40);
s_41 = J.Get(G_40, N.scene, ref S[1]);
Val st_42 = J.Get(G_40, N.state, ref S[2]);
_ = J.Set(st_42, N.weir, ref S[4], (J.T(out Val t1, J.Get(st_42, N.weir, ref S[3])) ? t1 : (Val)J.O0()));
S_43 = J.Get(st_42, N.weir, ref S[5]);
_ = J.Set(S_43, N.lamps, ref S[7], (J.T(out Val t2, J.Get(S_43, N.lamps, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(S_43, N.troughs, ref S[9], (J.T(out Val t3, J.Get(S_43, N.troughs, ref S[8])) ? t3 : J.A(0d, 0d, 0d)));
_ = J.Set(self, N.t, ref S[10], 0d);
_ = J.Set(self, N.lamps, ref S[11], J.A());
_ = J.Set(self, N.edges, ref S[12], J.A());
_ = J.Set(self, N.nodes, ref S[13], (Val)J.O0());
_ = J.Set(self, N.pieces, ref S[14], J.A());
_ = J.Set(self, N.falls, ref S[15], J.A());
isl_44 = J.Set(self, N.isl, ref S[18], J.M(M_world.ISLANDS_128, N.find, ref S[16], J.F1((_2, i_56) => (Val)(J.Eq(J.Get(i_56, N.id, ref S[17]), (Val)("weir"))))));
Sc_45 = J.Get(isl_44, N.S, ref S[19]);
lv_46 = J.Set(self, N.lv, ref S[24], J.F1((_3, o_57) => { _ = J.Set(J.Get(o_57, N.userData, ref S[21]), N.level, ref S[22], "weir");
_ = J.M(s_41, N.add, ref S[23], o_57);
return o_57;
}));
Val L_47(double c_58, Val p4_1) { Val o_59 = J.Def(p4_1) ? p4_1 : (Val)J.O0();
return M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, c_58).Put(N.flatShading, true).Spread(o_59))); }
_ = J.Set(self, N.stoneM, ref S[25], L_47(10132112d, default(Val)));
_ = J.Set(self, N.darkM, ref S[26], L_47(4870216d, default(Val)));
_ = J.Set(self, N.woodM, ref S[27], L_47(8018490d, default(Val)));
_ = J.Set(self, N.mossM, ref S[28], L_47(5933642d, default(Val)));
_ = J.Set(self, N.waterM, ref S[29], (Val)new Three.MeshLambertMaterial(J.O(L0, 4889304d, 1194586d, true, 0.88d)));
Val D_48(Val lx_60, Val lz_61) => M_world.P_148((Val)("weir"), J.N(lx_60), J.N(lz_61), 0d);
Val H_49(Val h_62) => J.Add(J.Get(isl_44, N.cy, ref S[30]), h_62);
cW_50 = D_48(J.X(J.Get(M_world.WF_92, N.c, ref S[31]), ref S[32]), J.Z(J.Get(M_world.WF_92, N.c, ref S[33]), ref S[34]));
_ = J.Set(self, N.c, ref S[35], cW_50);
Val stair_51(double deg_63, double r_64, Val h0_65, Val h1_66) { double a_67 = ((deg_63 * Math.PI) / 180d);
double R_68 = (r_64 * J.N(Sc_45));
Val tp_69 = J.M(J.M(cW_50, N.clone, ref S[36]), N.add, ref S[37], J.M(v3_32, N.set, ref S[38], (Lib.Cos(a_67) * (R_68 - 0.6d)), 0d, (Lib.Sin(a_67) * (R_68 - 0.6d))));
Val t_70 = (Val)new Three.Vector3((-Lib.Sin(a_67)), 0d, Lib.Cos(a_67));
double len_71 = ((J.N(h1_66) - J.N(h0_65)) * 2.3d);
Val b_72 = J.M(tp_69, N.clone, ref S[39]);
_ = J.Set(b_72, N.y, ref S[40], H_49(h1_66));
Val lo_73 = J.M(J.M(J.M(cW_50, N.clone, ref S[41]), N.add, ref S[42], J.M(v3_32, N.set, ref S[43], (Lib.Cos(a_67) * (R_68 + 1.6d)), 0d, (Lib.Sin(a_67) * (R_68 + 1.6d)))), N.addScaledVector, ref S[44], t_70, len_71);
_ = J.Set(lo_73, N.y, ref S[45], H_49(h0_65));
_ = J.M(M_world.ramps_156, N.push, ref S[46], J.O(L1, lo_73, b_72, 1.6d));
Val d_74 = J.M(J.M(b_72, N.clone, ref S[47]), N.sub, ref S[48], lo_73);
double n_75 = Math.Ceiling((J.N(J.M(d_74, N.length, ref S[49])) / 1.1d));
{ double k_76 = 0d;
for (; (k_76 < n_75); k_76++) { { Val p_77 = J.M(J.M(lo_73, N.clone, ref S[50]), N.addScaledVector, ref S[51], d_74, ((k_76 + 0.5d) / n_75));
Val m_78 = J.C(lv_46, (Val)new Three.Mesh((Val)new Three.BoxGeometry(3.2d, 0.5d, 1.1d), J.Get(self, N.stoneM, ref S[52])));
_ = J.M(J.M(J.Get(m_78, N.position, ref S[53]), N.copy, ref S[54], p_77), N.setY, ref S[55], (J.Yn(p_77, ref S[56]) - 0.25d));
_ = J.Set(J.Get(m_78, N.rotation, ref S[60]), N.y, ref S[61], Lib.Atan2(J.Xn(d_74, ref S[58]), J.Zn(d_74, ref S[59])));
_ = J.Set(m_78, N.receiveShadow, ref S[62], true);
} } }
return J.O(L2, lo_73, b_72);
}
_ = J.Set(self, N.stairs, ref S[74], J.A(stair_51(110d, J.Gn(J.Get(M_world.WF_92, N.t1, ref S[63]), N.r, ref S[64]), J.Get(M_world.WF_92, N.@base, ref S[65]), J.Get(J.Get(M_world.WF_92, N.t1, ref S[66]), N.h, ref S[67])), stair_51(55d, J.Gn(J.Get(M_world.WF_92, N.sum, ref S[68]), N.r, ref S[69]), J.Get(J.Get(M_world.WF_92, N.t1, ref S[70]), N.h, ref S[71]), J.Get(J.Get(M_world.WF_92, N.sum, ref S[72]), N.h, ref S[73]))));
double segD_52(double px_79, double pz_80, Val a_81, Val b_82) { double dx_83 = (J.Xn(b_82, ref S[75]) - J.Xn(a_81, ref S[76]));
double dz_84 = (J.Zn(b_82, ref S[77]) - J.Zn(a_81, ref S[78]));
double t_85 = Lib.Max(0d, Lib.Min(1d, ((((px_79 - J.Xn(a_81, ref S[79])) * dx_83) + ((pz_80 - J.Zn(a_81, ref S[80])) * dz_84)) / ((dx_83 * dx_83) + (dz_84 * dz_84)))));
return Lib.Hypot(((px_79 - J.Xn(a_81, ref S[81])) - (dx_83 * t_85)), ((pz_80 - J.Zn(a_81, ref S[82])) - (dz_84 * t_85)));
}
{ Arr t6 = J.It(J.A(J.A(J.Get(J.Get(M_world.WF_92, N.t1, ref S[83]), N.r, ref S[84]), J.Get(J.Get(M_world.WF_92, N.t1, ref S[85]), N.h, ref S[86])), J.A(J.Get(J.Get(M_world.WF_92, N.sum, ref S[87]), N.r, ref S[88]), J.Get(J.Get(M_world.WF_92, N.sum, ref S[89]), N.h, ref S[90])))); for (int it6 = 0; it6 < t6.n; it6++) { Val r_86 = J.At(t6.a[it6], 0d);
Val h_87 = J.At(t6.a[it6], 1d);
{ double R_88 = (J.N(J.Add(r_86, (Val)(0.45d))) * J.N(Sc_45));
double n_89 = Math.Ceiling(((R_88 * 6.283d) / 1.5d));
{ double k_90 = 0d;
for (; (k_90 < n_89); k_90++) { { double x_92 = default(double);
double z_93 = default(double);
double a_91 = ((k_90 / n_89) * 6.283d);
x_92 = (J.Xn(cW_50, ref S[91]) + (Lib.Cos(a_91) * R_88));
z_93 = (J.Zn(cW_50, ref S[92]) + (Lib.Sin(a_91) * R_88));
if (J.T(J.M(J.Get(self, N.stairs, ref S[93]), N.some, ref S[94], J.F1((_9, st_94) => (Val)((segD_52(x_92, z_93, J.Get(st_94, N.lo, ref S[97]), J.Get(st_94, N.b, ref S[98])) < 2.6d)))))) { continue;
}
_ = J.M(M_world.colliders_155, N.push, ref S[99], J.O(L3, x_92, z_93, 1.1d, (J.N(H_49(h_87)) - 0.3d)));
} } }
} } }
_ = J.Set(self, N.spring, ref S[100], D_48((Val)(0d), (Val)((-4d))));
_ = J.Set(J.Get(self, N.spring, ref S[104]), N.y, ref S[105], H_49(J.Get(J.Get(M_world.WF_92, N.sum, ref S[102]), N.h, ref S[103])));
Val node_53(string id_95, double lx_96, double lz_97, Val p10_3) { Val o_98 = J.Def(p10_3) ? p10_3 : (Val)J.O0();
Val p_99 = D_48((Val)(lx_96), (Val)(lz_97));
_ = J.SetK(J.Get(self, N.nodes, ref S[107]), id_95, (Val)J.O0().Put(N.id, id_95).Put(N.p, p_99).Put(N.@out, J.A()).Put(N.inn, J.A()).Put(N.q, 0d).Spread(o_98));
return J.GetK(J.Get(self, N.nodes, ref S[108]), id_95);
}
_ = node_53("spring", 0d, (-4d), J.O(L4, 1d));
_ = node_53("lock", 14.4d, (-4d), default(Val));
_ = node_53("n1", 0d, (-17.5d), default(Val));
_ = node_53("wheel", 6d, (-38.6d), default(Val));
_ = node_53("pond", (-1d), (-27.5d), default(Val));
_ = node_53("flume", (-7.6d), (-4d), default(Val));
_ = node_53("j2", 4.4d, 28.5d, default(Val));
_ = node_53("tr0", 0.4d, 32.6d, default(Val));
_ = node_53("tr1", 4.4d, 33.4d, default(Val));
_ = node_53("tr2", 8.4d, 32.6d, default(Val));
Val edge_54(string id_100, string from_101, string to_102) { Val e_103 = J.O(L5, id_100, J.GetK(J.Get(self, N.nodes, ref S[109]), from_101), J.GetK(J.Get(self, N.nodes, ref S[110]), to_102), J.M(J.GetK(J.Get(M_world.WF_92, N.ch, ref S[111]), id_100), N.map, ref S[112], J.F1((_12, p12_0) => { Val x_104 = J.At(p12_0, 0d);
Val z_105 = J.At(p12_0, 1d);
return D_48(x_104, z_105); })), 0d, 0d);
_ = J.M(J.Get(J.Get(e_103, N.from, ref S[113]), N.@out, ref S[114]), N.push, ref S[115], e_103);
_ = J.M(J.Get(J.Get(e_103, N.to, ref S[116]), N.inn, ref S[117]), N.push, ref S[118], e_103);
_ = J.M(J.Get(self, N.edges, ref S[119]), N.push, ref S[120], e_103);
return e_103;
}
_ = edge_54("e", "spring", "lock");
_ = edge_54("n", "spring", "n1");
_ = edge_54("w", "spring", "flume");
_ = edge_54("s", "spring", "j2");
_ = edge_54("nw", "n1", "wheel");
_ = edge_54("ns", "n1", "pond");
_ = edge_54("t0", "j2", "tr0");
_ = edge_54("t1", "j2", "tr1");
_ = edge_54("t2", "j2", "tr2");
{ Arr t9 = J.It(J.Get(self, N.edges, ref S[121])); for (int it9 = 0; it9 < t9.n; it9++) { Val e_106 = t9.a[it9];
{ _ = J.Set(e_106, N.pieces, ref S[122], J.A());
Val prev_107 = Val.Null;
{ double k_111 = 0d;
for (; (k_111 < (J.Len(J.Get(e_106, N.pts, ref S[124])) - 1d)); k_111++) { { Val a_112 = J.At(J.Get(e_106, N.pts, ref S[125]), k_111);
Val b_113 = J.At(J.Get(e_106, N.pts, ref S[126]), (k_111 + 1d));
double L2_114 = Lib.Hypot((J.Xn(b_113, ref S[127]) - J.Xn(a_112, ref S[128])), (J.Zn(b_113, ref S[129]) - J.Zn(a_112, ref S[130])));
double n_115 = Lib.Max(1d, Lib.Round((L2_114 / PIECE_31)));
{ double i_116 = 0d;
for (; (i_116 < n_115); i_116++) { { Val p0_117 = J.M(J.M(v3_32, N.set, ref S[131], (J.Xn(a_112, ref S[132]) + (((J.Xn(b_113, ref S[133]) - J.Xn(a_112, ref S[134])) * i_116) / n_115)), 0d, (J.Zn(a_112, ref S[135]) + (((J.Zn(b_113, ref S[136]) - J.Zn(a_112, ref S[137])) * i_116) / n_115))), N.clone, ref S[138]);
Val p1_118 = (Val)new Three.Vector3((J.Xn(a_112, ref S[139]) + (((J.Xn(b_113, ref S[140]) - J.Xn(a_112, ref S[141])) * (i_116 + 1d)) / n_115)), 0d, (J.Zn(a_112, ref S[142]) + (((J.Zn(b_113, ref S[143]) - J.Zn(a_112, ref S[144])) * (i_116 + 1d)) / n_115)));
_ = J.Set(p0_117, N.y, ref S[148], M_world.groundAt_145(J.Xn(p0_117, ref S[145]), J.Zn(p0_117, ref S[146]), (J.Gn(isl_44, N.cy, ref S[147]) + 30d)));
_ = J.Set(p1_118, N.y, ref S[152], M_world.groundAt_145(J.Xn(p1_118, ref S[149]), J.Zn(p1_118, ref S[150]), (J.Gn(isl_44, N.cy, ref S[151]) + 30d)));
Val y0_119 = (J.NN(out Val t10, prev_107) ? t10 : J.Y(p0_117, ref S[153]));
if (((J.N(y0_119) - J.Yn(p1_118, ref S[155])) > 1.2d)) { Val last_121 = J.At(J.Get(self, N.falls, ref S[156]), (J.Len(J.Get(self, N.falls, ref S[157])) - 1d));
if (((J.T(last_121) && J.Eq(J.Get(last_121, N.e, ref S[158]), e_106)) && J.Eq(J.Get(last_121, N.k, ref S[159]), (Val)((J.Len(J.Get(e_106, N.pieces, ref S[160])) - 1d))))) { _ = J.Set(last_121, N.h, ref S[164], (J.Yn(J.Get(last_121, N.at, ref S[161]), ref S[162]) - J.Yn(p1_118, ref S[163])));
_ = J.Set(last_121, N.k, ref S[166], J.Len(J.Get(e_106, N.pieces, ref S[165])));
} else { _ = J.M(J.Get(self, N.falls, ref S[167]), N.push, ref S[168], J.O(L6, e_106, J.Len(J.Get(e_106, N.pieces, ref S[169])), J.M(J.M(p0_117, N.clone, ref S[170]), N.setY, ref S[171], y0_119), (J.N(y0_119) - J.Yn(p1_118, ref S[172])), Lib.Atan2((J.Xn(b_113, ref S[173]) - J.Xn(a_112, ref S[174])), (J.Zn(b_113, ref S[175]) - J.Zn(a_112, ref S[176])))));
}
}
Val pc_120 = J.O(L7, e_106, J.M(J.M(p0_117, N.clone, ref S[177]), N.setY, ref S[178], J.Y(p1_118, ref S[179])), J.M(p1_118, N.clone, ref S[180]), Lib.Min(J.N(y0_119), J.Yn(p1_118, ref S[181])));
if (((J.N(y0_119) - J.Yn(p1_118, ref S[183])) > 1.2d)) { _ = J.Set(J.Get(pc_120, N.a, ref S[186]), N.y, ref S[187], J.Y(p1_118, ref S[185]));
}
_ = J.M(J.Get(e_106, N.pieces, ref S[188]), N.push, ref S[189], pc_120);
_ = J.M(J.Get(self, N.pieces, ref S[190]), N.push, ref S[191], pc_120);
_ = (prev_107 = J.Y(p1_118, ref S[192]));
} } }
} } }
Val a_108 = J.At(J.Get(e_106, N.pts, ref S[193]), 0d);
Val b_109 = J.At(J.Get(e_106, N.pts, ref S[194]), 1d);
Val d_110 = J.M(J.M(v3_32, N.set, ref S[195], (J.Xn(b_109, ref S[196]) - J.Xn(a_108, ref S[197])), 0d, (J.Zn(b_109, ref S[198]) - J.Zn(a_108, ref S[199]))), N.normalize, ref S[200]);
_ = J.Set(e_106, N.dam, ref S[205], J.M(J.M(a_108, N.clone, ref S[201]), N.addScaledVector, ref S[202], d_110, (J.Eq(J.Get(J.Get(e_106, N.from, ref S[203]), N.id, ref S[204]), (Val)("spring")) ? 1.6d : 1.2d)));
_ = J.Set(J.Get(e_106, N.dam, ref S[212]), N.y, ref S[213], M_world.groundAt_145(J.Xn(J.Get(e_106, N.dam, ref S[207]), ref S[208]), J.Zn(J.Get(e_106, N.dam, ref S[209]), ref S[210]), (J.Gn(isl_44, N.cy, ref S[211]) + 30d)));
} } }
_ = J.M(self, N.buildChannels, ref S[214]);
{ Val g_122 = J.C(lv_46, (Val)new Three.Group());
_ = J.M(J.Get(g_122, N.position, ref S[215]), N.copy, ref S[216], J.Get(self, N.spring, ref S[217]));
Val rim_123 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.5d, 0.35d, 6d, 16d), J.Get(self, N.stoneM, ref S[218]));
_ = J.Set(J.Get(rim_123, N.rotation, ref S[220]), N.x, ref S[221], (Math.PI / 2d));
_ = J.Set(J.Get(rim_123, N.position, ref S[223]), N.y, ref S[224], 0.3d);
_ = J.M(g_122, N.add, ref S[225], rim_123);
Val pool_124 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.4d, 16d), J.Get(self, N.waterM, ref S[226]));
_ = J.Set(J.Get(pool_124, N.rotation, ref S[228]), N.x, ref S[229], ((-Math.PI) / 2d));
_ = J.Set(J.Get(pool_124, N.position, ref S[231]), N.y, ref S[232], 0.32d);
_ = J.M(g_122, N.add, ref S[233], pool_124);
Val glow_125 = M_fx.glowSprite_24((Val)(10148095d), 2d, 0.6d);
_ = J.Set(J.Get(glow_125, N.position, ref S[235]), N.y, ref S[236], 0.8d);
_ = J.M(g_122, N.add, ref S[237], glow_125);
_ = J.M(M_world.colliders_155, N.push, ref S[238], J.O(L3, J.X(J.Get(self, N.spring, ref S[239]), ref S[240]), J.Z(J.Get(self, N.spring, ref S[241]), ref S[242]), 1.6d, (J.Yn(J.Get(self, N.spring, ref S[243]), ref S[244]) + 0.55d)));
}
{ Val e_126 = J.M(self, N.edge, ref S[245], "w");
Val p_127 = J.M(J.M(J.At(J.Get(e_126, N.pts, ref S[246]), 0d), N.clone, ref S[247]), N.lerp, ref S[248], J.At(J.Get(e_126, N.pts, ref S[249]), 1d), 0.42d);
_ = J.Set(p_127, N.y, ref S[253], M_world.groundAt_145(J.Xn(p_127, ref S[250]), J.Zn(p_127, ref S[251]), (J.Gn(isl_44, N.cy, ref S[252]) + 30d)));
Val g_128 = J.C(lv_46, (Val)new Three.Group());
_ = J.M(J.Get(g_128, N.position, ref S[254]), N.copy, ref S[255], p_127);
_ = J.Set(self, N.gateAt, ref S[256], p_127);
{ Arr t18 = (kept302 ??= J.It(J.A((-1d), 1d))); for (int it18 = 0; it18 < t18.n; it18++) { Val sd_131 = t18.a[it18];
{ Val post_132 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.35d, 2.2d, 0.35d), J.Get(self, N.woodM, ref S[257]));
_ = J.M(J.Get(post_132, N.position, ref S[258]), N.set, ref S[259], 0d, 1.1d, (J.N(sd_131) * 1.1d));
_ = J.M(g_128, N.add, ref S[260], post_132);
} } }
Val hinge_129 = (Val)new Three.Group();
_ = J.M(J.Get(hinge_129, N.position, ref S[261]), N.set, ref S[262], 0d, 0d, (-1d));
_ = J.M(g_128, N.add, ref S[263], hinge_129);
Val leaf_130 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.22d, 1.5d, 2d), J.Get(self, N.woodM, ref S[264]));
_ = J.M(J.Get(leaf_130, N.position, ref S[265]), N.set, ref S[266], 0d, 0.8d, 1d);
_ = J.M(hinge_129, N.add, ref S[267], leaf_130);
{ Arr t19 = (kept303 ??= J.It(J.A(0.4d, 1.2d))); for (int it19 = 0; it19 < t19.n; it19++) { Val y_133 = t19.a[it19];
{ Val band_134 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.26d, 0.14d, 2.04d), J.Get(self, N.darkM, ref S[268]));
_ = J.M(J.Get(band_134, N.position, ref S[269]), N.set, ref S[270], 0d, y_133, 1d);
_ = J.M(hinge_129, N.add, ref S[271], band_134);
} } }
_ = J.Set(self, N.gateLeaf, ref S[272], hinge_129);
_ = J.Set(self, N.gateA, ref S[274], (J.T(J.Get(S_43, N.gate, ref S[273])) ? 1d : 0d));
}
{ Val lc_135 = J.Set(self, N.lockC, ref S[275], D_48((Val)(16.4d), (Val)((-4d))));
_ = J.Set(lc_135, N.y, ref S[278], H_49(J.Get(J.Get(M_world.WF_92, N.t1, ref S[276]), N.h, ref S[277])));
double R_136 = 3.4d;
double top_137 = ((J.Yn(lc_135, ref S[279]) + LOCK_H_23) + 0.3d);
Val g_138 = J.C(lv_46, (Val)new Three.Group());
_ = J.M(J.Get(g_138, N.position, ref S[280]), N.copy, ref S[281], lc_135);
_ = J.Set(self, N.lockTop, ref S[282], top_137);
double n_139 = 14d;
{ double k_146 = 0d;
for (; (k_146 < n_139); k_146++) { { double a_147 = (((k_146 / n_139) * Math.PI) * 2d);
if ((Math.Abs((a_147 - (Math.PI / 2d))) < 0.3d)) { continue;
}
double x_148 = (Lib.Cos(a_147) * R_136);
double z_149 = (Lib.Sin(a_147) * R_136);
Val col_150 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.7d, (LOCK_H_23 + 1d), 0.8d), J.Get(self, N.stoneM, ref S[283]));
_ = J.M(J.Get(col_150, N.position, ref S[284]), N.set, ref S[285], x_148, ((LOCK_H_23 + 1d) / 2d), z_149);
_ = J.Set(J.Get(col_150, N.rotation, ref S[287]), N.y, ref S[288], ((-a_147) + (Math.PI / 2d)));
_ = J.Set(col_150, N.castShadow, ref S[289], true);
_ = J.M(g_138, N.add, ref S[290], col_150);
_ = J.M(M_world.colliders_155, N.push, ref S[291], J.O(L3, (J.Xn(lc_135, ref S[292]) + x_148), (J.Zn(lc_135, ref S[293]) + z_149), 0.85d, (top_137 - 0.3d)));
} } }
Val lintel_140 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.2d, 1d, 1d), J.Get(self, N.darkM, ref S[294]));
_ = J.M(J.Get(lintel_140, N.position, ref S[295]), N.set, ref S[296], 0d, 3.2d, R_136);
_ = J.M(g_138, N.add, ref S[297], lintel_140);
_ = J.Set(self, N.lockWater, ref S[299], (Val)new Three.Mesh((Val)new Three.CylinderGeometry((R_136 - 0.5d), (R_136 - 0.5d), 1d, 18d), J.Get(self, N.waterM, ref S[298])));
_ = J.Set(J.Get(J.Get(self, N.lockWater, ref S[302]), N.position, ref S[303]), N.y, ref S[304], 0.05d);
_ = J.M(g_138, N.add, ref S[305], J.Get(self, N.lockWater, ref S[306]));
Val fl_141 = (Val)new Three.Group();
_ = J.M(g_138, N.add, ref S[307], fl_141);
Val deck_142 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(2.3d, 2.3d, 0.5d, 12d), J.Get(self, N.woodM, ref S[308]));
_ = J.M(fl_141, N.add, ref S[309], deck_142);
{ Arr t22 = (kept304 ??= J.It(J.A((-1d), 1d))); for (int it22 = 0; it22 < t22.n; it22++) { Val sd_151 = t22.a[it22];
{ Val log_152 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.3d, 0.3d, 4.4d, 6d), L_47(5914664d, default(Val)));
_ = J.Set(J.Get(log_152, N.rotation, ref S[311]), N.z, ref S[312], (Math.PI / 2d));
_ = J.M(J.Get(log_152, N.position, ref S[313]), N.set, ref S[314], 0d, (-0.35d), (J.N(sd_151) * 1.1d));
_ = J.M(fl_141, N.add, ref S[315], log_152);
} } }
_ = J.Set(self, N.@float, ref S[316], fl_141);
_ = J.Set(self, N.floatPf, ref S[321], J.O(L8, J.X(lc_135, ref S[317]), J.Z(lc_135, ref S[318]), 2.3d, (J.Yn(lc_135, ref S[319]) + 0.3d), (J.Yn(lc_135, ref S[320]) - 0.15d), true, 0d));
_ = J.M(J.Get(G_40, N.platforms, ref S[322]), N.push, ref S[323], J.Get(self, N.floatPf, ref S[324]));
_ = J.Set(self, N.lockLevel, ref S[325], 0d);
Val bp_143 = J.M(J.M(lc_135, N.clone, ref S[326]), N.add, ref S[327], J.M(v3_32, N.set, ref S[328], (R_136 + 1.7d), 0d, 0d));
_ = J.Set(bp_143, N.y, ref S[329], top_137);
Val bal_144 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(2.6d, 2d, 0.6d, 12d), J.Get(self, N.stoneM, ref S[330]));
_ = J.M(J.M(J.Get(bal_144, N.position, ref S[331]), N.copy, ref S[332], bp_143), N.setY, ref S[333], (top_137 - 0.3d));
_ = J.C(lv_46, bal_144);
_ = J.M(J.Get(G_40, N.platforms, ref S[334]), N.push, ref S[335], J.O(L9, J.X(bp_143, ref S[336]), J.Z(bp_143, ref S[337]), 2.6d, top_137, (top_137 - 0.5d), true));
Val ring_145 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((R_136 + 0.9d), (R_136 + 0.9d), 0.5d, 18d, 1d, true), J.Get(self, N.stoneM, ref S[338]));
_ = J.M(J.Get(ring_145, N.position, ref S[339]), N.set, ref S[340], 0d, (LOCK_H_23 + 1.25d), 0d);
_ = J.M(g_138, N.add, ref S[341], ring_145);
_ = J.M(self, N.lamp, ref S[342], 0d, J.M(J.M(bp_143, N.clone, ref S[343]), N.add, ref S[344], J.M(v3_32, N.set, ref S[345], 0.8d, 0d, 0d)), "lock");
}
{ Val wn_153 = J.Get(J.Get(J.Get(self, N.nodes, ref S[346]), N.wheel, ref S[347]), N.p, ref S[348]);
Val g_154 = J.C(lv_46, (Val)new Three.Group());
_ = J.M(J.Get(g_154, N.position, ref S[349]), N.copy, ref S[350], wn_153);
_ = J.Set(J.Get(g_154, N.position, ref S[355]), N.y, ref S[356], M_world.groundAt_145(J.Xn(wn_153, ref S[352]), J.Zn(wn_153, ref S[353]), (J.Gn(isl_44, N.cy, ref S[354]) + 20d)));
_ = J.Set(self, N.wheelG, ref S[357], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.wheelG, ref S[358]), N.position, ref S[359]), N.set, ref S[360], (-2.2d), 3.2d, 0d);
_ = J.M(g_154, N.add, ref S[361], J.Get(self, N.wheelG, ref S[362]));
Val rim_155 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(3d, 0.25d, 5d, 20d), J.Get(self, N.woodM, ref S[363]));
_ = J.Set(J.Get(rim_155, N.rotation, ref S[365]), N.y, ref S[366], (Math.PI / 2d));
_ = J.M(J.Get(self, N.wheelG, ref S[367]), N.add, ref S[368], rim_155);
{ double k_166 = 0d;
for (; (k_166 < 10d); k_166++) { { double a_167 = (((k_166 / 10d) * Math.PI) * 2d);
Val pad_168 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.4d, 0.15d, 1.1d), J.Get(self, N.woodM, ref S[369]));
_ = J.M(J.Get(pad_168, N.position, ref S[370]), N.set, ref S[371], 0d, (Lib.Cos(a_167) * 3d), (Lib.Sin(a_167) * 3d));
_ = J.Set(J.Get(pad_168, N.rotation, ref S[373]), N.x, ref S[374], (-a_167));
_ = J.M(J.Get(self, N.wheelG, ref S[375]), N.add, ref S[376], pad_168);
Val spoke_169 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.15d, 3d, 0.15d), J.Get(self, N.woodM, ref S[377]));
_ = J.M(J.Get(spoke_169, N.position, ref S[378]), N.set, ref S[379], 0d, (Lib.Cos(a_167) * 1.5d), (Lib.Sin(a_167) * 1.5d));
_ = J.Set(J.Get(spoke_169, N.rotation, ref S[381]), N.x, ref S[382], (-a_167));
_ = J.M(J.Get(self, N.wheelG, ref S[383]), N.add, ref S[384], spoke_169);
} } }
{ Arr t28 = (kept305 ??= J.It(J.A((-1d), 1d))); for (int it28 = 0; it28 < t28.n; it28++) { Val sd_170 = t28.a[it28];
{ Val post_171 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.5d, 3.6d, 0.5d), J.Get(self, N.darkM, ref S[385]));
_ = J.M(J.Get(post_171, N.position, ref S[386]), N.set, ref S[387], ((-2.2d) + (J.N(sd_170) * 1d)), 1.8d, 0d);
_ = J.M(g_154, N.add, ref S[388], post_171);
} } }
_ = J.M(M_world.colliders_155, N.push, ref S[389], J.O(L3, (J.Xn(wn_153, ref S[390]) - 2.2d), J.Z(wn_153, ref S[391]), 1.6d, (J.Yn(J.Get(g_154, N.position, ref S[392]), ref S[393]) + 6.2d)));
_ = J.Set(self, N.wheelA, ref S[394], 0d);
Val ni_156 = J.M(M_world.ISLANDS_128, N.find, ref S[395], J.F1((_13, i_172) => (Val)(J.Eq(J.Get(i_172, N.id, ref S[396]), (Val)("weirN")))));
Val stack_157 = J.Set(self, N.nStack, ref S[399], (Val)new Three.Vector3(J.Get(ni_156, N.cx, ref S[397]), 0d, J.Get(ni_156, N.cz, ref S[398])));
_ = J.Set(stack_157, N.y, ref S[403], M_world.groundAt_145(J.Xn(stack_157, ref S[400]), J.Zn(stack_157, ref S[401]), (J.Gn(ni_156, N.cy, ref S[402]) + 10d)));
double hx_158 = (J.Xn(wn_153, ref S[404]) + 1.2d);
double hz_159 = J.Zn(wn_153, ref S[405]);
double hy_160 = 0d;
{ double z_173 = J.Zn(wn_153, ref S[406]);
for (; (z_173 > (J.Zn(wn_153, ref S[408]) - 30d)); _ = (z_173 = (z_173 - 0.25d))) { { double y_174 = M_world.groundAt_145(hx_158, z_173, (J.Gn(isl_44, N.cy, ref S[409]) + 10d));
if ((y_174 == (-double.PositiveInfinity))) { break;
}
_ = (hz_159 = z_173);
_ = (hy_160 = y_174);
} } }
_ = J.Set(self, N.hinge, ref S[410], (Val)new Three.Vector3(hx_158, hy_160, (hz_159 + 0.6d)));
Val ez_161 = J.Get(ni_156, N.cz, ref S[411]);
{ Val z_175 = J.Get(ni_156, N.cz, ref S[412]);
for (; J.Lt(z_175, J.Add(J.Get(ni_156, N.cz, ref S[414]), (Val)(20d))); _ = (z_175 = J.Add(z_175, (Val)(0.25d)))) { { if ((M_world.groundAt_145(hx_158, J.N(z_175), (J.Gn(ni_156, N.cy, ref S[415]) + 10d)) == (-double.PositiveInfinity))) { break;
}
_ = (ez_161 = z_175);
} } }
_ = J.Set(self, N.bridgeEnd, ref S[417], (Val)new Three.Vector3(hx_158, M_world.groundAt_145(hx_158, (J.N(ez_161) - 0.8d), (J.Gn(ni_156, N.cy, ref S[416]) + 10d)), (J.N(ez_161) - 0.8d)));
double len_162 = (J.Zn(J.Get(self, N.hinge, ref S[418]), ref S[419]) - J.Zn(J.Get(self, N.bridgeEnd, ref S[420]), ref S[421]));
Val br_163 = J.C(lv_46, (Val)new Three.Group());
_ = J.M(J.Get(br_163, N.position, ref S[422]), N.copy, ref S[423], J.Get(self, N.hinge, ref S[424]));
_ = J.Set(self, N.bridgeG, ref S[425], br_163);
_ = J.Set(self, N.bridgeLen, ref S[426], len_162);
Val plank_164 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(3d, 0.35d, len_162), J.Get(self, N.woodM, ref S[427]));
_ = J.M(J.Get(plank_164, N.position, ref S[428]), N.set, ref S[429], 0d, (-0.17d), ((-len_162) / 2d));
_ = J.M(br_163, N.add, ref S[430], plank_164);
{ double k_176 = 0d;
for (; (k_176 < len_162); _ = (k_176 += 3d)) { { { Arr t29 = (kept306 ??= J.It(J.A((-1d), 1d))); for (int it29 = 0; it29 < t29.n; it29++) { Val sd_177 = t29.a[it29];
{ Val rail_178 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.12d, 1d, 0.12d), J.Get(self, N.darkM, ref S[431]));
_ = J.M(J.Get(rail_178, N.position, ref S[432]), N.set, ref S[433], (J.N(sd_177) * 1.4d), 0.5d, ((-k_176) - 1d));
_ = J.M(br_163, N.add, ref S[434], rail_178);
} } }
} } }
_ = J.Set(self, N.bridgePfs, ref S[435], J.A());
double n_165 = Math.Ceiling((len_162 / 2.6d));
{ double k_179 = 0d;
for (; (k_179 < n_165); k_179++) { { double t_180 = ((k_179 + 0.5d) / n_165);
Val pf_181 = J.O(L10, hx_158, (J.Zn(J.Get(self, N.hinge, ref S[436]), ref S[437]) - (len_162 * t_180)), 1.55d, (-1000000000d), (-1000000000d), false, t_180);
_ = J.M(J.Get(G_40, N.platforms, ref S[438]), N.push, ref S[439], pf_181);
_ = J.M(J.Get(self, N.bridgePfs, ref S[440]), N.push, ref S[441], pf_181);
} } }
_ = J.Set(self, N.bridgeA, ref S[442], 0d);
_ = J.M(self, N.lamp, ref S[443], 1d, J.M(J.M(stack_157, N.clone, ref S[444]), N.add, ref S[445], J.M(v3_32, N.set, ref S[446], 0d, 0d, (-2.2d))), "stack");
_ = J.Set(self, N.chain, ref S[448], J.C(lv_46, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.07d, 0.07d, 1d, 4d), J.Get(self, N.darkM, ref S[447]))));
}
{ Val f_182 = J.M(J.Get(self, N.falls, ref S[449]), N.find, ref S[450], J.F1((_14, q_194) => (Val)(J.Eq(J.Get(J.Get(q_194, N.e, ref S[451]), N.id, ref S[452]), (Val)("ns")))));
Val dir_183 = (Val)new Three.Vector3(Lib.Sin(J.Gn(f_182, N.yaw, ref S[453])), 0d, Lib.Cos(J.Gn(f_182, N.yaw, ref S[454])));
Val side_184 = (Val)new Three.Vector3(J.Z(dir_183, ref S[455]), 0d, (-J.Xn(dir_183, ref S[456])));
double r0_185 = Lib.Hypot((J.Xn(J.Get(f_182, N.at, ref S[457]), ref S[458]) - J.Xn(cW_50, ref S[459])), (J.Zn(J.Get(f_182, N.at, ref S[460]), ref S[461]) - J.Zn(cW_50, ref S[462])));
Val top_186 = J.M(J.Get(f_182, N.at, ref S[463]), N.clone, ref S[464]);
double OUT_187 = 36.6d;
_ = J.M(J.Get(f_182, N.at, ref S[465]), N.addScaledVector, ref S[466], dir_183, (OUT_187 - r0_185));
_ = J.Set(self, N.spill, ref S[467], J.O(L11, dir_183, side_184, top_186, OUT_187));
Val sp_188 = J.C(lv_46, (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.9d, 0.4d, ((OUT_187 - r0_185) + 0.6d)), J.Get(self, N.stoneM, ref S[468])));
_ = J.M(J.M(J.M(J.Get(sp_188, N.position, ref S[469]), N.copy, ref S[470], top_186), N.addScaledVector, ref S[471], dir_183, ((OUT_187 - r0_185) / 2d)), N.setY, ref S[472], (J.Yn(top_186, ref S[473]) - 0.15d));
_ = J.Set(J.Get(sp_188, N.rotation, ref S[476]), N.y, ref S[477], J.Get(f_182, N.yaw, ref S[475]));
{ Arr t31 = (kept307 ??= J.It(J.A((-1d), 1d))); for (int it31 = 0; it31 < t31.n; it31++) { Val sd_195 = t31.a[it31];
{ Val w_196 = J.C(lv_46, (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.25d, 0.5d, ((OUT_187 - r0_185) + 0.6d)), J.Get(self, N.stoneM, ref S[478])));
_ = J.M(J.M(J.M(J.Get(w_196, N.position, ref S[479]), N.copy, ref S[480], J.Get(sp_188, N.position, ref S[481])), N.addScaledVector, ref S[482], side_184, (J.N(sd_195) * 0.85d)), N.setY, ref S[483], (J.Yn(top_186, ref S[484]) + 0.2d));
_ = J.Set(J.Get(w_196, N.rotation, ref S[487]), N.y, ref S[488], J.Get(f_182, N.yaw, ref S[486]));
} } }
Val bp_189 = J.M(J.M(top_186, N.clone, ref S[489]), N.addScaledVector, ref S[490], dir_183, (34.3d - r0_185));
_ = J.Set(bp_189, N.y, ref S[494], M_world.groundAt_145(J.Xn(bp_189, ref S[491]), J.Zn(bp_189, ref S[492]), (J.Gn(isl_44, N.cy, ref S[493]) + 4d)));
_ = J.Set(self, N.behind, ref S[495], bp_189);
{ Arr t33 = (kept308 ??= J.It(J.A((-1d), 1d))); for (int it33 = 0; it33 < t33.n; it33++) { Val sd_197 = t33.a[it33];
{ Val rp_198 = J.M(J.M(J.M(top_186, N.clone, ref S[496]), N.addScaledVector, ref S[497], dir_183, (35.4d - r0_185)), N.addScaledVector, ref S[498], side_184, (J.N(sd_197) * 2.9d));
_ = J.Set(rp_198, N.y, ref S[502], M_world.groundAt_145(J.Xn(rp_198, ref S[499]), J.Zn(rp_198, ref S[500]), (J.Gn(isl_44, N.cy, ref S[501]) + 4d)));
Val rk_199 = J.C(lv_46, (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(1.5d, 0d), J.Get(self, N.stoneM, ref S[503])));
_ = J.M(J.M(J.Get(rk_199, N.position, ref S[504]), N.copy, ref S[505], rp_198), N.setY, ref S[506], (J.Yn(rp_198, ref S[507]) + 1.2d));
_ = J.M(J.Get(rk_199, N.scale, ref S[508]), N.set, ref S[509], 1d, 1.9d, 1.3d);
_ = J.M(M_world.colliders_155, N.push, ref S[510], J.O(L3, J.X(rp_198, ref S[511]), J.Z(rp_198, ref S[512]), 1.4d, (J.Yn(rp_198, ref S[513]) + 3.6d)));
} } }
Val Q_190 = J.Get(G_40, N.quests, ref S[514]);
_ = J.Set(self, N.blossomAt, ref S[518], J.M(J.M(bp_189, N.clone, ref S[515]), N.setY, ref S[516], (J.Yn(bp_189, ref S[517]) + 1.2d)));
_ = J.SetK(J.Get(Q_190, N.blossoms, ref S[521]), "weir-falls", J.New((Val)M_quests.Blossom_17, "weir-falls", "weir", J.Get(self, N.blossomAt, ref S[520]), s_41));
_ = J.M(J.GetK(J.Get(Q_190, N.blossoms, ref S[522]), "weir-falls"), N.show, ref S[523], true);
_ = J.Set(Q_190, N.all, ref S[525], Lib.Object_values(J.Get(Q_190, N.blossoms, ref S[524])));
_ = J.Set(self, N.fallsAt, ref S[530], J.M(J.M(J.Get(f_182, N.at, ref S[526]), N.clone, ref S[527]), N.setY, ref S[528], J.Y(bp_189, ref S[529])));
Val pond_191 = J.C(lv_46, (Val)new Three.Mesh((Val)new Three.CircleGeometry(2.6d, 18d), J.Get(self, N.waterM, ref S[531])));
_ = J.Set(J.Get(pond_191, N.rotation, ref S[533]), N.x, ref S[534], ((-Math.PI) / 2d));
Val pp_192 = J.M(J.M(J.Get(f_182, N.at, ref S[535]), N.clone, ref S[536]), N.addScaledVector, ref S[537], dir_183, 1.2d);
_ = J.M(J.M(J.Get(pond_191, N.position, ref S[538]), N.copy, ref S[539], pp_192), N.setY, ref S[540], (M_world.groundAt_145(J.Xn(pp_192, ref S[541]), J.Zn(pp_192, ref S[542]), (J.Gn(isl_44, N.cy, ref S[543]) + 4d)) + 0.06d));
_ = J.Set(self, N.pond, ref S[544], pond_191);
Val prim_193 = J.C(lv_46, (Val)new Three.Mesh((Val)new Three.TorusGeometry(2.7d, 0.3d, 5d, 18d), J.Get(self, N.stoneM, ref S[545])));
_ = J.Set(J.Get(prim_193, N.rotation, ref S[547]), N.x, ref S[548], (Math.PI / 2d));
_ = J.M(J.M(J.Get(prim_193, N.position, ref S[549]), N.copy, ref S[550], J.Get(pond_191, N.position, ref S[551])), N.setY, ref S[552], (J.Yn(J.Get(pond_191, N.position, ref S[553]), ref S[554]) + 0.05d));
}
{ Val wi_200 = J.M(M_world.ISLANDS_128, N.find, ref S[555], J.F1((_15, i_215) => (Val)(J.Eq(J.Get(i_215, N.id, ref S[556]), (Val)("weirW")))));
Val head_201 = D_48((Val)((-8.1d)), (Val)((-4d)));
_ = J.Set(head_201, N.y, ref S[559], J.Add(H_49(J.Get(J.Get(M_world.WF_92, N.sum, ref S[557]), N.h, ref S[558])), (Val)(0.5d)));
Val pool_202 = J.Set(self, N.poolC, ref S[562], (Val)new Three.Vector3(J.Get(wi_200, N.cx, ref S[560]), 0d, J.Get(wi_200, N.cz, ref S[561])));
_ = J.Set(pool_202, N.y, ref S[566], M_world.groundAt_145(J.Xn(pool_202, ref S[563]), J.Zn(pool_202, ref S[564]), (J.Gn(wi_200, N.cy, ref S[565]) + 10d)));
Val end_203 = J.M(J.M(pool_202, N.clone, ref S[567]), N.add, ref S[568], J.M(v3_32, N.set, ref S[569], 3.4d, 0d, 0d));
_ = J.Set(end_203, N.y, ref S[571], (J.Yn(pool_202, ref S[570]) + 1.6d));
_ = J.Set(self, N.flumeA, ref S[572], head_201);
_ = J.Set(self, N.flumeB, ref S[573], end_203);
Val d_204 = J.M(J.M(end_203, N.clone, ref S[574]), N.sub, ref S[575], head_201);
double len_205 = J.N(J.Set(self, N.flumeLen, ref S[577], J.M(d_204, N.length, ref S[576])));
double yaw_206 = Lib.Atan2(J.Xn(d_204, ref S[578]), J.Zn(d_204, ref S[579]));
double pitch_207 = Math.Asin((J.Yn(d_204, ref S[580]) / len_205));
Val fg_208 = J.C(lv_46, (Val)new Three.Group());
_ = J.M(J.Get(fg_208, N.position, ref S[581]), N.copy, ref S[582], head_201);
_ = J.Set(J.Get(fg_208, N.rotation, ref S[584]), N.order, ref S[585], "YXZ");
_ = J.M(J.Get(fg_208, N.rotation, ref S[586]), N.set, ref S[587], (-pitch_207), yaw_206, 0d);
Val base_209 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.4d, 0.25d, len_205), J.Get(self, N.woodM, ref S[588]));
_ = J.M(J.Get(base_209, N.position, ref S[589]), N.set, ref S[590], 0d, (-0.12d), (len_205 / 2d));
_ = J.M(fg_208, N.add, ref S[591], base_209);
{ Arr t38 = (kept309 ??= J.It(J.A((-1d), 1d))); for (int it38 = 0; it38 < t38.n; it38++) { Val sd_216 = t38.a[it38];
{ Val side_217 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.2d, 0.9d, len_205), J.Get(self, N.woodM, ref S[592]));
_ = J.M(J.Get(side_217, N.position, ref S[593]), N.set, ref S[594], (J.N(sd_216) * 1.2d), 0.3d, (len_205 / 2d));
_ = J.M(fg_208, N.add, ref S[595], side_217);
} } }
_ = J.Set(self, N.flumeWater, ref S[597], (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.1d, 0.2d, len_205), J.Get(self, N.waterM, ref S[596])));
_ = J.M(J.Get(J.Get(self, N.flumeWater, ref S[598]), N.position, ref S[599]), N.set, ref S[600], 0d, 0.06d, (len_205 / 2d));
_ = J.M(fg_208, N.add, ref S[601], J.Get(self, N.flumeWater, ref S[602]));
{ double k_218 = 4d;
for (; (k_218 < (len_205 - 2d)); _ = (k_218 += 7d)) { { Val p_219 = J.M(J.M(head_201, N.clone, ref S[603]), N.addScaledVector, ref S[604], d_204, (k_218 / len_205));
double gy_220 = M_world.groundAt_145(J.Xn(p_219, ref S[605]), J.Zn(p_219, ref S[606]), (J.Yn(p_219, ref S[607]) - 0.5d));
bool ground_221 = ((gy_220 > (-1000000000d)) && ((J.Yn(p_219, ref S[609]) - gy_220) < 24d));
double h_222 = (ground_221 ? (J.Yn(p_219, ref S[610]) - gy_220) : 1.2d);
{ Arr t39 = (kept310 ??= J.It(J.A((-1d), 1d))); for (int it39 = 0; it39 < t39.n; it39++) { Val sd_224 = t39.a[it39];
{ Val leg_225 = J.C(lv_46, (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.28d, h_222, 0.28d), J.Get(self, N.woodM, ref S[611])));
_ = J.M(J.M(J.M(J.Get(leg_225, N.position, ref S[612]), N.copy, ref S[613], p_219), N.addScaledVector, ref S[614], J.M(v4_33, N.set, ref S[615], Lib.Cos(yaw_206), 0d, (-Lib.Sin(yaw_206))), (J.N(sd_224) * 1.15d)), N.setY, ref S[616], ((J.Yn(p_219, ref S[617]) - 0.25d) - (h_222 / 2d)));
} } }
Val bar_223 = J.C(lv_46, (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.8d, 0.25d, 0.3d), J.Get(self, N.woodM, ref S[618])));
_ = J.M(J.M(J.Get(bar_223, N.position, ref S[619]), N.copy, ref S[620], p_219), N.setY, ref S[621], ((J.Yn(p_219, ref S[622]) - 0.25d) - Lib.Min(h_222, 1.2d)));
_ = J.Set(J.Get(bar_223, N.rotation, ref S[624]), N.y, ref S[625], yaw_206);
} } }
Val rg_210 = J.C(lv_46, (Val)new Three.Group());
{ double k_226 = (-1d);
for (; (k_226 <= 1d); k_226++) { { Val log_227 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.32d, 0.32d, 2.6d, 7d), L_47(6965802d, default(Val)));
_ = J.Set(J.Get(log_227, N.rotation, ref S[627]), N.x, ref S[628], (Math.PI / 2d));
_ = J.M(J.Get(log_227, N.position, ref S[629]), N.set, ref S[630], (k_226 * 0.62d), 0d, 0d);
_ = J.M(rg_210, N.add, ref S[631], log_227);
} } }
Val sail_211 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(1.2d, 1.4d), L_47(14207136d, J.O(L12, Three.DoubleSide)));
_ = J.M(J.Get(sail_211, N.position, ref S[632]), N.set, ref S[633], 0d, 1.4d, (-0.6d));
_ = J.M(rg_210, N.add, ref S[634], sail_211);
Val mast_212 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.06d, 0.06d, 2.2d, 4d), J.Get(self, N.darkM, ref S[635]));
_ = J.M(J.Get(mast_212, N.position, ref S[636]), N.set, ref S[637], 0d, 1d, (-0.6d));
_ = J.M(rg_210, N.add, ref S[638], mast_212);
_ = J.Set(self, N.raftG, ref S[639], rg_210);
_ = J.Set(self, N.raft, ref S[644], J.O(L13, 0d, 0d, 0d, 0d, J.O(L14, J.X(head_201, ref S[640]), J.Z(head_201, ref S[641]), 1.3d, (J.Yn(head_201, ref S[642]) + 0.4d), (J.Yn(head_201, ref S[643]) - 0.1d), true, 0d, 0d, 0d)));
_ = J.M(J.Get(G_40, N.platforms, ref S[645]), N.push, ref S[646], J.Get(J.Get(self, N.raft, ref S[647]), N.pf, ref S[648]));
_ = J.M(self, N.placeRaft, ref S[649], 0d);
Val pg_213 = J.C(lv_46, (Val)new Three.Group());
_ = J.M(J.Get(pg_213, N.position, ref S[650]), N.copy, ref S[651], pool_202);
Val prim_214 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(3d, 0.4d, 6d, 20d), J.Get(self, N.stoneM, ref S[652]));
_ = J.Set(J.Get(prim_214, N.rotation, ref S[654]), N.x, ref S[655], (Math.PI / 2d));
_ = J.Set(J.Get(prim_214, N.position, ref S[657]), N.y, ref S[658], 0.35d);
_ = J.M(pg_213, N.add, ref S[659], prim_214);
_ = J.Set(self, N.poolWater, ref S[661], (Val)new Three.Mesh((Val)new Three.CircleGeometry(2.8d, 20d), J.Get(self, N.waterM, ref S[660])));
_ = J.Set(J.Get(J.Get(self, N.poolWater, ref S[664]), N.rotation, ref S[665]), N.x, ref S[666], ((-Math.PI) / 2d));
_ = J.M(pg_213, N.add, ref S[667], J.Get(self, N.poolWater, ref S[668]));
_ = J.Set(self, N.poolLevel, ref S[669], 0d);
_ = J.Set(self, N.steamT, ref S[670], 0d);
_ = J.M(self, N.lamp, ref S[671], 2d, J.M(J.M(pool_202, N.clone, ref S[672]), N.add, ref S[673], J.M(v3_32, N.set, ref S[674], (-4.6d), 0d, (-2.6d))), "islet");
_ = J.Set(self, N.wIslet, ref S[675], pool_202);
}
_ = J.Set(self, N.troughs, ref S[704], J.M(J.A("tr0", "tr1", "tr2"), N.map, ref S[676], J.F2((_16, id_228, i_229) => { Val p_230 = J.M(J.Get(J.GetK(J.Get(self, N.nodes, ref S[677]), id_228), N.p, ref S[678]), N.clone, ref S[679]);
_ = J.Set(p_230, N.y, ref S[683], M_world.groundAt_145(J.Xn(p_230, ref S[680]), J.Zn(p_230, ref S[681]), (J.Gn(isl_44, N.cy, ref S[682]) + 10d)));
Val g_231 = J.C(lv_46, (Val)new Three.Group());
_ = J.M(J.Get(g_231, N.position, ref S[684]), N.copy, ref S[685], p_230);
Val box_232 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.4d, 0.8d, 1.2d), J.Get(self, N.woodM, ref S[686]));
_ = J.Set(J.Get(box_232, N.position, ref S[688]), N.y, ref S[689], 0.4d);
_ = J.M(g_231, N.add, ref S[690], box_232);
Val w_233 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.1d, 0.1d, 0.9d), J.Get(self, N.waterM, ref S[691]));
_ = J.Set(J.Get(w_233, N.position, ref S[693]), N.y, ref S[694], 0.2d);
_ = J.Set(J.Get(w_233, N.scale, ref S[696]), N.y, ref S[697], 0.01d);
_ = J.M(g_231, N.add, ref S[698], w_233);
_ = J.M(M_world.colliders_155, N.push, ref S[699], J.O(L3, J.X(p_230, ref S[700]), J.Z(p_230, ref S[701]), 1.1d, (J.Yn(p_230, ref S[702]) + 0.8d)));
return J.O(L15, i_229, p_230, w_233, (J.T(J.GetK(J.Get(S_43, N.troughs, ref S[703]), i_229)) ? 1d : 0d));
})));
{ Val R_234 = mulberry_39(911d);
Val leaf_235 = J.M(J.A(6266960d, 7646292d, 5215320d), N.map, ref S[705], J.F1((_17, c_237) => M_flora.leafMat_17(J.O(L16, c_237))));
Val bark_236 = L_47(5915696d, default(Val));
{ double k_238 = 0d;
for (; (k_238 < 26d); k_238++) { { Val p_241 = default(Val);
double a_239 = (J.N(J.C(R_234)) * 6.283d);
double d_240 = (((J.Gn(J.Get(M_world.WF_92, N.t1, ref S[706]), N.r, ref S[707]) + 4d) + (J.N(J.C(R_234)) * 14d)) * J.N(Sc_45));
p_241 = J.M(J.M(cW_50, N.clone, ref S[708]), N.add, ref S[709], J.M(v3_32, N.set, ref S[710], (Lib.Cos(a_239) * d_240), 0d, (Lib.Sin(a_239) * d_240)));
if ((Lib.Hypot((J.Xn(p_241, ref S[716]) - J.Gn(isl_44, N.cx, ref S[717])), (J.Zn(p_241, ref S[718]) - J.N(J.Get(isl_44, N.cz, ref S[719])))) > ((J.N(J.Get(isl_44, N.R, ref S[720])) - 4d) * J.N(Sc_45)))) { continue;
}
if ((((J.T(J.M(J.Get(self, N.pieces, ref S[721]), N.some, ref S[722], J.F1((_18, q_245) => (Val)((Lib.Hypot((J.Xn(J.Get(q_245, N.b, ref S[729]), ref S[730]) - J.Xn(p_241, ref S[731])), (J.Zn(J.Get(q_245, N.b, ref S[732]), ref S[733]) - J.Zn(p_241, ref S[734]))) < 4d))))) || (Math.Abs((J.Xn(p_241, ref S[740]) - J.Xn(J.Get(J.Get(J.Get(self, N.nodes, ref S[741]), N.wheel, ref S[742]), N.p, ref S[743]), ref S[744]))) < 6d)) || (Lib.Hypot((J.Xn(p_241, ref S[753]) - (J.Gn(isl_44, N.cx, ref S[754]) + (J.Xn(J.Get(M_world.WF_92, N.guard, ref S[755]), ref S[756]) * J.N(Sc_45)))), (J.Zn(p_241, ref S[757]) - J.N(J.Add(J.Get(isl_44, N.cz, ref S[758]), (Val)((J.Zn(J.Get(M_world.WF_92, N.guard, ref S[759]), ref S[760]) * J.N(Sc_45))))))) < 19d)) || (Lib.Hypot((J.Xn(p_241, ref S[765]) - J.Gn(isl_44, N.cx, ref S[766])), (J.Zn(p_241, ref S[767]) - J.N(J.Add(J.Get(isl_44, N.cz, ref S[768]), (Val)((38d * J.N(Sc_45))))))) < 10d))) { continue;
}
_ = J.Set(p_241, N.y, ref S[772], M_world.groundAt_145(J.Xn(p_241, ref S[769]), J.Zn(p_241, ref S[770]), (J.Gn(isl_44, N.cy, ref S[771]) + 10d)));
if ((J.Yn(p_241, ref S[773]) == (-double.PositiveInfinity))) { continue;
}
Val g_242 = J.C(lv_46, (Val)new Three.Group());
_ = J.M(J.Get(g_242, N.position, ref S[774]), N.copy, ref S[775], p_241);
double h_243 = (3d + (J.N(J.C(R_234)) * 2.5d));
Val trunk_244 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.22d, 0.35d, h_243, 5d), bark_236);
_ = J.Set(J.Get(trunk_244, N.position, ref S[777]), N.y, ref S[778], (h_243 / 2d));
_ = J.M(g_242, N.add, ref S[779], trunk_244);
{ double j_246 = 0d;
for (; (j_246 < 3d); j_246++) { { Val c_247 = (Val)new Three.Mesh(M_flora.clump_31(170d, 0.21d), J.At(leaf_235, (k_238 % 3d)));
_ = J.M(J.Get(c_247, N.scale, ref S[780]), N.setScalar, ref S[781], (1.75d - (j_246 * 0.3d)));
_ = J.Set(c_247, N.castShadow, ref S[782], true);
_ = J.M(J.Get(c_247, N.position, ref S[783]), N.set, ref S[784], ((J.N(J.C(R_234)) - 0.5d) * 1.2d), ((h_243 + (j_246 * 0.8d)) - 0.3d), ((J.N(J.C(R_234)) - 0.5d) * 1.2d));
_ = J.M(g_242, N.add, ref S[785], c_247);
} } }
_ = J.M(M_world.colliders_155, N.push, ref S[786], J.O(L3, J.X(p_241, ref S[787]), J.Z(p_241, ref S[788]), 0.5d, (J.Yn(p_241, ref S[789]) + h_243)));
} } }
}
_ = J.Set(self, N.heart, ref S[790], J.New((Val)M_entities.Heart_92, D_48((Val)((-14d)), (Val)(30d)), s_41, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[791]), N.mat, ref S[792]), N.color, ref S[793]), N.setHex, ref S[794], 8048895d);
Val foes_55 = J.M(J.A(J.A((-22d), 20d, 0d), J.A(20d, 22d, 0d), J.A((-30d), (-6d), 0d), J.A(26d, (-24d), 1d), J.A((-12d), (-30d), 1d), J.A(12d, 10d, 0d), J.A((-10d), 2d, 0d)), N.map, ref S[795], J.F1((_19, p19_0) => { Val x_248 = J.At(p19_0, 0d);
Val z_249 = J.At(p19_0, 1d);
Val k_250 = J.At(p19_0, 2d);
Val g_251 = (J.T(k_250) ? J.New((Val)M_entities.Gloomwing_85, M_world.P_148((Val)("weir"), J.N(x_248), J.N(z_249), 3d), s_41, "weir") : J.New((Val)M_entities.Gloomling_73, M_world.P_148((Val)("weir"), J.N(x_248), J.N(z_249), 0d), s_41, "weir"));
_ = J.Set(J.Get(J.Get(g_251, N.obj, ref S[798]), N.userData, ref S[799]), N.level, ref S[800], "weir");
return g_251;
}));
_ = J.MN(J.Get(G_40, N.gloomlings, ref S[801]), N.push, ref S[802], J.A0().AddAll(foes_55));
_ = J.Set(self, N.foes, ref S[803], foes_55);
return default(Val);
}
public static Val Weir_38_edge(Val self, Val id_252) { return J.M(J.Get(self, N.edges, ref S[804]), N.find, ref S[805], J.F1((_21, e_253) => (Val)(J.Eq(J.Get(e_253, N.id, ref S[806]), id_252))));
}
public static Val Weir_38_lamp(Val self, Val i_254, Val pos_255, Val how_256) { Val p_257 = J.M(pos_255, N.clone, ref S[807]);
if (!J.Eq(how_256, (Val)("lock"))) { _ = J.Set(p_257, N.y, ref S[811], M_world.groundAt_145(J.Xn(p_257, ref S[808]), J.Zn(p_257, ref S[809]), (J.Yn(p_257, ref S[810]) + 6d)));
}
Val b_258 = J.New((Val)M_entities.Brazier_53, ("weir" + J.S(i_254)), p_257, J.Get(J.Get(self, N.G, ref S[812]), N.scene, ref S[813]));
_ = J.Set(J.Get(J.Get(b_258, N.obj, ref S[816]), N.userData, ref S[817]), N.level, ref S[818], "weir");
_ = J.SetK(J.Get(self, N.lamps, ref S[820]), i_254, J.O(L17, i_254, p_257, how_256, b_258));
return default(Val);
}
public static Val Weir_38_buildChannels(Val self) { Val tg_259 = Three.mergeGeometries(J.A(J.M((Val)new Three.BoxGeometry(2d, 0.3d, 1d), N.translate, ref S[821], 0d, (-0.1d), 0d), J.M((Val)new Three.BoxGeometry(0.32d, 0.62d, 1d), N.translate, ref S[822], (-0.84d), 0.25d, 0d), J.M((Val)new Three.BoxGeometry(0.32d, 0.62d, 1d), N.translate, ref S[823], 0.84d, 0.25d, 0d)));
Val wg_260 = (Val)new Three.BoxGeometry(1.4d, 0.16d, 1.02d);
Val fg_261 = (Val)new Three.PlaneGeometry(1.4d, 1d);
_ = J.M(fg_261, N.translate, ref S[824], 0d, (-0.5d), 0d);
_ = J.Set(self, N.troughs3, ref S[827], (Val)new Three.InstancedMesh(tg_259, J.Get(self, N.stoneM, ref S[825]), J.Len(J.Get(self, N.pieces, ref S[826]))));
_ = J.Set(self, N.water3, ref S[830], (Val)new Three.InstancedMesh(wg_260, J.Get(self, N.waterM, ref S[828]), J.Len(J.Get(self, N.pieces, ref S[829]))));
_ = J.Set(self, N.falls3, ref S[832], (Val)new Three.InstancedMesh(fg_261, (Val)new Three.MeshLambertMaterial(J.O(L18, 11065592d, 2775674d, true, 0.8d, Three.DoubleSide)), Lib.Max(1d, J.Len(J.Get(self, N.falls, ref S[831])))));
{ Arr t52 = J.It(J.A(J.Get(self, N.troughs3, ref S[833]), J.Get(self, N.water3, ref S[834]), J.Get(self, N.falls3, ref S[835]))); for (int it52 = 0; it52 < t52.n; it52++) { Val im_262 = t52.a[it52];
{ _ = J.Set(J.Get(im_262, N.userData, ref S[837]), N.level, ref S[838], "weir");
_ = J.Set(im_262, N.frustumCulled, ref S[839], false);
_ = J.M(J.Get(J.Get(self, N.G, ref S[840]), N.scene, ref S[841]), N.add, ref S[842], im_262);
} } }
_ = J.M(J.Get(self, N.pieces, ref S[843]), N.forEach, ref S[844], J.F2((_24, pc_263, i_264) => { double len_265 = Lib.Hypot((J.Xn(J.Get(pc_263, N.b, ref S[845]), ref S[846]) - J.Xn(J.Get(pc_263, N.a, ref S[847]), ref S[848])), (J.Zn(J.Get(pc_263, N.b, ref S[849]), ref S[850]) - J.Zn(J.Get(pc_263, N.a, ref S[851]), ref S[852])));
_ = J.M(q4_35, N.setFromAxisAngle, ref S[853], UP_37, Lib.Atan2((J.Xn(J.Get(pc_263, N.b, ref S[854]), ref S[855]) - J.Xn(J.Get(pc_263, N.a, ref S[856]), ref S[857])), (J.Zn(J.Get(pc_263, N.b, ref S[858]), ref S[859]) - J.Zn(J.Get(pc_263, N.a, ref S[860]), ref S[861]))));
_ = J.Set(pc_263, N.q, ref S[863], J.M(q4_35, N.clone, ref S[862]));
_ = J.Set(pc_263, N.len, ref S[864], len_265);
_ = J.Set(pc_263, N.mid, ref S[874], (Val)new Three.Vector3(((J.Xn(J.Get(pc_263, N.a, ref S[865]), ref S[866]) + J.Xn(J.Get(pc_263, N.b, ref S[867]), ref S[868])) / 2d), J.Y(pc_263, ref S[869]), ((J.Zn(J.Get(pc_263, N.a, ref S[870]), ref S[871]) + J.Zn(J.Get(pc_263, N.b, ref S[872]), ref S[873])) / 2d)));
_ = J.M(s3_36, N.set, ref S[875], 1d, 1d, (len_265 + 0.05d));
_ = J.M(m4_34, N.compose, ref S[876], J.M(J.M(v3_32, N.copy, ref S[877], J.Get(pc_263, N.mid, ref S[878])), N.setY, ref S[879], J.Y(pc_263, ref S[880])), J.Get(pc_263, N.q, ref S[881]), s3_36);
_ = J.M(J.Get(self, N.troughs3, ref S[882]), N.setMatrixAt, ref S[883], i_264, m4_34);
return default(Val);
}));
_ = J.Set(J.Get(self, N.troughs3, ref S[885]), N.receiveShadow, ref S[886], true);
_ = J.M(self, N.drawWater, ref S[887], true);
return default(Val);
}
public static Val Weir_38_drawWater(Val self, Val all_266) { _ = J.M(J.Get(self, N.pieces, ref S[888]), N.forEach, ref S[889], J.F2((_26, pc_267, i_268) => { Val q_269 = J.Get(J.Get(pc_267, N.e, ref S[890]), N.q, ref S[891]);
if ((!J.T(all_266) && (Math.Abs((J.N(q_269) - J.N((J.NN(out Val t56, J.Get(pc_267, N.drawn, ref S[893])) ? t56 : (Val)((-1d)))))) < 0.02d))) { return default(Val);
}
_ = J.Set(pc_267, N.drawn, ref S[894], q_269);
double k_270 = ((J.N(q_269) < 0.01d) ? 0d : (0.35d + (0.65d * Lib.Min(1d, J.N(q_269)))));
_ = J.M(s3_36, N.set, ref S[895], k_270, (J.T(k_270) ? (0.5d + (Lib.Min(1d, J.N(q_269)) * 1.8d)) : 0d), (J.Gn(pc_267, N.len, ref S[896]) + 0.05d));
_ = J.M(m4_34, N.compose, ref S[897], J.M(J.M(v3_32, N.copy, ref S[898], J.Get(pc_267, N.mid, ref S[899])), N.setY, ref S[900], ((J.Yn(pc_267, ref S[901]) + 0.1d) + (Lib.Min(1d, J.N(q_269)) * 0.16d))), J.Get(pc_267, N.q, ref S[902]), s3_36);
_ = J.M(J.Get(self, N.water3, ref S[903]), N.setMatrixAt, ref S[904], i_268, m4_34);
return default(Val);
}));
_ = J.M(J.Get(self, N.falls, ref S[905]), N.forEach, ref S[906], J.F2((_27, f_271, i_272) => { Val q_273 = J.Get(J.Get(f_271, N.e, ref S[907]), N.q, ref S[908]);
double k_274 = ((J.N(q_273) < 0.01d) ? 0d : (0.4d + (0.6d * Lib.Min(1d, J.N(q_273)))));
_ = J.M(q4_35, N.setFromAxisAngle, ref S[909], UP_37, J.Get(f_271, N.yaw, ref S[910]));
_ = J.M(s3_36, N.set, ref S[911], k_274, J.Get(f_271, N.h, ref S[912]), 1d);
_ = J.M(m4_34, N.compose, ref S[913], J.M(J.M(v3_32, N.copy, ref S[914], J.Get(f_271, N.at, ref S[915])), N.setY, ref S[916], (J.Yn(J.Get(f_271, N.at, ref S[917]), ref S[918]) + 0.15d)), q4_35, s3_36);
_ = J.M(J.Get(self, N.falls3, ref S[919]), N.setMatrixAt, ref S[920], i_272, m4_34);
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.water3, ref S[923]), N.instanceMatrix, ref S[924]), N.needsUpdate, ref S[925], true);
_ = J.Set(J.Get(J.Get(self, N.falls3, ref S[928]), N.instanceMatrix, ref S[929]), N.needsUpdate, ref S[930], true);
return default(Val);
}
public static Val Weir_38_dammed(Val self, Val e_275) { Val ps_276 = (J.NN(out Val t59, J.Get(J.Get(self, N.G, ref S[931]), N.spells, ref S[932])) ? J.Get(t59, N.pillars, ref S[933]) : default(Val));
if (!J.T(ps_276)) { return Val.Null;
}
{ Arr t60 = J.It(ps_276); for (int it60 = 0; it60 < t60.n; it60++) { Val p_277 = t60.a[it60];
{ if ((((J.Gn(p_277, N.life, ref S[935]) > 0d) && (Lib.Hypot((J.Xn(p_277, ref S[943]) - J.Xn(J.Get(e_275, N.dam, ref S[944]), ref S[945])), (J.Zn(p_277, ref S[946]) - J.Zn(J.Get(e_275, N.dam, ref S[947]), ref S[948]))) < (J.Gn(p_277, N.r, ref S[949]) + 0.4d))) && (Math.Abs((J.N(J.Get(p_277, N.@base, ref S[953])) - J.Yn(J.Get(e_275, N.dam, ref S[954]), ref S[955]))) < 3d))) { return p_277;
}
} } }
return Val.Null;
}
public static Val Weir_38_open(Val self, Val e_278) { return (Val)((!J.T(J.M(self, N.dammed, ref S[956], e_278)) && !(J.Eq(J.Get(e_278, N.id, ref S[957]), (Val)("w")) && !J.T(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[958]), N.state, ref S[959]), N.weir, ref S[960]), N.gate, ref S[961])))));
}
public static Val Weir_38_flow(Val self, Val dt_279) { { Arr t62 = (kept311 ??= J.It(J.A("spring", "n1", "j2"))); for (int it62 = 0; it62 < t62.n; it62++) { Val id_280 = t62.a[it62];
{ Val n_281 = J.GetK(J.Get(self, N.nodes, ref S[962]), id_280);
Val fin_282 = (J.T(J.Get(n_281, N.src, ref S[963])) ? (Val)(1d) : J.M(J.Get(n_281, N.inn, ref S[964]), N.reduce, ref S[965], J.F2((_31, a_284, e_285) => J.Add(a_284, J.Get(e_285, N.q, ref S[966]))), 0d));
Val op_283 = J.M(J.Get(n_281, N.@out, ref S[967]), N.filter, ref S[968], J.F1((_32, e_286) => J.M(self, N.open, ref S[969], e_286)));
{ Arr t63 = J.It(J.Get(n_281, N.@out, ref S[970])); for (int it63 = 0; it63 < t63.n; it63++) { Val e_287 = t63.a[it63];
{ _ = J.Set(e_287, N.want, ref S[972], (J.T(J.M(op_283, N.includes, ref S[971], e_287)) ? (J.N(fin_282) / J.Len(op_283)) : 0d));
Val p_288 = J.M(self, N.dammed, ref S[973], e_287);
if (((J.T(p_288) && (J.Gn(p_288, N.life, ref S[975]) > 0.5d)) && (J.N(fin_282) > 0.05d))) { _ = J.Set(p_288, N.life, ref S[977], Lib.Max(J.Gn(p_288, N.life, ref S[976]), 1.5d));
}
} } }
{ Arr t64 = J.It(J.Get(n_281, N.@out, ref S[978])); for (int it64 = 0; it64 < t64.n; it64++) { Val e_289 = t64.a[it64];
{ _ = J.Set(e_289, N.q, ref S[982], J.Add(J.Get(e_289, N.q, ref S[979]), (Val)(Lib.Max(((-EASE_22) * J.N(dt_279)), Lib.Min((EASE_22 * J.N(dt_279)), (J.N(J.Get(e_289, N.want, ref S[980])) - J.N(J.Get(e_289, N.q, ref S[981]))))))));
if ((J.N(J.Get(e_289, N.q, ref S[984])) < 0.004d)) { _ = J.Set(e_289, N.q, ref S[985], 0d);
}
} } }
} } }
{ Arr t65 = (kept312 ??= J.It(J.A("lock", "wheel", "pond", "flume", "tr0", "tr1", "tr2"))); for (int it65 = 0; it65 < t65.n; it65++) { Val id_290 = t65.a[it65];
{ Val n_291 = J.GetK(J.Get(self, N.nodes, ref S[986]), id_290);
_ = J.Set(n_291, N.q, ref S[990], J.M(J.Get(n_291, N.inn, ref S[987]), N.reduce, ref S[988], J.F2((_33, a_292, e_293) => J.Add(a_292, J.Get(e_293, N.q, ref S[989]))), 0d));
} } }
return default(Val);
}
public static Val Weir_38_placeRaft(Val self, Val s_294) { Val r_295 = J.Get(self, N.raft, ref S[991]);
Val d_296 = J.M(J.M(v3_32, N.copy, ref S[992], J.Get(self, N.flumeB, ref S[993])), N.sub, ref S[994], J.Get(self, N.flumeA, ref S[995]));
double t_297 = Lib.Min(1d, (J.N(s_294) / J.Gn(self, N.flumeLen, ref S[996])));
Val p_298 = J.M(J.M(J.Get(self, N.flumeA, ref S[997]), N.clone, ref S[998]), N.addScaledVector, ref S[999], d_296, t_297);
if ((J.N(s_294) > J.Gn(self, N.flumeLen, ref S[1001]))) { double k_299 = Lib.Min(1d, ((J.N(s_294) - J.Gn(self, N.flumeLen, ref S[1002])) / 3.4d));
_ = J.M(J.M(p_298, N.copy, ref S[1003], J.Get(self, N.flumeB, ref S[1004])), N.add, ref S[1005], J.M(v4_33, N.set, ref S[1006], ((-3.4d) * k_299), ((-1.2d) * k_299), 0d));
_ = J.Set(p_298, N.y, ref S[1011], Lib.Max(J.Yn(p_298, ref S[1007]), ((J.Yn(J.Get(self, N.poolC, ref S[1008]), ref S[1009]) + 0.25d) + (J.Gn(self, N.poolLevel, ref S[1010]) * 0.5d))));
}
_ = J.M(J.M(J.Get(J.Get(self, N.raftG, ref S[1012]), N.position, ref S[1013]), N.copy, ref S[1014], p_298), N.setY, ref S[1015], (J.Yn(p_298, ref S[1016]) + 0.25d));
_ = J.Set(J.Get(J.Get(self, N.raftG, ref S[1021]), N.rotation, ref S[1022]), N.y, ref S[1023], Lib.Atan2(J.Xn(d_296, ref S[1019]), J.Zn(d_296, ref S[1020])));
_ = J.Set(r_295, N.pos, ref S[1024], p_298);
return p_298;
}
public static Val Weir_38_here(Val self) { return (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[1025]), N.level, ref S[1026]), (Val)("weir")));
}
public static Val Weir_38_fireAt(Val self, Val pos_300, Val r_301) { if (!J.T(J.M(self, N.here, ref S[1027]))) { return (Val)(false);
}
{ Arr t67 = J.It(J.Get(self, N.lamps, ref S[1028])); for (int it67 = 0; it67 < t67.n; it67++) { Val l_302 = t67.a[it67];
{ if ((!J.T(J.Get(J.Get(l_302, N.lamp, ref S[1029]), N.lit, ref S[1030])) && (J.N(J.M(J.Get(J.Get(l_302, N.lamp, ref S[1034]), N.top, ref S[1035]), N.distanceTo, ref S[1036], pos_300)) < J.N(J.Add(r_301, (Val)(1.2d)))))) { _ = J.M(self, N.lightLamp, ref S[1037], J.Get(l_302, N.i, ref S[1038]));
return (Val)(true);
}
} } }
if (((((J.Gn(self, N.poolLevel, ref S[1040]) > 0.6d) && (J.Gn(self, N.steamT, ref S[1042]) <= 0d)) && (Lib.Hypot((J.Xn(pos_300, ref S[1049]) - J.Xn(J.Get(self, N.poolC, ref S[1050]), ref S[1051])), (J.Zn(pos_300, ref S[1052]) - J.Zn(J.Get(self, N.poolC, ref S[1053]), ref S[1054]))) < J.N(J.Add((Val)(3d), r_301)))) && (Math.Abs((J.Yn(pos_300, ref S[1058]) - J.Yn(J.Get(self, N.poolC, ref S[1059]), ref S[1060]))) < 2.5d))) { _ = J.Set(self, N.steamT, ref S[1061], STEAM_T_27);
_ = J.Set(self, N.poolLevel, ref S[1062], 0.5d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_audio.sfx_20((Val)("splash"), 0.5d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.poolC, ref S[1063]), N.clone, ref S[1064]), N.setY, ref S[1065], (J.Yn(J.Get(self, N.poolC, ref S[1066]), ref S[1067]) + 1d)), J.O(L19, 60d, 15791352d, 6d, 1.4d, 0.9d, 6d));
_ = J.M(J.Get(self, N.G, ref S[1068]), N.hintOnce, ref S[1069], "weir-steam", "Fire on the full pool boils it: ride the steam up, and glide home.", 8d);
return (Val)(true);
}
return (Val)(false);
}
public static Val Weir_38_waterAt(Val self) { return (Val)(false);
}
public static Val Weir_38_gust(Val self, Val pl_303, Val f_304) { if ((!J.T(J.M(self, N.here, ref S[1070])) || J.T((J.NN(out Val t68, J.Get(J.Get(self, N.G, ref S[1071]), N.ray, ref S[1072])) ? J.Get(t68, N.riding, ref S[1073]) : default(Val))))) { return default(Val);
}
Val p_305 = J.Get(pl_303, N.pos, ref S[1074]);
Val S_306 = J.Get(J.Get(J.Get(self, N.G, ref S[1075]), N.state, ref S[1076]), N.weir, ref S[1077]);
Val g_307 = J.Get(self, N.gateAt, ref S[1078]);
double dx_308 = (J.Xn(g_307, ref S[1079]) - J.Xn(p_305, ref S[1080]));
double dz_309 = (J.Zn(g_307, ref S[1081]) - J.Zn(p_305, ref S[1082]));
double d_310 = Lib.Hypot(dx_308, dz_309);
if ((((d_310 < 9d) && (Math.Abs((J.Yn(g_307, ref S[1085]) - J.Yn(p_305, ref S[1086]))) < 4d)) && ((((dx_308 * J.Xn(f_304, ref S[1089])) + (dz_309 * J.Zn(f_304, ref S[1090]))) / (J.T(out double t70, d_310) ? t70 : 1d)) > 0.5d))) { _ = J.Set(S_306, N.gate, ref S[1092], (J.T(J.Get(S_306, N.gate, ref S[1091])) ? 0d : 1d));
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1093]), N.ui, ref S[1094]), N.hint, ref S[1095], (J.T(J.Get(S_306, N.gate, ref S[1096])) ? "The sluice gate swings open: the west channel runs" : "The sluice gate swings shut"), 2.5d);
_ = J.M(J.Get(self, N.G, ref S[1097]), N.save, ref S[1098]);
}
Val r_311 = J.Get(self, N.raft, ref S[1099]);
Val rp_312 = J.Get(r_311, N.pos, ref S[1100]);
if (((J.T(rp_312) && (Lib.Hypot((J.Xn(rp_312, ref S[1105]) - J.Xn(p_305, ref S[1106])), (J.Zn(rp_312, ref S[1107]) - J.Zn(p_305, ref S[1108]))) < 6d)) && (Math.Abs((J.Yn(rp_312, ref S[1111]) - J.Yn(p_305, ref S[1112]))) < 3d))) { _ = J.Set(r_311, N.push, ref S[1113], 8d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
}
return default(Val);
}
public static Val Weir_38_targets(Val self, Val consider_313, Val wantFire_314, Val wantWater_315) { if (!J.T(J.M(self, N.here, ref S[1114]))) { return default(Val);
}
Val G_316 = J.Get(self, N.G, ref S[1115]);
Val pl_317 = J.Get(G_316, N.player, ref S[1116]);
Val kind_318 = (J.T(wantFire_314) ? (Val)("fire") : (J.T(wantWater_315) ? (Val)("water") : J.Get(J.Get(G_316, N.spells, ref S[1117]), N.kind, ref S[1118])));
if ((J.Eq(kind_318, (Val)("fire")) || J.Eq(kind_318, (Val)("ember")))) { { Arr t71 = J.It(J.Get(self, N.lamps, ref S[1119])); for (int it71 = 0; it71 < t71.n; it71++) { Val l_319 = t71.a[it71];
{ if ((!J.T(J.Get(J.Get(l_319, N.lamp, ref S[1120]), N.lit, ref S[1121])) && (Math.Abs((J.Yn(J.Get(J.Get(l_319, N.lamp, ref S[1127]), N.top, ref S[1128]), ref S[1129]) - J.Yn(J.Get(pl_317, N.pos, ref S[1130]), ref S[1131]))) < 6d))) { _ = J.C(consider_313, J.M(J.Get(J.Get(l_319, N.lamp, ref S[1132]), N.top, ref S[1133]), N.clone, ref S[1134]), 0.3d);
}
} } }
if (((J.Gn(self, N.poolLevel, ref S[1136]) > 0.6d) && (J.Gn(self, N.steamT, ref S[1138]) <= 0d))) { Val c_320 = J.Get(self, N.poolC, ref S[1139]);
double d_321 = Lib.Hypot((J.Xn(J.Get(pl_317, N.pos, ref S[1140]), ref S[1141]) - J.Xn(c_320, ref S[1142])), (J.Zn(J.Get(pl_317, N.pos, ref S[1143]), ref S[1144]) - J.Zn(c_320, ref S[1145])));
_ = J.C(consider_313, ((d_321 < 2.5d) ? J.M(J.M(c_320, N.clone, ref S[1146]), N.add, ref S[1147], J.M(v4_33, N.set, ref S[1148], (Lib.Sin(J.Gn(pl_317, N.yaw, ref S[1149])) * 2d), 0.4d, (Lib.Cos(J.Gn(pl_317, N.yaw, ref S[1150])) * 2d))) : J.M(J.M(c_320, N.clone, ref S[1151]), N.setY, ref S[1152], (J.Yn(c_320, ref S[1153]) + 0.4d))), 0.15d);
}
}
if (J.Eq(kind_318, (Val)("terra"))) { { Arr t72 = J.It(J.Get(self, N.edges, ref S[1154])); for (int it72 = 0; it72 < t72.n; it72++) { Val e_322 = t72.a[it72];
{ if ((J.T(J.M(self, N.dammed, ref S[1155], e_322)) || ((J.N(J.Add(J.Get(e_322, N.q, ref S[1158]), J.Get(e_322, N.want, ref S[1159]))) < 0.02d) && !J.Eq(J.Get(J.Get(e_322, N.from, ref S[1160]), N.id, ref S[1161]), (Val)("spring"))))) { continue;
}
double d_323 = Lib.Hypot((J.Xn(J.Get(e_322, N.dam, ref S[1162]), ref S[1163]) - J.Xn(J.Get(pl_317, N.pos, ref S[1164]), ref S[1165])), (J.Zn(J.Get(e_322, N.dam, ref S[1166]), ref S[1167]) - J.Zn(J.Get(pl_317, N.pos, ref S[1168]), ref S[1169])));
if ((((d_323 > 1.2d) && (d_323 < 8d)) && (Math.Abs((J.Yn(J.Get(e_322, N.dam, ref S[1174]), ref S[1175]) - J.Yn(J.Get(pl_317, N.pos, ref S[1176]), ref S[1177]))) < 2.5d))) { _ = J.C(consider_313, J.M(J.Get(e_322, N.dam, ref S[1178]), N.clone, ref S[1179]), 0.2d);
}
} } }
}
return default(Val);
}
public static Val Weir_38_solidHit(Val self) { return (Val)(false);
}
public static Val Weir_38_pound(Val self) { return default(Val);
}
public static Val Weir_38_interact(Val self) { return Val.Null;
}
public static Val Weir_38_lights(Val self) { return J.M(J.Get(self, N.lamps, ref S[1180]), N.map, ref S[1181], J.F1((_44, l_324) => J.Get(l_324, N.lamp, ref S[1182])));
}
public static Val Weir_38_lightLamp(Val self, Val i_325) { Val G_326 = J.Get(self, N.G, ref S[1183]);
Val S_327 = J.Get(J.Get(G_326, N.state, ref S[1184]), N.weir, ref S[1185]);
Val l_328 = J.GetK(J.Get(self, N.lamps, ref S[1186]), i_325);
if ((!J.T(l_328) || J.T(J.GetK(J.Get(S_327, N.lamps, ref S[1187]), i_325)))) { return default(Val);
}
_ = J.SetK(J.Get(S_327, N.lamps, ref S[1189]), i_325, 1d);
_ = J.M(J.Get(l_328, N.lamp, ref S[1190]), N.light, ref S[1191], G_326, true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(l_328, N.lamp, ref S[1192]), N.top, ref S[1193]), J.O(L19, 60d, 10148095d, 8d, 1.1d, 0.5d, 3d));
double n_329 = J.Len(J.M(J.Get(S_327, N.lamps, ref S[1194]), N.filter, ref S[1195], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[1196]), N.setProgress, ref S[1197], n_329);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_input.rumble_8(0.8d, 0.6d, 300d);
if ((n_329 < 3d)) { _ = J.M(J.Get(G_326, N.ui, ref S[1198]), N.banner, ref S[1199], "a beacon burns", string.Concat(J.S(n_329), " of 3"), "Its light finds the heart");
_ = J.M(J.Get(G_326, N.ui, ref S[1200]), N.objective, ref S[1201], string.Concat("Light the three beacons of Weirholm &nbsp; ", J.S(n_329), " / 3"), 9d);
} else { _ = J.M(J.Get(G_326, N.ui, ref S[1202]), N.banner, ref S[1203], "all three burn", "The Weir Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_326, N.ui, ref S[1204]), N.objective, ref S[1205], "Wake the Weir Heart", 14d);
}
_ = J.M(G_326, N.save, ref S[1206]);
return default(Val);
}
public static Val Weir_38_restore(Val self) { Val G_330 = default(Val);
Val S_331 = default(Val);
G_330 = J.Get(self, N.G, ref S[1207]);
S_331 = J.Get(J.Get(G_330, N.state, ref S[1208]), N.weir, ref S[1209]);
_ = J.M(J.Get(self, N.lamps, ref S[1210]), N.forEach, ref S[1211], J.F2((_47, l_332, i_333) => { if (J.T(J.GetK(J.Get(S_331, N.lamps, ref S[1212]), i_333))) { _ = J.M(J.Get(l_332, N.lamp, ref S[1213]), N.light, ref S[1214], G_330, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[1215]), N.setProgress, ref S[1216], J.Len(J.M(J.Get(S_331, N.lamps, ref S[1217]), N.filter, ref S[1218], Lib.g_Boolean)));
_ = J.Set(self, N.gateA, ref S[1220], (J.T(J.Get(S_331, N.gate, ref S[1219])) ? 1d : 0d));
return default(Val);
}
public static Val Weir_38_update(Val self, Val dt_334) { Val G_335 = default(Val);
Val S_336 = default(Val);
Val pl_337 = default(Val);
Val p_338 = default(Val);
G_335 = J.Get(self, N.G, ref S[1221]);
_ = J.Set(self, N.t, ref S[1223], J.Add(J.Get(self, N.t, ref S[1222]), dt_334));
_ = J.M(J.Get(self, N.heart, ref S[1224]), N.update, ref S[1225], dt_334, G_335);
{ Arr t74 = J.It(J.Get(self, N.lamps, ref S[1226])); for (int it74 = 0; it74 < t74.n; it74++) { Val l_342 = t74.a[it74];
{ if (J.Is1(out Val t75, J.Get(l_342, N.lamp, ref S[1227])) && J.NN(out Val t76, J.Get(t75, N.update, ref S[1228]))) { _ = J.CS(t76, t75, dt_334, G_335); }
} } }
if (!J.T(J.M(self, N.here, ref S[1229]))) { return default(Val);
}
S_336 = J.Get(J.Get(G_335, N.state, ref S[1230]), N.weir, ref S[1231]);
pl_337 = J.Get(G_335, N.player, ref S[1232]);
p_338 = J.Get(pl_337, N.pos, ref S[1233]);
Val cW_339 = J.Get(self, N.c, ref S[1234]);
Val isl_340 = J.Get(self, N.isl, ref S[1235]);
_ = J.M(self, N.flow, ref S[1236], dt_334);
_ = J.M(self, N.drawWater, ref S[1237], false);
_ = J.Set(self, N.gateA, ref S[1241], (J.Gn(self, N.gateA, ref S[1238]) + (((J.T(J.Get(S_336, N.gate, ref S[1239])) ? 1d : 0d) - J.Gn(self, N.gateA, ref S[1240])) * Lib.Min(1d, (J.N(dt_334) * 4d)))));
_ = J.Set(J.Get(J.Get(self, N.gateLeaf, ref S[1245]), N.rotation, ref S[1246]), N.y, ref S[1247], (J.Gn(self, N.gateA, ref S[1244]) * 1.5d));
{ bool aboard_343 = J.Eq(J.Get(pl_337, N.standingOn, ref S[1248]), J.Get(self, N.floatPf, ref S[1249]));
double want_344 = (aboard_343 ? (LOCK_H_23 * Lib.Min(1d, (J.N(J.Get(J.Get(J.Get(self, N.nodes, ref S[1250]), N.@lock, ref S[1251]), N.q, ref S[1252])) / 0.98d))) : 0d);
double was_345 = J.Gn(self, N.lockLevel, ref S[1253]);
_ = J.Set(self, N.lockLevel, ref S[1256], (J.Gn(self, N.lockLevel, ref S[1254]) + Lib.Max(((-(aboard_343 ? DRAIN_25 : 2.5d)) * J.N(dt_334)), Lib.Min((FILL_24 * J.N(dt_334)), (want_344 - J.Gn(self, N.lockLevel, ref S[1255]))))));
if (aboard_343) { _ = J.M(G_335, N.hintOnce, ref S[1257], "weir-float", "Your weight seals the drain and the lock fills, but only as high as its share of the spring's water.", 8d);
}
double y_346 = ((J.Yn(J.Get(self, N.lockC, ref S[1258]), ref S[1259]) + 0.3d) + J.Gn(self, N.lockLevel, ref S[1260]));
_ = J.Set(J.Get(self, N.floatPf, ref S[1263]), N.vy, ref S[1264], ((J.Gn(self, N.lockLevel, ref S[1262]) - was_345) / Lib.Max(J.N(dt_334), 0.0001d)));
_ = J.Set(J.Get(self, N.floatPf, ref S[1266]), N.top, ref S[1267], y_346);
_ = J.Set(J.Get(self, N.floatPf, ref S[1269]), N.bottom, ref S[1270], (y_346 - 0.45d));
_ = J.Set(J.Get(J.Get(self, N.@float, ref S[1273]), N.position, ref S[1274]), N.y, ref S[1275], (y_346 - 0.25d));
_ = J.Set(J.Get(J.Get(self, N.lockWater, ref S[1279]), N.scale, ref S[1280]), N.y, ref S[1281], Lib.Max(0.01d, (J.Gn(self, N.lockLevel, ref S[1278]) + 0.2d)));
_ = J.Set(J.Get(J.Get(self, N.lockWater, ref S[1285]), N.position, ref S[1286]), N.y, ref S[1287], ((J.Gn(self, N.lockLevel, ref S[1284]) + 0.2d) / 2d));
}
{ Val q_347 = J.Get(J.Get(J.Get(self, N.nodes, ref S[1288]), N.wheel, ref S[1289]), N.q, ref S[1290]);
_ = J.Set(self, N.wheelA, ref S[1292], (J.Gn(self, N.wheelA, ref S[1291]) + ((J.N(dt_334) * J.N(q_347)) * 2.2d)));
_ = J.Set(J.Get(J.Get(self, N.wheelG, ref S[1296]), N.rotation, ref S[1297]), N.x, ref S[1298], J.Get(self, N.wheelA, ref S[1295]));
Val onBridge_348 = J.M(J.Get(self, N.bridgePfs, ref S[1299]), N.some, ref S[1300], J.F1((_49, f_355) => (J.T(out Val t85, J.Get(f_355, N.solid, ref S[1301])) ? (Val)(J.Eq(J.Get(pl_337, N.standingOn, ref S[1302]), f_355)) : t85)));
Val down_349 = (J.T(out Val t86, (Val)((J.N(q_347) >= WHEEL_Q_29))) ? t86 : J.At(J.Get(S_336, N.lamps, ref S[1303]), 1d));
Val wasA_350 = J.Get(self, N.bridgeA, ref S[1304]);
if (J.T(down_349)) { _ = J.Set(self, N.bridgeA, ref S[1306], Lib.Min(1d, J.N(J.Add(J.Get(self, N.bridgeA, ref S[1305]), (Val)((J.N(dt_334) * 0.7d))))));
} else if (!J.T(onBridge_348)) { _ = J.Set(self, N.bridgeA, ref S[1308], Lib.Max(0d, (J.N(J.Get(self, N.bridgeA, ref S[1307])) - (J.N(dt_334) * 0.35d))));
}

if (((J.N(wasA_350) < 1d) && (J.N(J.Get(self, N.bridgeA, ref S[1310])) >= 1d))) { _ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_input.rumble_8(0.5d, 0.5d, 200d);
}
double ang_351 = ((1d - J.N(J.Get(self, N.bridgeA, ref S[1311]))) * 1.45d);
_ = J.Set(J.Get(J.Get(self, N.bridgeG, ref S[1314]), N.rotation, ref S[1315]), N.x, ref S[1316], ang_351);
{ Arr t88 = J.It(J.Get(self, N.bridgePfs, ref S[1317])); for (int it88 = 0; it88 < t88.n; it88++) { Val f_356 = t88.a[it88];
{ _ = J.Set(f_356, N.solid, ref S[1320], (J.N(J.Get(self, N.bridgeA, ref S[1319])) > 0.97d));
double z_357 = (J.Zn(J.Get(self, N.hinge, ref S[1321]), ref S[1322]) - ((J.Gn(self, N.bridgeLen, ref S[1323]) * J.N(J.Get(f_356, N.t, ref S[1324]))) * Lib.Cos(ang_351)));
double y_358 = (J.Yn(J.Get(self, N.hinge, ref S[1325]), ref S[1326]) + ((J.Gn(self, N.bridgeLen, ref S[1327]) * J.N(J.Get(f_356, N.t, ref S[1328]))) * Lib.Sin(ang_351)));
_ = J.Set(f_356, N.z, ref S[1329], z_357);
_ = J.Set(f_356, N.top, ref S[1331], (J.T(J.Get(f_356, N.solid, ref S[1330])) ? y_358 : (-1000000000d)));
_ = J.Set(f_356, N.bottom, ref S[1333], (J.N(J.Get(f_356, N.top, ref S[1332])) - 0.4d));
} } }
Val tip_352 = J.M(v3_32, N.set, ref S[1334], J.X(J.Get(self, N.hinge, ref S[1335]), ref S[1336]), (J.Yn(J.Get(self, N.hinge, ref S[1337]), ref S[1338]) + (J.Gn(self, N.bridgeLen, ref S[1339]) * Lib.Sin(ang_351))), (J.Zn(J.Get(self, N.hinge, ref S[1340]), ref S[1341]) - (J.Gn(self, N.bridgeLen, ref S[1342]) * Lib.Cos(ang_351))));
Val w0_353 = J.M(J.M(v4_33, N.copy, ref S[1343], J.Get(J.Get(J.Get(self, N.nodes, ref S[1344]), N.wheel, ref S[1345]), N.p, ref S[1346])), N.setY, ref S[1347], (J.Yn(J.Get(J.Get(J.Get(self, N.wheelG, ref S[1348]), N.parent, ref S[1349]), N.position, ref S[1350]), ref S[1351]) + 3.2d));
_ = J.Set(w0_353, N.x, ref S[1353], (J.Xn(w0_353, ref S[1352]) - 2.2d));
Val mid_354 = J.M(J.M(J.M(tip_352, N.clone, ref S[1354]), N.add, ref S[1355], w0_353), N.multiplyScalar, ref S[1356], 0.5d);
_ = J.M(J.Get(J.Get(self, N.chain, ref S[1357]), N.position, ref S[1358]), N.copy, ref S[1359], mid_354);
_ = J.Set(J.Get(J.Get(self, N.chain, ref S[1363]), N.scale, ref S[1364]), N.y, ref S[1365], J.M(tip_352, N.distanceTo, ref S[1362], w0_353));
_ = J.M(J.Get(self, N.chain, ref S[1366]), N.lookAt, ref S[1367], tip_352);
_ = J.M(J.Get(self, N.chain, ref S[1368]), N.rotateX, ref S[1369], (Math.PI / 2d));
}
{ Val q_359 = J.Get(J.M(self, N.edge, ref S[1370], "ns"), N.q, ref S[1371]);
Val sp_360 = J.Get(self, N.spill, ref S[1372]);
double dx_361 = (J.Xn(p_338, ref S[1373]) - J.Xn(cW_339, ref S[1374]));
double dz_362 = (J.Zn(p_338, ref S[1375]) - J.Zn(cW_339, ref S[1376]));
double along_363 = ((dx_361 * J.Xn(J.Get(sp_360, N.dir, ref S[1377]), ref S[1378])) + (dz_362 * J.Zn(J.Get(sp_360, N.dir, ref S[1379]), ref S[1380])));
double lat_364 = (((J.Xn(p_338, ref S[1381]) - J.Xn(J.Get(self, N.behind, ref S[1382]), ref S[1383])) * J.Xn(J.Get(sp_360, N.side, ref S[1384]), ref S[1385])) + ((J.Zn(p_338, ref S[1386]) - J.Zn(J.Get(self, N.behind, ref S[1387]), ref S[1388])) * J.Zn(J.Get(sp_360, N.side, ref S[1389]), ref S[1390])));
if ((((((J.N(q_359) > 0.05d) && (Math.Abs(lat_364) < 2.6d)) && (along_363 > 33.4d)) && (along_363 < (J.Gn(sp_360, N.sheetR, ref S[1392]) + 0.4d))) && (J.Yn(p_338, ref S[1396]) < (J.Yn(J.Get(self, N.behind, ref S[1397]), ref S[1398]) + 4d)))) { double push_365 = ((J.Gn(sp_360, N.sheetR, ref S[1399]) + 0.9d) - along_363);
_ = J.Set(p_338, N.x, ref S[1403], (J.Xn(p_338, ref S[1400]) + (J.Xn(J.Get(sp_360, N.dir, ref S[1401]), ref S[1402]) * push_365)));
_ = J.Set(p_338, N.z, ref S[1407], (J.Zn(p_338, ref S[1404]) + (J.Zn(J.Get(sp_360, N.dir, ref S[1405]), ref S[1406]) * push_365)));
_ = J.Set(J.Get(pl_337, N.vel, ref S[1411]), N.x, ref S[1412], (J.Xn(J.Get(sp_360, N.dir, ref S[1409]), ref S[1410]) * 4d));
_ = J.Set(J.Get(pl_337, N.vel, ref S[1416]), N.z, ref S[1417], (J.Zn(J.Get(sp_360, N.dir, ref S[1414]), ref S[1415]) * 4d));
_ = J.M(G_335, N.hintOnce, ref S[1418], "weir-falls", "The falls drives you back. Something glints behind it: stop the water that feeds it.", 8d);
}
}
{ Val r_366 = J.Get(self, N.raft, ref S[1419]);
Val q_367 = J.Get(J.Get(J.Get(self, N.nodes, ref S[1420]), N.flume, ref S[1421]), N.q, ref S[1422]);
Val was_368 = J.M(J.Get(r_366, N.pos, ref S[1423]), N.clone, ref S[1424]);
_ = J.Set(r_366, N.push, ref S[1426], Lib.Max(0d, (J.N(J.Get(r_366, N.push, ref S[1425])) - (J.N(dt_334) * 4d))));
Val v_369 = J.Add((Val)(((J.N(q_367) >= FLOAT_Q_30) ? (FLUME_V_26 * J.N(q_367)) : 0d)), J.Get(r_366, N.push, ref S[1427]));
bool onRaft_370 = J.Eq(J.Get(pl_337, N.standingOn, ref S[1428]), J.Get(r_366, N.pf, ref S[1429]));
if ((((onRaft_370 && (J.N(q_367) > 0.02d)) && (J.N(q_367) < FLOAT_Q_30)) && (J.N(J.Get(r_366, N.s, ref S[1431])) < 1d))) { _ = J.M(G_335, N.hintOnce, ref S[1432], "weir-shallow", "Too little water runs in the flume to float the raft. Send it more: dam the other channels.", 8d);
}
if (((J.N(J.Get(r_366, N.s, ref S[1435])) >= (J.Gn(self, N.flumeLen, ref S[1436]) + 3.4d)) && onRaft_370)) { _ = J.Set(self, N.round, ref S[1437], true);
}
if (((J.T(J.Get(self, N.round, ref S[1438])) && J.T(J.Get(pl_337, N.grounded, ref S[1439]))) && !J.T(J.Get(pl_337, N.standingOn, ref S[1440])))) { if ((Lib.Hypot((J.Xn(p_338, ref S[1447]) - J.Xn(J.Get(self, N.wIslet, ref S[1448]), ref S[1449])), (J.Zn(p_338, ref S[1450]) - J.Zn(J.Get(self, N.wIslet, ref S[1451]), ref S[1452]))) < 16d)) { _ = J.Set(self, N.round, ref S[1453], false);
} else if ((Lib.Hypot((J.Xn(p_338, ref S[1460]) - J.Gn(isl_340, N.cx, ref S[1461])), (J.Zn(p_338, ref S[1462]) - J.N(J.Get(isl_340, N.cz, ref S[1463])))) < ((J.N(J.Get(isl_340, N.R, ref S[1464])) * J.N(J.Get(isl_340, N.S, ref S[1465]))) + 2d))) { _ = J.Set(self, N.round, ref S[1466], false);
_ = J.Set(self, N.roundAt, ref S[1468], J.Get(G_335, N.time, ref S[1467]));
}

}
if ((J.N(J.Get(r_366, N.s, ref S[1471])) >= (J.Gn(self, N.flumeLen, ref S[1472]) + 3.4d))) { if (!onRaft_370) { _ = J.Set(r_366, N.wait, ref S[1474], J.Add(J.Get(r_366, N.wait, ref S[1473]), dt_334));
if ((J.N(J.Get(r_366, N.wait, ref S[1476])) > 4d)) { _ = J.Set(r_366, N.s, ref S[1477], 0d);
_ = J.Set(r_366, N.wait, ref S[1478], 0d);
_ = J.Set(r_366, N.go, ref S[1479], false);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.flumeA, ref S[1480]), N.clone, ref S[1481]), N.setY, ref S[1482], (J.Yn(J.Get(self, N.flumeA, ref S[1483]), ref S[1484]) + 1d)), J.O(L20, 20d, 14207136d, 3d, 0.6d, 0.4d));
}
}
} else if ((((J.N(q_367) >= FLOAT_Q_30) || (J.N(J.Get(r_366, N.push, ref S[1486])) > 0d)) && (J.T(J.Get(r_366, N.go, ref S[1487])) || onRaft_370))) { _ = J.Set(r_366, N.go, ref S[1488], true);
_ = J.Set(r_366, N.s, ref S[1490], J.Add(J.Get(r_366, N.s, ref S[1489]), (Val)((J.N(v_369) * J.N(dt_334)))));
if (onRaft_370) { _ = J.M(G_335, N.hintOnce, ref S[1491], "weir-raft", "The current carries the raft. More water, faster: dam the other channels. A gust gives it a push.", 8d);
}
}

Val np_371 = J.M(self, N.placeRaft, ref S[1492], J.Get(r_366, N.s, ref S[1493]));
Val pf_372 = J.Get(r_366, N.pf, ref S[1494]);
_ = J.Set(pf_372, N.vx, ref S[1497], ((J.Xn(np_371, ref S[1495]) - J.Xn(was_368, ref S[1496])) / Lib.Max(J.N(dt_334), 0.0001d)));
_ = J.Set(pf_372, N.vz, ref S[1500], ((J.Zn(np_371, ref S[1498]) - J.Zn(was_368, ref S[1499])) / Lib.Max(J.N(dt_334), 0.0001d)));
_ = J.Set(pf_372, N.vy, ref S[1503], ((J.Yn(np_371, ref S[1501]) - J.Yn(was_368, ref S[1502])) / Lib.Max(J.N(dt_334), 0.0001d)));
_ = J.Set(pf_372, N.x, ref S[1505], J.X(np_371, ref S[1504]));
_ = J.Set(pf_372, N.z, ref S[1507], J.Z(np_371, ref S[1506]));
_ = J.Set(pf_372, N.top, ref S[1509], (J.Yn(np_371, ref S[1508]) + 0.55d));
_ = J.Set(pf_372, N.bottom, ref S[1511], (J.Yn(np_371, ref S[1510]) - 0.1d));
_ = J.M(J.Get(J.Get(self, N.flumeWater, ref S[1512]), N.scale, ref S[1513]), N.set, ref S[1514], ((J.N(q_367) > 0.01d) ? (0.4d + (0.6d * Lib.Min(1d, J.N(q_367)))) : 0.001d), 1d, 1d);
}
{ Val q_373 = J.Get(J.Get(J.Get(self, N.nodes, ref S[1515]), N.flume, ref S[1516]), N.q, ref S[1517]);
if ((J.N(q_373) > 0.1d)) { _ = J.Set(self, N.poolLevel, ref S[1519], Lib.Min(1d, (J.Gn(self, N.poolLevel, ref S[1518]) + ((J.N(dt_334) * 0.5d) * J.N(q_373)))));
} else { _ = J.Set(self, N.poolLevel, ref S[1521], Lib.Max(0d, (J.Gn(self, N.poolLevel, ref S[1520]) - (J.N(dt_334) * 0.01d))));
}
_ = J.Set(J.Get(J.Get(self, N.poolWater, ref S[1525]), N.position, ref S[1526]), N.y, ref S[1527], (0.05d + (J.Gn(self, N.poolLevel, ref S[1524]) * 0.5d)));
_ = J.Set(J.Get(self, N.poolWater, ref S[1531]), N.visible, ref S[1532], (J.Gn(self, N.poolLevel, ref S[1530]) > 0.02d));
if ((J.Gn(self, N.steamT, ref S[1534]) > 0d)) { _ = J.Set(self, N.steamT, ref S[1536], (J.Gn(self, N.steamT, ref S[1535]) - J.N(dt_334)));
Val c_374 = J.Get(self, N.poolC, ref S[1537]);
if ((Lib.Random() < (J.N(dt_334) * 30d))) { _ = M_fx.spawn_19(J.M(v3_32, N.set, ref S[1538], (J.Xn(c_374, ref S[1539]) + ((Lib.Random() - 0.5d) * 4d)), (J.Yn(c_374, ref S[1540]) + 0.6d), (J.Zn(c_374, ref S[1541]) + ((Lib.Random() - 0.5d) * 4d))), J.O(L21, 0d, (8d + (Lib.Random() * 6d)), 0d), J.O(L22, 15791352d, 2.2d, 1.1d));
}
if (((((Lib.Hypot((J.Xn(p_338, ref S[1546]) - J.Xn(c_374, ref S[1547])), (J.Zn(p_338, ref S[1548]) - J.Zn(c_374, ref S[1549]))) < 3.8d) && (J.Yn(p_338, ref S[1552]) > (J.Yn(c_374, ref S[1553]) - 0.5d))) && (J.Yn(p_338, ref S[1556]) < (J.Yn(c_374, ref S[1557]) + STEAM_H_28))) && !J.T((J.NN(out Val t94, J.Get(G_335, N.ray, ref S[1558])) ? J.Get(t94, N.riding, ref S[1559]) : default(Val))))) { _ = J.Set(pl_337, N.lift, ref S[1561], Lib.Max(J.N(J.Get(pl_337, N.lift, ref S[1560])), 17d));
_ = J.Set(J.Tmp(out Val t95, J.Get(pl_337, N.vel, ref S[1562])), N.x, ref S[1566], (J.Xn(t95, ref S[1563]) + (((J.Xn(c_374, ref S[1564]) - J.Xn(p_338, ref S[1565])) * J.N(dt_334)) * 3d)));
_ = J.Set(J.Tmp(out Val t96, J.Get(pl_337, N.vel, ref S[1567])), N.z, ref S[1571], (J.Zn(t96, ref S[1568]) + (((J.Zn(c_374, ref S[1569]) - J.Zn(p_338, ref S[1570])) * J.N(dt_334)) * 3d)));
if (J.T(J.Get(pl_337, N.grounded, ref S[1572]))) { _ = J.Set(J.Get(pl_337, N.vel, ref S[1574]), N.y, ref S[1575], 9d);
_ = J.Set(pl_337, N.grounded, ref S[1576], false);
_ = J.Set(pl_337, N.standingOn, ref S[1577], Val.Null);
}
}
}
}
_ = J.M(J.Get(self, N.troughs, ref S[1578]), N.forEach, ref S[1579], J.F2((_50, t_375, i_376) => { Val q_377 = J.Get(J.GetK(J.Get(self, N.nodes, ref S[1580]), ("tr" + J.S(i_376))), N.q, ref S[1581]);
if (((J.N(q_377) > 0.12d) && (J.N(J.Get(t_375, N.fill, ref S[1583])) < 1d))) { _ = J.Set(t_375, N.fill, ref S[1585], Lib.Min(1d, J.N(J.Add(J.Get(t_375, N.fill, ref S[1584]), (Val)(((J.N(dt_334) * J.N(q_377)) * 0.6d))))));
if ((J.N(J.Get(t_375, N.fill, ref S[1587])) >= 1d)) { _ = J.SetK(J.Get(S_336, N.troughs, ref S[1589]), i_376, 1d);
_ = M_audio.sfx_20((Val)("splash"), 0.6d);
_ = J.M(G_335, N.save, ref S[1590]);
}
}
_ = J.Set(J.Get(J.Get(t_375, N.w, ref S[1594]), N.scale, ref S[1595]), N.y, ref S[1596], Lib.Max(0.01d, (J.N(J.Get(t_375, N.fill, ref S[1593])) * 5d)));
_ = J.Set(J.Get(J.Get(t_375, N.w, ref S[1600]), N.position, ref S[1601]), N.y, ref S[1602], (0.2d + (J.N(J.Get(t_375, N.fill, ref S[1599])) * 0.25d)));
return default(Val);
}));
{ double k_378 = 0d;
for (; (k_378 < 6d); k_378++) { { if ((Lib.Random() > (J.N(dt_334) * 20d))) { continue;
}
Val pc_379 = J.At(J.Get(self, N.pieces, ref S[1603]), Math.Floor((Lib.Random() * J.Len(J.Get(self, N.pieces, ref S[1604])))));
if ((J.N(J.Get(J.Get(pc_379, N.e, ref S[1607]), N.q, ref S[1608])) < 0.05d)) { continue;
}
Val d_380 = J.M(J.M(J.M(v4_33, N.copy, ref S[1609], J.Get(pc_379, N.b, ref S[1610])), N.sub, ref S[1611], J.Get(pc_379, N.a, ref S[1612])), N.normalize, ref S[1613]);
_ = M_fx.spawn_19(J.M(J.M(v3_32, N.copy, ref S[1614], J.Get(pc_379, N.a, ref S[1615])), N.setY, ref S[1616], (J.Yn(pc_379, ref S[1617]) + 0.3d)), J.O(L21, (J.Xn(d_380, ref S[1618]) * 4d), 0.3d, (J.Zn(d_380, ref S[1619]) * 4d)), J.O(L22, 15267071d, 0.5d, 0.25d));
} } }
{ Arr t101 = J.It(J.Get(self, N.falls, ref S[1620])); for (int it101 = 0; it101 < t101.n; it101++) { Val f_381 = t101.a[it101];
{ if (((J.N(J.Get(J.Get(f_381, N.e, ref S[1623]), N.q, ref S[1624])) > 0.05d) && (Lib.Random() < (J.N(dt_334) * 8d)))) { _ = M_fx.spawn_19(J.M(J.M(v3_32, N.copy, ref S[1625], J.Get(f_381, N.at, ref S[1626])), N.setY, ref S[1627], ((J.Yn(J.Get(f_381, N.at, ref S[1628]), ref S[1629]) - J.N(J.Get(f_381, N.h, ref S[1630]))) + 0.3d)), J.O(L21, ((Lib.Random() - 0.5d) * 3d), (2d + (Lib.Random() * 2d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L22, 15267071d, 0.6d, 0.4d));
}
} } }
if ((Lib.Random() < (J.N(dt_334) * 10d))) { _ = M_fx.spawn_19(J.M(J.M(v3_32, N.copy, ref S[1631], J.Get(self, N.spring, ref S[1632])), N.setY, ref S[1633], (J.Yn(J.Get(self, N.spring, ref S[1634]), ref S[1635]) + 0.5d)), J.O(L21, ((Lib.Random() - 0.5d) * 1.5d), 2.5d, ((Lib.Random() - 0.5d) * 1.5d)), J.O(L22, 13627135d, 0.7d, 0.3d));
}
Val near_341(Val q_382, double r_383, double dy_384) => (J.T(out Val t102, (J.T(out Val t103, q_382) ? (Val)((Lib.Hypot((J.Xn(p_338, ref S[1640]) - J.Xn(q_382, ref S[1641])), (J.Zn(p_338, ref S[1642]) - J.Zn(q_382, ref S[1643]))) < r_383)) : t103)) ? (Val)((Math.Abs((J.Yn(p_338, ref S[1646]) - J.Yn(q_382, ref S[1647]))) < dy_384)) : t102);
if (J.T(near_341(J.Get(self, N.spring, ref S[1648]), 9d, 6d))) { _ = J.M(G_335, N.hintOnce, ref S[1649], "weir-spring", "The spring splits its water evenly among the channels that are open. Raise a stone (Terra) in a channel's mouth to dam it: while the water presses on a dam, it stands. Three dams at most.", 12d);
}
if ((!J.T(J.At(J.Get(S_336, N.lamps, ref S[1650]), 0d)) && J.T(near_341(J.Get(self, N.lockC, ref S[1651]), 9d, 8d)))) { _ = J.M(G_335, N.hintOnce, ref S[1652], "weir-lock", "The lock fills from the bottom, and its float rises with the water. Only all of the spring's water fills it to the top.", 9d);
}
if ((!J.T(J.At(J.Get(S_336, N.lamps, ref S[1653]), 1d)) && J.T(near_341(J.Get(self, N.hinge, ref S[1654]), 12d, 8d)))) { _ = J.M(G_335, N.hintOnce, ref S[1655], "weir-wheel", "The wheel winds the drawbridge down while at least half of the water turns it. The channel splits again on the terrace above: half of it spills away.", 10d);
}
if ((!J.T(J.At(J.Get(S_336, N.lamps, ref S[1656]), 2d)) && J.T(near_341(J.Get(self, N.gateAt, ref S[1657]), 8d, 4d)))) { _ = J.M(G_335, N.hintOnce, ref S[1658], "weir-gate", "A sluice gate. A gust swings it open or shut. Behind it, the flume runs out to the west islet.", 8d);
}
return default(Val);
}
public static Val mulberry_39(double seed_385) { return Lib.Quick_dice(seed_385);
}
}
}

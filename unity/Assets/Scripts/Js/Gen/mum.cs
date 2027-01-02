// Written by unity/tools/translate from src/mum.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_mum {
static readonly Site[] S = new Site[1435];
static readonly Lit L0 = new Lit(N.x, N.z, N.r, N.top, N.pen);
static readonly Lit L1 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L2 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L3 = new Lit(N.mirror, N.pen, N.yaw);
static readonly Lit L4 = new Lit(N.pen, N.zone, N.yaw);
static readonly Lit L5 = new Lit(N.pen, N.yaw);
static readonly Lit L6 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L7 = new Lit(N.m, N.pf, N.x, N.z, N.k, N.hi);
static readonly Lit L8 = new Lit(N.small);
static readonly Lit L9 = new Lit(N.pen, N.turn, N.yaw);
static readonly Lit L10 = new Lit(N.i, N.pos, N.lamp);
static readonly Lit L11 = new Lit(N.key, N.g, N.body, N.eyes, N.home, N.pos, N.vy, N.yaw0, N.turn, N.turn0, N.vis, N.mirror, N.pen, N.zone, N.awake, N.moved, N.bob, N.near);
static readonly Lit L12 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.mum);
static readonly Lit L13 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.mum);
static readonly Lit L14 = new Lit(N.color);
static readonly Lit L15 = new Lit(N.key, N.pos, N.r, N.g, N.ring, N.pressed);
static readonly Lit L16 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L17 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L18 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L19 = new Lit(N.x0, N.x1, N.z0, N.z1);
public static double PEN_M_19;
public static double SR_20;
public static double SH_21;
public static double COPY_R_22;
public static double PLATE_R_23;
public static double WALL_H_24;
public static double GATE_V_25;
public static double STONE_UP_26;
public static double STONE_DOWN_27;
public static double CAGE_V_28;
public static double GUST_R_29;
public static double FALL_G_30;
public static Val v3_31;
public static Val cf_32;
public static readonly Cls Mum_34 = new Cls("Mum");
static Arr kept217;
static Arr kept218;
static Arr kept219;
static Arr kept220;
static Arr kept221;
static Arr kept222;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; PEN_M_19 = default(double); SR_20 = default(double); SH_21 = default(double); COPY_R_22 = default(double); PLATE_R_23 = default(double); WALL_H_24 = default(double); GATE_V_25 = default(double); STONE_UP_26 = default(double); STONE_DOWN_27 = default(double); CAGE_V_28 = default(double); GUST_R_29 = default(double); FALL_G_30 = default(double); v3_31 = default(Val); cf_32 = default(Val); }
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
PEN_M_19 = 1.25d;
SR_20 = 0.95d;
SH_21 = 3d;
COPY_R_22 = 34d;
PLATE_R_23 = 1.3d;
WALL_H_24 = 14d;
GATE_V_25 = 1.6d;
STONE_UP_26 = 5d;
STONE_DOWN_27 = 2d;
CAGE_V_28 = 1.4d;
GUST_R_29 = 24d;
FALL_G_30 = 30d;
v3_31 = (Val)new Three.Vector3();
cf_32 = (Val)new Three.Vector3();
Mum_34.Setup(default(Val));
Mum_34.ctor = (Fn)J.F1(Mum_34_ctor).o;
Mum_34.Method(N.mummer, J.F3(Mum_34_mummer));
Mum_34.Method(N.plate, J.F3(Mum_34_plate));
Mum_34.Method(N.place, J.F1(Mum_34_place));
Mum_34.Method(N.map, J.F3(Mum_34_map));
Mum_34.Method(N.under, J.F3(Mum_34_under));
Mum_34.Method(N.can, J.F3(Mum_34_can));
Mum_34.Method(N.wake, J.F1(Mum_34_wake));
Mum_34.Method(N.sleep, J.F1(Mum_34_sleep));
Mum_34.Method(N.turn, J.F1(Mum_34_turn));
Mum_34.Method(N.inZone, J.F2(Mum_34_inZone));
Mum_34.Method(N.body, J.F1(Mum_34_body));
Mum_34.Method(N.lampOpen, J.F1(Mum_34_lampOpen));
Mum_34.Method(N.inCourt, J.F1(Mum_34_inCourt));
Mum_34.Method(N.walls, J.F1(Mum_34_walls));
Mum_34.Method(N.look, J.F1(Mum_34_look));
Mum_34.Method(N.aimK, J.F1(Mum_34_aimK));
Mum_34.Method(N.here, J.F0(Mum_34_here));
Mum_34.Method(N.fireAt, J.F2(Mum_34_fireAt));
Mum_34.Method(N.waterAt, J.F2(Mum_34_waterAt));
Mum_34.Method(N.nearest, J.F3(Mum_34_nearest));
Mum_34.Method(N.solidHit, J.F1(Mum_34_solidHit));
Mum_34.Method(N.gust, J.F2(Mum_34_gust));
Mum_34.Method(N.targets, J.F3(Mum_34_targets));
Mum_34.Method(N.pound, J.F0(Mum_34_pound));
Mum_34.Method(N.interact, J.F0(Mum_34_interact));
Mum_34.Method(N.lights, J.F0(Mum_34_lights));
Mum_34.Method(N.lightLamp, J.F1(Mum_34_lightLamp));
Mum_34.Method(N.restore, J.F0(Mum_34_restore));
Mum_34.Method(N.reset, J.F0(Mum_34_reset));
Mum_34.Method(N.clear, J.F2(Mum_34_clear));
Mum_34.Method(N.update, J.F1(Mum_34_update));
return default(Val);
}
public static Val Mum_34_ctor(Val self, Val G_40) { Val s_41 = default(Val);
Val Sc_45 = default(Val);
Val lv_47 = default(Val);
Val W_49 = default(Val);
Val y0_53 = default(Val);
Val wall_55 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_40);
s_41 = J.Get(G_40, N.scene, ref S[1]);
Val st_42 = J.Get(G_40, N.state, ref S[2]);
_ = J.Set(st_42, N.mum, ref S[4], (J.T(out Val t1, J.Get(st_42, N.mum, ref S[3])) ? t1 : (Val)J.O0()));
Val S_43 = J.Get(st_42, N.mum, ref S[5]);
_ = J.Set(S_43, N.lamps, ref S[7], (J.T(out Val t2, J.Get(S_43, N.lamps, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(S_43, N.stage, ref S[9], (J.T(out Val t3, J.Get(S_43, N.stage, ref S[8])) ? t3 : (Val)(0d)));
_ = J.Set(self, N.t, ref S[10], 0d);
_ = J.Set(self, N.lamps, ref S[11], J.A());
_ = J.Set(self, N.mums, ref S[12], J.A());
_ = J.Set(self, N.plates, ref S[13], J.A());
_ = J.Set(self, N.decks, ref S[14], J.A());
_ = J.Set(self, N.feat, ref S[15], false);
_ = J.Set(self, N.last, ref S[16], Val.Null);
_ = J.Set(self, N.walking, ref S[17], 0d);
Val isl_44 = J.Set(self, N.isl, ref S[20], J.M(M_world.ISLANDS_128, N.find, ref S[18], J.F1((_2, i_60) => (Val)(J.Eq(J.Get(i_60, N.id, ref S[19]), (Val)("mum"))))));
Sc_45 = J.Get(isl_44, N.S, ref S[21]);
Val WI_46 = J.M(M_world.ISLANDS_128, N.find, ref S[22], J.F1((_3, i_61) => (Val)(J.Eq(J.Get(i_61, N.id, ref S[23]), (Val)("mumW")))));
lv_47 = J.Set(self, N.lv, ref S[28], J.F1((_4, o_62) => { _ = J.Set(J.Get(o_62, N.userData, ref S[25]), N.level, ref S[26], "mum");
_ = J.M(s_41, N.add, ref S[27], o_62);
return o_62;
}));
Val L_48(double c_63, Val p5_1) { Val o_64 = J.Def(p5_1) ? p5_1 : (Val)J.O0();
return M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, c_63).Put(N.flatShading, true).Spread(o_64))); }
_ = J.Set(self, N.bronzeM, ref S[29], L_48(9071162d, default(Val)));
_ = J.Set(self, N.robeM, ref S[30], L_48(6965818d, default(Val)));
_ = J.Set(self, N.goldM, ref S[31], L_48(15253600d, default(Val)));
_ = J.Set(self, N.silverM, ref S[32], L_48(14212324d, default(Val)));
_ = J.Set(self, N.stoneM, ref S[33], L_48(10128504d, default(Val)));
_ = J.Set(self, N.darkM, ref S[34], L_48(4735022d, default(Val)));
_ = J.Set(self, N.woodM, ref S[35], L_48(8018490d, default(Val)));
_ = J.Set(self, N.ironM, ref S[36], L_48(4868690d, default(Val)));
_ = J.Set(self, N.hedgeM, ref S[37], L_48(5143098d, default(Val)));
_ = J.Set(self, N.ribbonM, ref S[38], J.A(L_48(13126218d, default(Val)), L_48(4881096d, default(Val)), L_48(15253600d, default(Val)), L_48(6991946d, default(Val))));
W_49 = J.Set(self, N.W, ref S[45], J.F3((_6, dx_65, dz_66, p6_2) => { Val yRef_67 = J.Def(p6_2) ? p6_2 : (Val)((J.Yn(M_world.MUM_55, ref S[39]) + 30d));
Val p_68 = (Val)new Three.Vector3(J.Add(J.X(M_world.MUM_55, ref S[40]), dx_65), 0d, J.Add(J.Z(M_world.MUM_55, ref S[41]), dz_66));
_ = J.Set(p_68, N.y, ref S[44], M_world.groundAt_145(J.Xn(p_68, ref S[42]), J.Zn(p_68, ref S[43]), J.N(yRef_67)));
return p_68;
}));
Val Lp_50 = J.Set(self, N.Lp, ref S[46], J.F2((_7, lx_69, lz_70) => J.C(W_49, (J.N(lx_69) * J.N(Sc_45)), (J.N(lz_70) * J.N(Sc_45)))));
Val edge_51(Val from_71, double dx_72, double dz_73) { Val last_74 = J.M(from_71, N.clone, ref S[47]);
{ double k_75 = 1d;
for (; (k_75 < 400d); k_75++) { { double x_76 = (J.Xn(from_71, ref S[48]) + ((dx_72 * k_75) * 0.5d));
double z_77 = (J.Zn(from_71, ref S[49]) + ((dz_73 * k_75) * 0.5d));
double y_78 = M_world.groundAt_145(x_76, z_77, (J.Yn(last_74, ref S[50]) + 3d));
if (((y_78 == (-double.PositiveInfinity)) || (y_78 < (J.Yn(last_74, ref S[52]) - 6d)))) { break;
}
_ = (last_74 = (Val)new Three.Vector3(x_76, y_78, z_77));
} } }
return last_74;
}
Val on_52(Val I_79, double dx_80, double dz_81) { Val p_82 = (Val)new Three.Vector3((J.Gn(I_79, N.cx, ref S[53]) + dx_80), 0d, J.Add(J.Get(I_79, N.cz, ref S[54]), (Val)(dz_81)));
_ = J.Set(p_82, N.y, ref S[58], M_world.groundAt_145(J.Xn(p_82, ref S[55]), J.Zn(p_82, ref S[56]), (J.Gn(I_79, N.cy, ref S[57]) + 8d)));
return p_82;
}
y0_53 = J.Set(self, N.y0, ref S[61], J.Add(J.Y(M_world.MUM_55, ref S[59]), J.Get(M_world.MF_100, N.@base, ref S[60])));
Val box_54(double w_83, Val h_84, double d_85, Val m_86, double x_87, Val y_88, double z_89, double ry_90) { Val b_91 = J.C(lv_47, (Val)new Three.Mesh((Val)new Three.BoxGeometry(w_83, h_84, d_85), m_86));
_ = J.M(J.Get(b_91, N.position, ref S[62]), N.set, ref S[63], x_87, y_88, z_89);
_ = J.Set(J.Get(b_91, N.rotation, ref S[65]), N.y, ref S[66], ry_90);
_ = J.Set(b_91, N.castShadow, ref S[68], J.Set(b_91, N.receiveShadow, ref S[67], true));
return b_91;
}
wall_55 = J.Set(self, N.wallSeg, ref S[80], J.F5((_11, a_92, b_93, h_94, m_95, col_96) => { double dx_97 = (J.Xn(b_93, ref S[69]) - J.Xn(a_92, ref S[70]));
double dz_98 = (J.Zn(b_93, ref S[71]) - J.Zn(a_92, ref S[72]));
double len_99 = Lib.Hypot(dx_97, dz_98);
_ = box_54((len_99 + 0.5d), h_94, 0.5d, m_95, ((J.Xn(a_92, ref S[73]) + J.Xn(b_93, ref S[74])) / 2d), (Val)((J.N(J.Add(y0_53, (Val)((J.N(h_94) / 2d)))) - 0.1d)), ((J.Zn(a_92, ref S[75]) + J.Zn(b_93, ref S[76])) / 2d), Lib.Atan2((-dz_98), dx_97));
if (J.T(col_96)) { { double k_100 = 0d;
for (; (k_100 <= Math.Ceiling((len_99 / 1.2d))); k_100++) { { double u_101 = (k_100 / Math.Ceiling((len_99 / 1.2d)));
_ = J.M(M_world.colliders_155, N.push, ref S[77], J.O(L0, (J.Xn(a_92, ref S[78]) + (dx_97 * u_101)), (J.Zn(a_92, ref S[79]) + (dz_98 * u_101)), 0.45d, J.Add(y0_53, h_94), true));
} } }
}
return default(Val);
}));
Val fence_56(Val R_102, Val p12_1) { Val m_103 = J.Def(p12_1) ? p12_1 : J.Get(self, N.woodM, ref S[81]);
Val c_104 = J.M(J.A(J.A(J.Get(R_102, N.x0, ref S[82]), J.Get(R_102, N.z0, ref S[83])), J.A(J.Get(R_102, N.x1, ref S[84]), J.Get(R_102, N.z0, ref S[85])), J.A(J.Get(R_102, N.x1, ref S[86]), J.Get(R_102, N.z1, ref S[87])), J.A(J.Get(R_102, N.x0, ref S[88]), J.Get(R_102, N.z1, ref S[89]))), N.map, ref S[90], J.F1((_13, p13_0) => { Val x_105 = J.At(p13_0, 0d);
Val z_106 = J.At(p13_0, 1d);
return (Val)new Three.Vector3(x_105, y0_53, z_106); }));
{ double k_107 = 0d;
for (; (k_107 < 4d); k_107++) { { _ = J.C(wall_55, J.At(c_104, k_107), J.At(c_104, ((k_107 + 1d) % 4d)), 1.1d, m_103, true);
} } }
return default(Val);
}
Val wr_57(double x0_108, double x1_109, double z0_110, double z1_111) => rect_33((J.Xn(M_world.MUM_55, ref S[91]) + x0_108), (J.Xn(M_world.MUM_55, ref S[92]) + x1_109), (J.Zn(M_world.MUM_55, ref S[93]) + z0_110), (J.Zn(M_world.MUM_55, ref S[94]) + z1_111));
{ double gx_115 = default(double);
double gz_116 = default(double);
Val c_112 = J.Set(self, N.court, ref S[99], J.C(Lp_50, J.X(J.Get(M_world.MF_100, N.court, ref S[95]), ref S[96]), J.Z(J.Get(M_world.MF_100, N.court, ref S[97]), ref S[98])));
double R_113 = J.Set(self, N.courtR, ref S[102], (J.Gn(J.Get(M_world.MF_100, N.court, ref S[100]), N.r, ref S[101]) * J.N(Sc_45)));
double n_114 = 40d;
_ = J.Set(self, N.gapA, ref S[103], (2.4d / R_113));
{ double k_119 = 0d;
for (; (k_119 < n_114); k_119++) { { double a_120 = (((k_119 + 0.5d) / n_114) * 6.283d);
double d_121 = Lib.Atan2(Lib.Sin((a_120 - Math.PI)), Lib.Cos((a_120 - Math.PI)));
if ((Math.Abs(d_121) < (J.Gn(self, N.gapA, ref S[105]) + 0.06d))) { continue;
}
_ = box_54((((R_113 * 6.283d) / n_114) + 0.15d), (Val)(WALL_H_24), 1.4d, J.Get(self, N.stoneM, ref S[106]), (J.Xn(c_112, ref S[107]) + (Lib.Cos(a_120) * R_113)), (Val)((J.N(J.Add(y0_53, (Val)((WALL_H_24 / 2d)))) - 0.5d)), (J.Zn(c_112, ref S[108]) + (Lib.Sin(a_120) * R_113)), ((-a_120) + (Math.PI / 2d)));
if (J.T((k_119 % 2d))) { _ = box_54(1d, (Val)(1d), 1.6d, J.Get(self, N.stoneM, ref S[109]), (J.Xn(c_112, ref S[110]) + (Lib.Cos(a_120) * R_113)), J.Add(y0_53, (Val)(WALL_H_24)), (J.Zn(c_112, ref S[111]) + (Lib.Sin(a_120) * R_113)), ((-a_120) + (Math.PI / 2d)));
}
_ = J.M(M_world.colliders_155, N.push, ref S[112], J.O(L1, (J.Xn(c_112, ref S[113]) + (Lib.Cos(a_120) * R_113)), (J.Zn(c_112, ref S[114]) + (Lib.Sin(a_120) * R_113)), 1.1d, J.Add(y0_53, (Val)(WALL_H_24))));
} } }
gx_115 = (J.Xn(c_112, ref S[115]) - R_113);
gz_116 = J.Zn(c_112, ref S[116]);
_ = J.Set(self, N.gateAt, ref S[117], (Val)new Three.Vector3(gx_115, y0_53, gz_116));
_ = J.Set(self, N.gateK, ref S[118], 0d);
{ Arr t6 = (kept217 ??= J.It(J.A((-1d), 1d))); for (int it6 = 0; it6 < t6.n; it6++) { Val e_122 = t6.a[it6];
{ _ = box_54(1.6d, (Val)((WALL_H_24 + 1.5d)), 1.8d, J.Get(self, N.darkM, ref S[119]), gx_115, (Val)((J.N(J.Add(y0_53, (Val)(((WALL_H_24 + 1.5d) / 2d)))) - 0.5d)), (gz_116 + (J.N(e_122) * 2.7d)), 0d);
} } }
Val pc_117 = J.Set(self, N.portcullis, ref S[120], J.C(lv_47, (Val)new Three.Group()));
_ = J.M(J.Get(pc_117, N.position, ref S[121]), N.set, ref S[122], gx_115, y0_53, gz_116);
{ double k_123 = (-2d);
for (; (k_123 <= 2d); k_123++) { { Val b_124 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.18d, 5d, 0.18d), J.Get(self, N.ironM, ref S[123]));
_ = J.M(J.Get(b_124, N.position, ref S[124]), N.set, ref S[125], 0d, 2.5d, (k_123 * 0.95d));
_ = J.M(pc_117, N.add, ref S[126], b_124);
} } }
{ Arr t7 = (kept218 ??= J.It(J.A(1d, 2.6d, 4.2d))); for (int it7 = 0; it7 < t7.n; it7++) { Val y_125 = t7.a[it7];
{ Val b_126 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.16d, 0.16d, 4.4d), J.Get(self, N.ironM, ref S[127]));
_ = J.Set(J.Get(b_126, N.position, ref S[129]), N.y, ref S[130], y_125);
_ = J.M(pc_117, N.add, ref S[131], b_126);
} } }
_ = J.Set(self, N.gateCols, ref S[134], J.M(J.A((-1.4d), 0d, 1.4d), N.map, ref S[132], J.F1((_15, dz_127) => { Val cc_128 = J.O(L2, gx_115, J.Add((Val)(gz_116), dz_127), 0.8d, J.Add(y0_53, (Val)(5d)), (J.N(y0_53) - 1d));
_ = J.M(M_world.colliders_155, N.push, ref S[133], cc_128);
return cc_128;
})));
Val yr_118 = J.Set(self, N.yardE, ref S[135], wr_57(22d, 38d, 6d, 20d));
_ = fence_56(yr_118, default(Val));
_ = J.Set(self, N.mE, ref S[137], J.M(self, N.mummer, ref S[136], "E", J.C(W_49, 24d, 8d), J.O(L3, "z", J.A(yr_118), Math.PI)));
_ = J.Set(self, N.plateE, ref S[139], J.M(self, N.plate, ref S[138], "E", J.C(W_49, 36.6d, 18.6d)));
}
{ double ox_133 = default(double);
double oz_134 = default(double);
double gz_129 = (-38d);
double gx0_130 = (-12d);
double gx1_131 = 32d;
_ = J.Set(self, N.gallery, ref S[140], wr_57(gx0_130, gx1_131, (gz_129 - 1.3d), (gz_129 + 1.3d)));
{ double x_137 = gx0_130;
for (; (x_137 < gx1_131); _ = (x_137 += 2d)) { { _ = box_54(1.9d, (Val)(0.12d), 2.5d, J.Get(self, N.stoneM, ref S[141]), ((J.Xn(M_world.MUM_55, ref S[142]) + x_137) + 1d), J.Add(y0_53, (Val)(0.02d)), (J.Zn(M_world.MUM_55, ref S[143]) + gz_129), 0d);
} } }
{ Arr t9 = (kept219 ??= J.It(J.A((-1d), 1d))); for (int it9 = 0; it9 < t9.n; it9++) { Val e_138 = t9.a[it9];
{ { double x_139 = gx0_130;
for (; (x_139 <= gx1_131); _ = (x_139 += 4d)) { { _ = box_54(0.22d, (Val)(1.1d), 0.22d, J.Get(self, N.woodM, ref S[144]), (J.Xn(M_world.MUM_55, ref S[145]) + x_139), J.Add(y0_53, (Val)(0.55d)), ((J.Zn(M_world.MUM_55, ref S[146]) + gz_129) + (J.N(e_138) * 1.5d)), 0d);
if ((x_139 < gx1_131)) { _ = box_54(4d, (Val)(0.08d), 0.08d, J.At(J.Get(self, N.ribbonM, ref S[147]), (double)(J.I((x_139 / 4d)) & J.I(3d))), ((J.Xn(M_world.MUM_55, ref S[148]) + x_139) + 2d), J.Add(y0_53, (Val)(1d)), ((J.Zn(M_world.MUM_55, ref S[149]) + gz_129) + (J.N(e_138) * 1.5d)), 0d);
}
} } }
} } }
Val O_132 = J.Set(self, N.mazeO, ref S[150], J.C(W_49, (-8d), (-46d)));
ox_133 = J.Xn(O_132, ref S[151]);
oz_134 = J.Zn(O_132, ref S[152]);
Val at_135 = J.F2((_16, x_140, z_141) => (Val)new Three.Vector3(J.Add((Val)(ox_133), x_140), y0_53, J.Add((Val)(oz_134), z_141)));
_ = J.Set(self, N.maze, ref S[153], J.A(rect_33((ox_133 - 1.5d), (ox_133 + 15.5d), (oz_134 - 1.5d), (oz_134 + 1.5d)), rect_33((ox_133 + 12.5d), (ox_133 + 15.5d), (oz_134 - 11.5d), (oz_134 + 1.5d)), rect_33((ox_133 - 1.5d), (ox_133 + 15.5d), (oz_134 - 11.5d), (oz_134 - 8.5d))));
{ Arr t10 = J.It(J.A(J.A(J.A((-1.5d), 1.5d), J.A(15.5d, 1.5d)), J.A(J.A((-1.5d), (-1.5d)), J.A((-1.5d), 1.5d)), J.A(J.A((-1.5d), (-1.5d)), J.A(12.5d, (-1.5d))), J.A(J.A(15.5d, (-11.5d)), J.A(15.5d, 1.5d)), J.A(J.A(12.5d, (-8.5d)), J.A(12.5d, (-1.5d))), J.A(J.A((-1.5d), (-8.5d)), J.A(12.5d, (-8.5d))), J.A(J.A((-1.5d), (-11.5d)), J.A((-1.5d), (-8.5d))), J.A(J.A((-1.5d), (-11.5d)), J.A(15.5d, (-11.5d))))); for (int it10 = 0; it10 < t10.n; it10++) { Val a_142 = J.At(t10.a[it10], 0d);
Val b_143 = J.At(t10.a[it10], 1d);
{ _ = J.C(wall_55, J.CSN(at_135, default(Val), J.A0().AddAll(a_142)), J.CSN(at_135, default(Val), J.A0().AddAll(b_143)), 1.2d, J.Get(self, N.hedgeM, ref S[154]), true);
} } }
_ = box_54(13.6d, (Val)(0.9d), 6.6d, J.Get(self, N.hedgeM, ref S[155]), (ox_133 + 5.5d), J.Add(y0_53, (Val)(0.35d)), (oz_134 - 5d), 0d);
_ = J.Set(self, N.mN, ref S[159], J.M(self, N.mummer, ref S[156], "N", J.C(at_135, 0d, 0d), J.O(L4, J.Get(self, N.maze, ref S[157]), J.Get(self, N.gallery, ref S[158]), Math.PI)));
_ = J.Set(self, N.plateN, ref S[161], J.M(self, N.plate, ref S[160], "N", J.C(at_135, 0d, (-10d))));
Val cp_136 = J.Set(self, N.cageAt, ref S[162], J.C(W_49, 35d, gz_129));
_ = J.Set(self, N.cageK, ref S[163], 0d);
}
{ Val yr_144 = J.Set(self, N.yardW, ref S[164], wr_57((-56d), (-32d), (-6d), 14d));
_ = fence_56(yr_144, default(Val));
_ = J.Set(self, N.mA, ref S[166], J.M(self, N.mummer, ref S[165], "A", J.C(W_49, (-52d), 0d), J.O(L5, J.A(yr_144), (Math.PI / 2d))));
_ = J.Set(self, N.mB, ref S[168], J.M(self, N.mummer, ref S[167], "B", J.C(W_49, (-36d), 8d), J.O(L3, "x", J.A(yr_144), ((-Math.PI) / 2d))));
_ = J.Set(self, N.plateA, ref S[170], J.M(self, N.plate, ref S[169], "A", J.C(W_49, (-33.6d), (-4.6d))));
_ = J.Set(self, N.plateB, ref S[172], J.M(self, N.plate, ref S[171], "B", J.C(W_49, (-54.4d), 12.6d)));
Val e_145 = J.Set(self, N.edgeW, ref S[173], edge_51(J.C(W_49, (-44d), 4d), (-1d), 0d));
double iy_146 = J.Yn(on_52(WI_46, (J.N(J.Get(WI_46, N.R, ref S[174])) - 2d), 0d), ref S[175]);
double x1_147 = (J.N(J.Add(J.Get(WI_46, N.cx, ref S[176]), J.Get(WI_46, N.R, ref S[177]))) - 1.5d);
double n_148 = Lib.Max(2d, Lib.Round((((J.Xn(e_145, ref S[178]) - 2d) - x1_147) / 3.6d)));
_ = J.Set(self, N.stones, ref S[179], J.A());
_ = J.Set(self, N.stonesK, ref S[180], 0d);
{ double k_149 = 0d;
for (; (k_149 <= n_148); k_149++) { { double x_150 = ((J.Xn(e_145, ref S[181]) - 2d) - ((((J.Xn(e_145, ref S[182]) - 2d) - x1_147) * k_149) / n_148));
double z_151 = (J.Zn(e_145, ref S[183]) + (((J.N(J.Get(WI_46, N.cz, ref S[184])) - J.Zn(e_145, ref S[185])) * k_149) / n_148));
Val m_152 = J.C(lv_47, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.75d, 1.4d, 1.2d, 8d), J.Get(self, N.stoneM, ref S[186])));
_ = J.Set(m_152, N.castShadow, ref S[188], J.Set(m_152, N.receiveShadow, ref S[187], true));
Val pf_153 = J.O(L6, x_150, z_151, 1.75d, (J.N(y0_53) - 7d), (J.N(y0_53) - 7.4d), true);
_ = J.M(J.Get(G_40, N.platforms, ref S[189]), N.push, ref S[190], pf_153);
_ = J.M(J.Get(self, N.stones, ref S[191]), N.push, ref S[192], J.O(L7, m_152, pf_153, x_150, z_151, k_149, (((J.Yn(e_145, ref S[193]) + (((iy_146 - J.Yn(e_145, ref S[194])) * k_149) / n_148)) - 0.1d) - ((k_149 % 2d) * 0.12d))));
} } }
}
{ Val T_154 = J.Get(M_world.MF_100, N.tor, ref S[195]);
Val c_155 = J.Set(self, N.tor, ref S[198], J.C(Lp_50, J.X(T_154, ref S[196]), J.Z(T_154, ref S[197])));
double R_156 = (J.Gn(T_154, N.r, ref S[199]) * J.N(Sc_45));
Val top_157 = J.Set(self, N.torTop, ref S[201], J.Add(y0_53, J.Get(T_154, N.h, ref S[200])));
double n_158 = Math.Ceiling((((R_156 + 0.75d) * 6.283d) / 1.2d));
{ double k_161 = 0d;
for (; (k_161 < n_158); k_161++) { { double a_162 = ((k_161 / n_158) * 6.283d);
_ = J.M(M_world.colliders_155, N.push, ref S[202], J.O(L1, (J.Xn(c_155, ref S[203]) + (Lib.Cos(a_162) * (R_156 + 0.75d))), (J.Zn(c_155, ref S[204]) + (Lib.Sin(a_162) * (R_156 + 0.75d))), 0.8d, (J.N(top_157) - 0.5d)));
} } }
_ = J.Set(self, N.mT, ref S[218], J.M(self, N.mummer, ref S[205], "T", J.C(W_49, (((J.Xn(c_155, ref S[206]) - J.Xn(M_world.MUM_55, ref S[207])) - R_156) - 3.6d), (J.Zn(c_155, ref S[208]) - J.Zn(M_world.MUM_55, ref S[209]))), J.O(L5, J.A(wr_57(((J.Xn(c_155, ref S[210]) - J.Xn(M_world.MUM_55, ref S[211])) - 10d), ((J.Xn(c_155, ref S[212]) - J.Xn(M_world.MUM_55, ref S[213])) + 10d), ((J.Zn(c_155, ref S[214]) - J.Zn(M_world.MUM_55, ref S[215])) - 10d), ((J.Zn(c_155, ref S[216]) - J.Zn(M_world.MUM_55, ref S[217])) + 10d))), (Math.PI / 2d))));
Val at_159 = J.Set(self, N.blossomAt, ref S[221], J.M(J.M(c_155, N.clone, ref S[219]), N.setY, ref S[220], J.Add(top_157, (Val)(1.1d))));
Val Q_160 = J.Get(G_40, N.quests, ref S[222]);
_ = J.SetK(J.Get(Q_160, N.blossoms, ref S[224]), "mum-tor", J.New((Val)M_quests.Blossom_17, "mum-tor", "mum", at_159, s_41));
_ = J.M(J.GetK(J.Get(Q_160, N.blossoms, ref S[225]), "mum-tor"), N.show, ref S[226], true);
_ = J.Set(Q_160, N.all, ref S[228], Lib.Object_values(J.Get(Q_160, N.blossoms, ref S[227])));
}
{ double sx_164 = default(double);
double sz_165 = default(double);
Val c_163 = J.Set(self, N.stageAt, ref S[233], J.C(Lp_50, J.X(J.Get(M_world.MF_100, N.stage, ref S[229]), ref S[230]), J.Z(J.Get(M_world.MF_100, N.stage, ref S[231]), ref S[232])));
sx_164 = (J.Xn(c_163, ref S[234]) - J.Xn(M_world.MUM_55, ref S[235]));
sz_165 = (J.Zn(c_163, ref S[236]) - J.Zn(M_world.MUM_55, ref S[237]));
_ = box_54(16d, (Val)(0.24d), 8d, J.Get(self, N.woodM, ref S[238]), J.Xn(c_163, ref S[239]), J.Add(y0_53, (Val)(0.02d)), (J.Zn(c_163, ref S[240]) - 1d), 0d);
_ = box_54(16.4d, (Val)(4.5d), 0.4d, J.Get(self, N.robeM, ref S[241]), J.Xn(c_163, ref S[242]), J.Add(y0_53, (Val)(2.2d)), (J.Zn(c_163, ref S[243]) - 5.2d), 0d);
{ Arr t12 = (kept220 ??= J.It(J.A((-1d), 1d))); for (int it12 = 0; it12 < t12.n; it12++) { Val e_167 = t12.a[it12];
{ _ = box_54(0.4d, (Val)(5d), 0.4d, J.Get(self, N.woodM, ref S[244]), (J.Xn(c_163, ref S[245]) + (J.N(e_167) * 8d)), J.Add(y0_53, (Val)(2.4d)), (J.Zn(c_163, ref S[246]) - 5d), 0d);
} } }
Val pen_166 = J.Set(self, N.stagePen, ref S[247], wr_57((sx_164 - 9d), (sx_164 + 9d), (sz_165 - 4.6d), (sz_165 + 5d)));
{ Arr t13 = J.It(J.A(J.A(J.A((sx_164 - 9d), (sz_165 - 4.6d)), J.A((sx_164 - 9d), (sz_165 + 5d))), J.A(J.A((sx_164 - 9d), (sz_165 + 5d)), J.A((sx_164 + 9d), (sz_165 + 5d))), J.A(J.A((sx_164 + 9d), (sz_165 + 5d)), J.A((sx_164 + 9d), (sz_165 - 4.6d))))); for (int it13 = 0; it13 < t13.n; it13++) { Val a_168 = J.At(t13.a[it13], 0d);
Val b_169 = J.At(t13.a[it13], 1d);
{ _ = J.C(wall_55, J.CSN(W_49, default(Val), J.A0().AddAll(a_168)), J.CSN(W_49, default(Val), J.A0().AddAll(b_169)), 0.5d, J.At(J.Get(self, N.ribbonM, ref S[248]), 0d), false);
} } }
_ = J.Set(self, N.marks, ref S[251], J.M(J.A((-4d), 0d, 4d), N.map, ref S[249], J.F2((_17, dx_170, i_171) => J.M(self, N.plate, ref S[250], ("S" + J.S(i_171)), J.C(W_49, J.Add((Val)(sx_164), dx_170), (sz_165 - 3.4d)), J.O(L8, true)))));
_ = J.Set(self, N.cast3, ref S[255], J.A(J.M(self, N.mummer, ref S[252], "S0", J.C(W_49, (sx_164 - 6.5d), (sz_165 + 2d)), J.O(L5, J.A(pen_166), 0d)), J.M(self, N.mummer, ref S[253], "S1", J.C(W_49, sx_164, (sz_165 + 2.5d)), J.O(L3, "z", J.A(pen_166), 0d)), J.M(self, N.mummer, ref S[254], "S2", J.C(W_49, (sx_164 + 6.5d), (sz_165 + 2d)), J.O(L9, J.A(pen_166), 1d, 0d))));
_ = J.Set(self, N.marloAt, ref S[256], J.C(W_49, (sx_164 - 11d), (sz_165 + 1d)));
}
Val beacon_58(double i_172, Val p_173) { Val g_174 = J.C(lv_47, (Val)new Three.Group());
_ = J.M(J.Get(g_174, N.position, ref S[257]), N.copy, ref S[258], p_173);
Val b0_175 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1d, 1.2d, 1.4d, 8d), J.Get(self, N.stoneM, ref S[259]));
_ = J.Set(J.Get(b0_175, N.position, ref S[261]), N.y, ref S[262], 0.7d);
_ = J.Set(b0_175, N.castShadow, ref S[263], true);
_ = J.M(g_174, N.add, ref S[264], b0_175);
Val b1_176 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.4d, 0.5d, 1.6d, 6d), J.Get(self, N.bronzeM, ref S[265]));
_ = J.Set(J.Get(b1_176, N.position, ref S[267]), N.y, ref S[268], 2.2d);
_ = J.M(g_174, N.add, ref S[269], b1_176);
_ = J.M(M_world.colliders_155, N.push, ref S[270], J.O(L1, J.X(p_173, ref S[271]), J.Z(p_173, ref S[272]), 1d, (J.Yn(p_173, ref S[273]) + 3d)));
Val b_177 = J.New((Val)M_entities.Brazier_59, ("mum" + J.S(i_172)), J.M(J.M(p_173, N.clone, ref S[274]), N.setY, ref S[275], (J.Yn(p_173, ref S[276]) + 3d)), s_41);
_ = J.Set(J.Get(J.Get(b_177, N.obj, ref S[279]), N.userData, ref S[280]), N.level, ref S[281], "mum");
_ = J.SetK(J.Get(self, N.lamps, ref S[286]), i_172, J.O(L10, i_172, J.M(J.M(p_173, N.clone, ref S[283]), N.setY, ref S[284], (J.Yn(p_173, ref S[285]) + 3d)), b_177));
return default(Val);
}
_ = beacon_58(0d, J.M(J.M(J.Get(self, N.court, ref S[287]), N.clone, ref S[288]), N.setY, ref S[289], y0_53));
_ = beacon_58(1d, J.M(J.M(J.Get(self, N.cageAt, ref S[290]), N.clone, ref S[291]), N.setY, ref S[292], y0_53));
_ = beacon_58(2d, on_52(WI_46, (-3d), (-2.5d)));
{ Val cg_178 = J.Set(self, N.cage, ref S[293], J.C(lv_47, (Val)new Three.Group()));
_ = J.M(J.M(J.Get(cg_178, N.position, ref S[294]), N.copy, ref S[295], J.Get(self, N.cageAt, ref S[296])), N.setY, ref S[297], y0_53);
{ double k_181 = 0d;
for (; (k_181 < 10d); k_181++) { { double a_182 = ((k_181 / 10d) * 6.283d);
Val b_183 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.07d, 0.07d, 4.4d, 4d), J.Get(self, N.ironM, ref S[298]));
_ = J.M(J.Get(b_183, N.position, ref S[299]), N.set, ref S[300], (Lib.Cos(a_182) * 1.6d), 2.2d, (Lib.Sin(a_182) * 1.6d));
_ = J.M(cg_178, N.add, ref S[301], b_183);
} } }
Val lid_179 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(1.9d, 1.2d, 10d), J.Get(self, N.ironM, ref S[302]));
_ = J.Set(J.Get(lid_179, N.position, ref S[304]), N.y, ref S[305], 4.9d);
_ = J.M(cg_178, N.add, ref S[306], lid_179);
Val chain_180 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.05d, 0.05d, 6d, 4d), J.Get(self, N.ironM, ref S[307]));
_ = J.Set(J.Get(chain_180, N.position, ref S[309]), N.y, ref S[310], 8.4d);
_ = J.M(cg_178, N.add, ref S[311], chain_180);
}
{ Val R_184 = mulberry_35(4637d);
{ Arr t20 = (kept221 ??= J.It(J.A(J.A((-6d), 22d), J.A(24d, 34d), J.A((-40d), 26d), J.A(44d, 18d)))); for (int it20 = 0; it20 < t20.n; it20++) { Val dx_186 = J.At(t20.a[it20], 0d);
Val dz_187 = J.At(t20.a[it20], 1d);
{ Val p_188 = J.C(W_49, dx_186, dz_187);
if ((J.Yn(p_188, ref S[312]) == (-double.PositiveInfinity))) { continue;
}
_ = box_54(0.3d, (Val)(7d), 0.3d, J.Get(self, N.woodM, ref S[313]), J.Xn(p_188, ref S[314]), (Val)((J.Yn(p_188, ref S[315]) + 3.5d)), J.Zn(p_188, ref S[316]), 0d);
{ double k_189 = 0d;
for (; (k_189 < 4d); k_189++) { { double a_190 = ((k_189 / 4d) * 6.283d);
Val r_191 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.04d, 0.04d, 6.6d, 3d), J.At(J.Get(self, N.ribbonM, ref S[317]), k_189));
_ = J.M(J.Get(r_191, N.position, ref S[318]), N.set, ref S[319], (J.Xn(p_188, ref S[320]) + (Lib.Cos(a_190) * 1.4d)), (J.Yn(p_188, ref S[321]) + 3.6d), (J.Zn(p_188, ref S[322]) + (Lib.Sin(a_190) * 1.4d)));
_ = J.M(J.Get(r_191, N.rotation, ref S[323]), N.set, ref S[324], (Lib.Sin(a_190) * 0.22d), 0d, ((-Lib.Cos(a_190)) * 0.22d));
_ = J.C(lv_47, r_191);
} } }
_ = J.M(M_world.colliders_155, N.push, ref S[325], J.O(L1, J.X(p_188, ref S[326]), J.Z(p_188, ref S[327]), 0.35d, (J.Yn(p_188, ref S[328]) + 7d)));
} } }
Val flowerM_185 = J.A(L_48(15257712d, default(Val)), L_48(15241384d, default(Val)), L_48(15790304d, default(Val)));
{ double k_192 = 0d;
for (; (k_192 < 110d); k_192++) { { double a_193 = (J.N(J.C(R_184)) * 6.283d);
double d_194 = ((6d + (J.N(J.C(R_184)) * 36d)) * J.N(Sc_45));
Val p_195 = (Val)new Three.Vector3((J.Gn(isl_44, N.cx, ref S[329]) + (Lib.Cos(a_193) * d_194)), 0d, J.Add(J.Get(isl_44, N.cz, ref S[330]), (Val)((Lib.Sin(a_193) * d_194))));
_ = J.Set(p_195, N.y, ref S[334], M_world.groundAt_145(J.Xn(p_195, ref S[331]), J.Zn(p_195, ref S[332]), (J.Yn(M_world.MUM_55, ref S[333]) + 30d)));
if (((J.Yn(p_195, ref S[335]) == (-double.PositiveInfinity)) || J.T(J.M(self, N.clear, ref S[336], p_195, 1.5d)))) { continue;
}
if (((k_192 % 9d) == 0d)) { Val m_196 = J.C(lv_47, (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry((0.7d + (J.N(J.C(R_184)) * 0.9d)), 0d), J.Get(self, N.stoneM, ref S[337])));
_ = J.M(J.M(J.Get(m_196, N.position, ref S[338]), N.copy, ref S[339], p_195), N.setY, ref S[340], (J.Yn(p_195, ref S[341]) + 0.25d));
_ = J.M(J.Get(m_196, N.rotation, ref S[342]), N.set, ref S[343], (J.N(J.C(R_184)) * 3d), (J.N(J.C(R_184)) * 3d), (J.N(J.C(R_184)) * 3d));
_ = J.Set(J.Get(m_196, N.scale, ref S[345]), N.y, ref S[346], 0.6d);
_ = J.M(M_world.colliders_155, N.push, ref S[347], J.O(L1, J.X(p_195, ref S[348]), J.Z(p_195, ref S[349]), 0.8d, (J.Yn(p_195, ref S[350]) + 0.8d)));
} else { Val g_197 = J.C(lv_47, (Val)new Three.Group());
_ = J.M(J.Get(g_197, N.position, ref S[351]), N.copy, ref S[352], p_195);
double n_198 = (3d + Math.Floor((J.N(J.C(R_184)) * 3d)));
{ double j_199 = 0d;
for (; (j_199 < n_198); j_199++) { { Val f_200 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.16d, 5d, 4d), J.At(flowerM_185, ((k_192 + j_199) % 3d)));
double b_201 = ((j_199 / n_198) * 6.283d);
_ = J.M(J.Get(f_200, N.position, ref S[353]), N.set, ref S[354], (Lib.Cos(b_201) * 0.35d), 0.25d, (Lib.Sin(b_201) * 0.35d));
_ = J.M(g_197, N.add, ref S[355], f_200);
} } }
}
} } }
}
{ Val hp_202 = J.C(Lp_50, J.X(J.Get(M_world.MF_100, N.heart, ref S[356]), ref S[357]), J.Z(J.Get(M_world.MF_100, N.heart, ref S[358]), ref S[359]));
_ = J.Set(self, N.heart, ref S[360], J.New((Val)M_entities.Heart_92, hp_202, s_41, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[361]), N.mat, ref S[362]), N.color, ref S[363]), N.setHex, ref S[364], 15253600d);
}
Val foes_59 = J.M(J.A(J.A((-4d), 8d, 0d), J.A(16d, (-14d), 1d), J.A((-30d), (-30d), 0d), J.A(28d, 22d, 0d), J.A((-8d), (-20d), 1d), J.A(36d, (-26d), 0d)), N.map, ref S[365], J.F1((_19, p19_0) => { Val x_203 = J.At(p19_0, 0d);
Val z_204 = J.At(p19_0, 1d);
Val k_205 = J.At(p19_0, 2d);
Val g_206 = (J.T(k_205) ? J.New((Val)M_entities.Gloomwing_85, M_world.P_148((Val)("mum"), J.N(x_203), J.N(z_204), 3d), s_41, "mum") : J.New((Val)M_entities.Gloomling_79, M_world.P_148((Val)("mum"), J.N(x_203), J.N(z_204), 0d), s_41, "mum"));
_ = J.Set(J.Get(J.Get(g_206, N.obj, ref S[368]), N.userData, ref S[369]), N.level, ref S[370], "mum");
return g_206;
}));
_ = J.MN(J.Get(G_40, N.gloomlings, ref S[371]), N.push, ref S[372], J.A0().AddAll(foes_59));
_ = J.Set(self, N.foes, ref S[373], foes_59);
{ Arr t23 = J.It(J.Get(self, N.mums, ref S[374])); for (int it23 = 0; it23 < t23.n; it23++) { Val m_207 = t23.a[it23];
{ _ = J.M(self, N.place, ref S[375], m_207);
} } }
return default(Val);
}
public static Val Mum_34_mummer(Val self, Val key_208, Val at_209, Val p20_2) { Val o_210 = J.Def(p20_2) ? p20_2 : (Val)J.O0();
Val body_213 = default(Val);
Val G_211 = J.Get(self, N.G, ref S[376]);
Val g_212 = J.M(self, N.lv, ref S[377], (Val)new Three.Group());
body_213 = (Val)new Three.Group();
_ = J.M(g_212, N.add, ref S[378], body_213);
Val add_214(Val geo_219, Val mat_220, double x_221, double y_222, double z_223) { Val m_224 = (Val)new Three.Mesh(geo_219, mat_220);
_ = J.M(J.Get(m_224, N.position, ref S[379]), N.set, ref S[380], x_221, y_222, z_223);
_ = J.Set(m_224, N.castShadow, ref S[381], true);
_ = J.M(body_213, N.add, ref S[382], m_224);
return m_224;
}
_ = add_214((Val)new Three.CylinderGeometry(SR_20, (SR_20 + 0.05d), 0.35d, 10d), J.Get(self, N.stoneM, ref S[383]), 0d, 0.17d, 0d);
_ = add_214((Val)new Three.CylinderGeometry(0.45d, 0.85d, 1.7d, 9d), J.Get(self, N.robeM, ref S[384]), 0d, 1.2d, 0d);
{ Arr t24 = (kept222 ??= J.It(J.A((-1d), 1d))); for (int it24 = 0; it24 < t24.n; it24++) { Val e_225 = t24.a[it24];
{ Val arm_226 = add_214((Val)new Three.CylinderGeometry(0.13d, 0.17d, 1.1d, 6d), J.Get(self, N.bronzeM, ref S[385]), (J.N(e_225) * 0.55d), 1.65d, 0.15d);
_ = J.M(J.Get(arm_226, N.rotation, ref S[386]), N.set, ref S[387], (-0.5d), 0d, (J.N(e_225) * 0.35d));
} } }
_ = add_214((Val)new Three.SphereGeometry(0.4d, 10d, 8d), J.Get(self, N.bronzeM, ref S[388]), 0d, 2.35d, 0d);
Val mask_215 = add_214((Val)new Three.SphereGeometry(0.36d, 10d, 8d, 0d, 6.283d, 0d, 1.6d), (J.T(J.Get(o_210, N.mirror, ref S[389])) ? J.Get(self, N.silverM, ref S[390]) : J.Get(self, N.goldM, ref S[391])), 0d, 2.38d, 0.16d);
_ = J.Set(J.Get(mask_215, N.rotation, ref S[393]), N.x, ref S[394], (Math.PI / 2d));
_ = J.M(J.Get(mask_215, N.scale, ref S[395]), N.set, ref S[396], 1d, 0.5d, 1.1d);
_ = add_214((Val)new Three.CylinderGeometry(0.72d, 0.72d, 0.16d, 12d), J.Get(self, N.bronzeM, ref S[397]), 0d, (SH_21 - 0.08d), 0d);
_ = add_214((Val)new Three.CylinderGeometry(0.3d, 0.36d, 0.35d, 8d), J.Get(self, N.bronzeM, ref S[398]), 0d, (SH_21 - 0.32d), 0d);
Val rib_216 = add_214((Val)new Three.BoxGeometry(0.1d, 0.9d, 0.04d), J.At(J.Get(self, N.ribbonM, ref S[399]), (double)(J.I(J.Len(J.Get(self, N.mums, ref S[400]))) & J.I(3d))), 0.6d, (SH_21 - 0.55d), (-0.3d));
_ = J.Set(J.Get(rib_216, N.rotation, ref S[402]), N.z, ref S[403], 0.2d);
Val eyes_217 = J.M(J.A((-1d), 1d), N.map, ref S[404], J.F1((_22, e_227) => { Val sp_228 = M_fx.glowSprite_24((Val)(16762976d), 0.01d, 0.9d);
_ = J.M(J.Get(sp_228, N.position, ref S[405]), N.set, ref S[406], (J.N(e_227) * 0.13d), 2.42d, 0.5d);
_ = J.M(body_213, N.add, ref S[407], sp_228);
return sp_228;
}));
Val m_218 = J.O(L11, key_208, g_212, body_213, eyes_217, J.M(at_209, N.clone, ref S[408]), J.M(at_209, N.clone, ref S[409]), 0d, (J.NN(out Val t27, J.Get(o_210, N.yaw, ref S[410])) ? J.N(t27) : 0d), (J.NN(out Val t28, J.Get(o_210, N.turn, ref S[411])) ? t28 : (Val)(0d)), (J.NN(out Val t29, J.Get(o_210, N.turn, ref S[412])) ? t29 : (Val)(0d)), ((J.NN(out Val t30, J.Get(o_210, N.yaw, ref S[413])) ? J.N(t30) : 0d) + ((J.N((J.NN(out Val t31, J.Get(o_210, N.turn, ref S[414])) ? t31 : (Val)(0d))) * Math.PI) / 2d)), (J.T(out Val t32, J.Get(o_210, N.mirror, ref S[415])) ? t32 : Val.Null), (J.T(out Val t33, J.Get(o_210, N.pen, ref S[416])) ? t33 : Val.Null), (J.T(out Val t34, J.Get(o_210, N.zone, ref S[417])) ? t34 : Val.Null), false, false, 0d, Val.Null);
_ = J.Set(m_218, N.pf, ref S[422], J.O(L12, J.X(at_209, ref S[418]), J.Z(at_209, ref S[419]), 0.85d, (J.Yn(at_209, ref S[420]) + SH_21), ((J.Yn(at_209, ref S[421]) + SH_21) - 0.4d), true, m_218));
_ = J.M(J.Get(G_211, N.platforms, ref S[423]), N.push, ref S[424], J.Get(m_218, N.pf, ref S[425]));
_ = J.Set(m_218, N.cc, ref S[430], J.O(L13, J.X(at_209, ref S[426]), J.Z(at_209, ref S[427]), SR_20, ((J.Yn(at_209, ref S[428]) + SH_21) - 0.35d), (J.Yn(at_209, ref S[429]) - 0.5d), m_218));
_ = J.M(M_world.colliders_155, N.push, ref S[431], J.Get(m_218, N.cc, ref S[432]));
_ = J.M(J.Get(self, N.mums, ref S[433]), N.push, ref S[434], m_218);
return m_218;
}
public static Val Mum_34_plate(Val self, Val key_229, Val at_230, Val p23_2) { Val o_231 = J.Def(p23_2) ? p23_2 : (Val)J.O0();
double r_232 = (J.T(J.Get(o_231, N.small, ref S[435])) ? 1.05d : PLATE_R_23);
Val g_233 = J.M(self, N.lv, ref S[436], (Val)new Three.Group());
_ = J.M(J.Get(g_233, N.position, ref S[437]), N.copy, ref S[438], at_230);
Val d_234 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_232, (r_232 + 0.1d), 0.2d, 14d), J.Get(self, N.stoneM, ref S[439]));
_ = J.Set(J.Get(d_234, N.position, ref S[441]), N.y, ref S[442], 0.08d);
_ = J.Set(d_234, N.receiveShadow, ref S[443], true);
_ = J.M(g_233, N.add, ref S[444], d_234);
Val ring_235 = (Val)new Three.Mesh((Val)new Three.TorusGeometry((r_232 - 0.2d), 0.07d, 4d, 18d), (Val)new Three.MeshBasicMaterial(J.O(L14, 9075290d)));
_ = J.Set(J.Get(ring_235, N.rotation, ref S[446]), N.x, ref S[447], (Math.PI / 2d));
_ = J.Set(J.Get(ring_235, N.position, ref S[449]), N.y, ref S[450], 0.2d);
_ = J.M(g_233, N.add, ref S[451], ring_235);
Val pl_236 = J.O(L15, key_229, J.M(at_230, N.clone, ref S[452]), r_232, g_233, ring_235, false);
_ = J.M(J.Get(self, N.plates, ref S[453]), N.push, ref S[454], pl_236);
return pl_236;
}
public static Val Mum_34_place(Val self, Val m_237) { Val p_238 = J.Get(m_237, N.pos, ref S[455]);
_ = J.M(J.Get(J.Get(m_237, N.g, ref S[456]), N.position, ref S[457]), N.copy, ref S[458], p_238);
_ = J.Set(J.Get(J.Get(m_237, N.g, ref S[462]), N.rotation, ref S[463]), N.y, ref S[464], J.Get(m_237, N.vis, ref S[461]));
_ = J.Set(J.Get(J.Get(m_237, N.body, ref S[468]), N.position, ref S[469]), N.y, ref S[470], J.Get(m_237, N.bob, ref S[467]));
_ = J.Set(J.Get(J.Get(m_237, N.body, ref S[477]), N.rotation, ref S[478]), N.z, ref S[479], (J.T(J.Get(m_237, N.awake, ref S[473])) ? ((Lib.Sin(((J.N(J.Get(self, N.t, ref S[474])) * 7d) + J.Xn(p_238, ref S[475]))) * 0.04d) * Lib.Min(1d, J.Gn(self, N.walking, ref S[476]))) : 0d));
{ Arr t41 = J.It(J.Get(m_237, N.eyes, ref S[480])); for (int it41 = 0; it41 < t41.n; it41++) { Val e_241 = t41.a[it41];
{ _ = J.M(J.Get(e_241, N.scale, ref S[481]), N.setScalar, ref S[482], (J.T(J.Get(m_237, N.awake, ref S[483])) ? (0.7d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[484])) * 5d)) * 0.1d)) : 0.01d));
} } }
Val pf_239 = J.Get(m_237, N.pf, ref S[485]);
_ = J.Set(pf_239, N.x, ref S[487], J.X(p_238, ref S[486]));
_ = J.Set(pf_239, N.z, ref S[489], J.Z(p_238, ref S[488]));
_ = J.Set(pf_239, N.top, ref S[491], (J.Yn(p_238, ref S[490]) + SH_21));
_ = J.Set(pf_239, N.bottom, ref S[493], ((J.Yn(p_238, ref S[492]) + SH_21) - 0.4d));
Val c_240 = J.Get(m_237, N.cc, ref S[494]);
_ = J.Set(c_240, N.x, ref S[496], J.X(p_238, ref S[495]));
_ = J.Set(c_240, N.z, ref S[498], J.Z(p_238, ref S[497]));
_ = J.Set(c_240, N.top, ref S[500], ((J.Yn(p_238, ref S[499]) + SH_21) - 0.35d));
_ = J.Set(c_240, N.bottom, ref S[502], (J.Yn(p_238, ref S[501]) - 0.5d));
return default(Val);
}
public static Val Mum_34_map(Val self, Val m_242, Val dx_243, Val dz_244) { Val x_245 = dx_243;
Val z_246 = dz_244;
if (J.Eq(J.Get(m_242, N.mirror, ref S[503]), (Val)("x"))) { _ = (x_245 = (Val)((-J.N(x_245))));
} else if (J.Eq(J.Get(m_242, N.mirror, ref S[504]), (Val)("z"))) { _ = (z_246 = (Val)((-J.N(z_246))));
}

{ double k_247 = 0d;
for (; (k_247 < (double)(J.I(J.N(J.Get(m_242, N.turn, ref S[506]))) & J.I(3d))); k_247++) { { Val t_248 = x_245;
_ = (x_245 = z_246);
_ = (z_246 = (Val)((-J.N(t_248))));
} } }
return J.A(x_245, z_246);
}
public static Val Mum_34_under(Val self, Val x_249, Val z_250, Val yRef_251) { double y_252 = M_world.groundAt_145(J.N(x_249), J.N(z_250), J.N(J.Add(yRef_251, (Val)(1.2d))));
{ Arr t42 = J.It(J.Get(self, N.decks, ref S[507])); for (int it42 = 0; it42 < t42.n; it42++) { Val d_253 = t42.a[it42];
{ if ((J.Lt(J.Get(d_253, N.top, ref S[509]), J.Add(yRef_251, (Val)(1.2d))) && (Lib.Hypot((J.N(x_249) - J.Xn(d_253, ref S[513])), (J.N(z_250) - J.Zn(d_253, ref S[514]))) < J.Gn(d_253, N.r, ref S[515])))) { _ = (y_252 = Lib.Max(y_252, J.N(J.Get(d_253, N.top, ref S[516]))));
}
} } }
{ Arr t43 = J.It(J.Get(J.Get(J.Get(self, N.G, ref S[517]), N.spells, ref S[518]), N.pillars, ref S[519])); for (int it43 = 0; it43 < t43.n; it43++) { Val p_254 = t43.a[it43];
{ if ((((J.Gn(p_254, N.life, ref S[521]) > 0d) && (Lib.Hypot((J.N(x_249) - J.Xn(p_254, ref S[525])), (J.N(z_250) - J.Zn(p_254, ref S[526]))) < (J.Gn(p_254, N.r, ref S[527]) - 0.2d))) && J.Lt(J.Get(p_254, N.top, ref S[529]), J.Add(yRef_251, (Val)(1.6d))))) { _ = (y_252 = Lib.Max(y_252, J.N(J.Get(p_254, N.top, ref S[530]))));
}
} } }
return (Val)(y_252);
}
public static Val Mum_34_can(Val self, Val m_255, Val x_256, Val z_257) { Val G_258 = J.Get(self, N.G, ref S[531]);
double y_259 = J.Yn(J.Get(m_255, N.pos, ref S[532]), ref S[533]);
if ((J.T(J.Get(m_255, N.pen, ref S[534])) && !J.T(J.M(J.Get(m_255, N.pen, ref S[535]), N.some, ref S[536], J.F1((_28, r_263) => (Val)((J.T(J.Get(r_263, N.r, ref S[537])) ? (Lib.Hypot((J.N(x_256) - J.Xn(r_263, ref S[541])), (J.N(z_257) - J.Zn(r_263, ref S[542]))) <= (J.Gn(r_263, N.r, ref S[543]) - PEN_M_19)) : ((((J.N(x_256) >= (J.Gn(r_263, N.x0, ref S[545]) + PEN_M_19)) && (J.N(x_256) <= (J.Gn(r_263, N.x1, ref S[547]) - PEN_M_19))) && (J.N(z_257) >= (J.Gn(r_263, N.z0, ref S[549]) + PEN_M_19))) && (J.N(z_257) <= (J.Gn(r_263, N.z1, ref S[551]) - PEN_M_19)))))))))) { return (Val)(false);
}
double gy_260 = J.N(J.M(self, N.under, ref S[552], x_256, z_257, y_259));
if ((((gy_260 == (-double.PositiveInfinity)) || (gy_260 > (y_259 + 0.7d))) || (gy_260 < (y_259 - 1.2d)))) { return (Val)(false);
}
{ Arr t44 = J.It(J.Get(m_255, N.near, ref S[553])); for (int it44 = 0; it44 < t44.n; it44++) { Val c_264 = t44.a[it44];
{ if ((((J.N(J.Get(c_264, N.top, ref S[555])) > (y_259 + 0.4d)) && (J.N((J.NN(out Val t46, J.Get(c_264, N.bottom, ref S[557])) ? t46 : (Val)((-1000000000d)))) < (y_259 + SH_21))) && (Lib.Hypot((J.N(x_256) - J.Xn(c_264, ref S[561])), (J.N(z_257) - J.Zn(c_264, ref S[562]))) < (J.Gn(c_264, N.r, ref S[563]) + SR_20)))) { return (Val)(false);
}
} } }
{ Arr t47 = J.It(J.Get(self, N.mums, ref S[564])); for (int it47 = 0; it47 < t47.n; it47++) { Val o_265 = t47.a[it47];
{ if ((J.Eq(o_265, m_255) || (Math.Abs((J.Yn(J.Get(o_265, N.pos, ref S[567]), ref S[568]) - y_259)) > SH_21))) { continue;
}
double d_266 = Lib.Hypot((J.N(x_256) - J.Xn(J.Get(o_265, N.pos, ref S[569]), ref S[570])), (J.N(z_257) - J.Zn(J.Get(o_265, N.pos, ref S[571]), ref S[572])));
if (((d_266 < (2d * SR_20)) && (d_266 < Lib.Hypot((J.Xn(J.Get(m_255, N.pos, ref S[581]), ref S[582]) - J.Xn(J.Get(o_265, N.pos, ref S[583]), ref S[584])), (J.Zn(J.Get(m_255, N.pos, ref S[585]), ref S[586]) - J.Zn(J.Get(o_265, N.pos, ref S[587]), ref S[588])))))) { return (Val)(false);
}
} } }
{ Arr t48 = J.It(J.Get(J.Get(G_258, N.spells, ref S[589]), N.pillars, ref S[590])); for (int it48 = 0; it48 < t48.n; it48++) { Val p_267 = t48.a[it48];
{ if ((((J.Gn(p_267, N.life, ref S[592]) > 0d) && (J.N(J.Get(p_267, N.top, ref S[594])) > (y_259 + 0.7d))) && (Lib.Hypot((J.N(x_256) - J.Xn(p_267, ref S[598])), (J.N(z_257) - J.Zn(p_267, ref S[599]))) < ((J.Gn(p_267, N.r, ref S[600]) + SR_20) - 0.2d)))) { return (Val)(false);
}
} } }
Val pp_261 = J.Get(J.Get(G_258, N.player, ref S[601]), N.pos, ref S[602]);
double dp_262 = Lib.Hypot((J.N(x_256) - J.Xn(pp_261, ref S[603])), (J.N(z_257) - J.Zn(pp_261, ref S[604])));
if (((((dp_262 < (SR_20 + 0.45d)) && (J.Yn(pp_261, ref S[606]) < ((y_259 + SH_21) - 0.3d))) && (J.Yn(pp_261, ref S[608]) > (y_259 - 1.5d))) && (dp_262 < Lib.Hypot((J.Xn(J.Get(m_255, N.pos, ref S[615]), ref S[616]) - J.Xn(pp_261, ref S[617])), (J.Zn(J.Get(m_255, N.pos, ref S[618]), ref S[619]) - J.Zn(pp_261, ref S[620])))))) { return (Val)(false);
}
return (Val)(true);
}
public static Val Mum_34_wake(Val self, Val m_268) { if (J.T(J.Get(m_268, N.awake, ref S[621]))) { return default(Val);
}
_ = J.Set(m_268, N.awake, ref S[622], true);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(m_268, N.pos, ref S[623]), N.clone, ref S[624]), N.setY, ref S[625], (J.Yn(J.Get(m_268, N.pos, ref S[626]), ref S[627]) + 2.4d)), J.O(L16, 24d, 16762976d, 4d, 0.6d, 0.4d));
_ = J.M(J.Get(self, N.G, ref S[628]), N.hintOnce, ref S[629], "mum-woke", "Awake: it copies your every step now. Tide puts it back to sleep where it stands.", 9d);
if (J.T(J.Get(m_268, N.mirror, ref S[630]))) { _ = J.M(J.Get(self, N.G, ref S[631]), N.hintOnce, ref S[632], "mum-mirror", "A silver mask copies you mirrored: step toward it and it steps toward you.", 9d);
}
return default(Val);
}
public static Val Mum_34_sleep(Val self, Val m_269) { if (!J.T(J.Get(m_269, N.awake, ref S[633]))) { return default(Val);
}
_ = J.Set(m_269, N.awake, ref S[634], false);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(m_269, N.pos, ref S[635]), N.clone, ref S[636]), N.setY, ref S[637], (J.Yn(J.Get(m_269, N.pos, ref S[638]), ref S[639]) + 2d)), J.O(L16, 24d, 13625087d, 4d, 0.6d, 0.45d));
return default(Val);
}
public static Val Mum_34_turn(Val self, Val m_270) { _ = J.Set(m_270, N.turn, ref S[641], (double)(J.I(J.N(J.Add(J.Get(m_270, N.turn, ref S[640]), (Val)(1d)))) & J.I(3d)));
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(m_270, N.pos, ref S[642]), N.clone, ref S[643]), N.setY, ref S[644], (J.Yn(J.Get(m_270, N.pos, ref S[645]), ref S[646]) + 1.6d)), J.O(L17, 18d, 13629183d, 5d, 0.4d, 0.4d, true));
_ = J.M(J.Get(self, N.G, ref S[647]), N.hintOnce, ref S[648], "mum-turn", "A quarter turn: the way it copies you has turned with it.", 8d);
return default(Val);
}
public static Val Mum_34_inZone(Val self, Val Z_271, Val p_272) { if ((!J.Eq(J.Y(Z_271, ref S[649]), default(Val)) && (Math.Abs((J.Yn(p_272, ref S[652]) - J.Yn(Z_271, ref S[653]))) > 2d))) { return (Val)(false);
}
return (Val)((J.T(J.Get(Z_271, N.r, ref S[654])) ? (Lib.Hypot((J.Xn(p_272, ref S[660]) - J.Xn(Z_271, ref S[661])), (J.Zn(p_272, ref S[662]) - J.Zn(Z_271, ref S[663]))) < J.Gn(Z_271, N.r, ref S[664])) : ((((J.Xn(p_272, ref S[667]) >= J.Gn(Z_271, N.x0, ref S[668])) && (J.Xn(p_272, ref S[671]) <= J.Gn(Z_271, N.x1, ref S[672]))) && (J.Zn(p_272, ref S[675]) >= J.Gn(Z_271, N.z0, ref S[676]))) && (J.Zn(p_272, ref S[679]) <= J.Gn(Z_271, N.z1, ref S[680])))));
}
public static Val Mum_34_body(Val self, Val m_273) { return J.M(v3_31, N.set, ref S[681], J.X(J.Get(m_273, N.pos, ref S[682]), ref S[683]), (J.Yn(J.Get(m_273, N.pos, ref S[684]), ref S[685]) + 1.6d), J.Z(J.Get(m_273, N.pos, ref S[686]), ref S[687]));
}
public static Val Mum_34_lampOpen(Val self, Val i_274) { return (J.Eq(i_274, (Val)(0d)) ? (J.T(out Val t49, (Val)((J.Gn(self, N.gateK, ref S[689]) > 0.8d))) ? t49 : J.M(self, N.inCourt, ref S[690], J.Get(J.Get(J.Get(self, N.G, ref S[691]), N.player, ref S[692]), N.pos, ref S[693]))) : (Val)((J.Eq(i_274, (Val)(1d)) ? (J.N(J.Get(self, N.cageK, ref S[695])) > 0.8d) : true)));
}
public static Val Mum_34_inCourt(Val self, Val p_275) { return (Val)((Lib.Hypot((J.Xn(p_275, ref S[703]) - J.Xn(J.Get(self, N.court, ref S[704]), ref S[705])), (J.Zn(p_275, ref S[706]) - J.Zn(J.Get(self, N.court, ref S[707]), ref S[708]))) < (J.Gn(self, N.courtR, ref S[709]) - 0.6d)));
}
public static Val Mum_34_walls(Val self, Val pos_276) { Val c_277 = J.Get(self, N.court, ref S[710]);
double d_278 = Lib.Hypot((J.Xn(pos_276, ref S[711]) - J.Xn(c_277, ref S[712])), (J.Zn(pos_276, ref S[713]) - J.Zn(c_277, ref S[714])));
if (((Math.Abs((d_278 - J.Gn(self, N.courtR, ref S[716]))) < 0.9d) && (J.Yn(pos_276, ref S[719]) < (J.Gn(self, N.y0, ref S[720]) + WALL_H_24)))) { double a_279 = Lib.Atan2((J.Zn(pos_276, ref S[721]) - J.Zn(c_277, ref S[722])), (J.Xn(pos_276, ref S[723]) - J.Xn(c_277, ref S[724])));
bool g_280 = (Math.Abs(Lib.Atan2(Lib.Sin((a_279 - Math.PI)), Lib.Cos((a_279 - Math.PI)))) < J.Gn(self, N.gapA, ref S[726]));
if ((!g_280 || (J.Gn(self, N.gateK, ref S[728]) < 0.8d))) { return (Val)(true);
}
}
if ((((J.N(J.Get(self, N.cageK, ref S[730])) < 0.8d) && (Math.Abs((Lib.Hypot((J.Xn(pos_276, ref S[737]) - J.Xn(J.Get(self, N.cageAt, ref S[738]), ref S[739])), (J.Zn(pos_276, ref S[740]) - J.Zn(J.Get(self, N.cageAt, ref S[741]), ref S[742]))) - 1.6d)) < 0.5d)) && (J.Yn(pos_276, ref S[746]) < ((J.Gn(self, N.y0, ref S[747]) + 4.6d) + (J.N(J.Get(self, N.cageK, ref S[748])) * 5d))))) { return (Val)(true);
}
return (Val)(false);
}
public static Val Mum_34_look(Val self, Val q_281) { Val G_282 = J.Get(self, N.G, ref S[749]);
Val p_283 = J.Get(J.Get(G_282, N.player, ref S[750]), N.pos, ref S[751]);
_ = J.M(cf_32, N.set, ref S[752], (-Lib.Sin(J.Gn(J.Get(G_282, N.cam, ref S[753]), N.yaw, ref S[754]))), 0d, (-Lib.Cos(J.Gn(J.Get(G_282, N.cam, ref S[755]), N.yaw, ref S[756]))));
double l_284 = 1d;
double dx_285 = (J.Xn(q_281, ref S[757]) - J.Xn(p_283, ref S[758]));
double dz_286 = (J.Zn(q_281, ref S[759]) - J.Zn(p_283, ref S[760]));
double d_287 = (J.T(out double t50, Lib.Hypot(dx_285, dz_286)) ? t50 : 1d);
return (Val)((((dx_285 * J.Xn(cf_32, ref S[761])) + (dz_286 * J.Zn(cf_32, ref S[762]))) / (d_287 * l_284)));
}
public static Val Mum_34_aimK(Val self, Val m_288) { Val l_289 = J.M(self, N.look, ref S[763], J.Get(m_288, N.pos, ref S[764]));
return (Val)(((J.N(l_289) > 0.9d) ? (1.6d + ((J.N(l_289) - 0.9d) * 6d)) : 0d));
}
public static Val Mum_34_here(Val self) { return (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[765]), N.level, ref S[766]), (Val)("mum")));
}
public static Val Mum_34_fireAt(Val self, Val pos_290, Val r_291) { if (!J.T(J.M(self, N.here, ref S[767]))) { return (Val)(false);
}
Val S_292 = J.Get(J.Get(J.Get(self, N.G, ref S[768]), N.state, ref S[769]), N.mum, ref S[770]);
{ Arr t51 = J.It(J.Get(self, N.lamps, ref S[771])); for (int it51 = 0; it51 < t51.n; it51++) { Val l_294 = t51.a[it51];
{ if (((!J.T(J.GetK(J.Get(S_292, N.lamps, ref S[772]), J.Get(l_294, N.i, ref S[773]))) && J.T(J.M(self, N.lampOpen, ref S[774], J.Get(l_294, N.i, ref S[775])))) && (J.N(J.M(pos_290, N.distanceTo, ref S[779], J.Get(J.Get(l_294, N.lamp, ref S[780]), N.top, ref S[781]))) < J.N(J.Add((Val)(1.6d), r_291))))) { _ = J.M(self, N.lightLamp, ref S[782], J.Get(l_294, N.i, ref S[783]));
return (Val)(true);
}
} } }
if (J.T(J.M(self, N.walls, ref S[784], pos_290))) { return (Val)(true);
}
Val m_293 = J.M(self, N.nearest, ref S[785], pos_290, J.Add((Val)(1.4d), r_291), J.F1((_41, m_295) => (Val)(!J.T(J.Get(m_295, N.awake, ref S[786])))));
if (J.T(m_293)) { _ = J.M(self, N.wake, ref S[787], m_293);
return (Val)(true);
}
return (Val)(!!J.T(J.M(self, N.nearest, ref S[788], pos_290, J.Add((Val)(1.4d), r_291))));
}
public static Val Mum_34_waterAt(Val self, Val pos_296, Val r_297) { if (!J.T(J.M(self, N.here, ref S[789]))) { return (Val)(false);
}
Val m_298 = J.M(self, N.nearest, ref S[790], pos_296, J.Add((Val)(1.7d), r_297), J.F1((_43, m_300) => (J.T(out Val t52, J.Get(m_300, N.awake, ref S[791])) ? (Val)(!J.T(J.Get(m_300, N.dry, ref S[792]))) : t52)));
if (J.T(m_298)) { _ = J.M(self, N.sleep, ref S[793], m_298);
return (Val)(true);
}
Val d_299 = J.M(self, N.nearest, ref S[794], pos_296, J.Add((Val)(1.7d), r_297), J.F1((_44, m_301) => J.Get(m_301, N.dry, ref S[795])));
if (J.T(d_299)) { _ = J.M(J.Get(self, N.G, ref S[796]), N.hintOnce, ref S[797], "mum-dry", "The canopy keeps the rain off this one: it will not sleep.", 8d);
_ = M_fx.burst_22(J.M(J.M(self, N.body, ref S[798], d_299), N.clone, ref S[799]), J.O(L16, 14d, 13625087d, 3d, 0.4d, 0.3d));
return (Val)(true);
}
return (Val)(!!J.T(J.M(self, N.nearest, ref S[800], pos_296, J.Add((Val)(1.7d), r_297))));
}
public static Val Mum_34_nearest(Val self, Val pos_302, Val r_303, Val ok_304) { Val best_305 = Val.Null;
Val bd_306 = r_303;
{ Arr t53 = J.It(J.Get(self, N.mums, ref S[801])); for (int it53 = 0; it53 < t53.n; it53++) { Val m_307 = t53.a[it53];
{ if ((J.T(ok_304) && !J.T(J.C(ok_304, m_307)))) { continue;
}
double d_308 = J.N(J.M(pos_302, N.distanceTo, ref S[802], J.M(self, N.body, ref S[803], m_307)));
if ((d_308 < J.N(bd_306))) { _ = (bd_306 = (Val)(d_308));
_ = (best_305 = m_307);
}
} } }
return best_305;
}
public static Val Mum_34_solidHit(Val self, Val pos_309) { if (!J.T(J.M(self, N.here, ref S[804]))) { return (Val)(false);
}
if (J.T(J.M(self, N.walls, ref S[805], pos_309))) { return (Val)(true);
}
{ Arr t54 = J.It(J.Get(self, N.mums, ref S[806])); for (int it54 = 0; it54 < t54.n; it54++) { Val m_310 = t54.a[it54];
{ if ((J.N(J.M(pos_309, N.distanceTo, ref S[809], J.M(self, N.body, ref S[810], m_310))) < 1.3d)) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Mum_34_gust(Val self, Val pl_311, Val f_312) { if ((!J.T(J.M(self, N.here, ref S[811])) || J.T((J.NN(out Val t55, J.Get(J.Get(self, N.G, ref S[812]), N.ray, ref S[813])) ? J.Get(t55, N.riding, ref S[814]) : default(Val))))) { return default(Val);
}
Val p_313 = J.Get(pl_311, N.pos, ref S[815]);
Val best_314 = Val.Null;
double bd_315 = GUST_R_29;
{ Arr t56 = J.It(J.Get(self, N.mums, ref S[816])); for (int it56 = 0; it56 < t56.n; it56++) { Val m_316 = t56.a[it56];
{ double dx_317 = (J.Xn(J.Get(m_316, N.pos, ref S[817]), ref S[818]) - J.Xn(p_313, ref S[819]));
double dz_318 = (J.Zn(J.Get(m_316, N.pos, ref S[820]), ref S[821]) - J.Zn(p_313, ref S[822]));
double d_319 = Lib.Hypot(dx_317, dz_318);
if ((((d_319 < bd_315) && (Math.Abs((J.Yn(J.Get(m_316, N.pos, ref S[826]), ref S[827]) - J.Yn(p_313, ref S[828]))) < 8d)) && (((d_319 < 2.5d) || ((((dx_317 * J.Xn(f_312, ref S[831])) + (dz_318 * J.Zn(f_312, ref S[832]))) / d_319) > 0.55d)) || (J.N(J.M(self, N.look, ref S[835], J.Get(m_316, N.pos, ref S[836]))) > 0.9d)))) { _ = (bd_315 = d_319);
_ = (best_314 = m_316);
}
} } }
if (J.T(best_314)) { _ = J.M(self, N.turn, ref S[837], best_314);
}
return default(Val);
}
public static Val Mum_34_targets(Val self, Val consider_320, Val wantFire_321, Val wantWater_322) { Val p_324 = default(Val);
if (!J.T(J.M(self, N.here, ref S[838]))) { return default(Val);
}
Val G_323 = J.Get(self, N.G, ref S[839]);
p_324 = J.Get(J.Get(G_323, N.player, ref S[840]), N.pos, ref S[841]);
Val k_325 = (J.T(wantFire_321) ? (Val)("ember") : (J.T(wantWater_322) ? (Val)("tide") : J.Get(J.Get(G_323, N.spells, ref S[842]), N.kind, ref S[843])));
Val S_326 = J.Get(J.Get(G_323, N.state, ref S[844]), N.mum, ref S[845]);
bool near_327(Val q_328, double r_329, double dy_330) => ((Lib.Hypot((J.Xn(q_328, ref S[850]) - J.Xn(p_324, ref S[851])), (J.Zn(q_328, ref S[852]) - J.Zn(p_324, ref S[853]))) < r_329) && (Math.Abs((J.Yn(q_328, ref S[856]) - J.Yn(p_324, ref S[857]))) < dy_330));
if ((J.Eq(k_325, (Val)("ember")) || J.Eq(k_325, (Val)("fire")))) { { Arr t57 = J.It(J.Get(self, N.lamps, ref S[858])); for (int it57 = 0; it57 < t57.n; it57++) { Val l_331 = t57.a[it57];
{ if (((!J.T(J.GetK(J.Get(S_326, N.lamps, ref S[859]), J.Get(l_331, N.i, ref S[860]))) && J.T(J.M(self, N.lampOpen, ref S[861], J.Get(l_331, N.i, ref S[862])))) && near_327(J.Get(J.Get(l_331, N.lamp, ref S[863]), N.top, ref S[864]), 26d, 12d))) { _ = J.C(consider_320, J.M(J.Get(J.Get(l_331, N.lamp, ref S[865]), N.top, ref S[866]), N.clone, ref S[867]), 0.5d);
}
} } }
{ Arr t58 = J.It(J.Get(self, N.mums, ref S[868])); for (int it58 = 0; it58 < t58.n; it58++) { Val m_332 = t58.a[it58];
{ if ((!J.T(J.Get(m_332, N.awake, ref S[869])) && near_327(J.Get(m_332, N.pos, ref S[870]), 30d, 10d))) { _ = J.C(consider_320, J.M(J.M(self, N.body, ref S[871], m_332), N.clone, ref S[872]), (0.3d + J.N(J.M(self, N.aimK, ref S[873], m_332))));
}
} } }
}
if ((J.Eq(k_325, (Val)("tide")) || J.Eq(k_325, (Val)("water")))) { { Arr t59 = J.It(J.Get(self, N.mums, ref S[874])); for (int it59 = 0; it59 < t59.n; it59++) { Val m_333 = t59.a[it59];
{ if (((J.T(J.Get(m_333, N.awake, ref S[875])) && !J.T(J.Get(m_333, N.dry, ref S[876]))) && near_327(J.Get(m_333, N.pos, ref S[877]), 26d, 10d))) { _ = J.C(consider_320, J.M(J.M(self, N.body, ref S[878], m_333), N.clone, ref S[879]), (0.4d + J.N(J.M(self, N.aimK, ref S[880], m_333))));
}
} } }
}
if (J.Eq(k_325, (Val)("gale"))) { { Arr t60 = J.It(J.Get(self, N.mums, ref S[881])); for (int it60 = 0; it60 < t60.n; it60++) { Val m_334 = t60.a[it60];
{ if ((near_327(J.Get(m_334, N.pos, ref S[882]), GUST_R_29, 8d) && (J.N(J.M(self, N.look, ref S[885], J.Get(m_334, N.pos, ref S[886]))) > 0.9d))) { _ = J.C(consider_320, J.M(J.M(self, N.body, ref S[887], m_334), N.clone, ref S[888]), 0.5d);
}
} } }
}
if (J.Eq(k_325, (Val)("terra"))) { { Arr t61 = J.It(J.Get(self, N.mums, ref S[889])); for (int it61 = 0; it61 < t61.n; it61++) { Val m_335 = t61.a[it61];
{ if (((!J.T(J.Get(m_335, N.awake, ref S[890])) && near_327(J.Get(m_335, N.pos, ref S[891]), 12d, 3d)) && (Lib.Hypot((J.Xn(J.Get(m_335, N.pos, ref S[898]), ref S[899]) - J.Xn(p_324, ref S[900])), (J.Zn(J.Get(m_335, N.pos, ref S[901]), ref S[902]) - J.Zn(p_324, ref S[903]))) > 2.5d))) { _ = J.C(consider_320, J.M(J.M(J.Get(m_335, N.pos, ref S[904]), N.clone, ref S[905]), N.setY, ref S[906], (J.Yn(J.Get(m_335, N.pos, ref S[907]), ref S[908]) + 0.2d)), (0.35d + J.N(J.M(self, N.aimK, ref S[909], m_335))));
}
} } }
}
return default(Val);
}
public static Val Mum_34_pound(Val self) { return default(Val);
}
public static Val Mum_34_interact(Val self) { return Val.Null;
}
public static Val Mum_34_lights(Val self) { return J.M(J.Get(self, N.lamps, ref S[910]), N.map, ref S[911], J.F1((_53, l_336) => J.Get(l_336, N.lamp, ref S[912])));
}
public static Val Mum_34_lightLamp(Val self, Val i_337) { Val G_338 = J.Get(self, N.G, ref S[913]);
Val S_339 = J.Get(J.Get(G_338, N.state, ref S[914]), N.mum, ref S[915]);
Val l_340 = J.GetK(J.Get(self, N.lamps, ref S[916]), i_337);
if ((!J.T(l_340) || J.T(J.GetK(J.Get(S_339, N.lamps, ref S[917]), i_337)))) { return default(Val);
}
_ = J.SetK(J.Get(S_339, N.lamps, ref S[919]), i_337, 1d);
_ = J.M(J.Get(l_340, N.lamp, ref S[920]), N.light, ref S[921], G_338, true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(l_340, N.lamp, ref S[922]), N.top, ref S[923]), J.O(L18, 60d, 16765040d, 8d, 1.1d, 0.5d, 3d));
double n_341 = J.Len(J.M(J.Get(S_339, N.lamps, ref S[924]), N.filter, ref S[925], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[926]), N.setProgress, ref S[927], n_341);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_input.rumble_8(0.8d, 0.6d, 300d);
if ((n_341 < 3d)) { _ = J.M(J.Get(G_338, N.ui, ref S[928]), N.banner, ref S[929], "a stage lantern is lit", string.Concat(J.S(n_341), " of 3"), "Its glow finds the heart");
_ = J.M(J.Get(G_338, N.ui, ref S[930]), N.objective, ref S[931], string.Concat("Light the three stage lanterns of Mummerfold &nbsp; ", J.S(n_341), " / 3"), 9d);
} else { _ = J.M(J.Get(G_338, N.ui, ref S[932]), N.banner, ref S[933], "all three are lit", "The Mask Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_338, N.ui, ref S[934]), N.objective, ref S[935], "The Mask Heart is ready: go to it", 12d);
}
_ = J.M(G_338, N.save, ref S[936]);
return default(Val);
}
public static Val Mum_34_restore(Val self) { Val G_342 = default(Val);
Val S_343 = default(Val);
G_342 = J.Get(self, N.G, ref S[937]);
S_343 = J.Get(J.Get(G_342, N.state, ref S[938]), N.mum, ref S[939]);
_ = J.M(J.Get(self, N.lamps, ref S[940]), N.forEach, ref S[941], J.F2((_56, l_344, i_345) => { if (J.T(J.GetK(J.Get(S_343, N.lamps, ref S[942]), i_345))) { _ = J.M(J.Get(l_344, N.lamp, ref S[943]), N.light, ref S[944], G_342, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[945]), N.setProgress, ref S[946], J.Len(J.M(J.Get(S_343, N.lamps, ref S[947]), N.filter, ref S[948], Lib.g_Boolean)));
return default(Val);
}
public static Val Mum_34_reset(Val self) { { Arr t63 = J.It(J.Get(self, N.mums, ref S[949])); for (int it63 = 0; it63 < t63.n; it63++) { Val m_346 = t63.a[it63];
{ _ = J.M(J.Get(m_346, N.pos, ref S[950]), N.copy, ref S[951], J.Get(m_346, N.home, ref S[952]));
_ = J.Set(m_346, N.awake, ref S[953], false);
_ = J.Set(m_346, N.turn, ref S[955], J.Get(m_346, N.turn0, ref S[954]));
_ = J.Set(m_346, N.vy, ref S[956], 0d);
_ = J.M(self, N.place, ref S[957], m_346);
} } }
_ = J.Set(self, N.last, ref S[958], Val.Null);
return default(Val);
}
public static Val Mum_34_clear(Val self, Val p_347, Val r_348) { Val near_349(Val q_351, double d_352) => (J.T(out Val t64, q_351) ? (Val)((Lib.Hypot((J.Xn(p_347, ref S[963]) - J.Xn(q_351, ref S[964])), (J.Zn(p_347, ref S[965]) - J.Zn(q_351, ref S[966]))) < J.N(J.Add((Val)(d_352), r_348)))) : t64);
bool inR_350(Val R_353, double m_354) => ((((J.Xn(p_347, ref S[969]) > ((J.Gn(R_353, N.x0, ref S[970]) - m_354) - J.N(r_348))) && (J.Xn(p_347, ref S[973]) < J.N(J.Add((Val)((J.Gn(R_353, N.x1, ref S[974]) + m_354)), r_348)))) && (J.Zn(p_347, ref S[977]) > ((J.Gn(R_353, N.z0, ref S[978]) - m_354) - J.N(r_348)))) && (J.Zn(p_347, ref S[981]) < J.N(J.Add((Val)((J.Gn(R_353, N.z1, ref S[982]) + m_354)), r_348))));
if (((((J.T(near_349(J.Get(self, N.court, ref S[983]), (J.Gn(self, N.courtR, ref S[984]) + 3d))) || J.T(near_349(J.Get(self, N.tor, ref S[985]), 12d))) || J.T(near_349(J.M(self, N.Lp, ref S[986], J.X(J.Get(M_world.MF_100, N.heart, ref S[987]), ref S[988]), J.Z(J.Get(M_world.MF_100, N.heart, ref S[989]), ref S[990])), 6d))) || J.T(near_349(J.M(self, N.Lp, ref S[991], J.X(J.Get(M_world.MF_100, N.guard, ref S[992]), ref S[993]), J.Z(J.Get(M_world.MF_100, N.guard, ref S[994]), ref S[995])), 18d))) || J.T(near_349(J.Get(self, N.stageAt, ref S[996]), 12d)))) { return (Val)(true);
}
if (((((inR_350(J.Get(self, N.yardE, ref S[997]), 2d) || inR_350(J.Get(self, N.yardW, ref S[998]), 2d)) || inR_350(J.Get(self, N.gallery, ref S[999]), 2d)) || J.T(J.M(J.Get(self, N.maze, ref S[1000]), N.some, ref S[1001], J.F1((_61, R_355) => (Val)(inR_350(R_355, 2d)))))) || J.T(near_349(J.Get(self, N.cageAt, ref S[1002]), 3d)))) { return (Val)(true);
}
if (((J.Xn(p_347, ref S[1006]) < (J.Xn(J.Get(self, N.edgeW, ref S[1007]), ref S[1008]) + 6d)) && (Math.Abs((J.Zn(p_347, ref S[1012]) - J.Zn(J.Get(self, N.edgeW, ref S[1013]), ref S[1014]))) < 4d))) { return (Val)(true);
}
return (Val)((Lib.Hypot((J.Xn(p_347, ref S[1023]) - J.Gn(J.Get(self, N.isl, ref S[1024]), N.cx, ref S[1025])), (J.Zn(p_347, ref S[1026]) - J.N(J.Add(J.Get(J.Get(self, N.isl, ref S[1027]), N.cz, ref S[1028]), (Val)((38d * J.N(J.Get(J.Get(self, N.isl, ref S[1029]), N.S, ref S[1030])))))))) < J.N(J.Add((Val)(10d), r_348))));
}
public static Val Mum_34_update(Val self, Val dt_356) { Val pl_359 = default(Val);
Val p_360 = default(Val);
Val G_357 = J.Get(self, N.G, ref S[1031]);
_ = J.Set(self, N.t, ref S[1033], J.Add(J.Get(self, N.t, ref S[1032]), dt_356));
_ = J.M(J.Get(self, N.heart, ref S[1034]), N.update, ref S[1035], dt_356, G_357);
{ Arr t65 = J.It(J.Get(self, N.lamps, ref S[1036])); for (int it65 = 0; it65 < t65.n; it65++) { Val l_366 = t65.a[it65];
{ if (J.Is1(out Val t66, J.Get(l_366, N.lamp, ref S[1037])) && J.NN(out Val t67, J.Get(t66, N.update, ref S[1038]))) { _ = J.CS(t67, t66, dt_356, G_357); }
} } }
if (!J.T(J.M(self, N.here, ref S[1039]))) { _ = J.Set(self, N.last, ref S[1040], Val.Null);
return default(Val);
}
Val S_358 = J.Get(J.Get(G_357, N.state, ref S[1041]), N.mum, ref S[1042]);
pl_359 = J.Get(G_357, N.player, ref S[1043]);
p_360 = J.Get(pl_359, N.pos, ref S[1044]);
double dx_361 = 0d;
double dz_362 = 0d;
if ((((J.T(J.Get(self, N.last, ref S[1045])) && !J.T((J.NN(out Val t68, J.Get(G_357, N.ray, ref S[1046])) ? J.Get(t68, N.riding, ref S[1047]) : default(Val)))) && !(J.Gn(pl_359, N.cannonT, ref S[1049]) > 0d)) && !J.T(J.Get(G_357, N.cut, ref S[1050])))) { _ = (dx_361 = (J.Xn(p_360, ref S[1051]) - J.Xn(J.Get(self, N.last, ref S[1052]), ref S[1053])));
_ = (dz_362 = (J.Zn(p_360, ref S[1054]) - J.Zn(J.Get(self, N.last, ref S[1055]), ref S[1056])));
if ((Lib.Hypot(dx_361, dz_362) > 1.2d)) { _ = (dx_361 = (dz_362 = 0d));
}
}
_ = J.Set(self, N.last, ref S[1059], J.M((J.T(out Val t69, J.Get(self, N.last, ref S[1057])) ? t69 : (Val)new Three.Vector3()), N.copy, ref S[1058], p_360));
bool stepping_363 = (Lib.Hypot(dx_361, dz_362) > 0.0001d);
_ = J.Set(self, N.walking, ref S[1062], (stepping_363 ? Lib.Min(1d, (J.Gn(self, N.walking, ref S[1060]) + (J.N(dt_356) * 6d))) : Lib.Max(0d, (J.Gn(self, N.walking, ref S[1061]) - (J.N(dt_356) * 4d)))));
double moving_364 = 0d;
{ Arr t70 = J.It(J.Get(self, N.mums, ref S[1063])); for (int it70 = 0; it70 < t70.n; it70++) { Val m_367 = t70.a[it70];
{ if (!J.T(J.Get(m_367, N.near, ref S[1064]))) { Val b_371 = default(Val);
b_371 = J.M(J.M((J.T(out Val t71, J.Get(m_367, N.pen, ref S[1065])) ? t71 : J.A(rect_33((J.Xn(J.Get(m_367, N.home, ref S[1066]), ref S[1067]) - 40d), (J.Xn(J.Get(m_367, N.home, ref S[1068]), ref S[1069]) + 40d), (J.Zn(J.Get(m_367, N.home, ref S[1070]), ref S[1071]) - 40d), (J.Zn(J.Get(m_367, N.home, ref S[1072]), ref S[1073]) + 40d)))), N.map, ref S[1074], J.F1((_63, r_372) => (J.T(J.Get(r_372, N.r, ref S[1075])) ? rect_33((J.Xn(r_372, ref S[1076]) - J.Gn(r_372, N.r, ref S[1077])), (J.Xn(r_372, ref S[1078]) + J.Gn(r_372, N.r, ref S[1079])), (J.Zn(r_372, ref S[1080]) - J.Gn(r_372, N.r, ref S[1081])), (J.Zn(r_372, ref S[1082]) + J.Gn(r_372, N.r, ref S[1083]))) : r_372))), N.reduce, ref S[1084], J.F2((_64, a_373, r_374) => rect_33(Lib.Min(J.Gn(a_373, N.x0, ref S[1085]), J.Gn(r_374, N.x0, ref S[1086])), Lib.Max(J.Gn(a_373, N.x1, ref S[1087]), J.Gn(r_374, N.x1, ref S[1088])), Lib.Min(J.Gn(a_373, N.z0, ref S[1089]), J.Gn(r_374, N.z0, ref S[1090])), Lib.Max(J.Gn(a_373, N.z1, ref S[1091]), J.Gn(r_374, N.z1, ref S[1092])))));
_ = J.Set(m_367, N.near, ref S[1120], J.M(M_world.colliders_155, N.filter, ref S[1093], J.F1((_65, c_375) => (Val)((((((!J.T(J.Get(c_375, N.mum, ref S[1094])) && !J.T(J.Get(c_375, N.pen, ref S[1095]))) && (J.Xn(c_375, ref S[1099]) > ((J.Gn(b_371, N.x0, ref S[1100]) - J.Gn(c_375, N.r, ref S[1101])) - 2d))) && (J.Xn(c_375, ref S[1105]) < ((J.Gn(b_371, N.x1, ref S[1106]) + J.Gn(c_375, N.r, ref S[1107])) + 2d))) && (J.Zn(c_375, ref S[1111]) > ((J.Gn(b_371, N.z0, ref S[1112]) - J.Gn(c_375, N.r, ref S[1113])) - 2d))) && (J.Zn(c_375, ref S[1117]) < ((J.Gn(b_371, N.z1, ref S[1118]) + J.Gn(c_375, N.r, ref S[1119])) + 2d)))))));
}
double gy_368 = J.N(J.M(self, N.under, ref S[1121], J.X(J.Get(m_367, N.pos, ref S[1122]), ref S[1123]), J.Z(J.Get(m_367, N.pos, ref S[1124]), ref S[1125]), J.Y(J.Get(m_367, N.pos, ref S[1126]), ref S[1127])));
if ((gy_368 > (J.Yn(J.Get(m_367, N.pos, ref S[1130]), ref S[1131]) - 0.01d))) { _ = J.Set(J.Get(m_367, N.pos, ref S[1133]), N.y, ref S[1134], gy_368);
_ = J.Set(m_367, N.vy, ref S[1135], 0d);
} else if ((gy_368 > (-double.PositiveInfinity))) { _ = J.Set(m_367, N.vy, ref S[1137], (J.N(J.Get(m_367, N.vy, ref S[1136])) - (FALL_G_30 * J.N(dt_356))));
_ = J.Set(J.Get(m_367, N.pos, ref S[1142]), N.y, ref S[1143], Lib.Max(gy_368, (J.Yn(J.Get(m_367, N.pos, ref S[1139]), ref S[1140]) + (J.N(J.Get(m_367, N.vy, ref S[1141])) * J.N(dt_356)))));
if ((J.Yn(J.Get(m_367, N.pos, ref S[1144]), ref S[1145]) == gy_368)) { _ = J.Set(m_367, N.vy, ref S[1146], 0d);
}
}

_ = J.Set(m_367, N.moved, ref S[1147], false);
if (((((J.T(J.Get(m_367, N.awake, ref S[1148])) && stepping_363) && !J.Eq(J.Get(pl_359, N.standingOn, ref S[1149]), J.Get(m_367, N.pf, ref S[1150]))) && J.T((J.T(J.Get(m_367, N.zone, ref S[1151])) ? J.M(self, N.inZone, ref S[1152], J.Get(m_367, N.zone, ref S[1153]), p_360) : (Val)((Lib.Hypot((J.Xn(p_360, ref S[1160]) - J.Xn(J.Get(m_367, N.pos, ref S[1161]), ref S[1162])), (J.Zn(p_360, ref S[1163]) - J.Zn(J.Get(m_367, N.pos, ref S[1164]), ref S[1165]))) < COPY_R_22))))) && (Math.Abs((J.Yn(p_360, ref S[1169]) - J.Yn(J.Get(m_367, N.pos, ref S[1170]), ref S[1171]))) < 12d))) { Val t75 = J.M(self, N.map, ref S[1172], m_367, dx_361, dz_362);
Val mx_376 = J.At(t75, 0d);
Val mz_377 = J.At(t75, 1d);
double x0_378 = J.Xn(J.Get(m_367, N.pos, ref S[1173]), ref S[1174]);
double z0_379 = J.Zn(J.Get(m_367, N.pos, ref S[1175]), ref S[1176]);
if (J.T(J.M(self, N.can, ref S[1177], m_367, J.Add(J.X(J.Get(m_367, N.pos, ref S[1178]), ref S[1179]), mx_376), J.Z(J.Get(m_367, N.pos, ref S[1180]), ref S[1181])))) { _ = J.Set(J.Tmp(out Val t76, J.Get(m_367, N.pos, ref S[1182])), N.x, ref S[1184], J.Add(J.X(t76, ref S[1183]), mx_376));
}
if (J.T(J.M(self, N.can, ref S[1185], m_367, J.X(J.Get(m_367, N.pos, ref S[1186]), ref S[1187]), J.Add(J.Z(J.Get(m_367, N.pos, ref S[1188]), ref S[1189]), mz_377)))) { _ = J.Set(J.Tmp(out Val t77, J.Get(m_367, N.pos, ref S[1190])), N.z, ref S[1192], J.Add(J.Z(t77, ref S[1191]), mz_377));
}
_ = J.Set(m_367, N.moved, ref S[1201], (Lib.Hypot((J.Xn(J.Get(m_367, N.pos, ref S[1197]), ref S[1198]) - x0_378), (J.Zn(J.Get(m_367, N.pos, ref S[1199]), ref S[1200]) - z0_379)) > 0.0001d));
if (J.T(J.Get(m_367, N.moved, ref S[1202]))) { moving_364++;
_ = J.Set(J.Get(m_367, N.pos, ref S[1213]), N.y, ref S[1214], Lib.Max(J.Yn(J.Get(m_367, N.pos, ref S[1204]), ref S[1205]), J.N(J.M(self, N.under, ref S[1206], J.X(J.Get(m_367, N.pos, ref S[1207]), ref S[1208]), J.Z(J.Get(m_367, N.pos, ref S[1209]), ref S[1210]), J.Y(J.Get(m_367, N.pos, ref S[1211]), ref S[1212])))));
}
}
double want_369 = (J.Gn(m_367, N.yaw0, ref S[1215]) + ((J.N(J.Get(m_367, N.turn, ref S[1216])) * Math.PI) / 2d));
double d_370 = (want_369 - J.Gn(m_367, N.vis, ref S[1217]));
_ = (d_370 = Lib.Atan2(Lib.Sin(d_370), Lib.Cos(d_370)));
_ = J.Set(m_367, N.vis, ref S[1219], (J.Gn(m_367, N.vis, ref S[1218]) + (Lib.Sign(d_370) * Lib.Min(Math.Abs(d_370), (J.N(dt_356) * 6d)))));
_ = J.Set(m_367, N.bob, ref S[1223], (J.T(J.Get(m_367, N.moved, ref S[1220])) ? (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[1221])) * 9d))) * 0.12d) : (J.N(J.Get(m_367, N.bob, ref S[1222])) * 0.8d)));
_ = J.M(self, N.place, ref S[1224], m_367);
} } }
if (((moving_364 >= 3d) && !J.T(J.Get(self, N.feat, ref S[1225])))) { _ = J.Set(self, N.feat, ref S[1226], true);
}
{ Arr t79 = J.It(J.Get(self, N.plates, ref S[1227])); for (int it79 = 0; it79 < t79.n; it79++) { Val q_380 = t79.a[it79];
{ Val was_381 = J.Get(q_380, N.pressed, ref S[1228]);
_ = J.Set(q_380, N.pressed, ref S[1257], J.M(J.Get(self, N.mums, ref S[1229]), N.some, ref S[1230], J.F1((_66, m_382) => (Val)(((Lib.Hypot((J.Xn(J.Get(m_382, N.pos, ref S[1240]), ref S[1241]) - J.Xn(J.Get(q_380, N.pos, ref S[1242]), ref S[1243])), (J.Zn(J.Get(m_382, N.pos, ref S[1244]), ref S[1245]) - J.Zn(J.Get(q_380, N.pos, ref S[1246]), ref S[1247]))) < J.Gn(q_380, N.r, ref S[1248])) && (Math.Abs((J.Yn(J.Get(m_382, N.pos, ref S[1253]), ref S[1254]) - J.Yn(J.Get(q_380, N.pos, ref S[1255]), ref S[1256]))) < 0.8d))))));
if (((!J.Eq(J.Get(q_380, N.pressed, ref S[1258]), was_381) && !J.T(J.Get(q_380, N.pressed, ref S[1259]))) && J.T(J.M(J.Get(self, N.mums, ref S[1260]), N.some, ref S[1261], J.F1((_67, m_383) => (J.T(out Val t81, (J.T(out Val t82, J.Get(m_383, N.awake, ref S[1262])) ? J.Get(m_383, N.moved, ref S[1263]) : t82)) ? (Val)((Lib.Hypot((J.Xn(J.Get(m_383, N.pos, ref S[1273]), ref S[1274]) - J.Xn(J.Get(q_380, N.pos, ref S[1275]), ref S[1276])), (J.Zn(J.Get(m_383, N.pos, ref S[1277]), ref S[1278]) - J.Zn(J.Get(q_380, N.pos, ref S[1279]), ref S[1280]))) < (J.Gn(q_380, N.r, ref S[1281]) + 1.5d))) : t81)))))) { _ = J.M(G_357, N.hintOnce, ref S[1282], "mum-off", "It followed you off its plate. Tide puts a mummer to sleep where it stands.", 9d);
}
if (!J.Eq(J.Get(q_380, N.pressed, ref S[1283]), was_381)) { _ = M_audio.sfx_20((Val)((J.T(J.Get(q_380, N.pressed, ref S[1284])) ? "chime" : "clang")), default(Val));
_ = J.M(J.Get(J.Get(J.Get(q_380, N.ring, ref S[1285]), N.material, ref S[1286]), N.color, ref S[1287]), N.setHex, ref S[1288], (J.T(J.Get(q_380, N.pressed, ref S[1289])) ? 16765040d : 9075290d));
_ = J.Set(J.Get(J.Get(q_380, N.g, ref S[1295]), N.position, ref S[1296]), N.y, ref S[1297], (J.Yn(J.Get(q_380, N.pos, ref S[1292]), ref S[1293]) - (J.T(J.Get(q_380, N.pressed, ref S[1294])) ? 0.08d : 0d)));
}
} } }
{ double want_384 = (J.T(J.Get(J.Get(self, N.plateE, ref S[1298]), N.pressed, ref S[1299])) ? 1d : 0d);
_ = J.Set(self, N.gateK, ref S[1303], (J.Gn(self, N.gateK, ref S[1300]) + (Lib.Sign((want_384 - J.Gn(self, N.gateK, ref S[1301]))) * Lib.Min(Math.Abs((want_384 - J.Gn(self, N.gateK, ref S[1302]))), (GATE_V_25 * J.N(dt_356))))));
_ = J.Set(J.Get(J.Get(self, N.portcullis, ref S[1308]), N.position, ref S[1309]), N.y, ref S[1310], (J.Gn(self, N.y0, ref S[1306]) + (J.Gn(self, N.gateK, ref S[1307]) * 4.6d)));
{ Arr t85 = J.It(J.Get(self, N.gateCols, ref S[1311])); for (int it85 = 0; it85 < t85.n; it85++) { Val c_385 = t85.a[it85];
{ _ = J.Set(c_385, N.bottom, ref S[1314], ((J.Gn(self, N.y0, ref S[1312]) - 1d) + (J.Gn(self, N.gateK, ref S[1313]) * 4.6d)));
_ = J.Set(c_385, N.top, ref S[1316], J.Add(J.Get(c_385, N.bottom, ref S[1315]), (Val)(6d)));
} } }
}
{ double want_386 = ((J.T(J.Get(J.Get(self, N.plateN, ref S[1317]), N.pressed, ref S[1318])) || J.T(J.At(J.Get(S_358, N.lamps, ref S[1319]), 1d))) ? 1d : 0d);
_ = J.Set(self, N.cageK, ref S[1323], J.Add(J.Get(self, N.cageK, ref S[1320]), (Val)((Lib.Sign((want_386 - J.N(J.Get(self, N.cageK, ref S[1321])))) * Lib.Min(Math.Abs((want_386 - J.N(J.Get(self, N.cageK, ref S[1322])))), (CAGE_V_28 * J.N(dt_356)))))));
_ = J.Set(J.Get(J.Get(self, N.cage, ref S[1328]), N.position, ref S[1329]), N.y, ref S[1330], (J.Gn(self, N.y0, ref S[1326]) + (J.N(J.Get(self, N.cageK, ref S[1327])) * 5d)));
}
{ Val onSt_387 = J.M(J.Get(self, N.stones, ref S[1331]), N.some, ref S[1332], J.F1((_68, t_389) => (Val)(J.Eq(J.Get(pl_359, N.standingOn, ref S[1333]), J.Get(t_389, N.pf, ref S[1334])))));
Val up_388 = (J.T(out Val t87, (J.T(out Val t88, J.At(J.Get(S_358, N.lamps, ref S[1335]), 2d)) ? t88 : (J.T(out Val t89, J.Get(J.Get(self, N.plateA, ref S[1336]), N.pressed, ref S[1337])) ? J.Get(J.Get(self, N.plateB, ref S[1338]), N.pressed, ref S[1339]) : t89))) ? t87 : onSt_387);
{ Arr t90 = J.It(J.Get(self, N.stones, ref S[1340])); for (int it90 = 0; it90 < t90.n; it90++) { Val t_390 = t90.a[it90];
{ double lo_391 = (J.Gn(self, N.y0, ref S[1341]) - 7d);
double hi_392 = J.Gn(t_390, N.hi, ref S[1342]);
double want_393 = (J.T(up_388) ? hi_392 : lo_391);
double d_394 = (want_393 - J.N(J.Get(J.Get(t_390, N.pf, ref S[1343]), N.top, ref S[1344])));
double v_395 = ((J.T(up_388) ? STONE_UP_26 : STONE_DOWN_27) * J.N(dt_356));
double mv_396 = (Lib.Sign(d_394) * Lib.Min(Math.Abs(d_394), (v_395 * (1d + (J.N(J.Get(t_390, N.k, ref S[1345])) * 0.04d)))));
_ = J.Set(J.Tmp(out Val t91, J.Get(t_390, N.pf, ref S[1346])), N.top, ref S[1348], J.Add(J.Get(t91, N.top, ref S[1347]), (Val)(mv_396)));
_ = J.Set(J.Get(t_390, N.pf, ref S[1352]), N.bottom, ref S[1353], (J.N(J.Get(J.Get(t_390, N.pf, ref S[1350]), N.top, ref S[1351])) - 0.4d));
_ = J.Set(J.Get(t_390, N.pf, ref S[1355]), N.vy, ref S[1356], (mv_396 / J.N(dt_356)));
_ = J.M(J.Get(J.Get(t_390, N.m, ref S[1357]), N.position, ref S[1358]), N.set, ref S[1359], J.X(t_390, ref S[1360]), (J.N(J.Get(J.Get(t_390, N.pf, ref S[1361]), N.top, ref S[1362])) - 0.6d), J.Z(t_390, ref S[1363]));
_ = J.Set(J.Get(t_390, N.m, ref S[1369]), N.visible, ref S[1370], (J.N(J.Get(J.Get(t_390, N.pf, ref S[1367]), N.top, ref S[1368])) > (lo_391 + 0.3d)));
} } }
if ((J.T(up_388) && !J.T(J.Get(self, N.wasUp, ref S[1371])))) { _ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_357, N.shake, ref S[1372], 0.3d);
}
_ = J.Set(self, N.wasUp, ref S[1373], up_388);
}
if ((!J.T(J.Get(S_358, N.stage, ref S[1374])) && J.T(J.M(J.Get(self, N.marks, ref S[1375]), N.every, ref S[1376], J.F1((_69, q_397) => J.Get(q_397, N.pressed, ref S[1377])))))) { _ = J.Set(S_358, N.stage, ref S[1378], 1d);
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.M(J.Get(G_357, N.ui, ref S[1379]), N.banner, ref S[1380], "all three on their marks", "Places, please!", "Tell Marlo");
_ = J.M(G_357, N.save, ref S[1381]);
}
Val near_365(Val q_398, double r_399, double dy_400) => (J.T(out Val t95, (J.T(out Val t96, q_398) ? (Val)((Lib.Hypot((J.Xn(p_360, ref S[1386]) - J.Xn(q_398, ref S[1387])), (J.Zn(p_360, ref S[1388]) - J.Zn(q_398, ref S[1389]))) < r_399)) : t96)) ? (Val)((Math.Abs((J.Yn(p_360, ref S[1392]) - J.Yn(q_398, ref S[1393]))) < dy_400)) : t95);
if (J.T(J.M(J.Get(self, N.mums, ref S[1394]), N.some, ref S[1395], J.F1((_71, m_401) => (J.T(out Val t97, (Val)(!J.T(J.Get(m_401, N.awake, ref S[1396])))) ? near_365(J.Get(m_401, N.pos, ref S[1397]), 8d, 8d) : t97))))) { _ = J.M(G_357, N.hintOnce, ref S[1398], "mum-first", "A bronze mummer, asleep. Ember wakes it, and then it copies your every step.", 10d);
}
if (J.T(J.M(J.Get(self, N.plates, ref S[1399]), N.some, ref S[1400], J.F1((_72, q_402) => near_365(J.Get(q_402, N.pos, ref S[1401]), 5d, 8d))))) { _ = J.M(G_357, N.hintOnce, ref S[1402], "mum-plate", "A plate for the mummers. You are too light to press one.", 8d);
}
if ((!J.T(J.At(J.Get(S_358, N.lamps, ref S[1403]), 0d)) && J.T(near_365(J.Get(self, N.gateAt, ref S[1404]), 12d, 8d)))) { _ = J.M(G_357, N.hintOnce, ref S[1405], "mum-east", "The portcullis lifts while the plate in the yard is pressed. The yard's mummer wears a silver mask: it mirrors you.", 11d);
}
if ((((!J.T(J.At(J.Get(S_358, N.lamps, ref S[1406]), 1d)) && (J.Xn(p_360, ref S[1410]) > J.Gn(J.Get(self, N.gallery, ref S[1411]), N.x0, ref S[1412]))) && (J.Xn(p_360, ref S[1416]) < J.Gn(J.Get(self, N.gallery, ref S[1417]), N.x1, ref S[1418]))) && (Math.Abs((J.Zn(p_360, ref S[1424]) - ((J.Gn(J.Get(self, N.gallery, ref S[1425]), N.z0, ref S[1426]) + J.Gn(J.Get(self, N.gallery, ref S[1427]), N.z1, ref S[1428])) / 2d))) < 5d))) { _ = J.M(G_357, N.hintOnce, ref S[1429], "mum-north", "The maze's mummer copies you only while you walk the gallery, and the gallery runs east and west. A gust turns a mummer a quarter turn.", 12d);
}
if ((!J.T(J.At(J.Get(S_358, N.lamps, ref S[1430]), 2d)) && J.T(near_365(J.M(self, N.W, ref S[1431], (-44d), 4d), 22d, 8d)))) { _ = J.M(G_357, N.hintOnce, ref S[1432], "mum-west", "Both plates pressed and the stepping stones rise. One mummer copies you, the other mirrors you.", 11d);
}
if (J.T(near_365(J.Get(self, N.tor, ref S[1433]), 9d, 8d))) { _ = J.M(G_357, N.hintOnce, ref S[1434], "mum-tor", "The tor is too high to climb. A Terra pillar raised under the old mummer lifts it, and it makes a step.", 10d);
}
return default(Val);
}
public static Val rect_33(double x0_36, double x1_37, double z0_38, double z1_39) => J.O(L19, Lib.Min(x0_36, x1_37), Lib.Max(x0_36, x1_37), Lib.Min(z0_38, z1_39), Lib.Max(z0_38, z1_39));
public static Val mulberry_35(double seed_403) { return Lib.Quick_dice(seed_403);
}
}
}

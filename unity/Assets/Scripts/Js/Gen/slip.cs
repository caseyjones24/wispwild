// Written by unity/tools/translate from src/slip.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_slip {
static readonly Site[] S = new Site[1447];
static readonly Lit L0 = new Lit(N.x, N.z, N.r, N.top, N.cam);
static readonly Lit L1 = new Lit(N.dir);
static readonly Lit L2 = new Lit(N.dir, N.none);
static readonly Lit L3 = new Lit(N.dir, N.baked, N.lean, N.leanDir);
static readonly Lit L4 = new Lit(N.color);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L6 = new Lit(N.i, N.pos, N.lamp);
static readonly Lit L7 = new Lit(N.color, N.flatShading);
static readonly Lit L8 = new Lit(N.key, N.bed, N.H, N.r, N.mat, N.soft, N.lean, N.target, N.dir, N.k, N.state, N.press, N.rest, N.moving, N.riseT, N.init);
static readonly Lit L9 = new Lit(N.soft, N.lean, N.dir, N.none);
static readonly Lit L10 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L11 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.clay);
static readonly Lit L12 = new Lit(N.a, N.b, N.w);
static readonly Lit L13 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L14 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L15 = new Lit(N.i, N.pos, N.g, N.wheel, N.lump, N.jug, N.mat, N.st, N.spin);
static readonly Lit L16 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L17 = new Lit(N.x, N.y, N.z);
static readonly Lit L18 = new Lit(N.color, N.life, N.size);
public static double STEP_20;
public static double LEAN_V_21;
public static double WALK_22;
public static double SLUMP_T_23;
public static double RISE_T_24;
public static double COL_R_25;
public static double MOUND_26;
public static double SOFT_27;
public static double BAKED_28;
public static Val v3_29;
public static Val v4_30;
public static Val q4_31;
public static Val ax_32;
public static Val WAYS_33;
public static readonly Cls Slip_35 = new Cls("Slip");
static Arr kept245;
static Arr kept246;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; STEP_20 = default(double); LEAN_V_21 = default(double); WALK_22 = default(double); SLUMP_T_23 = default(double); RISE_T_24 = default(double); COL_R_25 = default(double); MOUND_26 = default(double); SOFT_27 = default(double); BAKED_28 = default(double); v3_29 = default(Val); v4_30 = default(Val); q4_31 = default(Val); ax_32 = default(Val); WAYS_33 = default(Val); }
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
STEP_20 = (Math.PI / 8d);
LEAN_V_21 = 0.9d;
WALK_22 = 0.7d;
SLUMP_T_23 = 1d;
RISE_T_24 = 0.7d;
COL_R_25 = 1.15d;
MOUND_26 = 0.1d;
SOFT_27 = 9736070d;
BAKED_28 = 12608570d;
v3_29 = (Val)new Three.Vector3();
v4_30 = (Val)new Three.Vector3();
q4_31 = (Val)new Three.Quaternion();
ax_32 = (Val)new Three.Vector3();
WAYS_33 = J.M((Val)J.A0().AddAll(Lib.Array(8d)), N.map, ref S[0], J.F2((_1, __37, k_38) => (Val)new Three.Vector3(Lib.Cos(((J.N(k_38) * Math.PI) / 4d)), 0d, Lib.Sin(((J.N(k_38) * Math.PI) / 4d)))));
Slip_35.Setup(default(Val));
Slip_35.ctor = (Fn)J.F1(Slip_35_ctor).o;
Slip_35.Method(N.column, J.F4(Slip_35_column));
Slip_35.Method(N.pivot, J.F2(Slip_35_pivot));
Slip_35.Method(N.at, J.F5(Slip_35_at));
Slip_35.Method(N.axisEnds, J.F3(Slip_35_axisEnds));
Slip_35.Method(N.contact, J.F2(Slip_35_contact));
Slip_35.Method(N.axisDist, J.F4(Slip_35_axisDist));
Slip_35.Method(N.place, J.F1(Slip_35_place));
Slip_35.Method(N.riding, J.F1(Slip_35_riding));
Slip_35.Method(N.onRamp, J.F2(Slip_35_onRamp));
Slip_35.Method(N.bake, J.F1(Slip_35_bake));
Slip_35.Method(N.soften, J.F1(Slip_35_soften));
Slip_35.Method(N.slump, J.F1(Slip_35_slump));
Slip_35.Method(N.raise, J.F1(Slip_35_raise));
Slip_35.Method(N.mid, J.F1(Slip_35_mid));
Slip_35.Method(N.aimPt, J.F1(Slip_35_aimPt));
Slip_35.Method(N.hitCol, J.F3(Slip_35_hitCol));
Slip_35.Method(N.ottSetup, J.F1(Slip_35_ottSetup));
Slip_35.Method(N.ottLook, J.F1(Slip_35_ottLook));
Slip_35.Method(N.here, J.F0(Slip_35_here));
Slip_35.Method(N.fireAt, J.F2(Slip_35_fireAt));
Slip_35.Method(N.waterAt, J.F2(Slip_35_waterAt));
Slip_35.Method(N.gust, J.F2(Slip_35_gust));
Slip_35.Method(N.terraAt, J.F1(Slip_35_terraAt));
Slip_35.Method(N.targets, J.F3(Slip_35_targets));
Slip_35.Method(N.solidHit, J.F1(Slip_35_solidHit));
Slip_35.Method(N.pound, J.F0(Slip_35_pound));
Slip_35.Method(N.interact, J.F0(Slip_35_interact));
Slip_35.Method(N.lights, J.F0(Slip_35_lights));
Slip_35.Method(N.lightLamp, J.F1(Slip_35_lightLamp));
Slip_35.Method(N.restore, J.F0(Slip_35_restore));
Slip_35.Method(N.clear, J.F2(Slip_35_clear));
Slip_35.Method(N.leaning, J.F0(Slip_35_leaning));
Slip_35.Method(N.update, J.F1(Slip_35_update));
return default(Val);
}
public static Val Slip_35_ctor(Val self, Val G_42) { Val s_43 = default(Val);
Val Sc_47 = default(Val);
Val lv_51 = default(Val);
Val W_53 = default(Val);
_ = J.Set(self, N.G, ref S[1], G_42);
s_43 = J.Get(G_42, N.scene, ref S[2]);
Val st_44 = J.Get(G_42, N.state, ref S[3]);
_ = J.Set(st_44, N.slip, ref S[5], (J.T(out Val t1, J.Get(st_44, N.slip, ref S[4])) ? t1 : (Val)J.O0()));
Val S_45 = J.Get(st_44, N.slip, ref S[6]);
_ = J.Set(S_45, N.lamps, ref S[8], (J.T(out Val t2, J.Get(S_45, N.lamps, ref S[7])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(self, N.t, ref S[9], 0d);
_ = J.Set(self, N.lamps, ref S[10], J.A());
_ = J.Set(self, N.cols, ref S[11], J.A());
_ = J.Set(self, N.decks, ref S[12], J.A());
Val isl_46 = J.Set(self, N.isl, ref S[15], J.M(M_world.ISLANDS_128, N.find, ref S[13], J.F1((_3, i_58) => (Val)(J.Eq(J.Get(i_58, N.id, ref S[14]), (Val)("slip"))))));
Sc_47 = J.Get(isl_46, N.S, ref S[16]);
Val NI_48 = J.M(M_world.ISLANDS_128, N.find, ref S[17], J.F1((_4, i_59) => (Val)(J.Eq(J.Get(i_59, N.id, ref S[18]), (Val)("slipN")))));
Val SI_49 = J.Set(self, N.stackI, ref S[21], J.M(M_world.ISLANDS_128, N.find, ref S[19], J.F1((_5, i_60) => (Val)(J.Eq(J.Get(i_60, N.id, ref S[20]), (Val)("slipS"))))));
Val WI_50 = J.M(M_world.ISLANDS_128, N.find, ref S[22], J.F1((_6, i_61) => (Val)(J.Eq(J.Get(i_61, N.id, ref S[23]), (Val)("slipW")))));
lv_51 = J.Set(self, N.lv, ref S[28], J.F1((_7, o_62) => { _ = J.Set(J.Get(o_62, N.userData, ref S[25]), N.level, ref S[26], "slip");
_ = J.M(s_43, N.add, ref S[27], o_62);
return o_62;
}));
Val L_52(double c_63, Val p8_1) { Val o_64 = J.Def(p8_1) ? p8_1 : (Val)J.O0();
return M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, c_63).Put(N.flatShading, true).Spread(o_64))); }
_ = J.Set(self, N.brickM, ref S[29], L_52(11033146d, default(Val)));
_ = J.Set(self, N.darkM, ref S[30], L_52(4864562d, default(Val)));
_ = J.Set(self, N.woodM, ref S[31], L_52(8018490d, default(Val)));
_ = J.Set(self, N.bedM, ref S[32], L_52(6969932d, default(Val)));
_ = J.Set(self, N.clayM, ref S[33], L_52(11573886d, default(Val)));
W_53 = J.Set(self, N.W, ref S[40], J.F2((_9, dx_65, dz_66) => { Val p_67 = (Val)new Three.Vector3(J.Add(J.X(M_world.SLIP_57, ref S[34]), dx_65), 0d, J.Add(J.Z(M_world.SLIP_57, ref S[35]), dz_66));
_ = J.Set(p_67, N.y, ref S[39], M_world.groundAt_145(J.Xn(p_67, ref S[36]), J.Zn(p_67, ref S[37]), (J.Yn(M_world.SLIP_57, ref S[38]) + 30d)));
return p_67;
}));
Val Lp_54 = J.Set(self, N.Lp, ref S[41], J.F2((_10, lx_68, lz_69) => J.C(W_53, (J.N(lx_68) * J.N(Sc_47)), (J.N(lz_69) * J.N(Sc_47)))));
Val edge_55(Val from_70, double dx_71, double dz_72, Val yRef_73) { Val last_74 = J.M(from_70, N.clone, ref S[42]);
{ double k_75 = 0d;
for (; (k_75 < 300d); k_75++) { { double x_76 = (J.Xn(from_70, ref S[43]) + ((dx_71 * k_75) * 0.5d));
double z_77 = (J.Zn(from_70, ref S[44]) + ((dz_72 * k_75) * 0.5d));
double y_78 = M_world.groundAt_145(x_76, z_77, J.N(yRef_73));
if (((y_78 == (-double.PositiveInfinity)) || (y_78 < (J.N(yRef_73) - 12d)))) { break;
}
_ = (last_74 = (Val)new Three.Vector3(x_76, y_78, z_77));
} } }
return last_74;
}
{ Val pts_79 = J.A();
{ double k_80 = 0d;
for (; (k_80 <= 12d); k_80++) { { double y_81 = (k_80 / 12d);
_ = J.M(pts_79, N.push, ref S[45], (Val)new Three.Vector2((((1d + (0.06d * Lib.Sin(((y_81 * Math.PI) * 5d)))) - (0.05d * y_81)) + ((k_80 == 0d) ? 0.08d : 0d)), y_81));
} } }
_ = J.M(pts_79, N.push, ref S[46], (Val)new Three.Vector2(0.75d, 1d));
_ = J.M(pts_79, N.push, ref S[47], (Val)new Three.Vector2(0d, 1d));
_ = J.M(pts_79, N.unshift, ref S[48], (Val)new Three.Vector2(0d, 0d));
_ = J.Set(self, N.colGeo, ref S[49], (Val)new Three.LatheGeometry(pts_79, 12d));
_ = J.M(J.Get(self, N.colGeo, ref S[50]), N.computeVertexNormals, ref S[51]);
}
_ = J.Set(self, N.moundGeo, ref S[52], (Val)new Three.SphereGeometry(1d, 12d, 6d, 0d, (Math.PI * 2d), 0d, (Math.PI / 2d)));
{ Val M_82 = J.Get(M_world.SD_98, N.mesa, ref S[53]);
Val c_83 = J.Set(self, N.mesa, ref S[56], J.C(Lp_54, J.X(M_82, ref S[54]), J.Z(M_82, ref S[55])));
double R_84 = (J.Gn(M_82, N.r, ref S[57]) * J.N(Sc_47));
Val top_85 = J.Add(J.Add(J.Y(M_world.SLIP_57, ref S[58]), J.Get(M_world.SD_98, N.@base, ref S[59])), J.Get(M_82, N.h, ref S[60]));
_ = J.Set(self, N.mesaTop, ref S[61], top_85);
_ = J.Set(c_83, N.y, ref S[62], top_85);
double n_86 = Math.Ceiling((((R_84 + 0.75d) * 6.283d) / 1.2d));
{ double k_88 = 0d;
for (; (k_88 < n_86); k_88++) { { double a_89 = ((k_88 / n_86) * 6.283d);
_ = J.M(M_world.colliders_155, N.push, ref S[63], J.O(L0, (J.Xn(c_83, ref S[64]) + (Lib.Cos(a_89) * (R_84 + 0.75d))), (J.Zn(c_83, ref S[65]) + (Lib.Sin(a_89) * (R_84 + 0.75d))), 0.8d, (J.N(top_85) - 0.5d), false));
} } }
Val b_87 = J.C(W_53, ((((J.Xn(c_83, ref S[66]) - J.Xn(M_world.SLIP_57, ref S[67])) - R_84) - 13d) - COL_R_25), (J.Zn(c_83, ref S[68]) - J.Zn(M_world.SLIP_57, ref S[69])));
_ = J.Set(self, N.colE, ref S[71], J.M(self, N.column, ref S[70], "E", b_87, 18d, J.O(L1, J.At(WAYS_33, 0d))));
}
{ Val e_90 = edge_55(J.C(W_53, 0d, 0d), 0d, (-1d), J.Add(J.Add(J.Y(M_world.SLIP_57, ref S[72]), J.Get(M_world.SD_98, N.@base, ref S[73])), (Val)(3d)));
Val b_91 = J.C(W_53, (J.Xn(e_90, ref S[74]) - J.Xn(M_world.SLIP_57, ref S[75])), ((J.Zn(e_90, ref S[76]) - J.Zn(M_world.SLIP_57, ref S[77])) + 2.8d));
Val far_92 = J.Add(J.Get(NI_48, N.cz, ref S[78]), (Val)((J.N(J.Get(NI_48, N.R, ref S[79])) * 0.95d)));
_ = J.Set(self, N.colN, ref S[82], J.M(self, N.column, ref S[80], "N", b_91, (Math.Abs((J.Zn(b_91, ref S[81]) - J.N(far_92))) + 3.5d), J.O(L2, J.At(WAYS_33, 6d), true)));
}
{ Val e_93 = edge_55(J.C(W_53, 0d, 0d), (-1d), 0d, J.Add(J.Add(J.Y(M_world.SLIP_57, ref S[83]), J.Get(M_world.SD_98, N.@base, ref S[84])), (Val)(3d)));
Val b_94 = J.C(W_53, ((J.Xn(e_93, ref S[85]) - J.Xn(M_world.SLIP_57, ref S[86])) + 2.8d), (J.Zn(e_93, ref S[87]) - J.Zn(M_world.SLIP_57, ref S[88])));
double face_95 = (J.Gn(SI_49, N.cx, ref S[89]) + (J.N(J.Get(SI_49, N.R, ref S[90])) * 0.95d));
double top_96 = J.Gn(SI_49, N.cy, ref S[91]);
double dh_97 = Math.Abs(((J.Xn(b_94, ref S[92]) - COL_R_25) - face_95));
double dv_98 = (top_96 - J.Yn(b_94, ref S[93]));
_ = J.Set(self, N.colW, ref S[95], J.M(self, N.column, ref S[94], "W", b_94, (Lib.Hypot(dh_97, dv_98) + 3d), J.O(L3, J.At(WAYS_33, 4d), true, STEP_20, J.At(WAYS_33, 0d))));
Val sb_99 = (Val)new Three.Vector3((J.Gn(SI_49, N.cx, ref S[96]) - (J.N(J.Get(SI_49, N.R, ref S[97])) * 0.55d)), 0d, J.Add(J.Get(SI_49, N.cz, ref S[98]), (Val)(2.4d)));
_ = J.Set(sb_99, N.y, ref S[101], M_world.groundAt_145(J.Xn(sb_99, ref S[99]), J.Zn(sb_99, ref S[100]), (top_96 + 3d)));
double wEdge_100 = (J.Gn(WI_50, N.cx, ref S[102]) + (J.N(J.Get(WI_50, N.R, ref S[103])) * 0.95d));
_ = J.Set(self, N.colS, ref S[106], J.M(self, N.column, ref S[104], "S", sb_99, (Math.Abs(((J.Xn(sb_99, ref S[105]) - COL_R_25) - wEdge_100)) + 4.5d), J.O(L2, J.At(WAYS_33, 4d), true)));
Val wb_101 = (Val)new Three.Vector3((J.Gn(WI_50, N.cx, ref S[107]) + (J.N(J.Get(WI_50, N.R, ref S[108])) * 0.72d)), 0d, (J.N(J.Get(WI_50, N.cz, ref S[109])) - 2.4d));
_ = J.Set(wb_101, N.y, ref S[113], M_world.groundAt_145(J.Xn(wb_101, ref S[110]), J.Zn(wb_101, ref S[111]), (J.Gn(WI_50, N.cy, ref S[112]) + 3d)));
double wf_102 = (J.Gn(SI_49, N.cx, ref S[114]) - (J.N(J.Get(SI_49, N.R, ref S[115])) * 0.95d));
_ = J.Set(self, N.colB, ref S[119], J.M(self, N.column, ref S[116], "B", wb_101, (Lib.Hypot(Math.Abs(((J.Xn(wb_101, ref S[117]) + COL_R_25) - wf_102)), (top_96 - J.Yn(wb_101, ref S[118]))) + 2.5d), J.O(L1, J.At(WAYS_33, 0d))));
}
{ Val b_103 = J.C(Lp_54, 12d, 16d);
double H_104 = 16d;
Val c_105 = J.Set(self, N.colX, ref S[121], J.M(self, N.column, ref S[120], "X", b_103, H_104, J.O(L1, J.At(WAYS_33, 2d))));
double th_106 = (STEP_20 * 2d);
Val piv_107 = J.M(J.M(b_103, N.clone, ref S[122]), N.addScaledVector, ref S[123], J.At(WAYS_33, 2d), COL_R_25);
double hx_108 = ((((-2d) * COL_R_25) * Lib.Cos(th_106)) + (H_104 * Lib.Sin(th_106)));
double hy_109 = (((2d * COL_R_25) * Lib.Sin(th_106)) + (H_104 * Lib.Cos(th_106)));
Val at_110 = J.M(J.M(piv_107, N.clone, ref S[124]), N.addScaledVector, ref S[125], J.At(WAYS_33, 2d), (hx_108 - 0.6d));
_ = J.Set(at_110, N.y, ref S[127], ((J.Yn(b_103, ref S[126]) + hy_109) + 1.1d));
Val Q_111 = J.Get(G_42, N.quests, ref S[128]);
_ = J.SetK(J.Get(Q_111, N.blossoms, ref S[130]), "slip-high", J.New((Val)M_quests.Blossom_17, "slip-high", "slip", at_110, s_43));
_ = J.M(J.GetK(J.Get(Q_111, N.blossoms, ref S[131]), "slip-high"), N.show, ref S[132], true);
_ = J.Set(Q_111, N.all, ref S[134], Lib.Object_values(J.Get(Q_111, N.blossoms, ref S[133])));
_ = J.Set(self, N.blossomAt, ref S[135], at_110);
_ = J.Set(c_105, N.blossom, ref S[136], true);
}
Val kiln_56(double i_112, Val p_113) { Val g_114 = J.C(lv_51, (Val)new Three.Group());
_ = J.M(J.Get(g_114, N.position, ref S[137]), N.copy, ref S[138], p_113);
Val prof_115 = J.M(J.A(J.A(2.3d, 0d), J.A(2.5d, 1d), J.A(2.3d, 2.1d), J.A(1.5d, 3d), J.A(0.85d, 3.5d), J.A(0.85d, 3.75d), J.A(0.7d, 3.75d)), N.map, ref S[139], J.F1((_13, p13_0) => { Val r_119 = J.At(p13_0, 0d);
Val y_120 = J.At(p13_0, 1d);
return (Val)new Three.Vector2(r_119, y_120); }));
Val m_116 = (Val)new Three.Mesh((Val)new Three.LatheGeometry(prof_115, 14d), J.Get(self, N.brickM, ref S[140]));
_ = J.Set(m_116, N.castShadow, ref S[142], J.Set(m_116, N.receiveShadow, ref S[141], true));
_ = J.Set(J.Get(m_116, N.userData, ref S[144]), N.look, ref S[145], "brick");
_ = J.M(g_114, N.add, ref S[146], m_116);
Val mouth_117 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(0.55d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L4, 1708048d)));
_ = J.M(J.Get(mouth_117, N.position, ref S[147]), N.set, ref S[148], 0d, 0.6d, 2.45d);
_ = J.M(g_114, N.add, ref S[149], mouth_117);
_ = J.M(M_world.colliders_155, N.push, ref S[150], J.O(L5, J.X(p_113, ref S[151]), J.Z(p_113, ref S[152]), 2.5d, (J.Yn(p_113, ref S[153]) + 3.6d)));
Val b_118 = J.New((Val)M_entities.Brazier_49, ("slip" + J.S(i_112)), J.M(J.M(p_113, N.clone, ref S[154]), N.setY, ref S[155], (J.Yn(p_113, ref S[156]) + 3.6d)), s_43);
_ = J.Set(J.Get(J.Get(b_118, N.obj, ref S[159]), N.userData, ref S[160]), N.level, ref S[161], "slip");
_ = J.SetK(J.Get(self, N.lamps, ref S[166]), i_112, J.O(L6, i_112, J.M(J.M(p_113, N.clone, ref S[163]), N.setY, ref S[164], (J.Yn(p_113, ref S[165]) + 3.6d)), b_118));
return default(Val);
}
_ = kiln_56(0d, J.M(J.C(W_53, ((J.Xn(J.Get(self, N.mesa, ref S[167]), ref S[168]) - J.Xn(M_world.SLIP_57, ref S[169])) + 3d), (J.Zn(J.Get(self, N.mesa, ref S[170]), ref S[171]) - J.Zn(M_world.SLIP_57, ref S[172]))), N.setY, ref S[173], J.Get(self, N.mesaTop, ref S[174])));
{ Val p_121 = (Val)new Three.Vector3(J.Get(NI_48, N.cx, ref S[175]), 0d, (J.N(J.Get(NI_48, N.cz, ref S[176])) - 2d));
_ = J.Set(p_121, N.y, ref S[180], M_world.groundAt_145(J.Xn(p_121, ref S[177]), J.Zn(p_121, ref S[178]), (J.Gn(NI_48, N.cy, ref S[179]) + 6d)));
_ = kiln_56(1d, p_121);
}
{ Val p_122 = (Val)new Three.Vector3((J.Gn(WI_50, N.cx, ref S[181]) - 2.5d), 0d, J.Add(J.Get(WI_50, N.cz, ref S[182]), (Val)(2d)));
_ = J.Set(p_122, N.y, ref S[186], M_world.groundAt_145(J.Xn(p_122, ref S[183]), J.Zn(p_122, ref S[184]), (J.Gn(WI_50, N.cy, ref S[185]) + 6d)));
_ = kiln_56(2d, p_122);
}
{ Val R_123 = mulberry_36(3831d);
{ double k_124 = 0d;
for (; (k_124 < 34d); k_124++) { { double a_125 = (J.N(J.C(R_123)) * 6.283d);
double d_126 = ((8d + (J.N(J.C(R_123)) * 30d)) * J.N(Sc_47));
Val p_127 = (Val)new Three.Vector3((J.Gn(isl_46, N.cx, ref S[187]) + (Lib.Cos(a_125) * d_126)), 0d, J.Add(J.Get(isl_46, N.cz, ref S[188]), (Val)((Lib.Sin(a_125) * d_126))));
_ = J.Set(p_127, N.y, ref S[192], M_world.groundAt_145(J.Xn(p_127, ref S[189]), J.Zn(p_127, ref S[190]), (J.Yn(M_world.SLIP_57, ref S[191]) + 30d)));
if (((J.Yn(p_127, ref S[193]) == (-double.PositiveInfinity)) || J.T(J.M(self, N.clear, ref S[194], p_127, 5d)))) { continue;
}
double kind_128 = (k_124 % 4d);
if ((kind_128 == 0d)) { Val g_129 = J.C(lv_51, (Val)new Three.Group());
_ = J.M(J.Get(g_129, N.position, ref S[195]), N.copy, ref S[196], p_127);
_ = J.Set(J.Get(g_129, N.rotation, ref S[198]), N.y, ref S[199], (J.N(J.C(R_123)) * 6d));
{ Arr t9 = (kept245 ??= J.It(J.A((-1d), 1d))); for (int it9 = 0; it9 < t9.n; it9++) { Val sx_130 = t9.a[it9];
{ Val post_131 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.16d, 1.6d, 0.16d), J.Get(self, N.woodM, ref S[200]));
_ = J.M(J.Get(post_131, N.position, ref S[201]), N.set, ref S[202], (J.N(sx_130) * 1.2d), 0.8d, 0d);
_ = J.M(g_129, N.add, ref S[203], post_131);
} } }
{ Arr t10 = (kept246 ??= J.It(J.A(0.7d, 1.3d))); for (int it10 = 0; it10 < t10.n; it10++) { Val y_132 = t10.a[it10];
{ Val sh_133 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.6d, 0.08d, 0.6d), J.Get(self, N.woodM, ref S[204]));
_ = J.Set(J.Get(sh_133, N.position, ref S[206]), N.y, ref S[207], y_132);
_ = J.M(g_129, N.add, ref S[208], sh_133);
{ double j_134 = (-1d);
for (; (j_134 <= 1d); j_134++) { { Val pot_135 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.16d, 0.2d, 0.36d, 8d), ((J.N(J.C(R_123)) < 0.5d) ? J.Get(self, N.clayM, ref S[209]) : J.Get(self, N.brickM, ref S[210])));
_ = J.M(J.Get(pot_135, N.position, ref S[211]), N.set, ref S[212], (j_134 * 0.75d), J.Add(y_132, (Val)(0.22d)), 0d);
_ = J.M(g_129, N.add, ref S[213], pot_135);
} } }
} } }
} else if ((kind_128 == 1d)) { Val m_136 = J.C(lv_51, (Val)new Three.Mesh((Val)new Three.SphereGeometry((0.6d + (J.N(J.C(R_123)) * 0.6d)), 8d, 5d, 0d, 6.283d, 0d, (Math.PI / 2d)), J.Get(self, N.clayM, ref S[214])));
_ = J.M(J.Get(m_136, N.position, ref S[215]), N.copy, ref S[216], p_127);
_ = J.Set(J.Get(m_136, N.scale, ref S[218]), N.y, ref S[219], 0.6d);
} else if ((kind_128 == 2d)) { Val m_137 = J.C(lv_51, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.3d, 0.42d, 0.9d, 9d), J.Get(self, N.brickM, ref S[220])));
_ = J.M(J.M(J.Get(m_137, N.position, ref S[221]), N.copy, ref S[222], p_127), N.setY, ref S[223], (J.Yn(p_127, ref S[224]) + 0.45d));
_ = J.Set(J.Get(m_137, N.rotation, ref S[226]), N.z, ref S[227], ((J.N(J.C(R_123)) < 0.3d) ? 1.4d : 0d));
_ = J.Set(m_137, N.castShadow, ref S[228], true);
} else { Val m_138 = J.C(lv_51, (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry((0.4d + (J.N(J.C(R_123)) * 0.5d)), 0d), J.Get(self, N.darkM, ref S[229])));
_ = J.M(J.M(J.Get(m_138, N.position, ref S[230]), N.copy, ref S[231], p_127), N.setY, ref S[232], (J.Yn(p_127, ref S[233]) + 0.15d));
_ = J.Set(J.Get(m_138, N.scale, ref S[235]), N.y, ref S[236], 0.6d);
}


} } }
}
{ Val hp_139 = J.C(Lp_54, J.X(J.Get(M_world.SD_98, N.heart, ref S[237]), ref S[238]), J.Z(J.Get(M_world.SD_98, N.heart, ref S[239]), ref S[240]));
_ = J.Set(self, N.heart, ref S[241], J.New((Val)M_entities.Heart_88, hp_139, s_43, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[242]), N.mat, ref S[243]), N.color, ref S[244]), N.setHex, ref S[245], 16756848d);
}
Val foes_57 = J.M(J.A(J.A((-12d), 4d, 0d), J.A(6d, (-16d), 0d), J.A((-2d), 12d, 1d), J.A((-34d), 24d, 0d), J.A(10d, (-30d), 1d), J.A(32d, 18d, 0d)), N.map, ref S[246], J.F1((_14, p14_0) => { Val x_140 = J.At(p14_0, 0d);
Val z_141 = J.At(p14_0, 1d);
Val k_142 = J.At(p14_0, 2d);
Val g_143 = (J.T(k_142) ? J.New((Val)M_entities.Gloomwing_81, M_world.P_148((Val)("slip"), J.N(x_140), J.N(z_141), 3d), s_43, "slip") : J.New((Val)M_entities.Gloomling_69, M_world.P_148((Val)("slip"), J.N(x_140), J.N(z_141), 0d), s_43, "slip"));
_ = J.Set(J.Get(J.Get(g_143, N.obj, ref S[249]), N.userData, ref S[250]), N.level, ref S[251], "slip");
return g_143;
}));
_ = J.MN(J.Get(G_42, N.gloomlings, ref S[252]), N.push, ref S[253], J.A0().AddAll(foes_57));
_ = J.Set(self, N.foes, ref S[254], foes_57);
return default(Val);
}
public static Val Slip_35_column(Val self, Val key_144, Val bed_145, Val H_146, Val p15_3) { Val o_147 = J.Def(p15_3) ? p15_3 : (Val)J.O0();
Val mat_148 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L7, (J.T(J.Get(o_147, N.baked, ref S[255])) ? BAKED_28 : SOFT_27), true)));
Val c_149 = J.O(L8, key_144, J.M(bed_145, N.clone, ref S[256]), H_146, COL_R_25, mat_148, !J.T(J.Get(o_147, N.baked, ref S[257])), (J.T(out Val t16, J.Get(o_147, N.lean, ref S[258])) ? t16 : (Val)(0d)), (J.T(out Val t17, J.Get(o_147, N.lean, ref S[259])) ? t17 : (Val)(0d)), J.M((J.T(out Val t18, (J.T(out Val t19, J.Get(o_147, N.leanDir, ref S[260])) ? t19 : J.Get(o_147, N.dir, ref S[261]))) ? t18 : J.At(WAYS_33, 0d)), N.clone, ref S[262]), (J.T(J.Get(o_147, N.none, ref S[263])) ? 0d : 1d), (J.T(J.Get(o_147, N.none, ref S[264])) ? "none" : "up"), 0d, false, false, 0d, J.O(L9, !J.T(J.Get(o_147, N.baked, ref S[265])), (J.T(out Val t20, J.Get(o_147, N.lean, ref S[266])) ? t20 : (Val)(0d)), J.M((J.T(out Val t21, (J.T(out Val t22, J.Get(o_147, N.leanDir, ref S[267])) ? t22 : J.Get(o_147, N.dir, ref S[268]))) ? t21 : J.At(WAYS_33, 0d)), N.clone, ref S[269]), !!J.T(J.Get(o_147, N.none, ref S[270]))));
Val bm_150 = J.M(self, N.lv, ref S[271], (Val)new Three.Mesh((Val)new Three.CircleGeometry(2.2d, 18d), J.Get(self, N.bedM, ref S[272])));
_ = J.Set(J.Get(bm_150, N.rotation, ref S[274]), N.x, ref S[275], ((-Math.PI) / 2d));
_ = J.M(J.M(J.Get(bm_150, N.position, ref S[276]), N.copy, ref S[277], bed_145), N.setY, ref S[278], (J.Yn(bed_145, ref S[279]) + 0.05d));
_ = J.Set(c_149, N.ring, ref S[281], J.M(self, N.lv, ref S[280], (Val)new Three.Mesh((Val)new Three.RingGeometry(2d, 2.25d, 24d), (Val)new Three.MeshBasicMaterial(J.O(L10, 16760960d, true, 0.3d, false)))));
_ = J.Set(J.Get(J.Get(c_149, N.ring, ref S[284]), N.rotation, ref S[285]), N.x, ref S[286], ((-Math.PI) / 2d));
_ = J.M(J.M(J.Get(J.Get(c_149, N.ring, ref S[287]), N.position, ref S[288]), N.copy, ref S[289], bed_145), N.setY, ref S[290], (J.Yn(bed_145, ref S[291]) + 0.08d));
_ = J.Set(c_149, N.g, ref S[293], J.M(self, N.lv, ref S[292], (Val)new Three.Group()));
_ = J.Set(c_149, N.body, ref S[295], (Val)new Three.Mesh(J.Get(self, N.colGeo, ref S[294]), mat_148));
_ = J.Set(J.Get(c_149, N.body, ref S[300]), N.castShadow, ref S[301], J.Set(J.Get(c_149, N.body, ref S[298]), N.receiveShadow, ref S[299], true));
_ = J.M(J.Get(c_149, N.g, ref S[302]), N.add, ref S[303], J.Get(c_149, N.body, ref S[304]));
_ = J.Set(c_149, N.mound, ref S[307], J.M(self, N.lv, ref S[305], (Val)new Three.Mesh(J.Get(self, N.moundGeo, ref S[306]), mat_148)));
_ = J.M(J.Get(J.Get(c_149, N.mound, ref S[308]), N.position, ref S[309]), N.copy, ref S[310], bed_145);
_ = J.M(J.Get(J.Get(c_149, N.mound, ref S[311]), N.scale, ref S[312]), N.set, ref S[313], (COL_R_25 * 1.7d), (J.N(H_146) * MOUND_26), (COL_R_25 * 1.7d));
_ = J.Set(J.Get(c_149, N.mound, ref S[315]), N.visible, ref S[316], false);
_ = J.Set(c_149, N.pf, ref S[321], J.O(L11, J.X(bed_145, ref S[317]), J.Z(bed_145, ref S[318]), COL_R_25, J.Add(J.Y(bed_145, ref S[319]), H_146), (J.N(J.Add(J.Y(bed_145, ref S[320]), H_146)) - 0.45d), false, c_149));
_ = J.M(J.Get(J.Get(self, N.G, ref S[322]), N.platforms, ref S[323]), N.push, ref S[324], J.Get(c_149, N.pf, ref S[325]));
_ = J.Set(c_149, N.ramp, ref S[326], J.O(L12, (Val)new Three.Vector3(), (Val)new Three.Vector3(1d, 0d, 0d), (-1d)));
_ = J.M(M_world.ramps_156, N.push, ref S[327], J.Get(c_149, N.ramp, ref S[328]));
_ = J.Set(c_149, N.step, ref S[329], J.O(L12, (Val)new Three.Vector3(), (Val)new Three.Vector3(1d, 0d, 0d), (-1d)));
_ = J.M(M_world.ramps_156, N.push, ref S[330], J.Get(c_149, N.step, ref S[331]));
_ = J.Set(c_149, N.col, ref S[334], J.O(L5, J.X(bed_145, ref S[332]), J.Z(bed_145, ref S[333]), COL_R_25, (-1000000000d)));
_ = J.M(M_world.colliders_155, N.push, ref S[335], J.Get(c_149, N.col, ref S[336]));
_ = J.M(J.Get(self, N.cols, ref S[337]), N.push, ref S[338], c_149);
_ = J.M(self, N.place, ref S[339], c_149);
return c_149;
}
public static Val Slip_35_pivot(Val self, Val c_151, Val p16_1) { Val out_152 = J.Def(p16_1) ? p16_1 : v3_29;
return J.M(J.M(out_152, N.copy, ref S[340], J.Get(c_151, N.bed, ref S[341])), N.addScaledVector, ref S[342], J.Get(c_151, N.dir, ref S[343]), J.Get(c_151, N.r, ref S[344]));
}
public static Val Slip_35_at(Val self, Val c_153, Val a_154, Val h_155, Val th_156, Val out_157) { double co_158 = Lib.Cos(J.N(th_156));
double si_159 = Lib.Sin(J.N(th_156));
return J.M(J.M(J.M(self, N.pivot, ref S[345], c_153, out_157), N.addScaledVector, ref S[346], J.Get(c_153, N.dir, ref S[347]), ((J.N(a_154) * co_158) + (J.N(h_155) * si_159))), N.setY, ref S[348], ((J.Yn(J.Get(c_153, N.bed, ref S[349]), ref S[350]) - (J.N(a_154) * si_159)) + (J.N(h_155) * co_158)));
}
public static Val Slip_35_axisEnds(Val self, Val c_160, Val A_161, Val B_162) { _ = J.M(self, N.at, ref S[351], c_160, (-J.Gn(c_160, N.r, ref S[352])), 0d, J.Get(c_160, N.lean, ref S[353]), A_161);
_ = J.M(self, N.at, ref S[354], c_160, (-J.Gn(c_160, N.r, ref S[355])), (J.N(J.Get(c_160, N.H, ref S[356])) * J.N(J.Get(c_160, N.k, ref S[357]))), J.Get(c_160, N.lean, ref S[358]), B_162);
return default(Val);
}
public static Val Slip_35_contact(Val self, Val c_163, Val th_164) { Val G_165 = J.Get(self, N.G, ref S[359]);
double co_166 = Lib.Cos(J.N(th_164));
double si_167 = Lib.Sin(J.N(th_164));
Val P0_168 = J.M(self, N.pivot, ref S[360], c_163, J.M(v4_30, N.clone, ref S[361]));
{ double h_169 = 0.8d;
for (; (h_169 <= J.N(J.Add(J.Get(c_163, N.H, ref S[363]), (Val)(0.01d)))); _ = (h_169 += 0.5d)) { { double x_170 = (J.Xn(P0_168, ref S[364]) + ((J.Xn(J.Get(c_163, N.dir, ref S[365]), ref S[366]) * h_169) * si_167));
double z_171 = (J.Zn(P0_168, ref S[367]) + ((J.Zn(J.Get(c_163, N.dir, ref S[368]), ref S[369]) * h_169) * si_167));
double y_172 = (J.Yn(J.Get(c_163, N.bed, ref S[370]), ref S[371]) + (h_169 * co_166));
double g_173 = M_world.groundAt_145(x_170, z_171, (y_172 + 40d));
if (((((g_173 != (-double.PositiveInfinity)) && (y_172 < (g_173 + 0.05d))) && (y_172 > (g_173 - 14d))) && (Lib.Hypot((x_170 - J.Xn(J.Get(c_163, N.bed, ref S[377]), ref S[378])), (z_171 - J.Zn(J.Get(c_163, N.bed, ref S[379]), ref S[380]))) > (J.Gn(c_163, N.r, ref S[381]) + 0.6d)))) { return (Val)(true);
}
{ Arr t28 = J.It((J.T(out Val t29, (J.NN(out Val t30, J.Get(G_165, N.spells, ref S[382])) ? J.Get(t30, N.pillars, ref S[383]) : default(Val))) ? t29 : J.A())); for (int it28 = 0; it28 < t28.n; it28++) { Val q_174 = t28.a[it28];
{ if (((((J.Gn(q_174, N.life, ref S[385]) > 0d) && (Lib.Hypot((x_170 - J.Xn(q_174, ref S[389])), (z_171 - J.Zn(q_174, ref S[390]))) < (J.Gn(q_174, N.r, ref S[391]) + 0.1d))) && (y_172 < J.N(J.Add(J.Get(q_174, N.top, ref S[393]), (Val)(0.05d))))) && (y_172 > (J.N(J.Get(q_174, N.@base, ref S[395])) - 1d)))) { return (Val)(true);
}
} } }
{ Arr t31 = J.It(J.Get(self, N.cols, ref S[396])); for (int it31 = 0; it31 < t31.n; it31++) { Val o_175 = t31.a[it31];
{ if ((((!J.Eq(o_175, c_163) && J.Eq(J.Get(o_175, N.state, ref S[397]), (Val)("up"))) && (J.N(J.Get(o_175, N.k, ref S[399])) > 0.9d)) && (J.N(J.M(self, N.axisDist, ref S[402], o_175, x_170, y_172, z_171)) < (J.Gn(o_175, N.r, ref S[403]) + 0.1d)))) { return (Val)(true);
}
} } }
{ Arr t32 = J.It(J.Get(self, N.decks, ref S[404])); for (int it32 = 0; it32 < t32.n; it32++) { Val d_176 = t32.a[it32];
{ if ((((Lib.Hypot((x_170 - J.Xn(d_176, ref S[408])), (z_171 - J.Zn(d_176, ref S[409]))) < J.Gn(d_176, N.r, ref S[410])) && (y_172 < J.N(J.Add(J.Get(d_176, N.top, ref S[412]), (Val)(0.05d))))) && (y_172 > (J.N(J.Get(d_176, N.top, ref S[414])) - 1.4d)))) { return (Val)(true);
}
} } }
} } }
return (Val)(false);
}
public static Val Slip_35_axisDist(Val self, Val c_177, Val x_178, Val y_179, Val z_180) { Val A_181 = J.M(self, N.at, ref S[415], c_177, (-J.Gn(c_177, N.r, ref S[416])), 0d, J.Get(c_177, N.lean, ref S[417]), (Val)new Three.Vector3());
Val B_182 = J.M(self, N.at, ref S[418], c_177, (-J.Gn(c_177, N.r, ref S[419])), (J.N(J.Get(c_177, N.H, ref S[420])) * J.N(J.Get(c_177, N.k, ref S[421]))), J.Get(c_177, N.lean, ref S[422]), (Val)new Three.Vector3());
double dx_183 = (J.Xn(B_182, ref S[423]) - J.Xn(A_181, ref S[424]));
double dy_184 = (J.Yn(B_182, ref S[425]) - J.Yn(A_181, ref S[426]));
double dz_185 = (J.Zn(B_182, ref S[427]) - J.Zn(A_181, ref S[428]));
double L2_186 = (((dx_183 * dx_183) + (dy_184 * dy_184)) + (dz_185 * dz_185));
double t_187 = ((L2_186 > 0d) ? Lib.Max(0d, Lib.Min(1d, (((((J.N(x_178) - J.Xn(A_181, ref S[429])) * dx_183) + ((J.N(y_179) - J.Yn(A_181, ref S[430])) * dy_184)) + ((J.N(z_180) - J.Zn(A_181, ref S[431])) * dz_185)) / L2_186))) : 0d);
return (Val)(Lib.Hypot(((J.N(x_178) - J.Xn(A_181, ref S[432])) - (dx_183 * t_187)), ((J.N(y_179) - J.Yn(A_181, ref S[433])) - (dy_184 * t_187)), ((J.N(z_180) - J.Zn(A_181, ref S[434])) - (dz_185 * t_187))));
}
public static Val Slip_35_place(Val self, Val c_188) { bool up_189 = (J.Eq(J.Get(c_188, N.state, ref S[435]), (Val)("up")) || J.Eq(J.Get(c_188, N.state, ref S[436]), (Val)("rise")));
Val th_190 = J.Get(c_188, N.lean, ref S[437]);
Val k_191 = J.Get(c_188, N.k, ref S[438]);
_ = J.Set(J.Get(c_188, N.g, ref S[440]), N.visible, ref S[441], (up_189 && (J.N(k_191) > 0.01d)));
_ = J.Set(J.Get(c_188, N.mound, ref S[444]), N.visible, ref S[445], J.Eq(J.Get(c_188, N.state, ref S[443]), (Val)("mound")));
_ = J.Set(J.Get(c_188, N.ring, ref S[449]), N.visible, ref S[450], (J.Eq(J.Get(c_188, N.state, ref S[447]), (Val)("none")) || J.Eq(J.Get(c_188, N.state, ref S[448]), (Val)("mound"))));
if (J.T(J.Get(J.Get(c_188, N.g, ref S[451]), N.visible, ref S[452]))) { _ = J.M(self, N.pivot, ref S[453], c_188, J.Get(J.Get(c_188, N.g, ref S[454]), N.position, ref S[455]));
_ = J.M(ax_32, N.set, ref S[456], J.Z(J.Get(c_188, N.dir, ref S[457]), ref S[458]), 0d, (-J.Xn(J.Get(c_188, N.dir, ref S[459]), ref S[460])));
_ = J.M(J.Get(J.Get(c_188, N.g, ref S[461]), N.quaternion, ref S[462]), N.setFromAxisAngle, ref S[463], ax_32, th_190);
_ = J.M(J.Get(J.Get(c_188, N.body, ref S[464]), N.position, ref S[465]), N.set, ref S[466], ((-J.Xn(J.Get(c_188, N.dir, ref S[467]), ref S[468])) * J.Gn(c_188, N.r, ref S[469])), 0d, ((-J.Zn(J.Get(c_188, N.dir, ref S[470]), ref S[471])) * J.Gn(c_188, N.r, ref S[472])));
_ = J.M(J.Get(J.Get(c_188, N.body, ref S[473]), N.scale, ref S[474]), N.set, ref S[475], J.Get(c_188, N.r, ref S[476]), (J.N(J.Get(c_188, N.H, ref S[477])) * J.N(k_191)), J.Get(c_188, N.r, ref S[478]));
}
bool walk_192 = ((J.Eq(J.Get(c_188, N.state, ref S[479]), (Val)("up")) && (J.N(th_190) >= WALK_22)) && (J.N(k_191) > 0.99d));
if (walk_192) { double h0_193 = Lib.Max((((-2d) * J.Gn(c_188, N.r, ref S[480])) * Math.Tan(Lib.Min(J.N(th_190), 1.5d))), ((-2d) * J.Gn(c_188, N.r, ref S[481])));
_ = J.M(self, N.at, ref S[482], c_188, ((-2d) * J.Gn(c_188, N.r, ref S[483])), h0_193, th_190, J.Get(J.Get(c_188, N.ramp, ref S[484]), N.a, ref S[485]));
_ = J.M(self, N.at, ref S[486], c_188, ((-2d) * J.Gn(c_188, N.r, ref S[487])), J.Get(c_188, N.H, ref S[488]), th_190, J.Get(J.Get(c_188, N.ramp, ref S[489]), N.b, ref S[490]));
_ = J.Set(J.Get(c_188, N.ramp, ref S[493]), N.w, ref S[494], (J.Gn(c_188, N.r, ref S[492]) * 1.05d));
double rise_194 = (J.Yn(J.Get(J.Get(c_188, N.ramp, ref S[495]), N.a, ref S[496]), ref S[497]) - J.Yn(J.Get(c_188, N.bed, ref S[498]), ref S[499]));
if ((rise_194 > 0.5d)) { double back_195 = Lib.Max(2.5d, (rise_194 * 1.7d));
_ = J.M(J.Get(J.Get(c_188, N.step, ref S[500]), N.b, ref S[501]), N.copy, ref S[502], J.Get(J.Get(c_188, N.ramp, ref S[503]), N.a, ref S[504]));
_ = J.M(J.M(J.Get(J.Get(c_188, N.step, ref S[505]), N.a, ref S[506]), N.copy, ref S[507], J.Get(J.Get(c_188, N.ramp, ref S[508]), N.a, ref S[509])), N.addScaledVector, ref S[510], J.Get(c_188, N.dir, ref S[511]), (-back_195));
_ = J.Set(J.Get(J.Get(c_188, N.step, ref S[523]), N.a, ref S[524]), N.y, ref S[525], M_world.groundAt_145(J.Xn(J.Get(J.Get(c_188, N.step, ref S[514]), N.a, ref S[515]), ref S[516]), J.Zn(J.Get(J.Get(c_188, N.step, ref S[517]), N.a, ref S[518]), ref S[519]), (J.Yn(J.Get(J.Get(c_188, N.ramp, ref S[520]), N.a, ref S[521]), ref S[522]) + 1d)));
if ((J.Yn(J.Get(J.Get(c_188, N.step, ref S[526]), N.a, ref S[527]), ref S[528]) == (-double.PositiveInfinity))) { _ = J.Set(J.Get(J.Get(c_188, N.step, ref S[533]), N.a, ref S[534]), N.y, ref S[535], J.Y(J.Get(c_188, N.bed, ref S[531]), ref S[532]));
}
_ = J.Set(J.Get(c_188, N.step, ref S[538]), N.w, ref S[539], (J.Gn(c_188, N.r, ref S[537]) * 1.05d));
} else { _ = J.Set(J.Get(c_188, N.step, ref S[541]), N.w, ref S[542], (-1d));
}
} else { _ = J.Set(J.Get(c_188, N.ramp, ref S[544]), N.w, ref S[545], (-1d));
_ = J.Set(J.Get(c_188, N.step, ref S[547]), N.w, ref S[548], (-1d));
}
if (((J.Eq(J.Get(c_188, N.state, ref S[549]), (Val)("up")) && (J.N(th_190) < WALK_22)) && (J.N(k_191) > 0.99d))) { Val T_196 = J.M(self, N.at, ref S[550], c_188, (-J.Gn(c_188, N.r, ref S[551])), J.Get(c_188, N.H, ref S[552]), th_190, v4_30);
_ = J.Set(J.Get(c_188, N.pf, ref S[555]), N.x, ref S[556], J.X(T_196, ref S[554]));
_ = J.Set(J.Get(c_188, N.pf, ref S[559]), N.z, ref S[560], J.Z(T_196, ref S[558]));
_ = J.Set(J.Get(c_188, N.pf, ref S[563]), N.top, ref S[564], J.Y(T_196, ref S[562]));
_ = J.Set(J.Get(c_188, N.pf, ref S[567]), N.bottom, ref S[568], (J.Yn(T_196, ref S[566]) - 0.45d));
_ = J.Set(J.Get(c_188, N.pf, ref S[571]), N.r, ref S[572], J.Get(c_188, N.r, ref S[570]));
_ = J.Set(J.Get(c_188, N.pf, ref S[574]), N.solid, ref S[575], true);
} else if (J.Eq(J.Get(c_188, N.state, ref S[576]), (Val)("mound"))) { _ = J.Set(J.Get(c_188, N.pf, ref S[580]), N.x, ref S[581], J.X(J.Get(c_188, N.bed, ref S[578]), ref S[579]));
_ = J.Set(J.Get(c_188, N.pf, ref S[585]), N.z, ref S[586], J.Z(J.Get(c_188, N.bed, ref S[583]), ref S[584]));
_ = J.Set(J.Get(c_188, N.pf, ref S[591]), N.top, ref S[592], (J.Yn(J.Get(c_188, N.bed, ref S[588]), ref S[589]) + ((J.N(J.Get(c_188, N.H, ref S[590])) * MOUND_26) * 0.8d)));
_ = J.Set(J.Get(c_188, N.pf, ref S[596]), N.bottom, ref S[597], (J.Yn(J.Get(c_188, N.bed, ref S[594]), ref S[595]) - 0.2d));
_ = J.Set(J.Get(c_188, N.pf, ref S[599]), N.r, ref S[600], (COL_R_25 * 1.4d));
_ = J.Set(J.Get(c_188, N.pf, ref S[602]), N.solid, ref S[603], true);
} else { _ = J.Set(J.Get(c_188, N.pf, ref S[605]), N.solid, ref S[606], false);
}

_ = J.Set(J.Get(c_188, N.col, ref S[612]), N.top, ref S[613], (((J.Eq(J.Get(c_188, N.state, ref S[608]), (Val)("up")) && (J.N(th_190) < WALK_22)) && (J.N(k_191) > 0.05d)) ? ((J.Yn(J.Get(c_188, N.bed, ref S[609]), ref S[610]) + ((J.N(J.Get(c_188, N.H, ref S[611])) * J.N(k_191)) * Lib.Cos(J.N(th_190)))) - 0.35d) : (-1000000000d)));
return default(Val);
}
public static Val Slip_35_riding(Val self, Val c_197) { Val pl_198 = J.Get(J.Get(self, N.G, ref S[614]), N.player, ref S[615]);
Val p_199 = J.Get(pl_198, N.pos, ref S[616]);
if (!J.T(J.Get(pl_198, N.grounded, ref S[617]))) { return (Val)(false);
}
if ((J.Eq(J.Get(pl_198, N.standingOn, ref S[618]), J.Get(c_197, N.pf, ref S[619])) && J.T(J.Get(J.Get(c_197, N.pf, ref S[620]), N.solid, ref S[621])))) { return (Val)(true);
}
return J.M(self, N.onRamp, ref S[622], J.Get(c_197, N.ramp, ref S[623]), p_199);
}
public static Val Slip_35_onRamp(Val self, Val r_200, Val p_201) { if ((J.N(J.Get(r_200, N.w, ref S[625])) < 0d)) { return (Val)(false);
}
double dx_202 = (J.Xn(J.Get(r_200, N.b, ref S[626]), ref S[627]) - J.Xn(J.Get(r_200, N.a, ref S[628]), ref S[629]));
double dz_203 = (J.Zn(J.Get(r_200, N.b, ref S[630]), ref S[631]) - J.Zn(J.Get(r_200, N.a, ref S[632]), ref S[633]));
double L2_204 = ((dx_202 * dx_202) + (dz_203 * dz_203));
double t_205 = ((((J.Xn(p_201, ref S[634]) - J.Xn(J.Get(r_200, N.a, ref S[635]), ref S[636])) * dx_202) + ((J.Zn(p_201, ref S[637]) - J.Zn(J.Get(r_200, N.a, ref S[638]), ref S[639])) * dz_203)) / L2_204);
if (((t_205 < 0d) || (t_205 > 1.02d))) { return (Val)(false);
}
if ((Lib.Hypot(((J.Xn(p_201, ref S[647]) - J.Xn(J.Get(r_200, N.a, ref S[648]), ref S[649])) - (dx_202 * t_205)), ((J.Zn(p_201, ref S[650]) - J.Zn(J.Get(r_200, N.a, ref S[651]), ref S[652])) - (dz_203 * t_205))) > J.N(J.Get(r_200, N.w, ref S[653])))) { return (Val)(false);
}
return (Val)((Math.Abs((J.Yn(p_201, ref S[661]) - (J.Yn(J.Get(r_200, N.a, ref S[662]), ref S[663]) + ((J.Yn(J.Get(r_200, N.b, ref S[664]), ref S[665]) - J.Yn(J.Get(r_200, N.a, ref S[666]), ref S[667])) * Lib.Min(1d, t_205))))) < 0.4d));
}
public static Val Slip_35_bake(Val self, Val c_206) { if (!J.T(J.Get(c_206, N.soft, ref S[668]))) { return default(Val);
}
Val G_207 = J.Get(self, N.G, ref S[669]);
_ = J.Set(c_206, N.soft, ref S[670], false);
_ = J.M(J.Get(J.Get(c_206, N.mat, ref S[671]), N.color, ref S[672]), N.setHex, ref S[673], BAKED_28);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
Val m_208 = J.M(self, N.mid, ref S[674], c_206);
_ = M_fx.burst_22(m_208, J.O(L13, 40d, 16751184d, 5d, 0.8d, 0.55d, 2d));
_ = M_input.rumble_8(0.4d, 0.3d, 160d);
if (J.T(J.Get(c_206, N.moving, ref S[675]))) { _ = J.Set(self, N.caughtAt, ref S[677], J.Get(self, N.t, ref S[676]));
}
_ = J.Set(c_206, N.target, ref S[679], J.Get(c_206, N.lean, ref S[678]));
_ = J.Set(c_206, N.moving, ref S[680], false);
_ = J.Set(c_206, N.press, ref S[681], 0d);
_ = J.M(G_207, N.hintOnce, ref S[682], "slip-baked", "Baked hard. It holds you now, and no wind will bend it. Tide softens it again.", 8d);
return default(Val);
}
public static Val Slip_35_soften(Val self, Val c_209) { if (J.T(J.Get(c_209, N.soft, ref S[683]))) { return default(Val);
}
_ = J.Set(c_209, N.soft, ref S[684], true);
_ = J.M(J.Get(J.Get(c_209, N.mat, ref S[685]), N.color, ref S[686]), N.setHex, ref S[687], SOFT_27);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(self, N.mid, ref S[688], c_209), J.O(L13, 30d, 14215408d, 4d, 0.7d, 0.5d, 2d));
_ = J.M(J.Get(self, N.G, ref S[689]), N.hintOnce, ref S[690], "slip-soft", "Soft again: the wind can bend it, and it will give under you.", 7d);
return default(Val);
}
public static Val Slip_35_slump(Val self, Val c_210) { Val G_211 = J.Get(self, N.G, ref S[691]);
_ = J.Set(c_210, N.state, ref S[692], "mound");
_ = J.Set(c_210, N.lean, ref S[694], J.Set(c_210, N.target, ref S[693], 0d));
_ = J.Set(c_210, N.press, ref S[695], 0d);
_ = J.Set(c_210, N.rest, ref S[696], false);
_ = J.Set(c_210, N.moving, ref S[697], false);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
if (J.NN(out Val t59, J.Get(G_211, N.shake, ref S[698]))) { _ = J.CS(t59, G_211, 0.25d); }
_ = M_fx.burst_22(J.M(J.M(J.Get(c_210, N.bed, ref S[699]), N.clone, ref S[700]), N.setY, ref S[701], (J.Yn(J.Get(c_210, N.bed, ref S[702]), ref S[703]) + 1d)), J.O(L14, 34d, 9076848d, 4d, 0.8d, 0.7d));
_ = J.M(self, N.place, ref S[704], c_210);
_ = J.M(G_211, N.hintOnce, ref S[705], "slip-slump", "Soft clay gives under your weight. Bake it with Ember first, and it holds. Terra on its bed raises it again.", 10d);
return default(Val);
}
public static Val Slip_35_raise(Val self, Val c_212) { Val G_213 = J.Get(self, N.G, ref S[706]);
_ = J.Set(c_212, N.state, ref S[707], "rise");
_ = J.Set(c_212, N.riseT, ref S[708], 0d);
_ = J.Set(c_212, N.k, ref S[709], 0d);
_ = J.Set(c_212, N.lean, ref S[711], J.Set(c_212, N.target, ref S[710], 0d));
_ = J.Set(c_212, N.soft, ref S[712], true);
_ = J.M(J.Get(J.Get(c_212, N.mat, ref S[713]), N.color, ref S[714]), N.setHex, ref S[715], SOFT_27);
_ = J.Set(c_212, N.press, ref S[716], 0d);
_ = J.Set(c_212, N.rest, ref S[717], false);
_ = J.Set(c_212, N.moving, ref S[718], false);
_ = J.M(J.Get(c_212, N.dir, ref S[719]), N.copy, ref S[720], J.Get(J.Get(c_212, N.init, ref S[721]), N.dir, ref S[722]));
_ = M_audio.sfx_20((Val)("rumble"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(c_212, N.bed, ref S[723]), N.clone, ref S[724]), N.setY, ref S[725], (J.Yn(J.Get(c_212, N.bed, ref S[726]), ref S[727]) + 0.5d)), J.O(L14, 30d, 11573886d, 4d, 0.7d, 0.6d));
_ = J.M(self, N.place, ref S[728], c_212);
return default(Val);
}
public static Val Slip_35_mid(Val self, Val c_214) { return J.M(self, N.at, ref S[729], c_214, (-J.Gn(c_214, N.r, ref S[730])), ((J.N(J.Get(c_214, N.H, ref S[731])) * J.N(J.Get(c_214, N.k, ref S[732]))) * 0.5d), J.Get(c_214, N.lean, ref S[733]), (Val)new Three.Vector3());
}
public static Val Slip_35_aimPt(Val self, Val c_215) { Val p_216 = J.Get(J.Get(J.Get(self, N.G, ref S[734]), N.player, ref S[735]), N.pos, ref S[736]);
Val A_217 = J.M(self, N.at, ref S[737], c_215, (-J.Gn(c_215, N.r, ref S[738])), 1.2d, J.Get(c_215, N.lean, ref S[739]), (Val)new Three.Vector3());
Val B_218 = J.M(self, N.at, ref S[740], c_215, (-J.Gn(c_215, N.r, ref S[741])), Lib.Max(1.3d, ((J.N(J.Get(c_215, N.H, ref S[742])) * J.N(J.Get(c_215, N.k, ref S[743]))) - 1d)), J.Get(c_215, N.lean, ref S[744]), (Val)new Three.Vector3());
Val d_219 = J.M(J.M(B_218, N.clone, ref S[745]), N.sub, ref S[746], A_217);
double L2_220 = J.N(J.M(d_219, N.lengthSq, ref S[747]));
double t_221 = ((L2_220 > 0d) ? Lib.Max(0d, Lib.Min(1d, (((((J.Xn(p_216, ref S[748]) - J.Xn(A_217, ref S[749])) * J.Xn(d_219, ref S[750])) + (((J.Yn(p_216, ref S[751]) + 1d) - J.Yn(A_217, ref S[752])) * J.Yn(d_219, ref S[753]))) + ((J.Zn(p_216, ref S[754]) - J.Zn(A_217, ref S[755])) * J.Zn(d_219, ref S[756]))) / L2_220))) : 0d);
return J.M(A_217, N.addScaledVector, ref S[757], d_219, t_221);
}
public static Val Slip_35_hitCol(Val self, Val c_222, Val pos_223, Val r_224) { if (J.Eq(J.Get(c_222, N.state, ref S[758]), (Val)("mound"))) { return (Val)((J.N(J.M(pos_223, N.distanceTo, ref S[765], J.M(J.M(v3_29, N.copy, ref S[766], J.Get(c_222, N.bed, ref S[767])), N.setY, ref S[768], (J.Yn(J.Get(c_222, N.bed, ref S[769]), ref S[770]) + 0.6d)))) < J.N(J.Add((Val)((COL_R_25 * 1.7d)), r_224))));
}
if ((!J.Eq(J.Get(c_222, N.state, ref S[771]), (Val)("up")) && !J.Eq(J.Get(c_222, N.state, ref S[772]), (Val)("rise")))) { return (Val)(false);
}
return (Val)((J.N(J.M(self, N.axisDist, ref S[778], c_222, J.X(pos_223, ref S[779]), J.Y(pos_223, ref S[780]), J.Z(pos_223, ref S[781]))) < J.N(J.Add(J.Add(J.Get(c_222, N.r, ref S[782]), r_224), (Val)(0.3d)))));
}
public static Val Slip_35_ottSetup(Val self, Val at_225) { Val G_226 = J.Get(self, N.G, ref S[783]);
Val side_227 = (Val)new Three.Vector3(1d, 0d, 0d);
_ = J.Set(self, N.ott, ref S[784], J.A());
{ double i_228 = 0d;
for (; (i_228 < 3d); i_228++) { { Val p_229 = J.M(J.M(at_225, N.clone, ref S[785]), N.addScaledVector, ref S[786], side_227, ((i_228 - 1d) * 3.4d));
_ = J.Set(p_229, N.y, ref S[790], M_world.groundAt_145(J.Xn(p_229, ref S[787]), J.Zn(p_229, ref S[788]), (J.Yn(p_229, ref S[789]) + 4d)));
Val g_230 = J.M(self, N.lv, ref S[791], (Val)new Three.Group());
_ = J.M(J.Get(g_230, N.position, ref S[792]), N.copy, ref S[793], p_229);
Val leg_231 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.18d, 0.24d, 0.8d, 8d), J.Get(self, N.woodM, ref S[794]));
_ = J.Set(J.Get(leg_231, N.position, ref S[796]), N.y, ref S[797], 0.4d);
_ = J.M(g_230, N.add, ref S[798], leg_231);
Val wheel_232 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.7d, 0.7d, 0.12d, 16d), J.Get(self, N.darkM, ref S[799]));
_ = J.Set(J.Get(wheel_232, N.position, ref S[801]), N.y, ref S[802], 0.86d);
_ = J.M(g_230, N.add, ref S[803], wheel_232);
Val mat_233 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L7, 13154456d, true)));
Val lump_234 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.42d, 10d, 7d), mat_233);
_ = J.Set(J.Get(lump_234, N.position, ref S[805]), N.y, ref S[806], 1.15d);
_ = J.Set(J.Get(lump_234, N.scale, ref S[808]), N.y, ref S[809], 0.7d);
_ = J.M(g_230, N.add, ref S[810], lump_234);
Val jp_235 = J.M(J.A(J.A(0d, 0d), J.A(0.32d, 0.02d), J.A(0.42d, 0.3d), J.A(0.36d, 0.6d), J.A(0.2d, 0.8d), J.A(0.16d, 1d), J.A(0.24d, 1.08d), J.A(0.2d, 1.1d)), N.map, ref S[811], J.F1((_32, p32_0) => { Val r_237 = J.At(p32_0, 0d);
Val y_238 = J.At(p32_0, 1d);
return (Val)new Three.Vector2(r_237, y_238); }));
Val jug_236 = (Val)new Three.Mesh((Val)new Three.LatheGeometry(jp_235, 12d), mat_233);
_ = J.Set(J.Get(jug_236, N.position, ref S[813]), N.y, ref S[814], 0.92d);
_ = J.Set(jug_236, N.visible, ref S[815], false);
_ = J.M(g_230, N.add, ref S[816], jug_236);
_ = J.M(J.Get(self, N.ott, ref S[817]), N.push, ref S[818], J.O(L15, i_228, J.M(J.M(p_229, N.clone, ref S[819]), N.setY, ref S[820], (J.Yn(p_229, ref S[821]) + 1.15d)), g_230, wheel_232, lump_234, jug_236, mat_233, (J.T(J.Get(J.Get(J.Get(G_226, N.state, ref S[822]), N.slip, ref S[823]), N.ott, ref S[824])) ? "fired" : "dry"), 0d));
} } }
{ Arr t65 = J.It(J.Get(self, N.ott, ref S[825])); for (int it65 = 0; it65 < t65.n; it65++) { Val w_239 = t65.a[it65];
{ _ = J.M(self, N.ottLook, ref S[826], w_239);
} } }
return default(Val);
}
public static Val Slip_35_ottLook(Val self, Val w_240) { Val s_241 = J.Get(w_240, N.st, ref S[827]);
_ = J.Set(J.Get(w_240, N.lump, ref S[829]), N.visible, ref S[830], ((J.Eq(s_241, (Val)("dry")) || J.Eq(s_241, (Val)("soft"))) || J.Eq(s_241, (Val)("lump"))));
_ = J.Set(J.Get(w_240, N.jug, ref S[832]), N.visible, ref S[833], (J.Eq(s_241, (Val)("jug")) || J.Eq(s_241, (Val)("fired"))));
_ = J.M(J.Get(J.Get(w_240, N.mat, ref S[834]), N.color, ref S[835]), N.setHex, ref S[836], (J.Eq(s_241, (Val)("dry")) ? 13154456d : ((J.Eq(s_241, (Val)("soft")) || J.Eq(s_241, (Val)("jug"))) ? 9078140d : BAKED_28)));
_ = J.M(J.Get(J.Get(w_240, N.lump, ref S[837]), N.scale, ref S[838]), N.set, ref S[839], 1d, (J.Eq(s_241, (Val)("lump")) ? 0.5d : 0.7d), 1d);
return default(Val);
}
public static Val Slip_35_here(Val self) { return (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[840]), N.level, ref S[841]), (Val)("slip")));
}
public static Val Slip_35_fireAt(Val self, Val pos_242, Val r_243) { if (!J.T(J.M(self, N.here, ref S[842]))) { return (Val)(false);
}
Val G_244 = J.Get(self, N.G, ref S[843]);
Val S_245 = J.Get(J.Get(G_244, N.state, ref S[844]), N.slip, ref S[845]);
{ Arr t70 = J.It(J.Get(self, N.lamps, ref S[846])); for (int it70 = 0; it70 < t70.n; it70++) { Val l_250 = t70.a[it70];
{ if ((!J.T(J.GetK(J.Get(S_245, N.lamps, ref S[847]), J.Get(l_250, N.i, ref S[848]))) && (J.N(J.M(pos_242, N.distanceTo, ref S[852], J.Get(J.Get(l_250, N.lamp, ref S[853]), N.top, ref S[854]))) < J.N(J.Add((Val)(1.6d), r_243))))) { _ = J.M(self, N.lightLamp, ref S[855], J.Get(l_250, N.i, ref S[856]));
return (Val)(true);
}
} } }
Val wn_246 = Val.Null;
double wd_247 = 1000000000d;
{ Arr t71 = J.It((J.T(out Val t72, J.Get(self, N.ott, ref S[857])) ? t72 : J.A())); for (int it71 = 0; it71 < t71.n; it71++) { Val w_251 = t71.a[it71];
{ double d_252 = J.N(J.M(pos_242, N.distanceTo, ref S[858], J.Get(w_251, N.pos, ref S[859])));
if (((d_252 < J.N(J.Add((Val)(1d), r_243))) && (d_252 < wd_247))) { _ = (wd_247 = d_252);
_ = (wn_246 = w_251);
}
} } }
if (J.T(wn_246)) { Val w_253 = wn_246;
if (J.Eq(J.Get(w_253, N.st, ref S[860]), (Val)("jug"))) { _ = J.Set(w_253, N.st, ref S[861], "fired");
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(w_253, N.pos, ref S[862]), N.clone, ref S[863]), J.O(L14, 26d, 16751184d, 4d, 0.7d, 0.45d));
_ = J.M(self, N.ottLook, ref S[864], w_253);
} else if (J.Eq(J.Get(w_253, N.st, ref S[865]), (Val)("soft"))) { _ = J.Set(w_253, N.st, ref S[866], "lump");
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = J.M(self, N.ottLook, ref S[867], w_253);
_ = J.M(G_244, N.hintOnce, ref S[868], "slip-ott-lump", "Fired as a lump. Wet it to start again: it has to be thrown on the wheel first.", 8d);
}

return (Val)(true);
}
Val best_248 = Val.Null;
double bd_249 = 1000000000d;
{ Arr t73 = J.It(J.Get(self, N.cols, ref S[869])); for (int it73 = 0; it73 < t73.n; it73++) { Val c_254 = t73.a[it73];
{ if ((J.T(J.Get(c_254, N.soft, ref S[870])) && J.T(J.M(self, N.hitCol, ref S[871], c_254, pos_242, r_243)))) { double d_255 = J.N(J.M(pos_242, N.distanceTo, ref S[872], J.M(self, N.mid, ref S[873], c_254)));
if ((d_255 < bd_249)) { _ = (bd_249 = d_255);
_ = (best_248 = c_254);
}
}
} } }
if (J.T(best_248)) { _ = J.M(self, N.bake, ref S[874], best_248);
return (Val)(true);
}
return (Val)(false);
}
public static Val Slip_35_waterAt(Val self, Val pos_256, Val r_257) { if (!J.T(J.M(self, N.here, ref S[875]))) { return (Val)(false);
}
Val G_258 = J.Get(self, N.G, ref S[876]);
bool hit_259 = false;
{ Arr t74 = J.It(J.Get(self, N.cols, ref S[877])); for (int it74 = 0; it74 < t74.n; it74++) { Val c_260 = t74.a[it74];
{ if ((!J.T(J.Get(c_260, N.soft, ref S[878])) && J.T(J.M(self, N.hitCol, ref S[879], c_260, pos_256, J.Add(r_257, (Val)(0.4d)))))) { _ = J.M(self, N.soften, ref S[880], c_260);
_ = (hit_259 = true);
}
} } }
{ Arr t75 = J.It((J.T(out Val t76, J.Get(self, N.ott, ref S[881])) ? t76 : J.A())); for (int it75 = 0; it75 < t75.n; it75++) { Val w_261 = t75.a[it75];
{ if (((J.N(J.M(pos_256, N.distanceTo, ref S[884], J.Get(w_261, N.pos, ref S[885]))) < J.N(J.Add((Val)(1.4d), r_257))) && (J.Eq(J.Get(w_261, N.st, ref S[886]), (Val)("dry")) || J.Eq(J.Get(w_261, N.st, ref S[887]), (Val)("lump"))))) { _ = J.Set(w_261, N.st, ref S[888], "soft");
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(w_261, N.pos, ref S[889]), N.clone, ref S[890]), J.O(L14, 16d, 14215408d, 3d, 0.5d, 0.4d));
_ = J.M(self, N.ottLook, ref S[891], w_261);
_ = (hit_259 = true);
}
} } }
return (Val)(hit_259);
}
public static Val Slip_35_gust(Val self, Val pl_262, Val f_263) { if ((!J.T(J.M(self, N.here, ref S[892])) || J.T((J.NN(out Val t77, J.Get(J.Get(self, N.G, ref S[893]), N.ray, ref S[894])) ? J.Get(t77, N.riding, ref S[895]) : default(Val))))) { return default(Val);
}
Val G_264 = J.Get(self, N.G, ref S[896]);
Val p_265 = J.Get(pl_262, N.pos, ref S[897]);
{ Val w_269 = Val.Null;
double wd_270 = 1000000000d;
{ Arr t78 = J.It((J.T(out Val t79, J.Get(self, N.ott, ref S[898])) ? t79 : J.A())); for (int it78 = 0; it78 < t78.n; it78++) { Val q_271 = t78.a[it78];
{ double dx_272 = (J.Xn(J.Get(q_271, N.pos, ref S[899]), ref S[900]) - J.Xn(p_265, ref S[901]));
double dz_273 = (J.Zn(J.Get(q_271, N.pos, ref S[902]), ref S[903]) - J.Zn(p_265, ref S[904]));
double d_274 = Lib.Hypot(dx_272, dz_273);
if (((((d_274 < 10d) && (d_274 < wd_270)) && (Math.Abs((J.Yn(J.Get(q_271, N.pos, ref S[908]), ref S[909]) - J.Yn(p_265, ref S[910]))) < 4d)) && ((d_274 < 2d) || ((((dx_272 * J.Xn(f_263, ref S[913])) + (dz_273 * J.Zn(f_263, ref S[914]))) / d_274) > 0.5d)))) { _ = (wd_270 = d_274);
_ = (w_269 = q_271);
}
} } }
if ((J.T(w_269) && J.Eq(J.Get(w_269, N.st, ref S[915]), (Val)("soft")))) { _ = J.Set(w_269, N.st, ref S[916], "jug");
_ = J.Set(w_269, N.spin, ref S[917], 1.2d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(w_269, N.pos, ref S[918]), N.clone, ref S[919]), J.O(L16, 18d, 13629183d, 4d, 0.4d, 0.35d, true));
_ = J.M(self, N.ottLook, ref S[920], w_269);
return default(Val);
}
if ((J.T(w_269) && J.Eq(J.Get(w_269, N.st, ref S[921]), (Val)("dry")))) { _ = J.M(G_264, N.hintOnce, ref S[922], "slip-ott-dry", "Too dry to throw. Wet it first.", 6d);
return default(Val);
}
}
Val best_266 = Val.Null;
double bd_267 = 1000000000d;
{ Arr t82 = J.It(J.Get(self, N.cols, ref S[923])); for (int it82 = 0; it82 < t82.n; it82++) { Val c_275 = t82.a[it82];
{ if ((!J.Eq(J.Get(c_275, N.state, ref S[924]), (Val)("up")) || (J.N(J.Get(c_275, N.k, ref S[926])) < 0.99d))) { continue;
}
Val A_276 = J.M(self, N.at, ref S[927], c_275, (-J.Gn(c_275, N.r, ref S[928])), 0d, J.Get(c_275, N.lean, ref S[929]), v3_29);
double dx_277 = (J.Xn(A_276, ref S[930]) - J.Xn(p_265, ref S[931]));
double dz_278 = (J.Zn(A_276, ref S[932]) - J.Zn(p_265, ref S[933]));
double d_279 = Lib.Hypot(dx_277, dz_278);
if (((((d_279 < 12d) && (d_279 < bd_267)) && (Math.Abs((J.Yn(A_276, ref S[936]) - J.Yn(p_265, ref S[937]))) < 6d)) && ((d_279 < 2.5d) || ((((dx_277 * J.Xn(f_263, ref S[940])) + (dz_278 * J.Zn(f_263, ref S[941]))) / d_279) > 0.5d)))) { _ = (bd_267 = d_279);
_ = (best_266 = c_275);
}
} } }
Val c_268 = best_266;
if (!J.T(c_268)) { return default(Val);
}
_ = M_fx.burst_22(J.M(self, N.mid, ref S[942], c_268), J.O(L16, 14d, 13629183d, 4d, 0.4d, 0.45d, true));
if (!J.T(J.Get(c_268, N.soft, ref S[943]))) { _ = J.M(G_264, N.hintOnce, ref S[944], "slip-hard", "Baked hard: the wind cannot bend it. Tide softens baked clay.", 7d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
return default(Val);
}
if (((J.N(J.Get(c_268, N.lean, ref S[946])) < 0.02d) && (J.N(J.Get(c_268, N.target, ref S[948])) < 0.02d))) { _ = J.M(J.Get(c_268, N.dir, ref S[949]), N.copy, ref S[950], snap_34(J.Xn(f_263, ref S[951]), J.Zn(f_263, ref S[952])));
_ = J.Set(c_268, N.target, ref S[953], STEP_20);
_ = J.Set(c_268, N.rest, ref S[954], false);
} else { double d_280 = ((J.Xn(f_263, ref S[955]) * J.Xn(J.Get(c_268, N.dir, ref S[956]), ref S[957])) + (J.Zn(f_263, ref S[958]) * J.Zn(J.Get(c_268, N.dir, ref S[959]), ref S[960])));
if ((d_280 > 0.35d)) { if ((J.T(J.Get(c_268, N.rest, ref S[961])) && J.T(J.M(self, N.contact, ref S[962], c_268, J.Add(J.Get(c_268, N.lean, ref S[963]), (Val)(0.03d)))))) { _ = J.M(G_264, N.hintOnce, ref S[964], "slip-rest", "It rests on something: it will lean no further that way.", 6d);
} else { _ = J.Set(c_268, N.rest, ref S[965], false);
}
if (!J.T(J.Get(c_268, N.rest, ref S[966]))) { _ = J.Set(c_268, N.target, ref S[968], Lib.Min((Math.PI / 2d), ((Lib.Round((J.N(J.Get(c_268, N.target, ref S[967])) / STEP_20)) * STEP_20) + STEP_20)));
}
} else if ((d_280 < (-0.35d))) { _ = J.Set(c_268, N.target, ref S[970], Lib.Max(0d, ((Lib.Round((J.N(J.Get(c_268, N.target, ref S[969])) / STEP_20)) * STEP_20) - STEP_20)));
_ = J.Set(c_268, N.rest, ref S[971], false);
} else { _ = J.M(G_264, N.hintOnce, ref S[972], "slip-side", "From the side the wind only shakes it. Gust from behind to lean it further, or from in front to stand it up.", 8d);
}

}
_ = J.M(G_264, N.hintOnce, ref S[973], "slip-lean", "The wind leans soft clay, a step at a time, until it rests on something.", 7d);
return default(Val);
}
public static Val Slip_35_terraAt(Val self, Val t_281) { if (!J.T(J.M(self, N.here, ref S[974]))) { return (Val)(false);
}
Val p_282 = J.Get(J.Get(J.Get(self, N.G, ref S[975]), N.player, ref S[976]), N.pos, ref S[977]);
{ Arr t83 = J.It(J.Get(self, N.cols, ref S[978])); for (int it83 = 0; it83 < t83.n; it83++) { Val c_283 = t83.a[it83];
{ if ((((J.Eq(J.Get(c_283, N.state, ref S[979]), (Val)("none")) || J.Eq(J.Get(c_283, N.state, ref S[980]), (Val)("mound"))) && (Lib.Hypot((J.Xn(p_282, ref S[987]) - J.Xn(J.Get(c_283, N.bed, ref S[988]), ref S[989])), (J.Zn(p_282, ref S[990]) - J.Zn(J.Get(c_283, N.bed, ref S[991]), ref S[992]))) < 2d)) && (Math.Abs((J.Yn(p_282, ref S[996]) - J.Yn(J.Get(c_283, N.bed, ref S[997]), ref S[998]))) < 1.6d))) { _ = J.M(self, N.raise, ref S[999], c_283);
return (Val)(true);
}
} } }
{ Arr t84 = J.It(J.Get(self, N.cols, ref S[1000])); for (int it84 = 0; it84 < t84.n; it84++) { Val c_284 = t84.a[it84];
{ if ((((Lib.Hypot((J.Xn(t_281, ref S[1007]) - J.Xn(J.Get(c_284, N.bed, ref S[1008]), ref S[1009])), (J.Zn(t_281, ref S[1010]) - J.Zn(J.Get(c_284, N.bed, ref S[1011]), ref S[1012]))) < 2.4d) && (Math.Abs((J.Yn(t_281, ref S[1016]) - J.Yn(J.Get(c_284, N.bed, ref S[1017]), ref S[1018]))) < 3d)) && (Math.Abs((J.Yn(p_282, ref S[1022]) - J.Yn(J.Get(c_284, N.bed, ref S[1023]), ref S[1024]))) < 6d))) { _ = J.M(self, N.raise, ref S[1025], c_284);
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Slip_35_targets(Val self, Val consider_285, Val wantFire_286, Val wantWater_287) { Val p_289 = default(Val);
if (!J.T(J.M(self, N.here, ref S[1026]))) { return default(Val);
}
Val G_288 = J.Get(self, N.G, ref S[1027]);
p_289 = J.Get(J.Get(G_288, N.player, ref S[1028]), N.pos, ref S[1029]);
Val k_290 = (J.T(wantFire_286) ? (Val)("ember") : (J.T(wantWater_287) ? (Val)("tide") : J.Get(J.Get(G_288, N.spells, ref S[1030]), N.kind, ref S[1031])));
Val S_291 = J.Get(J.Get(G_288, N.state, ref S[1032]), N.slip, ref S[1033]);
bool near_292(Val q_293, double r_294, double dy_295) => ((Lib.Hypot((J.Xn(q_293, ref S[1038]) - J.Xn(p_289, ref S[1039])), (J.Zn(q_293, ref S[1040]) - J.Zn(p_289, ref S[1041]))) < r_294) && (Math.Abs((J.Yn(q_293, ref S[1044]) - J.Yn(p_289, ref S[1045]))) < dy_295));
if ((J.Eq(k_290, (Val)("ember")) || J.Eq(k_290, (Val)("fire")))) { { Arr t85 = J.It(J.Get(self, N.lamps, ref S[1046])); for (int it85 = 0; it85 < t85.n; it85++) { Val l_296 = t85.a[it85];
{ if ((!J.T(J.GetK(J.Get(S_291, N.lamps, ref S[1047]), J.Get(l_296, N.i, ref S[1048]))) && near_292(J.Get(J.Get(l_296, N.lamp, ref S[1049]), N.top, ref S[1050]), 30d, 12d))) { _ = J.C(consider_285, J.M(J.Get(J.Get(l_296, N.lamp, ref S[1051]), N.top, ref S[1052]), N.clone, ref S[1053]), 0.3d);
}
} } }
{ Arr t86 = J.It(J.Get(self, N.cols, ref S[1054])); for (int it86 = 0; it86 < t86.n; it86++) { Val c_297 = t86.a[it86];
{ if (((J.T(J.Get(c_297, N.soft, ref S[1055])) && J.Eq(J.Get(c_297, N.state, ref S[1056]), (Val)("up"))) && (J.N(J.Get(c_297, N.k, ref S[1058])) > 0.99d))) { Val a_298 = J.M(self, N.aimPt, ref S[1059], c_297);
if (near_292(a_298, 26d, 12d)) { _ = J.C(consider_285, a_298, ((J.N(J.Get(c_297, N.lean, ref S[1061])) > 0.05d) ? 0.35d : 0.15d));
}
}
} } }
{ Arr t87 = J.It((J.T(out Val t88, J.Get(self, N.ott, ref S[1062])) ? t88 : J.A())); for (int it87 = 0; it87 < t87.n; it87++) { Val w_299 = t87.a[it87];
{ if ((J.Eq(J.Get(w_299, N.st, ref S[1063]), (Val)("jug")) && near_292(J.Get(w_299, N.pos, ref S[1064]), 20d, 9d))) { _ = J.C(consider_285, J.M(J.Get(w_299, N.pos, ref S[1065]), N.clone, ref S[1066]), 0.4d);
}
} } }
}
if ((J.Eq(k_290, (Val)("tide")) || J.Eq(k_290, (Val)("water")))) { { Arr t89 = J.It(J.Get(self, N.cols, ref S[1067])); for (int it89 = 0; it89 < t89.n; it89++) { Val c_300 = t89.a[it89];
{ if ((!J.T(J.Get(c_300, N.soft, ref S[1068])) && J.Eq(J.Get(c_300, N.state, ref S[1069]), (Val)("up")))) { Val a_301 = J.M(self, N.aimPt, ref S[1070], c_300);
if (near_292(a_301, 22d, 12d)) { _ = J.C(consider_285, a_301, 0.25d);
}
}
} } }
{ Arr t90 = J.It((J.T(out Val t91, J.Get(self, N.ott, ref S[1071])) ? t91 : J.A())); for (int it90 = 0; it90 < t90.n; it90++) { Val w_302 = t90.a[it90];
{ if (((J.Eq(J.Get(w_302, N.st, ref S[1072]), (Val)("dry")) || J.Eq(J.Get(w_302, N.st, ref S[1073]), (Val)("lump"))) && near_292(J.Get(w_302, N.pos, ref S[1074]), 20d, 9d))) { _ = J.C(consider_285, J.M(J.Get(w_302, N.pos, ref S[1075]), N.clone, ref S[1076]), 0.4d);
}
} } }
}
if (J.Eq(k_290, (Val)("gale"))) { { Arr t92 = J.It(J.Get(self, N.cols, ref S[1077])); for (int it92 = 0; it92 < t92.n; it92++) { Val c_303 = t92.a[it92];
{ if (((J.T(J.Get(c_303, N.soft, ref S[1078])) && J.Eq(J.Get(c_303, N.state, ref S[1079]), (Val)("up"))) && (J.N(J.Get(c_303, N.k, ref S[1081])) > 0.99d))) { Val A_304 = J.M(self, N.at, ref S[1082], c_303, (-J.Gn(c_303, N.r, ref S[1083])), 1.5d, J.Get(c_303, N.lean, ref S[1084]), (Val)new Three.Vector3());
if (near_292(A_304, 12d, 6d)) { _ = J.C(consider_285, A_304, 0.3d);
}
}
} } }
{ Arr t93 = J.It((J.T(out Val t94, J.Get(self, N.ott, ref S[1085])) ? t94 : J.A())); for (int it93 = 0; it93 < t93.n; it93++) { Val w_305 = t93.a[it93];
{ if ((J.Eq(J.Get(w_305, N.st, ref S[1086]), (Val)("soft")) && near_292(J.Get(w_305, N.pos, ref S[1087]), 10d, 9d))) { _ = J.C(consider_285, J.M(J.Get(w_305, N.pos, ref S[1088]), N.clone, ref S[1089]), 0.4d);
}
} } }
}
if (J.Eq(k_290, (Val)("terra"))) { { Arr t95 = J.It(J.Get(self, N.cols, ref S[1090])); for (int it95 = 0; it95 < t95.n; it95++) { Val c_306 = t95.a[it95];
{ if (((J.Eq(J.Get(c_306, N.state, ref S[1091]), (Val)("none")) || J.Eq(J.Get(c_306, N.state, ref S[1092]), (Val)("mound"))) && near_292(J.Get(c_306, N.bed, ref S[1093]), 9d, 4d))) { if (((Lib.Hypot((J.Xn(p_289, ref S[1100]) - J.Xn(J.Get(c_306, N.bed, ref S[1101]), ref S[1102])), (J.Zn(p_289, ref S[1103]) - J.Zn(J.Get(c_306, N.bed, ref S[1104]), ref S[1105]))) < 2d) && (Math.Abs((J.Yn(p_289, ref S[1109]) - J.Yn(J.Get(c_306, N.bed, ref S[1110]), ref S[1111]))) < 1.6d))) { Val f_307 = J.M(J.Get(G_288, N.player, ref S[1112]), N.facing, ref S[1113]);
_ = J.C(consider_285, (Val)new Three.Vector3((J.Xn(p_289, ref S[1114]) + (J.Xn(f_307, ref S[1115]) * 1.2d)), (J.Yn(J.Get(c_306, N.bed, ref S[1116]), ref S[1117]) + 0.3d), (J.Zn(p_289, ref S[1118]) + (J.Zn(f_307, ref S[1119]) * 1.2d))), 0.9d);
} else { _ = J.C(consider_285, J.M(J.M(J.Get(c_306, N.bed, ref S[1120]), N.clone, ref S[1121]), N.setY, ref S[1122], (J.Yn(J.Get(c_306, N.bed, ref S[1123]), ref S[1124]) + 0.3d)), 0.6d);
}
}
} } }
}
return default(Val);
}
public static Val Slip_35_solidHit(Val self, Val pos_308) { if (!J.T(J.M(self, N.here, ref S[1125]))) { return (Val)(false);
}
{ Arr t96 = J.It(J.Get(self, N.cols, ref S[1126])); for (int it96 = 0; it96 < t96.n; it96++) { Val c_309 = t96.a[it96];
{ if (((J.Eq(J.Get(c_309, N.state, ref S[1127]), (Val)("up")) && (J.N(J.Get(c_309, N.k, ref S[1129])) > 0.5d)) && (J.N(J.M(self, N.axisDist, ref S[1135], c_309, J.X(pos_308, ref S[1136]), J.Y(pos_308, ref S[1137]), J.Z(pos_308, ref S[1138]))) < (J.Gn(c_309, N.r, ref S[1139]) + 0.1d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Slip_35_pound(Val self) { return default(Val);
}
public static Val Slip_35_interact(Val self) { return Val.Null;
}
public static Val Slip_35_lights(Val self) { return J.M(J.Get(self, N.lamps, ref S[1140]), N.map, ref S[1141], J.F1((_45, l_310) => J.Get(l_310, N.lamp, ref S[1142])));
}
public static Val Slip_35_lightLamp(Val self, Val i_311) { Val G_312 = J.Get(self, N.G, ref S[1143]);
Val S_313 = J.Get(J.Get(G_312, N.state, ref S[1144]), N.slip, ref S[1145]);
Val l_314 = J.GetK(J.Get(self, N.lamps, ref S[1146]), i_311);
if ((!J.T(l_314) || J.T(J.GetK(J.Get(S_313, N.lamps, ref S[1147]), i_311)))) { return default(Val);
}
_ = J.SetK(J.Get(S_313, N.lamps, ref S[1149]), i_311, 1d);
_ = J.M(J.Get(l_314, N.lamp, ref S[1150]), N.light, ref S[1151], G_312, true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(l_314, N.lamp, ref S[1152]), N.top, ref S[1153]), J.O(L13, 60d, 16756848d, 8d, 1.1d, 0.5d, 3d));
double n_315 = J.Len(J.M(J.Get(S_313, N.lamps, ref S[1154]), N.filter, ref S[1155], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[1156]), N.setProgress, ref S[1157], n_315);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_input.rumble_8(0.8d, 0.6d, 300d);
if ((n_315 < 3d)) { _ = J.M(J.Get(G_312, N.ui, ref S[1158]), N.banner, ref S[1159], "a kiln is fired", string.Concat(J.S(n_315), " of 3"), "Its glow finds the heart");
_ = J.M(J.Get(G_312, N.ui, ref S[1160]), N.objective, ref S[1161], string.Concat("Light the three kilns of Slipdale &nbsp; ", J.S(n_315), " / 3"), 9d);
} else { _ = J.M(J.Get(G_312, N.ui, ref S[1162]), N.banner, ref S[1163], "all three are fired", "The Kiln Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_312, N.ui, ref S[1164]), N.objective, ref S[1165], "The Kiln Heart is ready: go to it", 12d);
}
_ = J.M(G_312, N.save, ref S[1166]);
return default(Val);
}
public static Val Slip_35_restore(Val self) { Val G_316 = default(Val);
Val S_317 = default(Val);
G_316 = J.Get(self, N.G, ref S[1167]);
S_317 = J.Get(J.Get(G_316, N.state, ref S[1168]), N.slip, ref S[1169]);
_ = J.M(J.Get(self, N.lamps, ref S[1170]), N.forEach, ref S[1171], J.F2((_48, l_318, i_319) => { if (J.T(J.GetK(J.Get(S_317, N.lamps, ref S[1172]), i_319))) { _ = J.M(J.Get(l_318, N.lamp, ref S[1173]), N.light, ref S[1174], G_316, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[1175]), N.setProgress, ref S[1176], J.Len(J.M(J.Get(S_317, N.lamps, ref S[1177]), N.filter, ref S[1178], Lib.g_Boolean)));
return default(Val);
}
public static Val Slip_35_clear(Val self, Val p_320, Val r_321) { { Arr t98 = J.It(J.Get(self, N.cols, ref S[1179])); for (int it98 = 0; it98 < t98.n; it98++) { Val c_324 = t98.a[it98];
{ if ((Lib.Hypot((J.Xn(p_320, ref S[1186]) - J.Xn(J.Get(c_324, N.bed, ref S[1187]), ref S[1188])), (J.Zn(p_320, ref S[1189]) - J.Zn(J.Get(c_324, N.bed, ref S[1190]), ref S[1191]))) < J.N(J.Add(r_321, (Val)(3d))))) { return (Val)(true);
}
Val e_325 = J.M(self, N.at, ref S[1192], c_324, (-J.Gn(c_324, N.r, ref S[1193])), J.Get(c_324, N.H, ref S[1194]), (Math.PI / 2d), v3_29);
if ((Lib.Hypot((J.Xn(p_320, ref S[1204]) - ((J.Xn(J.Get(c_324, N.bed, ref S[1205]), ref S[1206]) + J.Xn(e_325, ref S[1207])) / 2d)), (J.Zn(p_320, ref S[1208]) - ((J.Zn(J.Get(c_324, N.bed, ref S[1209]), ref S[1210]) + J.Zn(e_325, ref S[1211])) / 2d))) < J.N(J.Add((Val)((J.N(J.Get(c_324, N.H, ref S[1212])) / 2d)), r_321)))) { return (Val)(true);
}
} } }
if ((Lib.Hypot((J.Xn(p_320, ref S[1223]) - J.Xn(J.Get(self, N.mesa, ref S[1224]), ref S[1225])), (J.Zn(p_320, ref S[1226]) - J.Zn(J.Get(self, N.mesa, ref S[1227]), ref S[1228]))) < J.N(J.Add((Val)(((J.Gn(J.Get(M_world.SD_98, N.mesa, ref S[1229]), N.r, ref S[1230]) * J.N(J.Get(J.Get(self, N.isl, ref S[1231]), N.S, ref S[1232]))) + 3d)), r_321)))) { return (Val)(true);
}
Val Gd_322 = J.M(self, N.Lp, ref S[1233], J.X(J.Get(M_world.SD_98, N.guard, ref S[1234]), ref S[1235]), J.Z(J.Get(M_world.SD_98, N.guard, ref S[1236]), ref S[1237]));
if ((Lib.Hypot((J.Xn(p_320, ref S[1242]) - J.Xn(Gd_322, ref S[1243])), (J.Zn(p_320, ref S[1244]) - J.Zn(Gd_322, ref S[1245]))) < J.N(J.Add((Val)(18d), r_321)))) { return (Val)(true);
}
Val Hh_323 = J.M(self, N.Lp, ref S[1246], J.X(J.Get(M_world.SD_98, N.heart, ref S[1247]), ref S[1248]), J.Z(J.Get(M_world.SD_98, N.heart, ref S[1249]), ref S[1250]));
if ((Lib.Hypot((J.Xn(p_320, ref S[1255]) - J.Xn(Hh_323, ref S[1256])), (J.Zn(p_320, ref S[1257]) - J.Zn(Hh_323, ref S[1258]))) < J.N(J.Add((Val)(6d), r_321)))) { return (Val)(true);
}
return (Val)((Lib.Hypot((J.Xn(p_320, ref S[1267]) - J.Gn(J.Get(self, N.isl, ref S[1268]), N.cx, ref S[1269])), (J.Zn(p_320, ref S[1270]) - J.N(J.Add(J.Get(J.Get(self, N.isl, ref S[1271]), N.cz, ref S[1272]), (Val)((38d * J.N(J.Get(J.Get(self, N.isl, ref S[1273]), N.S, ref S[1274])))))))) < J.N(J.Add((Val)(12d), r_321))));
}
public static Val Slip_35_leaning(Val self) { return (Val)(J.Len(J.M(J.Get(self, N.cols, ref S[1275]), N.filter, ref S[1276], J.F1((_51, c_326) => J.Get(c_326, N.moving, ref S[1277])))));
}
public static Val Slip_35_update(Val self, Val dt_327) { Val p_331 = default(Val);
Val G_328 = J.Get(self, N.G, ref S[1278]);
_ = J.Set(self, N.t, ref S[1280], J.Add(J.Get(self, N.t, ref S[1279]), dt_327));
_ = J.M(J.Get(self, N.heart, ref S[1281]), N.update, ref S[1282], dt_327, G_328);
{ Arr t99 = J.It(J.Get(self, N.lamps, ref S[1283])); for (int it99 = 0; it99 < t99.n; it99++) { Val l_333 = t99.a[it99];
{ if (J.Is1(out Val t100, J.Get(l_333, N.lamp, ref S[1284])) && J.NN(out Val t101, J.Get(t100, N.update, ref S[1285]))) { _ = J.CS(t101, t100, dt_327, G_328); }
} } }
if (!J.T(J.M(self, N.here, ref S[1286]))) { return default(Val);
}
Val S_329 = J.Get(J.Get(G_328, N.state, ref S[1287]), N.slip, ref S[1288]);
Val pl_330 = J.Get(G_328, N.player, ref S[1289]);
p_331 = J.Get(pl_330, N.pos, ref S[1290]);
{ Arr t102 = J.It(J.Get(self, N.cols, ref S[1291])); for (int it102 = 0; it102 < t102.n; it102++) { Val c_334 = t102.a[it102];
{ if (J.Eq(J.Get(c_334, N.state, ref S[1292]), (Val)("rise"))) { _ = J.Set(c_334, N.riseT, ref S[1294], J.Add(J.Get(c_334, N.riseT, ref S[1293]), dt_327));
_ = J.Set(c_334, N.k, ref S[1296], Lib.Min(1d, (J.N(J.Get(c_334, N.riseT, ref S[1295])) / RISE_T_24)));
if ((Lib.Random() < (J.N(dt_327) * 20d))) { _ = M_fx.spawn_19(J.M(J.M(v3_29, N.copy, ref S[1297], J.Get(c_334, N.bed, ref S[1298])), N.setY, ref S[1299], (J.Yn(J.Get(c_334, N.bed, ref S[1300]), ref S[1301]) + 0.3d)), J.O(L17, ((Lib.Random() - 0.5d) * 3d), 2d, ((Lib.Random() - 0.5d) * 3d)), J.O(L18, 9075304d, 0.5d, 0.5d));
}
if ((((Lib.Hypot((J.Xn(p_331, ref S[1309]) - J.Xn(J.Get(c_334, N.bed, ref S[1310]), ref S[1311])), (J.Zn(p_331, ref S[1312]) - J.Zn(J.Get(c_334, N.bed, ref S[1313]), ref S[1314]))) < (J.Gn(c_334, N.r, ref S[1315]) + 0.2d)) && (J.Yn(p_331, ref S[1321]) < ((J.Yn(J.Get(c_334, N.bed, ref S[1322]), ref S[1323]) + (J.N(J.Get(c_334, N.H, ref S[1324])) * J.N(J.Get(c_334, N.k, ref S[1325])))) + 0.02d))) && (J.Yn(p_331, ref S[1329]) > (J.Yn(J.Get(c_334, N.bed, ref S[1330]), ref S[1331]) - 1d)))) { _ = J.Set(p_331, N.y, ref S[1336], ((J.Yn(J.Get(c_334, N.bed, ref S[1332]), ref S[1333]) + (J.N(J.Get(c_334, N.H, ref S[1334])) * J.N(J.Get(c_334, N.k, ref S[1335])))) + 0.02d));
_ = J.Set(J.Get(pl_330, N.vel, ref S[1340]), N.y, ref S[1341], Lib.Max(J.Yn(J.Get(pl_330, N.vel, ref S[1338]), ref S[1339]), 0d));
}
if ((J.N(J.Get(c_334, N.k, ref S[1343])) >= 1d)) { _ = J.Set(c_334, N.state, ref S[1344], "up");
}
_ = J.M(self, N.place, ref S[1345], c_334);
continue;
}
if (!J.Eq(J.Get(c_334, N.state, ref S[1346]), (Val)("up"))) { continue;
}
Val was_335 = J.Get(c_334, N.lean, ref S[1347]);
_ = J.Set(c_334, N.moving, ref S[1348], false);
if ((Math.Abs((J.N(J.Get(c_334, N.target, ref S[1351])) - J.N(J.Get(c_334, N.lean, ref S[1352])))) > 0.001d)) { double stepA_336 = (Lib.Sign((J.N(J.Get(c_334, N.target, ref S[1353])) - J.N(J.Get(c_334, N.lean, ref S[1354])))) * Lib.Min(Math.Abs((J.N(J.Get(c_334, N.target, ref S[1355])) - J.N(J.Get(c_334, N.lean, ref S[1356])))), (LEAN_V_21 * J.N(dt_327))));
Val nl_337 = J.Add(J.Get(c_334, N.lean, ref S[1357]), (Val)(stepA_336));
if (((stepA_336 > 0d) && J.T(J.M(self, N.contact, ref S[1358], c_334, nl_337)))) { _ = J.Set(c_334, N.target, ref S[1360], J.Get(c_334, N.lean, ref S[1359]));
_ = J.Set(c_334, N.rest, ref S[1361], true);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
if (J.NN(out Val t104, J.Get(G_328, N.shake, ref S[1362]))) { _ = J.CS(t104, G_328, 0.15d); }
_ = M_fx.burst_22(J.M(self, N.at, ref S[1363], c_334, 0d, J.Get(c_334, N.H, ref S[1364]), J.Get(c_334, N.lean, ref S[1365]), (Val)new Three.Vector3()), J.O(L14, 18d, 9076848d, 3d, 0.6d, 0.5d));
} else { _ = J.Set(c_334, N.lean, ref S[1366], nl_337);
_ = J.Set(c_334, N.moving, ref S[1367], true);
}
}
if (!J.Eq(J.Get(c_334, N.lean, ref S[1368]), was_335)) { _ = J.M(self, N.place, ref S[1369], c_334);
}
if ((J.T(J.Get(c_334, N.soft, ref S[1370])) && J.T(J.M(self, N.riding, ref S[1371], c_334)))) { _ = J.Set(c_334, N.press, ref S[1373], J.Add(J.Get(c_334, N.press, ref S[1372]), dt_327));
_ = J.Set(J.Get(J.Get(c_334, N.body, ref S[1377]), N.position, ref S[1378]), N.y, ref S[1379], (Lib.Sin((J.N(J.Get(self, N.t, ref S[1376])) * 40d)) * 0.04d));
if ((Lib.Random() < (J.N(dt_327) * 14d))) { _ = M_fx.spawn_19(J.M(J.M(v3_29, N.copy, ref S[1380], p_331), N.setY, ref S[1381], (J.Yn(p_331, ref S[1382]) + 0.1d)), J.O(L17, ((Lib.Random() - 0.5d) * 2d), 1d, ((Lib.Random() - 0.5d) * 2d)), J.O(L18, 9076848d, 0.4d, 0.4d));
}
_ = J.M(G_328, N.hintOnce, ref S[1383], "slip-give", "It is giving under you!", 3d);
if ((J.N(J.Get(c_334, N.press, ref S[1385])) > SLUMP_T_23)) { _ = J.M(self, N.slump, ref S[1386], c_334);
}
} else { _ = J.Set(c_334, N.press, ref S[1388], Lib.Max(0d, (J.N(J.Get(c_334, N.press, ref S[1387])) - (J.N(dt_327) * 2d))));
_ = J.Set(J.Get(J.Get(c_334, N.body, ref S[1391]), N.position, ref S[1392]), N.y, ref S[1393], 0d);
}
} } }
{ Arr t107 = J.It((J.T(out Val t108, J.Get(self, N.ott, ref S[1394])) ? t108 : J.A())); for (int it107 = 0; it107 < t107.n; it107++) { Val w_338 = t107.a[it107];
{ if ((J.N(J.Get(w_338, N.spin, ref S[1396])) > 0d)) { _ = J.Set(w_338, N.spin, ref S[1398], (J.N(J.Get(w_338, N.spin, ref S[1397])) - J.N(dt_327)));
_ = J.Set(J.Tmp(out Val t109, J.Get(J.Get(w_338, N.wheel, ref S[1399]), N.rotation, ref S[1400])), N.y, ref S[1402], (J.Yn(t109, ref S[1401]) + (J.N(dt_327) * 18d)));
_ = J.Set(J.Tmp(out Val t110, J.Get(J.Get(w_338, N.jug, ref S[1403]), N.rotation, ref S[1404])), N.y, ref S[1406], (J.Yn(t110, ref S[1405]) + (J.N(dt_327) * 18d)));
}
} } }
if (((J.T(J.Get(self, N.ott, ref S[1407])) && !J.T(J.Get(S_329, N.ott, ref S[1408]))) && J.T(J.M(J.Get(self, N.ott, ref S[1409]), N.every, ref S[1410], J.F1((_53, w_339) => (Val)(J.Eq(J.Get(w_339, N.st, ref S[1411]), (Val)("fired")))))))) { _ = J.Set(S_329, N.ott, ref S[1412], 1d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(G_328, N.save, ref S[1413]);
}
Val near_332(Val q_340, double r_341, double dy_342) => (J.T(out Val t111, (J.T(out Val t112, q_340) ? (Val)((Lib.Hypot((J.Xn(p_331, ref S[1418]) - J.Xn(q_340, ref S[1419])), (J.Zn(p_331, ref S[1420]) - J.Zn(q_340, ref S[1421]))) < r_341)) : t112)) ? (Val)((Math.Abs((J.Yn(p_331, ref S[1424]) - J.Yn(q_340, ref S[1425]))) < dy_342)) : t111);
if (J.T(J.M(J.Get(self, N.cols, ref S[1426]), N.some, ref S[1427], J.F1((_55, c_343) => (J.T(out Val t113, (Val)(J.Eq(J.Get(c_343, N.state, ref S[1428]), (Val)("up")))) ? near_332(J.Get(c_343, N.bed, ref S[1429]), 9d, 8d) : t113))))) { _ = J.M(G_328, N.hintOnce, ref S[1430], "slip-col", "A column of soft clay. A gust leans it away from you, a step at a time, until it rests on something. Leaned far enough, you could walk up it.", 12d);
}
if ((!J.T(J.At(J.Get(S_329, N.lamps, ref S[1431]), 0d)) && J.T(near_332(J.Get(J.Get(self, N.colE, ref S[1432]), N.bed, ref S[1433]), 10d, 8d)))) { _ = J.M(G_328, N.hintOnce, ref S[1434], "slip-mesa", "The kiln is up on the mesa, and nothing climbs its cliff. This column could lean onto the rim.", 10d);
}
if ((!J.T(J.At(J.Get(S_329, N.lamps, ref S[1435]), 1d)) && J.T(near_332(J.Get(J.Get(self, N.colN, ref S[1436]), N.bed, ref S[1437]), 10d, 8d)))) { _ = J.M(G_328, N.hintOnce, ref S[1438], "slip-north", "An empty clay bed at the edge. Terra raises a column on a bed.", 9d);
}
if ((!J.T(J.At(J.Get(S_329, N.lamps, ref S[1439]), 2d)) && J.T(near_332(J.Get(J.Get(self, N.colW, ref S[1440]), N.bed, ref S[1441]), 10d, 8d)))) { _ = J.M(G_328, N.hintOnce, ref S[1442], "slip-west", "Baked hard, and leaning the wrong way. Soften it, stand it up, and lean it toward the stack.", 10d);
}
if (J.T(near_332(J.Get(J.Get(self, N.colX, ref S[1443]), N.bed, ref S[1444]), 9d, 8d))) { _ = J.M(G_328, N.hintOnce, ref S[1445], "slip-blossom", "A blossom hangs in the air beside this column. Lean it just far enough.", 9d);
}
return default(Val);
}
public static Val snap_34(double x_39, double z_40) { double k_41 = (((Lib.Round((Lib.Atan2(z_40, x_39) / (Math.PI / 4d))) % 8d) + 8d) % 8d);
return J.M(J.At(WAYS_33, k_41), N.clone, ref S[1446]);
}
public static Val mulberry_36(double seed_344) { return Lib.Quick_dice(seed_344);
}
}
}

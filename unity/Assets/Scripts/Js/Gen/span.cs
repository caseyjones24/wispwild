// Written by unity/tools/translate from src/span.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_span {
static readonly Site[] S = new Site[1737];
static readonly Lit L0 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L1 = new Lit(N.x, N.z, N.r, N.top, N.cam);
static readonly Lit L2 = new Lit(N.raise);
static readonly Lit L3 = new Lit(N.sag);
static readonly Lit L4 = new Lit(N.sag, N.hemp, N.step, N.min, N.max);
static readonly Lit L5 = new Lit(N.sag, N.hemp, N.step, N.min, N.max, N.throwB);
static readonly Lit L6 = new Lit(N.to, N.need);
static readonly Lit L7 = new Lit(N.raise, N.max);
static readonly Lit L8 = new Lit(N.post);
static readonly Lit L9 = new Lit(N.sag, N.crag);
static readonly Lit L10 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L11 = new Lit(N.i, N.pos, N.lamp);
static readonly Lit L12 = new Lit(N.sag, N.endUp);
static readonly Lit L13 = new Lit(N.sag, N.hemp, N.step, N.min, N.max, N.endUp);
static readonly Lit L14 = new Lit(N.mast, N.raise, N.max, N.step, N.endUp);
static readonly Lit L15 = new Lit(N.mast, N.endUp);
static readonly Lit L16 = new Lit(N.l, N.u, N.v, N.mesh, N.i, N.done);
static readonly Lit L17 = new Lit(N.key, N.@base, N.k, N.max, N.step, N.raise, N.mast, N.post, N.endUp, N.h0, N.g, N.lines);
static readonly Lit L18 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.span);
static readonly Lit L19 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L20 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.H);
static readonly Lit L21 = new Lit(N.color, N.flatShading);
static readonly Lit L22 = new Lit(N.color);
static readonly Lit L23 = new Lit(N.key, N.a, N.b, N.sag, N.s, N.hemp, N.step, N.min, N.max, N.throwB, N.parcel, N.crag, N.A, N.B, N.cool, N.dirty);
static readonly Lit L24 = new Lit(N.u, N.d);
static readonly Lit L25 = new Lit(N.l, N.u, N.v);
static readonly Lit L26 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L27 = new Lit(N.l, N.t);
static readonly Lit L28 = new Lit(N.grounded, N.standingOn, N.launched, N.jumpsUsed, N.doubled, N.airDodges, N.airDodged, N.gustJumped, N.airT, N.coyote, N.jumpBuf, N.longJ);
static readonly Lit L29 = new Lit(N.grounded, N.launched, N.airT, N.jumpsUsed, N.airDodges, N.gustJumped, N.longJ);
static readonly Lit L30 = new Lit(N.l, N.t, N.thrown);
static readonly Lit L31 = new Lit(N.grounded, N.standingOn, N.launched, N.gliding, N.jumpsUsed, N.airDodges, N.gustJumped, N.airT, N.longJ);
static readonly Lit L32 = new Lit(N.gy);
static readonly Lit L33 = new Lit(N.x, N.y, N.z);
static readonly Lit L34 = new Lit(N.color, N.life, N.size);
static readonly Lit L35 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L36 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
public static double GL_19;
public static double AIR_20;
public static double LIN_21;
public static double CLIMB_22;
public static double PARCEL_V_23;
public static double HANDS_24;
public static double GRAB_R_25;
public static double REGRAB_T_26;
public static double RAISE_27;
public static double RAISE_V_28;
public static double SINK_V_29;
public static double GUST_V_30;
public static double REL_UP_31;
public static double FEAT_V_32;
public static double TOW_R_33;
public static double END_UP_34;
public static double SAG_V_35;
public static double SEGS_36;
public static Val v3_37;
public static Val v4_38;
public static Val v5_39;
public static Val UP_40;
public static readonly Cls Span_41 = new Cls("Span");
static Arr kept258;
static Arr kept259;
static Arr kept260;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; GL_19 = default(double); AIR_20 = default(double); LIN_21 = default(double); CLIMB_22 = default(double); PARCEL_V_23 = default(double); HANDS_24 = default(double); GRAB_R_25 = default(double); REGRAB_T_26 = default(double); RAISE_27 = default(double); RAISE_V_28 = default(double); SINK_V_29 = default(double); GUST_V_30 = default(double); REL_UP_31 = default(double); FEAT_V_32 = default(double); TOW_R_33 = default(double); END_UP_34 = default(double); SAG_V_35 = default(double); SEGS_36 = default(double); v3_37 = default(Val); v4_38 = default(Val); v5_39 = default(Val); UP_40 = default(Val); }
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
GL_19 = 40d;
AIR_20 = 0.005d;
LIN_21 = 0.05d;
CLIMB_22 = 0.5d;
PARCEL_V_23 = 6d;
HANDS_24 = 1.85d;
GRAB_R_25 = 1.5d;
REGRAB_T_26 = 0.6d;
RAISE_27 = 6d;
RAISE_V_28 = 5d;
SINK_V_29 = 12d;
GUST_V_30 = 11.5d;
REL_UP_31 = 4.5d;
FEAT_V_32 = 37d;
TOW_R_33 = 1.8d;
END_UP_34 = 3.4d;
SAG_V_35 = 4d;
SEGS_36 = 28d;
v3_37 = (Val)new Three.Vector3();
v4_38 = (Val)new Three.Vector3();
v5_39 = (Val)new Three.Vector3();
UP_40 = (Val)new Three.Vector3(0d, 1d, 0d);
Span_41.Setup(default(Val));
Span_41.ctor = (Fn)J.F1(Span_41_ctor).o;
Span_41.Method(N.tower, J.F3(Span_41_tower));
Span_41.Method(N.placeTower, J.F1(Span_41_placeTower));
Span_41.Method(N.end, J.F2(Span_41_end));
Span_41.Method(N.house, J.F6(Span_41_house));
Span_41.Method(N.line, J.F4(Span_41_line));
Span_41.Method(N.at, J.F3(Span_41_at));
Span_41.Method(N.dir, J.F3(Span_41_dir));
Span_41.Method(N.shape, J.F2(Span_41_shape));
Span_41.Method(N.nearest, J.F2(Span_41_nearest));
Span_41.Method(N.dip, J.F1(Span_41_dip));
Span_41.Method(N.air, J.F1(Span_41_air));
Span_41.Method(N.run, J.F2(Span_41_run));
Span_41.Method(N.grab, J.F2(Span_41_grab));
Span_41.Method(N.letGo, J.F1(Span_41_letGo));
Span_41.Method(N.setDown, J.F1(Span_41_setDown));
Span_41.Method(N.throwOn, J.F2(Span_41_throwOn));
Span_41.Method(N.swing, J.F3(Span_41_swing));
Span_41.Method(N.here, J.F0(Span_41_here));
Span_41.Method(N.tighten, J.F1(Span_41_tighten));
Span_41.Method(N.slacken, J.F1(Span_41_slacken));
Span_41.Method(N.raise, J.F1(Span_41_raise));
Span_41.Method(N.sink, J.F1(Span_41_sink));
Span_41.Method(N.hemps, J.F2(Span_41_hemps));
Span_41.Method(N.fireAt, J.F2(Span_41_fireAt));
Span_41.Method(N.waterAt, J.F2(Span_41_waterAt));
Span_41.Method(N.terraAt, J.F1(Span_41_terraAt));
Span_41.Method(N.gust, J.F2(Span_41_gust));
Span_41.Method(N.targets, J.F3(Span_41_targets));
Span_41.Method(N.solidHit, J.F1(Span_41_solidHit));
Span_41.Method(N.pound, J.F0(Span_41_pound));
Span_41.Method(N.interact, J.F0(Span_41_interact));
Span_41.Method(N.lights, J.F0(Span_41_lights));
Span_41.Method(N.lightLamp, J.F1(Span_41_lightLamp));
Span_41.Method(N.restore, J.F0(Span_41_restore));
Span_41.Method(N.reset, J.F0(Span_41_reset));
Span_41.Method(N.clear, J.F2(Span_41_clear));
Span_41.Method(N.placeCargo, J.F1(Span_41_placeCargo));
Span_41.Method(N.update, J.F1(Span_41_update));
return default(Val);
}
public static Val Span_41_ctor(Val self, Val G_43) { Val s_44 = default(Val);
Val S_46 = default(Val);
Val Sc_48 = default(Val);
Val lv_52 = default(Val);
Val W_54 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_43);
s_44 = J.Get(G_43, N.scene, ref S[1]);
Val st_45 = J.Get(G_43, N.state, ref S[2]);
_ = J.Set(st_45, N.span, ref S[4], (J.T(out Val t1, J.Get(st_45, N.span, ref S[3])) ? t1 : (Val)J.O0()));
S_46 = J.Get(st_45, N.span, ref S[5]);
_ = J.Set(S_46, N.lamps, ref S[7], (J.T(out Val t2, J.Get(S_46, N.lamps, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(S_46, N.posy, ref S[9], (J.T(out Val t3, J.Get(S_46, N.posy, ref S[8])) ? t3 : J.A(0d, 0d, 0d)));
_ = J.Set(self, N.t, ref S[10], 0d);
_ = J.Set(self, N.lamps, ref S[11], J.A());
_ = J.Set(self, N.towers, ref S[12], J.A());
_ = J.Set(self, N.lines, ref S[13], J.A());
_ = J.Set(self, N.cargo, ref S[14], J.A());
_ = J.Set(self, N.cur, ref S[15], Val.Null);
_ = J.Set(self, N.kingTowers, ref S[16], J.A());
_ = J.Set(self, N.kingLines, ref S[17], J.A());
_ = J.Set(self, N.feat, ref S[18], false);
_ = J.Set(self, N.rides, ref S[19], 0d);
Val isl_47 = J.Set(self, N.isl, ref S[22], J.M(M_world.ISLANDS_128, N.find, ref S[20], J.F1((_2, i_61) => (Val)(J.Eq(J.Get(i_61, N.id, ref S[21]), (Val)("span"))))));
Sc_48 = J.Get(isl_47, N.S, ref S[23]);
Val NI_49 = J.M(M_world.ISLANDS_128, N.find, ref S[24], J.F1((_3, i_62) => (Val)(J.Eq(J.Get(i_62, N.id, ref S[25]), (Val)("spanN")))));
Val PI_50 = J.M(M_world.ISLANDS_128, N.find, ref S[26], J.F1((_4, i_63) => (Val)(J.Eq(J.Get(i_63, N.id, ref S[27]), (Val)("spanP")))));
Val WI_51 = J.M(M_world.ISLANDS_128, N.find, ref S[28], J.F1((_5, i_64) => (Val)(J.Eq(J.Get(i_64, N.id, ref S[29]), (Val)("spanW")))));
lv_52 = J.Set(self, N.lv, ref S[34], J.F1((_6, o_65) => { _ = J.Set(J.Get(o_65, N.userData, ref S[31]), N.level, ref S[32], "span");
_ = J.M(s_44, N.add, ref S[33], o_65);
return o_65;
}));
Val L_53(double c_66, Val p7_1) { Val o_67 = J.Def(p7_1) ? p7_1 : (Val)J.O0();
return M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, c_66).Put(N.flatShading, true).Spread(o_67))); }
_ = J.Set(self, N.stoneM, ref S[35], L_53(9077880d, default(Val)));
_ = J.Set(self, N.darkM, ref S[36], L_53(4867648d, default(Val)));
_ = J.Set(self, N.woodM, ref S[37], L_53(8019520d, default(Val)));
_ = J.Set(self, N.ironM, ref S[38], L_53(4869718d, default(Val)));
_ = J.Set(self, N.hempM, ref S[39], L_53(11573866d, default(Val)));
_ = J.Set(self, N.steelM, ref S[40], L_53(5922406d, default(Val)));
_ = J.Set(self, N.heathM, ref S[41], L_53(9067130d, default(Val)));
_ = J.Set(self, N.turfM, ref S[42], L_53(6979664d, default(Val)));
_ = J.Set(self, N.roofM, ref S[43], L_53(5917252d, default(Val)));
_ = J.Set(self, N.runeM, ref S[44], (Val)new Three.MeshBasicMaterial(J.O(L0, 11985770d, true, 0.55d, false)));
W_54 = J.Set(self, N.W, ref S[51], J.F3((_8, dx_68, dz_69, p8_2) => { Val yRef_70 = J.Def(p8_2) ? p8_2 : (Val)((J.Yn(M_world.SPAN_56, ref S[45]) + 30d));
Val p_71 = (Val)new Three.Vector3(J.Add(J.X(M_world.SPAN_56, ref S[46]), dx_68), 0d, J.Add(J.Z(M_world.SPAN_56, ref S[47]), dz_69));
_ = J.Set(p_71, N.y, ref S[50], M_world.groundAt_144(J.Xn(p_71, ref S[48]), J.Zn(p_71, ref S[49]), J.N(yRef_70)));
return p_71;
}));
Val Lp_55 = J.Set(self, N.Lp, ref S[52], J.F2((_9, lx_72, lz_73) => J.C(W_54, (J.N(lx_72) * J.N(Sc_48)), (J.N(lz_73) * J.N(Sc_48)))));
Val edge_56(Val from_74, double dx_75, double dz_76) { Val last_77 = J.M(from_74, N.clone, ref S[53]);
{ double k_78 = 1d;
for (; (k_78 < 400d); k_78++) { { double x_79 = (J.Xn(from_74, ref S[54]) + ((dx_75 * k_78) * 0.5d));
double z_80 = (J.Zn(from_74, ref S[55]) + ((dz_76 * k_78) * 0.5d));
double y_81 = M_world.groundAt_144(x_79, z_80, (J.Yn(last_77, ref S[56]) + 3d));
if (((y_81 == (-double.PositiveInfinity)) || (y_81 < (J.Yn(last_77, ref S[58]) - 6d)))) { break;
}
_ = (last_77 = (Val)new Three.Vector3(x_79, y_81, z_80));
} } }
return last_77;
}
Val on_57(Val I_82, double dx_83, double dz_84) { Val p_85 = (Val)new Three.Vector3((J.Gn(I_82, N.cx, ref S[59]) + dx_83), 0d, J.Add(J.Get(I_82, N.cz, ref S[60]), (Val)(dz_84)));
_ = J.Set(p_85, N.y, ref S[64], M_world.groundAt_144(J.Xn(p_85, ref S[61]), J.Zn(p_85, ref S[62]), (J.Gn(I_82, N.cy, ref S[63]) + 8d)));
return p_85;
}
Val y0_58 = J.Set(self, N.y0, ref S[67], J.Add(J.Y(M_world.SPAN_56, ref S[65]), J.Get(M_world.SP_110, N.@base, ref S[66])));
_ = J.Set(self, N.wheelGeo, ref S[68], (Val)new Three.TorusGeometry(0.34d, 0.09d, 6d, 12d));
{ Val M_86 = J.Get(M_world.SP_110, N.mesa, ref S[69]);
Val c_87 = J.Set(self, N.mesa, ref S[72], J.C(Lp_55, J.X(M_86, ref S[70]), J.Z(M_86, ref S[71])));
double R_88 = (J.Gn(M_86, N.r, ref S[73]) * J.N(Sc_48));
Val top_89 = J.Add(y0_58, J.Get(M_86, N.h, ref S[74]));
_ = J.Set(self, N.mesaTop, ref S[75], top_89);
_ = J.Set(c_87, N.y, ref S[76], top_89);
double n_90 = Math.Ceiling((((R_88 + 0.75d) * 6.283d) / 1.2d));
{ double k_91 = 0d;
for (; (k_91 < n_90); k_91++) { { double a_92 = ((k_91 / n_90) * 6.283d);
_ = J.M(M_world.colliders_154, N.push, ref S[77], J.O(L1, (J.Xn(c_87, ref S[78]) + (Lib.Cos(a_92) * (R_88 + 0.75d))), (J.Zn(c_87, ref S[79]) + (Lib.Sin(a_92) * (R_88 + 0.75d))), 0.8d, (J.N(top_89) - 0.5d), false));
} } }
_ = J.Set(self, N.tE0, ref S[81], J.M(self, N.tower, ref S[80], "E0", J.C(Lp_55, 4d, 6d), J.O(L2, true)));
_ = J.Set(self, N.tE1, ref S[84], J.M(self, N.tower, ref S[82], "E1", J.M(J.C(Lp_55, 22.5d, (-1.5d)), N.setY, ref S[83], top_89)));
_ = J.Set(self, N.lineE, ref S[88], J.M(self, N.line, ref S[85], "E", J.Get(self, N.tE0, ref S[86]), J.Get(self, N.tE1, ref S[87]), J.O(L3, 0.5d)));
}
{ Val e_93 = default(Val);
e_93 = J.Set(self, N.eN, ref S[89], edge_56(J.C(W_54, 0d, 0d), 0d, (-1d)));
Val back_94(double dx_95, double k_96) => J.C(W_54, ((J.Xn(e_93, ref S[90]) - J.Xn(M_world.SPAN_56, ref S[91])) + dx_95), ((J.Zn(e_93, ref S[92]) - J.Zn(M_world.SPAN_56, ref S[93])) + k_96));
_ = J.Set(self, N.tN, ref S[95], J.M(self, N.tower, ref S[94], "N", back_94(0d, 5d)));
_ = J.Set(self, N.tRN, ref S[97], J.M(self, N.tower, ref S[96], "RN", back_94(9d, 5d)));
_ = J.Set(self, N.tRP, ref S[99], J.M(self, N.tower, ref S[98], "RP", back_94((-9d), 5d)));
_ = J.Set(self, N.tP, ref S[101], J.M(self, N.tower, ref S[100], "P", on_57(PI_50, 1.8d, 1d)));
_ = J.Set(self, N.tPR, ref S[103], J.M(self, N.tower, ref S[102], "PR", on_57(PI_50, (-2.2d), (-0.6d)), J.O(L2, true)));
_ = J.Set(self, N.tS, ref S[105], J.M(self, N.tower, ref S[104], "S", on_57(NI_49, 4d, (-1d)), J.O(L2, true)));
_ = J.Set(self, N.lineN, ref S[109], J.M(self, N.line, ref S[106], "N", J.Get(self, N.tN, ref S[107]), J.Get(self, N.tP, ref S[108]), J.O(L4, 1d, true, 3d, 1d, 7d)));
_ = J.Set(self, N.lineS, ref S[113], J.M(self, N.line, ref S[110], "S", J.Get(self, N.tS, ref S[111]), J.Get(self, N.tRN, ref S[112]), J.O(L3, 0.5d)));
_ = J.Set(self, N.lineP, ref S[117], J.M(self, N.line, ref S[114], "PR", J.Get(self, N.tPR, ref S[115]), J.Get(self, N.tRP, ref S[116]), J.O(L3, 0.5d)));
{ Val at_97 = J.M(on_57(PI_50, 0.2d, (-3d)), N.setY, ref S[118], (J.Gn(PI_50, N.cy, ref S[119]) + 1.1d));
Val Q_98 = J.Get(G_43, N.quests, ref S[120]);
_ = J.SetK(J.Get(Q_98, N.blossoms, ref S[122]), "span-pylon", J.New((Val)M_quests.Blossom_17, "span-pylon", "span", at_97, s_44));
_ = J.M(J.GetK(J.Get(Q_98, N.blossoms, ref S[123]), "span-pylon"), N.show, ref S[124], true);
_ = J.Set(Q_98, N.all, ref S[126], Lib.Object_values(J.Get(Q_98, N.blossoms, ref S[125])));
_ = J.Set(self, N.blossomAt, ref S[127], at_97);
}
}
{ Val H_99 = J.Get(M_world.SP_110, N.hill, ref S[128]);
Val top_100 = J.C(Lp_55, J.X(H_99, ref S[129]), J.Z(H_99, ref S[130]));
Val e_101 = J.Set(self, N.eW, ref S[131], edge_56(top_100, (-1d), 0d));
_ = J.Set(self, N.tW, ref S[133], J.M(self, N.tower, ref S[132], "W", top_100, J.O(L2, true)));
_ = J.Set(self, N.tW1, ref S[139], J.M(self, N.tower, ref S[134], "W1", J.C(W_54, ((J.Xn(e_101, ref S[135]) - J.Xn(M_world.SPAN_56, ref S[136])) + 3d), (J.Zn(e_101, ref S[137]) - J.Zn(M_world.SPAN_56, ref S[138])))));
Val to_102 = J.M(on_57(WI_51, 1.5d, 0d), N.setY, ref S[140], (J.Gn(WI_51, N.cy, ref S[141]) + 0.25d));
_ = J.Set(self, N.throwTo, ref S[142], to_102);
_ = J.Set(self, N.lineW, ref S[146], J.M(self, N.line, ref S[143], "W", J.Get(self, N.tW, ref S[144]), J.Get(self, N.tW1, ref S[145]), J.O(L5, 4d, true, 2d, 0d, 8d, J.O(L6, to_102, 27d))));
_ = J.Set(self, N.tWR, ref S[148], J.M(self, N.tower, ref S[147], "WR", on_57(WI_51, 3.5d, 4d), J.O(L2, true)));
_ = J.Set(self, N.tWE, ref S[154], J.M(self, N.tower, ref S[149], "WE", J.C(W_54, ((J.Xn(e_101, ref S[150]) - J.Xn(M_world.SPAN_56, ref S[151])) + 3d), ((J.Zn(e_101, ref S[152]) - J.Zn(M_world.SPAN_56, ref S[153])) + 7d))));
_ = J.Set(self, N.lineWR, ref S[158], J.M(self, N.line, ref S[155], "WR", J.Get(self, N.tWR, ref S[156]), J.Get(self, N.tWE, ref S[157]), J.O(L3, 0.5d)));
}
{ Val Cg_103 = J.Get(M_world.SP_110, N.crag, ref S[159]);
Val c_104 = J.Set(self, N.crag, ref S[162], J.C(Lp_55, J.X(Cg_103, ref S[160]), J.Z(Cg_103, ref S[161])));
double R_105 = (J.Gn(Cg_103, N.r, ref S[163]) * J.N(Sc_48));
Val top_106 = J.Add(y0_58, J.Get(Cg_103, N.h, ref S[164]));
_ = J.Set(c_104, N.y, ref S[165], top_106);
_ = J.Set(self, N.cragTop, ref S[166], top_106);
double n_107 = Math.Ceiling((((R_105 + 0.75d) * 6.283d) / 1.2d));
{ double k_108 = 0d;
for (; (k_108 < n_107); k_108++) { { double a_109 = ((k_108 / n_107) * 6.283d);
_ = J.M(M_world.colliders_154, N.push, ref S[167], J.O(L1, (J.Xn(c_104, ref S[168]) + (Lib.Cos(a_109) * (R_105 + 0.75d))), (J.Zn(c_104, ref S[169]) + (Lib.Sin(a_109) * (R_105 + 0.75d))), 0.8d, (J.N(top_106) - 0.5d), false));
} } }
{ double k_110 = 0d;
for (; (k_110 < 4d); k_110++) { { double a_111 = ((Math.PI / 4d) + ((k_110 * Math.PI) / 2d));
double ux_112 = Lib.Cos(a_111);
double uz_113 = Lib.Sin(a_111);
Val t_114 = J.M(self, N.tower, ref S[170], ("K" + J.S(k_110)), J.C(W_54, ((J.Xn(c_104, ref S[171]) - J.Xn(M_world.SPAN_56, ref S[172])) + (ux_112 * 24d)), ((J.Zn(c_104, ref S[173]) - J.Zn(M_world.SPAN_56, ref S[174])) + (uz_113 * 24d))), J.O(L7, true, 3d));
Val post_115 = J.M(self, N.tower, ref S[175], ("KC" + J.S(k_110)), (Val)new Three.Vector3((J.Xn(c_104, ref S[176]) + (ux_112 * 3d)), top_106, (J.Zn(c_104, ref S[177]) + (uz_113 * 3d))), J.O(L8, true));
_ = J.M(J.Get(self, N.kingTowers, ref S[178]), N.push, ref S[179], t_114);
_ = J.M(J.Get(self, N.kingLines, ref S[180]), N.push, ref S[181], J.M(self, N.line, ref S[182], ("K" + J.S(k_110)), t_114, post_115, J.O(L9, 0.5d, true)));
} } }
}
Val beacon_59(double i_116, Val p_117) { Val g_118 = J.C(lv_52, (Val)new Three.Group());
_ = J.M(J.Get(g_118, N.position, ref S[183]), N.copy, ref S[184], p_117);
{ double k_120 = 0d;
for (; (k_120 < 3d); k_120++) { { Val m_121 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((1.1d - (k_120 * 0.25d)), (1.25d - (k_120 * 0.25d)), 1.1d, 7d), J.Get(self, N.stoneM, ref S[185]));
_ = J.Set(J.Get(m_121, N.position, ref S[187]), N.y, ref S[188], (0.55d + (k_120 * 1.05d)));
_ = J.Set(J.Get(m_121, N.rotation, ref S[190]), N.y, ref S[191], (k_120 * 0.7d));
_ = J.Set(m_121, N.castShadow, ref S[192], true);
_ = J.M(g_118, N.add, ref S[193], m_121);
} } }
_ = J.M(M_world.colliders_154, N.push, ref S[194], J.O(L10, J.X(p_117, ref S[195]), J.Z(p_117, ref S[196]), 1d, (J.Yn(p_117, ref S[197]) + 3.2d)));
Val b_119 = J.New((Val)M_entities.Brazier_49, ("span" + J.S(i_116)), J.M(J.M(p_117, N.clone, ref S[198]), N.setY, ref S[199], (J.Yn(p_117, ref S[200]) + 3.2d)), s_44);
_ = J.Set(J.Get(J.Get(b_119, N.obj, ref S[203]), N.userData, ref S[204]), N.level, ref S[205], "span");
_ = J.SetK(J.Get(self, N.lamps, ref S[210]), i_116, J.O(L11, i_116, J.M(J.M(p_117, N.clone, ref S[207]), N.setY, ref S[208], (J.Yn(p_117, ref S[209]) + 3.2d)), b_119));
return default(Val);
}
_ = beacon_59(0d, J.M(J.C(Lp_55, 31d, (-5d)), N.setY, ref S[211], J.Get(self, N.mesaTop, ref S[212])));
_ = beacon_59(1d, on_57(NI_49, (-5d), 2.5d));
_ = beacon_59(2d, on_57(WI_51, (-3d), (-2.5d)));
{ Val pc_122 = default(Val);
Val kinds_124 = default(Val);
pc_122 = J.Set(self, N.postAt, ref S[217], J.C(Lp_55, J.X(J.Get(M_world.SP_110, N.post, ref S[213]), ref S[214]), J.Z(J.Get(M_world.SP_110, N.post, ref S[215]), ref S[216])));
_ = J.M(self, N.house, ref S[218], pc_122, 3.6d, 2.8d, 11047034d, true);
Val cots_123 = J.A(J.A((-22d), (-4d)), J.A((-4d), 20d), J.A(16d, 14d));
kinds_124 = J.A(J.O(L12, 0.3d, 10d), J.O(L13, 4d, true, 2d, 0d, 8d, 6.5d), J.O(L13, 2.5d, true, 2.5d, 0d, 8d, 10d));
_ = J.Set(self, N.posy, ref S[245], J.M(cots_123, N.map, ref S[219], J.F2((_14, p14_0, i_127) => { Val dx_125 = J.At(p14_0, 0d);
Val dz_126 = J.At(p14_0, 1d);
Val cp_128 = J.C(W_54, J.Add((Val)((J.Xn(pc_122, ref S[220]) - J.Xn(M_world.SPAN_56, ref S[221]))), dx_125), J.Add((Val)((J.Zn(pc_122, ref S[222]) - J.Zn(M_world.SPAN_56, ref S[223]))), dz_126));
Val u_129 = J.M((Val)new Three.Vector3((J.Xn(cp_128, ref S[224]) - J.Xn(pc_122, ref S[225])), 0d, (J.Zn(cp_128, ref S[226]) - J.Zn(pc_122, ref S[227]))), N.normalize, ref S[228]);
_ = J.M(self, N.house, ref S[229], J.M(J.M(cp_128, N.clone, ref S[230]), N.addScaledVector, ref S[231], u_129, 3.2d), 2.6d, 2.2d, J.GetK(J.A(13152400d, 12101768d, 12624000d), i_127), false, Lib.Atan2((-J.Xn(u_129, ref S[232])), (-J.Zn(u_129, ref S[233]))));
Val m0_130 = J.M(self, N.tower, ref S[234], ("PM" + J.S(i_127)), J.M(J.M(pc_122, N.clone, ref S[235]), N.addScaledVector, ref S[236], u_129, 3.4d), J.O(L14, true, true, 1d, 4d, 8d));
Val m1_131 = J.M(self, N.tower, ref S[237], ("PC" + J.S(i_127)), cp_128, J.O(L15, true, J.Get(J.GetK(kinds_124, i_127), N.endUp, ref S[238])));
Val l_132 = J.M(self, N.line, ref S[239], ("PL" + J.S(i_127)), m0_130, m1_131, (Val)J.O0().Spread(J.GetK(kinds_124, i_127)).Put(N.parcel, true));
Val box_133 = J.C(lv_52, (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.8d, 0.6d, 0.8d), J.Get(self, N.woodM, ref S[240])));
_ = J.Set(box_133, N.castShadow, ref S[241], true);
Val c_134 = J.O(L16, l_132, 0d, 0d, box_133, i_127, !!J.T(J.GetK(J.Get(S_46, N.posy, ref S[242]), i_127)));
_ = J.M(J.Get(self, N.cargo, ref S[243]), N.push, ref S[244], c_134);
return c_134;
})));
}
{ Val R_135 = mulberry_42(4493d);
{ double k_136 = 0d;
for (; (k_136 < 90d); k_136++) { { double a_137 = (J.N(J.C(R_135)) * 6.283d);
double d_138 = ((6d + (J.N(J.C(R_135)) * 36d)) * J.N(Sc_48));
Val p_139 = (Val)new Three.Vector3((J.Gn(isl_47, N.cx, ref S[246]) + (Lib.Cos(a_137) * d_138)), 0d, J.Add(J.Get(isl_47, N.cz, ref S[247]), (Val)((Lib.Sin(a_137) * d_138))));
_ = J.Set(p_139, N.y, ref S[251], M_world.groundAt_144(J.Xn(p_139, ref S[248]), J.Zn(p_139, ref S[249]), (J.Yn(M_world.SPAN_56, ref S[250]) + 30d)));
if (((J.Yn(p_139, ref S[252]) == (-double.PositiveInfinity)) || J.T(J.M(self, N.clear, ref S[253], p_139, 2d)))) { continue;
}
if (((k_136 % 6d) == 0d)) { Val m_140 = J.C(lv_52, (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry((0.8d + (J.N(J.C(R_135)) * 1.2d)), 0d), J.Get(self, N.stoneM, ref S[254])));
_ = J.M(J.M(J.Get(m_140, N.position, ref S[255]), N.copy, ref S[256], p_139), N.setY, ref S[257], (J.Yn(p_139, ref S[258]) + 0.3d));
_ = J.M(J.Get(m_140, N.rotation, ref S[259]), N.set, ref S[260], (J.N(J.C(R_135)) * 3d), (J.N(J.C(R_135)) * 3d), (J.N(J.C(R_135)) * 3d));
_ = J.Set(J.Get(m_140, N.scale, ref S[262]), N.y, ref S[263], 0.6d);
_ = J.Set(m_140, N.castShadow, ref S[264], true);
_ = J.M(M_world.colliders_154, N.push, ref S[265], J.O(L10, J.X(p_139, ref S[266]), J.Z(p_139, ref S[267]), 0.9d, (J.Yn(p_139, ref S[268]) + 0.9d)));
} else { Val g_141 = J.C(lv_52, (Val)new Three.Group());
_ = J.M(J.Get(g_141, N.position, ref S[269]), N.copy, ref S[270], p_139);
double n_142 = (4d + Math.Floor((J.N(J.C(R_135)) * 3d)));
{ double j_143 = 0d;
for (; (j_143 < n_142); j_143++) { { Val f_144 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.32d, (0.7d + (J.N(J.C(R_135)) * 0.5d)), 4d), (J.T((j_143 % 3d)) ? J.Get(self, N.heathM, ref S[271]) : J.Get(self, N.turfM, ref S[272])));
double b_145 = ((j_143 / n_142) * 6.283d);
_ = J.M(J.Get(f_144, N.position, ref S[273]), N.set, ref S[274], (Lib.Cos(b_145) * 0.4d), 0.3d, (Lib.Sin(b_145) * 0.4d));
_ = J.M(g_141, N.add, ref S[275], f_144);
} } }
}
} } }
{ Arr t11 = (kept258 ??= J.It(J.A(J.A((-30d), 50d), J.A(52d, 30d)))); for (int it11 = 0; it11 < t11.n; it11++) { Val dx_146 = J.At(t11.a[it11], 0d);
Val dz_147 = J.At(t11.a[it11], 1d);
{ Val p_148 = J.C(W_54, dx_146, dz_147);
if ((J.Yn(p_148, ref S[276]) == (-double.PositiveInfinity))) { continue;
}
Val w_149 = J.C(lv_52, (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.6d, 0.22d, 6d, 14d), J.Get(self, N.ironM, ref S[277])));
_ = J.M(J.M(J.Get(w_149, N.position, ref S[278]), N.copy, ref S[279], p_148), N.setY, ref S[280], (J.Yn(p_148, ref S[281]) + 1.6d));
_ = J.Set(J.Get(w_149, N.rotation, ref S[283]), N.y, ref S[284], (J.N(J.C(R_135)) * 3d));
{ Arr t13 = (kept259 ??= J.It(J.A((-1d), 1d))); for (int it13 = 0; it13 < t13.n; it13++) { Val sd_150 = t13.a[it13];
{ Val st2_151 = J.C(lv_52, (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.3d, 2d, 0.3d), J.Get(self, N.woodM, ref S[285])));
_ = J.M(J.M(J.Get(st2_151, N.position, ref S[286]), N.copy, ref S[287], p_148), N.add, ref S[288], (Val)new Three.Vector3((J.N(sd_150) * 0.5d), 1d, 0d));
} } }
} } }
}
{ Val hp_152 = J.C(Lp_55, J.X(J.Get(M_world.SP_110, N.heart, ref S[289]), ref S[290]), J.Z(J.Get(M_world.SP_110, N.heart, ref S[291]), ref S[292]));
_ = J.Set(self, N.heart, ref S[293], J.New((Val)M_entities.Heart_88, hp_152, s_44, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[294]), N.mat, ref S[295]), N.color, ref S[296]), N.setHex, ref S[297], 14205066d);
}
Val foes_60 = J.M(J.A(J.A((-4d), 10d, 0d), J.A(14d, (-18d), 1d), J.A((-30d), 16d, 0d), J.A(24d, 28d, 1d), J.A(6d, (-32d), 0d), J.A(34d, 12d, 0d)), N.map, ref S[298], J.F1((_15, p15_0) => { Val x_153 = J.At(p15_0, 0d);
Val z_154 = J.At(p15_0, 1d);
Val k_155 = J.At(p15_0, 2d);
Val g_156 = (J.T(k_155) ? J.New((Val)M_entities.Gloomwing_81, M_world.P_147((Val)("span"), J.N(x_153), J.N(z_154), 3d), s_44, "span") : J.New((Val)M_entities.Gloomling_69, M_world.P_147((Val)("span"), J.N(x_153), J.N(z_154), 0d), s_44, "span"));
_ = J.Set(J.Get(J.Get(g_156, N.obj, ref S[301]), N.userData, ref S[302]), N.level, ref S[303], "span");
return g_156;
}));
_ = J.MN(J.Get(G_43, N.gloomlings, ref S[304]), N.push, ref S[305], J.A0().AddAll(foes_60));
_ = J.Set(self, N.foes, ref S[306], foes_60);
_ = J.Set(self, N.pulley, ref S[307], J.C(lv_52, (Val)new Three.Group()));
{ Val w_157 = (Val)new Three.Mesh(J.Get(self, N.wheelGeo, ref S[308]), J.Get(self, N.ironM, ref S[309]));
_ = J.Set(J.Get(w_157, N.rotation, ref S[311]), N.y, ref S[312], (Math.PI / 2d));
_ = J.M(J.Get(self, N.pulley, ref S[313]), N.add, ref S[314], w_157);
Val bar_158 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.06d, 0.06d, 1.2d, 5d), J.Get(self, N.ironM, ref S[315]));
_ = J.Set(J.Get(bar_158, N.position, ref S[317]), N.y, ref S[318], (-0.7d));
_ = J.M(J.Get(self, N.pulley, ref S[319]), N.add, ref S[320], bar_158);
Val h_159 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.07d, 0.07d, 1d, 5d), J.Get(self, N.woodM, ref S[321]));
_ = J.Set(J.Get(h_159, N.rotation, ref S[323]), N.z, ref S[324], (Math.PI / 2d));
_ = J.Set(J.Get(h_159, N.position, ref S[326]), N.y, ref S[327], (-1.3d));
_ = J.M(J.Get(self, N.pulley, ref S[328]), N.add, ref S[329], h_159);
}
_ = J.Set(J.Get(self, N.pulley, ref S[331]), N.visible, ref S[332], false);
{ Arr t20 = J.It(J.Get(self, N.lines, ref S[333])); for (int it20 = 0; it20 < t20.n; it20++) { Val l_160 = t20.a[it20];
{ _ = J.M(self, N.shape, ref S[334], l_160, true);
} } }
{ Arr t21 = J.It(J.Get(self, N.cargo, ref S[335])); for (int it21 = 0; it21 < t21.n; it21++) { Val c_161 = t21.a[it21];
{ _ = J.M(self, N.placeCargo, ref S[336], c_161);
} } }
return default(Val);
}
public static Val Span_41_tower(Val self, Val key_162, Val base_163, Val p16_2) { Val o_164 = J.Def(p16_2) ? p16_2 : (Val)J.O0();
Val G_165 = J.Get(self, N.G, ref S[337]);
Val g_166 = J.M(self, N.lv, ref S[338], (Val)new Three.Group());
Val t_167 = J.O(L17, key_162, J.M(base_163, N.clone, ref S[339]), 0d, (J.NN(out Val t22, J.Get(o_164, N.max, ref S[340])) ? t22 : (Val)(3d)), (J.NN(out Val t23, J.Get(o_164, N.step, ref S[341])) ? t23 : (Val)(RAISE_27)), !!J.T(J.Get(o_164, N.raise, ref S[342])), !!J.T(J.Get(o_164, N.mast, ref S[343])), !!J.T(J.Get(o_164, N.post, ref S[344])), (J.NN(out Val t24, J.Get(o_164, N.endUp, ref S[345])) ? J.N(t24) : END_UP_34), ((J.T(J.Get(o_164, N.mast, ref S[346])) || J.T(J.Get(o_164, N.post, ref S[347]))) ? 0d : 0.5d), g_166, J.A());
_ = J.Set(t_167, N.y, ref S[351], J.Set(t_167, N.want, ref S[350], (J.Yn(base_163, ref S[348]) + J.Gn(t_167, N.h0, ref S[349]))));
if ((!J.T(J.Get(t_167, N.mast, ref S[352])) && !J.T(J.Get(t_167, N.post, ref S[353])))) { _ = J.Set(t_167, N.col, ref S[356], J.M(self, N.lv, ref S[354], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.25d, 1.45d, 1d, 8d), J.Get(self, N.stoneM, ref S[355]))));
_ = J.Set(J.Get(t_167, N.col, ref S[361]), N.castShadow, ref S[362], J.Set(J.Get(t_167, N.col, ref S[359]), N.receiveShadow, ref S[360], true));
Val deck_168 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(TOW_R_33, (TOW_R_33 * 0.92d), 0.4d, 12d), J.Get(self, N.woodM, ref S[363]));
_ = J.Set(J.Get(deck_168, N.position, ref S[365]), N.y, ref S[366], (-0.2d));
_ = J.Set(deck_168, N.castShadow, ref S[368], J.Set(deck_168, N.receiveShadow, ref S[367], true));
_ = J.M(g_166, N.add, ref S[369], deck_168);
_ = J.Set(t_167, N.frame, ref S[370], (Val)new Three.Group());
_ = J.M(g_166, N.add, ref S[371], J.Get(t_167, N.frame, ref S[372]));
{ Arr t28 = (kept260 ??= J.It(J.A((-1d), 1d))); for (int it28 = 0; it28 < t28.n; it28++) { Val sd_170 = t28.a[it28];
{ Val p_171 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.1d, 0.13d, (J.Gn(t_167, N.endUp, ref S[373]) + 0.6d), 5d), J.Get(self, N.woodM, ref S[374]));
_ = J.M(J.Get(p_171, N.position, ref S[375]), N.set, ref S[376], (J.N(sd_170) * 1.35d), ((J.Gn(t_167, N.endUp, ref S[377]) + 0.6d) / 2d), 0d);
_ = J.Set(p_171, N.castShadow, ref S[378], true);
_ = J.M(J.Get(t_167, N.frame, ref S[379]), N.add, ref S[380], p_171);
} } }
Val bar_169 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.9d, 0.18d, 0.18d), J.Get(self, N.woodM, ref S[381]));
_ = J.Set(J.Get(bar_169, N.position, ref S[384]), N.y, ref S[385], (J.Gn(t_167, N.endUp, ref S[383]) + 0.55d));
_ = J.M(J.Get(t_167, N.frame, ref S[386]), N.add, ref S[387], bar_169);
_ = J.Set(t_167, N.pf, ref S[392], J.O(L18, J.X(base_163, ref S[388]), J.Z(base_163, ref S[389]), TOW_R_33, J.Y(t_167, ref S[390]), (J.Yn(t_167, ref S[391]) - 0.42d), true, t_167));
_ = J.M(J.Get(G_165, N.platforms, ref S[393]), N.push, ref S[394], J.Get(t_167, N.pf, ref S[395]));
_ = J.Set(t_167, N.cc, ref S[400], J.O(L19, J.X(base_163, ref S[396]), J.Z(base_163, ref S[397]), 1.3d, (J.Yn(t_167, ref S[398]) - 0.5d), (J.Yn(base_163, ref S[399]) - 1.5d)));
_ = J.M(M_world.colliders_154, N.push, ref S[401], J.Get(t_167, N.cc, ref S[402]));
if (J.T(J.Get(t_167, N.raise, ref S[403]))) { Val ring_172 = (Val)new Three.Mesh((Val)new Three.RingGeometry(1.6d, 2d, 16d), J.Get(self, N.runeM, ref S[404]));
_ = J.Set(J.Get(ring_172, N.rotation, ref S[406]), N.x, ref S[407], ((-Math.PI) / 2d));
_ = J.M(J.M(J.Get(ring_172, N.position, ref S[408]), N.copy, ref S[409], base_163), N.setY, ref S[410], (J.Yn(base_163, ref S[411]) + 0.06d));
_ = J.M(self, N.lv, ref S[412], ring_172);
_ = J.Set(t_167, N.rune, ref S[413], ring_172);
}
} else { double H_173 = (J.Gn(t_167, N.endUp, ref S[414]) + 0.3d);
Val p_174 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((J.T(J.Get(t_167, N.mast, ref S[415])) ? 0.12d : 0.22d), (J.T(J.Get(t_167, N.mast, ref S[416])) ? 0.16d : 0.3d), H_173, 6d), (J.T(J.Get(t_167, N.post, ref S[417])) ? J.Get(self, N.darkM, ref S[418]) : J.Get(self, N.woodM, ref S[419])));
_ = J.Set(J.Get(p_174, N.position, ref S[421]), N.y, ref S[422], (H_173 / 2d));
_ = J.Set(p_174, N.castShadow, ref S[423], true);
_ = J.M(g_166, N.add, ref S[424], p_174);
_ = J.Set(t_167, N.pc, ref S[430], J.O(L20, J.X(base_163, ref S[425]), J.Z(base_163, ref S[426]), (J.T(J.Get(t_167, N.mast, ref S[427])) ? 0.25d : 0.35d), (J.Yn(base_163, ref S[428]) + H_173), (J.Yn(base_163, ref S[429]) - 1.5d), H_173));
_ = J.M(M_world.colliders_154, N.push, ref S[431], J.Get(t_167, N.pc, ref S[432]));
if (J.T(J.Get(t_167, N.raise, ref S[433]))) { _ = J.Set(t_167, N.col, ref S[436], J.M(self, N.lv, ref S[434], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.5d, 0.6d, 1d, 6d), J.Get(self, N.stoneM, ref S[435]))));
Val ring_175 = (Val)new Three.Mesh((Val)new Three.RingGeometry(0.7d, 1d, 12d), J.Get(self, N.runeM, ref S[437]));
_ = J.Set(J.Get(ring_175, N.rotation, ref S[439]), N.x, ref S[440], ((-Math.PI) / 2d));
_ = J.M(J.M(J.Get(ring_175, N.position, ref S[441]), N.copy, ref S[442], base_163), N.setY, ref S[443], (J.Yn(base_163, ref S[444]) + 0.06d));
_ = J.M(self, N.lv, ref S[445], ring_175);
_ = J.Set(t_167, N.rune, ref S[446], ring_175);
}
}
_ = J.M(J.Get(self, N.towers, ref S[447]), N.push, ref S[448], t_167);
_ = J.M(self, N.placeTower, ref S[449], t_167);
return t_167;
}
public static Val Span_41_placeTower(Val self, Val t_176) { _ = J.M(J.Get(J.Get(t_176, N.g, ref S[450]), N.position, ref S[451]), N.set, ref S[452], J.X(J.Get(t_176, N.@base, ref S[453]), ref S[454]), J.Y(t_176, ref S[455]), J.Z(J.Get(t_176, N.@base, ref S[456]), ref S[457]));
if (J.T(J.Get(t_176, N.col, ref S[458]))) { double h_177 = Lib.Max(0.2d, ((J.Yn(t_176, ref S[459]) - J.Yn(J.Get(t_176, N.@base, ref S[460]), ref S[461])) + 0.6d));
_ = J.Set(J.Get(J.Get(t_176, N.col, ref S[464]), N.scale, ref S[465]), N.y, ref S[466], h_177);
_ = J.M(J.Get(J.Get(t_176, N.col, ref S[467]), N.position, ref S[468]), N.set, ref S[469], J.X(J.Get(t_176, N.@base, ref S[470]), ref S[471]), ((J.Yn(J.Get(t_176, N.@base, ref S[472]), ref S[473]) - 0.6d) + (h_177 / 2d)), J.Z(J.Get(t_176, N.@base, ref S[474]), ref S[475]));
}
if (J.T(J.Get(t_176, N.pf, ref S[476]))) { _ = J.Set(J.Get(t_176, N.pf, ref S[479]), N.top, ref S[480], J.Y(t_176, ref S[478]));
_ = J.Set(J.Get(t_176, N.pf, ref S[483]), N.bottom, ref S[484], (J.Yn(t_176, ref S[482]) - 0.42d));
_ = J.Set(J.Get(t_176, N.cc, ref S[487]), N.top, ref S[488], (J.Yn(t_176, ref S[486]) - 0.5d));
}
if (J.T(J.Get(t_176, N.pc, ref S[489]))) { _ = J.Set(J.Get(t_176, N.pc, ref S[494]), N.top, ref S[495], J.Add(J.Y(t_176, ref S[491]), J.Get(J.Get(t_176, N.pc, ref S[492]), N.H, ref S[493])));
}
return default(Val);
}
public static Val Span_41_end(Val self, Val t_178, Val p18_1) { Val out_179 = J.Def(p18_1) ? p18_1 : (Val)new Three.Vector3();
return J.M(out_179, N.set, ref S[496], J.X(J.Get(t_178, N.@base, ref S[497]), ref S[498]), (J.Yn(t_178, ref S[499]) + J.Gn(t_178, N.endUp, ref S[500])), J.Z(J.Get(t_178, N.@base, ref S[501]), ref S[502]));
}
public static Val Span_41_house(Val self, Val p_180, Val w_181, Val h_182, Val col_183, Val big_184, Val p19_5) { Val yaw_185 = J.Def(p19_5) ? p19_5 : (Val)(0d);
Val g_186 = J.M(self, N.lv, ref S[503], (Val)new Three.Group());
_ = J.M(J.Get(g_186, N.position, ref S[504]), N.copy, ref S[505], p_180);
_ = J.Set(J.Get(g_186, N.rotation, ref S[507]), N.y, ref S[508], yaw_185);
Val m_187 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(w_181, h_182, (J.N(w_181) * 0.85d)), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L21, col_183, true))));
_ = J.Set(J.Get(m_187, N.position, ref S[510]), N.y, ref S[511], (J.N(h_182) / 2d));
_ = J.Set(m_187, N.castShadow, ref S[513], J.Set(m_187, N.receiveShadow, ref S[512], true));
_ = J.M(g_186, N.add, ref S[514], m_187);
Val r_188 = (Val)new Three.Mesh((Val)new Three.ConeGeometry((J.N(w_181) * 0.85d), (J.N(h_182) * 0.7d), 4d), J.Get(self, N.roofM, ref S[515]));
_ = J.Set(J.Get(r_188, N.position, ref S[517]), N.y, ref S[518], J.Add(h_182, (Val)((J.N(h_182) * 0.35d))));
_ = J.Set(J.Get(r_188, N.rotation, ref S[520]), N.y, ref S[521], (Math.PI / 4d));
_ = J.Set(r_188, N.castShadow, ref S[522], true);
_ = J.M(g_186, N.add, ref S[523], r_188);
Val d_189 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(0.8d, 1.3d), (Val)new Three.MeshBasicMaterial(J.O(L22, 2760214d)));
_ = J.M(J.Get(d_189, N.position, ref S[524]), N.set, ref S[525], 0d, 0.65d, (J.N(w_181) * 0.43d));
_ = J.M(g_186, N.add, ref S[526], d_189);
if (J.T(big_184)) { Val sign_190 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.4d, 0.6d, 0.1d), J.Get(self, N.woodM, ref S[527]));
_ = J.M(J.Get(sign_190, N.position, ref S[528]), N.set, ref S[529], 0d, J.Add(h_182, (Val)(0.1d)), (J.N(w_181) * 0.45d));
_ = J.M(g_186, N.add, ref S[530], sign_190);
}
_ = J.M(M_world.colliders_154, N.push, ref S[531], J.O(L10, J.X(p_180, ref S[532]), J.Z(p_180, ref S[533]), (J.N(w_181) * 0.55d), J.Add(J.Y(p_180, ref S[534]), h_182)));
return default(Val);
}
public static Val Span_41_line(Val self, Val key_191, Val a_192, Val b_193, Val p20_3) { Val o_194 = J.Def(p20_3) ? p20_3 : (Val)J.O0();
Val l_195 = J.O(L23, key_191, a_192, b_193, (J.NN(out Val t42, J.Get(o_194, N.sag, ref S[535])) ? J.N(t42) : 0.5d), (J.NN(out Val t43, J.Get(o_194, N.sag, ref S[536])) ? J.N(t43) : 0.5d), !!J.T(J.Get(o_194, N.hemp, ref S[537])), (J.NN(out Val t44, J.Get(o_194, N.step, ref S[538])) ? t44 : (Val)(2d)), (J.NN(out Val t45, J.Get(o_194, N.min, ref S[539])) ? J.N(t45) : 0d), (J.NN(out Val t46, J.Get(o_194, N.max, ref S[540])) ? t46 : (Val)(10d)), (J.T(out Val t47, J.Get(o_194, N.throwB, ref S[541])) ? t47 : Val.Null), !!J.T(J.Get(o_194, N.parcel, ref S[542])), !!J.T(J.Get(o_194, N.crag, ref S[543])), (Val)new Three.Vector3(), (Val)new Three.Vector3(), 0d, true);
_ = J.Set(l_195, N.sag0, ref S[545], J.Get(l_195, N.sag, ref S[544]));
double n_196 = ((SEGS_36 + 1d) * 5d);
Val pos_197 = Lib.New_Float32Array((n_196 * 3d));
Val idx_198 = J.A();
{ double i_200 = 0d;
for (; (i_200 < SEGS_36); i_200++) { { { double j_201 = 0d;
for (; (j_201 < 5d); j_201++) { { double a0_202 = ((i_200 * 5d) + j_201);
double a1_203 = ((i_200 * 5d) + ((j_201 + 1d) % 5d));
double b0_204 = (a0_202 + 5d);
double b1_205 = (a1_203 + 5d);
_ = J.M(idx_198, N.push, ref S[546], a0_202, b0_204, a1_203, a1_203, b0_204, b1_205);
} } }
} } }
Val geo_199 = (Val)new Three.BufferGeometry();
_ = J.M(geo_199, N.setAttribute, ref S[547], "position", (Val)new Three.BufferAttribute(pos_197, 3d));
_ = J.M(geo_199, N.setIndex, ref S[548], idx_198);
_ = J.Set(l_195, N.mesh, ref S[553], J.M(self, N.lv, ref S[549], (Val)new Three.Mesh(geo_199, (J.T(J.Get(l_195, N.hemp, ref S[550])) ? J.Get(self, N.hempM, ref S[551]) : J.Get(self, N.steelM, ref S[552])))));
_ = J.Set(J.Get(l_195, N.mesh, ref S[555]), N.frustumCulled, ref S[556], false);
_ = J.Set(J.Get(l_195, N.mesh, ref S[558]), N.castShadow, ref S[559], true);
_ = J.Set(l_195, N.r, ref S[561], (J.T(J.Get(l_195, N.hemp, ref S[560])) ? 0.11d : 0.07d));
_ = J.M(J.Get(a_192, N.lines, ref S[562]), N.push, ref S[563], l_195);
_ = J.M(J.Get(b_193, N.lines, ref S[564]), N.push, ref S[565], l_195);
if ((J.T(J.Get(a_192, N.frame, ref S[566])) && !J.T(J.Get(J.Get(J.Get(a_192, N.frame, ref S[567]), N.userData, ref S[568]), N.aimed, ref S[569])))) { _ = J.Set(J.Get(J.Get(a_192, N.frame, ref S[572]), N.userData, ref S[573]), N.aimed, ref S[574], 1d);
_ = J.Set(J.Get(J.Get(a_192, N.frame, ref S[585]), N.rotation, ref S[586]), N.y, ref S[587], Lib.Atan2((J.Xn(J.Get(b_193, N.@base, ref S[577]), ref S[578]) - J.Xn(J.Get(a_192, N.@base, ref S[579]), ref S[580])), (J.Zn(J.Get(b_193, N.@base, ref S[581]), ref S[582]) - J.Zn(J.Get(a_192, N.@base, ref S[583]), ref S[584]))));
}
if ((J.T(J.Get(b_193, N.frame, ref S[588])) && !J.T(J.Get(J.Get(J.Get(b_193, N.frame, ref S[589]), N.userData, ref S[590]), N.aimed, ref S[591])))) { _ = J.Set(J.Get(J.Get(b_193, N.frame, ref S[594]), N.userData, ref S[595]), N.aimed, ref S[596], 1d);
_ = J.Set(J.Get(J.Get(b_193, N.frame, ref S[607]), N.rotation, ref S[608]), N.y, ref S[609], Lib.Atan2((J.Xn(J.Get(a_192, N.@base, ref S[599]), ref S[600]) - J.Xn(J.Get(b_193, N.@base, ref S[601]), ref S[602])), (J.Zn(J.Get(a_192, N.@base, ref S[603]), ref S[604]) - J.Zn(J.Get(b_193, N.@base, ref S[605]), ref S[606]))));
}
_ = J.M(J.Get(self, N.lines, ref S[610]), N.push, ref S[611], l_195);
return l_195;
}
public static Val Span_41_at(Val self, Val l_206, Val u_207, Val p21_2) { Val out_208 = J.Def(p21_2) ? p21_2 : v3_37;
return J.M(out_208, N.set, ref S[612], (J.Xn(J.Get(l_206, N.A, ref S[613]), ref S[614]) + ((J.Xn(J.Get(l_206, N.B, ref S[615]), ref S[616]) - J.Xn(J.Get(l_206, N.A, ref S[617]), ref S[618])) * J.N(u_207))), ((J.Yn(J.Get(l_206, N.A, ref S[619]), ref S[620]) + ((J.Yn(J.Get(l_206, N.B, ref S[621]), ref S[622]) - J.Yn(J.Get(l_206, N.A, ref S[623]), ref S[624])) * J.N(u_207))) - (((4d * J.N(J.Get(l_206, N.s, ref S[625]))) * J.N(u_207)) * (1d - J.N(u_207)))), (J.Zn(J.Get(l_206, N.A, ref S[626]), ref S[627]) + ((J.Zn(J.Get(l_206, N.B, ref S[628]), ref S[629]) - J.Zn(J.Get(l_206, N.A, ref S[630]), ref S[631])) * J.N(u_207))));
}
public static Val Span_41_dir(Val self, Val l_209, Val u_210, Val p22_2) { Val out_211 = J.Def(p22_2) ? p22_2 : v4_38;
return J.M(out_211, N.set, ref S[632], (J.Xn(J.Get(l_209, N.B, ref S[633]), ref S[634]) - J.Xn(J.Get(l_209, N.A, ref S[635]), ref S[636])), ((J.Yn(J.Get(l_209, N.B, ref S[637]), ref S[638]) - J.Yn(J.Get(l_209, N.A, ref S[639]), ref S[640])) - ((4d * J.N(J.Get(l_209, N.s, ref S[641]))) * (1d - (2d * J.N(u_210))))), (J.Zn(J.Get(l_209, N.B, ref S[642]), ref S[643]) - J.Zn(J.Get(l_209, N.A, ref S[644]), ref S[645])));
}
public static Val Span_41_shape(Val self, Val l_212, Val force_213) { Val A0_214 = J.M(self, N.end, ref S[646], J.Get(l_212, N.a, ref S[647]), v5_39);
Val moved_215 = (J.T(out Val t54, (J.T(out Val t55, (J.T(out Val t56, force_213) ? t56 : (Val)((J.N(J.M(J.Get(l_212, N.A, ref S[650]), N.distanceToSquared, ref S[651], A0_214)) > 0.000001d)))) ? t55 : (Val)((J.N(J.M(J.Get(l_212, N.B, ref S[656]), N.distanceToSquared, ref S[657], J.M(self, N.end, ref S[658], J.Get(l_212, N.b, ref S[659]), (Val)new Three.Vector3()))) > 0.000001d)))) ? t54 : (Val)((Math.Abs((J.N(J.Get(l_212, N.s, ref S[662])) - J.Gn(l_212, N.sag, ref S[663]))) > 0.0001d)));
if ((!J.T(moved_215) && !J.T(J.Get(l_212, N.dirty, ref S[664])))) { return default(Val);
}
_ = J.Set(l_212, N.dirty, ref S[665], false);
_ = J.M(self, N.end, ref S[666], J.Get(l_212, N.a, ref S[667]), J.Get(l_212, N.A, ref S[668]));
_ = J.M(self, N.end, ref S[669], J.Get(l_212, N.b, ref S[670]), J.Get(l_212, N.B, ref S[671]));
Val pos_216 = J.Get(J.Get(J.Get(J.Get(J.Get(l_212, N.mesh, ref S[672]), N.geometry, ref S[673]), N.attributes, ref S[674]), N.position, ref S[675]), N.array, ref S[676]);
Val T_217 = (Val)new Three.Vector3();
Val N_218 = (Val)new Three.Vector3();
Val Bn_219 = (Val)new Three.Vector3();
Val q_220 = (Val)new Three.Vector3();
{ double i_221 = 0d;
for (; (i_221 <= SEGS_36); i_221++) { { double u_222 = (i_221 / SEGS_36);
_ = J.M(self, N.at, ref S[677], l_212, u_222, q_220);
_ = J.M(J.M(self, N.dir, ref S[678], l_212, u_222, T_217), N.normalize, ref S[679]);
_ = J.M(N_218, N.crossVectors, ref S[680], T_217, UP_40);
if ((J.N(J.M(N_218, N.lengthSq, ref S[682])) < 0.000001d)) { _ = J.M(N_218, N.set, ref S[683], 1d, 0d, 0d);
}
_ = J.M(N_218, N.normalize, ref S[684]);
_ = J.M(Bn_219, N.crossVectors, ref S[685], N_218, T_217);
{ double j_223 = 0d;
for (; (j_223 < 5d); j_223++) { { double a_224 = ((j_223 / 5d) * 6.283d);
double c_225 = (Lib.Cos(a_224) * J.Gn(l_212, N.r, ref S[686]));
double sn_226 = (Lib.Sin(a_224) * J.Gn(l_212, N.r, ref S[687]));
double k_227 = (((i_221 * 5d) + j_223) * 3d);
_ = J.SetK(pos_216, k_227, ((J.Xn(q_220, ref S[688]) + (J.Xn(N_218, ref S[689]) * c_225)) + (J.Xn(Bn_219, ref S[690]) * sn_226)));
_ = J.SetK(pos_216, (k_227 + 1d), ((J.Yn(q_220, ref S[691]) + (J.Yn(N_218, ref S[692]) * c_225)) + (J.Yn(Bn_219, ref S[693]) * sn_226)));
_ = J.SetK(pos_216, (k_227 + 2d), ((J.Zn(q_220, ref S[694]) + (J.Zn(N_218, ref S[695]) * c_225)) + (J.Zn(Bn_219, ref S[696]) * sn_226)));
} } }
} } }
_ = J.Set(J.Get(J.Get(J.Get(J.Get(l_212, N.mesh, ref S[701]), N.geometry, ref S[702]), N.attributes, ref S[703]), N.position, ref S[704]), N.needsUpdate, ref S[705], true);
_ = J.M(J.Get(J.Get(l_212, N.mesh, ref S[706]), N.geometry, ref S[707]), N.computeVertexNormals, ref S[708]);
_ = J.M(J.Get(J.Get(l_212, N.mesh, ref S[709]), N.geometry, ref S[710]), N.computeBoundingSphere, ref S[711]);
return default(Val);
}
public static Val Span_41_nearest(Val self, Val l_228, Val q_229) { double bu_230 = 0d;
double bd_231 = 1000000000d;
{ double i_235 = 0d;
for (; (i_235 <= 24d); i_235++) { { double u_236 = (i_235 / 24d);
double d_237 = J.N(J.M(J.M(self, N.at, ref S[712], l_228, u_236, v5_39), N.distanceToSquared, ref S[713], q_229));
if ((d_237 < bd_231)) { _ = (bd_231 = d_237);
_ = (bu_230 = u_236);
}
} } }
double lo_232 = Lib.Max(0d, (bu_230 - (1d / 24d)));
double hi_233 = Lib.Min(1d, (bu_230 + (1d / 24d)));
{ double k_238 = 0d;
for (; (k_238 < 12d); k_238++) { { double m1_239 = (lo_232 + ((hi_233 - lo_232) / 3d));
double m2_240 = (hi_233 - ((hi_233 - lo_232) / 3d));
if ((J.N(J.M(J.M(self, N.at, ref S[718], l_228, m1_239, v5_39), N.distanceToSquared, ref S[719], q_229)) < J.N(J.M(J.M(self, N.at, ref S[720], l_228, m2_240, v4_38), N.distanceToSquared, ref S[721], q_229)))) { _ = (hi_233 = m2_240);
} else { _ = (lo_232 = m1_239);
}
} } }
double u_234 = ((lo_232 + hi_233) / 2d);
return J.O(L24, u_234, J.M(J.M(self, N.at, ref S[722], l_228, u_234, v5_39), N.distanceTo, ref S[723], q_229));
}
public static Val Span_41_dip(Val self, Val l_241) { double D_242 = (J.Yn(J.Get(l_241, N.A, ref S[724]), ref S[725]) - J.Yn(J.Get(l_241, N.B, ref S[726]), ref S[727]));
if ((J.N(J.Get(l_241, N.s, ref S[729])) < 0.001d)) { return Val.Null;
}
double u_243 = (0.5d + (D_242 / (8d * J.N(J.Get(l_241, N.s, ref S[730])))));
return (((u_243 > 0.02d) && (u_243 < 0.98d)) ? (Val)(u_243) : Val.Null);
}
public static Val Span_41_air(Val self, Val l_244) { return (Val)((AIR_20 * (J.T(J.Get(l_244, N.hemp, ref S[731])) ? (1.6d + (J.N(J.Get(l_244, N.s, ref S[732])) * 0.6d)) : 1d)));
}
public static Val Span_41_run(Val self, Val r_245, Val dt_246) { Val l_247 = J.Get(r_245, N.l, ref S[733]);
Val d_248 = J.M(self, N.dir, ref S[734], l_247, J.Get(r_245, N.u, ref S[735]), v4_38);
double len_249 = (J.T(out double t58, J.N(J.M(d_248, N.length, ref S[736]))) ? t58 : 1d);
double sl_250 = (J.Yn(d_248, ref S[737]) / len_249);
Val v_251 = J.Get(r_245, N.v, ref S[738]);
_ = J.Set(r_245, N.v, ref S[741], J.Add(J.Get(r_245, N.v, ref S[739]), (Val)(((((((-GL_19) * sl_250) - ((J.N(J.M(self, N.air, ref S[740], l_247)) * J.N(v_251)) * Math.Abs(J.N(v_251)))) - (LIN_21 * J.N(v_251))) - (((J.N(v_251) * sl_250) > 0d) ? (CLIMB_22 * J.N(v_251)) : 0d)) * J.N(dt_246)))));
if (((Math.Abs(J.N(J.Get(r_245, N.v, ref S[743]))) < 0.8d) && (Math.Abs(sl_250) < 0.02d))) { _ = J.Set(r_245, N.v, ref S[745], (J.N(J.Get(r_245, N.v, ref S[744])) * Math.Exp(((-3d) * J.N(dt_246)))));
}
_ = J.Set(r_245, N.u, ref S[748], J.Add(J.Get(r_245, N.u, ref S[746]), (Val)(((J.N(J.Get(r_245, N.v, ref S[747])) * J.N(dt_246)) / len_249))));
if ((J.N(J.Get(r_245, N.u, ref S[750])) <= 0d)) { _ = J.Set(r_245, N.u, ref S[751], 0d);
return (Val)("a");
}
if ((J.N(J.Get(r_245, N.u, ref S[753])) >= 1d)) { _ = J.Set(r_245, N.u, ref S[754], 1d);
return (Val)("b");
}
return Val.Null;
}
public static Val Span_41_grab(Val self, Val l_252, Val u_253) { Val G_254 = J.Get(self, N.G, ref S[755]);
Val pl_255 = J.Get(G_254, N.player, ref S[756]);
Val d_256 = J.M(J.M(self, N.dir, ref S[757], l_252, u_253, v4_38), N.normalize, ref S[758]);
_ = J.Set(self, N.cur, ref S[765], J.O(L25, l_252, u_253, ((J.Xn(J.Get(pl_255, N.vel, ref S[759]), ref S[760]) * J.Xn(d_256, ref S[761])) + (J.Zn(J.Get(pl_255, N.vel, ref S[762]), ref S[763]) * J.Zn(d_256, ref S[764])))));
_ = J.Set(G_254, N.hang, ref S[766], self);
_ = J.Set(self, N.last, ref S[769], J.M(J.Get(pl_255, N.pos, ref S[767]), N.clone, ref S[768]));
_ = J.Set(self, N.left, ref S[770], Val.Null);
_ = J.Set(pl_255, N.gliding, ref S[771], false);
_ = J.Set(pl_255, N.grounded, ref S[772], false);
_ = J.Set(pl_255, N.standingOn, ref S[773], Val.Null);
_ = J.Set(pl_255, N.longJ, ref S[774], false);
_ = J.Set(pl_255, N.pound, ref S[775], 0d);
_ = (J.N(J.Set(self, N.rides, ref S[777], J.Gn(self, N.rides, ref S[776]) + 1d)) - 1d);
_ = J.Set(self, N.chainT, ref S[778], 0d);
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
_ = M_input.rumble_8(0.25d, 0.2d, 60d);
_ = J.Set(J.Get(self, N.pulley, ref S[780]), N.visible, ref S[781], true);
_ = M_fx.burst_22(J.M(J.M(self, N.at, ref S[782], l_252, u_253), N.clone, ref S[783]), J.O(L26, 10d, 14733472d, 3d, 0.4d, 0.35d));
_ = J.M(G_254, N.hintOnce, ref S[784], "span-grab", "You hang from a pulley and run downhill along the line. A lets go, B drops.", 10d);
return default(Val);
}
public static Val Span_41_letGo(Val self, Val boost_257) { Val G_258 = J.Get(self, N.G, ref S[785]);
Val pl_259 = J.Get(G_258, N.player, ref S[786]);
Val r_260 = J.Get(self, N.cur, ref S[787]);
if (!J.T(r_260)) { return default(Val);
}
_ = J.Set(self, N.cur, ref S[788], Val.Null);
if (J.Eq(J.Get(G_258, N.hang, ref S[789]), self)) { _ = J.Set(G_258, N.hang, ref S[790], Val.Null);
}
_ = J.Set(J.Get(r_260, N.l, ref S[792]), N.cool, ref S[793], REGRAB_T_26);
_ = J.Set(J.Get(self, N.pulley, ref S[795]), N.visible, ref S[796], false);
_ = J.Set(self, N.left, ref S[799], J.O(L27, J.Get(r_260, N.l, ref S[797]), J.Get(G_258, N.time, ref S[798])));
Val d_261 = J.M(J.M(self, N.dir, ref S[800], J.Get(r_260, N.l, ref S[801]), J.Get(r_260, N.u, ref S[802]), v4_38), N.normalize, ref S[803]);
_ = J.M(J.M(J.Get(pl_259, N.vel, ref S[804]), N.copy, ref S[805], d_261), N.multiplyScalar, ref S[806], J.Get(r_260, N.v, ref S[807]));
if (J.T(boost_257)) { _ = J.Set(J.Get(pl_259, N.vel, ref S[811]), N.y, ref S[812], (Lib.Max(J.Yn(J.Get(pl_259, N.vel, ref S[809]), ref S[810]), (-3d)) + REL_UP_31));
_ = M_audio.sfx_20((Val)("jump"), default(Val));
}
_ = J.Set(pl_259, N.flingV, ref S[817], Lib.Hypot(J.Xn(J.Get(pl_259, N.vel, ref S[813]), ref S[814]), J.Zn(J.Get(pl_259, N.vel, ref S[815]), ref S[816])));
_ = J.M(J.Get(J.Get(pl_259, N.model, ref S[818]), N.rotation, ref S[819]), N.set, ref S[820], 0d, 0d, 0d);
_ = Lib.Object_assign(pl_259, J.O(L28, false, Val.Null, true, 0d, false, 0d, false, false, 0.2d, 0d, 0d, false));
return default(Val);
}
public static Val Span_41_setDown(Val self, Val q_262) { Val G_263 = J.Get(self, N.G, ref S[821]);
Val pl_264 = J.Get(G_263, N.player, ref S[822]);
Val r_265 = J.Get(self, N.cur, ref S[823]);
_ = J.Set(self, N.cur, ref S[824], Val.Null);
if (J.Eq(J.Get(G_263, N.hang, ref S[825]), self)) { _ = J.Set(G_263, N.hang, ref S[826], Val.Null);
}
if (J.T(r_265)) { _ = J.Set(J.Get(r_265, N.l, ref S[828]), N.cool, ref S[829], REGRAB_T_26);
}
_ = J.Set(J.Get(self, N.pulley, ref S[831]), N.visible, ref S[832], false);
_ = J.Set(self, N.left, ref S[835], (J.T(r_265) ? J.O(L27, J.Get(r_265, N.l, ref S[833]), J.Get(G_263, N.time, ref S[834])) : Val.Null));
_ = J.M(J.Get(pl_264, N.pos, ref S[836]), N.copy, ref S[837], q_262);
_ = J.M(J.Get(pl_264, N.vel, ref S[838]), N.set, ref S[839], 0d, 0d, 0d);
_ = J.M(J.Get(J.Get(pl_264, N.model, ref S[840]), N.rotation, ref S[841]), N.set, ref S[842], 0d, 0d, 0d);
_ = Lib.Object_assign(pl_264, J.O(L29, false, false, 0d, 0d, 0d, false, false));
return default(Val);
}
public static Val Span_41_throwOn(Val self, Val l_266, Val v_267) { Val G_268 = J.Get(self, N.G, ref S[843]);
Val pl_269 = J.Get(G_268, N.player, ref S[844]);
Val th_270 = J.Get(l_266, N.throwB, ref S[845]);
Val to_271 = J.Get(th_270, N.to, ref S[846]);
double gk_272 = (J.T(out double t65, J.Gn(G_268, N.gravK, ref S[847])) ? t65 : 1d);
_ = J.Set(self, N.cur, ref S[848], Val.Null);
_ = J.Set(G_268, N.hang, ref S[849], Val.Null);
_ = J.Set(l_266, N.cool, ref S[850], REGRAB_T_26);
_ = J.Set(J.Get(self, N.pulley, ref S[852]), N.visible, ref S[853], false);
_ = J.Set(self, N.left, ref S[855], J.O(L30, l_266, J.Get(G_268, N.time, ref S[854]), true));
Val p_273 = J.Get(pl_269, N.pos, ref S[856]);
double dx_274 = (J.Xn(to_271, ref S[857]) - J.Xn(p_273, ref S[858]));
double dz_275 = (J.Zn(to_271, ref S[859]) - J.Zn(p_273, ref S[860]));
double dist_276 = Lib.Hypot(dx_274, dz_275);
double T_277 = Lib.Min(2.6d, Lib.Max(1.2d, (dist_276 / 30d)));
double lo_278 = 0d;
double hi_279 = 80d;
{ double k_280 = 0d;
for (; (k_280 < 30d); k_280++) { { double vy_281 = ((lo_278 + hi_279) / 2d);
double t1_282 = (vy_281 / (31d * gk_272));
double h_283 = ((J.Yn(p_273, ref S[861]) + ((vy_281 * vy_281) / (62d * gk_272))) - J.Yn(to_271, ref S[862]));
double t_284 = (t1_282 + ((h_283 > 0d) ? Math.Sqrt(((2d * h_283) / (44d * gk_272))) : 0d));
if ((t_284 < T_277)) { _ = (lo_278 = vy_281);
} else { _ = (hi_279 = vy_281);
}
} } }
_ = J.M(J.Get(pl_269, N.vel, ref S[863]), N.set, ref S[864], (dx_274 / T_277), ((lo_278 + hi_279) / 2d), (dz_275 / T_277));
_ = J.Set(pl_269, N.cannonT, ref S[865], (T_277 + 0.4d));
_ = J.Set(pl_269, N.yaw, ref S[866], Lib.Atan2(dx_274, dz_275));
_ = J.M(J.Get(J.Get(pl_269, N.model, ref S[867]), N.rotation, ref S[868]), N.set, ref S[869], 0d, 0d, 0d);
_ = Lib.Object_assign(pl_269, J.O(L31, false, Val.Null, true, false, 0d, 0d, false, 0.2d, false));
if ((J.N(v_267) >= FEAT_V_32)) { _ = J.Set(self, N.feat, ref S[870], true);
}
_ = M_audio.sfx_20((Val)("jump"), default(Val));
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
_ = M_input.rumble_8(0.7d, 0.5d, 200d);
_ = J.M(G_268, N.shake, ref S[871], 0.3d);
_ = M_fx.burst_22(J.M(J.M(p_273, N.clone, ref S[872]), N.setY, ref S[873], (J.Yn(p_273, ref S[874]) + 1.6d)), J.O(L26, 30d, 14733472d, 6d, 0.6d, 0.45d));
_ = J.M(G_268, N.hintOnce, ref S[875], "span-thrown", "No stop at this end: fast enough, and the line throws you on.", 8d);
return default(Val);
}
public static Val Span_41_swing(Val self, Val dt_285, Val input_286, Val cam_287) { Val feet_295 = default(Val);
Val G_288 = J.Get(self, N.G, ref S[876]);
Val pl_289 = J.Get(G_288, N.player, ref S[877]);
Val r_290 = J.Get(self, N.cur, ref S[878]);
if (((!J.T(r_290) || !J.T(J.M(self, N.here, ref S[879]))) || (J.T(J.Get(self, N.last, ref S[880])) && (J.N(J.M(J.Get(pl_289, N.pos, ref S[884]), N.distanceTo, ref S[885], J.Get(self, N.last, ref S[886]))) > 4d)))) { _ = J.Set(self, N.cur, ref S[887], Val.Null);
_ = J.Set(G_288, N.hang, ref S[888], Val.Null);
_ = J.Set(J.Get(self, N.pulley, ref S[890]), N.visible, ref S[891], false);
if (J.T(r_290)) { _ = J.Set(J.Get(r_290, N.l, ref S[893]), N.cool, ref S[894], REGRAB_T_26);
_ = J.M(J.Get(J.Get(pl_289, N.model, ref S[895]), N.rotation, ref S[896]), N.set, ref S[897], 0d, 0d, 0d);
}
_ = J.M(pl_289, N.update, ref S[898], dt_285, input_286, J.Get(cam_287, N.yaw, ref S[899]), G_288);
return default(Val);
}
if (J.T(J.Get(J.Get(input_286, N.pressed, ref S[900]), N.jump, ref S[901]))) { _ = J.M(self, N.letGo, ref S[902], true);
_ = J.M(pl_289, N.update, ref S[903], dt_285, (Val)J.O0().Spread(input_286).Put(N.pressed, (Val)J.O0()), J.Get(cam_287, N.yaw, ref S[904]), G_288);
return default(Val);
}
if (J.T(J.Get(J.Get(input_286, N.pressed, ref S[905]), N.dodge, ref S[906]))) { _ = J.M(self, N.letGo, ref S[907], false);
_ = J.M(pl_289, N.update, ref S[908], dt_285, (Val)J.O0().Spread(input_286).Put(N.pressed, (Val)J.O0()), J.Get(cam_287, N.yaw, ref S[909]), G_288);
return default(Val);
}
Val l_291 = J.Get(r_290, N.l, ref S[910]);
Val hit_292 = J.M(self, N.run, ref S[911], r_290, dt_285);
Val away_293 = (J.T(out Val t69, hit_292) ? (Val)((J.Eq(hit_292, (Val)("a")) ? (J.Yn(J.M(self, N.dir, ref S[914], l_291, 0d, v5_39), ref S[915]) < 0d) : (J.Yn(J.M(self, N.dir, ref S[918], l_291, 1d, v5_39), ref S[919]) > 0d))) : t69);
if (((J.T(hit_292) && J.T(away_293)) && (Math.Abs(J.N(J.Get(r_290, N.v, ref S[921]))) < 3d))) { _ = J.Set(r_290, N.v, ref S[922], 0d);
} else if (J.T(hit_292)) { Val t_299 = (J.Eq(hit_292, (Val)("a")) ? J.Get(l_291, N.a, ref S[923]) : J.Get(l_291, N.b, ref S[924]));
double v_300 = Math.Abs(J.N(J.Get(r_290, N.v, ref S[925])));
Val q_301 = J.M(self, N.end, ref S[926], t_299, (Val)new Three.Vector3());
Val o_302 = J.M(self, N.end, ref S[927], (J.Eq(hit_292, (Val)("a")) ? J.Get(l_291, N.b, ref S[928]) : J.Get(l_291, N.a, ref S[929])), (Val)new Three.Vector3());
double od_303 = (J.T(out double t70, Lib.Hypot((J.Xn(o_302, ref S[930]) - J.Xn(q_301, ref S[931])), (J.Zn(o_302, ref S[932]) - J.Zn(q_301, ref S[933])))) ? t70 : 1d);
double back_304 = (J.T(J.Get(t_299, N.pf, ref S[934])) ? 0.9d : 1.6d);
_ = J.Set(q_301, N.x, ref S[938], (J.Xn(q_301, ref S[935]) + (((J.Xn(o_302, ref S[936]) - J.Xn(q_301, ref S[937])) / od_303) * back_304)));
_ = J.Set(q_301, N.z, ref S[942], (J.Zn(q_301, ref S[939]) + (((J.Zn(o_302, ref S[940]) - J.Zn(q_301, ref S[941])) / od_303) * back_304)));
if (((J.Eq(hit_292, (Val)("b")) && J.T(J.Get(l_291, N.throwB, ref S[943]))) && (v_300 >= J.N(J.Get(J.Get(l_291, N.throwB, ref S[946]), N.need, ref S[947]))))) { _ = J.M(J.Get(pl_289, N.pos, ref S[948]), N.set, ref S[949], J.X(q_301, ref S[950]), (J.Yn(q_301, ref S[951]) - HANDS_24), J.Z(q_301, ref S[952]));
_ = J.M(self, N.throwOn, ref S[953], l_291, v_300);
_ = J.M(pl_289, N.update, ref S[954], dt_285, (Val)J.O0().Spread(input_286).Put(N.pressed, (Val)J.O0()), J.Get(cam_287, N.yaw, ref S[955]), G_288);
return default(Val);
}
if (((J.T(J.Get(l_291, N.crag, ref S[956])) && J.Eq(hit_292, (Val)("b"))) && J.T((J.NN(out Val t72, J.Get(G_288, N.guardians, ref S[957])) && J.NN(out Val t71, J.Get(J.Get(t72, N.by, ref S[958]), N.span, ref S[959])) && J.NN(out Val t73, J.Get(t71, N.rammed, ref S[960])) ? J.CS(t73, t71, v_300, l_291) : default(Val))))) { }
if (((J.Eq(hit_292, (Val)("b")) && J.T(J.Get(l_291, N.throwB, ref S[961]))) && (v_300 > 2d))) { _ = J.M(G_288, N.hintOnce, ref S[962], "span-short", "Not fast enough to throw you across. A steeper, tauter line would be.", 9d);
}
Val t74 = J.M(pl_289, N.floorAt, ref S[963], J.X(q_301, ref S[964]), J.Z(q_301, ref S[965]), J.Y(q_301, ref S[966]), G_288);
Val gy_305 = J.Get(t74, N.gy, ref S[967]);
if ((J.N(gy_305) > ((J.Yn(q_301, ref S[969]) - HANDS_24) - 3.5d))) { _ = J.M(self, N.setDown, ref S[970], J.M(v5_39, N.set, ref S[971], J.X(q_301, ref S[972]), gy_305, J.Z(q_301, ref S[973])));
if ((v_300 > 6d)) { _ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_input.rumble_8(0.4d, 0.3d, 100d);
}
_ = J.M(pl_289, N.update, ref S[974], dt_285, (Val)J.O0().Spread(input_286).Put(N.pressed, (Val)J.O0()), J.Get(cam_287, N.yaw, ref S[975]), G_288);
return default(Val);
}
_ = J.Set(r_290, N.v, ref S[976], 0d);
_ = J.M(G_288, N.hintOnce, ref S[977], "span-dead-end", "The end of the line, and nothing under it. B lets go.", 8d);
}

Val q_294 = J.M(self, N.at, ref S[978], l_291, J.Get(r_290, N.u, ref S[979]), (Val)new Three.Vector3());
feet_295 = J.M(v5_39, N.set, ref S[980], J.X(q_294, ref S[981]), (J.Yn(q_294, ref S[982]) - HANDS_24), J.Z(q_294, ref S[983]));
Val byEnd_296 = J.M(J.A(J.Get(l_291, N.a, ref S[984]), J.Get(l_291, N.b, ref S[985])), N.some, ref S[986], J.F1((_33, t_306) => (Val)((Lib.Hypot((J.Xn(feet_295, ref S[993]) - J.Xn(J.Get(t_306, N.@base, ref S[994]), ref S[995])), (J.Zn(feet_295, ref S[996]) - J.Zn(J.Get(t_306, N.@base, ref S[997]), ref S[998]))) < (TOW_R_33 + 0.5d)))));
Val t75 = (J.T(byEnd_296) ? J.O(L32, (-double.PositiveInfinity)) : J.M(pl_289, N.floorAt, ref S[999], J.X(feet_295, ref S[1000]), J.Z(feet_295, ref S[1001]), (J.Yn(feet_295, ref S[1002]) + 0.3d), G_288));
Val gy_297 = J.Get(t75, N.gy, ref S[1003]);
if ((J.N(gy_297) > (J.Yn(feet_295, ref S[1005]) - 0.05d))) { _ = J.M(self, N.setDown, ref S[1006], J.M(feet_295, N.setY, ref S[1007], gy_297));
_ = J.M(pl_289, N.update, ref S[1008], dt_285, (Val)J.O0().Spread(input_286).Put(N.pressed, (Val)J.O0()), J.Get(cam_287, N.yaw, ref S[1009]), G_288);
return default(Val);
}
_ = J.M(J.Get(pl_289, N.pos, ref S[1010]), N.copy, ref S[1011], feet_295);
Val d_298 = J.M(J.M(self, N.dir, ref S[1012], l_291, J.Get(r_290, N.u, ref S[1013]), v4_38), N.normalize, ref S[1014]);
_ = J.M(J.M(J.Get(pl_289, N.vel, ref S[1015]), N.copy, ref S[1016], d_298), N.multiplyScalar, ref S[1017], J.Get(r_290, N.v, ref S[1018]));
_ = J.Set(self, N.last, ref S[1021], J.M(J.Get(pl_289, N.pos, ref S[1019]), N.clone, ref S[1020]));
if ((Math.Abs(J.N(J.Get(r_290, N.v, ref S[1023]))) > 0.5d)) { double s_307 = Lib.Sign(J.N(J.Get(r_290, N.v, ref S[1024])));
double dd_308 = (Lib.Atan2((J.Xn(d_298, ref S[1025]) * s_307), (J.Zn(d_298, ref S[1026]) * s_307)) - J.Gn(pl_289, N.yaw, ref S[1027]));
_ = (dd_308 = Lib.Atan2(Lib.Sin(dd_308), Lib.Cos(dd_308)));
_ = J.Set(pl_289, N.yaw, ref S[1029], (J.Gn(pl_289, N.yaw, ref S[1028]) + (dd_308 * Lib.Min(1d, (J.N(dt_285) * 8d)))));
}
if (((Math.Abs(J.N(J.Get(r_290, N.v, ref S[1031]))) < 0.3d) && !J.Eq(J.M(self, N.dip, ref S[1032], l_291), Val.Null))) { _ = J.Set(r_290, N.restT, ref S[1034], J.Add((J.T(out Val t76, J.Get(r_290, N.restT, ref S[1033])) ? t76 : (Val)(0d)), dt_285));
if ((J.N(J.Get(r_290, N.restT, ref S[1036])) > 1d)) { _ = J.M(G_288, N.hintOnce, ref S[1037], "span-rest", "At rest in the dip. B drops you; A lets go with a hop.", 8d);
}
} else { _ = J.Set(r_290, N.restT, ref S[1038], 0d);
}
_ = J.M(pl_289, N.hangPose, ref S[1039], dt_285, G_288, Lib.Max((-0.5d), Lib.Min(0.5d, ((-J.N(J.Get(r_290, N.v, ref S[1040]))) * 0.02d))), 0d);
_ = J.M(J.Get(J.Get(self, N.pulley, ref S[1041]), N.position, ref S[1042]), N.copy, ref S[1043], q_294);
_ = J.Set(J.Get(J.Get(self, N.pulley, ref S[1048]), N.rotation, ref S[1049]), N.y, ref S[1050], (Lib.Atan2(J.Xn(d_298, ref S[1046]), J.Zn(d_298, ref S[1047])) + (Math.PI / 2d)));
_ = J.Set(J.Tmp(out Val t78, J.Get(J.At(J.Get(J.Get(self, N.pulley, ref S[1051]), N.children, ref S[1052]), 0d), N.rotation, ref S[1053])), N.x, ref S[1056], (J.Xn(t78, ref S[1054]) + ((J.N(J.Get(r_290, N.v, ref S[1055])) * J.N(dt_285)) * 3d)));
if (((Math.Abs(J.N(J.Get(r_290, N.v, ref S[1058]))) > 8d) && (Lib.Random() < (J.N(dt_285) * 20d)))) { _ = M_fx.spawn_19(q_294, J.O(L33, 0d, 0.5d, 0d), J.O(L34, 16769184d, 0.3d, 0.2d));
}
return default(Val);
}
public static Val Span_41_here(Val self) { return (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[1059]), N.level, ref S[1060]), (Val)("span")));
}
public static Val Span_41_tighten(Val self, Val l_309) { Val G_310 = J.Get(self, N.G, ref S[1061]);
if (((J.Gn(l_309, N.sag, ref S[1065]) - J.N(J.Get(l_309, N.step, ref S[1066]))) < (J.Gn(l_309, N.min, ref S[1067]) - 0.001d))) { _ = J.M(G_310, N.hintOnce, ref S[1068], "span-taut", "Taut as it will go.", 5d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
return default(Val);
}
_ = J.Set(l_309, N.sag, ref S[1072], Lib.Max(J.Gn(l_309, N.min, ref S[1069]), (J.Gn(l_309, N.sag, ref S[1070]) - J.N(J.Get(l_309, N.step, ref S[1071])))));
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.at, ref S[1073], l_309, 0.5d), N.clone, ref S[1074]), J.O(L26, 24d, 16747066d, 4d, 0.6d, 0.4d));
_ = J.M(G_310, N.hintOnce, ref S[1075], "span-burn", "Fire shrinks a hemp line tighter. Water lets it sag.", 7d);
return default(Val);
}
public static Val Span_41_slacken(Val self, Val l_311) { Val G_312 = J.Get(self, N.G, ref S[1076]);
if (J.Gt(J.Add(J.Get(l_311, N.sag, ref S[1080]), J.Get(l_311, N.step, ref S[1081])), J.Add(J.Get(l_311, N.max, ref S[1082]), (Val)(0.001d)))) { _ = J.M(G_312, N.hintOnce, ref S[1083], "span-slack", "It will sag no lower.", 5d);
return default(Val);
}
_ = J.Set(l_311, N.sag, ref S[1086], J.Add(J.Get(l_311, N.sag, ref S[1084]), J.Get(l_311, N.step, ref S[1085])));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.at, ref S[1087], l_311, 0.5d), N.clone, ref S[1088]), J.O(L26, 24d, 10148095d, 4d, 0.6d, 0.4d));
_ = J.M(G_312, N.hintOnce, ref S[1089], "span-wet", "Water lets a hemp line sag; its dip hangs lower.", 7d);
return default(Val);
}
public static Val Span_41_raise(Val self, Val t_313) { Val G_314 = J.Get(self, N.G, ref S[1090]);
if (J.Lt(J.Get(t_313, N.k, ref S[1093]), J.Get(t_313, N.max, ref S[1094]))) { _ = (J.N(J.Set(t_313, N.k, ref S[1096], J.N(J.Get(t_313, N.k, ref S[1095])) + 1d)) - 1d);
_ = J.Set(t_313, N.want, ref S[1102], ((J.Yn(J.Get(t_313, N.@base, ref S[1097]), ref S[1098]) + J.Gn(t_313, N.h0, ref S[1099])) + (J.N(J.Get(t_313, N.step, ref S[1100])) * J.N(J.Get(t_313, N.k, ref S[1101])))));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_314, N.hintOnce, ref S[1103], "span-raise", "Terra raises the tower a step, and whatever stands on it.", 7d);
} else { _ = J.Set(t_313, N.k, ref S[1104], 0d);
_ = J.Set(t_313, N.want, ref S[1108], (J.Yn(J.Get(t_313, N.@base, ref S[1105]), ref S[1106]) + J.Gn(t_313, N.h0, ref S[1107])));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_314, N.hintOnce, ref S[1109], "span-sink", "Past its top step a tower sinks back down.", 7d);
}
_ = M_fx.burst_22(J.M(J.M(J.Get(t_313, N.@base, ref S[1110]), N.clone, ref S[1111]), N.setY, ref S[1112], (J.Yn(J.Get(t_313, N.@base, ref S[1113]), ref S[1114]) + 0.4d)), J.O(L35, 24d, 11985770d, 4d, 0.6d, 0.45d, true));
return default(Val);
}
public static Val Span_41_sink(Val self, Val list_315) { { Arr t79 = J.It(list_315); for (int it79 = 0; it79 < t79.n; it79++) { Val t_316 = t79.a[it79];
{ if ((J.N(J.Get(t_316, N.k, ref S[1116])) > 0d)) { _ = J.Set(t_316, N.k, ref S[1117], 0d);
_ = J.Set(t_316, N.want, ref S[1121], (J.Yn(J.Get(t_316, N.@base, ref S[1118]), ref S[1119]) + J.Gn(t_316, N.h0, ref S[1120])));
}
} } }
return default(Val);
}
public static Val Span_41_hemps(Val self, Val pos_317, Val r_318) { if ((J.Yn(pos_317, ref S[1126]) < (M_world.groundAt_144(J.Xn(pos_317, ref S[1127]), J.Zn(pos_317, ref S[1128]), (J.Yn(pos_317, ref S[1129]) + 2d)) + 1.4d))) { return Val.Null;
}
Val me_319 = J.Get(J.Get(J.Get(self, N.G, ref S[1130]), N.player, ref S[1131]), N.pos, ref S[1132]);
if ((Lib.Hypot((J.Xn(pos_317, ref S[1139]) - J.Xn(me_319, ref S[1140])), ((J.Yn(pos_317, ref S[1141]) - J.Yn(me_319, ref S[1142])) - 1.5d), (J.Zn(pos_317, ref S[1143]) - J.Zn(me_319, ref S[1144]))) < 2d)) { return Val.Null;
}
Val best_320 = Val.Null;
Val bd_321 = (Val)(1000000000d);
Val mine_322 = (J.NN(out Val t80, J.Get(self, N.cur, ref S[1145])) ? J.Get(t80, N.l, ref S[1146]) : default(Val));
Val A_323 = J.Get(J.Get(J.Get(self, N.G, ref S[1147]), N.spells, ref S[1148]), N.lastAim, ref S[1149]);
{ Arr t81 = J.It(J.Get(self, N.lines, ref S[1150])); for (int it81 = 0; it81 < t81.n; it81++) { Val l_324 = t81.a[it81];
{ if (((!J.T(J.Get(l_324, N.hemp, ref S[1151])) || J.Eq(l_324, mine_322)) || (J.T(A_323) && (J.N(J.Get(J.M(self, N.nearest, ref S[1154], l_324, A_323), N.d, ref S[1155])) > 1.5d)))) { continue;
}
Val t82 = J.M(self, N.nearest, ref S[1156], l_324, pos_317);
Val d_325 = J.Get(t82, N.d, ref S[1157]);
if ((J.Lt(d_325, J.Add((Val)(0.6d), r_318)) && J.Lt(d_325, bd_321))) { _ = (bd_321 = d_325);
_ = (best_320 = l_324);
}
} } }
return best_320;
}
public static Val Span_41_fireAt(Val self, Val pos_326, Val r_327) { if (!J.T(J.M(self, N.here, ref S[1158]))) { return (Val)(false);
}
Val S_328 = J.Get(J.Get(J.Get(self, N.G, ref S[1159]), N.state, ref S[1160]), N.span, ref S[1161]);
{ Arr t83 = J.It(J.Get(self, N.lamps, ref S[1162])); for (int it83 = 0; it83 < t83.n; it83++) { Val l_330 = t83.a[it83];
{ if ((!J.T(J.GetK(J.Get(S_328, N.lamps, ref S[1163]), J.Get(l_330, N.i, ref S[1164]))) && (J.N(J.M(pos_326, N.distanceTo, ref S[1168], J.Get(J.Get(l_330, N.lamp, ref S[1169]), N.top, ref S[1170]))) < J.N(J.Add((Val)(1.6d), r_327))))) { _ = J.M(self, N.lightLamp, ref S[1171], J.Get(l_330, N.i, ref S[1172]));
return (Val)(true);
}
} } }
Val l_329 = J.M(self, N.hemps, ref S[1173], pos_326, r_327);
if (J.T(l_329)) { _ = J.M(self, N.tighten, ref S[1174], l_329);
return (Val)(true);
}
return (Val)(false);
}
public static Val Span_41_waterAt(Val self, Val pos_331, Val r_332) { if (!J.T(J.M(self, N.here, ref S[1175]))) { return (Val)(false);
}
Val l_333 = J.M(self, N.hemps, ref S[1176], pos_331, J.Add(r_332, (Val)(0.3d)));
if (J.T(l_333)) { _ = J.M(self, N.slacken, ref S[1177], l_333);
return (Val)(true);
}
return (Val)(false);
}
public static Val Span_41_terraAt(Val self, Val t_334) { if (!J.T(J.M(self, N.here, ref S[1178]))) { return (Val)(false);
}
Val p_335 = J.Get(J.Get(J.Get(self, N.G, ref S[1179]), N.player, ref S[1180]), N.pos, ref S[1181]);
{ Arr t84 = J.It(J.Get(self, N.towers, ref S[1182])); for (int it84 = 0; it84 < t84.n; it84++) { Val tw_336 = t84.a[it84];
{ if ((((J.T(J.Get(tw_336, N.raise, ref S[1183])) && J.T(J.Get(tw_336, N.pf, ref S[1184]))) && (Lib.Hypot((J.Xn(p_335, ref S[1191]) - J.Xn(J.Get(tw_336, N.@base, ref S[1192]), ref S[1193])), (J.Zn(p_335, ref S[1194]) - J.Zn(J.Get(tw_336, N.@base, ref S[1195]), ref S[1196]))) < (TOW_R_33 + 0.3d))) && (Math.Abs((J.Yn(p_335, ref S[1199]) - J.Yn(tw_336, ref S[1200]))) < 1.2d))) { _ = J.M(self, N.raise, ref S[1201], tw_336);
return (Val)(true);
}
} } }
{ Arr t85 = J.It(J.Get(self, N.towers, ref S[1202])); for (int it85 = 0; it85 < t85.n; it85++) { Val tw_337 = t85.a[it85];
{ if (((J.T(J.Get(tw_337, N.raise, ref S[1203])) && (Lib.Hypot((J.Xn(t_334, ref S[1210]) - J.Xn(J.Get(tw_337, N.@base, ref S[1211]), ref S[1212])), (J.Zn(t_334, ref S[1213]) - J.Zn(J.Get(tw_337, N.@base, ref S[1214]), ref S[1215]))) < 2.6d)) && (Math.Abs((J.Yn(t_334, ref S[1218]) - J.Yn(tw_337, ref S[1219]))) < 4d))) { _ = J.M(self, N.raise, ref S[1220], tw_337);
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Span_41_gust(Val self, Val pl_338, Val f_339) { if ((!J.T(J.M(self, N.here, ref S[1221])) || J.T((J.NN(out Val t86, J.Get(J.Get(self, N.G, ref S[1222]), N.ray, ref S[1223])) ? J.Get(t86, N.riding, ref S[1224]) : default(Val))))) { return default(Val);
}
Val G_340 = J.Get(self, N.G, ref S[1225]);
Val p_341 = J.Get(pl_338, N.pos, ref S[1226]);
if (J.T(J.Get(self, N.cur, ref S[1227]))) { Val r_344 = J.Get(self, N.cur, ref S[1228]);
Val d_345 = J.M(self, N.dir, ref S[1229], J.Get(r_344, N.l, ref S[1230]), J.Get(r_344, N.u, ref S[1231]), v4_38);
double dl_346 = (J.T(out double t87, Lib.Hypot(J.Xn(d_345, ref S[1232]), J.Zn(d_345, ref S[1233]))) ? t87 : 1d);
double s_347 = (((J.Xn(d_345, ref S[1234]) * J.Xn(f_339, ref S[1235])) + (J.Zn(d_345, ref S[1236]) * J.Zn(f_339, ref S[1237]))) / dl_346);
double sg_348 = ((Math.Abs(s_347) > 0.2d) ? Lib.Sign(s_347) : (J.T(out double t88, Lib.Sign(J.N(J.Get(r_344, N.v, ref S[1238])))) ? t88 : 1d));
if ((Math.Abs(J.N(J.Get(r_344, N.v, ref S[1240]))) < GUST_V_30)) { _ = J.Set(r_344, N.v, ref S[1241], (sg_348 * GUST_V_30));
}
_ = M_fx.burst_22(J.M(J.M(p_341, N.clone, ref S[1242]), N.setY, ref S[1243], (J.Yn(p_341, ref S[1244]) + 1.5d)), J.O(L35, 14d, 13629183d, 5d, 0.4d, 0.4d, true));
_ = J.M(G_340, N.hintOnce, ref S[1245], "span-gust", "A gust pushes you along a slow line, the way you face.", 7d);
return default(Val);
}
Val best_342 = Val.Null;
double bd_343 = 9d;
{ Arr t89 = J.It(J.Get(self, N.cargo, ref S[1246])); for (int it89 = 0; it89 < t89.n; it89++) { Val c_349 = t89.a[it89];
{ if (J.T(J.Get(c_349, N.done, ref S[1247]))) { continue;
}
Val q_350 = J.M(self, N.at, ref S[1248], J.Get(c_349, N.l, ref S[1249]), J.Get(c_349, N.u, ref S[1250]), (Val)new Three.Vector3());
double dx_351 = (J.Xn(q_350, ref S[1251]) - J.Xn(p_341, ref S[1252]));
double dz_352 = (J.Zn(q_350, ref S[1253]) - J.Zn(p_341, ref S[1254]));
double d_353 = Lib.Hypot(dx_351, dz_352);
if (((((d_353 < bd_343) && ((J.Yn(q_350, ref S[1257]) - J.Yn(p_341, ref S[1258])) < 14d)) && (J.Yn(q_350, ref S[1261]) > (J.Yn(p_341, ref S[1262]) - 3d))) && ((d_353 < 2d) || ((((dx_351 * J.Xn(f_339, ref S[1265])) + (dz_352 * J.Zn(f_339, ref S[1266]))) / d_353) > 0.4d)))) { _ = (bd_343 = d_353);
_ = (best_342 = c_349);
}
} } }
if (J.T(best_342)) { Val d_354 = J.M(self, N.dir, ref S[1267], J.Get(best_342, N.l, ref S[1268]), J.Get(best_342, N.u, ref S[1269]), v4_38);
double dl_355 = (J.T(out double t90, Lib.Hypot(J.Xn(d_354, ref S[1270]), J.Zn(d_354, ref S[1271]))) ? t90 : 1d);
double s_356 = (((J.Xn(d_354, ref S[1272]) * J.Xn(f_339, ref S[1273])) + (J.Zn(d_354, ref S[1274]) * J.Zn(f_339, ref S[1275]))) / dl_355);
_ = J.Set(best_342, N.v, ref S[1278], (((Math.Abs(s_356) > 0.2d) ? Lib.Sign(s_356) : ((J.N(J.Get(best_342, N.u, ref S[1277])) < 0.5d) ? 1d : (-1d))) * PARCEL_V_23));
_ = J.Set(best_342, N.moving, ref S[1279], true);
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
_ = J.M(G_340, N.hintOnce, ref S[1280], "span-parcel", "The gust sends the parcel along its line.", 6d);
}
return default(Val);
}
public static Val Span_41_targets(Val self, Val consider_357, Val wantFire_358, Val wantWater_359) { Val G_360 = default(Val);
Val p_361 = default(Val);
if (!J.T(J.M(self, N.here, ref S[1281]))) { return default(Val);
}
G_360 = J.Get(self, N.G, ref S[1282]);
p_361 = J.Get(J.Get(G_360, N.player, ref S[1283]), N.pos, ref S[1284]);
Val k_362 = (J.T(wantFire_358) ? (Val)("ember") : (J.T(wantWater_359) ? (Val)("tide") : J.Get(J.Get(G_360, N.spells, ref S[1285]), N.kind, ref S[1286])));
Val S_363 = J.Get(J.Get(G_360, N.state, ref S[1287]), N.span, ref S[1288]);
bool near_364(Val q_368, double r_369, double dy_370) => ((Lib.Hypot((J.Xn(q_368, ref S[1293]) - J.Xn(p_361, ref S[1294])), (J.Zn(q_368, ref S[1295]) - J.Zn(p_361, ref S[1296]))) < r_369) && (Math.Abs((J.Yn(q_368, ref S[1299]) - J.Yn(p_361, ref S[1300]))) < dy_370));
double up_365(Val q_371) => (Lib.Max(0d, (Lib.Atan2(Math.Abs(((J.Yn(q_371, ref S[1301]) - J.Yn(p_361, ref S[1302])) - 1d)), Lib.Hypot((J.Xn(q_371, ref S[1303]) - J.Xn(p_361, ref S[1304])), (J.Zn(q_371, ref S[1305]) - J.Zn(p_361, ref S[1306])))) - 0.45d)) * 1.4d);
double own_366(Val l_372) => (J.T(J.M(J.A(J.Get(l_372, N.a, ref S[1307]), J.Get(l_372, N.b, ref S[1308])), N.some, ref S[1309], J.F1((_48, t_373) => (J.T(out Val t93, (J.T(out Val t94, (J.NN(out Val t95, t_373) ? J.Get(t95, N.@base, ref S[1310]) : default(Val))) ? (Val)((Lib.Hypot((J.Xn(p_361, ref S[1317]) - J.Xn(J.Get(t_373, N.@base, ref S[1318]), ref S[1319])), (J.Zn(p_361, ref S[1320]) - J.Zn(J.Get(t_373, N.@base, ref S[1321]), ref S[1322]))) < (TOW_R_33 + 0.5d))) : t94)) ? (Val)((Math.Abs((J.Yn(p_361, ref S[1325]) - J.Yn(t_373, ref S[1326]))) < 4d)) : t93)))) ? 0.35d : 0d);
Val mid_367(Val l_374) { Val f_375 = J.M(J.Get(G_360, N.player, ref S[1327]), N.facing, ref S[1328]);
Val q_376 = (Val)new Three.Vector3((J.Xn(p_361, ref S[1329]) + (J.Xn(f_375, ref S[1330]) * 6d)), (J.Yn(p_361, ref S[1331]) + 3d), (J.Zn(p_361, ref S[1332]) + (J.Zn(f_375, ref S[1333]) * 6d)));
Val t96 = J.M(self, N.nearest, ref S[1334], l_374, q_376);
Val u_377 = J.Get(t96, N.u, ref S[1335]);
return J.M(self, N.at, ref S[1336], l_374, u_377, (Val)new Three.Vector3());
}
if ((J.Eq(k_362, (Val)("ember")) || J.Eq(k_362, (Val)("fire")))) { { Arr t97 = J.It(J.Get(self, N.lamps, ref S[1337])); for (int it97 = 0; it97 < t97.n; it97++) { Val l_378 = t97.a[it97];
{ if ((!J.T(J.GetK(J.Get(S_363, N.lamps, ref S[1338]), J.Get(l_378, N.i, ref S[1339]))) && near_364(J.Get(J.Get(l_378, N.lamp, ref S[1340]), N.top, ref S[1341]), 30d, 16d))) { _ = J.C(consider_357, J.M(J.Get(J.Get(l_378, N.lamp, ref S[1342]), N.top, ref S[1343]), N.clone, ref S[1344]), (0.5d + up_365(J.Get(J.Get(l_378, N.lamp, ref S[1345]), N.top, ref S[1346]))));
}
} } }
{ Arr t98 = J.It(J.Get(self, N.lines, ref S[1347])); for (int it98 = 0; it98 < t98.n; it98++) { Val l_379 = t98.a[it98];
{ if (((J.T(J.Get(l_379, N.hemp, ref S[1348])) && !J.Eq(l_379, (J.NN(out Val t99, J.Get(self, N.cur, ref S[1349])) ? J.Get(t99, N.l, ref S[1350]) : default(Val)))) && ((J.Gn(l_379, N.sag, ref S[1354]) - J.N(J.Get(l_379, N.step, ref S[1355]))) >= (J.Gn(l_379, N.min, ref S[1356]) - 0.001d)))) { Val a_380 = mid_367(l_379);
if (near_364(a_380, 22d, 14d)) { _ = J.C(consider_357, a_380, ((0.15d + up_365(a_380)) + own_366(l_379)));
}
}
} } }
}
if ((J.Eq(k_362, (Val)("tide")) || J.Eq(k_362, (Val)("water")))) { { Arr t100 = J.It(J.Get(self, N.lines, ref S[1357])); for (int it100 = 0; it100 < t100.n; it100++) { Val l_381 = t100.a[it100];
{ if (((J.T(J.Get(l_381, N.hemp, ref S[1358])) && !J.Eq(l_381, (J.NN(out Val t101, J.Get(self, N.cur, ref S[1359])) ? J.Get(t101, N.l, ref S[1360]) : default(Val)))) && J.Le(J.Add(J.Get(l_381, N.sag, ref S[1364]), J.Get(l_381, N.step, ref S[1365])), J.Add(J.Get(l_381, N.max, ref S[1366]), (Val)(0.001d))))) { Val a_382 = mid_367(l_381);
if (near_364(a_382, 20d, 14d)) { _ = J.C(consider_357, a_382, ((0.15d + up_365(a_382)) + own_366(l_381)));
}
}
} } }
}
if (J.Eq(k_362, (Val)("terra"))) { { Arr t102 = J.It(J.Get(self, N.towers, ref S[1367])); for (int it102 = 0; it102 < t102.n; it102++) { Val tw_383 = t102.a[it102];
{ if ((J.T(J.Get(tw_383, N.raise, ref S[1368])) && near_364((Val)new Three.Vector3(J.X(J.Get(tw_383, N.@base, ref S[1369]), ref S[1370]), J.Y(tw_383, ref S[1371]), J.Z(J.Get(tw_383, N.@base, ref S[1372]), ref S[1373])), 12d, 6d))) { if (((J.T(J.Get(tw_383, N.pf, ref S[1374])) && (Lib.Hypot((J.Xn(p_361, ref S[1381]) - J.Xn(J.Get(tw_383, N.@base, ref S[1382]), ref S[1383])), (J.Zn(p_361, ref S[1384]) - J.Zn(J.Get(tw_383, N.@base, ref S[1385]), ref S[1386]))) < (TOW_R_33 + 0.3d))) && (Math.Abs((J.Yn(p_361, ref S[1389]) - J.Yn(tw_383, ref S[1390]))) < 1.2d))) { Val f_384 = J.M(J.Get(G_360, N.player, ref S[1391]), N.facing, ref S[1392]);
_ = J.C(consider_357, (Val)new Three.Vector3((J.Xn(p_361, ref S[1393]) + (J.Xn(f_384, ref S[1394]) * 1.2d)), (J.Yn(tw_383, ref S[1395]) + 0.3d), (J.Zn(p_361, ref S[1396]) + (J.Zn(f_384, ref S[1397]) * 1.2d))), 0.9d);
} else if ((Math.Abs((J.Yn(p_361, ref S[1400]) - J.Yn(tw_383, ref S[1401]))) < 4d)) { _ = J.C(consider_357, (Val)new Three.Vector3(J.X(J.Get(tw_383, N.@base, ref S[1402]), ref S[1403]), (J.Yn(tw_383, ref S[1404]) + 0.3d), J.Z(J.Get(tw_383, N.@base, ref S[1405]), ref S[1406])), 0.5d);
}

}
} } }
}
return default(Val);
}
public static Val Span_41_solidHit(Val self, Val pos_385) { if ((!J.T(J.M(self, N.here, ref S[1407])) || (J.Yn(pos_385, ref S[1412]) < (M_world.groundAt_144(J.Xn(pos_385, ref S[1413]), J.Zn(pos_385, ref S[1414]), (J.Yn(pos_385, ref S[1415]) + 2d)) + 1.4d)))) { return (Val)(false);
}
Val mine_386 = (J.NN(out Val t103, J.Get(self, N.cur, ref S[1416])) ? J.Get(t103, N.l, ref S[1417]) : default(Val));
Val A_387 = J.Get(J.Get(J.Get(self, N.G, ref S[1418]), N.spells, ref S[1419]), N.lastAim, ref S[1420]);
{ Arr t104 = J.It(J.Get(self, N.lines, ref S[1421])); for (int it104 = 0; it104 < t104.n; it104++) { Val l_388 = t104.a[it104];
{ if ((((J.T(J.Get(l_388, N.hemp, ref S[1422])) && !J.Eq(l_388, mine_386)) && (!J.T(A_387) || (J.N(J.Get(J.M(self, N.nearest, ref S[1425], l_388, A_387), N.d, ref S[1426])) < 1.5d))) && (J.N(J.Get(J.M(self, N.nearest, ref S[1429], l_388, pos_385), N.d, ref S[1430])) < 0.7d))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Span_41_pound(Val self) { return default(Val);
}
public static Val Span_41_interact(Val self) { return Val.Null;
}
public static Val Span_41_lights(Val self) { return J.M(J.Get(self, N.lamps, ref S[1431]), N.map, ref S[1432], J.F1((_54, l_389) => J.Get(l_389, N.lamp, ref S[1433])));
}
public static Val Span_41_lightLamp(Val self, Val i_390) { Val G_391 = J.Get(self, N.G, ref S[1434]);
Val S_392 = J.Get(J.Get(G_391, N.state, ref S[1435]), N.span, ref S[1436]);
Val l_393 = J.GetK(J.Get(self, N.lamps, ref S[1437]), i_390);
if ((!J.T(l_393) || J.T(J.GetK(J.Get(S_392, N.lamps, ref S[1438]), i_390)))) { return default(Val);
}
_ = J.SetK(J.Get(S_392, N.lamps, ref S[1440]), i_390, 1d);
_ = J.M(J.Get(l_393, N.lamp, ref S[1441]), N.light, ref S[1442], G_391, true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(l_393, N.lamp, ref S[1443]), N.top, ref S[1444]), J.O(L36, 60d, 16765066d, 8d, 1.1d, 0.5d, 3d));
double n_394 = J.Len(J.M(J.Get(S_392, N.lamps, ref S[1445]), N.filter, ref S[1446], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[1447]), N.setProgress, ref S[1448], n_394);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_input.rumble_8(0.8d, 0.6d, 300d);
if ((n_394 < 3d)) { _ = J.M(J.Get(G_391, N.ui, ref S[1449]), N.banner, ref S[1450], "a beacon is lit", string.Concat(J.S(n_394), " of 3"), "Its glow finds the heart");
_ = J.M(J.Get(G_391, N.ui, ref S[1451]), N.objective, ref S[1452], string.Concat("Light the three beacons of Spanfell &nbsp; ", J.S(n_394), " / 3"), 9d);
} else { _ = J.M(J.Get(G_391, N.ui, ref S[1453]), N.banner, ref S[1454], "all three are lit", "The Span Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_391, N.ui, ref S[1455]), N.objective, ref S[1456], "The Span Heart is ready: go to it", 12d);
}
_ = J.M(G_391, N.save, ref S[1457]);
return default(Val);
}
public static Val Span_41_restore(Val self) { Val G_395 = default(Val);
Val S_396 = default(Val);
G_395 = J.Get(self, N.G, ref S[1458]);
S_396 = J.Get(J.Get(G_395, N.state, ref S[1459]), N.span, ref S[1460]);
_ = J.M(J.Get(self, N.lamps, ref S[1461]), N.forEach, ref S[1462], J.F2((_57, l_397, i_398) => { if (J.T(J.GetK(J.Get(S_396, N.lamps, ref S[1463]), i_398))) { _ = J.M(J.Get(l_397, N.lamp, ref S[1464]), N.light, ref S[1465], G_395, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[1466]), N.setProgress, ref S[1467], J.Len(J.M(J.Get(S_396, N.lamps, ref S[1468]), N.filter, ref S[1469], Lib.g_Boolean)));
{ Arr t106 = J.It(J.Get(self, N.cargo, ref S[1470])); for (int it106 = 0; it106 < t106.n; it106++) { Val c_399 = t106.a[it106];
{ _ = J.Set(c_399, N.done, ref S[1473], !!J.T(J.GetK(J.Get(S_396, N.posy, ref S[1471]), J.Get(c_399, N.i, ref S[1472]))));
_ = J.Set(c_399, N.u, ref S[1475], (J.T(J.Get(c_399, N.done, ref S[1474])) ? 1d : 0d));
_ = J.Set(c_399, N.v, ref S[1476], 0d);
_ = J.M(self, N.placeCargo, ref S[1477], c_399);
} } }
return default(Val);
}
public static Val Span_41_reset(Val self) { if (J.T(J.Get(self, N.cur, ref S[1478]))) { _ = J.M(self, N.letGo, ref S[1479], false);
}
{ Arr t107 = J.It(J.Get(self, N.towers, ref S[1480])); for (int it107 = 0; it107 < t107.n; it107++) { Val t_400 = t107.a[it107];
{ _ = J.Set(t_400, N.k, ref S[1481], 0d);
_ = J.Set(t_400, N.y, ref S[1486], J.Set(t_400, N.want, ref S[1485], (J.Yn(J.Get(t_400, N.@base, ref S[1482]), ref S[1483]) + J.Gn(t_400, N.h0, ref S[1484]))));
_ = J.M(self, N.placeTower, ref S[1487], t_400);
} } }
{ Arr t108 = J.It(J.Get(self, N.lines, ref S[1488])); for (int it108 = 0; it108 < t108.n; it108++) { Val l_401 = t108.a[it108];
{ _ = J.Set(l_401, N.sag, ref S[1491], J.Set(l_401, N.s, ref S[1490], J.Get(l_401, N.sag0, ref S[1489])));
_ = J.M(self, N.shape, ref S[1492], l_401, true);
} } }
{ Arr t109 = J.It(J.Get(self, N.cargo, ref S[1493])); for (int it109 = 0; it109 < t109.n; it109++) { Val c_402 = t109.a[it109];
{ if (!J.T(J.Get(c_402, N.done, ref S[1494]))) { _ = J.Set(c_402, N.u, ref S[1495], 0d);
_ = J.Set(c_402, N.v, ref S[1496], 0d);
_ = J.M(self, N.placeCargo, ref S[1497], c_402);
}
} } }
return default(Val);
}
public static Val Span_41_clear(Val self, Val p_403, Val r_404) { Val near_405(Val q_406, double d_407) => (J.T(out Val t110, q_406) ? (Val)((Lib.Hypot((J.Xn(p_403, ref S[1502]) - J.Xn(q_406, ref S[1503])), (J.Zn(p_403, ref S[1504]) - J.Zn(q_406, ref S[1505]))) < J.N(J.Add((Val)(d_407), r_404)))) : t110);
if ((((J.T(near_405(J.Get(self, N.mesa, ref S[1506]), ((J.Gn(J.Get(M_world.SP_110, N.mesa, ref S[1507]), N.r, ref S[1508]) * J.N(J.Get(J.Get(self, N.isl, ref S[1509]), N.S, ref S[1510]))) + 2d))) || J.T(near_405(J.Get(self, N.crag, ref S[1511]), 30d))) || J.T(near_405(J.M(self, N.Lp, ref S[1512], J.X(J.Get(M_world.SP_110, N.heart, ref S[1513]), ref S[1514]), J.Z(J.Get(M_world.SP_110, N.heart, ref S[1515]), ref S[1516])), 6d))) || J.T(near_405(J.M(self, N.Lp, ref S[1517], J.X(J.Get(M_world.SP_110, N.post, ref S[1518]), ref S[1519]), J.Z(J.Get(M_world.SP_110, N.post, ref S[1520]), ref S[1521])), 30d)))) { return (Val)(true);
}
{ Arr t111 = J.It(J.Get(self, N.towers, ref S[1522])); for (int it111 = 0; it111 < t111.n; it111++) { Val t_408 = t111.a[it111];
{ if (J.T(near_405(J.Get(t_408, N.@base, ref S[1523]), 3.5d))) { return (Val)(true);
}
} } }
{ Arr t112 = J.It(J.Get(self, N.lines, ref S[1524])); for (int it112 = 0; it112 < t112.n; it112++) { Val l_409 = t112.a[it112];
{ Val a_410 = J.Get(J.Get(l_409, N.a, ref S[1525]), N.@base, ref S[1526]);
Val b_411 = J.Get(J.Get(l_409, N.b, ref S[1527]), N.@base, ref S[1528]);
double dx_412 = (J.Xn(b_411, ref S[1529]) - J.Xn(a_410, ref S[1530]));
double dz_413 = (J.Zn(b_411, ref S[1531]) - J.Zn(a_410, ref S[1532]));
double L2_414 = (J.T(out double t113, ((dx_412 * dx_412) + (dz_413 * dz_413))) ? t113 : 1d);
double k_415 = Lib.Max(0d, Lib.Min(1d, ((((J.Xn(p_403, ref S[1533]) - J.Xn(a_410, ref S[1534])) * dx_412) + ((J.Zn(p_403, ref S[1535]) - J.Zn(a_410, ref S[1536])) * dz_413)) / L2_414)));
if ((Lib.Hypot(((J.Xn(p_403, ref S[1541]) - J.Xn(a_410, ref S[1542])) - (dx_412 * k_415)), ((J.Zn(p_403, ref S[1543]) - J.Zn(a_410, ref S[1544])) - (dz_413 * k_415))) < J.N(J.Add((Val)(2.5d), r_404)))) { return (Val)(true);
}
} } }
return (Val)((Lib.Hypot((J.Xn(p_403, ref S[1553]) - J.Gn(J.Get(self, N.isl, ref S[1554]), N.cx, ref S[1555])), (J.Zn(p_403, ref S[1556]) - J.N(J.Add(J.Get(J.Get(self, N.isl, ref S[1557]), N.cz, ref S[1558]), (Val)((38d * J.N(J.Get(J.Get(self, N.isl, ref S[1559]), N.S, ref S[1560])))))))) < J.N(J.Add((Val)(12d), r_404))));
}
public static Val Span_41_placeCargo(Val self, Val c_416) { Val q_417 = J.M(self, N.at, ref S[1561], J.Get(c_416, N.l, ref S[1562]), J.Get(c_416, N.u, ref S[1563]), (Val)new Three.Vector3());
if (J.T(J.Get(c_416, N.done, ref S[1564]))) { Val e_418 = J.Get(J.Get(J.Get(c_416, N.l, ref S[1565]), N.b, ref S[1566]), N.@base, ref S[1567]);
_ = J.M(J.Get(J.Get(c_416, N.mesh, ref S[1568]), N.position, ref S[1569]), N.set, ref S[1570], (J.Xn(e_418, ref S[1571]) + 0.9d), (J.Yn(e_418, ref S[1572]) + 0.3d), (J.Zn(e_418, ref S[1573]) + 0.9d));
_ = J.M(J.Get(J.Get(c_416, N.mesh, ref S[1574]), N.rotation, ref S[1575]), N.set, ref S[1576], 0d, 0.6d, 0d);
} else { _ = J.M(J.Get(J.Get(c_416, N.mesh, ref S[1577]), N.position, ref S[1578]), N.set, ref S[1579], J.X(q_417, ref S[1580]), (J.Yn(q_417, ref S[1581]) - 0.75d), J.Z(q_417, ref S[1582]));
_ = J.Set(J.Get(J.Get(c_416, N.mesh, ref S[1597]), N.rotation, ref S[1598]), N.y, ref S[1599], Lib.Atan2((J.Xn(J.Get(J.Get(c_416, N.l, ref S[1585]), N.B, ref S[1586]), ref S[1587]) - J.Xn(J.Get(J.Get(c_416, N.l, ref S[1588]), N.A, ref S[1589]), ref S[1590])), (J.Zn(J.Get(J.Get(c_416, N.l, ref S[1591]), N.B, ref S[1592]), ref S[1593]) - J.Zn(J.Get(J.Get(c_416, N.l, ref S[1594]), N.A, ref S[1595]), ref S[1596]))));
}
return default(Val);
}
public static Val Span_41_update(Val self, Val dt_419) { Val p_423 = default(Val);
Val G_420 = J.Get(self, N.G, ref S[1600]);
_ = J.Set(self, N.t, ref S[1602], J.Add(J.Get(self, N.t, ref S[1601]), dt_419));
_ = J.M(J.Get(self, N.heart, ref S[1603]), N.update, ref S[1604], dt_419, G_420);
{ Arr t115 = J.It(J.Get(self, N.lamps, ref S[1605])); for (int it115 = 0; it115 < t115.n; it115++) { Val l_425 = t115.a[it115];
{ if (J.Is1(out Val t116, J.Get(l_425, N.lamp, ref S[1606])) && J.NN(out Val t117, J.Get(t116, N.update, ref S[1607]))) { _ = J.CS(t117, t116, dt_419, G_420); }
} } }
if (!J.T(J.M(self, N.here, ref S[1608]))) { if (J.T(J.Get(self, N.cur, ref S[1609]))) { _ = J.M(self, N.letGo, ref S[1610], false);
}
return default(Val);
}
Val S_421 = J.Get(J.Get(G_420, N.state, ref S[1611]), N.span, ref S[1612]);
Val pl_422 = J.Get(G_420, N.player, ref S[1613]);
p_423 = J.Get(pl_422, N.pos, ref S[1614]);
{ Arr t118 = J.It(J.Get(self, N.towers, ref S[1615])); for (int it118 = 0; it118 < t118.n; it118++) { Val t_426 = t118.a[it118];
{ if ((Math.Abs((J.N(J.Get(t_426, N.want, ref S[1618])) - J.Yn(t_426, ref S[1619]))) > 0.0001d)) { bool up_427 = (J.N(J.Get(t_426, N.want, ref S[1622])) > J.Yn(t_426, ref S[1623]));
double d_428 = (Lib.Min(Math.Abs((J.N(J.Get(t_426, N.want, ref S[1624])) - J.Yn(t_426, ref S[1625]))), ((up_427 ? RAISE_V_28 : SINK_V_29) * J.N(dt_419))) * (up_427 ? 1d : (-1d)));
_ = J.Set(t_426, N.y, ref S[1627], (J.Yn(t_426, ref S[1626]) + d_428));
if (J.T(J.Get(t_426, N.pf, ref S[1628]))) { _ = J.Set(J.Get(t_426, N.pf, ref S[1630]), N.vy, ref S[1631], (d_428 / J.N(dt_419)));
}
if ((Lib.Random() < (J.N(dt_419) * 14d))) { _ = M_fx.spawn_19(J.M(J.M(J.Get(t_426, N.@base, ref S[1632]), N.clone, ref S[1633]), N.setY, ref S[1634], (J.Yn(J.Get(t_426, N.@base, ref S[1635]), ref S[1636]) + 0.3d)), J.O(L33, ((Lib.Random() - 0.5d) * 3d), 1.5d, ((Lib.Random() - 0.5d) * 3d)), J.O(L34, 10129536d, 0.6d, 0.5d));
}
_ = J.M(self, N.placeTower, ref S[1637], t_426);
} else if (J.T(J.Get(t_426, N.pf, ref S[1638]))) { _ = J.Set(J.Get(t_426, N.pf, ref S[1640]), N.vy, ref S[1641], 0d);
}

if (J.T(J.Get(t_426, N.rune, ref S[1642]))) { _ = J.Set(J.Get(J.Get(t_426, N.rune, ref S[1646]), N.material, ref S[1647]), N.opacity, ref S[1648], (0.35d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1645])) * 3d)) * 0.15d)));
}
} } }
{ Arr t122 = J.It(J.Get(self, N.lines, ref S[1649])); for (int it122 = 0; it122 < t122.n; it122++) { Val l_429 = t122.a[it122];
{ _ = J.Set(l_429, N.cool, ref S[1651], (J.Gn(l_429, N.cool, ref S[1650]) - J.N(dt_419)));
if ((Math.Abs((J.N(J.Get(l_429, N.s, ref S[1654])) - J.Gn(l_429, N.sag, ref S[1655]))) > 0.0001d)) { _ = J.Set(l_429, N.s, ref S[1661], J.Add(J.Get(l_429, N.s, ref S[1656]), (Val)((Lib.Sign((J.Gn(l_429, N.sag, ref S[1657]) - J.N(J.Get(l_429, N.s, ref S[1658])))) * Lib.Min(Math.Abs((J.Gn(l_429, N.sag, ref S[1659]) - J.N(J.Get(l_429, N.s, ref S[1660])))), (SAG_V_35 * J.N(dt_419)))))));
}
_ = J.M(self, N.shape, ref S[1662], l_429);
} } }
{ Arr t123 = J.It(J.Get(self, N.cargo, ref S[1663])); for (int it123 = 0; it123 < t123.n; it123++) { Val c_430 = t123.a[it123];
{ if (J.T(J.Get(c_430, N.done, ref S[1664]))) { continue;
}
if (J.T(J.Get(c_430, N.moving, ref S[1665]))) { Val hit_431 = J.M(self, N.run, ref S[1666], c_430, dt_419);
if (J.Eq(hit_431, (Val)("b"))) { _ = J.Set(c_430, N.done, ref S[1667], true);
_ = J.SetK(J.Get(S_421, N.posy, ref S[1670]), J.Get(c_430, N.i, ref S[1669]), 1d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(J.Get(c_430, N.l, ref S[1671]), N.B, ref S[1672]), N.clone, ref S[1673]), J.O(L26, 30d, 16769184d, 5d, 0.7d, 0.45d));
_ = J.M(J.Get(G_420, N.ui, ref S[1674]), N.hint, ref S[1675], string.Concat("A parcel reaches its cottage (", J.S(J.Len(J.M(J.Get(S_421, N.posy, ref S[1676]), N.filter, ref S[1677], Lib.g_Boolean))), " of 3)."), 4d);
_ = J.M(G_420, N.save, ref S[1678]);
} else if (J.Eq(hit_431, (Val)("a"))) { _ = J.Set(c_430, N.v, ref S[1679], 0d);
_ = J.Set(c_430, N.moving, ref S[1680], false);
}

}
_ = J.M(self, N.placeCargo, ref S[1681], c_430);
} } }
if (((((!J.T(J.Get(self, N.cur, ref S[1682])) && !J.T(J.Get(pl_422, N.grounded, ref S[1683]))) && !J.T((J.NN(out Val t125, J.Get(G_420, N.ray, ref S[1684])) ? J.Get(t125, N.riding, ref S[1685]) : default(Val)))) && (J.N((J.T(out Val t127, J.Get(pl_422, N.airT, ref S[1687])) ? t127 : (Val)(0d))) > 0.1d)) && !(J.Gn(pl_422, N.cannonT, ref S[1689]) > 0d))) { Val H_432 = J.M(J.M(v3_37, N.set, ref S[1690], J.X(p_423, ref S[1691]), ((J.Yn(p_423, ref S[1692]) + HANDS_24) - 0.25d), J.Z(p_423, ref S[1693])), N.clone, ref S[1694]);
Val best_433 = Val.Null;
Val bd_434 = (Val)(GRAB_R_25);
Val bu_435 = (Val)(0d);
{ Arr t128 = J.It(J.Get(self, N.lines, ref S[1695])); for (int it128 = 0; it128 < t128.n; it128++) { Val l_436 = t128.a[it128];
{ if (((J.Gn(l_436, N.cool, ref S[1697]) > 0d) || J.T(J.Get(l_436, N.parcel, ref S[1698])))) { continue;
}
Val t129 = J.M(self, N.nearest, ref S[1699], l_436, H_432);
Val u_437 = J.Get(t129, N.u, ref S[1700]);
Val d_438 = J.Get(t129, N.d, ref S[1701]);
if (J.Lt(d_438, bd_434)) { _ = (bd_434 = d_438);
_ = (best_433 = l_436);
_ = (bu_435 = u_437);
}
} } }
if (J.T(best_433)) { _ = J.M(self, N.grab, ref S[1702], best_433, Lib.Min(0.995d, Lib.Max(0.005d, J.N(bu_435))));
}
}
Val near_424(Val q_439, double r_440, double dy_441) => (J.T(out Val t130, (J.T(out Val t131, q_439) ? (Val)((Lib.Hypot((J.Xn(p_423, ref S[1707]) - J.Xn(q_439, ref S[1708])), (J.Zn(p_423, ref S[1709]) - J.Zn(q_439, ref S[1710]))) < r_440)) : t131)) ? (Val)((Math.Abs((J.Yn(p_423, ref S[1713]) - J.Yn(q_439, ref S[1714]))) < dy_441)) : t130);
if (J.T(J.M(J.Get(self, N.towers, ref S[1715]), N.some, ref S[1716], J.F1((_64, t_442) => (J.T(out Val t132, (J.T(out Val t133, J.Get(t_442, N.raise, ref S[1717])) ? J.Get(t_442, N.pf, ref S[1718]) : t133)) ? near_424(J.Get(t_442, N.@base, ref S[1719]), 6d, 4d) : t132))))) { _ = J.M(G_420, N.hintOnce, ref S[1720], "span-tower", "A tower on a stone socket. Terra raises it a step; stand on its deck and it raises you too.", 10d);
}
if ((!J.T(J.At(J.Get(S_421, N.lamps, ref S[1721]), 0d)) && J.T(near_424(J.Get(J.Get(self, N.tE0, ref S[1722]), N.@base, ref S[1723]), 10d, 6d)))) { _ = J.M(G_420, N.hintOnce, ref S[1724], "span-east", "This line runs up to the mesa, so it would carry you down, not up. Make this end the high one.", 10d);
}
if ((!J.T(J.At(J.Get(S_421, N.lamps, ref S[1725]), 1d)) && J.T(near_424(J.Get(J.Get(self, N.tN, ref S[1726]), N.@base, ref S[1727]), 10d, 6d)))) { _ = J.M(G_420, N.hintOnce, ref S[1728], "span-north", "A hemp line out to the pylon rock, over a sea stack. You come to rest in a line's dip; water lets it sag.", 10d);
}
if ((!J.T(J.At(J.Get(S_421, N.lamps, ref S[1729]), 2d)) && J.T(near_424(J.Get(J.Get(self, N.tW, ref S[1730]), N.@base, ref S[1731]), 10d, 6d)))) { _ = J.M(G_420, N.hintOnce, ref S[1732], "span-west", "Its far end is open: arrive fast and it throws you on, out to the islet. Slack hemp runs slow.", 10d);
}
if ((J.T(J.M(J.Get(S_421, N.posy, ref S[1733]), N.some, ref S[1734], J.F1((_65, x_443) => (Val)(!J.T(x_443))))) && J.T(near_424(J.Get(self, N.postAt, ref S[1735]), 9d, 10d)))) { _ = J.M(G_420, N.hintOnce, ref S[1736], "span-posy", "Posy's parcels wait on their lines. A gust sends one along; the line must carry it all the way.", 9d);
}
return default(Val);
}
public static Val mulberry_42(double seed_444) { return Lib.Quick_dice(seed_444);
}
}
}

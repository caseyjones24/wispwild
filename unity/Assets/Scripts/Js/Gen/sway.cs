// Written by unity/tools/translate from src/sway.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_sway {
static readonly Site[] S = new Site[1757];
static readonly Lit L0 = new Lit(N.color);
static readonly Lit L1 = new Lit(N.side);
static readonly Lit L2 = new Lit(N.color, N.side);
static readonly Lit L3 = new Lit(N.crown);
static readonly Lit L4 = new Lit(N.pos, N.r);
static readonly Lit L5 = new Lit(N.step, N.max);
static readonly Lit L6 = new Lit(N.step);
static readonly Lit L7 = new Lit(N.step, N.min, N.basket);
static readonly Lit L8 = new Lit(N.step, N.snag);
static readonly Lit L9 = new Lit(N.crown, N.roots);
static readonly Lit L10 = new Lit(N.step, N.min, N.regrow);
static readonly Lit L11 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L12 = new Lit(N.i, N.pos, N.lamp);
static readonly Lit L13 = new Lit(N.step, N.min, N.max, N.plank, N.@fixed);
static readonly Lit L14 = new Lit(N.u);
static readonly Lit L15 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L16 = new Lit(N.key, N.A, N.L, N.Lc, N.L0, N.min, N.max, N.step, N.T, N.V, N.snag, N.basket, N.plank, N.@fixed, N.regrow, N.regT, N.cool, N.hangD, N.lit);
static readonly Lit L17 = new Lit(N.L, N.snag);
static readonly Lit L18 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.sway);
static readonly Lit L19 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L20 = new Lit(N.grounded, N.standingOn, N.launched, N.jumpsUsed, N.doubled, N.airDodges, N.airDodged, N.gustJumped, N.airT, N.coyote, N.jumpBuf, N.longJ);
static readonly Lit L21 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L22 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L23 = new Lit(N.x, N.y, N.z);
static readonly Lit L24 = new Lit(N.color, N.life, N.size);
public static double GRAV_21;
public static double GRAB_R_22;
public static double PUMP_23;
public static double REL_UP_24;
public static double REGRAB_T_25;
public static double MAXA_26;
public static double DAMP_27;
public static double DAMP_R_28;
public static double GUST_V_29;
public static double HANDS_30;
public static double LEN_V_31;
public static double ASSIST_32;
public static double DROP_B_33;
public static Val v3_34;
public static Val v4_35;
public static Val v5_36;
public static Val DOWN_37;
public static Val q4_38;
public static Val m4_39;
public static Val s3_40;
public static double LEAVES_41;
public static readonly Cls Sway_42 = new Cls("Sway");
static Arr kept267;
static Arr kept268;
static Arr kept269;
static Arr kept270;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; GRAV_21 = default(double); GRAB_R_22 = default(double); PUMP_23 = default(double); REL_UP_24 = default(double); REGRAB_T_25 = default(double); MAXA_26 = default(double); DAMP_27 = default(double); DAMP_R_28 = default(double); GUST_V_29 = default(double); HANDS_30 = default(double); LEN_V_31 = default(double); ASSIST_32 = default(double); DROP_B_33 = default(double); v3_34 = default(Val); v4_35 = default(Val); v5_36 = default(Val); DOWN_37 = default(Val); q4_38 = default(Val); m4_39 = default(Val); s3_40 = default(Val); LEAVES_41 = default(double); }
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
GRAV_21 = 30d;
GRAB_R_22 = 1.6d;
PUMP_23 = 9d;
REL_UP_24 = 4.5d;
REGRAB_T_25 = 0.6d;
MAXA_26 = 1.32d;
DAMP_27 = 0.45d;
DAMP_R_28 = 0.025d;
GUST_V_29 = 11.5d;
HANDS_30 = 1.85d;
LEN_V_31 = 7d;
ASSIST_32 = 0.5d;
DROP_B_33 = 1.35d;
v3_34 = (Val)new Three.Vector3();
v4_35 = (Val)new Three.Vector3();
v5_36 = (Val)new Three.Vector3();
DOWN_37 = (Val)new Three.Vector3(0d, (-1d), 0d);
q4_38 = (Val)new Three.Quaternion();
m4_39 = (Val)new Three.Matrix4();
s3_40 = (Val)new Three.Vector3(1d, 1d, 1d);
LEAVES_41 = 6d;
Sway_42.Setup(default(Val));
Sway_42.ctor = (Fn)J.F1(Sway_42_ctor).o;
Sway_42.Method(N.tree, J.F4(Sway_42_tree));
Sway_42.Method(N.limb, J.F4(Sway_42_limb));
Sway_42.Method(N.floorDisc, J.F3(Sway_42_floorDisc));
Sway_42.Method(N.thorns, J.F1(Sway_42_thorns));
Sway_42.Method(N.liana, J.F4(Sway_42_liana));
Sway_42.Method(N.reach, J.F1(Sway_42_reach));
Sway_42.Method(N.step, J.F2(Sway_42_step));
Sway_42.Method(N.place, J.F1(Sway_42_place));
Sway_42.Method(N.look, J.F1(Sway_42_look));
Sway_42.Method(N.leaves, J.F0(Sway_42_leaves));
Sway_42.Method(N.near, J.F3(Sway_42_near));
Sway_42.Method(N.hit, J.F3(Sway_42_hit));
Sway_42.Method(N.grab, J.F2(Sway_42_grab));
Sway_42.Method(N.letGo, J.F1(Sway_42_letGo));
Sway_42.Method(N.assist, J.F1(Sway_42_assist));
Sway_42.Method(N.swing, J.F3(Sway_42_swing));
Sway_42.Method(N.here, J.F0(Sway_42_here));
Sway_42.Method(N.burn, J.F1(Sway_42_burn));
Sway_42.Method(N.grow, J.F1(Sway_42_grow));
Sway_42.Method(N.fireAt, J.F2(Sway_42_fireAt));
Sway_42.Method(N.waterAt, J.F2(Sway_42_waterAt));
Sway_42.Method(N.gust, J.F2(Sway_42_gust));
Sway_42.Method(N.targets, J.F3(Sway_42_targets));
Sway_42.Method(N.solidHit, J.F1(Sway_42_solidHit));
Sway_42.Method(N.pound, J.F0(Sway_42_pound));
Sway_42.Method(N.interact, J.F0(Sway_42_interact));
Sway_42.Method(N.lights, J.F0(Sway_42_lights));
Sway_42.Method(N.lightLamp, J.F1(Sway_42_lightLamp));
Sway_42.Method(N.restore, J.F0(Sway_42_restore));
Sway_42.Method(N.reset, J.F0(Sway_42_reset));
Sway_42.Method(N.clear, J.F2(Sway_42_clear));
Sway_42.Method(N.pimLevel, J.F0(Sway_42_pimLevel));
Sway_42.Method(N.update, J.F1(Sway_42_update));
return default(Val);
}
public static Val Sway_42_ctor(Val self, Val G_44) { Val s_45 = default(Val);
Val Sc_49 = default(Val);
Val lv_53 = default(Val);
Val W_55 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_44);
s_45 = J.Get(G_44, N.scene, ref S[1]);
Val st_46 = J.Get(G_44, N.state, ref S[2]);
_ = J.Set(st_46, N.sway, ref S[4], (J.T(out Val t1, J.Get(st_46, N.sway, ref S[3])) ? t1 : (Val)J.O0()));
Val S_47 = J.Get(st_46, N.sway, ref S[5]);
_ = J.Set(S_47, N.lamps, ref S[7], (J.T(out Val t2, J.Get(S_47, N.lamps, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(self, N.t, ref S[8], 0d);
_ = J.Set(self, N.lamps, ref S[9], J.A());
_ = J.Set(self, N.lianas, ref S[10], J.A());
_ = J.Set(self, N.marks, ref S[11], J.A());
_ = J.Set(self, N.cur, ref S[12], Val.Null);
_ = J.Set(self, N.chain, ref S[13], 0d);
_ = J.Set(self, N.chainMax, ref S[14], 0d);
_ = J.Set(self, N.kingVines, ref S[15], J.A());
Val isl_48 = J.Set(self, N.isl, ref S[18], J.M(M_world.ISLANDS_128, N.find, ref S[16], J.F1((_2, i_61) => (Val)(J.Eq(J.Get(i_61, N.id, ref S[17]), (Val)("sway"))))));
Sc_49 = J.Get(isl_48, N.S, ref S[19]);
Val NI_50 = J.M(M_world.ISLANDS_128, N.find, ref S[20], J.F1((_3, i_62) => (Val)(J.Eq(J.Get(i_62, N.id, ref S[21]), (Val)("swayN")))));
Val WI_51 = J.M(M_world.ISLANDS_128, N.find, ref S[22], J.F1((_4, i_63) => (Val)(J.Eq(J.Get(i_63, N.id, ref S[23]), (Val)("swayW")))));
Val PI_52 = J.M(M_world.ISLANDS_128, N.find, ref S[24], J.F1((_5, i_64) => (Val)(J.Eq(J.Get(i_64, N.id, ref S[25]), (Val)("swayP")))));
lv_53 = J.Set(self, N.lv, ref S[30], J.F1((_6, o_65) => { _ = J.Set(J.Get(o_65, N.userData, ref S[27]), N.level, ref S[28], "sway");
_ = J.M(s_45, N.add, ref S[29], o_65);
return o_65;
}));
Val L_54(double c_66, Val p7_1) { Val o_67 = J.Def(p7_1) ? p7_1 : (Val)J.O0();
return M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, c_66).Put(N.flatShading, true).Spread(o_67))); }
_ = J.Set(self, N.barkM, ref S[31], L_54(5916210d, default(Val)));
_ = J.Set(self, N.darkM, ref S[32], L_54(3812898d, default(Val)));
_ = J.Set(self, N.leafM, ref S[33], L_54(4090426d, default(Val)));
_ = J.Set(self, N.leaf2M, ref S[34], L_54(5143098d, default(Val)));
_ = J.Set(self, N.woodM, ref S[35], L_54(8018490d, default(Val)));
_ = J.Set(self, N.crownMs, ref S[37], J.M(J.A(6265416d, 5015110d, 7775822d), N.map, ref S[36], J.F1((_8, c_68) => M_flora.leafMat_17(J.O(L0, c_68)))));
_ = J.Set(self, N.wickerM, ref S[38], L_54(10123850d, J.O(L1, Three.DoubleSide)));
_ = J.Set(self, N.vineM, ref S[39], L_54(4876846d, default(Val)));
_ = J.Set(self, N.thornM, ref S[40], L_54(4864554d, default(Val)));
_ = J.Set(self, N.knotM, ref S[41], L_54(5933626d, default(Val)));
_ = J.Set(self, N.burntM, ref S[42], L_54(2761240d, default(Val)));
_ = J.Set(self, N.freshM, ref S[43], L_54(9097306d, default(Val)));
W_55 = J.Set(self, N.W, ref S[50], J.F3((_9, dx_69, dz_70, p9_2) => { Val yRef_71 = J.Def(p9_2) ? p9_2 : (Val)((J.Yn(M_world.SWAY_53, ref S[44]) + 30d));
Val p_72 = (Val)new Three.Vector3(J.Add(J.X(M_world.SWAY_53, ref S[45]), dx_69), 0d, J.Add(J.Z(M_world.SWAY_53, ref S[46]), dz_70));
_ = J.Set(p_72, N.y, ref S[49], M_world.groundAt_145(J.Xn(p_72, ref S[47]), J.Zn(p_72, ref S[48]), J.N(yRef_71)));
return p_72;
}));
Val Lp_56 = J.Set(self, N.Lp, ref S[51], J.F2((_10, lx_73, lz_74) => J.C(W_55, (J.N(lx_73) * J.N(Sc_49)), (J.N(lz_74) * J.N(Sc_49)))));
Val edge_57(Val from_75, double dx_76, double dz_77, Val yRef_78) { Val last_79 = J.M(from_75, N.clone, ref S[52]);
{ double k_80 = 0d;
for (; (k_80 < 400d); k_80++) { { double x_81 = (J.Xn(from_75, ref S[53]) + ((dx_76 * k_80) * 0.5d));
double z_82 = (J.Zn(from_75, ref S[54]) + ((dz_77 * k_80) * 0.5d));
double y_83 = M_world.groundAt_145(x_81, z_82, J.N(yRef_78));
if (((y_83 == (-double.PositiveInfinity)) || (y_83 < (J.N(yRef_78) - 12d)))) { break;
}
_ = (last_79 = (Val)new Three.Vector3(x_81, y_83, z_82));
} } }
return last_79;
}
_ = J.Set(self, N.ropeGeo, ref S[55], (Val)new Three.CylinderGeometry(0.1d, 0.12d, 1d, 6d));
_ = J.M(J.Get(self, N.ropeGeo, ref S[56]), N.translate, ref S[57], 0d, (-0.5d), 0d);
_ = J.Set(self, N.knotGeo, ref S[58], (Val)new Three.DodecahedronGeometry(0.34d, 0d));
_ = J.Set(self, N.leafI, ref S[59], J.C(lv_53, (Val)new Three.InstancedMesh((Val)new Three.PlaneGeometry(0.42d, 0.24d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 5933626d, Three.DoubleSide))), (64d * LEAVES_41))));
_ = J.Set(J.Get(self, N.leafI, ref S[61]), N.count, ref S[62], 0d);
_ = J.Set(J.Get(self, N.leafI, ref S[64]), N.frustumCulled, ref S[65], false);
Val y0_58 = J.Set(self, N.y0, ref S[68], J.Add(J.Y(M_world.SWAY_53, ref S[66]), J.Get(M_world.SW_112, N.@base, ref S[67])));
{ Val c_84 = J.Set(self, N.ash, ref S[73], J.C(Lp_56, J.X(J.Get(M_world.SW_112, N.ash, ref S[69]), ref S[70]), J.Z(J.Get(M_world.SW_112, N.ash, ref S[71]), ref S[72])));
Val w_85 = (Val)new Three.Vector3((-1d), 0d, 0d);
_ = J.M(self, N.tree, ref S[74], c_84, 3.2d, 36d, J.O(L3, 34d));
Val deck_86 = J.Set(self, N.deck, ref S[79], J.M(J.M(J.M(c_84, N.clone, ref S[75]), N.addScaledVector, ref S[76], w_85, 11d), N.setY, ref S[77], (J.Yn(c_84, ref S[78]) + 8d)));
_ = J.M(self, N.limb, ref S[80], J.M(J.M(J.M(c_84, N.clone, ref S[81]), N.addScaledVector, ref S[82], w_85, 2d), N.setY, ref S[83], (J.Yn(deck_86, ref S[84]) - 0.6d)), J.M(J.M(J.M(deck_86, N.clone, ref S[85]), N.addScaledVector, ref S[86], w_85, (-2.5d)), N.setY, ref S[87], (J.Yn(deck_86, ref S[88]) - 0.6d)), 1.1d);
_ = J.M(self, N.floorDisc, ref S[89], deck_86, 3.6d);
_ = J.M(J.Get(self, N.marks, ref S[90]), N.push, ref S[91], J.O(L4, J.M(deck_86, N.clone, ref S[92]), 3.6d));
Val A1_87 = J.M(J.M(J.M(c_84, N.clone, ref S[93]), N.addScaledVector, ref S[94], w_85, 24d), N.setY, ref S[95], (J.Yn(c_84, ref S[96]) + 21d));
_ = J.M(self, N.limb, ref S[97], J.M(J.M(J.M(c_84, N.clone, ref S[98]), N.addScaledVector, ref S[99], w_85, 2d), N.setY, ref S[100], (J.Yn(c_84, ref S[101]) + 19.5d)), A1_87, 0.8d);
_ = J.Set(self, N.lianaE, ref S[103], J.M(self, N.liana, ref S[102], "E", A1_87, 12d, J.O(L5, 3d, 18d)));
Val A2_88 = J.M(J.M(J.M(c_84, N.clone, ref S[104]), N.addScaledVector, ref S[105], w_85, 18d), N.setY, ref S[106], (J.Yn(c_84, ref S[107]) + 26d));
_ = J.M(self, N.limb, ref S[108], J.M(J.M(J.M(c_84, N.clone, ref S[109]), N.addScaledVector, ref S[110], w_85, 2d), N.setY, ref S[111], (J.Yn(c_84, ref S[112]) + 25d)), A2_88, 0.7d);
_ = J.Set(self, N.lianaC, ref S[114], J.M(self, N.liana, ref S[113], "C", A2_88, 15d, J.O(L6, 3d)));
Val nest_89 = J.Set(self, N.nest, ref S[120], J.M(J.M(J.M(J.M(c_84, N.clone, ref S[115]), N.addScaledVector, ref S[116], w_85, 26d), N.add, ref S[117], (Val)new Three.Vector3(0d, 0d, (-5d))), N.setY, ref S[118], (J.Yn(c_84, ref S[119]) + 16d)));
_ = J.M(self, N.limb, ref S[121], J.M(J.M(J.M(c_84, N.clone, ref S[122]), N.add, ref S[123], (Val)new Three.Vector3((-2d), 0d, (-0.5d))), N.setY, ref S[124], (J.Yn(nest_89, ref S[125]) - 0.8d)), J.M(J.M(nest_89, N.clone, ref S[126]), N.setY, ref S[127], (J.Yn(nest_89, ref S[128]) - 0.5d)), 0.6d);
_ = J.M(self, N.floorDisc, ref S[129], nest_89, 2d, true);
_ = J.M(J.Get(self, N.marks, ref S[130]), N.push, ref S[131], J.O(L4, J.M(nest_89, N.clone, ref S[132]), 2d));
Val at_90 = J.M(J.M(nest_89, N.clone, ref S[133]), N.setY, ref S[134], (J.Yn(nest_89, ref S[135]) + 1.1d));
Val Q_91 = J.Get(G_44, N.quests, ref S[136]);
_ = J.SetK(J.Get(Q_91, N.blossoms, ref S[138]), "sway-nest", J.New((Val)M_quests.Blossom_17, "sway-nest", "sway", at_90, s_45));
_ = J.M(J.GetK(J.Get(Q_91, N.blossoms, ref S[139]), "sway-nest"), N.show, ref S[140], true);
_ = J.Set(Q_91, N.all, ref S[142], Lib.Object_values(J.Get(Q_91, N.blossoms, ref S[141])));
_ = J.Set(self, N.blossomAt, ref S[143], at_90);
}
{ Val e_92 = default(Val);
Val n_93 = default(Val);
e_92 = J.Set(self, N.eN, ref S[144], edge_57(J.C(W_55, 0d, 0d), 0d, (-1d), J.Add(y0_58, (Val)(3d))));
n_93 = (Val)new Three.Vector3(0d, 0d, (-1d));
Val base_94 = J.C(W_55, (J.Xn(e_92, ref S[145]) - J.Xn(M_world.SWAY_53, ref S[146])), ((J.Zn(e_92, ref S[147]) - J.Zn(M_world.SWAY_53, ref S[148])) + 7d));
_ = J.M(self, N.tree, ref S[149], base_94, 2.3d, 30d, J.O(L3, 26d));
Val near_95 = J.Add(J.Get(NI_50, N.cz, ref S[150]), (Val)((J.N(J.Get(NI_50, N.R, ref S[151])) * 0.95d)));
double gap_96 = Math.Abs((J.Zn(e_92, ref S[152]) - J.N(near_95)));
Val A_97(double k_98) => J.M(J.M(J.M(e_92, N.clone, ref S[153]), N.addScaledVector, ref S[154], n_93, k_98), N.setY, ref S[155], (J.Yn(e_92, ref S[156]) + 20d));
_ = J.M(self, N.limb, ref S[157], J.M(J.M(base_94, N.clone, ref S[158]), N.setY, ref S[159], (J.Yn(e_92, ref S[160]) + 19.4d)), A_97(Lib.Min(14d, (gap_96 - 2d))), 0.8d);
_ = J.Set(self, N.basket, ref S[162], J.M(self, N.liana, ref S[161], "B", A_97(3d), ((20d - DROP_B_33) + 0.6d), J.O(L7, 3d, 7.25d, true)));
_ = J.Set(self, N.lianaN, ref S[164], J.M(self, N.liana, ref S[163], "N", A_97(Lib.Min(10d, (gap_96 * 0.58d))), 9d, J.O(L6, 3d)));
_ = J.M(J.Get(self, N.marks, ref S[165]), N.push, ref S[166], J.O(L4, (Val)new Three.Vector3(J.Get(NI_50, N.cx, ref S[167]), J.Get(NI_50, N.cy, ref S[168]), J.Get(NI_50, N.cz, ref S[169])), (J.N(J.Get(NI_50, N.R, ref S[170])) * 0.8d)));
_ = J.Set(self, N.gapN, ref S[171], gap_96);
}
{ Val e_99 = default(Val);
Val t1_103 = default(Val);
Val t2_104 = default(Val);
Val arch_105 = default(Val);
e_99 = J.Set(self, N.eW, ref S[172], edge_57(J.C(W_55, 0d, 0d), (-1d), 0d, J.Add(y0_58, (Val)(3d))));
Val w_100 = (Val)new Three.Vector3((-1d), 0d, 0d);
double far_101 = (J.Gn(WI_51, N.cx, ref S[173]) + (J.N(J.Get(WI_51, N.R, ref S[174])) * 0.95d));
double gap_102 = Math.Abs((J.Xn(e_99, ref S[175]) - far_101));
t1_103 = J.C(W_55, ((J.Xn(e_99, ref S[176]) - J.Xn(M_world.SWAY_53, ref S[177])) + 10d), (J.Zn(e_99, ref S[178]) - J.Zn(M_world.SWAY_53, ref S[179])));
t2_104 = (Val)new Three.Vector3((J.Gn(WI_51, N.cx, ref S[180]) + (J.N(J.Get(WI_51, N.R, ref S[181])) * 0.45d)), 0d, J.Get(WI_51, N.cz, ref S[182]));
_ = J.Set(t2_104, N.y, ref S[186], M_world.groundAt_145(J.Xn(t2_104, ref S[183]), J.Zn(t2_104, ref S[184]), (J.Gn(WI_51, N.cy, ref S[185]) + 6d)));
_ = J.M(self, N.tree, ref S[187], t1_103, 2.6d, 30d, J.O(L3, 27d));
_ = J.M(self, N.tree, ref S[188], t2_104, 2.4d, 28d, J.O(L3, 25d));
arch_105 = J.F1((_13, k_115) => { double x_116 = (J.Xn(t1_103, ref S[189]) + ((J.Xn(t2_104, ref S[190]) - J.Xn(t1_103, ref S[191])) * J.N(k_115)));
return (Val)new Three.Vector3(x_116, ((J.Yn(e_99, ref S[192]) + 22d) + (4d * Lib.Sin((Math.PI * J.N(k_115))))), J.Z(e_99, ref S[193]));
});
_ = J.Set(self, N.arch, ref S[194], arch_105);
Val pts_106 = J.A();
{ double k_117 = 0d;
for (; (k_117 <= 16d); k_117++) { { _ = J.M(pts_106, N.push, ref S[195], J.C(arch_105, (k_117 / 16d)));
} } }
Val curve_107 = (Val)new Three.CatmullRomCurve3(pts_106);
{ Arr t7 = (kept267 ??= J.It(J.A(J.A(0.9d, 0d), J.A(0.55d, 0.9d), J.A(0.5d, (-0.8d))))); for (int it7 = 0; it7 < t7.n; it7++) { Val rr_118 = J.At(t7.a[it7], 0d);
Val off_119 = J.At(t7.a[it7], 1d);
{ Val m_120 = J.C(lv_53, (Val)new Three.Mesh((Val)new Three.TubeGeometry(curve_107, 40d, rr_118, 7d), J.Get(self, N.barkM, ref S[196])));
_ = J.Set(J.Get(m_120, N.position, ref S[198]), N.z, ref S[199], off_119);
_ = J.Set(m_120, N.castShadow, ref S[200], true);
} } }
double kAt_108(double dx_121) => (((J.Xn(e_99, ref S[201]) - dx_121) - J.Xn(t1_103, ref S[202])) / (J.Xn(t2_104, ref S[203]) - J.Xn(t1_103, ref S[204])));
Val anchor_109(double dx_122) { Val a_123 = J.C(arch_105, kAt_108(dx_122));
_ = J.Set(a_123, N.y, ref S[206], (J.Yn(a_123, ref S[205]) - 0.8d));
return a_123;
}
Val snag_110 = J.M(J.M(J.M(e_99, N.clone, ref S[207]), N.addScaledVector, ref S[208], w_100, (-1.2d)), N.setY, ref S[209], (J.Yn(e_99, ref S[210]) + 0.6d));
Val A1_111 = anchor_109(4d);
double d1_112 = J.N(J.M(A1_111, N.distanceTo, ref S[211], snag_110));
double L1_113 = ((J.Yn(A1_111, ref S[212]) - (J.Yn(e_99, ref S[213]) + 3d)) + 4d);
_ = J.M(self, N.thorns, ref S[214], snag_110);
_ = J.Set(self, N.lianaW1, ref S[216], J.M(self, N.liana, ref S[215], "W1", A1_111, Lib.Max(L1_113, (d1_112 + 0.05d)), J.O(L8, 4d, snag_110)));
_ = J.Set(self, N.lianaW2, ref S[220], J.M(self, N.liana, ref S[217], "W2", anchor_109((gap_102 * 0.45d)), (J.Yn(anchor_109((gap_102 * 0.45d)), ref S[218]) - (J.Yn(e_99, ref S[219]) + 15d)), J.O(L5, 4d, 22d)));
Val A3_114 = anchor_109((gap_102 * 0.8d));
_ = J.Set(self, N.lianaW3, ref S[224], J.M(self, N.liana, ref S[221], "W3", A3_114, (J.Yn(A3_114, ref S[222]) - (J.Yn(e_99, ref S[223]) + 4d)), J.O(L6, 3d)));
_ = J.M(J.Get(self, N.marks, ref S[225]), N.push, ref S[226], J.O(L4, (Val)new Three.Vector3(J.Get(WI_51, N.cx, ref S[227]), J.Get(WI_51, N.cy, ref S[228]), J.Get(WI_51, N.cz, ref S[229])), (J.N(J.Get(WI_51, N.R, ref S[230])) * 0.8d)));
_ = J.Set(self, N.gapW, ref S[231], gap_102);
}
{ Val c_124 = J.Set(self, N.kingAt, ref S[236], J.C(Lp_56, J.X(J.Get(M_world.SW_112, N.guard, ref S[232]), ref S[233]), J.Z(J.Get(M_world.SW_112, N.guard, ref S[234]), ref S[235])));
_ = J.M(self, N.tree, ref S[237], c_124, 3d, 32d, J.O(L9, 28d, 7d));
{ double k_125 = 0d;
for (; (k_125 < 4d); k_125++) { { double a_126 = ((Math.PI / 4d) + ((k_125 * Math.PI) / 2d));
Val A_127 = J.M(J.M(c_124, N.clone, ref S[238]), N.add, ref S[239], (Val)new Three.Vector3((Lib.Cos(a_126) * 9d), 17d, (Lib.Sin(a_126) * 9d)));
_ = J.M(self, N.limb, ref S[240], J.M(J.M(c_124, N.clone, ref S[241]), N.add, ref S[242], (Val)new Three.Vector3((Lib.Cos(a_126) * 2.4d), 16.4d, (Lib.Sin(a_126) * 2.4d))), J.M(J.M(A_127, N.clone, ref S[243]), N.setY, ref S[244], (J.Yn(A_127, ref S[245]) + 0.3d)), 0.6d);
_ = J.M(J.Get(self, N.kingVines, ref S[246]), N.push, ref S[247], J.M(self, N.liana, ref S[248], ("K" + J.S(k_125)), A_127, 13d, J.O(L10, 6d, 4d, 8d)));
} } }
}
Val lantern_59(double i_128, Val p_129) { Val g_130 = J.C(lv_53, (Val)new Three.Group());
_ = J.M(J.Get(g_130, N.position, ref S[249]), N.copy, ref S[250], p_129);
Val post_131 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.22d, 0.3d, 3.2d, 7d), J.Get(self, N.woodM, ref S[251]));
_ = J.Set(J.Get(post_131, N.position, ref S[253]), N.y, ref S[254], 1.6d);
_ = J.Set(post_131, N.castShadow, ref S[255], true);
_ = J.M(g_130, N.add, ref S[256], post_131);
Val roof_132 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(1.1d, 0.8d, 6d), J.Get(self, N.darkM, ref S[257]));
_ = J.Set(J.Get(roof_132, N.position, ref S[259]), N.y, ref S[260], 4.6d);
_ = J.M(g_130, N.add, ref S[261], roof_132);
{ Arr t11 = (kept268 ??= J.It(J.A(0d, 1d, 2d))); for (int it11 = 0; it11 < t11.n; it11++) { Val k_134 = t11.a[it11];
{ double a_135 = (J.N(k_134) * 2.094d);
Val r_136 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.05d, 0.05d, 1.3d, 4d), J.Get(self, N.woodM, ref S[262]));
_ = J.M(J.Get(r_136, N.position, ref S[263]), N.set, ref S[264], (Lib.Cos(a_135) * 0.55d), 3.85d, (Lib.Sin(a_135) * 0.55d));
_ = J.M(g_130, N.add, ref S[265], r_136);
} } }
_ = J.M(M_world.colliders_155, N.push, ref S[266], J.O(L11, J.X(p_129, ref S[267]), J.Z(p_129, ref S[268]), 0.5d, (J.Yn(p_129, ref S[269]) + 3.3d)));
Val b_133 = J.New((Val)M_entities.Brazier_53, ("sway" + J.S(i_128)), J.M(J.M(p_129, N.clone, ref S[270]), N.setY, ref S[271], (J.Yn(p_129, ref S[272]) + 3.3d)), s_45);
_ = J.Set(J.Get(J.Get(b_133, N.obj, ref S[275]), N.userData, ref S[276]), N.level, ref S[277], "sway");
_ = J.SetK(J.Get(self, N.lamps, ref S[282]), i_128, J.O(L12, i_128, J.M(J.M(p_129, N.clone, ref S[279]), N.setY, ref S[280], (J.Yn(p_129, ref S[281]) + 3.3d)), b_133));
return default(Val);
}
_ = lantern_59(0d, J.M(J.M(J.Get(self, N.deck, ref S[283]), N.clone, ref S[284]), N.add, ref S[285], (Val)new Three.Vector3((-0.8d), 0d, 1.2d)));
{ Val p_137 = (Val)new Three.Vector3(J.Get(NI_50, N.cx, ref S[286]), 0d, (J.N(J.Get(NI_50, N.cz, ref S[287])) - 1.5d));
_ = J.Set(p_137, N.y, ref S[291], M_world.groundAt_145(J.Xn(p_137, ref S[288]), J.Zn(p_137, ref S[289]), (J.Gn(NI_50, N.cy, ref S[290]) + 6d)));
_ = lantern_59(1d, p_137);
}
{ Val p_138 = (Val)new Three.Vector3((J.Gn(WI_51, N.cx, ref S[292]) - 2.5d), 0d, J.Add(J.Get(WI_51, N.cz, ref S[293]), (Val)(2d)));
_ = J.Set(p_138, N.y, ref S[297], M_world.groundAt_145(J.Xn(p_138, ref S[294]), J.Zn(p_138, ref S[295]), (J.Gn(WI_51, N.cy, ref S[296]) + 6d)));
_ = lantern_59(2d, p_138);
}
{ Val e1_141 = default(Val);
double deckY_143 = default(double);
double len_144 = default(double);
Val u_145 = default(Val);
Val pc_139 = (Val)new Three.Vector3(J.Get(PI_52, N.cx, ref S[298]), J.Get(PI_52, N.cy, ref S[299]), J.Get(PI_52, N.cz, ref S[300]));
Val dir_140 = J.M((Val)new Three.Vector3((J.Gn(isl_48, N.cx, ref S[301]) - J.Xn(pc_139, ref S[302])), 0d, (J.N(J.Get(isl_48, N.cz, ref S[303])) - J.Zn(pc_139, ref S[304]))), N.normalize, ref S[305]);
e1_141 = edge_57(J.C(W_55, ((J.Xn(pc_139, ref S[306]) - J.Xn(M_world.SWAY_53, ref S[307])) + (J.Xn(dir_140, ref S[308]) * 40d)), ((J.Zn(pc_139, ref S[309]) - J.Zn(M_world.SWAY_53, ref S[310])) + (J.Zn(dir_140, ref S[311]) * 40d))), (-J.Xn(dir_140, ref S[312])), (-J.Zn(dir_140, ref S[313])), J.Add(y0_58, (Val)(3d)));
Val e2_142 = edge_57(J.M(J.M(pc_139, N.clone, ref S[314]), N.setY, ref S[315], M_world.groundAt_145(J.Xn(pc_139, ref S[316]), J.Zn(pc_139, ref S[317]), (J.Gn(PI_52, N.cy, ref S[318]) + 6d))), J.Xn(dir_140, ref S[319]), J.Zn(dir_140, ref S[320]), (Val)((J.Gn(PI_52, N.cy, ref S[321]) + 3d)));
deckY_143 = J.N(J.Set(self, N.pimY, ref S[323], J.Y(e1_141, ref S[322])));
len_144 = Lib.Hypot((J.Xn(e2_142, ref S[324]) - J.Xn(e1_141, ref S[325])), (J.Zn(e2_142, ref S[326]) - J.Zn(e1_141, ref S[327])));
u_145 = J.M((Val)new Three.Vector3((J.Xn(e2_142, ref S[328]) - J.Xn(e1_141, ref S[329])), 0d, (J.Zn(e2_142, ref S[330]) - J.Zn(e1_141, ref S[331]))), N.normalize, ref S[332]);
Val side_146 = (Val)new Three.Vector3((-J.Zn(u_145, ref S[333])), 0d, J.X(u_145, ref S[334]));
{ Arr t14 = J.It(J.A(J.A(e1_141, (-1d)), J.A(e2_142, 1d))); for (int it14 = 0; it14 < t14.n; it14++) { Val p_149 = J.At(t14.a[it14], 0d);
Val k_150 = J.At(t14.a[it14], 1d);
{ { Arr t15 = (kept269 ??= J.It(J.A((-1d), 1d))); for (int it15 = 0; it15 < t15.n; it15++) { Val sd_151 = t15.a[it15];
{ Val q_152 = J.M(J.M(J.M(p_149, N.clone, ref S[335]), N.addScaledVector, ref S[336], u_145, (J.N(k_150) * 0.8d)), N.addScaledVector, ref S[337], side_146, (J.N(sd_151) * 1.6d));
_ = J.Set(q_152, N.y, ref S[341], M_world.groundAt_145(J.Xn(q_152, ref S[338]), J.Zn(q_152, ref S[339]), (J.Yn(q_152, ref S[340]) + 4d)));
Val post_153 = J.C(lv_53, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.2d, 0.26d, 6.6d, 6d), J.Get(self, N.woodM, ref S[342])));
_ = J.M(J.M(J.Get(post_153, N.position, ref S[343]), N.copy, ref S[344], q_152), N.setY, ref S[345], (J.Yn(q_152, ref S[346]) + 3.3d));
_ = J.Set(post_153, N.castShadow, ref S[347], true);
_ = J.M(M_world.colliders_155, N.push, ref S[348], J.O(L11, J.X(q_152, ref S[349]), J.Z(q_152, ref S[350]), 0.35d, (J.Yn(q_152, ref S[351]) + 6.6d)));
} } }
} } }
Val beamA_147 = J.M(J.M(J.M(e1_141, N.clone, ref S[352]), N.addScaledVector, ref S[353], u_145, (-0.8d)), N.setY, ref S[354], (deckY_143 + 6d));
Val beamB_148 = J.M(J.M(J.M(e2_142, N.clone, ref S[355]), N.addScaledVector, ref S[356], u_145, 0.8d), N.setY, ref S[357], (deckY_143 + 6d));
_ = J.M(self, N.limb, ref S[358], beamA_147, beamB_148, 0.22d, J.Get(self, N.woodM, ref S[359]));
_ = J.Set(self, N.planks, ref S[365], J.M(J.A(1d, (-1d), (-2d)), N.map, ref S[360], J.F2((_17, off_154, i_155) => { Val at_156 = J.M(J.M(J.M(e1_141, N.clone, ref S[361]), N.addScaledVector, ref S[362], u_145, ((len_144 * J.N(J.Add(i_155, (Val)(1d)))) / 4d)), N.setY, ref S[363], (deckY_143 + 6d));
return J.M(self, N.liana, ref S[364], ("P" + J.S(i_155)), at_156, (5.65d - J.N(off_154)), J.O(L13, 1d, 3.65d, 9.65d, J.O(L14, u_145), true));
})));
_ = J.Set(self, N.pimHut, ref S[366], pc_139);
{ Val h_157 = J.C(lv_53, (Val)new Three.Group());
_ = J.M(J.M(J.Get(h_157, N.position, ref S[367]), N.copy, ref S[368], pc_139), N.setY, ref S[369], M_world.groundAt_145(J.Xn(pc_139, ref S[370]), J.Zn(pc_139, ref S[371]), (J.Gn(PI_52, N.cy, ref S[372]) + 6d)));
Val box_158 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(3.2d, 2.4d, 2.8d), J.Get(self, N.woodM, ref S[373]));
_ = J.Set(J.Get(box_158, N.position, ref S[375]), N.y, ref S[376], 1.2d);
_ = J.Set(box_158, N.castShadow, ref S[377], true);
_ = J.M(h_157, N.add, ref S[378], box_158);
Val roof_159 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(2.8d, 1.8d, 4d), J.Get(self, N.leafM, ref S[379]));
_ = J.Set(J.Get(roof_159, N.position, ref S[381]), N.y, ref S[382], 3.3d);
_ = J.Set(J.Get(roof_159, N.rotation, ref S[384]), N.y, ref S[385], (Math.PI / 4d));
_ = J.M(h_157, N.add, ref S[386], roof_159);
_ = J.M(h_157, N.lookAt, ref S[387], J.X(e2_142, ref S[388]), J.Y(J.Get(h_157, N.position, ref S[389]), ref S[390]), J.Z(e2_142, ref S[391]));
_ = J.M(M_world.colliders_155, N.push, ref S[392], J.O(L11, J.X(pc_139, ref S[393]), J.Z(pc_139, ref S[394]), 2d, (J.Yn(J.Get(h_157, N.position, ref S[395]), ref S[396]) + 2.4d)));
}
}
{ Val R_160 = mulberry_43(4191d);
_ = J.Set(self, N.trees, ref S[397], 0d);
{ double k_161 = 0d;
for (; ((k_161 < 60d) && (J.N(J.Get(self, N.trees, ref S[399])) < 26d)); k_161++) { { double a_162 = (J.N(J.C(R_160)) * 6.283d);
double d_163 = ((10d + (J.N(J.C(R_160)) * 30d)) * J.N(Sc_49));
Val p_164 = (Val)new Three.Vector3((J.Gn(isl_48, N.cx, ref S[400]) + (Lib.Cos(a_162) * d_163)), 0d, J.Add(J.Get(isl_48, N.cz, ref S[401]), (Val)((Lib.Sin(a_162) * d_163))));
_ = J.Set(p_164, N.y, ref S[405], M_world.groundAt_145(J.Xn(p_164, ref S[402]), J.Zn(p_164, ref S[403]), (J.Yn(M_world.SWAY_53, ref S[404]) + 30d)));
if (((J.Yn(p_164, ref S[406]) == (-double.PositiveInfinity)) || J.T(J.M(self, N.clear, ref S[407], p_164, 7d)))) { continue;
}
double r_165 = (1.4d + (J.N(J.C(R_160)) * 1.2d));
double H_166 = (20d + (J.N(J.C(R_160)) * 10d));
_ = J.M(self, N.tree, ref S[408], p_164, r_165, H_166, J.O(L3, ((H_166 - 2d) - (J.N(J.C(R_160)) * 3d))));
_ = J.Set(self, N.trees, ref S[410], J.Add((J.T(out Val t19, J.Get(self, N.trees, ref S[409])) ? t19 : (Val)(0d)), (Val)(1d)));
if ((J.N(J.C(R_160)) < 0.45d)) { double b_167 = (J.N(J.C(R_160)) * 6.283d);
Val A_168 = J.M(J.M(p_164, N.clone, ref S[411]), N.add, ref S[412], (Val)new Three.Vector3((Lib.Cos(b_167) * (6d + (J.N(J.C(R_160)) * 3d))), (H_166 * 0.55d), (Lib.Sin(b_167) * (6d + (J.N(J.C(R_160)) * 3d)))));
if (J.T(J.M(self, N.clear, ref S[413], J.M(J.M(A_168, N.clone, ref S[414]), N.setY, ref S[415], J.Y(p_164, ref S[416])), 3d))) { continue;
}
_ = J.M(self, N.limb, ref S[417], J.M(J.M(p_164, N.clone, ref S[418]), N.add, ref S[419], (Val)new Three.Vector3(((Lib.Cos(b_167) * r_165) * 0.8d), ((J.Yn(A_168, ref S[420]) - J.Yn(p_164, ref S[421])) - 0.5d), ((Lib.Sin(b_167) * r_165) * 0.8d))), J.M(J.M(A_168, N.clone, ref S[422]), N.setY, ref S[423], (J.Yn(A_168, ref S[424]) + 0.3d)), 0.45d);
_ = J.M(self, N.liana, ref S[425], ("F" + J.S(k_161)), A_168, ((J.Yn(A_168, ref S[426]) - J.Yn(p_164, ref S[427])) - 3d), J.O(L6, 3d));
}
} } }
{ double k_169 = 0d;
for (; (k_169 < 70d); k_169++) { { double a_170 = (J.N(J.C(R_160)) * 6.283d);
double d_171 = ((6d + (J.N(J.C(R_160)) * 34d)) * J.N(Sc_49));
Val p_172 = (Val)new Three.Vector3((J.Gn(isl_48, N.cx, ref S[428]) + (Lib.Cos(a_170) * d_171)), 0d, J.Add(J.Get(isl_48, N.cz, ref S[429]), (Val)((Lib.Sin(a_170) * d_171))));
_ = J.Set(p_172, N.y, ref S[433], M_world.groundAt_145(J.Xn(p_172, ref S[430]), J.Zn(p_172, ref S[431]), (J.Yn(M_world.SWAY_53, ref S[432]) + 30d)));
if (((J.Yn(p_172, ref S[434]) == (-double.PositiveInfinity)) || J.T(J.M(self, N.clear, ref S[435], p_172, 2.5d)))) { continue;
}
if (((k_169 % 5d) == 0d)) { Val m_173 = J.C(lv_53, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.5d, 0.6d, (4d + (J.N(J.C(R_160)) * 3d)), 7d), J.Get(self, N.barkM, ref S[436])));
_ = J.M(J.M(J.Get(m_173, N.position, ref S[437]), N.copy, ref S[438], p_172), N.setY, ref S[439], (J.Yn(p_172, ref S[440]) + 0.45d));
_ = J.M(J.Get(m_173, N.rotation, ref S[441]), N.set, ref S[442], 0d, (J.N(J.C(R_160)) * 6d), (Math.PI / 2d));
_ = J.Set(m_173, N.castShadow, ref S[443], true);
} else { Val g_174 = J.C(lv_53, (Val)new Three.Group());
_ = J.M(J.Get(g_174, N.position, ref S[444]), N.copy, ref S[445], p_172);
_ = J.Set(J.Get(g_174, N.rotation, ref S[447]), N.y, ref S[448], (J.N(J.C(R_160)) * 6d));
double n_175 = (5d + Math.Floor((J.N(J.C(R_160)) * 3d)));
{ double j_176 = 0d;
for (; (j_176 < n_175); j_176++) { { Val f_177 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.28d, (1.6d + (J.N(J.C(R_160)) * 0.8d)), 3d), (J.T((j_176 % 2d)) ? J.Get(self, N.leafM, ref S[449]) : J.Get(self, N.leaf2M, ref S[450])));
double b_178 = ((j_176 / n_175) * 6.283d);
_ = J.M(J.Get(f_177, N.position, ref S[451]), N.set, ref S[452], (Lib.Cos(b_178) * 0.45d), 0.6d, (Lib.Sin(b_178) * 0.45d));
_ = J.M(J.Get(f_177, N.rotation, ref S[453]), N.set, ref S[454], (Lib.Cos(b_178) * 0.9d), 0d, ((-Lib.Sin(b_178)) * 0.9d));
_ = J.Set(J.Get(f_177, N.scale, ref S[456]), N.z, ref S[457], 0.4d);
_ = J.M(g_174, N.add, ref S[458], f_177);
} } }
}
} } }
}
{ Val hp_179 = J.C(Lp_56, J.X(J.Get(M_world.SW_112, N.heart, ref S[459]), ref S[460]), J.Z(J.Get(M_world.SW_112, N.heart, ref S[461]), ref S[462]));
_ = J.Set(self, N.heart, ref S[463], J.New((Val)M_entities.Heart_92, hp_179, s_45, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[464]), N.mat, ref S[465]), N.color, ref S[466]), N.setHex, ref S[467], 9097338d);
}
Val foes_60 = J.M(J.A(J.A((-4d), 6d, 0d), J.A(10d, (-20d), 1d), J.A((-30d), 10d, 0d), J.A(20d, 26d, 1d), J.A((-8d), (-34d), 0d), J.A(34d, 12d, 0d)), N.map, ref S[468], J.F1((_18, p18_0) => { Val x_180 = J.At(p18_0, 0d);
Val z_181 = J.At(p18_0, 1d);
Val k_182 = J.At(p18_0, 2d);
Val g_183 = (J.T(k_182) ? J.New((Val)M_entities.Gloomwing_85, M_world.P_148((Val)("sway"), J.N(x_180), J.N(z_181), 3d), s_45, "sway") : J.New((Val)M_entities.Gloomling_73, M_world.P_148((Val)("sway"), J.N(x_180), J.N(z_181), 0d), s_45, "sway"));
_ = J.Set(J.Get(J.Get(g_183, N.obj, ref S[471]), N.userData, ref S[472]), N.level, ref S[473], "sway");
return g_183;
}));
_ = J.MN(J.Get(G_44, N.gloomlings, ref S[474]), N.push, ref S[475], J.A0().AddAll(foes_60));
_ = J.Set(self, N.foes, ref S[476], foes_60);
{ Arr t23 = J.It(J.Get(self, N.lianas, ref S[477])); for (int it23 = 0; it23 < t23.n; it23++) { Val l_184 = t23.a[it23];
{ _ = J.M(self, N.look, ref S[478], l_184);
} } }
return default(Val);
}
public static Val Sway_42_tree(Val self, Val p_185, Val r_186, Val H_187, Val p19_3) { Val o_188 = J.Def(p19_3) ? p19_3 : (Val)J.O0();
Val g_189 = J.M(self, N.lv, ref S[479], (Val)new Three.Group());
_ = J.M(J.Get(g_189, N.position, ref S[480]), N.copy, ref S[481], p_185);
Val trunk_190 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((J.N(r_186) * 0.62d), r_186, H_187, 10d), J.Get(self, N.barkM, ref S[482]));
_ = J.Set(J.Get(trunk_190, N.position, ref S[484]), N.y, ref S[485], (J.N(H_187) / 2d));
_ = J.Set(trunk_190, N.castShadow, ref S[487], J.Set(trunk_190, N.receiveShadow, ref S[486], true));
_ = J.M(g_189, N.add, ref S[488], trunk_190);
double nr_191 = (J.T(out double t25, J.Gn(o_188, N.roots, ref S[489])) ? t25 : 5d);
{ double k_194 = 0d;
for (; (k_194 < nr_191); k_194++) { { Val a_195 = J.Add((Val)(((k_194 / nr_191) * 6.283d)), r_186);
Val root_196 = (Val)new Three.Mesh((Val)new Three.ConeGeometry((J.N(r_186) * 0.55d), (J.N(r_186) * 2.4d), 4d), J.Get(self, N.barkM, ref S[490]));
_ = J.M(J.Get(root_196, N.position, ref S[491]), N.set, ref S[492], ((Lib.Cos(J.N(a_195)) * J.N(r_186)) * 0.95d), (J.N(r_186) * 0.7d), ((Lib.Sin(J.N(a_195)) * J.N(r_186)) * 0.95d));
_ = J.M(J.Get(root_196, N.rotation, ref S[493]), N.set, ref S[494], (Lib.Sin(J.N(a_195)) * 0.7d), 0d, ((-Lib.Cos(J.N(a_195))) * 0.7d));
_ = J.M(J.Get(root_196, N.scale, ref S[495]), N.set, ref S[496], 0.5d, 1d, 1.4d);
_ = J.M(g_189, N.add, ref S[497], root_196);
} } }
Val cy_192 = (J.NN(out Val t26, J.Get(o_188, N.crown, ref S[498])) ? t26 : (Val)((J.N(H_187) - 2d)));
Val big_193 = J.At(J.A(320d, 620d, 900d), (J.NN(out Val t27, J.Get(J.Get(self, N.G, ref S[499]), N.quality, ref S[500])) ? J.N(t27) : 1d));
{ double k_197 = 0d;
for (; (k_197 < 4d); k_197++) { { Val a_198 = J.Add((Val)((k_197 * 1.9d)), r_186);
Val m_199 = (Val)new Three.Mesh(M_flora.clump_31(big_193, (1.95d / Math.Sqrt(J.N(big_193)))), (J.T(out Val t28, J.At(J.Get(self, N.crownMs, ref S[501]), (double)(J.I(((k_197 + Lib.Round(J.Xn(p_185, ref S[502]))) % 3d)) & J.I(3d)))) ? t28 : J.At(J.Get(self, N.crownMs, ref S[503]), 0d)));
_ = J.M(J.Get(m_199, N.scale, ref S[504]), N.setScalar, ref S[505], (((J.N(r_186) * 2.6d) + 2.9d) - (k_197 * 0.4d)));
_ = J.M(J.Get(m_199, N.position, ref S[506]), N.set, ref S[507], (((Lib.Cos(J.N(a_198)) * J.N(r_186)) * 1.4d) * (J.T(k_197) ? 1d : 0d)), J.Add(cy_192, (Val)((k_197 * 1.6d))), (((Lib.Sin(J.N(a_198)) * J.N(r_186)) * 1.4d) * (J.T(k_197) ? 1d : 0d)));
_ = J.Set(J.Tmp(out Val t29, J.Get(m_199, N.scale, ref S[508])), N.y, ref S[510], (J.Yn(t29, ref S[509]) * 0.58d));
_ = J.Set(m_199, N.castShadow, ref S[511], true);
_ = J.M(g_189, N.add, ref S[512], m_199);
} } }
_ = J.M(M_world.colliders_155, N.push, ref S[513], J.O(L11, J.X(p_185, ref S[514]), J.Z(p_185, ref S[515]), (J.N(r_186) * 0.9d), J.Add(J.Y(p_185, ref S[516]), H_187)));
return g_189;
}
public static Val Sway_42_limb(Val self, Val a_200, Val b_201, Val r_202, Val p20_3) { Val mat_203 = J.Def(p20_3) ? p20_3 : J.Get(self, N.barkM, ref S[517]);
Val d_204 = J.M(v3_34, N.subVectors, ref S[518], b_201, a_200);
double len_205 = J.N(J.M(d_204, N.length, ref S[519]));
Val m_206 = J.M(self, N.lv, ref S[520], (Val)new Three.Mesh((Val)new Three.CylinderGeometry((J.N(r_202) * 0.75d), r_202, len_205, 7d), mat_203));
_ = J.M(J.M(J.Get(m_206, N.position, ref S[521]), N.copy, ref S[522], a_200), N.addScaledVector, ref S[523], d_204, 0.5d);
_ = J.M(J.Get(m_206, N.quaternion, ref S[524]), N.setFromUnitVectors, ref S[525], (Val)new Three.Vector3(0d, 1d, 0d), J.M(d_204, N.normalize, ref S[526]));
_ = J.Set(m_206, N.castShadow, ref S[527], true);
return m_206;
}
public static Val Sway_42_floorDisc(Val self, Val p_207, Val r_208, Val nest_209) { Val m_210 = J.M(self, N.lv, ref S[528], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_208, (J.N(r_208) * (J.T(nest_209) ? 0.7d : 0.92d)), (J.T(nest_209) ? 0.8d : 0.5d), 16d), (J.T(nest_209) ? J.Get(self, N.wickerM, ref S[529]) : J.Get(self, N.woodM, ref S[530]))));
_ = J.M(J.M(J.Get(m_210, N.position, ref S[531]), N.copy, ref S[532], p_207), N.setY, ref S[533], (J.Yn(p_207, ref S[534]) - (J.T(nest_209) ? 0.4d : 0.25d)));
_ = J.Set(m_210, N.castShadow, ref S[536], J.Set(m_210, N.receiveShadow, ref S[535], true));
_ = J.M(J.Get(J.Get(self, N.G, ref S[537]), N.platforms, ref S[538]), N.push, ref S[539], J.O(L15, J.X(p_207, ref S[540]), J.Z(p_207, ref S[541]), r_208, J.Y(p_207, ref S[542]), (J.Yn(p_207, ref S[543]) - 0.45d), true));
return default(Val);
}
public static Val Sway_42_thorns(Val self, Val p_211) { Val g_212 = J.M(self, N.lv, ref S[544], (Val)new Three.Group());
_ = J.M(J.Get(g_212, N.position, ref S[545]), N.copy, ref S[546], p_211);
{ double k_214 = 0d;
for (; (k_214 < 9d); k_214++) { { double a_215 = (k_214 * 2.4d);
Val m_216 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.12d, 0.9d, 4d), J.Get(self, N.thornM, ref S[547]));
_ = J.M(J.Get(m_216, N.position, ref S[548]), N.set, ref S[549], (Lib.Cos(a_215) * 0.6d), (0.2d + ((k_214 % 3d) * 0.25d)), (Lib.Sin(a_215) * 0.6d));
_ = J.M(J.Get(m_216, N.rotation, ref S[550]), N.set, ref S[551], (Lib.Sin(a_215) * 1.2d), 0d, ((-Lib.Cos(a_215)) * 1.2d));
_ = J.M(g_212, N.add, ref S[552], m_216);
} } }
Val b_213 = (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(0.9d, 0d), J.Get(self, N.thornM, ref S[553]));
_ = J.Set(J.Get(b_213, N.position, ref S[555]), N.y, ref S[556], 0.3d);
_ = J.Set(J.Get(b_213, N.scale, ref S[558]), N.y, ref S[559], 0.6d);
_ = J.M(g_212, N.add, ref S[560], b_213);
_ = J.Set(self, N.thornBush, ref S[561], g_212);
return default(Val);
}
public static Val Sway_42_liana(Val self, Val key_217, Val A_218, Val L_219, Val p23_3) { Val o_220 = J.Def(p23_3) ? p23_3 : (Val)J.O0();
Val l_221 = J.O(L16, key_217, J.M(A_218, N.clone, ref S[562]), L_219, L_219, L_219, (J.NN(out Val t32, J.Get(o_220, N.min, ref S[563])) ? J.N(t32) : 2.5d), (J.NN(out Val t33, J.Get(o_220, N.max, ref S[564])) ? t33 : J.Add(L_219, (Val)(12d))), (J.NN(out Val t34, J.Get(o_220, N.step, ref S[565])) ? t34 : (Val)(3d)), J.M(J.M(A_218, N.clone, ref S[566]), N.setY, ref S[567], (J.Yn(A_218, ref S[568]) - J.N(L_219))), (Val)new Three.Vector3(), (J.T(J.Get(o_220, N.snag, ref S[569])) ? J.M(J.Get(o_220, N.snag, ref S[570]), N.clone, ref S[571]) : Val.Null), !!J.T(J.Get(o_220, N.basket, ref S[572])), (J.T(out Val t35, J.Get(o_220, N.plank, ref S[573])) ? t35 : Val.Null), !!J.T(J.Get(o_220, N.@fixed, ref S[574])), (J.T(out double t36, J.Gn(o_220, N.regrow, ref S[575])) ? t36 : 0d), 0d, 0d, L_219, 0d);
_ = J.Set(l_221, N.init, ref S[579], J.O(L17, L_219, (J.T(J.Get(l_221, N.snag, ref S[576])) ? J.M(J.Get(l_221, N.snag, ref S[577]), N.clone, ref S[578]) : Val.Null)));
_ = J.Set(l_221, N.rope, ref S[583], J.M(self, N.lv, ref S[580], (Val)new Three.Mesh(J.Get(self, N.ropeGeo, ref S[581]), J.Get(self, N.vineM, ref S[582]))));
_ = J.Set(J.Get(l_221, N.rope, ref S[585]), N.castShadow, ref S[586], true);
_ = J.Set(l_221, N.tail, ref S[590], J.M(self, N.lv, ref S[587], (Val)new Three.Mesh(J.Get(self, N.ropeGeo, ref S[588]), J.Get(self, N.vineM, ref S[589]))));
_ = J.Set(J.Get(l_221, N.tail, ref S[592]), N.visible, ref S[593], false);
_ = J.Set(l_221, N.knot, ref S[597], J.M(self, N.lv, ref S[594], (Val)new Three.Mesh(J.Get(self, N.knotGeo, ref S[595]), J.Get(self, N.knotM, ref S[596]))));
_ = J.Set(l_221, N.glow, ref S[598], M_fx.glowSprite_24((Val)(16752720d), 0.01d, 0.8d));
_ = J.M(J.Get(l_221, N.knot, ref S[599]), N.add, ref S[600], J.Get(l_221, N.glow, ref S[601]));
if (J.T(J.Get(l_221, N.basket, ref S[602]))) { Val g_222 = J.Set(l_221, N.body, ref S[604], J.M(self, N.lv, ref S[603], (Val)new Three.Group()));
Val wall_223 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.6d, 1.3d, 1.1d, 14d, 1d, true), J.Get(self, N.wickerM, ref S[605]));
_ = J.Set(J.Get(wall_223, N.position, ref S[607]), N.y, ref S[608], ((-DROP_B_33) + 0.55d));
_ = J.M(g_222, N.add, ref S[609], wall_223);
Val fl_224 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.3d, 14d), J.Get(self, N.woodM, ref S[610]));
_ = J.Set(J.Get(fl_224, N.rotation, ref S[612]), N.x, ref S[613], ((-Math.PI) / 2d));
_ = J.Set(J.Get(fl_224, N.position, ref S[615]), N.y, ref S[616], ((-DROP_B_33) + 0.04d));
_ = J.M(g_222, N.add, ref S[617], fl_224);
{ double k_225 = 0d;
for (; (k_225 < 3d); k_225++) { { double a_226 = (k_225 * 2.094d);
Val from_227 = (Val)new Three.Vector3((Lib.Cos(a_226) * 1.55d), ((-DROP_B_33) + 1.1d), (Lib.Sin(a_226) * 1.55d));
Val d_228 = J.M(J.M(from_227, N.clone, ref S[618]), N.negate, ref S[619]);
Val m_229 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.05d, 0.05d, J.M(d_228, N.length, ref S[620]), 4d), J.Get(self, N.vineM, ref S[621]));
_ = J.M(J.M(J.Get(m_229, N.position, ref S[622]), N.copy, ref S[623], from_227), N.addScaledVector, ref S[624], d_228, 0.5d);
_ = J.M(J.Get(m_229, N.quaternion, ref S[625]), N.setFromUnitVectors, ref S[626], (Val)new Three.Vector3(0d, 1d, 0d), J.M(d_228, N.normalize, ref S[627]));
_ = J.M(g_222, N.add, ref S[628], m_229);
} } }
_ = J.Set(l_221, N.pf, ref S[629], J.O(L18, 0d, 0d, 1.35d, 0d, 0d, true, l_221));
_ = J.M(J.Get(J.Get(self, N.G, ref S[630]), N.platforms, ref S[631]), N.push, ref S[632], J.Get(l_221, N.pf, ref S[633]));
}
if (J.T(J.Get(l_221, N.plank, ref S[634]))) { Val g_230 = J.Set(l_221, N.body, ref S[636], J.M(self, N.lv, ref S[635], (Val)new Three.Group()));
Val u_231 = J.Get(J.Get(l_221, N.plank, ref S[637]), N.u, ref S[638]);
Val m_232 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, 0.22d, 3d), J.Get(self, N.woodM, ref S[639]));
_ = J.Set(J.Get(m_232, N.position, ref S[641]), N.y, ref S[642], (-0.46d));
_ = J.Set(m_232, N.castShadow, ref S[644], J.Set(m_232, N.receiveShadow, ref S[643], true));
_ = J.M(g_230, N.add, ref S[645], m_232);
_ = J.Set(J.Get(g_230, N.rotation, ref S[649]), N.y, ref S[650], Lib.Atan2(J.Xn(u_231, ref S[647]), J.Zn(u_231, ref S[648])));
{ Arr t44 = (kept270 ??= J.It(J.A((-1d), 1d))); for (int it44 = 0; it44 < t44.n; it44++) { Val sd_233 = t44.a[it44];
{ Val r_234 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.04d, 0.04d, 1.2d, 4d), J.Get(self, N.vineM, ref S[651]));
_ = J.M(J.Get(r_234, N.position, ref S[652]), N.set, ref S[653], 0d, (-0.2d), (J.N(sd_233) * 1d));
_ = J.Set(J.Get(r_234, N.rotation, ref S[655]), N.x, ref S[656], (J.N(sd_233) * 0.9d));
_ = J.M(g_230, N.add, ref S[657], r_234);
} } }
_ = J.Set(l_221, N.pf, ref S[658], J.O(L18, 0d, 0d, 1.5d, 0d, 0d, true, l_221));
_ = J.M(J.Get(J.Get(self, N.G, ref S[659]), N.platforms, ref S[660]), N.push, ref S[661], J.Get(l_221, N.pf, ref S[662]));
}
_ = J.M(J.Get(self, N.lianas, ref S[663]), N.push, ref S[664], l_221);
_ = J.M(self, N.place, ref S[665], l_221);
return l_221;
}
public static Val Sway_42_reach(Val self, Val l_235) { return (J.Eq(J.Get(self, N.cur, ref S[666]), l_235) ? J.Get(l_235, N.hangD, ref S[667]) : J.Get(l_235, N.Lc, ref S[668]));
}
public static Val Sway_42_step(Val self, Val l_236, Val dt_237) { if ((Math.Abs((J.Gn(l_236, N.Lc, ref S[671]) - J.N(J.Get(l_236, N.L, ref S[672])))) > 0.001d)) { _ = J.Set(l_236, N.Lc, ref S[678], (J.Gn(l_236, N.Lc, ref S[673]) + (Lib.Sign((J.N(J.Get(l_236, N.L, ref S[674])) - J.Gn(l_236, N.Lc, ref S[675]))) * Lib.Min(Math.Abs((J.N(J.Get(l_236, N.L, ref S[676])) - J.Gn(l_236, N.Lc, ref S[677]))), (LEN_V_31 * J.N(dt_237))))));
}
if ((J.Eq(J.Get(self, N.cur, ref S[679]), l_236) && (J.N(J.Get(l_236, N.hangD, ref S[682])) > J.Gn(l_236, N.Lc, ref S[683])))) { _ = J.M(self, N.letGo, ref S[684], false);
return default(Val);
}
Val r_238 = J.M(self, N.reach, ref S[685], l_236);
if (J.T(J.Get(l_236, N.snag, ref S[686]))) { _ = J.M(J.Get(l_236, N.T, ref S[687]), N.copy, ref S[688], J.Get(l_236, N.snag, ref S[689]));
_ = J.M(J.Get(l_236, N.V, ref S[690]), N.set, ref S[691], 0d, 0d, 0d);
return default(Val);
}
if (J.T(J.Get(l_236, N.@fixed, ref S[692]))) { _ = J.M(J.Get(l_236, N.T, ref S[693]), N.set, ref S[694], J.X(J.Get(l_236, N.A, ref S[695]), ref S[696]), (J.Yn(J.Get(l_236, N.A, ref S[697]), ref S[698]) - J.N(r_238)), J.Z(J.Get(l_236, N.A, ref S[699]), ref S[700]));
_ = J.M(J.Get(l_236, N.V, ref S[701]), N.set, ref S[702], 0d, 0d, 0d);
return default(Val);
}
_ = J.Set(J.Tmp(out Val t46, J.Get(l_236, N.V, ref S[703])), N.y, ref S[705], (J.Yn(t46, ref S[704]) - (GRAV_21 * J.N(dt_237))));
_ = J.M(J.Get(l_236, N.V, ref S[706]), N.multiplyScalar, ref S[707], Math.Exp(((-(J.Eq(J.Get(self, N.cur, ref S[708]), l_236) ? DAMP_R_28 : (J.T(J.Get(l_236, N.basket, ref S[709])) ? 0.03d : DAMP_27))) * J.N(dt_237))));
_ = J.M(J.Get(l_236, N.T, ref S[710]), N.addScaledVector, ref S[711], J.Get(l_236, N.V, ref S[712]), dt_237);
Val u_239 = J.M(v3_34, N.subVectors, ref S[713], J.Get(l_236, N.T, ref S[714]), J.Get(l_236, N.A, ref S[715]));
double d_240 = J.N(J.M(u_239, N.length, ref S[716]));
if ((d_240 < 0.0001d)) { _ = J.M(u_239, N.set, ref S[717], 0d, (-1d), 0d);
_ = (d_240 = 1d);
}
_ = J.M(u_239, N.divideScalar, ref S[718], d_240);
bool capped_241 = false;
if (((-J.Yn(u_239, ref S[720])) < Lib.Cos(MAXA_26))) { double h_242 = (J.T(out double t47, Lib.Hypot(J.Xn(u_239, ref S[721]), J.Zn(u_239, ref S[722]))) ? t47 : 1d);
_ = J.M(u_239, N.set, ref S[723], ((J.Xn(u_239, ref S[724]) / h_242) * Lib.Sin(MAXA_26)), (-Lib.Cos(MAXA_26)), ((J.Zn(u_239, ref S[725]) / h_242) * Lib.Sin(MAXA_26)));
_ = (capped_241 = true);
}
_ = J.M(J.M(J.Get(l_236, N.T, ref S[726]), N.copy, ref S[727], J.Get(l_236, N.A, ref S[728])), N.addScaledVector, ref S[729], u_239, r_238);
_ = J.M(J.Get(l_236, N.V, ref S[730]), N.addScaledVector, ref S[731], u_239, (-J.N(J.M(J.Get(l_236, N.V, ref S[732]), N.dot, ref S[733], u_239))));
if (capped_241) { double h_243 = (J.T(out double t48, Lib.Hypot(J.Xn(u_239, ref S[734]), J.Zn(u_239, ref S[735]))) ? t48 : 1d);
Val e_244 = J.M(v4_35, N.set, ref S[736], ((J.Xn(u_239, ref S[737]) / h_243) * Lib.Cos(MAXA_26)), Lib.Sin(MAXA_26), ((J.Zn(u_239, ref S[738]) / h_243) * Lib.Cos(MAXA_26)));
double vo_245 = J.N(J.M(J.Get(l_236, N.V, ref S[739]), N.dot, ref S[740], e_244));
if ((vo_245 > 0d)) { _ = J.M(J.Get(l_236, N.V, ref S[741]), N.addScaledVector, ref S[742], e_244, (-vo_245));
}
}
return default(Val);
}
public static Val Sway_42_place(Val self, Val l_246) { Val tip_247 = J.Get(l_246, N.T, ref S[743]);
Val u_248 = J.M(v3_34, N.subVectors, ref S[744], tip_247, J.Get(l_246, N.A, ref S[745]));
double d_249 = J.N(J.M(u_248, N.length, ref S[746]));
_ = J.M(u_248, N.divideScalar, ref S[747], (J.T(out double t49, d_249) ? t49 : 1d));
_ = J.M(J.Get(J.Get(l_246, N.rope, ref S[748]), N.position, ref S[749]), N.copy, ref S[750], J.Get(l_246, N.A, ref S[751]));
_ = J.M(J.Get(J.Get(l_246, N.rope, ref S[752]), N.quaternion, ref S[753]), N.setFromUnitVectors, ref S[754], DOWN_37, u_248);
_ = J.M(J.Get(J.Get(l_246, N.rope, ref S[755]), N.scale, ref S[756]), N.set, ref S[757], 1d, d_249, 1d);
double tailL_250 = (J.Eq(J.Get(self, N.cur, ref S[758]), l_246) ? (J.Gn(l_246, N.Lc, ref S[759]) - J.N(J.Get(l_246, N.hangD, ref S[760]))) : 0d);
_ = J.Set(J.Get(l_246, N.tail, ref S[762]), N.visible, ref S[763], (tailL_250 > 0.3d));
if (J.T(J.Get(J.Get(l_246, N.tail, ref S[764]), N.visible, ref S[765]))) { _ = J.M(J.Get(J.Get(l_246, N.tail, ref S[766]), N.position, ref S[767]), N.copy, ref S[768], tip_247);
_ = J.M(J.Get(J.Get(l_246, N.tail, ref S[769]), N.quaternion, ref S[770]), N.setFromUnitVectors, ref S[771], DOWN_37, J.M(J.M(v4_35, N.set, ref S[772], ((-J.Xn(J.Get(l_246, N.V, ref S[773]), ref S[774])) * 0.03d), (-1d), ((-J.Zn(J.Get(l_246, N.V, ref S[775]), ref S[776])) * 0.03d)), N.normalize, ref S[777]));
_ = J.M(J.Get(J.Get(l_246, N.tail, ref S[778]), N.scale, ref S[779]), N.set, ref S[780], 1d, tailL_250, 1d);
}
Val end_251 = (J.T(J.Get(J.Get(l_246, N.tail, ref S[781]), N.visible, ref S[782])) ? J.M(J.M(v5_36, N.copy, ref S[783], tip_247), N.addScaledVector, ref S[784], v4_35, tailL_250) : tip_247);
_ = J.M(J.Get(J.Get(l_246, N.knot, ref S[785]), N.position, ref S[786]), N.copy, ref S[787], end_251);
_ = J.Set(J.Get(l_246, N.knot, ref S[791]), N.visible, ref S[792], (!J.T(J.Get(l_246, N.basket, ref S[789])) && !J.T(J.Get(l_246, N.plank, ref S[790]))));
if (J.T(J.Get(l_246, N.body, ref S[793]))) { _ = J.M(J.Get(J.Get(l_246, N.body, ref S[794]), N.position, ref S[795]), N.copy, ref S[796], tip_247);
if (J.T(J.Get(l_246, N.basket, ref S[797]))) { _ = J.M(J.Get(J.Get(l_246, N.body, ref S[798]), N.quaternion, ref S[799]), N.setFromUnitVectors, ref S[800], DOWN_37, u_248);
}
}
if (J.T(J.Get(l_246, N.pf, ref S[801]))) { double top_252 = (J.T(J.Get(l_246, N.basket, ref S[802])) ? ((J.Yn(tip_247, ref S[803]) - DROP_B_33) + 0.05d) : (J.Yn(tip_247, ref S[804]) - 0.35d));
double dt_253 = (J.T(out double t53, J.Gn(J.Get(self, N.G, ref S[805]), N.dtLast, ref S[806])) ? t53 : (1d / 60d));
_ = J.Set(J.Get(l_246, N.pf, ref S[812]), N.vy, ref S[813], (J.T(J.Get(J.Get(l_246, N.pf, ref S[808]), N.top, ref S[809])) ? ((top_252 - J.N(J.Get(J.Get(l_246, N.pf, ref S[810]), N.top, ref S[811]))) / dt_253) : 0d));
_ = J.Set(J.Get(l_246, N.pf, ref S[816]), N.x, ref S[817], J.X(tip_247, ref S[815]));
_ = J.Set(J.Get(l_246, N.pf, ref S[820]), N.z, ref S[821], J.Z(tip_247, ref S[819]));
_ = J.Set(J.Get(l_246, N.pf, ref S[823]), N.top, ref S[824], top_252);
_ = J.Set(J.Get(l_246, N.pf, ref S[826]), N.bottom, ref S[827], (top_252 - 0.45d));
_ = J.Set(J.Get(l_246, N.pf, ref S[831]), N.vx, ref S[832], J.X(J.Get(l_246, N.V, ref S[829]), ref S[830]));
_ = J.Set(J.Get(l_246, N.pf, ref S[836]), N.vz, ref S[837], J.Z(J.Get(l_246, N.V, ref S[834]), ref S[835]));
}
return default(Val);
}
public static Val Sway_42_look(Val self, Val l_254) { _ = J.Set(J.Get(l_254, N.knot, ref S[855]), N.material, ref S[856], (((J.N(J.Get(l_254, N.L, ref S[842])) < (J.N(J.Get(J.Get(l_254, N.init, ref S[843]), N.L, ref S[844])) - 0.1d)) || (J.T(J.Get(l_254, N.snag, ref S[845])) && false)) ? J.Get(self, N.burntM, ref S[846]) : (J.Gt(J.Get(l_254, N.L, ref S[850]), J.Add(J.Get(J.Get(l_254, N.init, ref S[851]), N.L, ref S[852]), (Val)(0.1d))) ? J.Get(self, N.freshM, ref S[853]) : J.Get(self, N.knotM, ref S[854]))));
return default(Val);
}
public static Val Sway_42_leaves(Val self) { double n_255 = 0d;
{ Arr t62 = J.It(J.Get(self, N.lianas, ref S[857])); for (int it62 = 0; it62 < t62.n; it62++) { Val l_256 = t62.a[it62];
{ if ((J.T(J.Get(l_256, N.basket, ref S[858])) || J.T(J.Get(l_256, N.plank, ref S[859])))) { continue;
}
Val u_257 = J.M(v3_34, N.subVectors, ref S[860], J.Get(l_256, N.T, ref S[861]), J.Get(l_256, N.A, ref S[862]));
double d_258 = J.N(J.M(u_257, N.length, ref S[863]));
_ = J.M(u_257, N.divideScalar, ref S[864], (J.T(out double t63, d_258) ? t63 : 1d));
{ double k_259 = 1d;
for (; (k_259 <= LEAVES_41); k_259++) { { double f_260 = (k_259 / (LEAVES_41 + 1d));
double y_261 = (d_258 * f_260);
_ = J.M(J.M(v4_35, N.copy, ref S[865], J.Get(l_256, N.A, ref S[866])), N.addScaledVector, ref S[867], u_257, y_261);
_ = J.M(q4_38, N.setFromAxisAngle, ref S[868], DOWN_37, ((k_259 * 2.1d) + J.Xn(J.Get(l_256, N.A, ref S[869]), ref S[870])));
_ = J.M(m4_39, N.compose, ref S[871], v4_35, q4_38, s3_40);
_ = J.M(J.Get(self, N.leafI, ref S[872]), N.setMatrixAt, ref S[873], n_255++, m4_39);
} } }
} } }
_ = J.Set(J.Get(self, N.leafI, ref S[875]), N.count, ref S[876], n_255);
_ = J.Set(J.Get(J.Get(self, N.leafI, ref S[879]), N.instanceMatrix, ref S[880]), N.needsUpdate, ref S[881], true);
return default(Val);
}
public static Val Sway_42_near(Val self, Val l_262, Val q_263, Val p29_2) { Val out_264 = J.Def(p29_2) ? p29_2 : v5_36;
Val A_265 = J.Get(l_262, N.A, ref S[882]);
Val T_266 = J.Get(l_262, N.T, ref S[883]);
double dx_267 = (J.Xn(T_266, ref S[884]) - J.Xn(A_265, ref S[885]));
double dy_268 = (J.Yn(T_266, ref S[886]) - J.Yn(A_265, ref S[887]));
double dz_269 = (J.Zn(T_266, ref S[888]) - J.Zn(A_265, ref S[889]));
double L2_270 = (((dx_267 * dx_267) + (dy_268 * dy_268)) + (dz_269 * dz_269));
double t_271 = ((L2_270 > 0d) ? Lib.Max(0d, Lib.Min(1d, (((((J.Xn(q_263, ref S[890]) - J.Xn(A_265, ref S[891])) * dx_267) + ((J.Yn(q_263, ref S[892]) - J.Yn(A_265, ref S[893])) * dy_268)) + ((J.Zn(q_263, ref S[894]) - J.Zn(A_265, ref S[895])) * dz_269)) / L2_270))) : 0d);
_ = J.M(out_264, N.set, ref S[896], (J.Xn(A_265, ref S[897]) + (dx_267 * t_271)), (J.Yn(A_265, ref S[898]) + (dy_268 * t_271)), (J.Zn(A_265, ref S[899]) + (dz_269 * t_271)));
return J.M(out_264, N.distanceTo, ref S[900], q_263);
}
public static Val Sway_42_hit(Val self, Val l_272, Val pos_273, Val r_274) { if (J.Lt(J.M(self, N.near, ref S[902], l_272, pos_273, (Val)new Three.Vector3()), J.Add((Val)(0.75d), r_274))) { return (Val)(true);
}
return (Val)((!!J.T(J.Get(l_272, N.body, ref S[903])) && (J.N(J.M(pos_273, N.distanceTo, ref S[912], J.M(J.M(v4_35, N.copy, ref S[913], J.Get(l_272, N.T, ref S[914])), N.setY, ref S[915], (J.Yn(J.Get(l_272, N.T, ref S[916]), ref S[917]) - (J.T(J.Get(l_272, N.basket, ref S[918])) ? 0.8d : 0.4d))))) < J.N(J.Add((Val)((J.T(J.Get(l_272, N.basket, ref S[919])) ? 1.9d : 1.6d)), r_274)))));
}
public static Val Sway_42_grab(Val self, Val l_275, Val d_276) { Val G_277 = J.Get(self, N.G, ref S[920]);
Val pl_278 = J.Get(G_277, N.player, ref S[921]);
_ = J.Set(self, N.cur, ref S[922], l_275);
_ = J.Set(G_277, N.hang, ref S[923], self);
_ = J.Set(l_275, N.hangD, ref S[925], Lib.Max(2.2d, Lib.Min(J.Gn(l_275, N.Lc, ref S[924]), J.N(d_276))));
Val H_279 = J.M(v4_35, N.set, ref S[926], J.X(J.Get(pl_278, N.pos, ref S[927]), ref S[928]), (J.Yn(J.Get(pl_278, N.pos, ref S[929]), ref S[930]) + HANDS_30), J.Z(J.Get(pl_278, N.pos, ref S[931]), ref S[932]));
Val u_280 = J.M(J.M(v3_34, N.subVectors, ref S[933], H_279, J.Get(l_275, N.A, ref S[934])), N.normalize, ref S[935]);
_ = J.M(J.M(J.Get(l_275, N.T, ref S[936]), N.copy, ref S[937], J.Get(l_275, N.A, ref S[938])), N.addScaledVector, ref S[939], u_280, J.Get(l_275, N.hangD, ref S[940]));
_ = J.M(J.Get(l_275, N.V, ref S[941]), N.copy, ref S[942], J.Get(pl_278, N.vel, ref S[943]));
_ = J.M(J.Get(l_275, N.V, ref S[944]), N.addScaledVector, ref S[945], u_280, (-J.N(J.M(J.Get(l_275, N.V, ref S[946]), N.dot, ref S[947], u_280))));
_ = J.Set(self, N.prevT, ref S[950], J.M(J.Get(l_275, N.T, ref S[948]), N.clone, ref S[949]));
_ = J.Set(pl_278, N.gliding, ref S[951], false);
_ = J.Set(pl_278, N.grounded, ref S[952], false);
_ = J.Set(pl_278, N.standingOn, ref S[953], Val.Null);
_ = J.Set(pl_278, N.longJ, ref S[954], false);
_ = J.Set(pl_278, N.pound, ref S[955], 0d);
_ = J.Set(self, N.last, ref S[958], J.M(J.Get(pl_278, N.pos, ref S[956]), N.clone, ref S[957]));
_ = (J.N(J.Set(self, N.chain, ref S[960], J.N(J.Get(self, N.chain, ref S[959])) + 1d)) - 1d);
_ = J.Set(self, N.chainMax, ref S[963], Lib.Max(J.Gn(self, N.chainMax, ref S[961]), J.N(J.Get(self, N.chain, ref S[962]))));
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
_ = M_input.rumble_8(0.25d, 0.2d, 60d);
_ = M_fx.burst_22(J.M(J.Get(l_275, N.T, ref S[964]), N.clone, ref S[965]), J.O(L19, 10d, 10145914d, 3d, 0.4d, 0.35d));
_ = J.M(G_277, N.hintOnce, ref S[966], "sway-grab", "Push the stick the way you want to swing. Let go with A at the top of a swing; B drops.", 10d);
return default(Val);
}
public static Val Sway_42_letGo(Val self, Val boost_281) { Val G_282 = J.Get(self, N.G, ref S[967]);
Val pl_283 = J.Get(G_282, N.player, ref S[968]);
Val l_284 = J.Get(self, N.cur, ref S[969]);
if (!J.T(l_284)) { return default(Val);
}
_ = J.Set(self, N.cur, ref S[970], Val.Null);
if (J.Eq(J.Get(G_282, N.hang, ref S[971]), self)) { _ = J.Set(G_282, N.hang, ref S[972], Val.Null);
}
_ = J.Set(l_284, N.cool, ref S[973], REGRAB_T_25);
Val w_285 = J.M(J.Get(l_284, N.V, ref S[974]), N.clone, ref S[975]);
Val u_286 = J.M(J.M(v3_34, N.subVectors, ref S[976], J.Get(l_284, N.T, ref S[977]), J.Get(l_284, N.A, ref S[978])), N.normalize, ref S[979]);
double k_287 = (J.N(J.Get(l_284, N.hangD, ref S[980])) / Lib.Max(J.Gn(l_284, N.Lc, ref S[981]), 0.1d));
_ = J.M(J.M(J.Get(l_284, N.T, ref S[982]), N.copy, ref S[983], J.Get(l_284, N.A, ref S[984])), N.addScaledVector, ref S[985], u_286, J.Get(l_284, N.Lc, ref S[986]));
_ = J.M(J.M(J.Get(l_284, N.V, ref S[987]), N.copy, ref S[988], w_285), N.multiplyScalar, ref S[989], (0.5d / Lib.Max(k_287, 0.3d)));
_ = J.M(J.Get(l_284, N.V, ref S[990]), N.addScaledVector, ref S[991], u_286, (-J.N(J.M(J.Get(l_284, N.V, ref S[992]), N.dot, ref S[993], u_286))));
_ = J.M(J.Get(pl_283, N.vel, ref S[994]), N.copy, ref S[995], w_285);
if (J.T(boost_281)) { _ = J.Set(J.Get(pl_283, N.vel, ref S[999]), N.y, ref S[1000], (Lib.Max(J.Yn(J.Get(pl_283, N.vel, ref S[997]), ref S[998]), (-3d)) + REL_UP_24));
_ = J.M(self, N.assist, ref S[1001], pl_283);
_ = M_audio.sfx_20((Val)("jump"), default(Val));
}
_ = J.Set(pl_283, N.flingV, ref S[1006], Lib.Hypot(J.Xn(J.Get(pl_283, N.vel, ref S[1002]), ref S[1003]), J.Zn(J.Get(pl_283, N.vel, ref S[1004]), ref S[1005])));
_ = Lib.Object_assign(pl_283, J.O(L20, false, Val.Null, true, 0d, false, 0d, false, false, 0.2d, 0d, 0d, false));
_ = J.M(J.Get(J.Get(pl_283, N.model, ref S[1007]), N.rotation, ref S[1008]), N.set, ref S[1009], 0d, 0d, 0d);
_ = J.M(self, N.place, ref S[1010], l_284);
return default(Val);
}
public static Val Sway_42_assist(Val self, Val pl_288) { Val p_291 = default(Val);
double a0_292 = default(double);
Val best_293 = default(Val);
double bd_294 = default(double);
Val v_289 = J.Get(pl_288, N.vel, ref S[1011]);
double sp_290 = Lib.Hypot(J.Xn(v_289, ref S[1012]), J.Zn(v_289, ref S[1013]));
if ((sp_290 < 3d)) { return default(Val);
}
p_291 = J.Get(pl_288, N.pos, ref S[1014]);
a0_292 = Lib.Atan2(J.Xn(v_289, ref S[1015]), J.Zn(v_289, ref S[1016]));
best_293 = Val.Null;
bd_294 = ASSIST_32;
Val try__295(double x_296, double z_297) { double dx_298 = (x_296 - J.Xn(p_291, ref S[1017]));
double dz_299 = (z_297 - J.Zn(p_291, ref S[1018]));
double d_300 = Lib.Hypot(dx_298, dz_299);
if (((d_300 < 3d) || (d_300 > 32d))) { return default(Val);
}
double da_301 = (Lib.Atan2(dx_298, dz_299) - a0_292);
_ = (da_301 = Math.Abs(Lib.Atan2(Lib.Sin(da_301), Lib.Cos(da_301))));
if ((da_301 < bd_294)) { _ = (bd_294 = da_301);
_ = (best_293 = (Val)(Lib.Atan2(dx_298, dz_299)));
}
return default(Val);
}
{ Arr t68 = J.It(J.Get(self, N.lianas, ref S[1019])); for (int it68 = 0; it68 < t68.n; it68++) { Val l_302 = t68.a[it68];
{ if (((((!J.Eq(l_302, J.Get(self, N.cur, ref S[1020])) && !J.T(J.Get(l_302, N.snag, ref S[1021]))) && !J.T(J.Get(l_302, N.basket, ref S[1022]))) && !J.T(J.Get(l_302, N.@fixed, ref S[1023]))) && (J.Gn(l_302, N.cool, ref S[1025]) <= 0d))) { double y_303 = Lib.Max(J.Yn(J.Get(l_302, N.T, ref S[1026]), ref S[1027]), Lib.Min((J.Yn(J.Get(l_302, N.A, ref S[1028]), ref S[1029]) - 2d), (J.Yn(p_291, ref S[1030]) + HANDS_30)));
double k_304 = ((J.Yn(J.Get(l_302, N.A, ref S[1031]), ref S[1032]) - y_303) / Lib.Max((J.Yn(J.Get(l_302, N.A, ref S[1033]), ref S[1034]) - J.Yn(J.Get(l_302, N.T, ref S[1035]), ref S[1036])), 0.1d));
_ = try__295((J.Xn(J.Get(l_302, N.A, ref S[1037]), ref S[1038]) + ((J.Xn(J.Get(l_302, N.T, ref S[1039]), ref S[1040]) - J.Xn(J.Get(l_302, N.A, ref S[1041]), ref S[1042])) * k_304)), (J.Zn(J.Get(l_302, N.A, ref S[1043]), ref S[1044]) + ((J.Zn(J.Get(l_302, N.T, ref S[1045]), ref S[1046]) - J.Zn(J.Get(l_302, N.A, ref S[1047]), ref S[1048])) * k_304)));
}
} } }
{ Arr t69 = J.It(J.Get(self, N.marks, ref S[1049])); for (int it69 = 0; it69 < t69.n; it69++) { Val m_305 = t69.a[it69];
{ if ((J.Yn(J.Get(m_305, N.pos, ref S[1053]), ref S[1054]) < (J.Yn(p_291, ref S[1055]) + 4d))) { _ = try__295(J.Xn(J.Get(m_305, N.pos, ref S[1056]), ref S[1057]), J.Zn(J.Get(m_305, N.pos, ref S[1058]), ref S[1059]));
}
} } }
if (!J.Eq(best_293, Val.Null)) { _ = J.Set(v_289, N.x, ref S[1060], (Lib.Sin(J.N(best_293)) * sp_290));
_ = J.Set(v_289, N.z, ref S[1061], (Lib.Cos(J.N(best_293)) * sp_290));
}
return default(Val);
}
public static Val Sway_42_swing(Val self, Val dt_306, Val input_307, Val cam_308) { Val G_309 = J.Get(self, N.G, ref S[1062]);
Val pl_310 = J.Get(G_309, N.player, ref S[1063]);
Val l_311 = J.Get(self, N.cur, ref S[1064]);
if (((!J.T(l_311) || !J.T(J.M(self, N.here, ref S[1065]))) || (J.T(J.Get(self, N.last, ref S[1066])) && (J.N(J.M(J.Get(pl_310, N.pos, ref S[1070]), N.distanceTo, ref S[1071], J.Get(self, N.last, ref S[1072]))) > 3d)))) { if (J.T(l_311)) { _ = J.Set(self, N.cur, ref S[1073], Val.Null);
_ = J.Set(G_309, N.hang, ref S[1074], Val.Null);
_ = J.Set(l_311, N.cool, ref S[1075], REGRAB_T_25);
_ = J.M(J.Get(J.Get(pl_310, N.model, ref S[1076]), N.rotation, ref S[1077]), N.set, ref S[1078], 0d, 0d, 0d);
} else { _ = J.Set(G_309, N.hang, ref S[1079], Val.Null);
}
_ = J.M(pl_310, N.update, ref S[1080], dt_306, input_307, J.Get(cam_308, N.yaw, ref S[1081]), G_309);
return default(Val);
}
if (J.T(J.Get(J.Get(input_307, N.pressed, ref S[1082]), N.jump, ref S[1083]))) { _ = J.M(self, N.letGo, ref S[1084], true);
_ = J.M(pl_310, N.update, ref S[1085], dt_306, (Val)J.O0().Spread(input_307).Put(N.pressed, (Val)J.O0()), J.Get(cam_308, N.yaw, ref S[1086]), G_309);
return default(Val);
}
if (J.T(J.Get(J.Get(input_307, N.pressed, ref S[1087]), N.dodge, ref S[1088]))) { _ = J.M(self, N.letGo, ref S[1089], false);
_ = J.M(pl_310, N.update, ref S[1090], dt_306, (Val)J.O0().Spread(input_307).Put(N.pressed, (Val)J.O0()), J.Get(cam_308, N.yaw, ref S[1091]), G_309);
return default(Val);
}
double mx_312 = J.Gn(input_307, N.moveX, ref S[1092]);
double my_313 = J.Gn(input_307, N.moveY, ref S[1093]);
double mag_314 = Lib.Min(1d, Lib.Hypot(mx_312, my_313));
double yaw_315 = J.Gn(cam_308, N.yaw, ref S[1094]);
bool away_316 = false;
if ((mag_314 > 0.1d)) { double fx_325 = (-Lib.Sin(yaw_315));
double fz_326 = (-Lib.Cos(yaw_315));
double rx_327 = Lib.Cos(yaw_315);
double rz_328 = (-Lib.Sin(yaw_315));
double wx_329 = ((fx_325 * (-my_313)) + (rx_327 * mx_312));
double wz_330 = ((fz_326 * (-my_313)) + (rz_328 * mx_312));
double wl_331 = (J.T(out double t70, Lib.Hypot(wx_329, wz_330)) ? t70 : 1d);
double k_332 = ((PUMP_23 * mag_314) * (J.T((J.NN(out Val t71, J.Get(G_309, N.charms, ref S[1095])) ? J.M(t71, N.on, ref S[1096], "crown") : default(Val))) ? 1.25d : 1d));
double sx_333 = (wx_329 / wl_331);
double sz_334 = (wz_330 / wl_331);
double vh_335 = Lib.Hypot(J.Xn(J.Get(l_311, N.V, ref S[1097]), ref S[1098]), J.Zn(J.Get(l_311, N.V, ref S[1099]), ref S[1100]));
_ = (away_316 = (((sx_333 * (J.Xn(J.Get(l_311, N.T, ref S[1109]), ref S[1110]) - J.Xn(J.Get(l_311, N.A, ref S[1111]), ref S[1112]))) + (sz_334 * (J.Zn(J.Get(l_311, N.T, ref S[1113]), ref S[1114]) - J.Zn(J.Get(l_311, N.A, ref S[1115]), ref S[1116])))) < (-0.5d)));
if ((vh_335 < 1.5d)) { _ = J.Set(J.Tmp(out Val t72, J.Get(l_311, N.V, ref S[1117])), N.x, ref S[1119], (J.Xn(t72, ref S[1118]) + ((sx_333 * k_332) * J.N(dt_306))));
_ = J.Set(J.Tmp(out Val t73, J.Get(l_311, N.V, ref S[1120])), N.z, ref S[1122], (J.Zn(t73, ref S[1121]) + ((sz_334 * k_332) * J.N(dt_306))));
} else { double ux_336 = (J.Xn(J.Get(l_311, N.V, ref S[1123]), ref S[1124]) / vh_335);
double uz_337 = (J.Zn(J.Get(l_311, N.V, ref S[1125]), ref S[1126]) / vh_335);
double along_338 = ((sx_333 * ux_336) + (sz_334 * uz_337));
double sp_339 = (J.T(out double t74, J.N(J.M(J.Get(l_311, N.V, ref S[1127]), N.length, ref S[1128]))) ? t74 : 1d);
if ((along_338 > 0d)) { _ = J.M(J.Get(l_311, N.V, ref S[1129]), N.multiplyScalar, ref S[1130], (1d + ((((k_332 * 0.7d) * along_338) * J.N(dt_306)) / sp_339)));
}
_ = J.Set(J.Tmp(out Val t75, J.Get(l_311, N.V, ref S[1131])), N.x, ref S[1133], (J.Xn(t75, ref S[1132]) + ((((sx_333 - (along_338 * ux_336)) * k_332) * 0.45d) * J.N(dt_306))));
_ = J.Set(J.Tmp(out Val t76, J.Get(l_311, N.V, ref S[1134])), N.z, ref S[1136], (J.Zn(t76, ref S[1135]) + ((((sz_334 - (along_338 * uz_337)) * k_332) * 0.45d) * J.N(dt_306))));
}
}
_ = J.M(self, N.step, ref S[1137], l_311, dt_306);
if (!J.T(J.Get(self, N.cur, ref S[1138]))) { _ = J.M(pl_310, N.update, ref S[1139], dt_306, (Val)J.O0().Spread(input_307).Put(N.pressed, (Val)J.O0()), J.Get(cam_308, N.yaw, ref S[1140]), G_309);
return default(Val);
}
Val u_317 = J.M(J.M(v3_34, N.subVectors, ref S[1141], J.Get(l_311, N.T, ref S[1142]), J.Get(l_311, N.A, ref S[1143])), N.normalize, ref S[1144]);
Val feet_318 = J.M(J.M(v4_35, N.copy, ref S[1145], J.Get(l_311, N.T, ref S[1146])), N.addScaledVector, ref S[1147], u_317, HANDS_30);
Val t77 = J.M(pl_310, N.floorAt, ref S[1148], J.X(feet_318, ref S[1149]), J.Z(feet_318, ref S[1150]), (J.Yn(feet_318, ref S[1151]) + 0.3d), G_309);
Val gy_319 = J.Get(t77, N.gy, ref S[1152]);
Val on_320 = J.Get(t77, N.on, ref S[1153]);
if ((((J.N(gy_319) > (J.Yn(feet_318, ref S[1155]) - 0.05d)) && away_316) && J.T(on_320))) { } else if (((J.N(gy_319) > (J.Yn(feet_318, ref S[1157]) - 0.05d)) && away_316)) { _ = J.M(J.Get(l_311, N.T, ref S[1158]), N.copy, ref S[1159], (J.NN(out Val t78, J.Get(self, N.prevT, ref S[1160])) ? t78 : J.Get(l_311, N.T, ref S[1161])));
_ = J.M(J.Get(l_311, N.V, ref S[1162]), N.multiplyScalar, ref S[1163], (-0.3d));
_ = J.M(J.M(feet_318, N.copy, ref S[1164], J.Get(l_311, N.T, ref S[1165])), N.addScaledVector, ref S[1166], J.M(J.M(u_317, N.subVectors, ref S[1167], J.Get(l_311, N.T, ref S[1168]), J.Get(l_311, N.A, ref S[1169])), N.normalize, ref S[1170]), HANDS_30);
} else if (((J.N(gy_319) > (J.Yn(feet_318, ref S[1172]) - 0.05d)) && (J.Yn(J.Get(l_311, N.V, ref S[1175]), ref S[1176]) < 1d))) { _ = J.M(J.Get(pl_310, N.pos, ref S[1177]), N.set, ref S[1178], J.X(feet_318, ref S[1179]), gy_319, J.Z(feet_318, ref S[1180]));
_ = J.M(self, N.letGo, ref S[1181], false);
_ = J.Set(J.Get(pl_310, N.vel, ref S[1183]), N.y, ref S[1184], 0d);
_ = J.M(pl_310, N.update, ref S[1185], dt_306, (Val)J.O0().Spread(input_307).Put(N.pressed, (Val)J.O0()), J.Get(cam_308, N.yaw, ref S[1186]), G_309);
return default(Val);
}


_ = J.M(J.Get(pl_310, N.pos, ref S[1187]), N.copy, ref S[1188], feet_318);
_ = J.M(J.Get(pl_310, N.vel, ref S[1189]), N.copy, ref S[1190], J.Get(l_311, N.V, ref S[1191]));
_ = J.Set(self, N.last, ref S[1194], J.M(J.Get(pl_310, N.pos, ref S[1192]), N.clone, ref S[1193]));
_ = J.Set(self, N.prevT, ref S[1198], J.M((J.T(out Val t80, J.Get(self, N.prevT, ref S[1195])) ? t80 : (Val)new Three.Vector3()), N.copy, ref S[1196], J.Get(l_311, N.T, ref S[1197])));
double hs_321 = Lib.Hypot(J.Xn(J.Get(l_311, N.V, ref S[1199]), ref S[1200]), J.Zn(J.Get(l_311, N.V, ref S[1201]), ref S[1202]));
if ((hs_321 > 1d)) { double d_340 = (Lib.Atan2(J.Xn(J.Get(l_311, N.V, ref S[1203]), ref S[1204]), J.Zn(J.Get(l_311, N.V, ref S[1205]), ref S[1206])) - J.Gn(pl_310, N.yaw, ref S[1207]));
_ = (d_340 = Lib.Atan2(Lib.Sin(d_340), Lib.Cos(d_340)));
_ = J.Set(pl_310, N.yaw, ref S[1209], (J.Gn(pl_310, N.yaw, ref S[1208]) + (d_340 * Lib.Min(1d, (J.N(dt_306) * 6d)))));
}
double fwd_322 = (-((J.Xn(u_317, ref S[1210]) * Lib.Sin(J.Gn(pl_310, N.yaw, ref S[1211]))) + (J.Zn(u_317, ref S[1212]) * Lib.Cos(J.Gn(pl_310, N.yaw, ref S[1213])))));
double side_323 = (-((J.Xn(u_317, ref S[1214]) * Lib.Cos(J.Gn(pl_310, N.yaw, ref S[1215]))) - (J.Zn(u_317, ref S[1216]) * Lib.Sin(J.Gn(pl_310, N.yaw, ref S[1217])))));
double up_324 = (-J.Yn(u_317, ref S[1218]));
_ = J.M(pl_310, N.hangPose, ref S[1219], dt_306, G_309, Lib.Atan2(fwd_322, up_324), (-Lib.Atan2(side_323, up_324)));
_ = J.M(self, N.place, ref S[1220], l_311);
return default(Val);
}
public static Val Sway_42_here(Val self) { return (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[1221]), N.level, ref S[1222]), (Val)("sway")));
}
public static Val Sway_42_burn(Val self, Val l_341) { Val G_342 = J.Get(self, N.G, ref S[1223]);
if (J.T(J.Get(l_341, N.snag, ref S[1224]))) { _ = J.Set(l_341, N.snag, ref S[1225], Val.Null);
_ = J.Set(l_341, N.L, ref S[1229], Lib.Max(J.Gn(l_341, N.min, ref S[1226]), (J.N(J.Get(l_341, N.L, ref S[1227])) - J.N(J.Get(l_341, N.step, ref S[1228])))));
_ = J.M(J.Get(l_341, N.V, ref S[1230]), N.set, ref S[1231], 0d, 0d, 0d);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(l_341, N.T, ref S[1232]), N.clone, ref S[1233]), J.O(L19, 30d, 16747066d, 5d, 0.7d, 0.45d));
_ = J.M(G_342, N.hintOnce, ref S[1234], "sway-free", "Burnt free of the thorns: it swings now.", 6d);
if (J.T(J.Get(self, N.thornBush, ref S[1235]))) { _ = J.M(J.Get(J.Get(self, N.thornBush, ref S[1236]), N.scale, ref S[1237]), N.setScalar, ref S[1238], 0.6d);
}
_ = J.M(self, N.look, ref S[1239], l_341);
return default(Val);
}
if (((J.N(J.Get(l_341, N.L, ref S[1243])) - J.N(J.Get(l_341, N.step, ref S[1244]))) < (J.Gn(l_341, N.min, ref S[1245]) - 0.001d))) { _ = J.M(G_342, N.hintOnce, ref S[1246], "sway-min", "Burnt as short as it will go.", 5d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
return default(Val);
}
_ = J.Set(l_341, N.L, ref S[1249], (J.N(J.Get(l_341, N.L, ref S[1247])) - J.N(J.Get(l_341, N.step, ref S[1248]))));
_ = J.Set(l_341, N.lit, ref S[1250], 1.2d);
_ = J.Set(l_341, N.regT, ref S[1251], 0d);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(l_341, N.T, ref S[1252]), N.clone, ref S[1253]), J.O(L19, 24d, 16747066d, 4d, 0.6d, 0.4d));
_ = J.M(self, N.look, ref S[1254], l_341);
_ = J.M(G_342, N.hintOnce, ref S[1255], "sway-burn", "Fire burns a liana shorter, from its tip.", 6d);
return default(Val);
}
public static Val Sway_42_grow(Val self, Val l_343) { Val G_344 = J.Get(self, N.G, ref S[1256]);
if (J.T(J.Get(l_343, N.snag, ref S[1257]))) { _ = J.M(G_344, N.hintOnce, ref S[1258], "sway-snag-wet", "Water only soaks the thorns. Its tip is caught: burn it free.", 6d);
return default(Val);
}
if (J.Gt(J.Add(J.Get(l_343, N.L, ref S[1262]), J.Get(l_343, N.step, ref S[1263])), J.Add(J.Get(l_343, N.max, ref S[1264]), (Val)(0.001d)))) { _ = J.M(G_344, N.hintOnce, ref S[1265], "sway-max", "It will grow no longer.", 5d);
return default(Val);
}
_ = J.Set(l_343, N.L, ref S[1268], J.Add(J.Get(l_343, N.L, ref S[1266]), J.Get(l_343, N.step, ref S[1267])));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(l_343, N.T, ref S[1269]), N.clone, ref S[1270]), J.O(L19, 24d, 9097306d, 3d, 0.6d, 0.4d));
_ = J.M(self, N.look, ref S[1271], l_343);
_ = J.M(G_344, N.hintOnce, ref S[1272], "sway-grow", "Water grows a liana longer.", 6d);
return default(Val);
}
public static Val Sway_42_fireAt(Val self, Val pos_345, Val r_346) { Val on_349 = default(Val);
if (!J.T(J.M(self, N.here, ref S[1273]))) { return (Val)(false);
}
Val G_347 = J.Get(self, N.G, ref S[1274]);
Val S_348 = J.Get(J.Get(G_347, N.state, ref S[1275]), N.sway, ref S[1276]);
{ Arr t81 = J.It(J.Get(self, N.lamps, ref S[1277])); for (int it81 = 0; it81 < t81.n; it81++) { Val l_353 = t81.a[it81];
{ if ((!J.T(J.GetK(J.Get(S_348, N.lamps, ref S[1278]), J.Get(l_353, N.i, ref S[1279]))) && (J.N(J.M(pos_345, N.distanceTo, ref S[1283], J.Get(J.Get(l_353, N.lamp, ref S[1284]), N.top, ref S[1285]))) < J.N(J.Add((Val)(1.6d), r_346))))) { _ = J.M(self, N.lightLamp, ref S[1286], J.Get(l_353, N.i, ref S[1287]));
return (Val)(true);
}
} } }
on_349 = (J.NN(out Val t82, J.Get(J.Get(G_347, N.player, ref S[1288]), N.standingOn, ref S[1289])) ? J.Get(t82, N.sway, ref S[1290]) : default(Val));
bool mine_350(Val l_354) => (J.Eq(l_354, on_349) && !J.T(J.Get(l_354, N.basket, ref S[1291])));
Val best_351 = Val.Null;
Val bd_352 = (Val)(1000000000d);
{ Arr t83 = J.It(J.Get(self, N.lianas, ref S[1292])); for (int it83 = 0; it83 < t83.n; it83++) { Val l_355 = t83.a[it83];
{ if (((!J.Eq(l_355, J.Get(self, N.cur, ref S[1293])) && !mine_350(l_355)) && J.T(J.M(self, N.hit, ref S[1294], l_355, pos_345, r_346)))) { Val d_356 = J.M(self, N.near, ref S[1295], l_355, pos_345, (Val)new Three.Vector3());
if (J.Lt(d_356, bd_352)) { _ = (bd_352 = d_356);
_ = (best_351 = l_355);
}
}
} } }
if (J.T(best_351)) { _ = J.M(self, N.burn, ref S[1296], best_351);
return (Val)(true);
}
return (Val)(false);
}
public static Val Sway_42_waterAt(Val self, Val pos_357, Val r_358) { if (!J.T(J.M(self, N.here, ref S[1297]))) { return (Val)(false);
}
Val best_359 = Val.Null;
Val bd_360 = (Val)(1000000000d);
Val on_361 = (J.NN(out Val t84, J.Get(J.Get(J.Get(self, N.G, ref S[1298]), N.player, ref S[1299]), N.standingOn, ref S[1300])) ? J.Get(t84, N.sway, ref S[1301]) : default(Val));
{ Arr t85 = J.It(J.Get(self, N.lianas, ref S[1302])); for (int it85 = 0; it85 < t85.n; it85++) { Val l_362 = t85.a[it85];
{ if (((!J.Eq(l_362, J.Get(self, N.cur, ref S[1303])) && !(J.Eq(l_362, on_361) && !J.T(J.Get(l_362, N.basket, ref S[1304])))) && J.T(J.M(self, N.hit, ref S[1305], l_362, pos_357, J.Add(r_358, (Val)(0.3d)))))) { Val d_363 = J.M(self, N.near, ref S[1306], l_362, pos_357, (Val)new Three.Vector3());
if (J.Lt(d_363, bd_360)) { _ = (bd_360 = d_363);
_ = (best_359 = l_362);
}
}
} } }
if (J.T(best_359)) { _ = J.M(self, N.grow, ref S[1307], best_359);
return (Val)(true);
}
return (Val)(false);
}
public static Val Sway_42_gust(Val self, Val pl_364, Val f_365) { if ((!J.T(J.M(self, N.here, ref S[1308])) || J.T((J.NN(out Val t86, J.Get(J.Get(self, N.G, ref S[1309]), N.ray, ref S[1310])) ? J.Get(t86, N.riding, ref S[1311]) : default(Val))))) { return default(Val);
}
Val G_366 = J.Get(self, N.G, ref S[1312]);
Val p_367 = J.Get(pl_364, N.pos, ref S[1313]);
if (J.T(J.Get(self, N.cur, ref S[1314]))) { _ = J.Set(J.Tmp(out Val t87, J.Get(J.Get(self, N.cur, ref S[1315]), N.V, ref S[1316])), N.x, ref S[1319], (J.Xn(t87, ref S[1317]) + ((J.Xn(f_365, ref S[1318]) * GUST_V_29) * 0.8d)));
_ = J.Set(J.Tmp(out Val t88, J.Get(J.Get(self, N.cur, ref S[1320]), N.V, ref S[1321])), N.z, ref S[1324], (J.Zn(t88, ref S[1322]) + ((J.Zn(f_365, ref S[1323]) * GUST_V_29) * 0.8d)));
return default(Val);
}
Val on_368 = (J.NN(out Val t89, J.Get(pl_364, N.standingOn, ref S[1325])) ? J.Get(t89, N.sway, ref S[1326]) : default(Val));
if ((J.T(on_368) && J.T(J.Get(on_368, N.basket, ref S[1327])))) { _ = J.Set(J.Tmp(out Val t90, J.Get(on_368, N.V, ref S[1328])), N.x, ref S[1331], (J.Xn(t90, ref S[1329]) + (J.Xn(f_365, ref S[1330]) * GUST_V_29)));
_ = J.Set(J.Tmp(out Val t91, J.Get(on_368, N.V, ref S[1332])), N.z, ref S[1335], (J.Zn(t91, ref S[1333]) + (J.Zn(f_365, ref S[1334]) * GUST_V_29)));
_ = M_fx.burst_22(J.M(J.Get(on_368, N.T, ref S[1336]), N.clone, ref S[1337]), J.O(L19, 14d, 13629183d, 4d, 0.4d, 0.4d));
_ = J.M(G_366, N.hintOnce, ref S[1338], "sway-basket-gust", "The wind swings the basket the way you face.", 6d);
return default(Val);
}
Val best_369 = Val.Null;
double bd_370 = 1000000000d;
Val chest_371 = (Val)new Three.Vector3(J.X(p_367, ref S[1339]), (J.Yn(p_367, ref S[1340]) + 1d), J.Z(p_367, ref S[1341]));
{ Arr t92 = J.It(J.Get(self, N.lianas, ref S[1342])); for (int it92 = 0; it92 < t92.n; it92++) { Val l_373 = t92.a[it92];
{ if (J.T(J.Get(l_373, N.@fixed, ref S[1343]))) { continue;
}
Val q_374 = (Val)new Three.Vector3();
_ = J.M(self, N.near, ref S[1344], l_373, chest_371, q_374);
double dx_375 = (J.Xn(q_374, ref S[1345]) - J.Xn(p_367, ref S[1346]));
double dz_376 = (J.Zn(q_374, ref S[1347]) - J.Zn(p_367, ref S[1348]));
double d_377 = Lib.Hypot(dx_375, dz_376);
if (((((d_377 < 11d) && (d_377 < bd_370)) && (Math.Abs((J.Yn(q_374, ref S[1351]) - J.Yn(chest_371, ref S[1352]))) < 5d)) && ((d_377 < 2d) || ((((dx_375 * J.Xn(f_365, ref S[1355])) + (dz_376 * J.Zn(f_365, ref S[1356]))) / d_377) > 0.5d)))) { _ = (bd_370 = d_377);
_ = (best_369 = l_373);
}
} } }
Val l_372 = best_369;
if (!J.T(l_372)) { return default(Val);
}
if (J.T(J.Get(l_372, N.snag, ref S[1357]))) { _ = J.M(G_366, N.hintOnce, ref S[1358], "sway-snag", "Its tip is caught in the thorns, so it cannot swing. Burn it free.", 7d);
return default(Val);
}
_ = J.Set(J.Tmp(out Val t93, J.Get(l_372, N.V, ref S[1359])), N.x, ref S[1362], (J.Xn(t93, ref S[1360]) + (J.Xn(f_365, ref S[1361]) * GUST_V_29)));
_ = J.Set(J.Tmp(out Val t94, J.Get(l_372, N.V, ref S[1363])), N.z, ref S[1366], (J.Zn(t94, ref S[1364]) + (J.Zn(f_365, ref S[1365]) * GUST_V_29)));
_ = M_fx.burst_22(J.M(J.Get(l_372, N.T, ref S[1367]), N.clone, ref S[1368]), J.O(L21, 14d, 13629183d, 4d, 0.4d, 0.4d, true));
_ = J.M(G_366, N.hintOnce, ref S[1369], "sway-gust", "The wind swings a liana away from you; it swings back.", 6d);
return default(Val);
}
public static Val Sway_42_targets(Val self, Val consider_378, Val wantFire_379, Val wantWater_380) { Val G_381 = default(Val);
Val p_382 = default(Val);
if (!J.T(J.M(self, N.here, ref S[1370]))) { return default(Val);
}
G_381 = J.Get(self, N.G, ref S[1371]);
p_382 = J.Get(J.Get(G_381, N.player, ref S[1372]), N.pos, ref S[1373]);
Val k_383 = (J.T(wantFire_379) ? (Val)("ember") : (J.T(wantWater_380) ? (Val)("tide") : J.Get(J.Get(G_381, N.spells, ref S[1374]), N.kind, ref S[1375])));
Val S_384 = J.Get(J.Get(G_381, N.state, ref S[1376]), N.sway, ref S[1377]);
bool near_385(Val q_389, double r_390, double dy_391) => ((Lib.Hypot((J.Xn(q_389, ref S[1382]) - J.Xn(p_382, ref S[1383])), (J.Zn(q_389, ref S[1384]) - J.Zn(p_382, ref S[1385]))) < r_390) && (Math.Abs((J.Yn(q_389, ref S[1388]) - J.Yn(p_382, ref S[1389]))) < dy_391));
Val on_386 = (J.NN(out Val t95, J.Get(J.Get(G_381, N.player, ref S[1390]), N.standingOn, ref S[1391])) ? J.Get(t95, N.sway, ref S[1392]) : default(Val));
double up_387(Val q_392) => (Lib.Max(0d, (Lib.Atan2(Math.Abs(((J.Yn(q_392, ref S[1393]) - J.Yn(p_382, ref S[1394])) - 1d)), Lib.Hypot((J.Xn(q_392, ref S[1395]) - J.Xn(p_382, ref S[1396])), (J.Zn(q_392, ref S[1397]) - J.Zn(p_382, ref S[1398])))) - 0.45d)) * 1.4d);
Val mine_388() { Val f_393 = J.M(J.Get(G_381, N.player, ref S[1399]), N.facing, ref S[1400]);
return (Val)new Three.Vector3((J.Xn(p_382, ref S[1401]) + (J.Xn(f_393, ref S[1402]) * 0.9d)), (J.Yn(p_382, ref S[1403]) + 2.6d), (J.Zn(p_382, ref S[1404]) + (J.Zn(f_393, ref S[1405]) * 0.9d)));
}
if ((J.Eq(k_383, (Val)("ember")) || J.Eq(k_383, (Val)("fire")))) { { Arr t96 = J.It(J.Get(self, N.lamps, ref S[1406])); for (int it96 = 0; it96 < t96.n; it96++) { Val l_394 = t96.a[it96];
{ if ((!J.T(J.GetK(J.Get(S_384, N.lamps, ref S[1407]), J.Get(l_394, N.i, ref S[1408]))) && near_385(J.Get(J.Get(l_394, N.lamp, ref S[1409]), N.top, ref S[1410]), 30d, 16d))) { _ = J.C(consider_378, J.M(J.Get(J.Get(l_394, N.lamp, ref S[1411]), N.top, ref S[1412]), N.clone, ref S[1413]), (0.5d + up_387(J.Get(J.Get(l_394, N.lamp, ref S[1414]), N.top, ref S[1415]))));
}
} } }
if (((J.T(on_386) && J.T(J.Get(on_386, N.basket, ref S[1416]))) && ((J.N(J.Get(on_386, N.L, ref S[1420])) - J.N(J.Get(on_386, N.step, ref S[1421]))) >= (J.Gn(on_386, N.min, ref S[1422]) - 0.001d)))) { _ = J.C(consider_378, mine_388(), 0.7d);
}
{ Arr t97 = J.It(J.Get(self, N.lianas, ref S[1423])); for (int it97 = 0; it97 < t97.n; it97++) { Val l_395 = t97.a[it97];
{ if ((J.Eq(l_395, J.Get(self, N.cur, ref S[1424])) || J.Eq(l_395, on_386))) { continue;
}
Val a_396 = (J.T(J.Get(l_395, N.snag, ref S[1425])) ? J.M(J.M(J.Get(l_395, N.snag, ref S[1426]), N.clone, ref S[1427]), N.setY, ref S[1428], (J.Yn(J.Get(l_395, N.snag, ref S[1429]), ref S[1430]) + 0.4d)) : (J.T(J.Get(l_395, N.body, ref S[1431])) ? J.M(J.M(J.Get(l_395, N.T, ref S[1432]), N.clone, ref S[1433]), N.setY, ref S[1434], (J.Yn(J.Get(l_395, N.T, ref S[1435]), ref S[1436]) - 0.3d)) : J.M(J.Get(l_395, N.T, ref S[1437]), N.clone, ref S[1438])));
if ((near_385(a_396, 24d, 20d) && (J.T(J.Get(l_395, N.snag, ref S[1439])) || ((J.N(J.Get(l_395, N.L, ref S[1443])) - J.N(J.Get(l_395, N.step, ref S[1444]))) >= (J.Gn(l_395, N.min, ref S[1445]) - 0.001d))))) { _ = J.C(consider_378, a_396, ((J.T(J.Get(l_395, N.mark, ref S[1446])) ? 0.6d : (J.T(J.Get(l_395, N.snag, ref S[1447])) ? 0.3d : 0.02d)) + up_387(a_396)));
}
} } }
}
if ((J.Eq(k_383, (Val)("tide")) || J.Eq(k_383, (Val)("water")))) { if (((J.T(on_386) && J.T(J.Get(on_386, N.basket, ref S[1448]))) && J.Le(J.Add(J.Get(on_386, N.L, ref S[1452]), J.Get(on_386, N.step, ref S[1453])), J.Add(J.Get(on_386, N.max, ref S[1454]), (Val)(0.001d))))) { _ = J.C(consider_378, mine_388(), 0.7d);
}
{ Arr t98 = J.It(J.Get(self, N.lianas, ref S[1455])); for (int it98 = 0; it98 < t98.n; it98++) { Val l_397 = t98.a[it98];
{ if ((((J.Eq(l_397, J.Get(self, N.cur, ref S[1456])) || J.Eq(l_397, on_386)) || J.T(J.Get(l_397, N.snag, ref S[1457]))) || J.Gt(J.Add(J.Get(l_397, N.L, ref S[1461]), J.Get(l_397, N.step, ref S[1462])), J.Add(J.Get(l_397, N.max, ref S[1463]), (Val)(0.001d))))) { continue;
}
Val a_398 = (J.T(J.Get(l_397, N.body, ref S[1464])) ? J.M(J.M(J.Get(l_397, N.T, ref S[1465]), N.clone, ref S[1466]), N.setY, ref S[1467], (J.Yn(J.Get(l_397, N.T, ref S[1468]), ref S[1469]) - 0.3d)) : J.M(J.Get(l_397, N.T, ref S[1470]), N.clone, ref S[1471]));
if (near_385(a_398, 22d, 20d)) { _ = J.C(consider_378, a_398, (0.02d + up_387(a_398)));
}
} } }
}
return default(Val);
}
public static Val Sway_42_solidHit(Val self, Val pos_399) { if (!J.T(J.M(self, N.here, ref S[1472]))) { return (Val)(false);
}
{ Arr t99 = J.It(J.Get(self, N.lianas, ref S[1473])); for (int it99 = 0; it99 < t99.n; it99++) { Val l_400 = t99.a[it99];
{ if (J.Eq(l_400, J.Get(self, N.cur, ref S[1474]))) { continue;
}
Val q_401 = (Val)new Three.Vector3();
if (((J.N(J.M(self, N.near, ref S[1476], l_400, pos_399, q_401)) < 0.6d) && (J.N(J.M(q_401, N.distanceTo, ref S[1479], J.Get(l_400, N.T, ref S[1480]))) < 3d))) { return (Val)(true);
}
if ((J.T(J.Get(l_400, N.body, ref S[1481])) && (J.N(J.M(pos_399, N.distanceTo, ref S[1490], J.M(J.M(v4_35, N.copy, ref S[1491], J.Get(l_400, N.T, ref S[1492])), N.setY, ref S[1493], (J.Yn(J.Get(l_400, N.T, ref S[1494]), ref S[1495]) - (J.T(J.Get(l_400, N.basket, ref S[1496])) ? 0.8d : 0.4d))))) < (J.T(J.Get(l_400, N.basket, ref S[1497])) ? 1.7d : 1.4d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Sway_42_pound(Val self) { return default(Val);
}
public static Val Sway_42_interact(Val self) { return Val.Null;
}
public static Val Sway_42_lights(Val self) { return J.M(J.Get(self, N.lamps, ref S[1498]), N.map, ref S[1499], J.F1((_51, l_402) => J.Get(l_402, N.lamp, ref S[1500])));
}
public static Val Sway_42_lightLamp(Val self, Val i_403) { Val G_404 = J.Get(self, N.G, ref S[1501]);
Val S_405 = J.Get(J.Get(G_404, N.state, ref S[1502]), N.sway, ref S[1503]);
Val l_406 = J.GetK(J.Get(self, N.lamps, ref S[1504]), i_403);
if ((!J.T(l_406) || J.T(J.GetK(J.Get(S_405, N.lamps, ref S[1505]), i_403)))) { return default(Val);
}
_ = J.SetK(J.Get(S_405, N.lamps, ref S[1507]), i_403, 1d);
_ = J.M(J.Get(l_406, N.lamp, ref S[1508]), N.light, ref S[1509], G_404, true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(l_406, N.lamp, ref S[1510]), N.top, ref S[1511]), J.O(L22, 60d, 11071626d, 8d, 1.1d, 0.5d, 3d));
double n_407 = J.Len(J.M(J.Get(S_405, N.lamps, ref S[1512]), N.filter, ref S[1513], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[1514]), N.setProgress, ref S[1515], n_407);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_input.rumble_8(0.8d, 0.6d, 300d);
if ((n_407 < 3d)) { _ = J.M(J.Get(G_404, N.ui, ref S[1516]), N.banner, ref S[1517], "a lantern is lit", string.Concat(J.S(n_407), " of 3"), "Its glow finds the heart");
_ = J.M(J.Get(G_404, N.ui, ref S[1518]), N.objective, ref S[1519], string.Concat("Light the three canopy lanterns of Swaybough &nbsp; ", J.S(n_407), " / 3"), 9d);
} else { _ = J.M(J.Get(G_404, N.ui, ref S[1520]), N.banner, ref S[1521], "all three are lit", "The Bough Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_404, N.ui, ref S[1522]), N.objective, ref S[1523], "The Bough Heart is ready: go to it", 12d);
}
_ = J.M(G_404, N.save, ref S[1524]);
return default(Val);
}
public static Val Sway_42_restore(Val self) { Val G_408 = default(Val);
Val S_409 = default(Val);
G_408 = J.Get(self, N.G, ref S[1525]);
S_409 = J.Get(J.Get(G_408, N.state, ref S[1526]), N.sway, ref S[1527]);
_ = J.M(J.Get(self, N.lamps, ref S[1528]), N.forEach, ref S[1529], J.F2((_54, l_410, i_411) => { if (J.T(J.GetK(J.Get(S_409, N.lamps, ref S[1530]), i_411))) { _ = J.M(J.Get(l_410, N.lamp, ref S[1531]), N.light, ref S[1532], G_408, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[1533]), N.setProgress, ref S[1534], J.Len(J.M(J.Get(S_409, N.lamps, ref S[1535]), N.filter, ref S[1536], Lib.g_Boolean)));
return default(Val);
}
public static Val Sway_42_reset(Val self) { if (J.T(J.Get(self, N.cur, ref S[1537]))) { _ = J.M(self, N.letGo, ref S[1538], false);
}
{ Arr t101 = J.It(J.Get(self, N.lianas, ref S[1539])); for (int it101 = 0; it101 < t101.n; it101++) { Val l_412 = t101.a[it101];
{ _ = J.Set(l_412, N.L, ref S[1543], J.Set(l_412, N.Lc, ref S[1542], J.Get(J.Get(l_412, N.init, ref S[1540]), N.L, ref S[1541])));
_ = J.Set(l_412, N.snag, ref S[1549], (J.T(J.Get(J.Get(l_412, N.init, ref S[1544]), N.snag, ref S[1545])) ? J.M(J.Get(J.Get(l_412, N.init, ref S[1546]), N.snag, ref S[1547]), N.clone, ref S[1548]) : Val.Null));
_ = J.M(J.M(J.Get(l_412, N.T, ref S[1550]), N.copy, ref S[1551], J.Get(l_412, N.A, ref S[1552])), N.setY, ref S[1553], (J.Yn(J.Get(l_412, N.A, ref S[1554]), ref S[1555]) - J.N(J.Get(l_412, N.L, ref S[1556]))));
_ = J.M(J.Get(l_412, N.V, ref S[1557]), N.set, ref S[1558], 0d, 0d, 0d);
_ = J.M(self, N.look, ref S[1559], l_412);
_ = J.M(self, N.place, ref S[1560], l_412);
} } }
if (J.T(J.Get(self, N.thornBush, ref S[1561]))) { _ = J.M(J.Get(J.Get(self, N.thornBush, ref S[1562]), N.scale, ref S[1563]), N.setScalar, ref S[1564], 1d);
}
return default(Val);
}
public static Val Sway_42_clear(Val self, Val p_413, Val r_414) { Val near_415(Val q_416, double d_417) => (J.T(out Val t102, q_416) ? (Val)((Lib.Hypot((J.Xn(p_413, ref S[1569]) - J.Xn(q_416, ref S[1570])), (J.Zn(p_413, ref S[1571]) - J.Zn(q_416, ref S[1572]))) < J.N(J.Add((Val)(d_417), r_414)))) : t102);
if ((((J.T(near_415(J.Get(self, N.ash, ref S[1573]), 30d)) || J.T(near_415(J.Get(self, N.kingAt, ref S[1574]), 14d))) || J.T(near_415(J.M(self, N.Lp, ref S[1575], J.X(J.Get(M_world.SW_112, N.heart, ref S[1576]), ref S[1577]), J.Z(J.Get(M_world.SW_112, N.heart, ref S[1578]), ref S[1579])), 6d))) || J.T(near_415(J.Get(self, N.pimHut, ref S[1580]), 18d)))) { return (Val)(true);
}
if (((J.T(J.Get(self, N.eN, ref S[1581])) && (Math.Abs((J.Xn(p_413, ref S[1585]) - J.Xn(J.Get(self, N.eN, ref S[1586]), ref S[1587]))) < J.N(J.Add((Val)(9d), r_414)))) && (J.Zn(p_413, ref S[1591]) < J.N(J.Add((Val)((J.Zn(J.Get(self, N.eN, ref S[1592]), ref S[1593]) + 12d)), r_414))))) { return (Val)(true);
}
if (((J.T(J.Get(self, N.eW, ref S[1594])) && (Math.Abs((J.Zn(p_413, ref S[1598]) - J.Zn(J.Get(self, N.eW, ref S[1599]), ref S[1600]))) < J.N(J.Add((Val)(8d), r_414)))) && (J.Xn(p_413, ref S[1604]) < J.N(J.Add((Val)((J.Xn(J.Get(self, N.eW, ref S[1605]), ref S[1606]) + 10d)), r_414))))) { return (Val)(true);
}
return (Val)((Lib.Hypot((J.Xn(p_413, ref S[1615]) - J.Gn(J.Get(self, N.isl, ref S[1616]), N.cx, ref S[1617])), (J.Zn(p_413, ref S[1618]) - J.N(J.Add(J.Get(J.Get(self, N.isl, ref S[1619]), N.cz, ref S[1620]), (Val)((38d * J.N(J.Get(J.Get(self, N.isl, ref S[1621]), N.S, ref S[1622])))))))) < J.N(J.Add((Val)(12d), r_414))));
}
public static Val Sway_42_pimLevel(Val self) { return J.M(J.Get(self, N.planks, ref S[1623]), N.every, ref S[1624], J.F1((_59, l_418) => (Val)(((Math.Abs((J.N(J.Get(J.Get(l_418, N.pf, ref S[1628]), N.top, ref S[1629])) - J.Gn(self, N.pimY, ref S[1630]))) < 0.15d) && (Math.Abs((J.Gn(l_418, N.Lc, ref S[1633]) - J.N(J.Get(l_418, N.L, ref S[1634])))) < 0.01d)))));
}
public static Val Sway_42_update(Val self, Val dt_419) { Val p_423 = default(Val);
Val G_420 = J.Get(self, N.G, ref S[1635]);
_ = J.Set(self, N.t, ref S[1637], J.Add(J.Get(self, N.t, ref S[1636]), dt_419));
_ = J.M(J.Get(self, N.heart, ref S[1638]), N.update, ref S[1639], dt_419, G_420);
{ Arr t104 = J.It(J.Get(self, N.lamps, ref S[1640])); for (int it104 = 0; it104 < t104.n; it104++) { Val l_425 = t104.a[it104];
{ if (J.Is1(out Val t105, J.Get(l_425, N.lamp, ref S[1641])) && J.NN(out Val t106, J.Get(t105, N.update, ref S[1642]))) { _ = J.CS(t106, t105, dt_419, G_420); }
} } }
if (!J.T(J.M(self, N.here, ref S[1643]))) { if (J.T(J.Get(self, N.cur, ref S[1644]))) { _ = J.M(self, N.letGo, ref S[1645], false);
}
return default(Val);
}
Val S_421 = J.Get(J.Get(G_420, N.state, ref S[1646]), N.sway, ref S[1647]);
Val pl_422 = J.Get(G_420, N.player, ref S[1648]);
p_423 = J.Get(pl_422, N.pos, ref S[1649]);
if (J.T(J.Get(pl_422, N.grounded, ref S[1650]))) { _ = J.Set(self, N.chain, ref S[1651], 0d);
}
{ Arr t107 = J.It(J.Get(self, N.lianas, ref S[1652])); for (int it107 = 0; it107 < t107.n; it107++) { Val l_426 = t107.a[it107];
{ _ = J.Set(l_426, N.cool, ref S[1654], (J.Gn(l_426, N.cool, ref S[1653]) - J.N(dt_419)));
if (!J.Eq(l_426, J.Get(self, N.cur, ref S[1655]))) { _ = J.M(self, N.step, ref S[1656], l_426, dt_419);
}
if (((J.T(J.Get(l_426, N.regrow, ref S[1657])) && (J.N(J.Get(l_426, N.L, ref S[1660])) < (J.N(J.Get(l_426, N.L0, ref S[1661])) - 0.01d))) && (J.N(J.Set(l_426, N.regT, ref S[1666], J.Add(J.Get(l_426, N.regT, ref S[1665]), dt_419))) > J.Gn(l_426, N.regrow, ref S[1667])))) { _ = J.Set(l_426, N.L, ref S[1669], J.Get(l_426, N.L0, ref S[1668]));
_ = J.Set(l_426, N.regT, ref S[1670], 0d);
_ = M_fx.burst_22(J.M(J.Get(l_426, N.T, ref S[1671]), N.clone, ref S[1672]), J.O(L19, 20d, 9097306d, 3d, 0.6d, 0.4d));
_ = J.M(self, N.look, ref S[1673], l_426);
}
if ((J.N(J.Get(l_426, N.lit, ref S[1675])) > 0d)) { _ = J.Set(l_426, N.lit, ref S[1677], (J.N(J.Get(l_426, N.lit, ref S[1676])) - J.N(dt_419)));
_ = J.M(J.Get(J.Get(l_426, N.glow, ref S[1678]), N.scale, ref S[1679]), N.setScalar, ref S[1680], Lib.Max(0.01d, (J.N(J.Get(l_426, N.lit, ref S[1681])) * 2d)));
if ((Lib.Random() < (J.N(dt_419) * 12d))) { _ = M_fx.spawn_19(J.Get(l_426, N.T, ref S[1682]), J.O(L23, 0d, 1.5d, 0d), J.O(L24, 16747066d, 0.5d, 0.35d));
}
} else { _ = J.M(J.Get(J.Get(l_426, N.glow, ref S[1683]), N.scale, ref S[1684]), N.setScalar, ref S[1685], (J.T(J.Get(l_426, N.mark, ref S[1686])) ? (1.6d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1687])) * 12d)) * 0.5d)) : 0.01d));
}
if (!J.Eq(l_426, J.Get(self, N.cur, ref S[1688]))) { _ = J.M(self, N.place, ref S[1689], l_426);
}
} } }
_ = J.M(self, N.leaves, ref S[1690]);
if ((((!J.T(J.Get(self, N.cur, ref S[1691])) && !J.T(J.Get(pl_422, N.grounded, ref S[1692]))) && !J.T((J.NN(out Val t108, J.Get(G_420, N.ray, ref S[1693])) ? J.Get(t108, N.riding, ref S[1694]) : default(Val)))) && (J.N((J.T(out Val t110, J.Get(pl_422, N.airT, ref S[1696])) ? t110 : (Val)(0d))) > 0.1d))) { Val H_427 = J.M(v5_36, N.set, ref S[1697], J.X(p_423, ref S[1698]), ((J.Yn(p_423, ref S[1699]) + HANDS_30) - 0.25d), J.Z(p_423, ref S[1700]));
double hy_428 = J.Yn(H_427, ref S[1701]);
double hx_429 = J.Xn(H_427, ref S[1702]);
double hz_430 = J.Zn(H_427, ref S[1703]);
Val best_431 = Val.Null;
Val bd_432 = (Val)(GRAB_R_22);
double bdA_433 = 0d;
{ Arr t111 = J.It(J.Get(self, N.lianas, ref S[1704])); for (int it111 = 0; it111 < t111.n; it111++) { Val l_434 = t111.a[it111];
{ if ((((J.T(J.Get(l_434, N.snag, ref S[1705])) || J.T(J.Get(l_434, N.basket, ref S[1706]))) || J.T(J.Get(l_434, N.@fixed, ref S[1707]))) || (J.Gn(l_434, N.cool, ref S[1709]) > 0d))) { continue;
}
Val q_435 = (Val)new Three.Vector3();
Val d_436 = J.M(self, N.near, ref S[1710], l_434, J.M(v4_35, N.set, ref S[1711], hx_429, hy_428, hz_430), q_435);
double dA_437 = J.N(J.M(q_435, N.distanceTo, ref S[1712], J.Get(l_434, N.A, ref S[1713])));
if ((J.Lt(d_436, bd_432) && (dA_437 > 2d))) { _ = (bd_432 = d_436);
_ = (best_431 = l_434);
_ = (bdA_433 = dA_437);
}
} } }
if (J.T(best_431)) { _ = J.M(self, N.grab, ref S[1714], best_431, bdA_433);
}
}
if (((!J.T(J.Get(S_421, N.pim, ref S[1715])) && J.T(J.Get(self, N.planks, ref S[1716]))) && J.T(J.M(self, N.pimLevel, ref S[1717])))) { _ = J.Set(S_421, N.pim, ref S[1718], 1d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(J.At(J.Get(self, N.planks, ref S[1719]), 1d), N.T, ref S[1720]), N.clone, ref S[1721]), J.O(L19, 40d, 16769184d, 5d, 0.8d, 0.45d));
_ = J.M(G_420, N.save, ref S[1722]);
}
Val near_424(Val q_438, double r_439, double dy_440) => (J.T(out Val t112, (J.T(out Val t113, q_438) ? (Val)((Lib.Hypot((J.Xn(p_423, ref S[1727]) - J.Xn(q_438, ref S[1728])), (J.Zn(p_423, ref S[1729]) - J.Zn(q_438, ref S[1730]))) < r_439)) : t113)) ? (Val)((Math.Abs((J.Yn(p_423, ref S[1733]) - J.Yn(q_438, ref S[1734]))) < dy_440)) : t112);
if (J.T(J.M(J.Get(self, N.lianas, ref S[1735]), N.some, ref S[1736], J.F1((_62, l_441) => (J.T(out Val t114, (Val)((!J.T(J.Get(l_441, N.@fixed, ref S[1737])) && !J.T(J.Get(l_441, N.basket, ref S[1738]))))) ? near_424(J.Get(l_441, N.T, ref S[1739]), 7d, 10d) : t114))))) { _ = J.M(G_420, N.hintOnce, ref S[1740], "sway-vine", "A liana. Jump into it to catch hold, then swing.", 9d);
}
if ((!J.T(J.At(J.Get(S_421, N.lamps, ref S[1741]), 0d)) && J.T(near_424(J.Get(J.Get(self, N.lianaE, ref S[1742]), N.T, ref S[1743]), 12d, 14d)))) { _ = J.M(G_420, N.hintOnce, ref S[1744], "sway-east", "Burnt short: its tip is out of reach. Water grows a liana.", 10d);
}
if ((!J.T(J.At(J.Get(S_421, N.lamps, ref S[1745]), 1d)) && J.T(near_424(J.Get(J.Get(self, N.basket, ref S[1746]), N.T, ref S[1747]), 9d, 10d)))) { _ = J.M(G_420, N.hintOnce, ref S[1748], "sway-north", "A basket on a liana. Fire burns a liana shorter and lifts it; water lowers it.", 10d);
}
if ((!J.T(J.At(J.Get(S_421, N.lamps, ref S[1749]), 2d)) && J.T(near_424(J.Get(self, N.eW, ref S[1750]), 9d, 10d)))) { _ = J.M(G_420, N.hintOnce, ref S[1751], "sway-west", "Three lianas under the Bough Bridge. The first is caught in the thorns; the second is burnt short.", 10d);
}
if (((!J.T(J.Get(S_421, N.pim, ref S[1752])) && J.T(J.Get(self, N.planks, ref S[1753]))) && J.T(near_424(J.Get(J.At(J.Get(self, N.planks, ref S[1754]), 1d), N.T, ref S[1755]), 8d, 10d)))) { _ = J.M(G_420, N.hintOnce, ref S[1756], "sway-pim", "Pim's planks hang at the wrong heights. Water lowers a plank, fire raises it.", 9d);
}
return default(Val);
}
public static Val mulberry_43(double seed_442) { return Lib.Quick_dice(seed_442);
}
}
}

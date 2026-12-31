// Written by unity/tools/translate from src/lodestar.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_lodestar {
static readonly Site[] S = new Site[429];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
static readonly Lit L2 = new Lit(N.color, N.flatShading);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L4 = new Lit(N.socket, N.h, N.hot, N.bowl);
static readonly Lit L5 = new Lit(N.h);
static readonly Lit L6 = new Lit(N.held, N.only);
static readonly Lit L7 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L8 = new Lit(N.color);
static readonly Lit L9 = new Lit(N.only);
public static double F1_10;
public static double F2_11;
public static double TOP_12;
public static double R1_13;
public static double R2_14;
public static double RT_15;
public static double NEEDLE_R_16;
public static double ARM_R_17;
public static double DOCK_R_18;
public static double RUNG_H_19;
public static Val v3_20;
public static readonly Cls Lodestar_21 = new Cls("Lodestar");
static Arr kept187;
static Arr kept188;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; F1_10 = default(double); F2_11 = default(double); TOP_12 = default(double); R1_13 = default(double); R2_14 = default(double); RT_15 = default(double); NEEDLE_R_16 = default(double); ARM_R_17 = default(double); DOCK_R_18 = default(double); RUNG_H_19 = default(double); v3_20 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_dungeon.Init();
M_shaders.Init();
M_world.Init();
M_audio.Init();
M_fx.Init();
M_atlas.Init();
Main();
}
static Val Main() { Val self = default(Val);
F1_10 = 8d;
F2_11 = 15d;
TOP_12 = 25.2d;
R1_13 = 7d;
R2_14 = 7.6d;
RT_15 = 7.6d;
NEEDLE_R_16 = 1.4d;
ARM_R_17 = 7.6d;
DOCK_R_18 = 9d;
RUNG_H_19 = 3.4d;
v3_20 = (Val)new Three.Vector3();
Lodestar_21.Setup((Val)M_dungeon.Dungeon_16);
Lodestar_21.ctor = (Fn)J.F1(Lodestar_21_ctor).o;
Lodestar_21.Method(N.solidHit, J.F1(Lodestar_21_solidHit));
Lodestar_21.Method(N.terraAt, J.F1(Lodestar_21_terraAt));
Lodestar_21.Method(N.targets, J.F1(Lodestar_21_targets));
Lodestar_21.Method(N.update, J.F1(Lodestar_21_update));
Lodestar_21.Method(N.tick, J.F1(Lodestar_21_tick));
Lodestar_21.Method(N.guide, J.F1(Lodestar_21_guide));
Lodestar_21.Method(N.restoreMore, J.F0(Lodestar_21_restoreMore));
Lodestar_21.Method(N.prize, J.F0(Lodestar_21_prize));
return default(Val);
}
public static Val Lodestar_21_ctor(Val self, Val G_22) { Val Lo_23 = default(Val);
Val C_24 = default(Val);
double y0_25 = default(double);
Val lv_26 = default(Val);
Val ironM_30 = default(Val);
Val at_32 = default(Val);
Val n_36 = default(Val);
_ = M_dungeon.Dungeon_16_ctor(self, G_22, J.O(L0, "lstar", "lstar", "lode", "lode", "lode", "Lodestar", "The Lodestar", "east of Lodemoor", "Iron climbs to the star", "Reach the top of the Lodestar", "The Lodestar keeps the moor's rules: a cool stone pulls its iron, a hot one lets it go.", 5923442d, J.O(L1, "The Lodestar Brooch", "A golden beam stands over your next step", 16765562d)));
Lo_23 = J.Set(self, N.Lo, ref S[1], J.Get(G_22, N.lode, ref S[0]));
C_24 = J.Get(self, N.C, ref S[2]);
y0_25 = J.Gn(self, N.y0, ref S[3]);
lv_26 = J.Get(self, N.lv, ref S[4]);
Val L_27(double c_37) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, c_37, true)));
Val slateM_28 = L_27(4870754d);
Val darkM_29 = L_27(3027776d);
ironM_30 = L_27(6712440d);
Val brassM_31 = L_27(13148240d);
at_32 = J.F3((_3, a_38, b_39, y_40) => (Val)new Three.Vector3(((J.Xn(C_24, ref S[5]) + (J.Xn(J.Get(self, N.dir, ref S[6]), ref S[7]) * J.N(a_38))) + (J.Xn(J.Get(self, N.side, ref S[8]), ref S[9]) * J.N(b_39))), y_40, ((J.Zn(C_24, ref S[10]) + (J.Zn(J.Get(self, N.dir, ref S[11]), ref S[12]) * J.N(a_38))) + (J.Zn(J.Get(self, N.side, ref S[13]), ref S[14]) * J.N(b_39)))));
double ang_33(Val u_41) => Lib.Atan2(J.Zn(u_41, ref S[15]), J.Xn(u_41, ref S[16]));
_ = J.Set(self, N.at, ref S[17], at_32);
_ = J.Set(self, N.decks, ref S[18], J.A());
Val deck_34(Val p_42, double y_43, double r_44) { Val d_45 = J.O(L3, J.X(p_42, ref S[19]), J.Z(p_42, ref S[20]), r_44, y_43);
_ = J.M(J.Get(self, N.decks, ref S[21]), N.push, ref S[22], d_45);
_ = J.M(J.Get(Lo_23, N.decks, ref S[23]), N.push, ref S[24], d_45);
return d_45;
}
Val f1_35 = J.Set(self, N.f1, ref S[25], J.C(at_32, (-6d), 0d, (y0_25 + F1_10)));
_ = J.M(self, N.floor, ref S[26], f1_35, (y0_25 + F1_10), R1_13, 10143999d);
_ = deck_34(f1_35, (y0_25 + F1_10), R1_13);
{ Arr t1 = (kept187 ??= J.It(J.A(0.25d, 0.75d, 1.25d, 1.75d))); for (int it1 = 0; it1 < t1.n; it1++) { Val k_46 = t1.a[it1];
{ double a_47 = (J.N(k_46) * Math.PI);
double x_48 = (J.Xn(f1_35, ref S[27]) + (Lib.Cos(a_47) * 5.2d));
double z_49 = (J.Zn(f1_35, ref S[28]) + (Lib.Sin(a_47) * 5.2d));
Val c_50 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.7d, 0.9d, (F1_10 + 1d), 7d), slateM_28));
_ = J.M(J.Get(c_50, N.position, ref S[29]), N.set, ref S[30], x_48, (y0_25 + ((F1_10 - 1d) / 2d)), z_49);
_ = J.Set(c_50, N.castShadow, ref S[31], true);
_ = J.M(M_world.colliders_155, N.push, ref S[32], J.O(L3, x_48, z_49, 0.85d, ((y0_25 + F1_10) - 1.2d)));
} } }
{ Val B_52 = default(Val);
Val A_53 = default(Val);
double away_51 = ang_33((Val)new Three.Vector3((-J.Xn(J.Get(self, N.dir, ref S[33]), ref S[34])), 0d, (-J.Zn(J.Get(self, N.dir, ref S[35]), ref S[36]))));
B_52 = J.Set(self, N.liftB, ref S[39], J.M(Lo_23, N.mag, ref S[37], "lsB", J.C(at_32, (-13.2d), 0d, ((y0_25 + F1_10) - 1.25d)), J.O(L4, away_51, 0.9d, true, J.M(J.C(at_32, (-15.4d), (-3.8d), 0d), N.sub, ref S[38], J.C(at_32, (-13.2d), 0d, 0d)))));
_ = J.Set(B_52, N.dock, ref S[40], J.C(at_32, (-14.65d), 0d, ((y0_25 + F1_10) - 0.22d)));
A_53 = J.Set(self, N.liftA, ref S[42], J.M(Lo_23, N.mag, ref S[41], "lsA", J.C(at_32, (-16.6d), 3.6d, y0_25), J.O(L5, 3.4d)));
_ = J.Set(A_53, N.dock, ref S[43], J.C(at_32, (-14.65d), 0d, (y0_25 + 0.38d)));
_ = J.Set(self, N.lift, ref S[46], J.M(Lo_23, N.iron, ref S[44], "lsLift", "slab", J.Get(A_53, N.dock, ref S[45]), J.O(L6, A_53, J.F1((_6, m_54) => (Val)((J.Eq(m_54, A_53) || J.Eq(m_54, B_52)))))));
}
n_36 = J.Set(self, N.needle, ref S[47], J.C(at_32, 10.5d, 0d, y0_25));
_ = J.M(self, N.floor, ref S[48], J.M(J.M(n_36, N.clone, ref S[49]), N.setY, ref S[50], (y0_25 + F2_11)), (y0_25 + F2_11), R2_14, 10143999d);
_ = deck_34(n_36, (y0_25 + F2_11), R2_14);
{ double h_55 = (TOP_12 + 4.5d);
Val nd_56 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.CylinderGeometry((NEEDLE_R_16 * 0.7d), NEEDLE_R_16, h_55, 8d), slateM_28));
_ = J.M(J.Get(nd_56, N.position, ref S[51]), N.set, ref S[52], J.X(n_36, ref S[53]), (y0_25 + (h_55 / 2d)), J.Z(n_36, ref S[54]));
_ = J.Set(nd_56, N.castShadow, ref S[56], J.Set(nd_56, N.receiveShadow, ref S[55], true));
_ = J.M(M_world.colliders_155, N.push, ref S[57], J.O(L7, J.X(n_36, ref S[58]), J.Z(n_36, ref S[59]), (NEEDLE_R_16 + 0.1d), (y0_25 + h_55), (y0_25 - 2d)));
{ Arr t3 = J.It(J.A((F2_11 - 0.6d), (TOP_12 - 0.6d))); for (int it3 = 0; it3 < t3.n; it3++) { Val y_60 = t3.a[it3];
{ Val b_61 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.CylinderGeometry((NEEDLE_R_16 + 0.15d), (NEEDLE_R_16 + 0.15d), 0.5d, 8d), ironM_30));
_ = J.M(J.Get(b_61, N.position, ref S[60]), N.set, ref S[61], J.X(n_36, ref S[62]), J.Add((Val)(y0_25), y_60), J.Z(n_36, ref S[63]));
} } }
Val vm_57 = (Val)new Three.MeshBasicMaterial(J.O(L8, 8041727d));
{ Arr t4 = (kept188 ??= J.It(J.A(0d, 2.1d, 4.2d))); for (int it4 = 0; it4 < t4.n; it4++) { Val a_62 = t4.a[it4];
{ Val v_63 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.12d, (h_55 * 0.9d), 0.12d), vm_57));
_ = J.M(J.Get(v_63, N.position, ref S[64]), N.set, ref S[65], (J.Xn(n_36, ref S[66]) + ((Lib.Cos(J.N(a_62)) * NEEDLE_R_16) * 0.86d)), (y0_25 + (h_55 * 0.47d)), (J.Zn(n_36, ref S[67]) + ((Lib.Sin(J.N(a_62)) * NEEDLE_R_16) * 0.86d)));
} } }
Val star_58 = J.Set(self, N.star, ref S[68], J.C(lv_26, (Val)new Three.Group()));
_ = J.M(J.Get(star_58, N.position, ref S[69]), N.set, ref S[70], J.X(n_36, ref S[71]), ((y0_25 + h_55) + 1.2d), J.Z(n_36, ref S[72]));
{ double k_64 = 0d;
for (; (k_64 < 4d); k_64++) { { Val sp_65 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(1d, 0d), (J.T((k_64 % 2d)) ? brassM_31 : ironM_30));
_ = J.M(J.Get(sp_65, N.scale, ref S[73]), N.set, ref S[74], 0.35d, (2.2d - ((k_64 % 2d) * 0.7d)), 0.35d);
_ = J.Set(J.Get(sp_65, N.rotation, ref S[76]), N.z, ref S[77], ((k_64 * Math.PI) / 4d));
_ = J.M(star_58, N.add, ref S[78], sp_65);
} } }
Val sg_59 = M_fx.glowSprite_24((Val)(10143999d), 6d, 0.8d);
_ = J.M(star_58, N.add, ref S[79], sg_59);
_ = J.Set(self, N.starGlow, ref S[80], sg_59);
}
{ _ = J.Set(self, N.mark, ref S[81], J.C(at_32, (-1.2d), 0d, (y0_25 + F1_10)));
Val ring_66 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.5d, 0.16d, 6d, 24d), (Val)new Three.MeshBasicMaterial(J.O(L8, 10143999d))));
_ = J.Set(J.Get(ring_66, N.rotation, ref S[83]), N.x, ref S[84], (Math.PI / 2d));
_ = J.M(J.M(J.Get(ring_66, N.position, ref S[85]), N.copy, ref S[86], J.Get(self, N.mark, ref S[87])), N.setY, ref S[88], ((y0_25 + F1_10) + 0.06d));
_ = J.Set(self, N.markGlow, ref S[89], M_fx.glowSprite_24((Val)(10143999d), 2.5d, 0.5d));
_ = J.M(J.M(J.Get(J.Get(self, N.markGlow, ref S[90]), N.position, ref S[91]), N.copy, ref S[92], J.Get(self, N.mark, ref S[93])), N.setY, ref S[94], ((y0_25 + F1_10) + 0.4d));
_ = J.C(lv_26, J.Get(self, N.markGlow, ref S[95]));
Val pil_67 = J.F1((_7, m_69) => (Val)((!!J.T(J.Get(m_69, N.pillar, ref S[96])) && (Lib.Hypot((J.Xn(J.Get(m_69, N.pillar, ref S[105]), ref S[106]) - J.Xn(J.Get(self, N.mark, ref S[107]), ref S[108])), (J.Zn(J.Get(m_69, N.pillar, ref S[109]), ref S[110]) - J.Zn(J.Get(self, N.mark, ref S[111]), ref S[112]))) < 3d))));
Val off_68(double deg_70, double y_71) { double r_72 = ((deg_70 * Math.PI) / 180d);
return J.C(at_32, ((-1.2d) + (Lib.Cos(r_72) * 9d)), (Lib.Sin(r_72) * 9d), ((y0_25 + F1_10) + y_71));
}
_ = J.Set(self, N.stair, ref S[115], J.A(J.M(Lo_23, N.iron, ref S[113], "lsS0", "slab", off_68((-25d), 2.4d), J.O(L9, pil_67)), J.M(Lo_23, N.iron, ref S[114], "lsS1", "slab", off_68(25d, 4.6d), J.O(L9, pil_67))));
}
{ Val arm_73 = default(Val);
Val rs_74 = default(Val);
arm_73 = (Val)new Three.BoxGeometry(1d, 0.45d, 0.5d);
_ = J.Set(self, N.rungs, ref S[116], J.A());
_ = J.M(J.A((Math.PI / 2d), 0d, ((-Math.PI) / 2d), Math.PI), N.forEach, ref S[117], J.F2((_9, q_75, i_76) => { Val u_77 = (Val)new Three.Vector3(((J.Xn(J.Get(self, N.dir, ref S[118]), ref S[119]) * Lib.Cos(J.N(q_75))) + (J.Xn(J.Get(self, N.side, ref S[120]), ref S[121]) * Lib.Sin(J.N(q_75)))), 0d, ((J.Zn(J.Get(self, N.dir, ref S[122]), ref S[123]) * Lib.Cos(J.N(q_75))) + (J.Zn(J.Get(self, N.side, ref S[124]), ref S[125]) * Lib.Sin(J.N(q_75)))));
double top_78 = (((y0_25 + F2_11) + (J.N(i_76) * RUNG_H_19)) + (J.Eq(i_76, (Val)(3d)) ? ((TOP_12 - F2_11) - (3d * RUNG_H_19)) : 0d));
Val sp_79 = (Val)new Three.Vector3((J.Xn(n_36, ref S[126]) + (J.Xn(u_77, ref S[127]) * ARM_R_17)), (top_78 - 1.25d), (J.Zn(n_36, ref S[128]) + (J.Zn(u_77, ref S[129]) * ARM_R_17)));
bool hot_80 = J.Eq(i_76, (Val)(2d));
Val m_81 = J.M(Lo_23, N.mag, ref S[130], ("lsR" + J.S(i_76)), sp_79, J.O(L4, ang_33(u_77), 0.9d, hot_80, (hot_80 ? (Val)new Three.Vector3(((-J.Xn(u_77, ref S[131])) * 3.4d), 0d, ((-J.Zn(u_77, ref S[132])) * 3.4d)) : (Val)(false))));
_ = J.Set(m_81, N.dock, ref S[137], (Val)new Three.Vector3((J.Xn(n_36, ref S[133]) + (J.Xn(u_77, ref S[134]) * DOCK_R_18)), (top_78 - 0.22d), (J.Zn(n_36, ref S[135]) + (J.Zn(u_77, ref S[136]) * DOCK_R_18))));
_ = J.Set(m_81, N.rung, ref S[138], i_76);
_ = J.M(J.Get(self, N.rungs, ref S[139]), N.push, ref S[140], m_81);
Val b_82 = J.C(lv_26, (Val)new Three.Mesh(arm_73, ironM_30));
_ = J.Set(J.Get(b_82, N.scale, ref S[142]), N.x, ref S[143], (ARM_R_17 - NEEDLE_R_16));
_ = J.M(J.Get(b_82, N.position, ref S[144]), N.set, ref S[145], (J.Xn(n_36, ref S[146]) + ((J.Xn(u_77, ref S[147]) * (ARM_R_17 + NEEDLE_R_16)) / 2d)), (J.Yn(sp_79, ref S[148]) + 0.45d), (J.Zn(n_36, ref S[149]) + ((J.Zn(u_77, ref S[150]) * (ARM_R_17 + NEEDLE_R_16)) / 2d)));
_ = J.Set(J.Get(b_82, N.rotation, ref S[152]), N.y, ref S[153], (-ang_33(u_77)));
return default(Val);
}));
rs_74 = J.Get(self, N.rungs, ref S[154]);
_ = J.Set(self, N.ladder, ref S[158], J.M(Lo_23, N.iron, ref S[155], "lsLadder", "slab", J.Get(J.At(rs_74, 0d), N.dock, ref S[156]), J.O(L6, J.At(rs_74, 0d), J.F1((_10, m_83) => J.M(rs_74, N.includes, ref S[157], m_83)))));
}
{ Val T_84 = J.M(J.M(n_36, N.clone, ref S[159]), N.setY, ref S[160], (y0_25 + TOP_12));
_ = J.M(self, N.floor, ref S[161], T_84, (y0_25 + TOP_12), RT_15, 16765562d);
_ = deck_34(n_36, (y0_25 + TOP_12), RT_15);
_ = J.M(self, N.makeChest, ref S[162], J.C(at_32, (10.5d - 3.4d), 0d, (y0_25 + TOP_12)), 4864554d, 16765562d);
_ = J.M(self, N.beam, ref S[163], J.M(J.M(T_84, N.clone, ref S[164]), N.setY, ref S[165], ((y0_25 + TOP_12) + 6d)), 10143999d);
}
{ Val b_85 = J.Set(self, N.guideBeam, ref S[166], M_fx.lightBeam_29((Val)(16765562d), 60d, 1.6d));
_ = J.Set(J.Get(b_85, N.userData, ref S[168]), N.global, ref S[169], true);
_ = J.Set(b_85, N.visible, ref S[170], false);
_ = J.M(J.Get(G_22, N.scene, ref S[171]), N.add, ref S[172], b_85);
_ = J.Set(self, N.guideT, ref S[173], 0d);
_ = J.Set(self, N.guideAt, ref S[174], Val.Null);
}
return default(Val);
}
public static Val Lodestar_21_solidHit(Val self, Val pos_86) { if (!J.T(J.M(self, N.here, ref S[175]))) { return (Val)(false);
}
{ Arr t11 = J.It(J.Get(self, N.decks, ref S[176])); for (int it11 = 0; it11 < t11.n; it11++) { Val d_87 = t11.a[it11];
{ if ((((Lib.Hypot((J.Xn(pos_86, ref S[182]) - J.Xn(d_87, ref S[183])), (J.Zn(pos_86, ref S[184]) - J.Zn(d_87, ref S[185]))) < J.Gn(d_87, N.r, ref S[186])) && (J.Yn(pos_86, ref S[189]) < J.N(J.Add(J.Get(d_87, N.top, ref S[190]), (Val)(0.25d))))) && (J.Yn(pos_86, ref S[193]) > (J.N(J.Get(d_87, N.top, ref S[194])) - 0.9d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Lodestar_21_terraAt(Val self, Val t_88) { if (!J.T(J.M(self, N.here, ref S[195]))) { return (Val)(false);
}
Val m_89 = J.Get(self, N.mark, ref S[196]);
Val p_90 = J.Get(J.Get(J.Get(self, N.G, ref S[197]), N.player, ref S[198]), N.pos, ref S[199]);
if ((((Lib.Hypot((J.Xn(t_88, ref S[204]) - J.Xn(m_89, ref S[205])), (J.Zn(t_88, ref S[206]) - J.Zn(m_89, ref S[207]))) > 1.8d) || (Math.Abs((J.Yn(t_88, ref S[210]) - J.Yn(m_89, ref S[211]))) > 2.2d)) || (Math.Abs((J.Yn(p_90, ref S[214]) - J.Yn(m_89, ref S[215]))) > 3d))) { return (Val)(false);
}
_ = J.M(J.Get(J.Get(self, N.G, ref S[216]), N.spells, ref S[217]), N.stone, ref S[218], J.X(m_89, ref S[219]), J.Y(m_89, ref S[220]), J.Z(m_89, ref S[221]));
_ = J.M(J.Get(self, N.G, ref S[222]), N.hintOnce, ref S[223], "lstar-pillar", "Raw stone: the hanging slabs answer to it.", 6d);
return (Val)(true);
}
public static Val Lodestar_21_targets(Val self, Val consider_91) { if (!J.T(J.M(self, N.here, ref S[224]))) { return default(Val);
}
Val G_92 = J.Get(self, N.G, ref S[225]);
Val p_93 = J.Get(J.Get(G_92, N.player, ref S[226]), N.pos, ref S[227]);
Val m_94 = J.Get(self, N.mark, ref S[228]);
if (((J.Eq(J.Get(J.Get(G_92, N.spells, ref S[229]), N.kind, ref S[230]), (Val)("terra")) && (Lib.Hypot((J.Xn(m_94, ref S[235]) - J.Xn(p_93, ref S[236])), (J.Zn(m_94, ref S[237]) - J.Zn(p_93, ref S[238]))) < 9d)) && (Math.Abs((J.Yn(m_94, ref S[241]) - J.Yn(p_93, ref S[242]))) < 3d))) { _ = J.C(consider_91, J.M(J.M(m_94, N.clone, ref S[243]), N.setY, ref S[244], (J.Yn(m_94, ref S[245]) + 0.3d)), 0.8d);
}
return default(Val);
}
public static Val Lodestar_21_update(Val self, Val dt_95) { _ = J.M(self, N.guide, ref S[246], dt_95);
_ = M_dungeon.Dungeon_16_update(self, dt_95);
return default(Val);
}
public static Val Lodestar_21_tick(Val self, Val dt_96) { Val p_99 = default(Val);
Val G_97 = J.Get(self, N.G, ref S[247]);
Val Lo_98 = J.Get(self, N.Lo, ref S[248]);
p_99 = J.Get(J.Get(G_97, N.player, ref S[249]), N.pos, ref S[250]);
Val pl_100 = J.Get(G_97, N.player, ref S[251]);
double y0_101 = J.Gn(self, N.y0, ref S[252]);
Val rider_102 = J.M(Lo_98, N.rider, ref S[253]);
_ = J.Set(J.Tmp(out Val t12, J.Get(J.Get(self, N.star, ref S[254]), N.rotation, ref S[255])), N.y, ref S[257], (J.Yn(t12, ref S[256]) + (J.N(dt_96) * 0.6d)));
_ = J.Set(J.Get(J.Get(self, N.starGlow, ref S[261]), N.material, ref S[262]), N.opacity, ref S[263], (0.6d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[260])) * 2d)) * 0.2d)));
_ = J.Set(J.Get(J.Get(self, N.markGlow, ref S[267]), N.material, ref S[268]), N.opacity, ref S[269], (0.35d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[266])) * 3d)) * 0.15d)));
{ Val A_104 = J.Get(self, N.liftA, ref S[270]);
Val B_105 = J.Get(self, N.liftB, ref S[271]);
Val s_106 = J.Get(self, N.lift, ref S[272]);
Val atFoot_107 = (J.T(out Val t15, (J.T(out Val t16, J.Get(pl_100, N.grounded, ref S[273])) ? (Val)((J.Yn(p_99, ref S[275]) < (y0_101 + 3d))) : t16)) ? (Val)((Lib.Hypot((J.Xn(p_99, ref S[282]) - J.Xn(J.Get(A_104, N.dock, ref S[283]), ref S[284])), (J.Zn(p_99, ref S[285]) - J.Zn(J.Get(A_104, N.dock, ref S[286]), ref S[287]))) < 12d)) : t15);
if ((((J.T(atFoot_107) && !J.Eq(rider_102, s_106)) && !J.Eq(J.Get(s_106, N.held, ref S[288]), A_104)) && !J.T(J.Get(s_106, N.moving, ref S[289])))) { _ = J.Set(self, N.liftT, ref S[291], J.Add((J.T(out Val t17, J.Get(self, N.liftT, ref S[290])) ? t17 : (Val)(0d)), dt_96));
if ((J.N(J.Get(self, N.liftT, ref S[293])) > 3d)) { _ = J.Set(self, N.liftT, ref S[294], 0d);
_ = J.Set(A_104, N.hot, ref S[295], false);
_ = J.M(Lo_98, N.look, ref S[296], A_104);
_ = J.Set(B_105, N.hot, ref S[297], true);
if (J.NN(out Val t18, J.Get(B_105, N.bowl, ref S[298]))) { _ = J.M(t18, N.light, ref S[299], G_97, true); }
_ = J.M(Lo_98, N.look, ref S[300], B_105);
_ = J.M(Lo_98, N.home, ref S[301], s_106);
_ = J.Set(s_106, N.held, ref S[302], A_104);
_ = J.Set(A_104, N.held, ref S[303], s_106);
}
} else { _ = J.Set(self, N.liftT, ref S[304], 0d);
}
}
{ Val s_108 = J.Get(self, N.ladder, ref S[305]);
Val rs_109 = J.Get(self, N.rungs, ref S[306]);
Val onF2_110 = (J.T(out Val t19, (J.T(out Val t20, J.Get(pl_100, N.grounded, ref S[307])) ? (Val)((Math.Abs((J.Yn(p_99, ref S[309]) - (y0_101 + F2_11))) < 0.6d)) : t20)) ? (Val)((Lib.Hypot((J.Xn(p_99, ref S[316]) - J.Xn(J.Get(self, N.needle, ref S[317]), ref S[318])), (J.Zn(p_99, ref S[319]) - J.Zn(J.Get(self, N.needle, ref S[320]), ref S[321]))) < R2_14)) : t19);
if ((((J.T(onF2_110) && !J.Eq(rider_102, s_108)) && !J.Eq(J.Get(s_108, N.held, ref S[322]), J.At(rs_109, 0d))) && !J.T(J.Get(s_108, N.moving, ref S[323])))) { _ = J.Set(self, N.ladT, ref S[325], J.Add((J.T(out Val t21, J.Get(self, N.ladT, ref S[324])) ? t21 : (Val)(0d)), dt_96));
if ((J.N(J.Get(self, N.ladT, ref S[327])) > 3d)) { _ = J.Set(self, N.ladT, ref S[328], 0d);
{ Arr t22 = J.It(rs_109); for (int it22 = 0; it22 < t22.n; it22++) { Val m_111 = t22.a[it22];
{ _ = J.Set(m_111, N.hot, ref S[330], J.Eq(J.Get(m_111, N.rung, ref S[329]), (Val)(2d)));
if ((J.T(J.Get(m_111, N.bowl, ref S[331])) && J.T(J.Get(m_111, N.hot, ref S[332])))) { _ = J.M(J.Get(m_111, N.bowl, ref S[333]), N.light, ref S[334], G_97, true);
}
_ = J.M(Lo_98, N.look, ref S[335], m_111);
} } }
_ = J.M(Lo_98, N.home, ref S[336], s_108);
_ = J.Set(s_108, N.held, ref S[337], J.At(rs_109, 0d));
_ = J.Set(J.At(rs_109, 0d), N.held, ref S[338], s_108);
}
} else { _ = J.Set(self, N.ladT, ref S[339], 0d);
}
}
bool near_103(Val q_112, double r_113, double dy_114) => ((Lib.Hypot((J.Xn(p_99, ref S[344]) - J.Xn(q_112, ref S[345])), (J.Zn(p_99, ref S[346]) - J.Zn(q_112, ref S[347]))) < r_113) && (Math.Abs((J.Yn(p_99, ref S[350]) - J.Yn(q_112, ref S[351]))) < dy_114));
if ((near_103(J.Get(J.Get(self, N.lift, ref S[352]), N.pos, ref S[353]), 8d, 4d) && (J.Yn(p_99, ref S[355]) < (y0_101 + 3d)))) { _ = J.M(G_97, N.hintOnce, ref S[356], "lstar-lift", "The socket above this slab is hot from the fire below it. Cool it, then stand on the slab and heat the stone it rests at.", 11d);
}
if ((((J.Yn(p_99, ref S[358]) > ((y0_101 + F1_10) - 0.5d)) && (J.Yn(p_99, ref S[360]) < ((y0_101 + F1_10) + 2d))) && near_103(J.Get(self, N.f1, ref S[361]), (R1_13 + 1d), 3d))) { _ = J.M(G_97, N.hintOnce, ref S[362], "lstar-f1", "Two slabs hang under the floor above, too far to reach. They are old iron and answer only to raw stone: see the ring at the floor's edge.", 11d);
}
if (((J.Yn(p_99, ref S[364]) > ((y0_101 + F2_11) - 0.5d)) && near_103(J.Get(self, N.needle, ref S[365]), (R2_14 + 2d), 3d))) { _ = J.M(G_97, N.hintOnce, ref S[366], "lstar-f2", "Ride the slab at the first arm and heat the socket you are at: it goes on to the next. One arm burns from the fire below it.", 11d);
}
if ((((J.Eq(rider_102, J.Get(self, N.ladder, ref S[367])) && J.Eq(J.Get(J.Get(self, N.ladder, ref S[368]), N.held, ref S[369]), Val.Null)) && !J.T(J.Get(J.Get(self, N.ladder, ref S[370]), N.moving, ref S[371]))) && J.T(J.Get(J.At(J.Get(self, N.rungs, ref S[372]), 2d), N.hot, ref S[373])))) { _ = J.M(G_97, N.hintOnce, ref S[374], "lstar-stuck", "The next arm is hot. Cool it.", 6d);
}
return default(Val);
}
public static Val Lodestar_21_guide(Val self, Val dt_115) { Val G_116 = J.Get(self, N.G, ref S[375]);
Val b_117 = J.Get(self, N.guideBeam, ref S[376]);
if (((!J.T(J.Get(J.Get(self, N.S, ref S[377]), N.done, ref S[378])) || !J.T(J.Get(G_116, N.atlas, ref S[379]))) || J.T(J.Get(G_116, N.cut, ref S[380])))) { _ = J.Set(b_117, N.visible, ref S[381], false);
return default(Val);
}
if ((J.Set(self, N.guideT, ref S[385], (J.Gn(self, N.guideT, ref S[384]) - J.N(dt_115))) <= 0d)) { _ = J.Set(self, N.guideT, ref S[386], 0.5d);
Val nx_120 = J.M(J.Get(G_116, N.atlas, ref S[387]), N.next, ref S[388]);
_ = J.Set(self, N.guideAt, ref S[389], Val.Null);
if (J.T((J.NN(out Val t24, nx_120) ? J.Get(t24, N.at, ref S[390]) : default(Val)))) { Val lvl_121 = (J.Is1(out Val t25, J.Get(G_116, N.atlas, ref S[391])) && J.NN(out Val t26, J.Get(t25, N.near, ref S[392])) ? J.CS(t26, t25, J.Get(nx_120, N.at, ref S[393])) : default(Val));
if ((!J.T(lvl_121) || J.Eq(J.C(M_atlas.worldOfLevel_16, lvl_121), J.C(M_atlas.worldOfLevel_16, J.Get(G_116, N.level, ref S[394]))))) { _ = J.Set(self, N.guideAt, ref S[405], (J.T(J.Get(J.Get(nx_120, N.at, ref S[395]), N.clone, ref S[396])) ? J.M(J.Get(nx_120, N.at, ref S[397]), N.clone, ref S[398]) : (Val)new Three.Vector3(J.X(J.Get(nx_120, N.at, ref S[399]), ref S[400]), J.Y(J.Get(nx_120, N.at, ref S[401]), ref S[402]), J.Z(J.Get(nx_120, N.at, ref S[403]), ref S[404]))));
}
}
}
Val a_118 = J.Get(self, N.guideAt, ref S[406]);
Val p_119 = J.Get(J.Get(G_116, N.player, ref S[407]), N.pos, ref S[408]);
_ = J.Set(b_117, N.visible, ref S[417], (!!J.T(a_118) && (Lib.Hypot((J.Xn(a_118, ref S[413]) - J.Xn(p_119, ref S[414])), (J.Zn(a_118, ref S[415]) - J.Zn(p_119, ref S[416]))) > 10d)));
if (J.T(a_118)) { _ = J.M(J.Get(b_117, N.position, ref S[418]), N.set, ref S[419], J.X(a_118, ref S[420]), J.Y(a_118, ref S[421]), J.Z(a_118, ref S[422]));
}
return default(Val);
}
public static Val Lodestar_21_restoreMore(Val self) { if (J.T(J.Get(J.Get(self, N.S, ref S[423]), N.done, ref S[424]))) { _ = J.Set(self, N.guideT, ref S[425], 0d);
}
return default(Val);
}
public static Val Lodestar_21_prize(Val self) { _ = J.M(J.Get(J.Get(self, N.G, ref S[426]), N.ui, ref S[427]), N.hint, ref S[428], "A golden beam now stands over your next step, wherever it is.", 7d);
return default(Val);
}
}
}

// Written by unity/tools/translate from src/gyre.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_gyre {
static readonly Site[] S = new Site[510];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
static readonly Lit L2 = new Lit(N.color, N.flatShading);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L4 = new Lit(N.color);
static readonly Lit L5 = new Lit(N.eye);
static readonly Lit L6 = new Lit(N.turn, N.bare);
static readonly Lit L7 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L9 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L10 = new Lit(N.a, N.b, N.w);
static readonly Lit L11 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L12 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L13 = new Lit(N.x, N.y, N.z);
static readonly Lit L14 = new Lit(N.color, N.life, N.size);
public static double F1_12;
public static double F2_13;
public static double TOP_14;
public static double RUN_15;
public static double PLANK_16;
public static double FALL_T_17;
public static double LIFT_18;
public static Val v3_19;
public static readonly Cls Gyre_21 = new Cls("Gyre");
static Arr kept147;
static Arr kept148;
static Arr kept149;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; F1_12 = default(double); F2_13 = default(double); TOP_14 = default(double); RUN_15 = default(double); PLANK_16 = default(double); FALL_T_17 = default(double); LIFT_18 = default(double); v3_19 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_dungeon.Init();
M_shaders.Init();
M_world.Init();
M_audio.Init();
M_fx.Init();
M_input.Init();
M_entities.Init();
Main();
}
static Val Main() { Val self = default(Val);
F1_12 = 6d;
F2_13 = 12d;
TOP_14 = 17.5d;
RUN_15 = 10d;
PLANK_16 = Lib.Hypot(RUN_15, F1_12);
FALL_T_17 = 1.1d;
LIFT_18 = 11d;
v3_19 = (Val)new Three.Vector3();
Gyre_21.Setup((Val)M_dungeon.Dungeon_16);
Gyre_21.ctor = (Fn)J.F1(Gyre_21_ctor).o;
Gyre_21.Method(N.prize, J.F0(Gyre_21_prize));
Gyre_21.Method(N.restoreMore, J.F0(Gyre_21_restoreMore));
Gyre_21.Method(N.dropBridge, J.F1(Gyre_21_dropBridge));
Gyre_21.Method(N.layRamp, J.F0(Gyre_21_layRamp));
Gyre_21.Method(N.inPlank, J.F1(Gyre_21_inPlank));
Gyre_21.Method(N.fireAt, J.F2(Gyre_21_fireAt));
Gyre_21.Method(N.waterAt, J.F1(Gyre_21_waterAt));
Gyre_21.Method(N.solidHit, J.F1(Gyre_21_solidHit));
Gyre_21.Method(N.targets, J.F2(Gyre_21_targets));
Gyre_21.Method(N.tick, J.F1(Gyre_21_tick));
return default(Val);
}
public static Val Gyre_21_ctor(Val self, Val G_23) { Val C_25 = default(Val);
double y0_26 = default(double);
Val dir_27 = default(Val);
Val side_28 = default(Val);
_ = M_dungeon.Dungeon_16_ctor(self, G_23, J.O(L0, "gyre", "rgyre", "ring", "ring", "ring", "Gyre", "The Gyre", "east of Ringwold", "Every door is a ring", "Reach the top of the Gyre", "Nothing climbs the Gyre but through its rings.", 9079456d, J.O(L1, "The Gyre Band", "One more jump in the air, everywhere", 12101887d)));
Val R_24 = J.Set(self, N.R, ref S[1], J.Get(G_23, N.ring, ref S[0]));
C_25 = J.Get(self, N.C, ref S[2]);
y0_26 = J.Gn(self, N.y0, ref S[3]);
dir_27 = J.Get(self, N.dir, ref S[4]);
side_28 = J.Get(self, N.side, ref S[5]);
Val at_29(double a_43, double b_44, double y_45) => J.M(J.M(J.M(J.M(C_25, N.clone, ref S[6]), N.addScaledVector, ref S[7], dir_27, a_43), N.addScaledVector, ref S[8], side_28, b_44), N.setY, ref S[9], (y0_26 + y_45));
Val wood_30 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 6965808d, true)));
Val iron_31 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 3816004d, true)));
Val deck_32(Val p_46, double r_47) { _ = J.M(self, N.floor, ref S[10], p_46, J.Y(p_46, ref S[11]), r_47, 12101887d);
double h_48 = (J.Yn(p_46, ref S[12]) - y0_26);
Val col_49 = J.M(self, N.lv, ref S[13], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.4d, 1.8d, h_48, 10d), J.Get(self, N.stoneM, ref S[14])));
_ = J.M(J.M(J.Get(col_49, N.position, ref S[15]), N.copy, ref S[16], p_46), N.setY, ref S[17], ((y0_26 + (h_48 / 2d)) - 0.6d));
_ = J.Set(col_49, N.castShadow, ref S[18], true);
_ = J.M(M_world.colliders_155, N.push, ref S[19], J.O(L3, J.X(p_46, ref S[20]), J.Z(p_46, ref S[21]), 1.6d, (J.Yn(p_46, ref S[22]) - 0.8d)));
return default(Val);
}
Val ground_33(Val p_50) { _ = J.Set(p_50, N.y, ref S[25], M_world.groundAt_145(J.Xn(p_50, ref S[23]), J.Zn(p_50, ref S[24]), (y0_26 + 3d)));
return p_50;
}
_ = J.Set(self, N.f1, ref S[26], at_29((-2d), (-6d), F1_12));
_ = deck_32(J.Get(self, N.f1, ref S[27]), 5d);
_ = J.Set(self, N.f2, ref S[28], at_29(8d, 6d, F2_13));
_ = deck_32(J.Get(self, N.f2, ref S[29]), 5d);
_ = J.Set(self, N.T, ref S[30], at_29((-6d), 10d, TOP_14));
_ = deck_32(J.Get(self, N.T, ref S[31]), 6d);
_ = J.M(self, N.beam, ref S[32], J.Get(self, N.T, ref S[33]), 12101887d);
Val out_34 = J.M(J.M(dir_27, N.clone, ref S[34]), N.negate, ref S[35]);
_ = J.Set(self, N.hinge, ref S[39], J.M(J.M(J.Get(self, N.f1, ref S[36]), N.clone, ref S[37]), N.addScaledVector, ref S[38], out_34, 5d));
_ = J.Set(self, N.foot, ref S[43], ground_33(J.M(J.M(J.Get(self, N.hinge, ref S[40]), N.clone, ref S[41]), N.addScaledVector, ref S[42], out_34, RUN_15)));
{ Val g_51 = J.M(self, N.lv, ref S[44], (Val)new Three.Group());
_ = J.M(J.Get(g_51, N.position, ref S[45]), N.copy, ref S[46], J.Get(self, N.hinge, ref S[47]));
_ = J.Set(J.Get(g_51, N.rotation, ref S[49]), N.y, ref S[50], yawOf_20(out_34));
Val p_52 = (Val)new Three.Group();
_ = J.M(g_51, N.add, ref S[51], p_52);
_ = J.Set(self, N.plank, ref S[52], p_52);
Val board_53 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(4.2d, PLANK_16, 0.4d), wood_30);
_ = J.M(J.Get(board_53, N.position, ref S[53]), N.set, ref S[54], 0d, (PLANK_16 / 2d), 0.2d);
_ = J.Set(board_53, N.castShadow, ref S[56], J.Set(board_53, N.receiveShadow, ref S[55], true));
_ = J.M(p_52, N.add, ref S[57], board_53);
{ double k_54 = 1d;
for (; (k_54 < 6d); k_54++) { { Val band_55 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(4.3d, 0.18d, 0.5d), iron_31);
_ = J.M(J.Get(band_55, N.position, ref S[58]), N.set, ref S[59], 0d, ((PLANK_16 * k_54) / 6d), 0.2d);
_ = J.M(p_52, N.add, ref S[60], band_55);
} } }
{ Arr t2 = (kept147 ??= J.It(J.A((-1d), 1d))); for (int it2 = 0; it2 < t2.n; it2++) { Val e_56 = t2.a[it2];
{ Val rail_57 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.2d, PLANK_16, 0.55d), iron_31);
_ = J.M(J.Get(rail_57, N.position, ref S[61]), N.set, ref S[62], (J.N(e_56) * 2.05d), (PLANK_16 / 2d), 0.2d);
_ = J.M(p_52, N.add, ref S[63], rail_57);
} } }
{ Arr t3 = (kept148 ??= J.It(J.A((-1d), 1d))); for (int it3 = 0; it3 < t3.n; it3++) { Val e_58 = t3.a[it3];
{ Val hp_59 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.3d, 0.3d, 0.6d, 8d), iron_31);
_ = J.Set(J.Get(hp_59, N.rotation, ref S[65]), N.z, ref S[66], (Math.PI / 2d));
_ = J.M(J.Get(hp_59, N.position, ref S[67]), N.set, ref S[68], (J.N(e_58) * 1.6d), 0d, 0.2d);
_ = J.M(g_51, N.add, ref S[69], hp_59);
} } }
}
_ = J.Set(self, N.post, ref S[74], J.M(J.M(J.M(J.Get(self, N.f1, ref S[70]), N.clone, ref S[71]), N.addScaledVector, ref S[72], out_34, 3.4d), N.addScaledVector, ref S[73], side_28, 1.6d));
{ Val m_60 = J.M(self, N.lv, ref S[75], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.22d, 0.28d, 2.4d, 6d), wood_30));
_ = J.M(J.M(J.Get(m_60, N.position, ref S[76]), N.copy, ref S[77], J.Get(self, N.post, ref S[78])), N.setY, ref S[79], ((F1_12 + y0_26) + 1.2d));
_ = J.M(M_world.colliders_155, N.push, ref S[80], J.O(L3, J.X(J.Get(self, N.post, ref S[81]), ref S[82]), J.Z(J.Get(self, N.post, ref S[83]), ref S[84]), 0.3d, (J.Yn(J.Get(self, N.post, ref S[85]), ref S[86]) + 2.4d)));
}
{ Val a_61 = J.M(J.M(J.Get(self, N.post, ref S[87]), N.clone, ref S[88]), N.setY, ref S[89], (J.Yn(J.Get(self, N.post, ref S[90]), ref S[91]) + 2.2d));
Val b_62 = J.M(J.M(J.M(J.M(J.Get(self, N.hinge, ref S[92]), N.clone, ref S[93]), N.addScaledVector, ref S[94], dir_27, 0.3d), N.addScaledVector, ref S[95], side_28, 1.2d), N.setY, ref S[96], (J.Yn(J.Get(self, N.hinge, ref S[97]), ref S[98]) + 3.2d));
double L_63 = J.N(J.M(a_61, N.distanceTo, ref S[99], b_62));
Val rope_64 = J.M(self, N.lv, ref S[100], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.07d, 0.07d, L_63, 5d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L4, 13152392d)))));
_ = J.M(J.M(J.M(J.Get(rope_64, N.position, ref S[101]), N.copy, ref S[102], a_61), N.add, ref S[103], b_62), N.multiplyScalar, ref S[104], 0.5d);
_ = J.M(rope_64, N.lookAt, ref S[105], b_62);
_ = J.M(rope_64, N.rotateX, ref S[106], (Math.PI / 2d));
_ = J.Set(self, N.rope, ref S[107], rope_64);
_ = J.Set(self, N.ropeP, ref S[110], J.M(J.M(a_61, N.clone, ref S[108]), N.lerp, ref S[109], b_62, 0.5d));
}
_ = J.Set(self, N.e1, ref S[112], J.M(R_24, N.addRing, ref S[111], ground_33(at_29((-13d), 3.5d, 0d)), yawOf_20(out_34), J.O(L5, true)));
Val e1b_35 = J.M(J.M(J.M(J.Get(self, N.f1, ref S[113]), N.clone, ref S[114]), N.addScaledVector, ref S[115], side_28, 2.6d), N.addScaledVector, ref S[116], dir_27, 0.4d);
_ = J.Set(self, N.e1b, ref S[122], J.M(R_24, N.addRing, ref S[117], e1b_35, yawOf_20(J.M(J.M(J.M(J.Get(self, N.ropeP, ref S[118]), N.clone, ref S[119]), N.sub, ref S[120], e1b_35), N.setY, ref S[121], 0d)), J.O(L5, true)));
_ = J.M(R_24, N.link, ref S[123], J.Get(self, N.e1, ref S[124]), J.Get(self, N.e1b, ref S[125]), 16751194d);
_ = J.M(J.Get(R_24, N.wanted, ref S[126]), N.push, ref S[127], J.F2((_5, kind_65, B_66) => (((J.Eq(kind_65, (Val)("fire")) && J.Eq(B_66, J.Get(self, N.e1b, ref S[128]))) && !J.T(J.Get(J.Get(self, N.S, ref S[129]), N.bridge, ref S[130]))) ? J.A(J.Get(self, N.ropeP, ref S[131])) : J.A())));
Val q_36 = J.M(J.M(J.M(J.M(J.Get(self, N.f1, ref S[132]), N.clone, ref S[133]), N.sub, ref S[134], J.Get(self, N.f2, ref S[135])), N.setY, ref S[136], 0d), N.normalize, ref S[137]);
Val qp_37 = (Val)new Three.Vector3((-J.Zn(q_36, ref S[138])), 0d, J.X(q_36, ref S[139]));
_ = J.Set(self, N.q, ref S[140], q_36);
_ = J.Set(self, N.r1, ref S[146], J.M(R_24, N.addRing, ref S[141], J.M(J.M(J.M(J.Get(self, N.f1, ref S[142]), N.clone, ref S[143]), N.addScaledVector, ref S[144], dir_27, 2.4d), N.addScaledVector, ref S[145], side_28, (-0.6d)), yawOf_20(out_34)));
_ = J.Set(self, N.r1b, ref S[151], J.M(R_24, N.addRing, ref S[147], J.M(J.M(J.Get(self, N.f2, ref S[148]), N.clone, ref S[149]), N.addScaledVector, ref S[150], q_36, 5.4d), yawOf_20(q_36), J.O(L6, true, true)));
_ = J.M(R_24, N.link, ref S[152], J.Get(self, N.r1, ref S[153]), J.Get(self, N.r1b, ref S[154]), 12101887d);
{ Val hub_67 = J.M(self, N.lv, ref S[155], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1d, 1.1d, 0.3d, 14d), iron_31));
_ = J.M(J.M(J.M(J.Get(hub_67, N.position, ref S[156]), N.copy, ref S[157], J.Get(self, N.f2, ref S[158])), N.addScaledVector, ref S[159], q_36, 4.5d), N.setY, ref S[160], (J.Yn(J.Get(self, N.f2, ref S[161]), ref S[162]) + 0.05d));
_ = J.M(J.Get(G_23, N.platforms, ref S[163]), N.push, ref S[164], J.O(L7, J.X(J.Get(hub_67, N.position, ref S[165]), ref S[166]), J.Z(J.Get(hub_67, N.position, ref S[167]), ref S[168]), 0.95d, J.Y(J.Get(self, N.f2, ref S[169]), ref S[170]), (J.Yn(J.Get(self, N.f2, ref S[171]), ref S[172]) - 0.4d), true));
{ Arr t5 = (kept149 ??= J.It(J.A((-1d), 1d))); for (int it5 = 0; it5 < t5.n; it5++) { Val e_68 = t5.a[it5];
{ Val a_69 = J.M(J.M(J.M(J.Get(self, N.f2, ref S[173]), N.clone, ref S[174]), N.addScaledVector, ref S[175], q_36, 3.2d), N.addScaledVector, ref S[176], qp_37, (J.N(e_68) * 1.6d));
Val b_70 = J.M(J.M(J.M(J.Get(self, N.f2, ref S[177]), N.clone, ref S[178]), N.addScaledVector, ref S[179], q_36, 5.6d), N.addScaledVector, ref S[180], qp_37, (J.N(e_68) * 2.5d));
double L_71 = J.N(J.M(a_69, N.distanceTo, ref S[181], b_70));
Val m_72 = J.M(self, N.lv, ref S[182], (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.3d, 0.35d, L_71), iron_31));
_ = J.M(J.M(J.M(J.M(J.Get(m_72, N.position, ref S[183]), N.copy, ref S[184], a_69), N.add, ref S[185], b_70), N.multiplyScalar, ref S[186], 0.5d), N.setY, ref S[187], (J.Yn(J.Get(self, N.f2, ref S[188]), ref S[189]) - 0.4d));
_ = J.M(m_72, N.lookAt, ref S[190], J.X(b_70, ref S[191]), (J.Yn(J.Get(self, N.f2, ref S[192]), ref S[193]) - 0.4d), J.Z(b_70, ref S[194]));
} } }
}
_ = J.Set(self, N.e2, ref S[200], J.M(R_24, N.addRing, ref S[195], J.M(J.M(J.M(J.Get(self, N.f1, ref S[196]), N.clone, ref S[197]), N.addScaledVector, ref S[198], out_34, 1d), N.addScaledVector, ref S[199], side_28, (-3.6d)), yawOf_20(side_28), J.O(L5, true)));
Val e2b_38 = J.M(J.M(J.M(J.Get(self, N.f2, ref S[201]), N.clone, ref S[202]), N.addScaledVector, ref S[203], q_36, (-1.6d)), N.addScaledVector, ref S[204], qp_37, 2.6d);
_ = J.Set(self, N.e2b, ref S[211], J.M(R_24, N.addRing, ref S[205], e2b_38, yawOf_20(J.M(J.M(J.M(J.Get(J.Get(self, N.r1b, ref S[206]), N.@base, ref S[207]), N.clone, ref S[208]), N.sub, ref S[209], e2b_38), N.setY, ref S[210], 0d)), J.O(L5, true)));
_ = J.M(R_24, N.link, ref S[212], J.Get(self, N.e2, ref S[213]), J.Get(self, N.e2b, ref S[214]), 10152191d);
Val w_39 = J.M(J.M(J.M(J.M(dir_27, N.clone, ref S[215]), N.multiplyScalar, ref S[216], 0.99d), N.addScaledVector, ref S[217], side_28, 0.15d), N.normalize, ref S[218]);
_ = J.Set(self, N.w, ref S[219], w_39);
_ = J.Set(self, N.chim, ref S[224], J.M(J.M(J.M(J.Get(self, N.f2, ref S[220]), N.clone, ref S[221]), N.addScaledVector, ref S[222], w_39, 7.2d), N.setY, ref S[223], y0_26));
{ double h_73 = 9d;
Val m_74 = J.M(self, N.lv, ref S[225], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.1d, 1.5d, h_73, 9d), J.Get(self, N.stoneM, ref S[226])));
_ = J.M(J.M(J.Get(m_74, N.position, ref S[227]), N.copy, ref S[228], J.Get(self, N.chim, ref S[229])), N.setY, ref S[230], ((y0_26 + (h_73 / 2d)) - 0.3d));
_ = J.Set(m_74, N.castShadow, ref S[231], true);
_ = J.M(M_world.colliders_155, N.push, ref S[232], J.O(L3, J.X(J.Get(self, N.chim, ref S[233]), ref S[234]), J.Z(J.Get(self, N.chim, ref S[235]), ref S[236]), 1.3d, (y0_26 + h_73)));
_ = J.Set(self, N.bowl, ref S[241], J.New((Val)M_entities.Brazier_59, "gyre", J.M(J.M(J.Get(self, N.chim, ref S[237]), N.clone, ref S[238]), N.setY, ref S[239], (y0_26 + h_73)), J.Get(G_23, N.scene, ref S[240])));
_ = J.Set(J.Get(J.Get(J.Get(self, N.bowl, ref S[245]), N.obj, ref S[246]), N.userData, ref S[247]), N.level, ref S[248], "ring");
_ = J.Set(self, N.bowlTop, ref S[249], ((y0_26 + h_73) + 2.6d));
}
Val cp_40 = J.M(J.M(J.M(J.Get(self, N.f2, ref S[250]), N.clone, ref S[251]), N.addScaledVector, ref S[252], w_39, 11.5d), N.setY, ref S[253], (y0_26 + 15.2d));
_ = J.Set(self, N.colP, ref S[254], cp_40);
{ double h_75 = (15.2d + 12d);
Val m_76 = J.M(self, N.lv, ref S[255], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.9d, 1.3d, h_75, 8d), J.Get(self, N.stoneM, ref S[256])));
_ = J.M(J.M(J.Get(m_76, N.position, ref S[257]), N.copy, ref S[258], cp_40), N.setY, ref S[259], (J.Yn(cp_40, ref S[260]) - (h_75 / 2d)));
_ = J.Set(m_76, N.castShadow, ref S[261], true);
_ = J.M(M_world.colliders_155, N.push, ref S[262], J.O(L8, J.X(cp_40, ref S[263]), J.Z(cp_40, ref S[264]), 1d, J.Y(cp_40, ref S[265]), (J.Yn(cp_40, ref S[266]) - h_75)));
_ = J.M(J.Get(G_23, N.platforms, ref S[267]), N.push, ref S[268], J.O(L7, J.X(cp_40, ref S[269]), J.Z(cp_40, ref S[270]), 1d, J.Y(cp_40, ref S[271]), (J.Yn(cp_40, ref S[272]) - 0.4d), true));
}
_ = J.Set(self, N.r3, ref S[276], J.M(R_24, N.addRing, ref S[273], cp_40, yawOf_20(J.M(J.M(w_39, N.clone, ref S[274]), N.negate, ref S[275]))));
Val q3_41 = J.M(J.M(J.M(J.M(J.Get(self, N.f2, ref S[277]), N.clone, ref S[278]), N.sub, ref S[279], J.Get(self, N.T, ref S[280])), N.setY, ref S[281], 0d), N.normalize, ref S[282]);
Val q3p_42 = (Val)new Three.Vector3((-J.Zn(q3_41, ref S[283])), 0d, J.X(q3_41, ref S[284]));
_ = J.Set(self, N.r3b, ref S[291], J.M(R_24, N.addRing, ref S[285], J.M(J.M(J.Get(self, N.T, ref S[286]), N.clone, ref S[287]), N.addScaledVector, ref S[288], q3_41, 2.8d), yawOf_20(J.M(J.M(q3_41, N.clone, ref S[289]), N.negate, ref S[290]))));
_ = J.M(R_24, N.link, ref S[292], J.Get(self, N.r3, ref S[293]), J.Get(self, N.r3b, ref S[294]), 16769162d);
_ = J.M(self, N.makeChest, ref S[295], J.M(J.M(J.M(J.Get(self, N.T, ref S[296]), N.clone, ref S[297]), N.addScaledVector, ref S[298], q3p_42, 2.6d), N.addScaledVector, ref S[299], q3_41, (-1.2d)), 4864602d, 12101887d);
_ = J.Set(self, N.top, ref S[302], J.M(J.Get(self, N.T, ref S[300]), N.clone, ref S[301]));
_ = J.Set(self, N.fallT, ref S[303], (-1d));
_ = J.Set(self, N.t, ref S[304], 0d);
return default(Val);
}
public static Val Gyre_21_prize(Val self) { _ = J.M(J.Get(self, N.G, ref S[305]), N.hintOnce, ref S[306], "gyre-band", "The Gyre Band: you have one more jump in the air than before, everywhere.", 10d);
return default(Val);
}
public static Val Gyre_21_restoreMore(Val self) { Val G_77 = J.Get(self, N.G, ref S[307]);
Val S_78 = J.Get(self, N.S, ref S[308]);
Val R_79 = J.Get(self, N.R, ref S[309]);
Val n_80 = J.GetK(J.Get(J.Get(J.Get(G_77, N.state, ref S[310]), N.ring, ref S[311]), N.turns, ref S[312]), J.Get(J.Get(self, N.r1b, ref S[313]), N.i, ref S[314]));
if (J.T(n_80)) { _ = J.Set(J.Tmp(out Val t7, J.Get(self, N.r1b, ref S[315])), N.yaw, ref S[317], (J.Gn(t7, N.yaw, ref S[316]) + ((J.N(n_80) * Math.PI) / 2d)));
_ = J.M(R_79, N.place, ref S[318], J.Get(self, N.r1b, ref S[319]));
}
if (J.T(J.Get(S_78, N.bridge, ref S[320]))) { _ = J.M(self, N.dropBridge, ref S[321], true);
}
if (J.T(J.Get(S_78, N.bowl, ref S[322]))) { _ = J.M(J.Get(self, N.bowl, ref S[323]), N.light, ref S[324], G_77, true);
}
return default(Val);
}
public static Val Gyre_21_dropBridge(Val self, Val quiet_81) { Val G_82 = J.Get(self, N.G, ref S[325]);
_ = J.Set(J.Get(self, N.S, ref S[327]), N.bridge, ref S[328], 1d);
_ = J.Set(J.Get(self, N.rope, ref S[330]), N.visible, ref S[331], false);
if (J.T(quiet_81)) { _ = J.Set(J.Get(J.Get(self, N.plank, ref S[334]), N.rotation, ref S[335]), N.x, ref S[336], ((Math.PI / 2d) + Lib.Atan2(F1_12, RUN_15)));
_ = J.M(self, N.layRamp, ref S[337]);
return default(Val);
}
_ = M_fx.burst_22(J.Get(self, N.ropeP, ref S[338]), J.O(L9, 40d, 16751178d, 5d, 0.7d, 0.45d, 2d));
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_audio.sfx_20((Val)("ember"), default(Val));
_ = J.Set(self, N.fallT, ref S[339], 0d);
_ = J.M(J.Get(G_82, N.ui, ref S[340]), N.banner, ref S[341], "the rope burns through", "The drawbridge falls", "Up to the first floor");
_ = J.M(G_82, N.save, ref S[342]);
return default(Val);
}
public static Val Gyre_21_layRamp(Val self) { if (J.T(J.Get(self, N.ramp, ref S[343]))) { return default(Val);
}
_ = J.Set(self, N.ramp, ref S[348], J.O(L10, J.M(J.Get(self, N.hinge, ref S[344]), N.clone, ref S[345]), J.M(J.Get(self, N.foot, ref S[346]), N.clone, ref S[347]), 2d));
_ = J.M(M_world.ramps_156, N.push, ref S[349], J.Get(self, N.ramp, ref S[350]));
return default(Val);
}
public static Val Gyre_21_inPlank(Val self, Val pos_83) { if (J.T(J.Get(J.Get(self, N.S, ref S[351]), N.bridge, ref S[352]))) { return (Val)(false);
}
Val d_84 = J.M(J.M(v3_19, N.copy, ref S[353], pos_83), N.sub, ref S[354], J.Get(self, N.hinge, ref S[355]));
double u_85 = ((J.Xn(d_84, ref S[356]) * J.Xn(J.Get(self, N.dir, ref S[357]), ref S[358])) + (J.Zn(d_84, ref S[359]) * J.Zn(J.Get(self, N.dir, ref S[360]), ref S[361])));
double s_86 = ((J.Xn(d_84, ref S[362]) * J.Xn(J.Get(self, N.side, ref S[363]), ref S[364])) + (J.Zn(d_84, ref S[365]) * J.Zn(J.Get(self, N.side, ref S[366]), ref S[367])));
return (Val)(((((Math.Abs(u_85) < 0.6d) && (Math.Abs(s_86) < 2.3d)) && (J.Yn(d_84, ref S[369]) > (-0.3d))) && (J.Yn(d_84, ref S[371]) < (PLANK_16 + 0.3d))));
}
public static Val Gyre_21_fireAt(Val self, Val pos_87, Val r_88) { Val G_89 = J.Get(self, N.G, ref S[372]);
if (!J.T(J.M(self, N.here, ref S[373]))) { return (Val)(false);
}
if (J.T(J.M(self, N.inPlank, ref S[374], pos_87))) { _ = M_fx.burst_22(pos_87, J.O(L11, 8d, 16756848d, 3d, 0.3d, 0.3d));
_ = J.M(G_89, N.hintOnce, ref S[375], "gyre-plank", "Oak and iron: the drawbridge will not burn. Its rope is tied behind it, out of reach from down here.", 8d);
return (Val)(true);
}
if ((!J.T(J.Get(J.Get(self, N.S, ref S[376]), N.bridge, ref S[377])) && (J.N(J.M(pos_87, N.distanceTo, ref S[380], J.Get(self, N.ropeP, ref S[381]))) < J.N(J.Add(r_88, (Val)(0.9d)))))) { _ = J.M(self, N.dropBridge, ref S[382]);
return (Val)(true);
}
if ((!J.T(J.Get(J.Get(self, N.S, ref S[383]), N.bowl, ref S[384])) && (J.N(J.M(pos_87, N.distanceTo, ref S[390], J.M(J.M(v3_19, N.copy, ref S[391], J.Get(self, N.chim, ref S[392])), N.setY, ref S[393], J.Get(self, N.bowlTop, ref S[394])))) < J.N(J.Add(r_88, (Val)(1.4d)))))) { _ = J.Set(J.Get(self, N.S, ref S[396]), N.bowl, ref S[397], 1d);
_ = J.M(J.Get(self, N.bowl, ref S[398]), N.light, ref S[399], G_89, true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_input.rumble_8(0.5d, 0.4d, 200d);
_ = J.M(G_89, N.hintOnce, ref S[400], "gyre-bowl", "Hot air rises from the chimney. Ride it up and drift into the ring.", 8d);
_ = J.M(G_89, N.save, ref S[401]);
return (Val)(true);
}
return (Val)(false);
}
public static Val Gyre_21_waterAt(Val self, Val pos_90) { if (!J.T(J.M(self, N.here, ref S[402]))) { return (Val)(false);
}
return J.M(self, N.inPlank, ref S[403], pos_90);
}
public static Val Gyre_21_solidHit(Val self, Val pos_91) { return (J.T(out Val t13, J.M(self, N.here, ref S[404])) ? J.M(self, N.inPlank, ref S[405], pos_91) : t13);
}
public static Val Gyre_21_targets(Val self, Val consider_92, Val wantFire_93) { if (!J.T(J.M(self, N.here, ref S[406]))) { return default(Val);
}
if ((J.T(wantFire_93) && !J.T(J.Get(J.Get(self, N.S, ref S[407]), N.bowl, ref S[408])))) { _ = J.C(consider_92, J.M(J.M(J.M(v3_19, N.copy, ref S[409], J.Get(self, N.chim, ref S[410])), N.setY, ref S[411], J.Get(self, N.bowlTop, ref S[412])), N.clone, ref S[413]), 0.1d);
}
return default(Val);
}
public static Val Gyre_21_tick(Val self, Val dt_94) { Val G_95 = J.Get(self, N.G, ref S[414]);
Val pl_96 = J.Get(G_95, N.player, ref S[415]);
Val p_97 = J.Get(pl_96, N.pos, ref S[416]);
if ((J.N(J.Get(self, N.fallT, ref S[418])) >= 0d)) { _ = J.Set(self, N.fallT, ref S[420], J.Add(J.Get(self, N.fallT, ref S[419]), dt_94));
double k_98 = Lib.Min(1d, (J.N(J.Get(self, N.fallT, ref S[421])) / FALL_T_17));
double e_99 = (k_98 * k_98);
_ = J.Set(J.Get(J.Get(self, N.plank, ref S[424]), N.rotation, ref S[425]), N.x, ref S[426], (e_99 * ((Math.PI / 2d) + Lib.Atan2(F1_12, RUN_15))));
if ((k_98 >= 1d)) { _ = J.Set(self, N.fallT, ref S[427], (-1d));
_ = J.M(self, N.layRamp, ref S[428]);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_95, N.shake, ref S[429], 0.5d);
_ = M_input.rumble_8(0.9d, 0.7d, 400d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.foot, ref S[430]), N.clone, ref S[431]), N.setY, ref S[432], (J.Yn(J.Get(self, N.foot, ref S[433]), ref S[434]) + 0.3d)), J.O(L12, 40d, 13154464d, 6d, 0.7d, 0.5d, true));
}
}
if (J.T(J.Get(J.Get(self, N.S, ref S[435]), N.bowl, ref S[436]))) { if ((Lib.Random() < (J.N(dt_94) * 20d))) { _ = M_fx.spawn_19(J.M(v3_19, N.set, ref S[437], (J.Xn(J.Get(self, N.chim, ref S[438]), ref S[439]) + ((Lib.Random() - 0.5d) * 2.4d)), (J.Gn(self, N.bowlTop, ref S[440]) + (Lib.Random() * 4d)), (J.Zn(J.Get(self, N.chim, ref S[441]), ref S[442]) + ((Lib.Random() - 0.5d) * 2.4d))), J.O(L13, 0d, (6d + (Lib.Random() * 4d)), 0d), J.O(L14, 16760960d, 0.9d, 0.3d));
}
if ((((Lib.Hypot((J.Xn(p_97, ref S[449]) - J.Xn(J.Get(self, N.chim, ref S[450]), ref S[451])), (J.Zn(p_97, ref S[452]) - J.Zn(J.Get(self, N.chim, ref S[453]), ref S[454]))) < 2.6d) && (J.Yn(p_97, ref S[457]) > (J.Gn(self, N.bowlTop, ref S[458]) - 0.6d))) && (J.Yn(p_97, ref S[462]) < (J.Yn(J.Get(self, N.colP, ref S[463]), ref S[464]) + 1.6d)))) { _ = J.Set(pl_96, N.lift, ref S[466], Lib.Max(J.N(J.Get(pl_96, N.lift, ref S[465])), LIFT_18));
}
}
if ((((J.Yn(p_97, ref S[469]) > ((J.Gn(self, N.y0, ref S[470]) + F2_13) - 1d)) && (Lib.Hypot((J.Xn(p_97, ref S[477]) - J.Xn(J.Get(self, N.f2, ref S[478]), ref S[479])), (J.Zn(p_97, ref S[480]) - J.Zn(J.Get(self, N.f2, ref S[481]), ref S[482]))) < 6d)) && !J.T(J.Get(J.Get(self, N.S, ref S[483]), N.bowl, ref S[484])))) { _ = J.M(G_95, N.hintOnce, ref S[485], "gyre-up", "The top is out of reach. The chimney below could send hot air up past the ring out there.", 8d);
}
if ((((J.Yn(p_97, ref S[488]) > ((J.Gn(self, N.y0, ref S[489]) + F1_12) - 1d)) && (Lib.Hypot((J.Xn(p_97, ref S[496]) - J.Xn(J.Get(self, N.f1, ref S[497]), ref S[498])), (J.Zn(p_97, ref S[499]) - J.Zn(J.Get(self, N.f1, ref S[500]), ref S[501]))) < 6d)) && !J.T(J.GetK(J.Get(J.Get(J.Get(G_95, N.state, ref S[502]), N.ring, ref S[503]), N.turns, ref S[504]), J.Get(J.Get(self, N.r1b, ref S[505]), N.i, ref S[506]))))) { _ = J.M(G_95, N.hintOnce, ref S[507], "gyre-turn", "Its twin up there faces off the edge. The little eye ring here has a twin up there too.", 8d);
}
return default(Val);
}
public static double yawOf_20(Val n_22) => Lib.Atan2(J.Xn(n_22, ref S[508]), J.Zn(n_22, ref S[509]));
}
}

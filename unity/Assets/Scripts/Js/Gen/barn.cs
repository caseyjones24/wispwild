// Written by unity/tools/translate from src/barn.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_barn {
static readonly Site[] S = new Site[522];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
static readonly Lit L2 = new Lit(N.color, N.flatShading);
static readonly Lit L3 = new Lit(N.color, N.emissive);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top, N.hard);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L6 = new Lit(N.b, N.top, N.to, N.lift, N.r, N.hint);
static readonly Lit L7 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L8 = new Lit(N.a, N.b, N.w);
static readonly Lit L9 = new Lit(N.onFull);
static readonly Lit L10 = new Lit(N.A, N.B, N.g, N.ramp, N.k, N.t, N.on);
static readonly Lit L11 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
public static double F1_12;
public static double F2_13;
public static double TOP_14;
public static double HOT_R_15;
public static double SEGS_16;
public static double HELIX_R_17;
public static Val v3_18;
public static readonly Cls Barn_19 = new Cls("Barn");
static Arr kept5;
static Arr kept6;
static Arr kept7;
static Arr kept8;
static Arr kept9;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; F1_12 = default(double); F2_13 = default(double); TOP_14 = default(double); HOT_R_15 = default(double); SEGS_16 = default(double); HELIX_R_17 = default(double); v3_18 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_dungeon.Init();
M_shaders.Init();
M_world.Init();
M_entities.Init();
M_audio.Init();
M_fx.Init();
M_input.Init();
Main();
}
static Val Main() { Val self = default(Val);
F1_12 = 8d;
F2_13 = 19d;
TOP_14 = 37d;
HOT_R_15 = 3d;
SEGS_16 = 9d;
HELIX_R_17 = 4.2d;
v3_18 = (Val)new Three.Vector3();
Barn_19.Setup((Val)M_dungeon.Dungeon_16);
Barn_19.ctor = (Fn)J.F1(Barn_19_ctor).o;
Barn_19.Method(N.restoreMore, J.F0(Barn_19_restoreMore));
Barn_19.Method(N.burnGate, J.F1(Barn_19_burnGate));
Barn_19.Method(N.lowerStair, J.F1(Barn_19_lowerStair));
Barn_19.Method(N.fireAt, J.F2(Barn_19_fireAt));
Barn_19.Method(N.targets, J.F2(Barn_19_targets));
Barn_19.Method(N.tick, J.F1(Barn_19_tick));
return default(Val);
}
public static Val Barn_19_ctor(Val self, Val G_20) { Val W_21 = default(Val);
Val C_22 = default(Val);
double y0_23 = default(double);
Val woodM_27 = default(Val);
_ = M_dungeon.Dungeon_16_ctor(self, G_20, J.O(L0, "barn", "wbarn", "wool", "wool", "wool", "Bellwether Barn", "The Bellwether Barn", "east of Woolbright", "Where the flock goes, follow", "Reach the top of the Bellwether Barn", "The barn's lumbs keep the downs' rules. And a lumb is a springboard: land on one.", 10127990d, J.O(L1, "The Ramshorn Gloves", "Wall kicks reach higher", 15253616d)));
W_21 = J.Set(self, N.W, ref S[1], J.Get(G_20, N.wool, ref S[0]));
C_22 = J.Get(self, N.C, ref S[2]);
y0_23 = J.Gn(self, N.y0, ref S[3]);
Val at_24(Val x_34, Val z_35, double y_36) => (Val)new Three.Vector3(J.Add(J.X(C_22, ref S[4]), x_34), (y0_23 + y_36), J.Add(J.Z(C_22, ref S[5]), z_35));
Val gat_25(Val x_37, Val z_38) { Val p_39 = at_24(x_37, z_38, 0d);
_ = J.Set(p_39, N.y, ref S[8], M_world.groundAt_144(J.Xn(p_39, ref S[6]), J.Zn(p_39, ref S[7]), (y0_23 + 4d)));
return p_39;
}
Val L_26(double c_40) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, c_40, true)));
woodM_27 = J.Set(self, N.woodM, ref S[9], L_26(8016948d));
Val darkM_28 = L_26(4863012d);
Val hayM_29 = J.Set(self, N.hayM, ref S[10], L_26(14202976d));
Val gorseM_30 = L_26(4876842d);
Val flowerM_31 = (Val)new Three.MeshLambertMaterial(J.O(L3, 15781952d, 4864512d));
Val col_32(Val c_41) { _ = J.M(M_world.colliders_154, N.push, ref S[11], c_41);
_ = J.M(J.Get(W_21, N.cols, ref S[12]), N.push, ref S[13], c_41);
return c_41;
}
Val loft_33(Val p_42, double r_43) { _ = J.M(self, N.floor, ref S[14], p_42, J.Y(p_42, ref S[15]), r_43, 16769184d);
_ = J.M(J.Get(W_21, N.decks, ref S[16]), N.push, ref S[17], J.O(L4, J.X(p_42, ref S[18]), J.Z(p_42, ref S[19]), (r_43 - 0.25d), J.Y(p_42, ref S[20]), true));
double h_44 = (J.Yn(p_42, ref S[21]) - y0_23);
{ double k_45 = 0d;
for (; (k_45 < 4d); k_45++) { { double a_46 = (((k_45 / 4d) * 6.283d) + 0.785d);
double x_47 = (J.Xn(p_42, ref S[22]) + (Lib.Cos(a_46) * (r_43 - 1.2d)));
double z_48 = (J.Zn(p_42, ref S[23]) + (Lib.Sin(a_46) * (r_43 - 1.2d)));
Val m_49 = J.M(self, N.lv, ref S[24], (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.8d, h_44, 0.8d), woodM_27));
_ = J.M(J.Get(m_49, N.position, ref S[25]), N.set, ref S[26], x_47, ((y0_23 + (h_44 / 2d)) - 0.6d), z_48);
_ = J.Set(m_49, N.castShadow, ref S[27], true);
_ = col_32(J.O(L5, x_47, z_48, 0.6d, (J.Yn(p_42, ref S[28]) - 1.2d), (y0_23 - 1d)));
} } }
return default(Val);
}
_ = J.Set(self, N.f1, ref S[29], at_24((Val)(4d), (Val)(2d), F1_12));
_ = loft_33(J.Get(self, N.f1, ref S[30]), 6.5d);
_ = J.Set(self, N.f2, ref S[31], at_24((Val)(0d), (Val)((-6d)), F2_13));
_ = loft_33(J.Get(self, N.f2, ref S[32]), 6d);
{ Val c_50 = J.Set(self, N.stallC, ref S[33], gat_25((Val)((-11d)), (Val)(10d)));
double R_51 = 2.6d;
double n_52 = 13d;
double gap_53 = Lib.Atan2((J.Zn(J.Get(self, N.f1, ref S[34]), ref S[35]) - J.Zn(c_50, ref S[36])), (J.Xn(J.Get(self, N.f1, ref S[37]), ref S[38]) - J.Xn(c_50, ref S[39])));
{ double k_58 = 0d;
for (; (k_58 < n_52); k_58++) { { double a_59 = ((k_58 / n_52) * 6.283d);
if ((Math.Abs(Lib.Atan2(Lib.Sin((a_59 - gap_53)), Lib.Cos((a_59 - gap_53)))) < 0.7d)) { continue;
}
double x_60 = (J.Xn(c_50, ref S[40]) + (Lib.Cos(a_59) * R_51));
double z_61 = (J.Zn(c_50, ref S[41]) + (Lib.Sin(a_59) * R_51));
double y_62 = M_world.groundAt_144(x_60, z_61, (J.Yn(c_50, ref S[42]) + 3d));
Val hm_63 = J.M(self, N.lv, ref S[43], (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.3d, 1d, 0.18d), woodM_27));
_ = J.M(J.Get(hm_63, N.position, ref S[44]), N.set, ref S[45], x_60, (y_62 + 0.6d), z_61);
_ = J.Set(J.Get(hm_63, N.rotation, ref S[47]), N.y, ref S[48], ((-a_59) + (Math.PI / 2d)));
_ = col_32(J.O(L5, x_60, z_61, 0.6d, (y_62 + 1.3d), (y_62 - 1d)));
} } }
Val gp_54 = J.Set(self, N.gateAt, ref S[52], J.M(J.M(c_50, N.clone, ref S[49]), N.add, ref S[50], J.M(v3_18, N.set, ref S[51], (Lib.Cos(gap_53) * R_51), 0d, (Lib.Sin(gap_53) * R_51))));
_ = J.Set(gp_54, N.y, ref S[56], M_world.groundAt_144(J.Xn(gp_54, ref S[53]), J.Zn(gp_54, ref S[54]), (J.Yn(c_50, ref S[55]) + 3d)));
Val g_55 = J.Set(self, N.gate, ref S[58], J.M(self, N.lv, ref S[57], (Val)new Three.Group()));
_ = J.M(J.Get(g_55, N.position, ref S[59]), N.copy, ref S[60], gp_54);
{ double j_64 = 0d;
for (; (j_64 < 6d); j_64++) { { Val b_65 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry((0.65d + ((j_64 % 3d) * 0.08d)), 0d), gorseM_30);
_ = J.M(J.Get(b_65, N.position, ref S[61]), N.set, ref S[62], (((j_64 % 2d) - 0.5d) * 0.9d), (0.5d + ((j_64 % 3d) * 0.25d)), ((Math.Floor((j_64 / 2d)) - 1d) * 0.9d));
_ = J.M(J.Get(b_65, N.position, ref S[63]), N.applyAxisAngle, ref S[64], J.M(v3_18, N.set, ref S[65], 0d, 1d, 0d), (-gap_53));
_ = J.M(g_55, N.add, ref S[66], b_65);
Val fl_66 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.1d, 5d, 4d), flowerM_31);
_ = J.M(J.M(J.Get(fl_66, N.position, ref S[67]), N.copy, ref S[68], J.Get(b_65, N.position, ref S[69])), N.add, ref S[70], J.M(v3_18, N.set, ref S[71], 0.3d, 0.4d, 0.2d));
_ = J.M(g_55, N.add, ref S[72], fl_66);
} } }
_ = J.Set(self, N.gateCol, ref S[77], col_32(J.O(L5, J.X(gp_54, ref S[73]), J.Z(gp_54, ref S[74]), 1.6d, (J.Yn(gp_54, ref S[75]) + 1.6d), (J.Yn(gp_54, ref S[76]) - 1d))));
_ = J.Set(self, N.bell, ref S[80], J.M(W_21, N.addLumb, ref S[78], "barn0", J.M(c_50, N.clone, ref S[79])));
_ = J.Set(self, N.bellMark, ref S[81], M_fx.glowSprite_24((Val)(16769184d), 0.6d, 0.9d));
_ = J.M(J.Get(J.Get(self, N.bellMark, ref S[82]), N.position, ref S[83]), N.set, ref S[84], 0d, 2.1d, 0d);
_ = J.M(J.Get(J.Get(self, N.bell, ref S[85]), N.mesh, ref S[86]), N.add, ref S[87], J.Get(self, N.bellMark, ref S[88]));
Val fs_56 = J.Set(self, N.flag, ref S[89], gat_25((Val)((-1.6d)), (Val)(2d)));
Val st_57 = J.M(self, N.lv, ref S[90], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.1d, 1.1d, 0.12d, 10d), L_26(11577496d)));
_ = J.M(J.M(J.Get(st_57, N.position, ref S[91]), N.copy, ref S[92], fs_56), N.setY, ref S[93], (J.Yn(fs_56, ref S[94]) + 0.05d));
}
{ Val f_67 = J.Get(self, N.f1, ref S[95]);
{ Arr t2 = (kept5 ??= J.It(J.A(J.A(2.6d, 2.4d), J.A(3.4d, (-0.8d))))); for (int it2 = 0; it2 < t2.n; it2++) { Val x_69 = J.At(t2.a[it2], 0d);
Val z_70 = J.At(t2.a[it2], 1d);
{ _ = J.M(W_21, N.addLumb, ref S[96], "barn1", J.M(J.M(f_67, N.clone, ref S[97]), N.add, ref S[98], J.M(v3_18, N.set, ref S[99], x_69, 0d, z_70)));
} } }
Val hp_68 = J.Set(self, N.hearthAt, ref S[103], J.M(J.M(f_67, N.clone, ref S[100]), N.add, ref S[101], J.M(v3_18, N.set, ref S[102], (-2.2d), 0d, (-3.6d))));
_ = J.Set(self, N.hearth, ref S[105], J.New((Val)M_entities.Brazier_49, "barnhearth", hp_68, J.Get(G_20, N.scene, ref S[104])));
_ = J.Set(J.Get(J.Get(J.Get(self, N.hearth, ref S[109]), N.obj, ref S[110]), N.userData, ref S[111]), N.level, ref S[112], "wool");
_ = J.M(J.Get(W_21, N.hots, ref S[113]), N.push, ref S[114], J.O(L6, J.Get(self, N.hearth, ref S[115]), ((F2_13 + y0_23) + 1.6d), J.M(J.Get(self, N.f2, ref S[116]), N.clone, ref S[117]), 13d, HOT_R_15, J.A("barn-hearth", "Its hot air rises through the loft above. A lumb in it would float up, and so would you.")));
}
{ Val f_71 = J.Get(self, N.f2, ref S[118]);
Val w_72 = J.M((Val)new Three.Vector3((-1d), 0d, (-0.25d)), N.normalize, ref S[119]);
Val pc_73 = J.Set(self, N.penC, ref S[122], J.M(J.M(f_71, N.clone, ref S[120]), N.addScaledVector, ref S[121], w_72, ((6d + 3.6d) + 4.4d)));
_ = loft_33(pc_73, 4.8d);
Val a_74 = J.M(J.M(f_71, N.clone, ref S[123]), N.addScaledVector, ref S[124], w_72, 5.5d);
Val b_75 = J.M(J.M(pc_73, N.clone, ref S[125]), N.addScaledVector, ref S[126], w_72, (-4.3d));
double len_76 = J.N(J.M(a_74, N.distanceTo, ref S[127], b_75));
Val mid_77 = J.M(J.M(a_74, N.clone, ref S[128]), N.lerp, ref S[129], b_75, 0.5d);
_ = J.Set(self, N.plankA, ref S[130], a_74);
_ = J.Set(self, N.plankB, ref S[131], b_75);
Val m_78 = J.M(self, N.lv, ref S[132], (Val)new Three.Mesh((Val)new Three.BoxGeometry(3.4d, 0.4d, len_76), woodM_27));
_ = J.M(J.M(J.Get(m_78, N.position, ref S[133]), N.copy, ref S[134], mid_77), N.setY, ref S[135], (J.Yn(mid_77, ref S[136]) - 0.2d));
_ = J.Set(J.Get(m_78, N.rotation, ref S[140]), N.y, ref S[141], Lib.Atan2(J.Xn(w_72, ref S[138]), J.Zn(w_72, ref S[139])));
_ = J.Set(m_78, N.castShadow, ref S[143], J.Set(m_78, N.receiveShadow, ref S[142], true));
{ double k_79 = 0d;
for (; (k_79 <= len_76); _ = (k_79 += 1.1d)) { { Val q_80 = J.M(J.M(a_74, N.clone, ref S[144]), N.lerp, ref S[145], b_75, (k_79 / len_76));
_ = J.M(J.Get(G_20, N.platforms, ref S[146]), N.push, ref S[147], J.O(L7, J.X(q_80, ref S[148]), J.Z(q_80, ref S[149]), 1.65d, J.Y(q_80, ref S[150]), (J.Yn(q_80, ref S[151]) - 0.4d), true));
} } }
_ = J.M(J.Get(W_21, N.causeway, ref S[152]), N.push, ref S[153], J.O(L8, J.M(J.M(a_74, N.clone, ref S[154]), N.addScaledVector, ref S[155], w_72, (-0.8d)), J.M(J.M(b_75, N.clone, ref S[156]), N.addScaledVector, ref S[157], w_72, 0.8d), 1.6d));
{ Val n_81 = (Val)new Three.Vector3(J.Z(w_72, ref S[158]), 0d, (-J.Xn(w_72, ref S[159])));
{ Arr t5 = (kept6 ??= J.It(J.A((-1d), 1d))); for (int it5 = 0; it5 < t5.n; it5++) { Val sd_82 = t5.a[it5];
{ Val r_83 = J.M(self, N.lv, ref S[160], (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.16d, 0.14d, len_76), woodM_27));
_ = J.M(J.M(J.M(J.Get(r_83, N.position, ref S[161]), N.copy, ref S[162], mid_77), N.addScaledVector, ref S[163], n_81, (J.N(sd_82) * 1.6d)), N.setY, ref S[164], (J.Yn(mid_77, ref S[165]) + 0.75d));
_ = J.Set(J.Get(r_83, N.rotation, ref S[169]), N.y, ref S[170], J.Y(J.Get(m_78, N.rotation, ref S[167]), ref S[168]));
_ = J.Set(r_83, N.castShadow, ref S[171], true);
{ double k_84 = 0d;
for (; (k_84 <= (len_76 + 0.01d)); _ = (k_84 += (len_76 / Lib.Max(1d, Lib.Round((len_76 / 2.2d)))))) { { Val q_85 = J.M(J.M(J.M(a_74, N.clone, ref S[172]), N.lerp, ref S[173], b_75, (k_84 / len_76)), N.addScaledVector, ref S[174], n_81, (J.N(sd_82) * 1.6d));
Val po_86 = J.M(self, N.lv, ref S[175], (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.16d, 0.8d, 0.16d), woodM_27));
_ = J.M(J.M(J.Get(po_86, N.position, ref S[176]), N.copy, ref S[177], q_85), N.setY, ref S[178], (J.Yn(q_85, ref S[179]) + 0.4d));
_ = J.Set(J.Get(po_86, N.rotation, ref S[183]), N.y, ref S[184], J.Y(J.Get(m_78, N.rotation, ref S[181]), ref S[182]));
} } }
{ double k_87 = 0.4d;
for (; (k_87 < len_76); _ = (k_87 += 0.7d)) { { Val q_88 = J.M(J.M(J.M(a_74, N.clone, ref S[185]), N.lerp, ref S[186], b_75, (k_87 / len_76)), N.addScaledVector, ref S[187], n_81, (J.N(sd_82) * 1.6d));
_ = col_32(J.O(L5, J.X(q_88, ref S[188]), J.Z(q_88, ref S[189]), 0.2d, (J.Yn(q_88, ref S[190]) + 1.3d), (J.Yn(q_88, ref S[191]) - 0.5d)));
} } }
} } }
}
_ = J.Set(self, N.fold, ref S[196], J.M(W_21, N.fold, ref S[192], (-3d), pc_73, 4d, 2d, Lib.Atan2((-J.Zn(w_72, ref S[193])), (-J.Xn(w_72, ref S[194]))), J.O(L9, J.F0((_7) => J.M(self, N.lowerStair, ref S[195])))));
}
{ Val Q_91 = default(Val);
double th0_92 = default(double);
double turn_93 = default(double);
Val f_89 = J.Get(self, N.f2, ref S[197]);
Val e_90 = J.M((Val)new Three.Vector3(0.75d, 0d, (-0.66d)), N.normalize, ref S[198]);
Q_91 = J.Set(self, N.towerC, ref S[201], J.M(J.M(f_89, N.clone, ref S[199]), N.addScaledVector, ref S[200], e_90, ((6d + HELIX_R_17) - 0.6d)));
_ = J.Set(Q_91, N.y, ref S[202], y0_23);
th0_92 = Lib.Atan2((J.Zn(f_89, ref S[203]) - J.Zn(Q_91, ref S[204])), (J.Xn(f_89, ref S[205]) - J.Xn(Q_91, ref S[206])));
turn_93 = (1.55d * 6.283d);
Val pt_94(double k_101) { double a_102 = (th0_92 + ((turn_93 * k_101) / SEGS_16));
return (Val)new Three.Vector3((J.Xn(Q_91, ref S[207]) + (Lib.Cos(a_102) * HELIX_R_17)), ((F2_13 + y0_23) + (((TOP_14 - F2_13) * k_101) / SEGS_16)), (J.Zn(Q_91, ref S[208]) + (Lib.Sin(a_102) * HELIX_R_17)));
}
double hh_95 = ((TOP_14 + 1d) - 0d);
Val tw_96 = J.M(self, N.lv, ref S[209], (Val)new Three.Mesh((Val)new Three.CylinderGeometry((HELIX_R_17 - 1.4d), (HELIX_R_17 - 1d), hh_95, 10d), hayM_29));
_ = J.M(J.M(J.Get(tw_96, N.position, ref S[210]), N.copy, ref S[211], Q_91), N.setY, ref S[212], ((y0_23 + (hh_95 / 2d)) - 0.6d));
_ = J.Set(tw_96, N.castShadow, ref S[213], true);
_ = J.Set(J.Get(tw_96, N.userData, ref S[215]), N.look, ref S[216], "straw");
_ = col_32(J.O(L5, J.X(Q_91, ref S[217]), J.Z(Q_91, ref S[218]), (HELIX_R_17 - 1.1d), ((y0_23 + TOP_14) - 0.5d), (y0_23 - 1d)));
{ double k_103 = 1d;
for (; (k_103 < 7d); k_103++) { { Val band_104 = J.M(self, N.lv, ref S[219], (Val)new Three.Mesh((Val)new Three.CylinderGeometry((HELIX_R_17 - 1.32d), (HELIX_R_17 - 1.32d), 0.35d, 10d), darkM_28));
_ = J.M(J.M(J.Get(band_104, N.position, ref S[220]), N.copy, ref S[221], Q_91), N.setY, ref S[222], (y0_23 + ((k_103 * hh_95) / 7d)));
} } }
_ = J.Set(self, N.segs, ref S[223], J.A());
{ double k_105 = 0d;
for (; (k_105 < SEGS_16); k_105++) { { Val A_106 = pt_94(k_105);
Val B_107 = pt_94((k_105 + 1d));
Val d_108 = J.M(J.M(B_107, N.clone, ref S[224]), N.sub, ref S[225], A_106);
double len_109 = J.N(J.M(d_108, N.length, ref S[226]));
Val mid_110 = J.M(J.M(A_106, N.clone, ref S[227]), N.lerp, ref S[228], B_107, 0.5d);
Val g_111 = J.M(self, N.lv, ref S[229], (Val)new Three.Group());
_ = J.M(J.Get(g_111, N.position, ref S[230]), N.copy, ref S[231], mid_110);
Val board_112 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.2d, 0.3d, (len_109 + 0.3d)), woodM_27);
_ = J.Set(J.Get(board_112, N.rotation, ref S[233]), N.order, ref S[234], "YXZ");
_ = J.Set(J.Get(board_112, N.rotation, ref S[238]), N.y, ref S[239], Lib.Atan2(J.Xn(d_108, ref S[236]), J.Zn(d_108, ref S[237])));
_ = J.Set(J.Get(board_112, N.rotation, ref S[242]), N.x, ref S[243], (-Math.Asin((J.Yn(d_108, ref S[241]) / len_109))));
_ = J.Set(board_112, N.castShadow, ref S[244], true);
_ = J.M(g_111, N.add, ref S[245], board_112);
_ = J.M(J.Get(self, N.segs, ref S[246]), N.push, ref S[247], J.O(L10, A_106, B_107, g_111, J.O(L8, A_106, B_107, 1.2d), k_105, 0d, false));
_ = J.Set(g_111, N.visible, ref S[248], false);
} } }
double aE_97 = (th0_92 + turn_93);
Val out_98 = (Val)new Three.Vector3(Lib.Cos(aE_97), 0d, Lib.Sin(aE_97));
Val tc_99 = J.M(J.M(Q_91, N.clone, ref S[249]), N.addScaledVector, ref S[250], out_98, (HELIX_R_17 + 4.2d));
_ = J.Set(tc_99, N.y, ref S[251], (y0_23 + TOP_14));
_ = J.Set(self, N.topC, ref S[252], tc_99);
_ = J.M(self, N.floor, ref S[253], tc_99, J.Y(tc_99, ref S[254]), 5d, 16769184d);
_ = J.M(self, N.beam, ref S[255], tc_99, 15253616d);
{ double k_113 = 0d;
for (; (k_113 < 4d); k_113++) { { double a_114 = (((k_113 / 4d) * 6.283d) + 0.785d);
double x_115 = (J.Xn(tc_99, ref S[256]) + (Lib.Cos(a_114) * 3.6d));
double z_116 = (J.Zn(tc_99, ref S[257]) + (Lib.Sin(a_114) * 3.6d));
Val p_117 = J.M(self, N.lv, ref S[258], (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.5d, 4d, 0.5d), woodM_27));
_ = J.M(J.Get(p_117, N.position, ref S[259]), N.set, ref S[260], x_115, (J.Yn(tc_99, ref S[261]) + 2d), z_116);
_ = col_32(J.O(L5, x_115, z_116, 0.4d, (J.Yn(tc_99, ref S[262]) + 4d), (J.Yn(tc_99, ref S[263]) - 0.5d)));
} } }
Val roof_100 = J.M(self, N.lv, ref S[264], (Val)new Three.Mesh((Val)new Three.ConeGeometry(4.6d, 2.6d, 4d), L_26(9058858d)));
_ = J.M(J.M(J.Get(roof_100, N.position, ref S[265]), N.copy, ref S[266], tc_99), N.setY, ref S[267], (J.Yn(tc_99, ref S[268]) + 5.3d));
_ = J.Set(J.Get(roof_100, N.rotation, ref S[270]), N.y, ref S[271], 0.785d);
_ = J.Set(roof_100, N.castShadow, ref S[272], true);
_ = J.M(self, N.makeChest, ref S[273], J.M(J.M(tc_99, N.clone, ref S[274]), N.add, ref S[275], J.M(v3_18, N.set, ref S[276], 0d, 0d, 0d)), 6965806d, 15253616d);
}
{ Val c_118 = default(Val);
double cy_125 = default(double);
double sy_126 = default(double);
c_118 = gat_25((Val)(11d), (Val)(11d));
Val redM_119 = L_26(10107434d);
double yaw_120 = (-0.5d);
double W2_121 = 4.4d;
double D2_122 = 3.4d;
double EAVE_123 = 4.2d;
double RISE_124 = 2.2d;
cy_125 = Lib.Cos(yaw_120);
sy_126 = Lib.Sin(yaw_120);
Val pt_127(Val x_129, Val z_130) => (Val)new Three.Vector3(((J.Xn(c_118, ref S[277]) + (J.N(x_129) * cy_125)) + (J.N(z_130) * sy_126)), J.Y(c_118, ref S[278]), ((J.Zn(c_118, ref S[279]) - (J.N(x_129) * sy_126)) + (J.N(z_130) * cy_125)));
{ Arr t13 = J.It(J.A(J.A((-W2_121), (-D2_122)), J.A(0d, (-D2_122)), J.A(W2_121, (-D2_122)), J.A((-W2_121), D2_122), J.A(0d, D2_122), J.A(W2_121, D2_122))); for (int it13 = 0; it13 < t13.n; it13++) { Val x_131 = J.At(t13.a[it13], 0d);
Val z_132 = J.At(t13.a[it13], 1d);
{ Val q_133 = pt_127(x_131, z_132);
_ = J.Set(q_133, N.y, ref S[282], M_world.groundAt_144(J.Xn(q_133, ref S[280]), J.Zn(q_133, ref S[281]), (y0_23 + 4d)));
Val po_134 = J.M(self, N.lv, ref S[283], (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.32d, (EAVE_123 + 0.4d), 0.32d), woodM_27));
_ = J.M(J.M(J.Get(po_134, N.position, ref S[284]), N.copy, ref S[285], q_133), N.setY, ref S[286], ((J.Yn(q_133, ref S[287]) + (EAVE_123 / 2d)) - 0.2d));
_ = J.Set(J.Get(po_134, N.rotation, ref S[289]), N.y, ref S[290], yaw_120);
_ = J.Set(po_134, N.castShadow, ref S[291], true);
_ = col_32(J.O(L5, J.X(q_133, ref S[292]), J.Z(q_133, ref S[293]), 0.3d, (J.Yn(q_133, ref S[294]) + EAVE_123), (J.Yn(q_133, ref S[295]) - 1d)));
} } }
double sl_128 = Lib.Hypot((D2_122 + 0.6d), RISE_124);
{ Arr t15 = (kept7 ??= J.It(J.A((-1d), 1d))); for (int it15 = 0; it15 < t15.n; it15++) { Val sd_135 = t15.a[it15];
{ Val r_136 = J.M(self, N.lv, ref S[296], (Val)new Three.Mesh((Val)new Three.BoxGeometry(((2d * W2_121) + 1.2d), 0.22d, sl_128), redM_119));
Val q_137 = pt_127((Val)(0d), (Val)(((J.N(sd_135) * (D2_122 + 0.6d)) / 2d)));
_ = J.M(J.M(J.Get(r_136, N.position, ref S[297]), N.copy, ref S[298], q_137), N.setY, ref S[299], ((J.Yn(c_118, ref S[300]) + EAVE_123) + (RISE_124 / 2d)));
_ = J.M(J.Get(r_136, N.rotation, ref S[301]), N.set, ref S[302], (J.N(sd_135) * Lib.Atan2(RISE_124, (D2_122 + 0.6d))), yaw_120, 0d, "YXZ");
_ = J.Set(r_136, N.castShadow, ref S[304], J.Set(r_136, N.receiveShadow, ref S[303], true));
} } }
{ Arr t16 = (kept8 ??= J.It(J.A((-1d), 1d))); for (int it16 = 0; it16 < t16.n; it16++) { Val sx_138 = t16.a[it16];
{ Val g_139 = (Val)new Three.BufferGeometry();
Val A_140 = pt_127((Val)((J.N(sx_138) * W2_121)), (Val)(((-D2_122) - 0.6d)));
Val B_141 = pt_127((Val)((J.N(sx_138) * W2_121)), (Val)((D2_122 + 0.6d)));
Val T_142 = pt_127((Val)((J.N(sx_138) * W2_121)), (Val)(0d));
_ = J.M(g_139, N.setAttribute, ref S[305], "position", (Val)new Three.Float32BufferAttribute(J.A(J.X(A_140, ref S[306]), (J.Yn(c_118, ref S[307]) + EAVE_123), J.Z(A_140, ref S[308]), J.X(B_141, ref S[309]), (J.Yn(c_118, ref S[310]) + EAVE_123), J.Z(B_141, ref S[311]), J.X(T_142, ref S[312]), ((J.Yn(c_118, ref S[313]) + EAVE_123) + RISE_124), J.Z(T_142, ref S[314])), 3d));
_ = J.M(g_139, N.computeVertexNormals, ref S[315]);
Val gm_143 = J.M(self, N.lv, ref S[316], (Val)new Three.Mesh(g_139, redM_119));
_ = J.Set(J.Get(gm_143, N.material, ref S[318]), N.side, ref S[319], Three.DoubleSide);
} } }
}
{ Arr t18 = (kept9 ??= J.It(J.A(J.A(10d, 12d, 0.3d), J.A(12d, 9.5d, 1.2d), J.A((-4d), 14d, 2d), J.A((-15d), (-4d), 0.7d), J.A(15d, (-6d), 2.6d)))); for (int it18 = 0; it18 < t18.n; it18++) { Val x_144 = J.At(t18.a[it18], 0d);
Val z_145 = J.At(t18.a[it18], 1d);
Val a_146 = J.At(t18.a[it18], 2d);
{ Val p_147 = gat_25(x_144, z_145);
Val b_148 = J.M(self, N.lv, ref S[320], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.9d, 0.9d, 1.6d, 10d), hayM_29));
_ = J.M(J.Get(b_148, N.rotation, ref S[321]), N.set, ref S[322], (Math.PI / 2d), a_146, 0d);
_ = J.M(J.M(J.Get(b_148, N.position, ref S[323]), N.copy, ref S[324], p_147), N.setY, ref S[325], (J.Yn(p_147, ref S[326]) + 0.9d));
_ = J.Set(b_148, N.castShadow, ref S[327], true);
_ = J.Set(J.Get(b_148, N.userData, ref S[329]), N.look, ref S[330], "straw");
_ = col_32(J.O(L5, J.X(p_147, ref S[331]), J.Z(p_147, ref S[332]), 1d, (J.Yn(p_147, ref S[333]) + 1.8d), (J.Yn(p_147, ref S[334]) - 1d)));
} } }
return default(Val);
}
public static Val Barn_19_restoreMore(Val self) { Val S_149 = J.Get(self, N.S, ref S[335]);
Val W_150 = J.Get(self, N.W, ref S[336]);
if (J.T(J.Get(S_149, N.gate, ref S[337]))) { _ = J.M(self, N.burnGate, ref S[338], true);
}
if (J.T(J.Get(S_149, N.stair, ref S[339]))) { _ = J.M(self, N.lowerStair, ref S[340], true);
Val ls_151 = J.M(J.Get(W_150, N.lumbs, ref S[341]), N.filter, ref S[342], J.F1((_11, l_152) => (Val)(J.Eq(J.Get(l_152, N.grp, ref S[343]), (Val)("barn1")))));
_ = J.M(ls_151, N.forEach, ref S[344], J.F2((_12, l_153, k_154) => { _ = J.M(J.Get(l_153, N.pos, ref S[345]), N.set, ref S[346], (J.Xn(J.Get(self, N.penC, ref S[347]), ref S[348]) + (J.T(k_154) ? 1.2d : (-1.2d))), J.Y(J.Get(self, N.penC, ref S[349]), ref S[350]), J.Z(J.Get(self, N.penC, ref S[351]), ref S[352]));
_ = J.Set(l_153, N.home, ref S[355], J.M(J.Get(l_153, N.pos, ref S[353]), N.clone, ref S[354]));
return default(Val);
}));
}
return default(Val);
}
public static Val Barn_19_burnGate(Val self, Val quiet_155) { Val G_156 = J.Get(self, N.G, ref S[356]);
_ = J.Set(J.Get(self, N.S, ref S[358]), N.gate, ref S[359], 1d);
_ = J.Set(J.Get(self, N.gate, ref S[361]), N.visible, ref S[362], false);
_ = J.Set(J.Get(self, N.gateCol, ref S[364]), N.top, ref S[365], (-1000000000d));
if (J.T(quiet_155)) { return default(Val);
}
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.gateAt, ref S[366]), N.clone, ref S[367]), N.setY, ref S[368], (J.Yn(J.Get(self, N.gateAt, ref S[369]), ref S[370]) + 1d)), J.O(L11, 40d, 16752704d, 5d, 0.8d, 0.5d, 3d));
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = J.M(J.Get(self, N.W, ref S[371]), N.scare, ref S[372], J.Get(self, N.gateAt, ref S[373]), 6d, 1d);
_ = J.M(G_156, N.hintOnce, ref S[374], "barn-gate", "Bell is out. Call her to the flagstone under the loft with water, then land on her.", 8d);
_ = J.M(G_156, N.save, ref S[375]);
return default(Val);
}
public static Val Barn_19_lowerStair(Val self, Val quiet_157) { Val G_158 = J.Get(self, N.G, ref S[376]);
if (!J.T(J.Get(J.Get(self, N.S, ref S[377]), N.stair, ref S[378]))) { _ = J.Set(J.Get(self, N.S, ref S[380]), N.stair, ref S[381], 1d);
_ = J.M(G_158, N.save, ref S[382]);
}
{ Arr t24 = J.It(J.Get(self, N.segs, ref S[383])); for (int it24 = 0; it24 < t24.n; it24++) { Val s_159 = t24.a[it24];
{ _ = J.Set(s_159, N.on, ref S[384], true);
if (J.T(quiet_157)) { _ = J.Set(s_159, N.t, ref S[385], 1d);
}
if (!J.T(J.M(M_world.ramps_155, N.includes, ref S[386], J.Get(s_159, N.ramp, ref S[387])))) { _ = J.M(M_world.ramps_155, N.push, ref S[388], J.Get(s_159, N.ramp, ref S[389]));
}
} } }
if (!J.T(quiet_157)) { _ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_input.rumble_8(0.8d, 0.6d, 400d);
_ = J.M(J.Get(G_158, N.ui, ref S[390]), N.banner, ref S[391], "the Bellwether Barn", "The stair comes down", "Up round the hay tower");
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(self, N.fold, ref S[392]), N.c, ref S[393]), N.clone, ref S[394]), N.setY, ref S[395], (J.Yn(J.Get(J.Get(self, N.fold, ref S[396]), N.c, ref S[397]), ref S[398]) + 1.5d)), J.O(L11, 60d, 16773312d, 7d, 1d, 0.5d, 3d));
}
return default(Val);
}
public static Val Barn_19_fireAt(Val self, Val pos_160, Val r_161) { if ((!J.T(J.M(self, N.here, ref S[399])) || J.T(J.Get(J.Get(self, N.S, ref S[400]), N.gate, ref S[401])))) { return (Val)(false);
}
Val g_162 = J.Get(self, N.gateAt, ref S[402]);
if (((Lib.Hypot((J.Xn(pos_160, ref S[407]) - J.Xn(g_162, ref S[408])), (J.Zn(pos_160, ref S[409]) - J.Zn(g_162, ref S[410]))) < J.N(J.Add(r_161, (Val)(1.5d)))) && (Math.Abs(((J.Yn(pos_160, ref S[413]) - J.Yn(g_162, ref S[414])) - 0.8d)) < 2.4d))) { _ = J.M(self, N.burnGate, ref S[415]);
return (Val)(true);
}
return (Val)(false);
}
public static Val Barn_19_targets(Val self, Val consider_163, Val wantFire_164) { if (!J.T(J.M(self, N.here, ref S[416]))) { return default(Val);
}
Val k_165 = (J.T(wantFire_164) ? (Val)("fire") : J.Get(J.Get(J.Get(self, N.G, ref S[417]), N.spells, ref S[418]), N.kind, ref S[419]));
Val p_166 = J.Get(J.Get(J.Get(self, N.G, ref S[420]), N.player, ref S[421]), N.pos, ref S[422]);
if ((((J.Eq(k_165, (Val)("fire")) || J.Eq(k_165, (Val)("ember"))) && !J.T(J.Get(J.Get(self, N.S, ref S[423]), N.gate, ref S[424]))) && (Lib.Hypot((J.Xn(p_166, ref S[431]) - J.Xn(J.Get(self, N.gateAt, ref S[432]), ref S[433])), (J.Zn(p_166, ref S[434]) - J.Zn(J.Get(self, N.gateAt, ref S[435]), ref S[436]))) < 13d))) { _ = J.C(consider_163, J.M(J.M(J.Get(self, N.gateAt, ref S[437]), N.clone, ref S[438]), N.setY, ref S[439], (J.Yn(J.Get(self, N.gateAt, ref S[440]), ref S[441]) + 0.8d)), 0.3d);
}
return default(Val);
}
public static Val Barn_19_tick(Val self, Val dt_167) { Val G_168 = J.Get(self, N.G, ref S[442]);
Val p_169 = J.Get(J.Get(G_168, N.player, ref S[443]), N.pos, ref S[444]);
{ Arr t25 = J.It(J.Get(J.Get(self, N.W, ref S[445]), N.lumbs, ref S[446])); for (int it25 = 0; it25 < t25.n; it25++) { Val l_170 = t25.a[it25];
{ if ((((J.Eq(J.Get(l_170, N.grp, ref S[447]), (Val)("barn1")) && !J.T(J.Get(l_170, N.@float, ref S[448]))) && (J.Yn(J.Get(l_170, N.pos, ref S[453]), ref S[454]) < (J.Yn(J.Get(self, N.f1, ref S[455]), ref S[456]) - 2d))) && (J.N(J.Set(l_170, N.downT, ref S[460], J.Add((J.T(out Val t27, J.Get(l_170, N.downT, ref S[459])) ? t27 : (Val)(0d)), dt_167))) > 3d))) { _ = J.Set(l_170, N.downT, ref S[461], 0d);
_ = J.M(J.Get(self, N.W, ref S[462]), N.lost, ref S[463], l_170);
}
} } }
{ Arr t28 = J.It(J.Get(self, N.segs, ref S[464])); for (int it28 = 0; it28 < t28.n; it28++) { Val s_171 = t28.a[it28];
{ if ((J.T(J.Get(s_171, N.on, ref S[465])) && (J.N(J.Get(s_171, N.t, ref S[467])) < 1d))) { _ = J.Set(s_171, N.t, ref S[469], Lib.Min(1d, J.N(J.Add(J.Get(s_171, N.t, ref S[468]), (Val)((J.N(dt_167) * 1.4d))))));
double k_172 = Lib.Max(0d, Lib.Min(1d, ((J.N(J.Get(s_171, N.t, ref S[470])) * SEGS_16) - (J.N(J.Get(s_171, N.k, ref S[471])) * 0.6d))));
_ = J.Set(J.Get(s_171, N.g, ref S[473]), N.visible, ref S[474], (k_172 > 0d));
_ = J.M(J.Get(J.Get(s_171, N.g, ref S[475]), N.scale, ref S[476]), N.set, ref S[477], 1d, 1d, Lib.Max(0.01d, k_172));
if (((k_172 >= 1d) && !J.T(J.Get(s_171, N.thud, ref S[478])))) { _ = J.Set(s_171, N.thud, ref S[479], true);
_ = M_audio.sfx_20((Val)("land"), 0.6d);
}
} else if (J.T(J.Get(s_171, N.on, ref S[480]))) { _ = J.Set(J.Get(s_171, N.g, ref S[482]), N.visible, ref S[483], true);
}

} } }
if ((!J.T(J.Get(J.Get(self, N.S, ref S[484]), N.gate, ref S[485])) && (Lib.Hypot((J.Xn(p_169, ref S[492]) - J.Xn(J.Get(self, N.stallC, ref S[493]), ref S[494])), (J.Zn(p_169, ref S[495]) - J.Zn(J.Get(self, N.stallC, ref S[496]), ref S[497]))) < 9d))) { _ = J.M(G_168, N.hintOnce, ref S[498], "barn-stall", "Bell, the bellwether, behind a gate of gorse. Gorse burns.", 7d);
}
if ((((J.T(J.Get(J.Get(self, N.S, ref S[499]), N.gate, ref S[500])) && !J.T(J.Get(J.Get(self, N.S, ref S[501]), N.stair, ref S[502]))) && (J.Yn(p_169, ref S[506]) > (J.Yn(J.Get(self, N.f2, ref S[507]), ref S[508]) - 0.5d))) && (Lib.Hypot((J.Xn(p_169, ref S[515]) - J.Xn(J.Get(self, N.f2, ref S[516]), ref S[517])), (J.Zn(p_169, ref S[518]) - J.Zn(J.Get(self, N.f2, ref S[519]), ref S[520]))) < 7d))) { _ = J.M(G_168, N.hintOnce, ref S[521], "barn-plank", "A fold across the plank. Two lumbs in it and something comes down. Gust them along, or walk behind them.", 8d);
}
return default(Val);
}
}
}

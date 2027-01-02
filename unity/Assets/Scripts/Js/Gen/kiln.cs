// Written by unity/tools/translate from src/kiln.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_kiln {
static readonly Site[] S = new Site[294];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
static readonly Lit L2 = new Lit(N.color, N.flatShading);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L4 = new Lit(N.dir, N.none);
static readonly Lit L5 = new Lit(N.dir);
static readonly Lit L6 = new Lit(N.dir, N.baked);
static readonly Lit L7 = new Lit(N.color);
static readonly Lit L8 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L9 = new Lit(N.x, N.y, N.z);
static readonly Lit L10 = new Lit(N.color, N.life, N.size);
public static double F1_11;
public static double F2_12;
public static double TOP_13;
public static double R1_14;
public static double R2_15;
public static double RT_16;
public static double HEAT_T_17;
public static double HEAT_R_18;
public static double DOUSE_T_19;
public static Val BAKE_C_20;
public static readonly Cls Kiln_21 = new Cls("Kiln");
static Arr kept173;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; F1_11 = default(double); F2_12 = default(double); TOP_13 = default(double); R1_14 = default(double); R2_15 = default(double); RT_16 = default(double); HEAT_T_17 = default(double); HEAT_R_18 = default(double); DOUSE_T_19 = default(double); BAKE_C_20 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_dungeon.Init();
M_shaders.Init();
M_world.Init();
M_audio.Init();
M_fx.Init();
M_entities.Init();
Main();
}
static Val Main() { Val self = default(Val);
F1_11 = 8d;
F2_12 = 15d;
TOP_13 = 23d;
R1_14 = 7d;
R2_15 = 7d;
RT_16 = 6d;
HEAT_T_17 = 4.5d;
HEAT_R_18 = 6.5d;
DOUSE_T_19 = 12d;
BAKE_C_20 = (Val)new Three.Color(12608570d);
Kiln_21.Setup((Val)M_dungeon.Dungeon_16);
Kiln_21.ctor = (Fn)J.F1(Kiln_21_ctor).o;
Kiln_21.Method(N.solidHit, J.F1(Kiln_21_solidHit));
Kiln_21.Method(N.fireAt, J.F2(Kiln_21_fireAt));
Kiln_21.Method(N.waterAt, J.F2(Kiln_21_waterAt));
Kiln_21.Method(N.targets, J.F3(Kiln_21_targets));
Kiln_21.Method(N.douse, J.F0(Kiln_21_douse));
Kiln_21.Method(N.relight, J.F0(Kiln_21_relight));
Kiln_21.Method(N.tick, J.F1(Kiln_21_tick));
Kiln_21.Method(N.prize, J.F0(Kiln_21_prize));
return default(Val);
}
public static Val Kiln_21_ctor(Val self, Val G_22) { Val Sl_23 = default(Val);
Val C_24 = default(Val);
double y0_25 = default(double);
Val lv_26 = default(Val);
Val brickM_28 = default(Val);
_ = M_dungeon.Dungeon_16_ctor(self, G_22, J.O(L0, "skiln", "skiln", "slip", "slip", "slip", "Bottle Kiln", "The Bottle Kiln", "east of Slipdale", "Clay climbs, fire sets it", "Reach the top of the Bottle Kiln", "The Bottle Kiln keeps the dale's rules: the wind leans soft clay, fire sets it, water softens it.", 10115646d, J.O(L1, "The Kiln Mitts", "A ground pound sets the ground round you alight", 16751184d)));
Sl_23 = J.Set(self, N.Sl, ref S[1], J.Get(G_22, N.slip, ref S[0]));
C_24 = J.Get(self, N.C, ref S[2]);
y0_25 = J.Gn(self, N.y0, ref S[3]);
lv_26 = J.Get(self, N.lv, ref S[4]);
Val L_27(double c_39) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, c_39, true)));
brickM_28 = L_27(11033146d);
Val darkM_29 = L_27(3811876d);
Val sootM_30 = L_27(5917250d);
Val at_31 = J.Set(self, N.at, ref S[15], J.F3((_3, a_40, b_41, y_42) => (Val)new Three.Vector3(((J.Xn(C_24, ref S[5]) + (J.Xn(J.Get(self, N.dir, ref S[6]), ref S[7]) * J.N(a_40))) + (J.Xn(J.Get(self, N.side, ref S[8]), ref S[9]) * J.N(b_41))), y_42, ((J.Zn(C_24, ref S[10]) + (J.Zn(J.Get(self, N.dir, ref S[11]), ref S[12]) * J.N(a_40))) + (J.Zn(J.Get(self, N.side, ref S[13]), ref S[14]) * J.N(b_41))))));
Val A_32 = J.M(J.Get(self, N.dir, ref S[16]), N.clone, ref S[17]);
Val B_33 = J.M(J.Get(self, N.side, ref S[18]), N.clone, ref S[19]);
_ = J.Set(self, N.decks, ref S[20], J.A());
Val deck_34(Val p_43, double y_44, double r_45) { Val d_46 = J.O(L3, J.X(p_43, ref S[21]), J.Z(p_43, ref S[22]), r_45, y_44);
_ = J.M(J.Get(self, N.decks, ref S[23]), N.push, ref S[24], d_46);
_ = J.M(J.Get(Sl_23, N.decks, ref S[25]), N.push, ref S[26], d_46);
return d_46;
}
Val posts_35(Val c_47, double top_48, double rr_49) { { Arr t1 = (kept173 ??= J.It(J.A(0.25d, 0.75d, 1.25d, 1.75d))); for (int it1 = 0; it1 < t1.n; it1++) { Val k_50 = t1.a[it1];
{ double an_51 = (J.N(k_50) * Math.PI);
double x_52 = (J.Xn(c_47, ref S[27]) + (Lib.Cos(an_51) * rr_49));
double z_53 = (J.Zn(c_47, ref S[28]) + (Lib.Sin(an_51) * rr_49));
Val m_54 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.7d, 0.9d, ((top_48 - y0_25) + 1d), 7d), brickM_28));
_ = J.M(J.Get(m_54, N.position, ref S[29]), N.set, ref S[30], x_52, (((y0_25 + top_48) - 1d) / 2d), z_53);
_ = J.Set(m_54, N.castShadow, ref S[31], true);
_ = J.Set(J.Get(m_54, N.userData, ref S[33]), N.look, ref S[34], "brick");
_ = J.M(M_world.colliders_155, N.push, ref S[35], J.O(L3, x_52, z_53, 0.85d, (top_48 - 1.2d)));
} } }
return default(Val);
}
Val f1_36 = J.Set(self, N.f1, ref S[36], J.C(at_31, (-6d), 0d, (y0_25 + F1_11)));
_ = J.M(self, N.floor, ref S[37], f1_36, (y0_25 + F1_11), R1_14, 16756848d);
_ = deck_34(f1_36, (y0_25 + F1_11), R1_14);
_ = posts_35(f1_36, (y0_25 + F1_11), 5.2d);
{ Val hp_55 = J.Set(self, N.hearthAt, ref S[38], J.C(at_31, (-6d), (-12.2d), y0_25));
Val g_56 = J.C(lv_26, (Val)new Three.Group());
_ = J.M(J.Get(g_56, N.position, ref S[39]), N.copy, ref S[40], hp_55);
{ double k_58 = 0d;
for (; (k_58 < 9d); k_58++) { { double an_59 = ((k_58 / 9d) * 6.283d);
Val s_60 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.7d, 0.55d, 0.5d), brickM_28));
_ = J.M(J.Get(s_60, N.position, ref S[41]), N.set, ref S[42], (J.Xn(hp_55, ref S[43]) + (Lib.Cos(an_59) * 1.5d)), (y0_25 + 0.27d), (J.Zn(hp_55, ref S[44]) + (Lib.Sin(an_59) * 1.5d)));
_ = J.Set(J.Get(s_60, N.rotation, ref S[46]), N.y, ref S[47], (-an_59));
} } }
Val bz_57 = J.Set(self, N.hearth, ref S[51], J.New((Val)M_entities.Brazier_59, "skiln-hearth", J.M(J.M(hp_55, N.clone, ref S[48]), N.setY, ref S[49], (y0_25 + 0.2d)), J.Get(G_22, N.scene, ref S[50])));
_ = J.Set(J.Get(J.Get(bz_57, N.obj, ref S[54]), N.userData, ref S[55]), N.level, ref S[56], "slip");
_ = J.M(J.M(J.Get(bz_57, N.top, ref S[57]), N.copy, ref S[58], hp_55), N.setY, ref S[59], (y0_25 + 0.9d));
_ = J.M(bz_57, N.light, ref S[60], G_22, true);
_ = J.Set(self, N.heatGlow, ref S[61], M_fx.glowSprite_24((Val)(16742960d), 9d, 0.35d));
_ = J.M(J.M(J.Get(J.Get(self, N.heatGlow, ref S[62]), N.position, ref S[63]), N.copy, ref S[64], hp_55), N.setY, ref S[65], (y0_25 + 1.5d));
_ = J.C(lv_26, J.Get(self, N.heatGlow, ref S[66]));
_ = J.Set(self, N.douseT, ref S[67], 0d);
}
{ Val b_61 = J.C(at_31, (-6d), (-17.65d), 0d);
_ = J.Set(b_61, N.y, ref S[70], M_world.groundAt_145(J.Xn(b_61, ref S[68]), J.Zn(b_61, ref S[69]), (y0_25 + 3d)));
_ = J.Set(self, N.colG, ref S[73], J.M(Sl_23, N.column, ref S[71], "KG", b_61, (Lib.Hypot(9.5d, ((y0_25 + F1_11) - J.Yn(b_61, ref S[72]))) + 3d), J.O(L4, B_33, true)));
}
Val f2_37 = J.Set(self, N.f2, ref S[74], J.C(at_31, 5d, 0d, (y0_25 + F2_12)));
_ = J.M(self, N.floor, ref S[75], f2_37, (y0_25 + F2_12), R2_15, 16756848d);
_ = deck_34(f2_37, (y0_25 + F2_12), R2_15);
_ = posts_35(f2_37, (y0_25 + F2_12), 5.2d);
_ = J.Set(self, N.colR, ref S[77], J.M(Sl_23, N.column, ref S[76], "KR", J.C(at_31, (-3.3d), 0d, (y0_25 + F1_11)), (F2_12 - F1_11), J.O(L4, A_32, true)));
Val ch_38 = J.Set(self, N.chim, ref S[78], J.C(at_31, (((5d + 1.15d) + 8.8d) + RT_16), 0d, y0_25));
{ Val prof_62 = J.M(J.A(J.A((RT_16 + 1.6d), 0d), J.A((RT_16 + 1.2d), ((TOP_13 - 1d) * 0.45d)), J.A((RT_16 - 0.2d), (TOP_13 - 1.6d)), J.A(RT_16, (TOP_13 - 1d))), N.map, ref S[79], J.F1((_6, p6_0) => { Val r_65 = J.At(p6_0, 0d);
Val y_66 = J.At(p6_0, 1d);
return (Val)new Three.Vector2(r_65, y_66); }));
Val m_63 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.LatheGeometry(prof_62, 18d), brickM_28));
_ = J.M(J.M(J.Get(m_63, N.position, ref S[80]), N.copy, ref S[81], ch_38), N.setY, ref S[82], y0_25);
_ = J.Set(J.Get(m_63, N.userData, ref S[84]), N.look, ref S[85], "brick");
_ = J.Set(m_63, N.castShadow, ref S[87], J.Set(m_63, N.receiveShadow, ref S[86], true));
{ double k_67 = 0d;
for (; (k_67 < 3d); k_67++) { { Val band_68 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.TorusGeometry(((RT_16 + 1.45d) - (k_67 * 0.5d)), 0.18d, 5d, 28d), sootM_30));
_ = J.Set(J.Get(band_68, N.rotation, ref S[89]), N.x, ref S[90], (Math.PI / 2d));
_ = J.M(J.M(J.Get(band_68, N.position, ref S[91]), N.copy, ref S[92], ch_38), N.setY, ref S[93], ((y0_25 + 3d) + (k_67 * 6.5d)));
} } }
_ = J.M(M_world.colliders_155, N.push, ref S[94], J.O(L3, J.X(ch_38, ref S[95]), J.Z(ch_38, ref S[96]), (RT_16 + 0.8d), ((y0_25 + TOP_13) - 1.2d)));
Val T_64 = J.M(J.M(ch_38, N.clone, ref S[97]), N.setY, ref S[98], (y0_25 + TOP_13));
_ = J.M(self, N.floor, ref S[99], T_64, (y0_25 + TOP_13), RT_16, 16765562d);
_ = deck_34(ch_38, (y0_25 + TOP_13), RT_16);
_ = J.M(self, N.makeChest, ref S[100], J.M(J.M(T_64, N.clone, ref S[101]), N.addScaledVector, ref S[102], A_32, 2.2d), 4864554d, 16756848d);
_ = J.M(self, N.beam, ref S[103], J.M(J.M(T_64, N.clone, ref S[104]), N.setY, ref S[105], ((y0_25 + TOP_13) + 6d)), 16756848d);
}
_ = J.Set(self, N.colT, ref S[107], J.M(Sl_23, N.column, ref S[106], "KT", J.C(at_31, 5d, 0d, (y0_25 + F2_12)), (Lib.Hypot(8.8d, (TOP_13 - F2_12)) + 3d), J.O(L5, A_32)));
_ = J.Set(self, N.post, ref S[109], J.M(Sl_23, N.column, ref S[108], "KP", J.C(at_31, 10d, 0d, (y0_25 + F2_12)), 5d, J.O(L6, B_33, true)));
{ Val mo_69 = J.C(lv_26, (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.1d, 12d), (Val)new Three.MeshBasicMaterial(J.O(L7, 2757128d))));
Val p_70 = J.M(J.M(J.M(ch_38, N.clone, ref S[110]), N.addScaledVector, ref S[111], A_32, (-(RT_16 + 1.62d))), N.setY, ref S[112], (y0_25 + 1.2d));
_ = J.M(J.Get(mo_69, N.position, ref S[113]), N.copy, ref S[114], p_70);
_ = J.M(mo_69, N.lookAt, ref S[115], J.M(J.M(p_70, N.clone, ref S[116]), N.addScaledVector, ref S[117], A_32, (-1d)));
Val gl_71 = M_fx.glowSprite_24((Val)(16742960d), 3d, 0.4d);
_ = J.M(J.Get(gl_71, N.position, ref S[118]), N.copy, ref S[119], p_70);
_ = J.C(lv_26, gl_71);
}
return default(Val);
}
public static Val Kiln_21_solidHit(Val self, Val pos_72) { if (!J.T(J.M(self, N.here, ref S[120]))) { return (Val)(false);
}
{ Arr t7 = J.It(J.Get(self, N.decks, ref S[121])); for (int it7 = 0; it7 < t7.n; it7++) { Val d_73 = t7.a[it7];
{ if ((((Lib.Hypot((J.Xn(pos_72, ref S[127]) - J.Xn(d_73, ref S[128])), (J.Zn(pos_72, ref S[129]) - J.Zn(d_73, ref S[130]))) < J.Gn(d_73, N.r, ref S[131])) && (J.Yn(pos_72, ref S[134]) < J.N(J.Add(J.Get(d_73, N.top, ref S[135]), (Val)(0.25d))))) && (J.Yn(pos_72, ref S[138]) > (J.N(J.Get(d_73, N.top, ref S[139])) - 0.9d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Kiln_21_fireAt(Val self, Val pos_74, Val r_75) { if ((!J.T(J.M(self, N.here, ref S[140])) || J.T(J.Get(J.Get(self, N.hearth, ref S[141]), N.lit, ref S[142])))) { return (Val)(false);
}
if ((J.N(J.M(pos_74, N.distanceTo, ref S[146], J.Get(J.Get(self, N.hearth, ref S[147]), N.top, ref S[148]))) < J.N(J.Add((Val)(1.6d), r_75)))) { _ = J.M(self, N.relight, ref S[149]);
return (Val)(true);
}
return (Val)(false);
}
public static Val Kiln_21_waterAt(Val self, Val pos_76, Val r_77) { if ((!J.T(J.M(self, N.here, ref S[150])) || !J.T(J.Get(J.Get(self, N.hearth, ref S[151]), N.lit, ref S[152])))) { return (Val)(false);
}
if ((J.N(J.M(pos_76, N.distanceTo, ref S[156], J.Get(J.Get(self, N.hearth, ref S[157]), N.top, ref S[158]))) < J.N(J.Add((Val)(1.8d), r_77)))) { _ = J.M(self, N.douse, ref S[159]);
return (Val)(true);
}
return (Val)(false);
}
public static Val Kiln_21_targets(Val self, Val consider_78, Val wantFire_79, Val wantWater_80) { if (!J.T(J.M(self, N.here, ref S[160]))) { return default(Val);
}
Val G_81 = J.Get(self, N.G, ref S[161]);
Val p_82 = J.Get(J.Get(G_81, N.player, ref S[162]), N.pos, ref S[163]);
Val h_83 = J.Get(J.Get(self, N.hearth, ref S[164]), N.top, ref S[165]);
Val k_84 = (J.T(wantFire_79) ? (Val)("ember") : (J.T(wantWater_80) ? (Val)("tide") : J.Get(J.Get(G_81, N.spells, ref S[166]), N.kind, ref S[167])));
if (((Lib.Hypot((J.Xn(h_83, ref S[172]) - J.Xn(p_82, ref S[173])), (J.Zn(h_83, ref S[174]) - J.Zn(p_82, ref S[175]))) > 18d) || (Math.Abs((J.Yn(h_83, ref S[178]) - J.Yn(p_82, ref S[179]))) > 6d))) { return default(Val);
}
if (((J.Eq(k_84, (Val)("tide")) || J.Eq(k_84, (Val)("water"))) && J.T(J.Get(J.Get(self, N.hearth, ref S[180]), N.lit, ref S[181])))) { _ = J.C(consider_78, J.M(h_83, N.clone, ref S[182]), 0.3d);
}
if (((J.Eq(k_84, (Val)("ember")) || J.Eq(k_84, (Val)("fire"))) && !J.T(J.Get(J.Get(self, N.hearth, ref S[183]), N.lit, ref S[184])))) { _ = J.C(consider_78, J.M(h_83, N.clone, ref S[185]), 0.1d);
}
return default(Val);
}
public static Val Kiln_21_douse(Val self) { Val G_85 = J.Get(self, N.G, ref S[186]);
_ = J.M(J.Get(self, N.hearth, ref S[187]), N.snuff, ref S[188]);
_ = J.Set(self, N.douseT, ref S[189], DOUSE_T_19);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(J.Get(self, N.hearth, ref S[190]), N.top, ref S[191]), N.clone, ref S[192]), J.O(L8, 30d, 14215408d, 4d, 0.8d, 0.6d, 2d));
_ = J.M(G_85, N.hintOnce, ref S[193], "skiln-doused", "The hearth is out, for now. Take your time.", 6d);
return default(Val);
}
public static Val Kiln_21_relight(Val self) { Val G_86 = J.Get(self, N.G, ref S[194]);
_ = J.Set(self, N.douseT, ref S[195], 0d);
_ = J.M(J.Get(self, N.hearth, ref S[196]), N.light, ref S[197], G_86, true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(J.Get(self, N.hearth, ref S[198]), N.top, ref S[199]), N.clone, ref S[200]), J.O(L8, 30d, 16751184d, 5d, 0.8d, 0.5d, 2d));
return default(Val);
}
public static Val Kiln_21_tick(Val self, Val dt_87) { Val p_90 = default(Val);
Val G_88 = J.Get(self, N.G, ref S[201]);
Val Sl_89 = J.Get(self, N.Sl, ref S[202]);
p_90 = J.Get(J.Get(G_88, N.player, ref S[203]), N.pos, ref S[204]);
double y0_91 = J.Gn(self, N.y0, ref S[205]);
if (((!J.T(J.Get(J.Get(self, N.hearth, ref S[206]), N.lit, ref S[207])) && (J.Gn(self, N.douseT, ref S[209]) > 0d)) && (J.Set(self, N.douseT, ref S[213], (J.Gn(self, N.douseT, ref S[212]) - J.N(dt_87))) <= 0d))) { _ = J.M(self, N.relight, ref S[214]);
}
_ = J.Set(J.Get(J.Get(self, N.heatGlow, ref S[220]), N.material, ref S[221]), N.opacity, ref S[222], (J.T(J.Get(J.Get(self, N.hearth, ref S[217]), N.lit, ref S[218])) ? (0.3d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[219])) * 5d)) * 0.06d)) : 0d));
{ Val c_93 = J.Get(self, N.colG, ref S[223]);
bool near_94 = (Lib.Hypot((J.Xn(J.Get(c_93, N.bed, ref S[232]), ref S[233]) - J.Xn(J.Get(self, N.hearthAt, ref S[234]), ref S[235])), (J.Zn(J.Get(c_93, N.bed, ref S[236]), ref S[237]) - J.Zn(J.Get(self, N.hearthAt, ref S[238]), ref S[239]))) < HEAT_R_18);
if (((((J.T(J.Get(c_93, N.soft, ref S[240])) && J.Eq(J.Get(c_93, N.state, ref S[241]), (Val)("up"))) && (J.N(J.Get(c_93, N.k, ref S[243])) >= 1d)) && near_94) && J.T(J.Get(J.Get(self, N.hearth, ref S[244]), N.lit, ref S[245])))) { _ = J.Set(c_93, N.heat, ref S[247], J.Add((J.T(out Val t9, J.Get(c_93, N.heat, ref S[246])) ? t9 : (Val)(0d)), dt_87));
double k_95 = Lib.Min(1d, (J.N(J.Get(c_93, N.heat, ref S[248])) / HEAT_T_17));
_ = J.M(J.M(J.Get(J.Get(c_93, N.mat, ref S[249]), N.color, ref S[250]), N.setHex, ref S[251], 9736070d), N.lerp, ref S[252], BAKE_C_20, (k_95 * 0.7d));
if ((Lib.Random() < ((J.N(dt_87) * 10d) * k_95))) { _ = M_fx.spawn_19(J.M(Sl_89, N.mid, ref S[253], c_93), J.O(L9, ((Lib.Random() - 0.5d) * 2d), 2.2d, ((Lib.Random() - 0.5d) * 2d)), J.O(L10, 14207152d, 0.9d, 0.6d));
}
if ((J.N(J.Get(c_93, N.heat, ref S[255])) > HEAT_T_17)) { _ = J.Set(c_93, N.heat, ref S[256], 0d);
_ = J.M(Sl_89, N.bake, ref S[257], c_93);
_ = J.M(G_88, N.hintOnce, ref S[258], "skiln-set", ((J.N(J.Get(c_93, N.lean, ref S[260])) > 0.7d) ? "The hearth has set it where it leans." : "The hearth set it before it reached the floor. Soften it with Tide, or put the fire out first."), 9d);
}
} else if ((!J.T(J.Get(c_93, N.soft, ref S[261])) || !J.Eq(J.Get(c_93, N.state, ref S[262]), (Val)("up")))) { _ = J.Set(c_93, N.heat, ref S[263], 0d);
}

}
bool near_92(Val q_96, double r_97, double dy_98) => ((Lib.Hypot((J.Xn(p_90, ref S[268]) - J.Xn(q_96, ref S[269])), (J.Zn(p_90, ref S[270]) - J.Zn(q_96, ref S[271]))) < r_97) && (Math.Abs((J.Yn(p_90, ref S[274]) - J.Yn(q_96, ref S[275]))) < dy_98));
if (near_92(J.Get(J.Get(self, N.colG, ref S[276]), N.bed, ref S[277]), 9d, 4d)) { _ = J.M(G_88, N.hintOnce, ref S[278], "skiln-hearth", "A clay bed by the hearth, under the floor above. The hearth sets soft clay near it in a few breaths: raise a column and lean it quickly, or put the fire out first.", 12d);
}
if ((((J.Yn(p_90, ref S[280]) > ((y0_91 + F1_11) - 0.5d)) && (J.Yn(p_90, ref S[282]) < ((y0_91 + F1_11) + 2d))) && near_92(J.Get(self, N.f1, ref S[283]), (R1_14 + 1d), 3d))) { _ = J.M(G_88, N.hintOnce, ref S[284], "skiln-f1", "Terra raises clay on a bed, and whatever stands on the bed with it. Step off before it gives.", 10d);
}
if ((((J.Yn(p_90, ref S[286]) > ((y0_91 + F2_12) - 0.5d)) && (J.Yn(p_90, ref S[288]) < ((y0_91 + F2_12) + 2d))) && near_92(J.Get(self, N.f2, ref S[289]), (R2_15 + 1d), 3d))) { _ = J.M(G_88, N.hintOnce, ref S[290], "skiln-f2", "Lean this column onto the chimney. The baked post in its way would stop it short: soften the post and knock it down first.", 10d);
}
return default(Val);
}
public static Val Kiln_21_prize(Val self) { _ = J.M(J.Get(J.Get(self, N.G, ref S[291]), N.ui, ref S[292]), N.hint, ref S[293], "A ground pound now sets the ground round you alight.", 7d);
return default(Val);
}
}
}

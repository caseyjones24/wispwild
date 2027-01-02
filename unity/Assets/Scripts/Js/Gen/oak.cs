// Written by unity/tools/translate from src/oak.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_oak {
static readonly Site[] S = new Site[264];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
static readonly Lit L2 = new Lit(N.color, N.flatShading);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L4 = new Lit(N.color);
static readonly Lit L5 = new Lit(N.step, N.min, N.max, N.basket);
static readonly Lit L6 = new Lit(N.step, N.min, N.max);
static readonly Lit L7 = new Lit(N.step, N.min, N.max, N.plank, N.@fixed);
static readonly Lit L8 = new Lit(N.u);
static readonly Lit L9 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L10 = new Lit(N.x, N.y, N.z);
static readonly Lit L11 = new Lit(N.color, N.life, N.size);
public static double F1_11;
public static double F2_12;
public static double TOP_13;
public static double R1_14;
public static double R2_15;
public static double RT_16;
public static double TR_17;
public static double DOUSE_T_18;
public static double HEAT_EVERY_19;
public static readonly Cls Oak_20 = new Cls("Oak");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; F1_11 = default(double); F2_12 = default(double); TOP_13 = default(double); R1_14 = default(double); R2_15 = default(double); RT_16 = default(double); TR_17 = default(double); DOUSE_T_18 = default(double); HEAT_EVERY_19 = default(double); }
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
F2_12 = 14d;
TOP_13 = 22d;
R1_14 = 5d;
R2_15 = 5d;
RT_16 = 6d;
TR_17 = 4.5d;
DOUSE_T_18 = 16d;
HEAT_EVERY_19 = 1.2d;
Oak_20.Setup((Val)M_dungeon.Dungeon_16);
Oak_20.ctor = (Fn)J.F1(Oak_20_ctor).o;
Oak_20.Method(N.solidHit, J.F1(Oak_20_solidHit));
Oak_20.Method(N.fireAt, J.F2(Oak_20_fireAt));
Oak_20.Method(N.waterAt, J.F2(Oak_20_waterAt));
Oak_20.Method(N.targets, J.F3(Oak_20_targets));
Oak_20.Method(N.douse, J.F0(Oak_20_douse));
Oak_20.Method(N.relight, J.F0(Oak_20_relight));
Oak_20.Method(N.tick, J.F1(Oak_20_tick));
Oak_20.Method(N.prize, J.F0(Oak_20_prize));
return default(Val);
}
public static Val Oak_20_ctor(Val self, Val G_21) { Val W_22 = default(Val);
Val C_23 = default(Val);
double y0_24 = default(double);
Val barkM_27 = default(Val);
Val at_30 = default(Val);
Val steps_36 = default(Val);
double BY_37 = default(double);
_ = M_dungeon.Dungeon_16_ctor(self, G_21, J.O(L0, "oak", "shoak", "sway", "sway", "sway", "Hollow Oak", "The Hollow Oak", "east of Swaybough", "Its lianas still hang", "Reach the crown of the Hollow Oak", "The Hollow Oak keeps the forest's rules: water grows a liana, fire burns it shorter.", 6969924d, J.O(L1, "The Bark Bracers", "Jump against a trunk or a rock and you cling to it, and can kick off any time", 11067514d)));
W_22 = J.Set(self, N.W, ref S[1], J.Get(G_21, N.sway, ref S[0]));
C_23 = J.Get(self, N.C, ref S[2]);
y0_24 = J.Gn(self, N.y0, ref S[3]);
Val lv_25 = J.Get(self, N.lv, ref S[4]);
Val L_26(double c_38) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, c_38, true)));
barkM_27 = L_26(5128240d);
Val deadM_28 = L_26(6969928d);
Val mossM_29 = L_26(5929530d);
at_30 = J.Set(self, N.at, ref S[15], J.F3((_3, a_39, b_40, y_41) => (Val)new Three.Vector3(((J.Xn(C_23, ref S[5]) + (J.Xn(J.Get(self, N.dir, ref S[6]), ref S[7]) * J.N(a_39))) + (J.Xn(J.Get(self, N.side, ref S[8]), ref S[9]) * J.N(b_40))), y_41, ((J.Zn(C_23, ref S[10]) + (J.Zn(J.Get(self, N.dir, ref S[11]), ref S[12]) * J.N(a_39))) + (J.Zn(J.Get(self, N.side, ref S[13]), ref S[14]) * J.N(b_40))))));
_ = J.Set(self, N.decks, ref S[16], J.A());
Val deck_31(Val p_42, double y_43, double r_44) { Val f_45 = J.M(self, N.floor, ref S[17], p_42, y_43, r_44, 11067514d);
_ = J.M(J.Get(self, N.decks, ref S[18]), N.push, ref S[19], J.O(L3, J.X(p_42, ref S[20]), J.Z(p_42, ref S[21]), r_44, y_43));
return f_45;
}
Val limb_32(Val a_46, Val b_47, double r_48) => J.M(W_22, N.limb, ref S[22], a_46, b_47, r_48, barkM_27);
{ Val prof_49 = J.M(J.A(J.A((TR_17 + 2.2d), 0d), J.A((TR_17 + 0.6d), 2.5d), J.A(TR_17, 8d), J.A((TR_17 - 0.3d), (TOP_13 - 3d)), J.A((TR_17 + 0.4d), (TOP_13 - 0.8d)), J.A((RT_16 - 0.2d), (TOP_13 - 0.6d))), N.map, ref S[23], J.F1((_6, p6_0) => { Val r_53 = J.At(p6_0, 0d);
Val y_54 = J.At(p6_0, 1d);
return (Val)new Three.Vector2(r_53, y_54); }));
Val m_50 = J.C(lv_25, (Val)new Three.Mesh((Val)new Three.LatheGeometry(prof_49, 14d), barkM_27));
_ = J.M(J.Get(m_50, N.position, ref S[24]), N.copy, ref S[25], J.C(at_30, 0d, 0d, y0_24));
_ = J.Set(m_50, N.castShadow, ref S[27], J.Set(m_50, N.receiveShadow, ref S[26], true));
_ = J.M(M_world.colliders_155, N.push, ref S[28], J.O(L3, J.X(J.Get(m_50, N.position, ref S[29]), ref S[30]), J.Z(J.Get(m_50, N.position, ref S[31]), ref S[32]), (TR_17 + 0.4d), ((y0_24 + TOP_13) - 0.4d)));
{ double k_55 = 0d;
for (; (k_55 < 7d); k_55++) { { double an_56 = (((k_55 / 7d) * 6.283d) + 0.3d);
Val r0_57 = J.M(J.C(at_30, 0d, 0d, y0_24), N.add, ref S[33], (Val)new Three.Vector3((Lib.Cos(an_56) * (TR_17 + 1d)), 0.4d, (Lib.Sin(an_56) * (TR_17 + 1d))));
Val r1_58 = J.M(J.M(r0_57, N.clone, ref S[34]), N.add, ref S[35], (Val)new Three.Vector3((Lib.Cos(an_56) * 4d), (-0.6d), (Lib.Sin(an_56) * 4d)));
_ = limb_32(r0_57, r1_58, 0.9d);
} } }
{ double k_59 = 0d;
for (; (k_59 < 9d); k_59++) { { double an_60 = ((k_59 / 9d) * 6.283d);
Val s_61 = J.C(lv_25, (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.5d, (1.6d + ((k_59 % 3d) * 0.6d)), 4d), deadM_28));
_ = J.M(J.M(J.Get(s_61, N.position, ref S[36]), N.copy, ref S[37], J.C(at_30, 0d, 0d, ((y0_24 + TOP_13) + 0.4d))), N.add, ref S[38], (Val)new Three.Vector3((Lib.Cos(an_60) * (RT_16 - 0.3d)), 0d, (Lib.Sin(an_60) * (RT_16 - 0.3d))));
} } }
Val mo_51 = J.C(lv_25, (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.3d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L4, 1709070d))));
Val mp_52 = J.C(at_30, (-(TR_17 + 0.15d)), 0d, (y0_24 + 1.6d));
_ = J.M(J.Get(mo_51, N.position, ref S[39]), N.copy, ref S[40], mp_52);
_ = J.M(mo_51, N.lookAt, ref S[41], J.C(at_30, (-10d), 0d, (y0_24 + 1.6d)));
{ double k_62 = 0d;
for (; (k_62 < 5d); k_62++) { { Val p_63 = J.C(at_30, ((-TR_17) + 0.2d), ((k_62 - 2d) * 1.6d), ((y0_24 + 4d) + (k_62 * 3.3d)));
Val mm_64 = J.C(lv_25, (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.9d, 6d, 4d), mossM_29));
_ = J.M(J.Get(mm_64, N.position, ref S[42]), N.copy, ref S[43], p_63);
_ = J.M(J.Get(mm_64, N.scale, ref S[44]), N.set, ref S[45], 1d, 0.5d, 1d);
} } }
}
Val f1_33 = J.Set(self, N.f1, ref S[46], J.C(at_30, (-9.5d), 0d, (y0_24 + F1_11)));
_ = deck_31(f1_33, (y0_24 + F1_11), R1_14);
_ = limb_32(J.C(at_30, ((-TR_17) + 0.4d), 0d, ((y0_24 + F1_11) - 3.5d)), J.C(at_30, (-9.5d), 0d, ((y0_24 + F1_11) - 0.6d)), 1.1d);
{ Val A_65 = J.C(at_30, (-9.5d), 6.6d, (y0_24 + 17d));
_ = limb_32(J.C(at_30, ((-TR_17) + 0.6d), 2.2d, (y0_24 + 15.5d)), J.M(J.M(A_65, N.clone, ref S[47]), N.setY, ref S[48], (J.Yn(A_65, ref S[49]) + 0.4d)), 0.55d);
_ = J.Set(self, N.basket, ref S[51], J.M(W_22, N.liana, ref S[50], "OB", A_65, (((17d - F1_11) - 1.3d) + 0.05d), J.O(L5, 4d, (((17d - F1_11) - 1.3d) + 0.05d), (((17d - 1.3d) + 0.05d) + 0.2d), true)));
}
{ Val bp_66 = J.Set(self, N.brazAt, ref S[52], J.C(at_30, (-7d), (-3.3d), (y0_24 + F1_11)));
Val bz_67 = J.Set(self, N.braz, ref S[55], J.New((Val)M_entities.Brazier_59, "oak-braz", J.M(bp_66, N.clone, ref S[53]), J.Get(G_21, N.scene, ref S[54])));
_ = J.Set(J.Get(J.Get(bz_67, N.obj, ref S[58]), N.userData, ref S[59]), N.level, ref S[60], "sway");
_ = J.M(J.M(J.Get(bz_67, N.top, ref S[61]), N.copy, ref S[62], bp_66), N.setY, ref S[63], ((y0_24 + F1_11) + 0.9d));
_ = J.M(bz_67, N.light, ref S[64], G_21, true);
_ = J.Set(self, N.heat, ref S[65], M_fx.glowSprite_24((Val)(16742960d), 4d, 0.3d));
_ = J.M(J.M(J.Get(J.Get(self, N.heat, ref S[66]), N.position, ref S[67]), N.copy, ref S[68], bp_66), N.setY, ref S[69], ((y0_24 + F1_11) + 3d));
_ = J.C(lv_25, J.Get(self, N.heat, ref S[70]));
_ = J.Set(self, N.douseT, ref S[71], 0d);
_ = J.Set(self, N.heatT, ref S[72], 0d);
Val A_68 = J.C(at_30, (-7d), (-3.3d), (y0_24 + 21d));
_ = limb_32(J.C(at_30, ((-TR_17) + 0.5d), (-1.6d), (y0_24 + 19.5d)), J.M(J.M(A_68, N.clone, ref S[73]), N.setY, ref S[74], (J.Yn(A_68, ref S[75]) + 0.4d)), 0.6d);
_ = J.Set(self, N.vine, ref S[77], J.M(W_22, N.liana, ref S[76], "OV", A_68, 3d, J.O(L6, 3d, 3d, 9d)));
_ = J.M(M_world.colliders_155, N.push, ref S[78], J.O(L3, J.X(bp_66, ref S[79]), J.Z(bp_66, ref S[80]), 0.7d, ((y0_24 + F1_11) + 1.1d)));
}
Val f2_34 = J.Set(self, N.f2, ref S[81], J.C(at_30, 0d, (-13d), (y0_24 + F2_12)));
_ = deck_31(f2_34, (y0_24 + F2_12), R2_15);
_ = limb_32(J.C(at_30, 0d, ((-TR_17) + 0.4d), ((y0_24 + F2_12) - 4d)), J.C(at_30, 0d, (-12d), ((y0_24 + F2_12) - 0.6d)), 1d);
Val T_35 = J.Set(self, N.topAt, ref S[82], J.C(at_30, 0d, 0d, (y0_24 + TOP_13)));
_ = deck_31(T_35, (y0_24 + TOP_13), RT_16);
_ = J.M(self, N.makeChest, ref S[83], J.M(J.M(T_35, N.clone, ref S[84]), N.addScaledVector, ref S[85], J.Get(self, N.dir, ref S[86]), 2.2d), 5916210d, 11067514d);
_ = J.M(self, N.beam, ref S[87], J.M(J.M(T_35, N.clone, ref S[88]), N.setY, ref S[89], ((y0_24 + TOP_13) + 6d)), 11067514d);
steps_36 = J.A(J.A(6.5d, (-11.5d), (F2_12 - 1d), (F2_12 + 2d)), J.A(9d, (-8d), (F2_12 - 2d), (F2_12 + 4d)), J.A(8.4d, (-3.2d), (TOP_13 + 1d), (F2_12 + 6d)));
BY_37 = (TOP_13 + 4d);
{ Val pts_69 = J.A(J.C(at_30, 4.5d, (-2.2d), ((y0_24 + TOP_13) - 1d)), J.C(at_30, 8.8d, (-2.3d), ((y0_24 + BY_37) + 0.6d)), J.C(at_30, 9.6d, (-8d), ((y0_24 + BY_37) + 0.6d)), J.C(at_30, 6.5d, (-11.8d), ((y0_24 + BY_37) + 0.4d)), J.C(at_30, 4.5d, (-13d), ((y0_24 + BY_37) - 1.2d)));
{ double k_70 = 0d;
for (; (k_70 < (J.Len(pts_69) - 1d)); k_70++) { { _ = limb_32(J.At(pts_69, k_70), J.At(pts_69, (k_70 + 1d)), (0.5d - (k_70 * 0.06d)));
} } }
{ Arr t2 = J.It(J.M(pts_69, N.slice, ref S[90], 1d, 4d)); for (int it2 = 0; it2 < t2.n; it2++) { Val p_71 = t2.a[it2];
{ Val lf_72 = J.C(lv_25, (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(2.2d, 0d), mossM_29));
_ = J.M(J.M(J.Get(lf_72, N.position, ref S[91]), N.copy, ref S[92], p_71), N.setY, ref S[93], (J.Yn(p_71, ref S[94]) + 1.2d));
_ = J.M(J.Get(lf_72, N.scale, ref S[95]), N.set, ref S[96], 1.2d, 0.5d, 1.2d);
} } }
}
_ = J.Set(self, N.planks, ref S[103], J.M(steps_36, N.map, ref S[97], J.F2((_7, p7_0, i_77) => { Val a_73 = J.At(p7_0, 0d);
Val b_74 = J.At(p7_0, 1d);
Val from_75 = J.At(p7_0, 2d);
Val want_76 = J.At(p7_0, 3d);
Val A_78 = J.C(at_30, a_73, b_74, (y0_24 + BY_37));
Val nx_79 = J.At(steps_36, Lib.Min(J.N(J.Add(i_77, (Val)(1d))), 2d));
Val pv_80 = J.At(steps_36, Lib.Max((J.N(i_77) - 1d), 0d));
Val u_81 = J.M(J.M(J.M(J.C(at_30, J.At(nx_79, 0d), J.At(nx_79, 1d), 0d), N.sub, ref S[98], J.C(at_30, J.At(pv_80, 0d), J.At(pv_80, 1d), 0d)), N.setY, ref S[99], 0d), N.normalize, ref S[100]);
double Lf_82 = ((BY_37 - J.N(from_75)) - 0.35d);
double Lw_83 = ((BY_37 - J.N(want_76)) - 0.35d);
Val l_84 = J.M(W_22, N.liana, ref S[101], ("OP" + J.S(i_77)), A_78, Lf_82, J.O(L7, 3d, (Lib.Min(Lf_82, Lw_83) - 3d), (Lib.Max(Lf_82, Lw_83) + 3d), J.O(L8, u_81), true));
_ = J.Set(l_84, N.want, ref S[102], J.Add((Val)(y0_24), want_76));
return l_84;
})));
return default(Val);
}
public static Val Oak_20_solidHit(Val self, Val pos_85) { if (!J.T(J.M(self, N.here, ref S[104]))) { return (Val)(false);
}
{ Arr t3 = J.It(J.Get(self, N.decks, ref S[105])); for (int it3 = 0; it3 < t3.n; it3++) { Val d_86 = t3.a[it3];
{ if ((((Lib.Hypot((J.Xn(pos_85, ref S[111]) - J.Xn(d_86, ref S[112])), (J.Zn(pos_85, ref S[113]) - J.Zn(d_86, ref S[114]))) < J.Gn(d_86, N.r, ref S[115])) && (J.Yn(pos_85, ref S[118]) < J.N(J.Add(J.Get(d_86, N.top, ref S[119]), (Val)(0.25d))))) && (J.Yn(pos_85, ref S[122]) > (J.N(J.Get(d_86, N.top, ref S[123])) - 0.9d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Oak_20_fireAt(Val self, Val pos_87, Val r_88) { if ((!J.T(J.M(self, N.here, ref S[124])) || J.T(J.Get(J.Get(self, N.braz, ref S[125]), N.lit, ref S[126])))) { return (Val)(false);
}
if ((J.N(J.M(pos_87, N.distanceTo, ref S[130], J.Get(J.Get(self, N.braz, ref S[131]), N.top, ref S[132]))) < J.N(J.Add((Val)(1.5d), r_88)))) { _ = J.M(self, N.relight, ref S[133]);
return (Val)(true);
}
return (Val)(false);
}
public static Val Oak_20_waterAt(Val self, Val pos_89, Val r_90) { if ((!J.T(J.M(self, N.here, ref S[134])) || !J.T(J.Get(J.Get(self, N.braz, ref S[135]), N.lit, ref S[136])))) { return (Val)(false);
}
if ((J.N(J.M(pos_89, N.distanceTo, ref S[140], J.Get(J.Get(self, N.braz, ref S[141]), N.top, ref S[142]))) < J.N(J.Add((Val)(1.8d), r_90)))) { _ = J.M(self, N.douse, ref S[143]);
return (Val)(true);
}
return (Val)(false);
}
public static Val Oak_20_targets(Val self, Val consider_91, Val wantFire_92, Val wantWater_93) { if (!J.T(J.M(self, N.here, ref S[144]))) { return default(Val);
}
Val G_94 = J.Get(self, N.G, ref S[145]);
Val p_95 = J.Get(J.Get(G_94, N.player, ref S[146]), N.pos, ref S[147]);
Val h_96 = J.Get(J.Get(self, N.braz, ref S[148]), N.top, ref S[149]);
Val k_97 = (J.T(wantFire_92) ? (Val)("ember") : (J.T(wantWater_93) ? (Val)("tide") : J.Get(J.Get(G_94, N.spells, ref S[150]), N.kind, ref S[151])));
if (((Lib.Hypot((J.Xn(h_96, ref S[156]) - J.Xn(p_95, ref S[157])), (J.Zn(h_96, ref S[158]) - J.Zn(p_95, ref S[159]))) > 16d) || (Math.Abs((J.Yn(h_96, ref S[162]) - J.Yn(p_95, ref S[163]))) > 5d))) { return default(Val);
}
if (((J.Eq(k_97, (Val)("tide")) || J.Eq(k_97, (Val)("water"))) && J.T(J.Get(J.Get(self, N.braz, ref S[164]), N.lit, ref S[165])))) { _ = J.C(consider_91, J.M(h_96, N.clone, ref S[166]), 0.45d);
}
return default(Val);
}
public static Val Oak_20_douse(Val self) { Val G_98 = J.Get(self, N.G, ref S[167]);
_ = J.M(J.Get(self, N.braz, ref S[168]), N.snuff, ref S[169]);
_ = J.Set(self, N.douseT, ref S[170], DOUSE_T_18);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(J.Get(self, N.braz, ref S[171]), N.top, ref S[172]), N.clone, ref S[173]), J.O(L9, 30d, 14215408d, 4d, 0.8d, 0.6d, 2d));
_ = J.M(G_98, N.hintOnce, ref S[174], "oak-doused", "The brazier is out, for a while. Its heat no longer withers the liana.", 7d);
return default(Val);
}
public static Val Oak_20_relight(Val self) { _ = J.Set(self, N.douseT, ref S[175], 0d);
_ = J.M(J.Get(self, N.braz, ref S[176]), N.light, ref S[177], J.Get(self, N.G, ref S[178]), true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(J.Get(self, N.braz, ref S[179]), N.top, ref S[180]), N.clone, ref S[181]), J.O(L9, 30d, 16751184d, 5d, 0.8d, 0.5d, 2d));
return default(Val);
}
public static Val Oak_20_tick(Val self, Val dt_99) { Val p_102 = default(Val);
Val G_100 = J.Get(self, N.G, ref S[182]);
Val W_101 = J.Get(self, N.W, ref S[183]);
p_102 = J.Get(J.Get(G_100, N.player, ref S[184]), N.pos, ref S[185]);
double y0_103 = J.Gn(self, N.y0, ref S[186]);
Val v_104 = J.Get(self, N.vine, ref S[187]);
if (((!J.T(J.Get(J.Get(self, N.braz, ref S[188]), N.lit, ref S[189])) && (J.Gn(self, N.douseT, ref S[191]) > 0d)) && (J.Set(self, N.douseT, ref S[195], (J.Gn(self, N.douseT, ref S[194]) - J.N(dt_99))) <= 0d))) { _ = J.M(self, N.relight, ref S[196]);
}
_ = J.Set(J.Get(J.Get(self, N.heat, ref S[202]), N.material, ref S[203]), N.opacity, ref S[204], (J.T(J.Get(J.Get(self, N.braz, ref S[199]), N.lit, ref S[200])) ? (0.28d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[201])) * 5d)) * 0.06d)) : 0d));
if ((J.T(J.Get(J.Get(self, N.braz, ref S[205]), N.lit, ref S[206])) && (J.N(J.Get(v_104, N.L, ref S[209])) > (J.Gn(v_104, N.min, ref S[210]) + 0.001d)))) { if ((J.N(J.Set(self, N.heatT, ref S[214], J.Add(J.Get(self, N.heatT, ref S[213]), dt_99))) > HEAT_EVERY_19)) { _ = J.Set(self, N.heatT, ref S[215], 0d);
_ = J.M(W_101, N.burn, ref S[216], v_104);
if ((Lib.Hypot((J.Xn(p_102, ref S[223]) - J.Xn(J.Get(v_104, N.T, ref S[224]), ref S[225])), (J.Zn(p_102, ref S[226]) - J.Zn(J.Get(v_104, N.T, ref S[227]), ref S[228]))) < 14d)) { _ = J.M(G_100, N.hintOnce, ref S[229], "oak-wither", "The brazier's heat withers the liana as fast as it grows.", 7d);
}
}
} else { _ = J.Set(self, N.heatT, ref S[230], 0d);
}
if ((J.T(J.Get(J.Get(self, N.braz, ref S[231]), N.lit, ref S[232])) && (Lib.Random() < (J.N(dt_99) * 6d)))) { _ = M_fx.spawn_19(J.M(J.M(J.Get(J.Get(self, N.braz, ref S[233]), N.top, ref S[234]), N.clone, ref S[235]), N.setY, ref S[236], (J.Yn(J.Get(J.Get(self, N.braz, ref S[237]), N.top, ref S[238]), ref S[239]) + 0.6d)), J.O(L10, ((Lib.Random() - 0.5d) * 0.6d), 3.5d, ((Lib.Random() - 0.5d) * 0.6d)), J.O(L11, 16760960d, 1.2d, 0.4d));
}
bool near_105(Val q_106, double r_107, double dy_108) => ((Lib.Hypot((J.Xn(p_102, ref S[244]) - J.Xn(q_106, ref S[245])), (J.Zn(p_102, ref S[246]) - J.Zn(q_106, ref S[247]))) < r_107) && (Math.Abs((J.Yn(p_102, ref S[250]) - J.Yn(q_106, ref S[251]))) < dy_108));
if ((near_105(J.Get(J.Get(self, N.basket, ref S[252]), N.A, ref S[253]), 10d, 22d) && (J.Yn(p_102, ref S[255]) < (y0_103 + 3d)))) { _ = J.M(G_100, N.hintOnce, ref S[256], "oak-basket", "The basket waits up at the first floor. Water lowers it to you; stand in it, and fire lifts it.", 11d);
}
if (near_105(J.Get(self, N.f1, ref S[257]), (R1_14 + 1d), 3d)) { _ = J.M(G_100, N.hintOnce, ref S[258], "oak-f1", "A liana hangs over the brazier, withered short by its heat. Put the fire out, then grow it.", 11d);
}
if (near_105(J.Get(self, N.f2, ref S[259]), (R2_15 + 1d), 3d)) { _ = J.M(G_100, N.hintOnce, ref S[260], "oak-f2", "Three planks hang from the bough, a stair if they hung right. Fire lifts a plank, water lowers it; set each from the one below.", 12d);
}
return default(Val);
}
public static Val Oak_20_prize(Val self) { _ = J.M(J.Get(J.Get(self, N.G, ref S[261]), N.ui, ref S[262]), N.hint, ref S[263], "Jump against a trunk, a rock or a pillar: you cling to it and slide slowly, and a jump kicks off it.", 8d);
return default(Val);
}
}
}

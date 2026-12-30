// Written by unity/tools/translate from src/roundhouse.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_roundhouse {
static readonly Site[] S = new Site[619];
static readonly Lit L0 = new Lit(N.up, N.h, N.@fixed);
static readonly Lit L1 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L2 = new Lit(N.name, N.desc, N.color);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vy);
static readonly Lit L5 = new Lit(N.broken, N.hint);
static readonly Lit L6 = new Lit(N.noPosts);
static readonly Lit L7 = new Lit(N.kick);
static readonly Lit L8 = new Lit(N.flat);
static readonly Lit L9 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L10 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L11 = new Lit(N.x, N.y, N.z);
static readonly Lit L12 = new Lit(N.color, N.life, N.size);
public static double F1_10;
public static double F2_11;
public static double TOP_12;
public static double R1_13;
public static double R2_14;
public static double HR_15;
public static double CAGE_R_16;
public static double CHUTE_R_17;
public static double STACK_R_18;
public static double HOIST_A_19;
public static double HOIST_V_20;
public static Val KICK_21;
public static Val v3_22;
public static Val UP_23;
public static readonly Cls Roundhouse_24 = new Cls("Roundhouse");
static Arr kept234;
static Arr kept235;
static Arr kept236;
static Arr kept237;
static Arr kept238;
static Arr kept239;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; F1_10 = default(double); F2_11 = default(double); TOP_12 = default(double); R1_13 = default(double); R2_14 = default(double); HR_15 = default(double); CAGE_R_16 = default(double); CHUTE_R_17 = default(double); STACK_R_18 = default(double); HOIST_A_19 = default(double); HOIST_V_20 = default(double); KICK_21 = default(Val); v3_22 = default(Val); UP_23 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_dungeon.Init();
M_shaders.Init();
M_world.Init();
M_audio.Init();
M_fx.Init();
M_trun.Init();
Main();
}
static Val Main() { Val self = default(Val);
F1_10 = 9d;
F2_11 = 18d;
TOP_12 = 27d;
R1_13 = 7d;
R2_14 = 7.8d;
HR_15 = 9.6d;
CAGE_R_16 = 8.3d;
CHUTE_R_17 = 10.6d;
STACK_R_18 = 2.2d;
HOIST_A_19 = 4d;
HOIST_V_20 = 5.5d;
KICK_21 = J.O(L0, 24d, 9d, true);
v3_22 = (Val)new Three.Vector3();
UP_23 = (Val)new Three.Vector3(0d, 1d, 0d);
Roundhouse_24.Setup((Val)M_dungeon.Dungeon_16);
Roundhouse_24.ctor = (Fn)J.F1(Roundhouse_24_ctor).o;
Roundhouse_24.Method(N.fireAt, J.F2(Roundhouse_24_fireAt));
Roundhouse_24.Method(N.solidHit, J.F1(Roundhouse_24_solidHit));
Roundhouse_24.Method(N.release, J.F0(Roundhouse_24_release));
Roundhouse_24.Method(N.terraAt, J.F1(Roundhouse_24_terraAt));
Roundhouse_24.Method(N.targets, J.F2(Roundhouse_24_targets));
Roundhouse_24.Method(N.tick, J.F1(Roundhouse_24_tick));
Roundhouse_24.Method(N.prize, J.F0(Roundhouse_24_prize));
return default(Val);
}
public static Val Roundhouse_24_ctor(Val self, Val G_25) { Val O_27 = default(Val);
_ = M_dungeon.Dungeon_16_ctor(self, G_25, J.O(L1, "round", "tround", "trun", "trun", "trun", "Roundhouse", "The Roundhouse", "east of Trundlewick", "Every line leads up", "Reach the top of the Roundhouse", "The Roundhouse keeps the quarry's rules. And a rope that holds one thing down can pull another up.", 9075306d, J.O(L2, "The Engineer's Goggles", "Your spells find their mark a quarter further off", 13672528d)));
Val Tr_26 = J.Set(self, N.Tr, ref S[1], J.Get(G_25, N.trun, ref S[0]));
O_27 = J.Get(self, N.C, ref S[2]);
double y0_28 = J.Gn(self, N.y0, ref S[3]);
double H_29 = J.Gn(M_trun.RAIL_34, N.RAIL_H, ref S[4]);
Val L_30(double c_44, Val p2_1) { Val o_45 = J.Def(p2_1) ? p2_1 : (Val)J.O0();
return M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, c_44).Put(N.flatShading, true).Spread(o_45))); }
Val woodM_31 = L_30(6965810d, default(Val));
Val brickM_32 = L_30(9062970d, default(Val));
Val ironM_33 = L_30(4868690d, default(Val));
Val tankM_34 = L_30(8018490d, default(Val));
Val hoopM_35 = L_30(3816000d, default(Val));
Val ropeM_36 = L_30(13152392d, default(Val));
Val lv_37 = J.Get(self, N.lv, ref S[5]);
Val col_38(Val c_46) { _ = J.M(M_world.colliders_154, N.push, ref S[6], c_46);
return c_46;
}
Val pol_39(double a_47, Val r_48, double y_49) => (Val)new Three.Vector3((J.Xn(O_27, ref S[7]) + (Lib.Cos(a_47) * J.N(r_48))), y_49, (J.Zn(O_27, ref S[8]) + (Lib.Sin(a_47) * J.N(r_48))));
Val stretch_40 = J.F3((_5, m_50, a_51, b_52) => { _ = J.M(J.M(J.M(J.Get(m_50, N.position, ref S[9]), N.copy, ref S[10], a_51), N.add, ref S[11], b_52), N.multiplyScalar, ref S[12], 0.5d);
Val d_53 = J.M(J.M(v3_22, N.copy, ref S[13], b_52), N.sub, ref S[14], a_51);
double l_54 = J.N(J.M(d_53, N.length, ref S[15]));
_ = J.M(J.Get(m_50, N.scale, ref S[16]), N.set, ref S[17], 1d, Lib.Max(0.01d, l_54), 1d);
if ((l_54 > 0.0001d)) { _ = J.M(J.Get(m_50, N.quaternion, ref S[18]), N.setFromUnitVectors, ref S[19], UP_23, J.M(d_53, N.multiplyScalar, ref S[20], (1d / l_54)));
}
return default(Val);
});
_ = J.Set(self, N.stretch, ref S[21], stretch_40);
double aIn_41 = Lib.Atan2((-J.Zn(J.Get(self, N.dir, ref S[22]), ref S[23])), (-J.Xn(J.Get(self, N.dir, ref S[24]), ref S[25])));
double aC_42 = J.Set(self, N.aC, ref S[26], (aIn_41 + 0.5d));
double aW_43 = (aC_42 + 1.2d);
_ = J.M(self, N.floor, ref S[27], J.M(J.M(O_27, N.clone, ref S[28]), N.setY, ref S[29], (y0_28 + F1_10)), (y0_28 + F1_10), R1_13, 16760960d);
_ = J.M(self, N.floor, ref S[30], J.M(J.M(O_27, N.clone, ref S[31]), N.setY, ref S[32], (y0_28 + F2_11)), (y0_28 + F2_11), R2_14, 16760960d);
{ Val st_55 = J.C(lv_37, (Val)new Three.Mesh((Val)new Three.CylinderGeometry((STACK_R_18 * 0.85d), STACK_R_18, (F2_11 + 10d), 10d), brickM_32));
_ = J.M(J.Get(st_55, N.position, ref S[33]), N.set, ref S[34], J.X(O_27, ref S[35]), ((y0_28 + ((F2_11 + 10d) / 2d)) - 1d), J.Z(O_27, ref S[36]));
_ = J.Set(st_55, N.castShadow, ref S[38], J.Set(st_55, N.receiveShadow, ref S[37], true));
_ = J.Set(J.Get(st_55, N.userData, ref S[40]), N.look, ref S[41], "brick");
_ = col_38(J.O(L3, J.X(O_27, ref S[42]), J.Z(O_27, ref S[43]), (STACK_R_18 + 0.1d), ((y0_28 + F2_11) + 9d), (y0_28 - 2d)));
_ = J.Set(self, N.stackTop, ref S[46], (Val)new Three.Vector3(J.X(O_27, ref S[44]), ((y0_28 + F2_11) + 9d), J.Z(O_27, ref S[45])));
{ Arr t2 = J.It(J.A(J.A((F2_11 + 8.6d), (STACK_R_18 * 0.95d)), J.A((F2_11 + 4d), (STACK_R_18 * 0.93d)), J.A((F1_10 + 4d), (STACK_R_18 * 0.97d)))); for (int it2 = 0; it2 < t2.n; it2++) { Val hy_56 = J.At(t2.a[it2], 0d);
Val rr_57 = J.At(t2.a[it2], 1d);
{ Val b_58 = J.C(lv_37, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(rr_57, rr_57, 0.45d, 10d), ((J.N(hy_56) > (F2_11 + 8d)) ? ironM_33 : L_30(6961710d, default(Val)))));
_ = J.M(J.Get(b_58, N.position, ref S[47]), N.set, ref S[48], J.X(O_27, ref S[49]), J.Add((Val)(y0_28), hy_56), J.Z(O_27, ref S[50]));
} } }
{ double k_59 = 0d;
for (; (k_59 < 6d); k_59++) { { double a_60 = ((aC_42 + (Math.PI / 6d)) + ((k_59 * Math.PI) / 3d));
{ Arr t3 = J.It(J.A(J.A((y0_28 - 0.5d), ((y0_28 + F1_10) - 1.2d), 5.2d), J.A((y0_28 + F1_10), ((y0_28 + F2_11) - 1.2d), 5.4d))); for (int it3 = 0; it3 < t3.n; it3++) { Val yb_61 = J.At(t3.a[it3], 0d);
Val yt_62 = J.At(t3.a[it3], 1d);
Val r_63 = J.At(t3.a[it3], 2d);
{ Val p_64 = pol_39(a_60, r_63, 0d);
Val m_65 = J.C(lv_37, (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.7d, (J.N(yt_62) - J.N(yb_61)), 0.7d), woodM_31));
_ = J.M(J.Get(m_65, N.position, ref S[51]), N.set, ref S[52], J.X(p_64, ref S[53]), (J.N(J.Add(yb_61, yt_62)) / 2d), J.Z(p_64, ref S[54]));
_ = J.Set(m_65, N.castShadow, ref S[55], true);
_ = col_38(J.O(L3, J.X(p_64, ref S[56]), J.Z(p_64, ref S[57]), 0.5d, yt_62, yb_61));
} } }
} } }
}
{ Val tg_66 = default(Val);
Val A0_67 = default(Val);
tg_66 = (Val)new Three.Vector3(Lib.Sin(aC_42), 0d, (-Lib.Cos(aC_42)));
A0_67 = pol_39(aC_42, (Val)(CHUTE_R_17), ((y0_28 + F1_10) + H_29));
Val at_68(double d_82, double y_83) => J.M(J.M(J.M(A0_67, N.clone, ref S[58]), N.addScaledVector, ref S[59], tg_66, d_82), N.setY, ref S[60], y_83);
Val ch_69 = J.Set(self, N.chute, ref S[63], J.M(Tr_26, N.mkRail, ref S[61], "round-chute", J.A(A0_67, at_68(2d, J.Yn(A0_67, ref S[62])), at_68(14d, double.NaN), at_68(17d, double.NaN))));
_ = J.M(Tr_26, N.drawRails, ref S[64], J.A(ch_69));
_ = J.M(Tr_26, N.buffer, ref S[65], ch_69, "a");
_ = J.M(Tr_26, N.buffer, ref S[66], ch_69, "b");
Val c_70 = J.Set(self, N.hoist, ref S[68], J.M(Tr_26, N.cart, ref S[67], "round-hoist", ch_69, 1.2d));
_ = J.Set(self, N.s0, ref S[69], 1.2d);
_ = J.Set(self, N.s1, ref S[71], (J.Gn(ch_69, N.len, ref S[70]) - 1.3d));
_ = J.Set(self, N.tied, ref S[72], true);
_ = J.Set(c_70, N.drive, ref S[78], J.F2((_7, q_84, dt_85) => { if ((J.T(J.Get(self, N.tied, ref S[73])) || (J.Gn(q_84, N.steamT, ref S[75]) > 0d))) { return (Val)(false);
}
_ = J.Set(q_84, N.v, ref S[77], Lib.Min(HOIST_V_20, J.N(J.Add(J.Get(q_84, N.v, ref S[76]), (Val)((HOIST_A_19 * J.N(dt_85)))))));
return (Val)(true);
}));
Val cg_71 = J.Set(self, N.cageAt, ref S[79], pol_39(aC_42, (Val)(CAGE_R_16), y0_28));
Val g_72 = J.Set(self, N.cage, ref S[80], J.C(lv_37, (Val)new Three.Group()));
_ = J.M(J.Get(g_72, N.position, ref S[81]), N.copy, ref S[82], cg_71);
Val plate_73 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.5d, 0.22d, 2.5d), ironM_33);
_ = J.Set(J.Get(plate_73, N.position, ref S[84]), N.y, ref S[85], (-0.11d));
_ = J.Set(J.Get(plate_73, N.rotation, ref S[87]), N.y, ref S[88], (-aC_42));
_ = J.M(g_72, N.add, ref S[89], plate_73);
{ Arr t6 = (kept234 ??= J.It(J.A(J.A((-1.15d), (-1.15d)), J.A(1.15d, (-1.15d)), J.A((-1.15d), 1.15d), J.A(1.15d, 1.15d)))); for (int it6 = 0; it6 < t6.n; it6++) { Val x_86 = J.At(t6.a[it6], 0d);
Val z_87 = J.At(t6.a[it6], 1d);
{ Val b_88 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.14d, 2.6d, 0.14d), ironM_33);
_ = J.M(J.Get(b_88, N.position, ref S[90]), N.set, ref S[91], x_86, 1.3d, z_87);
_ = J.M(J.Get(b_88, N.position, ref S[92]), N.applyAxisAngle, ref S[93], UP_23, (-aC_42));
_ = J.M(g_72, N.add, ref S[94], b_88);
} } }
Val roof_74 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.5d, 0.16d, 2.5d), ironM_33);
_ = J.Set(J.Get(roof_74, N.position, ref S[96]), N.y, ref S[97], 2.6d);
_ = J.Set(J.Get(roof_74, N.rotation, ref S[99]), N.y, ref S[100], (-aC_42));
_ = J.M(g_72, N.add, ref S[101], roof_74);
_ = J.Set(self, N.cagePf, ref S[104], J.O(L4, J.X(cg_71, ref S[102]), J.Z(cg_71, ref S[103]), 1.35d, (y0_28 + 0.25d), (y0_28 - 0.2d), true, 0d));
_ = J.M(J.Get(G_25, N.platforms, ref S[105]), N.push, ref S[106], J.Get(self, N.cagePf, ref S[107]));
double gy_75 = ((y0_28 + F1_10) + 3.6d);
Val ga_76 = pol_39(aC_42, (Val)(STACK_R_18), gy_75);
Val gb_77 = pol_39(aC_42, (Val)((CHUTE_R_17 + 0.6d)), gy_75);
Val beam_78 = J.C(lv_37, (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.5d, 1d, 0.5d), woodM_31));
_ = J.C(stretch_40, beam_78, ga_76, gb_77);
_ = J.Set(beam_78, N.castShadow, ref S[108], true);
_ = J.Set(self, N.pul1, ref S[109], pol_39(aC_42, (Val)(CAGE_R_16), (gy_75 - 0.5d)));
_ = J.Set(self, N.pul2, ref S[110], pol_39(aC_42, (Val)(CHUTE_R_17), (gy_75 - 0.5d)));
{ Arr t9 = J.It(J.A(J.Get(self, N.pul1, ref S[111]), J.Get(self, N.pul2, ref S[112]))); for (int it9 = 0; it9 < t9.n; it9++) { Val p_89 = t9.a[it9];
{ Val w_90 = J.C(lv_37, (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.45d, 0.12d, 6d, 12d), ironM_33));
_ = J.M(J.Get(w_90, N.position, ref S[113]), N.copy, ref S[114], p_89);
_ = J.Set(J.Get(w_90, N.rotation, ref S[116]), N.y, ref S[117], (-aC_42));
} } }
Val rg_79 = (Val)new Three.CylinderGeometry(0.06d, 0.06d, 1d, 5d);
_ = J.Set(self, N.rope1, ref S[118], J.C(lv_37, (Val)new Three.Mesh(rg_79, ropeM_36)));
_ = J.Set(self, N.rope2, ref S[119], J.C(lv_37, (Val)new Three.Mesh(rg_79, ropeM_36)));
_ = J.Set(self, N.cord, ref S[120], J.C(lv_37, (Val)new Three.Mesh(rg_79, ropeM_36)));
Val sk_80 = J.Set(self, N.stake, ref S[123], J.M(at_68(6d, 0d), N.addScaledVector, ref S[121], J.M(v3_22, N.set, ref S[122], Lib.Cos(aC_42), 0d, Lib.Sin(aC_42)), 3d));
_ = J.Set(sk_80, N.y, ref S[127], J.M(Tr_26, N.gy, ref S[124], J.X(sk_80, ref S[125]), J.Z(sk_80, ref S[126])));
Val stm_81 = J.C(lv_37, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.14d, 0.2d, 1.2d, 6d), woodM_31));
_ = J.M(J.M(J.Get(stm_81, N.position, ref S[128]), N.copy, ref S[129], sk_80), N.setY, ref S[130], (J.Yn(sk_80, ref S[131]) + 0.6d));
_ = J.Set(self, N.stakeTop, ref S[135], J.M(J.M(sk_80, N.clone, ref S[132]), N.setY, ref S[133], (J.Yn(sk_80, ref S[134]) + 1d)));
_ = J.Set(self, N.stakeGlow, ref S[136], M_fx.glowSprite_24((Val)(16765056d), 0.8d, 0.7d));
_ = J.M(J.Get(J.Get(self, N.stakeGlow, ref S[137]), N.position, ref S[138]), N.copy, ref S[139], J.Get(self, N.stakeTop, ref S[140]));
_ = J.C(lv_37, J.Get(self, N.stakeGlow, ref S[141]));
}
{ double s0_91 = (aC_42 - 3.15d);
double s1_92 = (s0_91 + 0.75d);
double s2_93 = (s1_92 + 4.3d);
double s3_94 = (s2_93 + 0.8d);
double yA_95 = ((y0_28 + F1_10) + H_29);
double yB_96 = ((y0_28 + F2_11) - 0.65d);
Val pts_97 = J.A(pol_39(s0_91, (Val)(3.6d), yA_95), pol_39((s0_91 + 0.12d), (Val)(6d), yA_95), pol_39((s0_91 + 0.42d), (Val)(8.6d), yA_95));
{ double a_105 = s1_92;
for (; (a_105 < (s2_93 - 0.000001d)); _ = (a_105 += 0.25d)) { { _ = J.M(pts_97, N.push, ref S[142], pol_39(a_105, (Val)(HR_15), (yA_95 + (((a_105 - s1_92) / (s2_93 - s1_92)) * (yB_96 - yA_95)))));
} } }
{ double a_106 = s2_93;
for (; (a_106 <= (s3_94 + 0.000001d)); _ = (a_106 += 0.2d)) { { _ = J.M(pts_97, N.push, ref S[143], pol_39(a_106, (Val)(HR_15), yB_96));
} } }
_ = J.M(pts_97, N.push, ref S[144], pol_39((s3_94 + 0.2d), (Val)((HR_15 + 1d)), yB_96), pol_39((s3_94 + 0.38d), (Val)((HR_15 + 2.6d)), yB_96), pol_39((s3_94 + 0.5d), (Val)((HR_15 + 4.2d)), yB_96));
Val sp_98 = J.Set(self, N.spiral, ref S[146], J.M(Tr_26, N.mkRail, ref S[145], "round-spiral", pts_97));
_ = J.Set(sp_98, N.b, ref S[147], J.O(L5, true, J.A("round-broken", "The line runs out in mid-air. Stop the cart beside the floor: Terra on the stone corbel under the rails, as you come round.")));
_ = J.M(Tr_26, N.drawRails, ref S[148], J.A(sp_98), J.O(L6, true));
_ = J.M(Tr_26, N.buffer, ref S[149], sp_98, "a");
{ double a_107 = (s1_92 + 0.3d);
for (; (a_107 < (s3_94 + 0.1d)); _ = (a_107 += 0.55d)) { { double da_108 = Lib.Atan2(Lib.Sin((a_107 - aC_42)), Lib.Cos((a_107 - aC_42)));
if (((da_108 > (-0.75d)) && (da_108 < 0.5d))) { continue;
}
double top_109 = ((yA_95 + (Lib.Min(1d, ((a_107 - s1_92) / (s2_93 - s1_92))) * (yB_96 - yA_95))) - 0.25d);
{ Arr t11 = J.It(J.A((HR_15 - 0.85d), (HR_15 + 0.85d))); for (int it11 = 0; it11 < t11.n; it11++) { Val r_110 = t11.a[it11];
{ Val p_111 = pol_39(a_107, r_110, 0d);
Val m_112 = J.C(lv_37, (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.35d, ((top_109 - y0_28) + 0.5d), 0.35d), woodM_31));
_ = J.M(J.Get(m_112, N.position, ref S[150]), N.set, ref S[151], J.X(p_111, ref S[152]), (((top_109 + y0_28) - 0.5d) / 2d), J.Z(p_111, ref S[153]));
_ = J.Set(m_112, N.castShadow, ref S[154], true);
_ = col_38(J.O(L3, J.X(p_111, ref S[155]), J.Z(p_111, ref S[156]), 0.3d, top_109, (y0_28 - 1d)));
} } }
} } }
{ Val e_113 = J.M(Tr_26, N.at, ref S[157], sp_98, J.Get(sp_98, N.len, ref S[158]), (Val)new Three.Vector3());
Val t_114 = J.M(Tr_26, N.tan, ref S[159], sp_98, J.Get(sp_98, N.len, ref S[160]), (Val)new Three.Vector3());
{ Arr t12 = (kept235 ??= J.It(J.A((-0.62d), 0.62d))); for (int it12 = 0; it12 < t12.n; it12++) { Val s_115 = t12.a[it12];
{ Val m_116 = J.C(lv_37, (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.13d, 0.14d, 1.4d), J.Get(J.Get(self, N.Tr, ref S[161]), N.steelM, ref S[162])));
_ = J.M(J.M(J.M(J.Get(m_116, N.position, ref S[163]), N.copy, ref S[164], e_113), N.add, ref S[165], J.M(v3_22, N.set, ref S[166], ((-J.Zn(t_114, ref S[167])) * J.N(s_115)), (-0.35d), (J.Xn(t_114, ref S[168]) * J.N(s_115)))), N.addScaledVector, ref S[169], t_114, 0.5d);
_ = J.Set(J.Get(m_116, N.rotation, ref S[173]), N.y, ref S[174], Lib.Atan2(J.Xn(t_114, ref S[171]), J.Zn(t_114, ref S[172])));
_ = J.Set(J.Get(m_116, N.rotation, ref S[176]), N.x, ref S[177], J.Add((Val)(0.7d), s_115));
} } }
}
Val best_99 = (Val)(0d);
double bd_100 = 1000000000d;
Val cp_101 = pol_39((s3_94 - 0.06d), (Val)(HR_15), yB_96);
{ double i_117 = 0d;
for (; (i_117 < J.Len(J.Get(sp_98, N.pts, ref S[179]))); i_117++) { { double d_118 = J.N(J.M(J.At(J.Get(sp_98, N.pts, ref S[180]), i_117), N.distanceTo, ref S[181], cp_101));
if ((d_118 < bd_100)) { _ = (bd_100 = d_118);
_ = (best_99 = J.At(J.Get(sp_98, N.cum, ref S[182]), i_117));
}
} } }
_ = J.Set(self, N.corbelS, ref S[183], best_99);
Val q_102 = J.M(Tr_26, N.at, ref S[184], sp_98, best_99, (Val)new Three.Vector3());
_ = J.Set(self, N.corbel, ref S[188], J.M(J.M(q_102, N.clone, ref S[185]), N.setY, ref S[186], (J.Yn(q_102, ref S[187]) - 0.3d)));
Val cb_103 = J.C(lv_37, (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.6d, 1d, 1.6d), J.Get(self, N.stoneM, ref S[189])));
_ = J.M(J.M(J.Get(cb_103, N.position, ref S[190]), N.copy, ref S[191], J.Get(self, N.corbel, ref S[192])), N.setY, ref S[193], (J.Yn(J.Get(self, N.corbel, ref S[194]), ref S[195]) - 0.75d));
_ = J.Set(J.Get(cb_103, N.rotation, ref S[197]), N.y, ref S[198], (-(s3_94 - 0.06d)));
_ = J.Set(cb_103, N.castShadow, ref S[199], true);
Val kn_104 = J.C(lv_37, (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.8d, 1.6d, 4d), J.Get(self, N.stoneM, ref S[200])));
_ = J.M(J.M(J.Get(kn_104, N.position, ref S[201]), N.copy, ref S[202], J.Get(self, N.corbel, ref S[203])), N.setY, ref S[204], (J.Yn(J.Get(self, N.corbel, ref S[205]), ref S[206]) - 2d));
_ = J.Set(J.Get(kn_104, N.rotation, ref S[208]), N.x, ref S[209], Math.PI);
_ = J.Set(J.Get(kn_104, N.rotation, ref S[211]), N.y, ref S[212], ((-(s3_94 - 0.06d)) + 0.785d));
_ = J.Set(self, N.corbelGlow, ref S[213], M_fx.glowSprite_24((Val)(12640368d), 0.9d, 0.6d));
_ = J.M(J.M(J.M(J.Get(J.Get(self, N.corbelGlow, ref S[214]), N.position, ref S[215]), N.copy, ref S[216], J.Get(self, N.corbel, ref S[217])), N.setY, ref S[218], (J.Yn(J.Get(self, N.corbel, ref S[219]), ref S[220]) - 0.2d)), N.addScaledVector, ref S[221], J.M(v3_22, N.set, ref S[222], Lib.Cos(s3_94), 0d, Lib.Sin(s3_94)), 0.9d);
_ = J.C(lv_37, J.Get(self, N.corbelGlow, ref S[223]));
_ = J.Set(self, N.lift, ref S[225], J.M(Tr_26, N.cart, ref S[224], "round-lift", sp_98, 1.2d));
{ Val a_119 = pol_39(s2_93, (Val)(HR_15), yB_96);
Val bs_120 = (Val)(0d);
double bd2_121 = 1000000000d;
{ double i_122 = 0d;
for (; (i_122 < J.Len(J.Get(sp_98, N.pts, ref S[227]))); i_122++) { { double d_123 = J.N(J.M(J.At(J.Get(sp_98, N.pts, ref S[228]), i_122), N.distanceTo, ref S[229], a_119));
if ((d_123 < bd2_121)) { _ = (bd2_121 = d_123);
_ = (bs_120 = J.At(J.Get(sp_98, N.cum, ref S[230]), i_122));
}
} } }
_ = J.Set(self, N.levelS, ref S[231], bs_120);
}
}
{ Val u_124 = default(Val);
Val n_125 = default(Val);
u_124 = (Val)new Three.Vector3(Lib.Cos(aW_43), 0d, Lib.Sin(aW_43));
n_125 = (Val)new Three.Vector3((-J.Zn(u_124, ref S[232])), 0d, J.X(u_124, ref S[233]));
Val Q_126(Val x_134, double y_135) => J.M(J.M(J.M(J.M(O_27, N.clone, ref S[234]), N.addScaledVector, ref S[235], u_124, x_134), N.addScaledVector, ref S[236], n_125, (-3.4d)), N.setY, ref S[237], y_135);
double yF_127 = ((y0_28 + F2_11) + H_29);
Val k2_128 = J.Set(self, N.knock, ref S[239], J.M(Tr_26, N.mkRail, ref S[238], "round-knock", J.A(Q_126((Val)((-6.4d)), yF_127), Q_126((Val)(1.2d), yF_127), Q_126((Val)(6.6d), (yF_127 + 1.8d)))));
_ = J.Set(k2_128, N.b, ref S[240], J.O(L7, KICK_21));
_ = J.M(Tr_26, N.drawRails, ref S[241], J.A(k2_128), J.O(L6, true));
_ = J.M(Tr_26, N.buffer, ref S[242], k2_128, "a");
_ = J.M(Tr_26, N.buffer, ref S[243], k2_128, "b");
{ Arr t18 = (kept236 ??= J.It(J.A(2.6d, 4.2d, 5.8d))); for (int it18 = 0; it18 < t18.n; it18++) { Val x_136 = t18.a[it18];
{ double h_137 = (((J.N(x_136) - 1.2d) / 5.4d) * 1.8d);
{ Arr t19 = (kept237 ??= J.It(J.A((-0.8d), 0.8d))); for (int it19 = 0; it19 < t19.n; it19++) { Val e_138 = t19.a[it19];
{ Val p_139 = J.M(Q_126(x_136, 0d), N.addScaledVector, ref S[244], n_125, e_138);
Val m_140 = J.C(lv_37, (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.3d, (h_137 + 0.3d), 0.3d), woodM_31));
_ = J.M(J.Get(m_140, N.position, ref S[245]), N.set, ref S[246], J.X(p_139, ref S[247]), ((y0_28 + F2_11) + (h_137 / 2d)), J.Z(p_139, ref S[248]));
} } }
} } }
_ = J.Set(self, N.kettleCart, ref S[250], J.M(Tr_26, N.cart, ref S[249], "round-kettle", k2_128, 1.2d));
_ = J.Set(self, N.wagon, ref S[252], J.M(Tr_26, N.cart, ref S[251], "round-wagon", k2_128, 7d, J.O(L8, true)));
_ = J.Set(self, N.u, ref S[253], u_124);
_ = J.Set(self, N.n, ref S[254], n_125);
_ = J.Set(J.Get(self, N.kettleCart, ref S[271]), N.drive, ref S[272], J.F2((_9, q_141, dt_142) => { if ((J.Gn(q_141, N.steamT, ref S[257]) > 0d)) { return (Val)(false);
}
if (J.Gt(J.Get(q_141, N.s, ref S[261]), J.Add(J.Get(J.Get(q_141, N.home, ref S[262]), N.s, ref S[263]), (Val)(0.02d)))) { _ = J.Set(q_141, N.v, ref S[265], Lib.Max((-2.5d), (Lib.Min(J.N(J.Get(q_141, N.v, ref S[264])), 0d) - (3d * J.N(dt_142)))));
} else { _ = J.Set(q_141, N.v, ref S[266], 0d);
_ = J.Set(q_141, N.s, ref S[269], J.Get(J.Get(q_141, N.home, ref S[267]), N.s, ref S[268]));
_ = J.Set(q_141, N.held, ref S[270], true);
}
return (Val)(true);
}));
{ Val hp_143 = J.M(Tr_26, N.at, ref S[273], k2_128, (7d - 1.3d), (Val)new Three.Vector3());
Val t_144 = J.M(Tr_26, N.tan, ref S[274], k2_128, 5.7d, (Val)new Three.Vector3());
{ Arr t21 = (kept238 ??= J.It(J.A((-0.95d), 0.95d))); for (int it21 = 0; it21 < t21.n; it21++) { Val e_145 = t21.a[it21];
{ Val m_146 = J.C(lv_37, (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.22d, 0.5d, 0.22d), L_30(13672512d, default(Val))));
_ = J.M(J.M(J.Get(m_146, N.position, ref S[275]), N.copy, ref S[276], hp_143), N.add, ref S[277], J.M(v3_22, N.set, ref S[278], ((-J.Zn(t_144, ref S[279])) * J.N(e_145)), 0.1d, (J.Xn(t_144, ref S[280]) * J.N(e_145))));
} } }
}
Val W_129 = J.Set(self, N.W, ref S[284], J.M(J.M(J.M(O_27, N.clone, ref S[281]), N.addScaledVector, ref S[282], u_124, 16.8d), N.addScaledVector, ref S[283], n_125, (-3.4d)));
_ = J.Set(W_129, N.y, ref S[285], (y0_28 + TOP_12));
double tr_130 = 5.6d;
Val tank_131 = J.C(lv_37, (Val)new Three.Mesh((Val)new Three.CylinderGeometry((tr_130 - 0.1d), (tr_130 - 0.1d), 4.4d, 20d), tankM_34));
_ = J.M(J.Get(tank_131, N.position, ref S[286]), N.set, ref S[287], J.X(W_129, ref S[288]), (((y0_28 + TOP_12) - 1.2d) - 2.2d), J.Z(W_129, ref S[289]));
_ = J.Set(tank_131, N.castShadow, ref S[291], J.Set(tank_131, N.receiveShadow, ref S[290], true));
{ Arr t22 = (kept239 ??= J.It(J.A((-1.6d), 0d, 1.6d))); for (int it22 = 0; it22 < t22.n; it22++) { Val hy_147 = t22.a[it22];
{ Val h_148 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(tr_130, 0.1d, 4d, 28d), hoopM_35);
_ = J.Set(J.Get(h_148, N.rotation, ref S[293]), N.x, ref S[294], (Math.PI / 2d));
_ = J.Set(J.Get(h_148, N.position, ref S[296]), N.y, ref S[297], hy_147);
_ = J.M(tank_131, N.add, ref S[298], h_148);
} } }
double bot_132 = (((y0_28 + TOP_12) - 1.2d) - 4.4d);
{ double k_149 = 0d;
for (; (k_149 < 4d); k_149++) { { double a_150 = ((aW_43 + (Math.PI / 4d)) + ((k_149 * Math.PI) / 2d));
double x_151 = (J.Xn(W_129, ref S[299]) + (Lib.Cos(a_150) * 3.8d));
double z_152 = (J.Zn(W_129, ref S[300]) + (Lib.Sin(a_150) * 3.8d));
Val m_153 = J.C(lv_37, (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.8d, ((bot_132 - y0_28) + 1d), 0.8d), woodM_31));
_ = J.M(J.Get(m_153, N.position, ref S[301]), N.set, ref S[302], x_151, (((bot_132 + y0_28) - 1d) / 2d), z_152);
_ = J.Set(m_153, N.castShadow, ref S[303], true);
_ = col_38(J.O(L3, x_151, z_152, 0.55d, bot_132, (y0_28 - 1d)));
} } }
Val spout_133 = J.C(lv_37, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.25d, 0.25d, 4d, 6d), ironM_33));
_ = J.M(J.M(J.M(J.Get(spout_133, N.position, ref S[304]), N.copy, ref S[305], W_129), N.addScaledVector, ref S[306], u_124, ((-tr_130) - 0.4d)), N.setY, ref S[307], (bot_132 + 0.6d));
_ = J.Set(J.Get(spout_133, N.rotation, ref S[309]), N.z, ref S[310], 0d);
_ = col_38(J.O(L3, J.X(W_129, ref S[311]), J.Z(W_129, ref S[312]), tr_130, ((y0_28 + TOP_12) - 1.3d), bot_132));
_ = J.M(self, N.floor, ref S[313], W_129, (y0_28 + TOP_12), (tr_130 + 0.1d), 16765056d);
_ = J.M(self, N.makeChest, ref S[314], J.M(J.M(W_129, N.clone, ref S[315]), N.addScaledVector, ref S[316], u_124, 1.6d), 6965810d, 13672528d);
_ = J.M(self, N.beam, ref S[317], J.M(W_129, N.clone, ref S[318]), 16760944d);
}
_ = J.Set(self, N.resets, ref S[322], J.A(J.Get(self, N.lift, ref S[319]), J.Get(self, N.kettleCart, ref S[320]), J.Get(self, N.wagon, ref S[321])));
_ = J.Set(self, N.decks, ref S[335], J.A(J.O(L9, J.X(J.Get(self, N.C, ref S[323]), ref S[324]), J.Z(J.Get(self, N.C, ref S[325]), ref S[326]), R1_13, (y0_28 + F1_10)), J.O(L9, J.X(J.Get(self, N.C, ref S[327]), ref S[328]), J.Z(J.Get(self, N.C, ref S[329]), ref S[330]), R2_14, (y0_28 + F2_11)), J.O(L9, J.X(J.Get(self, N.W, ref S[331]), ref S[332]), J.Z(J.Get(self, N.W, ref S[333]), ref S[334]), 5.7d, (y0_28 + TOP_12))));
return default(Val);
}
public static Val Roundhouse_24_fireAt(Val self, Val pos_154, Val r_155) { if ((!J.T(J.M(self, N.here, ref S[336])) || !J.T(J.Get(self, N.tied, ref S[337])))) { return (Val)(false);
}
if ((J.N(J.M(pos_154, N.distanceTo, ref S[340], J.Get(self, N.stakeTop, ref S[341]))) > J.N(J.Add((Val)(1.4d), r_155)))) { return (Val)(false);
}
_ = J.M(self, N.release, ref S[342]);
return (Val)(true);
}
public static Val Roundhouse_24_solidHit(Val self, Val pos_156) { if (!J.T(J.M(self, N.here, ref S[343]))) { return (Val)(false);
}
{ Arr t26 = J.It(J.Get(self, N.decks, ref S[344])); for (int it26 = 0; it26 < t26.n; it26++) { Val d_157 = t26.a[it26];
{ if ((((Lib.Hypot((J.Xn(pos_156, ref S[350]) - J.Xn(d_157, ref S[351])), (J.Zn(pos_156, ref S[352]) - J.Zn(d_157, ref S[353]))) < J.Gn(d_157, N.r, ref S[354])) && (J.Yn(pos_156, ref S[357]) < J.N(J.Add(J.Get(d_157, N.top, ref S[358]), (Val)(0.25d))))) && (J.Yn(pos_156, ref S[361]) > (J.N(J.Get(d_157, N.top, ref S[362])) - 0.9d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Roundhouse_24_release(Val self) { Val G_158 = J.Get(self, N.G, ref S[363]);
Val c_159 = J.Get(self, N.hoist, ref S[364]);
_ = J.Set(self, N.tied, ref S[365], false);
_ = J.Set(self, N.relAt, ref S[367], J.Get(self, N.t, ref S[366]));
_ = J.Set(c_159, N.held, ref S[368], false);
_ = J.Set(c_159, N.v, ref S[370], Lib.Max(J.N(J.Get(c_159, N.v, ref S[369])), 0.6d));
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = J.Set(J.Get(self, N.cord, ref S[372]), N.visible, ref S[373], false);
_ = M_fx.burst_22(J.M(J.Get(self, N.stakeTop, ref S[374]), N.clone, ref S[375]), J.O(L10, 20d, 16752704d, 3d, 0.6d, 0.4d));
{ double k_160 = 1d;
for (; (k_160 < 6d); k_160++) { { _ = M_fx.burst_22(J.M(J.M(J.Get(self, N.stakeTop, ref S[376]), N.clone, ref S[377]), N.lerp, ref S[378], J.M(J.Get(self, N.Tr, ref S[379]), N.kettleAt, ref S[380], c_159), (k_160 / 6d)), J.O(L10, 4d, 16752704d, 1d, 0.5d, 0.35d));
} } }
_ = J.M(G_158, N.hintOnce, ref S[381], "round-cord", "The cord burns through, and the cart runs. The rope it hangs from lifts the cage.", 7d);
return default(Val);
}
public static Val Roundhouse_24_terraAt(Val self, Val t_161) { if (!J.T(J.M(self, N.here, ref S[382]))) { return (Val)(false);
}
Val c_162 = J.Get(self, N.corbel, ref S[383]);
if (((Lib.Hypot((J.Xn(t_161, ref S[388]) - J.Xn(c_162, ref S[389])), (J.Zn(t_161, ref S[390]) - J.Zn(c_162, ref S[391]))) > 1.6d) || (Math.Abs((J.Yn(t_161, ref S[394]) - J.Yn(c_162, ref S[395]))) > 2.2d))) { return (Val)(false);
}
_ = J.M(J.Get(J.Get(self, N.G, ref S[396]), N.spells, ref S[397]), N.stone, ref S[398], J.X(c_162, ref S[399]), J.Y(c_162, ref S[400]), J.Z(c_162, ref S[401]));
_ = J.M(J.Get(self, N.G, ref S[402]), N.hintOnce, ref S[403], "round-corbel", "A stone on the line: the cart stops at it, beside the floor.", 6d);
return (Val)(true);
}
public static Val Roundhouse_24_targets(Val self, Val consider_163, Val wantFire_164) { if (!J.T(J.M(self, N.here, ref S[404]))) { return default(Val);
}
Val G_165 = J.Get(self, N.G, ref S[405]);
Val p_166 = J.Get(J.Get(G_165, N.player, ref S[406]), N.pos, ref S[407]);
Val k_167 = (J.T(wantFire_164) ? (Val)("ember") : J.Get(J.Get(G_165, N.spells, ref S[408]), N.kind, ref S[409]));
if ((((J.Eq(k_167, (Val)("ember")) || J.Eq(k_167, (Val)("fire"))) && J.T(J.Get(self, N.tied, ref S[410]))) && (J.N(J.M(p_166, N.distanceTo, ref S[413], J.Get(self, N.stakeTop, ref S[414]))) < 26d))) { _ = J.C(consider_163, J.M(J.Get(self, N.stakeTop, ref S[415]), N.clone, ref S[416]), 0.5d);
}
if (((J.Eq(k_167, (Val)("terra")) && (Lib.Hypot((J.Xn(J.Get(self, N.corbel, ref S[423]), ref S[424]) - J.Xn(p_166, ref S[425])), (J.Zn(J.Get(self, N.corbel, ref S[426]), ref S[427]) - J.Zn(p_166, ref S[428]))) < 9d)) && (Math.Abs((J.Yn(J.Get(self, N.corbel, ref S[432]), ref S[433]) - J.Yn(p_166, ref S[434]))) < 4d))) { _ = J.C(consider_163, J.M(J.M(J.Get(self, N.corbel, ref S[435]), N.clone, ref S[436]), N.setY, ref S[437], (J.Yn(J.Get(self, N.corbel, ref S[438]), ref S[439]) + 0.3d)), (J.T(J.M(J.Get(self, N.Tr, ref S[440]), N.riding, ref S[441], J.Get(self, N.lift, ref S[442]))) ? 2d : 0.6d));
}
return default(Val);
}
public static Val Roundhouse_24_tick(Val self, Val dt_168) { Val p_171 = default(Val);
Val G_169 = J.Get(self, N.G, ref S[443]);
Val Tr_170 = J.Get(self, N.Tr, ref S[444]);
p_171 = J.Get(J.Get(G_169, N.player, ref S[445]), N.pos, ref S[446]);
Val c_172 = J.Get(self, N.hoist, ref S[447]);
double y0_173 = J.Gn(self, N.y0, ref S[448]);
if (J.T(J.Get(self, N.tied, ref S[449]))) { _ = J.Set(c_172, N.s, ref S[451], J.Get(self, N.s0, ref S[450]));
_ = J.Set(c_172, N.v, ref S[452], 0d);
_ = J.Set(c_172, N.held, ref S[453], true);
_ = J.M(Tr_170, N.place, ref S[454], c_172);
} else if (((!J.T(J.Get(c_172, N.off, ref S[455])) && J.Lt(J.Get(c_172, N.s, ref S[458]), J.Add(J.Get(self, N.s0, ref S[459]), (Val)(0.3d)))) && ((J.N(J.Get(c_172, N.v, ref S[461])) < 0d) || ((J.N(J.Get(self, N.t, ref S[464])) - J.N((J.NN(out Val t29, J.Get(self, N.relAt, ref S[465])) ? t29 : (Val)((-9d))))) > 1.5d)))) { _ = J.Set(self, N.tied, ref S[466], true);
_ = J.Set(c_172, N.s, ref S[468], J.Get(self, N.s0, ref S[467]));
_ = J.Set(c_172, N.v, ref S[469], 0d);
_ = J.Set(c_172, N.held, ref S[470], true);
_ = J.Set(c_172, N.steamT, ref S[471], 0d);
_ = J.M(Tr_170, N.place, ref S[472], c_172);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.Set(J.Get(self, N.cord, ref S[474]), N.visible, ref S[475], true);
}

double k_174 = Lib.Max(0d, Lib.Min(1d, ((J.N(J.Get(c_172, N.s, ref S[476])) - J.N(J.Get(self, N.s0, ref S[477]))) / (J.N(J.Get(self, N.s1, ref S[478])) - J.N(J.Get(self, N.s0, ref S[479]))))));
double top_175 = ((y0_173 + 0.25d) + ((F1_10 - 0.25d) * k_174));
Val pf_176 = J.Get(self, N.cagePf, ref S[480]);
_ = J.Set(pf_176, N.vy, ref S[482], ((J.N(dt_168) > 0d) ? ((top_175 - J.N(J.Get(pf_176, N.top, ref S[481]))) / J.N(dt_168)) : 0d));
_ = J.Set(pf_176, N.top, ref S[483], top_175);
_ = J.Set(pf_176, N.bottom, ref S[484], (top_175 - 0.45d));
_ = J.Set(J.Get(J.Get(self, N.cage, ref S[487]), N.position, ref S[488]), N.y, ref S[489], top_175);
if ((Math.Abs(J.N(J.Get(pf_176, N.vy, ref S[491]))) < 0.01d)) { _ = J.Set(pf_176, N.vy, ref S[492], 0d);
}
_ = J.M(self, N.stretch, ref S[493], J.Get(self, N.rope1, ref S[494]), J.M(J.M(v3_22, N.copy, ref S[495], J.Get(J.Get(self, N.cage, ref S[496]), N.position, ref S[497])), N.setY, ref S[498], (top_175 + 2.6d)), J.Get(self, N.pul1, ref S[499]));
Val kt_177 = J.M(J.M(Tr_170, N.kettleAt, ref S[500], c_172), N.clone, ref S[501]);
_ = J.M(self, N.stretch, ref S[502], J.Get(self, N.rope2, ref S[503]), J.Get(self, N.pul2, ref S[504]), J.M(kt_177, N.setY, ref S[505], (J.Yn(J.Get(c_172, N.pos, ref S[506]), ref S[507]) + 1.2d)));
if (J.T(J.Get(self, N.tied, ref S[508]))) { _ = J.M(self, N.stretch, ref S[509], J.Get(self, N.cord, ref S[510]), J.M(J.M(J.Get(c_172, N.pos, ref S[511]), N.clone, ref S[512]), N.setY, ref S[513], (J.Yn(J.Get(c_172, N.pos, ref S[514]), ref S[515]) + 0.7d)), J.Get(self, N.stakeTop, ref S[516]));
}
_ = J.M(J.Get(J.Get(self, N.stakeGlow, ref S[517]), N.scale, ref S[518]), N.setScalar, ref S[519], (J.T(J.Get(self, N.tied, ref S[520])) ? (0.8d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[521])) * 4d)) * 0.15d)) : 0.01d));
_ = J.M(J.Get(J.Get(self, N.corbelGlow, ref S[522]), N.scale, ref S[523]), N.setScalar, ref S[524], (0.7d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[525])) * 3d)) * 0.12d)));
if ((Lib.Random() < (J.N(dt_168) * 5d))) { _ = M_fx.spawn_19(J.Get(self, N.stackTop, ref S[526]), J.O(L11, ((Lib.Random() - 0.5d) * 0.8d), (2.5d + Lib.Random()), ((Lib.Random() - 0.5d) * 0.8d)), J.O(L12, 13156536d, 2.4d, 1.5d));
}
{ Val w_179 = J.Get(self, N.wagon, ref S[527]);
if (((!J.T(J.Get(w_179, N.off, ref S[528])) && (J.N(J.Get(w_179, N.v, ref S[530])) < 0d)) && J.Lt(J.Get(w_179, N.s, ref S[534]), J.Get(J.Get(w_179, N.home, ref S[535]), N.s, ref S[536])))) { _ = J.Set(w_179, N.s, ref S[539], J.Get(J.Get(w_179, N.home, ref S[537]), N.s, ref S[538]));
_ = J.Set(w_179, N.v, ref S[540], 0d);
_ = J.Set(w_179, N.held, ref S[541], true);
_ = J.M(Tr_170, N.place, ref S[542], w_179);
if ((J.N(J.Get(w_179, N.v, ref S[544])) < (-2d))) { _ = M_audio.sfx_20((Val)("clang"), default(Val));
}
}
}
{ Arr t32 = J.It(J.Get(self, N.resets, ref S[545])); for (int it32 = 0; it32 < t32.n; it32++) { Val q_180 = t32.a[it32];
{ bool away_181 = (!J.Eq(J.Get(q_180, N.rail, ref S[546]), J.Get(J.Get(q_180, N.home, ref S[547]), N.rail, ref S[548])) || (Math.Abs((J.N(J.Get(q_180, N.s, ref S[552])) - J.N(J.Get(J.Get(q_180, N.home, ref S[553]), N.s, ref S[554])))) > 1.5d));
bool idle_182 = (((((!J.T(J.Get(q_180, N.off, ref S[555])) && away_181) && (Math.Abs(J.N(J.Get(q_180, N.v, ref S[557]))) < 0.1d)) && !(J.Gn(q_180, N.steamT, ref S[559]) > 0d)) && !J.T(J.M(Tr_170, N.riding, ref S[560], q_180))) && (J.N(J.M(p_171, N.distanceTo, ref S[563], J.Get(q_180, N.pos, ref S[564]))) > 9d));
_ = J.Set(q_180, N.idleT, ref S[566], (idle_182 ? J.Add((J.T(out Val t33, J.Get(q_180, N.idleT, ref S[565])) ? t33 : (Val)(0d)), dt_168) : (Val)(0d)));
if ((J.N(J.Get(q_180, N.idleT, ref S[568])) > 3d)) { _ = J.Set(q_180, N.idleT, ref S[569], 0d);
_ = J.Set(q_180, N.rail, ref S[572], J.Get(J.Get(q_180, N.home, ref S[570]), N.rail, ref S[571]));
_ = J.Set(q_180, N.s, ref S[575], J.Get(J.Get(q_180, N.home, ref S[573]), N.s, ref S[574]));
_ = J.Set(q_180, N.v, ref S[576], 0d);
_ = J.Set(q_180, N.held, ref S[577], true);
_ = J.Set(q_180, N.water, ref S[578], 0d);
_ = J.Set(q_180, N.fireT, ref S[579], 0d);
_ = J.M(Tr_170, N.place, ref S[580], q_180);
_ = M_fx.burst_22(J.M(J.M(J.Get(q_180, N.pos, ref S[581]), N.clone, ref S[582]), N.setY, ref S[583], (J.Yn(J.Get(q_180, N.pos, ref S[584]), ref S[585]) + 1d)), J.O(L10, 16d, 16767136d, 3d, 0.5d, 0.45d));
}
} } }
bool near_178(Val q_183, double r_184, double dy_185) => ((Lib.Hypot((J.Xn(p_171, ref S[590]) - J.Xn(q_183, ref S[591])), (J.Zn(p_171, ref S[592]) - J.Zn(q_183, ref S[593]))) < r_184) && (Math.Abs((J.Yn(p_171, ref S[596]) - J.Yn(q_183, ref S[597]))) < dy_185));
if (near_178(J.Get(self, N.cageAt, ref S[598]), 6d, 5d)) { _ = J.M(G_169, N.hintOnce, ref S[599], "round-cage", "The cage hangs from the same rope as the cart up on the chute, and the cart's brake is pegged to a stake. Stand in the cage and burn the cord.", 11d);
}
if ((((!J.T(J.Get(self, N.tied, ref S[600])) && (k_174 > 0.95d)) && (J.Yn(p_171, ref S[602]) < (y0_173 + 3d))) && !near_178(J.Get(J.Get(self, N.cage, ref S[603]), N.position, ref S[604]), 2d, 12d))) { _ = J.M(G_169, N.hintOnce, ref S[605], "round-empty", "The cage went up without you. Steam the cart back up the chute and the cage comes down.", 9d);
}
if ((near_178(J.Get(J.Get(self, N.lift, ref S[606]), N.pos, ref S[607]), 6d, 3d) && (J.Yn(p_171, ref S[609]) > ((y0_173 + F1_10) - 1d)))) { _ = J.M(G_169, N.hintOnce, ref S[610], "round-spiral", "The line spirals up past the floor above to a broken end. Coming round beside that floor, raise Terra on the stone corbel under the rails: a stone on the line stops a cart.", 12d);
}
if (((J.Yn(p_171, ref S[612]) > ((y0_173 + F2_11) - 1d)) && near_178(J.Get(J.Get(self, N.wagon, ref S[613]), N.pos, ref S[614]), 7d, 3d))) { _ = J.M(G_169, N.hintOnce, ref S[615], "round-wagon", "This wagon has no kettle, and the ramp is too steep for a gust. But the cart behind it has one, and carts that meet pass their speed on.", 12d);
}
return default(Val);
}
public static Val Roundhouse_24_prize(Val self) { _ = J.M(J.Get(J.Get(self, N.G, ref S[616]), N.ui, ref S[617]), N.hint, ref S[618], "Your spells find their mark a quarter further off.", 6d);
return default(Val);
}
}
}

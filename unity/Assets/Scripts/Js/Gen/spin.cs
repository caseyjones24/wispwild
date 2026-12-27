// Written by unity/tools/translate from src/spin.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_spin {
static readonly Site[] S = new Site[134];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
static readonly Lit L2 = new Lit(N.color, N.flatShading);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L4 = new Lit(N.raise, N.step);
static readonly Lit L5 = new Lit(N.post);
static readonly Lit L6 = new Lit(N.sag, N.hemp, N.step, N.min, N.max, N.throwB);
static readonly Lit L7 = new Lit(N.to, N.need);
static readonly Lit L8 = new Lit(N.raise);
static readonly Lit L9 = new Lit(N.mast, N.endUp);
static readonly Lit L10 = new Lit(N.sag, N.hemp, N.step, N.min, N.max);
static readonly Lit L11 = new Lit(N.raise, N.step, N.max);
static readonly Lit L12 = new Lit(N.post, N.endUp);
public static double F1_5;
public static double F2_6;
public static double TOP_7;
public static double R1_8;
public static double R2_9;
public static double RT_10;
public static double CORE_11;
public static readonly Cls Spin_12 = new Cls("Spin");
static Arr kept234;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; F1_5 = default(double); F2_6 = default(double); TOP_7 = default(double); R1_8 = default(double); R2_9 = default(double); RT_10 = default(double); CORE_11 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_dungeon.Init();
M_shaders.Init();
M_world.Init();
Main();
}
static Val Main() { Val self = default(Val);
F1_5 = 9d;
F2_6 = 17d;
TOP_7 = 25d;
R1_8 = 4.5d;
R2_9 = 4.5d;
RT_10 = 6d;
CORE_11 = 3d;
Spin_12.Setup((Val)M_dungeon.Dungeon_16);
Spin_12.ctor = (Fn)J.F1(Spin_12_ctor).o;
Spin_12.Method(N.solidHit, J.F1(Spin_12_solidHit));
Spin_12.Method(N.tick, J.F1(Spin_12_tick));
Spin_12.Method(N.prize, J.F0(Spin_12_prize));
return default(Val);
}
public static Val Spin_12_ctor(Val self, Val G_13) { Val C_15 = default(Val);
Val lv_17 = default(Val);
Val woodM_19 = default(Val);
Val at_22 = default(Val);
_ = M_dungeon.Dungeon_16_ctor(self, G_13, J.O(L0, "spin", "sspin", "span", "span", "span", "Spindle", "The Spindle", "east of Spanfell", "The old headframe still winds", "Reach the winding wheel atop the Spindle", "The Spindle keeps the moor's rules: a line carries you downhill, Terra raises a tower, fire tightens hemp and water lets it sag.", 9077880d, J.O(L1, "The Spyglass", "Your map marks every lost sparkling still to find", 16765066d)));
Val S_14 = J.Set(self, N.Sp, ref S[1], J.Get(G_13, N.span, ref S[0]));
C_15 = J.Get(self, N.C, ref S[2]);
double y0_16 = J.Gn(self, N.y0, ref S[3]);
lv_17 = J.Get(self, N.lv, ref S[4]);
Val L_18(double c_28) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, c_28, true)));
woodM_19 = L_18(8019520d);
Val darkM_20 = L_18(4864554d);
Val ironM_21 = L_18(4869718d);
at_22 = J.Set(self, N.at, ref S[15], J.F3((_3, a_29, b_30, y_31) => (Val)new Three.Vector3(((J.Xn(C_15, ref S[5]) + (J.Xn(J.Get(self, N.dir, ref S[6]), ref S[7]) * J.N(a_29))) + (J.Xn(J.Get(self, N.side, ref S[8]), ref S[9]) * J.N(b_30))), y_31, ((J.Zn(C_15, ref S[10]) + (J.Zn(J.Get(self, N.dir, ref S[11]), ref S[12]) * J.N(a_29))) + (J.Zn(J.Get(self, N.side, ref S[13]), ref S[14]) * J.N(b_30))))));
_ = J.Set(self, N.decks, ref S[16], J.A());
Val deck_23(Val p_32, double y_33, double r_34) { Val f_35 = J.M(self, N.floor, ref S[17], p_32, y_33, r_34, 16765066d);
_ = J.M(J.Get(self, N.decks, ref S[18]), N.push, ref S[19], J.O(L3, J.X(p_32, ref S[20]), J.Z(p_32, ref S[21]), r_34, y_33));
return f_35;
}
Val beam_24(Val a_36, Val b_37, double r_38, Val p5_3) { Val m_39 = J.Def(p5_3) ? p5_3 : woodM_19;
Val d_40 = J.M(J.M(b_37, N.clone, ref S[22]), N.sub, ref S[23], a_36);
double len_41 = J.N(J.M(d_40, N.length, ref S[24]));
Val o_42 = J.C(lv_17, (Val)new Three.Mesh((Val)new Three.BoxGeometry(r_38, r_38, len_41), m_39));
_ = J.M(J.M(J.M(J.Get(o_42, N.position, ref S[25]), N.copy, ref S[26], a_36), N.add, ref S[27], b_37), N.multiplyScalar, ref S[28], 0.5d);
_ = J.M(o_42, N.lookAt, ref S[29], b_37);
_ = J.Set(o_42, N.castShadow, ref S[30], true);
return o_42;
}
{ Val legs_44 = default(Val);
Val c_43 = J.C(at_22, 0d, 0d, y0_16);
legs_44 = J.A(J.A((-1d), (-1d)), J.A(1d, (-1d)), J.A(1d, 1d), J.A((-1d), 1d));
Val foot_45(double k_47, double y_48, double w_49) => J.C(at_22, (J.N(J.At(J.At(legs_44, k_47), 0d)) * w_49), (J.N(J.At(J.At(legs_44, k_47), 1d)) * w_49), y_48);
{ double k_50 = 0d;
for (; (k_50 < 4d); k_50++) { { _ = beam_24(foot_45(k_50, y0_16, 3.4d), foot_45(k_50, (y0_16 + TOP_7), 2.2d), 0.6d, default(Val));
} } }
{ double y_51 = 5d;
for (; (y_51 < TOP_7); _ = (y_51 += 6d)) { { double w_52 = (3.4d - ((y_51 / TOP_7) * 1.2d));
{ double k_53 = 0d;
for (; (k_53 < 4d); k_53++) { { _ = beam_24(foot_45(k_53, (y0_16 + y_51), w_52), foot_45(((k_53 + 1d) % 4d), (y0_16 + y_51), w_52), 0.3d, default(Val));
} } }
} } }
_ = J.M(M_world.colliders_152, N.push, ref S[31], J.O(L3, J.X(c_43, ref S[32]), J.Z(c_43, ref S[33]), CORE_11, ((y0_16 + TOP_7) - 0.5d)));
Val wheel_46 = J.Set(self, N.wheel, ref S[34], J.C(lv_17, (Val)new Three.Mesh((Val)new Three.TorusGeometry(3.2d, 0.25d, 6d, 24d), ironM_21)));
_ = J.M(J.Get(wheel_46, N.position, ref S[35]), N.copy, ref S[36], J.C(at_22, 0d, 0d, ((y0_16 + TOP_7) + 3.6d)));
_ = J.Set(J.Get(wheel_46, N.rotation, ref S[42]), N.y, ref S[43], Lib.Atan2(J.Xn(J.Get(self, N.side, ref S[38]), ref S[39]), J.Zn(J.Get(self, N.side, ref S[40]), ref S[41])));
{ double k_54 = 0d;
for (; (k_54 < 6d); k_54++) { { Val sp_55 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.14d, 6.2d, 0.14d), ironM_21);
_ = J.Set(J.Get(sp_55, N.rotation, ref S[45]), N.z, ref S[46], ((k_54 / 6d) * Math.PI));
_ = J.M(wheel_46, N.add, ref S[47], sp_55);
} } }
{ Arr t3 = (kept234 ??= J.It(J.A((-1d), 1d))); for (int it3 = 0; it3 < t3.n; it3++) { Val e_56 = t3.a[it3];
{ _ = beam_24(J.C(at_22, (J.N(e_56) * 1.6d), 0d, (y0_16 + TOP_7)), J.C(at_22, 0d, 0d, ((y0_16 + TOP_7) + 3.6d)), 0.3d, darkM_20);
} } }
}
Val f1_25 = J.Set(self, N.f1, ref S[48], J.C(at_22, 4.5d, (-12d), (y0_16 + F1_5)));
_ = deck_23(f1_25, (y0_16 + F1_5), R1_8);
_ = beam_24(J.C(at_22, 1.8d, (-2.5d), ((y0_16 + F1_5) - 3d)), J.C(at_22, 4.5d, (-10d), ((y0_16 + F1_5) - 0.6d)), 0.5d, default(Val));
{ _ = J.Set(self, N.tG, ref S[50], J.M(S_14, N.tower, ref S[49], "SG", J.C(at_22, (-14d), 7d, y0_16), J.O(L4, true, 4d)));
_ = J.Set(self, N.tO, ref S[52], J.M(S_14, N.tower, ref S[51], "SO", J.C(at_22, (-3d), (-5d), y0_16), J.O(L5, true)));
_ = J.Set(self, N.lineG, ref S[56], J.M(S_14, N.line, ref S[53], "SG", J.Get(self, N.tG, ref S[54]), J.Get(self, N.tO, ref S[55]), J.O(L6, 3d, true, 3d, 0d, 6d, J.O(L7, J.C(at_22, 4.5d, (-10.6d), ((y0_16 + F1_5) + 0.2d)), 21d))));
}
Val f2_26 = J.Set(self, N.f2, ref S[57], J.C(at_22, 9.5d, 4d, (y0_16 + F2_6)));
_ = deck_23(f2_26, (y0_16 + F2_6), R2_9);
_ = beam_24(J.C(at_22, 2.5d, 1d, ((y0_16 + F2_6) - 3.5d)), J.C(at_22, 8d, 3.4d, ((y0_16 + F2_6) - 0.6d)), 0.5d, default(Val));
{ _ = J.Set(self, N.t1, ref S[59], J.M(S_14, N.tower, ref S[58], "S1", J.C(at_22, 4.5d, (-15.2d), (y0_16 + F1_5)), J.O(L8, true)));
_ = J.Set(self, N.pole, ref S[61], J.M(S_14, N.tower, ref S[60], "SP", J.C(at_22, 12.5d, 13d, y0_16), J.O(L9, true, 25d)));
_ = J.Set(self, N.line1, ref S[65], J.M(S_14, N.line, ref S[62], "S1", J.Get(self, N.t1, ref S[63]), J.Get(self, N.pole, ref S[64]), J.O(L10, 1.5d, true, 2d, 0d, 7.5d)));
}
Val T_27 = J.Set(self, N.topAt, ref S[66], J.C(at_22, 0d, 0d, (y0_16 + TOP_7)));
_ = deck_23(T_27, (y0_16 + TOP_7), RT_10);
{ _ = J.Set(self, N.t2, ref S[68], J.M(S_14, N.tower, ref S[67], "S2", J.C(at_22, 11.2d, 6.2d, (y0_16 + F2_6)), J.O(L11, true, 6d, 1d)));
_ = J.Set(self, N.tP, ref S[70], J.M(S_14, N.tower, ref S[69], "STP", J.C(at_22, 2.6d, 2.6d, (y0_16 + TOP_7)), J.O(L12, true, 2.2d)));
_ = J.Set(self, N.line2, ref S[74], J.M(S_14, N.line, ref S[71], "S2", J.Get(self, N.t2, ref S[72]), J.Get(self, N.tP, ref S[73]), J.O(L10, 3d, true, 2.5d, 0.5d, 5.5d)));
}
_ = J.M(self, N.makeChest, ref S[75], J.M(J.M(T_27, N.clone, ref S[76]), N.addScaledVector, ref S[77], J.Get(self, N.dir, ref S[78]), (-2.4d)), 5916210d, 16765066d);
_ = J.M(self, N.beam, ref S[79], J.M(J.M(T_27, N.clone, ref S[80]), N.setY, ref S[81], ((y0_16 + TOP_7) + 8d)), 16765066d);
return default(Val);
}
public static Val Spin_12_solidHit(Val self, Val pos_57) { if (!J.T(J.M(self, N.here, ref S[82]))) { return (Val)(false);
}
{ Arr t4 = J.It(J.Get(self, N.decks, ref S[83])); for (int it4 = 0; it4 < t4.n; it4++) { Val d_58 = t4.a[it4];
{ if ((((Lib.Hypot((J.Xn(pos_57, ref S[89]) - J.Xn(d_58, ref S[90])), (J.Zn(pos_57, ref S[91]) - J.Zn(d_58, ref S[92]))) < J.Gn(d_58, N.r, ref S[93])) && (J.Yn(pos_57, ref S[96]) < J.N(J.Add(J.Get(d_58, N.top, ref S[97]), (Val)(0.25d))))) && (J.Yn(pos_57, ref S[100]) > (J.N(J.Get(d_58, N.top, ref S[101])) - 0.9d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Spin_12_tick(Val self, Val dt_59) { Val p_61 = default(Val);
Val G_60 = J.Get(self, N.G, ref S[102]);
p_61 = J.Get(J.Get(G_60, N.player, ref S[103]), N.pos, ref S[104]);
double y0_62 = J.Gn(self, N.y0, ref S[105]);
_ = J.Set(J.Tmp(out Val t5, J.Get(J.Get(self, N.wheel, ref S[106]), N.rotation, ref S[107])), N.x, ref S[111], (J.Xn(t5, ref S[108]) + (J.N(dt_59) * (J.T(J.Get(J.Get(self, N.S, ref S[109]), N.done, ref S[110])) ? 0.6d : 0.08d))));
bool near_63(Val q_64, double r_65, double dy_66) => ((Lib.Hypot((J.Xn(p_61, ref S[116]) - J.Xn(q_64, ref S[117])), (J.Zn(p_61, ref S[118]) - J.Zn(q_64, ref S[119]))) < r_65) && (Math.Abs((J.Yn(p_61, ref S[122]) - J.Yn(q_64, ref S[123]))) < dy_66));
if (near_63(J.Get(J.Get(self, N.tG, ref S[124]), N.@base, ref S[125]), 8d, 4d)) { _ = J.M(G_60, N.hintOnce, ref S[126], "spin-g", "This line ends at a bare post under the gallery. Arrive fast and it flings you up; slack hemp runs slow.", 11d);
}
if (near_63(J.Get(self, N.f1, ref S[127]), (R1_8 + 1d), 3d)) { _ = J.M(G_60, N.hintOnce, ref S[128], "spin-f1", "This line runs out past the next gallery to a bare pole. Where its dip hangs, you come to rest.", 11d);
}
if (near_63(J.Get(self, N.f2, ref S[129]), (R2_9 + 1d), 3d)) { _ = J.M(G_60, N.hintOnce, ref S[130], "spin-f2", "The line to the top sags too deep to climb out of its dip. Tighten it, and a gust carries you out.", 11d);
}
return default(Val);
}
public static Val Spin_12_prize(Val self) { _ = J.M(J.Get(J.Get(self, N.G, ref S[131]), N.ui, ref S[132]), N.hint, ref S[133], "Open the map: every lost sparkling still to find is marked on it.", 8d);
return default(Val);
}
}
}

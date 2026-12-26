// Written by unity/tools/translate from src/sporeway.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_sporeway {
static readonly Site[] S = new Site[47];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
public static double F1_3;
public static double F2_4;
public static double TOP_5;
public static readonly Cls Sporeway_6 = new Cls("Sporeway");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; F1_3 = default(double); F2_4 = default(double); TOP_5 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_dungeon.Init();
Main();
}
static Val Main() { Val self = default(Val);
F1_3 = 7d;
F2_4 = 8d;
TOP_5 = 17d;
Sporeway_6.Setup((Val)M_dungeon.Dungeon_16);
Sporeway_6.ctor = (Fn)J.F1(Sporeway_6_ctor).o;
Sporeway_6.Method(N.prize, J.F0(Sporeway_6_prize));
return default(Val);
}
public static Val Sporeway_6_ctor(Val self, Val G_7) { Val C_8 = default(Val);
double y0_9 = default(double);
Val dir_10 = default(Val);
Val side_11 = default(Val);
_ = M_dungeon.Dungeon_16_ctor(self, G_7, J.O(L0, "sporeway", "cspore", "cap", "cap", "cap", "Sporeway", "The Sporeway", "east of Capwood", "Grow, tilt, burn", "Reach the top of the Sporeway", "The caps here follow Capwood's rule. A cap burnt down to nothing grows back straight.", 5917278d, J.O(L1, "The Springcap", "A ground pound throws you back up", 14196991d)));
C_8 = J.Get(self, N.C, ref S[0]);
y0_9 = J.Gn(self, N.y0, ref S[1]);
dir_10 = J.Get(self, N.dir, ref S[2]);
side_11 = J.Get(self, N.side, ref S[3]);
Val Cp_12 = J.Get(G_7, N.cap, ref S[4]);
Val at_13(double a_17, double b_18, double y_19) => J.M(J.M(J.M(J.M(C_8, N.clone, ref S[5]), N.addScaledVector, ref S[6], dir_10, a_17), N.addScaledVector, ref S[7], side_11, b_18), N.setY, ref S[8], (y0_9 + y_19));
_ = J.Set(self, N.f1, ref S[9], at_13(0d, (-5d), F1_3));
_ = J.M(self, N.floor, ref S[10], J.Get(self, N.f1, ref S[11]), J.Y(J.Get(self, N.f1, ref S[12]), ref S[13]), 3.2d, 14196991d);
_ = J.Set(self, N.f2, ref S[14], at_13(0d, 14.5d, F2_4));
_ = J.M(self, N.floor, ref S[15], J.Get(self, N.f2, ref S[16]), J.Y(J.Get(self, N.f2, ref S[17]), ref S[18]), 3.4d, 14196991d);
Val T_14 = J.Set(self, N.T, ref S[19], at_13(2.4d, 8.4d, TOP_5));
_ = J.M(self, N.floor, ref S[20], T_14, J.Y(T_14, ref S[21]), 3.2d, 14196991d);
_ = J.M(self, N.beam, ref S[22], T_14, 14196991d);
_ = J.M(self, N.makeChest, ref S[23], J.M(J.M(T_14, N.clone, ref S[24]), N.addScaledVector, ref S[25], dir_10, 1.2d), 3811898d, 14196991d);
_ = J.M(self, N.columns, ref S[26], C_8, 6d, 10.5d, 12d, 0.3d);
Val out_15 = J.M(J.M(J.M(J.M(side_11, N.clone, ref S[27]), N.multiplyScalar, ref S[28], (-1d)), N.add, ref S[29], J.M(J.M(dir_10, N.clone, ref S[30]), N.multiplyScalar, ref S[31], (-0.4d))), N.normalize, ref S[32]);
Val m2_16 = J.M(Cp_12, N.addShroom, ref S[33], at_13((-2.4d), 15.6d, F2_4), 2d);
if ((!J.T(J.GetK(J.Get(J.Get(J.Get(G_7, N.state, ref S[34]), N.cap, ref S[35]), N.dirs, ref S[36]), J.Get(m2_16, N.i, ref S[37]))) && !J.T(J.Get(J.Get(J.Get(G_7, N.state, ref S[38]), N.sporeway, ref S[39]), N.straight, ref S[40])))) { _ = J.Set(m2_16, N.dir, ref S[42], J.M(out_15, N.clone, ref S[41]));
_ = J.M(Cp_12, N.shape, ref S[43], m2_16);
}
_ = J.Set(self, N.m, ref S[46], J.A(J.M(Cp_12, N.addShroom, ref S[44], at_13((-4.4d), (-5d), 0d), 0d), J.M(Cp_12, N.addShroom, ref S[45], at_13(0d, (-2.6d), F1_3), 1d), m2_16));
return default(Val);
}
public static Val Sporeway_6_prize(Val self) { return default(Val);
}
}
}

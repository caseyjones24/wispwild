// Written by unity/tools/translate from src/kaleido.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_kaleido {
static readonly Site[] S = new Site[30];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
static readonly Lit L2 = new Lit(N.p, N.kind);
static readonly Lit L3 = new Lit(N.p, N.kind, N.onLedge, N.len);
static readonly Lit L4 = new Lit(N.p, N.kind, N.onLedge);
public static double F1_3;
public static double F2_4;
public static double TOP_5;
public static readonly Cls Kaleido_6 = new Cls("Kaleido");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; F1_3 = default(double); F2_4 = default(double); TOP_5 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_dungeon.Init();
Main();
}
static Val Main() { Val self = default(Val);
F1_3 = 8d;
F2_4 = 10d;
TOP_5 = 24d;
Kaleido_6.Setup((Val)M_dungeon.Dungeon_16);
Kaleido_6.ctor = (Fn)J.F1(Kaleido_6_ctor).o;
Kaleido_6.Method(N.prize, J.F0(Kaleido_6_prize));
return default(Val);
}
public static Val Kaleido_6_ctor(Val self, Val G_7) { Val C_8 = default(Val);
double y0_9 = default(double);
Val dir_10 = default(Val);
Val side_11 = default(Val);
_ = M_dungeon.Dungeon_16_ctor(self, G_7, J.O(L0, "kaleido", "pkal", "prism", "prism", "prism", "Kaleidoscope", "The Kaleidoscope", "east of Prismhold", "Spout, wind, fire", "Reach the top of the Kaleidoscope", "The crystals here keep spells too. A tide crystal makes a spout you can ride.", 5917306d, J.O(L1, "The Prism Lens", "Every mote you gain counts twice", 14731519d)));
C_8 = J.Get(self, N.C, ref S[0]);
y0_9 = J.Gn(self, N.y0, ref S[1]);
dir_10 = J.Get(self, N.dir, ref S[2]);
side_11 = J.Get(self, N.side, ref S[3]);
Val Pr_12 = J.Get(G_7, N.prism, ref S[4]);
Val at_13(double a_15, double b_16, double y_17) => J.M(J.M(J.M(J.M(C_8, N.clone, ref S[5]), N.addScaledVector, ref S[6], dir_10, a_15), N.addScaledVector, ref S[7], side_11, b_16), N.setY, ref S[8], (y0_9 + y_17));
_ = J.Set(self, N.f1, ref S[9], at_13(0d, (-5d), F1_3));
_ = J.M(self, N.floor, ref S[10], J.Get(self, N.f1, ref S[11]), J.Y(J.Get(self, N.f1, ref S[12]), ref S[13]), 3.2d, 14731519d);
_ = J.Set(self, N.f2, ref S[14], at_13(0d, 8d, F2_4));
_ = J.M(self, N.floor, ref S[15], J.Get(self, N.f2, ref S[16]), J.Y(J.Get(self, N.f2, ref S[17]), ref S[18]), 3.2d, 14731519d);
Val T_14 = at_13(4.3d, 8d, TOP_5);
_ = J.M(self, N.floor, ref S[19], T_14, J.Y(T_14, ref S[20]), 3.4d, 14731519d);
_ = J.M(self, N.beam, ref S[21], T_14, 14731519d);
_ = J.M(self, N.makeChest, ref S[22], J.M(J.M(T_14, N.clone, ref S[23]), N.addScaledVector, ref S[24], dir_10, 1.2d), 3812944d, 14731519d);
_ = J.M(self, N.columns, ref S[25], C_8, 6d, 10.5d, 14d, 0.3d);
_ = J.Set(self, N.k, ref S[29], J.A(J.M(Pr_12, N.addCrystal, ref S[26], J.O(L2, at_13((-4.2d), (-5d), 0d), "none")), J.M(Pr_12, N.addCrystal, ref S[27], J.O(L3, at_13(0d, (-6.6d), F1_3), "none", true, 15d)), J.M(Pr_12, N.addCrystal, ref S[28], J.O(L4, at_13((-0.9d), 8d, F2_4), "water", true))));
return default(Val);
}
public static Val Kaleido_6_prize(Val self) { return default(Val);
}
}
}

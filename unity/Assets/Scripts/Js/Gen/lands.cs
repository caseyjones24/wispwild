// Written by unity/tools/translate from src/lands.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_lands {
static readonly Site[] S = new Site[48];
public static readonly Cls Lands_6 = new Cls("Lands");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; }
public static void Init() { if (begun) return; begun = true;
M_wick.Init();
M_lowsea.Init();
M_downs.Init();
M_hollin.Init();
M_fair.Init();
Main();
}
static Val Main() { Val self = default(Val);
Lands_6.Setup(default(Val));
Lands_6.ctor = (Fn)J.F1(Lands_6_ctor).o;
Lands_6.Method(N.hearts, J.F0(Lands_6_hearts));
Lands_6.Method(N.lights, J.F0(Lands_6_lights));
Lands_6.Getter(N.boss, J.F0(Lands_6_get_boss));
Lands_6.Method(N.lunch, J.F0(Lands_6_lunch));
Lands_6.Method(N.fires, J.F0(Lands_6_fires));
Lands_6.Method(N.smash, J.F2(Lands_6_smash));
Lands_6.Method(N.cast, J.F1(Lands_6_cast));
Lands_6.Method(N.goals, J.F1(Lands_6_goals));
Lands_6.Method(N.next, J.F1(Lands_6_next));
Lands_6.Method(N.near, J.F0(Lands_6_near));
Lands_6.Method(N.at, J.F1(Lands_6_at));
Lands_6.Method(N.named, J.F1(Lands_6_named));
return default(Val);
}
public static Val Lands_6_ctor(Val self, Val G_7) { _ = J.Set(self, N.G, ref S[0], G_7);
_ = J.Set(G_7, N.lands, ref S[1], self);
_ = J.Set(self, N.wick, ref S[2], J.New((Val)M_wick.Wick_43, G_7));
_ = J.Set(self, N.reed, ref S[3], J.New((Val)M_lowsea.LowSea_43, G_7));
_ = J.Set(self, N.down, ref S[4], J.New((Val)M_downs.Downs_35, G_7));
_ = J.Set(self, N.holl, ref S[5], J.New((Val)M_hollin.Hollin_36, G_7));
_ = J.Set(self, N.fair, ref S[6], J.New((Val)M_fair.Fair_37, G_7));
_ = J.Set(self, N.list, ref S[12], J.A(J.Get(self, N.wick, ref S[7]), J.Get(self, N.reed, ref S[8]), J.Get(self, N.down, ref S[9]), J.Get(self, N.holl, ref S[10]), J.Get(self, N.fair, ref S[11])));
return default(Val);
}
public static Val Lands_6_hearts(Val self) { return J.M(J.Get(self, N.list, ref S[13]), N.map, ref S[14], J.F1((_3, l_8) => J.Get(l_8, N.heart, ref S[15])));
}
public static Val Lands_6_lights(Val self) { return J.M(J.Get(self, N.list, ref S[16]), N.flatMap, ref S[17], J.F1((_5, l_9) => J.M(l_9, N.lights, ref S[18])));
}
public static Val Lands_6_get_boss(Val self) { return (J.T(out Val t1, J.M(J.M(J.Get(self, N.list, ref S[19]), N.map, ref S[20], J.F1((_7, l_10) => J.Get(l_10, N.boss, ref S[21]))), N.find, ref S[22], Lib.g_Boolean)) ? t1 : Val.Null);
}
public static Val Lands_6_lunch(Val self) { return J.M(J.Get(self, N.wick, ref S[23]), N.lunch, ref S[24]);
}
public static Val Lands_6_fires(Val self) { return J.M(J.Get(self, N.wick, ref S[25]), N.fires, ref S[26]);
}
public static Val Lands_6_smash(Val self, Val p_11, Val r_12) { _ = J.M(J.Get(self, N.wick, ref S[27]), N.smash, ref S[28], p_11, r_12);
return default(Val);
}
public static Val Lands_6_cast(Val self, Val kind_13) { return J.M(J.Get(self, N.list, ref S[29]), N.some, ref S[30], J.F1((_12, l_14) => (J.NN(out Val t2, J.Get(l_14, N.cast, ref S[31])) ? J.CS(t2, l_14, kind_13) : default(Val))));
}
public static Val Lands_6_goals(Val self, Val level_15) { { Arr t3 = J.It(J.Get(self, N.list, ref S[32])); for (int it3 = 0; it3 < t3.n; it3++) { Val l_16 = t3.a[it3];
{ if (J.Eq(J.Get(l_16, N.lv, ref S[33]), level_15)) { return J.M(l_16, N.goals, ref S[34], level_15);
}
} } }
return Val.Null;
}
public static Val Lands_6_next(Val self, Val level_17) { { Arr t4 = J.It(J.Get(self, N.list, ref S[35])); for (int it4 = 0; it4 < t4.n; it4++) { Val l_18 = t4.a[it4];
{ if (J.Eq(J.Get(l_18, N.lv, ref S[36]), level_17)) { return J.M(l_18, N.next, ref S[37]);
}
} } }
return Val.Null;
}
public static Val Lands_6_near(Val self) { Val lv_19 = default(Val);
lv_19 = J.Get(J.Get(self, N.G, ref S[38]), N.level, ref S[39]);
return J.M((Val)J.A0().AddAll(J.Get(self, N.list, ref S[40])), N.sort, ref S[41], J.F2((_16, a_20, b_21) => (Val)(((J.Eq(J.Get(b_21, N.lv, ref S[42]), lv_19) ? 1d : 0d) - (J.Eq(J.Get(a_20, N.lv, ref S[43]), lv_19) ? 1d : 0d)))));
}
public static Val Lands_6_at(Val self, Val who_22) { { Arr t5 = J.It(J.M(self, N.near, ref S[44])); for (int it5 = 0; it5 < t5.n; it5++) { Val l_23 = t5.a[it5];
{ Val p_24 = J.M(l_23, N.at, ref S[45], who_22);
if (J.T(p_24)) { return p_24;
}
} } }
return Val.Null;
}
public static Val Lands_6_named(Val self, Val who_25) { { Arr t6 = J.It(J.M(self, N.near, ref S[46])); for (int it6 = 0; it6 < t6.n; it6++) { Val l_26 = t6.a[it6];
{ Val n_27 = J.M(l_26, N.named, ref S[47], who_25);
if (J.T(n_27)) { return n_27;
}
} } }
return Val.Null;
}
}
}

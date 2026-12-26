// Written by unity/tools/translate from src/lands.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_lands {
static readonly Site[] S = new Site[32];
public static readonly Cls Lands_3 = new Cls("Lands");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; }
public static void Init() { if (begun) return; begun = true;
M_wick.Init();
M_lowsea.Init();
Main();
}
static Val Main() { Val self = default(Val);
Lands_3.Setup(default(Val));
Lands_3.ctor = (Fn)J.F1(Lands_3_ctor).o;
Lands_3.Method(N.hearts, J.F0(Lands_3_hearts));
Lands_3.Method(N.lights, J.F0(Lands_3_lights));
Lands_3.Getter(N.boss, J.F0(Lands_3_get_boss));
Lands_3.Method(N.lunch, J.F0(Lands_3_lunch));
Lands_3.Method(N.fires, J.F0(Lands_3_fires));
Lands_3.Method(N.smash, J.F2(Lands_3_smash));
Lands_3.Method(N.goals, J.F1(Lands_3_goals));
Lands_3.Method(N.next, J.F1(Lands_3_next));
Lands_3.Method(N.at, J.F1(Lands_3_at));
Lands_3.Method(N.named, J.F1(Lands_3_named));
return default(Val);
}
public static Val Lands_3_ctor(Val self, Val G_4) { _ = J.Set(G_4, N.lands, ref S[0], self);
_ = J.Set(self, N.wick, ref S[1], J.New((Val)M_wick.Wick_42, G_4));
_ = J.Set(self, N.reed, ref S[2], J.New((Val)M_lowsea.LowSea_43, G_4));
_ = J.Set(self, N.list, ref S[5], J.A(J.Get(self, N.wick, ref S[3]), J.Get(self, N.reed, ref S[4])));
return default(Val);
}
public static Val Lands_3_hearts(Val self) { return J.M(J.Get(self, N.list, ref S[6]), N.map, ref S[7], J.F1((_3, l_5) => J.Get(l_5, N.heart, ref S[8])));
}
public static Val Lands_3_lights(Val self) { return J.M(J.Get(self, N.list, ref S[9]), N.flatMap, ref S[10], J.F1((_5, l_6) => J.M(l_6, N.lights, ref S[11])));
}
public static Val Lands_3_get_boss(Val self) { return (J.T(out Val t1, J.M(J.M(J.Get(self, N.list, ref S[12]), N.map, ref S[13], J.F1((_7, l_7) => J.Get(l_7, N.boss, ref S[14]))), N.find, ref S[15], Lib.g_Boolean)) ? t1 : Val.Null);
}
public static Val Lands_3_lunch(Val self) { return J.M(J.Get(self, N.wick, ref S[16]), N.lunch, ref S[17]);
}
public static Val Lands_3_fires(Val self) { return J.M(J.Get(self, N.wick, ref S[18]), N.fires, ref S[19]);
}
public static Val Lands_3_smash(Val self, Val p_8, Val r_9) { _ = J.M(J.Get(self, N.wick, ref S[20]), N.smash, ref S[21], p_8, r_9);
return default(Val);
}
public static Val Lands_3_goals(Val self, Val level_10) { { Arr t2 = J.It(J.Get(self, N.list, ref S[22])); for (int it2 = 0; it2 < t2.n; it2++) { Val l_11 = t2.a[it2];
{ if (J.Eq(J.Get(l_11, N.lv, ref S[23]), level_10)) { return J.M(l_11, N.goals, ref S[24], level_10);
}
} } }
return Val.Null;
}
public static Val Lands_3_next(Val self, Val level_12) { { Arr t3 = J.It(J.Get(self, N.list, ref S[25])); for (int it3 = 0; it3 < t3.n; it3++) { Val l_13 = t3.a[it3];
{ if (J.Eq(J.Get(l_13, N.lv, ref S[26]), level_12)) { return J.M(l_13, N.next, ref S[27]);
}
} } }
return Val.Null;
}
public static Val Lands_3_at(Val self, Val who_14) { { Arr t4 = J.It(J.Get(self, N.list, ref S[28])); for (int it4 = 0; it4 < t4.n; it4++) { Val l_15 = t4.a[it4];
{ Val p_16 = J.M(l_15, N.at, ref S[29], who_14);
if (J.T(p_16)) { return p_16;
}
} } }
return Val.Null;
}
public static Val Lands_3_named(Val self, Val who_17) { { Arr t5 = J.It(J.Get(self, N.list, ref S[30])); for (int it5 = 0; it5 < t5.n; it5++) { Val l_18 = t5.a[it5];
{ Val n_19 = J.M(l_18, N.named, ref S[31], who_17);
if (J.T(n_19)) { return n_19;
}
} } }
return Val.Null;
}
}
}

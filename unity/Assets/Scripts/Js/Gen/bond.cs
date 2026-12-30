// Written by unity/tools/translate from src/bond.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_bond {
static readonly Site[] S = new Site[97];
static readonly Lit L0 = new Lit(N.ember, N.gale, N.terra, N.tide);
static readonly Lit L1 = new Lit(N.name, N.need, N.css, N.desc);
static readonly Lit L2 = new Lit(N.name, N.css);
static readonly Lit L3 = new Lit(N.n, N.color, N.speed, N.life, N.size);
public static Val EVO_5;
public static Val BASE_6;
public static readonly Cls Bond_7 = new Cls("Bond");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; EVO_5 = default(Val); BASE_6 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_audio.Init();
M_input.Init();
M_fx.Init();
M_ui.Init();
Main();
}
static Val Main() { Val self = default(Val);
EVO_5 = J.O(L0, J.O(L1, "Blaze", 45d, "radial-gradient(#ffffff, #ffd060 35%, #ff6a1a 70%, #c0300c)", "Three bolts at once. The side sparks seek out foes."), J.O(L1, "Tempest", 30d, "radial-gradient(#ffffff, #c8f6ff 35%, #5cd2ff 70%, #2a7cc0)", "A longer gust, and two gust-hops before you land."), J.O(L1, "Crag", 30d, "radial-gradient(#ffffff, #e4ff9a 35%, #8ccc3a 70%, #4a7a22)", "Wider pillars that last longer, four at once, and a shockwave that throws foes back."), J.O(L1, "Torrent", 30d, "radial-gradient(#ffffff, #a8d4ff 35%, #4a8cff 70%, #1e44b0)", "A bigger splash, and the orb bounces once to splash again."));
BASE_6 = Lib.Object_fromEntries(J.M(Lib.Object_keys(M_ui.WISP_INFO_7), N.map, ref S[0], J.F1((_1, k_8) => J.A(k_8, J.O(L2, J.Get(J.GetK(M_ui.WISP_INFO_7, k_8), N.name, ref S[1]), J.Get(J.GetK(M_ui.WISP_INFO_7, k_8), N.css, ref S[2]))))));
Bond_7.Setup(default(Val));
Bond_7.ctor = (Fn)J.F1(Bond_7_ctor).o;
Bond_7.Method(N.restore, J.F0(Bond_7_restore));
Bond_7.Method(N.evolved, J.F1(Bond_7_evolved));
Bond_7.Method(N.frac, J.F1(Bond_7_frac));
Bond_7.Method(N.look, J.F1(Bond_7_look));
Bond_7.Method(N.gain, J.F2(Bond_7_gain));
Bond_7.Method(N.evolve, J.F2(Bond_7_evolve));
Bond_7.Method(N.page, J.F0(Bond_7_page));
Bond_7.Method(N.line, J.F0(Bond_7_line));
return default(Val);
}
public static Val Bond_7_ctor(Val self, Val G_9) { _ = J.Set(self, N.G, ref S[3], G_9);
return default(Val);
}
public static Val Bond_7_restore(Val self) { Val s_10 = default(Val);
s_10 = J.Get(J.Get(self, N.G, ref S[4]), N.state, ref S[5]);
if (!J.T(J.Get(s_10, N.bond, ref S[6]))) { double hearts_11 = J.Len(J.M(J.A("heart", "heart2", "heart4", "heart5", "heart3", "heart6", "heart7", "heart8", "heart9", "heart10", "heart11", "heart12"), N.filter, ref S[7], J.F1((_4, h_12) => J.GetK(s_10, h_12))));
_ = J.Set(s_10, N.bond, ref S[8], (Val)J.O0());
{ Arr t1 = J.It(J.Get(s_10, N.wisps, ref S[9])); for (int it1 = 0; it1 < t1.n; it1++) { Val k_13 = t1.a[it1];
{ _ = J.SetK(J.Get(s_10, N.bond, ref S[12]), k_13, Lib.Min((J.N(J.Get(J.GetK(EVO_5, k_13), N.need, ref S[11])) - 4d), (hearts_11 * 3d)));
} } }
}
_ = J.Set(s_10, N.evo, ref S[14], (J.T(out Val t3, J.Get(s_10, N.evo, ref S[13])) ? t3 : (Val)J.O0()));
{ Arr t4 = J.Walk(EVO_5); for (int it4 = 0; it4 < t4.n; it4++) { string k_14 = J.S(t4.a[it4]);
{ _ = J.M(self, N.look, ref S[15], k_14);
} } }
return default(Val);
}
public static Val Bond_7_evolved(Val self, Val k_15) { return (Val)(!!J.T((J.NN(out Val t5, J.Get(J.Get(J.Get(self, N.G, ref S[16]), N.state, ref S[17]), N.evo, ref S[18])) ? J.GetK(t5, k_15) : default(Val))));
}
public static Val Bond_7_frac(Val self, Val k_16) { return (Val)((J.T(J.M(self, N.evolved, ref S[19], k_16)) ? 1d : Lib.Min(1d, (J.N((J.T(out Val t6, (J.NN(out Val t7, J.Get(J.Get(J.Get(self, N.G, ref S[20]), N.state, ref S[21]), N.bond, ref S[22])) ? J.GetK(t7, k_16) : default(Val))) ? t6 : (Val)(0d))) / J.N(J.Get(J.GetK(EVO_5, k_16), N.need, ref S[23]))))));
}
public static Val Bond_7_look(Val self, Val k_17) { Val e_18 = J.M(self, N.evolved, ref S[24], k_17);
_ = J.Set(J.GetK(M_ui.WISP_INFO_7, k_17), N.name, ref S[27], (J.T(e_18) ? J.Get(J.GetK(EVO_5, k_17), N.name, ref S[25]) : J.Get(J.GetK(BASE_6, k_17), N.name, ref S[26])));
_ = J.Set(J.GetK(M_ui.WISP_INFO_7, k_17), N.css, ref S[30], (J.T(e_18) ? J.Get(J.GetK(EVO_5, k_17), N.css, ref S[28]) : J.Get(J.GetK(BASE_6, k_17), N.css, ref S[29])));
if (J.NN(out Val t10, J.GetK(J.Get(J.Get(self, N.G, ref S[31]), N.wisps, ref S[32]), k_17))) { _ = J.M(t10, N.setEvolved, ref S[33], e_18); }
_ = J.M(J.Get(J.Get(self, N.G, ref S[34]), N.ui, ref S[35]), N.refreshSlots, ref S[36]);
return default(Val);
}
public static Val Bond_7_gain(Val self, Val k_19, Val n_20) { Val G_21 = J.Get(self, N.G, ref S[37]);
Val s_22 = J.Get(G_21, N.state, ref S[38]);
if (((!J.T(J.M(J.Get(s_22, N.wisps, ref S[39]), N.includes, ref S[40], k_19)) || J.T(J.M(self, N.evolved, ref S[41], k_19))) || J.T(J.Get(G_21, N.cut, ref S[42])))) { return default(Val);
}
_ = J.SetK(J.Get(s_22, N.bond, ref S[45]), k_19, J.Add((J.T(out Val t12, J.GetK(J.Get(s_22, N.bond, ref S[44]), k_19)) ? t12 : (Val)(0d)), n_20));
if (J.Ge(J.GetK(J.Get(s_22, N.bond, ref S[48]), k_19), J.Get(J.GetK(EVO_5, k_19), N.need, ref S[49]))) { _ = J.M(self, N.evolve, ref S[50], k_19);
}
return default(Val);
}
public static Val Bond_7_evolve(Val self, Val k_23, Val p9_1) { Val quiet_24 = J.Def(p9_1) ? p9_1 : (Val)(false);
Val G_25 = J.Get(self, N.G, ref S[51]);
Val s_26 = J.Get(G_25, N.state, ref S[52]);
if (J.T(J.M(self, N.evolved, ref S[53], k_23))) { return default(Val);
}
_ = J.SetK(J.Get(s_26, N.evo, ref S[55]), k_23, 1d);
_ = J.SetK(J.Get(s_26, N.bond, ref S[58]), k_23, J.Get(J.GetK(EVO_5, k_23), N.need, ref S[57]));
_ = J.M(self, N.look, ref S[59], k_23);
if (J.T(quiet_24)) { return default(Val);
}
Val w_27 = J.GetK(J.Get(G_25, N.wisps, ref S[60]), k_23);
Val p_28 = J.Get(J.Get(w_27, N.obj, ref S[61]), N.position, ref S[62]);
_ = J.Set(w_27, N.pulse, ref S[63], 3d);
_ = M_fx.burst_22(p_28, J.O(L3, 70d, J.Get(w_27, N.color, ref S[64]), 9d, 1.1d, 0.7d));
_ = M_fx.burst_22(p_28, J.O(L3, 40d, 16777215d, 5d, 0.8d, 0.5d));
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_input.rumble_8(0.6d, 0.9d, 500d);
_ = J.M(J.Get(G_25, N.player, ref S[65]), N.oneShot, ref S[66], "Cheer", 1.2d);
_ = J.M(J.Get(G_25, N.ui, ref S[67]), N.banner, ref S[68], string.Concat(J.S(J.Get(J.GetK(BASE_6, k_23), N.name, ref S[69])), " has grown"), J.Get(J.GetK(EVO_5, k_23), N.name, ref S[70]), J.Get(J.GetK(EVO_5, k_23), N.desc, ref S[71]));
_ = J.M(G_25, N.save, ref S[72]);
return default(Val);
}
public static Val Bond_7_page(Val self) { Val s_29 = J.Get(J.Get(self, N.G, ref S[73]), N.state, ref S[74]);
if (!J.T(J.Len(J.Get(s_29, N.wisps, ref S[75])))) { return (Val)("<p>No wisps yet. Something is glowing near Sable's cottage.</p>");
}
return (Val)(("<div class=\"pg-h\">Bonds</div>" + J.S(J.M(J.M(J.Get(s_29, N.wisps, ref S[76]), N.map, ref S[77], J.F1((_11, k_30) => { Val e_31 = J.M(self, N.evolved, ref S[78], k_30);
double f_32 = J.N(J.M(self, N.frac, ref S[79], k_30));
return (Val)(string.Concat(new string[] { "<div class=\"pg-wisp\"><div class=\"orb\" style=\"background:", J.S((J.T(e_31) ? J.Get(J.GetK(EVO_5, k_30), N.css, ref S[80]) : J.Get(J.GetK(BASE_6, k_30), N.css, ref S[81]))), "\"></div><b>", J.S((J.T(e_31) ? J.Get(J.GetK(EVO_5, k_30), N.name, ref S[82]) : J.Get(J.GetK(BASE_6, k_30), N.name, ref S[83]))), "<small>", (J.T(e_31) ? "evolved" : string.Concat(J.S(Math.Floor((f_32 * 100d))), "% to ", J.S(J.Get(J.GetK(EVO_5, k_30), N.name, ref S[84])))), "</small></b><div class=\"pg-bar\"><i style=\"width:", J.S((f_32 * 100d)), "%\"></i></div><p>", J.S((J.T(e_31) ? J.Get(J.GetK(EVO_5, k_30), N.desc, ref S[85]) : (Val)("Cast it at real things, foes, lamps, puzzles, to deepen the bond."))), "</p></div>" }));
})), N.join, ref S[86], ""))));
}
public static Val Bond_7_line(Val self) { Val s_33 = J.Get(J.Get(self, N.G, ref S[87]), N.state, ref S[88]);
if (!J.T(J.Len(J.Get(s_33, N.wisps, ref S[89])))) { return (Val)("No wisps yet");
}
return (Val)(("Wisp bonds: " + J.S(J.M(J.M(J.Get(s_33, N.wisps, ref S[90]), N.map, ref S[91], J.F1((_13, k_34) => (Val)((J.T(J.M(self, N.evolved, ref S[92], k_34)) ? string.Concat("<b>", J.S(J.Get(J.GetK(EVO_5, k_34), N.name, ref S[93])), "</b>") : string.Concat(J.S(J.Get(J.GetK(BASE_6, k_34), N.name, ref S[94])), " ", J.S(Math.Floor((J.N(J.M(self, N.frac, ref S[95], k_34)) * 100d))), "%"))))), N.join, ref S[96], " &nbsp;&middot;&nbsp; "))));
}
}
}

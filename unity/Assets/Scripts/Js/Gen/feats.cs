// Written by unity/tools/translate from src/feats.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_feats {
static readonly Site[] S = new Site[242];
static readonly Lit L0 = new Lit(N.rime, N.clock, N.bloom, N.moon, N.tide, N.storm, N.tee, N.gliss, N.mum, N.span, N.sway, N.slip, N.lode, N.trun, N.wool, N.weir, N.tind, N.year, N.ring, N.roll, N.bub, N.cap, N.echo, N.prism, N.dune);
static readonly Lit L1 = new Lit(N.name, N.test);
public static Val FEATS_1;
public static readonly Cls Feats_2 = new Cls("Feats");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; FEATS_1 = default(Val); }
public static void Init() { if (begun) return; begun = true;
Main();
}
static Val Main() { Val self = default(Val);
FEATS_1 = J.O(L0, J.O(L1, "Every fire bowl burning at once", J.F1((_1, G_3) => (J.T(out Val t1, (Val)(J.Len(J.Get(J.Get(G_3, N.rime, ref S[0]), N.bowls, ref S[1])))) ? J.M(J.Get(J.Get(G_3, N.rime, ref S[2]), N.bowls, ref S[3]), N.every, ref S[4], J.F1((_2, b_4) => J.Get(b_4, N.lit, ref S[5]))) : t1))), J.O(L1, "Every gear turning at once", J.F1((_3, G_5) => J.M(J.Get(J.Get(G_5, N.clock, ref S[6]), N.gears, ref S[7]), N.every, ref S[8], J.F1((_4, g_6) => (Val)((J.N(J.Get(g_6, N.spin, ref S[10])) > 0d)))))), J.O(L1, "Three vines standing at once", J.F1((_5, G_7) => J.M(J.Get(J.Get(G_7, N.bloom, ref S[11]), N.mesas, ref S[12]), N.every, ref S[13], J.F1((_6, m_8) => (Val)(J.Eq(J.Get(J.Get(m_8, N.bud, ref S[14]), N.state, ref S[15]), (Val)("grown"))))))), J.O(L1, "Carry the lantern across", J.F1((_7, G_9) => J.M(J.Get(J.Get(G_9, N.moon, ref S[16]), N.bridges, ref S[17]), N.some, ref S[18], J.F1((_8, b_10) => (J.T(out Val t2, J.Get(b_10, N.lantern, ref S[19])) ? (Val)((J.N(J.Get(J.Get(b_10, N.lantern, ref S[22]), N.t, ref S[23])) > 0.93d)) : t2))))), J.O(L1, "Three pillars on the sunken stones", J.F1((_9, G_11) => (J.T(out Val t3, (Val)(J.Len(J.Get(J.Get(G_11, N.tide, ref S[24]), N.stumps, ref S[25])))) ? J.M(J.Get(J.Get(G_11, N.tide, ref S[26]), N.stumps, ref S[27]), N.every, ref S[28], J.F1((_10, st_12) => J.M(J.Get(G_11, N.platforms, ref S[29]), N.some, ref S[30], J.F1((_11, q_13) => (Val)((!J.Eq(J.Get(q_13, N.@base, ref S[31]), default(Val)) && (Lib.Hypot((J.Xn(q_13, ref S[38]) - J.Xn(J.Get(st_12, N.pos, ref S[39]), ref S[40])), (J.Zn(q_13, ref S[41]) - J.Zn(J.Get(st_12, N.pos, ref S[42]), ref S[43]))) < 1.6d))))))) : t3))), J.O(L1, "Three thunderclouds at once", J.F1((_12, G_14) => (Val)((J.Len(J.M(J.Get(J.Get(G_14, N.storm, ref S[49]), N.clouds, ref S[50]), N.filter, ref S[51], J.F1((_14, c_15) => (Val)((J.Gn(c_15, N.thunder, ref S[53]) > 0d))))) >= 3d)))), J.O(L1, "The heaviest throw", J.F1((_15, G_16) => (J.T(out Val t5, (J.T(out Val t6, (J.T(out Val t7, (Val)(!J.Eq(J.Get(J.Get(G_16, N.tee, ref S[54]), N.fullThrow, ref S[55]), default(Val)))) ? J.Get(J.Get(G_16, N.player, ref S[56]), N.grounded, ref S[57]) : t7)) ? (Val)(((J.N(J.Get(G_16, N.time, ref S[61])) - J.N(J.Get(J.Get(G_16, N.tee, ref S[62]), N.fullThrow, ref S[63]))) > 0.3d)) : t6)) ? (Val)(((J.N(J.Get(G_16, N.time, ref S[67])) - J.N(J.Get(J.Get(G_16, N.tee, ref S[68]), N.fullThrow, ref S[69]))) < 8d)) : t5))), J.O(L1, "Brought up short", J.F1((_16, G_17) => (Val)(!!J.T(J.Get(J.Get(G_17, N.gliss, ref S[70]), N.feat, ref S[71]))))), J.O(L1, "In step", J.F1((_17, G_18) => (Val)(!!J.T(J.Get(J.Get(G_18, N.mum, ref S[72]), N.feat, ref S[73]))))), J.O(L1, "Full tilt", J.F1((_18, G_19) => (Val)(!!J.T(J.Get(J.Get(G_19, N.span, ref S[74]), N.feat, ref S[75]))))), J.O(L1, "Treetop run", J.F1((_19, G_20) => (Val)((J.N(J.Get(J.Get(G_20, N.sway, ref S[78]), N.chain, ref S[79])) >= 5d)))), J.O(L1, "Caught mid-lean", J.F1((_20, G_21) => (Val)((!J.Eq(J.Get(J.Get(G_21, N.slip, ref S[80]), N.caughtAt, ref S[81]), default(Val)) && ((J.N(J.Get(J.Get(G_21, N.slip, ref S[86]), N.t, ref S[87])) - J.N(J.Get(J.Get(G_21, N.slip, ref S[88]), N.caughtAt, ref S[89]))) < 0.5d))))), J.O(L1, "Three to one pillar", J.F1((_21, G_22) => (Val)((!J.Eq(J.Get(J.Get(G_22, N.lode, ref S[90]), N.drawAt, ref S[91]), default(Val)) && ((J.N(J.Get(J.Get(G_22, N.lode, ref S[96]), N.t, ref S[97])) - J.N(J.Get(J.Get(G_22, N.lode, ref S[98]), N.drawAt, ref S[99]))) < 0.5d))))), J.O(L1, "Three fires at once", J.F1((_22, G_23) => (Val)((J.N(J.M(J.Get(G_23, N.trun, ref S[102]), N.steaming, ref S[103])) >= 3d)))), J.O(L1, "Seven in the air", J.F1((_23, G_24) => (Val)((!J.Eq(J.Get(J.Get(G_24, N.wool, ref S[104]), N.fiveAt, ref S[105]), default(Val)) && ((J.N(J.Get(J.Get(G_24, N.wool, ref S[110]), N.t, ref S[111])) - J.N(J.Get(J.Get(G_24, N.wool, ref S[112]), N.fiveAt, ref S[113]))) < 0.5d))))), J.O(L1, "Out by water, home by steam", J.F1((_24, G_25) => (Val)((!J.Eq(J.Get(J.Get(G_25, N.weir, ref S[114]), N.roundAt, ref S[115]), default(Val)) && ((J.N(J.Get(G_25, N.time, ref S[119])) - J.N(J.Get(J.Get(G_25, N.weir, ref S[120]), N.roundAt, ref S[121]))) < 3d))))), J.O(L1, "Ride the fire", J.F1((_25, G_26) => (Val)((!J.Eq(J.Get(J.Get(G_26, N.tind, ref S[122]), N.surfAt, ref S[123]), default(Val)) && ((J.N(J.Get(G_26, N.time, ref S[127])) - J.N(J.Get(J.Get(G_26, N.tind, ref S[128]), N.surfAt, ref S[129]))) < 3d))))), J.O(L1, "Turn the whole year", J.F1((_26, G_27) => (Val)((!J.Eq(J.Get(J.Get(G_27, N.year, ref S[130]), N.fourAt, ref S[131]), default(Val)) && ((J.N(J.Get(G_27, N.time, ref S[135])) - J.N(J.Get(J.Get(G_27, N.year, ref S[136]), N.fourAt, ref S[137]))) < 3d))))), J.O(L1, "Run the endless lane", J.F1((_27, G_28) => (Val)((!J.Eq(J.Get(J.Get(G_28, N.ring, ref S[138]), N.looped, ref S[139]), default(Val)) && ((J.N(J.Get(G_28, N.time, ref S[143])) - J.N(J.Get(J.Get(G_28, N.ring, ref S[144]), N.looped, ref S[145]))) < 3d))))), J.O(L1, "Ride a boulder into a gong", J.F1((_28, G_29) => (Val)((!J.Eq(J.Get(J.Get(G_29, N.roll, ref S[146]), N.rodeIn, ref S[147]), default(Val)) && ((J.N(J.Get(G_29, N.time, ref S[151])) - J.N(J.Get(J.Get(G_29, N.roll, ref S[152]), N.rodeIn, ref S[153]))) < 3d))))), J.O(L1, "Four bubbles afloat at once", J.F1((_29, G_30) => (Val)((J.Len(J.Get(J.Get(G_30, N.bub, ref S[156]), N.bubbles, ref S[157])) >= 4d)))), J.O(L1, "Three caps in one bounce", J.F1((_30, G_31) => (Val)((J.N(J.Get(J.Get(J.Get(G_31, N.cap, ref S[161]), N.chain, ref S[162]), N.size, ref S[163])) >= 3d)))), J.O(L1, "Three echoes waiting at once", J.F1((_31, G_32) => (Val)((J.Len(J.M(J.Get(J.Get(G_32, N.echo, ref S[168]), N.pending, ref S[169]), N.filter, ref S[170], J.F1((_33, e_33) => J.Get(e_33, N.st, ref S[171])))) >= 3d)))), J.O(L1, "Every spell held at once", J.F1((_34, G_34) => J.M(J.A("fire", "wind", "water", "stone"), N.every, ref S[172], J.F1((_35, k_35) => J.M(J.Get(J.Get(G_34, N.prism, ref S[173]), N.crystals, ref S[174]), N.some, ref S[175], J.F1((_36, c_36) => (Val)(J.Eq(J.Get(c_36, N.kind, ref S[176]), k_35)))))))), J.O(L1, "A road of glass across the lake", J.F1((_37, G_37) => { Val L_38 = default(Val);
L_38 = J.At(J.Get(J.Get(G_37, N.dune, ref S[177]), N.pits, ref S[178]), 0d);
return (Val)((J.Len(J.M(J.Get(J.Get(G_37, N.dune, ref S[197]), N.patches, ref S[198]), N.filter, ref S[199], J.F1((_39, q_39) => (J.T(out Val t17, J.Get(q_39, N.glass, ref S[200])) ? (Val)((Lib.Hypot((J.Xn(q_39, ref S[208]) - J.Xn(J.Get(L_38, N.c, ref S[209]), ref S[210])), (J.Zn(q_39, ref S[211]) - J.Zn(J.Get(L_38, N.c, ref S[212]), ref S[213]))) < J.N(J.Get(L_38, N.R, ref S[214])))) : t17)))) >= 6d));
})));
Feats_2.Setup(default(Val));
Feats_2.ctor = (Fn)J.F1(Feats_2_ctor).o;
Feats_2.Method(N.update, J.F0(Feats_2_update));
Feats_2.Method(N.restore, J.F0(Feats_2_restore));
Feats_2.Method(N.fireAt, J.F0(Feats_2_fireAt));
Feats_2.Method(N.waterAt, J.F0(Feats_2_waterAt));
Feats_2.Method(N.gust, J.F0(Feats_2_gust));
Feats_2.Method(N.targets, J.F0(Feats_2_targets));
Feats_2.Method(N.solidHit, J.F0(Feats_2_solidHit));
Feats_2.Method(N.interact, J.F0(Feats_2_interact));
return default(Val);
}
public static Val Feats_2_ctor(Val self, Val G_40) { _ = J.Set(self, N.G, ref S[215], G_40);
{ Arr t18 = J.It(Lib.Object_entries(FEATS_1)); for (int it18 = 0; it18 < t18.n; it18++) { Val id_41 = J.At(t18.a[it18], 0d);
Val f_42 = J.At(t18.a[it18], 1d);
{ _ = J.M(J.Get(G_40, N.missions, ref S[216]), N.extra, ref S[217], id_41, "feat", J.Get(f_42, N.name, ref S[218]), J.F0((_41) => (Val)((!!J.T((J.NN(out Val t20, J.Get(J.Get(G_40, N.state, ref S[219]), N.seen, ref S[220])) ? J.GetK(t20, id_41) : default(Val))) || !!J.T(J.GetK(J.Get(J.Get(G_40, N.state, ref S[221]), N.solved, ref S[222]), string.Concat("m-", J.S(id_41), "-feat")))))));
} } }
return default(Val);
}
public static Val Feats_2_update(Val self) { Val G_43 = J.Get(self, N.G, ref S[223]);
Val f_44 = J.GetK(FEATS_1, J.Get(G_43, N.level, ref S[224]));
if ((((!J.T(f_44) || J.T(J.Get(G_43, N.cut, ref S[225]))) || J.T((J.Is1(out Val t21, J.Get(G_43, N.missions, ref S[226])) && J.NN(out Val t22, J.Get(t21, N.done, ref S[227])) ? J.CS(t22, t21, J.Get(G_43, N.level, ref S[228]), "feat") : default(Val)))) || J.T(J.GetK(J.Get(J.Get(G_43, N.state, ref S[229]), N.solved, ref S[230]), string.Concat("m-", J.S(J.Get(G_43, N.level, ref S[231])), "-feat"))))) { return default(Val);
}
if (J.T(J.M(f_44, N.test, ref S[232], G_43))) { _ = J.M(J.Get(G_43, N.missions, ref S[233]), N.win, ref S[234], J.Get(G_43, N.level, ref S[235]), "feat", J.M(J.Get(J.Get(G_43, N.player, ref S[236]), N.pos, ref S[237]), N.clone, ref S[238]));
_ = J.M(J.Get(G_43, N.ui, ref S[239]), N.banner, ref S[240], "a feat", J.Get(f_44, N.name, ref S[241]), "Nobody has ever done that before");
}
return default(Val);
}
public static Val Feats_2_restore(Val self) { return default(Val);
}
public static Val Feats_2_fireAt(Val self) { return (Val)(false);
}
public static Val Feats_2_waterAt(Val self) { return (Val)(false);
}
public static Val Feats_2_gust(Val self) { return default(Val);
}
public static Val Feats_2_targets(Val self) { return default(Val);
}
public static Val Feats_2_solidHit(Val self) { return (Val)(false);
}
public static Val Feats_2_interact(Val self) { return Val.Null;
}
}
}

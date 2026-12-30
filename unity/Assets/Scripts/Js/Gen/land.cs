// Written by unity/tools/translate from src/land.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_land {
static readonly Site[] S = new Site[192];
static readonly Lit L0 = new Lit(N.tex, N.grain);
static readonly Lit L1 = new Lit(N.pos, N.wave, N.awake);
static readonly Lit L2 = new Lit(N.visible);
static readonly Lit L3 = new Lit(N.html, N.act);
static readonly Lit L4 = new Lit(N.title, N.rows);
public static readonly Cls Land_6 = new Cls("Land");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_kin.Init();
M_beasts.Init();
M_audio.Init();
Main();
}
static Val Main() { Val self = default(Val);
Land_6.Setup(default(Val));
Land_6.ctor = (Fn)J.F3(Land_6_ctor).o;
Land_6.Method(N.shards, J.F1(Land_6_shards));
Land_6.Method(N.people, J.F1(Land_6_people));
Land_6.Method(N.done, J.F1(Land_6_done));
Land_6.Method(N.win, J.F2(Land_6_win));
Land_6.Method(N.put, J.F3(Land_6_put));
Land_6.Method(N.lamp, J.F3(Land_6_lamp));
Land_6.Method(N.call, J.F3(Land_6_call));
Land_6.Method(N.once, J.F4(Land_6_once));
Land_6.Method(N.pick, J.F2(Land_6_pick));
Land_6.Method(N.at, J.F1(Land_6_at));
Land_6.Method(N.named, J.F1(Land_6_named));
Land_6.Method(N.talk, J.F1(Land_6_talk));
Land_6.Method(N.chat, J.F1(Land_6_chat));
Land_6.Method(N.interact, J.F1(Land_6_interact));
Land_6.Method(N.goals, J.F1(Land_6_goals));
Land_6.Method(N.wake, J.F0(Land_6_wake));
Land_6.Method(N.tick, J.F1(Land_6_tick));
Land_6.Static(N.fling, J.F4(Land_6_static_fling));
Land_6.Method(N.lights, J.F0(Land_6_lights));
Land_6.Method(N.cast, J.F0(Land_6_cast));
Land_6.Method(N.fireAt, J.F0(Land_6_fireAt));
Land_6.Method(N.waterAt, J.F0(Land_6_waterAt));
Land_6.Method(N.solidHit, J.F0(Land_6_solidHit));
Land_6.Method(N.targets, J.F0(Land_6_targets));
Land_6.Method(N.gust, J.F0(Land_6_gust));
Land_6.Method(N.pound, J.F0(Land_6_pound));
Land_6.Method(N.smash, J.F0(Land_6_smash));
return default(Val);
}
public static Val Land_6_ctor(Val self, Val G_7, Val id_8, Val o_9) { _ = J.Set(self, N.G, ref S[0], G_7);
_ = J.Set(self, N.lv, ref S[1], id_8);
_ = J.Set(self, N.t, ref S[2], 0d);
_ = J.Set(self, N.S, ref S[6], J.SetK(J.Get(G_7, N.state, ref S[5]), id_8, (Val)J.O0().Spread((J.T(out Val t2, J.GetK(J.Get(G_7, N.state, ref S[4]), id_8)) ? t2 : (Val)J.O0()))));
_ = J.Set(self, N.said, ref S[7], (Val)J.O0());
_ = J.Set(self, N.a, ref S[8], (Val)J.O0());
_ = J.Set(self, N.names, ref S[10], J.Get(o_9, N.names, ref S[9]));
_ = J.Set(self, N.title, ref S[12], J.Get(o_9, N.title, ref S[11]));
_ = J.Set(self, N.R, ref S[14], J.Get(o_9, N.R, ref S[13]));
_ = J.Set(self, N.speed, ref S[16], (J.T(out double t3, J.Gn(o_9, N.speed, ref S[15])) ? t3 : 40d));
_ = J.Set(self, N.props, ref S[17], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.props, ref S[20]), N.userData, ref S[21]), N.level, ref S[22], id_8);
_ = J.M(J.Get(G_7, N.scene, ref S[23]), N.add, ref S[24], J.Get(self, N.props, ref S[25]));
_ = J.Set(self, N.wood, ref S[26], M_beasts.skin_7(J.O(L0, 0d, 1.6d)));
_ = J.Set(self, N.clay, ref S[27], M_beasts.skin_7(J.O(L0, 1d, 1.3d)));
_ = J.Set(self, N.heart, ref S[34], J.O(L1, J.CSN(M_world.P_147_v, default(Val), J.A0().Add(id_8).AddAll(J.Get(o_9, N.heart, ref S[28]))), (J.T(J.Get(J.Get(self, N.S, ref S[29]), N.open, ref S[30])) ? J.Get(o_9, N.R, ref S[31]) : (Val)(0d)), !!J.T(J.Get(J.Get(self, N.S, ref S[32]), N.open, ref S[33]))));
return default(Val);
}
public static Val Land_6_shards(Val self, Val list_10) { Val M_11 = J.Get(J.Get(self, N.G, ref S[35]), N.missions, ref S[36]);
{ Arr t5 = J.It(list_10); for (int it5 = 0; it5 < t5.n; it5++) { Val q_12 = t5.a[it5];
{ _ = J.M(M_11, N.extra, ref S[37], J.Get(self, N.lv, ref S[38]), J.Get(q_12, N.k, ref S[39]), J.Get(q_12, N.name, ref S[40]), (J.T(out Val t6, J.Get(q_12, N.open, ref S[41])) ? t6 : J.F0((_3) => (Val)(true))));
} } }
return default(Val);
}
public static Val Land_6_people(Val self, Val spots_13) { _ = J.Set(self, N.spot, ref S[42], spots_13);
{ Arr t7 = J.Walk(spots_13); for (int it7 = 0; it7 < t7.n; it7++) { string id_14 = J.S(t7.a[it7]);
{ Val a_15 = J.SetK(J.Get(self, N.a, ref S[47]), id_14, J.New((Val)M_kin.Actor_24, id_14, J.GetK(spots_13, id_14), J.Get(J.Get(self, N.G, ref S[44]), N.scene, ref S[45]), J.Get(self, N.lv, ref S[46])));
_ = J.M(a_15, N.stand, ref S[48]);
} } }
return default(Val);
}
public static Val Land_6_done(Val self, Val k_16) { return (Val)(!!J.T((J.NN(out Val t9, J.Get(J.Get(J.Get(self, N.G, ref S[49]), N.state, ref S[50]), N.solved, ref S[51])) ? J.GetK(t9, string.Concat("m-", J.S(J.Get(self, N.lv, ref S[52])), "-", J.S(k_16))) : default(Val))));
}
public static Val Land_6_win(Val self, Val k_17, Val p_18) { if (J.T(J.M(self, N.done, ref S[53], k_17))) { return default(Val);
}
_ = J.M(J.Get(J.Get(self, N.G, ref S[54]), N.missions, ref S[55]), N.win, ref S[56], J.Get(self, N.lv, ref S[57]), k_17, p_18);
_ = J.M(J.Get(self, N.G, ref S[58]), N.save, ref S[59]);
return default(Val);
}
public static Val Land_6_put(Val self, Val m_19, Val p_20, Val p7_2) { Val ry_21 = J.Def(p7_2) ? p7_2 : (Val)(0d);
_ = J.M(J.Get(m_19, N.position, ref S[60]), N.copy, ref S[61], p_20);
_ = J.Set(J.Get(m_19, N.rotation, ref S[63]), N.y, ref S[64], ry_21);
_ = J.M(J.Get(self, N.props, ref S[65]), N.add, ref S[66], m_19);
return m_19;
}
public static Val Land_6_lamp(Val self, Val pos_22, Val r_23, Val lit_24) { return (Val)J.O0().Put(N.pos, pos_22).Put(N.top, J.M(J.M(pos_22, N.clone, ref S[67]), N.setY, ref S[68], (J.Yn(pos_22, ref S[69]) + 0.4d))).Put(N.lit, lit_24).Put(N.grow, 1d).Put(N.r, r_23).Getter(N.radius, J.F0((self9) => { return (Val)((J.T(J.Get(self9, N.lit, ref S[70])) ? J.Gn(self9, N.r, ref S[71]) : 0d));
})).Put(N.kindle, J.F0((self10) => { _ = J.Set(self10, N.lit, ref S[72], true);
return default(Val);
})).Put(N.update, J.F0((self11) => { return default(Val);
})).Put(N.beacon, J.O(L2, false));
}
public static Val Land_6_call(Val self, Val who_25, Val l_26, Val p12_2) { Val secs_27 = J.Def(p12_2) ? p12_2 : (Val)(4.5d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[73]), N.ui, ref S[74]), N.call, ref S[75], (J.T(out Val t11, (J.NN(out Val t12, J.GetK(J.Get(self, N.names, ref S[76]), who_25)) ? J.At(J.M(t12, N.split, ref S[77], ","), 0d) : default(Val))) ? t11 : who_25), l_26, secs_27);
return default(Val);
}
public static Val Land_6_once(Val self, Val k_28, Val who_29, Val l_30, Val secs_31) { if (J.T(J.GetK(J.Get(self, N.said, ref S[78]), k_28))) { return (Val)(false);
}
_ = J.SetK(J.Get(self, N.said, ref S[80]), k_28, 1d);
_ = J.M(self, N.call, ref S[81], who_29, l_30, secs_31);
return (Val)(true);
}
public static Val Land_6_pick(Val self, Val id_32, Val l_33) { Val n_34 = J.SetK(J.Get(self, N.said, ref S[84]), ("n" + J.S(id_32)), J.Add((J.NN(out Val t15, J.GetK(J.Get(self, N.said, ref S[83]), ("n" + J.S(id_32)))) ? t15 : (Val)((-1d))), (Val)(1d)));
return J.At(l_33, (J.N(n_34) % J.Len(l_33)));
}
public static Val Land_6_at(Val self, Val who_35) { return (J.NN(out Val t16, J.GetK(J.Get(self, N.a, ref S[85]), who_35)) ? J.Get(t16, N.pos, ref S[86]) : default(Val));
}
public static Val Land_6_named(Val self, Val who_36) { return J.GetK(J.Get(self, N.names, ref S[87]), who_36);
}
public static Val Land_6_talk(Val self, Val id_37) { Val act_39 = default(Val);
Val l_38 = J.M(self, N.lines, ref S[88], id_37);
act_39 = J.M(l_38, N.find, ref S[89], J.F1((_18, q_40) => (Val)((J.TypeOf(q_40) == "function"))));
_ = J.M(J.Get(J.Get(self, N.G, ref S[90]), N.ui, ref S[91]), N.say, ref S[92], J.GetK(J.Get(self, N.names, ref S[93]), id_37), J.M(l_38, N.filter, ref S[94], J.F1((_19, q_41) => (Val)(!J.Eq(q_41, act_39)))), J.F0((_20) => (J.NN(out Val t17, act_39) ? J.C(t17) : default(Val))));
return default(Val);
}
public static Val Land_6_chat(Val self, Val p_42) { { Arr t18 = J.Walk(J.Get(self, N.a, ref S[95])); for (int it18 = 0; it18 < t18.n; it18++) { string id_43 = J.S(t18.a[it18]);
{ if ((J.T(J.Get(J.Get(J.GetK(J.Get(self, N.a, ref S[96]), id_43), N.model, ref S[97]), N.visible, ref S[98])) && (J.N(J.M(p_42, N.distanceTo, ref S[102], J.Get(J.GetK(J.Get(self, N.a, ref S[103]), id_43), N.pos, ref S[104]))) < 3.2d))) { return J.O(L3, string.Concat("<span class=\"btn x\">X</span> Talk to ", J.S(J.At(J.M(J.GetK(J.Get(self, N.names, ref S[105]), id_43), N.split, ref S[106], ","), 0d))), J.F0((_22) => J.M(self, N.talk, ref S[107], id_43)));
}
} } }
return Val.Null;
}
public static Val Land_6_interact(Val self, Val p_44) { return (((J.Eq(J.Get(J.Get(self, N.G, ref S[108]), N.level, ref S[109]), J.Get(self, N.lv, ref S[110])) && !J.T(J.Get(J.Get(self, N.G, ref S[111]), N.hang, ref S[112]))) && !J.T(J.Get(self, N.busy, ref S[113]))) ? (J.T(out Val t19, (J.NN(out Val t20, J.Get(self, N.board, ref S[114])) ? J.CS(t20, self, p_44) : default(Val))) ? t19 : J.M(self, N.chat, ref S[115], p_44)) : Val.Null);
}
public static Val Land_6_goals(Val self, Val level_45) { return (J.Eq(level_45, J.Get(self, N.lv, ref S[116])) ? J.O(L4, J.Get(self, N.title, ref S[117]), J.M(J.Get(J.Get(self, N.G, ref S[118]), N.missions, ref S[119]), N.rows, ref S[120], J.Get(self, N.lv, ref S[121]))) : Val.Null);
}
public static Val Land_6_wake(Val self) { _ = J.Set(J.Get(self, N.S, ref S[123]), N.open, ref S[124], 1d);
_ = J.Set(J.Get(self, N.heart, ref S[126]), N.awake, ref S[127], true);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[128]), N.shake, ref S[129], 0.3d);
_ = J.M(J.Get(self, N.G, ref S[130]), N.save, ref S[131]);
return default(Val);
}
public static Val Land_6_tick(Val self, Val dt_46) { Val G_47 = J.Get(self, N.G, ref S[132]);
Val q_48 = J.Get(J.Get(G_47, N.player, ref S[133]), N.pos, ref S[134]);
if ((!J.Eq(J.Get(G_47, N.level, ref S[135]), J.Get(self, N.lv, ref S[136])) && !J.Eq(J.Get(G_47, N.level, ref S[137]), (Val)(("road-" + J.S(J.Get(self, N.lv, ref S[138]))))))) { return (Val)(false);
}
_ = J.Set(self, N.t, ref S[140], J.Add(J.Get(self, N.t, ref S[139]), dt_46));
if ((J.Eq(J.Get(G_47, N.level, ref S[141]), J.Get(self, N.lv, ref S[142])) && !J.T(J.Get(J.Get(self, N.S, ref S[143]), N.met, ref S[144])))) { _ = J.Set(J.Get(self, N.S, ref S[146]), N.met, ref S[147], 1d);
_ = J.M(G_47, N.save, ref S[148]);
}
if ((J.T(J.Get(J.Get(self, N.heart, ref S[149]), N.awake, ref S[150])) && J.Lt(J.Get(J.Get(self, N.heart, ref S[154]), N.wave, ref S[155]), J.Get(self, N.R, ref S[156])))) { _ = J.Set(J.Get(self, N.heart, ref S[162]), N.wave, ref S[163], Lib.Min(J.N(J.Get(self, N.R, ref S[158])), J.N(J.Add(J.Get(J.Get(self, N.heart, ref S[159]), N.wave, ref S[160]), (Val)((J.N(dt_46) * J.Gn(self, N.speed, ref S[161])))))));
}
{ Arr t25 = J.Walk(J.Get(self, N.a, ref S[164])); for (int it25 = 0; it25 < t25.n; it25++) { string id_49 = J.S(t25.a[it25]);
{ Val a_50 = J.GetK(J.Get(self, N.a, ref S[165]), id_49);
if ((J.T(J.Get(a_50, N.move, ref S[166])) || (Lib.Hypot((J.Xn(J.Get(a_50, N.pos, ref S[173]), ref S[174]) - J.Xn(q_48, ref S[175])), (J.Zn(J.Get(a_50, N.pos, ref S[176]), ref S[177]) - J.Zn(q_48, ref S[178]))) < 90d))) { _ = J.M(a_50, N.update, ref S[179], dt_46, G_47);
}
} } }
return (Val)(true);
}
public static Val Land_6_static_fling(Val self, Val pl_51, Val x_52, Val y_53, Val z_54) { _ = J.M(J.Get(pl_51, N.vel, ref S[180]), N.set, ref S[181], x_52, y_53, z_54);
_ = J.Set(pl_51, N.grounded, ref S[182], false);
_ = J.Set(pl_51, N.standingOn, ref S[183], Val.Null);
_ = J.Set(pl_51, N.launched, ref S[184], true);
_ = J.Set(pl_51, N.jumpsUsed, ref S[185], 0d);
_ = J.Set(pl_51, N.airDodged, ref S[186], false);
_ = J.Set(pl_51, N.airDodges, ref S[187], 0d);
_ = J.Set(pl_51, N.gustJumped, ref S[188], false);
_ = J.Set(pl_51, N.pound, ref S[189], 0d);
_ = J.M(pl_51, N.play, ref S[190], "Jump_Start", 0.05d, true, 1.5d);
_ = J.Set(pl_51, N.lockT, ref S[191], 0.18d);
return default(Val);
}
public static Val Land_6_lights(Val self) { return J.A();
}
public static Val Land_6_cast(Val self) { return (Val)(false);
}
public static Val Land_6_fireAt(Val self) { return (Val)(false);
}
public static Val Land_6_waterAt(Val self) { return (Val)(false);
}
public static Val Land_6_solidHit(Val self) { return (Val)(false);
}
public static Val Land_6_targets(Val self) { return default(Val);
}
public static Val Land_6_gust(Val self) { return default(Val);
}
public static Val Land_6_pound(Val self) { return default(Val);
}
public static Val Land_6_smash(Val self) { return default(Val);
}
}
}

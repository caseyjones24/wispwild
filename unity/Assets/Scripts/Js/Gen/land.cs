// Written by unity/tools/translate from src/land.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_land {
static readonly Site[] S = new Site[201];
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
_ = J.Set(self, N.heart, ref S[34], J.O(L1, J.CSN(M_world.P_146_v, default(Val), J.A0().Add(id_8).AddAll(J.Get(o_9, N.heart, ref S[28]))), (J.T(J.Get(J.Get(self, N.S, ref S[29]), N.open, ref S[30])) ? J.Get(o_9, N.R, ref S[31]) : (Val)(0d)), !!J.T(J.Get(J.Get(self, N.S, ref S[32]), N.open, ref S[33]))));
return default(Val);
}
public static Val Land_6_shards(Val self, Val list_10) { Val M_11 = J.Get(J.Get(self, N.G, ref S[35]), N.missions, ref S[36]);
Val st_12 = J.Get(J.Get(self, N.G, ref S[37]), N.state, ref S[38]);
{ Arr t5 = J.It(list_10); for (int it5 = 0; it5 < t5.n; it5++) { Val q_13 = t5.a[it5];
{ string k_14 = string.Concat(J.S(J.Get(self, N.lv, ref S[39])), "-", J.S(J.Get(q_13, N.k, ref S[40])));
_ = J.M(M_11, N.extra, ref S[41], J.Get(self, N.lv, ref S[42]), J.Get(q_13, N.k, ref S[43]), J.Get(q_13, N.name, ref S[44]), (J.T(out Val t6, J.Get(q_13, N.open, ref S[45])) ? t6 : J.F0((_3) => (Val)(true))));
if ((J.T((J.NN(out Val t7, J.Get(st_12, N.solved, ref S[46])) ? J.GetK(t7, ("m-" + k_14)) : default(Val))) && !J.T(J.GetK(J.Get(st_12, N.shards, ref S[47]), k_14)))) { _ = J.M(M_11, N.showShard, ref S[48], J.GetK(J.Get(M_11, N.shards, ref S[49]), k_14), J.Get(q_13, N.at, ref S[50]), true);
}
} } }
return default(Val);
}
public static Val Land_6_people(Val self, Val spots_15) { _ = J.Set(self, N.spot, ref S[51], spots_15);
{ Arr t8 = J.Walk(spots_15); for (int it8 = 0; it8 < t8.n; it8++) { string id_16 = J.S(t8.a[it8]);
{ Val a_17 = J.SetK(J.Get(self, N.a, ref S[56]), id_16, J.New((Val)M_kin.Actor_21, id_16, J.GetK(spots_15, id_16), J.Get(J.Get(self, N.G, ref S[53]), N.scene, ref S[54]), J.Get(self, N.lv, ref S[55])));
_ = J.M(a_17, N.stand, ref S[57]);
} } }
return default(Val);
}
public static Val Land_6_done(Val self, Val k_18) { return (Val)(!!J.T((J.NN(out Val t10, J.Get(J.Get(J.Get(self, N.G, ref S[58]), N.state, ref S[59]), N.solved, ref S[60])) ? J.GetK(t10, string.Concat("m-", J.S(J.Get(self, N.lv, ref S[61])), "-", J.S(k_18))) : default(Val))));
}
public static Val Land_6_win(Val self, Val k_19, Val p_20) { if (J.T(J.M(self, N.done, ref S[62], k_19))) { return default(Val);
}
_ = J.M(J.Get(J.Get(self, N.G, ref S[63]), N.missions, ref S[64]), N.win, ref S[65], J.Get(self, N.lv, ref S[66]), k_19, p_20);
_ = J.M(J.Get(self, N.G, ref S[67]), N.save, ref S[68]);
return default(Val);
}
public static Val Land_6_put(Val self, Val m_21, Val p_22, Val p7_2) { Val ry_23 = J.Def(p7_2) ? p7_2 : (Val)(0d);
_ = J.M(J.Get(m_21, N.position, ref S[69]), N.copy, ref S[70], p_22);
_ = J.Set(J.Get(m_21, N.rotation, ref S[72]), N.y, ref S[73], ry_23);
_ = J.M(J.Get(self, N.props, ref S[74]), N.add, ref S[75], m_21);
return m_21;
}
public static Val Land_6_lamp(Val self, Val pos_24, Val r_25, Val lit_26) { return (Val)J.O0().Put(N.pos, pos_24).Put(N.top, J.M(J.M(pos_24, N.clone, ref S[76]), N.setY, ref S[77], (J.Yn(pos_24, ref S[78]) + 0.4d))).Put(N.lit, lit_26).Put(N.grow, 1d).Put(N.r, r_25).Getter(N.radius, J.F0((self9) => { return (Val)((J.T(J.Get(self9, N.lit, ref S[79])) ? J.Gn(self9, N.r, ref S[80]) : 0d));
})).Put(N.kindle, J.F0((self10) => { _ = J.Set(self10, N.lit, ref S[81], true);
return default(Val);
})).Put(N.update, J.F0((self11) => { return default(Val);
})).Put(N.beacon, J.O(L2, false));
}
public static Val Land_6_call(Val self, Val who_27, Val l_28, Val p12_2) { Val secs_29 = J.Def(p12_2) ? p12_2 : (Val)(4.5d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[82]), N.ui, ref S[83]), N.call, ref S[84], (J.T(out Val t12, (J.NN(out Val t13, J.GetK(J.Get(self, N.names, ref S[85]), who_27)) ? J.At(J.M(t13, N.split, ref S[86], ","), 0d) : default(Val))) ? t12 : who_27), l_28, secs_29);
return default(Val);
}
public static Val Land_6_once(Val self, Val k_30, Val who_31, Val l_32, Val secs_33) { if (J.T(J.GetK(J.Get(self, N.said, ref S[87]), k_30))) { return (Val)(false);
}
_ = J.SetK(J.Get(self, N.said, ref S[89]), k_30, 1d);
_ = J.M(self, N.call, ref S[90], who_31, l_32, secs_33);
return (Val)(true);
}
public static Val Land_6_pick(Val self, Val id_34, Val l_35) { Val n_36 = J.SetK(J.Get(self, N.said, ref S[93]), ("n" + J.S(id_34)), J.Add((J.NN(out Val t16, J.GetK(J.Get(self, N.said, ref S[92]), ("n" + J.S(id_34)))) ? t16 : (Val)((-1d))), (Val)(1d)));
return J.At(l_35, (J.N(n_36) % J.Len(l_35)));
}
public static Val Land_6_at(Val self, Val who_37) { return (J.NN(out Val t17, J.GetK(J.Get(self, N.a, ref S[94]), who_37)) ? J.Get(t17, N.pos, ref S[95]) : default(Val));
}
public static Val Land_6_named(Val self, Val who_38) { return J.GetK(J.Get(self, N.names, ref S[96]), who_38);
}
public static Val Land_6_talk(Val self, Val id_39) { Val act_41 = default(Val);
Val l_40 = J.M(self, N.lines, ref S[97], id_39);
act_41 = J.M(l_40, N.find, ref S[98], J.F1((_18, q_42) => (Val)((J.TypeOf(q_42) == "function"))));
_ = J.M(J.Get(J.Get(self, N.G, ref S[99]), N.ui, ref S[100]), N.say, ref S[101], J.GetK(J.Get(self, N.names, ref S[102]), id_39), J.M(l_40, N.filter, ref S[103], J.F1((_19, q_43) => (Val)(!J.Eq(q_43, act_41)))), J.F0((_20) => (J.NN(out Val t18, act_41) ? J.C(t18) : default(Val))));
return default(Val);
}
public static Val Land_6_chat(Val self, Val p_44) { { Arr t19 = J.Walk(J.Get(self, N.a, ref S[104])); for (int it19 = 0; it19 < t19.n; it19++) { string id_45 = J.S(t19.a[it19]);
{ if ((J.T(J.Get(J.Get(J.GetK(J.Get(self, N.a, ref S[105]), id_45), N.model, ref S[106]), N.visible, ref S[107])) && (J.N(J.M(p_44, N.distanceTo, ref S[111], J.Get(J.GetK(J.Get(self, N.a, ref S[112]), id_45), N.pos, ref S[113]))) < 3.2d))) { return J.O(L3, string.Concat("<span class=\"btn x\">X</span> Talk to ", J.S(J.At(J.M(J.GetK(J.Get(self, N.names, ref S[114]), id_45), N.split, ref S[115], ","), 0d))), J.F0((_22) => J.M(self, N.talk, ref S[116], id_45)));
}
} } }
return Val.Null;
}
public static Val Land_6_interact(Val self, Val p_46) { return (((J.Eq(J.Get(J.Get(self, N.G, ref S[117]), N.level, ref S[118]), J.Get(self, N.lv, ref S[119])) && !J.T(J.Get(J.Get(self, N.G, ref S[120]), N.hang, ref S[121]))) && !J.T(J.Get(self, N.busy, ref S[122]))) ? (J.T(out Val t20, (J.NN(out Val t21, J.Get(self, N.board, ref S[123])) ? J.CS(t21, self, p_46) : default(Val))) ? t20 : J.M(self, N.chat, ref S[124], p_46)) : Val.Null);
}
public static Val Land_6_goals(Val self, Val level_47) { return (J.Eq(level_47, J.Get(self, N.lv, ref S[125])) ? J.O(L4, J.Get(self, N.title, ref S[126]), J.M(J.Get(J.Get(self, N.G, ref S[127]), N.missions, ref S[128]), N.rows, ref S[129], J.Get(self, N.lv, ref S[130]))) : Val.Null);
}
public static Val Land_6_wake(Val self) { _ = J.Set(J.Get(self, N.S, ref S[132]), N.open, ref S[133], 1d);
_ = J.Set(J.Get(self, N.heart, ref S[135]), N.awake, ref S[136], true);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = J.M(J.Get(self, N.G, ref S[137]), N.shake, ref S[138], 0.3d);
_ = J.M(J.Get(self, N.G, ref S[139]), N.save, ref S[140]);
return default(Val);
}
public static Val Land_6_tick(Val self, Val dt_48) { Val G_49 = J.Get(self, N.G, ref S[141]);
Val q_50 = J.Get(J.Get(G_49, N.player, ref S[142]), N.pos, ref S[143]);
if ((!J.Eq(J.Get(G_49, N.level, ref S[144]), J.Get(self, N.lv, ref S[145])) && !J.Eq(J.Get(G_49, N.level, ref S[146]), (Val)(("road-" + J.S(J.Get(self, N.lv, ref S[147]))))))) { return (Val)(false);
}
_ = J.Set(self, N.t, ref S[149], J.Add(J.Get(self, N.t, ref S[148]), dt_48));
if ((J.Eq(J.Get(G_49, N.level, ref S[150]), J.Get(self, N.lv, ref S[151])) && !J.T(J.Get(J.Get(self, N.S, ref S[152]), N.met, ref S[153])))) { _ = J.Set(J.Get(self, N.S, ref S[155]), N.met, ref S[156], 1d);
_ = J.M(G_49, N.save, ref S[157]);
}
if ((J.T(J.Get(J.Get(self, N.heart, ref S[158]), N.awake, ref S[159])) && J.Lt(J.Get(J.Get(self, N.heart, ref S[163]), N.wave, ref S[164]), J.Get(self, N.R, ref S[165])))) { _ = J.Set(J.Get(self, N.heart, ref S[171]), N.wave, ref S[172], Lib.Min(J.N(J.Get(self, N.R, ref S[167])), J.N(J.Add(J.Get(J.Get(self, N.heart, ref S[168]), N.wave, ref S[169]), (Val)((J.N(dt_48) * J.Gn(self, N.speed, ref S[170])))))));
}
{ Arr t26 = J.Walk(J.Get(self, N.a, ref S[173])); for (int it26 = 0; it26 < t26.n; it26++) { string id_51 = J.S(t26.a[it26]);
{ Val a_52 = J.GetK(J.Get(self, N.a, ref S[174]), id_51);
if ((J.T(J.Get(a_52, N.move, ref S[175])) || (Lib.Hypot((J.Xn(J.Get(a_52, N.pos, ref S[182]), ref S[183]) - J.Xn(q_50, ref S[184])), (J.Zn(J.Get(a_52, N.pos, ref S[185]), ref S[186]) - J.Zn(q_50, ref S[187]))) < 90d))) { _ = J.M(a_52, N.update, ref S[188], dt_48, G_49);
}
} } }
return (Val)(true);
}
public static Val Land_6_static_fling(Val self, Val pl_53, Val x_54, Val y_55, Val z_56) { _ = J.M(J.Get(pl_53, N.vel, ref S[189]), N.set, ref S[190], x_54, y_55, z_56);
_ = J.Set(pl_53, N.grounded, ref S[191], false);
_ = J.Set(pl_53, N.standingOn, ref S[192], Val.Null);
_ = J.Set(pl_53, N.launched, ref S[193], true);
_ = J.Set(pl_53, N.jumpsUsed, ref S[194], 0d);
_ = J.Set(pl_53, N.airDodged, ref S[195], false);
_ = J.Set(pl_53, N.airDodges, ref S[196], 0d);
_ = J.Set(pl_53, N.gustJumped, ref S[197], false);
_ = J.Set(pl_53, N.pound, ref S[198], 0d);
_ = J.M(pl_53, N.play, ref S[199], "Jump_Start", 0.05d, true, 1.5d);
_ = J.Set(pl_53, N.lockT, ref S[200], 0.18d);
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

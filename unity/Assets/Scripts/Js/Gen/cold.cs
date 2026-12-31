// Written by unity/tools/translate from src/cold.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_cold {
static readonly Site[] S = new Site[301];
static readonly Lit L0 = new Lit(N.cinder, N.rime, N.clock, N.tide);
static readonly Lit L1 = new Lit(N.name, N.at);
static readonly Lit L2 = new Lit(N.t, N.at, N.lv);
static readonly Lit L3 = new Lit(N.cstreet, N.cinder, N.rime, N.clock, N.tide);
static readonly Lit L4 = new Lit(N.over, N.text);
static readonly Lit L5 = new Lit(N.html, N.act);
public static Val ISA_12;
public static Val DECK_13;
public static readonly Cls Cold_14 = new Cls("Cold");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; ISA_12 = default(Val); DECK_13 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_letters.Init();
M_street.Init();
M_flamerun.Init();
M_toll.Init();
M_deep.Init();
M_kin.Init();
M_levels.Init();
M_world.Init();
M_audio.Init();
Main();
}
static Val Main() { Val self = default(Val);
ISA_12 = J.A(J.A("brannoch", "You did it, then. Come in out of that, both of you. Mind the skates."), J.A("ember", "They're tiny!"), J.A("brannoch", "They're Isa's. My daughter.", "She went skating at the usual time, same as every day. Only the morning was an hour late, so it was still dark, and she couldn't see the thin place.", "Nobody up there ever said why."), J.A("juniper", "She did. It's in letter twenty-six."), J.A("brannoch", "Did she.", "...", "There's something I haven't told anybody. Orrin stopped here, on the way up. Wanted a point put on a hammer."), J.A("ember", "What for?"), J.A("brannoch", "A stuck door.", "I didn't believe it. I did it anyway."), J.A("juniper", "Orrin broke the sun? But Orrin brought the mail. Orrin was the only friend she had."), J.A("brannoch", "I know. I think about it every time I pick up a hammer."));
DECK_13 = J.O(L0, "I'm keeping an eye on the ship. And the lava. Mostly the lava.", "Go on, I'm fine. I've got the blanket. It really is four beds wide.", "Can you hear that howling? That's got to be Gale. Nothing else is that annoyed.", "I don't want to talk about it. Not yet.");
Cold_14.Setup(default(Val));
Cold_14.ctor = (Fn)J.F1(Cold_14_ctor).o;
Cold_14.Method(N.person, J.F3(Cold_14_person));
Cold_14.Method(N.named, J.F1(Cold_14_named));
Cold_14.Method(N.at, J.F1(Cold_14_at));
Cold_14.Getter(N.on, J.F0(Cold_14_get_on));
Cold_14.Method(N.berth, J.F1(Cold_14_berth));
Cold_14.Method(N.spawnAt, J.F1(Cold_14_spawnAt));
Cold_14.Method(N.next, J.F0(Cold_14_next));
Cold_14.Getter(N.isa, J.F0(Cold_14_get_isa));
Cold_14.Method(N.talk, J.F1(Cold_14_talk));
Cold_14.Method(N.stand, J.F3(Cold_14_stand));
Cold_14.Method(N.aboard, J.F0(Cold_14_aboard));
Cold_14.Method(N.chat, J.F1(Cold_14_chat));
Cold_14.Method(N.heard, J.F0(Cold_14_heard));
Cold_14.Method(N.tells, J.F1(Cold_14_tells));
Cold_14.Method(N.letter, J.F1(Cold_14_letter));
Cold_14.Method(N.arrive, J.F1(Cold_14_arrive));
Cold_14.Method(N.fireAt, J.F0(Cold_14_fireAt));
Cold_14.Method(N.waterAt, J.F0(Cold_14_waterAt));
Cold_14.Method(N.solidHit, J.F0(Cold_14_solidHit));
Cold_14.Method(N.targets, J.F0(Cold_14_targets));
Cold_14.Method(N.gust, J.F0(Cold_14_gust));
Cold_14.Method(N.pound, J.F0(Cold_14_pound));
Cold_14.Method(N.interact, J.F1(Cold_14_interact));
Cold_14.Method(N.update, J.F1(Cold_14_update));
return default(Val);
}
public static Val Cold_14_ctor(Val self, Val G_15) { _ = J.Set(self, N.G, ref S[0], G_15);
_ = J.Set(self, N.S, ref S[6], J.Set(J.Get(G_15, N.state, ref S[4]), N.cold, ref S[5], (Val)J.O0().Put(N.letters, 0d).Put(N.met, (Val)J.O0()).Spread((J.T(out Val t2, J.Get(J.Get(G_15, N.state, ref S[2]), N.cold, ref S[3])) ? t2 : (Val)J.O0()))));
_ = J.Set(self, N.people, ref S[7], (Val)J.O0());
_ = J.Set(self, N.said, ref S[8], (Val)J.O0());
_ = J.Set(self, N.street, ref S[10], J.Set(G_15, N.street, ref S[9], J.New((Val)M_street.Street_24, G_15)));
_ = J.M(self, N.person, ref S[11], "nan", "The old woman on the step", J.F0((_2) => J.Get(J.Get(J.Get(self, N.street, ref S[12]), N.nan, ref S[13]), N.pos, ref S[14])));
_ = J.M(self, N.person, ref S[15], "ferro", "Ferro, the glassblower", J.F0((_3) => J.Get(J.Get(J.Get(self, N.street, ref S[16]), N.ferro, ref S[17]), N.pos, ref S[18])));
_ = J.Set(self, N.june, ref S[20], J.New((Val)M_kin.Actor_24, "juniper", M_world.P_148((Val)("rime"), 0d, 40d, 0d), J.Get(G_15, N.scene, ref S[19]), "rime"));
_ = J.M(J.Get(J.Get(self, N.june, ref S[21]), N.person, ref S[22]), N.wear, ref S[23], J.M(J.Get(J.Get(G_15, N.lands, ref S[24]), N.holl, ref S[25]), N.coat, ref S[26]));
_ = J.Set(J.Get(J.Get(self, N.june, ref S[29]), N.model, ref S[30]), N.visible, ref S[31], false);
_ = J.M(self, N.person, ref S[32], "juniper", "Juniper", J.F0((_4) => (J.T(J.Get(J.Get(J.Get(self, N.june, ref S[33]), N.model, ref S[34]), N.visible, ref S[35])) ? J.Get(J.Get(self, N.june, ref S[36]), N.pos, ref S[37]) : J.M(J.Get(G_15, N.loss, ref S[38]), N.at, ref S[39], "juniper"))));
_ = J.M(self, N.person, ref S[40], "brannoch", "Brannoch, the smith", J.F0((_5) => J.Get(J.Get(J.Get(J.Get(G_15, N.folk, ref S[41]), N.people, ref S[42]), N.brannoch, ref S[43]), N.pos, ref S[44])));
_ = J.Set(self, N.flame, ref S[46], J.Set(G_15, N.flame, ref S[45], J.New((Val)M_flamerun.FlameRun_14, G_15)));
_ = J.M(J.Get(G_15, N.extras, ref S[47]), N.push, ref S[48], J.Get(self, N.flame, ref S[49]));
_ = J.Set(self, N.toll, ref S[51], J.Set(G_15, N.toll, ref S[50], J.New((Val)M_toll.Toll_20, G_15)));
_ = J.M(J.Get(G_15, N.extras, ref S[52]), N.push, ref S[53], J.Get(self, N.toll, ref S[54]));
_ = J.Set(self, N.deep, ref S[56], J.Set(G_15, N.deep, ref S[55], J.New((Val)M_deep.Deep_29, G_15)));
_ = J.M(J.Get(G_15, N.extras, ref S[57]), N.push, ref S[58], J.Get(self, N.deep, ref S[59]));
_ = J.Set(J.Get(J.Get(G_15, N.voyage, ref S[64]), N.moors, ref S[65]), N.cbow, ref S[66], J.M(J.Get(self, N.deep, ref S[62]), N.moor, ref S[63]));
_ = J.M(self, N.person, ref S[67], "orrin", "Orrin", J.F0((_6) => (J.T(J.Get(J.Get(J.Get(J.Get(self, N.deep, ref S[68]), N.orrin, ref S[69]), N.model, ref S[70]), N.visible, ref S[71])) ? J.Get(J.Get(J.Get(self, N.deep, ref S[72]), N.orrin, ref S[73]), N.pos, ref S[74]) : Val.Null)));
_ = J.M(J.Get(G_15, N.extras, ref S[75]), N.push, ref S[76], J.Get(self, N.street, ref S[77]));
return default(Val);
}
public static Val Cold_14_person(Val self, Val id_16, Val name_17, Val at_18) { _ = J.SetK(J.Get(self, N.people, ref S[79]), id_16, J.O(L1, name_17, at_18));
return default(Val);
}
public static Val Cold_14_named(Val self, Val who_19) { return (J.NN(out Val t6, J.GetK(J.Get(self, N.people, ref S[80]), who_19)) ? J.Get(t6, N.name, ref S[81]) : default(Val));
}
public static Val Cold_14_at(Val self, Val who_20) { if ((J.Eq(who_20, (Val)("lark")) && J.T(J.Get(J.Get(J.Get(J.Get(self, N.deep, ref S[82]), N.lark, ref S[83]), N.model, ref S[84]), N.visible, ref S[85])))) { return J.Get(J.Get(J.Get(self, N.deep, ref S[86]), N.lark, ref S[87]), N.pos, ref S[88]);
}
return (J.T(out Val t7, (J.NN(out Val t8, J.GetK(J.Get(self, N.people, ref S[89]), who_20)) ? J.M(t8, N.at, ref S[90]) : default(Val))) ? t7 : Val.Null);
}
public static Val Cold_14_get_on(Val self) { return J.M(J.Get(J.Get(self, N.G, ref S[91]), N.loss, ref S[92]), N.gone, ref S[93]);
}
public static Val Cold_14_berth(Val self, Val w_21) { return (J.T(J.Get(w_21, N.berth, ref S[94])) ? J.Get(w_21, N.berth, ref S[95]) : ((J.Eq(J.Get(w_21, N.id, ref S[96]), (Val)("cinder")) && J.T(J.Get(J.Get(self, N.street, ref S[97]), N.on, ref S[98]))) ? (Val)("cstreet") : ((J.Eq(J.Get(w_21, N.id, ref S[99]), (Val)("tide")) && J.T(J.M(J.Get(self, N.deep, ref S[100]), N.crossing, ref S[101]))) ? (Val)("cbow") : J.Get(w_21, N.home, ref S[102]))));
}
public static Val Cold_14_spawnAt(Val self, Val id_22) { return ((J.T(J.M(J.Get(J.Get(self, N.G, ref S[103]), N.dawn, ref S[104]), N.spawnAt, ref S[105])) || J.Eq(id_22, (Val)("cinder"))) ? J.M(J.Get(self, N.street, ref S[106]), N.spawnAt, ref S[107]) : Val.Null);
}
public static Val Cold_14_next(Val self) { Val G_23 = J.Get(self, N.G, ref S[108]);
return (J.T(out Val t9, (J.T(out Val t10, (J.T(out Val t11, (J.T(out Val t12, J.M(J.Get(self, N.street, ref S[109]), N.next, ref S[110])) ? t12 : J.M(J.Get(self, N.flame, ref S[111]), N.next, ref S[112]))) ? t11 : J.M(J.Get(self, N.toll, ref S[113]), N.next, ref S[114]))) ? t10 : J.M(J.Get(self, N.deep, ref S[115]), N.next, ref S[116]))) ? t9 : ((J.T(J.Get(self, N.isa, ref S[117])) && J.Eq(J.Get(G_23, N.level, ref S[118]), (Val)("rime"))) ? J.O(L2, (J.T(J.M(J.Get(G_23, N.folk, ref S[119]), N.done, ref S[120], "brannoch")) ? "Get warm at Brannoch's" : "Thaw Brannoch's door"), J.Get(J.Get(J.Get(J.Get(G_23, N.folk, ref S[121]), N.people, ref S[122]), N.brannoch, ref S[123]), N.pos, ref S[124]), "rime") : Val.Null));
}
public static Val Cold_14_get_isa(Val self) { return (J.T(out Val t13, (J.T(out Val t14, J.Get(self, N.on, ref S[125])) ? (Val)(!!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[126]), N.state, ref S[127]), N.heart10, ref S[128]))) : t14)) ? (Val)(!J.T(J.Get(J.Get(self, N.S, ref S[129]), N.isa, ref S[130]))) : t13);
}
public static Val Cold_14_talk(Val self, Val id_24) { Val G_25 = default(Val);
G_25 = J.Get(self, N.G, ref S[131]);
if (((!J.Eq(id_24, (Val)("brannoch")) || !J.T(J.Get(self, N.isa, ref S[132]))) || !J.T(J.M(J.Get(G_25, N.folk, ref S[133]), N.done, ref S[134], "brannoch")))) { return (Val)(false);
}
Val b_26 = J.Get(J.Get(J.Get(J.Get(G_25, N.folk, ref S[135]), N.people, ref S[136]), N.brannoch, ref S[137]), N.pos, ref S[138]);
Val p_27 = J.Get(J.Get(G_25, N.player, ref S[139]), N.pos, ref S[140]);
Val d_28 = J.M((Val)new Three.Vector3((J.Xn(p_27, ref S[141]) - J.Xn(b_26, ref S[142])), 0d, (J.Zn(p_27, ref S[143]) - J.Zn(b_26, ref S[144]))), N.normalize, ref S[145]);
_ = J.M(self, N.stand, ref S[146], (Val)new Three.Vector3((J.Xn(p_27, ref S[147]) + (J.Zn(d_28, ref S[148]) * 1.7d)), J.Y(p_27, ref S[149]), (J.Zn(p_27, ref S[150]) - (J.Xn(d_28, ref S[151]) * 1.7d))), b_26, "rime");
_ = J.Set(self, N.held, ref S[152], 1d);
_ = J.M(J.Get(G_25, N.story, ref S[153]), N.scene, ref S[154], ISA_12, J.F0((_16) => { _ = J.Set(J.Get(self, N.S, ref S[156]), N.isa, ref S[157], 1d);
_ = J.Set(self, N.held, ref S[158], 0d);
_ = J.M(G_25, N.save, ref S[159]);
_ = J.M(J.Get(G_25, N.ui, ref S[160]), N.objective, ref S[161], (J.T(out Val t16, (J.NN(out Val t17, J.M(J.Get(G_25, N.atlas, ref S[162]), N.next, ref S[163])) ? J.Get(t17, N.t, ref S[164]) : default(Val))) ? t16 : (Val)("Sail on to Clockroot")), 14d);
return default(Val);
}));
return (Val)(true);
}
public static Val Cold_14_stand(Val self, Val p_29, Val look_30, Val lv_31) { Val a_32 = J.Get(self, N.june, ref S[165]);
_ = J.M(J.Get(a_32, N.pos, ref S[166]), N.copy, ref S[167], p_29);
_ = J.Set(a_32, N.yaw, ref S[172], Lib.Atan2((J.Xn(look_30, ref S[168]) - J.Xn(p_29, ref S[169])), (J.Zn(look_30, ref S[170]) - J.Zn(p_29, ref S[171]))));
_ = J.Set(a_32, N.lv, ref S[173], lv_31);
_ = J.Set(J.Get(J.Get(a_32, N.model, ref S[176]), N.userData, ref S[177]), N.level, ref S[178], lv_31);
_ = J.Set(a_32, N.watch, ref S[179], false);
_ = J.Set(J.Get(a_32, N.model, ref S[181]), N.visible, ref S[182], true);
_ = J.M(J.Get(J.Get(a_32, N.model, ref S[183]), N.position, ref S[184]), N.copy, ref S[185], p_29);
_ = J.M(a_32, N.play, ref S[186], "Idle");
_ = M_levels.placeNew_13(J.Get(a_32, N.model, ref S[187]));
return default(Val);
}
public static Val Cold_14_aboard(Val self) { Val G_33 = J.Get(self, N.G, ref S[188]);
Val V_34 = J.Get(G_33, N.voyage, ref S[189]);
Val a_35 = J.Get(self, N.june, ref S[190]);
Val w_36 = J.GetK(J.O(L3, "cinder", "cinder", "rime", "clock", "tide"), J.Get(V_34, N.at, ref S[191]));
Val here_37 = (J.T(out Val t20, (J.T(out Val t21, (J.T(out Val t22, J.Get(self, N.on, ref S[192])) ? (Val)(!!J.T(w_36)) : t22)) ? J.Get(J.Get(V_34, N.ship, ref S[193]), N.visible, ref S[194]) : t21)) ? (Val)(!J.T(J.Get(V_34, N.travel, ref S[195]))) : t20);
if (J.T(J.Get(self, N.held, ref S[196]))) { return default(Val);
}
if (J.T(J.Get(J.Get(J.Get(self, N.G, ref S[197]), N.dawn, ref S[198]), N.night, ref S[199]))) { return default(Val);
}
_ = J.Set(J.Get(a_35, N.model, ref S[205]), N.visible, ref S[206], (J.T(out Val t24, here_37) ? (Val)(J.Eq(J.Get(G_33, N.level, ref S[201]), J.Get(J.Get(J.Get(V_34, N.ship, ref S[202]), N.userData, ref S[203]), N.level, ref S[204]))) : t24));
if (!J.T(J.Get(J.Get(a_35, N.model, ref S[207]), N.visible, ref S[208]))) { return default(Val);
}
Val q_38 = J.M(V_34, N.deckAt, ref S[209], 1.3d, 1.6d);
if ((!J.Eq(J.Get(a_35, N.lv, ref S[210]), J.Get(G_33, N.level, ref S[211])) || (J.N(J.M(J.Get(a_35, N.pos, ref S[214]), N.distanceTo, ref S[215], q_38)) > 1d))) { _ = J.M(self, N.stand, ref S[216], q_38, J.Get(J.Get(G_33, N.player, ref S[217]), N.pos, ref S[218]), J.Get(G_33, N.level, ref S[219]));
}
_ = J.Set(a_35, N.watch, ref S[220], true);
_ = J.M(J.Get(a_35, N.pos, ref S[221]), N.copy, ref S[222], q_38);
_ = J.Set(a_35, N.w, ref S[223], w_36);
return default(Val);
}
public static Val Cold_14_chat(Val self, Val line_39) { Val G_40 = J.Get(self, N.G, ref S[224]);
Val k_41 = (J.T(out Val t25, J.Get(J.Get(self, N.S, ref S[225]), N.box, ref S[226])) ? t25 : (Val)(0d));
Val l_42 = J.GetK(M_letters.BOX_2, k_41);
string key_43 = ("c" + J.S(line_39));
if ((!J.T(J.GetK(J.Get(self, N.said, ref S[227]), key_43)) || !J.T(l_42))) { _ = J.SetK(J.Get(self, N.said, ref S[229]), key_43, 1d);
_ = J.M(J.Get(G_40, N.ui, ref S[230]), N.say, ref S[231], "Juniper", J.A(line_39));
return default(Val);
}
_ = J.Set(J.Get(self, N.S, ref S[233]), N.box, ref S[234], J.Add(k_41, (Val)(1d)));
_ = J.M(J.Get(G_40, N.ui, ref S[235]), N.say, ref S[236], string.Concat("Juniper reads letter ", J.S(J.At(l_42, 0d))), J.A(J.At(l_42, 1d)));
_ = J.M(G_40, N.save, ref S[237]);
return default(Val);
}
public static Val Cold_14_heard(Val self) { Val o_44 = J.A();
{ Arr t28 = J.Walk(M_letters.LETTERS_1); for (int it28 = 0; it28 < t28.n; it28++) { string w_45 = J.S(t28.a[it28]);
{ if ((J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[238]), N.met, ref S[239]), w_45)) || J.T(J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[240]), N.state, ref S[241]), N.story, ref S[242]), N.pages, ref S[243]), w_45)))) { _ = J.M(o_44, N.push, ref S[244], J.GetK(M_letters.LETTERS_1, w_45));
}
} } }
{ double i_46 = 0d;
for (; (i_46 < J.N((J.T(out Val t30, J.Get(J.Get(self, N.S, ref S[247]), N.box, ref S[248])) ? t30 : (Val)(0d)))); i_46++) { { _ = J.M(o_44, N.push, ref S[249], J.At(M_letters.BOX_2, i_46));
} } }
return J.M(o_44, N.sort, ref S[250], J.F2((_21, a_47, b_48) => (Val)((J.N(J.At(a_47, 0d)) - J.N(J.At(b_48, 0d))))));
}
public static Val Cold_14_tells(Val self, Val lv_49) { return (J.T(out Val t31, (J.T(out Val t32, J.Get(self, N.on, ref S[251])) ? J.M(J.A("cinder", "rime", "clock", "tide"), N.includes, ref S[252], lv_49) : t32)) ? (Val)(!J.T(J.GetK(J.Get(J.Get(self, N.G, ref S[253]), N.state, ref S[254]), J.GetK(J.O(L0, "heart6", "heart10", "heart11", "heart12"), lv_49)))) : t31);
}
public static Val Cold_14_letter(Val self, Val w_50) { Val l_51 = (J.T(out Val t33, (J.T(out Val t34, J.Get(self, N.on, ref S[255])) ? (Val)(!J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[256]), N.met, ref S[257]), J.Get(w_50, N.id, ref S[258])))) : t34)) ? J.GetK(M_letters.LETTERS_1, J.Get(w_50, N.id, ref S[259])) : t33);
if (!J.T(l_51)) { return Val.Null;
}
_ = J.SetK(J.Get(J.Get(self, N.S, ref S[263]), N.met, ref S[264]), J.Get(w_50, N.id, ref S[262]), 1d);
return J.O(L4, string.Concat("Juniper reads you letter ", J.S(J.At(l_51, 0d))), J.At(l_51, 1d));
}
public static Val Cold_14_arrive(Val self, Val w_52) { Val G_53 = J.Get(self, N.G, ref S[265]);
if (J.T(J.Get(w_52, N.own, ref S[266]))) { _ = J.M(J.Get(G_53, N.dawn, ref S[267]), N.arrive, ref S[268], w_52);
return (Val)(true);
}
if ((J.Eq(J.Get(w_52, N.id, ref S[269]), (Val)("cinder")) && J.T(J.Get(J.Get(self, N.street, ref S[270]), N.on, ref S[271])))) { _ = J.Set(J.Get(J.Get(G_53, N.state, ref S[274]), N.seen, ref S[275]), N.cinder, ref S[276], 1d);
_ = J.M(J.Get(G_53, N.ui, ref S[277]), N.call, ref S[278], "Juniper", "It's hot. Why is it so hot? Are those people waving, or running?", 5d);
return (Val)(true);
}
if ((J.Eq(J.Get(w_52, N.id, ref S[279]), (Val)("tide")) && J.T(J.M(J.Get(self, N.deep, ref S[280]), N.crossing, ref S[281])))) { _ = J.M(J.Get(self, N.deep, ref S[282]), N.meet, ref S[283]);
return (Val)(true);
}
return (Val)(false);
}
public static Val Cold_14_fireAt(Val self) { return (Val)(false);
}
public static Val Cold_14_waterAt(Val self) { return (Val)(false);
}
public static Val Cold_14_solidHit(Val self) { return (Val)(false);
}
public static Val Cold_14_targets(Val self) { return default(Val);
}
public static Val Cold_14_gust(Val self) { return default(Val);
}
public static Val Cold_14_pound(Val self) { return default(Val);
}
public static Val Cold_14_interact(Val self, Val p_54) { Val a_55 = default(Val);
a_55 = J.Get(self, N.june, ref S[284]);
return (((J.T(J.Get(J.Get(a_55, N.model, ref S[285]), N.visible, ref S[286])) && !J.T(J.Get(self, N.held, ref S[287]))) && (J.N(J.M(p_54, N.distanceTo, ref S[290], J.Get(a_55, N.pos, ref S[291]))) < 2.6d)) ? J.O(L5, "<span class=\"btn x\">X</span> Talk to Juniper", J.F0((_32) => J.M(self, N.chat, ref S[292], J.GetK(DECK_13, J.Get(a_55, N.w, ref S[293]))))) : Val.Null);
}
public static Val Cold_14_update(Val self, Val dt_56) { _ = J.M(self, N.aboard, ref S[294]);
if (J.T(J.Get(J.Get(J.Get(self, N.june, ref S[295]), N.model, ref S[296]), N.visible, ref S[297]))) { _ = J.M(J.Get(self, N.june, ref S[298]), N.update, ref S[299], dt_56, J.Get(self, N.G, ref S[300]));
}
return default(Val);
}
}
}

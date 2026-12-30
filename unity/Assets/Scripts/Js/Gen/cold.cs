// Written by unity/tools/translate from src/cold.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_cold {
static readonly Site[] S = new Site[290];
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
_ = J.Set(self, N.june, ref S[20], J.New((Val)M_kin.Actor_24, "juniper", M_world.P_147((Val)("rime"), 0d, 40d, 0d), J.Get(G_15, N.scene, ref S[19]), "rime"));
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
public static Val Cold_14_berth(Val self, Val w_21) { return ((J.Eq(J.Get(w_21, N.id, ref S[94]), (Val)("cinder")) && J.T(J.Get(J.Get(self, N.street, ref S[95]), N.on, ref S[96]))) ? (Val)("cstreet") : ((J.Eq(J.Get(w_21, N.id, ref S[97]), (Val)("tide")) && J.T(J.M(J.Get(self, N.deep, ref S[98]), N.crossing, ref S[99]))) ? (Val)("cbow") : J.Get(w_21, N.home, ref S[100])));
}
public static Val Cold_14_spawnAt(Val self, Val id_22) { return (J.Eq(id_22, (Val)("cinder")) ? J.M(J.Get(self, N.street, ref S[101]), N.spawnAt, ref S[102]) : Val.Null);
}
public static Val Cold_14_next(Val self) { Val G_23 = J.Get(self, N.G, ref S[103]);
return (J.T(out Val t9, (J.T(out Val t10, (J.T(out Val t11, (J.T(out Val t12, J.M(J.Get(self, N.street, ref S[104]), N.next, ref S[105])) ? t12 : J.M(J.Get(self, N.flame, ref S[106]), N.next, ref S[107]))) ? t11 : J.M(J.Get(self, N.toll, ref S[108]), N.next, ref S[109]))) ? t10 : J.M(J.Get(self, N.deep, ref S[110]), N.next, ref S[111]))) ? t9 : ((J.T(J.Get(self, N.isa, ref S[112])) && J.Eq(J.Get(G_23, N.level, ref S[113]), (Val)("rime"))) ? J.O(L2, (J.T(J.M(J.Get(G_23, N.folk, ref S[114]), N.done, ref S[115], "brannoch")) ? "Get warm at Brannoch's" : "Thaw Brannoch's door"), J.Get(J.Get(J.Get(J.Get(G_23, N.folk, ref S[116]), N.people, ref S[117]), N.brannoch, ref S[118]), N.pos, ref S[119]), "rime") : Val.Null));
}
public static Val Cold_14_get_isa(Val self) { return (J.T(out Val t13, (J.T(out Val t14, J.Get(self, N.on, ref S[120])) ? (Val)(!!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[121]), N.state, ref S[122]), N.heart10, ref S[123]))) : t14)) ? (Val)(!J.T(J.Get(J.Get(self, N.S, ref S[124]), N.isa, ref S[125]))) : t13);
}
public static Val Cold_14_talk(Val self, Val id_24) { Val G_25 = default(Val);
G_25 = J.Get(self, N.G, ref S[126]);
if (((!J.Eq(id_24, (Val)("brannoch")) || !J.T(J.Get(self, N.isa, ref S[127]))) || !J.T(J.M(J.Get(G_25, N.folk, ref S[128]), N.done, ref S[129], "brannoch")))) { return (Val)(false);
}
Val b_26 = J.Get(J.Get(J.Get(J.Get(G_25, N.folk, ref S[130]), N.people, ref S[131]), N.brannoch, ref S[132]), N.pos, ref S[133]);
Val p_27 = J.Get(J.Get(G_25, N.player, ref S[134]), N.pos, ref S[135]);
Val d_28 = J.M((Val)new Three.Vector3((J.Xn(p_27, ref S[136]) - J.Xn(b_26, ref S[137])), 0d, (J.Zn(p_27, ref S[138]) - J.Zn(b_26, ref S[139]))), N.normalize, ref S[140]);
_ = J.M(self, N.stand, ref S[141], (Val)new Three.Vector3((J.Xn(p_27, ref S[142]) + (J.Zn(d_28, ref S[143]) * 1.7d)), J.Y(p_27, ref S[144]), (J.Zn(p_27, ref S[145]) - (J.Xn(d_28, ref S[146]) * 1.7d))), b_26, "rime");
_ = J.Set(self, N.held, ref S[147], 1d);
_ = J.M(J.Get(G_25, N.story, ref S[148]), N.scene, ref S[149], ISA_12, J.F0((_16) => { _ = J.Set(J.Get(self, N.S, ref S[151]), N.isa, ref S[152], 1d);
_ = J.Set(self, N.held, ref S[153], 0d);
_ = J.M(G_25, N.save, ref S[154]);
_ = J.M(J.Get(G_25, N.ui, ref S[155]), N.objective, ref S[156], (J.T(out Val t16, (J.NN(out Val t17, J.M(J.Get(G_25, N.atlas, ref S[157]), N.next, ref S[158])) ? J.Get(t17, N.t, ref S[159]) : default(Val))) ? t16 : (Val)("Sail on to Clockroot")), 14d);
return default(Val);
}));
return (Val)(true);
}
public static Val Cold_14_stand(Val self, Val p_29, Val look_30, Val lv_31) { Val a_32 = J.Get(self, N.june, ref S[160]);
_ = J.M(J.Get(a_32, N.pos, ref S[161]), N.copy, ref S[162], p_29);
_ = J.Set(a_32, N.yaw, ref S[167], Lib.Atan2((J.Xn(look_30, ref S[163]) - J.Xn(p_29, ref S[164])), (J.Zn(look_30, ref S[165]) - J.Zn(p_29, ref S[166]))));
_ = J.Set(a_32, N.lv, ref S[168], lv_31);
_ = J.Set(J.Get(J.Get(a_32, N.model, ref S[171]), N.userData, ref S[172]), N.level, ref S[173], lv_31);
_ = J.Set(a_32, N.watch, ref S[174], false);
_ = J.Set(J.Get(a_32, N.model, ref S[176]), N.visible, ref S[177], true);
_ = J.M(J.Get(J.Get(a_32, N.model, ref S[178]), N.position, ref S[179]), N.copy, ref S[180], p_29);
_ = J.M(a_32, N.play, ref S[181], "Idle");
_ = M_levels.placeNew_13(J.Get(a_32, N.model, ref S[182]));
return default(Val);
}
public static Val Cold_14_aboard(Val self) { Val G_33 = J.Get(self, N.G, ref S[183]);
Val V_34 = J.Get(G_33, N.voyage, ref S[184]);
Val a_35 = J.Get(self, N.june, ref S[185]);
Val w_36 = J.GetK(J.O(L3, "cinder", "cinder", "rime", "clock", "tide"), J.Get(V_34, N.at, ref S[186]));
Val here_37 = (J.T(out Val t20, (J.T(out Val t21, (J.T(out Val t22, J.Get(self, N.on, ref S[187])) ? (Val)(!!J.T(w_36)) : t22)) ? J.Get(J.Get(V_34, N.ship, ref S[188]), N.visible, ref S[189]) : t21)) ? (Val)(!J.T(J.Get(V_34, N.travel, ref S[190]))) : t20);
if (J.T(J.Get(self, N.held, ref S[191]))) { return default(Val);
}
_ = J.Set(J.Get(a_35, N.model, ref S[197]), N.visible, ref S[198], (J.T(out Val t24, here_37) ? (Val)(J.Eq(J.Get(G_33, N.level, ref S[193]), J.Get(J.Get(J.Get(V_34, N.ship, ref S[194]), N.userData, ref S[195]), N.level, ref S[196]))) : t24));
if (!J.T(J.Get(J.Get(a_35, N.model, ref S[199]), N.visible, ref S[200]))) { return default(Val);
}
Val q_38 = J.M(V_34, N.deckAt, ref S[201], 1.3d, 1.6d);
if ((!J.Eq(J.Get(a_35, N.lv, ref S[202]), J.Get(G_33, N.level, ref S[203])) || (J.N(J.M(J.Get(a_35, N.pos, ref S[206]), N.distanceTo, ref S[207], q_38)) > 1d))) { _ = J.M(self, N.stand, ref S[208], q_38, J.Get(J.Get(G_33, N.player, ref S[209]), N.pos, ref S[210]), J.Get(G_33, N.level, ref S[211]));
}
_ = J.Set(a_35, N.watch, ref S[212], true);
_ = J.M(J.Get(a_35, N.pos, ref S[213]), N.copy, ref S[214], q_38);
_ = J.Set(a_35, N.w, ref S[215], w_36);
return default(Val);
}
public static Val Cold_14_chat(Val self, Val line_39) { Val G_40 = J.Get(self, N.G, ref S[216]);
Val k_41 = (J.T(out Val t25, J.Get(J.Get(self, N.S, ref S[217]), N.box, ref S[218])) ? t25 : (Val)(0d));
Val l_42 = J.GetK(M_letters.BOX_2, k_41);
string key_43 = ("c" + J.S(line_39));
if ((!J.T(J.GetK(J.Get(self, N.said, ref S[219]), key_43)) || !J.T(l_42))) { _ = J.SetK(J.Get(self, N.said, ref S[221]), key_43, 1d);
_ = J.M(J.Get(G_40, N.ui, ref S[222]), N.say, ref S[223], "Juniper", J.A(line_39));
return default(Val);
}
_ = J.Set(J.Get(self, N.S, ref S[225]), N.box, ref S[226], J.Add(k_41, (Val)(1d)));
_ = J.M(J.Get(G_40, N.ui, ref S[227]), N.say, ref S[228], string.Concat("Juniper reads letter ", J.S(J.At(l_42, 0d))), J.A(J.At(l_42, 1d)));
_ = J.M(G_40, N.save, ref S[229]);
return default(Val);
}
public static Val Cold_14_heard(Val self) { Val o_44 = J.A();
{ Arr t28 = J.Walk(M_letters.LETTERS_1); for (int it28 = 0; it28 < t28.n; it28++) { string w_45 = J.S(t28.a[it28]);
{ if ((J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[230]), N.met, ref S[231]), w_45)) || J.T(J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[232]), N.state, ref S[233]), N.story, ref S[234]), N.pages, ref S[235]), w_45)))) { _ = J.M(o_44, N.push, ref S[236], J.GetK(M_letters.LETTERS_1, w_45));
}
} } }
{ double i_46 = 0d;
for (; (i_46 < J.N((J.T(out Val t30, J.Get(J.Get(self, N.S, ref S[239]), N.box, ref S[240])) ? t30 : (Val)(0d)))); i_46++) { { _ = J.M(o_44, N.push, ref S[241], J.At(M_letters.BOX_2, i_46));
} } }
return J.M(o_44, N.sort, ref S[242], J.F2((_21, a_47, b_48) => (Val)((J.N(J.At(a_47, 0d)) - J.N(J.At(b_48, 0d))))));
}
public static Val Cold_14_tells(Val self, Val lv_49) { return (J.T(out Val t31, (J.T(out Val t32, J.Get(self, N.on, ref S[243])) ? J.M(J.A("cinder", "rime", "clock", "tide"), N.includes, ref S[244], lv_49) : t32)) ? (Val)(!J.T(J.GetK(J.Get(J.Get(self, N.G, ref S[245]), N.state, ref S[246]), J.GetK(J.O(L0, "heart6", "heart10", "heart11", "heart12"), lv_49)))) : t31);
}
public static Val Cold_14_letter(Val self, Val w_50) { Val l_51 = (J.T(out Val t33, (J.T(out Val t34, J.Get(self, N.on, ref S[247])) ? (Val)(!J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[248]), N.met, ref S[249]), J.Get(w_50, N.id, ref S[250])))) : t34)) ? J.GetK(M_letters.LETTERS_1, J.Get(w_50, N.id, ref S[251])) : t33);
if (!J.T(l_51)) { return Val.Null;
}
_ = J.SetK(J.Get(J.Get(self, N.S, ref S[255]), N.met, ref S[256]), J.Get(w_50, N.id, ref S[254]), 1d);
return J.O(L4, string.Concat("Juniper reads you letter ", J.S(J.At(l_51, 0d))), J.At(l_51, 1d));
}
public static Val Cold_14_arrive(Val self, Val w_52) { Val G_53 = J.Get(self, N.G, ref S[257]);
if ((J.Eq(J.Get(w_52, N.id, ref S[258]), (Val)("cinder")) && J.T(J.Get(J.Get(self, N.street, ref S[259]), N.on, ref S[260])))) { _ = J.Set(J.Get(J.Get(G_53, N.state, ref S[263]), N.seen, ref S[264]), N.cinder, ref S[265], 1d);
_ = J.M(J.Get(G_53, N.ui, ref S[266]), N.call, ref S[267], "Juniper", "It's hot. Why is it so hot? Are those people waving, or running?", 5d);
return (Val)(true);
}
if ((J.Eq(J.Get(w_52, N.id, ref S[268]), (Val)("tide")) && J.T(J.M(J.Get(self, N.deep, ref S[269]), N.crossing, ref S[270])))) { _ = J.M(J.Get(self, N.deep, ref S[271]), N.meet, ref S[272]);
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
a_55 = J.Get(self, N.june, ref S[273]);
return (((J.T(J.Get(J.Get(a_55, N.model, ref S[274]), N.visible, ref S[275])) && !J.T(J.Get(self, N.held, ref S[276]))) && (J.N(J.M(p_54, N.distanceTo, ref S[279], J.Get(a_55, N.pos, ref S[280]))) < 2.6d)) ? J.O(L5, "<span class=\"btn x\">X</span> Talk to Juniper", J.F0((_32) => J.M(self, N.chat, ref S[281], J.GetK(DECK_13, J.Get(a_55, N.w, ref S[282]))))) : Val.Null);
}
public static Val Cold_14_update(Val self, Val dt_56) { _ = J.M(self, N.aboard, ref S[283]);
if (J.T(J.Get(J.Get(J.Get(self, N.june, ref S[284]), N.model, ref S[285]), N.visible, ref S[286]))) { _ = J.M(J.Get(self, N.june, ref S[287]), N.update, ref S[288], dt_56, J.Get(self, N.G, ref S[289]));
}
return default(Val);
}
}
}

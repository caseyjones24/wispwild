// Written by unity/tools/translate from src/cold.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_cold {
static readonly Site[] S = new Site[216];
static readonly Lit L0 = new Lit(N.cinder, N.rime, N.clock, N.tide, N.sun, N.bloom, N.moon, N.dune, N.storm, N.prism, N.echo, N.cap, N.bub, N.tee, N.roll, N.ring, N.year, N.tind, N.weir, N.wool, N.trun, N.lode, N.slip, N.sway, N.span, N.mum, N.gliss);
static readonly Lit L1 = new Lit(N.cinder, N.rime, N.clock, N.tide);
static readonly Lit L2 = new Lit(N.name, N.at);
static readonly Lit L3 = new Lit(N.t, N.at, N.lv);
static readonly Lit L4 = new Lit(N.cstreet, N.cinder, N.rime, N.clock, N.tide);
static readonly Lit L5 = new Lit(N.over, N.text);
static readonly Lit L6 = new Lit(N.html, N.act);
public static Val LETTERS_8;
public static Val ISA_9;
public static Val DECK_10;
public static readonly Cls Cold_11 = new Cls("Cold");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; LETTERS_8 = default(Val); ISA_9 = default(Val); DECK_10 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_street.Init();
M_flamerun.Init();
M_kin.Init();
M_levels.Init();
M_world.Init();
M_audio.Init();
Main();
}
static Val Main() { Val self = default(Val);
LETTERS_8 = J.O(L0, J.A(1d, "Dear Sable, I've burned the oatmeal. At the SUN. You'd think it would be good at breakfast. There's a window, and I waved at everybody this morning. They can't see me, but it seemed rude not to. When are you coming? It's only that the year's nearly up. No rush. I'm just asking."), J.A(19d, "Dear Sable, Orrin brought the mail! Orrin says you had a bad winter, and you're definitely coming in the spring. I've aired the other room. I've knitted you a blanket. It's a bit wide. It's about four beds wide, I lost count."), J.A(26d, "I slept in. I've done this every single day for ten years, and one morning I slept in, by one hour. There was a girl on Rimehollow who went skating at the usual time. Isa. Her name was Isa. Isa. Isa. Isa. Isa. Isa. Isa. Isa. Isa. Isa. Isa."), J.A(33d, "I've had an idea, and it's a good one. I'm going to keep a little back. Only a little, every day, just in case. Then if I'm ever late again, there'll be some spare. Nobody will notice. And nobody will ever go short."), J.A(41d, "Orrin says you're coming in the spring. Orrin always says that."), J.A(2d, "Dear Sable, do you know how many flowers open at the same second I do? I counted a hillside. Then I lost my place, so I did it again tomorrow."), J.A(3d, "Dear Sable, the moon isn't lit at all, did you know that? It's just borrowing. I've decided not to mind."), J.A(4d, "Dear Sable, there's a man who gets up before I do. Every day! He sits on a sand hill and waits for me. I feel I ought to do something special, but it's just the sun again."), J.A(5d, "Dear Sable, cloudy all week. Do you know how annoying it is to do your best work behind a curtain?"), J.A(6d, "Dear Sable, I found out what makes rainbows, and it's me. I had to sit down."), J.A(7d, "Dear Sable, I've started talking to myself. I'm quite good company. I do go on, though."), J.A(8d, "Dear Sable, thank you for the socks. I'm wearing all of them. It's boiling in here, but they're from you."), J.A(9d, "Dear Sable, Orrin came by with the mail and stayed for supper. Told me the one about the goat. I laughed so hard that Tuesday was a bit wobbly. Sorry about Tuesday."), J.A(10d, "Dear Sable, it's a year today! I made a cake and put it in your place."), J.A(11d, "Dear Sable, a boy waved at the sunrise this morning. At me! He was only shading his eyes, I think. I'm counting it."), J.A(12d, "Dear Sable, never mind about the year. I know the roof needs doing. I can do another one, I've got the hang of it now."), J.A(13d, "Dear Sable, I made the evenings longer for you this month, because you said you never get anything finished. Did you get anything finished?"), J.A(14d, "Dear Sable, I've grown out of all my clothes. I'm wearing the curtains. They suit me."), J.A(15d, "Dear Sable, I can see the lighthouse from here if I lean right out. I always do it last. Did you know I always do it last? That's so I can stay a minute."), J.A(16d, "Dear Sable, I saw you! You were out in the yard with the washing. You looked right up. Then you put your hand over your eyes and went in."), J.A(17d, "Dear Sable, happy birthday. I sent you a good one. Did you see? I put some pink in it."), J.A(18d, "Dear Sable, I don't think I sound like myself when I talk out loud any more. Do I still sound like myself when I write?"), J.A(20d, "Dear Sable, it's all right about the spring."), J.A(21d, "Dear Sable, there are children on Swaybough who sleep in the trees. Four of them, in a row, like birds. I do their tree very slowly."), J.A(22d, "Dear Sable, I had a cold, and I still went. I think that was a brave thing to do, and I haven't got anybody to tell. So. I had a cold, and I still went."), J.A(23d, "Dear Sable, they put on a play about me! I was played by a man with a bucket on his head. He was very good."), J.A(24d, "Dear Sable, it's ten years. I've never missed a day. Not one. I just wanted to write that down where somebody would see it."));
ISA_9 = J.A(J.A("brannoch", "You did it, then. Come in out of that, both of you. Mind the skates."), J.A("ember", "They're tiny!"), J.A("brannoch", "They're Isa's. My daughter.", "She went skating at the usual time, same as every day. Only the morning was an hour late, so it was still dark, and she couldn't see the thin place.", "Nobody up there ever said why."), J.A("juniper", "She did. It's in letter twenty-six."), J.A("brannoch", "Did she.", "...", "There's something I haven't told anybody. Orrin stopped here, on the way up. Wanted a point put on a hammer."), J.A("ember", "What for?"), J.A("brannoch", "A stuck door.", "I didn't believe it. I did it anyway."), J.A("juniper", "Orrin broke the sun? But Orrin brought the mail. Orrin was the only friend she had."), J.A("brannoch", "I know. I think about it every time I pick up a hammer."));
DECK_10 = J.O(L1, "I'm keeping an eye on the ship. And the lava. Mostly the lava.", "Go on, I'm fine. I've got the blanket. It really is four beds wide.", "Can you hear that howling? That's got to be Gale. Nothing else is that annoyed.", "I don't want to talk about it. Not yet.");
Cold_11.Setup(default(Val));
Cold_11.ctor = (Fn)J.F1(Cold_11_ctor).o;
Cold_11.Method(N.person, J.F3(Cold_11_person));
Cold_11.Method(N.named, J.F1(Cold_11_named));
Cold_11.Method(N.at, J.F1(Cold_11_at));
Cold_11.Getter(N.on, J.F0(Cold_11_get_on));
Cold_11.Method(N.berth, J.F1(Cold_11_berth));
Cold_11.Method(N.spawnAt, J.F1(Cold_11_spawnAt));
Cold_11.Method(N.next, J.F0(Cold_11_next));
Cold_11.Getter(N.isa, J.F0(Cold_11_get_isa));
Cold_11.Method(N.talk, J.F1(Cold_11_talk));
Cold_11.Method(N.stand, J.F3(Cold_11_stand));
Cold_11.Method(N.aboard, J.F0(Cold_11_aboard));
Cold_11.Method(N.letter, J.F1(Cold_11_letter));
Cold_11.Method(N.arrive, J.F1(Cold_11_arrive));
Cold_11.Method(N.fireAt, J.F0(Cold_11_fireAt));
Cold_11.Method(N.waterAt, J.F0(Cold_11_waterAt));
Cold_11.Method(N.solidHit, J.F0(Cold_11_solidHit));
Cold_11.Method(N.targets, J.F0(Cold_11_targets));
Cold_11.Method(N.gust, J.F0(Cold_11_gust));
Cold_11.Method(N.pound, J.F0(Cold_11_pound));
Cold_11.Method(N.interact, J.F1(Cold_11_interact));
Cold_11.Method(N.update, J.F1(Cold_11_update));
return default(Val);
}
public static Val Cold_11_ctor(Val self, Val G_12) { _ = J.Set(self, N.G, ref S[0], G_12);
_ = J.Set(self, N.S, ref S[6], J.Set(J.Get(G_12, N.state, ref S[4]), N.cold, ref S[5], (Val)J.O0().Put(N.letters, 0d).Put(N.met, (Val)J.O0()).Spread((J.T(out Val t2, J.Get(J.Get(G_12, N.state, ref S[2]), N.cold, ref S[3])) ? t2 : (Val)J.O0()))));
_ = J.Set(self, N.people, ref S[7], (Val)J.O0());
_ = J.Set(self, N.street, ref S[9], J.Set(G_12, N.street, ref S[8], J.New((Val)M_street.Street_24, G_12)));
_ = J.M(self, N.person, ref S[10], "nan", "The old woman on the step", J.F0((_2) => J.Get(J.Get(J.Get(self, N.street, ref S[11]), N.nan, ref S[12]), N.pos, ref S[13])));
_ = J.M(self, N.person, ref S[14], "ferro", "Ferro, the glassblower", J.F0((_3) => J.Get(J.Get(J.Get(self, N.street, ref S[15]), N.ferro, ref S[16]), N.pos, ref S[17])));
_ = J.Set(self, N.june, ref S[19], J.New((Val)M_kin.Actor_24, "juniper", M_world.P_147((Val)("rime"), 0d, 40d, 0d), J.Get(G_12, N.scene, ref S[18]), "rime"));
_ = J.M(J.Get(J.Get(self, N.june, ref S[20]), N.person, ref S[21]), N.wear, ref S[22], J.M(J.Get(J.Get(G_12, N.lands, ref S[23]), N.holl, ref S[24]), N.coat, ref S[25]));
_ = J.Set(J.Get(J.Get(self, N.june, ref S[28]), N.model, ref S[29]), N.visible, ref S[30], false);
_ = J.M(self, N.person, ref S[31], "juniper", "Juniper", J.F0((_4) => (J.T(J.Get(J.Get(J.Get(self, N.june, ref S[32]), N.model, ref S[33]), N.visible, ref S[34])) ? J.Get(J.Get(self, N.june, ref S[35]), N.pos, ref S[36]) : J.M(J.Get(G_12, N.loss, ref S[37]), N.at, ref S[38], "juniper"))));
_ = J.M(self, N.person, ref S[39], "brannoch", "Brannoch, the smith", J.F0((_5) => J.Get(J.Get(J.Get(J.Get(G_12, N.folk, ref S[40]), N.people, ref S[41]), N.brannoch, ref S[42]), N.pos, ref S[43])));
_ = J.Set(self, N.flame, ref S[45], J.Set(G_12, N.flame, ref S[44], J.New((Val)M_flamerun.FlameRun_14, G_12)));
_ = J.M(J.Get(G_12, N.extras, ref S[46]), N.push, ref S[47], J.Get(self, N.flame, ref S[48]));
_ = J.M(J.Get(G_12, N.extras, ref S[49]), N.push, ref S[50], J.Get(self, N.street, ref S[51]));
return default(Val);
}
public static Val Cold_11_person(Val self, Val id_13, Val name_14, Val at_15) { _ = J.SetK(J.Get(self, N.people, ref S[53]), id_13, J.O(L2, name_14, at_15));
return default(Val);
}
public static Val Cold_11_named(Val self, Val who_16) { return (J.NN(out Val t5, J.GetK(J.Get(self, N.people, ref S[54]), who_16)) ? J.Get(t5, N.name, ref S[55]) : default(Val));
}
public static Val Cold_11_at(Val self, Val who_17) { return (J.T(out Val t6, (J.NN(out Val t7, J.GetK(J.Get(self, N.people, ref S[56]), who_17)) ? J.M(t7, N.at, ref S[57]) : default(Val))) ? t6 : Val.Null);
}
public static Val Cold_11_get_on(Val self) { return J.M(J.Get(J.Get(self, N.G, ref S[58]), N.loss, ref S[59]), N.gone, ref S[60]);
}
public static Val Cold_11_berth(Val self, Val w_18) { return ((J.Eq(J.Get(w_18, N.id, ref S[61]), (Val)("cinder")) && J.T(J.Get(J.Get(self, N.street, ref S[62]), N.on, ref S[63]))) ? (Val)("cstreet") : J.Get(w_18, N.home, ref S[64]));
}
public static Val Cold_11_spawnAt(Val self, Val id_19) { return (J.Eq(id_19, (Val)("cinder")) ? J.M(J.Get(self, N.street, ref S[65]), N.spawnAt, ref S[66]) : Val.Null);
}
public static Val Cold_11_next(Val self) { Val G_20 = J.Get(self, N.G, ref S[67]);
return (J.T(out Val t8, (J.T(out Val t9, J.M(J.Get(self, N.street, ref S[68]), N.next, ref S[69])) ? t9 : J.M(J.Get(self, N.flame, ref S[70]), N.next, ref S[71]))) ? t8 : ((J.T(J.Get(self, N.isa, ref S[72])) && J.Eq(J.Get(G_20, N.level, ref S[73]), (Val)("rime"))) ? J.O(L3, (J.T(J.M(J.Get(G_20, N.folk, ref S[74]), N.done, ref S[75], "brannoch")) ? "Get warm at Brannoch's" : "Thaw Brannoch's door"), J.Get(J.Get(J.Get(J.Get(G_20, N.folk, ref S[76]), N.people, ref S[77]), N.brannoch, ref S[78]), N.pos, ref S[79]), "rime") : Val.Null));
}
public static Val Cold_11_get_isa(Val self) { return (J.T(out Val t10, (J.T(out Val t11, J.Get(self, N.on, ref S[80])) ? (Val)(!!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[81]), N.state, ref S[82]), N.heart10, ref S[83]))) : t11)) ? (Val)(!J.T(J.Get(J.Get(self, N.S, ref S[84]), N.isa, ref S[85]))) : t10);
}
public static Val Cold_11_talk(Val self, Val id_21) { Val G_22 = default(Val);
G_22 = J.Get(self, N.G, ref S[86]);
if (((!J.Eq(id_21, (Val)("brannoch")) || !J.T(J.Get(self, N.isa, ref S[87]))) || !J.T(J.M(J.Get(G_22, N.folk, ref S[88]), N.done, ref S[89], "brannoch")))) { return (Val)(false);
}
Val b_23 = J.Get(J.Get(J.Get(J.Get(G_22, N.folk, ref S[90]), N.people, ref S[91]), N.brannoch, ref S[92]), N.pos, ref S[93]);
Val p_24 = J.Get(J.Get(G_22, N.player, ref S[94]), N.pos, ref S[95]);
Val d_25 = J.M((Val)new Three.Vector3((J.Xn(p_24, ref S[96]) - J.Xn(b_23, ref S[97])), 0d, (J.Zn(p_24, ref S[98]) - J.Zn(b_23, ref S[99]))), N.normalize, ref S[100]);
_ = J.M(self, N.stand, ref S[101], (Val)new Three.Vector3((J.Xn(p_24, ref S[102]) + (J.Zn(d_25, ref S[103]) * 1.7d)), J.Y(p_24, ref S[104]), (J.Zn(p_24, ref S[105]) - (J.Xn(d_25, ref S[106]) * 1.7d))), b_23, "rime");
_ = J.Set(self, N.held, ref S[107], 1d);
_ = J.M(J.Get(G_22, N.story, ref S[108]), N.scene, ref S[109], ISA_9, J.F0((_15) => { _ = J.Set(J.Get(self, N.S, ref S[111]), N.isa, ref S[112], 1d);
_ = J.Set(self, N.held, ref S[113], 0d);
_ = J.M(G_22, N.save, ref S[114]);
_ = J.M(J.Get(G_22, N.ui, ref S[115]), N.objective, ref S[116], (J.T(out Val t13, (J.NN(out Val t14, J.M(J.Get(G_22, N.atlas, ref S[117]), N.next, ref S[118])) ? J.Get(t14, N.t, ref S[119]) : default(Val))) ? t13 : (Val)("Sail on to Clockroot")), 14d);
return default(Val);
}));
return (Val)(true);
}
public static Val Cold_11_stand(Val self, Val p_26, Val look_27, Val lv_28) { Val a_29 = J.Get(self, N.june, ref S[120]);
_ = J.M(J.Get(a_29, N.pos, ref S[121]), N.copy, ref S[122], p_26);
_ = J.Set(a_29, N.yaw, ref S[127], Lib.Atan2((J.Xn(look_27, ref S[123]) - J.Xn(p_26, ref S[124])), (J.Zn(look_27, ref S[125]) - J.Zn(p_26, ref S[126]))));
_ = J.Set(a_29, N.lv, ref S[128], lv_28);
_ = J.Set(J.Get(J.Get(a_29, N.model, ref S[131]), N.userData, ref S[132]), N.level, ref S[133], lv_28);
_ = J.Set(a_29, N.watch, ref S[134], false);
_ = J.Set(J.Get(a_29, N.model, ref S[136]), N.visible, ref S[137], true);
_ = J.M(J.Get(J.Get(a_29, N.model, ref S[138]), N.position, ref S[139]), N.copy, ref S[140], p_26);
_ = J.M(a_29, N.play, ref S[141], "Idle");
_ = M_levels.placeNew_13(J.Get(a_29, N.model, ref S[142]));
return default(Val);
}
public static Val Cold_11_aboard(Val self) { Val G_30 = J.Get(self, N.G, ref S[143]);
Val V_31 = J.Get(G_30, N.voyage, ref S[144]);
Val a_32 = J.Get(self, N.june, ref S[145]);
Val w_33 = J.GetK(J.O(L4, "cinder", "cinder", "rime", "clock", "tide"), J.Get(V_31, N.at, ref S[146]));
Val here_34 = (J.T(out Val t17, (J.T(out Val t18, (J.T(out Val t19, J.Get(self, N.on, ref S[147])) ? (Val)(!!J.T(w_33)) : t19)) ? J.Get(J.Get(V_31, N.ship, ref S[148]), N.visible, ref S[149]) : t18)) ? (Val)(!J.T(J.Get(V_31, N.travel, ref S[150]))) : t17);
if (J.T(J.Get(self, N.held, ref S[151]))) { return default(Val);
}
_ = J.Set(J.Get(a_32, N.model, ref S[157]), N.visible, ref S[158], (J.T(out Val t21, here_34) ? (Val)(J.Eq(J.Get(G_30, N.level, ref S[153]), J.Get(J.Get(J.Get(V_31, N.ship, ref S[154]), N.userData, ref S[155]), N.level, ref S[156]))) : t21));
if (!J.T(J.Get(J.Get(a_32, N.model, ref S[159]), N.visible, ref S[160]))) { return default(Val);
}
Val q_35 = J.M(V_31, N.deckAt, ref S[161], 1.3d, 1.6d);
if ((!J.Eq(J.Get(a_32, N.lv, ref S[162]), J.Get(G_30, N.level, ref S[163])) || (J.N(J.M(J.Get(a_32, N.pos, ref S[166]), N.distanceTo, ref S[167], q_35)) > 1d))) { _ = J.M(self, N.stand, ref S[168], q_35, J.Get(J.Get(G_30, N.player, ref S[169]), N.pos, ref S[170]), J.Get(G_30, N.level, ref S[171]));
}
_ = J.Set(a_32, N.watch, ref S[172], true);
_ = J.M(J.Get(a_32, N.pos, ref S[173]), N.copy, ref S[174], q_35);
_ = J.Set(a_32, N.w, ref S[175], w_33);
return default(Val);
}
public static Val Cold_11_letter(Val self, Val w_36) { Val l_37 = (J.T(out Val t22, (J.T(out Val t23, J.Get(self, N.on, ref S[176])) ? (Val)(!J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[177]), N.met, ref S[178]), J.Get(w_36, N.id, ref S[179])))) : t23)) ? J.GetK(LETTERS_8, J.Get(w_36, N.id, ref S[180])) : t22);
if (!J.T(l_37)) { return Val.Null;
}
_ = J.SetK(J.Get(J.Get(self, N.S, ref S[184]), N.met, ref S[185]), J.Get(w_36, N.id, ref S[183]), 1d);
return J.O(L5, string.Concat("Juniper reads you letter ", J.S(J.At(l_37, 0d))), J.At(l_37, 1d));
}
public static Val Cold_11_arrive(Val self, Val w_38) { Val G_39 = J.Get(self, N.G, ref S[186]);
if ((J.Eq(J.Get(w_38, N.id, ref S[187]), (Val)("cinder")) && J.T(J.Get(J.Get(self, N.street, ref S[188]), N.on, ref S[189])))) { _ = J.Set(J.Get(J.Get(G_39, N.state, ref S[192]), N.seen, ref S[193]), N.cinder, ref S[194], 1d);
_ = J.M(J.Get(G_39, N.ui, ref S[195]), N.call, ref S[196], "Juniper", "It's hot. Why is it so hot? Are those people waving, or running?", 5d);
return (Val)(true);
}
return (Val)(false);
}
public static Val Cold_11_fireAt(Val self) { return (Val)(false);
}
public static Val Cold_11_waterAt(Val self) { return (Val)(false);
}
public static Val Cold_11_solidHit(Val self) { return (Val)(false);
}
public static Val Cold_11_targets(Val self) { return default(Val);
}
public static Val Cold_11_gust(Val self) { return default(Val);
}
public static Val Cold_11_pound(Val self) { return default(Val);
}
public static Val Cold_11_interact(Val self, Val p_40) { Val a_41 = default(Val);
a_41 = J.Get(self, N.june, ref S[197]);
return (((J.T(J.Get(J.Get(a_41, N.model, ref S[198]), N.visible, ref S[199])) && !J.T(J.Get(self, N.held, ref S[200]))) && (J.N(J.M(p_40, N.distanceTo, ref S[203], J.Get(a_41, N.pos, ref S[204]))) < 2.6d)) ? J.O(L6, "<span class=\"btn x\">X</span> Talk to Juniper", J.F0((_27) => J.M(J.Get(J.Get(self, N.G, ref S[205]), N.ui, ref S[206]), N.say, ref S[207], "Juniper", J.A(J.GetK(DECK_10, J.Get(a_41, N.w, ref S[208])))))) : Val.Null);
}
public static Val Cold_11_update(Val self, Val dt_42) { _ = J.M(self, N.aboard, ref S[209]);
if (J.T(J.Get(J.Get(J.Get(self, N.june, ref S[210]), N.model, ref S[211]), N.visible, ref S[212]))) { _ = J.M(J.Get(self, N.june, ref S[213]), N.update, ref S[214], dt_42, J.Get(self, N.G, ref S[215]));
}
return default(Val);
}
}
}

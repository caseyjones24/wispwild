// Written by unity/tools/translate from src/story.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_story {
static readonly Site[] S = new Site[504];
static readonly Lit L0 = new Lit(N.sable, N.ember, N.lark, N.bram, N.orrin, N.dark, N.gloam, N.keeper, N.hush, N.letter);
static readonly Lit L1 = new Lit(N.name, N.sub, N.worlds, N.need, N.goal, N.so);
static readonly Lit L2 = new Lit(N.ferro, N.brannoch, N.pell, N.marrow, N.tamsin, N.luma, N.sef, N.corra, N.iris, N.wynn, N.fennel, N.coral, N.quill, N.tobin, N.wenna, N.aldo, N.hollis, N.brook, N.wendel, N.bram, N.hobb, N.ottilie, N.pim, N.posy, N.marlo, N.ivo);
static readonly Lit L3 = new Lit(N.told, N.pages, N.v);
static readonly Lit L4 = new Lit(N.color, N.emissive, N.side);
static readonly Lit L5 = new Lit(N.id, N.at, N.g, N.m);
static readonly Lit L6 = new Lit(N.sable, N.bram, N.lark);
static readonly Lit L7 = new Lit(N.sun, N.spark);
static readonly Lit L8 = new Lit(N.pos, N.at, N.fov);
static readonly Lit L9 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L10 = new Lit(N.sable, N.orrin, N.keeper, N.lark, N.bram);
static readonly Lit L11 = new Lit(N.pos, N.at);
static readonly Lit L12 = new Lit(N.html, N.act);
static readonly Lit L13 = new Lit(N.t, N.at);
public static Val WHO_14;
public static Val CHAPTERS_15;
public static Val TURNS_16;
public static Val LATER_17;
public static Val MORNING_18;
public static Val FREED_19;
public static Val GIVEN_20;
public static readonly Cls Story_21 = new Cls("Story");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; WHO_14 = default(Val); CHAPTERS_15 = default(Val); TURNS_16 = default(Val); LATER_17 = default(Val); MORNING_18 = default(Val); FREED_19 = default(Val); GIVEN_20 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_atlas.Init();
M_road.Init();
M_letters.Init();
Main();
}
static Val Main() { Val self = default(Val);
WHO_14 = J.O(L0, "Sable, keeper of the lantern", "Ember", "Lark, the lamplighter", "Bram, the gardener", "Orrin, the wayfarer", "Something in the dark", "The Gloam", "The keeper of the sun", "The Hush", "A letter from the sun");
CHAPTERS_15 = J.A(J.O(L1, "The Long Night", "Where did the sun go?", J.A(), 0d, "Find the pieces of the sun on the home islands", "One morning the sun cracked and fell out of the sky in pieces. You put out your hand to keep one lantern lit, and slept for three years. Then you went out and started bringing the pieces home, and up on Hushpeak you beat the thing that had been putting out every light. At the end it told you it was only a hand. So whose hand was it?"), J.O(L1, "The Cold Road", "Four pieces she hasn't got", J.A("cinder", "rime", "clock", "tide"), 4d, "Follow Orrin's road: Cinderglass, Rimehollow, Clockroot, Tidewell", "Lark took all of it: the pieces, three of your friends, and Sable. You went after the last four in Orrin's ship, and Juniper read you her letters on the way. Sixteen years of mornings, all by herself, and nobody came. Juniper gave three pieces back to her, to be kind. It wasn't Orrin's letter. It was hers."), J.O(L1, "The Broken Sun", "Thirteen pieces up there, and one down here", J.A("bloom", "moon", "dune", "storm", "prism", "echo", "cap", "bub", "tee", "roll", "ring", "year", "tind", "weir", "wool", "trun", "lode", "slip", "sway", "span", "mum", "gliss"), 0d, "Get the sun back from Lark", "Fourteen pieces fell where people could find them. The smallest one came down in Sable's yard, no bigger than an egg. You gave it everything you had, and it woke up. It's been sitting on your shoulder ever since, talking."), J.O(L1, "Morning", "The light goes home", J.A(), 0d, "Sail into the sun", "You carried the sun back to the one who was too scared to share it, and you gave it away."));
TURNS_16 = J.A(J.A(J.A("sable", "You did it. I could see it from here. Half the sky lit up.", "What did it say to you, at the end?"), J.A("ember", "It said it was only a hand!"), J.A("sable", "A hand.", "Then there's a lot more of it somewhere. That's a horrible thought. I'm going to put the kettle on.", J.F1((_1, s_22) => (Val)((J.T((J.NN(out Val t1, J.Get(s_22, N.wonders, ref S[0])) ? J.Get(t1, N.cinder, ref S[1]) : default(Val))) ? "You've already seen that burning world through the telescope. Orrin went that way too. I think you should follow." : "There's an old telescope on Duskmoor that can see past our sky. Light the five star stones around it and take a look. I think that's the way Orrin went."))))), J.A(J.A("sable", "I've put all the pages in order. They're badly burned, but I'd know that handwriting anywhere.", "Orrin got there. Something had its arms around the sun, and it was keeping a little more of the light for itself every day. Orrin asked it to stop. Then Orrin tried to make it stop.", "And then Orrin picked up a hammer."), J.A("sun", "It was Orrin who broke the sun.", "My best friend did that to us. On purpose."), J.A("sable", "I was so angry, I had to go and stand outside. But I think I understand it. That thing could hold on to the sun forever. It couldn't hold on to fourteen pieces, all falling in different directions."), J.A("dark", "So that's where it all went.", "I looked and looked, and I couldn't find them.", "Thank you for collecting them for me. Bring them here when you have them all."), J.A("ember", "I don't like that voice."), J.A("sable", "Me neither. Come here, both of you.", J.F3((_2, s_23, n_24, gate_25) => (Val)((J.Lt(n_24, gate_25) ? "It doesn't get them. We find the rest, we keep them in the lighthouse, and then we decide who gets a sun and who doesn't." : "It doesn't get them. They're ours, and they're staying in the lighthouse until we say so."))), "Your map's gone all bright, by the way. There are a lot of worlds past Tidewell. You don't have to help every one of them. But I know you.")), J.A(J.A("sable", "That's fourteen. That's all of them.", "Except it isn't. There's something I never told you about the morning it broke.", "A fifteenth piece came down. It landed right there in the yard, no bigger than an egg. I put it in my lantern to keep one light burning, and I couldn't get it to catch.", "You were only here to fix my roof. You put your hand on the glass and gave it everything you had, and you fell over.", "It burned for three years. Then one night it went out. And in the morning there was somebody very small sitting on your pillow, asking me what a spoon was."), J.A("ember", "That was me! I asked that!"), J.A("spark", "That was you."), J.A("ember", "So I'm a piece of the sun?"), J.A("spark", "You're the smallest piece of the sun, and you've got his spark in you. That's why you never stop talking."), J.A("ember", "He never talks."), J.A("spark", "No. You got all of it."), J.A("sable", "The gate's open. I've packed the pieces for you. Mind your fingers, they're warm.", "Go and bring my friend home. And please, take a hat.")));
LATER_17 = J.O(L2, "I used to think my glass was beautiful because I was good at this. Turns out I just had very good light.", "That hammer was the best thing I ever made. I'd give a lot to have made it worse.", "All the clocks are starting to agree on the time again. They chime at once now. You wouldn't believe how loud it is.", "Those letters are from an old friend of mine, a traveler called Orrin. The last one says \"back by spring\". It doesn't say which spring.", "Have you noticed how the seedlings lean? Even with the sun as weak as it is, they still turn to face it.", "I was outside the morning the sun broke. Everybody remembers the dark. I remember the second before it, when there was light flying everywhere. I feel bad for thinking it was beautiful.", "The morning it happened, all these lights went over the dunes with smoke coming off them. We thought it was fireworks. We clapped!", "You need sunshine behind the rain to get a rainbow. I keep telling the little ones about rainbows, and they think I'm making them up.", "Try looking at what's left of the sun through a clear crystal. It's still in there, a hundred times over.", "Shout something nice before you go. It'll still be echoing around here when you come back.", "My gran used to say that looking after the sun was somebody's job. We all thought she was joking.", "The bubbles used to have rainbows in them, back when the sun was bright. I'd forgotten all about that until you turned up.", "I've weighed everything on this island twice, including me. Nothing's any heavier since the sun broke. It only feels like it.", "When I was little I waved at the sunrise every single morning. I always had a feeling somebody was waving back.", "Everyone thanks the moon for my moon-lilies, but moonlight is just borrowed sunlight. Nobody ever thinks to thank the sun.", "An apple tree gives away everything it's got, every single year. And every year it has more. I think about that a lot.", "Bees save their honey for the winter, but they save it for each other. No bee ever sat on it all by itself.", "If you block the water to save it, it goes green and nobody can drink it. It has to keep moving. My goats taught me that.", "If you hold on to a lumb too tightly, it stops glowing. They only shine when they're with the others.", "A traveler called Orrin wrote to me years ago, to book a seat on the way home. I've kept it free ever since. It's by the window.", "Whoever broke the sun knew how to swing a hammer. It only took one blow. I expect it broke their heart, though.", "Clay needs a light touch. Squeeze it too hard because you're scared of dropping it, and you'll ruin it anyway.", "I built this bridge so I could get home to my family. I think you're doing the same thing, just with a much bigger bridge.", "We once had a parcel addressed to \"The Keeper, The Sun\". Nobody would deliver it that far. It was only a thank-you card. I still feel bad about that.", "The hardest thing an actor ever does is walk off the stage while everyone's still clapping. Some people never manage it.", "Every time I cut a block of ice, the lake just freezes over again. You don't run out by using it. I wish more people knew that.");
MORNING_18 = J.A("Good morning! I'd forgotten how much I like saying that.", "I got up early just to watch the sunrise. We all did.", "It came up right over there! I'm not ashamed to say I cried.", "I've got my shadow back! I keep waving at it.", "Was it always this warm? I can't believe I'd forgotten how nice this is.");
FREED_19 = J.A(J.A("keeper", "No, please don't take it! If I let go, it'll run out, and then there won't be any left for anyone!"), J.A("orrin", "But it ran out every evening, remember? And then you sent out a new morning. You did it every day for years.", "And who are you? Did Sable send you? I specifically said not to send anyone.", "I'm so glad Sable never listens to me.", "You're carrying most of the sun. I can feel it from here. You could keep it, you know. You'd be the most powerful mage who ever lived, and it'd be wonderful, for a year or two.", "Or you could give it back. The heart of the sun is right over there. Nobody can make that choice for you."));
GIVEN_20 = J.A(J.A("keeper", "Oh! It's warm. I'd been holding it so tightly that I'd forgotten it was warm.", "You're the Sun Mage now. That's all right. I'd rather just clean the lamps, if somebody will show me where we keep them."), J.A("orrin", "I'd really like to go home now. Did Sable say anything about the hat?"));
Story_21.Setup(default(Val));
Story_21.ctor = (Fn)J.F3(Story_21_ctor).o;
Story_21.Getter(N.ch, J.F0(Story_21_get_ch));
Story_21.Method(N.awake, J.F1(Story_21_awake));
Story_21.Method(N.count, J.F1(Story_21_count));
Story_21.Method(N.ready, J.F0(Story_21_ready));
Story_21.Method(N.gateOpen, J.F0(Story_21_gateOpen));
Story_21.Method(N.pageAt, J.F1(Story_21_pageAt));
Story_21.Method(N.scene, J.F2(Story_21_scene));
Story_21.Method(N.wisps, J.F1(Story_21_wisps));
Story_21.Method(N.look, J.F1(Story_21_look));
Story_21.Method(N.tell, J.F1(Story_21_tell));
Story_21.Method(N.woke, J.F1(Story_21_woke));
Story_21.Method(N.folk, J.F1(Story_21_folk));
Story_21.Method(N.fireAt, J.F0(Story_21_fireAt));
Story_21.Method(N.waterAt, J.F0(Story_21_waterAt));
Story_21.Method(N.gust, J.F0(Story_21_gust));
Story_21.Method(N.targets, J.F0(Story_21_targets));
Story_21.Method(N.solidHit, J.F0(Story_21_solidHit));
Story_21.Method(N.pound, J.F0(Story_21_pound));
Story_21.Method(N.interact, J.F1(Story_21_interact));
Story_21.Method(N.update, J.F1(Story_21_update));
Story_21.Method(N.next, J.F0(Story_21_next));
Story_21.Method(N.page, J.F0(Story_21_page));
return default(Val);
}
public static Val Story_21_ctor(Val self, Val G_26, Val isle_27, Val gate_28) { Val paper_31 = default(Val);
Val geo_32 = default(Val);
_ = J.Set(self, N.G, ref S[2], G_26);
_ = J.Set(self, N.ISLE, ref S[3], isle_27);
_ = J.Set(self, N.gate, ref S[4], gate_28);
Val s_29 = J.Get(G_26, N.state, ref S[5]);
Val W_30 = (J.T(out Val t2, J.Get(s_29, N.wonders, ref S[6])) ? t2 : (Val)J.Set(s_29, N.wonders, ref S[7], (Val)J.O0()));
_ = J.Set(self, N.t, ref S[8], 0d);
if (!J.T(J.Get(s_29, N.story, ref S[9]))) { _ = J.Set(s_29, N.story, ref S[14], J.O(L3, ((J.T(J.Get(s_29, N.sunOpen, ref S[10])) || J.T(J.Get(s_29, N.sunEnd, ref S[11]))) ? 3d : ((J.T(J.Get(s_29, N.heart3, ref S[12])) && J.T(J.Get(s_29, N.ship, ref S[13]))) ? 1d : 0d)), (Val)J.O0(), 2d));
}
if (!J.T(J.Get(J.Get(s_29, N.story, ref S[15]), N.v, ref S[16]))) { _ = J.Set(J.Get(s_29, N.story, ref S[22]), N.told, ref S[23], ((J.T(J.Get(s_29, N.sunOpen, ref S[18])) || J.T(J.Get(s_29, N.sunEnd, ref S[19]))) ? (Val)(3d) : J.At(J.A(0d, 1d, 2d, 2d, 2d, 3d), Lib.Min(5d, J.N(J.Get(J.Get(s_29, N.story, ref S[20]), N.told, ref S[21]))))));
_ = J.Set(J.Get(s_29, N.story, ref S[25]), N.v, ref S[26], 2d);
}
_ = J.Set(self, N.S, ref S[28], J.Get(s_29, N.story, ref S[27]));
if ((J.N(J.Get(J.Get(self, N.S, ref S[31]), N.told, ref S[32])) >= 2d)) { { Arr t5 = J.It(J.Get(J.At(CHAPTERS_15, 2d), N.worlds, ref S[33])); for (int it5 = 0; it5 < t5.n; it5++) { Val w_34 = t5.a[it5];
{ _ = J.SetK(W_30, w_34, 1d);
} } }
}
paper_31 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L4, 15917756d, 4864540d, Three.DoubleSide)));
geo_32 = (Val)new Three.PlaneGeometry(0.62d, 0.8d, 6d, 8d);
Val p_33 = J.Get(J.Get(geo_32, N.attributes, ref S[34]), N.position, ref S[35]);
{ double i_35 = 0d;
for (; (i_35 < J.N(J.Get(p_33, N.count, ref S[37]))); i_35++) { { _ = J.M(p_33, N.setZ, ref S[38], i_35, ((Lib.Sin((J.N(J.M(p_33, N.getY, ref S[39], i_35)) * 5d)) * 0.06d) + (Math.Pow(J.N(J.M(p_33, N.getX, ref S[40], i_35)), 2d) * 0.3d)));
} } }
_ = J.M(geo_32, N.computeVertexNormals, ref S[41]);
_ = J.Set(self, N.pages, ref S[69], J.M(J.M(Lib.Object_keys(M_letters.LETTERS_1), N.filter, ref S[42], J.F1((_4, id_36) => (Val)(!J.Eq(id_36, (Val)("sun"))))), N.map, ref S[43], J.F1((_5, id_37) => { Val h_38 = J.GetK(J.Get(G_26, N.heartOf, ref S[44]), id_37);
Val at_39 = J.M(J.M(J.Get(h_38, N.pos, ref S[45]), N.clone, ref S[46]), N.add, ref S[47], (Val)new Three.Vector3((-3.2d), 0d, (-2.6d)));
_ = J.Set(at_39, N.y, ref S[54], Lib.Max((J.Yn(J.Get(h_38, N.pos, ref S[48]), ref S[49]) + 0.4d), M_world.groundAt_145(J.Xn(at_39, ref S[50]), J.Zn(at_39, ref S[51]), (J.Yn(J.Get(h_38, N.pos, ref S[52]), ref S[53]) + 2d))));
Val g_40 = (Val)new Three.Group();
_ = J.M(J.Get(g_40, N.position, ref S[55]), N.copy, ref S[56], at_39);
Val m_41 = (Val)new Three.Mesh(geo_32, paper_31);
_ = J.Set(J.Get(m_41, N.position, ref S[58]), N.y, ref S[59], 1.3d);
_ = J.Set(m_41, N.castShadow, ref S[60], true);
_ = J.M(g_40, N.add, ref S[61], m_41);
Val gl_42 = M_fx.glowSprite_24((Val)(16767114d), 2.6d, 0.4d);
_ = J.Set(J.Get(gl_42, N.position, ref S[63]), N.y, ref S[64], 1.3d);
_ = J.M(g_40, N.add, ref S[65], gl_42);
_ = J.Set(g_40, N.visible, ref S[66], false);
_ = J.M(J.Get(G_26, N.scene, ref S[67]), N.add, ref S[68], g_40);
return J.O(L5, id_37, at_39, g_40, m_41);
})));
_ = J.Set(self, N.beam, ref S[70], M_fx.lightBeam_29((Val)(16767370d), 18d, 0.9d));
_ = J.M(J.Get(J.Get(self, N.beam, ref S[71]), N.position, ref S[72]), N.copy, ref S[73], J.Get(J.Get(G_26, N.keeper, ref S[74]), N.pos, ref S[75]));
_ = J.Set(J.Get(self, N.beam, ref S[77]), N.visible, ref S[78], false);
_ = J.M(J.Get(G_26, N.scene, ref S[79]), N.add, ref S[80], J.Get(self, N.beam, ref S[81]));
_ = J.Set(self, N.mark, ref S[82], M_fx.lightBeam_29((Val)(16769704d), 9d, 0.45d));
_ = J.Set(J.Get(self, N.mark, ref S[84]), N.visible, ref S[85], false);
_ = J.Set(J.Get(J.Get(self, N.mark, ref S[88]), N.userData, ref S[89]), N.global, ref S[90], true);
_ = J.M(J.Get(G_26, N.scene, ref S[91]), N.add, ref S[92], J.Get(self, N.mark, ref S[93]));
return default(Val);
}
public static Val Story_21_get_ch(Val self) { return (Val)(Lib.Min((J.Len(CHAPTERS_15) - 1d), J.N(J.Get(J.Get(self, N.S, ref S[94]), N.told, ref S[95]))));
}
public static Val Story_21_awake(Val self, Val w_43) { Val s_44 = default(Val);
s_44 = J.Get(J.Get(self, N.G, ref S[96]), N.state, ref S[97]);
return (J.Eq(w_43, (Val)("cinder")) ? J.M(M_world.CINDER_ISLES_34, N.every, ref S[98], J.F1((_8, id_45) => J.GetK(s_44, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[99]), id_45), N.flag, ref S[100])))) : (Val)(!!J.T(J.GetK(s_44, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[101]), w_43), N.flag, ref S[102])))));
}
public static Val Story_21_count(Val self, Val p9_0) { Val k_46 = J.Def(p9_0) ? p9_0 : J.Get(self, N.ch, ref S[103]);
return (Val)(J.Len(J.M(J.Get(J.GetK(CHAPTERS_15, k_46), N.worlds, ref S[104]), N.filter, ref S[105], J.F1((_10, w_47) => J.M(self, N.awake, ref S[106], w_47)))));
}
public static Val Story_21_ready(Val self) { Val s_48 = J.Get(J.Get(self, N.G, ref S[107]), N.state, ref S[108]);
Val k_49 = J.Get(J.Get(self, N.S, ref S[109]), N.told, ref S[110]);
if ((((J.N(k_49) >= J.Len(TURNS_16)) || !J.T((J.NN(out Val t11, J.Get(J.Get(self, N.G, ref S[111]), N.loss, ref S[112])) ? J.Get(J.Get(t11, N.S, ref S[113]), N.done, ref S[114]) : default(Val)))) || ((J.N(k_49) > 1d) && J.T(J.M(J.Get(J.Get(self, N.G, ref S[115]), N.loss, ref S[116]), N.gone, ref S[117]))))) { return (Val)(false);
}
return (Val)((J.Eq(k_49, (Val)(0d)) ? false : ((!!J.T(J.Get(s_48, N.heart3, ref S[118])) && J.Ge(J.M(self, N.count, ref S[121], k_49), J.Get(J.GetK(CHAPTERS_15, k_49), N.need, ref S[122]))) && ((J.N(k_49) < 2d) || (J.Ge(J.M(J.Get(J.Get(self, N.G, ref S[127]), N.missions, ref S[128]), N.found, ref S[129]), J.Get(self, N.gate, ref S[130])) && !J.T(J.M(J.Get(J.Get(self, N.G, ref S[131]), N.road, ref S[132]), N.waiting, ref S[133])))))));
}
public static Val Story_21_gateOpen(Val self) { if (J.T((J.NN(out Val t12, J.Get(J.Get(self, N.G, ref S[134]), N.loss, ref S[135])) ? J.M(t12, N.gone, ref S[136]) : default(Val)))) { return (Val)((J.N(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[141]), N.dawn, ref S[142]), N.S, ref S[143]), N.at, ref S[144])) >= 2d));
}
return (Val)(((J.N(J.Get(J.Get(self, N.S, ref S[147]), N.told, ref S[148])) >= J.Len(TURNS_16)) || !!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[149]), N.state, ref S[150]), N.sunOpen, ref S[151]))));
}
public static Val Story_21_pageAt(Val self, Val id_50) { Val s_51 = J.Get(J.Get(self, N.G, ref S[152]), N.state, ref S[153]);
return (Val)((((((!!J.T((J.NN(out Val t15, J.Get(J.Get(self, N.G, ref S[154]), N.loss, ref S[155])) ? J.Get(J.Get(t15, N.S, ref S[156]), N.done, ref S[157]) : default(Val))) && !!J.T(J.GetK(M_letters.LETTERS_1, id_50))) && !!J.T(J.GetK(J.Get(self, N.ISLE, ref S[158]), id_50))) && !J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[159]), N.pages, ref S[160]), id_50))) && !J.T((J.NN(out Val t16, J.Get(J.Get(self, N.G, ref S[161]), N.cold, ref S[162])) ? J.GetK(J.Get(J.Get(t16, N.S, ref S[163]), N.met, ref S[164]), id_50) : default(Val)))) && !!J.T(J.GetK(s_51, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[165]), id_50), N.flag, ref S[166])))));
}
public static Val Story_21_scene(Val self, Val list_52, Val done_53) { Val G_54 = default(Val);
Val s_55 = default(Val);
Val n_56 = default(Val);
Val q_57 = default(Val);
G_54 = J.Get(self, N.G, ref S[167]);
s_55 = J.Get(G_54, N.state, ref S[168]);
n_56 = (J.T(out Val t17, (J.NN(out Val t18, J.Get(G_54, N.missions, ref S[169])) ? J.M(t18, N.count, ref S[170]) : default(Val))) ? t17 : (Val)(0d));
q_57 = J.M(J.M(list_52, N.map, ref S[171], J.F1((_15, p15_0) => { Val who_59 = J.At(p15_0, 0d);
Val l_60 = J.From(p15_0, 1);
return (J.Eq(who_59, (Val)("do")) ? J.A(who_59, l_60) : J.A(who_59, J.M(J.M(l_60, N.map, ref S[172], J.F1((_16, x_61) => ((J.TypeOf(x_61) == "function") ? J.C(x_61, s_55, n_56, J.Get(self, N.gate, ref S[173])) : x_61))), N.filter, ref S[174], Lib.g_Boolean))); })), N.filter, ref S[175], J.F1((_17, p17_0) => { Val l_62 = J.At(p17_0, 1d);
return (Val)(J.Len(l_62)); }));
_ = J.Set(self, N.playing, ref S[176], true);
_ = J.Set(self, N.other, ref S[189], (J.T(out Val t19, ((J.Eq(J.At(J.At(list_52, 0d), 0d), (Val)("ember")) && J.T(J.At(list_52, 1d))) ? (J.T(out Val t20, J.GetK(J.O(L6, J.Get(J.Get(G_54, N.keeper, ref S[177]), N.pos, ref S[178]), (J.NN(out Val t22, J.Get(G_54, N.kin, ref S[179])) && J.NN(out Val t21, J.Get(J.Get(t22, N.a, ref S[180]), N.main, ref S[181])) ? J.Get(t21, N.pos, ref S[182]) : default(Val)), (J.T(out Val t23, (J.NN(out Val t24, J.Get(G_54, N.loss, ref S[183])) ? J.M(t24, N.at, ref S[184], "lark") : default(Val))) ? t23 : J.M(J.Get(G_54, N.road, ref S[185]), N.larkPos, ref S[186]))), J.At(J.At(list_52, 1d), 0d))) ? t20 : (J.NN(out Val t25, J.Get(G_54, N.cold, ref S[187])) ? J.M(t25, N.at, ref S[188], J.At(J.At(list_52, 1d), 0d)) : default(Val))) : Val.Null)) ? t19 : Val.Null));
_ = J.M(J.Get(G_54, N.ui, ref S[190]), N.showHud, ref S[191], false);
_ = J.M(J.Get(G_54, N.ui, ref S[192]), N.endCall, ref S[193]);
Val step_58(double i_63) { if ((i_63 >= J.Len(q_57))) { _ = J.Set(self, N.playing, ref S[194], false);
_ = J.Set(self, N.shot, ref S[195], Val.Null);
_ = J.Set(G_54, N.camView, ref S[196], Val.Null);
_ = J.Set(self, N.only, ref S[197], Val.Null);
_ = J.M(self, N.wisps, ref S[198], true);
_ = J.M(J.Get(G_54, N.ui, ref S[199]), N.showHud, ref S[200], true);
if (J.NN(out Val t26, J.Get(G_54, N.snapCamera, ref S[201]))) { _ = J.CS(t26, G_54); }
if (J.T(done_53)) { _ = J.C(done_53);
}
return default(Val);
}
Val t27 = J.At(q_57, i_63);
Val who_64 = J.At(t27, 0d);
Val l_65 = J.At(t27, 1d);
if (J.Eq(who_64, (Val)("do"))) { _ = J.CS(J.GetK(J.Tmp(out Val t28, l_65), 0d), t28);
_ = step_58((i_63 + 1d));
return default(Val);
}
_ = J.M(self, N.look, ref S[202], who_64);
_ = J.M(J.Get(G_54, N.ui, ref S[203]), N.say, ref S[204], (J.T(out Val t29, (J.T(out Val t30, J.GetK(WHO_14, (J.T(out Val t31, J.GetK(J.O(L7, "sable", "sable"), who_64)) ? t31 : who_64))) ? t30 : (J.NN(out Val t32, J.Get(G_54, N.cold, ref S[205])) ? J.M(t32, N.named, ref S[206], who_64) : default(Val)))) ? t29 : (J.NN(out Val t33, J.Get(G_54, N.lands, ref S[207])) ? J.M(t33, N.named, ref S[208], who_64) : default(Val))), l_65, J.F0((_19) => step_58((i_63 + 1d))));
return default(Val);
}
_ = step_58(0d);
return default(Val);
}
public static Val Story_21_wisps(Val self, Val on_66) { { Arr t34 = J.Walk(J.Get(J.Get(self, N.G, ref S[209]), N.wisps, ref S[210])); for (int it34 = 0; it34 < t34.n; it34++) { string k_67 = J.S(t34.a[it34]);
{ if (J.T(J.M(J.Get(J.Get(J.Get(self, N.G, ref S[211]), N.state, ref S[212]), N.wisps, ref S[213]), N.includes, ref S[214], k_67))) { _ = J.Set(J.Get(J.GetK(J.Get(J.Get(self, N.G, ref S[219]), N.wisps, ref S[220]), k_67), N.obj, ref S[221]), N.visible, ref S[222], (J.T(out Val t36, on_66) ? t36 : (Val)(J.Eq((Val)(k_67), J.Get(self, N.only, ref S[218])))));
}
} } }
return default(Val);
}
public static Val Story_21_look(Val self, Val who_68) { Val G_69 = default(Val);
Val pl_70 = default(Val);
Val a_72 = default(Val);
Val dir_73 = default(Val);
Val pos_78 = default(Val);
G_69 = J.Get(self, N.G, ref S[223]);
pl_70 = J.Get(J.Get(G_69, N.player, ref S[224]), N.pos, ref S[225]);
if (J.T(J.Get(J.Get(G_69, N.ui, ref S[226]), N.skipping, ref S[227]))) { return default(Val);
}
if (J.Eq(who_68, (Val)("spark"))) { _ = (who_68 = (Val)("ember"));
}
_ = J.Set(self, N.shot, ref S[228], Val.Null);
_ = J.Set(self, N.only, ref S[229], (J.Eq(who_68, (Val)("ember")) ? (Val)("ember") : Val.Null));
if ((J.Eq(who_68, (Val)("dark")) || J.Eq(who_68, (Val)("sun")))) { Val d_79 = default(Val);
if (J.Eq(who_68, (Val)("dark"))) { _ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_69, N.shake, ref S[230], 0.5d);
_ = M_input.rumble_8(0.6d, 0.3d, 500d);
}
d_79 = (J.NN(out Val t37, J.Get(G_69, N.backdrop, ref S[231])) ? J.Get(t37, N.dir, ref S[232]) : default(Val));
if (J.T(d_79)) { _ = J.Set(self, N.shot, ref S[240], J.F0((_22) => { Val pos_80 = (Val)new Three.Vector3(J.X(pl_70, ref S[233]), (J.Yn(pl_70, ref S[234]) + 9d), J.Z(pl_70, ref S[235]));
Val at_81 = J.M(J.M(pos_80, N.clone, ref S[236]), N.addScaledVector, ref S[237], d_79, 50d);
_ = J.Set(at_81, N.y, ref S[239], (J.Yn(at_81, ref S[238]) - 4d));
return J.O(L8, pos_80, at_81, (J.Eq(who_68, (Val)("dark")) ? 30d : 42d));
}));
}
return default(Val);
}
if (J.Eq(who_68, (Val)("ember"))) { Val w_82 = default(Val);
Val c_83 = default(Val);
Val m_84 = default(Val);
Val d_85 = default(Val);
Val pos_88 = default(Val);
w_82 = J.Get(J.Get(G_69, N.wisps, ref S[241]), N.ember, ref S[242]);
_ = J.Set(w_82, N.pulse, ref S[243], 0.5d);
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(w_82, N.obj, ref S[244]), N.position, ref S[245]), J.O(L9, 40d, J.Get(w_82, N.color, ref S[246]), 4d, 1.4d, 0.4d));
c_83 = (J.T(out Val t38, J.Get(self, N.other, ref S[247])) ? t38 : J.Get(J.Get(G_69, N.keeper, ref S[248]), N.pos, ref S[249]));
m_84 = J.M(J.M(pl_70, N.clone, ref S[250]), N.lerp, ref S[251], c_83, 0.5d);
d_85 = J.M((Val)new Three.Vector3((J.Xn(c_83, ref S[252]) - J.Xn(pl_70, ref S[253])), 0d, (J.Zn(c_83, ref S[254]) - J.Zn(pl_70, ref S[255]))), N.normalize, ref S[256]);
Val far_86(Val q_89) => Lib.Math_minN(J.A0().Add(9d).AddAll(J.M(J.M(M_world.colliders_155, N.filter, ref S[257], J.F1((_24, o_90) => (Val)((J.N(J.Get(o_90, N.top, ref S[260])) > (J.Yn(c_83, ref S[261]) + 1d))))), N.map, ref S[262], J.F1((_25, o_91) => (Val)((Lib.Hypot((J.Xn(o_91, ref S[263]) - J.Xn(q_89, ref S[264])), (J.Zn(o_91, ref S[265]) - J.Zn(q_89, ref S[266]))) - J.Gn(o_91, N.r, ref S[267])))))));
Val at_87(double k_92) => J.M(J.M(m_84, N.clone, ref S[268]), N.add, ref S[269], (Val)new Three.Vector3(((-J.Zn(d_85, ref S[270])) * k_92), 0d, (J.Xn(d_85, ref S[271]) * k_92)));
pos_88 = (J.Gt(far_86(at_87(4.4d)), far_86(at_87((-4.4d)))) ? at_87(4.4d) : at_87((-4.4d)));
_ = J.Set(pos_88, N.y, ref S[276], Lib.Max((J.Yn(pl_70, ref S[272]) + 1.3d), (M_world.groundAt_145(J.Xn(pos_88, ref S[273]), J.Zn(pos_88, ref S[274]), (J.Yn(pl_70, ref S[275]) + 3d)) + 0.9d)));
_ = J.Set(self, N.shot, ref S[287], J.F0((_27) => { _ = J.M(J.M(J.M(J.Get(J.Get(w_82, N.obj, ref S[277]), N.position, ref S[278]), N.copy, ref S[279], pl_70), N.lerp, ref S[280], c_83, 0.42d), N.setY, ref S[281], ((J.Yn(pl_70, ref S[282]) + 1.75d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[283])) * 1.5d)) * 0.08d)));
return J.O(L8, pos_88, J.M(J.M(m_84, N.clone, ref S[284]), N.setY, ref S[285], (J.Yn(pl_70, ref S[286]) + 0.95d)), 44d);
}));
return default(Val);
}
Val o_71 = (J.T(out Val t39, (J.T(out Val t40, (J.T(out Val t41, (J.NN(out Val t42, J.Get(G_69, N.cold, ref S[288])) ? J.M(t42, N.at, ref S[289], who_68) : default(Val))) ? t41 : (J.NN(out Val t43, J.Get(G_69, N.loss, ref S[290])) ? J.M(t43, N.at, ref S[291], who_68) : default(Val)))) ? t40 : (J.Is1(out Val t45, J.O(L10, J.F0((_28) => J.Get(J.Get(G_69, N.keeper, ref S[292]), N.pos, ref S[293])), J.F0((_29) => J.Get(J.Get(J.Get(G_69, N.sun, ref S[294]), N.orrin, ref S[295]), N.pos, ref S[296])), J.F0((_30) => J.Get(J.Get(J.Get(G_69, N.sun, ref S[297]), N.keeper, ref S[298]), N.pos, ref S[299])), J.F0((_31) => J.M(J.Get(G_69, N.road, ref S[300]), N.larkPos, ref S[301])), J.F0((_32) => (J.NN(out Val t44, J.Get(J.Get(J.Get(G_69, N.kin, ref S[302]), N.a, ref S[303]), N.main, ref S[304])) ? J.Get(t44, N.pos, ref S[305]) : default(Val))))) && J.NN(out Val t46, J.GetK(t45, who_68)) ? J.CS(t46, t45) : default(Val)))) ? t39 : (J.NN(out Val t47, J.Get(G_69, N.lands, ref S[306])) ? J.M(t47, N.at, ref S[307], who_68) : default(Val)));
if (!J.T(o_71)) { return default(Val);
}
_ = J.Set(self, N.other, ref S[308], o_71);
a_72 = J.M(o_71, N.clone, ref S[309]);
dir_73 = J.M(J.M(J.M(pl_70, N.clone, ref S[310]), N.sub, ref S[311], a_72), N.setY, ref S[312], 0d);
_ = J.Set(J.Get(G_69, N.player, ref S[316]), N.yaw, ref S[317], Lib.Atan2((-J.Xn(dir_73, ref S[314])), (-J.Zn(dir_73, ref S[315]))));
if ((J.N(J.M(dir_73, N.lengthSq, ref S[319])) < 0.1d)) { _ = J.M(dir_73, N.set, ref S[320], 0d, 0d, 1d);
}
_ = J.M(dir_73, N.normalize, ref S[321]);
Val at_74(double sd_93) => J.M(J.M(J.M(a_72, N.clone, ref S[322]), N.addScaledVector, ref S[323], dir_73, 3.6d), N.add, ref S[324], (Val)new Three.Vector3(((-J.Zn(dir_73, ref S[325])) * sd_93), 0d, (J.Xn(dir_73, ref S[326]) * sd_93)));
Val clear_75(Val p_94) => Lib.Math_minN(J.A0().Add(9d).AddAll(J.M(J.M(M_world.colliders_155, N.filter, ref S[327], J.F1((_35, c_95) => (Val)((J.N(J.Get(c_95, N.top, ref S[330])) > (J.Yn(a_72, ref S[331]) + 1d))))), N.map, ref S[332], J.F1((_36, c_96) => (Val)((Lib.Hypot((J.Xn(c_96, ref S[333]) - J.Xn(p_94, ref S[334])), (J.Zn(c_96, ref S[335]) - J.Zn(p_94, ref S[336]))) - J.Gn(c_96, N.r, ref S[337])))))));
Val L_76 = at_74(2.1d);
Val R_77 = at_74((-2.1d));
pos_78 = (J.Ge(clear_75(L_76), clear_75(R_77)) ? L_76 : R_77);
_ = J.Set(pos_78, N.y, ref S[342], Lib.Max((J.Yn(a_72, ref S[338]) + 1.75d), (M_world.groundAt_145(J.Xn(pos_78, ref S[339]), J.Zn(pos_78, ref S[340]), (J.Yn(a_72, ref S[341]) + 3d)) + 1d)));
_ = J.Set(self, N.shot, ref S[346], J.F0((_37) => J.O(L11, pos_78, J.M(J.M(a_72, N.clone, ref S[343]), N.setY, ref S[344], (J.Yn(a_72, ref S[345]) + 1.15d)))));
return default(Val);
}
public static Val Story_21_tell(Val self, Val quiet_97) { Val G_98 = default(Val);
Val k_99 = default(Val);
G_98 = J.Get(self, N.G, ref S[347]);
k_99 = J.Get(J.Get(self, N.S, ref S[348]), N.told, ref S[349]);
Val end_100 = J.F0((_39) => { _ = J.Set(J.Get(self, N.S, ref S[351]), N.told, ref S[352], J.Add(k_99, (Val)(1d)));
Val c_101 = J.GetK(CHAPTERS_15, J.Add(k_99, (Val)(1d)));
Val W_102 = J.Get(J.Get(G_98, N.state, ref S[353]), N.wonders, ref S[354]);
if ((J.N(J.Add(k_99, (Val)(1d))) >= 2d)) { { Arr t50 = J.It(J.Get(c_101, N.worlds, ref S[355])); for (int it50 = 0; it50 < t50.n; it50++) { Val w_104 = t50.a[it50];
{ _ = J.SetK(W_102, w_104, 1d);
} } }
}
Val goal_103 = ((J.Eq(J.Add(k_99, (Val)(1d)), (Val)(1d)) && !J.T(J.Get(W_102, N.cinder, ref S[356]))) ? (Val)("Light the five star stones on Duskmoor and look through the telescope") : (J.Eq(J.Add(k_99, (Val)(1d)), (Val)(2d)) ? (Val)(string.Concat(new string[] { J.S(J.Get(c_101, N.goal, ref S[357])), " &nbsp; ", J.S(J.M(J.Get(G_98, N.missions, ref S[358]), N.count, ref S[359])), " / ", J.S(J.Get(self, N.gate, ref S[360])) })) : J.Get(c_101, N.goal, ref S[361])));
if (!J.T(quiet_97)) { _ = J.M(J.Get(G_98, N.ui, ref S[362]), N.banner, ref S[363], string.Concat("chapter ", J.S(J.GetK(J.A("one", "two", "three", "four"), J.Add(k_99, (Val)(1d))))), J.Get(c_101, N.name, ref S[364]), J.Get(c_101, N.sub, ref S[365]));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_input.rumble_8(0.6d, 0.6d, 500d);
_ = J.M(J.Get(G_98, N.ui, ref S[366]), N.objective, ref S[367], goal_103, 14d);
if ((J.T(J.Len(J.Get(c_101, N.worlds, ref S[368]))) && (J.N(J.Add(k_99, (Val)(1d))) >= 2d))) { _ = J.M(J.Get(G_98, N.ui, ref S[369]), N.hint, ref S[370], string.Concat(J.S(J.Len(J.Get(c_101, N.worlds, ref S[371]))), " new worlds on the star map. Visit them whenever you like, or not at all."), 12d);
}
}
_ = J.M(G_98, N.save, ref S[372]);
return default(Val);
});
if (J.T(quiet_97)) { _ = J.C(end_100);
} else { _ = J.M(self, N.scene, ref S[373], J.GetK(TURNS_16, k_99), end_100);
}
return default(Val);
}
public static Val Story_21_woke(Val self, Val isle_105) { Val G_106 = J.Get(self, N.G, ref S[374]);
if (!J.T(J.M(J.Get(J.At(CHAPTERS_15, 2d), N.worlds, ref S[375]), N.includes, ref S[376], isle_105))) { return (Val)(false);
}
_ = J.M(G_106, N.addMotes, ref S[377], 60d);
_ = J.M(J.Get(G_106, N.ui, ref S[378]), N.objective, ref S[379], string.Concat(J.S(J.Get(J.GetK(J.Get(self, N.ISLE, ref S[380]), isle_105), N.name, ref S[381])), " is awake"), 14d);
_ = J.M(J.Get(G_106, N.ui, ref S[382]), N.hint, ref S[383], "There may be something lying by the heartstone.", 10d);
return (Val)(true);
}
public static Val Story_21_folk(Val self, Val id_107) { if (J.T(J.Get(J.Get(J.Get(self, N.G, ref S[384]), N.state, ref S[385]), N.sunEnd, ref S[386]))) { double k_108 = J.N(J.M(Lib.Object_keys(LATER_17), N.indexOf, ref S[387], id_107));
return J.At(MORNING_18, (Lib.Max(0d, k_108) % J.Len(MORNING_18)));
}
return (J.T(out Val t51, J.GetK(LATER_17, id_107)) ? t51 : (Val)("Safe travels, and thanks again for your help!"));
}
public static Val Story_21_fireAt(Val self) { return (Val)(false);
}
public static Val Story_21_waterAt(Val self) { return (Val)(false);
}
public static Val Story_21_gust(Val self) { return default(Val);
}
public static Val Story_21_targets(Val self) { return default(Val);
}
public static Val Story_21_solidHit(Val self) { return (Val)(false);
}
public static Val Story_21_pound(Val self) { return default(Val);
}
public static Val Story_21_interact(Val self, Val pl_109) { Val pg_110 = default(Val);
pg_110 = J.M(J.Get(self, N.pages, ref S[388]), N.find, ref S[389], J.F1((_49, q_111) => (J.T(out Val t52, J.Get(J.Get(q_111, N.g, ref S[390]), N.visible, ref S[391])) ? (Val)((J.N(J.M(J.Get(q_111, N.at, ref S[394]), N.distanceTo, ref S[395], pl_109)) < 2.4d)) : t52)));
if (!J.T(pg_110)) { return Val.Null;
}
return J.O(L12, "<span class=\"btn x\">X</span> Read the letter", J.F0((_50) => { Val G_112 = default(Val);
G_112 = J.Get(self, N.G, ref S[396]);
_ = J.SetK(J.Get(J.Get(self, N.S, ref S[400]), N.pages, ref S[401]), J.Get(pg_110, N.id, ref S[399]), 1d);
_ = J.Set(J.Get(pg_110, N.g, ref S[403]), N.visible, ref S[404], false);
_ = M_audio.sfx_20((Val)("spark"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(pg_110, N.at, ref S[405]), N.clone, ref S[406]), N.setY, ref S[407], (J.Yn(J.Get(pg_110, N.at, ref S[408]), ref S[409]) + 1.3d)), J.O(L9, 24d, 16767114d, 3d, 0.9d, 0.3d));
_ = J.M(G_112, N.save, ref S[410]);
Val l_113 = J.GetK(M_letters.LETTERS_1, J.Get(pg_110, N.id, ref S[411]));
_ = J.M(J.Get(G_112, N.ui, ref S[412]), N.say, ref S[413], string.Concat("A letter from the sun, number ", J.S(J.At(l_113, 0d))), J.A(J.At(l_113, 1d)), J.F0((_51) => J.M(G_112, N.hintOnce, ref S[414], "pages", "You can read the letters again in the pause menu, under Story.", 8d)));
return default(Val);
}));
}
public static Val Story_21_update(Val self, Val dt_114) { _ = J.Set(self, N.t, ref S[416], J.Add(J.Get(self, N.t, ref S[415]), dt_114));
Val G_115 = J.Get(self, N.G, ref S[417]);
Val lv_116 = J.Get(G_115, N.level, ref S[418]);
if (J.T(J.Get(self, N.playing, ref S[419]))) { _ = J.Set(G_115, N.camView, ref S[426], (J.T((J.NN(out Val t55, J.Get(G_115, N.loss, ref S[420])) ? J.Get(t55, N.frame, ref S[421]) : default(Val))) ? J.M(J.Get(G_115, N.loss, ref S[422]), N.frame, ref S[423]) : (J.T(J.Get(self, N.shot, ref S[424])) ? J.M(self, N.shot, ref S[425]) : Val.Null)));
_ = J.M(self, N.wisps, ref S[427], false);
}
_ = J.Set(J.Get(self, N.mark, ref S[429]), N.visible, ref S[430], false);
{ Arr t57 = J.It(J.Get(self, N.pages, ref S[431])); for (int it57 = 0; it57 < t57.n; it57++) { Val p_117 = t57.a[it57];
{ _ = J.Set(J.Get(p_117, N.g, ref S[436]), N.visible, ref S[437], (J.T(out Val t59, (Val)(J.Eq(J.Get(p_117, N.id, ref S[433]), lv_116))) ? J.M(self, N.pageAt, ref S[434], J.Get(p_117, N.id, ref S[435])) : t59));
if (J.T(J.Get(J.Get(p_117, N.g, ref S[438]), N.visible, ref S[439]))) { _ = J.Set(J.Get(self, N.mark, ref S[441]), N.visible, ref S[442], true);
_ = J.M(J.Get(J.Get(self, N.mark, ref S[443]), N.position, ref S[444]), N.copy, ref S[445], J.Get(p_117, N.at, ref S[446]));
_ = J.Set(J.Tmp(out Val t61, J.Get(J.Get(p_117, N.m, ref S[447]), N.rotation, ref S[448])), N.y, ref S[450], (J.Yn(t61, ref S[449]) + (J.N(dt_114) * 0.8d)));
_ = J.Set(J.Get(J.Get(p_117, N.m, ref S[454]), N.position, ref S[455]), N.y, ref S[456], (1.3d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[453])) * 1.6d)) * 0.1d)));
}
} } }
if (((J.T((J.NN(out Val t63, J.Get(G_115, N.loss, ref S[457])) ? J.M(t63, N.gone, ref S[458]) : default(Val))) && !J.T(J.Get(self, N.playing, ref S[459]))) && J.T(J.M(self, N.ready, ref S[460])))) { _ = J.M(self, N.tell, ref S[461], true);
}
_ = J.Set(J.Get(self, N.beam, ref S[467]), N.visible, ref S[468], (J.T(out Val t65, (Val)((J.Eq(lv_116, (Val)("home")) && !J.T(J.Get(self, N.playing, ref S[463]))))) ? (J.T(out Val t67, J.M(self, N.ready, ref S[464])) ? t67 : (Val)(!!J.T((J.NN(out Val t68, J.Get(G_115, N.loss, ref S[465])) ? J.M(t68, N.canSup, ref S[466]) : default(Val))))) : t65));
return default(Val);
}
public static Val Story_21_next(Val self) { Val G_118 = J.Get(self, N.G, ref S[469]);
if (J.T(J.M(self, N.ready, ref S[470]))) { return ((J.Eq(J.Get(G_118, N.level, ref S[471]), (Val)("home")) || J.Eq(J.C(M_atlas.worldOfLevel_16, J.Get(G_118, N.level, ref S[472])), (Val)("wisp"))) ? J.O(L13, "Talk to Sable", J.Get(J.Get(G_118, N.keeper, ref S[473]), N.pos, ref S[474])) : J.O(L13, "Sail home and talk to Sable", J.Get(J.Get(J.Get(G_118, N.voyage, ref S[475]), N.ship, ref S[476]), N.position, ref S[477])));
}
return Val.Null;
}
public static Val Story_21_page(Val self) { Val S_119 = default(Val);
bool end_121 = default(bool);
string h_123 = default(string);
S_119 = J.Get(self, N.S, ref S[478]);
Val s_120 = J.Get(J.Get(self, N.G, ref S[479]), N.state, ref S[480]);
end_121 = !!J.T(J.Get(s_120, N.sunEnd, ref S[481]));
Val n_122 = J.M(J.Get(J.Get(self, N.G, ref S[482]), N.missions, ref S[483]), N.count, ref S[484]);
h_123 = string.Concat(new string[] { "<div style=\"float:right\">", M_road.sunIcon_25(n_122, "11vh"), "</div><div class=\"pg-h\">Pieces of the sun &nbsp;", J.S(n_122), " / ", J.S(J.Get(self, N.gate, ref S[485])), "</div>" });
_ = J.M(CHAPTERS_15, N.forEach, ref S[486], J.F2((_55, c_125, k_126) => { bool over_127 = (J.Lt(k_126, J.Get(S_119, N.told, ref S[488])) || end_121);
if (J.Gt(k_126, J.Get(S_119, N.told, ref S[490]))) { return default(Val);
}
_ = (h_123 += string.Concat(new string[] { "<div class=\"pg-h\">", J.S(J.Add(k_126, (Val)(1d))), ". ", J.S(J.Get(c_125, N.name, ref S[491])), "</div><p class=\"pg-p\">", J.S((over_127 ? J.Get(c_125, N.so, ref S[492]) : (Val)((((J.S(J.Get(c_125, N.sub, ref S[493])) + " ") + J.S((J.T(out Val t69, (J.NN(out Val t70, J.M(J.Get(J.Get(self, N.G, ref S[494]), N.atlas, ref S[495]), N.next, ref S[496])) ? J.Get(t70, N.t, ref S[497]) : default(Val))) ? t69 : J.Get(c_125, N.goal, ref S[498])))) + ".")))), "</p>" }));
return default(Val);
}));
Val l_124 = (J.T(out Val t71, (J.NN(out Val t72, J.Get(J.Get(self, N.G, ref S[499]), N.cold, ref S[500])) ? J.M(t72, N.heard, ref S[501]) : default(Val))) ? t71 : J.A());
if (J.T(J.Len(l_124))) { _ = (h_123 += (string.Concat("<div class=\"pg-h\">Letters from the sun &nbsp;", J.S(J.Len(l_124)), " / 41</div>") + J.S(J.M(J.M(l_124, N.map, ref S[502], J.F1((_56, q_128) => (Val)(string.Concat(new string[] { "<p class=\"pg-p\"><b>", J.S(J.At(q_128, 0d)), "</b> &nbsp;<i>", J.S(J.At(q_128, 1d)), "</i></p>" })))), N.join, ref S[503], ""))));
}
return (Val)(h_123);
}
}
}

// Written by unity/tools/translate from src/story.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_story {
static readonly Site[] S = new Site[481];
static readonly Lit L0 = new Lit(N.sable, N.ember, N.lark, N.bram, N.orrin, N.dark, N.gloam, N.keeper, N.hush, N.page, N.daybook);
static readonly Lit L1 = new Lit(N.name, N.sub, N.worlds, N.need, N.goal, N.so);
static readonly Lit L2 = new Lit(N.cinder, N.rime, N.clock, N.tide, N.bloom, N.moon, N.dune, N.storm, N.prism, N.echo, N.cap, N.bub, N.tee, N.roll, N.ring, N.year, N.tind, N.weir, N.wool, N.trun, N.lode, N.slip, N.sway, N.span, N.mum, N.gliss);
static readonly Lit L3 = new Lit(N.ferro, N.brannoch, N.pell, N.marrow, N.tamsin, N.luma, N.sef, N.corra, N.iris, N.wynn, N.fennel, N.coral, N.quill, N.tobin, N.wenna, N.aldo, N.hollis, N.brook, N.wendel, N.bram, N.hobb, N.ottilie, N.pim, N.posy, N.marlo, N.ivo);
static readonly Lit L4 = new Lit(N.told, N.pages, N.v);
static readonly Lit L5 = new Lit(N.color, N.emissive, N.side);
static readonly Lit L6 = new Lit(N.id, N.at, N.g, N.m);
static readonly Lit L7 = new Lit(N.sable, N.bram, N.lark);
static readonly Lit L8 = new Lit(N.sun, N.spark);
static readonly Lit L9 = new Lit(N.pos, N.at, N.fov);
static readonly Lit L10 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L11 = new Lit(N.sable, N.orrin, N.keeper, N.lark, N.bram);
static readonly Lit L12 = new Lit(N.pos, N.at);
static readonly Lit L13 = new Lit(N.html, N.act);
static readonly Lit L14 = new Lit(N.t, N.at);
public static Val WHO_13;
public static Val CHAPTERS_14;
public static Val PAGES_15;
public static Val TURNS_16;
public static Val LATER_17;
public static Val MORNING_18;
public static Val FREED_19;
public static Val GIVEN_20;
public static readonly Cls Story_21 = new Cls("Story");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; WHO_13 = default(Val); CHAPTERS_14 = default(Val); PAGES_15 = default(Val); TURNS_16 = default(Val); LATER_17 = default(Val); MORNING_18 = default(Val); FREED_19 = default(Val); GIVEN_20 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_atlas.Init();
M_road.Init();
Main();
}
static Val Main() { Val self = default(Val);
WHO_13 = J.O(L0, "Sable, keeper of the lantern", "Ember", "Lark, the lamplighter", "Bram, the gardener", "Orrin, the wayfarer", "Something in the dark", "The Gloam", "The keeper of the sun", "The Hush", "A page in Orrin's hand", "A page from a daybook");
CHAPTERS_14 = J.A(J.O(L1, "The Long Night", "Where did the sun go?", J.A(), 0d, "Find the pieces of the sun on the home islands", "One morning the sun cracked and fell out of the sky in pieces. You put out your hand to keep one lantern lit, and slept for three years. Then you went out and started bringing the pieces home, and up on Hushpeak you beat the thing that had been putting out every light. At the end it told you it was only a hand. So whose hand was it?"), J.O(L1, "The Cold Road", "Four pieces she hasn't got", J.A("cinder", "rime", "clock", "tide"), 4d, "Follow Orrin's road: Cinderglass, Rimehollow, Clockroot, Tidewell", "Orrin sailed to the sun to find out why it was fading, and the ship came home empty. You followed the same road and read the pages left along it. Something was holding on to the sun and wouldn't let go, so Orrin broke it, on purpose. Now you're putting it back together, and that something has noticed."), J.O(L1, "The Broken Sun", "Every last piece of it", J.A("bloom", "moon", "dune", "storm", "prism", "echo", "cap", "bub", "tee", "roll", "ring", "year", "tind", "weir", "wool", "trun", "lode", "slip", "sway", "span", "mum", "gliss"), 0d, "Bring all fourteen pieces of the sun home", "Fourteen pieces fell where people could find them. The smallest one came down in Sable's yard, no bigger than an egg. You gave it everything you had, and it woke up. It's been sitting on your shoulder ever since, talking."), J.O(L1, "Morning", "The light goes home", J.A(), 0d, "Sail into the sun", "You carried the sun back to the one who was too scared to share it, and you gave it away."));
PAGES_15 = J.O(L2, J.A("page", "Day 9. This whole world is made of fire, and the people here are still freezing. Their heartstone went dark, exactly like ours did.", "Something got here before me. It didn't break anything or leave any tracks. It just took the light and went."), J.A("page", "Day 30. The last time I visited, this place was warm enough to give me a sunburn. Now it's solid ice.", "I've been measuring the light on every world I pass. They're all getting dimmer at the same speed, so there's nothing wrong with the worlds. Something is wrong with the sun."), J.A("page", "The clocks here run on daylight, and they're all slowing down together. Something is taking light out of the sun, a little more every day.", "I'm going to go and ask it to stop. You'd be surprised how often that works."), J.A("page", "This is my last stop before the sun. Sable told me to bring a hat. I didn't bring a hat.", "If the ship comes home without me, that's because I told it to. Please don't send anyone after me, Sable. (I know you'll send someone.)"), J.A("page", "I've been watching it for two days. It isn't eating the light, which is what I expected. It's holding on to it with both arms, like a child who won't put the cat down."), J.A("page", "It never sleeps. It spends all night counting the light, and every time there's a little less than before, it panics and squeezes harder."), J.A("page", "I asked it to stop. It said, \"If I let go, the light will run out.\" It was very polite about it.", "I've never been so frightened in my life."), J.A("page", "Today I tried fighting it. I used fire, wind, everything I had. Whatever I throw at it, it just catches and keeps."), J.A("page", "It's strong enough to hold on to one big thing forever. But what if it was a lot of little things, all falling in different directions? Nobody has that many hands."), J.A("page", "There's a big hammer in here, for repairing the lamps. I've been staring at it all day and thinking something terrible.", "I shut it in a cupboard so I'd stop looking at it. It hasn't helped."), J.A("page", "If I break the sun and I'm wrong, everybody gets years of darkness, and it's my fault.", "If I'm right, they still get years of darkness. But the pieces will be out there, where someone kind might find them and put things right."), J.A("page", "Sable, I'm about to do something awful, and I can't think of another way. Please keep your lantern lit. As long as one light stays on somewhere, we can fix this."), J.A("daybook", "Cleaned the lamps, fed the sun, and sent the morning out to every world. It was a good day. I love this job."), J.A("daybook", "A child on Tumbledown waved at the sunrise this morning, so I waved back. I know they can't see me from there, but it made my whole day."), J.A("daybook", "They've made me Sun Mage! There's only ever one at a time. They gave me a white cloak with a sun on the back, and there was cake."), J.A("daybook", "I measured the sun today, and there's slightly less light than last year. I'm sure it's nothing. I measured it four more times."), J.A("daybook", "I've had an idea. If I send out a little less light each morning, nobody will notice, and the sun will last longer. I'm only being careful."), J.A("daybook", "They noticed. They wrote to ask why the mornings are so dark. I tried to explain that I'm saving it for them. They'll thank me one day."), J.A("daybook", "I didn't send the morning out today. The light is safer in here with me.", "I went to sign my name at the bottom of this page, and I couldn't remember what it was."), J.A("page", "To whoever comes looking for me: by the time you find this, you'll be far more powerful than I ever was. That's the part I'm worried about, so please read the other pages too."), J.A("page", "Be careful with the pieces. I only held one for a minute, and I was already planning all the things I could do if I kept it."), J.A("page", "The smallest piece came down over Lantern Rest. I watched it all the way. If anybody can keep a light going, it's Sable. One light has to stay on."), J.A("page", "When you get here, don't try to take the sun back by force. Taking it is what caused all this.", "You need to do the opposite. Give it the light you're carrying."), J.A("page", "It's sealing me in amber, and it's up to my knees now. It doesn't hurt. I think it wants to keep me safe, the way it keeps everything.", "It honestly believes it's helping. That's the saddest part."), J.A("page", "While I was swinging the hammer, it reached up and touched its own face, as if it had forgotten it had one.", "There's still a person in there. Please try to get them out."), J.A("page", "This is my last page. My fingers are freezing, which is ridiculous, because I'm sitting inside the sun.", "Tell Sable I'm sorry about the hat. I really should have brought the hat."));
TURNS_16 = J.A(J.A(J.A("sable", "You did it. I could see it from here. Half the sky lit up.", "What did it say to you, at the end?"), J.A("ember", "It said it was only a hand!"), J.A("sable", "A hand.", "Then there's a lot more of it somewhere. That's a horrible thought. I'm going to put the kettle on.", J.F1((_1, s_22) => (Val)((J.T((J.NN(out Val t1, J.Get(s_22, N.wonders, ref S[0])) ? J.Get(t1, N.cinder, ref S[1]) : default(Val))) ? "You've already seen that burning world through the telescope. Orrin went that way too. I think you should follow." : "There's an old telescope on Duskmoor that can see past our sky. Light the five star stones around it and take a look. I think that's the way Orrin went."))))), J.A(J.A("sable", "I've put all the pages in order. They're badly burned, but I'd know that handwriting anywhere.", "Orrin got there. Something had its arms around the sun, and it was keeping a little more of the light for itself every day. Orrin asked it to stop. Then Orrin tried to make it stop.", "And then Orrin picked up a hammer."), J.A("sun", "It was Orrin who broke the sun.", "My best friend did that to us. On purpose."), J.A("sable", "I was so angry, I had to go and stand outside. But I think I understand it. That thing could hold on to the sun forever. It couldn't hold on to fourteen pieces, all falling in different directions."), J.A("dark", "So that's where it all went.", "I looked and looked, and I couldn't find them.", "Thank you for collecting them for me. Bring them here when you have them all."), J.A("ember", "I don't like that voice."), J.A("sable", "Me neither. Come here, both of you.", J.F3((_2, s_23, n_24, gate_25) => (Val)((J.Lt(n_24, gate_25) ? "It doesn't get them. We find the rest, we keep them in the lighthouse, and then we decide who gets a sun and who doesn't." : "It doesn't get them. They're ours, and they're staying in the lighthouse until we say so."))), "Your map's gone all bright, by the way. There are a lot of worlds past Tidewell. You don't have to help every one of them. But I know you.")), J.A(J.A("sable", "That's fourteen. That's all of them.", "Except it isn't. There's something I never told you about the morning it broke.", "A fifteenth piece came down. It landed right there in the yard, no bigger than an egg. I put it in my lantern to keep one light burning, and I couldn't get it to catch.", "You were only here to fix my roof. You put your hand on the glass and gave it everything you had, and you fell over.", "It burned for three years. Then one night it went out. And in the morning there was somebody very small sitting on your pillow, asking me what a spoon was."), J.A("ember", "That was me! I asked that!"), J.A("spark", "That was you."), J.A("ember", "So I'm a piece of the sun?"), J.A("spark", "You're the smallest piece of the sun, and you've got his spark in you. That's why you never stop talking."), J.A("ember", "He never talks."), J.A("spark", "No. You got all of it."), J.A("sable", "The gate's open. I've packed the pieces for you. Mind your fingers, they're warm.", "Go and bring my friend home. And please, take a hat.")));
LATER_17 = J.O(L3, "I used to think my glass was beautiful because I was good at this. Turns out I just had very good light.", "That hammer was the best thing I ever made. I'd give a lot to have made it worse.", "All the clocks are starting to agree on the time again. They chime at once now. You wouldn't believe how loud it is.", "Those letters are from an old friend of mine, a traveler called Orrin. The last one says \"back by spring\". It doesn't say which spring.", "Have you noticed how the seedlings lean? Even with the sun as weak as it is, they still turn to face it.", "I was outside the morning the sun broke. Everybody remembers the dark. I remember the second before it, when there was light flying everywhere. I feel bad for thinking it was beautiful.", "The morning it happened, all these lights went over the dunes with smoke coming off them. We thought it was fireworks. We clapped!", "You need sunshine behind the rain to get a rainbow. I keep telling the little ones about rainbows, and they think I'm making them up.", "Try looking at what's left of the sun through a clear crystal. It's still in there, a hundred times over.", "Shout something nice before you go. It'll still be echoing around here when you come back.", "My gran used to say that looking after the sun was somebody's job. We all thought she was joking.", "The bubbles used to have rainbows in them, back when the sun was bright. I'd forgotten all about that until you turned up.", "I've weighed everything on this island twice, including me. Nothing's any heavier since the sun broke. It only feels like it.", "When I was little I waved at the sunrise every single morning. I always had a feeling somebody was waving back.", "Everyone thanks the moon for my moon-lilies, but moonlight is just borrowed sunlight. Nobody ever thinks to thank the sun.", "An apple tree gives away everything it's got, every single year. And every year it has more. I think about that a lot.", "Bees save their honey for the winter, but they save it for each other. No bee ever sat on it all by itself.", "If you block the water to save it, it goes green and nobody can drink it. It has to keep moving. My goats taught me that.", "If you hold on to a lumb too tightly, it stops glowing. They only shine when they're with the others.", "A traveler called Orrin wrote to me years ago, to book a seat on the way home. I've kept it free ever since. It's by the window.", "Whoever broke the sun knew how to swing a hammer. It only took one blow. I expect it broke their heart, though.", "Clay needs a light touch. Squeeze it too hard because you're scared of dropping it, and you'll ruin it anyway.", "I built this bridge so I could get home to my family. I think you're doing the same thing, just with a much bigger bridge.", "We once had a parcel addressed to \"The Keeper, The Sun\". Nobody would deliver it that far. It was only a thank-you card. I still feel bad about that.", "The hardest thing an actor ever does is walk off the stage while everyone's still clapping. Some people never manage it.", "Every time I cut a block of ice, the lake just freezes over again. You don't run out by using it. I wish more people knew that.");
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
if (!J.T(J.Get(s_29, N.story, ref S[9]))) { _ = J.Set(s_29, N.story, ref S[14], J.O(L4, ((J.T(J.Get(s_29, N.sunOpen, ref S[10])) || J.T(J.Get(s_29, N.sunEnd, ref S[11]))) ? 3d : ((J.T(J.Get(s_29, N.heart3, ref S[12])) && J.T(J.Get(s_29, N.ship, ref S[13]))) ? 1d : 0d)), (Val)J.O0(), 2d));
}
if (!J.T(J.Get(J.Get(s_29, N.story, ref S[15]), N.v, ref S[16]))) { _ = J.Set(J.Get(s_29, N.story, ref S[22]), N.told, ref S[23], ((J.T(J.Get(s_29, N.sunOpen, ref S[18])) || J.T(J.Get(s_29, N.sunEnd, ref S[19]))) ? (Val)(3d) : J.At(J.A(0d, 1d, 2d, 2d, 2d, 3d), Lib.Min(5d, J.N(J.Get(J.Get(s_29, N.story, ref S[20]), N.told, ref S[21]))))));
_ = J.Set(J.Get(s_29, N.story, ref S[25]), N.v, ref S[26], 2d);
}
_ = J.Set(self, N.S, ref S[28], J.Get(s_29, N.story, ref S[27]));
if ((J.N(J.Get(J.Get(self, N.S, ref S[31]), N.told, ref S[32])) >= 2d)) { { Arr t5 = J.It(J.Get(J.At(CHAPTERS_14, 2d), N.worlds, ref S[33])); for (int it5 = 0; it5 < t5.n; it5++) { Val w_34 = t5.a[it5];
{ _ = J.SetK(W_30, w_34, 1d);
} } }
}
paper_31 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L5, 15917756d, 4864540d, Three.DoubleSide)));
geo_32 = (Val)new Three.PlaneGeometry(0.62d, 0.8d, 6d, 8d);
Val p_33 = J.Get(J.Get(geo_32, N.attributes, ref S[34]), N.position, ref S[35]);
{ double i_35 = 0d;
for (; (i_35 < J.N(J.Get(p_33, N.count, ref S[37]))); i_35++) { { _ = J.M(p_33, N.setZ, ref S[38], i_35, ((Lib.Sin((J.N(J.M(p_33, N.getY, ref S[39], i_35)) * 5d)) * 0.06d) + (Math.Pow(J.N(J.M(p_33, N.getX, ref S[40], i_35)), 2d) * 0.3d)));
} } }
_ = J.M(geo_32, N.computeVertexNormals, ref S[41]);
_ = J.Set(self, N.pages, ref S[68], J.M(Lib.Object_keys(PAGES_15), N.map, ref S[42], J.F1((_4, id_36) => { Val h_37 = J.GetK(J.Get(G_26, N.heartOf, ref S[43]), id_36);
Val at_38 = J.M(J.M(J.Get(h_37, N.pos, ref S[44]), N.clone, ref S[45]), N.add, ref S[46], (Val)new Three.Vector3((-3.2d), 0d, (-2.6d)));
_ = J.Set(at_38, N.y, ref S[53], Lib.Max((J.Yn(J.Get(h_37, N.pos, ref S[47]), ref S[48]) + 0.4d), M_world.groundAt_144(J.Xn(at_38, ref S[49]), J.Zn(at_38, ref S[50]), (J.Yn(J.Get(h_37, N.pos, ref S[51]), ref S[52]) + 2d))));
Val g_39 = (Val)new Three.Group();
_ = J.M(J.Get(g_39, N.position, ref S[54]), N.copy, ref S[55], at_38);
Val m_40 = (Val)new Three.Mesh(geo_32, paper_31);
_ = J.Set(J.Get(m_40, N.position, ref S[57]), N.y, ref S[58], 1.3d);
_ = J.Set(m_40, N.castShadow, ref S[59], true);
_ = J.M(g_39, N.add, ref S[60], m_40);
Val gl_41 = M_fx.glowSprite_24((Val)(16767114d), 2.6d, 0.4d);
_ = J.Set(J.Get(gl_41, N.position, ref S[62]), N.y, ref S[63], 1.3d);
_ = J.M(g_39, N.add, ref S[64], gl_41);
_ = J.Set(g_39, N.visible, ref S[65], false);
_ = J.M(J.Get(G_26, N.scene, ref S[66]), N.add, ref S[67], g_39);
return J.O(L6, id_36, at_38, g_39, m_40);
})));
_ = J.Set(self, N.beam, ref S[69], M_fx.lightBeam_29((Val)(16767370d), 18d, 0.9d));
_ = J.M(J.Get(J.Get(self, N.beam, ref S[70]), N.position, ref S[71]), N.copy, ref S[72], J.Get(J.Get(G_26, N.keeper, ref S[73]), N.pos, ref S[74]));
_ = J.Set(J.Get(self, N.beam, ref S[76]), N.visible, ref S[77], false);
_ = J.M(J.Get(G_26, N.scene, ref S[78]), N.add, ref S[79], J.Get(self, N.beam, ref S[80]));
_ = J.Set(self, N.mark, ref S[81], M_fx.lightBeam_29((Val)(16769704d), 9d, 0.45d));
_ = J.Set(J.Get(self, N.mark, ref S[83]), N.visible, ref S[84], false);
_ = J.Set(J.Get(J.Get(self, N.mark, ref S[87]), N.userData, ref S[88]), N.global, ref S[89], true);
_ = J.M(J.Get(G_26, N.scene, ref S[90]), N.add, ref S[91], J.Get(self, N.mark, ref S[92]));
return default(Val);
}
public static Val Story_21_get_ch(Val self) { return (Val)(Lib.Min((J.Len(CHAPTERS_14) - 1d), J.N(J.Get(J.Get(self, N.S, ref S[93]), N.told, ref S[94]))));
}
public static Val Story_21_awake(Val self, Val w_42) { Val s_43 = default(Val);
s_43 = J.Get(J.Get(self, N.G, ref S[95]), N.state, ref S[96]);
return (J.Eq(w_42, (Val)("cinder")) ? J.M(M_world.CINDER_ISLES_34, N.every, ref S[97], J.F1((_7, id_44) => J.GetK(s_43, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[98]), id_44), N.flag, ref S[99])))) : (Val)(!!J.T(J.GetK(s_43, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[100]), w_42), N.flag, ref S[101])))));
}
public static Val Story_21_count(Val self, Val p8_0) { Val k_45 = J.Def(p8_0) ? p8_0 : J.Get(self, N.ch, ref S[102]);
return (Val)(J.Len(J.M(J.Get(J.GetK(CHAPTERS_14, k_45), N.worlds, ref S[103]), N.filter, ref S[104], J.F1((_9, w_46) => J.M(self, N.awake, ref S[105], w_46)))));
}
public static Val Story_21_ready(Val self) { Val s_47 = J.Get(J.Get(self, N.G, ref S[106]), N.state, ref S[107]);
Val k_48 = J.Get(J.Get(self, N.S, ref S[108]), N.told, ref S[109]);
if (((J.N(k_48) >= J.Len(TURNS_16)) || !J.T((J.NN(out Val t11, J.Get(J.Get(self, N.G, ref S[110]), N.loss, ref S[111])) ? J.Get(J.Get(t11, N.S, ref S[112]), N.done, ref S[113]) : default(Val))))) { return (Val)(false);
}
return (Val)((J.Eq(k_48, (Val)(0d)) ? false : ((!!J.T(J.Get(s_47, N.heart3, ref S[114])) && J.Ge(J.M(self, N.count, ref S[117], k_48), J.Get(J.GetK(CHAPTERS_14, k_48), N.need, ref S[118]))) && ((J.N(k_48) < 2d) || (J.Ge(J.M(J.Get(J.Get(self, N.G, ref S[123]), N.missions, ref S[124]), N.found, ref S[125]), J.Get(self, N.gate, ref S[126])) && !J.T(J.M(J.Get(J.Get(self, N.G, ref S[127]), N.road, ref S[128]), N.waiting, ref S[129])))))));
}
public static Val Story_21_gateOpen(Val self) { return (Val)(((J.N(J.Get(J.Get(self, N.S, ref S[132]), N.told, ref S[133])) >= J.Len(TURNS_16)) || !!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[134]), N.state, ref S[135]), N.sunOpen, ref S[136]))));
}
public static Val Story_21_pageAt(Val self, Val id_49) { Val s_50 = J.Get(J.Get(self, N.G, ref S[137]), N.state, ref S[138]);
return (Val)(((!!J.T(J.GetK(PAGES_15, id_49)) && !J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[139]), N.pages, ref S[140]), id_49))) && !!J.T(J.GetK(s_50, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[141]), id_49), N.flag, ref S[142])))));
}
public static Val Story_21_scene(Val self, Val list_51, Val done_52) { Val G_53 = default(Val);
Val s_54 = default(Val);
Val n_55 = default(Val);
Val q_56 = default(Val);
G_53 = J.Get(self, N.G, ref S[143]);
s_54 = J.Get(G_53, N.state, ref S[144]);
n_55 = (J.T(out Val t14, (J.NN(out Val t15, J.Get(G_53, N.missions, ref S[145])) ? J.M(t15, N.count, ref S[146]) : default(Val))) ? t14 : (Val)(0d));
q_56 = J.M(J.M(list_51, N.map, ref S[147], J.F1((_14, p14_0) => { Val who_58 = J.At(p14_0, 0d);
Val l_59 = J.From(p14_0, 1);
return (J.Eq(who_58, (Val)("do")) ? J.A(who_58, l_59) : J.A(who_58, J.M(J.M(l_59, N.map, ref S[148], J.F1((_15, x_60) => ((J.TypeOf(x_60) == "function") ? J.C(x_60, s_54, n_55, J.Get(self, N.gate, ref S[149])) : x_60))), N.filter, ref S[150], Lib.g_Boolean))); })), N.filter, ref S[151], J.F1((_16, p16_0) => { Val l_61 = J.At(p16_0, 1d);
return (Val)(J.Len(l_61)); }));
_ = J.Set(self, N.playing, ref S[152], true);
_ = J.Set(self, N.other, ref S[165], (J.T(out Val t16, ((J.Eq(J.At(J.At(list_51, 0d), 0d), (Val)("ember")) && J.T(J.At(list_51, 1d))) ? (J.T(out Val t17, J.GetK(J.O(L7, J.Get(J.Get(G_53, N.keeper, ref S[153]), N.pos, ref S[154]), (J.NN(out Val t19, J.Get(G_53, N.kin, ref S[155])) && J.NN(out Val t18, J.Get(J.Get(t19, N.a, ref S[156]), N.main, ref S[157])) ? J.Get(t18, N.pos, ref S[158]) : default(Val)), (J.T(out Val t20, (J.NN(out Val t21, J.Get(G_53, N.loss, ref S[159])) ? J.M(t21, N.at, ref S[160], "lark") : default(Val))) ? t20 : J.M(J.Get(G_53, N.road, ref S[161]), N.larkPos, ref S[162]))), J.At(J.At(list_51, 1d), 0d))) ? t17 : (J.NN(out Val t22, J.Get(G_53, N.cold, ref S[163])) ? J.M(t22, N.at, ref S[164], J.At(J.At(list_51, 1d), 0d)) : default(Val))) : Val.Null)) ? t16 : Val.Null));
_ = J.M(J.Get(G_53, N.ui, ref S[166]), N.showHud, ref S[167], false);
_ = J.M(J.Get(G_53, N.ui, ref S[168]), N.endCall, ref S[169]);
Val step_57(double i_62) { if ((i_62 >= J.Len(q_56))) { _ = J.Set(self, N.playing, ref S[170], false);
_ = J.Set(self, N.shot, ref S[171], Val.Null);
_ = J.Set(G_53, N.camView, ref S[172], Val.Null);
_ = J.Set(self, N.only, ref S[173], Val.Null);
_ = J.M(self, N.wisps, ref S[174], true);
_ = J.M(J.Get(G_53, N.ui, ref S[175]), N.showHud, ref S[176], true);
if (J.NN(out Val t23, J.Get(G_53, N.snapCamera, ref S[177]))) { _ = J.CS(t23, G_53); }
if (J.T(done_52)) { _ = J.C(done_52);
}
return default(Val);
}
Val t24 = J.At(q_56, i_62);
Val who_63 = J.At(t24, 0d);
Val l_64 = J.At(t24, 1d);
if (J.Eq(who_63, (Val)("do"))) { _ = J.CS(J.GetK(J.Tmp(out Val t25, l_64), 0d), t25);
_ = step_57((i_62 + 1d));
return default(Val);
}
_ = J.M(self, N.look, ref S[178], who_63);
_ = J.M(J.Get(G_53, N.ui, ref S[179]), N.say, ref S[180], (J.T(out Val t26, (J.T(out Val t27, J.GetK(WHO_13, (J.T(out Val t28, J.GetK(J.O(L8, "sable", "sable"), who_63)) ? t28 : who_63))) ? t27 : (J.NN(out Val t29, J.Get(G_53, N.cold, ref S[181])) ? J.M(t29, N.named, ref S[182], who_63) : default(Val)))) ? t26 : (J.NN(out Val t30, J.Get(G_53, N.lands, ref S[183])) ? J.M(t30, N.named, ref S[184], who_63) : default(Val))), l_64, J.F0((_18) => step_57((i_62 + 1d))));
return default(Val);
}
_ = step_57(0d);
return default(Val);
}
public static Val Story_21_wisps(Val self, Val on_65) { { Arr t31 = J.Walk(J.Get(J.Get(self, N.G, ref S[185]), N.wisps, ref S[186])); for (int it31 = 0; it31 < t31.n; it31++) { string k_66 = J.S(t31.a[it31]);
{ if (J.T(J.M(J.Get(J.Get(J.Get(self, N.G, ref S[187]), N.state, ref S[188]), N.wisps, ref S[189]), N.includes, ref S[190], k_66))) { _ = J.Set(J.Get(J.GetK(J.Get(J.Get(self, N.G, ref S[195]), N.wisps, ref S[196]), k_66), N.obj, ref S[197]), N.visible, ref S[198], (J.T(out Val t33, on_65) ? t33 : (Val)(J.Eq((Val)(k_66), J.Get(self, N.only, ref S[194])))));
}
} } }
return default(Val);
}
public static Val Story_21_look(Val self, Val who_67) { Val G_68 = default(Val);
Val pl_69 = default(Val);
Val a_71 = default(Val);
Val dir_72 = default(Val);
Val pos_77 = default(Val);
G_68 = J.Get(self, N.G, ref S[199]);
pl_69 = J.Get(J.Get(G_68, N.player, ref S[200]), N.pos, ref S[201]);
if (J.T(J.Get(J.Get(G_68, N.ui, ref S[202]), N.skipping, ref S[203]))) { return default(Val);
}
if (J.Eq(who_67, (Val)("spark"))) { _ = (who_67 = (Val)("ember"));
}
_ = J.Set(self, N.shot, ref S[204], Val.Null);
_ = J.Set(self, N.only, ref S[205], (J.Eq(who_67, (Val)("ember")) ? (Val)("ember") : Val.Null));
if ((J.Eq(who_67, (Val)("dark")) || J.Eq(who_67, (Val)("sun")))) { Val d_78 = default(Val);
if (J.Eq(who_67, (Val)("dark"))) { _ = M_audio.sfx_20((Val)("thunder"), 1d);
_ = J.M(G_68, N.shake, ref S[206], 0.5d);
_ = M_input.rumble_8(0.6d, 0.3d, 500d);
}
d_78 = (J.NN(out Val t34, J.Get(G_68, N.backdrop, ref S[207])) ? J.Get(t34, N.dir, ref S[208]) : default(Val));
if (J.T(d_78)) { _ = J.Set(self, N.shot, ref S[216], J.F0((_21) => { Val pos_79 = (Val)new Three.Vector3(J.X(pl_69, ref S[209]), (J.Yn(pl_69, ref S[210]) + 9d), J.Z(pl_69, ref S[211]));
Val at_80 = J.M(J.M(pos_79, N.clone, ref S[212]), N.addScaledVector, ref S[213], d_78, 50d);
_ = J.Set(at_80, N.y, ref S[215], (J.Yn(at_80, ref S[214]) - 4d));
return J.O(L9, pos_79, at_80, (J.Eq(who_67, (Val)("dark")) ? 30d : 42d));
}));
}
return default(Val);
}
if (J.Eq(who_67, (Val)("ember"))) { Val w_81 = default(Val);
Val c_82 = default(Val);
Val m_83 = default(Val);
Val d_84 = default(Val);
Val pos_87 = default(Val);
w_81 = J.Get(J.Get(G_68, N.wisps, ref S[217]), N.ember, ref S[218]);
_ = J.Set(w_81, N.pulse, ref S[219], 0.5d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_fx.burst_22(J.Get(J.Get(w_81, N.obj, ref S[220]), N.position, ref S[221]), J.O(L10, 40d, J.Get(w_81, N.color, ref S[222]), 4d, 1.4d, 0.4d));
c_82 = (J.T(out Val t35, J.Get(self, N.other, ref S[223])) ? t35 : J.Get(J.Get(G_68, N.keeper, ref S[224]), N.pos, ref S[225]));
m_83 = J.M(J.M(pl_69, N.clone, ref S[226]), N.lerp, ref S[227], c_82, 0.5d);
d_84 = J.M((Val)new Three.Vector3((J.Xn(c_82, ref S[228]) - J.Xn(pl_69, ref S[229])), 0d, (J.Zn(c_82, ref S[230]) - J.Zn(pl_69, ref S[231]))), N.normalize, ref S[232]);
Val far_85(Val q_88) => Lib.Math_minN(J.A0().Add(9d).AddAll(J.M(J.M(M_world.colliders_154, N.filter, ref S[233], J.F1((_23, o_89) => (Val)((J.N(J.Get(o_89, N.top, ref S[236])) > (J.Yn(c_82, ref S[237]) + 1d))))), N.map, ref S[238], J.F1((_24, o_90) => (Val)((Lib.Hypot((J.Xn(o_90, ref S[239]) - J.Xn(q_88, ref S[240])), (J.Zn(o_90, ref S[241]) - J.Zn(q_88, ref S[242]))) - J.Gn(o_90, N.r, ref S[243])))))));
Val at_86(double k_91) => J.M(J.M(m_83, N.clone, ref S[244]), N.add, ref S[245], (Val)new Three.Vector3(((-J.Zn(d_84, ref S[246])) * k_91), 0d, (J.Xn(d_84, ref S[247]) * k_91)));
pos_87 = (J.Gt(far_85(at_86(4.4d)), far_85(at_86((-4.4d)))) ? at_86(4.4d) : at_86((-4.4d)));
_ = J.Set(pos_87, N.y, ref S[252], Lib.Max((J.Yn(pl_69, ref S[248]) + 1.3d), (M_world.groundAt_144(J.Xn(pos_87, ref S[249]), J.Zn(pos_87, ref S[250]), (J.Yn(pl_69, ref S[251]) + 3d)) + 0.9d)));
_ = J.Set(self, N.shot, ref S[263], J.F0((_26) => { _ = J.M(J.M(J.M(J.Get(J.Get(w_81, N.obj, ref S[253]), N.position, ref S[254]), N.copy, ref S[255], pl_69), N.lerp, ref S[256], c_82, 0.42d), N.setY, ref S[257], ((J.Yn(pl_69, ref S[258]) + 1.75d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[259])) * 1.5d)) * 0.08d)));
return J.O(L9, pos_87, J.M(J.M(m_83, N.clone, ref S[260]), N.setY, ref S[261], (J.Yn(pl_69, ref S[262]) + 0.95d)), 44d);
}));
return default(Val);
}
Val o_70 = (J.T(out Val t36, (J.T(out Val t37, (J.T(out Val t38, (J.NN(out Val t39, J.Get(G_68, N.cold, ref S[264])) ? J.M(t39, N.at, ref S[265], who_67) : default(Val))) ? t38 : (J.NN(out Val t40, J.Get(G_68, N.loss, ref S[266])) ? J.M(t40, N.at, ref S[267], who_67) : default(Val)))) ? t37 : (J.Is1(out Val t42, J.O(L11, J.F0((_27) => J.Get(J.Get(G_68, N.keeper, ref S[268]), N.pos, ref S[269])), J.F0((_28) => J.Get(J.Get(J.Get(G_68, N.sun, ref S[270]), N.orrin, ref S[271]), N.pos, ref S[272])), J.F0((_29) => J.Get(J.Get(J.Get(G_68, N.sun, ref S[273]), N.keeper, ref S[274]), N.pos, ref S[275])), J.F0((_30) => J.M(J.Get(G_68, N.road, ref S[276]), N.larkPos, ref S[277])), J.F0((_31) => (J.NN(out Val t41, J.Get(J.Get(J.Get(G_68, N.kin, ref S[278]), N.a, ref S[279]), N.main, ref S[280])) ? J.Get(t41, N.pos, ref S[281]) : default(Val))))) && J.NN(out Val t43, J.GetK(t42, who_67)) ? J.CS(t43, t42) : default(Val)))) ? t36 : (J.NN(out Val t44, J.Get(G_68, N.lands, ref S[282])) ? J.M(t44, N.at, ref S[283], who_67) : default(Val)));
if (!J.T(o_70)) { return default(Val);
}
_ = J.Set(self, N.other, ref S[284], o_70);
a_71 = J.M(o_70, N.clone, ref S[285]);
dir_72 = J.M(J.M(J.M(pl_69, N.clone, ref S[286]), N.sub, ref S[287], a_71), N.setY, ref S[288], 0d);
_ = J.Set(J.Get(G_68, N.player, ref S[292]), N.yaw, ref S[293], Lib.Atan2((-J.Xn(dir_72, ref S[290])), (-J.Zn(dir_72, ref S[291]))));
if ((J.N(J.M(dir_72, N.lengthSq, ref S[295])) < 0.1d)) { _ = J.M(dir_72, N.set, ref S[296], 0d, 0d, 1d);
}
_ = J.M(dir_72, N.normalize, ref S[297]);
Val at_73(double sd_92) => J.M(J.M(J.M(a_71, N.clone, ref S[298]), N.addScaledVector, ref S[299], dir_72, 3.6d), N.add, ref S[300], (Val)new Three.Vector3(((-J.Zn(dir_72, ref S[301])) * sd_92), 0d, (J.Xn(dir_72, ref S[302]) * sd_92)));
Val clear_74(Val p_93) => Lib.Math_minN(J.A0().Add(9d).AddAll(J.M(J.M(M_world.colliders_154, N.filter, ref S[303], J.F1((_34, c_94) => (Val)((J.N(J.Get(c_94, N.top, ref S[306])) > (J.Yn(a_71, ref S[307]) + 1d))))), N.map, ref S[308], J.F1((_35, c_95) => (Val)((Lib.Hypot((J.Xn(c_95, ref S[309]) - J.Xn(p_93, ref S[310])), (J.Zn(c_95, ref S[311]) - J.Zn(p_93, ref S[312]))) - J.Gn(c_95, N.r, ref S[313])))))));
Val L_75 = at_73(2.1d);
Val R_76 = at_73((-2.1d));
pos_77 = (J.Ge(clear_74(L_75), clear_74(R_76)) ? L_75 : R_76);
_ = J.Set(pos_77, N.y, ref S[318], Lib.Max((J.Yn(a_71, ref S[314]) + 1.75d), (M_world.groundAt_144(J.Xn(pos_77, ref S[315]), J.Zn(pos_77, ref S[316]), (J.Yn(a_71, ref S[317]) + 3d)) + 1d)));
_ = J.Set(self, N.shot, ref S[322], J.F0((_36) => J.O(L12, pos_77, J.M(J.M(a_71, N.clone, ref S[319]), N.setY, ref S[320], (J.Yn(a_71, ref S[321]) + 1.15d)))));
return default(Val);
}
public static Val Story_21_tell(Val self, Val quiet_96) { Val G_97 = default(Val);
Val k_98 = default(Val);
G_97 = J.Get(self, N.G, ref S[323]);
k_98 = J.Get(J.Get(self, N.S, ref S[324]), N.told, ref S[325]);
Val end_99 = J.F0((_38) => { _ = J.Set(J.Get(self, N.S, ref S[327]), N.told, ref S[328], J.Add(k_98, (Val)(1d)));
Val c_100 = J.GetK(CHAPTERS_14, J.Add(k_98, (Val)(1d)));
Val W_101 = J.Get(J.Get(G_97, N.state, ref S[329]), N.wonders, ref S[330]);
if ((J.N(J.Add(k_98, (Val)(1d))) >= 2d)) { { Arr t47 = J.It(J.Get(c_100, N.worlds, ref S[331])); for (int it47 = 0; it47 < t47.n; it47++) { Val w_103 = t47.a[it47];
{ _ = J.SetK(W_101, w_103, 1d);
} } }
}
Val goal_102 = ((J.Eq(J.Add(k_98, (Val)(1d)), (Val)(1d)) && !J.T(J.Get(W_101, N.cinder, ref S[332]))) ? (Val)("Light the five star stones on Duskmoor and look through the telescope") : (J.Eq(J.Add(k_98, (Val)(1d)), (Val)(2d)) ? (Val)(string.Concat(new string[] { J.S(J.Get(c_100, N.goal, ref S[333])), " &nbsp; ", J.S(J.M(J.Get(G_97, N.missions, ref S[334]), N.count, ref S[335])), " / ", J.S(J.Get(self, N.gate, ref S[336])) })) : J.Get(c_100, N.goal, ref S[337])));
if (!J.T(quiet_96)) { _ = J.M(J.Get(G_97, N.ui, ref S[338]), N.banner, ref S[339], string.Concat("chapter ", J.S(J.GetK(J.A("one", "two", "three", "four"), J.Add(k_98, (Val)(1d))))), J.Get(c_100, N.name, ref S[340]), J.Get(c_100, N.sub, ref S[341]));
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_input.rumble_8(0.6d, 0.6d, 500d);
_ = J.M(J.Get(G_97, N.ui, ref S[342]), N.objective, ref S[343], goal_102, 14d);
if ((J.T(J.Len(J.Get(c_100, N.worlds, ref S[344]))) && (J.N(J.Add(k_98, (Val)(1d))) >= 2d))) { _ = J.M(J.Get(G_97, N.ui, ref S[345]), N.hint, ref S[346], string.Concat(J.S(J.Len(J.Get(c_100, N.worlds, ref S[347]))), " new worlds on the star map. Visit them whenever you like, or not at all."), 12d);
}
}
_ = J.M(G_97, N.save, ref S[348]);
return default(Val);
});
if (J.T(quiet_96)) { _ = J.C(end_99);
} else { _ = J.M(self, N.scene, ref S[349], J.GetK(TURNS_16, k_98), end_99);
}
return default(Val);
}
public static Val Story_21_woke(Val self, Val isle_104) { Val G_105 = J.Get(self, N.G, ref S[350]);
if (!J.T(J.M(J.Get(J.At(CHAPTERS_14, 2d), N.worlds, ref S[351]), N.includes, ref S[352], isle_104))) { return (Val)(false);
}
_ = J.M(G_105, N.addMotes, ref S[353], 60d);
_ = J.M(J.Get(G_105, N.ui, ref S[354]), N.objective, ref S[355], string.Concat(J.S(J.Get(J.GetK(J.Get(self, N.ISLE, ref S[356]), isle_104), N.name, ref S[357])), " is awake"), 14d);
_ = J.M(J.Get(G_105, N.ui, ref S[358]), N.hint, ref S[359], "One of the lost pages has come down by the heartstone.", 10d);
return (Val)(true);
}
public static Val Story_21_folk(Val self, Val id_106) { if (J.T(J.Get(J.Get(J.Get(self, N.G, ref S[360]), N.state, ref S[361]), N.sunEnd, ref S[362]))) { double k_107 = J.N(J.M(Lib.Object_keys(LATER_17), N.indexOf, ref S[363], id_106));
return J.At(MORNING_18, (Lib.Max(0d, k_107) % J.Len(MORNING_18)));
}
return (J.T(out Val t48, J.GetK(LATER_17, id_106)) ? t48 : (Val)("Safe travels, and thanks again for your help!"));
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
public static Val Story_21_interact(Val self, Val pl_108) { Val pg_109 = default(Val);
pg_109 = J.M(J.Get(self, N.pages, ref S[364]), N.find, ref S[365], J.F1((_48, q_110) => (J.T(out Val t49, J.Get(J.Get(q_110, N.g, ref S[366]), N.visible, ref S[367])) ? (Val)((J.N(J.M(J.Get(q_110, N.at, ref S[370]), N.distanceTo, ref S[371], pl_108)) < 2.4d)) : t49)));
if (!J.T(pg_109)) { return Val.Null;
}
return J.O(L13, "<span class=\"btn x\">X</span> Read the page", J.F0((_49) => { Val G_111 = default(Val);
G_111 = J.Get(self, N.G, ref S[372]);
_ = J.SetK(J.Get(J.Get(self, N.S, ref S[376]), N.pages, ref S[377]), J.Get(pg_109, N.id, ref S[375]), 1d);
_ = J.Set(J.Get(pg_109, N.g, ref S[379]), N.visible, ref S[380], false);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(pg_109, N.at, ref S[381]), N.clone, ref S[382]), N.setY, ref S[383], (J.Yn(J.Get(pg_109, N.at, ref S[384]), ref S[385]) + 1.3d)), J.O(L10, 24d, 16767114d, 3d, 0.9d, 0.3d));
_ = J.M(G_111, N.save, ref S[386]);
Val t52 = J.GetK(PAGES_15, J.Get(pg_109, N.id, ref S[387]));
Val who_112 = J.At(t52, 0d);
Val l_113 = J.From(t52, 1);
_ = J.M(J.Get(G_111, N.ui, ref S[388]), N.say, ref S[389], J.GetK(WHO_13, who_112), l_113, J.F0((_50) => J.M(G_111, N.hintOnce, ref S[390], "pages", "You can read your pages again in the pause menu, under Story.", 8d)));
return default(Val);
}));
}
public static Val Story_21_update(Val self, Val dt_114) { _ = J.Set(self, N.t, ref S[392], J.Add(J.Get(self, N.t, ref S[391]), dt_114));
Val G_115 = J.Get(self, N.G, ref S[393]);
Val lv_116 = J.Get(G_115, N.level, ref S[394]);
if (J.T(J.Get(self, N.playing, ref S[395]))) { _ = J.Set(G_115, N.camView, ref S[402], (J.T((J.NN(out Val t53, J.Get(G_115, N.loss, ref S[396])) ? J.Get(t53, N.frame, ref S[397]) : default(Val))) ? J.M(J.Get(G_115, N.loss, ref S[398]), N.frame, ref S[399]) : (J.T(J.Get(self, N.shot, ref S[400])) ? J.M(self, N.shot, ref S[401]) : Val.Null)));
_ = J.M(self, N.wisps, ref S[403], false);
}
_ = J.Set(J.Get(self, N.mark, ref S[405]), N.visible, ref S[406], false);
{ Arr t55 = J.It(J.Get(self, N.pages, ref S[407])); for (int it55 = 0; it55 < t55.n; it55++) { Val p_117 = t55.a[it55];
{ _ = J.Set(J.Get(p_117, N.g, ref S[412]), N.visible, ref S[413], (J.T(out Val t57, (Val)(J.Eq(J.Get(p_117, N.id, ref S[409]), lv_116))) ? J.M(self, N.pageAt, ref S[410], J.Get(p_117, N.id, ref S[411])) : t57));
if (J.T(J.Get(J.Get(p_117, N.g, ref S[414]), N.visible, ref S[415]))) { _ = J.Set(J.Get(self, N.mark, ref S[417]), N.visible, ref S[418], true);
_ = J.M(J.Get(J.Get(self, N.mark, ref S[419]), N.position, ref S[420]), N.copy, ref S[421], J.Get(p_117, N.at, ref S[422]));
_ = J.Set(J.Tmp(out Val t59, J.Get(J.Get(p_117, N.m, ref S[423]), N.rotation, ref S[424])), N.y, ref S[426], (J.Yn(t59, ref S[425]) + (J.N(dt_114) * 0.8d)));
_ = J.Set(J.Get(J.Get(p_117, N.m, ref S[430]), N.position, ref S[431]), N.y, ref S[432], (1.3d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[429])) * 1.6d)) * 0.1d)));
}
} } }
if (((J.T((J.NN(out Val t61, J.Get(G_115, N.loss, ref S[433])) ? J.M(t61, N.gone, ref S[434]) : default(Val))) && !J.T(J.Get(self, N.playing, ref S[435]))) && J.T(J.M(self, N.ready, ref S[436])))) { _ = J.M(self, N.tell, ref S[437], true);
}
_ = J.Set(J.Get(self, N.beam, ref S[443]), N.visible, ref S[444], (J.T(out Val t63, (Val)((J.Eq(lv_116, (Val)("home")) && !J.T(J.Get(self, N.playing, ref S[439]))))) ? (J.T(out Val t65, J.M(self, N.ready, ref S[440])) ? t65 : (Val)(!!J.T((J.NN(out Val t66, J.Get(G_115, N.loss, ref S[441])) ? J.M(t66, N.canSup, ref S[442]) : default(Val))))) : t63));
return default(Val);
}
public static Val Story_21_next(Val self) { Val G_118 = J.Get(self, N.G, ref S[445]);
if (J.T(J.M(self, N.ready, ref S[446]))) { return ((J.Eq(J.Get(G_118, N.level, ref S[447]), (Val)("home")) || J.Eq(J.C(M_atlas.worldOfLevel_16, J.Get(G_118, N.level, ref S[448])), (Val)("wisp"))) ? J.O(L14, "Talk to Sable", J.Get(J.Get(G_118, N.keeper, ref S[449]), N.pos, ref S[450])) : J.O(L14, "Sail home and talk to Sable", J.Get(J.Get(J.Get(G_118, N.voyage, ref S[451]), N.ship, ref S[452]), N.position, ref S[453])));
}
return Val.Null;
}
public static Val Story_21_page(Val self) { Val S_119 = default(Val);
bool end_121 = default(bool);
string h_123 = default(string);
S_119 = J.Get(self, N.S, ref S[454]);
Val s_120 = J.Get(J.Get(self, N.G, ref S[455]), N.state, ref S[456]);
end_121 = !!J.T(J.Get(s_120, N.sunEnd, ref S[457]));
Val n_122 = J.M(J.Get(J.Get(self, N.G, ref S[458]), N.missions, ref S[459]), N.count, ref S[460]);
h_123 = string.Concat(new string[] { "<div style=\"float:right\">", M_road.sunIcon_25(n_122, "11vh"), "</div><div class=\"pg-h\">Pieces of the sun &nbsp;", J.S(n_122), " / ", J.S(J.Get(self, N.gate, ref S[461])), "</div>" });
_ = J.M(CHAPTERS_14, N.forEach, ref S[462], J.F2((_54, c_124, k_125) => { bool over_126 = (J.Lt(k_125, J.Get(S_119, N.told, ref S[464])) || end_121);
if (J.Gt(k_125, J.Get(S_119, N.told, ref S[466]))) { return default(Val);
}
Val got_127 = J.M(J.Get(c_124, N.worlds, ref S[467]), N.filter, ref S[468], J.F1((_55, w_129) => J.GetK(J.Get(S_119, N.pages, ref S[469]), w_129)));
_ = (h_123 += string.Concat(new string[] { "<div class=\"pg-h\">", J.S(J.Add(k_125, (Val)(1d))), ". ", J.S(J.Get(c_124, N.name, ref S[470])), "</div><p class=\"pg-p\">", J.S((over_126 ? J.Get(c_124, N.so, ref S[471]) : (Val)(((J.S(J.Get(c_124, N.sub, ref S[472])) + " ") + (J.T(J.M(self, N.ready, ref S[473])) ? "Talk to Sable at Lantern Rest." : (J.S(J.Get(c_124, N.goal, ref S[474])) + ".")))))), "</p>" }));
{ Arr t67 = J.It(got_127); for (int it67 = 0; it67 < t67.n; it67++) { Val w_130 = t67.a[it67];
{ _ = (h_123 += string.Concat(new string[] { "<p class=\"pg-p\"><i>", J.S(J.Get(J.GetK(J.Get(self, N.ISLE, ref S[475]), w_130), N.name, ref S[476])), ". ", J.S(J.M(J.M(J.GetK(PAGES_15, w_130), N.slice, ref S[477], 1d), N.join, ref S[478], " ")), "</i></p>" }));
} } }
double left_128 = (J.Len(J.Get(c_124, N.worlds, ref S[479])) - J.Len(got_127));
if ((J.T(J.Len(J.Get(c_124, N.worlds, ref S[480]))) && J.T(left_128))) { _ = (h_123 += string.Concat(new string[] { "<p class=\"pg-foot\">", J.S(left_128), " page", ((left_128 > 1d) ? "s" : ""), " of this chapter still to find</p>" }));
}
return default(Val);
}));
return (Val)(h_123);
}
}
}

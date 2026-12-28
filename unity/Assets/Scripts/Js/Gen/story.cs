// Written by unity/tools/translate from src/story.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_story {
static readonly Site[] S = new Site[440];
static readonly Lit L0 = new Lit(N.sable, N.orrin, N.dark, N.gloam, N.keeper, N.hush, N.page, N.daybook);
static readonly Lit L1 = new Lit(N.name, N.sub, N.worlds, N.need, N.goal, N.so);
static readonly Lit L2 = new Lit(N.cinder, N.rime, N.clock, N.tide, N.bloom, N.moon, N.dune, N.storm, N.prism, N.echo, N.cap, N.bub, N.tee, N.roll, N.ring, N.year, N.tind, N.weir, N.wool, N.trun, N.lode, N.slip, N.sway, N.span, N.mum, N.gliss);
static readonly Lit L3 = new Lit(N.ferro, N.brannoch, N.pell, N.marrow, N.tamsin, N.luma, N.sef, N.corra, N.iris, N.wynn, N.fennel, N.coral, N.quill, N.tobin, N.wenna, N.aldo, N.hollis, N.brook, N.wendel, N.bram, N.hobb, N.ottilie, N.pim, N.posy, N.marlo, N.ivo);
static readonly Lit L4 = new Lit(N.told, N.pages);
static readonly Lit L5 = new Lit(N.color, N.emissive, N.side);
static readonly Lit L6 = new Lit(N.id, N.at, N.g, N.m);
static readonly Lit L7 = new Lit(N.sun, N.ember);
static readonly Lit L8 = new Lit(N.pos, N.at, N.fov);
static readonly Lit L9 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L10 = new Lit(N.sable, N.orrin, N.keeper);
static readonly Lit L11 = new Lit(N.pos, N.at);
static readonly Lit L12 = new Lit(N.html, N.act);
static readonly Lit L13 = new Lit(N.t, N.at);
public static Val WHO_12;
public static Val CHAPTERS_13;
public static Val PAGES_14;
public static Val TURNS_15;
public static Val LATER_16;
public static Val MORNING_17;
public static Val FREED_18;
public static Val GIVEN_19;
public static readonly Cls Story_20 = new Cls("Story");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; WHO_12 = default(Val); CHAPTERS_13 = default(Val); PAGES_14 = default(Val); TURNS_15 = default(Val); LATER_16 = default(Val); MORNING_17 = default(Val); FREED_18 = default(Val); GIVEN_19 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_atlas.Init();
Main();
}
static Val Main() { Val self = default(Val);
WHO_12 = J.O(L0, "Sable, keeper of the lantern", "Orrin, the wayfarer", "Something in the dark", "The Gloam", "The keeper of the sun", "The Hush", "A page in Orrin's hand", "A page from a daybook");
CHAPTERS_13 = J.A(J.O(L1, "The Long Night", "Who put out the light?", J.A(), 0d, "Wake the home isles and face the Hush", "The light went out all over the islands. You woke them one by one, and you beat the Hush, the creature that had been keeping them dark. At the end it told you it was only a hand. So whose hand was it?"), J.O(L1, "The Empty Ship", "What happened to Orrin?", J.A("cinder", "rime", "clock", "tide"), 4d, "Follow Orrin's road: Cinderglass, Rimehollow, Clockroot, Tidewell", "Orrin sailed to the sun to find out why it was fading, and the ship came home empty. You followed the same route, and found out that the warm shards you'd been collecting are pieces of the sun."), J.O(L1, "The Broken Sun", "Who broke it?", J.A("bloom", "moon", "dune", "storm", "prism", "echo", "cap", "bub"), 3d, "Wake three of the eight worlds past Tidewell", "Something was holding on to the sun and wouldn't let go. So Orrin broke it with a hammer, on purpose, because nothing can hold on to a thousand pieces. Now you're collecting them again, and that something has noticed."), J.O(L1, "The Keeper", "What is up there?", J.A("tee", "roll", "ring", "year", "tind", "weir", "wool"), 3d, "Wake three of the next seven worlds", "The Gloam used to be the sun's keeper, a mage who sent the morning out to every world. Then they got scared the light would run out, and stopped sharing it."), J.O(L1, "What You Carry", "Why you?", J.A("trun", "lode", "slip", "sway", "span", "mum", "gliss"), 3d, "Wake three of the last seven worlds", "The night it all went dark, you gave Sable's lantern the only spark of magic you had. It waited years for you to wake up. That spark is Ember."), J.O(L1, "Morning", "The light goes home", J.A(), 0d, "Sail into the sun", "You carried most of the sun back to the one who was too scared to share it, and you gave it away."));
PAGES_14 = J.O(L2, J.A("page", "Day 9. This whole world is made of fire, and the people here are still freezing. Their heartstone went dark, exactly like ours did.", "Something got here before me. It didn't break anything or leave any tracks. It just took the light and went."), J.A("page", "Day 30. The last time I visited, this place was warm enough to give me a sunburn. Now it's solid ice.", "I've been measuring the light on every world I pass. They're all getting dimmer at the same speed, so there's nothing wrong with the worlds. Something is wrong with the sun."), J.A("page", "The clocks here run on daylight, and they're all slowing down together. Something is taking light out of the sun, a little more every day.", "I'm going to go and ask it to stop. You'd be surprised how often that works."), J.A("page", "This is my last stop before the sun. Sable told me to bring a hat. I didn't bring a hat.", "If the ship comes home without me, that's because I told it to. Please don't send anyone after me, Sable. (I know you'll send someone.)"), J.A("page", "I've been watching it for two days. It isn't eating the light, which is what I expected. It's holding on to it with both arms, like a child who won't put the cat down."), J.A("page", "It never sleeps. It spends all night counting the light, and every time there's a little less than before, it panics and squeezes harder."), J.A("page", "I asked it to stop. It said, \"If I let go, the light will run out.\" It was very polite about it.", "I've never been so frightened in my life."), J.A("page", "Today I tried fighting it. I used fire, wind, everything I had. Whatever I throw at it, it just catches and keeps."), J.A("page", "It's strong enough to hold on to one big thing forever. But what if there were a thousand little things? Nobody has that many hands."), J.A("page", "There's a big hammer in here, for repairing the lamps. I've been staring at it all day and thinking something terrible.", "I shut it in a cupboard so I'd stop looking at it. It hasn't helped."), J.A("page", "If I break the sun and I'm wrong, everybody gets years of darkness, and it's my fault.", "If I'm right, they still get years of darkness. But the pieces will be out there, where someone kind might find them and put things right."), J.A("page", "Sable, I'm about to do something awful, and I can't think of another way. Please keep your lantern lit. As long as one light stays on somewhere, we can fix this."), J.A("daybook", "Cleaned the lamps, fed the sun, and sent the morning out to every world. It was a good day. I love this job."), J.A("daybook", "A child on Tumbledown waved at the sunrise this morning, so I waved back. I know they can't see me from there, but it made my whole day."), J.A("daybook", "They've made me Sun Mage! There's only ever one at a time. They gave me a white cloak with a sun on the back, and there was cake."), J.A("daybook", "I measured the sun today, and there's slightly less light than last year. I'm sure it's nothing. I measured it four more times."), J.A("daybook", "I've had an idea. If I send out a little less light each morning, nobody will notice, and the sun will last longer. I'm only being careful."), J.A("daybook", "They noticed. They wrote to ask why the mornings are so dark. I tried to explain that I'm saving it for them. They'll thank me one day."), J.A("daybook", "I didn't send the morning out today. The light is safer in here with me.", "I went to sign my name at the bottom of this page, and I couldn't remember what it was."), J.A("page", "To whoever comes looking for me: by the time you find this, you'll be far more powerful than I ever was. That's the part I'm worried about, so please read the other pages too."), J.A("page", "Be careful with the pieces. I only held one for a minute, and I was already planning all the things I could do if I kept it."), J.A("page", "I've put the smallest piece of the sun on the ship and sent it home to Sable. Sable will know what to do with it. One light has to stay on."), J.A("page", "When you get here, don't try to take the sun back by force. Taking it is what caused all this.", "You need to do the opposite. Give it the light you're carrying."), J.A("page", "It's sealing me in amber, and it's up to my knees now. It doesn't hurt. I think it wants to keep me safe, the way it keeps everything.", "It honestly believes it's helping. That's the saddest part."), J.A("page", "While I was swinging the hammer, it reached up and touched its own face, as if it had forgotten it had one.", "There's still a person in there. Please try to get them out."), J.A("page", "This is my last page. My fingers are freezing, which is ridiculous, because I'm sitting inside the sun.", "Tell Sable I'm sorry about the hat. I really should have brought the hat."));
TURNS_15 = J.A(J.A(J.A("sable", "Look at that. The sun's coming up. I honestly thought I'd never see it again.", "Tell me again what the Hush said to you at the end. It said it was only a hand? Then it belongs to something, and that something is much bigger.", "You've saved our islands, and I can't thank you enough. But whatever sent that thing is still out there.", J.F1((_1, s_21) => (Val)((J.T((J.NN(out Val t1, J.Get(s_21, N.wonders, ref S[0])) ? J.Get(t1, N.cinder, ref S[1]) : default(Val))) ? "You've already seen that burning world through the telescope. Orrin went that way too. I think you should follow." : "There's an old telescope on Duskmoor that can see past our sky. Light the five star stones around it and take a look. I think that's the way Orrin went."))))), J.A(J.A("sable", "You've woken five worlds now! Come and stand by me for a second. I want to show you something about the sun."), J.A("sun", "With five worlds awake, it should be much brighter than that."), J.A("sable", "I found this glowing stone on the deck when Orrin's ship came home empty. I had no idea what it was. I've been using it to prop the door open.", J.F1((_2, s_22) => (Val)((J.T(J.KeyN((J.T(out Val t2, J.Get(s_22, N.shards, ref S[2])) ? t2 : (Val)J.O0()))) ? "It's exactly like the shards you've been collecting. Hold them close together and listen. They hum." : "It's been warm for all these years, and it never cools down. And you say people out there have more of them?"))), "I don't think these fell off the sun. I think these are the sun. Somebody smashed it to pieces.", "Eight more worlds have appeared on your map, past Tidewell. Look for more pieces, and look for more of Orrin's pages. Start wherever you like.")), J.A(J.A("sable", "I've put all the pages you found in order. They're badly burned, but it's definitely Orrin's handwriting.", "Orrin made it to the sun. Something had its arms wrapped around it and wouldn't let go, and it was slowly keeping all the light for itself.", "So Orrin broke the sun with a hammer. On purpose. That's why everything went dark that night.", "It was my best friend who did it. But I think I understand why. Nothing can hold on to a thousand pieces at once. And ordinary people found them, and kept them safe, without ever knowing what they had."), J.A("dark", "So that's where it all went.", "The pieces were so small, and so far apart. I looked and looked, and I couldn't find them.", "Thank you for collecting them for me. Bring them here when you have them all."), J.A("sable", "Please tell me you heard that too.", "It's been watching you gather the pieces. Before we take them anywhere near it, I want to know who it is. There are seven more worlds on your map. Someone out there must know.")), J.A(J.A("sable", "These new pages aren't Orrin's. The writing's far too tidy. It's somebody's diary, and Orrin must have thrown it out along with the pieces.", "The sun used to have a keeper. A mage, just like you, whose job was to send the morning out to every world, every day.", "Then one day they got scared that the light would run out. So they stopped sharing it. And that's what's up there now."), J.A("dark", "I used to have a name. I let go of it so I could hold more light.", "You're carrying a great deal of the sun now. You can feel it, can't you? You're so bright, and everything around you looks so dark.", "When the time comes, you won't want to give it back. I didn't."), J.A("sable", "Don't listen to it. Come and sit down for a minute. I've made soup.", "You're not like that, and I'll prove it to you when I've worked out how. Seven worlds left. Orrin will have written something for whoever came next. Orrin always leaves a note.")), J.A(J.A("sable", "I keep rereading this one page of Orrin's. \"Don't try to take the sun back by force. Give it the light you're carrying.\"", "There's something I never told you about the night it all went dark.", "When the ship came home, I put that little piece of the sun in my lantern to keep one light burning. But I couldn't get it to catch.", "You were only here to fix my roof. You had one spark of magic to your name, and you gave it to my lantern without even asking why. Then you fell asleep on your feet.", "That spark burned for years. And when it finally went out, it didn't disappear. It sat down next to my tent and waited for you to wake up."), J.A("ember", "Ember was yours all along.", "That's how I know you'll be all right up there. You've already given away everything you had once, when nobody was even watching.", J.F3((_3, s_23, n_24, gate_25) => (Val)((J.Ge(n_24, gate_25) ? "You've got enough shards to open the sun's gate. Go and bring my friend home. And please, take a hat." : string.Concat(new string[] { "The sun's gate needs ", J.S(gate_25), " shards, and you've got ", J.S(n_24), ". Once you have the rest, go and bring my friend home. And please, take a hat." })))))));
LATER_16 = J.O(L3, "That shard was sitting in my kiln for ten years. All that time I thought my glass was beautiful because I was good at this!", "A traveller came through here once with a sunburned nose. They laughed at my hat, then headed off to the sun without one. I hope they're all right.", "All the clocks are starting to agree on the time again. They chime at once now. You wouldn't believe how loud it is.", "Those letters are from an old friend of mine, a traveller called Orrin. The last one says \"back by spring\". It doesn't say which spring.", "Have you noticed how the seedlings lean? Even with the sun as weak as it is, they still turn to face it.", "I was outside the night the sun broke. Everyone says it just went dark, but it didn't. For a moment there was light flying everywhere. It was beautiful.", "The night it happened, a thousand lights came falling over the dunes. We all thought it was fireworks. We clapped!", "You need sunshine behind the rain to get a rainbow. I keep telling the little ones about rainbows, and they think I'm making them up.", "Try looking at one of those shards through a clear crystal. It's like seeing a hundred sunrises at once.", "Shout something nice before you go. It'll still be echoing around here when you come back.", "My gran used to say that looking after the sun was somebody's job. We all thought she was joking.", "The bubbles used to have rainbows in them, back when the sun was bright. I'd forgotten all about that until you turned up.", "I weighed that shard before I gave it to you. It didn't weigh anything, but the scale tipped all the way down anyway. I still can't explain it.", "When I was little I waved at the sunrise every single morning. I always had a feeling somebody was waving back.", "Everyone thanks the moon for my moon-lilies, but moonlight is just borrowed sunlight. Nobody ever thinks to thank the sun.", "An apple tree gives away everything it's got, every single year. And every year it has more. I think about that a lot.", "Bees save their honey for the winter, but they save it for each other. No bee ever sat on it all by itself.", "If you block the water to save it, it goes green and nobody can drink it. It has to keep moving. My goats taught me that.", "If you hold on to a lumb too tightly, it stops glowing. They only shine when they're with the others.", "A traveller called Orrin wrote to me years ago, to book a seat on the way home. I've kept it free ever since. It's by the window.", "Whoever broke the sun knew how to swing a hammer. It only took one blow. I expect it broke their heart, though.", "Clay needs a light touch. Squeeze it too hard because you're scared of dropping it, and you'll ruin it anyway.", "I built this bridge so I could get home to my family. I think you're doing the same thing, just with a much bigger bridge.", "We once had a parcel addressed to \"The Keeper, The Sun\". Nobody would deliver it that far. It was only a thank-you card. I still feel bad about that.", "The hardest thing an actor ever does is walk off the stage while everyone's still clapping. Some people never manage it.", "Every time I cut a block of ice, the lake just freezes over again. You don't run out by using it. I wish more people knew that.");
MORNING_17 = J.A("Good morning! I'd forgotten how much I like saying that.", "I got up early just to watch the sunrise. We all did.", "It came up right over there! I'm not ashamed to say I cried.", "I've got my shadow back! I keep waving at it.", "Was it always this warm? I can't believe I'd forgotten how nice this is.");
FREED_18 = J.A(J.A("keeper", "No, please don't take it! If I let go, it'll run out, and then there won't be any left for anyone!"), J.A("orrin", "But it ran out every evening, remember? And then you sent out a new morning. You did it every day for years.", "And who are you? Did Sable send you? I specifically said not to send anyone.", "I'm so glad Sable never listens to me.", "You're carrying most of the sun. I can feel it from here. You could keep it, you know. You'd be the most powerful mage who ever lived, and it'd be wonderful, for a year or two.", "Or you could give it back. The heart of the sun is right over there. Nobody can make that choice for you."));
GIVEN_19 = J.A(J.A("keeper", "Oh! It's warm. I'd been holding it so tightly that I'd forgotten it was warm.", "You're the Sun Mage now. That's all right. I'd rather just clean the lamps, if somebody will show me where we keep them."), J.A("orrin", "I'd really like to go home now. Did Sable say anything about the hat?"));
Story_20.Setup(default(Val));
Story_20.ctor = (Fn)J.F3(Story_20_ctor).o;
Story_20.Getter(N.ch, J.F0(Story_20_get_ch));
Story_20.Method(N.awake, J.F1(Story_20_awake));
Story_20.Method(N.count, J.F1(Story_20_count));
Story_20.Method(N.ready, J.F0(Story_20_ready));
Story_20.Method(N.gateOpen, J.F0(Story_20_gateOpen));
Story_20.Method(N.pageAt, J.F1(Story_20_pageAt));
Story_20.Method(N.scene, J.F2(Story_20_scene));
Story_20.Method(N.wisps, J.F1(Story_20_wisps));
Story_20.Method(N.look, J.F1(Story_20_look));
Story_20.Method(N.tell, J.F1(Story_20_tell));
Story_20.Method(N.woke, J.F1(Story_20_woke));
Story_20.Method(N.folk, J.F1(Story_20_folk));
Story_20.Method(N.fireAt, J.F0(Story_20_fireAt));
Story_20.Method(N.waterAt, J.F0(Story_20_waterAt));
Story_20.Method(N.gust, J.F0(Story_20_gust));
Story_20.Method(N.targets, J.F0(Story_20_targets));
Story_20.Method(N.solidHit, J.F0(Story_20_solidHit));
Story_20.Method(N.pound, J.F0(Story_20_pound));
Story_20.Method(N.interact, J.F1(Story_20_interact));
Story_20.Method(N.update, J.F1(Story_20_update));
Story_20.Method(N.next, J.F0(Story_20_next));
Story_20.Method(N.page, J.F0(Story_20_page));
return default(Val);
}
public static Val Story_20_ctor(Val self, Val G_26, Val isle_27, Val gate_28) { Val paper_31 = default(Val);
Val geo_32 = default(Val);
_ = J.Set(self, N.G, ref S[3], G_26);
_ = J.Set(self, N.ISLE, ref S[4], isle_27);
_ = J.Set(self, N.gate, ref S[5], gate_28);
Val s_29 = J.Get(G_26, N.state, ref S[6]);
Val W_30 = (J.T(out Val t3, J.Get(s_29, N.wonders, ref S[7])) ? t3 : (Val)J.Set(s_29, N.wonders, ref S[8], (Val)J.O0()));
_ = J.Set(self, N.t, ref S[9], 0d);
if (!J.T(J.Get(s_29, N.story, ref S[10]))) { _ = J.Set(s_29, N.story, ref S[15], J.O(L4, ((J.T(J.Get(s_29, N.sunOpen, ref S[11])) || J.T(J.Get(s_29, N.sunEnd, ref S[12]))) ? 5d : ((J.T(J.Get(s_29, N.heart3, ref S[13])) && J.T(J.Get(s_29, N.ship, ref S[14]))) ? 1d : 0d)), (Val)J.O0()));
}
_ = J.Set(self, N.S, ref S[17], J.Get(s_29, N.story, ref S[16]));
{ double k_34 = 2d;
for (; (k_34 <= Lib.Min(4d, J.Gn(J.Get(self, N.S, ref S[20]), N.told, ref S[21]))); k_34++) { { { Arr t4 = J.It(J.Get(J.At(CHAPTERS_13, k_34), N.worlds, ref S[22])); for (int it4 = 0; it4 < t4.n; it4++) { Val w_35 = t4.a[it4];
{ _ = J.SetK(W_30, w_35, 1d);
} } }
} } }
paper_31 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L5, 15917756d, 4864540d, Three.DoubleSide)));
geo_32 = (Val)new Three.PlaneGeometry(0.62d, 0.8d, 6d, 8d);
Val p_33 = J.Get(J.Get(geo_32, N.attributes, ref S[23]), N.position, ref S[24]);
{ double i_36 = 0d;
for (; (i_36 < J.N(J.Get(p_33, N.count, ref S[26]))); i_36++) { { _ = J.M(p_33, N.setZ, ref S[27], i_36, ((Lib.Sin((J.N(J.M(p_33, N.getY, ref S[28], i_36)) * 5d)) * 0.06d) + (Math.Pow(J.N(J.M(p_33, N.getX, ref S[29], i_36)), 2d) * 0.3d)));
} } }
_ = J.M(geo_32, N.computeVertexNormals, ref S[30]);
_ = J.Set(self, N.pages, ref S[57], J.M(Lib.Object_keys(PAGES_14), N.map, ref S[31], J.F1((_5, id_37) => { Val h_38 = J.GetK(J.Get(G_26, N.heartOf, ref S[32]), id_37);
Val at_39 = J.M(J.M(J.Get(h_38, N.pos, ref S[33]), N.clone, ref S[34]), N.add, ref S[35], (Val)new Three.Vector3((-3.2d), 0d, (-2.6d)));
_ = J.Set(at_39, N.y, ref S[42], Lib.Max((J.Yn(J.Get(h_38, N.pos, ref S[36]), ref S[37]) + 0.4d), M_world.groundAt_143(J.Xn(at_39, ref S[38]), J.Zn(at_39, ref S[39]), (J.Yn(J.Get(h_38, N.pos, ref S[40]), ref S[41]) + 2d))));
Val g_40 = (Val)new Three.Group();
_ = J.M(J.Get(g_40, N.position, ref S[43]), N.copy, ref S[44], at_39);
Val m_41 = (Val)new Three.Mesh(geo_32, paper_31);
_ = J.Set(J.Get(m_41, N.position, ref S[46]), N.y, ref S[47], 1.3d);
_ = J.Set(m_41, N.castShadow, ref S[48], true);
_ = J.M(g_40, N.add, ref S[49], m_41);
Val gl_42 = M_fx.glowSprite_24((Val)(16767114d), 2.6d, 0.4d);
_ = J.Set(J.Get(gl_42, N.position, ref S[51]), N.y, ref S[52], 1.3d);
_ = J.M(g_40, N.add, ref S[53], gl_42);
_ = J.Set(g_40, N.visible, ref S[54], false);
_ = J.M(J.Get(G_26, N.scene, ref S[55]), N.add, ref S[56], g_40);
return J.O(L6, id_37, at_39, g_40, m_41);
})));
_ = J.Set(self, N.beam, ref S[58], M_fx.lightBeam_29((Val)(16767370d), 18d, 0.9d));
_ = J.M(J.Get(J.Get(self, N.beam, ref S[59]), N.position, ref S[60]), N.copy, ref S[61], J.Get(J.Get(G_26, N.keeper, ref S[62]), N.pos, ref S[63]));
_ = J.Set(J.Get(self, N.beam, ref S[65]), N.visible, ref S[66], false);
_ = J.M(J.Get(G_26, N.scene, ref S[67]), N.add, ref S[68], J.Get(self, N.beam, ref S[69]));
_ = J.Set(self, N.mark, ref S[70], M_fx.lightBeam_29((Val)(16769704d), 9d, 0.45d));
_ = J.Set(J.Get(self, N.mark, ref S[72]), N.visible, ref S[73], false);
_ = J.Set(J.Get(J.Get(self, N.mark, ref S[76]), N.userData, ref S[77]), N.global, ref S[78], true);
_ = J.M(J.Get(G_26, N.scene, ref S[79]), N.add, ref S[80], J.Get(self, N.mark, ref S[81]));
return default(Val);
}
public static Val Story_20_get_ch(Val self) { return (Val)(Lib.Min((J.Len(CHAPTERS_13) - 1d), J.Gn(J.Get(self, N.S, ref S[82]), N.told, ref S[83])));
}
public static Val Story_20_awake(Val self, Val w_43) { Val s_44 = default(Val);
s_44 = J.Get(J.Get(self, N.G, ref S[84]), N.state, ref S[85]);
return (J.Eq(w_43, (Val)("cinder")) ? J.M(M_world.CINDER_ISLES_34, N.every, ref S[86], J.F1((_8, id_45) => J.GetK(s_44, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[87]), id_45), N.flag, ref S[88])))) : (Val)(!!J.T(J.GetK(s_44, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[89]), w_43), N.flag, ref S[90])))));
}
public static Val Story_20_count(Val self, Val p9_0) { Val k_46 = J.Def(p9_0) ? p9_0 : J.Get(self, N.ch, ref S[91]);
return (Val)(J.Len(J.M(J.Get(J.GetK(CHAPTERS_13, k_46), N.worlds, ref S[92]), N.filter, ref S[93], J.F1((_10, w_47) => J.M(self, N.awake, ref S[94], w_47)))));
}
public static Val Story_20_ready(Val self) { Val s_48 = J.Get(J.Get(self, N.G, ref S[95]), N.state, ref S[96]);
double k_49 = J.Gn(J.Get(self, N.S, ref S[97]), N.told, ref S[98]);
if ((k_49 >= J.Len(TURNS_15))) { return (Val)(false);
}
return (Val)(((k_49 == 0d) ? !!J.T(J.Get(s_48, N.heart3, ref S[99])) : (!!J.T(J.Get(s_48, N.heart3, ref S[100])) && J.Ge(J.M(self, N.count, ref S[103], k_49), J.Get(J.At(CHAPTERS_13, k_49), N.need, ref S[104])))));
}
public static Val Story_20_gateOpen(Val self) { return (Val)(((J.Gn(J.Get(self, N.S, ref S[107]), N.told, ref S[108]) >= J.Len(TURNS_15)) || !!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[109]), N.state, ref S[110]), N.sunOpen, ref S[111]))));
}
public static Val Story_20_pageAt(Val self, Val id_50) { Val s_51 = J.Get(J.Get(self, N.G, ref S[112]), N.state, ref S[113]);
return (Val)(((!!J.T(J.GetK(PAGES_14, id_50)) && !J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[114]), N.pages, ref S[115]), id_50))) && !!J.T(J.GetK(s_51, J.Get(J.GetK(J.Get(self, N.ISLE, ref S[116]), id_50), N.flag, ref S[117])))));
}
public static Val Story_20_scene(Val self, Val list_52, Val done_53) { Val G_54 = default(Val);
Val s_55 = default(Val);
Val n_56 = default(Val);
Val q_57 = default(Val);
G_54 = J.Get(self, N.G, ref S[118]);
s_55 = J.Get(G_54, N.state, ref S[119]);
n_56 = (J.T(out Val t12, (J.NN(out Val t13, J.Get(G_54, N.missions, ref S[120])) ? J.M(t13, N.count, ref S[121]) : default(Val))) ? t12 : (Val)(0d));
q_57 = J.M(J.M(list_52, N.map, ref S[122], J.F1((_15, p15_0) => { Val who_59 = J.At(p15_0, 0d);
Val l_60 = J.From(p15_0, 1);
return J.A(who_59, J.M(J.M(l_60, N.map, ref S[123], J.F1((_16, x_61) => ((J.TypeOf(x_61) == "function") ? J.C(x_61, s_55, n_56, J.Get(self, N.gate, ref S[124])) : x_61))), N.filter, ref S[125], Lib.g_Boolean)); })), N.filter, ref S[126], J.F1((_17, p17_0) => { Val l_62 = J.At(p17_0, 1d);
return (Val)(J.Len(l_62)); }));
_ = J.Set(self, N.playing, ref S[127], true);
_ = J.M(J.Get(G_54, N.ui, ref S[128]), N.showHud, ref S[129], false);
Val step_58(double i_63) { if ((i_63 >= J.Len(q_57))) { _ = J.Set(self, N.playing, ref S[130], false);
_ = J.Set(self, N.shot, ref S[131], Val.Null);
_ = J.Set(G_54, N.camView, ref S[132], Val.Null);
_ = J.Set(self, N.only, ref S[133], Val.Null);
_ = J.M(self, N.wisps, ref S[134], true);
_ = J.M(J.Get(G_54, N.ui, ref S[135]), N.showHud, ref S[136], true);
if (J.NN(out Val t14, J.Get(G_54, N.snapCamera, ref S[137]))) { _ = J.CS(t14, G_54); }
if (J.T(done_53)) { _ = J.C(done_53);
}
return default(Val);
}
Val t15 = J.At(q_57, i_63);
Val who_64 = J.At(t15, 0d);
Val l_65 = J.At(t15, 1d);
_ = J.M(self, N.look, ref S[138], who_64);
_ = J.M(J.Get(G_54, N.ui, ref S[139]), N.say, ref S[140], (J.T(out Val t16, J.GetK(WHO_12, (J.T(out Val t17, J.GetK(J.O(L7, "sable", "sable"), who_64)) ? t17 : who_64))) ? t16 : (J.NN(out Val t18, J.Get(G_54, N.lands, ref S[141])) ? J.M(t18, N.named, ref S[142], who_64) : default(Val))), l_65, J.F0((_19) => step_58((i_63 + 1d))));
return default(Val);
}
_ = step_58(0d);
return default(Val);
}
public static Val Story_20_wisps(Val self, Val on_66) { { Arr t19 = J.Walk(J.Get(J.Get(self, N.G, ref S[143]), N.wisps, ref S[144])); for (int it19 = 0; it19 < t19.n; it19++) { string k_67 = J.S(t19.a[it19]);
{ if (J.T(J.M(J.Get(J.Get(J.Get(self, N.G, ref S[145]), N.state, ref S[146]), N.wisps, ref S[147]), N.includes, ref S[148], k_67))) { _ = J.Set(J.Get(J.GetK(J.Get(J.Get(self, N.G, ref S[153]), N.wisps, ref S[154]), k_67), N.obj, ref S[155]), N.visible, ref S[156], (J.T(out Val t21, on_66) ? t21 : (Val)(J.Eq((Val)(k_67), J.Get(self, N.only, ref S[152])))));
}
} } }
return default(Val);
}
public static Val Story_20_look(Val self, Val who_68) { Val G_69 = default(Val);
Val pl_70 = default(Val);
Val a_72 = default(Val);
Val dir_73 = default(Val);
Val pos_78 = default(Val);
G_69 = J.Get(self, N.G, ref S[157]);
pl_70 = J.Get(J.Get(G_69, N.player, ref S[158]), N.pos, ref S[159]);
_ = J.Set(self, N.shot, ref S[160], Val.Null);
_ = J.Set(self, N.only, ref S[161], (J.Eq(who_68, (Val)("ember")) ? (Val)("ember") : Val.Null));
if ((J.Eq(who_68, (Val)("dark")) || J.Eq(who_68, (Val)("sun")))) { Val d_79 = default(Val);
if (J.Eq(who_68, (Val)("dark"))) { _ = M_audio.sfx_20((Val)("thunder"), 1d);
_ = J.M(G_69, N.shake, ref S[162], 0.5d);
_ = M_input.rumble_8(0.6d, 0.3d, 500d);
}
d_79 = (J.NN(out Val t22, J.Get(G_69, N.backdrop, ref S[163])) ? J.Get(t22, N.dir, ref S[164]) : default(Val));
if (J.T(d_79)) { _ = J.Set(self, N.shot, ref S[172], J.F0((_22) => { Val pos_80 = (Val)new Three.Vector3(J.X(pl_70, ref S[165]), (J.Yn(pl_70, ref S[166]) + 9d), J.Z(pl_70, ref S[167]));
Val at_81 = J.M(J.M(pos_80, N.clone, ref S[168]), N.addScaledVector, ref S[169], d_79, 50d);
_ = J.Set(at_81, N.y, ref S[171], (J.Yn(at_81, ref S[170]) - 4d));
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
w_82 = J.Get(J.Get(G_69, N.wisps, ref S[173]), N.ember, ref S[174]);
_ = J.Set(w_82, N.pulse, ref S[175], 0.5d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_fx.burst_22(J.Get(J.Get(w_82, N.obj, ref S[176]), N.position, ref S[177]), J.O(L9, 40d, J.Get(w_82, N.color, ref S[178]), 4d, 1.4d, 0.4d));
c_83 = J.Get(J.Get(G_69, N.keeper, ref S[179]), N.pos, ref S[180]);
m_84 = J.M(J.M(pl_70, N.clone, ref S[181]), N.lerp, ref S[182], c_83, 0.5d);
d_85 = J.M((Val)new Three.Vector3((J.Xn(c_83, ref S[183]) - J.Xn(pl_70, ref S[184])), 0d, (J.Zn(c_83, ref S[185]) - J.Zn(pl_70, ref S[186]))), N.normalize, ref S[187]);
Val far_86(Val q_89) => Lib.Math_minN(J.A0().Add(9d).AddAll(J.M(J.M(M_world.colliders_153, N.filter, ref S[188], J.F1((_24, o_90) => (Val)((J.N(J.Get(o_90, N.top, ref S[191])) > (J.Yn(c_83, ref S[192]) + 1d))))), N.map, ref S[193], J.F1((_25, o_91) => (Val)((Lib.Hypot((J.Xn(o_91, ref S[194]) - J.Xn(q_89, ref S[195])), (J.Zn(o_91, ref S[196]) - J.Zn(q_89, ref S[197]))) - J.Gn(o_91, N.r, ref S[198])))))));
Val at_87(double k_92) => J.M(J.M(m_84, N.clone, ref S[199]), N.add, ref S[200], (Val)new Three.Vector3(((-J.Zn(d_85, ref S[201])) * k_92), 0d, (J.Xn(d_85, ref S[202]) * k_92)));
pos_88 = (J.Gt(far_86(at_87(4.4d)), far_86(at_87((-4.4d)))) ? at_87(4.4d) : at_87((-4.4d)));
_ = J.Set(pos_88, N.y, ref S[207], Lib.Max((J.Yn(pl_70, ref S[203]) + 1.3d), (M_world.groundAt_143(J.Xn(pos_88, ref S[204]), J.Zn(pos_88, ref S[205]), (J.Yn(pl_70, ref S[206]) + 3d)) + 0.9d)));
_ = J.Set(self, N.shot, ref S[218], J.F0((_27) => { _ = J.M(J.M(J.M(J.Get(J.Get(w_82, N.obj, ref S[208]), N.position, ref S[209]), N.copy, ref S[210], pl_70), N.lerp, ref S[211], c_83, 0.42d), N.setY, ref S[212], ((J.Yn(pl_70, ref S[213]) + 1.75d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[214])) * 1.5d)) * 0.08d)));
return J.O(L8, pos_88, J.M(J.M(m_84, N.clone, ref S[215]), N.setY, ref S[216], (J.Yn(pl_70, ref S[217]) + 0.95d)), 44d);
}));
return default(Val);
}
Val o_71 = (J.T(out Val t23, (J.Is1(out Val t24, J.O(L10, J.F0((_28) => J.Get(J.Get(G_69, N.keeper, ref S[219]), N.pos, ref S[220])), J.F0((_29) => J.Get(J.Get(J.Get(G_69, N.sun, ref S[221]), N.orrin, ref S[222]), N.pos, ref S[223])), J.F0((_30) => J.Get(J.Get(J.Get(G_69, N.sun, ref S[224]), N.keeper, ref S[225]), N.pos, ref S[226])))) && J.NN(out Val t25, J.GetK(t24, who_68)) ? J.CS(t25, t24) : default(Val))) ? t23 : (J.NN(out Val t26, J.Get(G_69, N.lands, ref S[227])) ? J.M(t26, N.at, ref S[228], who_68) : default(Val)));
if (!J.T(o_71)) { return default(Val);
}
a_72 = J.M(o_71, N.clone, ref S[229]);
dir_73 = J.M(J.M(J.M(pl_70, N.clone, ref S[230]), N.sub, ref S[231], a_72), N.setY, ref S[232], 0d);
_ = J.Set(J.Get(G_69, N.player, ref S[236]), N.yaw, ref S[237], Lib.Atan2((-J.Xn(dir_73, ref S[234])), (-J.Zn(dir_73, ref S[235]))));
if ((J.N(J.M(dir_73, N.lengthSq, ref S[239])) < 0.1d)) { _ = J.M(dir_73, N.set, ref S[240], 0d, 0d, 1d);
}
_ = J.M(dir_73, N.normalize, ref S[241]);
Val at_74(double sd_93) => J.M(J.M(J.M(a_72, N.clone, ref S[242]), N.addScaledVector, ref S[243], dir_73, 3.6d), N.add, ref S[244], (Val)new Three.Vector3(((-J.Zn(dir_73, ref S[245])) * sd_93), 0d, (J.Xn(dir_73, ref S[246]) * sd_93)));
Val clear_75(Val p_94) => Lib.Math_minN(J.A0().Add(9d).AddAll(J.M(J.M(M_world.colliders_153, N.filter, ref S[247], J.F1((_33, c_95) => (Val)((J.N(J.Get(c_95, N.top, ref S[250])) > (J.Yn(a_72, ref S[251]) + 1d))))), N.map, ref S[252], J.F1((_34, c_96) => (Val)((Lib.Hypot((J.Xn(c_96, ref S[253]) - J.Xn(p_94, ref S[254])), (J.Zn(c_96, ref S[255]) - J.Zn(p_94, ref S[256]))) - J.Gn(c_96, N.r, ref S[257])))))));
Val L_76 = at_74(2.1d);
Val R_77 = at_74((-2.1d));
pos_78 = (J.Ge(clear_75(L_76), clear_75(R_77)) ? L_76 : R_77);
_ = J.Set(pos_78, N.y, ref S[262], Lib.Max((J.Yn(a_72, ref S[258]) + 1.75d), (M_world.groundAt_143(J.Xn(pos_78, ref S[259]), J.Zn(pos_78, ref S[260]), (J.Yn(a_72, ref S[261]) + 3d)) + 1d)));
_ = J.Set(self, N.shot, ref S[266], J.F0((_35) => J.O(L11, pos_78, J.M(J.M(a_72, N.clone, ref S[263]), N.setY, ref S[264], (J.Yn(a_72, ref S[265]) + 1.15d)))));
return default(Val);
}
public static Val Story_20_tell(Val self, Val quiet_97) { Val G_98 = default(Val);
double k_99 = default(double);
G_98 = J.Get(self, N.G, ref S[267]);
k_99 = J.Gn(J.Get(self, N.S, ref S[268]), N.told, ref S[269]);
Val end_100 = J.F0((_37) => { _ = J.Set(J.Get(self, N.S, ref S[271]), N.told, ref S[272], (k_99 + 1d));
Val c_101 = J.At(CHAPTERS_13, (k_99 + 1d));
Val W_102 = J.Get(J.Get(G_98, N.state, ref S[273]), N.wonders, ref S[274]);
if (((k_99 + 1d) >= 2d)) { { Arr t29 = J.It(J.Get(c_101, N.worlds, ref S[275])); for (int it29 = 0; it29 < t29.n; it29++) { Val w_104 = t29.a[it29];
{ _ = J.SetK(W_102, w_104, 1d);
} } }
}
Val goal_103 = ((((k_99 + 1d) == 1d) && !J.T(J.Get(W_102, N.cinder, ref S[276]))) ? (Val)("Light the five star stones on Duskmoor and look through the telescope") : ((((k_99 + 1d) == 5d) && J.Lt(J.M(J.Get(G_98, N.missions, ref S[280]), N.count, ref S[281]), J.Get(self, N.gate, ref S[282]))) ? (Val)(string.Concat("Gather sun shards for the gate &nbsp; ", J.S(J.M(J.Get(G_98, N.missions, ref S[283]), N.count, ref S[284])), " / ", J.S(J.Get(self, N.gate, ref S[285])))) : J.Get(c_101, N.goal, ref S[286])));
if (!J.T(quiet_97)) { _ = J.M(J.Get(G_98, N.ui, ref S[287]), N.banner, ref S[288], string.Concat("chapter ", J.S(J.At(J.A("one", "two", "three", "four", "five", "six"), (k_99 + 1d)))), J.Get(c_101, N.name, ref S[289]), J.Get(c_101, N.sub, ref S[290]));
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_input.rumble_8(0.6d, 0.6d, 500d);
_ = J.M(J.Get(G_98, N.ui, ref S[291]), N.objective, ref S[292], goal_103, 14d);
if ((J.T(J.Len(J.Get(c_101, N.worlds, ref S[293]))) && ((k_99 + 1d) >= 2d))) { _ = J.M(J.Get(G_98, N.ui, ref S[294]), N.hint, ref S[295], string.Concat(J.S(J.Len(J.Get(c_101, N.worlds, ref S[296]))), " new worlds on the star map. Any ", J.S(J.GetK(J.A("", "", "two", "three"), J.Get(c_101, N.need, ref S[297]))), " will move the story on; go where you like."), 12d);
}
}
_ = J.M(G_98, N.save, ref S[298]);
return default(Val);
});
if (J.T(quiet_97)) { _ = J.C(end_100);
} else { _ = J.M(self, N.scene, ref S[299], J.At(TURNS_15, k_99), end_100);
}
return default(Val);
}
public static Val Story_20_woke(Val self, Val isle_105) { Val G_106 = J.Get(self, N.G, ref S[300]);
double k_107 = J.N(J.M(CHAPTERS_13, N.findIndex, ref S[301], J.F2((_39, c_111, i_112) => (J.T(out Val t30, (Val)((J.N(i_112) >= 2d))) ? J.M(J.Get(c_111, N.worlds, ref S[302]), N.includes, ref S[303], isle_105) : t30))));
if ((k_107 < 0d)) { return (Val)(false);
}
_ = J.M(G_106, N.addMotes, ref S[304], 60d);
Val n_108 = J.M(self, N.count, ref S[305], k_107);
Val c_109 = J.At(CHAPTERS_13, k_107);
Val name_110 = J.Get(J.GetK(J.Get(self, N.ISLE, ref S[306]), isle_105), N.name, ref S[307]);
if (((k_107 == J.Gn(J.Get(self, N.S, ref S[308]), N.told, ref S[309])) && J.Ge(n_108, J.Get(c_109, N.need, ref S[311])))) { _ = J.M(J.Get(G_106, N.ui, ref S[312]), N.objective, ref S[313], string.Concat(J.S(name_110), " is awake. Sail home: Sable has worked something out"), 14d);
_ = J.M(J.Get(G_106, N.ui, ref S[314]), N.hint, ref S[315], (J.Eq(n_108, J.Get(c_109, N.need, ref S[316])) ? "A page has come down by the heartstone. The rest of these worlds will wait for you." : "A page has come down by the heartstone."), 12d);
} else { _ = J.M(J.Get(G_106, N.ui, ref S[317]), N.objective, ref S[318], ((k_107 == J.Gn(J.Get(self, N.S, ref S[319]), N.told, ref S[320])) ? string.Concat(new string[] { J.S(name_110), " is awake &nbsp; ", J.S(n_108), " / ", J.S(J.Get(c_109, N.need, ref S[321])) }) : string.Concat(J.S(name_110), " is awake")), 14d);
_ = J.M(J.Get(G_106, N.ui, ref S[322]), N.hint, ref S[323], "A page has come down by the heartstone.", 10d);
}
return (Val)(true);
}
public static Val Story_20_folk(Val self, Val id_113) { if (J.T(J.Get(J.Get(J.Get(self, N.G, ref S[324]), N.state, ref S[325]), N.sunEnd, ref S[326]))) { double k_114 = J.N(J.M(Lib.Object_keys(LATER_16), N.indexOf, ref S[327], id_113));
return J.At(MORNING_17, (Lib.Max(0d, k_114) % J.Len(MORNING_17)));
}
return (J.T(out Val t31, J.GetK(LATER_16, id_113)) ? t31 : (Val)("Safe travels, and thanks again for your help!"));
}
public static Val Story_20_fireAt(Val self) { return (Val)(false);
}
public static Val Story_20_waterAt(Val self) { return (Val)(false);
}
public static Val Story_20_gust(Val self) { return default(Val);
}
public static Val Story_20_targets(Val self) { return default(Val);
}
public static Val Story_20_solidHit(Val self) { return (Val)(false);
}
public static Val Story_20_pound(Val self) { return default(Val);
}
public static Val Story_20_interact(Val self, Val pl_115) { Val pg_116 = default(Val);
pg_116 = J.M(J.Get(self, N.pages, ref S[328]), N.find, ref S[329], J.F1((_48, q_117) => (J.T(out Val t32, J.Get(J.Get(q_117, N.g, ref S[330]), N.visible, ref S[331])) ? (Val)((J.N(J.M(J.Get(q_117, N.at, ref S[334]), N.distanceTo, ref S[335], pl_115)) < 2.4d)) : t32)));
if (!J.T(pg_116)) { return Val.Null;
}
return J.O(L12, "<span class=\"btn x\">X</span> Read the page", J.F0((_49) => { Val G_118 = default(Val);
G_118 = J.Get(self, N.G, ref S[336]);
_ = J.SetK(J.Get(J.Get(self, N.S, ref S[340]), N.pages, ref S[341]), J.Get(pg_116, N.id, ref S[339]), 1d);
_ = J.Set(J.Get(pg_116, N.g, ref S[343]), N.visible, ref S[344], false);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(pg_116, N.at, ref S[345]), N.clone, ref S[346]), N.setY, ref S[347], (J.Yn(J.Get(pg_116, N.at, ref S[348]), ref S[349]) + 1.3d)), J.O(L9, 24d, 16767114d, 3d, 0.9d, 0.3d));
_ = J.M(G_118, N.save, ref S[350]);
Val t35 = J.GetK(PAGES_14, J.Get(pg_116, N.id, ref S[351]));
Val who_119 = J.At(t35, 0d);
Val l_120 = J.From(t35, 1);
_ = J.M(J.Get(G_118, N.ui, ref S[352]), N.say, ref S[353], J.GetK(WHO_12, who_119), l_120, J.F0((_50) => J.M(G_118, N.hintOnce, ref S[354], "pages", "You can read your pages again in the pause menu, under Story.", 8d)));
return default(Val);
}));
}
public static Val Story_20_update(Val self, Val dt_121) { _ = J.Set(self, N.t, ref S[356], J.Add(J.Get(self, N.t, ref S[355]), dt_121));
Val G_122 = J.Get(self, N.G, ref S[357]);
Val lv_123 = J.Get(G_122, N.level, ref S[358]);
if (J.T(J.Get(self, N.playing, ref S[359]))) { _ = J.Set(G_122, N.camView, ref S[362], (J.T(J.Get(self, N.shot, ref S[360])) ? J.M(self, N.shot, ref S[361]) : Val.Null));
_ = J.M(self, N.wisps, ref S[363], false);
}
_ = J.Set(J.Get(self, N.mark, ref S[365]), N.visible, ref S[366], false);
{ Arr t37 = J.It(J.Get(self, N.pages, ref S[367])); for (int it37 = 0; it37 < t37.n; it37++) { Val p_124 = t37.a[it37];
{ _ = J.Set(J.Get(p_124, N.g, ref S[372]), N.visible, ref S[373], (J.T(out Val t39, (Val)(J.Eq(J.Get(p_124, N.id, ref S[369]), lv_123))) ? J.M(self, N.pageAt, ref S[370], J.Get(p_124, N.id, ref S[371])) : t39));
if (J.T(J.Get(J.Get(p_124, N.g, ref S[374]), N.visible, ref S[375]))) { _ = J.Set(J.Get(self, N.mark, ref S[377]), N.visible, ref S[378], true);
_ = J.M(J.Get(J.Get(self, N.mark, ref S[379]), N.position, ref S[380]), N.copy, ref S[381], J.Get(p_124, N.at, ref S[382]));
_ = J.Set(J.Tmp(out Val t41, J.Get(J.Get(p_124, N.m, ref S[383]), N.rotation, ref S[384])), N.y, ref S[386], (J.Yn(t41, ref S[385]) + (J.N(dt_121) * 0.8d)));
_ = J.Set(J.Get(J.Get(p_124, N.m, ref S[390]), N.position, ref S[391]), N.y, ref S[392], (1.3d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[389])) * 1.6d)) * 0.1d)));
}
} } }
_ = J.Set(J.Get(self, N.beam, ref S[396]), N.visible, ref S[397], (J.T(out Val t44, (Val)((J.Eq(lv_123, (Val)("home")) && !J.T(J.Get(self, N.playing, ref S[394]))))) ? J.M(self, N.ready, ref S[395]) : t44));
return default(Val);
}
public static Val Story_20_next(Val self) { Val G_125 = J.Get(self, N.G, ref S[398]);
if (J.T(J.M(self, N.ready, ref S[399]))) { return ((J.Eq(J.Get(G_125, N.level, ref S[400]), (Val)("home")) || J.Eq(J.C(M_atlas.worldOfLevel_16, J.Get(G_125, N.level, ref S[401])), (Val)("wisp"))) ? J.O(L13, "Talk to Sable", J.Get(J.Get(G_125, N.keeper, ref S[402]), N.pos, ref S[403])) : J.O(L13, "Sail home and talk to Sable", J.Get(J.Get(J.Get(G_125, N.voyage, ref S[404]), N.ship, ref S[405]), N.position, ref S[406])));
}
double k_126 = J.Gn(J.Get(self, N.S, ref S[407]), N.told, ref S[408]);
Val c_127 = J.At(CHAPTERS_13, k_126);
if (((k_126 < 2d) || (k_126 > 4d))) { return Val.Null;
}
return J.O(L13, string.Concat("Choose a world on the star map &nbsp;", J.S(J.M(self, N.count, ref S[409], k_126)), " / ", J.S(J.Get(c_127, N.need, ref S[410]))), (J.T(J.Get(J.Get(J.Get(G_125, N.voyage, ref S[411]), N.ship, ref S[412]), N.visible, ref S[413])) ? J.Get(J.Get(J.Get(G_125, N.voyage, ref S[414]), N.ship, ref S[415]), N.position, ref S[416]) : Val.Null));
}
public static Val Story_20_page(Val self) { Val S_128 = default(Val);
bool end_130 = default(bool);
string h_131 = default(string);
S_128 = J.Get(self, N.S, ref S[417]);
Val s_129 = J.Get(J.Get(self, N.G, ref S[418]), N.state, ref S[419]);
end_130 = !!J.T(J.Get(s_129, N.sunEnd, ref S[420]));
h_131 = "";
_ = J.M(CHAPTERS_13, N.forEach, ref S[421], J.F2((_54, c_132, k_133) => { bool over_134 = ((J.N(k_133) < J.Gn(S_128, N.told, ref S[423])) || end_130);
if ((J.N(k_133) > J.Gn(S_128, N.told, ref S[425]))) { return default(Val);
}
Val got_135 = J.M(J.Get(c_132, N.worlds, ref S[426]), N.filter, ref S[427], J.F1((_55, w_137) => J.GetK(J.Get(S_128, N.pages, ref S[428]), w_137)));
_ = (h_131 += string.Concat(new string[] { "<div class=\"pg-h\">", J.S(J.Add(k_133, (Val)(1d))), ". ", J.S(J.Get(c_132, N.name, ref S[429])), "</div><p class=\"pg-p\">", J.S((over_134 ? J.Get(c_132, N.so, ref S[430]) : (Val)(((J.S(J.Get(c_132, N.sub, ref S[431])) + " ") + (J.T(J.M(self, N.ready, ref S[432])) ? "Talk to Sable at Lantern Rest." : (J.S(J.Get(c_132, N.goal, ref S[433])) + ".")))))), "</p>" }));
{ Arr t46 = J.It(got_135); for (int it46 = 0; it46 < t46.n; it46++) { Val w_138 = t46.a[it46];
{ _ = (h_131 += string.Concat(new string[] { "<p class=\"pg-p\"><i>", J.S(J.Get(J.GetK(J.Get(self, N.ISLE, ref S[434]), w_138), N.name, ref S[435])), ". ", J.S(J.M(J.M(J.GetK(PAGES_14, w_138), N.slice, ref S[436], 1d), N.join, ref S[437], " ")), "</i></p>" }));
} } }
double left_136 = (J.Len(J.Get(c_132, N.worlds, ref S[438])) - J.Len(got_135));
if ((J.T(J.Len(J.Get(c_132, N.worlds, ref S[439]))) && J.T(left_136))) { _ = (h_131 += string.Concat(new string[] { "<p class=\"pg-foot\">", J.S(left_136), " page", ((left_136 > 1d) ? "s" : ""), " of this chapter still to find</p>" }));
}
return default(Val);
}));
return (Val)(h_131);
}
}
}

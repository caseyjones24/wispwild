// Written by unity/tools/translate from src/folk.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_folk {
static readonly Site[] S = new Site[2265];
static readonly Lit L0 = new Lit(N.ferro, N.brannoch, N.pell, N.marrow, N.tamsin, N.luma, N.sef, N.corra, N.quill, N.wenna, N.wendel, N.ivo, N.marlo, N.posy, N.pim, N.ottilie, N.hobb, N.bram, N.brook, N.hollis, N.aldo, N.tobin, N.coral, N.fennel, N.wynn, N.iris);
static readonly Lit L1 = new Lit(N.world, N.name, N.side, N.quest, N.hello, N.thanks);
static readonly Lit L2 = new Lit(N.none, N.fire, N.water, N.wind);
static readonly Lit L3 = new Lit(N.color);
static readonly Lit L4 = new Lit(N.color, N.transparent, N.opacity, N.side);
static readonly Lit L5 = new Lit(N.x, N.y, N.z);
static readonly Lit L6 = new Lit(N.color, N.life, N.size);
static readonly Lit L7 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L8 = new Lit(N.color, N.flatShading);
static readonly Lit L9 = new Lit(N.id, N.d, N.k, N.pos, N.prop, N.sh);
static readonly Lit L10 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L11 = new Lit(N.pos, N.top, N.hot);
static readonly Lit L12 = new Lit(N.color, N.transparent, N.opacity, N.roughness, N.flatShading);
static readonly Lit L13 = new Lit(N.pos, N.door);
static readonly Lit L14 = new Lit(N.pos, N.winds, N.t, N.play);
static readonly Lit L15 = new Lit(N.color, N.transparent, N.opacity, N.roughness);
static readonly Lit L16 = new Lit(N.p, N.g, N.i);
static readonly Lit L17 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L18 = new Lit(N.color, N.emissive);
static readonly Lit L19 = new Lit(N.p, N.st, N.bud, N.fl, N.open);
static readonly Lit L20 = new Lit(N.eye);
static readonly Lit L21 = new Lit(N.eye, N.wall, N.h);
static readonly Lit L22 = new Lit(N.length);
static readonly Lit L23 = new Lit(N.T, N.crown, N.leaf, N.bl, N.apples, N.am, N.heap, N.basket, N.n, N.fall);
static readonly Lit L24 = new Lit(N.i, N.pos, N.g, N.glow);
static readonly Lit L25 = new Lit(N.p, N.sprout, N.thorns, N.grown, N.k);
static readonly Lit L26 = new Lit(N.top, N.bulb, N.glow, N.t);
static readonly Lit L27 = new Lit(N.p, N.heap, N.n);
static readonly Lit L28 = new Lit(N.p, N.sp, N.grown);
static readonly Lit L29 = new Lit(N.color, N.emissive, N.flatShading);
static readonly Lit L30 = new Lit(N.p, N.gem, N.mat, N.kind);
static readonly Lit L31 = new Lit(N.p, N.top, N.b, N.t, N.swing);
static readonly Lit L32 = new Lit(N.color, N.emissive, N.side);
static readonly Lit L33 = new Lit(N.i, N.at, N.bell, N.well);
static readonly Lit L34 = new Lit(N.@base);
static readonly Lit L35 = new Lit(N.b, N.pins, N.dir, N.t, N.end);
static readonly Lit L36 = new Lit(N.lane);
static readonly Lit L37 = new Lit(N.g, N.home, N.up, N.vel, N.t);
static readonly Lit L38 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L39 = new Lit(N.html, N.act);
static readonly Lit L40 = new Lit(N.spring, N.summer, N.autumn, N.winter);
public static Val v3_15;
public static Val v3f_16;
public static Val FOLK_17;
public static Val IRIS_COL_18;
public static readonly Cls Moth_19 = new Cls("Moth");
public static readonly Cls Folk_20 = new Cls("Folk");
static Arr kept96;
static Arr kept97;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_15 = default(Val); v3f_16 = default(Val); FOLK_17 = default(Val); IRIS_COL_18 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
Main();
}
static Val Main() { Val self = default(Val);
v3_15 = (Val)new Three.Vector3();
v3f_16 = (Val)new Three.Vector3();
FOLK_17 = J.O(L0, J.O(L1, "cinder", "Ferro, the glassblower", 1d, "Help Ferro set her glass", J.A("Watch your step, there's lava everywhere! I'm Ferro, and I make glass. At least, I do when my kiln's working.", "It's gone cold, and there's a piece still inside. I need fire to melt the glass, and then water to set it while it's still glowing.", "If you can do that for me, I'll give you the most beautiful thing I ever found in there."), J.A("Look at that, it's perfect! Here, this is yours. I found it in the bottom of the kiln the first time I lit it, and it's never stopped being warm.")), J.O(L1, "rime", "Brannoch, the trapper", (-1d), "Thaw Brannoch's door", J.A("I've been locked out of my own house! There are three slabs of ice blocking the door, and my nice warm fire's on the other side.", "You look like you know a bit about fire. Could you melt them for me?"), J.A("Ahh, that's so much better! Please, take this. I found it on the ice the night the cold came, and it's been glowing ever since.")), J.O(L1, "clock", "Pell, the tinker", 1d, "Wind up Pell's music box", J.A("Can you hear that? Exactly! Nothing! My music box hasn't played a note since the gears stopped turning.", "You can wind it up with gusts of wind. You'll need a few, one right after the other, or the spring slips and you have to start again."), J.A("There it is! My grandmother used to play me that tune. This was tucked away inside the box, and I'd like you to have it.")), J.O(L1, "tide", "Marrow, the beachcomber", (-1d), "Find Marrow's three bottles", J.A("The sea stole my letters! It washed them right off my porch. They're in three bottles, somewhere out on the sandbars.", "You can only see them at low tide, so you'll need to be quick. When the water comes back up, it takes them away again."), J.A("You found all three! I thought I'd lost those forever. Here, this washed up on the beach, and I think you should have it.")), J.O(L1, "bloom", "Tamsin, the gardener", 1d, "Grow Tamsin's three seedlings", J.A("Oh, a visitor! And you've got water with you? My poor seedlings haven't had a drop since it got dark.", "There are three pots. Give them some water and they'll shoot right up. The middle one's covered in thorns, so you'll have to burn those off first."), J.A("Look at them grow! This was inside one of the flowers when it opened. I think it's meant for you.")), J.O(L1, "moon", "Luma, the lamplighter", (-1d), "Light Luma's three moon lamps at once", J.A("Careful where you walk! Around here, the ground's only solid where there's light on it.", "I've got three moon lamps, but they burn out in seconds. If all three are lit at the same time, you can see the old path. I've never been quick enough to do it by myself."), J.A("We did it! Did you see the path? Here, take this. It fell out of the sky the night the sun went dim.")), J.O(L1, "dune", "Sef, the caravan guide", 1d, "Dig out Sef's three chests", J.A("A sandstorm hit us last night and buried everything I own. There are three chests somewhere under those piles of sand.", "Digging's no use, the sand just slides back in. But if you can make some wind, you could blow it all away."), J.A("All three, and there isn't a single grain of sand inside! Take this. I've sold everything else I ever owned, but I could never bring myself to sell this.")), J.O(L1, "storm", "Corra, the rain-keeper", (-1d), "Bring rain to Corra's three planters", J.A("It hasn't rained on my three planters in weeks, and everything's dying. The clouds up here just float past and ignore us.", "Put a little water in a cloud, then push it over a planter, and it'll rain. Don't put too much in, though, or you'll get a thundercloud and burn everything to a crisp."), J.A("Listen to that! Proper rain! Here, this landed on my roof the night the sun went dim. I'd like you to have it.")), J.O(L1, "tee", "Quill, the weigher", (-1d), "Balance Quill's market scale", J.A("I need some help with my scale. There's a sack of flour on one side that weighs four, and nothing on the other side.", "Put exactly four on the empty side so it balances. A stone weighs two, and a splash of water weighs one. Don't stand on it yourself, or you'll throw it off!"), J.A("Perfectly level! You're a natural. Take this. I found it at the bottom of the flour sack, and I've never worked out how it got there.")), J.O(L1, "ring", "Wenna, the lily keeper", 1d, "Water Wenna's moon-lilies", J.A("My moon-lilies are locked in that glasshouse, and the door rusted shut years ago. They're so thirsty, and I can't get in to water them.", "See that little stone ring by the path? Whatever goes in there comes out of another ring inside the glasshouse. Throw some water through it, once for each of the three lilies."), J.A("They're opening! All three of them! You're wonderful. Here, I found this under the flower beds.")), J.O(L1, "wool", "Wendel, the shepherd", 1d, "Bring Wendel's three strays home", J.A("Three of my lumbs jumped the wall into the far corner, and now they can't work out how to get back.", "They back away if you walk at them, but they'll come to water. Splash some on the ground to lead them through the gap at the east end of the wall, then into my pen over here."), J.A("All three home safe, thank you! You'd make a good shepherd. Take this, I found it tangled up in their wool.")), J.O(L1, "gliss", "Ivo, the ice-cutter", 1d, "Fill the three bays of Ivo's ice-house", J.A("I cut all this ice, and none of it's where it should be! My ice-house is west along the shore, past where that big old tusker lives.", "I need one block in each of the three bays at the back. If you push a block it'll slide until it hits something, but it stops on snow, and there's snow in the bays. Think before you push!"), J.A("All three, and perfectly straight! That'll keep the village going until spring. Here, I found this frozen inside one of the blocks.")), J.O(L1, "mum", "Marlo, the troupe master", (-1d), "Put Marlo's three players on their marks", J.A("It's opening night, and all my actors have turned into bronze statues! I need all three of them standing on their marks, on the stage past the maypole.", "A bit of fire wakes them up, and then they copy the way you walk. Splash them with water and they'll stop. The silver mask does everything backwards, and the one on the end always goes the wrong way."), J.A("They're all in their places! What a performance! Here, somebody dropped this in the ticket box.")), J.O(L1, "span", "Posy, the post-runner", 1d, "Send Posy's three parcels down their lines", J.A("I've got three parcels to deliver to three cottages, and all my ropeways are broken. One goes uphill, one sags in the middle, and the third one does both.", "Terra makes the posts taller, and fire pulls the ropes tight. Once it's downhill all the way, give the parcel a push with some wind."), J.A("All three delivered, and nothing's broken! You could have my job. This has been in our lost property for years, so I think it's yours now.")), J.O(L1, "sway", "Pim, the bridgewright", 1d, "Level the three planks of Pim's bridge", J.A("That bridge is my only way home, and I can't get across. Each plank hangs on its own vine. One's too high, and the other two are too low.", "Water makes a vine grow longer, so the plank goes down. Fire makes it shorter, so the plank goes up. Get all three level, please. I always trip over it in the dark!"), J.A("That's perfect! I can go home tonight! Here, this rolled out of my woodpile, and I'd like you to have it.")), J.O(L1, "slip", "Ottilie, the potter", 1d, "Throw and fire three jugs on Ottilie's wheels", J.A("I've got three jugs to make, but the clay's dried out and my arms are too sore to turn the wheels.", "Wet the clay, then use some wind to spin the wheel. When it looks like a jug, bake it with fire. Don't bake it too early, or you'll have made me a brick!"), J.A("Three lovely jugs, and not one crack! The last one rattled when I picked it up, and this was inside.")), J.O(L1, "lode", "Hobb, the smith", 1d, "Bring Hobb's three tool chests to his barrow", J.A("The wind's blown my three tool chests all over the moor! Normally the magnet stone in my barrow would pull them back, but it's too close to my forge, and hot stones don't work.", "If you cool that stone down, it'll pull in any chest that's close enough. You'll have to push the far ones nearer with some wind first."), J.A("All three, and there isn't a scratch on them! This was rattling around at the bottom of the last one. I've worked with metal all my life, and I don't know what it is.")), J.O(L1, "trun", "Bram, the porter", (-1d), "Bring Bram's cart home to the shed", J.A("The brake snapped on my parcel cart, and it rolled all the way to the end of the siding. I can't push it back up by myself.", "Use steam to drive it up to the depot. After that it'll roll down to the shed on its own, but check the switch first. The shed's on the track that goes south."), J.A("It's home, and every parcel's still dry! This fell out of one of the crates. There's no name on it, so I think you should have it.")), J.O(L1, "weir", "Brook, the goatherd", (-1d), "Fill Brook's three goat troughs", J.A("My goats are so thirsty! There are three troughs at the end of the south channel, but only a tiny trickle ever gets there.", "The spring shares its water between all the channels. If you block off some of the others, more of it will come south, and that should fill all three."), J.A("Listen to them slurping! All three are full! You're really good at this. Here, this was at the bottom of one of the troughs.")), J.O(L1, "tind", "Hollis, the beekeeper", 1d, "Calm Hollis's bees with smoke", J.A("My bees have been so grumpy since everything went grey. There are three hives in the grass, west of here, and they won't let me anywhere near the honey.", "Smoke calms them down. Light the grass so that the wind blows the smoke over each hive. You can change the wind if you need to, but please don't set fire to the hives!"), J.A("They've gone all sleepy! Listen to that hum. I'll have honey by tomorrow! Here, I found this in one of the combs.")), J.O(L1, "year", "Aldo, the orchard keeper", (-1d), "Take Aldo's apple tree through the seasons", J.A("My apple tree went to sleep when winter came, and winter never ended. I haven't had an apple in years.", "It needs to go through the seasons again. Spring first, so it flowers. Then summer, so the apples grow. Then autumn, so they get ripe. If you mix them up, it'll have to start over."), J.A("Look at them all! A whole basket of apples, and they're so red! Take this. I found it in the ground when I first planted that tree.")), J.O(L1, "roll", "Tobin, the bowler", 1d, "Bowl a strike on Tobin's lane", J.A("I've got a bowling lane just east of here, between the gate and the hut. Nobody's knocked down all six pins in one go since I lost my good boulder.", "There's a new boulder at the top of the lane. Hit it with a gust and send it down. You have to get all six at once, or they stand back up."), J.A("A strike! All six of them! I haven't seen one of those since I was a boy. Here, you've earned this.")), J.O(L1, "bub", "Coral, the chime-maker", (-1d), "Ring Coral's three bubble chimes", J.A("My chimes only ring when a bubble floats into them. I've hung them up nice and high, but the bubbles always drift off the wrong way.", "There's a sea flower under each chime. Splash it with water to blow a bubble, then use a little gust to push the bubble into the chime. There are three of them."), J.A("All three! Isn't that lovely? I found this inside a bubble once, and I'd like you to have it.")), J.O(L1, "cap", "Fennel, the spore-gatherer", 1d, "Tilt Fennel's three caps at her basket", J.A("I'm trying to collect spores in this basket, but my three little mushrooms keep firing them off in the wrong direction.", "A gust of wind will tilt a mushroom. If you tip all three so they point at my basket, the spores should fly right in."), J.A("Look at that, they're all going in! Here, I found this at the bottom of the basket. I don't think it's a spore.")), J.O(L1, "echo", "Wynn, the bell-ringer", (-1d), "Ring Wynn's two bells together", J.A("I've got two bells that are meant to be rung together. The trouble is, one's here and the other's way out in the valley, so nobody can do both at once.", "But an echo could! That stone next to my bell copies any spell you cast there, a few seconds later. If you can get both bells to ring at the same moment, I'll give you something special."), J.A("Did you hear that? They sounded like one bell! I've waited my whole life to hear that. Here, this is for you.")), J.O(L1, "prism", "Iris, the glazier", 1d, "Colour Iris's three window crystals", J.A("I'm making a stained glass window out of three crystals. Each one takes on the colour of the last spell that hit it.", "I want three different colours, please. So that's one with fire, one with water, and one with wind."), J.A("Oh, that's gorgeous! Look at the light coming through it! Here, this was right in the middle of the biggest crystal when I cut it open.")));
IRIS_COL_18 = J.O(L2, 6972544d, 16742960d, 3836632d, 10152191d);
Moth_19.Setup(default(Val));
Moth_19.ctor = (Fn)J.F2(Moth_19_ctor).o;
Moth_19.Method(N.update, J.F1(Moth_19_update));
Moth_19.Method(N.pop, J.F0(Moth_19_pop));
Folk_20.Setup(default(Val));
Folk_20.ctor = (Fn)J.F1(Folk_20_ctor).o;
Folk_20.Method(N.knockPin, J.F2(Folk_20_knockPin));
Folk_20.Method(N.updateLane, J.F1(Folk_20_updateLane));
Folk_20.Method(N.irisSet, J.F2(Folk_20_irisSet));
Folk_20.Method(N.orchard, J.F1(Folk_20_orchard));
Folk_20.Method(N.openLily, J.F2(Folk_20_openLily));
Folk_20.Method(N.angry, J.F1(Folk_20_angry));
Folk_20.Method(N.hivesTick, J.F1(Folk_20_hivesTick));
Folk_20.Method(N.restore, J.F0(Folk_20_restore));
Folk_20.Method(N.done, J.F1(Folk_20_done));
Folk_20.Method(N.finish, J.F1(Folk_20_finish));
Folk_20.Method(N.interact, J.F1(Folk_20_interact));
Folk_20.Method(N.fireAt, J.F2(Folk_20_fireAt));
Folk_20.Method(N.waterAt, J.F2(Folk_20_waterAt));
Folk_20.Method(N.gust, J.F2(Folk_20_gust));
Folk_20.Method(N.solidHit, J.F0(Folk_20_solidHit));
Folk_20.Method(N.targets, J.F3(Folk_20_targets));
Folk_20.Method(N.update, J.F1(Folk_20_update));
return default(Val);
}
public static Val Moth_19_ctor(Val self, Val G_21, Val at_22) { Val g_23 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_21);
_ = J.Set(self, N.pos, ref S[2], J.M(at_22, N.clone, ref S[1]));
_ = J.Set(self, N.t, ref S[3], 0d);
_ = J.Set(self, N.life, ref S[4], 25d);
_ = J.Set(self, N.dir, ref S[5], (Lib.Random() * 6.28d));
_ = J.Set(self, N.dead, ref S[6], false);
_ = J.Set(self, N.level, ref S[8], J.Get(G_21, N.level, ref S[7]));
g_23 = (Val)new Three.Group();
Val body_24 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.28d, 10d, 8d), (Val)new Three.MeshBasicMaterial(J.O(L3, 16765530d)));
_ = J.M(J.Get(body_24, N.scale, ref S[9]), N.set, ref S[10], 0.8d, 0.8d, 1.3d);
_ = J.M(g_23, N.add, ref S[11], body_24);
_ = J.Set(self, N.wings, ref S[17], J.M(J.A((-1d), 1d), N.map, ref S[12], J.F1((_2, s_25) => { Val w_26 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(0.42d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L4, 16773312d, true, 0.8d, Three.DoubleSide)));
_ = J.Set(J.Get(w_26, N.position, ref S[14]), N.x, ref S[15], (J.N(s_25) * 0.35d));
_ = J.M(g_23, N.add, ref S[16], w_26);
return w_26;
})));
_ = J.M(g_23, N.add, ref S[18], M_fx.glowSprite_24((Val)(16765530d), 2.4d, 0.5d));
_ = J.Set(J.Get(g_23, N.userData, ref S[20]), N.global, ref S[21], true);
_ = J.M(J.Get(G_21, N.scene, ref S[22]), N.add, ref S[23], g_23);
_ = J.Set(self, N.o, ref S[24], g_23);
return default(Val);
}
public static Val Moth_19_update(Val self, Val dt_27) { Val G_28 = J.Get(self, N.G, ref S[25]);
Val pl_29 = J.Get(J.Get(G_28, N.player, ref S[26]), N.pos, ref S[27]);
_ = J.Set(self, N.t, ref S[29], J.Add(J.Get(self, N.t, ref S[28]), dt_27));
_ = J.Set(self, N.life, ref S[31], (J.Gn(self, N.life, ref S[30]) - J.N(dt_27)));
double d_30 = Lib.Hypot((J.Xn(pl_29, ref S[32]) - J.Xn(J.Get(self, N.pos, ref S[33]), ref S[34])), (J.Zn(pl_29, ref S[35]) - J.Zn(J.Get(self, N.pos, ref S[36]), ref S[37])));
if ((d_30 < 7d)) { _ = J.Set(self, N.dir, ref S[45], (Lib.Atan2((J.Zn(J.Get(self, N.pos, ref S[38]), ref S[39]) - J.Zn(pl_29, ref S[40])), (J.Xn(J.Get(self, N.pos, ref S[41]), ref S[42]) - J.Xn(pl_29, ref S[43]))) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[44])) * 3d)) * 0.8d)));
} else { _ = J.Set(self, N.dir, ref S[47], J.Add(J.Get(self, N.dir, ref S[46]), (Val)((((Lib.Random() - 0.5d) * J.N(dt_27)) * 4d))));
}
double sp_31 = ((d_30 < 7d) ? 6.2d : 2.5d);
_ = J.Set(J.Tmp(out Val t3, J.Get(self, N.pos, ref S[48])), N.x, ref S[51], (J.Xn(t3, ref S[49]) + ((Lib.Cos(J.N(J.Get(self, N.dir, ref S[50]))) * sp_31) * J.N(dt_27))));
_ = J.Set(J.Tmp(out Val t4, J.Get(self, N.pos, ref S[52])), N.z, ref S[55], (J.Zn(t4, ref S[53]) + ((Lib.Sin(J.N(J.Get(self, N.dir, ref S[54]))) * sp_31) * J.N(dt_27))));
double gy_32 = M_world.groundAt_143(J.Xn(J.Get(self, N.pos, ref S[56]), ref S[57]), J.Zn(J.Get(self, N.pos, ref S[58]), ref S[59]), (J.Yn(J.Get(self, N.pos, ref S[60]), ref S[61]) + 4d));
_ = J.Set(J.Tmp(out Val t5, J.Get(self, N.pos, ref S[62])), N.y, ref S[69], (J.Yn(t5, ref S[63]) + ((((gy_32 == (-double.PositiveInfinity)) ? J.Yn(J.Get(self, N.pos, ref S[64]), ref S[65]) : ((gy_32 + 1.6d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[66])) * 2.5d)) * 0.6d))) - J.Yn(J.Get(self, N.pos, ref S[67]), ref S[68])) * Lib.Min(1d, (J.N(dt_27) * 3d)))));
_ = J.M(J.Get(J.Get(self, N.o, ref S[70]), N.position, ref S[71]), N.copy, ref S[72], J.Get(self, N.pos, ref S[73]));
_ = J.Set(J.Get(J.Get(self, N.o, ref S[77]), N.rotation, ref S[78]), N.y, ref S[79], ((-J.N(J.Get(self, N.dir, ref S[76]))) + (Math.PI / 2d)));
_ = J.M(J.Get(self, N.wings, ref S[80]), N.forEach, ref S[81], J.F2((_4, w_33, j_34) => { _ = J.Set(J.Get(w_33, N.rotation, ref S[84]), N.y, ref S[85], ((J.T(j_34) ? 1d : (-1d)) * (0.3d + (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[83])) * 18d))) * 1.1d))));
return default(Val);
}));
if ((Lib.Random() < (J.N(dt_27) * 10d))) { _ = M_fx.spawn_19(J.Get(self, N.pos, ref S[86]), J.O(L5, 0d, (-0.3d), 0d), J.O(L6, 16765530d, 0.6d, 0.25d));
}
if ((Lib.Hypot((J.Xn(pl_29, ref S[96]) - J.Xn(J.Get(self, N.pos, ref S[97]), ref S[98])), ((J.Yn(pl_29, ref S[99]) + 1d) - J.Yn(J.Get(self, N.pos, ref S[100]), ref S[101])), (J.Zn(pl_29, ref S[102]) - J.Zn(J.Get(self, N.pos, ref S[103]), ref S[104]))) < 1.2d)) { _ = J.M(self, N.pop, ref S[105]);
}
if (((J.Gn(self, N.life, ref S[107]) <= 0d) || !J.Eq(J.Get(G_28, N.level, ref S[108]), J.Get(self, N.level, ref S[109])))) { _ = J.Set(self, N.dead, ref S[110], true);
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[111]), J.O(L7, 10d, 16773312d, 2d, 0.5d, 0.3d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[112]), N.scene, ref S[113]), N.remove, ref S[114], J.Get(self, N.o, ref S[115]));
}
return default(Val);
}
public static Val Moth_19_pop(Val self) { if (J.T(J.Get(self, N.dead, ref S[116]))) { return default(Val);
}
Val G_35 = J.Get(self, N.G, ref S[117]);
_ = J.Set(self, N.dead, ref S[118], true);
_ = J.M(J.Get(G_35, N.scene, ref S[119]), N.remove, ref S[120], J.Get(self, N.o, ref S[121]));
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[122]), J.O(L7, 50d, 16765530d, 6d, 0.8d, 0.45d));
_ = J.M(G_35, N.addMotes, ref S[123], 20d);
_ = J.M(J.Get(G_35, N.ui, ref S[124]), N.hint, ref S[125], "A mote moth! &nbsp;+20 motes", 3d);
_ = M_input.rumble_8(0.3d, 0.3d, 120d);
return default(Val);
}
public static Val Folk_20_ctor(Val self, Val G_36) { Val s_39 = default(Val);
Val stone_40 = default(Val);
Val wood_41 = default(Val);
_ = J.Set(self, N.G, ref S[126], G_36);
Val st_37 = J.Get(G_36, N.state, ref S[127]);
_ = J.Set(st_37, N.folk, ref S[129], (J.T(out Val t8, J.Get(st_37, N.folk, ref S[128])) ? t8 : (Val)J.O0()));
Val F_38 = J.Get(st_37, N.folk, ref S[130]);
_ = J.Set(F_38, N.talked, ref S[132], (J.T(out Val t9, J.Get(F_38, N.talked, ref S[131])) ? t9 : (Val)J.O0()));
_ = J.Set(F_38, N.bottles, ref S[134], (J.T(out Val t10, J.Get(F_38, N.bottles, ref S[133])) ? t10 : J.A(0d, 0d, 0d)));
s_39 = J.Get(G_36, N.scene, ref S[135]);
stone_40 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 9075306d, true)));
wood_41 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 8018490d, true)));
Val lv_42(Val o_43, string l_44) { _ = J.Set(J.Get(o_43, N.userData, ref S[137]), N.level, ref S[138], l_44);
_ = J.M(s_39, N.add, ref S[139], o_43);
return o_43;
}
_ = J.Set(self, N.people, ref S[140], (Val)J.O0());
{ Arr t12 = J.It(Lib.Object_entries(FOLK_17)); for (int it12 = 0; it12 < t12.n; it12++) { Val id_45 = J.At(t12.a[it12], 0d);
Val d_46 = J.At(t12.a[it12], 1d);
{ Val m_47 = J.GetK(J.Get(J.Get(G_36, N.voyage, ref S[141]), N.moors, ref S[142]), J.Get(d_46, N.world, ref S[143]));
Val side_48 = J.M((Val)new Three.Vector3((-J.Zn(J.Get(m_47, N.dir, ref S[144]), ref S[145])), 0d, J.X(J.Get(m_47, N.dir, ref S[146]), ref S[147])), N.multiplyScalar, ref S[148], J.Get(d_46, N.side, ref S[149]));
Val pos_49 = J.M(J.M(J.M(J.Get(m_47, N.shore, ref S[150]), N.clone, ref S[151]), N.addScaledVector, ref S[152], J.Get(m_47, N.dir, ref S[153]), (-5d)), N.addScaledVector, ref S[154], side_48, 7d);
_ = J.Set(pos_49, N.y, ref S[158], M_world.groundAt_143(J.Xn(pos_49, ref S[155]), J.Zn(pos_49, ref S[156]), (J.Yn(pos_49, ref S[157]) + 6d)));
Val k_50 = J.New((Val)M_entities.Keeper_89, id_45, pos_49, s_39);
_ = J.Set(J.Get(J.Get(k_50, N.model, ref S[162]), N.userData, ref S[163]), N.level, ref S[164], J.Get(d_46, N.world, ref S[161]));
Val prop_51 = J.M(J.M(J.M(pos_49, N.clone, ref S[165]), N.addScaledVector, ref S[166], side_48, 2.6d), N.addScaledVector, ref S[167], J.Get(m_47, N.dir, ref S[168]), (-0.6d));
_ = J.Set(prop_51, N.y, ref S[172], M_world.groundAt_143(J.Xn(prop_51, ref S[169]), J.Zn(prop_51, ref S[170]), (J.Yn(prop_51, ref S[171]) + 6d)));
_ = J.SetK(J.Get(self, N.people, ref S[181]), id_45, J.O(L9, id_45, d_46, k_50, pos_49, prop_51, J.M(J.Get(G_36, N.missions, ref S[174]), N.extra, ref S[175], J.Get(d_46, N.world, ref S[176]), ("folk-" + J.S(id_45)), J.Get(d_46, N.quest, ref S[177]), J.F0((_8) => (Val)(!!J.T(J.GetK(J.Get(J.Get(J.Get(G_36, N.state, ref S[178]), N.folk, ref S[179]), N.talked, ref S[180]), id_45)))))));
} } }
if (J.NN(out Val t15, J.Get(G_36, N.slip, ref S[182]))) { _ = J.M(t15, N.ottSetup, ref S[183], J.Get(J.Get(J.Get(self, N.people, ref S[184]), N.ottilie, ref S[185]), N.prop, ref S[186])); }
if (J.NN(out Val t16, J.Get(G_36, N.lode, ref S[187]))) { _ = J.M(t16, N.hobbSetup, ref S[188], J.Get(J.Get(J.Get(self, N.people, ref S[189]), N.hobb, ref S[190]), N.prop, ref S[191])); }
{ Val P0_52 = J.Get(J.Get(J.Get(self, N.people, ref S[192]), N.ferro, ref S[193]), N.prop, ref S[194]);
Val g_53 = lv_42((Val)new Three.Group(), "cinder");
_ = J.M(J.Get(g_53, N.position, ref S[195]), N.copy, ref S[196], P0_52);
Val dome_54 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(1.3d, 12d, 8d, 0d, 6.283d, 0d, 1.6d), stone_40);
_ = J.M(g_53, N.add, ref S[197], dome_54);
Val mouth_55 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(0.5d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L3, 1708048d)));
_ = J.M(J.Get(mouth_55, N.position, ref S[198]), N.set, ref S[199], 0d, 0.5d, 1.28d);
_ = J.M(g_53, N.add, ref S[200], mouth_55);
_ = J.Set(self, N.kilnMouth, ref S[201], mouth_55);
_ = J.Set(self, N.kilnGlow, ref S[202], M_fx.glowSprite_24((Val)(16744496d), 0.01d, 0.9d));
_ = J.Set(J.Get(J.Get(self, N.kilnGlow, ref S[205]), N.position, ref S[206]), N.y, ref S[207], 0.8d);
_ = J.M(g_53, N.add, ref S[208], J.Get(self, N.kilnGlow, ref S[209]));
_ = J.M(M_world.colliders_153, N.push, ref S[210], J.O(L10, J.X(P0_52, ref S[211]), J.Z(P0_52, ref S[212]), 1.3d, (J.Yn(P0_52, ref S[213]) + 1.3d)));
_ = J.Set(self, N.kiln, ref S[217], J.O(L11, P0_52, J.M(J.M(P0_52, N.clone, ref S[214]), N.setY, ref S[215], (J.Yn(P0_52, ref S[216]) + 0.9d)), 0d));
}
{ Val g_57 = default(Val);
Val ice_60 = default(Val);
Val P0_56 = J.Get(J.Get(J.Get(self, N.people, ref S[218]), N.brannoch, ref S[219]), N.prop, ref S[220]);
g_57 = lv_42((Val)new Three.Group(), "rime");
_ = J.M(J.Get(g_57, N.position, ref S[221]), N.copy, ref S[222], P0_56);
Val hut_58 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(3d, 2.4d, 3d), wood_41);
_ = J.Set(J.Get(hut_58, N.position, ref S[224]), N.y, ref S[225], 1.2d);
_ = J.M(g_57, N.add, ref S[226], hut_58);
Val roof_59 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(2.6d, 1.6d, 4d), (Val)new Three.MeshLambertMaterial(J.O(L3, 15266040d)));
_ = J.Set(J.Get(roof_59, N.position, ref S[228]), N.y, ref S[229], 3.2d);
_ = J.Set(J.Get(roof_59, N.rotation, ref S[231]), N.y, ref S[232], 0.785d);
_ = J.M(g_57, N.add, ref S[233], roof_59);
ice_60 = M_shaders.shiny_9(J.O(L12, 12577023d, true, 0.8d, 0.1d, true));
_ = J.Set(self, N.slabs, ref S[241], J.M(J.A(0d, 1d, 2d), N.map, ref S[234], J.F1((_9, i_61) => { Val m_62 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.4d, 0.6d, 0.4d), ice_60);
_ = J.M(J.Get(m_62, N.position, ref S[235]), N.set, ref S[236], 0d, (0.4d + (J.N(i_61) * 0.62d)), 1.6d);
_ = J.Set(J.Get(m_62, N.rotation, ref S[238]), N.z, ref S[239], ((J.N(i_61) - 1d) * 0.12d));
_ = J.M(g_57, N.add, ref S[240], m_62);
return m_62;
})));
_ = J.M(M_world.colliders_153, N.push, ref S[242], J.O(L10, J.X(P0_56, ref S[243]), J.Z(P0_56, ref S[244]), 1.7d, (J.Yn(P0_56, ref S[245]) + 2.4d)));
_ = J.Set(self, N.hut, ref S[247], J.O(L13, P0_56, J.M(P0_56, N.clone, ref S[246])));
_ = J.Set(J.Tmp(out Val t22, J.Get(J.Get(self, N.hut, ref S[248]), N.door, ref S[249])), N.y, ref S[251], (J.Yn(t22, ref S[250]) + 1d));
}
{ Val P0_63 = J.Get(J.Get(J.Get(self, N.people, ref S[252]), N.pell, ref S[253]), N.prop, ref S[254]);
Val g_64 = lv_42((Val)new Three.Group(), "clock");
_ = J.M(J.Get(g_64, N.position, ref S[255]), N.copy, ref S[256], P0_63);
Val box_65 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.4d, 0.9d, 1d), (Val)new Three.MeshLambertMaterial(J.O(L3, 12619840d)));
_ = J.Set(J.Get(box_65, N.position, ref S[258]), N.y, ref S[259], 0.45d);
_ = J.M(g_64, N.add, ref S[260], box_65);
Val wheel_66 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.42d, 0.07d, 5d, 12d), (Val)new Three.MeshLambertMaterial(J.O(L3, 6967344d)));
_ = J.M(J.Get(wheel_66, N.position, ref S[261]), N.set, ref S[262], 0.8d, 0.55d, 0d);
_ = J.Set(J.Get(wheel_66, N.rotation, ref S[264]), N.y, ref S[265], (Math.PI / 2d));
_ = J.M(g_64, N.add, ref S[266], wheel_66);
_ = J.Set(self, N.crank, ref S[267], wheel_66);
_ = J.M(M_world.colliders_153, N.push, ref S[268], J.O(L10, J.X(P0_63, ref S[269]), J.Z(P0_63, ref S[270]), 0.9d, (J.Yn(P0_63, ref S[271]) + 0.9d)));
_ = J.Set(self, N.box, ref S[272], J.O(L14, P0_63, 0d, 0d, 0d));
}
{ Val glass_67 = default(Val);
glass_67 = M_shaders.shiny_9(J.O(L15, 7002272d, true, 0.75d, 0.1d));
Val spots_68 = J.A(J.At(J.At(M_world.TBARS_69, 0d), 2d), J.At(J.At(M_world.TBARS_69, 1d), 2d), J.At(J.At(M_world.TBARS_69, 0d), 3d));
_ = J.Set(self, N.bottles, ref S[287], J.M(spots_68, N.map, ref S[273], J.F2((_10, p10_0, i_71) => { Val x_69 = J.At(p10_0, 0d);
Val z_70 = J.At(p10_0, 1d);
Val p_72 = M_world.P_146((Val)("tide"), J.N(x_69), J.N(z_70), 0.25d);
Val g_73 = lv_42((Val)new Three.Group(), "tide");
_ = J.M(J.Get(g_73, N.position, ref S[274]), N.copy, ref S[275], p_72);
Val b_74 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.18d, 0.22d, 0.6d, 8d), glass_67);
_ = J.Set(J.Get(b_74, N.rotation, ref S[277]), N.z, ref S[278], 1.3d);
_ = J.M(g_73, N.add, ref S[279], b_74);
Val n_75 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.08d, 0.1d, 0.22d, 6d), glass_67);
_ = J.M(J.Get(n_75, N.position, ref S[280]), N.set, ref S[281], (-0.38d), 0.08d, 0d);
_ = J.Set(J.Get(n_75, N.rotation, ref S[283]), N.z, ref S[284], 1.3d);
_ = J.M(g_73, N.add, ref S[285], n_75);
_ = J.M(g_73, N.add, ref S[286], M_fx.glowSprite_24((Val)(12582880d), 1.2d, 0.4d));
return J.O(L16, p_72, g_73, i_71);
})));
}
{ Val m_77 = default(Val);
Val sd_78 = default(Val);
Val H_79 = default(Val);
Val soil_86 = default(Val);
Val stemM_87 = default(Val);
Val petalM_88 = default(Val);
Val p_76 = J.Get(J.Get(self, N.people, ref S[288]), N.wenna, ref S[289]);
m_77 = J.Get(J.Get(J.Get(G_36, N.voyage, ref S[290]), N.moors, ref S[291]), N.ring, ref S[292]);
sd_78 = J.M((Val)new Three.Vector3((-J.Zn(J.Get(m_77, N.dir, ref S[293]), ref S[294])), 0d, J.X(J.Get(m_77, N.dir, ref S[295]), ref S[296])), N.multiplyScalar, ref S[297], J.Get(J.Get(p_76, N.d, ref S[298]), N.side, ref S[299]));
H_79 = J.M(J.M(J.M(J.Get(p_76, N.pos, ref S[300]), N.clone, ref S[301]), N.addScaledVector, ref S[302], sd_78, 7d), N.addScaledVector, ref S[303], J.Get(m_77, N.dir, ref S[304]), (-3d));
Val Rg_80 = J.Get(G_36, N.ring, ref S[305]);
_ = J.Set(H_79, N.y, ref S[309], M_world.groundAt_143(J.Xn(H_79, ref S[306]), J.Zn(H_79, ref S[307]), (J.Yn(H_79, ref S[308]) + 6d)));
Val glass_81 = (Val)new Three.MeshLambertMaterial(J.O(L17, 14216447d, true, 0.3d, false));
Val ct_82 = J.M(Rg_80, N.court, ref S[310], H_79, 3.4d, 4.5d, glass_81);
_ = J.Set(ct_82, N.dome, ref S[311], true);
Val dome_83 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(3.4d, 16d, 8d, 0d, 6.283d, 0d, (Math.PI / 2d)), glass_81);
_ = J.Set(J.Get(dome_83, N.position, ref S[313]), N.y, ref S[314], 4.5d);
_ = J.M(J.Get(ct_82, N.g, ref S[315]), N.add, ref S[316], dome_83);
{ double k_91 = 0d;
for (; (k_91 < 8d); k_91++) { { double a_92 = ((k_91 / 8d) * 6.283d);
Val rib_93 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.14d, 4.6d, 0.14d), wood_41);
_ = J.M(J.Get(rib_93, N.position, ref S[317]), N.set, ref S[318], (Lib.Sin(a_92) * 3.42d), 2.2d, (Lib.Cos(a_92) * 3.42d));
_ = J.M(J.Get(ct_82, N.g, ref S[319]), N.add, ref S[320], rib_93);
} } }
Val arc_84 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(3.4d, 0.08d, 4d, 28d, Math.PI), wood_41);
_ = J.Set(J.Get(arc_84, N.position, ref S[322]), N.y, ref S[323], 4.5d);
_ = J.M(J.Get(ct_82, N.g, ref S[324]), N.add, ref S[325], arc_84);
Val arc2_85 = J.M(arc_84, N.clone, ref S[326]);
_ = J.Set(J.Get(arc2_85, N.rotation, ref S[328]), N.y, ref S[329], (Math.PI / 2d));
_ = J.M(J.Get(ct_82, N.g, ref S[330]), N.add, ref S[331], arc2_85);
soil_86 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 4864554d)));
stemM_87 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 5937754d)));
petalM_88 = (Val)new Three.MeshLambertMaterial(J.O(L18, 15261951d, 3813472d));
_ = J.Set(self, N.lilies, ref S[375], J.M(J.A((-1.4d), 0d, 1.4d), N.map, ref S[332], J.F1((_11, o_94) => { Val q_95 = J.M(J.M(J.M(H_79, N.clone, ref S[333]), N.addScaledVector, ref S[334], sd_78, 0.9d), N.addScaledVector, ref S[335], J.Get(m_77, N.dir, ref S[336]), o_94);
Val g_96 = lv_42((Val)new Three.Group(), "ring");
_ = J.M(J.Get(g_96, N.position, ref S[337]), N.copy, ref S[338], q_95);
Val bed_97 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1d, 0.5d, 1d), wood_41);
_ = J.Set(J.Get(bed_97, N.position, ref S[340]), N.y, ref S[341], 0.25d);
_ = J.M(g_96, N.add, ref S[342], bed_97);
Val dirt_98 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.85d, 0.06d, 0.85d), soil_86);
_ = J.Set(J.Get(dirt_98, N.position, ref S[344]), N.y, ref S[345], 0.5d);
_ = J.M(g_96, N.add, ref S[346], dirt_98);
Val st_99 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.04d, 0.06d, 0.9d, 5d), stemM_87);
_ = J.Set(J.Get(st_99, N.position, ref S[348]), N.y, ref S[349], 0.95d);
_ = J.Set(J.Get(st_99, N.rotation, ref S[351]), N.z, ref S[352], 0.5d);
_ = J.M(g_96, N.add, ref S[353], st_99);
Val bud_100 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.2d, 8d, 6d), petalM_88);
_ = J.M(J.Get(bud_100, N.position, ref S[354]), N.set, ref S[355], (-0.2d), 1.3d, 0d);
_ = J.Set(J.Get(bud_100, N.scale, ref S[357]), N.y, ref S[358], 1.4d);
_ = J.M(g_96, N.add, ref S[359], bud_100);
Val fl_101 = (Val)new Three.Group();
_ = J.M(J.Get(fl_101, N.position, ref S[360]), N.set, ref S[361], 0d, 1.45d, 0d);
_ = J.Set(fl_101, N.visible, ref S[362], false);
_ = J.M(g_96, N.add, ref S[363], fl_101);
{ double i_102 = 0d;
for (; (i_102 < 6d); i_102++) { { Val pe_103 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.3d, 8d, 5d), petalM_88);
double a_104 = ((i_102 / 6d) * 6.283d);
_ = J.M(J.Get(pe_103, N.scale, ref S[364]), N.set, ref S[365], 1d, 0.3d, 0.5d);
_ = J.M(J.Get(pe_103, N.position, ref S[366]), N.set, ref S[367], (Lib.Cos(a_104) * 0.32d), 0d, (Lib.Sin(a_104) * 0.32d));
_ = J.Set(J.Get(pe_103, N.rotation, ref S[369]), N.y, ref S[370], (-a_104));
_ = J.M(fl_101, N.add, ref S[371], pe_103);
} } }
return J.O(L19, J.M(J.M(q_95, N.clone, ref S[372]), N.setY, ref S[373], (J.Yn(q_95, ref S[374]) + 1d)), st_99, bud_100, fl_101, false);
})));
Val a_89 = J.M(Rg_80, N.addRing, ref S[376], J.M(J.M(J.M(J.Get(p_76, N.pos, ref S[377]), N.clone, ref S[378]), N.addScaledVector, ref S[379], J.Get(m_77, N.dir, ref S[380]), (-3.5d)), N.addScaledVector, ref S[381], sd_78, 1.5d), Lib.Atan2((-J.Xn(J.Get(m_77, N.dir, ref S[382]), ref S[383])), (-J.Zn(J.Get(m_77, N.dir, ref S[384]), ref S[385]))), J.O(L20, true));
_ = J.Set(J.Get(a_89, N.@base, ref S[398]), N.y, ref S[399], J.Set(J.Get(J.Get(a_89, N.g, ref S[395]), N.position, ref S[396]), N.y, ref S[397], M_world.groundAt_143(J.Xn(J.Get(a_89, N.@base, ref S[389]), ref S[390]), J.Zn(J.Get(a_89, N.@base, ref S[391]), ref S[392]), (J.Yn(J.Get(a_89, N.@base, ref S[393]), ref S[394]) + 6d))));
_ = J.M(Rg_80, N.place, ref S[400], a_89);
Val b_90 = J.M(Rg_80, N.addRing, ref S[401], J.M(J.M(H_79, N.clone, ref S[402]), N.addScaledVector, ref S[403], sd_78, (-2.1d)), Lib.Atan2(J.Xn(sd_78, ref S[404]), J.Zn(sd_78, ref S[405])), J.O(L21, true, 1.2d, 2.4d));
_ = J.M(Rg_80, N.link, ref S[406], a_89, b_90, 9109402d);
_ = J.Set(self, N.lilyEye, ref S[407], a_89);
_ = J.M(J.Get(Rg_80, N.wanted, ref S[408]), N.push, ref S[409], J.F1((_12, kind_105) => ((J.Eq(kind_105, (Val)("water")) && !J.T(J.M(self, N.done, ref S[410], "wenna"))) ? J.M(J.M(J.Get(self, N.lilies, ref S[411]), N.filter, ref S[412], J.F1((_13, l_106) => (Val)(!J.T(J.Get(l_106, N.open, ref S[413]))))), N.map, ref S[414], J.F1((_14, l_107) => J.Get(l_107, N.p, ref S[415]))) : J.A())));
}
{ Val crown_116 = default(Val);
Val am_119 = default(Val);
Val p_108 = J.Get(J.Get(self, N.people, ref S[416]), N.aldo, ref S[417]);
Val m_109 = J.Get(J.Get(J.Get(G_36, N.voyage, ref S[418]), N.moors, ref S[419]), N.year, ref S[420]);
Val sd_110 = J.M((Val)new Three.Vector3((-J.Zn(J.Get(m_109, N.dir, ref S[421]), ref S[422])), 0d, J.X(J.Get(m_109, N.dir, ref S[423]), ref S[424])), N.multiplyScalar, ref S[425], J.Get(J.Get(p_108, N.d, ref S[426]), N.side, ref S[427]));
Val T_111 = J.M(J.M(J.M(J.Get(p_108, N.pos, ref S[428]), N.clone, ref S[429]), N.addScaledVector, ref S[430], sd_110, 4.5d), N.addScaledVector, ref S[431], J.Get(m_109, N.dir, ref S[432]), (-2.5d));
_ = J.Set(T_111, N.y, ref S[436], M_world.groundAt_143(J.Xn(T_111, ref S[433]), J.Zn(T_111, ref S[434]), (J.Yn(T_111, ref S[435]) + 6d)));
Val g_112 = lv_42((Val)new Three.Group(), "year");
_ = J.M(J.Get(g_112, N.position, ref S[437]), N.copy, ref S[438], T_111);
Val bark_113 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 6965808d, true)));
Val leaf_114 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 15266040d, true)));
Val tr_115 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.25d, 0.4d, 2.6d, 6d), bark_113);
_ = J.Set(J.Get(tr_115, N.position, ref S[440]), N.y, ref S[441], 1.3d);
_ = J.M(g_112, N.add, ref S[442], tr_115);
crown_116 = (Val)new Three.Group();
_ = J.Set(J.Get(crown_116, N.position, ref S[444]), N.y, ref S[445], 3.2d);
_ = J.M(g_112, N.add, ref S[446], crown_116);
{ double k_127 = 0d;
for (; (k_127 < 4d); k_127++) { { double a_128 = ((k_127 / 4d) * 6.283d);
Val c_129 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(1.1d, 0d), leaf_114);
_ = J.M(J.Get(c_129, N.position, ref S[447]), N.set, ref S[448], (Lib.Cos(a_128) * 0.9d), ((k_127 % 2d) * 0.4d), (Lib.Sin(a_128) * 0.9d));
_ = J.M(crown_116, N.add, ref S[449], c_129);
} } }
Val bl_117 = (Val)new Three.Group();
Val pink_118 = (Val)new Three.MeshBasicMaterial(J.O(L3, 16763100d));
{ double k_130 = 0d;
for (; (k_130 < 10d); k_130++) { { Val b_131 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(0.14d, 0d), pink_118);
double a_132 = (k_130 * 2.4d);
_ = J.M(J.Get(b_131, N.position, ref S[450]), N.set, ref S[451], (Lib.Cos(a_132) * 1.6d), (0.2d + ((k_130 % 3d) * 0.35d)), (Lib.Sin(a_132) * 1.6d));
_ = J.M(bl_117, N.add, ref S[452], b_131);
} } }
_ = J.M(crown_116, N.add, ref S[453], bl_117);
am_119 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 9093184d)));
Val apples_120 = Lib.Array_from(J.O(L22, 8d), J.F2((_15, __133, k_134) => { double a_135 = (J.N(k_134) * 0.8d);
Val m2_136 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.2d, 8d, 6d), am_119);
_ = J.M(J.Get(m2_136, N.position, ref S[454]), N.set, ref S[455], (Lib.Cos(a_135) * 1.5d), ((-0.4d) + ((J.N(k_134) % 2d) * 0.3d)), (Lib.Sin(a_135) * 1.5d));
_ = J.M(crown_116, N.add, ref S[456], m2_136);
return m2_136;
}));
Val B_121 = J.M(J.Get(p_108, N.prop, ref S[457]), N.clone, ref S[458]);
Val bk_122 = lv_42((Val)new Three.Group(), "year");
_ = J.M(J.Get(bk_122, N.position, ref S[459]), N.copy, ref S[460], B_121);
Val wk_123 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 10517056d, true)));
Val bm_124 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.6d, 0.45d, 0.5d, 10d, 1d, true), wk_123);
_ = J.Set(J.Get(bm_124, N.material, ref S[462]), N.side, ref S[463], Three.DoubleSide);
_ = J.Set(J.Get(bm_124, N.position, ref S[465]), N.y, ref S[466], 0.25d);
_ = J.M(bk_122, N.add, ref S[467], bm_124);
Val bf_125 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(0.45d, 10d), wk_123);
_ = J.Set(J.Get(bf_125, N.rotation, ref S[469]), N.x, ref S[470], ((-Math.PI) / 2d));
_ = J.Set(J.Get(bf_125, N.position, ref S[472]), N.y, ref S[473], 0.05d);
_ = J.M(bk_122, N.add, ref S[474], bf_125);
Val heap_126 = (Val)new Three.Group();
_ = J.Set(J.Get(heap_126, N.position, ref S[476]), N.y, ref S[477], 0.35d);
_ = J.M(bk_122, N.add, ref S[478], heap_126);
{ double k_137 = 0d;
for (; (k_137 < 7d); k_137++) { { double a_138 = (k_137 * 0.9d);
Val m2_139 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.2d, 8d, 6d), (Val)new Three.MeshLambertMaterial(J.O(L3, 14168106d)));
_ = J.M(J.Get(m2_139, N.position, ref S[479]), N.set, ref S[480], (Lib.Cos(a_138) * 0.25d), (((k_137 > 4d) ? 1d : 0d) * 0.2d), (Lib.Sin(a_138) * 0.25d));
_ = J.M(heap_126, N.add, ref S[481], m2_139);
} } }
_ = J.Set(heap_126, N.visible, ref S[482], false);
_ = J.Set(self, N.orch, ref S[483], J.O(L23, T_111, crown_116, leaf_114, bl_117, apples_120, am_119, heap_126, B_121, 0d, (-1d)));
_ = J.M(J.Get(J.Get(G_36, N.year, ref S[484]), N.onSeason, ref S[485]), N.push, ref S[486], J.F1((_16, sea_140) => J.M(self, N.orchard, ref S[487], sea_140)));
}
{ Val p_141 = default(Val);
Val m_142 = default(Val);
Val sd_143 = default(Val);
Val straw_145 = default(Val);
p_141 = J.Get(J.Get(self, N.people, ref S[488]), N.hollis, ref S[489]);
m_142 = J.Get(J.Get(J.Get(G_36, N.voyage, ref S[490]), N.moors, ref S[491]), N.tind, ref S[492]);
sd_143 = J.M((Val)new Three.Vector3((-J.Zn(J.Get(m_142, N.dir, ref S[493]), ref S[494])), 0d, J.X(J.Get(m_142, N.dir, ref S[495]), ref S[496])), N.multiplyScalar, ref S[497], J.Get(J.Get(p_141, N.d, ref S[498]), N.side, ref S[499]));
Val F_144 = J.Get(J.Get(G_36, N.state, ref S[500]), N.folk, ref S[501]);
_ = J.Set(F_144, N.hives, ref S[503], (J.T(out Val t45, J.Get(F_144, N.hives, ref S[502])) ? t45 : J.A(0d, 0d, 0d)));
straw_145 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 13148240d, true)));
_ = J.Set(self, N.hives, ref S[541], J.M(J.A(J.A(6d, (-9d)), J.A(11d, (-3d)), J.A(5d, 2d)), N.map, ref S[504], J.F2((_17, p17_0, i_148) => { Val a_146 = J.At(p17_0, 0d);
Val b_147 = J.At(p17_0, 1d);
Val h_149 = J.M(J.M(J.M(J.Get(p_141, N.pos, ref S[505]), N.clone, ref S[506]), N.addScaledVector, ref S[507], sd_143, a_146), N.addScaledVector, ref S[508], J.Get(m_142, N.dir, ref S[509]), b_147);
_ = J.Set(h_149, N.y, ref S[513], M_world.groundAt_143(J.Xn(h_149, ref S[510]), J.Zn(h_149, ref S[511]), (J.Yn(h_149, ref S[512]) + 6d)));
Val g_150 = lv_42((Val)new Three.Group(), "tind");
_ = J.M(J.Get(g_150, N.position, ref S[514]), N.copy, ref S[515], h_149);
Val stump_151 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.55d, 0.65d, 0.9d, 7d), wood_41);
_ = J.Set(J.Get(stump_151, N.position, ref S[517]), N.y, ref S[518], 0.45d);
_ = J.M(g_150, N.add, ref S[519], stump_151);
{ double k_154 = 0d;
for (; (k_154 < 5d); k_154++) { { Val ring_155 = (Val)new Three.Mesh((Val)new Three.TorusGeometry((0.75d - (k_154 * 0.13d)), 0.17d, 5d, 12d), straw_145);
_ = J.Set(J.Get(ring_155, N.rotation, ref S[521]), N.x, ref S[522], (Math.PI / 2d));
_ = J.Set(J.Get(ring_155, N.position, ref S[524]), N.y, ref S[525], (1.05d + (k_154 * 0.25d)));
_ = J.M(g_150, N.add, ref S[526], ring_155);
} } }
Val door_152 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(0.16d, 8d), (Val)new Three.MeshBasicMaterial(J.O(L3, 1708552d)));
_ = J.M(J.Get(door_152, N.position, ref S[527]), N.set, ref S[528], 0d, 1.05d, 0.8d);
_ = J.M(g_150, N.add, ref S[529], door_152);
Val glow_153 = M_fx.glowSprite_24((Val)(16765024d), 0.01d, 0.8d);
_ = J.Set(J.Get(glow_153, N.position, ref S[531]), N.y, ref S[532], 1.4d);
_ = J.M(g_150, N.add, ref S[533], glow_153);
_ = J.M(M_world.colliders_153, N.push, ref S[534], J.O(L10, J.X(h_149, ref S[535]), J.Z(h_149, ref S[536]), 0.8d, (J.Yn(h_149, ref S[537]) + 2.2d)));
return J.O(L24, i_148, J.M(J.M(h_149, N.clone, ref S[538]), N.setY, ref S[539], (J.Yn(h_149, ref S[540]) + 1.3d)), g_150, glow_153);
})));
}
{ Val P0_156 = default(Val);
Val perp_158 = default(Val);
Val pot_159 = default(Val);
Val leaf_160 = default(Val);
Val thornM_161 = default(Val);
P0_156 = J.Get(J.Get(J.Get(self, N.people, ref S[542]), N.tamsin, ref S[543]), N.prop, ref S[544]);
Val side_157 = J.M(J.M(J.M(J.M(P0_156, N.clone, ref S[545]), N.sub, ref S[546], J.Get(J.Get(J.Get(self, N.people, ref S[547]), N.tamsin, ref S[548]), N.pos, ref S[549])), N.setY, ref S[550], 0d), N.normalize, ref S[551]);
perp_158 = (Val)new Three.Vector3((-J.Zn(side_157, ref S[552])), 0d, J.X(side_157, ref S[553]));
pot_159 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 11558970d, true)));
leaf_160 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 5943360d, true)));
thornM_161 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 4860474d, true)));
_ = J.Set(self, N.pots, ref S[595], J.M(J.A((-1d), 0d, 1d), N.map, ref S[554], J.F1((_18, k_162) => { Val p_163 = J.M(J.M(P0_156, N.clone, ref S[555]), N.addScaledVector, ref S[556], perp_158, (J.N(k_162) * 1.8d));
_ = J.Set(p_163, N.y, ref S[560], M_world.groundAt_143(J.Xn(p_163, ref S[557]), J.Zn(p_163, ref S[558]), (J.Yn(p_163, ref S[559]) + 4d)));
Val g_164 = lv_42((Val)new Three.Group(), "bloom");
_ = J.M(J.Get(g_164, N.position, ref S[561]), N.copy, ref S[562], p_163);
Val m_165 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.45d, 0.32d, 0.6d, 8d), pot_159);
_ = J.Set(J.Get(m_165, N.position, ref S[564]), N.y, ref S[565], 0.3d);
_ = J.M(g_164, N.add, ref S[566], m_165);
Val sprout_166 = (Val)new Three.Group();
_ = J.Set(J.Get(sprout_166, N.position, ref S[568]), N.y, ref S[569], 0.6d);
_ = J.M(g_164, N.add, ref S[570], sprout_166);
Val st_167 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.05d, 0.07d, 1d, 5d), leaf_160);
_ = J.Set(J.Get(st_167, N.position, ref S[572]), N.y, ref S[573], 0.5d);
_ = J.M(sprout_166, N.add, ref S[574], st_167);
{ double i_169 = 0d;
for (; (i_169 < 3d); i_169++) { { Val l_170 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.28d, 6d, 4d), leaf_160);
_ = J.M(J.Get(l_170, N.scale, ref S[575]), N.set, ref S[576], 1d, 0.3d, 0.6d);
_ = J.M(J.Get(l_170, N.position, ref S[577]), N.set, ref S[578], (Lib.Cos((i_169 * 2.1d)) * 0.25d), (0.4d + (i_169 * 0.25d)), (Lib.Sin((i_169 * 2.1d)) * 0.25d));
_ = J.M(sprout_166, N.add, ref S[579], l_170);
} } }
_ = J.M(J.Get(sprout_166, N.scale, ref S[580]), N.setScalar, ref S[581], 0.15d);
Val thorns_168 = Val.Null;
if (J.Eq(k_162, (Val)(0d))) { _ = (thorns_168 = (Val)new Three.Group());
{ double i_171 = 0d;
for (; (i_171 < 6d); i_171++) { { Val t_172 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.1d, 0.9d, 4d), thornM_161);
_ = J.M(J.Get(t_172, N.position, ref S[582]), N.set, ref S[583], (Lib.Cos(i_171) * 0.3d), 0.9d, (Lib.Sin(i_171) * 0.3d));
_ = J.M(J.Get(t_172, N.rotation, ref S[584]), N.set, ref S[585], (Lib.Sin(i_171) * 0.5d), 0d, (Lib.Cos(i_171) * 0.5d));
_ = J.M(thorns_168, N.add, ref S[586], t_172);
} } }
_ = J.M(g_164, N.add, ref S[587], thorns_168);
}
_ = J.M(M_world.colliders_153, N.push, ref S[588], J.O(L10, J.X(p_163, ref S[589]), J.Z(p_163, ref S[590]), 0.45d, (J.Yn(p_163, ref S[591]) + 0.6d)));
return J.O(L25, J.M(J.M(p_163, N.clone, ref S[592]), N.setY, ref S[593], (J.Yn(p_163, ref S[594]) + 0.6d)), sprout_166, thorns_168, false, 0d);
})));
}
{ Val P0_173 = default(Val);
Val rod_174 = default(Val);
P0_173 = J.Get(J.Get(J.Get(self, N.people, ref S[596]), N.luma, ref S[597]), N.prop, ref S[598]);
rod_174 = (Val)new Three.MeshLambertMaterial(J.O(L3, 5921392d));
_ = J.Set(self, N.mlamps, ref S[627], J.M(J.A(0d, 1d, 2d), N.map, ref S[599], J.F1((_19, i_175) => { double a_176 = ((J.N(i_175) / 3d) * 6.283d);
Val p_177 = J.M(J.M(P0_173, N.clone, ref S[600]), N.add, ref S[601], (Val)new Three.Vector3((Lib.Cos(a_176) * 3.2d), 0d, (Lib.Sin(a_176) * 3.2d)));
_ = J.Set(p_177, N.y, ref S[605], M_world.groundAt_143(J.Xn(p_177, ref S[602]), J.Zn(p_177, ref S[603]), (J.Yn(p_177, ref S[604]) + 4d)));
Val g_178 = lv_42((Val)new Three.Group(), "moon");
_ = J.M(J.Get(g_178, N.position, ref S[606]), N.copy, ref S[607], p_177);
Val pole_179 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.07d, 0.09d, 2d, 6d), rod_174);
_ = J.Set(J.Get(pole_179, N.position, ref S[609]), N.y, ref S[610], 1d);
_ = J.M(g_178, N.add, ref S[611], pole_179);
Val bulb_180 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.3d), (Val)new Three.MeshBasicMaterial(J.O(L3, 3816016d)));
_ = J.Set(J.Get(bulb_180, N.position, ref S[613]), N.y, ref S[614], 2.2d);
_ = J.M(g_178, N.add, ref S[615], bulb_180);
Val glow_181 = M_fx.glowSprite_24((Val)(13162751d), 0.01d, 0.8d);
_ = J.Set(J.Get(glow_181, N.position, ref S[617]), N.y, ref S[618], 2.2d);
_ = J.M(g_178, N.add, ref S[619], glow_181);
_ = J.M(M_world.colliders_153, N.push, ref S[620], J.O(L10, J.X(p_177, ref S[621]), J.Z(p_177, ref S[622]), 0.2d, (J.Yn(p_177, ref S[623]) + 2d)));
return J.O(L26, J.M(J.M(p_177, N.clone, ref S[624]), N.setY, ref S[625], (J.Yn(p_177, ref S[626]) + 2.2d)), bulb_180, glow_181, 0d);
})));
}
{ Val P0_182 = default(Val);
Val sand_183 = default(Val);
Val wood2_184 = default(Val);
P0_182 = J.Get(J.Get(J.Get(self, N.people, ref S[628]), N.sef, ref S[629]), N.prop, ref S[630]);
sand_183 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 14727288d, true)));
wood2_184 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 8015920d, true)));
_ = J.Set(self, N.drifts, ref S[648], J.M(J.A(0d, 1d, 2d), N.map, ref S[631], J.F1((_20, i_185) => { double a_186 = ((J.N(i_185) * 2.1d) + 0.4d);
Val p_187 = J.M(J.M(P0_182, N.clone, ref S[632]), N.add, ref S[633], (Val)new Three.Vector3((Lib.Cos(a_186) * 3.4d), 0d, (Lib.Sin(a_186) * 3.4d)));
_ = J.Set(p_187, N.y, ref S[637], M_world.groundAt_143(J.Xn(p_187, ref S[634]), J.Zn(p_187, ref S[635]), (J.Yn(p_187, ref S[636]) + 4d)));
Val g_188 = lv_42((Val)new Three.Group(), "dune");
_ = J.M(J.Get(g_188, N.position, ref S[638]), N.copy, ref S[639], p_187);
Val chest_189 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1d, 0.7d, 0.7d), wood2_184);
_ = J.Set(J.Get(chest_189, N.position, ref S[641]), N.y, ref S[642], 0.35d);
_ = J.M(g_188, N.add, ref S[643], chest_189);
Val heap_190 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(1.4d, 10d, 6d, 0d, 6.283d, 0d, 1.5d), sand_183);
_ = J.Set(J.Get(heap_190, N.scale, ref S[645]), N.y, ref S[646], 0.8d);
_ = J.M(g_188, N.add, ref S[647], heap_190);
return J.O(L27, p_187, heap_190, 0d);
})));
}
{ Val P0_191 = default(Val);
Val box_192 = default(Val);
Val sprout_193 = default(Val);
P0_191 = J.Get(J.Get(J.Get(self, N.people, ref S[649]), N.corra, ref S[650]), N.prop, ref S[651]);
box_192 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 6967360d, true)));
sprout_193 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 5943370d, true)));
_ = J.Set(self, N.planters, ref S[694], J.M(J.A(0d, 1d, 2d), N.map, ref S[652], J.F1((_21, i_194) => { double a_195 = ((J.N(i_194) * 2.1d) + 1d);
Val p_196 = J.M(J.M(P0_191, N.clone, ref S[653]), N.add, ref S[654], (Val)new Three.Vector3((Lib.Cos(a_195) * 4.5d), 0d, (Lib.Sin(a_195) * 4.5d)));
_ = J.Set(p_196, N.y, ref S[658], M_world.groundAt_143(J.Xn(p_196, ref S[655]), J.Zn(p_196, ref S[656]), (J.Yn(P0_191, ref S[657]) + 4d)));
if (!(J.Yn(p_196, ref S[661]) > (J.Yn(P0_191, ref S[662]) - 3d))) { _ = J.Set(p_196, N.x, ref S[666], (J.Xn(P0_191, ref S[663]) + ((J.Xn(M_world.STORM_45, ref S[664]) - J.Xn(P0_191, ref S[665])) * 0.24d)));
_ = J.Set(p_196, N.z, ref S[670], (J.Zn(P0_191, ref S[667]) + ((J.Zn(M_world.STORM_45, ref S[668]) - J.Zn(P0_191, ref S[669])) * 0.24d)));
_ = J.Set(p_196, N.y, ref S[674], M_world.groundAt_143(J.Xn(p_196, ref S[671]), J.Zn(p_196, ref S[672]), (J.Yn(P0_191, ref S[673]) + 6d)));
}
Val g_197 = lv_42((Val)new Three.Group(), "storm");
_ = J.M(J.Get(g_197, N.position, ref S[675]), N.copy, ref S[676], p_196);
Val b_198 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.6d, 0.6d, 1d), box_192);
_ = J.Set(J.Get(b_198, N.position, ref S[678]), N.y, ref S[679], 0.3d);
_ = J.M(g_197, N.add, ref S[680], b_198);
Val sp_199 = (Val)new Three.Group();
_ = J.Set(J.Get(sp_199, N.position, ref S[682]), N.y, ref S[683], 0.6d);
_ = J.M(g_197, N.add, ref S[684], sp_199);
{ double k_200 = 0d;
for (; (k_200 < 4d); k_200++) { { Val l_201 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.18d, 0.9d, 5d), sprout_193);
_ = J.M(J.Get(l_201, N.position, ref S[685]), N.set, ref S[686], ((k_200 - 1.5d) * 0.35d), 0.4d, 0d);
_ = J.M(sp_199, N.add, ref S[687], l_201);
} } }
_ = J.M(J.Get(sp_199, N.scale, ref S[688]), N.setScalar, ref S[689], 0.15d);
_ = J.M(M_world.colliders_153, N.push, ref S[690], J.O(L10, J.X(p_196, ref S[691]), J.Z(p_196, ref S[692]), 0.8d, (J.Yn(p_196, ref S[693]) + 0.6d)));
return J.O(L28, p_196, sp_199, false);
})));
}
{ Val P0_202 = default(Val);
P0_202 = J.Get(J.Get(J.Get(self, N.people, ref S[695]), N.iris, ref S[696]), N.prop, ref S[697]);
_ = J.Set(self, N.irises, ref S[726], J.M(J.A(0d, 1d, 2d), N.map, ref S[698], J.F1((_22, i_203) => { double a_204 = ((J.N(i_203) * 2.1d) + 0.6d);
Val p_205 = J.M(J.M(P0_202, N.clone, ref S[699]), N.add, ref S[700], (Val)new Three.Vector3((Lib.Cos(a_204) * 3d), 0d, (Lib.Sin(a_204) * 3d)));
_ = J.Set(p_205, N.y, ref S[704], M_world.groundAt_143(J.Xn(p_205, ref S[701]), J.Zn(p_205, ref S[702]), (J.Yn(p_205, ref S[703]) + 4d)));
Val g_206 = lv_42((Val)new Three.Group(), "prism");
_ = J.M(J.Get(g_206, N.position, ref S[705]), N.copy, ref S[706], p_205);
Val base_207 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.45d, 0.55d, 0.5d, 6d), stone_40);
_ = J.Set(J.Get(base_207, N.position, ref S[708]), N.y, ref S[709], 0.25d);
_ = J.M(g_206, N.add, ref S[710], base_207);
Val mat_208 = (Val)new Three.MeshLambertMaterial(J.O(L29, J.Get(IRIS_COL_18, N.none, ref S[711]), 1050648d, true));
Val gem_209 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.55d, 0d), mat_208);
_ = J.Set(J.Get(gem_209, N.position, ref S[713]), N.y, ref S[714], 1.2d);
_ = J.Set(J.Get(gem_209, N.scale, ref S[716]), N.y, ref S[717], 1.6d);
_ = J.M(g_206, N.add, ref S[718], gem_209);
_ = J.M(M_world.colliders_153, N.push, ref S[719], J.O(L10, J.X(p_205, ref S[720]), J.Z(p_205, ref S[721]), 0.5d, (J.Yn(p_205, ref S[722]) + 0.5d)));
return J.O(L30, J.M(J.M(p_205, N.clone, ref S[723]), N.setY, ref S[724], (J.Yn(p_205, ref S[725]) + 1.2d)), gem_209, mat_208, "none");
})));
}
{ Val bronze_213 = default(Val);
Val P0_210 = J.Get(J.Get(J.Get(self, N.people, ref S[727]), N.wynn, ref S[728]), N.prop, ref S[729]);
Val C_211 = M_world.P_146((Val)("echo"), 0d, 0d, 0d);
Val toC_212 = J.M(J.M(J.M(J.M(C_211, N.clone, ref S[730]), N.sub, ref S[731], P0_210), N.setY, ref S[732], 0d), N.normalize, ref S[733]);
bronze_213 = (Val)new Three.MeshLambertMaterial(J.O(L29, 11569738d, 1708038d, true));
Val bell_214(Val p_216) { _ = J.Set(p_216, N.y, ref S[737], M_world.groundAt_143(J.Xn(p_216, ref S[734]), J.Zn(p_216, ref S[735]), (J.Yn(p_216, ref S[736]) + 6d)));
Val g_217 = lv_42((Val)new Three.Group(), "echo");
_ = J.M(J.Get(g_217, N.position, ref S[738]), N.copy, ref S[739], p_216);
{ Arr t63 = (kept96 ??= J.It(J.A((-1d), 1d))); for (int it63 = 0; it63 < t63.n; it63++) { Val sd_220 = t63.a[it63];
{ Val post_221 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.3d, 3.2d, 0.3d), wood_41);
_ = J.M(J.Get(post_221, N.position, ref S[740]), N.set, ref S[741], (J.N(sd_220) * 1.1d), 1.6d, 0d);
_ = J.M(g_217, N.add, ref S[742], post_221);
} } }
Val beam_218 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.6d, 0.3d, 0.4d), wood_41);
_ = J.Set(J.Get(beam_218, N.position, ref S[744]), N.y, ref S[745], 3.2d);
_ = J.M(g_217, N.add, ref S[746], beam_218);
Val b_219 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.35d, 0.8d, 1.1d, 12d, 1d, true), bronze_213);
_ = J.Set(J.Get(b_219, N.position, ref S[748]), N.y, ref S[749], 2.4d);
_ = J.M(g_217, N.add, ref S[750], b_219);
_ = J.M(M_world.colliders_153, N.push, ref S[751], J.O(L10, J.X(p_216, ref S[752]), J.Z(p_216, ref S[753]), 1.2d, (J.Yn(p_216, ref S[754]) + 3.3d)));
return J.O(L31, p_216, J.M(J.M(p_216, N.clone, ref S[755]), N.setY, ref S[756], (J.Yn(p_216, ref S[757]) + 2.4d)), b_219, 0d, 0d);
}
_ = J.Set(self, N.bells, ref S[762], J.A(bell_214(J.M(J.M(P0_210, N.clone, ref S[758]), N.addScaledVector, ref S[759], toC_212, 3d)), bell_214(J.M(J.M(P0_210, N.clone, ref S[760]), N.addScaledVector, ref S[761], toC_212, 40d))));
Val sp_215 = J.M(J.M(J.M(P0_210, N.clone, ref S[763]), N.addScaledVector, ref S[764], toC_212, (-2.5d)), N.add, ref S[765], J.M((Val)new Three.Vector3((-J.Zn(toC_212, ref S[766])), 0d, J.X(toC_212, ref S[767])), N.multiplyScalar, ref S[768], 2.5d));
_ = J.Set(sp_215, N.y, ref S[772], M_world.groundAt_143(J.Xn(sp_215, ref S[769]), J.Zn(sp_215, ref S[770]), (J.Yn(sp_215, ref S[771]) + 6d)));
_ = J.M(J.Get(J.Get(self, N.G, ref S[773]), N.echo, ref S[774]), N.addStone, ref S[775], sp_215);
}
{ Val P0_222 = default(Val);
P0_222 = J.Get(J.Get(J.Get(self, N.people, ref S[776]), N.fennel, ref S[777]), N.prop, ref S[778]);
Val wk_223 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 10517066d, true)));
Val g_224 = lv_42((Val)new Three.Group(), "cap");
_ = J.M(J.Get(g_224, N.position, ref S[779]), N.copy, ref S[780], P0_222);
Val bk_225 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.8d, 0.6d, 0.8d, 10d, 1d, true), wk_223);
_ = J.Set(J.Get(bk_225, N.position, ref S[782]), N.y, ref S[783], 0.4d);
_ = J.M(g_224, N.add, ref S[784], bk_225);
_ = J.M(M_world.colliders_153, N.push, ref S[785], J.O(L10, J.X(P0_222, ref S[786]), J.Z(P0_222, ref S[787]), 0.8d, (J.Yn(P0_222, ref S[788]) + 0.8d)));
_ = J.Set(self, N.basket, ref S[789], P0_222);
_ = J.Set(self, N.fcaps, ref S[800], J.M(J.A(0d, 1d, 2d), N.map, ref S[790], J.F1((_24, i_226) => { double a_227 = ((J.N(i_226) * 2.094d) + 0.5d);
Val p_228 = J.M(J.M(P0_222, N.clone, ref S[791]), N.add, ref S[792], (Val)new Three.Vector3((Lib.Cos(a_227) * 4.2d), 0d, (Lib.Sin(a_227) * 4.2d)));
_ = J.Set(p_228, N.y, ref S[796], M_world.groundAt_143(J.Xn(p_228, ref S[793]), J.Zn(p_228, ref S[794]), (J.Yn(p_228, ref S[795]) + 4d)));
return J.M(J.Get(J.Get(self, N.G, ref S[797]), N.cap, ref S[798]), N.addShroom, ref S[799], p_228, 1d);
})));
}
{ Val P0_229 = default(Val);
Val post_230 = default(Val);
Val S_231 = default(Val);
P0_229 = J.Get(J.Get(J.Get(self, N.people, ref S[801]), N.coral, ref S[802]), N.prop, ref S[803]);
post_230 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 6982286d, true)));
S_231 = J.Get(J.Get(J.Get(self, N.G, ref S[804]), N.state, ref S[805]), N.folk, ref S[806]);
_ = J.Set(S_231, N.chimes, ref S[808], (J.T(out Val t67, J.Get(S_231, N.chimes, ref S[807])) ? t67 : J.A(0d, 0d, 0d)));
_ = J.Set(self, N.chimes, ref S[846], J.M(J.A(0d, 1d, 2d), N.map, ref S[809], J.F1((_25, i_232) => { double a_233 = ((J.N(i_232) * 2.094d) + 0.3d);
Val c_234 = J.M(J.M(P0_229, N.clone, ref S[810]), N.add, ref S[811], (Val)new Three.Vector3((Lib.Cos(a_233) * 5.5d), 0d, (Lib.Sin(a_233) * 5.5d)));
_ = J.Set(c_234, N.y, ref S[815], M_world.groundAt_143(J.Xn(c_234, ref S[812]), J.Zn(c_234, ref S[813]), (J.Yn(c_234, ref S[814]) + 4d)));
Val g_235 = lv_42((Val)new Three.Group(), "bub");
_ = J.M(J.Get(g_235, N.position, ref S[816]), N.copy, ref S[817], c_234);
Val p_236 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.14d, 0.18d, 7.4d, 6d), post_230);
_ = J.Set(J.Get(p_236, N.position, ref S[819]), N.y, ref S[820], 3.7d);
_ = J.M(g_235, N.add, ref S[821], p_236);
_ = J.M(M_world.colliders_153, N.push, ref S[822], J.O(L10, J.X(c_234, ref S[823]), J.Z(c_234, ref S[824]), 0.3d, (J.Yn(c_234, ref S[825]) + 7.4d)));
Val bell_237 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.6d, 1.1d, 10d, 1d, true), (Val)new Three.MeshLambertMaterial(J.O(L32, (J.T(J.GetK(J.Get(S_231, N.chimes, ref S[826]), i_232)) ? 10152191d : 9080984d), (J.T(J.GetK(J.Get(S_231, N.chimes, ref S[827]), i_232)) ? 2779776d : 0d), Three.DoubleSide)));
_ = J.Set(J.Get(bell_237, N.position, ref S[829]), N.y, ref S[830], 6.3d);
_ = J.M(g_235, N.add, ref S[831], bell_237);
Val at_238 = J.M(J.M(c_234, N.clone, ref S[832]), N.setY, ref S[833], (J.Yn(c_234, ref S[834]) + 6.3d));
Val wp_239 = J.M(J.M(c_234, N.clone, ref S[835]), N.add, ref S[836], (Val)new Three.Vector3((Lib.Cos(a_233) * 4.2d), 0d, (Lib.Sin(a_233) * 4.2d)));
_ = J.Set(wp_239, N.y, ref S[840], M_world.groundAt_143(J.Xn(wp_239, ref S[837]), J.Zn(wp_239, ref S[838]), (J.Yn(wp_239, ref S[839]) + 4d)));
return J.O(L33, i_232, at_238, bell_237, J.M(J.Get(J.Get(self, N.G, ref S[841]), N.bub, ref S[842]), N.addWell, ref S[843], wp_239, ((J.Yn(at_238, ref S[844]) - J.Yn(wp_239, ref S[845])) - 1.8d)));
})));
}
{ Val T_240 = J.Get(J.Get(self, N.G, ref S[847]), N.tee, ref S[848]);
Val P0_241 = J.Get(J.Get(J.Get(self, N.people, ref S[849]), N.quill, ref S[850]), N.prop, ref S[851]);
Val side_242 = J.M(J.M(J.M(J.M(P0_241, N.clone, ref S[852]), N.sub, ref S[853], J.Get(J.Get(J.Get(self, N.people, ref S[854]), N.quill, ref S[855]), N.pos, ref S[856])), N.setY, ref S[857], 0d), N.normalize, ref S[858]);
Val along_243 = (Val)new Three.Vector3((-J.Zn(side_242, ref S[859])), 0d, J.X(side_242, ref S[860]));
_ = J.Set(self, N.qsc, ref S[865], J.M(T_240, N.addScale, ref S[861], J.M(T_240, N.pivotOver, ref S[862], J.M(J.M(P0_241, N.clone, ref S[863]), N.addScaledVector, ref S[864], side_242, 2.5d)), along_243, J.O(L34, J.A(4d, 0d))));
_ = J.Set(self, N.qT, ref S[866], 0d);
Val sack_244 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.85d, 10d, 8d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 14734512d, true))));
_ = J.M(J.Get(sack_244, N.scale, ref S[867]), N.set, ref S[868], 1d, 1.15d, 1d);
_ = J.Set(J.Get(sack_244, N.position, ref S[870]), N.y, ref S[871], 0.85d);
_ = J.M(J.Get(J.At(J.Get(J.Get(self, N.qsc, ref S[872]), N.pans, ref S[873]), 0d), N.g, ref S[874]), N.add, ref S[875], sack_244);
}
{ Val B_247 = default(Val);
Val dir_248 = default(Val);
Val sd_249 = default(Val);
Val L_251 = default(Val);
Val pinM_252 = default(Val);
Val bandM_253 = default(Val);
Val Rl_245 = J.Get(J.Get(self, N.G, ref S[876]), N.roll, ref S[877]);
Val A_246 = M_world.P_146((Val)("roll"), 20d, 26d, 0d);
B_247 = M_world.P_146((Val)("roll"), 30d, 16d, 0d);
dir_248 = J.M(J.M(J.M(J.M(B_247, N.clone, ref S[878]), N.sub, ref S[879], A_246), N.setY, ref S[880], 0d), N.normalize, ref S[881]);
sd_249 = (Val)new Three.Vector3((-J.Zn(dir_248, ref S[882])), 0d, J.X(dir_248, ref S[883]));
double len_250 = Lib.Hypot((J.Xn(B_247, ref S[884]) - J.Xn(A_246, ref S[885])), (J.Zn(B_247, ref S[886]) - J.Zn(A_246, ref S[887])));
_ = J.Set(A_246, N.y, ref S[891], M_world.groundAt_143(J.Xn(A_246, ref S[888]), J.Zn(A_246, ref S[889]), (J.Yn(A_246, ref S[890]) + 6d)));
_ = J.Set(B_247, N.y, ref S[895], M_world.groundAt_143(J.Xn(B_247, ref S[892]), J.Zn(B_247, ref S[893]), (J.Yn(B_247, ref S[894]) + 6d)));
L_251 = J.Set(self, N.lane, ref S[897], J.O(L35, J.M(Rl_245, N.addBoulder, ref S[896], A_246, J.O(L36, true)), J.A(), dir_248, 0d, B_247));
{ Arr t71 = (kept97 ??= J.It(J.A((-1d), 1d))); for (int it71 = 0; it71 < t71.n; it71++) { Val e_254 = t71.a[it71];
{ { double k_255 = 0d;
for (; (k_255 < 8d); k_255++) { { Val q_256 = J.M(J.M(J.M(A_246, N.clone, ref S[898]), N.addScaledVector, ref S[899], dir_248, (((k_255 + 0.5d) * len_250) / 8d)), N.addScaledVector, ref S[900], sd_249, (J.N(e_254) * 2.4d));
_ = J.Set(q_256, N.y, ref S[904], M_world.groundAt_143(J.Xn(q_256, ref S[901]), J.Zn(q_256, ref S[902]), (J.Yn(q_256, ref S[903]) + 4d)));
Val r_257 = lv_42((Val)new Three.Mesh((Val)new Three.BoxGeometry(0.25d, 0.25d, ((len_250 / 8d) + 0.05d)), wood_41), "roll");
_ = J.M(J.M(J.Get(r_257, N.position, ref S[905]), N.copy, ref S[906], q_256), N.setY, ref S[907], (J.Yn(q_256, ref S[908]) + 0.12d));
_ = J.Set(J.Get(r_257, N.rotation, ref S[912]), N.y, ref S[913], Lib.Atan2(J.Xn(dir_248, ref S[910]), J.Zn(dir_248, ref S[911])));
} } }
} } }
pinM_252 = (Val)new Three.MeshLambertMaterial(J.O(L3, 15789280d));
bandM_253 = (Val)new Three.MeshLambertMaterial(J.O(L3, 12599344d));
_ = J.M(J.A(J.A(0d), J.A((-0.6d), 0.6d), J.A((-1.2d), 0d, 1.2d)), N.forEach, ref S[914], J.F2((_26, row_258, ri_259) => J.M(row_258, N.forEach, ref S[915], J.F1((_27, o_260) => { Val h_261 = J.M(J.M(J.M(B_247, N.clone, ref S[916]), N.addScaledVector, ref S[917], dir_248, (J.N(ri_259) * 1d)), N.addScaledVector, ref S[918], sd_249, o_260);
_ = J.Set(h_261, N.y, ref S[922], M_world.groundAt_143(J.Xn(h_261, ref S[919]), J.Zn(h_261, ref S[920]), (J.Yn(h_261, ref S[921]) + 4d)));
Val g_262 = lv_42((Val)new Three.Group(), "roll");
_ = J.M(J.Get(g_262, N.position, ref S[923]), N.copy, ref S[924], h_261);
Val body_263 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.16d, 0.26d, 1.2d, 8d), pinM_252);
_ = J.Set(J.Get(body_263, N.position, ref S[926]), N.y, ref S[927], 0.6d);
_ = J.M(g_262, N.add, ref S[928], body_263);
Val band_264 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.19d, 0.2d, 0.14d, 8d), bandM_253);
_ = J.Set(J.Get(band_264, N.position, ref S[930]), N.y, ref S[931], 0.95d);
_ = J.M(g_262, N.add, ref S[932], band_264);
_ = J.M(J.Get(L_251, N.pins, ref S[933]), N.push, ref S[934], J.O(L37, g_262, h_261, true, (Val)new Three.Vector3(), 0d));
return default(Val);
}))));
_ = J.Set(self, N.laneT, ref S[935], 0d);
}
_ = J.Set(self, N.moth, ref S[936], Val.Null);
_ = J.Set(self, N.mothT, ref S[937], 40d);
return default(Val);
}
public static Val Folk_20_knockPin(Val self, Val q_265, Val v_266) { _ = J.Set(q_265, N.up, ref S[938], false);
_ = J.Set(q_265, N.t, ref S[939], 0d);
_ = J.M(J.Get(q_265, N.vel, ref S[940]), N.set, ref S[941], ((J.Xn(v_266, ref S[942]) * 0.7d) + ((Lib.Random() - 0.5d) * 3d)), (3d + (Lib.Random() * 2d)), ((J.Zn(v_266, ref S[943]) * 0.7d) + ((Lib.Random() - 0.5d) * 3d)));
_ = M_audio.sfx_20((Val)("clang"), 1d);
return default(Val);
}
public static Val Folk_20_updateLane(Val self, Val dt_267) { Val L_268 = J.Get(self, N.lane, ref S[944]);
Val b_269 = J.Get(L_268, N.b, ref S[945]);
Val G_270 = J.Get(self, N.G, ref S[946]);
double sp_271 = Lib.Hypot(J.Xn(J.Get(b_269, N.vel, ref S[947]), ref S[948]), J.Zn(J.Get(b_269, N.vel, ref S[949]), ref S[950]));
{ Arr t75 = J.It(J.Get(L_268, N.pins, ref S[951])); for (int it75 = 0; it75 < t75.n; it75++) { Val q_273 = t75.a[it75];
{ if (J.T(J.Get(q_273, N.up, ref S[952]))) { if ((((sp_271 > 1d) && !J.Eq(J.Get(b_269, N.state, ref S[953]), (Val)("gone"))) && (Lib.Hypot((J.Xn(J.Get(b_269, N.pos, ref S[962]), ref S[963]) - J.Xn(J.Get(q_273, N.home, ref S[964]), ref S[965])), (J.Zn(J.Get(b_269, N.pos, ref S[966]), ref S[967]) - J.Zn(J.Get(q_273, N.home, ref S[968]), ref S[969]))) < (1.5d + 0.4d)))) { _ = J.M(self, N.knockPin, ref S[970], q_273, J.Get(b_269, N.vel, ref S[971]));
}
continue;
}
_ = J.Set(q_273, N.t, ref S[973], J.Add(J.Get(q_273, N.t, ref S[972]), dt_267));
if ((J.N(J.Get(q_273, N.t, ref S[975])) < 0.6d)) { { Arr t76 = J.It(J.Get(L_268, N.pins, ref S[976])); for (int it76 = 0; it76 < t76.n; it76++) { Val o_275 = t76.a[it76];
{ if ((J.T(J.Get(o_275, N.up, ref S[977])) && (Lib.Hypot((J.Xn(J.Get(o_275, N.home, ref S[988]), ref S[989]) - J.Xn(J.Get(J.Get(q_273, N.g, ref S[990]), N.position, ref S[991]), ref S[992])), (J.Zn(J.Get(o_275, N.home, ref S[993]), ref S[994]) - J.Zn(J.Get(J.Get(q_273, N.g, ref S[995]), N.position, ref S[996]), ref S[997]))) < 1.15d))) { _ = J.M(self, N.knockPin, ref S[998], o_275, J.Get(q_273, N.vel, ref S[999]));
}
} } }
}
double gy_274 = M_world.groundAt_143(J.Xn(J.Get(J.Get(q_273, N.g, ref S[1000]), N.position, ref S[1001]), ref S[1002]), J.Zn(J.Get(J.Get(q_273, N.g, ref S[1003]), N.position, ref S[1004]), ref S[1005]), (J.Yn(J.Get(J.Get(q_273, N.g, ref S[1006]), N.position, ref S[1007]), ref S[1008]) + 1d));
_ = J.Set(J.Tmp(out Val t77, J.Get(q_273, N.vel, ref S[1009])), N.y, ref S[1011], (J.Yn(t77, ref S[1010]) - (20d * J.N(dt_267))));
_ = J.M(J.Get(J.Get(q_273, N.g, ref S[1012]), N.position, ref S[1013]), N.addScaledVector, ref S[1014], J.Get(q_273, N.vel, ref S[1015]), dt_267);
if ((J.Yn(J.Get(J.Get(q_273, N.g, ref S[1019]), N.position, ref S[1020]), ref S[1021]) < gy_274)) { _ = J.Set(J.Get(J.Get(q_273, N.g, ref S[1024]), N.position, ref S[1025]), N.y, ref S[1026], gy_274);
_ = J.M(J.Get(q_273, N.vel, ref S[1027]), N.multiplyScalar, ref S[1028], 0.5d);
_ = J.Set(J.Get(q_273, N.vel, ref S[1030]), N.y, ref S[1031], 0d);
}
_ = J.Set(J.Get(J.Get(q_273, N.g, ref S[1037]), N.rotation, ref S[1038]), N.x, ref S[1039], Lib.Min((Math.PI / 2d), (J.Xn(J.Get(J.Get(q_273, N.g, ref S[1034]), N.rotation, ref S[1035]), ref S[1036]) + (J.N(dt_267) * 8d))));
_ = J.Set(J.Tmp(out Val t81, J.Get(J.Get(q_273, N.g, ref S[1040]), N.rotation, ref S[1041])), N.y, ref S[1045], (J.Yn(t81, ref S[1042]) + (J.N(J.M(J.Get(q_273, N.vel, ref S[1043]), N.length, ref S[1044])) * J.N(dt_267))));
} } }
double down_272 = J.Len(J.M(J.Get(L_268, N.pins, ref S[1046]), N.filter, ref S[1047], J.F1((_30, q_276) => (Val)(!J.T(J.Get(q_276, N.up, ref S[1048]))))));
if (!J.T(down_272)) { return default(Val);
}
if ((down_272 == J.Len(J.Get(L_268, N.pins, ref S[1049])))) { if (!J.T(J.M(self, N.done, ref S[1050], "tobin"))) { _ = J.Set(J.Get(J.Get(J.Get(G_270, N.state, ref S[1054]), N.folk, ref S[1055]), N.talked, ref S[1056]), N.tobin, ref S[1057], 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(L_268, N.end, ref S[1058]), N.clone, ref S[1059]), N.setY, ref S[1060], (J.Yn(J.Get(L_268, N.end, ref S[1061]), ref S[1062]) + 1.5d)), J.O(L38, 70d, 16771232d, 8d, 1.2d, 0.5d, 3d));
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = J.M(J.Get(G_270, N.ui, ref S[1063]), N.banner, ref S[1064], "all six", "A strike!", "Tell Tobin");
_ = J.M(self, N.finish, ref S[1065], "tobin");
}
return default(Val);
}
if ((J.Eq(J.Get(b_269, N.state, ref S[1066]), (Val)("gone")) || (sp_271 < 0.1d))) { if ((J.N(J.Set(self, N.laneT, ref S[1070], J.Add(J.Get(self, N.laneT, ref S[1069]), dt_267))) > 2.5d)) { _ = J.Set(self, N.laneT, ref S[1071], 0d);
{ Arr t83 = J.It(J.Get(L_268, N.pins, ref S[1072])); for (int it83 = 0; it83 < t83.n; it83++) { Val q_277 = t83.a[it83];
{ _ = J.Set(q_277, N.up, ref S[1073], true);
_ = J.M(J.Get(J.Get(q_277, N.g, ref S[1074]), N.position, ref S[1075]), N.copy, ref S[1076], J.Get(q_277, N.home, ref S[1077]));
_ = J.M(J.Get(J.Get(q_277, N.g, ref S[1078]), N.rotation, ref S[1079]), N.set, ref S[1080], 0d, 0d, 0d);
} } }
if (!J.Eq(J.Get(b_269, N.state, ref S[1081]), (Val)("gone"))) { _ = J.M(J.Get(G_270, N.roll, ref S[1082]), N.respawn, ref S[1083], b_269);
}
_ = J.M(G_270, N.hintOnce, ref S[1084], "tobin-reset", "The pins stand back up. You need to get all six in one go.", 5d);
}
} else { _ = J.Set(self, N.laneT, ref S[1085], 0d);
}
return default(Val);
}
public static Val Folk_20_irisSet(Val self, Val c_278, Val k_279) { Val G_280 = J.Get(self, N.G, ref S[1086]);
if ((J.T(J.M(self, N.done, ref S[1087], "iris")) || J.Eq(J.Get(c_278, N.kind, ref S[1088]), k_279))) { return default(Val);
}
_ = J.Set(c_278, N.kind, ref S[1089], k_279);
_ = J.M(J.Get(J.Get(c_278, N.mat, ref S[1090]), N.color, ref S[1091]), N.setHex, ref S[1092], J.GetK(IRIS_COL_18, k_279));
_ = J.M(J.Get(J.Get(c_278, N.mat, ref S[1093]), N.emissive, ref S[1094]), N.setHex, ref S[1095], J.M(J.M((Val)new Three.Color(J.GetK(IRIS_COL_18, k_279)), N.multiplyScalar, ref S[1096], 0.35d), N.getHex, ref S[1097]));
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.Get(c_278, N.p, ref S[1098]), J.O(L7, 20d, J.GetK(IRIS_COL_18, k_279), 4d, 0.5d, 0.4d));
Val ks_281 = Lib.New_Set(J.M(J.Get(self, N.irises, ref S[1099]), N.map, ref S[1100], J.F1((_32, x_282) => J.Get(x_282, N.kind, ref S[1101]))));
if ((!J.T(J.M(ks_281, N.has, ref S[1102], "none")) && J.Eq(J.Get(ks_281, N.size, ref S[1103]), (Val)(3d)))) { _ = J.Set(J.Get(J.Get(J.Get(G_280, N.state, ref S[1107]), N.folk, ref S[1108]), N.talked, ref S[1109]), N.iris, ref S[1110], 1d);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = J.M(self, N.finish, ref S[1111], "iris");
} else if ((J.N(J.Get(ks_281, N.size, ref S[1117])) < (J.Len(J.M(J.Get(self, N.irises, ref S[1118]), N.filter, ref S[1119], J.F1((_34, x_283) => (Val)(!J.Eq(J.Get(x_283, N.kind, ref S[1120]), (Val)("none")))))) + (J.T(J.M(ks_281, N.has, ref S[1121], "none")) ? 1d : 0d)))) { _ = J.M(G_280, N.hintOnce, ref S[1122], "iris-same", "Two of the crystals are the same colour. Iris wants three different ones.", 5d);
}

return default(Val);
}
public static Val Folk_20_orchard(Val self, Val sea_284) { Val O_285 = J.Get(self, N.orch, ref S[1123]);
Val G_286 = J.Get(self, N.G, ref S[1124]);
if (((!J.T(O_285) || J.T(J.M(self, N.done, ref S[1125], "aldo"))) || (J.N(J.Get(O_285, N.fall, ref S[1127])) >= 0d))) { return default(Val);
}
Val want_287 = J.GetK(J.A("spring", "summer", "autumn"), J.Get(O_285, N.n, ref S[1128]));
if (J.Eq(sea_284, want_287)) { _ = (J.N(J.Set(O_285, N.n, ref S[1130], J.N(J.Get(O_285, N.n, ref S[1129])) + 1d)) - 1d);
if ((J.N(J.M(J.Get(J.Get(G_286, N.player, ref S[1135]), N.pos, ref S[1136]), N.distanceTo, ref S[1137], J.Get(O_285, N.T, ref S[1138]))) < 40d)) { _ = J.M(J.Get(G_286, N.ui, ref S[1139]), N.hint, ref S[1140], J.GetK(J.A("", "The apple tree blossoms.", "Little green apples!", "The apples blush red, and fall."), J.Get(O_285, N.n, ref S[1141])), 4d);
}
if (J.Eq(J.Get(O_285, N.n, ref S[1142]), (Val)(3d))) { _ = J.Set(O_285, N.fall, ref S[1143], 0d);
}
} else { Val was_288 = J.Get(O_285, N.n, ref S[1144]);
_ = J.Set(O_285, N.n, ref S[1145], (J.Eq(sea_284, (Val)("spring")) ? 1d : 0d));
if ((J.Gt(was_288, J.Get(O_285, N.n, ref S[1147])) && (J.N(J.M(J.Get(J.Get(G_286, N.player, ref S[1152]), N.pos, ref S[1153]), N.distanceTo, ref S[1154], J.Get(O_285, N.T, ref S[1155]))) < 40d))) { _ = J.M(G_286, N.hintOnce, ref S[1156], "aldo-again", "That's the wrong season, so the tree starts again. It needs spring, then summer, then autumn.", 6d);
}
}
return default(Val);
}
public static Val Folk_20_openLily(Val self, Val l_289, Val quiet_290) { _ = J.Set(l_289, N.open, ref S[1157], true);
_ = J.Set(J.Get(l_289, N.bud, ref S[1159]), N.visible, ref S[1160], false);
_ = J.Set(J.Get(l_289, N.fl, ref S[1162]), N.visible, ref S[1163], true);
_ = J.Set(J.Get(J.Get(l_289, N.st, ref S[1166]), N.rotation, ref S[1167]), N.z, ref S[1168], 0d);
if (!J.T(quiet_290)) { _ = M_audio.sfx_20((Val)("tide"), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.Get(l_289, N.p, ref S[1169]), J.O(L38, 30d, 15261951d, 4d, 0.7d, 0.4d, 2d));
}
return default(Val);
}
public static Val Folk_20_angry(Val self, Val h_291) { Val G_292 = J.Get(self, N.G, ref S[1170]);
Val F_293 = J.Get(J.Get(G_292, N.state, ref S[1171]), N.folk, ref S[1172]);
_ = J.SetK(J.Get(F_293, N.hives, ref S[1175]), J.Get(h_291, N.i, ref S[1174]), 0d);
_ = M_audio.sfx_20((Val)("hit"), 1d);
_ = M_fx.burst_22(J.M(J.Get(h_291, N.pos, ref S[1176]), N.clone, ref S[1177]), J.O(L7, 40d, 16764992d, 7d, 0.8d, 0.3d));
if ((J.N(J.M(J.Get(J.Get(G_292, N.player, ref S[1182]), N.pos, ref S[1183]), N.distanceTo, ref S[1184], J.Get(h_291, N.pos, ref S[1185]))) < 7d)) { _ = J.M(J.Get(G_292, N.player, ref S[1186]), N.hurt, ref S[1187], J.M(J.Get(h_291, N.pos, ref S[1188]), N.clone, ref S[1189]), G_292);
}
_ = J.M(J.Get(G_292, N.ui, ref S[1190]), N.hint, ref S[1191], "You set the hive on fire, and now the bees are furious! Burn the grass nearby and let the wind carry the smoke over.", 6d);
return default(Val);
}
public static Val Folk_20_hivesTick(Val self, Val dt_294) { Val G_295 = J.Get(self, N.G, ref S[1192]);
Val F_296 = J.Get(J.Get(G_295, N.state, ref S[1193]), N.folk, ref S[1194]);
{ Arr t89 = J.It(J.Get(self, N.hives, ref S[1195])); for (int it89 = 0; it89 < t89.n; it89++) { Val h_297 = t89.a[it89];
{ Val on_298 = (J.T(out Val t90, J.GetK(J.Get(F_296, N.hives, ref S[1196]), J.Get(h_297, N.i, ref S[1197]))) ? t90 : J.M(self, N.done, ref S[1198], "hollis"));
_ = J.M(J.Get(J.Get(h_297, N.glow, ref S[1199]), N.scale, ref S[1200]), N.setScalar, ref S[1201], (J.T(on_298) ? (1.6d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(G_295, N.time, ref S[1202])) * 3d)), J.Get(h_297, N.i, ref S[1203])))) * 0.3d)) : 0.01d));
if ((!J.T(on_298) && (Lib.Random() < (J.N(dt_294) * 14d)))) { _ = M_fx.spawn_19(J.M(v3f_16, N.set, ref S[1204], (J.Xn(J.Get(h_297, N.pos, ref S[1205]), ref S[1206]) + ((Lib.Random() - 0.5d) * 2.4d)), (J.Yn(J.Get(h_297, N.pos, ref S[1207]), ref S[1208]) + (Lib.Random() * 1.6d)), (J.Zn(J.Get(h_297, N.pos, ref S[1209]), ref S[1210]) + ((Lib.Random() - 0.5d) * 2.4d))), J.O(L5, ((Lib.Random() - 0.5d) * 6d), ((Lib.Random() - 0.5d) * 3d), ((Lib.Random() - 0.5d) * 6d)), J.O(L6, 16764992d, 0.4d, 0.16d));
}
if (((J.T(on_298) || J.T(J.M(self, N.done, ref S[1211], "hollis"))) || !J.T((J.NN(out Val t91, J.Get(G_295, N.tind, ref S[1212])) ? J.M(t91, N.smokes, ref S[1213], J.Get(h_297, N.pos, ref S[1214]), 9d) : default(Val))))) { continue;
}
_ = J.SetK(J.Get(F_296, N.hives, ref S[1217]), J.Get(h_297, N.i, ref S[1216]), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.M(J.Get(h_297, N.pos, ref S[1218]), N.clone, ref S[1219]), J.O(L38, 30d, 14207144d, 3d, 1.2d, 0.7d, 2d));
double n_299 = J.Len(J.M(J.Get(F_296, N.hives, ref S[1220]), N.filter, ref S[1221], Lib.g_Boolean));
if ((n_299 < 3d)) { _ = J.M(J.Get(G_295, N.ui, ref S[1222]), N.hint, ref S[1223], string.Concat("The smoke drifts over a hive and the bees go quiet. ", J.S(n_299), " of 3."), 4d);
} else { _ = J.Set(J.Get(J.Get(J.Get(G_295, N.state, ref S[1227]), N.folk, ref S[1228]), N.talked, ref S[1229]), N.hollis, ref S[1230], 1d);
_ = J.M(self, N.finish, ref S[1231], "hollis");
}
_ = J.M(G_295, N.save, ref S[1232]);
} } }
return default(Val);
}
public static Val Folk_20_restore(Val self) { Val F_300 = J.Get(J.Get(J.Get(self, N.G, ref S[1233]), N.state, ref S[1234]), N.folk, ref S[1235]);
if ((J.T(J.M(self, N.done, ref S[1236], "aldo")) && J.T(J.Get(self, N.orch, ref S[1237])))) { _ = J.Set(J.Get(self, N.orch, ref S[1239]), N.n, ref S[1240], 3d);
_ = J.Set(J.Get(self, N.orch, ref S[1242]), N.fall, ref S[1243], 9d);
}
if (J.T(J.M(self, N.done, ref S[1244], "wenna"))) { _ = J.M(J.Get(self, N.lilies, ref S[1245]), N.forEach, ref S[1246], J.F1((_40, l_301) => J.M(self, N.openLily, ref S[1247], l_301, true)));
}
if (J.T(J.M(self, N.done, ref S[1248], "brannoch"))) { _ = J.M(J.Get(self, N.slabs, ref S[1249]), N.forEach, ref S[1250], J.F1((_41, m_302) => J.Set(m_302, N.visible, ref S[1251], false)));
}
if (J.T(J.M(self, N.done, ref S[1252], "sef"))) { _ = J.M(J.Get(self, N.drifts, ref S[1253]), N.forEach, ref S[1254], J.F1((_42, d_303) => { _ = J.Set(d_303, N.n, ref S[1255], 3d);
_ = J.Set(J.Get(d_303, N.heap, ref S[1257]), N.visible, ref S[1258], false);
return default(Val);
}));
}
if (J.T(J.M(self, N.done, ref S[1259], "corra"))) { _ = J.M(J.Get(self, N.planters, ref S[1260]), N.forEach, ref S[1261], J.F1((_43, q_304) => { _ = J.Set(q_304, N.grown, ref S[1262], true);
_ = J.M(J.Get(J.Get(q_304, N.sp, ref S[1263]), N.scale, ref S[1264]), N.setScalar, ref S[1265], 1d);
return default(Val);
}));
}
if (J.T(J.M(self, N.done, ref S[1266], "iris"))) { _ = J.M(J.Get(self, N.irises, ref S[1267]), N.forEach, ref S[1268], J.F2((_44, c_305, i_306) => { Val k_307 = J.GetK(J.A("fire", "water", "wind"), i_306);
_ = J.Set(c_305, N.kind, ref S[1269], k_307);
_ = J.M(J.Get(J.Get(c_305, N.mat, ref S[1270]), N.color, ref S[1271]), N.setHex, ref S[1272], J.GetK(IRIS_COL_18, k_307));
return default(Val);
}));
}
return default(Val);
}
public static Val Folk_20_done(Val self, Val id_308) { return (Val)(!!J.T(J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[1273]), N.state, ref S[1274]), N.solved, ref S[1275]), string.Concat("m-", J.S(J.Get(J.GetK(FOLK_17, id_308), N.world, ref S[1276])), "-folk-", J.S(id_308)))));
}
public static Val Folk_20_finish(Val self, Val id_309) { Val p_310 = default(Val);
Val G_311 = default(Val);
if (J.T(J.GetK((J.T(out Val t97, J.Get(self, N.fin, ref S[1277])) ? t97 : (Val)J.Set(self, N.fin, ref S[1278], (Val)J.O0())), id_309))) { return default(Val);
}
_ = J.SetK(J.Get(self, N.fin, ref S[1280]), id_309, 1d);
p_310 = J.GetK(J.Get(self, N.people, ref S[1281]), id_309);
G_311 = J.Get(self, N.G, ref S[1282]);
_ = J.M(J.Get(G_311, N.ui, ref S[1283]), N.say, ref S[1284], J.Get(J.Get(p_310, N.d, ref S[1285]), N.name, ref S[1286]), J.Get(J.Get(p_310, N.d, ref S[1287]), N.thanks, ref S[1288]), J.F0((_47) => J.M(J.Get(G_311, N.missions, ref S[1289]), N.win, ref S[1290], J.Get(J.Get(p_310, N.d, ref S[1291]), N.world, ref S[1292]), ("folk-" + J.S(id_309)), J.M(J.M(J.Get(p_310, N.pos, ref S[1293]), N.clone, ref S[1294]), N.setY, ref S[1295], (J.Yn(J.Get(p_310, N.pos, ref S[1296]), ref S[1297]) + 0.6d)))));
return default(Val);
}
public static Val Folk_20_interact(Val self, Val pl_312) { Val G_313 = default(Val);
G_313 = J.Get(self, N.G, ref S[1298]);
{ Arr t99 = J.It(Lib.Object_values(J.Get(self, N.people, ref S[1299]))); for (int it99 = 0; it99 < t99.n; it99++) { Val p_314 = t99.a[it99];
{ Val F_315 = default(Val);
if ((!J.Eq(J.Get(G_313, N.level, ref S[1300]), J.Get(J.Get(p_314, N.d, ref S[1301]), N.world, ref S[1302])) || (J.N(J.M(J.Get(p_314, N.pos, ref S[1305]), N.distanceTo, ref S[1306], pl_312)) > 3.2d))) { continue;
}
F_315 = J.Get(J.Get(G_313, N.state, ref S[1307]), N.folk, ref S[1308]);
return J.O(L39, string.Concat("<span class=\"btn x\">X</span> Talk to ", J.S(J.At(J.M(J.Get(J.Get(p_314, N.d, ref S[1309]), N.name, ref S[1310]), N.split, ref S[1311], ","), 0d))), J.F0((_49) => { if (J.T(J.M(self, N.done, ref S[1312], J.Get(p_314, N.id, ref S[1313])))) { return J.M(J.Get(G_313, N.ui, ref S[1314]), N.say, ref S[1315], J.Get(J.Get(p_314, N.d, ref S[1316]), N.name, ref S[1317]), J.A(J.M(J.Get(G_313, N.story, ref S[1318]), N.folk, ref S[1319], J.Get(p_314, N.id, ref S[1320]))));
}
if ((J.Eq(J.Get(p_314, N.id, ref S[1321]), (Val)("brannoch")) && J.T(J.M(J.Get(self, N.slabs, ref S[1322]), N.every, ref S[1323], J.F1((_50, m_316) => (Val)(!J.T(J.Get(m_316, N.visible, ref S[1324])))))))) { return J.M(self, N.finish, ref S[1325], "brannoch");
}
if ((J.Eq(J.Get(p_314, N.id, ref S[1326]), (Val)("marrow")) && J.T(J.M(J.Get(F_315, N.bottles, ref S[1327]), N.every, ref S[1328], J.F1((_51, b_317) => b_317))))) { return J.M(self, N.finish, ref S[1329], "marrow");
}
_ = J.SetK(J.Get(F_315, N.talked, ref S[1332]), J.Get(p_314, N.id, ref S[1331]), 1d);
_ = J.M(G_313, N.save, ref S[1333]);
_ = J.M(J.Get(G_313, N.ui, ref S[1334]), N.say, ref S[1335], J.Get(J.Get(p_314, N.d, ref S[1336]), N.name, ref S[1337]), J.Get(J.Get(p_314, N.d, ref S[1338]), N.hello, ref S[1339]));
return default(Val);
}));
} } }
return Val.Null;
}
public static Val Folk_20_fireAt(Val self, Val pos_318, Val r_319) { Val G_320 = J.Get(self, N.G, ref S[1340]);
bool hit_321 = false;
if (((J.Eq(J.Get(G_320, N.level, ref S[1341]), (Val)("cinder")) && !J.T(J.M(self, N.done, ref S[1342], "ferro"))) && (J.N(J.M(J.Get(J.Get(self, N.kiln, ref S[1346]), N.top, ref S[1347]), N.distanceTo, ref S[1348], pos_318)) < J.N(J.Add(r_319, (Val)(1.8d)))))) { _ = J.Set(J.Get(self, N.kiln, ref S[1350]), N.hot, ref S[1351], 6d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = (hit_321 = true);
}
if (((J.Eq(J.Get(G_320, N.level, ref S[1352]), (Val)("tind")) && J.T(J.Get(self, N.hives, ref S[1353]))) && !J.T(J.M(self, N.done, ref S[1354], "hollis")))) { { Arr t102 = J.It(J.Get(self, N.hives, ref S[1355])); for (int it102 = 0; it102 < t102.n; it102++) { Val h_322 = t102.a[it102];
{ if ((J.N(J.M(J.Get(h_322, N.pos, ref S[1358]), N.distanceTo, ref S[1359], pos_318)) < J.N(J.Add(r_319, (Val)(1.4d))))) { _ = J.M(self, N.angry, ref S[1360], h_322);
_ = (hit_321 = true);
}
} } }
}
if (J.Eq(J.Get(G_320, N.level, ref S[1361]), (Val)("bloom"))) { { Arr t103 = J.It(J.Get(self, N.pots, ref S[1362])); for (int it103 = 0; it103 < t103.n; it103++) { Val pt_323 = t103.a[it103];
{ if ((J.T((J.NN(out Val t104, J.Get(pt_323, N.thorns, ref S[1363])) ? J.Get(t104, N.visible, ref S[1364]) : default(Val))) && (J.N(J.M(J.Get(pt_323, N.p, ref S[1367]), N.distanceTo, ref S[1368], pos_318)) < J.N(J.Add(r_319, (Val)(1.4d)))))) { _ = J.Set(J.Get(pt_323, N.thorns, ref S[1370]), N.visible, ref S[1371], false);
_ = M_audio.sfx_20((Val)("burn"), 1d);
_ = M_fx.burst_22(J.Get(pt_323, N.p, ref S[1372]), J.O(L38, 24d, 16740384d, 4d, 0.6d, 0.4d, 2d));
_ = (hit_321 = true);
}
} } }
}
if ((J.Eq(J.Get(G_320, N.level, ref S[1373]), (Val)("moon")) && !J.T(J.M(self, N.done, ref S[1374], "luma")))) { { Arr t106 = J.It(J.Get(self, N.mlamps, ref S[1375])); for (int it106 = 0; it106 < t106.n; it106++) { Val l_324 = t106.a[it106];
{ if (((J.N(J.Get(l_324, N.t, ref S[1377])) <= 0d) && (J.N(J.M(J.Get(l_324, N.top, ref S[1380]), N.distanceTo, ref S[1381], pos_318)) < J.N(J.Add(r_319, (Val)(1.2d)))))) { _ = J.Set(l_324, N.t, ref S[1382], 7d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = (hit_321 = true);
if (J.T(J.M(J.Get(self, N.mlamps, ref S[1383]), N.every, ref S[1384], J.F1((_53, x_325) => (Val)((J.N(J.Get(x_325, N.t, ref S[1386])) > 0d)))))) { _ = J.Set(J.Get(J.Get(J.Get(G_320, N.state, ref S[1390]), N.folk, ref S[1391]), N.talked, ref S[1392]), N.luma, ref S[1393], 1d);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(J.Get(self, N.people, ref S[1394]), N.luma, ref S[1395]), N.prop, ref S[1396]), N.clone, ref S[1397]), N.setY, ref S[1398], (J.Yn(J.Get(J.Get(J.Get(self, N.people, ref S[1399]), N.luma, ref S[1400]), N.prop, ref S[1401]), ref S[1402]) + 2d)), J.O(L7, 80d, 13162751d, 8d, 1.2d, 0.5d));
_ = J.M(self, N.finish, ref S[1403], "luma");
}
}
} } }
}
if ((J.Eq(J.Get(G_320, N.level, ref S[1404]), (Val)("rime")) && (J.N(J.M(J.Get(J.Get(self, N.hut, ref S[1408]), N.door, ref S[1409]), N.distanceTo, ref S[1410], pos_318)) < J.N(J.Add(r_319, (Val)(2d)))))) { Val m_326 = J.M(J.Get(self, N.slabs, ref S[1411]), N.find, ref S[1412], J.F1((_54, x_327) => J.Get(x_327, N.visible, ref S[1413])));
if (J.T(m_326)) { _ = J.Set(m_326, N.visible, ref S[1414], false);
_ = M_audio.sfx_20((Val)("ice"), 1d);
_ = M_fx.burst_22(J.Get(J.Get(self, N.hut, ref S[1415]), N.door, ref S[1416]), J.O(L38, 24d, 12577023d, 4d, 0.6d, 0.4d, 2d));
_ = (hit_321 = true);
if (J.T(J.M(J.Get(self, N.slabs, ref S[1417]), N.every, ref S[1418], J.F1((_55, x_328) => (Val)(!J.T(J.Get(x_328, N.visible, ref S[1419]))))))) { _ = J.M(J.Get(G_320, N.ui, ref S[1420]), N.hint, ref S[1421], "The door is free. Brannoch is waiting.", 4d);
}
}
}
if (J.Eq(J.Get(G_320, N.level, ref S[1422]), (Val)("prism"))) { { Arr t108 = J.It(J.Get(self, N.irises, ref S[1423])); for (int it108 = 0; it108 < t108.n; it108++) { Val c_329 = t108.a[it108];
{ if ((J.N(J.M(J.Get(c_329, N.p, ref S[1426]), N.distanceTo, ref S[1427], pos_318)) < J.N(J.Add(r_319, (Val)(1.2d))))) { _ = J.M(self, N.irisSet, ref S[1428], c_329, "fire");
_ = (hit_321 = true);
}
} } }
}
{ Arr t109 = J.It(J.A(J.Get(self, N.moth, ref S[1429]))); for (int it109 = 0; it109 < t109.n; it109++) { Val m_330 = t109.a[it109];
{ if (((J.T(m_330) && !J.T(J.Get(m_330, N.dead, ref S[1430]))) && (J.N(J.M(J.Get(m_330, N.pos, ref S[1433]), N.distanceTo, ref S[1434], pos_318)) < J.N(J.Add(r_319, (Val)(1.4d)))))) { _ = J.M(m_330, N.pop, ref S[1435]);
_ = (hit_321 = true);
}
} } }
return (Val)(hit_321);
}
public static Val Folk_20_waterAt(Val self, Val pos_331, Val r_332) { Val G_333 = J.Get(self, N.G, ref S[1436]);
bool hit_334 = false;
if ((J.Eq(J.Get(G_333, N.level, ref S[1437]), (Val)("cinder")) && (J.N(J.M(J.Get(J.Get(self, N.kiln, ref S[1441]), N.top, ref S[1442]), N.distanceTo, ref S[1443], pos_331)) < J.N(J.Add(r_332, (Val)(2d)))))) { _ = (hit_334 = true);
if (((J.N(J.Get(J.Get(self, N.kiln, ref S[1446]), N.hot, ref S[1447])) > 0d) && !J.T(J.M(self, N.done, ref S[1448], "ferro")))) { _ = J.Set(J.Get(self, N.kiln, ref S[1450]), N.hot, ref S[1451], 0d);
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.Get(J.Get(self, N.kiln, ref S[1452]), N.top, ref S[1453]), J.O(L38, 40d, 12578815d, 5d, 0.8d, 0.5d, 3d));
_ = J.Set(J.Get(J.Get(J.Get(G_333, N.state, ref S[1457]), N.folk, ref S[1458]), N.talked, ref S[1459]), N.ferro, ref S[1460], 1d);
_ = J.M(self, N.finish, ref S[1461], "ferro");
}
}
if ((J.Eq(J.Get(G_333, N.level, ref S[1462]), (Val)("bloom")) && !J.T(J.M(self, N.done, ref S[1463], "tamsin")))) { { Arr t112 = J.It(J.Get(self, N.pots, ref S[1464])); for (int it112 = 0; it112 < t112.n; it112++) { Val pt_335 = t112.a[it112];
{ if (((!J.T(J.Get(pt_335, N.grown, ref S[1465])) && !J.T((J.NN(out Val t113, J.Get(pt_335, N.thorns, ref S[1466])) ? J.Get(t113, N.visible, ref S[1467]) : default(Val)))) && (J.N(J.M(J.Get(pt_335, N.p, ref S[1470]), N.distanceTo, ref S[1471], pos_331)) < J.N(J.Add(r_332, (Val)(1.4d)))))) { _ = J.Set(pt_335, N.grown, ref S[1472], true);
_ = M_audio.sfx_20((Val)("tide"), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = (hit_334 = true);
if (J.T(J.M(J.Get(self, N.pots, ref S[1473]), N.every, ref S[1474], J.F1((_57, x_336) => J.Get(x_336, N.grown, ref S[1475]))))) { _ = J.Set(J.Get(J.Get(J.Get(G_333, N.state, ref S[1479]), N.folk, ref S[1480]), N.talked, ref S[1481]), N.tamsin, ref S[1482], 1d);
_ = J.M(self, N.finish, ref S[1483], "tamsin");
}
}
} } }
}
if (J.Eq(J.Get(G_333, N.level, ref S[1484]), (Val)("prism"))) { { Arr t115 = J.It(J.Get(self, N.irises, ref S[1485])); for (int it115 = 0; it115 < t115.n; it115++) { Val c_337 = t115.a[it115];
{ if ((J.N(J.M(J.Get(c_337, N.p, ref S[1488]), N.distanceTo, ref S[1489], pos_331)) < J.N(J.Add(r_332, (Val)(1.2d))))) { _ = J.M(self, N.irisSet, ref S[1490], c_337, "water");
_ = (hit_334 = true);
}
} } }
}
if ((J.Eq(J.Get(G_333, N.level, ref S[1491]), (Val)("ring")) && !J.T(J.M(self, N.done, ref S[1492], "wenna")))) { Val best_338 = Val.Null;
Val bd_339 = J.Add(r_332, (Val)(1d));
{ Arr t116 = J.It(J.Get(self, N.lilies, ref S[1493])); for (int it116 = 0; it116 < t116.n; it116++) { Val l_340 = t116.a[it116];
{ double d_341 = J.N(J.M(J.Get(l_340, N.p, ref S[1494]), N.distanceTo, ref S[1495], pos_331));
if ((!J.T(J.Get(l_340, N.open, ref S[1496])) && (d_341 < J.N(bd_339)))) { _ = (bd_339 = (Val)(d_341));
_ = (best_338 = l_340);
}
} } }
if (J.T(best_338)) { _ = J.M(self, N.openLily, ref S[1497], best_338);
_ = (hit_334 = true);
if (J.T(J.M(J.Get(self, N.lilies, ref S[1498]), N.every, ref S[1499], J.F1((_58, l_342) => J.Get(l_342, N.open, ref S[1500]))))) { _ = J.Set(J.Get(J.Get(J.Get(G_333, N.state, ref S[1504]), N.folk, ref S[1505]), N.talked, ref S[1506]), N.wenna, ref S[1507], 1d);
_ = J.M(self, N.finish, ref S[1508], "wenna");
} else { _ = J.M(G_333, N.hintOnce, ref S[1509], "wenna-one", "One moon-lily's open. Keep going!", 5d);
}
}
}
if (((J.T(J.Get(self, N.moth, ref S[1510])) && !J.T(J.Get(J.Get(self, N.moth, ref S[1511]), N.dead, ref S[1512]))) && (J.N(J.M(J.Get(J.Get(self, N.moth, ref S[1516]), N.pos, ref S[1517]), N.distanceTo, ref S[1518], pos_331)) < J.N(J.Add(r_332, (Val)(1.4d)))))) { _ = J.M(J.Get(self, N.moth, ref S[1519]), N.pop, ref S[1520]);
_ = (hit_334 = true);
}
return (Val)(hit_334);
}
public static Val Folk_20_gust(Val self, Val pl_343, Val f_344) { Val G_345 = J.Get(self, N.G, ref S[1521]);
Val b_346 = J.Get(self, N.box, ref S[1522]);
if (((J.Eq(J.Get(G_345, N.level, ref S[1523]), (Val)("clock")) && !J.T(J.M(self, N.done, ref S[1524], "pell"))) && (J.N(J.M(J.Get(b_346, N.pos, ref S[1528]), N.distanceTo, ref S[1529], J.Get(pl_343, N.pos, ref S[1530]))) < 10d))) { _ = (J.N(J.Set(b_346, N.winds, ref S[1532], J.Gn(b_346, N.winds, ref S[1531]) + 1d)) - 1d);
_ = J.Set(b_346, N.t, ref S[1533], 4d);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
if ((J.Gn(b_346, N.winds, ref S[1535]) >= 3d)) { _ = J.Set(b_346, N.play, ref S[1536], 6d);
_ = J.Set(b_346, N.winds, ref S[1537], 0d);
_ = J.Set(J.Get(J.Get(J.Get(G_345, N.state, ref S[1541]), N.folk, ref S[1542]), N.talked, ref S[1543]), N.pell, ref S[1544], 1d);
_ = J.M(J.A(0d, 4d, 7d, 12d, 7d, 4d, 0d), N.forEach, ref S[1545], J.F2((_60, n_348, i_349) => Lib.setTimeout(J.F0((_61) => M_audio.sfx_20((Val)("twinkle"), 1d)), (J.N(i_349) * 180d))));
_ = J.M(self, N.finish, ref S[1546], "pell");
} else { _ = J.M(J.Get(G_345, N.ui, ref S[1547]), N.hint, ref S[1548], string.Concat("The spring tightens &nbsp;", J.S(J.Get(b_346, N.winds, ref S[1549])), " / 3"), 2d);
}
}
if ((J.Eq(J.Get(G_345, N.level, ref S[1550]), (Val)("dune")) && !J.T(J.M(self, N.done, ref S[1551], "sef")))) { { Arr t119 = J.It(J.Get(self, N.drifts, ref S[1552])); for (int it119 = 0; it119 < t119.n; it119++) { Val d_350 = t119.a[it119];
{ if ((J.N(J.Get(d_350, N.n, ref S[1554])) >= 3d)) { continue;
}
double dx_351 = (J.Xn(J.Get(d_350, N.p, ref S[1555]), ref S[1556]) - J.Xn(J.Get(pl_343, N.pos, ref S[1557]), ref S[1558]));
double dz_352 = (J.Zn(J.Get(d_350, N.p, ref S[1559]), ref S[1560]) - J.Zn(J.Get(pl_343, N.pos, ref S[1561]), ref S[1562]));
double dd_353 = (J.T(out double t120, Lib.Hypot(dx_351, dz_352)) ? t120 : 1d);
if (((dd_353 < 9d) && ((((dx_351 * J.Xn(f_344, ref S[1565])) + (dz_352 * J.Zn(f_344, ref S[1566]))) / dd_353) > 0.6d))) { _ = (J.N(J.Set(d_350, N.n, ref S[1568], J.N(J.Get(d_350, N.n, ref S[1567])) + 1d)) - 1d);
_ = J.M(J.Get(J.Get(d_350, N.heap, ref S[1569]), N.scale, ref S[1570]), N.setScalar, ref S[1571], (1d - (J.N(J.Get(d_350, N.n, ref S[1572])) / 3d)));
_ = J.Set(J.Tmp(out Val t121, J.Get(J.Get(d_350, N.heap, ref S[1573]), N.scale, ref S[1574])), N.y, ref S[1576], (J.Yn(t121, ref S[1575]) * 0.8d));
_ = J.Set(J.Get(d_350, N.heap, ref S[1580]), N.visible, ref S[1581], (J.N(J.Get(d_350, N.n, ref S[1579])) < 3d));
_ = M_audio.sfx_20((Val)("gust"), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(d_350, N.p, ref S[1582]), N.clone, ref S[1583]), N.setY, ref S[1584], (J.Yn(J.Get(d_350, N.p, ref S[1585]), ref S[1586]) + 1d)), J.O(L38, 30d, 14729344d, 5d, 0.8d, 0.5d, 1d));
_ = J.Set(J.Get(J.Get(J.Get(G_345, N.state, ref S[1590]), N.folk, ref S[1591]), N.talked, ref S[1592]), N.sef, ref S[1593], 1d);
if (J.T(J.M(J.Get(self, N.drifts, ref S[1594]), N.every, ref S[1595], J.F1((_62, x_354) => (Val)((J.N(J.Get(x_354, N.n, ref S[1597])) >= 3d)))))) { _ = J.M(self, N.finish, ref S[1598], "sef");
}
break;
}
} } }
}
if ((J.Eq(J.Get(G_345, N.level, ref S[1599]), (Val)("echo")) && !J.T(J.M(self, N.done, ref S[1600], "wynn")))) { { Arr t124 = J.It(J.Get(self, N.bells, ref S[1601])); for (int it124 = 0; it124 < t124.n; it124++) { Val b_355 = t124.a[it124];
{ double dx_356 = (J.Xn(J.Get(b_355, N.p, ref S[1602]), ref S[1603]) - J.Xn(J.Get(pl_343, N.pos, ref S[1604]), ref S[1605]));
double dz_357 = (J.Zn(J.Get(b_355, N.p, ref S[1606]), ref S[1607]) - J.Zn(J.Get(pl_343, N.pos, ref S[1608]), ref S[1609]));
double dd_358 = (J.T(out double t125, Lib.Hypot(dx_356, dz_357)) ? t125 : 1d);
if (((dd_358 < 11d) && ((dd_358 < 3d) || ((((dx_356 * J.Xn(f_344, ref S[1612])) + (dz_357 * J.Zn(f_344, ref S[1613]))) / dd_358) > 0.6d)))) { _ = J.Set(b_355, N.t, ref S[1614], 0.6d);
_ = J.Set(b_355, N.swing, ref S[1615], 1d);
_ = M_audio.sfx_20((Val)("horn"), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
if (J.T(J.M(J.Get(self, N.bells, ref S[1616]), N.every, ref S[1617], J.F1((_63, x_359) => (Val)((J.N(J.Get(x_359, N.t, ref S[1619])) > 0d)))))) { _ = J.Set(J.Get(J.Get(J.Get(G_345, N.state, ref S[1623]), N.folk, ref S[1624]), N.talked, ref S[1625]), N.wynn, ref S[1626], 1d);
_ = M_fx.burst_22(J.Get(J.At(J.Get(self, N.bells, ref S[1627]), 0d), N.top, ref S[1628]), J.O(L7, 60d, 16769184d, 7d, 1d, 0.5d));
_ = J.M(self, N.finish, ref S[1629], "wynn");
} else { _ = J.M(G_345, N.hintOnce, ref S[1630], "wynn-one", "Only one bell rang. Wynn wants them both at the same moment.", 5d);
}
}
} } }
}
if ((J.Eq(J.Get(G_345, N.level, ref S[1631]), (Val)("prism")) && !J.T(J.M(self, N.done, ref S[1632], "iris")))) { Val best_360 = Val.Null;
double bd_361 = 1000000000d;
{ Arr t127 = J.It(J.Get(self, N.irises, ref S[1633])); for (int it127 = 0; it127 < t127.n; it127++) { Val c_362 = t127.a[it127];
{ double dx_363 = (J.Xn(J.Get(c_362, N.p, ref S[1634]), ref S[1635]) - J.Xn(J.Get(pl_343, N.pos, ref S[1636]), ref S[1637]));
double dz_364 = (J.Zn(J.Get(c_362, N.p, ref S[1638]), ref S[1639]) - J.Zn(J.Get(pl_343, N.pos, ref S[1640]), ref S[1641]));
double dd_365 = (J.T(out double t128, Lib.Hypot(dx_363, dz_364)) ? t128 : 1d);
if ((((dd_365 < 9d) && ((((dx_363 * J.Xn(f_344, ref S[1644])) + (dz_364 * J.Zn(f_344, ref S[1645]))) / dd_365) > 0.6d)) && (dd_365 < bd_361))) { _ = (bd_361 = dd_365);
_ = (best_360 = c_362);
}
} } }
if (J.T(best_360)) { _ = J.M(self, N.irisSet, ref S[1646], best_360, "wind");
}
}
Val m_347 = J.Get(self, N.moth, ref S[1647]);
if ((J.T(m_347) && !J.T(J.Get(m_347, N.dead, ref S[1648])))) { double dx_366 = (J.Xn(J.Get(m_347, N.pos, ref S[1649]), ref S[1650]) - J.Xn(J.Get(pl_343, N.pos, ref S[1651]), ref S[1652]));
double dz_367 = (J.Zn(J.Get(m_347, N.pos, ref S[1653]), ref S[1654]) - J.Zn(J.Get(pl_343, N.pos, ref S[1655]), ref S[1656]));
double d_368 = Lib.Hypot(dx_366, dz_367);
if (((d_368 < 11d) && ((((dx_366 * J.Xn(f_344, ref S[1659])) + (dz_367 * J.Zn(f_344, ref S[1660]))) / d_368) > 0.6d))) { _ = J.M(m_347, N.pop, ref S[1661]);
}
}
return default(Val);
}
public static Val Folk_20_solidHit(Val self) { return (Val)(false);
}
public static Val Folk_20_targets(Val self, Val consider_369, Val wantFire_370, Val wantWater_371) { Val m_372 = J.Get(self, N.moth, ref S[1662]);
Val G_373 = J.Get(self, N.G, ref S[1663]);
if ((J.T(m_372) && !J.T(J.Get(m_372, N.dead, ref S[1664])))) { _ = J.C(consider_369, J.M(J.Get(m_372, N.pos, ref S[1665]), N.clone, ref S[1666]), 0.1d);
}
if ((J.Eq(J.Get(G_373, N.level, ref S[1667]), (Val)("bloom")) && !J.T(J.M(self, N.done, ref S[1668], "tamsin")))) { { Arr t129 = J.It(J.Get(self, N.pots, ref S[1669])); for (int it129 = 0; it129 < t129.n; it129++) { Val pt_374 = t129.a[it129];
{ if ((J.T(wantFire_370) && J.T((J.NN(out Val t130, J.Get(pt_374, N.thorns, ref S[1670])) ? J.Get(t130, N.visible, ref S[1671]) : default(Val))))) { _ = J.C(consider_369, J.Get(pt_374, N.p, ref S[1672]), 0.2d);
}
if (((J.T(wantWater_371) && !J.T(J.Get(pt_374, N.grown, ref S[1673]))) && !J.T((J.NN(out Val t131, J.Get(pt_374, N.thorns, ref S[1674])) ? J.Get(t131, N.visible, ref S[1675]) : default(Val))))) { _ = J.C(consider_369, J.Get(pt_374, N.p, ref S[1676]), 0.2d);
}
} } }
}
if (((J.Eq(J.Get(G_373, N.level, ref S[1677]), (Val)("moon")) && J.T(wantFire_370)) && !J.T(J.M(self, N.done, ref S[1678], "luma")))) { { Arr t132 = J.It(J.Get(self, N.mlamps, ref S[1679])); for (int it132 = 0; it132 < t132.n; it132++) { Val l_375 = t132.a[it132];
{ if ((J.N(J.Get(l_375, N.t, ref S[1681])) <= 0d)) { _ = J.C(consider_369, J.Get(l_375, N.top, ref S[1682]), 0.2d);
}
} } }
}
if (((J.Eq(J.Get(G_373, N.level, ref S[1683]), (Val)("prism")) && (J.T(wantFire_370) || J.T(wantWater_371))) && !J.T(J.M(self, N.done, ref S[1684], "iris")))) { { Arr t133 = J.It(J.Get(self, N.irises, ref S[1685])); for (int it133 = 0; it133 < t133.n; it133++) { Val c_376 = t133.a[it133];
{ if (!J.Eq(J.Get(c_376, N.kind, ref S[1686]), (Val)((J.T(wantFire_370) ? "fire" : "water")))) { _ = J.C(consider_369, J.Get(c_376, N.p, ref S[1687]), 0.15d);
}
} } }
}
return default(Val);
}
public static Val Folk_20_update(Val self, Val dt_377) { Val G_378 = default(Val);
G_378 = J.Get(self, N.G, ref S[1688]);
Val pl_379 = J.Get(J.Get(G_378, N.player, ref S[1689]), N.pos, ref S[1690]);
{ Arr t134 = J.It(Lib.Object_values(J.Get(self, N.people, ref S[1691]))); for (int it134 = 0; it134 < t134.n; it134++) { Val p_381 = t134.a[it134];
{ if (J.Eq(J.Get(G_378, N.level, ref S[1692]), J.Get(J.Get(p_381, N.d, ref S[1693]), N.world, ref S[1694]))) { _ = J.M(J.Get(p_381, N.k, ref S[1695]), N.update, ref S[1696], dt_377, G_378);
}
} } }
if ((J.Eq(J.Get(G_378, N.level, ref S[1697]), (Val)("roll")) && J.T(J.Get(self, N.lane, ref S[1698])))) { _ = J.M(self, N.updateLane, ref S[1699], dt_377);
}
if ((J.Eq(J.Get(G_378, N.level, ref S[1700]), (Val)("tind")) && J.T(J.Get(self, N.hives, ref S[1701])))) { _ = J.M(self, N.hivesTick, ref S[1702], dt_377);
}
if ((((J.Eq(J.Get(G_378, N.level, ref S[1703]), (Val)("wool")) && J.T(J.Get(G_378, N.wool, ref S[1704]))) && !J.T(J.M(self, N.done, ref S[1705], "wendel"))) && J.T(J.Get(J.Get(J.Get(G_378, N.state, ref S[1706]), N.wool, ref S[1707]), N.pen, ref S[1708])))) { _ = J.Set(J.Get(J.Get(J.Get(G_378, N.state, ref S[1712]), N.folk, ref S[1713]), N.talked, ref S[1714]), N.wendel, ref S[1715], 1d);
_ = J.M(self, N.finish, ref S[1716], "wendel");
}
if ((((J.Eq(J.Get(G_378, N.level, ref S[1717]), (Val)("span")) && J.T(J.Get(G_378, N.span, ref S[1718]))) && !J.T(J.M(self, N.done, ref S[1719], "posy"))) && J.T(J.M(J.Get(J.Get(J.Get(G_378, N.state, ref S[1720]), N.span, ref S[1721]), N.posy, ref S[1722]), N.every, ref S[1723], Lib.g_Boolean)))) { _ = J.Set(J.Get(J.Get(J.Get(G_378, N.state, ref S[1727]), N.folk, ref S[1728]), N.talked, ref S[1729]), N.posy, ref S[1730], 1d);
_ = J.M(self, N.finish, ref S[1731], "posy");
}
if ((((J.Eq(J.Get(G_378, N.level, ref S[1732]), (Val)("gliss")) && J.T(J.Get(G_378, N.gliss, ref S[1733]))) && !J.T(J.M(self, N.done, ref S[1734], "ivo"))) && J.T(J.Get(J.Get(J.Get(G_378, N.state, ref S[1735]), N.gliss, ref S[1736]), N.ivo, ref S[1737])))) { _ = J.Set(J.Get(J.Get(J.Get(G_378, N.state, ref S[1741]), N.folk, ref S[1742]), N.talked, ref S[1743]), N.ivo, ref S[1744], 1d);
_ = J.M(self, N.finish, ref S[1745], "ivo");
}
if ((((J.Eq(J.Get(G_378, N.level, ref S[1746]), (Val)("mum")) && J.T(J.Get(G_378, N.mum, ref S[1747]))) && !J.T(J.M(self, N.done, ref S[1748], "marlo"))) && J.T(J.Get(J.Get(J.Get(G_378, N.state, ref S[1749]), N.mum, ref S[1750]), N.stage, ref S[1751])))) { _ = J.Set(J.Get(J.Get(J.Get(G_378, N.state, ref S[1755]), N.folk, ref S[1756]), N.talked, ref S[1757]), N.marlo, ref S[1758], 1d);
_ = J.M(self, N.finish, ref S[1759], "marlo");
}
if ((((J.Eq(J.Get(G_378, N.level, ref S[1760]), (Val)("sway")) && J.T(J.Get(G_378, N.sway, ref S[1761]))) && !J.T(J.M(self, N.done, ref S[1762], "pim"))) && J.T(J.Get(J.Get(J.Get(G_378, N.state, ref S[1763]), N.sway, ref S[1764]), N.pim, ref S[1765])))) { _ = J.Set(J.Get(J.Get(J.Get(G_378, N.state, ref S[1769]), N.folk, ref S[1770]), N.talked, ref S[1771]), N.pim, ref S[1772], 1d);
_ = J.M(self, N.finish, ref S[1773], "pim");
}
if ((((J.Eq(J.Get(G_378, N.level, ref S[1774]), (Val)("slip")) && J.T(J.Get(G_378, N.slip, ref S[1775]))) && !J.T(J.M(self, N.done, ref S[1776], "ottilie"))) && J.T(J.Get(J.Get(J.Get(G_378, N.state, ref S[1777]), N.slip, ref S[1778]), N.ott, ref S[1779])))) { _ = J.Set(J.Get(J.Get(J.Get(G_378, N.state, ref S[1783]), N.folk, ref S[1784]), N.talked, ref S[1785]), N.ottilie, ref S[1786], 1d);
_ = J.M(self, N.finish, ref S[1787], "ottilie");
}
if ((((J.Eq(J.Get(G_378, N.level, ref S[1788]), (Val)("lode")) && J.T(J.Get(G_378, N.lode, ref S[1789]))) && !J.T(J.M(self, N.done, ref S[1790], "hobb"))) && J.T(J.Get(J.Get(J.Get(G_378, N.state, ref S[1791]), N.lode, ref S[1792]), N.hobb, ref S[1793])))) { _ = J.Set(J.Get(J.Get(J.Get(G_378, N.state, ref S[1797]), N.folk, ref S[1798]), N.talked, ref S[1799]), N.hobb, ref S[1800], 1d);
_ = J.M(self, N.finish, ref S[1801], "hobb");
}
if ((((J.Eq(J.Get(G_378, N.level, ref S[1802]), (Val)("trun")) && J.T(J.Get(G_378, N.trun, ref S[1803]))) && !J.T(J.M(self, N.done, ref S[1804], "bram"))) && J.T(J.Get(J.Get(J.Get(G_378, N.state, ref S[1805]), N.trun, ref S[1806]), N.bram, ref S[1807])))) { _ = J.Set(J.Get(J.Get(J.Get(G_378, N.state, ref S[1811]), N.folk, ref S[1812]), N.talked, ref S[1813]), N.bram, ref S[1814], 1d);
_ = J.M(self, N.finish, ref S[1815], "bram");
}
if ((((J.Eq(J.Get(G_378, N.level, ref S[1816]), (Val)("weir")) && J.T(J.Get(G_378, N.weir, ref S[1817]))) && !J.T(J.M(self, N.done, ref S[1818], "brook"))) && J.T(J.M(J.Get(J.Get(J.Get(G_378, N.state, ref S[1819]), N.weir, ref S[1820]), N.troughs, ref S[1821]), N.every, ref S[1822], Lib.g_Boolean)))) { _ = J.Set(J.Get(J.Get(J.Get(G_378, N.state, ref S[1826]), N.folk, ref S[1827]), N.talked, ref S[1828]), N.brook, ref S[1829], 1d);
_ = J.M(self, N.finish, ref S[1830], "brook");
}
if ((J.Eq(J.Get(G_378, N.level, ref S[1831]), (Val)("year")) && J.T(J.Get(self, N.orch, ref S[1832])))) { Val O_382 = default(Val);
O_382 = J.Get(self, N.orch, ref S[1833]);
Val sea_383 = J.Get(J.Get(J.Get(G_378, N.state, ref S[1834]), N.year, ref S[1835]), N.season, ref S[1836]);
_ = J.M(J.Get(J.Get(O_382, N.leaf, ref S[1837]), N.color, ref S[1838]), N.setHex, ref S[1839], J.GetK(J.O(L40, 10150000d, 4889146d, 14711338d, 15266040d), sea_383));
_ = J.M(J.Get(J.Get(O_382, N.crown, ref S[1840]), N.scale, ref S[1841]), N.setScalar, ref S[1842], ((J.Eq(sea_383, (Val)("winter")) && J.Eq(J.Get(O_382, N.n, ref S[1843]), (Val)(0d))) ? 0.5d : 1d));
_ = J.Set(J.Get(O_382, N.bl, ref S[1846]), N.visible, ref S[1847], J.Eq(J.Get(O_382, N.n, ref S[1845]), (Val)(1d)));
_ = J.M(J.Get(J.Get(O_382, N.am, ref S[1848]), N.color, ref S[1849]), N.setHex, ref S[1850], ((J.N(J.Get(O_382, N.n, ref S[1852])) >= 3d) ? 14168106d : 9093184d));
_ = J.M(J.Get(O_382, N.apples, ref S[1853]), N.forEach, ref S[1854], J.F1((_67, a_384) => J.Set(a_384, N.visible, ref S[1859], ((J.N(J.Get(O_382, N.n, ref S[1856])) >= 2d) && (J.N(J.Get(O_382, N.fall, ref S[1858])) < 1.2d)))));
if (((J.N(J.Get(O_382, N.fall, ref S[1861])) >= 0d) && (J.N(J.Get(O_382, N.fall, ref S[1863])) < 9d))) { double k_385 = default(double);
_ = J.Set(O_382, N.fall, ref S[1865], J.Add(J.Get(O_382, N.fall, ref S[1864]), dt_377));
k_385 = Lib.Min(1d, (J.N(J.Get(O_382, N.fall, ref S[1866])) / 1.2d));
_ = J.M(J.Get(O_382, N.apples, ref S[1867]), N.forEach, ref S[1868], J.F2((_68, a_386, i_387) => { _ = J.Set(J.Get(a_386, N.position, ref S[1870]), N.y, ref S[1871], (((-0.4d) + ((J.N(i_387) % 2d) * 0.3d)) - ((k_385 * k_385) * 3.2d)));
return default(Val);
}));
if (((J.N(J.Get(O_382, N.fall, ref S[1873])) >= 1.2d) && !J.T(J.Get(J.Get(O_382, N.heap, ref S[1874]), N.visible, ref S[1875])))) { _ = J.Set(J.Get(O_382, N.heap, ref S[1877]), N.visible, ref S[1878], true);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(O_382, N.basket, ref S[1879]), N.clone, ref S[1880]), N.setY, ref S[1881], (J.Yn(J.Get(O_382, N.basket, ref S[1882]), ref S[1883]) + 0.6d)), J.O(L7, 20d, 14168106d, 3d, 0.5d, 0.3d));
_ = J.Set(J.Get(J.Get(J.Get(G_378, N.state, ref S[1887]), N.folk, ref S[1888]), N.talked, ref S[1889]), N.aldo, ref S[1890], 1d);
_ = J.M(self, N.finish, ref S[1891], "aldo");
}
}
if ((J.N(J.Get(O_382, N.fall, ref S[1893])) >= 9d)) { _ = J.Set(J.Get(O_382, N.heap, ref S[1895]), N.visible, ref S[1896], true);
}
}
if ((J.N(J.Get(J.Get(self, N.kiln, ref S[1899]), N.hot, ref S[1900])) > 0d)) { _ = J.Set(J.Tmp(out Val t150, J.Get(self, N.kiln, ref S[1901])), N.hot, ref S[1903], (J.N(J.Get(t150, N.hot, ref S[1902])) - J.N(dt_377)));
if ((J.N(J.Get(J.Get(self, N.kiln, ref S[1906]), N.hot, ref S[1907])) <= 0d)) { _ = J.M(J.Get(G_378, N.ui, ref S[1908]), N.hint, ref S[1909], "The glass went cold. Add the water while it's still glowing.", 4d);
}
}
_ = J.M(J.Get(J.Get(self, N.kilnGlow, ref S[1910]), N.scale, ref S[1911]), N.setScalar, ref S[1912], ((J.N(J.Get(J.Get(self, N.kiln, ref S[1915]), N.hot, ref S[1916])) > 0d) ? (3d + (Lib.Sin((J.N(J.Get(G_378, N.time, ref S[1917])) * 8d)) * 0.3d)) : 0.01d));
_ = J.M(J.Get(J.Get(J.Get(self, N.kilnMouth, ref S[1918]), N.material, ref S[1919]), N.color, ref S[1920]), N.setHex, ref S[1921], ((J.N(J.Get(J.Get(self, N.kiln, ref S[1924]), N.hot, ref S[1925])) > 0d) ? 16752704d : 1708048d));
if (((J.Eq(J.Get(G_378, N.level, ref S[1926]), (Val)("storm")) && !J.T(J.M(self, N.done, ref S[1927], "corra"))) && J.T(J.Get(G_378, N.storm, ref S[1928])))) { { Arr t151 = J.It(J.Get(self, N.planters, ref S[1929])); for (int it151 = 0; it151 < t151.n; it151++) { Val q_388 = t151.a[it151];
{ if (J.T(J.Get(q_388, N.grown, ref S[1930]))) { continue;
}
Val c_389 = J.M(J.Get(J.Get(G_378, N.storm, ref S[1931]), N.clouds, ref S[1932]), N.find, ref S[1933], J.F1((_69, c_390) => (Val)(((Lib.Hypot((J.Xn(J.Get(c_390, N.pos, ref S[1942]), ref S[1943]) - J.Xn(J.Get(q_388, N.p, ref S[1944]), ref S[1945])), (J.Zn(J.Get(c_390, N.pos, ref S[1946]), ref S[1947]) - J.Zn(J.Get(q_388, N.p, ref S[1948]), ref S[1949]))) < 3d) && (J.Yn(J.Get(c_390, N.pos, ref S[1954]), ref S[1955]) > J.Yn(J.Get(q_388, N.p, ref S[1956]), ref S[1957]))))));
if (((J.T(c_389) && (J.Gn(c_389, N.thunder, ref S[1959]) > 0d)) && (Lib.Random() < (J.N(dt_377) * 0.5d)))) { _ = J.M(G_378, N.hintOnce, ref S[1960], "corra-thunder", "That's a thundercloud! Corra wants gentle rain, so use less water.", 5d);
} else if (((J.T(c_389) && (J.N(J.Get(c_389, N.wet, ref S[1962])) > 0d)) && (J.Gn(c_389, N.thunder, ref S[1964]) <= 0d))) { _ = J.Set(q_388, N.grown, ref S[1965], true);
_ = M_audio.sfx_20((Val)("tide"), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(q_388, N.p, ref S[1966]), N.clone, ref S[1967]), N.setY, ref S[1968], (J.Yn(J.Get(q_388, N.p, ref S[1969]), ref S[1970]) + 1d)), J.O(L38, 30d, 10149994d, 4d, 0.8d, 0.4d, 2d));
if (J.T(J.M(J.Get(self, N.planters, ref S[1971]), N.every, ref S[1972], J.F1((_70, x_391) => J.Get(x_391, N.grown, ref S[1973]))))) { _ = J.Set(J.Get(J.Get(J.Get(G_378, N.state, ref S[1977]), N.folk, ref S[1978]), N.talked, ref S[1979]), N.corra, ref S[1980], 1d);
_ = J.M(self, N.finish, ref S[1981], "corra");
}
}

} } }
}
if (J.Eq(J.Get(G_378, N.level, ref S[1982]), (Val)("storm"))) { { Arr t154 = J.It(J.Get(self, N.planters, ref S[1983])); for (int it154 = 0; it154 < t154.n; it154++) { Val q_392 = t154.a[it154];
{ _ = J.M(J.Get(J.Get(q_392, N.sp, ref S[1984]), N.scale, ref S[1985]), N.setScalar, ref S[1986], (J.Xn(J.Get(J.Get(q_392, N.sp, ref S[1987]), N.scale, ref S[1988]), ref S[1989]) + (((J.T(J.Get(q_392, N.grown, ref S[1990])) ? 1d : 0.15d) - J.Xn(J.Get(J.Get(q_392, N.sp, ref S[1991]), N.scale, ref S[1992]), ref S[1993])) * Lib.Min(1d, (J.N(dt_377) * 3d)))));
} } }
}
if (J.Eq(J.Get(G_378, N.level, ref S[1994]), (Val)("bloom"))) { { Arr t155 = J.It(J.Get(self, N.pots, ref S[1995])); for (int it155 = 0; it155 < t155.n; it155++) { Val pt_393 = t155.a[it155];
{ double want_394 = ((J.T(J.Get(pt_393, N.grown, ref S[1996])) || J.T(J.M(self, N.done, ref S[1997], "tamsin"))) ? 1d : 0.15d);
_ = J.M(J.Get(J.Get(pt_393, N.sprout, ref S[1998]), N.scale, ref S[1999]), N.setScalar, ref S[2000], (J.Xn(J.Get(J.Get(pt_393, N.sprout, ref S[2001]), N.scale, ref S[2002]), ref S[2003]) + ((want_394 - J.Xn(J.Get(J.Get(pt_393, N.sprout, ref S[2004]), N.scale, ref S[2005]), ref S[2006])) * Lib.Min(1d, (J.N(dt_377) * 3d)))));
} } }
}
if (J.Eq(J.Get(G_378, N.level, ref S[2007]), (Val)("moon"))) { { Arr t156 = J.It(J.Get(self, N.mlamps, ref S[2008])); for (int it156 = 0; it156 < t156.n; it156++) { Val l_395 = t156.a[it156];
{ Val on_396 = (J.T(out Val t157, (Val)((J.N(J.Get(l_395, N.t, ref S[2010])) > 0d))) ? t157 : J.M(self, N.done, ref S[2011], "luma"));
if ((J.N(J.Get(l_395, N.t, ref S[2013])) > 0d)) { _ = J.Set(l_395, N.t, ref S[2015], (J.N(J.Get(l_395, N.t, ref S[2014])) - J.N(dt_377)));
}
_ = J.M(J.Get(J.Get(l_395, N.glow, ref S[2016]), N.scale, ref S[2017]), N.setScalar, ref S[2018], (J.T(on_396) ? (3d + Lib.Sin((J.N(J.Get(G_378, N.time, ref S[2019])) * 5d))) : 0.01d));
_ = J.M(J.Get(J.Get(J.Get(l_395, N.bulb, ref S[2020]), N.material, ref S[2021]), N.color, ref S[2022]), N.setHex, ref S[2023], (J.T(on_396) ? 15266047d : 3816016d));
} } }
}
if ((J.Eq(J.Get(G_378, N.level, ref S[2024]), (Val)("tee")) && !J.T(J.M(self, N.done, ref S[2025], "quill")))) { Val T_397 = J.Get(G_378, N.tee, ref S[2026]);
Val sc_398 = J.Get(self, N.qsc, ref S[2027]);
Val on_399 = J.M(J.Get(sc_398, N.pans, ref S[2028]), N.some, ref S[2029], J.F1((_71, pn_400) => (Val)(J.Eq(J.Get(J.Get(G_378, N.player, ref S[2030]), N.standingOn, ref S[2031]), J.Get(pn_400, N.plat, ref S[2032])))));
if (((!J.T(on_399) && J.Eq(J.M(T_397, N.weight, ref S[2033], sc_398, 0d), J.M(T_397, N.weight, ref S[2034], sc_398, 1d))) && (Math.Abs(J.N(J.Get(sc_398, N.s, ref S[2036]))) < 0.01d))) { if ((J.N(J.Set(self, N.qT, ref S[2040], J.Add(J.Get(self, N.qT, ref S[2039]), dt_377))) > 1.5d)) { _ = J.Set(J.Get(J.Get(J.Get(G_378, N.state, ref S[2044]), N.folk, ref S[2045]), N.talked, ref S[2046]), N.quill, ref S[2047], 1d);
_ = M_fx.burst_22(J.M(J.Get(sc_398, N.pivot, ref S[2048]), N.clone, ref S[2049]), J.O(L38, 50d, 16771232d, 6d, 1d, 0.4d, 2d));
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = J.M(self, N.finish, ref S[2050], "quill");
}
} else { _ = J.Set(self, N.qT, ref S[2051], 0d);
}
}
if ((J.Eq(J.Get(G_378, N.level, ref S[2052]), (Val)("bub")) && !J.T(J.M(self, N.done, ref S[2053], "coral")))) { Val S_401 = J.Get(J.Get(G_378, N.state, ref S[2054]), N.folk, ref S[2055]);
{ Arr t159 = J.It(J.Get(self, N.chimes, ref S[2056])); for (int it159 = 0; it159 < t159.n; it159++) { Val c_402 = t159.a[it159];
{ { Arr t160 = J.It((Val)J.A0().AddAll(J.Get(J.Get(G_378, N.bub, ref S[2057]), N.bubbles, ref S[2058]))); for (int it160 = 0; it160 < t160.n; it160++) { Val b_403 = t160.a[it160];
{ if ((J.N(J.M(J.Get(b_403, N.pos, ref S[2062]), N.distanceTo, ref S[2063], J.Get(c_402, N.at, ref S[2064]))) < 2.4d)) { _ = J.M(J.Get(G_378, N.bub, ref S[2065]), N.pop, ref S[2066], b_403);
if (!J.T(J.GetK(J.Get(S_401, N.chimes, ref S[2067]), J.Get(c_402, N.i, ref S[2068])))) { _ = J.SetK(J.Get(S_401, N.chimes, ref S[2071]), J.Get(c_402, N.i, ref S[2070]), 1d);
_ = J.M(J.Get(J.Get(J.Get(c_402, N.bell, ref S[2072]), N.material, ref S[2073]), N.color, ref S[2074]), N.setHex, ref S[2075], 10152191d);
_ = J.M(J.Get(J.Get(J.Get(c_402, N.bell, ref S[2076]), N.material, ref S[2077]), N.emissive, ref S[2078]), N.setHex, ref S[2079], 2779776d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = J.M(G_378, N.save, ref S[2080]);
}
}
} } }
} } }
if (J.T(J.M(J.Get(S_401, N.chimes, ref S[2081]), N.every, ref S[2082], Lib.g_Boolean))) { _ = J.Set(J.Get(J.Get(J.Get(G_378, N.state, ref S[2086]), N.folk, ref S[2087]), N.talked, ref S[2088]), N.coral, ref S[2089], 1d);
_ = J.M(self, N.finish, ref S[2090], "coral");
}
}
if (((J.Eq(J.Get(G_378, N.level, ref S[2091]), (Val)("cap")) && !J.T(J.M(self, N.done, ref S[2092], "fennel"))) && J.T(J.M(J.Get(self, N.fcaps, ref S[2093]), N.every, ref S[2094], J.F1((_72, m_404) => (J.T(out Val t163, (J.T(out Val t164, J.Get(m_404, N.dir, ref S[2095])) ? (Val)((J.N(J.Get(m_404, N.size, ref S[2097])) > 0d)) : t164)) ? (Val)(((((J.Xn(J.Get(m_404, N.dir, ref S[2118]), ref S[2119]) * (J.Xn(J.Get(self, N.basket, ref S[2120]), ref S[2121]) - J.Xn(J.Get(m_404, N.@base, ref S[2122]), ref S[2123]))) + (J.Zn(J.Get(m_404, N.dir, ref S[2124]), ref S[2125]) * (J.Zn(J.Get(self, N.basket, ref S[2126]), ref S[2127]) - J.Zn(J.Get(m_404, N.@base, ref S[2128]), ref S[2129])))) / Lib.Hypot((J.Xn(J.Get(self, N.basket, ref S[2130]), ref S[2131]) - J.Xn(J.Get(m_404, N.@base, ref S[2132]), ref S[2133])), (J.Zn(J.Get(self, N.basket, ref S[2134]), ref S[2135]) - J.Zn(J.Get(m_404, N.@base, ref S[2136]), ref S[2137])))) > 0.9d)) : t163)))))) { _ = J.Set(J.Get(J.Get(J.Get(G_378, N.state, ref S[2141]), N.folk, ref S[2142]), N.talked, ref S[2143]), N.fennel, ref S[2144], 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.basket, ref S[2145]), N.clone, ref S[2146]), N.setY, ref S[2147], (J.Yn(J.Get(self, N.basket, ref S[2148]), ref S[2149]) + 1d)), J.O(L38, 60d, 14196991d, 6d, 1d, 0.4d, 2d));
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = J.M(self, N.finish, ref S[2150], "fennel");
}
if (J.Eq(J.Get(G_378, N.level, ref S[2151]), (Val)("echo"))) { { Arr t166 = J.It(J.Get(self, N.bells, ref S[2152])); for (int it166 = 0; it166 < t166.n; it166++) { Val bl_405 = t166.a[it166];
{ if ((J.N(J.Get(bl_405, N.t, ref S[2154])) > 0d)) { _ = J.Set(bl_405, N.t, ref S[2156], (J.N(J.Get(bl_405, N.t, ref S[2155])) - J.N(dt_377)));
}
_ = J.Set(bl_405, N.swing, ref S[2158], (J.N(J.Get(bl_405, N.swing, ref S[2157])) * Lib.Max(0d, (1d - (J.N(dt_377) * 1.5d)))));
_ = J.Set(J.Get(J.Get(bl_405, N.b, ref S[2163]), N.rotation, ref S[2164]), N.z, ref S[2165], ((Lib.Sin((J.N(J.Get(G_378, N.time, ref S[2161])) * 9d)) * 0.4d) * J.N(J.Get(bl_405, N.swing, ref S[2162]))));
} } }
}
Val b_380 = J.Get(self, N.box, ref S[2166]);
if ((J.N(J.Get(b_380, N.t, ref S[2168])) > 0d)) { _ = J.Set(b_380, N.t, ref S[2170], (J.N(J.Get(b_380, N.t, ref S[2169])) - J.N(dt_377)));
_ = J.Set(J.Tmp(out Val t168, J.Get(J.Get(self, N.crank, ref S[2171]), N.rotation, ref S[2172])), N.x, ref S[2174], (J.Xn(t168, ref S[2173]) + (J.N(dt_377) * 8d)));
if ((J.N(J.Get(b_380, N.t, ref S[2176])) <= 0d)) { _ = J.Set(b_380, N.winds, ref S[2177], 0d);
}
}
if ((J.N(J.Get(b_380, N.play, ref S[2179])) > 0d)) { _ = J.Set(b_380, N.play, ref S[2181], (J.N(J.Get(b_380, N.play, ref S[2180])) - J.N(dt_377)));
_ = J.Set(J.Tmp(out Val t169, J.Get(J.Get(self, N.crank, ref S[2182]), N.rotation, ref S[2183])), N.x, ref S[2185], (J.Xn(t169, ref S[2184]) + (J.N(dt_377) * 4d)));
}
if (J.Eq(J.Get(G_378, N.level, ref S[2186]), (Val)("tide"))) { bool low_406 = (J.Eq(J.Get(J.Get(G_378, N.tide, ref S[2187]), N.phase, ref S[2188]), (Val)("low")) || (J.Eq(J.Get(J.Get(G_378, N.tide, ref S[2189]), N.phase, ref S[2190]), (Val)("falling")) && (J.N((J.Is1(out Val t172, J.Get(G_378, N.tide, ref S[2193])) && J.NN(out Val t173, J.Get(t172, N.tideK, ref S[2194])) ? J.CS(t173, t172) : default(Val))) < 0.15d)));
Val F_407 = J.Get(J.Get(G_378, N.state, ref S[2195]), N.folk, ref S[2196]);
{ Arr t174 = J.It(J.Get(self, N.bottles, ref S[2197])); for (int it174 = 0; it174 < t174.n; it174++) { Val bt_408 = t174.a[it174];
{ bool on_409 = (!J.T(J.GetK(J.Get(F_407, N.bottles, ref S[2198]), J.Get(bt_408, N.i, ref S[2199]))) && J.Eq(J.Get(J.Get(G_378, N.tide, ref S[2200]), N.phase, ref S[2201]), (Val)("low")));
_ = J.Set(J.Get(bt_408, N.g, ref S[2203]), N.visible, ref S[2204], on_409);
if (on_409) { _ = J.Set(J.Tmp(out Val t176, J.Get(J.Get(bt_408, N.g, ref S[2205]), N.rotation, ref S[2206])), N.y, ref S[2208], J.Add(J.Y(t176, ref S[2207]), dt_377));
if ((Lib.Hypot((J.Xn(pl_379, ref S[2218]) - J.Xn(J.Get(bt_408, N.p, ref S[2219]), ref S[2220])), (J.Yn(pl_379, ref S[2221]) - J.Yn(J.Get(bt_408, N.p, ref S[2222]), ref S[2223])), (J.Zn(pl_379, ref S[2224]) - J.Zn(J.Get(bt_408, N.p, ref S[2225]), ref S[2226]))) < 1.6d)) { _ = J.SetK(J.Get(F_407, N.bottles, ref S[2229]), J.Get(bt_408, N.i, ref S[2228]), 1d);
_ = J.Set(J.Get(F_407, N.talked, ref S[2231]), N.marrow, ref S[2232], 1d);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = M_fx.burst_22(J.Get(bt_408, N.p, ref S[2233]), J.O(L7, 20d, 10485712d, 4d, 0.6d, 0.4d));
Val n_410 = J.M(J.Get(F_407, N.bottles, ref S[2234]), N.reduce, ref S[2235], J.F2((_73, a_411, c_412) => J.Add(a_411, c_412)), 0d);
_ = J.M(J.Get(G_378, N.ui, ref S[2236]), N.hint, ref S[2237], ((J.N(n_410) < 3d) ? string.Concat("A bottle with a letter in it &nbsp;", J.S(n_410), " / 3") : "That's all three bottles! Take them back to Marrow."), 4d);
_ = J.M(G_378, N.save, ref S[2238]);
}
}
} } }
}
if (J.T(J.Get(self, N.moth, ref S[2239]))) { _ = J.M(J.Get(self, N.moth, ref S[2240]), N.update, ref S[2241], dt_377);
if (J.T(J.Get(J.Get(self, N.moth, ref S[2242]), N.dead, ref S[2243]))) { _ = J.Set(self, N.moth, ref S[2244], Val.Null);
}
} else if (((!J.T(J.Get(G_378, N.cut, ref S[2245])) && !J.T(J.Get(G_378, N.camView, ref S[2246]))) && (J.Set(self, N.mothT, ref S[2250], (J.Gn(self, N.mothT, ref S[2249]) - J.N(dt_377))) <= 0d))) { _ = J.Set(self, N.mothT, ref S[2251], (50d + (Lib.Random() * 70d)));
Val h_413 = (J.NN(out Val t179, J.Get(G_378, N.heartOf, ref S[2252])) ? J.GetK(t179, J.Get(G_378, N.level, ref S[2253])) : default(Val));
if (((J.T(h_413) && J.T(J.Get(h_413, N.awake, ref S[2254]))) || J.Eq(J.Get(G_378, N.level, ref S[2255]), (Val)("home")))) { double a_414 = (Lib.Random() * 6.28d);
Val at_415 = J.M(v3_15, N.set, ref S[2256], (J.Xn(pl_379, ref S[2257]) + (Lib.Cos(a_414) * 14d)), J.Y(pl_379, ref S[2258]), (J.Zn(pl_379, ref S[2259]) + (Lib.Sin(a_414) * 14d)));
double gy_416 = M_world.groundAt_143(J.Xn(at_415, ref S[2260]), J.Zn(at_415, ref S[2261]), (J.Yn(pl_379, ref S[2262]) + 8d));
if ((gy_416 > (-1000000000d))) { _ = J.Set(at_415, N.y, ref S[2263], (gy_416 + 1.6d));
_ = J.Set(self, N.moth, ref S[2264], J.New((Val)Moth_19, G_378, at_415));
_ = M_audio.sfx_20((Val)("twinkle"), 1d);
}
}
}

return default(Val);
}
}
}

// Written by unity/tools/translate from src/folk.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_folk {
static readonly Site[] S = new Site[2282];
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
static readonly Lit L13 = new Lit(N.color, N.roughness);
static readonly Lit L14 = new Lit(N.pos, N.door);
static readonly Lit L15 = new Lit(N.pos, N.winds, N.t, N.play);
static readonly Lit L16 = new Lit(N.color, N.transparent, N.opacity, N.roughness);
static readonly Lit L17 = new Lit(N.p, N.g, N.i);
static readonly Lit L18 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L19 = new Lit(N.color, N.emissive);
static readonly Lit L20 = new Lit(N.p, N.st, N.bud, N.fl, N.open);
static readonly Lit L21 = new Lit(N.eye);
static readonly Lit L22 = new Lit(N.eye, N.wall, N.h);
static readonly Lit L23 = new Lit(N.length);
static readonly Lit L24 = new Lit(N.T, N.crown, N.leaf, N.bl, N.apples, N.am, N.heap, N.basket, N.n, N.fall);
static readonly Lit L25 = new Lit(N.i, N.pos, N.g, N.glow);
static readonly Lit L26 = new Lit(N.p, N.sprout, N.thorns, N.grown, N.k);
static readonly Lit L27 = new Lit(N.top, N.bulb, N.glow, N.t);
static readonly Lit L28 = new Lit(N.p, N.heap, N.n);
static readonly Lit L29 = new Lit(N.p, N.sp, N.grown);
static readonly Lit L30 = new Lit(N.color, N.emissive, N.flatShading);
static readonly Lit L31 = new Lit(N.p, N.gem, N.mat, N.kind);
static readonly Lit L32 = new Lit(N.p, N.top, N.b, N.t, N.swing);
static readonly Lit L33 = new Lit(N.color, N.emissive, N.side);
static readonly Lit L34 = new Lit(N.i, N.at, N.bell, N.well);
static readonly Lit L35 = new Lit(N.@base);
static readonly Lit L36 = new Lit(N.b, N.pins, N.dir, N.t, N.end);
static readonly Lit L37 = new Lit(N.lane);
static readonly Lit L38 = new Lit(N.g, N.home, N.up, N.vel, N.t);
static readonly Lit L39 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L40 = new Lit(N.html, N.act);
static readonly Lit L41 = new Lit(N.spring, N.summer, N.autumn, N.winter);
public static Val v3_15;
public static Val v3f_16;
public static Val FOLK_17;
public static Val IRIS_COL_18;
public static readonly Cls Moth_19 = new Cls("Moth");
public static readonly Cls Folk_20 = new Cls("Folk");
static Arr kept120;
static Arr kept121;
static Arr kept122;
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
FOLK_17 = J.O(L0, J.O(L1, "cinder", "Ferro, the glassblower", 1d, "Help Ferro set her glass", J.A("Watch your step, there's lava everywhere! I'm Ferro, and I make glass. At least, I do when my kiln's working.", "It's gone cold, and there's a piece still inside. I need fire to melt the glass, and then water to set it while it's still glowing.", "If you can do that for me, I'll give you the most beautiful thing I ever found in there."), J.A("Look at that, it's perfect! Here, this is yours. I found it in the bottom of the kiln the first time I lit it, and it's never stopped being warm.")), J.O(L1, "rime", "Brannoch, the smith", (-1d), "Thaw Brannoch's door", J.A("Don't laugh. I'm a blacksmith, and I'm locked out of my own forge. Three slabs of ice, right across the door, and the only fire for miles is on the other side.", "You look like you know a bit about fire. Could you melt them for me?"), J.A("Much obliged. Take this. It came down on the ice the night it all went cold, and it's never stopped glowing. I don't like to look at it.")), J.O(L1, "clock", "Pell, the tinker", 1d, "Wind up Pell's music box", J.A("Can you hear that? Exactly! Nothing! My music box hasn't played a note since the gears stopped turning.", "You can wind it up with gusts of wind. You'll need a few, one right after the other, or the spring slips and you have to start again."), J.A("There it is! My grandmother used to play me that tune. This was tucked away inside the box, and I'd like you to have it.")), J.O(L1, "tide", "Marrow, the beachcomber", (-1d), "Find Marrow's three bottles", J.A("The sea stole my letters! It washed them right off my porch. They're in three bottles, somewhere out on the sandbars.", "You can only see them at low tide, so you'll need to be quick. When the water comes back up, it takes them away again."), J.A("You found all three! I thought I'd lost those forever. Here, this washed up on the beach, and I think you should have it.")), J.O(L1, "bloom", "Tamsin, the gardener", 1d, "Grow Tamsin's three seedlings", J.A("Oh, a visitor! And you've got water with you? My poor seedlings haven't had a drop since it got dark.", "There are three pots. Give them some water and they'll shoot right up. The middle one's covered in thorns, so you'll have to burn those off first."), J.A("Look at them grow! This was inside one of the flowers when it opened. I think it's meant for you.")), J.O(L1, "moon", "Luma, the lamplighter", (-1d), "Light Luma's three moon lamps at once", J.A("Careful where you walk! Around here, the ground's only solid where there's light on it.", "I've got three moon lamps, but they burn out in seconds. If all three are lit at the same time, you can see the old path. I've never been quick enough to do it by myself."), J.A("We did it! Did you see the path? Here, take this. It fell out of the sky the night the sun went dim.")), J.O(L1, "dune", "Sef, the caravan guide", 1d, "Dig out Sef's three chests", J.A("A sandstorm hit us last night and buried everything I own. There are three chests somewhere under those piles of sand.", "Digging's no use, the sand just slides back in. But if you can make some wind, you could blow it all away."), J.A("All three, and there isn't a single grain of sand inside! Take this. I've sold everything else I ever owned, but I could never bring myself to sell this.")), J.O(L1, "storm", "Corra, the rain-keeper", (-1d), "Bring rain to Corra's three planters", J.A("It hasn't rained on my three planters in weeks, and everything's dying. The clouds up here just float past and ignore us.", "Put a little water in a cloud, then push it over a planter, and it'll rain. Don't put too much in, though, or you'll get a thundercloud and burn everything to a crisp."), J.A("Listen to that! Real rain! Here, this landed on my roof the night the sun went dim. I'd like you to have it.")), J.O(L1, "tee", "Quill, the weigher", (-1d), "Balance Quill's market scale", J.A("I need some help with my scale. There's a sack of flour on one side that weighs four, and nothing on the other side.", "Put exactly four on the empty side so it balances. A stone weighs two, and a splash of water weighs one. Don't stand on it yourself, or you'll throw it off!"), J.A("Perfectly level! You're a natural. Take this. I found it at the bottom of the flour sack, and I've never worked out how it got there.")), J.O(L1, "ring", "Wenna, the lily keeper", 1d, "Water Wenna's moon-lilies", J.A("My moon-lilies are locked in that glasshouse, and the door rusted shut years ago. They're so thirsty, and I can't get in to water them.", "See that little stone ring by the path? Whatever goes in there comes out of another ring inside the glasshouse. Throw some water through it, once for each of the three lilies."), J.A("They're opening! All three of them! You're wonderful. Here, I found this under the flower beds.")), J.O(L1, "wool", "Wendel, the shepherd", 1d, "Bring Wendel's three strays home", J.A("Three of my lumbs jumped the wall into the far corner, and now they can't work out how to get back.", "They back away if you walk at them, but they'll come to water. Splash some on the ground to lead them through the gap at the east end of the wall, then into my pen over here."), J.A("All three home safe, thank you! You'd make a good shepherd. Take this, I found it tangled up in their wool.")), J.O(L1, "gliss", "Ivo, the ice-cutter", 1d, "Fill the three bays of Ivo's ice-house", J.A("I cut all this ice, and none of it's where it should be! My ice-house is west along the shore, past where that big old tusker lives.", "I need one block in each of the three bays at the back. If you push a block it'll slide until it hits something, but it stops on snow, and there's snow in the bays. Think before you push!"), J.A("All three, and perfectly straight! That'll keep the village going until spring. Here, I found this frozen inside one of the blocks.")), J.O(L1, "mum", "Marlo, the troupe master", (-1d), "Put Marlo's three players on their marks", J.A("It's opening night, and all my actors have turned into bronze statues! I need all three of them standing on their marks, on the stage past the maypole.", "A bit of fire wakes them up, and then they copy the way you walk. Splash them with water and they'll stop. The silver mask does everything backwards, and the one on the end always goes the wrong way."), J.A("They're all in their places! What a performance! Here, somebody dropped this in the ticket box.")), J.O(L1, "span", "Posy, the post-runner", 1d, "Send Posy's three parcels down their lines", J.A("I've got three parcels to deliver to three cottages, and all my ropeways are broken. One goes uphill, one sags in the middle, and the third one does both.", "Terra makes the posts taller, and fire pulls the ropes tight. Once it's downhill all the way, give the parcel a push with some wind."), J.A("All three delivered, and nothing's broken! You could have my job. This has been in our lost property for years, so I think it's yours now.")), J.O(L1, "sway", "Pim, the bridgewright", 1d, "Level the three planks of Pim's bridge", J.A("That bridge is my only way home, and I can't get across. Each plank hangs on its own vine. One's too high, and the other two are too low.", "Water makes a vine grow longer, so the plank goes down. Fire makes it shorter, so the plank goes up. Get all three level, please. I always trip over it in the dark!"), J.A("That's perfect! I can go home tonight! Here, this rolled out of my woodpile, and I'd like you to have it.")), J.O(L1, "slip", "Ottilie, the potter", 1d, "Throw and fire three jugs on Ottilie's wheels", J.A("I've got three jugs to make, but the clay's dried out and my arms are too sore to turn the wheels.", "Wet the clay, then use some wind to spin the wheel. When it looks like a jug, bake it with fire. Don't bake it too early, or you'll have made me a brick!"), J.A("Three lovely jugs, and not one crack! The last one rattled when I picked it up, and this was inside.")), J.O(L1, "lode", "Hobb, the smith", 1d, "Bring Hobb's three tool chests to his barrow", J.A("The wind's blown my three tool chests all over the moor! Normally the magnet stone in my barrow would pull them back, but it's too close to my forge, and hot stones don't work.", "If you cool that stone down, it'll pull in any chest that's close enough. You'll have to push the far ones nearer with some wind first."), J.A("All three, and there isn't a scratch on them! This was rattling around at the bottom of the last one. I've worked with metal all my life, and I don't know what it is.")), J.O(L1, "trun", "Bram, the porter", (-1d), "Bring Bram's cart home to the shed", J.A("The brake snapped on my parcel cart, and it rolled all the way to the end of the siding. I can't push it back up by myself.", "Use steam to drive it up to the depot. After that it'll roll down to the shed on its own, but check the switch first. The shed's on the track that goes south."), J.A("It's home, and every parcel's still dry! This fell out of one of the crates. There's no name on it, so I think you should have it.")), J.O(L1, "weir", "Brook, the goatherd", (-1d), "Fill Brook's three goat troughs", J.A("My goats are so thirsty! There are three troughs at the end of the south channel, but only a tiny trickle ever gets there.", "The spring shares its water between all the channels. If you block off some of the others, more of it will come south, and that should fill all three."), J.A("Listen to them slurping! All three are full! You're really good at this. Here, this was at the bottom of one of the troughs.")), J.O(L1, "tind", "Hollis, the beekeeper", 1d, "Calm Hollis's bees with smoke", J.A("My bees have been so grumpy since everything went gray. There are three hives in the grass, west of here, and they won't let me anywhere near the honey.", "Smoke calms them down. Light the grass so that the wind blows the smoke over each hive. You can change the wind if you need to, but please don't set fire to the hives!"), J.A("They've gone all sleepy! Listen to that hum. I'll have honey by tomorrow! Here, I found this in one of the combs.")), J.O(L1, "year", "Aldo, the orchard keeper", (-1d), "Take Aldo's apple tree through the seasons", J.A("My apple tree went to sleep when winter came, and winter never ended. I haven't had an apple in years.", "It needs to go through the seasons again. Spring first, so it flowers. Then summer, so the apples grow. Then autumn, so they get ripe. If you mix them up, it'll have to start over."), J.A("Look at them all! A whole basket of apples, and they're so red! Take this. I found it in the ground when I first planted that tree.")), J.O(L1, "roll", "Tobin, the bowler", 1d, "Bowl a strike on Tobin's lane", J.A("I've got a bowling lane just east of here, between the gate and the hut. Nobody's knocked down all six pins in one go since I lost my good boulder.", "There's a new boulder at the top of the lane. Hit it with a gust and send it down. You have to get all six at once, or they stand back up."), J.A("A strike! All six of them! I haven't seen one of those since I was a boy. Here, you've earned this.")), J.O(L1, "bub", "Coral, the chime-maker", (-1d), "Ring Coral's three bubble chimes", J.A("My chimes only ring when a bubble floats into them. I've hung them up nice and high, but the bubbles always drift off the wrong way.", "There's a sea flower under each chime. Splash it with water to blow a bubble, then use a little gust to push the bubble into the chime. There are three of them."), J.A("All three! Isn't that lovely? I found this inside a bubble once, and I'd like you to have it.")), J.O(L1, "cap", "Fennel, the spore-gatherer", 1d, "Tilt Fennel's three caps at her basket", J.A("I'm trying to collect spores in this basket, but my three little mushrooms keep firing them off in the wrong direction.", "A gust of wind will tilt a mushroom. If you tip all three so they point at my basket, the spores should fly right in."), J.A("Look at that, they're all going in! Here, I found this at the bottom of the basket. I don't think it's a spore.")), J.O(L1, "echo", "Wynn, the bell-ringer", (-1d), "Ring Wynn's two bells together", J.A("I've got two bells that are meant to be rung together. The trouble is, one's here and the other's way out in the valley, so nobody can do both at once.", "But an echo could! That stone next to my bell copies any spell you cast there, a few seconds later. If you can get both bells to ring at the same moment, I'll give you something special."), J.A("Did you hear that? They sounded like one bell! I've waited my whole life to hear that. Here, this is for you.")), J.O(L1, "prism", "Iris, the glazier", 1d, "Color Iris's three window crystals", J.A("I'm making a stained glass window out of three crystals. Each one takes on the color of the last spell that hit it.", "I want three different colors, please. So that's one with fire, one with water, and one with wind."), J.A("Oh, that's gorgeous! Look at the light coming through it! Here, this was right in the middle of the biggest crystal when I cut it open.")));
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
double gy_32 = M_world.groundAt_145(J.Xn(J.Get(self, N.pos, ref S[56]), ref S[57]), J.Zn(J.Get(self, N.pos, ref S[58]), ref S[59]), (J.Yn(J.Get(self, N.pos, ref S[60]), ref S[61]) + 4d));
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
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_audio.sfx_20((Val)("spark"), default(Val));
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
_ = J.Set(pos_49, N.y, ref S[158], M_world.groundAt_145(J.Xn(pos_49, ref S[155]), J.Zn(pos_49, ref S[156]), (J.Yn(pos_49, ref S[157]) + 6d)));
Val k_50 = J.New((Val)M_entities.Keeper_93, id_45, pos_49, s_39);
_ = J.Set(J.Get(J.Get(k_50, N.model, ref S[162]), N.userData, ref S[163]), N.level, ref S[164], J.Get(d_46, N.world, ref S[161]));
Val prop_51 = J.M(J.M(J.M(pos_49, N.clone, ref S[165]), N.addScaledVector, ref S[166], side_48, 2.6d), N.addScaledVector, ref S[167], J.Get(m_47, N.dir, ref S[168]), (-0.6d));
_ = J.Set(prop_51, N.y, ref S[172], M_world.groundAt_145(J.Xn(prop_51, ref S[169]), J.Zn(prop_51, ref S[170]), (J.Yn(prop_51, ref S[171]) + 6d)));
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
_ = J.M(M_world.colliders_155, N.push, ref S[210], J.O(L10, J.X(P0_52, ref S[211]), J.Z(P0_52, ref S[212]), 1.3d, (J.Yn(P0_52, ref S[213]) + 1.3d)));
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
{ Val lea_63 = (Val)new Three.MeshLambertMaterial(J.O(L3, 11553338d));
Val st_64 = M_shaders.shiny_9(J.O(L13, 13688040d, 0.3d));
{ Arr t22 = (kept120 ??= J.It(J.A((-1d), 1d))); for (int it22 = 0; it22 < t22.n; it22++) { Val s_65 = t22.a[it22];
{ Val b_66 = (Val)new Three.Group();
Val f_67 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.13d, 0.1d, 0.3d), lea_63);
Val l_68 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.07d, 0.075d, 0.2d, 10d), lea_63);
Val i_69 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.025d, 0.09d, 0.36d), st_64);
_ = J.M(J.Get(f_67, N.position, ref S[242]), N.set, ref S[243], 0d, 0.12d, 0.05d);
_ = J.M(J.Get(l_68, N.position, ref S[244]), N.set, ref S[245], 0d, 0.24d, (-0.05d));
_ = J.Set(J.Get(i_69, N.position, ref S[247]), N.y, ref S[248], 0.035d);
_ = J.M(b_66, N.add, ref S[249], f_67, l_68, i_69);
_ = J.M(J.Get(b_66, N.position, ref S[250]), N.set, ref S[251], (1.05d + (J.N(s_65) * 0.11d)), 0.02d, (1.72d + (J.N(s_65) * 0.05d)));
_ = J.Set(J.Get(b_66, N.rotation, ref S[253]), N.y, ref S[254], (J.N(s_65) * 0.12d));
_ = J.M(g_57, N.add, ref S[255], b_66);
} } }
}
_ = J.M(M_world.colliders_155, N.push, ref S[256], J.O(L10, J.X(P0_56, ref S[257]), J.Z(P0_56, ref S[258]), 1.7d, (J.Yn(P0_56, ref S[259]) + 2.4d)));
_ = J.Set(self, N.hut, ref S[261], J.O(L14, P0_56, J.M(P0_56, N.clone, ref S[260])));
_ = J.Set(J.Tmp(out Val t25, J.Get(J.Get(self, N.hut, ref S[262]), N.door, ref S[263])), N.y, ref S[265], (J.Yn(t25, ref S[264]) + 1d));
}
{ Val P0_70 = J.Get(J.Get(J.Get(self, N.people, ref S[266]), N.pell, ref S[267]), N.prop, ref S[268]);
Val g_71 = lv_42((Val)new Three.Group(), "clock");
_ = J.M(J.Get(g_71, N.position, ref S[269]), N.copy, ref S[270], P0_70);
Val box_72 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.4d, 0.9d, 1d), (Val)new Three.MeshLambertMaterial(J.O(L3, 12619840d)));
_ = J.Set(J.Get(box_72, N.position, ref S[272]), N.y, ref S[273], 0.45d);
_ = J.M(g_71, N.add, ref S[274], box_72);
Val wheel_73 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.42d, 0.07d, 5d, 12d), (Val)new Three.MeshLambertMaterial(J.O(L3, 6967344d)));
_ = J.M(J.Get(wheel_73, N.position, ref S[275]), N.set, ref S[276], 0.8d, 0.55d, 0d);
_ = J.Set(J.Get(wheel_73, N.rotation, ref S[278]), N.y, ref S[279], (Math.PI / 2d));
_ = J.M(g_71, N.add, ref S[280], wheel_73);
_ = J.Set(self, N.crank, ref S[281], wheel_73);
_ = J.M(M_world.colliders_155, N.push, ref S[282], J.O(L10, J.X(P0_70, ref S[283]), J.Z(P0_70, ref S[284]), 0.9d, (J.Yn(P0_70, ref S[285]) + 0.9d)));
_ = J.Set(self, N.box, ref S[286], J.O(L15, P0_70, 0d, 0d, 0d));
}
{ Val glass_74 = default(Val);
glass_74 = M_shaders.shiny_9(J.O(L16, 7002272d, true, 0.75d, 0.1d));
Val spots_75 = J.A(J.At(J.At(M_world.TBARS_70, 0d), 2d), J.At(J.At(M_world.TBARS_70, 1d), 2d), J.At(J.At(M_world.TBARS_70, 0d), 3d));
_ = J.Set(self, N.bottles, ref S[301], J.M(spots_75, N.map, ref S[287], J.F2((_10, p10_0, i_78) => { Val x_76 = J.At(p10_0, 0d);
Val z_77 = J.At(p10_0, 1d);
Val p_79 = M_world.P_148((Val)("tide"), J.N(x_76), J.N(z_77), 0.25d);
Val g_80 = lv_42((Val)new Three.Group(), "tide");
_ = J.M(J.Get(g_80, N.position, ref S[288]), N.copy, ref S[289], p_79);
Val b_81 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.18d, 0.22d, 0.6d, 8d), glass_74);
_ = J.Set(J.Get(b_81, N.rotation, ref S[291]), N.z, ref S[292], 1.3d);
_ = J.M(g_80, N.add, ref S[293], b_81);
Val n_82 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.08d, 0.1d, 0.22d, 6d), glass_74);
_ = J.M(J.Get(n_82, N.position, ref S[294]), N.set, ref S[295], (-0.38d), 0.08d, 0d);
_ = J.Set(J.Get(n_82, N.rotation, ref S[297]), N.z, ref S[298], 1.3d);
_ = J.M(g_80, N.add, ref S[299], n_82);
_ = J.M(g_80, N.add, ref S[300], M_fx.glowSprite_24((Val)(12582880d), 1.2d, 0.4d));
return J.O(L17, p_79, g_80, i_78);
})));
}
{ Val m_84 = default(Val);
Val sd_85 = default(Val);
Val H_86 = default(Val);
Val soil_93 = default(Val);
Val stemM_94 = default(Val);
Val petalM_95 = default(Val);
Val p_83 = J.Get(J.Get(self, N.people, ref S[302]), N.wenna, ref S[303]);
m_84 = J.Get(J.Get(J.Get(G_36, N.voyage, ref S[304]), N.moors, ref S[305]), N.ring, ref S[306]);
sd_85 = J.M((Val)new Three.Vector3((-J.Zn(J.Get(m_84, N.dir, ref S[307]), ref S[308])), 0d, J.X(J.Get(m_84, N.dir, ref S[309]), ref S[310])), N.multiplyScalar, ref S[311], J.Get(J.Get(p_83, N.d, ref S[312]), N.side, ref S[313]));
H_86 = J.M(J.M(J.M(J.Get(p_83, N.pos, ref S[314]), N.clone, ref S[315]), N.addScaledVector, ref S[316], sd_85, 7d), N.addScaledVector, ref S[317], J.Get(m_84, N.dir, ref S[318]), (-3d));
Val Rg_87 = J.Get(G_36, N.ring, ref S[319]);
_ = J.Set(H_86, N.y, ref S[323], M_world.groundAt_145(J.Xn(H_86, ref S[320]), J.Zn(H_86, ref S[321]), (J.Yn(H_86, ref S[322]) + 6d)));
Val glass_88 = (Val)new Three.MeshLambertMaterial(J.O(L18, 14216447d, true, 0.3d, false));
Val ct_89 = J.M(Rg_87, N.court, ref S[324], H_86, 3.4d, 4.5d, glass_88);
_ = J.Set(ct_89, N.dome, ref S[325], true);
Val dome_90 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(3.4d, 16d, 8d, 0d, 6.283d, 0d, (Math.PI / 2d)), glass_88);
_ = J.Set(J.Get(dome_90, N.position, ref S[327]), N.y, ref S[328], 4.5d);
_ = J.M(J.Get(ct_89, N.g, ref S[329]), N.add, ref S[330], dome_90);
{ double k_98 = 0d;
for (; (k_98 < 8d); k_98++) { { double a_99 = ((k_98 / 8d) * 6.283d);
Val rib_100 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.14d, 4.6d, 0.14d), wood_41);
_ = J.M(J.Get(rib_100, N.position, ref S[331]), N.set, ref S[332], (Lib.Sin(a_99) * 3.42d), 2.2d, (Lib.Cos(a_99) * 3.42d));
_ = J.M(J.Get(ct_89, N.g, ref S[333]), N.add, ref S[334], rib_100);
} } }
Val arc_91 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(3.4d, 0.08d, 4d, 28d, Math.PI), wood_41);
_ = J.Set(J.Get(arc_91, N.position, ref S[336]), N.y, ref S[337], 4.5d);
_ = J.M(J.Get(ct_89, N.g, ref S[338]), N.add, ref S[339], arc_91);
Val arc2_92 = J.M(arc_91, N.clone, ref S[340]);
_ = J.Set(J.Get(arc2_92, N.rotation, ref S[342]), N.y, ref S[343], (Math.PI / 2d));
_ = J.M(J.Get(ct_89, N.g, ref S[344]), N.add, ref S[345], arc2_92);
soil_93 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 4864554d)));
stemM_94 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 5937754d)));
petalM_95 = (Val)new Three.MeshLambertMaterial(J.O(L19, 15261951d, 3813472d));
_ = J.Set(self, N.lilies, ref S[389], J.M(J.A((-1.4d), 0d, 1.4d), N.map, ref S[346], J.F1((_11, o_101) => { Val q_102 = J.M(J.M(J.M(H_86, N.clone, ref S[347]), N.addScaledVector, ref S[348], sd_85, 0.9d), N.addScaledVector, ref S[349], J.Get(m_84, N.dir, ref S[350]), o_101);
Val g_103 = lv_42((Val)new Three.Group(), "ring");
_ = J.M(J.Get(g_103, N.position, ref S[351]), N.copy, ref S[352], q_102);
Val bed_104 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1d, 0.5d, 1d), wood_41);
_ = J.Set(J.Get(bed_104, N.position, ref S[354]), N.y, ref S[355], 0.25d);
_ = J.M(g_103, N.add, ref S[356], bed_104);
Val dirt_105 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.85d, 0.06d, 0.85d), soil_93);
_ = J.Set(J.Get(dirt_105, N.position, ref S[358]), N.y, ref S[359], 0.5d);
_ = J.M(g_103, N.add, ref S[360], dirt_105);
Val st_106 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.04d, 0.06d, 0.9d, 5d), stemM_94);
_ = J.Set(J.Get(st_106, N.position, ref S[362]), N.y, ref S[363], 0.95d);
_ = J.Set(J.Get(st_106, N.rotation, ref S[365]), N.z, ref S[366], 0.5d);
_ = J.M(g_103, N.add, ref S[367], st_106);
Val bud_107 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.2d, 8d, 6d), petalM_95);
_ = J.M(J.Get(bud_107, N.position, ref S[368]), N.set, ref S[369], (-0.2d), 1.3d, 0d);
_ = J.Set(J.Get(bud_107, N.scale, ref S[371]), N.y, ref S[372], 1.4d);
_ = J.M(g_103, N.add, ref S[373], bud_107);
Val fl_108 = (Val)new Three.Group();
_ = J.M(J.Get(fl_108, N.position, ref S[374]), N.set, ref S[375], 0d, 1.45d, 0d);
_ = J.Set(fl_108, N.visible, ref S[376], false);
_ = J.M(g_103, N.add, ref S[377], fl_108);
{ double i_109 = 0d;
for (; (i_109 < 6d); i_109++) { { Val pe_110 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.3d, 8d, 5d), petalM_95);
double a_111 = ((i_109 / 6d) * 6.283d);
_ = J.M(J.Get(pe_110, N.scale, ref S[378]), N.set, ref S[379], 1d, 0.3d, 0.5d);
_ = J.M(J.Get(pe_110, N.position, ref S[380]), N.set, ref S[381], (Lib.Cos(a_111) * 0.32d), 0d, (Lib.Sin(a_111) * 0.32d));
_ = J.Set(J.Get(pe_110, N.rotation, ref S[383]), N.y, ref S[384], (-a_111));
_ = J.M(fl_108, N.add, ref S[385], pe_110);
} } }
return J.O(L20, J.M(J.M(q_102, N.clone, ref S[386]), N.setY, ref S[387], (J.Yn(q_102, ref S[388]) + 1d)), st_106, bud_107, fl_108, false);
})));
Val a_96 = J.M(Rg_87, N.addRing, ref S[390], J.M(J.M(J.M(J.Get(p_83, N.pos, ref S[391]), N.clone, ref S[392]), N.addScaledVector, ref S[393], J.Get(m_84, N.dir, ref S[394]), (-3.5d)), N.addScaledVector, ref S[395], sd_85, 1.5d), Lib.Atan2((-J.Xn(J.Get(m_84, N.dir, ref S[396]), ref S[397])), (-J.Zn(J.Get(m_84, N.dir, ref S[398]), ref S[399]))), J.O(L21, true));
_ = J.Set(J.Get(a_96, N.@base, ref S[412]), N.y, ref S[413], J.Set(J.Get(J.Get(a_96, N.g, ref S[409]), N.position, ref S[410]), N.y, ref S[411], M_world.groundAt_145(J.Xn(J.Get(a_96, N.@base, ref S[403]), ref S[404]), J.Zn(J.Get(a_96, N.@base, ref S[405]), ref S[406]), (J.Yn(J.Get(a_96, N.@base, ref S[407]), ref S[408]) + 6d))));
_ = J.M(Rg_87, N.place, ref S[414], a_96);
Val b_97 = J.M(Rg_87, N.addRing, ref S[415], J.M(J.M(H_86, N.clone, ref S[416]), N.addScaledVector, ref S[417], sd_85, (-2.1d)), Lib.Atan2(J.Xn(sd_85, ref S[418]), J.Zn(sd_85, ref S[419])), J.O(L22, true, 1.2d, 2.4d));
_ = J.M(Rg_87, N.link, ref S[420], a_96, b_97, 9109402d);
_ = J.Set(self, N.lilyEye, ref S[421], a_96);
_ = J.M(J.Get(Rg_87, N.wanted, ref S[422]), N.push, ref S[423], J.F1((_12, kind_112) => ((J.Eq(kind_112, (Val)("water")) && !J.T(J.M(self, N.done, ref S[424], "wenna"))) ? J.M(J.M(J.Get(self, N.lilies, ref S[425]), N.filter, ref S[426], J.F1((_13, l_113) => (Val)(!J.T(J.Get(l_113, N.open, ref S[427]))))), N.map, ref S[428], J.F1((_14, l_114) => J.Get(l_114, N.p, ref S[429]))) : J.A())));
}
{ Val crown_123 = default(Val);
Val am_126 = default(Val);
Val p_115 = J.Get(J.Get(self, N.people, ref S[430]), N.aldo, ref S[431]);
Val m_116 = J.Get(J.Get(J.Get(G_36, N.voyage, ref S[432]), N.moors, ref S[433]), N.year, ref S[434]);
Val sd_117 = J.M((Val)new Three.Vector3((-J.Zn(J.Get(m_116, N.dir, ref S[435]), ref S[436])), 0d, J.X(J.Get(m_116, N.dir, ref S[437]), ref S[438])), N.multiplyScalar, ref S[439], J.Get(J.Get(p_115, N.d, ref S[440]), N.side, ref S[441]));
Val T_118 = J.M(J.M(J.M(J.Get(p_115, N.pos, ref S[442]), N.clone, ref S[443]), N.addScaledVector, ref S[444], sd_117, 4.5d), N.addScaledVector, ref S[445], J.Get(m_116, N.dir, ref S[446]), (-2.5d));
_ = J.Set(T_118, N.y, ref S[450], M_world.groundAt_145(J.Xn(T_118, ref S[447]), J.Zn(T_118, ref S[448]), (J.Yn(T_118, ref S[449]) + 6d)));
Val g_119 = lv_42((Val)new Three.Group(), "year");
_ = J.M(J.Get(g_119, N.position, ref S[451]), N.copy, ref S[452], T_118);
Val bark_120 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 6965808d, true)));
Val leaf_121 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 15266040d, true)));
Val tr_122 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.25d, 0.4d, 2.6d, 6d), bark_120);
_ = J.Set(J.Get(tr_122, N.position, ref S[454]), N.y, ref S[455], 1.3d);
_ = J.M(g_119, N.add, ref S[456], tr_122);
crown_123 = (Val)new Three.Group();
_ = J.Set(J.Get(crown_123, N.position, ref S[458]), N.y, ref S[459], 3.2d);
_ = J.M(g_119, N.add, ref S[460], crown_123);
{ double k_134 = 0d;
for (; (k_134 < 4d); k_134++) { { double a_135 = ((k_134 / 4d) * 6.283d);
Val c_136 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(1.1d, 0d), leaf_121);
_ = J.M(J.Get(c_136, N.position, ref S[461]), N.set, ref S[462], (Lib.Cos(a_135) * 0.9d), ((k_134 % 2d) * 0.4d), (Lib.Sin(a_135) * 0.9d));
_ = J.M(crown_123, N.add, ref S[463], c_136);
} } }
Val bl_124 = (Val)new Three.Group();
Val pink_125 = (Val)new Three.MeshBasicMaterial(J.O(L3, 16763100d));
{ double k_137 = 0d;
for (; (k_137 < 10d); k_137++) { { Val b_138 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(0.14d, 0d), pink_125);
double a_139 = (k_137 * 2.4d);
_ = J.M(J.Get(b_138, N.position, ref S[464]), N.set, ref S[465], (Lib.Cos(a_139) * 1.6d), (0.2d + ((k_137 % 3d) * 0.35d)), (Lib.Sin(a_139) * 1.6d));
_ = J.M(bl_124, N.add, ref S[466], b_138);
} } }
_ = J.M(crown_123, N.add, ref S[467], bl_124);
am_126 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 9093184d)));
Val apples_127 = Lib.Array_from(J.O(L23, 8d), J.F2((_15, __140, k_141) => { double a_142 = (J.N(k_141) * 0.8d);
Val m2_143 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.2d, 8d, 6d), am_126);
_ = J.M(J.Get(m2_143, N.position, ref S[468]), N.set, ref S[469], (Lib.Cos(a_142) * 1.5d), ((-0.4d) + ((J.N(k_141) % 2d) * 0.3d)), (Lib.Sin(a_142) * 1.5d));
_ = J.M(crown_123, N.add, ref S[470], m2_143);
return m2_143;
}));
Val B_128 = J.M(J.Get(p_115, N.prop, ref S[471]), N.clone, ref S[472]);
Val bk_129 = lv_42((Val)new Three.Group(), "year");
_ = J.M(J.Get(bk_129, N.position, ref S[473]), N.copy, ref S[474], B_128);
Val wk_130 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 10517056d, true)));
Val bm_131 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.6d, 0.45d, 0.5d, 10d, 1d, true), wk_130);
_ = J.Set(J.Get(bm_131, N.material, ref S[476]), N.side, ref S[477], Three.DoubleSide);
_ = J.Set(J.Get(bm_131, N.position, ref S[479]), N.y, ref S[480], 0.25d);
_ = J.M(bk_129, N.add, ref S[481], bm_131);
Val bf_132 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(0.45d, 10d), wk_130);
_ = J.Set(J.Get(bf_132, N.rotation, ref S[483]), N.x, ref S[484], ((-Math.PI) / 2d));
_ = J.Set(J.Get(bf_132, N.position, ref S[486]), N.y, ref S[487], 0.05d);
_ = J.M(bk_129, N.add, ref S[488], bf_132);
Val heap_133 = (Val)new Three.Group();
_ = J.Set(J.Get(heap_133, N.position, ref S[490]), N.y, ref S[491], 0.35d);
_ = J.M(bk_129, N.add, ref S[492], heap_133);
{ double k_144 = 0d;
for (; (k_144 < 7d); k_144++) { { double a_145 = (k_144 * 0.9d);
Val m2_146 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.2d, 8d, 6d), (Val)new Three.MeshLambertMaterial(J.O(L3, 14168106d)));
_ = J.M(J.Get(m2_146, N.position, ref S[493]), N.set, ref S[494], (Lib.Cos(a_145) * 0.25d), (((k_144 > 4d) ? 1d : 0d) * 0.2d), (Lib.Sin(a_145) * 0.25d));
_ = J.M(heap_133, N.add, ref S[495], m2_146);
} } }
_ = J.Set(heap_133, N.visible, ref S[496], false);
_ = J.Set(self, N.orch, ref S[497], J.O(L24, T_118, crown_123, leaf_121, bl_124, apples_127, am_126, heap_133, B_128, 0d, (-1d)));
_ = J.M(J.Get(J.Get(G_36, N.year, ref S[498]), N.onSeason, ref S[499]), N.push, ref S[500], J.F1((_16, sea_147) => J.M(self, N.orchard, ref S[501], sea_147)));
}
{ Val p_148 = default(Val);
Val m_149 = default(Val);
Val sd_150 = default(Val);
Val straw_152 = default(Val);
p_148 = J.Get(J.Get(self, N.people, ref S[502]), N.hollis, ref S[503]);
m_149 = J.Get(J.Get(J.Get(G_36, N.voyage, ref S[504]), N.moors, ref S[505]), N.tind, ref S[506]);
sd_150 = J.M((Val)new Three.Vector3((-J.Zn(J.Get(m_149, N.dir, ref S[507]), ref S[508])), 0d, J.X(J.Get(m_149, N.dir, ref S[509]), ref S[510])), N.multiplyScalar, ref S[511], J.Get(J.Get(p_148, N.d, ref S[512]), N.side, ref S[513]));
Val F_151 = J.Get(J.Get(G_36, N.state, ref S[514]), N.folk, ref S[515]);
_ = J.Set(F_151, N.hives, ref S[517], (J.T(out Val t48, J.Get(F_151, N.hives, ref S[516])) ? t48 : J.A(0d, 0d, 0d)));
straw_152 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 13148240d, true)));
_ = J.Set(self, N.hives, ref S[555], J.M(J.A(J.A(6d, (-9d)), J.A(11d, (-3d)), J.A(5d, 2d)), N.map, ref S[518], J.F2((_17, p17_0, i_155) => { Val a_153 = J.At(p17_0, 0d);
Val b_154 = J.At(p17_0, 1d);
Val h_156 = J.M(J.M(J.M(J.Get(p_148, N.pos, ref S[519]), N.clone, ref S[520]), N.addScaledVector, ref S[521], sd_150, a_153), N.addScaledVector, ref S[522], J.Get(m_149, N.dir, ref S[523]), b_154);
_ = J.Set(h_156, N.y, ref S[527], M_world.groundAt_145(J.Xn(h_156, ref S[524]), J.Zn(h_156, ref S[525]), (J.Yn(h_156, ref S[526]) + 6d)));
Val g_157 = lv_42((Val)new Three.Group(), "tind");
_ = J.M(J.Get(g_157, N.position, ref S[528]), N.copy, ref S[529], h_156);
Val stump_158 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.55d, 0.65d, 0.9d, 7d), wood_41);
_ = J.Set(J.Get(stump_158, N.position, ref S[531]), N.y, ref S[532], 0.45d);
_ = J.M(g_157, N.add, ref S[533], stump_158);
{ double k_161 = 0d;
for (; (k_161 < 5d); k_161++) { { Val ring_162 = (Val)new Three.Mesh((Val)new Three.TorusGeometry((0.75d - (k_161 * 0.13d)), 0.17d, 5d, 12d), straw_152);
_ = J.Set(J.Get(ring_162, N.rotation, ref S[535]), N.x, ref S[536], (Math.PI / 2d));
_ = J.Set(J.Get(ring_162, N.position, ref S[538]), N.y, ref S[539], (1.05d + (k_161 * 0.25d)));
_ = J.M(g_157, N.add, ref S[540], ring_162);
} } }
Val door_159 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(0.16d, 8d), (Val)new Three.MeshBasicMaterial(J.O(L3, 1708552d)));
_ = J.M(J.Get(door_159, N.position, ref S[541]), N.set, ref S[542], 0d, 1.05d, 0.8d);
_ = J.M(g_157, N.add, ref S[543], door_159);
Val glow_160 = M_fx.glowSprite_24((Val)(16765024d), 0.01d, 0.8d);
_ = J.Set(J.Get(glow_160, N.position, ref S[545]), N.y, ref S[546], 1.4d);
_ = J.M(g_157, N.add, ref S[547], glow_160);
_ = J.M(M_world.colliders_155, N.push, ref S[548], J.O(L10, J.X(h_156, ref S[549]), J.Z(h_156, ref S[550]), 0.8d, (J.Yn(h_156, ref S[551]) + 2.2d)));
return J.O(L25, i_155, J.M(J.M(h_156, N.clone, ref S[552]), N.setY, ref S[553], (J.Yn(h_156, ref S[554]) + 1.3d)), g_157, glow_160);
})));
}
{ Val P0_163 = default(Val);
Val perp_165 = default(Val);
Val pot_166 = default(Val);
Val leaf_167 = default(Val);
Val thornM_168 = default(Val);
P0_163 = J.Get(J.Get(J.Get(self, N.people, ref S[556]), N.tamsin, ref S[557]), N.prop, ref S[558]);
Val side_164 = J.M(J.M(J.M(J.M(P0_163, N.clone, ref S[559]), N.sub, ref S[560], J.Get(J.Get(J.Get(self, N.people, ref S[561]), N.tamsin, ref S[562]), N.pos, ref S[563])), N.setY, ref S[564], 0d), N.normalize, ref S[565]);
perp_165 = (Val)new Three.Vector3((-J.Zn(side_164, ref S[566])), 0d, J.X(side_164, ref S[567]));
pot_166 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 11558970d, true)));
leaf_167 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 5943360d, true)));
thornM_168 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 4860474d, true)));
_ = J.Set(self, N.pots, ref S[609], J.M(J.A((-1d), 0d, 1d), N.map, ref S[568], J.F1((_18, k_169) => { Val p_170 = J.M(J.M(P0_163, N.clone, ref S[569]), N.addScaledVector, ref S[570], perp_165, (J.N(k_169) * 1.8d));
_ = J.Set(p_170, N.y, ref S[574], M_world.groundAt_145(J.Xn(p_170, ref S[571]), J.Zn(p_170, ref S[572]), (J.Yn(p_170, ref S[573]) + 4d)));
Val g_171 = lv_42((Val)new Three.Group(), "bloom");
_ = J.M(J.Get(g_171, N.position, ref S[575]), N.copy, ref S[576], p_170);
Val m_172 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.45d, 0.32d, 0.6d, 8d), pot_166);
_ = J.Set(J.Get(m_172, N.position, ref S[578]), N.y, ref S[579], 0.3d);
_ = J.M(g_171, N.add, ref S[580], m_172);
Val sprout_173 = (Val)new Three.Group();
_ = J.Set(J.Get(sprout_173, N.position, ref S[582]), N.y, ref S[583], 0.6d);
_ = J.M(g_171, N.add, ref S[584], sprout_173);
Val st_174 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.05d, 0.07d, 1d, 5d), leaf_167);
_ = J.Set(J.Get(st_174, N.position, ref S[586]), N.y, ref S[587], 0.5d);
_ = J.M(sprout_173, N.add, ref S[588], st_174);
{ double i_176 = 0d;
for (; (i_176 < 3d); i_176++) { { Val l_177 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.28d, 6d, 4d), leaf_167);
_ = J.M(J.Get(l_177, N.scale, ref S[589]), N.set, ref S[590], 1d, 0.3d, 0.6d);
_ = J.M(J.Get(l_177, N.position, ref S[591]), N.set, ref S[592], (Lib.Cos((i_176 * 2.1d)) * 0.25d), (0.4d + (i_176 * 0.25d)), (Lib.Sin((i_176 * 2.1d)) * 0.25d));
_ = J.M(sprout_173, N.add, ref S[593], l_177);
} } }
_ = J.M(J.Get(sprout_173, N.scale, ref S[594]), N.setScalar, ref S[595], 0.15d);
Val thorns_175 = Val.Null;
if (J.Eq(k_169, (Val)(0d))) { _ = (thorns_175 = (Val)new Three.Group());
{ double i_178 = 0d;
for (; (i_178 < 6d); i_178++) { { Val t_179 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.1d, 0.9d, 4d), thornM_168);
_ = J.M(J.Get(t_179, N.position, ref S[596]), N.set, ref S[597], (Lib.Cos(i_178) * 0.3d), 0.9d, (Lib.Sin(i_178) * 0.3d));
_ = J.M(J.Get(t_179, N.rotation, ref S[598]), N.set, ref S[599], (Lib.Sin(i_178) * 0.5d), 0d, (Lib.Cos(i_178) * 0.5d));
_ = J.M(thorns_175, N.add, ref S[600], t_179);
} } }
_ = J.M(g_171, N.add, ref S[601], thorns_175);
}
_ = J.M(M_world.colliders_155, N.push, ref S[602], J.O(L10, J.X(p_170, ref S[603]), J.Z(p_170, ref S[604]), 0.45d, (J.Yn(p_170, ref S[605]) + 0.6d)));
return J.O(L26, J.M(J.M(p_170, N.clone, ref S[606]), N.setY, ref S[607], (J.Yn(p_170, ref S[608]) + 0.6d)), sprout_173, thorns_175, false, 0d);
})));
}
{ Val P0_180 = default(Val);
Val rod_181 = default(Val);
P0_180 = J.Get(J.Get(J.Get(self, N.people, ref S[610]), N.luma, ref S[611]), N.prop, ref S[612]);
rod_181 = (Val)new Three.MeshLambertMaterial(J.O(L3, 5921392d));
_ = J.Set(self, N.mlamps, ref S[641], J.M(J.A(0d, 1d, 2d), N.map, ref S[613], J.F1((_19, i_182) => { double a_183 = ((J.N(i_182) / 3d) * 6.283d);
Val p_184 = J.M(J.M(P0_180, N.clone, ref S[614]), N.add, ref S[615], (Val)new Three.Vector3((Lib.Cos(a_183) * 3.2d), 0d, (Lib.Sin(a_183) * 3.2d)));
_ = J.Set(p_184, N.y, ref S[619], M_world.groundAt_145(J.Xn(p_184, ref S[616]), J.Zn(p_184, ref S[617]), (J.Yn(p_184, ref S[618]) + 4d)));
Val g_185 = lv_42((Val)new Three.Group(), "moon");
_ = J.M(J.Get(g_185, N.position, ref S[620]), N.copy, ref S[621], p_184);
Val pole_186 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.07d, 0.09d, 2d, 6d), rod_181);
_ = J.Set(J.Get(pole_186, N.position, ref S[623]), N.y, ref S[624], 1d);
_ = J.M(g_185, N.add, ref S[625], pole_186);
Val bulb_187 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.3d), (Val)new Three.MeshBasicMaterial(J.O(L3, 3816016d)));
_ = J.Set(J.Get(bulb_187, N.position, ref S[627]), N.y, ref S[628], 2.2d);
_ = J.M(g_185, N.add, ref S[629], bulb_187);
Val glow_188 = M_fx.glowSprite_24((Val)(13162751d), 0.01d, 0.8d);
_ = J.Set(J.Get(glow_188, N.position, ref S[631]), N.y, ref S[632], 2.2d);
_ = J.M(g_185, N.add, ref S[633], glow_188);
_ = J.M(M_world.colliders_155, N.push, ref S[634], J.O(L10, J.X(p_184, ref S[635]), J.Z(p_184, ref S[636]), 0.2d, (J.Yn(p_184, ref S[637]) + 2d)));
return J.O(L27, J.M(J.M(p_184, N.clone, ref S[638]), N.setY, ref S[639], (J.Yn(p_184, ref S[640]) + 2.2d)), bulb_187, glow_188, 0d);
})));
}
{ Val P0_189 = default(Val);
Val sand_190 = default(Val);
Val wood2_191 = default(Val);
P0_189 = J.Get(J.Get(J.Get(self, N.people, ref S[642]), N.sef, ref S[643]), N.prop, ref S[644]);
sand_190 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 14727288d, true)));
wood2_191 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 8015920d, true)));
_ = J.Set(self, N.drifts, ref S[662], J.M(J.A(0d, 1d, 2d), N.map, ref S[645], J.F1((_20, i_192) => { double a_193 = ((J.N(i_192) * 2.1d) + 0.4d);
Val p_194 = J.M(J.M(P0_189, N.clone, ref S[646]), N.add, ref S[647], (Val)new Three.Vector3((Lib.Cos(a_193) * 3.4d), 0d, (Lib.Sin(a_193) * 3.4d)));
_ = J.Set(p_194, N.y, ref S[651], M_world.groundAt_145(J.Xn(p_194, ref S[648]), J.Zn(p_194, ref S[649]), (J.Yn(p_194, ref S[650]) + 4d)));
Val g_195 = lv_42((Val)new Three.Group(), "dune");
_ = J.M(J.Get(g_195, N.position, ref S[652]), N.copy, ref S[653], p_194);
Val chest_196 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1d, 0.7d, 0.7d), wood2_191);
_ = J.Set(J.Get(chest_196, N.position, ref S[655]), N.y, ref S[656], 0.35d);
_ = J.M(g_195, N.add, ref S[657], chest_196);
Val heap_197 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(1.4d, 10d, 6d, 0d, 6.283d, 0d, 1.5d), sand_190);
_ = J.Set(J.Get(heap_197, N.scale, ref S[659]), N.y, ref S[660], 0.8d);
_ = J.M(g_195, N.add, ref S[661], heap_197);
return J.O(L28, p_194, heap_197, 0d);
})));
}
{ Val P0_198 = default(Val);
Val box_199 = default(Val);
Val sprout_200 = default(Val);
P0_198 = J.Get(J.Get(J.Get(self, N.people, ref S[663]), N.corra, ref S[664]), N.prop, ref S[665]);
box_199 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 6967360d, true)));
sprout_200 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 5943370d, true)));
_ = J.Set(self, N.planters, ref S[708], J.M(J.A(0d, 1d, 2d), N.map, ref S[666], J.F1((_21, i_201) => { double a_202 = ((J.N(i_201) * 2.1d) + 1d);
Val p_203 = J.M(J.M(P0_198, N.clone, ref S[667]), N.add, ref S[668], (Val)new Three.Vector3((Lib.Cos(a_202) * 4.5d), 0d, (Lib.Sin(a_202) * 4.5d)));
_ = J.Set(p_203, N.y, ref S[672], M_world.groundAt_145(J.Xn(p_203, ref S[669]), J.Zn(p_203, ref S[670]), (J.Yn(P0_198, ref S[671]) + 4d)));
if (!(J.Yn(p_203, ref S[675]) > (J.Yn(P0_198, ref S[676]) - 3d))) { _ = J.Set(p_203, N.x, ref S[680], (J.Xn(P0_198, ref S[677]) + ((J.Xn(M_world.STORM_45, ref S[678]) - J.Xn(P0_198, ref S[679])) * 0.24d)));
_ = J.Set(p_203, N.z, ref S[684], (J.Zn(P0_198, ref S[681]) + ((J.Zn(M_world.STORM_45, ref S[682]) - J.Zn(P0_198, ref S[683])) * 0.24d)));
_ = J.Set(p_203, N.y, ref S[688], M_world.groundAt_145(J.Xn(p_203, ref S[685]), J.Zn(p_203, ref S[686]), (J.Yn(P0_198, ref S[687]) + 6d)));
}
Val g_204 = lv_42((Val)new Three.Group(), "storm");
_ = J.M(J.Get(g_204, N.position, ref S[689]), N.copy, ref S[690], p_203);
Val b_205 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.6d, 0.6d, 1d), box_199);
_ = J.Set(J.Get(b_205, N.position, ref S[692]), N.y, ref S[693], 0.3d);
_ = J.M(g_204, N.add, ref S[694], b_205);
Val sp_206 = (Val)new Three.Group();
_ = J.Set(J.Get(sp_206, N.position, ref S[696]), N.y, ref S[697], 0.6d);
_ = J.M(g_204, N.add, ref S[698], sp_206);
{ double k_207 = 0d;
for (; (k_207 < 4d); k_207++) { { Val l_208 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.18d, 0.9d, 5d), sprout_200);
_ = J.M(J.Get(l_208, N.position, ref S[699]), N.set, ref S[700], ((k_207 - 1.5d) * 0.35d), 0.4d, 0d);
_ = J.M(sp_206, N.add, ref S[701], l_208);
} } }
_ = J.M(J.Get(sp_206, N.scale, ref S[702]), N.setScalar, ref S[703], 0.15d);
_ = J.M(M_world.colliders_155, N.push, ref S[704], J.O(L10, J.X(p_203, ref S[705]), J.Z(p_203, ref S[706]), 0.8d, (J.Yn(p_203, ref S[707]) + 0.6d)));
return J.O(L29, p_203, sp_206, false);
})));
}
{ Val P0_209 = default(Val);
P0_209 = J.Get(J.Get(J.Get(self, N.people, ref S[709]), N.iris, ref S[710]), N.prop, ref S[711]);
_ = J.Set(self, N.irises, ref S[740], J.M(J.A(0d, 1d, 2d), N.map, ref S[712], J.F1((_22, i_210) => { double a_211 = ((J.N(i_210) * 2.1d) + 0.6d);
Val p_212 = J.M(J.M(P0_209, N.clone, ref S[713]), N.add, ref S[714], (Val)new Three.Vector3((Lib.Cos(a_211) * 3d), 0d, (Lib.Sin(a_211) * 3d)));
_ = J.Set(p_212, N.y, ref S[718], M_world.groundAt_145(J.Xn(p_212, ref S[715]), J.Zn(p_212, ref S[716]), (J.Yn(p_212, ref S[717]) + 4d)));
Val g_213 = lv_42((Val)new Three.Group(), "prism");
_ = J.M(J.Get(g_213, N.position, ref S[719]), N.copy, ref S[720], p_212);
Val base_214 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.45d, 0.55d, 0.5d, 6d), stone_40);
_ = J.Set(J.Get(base_214, N.position, ref S[722]), N.y, ref S[723], 0.25d);
_ = J.M(g_213, N.add, ref S[724], base_214);
Val mat_215 = (Val)new Three.MeshLambertMaterial(J.O(L30, J.Get(IRIS_COL_18, N.none, ref S[725]), 1050648d, true));
Val gem_216 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.55d, 0d), mat_215);
_ = J.Set(J.Get(gem_216, N.position, ref S[727]), N.y, ref S[728], 1.2d);
_ = J.Set(J.Get(gem_216, N.scale, ref S[730]), N.y, ref S[731], 1.6d);
_ = J.M(g_213, N.add, ref S[732], gem_216);
_ = J.M(M_world.colliders_155, N.push, ref S[733], J.O(L10, J.X(p_212, ref S[734]), J.Z(p_212, ref S[735]), 0.5d, (J.Yn(p_212, ref S[736]) + 0.5d)));
return J.O(L31, J.M(J.M(p_212, N.clone, ref S[737]), N.setY, ref S[738], (J.Yn(p_212, ref S[739]) + 1.2d)), gem_216, mat_215, "none");
})));
}
{ Val bronze_220 = default(Val);
Val P0_217 = J.Get(J.Get(J.Get(self, N.people, ref S[741]), N.wynn, ref S[742]), N.prop, ref S[743]);
Val C_218 = M_world.P_148((Val)("echo"), 0d, 0d, 0d);
Val toC_219 = J.M(J.M(J.M(J.M(C_218, N.clone, ref S[744]), N.sub, ref S[745], P0_217), N.setY, ref S[746], 0d), N.normalize, ref S[747]);
bronze_220 = (Val)new Three.MeshLambertMaterial(J.O(L30, 11569738d, 1708038d, true));
Val bell_221(Val p_223) { _ = J.Set(p_223, N.y, ref S[751], M_world.groundAt_145(J.Xn(p_223, ref S[748]), J.Zn(p_223, ref S[749]), (J.Yn(p_223, ref S[750]) + 6d)));
Val g_224 = lv_42((Val)new Three.Group(), "echo");
_ = J.M(J.Get(g_224, N.position, ref S[752]), N.copy, ref S[753], p_223);
{ Arr t66 = (kept121 ??= J.It(J.A((-1d), 1d))); for (int it66 = 0; it66 < t66.n; it66++) { Val sd_227 = t66.a[it66];
{ Val post_228 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.3d, 3.2d, 0.3d), wood_41);
_ = J.M(J.Get(post_228, N.position, ref S[754]), N.set, ref S[755], (J.N(sd_227) * 1.1d), 1.6d, 0d);
_ = J.M(g_224, N.add, ref S[756], post_228);
} } }
Val beam_225 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.6d, 0.3d, 0.4d), wood_41);
_ = J.Set(J.Get(beam_225, N.position, ref S[758]), N.y, ref S[759], 3.2d);
_ = J.M(g_224, N.add, ref S[760], beam_225);
Val b_226 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.35d, 0.8d, 1.1d, 12d, 1d, true), bronze_220);
_ = J.Set(J.Get(b_226, N.position, ref S[762]), N.y, ref S[763], 2.4d);
_ = J.M(g_224, N.add, ref S[764], b_226);
_ = J.M(M_world.colliders_155, N.push, ref S[765], J.O(L10, J.X(p_223, ref S[766]), J.Z(p_223, ref S[767]), 1.2d, (J.Yn(p_223, ref S[768]) + 3.3d)));
return J.O(L32, p_223, J.M(J.M(p_223, N.clone, ref S[769]), N.setY, ref S[770], (J.Yn(p_223, ref S[771]) + 2.4d)), b_226, 0d, 0d);
}
_ = J.Set(self, N.bells, ref S[776], J.A(bell_221(J.M(J.M(P0_217, N.clone, ref S[772]), N.addScaledVector, ref S[773], toC_219, 3d)), bell_221(J.M(J.M(P0_217, N.clone, ref S[774]), N.addScaledVector, ref S[775], toC_219, 40d))));
Val sp_222 = J.M(J.M(J.M(P0_217, N.clone, ref S[777]), N.addScaledVector, ref S[778], toC_219, (-2.5d)), N.add, ref S[779], J.M((Val)new Three.Vector3((-J.Zn(toC_219, ref S[780])), 0d, J.X(toC_219, ref S[781])), N.multiplyScalar, ref S[782], 2.5d));
_ = J.Set(sp_222, N.y, ref S[786], M_world.groundAt_145(J.Xn(sp_222, ref S[783]), J.Zn(sp_222, ref S[784]), (J.Yn(sp_222, ref S[785]) + 6d)));
_ = J.M(J.Get(J.Get(self, N.G, ref S[787]), N.echo, ref S[788]), N.addStone, ref S[789], sp_222);
}
{ Val P0_229 = default(Val);
P0_229 = J.Get(J.Get(J.Get(self, N.people, ref S[790]), N.fennel, ref S[791]), N.prop, ref S[792]);
Val wk_230 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 10517066d, true)));
Val g_231 = lv_42((Val)new Three.Group(), "cap");
_ = J.M(J.Get(g_231, N.position, ref S[793]), N.copy, ref S[794], P0_229);
Val bk_232 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.8d, 0.6d, 0.8d, 10d, 1d, true), wk_230);
_ = J.Set(J.Get(bk_232, N.position, ref S[796]), N.y, ref S[797], 0.4d);
_ = J.M(g_231, N.add, ref S[798], bk_232);
_ = J.M(M_world.colliders_155, N.push, ref S[799], J.O(L10, J.X(P0_229, ref S[800]), J.Z(P0_229, ref S[801]), 0.8d, (J.Yn(P0_229, ref S[802]) + 0.8d)));
_ = J.Set(self, N.basket, ref S[803], P0_229);
_ = J.Set(self, N.fcaps, ref S[814], J.M(J.A(0d, 1d, 2d), N.map, ref S[804], J.F1((_24, i_233) => { double a_234 = ((J.N(i_233) * 2.094d) + 0.5d);
Val p_235 = J.M(J.M(P0_229, N.clone, ref S[805]), N.add, ref S[806], (Val)new Three.Vector3((Lib.Cos(a_234) * 4.2d), 0d, (Lib.Sin(a_234) * 4.2d)));
_ = J.Set(p_235, N.y, ref S[810], M_world.groundAt_145(J.Xn(p_235, ref S[807]), J.Zn(p_235, ref S[808]), (J.Yn(p_235, ref S[809]) + 4d)));
return J.M(J.Get(J.Get(self, N.G, ref S[811]), N.cap, ref S[812]), N.addShroom, ref S[813], p_235, 1d);
})));
}
{ Val P0_236 = default(Val);
Val post_237 = default(Val);
Val S_238 = default(Val);
P0_236 = J.Get(J.Get(J.Get(self, N.people, ref S[815]), N.coral, ref S[816]), N.prop, ref S[817]);
post_237 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 6982286d, true)));
S_238 = J.Get(J.Get(J.Get(self, N.G, ref S[818]), N.state, ref S[819]), N.folk, ref S[820]);
_ = J.Set(S_238, N.chimes, ref S[822], (J.T(out Val t70, J.Get(S_238, N.chimes, ref S[821])) ? t70 : J.A(0d, 0d, 0d)));
_ = J.Set(self, N.chimes, ref S[860], J.M(J.A(0d, 1d, 2d), N.map, ref S[823], J.F1((_25, i_239) => { double a_240 = ((J.N(i_239) * 2.094d) + 0.3d);
Val c_241 = J.M(J.M(P0_236, N.clone, ref S[824]), N.add, ref S[825], (Val)new Three.Vector3((Lib.Cos(a_240) * 5.5d), 0d, (Lib.Sin(a_240) * 5.5d)));
_ = J.Set(c_241, N.y, ref S[829], M_world.groundAt_145(J.Xn(c_241, ref S[826]), J.Zn(c_241, ref S[827]), (J.Yn(c_241, ref S[828]) + 4d)));
Val g_242 = lv_42((Val)new Three.Group(), "bub");
_ = J.M(J.Get(g_242, N.position, ref S[830]), N.copy, ref S[831], c_241);
Val p_243 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.14d, 0.18d, 7.4d, 6d), post_237);
_ = J.Set(J.Get(p_243, N.position, ref S[833]), N.y, ref S[834], 3.7d);
_ = J.M(g_242, N.add, ref S[835], p_243);
_ = J.M(M_world.colliders_155, N.push, ref S[836], J.O(L10, J.X(c_241, ref S[837]), J.Z(c_241, ref S[838]), 0.3d, (J.Yn(c_241, ref S[839]) + 7.4d)));
Val bell_244 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.6d, 1.1d, 10d, 1d, true), (Val)new Three.MeshLambertMaterial(J.O(L33, (J.T(J.GetK(J.Get(S_238, N.chimes, ref S[840]), i_239)) ? 10152191d : 9080984d), (J.T(J.GetK(J.Get(S_238, N.chimes, ref S[841]), i_239)) ? 2779776d : 0d), Three.DoubleSide)));
_ = J.Set(J.Get(bell_244, N.position, ref S[843]), N.y, ref S[844], 6.3d);
_ = J.M(g_242, N.add, ref S[845], bell_244);
Val at_245 = J.M(J.M(c_241, N.clone, ref S[846]), N.setY, ref S[847], (J.Yn(c_241, ref S[848]) + 6.3d));
Val wp_246 = J.M(J.M(c_241, N.clone, ref S[849]), N.add, ref S[850], (Val)new Three.Vector3((Lib.Cos(a_240) * 4.2d), 0d, (Lib.Sin(a_240) * 4.2d)));
_ = J.Set(wp_246, N.y, ref S[854], M_world.groundAt_145(J.Xn(wp_246, ref S[851]), J.Zn(wp_246, ref S[852]), (J.Yn(wp_246, ref S[853]) + 4d)));
return J.O(L34, i_239, at_245, bell_244, J.M(J.Get(J.Get(self, N.G, ref S[855]), N.bub, ref S[856]), N.addWell, ref S[857], wp_246, ((J.Yn(at_245, ref S[858]) - J.Yn(wp_246, ref S[859])) - 1.8d)));
})));
}
{ Val T_247 = J.Get(J.Get(self, N.G, ref S[861]), N.tee, ref S[862]);
Val P0_248 = J.Get(J.Get(J.Get(self, N.people, ref S[863]), N.quill, ref S[864]), N.prop, ref S[865]);
Val side_249 = J.M(J.M(J.M(J.M(P0_248, N.clone, ref S[866]), N.sub, ref S[867], J.Get(J.Get(J.Get(self, N.people, ref S[868]), N.quill, ref S[869]), N.pos, ref S[870])), N.setY, ref S[871], 0d), N.normalize, ref S[872]);
Val along_250 = (Val)new Three.Vector3((-J.Zn(side_249, ref S[873])), 0d, J.X(side_249, ref S[874]));
_ = J.Set(self, N.qsc, ref S[879], J.M(T_247, N.addScale, ref S[875], J.M(T_247, N.pivotOver, ref S[876], J.M(J.M(P0_248, N.clone, ref S[877]), N.addScaledVector, ref S[878], side_249, 2.5d)), along_250, J.O(L35, J.A(4d, 0d))));
_ = J.Set(self, N.qT, ref S[880], 0d);
Val sack_251 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.85d, 10d, 8d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 14734512d, true))));
_ = J.M(J.Get(sack_251, N.scale, ref S[881]), N.set, ref S[882], 1d, 1.15d, 1d);
_ = J.Set(J.Get(sack_251, N.position, ref S[884]), N.y, ref S[885], 0.85d);
_ = J.M(J.Get(J.At(J.Get(J.Get(self, N.qsc, ref S[886]), N.pans, ref S[887]), 0d), N.g, ref S[888]), N.add, ref S[889], sack_251);
}
{ Val B_254 = default(Val);
Val dir_255 = default(Val);
Val sd_256 = default(Val);
Val L_258 = default(Val);
Val pinM_259 = default(Val);
Val bandM_260 = default(Val);
Val Rl_252 = J.Get(J.Get(self, N.G, ref S[890]), N.roll, ref S[891]);
Val A_253 = M_world.P_148((Val)("roll"), 20d, 26d, 0d);
B_254 = M_world.P_148((Val)("roll"), 30d, 16d, 0d);
dir_255 = J.M(J.M(J.M(J.M(B_254, N.clone, ref S[892]), N.sub, ref S[893], A_253), N.setY, ref S[894], 0d), N.normalize, ref S[895]);
sd_256 = (Val)new Three.Vector3((-J.Zn(dir_255, ref S[896])), 0d, J.X(dir_255, ref S[897]));
double len_257 = Lib.Hypot((J.Xn(B_254, ref S[898]) - J.Xn(A_253, ref S[899])), (J.Zn(B_254, ref S[900]) - J.Zn(A_253, ref S[901])));
_ = J.Set(A_253, N.y, ref S[905], M_world.groundAt_145(J.Xn(A_253, ref S[902]), J.Zn(A_253, ref S[903]), (J.Yn(A_253, ref S[904]) + 6d)));
_ = J.Set(B_254, N.y, ref S[909], M_world.groundAt_145(J.Xn(B_254, ref S[906]), J.Zn(B_254, ref S[907]), (J.Yn(B_254, ref S[908]) + 6d)));
L_258 = J.Set(self, N.lane, ref S[911], J.O(L36, J.M(Rl_252, N.addBoulder, ref S[910], A_253, J.O(L37, true)), J.A(), dir_255, 0d, B_254));
{ Arr t74 = (kept122 ??= J.It(J.A((-1d), 1d))); for (int it74 = 0; it74 < t74.n; it74++) { Val e_261 = t74.a[it74];
{ { double k_262 = 0d;
for (; (k_262 < 8d); k_262++) { { Val q_263 = J.M(J.M(J.M(A_253, N.clone, ref S[912]), N.addScaledVector, ref S[913], dir_255, (((k_262 + 0.5d) * len_257) / 8d)), N.addScaledVector, ref S[914], sd_256, (J.N(e_261) * 2.4d));
_ = J.Set(q_263, N.y, ref S[918], M_world.groundAt_145(J.Xn(q_263, ref S[915]), J.Zn(q_263, ref S[916]), (J.Yn(q_263, ref S[917]) + 4d)));
Val r_264 = lv_42((Val)new Three.Mesh((Val)new Three.BoxGeometry(0.25d, 0.25d, ((len_257 / 8d) + 0.05d)), wood_41), "roll");
_ = J.M(J.M(J.Get(r_264, N.position, ref S[919]), N.copy, ref S[920], q_263), N.setY, ref S[921], (J.Yn(q_263, ref S[922]) + 0.12d));
_ = J.Set(J.Get(r_264, N.rotation, ref S[926]), N.y, ref S[927], Lib.Atan2(J.Xn(dir_255, ref S[924]), J.Zn(dir_255, ref S[925])));
} } }
} } }
pinM_259 = (Val)new Three.MeshLambertMaterial(J.O(L3, 15789280d));
bandM_260 = (Val)new Three.MeshLambertMaterial(J.O(L3, 12599344d));
_ = J.M(J.A(J.A(0d), J.A((-0.6d), 0.6d), J.A((-1.2d), 0d, 1.2d)), N.forEach, ref S[928], J.F2((_26, row_265, ri_266) => J.M(row_265, N.forEach, ref S[929], J.F1((_27, o_267) => { Val h_268 = J.M(J.M(J.M(B_254, N.clone, ref S[930]), N.addScaledVector, ref S[931], dir_255, (J.N(ri_266) * 1d)), N.addScaledVector, ref S[932], sd_256, o_267);
_ = J.Set(h_268, N.y, ref S[936], M_world.groundAt_145(J.Xn(h_268, ref S[933]), J.Zn(h_268, ref S[934]), (J.Yn(h_268, ref S[935]) + 4d)));
Val g_269 = lv_42((Val)new Three.Group(), "roll");
_ = J.M(J.Get(g_269, N.position, ref S[937]), N.copy, ref S[938], h_268);
Val body_270 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.16d, 0.26d, 1.2d, 8d), pinM_259);
_ = J.Set(J.Get(body_270, N.position, ref S[940]), N.y, ref S[941], 0.6d);
_ = J.M(g_269, N.add, ref S[942], body_270);
Val band_271 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.19d, 0.2d, 0.14d, 8d), bandM_260);
_ = J.Set(J.Get(band_271, N.position, ref S[944]), N.y, ref S[945], 0.95d);
_ = J.M(g_269, N.add, ref S[946], band_271);
_ = J.M(J.Get(L_258, N.pins, ref S[947]), N.push, ref S[948], J.O(L38, g_269, h_268, true, (Val)new Three.Vector3(), 0d));
return default(Val);
}))));
_ = J.Set(self, N.laneT, ref S[949], 0d);
}
_ = J.Set(self, N.moth, ref S[950], Val.Null);
_ = J.Set(self, N.mothT, ref S[951], 40d);
return default(Val);
}
public static Val Folk_20_knockPin(Val self, Val q_272, Val v_273) { _ = J.Set(q_272, N.up, ref S[952], false);
_ = J.Set(q_272, N.t, ref S[953], 0d);
_ = J.M(J.Get(q_272, N.vel, ref S[954]), N.set, ref S[955], ((J.Xn(v_273, ref S[956]) * 0.7d) + ((Lib.Random() - 0.5d) * 3d)), (3d + (Lib.Random() * 2d)), ((J.Zn(v_273, ref S[957]) * 0.7d) + ((Lib.Random() - 0.5d) * 3d)));
_ = M_audio.sfx_20((Val)("clang"), default(Val));
return default(Val);
}
public static Val Folk_20_updateLane(Val self, Val dt_274) { Val L_275 = J.Get(self, N.lane, ref S[958]);
Val b_276 = J.Get(L_275, N.b, ref S[959]);
Val G_277 = J.Get(self, N.G, ref S[960]);
double sp_278 = Lib.Hypot(J.Xn(J.Get(b_276, N.vel, ref S[961]), ref S[962]), J.Zn(J.Get(b_276, N.vel, ref S[963]), ref S[964]));
{ Arr t78 = J.It(J.Get(L_275, N.pins, ref S[965])); for (int it78 = 0; it78 < t78.n; it78++) { Val q_280 = t78.a[it78];
{ if (J.T(J.Get(q_280, N.up, ref S[966]))) { if ((((sp_278 > 1d) && !J.Eq(J.Get(b_276, N.state, ref S[967]), (Val)("gone"))) && (Lib.Hypot((J.Xn(J.Get(b_276, N.pos, ref S[976]), ref S[977]) - J.Xn(J.Get(q_280, N.home, ref S[978]), ref S[979])), (J.Zn(J.Get(b_276, N.pos, ref S[980]), ref S[981]) - J.Zn(J.Get(q_280, N.home, ref S[982]), ref S[983]))) < (1.5d + 0.4d)))) { _ = J.M(self, N.knockPin, ref S[984], q_280, J.Get(b_276, N.vel, ref S[985]));
}
continue;
}
_ = J.Set(q_280, N.t, ref S[987], J.Add(J.Get(q_280, N.t, ref S[986]), dt_274));
if ((J.N(J.Get(q_280, N.t, ref S[989])) < 0.6d)) { { Arr t79 = J.It(J.Get(L_275, N.pins, ref S[990])); for (int it79 = 0; it79 < t79.n; it79++) { Val o_282 = t79.a[it79];
{ if ((J.T(J.Get(o_282, N.up, ref S[991])) && (Lib.Hypot((J.Xn(J.Get(o_282, N.home, ref S[1002]), ref S[1003]) - J.Xn(J.Get(J.Get(q_280, N.g, ref S[1004]), N.position, ref S[1005]), ref S[1006])), (J.Zn(J.Get(o_282, N.home, ref S[1007]), ref S[1008]) - J.Zn(J.Get(J.Get(q_280, N.g, ref S[1009]), N.position, ref S[1010]), ref S[1011]))) < 1.15d))) { _ = J.M(self, N.knockPin, ref S[1012], o_282, J.Get(q_280, N.vel, ref S[1013]));
}
} } }
}
double gy_281 = M_world.groundAt_145(J.Xn(J.Get(J.Get(q_280, N.g, ref S[1014]), N.position, ref S[1015]), ref S[1016]), J.Zn(J.Get(J.Get(q_280, N.g, ref S[1017]), N.position, ref S[1018]), ref S[1019]), (J.Yn(J.Get(J.Get(q_280, N.g, ref S[1020]), N.position, ref S[1021]), ref S[1022]) + 1d));
_ = J.Set(J.Tmp(out Val t80, J.Get(q_280, N.vel, ref S[1023])), N.y, ref S[1025], (J.Yn(t80, ref S[1024]) - (20d * J.N(dt_274))));
_ = J.M(J.Get(J.Get(q_280, N.g, ref S[1026]), N.position, ref S[1027]), N.addScaledVector, ref S[1028], J.Get(q_280, N.vel, ref S[1029]), dt_274);
if ((J.Yn(J.Get(J.Get(q_280, N.g, ref S[1033]), N.position, ref S[1034]), ref S[1035]) < gy_281)) { _ = J.Set(J.Get(J.Get(q_280, N.g, ref S[1038]), N.position, ref S[1039]), N.y, ref S[1040], gy_281);
_ = J.M(J.Get(q_280, N.vel, ref S[1041]), N.multiplyScalar, ref S[1042], 0.5d);
_ = J.Set(J.Get(q_280, N.vel, ref S[1044]), N.y, ref S[1045], 0d);
}
_ = J.Set(J.Get(J.Get(q_280, N.g, ref S[1051]), N.rotation, ref S[1052]), N.x, ref S[1053], Lib.Min((Math.PI / 2d), (J.Xn(J.Get(J.Get(q_280, N.g, ref S[1048]), N.rotation, ref S[1049]), ref S[1050]) + (J.N(dt_274) * 8d))));
_ = J.Set(J.Tmp(out Val t84, J.Get(J.Get(q_280, N.g, ref S[1054]), N.rotation, ref S[1055])), N.y, ref S[1059], (J.Yn(t84, ref S[1056]) + (J.N(J.M(J.Get(q_280, N.vel, ref S[1057]), N.length, ref S[1058])) * J.N(dt_274))));
} } }
double down_279 = J.Len(J.M(J.Get(L_275, N.pins, ref S[1060]), N.filter, ref S[1061], J.F1((_30, q_283) => (Val)(!J.T(J.Get(q_283, N.up, ref S[1062]))))));
if (!J.T(down_279)) { return default(Val);
}
if ((down_279 == J.Len(J.Get(L_275, N.pins, ref S[1063])))) { if (!J.T(J.M(self, N.done, ref S[1064], "tobin"))) { _ = J.Set(J.Get(J.Get(J.Get(G_277, N.state, ref S[1068]), N.folk, ref S[1069]), N.talked, ref S[1070]), N.tobin, ref S[1071], 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(L_275, N.end, ref S[1072]), N.clone, ref S[1073]), N.setY, ref S[1074], (J.Yn(J.Get(L_275, N.end, ref S[1075]), ref S[1076]) + 1.5d)), J.O(L39, 70d, 16771232d, 8d, 1.2d, 0.5d, 3d));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(G_277, N.ui, ref S[1077]), N.banner, ref S[1078], "all six", "A strike!", "Tell Tobin");
_ = J.M(self, N.finish, ref S[1079], "tobin");
}
return default(Val);
}
if ((J.Eq(J.Get(b_276, N.state, ref S[1080]), (Val)("gone")) || (sp_278 < 0.1d))) { if ((J.N(J.Set(self, N.laneT, ref S[1084], J.Add(J.Get(self, N.laneT, ref S[1083]), dt_274))) > 2.5d)) { _ = J.Set(self, N.laneT, ref S[1085], 0d);
{ Arr t86 = J.It(J.Get(L_275, N.pins, ref S[1086])); for (int it86 = 0; it86 < t86.n; it86++) { Val q_284 = t86.a[it86];
{ _ = J.Set(q_284, N.up, ref S[1087], true);
_ = J.M(J.Get(J.Get(q_284, N.g, ref S[1088]), N.position, ref S[1089]), N.copy, ref S[1090], J.Get(q_284, N.home, ref S[1091]));
_ = J.M(J.Get(J.Get(q_284, N.g, ref S[1092]), N.rotation, ref S[1093]), N.set, ref S[1094], 0d, 0d, 0d);
} } }
if (!J.Eq(J.Get(b_276, N.state, ref S[1095]), (Val)("gone"))) { _ = J.M(J.Get(G_277, N.roll, ref S[1096]), N.respawn, ref S[1097], b_276);
}
_ = J.M(G_277, N.hintOnce, ref S[1098], "tobin-reset", "The pins stand back up. You need to get all six in one go.", 5d);
}
} else { _ = J.Set(self, N.laneT, ref S[1099], 0d);
}
return default(Val);
}
public static Val Folk_20_irisSet(Val self, Val c_285, Val k_286) { Val G_287 = J.Get(self, N.G, ref S[1100]);
if ((J.T(J.M(self, N.done, ref S[1101], "iris")) || J.Eq(J.Get(c_285, N.kind, ref S[1102]), k_286))) { return default(Val);
}
_ = J.Set(c_285, N.kind, ref S[1103], k_286);
_ = J.M(J.Get(J.Get(c_285, N.mat, ref S[1104]), N.color, ref S[1105]), N.setHex, ref S[1106], J.GetK(IRIS_COL_18, k_286));
_ = J.M(J.Get(J.Get(c_285, N.mat, ref S[1107]), N.emissive, ref S[1108]), N.setHex, ref S[1109], J.M(J.M((Val)new Three.Color(J.GetK(IRIS_COL_18, k_286)), N.multiplyScalar, ref S[1110], 0.35d), N.getHex, ref S[1111]));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.Get(c_285, N.p, ref S[1112]), J.O(L7, 20d, J.GetK(IRIS_COL_18, k_286), 4d, 0.5d, 0.4d));
Val ks_288 = Lib.New_Set(J.M(J.Get(self, N.irises, ref S[1113]), N.map, ref S[1114], J.F1((_32, x_289) => J.Get(x_289, N.kind, ref S[1115]))));
if ((!J.T(J.M(ks_288, N.has, ref S[1116], "none")) && J.Eq(J.Get(ks_288, N.size, ref S[1117]), (Val)(3d)))) { _ = J.Set(J.Get(J.Get(J.Get(G_287, N.state, ref S[1121]), N.folk, ref S[1122]), N.talked, ref S[1123]), N.iris, ref S[1124], 1d);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(self, N.finish, ref S[1125], "iris");
} else if ((J.N(J.Get(ks_288, N.size, ref S[1131])) < (J.Len(J.M(J.Get(self, N.irises, ref S[1132]), N.filter, ref S[1133], J.F1((_34, x_290) => (Val)(!J.Eq(J.Get(x_290, N.kind, ref S[1134]), (Val)("none")))))) + (J.T(J.M(ks_288, N.has, ref S[1135], "none")) ? 1d : 0d)))) { _ = J.M(G_287, N.hintOnce, ref S[1136], "iris-same", "Two of the crystals are the same color. Iris wants three different ones.", 5d);
}

return default(Val);
}
public static Val Folk_20_orchard(Val self, Val sea_291) { Val O_292 = J.Get(self, N.orch, ref S[1137]);
Val G_293 = J.Get(self, N.G, ref S[1138]);
if (((!J.T(O_292) || J.T(J.M(self, N.done, ref S[1139], "aldo"))) || (J.N(J.Get(O_292, N.fall, ref S[1141])) >= 0d))) { return default(Val);
}
Val want_294 = J.GetK(J.A("spring", "summer", "autumn"), J.Get(O_292, N.n, ref S[1142]));
if (J.Eq(sea_291, want_294)) { _ = (J.N(J.Set(O_292, N.n, ref S[1144], J.N(J.Get(O_292, N.n, ref S[1143])) + 1d)) - 1d);
if ((J.N(J.M(J.Get(J.Get(G_293, N.player, ref S[1149]), N.pos, ref S[1150]), N.distanceTo, ref S[1151], J.Get(O_292, N.T, ref S[1152]))) < 40d)) { _ = J.M(J.Get(G_293, N.ui, ref S[1153]), N.hint, ref S[1154], J.GetK(J.A("", "The apple tree blossoms.", "Little green apples!", "The apples blush red, and fall."), J.Get(O_292, N.n, ref S[1155])), 4d);
}
if (J.Eq(J.Get(O_292, N.n, ref S[1156]), (Val)(3d))) { _ = J.Set(O_292, N.fall, ref S[1157], 0d);
}
} else { Val was_295 = J.Get(O_292, N.n, ref S[1158]);
_ = J.Set(O_292, N.n, ref S[1159], (J.Eq(sea_291, (Val)("spring")) ? 1d : 0d));
if ((J.Gt(was_295, J.Get(O_292, N.n, ref S[1161])) && (J.N(J.M(J.Get(J.Get(G_293, N.player, ref S[1166]), N.pos, ref S[1167]), N.distanceTo, ref S[1168], J.Get(O_292, N.T, ref S[1169]))) < 40d))) { _ = J.M(G_293, N.hintOnce, ref S[1170], "aldo-again", "That's the wrong season, so the tree starts again. It needs spring, then summer, then autumn.", 6d);
}
}
return default(Val);
}
public static Val Folk_20_openLily(Val self, Val l_296, Val quiet_297) { _ = J.Set(l_296, N.open, ref S[1171], true);
_ = J.Set(J.Get(l_296, N.bud, ref S[1173]), N.visible, ref S[1174], false);
_ = J.Set(J.Get(l_296, N.fl, ref S[1176]), N.visible, ref S[1177], true);
_ = J.Set(J.Get(J.Get(l_296, N.st, ref S[1180]), N.rotation, ref S[1181]), N.z, ref S[1182], 0d);
if (!J.T(quiet_297)) { _ = M_audio.sfx_20((Val)("tide"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.Get(l_296, N.p, ref S[1183]), J.O(L39, 30d, 15261951d, 4d, 0.7d, 0.4d, 2d));
}
return default(Val);
}
public static Val Folk_20_angry(Val self, Val h_298) { Val G_299 = J.Get(self, N.G, ref S[1184]);
Val F_300 = J.Get(J.Get(G_299, N.state, ref S[1185]), N.folk, ref S[1186]);
_ = J.SetK(J.Get(F_300, N.hives, ref S[1189]), J.Get(h_298, N.i, ref S[1188]), 0d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(h_298, N.pos, ref S[1190]), N.clone, ref S[1191]), J.O(L7, 40d, 16764992d, 7d, 0.8d, 0.3d));
if ((J.N(J.M(J.Get(J.Get(G_299, N.player, ref S[1196]), N.pos, ref S[1197]), N.distanceTo, ref S[1198], J.Get(h_298, N.pos, ref S[1199]))) < 7d)) { _ = J.M(J.Get(G_299, N.player, ref S[1200]), N.hurt, ref S[1201], J.M(J.Get(h_298, N.pos, ref S[1202]), N.clone, ref S[1203]), G_299);
}
_ = J.M(J.Get(G_299, N.ui, ref S[1204]), N.hint, ref S[1205], "You set the hive on fire, and now the bees are furious! Burn the grass nearby and let the wind carry the smoke over.", 6d);
return default(Val);
}
public static Val Folk_20_hivesTick(Val self, Val dt_301) { Val G_302 = J.Get(self, N.G, ref S[1206]);
Val F_303 = J.Get(J.Get(G_302, N.state, ref S[1207]), N.folk, ref S[1208]);
{ Arr t92 = J.It(J.Get(self, N.hives, ref S[1209])); for (int it92 = 0; it92 < t92.n; it92++) { Val h_304 = t92.a[it92];
{ Val on_305 = (J.T(out Val t93, J.GetK(J.Get(F_303, N.hives, ref S[1210]), J.Get(h_304, N.i, ref S[1211]))) ? t93 : J.M(self, N.done, ref S[1212], "hollis"));
_ = J.M(J.Get(J.Get(h_304, N.glow, ref S[1213]), N.scale, ref S[1214]), N.setScalar, ref S[1215], (J.T(on_305) ? (1.6d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(G_302, N.time, ref S[1216])) * 3d)), J.Get(h_304, N.i, ref S[1217])))) * 0.3d)) : 0.01d));
if ((!J.T(on_305) && (Lib.Random() < (J.N(dt_301) * 14d)))) { _ = M_fx.spawn_19(J.M(v3f_16, N.set, ref S[1218], (J.Xn(J.Get(h_304, N.pos, ref S[1219]), ref S[1220]) + ((Lib.Random() - 0.5d) * 2.4d)), (J.Yn(J.Get(h_304, N.pos, ref S[1221]), ref S[1222]) + (Lib.Random() * 1.6d)), (J.Zn(J.Get(h_304, N.pos, ref S[1223]), ref S[1224]) + ((Lib.Random() - 0.5d) * 2.4d))), J.O(L5, ((Lib.Random() - 0.5d) * 6d), ((Lib.Random() - 0.5d) * 3d), ((Lib.Random() - 0.5d) * 6d)), J.O(L6, 16764992d, 0.4d, 0.16d));
}
if (((J.T(on_305) || J.T(J.M(self, N.done, ref S[1225], "hollis"))) || !J.T((J.NN(out Val t94, J.Get(G_302, N.tind, ref S[1226])) ? J.M(t94, N.smokes, ref S[1227], J.Get(h_304, N.pos, ref S[1228]), 9d) : default(Val))))) { continue;
}
_ = J.SetK(J.Get(F_303, N.hives, ref S[1231]), J.Get(h_304, N.i, ref S[1230]), 1d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(h_304, N.pos, ref S[1232]), N.clone, ref S[1233]), J.O(L39, 30d, 14207144d, 3d, 1.2d, 0.7d, 2d));
double n_306 = J.Len(J.M(J.Get(F_303, N.hives, ref S[1234]), N.filter, ref S[1235], Lib.g_Boolean));
if ((n_306 < 3d)) { _ = J.M(J.Get(G_302, N.ui, ref S[1236]), N.hint, ref S[1237], string.Concat("The smoke drifts over a hive and the bees go quiet. ", J.S(n_306), " of 3."), 4d);
} else { _ = J.Set(J.Get(J.Get(J.Get(G_302, N.state, ref S[1241]), N.folk, ref S[1242]), N.talked, ref S[1243]), N.hollis, ref S[1244], 1d);
_ = J.M(self, N.finish, ref S[1245], "hollis");
}
_ = J.M(G_302, N.save, ref S[1246]);
} } }
return default(Val);
}
public static Val Folk_20_restore(Val self) { Val F_307 = J.Get(J.Get(J.Get(self, N.G, ref S[1247]), N.state, ref S[1248]), N.folk, ref S[1249]);
if ((J.T(J.M(self, N.done, ref S[1250], "aldo")) && J.T(J.Get(self, N.orch, ref S[1251])))) { _ = J.Set(J.Get(self, N.orch, ref S[1253]), N.n, ref S[1254], 3d);
_ = J.Set(J.Get(self, N.orch, ref S[1256]), N.fall, ref S[1257], 9d);
}
if (J.T(J.M(self, N.done, ref S[1258], "wenna"))) { _ = J.M(J.Get(self, N.lilies, ref S[1259]), N.forEach, ref S[1260], J.F1((_40, l_308) => J.M(self, N.openLily, ref S[1261], l_308, true)));
}
if (J.T(J.M(self, N.done, ref S[1262], "brannoch"))) { _ = J.M(J.Get(self, N.slabs, ref S[1263]), N.forEach, ref S[1264], J.F1((_41, m_309) => J.Set(m_309, N.visible, ref S[1265], false)));
}
if (J.T(J.M(self, N.done, ref S[1266], "sef"))) { _ = J.M(J.Get(self, N.drifts, ref S[1267]), N.forEach, ref S[1268], J.F1((_42, d_310) => { _ = J.Set(d_310, N.n, ref S[1269], 3d);
_ = J.Set(J.Get(d_310, N.heap, ref S[1271]), N.visible, ref S[1272], false);
return default(Val);
}));
}
if (J.T(J.M(self, N.done, ref S[1273], "corra"))) { _ = J.M(J.Get(self, N.planters, ref S[1274]), N.forEach, ref S[1275], J.F1((_43, q_311) => { _ = J.Set(q_311, N.grown, ref S[1276], true);
_ = J.M(J.Get(J.Get(q_311, N.sp, ref S[1277]), N.scale, ref S[1278]), N.setScalar, ref S[1279], 1d);
return default(Val);
}));
}
if (J.T(J.M(self, N.done, ref S[1280], "iris"))) { _ = J.M(J.Get(self, N.irises, ref S[1281]), N.forEach, ref S[1282], J.F2((_44, c_312, i_313) => { Val k_314 = J.GetK(J.A("fire", "water", "wind"), i_313);
_ = J.Set(c_312, N.kind, ref S[1283], k_314);
_ = J.M(J.Get(J.Get(c_312, N.mat, ref S[1284]), N.color, ref S[1285]), N.setHex, ref S[1286], J.GetK(IRIS_COL_18, k_314));
return default(Val);
}));
}
return default(Val);
}
public static Val Folk_20_done(Val self, Val id_315) { return (Val)(!!J.T(J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[1287]), N.state, ref S[1288]), N.solved, ref S[1289]), string.Concat("m-", J.S(J.Get(J.GetK(FOLK_17, id_315), N.world, ref S[1290])), "-folk-", J.S(id_315)))));
}
public static Val Folk_20_finish(Val self, Val id_316) { Val p_317 = default(Val);
Val G_318 = default(Val);
if (J.T(J.GetK((J.T(out Val t100, J.Get(self, N.fin, ref S[1291])) ? t100 : (Val)J.Set(self, N.fin, ref S[1292], (Val)J.O0())), id_316))) { return default(Val);
}
_ = J.SetK(J.Get(self, N.fin, ref S[1294]), id_316, 1d);
p_317 = J.GetK(J.Get(self, N.people, ref S[1295]), id_316);
G_318 = J.Get(self, N.G, ref S[1296]);
_ = J.M(J.Get(G_318, N.ui, ref S[1297]), N.say, ref S[1298], J.Get(J.Get(p_317, N.d, ref S[1299]), N.name, ref S[1300]), J.Get(J.Get(p_317, N.d, ref S[1301]), N.thanks, ref S[1302]), J.F0((_47) => J.M(J.Get(G_318, N.missions, ref S[1303]), N.win, ref S[1304], J.Get(J.Get(p_317, N.d, ref S[1305]), N.world, ref S[1306]), ("folk-" + J.S(id_316)), J.M(J.M(J.Get(p_317, N.pos, ref S[1307]), N.clone, ref S[1308]), N.setY, ref S[1309], (J.Yn(J.Get(p_317, N.pos, ref S[1310]), ref S[1311]) + 0.6d)))));
return default(Val);
}
public static Val Folk_20_interact(Val self, Val pl_319) { Val G_320 = default(Val);
G_320 = J.Get(self, N.G, ref S[1312]);
{ Arr t102 = J.It(Lib.Object_values(J.Get(self, N.people, ref S[1313]))); for (int it102 = 0; it102 < t102.n; it102++) { Val p_321 = t102.a[it102];
{ Val F_322 = default(Val);
if ((!J.Eq(J.Get(G_320, N.level, ref S[1314]), J.Get(J.Get(p_321, N.d, ref S[1315]), N.world, ref S[1316])) || (J.N(J.M(J.Get(p_321, N.pos, ref S[1319]), N.distanceTo, ref S[1320], pl_319)) > 3.2d))) { continue;
}
F_322 = J.Get(J.Get(G_320, N.state, ref S[1321]), N.folk, ref S[1322]);
return J.O(L40, string.Concat("<span class=\"btn x\">X</span> Talk to ", J.S(J.At(J.M(J.Get(J.Get(p_321, N.d, ref S[1323]), N.name, ref S[1324]), N.split, ref S[1325], ","), 0d))), J.F0((_49) => { if (J.T((J.NN(out Val t103, J.Get(G_320, N.cold, ref S[1326])) ? J.M(t103, N.talk, ref S[1327], J.Get(p_321, N.id, ref S[1328])) : default(Val)))) { return default(Val);
}
if (J.T(J.M(self, N.done, ref S[1329], J.Get(p_321, N.id, ref S[1330])))) { return J.M(J.Get(G_320, N.ui, ref S[1331]), N.say, ref S[1332], J.Get(J.Get(p_321, N.d, ref S[1333]), N.name, ref S[1334]), J.A(J.M(J.Get(G_320, N.story, ref S[1335]), N.folk, ref S[1336], J.Get(p_321, N.id, ref S[1337]))));
}
if ((J.Eq(J.Get(p_321, N.id, ref S[1338]), (Val)("brannoch")) && J.T(J.M(J.Get(self, N.slabs, ref S[1339]), N.every, ref S[1340], J.F1((_50, m_323) => (Val)(!J.T(J.Get(m_323, N.visible, ref S[1341])))))))) { return J.M(self, N.finish, ref S[1342], "brannoch");
}
if ((J.Eq(J.Get(p_321, N.id, ref S[1343]), (Val)("marrow")) && J.T(J.M(J.Get(F_322, N.bottles, ref S[1344]), N.every, ref S[1345], J.F1((_51, b_324) => b_324))))) { return J.M(self, N.finish, ref S[1346], "marrow");
}
_ = J.SetK(J.Get(F_322, N.talked, ref S[1349]), J.Get(p_321, N.id, ref S[1348]), 1d);
_ = J.M(G_320, N.save, ref S[1350]);
_ = J.M(J.Get(G_320, N.ui, ref S[1351]), N.say, ref S[1352], J.Get(J.Get(p_321, N.d, ref S[1353]), N.name, ref S[1354]), J.Get(J.Get(p_321, N.d, ref S[1355]), N.hello, ref S[1356]));
return default(Val);
}));
} } }
return Val.Null;
}
public static Val Folk_20_fireAt(Val self, Val pos_325, Val r_326) { Val G_327 = J.Get(self, N.G, ref S[1357]);
bool hit_328 = false;
if (((J.Eq(J.Get(G_327, N.level, ref S[1358]), (Val)("cinder")) && !J.T(J.M(self, N.done, ref S[1359], "ferro"))) && (J.N(J.M(J.Get(J.Get(self, N.kiln, ref S[1363]), N.top, ref S[1364]), N.distanceTo, ref S[1365], pos_325)) < J.N(J.Add(r_326, (Val)(1.8d)))))) { _ = J.Set(J.Get(self, N.kiln, ref S[1367]), N.hot, ref S[1368], 6d);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = (hit_328 = true);
}
if (((J.Eq(J.Get(G_327, N.level, ref S[1369]), (Val)("tind")) && J.T(J.Get(self, N.hives, ref S[1370]))) && !J.T(J.M(self, N.done, ref S[1371], "hollis")))) { { Arr t106 = J.It(J.Get(self, N.hives, ref S[1372])); for (int it106 = 0; it106 < t106.n; it106++) { Val h_329 = t106.a[it106];
{ if ((J.N(J.M(J.Get(h_329, N.pos, ref S[1375]), N.distanceTo, ref S[1376], pos_325)) < J.N(J.Add(r_326, (Val)(1.4d))))) { _ = J.M(self, N.angry, ref S[1377], h_329);
_ = (hit_328 = true);
}
} } }
}
if (J.Eq(J.Get(G_327, N.level, ref S[1378]), (Val)("bloom"))) { { Arr t107 = J.It(J.Get(self, N.pots, ref S[1379])); for (int it107 = 0; it107 < t107.n; it107++) { Val pt_330 = t107.a[it107];
{ if ((J.T((J.NN(out Val t108, J.Get(pt_330, N.thorns, ref S[1380])) ? J.Get(t108, N.visible, ref S[1381]) : default(Val))) && (J.N(J.M(J.Get(pt_330, N.p, ref S[1384]), N.distanceTo, ref S[1385], pos_325)) < J.N(J.Add(r_326, (Val)(1.4d)))))) { _ = J.Set(J.Get(pt_330, N.thorns, ref S[1387]), N.visible, ref S[1388], false);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.Get(pt_330, N.p, ref S[1389]), J.O(L39, 24d, 16740384d, 4d, 0.6d, 0.4d, 2d));
_ = (hit_328 = true);
}
} } }
}
if ((J.Eq(J.Get(G_327, N.level, ref S[1390]), (Val)("moon")) && !J.T(J.M(self, N.done, ref S[1391], "luma")))) { { Arr t110 = J.It(J.Get(self, N.mlamps, ref S[1392])); for (int it110 = 0; it110 < t110.n; it110++) { Val l_331 = t110.a[it110];
{ if (((J.N(J.Get(l_331, N.t, ref S[1394])) <= 0d) && (J.N(J.M(J.Get(l_331, N.top, ref S[1397]), N.distanceTo, ref S[1398], pos_325)) < J.N(J.Add(r_326, (Val)(1.2d)))))) { _ = J.Set(l_331, N.t, ref S[1399], 7d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = (hit_328 = true);
if (J.T(J.M(J.Get(self, N.mlamps, ref S[1400]), N.every, ref S[1401], J.F1((_53, x_332) => (Val)((J.N(J.Get(x_332, N.t, ref S[1403])) > 0d)))))) { _ = J.Set(J.Get(J.Get(J.Get(G_327, N.state, ref S[1407]), N.folk, ref S[1408]), N.talked, ref S[1409]), N.luma, ref S[1410], 1d);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(J.Get(self, N.people, ref S[1411]), N.luma, ref S[1412]), N.prop, ref S[1413]), N.clone, ref S[1414]), N.setY, ref S[1415], (J.Yn(J.Get(J.Get(J.Get(self, N.people, ref S[1416]), N.luma, ref S[1417]), N.prop, ref S[1418]), ref S[1419]) + 2d)), J.O(L7, 80d, 13162751d, 8d, 1.2d, 0.5d));
_ = J.M(self, N.finish, ref S[1420], "luma");
}
}
} } }
}
if ((J.Eq(J.Get(G_327, N.level, ref S[1421]), (Val)("rime")) && (J.N(J.M(J.Get(J.Get(self, N.hut, ref S[1425]), N.door, ref S[1426]), N.distanceTo, ref S[1427], pos_325)) < J.N(J.Add(r_326, (Val)(2d)))))) { Val m_333 = J.M(J.Get(self, N.slabs, ref S[1428]), N.find, ref S[1429], J.F1((_54, x_334) => J.Get(x_334, N.visible, ref S[1430])));
if (J.T(m_333)) { _ = J.Set(m_333, N.visible, ref S[1431], false);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(self, N.hut, ref S[1432]), N.door, ref S[1433]), J.O(L39, 24d, 12577023d, 4d, 0.6d, 0.4d, 2d));
_ = (hit_328 = true);
if (J.T(J.M(J.Get(self, N.slabs, ref S[1434]), N.every, ref S[1435], J.F1((_55, x_335) => (Val)(!J.T(J.Get(x_335, N.visible, ref S[1436]))))))) { _ = J.M(J.Get(G_327, N.ui, ref S[1437]), N.hint, ref S[1438], "The door is free. Brannoch is waiting.", 4d);
}
}
}
if (J.Eq(J.Get(G_327, N.level, ref S[1439]), (Val)("prism"))) { { Arr t112 = J.It(J.Get(self, N.irises, ref S[1440])); for (int it112 = 0; it112 < t112.n; it112++) { Val c_336 = t112.a[it112];
{ if ((J.N(J.M(J.Get(c_336, N.p, ref S[1443]), N.distanceTo, ref S[1444], pos_325)) < J.N(J.Add(r_326, (Val)(1.2d))))) { _ = J.M(self, N.irisSet, ref S[1445], c_336, "fire");
_ = (hit_328 = true);
}
} } }
}
{ Arr t113 = J.It(J.A(J.Get(self, N.moth, ref S[1446]))); for (int it113 = 0; it113 < t113.n; it113++) { Val m_337 = t113.a[it113];
{ if (((J.T(m_337) && !J.T(J.Get(m_337, N.dead, ref S[1447]))) && (J.N(J.M(J.Get(m_337, N.pos, ref S[1450]), N.distanceTo, ref S[1451], pos_325)) < J.N(J.Add(r_326, (Val)(1.4d)))))) { _ = J.M(m_337, N.pop, ref S[1452]);
_ = (hit_328 = true);
}
} } }
return (Val)(hit_328);
}
public static Val Folk_20_waterAt(Val self, Val pos_338, Val r_339) { Val G_340 = J.Get(self, N.G, ref S[1453]);
bool hit_341 = false;
if ((J.Eq(J.Get(G_340, N.level, ref S[1454]), (Val)("cinder")) && (J.N(J.M(J.Get(J.Get(self, N.kiln, ref S[1458]), N.top, ref S[1459]), N.distanceTo, ref S[1460], pos_338)) < J.N(J.Add(r_339, (Val)(2d)))))) { _ = (hit_341 = true);
if (((J.N(J.Get(J.Get(self, N.kiln, ref S[1463]), N.hot, ref S[1464])) > 0d) && !J.T(J.M(self, N.done, ref S[1465], "ferro")))) { _ = J.Set(J.Get(self, N.kiln, ref S[1467]), N.hot, ref S[1468], 0d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(self, N.kiln, ref S[1469]), N.top, ref S[1470]), J.O(L39, 40d, 12578815d, 5d, 0.8d, 0.5d, 3d));
_ = J.Set(J.Get(J.Get(J.Get(G_340, N.state, ref S[1474]), N.folk, ref S[1475]), N.talked, ref S[1476]), N.ferro, ref S[1477], 1d);
_ = J.M(self, N.finish, ref S[1478], "ferro");
}
}
if ((J.Eq(J.Get(G_340, N.level, ref S[1479]), (Val)("bloom")) && !J.T(J.M(self, N.done, ref S[1480], "tamsin")))) { { Arr t116 = J.It(J.Get(self, N.pots, ref S[1481])); for (int it116 = 0; it116 < t116.n; it116++) { Val pt_342 = t116.a[it116];
{ if (((!J.T(J.Get(pt_342, N.grown, ref S[1482])) && !J.T((J.NN(out Val t117, J.Get(pt_342, N.thorns, ref S[1483])) ? J.Get(t117, N.visible, ref S[1484]) : default(Val)))) && (J.N(J.M(J.Get(pt_342, N.p, ref S[1487]), N.distanceTo, ref S[1488], pos_338)) < J.N(J.Add(r_339, (Val)(1.4d)))))) { _ = J.Set(pt_342, N.grown, ref S[1489], true);
_ = M_audio.sfx_20((Val)("tide"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = (hit_341 = true);
if (J.T(J.M(J.Get(self, N.pots, ref S[1490]), N.every, ref S[1491], J.F1((_57, x_343) => J.Get(x_343, N.grown, ref S[1492]))))) { _ = J.Set(J.Get(J.Get(J.Get(G_340, N.state, ref S[1496]), N.folk, ref S[1497]), N.talked, ref S[1498]), N.tamsin, ref S[1499], 1d);
_ = J.M(self, N.finish, ref S[1500], "tamsin");
}
}
} } }
}
if (J.Eq(J.Get(G_340, N.level, ref S[1501]), (Val)("prism"))) { { Arr t119 = J.It(J.Get(self, N.irises, ref S[1502])); for (int it119 = 0; it119 < t119.n; it119++) { Val c_344 = t119.a[it119];
{ if ((J.N(J.M(J.Get(c_344, N.p, ref S[1505]), N.distanceTo, ref S[1506], pos_338)) < J.N(J.Add(r_339, (Val)(1.2d))))) { _ = J.M(self, N.irisSet, ref S[1507], c_344, "water");
_ = (hit_341 = true);
}
} } }
}
if ((J.Eq(J.Get(G_340, N.level, ref S[1508]), (Val)("ring")) && !J.T(J.M(self, N.done, ref S[1509], "wenna")))) { Val best_345 = Val.Null;
Val bd_346 = J.Add(r_339, (Val)(1d));
{ Arr t120 = J.It(J.Get(self, N.lilies, ref S[1510])); for (int it120 = 0; it120 < t120.n; it120++) { Val l_347 = t120.a[it120];
{ double d_348 = J.N(J.M(J.Get(l_347, N.p, ref S[1511]), N.distanceTo, ref S[1512], pos_338));
if ((!J.T(J.Get(l_347, N.open, ref S[1513])) && (d_348 < J.N(bd_346)))) { _ = (bd_346 = (Val)(d_348));
_ = (best_345 = l_347);
}
} } }
if (J.T(best_345)) { _ = J.M(self, N.openLily, ref S[1514], best_345);
_ = (hit_341 = true);
if (J.T(J.M(J.Get(self, N.lilies, ref S[1515]), N.every, ref S[1516], J.F1((_58, l_349) => J.Get(l_349, N.open, ref S[1517]))))) { _ = J.Set(J.Get(J.Get(J.Get(G_340, N.state, ref S[1521]), N.folk, ref S[1522]), N.talked, ref S[1523]), N.wenna, ref S[1524], 1d);
_ = J.M(self, N.finish, ref S[1525], "wenna");
} else { _ = J.M(G_340, N.hintOnce, ref S[1526], "wenna-one", "One moon-lily's open. Keep going!", 5d);
}
}
}
if (((J.T(J.Get(self, N.moth, ref S[1527])) && !J.T(J.Get(J.Get(self, N.moth, ref S[1528]), N.dead, ref S[1529]))) && (J.N(J.M(J.Get(J.Get(self, N.moth, ref S[1533]), N.pos, ref S[1534]), N.distanceTo, ref S[1535], pos_338)) < J.N(J.Add(r_339, (Val)(1.4d)))))) { _ = J.M(J.Get(self, N.moth, ref S[1536]), N.pop, ref S[1537]);
_ = (hit_341 = true);
}
return (Val)(hit_341);
}
public static Val Folk_20_gust(Val self, Val pl_350, Val f_351) { Val G_352 = J.Get(self, N.G, ref S[1538]);
Val b_353 = J.Get(self, N.box, ref S[1539]);
if (((J.Eq(J.Get(G_352, N.level, ref S[1540]), (Val)("clock")) && !J.T(J.M(self, N.done, ref S[1541], "pell"))) && (J.N(J.M(J.Get(b_353, N.pos, ref S[1545]), N.distanceTo, ref S[1546], J.Get(pl_350, N.pos, ref S[1547]))) < 10d))) { _ = (J.N(J.Set(b_353, N.winds, ref S[1549], J.Gn(b_353, N.winds, ref S[1548]) + 1d)) - 1d);
_ = J.Set(b_353, N.t, ref S[1550], 4d);
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
if ((J.Gn(b_353, N.winds, ref S[1552]) >= 3d)) { _ = J.Set(b_353, N.play, ref S[1553], 6d);
_ = J.Set(b_353, N.winds, ref S[1554], 0d);
_ = J.Set(J.Get(J.Get(J.Get(G_352, N.state, ref S[1558]), N.folk, ref S[1559]), N.talked, ref S[1560]), N.pell, ref S[1561], 1d);
_ = J.M(J.A(0d, 4d, 7d, 12d, 7d, 4d, 0d), N.forEach, ref S[1562], J.F2((_60, n_355, i_356) => Lib.setTimeout(J.F0((_61) => M_audio.sfx_20((Val)("twinkle"), default(Val))), (J.N(i_356) * 180d))));
_ = J.M(self, N.finish, ref S[1563], "pell");
} else { _ = J.M(J.Get(G_352, N.ui, ref S[1564]), N.hint, ref S[1565], string.Concat("The spring tightens &nbsp;", J.S(J.Get(b_353, N.winds, ref S[1566])), " / 3"), 2d);
}
}
if ((J.Eq(J.Get(G_352, N.level, ref S[1567]), (Val)("dune")) && !J.T(J.M(self, N.done, ref S[1568], "sef")))) { { Arr t123 = J.It(J.Get(self, N.drifts, ref S[1569])); for (int it123 = 0; it123 < t123.n; it123++) { Val d_357 = t123.a[it123];
{ if ((J.N(J.Get(d_357, N.n, ref S[1571])) >= 3d)) { continue;
}
double dx_358 = (J.Xn(J.Get(d_357, N.p, ref S[1572]), ref S[1573]) - J.Xn(J.Get(pl_350, N.pos, ref S[1574]), ref S[1575]));
double dz_359 = (J.Zn(J.Get(d_357, N.p, ref S[1576]), ref S[1577]) - J.Zn(J.Get(pl_350, N.pos, ref S[1578]), ref S[1579]));
double dd_360 = (J.T(out double t124, Lib.Hypot(dx_358, dz_359)) ? t124 : 1d);
if (((dd_360 < 9d) && ((((dx_358 * J.Xn(f_351, ref S[1582])) + (dz_359 * J.Zn(f_351, ref S[1583]))) / dd_360) > 0.6d))) { _ = (J.N(J.Set(d_357, N.n, ref S[1585], J.N(J.Get(d_357, N.n, ref S[1584])) + 1d)) - 1d);
_ = J.M(J.Get(J.Get(d_357, N.heap, ref S[1586]), N.scale, ref S[1587]), N.setScalar, ref S[1588], (1d - (J.N(J.Get(d_357, N.n, ref S[1589])) / 3d)));
_ = J.Set(J.Tmp(out Val t125, J.Get(J.Get(d_357, N.heap, ref S[1590]), N.scale, ref S[1591])), N.y, ref S[1593], (J.Yn(t125, ref S[1592]) * 0.8d));
_ = J.Set(J.Get(d_357, N.heap, ref S[1597]), N.visible, ref S[1598], (J.N(J.Get(d_357, N.n, ref S[1596])) < 3d));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(d_357, N.p, ref S[1599]), N.clone, ref S[1600]), N.setY, ref S[1601], (J.Yn(J.Get(d_357, N.p, ref S[1602]), ref S[1603]) + 1d)), J.O(L39, 30d, 14729344d, 5d, 0.8d, 0.5d, 1d));
_ = J.Set(J.Get(J.Get(J.Get(G_352, N.state, ref S[1607]), N.folk, ref S[1608]), N.talked, ref S[1609]), N.sef, ref S[1610], 1d);
if (J.T(J.M(J.Get(self, N.drifts, ref S[1611]), N.every, ref S[1612], J.F1((_62, x_361) => (Val)((J.N(J.Get(x_361, N.n, ref S[1614])) >= 3d)))))) { _ = J.M(self, N.finish, ref S[1615], "sef");
}
break;
}
} } }
}
if ((J.Eq(J.Get(G_352, N.level, ref S[1616]), (Val)("echo")) && !J.T(J.M(self, N.done, ref S[1617], "wynn")))) { { Arr t128 = J.It(J.Get(self, N.bells, ref S[1618])); for (int it128 = 0; it128 < t128.n; it128++) { Val b_362 = t128.a[it128];
{ double dx_363 = (J.Xn(J.Get(b_362, N.p, ref S[1619]), ref S[1620]) - J.Xn(J.Get(pl_350, N.pos, ref S[1621]), ref S[1622]));
double dz_364 = (J.Zn(J.Get(b_362, N.p, ref S[1623]), ref S[1624]) - J.Zn(J.Get(pl_350, N.pos, ref S[1625]), ref S[1626]));
double dd_365 = (J.T(out double t129, Lib.Hypot(dx_363, dz_364)) ? t129 : 1d);
if (((dd_365 < 11d) && ((dd_365 < 3d) || ((((dx_363 * J.Xn(f_351, ref S[1629])) + (dz_364 * J.Zn(f_351, ref S[1630]))) / dd_365) > 0.6d)))) { _ = J.Set(b_362, N.t, ref S[1631], 0.6d);
_ = J.Set(b_362, N.swing, ref S[1632], 1d);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
if (J.T(J.M(J.Get(self, N.bells, ref S[1633]), N.every, ref S[1634], J.F1((_63, x_366) => (Val)((J.N(J.Get(x_366, N.t, ref S[1636])) > 0d)))))) { _ = J.Set(J.Get(J.Get(J.Get(G_352, N.state, ref S[1640]), N.folk, ref S[1641]), N.talked, ref S[1642]), N.wynn, ref S[1643], 1d);
_ = M_fx.burst_22(J.Get(J.At(J.Get(self, N.bells, ref S[1644]), 0d), N.top, ref S[1645]), J.O(L7, 60d, 16769184d, 7d, 1d, 0.5d));
_ = J.M(self, N.finish, ref S[1646], "wynn");
} else { _ = J.M(G_352, N.hintOnce, ref S[1647], "wynn-one", "Only one bell rang. Wynn wants them both at the same moment.", 5d);
}
}
} } }
}
if ((J.Eq(J.Get(G_352, N.level, ref S[1648]), (Val)("prism")) && !J.T(J.M(self, N.done, ref S[1649], "iris")))) { Val best_367 = Val.Null;
double bd_368 = 1000000000d;
{ Arr t131 = J.It(J.Get(self, N.irises, ref S[1650])); for (int it131 = 0; it131 < t131.n; it131++) { Val c_369 = t131.a[it131];
{ double dx_370 = (J.Xn(J.Get(c_369, N.p, ref S[1651]), ref S[1652]) - J.Xn(J.Get(pl_350, N.pos, ref S[1653]), ref S[1654]));
double dz_371 = (J.Zn(J.Get(c_369, N.p, ref S[1655]), ref S[1656]) - J.Zn(J.Get(pl_350, N.pos, ref S[1657]), ref S[1658]));
double dd_372 = (J.T(out double t132, Lib.Hypot(dx_370, dz_371)) ? t132 : 1d);
if ((((dd_372 < 9d) && ((((dx_370 * J.Xn(f_351, ref S[1661])) + (dz_371 * J.Zn(f_351, ref S[1662]))) / dd_372) > 0.6d)) && (dd_372 < bd_368))) { _ = (bd_368 = dd_372);
_ = (best_367 = c_369);
}
} } }
if (J.T(best_367)) { _ = J.M(self, N.irisSet, ref S[1663], best_367, "wind");
}
}
Val m_354 = J.Get(self, N.moth, ref S[1664]);
if ((J.T(m_354) && !J.T(J.Get(m_354, N.dead, ref S[1665])))) { double dx_373 = (J.Xn(J.Get(m_354, N.pos, ref S[1666]), ref S[1667]) - J.Xn(J.Get(pl_350, N.pos, ref S[1668]), ref S[1669]));
double dz_374 = (J.Zn(J.Get(m_354, N.pos, ref S[1670]), ref S[1671]) - J.Zn(J.Get(pl_350, N.pos, ref S[1672]), ref S[1673]));
double d_375 = Lib.Hypot(dx_373, dz_374);
if (((d_375 < 11d) && ((((dx_373 * J.Xn(f_351, ref S[1676])) + (dz_374 * J.Zn(f_351, ref S[1677]))) / d_375) > 0.6d))) { _ = J.M(m_354, N.pop, ref S[1678]);
}
}
return default(Val);
}
public static Val Folk_20_solidHit(Val self) { return (Val)(false);
}
public static Val Folk_20_targets(Val self, Val consider_376, Val wantFire_377, Val wantWater_378) { Val m_379 = J.Get(self, N.moth, ref S[1679]);
Val G_380 = J.Get(self, N.G, ref S[1680]);
if ((J.T(m_379) && !J.T(J.Get(m_379, N.dead, ref S[1681])))) { _ = J.C(consider_376, J.M(J.Get(m_379, N.pos, ref S[1682]), N.clone, ref S[1683]), 0.1d);
}
if ((J.Eq(J.Get(G_380, N.level, ref S[1684]), (Val)("bloom")) && !J.T(J.M(self, N.done, ref S[1685], "tamsin")))) { { Arr t133 = J.It(J.Get(self, N.pots, ref S[1686])); for (int it133 = 0; it133 < t133.n; it133++) { Val pt_381 = t133.a[it133];
{ if ((J.T(wantFire_377) && J.T((J.NN(out Val t134, J.Get(pt_381, N.thorns, ref S[1687])) ? J.Get(t134, N.visible, ref S[1688]) : default(Val))))) { _ = J.C(consider_376, J.Get(pt_381, N.p, ref S[1689]), 0.2d);
}
if (((J.T(wantWater_378) && !J.T(J.Get(pt_381, N.grown, ref S[1690]))) && !J.T((J.NN(out Val t135, J.Get(pt_381, N.thorns, ref S[1691])) ? J.Get(t135, N.visible, ref S[1692]) : default(Val))))) { _ = J.C(consider_376, J.Get(pt_381, N.p, ref S[1693]), 0.2d);
}
} } }
}
if (((J.Eq(J.Get(G_380, N.level, ref S[1694]), (Val)("moon")) && J.T(wantFire_377)) && !J.T(J.M(self, N.done, ref S[1695], "luma")))) { { Arr t136 = J.It(J.Get(self, N.mlamps, ref S[1696])); for (int it136 = 0; it136 < t136.n; it136++) { Val l_382 = t136.a[it136];
{ if ((J.N(J.Get(l_382, N.t, ref S[1698])) <= 0d)) { _ = J.C(consider_376, J.Get(l_382, N.top, ref S[1699]), 0.2d);
}
} } }
}
if (((J.Eq(J.Get(G_380, N.level, ref S[1700]), (Val)("prism")) && (J.T(wantFire_377) || J.T(wantWater_378))) && !J.T(J.M(self, N.done, ref S[1701], "iris")))) { { Arr t137 = J.It(J.Get(self, N.irises, ref S[1702])); for (int it137 = 0; it137 < t137.n; it137++) { Val c_383 = t137.a[it137];
{ if (!J.Eq(J.Get(c_383, N.kind, ref S[1703]), (Val)((J.T(wantFire_377) ? "fire" : "water")))) { _ = J.C(consider_376, J.Get(c_383, N.p, ref S[1704]), 0.15d);
}
} } }
}
return default(Val);
}
public static Val Folk_20_update(Val self, Val dt_384) { Val G_385 = default(Val);
G_385 = J.Get(self, N.G, ref S[1705]);
Val pl_386 = J.Get(J.Get(G_385, N.player, ref S[1706]), N.pos, ref S[1707]);
{ Arr t138 = J.It(Lib.Object_values(J.Get(self, N.people, ref S[1708]))); for (int it138 = 0; it138 < t138.n; it138++) { Val p_388 = t138.a[it138];
{ if (J.Eq(J.Get(G_385, N.level, ref S[1709]), J.Get(J.Get(p_388, N.d, ref S[1710]), N.world, ref S[1711]))) { _ = J.M(J.Get(p_388, N.k, ref S[1712]), N.update, ref S[1713], dt_384, G_385);
}
} } }
if ((J.Eq(J.Get(G_385, N.level, ref S[1714]), (Val)("roll")) && J.T(J.Get(self, N.lane, ref S[1715])))) { _ = J.M(self, N.updateLane, ref S[1716], dt_384);
}
if ((J.Eq(J.Get(G_385, N.level, ref S[1717]), (Val)("tind")) && J.T(J.Get(self, N.hives, ref S[1718])))) { _ = J.M(self, N.hivesTick, ref S[1719], dt_384);
}
if ((((J.Eq(J.Get(G_385, N.level, ref S[1720]), (Val)("wool")) && J.T(J.Get(G_385, N.wool, ref S[1721]))) && !J.T(J.M(self, N.done, ref S[1722], "wendel"))) && J.T(J.Get(J.Get(J.Get(G_385, N.state, ref S[1723]), N.wool, ref S[1724]), N.pen, ref S[1725])))) { _ = J.Set(J.Get(J.Get(J.Get(G_385, N.state, ref S[1729]), N.folk, ref S[1730]), N.talked, ref S[1731]), N.wendel, ref S[1732], 1d);
_ = J.M(self, N.finish, ref S[1733], "wendel");
}
if ((((J.Eq(J.Get(G_385, N.level, ref S[1734]), (Val)("span")) && J.T(J.Get(G_385, N.span, ref S[1735]))) && !J.T(J.M(self, N.done, ref S[1736], "posy"))) && J.T(J.M(J.Get(J.Get(J.Get(G_385, N.state, ref S[1737]), N.span, ref S[1738]), N.posy, ref S[1739]), N.every, ref S[1740], Lib.g_Boolean)))) { _ = J.Set(J.Get(J.Get(J.Get(G_385, N.state, ref S[1744]), N.folk, ref S[1745]), N.talked, ref S[1746]), N.posy, ref S[1747], 1d);
_ = J.M(self, N.finish, ref S[1748], "posy");
}
if ((((J.Eq(J.Get(G_385, N.level, ref S[1749]), (Val)("gliss")) && J.T(J.Get(G_385, N.gliss, ref S[1750]))) && !J.T(J.M(self, N.done, ref S[1751], "ivo"))) && J.T(J.Get(J.Get(J.Get(G_385, N.state, ref S[1752]), N.gliss, ref S[1753]), N.ivo, ref S[1754])))) { _ = J.Set(J.Get(J.Get(J.Get(G_385, N.state, ref S[1758]), N.folk, ref S[1759]), N.talked, ref S[1760]), N.ivo, ref S[1761], 1d);
_ = J.M(self, N.finish, ref S[1762], "ivo");
}
if ((((J.Eq(J.Get(G_385, N.level, ref S[1763]), (Val)("mum")) && J.T(J.Get(G_385, N.mum, ref S[1764]))) && !J.T(J.M(self, N.done, ref S[1765], "marlo"))) && J.T(J.Get(J.Get(J.Get(G_385, N.state, ref S[1766]), N.mum, ref S[1767]), N.stage, ref S[1768])))) { _ = J.Set(J.Get(J.Get(J.Get(G_385, N.state, ref S[1772]), N.folk, ref S[1773]), N.talked, ref S[1774]), N.marlo, ref S[1775], 1d);
_ = J.M(self, N.finish, ref S[1776], "marlo");
}
if ((((J.Eq(J.Get(G_385, N.level, ref S[1777]), (Val)("sway")) && J.T(J.Get(G_385, N.sway, ref S[1778]))) && !J.T(J.M(self, N.done, ref S[1779], "pim"))) && J.T(J.Get(J.Get(J.Get(G_385, N.state, ref S[1780]), N.sway, ref S[1781]), N.pim, ref S[1782])))) { _ = J.Set(J.Get(J.Get(J.Get(G_385, N.state, ref S[1786]), N.folk, ref S[1787]), N.talked, ref S[1788]), N.pim, ref S[1789], 1d);
_ = J.M(self, N.finish, ref S[1790], "pim");
}
if ((((J.Eq(J.Get(G_385, N.level, ref S[1791]), (Val)("slip")) && J.T(J.Get(G_385, N.slip, ref S[1792]))) && !J.T(J.M(self, N.done, ref S[1793], "ottilie"))) && J.T(J.Get(J.Get(J.Get(G_385, N.state, ref S[1794]), N.slip, ref S[1795]), N.ott, ref S[1796])))) { _ = J.Set(J.Get(J.Get(J.Get(G_385, N.state, ref S[1800]), N.folk, ref S[1801]), N.talked, ref S[1802]), N.ottilie, ref S[1803], 1d);
_ = J.M(self, N.finish, ref S[1804], "ottilie");
}
if ((((J.Eq(J.Get(G_385, N.level, ref S[1805]), (Val)("lode")) && J.T(J.Get(G_385, N.lode, ref S[1806]))) && !J.T(J.M(self, N.done, ref S[1807], "hobb"))) && J.T(J.Get(J.Get(J.Get(G_385, N.state, ref S[1808]), N.lode, ref S[1809]), N.hobb, ref S[1810])))) { _ = J.Set(J.Get(J.Get(J.Get(G_385, N.state, ref S[1814]), N.folk, ref S[1815]), N.talked, ref S[1816]), N.hobb, ref S[1817], 1d);
_ = J.M(self, N.finish, ref S[1818], "hobb");
}
if ((((J.Eq(J.Get(G_385, N.level, ref S[1819]), (Val)("trun")) && J.T(J.Get(G_385, N.trun, ref S[1820]))) && !J.T(J.M(self, N.done, ref S[1821], "bram"))) && J.T(J.Get(J.Get(J.Get(G_385, N.state, ref S[1822]), N.trun, ref S[1823]), N.bram, ref S[1824])))) { _ = J.Set(J.Get(J.Get(J.Get(G_385, N.state, ref S[1828]), N.folk, ref S[1829]), N.talked, ref S[1830]), N.bram, ref S[1831], 1d);
_ = J.M(self, N.finish, ref S[1832], "bram");
}
if ((((J.Eq(J.Get(G_385, N.level, ref S[1833]), (Val)("weir")) && J.T(J.Get(G_385, N.weir, ref S[1834]))) && !J.T(J.M(self, N.done, ref S[1835], "brook"))) && J.T(J.M(J.Get(J.Get(J.Get(G_385, N.state, ref S[1836]), N.weir, ref S[1837]), N.troughs, ref S[1838]), N.every, ref S[1839], Lib.g_Boolean)))) { _ = J.Set(J.Get(J.Get(J.Get(G_385, N.state, ref S[1843]), N.folk, ref S[1844]), N.talked, ref S[1845]), N.brook, ref S[1846], 1d);
_ = J.M(self, N.finish, ref S[1847], "brook");
}
if ((J.Eq(J.Get(G_385, N.level, ref S[1848]), (Val)("year")) && J.T(J.Get(self, N.orch, ref S[1849])))) { Val O_389 = default(Val);
O_389 = J.Get(self, N.orch, ref S[1850]);
Val sea_390 = J.Get(J.Get(J.Get(G_385, N.state, ref S[1851]), N.year, ref S[1852]), N.season, ref S[1853]);
_ = J.M(J.Get(J.Get(O_389, N.leaf, ref S[1854]), N.color, ref S[1855]), N.setHex, ref S[1856], J.GetK(J.O(L41, 10150000d, 4889146d, 14711338d, 15266040d), sea_390));
_ = J.M(J.Get(J.Get(O_389, N.crown, ref S[1857]), N.scale, ref S[1858]), N.setScalar, ref S[1859], ((J.Eq(sea_390, (Val)("winter")) && J.Eq(J.Get(O_389, N.n, ref S[1860]), (Val)(0d))) ? 0.5d : 1d));
_ = J.Set(J.Get(O_389, N.bl, ref S[1863]), N.visible, ref S[1864], J.Eq(J.Get(O_389, N.n, ref S[1862]), (Val)(1d)));
_ = J.M(J.Get(J.Get(O_389, N.am, ref S[1865]), N.color, ref S[1866]), N.setHex, ref S[1867], ((J.N(J.Get(O_389, N.n, ref S[1869])) >= 3d) ? 14168106d : 9093184d));
_ = J.M(J.Get(O_389, N.apples, ref S[1870]), N.forEach, ref S[1871], J.F1((_67, a_391) => J.Set(a_391, N.visible, ref S[1876], ((J.N(J.Get(O_389, N.n, ref S[1873])) >= 2d) && (J.N(J.Get(O_389, N.fall, ref S[1875])) < 1.2d)))));
if (((J.N(J.Get(O_389, N.fall, ref S[1878])) >= 0d) && (J.N(J.Get(O_389, N.fall, ref S[1880])) < 9d))) { double k_392 = default(double);
_ = J.Set(O_389, N.fall, ref S[1882], J.Add(J.Get(O_389, N.fall, ref S[1881]), dt_384));
k_392 = Lib.Min(1d, (J.N(J.Get(O_389, N.fall, ref S[1883])) / 1.2d));
_ = J.M(J.Get(O_389, N.apples, ref S[1884]), N.forEach, ref S[1885], J.F2((_68, a_393, i_394) => { _ = J.Set(J.Get(a_393, N.position, ref S[1887]), N.y, ref S[1888], (((-0.4d) + ((J.N(i_394) % 2d) * 0.3d)) - ((k_392 * k_392) * 3.2d)));
return default(Val);
}));
if (((J.N(J.Get(O_389, N.fall, ref S[1890])) >= 1.2d) && !J.T(J.Get(J.Get(O_389, N.heap, ref S[1891]), N.visible, ref S[1892])))) { _ = J.Set(J.Get(O_389, N.heap, ref S[1894]), N.visible, ref S[1895], true);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(O_389, N.basket, ref S[1896]), N.clone, ref S[1897]), N.setY, ref S[1898], (J.Yn(J.Get(O_389, N.basket, ref S[1899]), ref S[1900]) + 0.6d)), J.O(L7, 20d, 14168106d, 3d, 0.5d, 0.3d));
_ = J.Set(J.Get(J.Get(J.Get(G_385, N.state, ref S[1904]), N.folk, ref S[1905]), N.talked, ref S[1906]), N.aldo, ref S[1907], 1d);
_ = J.M(self, N.finish, ref S[1908], "aldo");
}
}
if ((J.N(J.Get(O_389, N.fall, ref S[1910])) >= 9d)) { _ = J.Set(J.Get(O_389, N.heap, ref S[1912]), N.visible, ref S[1913], true);
}
}
if ((J.N(J.Get(J.Get(self, N.kiln, ref S[1916]), N.hot, ref S[1917])) > 0d)) { _ = J.Set(J.Tmp(out Val t154, J.Get(self, N.kiln, ref S[1918])), N.hot, ref S[1920], (J.N(J.Get(t154, N.hot, ref S[1919])) - J.N(dt_384)));
if ((J.N(J.Get(J.Get(self, N.kiln, ref S[1923]), N.hot, ref S[1924])) <= 0d)) { _ = J.M(J.Get(G_385, N.ui, ref S[1925]), N.hint, ref S[1926], "The glass went cold. Add the water while it's still glowing.", 4d);
}
}
_ = J.M(J.Get(J.Get(self, N.kilnGlow, ref S[1927]), N.scale, ref S[1928]), N.setScalar, ref S[1929], ((J.N(J.Get(J.Get(self, N.kiln, ref S[1932]), N.hot, ref S[1933])) > 0d) ? (3d + (Lib.Sin((J.N(J.Get(G_385, N.time, ref S[1934])) * 8d)) * 0.3d)) : 0.01d));
_ = J.M(J.Get(J.Get(J.Get(self, N.kilnMouth, ref S[1935]), N.material, ref S[1936]), N.color, ref S[1937]), N.setHex, ref S[1938], ((J.N(J.Get(J.Get(self, N.kiln, ref S[1941]), N.hot, ref S[1942])) > 0d) ? 16752704d : 1708048d));
if (((J.Eq(J.Get(G_385, N.level, ref S[1943]), (Val)("storm")) && !J.T(J.M(self, N.done, ref S[1944], "corra"))) && J.T(J.Get(G_385, N.storm, ref S[1945])))) { { Arr t155 = J.It(J.Get(self, N.planters, ref S[1946])); for (int it155 = 0; it155 < t155.n; it155++) { Val q_395 = t155.a[it155];
{ if (J.T(J.Get(q_395, N.grown, ref S[1947]))) { continue;
}
Val c_396 = J.M(J.Get(J.Get(G_385, N.storm, ref S[1948]), N.clouds, ref S[1949]), N.find, ref S[1950], J.F1((_69, c_397) => (Val)(((Lib.Hypot((J.Xn(J.Get(c_397, N.pos, ref S[1959]), ref S[1960]) - J.Xn(J.Get(q_395, N.p, ref S[1961]), ref S[1962])), (J.Zn(J.Get(c_397, N.pos, ref S[1963]), ref S[1964]) - J.Zn(J.Get(q_395, N.p, ref S[1965]), ref S[1966]))) < 3d) && (J.Yn(J.Get(c_397, N.pos, ref S[1971]), ref S[1972]) > J.Yn(J.Get(q_395, N.p, ref S[1973]), ref S[1974]))))));
if (((J.T(c_396) && (J.Gn(c_396, N.thunder, ref S[1976]) > 0d)) && (Lib.Random() < (J.N(dt_384) * 0.5d)))) { _ = J.M(G_385, N.hintOnce, ref S[1977], "corra-thunder", "That's a thundercloud! Corra wants gentle rain, so use less water.", 5d);
} else if (((J.T(c_396) && (J.N(J.Get(c_396, N.wet, ref S[1979])) > 0d)) && (J.Gn(c_396, N.thunder, ref S[1981]) <= 0d))) { _ = J.Set(q_395, N.grown, ref S[1982], true);
_ = M_audio.sfx_20((Val)("tide"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(q_395, N.p, ref S[1983]), N.clone, ref S[1984]), N.setY, ref S[1985], (J.Yn(J.Get(q_395, N.p, ref S[1986]), ref S[1987]) + 1d)), J.O(L39, 30d, 10149994d, 4d, 0.8d, 0.4d, 2d));
if (J.T(J.M(J.Get(self, N.planters, ref S[1988]), N.every, ref S[1989], J.F1((_70, x_398) => J.Get(x_398, N.grown, ref S[1990]))))) { _ = J.Set(J.Get(J.Get(J.Get(G_385, N.state, ref S[1994]), N.folk, ref S[1995]), N.talked, ref S[1996]), N.corra, ref S[1997], 1d);
_ = J.M(self, N.finish, ref S[1998], "corra");
}
}

} } }
}
if (J.Eq(J.Get(G_385, N.level, ref S[1999]), (Val)("storm"))) { { Arr t158 = J.It(J.Get(self, N.planters, ref S[2000])); for (int it158 = 0; it158 < t158.n; it158++) { Val q_399 = t158.a[it158];
{ _ = J.M(J.Get(J.Get(q_399, N.sp, ref S[2001]), N.scale, ref S[2002]), N.setScalar, ref S[2003], (J.Xn(J.Get(J.Get(q_399, N.sp, ref S[2004]), N.scale, ref S[2005]), ref S[2006]) + (((J.T(J.Get(q_399, N.grown, ref S[2007])) ? 1d : 0.15d) - J.Xn(J.Get(J.Get(q_399, N.sp, ref S[2008]), N.scale, ref S[2009]), ref S[2010])) * Lib.Min(1d, (J.N(dt_384) * 3d)))));
} } }
}
if (J.Eq(J.Get(G_385, N.level, ref S[2011]), (Val)("bloom"))) { { Arr t159 = J.It(J.Get(self, N.pots, ref S[2012])); for (int it159 = 0; it159 < t159.n; it159++) { Val pt_400 = t159.a[it159];
{ double want_401 = ((J.T(J.Get(pt_400, N.grown, ref S[2013])) || J.T(J.M(self, N.done, ref S[2014], "tamsin"))) ? 1d : 0.15d);
_ = J.M(J.Get(J.Get(pt_400, N.sprout, ref S[2015]), N.scale, ref S[2016]), N.setScalar, ref S[2017], (J.Xn(J.Get(J.Get(pt_400, N.sprout, ref S[2018]), N.scale, ref S[2019]), ref S[2020]) + ((want_401 - J.Xn(J.Get(J.Get(pt_400, N.sprout, ref S[2021]), N.scale, ref S[2022]), ref S[2023])) * Lib.Min(1d, (J.N(dt_384) * 3d)))));
} } }
}
if (J.Eq(J.Get(G_385, N.level, ref S[2024]), (Val)("moon"))) { { Arr t160 = J.It(J.Get(self, N.mlamps, ref S[2025])); for (int it160 = 0; it160 < t160.n; it160++) { Val l_402 = t160.a[it160];
{ Val on_403 = (J.T(out Val t161, (Val)((J.N(J.Get(l_402, N.t, ref S[2027])) > 0d))) ? t161 : J.M(self, N.done, ref S[2028], "luma"));
if ((J.N(J.Get(l_402, N.t, ref S[2030])) > 0d)) { _ = J.Set(l_402, N.t, ref S[2032], (J.N(J.Get(l_402, N.t, ref S[2031])) - J.N(dt_384)));
}
_ = J.M(J.Get(J.Get(l_402, N.glow, ref S[2033]), N.scale, ref S[2034]), N.setScalar, ref S[2035], (J.T(on_403) ? (3d + Lib.Sin((J.N(J.Get(G_385, N.time, ref S[2036])) * 5d))) : 0.01d));
_ = J.M(J.Get(J.Get(J.Get(l_402, N.bulb, ref S[2037]), N.material, ref S[2038]), N.color, ref S[2039]), N.setHex, ref S[2040], (J.T(on_403) ? 15266047d : 3816016d));
} } }
}
if ((J.Eq(J.Get(G_385, N.level, ref S[2041]), (Val)("tee")) && !J.T(J.M(self, N.done, ref S[2042], "quill")))) { Val T_404 = J.Get(G_385, N.tee, ref S[2043]);
Val sc_405 = J.Get(self, N.qsc, ref S[2044]);
Val on_406 = J.M(J.Get(sc_405, N.pans, ref S[2045]), N.some, ref S[2046], J.F1((_71, pn_407) => (Val)(J.Eq(J.Get(J.Get(G_385, N.player, ref S[2047]), N.standingOn, ref S[2048]), J.Get(pn_407, N.plat, ref S[2049])))));
if (((!J.T(on_406) && J.Eq(J.M(T_404, N.weight, ref S[2050], sc_405, 0d), J.M(T_404, N.weight, ref S[2051], sc_405, 1d))) && (Math.Abs(J.N(J.Get(sc_405, N.s, ref S[2053]))) < 0.01d))) { if ((J.N(J.Set(self, N.qT, ref S[2057], J.Add(J.Get(self, N.qT, ref S[2056]), dt_384))) > 1.5d)) { _ = J.Set(J.Get(J.Get(J.Get(G_385, N.state, ref S[2061]), N.folk, ref S[2062]), N.talked, ref S[2063]), N.quill, ref S[2064], 1d);
_ = M_fx.burst_22(J.M(J.Get(sc_405, N.pivot, ref S[2065]), N.clone, ref S[2066]), J.O(L39, 50d, 16771232d, 6d, 1d, 0.4d, 2d));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(self, N.finish, ref S[2067], "quill");
}
} else { _ = J.Set(self, N.qT, ref S[2068], 0d);
}
}
if ((J.Eq(J.Get(G_385, N.level, ref S[2069]), (Val)("bub")) && !J.T(J.M(self, N.done, ref S[2070], "coral")))) { Val S_408 = J.Get(J.Get(G_385, N.state, ref S[2071]), N.folk, ref S[2072]);
{ Arr t163 = J.It(J.Get(self, N.chimes, ref S[2073])); for (int it163 = 0; it163 < t163.n; it163++) { Val c_409 = t163.a[it163];
{ { Arr t164 = J.It((Val)J.A0().AddAll(J.Get(J.Get(G_385, N.bub, ref S[2074]), N.bubbles, ref S[2075]))); for (int it164 = 0; it164 < t164.n; it164++) { Val b_410 = t164.a[it164];
{ if ((J.N(J.M(J.Get(b_410, N.pos, ref S[2079]), N.distanceTo, ref S[2080], J.Get(c_409, N.at, ref S[2081]))) < 2.4d)) { _ = J.M(J.Get(G_385, N.bub, ref S[2082]), N.pop, ref S[2083], b_410);
if (!J.T(J.GetK(J.Get(S_408, N.chimes, ref S[2084]), J.Get(c_409, N.i, ref S[2085])))) { _ = J.SetK(J.Get(S_408, N.chimes, ref S[2088]), J.Get(c_409, N.i, ref S[2087]), 1d);
_ = J.M(J.Get(J.Get(J.Get(c_409, N.bell, ref S[2089]), N.material, ref S[2090]), N.color, ref S[2091]), N.setHex, ref S[2092], 10152191d);
_ = J.M(J.Get(J.Get(J.Get(c_409, N.bell, ref S[2093]), N.material, ref S[2094]), N.emissive, ref S[2095]), N.setHex, ref S[2096], 2779776d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(G_385, N.save, ref S[2097]);
}
}
} } }
} } }
if (J.T(J.M(J.Get(S_408, N.chimes, ref S[2098]), N.every, ref S[2099], Lib.g_Boolean))) { _ = J.Set(J.Get(J.Get(J.Get(G_385, N.state, ref S[2103]), N.folk, ref S[2104]), N.talked, ref S[2105]), N.coral, ref S[2106], 1d);
_ = J.M(self, N.finish, ref S[2107], "coral");
}
}
if (((J.Eq(J.Get(G_385, N.level, ref S[2108]), (Val)("cap")) && !J.T(J.M(self, N.done, ref S[2109], "fennel"))) && J.T(J.M(J.Get(self, N.fcaps, ref S[2110]), N.every, ref S[2111], J.F1((_72, m_411) => (J.T(out Val t167, (J.T(out Val t168, J.Get(m_411, N.dir, ref S[2112])) ? (Val)((J.N(J.Get(m_411, N.size, ref S[2114])) > 0d)) : t168)) ? (Val)(((((J.Xn(J.Get(m_411, N.dir, ref S[2135]), ref S[2136]) * (J.Xn(J.Get(self, N.basket, ref S[2137]), ref S[2138]) - J.Xn(J.Get(m_411, N.@base, ref S[2139]), ref S[2140]))) + (J.Zn(J.Get(m_411, N.dir, ref S[2141]), ref S[2142]) * (J.Zn(J.Get(self, N.basket, ref S[2143]), ref S[2144]) - J.Zn(J.Get(m_411, N.@base, ref S[2145]), ref S[2146])))) / Lib.Hypot((J.Xn(J.Get(self, N.basket, ref S[2147]), ref S[2148]) - J.Xn(J.Get(m_411, N.@base, ref S[2149]), ref S[2150])), (J.Zn(J.Get(self, N.basket, ref S[2151]), ref S[2152]) - J.Zn(J.Get(m_411, N.@base, ref S[2153]), ref S[2154])))) > 0.9d)) : t167)))))) { _ = J.Set(J.Get(J.Get(J.Get(G_385, N.state, ref S[2158]), N.folk, ref S[2159]), N.talked, ref S[2160]), N.fennel, ref S[2161], 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.basket, ref S[2162]), N.clone, ref S[2163]), N.setY, ref S[2164], (J.Yn(J.Get(self, N.basket, ref S[2165]), ref S[2166]) + 1d)), J.O(L39, 60d, 14196991d, 6d, 1d, 0.4d, 2d));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(self, N.finish, ref S[2167], "fennel");
}
if (J.Eq(J.Get(G_385, N.level, ref S[2168]), (Val)("echo"))) { { Arr t170 = J.It(J.Get(self, N.bells, ref S[2169])); for (int it170 = 0; it170 < t170.n; it170++) { Val bl_412 = t170.a[it170];
{ if ((J.N(J.Get(bl_412, N.t, ref S[2171])) > 0d)) { _ = J.Set(bl_412, N.t, ref S[2173], (J.N(J.Get(bl_412, N.t, ref S[2172])) - J.N(dt_384)));
}
_ = J.Set(bl_412, N.swing, ref S[2175], (J.N(J.Get(bl_412, N.swing, ref S[2174])) * Lib.Max(0d, (1d - (J.N(dt_384) * 1.5d)))));
_ = J.Set(J.Get(J.Get(bl_412, N.b, ref S[2180]), N.rotation, ref S[2181]), N.z, ref S[2182], ((Lib.Sin((J.N(J.Get(G_385, N.time, ref S[2178])) * 9d)) * 0.4d) * J.N(J.Get(bl_412, N.swing, ref S[2179]))));
} } }
}
Val b_387 = J.Get(self, N.box, ref S[2183]);
if ((J.N(J.Get(b_387, N.t, ref S[2185])) > 0d)) { _ = J.Set(b_387, N.t, ref S[2187], (J.N(J.Get(b_387, N.t, ref S[2186])) - J.N(dt_384)));
_ = J.Set(J.Tmp(out Val t172, J.Get(J.Get(self, N.crank, ref S[2188]), N.rotation, ref S[2189])), N.x, ref S[2191], (J.Xn(t172, ref S[2190]) + (J.N(dt_384) * 8d)));
if ((J.N(J.Get(b_387, N.t, ref S[2193])) <= 0d)) { _ = J.Set(b_387, N.winds, ref S[2194], 0d);
}
}
if ((J.N(J.Get(b_387, N.play, ref S[2196])) > 0d)) { _ = J.Set(b_387, N.play, ref S[2198], (J.N(J.Get(b_387, N.play, ref S[2197])) - J.N(dt_384)));
_ = J.Set(J.Tmp(out Val t173, J.Get(J.Get(self, N.crank, ref S[2199]), N.rotation, ref S[2200])), N.x, ref S[2202], (J.Xn(t173, ref S[2201]) + (J.N(dt_384) * 4d)));
}
if (J.Eq(J.Get(G_385, N.level, ref S[2203]), (Val)("tide"))) { bool low_413 = (J.Eq(J.Get(J.Get(G_385, N.tide, ref S[2204]), N.phase, ref S[2205]), (Val)("low")) || (J.Eq(J.Get(J.Get(G_385, N.tide, ref S[2206]), N.phase, ref S[2207]), (Val)("falling")) && (J.N((J.Is1(out Val t176, J.Get(G_385, N.tide, ref S[2210])) && J.NN(out Val t177, J.Get(t176, N.tideK, ref S[2211])) ? J.CS(t177, t176) : default(Val))) < 0.15d)));
Val F_414 = J.Get(J.Get(G_385, N.state, ref S[2212]), N.folk, ref S[2213]);
{ Arr t178 = J.It(J.Get(self, N.bottles, ref S[2214])); for (int it178 = 0; it178 < t178.n; it178++) { Val bt_415 = t178.a[it178];
{ bool on_416 = (!J.T(J.GetK(J.Get(F_414, N.bottles, ref S[2215]), J.Get(bt_415, N.i, ref S[2216]))) && J.Eq(J.Get(J.Get(G_385, N.tide, ref S[2217]), N.phase, ref S[2218]), (Val)("low")));
_ = J.Set(J.Get(bt_415, N.g, ref S[2220]), N.visible, ref S[2221], on_416);
if (on_416) { _ = J.Set(J.Tmp(out Val t180, J.Get(J.Get(bt_415, N.g, ref S[2222]), N.rotation, ref S[2223])), N.y, ref S[2225], J.Add(J.Y(t180, ref S[2224]), dt_384));
if ((Lib.Hypot((J.Xn(pl_386, ref S[2235]) - J.Xn(J.Get(bt_415, N.p, ref S[2236]), ref S[2237])), (J.Yn(pl_386, ref S[2238]) - J.Yn(J.Get(bt_415, N.p, ref S[2239]), ref S[2240])), (J.Zn(pl_386, ref S[2241]) - J.Zn(J.Get(bt_415, N.p, ref S[2242]), ref S[2243]))) < 1.6d)) { _ = J.SetK(J.Get(F_414, N.bottles, ref S[2246]), J.Get(bt_415, N.i, ref S[2245]), 1d);
_ = J.Set(J.Get(F_414, N.talked, ref S[2248]), N.marrow, ref S[2249], 1d);
_ = M_audio.sfx_20((Val)("spark"), default(Val));
_ = M_fx.burst_22(J.Get(bt_415, N.p, ref S[2250]), J.O(L7, 20d, 10485712d, 4d, 0.6d, 0.4d));
Val n_417 = J.M(J.Get(F_414, N.bottles, ref S[2251]), N.reduce, ref S[2252], J.F2((_73, a_418, c_419) => J.Add(a_418, c_419)), 0d);
_ = J.M(J.Get(G_385, N.ui, ref S[2253]), N.hint, ref S[2254], ((J.N(n_417) < 3d) ? string.Concat("A bottle with a letter in it &nbsp;", J.S(n_417), " / 3") : "That's all three bottles! Take them back to Marrow."), 4d);
_ = J.M(G_385, N.save, ref S[2255]);
}
}
} } }
}
if (J.T(J.Get(self, N.moth, ref S[2256]))) { _ = J.M(J.Get(self, N.moth, ref S[2257]), N.update, ref S[2258], dt_384);
if (J.T(J.Get(J.Get(self, N.moth, ref S[2259]), N.dead, ref S[2260]))) { _ = J.Set(self, N.moth, ref S[2261], Val.Null);
}
} else if (((!J.T(J.Get(G_385, N.cut, ref S[2262])) && !J.T(J.Get(G_385, N.camView, ref S[2263]))) && (J.Set(self, N.mothT, ref S[2267], (J.Gn(self, N.mothT, ref S[2266]) - J.N(dt_384))) <= 0d))) { _ = J.Set(self, N.mothT, ref S[2268], (50d + (Lib.Random() * 70d)));
Val h_420 = (J.NN(out Val t183, J.Get(G_385, N.heartOf, ref S[2269])) ? J.GetK(t183, J.Get(G_385, N.level, ref S[2270])) : default(Val));
if (((J.T(h_420) && J.T(J.Get(h_420, N.awake, ref S[2271]))) || J.Eq(J.Get(G_385, N.level, ref S[2272]), (Val)("home")))) { double a_421 = (Lib.Random() * 6.28d);
Val at_422 = J.M(v3_15, N.set, ref S[2273], (J.Xn(pl_386, ref S[2274]) + (Lib.Cos(a_421) * 14d)), J.Y(pl_386, ref S[2275]), (J.Zn(pl_386, ref S[2276]) + (Lib.Sin(a_421) * 14d)));
double gy_423 = M_world.groundAt_145(J.Xn(at_422, ref S[2277]), J.Zn(at_422, ref S[2278]), (J.Yn(pl_386, ref S[2279]) + 8d));
if ((gy_423 > (-1000000000d))) { _ = J.Set(at_422, N.y, ref S[2280], (gy_423 + 1.6d));
_ = J.Set(self, N.moth, ref S[2281], J.New((Val)Moth_19, G_385, at_422));
_ = M_audio.sfx_20((Val)("twinkle"), default(Val));
}
}
}

return default(Val);
}
}
}

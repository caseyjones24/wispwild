// Folk of the other worlds: one person on each, by the ship's landing, with a small favour that uses that world's rule.
// Each favour pays a sun shard (G.missions.extra), so the people are part of the road to the sun.
//   Ferro, Cinderglass: her glass kiln. Fire makes the glass glow; water while it glows sets it. Too slow and it cools.
//   Brannoch, Rimehollow: his door is frozen shut under three slabs of ice. Fire melts them.
//   Pell, Clockroot: her music box only plays while its spring is wound. Three gusts on the crank, quickly.
//   Quill, Teeterfall: a market scale with a sack of four; make the other pan weigh exactly four (a stone and two splashes).
//   Coral, Bubblemere: three chimes on posts; blow a bubble under each and gust it into the bell.
//   Fennel, Capwood: three little caps to tilt (gust) so they point at her basket.
//   Wynn, Echovale: two bells far apart to ring in the same breath (an echo stone beside one of them).
//   Iris, Prismhold: three window crystals, each to hold a different spell (fire, water, wind) at once.
//   Wenna, Ringwold: three moon-lilies in a sealed glasshouse; water goes in at an eye ring outside and out of its twin inside.
//   Marrow, Tidewell: three bottles wash up on the sandbars at low tide. Grab them before the sea takes them back.
// And anywhere awake, now and then: a mote moth. It flits off; any spell or a touch bursts it into motes.
// State key `folk` ({ talked: { ferro: 1 }, bottles: [0/1 x3] }).
import * as THREE from 'three';
import { P, groundAt, colliders, TBARS, STORM } from './world.js';
import { patchLit, shiny } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Keeper } from './entities.js';

const v3 = new THREE.Vector3(), v3f = new THREE.Vector3();
const FOLK = {
  ferro: { world: 'cinder', name: 'Ferro, the glassblower', side: 1, quest: 'Help Ferro set her glass',
    hello: ['Watch your step, there\'s lava everywhere! I\'m Ferro, and I make glass. At least, I do when my kiln\'s working.', 'It\'s gone cold, and there\'s a piece still inside. I need fire to melt the glass, and then water to set it while it\'s still glowing.', 'If you can do that for me, I\'ll give you the most beautiful thing I ever found in there.'],
    thanks: ['Look at that, it\'s perfect! Here, this is yours. I found it in the bottom of the kiln the first time I lit it, and it\'s never stopped being warm.'] },
  brannoch: { world: 'rime', name: 'Brannoch, the smith', side: -1, quest: 'Thaw Brannoch\'s door',
    hello: ['Don\'t laugh. I\'m a blacksmith, and I\'m locked out of my own forge. Three slabs of ice, right across the door, and the only fire for miles is on the other side.', 'You look like you know a bit about fire. Could you melt them for me?'],
    thanks: ['Much obliged. Take this. It came down on the ice the night it all went cold, and it\'s never stopped glowing. I don\'t like to look at it.'] },
  pell: { world: 'clock', name: 'Pell, the tinker', side: 1, quest: 'Wind up Pell\'s music box',
    hello: ['Can you hear that? Exactly! Nothing! My music box hasn\'t played a note since the gears stopped turning.', 'You can wind it up with gusts of wind. You\'ll need a few, one right after the other, or the spring slips and you have to start again.'],
    thanks: ['There it is! My grandmother used to play me that tune. This was tucked away inside the box, and I\'d like you to have it.'] },
  marrow: { world: 'tide', name: 'Marrow, the beachcomber', side: -1, quest: 'Find Marrow\'s three bottles',
    hello: ['The sea stole my letters! It washed them right off my porch. They\'re in three bottles, somewhere out on the sandbars.', 'You can only see them at low tide, so you\'ll need to be quick. When the water comes back up, it takes them away again.'],
    thanks: ['You found all three! I thought I\'d lost those forever. Here, this washed up on the beach, and I think you should have it.'] },
  tamsin: { world: 'bloom', name: 'Tamsin, the gardener', side: 1, quest: 'Grow Tamsin\'s three seedlings',
    hello: ['Oh, a visitor! And you\'ve got water with you? My poor seedlings haven\'t had a drop since it got dark.', 'There are three pots. Give them some water and they\'ll shoot right up. The middle one\'s covered in thorns, so you\'ll have to burn those off first.'],
    thanks: ['Look at them grow! This was inside one of the flowers when it opened. I think it\'s meant for you.'] },
  luma: { world: 'moon', name: 'Luma, the lamplighter', side: -1, quest: 'Light Luma\'s three moon lamps at once',
    hello: ['Careful where you walk! Around here, the ground\'s only solid where there\'s light on it.', 'I\'ve got three moon lamps, but they burn out in seconds. If all three are lit at the same time, you can see the old path. I\'ve never been quick enough to do it by myself.'],
    thanks: ['We did it! Did you see the path? Here, take this. It fell out of the sky the night the sun went dim.'] },
  sef: { world: 'dune', name: 'Sef, the caravan guide', side: 1, quest: 'Dig out Sef\'s three chests',
    hello: ['A sandstorm hit us last night and buried everything I own. There are three chests somewhere under those piles of sand.', 'Digging\'s no use, the sand just slides back in. But if you can make some wind, you could blow it all away.'],
    thanks: ['All three, and there isn\'t a single grain of sand inside! Take this. I\'ve sold everything else I ever owned, but I could never bring myself to sell this.'] },
  corra: { world: 'storm', name: 'Corra, the rain-keeper', side: -1, quest: 'Bring rain to Corra\'s three planters',
    hello: ['It hasn\'t rained on my three planters in weeks, and everything\'s dying. The clouds up here just float past and ignore us.', 'Put a little water in a cloud, then push it over a planter, and it\'ll rain. Don\'t put too much in, though, or you\'ll get a thundercloud and burn everything to a crisp.'],
    thanks: ['Listen to that! Real rain! Here, this landed on my roof the night the sun went dim. I\'d like you to have it.'] },
  quill: { world: 'tee', name: 'Quill, the weigher', side: -1, quest: 'Balance Quill\'s market scale',
    hello: ['I need some help with my scale. There\'s a sack of flour on one side that weighs four, and nothing on the other side.', 'Put exactly four on the empty side so it balances. A stone weighs two, and a splash of water weighs one. Don\'t stand on it yourself, or you\'ll throw it off!'],
    thanks: ['Perfectly level! You\'re a natural. Take this. I found it at the bottom of the flour sack, and I\'ve never worked out how it got there.'] },
  wenna: { world: 'ring', name: 'Wenna, the lily keeper', side: 1, quest: 'Water Wenna\'s moon-lilies',
    hello: ['My moon-lilies are locked in that glasshouse, and the door rusted shut years ago. They\'re so thirsty, and I can\'t get in to water them.', 'See that little stone ring by the path? Whatever goes in there comes out of another ring inside the glasshouse. Throw some water through it, once for each of the three lilies.'],
    thanks: ['They\'re opening! All three of them! You\'re wonderful. Here, I found this under the flower beds.'] },
  wendel: { world: 'wool', name: 'Wendel, the shepherd', side: 1, quest: 'Bring Wendel\'s three strays home',
    hello: ['Three of my lumbs jumped the wall into the far corner, and now they can\'t work out how to get back.', 'They back away if you walk at them, but they\'ll come to water. Splash some on the ground to lead them through the gap at the east end of the wall, then into my pen over here.'],
    thanks: ['All three home safe, thank you! You\'d make a good shepherd. Take this, I found it tangled up in their wool.'] },
  ivo: { world: 'gliss', name: 'Ivo, the ice-cutter', side: 1, quest: 'Fill the three bays of Ivo\'s ice-house',
    hello: ['I cut all this ice, and none of it\'s where it should be! My ice-house is west along the shore, past where that big old tusker lives.', 'I need one block in each of the three bays at the back. If you push a block it\'ll slide until it hits something, but it stops on snow, and there\'s snow in the bays. Think before you push!'],
    thanks: ['All three, and perfectly straight! That\'ll keep the village going until spring. Here, I found this frozen inside one of the blocks.'] },
  marlo: { world: 'mum', name: 'Marlo, the troupe master', side: -1, quest: 'Put Marlo\'s three players on their marks',
    hello: ['It\'s opening night, and all my actors have turned into bronze statues! I need all three of them standing on their marks, on the stage past the maypole.', 'A bit of fire wakes them up, and then they copy the way you walk. Splash them with water and they\'ll stop. The silver mask does everything backwards, and the one on the end always goes the wrong way.'],
    thanks: ['They\'re all in their places! What a performance! Here, somebody dropped this in the ticket box.'] },
  posy: { world: 'span', name: 'Posy, the post-runner', side: 1, quest: 'Send Posy\'s three parcels down their lines',
    hello: ['I\'ve got three parcels to deliver to three cottages, and all my ropeways are broken. One goes uphill, one sags in the middle, and the third one does both.', 'Terra makes the posts taller, and fire pulls the ropes tight. Once it\'s downhill all the way, give the parcel a push with some wind.'],
    thanks: ['All three delivered, and nothing\'s broken! You could have my job. This has been in our lost property for years, so I think it\'s yours now.'] },
  pim: { world: 'sway', name: 'Pim, the bridgewright', side: 1, quest: 'Level the three planks of Pim\'s bridge',
    hello: ['That bridge is my only way home, and I can\'t get across. Each plank hangs on its own vine. One\'s too high, and the other two are too low.', 'Water makes a vine grow longer, so the plank goes down. Fire makes it shorter, so the plank goes up. Get all three level, please. I always trip over it in the dark!'],
    thanks: ['That\'s perfect! I can go home tonight! Here, this rolled out of my woodpile, and I\'d like you to have it.'] },
  ottilie: { world: 'slip', name: 'Ottilie, the potter', side: 1, quest: 'Throw and fire three jugs on Ottilie\'s wheels',
    hello: ['I\'ve got three jugs to make, but the clay\'s dried out and my arms are too sore to turn the wheels.', 'Wet the clay, then use some wind to spin the wheel. When it looks like a jug, bake it with fire. Don\'t bake it too early, or you\'ll have made me a brick!'],
    thanks: ['Three lovely jugs, and not one crack! The last one rattled when I picked it up, and this was inside.'] },
  hobb: { world: 'lode', name: 'Hobb, the smith', side: 1, quest: 'Bring Hobb\'s three tool chests to his barrow',
    hello: ['The wind\'s blown my three tool chests all over the moor! Normally the magnet stone in my barrow would pull them back, but it\'s too close to my forge, and hot stones don\'t work.', 'If you cool that stone down, it\'ll pull in any chest that\'s close enough. You\'ll have to push the far ones nearer with some wind first.'],
    thanks: ['All three, and there isn\'t a scratch on them! This was rattling around at the bottom of the last one. I\'ve worked with metal all my life, and I don\'t know what it is.'] },
  bram: { world: 'trun', name: 'Bram, the porter', side: -1, quest: 'Bring Bram\'s cart home to the shed',
    hello: ['The brake snapped on my parcel cart, and it rolled all the way to the end of the siding. I can\'t push it back up by myself.', 'Use steam to drive it up to the depot. After that it\'ll roll down to the shed on its own, but check the switch first. The shed\'s on the track that goes south.'],
    thanks: ['It\'s home, and every parcel\'s still dry! This fell out of one of the crates. There\'s no name on it, so I think you should have it.'] },
  brook: { world: 'weir', name: 'Brook, the goatherd', side: -1, quest: 'Fill Brook\'s three goat troughs',
    hello: ['My goats are so thirsty! There are three troughs at the end of the south channel, but only a tiny trickle ever gets there.', 'The spring shares its water between all the channels. If you block off some of the others, more of it will come south, and that should fill all three.'],
    thanks: ['Listen to them slurping! All three are full! You\'re really good at this. Here, this was at the bottom of one of the troughs.'] },
  hollis: { world: 'tind', name: 'Hollis, the beekeeper', side: 1, quest: 'Calm Hollis\'s bees with smoke',
    hello: ['My bees have been so grumpy since everything went gray. There are three hives in the grass, west of here, and they won\'t let me anywhere near the honey.', 'Smoke calms them down. Light the grass so that the wind blows the smoke over each hive. You can change the wind if you need to, but please don\'t set fire to the hives!'],
    thanks: ['They\'ve gone all sleepy! Listen to that hum. I\'ll have honey by tomorrow! Here, I found this in one of the combs.'] },
  aldo: { world: 'year', name: 'Aldo, the orchard keeper', side: -1, quest: 'Take Aldo\'s apple tree through the seasons',
    hello: ['My apple tree went to sleep when winter came, and winter never ended. I haven\'t had an apple in years.', 'It needs to go through the seasons again. Spring first, so it flowers. Then summer, so the apples grow. Then autumn, so they get ripe. If you mix them up, it\'ll have to start over.'],
    thanks: ['Look at them all! A whole basket of apples, and they\'re so red! Take this. I found it in the ground when I first planted that tree.'] },
  tobin: { world: 'roll', name: 'Tobin, the bowler', side: 1, quest: 'Bowl a strike on Tobin\'s lane',
    hello: ['I\'ve got a bowling lane just east of here, between the gate and the hut. Nobody\'s knocked down all six pins in one go since I lost my good boulder.', 'There\'s a new boulder at the top of the lane. Hit it with a gust and send it down. You have to get all six at once, or they stand back up.'],
    thanks: ['A strike! All six of them! I haven\'t seen one of those since I was a boy. Here, you\'ve earned this.'] },
  coral: { world: 'bub', name: 'Coral, the chime-maker', side: -1, quest: 'Ring Coral\'s three bubble chimes',
    hello: ['My chimes only ring when a bubble floats into them. I\'ve hung them up nice and high, but the bubbles always drift off the wrong way.', 'There\'s a sea flower under each chime. Splash it with water to blow a bubble, then use a little gust to push the bubble into the chime. There are three of them.'],
    thanks: ['All three! Isn\'t that lovely? I found this inside a bubble once, and I\'d like you to have it.'] },
  fennel: { world: 'cap', name: 'Fennel, the spore-gatherer', side: 1, quest: 'Tilt Fennel\'s three caps at her basket',
    hello: ['I\'m trying to collect spores in this basket, but my three little mushrooms keep firing them off in the wrong direction.', 'A gust of wind will tilt a mushroom. If you tip all three so they point at my basket, the spores should fly right in.'],
    thanks: ['Look at that, they\'re all going in! Here, I found this at the bottom of the basket. I don\'t think it\'s a spore.'] },
  wynn: { world: 'echo', name: 'Wynn, the bell-ringer', side: -1, quest: 'Ring Wynn\'s two bells together',
    hello: ['I\'ve got two bells that are meant to be rung together. The trouble is, one\'s here and the other\'s way out in the valley, so nobody can do both at once.', 'But an echo could! That stone next to my bell copies any spell you cast there, a few seconds later. If you can get both bells to ring at the same moment, I\'ll give you something special.'],
    thanks: ['Did you hear that? They sounded like one bell! I\'ve waited my whole life to hear that. Here, this is for you.'] },
  iris: { world: 'prism', name: 'Iris, the glazier', side: 1, quest: 'Color Iris\'s three window crystals',
    hello: ['I\'m making a stained glass window out of three crystals. Each one takes on the color of the last spell that hit it.', 'I want three different colors, please. So that\'s one with fire, one with water, and one with wind.'],
    thanks: ['Oh, that\'s gorgeous! Look at the light coming through it! Here, this was right in the middle of the biggest crystal when I cut it open.'] },
};

const IRIS_COL = { none: 0x6a6480, fire: 0xff7a30, water: 0x3a8ad8, wind: 0x9ae8ff };
class Moth { // a fat little moth full of motes
  constructor(G, at) {
    this.G = G; this.pos = at.clone(); this.t = 0; this.life = 25; this.dir = Math.random() * 6.28; this.dead = false; this.level = G.level;
    const g = new THREE.Group(), body = new THREE.Mesh(new THREE.SphereGeometry(0.28, 10, 8), new THREE.MeshBasicMaterial({ color: 0xffd25a })); body.scale.set(0.8, 0.8, 1.3); g.add(body);
    this.wings = [-1, 1].map((s) => { const w = new THREE.Mesh(new THREE.CircleGeometry(0.42, 10), new THREE.MeshBasicMaterial({ color: 0xfff0c0, transparent: true, opacity: 0.8, side: THREE.DoubleSide })); w.position.x = s * 0.35; g.add(w); return w; });
    g.add(glowSprite(0xffd25a, 2.4, 0.5)); g.userData.global = true; G.scene.add(g); this.o = g;
  }
  update(dt) {
    const G = this.G, pl = G.player.pos; this.t += dt; this.life -= dt; const d = Math.hypot(pl.x - this.pos.x, pl.z - this.pos.z);
    if (d < 7) this.dir = Math.atan2(this.pos.z - pl.z, this.pos.x - pl.x) + Math.sin(this.t * 3) * 0.8; else this.dir += (Math.random() - 0.5) * dt * 4;
    const sp = d < 7 ? 6.2 : 2.5; this.pos.x += Math.cos(this.dir) * sp * dt; this.pos.z += Math.sin(this.dir) * sp * dt;
    const gy = groundAt(this.pos.x, this.pos.z, this.pos.y + 4); this.pos.y += ((gy === -Infinity ? this.pos.y : gy + 1.6 + Math.sin(this.t * 2.5) * 0.6) - this.pos.y) * Math.min(1, dt * 3);
    this.o.position.copy(this.pos); this.o.rotation.y = -this.dir + Math.PI / 2; this.wings.forEach((w, j) => { w.rotation.y = (j ? 1 : -1) * (0.3 + Math.abs(Math.sin(this.t * 18)) * 1.1); });
    if (Math.random() < dt * 10) spawn(this.pos, { x: 0, y: -0.3, z: 0 }, { color: 0xffd25a, life: 0.6, size: 0.25 });
    if (Math.hypot(pl.x - this.pos.x, pl.y + 1 - this.pos.y, pl.z - this.pos.z) < 1.2) this.pop();
    if (this.life <= 0 || G.level !== this.level) { this.dead = true; burst(this.pos, { n: 10, color: 0xfff0c0, speed: 2, life: 0.5, size: 0.3 }); this.G.scene.remove(this.o); }
  }
  pop() { if (this.dead) return; const G = this.G; this.dead = true; G.scene.remove(this.o); sfx('pop'); sfx('spark'); burst(this.pos, { n: 50, color: 0xffd25a, speed: 6, life: 0.8, size: 0.45 }); G.addMotes(20); G.ui.hint('A mote moth! &nbsp;+20 motes', 3); rumble(0.3, 0.3, 120); }
}

export class Folk {
  constructor(G) {
    this.G = G; const st = G.state; st.folk = st.folk || {}; const F = st.folk; F.talked = F.talked || {}; F.bottles = F.bottles || [0, 0, 0];
    const s = G.scene, stone = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a7a6a, flatShading: true })), wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x7a5a3a, flatShading: true }));
    const lv = (o, l) => { o.userData.level = l; s.add(o); return o; };
    this.people = {};
    for (const [id, d] of Object.entries(FOLK)) { // by the landing, a few steps to the side
      const m = G.voyage.moors[d.world], side = new THREE.Vector3(-m.dir.z, 0, m.dir.x).multiplyScalar(d.side), pos = m.shore.clone().addScaledVector(m.dir, -5).addScaledVector(side, 7); pos.y = groundAt(pos.x, pos.z, pos.y + 6);
      const k = new Keeper(id, pos, s); k.model.userData.level = d.world; const prop = pos.clone().addScaledVector(side, 2.6).addScaledVector(m.dir, -0.6); prop.y = groundAt(prop.x, prop.z, prop.y + 6);
      this.people[id] = { id, d, k, pos, prop, sh: G.missions.extra(d.world, 'folk-' + id, d.quest, () => !!G.state.folk.talked[id]) };
    }
    G.slip?.ottSetup(this.people.ottilie.prop); // Ottilie's three wheels by the landing
    G.lode?.hobbSetup(this.people.hobb.prop); // Hobb's barrow stone and his three chests live with the moor's iron
    // Ferro's kiln: a squat dome with a mouth; glows when fired
    { const P0 = this.people.ferro.prop, g = lv(new THREE.Group(), 'cinder'); g.position.copy(P0); const dome = new THREE.Mesh(new THREE.SphereGeometry(1.3, 12, 8, 0, 6.283, 0, 1.6), stone); g.add(dome);
      const mouth = new THREE.Mesh(new THREE.CircleGeometry(0.5, 10), new THREE.MeshBasicMaterial({ color: 0x1a1010 })); mouth.position.set(0, 0.5, 1.28); g.add(mouth); this.kilnMouth = mouth; this.kilnGlow = glowSprite(0xff8030, 0.01, 0.9); this.kilnGlow.position.y = 0.8; g.add(this.kilnGlow);
      colliders.push({ x: P0.x, z: P0.z, r: 1.3, top: P0.y + 1.3 }); this.kiln = { pos: P0, top: P0.clone().setY(P0.y + 0.9), hot: 0 }; }
    // Brannoch's hut with three ice slabs over the door
    { const P0 = this.people.brannoch.prop, g = lv(new THREE.Group(), 'rime'); g.position.copy(P0); const hut = new THREE.Mesh(new THREE.BoxGeometry(3, 2.4, 3), wood); hut.position.y = 1.2; g.add(hut);
      const roof = new THREE.Mesh(new THREE.ConeGeometry(2.6, 1.6, 4), new THREE.MeshLambertMaterial({ color: 0xe8f0f8 })); roof.position.y = 3.2; roof.rotation.y = 0.785; g.add(roof);
      const ice = shiny({ color: 0xbfe8ff, transparent: true, opacity: 0.8, roughness: 0.1, flatShading: true });
      this.slabs = [0, 1, 2].map((i) => { const m = new THREE.Mesh(new THREE.BoxGeometry(1.4, 0.6, 0.4), ice); m.position.set(0, 0.4 + i * 0.62, 1.6); m.rotation.z = (i - 1) * 0.12; g.add(m); return m; });
      { const lea = new THREE.MeshLambertMaterial({ color: 0xb04a3a }), st = shiny({ color: 0xd0dce8, roughness: 0.3 }); for (const s of [-1, 1]) { const b = new THREE.Group(), f = new THREE.Mesh(new THREE.BoxGeometry(0.13, 0.1, 0.3), lea), l = new THREE.Mesh(new THREE.CylinderGeometry(0.07, 0.075, 0.2, 10), lea), i = new THREE.Mesh(new THREE.BoxGeometry(0.025, 0.09, 0.36), st); f.position.set(0, 0.12, 0.05); l.position.set(0, 0.24, -0.05); i.position.y = 0.035; b.add(f, l, i); b.position.set(1.05 + s * 0.11, 0.02, 1.72 + s * 0.05); b.rotation.y = s * 0.12; g.add(b); } } // Isa's skates, by the door
      colliders.push({ x: P0.x, z: P0.z, r: 1.7, top: P0.y + 2.4 }); this.hut = { pos: P0, door: P0.clone() }; this.hut.door.y += 1; }
    // Pell's music box: a brass box with a crank wheel
    { const P0 = this.people.pell.prop, g = lv(new THREE.Group(), 'clock'); g.position.copy(P0); const box = new THREE.Mesh(new THREE.BoxGeometry(1.4, 0.9, 1), new THREE.MeshLambertMaterial({ color: 0xc09040 })); box.position.y = 0.45; g.add(box);
      const wheel = new THREE.Mesh(new THREE.TorusGeometry(0.42, 0.07, 5, 12), new THREE.MeshLambertMaterial({ color: 0x6a5030 })); wheel.position.set(0.8, 0.55, 0); wheel.rotation.y = Math.PI / 2; g.add(wheel); this.crank = wheel;
      colliders.push({ x: P0.x, z: P0.z, r: 0.9, top: P0.y + 0.9 }); this.box = { pos: P0, winds: 0, t: 0, play: 0 }; }
    // Marrow's three bottles, out on the sandbars
    { const glass = shiny({ color: 0x6ad8a0, transparent: true, opacity: 0.75, roughness: 0.1 }); const spots = [TBARS[0][2], TBARS[1][2], TBARS[0][3]];
      this.bottles = spots.map(([x, z], i) => { const p = P('tide', x, z, 0.25), g = lv(new THREE.Group(), 'tide'); g.position.copy(p); const b = new THREE.Mesh(new THREE.CylinderGeometry(0.18, 0.22, 0.6, 8), glass); b.rotation.z = 1.3; g.add(b);
        const n = new THREE.Mesh(new THREE.CylinderGeometry(0.08, 0.1, 0.22, 6), glass); n.position.set(-0.38, 0.08, 0); n.rotation.z = 1.3; g.add(n); g.add(glowSprite(0xbfffe0, 1.2, 0.4)); return { p, g, i }; }); }
    // Wenna's glasshouse: sealed, with three moon-lilies inside; an eye ring by the path, its twin inside over the beds
    { const p = this.people.wenna, m = G.voyage.moors.ring, sd = new THREE.Vector3(-m.dir.z, 0, m.dir.x).multiplyScalar(p.d.side), H = p.pos.clone().addScaledVector(sd, 7).addScaledVector(m.dir, -3), Rg = G.ring; H.y = groundAt(H.x, H.z, H.y + 6);
      const glass = new THREE.MeshLambertMaterial({ color: 0xd8ecff, transparent: true, opacity: 0.3, depthWrite: false }), ct = Rg.court(H, 3.4, 4.5, glass); ct.dome = true;
      const dome = new THREE.Mesh(new THREE.SphereGeometry(3.4, 16, 8, 0, 6.283, 0, Math.PI / 2), glass); dome.position.y = 4.5; ct.g.add(dome);
      for (let k = 0; k < 8; k++) { const a = k / 8 * 6.283, rib = new THREE.Mesh(new THREE.BoxGeometry(0.14, 4.6, 0.14), wood); rib.position.set(Math.sin(a) * 3.42, 2.2, Math.cos(a) * 3.42); ct.g.add(rib); }
      const arc = new THREE.Mesh(new THREE.TorusGeometry(3.4, 0.08, 4, 28, Math.PI), wood); arc.position.y = 4.5; ct.g.add(arc); const arc2 = arc.clone(); arc2.rotation.y = Math.PI / 2; ct.g.add(arc2);
      const soil = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a3a2a })), stemM = patchLit(new THREE.MeshLambertMaterial({ color: 0x5a9a5a })), petalM = new THREE.MeshLambertMaterial({ color: 0xe8e0ff, emissive: 0x3a3060 });
      this.lilies = [-1.4, 0, 1.4].map((o) => { const q = H.clone().addScaledVector(sd, 0.9).addScaledVector(m.dir, o), g = lv(new THREE.Group(), 'ring'); g.position.copy(q);
        const bed = new THREE.Mesh(new THREE.BoxGeometry(1.0, 0.5, 1.0), wood); bed.position.y = 0.25; g.add(bed); const dirt = new THREE.Mesh(new THREE.BoxGeometry(0.85, 0.06, 0.85), soil); dirt.position.y = 0.5; g.add(dirt);
        const st = new THREE.Mesh(new THREE.CylinderGeometry(0.04, 0.06, 0.9, 5), stemM); st.position.y = 0.95; st.rotation.z = 0.5; g.add(st); const bud = new THREE.Mesh(new THREE.SphereGeometry(0.2, 8, 6), petalM); bud.position.set(-0.2, 1.3, 0); bud.scale.y = 1.4; g.add(bud);
        const fl = new THREE.Group(); fl.position.set(0, 1.45, 0); fl.visible = false; g.add(fl); for (let i = 0; i < 6; i++) { const pe = new THREE.Mesh(new THREE.SphereGeometry(0.3, 8, 5), petalM); const a = i / 6 * 6.283; pe.scale.set(1, 0.3, 0.5); pe.position.set(Math.cos(a) * 0.32, 0, Math.sin(a) * 0.32); pe.rotation.y = -a; fl.add(pe); }
        return { p: q.clone().setY(q.y + 1.0), st, bud, fl, open: false }; });
      const a = Rg.addRing(p.pos.clone().addScaledVector(m.dir, -3.5).addScaledVector(sd, 1.5), Math.atan2(-m.dir.x, -m.dir.z), { eye: true }); a.base.y = a.g.position.y = groundAt(a.base.x, a.base.z, a.base.y + 6); Rg.place(a);
      const b = Rg.addRing(H.clone().addScaledVector(sd, -2.1), Math.atan2(sd.x, sd.z), { eye: true, wall: 1.2, h: 2.4 }); Rg.link(a, b, 0x8aff9a); this.lilyEye = a;
      Rg.wanted.push((kind) => kind === 'water' && !this.done('wenna') ? this.lilies.filter((l) => !l.open).map((l) => l.p) : []); }
    // Aldo's apple tree: spring, summer, autumn in that order ripens it, and the apples fall into his basket
    { const p = this.people.aldo, m = G.voyage.moors.year, sd = new THREE.Vector3(-m.dir.z, 0, m.dir.x).multiplyScalar(p.d.side), T = p.pos.clone().addScaledVector(sd, 4.5).addScaledVector(m.dir, -2.5); T.y = groundAt(T.x, T.z, T.y + 6);
      const g = lv(new THREE.Group(), 'year'); g.position.copy(T); const bark = patchLit(new THREE.MeshLambertMaterial({ color: 0x6a4a30, flatShading: true })), leaf = patchLit(new THREE.MeshLambertMaterial({ color: 0xe8f0f8, flatShading: true }));
      const tr = new THREE.Mesh(new THREE.CylinderGeometry(0.25, 0.4, 2.6, 6), bark); tr.position.y = 1.3; g.add(tr); const crown = new THREE.Group(); crown.position.y = 3.2; g.add(crown);
      for (let k = 0; k < 4; k++) { const a = k / 4 * 6.283, c = new THREE.Mesh(new THREE.IcosahedronGeometry(1.1, 0), leaf); c.position.set(Math.cos(a) * 0.9, (k % 2) * 0.4, Math.sin(a) * 0.9); crown.add(c); }
      const bl = new THREE.Group(), pink = new THREE.MeshBasicMaterial({ color: 0xffc8dc }); for (let k = 0; k < 10; k++) { const b = new THREE.Mesh(new THREE.IcosahedronGeometry(0.14, 0), pink); const a = k * 2.4; b.position.set(Math.cos(a) * 1.6, 0.2 + (k % 3) * 0.35, Math.sin(a) * 1.6); bl.add(b); } crown.add(bl);
      const am = patchLit(new THREE.MeshLambertMaterial({ color: 0x8ac040 })), apples = Array.from({ length: 8 }, (_, k) => { const a = k * 0.8, m2 = new THREE.Mesh(new THREE.SphereGeometry(0.2, 8, 6), am); m2.position.set(Math.cos(a) * 1.5, -0.4 + (k % 2) * 0.3, Math.sin(a) * 1.5); crown.add(m2); return m2; });
      const B = p.prop.clone(), bk = lv(new THREE.Group(), 'year'); bk.position.copy(B); const wk = patchLit(new THREE.MeshLambertMaterial({ color: 0xa07a40, flatShading: true }));
      const bm = new THREE.Mesh(new THREE.CylinderGeometry(0.6, 0.45, 0.5, 10, 1, true), wk); bm.material.side = THREE.DoubleSide; bm.position.y = 0.25; bk.add(bm); const bf = new THREE.Mesh(new THREE.CircleGeometry(0.45, 10), wk); bf.rotation.x = -Math.PI / 2; bf.position.y = 0.05; bk.add(bf);
      const heap = new THREE.Group(); heap.position.y = 0.35; bk.add(heap); for (let k = 0; k < 7; k++) { const a = k * 0.9, m2 = new THREE.Mesh(new THREE.SphereGeometry(0.2, 8, 6), new THREE.MeshLambertMaterial({ color: 0xd8302a })); m2.position.set(Math.cos(a) * 0.25, (k > 4) * 0.2, Math.sin(a) * 0.25); heap.add(m2); } heap.visible = false;
      this.orch = { T, crown, leaf, bl, apples, am, heap, basket: B, n: 0, fall: -1 };
      G.year.onSeason.push((sea) => this.orchard(sea)); }
    // Hollis's hives: smoke drifting over a hive (fire upwind of it) calms it
    { const p = this.people.hollis, m = G.voyage.moors.tind, sd = new THREE.Vector3(-m.dir.z, 0, m.dir.x).multiplyScalar(p.d.side), F = G.state.folk; F.hives = F.hives || [0, 0, 0];
      const straw = patchLit(new THREE.MeshLambertMaterial({ color: 0xc8a050, flatShading: true }));
      this.hives = [[6, -9], [11, -3], [5, 2]].map(([a, b], i) => { const h = p.pos.clone().addScaledVector(sd, a).addScaledVector(m.dir, b); h.y = groundAt(h.x, h.z, h.y + 6); const g = lv(new THREE.Group(), 'tind'); g.position.copy(h);
        const stump = new THREE.Mesh(new THREE.CylinderGeometry(0.55, 0.65, 0.9, 7), wood); stump.position.y = 0.45; g.add(stump);
        for (let k = 0; k < 5; k++) { const ring = new THREE.Mesh(new THREE.TorusGeometry(0.75 - k * 0.13, 0.17, 5, 12), straw); ring.rotation.x = Math.PI / 2; ring.position.y = 1.05 + k * 0.25; g.add(ring); }
        const door = new THREE.Mesh(new THREE.CircleGeometry(0.16, 8), new THREE.MeshBasicMaterial({ color: 0x1a1208 })); door.position.set(0, 1.05, 0.8); g.add(door);
        const glow = glowSprite(0xffd060, 0.01, 0.8); glow.position.y = 1.4; g.add(glow); colliders.push({ x: h.x, z: h.z, r: 0.8, top: h.y + 2.2 });
        return { i, pos: h.clone().setY(h.y + 1.3), g, glow }; }); }
    // Tamsin's pots: water grows a seedling; the middle pot is under thorns
    { const P0 = this.people.tamsin.prop, side = P0.clone().sub(this.people.tamsin.pos).setY(0).normalize(), perp = new THREE.Vector3(-side.z, 0, side.x), pot = patchLit(new THREE.MeshLambertMaterial({ color: 0xb0603a, flatShading: true }));
      const leaf = patchLit(new THREE.MeshLambertMaterial({ color: 0x5ab040, flatShading: true })), thornM = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a2a3a, flatShading: true }));
      this.pots = [-1, 0, 1].map((k) => { const p = P0.clone().addScaledVector(perp, k * 1.8); p.y = groundAt(p.x, p.z, p.y + 4); const g = lv(new THREE.Group(), 'bloom'); g.position.copy(p);
        const m = new THREE.Mesh(new THREE.CylinderGeometry(0.45, 0.32, 0.6, 8), pot); m.position.y = 0.3; g.add(m); const sprout = new THREE.Group(); sprout.position.y = 0.6; g.add(sprout);
        const st = new THREE.Mesh(new THREE.CylinderGeometry(0.05, 0.07, 1, 5), leaf); st.position.y = 0.5; sprout.add(st); for (let i = 0; i < 3; i++) { const l = new THREE.Mesh(new THREE.SphereGeometry(0.28, 6, 4), leaf); l.scale.set(1, 0.3, 0.6); l.position.set(Math.cos(i * 2.1) * 0.25, 0.4 + i * 0.25, Math.sin(i * 2.1) * 0.25); sprout.add(l); }
        sprout.scale.setScalar(0.15); let thorns = null; if (k === 0) { thorns = new THREE.Group(); for (let i = 0; i < 6; i++) { const t = new THREE.Mesh(new THREE.ConeGeometry(0.1, 0.9, 4), thornM); t.position.set(Math.cos(i) * 0.3, 0.9, Math.sin(i) * 0.3); t.rotation.set(Math.sin(i) * 0.5, 0, Math.cos(i) * 0.5); thorns.add(t); } g.add(thorns); }
        colliders.push({ x: p.x, z: p.z, r: 0.45, top: p.y + 0.6 }); return { p: p.clone().setY(p.y + 0.6), sprout, thorns, grown: false, k: 0 }; }); }
    // Luma's moon lamps: each burns 7 seconds once lit
    { const P0 = this.people.luma.prop, rod = new THREE.MeshLambertMaterial({ color: 0x5a5a70 });
      this.mlamps = [0, 1, 2].map((i) => { const a = i / 3 * 6.283, p = P0.clone().add(new THREE.Vector3(Math.cos(a) * 3.2, 0, Math.sin(a) * 3.2)); p.y = groundAt(p.x, p.z, p.y + 4); const g = lv(new THREE.Group(), 'moon'); g.position.copy(p);
        const pole = new THREE.Mesh(new THREE.CylinderGeometry(0.07, 0.09, 2, 6), rod); pole.position.y = 1; g.add(pole); const bulb = new THREE.Mesh(new THREE.OctahedronGeometry(0.3), new THREE.MeshBasicMaterial({ color: 0x3a3a50 })); bulb.position.y = 2.2; g.add(bulb);
        const glow = glowSprite(0xc8d8ff, 0.01, 0.8); glow.position.y = 2.2; g.add(glow); colliders.push({ x: p.x, z: p.z, r: 0.2, top: p.y + 2 }); return { top: p.clone().setY(p.y + 2.2), bulb, glow, t: 0 }; }); }
    // Sef's chests under three drifts: three gusts each
    { const P0 = this.people.sef.prop, sand = patchLit(new THREE.MeshLambertMaterial({ color: 0xe0b878, flatShading: true })), wood2 = patchLit(new THREE.MeshLambertMaterial({ color: 0x7a5030, flatShading: true }));
      this.drifts = [0, 1, 2].map((i) => { const a = i * 2.1 + 0.4, p = P0.clone().add(new THREE.Vector3(Math.cos(a) * 3.4, 0, Math.sin(a) * 3.4)); p.y = groundAt(p.x, p.z, p.y + 4); const g = lv(new THREE.Group(), 'dune'); g.position.copy(p);
        const chest = new THREE.Mesh(new THREE.BoxGeometry(1, 0.7, 0.7), wood2); chest.position.y = 0.35; g.add(chest); const heap = new THREE.Mesh(new THREE.SphereGeometry(1.4, 10, 6, 0, 6.283, 0, 1.5), sand); heap.scale.y = 0.8; g.add(heap); return { p, heap, n: 0 }; }); }
    // Corra's planters: a rain cloud pushed over each
    { const P0 = this.people.corra.prop, box = patchLit(new THREE.MeshLambertMaterial({ color: 0x6a5040, flatShading: true })), sprout = patchLit(new THREE.MeshLambertMaterial({ color: 0x5ab04a, flatShading: true }));
      this.planters = [0, 1, 2].map((i) => { const a = i * 2.1 + 1, p = P0.clone().add(new THREE.Vector3(Math.cos(a) * 4.5, 0, Math.sin(a) * 4.5)); p.y = groundAt(p.x, p.z, P0.y + 4); if (!(p.y > P0.y - 3)) { p.x = P0.x + (STORM.x - P0.x) * 0.24; p.z = P0.z + (STORM.z - P0.z) * 0.24; p.y = groundAt(p.x, p.z, P0.y + 6); } /* one stood out over the edge, unseen: it goes on the island's side of her */ const g = lv(new THREE.Group(), 'storm'); g.position.copy(p);
        const b = new THREE.Mesh(new THREE.BoxGeometry(1.6, 0.6, 1), box); b.position.y = 0.3; g.add(b); const sp = new THREE.Group(); sp.position.y = 0.6; g.add(sp); for (let k = 0; k < 4; k++) { const l = new THREE.Mesh(new THREE.ConeGeometry(0.18, 0.9, 5), sprout); l.position.set((k - 1.5) * 0.35, 0.4, 0); sp.add(l); } sp.scale.setScalar(0.15);
        colliders.push({ x: p.x, z: p.z, r: 0.8, top: p.y + 0.6 }); return { p, sp, grown: false }; }); }
    // Iris's three window crystals: each takes the last spell; three different at once finishes it
    { const P0 = this.people.iris.prop;
      this.irises = [0, 1, 2].map((i) => { const a = i * 2.1 + 0.6, p = P0.clone().add(new THREE.Vector3(Math.cos(a) * 3, 0, Math.sin(a) * 3)); p.y = groundAt(p.x, p.z, p.y + 4); const g = lv(new THREE.Group(), 'prism'); g.position.copy(p);
        const base = new THREE.Mesh(new THREE.CylinderGeometry(0.45, 0.55, 0.5, 6), stone); base.position.y = 0.25; g.add(base); const mat = new THREE.MeshLambertMaterial({ color: IRIS_COL.none, emissive: 0x100818, flatShading: true });
        const gem = new THREE.Mesh(new THREE.OctahedronGeometry(0.55, 0), mat); gem.position.y = 1.2; gem.scale.y = 1.6; g.add(gem); colliders.push({ x: p.x, z: p.z, r: 0.5, top: p.y + 0.5 });
        return { p: p.clone().setY(p.y + 1.2), gem, mat, kind: 'none' }; }); }
    // Wynn's two bells: one by her with an echo stone beside it, one far out in the valley. Both within BELL_WIN seconds
    { const P0 = this.people.wynn.prop, C = P('echo', 0, 0), toC = C.clone().sub(P0).setY(0).normalize(), bronze = new THREE.MeshLambertMaterial({ color: 0xb08a4a, emissive: 0x1a1006, flatShading: true });
      const bell = (p) => { p.y = groundAt(p.x, p.z, p.y + 6); const g = lv(new THREE.Group(), 'echo'); g.position.copy(p); for (const sd of [-1, 1]) { const post = new THREE.Mesh(new THREE.BoxGeometry(0.3, 3.2, 0.3), wood); post.position.set(sd * 1.1, 1.6, 0); g.add(post); }
        const beam = new THREE.Mesh(new THREE.BoxGeometry(2.6, 0.3, 0.4), wood); beam.position.y = 3.2; g.add(beam); const b = new THREE.Mesh(new THREE.CylinderGeometry(0.35, 0.8, 1.1, 12, 1, true), bronze); b.position.y = 2.4; g.add(b);
        colliders.push({ x: p.x, z: p.z, r: 1.2, top: p.y + 3.3 }); return { p, top: p.clone().setY(p.y + 2.4), b, t: 0, swing: 0 }; };
      this.bells = [bell(P0.clone().addScaledVector(toC, 3)), bell(P0.clone().addScaledVector(toC, 40))]; const sp = P0.clone().addScaledVector(toC, -2.5).add(new THREE.Vector3(-toC.z, 0, toC.x).multiplyScalar(2.5)); sp.y = groundAt(sp.x, sp.z, sp.y + 6); this.G.echo.addStone(sp); }
    // Fennel's basket and three little caps round it, Capwood's own
    { const P0 = this.people.fennel.prop, wk = patchLit(new THREE.MeshLambertMaterial({ color: 0xa07a4a, flatShading: true })); const g = lv(new THREE.Group(), 'cap'); g.position.copy(P0);
      const bk = new THREE.Mesh(new THREE.CylinderGeometry(0.8, 0.6, 0.8, 10, 1, true), wk); bk.position.y = 0.4; g.add(bk); colliders.push({ x: P0.x, z: P0.z, r: 0.8, top: P0.y + 0.8 }); this.basket = P0;
      this.fcaps = [0, 1, 2].map((i) => { const a = i * 2.094 + 0.5, p = P0.clone().add(new THREE.Vector3(Math.cos(a) * 4.2, 0, Math.sin(a) * 4.2)); p.y = groundAt(p.x, p.z, p.y + 4); return this.G.cap.addShroom(p, 1); }); }
    // Coral's three chimes, each high on a post with an anemone beside it, Bubblemere's own
    { const P0 = this.people.coral.prop, post = patchLit(new THREE.MeshLambertMaterial({ color: 0x6a8a8e, flatShading: true })), S = this.G.state.folk; S.chimes = S.chimes || [0, 0, 0];
      this.chimes = [0, 1, 2].map((i) => { const a = i * 2.094 + 0.3, c = P0.clone().add(new THREE.Vector3(Math.cos(a) * 5.5, 0, Math.sin(a) * 5.5)); c.y = groundAt(c.x, c.z, c.y + 4); const g = lv(new THREE.Group(), 'bub'); g.position.copy(c);
        const p = new THREE.Mesh(new THREE.CylinderGeometry(0.14, 0.18, 7.4, 6), post); p.position.y = 3.7; g.add(p); colliders.push({ x: c.x, z: c.z, r: 0.3, top: c.y + 7.4 });
        const bell = new THREE.Mesh(new THREE.ConeGeometry(0.6, 1.1, 10, 1, true), new THREE.MeshLambertMaterial({ color: S.chimes[i] ? 0x9ae8ff : 0x8a9098, emissive: S.chimes[i] ? 0x2a6a80 : 0, side: THREE.DoubleSide })); bell.position.y = 6.3; g.add(bell);
        const at = c.clone().setY(c.y + 6.3), wp = c.clone().add(new THREE.Vector3(Math.cos(a) * 4.2, 0, Math.sin(a) * 4.2)); wp.y = groundAt(wp.x, wp.z, wp.y + 4);
        return { i, at, bell, well: this.G.bub.addWell(wp, at.y - wp.y - 1.8) }; }); }
    // Quill's market scale on Teeterfall: a sack of four on one pan, and an empty pan to balance it with
    { const T = this.G.tee, P0 = this.people.quill.prop, side = P0.clone().sub(this.people.quill.pos).setY(0).normalize(), along = new THREE.Vector3(-side.z, 0, side.x);
      this.qsc = T.addScale(T.pivotOver(P0.clone().addScaledVector(side, 2.5)), along, { base: [4, 0] }); this.qT = 0;
      const sack = new THREE.Mesh(new THREE.SphereGeometry(0.85, 10, 8), patchLit(new THREE.MeshLambertMaterial({ color: 0xe0d4b0, flatShading: true }))); sack.scale.set(1, 1.15, 1); sack.position.y = 0.85; this.qsc.pans[0].g.add(sack); }
    // Tobin's lane on Tumbledown: a boulder at the top, six pins at the end
    { const Rl = this.G.roll, A = P('roll', 20, 26), B = P('roll', 30, 16), dir = B.clone().sub(A).setY(0).normalize(), sd = new THREE.Vector3(-dir.z, 0, dir.x), len = Math.hypot(B.x - A.x, B.z - A.z);
      A.y = groundAt(A.x, A.z, A.y + 6); B.y = groundAt(B.x, B.z, B.y + 6); const L = this.lane = { b: Rl.addBoulder(A, { lane: true }), pins: [], dir, t: 0, end: B };
      for (const e of [-1, 1]) for (let k = 0; k < 8; k++) { const q = A.clone().addScaledVector(dir, (k + 0.5) * len / 8).addScaledVector(sd, e * 2.4); q.y = groundAt(q.x, q.z, q.y + 4); const r = lv(new THREE.Mesh(new THREE.BoxGeometry(0.25, 0.25, len / 8 + 0.05), wood), 'roll'); r.position.copy(q).setY(q.y + 0.12); r.rotation.y = Math.atan2(dir.x, dir.z); }
      const pinM = new THREE.MeshLambertMaterial({ color: 0xf0ece0 }), bandM = new THREE.MeshLambertMaterial({ color: 0xc04030 });
      [[0], [-0.6, 0.6], [-1.2, 0, 1.2]].forEach((row, ri) => row.forEach((o) => { const h = B.clone().addScaledVector(dir, ri * 1.0).addScaledVector(sd, o); h.y = groundAt(h.x, h.z, h.y + 4); const g = lv(new THREE.Group(), 'roll'); g.position.copy(h);
        const body = new THREE.Mesh(new THREE.CylinderGeometry(0.16, 0.26, 1.2, 8), pinM); body.position.y = 0.6; g.add(body); const band = new THREE.Mesh(new THREE.CylinderGeometry(0.19, 0.2, 0.14, 8), bandM); band.position.y = 0.95; g.add(band);
        L.pins.push({ g, home: h, up: true, vel: new THREE.Vector3(), t: 0 }); })); this.laneT = 0; }
    this.moth = null; this.mothT = 40;
  }
  knockPin(q, v) { q.up = false; q.t = 0; q.vel.set(v.x * 0.7 + (Math.random() - 0.5) * 3, 3 + Math.random() * 2, v.z * 0.7 + (Math.random() - 0.5) * 3); sfx('clang'); }
  updateLane(dt) { const L = this.lane, b = L.b, G = this.G, sp = Math.hypot(b.vel.x, b.vel.z);
    for (const q of L.pins) { if (q.up) { if (sp > 1 && b.state !== 'gone' && Math.hypot(b.pos.x - q.home.x, b.pos.z - q.home.z) < 1.5 + 0.4) this.knockPin(q, b.vel); continue; }
      q.t += dt; if (q.t < 0.6) for (const o of L.pins) if (o.up && Math.hypot(o.home.x - q.g.position.x, o.home.z - q.g.position.z) < 1.15) this.knockPin(o, q.vel);
      const gy = groundAt(q.g.position.x, q.g.position.z, q.g.position.y + 1); q.vel.y -= 20 * dt; q.g.position.addScaledVector(q.vel, dt); if (q.g.position.y < gy) { q.g.position.y = gy; q.vel.multiplyScalar(0.5); q.vel.y = 0; }
      q.g.rotation.x = Math.min(Math.PI / 2, q.g.rotation.x + dt * 8); q.g.rotation.y += q.vel.length() * dt; }
    const down = L.pins.filter((q) => !q.up).length; if (!down) return;
    if (down === L.pins.length) { if (!this.done('tobin')) { G.state.folk.talked.tobin = 1; burst(L.end.clone().setY(L.end.y + 1.5), { n: 70, color: 0xffe8a0, speed: 8, life: 1.2, size: 0.5, up: 3 }); sfx('chime'); G.ui.banner('all six', 'A strike!', 'Tell Tobin'); this.finish('tobin'); } return; }
    if (b.state === 'gone' || sp < 0.1) { if ((this.laneT += dt) > 2.5) { this.laneT = 0; for (const q of L.pins) { q.up = true; q.g.position.copy(q.home); q.g.rotation.set(0, 0, 0); } if (b.state !== 'gone') G.roll.respawn(b); G.hintOnce('tobin-reset', 'The pins stand back up. You need to get all six in one go.', 5); } } else this.laneT = 0; }
  irisSet(c, k) { const G = this.G; if (this.done('iris') || c.kind === k) return; c.kind = k; c.mat.color.setHex(IRIS_COL[k]); c.mat.emissive.setHex(new THREE.Color(IRIS_COL[k]).multiplyScalar(0.35).getHex()); sfx('chime'); burst(c.p, { n: 20, color: IRIS_COL[k], speed: 4, life: 0.5, size: 0.4 });
    const ks = new Set(this.irises.map((x) => x.kind)); if (!ks.has('none') && ks.size === 3) { G.state.folk.talked.iris = 1; sfx('heart'); this.finish('iris'); } else if (ks.size < this.irises.filter((x) => x.kind !== 'none').length + (ks.has('none') ? 1 : 0)) G.hintOnce('iris-same', 'Two of the crystals are the same color. Iris wants three different ones.', 5); }
  // Aldo's tree takes each season in turn: spring, summer, autumn
  orchard(sea) { const O = this.orch, G = this.G; if (!O || this.done('aldo') || O.fall >= 0) return; const want = ['spring', 'summer', 'autumn'][O.n];
    if (sea === want) { O.n++; if (G.player.pos.distanceTo(O.T) < 40) G.ui.hint(['', 'The apple tree blossoms.', 'Little green apples!', 'The apples blush red, and fall.'][O.n], 4); if (O.n === 3) O.fall = 0; }
    else { const was = O.n; O.n = sea === 'spring' ? 1 : 0; if (was > O.n && G.player.pos.distanceTo(O.T) < 40) G.hintOnce('aldo-again', 'That\'s the wrong season, so the tree starts again. It needs spring, then summer, then autumn.', 6); } }
  openLily(l, quiet) { l.open = true; l.bud.visible = false; l.fl.visible = true; l.st.rotation.z = 0; if (!quiet) { sfx('tide'); sfx('chime'); burst(l.p, { n: 30, color: 0xe8e0ff, speed: 4, life: 0.7, size: 0.4, up: 2 }); } }
  angry(h) { const G = this.G, F = G.state.folk; F.hives[h.i] = 0; sfx('hit'); burst(h.pos.clone(), { n: 40, color: 0xffd040, speed: 7, life: 0.8, size: 0.3 }); if (G.player.pos.distanceTo(h.pos) < 7) G.player.hurt(h.pos.clone(), G);
    G.ui.hint('You set the hive on fire, and now the bees are furious! Burn the grass nearby and let the wind carry the smoke over.', 6); }
  hivesTick(dt) { const G = this.G, F = G.state.folk; for (const h of this.hives) { const on = F.hives[h.i] || this.done('hollis');
      h.glow.scale.setScalar(on ? 1.6 + Math.sin(G.time * 3 + h.i) * 0.3 : 0.01);
      if (!on && Math.random() < dt * 14) spawn(v3f.set(h.pos.x + (Math.random() - 0.5) * 2.4, h.pos.y + Math.random() * 1.6, h.pos.z + (Math.random() - 0.5) * 2.4), { x: (Math.random() - 0.5) * 6, y: (Math.random() - 0.5) * 3, z: (Math.random() - 0.5) * 6 }, { color: 0xffd040, life: 0.4, size: 0.16 }); // angry bees
      if (on || this.done('hollis') || !G.tind?.smokes(h.pos, 9)) continue;
      F.hives[h.i] = 1; sfx('chime'); burst(h.pos.clone(), { n: 30, color: 0xd8c8a8, speed: 3, life: 1.2, size: 0.7, up: 2 }); const n = F.hives.filter(Boolean).length;
      if (n < 3) G.ui.hint(`The smoke drifts over a hive and the bees go quiet. ${n} of 3.`, 4); else { G.state.folk.talked.hollis = 1; this.finish('hollis'); } G.save(); } }
  restore() { const F = this.G.state.folk; if (this.done('aldo') && this.orch) { this.orch.n = 3; this.orch.fall = 9; } if (this.done('wenna')) this.lilies.forEach((l) => this.openLily(l, true)); if (this.done('brannoch')) this.slabs.forEach((m) => m.visible = false); if (this.done('sef')) this.drifts.forEach((d) => { d.n = 3; d.heap.visible = false; }); if (this.done('corra')) this.planters.forEach((q) => { q.grown = true; q.sp.scale.setScalar(1); }); if (this.done('iris')) this.irises.forEach((c, i) => { const k = ['fire', 'water', 'wind'][i]; c.kind = k; c.mat.color.setHex(IRIS_COL[k]); }); }
  done(id) { return !!this.G.state.solved[`m-${FOLK[id].world}-folk-${id}`]; }
  finish(id) { if ((this.fin ||= {})[id]) return; this.fin[id] = 1; const p = this.people[id], G = this.G; G.ui.say(p.d.name, p.d.thanks, () => G.missions.win(p.d.world, 'folk-' + id, p.pos.clone().setY(p.pos.y + 0.6))); }
  interact(pl) {
    const G = this.G;
    for (const p of Object.values(this.people)) { if (G.level !== p.d.world || p.pos.distanceTo(pl) > 3.2) continue; const F = G.state.folk;
      return { html: `<span class="btn x">X</span> Talk to ${p.d.name.split(',')[0]}`, act: () => {
        if (G.cold?.talk(p.id)) return; if (this.done(p.id)) return G.ui.say(p.d.name, [G.story.folk(p.id)]);
        if (p.id === 'brannoch' && this.slabs.every((m) => !m.visible)) return this.finish('brannoch');
        if (p.id === 'marrow' && F.bottles.every((b) => b)) return this.finish('marrow');
        F.talked[p.id] = 1; G.save(); G.ui.say(p.d.name, p.d.hello); } }; }
    return null;
  }
  fireAt(pos, r) {
    const G = this.G; let hit = false;
    if (G.level === 'cinder' && !this.done('ferro') && this.kiln.top.distanceTo(pos) < r + 1.8) { this.kiln.hot = 6; sfx('brazier'); hit = true; }
    if (G.level === 'tind' && this.hives && !this.done('hollis')) for (const h of this.hives) if (h.pos.distanceTo(pos) < r + 1.4) { this.angry(h); hit = true; }
    if (G.level === 'bloom') for (const pt of this.pots) if (pt.thorns?.visible && pt.p.distanceTo(pos) < r + 1.4) { pt.thorns.visible = false; sfx('burn'); burst(pt.p, { n: 24, color: 0xff7020, speed: 4, life: 0.6, size: 0.4, up: 2 }); hit = true; }
    if (G.level === 'moon' && !this.done('luma')) for (const l of this.mlamps) if (l.t <= 0 && l.top.distanceTo(pos) < r + 1.2) { l.t = 7; sfx('chime'); hit = true;
      if (this.mlamps.every((x) => x.t > 0)) { G.state.folk.talked.luma = 1; sfx('heart'); burst(this.people.luma.prop.clone().setY(this.people.luma.prop.y + 2), { n: 80, color: 0xc8d8ff, speed: 8, life: 1.2, size: 0.5 }); this.finish('luma'); } }
    if (G.level === 'rime' && this.hut.door.distanceTo(pos) < r + 2) { const m = this.slabs.find((x) => x.visible); if (m) { m.visible = false; sfx('ice'); burst(this.hut.door, { n: 24, color: 0xbfe8ff, speed: 4, life: 0.6, size: 0.4, up: 2 }); hit = true; if (this.slabs.every((x) => !x.visible)) G.ui.hint('The door is free. Brannoch is waiting.', 4); } }
    if (G.level === 'prism') for (const c of this.irises) if (c.p.distanceTo(pos) < r + 1.2) { this.irisSet(c, 'fire'); hit = true; }
    for (const m of [this.moth]) if (m && !m.dead && m.pos.distanceTo(pos) < r + 1.4) { m.pop(); hit = true; }
    return hit;
  }
  waterAt(pos, r) {
    const G = this.G; let hit = false;
    if (G.level === 'cinder' && this.kiln.top.distanceTo(pos) < r + 2) { hit = true; if (this.kiln.hot > 0 && !this.done('ferro')) { this.kiln.hot = 0; sfx('splash'); sfx('chime'); burst(this.kiln.top, { n: 40, color: 0xbfefff, speed: 5, life: 0.8, size: 0.5, up: 3 }); G.state.folk.talked.ferro = 1; this.finish('ferro'); } }
    if (G.level === 'bloom' && !this.done('tamsin')) for (const pt of this.pots) if (!pt.grown && !pt.thorns?.visible && pt.p.distanceTo(pos) < r + 1.4) { pt.grown = true; sfx('tide'); sfx('chime'); hit = true;
      if (this.pots.every((x) => x.grown)) { G.state.folk.talked.tamsin = 1; this.finish('tamsin'); } }
    if (G.level === 'prism') for (const c of this.irises) if (c.p.distanceTo(pos) < r + 1.2) { this.irisSet(c, 'water'); hit = true; }
    if (G.level === 'ring' && !this.done('wenna')) { let best = null, bd = r + 1.0; for (const l of this.lilies) { const d = l.p.distanceTo(pos); if (!l.open && d < bd) { bd = d; best = l; } } // one lily a splash
      if (best) { this.openLily(best); hit = true; if (this.lilies.every((l) => l.open)) { G.state.folk.talked.wenna = 1; this.finish('wenna'); } else G.hintOnce('wenna-one', 'One moon-lily\'s open. Keep going!', 5); } }
    if (this.moth && !this.moth.dead && this.moth.pos.distanceTo(pos) < r + 1.4) { this.moth.pop(); hit = true; }
    return hit;
  }
  gust(pl, f) {
    const G = this.G, b = this.box;
    if (G.level === 'clock' && !this.done('pell') && b.pos.distanceTo(pl.pos) < 10) { b.winds++; b.t = 4; sfx('windmill'); if (b.winds >= 3) { b.play = 6; b.winds = 0; G.state.folk.talked.pell = 1; [0, 4, 7, 12, 7, 4, 0].forEach((n, i) => setTimeout(() => sfx('twinkle'), i * 180)); this.finish('pell'); } else G.ui.hint(`The spring tightens &nbsp;${b.winds} / 3`, 2); }
    if (G.level === 'dune' && !this.done('sef')) for (const d of this.drifts) { if (d.n >= 3) continue; const dx = d.p.x - pl.pos.x, dz = d.p.z - pl.pos.z, dd = Math.hypot(dx, dz) || 1; if (dd < 9 && (dx * f.x + dz * f.z) / dd > 0.6) { d.n++; d.heap.scale.setScalar(1 - d.n / 3); d.heap.scale.y *= 0.8; d.heap.visible = d.n < 3; sfx('gust'); burst(d.p.clone().setY(d.p.y + 1), { n: 30, color: 0xe0c080, speed: 5, life: 0.8, size: 0.5, up: 1 }); G.state.folk.talked.sef = 1; if (this.drifts.every((x) => x.n >= 3)) this.finish('sef'); break; } }
    if (G.level === 'echo' && !this.done('wynn')) for (const b of this.bells) { const dx = b.p.x - pl.pos.x, dz = b.p.z - pl.pos.z, dd = Math.hypot(dx, dz) || 1; if (dd < 11 && (dd < 3 || (dx * f.x + dz * f.z) / dd > 0.6)) { b.t = 0.6; b.swing = 1; sfx('horn'); sfx('chime');
      if (this.bells.every((x) => x.t > 0)) { G.state.folk.talked.wynn = 1; burst(this.bells[0].top, { n: 60, color: 0xffe0a0, speed: 7, life: 1, size: 0.5 }); this.finish('wynn'); } else G.hintOnce('wynn-one', 'Only one bell rang. Wynn wants them both at the same moment.', 5); } }
    if (G.level === 'prism' && !this.done('iris')) { let best = null, bd = 1e9; for (const c of this.irises) { const dx = c.p.x - pl.pos.x, dz = c.p.z - pl.pos.z, dd = Math.hypot(dx, dz) || 1; if (dd < 9 && (dx * f.x + dz * f.z) / dd > 0.6 && dd < bd) { bd = dd; best = c; } } if (best) this.irisSet(best, 'wind'); }
    const m = this.moth; if (m && !m.dead) { const dx = m.pos.x - pl.pos.x, dz = m.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 11 && (dx * f.x + dz * f.z) / d > 0.6) m.pop(); }
  }
  solidHit() { return false; }
  targets(consider, wantFire, wantWater) { const m = this.moth, G = this.G; if (m && !m.dead) consider(m.pos.clone(), 0.1);
    if (G.level === 'bloom' && !this.done('tamsin')) for (const pt of this.pots) { if (wantFire && pt.thorns?.visible) consider(pt.p, 0.2); if (wantWater && !pt.grown && !pt.thorns?.visible) consider(pt.p, 0.2); }
    if (G.level === 'moon' && wantFire && !this.done('luma')) for (const l of this.mlamps) if (l.t <= 0) consider(l.top, 0.2);
    if (G.level === 'prism' && (wantFire || wantWater) && !this.done('iris')) for (const c of this.irises) if (c.kind !== (wantFire ? 'fire' : 'water')) consider(c.p, 0.15); }
  update(dt) {
    const G = this.G, pl = G.player.pos; for (const p of Object.values(this.people)) if (G.level === p.d.world) p.k.update(dt, G);
    if (G.level === 'roll' && this.lane) this.updateLane(dt);
    if (G.level === 'tind' && this.hives) this.hivesTick(dt);
    if (G.level === 'wool' && G.wool && !this.done('wendel') && G.state.wool.pen) { G.state.folk.talked.wendel = 1; this.finish('wendel'); } // Wendel's strays, home
    if (G.level === 'span' && G.span && !this.done('posy') && G.state.span.posy.every(Boolean)) { G.state.folk.talked.posy = 1; this.finish('posy'); } // Posy's parcels, all three delivered
    if (G.level === 'gliss' && G.gliss && !this.done('ivo') && G.state.gliss.ivo) { G.state.folk.talked.ivo = 1; this.finish('ivo'); } // Ivo's three bays, all filled
    if (G.level === 'mum' && G.mum && !this.done('marlo') && G.state.mum.stage) { G.state.folk.talked.marlo = 1; this.finish('marlo'); } // Marlo's players, all three on their marks
    if (G.level === 'sway' && G.sway && !this.done('pim') && G.state.sway.pim) { G.state.folk.talked.pim = 1; this.finish('pim'); } // Pim's planks, all three level
    if (G.level === 'slip' && G.slip && !this.done('ottilie') && G.state.slip.ott) { G.state.folk.talked.ottilie = 1; this.finish('ottilie'); } // Ottilie's jugs, all three fired
    if (G.level === 'lode' && G.lode && !this.done('hobb') && G.state.lode.hobb) { G.state.folk.talked.hobb = 1; this.finish('hobb'); } // Hobb's chests, home in his barrow
    if (G.level === 'trun' && G.trun && !this.done('bram') && G.state.trun.bram) { G.state.folk.talked.bram = 1; this.finish('bram'); } // Bram's cart, home in the shed
    if (G.level === 'weir' && G.weir && !this.done('brook') && G.state.weir.troughs.every(Boolean)) { G.state.folk.talked.brook = 1; this.finish('brook'); } // Brook's troughs, all full
    if (G.level === 'year' && this.orch) { const O = this.orch, sea = G.state.year.season; O.leaf.color.setHex({ spring: 0x9ae070, summer: 0x4a9a3a, autumn: 0xe07a2a, winter: 0xe8f0f8 }[sea]); O.crown.scale.setScalar(sea === 'winter' && O.n === 0 ? 0.5 : 1);
      O.bl.visible = O.n === 1; O.am.color.setHex(O.n >= 3 ? 0xd8302a : 0x8ac040); O.apples.forEach((a) => a.visible = O.n >= 2 && O.fall < 1.2);
      if (O.fall >= 0 && O.fall < 9) { O.fall += dt; const k = Math.min(1, O.fall / 1.2); O.apples.forEach((a, i) => { a.position.y = -0.4 + (i % 2) * 0.3 - k * k * 3.2; });
        if (O.fall >= 1.2 && !O.heap.visible) { O.heap.visible = true; sfx('thud'); burst(O.basket.clone().setY(O.basket.y + 0.6), { n: 20, color: 0xd8302a, speed: 3, life: 0.5, size: 0.3 }); G.state.folk.talked.aldo = 1; this.finish('aldo'); } }
      if (O.fall >= 9) O.heap.visible = true; }
    if (this.kiln.hot > 0) { this.kiln.hot -= dt; if (this.kiln.hot <= 0) G.ui.hint('The glass went cold. Add the water while it\'s still glowing.', 4); }
    this.kilnGlow.scale.setScalar(this.kiln.hot > 0 ? 3 + Math.sin(G.time * 8) * 0.3 : 0.01); this.kilnMouth.material.color.setHex(this.kiln.hot > 0 ? 0xffa040 : 0x1a1010);
    if (G.level === 'storm' && !this.done('corra') && G.storm) for (const q of this.planters) { if (q.grown) continue; const c = G.storm.clouds.find((c) => Math.hypot(c.pos.x - q.p.x, c.pos.z - q.p.z) < 3 && c.pos.y > q.p.y);
      if (c && c.thunder > 0 && Math.random() < dt * 0.5) G.hintOnce('corra-thunder', 'That\'s a thundercloud! Corra wants gentle rain, so use less water.', 5);
      else if (c && c.wet > 0 && c.thunder <= 0) { q.grown = true; sfx('tide'); sfx('chime'); burst(q.p.clone().setY(q.p.y + 1), { n: 30, color: 0x9ae06a, speed: 4, life: 0.8, size: 0.4, up: 2 }); if (this.planters.every((x) => x.grown)) { G.state.folk.talked.corra = 1; this.finish('corra'); } } }
    if (G.level === 'storm') for (const q of this.planters) q.sp.scale.setScalar(q.sp.scale.x + ((q.grown ? 1 : 0.15) - q.sp.scale.x) * Math.min(1, dt * 3));
    if (G.level === 'bloom') for (const pt of this.pots) { const want = pt.grown || this.done('tamsin') ? 1 : 0.15; pt.sprout.scale.setScalar(pt.sprout.scale.x + (want - pt.sprout.scale.x) * Math.min(1, dt * 3)); }
    if (G.level === 'moon') for (const l of this.mlamps) { const on = l.t > 0 || this.done('luma'); if (l.t > 0) l.t -= dt; l.glow.scale.setScalar(on ? 3 + Math.sin(G.time * 5) : 0.01); l.bulb.material.color.setHex(on ? 0xe8f0ff : 0x3a3a50); }
    if (G.level === 'tee' && !this.done('quill')) { const T = G.tee, sc = this.qsc, on = sc.pans.some((pn) => G.player.standingOn === pn.plat);
      if (!on && T.weight(sc, 0) === T.weight(sc, 1) && Math.abs(sc.s) < 0.01) { if ((this.qT += dt) > 1.5) { G.state.folk.talked.quill = 1; burst(sc.pivot.clone(), { n: 50, color: 0xffe8a0, speed: 6, life: 1, size: 0.4, up: 2 }); sfx('chime'); this.finish('quill'); } } else this.qT = 0; }
    if (G.level === 'bub' && !this.done('coral')) { const S = G.state.folk; for (const c of this.chimes) for (const b of [...G.bub.bubbles]) if (b.pos.distanceTo(c.at) < 2.4) { G.bub.pop(b); if (!S.chimes[c.i]) { S.chimes[c.i] = 1; c.bell.material.color.setHex(0x9ae8ff); c.bell.material.emissive.setHex(0x2a6a80); sfx('chime'); G.save(); } }
      if (S.chimes.every(Boolean)) { G.state.folk.talked.coral = 1; this.finish('coral'); } }
    if (G.level === 'cap' && !this.done('fennel') && this.fcaps.every((m) => m.dir && m.size > 0 && (m.dir.x * (this.basket.x - m.base.x) + m.dir.z * (this.basket.z - m.base.z)) / Math.hypot(this.basket.x - m.base.x, this.basket.z - m.base.z) > 0.9)) {
      G.state.folk.talked.fennel = 1; burst(this.basket.clone().setY(this.basket.y + 1), { n: 60, color: 0xd8a0ff, speed: 6, life: 1, size: 0.4, up: 2 }); sfx('chime'); this.finish('fennel'); }
    if (G.level === 'echo') for (const bl of this.bells) { if (bl.t > 0) bl.t -= dt; bl.swing *= Math.max(0, 1 - dt * 1.5); bl.b.rotation.z = Math.sin(G.time * 9) * 0.4 * bl.swing; }
    const b = this.box; if (b.t > 0) { b.t -= dt; this.crank.rotation.x += dt * 8; if (b.t <= 0) b.winds = 0; } if (b.play > 0) { b.play -= dt; this.crank.rotation.x += dt * 4; }
    // bottles: out at low tide only
    if (G.level === 'tide') { const low = G.tide.phase === 'low' || G.tide.phase === 'falling' && G.tide.tideK?.() < 0.15; const F = G.state.folk;
      for (const bt of this.bottles) { const on = !F.bottles[bt.i] && G.tide.phase === 'low'; bt.g.visible = on; if (on) { bt.g.rotation.y += dt; if (Math.hypot(pl.x - bt.p.x, pl.y - bt.p.y, pl.z - bt.p.z) < 1.6) { F.bottles[bt.i] = 1; F.talked.marrow = 1; sfx('spark'); burst(bt.p, { n: 20, color: 0x9fffd0, speed: 4, life: 0.6, size: 0.4 }); const n = F.bottles.reduce((a, c) => a + c, 0); G.ui.hint(n < 3 ? `A bottle with a letter in it &nbsp;${n} / 3` : 'That\'s all three bottles! Take them back to Marrow.', 4); G.save(); } } } }
    // the mote moth: on any awake place, now and then
    if (this.moth) { this.moth.update(dt); if (this.moth.dead) this.moth = null; }
    else if (!G.cut && !G.camView && (this.mothT -= dt) <= 0) { this.mothT = 50 + Math.random() * 70; const h = G.heartOf?.[G.level]; if ((h && h.awake) || G.level === 'home') { const a = Math.random() * 6.28, at = v3.set(pl.x + Math.cos(a) * 14, pl.y, pl.z + Math.sin(a) * 14); const gy = groundAt(at.x, at.z, pl.y + 8); if (gy > -1e9) { at.y = gy + 1.6; this.moth = new Moth(G, at); sfx('twinkle'); } } }
  }
}

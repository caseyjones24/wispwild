// The story: chapters, the scenes at home that turn it, the page by each world's heartstone, and what people say once you
// know them. STORY.md is the plan behind it; read that before changing a line. State key `story` ({ told: how many turns
// Sable has told, pages: { <world>: 1 } }).
import * as THREE from 'three';
import { groundAt, colliders, CINDER_ISLES } from './world.js';
import { patchLit } from './shaders.js';
import { burst, glowSprite, lightBeam } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { worldOfLevel } from './atlas.js';

const WHO = { sable: 'Sable, keeper of the lantern', orrin: 'Orrin, the wayfarer', dark: 'Something in the dark', gloam: 'The Gloam', keeper: 'The keeper of the sun', hush: 'The Hush', page: 'A page in Orrin\'s hand', daybook: 'A page from a daybook' };

// `worlds`: what the chapter puts on the star map; `need`: how many of their hearts end it. `so`: the story so far, once it is told.
export const CHAPTERS = [
  { name: 'The Long Night', sub: 'Who put out the light?', worlds: [], need: 0, goal: 'Wake the home isles and face the Hush', so: "The light went out all over the islands. You woke them one by one, and you beat the Hush, the creature that had been keeping them dark. At the end it told you it was only a hand. So whose hand was it?" },
  { name: 'The Empty Ship', sub: 'What happened to Orrin?', worlds: ['cinder', 'rime', 'clock', 'tide'], need: 4, goal: 'Follow Orrin\'s road: Cinderglass, Rimehollow, Clockroot, Tidewell', so: "Orrin sailed to the sun to find out why it was fading, and the ship came home empty. You followed the same route, and found out that the warm shards you'd been collecting are pieces of the sun." },
  { name: 'The Broken Sun', sub: 'Who broke it?', worlds: ['bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub'], need: 3, goal: 'Wake three of the eight worlds past Tidewell', so: "Something was holding on to the sun and wouldn't let go. So Orrin broke it with a hammer, on purpose, because nothing can hold on to a thousand pieces. Now you're collecting them again, and that something has noticed." },
  { name: 'The Keeper', sub: 'What is up there?', worlds: ['tee', 'roll', 'ring', 'year', 'tind', 'weir', 'wool'], need: 3, goal: 'Wake three of the next seven worlds', so: "The Gloam used to be the sun's keeper, a mage who sent the morning out to every world. Then they got scared the light would run out, and stopped sharing it." },
  { name: 'What You Carry', sub: 'Why you?', worlds: ['trun', 'lode', 'slip', 'sway', 'span', 'mum', 'gliss'], need: 3, goal: 'Wake three of the last seven worlds', so: "The night it all went dark, you gave Sable's lantern the only spark of magic you had. It waited years for you to wake up. That spark is Ember." },
  { name: 'Morning', sub: 'The light goes home', worlds: [], need: 0, goal: 'Sail into the sun', so: "You carried most of the sun back to the one who was too scared to share it, and you gave it away." },
];
export const PAGES = {
  cinder: ['page', "Day 9. This whole world is made of fire, and the people here are still freezing. Their heartstone went dark, exactly like ours did.", "Something got here before me. It didn't break anything or leave any tracks. It just took the light and went."],
  rime: ['page', "Day 30. The last time I visited, this place was warm enough to give me a sunburn. Now it's solid ice.", "I've been measuring the light on every world I pass. They're all getting dimmer at the same speed, so there's nothing wrong with the worlds. Something is wrong with the sun."],
  clock: ['page', "The clocks here run on daylight, and they're all slowing down together. Something is taking light out of the sun, a little more every day.", "I'm going to go and ask it to stop. You'd be surprised how often that works."],
  tide: ['page', "This is my last stop before the sun. Sable told me to bring a hat. I didn't bring a hat.", "If the ship comes home without me, that's because I told it to. Please don't send anyone after me, Sable. (I know you'll send someone.)"],
  bloom: ['page', "I've been watching it for two days. It isn't eating the light, which is what I expected. It's holding on to it with both arms, like a child who won't put the cat down."],
  moon: ['page', "It never sleeps. It spends all night counting the light, and every time there's a little less than before, it panics and squeezes harder."],
  dune: ['page', "I asked it to stop. It said, \"If I let go, the light will run out.\" It was very polite about it.", "I've never been so frightened in my life."],
  storm: ['page', "Today I tried fighting it. I used fire, wind, everything I had. Whatever I throw at it, it just catches and keeps."],
  prism: ['page', "It's strong enough to hold on to one big thing forever. But what if there were a thousand little things? Nobody has that many hands."],
  echo: ['page', "There's a big hammer in here, for repairing the lamps. I've been staring at it all day and thinking something terrible.", "I shut it in a cupboard so I'd stop looking at it. It hasn't helped."],
  cap: ['page', "If I break the sun and I'm wrong, everybody gets years of darkness, and it's my fault.", "If I'm right, they still get years of darkness. But the pieces will be out there, where someone kind might find them and put things right."],
  bub: ['page', "Sable, I'm about to do something awful, and I can't think of another way. Please keep your lantern lit. As long as one light stays on somewhere, we can fix this."],
  tee: ['daybook', "Cleaned the lamps, fed the sun, and sent the morning out to every world. It was a good day. I love this job."],
  roll: ['daybook', "A child on Tumbledown waved at the sunrise this morning, so I waved back. I know they can't see me from there, but it made my whole day."],
  ring: ['daybook', "They've made me Sun Mage! There's only ever one at a time. They gave me a white cloak with a sun on the back, and there was cake."],
  year: ['daybook', "I measured the sun today, and there's slightly less light than last year. I'm sure it's nothing. I measured it four more times."],
  tind: ['daybook', "I've had an idea. If I send out a little less light each morning, nobody will notice, and the sun will last longer. I'm only being careful."],
  weir: ['daybook', "They noticed. They wrote to ask why the mornings are so dark. I tried to explain that I'm saving it for them. They'll thank me one day."],
  wool: ['daybook', "I didn't send the morning out today. The light is safer in here with me.", "I went to sign my name at the bottom of this page, and I couldn't remember what it was."],
  trun: ['page', "To whoever comes looking for me: by the time you find this, you'll be far more powerful than I ever was. That's the part I'm worried about, so please read the other pages too."],
  lode: ['page', "Be careful with the pieces. I only held one for a minute, and I was already planning all the things I could do if I kept it."],
  slip: ['page', "I've put the smallest piece of the sun on the ship and sent it home to Sable. Sable will know what to do with it. One light has to stay on."],
  sway: ['page', "When you get here, don't try to take the sun back by force. Taking it is what caused all this.", "You need to do the opposite. Give it the light you're carrying."],
  span: ['page', "It's sealing me in amber, and it's up to my knees now. It doesn't hurt. I think it wants to keep me safe, the way it keeps everything.", "It honestly believes it's helping. That's the saddest part."],
  mum: ['page', "While I was swinging the hammer, it reached up and touched its own face, as if it had forgotten it had one.", "There's still a person in there. Please try to get them out."],
  gliss: ['page', "This is my last page. My fingers are freezing, which is ridiculous, because I'm sitting inside the sun.", "Tell Sable I'm sorry about the hat. I really should have brought the hat."],
};
// The turns. Each entry: who speaks, then what they say. A line can be a function of the state (nothing said if it gives '').
const TURNS = [
  [['sable', "Look at that. The sun's coming up. I honestly thought I'd never see it again.", "Tell me again what the Hush said to you at the end. It said it was only a hand? Then it belongs to something, and that something is much bigger.", "You've saved our islands, and I can't thank you enough. But whatever sent that thing is still out there.", (s) => s.wonders?.cinder ? "You've already seen that burning world through the telescope. Orrin went that way too. I think you should follow." : "There's an old telescope on Duskmoor that can see past our sky. Light the five star stones around it and take a look. I think that's the way Orrin went."]],
  [['sable', "You've woken five worlds now! Come and stand by me for a second. I want to show you something about the sun."], ['sun', "With five worlds awake, it should be much brighter than that."],
    ['sable', "I found this glowing stone on the deck when Orrin's ship came home empty. I had no idea what it was. I've been using it to prop the door open.", (s) => Object.keys(s.shards || {}).length ? "It's exactly like the shards you've been collecting. Hold them close together and listen. They hum." : "It's been warm for all these years, and it never cools down. And you say people out there have more of them?", "I don't think these fell off the sun. I think these are the sun. Somebody smashed it to pieces.", "Eight more worlds have appeared on your map, past Tidewell. Look for more pieces, and look for more of Orrin's pages. Start wherever you like."]],
  [['sable', "I've put all the pages you found in order. They're badly burned, but it's definitely Orrin's handwriting.", "Orrin made it to the sun. Something had its arms wrapped around it and wouldn't let go, and it was slowly keeping all the light for itself.", "So Orrin broke the sun with a hammer. On purpose. That's why everything went dark that night.", "It was my best friend who did it. But I think I understand why. Nothing can hold on to a thousand pieces at once. And ordinary people found them, and kept them safe, without ever knowing what they had."],
    ['dark', "So that's where it all went.", "The pieces were so small, and so far apart. I looked and looked, and I couldn't find them.", "Thank you for collecting them for me. Bring them here when you have them all."],
    ['sable', "Please tell me you heard that too.", "It's been watching you gather the pieces. Before we take them anywhere near it, I want to know who it is. There are seven more worlds on your map. Someone out there must know."]],
  [['sable', "These new pages aren't Orrin's. The writing's far too tidy. It's somebody's diary, and Orrin must have thrown it out along with the pieces.", "The sun used to have a keeper. A mage, just like you, whose job was to send the morning out to every world, every day.", "Then one day they got scared that the light would run out. So they stopped sharing it. And that's what's up there now."],
    ['dark', "I used to have a name. I let go of it so I could hold more light.", "You're carrying a great deal of the sun now. You can feel it, can't you? You're so bright, and everything around you looks so dark.", "When the time comes, you won't want to give it back. I didn't."],
    ['sable', "Don't listen to it. Come and sit down for a minute. I've made soup.", "You're not like that, and I'll prove it to you when I've worked out how. Seven worlds left. Orrin will have written something for whoever came next. Orrin always leaves a note."]],
  [['sable', "I keep rereading this one page of Orrin's. \"Don't try to take the sun back by force. Give it the light you're carrying.\"", "There's something I never told you about the night it all went dark.", "When the ship came home, I put that little piece of the sun in my lantern to keep one light burning. But I couldn't get it to catch.", "You were only here to fix my roof. You had one spark of magic to your name, and you gave it to my lantern without even asking why. Then you fell asleep on your feet.", "That spark burned for years. And when it finally went out, it didn't disappear. It sat down next to my tent and waited for you to wake up."],
    ['ember', "Ember was yours all along.", "That's how I know you'll be all right up there. You've already given away everything you had once, when nobody was even watching.", (s, n, gate) => n >= gate ? "You've got enough shards to open the sun's gate. Go and bring my friend home. And please, take a hat." : `The sun's gate needs ${gate} shards, and you've got ${n}. Once you have the rest, go and bring my friend home. And please, take a hat.`]],
];
const LATER = { // what the people of the other worlds say after you have helped them, until morning comes
  ferro: "That shard was sitting in my kiln for ten years. All that time I thought my glass was beautiful because I was good at this!", brannoch: "A traveller came through here once with a sunburned nose. They laughed at my hat, then headed off to the sun without one. I hope they're all right.", pell: "All the clocks are starting to agree on the time again. They chime at once now. You wouldn't believe how loud it is.",
  marrow: "Those letters are from an old friend of mine, a traveller called Orrin. The last one says \"back by spring\". It doesn't say which spring.", tamsin: "Have you noticed how the seedlings lean? Even with the sun as weak as it is, they still turn to face it.", luma: "I was outside the night the sun broke. Everyone says it just went dark, but it didn't. For a moment there was light flying everywhere. It was beautiful.",
  sef: "The night it happened, a thousand lights came falling over the dunes. We all thought it was fireworks. We clapped!", corra: "You need sunshine behind the rain to get a rainbow. I keep telling the little ones about rainbows, and they think I'm making them up.", iris: "Try looking at one of those shards through a clear crystal. It's like seeing a hundred sunrises at once.",
  wynn: "Shout something nice before you go. It'll still be echoing around here when you come back.", fennel: "My gran used to say that looking after the sun was somebody's job. We all thought she was joking.", coral: "The bubbles used to have rainbows in them, back when the sun was bright. I'd forgotten all about that until you turned up.",
  quill: "I weighed that shard before I gave it to you. It didn't weigh anything, but the scale tipped all the way down anyway. I still can't explain it.", tobin: "When I was little I waved at the sunrise every single morning. I always had a feeling somebody was waving back.", wenna: "Everyone thanks the moon for my moon-lilies, but moonlight is just borrowed sunlight. Nobody ever thinks to thank the sun.",
  aldo: "An apple tree gives away everything it's got, every single year. And every year it has more. I think about that a lot.", hollis: "Bees save their honey for the winter, but they save it for each other. No bee ever sat on it all by itself.", brook: "If you block the water to save it, it goes green and nobody can drink it. It has to keep moving. My goats taught me that.",
  wendel: "If you hold on to a lumb too tightly, it stops glowing. They only shine when they're with the others.", bram: "A traveller called Orrin wrote to me years ago, to book a seat on the way home. I've kept it free ever since. It's by the window.", hobb: "Whoever broke the sun knew how to swing a hammer. It only took one blow. I expect it broke their heart, though.",
  ottilie: "Clay needs a light touch. Squeeze it too hard because you're scared of dropping it, and you'll ruin it anyway.", pim: "I built this bridge so I could get home to my family. I think you're doing the same thing, just with a much bigger bridge.", posy: "We once had a parcel addressed to \"The Keeper, The Sun\". Nobody would deliver it that far. It was only a thank-you card. I still feel bad about that.",
  marlo: "The hardest thing an actor ever does is walk off the stage while everyone's still clapping. Some people never manage it.", ivo: "Every time I cut a block of ice, the lake just freezes over again. You don't run out by using it. I wish more people knew that.",
};
const MORNING = ["Good morning! I'd forgotten how much I like saying that.", "I got up early just to watch the sunrise. We all did.", "It came up right over there! I'm not ashamed to say I cried.", "I've got my shadow back! I keep waving at it.", "Was it always this warm? I can't believe I'd forgotten how nice this is."];
export const FREED = [
  ['keeper', "No, please don't take it! If I let go, it'll run out, and then there won't be any left for anyone!"],
  ['orrin', "But it ran out every evening, remember? And then you sent out a new morning. You did it every day for years.", "And who are you? Did Sable send you? I specifically said not to send anyone.", "I'm so glad Sable never listens to me.", "You're carrying most of the sun. I can feel it from here. You could keep it, you know. You'd be the most powerful mage who ever lived, and it'd be wonderful, for a year or two.", "Or you could give it back. The heart of the sun is right over there. Nobody can make that choice for you."],
];
export const GIVEN = [
  ['keeper', "Oh! It's warm. I'd been holding it so tightly that I'd forgotten it was warm.", "You're the Sun Mage now. That's all right. I'd rather just clean the lamps, if somebody will show me where we keep them."],
  ['orrin', "I'd really like to go home now. Did Sable say anything about the hat?"],
];

export class Story {
  constructor(G, isle, gate) {
    this.G = G; this.ISLE = isle; this.gate = gate; const s = G.state, W = s.wonders ||= {}; this.t = 0;
    if (!s.story) s.story = { told: s.sunOpen || s.sunEnd ? 5 : s.heart3 && s.ship ? 1 : 0, pages: {} }; // a save from before the chapters: Sable tells it the turns it has earned, one after another
    this.S = s.story; for (let k = 2; k <= Math.min(4, this.S.told); k++) for (const w of CHAPTERS[k].worlds) W[w] = 1;
    // the pages: a scorched sheet turning in the air on the heartstone's dais
    const paper = patchLit(new THREE.MeshLambertMaterial({ color: 0xf2e2bc, emissive: 0x4a3a1c, side: THREE.DoubleSide })), geo = new THREE.PlaneGeometry(0.62, 0.8, 6, 8), p = geo.attributes.position; for (let i = 0; i < p.count; i++) p.setZ(i, Math.sin(p.getY(i) * 5) * 0.06 + p.getX(i) ** 2 * 0.3); geo.computeVertexNormals();
    this.pages = Object.keys(PAGES).map((id) => { const h = G.heartOf[id], at = h.pos.clone().add(new THREE.Vector3(-3.2, 0, -2.6)); at.y = Math.max(h.pos.y + 0.4, groundAt(at.x, at.z, h.pos.y + 2)); const g = new THREE.Group(); g.position.copy(at);
      const m = new THREE.Mesh(geo, paper); m.position.y = 1.3; m.castShadow = true; g.add(m); const gl = glowSprite(0xffd88a, 2.6, 0.4); gl.position.y = 1.3; g.add(gl); g.visible = false; G.scene.add(g); return { id, at, g, m }; });
    this.beam = lightBeam(0xffd98a, 18, 0.9); this.beam.position.copy(G.keeper.pos); this.beam.visible = false; G.scene.add(this.beam);
    this.mark = lightBeam(0xffe2a8, 9, 0.45); this.mark.visible = false; this.mark.userData.global = true; G.scene.add(this.mark);
  }
  get ch() { return Math.min(CHAPTERS.length - 1, this.S.told); } // the chapter you are in
  awake(w) { const s = this.G.state; return w === 'cinder' ? CINDER_ISLES.every((id) => s[this.ISLE[id].flag]) : !!s[this.ISLE[w].flag]; }
  count(k = this.ch) { return CHAPTERS[k].worlds.filter((w) => this.awake(w)).length; }
  ready() { const s = this.G.state, k = this.S.told; if (k >= TURNS.length) return false; return k === 0 ? !!s.heart3 : !!s.heart3 && this.count(k) >= CHAPTERS[k].need; } // Sable has something to say
  gateOpen() { return this.S.told >= TURNS.length || !!this.G.state.sunOpen; }
  pageAt(id) { const s = this.G.state; return !!PAGES[id] && !this.S.pages[id] && !!s[this.ISLE[id].flag]; }

  // ----- scenes -----
  scene(list, done) {
    const G = this.G, s = G.state, n = G.missions?.count() || 0, q = list.map(([who, ...l]) => [who, l.map((x) => typeof x === 'function' ? x(s, n, this.gate) : x).filter(Boolean)]).filter(([, l]) => l.length);
    this.playing = true; G.ui.showHud(false); const step = (i) => { if (i >= q.length) { this.playing = false; this.shot = null; G.camView = null; this.only = null; this.wisps(true); G.ui.showHud(true); G.snapCamera?.(); done && done(); return; } const [who, l] = q[i]; this.look(who); G.ui.say(WHO[{ sun: 'sable', ember: 'sable' }[who] || who] || G.lands?.named(who), l, () => step(i + 1)); };
    step(0);
  }
  wisps(on) { for (const k in this.G.wisps) if (this.G.state.wisps.includes(k)) this.G.wisps[k].obj.visible = on || k === this.only; } // they would hang in front of the lens
  look(who) { // where the camera stands while someone speaks
    const G = this.G, pl = G.player.pos; this.shot = null; this.only = who === 'ember' ? 'ember' : null;
    if (who === 'dark' || who === 'sun') { if (who === 'dark') { sfx('thunder'); G.shake(0.5); rumble(0.6, 0.3, 500); } const d = G.backdrop?.dir; if (d) this.shot = () => { const pos = new THREE.Vector3(pl.x, pl.y + 9, pl.z), at = pos.clone().addScaledVector(d, 50); at.y -= 4; return { pos, at, fov: who === 'dark' ? 30 : 42 }; }; return; }
    if (who === 'ember') { const w = G.wisps.ember; w.pulse = 0.5; sfx('wisp'); burst(w.obj.position, { n: 40, color: w.color, speed: 4, life: 1.4, size: 0.4 }); const c = G.keeper.pos, m = pl.clone().lerp(c, 0.5), d = new THREE.Vector3(c.x - pl.x, 0, c.z - pl.z).normalize(), far = (q) => Math.min(9, ...colliders.filter((o) => o.top > c.y + 1).map((o) => Math.hypot(o.x - q.x, o.z - q.z) - o.r)), at = (k) => m.clone().add(new THREE.Vector3(-d.z * k, 0, d.x * k)), pos = far(at(4.4)) > far(at(-4.4)) ? at(4.4) : at(-4.4); pos.y = Math.max(pl.y + 1.3, groundAt(pos.x, pos.z, pl.y + 3) + 0.9);
      this.shot = () => { w.obj.position.copy(pl).lerp(c, 0.42).setY(pl.y + 1.75 + Math.sin(this.t * 1.5) * 0.08); return { pos, at: m.clone().setY(pl.y + 0.95), fov: 44 }; };  return; }
    const o = { sable: () => G.keeper.pos, orrin: () => G.sun.orrin.pos, keeper: () => G.sun.keeper.pos }[who]?.() || G.lands?.at(who); if (!o) return;
    const a = o.clone(), dir = pl.clone().sub(a).setY(0); G.player.yaw = Math.atan2(-dir.x, -dir.z); if (dir.lengthSq() < 0.1) dir.set(0, 0, 1); dir.normalize(); // over his shoulder, on the side with fewer things in the way
    const at = (sd) => a.clone().addScaledVector(dir, 3.6).add(new THREE.Vector3(-dir.z * sd, 0, dir.x * sd)), clear = (p) => Math.min(9, ...colliders.filter((c) => c.top > a.y + 1).map((c) => Math.hypot(c.x - p.x, c.z - p.z) - c.r)), L = at(2.1), R = at(-2.1), pos = clear(L) >= clear(R) ? L : R; pos.y = Math.max(a.y + 1.75, groundAt(pos.x, pos.z, a.y + 3) + 1);
    this.shot = () => ({ pos, at: a.clone().setY(a.y + 1.15) });
  }
  tell(quiet) { // the turn that ends this chapter
    const G = this.G, k = this.S.told, end = () => { this.S.told = k + 1; const c = CHAPTERS[k + 1], W = G.state.wonders; if (k + 1 >= 2) for (const w of c.worlds) W[w] = 1; const goal = k + 1 === 1 && !W.cinder ? 'Light the five star stones on Duskmoor and look through the telescope' : k + 1 === 5 && G.missions.count() < this.gate ? `Gather sun shards for the gate &nbsp; ${G.missions.count()} / ${this.gate}` : c.goal;
      if (!quiet) { G.ui.banner(`chapter ${['one', 'two', 'three', 'four', 'five', 'six'][k + 1]}`, c.name, c.sub); sfx('heart'); sfx('chime'); rumble(0.6, 0.6, 500); G.ui.objective(goal, 14); if (c.worlds.length && k + 1 >= 2) G.ui.hint(`${c.worlds.length} new worlds on the star map. Any ${['', '', 'two', 'three'][c.need]} will move the story on; go where you like.`, 12); }
      G.save(); };
    if (quiet) end(); else this.scene(TURNS[k], end);
  }
  woke(isle) { // the heart of a world in chapters three to five has woken
    const G = this.G, k = CHAPTERS.findIndex((c, i) => i >= 2 && c.worlds.includes(isle)); if (k < 0) return false; G.addMotes(60);
    const n = this.count(k), c = CHAPTERS[k], name = this.ISLE[isle].name;
    if (k === this.S.told && n >= c.need) { G.ui.objective(`${name} is awake. Sail home: Sable has worked something out`, 14); G.ui.hint(n === c.need ? 'A page has come down by the heartstone. The rest of these worlds will wait for you.' : 'A page has come down by the heartstone.', 12); }
    else { G.ui.objective(k === this.S.told ? `${name} is awake &nbsp; ${n} / ${c.need}` : `${name} is awake`, 14); G.ui.hint('A page has come down by the heartstone.', 10); }
    return true;
  }
  folk(id) { if (this.G.state.sunEnd) { const k = Object.keys(LATER).indexOf(id); return MORNING[Math.max(0, k) % MORNING.length]; } return LATER[id] || "Safe travels, and thanks again for your help!"; }

  // the hooks every module in G.extras has: spells do nothing to a story
  fireAt() { return false; }
  waterAt() { return false; }
  gust() {}
  targets() {}
  solidHit() { return false; }
  pound() {}

  // ----- the frame -----
  interact(pl) {
    const pg = this.pages.find((q) => q.g.visible && q.at.distanceTo(pl) < 2.4); if (!pg) return null;
    return { html: '<span class="btn x">X</span> Read the page', act: () => { const G = this.G; this.S.pages[pg.id] = 1; pg.g.visible = false; sfx('spark'); burst(pg.at.clone().setY(pg.at.y + 1.3), { n: 24, color: 0xffd88a, speed: 3, life: 0.9, size: 0.3 }); G.save(); const [who, ...l] = PAGES[pg.id]; G.ui.say(WHO[who], l, () => G.hintOnce('pages', 'You can read your pages again in the pause menu, under Story.', 8)); } };
  }
  update(dt) {
    this.t += dt; const G = this.G, lv = G.level;
    if (this.playing) { G.camView = this.shot ? this.shot() : null; this.wisps(false); }
    this.mark.visible = false; for (const p of this.pages) { p.g.visible = p.id === lv && this.pageAt(p.id); if (p.g.visible) { this.mark.visible = true; this.mark.position.copy(p.at); p.m.rotation.y += dt * 0.8; p.m.position.y = 1.3 + Math.sin(this.t * 1.6) * 0.1; } }
    this.beam.visible = lv === 'home' && !this.playing && this.ready();
  }
  next() { // where the story points, for the map and the checklist
    const G = this.G; if (this.ready()) return G.level === 'home' || worldOfLevel(G.level) === 'wisp' ? { t: 'Talk to Sable', at: G.keeper.pos } : { t: 'Sail home and talk to Sable', at: G.voyage.ship.position };
    const k = this.S.told, c = CHAPTERS[k]; if (k < 2 || k > 4) return null;
    return { t: `Choose a world on the star map &nbsp;${this.count(k)} / ${c.need}`, at: G.voyage.ship.visible ? G.voyage.ship.position : null };
  }
  page() { // the pause menu's Story page
    const S = this.S, s = this.G.state, end = !!s.sunEnd; let h = '';
    CHAPTERS.forEach((c, k) => { const over = k < S.told || end; if (k > S.told) return; const got = c.worlds.filter((w) => S.pages[w]);
      h += `<div class="pg-h">${k + 1}. ${c.name}</div><p class="pg-p">${over ? c.so : c.sub + ' ' + (this.ready() ? 'Talk to Sable at Lantern Rest.' : c.goal + '.')}</p>`;
      for (const w of got) h += `<p class="pg-p"><i>${this.ISLE[w].name}. ${PAGES[w].slice(1).join(' ')}</i></p>`;
      const left = c.worlds.length - got.length; if (c.worlds.length && left) h += `<p class="pg-foot">${left} page${left > 1 ? 's' : ''} of this chapter still to find</p>`; });
    return h;
  }
}

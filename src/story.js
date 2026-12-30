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
import { sunIcon } from './road.js';

const WHO = { sable: 'Sable, keeper of the lantern', ember: 'Ember', lark: 'Lark, the lamplighter', bram: 'Bram, the gardener', orrin: 'Orrin, the wayfarer', dark: 'Something in the dark', gloam: 'The Gloam', keeper: 'The keeper of the sun', hush: 'The Hush', page: 'A page in Orrin\'s hand', daybook: 'A page from a daybook' };

// `worlds`: what the chapter puts on the star map; `need`: how many of their hearts end it (0: the pieces of the sun do, see ready()). `so`: the story so far, once it is told.
export const CHAPTERS = [
  { name: 'The Long Night', sub: 'Where did the sun go?', worlds: [], need: 0, goal: 'Find the pieces of the sun on the home islands', so: "One morning the sun cracked and fell out of the sky in pieces. You put out your hand to keep one lantern lit, and slept for three years. Then you went out and started bringing the pieces home, and up on Hushpeak you beat the thing that had been putting out every light. At the end it told you it was only a hand. So whose hand was it?" },
  { name: 'The Cold Road', sub: 'Four pieces she hasn\'t got', worlds: ['cinder', 'rime', 'clock', 'tide'], need: 4, goal: 'Follow Orrin\'s road: Cinderglass, Rimehollow, Clockroot, Tidewell', so: "Orrin sailed to the sun to find out why it was fading, and the ship came home empty. You followed the same road and read the pages left along it. Something was holding on to the sun and wouldn't let go, so Orrin broke it, on purpose. Now you're putting it back together, and that something has noticed." },
  { name: 'The Broken Sun', sub: 'Every last piece of it', worlds: ['bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee', 'roll', 'ring', 'year', 'tind', 'weir', 'wool', 'trun', 'lode', 'slip', 'sway', 'span', 'mum', 'gliss'], need: 0, goal: 'Bring all fourteen pieces of the sun home', so: "Fourteen pieces fell where people could find them. The smallest one came down in Sable's yard, no bigger than an egg. You gave it everything you had, and it woke up. It's been sitting on your shoulder ever since, talking." },
  { name: 'Morning', sub: 'The light goes home', worlds: [], need: 0, goal: 'Sail into the sun', so: "You carried the sun back to the one who was too scared to share it, and you gave it away." },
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
  prism: ['page', "It's strong enough to hold on to one big thing forever. But what if it was a lot of little things, all falling in different directions? Nobody has that many hands."],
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
  slip: ['page', "The smallest piece came down over Lantern Rest. I watched it all the way. If anybody can keep a light going, it's Sable. One light has to stay on."],
  sway: ['page', "When you get here, don't try to take the sun back by force. Taking it is what caused all this.", "You need to do the opposite. Give it the light you're carrying."],
  span: ['page', "It's sealing me in amber, and it's up to my knees now. It doesn't hurt. I think it wants to keep me safe, the way it keeps everything.", "It honestly believes it's helping. That's the saddest part."],
  mum: ['page', "While I was swinging the hammer, it reached up and touched its own face, as if it had forgotten it had one.", "There's still a person in there. Please try to get them out."],
  gliss: ['page', "This is my last page. My fingers are freezing, which is ridiculous, because I'm sitting inside the sun.", "Tell Sable I'm sorry about the hat. I really should have brought the hat."],
};
// The turns. Each entry: who speaks, then what they say. A line can be a function of the state (nothing said if it gives ''). 'ember': Ember
// speaks; 'do': something happens; 'spark': Sable speaks while we look at Ember; 'sun': Sable speaks while we look at the sun.
const TURNS = [
  [['sable', "You did it. I could see it from here. Half the sky lit up.", "What did it say to you, at the end?"], ['ember', "It said it was only a hand!"], ['sable', "A hand.", "Then there's a lot more of it somewhere. That's a horrible thought. I'm going to put the kettle on.", (s) => s.wonders?.cinder ? "You've already seen that burning world through the telescope. Orrin went that way too. I think you should follow." : "There's an old telescope on Duskmoor that can see past our sky. Light the five star stones around it and take a look. I think that's the way Orrin went."]],
  [['sable', "I've put all the pages in order. They're badly burned, but I'd know that handwriting anywhere.", "Orrin got there. Something had its arms around the sun, and it was keeping a little more of the light for itself every day. Orrin asked it to stop. Then Orrin tried to make it stop.", "And then Orrin picked up a hammer."], ['sun', "It was Orrin who broke the sun.", "My best friend did that to us. On purpose."],
    ['sable', "I was so angry, I had to go and stand outside. But I think I understand it. That thing could hold on to the sun forever. It couldn't hold on to fourteen pieces, all falling in different directions."],
    ['dark', "So that's where it all went.", "I looked and looked, and I couldn't find them.", "Thank you for collecting them for me. Bring them here when you have them all."],
    ['ember', "I don't like that voice."], ['sable', "Me neither. Come here, both of you.", (s, n, gate) => n < gate ? "It doesn't get them. We find the rest, we keep them in the lighthouse, and then we decide who gets a sun and who doesn't." : "It doesn't get them. They're ours, and they're staying in the lighthouse until we say so.", "Your map's gone all bright, by the way. There are a lot of worlds past Tidewell. You don't have to help every one of them. But I know you."]],
  [['sable', "That's fourteen. That's all of them.", "Except it isn't. There's something I never told you about the morning it broke.", "A fifteenth piece came down. It landed right there in the yard, no bigger than an egg. I put it in my lantern to keep one light burning, and I couldn't get it to catch.", "You were only here to fix my roof. You put your hand on the glass and gave it everything you had, and you fell over.", "It burned for three years. Then one night it went out. And in the morning there was somebody very small sitting on your pillow, asking me what a spoon was."],
    ['ember', "That was me! I asked that!"], ['spark', "That was you."], ['ember', "So I'm a piece of the sun?"], ['spark', "You're the smallest piece of the sun, and you've got his spark in you. That's why you never stop talking."], ['ember', "He never talks."], ['spark', "No. You got all of it."],
    ['sable', "The gate's open. I've packed the pieces for you. Mind your fingers, they're warm.", "Go and bring my friend home. And please, take a hat."]],
];
const LATER = { // what the people of the other worlds say after you have helped them, until morning comes
  ferro: "I used to think my glass was beautiful because I was good at this. Turns out I just had very good light.", brannoch: "That hammer was the best thing I ever made. I'd give a lot to have made it worse.", pell: "All the clocks are starting to agree on the time again. They chime at once now. You wouldn't believe how loud it is.",
  marrow: "Those letters are from an old friend of mine, a traveler called Orrin. The last one says \"back by spring\". It doesn't say which spring.", tamsin: "Have you noticed how the seedlings lean? Even with the sun as weak as it is, they still turn to face it.", luma: "I was outside the morning the sun broke. Everybody remembers the dark. I remember the second before it, when there was light flying everywhere. I feel bad for thinking it was beautiful.",
  sef: "The morning it happened, all these lights went over the dunes with smoke coming off them. We thought it was fireworks. We clapped!", corra: "You need sunshine behind the rain to get a rainbow. I keep telling the little ones about rainbows, and they think I'm making them up.", iris: "Try looking at what's left of the sun through a clear crystal. It's still in there, a hundred times over.",
  wynn: "Shout something nice before you go. It'll still be echoing around here when you come back.", fennel: "My gran used to say that looking after the sun was somebody's job. We all thought she was joking.", coral: "The bubbles used to have rainbows in them, back when the sun was bright. I'd forgotten all about that until you turned up.",
  quill: "I've weighed everything on this island twice, including me. Nothing's any heavier since the sun broke. It only feels like it.", tobin: "When I was little I waved at the sunrise every single morning. I always had a feeling somebody was waving back.", wenna: "Everyone thanks the moon for my moon-lilies, but moonlight is just borrowed sunlight. Nobody ever thinks to thank the sun.",
  aldo: "An apple tree gives away everything it's got, every single year. And every year it has more. I think about that a lot.", hollis: "Bees save their honey for the winter, but they save it for each other. No bee ever sat on it all by itself.", brook: "If you block the water to save it, it goes green and nobody can drink it. It has to keep moving. My goats taught me that.",
  wendel: "If you hold on to a lumb too tightly, it stops glowing. They only shine when they're with the others.", bram: "A traveler called Orrin wrote to me years ago, to book a seat on the way home. I've kept it free ever since. It's by the window.", hobb: "Whoever broke the sun knew how to swing a hammer. It only took one blow. I expect it broke their heart, though.",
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
    if (!s.story) s.story = { told: s.sunOpen || s.sunEnd ? 3 : s.heart3 && s.ship ? 1 : 0, pages: {}, v: 2 }; // a save from before the chapters: Sable tells it the turns it has earned, one after another
    if (!s.story.v) { s.story.told = s.sunOpen || s.sunEnd ? 3 : [0, 1, 2, 2, 2, 3][Math.min(5, s.story.told)]; s.story.v = 2; } // from when there were six chapters
    this.S = s.story; if (this.S.told >= 2) for (const w of CHAPTERS[2].worlds) W[w] = 1;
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
  ready() { const s = this.G.state, k = this.S.told; if (k >= TURNS.length || !this.G.loss?.S.done) return false; return k === 0 ? false : !!s.heart3 && this.count(k) >= CHAPTERS[k].need && (k < 2 || this.G.missions.found() >= this.gate && !this.G.road.waiting()); } // Sable has something to say
  gateOpen() { return this.S.told >= TURNS.length || !!this.G.state.sunOpen; }
  pageAt(id) { const s = this.G.state; return !!PAGES[id] && !this.S.pages[id] && !!s[this.ISLE[id].flag]; }

  // ----- scenes -----
  scene(list, done) {
    const G = this.G, s = G.state, n = G.missions?.count() || 0, q = list.map(([who, ...l]) => who === 'do' ? [who, l] : [who, l.map((x) => typeof x === 'function' ? x(s, n, this.gate) : x).filter(Boolean)]).filter(([, l]) => l.length);
    this.playing = true; this.other = (list[0][0] === 'ember' && list[1] ? { sable: G.keeper.pos, bram: G.kin?.a.main?.pos, lark: G.loss?.at('lark') || G.road.larkPos() }[list[1][0]] || G.cold?.at(list[1][0]) : null) || null; G.ui.showHud(false); G.ui.endCall(); const step = (i) => { if (i >= q.length) { this.playing = false; this.shot = null; G.camView = null; this.only = null; this.wisps(true); G.ui.showHud(true); G.snapCamera?.(); done && done(); return; } const [who, l] = q[i]; if (who === 'do') { l[0](); step(i + 1); return; } this.look(who); G.ui.say(WHO[{ sun: 'sable', spark: 'sable' }[who] || who] || G.cold?.named(who) || G.lands?.named(who), l, () => step(i + 1)); };
    step(0);
  }
  wisps(on) { for (const k in this.G.wisps) if (this.G.state.wisps.includes(k)) this.G.wisps[k].obj.visible = on || k === this.only; } // they would hang in front of the lens
  look(who) { // where the camera stands while someone speaks
    const G = this.G, pl = G.player.pos; if (G.ui.skipping) return; if (who === 'spark') who = 'ember'; this.shot = null; this.only = who === 'ember' ? 'ember' : null;
    if (who === 'dark' || who === 'sun') { if (who === 'dark') { sfx('thunder'); G.shake(0.5); rumble(0.6, 0.3, 500); } const d = G.backdrop?.dir; if (d) this.shot = () => { const pos = new THREE.Vector3(pl.x, pl.y + 9, pl.z), at = pos.clone().addScaledVector(d, 50); at.y -= 4; return { pos, at, fov: who === 'dark' ? 30 : 42 }; }; return; }
    if (who === 'ember') { const w = G.wisps.ember; w.pulse = 0.5; sfx('wisp'); burst(w.obj.position, { n: 40, color: w.color, speed: 4, life: 1.4, size: 0.4 }); const c = this.other || G.keeper.pos, m = pl.clone().lerp(c, 0.5), d = new THREE.Vector3(c.x - pl.x, 0, c.z - pl.z).normalize(), far = (q) => Math.min(9, ...colliders.filter((o) => o.top > c.y + 1).map((o) => Math.hypot(o.x - q.x, o.z - q.z) - o.r)), at = (k) => m.clone().add(new THREE.Vector3(-d.z * k, 0, d.x * k)), pos = far(at(4.4)) > far(at(-4.4)) ? at(4.4) : at(-4.4); pos.y = Math.max(pl.y + 1.3, groundAt(pos.x, pos.z, pl.y + 3) + 0.9);
      this.shot = () => { w.obj.position.copy(pl).lerp(c, 0.42).setY(pl.y + 1.75 + Math.sin(this.t * 1.5) * 0.08); return { pos, at: m.clone().setY(pl.y + 0.95), fov: 44 }; };  return; }
    const o = G.cold?.at(who) || G.loss?.at(who) || { sable: () => G.keeper.pos, orrin: () => G.sun.orrin.pos, keeper: () => G.sun.keeper.pos, lark: () => G.road.larkPos(), bram: () => G.kin.a.main?.pos }[who]?.() || G.lands?.at(who); if (!o) return; this.other = o;
    const a = o.clone(), dir = pl.clone().sub(a).setY(0); G.player.yaw = Math.atan2(-dir.x, -dir.z); if (dir.lengthSq() < 0.1) dir.set(0, 0, 1); dir.normalize(); // over his shoulder, on the side with fewer things in the way
    const at = (sd) => a.clone().addScaledVector(dir, 3.6).add(new THREE.Vector3(-dir.z * sd, 0, dir.x * sd)), clear = (p) => Math.min(9, ...colliders.filter((c) => c.top > a.y + 1).map((c) => Math.hypot(c.x - p.x, c.z - p.z) - c.r)), L = at(2.1), R = at(-2.1), pos = clear(L) >= clear(R) ? L : R; pos.y = Math.max(a.y + 1.75, groundAt(pos.x, pos.z, a.y + 3) + 1);
    this.shot = () => ({ pos, at: a.clone().setY(a.y + 1.15) });
  }
  tell(quiet) { // the turn that ends this chapter
    const G = this.G, k = this.S.told, end = () => { this.S.told = k + 1; const c = CHAPTERS[k + 1], W = G.state.wonders; if (k + 1 >= 2) for (const w of c.worlds) W[w] = 1; const goal = k + 1 === 1 && !W.cinder ? 'Light the five star stones on Duskmoor and look through the telescope' : k + 1 === 2 ? `${c.goal} &nbsp; ${G.missions.count()} / ${this.gate}` : c.goal;
      if (!quiet) { G.ui.banner(`chapter ${['one', 'two', 'three', 'four'][k + 1]}`, c.name, c.sub); sfx('heart'); sfx('chime'); rumble(0.6, 0.6, 500); G.ui.objective(goal, 14); if (c.worlds.length && k + 1 >= 2) G.ui.hint(`${c.worlds.length} new worlds on the star map. Visit them whenever you like, or not at all.`, 12); }
      G.save(); };
    if (quiet) end(); else this.scene(TURNS[k], end);
  }
  woke(isle) { // the heart of one of the worlds past Tidewell has woken: yours to visit or not
    const G = this.G; if (!CHAPTERS[2].worlds.includes(isle)) return false; G.addMotes(60);
    G.ui.objective(`${this.ISLE[isle].name} is awake`, 14); G.ui.hint('One of the lost pages has come down by the heartstone.', 10); return true;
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
    if (this.playing) { G.camView = G.loss?.frame ? G.loss.frame() : this.shot ? this.shot() : null; this.wisps(false); }
    this.mark.visible = false; for (const p of this.pages) { p.g.visible = p.id === lv && this.pageAt(p.id); if (p.g.visible) { this.mark.visible = true; this.mark.position.copy(p.at); p.m.rotation.y += dt * 0.8; p.m.position.y = 1.3 + Math.sin(this.t * 1.6) * 0.1; } }
    if (G.loss?.gone() && !this.playing && this.ready()) this.tell(true); this.beam.visible = lv === 'home' && !this.playing && (this.ready() || !!G.loss?.canSup());
  }
  next() { // where the story points, for the map and the checklist
    const G = this.G; if (this.ready()) return G.level === 'home' || worldOfLevel(G.level) === 'wisp' ? { t: 'Talk to Sable', at: G.keeper.pos } : { t: 'Sail home and talk to Sable', at: G.voyage.ship.position };
    return null;
  }
  page() { // the pause menu's Story page
    const S = this.S, s = this.G.state, end = !!s.sunEnd, n = this.G.missions.count(); let h = `<div style="float:right">${sunIcon(n, '11vh')}</div><div class="pg-h">Pieces of the sun &nbsp;${n} / ${this.gate}</div>`;
    CHAPTERS.forEach((c, k) => { const over = k < S.told || end; if (k > S.told) return; const got = c.worlds.filter((w) => S.pages[w]);
      h += `<div class="pg-h">${k + 1}. ${c.name}</div><p class="pg-p">${over ? c.so : c.sub + ' ' + (this.ready() ? 'Talk to Sable at Lantern Rest.' : c.goal + '.')}</p>`;
      for (const w of got) h += `<p class="pg-p"><i>${this.ISLE[w].name}. ${PAGES[w].slice(1).join(' ')}</i></p>`;
      const left = c.worlds.length - got.length; if (c.worlds.length && left) h += `<p class="pg-foot">${left} page${left > 1 ? 's' : ''} of this chapter still to find</p>`; });
    return h;
  }
}

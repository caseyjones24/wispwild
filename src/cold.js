// The Cold Road: the four sailing worlds after the night she came (docs/the-story.md, "Part two"). What belongs to one world is in its own file
// (street.js: Cinderglass); here is what runs through all four: who is aboard, the letters Juniper reads on the way (LETTERS), and where you
// wake up. State key `cold` ({ letters: how many have been read out, met: { <world>: 1 } }).
import { Street } from './street.js';
import { FlameRun } from './flamerun.js';
import { Actor } from './kin.js';
import { placeNew } from './levels.js';
import * as THREE from 'three';
import { P } from './world.js';
import { sfx } from './audio.js';

// Lark's letters to Sable, in the order they were sent: [number, what it says]. The ones that carry the story come on the four voyages; the rest,
// one for every other world you sail to.
export const LETTERS = {
  cinder: [1, "Dear Sable, I've burned the oatmeal. At the SUN. You'd think it would be good at breakfast. There's a window, and I waved at everybody this morning. They can't see me, but it seemed rude not to. When are you coming? It's only that the year's nearly up. No rush. I'm just asking."],
  rime: [19, "Dear Sable, Orrin brought the mail! Orrin says you had a bad winter, and you're definitely coming in the spring. I've aired the other room. I've knitted you a blanket. It's a bit wide. It's about four beds wide, I lost count."],
  clock: [26, "I slept in. I've done this every single day for ten years, and one morning I slept in, by one hour. There was a girl on Rimehollow who went skating at the usual time. Isa. Her name was Isa. Isa. Isa. Isa. Isa. Isa. Isa. Isa. Isa. Isa. Isa."],
  tide: [33, "I've had an idea, and it's a good one. I'm going to keep a little back. Only a little, every day, just in case. Then if I'm ever late again, there'll be some spare. Nobody will notice. And nobody will ever go short."],
  sun: [41, "Orrin says you're coming in the spring. Orrin always says that."],
  bloom: [2, "Dear Sable, do you know how many flowers open at the same second I do? I counted a hillside. Then I lost my place, so I did it again tomorrow."],
  moon: [3, "Dear Sable, the moon isn't lit at all, did you know that? It's just borrowing. I've decided not to mind."],
  dune: [4, "Dear Sable, there's a man who gets up before I do. Every day! He sits on a sand hill and waits for me. I feel I ought to do something special, but it's just the sun again."],
  storm: [5, "Dear Sable, cloudy all week. Do you know how annoying it is to do your best work behind a curtain?"],
  prism: [6, "Dear Sable, I found out what makes rainbows, and it's me. I had to sit down."],
  echo: [7, "Dear Sable, I've started talking to myself. I'm quite good company. I do go on, though."],
  cap: [8, "Dear Sable, thank you for the socks. I'm wearing all of them. It's boiling in here, but they're from you."],
  bub: [9, "Dear Sable, Orrin came by with the mail and stayed for supper. Told me the one about the goat. I laughed so hard that Tuesday was a bit wobbly. Sorry about Tuesday."],
  tee: [10, "Dear Sable, it's a year today! I made a cake and put it in your place."],
  roll: [11, "Dear Sable, a boy waved at the sunrise this morning. At me! He was only shading his eyes, I think. I'm counting it."],
  ring: [12, "Dear Sable, never mind about the year. I know the roof needs doing. I can do another one, I've got the hang of it now."],
  year: [13, "Dear Sable, I made the evenings longer for you this month, because you said you never get anything finished. Did you get anything finished?"],
  tind: [14, "Dear Sable, I've grown out of all my clothes. I'm wearing the curtains. They suit me."],
  weir: [15, "Dear Sable, I can see the lighthouse from here if I lean right out. I always do it last. Did you know I always do it last? That's so I can stay a minute."],
  wool: [16, "Dear Sable, I saw you! You were out in the yard with the washing. You looked right up. Then you put your hand over your eyes and went in."],
  trun: [17, "Dear Sable, happy birthday. I sent you a good one. Did you see? I put some pink in it."],
  lode: [18, "Dear Sable, I don't think I sound like myself when I talk out loud any more. Do I still sound like myself when I write?"],
  slip: [20, "Dear Sable, it's all right about the spring."],
  sway: [21, "Dear Sable, there are children on Swaybough who sleep in the trees. Four of them, in a row, like birds. I do their tree very slowly."],
  span: [22, "Dear Sable, I had a cold, and I still went. I think that was a brave thing to do, and I haven't got anybody to tell. So. I had a cold, and I still went."],
  mum: [23, "Dear Sable, they put on a play about me! I was played by a man with a bucket on his head. He was very good."],
  gliss: [24, "Dear Sable, it's ten years. I've never missed a day. Not one. I just wanted to write that down where somebody would see it."],
};

const ISA = [ // Brannoch's forge, when Rimehollow is warm again
  ['brannoch', "You did it, then. Come in out of that, both of you. Mind the skates."],
  ['ember', "They're tiny!"],
  ['brannoch', "They're Isa's. My daughter.", "She went skating at the usual time, same as every day. Only the morning was an hour late, so it was still dark, and she couldn't see the thin place.", "Nobody up there ever said why."],
  ['juniper', "She did. It's in letter twenty-six."],
  ['brannoch', "Did she.", "...", "There's something I haven't told anybody. Orrin stopped here, on the way up. Wanted a point put on a hammer."],
  ['ember', "What for?"],
  ['brannoch', "A stuck door.", "I didn't believe it. I did it anyway."],
  ['juniper', "Orrin broke the sun? But Orrin brought the mail. Orrin was the only friend she had."],
  ['brannoch', "I know. I think about it every time I pick up a hammer."],
];
const DECK = { // what Juniper says if you stop and talk to her on the ship
  cinder: "I'm keeping an eye on the ship. And the lava. Mostly the lava.", rime: "Go on, I'm fine. I've got the blanket. It really is four beds wide.", clock: "Can you hear that howling? That's got to be Gale. Nothing else is that annoyed.", tide: "I don't want to talk about it. Not yet.",
};

export class Cold {
  constructor(G) {
    this.G = G; this.S = G.state.cold = { letters: 0, met: {}, ...(G.state.cold || {}) }; this.people = {}; this.street = G.street = new Street(G); this.person('nan', 'The old woman on the step', () => this.street.nan.pos); this.person('ferro', 'Ferro, the glassblower', () => this.street.ferro.pos); this.june = new Actor('juniper', P('rime', 0, 40), G.scene, 'rime'); this.june.person.wear(G.lands.holl.coat()); this.june.model.visible = false; this.person('juniper', 'Juniper', () => this.june.model.visible ? this.june.pos : G.loss.at('juniper')); this.person('brannoch', 'Brannoch, the smith', () => G.folk.people.brannoch.pos); this.flame = G.flame = new FlameRun(G); G.extras.push(this.flame);
    G.extras.push(this.street);
  }
  person(id, name, at) { this.people[id] = { name, at }; }
  named(who) { return this.people[who]?.name; }
  at(who) { return this.people[who]?.at() || null; }
  get on() { return this.G.loss.gone(); }
  berth(w) { return w.id === 'cinder' && this.street.on ? 'cstreet' : w.home; } // where the ship comes in
  spawnAt(id) { return id === 'cinder' ? this.street.spawnAt() : null; }
  next() { const G = this.G; return this.street.next() || this.flame.next() || (this.isa && G.level === 'rime' ? { t: G.folk.done('brannoch') ? 'Get warm at Brannoch\'s' : 'Thaw Brannoch\'s door', at: G.folk.people.brannoch.pos, lv: 'rime' } : null); }
  get isa() { return this.on && !!this.G.state.heart10 && !this.S.isa; } // Brannoch still has something to say
  talk(id) { // a person of these worlds with more to tell than folk.js knows. True if they said it
    const G = this.G; if (id !== 'brannoch' || !this.isa || !G.folk.done('brannoch')) return false; const b = G.folk.people.brannoch.pos, p = G.player.pos, d = new THREE.Vector3(p.x - b.x, 0, p.z - b.z).normalize(); this.stand(new THREE.Vector3(p.x + d.z * 1.7, p.y, p.z - d.x * 1.7), b, 'rime'); this.held = 1; G.story.scene(ISA, () => { this.S.isa = 1; this.held = 0; G.save(); G.ui.objective(G.atlas.next()?.t || 'Sail on to Clockroot', 14); }); return true;
  }
  stand(p, look, lv) { const a = this.june; a.pos.copy(p); a.yaw = Math.atan2(look.x - p.x, look.z - p.z); a.lv = lv; a.model.userData.level = lv; a.watch = false; a.model.visible = true; a.model.position.copy(p); a.play('Idle'); placeNew(a.model); }
  aboard() { // on the deck, wherever the ship is
    const G = this.G, V = G.voyage, a = this.june, w = { cstreet: 'cinder', cinder: 'cinder', rime: 'rime', clock: 'clock', tide: 'tide' }[V.at], here = this.on && !!w && V.ship.visible && !V.travel; if (this.held) return; a.model.visible = here && G.level === V.ship.userData.level; if (!a.model.visible) return; const q = V.deckAt(1.3, 1.6); if (a.lv !== G.level || a.pos.distanceTo(q) > 1) this.stand(q, G.player.pos, G.level); a.watch = true; a.pos.copy(q); a.w = w;
  }
  // under way: a letter, on the screen between two worlds
  letter(w) { const l = this.on && !this.S.met[w.id] && LETTERS[w.id]; if (!l) return null; this.S.met[w.id] = 1; return { over: `Juniper reads you letter ${l[0]}`, text: l[1] }; }
  arrive(w) { // true if this world has its own way of beginning
    const G = this.G; if (w.id === 'cinder' && this.street.on) { G.state.seen.cinder = 1; G.ui.call('Juniper', 'It\'s hot. Why is it so hot? Are those people waving, or running?', 5); return true; } return false;
  }
  fireAt() { return false; } waterAt() { return false; } solidHit() { return false; } targets() {} gust() {} pound() {} 
  interact(p) { const a = this.june; return a.model.visible && !this.held && p.distanceTo(a.pos) < 2.6 ? { html: '<span class="btn x">X</span> Talk to Juniper', act: () => this.G.ui.say('Juniper', [DECK[a.w]]) } : null; }
  update(dt) { this.aboard(); if (this.june.model.visible) this.june.update(dt, this.G); }
}

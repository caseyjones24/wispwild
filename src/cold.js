// The Cold Road: the four sailing worlds after the night she came (docs/the-story.md, "Part two"). What belongs to one world is in its own file
// (street.js: Cinderglass); here is what runs through all four: who is aboard, the letters Juniper reads on the way (LETTERS), and where you
// wake up. State key `cold` ({ letters: how many have been read out, met: { <world>: 1 } }).
import { LETTERS, BOX } from './letters.js';
import { Street } from './street.js';
import { FlameRun } from './flamerun.js';
import { Toll } from './toll.js';
import { Deep } from './deep.js';
import { Actor } from './kin.js';
import { placeNew } from './levels.js';
import * as THREE from 'three';
import { P } from './world.js';
import { sfx } from './audio.js';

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
    this.G = G; this.S = G.state.cold = { letters: 0, met: {}, ...(G.state.cold || {}) }; this.people = {}; this.said = {}; this.street = G.street = new Street(G); this.person('nan', 'The old woman on the step', () => this.street.nan.pos); this.person('ferro', 'Ferro, the glassblower', () => this.street.ferro.pos); this.june = new Actor('juniper', P('rime', 0, 40), G.scene, 'rime'); this.june.person.wear(G.lands.holl.coat()); this.june.model.visible = false; this.person('juniper', 'Juniper', () => this.june.model.visible ? this.june.pos : G.loss.at('juniper')); this.person('brannoch', 'Brannoch, the smith', () => G.folk.people.brannoch.pos); this.flame = G.flame = new FlameRun(G); G.extras.push(this.flame); this.toll = G.toll = new Toll(G); G.extras.push(this.toll); this.deep = G.deep = new Deep(G); G.extras.push(this.deep); G.voyage.moors.cbow = this.deep.moor(); this.person('orrin', 'Orrin', () => this.deep.orrin.model.visible ? this.deep.orrin.pos : null);
    G.extras.push(this.street);
  }
  person(id, name, at) { this.people[id] = { name, at }; }
  named(who) { return this.people[who]?.name; }
  at(who) { if (who === 'lark' && this.deep.lark.model.visible) return this.deep.lark.pos; return this.people[who]?.at() || null; }
  get on() { return this.G.loss.gone(); }
  berth(w) { return w.berth ? w.berth : w.id === 'cinder' && this.street.on ? 'cstreet' : w.id === 'tide' && this.deep.crossing() ? 'cbow' : w.home; } // where the ship comes in
  spawnAt(id) { return this.G.dawn.spawnAt() || id === 'cinder' ? this.street.spawnAt() : null; }
  next() { const G = this.G; return this.street.next() || this.flame.next() || this.toll.next() || this.deep.next() || (this.isa && G.level === 'rime' ? { t: G.folk.done('brannoch') ? 'Get warm at Brannoch\'s' : 'Thaw Brannoch\'s door', at: G.folk.people.brannoch.pos, lv: 'rime' } : null); }
  get isa() { return this.on && !!this.G.state.heart10 && !this.S.isa; } // Brannoch still has something to say
  talk(id) { // a person of these worlds with more to tell than folk.js knows. True if they said it
    const G = this.G; if (id !== 'brannoch' || !this.isa || !G.folk.done('brannoch')) return false; const b = G.folk.people.brannoch.pos, p = G.player.pos, d = new THREE.Vector3(p.x - b.x, 0, p.z - b.z).normalize(); this.stand(new THREE.Vector3(p.x + d.z * 1.7, p.y, p.z - d.x * 1.7), b, 'rime'); this.held = 1; G.story.scene(ISA, () => { this.S.isa = 1; this.held = 0; G.save(); G.ui.objective(G.atlas.next()?.t || 'Sail on to Clockroot', 14); }); return true;
  }
  stand(p, look, lv) { const a = this.june; a.pos.copy(p); a.yaw = Math.atan2(look.x - p.x, look.z - p.z); a.lv = lv; a.model.userData.level = lv; a.watch = false; a.model.visible = true; a.model.position.copy(p); a.play('Idle'); placeNew(a.model); }
  aboard() { // on the deck, wherever the ship is
    const G = this.G, V = G.voyage, a = this.june, w = { cstreet: 'cinder', cinder: 'cinder', rime: 'rime', clock: 'clock', tide: 'tide' }[V.at], here = this.on && !!w && V.ship.visible && !V.travel; if (this.held) return; if (this.G.dawn.night) return; a.model.visible = here && G.level === V.ship.userData.level; if (!a.model.visible) return; const q = V.deckAt(1.3, 1.6); if (a.lv !== G.level || a.pos.distanceTo(q) > 1) this.stand(q, G.player.pos, G.level); a.watch = true; a.pos.copy(q); a.w = w;
  }
  chat(line) { // something to say, and then, if you like, the next letter out of the box
    const G = this.G, k = this.S.box || 0, l = BOX[k], key = 'c' + line; if (!this.said[key] || !l) { this.said[key] = 1; G.ui.say('Juniper', [line]); return; } this.S.box = k + 1; G.ui.say(`Juniper reads letter ${l[0]}`, [l[1]]); G.save();
  }
  heard() { const o = []; for (const w in LETTERS) if (this.S.met[w] || this.G.state.story.pages[w]) o.push(LETTERS[w]); for (let i = 0; i < (this.S.box || 0); i++) o.push(BOX[i]); return o.sort((a, b) => a[0] - b[0]); }
  tells(lv) { return this.on && ['cinder', 'rime', 'clock', 'tide'].includes(lv) && !this.G.state[{ cinder: 'heart6', rime: 'heart10', clock: 'heart11', tide: 'heart12' }[lv]]; } // this world still has its story to tell
  // under way: a letter, on the screen between two worlds
  letter(w) { const l = this.on && !this.S.met[w.id] && LETTERS[w.id]; if (!l) return null; this.S.met[w.id] = 1; return { over: `Juniper reads you letter ${l[0]}`, text: l[1] }; }
  arrive(w) { // true if this world has its own way of beginning
    const G = this.G; if (w.own) { G.dawn.arrive(w); return true; } if (w.id === 'cinder' && this.street.on) { G.state.seen.cinder = 1; G.ui.call('Juniper', 'It\'s hot. Why is it so hot? Are those people waving, or running?', 5); return true; } if (w.id === 'tide' && this.deep.crossing()) { this.deep.meet(); return true; } return false;
  }
  fireAt() { return false; } waterAt() { return false; } solidHit() { return false; } targets() {} gust() {} pound() {} 
  interact(p) { const a = this.june; return a.model.visible && !this.held && p.distanceTo(a.pos) < 2.6 ? { html: '<span class="btn x">X</span> Talk to Juniper', act: () => this.chat(DECK[a.w]) } : null; }
  update(dt) { this.aboard(); if (this.june.model.visible) this.june.update(dt, this.G); }
}

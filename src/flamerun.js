// The flame through the blizzard (docs/the-story.md, "Rimehollow"). All three watchfires burn, but the big beacon in the middle has been cold so
// long that only a flame carried to it by hand will take. You light a brand at the north fire, the wind turns round and blows in your face, and
// the fires behind you start to go out, because Lark is coming for this one too. The flame shrinks in the wind: get behind a stone, or raise
// one, and feed it at a fire bowl. State key `flame` ({ terra: 1 met at the dock, done: 1 }). Test: tools/coldtest.js d, e.
import * as THREE from 'three';
import { P, groundAt } from './world.js';
import { glowSprite, burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Stalker } from './stalker.js';

const v = new THREE.Vector3(), LIFE = 20, GUST = 3.2, PUSH = 5.4; // how long the flame lasts in still air, how much faster it goes in the wind, how hard the wind blows
export class FlameRun {
  constructor(G) {
    this.G = G; this.S = G.state.flame = { ...(G.state.flame || {}) }; if (G.state.heart10) this.S.done = this.S.terra = 1; this.on = false; this.k = 1; this.t = 0; this.drift = P('rime', -4.5, 35); this.lark = new Stalker(G, P('rime', 0, -40), 'rime');
    const g = this.g = new THREE.Group(); this.fl = glowSprite(0xffa040, 2.4, 1); this.hot = glowSprite(0xfff0c0, 1.1, 1); g.add(this.fl, this.hot); g.visible = false; g.userData.global = true; G.scene.add(g); if (this.due) { const h = G.heartOf.rime; h.ready = false; h.setProgress(2); } // rime.js had it ready
  }
  get due() { const R = this.G.state.rime; return this.G.loss.gone() && !this.S.done && !this.G.state.heart10 && !this.G.state.guard?.rime && R.fires.every(Boolean); }
  get ready() { return !this.due; }
  get fire() { return this.G.rime.fires[0]; } // the north one
  next() { const G = this.G; if (G.level !== 'rime') return null; if (!this.S.terra && G.loss.S.wisps.includes('terra')) return { t: 'Dig Terra out of the snow', at: this.drift, lv: 'rime' }; return this.due ? this.on ? { t: 'Carry the flame to the beacon in the middle', at: G.heartOf.rime.pos, lv: 'rime' } : { t: 'Take a flame from the north watchfire', at: this.fire.pos, lv: 'rime' } : null; }
  asked() { const G = this.G; G.ui.banner('all three burn', 'One flame to go', 'Take it from the north fire'); G.ui.call('Brannoch', 'The big one won\'t catch from a spark. You\'ll have to carry it a flame, from the north fire.', 6); G.ui.objective('Take a flame from the north watchfire', 14); }
  take() {
    const G = this.G, f = this.fire; this.on = true; this.k = 1; this.t = 0; this.g.visible = true; sfx('brazier'); burst(f.top, { n: 40, color: 0xffb060, speed: 6, life: 1, size: 0.5 }); const p = v.copy(f.pos); p.z -= 9; this.lark.start(p, 'rime', 5.2, () => this.lost(1)); this.lark.t = -2.2; if (!this.told) { this.told = 1; G.ui.call('Ember', 'Did the wind just turn around?', 3); this.sayT = 3.6; } G.ui.objective('Carry the flame to the beacon in the middle', 9);
  }
  end() { this.on = false; this.g.visible = false; this.lark.stop(); this.G.slowMul = 1; if (!this.fire.lit) this.fire.light(this.G, true); }
  lost(caught) { // she has it, or the wind does: back to the north fire
    const G = this.G, pl = G.player; this.end(); burst(this.g.position, { n: 30, color: 0x8a94b8, speed: 4, life: 0.8, size: 0.5 }); sfx(caught ? 'gust' : 'burn'); G.ui.flash(0.6, '#0b0f1a'); const f = this.fire.pos; pl.teleport(new THREE.Vector3(f.x, groundAt(f.x, f.z + 3.5, f.y + 4) + 0.2, f.z + 3.5), 0); pl.vel.set(0, 0, 0); G.rime.warmth = 1; G.turnCamera(-Math.PI, 0.2); G.snapCamera();
    if (caught) G.ui.call('Lark', 'I\'ll look after that one. You\'re cold. Go home.', 4.5); else G.ui.call('Ember', 'It went out! Get behind something when it blows!', 4);
  }
  give() {
    const G = this.G; this.end(); this.S.done = 1; G.heartOf.rime.setProgress(3); burst(G.heartOf.rime.pos.clone().setY(G.heartOf.rime.pos.y + 3), { n: 120, color: 0xffb060, speed: 13, life: 1.4, size: 0.8, up: 6 }); sfx('heart'); G.save(); G.startHeart('rime');
  }
  // ----- the hooks -----
  fireAt() { return false; } gust() {}
  targets(consider) { const G = this.G, p = G.player.pos; if (this.on && G.spells.kind === 'terra') { const x = p.x, z = p.z + 3.6; consider(new THREE.Vector3(x, groundAt(x, z, p.y + 3) + 0.2, z), 1.6); } } // Terra puts a stone between you and the wind
  solidHit() { return false; } pound() {}
  waterAt(pos, r) { if (this.on && this.g.position.distanceTo(pos) < r) { this.k = Math.min(this.k, 0.15); } return false; }
  interact(p) {
    const G = this.G; if (G.level !== 'rime') return null; if (!this.S.terra && G.loss.S.wisps.includes('terra') && p.distanceTo(this.drift) < 4) return { html: '<span class="btn x">X</span> Dig Terra out', act: () => this.dig() };
    if (this.due && !this.on && p.distanceTo(this.fire.pos) < 6.5) return { html: '<span class="btn x">X</span> Take a flame', act: () => this.take() };
    return this.on && p.distanceTo(G.heartOf.rime.pos) < 5 ? { html: '<span class="btn x">X</span> Light the beacon', act: () => this.give() } : null;
  }
  dig() { const G = this.G; this.S.terra = 1; sfx('terra'); burst(this.drift, { n: 70, color: 0xf4f8ff, speed: 8, life: 1, size: 0.7, up: 6 }); G.wisps.terra.obj.position.copy(this.drift); G.loss.back('terra'); G.ui.call('Ember', 'Terra! It says it wasn\'t cold and it wasn\'t waiting. It was a bit waiting.', 5); G.ui.objective('Light the three watchfires of Rimehollow &nbsp; 0 / 3', 12); this.heap.visible = false; G.save(); }
  mound() { const m = new THREE.Mesh(new THREE.SphereGeometry(1.7, 20, 12), this.G.rime.iceMat.clone()); m.material.color.setHex(0xf4f8ff); m.material.emissive.setHex(0x000000); m.scale.y = 0.62; this.drift.y = groundAt(this.drift.x, this.drift.z, 60); m.position.copy(this.drift); m.userData.level = 'rime'; m.userData.crisp = true; this.G.scene.add(m); return m; }
  update(dt) {
    const G = this.G, pl = G.player, p = pl.pos; G.slowMul = 1; if (!this.heap) this.heap = this.mound(); if (G.level !== 'rime') { if (this.on) this.end(); return; } this.t += dt;
    const buried = !this.S.terra && G.loss.S.wisps.includes('terra'); this.heap.visible = buried; if (buried) { const w = G.wisps.terra; w.home.copy(this.drift).y += 1.25; w.obj.position.copy(w.home); w.obj.visible = true; if (!this.hey && p.distanceTo(this.drift) < 22 && !G.voyage.travel) { this.hey = 1; G.ui.call('Ember', 'Is that Terra? It\'s up to its neck!', 4); } }
    if (!this.on) return; if (this.sayT > 0 && (this.sayT -= dt) <= 0) G.ui.call('Ember', 'It\'s Lark! She\'s coming! Go, go, go!', 4);
    if (pl.hp <= 0) { this.end(); return; }
    G.slowMul = 0.8; this.lark.update(dt); const R = G.rime; // the wind comes from the south now, in gusts; anything standing between you and it helps
    const blow = this.t % 6.4 > 3.2, cover = (q, r) => q.z > p.z && q.z - p.z < 5.5 && Math.abs(q.x - p.x) < r + 0.6, calm = R.stones.some((s) => cover(s, 2.4)) || G.spells.pillars.some((s) => p.y < s.top - 0.5 && cover(s, s.r)), wind = blow && !calm; if (blow !== this.was) { this.was = blow; if (blow) { sfx('glide'); rumble(0.3, 0.2, 300); G.hintOnce('flame-wind', 'The wind is eating the flame. Get behind a stone, or raise one with Terra. A lit fire bowl feeds it.', 8); } }
    if (wind && !pl.frozen) { p.z -= PUSH * dt * (pl.grounded ? 1 : 1.3); } if (blow) for (let i = 0; i < 3; i++) if (Math.random() < dt * 60) spawn(v.set(p.x + (Math.random() - 0.5) * 34, p.y + Math.random() * 6, p.z + 16), { x: 0, y: 0, z: -34 }, { color: 0xe8f2ff, life: 1, size: 0.5, drag: 0 });
    const fed = R.bowls.some((b) => b.lit && Math.hypot(b.pos.x - p.x, b.pos.z - p.z) < 4.6); this.k = fed ? Math.min(1, this.k + dt * 0.9) : this.k - dt / LIFE * (wind ? GUST : 1); R.warmth = Math.max(R.warmth, 0.5 + this.k * 0.5);
    for (const b of R.bowls) if (b.lit && Math.hypot(b.pos.x - this.lark.a.pos.x, b.pos.z - this.lark.a.pos.z) < 7) { b.snuff(); b.life = 0; sfx('burn', 0.5); }
    if (this.lark.on && this.fire.lit && this.lark.t > 0.4 && this.lark.a.pos.z > this.fire.pos.z - 3) { this.fire.snuff(); sfx('burn', 0.6); } /* the fires go out as she passes */
    const s = 0.55 + this.k * 0.9; this.g.position.set(p.x + Math.sin(pl.yaw) * 0.5, p.y + 2.25, p.z + Math.cos(pl.yaw) * 0.5); this.fl.scale.set(2.6 * s, 3.6 * s * (0.9 + Math.sin(this.t * 17) * 0.12), 1); this.hot.scale.setScalar(1.1 * s); if (Math.random() < dt * 40 * s) spawn(this.g.position, { x: 0, y: 2.4, z: wind ? -9 : 0 }, { color: 0xffa040, life: 0.5, size: 0.4 }); if (this.k < 0.3 && !this.low) { this.low = 1; G.ui.call('Ember', 'It\'s going out! Find a bowl! I\'ll light it!', 3); } if (this.k > 0.7) this.low = 0;
    if (this.k <= 0) this.lost(0); else if (this.on && p.distanceTo(G.heartOf.rime.pos) < 3.4) this.give();
  }
}

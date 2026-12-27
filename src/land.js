// What every far country has (see lands.js): a saved state, people to talk to, four sun shards, a heart whose colour spreads when it opens, and
// the hooks the spells and the main loop call. A land sets `shardList` rows { k, name, open, at } and overrides what it needs.
import * as THREE from 'three';
import { P } from './world.js';
import { Actor } from './kin.js';
import { skin } from './beasts.js';
import { sfx } from './audio.js';

export class Land {
  constructor(G, id, o) {
    this.G = G; this.lv = id; this.t = 0; this.S = G.state[id] = { ...(G.state[id] || {}) }; this.said = {}; this.a = {}; this.names = o.names; this.title = o.title; this.R = o.R; this.speed = o.speed || 40; this.props = new THREE.Group(); this.props.userData.level = id; G.scene.add(this.props); this.wood = skin({ tex: 0, grain: 1.6 }); this.clay = skin({ tex: 1, grain: 1.3 });
    this.heart = { pos: P(id, ...o.heart), wave: this.S.open ? o.R : 0, awake: !!this.S.open };
  }
  shards(list) { const M = this.G.missions, st = this.G.state; for (const q of list) { const k = `${this.lv}-${q.k}`; M.extra(this.lv, q.k, q.name, q.open || (() => true)); if (st.solved?.['m-' + k] && !st.shards[k]) M.showShard(M.shards[k], q.at, true); } }
  people(spots) { this.spot = spots; for (const id in spots) { const a = this.a[id] = new Actor(id, spots[id], this.G.scene, this.lv); a.stand(); } }
  done(k) { return !!this.G.state.solved?.[`m-${this.lv}-${k}`]; }
  win(k, p) { if (this.done(k)) return; this.G.missions.win(this.lv, k, p); this.G.save(); }
  put(m, p, ry = 0) { m.position.copy(p); m.rotation.y = ry; this.props.add(m); return m; }
  lamp(pos, r, lit) { return { pos, top: pos.clone().setY(pos.y + 0.4), lit, grow: 1, r, get radius() { return this.lit ? this.r : 0; }, kindle() { this.lit = true; }, update() {}, beacon: { visible: false } }; }
  call(who, l, secs = 4.5) { this.G.ui.call(this.names[who]?.split(',')[0] || who, l, secs); }
  once(k, who, l, secs) { if (this.said[k]) return false; this.said[k] = 1; this.call(who, l, secs); return true; }
  pick(id, l) { const n = this.said['n' + id] = (this.said['n' + id] ?? -1) + 1; return l[n % l.length]; }
  at(who) { return this.a[who]?.pos; }
  named(who) { return this.names[who]; }
  talk(id) { const l = this.lines(id), act = l.find((q) => typeof q === 'function'); this.G.ui.say(this.names[id], l.filter((q) => q !== act), () => act?.()); }
  chat(p) { for (const id in this.a) if (this.a[id].model.visible && p.distanceTo(this.a[id].pos) < 3.2) return { html: `<span class="btn x">X</span> Talk to ${this.names[id].split(',')[0]}`, act: () => this.talk(id) }; return null; }
  interact(p) { return this.G.level === this.lv && !this.G.hang && !this.busy ? this.board?.(p) || this.chat(p) : null; }
  goals(level) { return level === this.lv ? { title: this.title, rows: this.G.missions.rows(this.lv) } : null; }
  wake() { this.S.open = 1; this.heart.awake = true; sfx('heart'); this.G.shake(0.3); this.G.save(); }
  // true while there is anything to do here; spreads the colour and moves the people
  tick(dt) {
    const G = this.G, q = G.player.pos; if (G.level !== this.lv && G.level !== 'road-' + this.lv) return false; this.t += dt; if (G.level === this.lv && !this.S.met) { this.S.met = 1; G.save(); }
    if (this.heart.awake && this.heart.wave < this.R) this.heart.wave = Math.min(this.R, this.heart.wave + dt * this.speed); for (const id in this.a) { const a = this.a[id]; if (a.move || Math.hypot(a.pos.x - q.x, a.pos.z - q.z) < 90) a.update(dt, G); } return true;
  }
  // thrown into the air as from a jump: everything you can do in the air is yours again
  static fling(pl, x, y, z) { pl.vel.set(x, y, z); pl.grounded = false; pl.standingOn = null; pl.launched = true; pl.jumpsUsed = 0; pl.airDodged = false; pl.airDodges = 0; pl.gustJumped = false; pl.pound = 0; pl.play('Jump_Start', 0.05, true, 1.5); pl.lockT = 0.18; }
  lights() { return []; } cast() { return false; } fireAt() { return false; } waterAt() { return false; } solidHit() { return false; } targets() {} gust() {} pound() {} smash() {}
}

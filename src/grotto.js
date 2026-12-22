// The Sunken Grotto: a dungeon on an islet east of Tidewell, built on the tide. A shaft of sea water runs up through the
// middle, and a driftwood raft floats on it.
//   The ground floor: the shaft's water follows the real tide, so at high tide the raft is already up at the first floor.
//     The conch by the shaft calls the tide up at once: gust it.
//   The first floor: a ring of ledges round the shaft, with gaps to jump. Three horns stand on it; gust all three within
//     a few seconds and the great tide fills the shaft to the top, raft and all.
//   The top: the garrison, and a chest with the Lodestone Pearl (motes come to you from much farther) and a sun shard.
// State key `grotto` ({ seen, done }).
import * as THREE from 'three';
import { groundAt, colliders, ISLANDS } from './world.js';
import { patchLit, makeWater } from './shaders.js';
import { burst, glowSprite, lightBeam } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Gloomling, Gloomshell, Gloomwing } from './entities.js';
import { placeNew } from './levels.js';

const FLOOR = [0, 12, 24], CALL_SECS = 20, SURGE_SECS = 24, HORN_WINDOW = 7, RAFT_R = 2.4, RING_R = 7.4;

// a line of stepping stones from an island's real edge to an islet (also used by other dungeons)
export function steppingStones(G, home, C, R, y0, lv, mat) {
  const dir = new THREE.Vector3(C.x - home.cx, 0, C.z - home.cz).normalize(); let reach = 0;
  for (let d = 20; d < home.R * (home.S || 1) + 4; d += 0.5) { const q = new THREE.Vector3(home.cx, 0, home.cz).addScaledVector(dir, d); if (groundAt(q.x, q.z, home.cy + 14) > home.cy - 2.5) reach = d; }
  const a = new THREE.Vector3(home.cx, 0, home.cz).addScaledVector(dir, reach - 1.5), b = C.clone().addScaledVector(dir, -R + 1.5); a.y = groundAt(a.x, a.z, home.cy + 14); if (!isFinite(a.y)) a.y = home.cy;
  const ns = Math.ceil(Math.hypot(b.x - a.x, b.z - a.z) / 2.9);
  for (let k = 1; k < ns; k++) { const p = a.clone().lerp(b, k / ns); p.y = a.y + (y0 - a.y) * k / ns + 0.2; const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.6, 1.2, 1.4, 7), mat)); m.position.copy(p).setY(p.y - 0.7); G.platforms.push({ x: p.x, z: p.z, r: 1.6, top: p.y, bottom: p.y - 0.4, solid: true }); }
  return { from: a, dir };
}

export class Grotto {
  constructor(G) {
    this.G = G; const s = G.scene; G.state.grotto = G.state.grotto || {};
    const I = ISLANDS.find((i) => i.id === 'tgrotto'), C = this.C = new THREE.Vector3(I.cx, 0, I.cz); C.y = groundAt(C.x, C.z, I.cy + 10); const y0 = this.y0 = C.y;
    const lv = (o) => { o.userData.level = 'tide'; s.add(o); return o; };
    const rock = patchLit(new THREE.MeshLambertMaterial({ color: 0x6a8a8a, flatShading: true })), shell = patchLit(new THREE.MeshLambertMaterial({ color: 0xf0d8c8, flatShading: true })), wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a6a4a, flatShading: true }));
    const { from, dir } = steppingStones(G, ISLANDS.find((i) => i.id === 'tide'), C, I.R, y0, lv, rock); this.from = from; this.dir = dir;
    const side = new THREE.Vector3(-dir.z, 0, dir.x);
    // the shaft: a well of water, and the raft on it
    this.water = lv(makeWater(RAFT_R + 0.6)); this.water.position.set(C.x, y0 - 0.6, C.z); this.wy = y0 - 0.6;
    const lip = lv(new THREE.Mesh(new THREE.TorusGeometry(RAFT_R + 0.7, 0.35, 6, 20).rotateX(Math.PI / 2), rock)); lip.position.set(C.x, y0 + 0.1, C.z);
    this.raft = lv(new THREE.Group()); for (let i = -2; i <= 2; i++) { const log = new THREE.Mesh(new THREE.CylinderGeometry(0.42, 0.42, RAFT_R * 2 * Math.sqrt(1 - (i / 2.6) ** 2), 7), wood); log.rotation.z = Math.PI / 2; log.position.z = i * 0.86; this.raft.add(log); }
    this.raft.position.set(C.x, this.wy + 0.1, C.z); this.raftP = { x: C.x, z: C.z, r: RAFT_R, top: this.wy + 0.5, bottom: this.wy + 0.1, solid: true, vy: 0 }; G.platforms.push(this.raftP);
    // the first floor: a ring of ledges with two gaps
    this.ledges = []; const N = 14; for (let k = 0; k < N; k++) { if (k === 4 || k === 10) continue; const an = k / N * 6.283, x = C.x + Math.cos(an) * RING_R, z = C.z + Math.sin(an) * RING_R, y = y0 + FLOOR[1];
      const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(2.1, 1.7, 1, 8), rock)); m.position.set(x, y - 0.5, z); m.receiveShadow = true; const pl = { x, z, r: 2.1, top: y, bottom: y - 0.4, solid: true }; G.platforms.push(pl); this.ledges.push(pl); }
    for (let k = 0; k < 6; k++) { const an = (k + 0.5) / 6 * 6.283, x = C.x + Math.cos(an) * (RING_R + 2.6), z = C.z + Math.sin(an) * (RING_R + 2.6), col = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.7, 1, FLOOR[2] + 2, 6), rock)); col.position.set(x, y0 + FLOOR[2] / 2, z); colliders.push({ x, z, r: 0.9, top: y0 + FLOOR[2] + 1 }); }
    // the top floor, out over the shaft's far side
    const T = this.topAt = C.clone().addScaledVector(dir, 7.6); T.y = y0 + FLOOR[2]; { const g = lv(new THREE.Group()); g.position.copy(T); const disc = new THREE.Mesh(new THREE.CylinderGeometry(6, 5.2, 1.2, 20), rock); disc.position.y = -0.6; disc.castShadow = disc.receiveShadow = true; g.add(disc);
      const rim = new THREE.Mesh(new THREE.TorusGeometry(6, 0.22, 5, 28), shell); rim.rotation.x = Math.PI / 2; g.add(rim); G.platforms.push({ x: T.x, z: T.z, r: 6, top: T.y, bottom: T.y - 0.4, solid: true }); }
    const beam = lightBeam(0x8af0ff, 30, 1.2); beam.position.copy(T); beam.userData.level = 'tide'; s.add(beam);
    // the conch on the ground, and three horns on the ring
    const horn = (p, big) => { const g = lv(new THREE.Group()); g.position.copy(p); const c = new THREE.Mesh(new THREE.ConeGeometry(big ? 0.9 : 0.6, big ? 2.4 : 1.8, 9, 1, true), shell); c.material = shell; c.rotation.x = Math.PI / 2; c.position.y = 1.2; g.add(c);
      const st = new THREE.Mesh(new THREE.CylinderGeometry(0.2, 0.3, 1.2, 6), rock); st.position.y = 0.4; g.add(st); const gl = glowSprite(0x8af0ff, 0.01, 0.8); gl.position.y = 1.4; g.add(gl); g.rotation.y = Math.atan2(C.x - p.x, C.z - p.z); colliders.push({ x: p.x, z: p.z, r: 0.6, top: p.y + 2, bottom: p.y - 1 }); return { p, g, gl, t: -99 }; };
    this.conch = horn(C.clone().addScaledVector(dir, -4.6).addScaledVector(side, 2.6).setY(y0), true);
    this.horns = [1, 6, 12].map((k) => { const an = k / N * 6.283; return horn(new THREE.Vector3(C.x + Math.cos(an) * (RING_R + 0.9), y0 + FLOOR[1], C.z + Math.sin(an) * (RING_R + 0.9)), false); });
    // the chest
    const yc = T.y; this.chest = lv(new THREE.Group()); this.chest.position.copy(T).addScaledVector(dir, 1.5);
    { const cw = patchLit(new THREE.MeshLambertMaterial({ color: 0x3a5a5a, flatShading: true })), pearl = new THREE.MeshLambertMaterial({ color: 0xf4e4ff, emissive: 0x2a1a3a });
      const box = new THREE.Mesh(new THREE.BoxGeometry(1.8, 1, 1.2), cw); box.position.y = 0.5; this.chest.add(box); this.lid = new THREE.Group(); this.lid.position.set(0, 1, -0.6); this.chest.add(this.lid);
      const lid = new THREE.Mesh(new THREE.BoxGeometry(1.8, 0.4, 1.2), cw); lid.position.set(0, 0.2, 0.6); this.lid.add(lid); const band = new THREE.Mesh(new THREE.BoxGeometry(1.86, 0.12, 1.26), pearl); band.position.set(0, 0.42, 0.6); this.lid.add(band);
      this.glow = glowSprite(0xf4e4ff, 0.01, 0.8); this.glow.position.y = 1.4; this.chest.add(this.glow); const cp = this.chest.position; colliders.push({ x: cp.x, z: cp.z, r: 1.1, top: yc + 1.2, bottom: yc - 1 }); }
    this.call = 0; this.surge = 0; this.guards = []; this.t = 0;
    G.missions.extra('tide', 'grotto', 'Raise the Sunken Grotto', () => !!G.state.grotto.seen);
  }
  restore() { if (this.G.state.grotto.done) this.openChest(true); }
  openChest(quiet) { const G = this.G; G.state.grotto.done = 1; this.lid.rotation.x = -1.8; G.applyUpgrades?.(); if (quiet) return; sfx('fanfare'); rumble(1, 1, 600);
    burst(this.chest.position.clone().setY(this.chest.position.y + 1.5), { n: 120, color: 0xf4e4ff, speed: 9, life: 1.4, size: 0.6, up: 4 });
    G.celebrate?.('from the grotto chest', 'The Lodestone Pearl', 'Motes come to you from much farther away');
    setTimeout(() => G.missions.win('tide', 'grotto', this.chest.position.clone().add(new THREE.Vector3(0, 0, 2.5))), 10); G.save(); }
  spawnGuards() { const G = this.G, T = this.topAt, s = G.scene; if (this.guards.length) return;
    const mk = (Cls, an, r, up = 0) => { const p = new THREE.Vector3(T.x + Math.cos(an) * r, T.y + up, T.z + Math.sin(an) * r); const g = new Cls(p, s, 'tide'); g.obj.userData.level = 'tide'; placeNew(g.obj); g.fearless = true; G.gloomlings.push(g); return g; };
    this.guards = [mk(Gloomshell, 0.4, 3.5), mk(Gloomshell, 3.3, 3.5), mk(Gloomling, 1.8, 4), mk(Gloomling, 4.9, 4), mk(Gloomwing, 1, 5, 3), mk(Gloomwing, 4.2, 5, 3)];
    G.ui.banner('the top of the grotto', 'The drowned garrison', 'Clear them all'); sfx('thunder'); }
  blow(h) { const G = this.G; h.t = this.t; sfx('chime'); burst(h.p.clone().setY(h.p.y + 1.5), { n: 30, color: 0x8af0ff, speed: 4, life: 0.8, size: 0.5, up: 2 }); rumble(0.4, 0.3, 200);
    if (h === this.conch) { this.call = CALL_SECS; G.hintOnce('grotto-call', 'The conch calls the tide. Get on the raft before the water comes up the shaft!', 7); return; }
    const n = this.horns.filter((q) => this.t - q.t < HORN_WINDOW).length; if (n < 3) { G.ui.hint(`Horn ${n} of 3. Sound them all quickly.`, 3); return; }
    this.surge = SURGE_SECS; for (const q of this.horns) q.t = -99; sfx('splash'); sfx('thunder'); G.ui.banner('the horns answer', 'The great tide', 'The shaft floods to the top'); }
  gust(pl, f) { if (this.G.level !== 'tide') return; for (const h of [this.conch, ...this.horns]) { const dx = h.p.x - pl.pos.x, dz = h.p.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 10 && Math.abs(h.p.y - pl.pos.y) < 3.5 && (d < 2.5 || (dx * f.x + dz * f.z) / d > 0.6)) this.blow(h); } }
  fireAt() { return false; } waterAt() { return false; } solidHit() { return false; }
  targets(consider, wantFire, wantWater) { const G = this.G; if (G.level !== 'tide' || wantFire || wantWater) return; const p = G.player.pos; for (const h of [this.conch, ...this.horns]) if (Math.abs(h.p.y - p.y) < 3.5 && h.p.distanceTo(p) < 10) consider(h.p.clone().setY(h.p.y + 1.2), 0.3); }
  interact(pl) { const G = this.G; if (G.level !== 'tide' || G.state.grotto.done) return null; const c = this.chest.position; if (Math.hypot(pl.x - c.x, pl.z - c.z) > 2.6 || Math.abs(pl.y - c.y) > 2) return null;
    if (this.guards.some((g) => !g.dead)) return { html: 'The chest is sealed while the garrison stands', act: () => {} }; return { html: '<span class="btn x">X</span> Open the chest', act: () => this.openChest() }; }
  update(dt) {
    const G = this.G; if (G.level !== 'tide') return; this.t += dt; const p = G.player.pos, S = G.state.grotto, y0 = this.y0, near = Math.hypot(p.x - this.C.x, p.z - this.C.z) < 13;
    if (!S.seen && near && p.y > y0 - 1) { S.seen = 1; G.ui.banner('east of Tidewell', 'The Sunken Grotto', 'Call the tide up the shaft'); G.hintOnce('grotto-in', 'The shaft rises with the tide. Gust the conch to call it now.', 9); G.save(); }
    // the shaft's water: the real tide, the conch's call, or the great tide
    if (this.call > 0) this.call -= dt; if (this.surge > 0) { this.surge -= dt; if (this.surge <= 0) sfx('splash'); }
    const k = G.tide ? G.tide.tideK(G.time) : 0, want = this.surge > 0 ? y0 + FLOOR[2] - 0.1 : this.call > 0 && this.call < CALL_SECS - 3 ? y0 + FLOOR[1] + 0.4 : y0 - 0.6 + k * (FLOOR[1] + 1);
    const step = Math.sign(want - this.wy) * Math.min(Math.abs(want - this.wy), dt * (want > this.wy ? 2.6 : 2.2)); this.wy += step;
    this.water.position.y = this.wy; this.raft.position.y = this.wy + 0.1 + Math.sin(this.t * 1.7) * 0.05; this.raftP.top = this.wy + 0.5; this.raftP.bottom = this.wy + 0.1; this.raftP.vy = step / Math.max(dt, 1e-4);
    for (const h of [this.conch, ...this.horns]) h.gl.scale.setScalar(h === this.conch ? (this.call > 0 ? 3 : 0.01) : (this.t - h.t < HORN_WINDOW || this.surge > 0 ? 3 : 0.01));
    if (!S.done && Math.hypot(p.x - this.topAt.x, p.z - this.topAt.z) < 6.5 && p.y > this.topAt.y - 1) { this.spawnGuards(); if (this.guards.length && this.guards.every((g) => g.dead) && !this.cleared) { this.cleared = true; sfx('chime'); G.ui.banner('the garrison falls', 'The chest opens to you', ''); } }
    if (p.y < this.topAt.y - 6 && this.guards.length && !S.done && this.guards.some((g) => !g.dead)) { for (const g of this.guards) { g.dead = true; g.obj.visible = false; } this.guards = []; }
    this.glow.scale.setScalar(!S.done && this.cleared ? 4 + Math.sin(this.t * 3) * 0.5 : 0.01);
  }
}

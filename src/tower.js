// The Clocktower: a dungeon on an islet east of Clockroot, all wind and clockwork. Every machine runs only while its gear
// spins (a gust spins one for a while), so each floor is a little race.
//   The bridge: a gear at Clockroot's east edge folds out a bridge of brass slabs, one after another, for as long as it spins.
//   Floor 0 to 1: a lift by the wall rises a moment after its gear starts.
//   Floor 1 to 2: five pistons pump up and down in a rolling wave while their gear spins; ride them up through the floor.
//   Floor 2 to 3: cog steps fold out of the wall in a spiral while their gear spins, and fold away from the bottom when it stops.
//   The crown: the garrison and a chest with the Wayfarer's Compass: the map marks every sun shard you have not found on an
//   isle you know. And a sun shard. State key `tower` ({ seen, done }).
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS, CLOCK } from './world.js';
import { patchLit } from './shaders.js';
import { burst, glowSprite, lightBeam } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Gloomling, Gloomshell, Gloomwing } from './entities.js';
import { placeNew } from './levels.js';
import { gearMesh } from './clock.js';

const FLOOR = [0, 12, 24, 36], SPIN = [14, 10, 11, 12]; // the bridge, the lift, the pistons, the cog steps
const v3 = new THREE.Vector3();

export class Tower {
  constructor(G) {
    this.G = G; const s = G.scene; G.state.tower = G.state.tower || {};
    const I = ISLANDS.find((i) => i.id === 'ctower'), C = this.C = new THREE.Vector3(I.cx, 0, I.cz); C.y = groundAt(C.x, C.z, I.cy + 10); const y0 = this.y0 = C.y;
    const lv = (o) => { o.userData.level = 'clock'; s.add(o); return o; };
    const stone = patchLit(new THREE.MeshLambertMaterial({ color: 0x9a8a72, flatShading: true })), brass = patchLit(new THREE.MeshLambertMaterial({ color: 0xc8a050, emissive: 0x2a1a06, flatShading: true }));
    this.brass = brass;
    // ----- floors and pillars -----
    this.floors = [1, 2, 3].map((k) => { const y = y0 + FLOOR[k], r = k === 3 ? 10.5 : 9.5, g = lv(new THREE.Group()); g.position.set(C.x, y, C.z);
      const disc = new THREE.Mesh(new THREE.CylinderGeometry(r, r * 0.88, 1.2, 24), stone); disc.position.y = -0.6; disc.castShadow = true; disc.receiveShadow = true; g.add(disc);
      const rim = new THREE.Mesh(new THREE.TorusGeometry(r, 0.2, 5, 32), brass); rim.rotation.x = Math.PI / 2; g.add(rim);
      const plat = { x: C.x, z: C.z, r, top: y, bottom: y - 0.4, solid: true }; G.platforms.push(plat); return { y, r, plat }; });
    for (let k = 0; k < 4; k++) { const a = k / 4 * 6.283 + 0.785, x = C.x + Math.cos(a) * 9.8, z = C.z + Math.sin(a) * 9.8, col = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.7, 0.9, FLOOR[3] + 2, 8), stone)); col.position.set(x, y0 + (FLOOR[3] + 2) / 2 - 1, z); colliders.push({ x, z, r: 0.9, top: y0 + FLOOR[3] + 1 }); }
    // a great clock face on the crown, facing Clockroot
    { const face = lv(new THREE.Mesh(new THREE.CylinderGeometry(4, 4, 0.4, 32), new THREE.MeshLambertMaterial({ color: 0xf0e6c8, emissive: 0x3a3020 }))); face.rotation.z = Math.PI / 2; face.position.set(C.x - 10.6, y0 + FLOOR[3] + 5, C.z);
      this.hand = lv(new THREE.Mesh(new THREE.BoxGeometry(0.3, 3.2, 0.3), new THREE.MeshLambertMaterial({ color: 0x2a2018 }))); this.hand.position.set(C.x - 10.85, y0 + FLOOR[3] + 5, C.z); this.hand.geometry.translate(0, 1.4, 0); }
    const beam = lightBeam(0xffd890, 30, 1.2); beam.position.set(C.x, y0 + FLOOR[3], C.z); beam.userData.level = 'clock'; s.add(beam);
    // ----- gears: a gust spins one for a while -----
    const mkGear = (pos, i) => { const g = lv(new THREE.Group()); g.position.copy(pos); const post = new THREE.Mesh(new THREE.CylinderGeometry(0.3, 0.4, 2.7, 6), stone); post.position.y = 1.35; g.add(post);
      const w = gearMesh(1.4, 12, 0.5, brass); w.position.y = 2.7; g.add(w); colliders.push({ x: pos.x, z: pos.z, r: 0.6, top: pos.y + 4 }); return { i, pos, g, w, spin: 0 }; };
    // the bridge from Clockroot's east edge
    const isl = ISLANDS.find((i) => i.id === 'clock'), dir = new THREE.Vector3(C.x - isl.cx, 0, C.z - isl.cz).normalize();
    const a = new THREE.Vector3(isl.cx, 0, isl.cz).addScaledVector(dir, isl.R * isl.S - 3); a.y = groundAt(a.x, a.z, isl.cy + 12); const b = C.clone().addScaledVector(dir, -I.R + 2); b.y = groundAt(b.x, b.z, I.cy + 10);
    const len = Math.hypot(b.x - a.x, b.z - a.z), n = Math.ceil(len / 2.6); this.slabs = [];
    for (let i = 1; i < n; i++) { const p = a.clone().lerp(b, i / n); const m = lv(new THREE.Mesh(new THREE.BoxGeometry(2.4, 0.35, 2.5), brass)); m.position.copy(p).setY(p.y - 0.18); m.rotation.y = Math.atan2(dir.x, dir.z); m.visible = false; this.slabs.push({ p, m, plat: { x: p.x, z: p.z, r: 1.4, top: p.y, bottom: p.y - 0.4, solid: true }, on: false }); }
    this.gears = [mkGear(a.clone().add(new THREE.Vector3(-dir.z * 3, 0, dir.x * 3)), 0)];
    this.bridgeAt = a;
    // floor 0: the lift by the wall
    const lp = C.clone().add(new THREE.Vector3(0, 0, 6.2)); this.lift = { p: { x: lp.x, z: lp.z, r: 1.9, top: y0 + 0.4, bottom: y0, solid: true }, low: y0 + 0.4, high: y0 + FLOOR[1] + 0.05, t: 0 };
    this.liftM = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.9, 1.9, 0.5, 16), brass)); G.platforms.push(this.lift.p);
    this.gears.push(mkGear(C.clone().add(new THREE.Vector3(3.6, 0, 4.2)), 1));
    // floor 1: the pistons, a rolling wave up to floor 2
    this.pistons = [0, 1, 2, 3, 4].map((k) => { const ang = -0.5 - k * 0.68, p = new THREE.Vector3(C.x + Math.cos(ang) * 6.2, y0 + FLOOR[1], C.z + Math.sin(ang) * 6.2); const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.25, 1.25, 1, 10), brass)); m.geometry.translate(0, -0.5, 0);
      return { k, p, m, top: p.y, base: 0.6 + k * 2.2, plat: { x: p.x, z: p.z, r: 1.25, top: p.y, bottom: p.y - 0.4, solid: true } }; });
    for (const q of this.pistons) G.platforms.push(q.plat);
    this.gears.push(mkGear(new THREE.Vector3(C.x - 5, y0 + FLOOR[1], C.z + 3.5), 2));
    // floor 2: the cog steps, a spiral round the wall
    this.cogs = []; for (let k = 0; k < 9; k++) { const ang = 1.2 + k * 0.62, p = new THREE.Vector3(C.x + Math.cos(ang) * 7.4, y0 + FLOOR[2] + 1.3 * (k + 1), C.z + Math.sin(ang) * 7.4);
      const m = lv(gearMesh(1.3, 10, 0.4, brass)); m.rotation.x = Math.PI / 2; m.position.copy(p).setY(p.y - 0.2); m.scale.setScalar(0.01); this.cogs.push({ p, m, plat: { x: p.x, z: p.z, r: 1.3, top: p.y, bottom: p.y - 0.4, solid: true }, k: 0, on: false }); }
    this.gears.push(mkGear(new THREE.Vector3(C.x + 3, y0 + FLOOR[2], C.z - 4), 3));
    // the crown: the chest
    const yc = y0 + FLOOR[3]; this.chest = lv(new THREE.Group()); this.chest.position.set(C.x + 2, yc, C.z);
    { const wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x5a3a22, flatShading: true })), gold = new THREE.MeshLambertMaterial({ color: 0xe8b84a, emissive: 0x3a2a08 });
      const box = new THREE.Mesh(new THREE.BoxGeometry(1.8, 1, 1.2), wood); box.position.y = 0.5; this.chest.add(box); this.lid = new THREE.Group(); this.lid.position.set(0, 1, -0.6); this.chest.add(this.lid);
      const lid = new THREE.Mesh(new THREE.BoxGeometry(1.8, 0.4, 1.2), wood); lid.position.set(0, 0.2, 0.6); this.lid.add(lid); const band = new THREE.Mesh(new THREE.BoxGeometry(1.86, 0.12, 1.26), gold); band.position.set(0, 0.42, 0.6); this.lid.add(band);
      this.glow = glowSprite(0xffe08a, 0.01, 0.8); this.glow.position.y = 1.4; this.chest.add(this.glow); colliders.push({ x: C.x + 2, z: C.z, r: 1.1, top: yc + 1.2, bottom: yc - 1 }); }
    this.guards = []; this.t = 0;
    G.missions.extra('clock', 'tower', 'Climb the Clocktower', () => !!G.state.tower.seen);
  }
  restore() { if (this.G.state.tower.done) this.openChest(true); }
  openChest(quiet) { const G = this.G; G.state.tower.done = 1; this.lid.rotation.x = -1.8; if (quiet) return; sfx('fanfare'); rumble(1, 1, 600);
    burst(this.chest.position.clone().setY(this.chest.position.y + 1.5), { n: 120, color: 0xffe08a, speed: 9, life: 1.4, size: 0.6, up: 4 });
    G.celebrate?.('from the chest', "The Wayfarer's Compass", 'Your map now marks every chief, and everybody who could use a hand');
    setTimeout(() => G.missions.win('clock', 'tower', this.chest.position.clone().add(new THREE.Vector3(0, 0, 2.5))), 10); G.save(); }
  spawnGuards() { const G = this.G, yc = this.y0 + FLOOR[3], s = G.scene; if (this.guards.length) return;
    const mk = (Cls, a, r, up = 0) => { const p = new THREE.Vector3(this.C.x + Math.cos(a) * r, yc + up, this.C.z + Math.sin(a) * r); const g = new Cls(p, s, 'clock'); g.obj.userData.level = 'clock'; placeNew(g.obj); g.fearless = true; G.gloomlings.push(g); return g; };
    this.guards = [mk(Gloomshell, 0.5, 6), mk(Gloomshell, 3.4, 6), mk(Gloomling, 2, 7), mk(Gloomling, 5, 6.5), mk(Gloomwing, 1.2, 7, 3), mk(Gloomwing, 4.4, 7, 3)];
    G.ui.banner('the top of the tower', 'The clockwork garrison', 'Clear them all'); sfx('thunder'); }
  fireAt() { return false; } waterAt() { return false; } solidHit() { return false; }
  gust(pl, f) { if (this.G.level !== 'clock') return;
    for (const g of this.gears) { const dx = g.pos.x - pl.pos.x, dz = g.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 12 && Math.abs(g.pos.y - pl.pos.y) < 6 && (d < 2.5 || (dx * f.x + dz * f.z) / d > 0.45)) { if (g.spin < 0.2) burst(g.pos.clone().setY(g.pos.y + 2.7), { n: 20, color: 0xffd890, speed: 4, life: 0.6, size: 0.4 }); g.spin = SPIN[g.i]; sfx('windmill');
      this.G.hintOnce('tower-gear' + g.i, ['The bridge folds out while its gear turns. Run!', 'The lift rises a moment after its gear starts.', 'The pistons pump while their gear turns. Ride the wave up.', 'The cog steps fold out of the wall while their gear turns, and fold away from the bottom when it stops.'][g.i], 8); } } }
  targets(consider, wantFire, wantWater) { const G = this.G; if (G.level !== 'clock' || wantFire || wantWater) return; const p = G.player.pos; for (const g of this.gears) if (g.spin <= 0 && Math.abs(g.pos.y - p.y) < 6) consider(g.pos.clone().setY(g.pos.y + 2.7), 0.3); }
  interact(pl) { const G = this.G; if (G.level !== 'clock' || G.state.tower.done) return null; const c = this.chest.position; if (Math.hypot(pl.x - c.x, pl.z - c.z) > 2.6 || Math.abs(pl.y - c.y) > 2) return null;
    if (this.guards.some((g) => !g.dead)) return { html: 'The chest is locked while the garrison stands', act: () => {} }; return { html: '<span class="btn x">X</span> Open the chest', act: () => this.openChest() }; }
  setOn(x, on) { if (x.on === on) return; x.on = on; const i = this.G.platforms.indexOf(x.plat); if (on && i < 0) this.G.platforms.push(x.plat); if (!on && i >= 0) this.G.platforms.splice(i, 1); }
  update(dt) {
    const G = this.G; if (G.level !== 'clock') return; this.t += dt; const pl = G.player, p = pl.pos, T = G.state.tower, y0 = this.y0;
    for (const g of this.gears) { if (g.spin > 0) { g.spin -= dt; g.w.rotation.y += dt * 3; } }
    this.hand.rotation.x = -this.t * 0.4;
    // the bridge: slabs fold out one by one from the near end while the gear spins, and fold away from the near end after
    { const g = this.gears[0], k = g.spin > 0 ? Math.min(this.slabs.length, Math.floor((SPIN[0] - g.spin) / 0.12)) : 0;
      this.slabs.forEach((sl, i) => { const on = g.spin > 0 ? i < k : false; this.setOn(sl, on); sl.m.visible = on; }); }
    // the lift
    { const L = this.lift, g = this.gears[1], up = g.spin > 0 && g.spin < SPIN[1] - 1.2, want = up ? L.high : L.low, before = L.p.top; L.p.top += Math.sign(want - L.p.top) * Math.min(Math.abs(want - L.p.top), 3.2 * dt); L.p.bottom = L.p.top - 0.5; L.p.vy = (L.p.top - before) / Math.max(dt, 1e-3); this.liftM.position.set(L.p.x, L.p.top - 0.25, L.p.z); }
    // the pistons: a rolling wave while spinning, flat on the floor when not
    { const g = this.gears[2]; for (const q of this.pistons) { const want = g.spin > 0 ? q.p.y + q.base + 1.6 * (0.5 + 0.5 * Math.sin(this.t * 1.7 - q.k * 0.35)) : q.p.y + 0.3, before = q.plat.top; q.plat.top += (want - q.plat.top) * Math.min(1, dt * 4); q.plat.bottom = q.plat.top - 0.4; q.plat.vy = (q.plat.top - before) / Math.max(dt, 1e-3); q.m.position.set(q.p.x, q.plat.top, q.p.z); q.m.scale.y = Math.max(0.3, q.plat.top - q.p.y); } }
    // the cog steps: unfold upward while spinning, fold away from the bottom after
    { const g = this.gears[3], n = this.cogs.length; this.cogs.forEach((c, i) => { const on = g.spin > 0 ? (SPIN[3] - g.spin) > i * 0.18 : false; c.k += ((on ? 1 : 0) - c.k) * Math.min(1, dt * 8); c.m.scale.setScalar(Math.max(0.01, c.k)); if (on) c.m.rotation.z += dt * 2; this.setOn(c, on && c.k > 0.6); }); }
    // the crown
    const near = Math.hypot(p.x - this.C.x, p.z - this.C.z) < 12;
    if (!T.seen && near && p.y > y0 - 1) { T.seen = 1; G.ui.banner('east of Clockroot', 'The Clocktower', 'Every machine runs only while its gear turns'); G.save(); }
    if (!T.done && near && p.y > y0 + FLOOR[3] - 1) { this.spawnGuards(); if (this.guards.length && this.guards.every((g) => g.dead) && !this.cleared) { this.cleared = true; sfx('chime'); G.ui.banner('the garrison falls', 'The chest unlocks', ''); } }
    if (p.y < y0 + FLOOR[3] - 6 && this.guards.length && !T.done && this.guards.some((g) => !g.dead)) { for (const g of this.guards) { g.dead = true; g.obj.visible = false; } this.guards = []; }
    this.glow.scale.setScalar(!T.done && this.cleared ? 4 + Math.sin(this.t * 3) * 0.5 : 0.01);
  }
}

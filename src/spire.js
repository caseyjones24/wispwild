// The Windward Spire: a tower of floating floors in the sky west of Galecrest, a dungeon in the Zelda sense. Only Loft can
// reach it. Each floor is one element's puzzle and opens the way up:
//   Floor 1 (the islet): three torches burning at once light the great brazier, and its hot air carries you up.
//   Floor 2: five saplings in a rising spiral; water makes each one shoot up for a while. Climb them.
//   Floor 3: three pinwheels turning at once raise a stair of stones.
//   The crown: the gloom's last garrison. Clear it and the chest opens: the Wayfarer's Cloak (you sink slower and glide
//   faster, everywhere) and a sun shard.
// State key `spire` ({ f1, f2, f3, done }).
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS, SPIRE } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite, lightBeam } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Charge, ChargeGroup, Sapling } from './quests.js';
import { Gloomshell, Gloomwing, Gloomling } from './entities.js';
import { placeNew } from './levels.js';

const v3 = new THREE.Vector3(), FLOOR = [0, 14, 27.5, 41];

export class Spire {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.spire = st.spire || {}; const S = st.spire;
    const C = this.C = P('spire', 0, 0); const y0 = this.y0 = C.y;
    const lv = (o) => { o.userData.level = 'spire'; s.add(o); return o; };
    const stone = patchLit(new THREE.MeshLambertMaterial({ color: 0xb8b4c8, flatShading: true })), trim = patchLit(new THREE.MeshLambertMaterial({ color: 0x6a7aa8, flatShading: true }));
    // ----- the floors: wide stone discs, a column through the middle -----
    this.floors = [1, 2, 3].map((k) => { const y = y0 + FLOOR[k], r = k === 3 ? 11 : 9.5, g = lv(new THREE.Group()); g.position.set(C.x, y, C.z);
      const disc = new THREE.Mesh(new THREE.CylinderGeometry(r, r * 0.85, 1.2, 24), stone); disc.position.y = -0.6; disc.receiveShadow = true; disc.castShadow = true; g.add(disc);
      const rim = new THREE.Mesh(new THREE.TorusGeometry(r, 0.18, 5, 32), trim); rim.rotation.x = Math.PI / 2; g.add(rim);
      const plat = { x: C.x, z: C.z, r, top: y, bottom: y - 0.4, solid: true }; G.platforms.push(plat); return { k, y, r, g, plat }; });
    // the old column: a thin spine you see from afar
    { const col = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.9, 1.3, FLOOR[3] + 6, 8), trim)); col.position.set(C.x + 6.5, y0 + (FLOOR[3] + 6) / 2 - 3, C.z - 6.5); colliders.push({ x: col.position.x, z: col.position.z, r: 1.2, top: y0 + FLOOR[3] + 3 }); }
    // ----- floor 1: three torches, the great brazier, a column of hot air -----
    const ring = (n, r, y, a0 = 0) => Array.from({ length: n }, (_, i) => { const a = a0 + i / n * 6.283; return new THREE.Vector3(C.x + Math.cos(a) * r, y, C.z + Math.sin(a) * r); });
    this.torches = ring(3, 7, 0, 0.5).map((p) => { p.y = groundAt(p.x, p.z, y0 + 5); const c = new Charge('fire', p, 14, s); c.obj.userData.level = 'spire'; return c; });
    this.g1 = new ChargeGroup('spire1', this.torches, (G2, quiet) => this.open(1, quiet));
    { const b = lv(new THREE.Group()); b.position.set(C.x, groundAt(C.x, C.z, y0 + 5), C.z); const bowl = new THREE.Mesh(new THREE.CylinderGeometry(1.6, 0.9, 1, 10), trim); bowl.position.y = 0.5; b.add(bowl);
      this.flame = glowSprite(0xffa040, 0.01, 1); this.flame.position.y = 2; b.add(this.flame); this.brazier = b; colliders.push({ x: C.x, z: C.z, r: 1.4, top: b.position.y + 1 }); }
    // ----- floor 2: five saplings spiralling up toward floor 3 -----
    const y2 = y0 + FLOOR[1], hs = [2.4, 4.8, 7.2, 9.6, 12];
    this.saplings = hs.map((h, i) => { const a = -1.2 + i * 0.75, p = new THREE.Vector3(C.x + Math.cos(a) * 6.2, y2 - 0 + 0, C.z + Math.sin(a) * 6.2); p.y = y2; const sp = new Sapling(p, h + 0.6, s, G); sp.plat.bottom = sp.plat.top - 0.4; sp.obj.userData.level = 'spire'; return sp; });
    // the gap in floor 3 above the last sapling is where you come up: floor 3 is jump-through from below
    // ----- floor 3: three pinwheels; a stair of stones up to the crown -----
    this.wheels = ring(3, 6.5, y0 + FLOOR[2], 2.2).map((p) => { const c = new Charge('wind', p, 6, s); c.obj.userData.level = 'spire'; return c; });
    this.g3 = new ChargeGroup('spire3', this.wheels, (G2, quiet) => this.open(3, quiet));
    this.steps = Array.from({ length: 6 }, (_, i) => { const a = 3.4 + i * 0.5, p = new THREE.Vector3(C.x + Math.cos(a) * 8.3, y0 + FLOOR[2] + 2.2 * (i + 1), C.z + Math.sin(a) * 8.3);
      const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.4, 1.2, 0.6, 9), stone)); m.position.copy(p).setY(p.y - 0.3); m.visible = false; return { p, m, plat: { x: p.x, z: p.z, r: 1.4, top: p.y, bottom: p.y - 0.4, solid: true } }; });
    // ----- the crown: the chest and its guards -----
    const yc = y0 + FLOOR[3]; this.chest = lv(new THREE.Group()); this.chest.position.set(C.x, yc, C.z);
    { const wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x7a4a2a, flatShading: true })), gold = new THREE.MeshLambertMaterial({ color: 0xe8b84a, emissive: 0x3a2a08 });
      const box = new THREE.Mesh(new THREE.BoxGeometry(1.8, 1, 1.2), wood); box.position.y = 0.5; this.chest.add(box); this.lid = new THREE.Group(); this.lid.position.set(0, 1, -0.6); this.chest.add(this.lid);
      const lid = new THREE.Mesh(new THREE.BoxGeometry(1.8, 0.4, 1.2), wood); lid.position.set(0, 0.2, 0.6); this.lid.add(lid); const band = new THREE.Mesh(new THREE.BoxGeometry(1.86, 0.12, 1.26), gold); band.position.set(0, 0.42, 0.6); this.lid.add(band);
      this.chestGlow = glowSprite(0xffe08a, 0.01, 0.8); this.chestGlow.position.y = 1.4; this.chest.add(this.chestGlow); colliders.push({ x: C.x, z: C.z, r: 1.1, top: yc + 1.2, bottom: yc - 1 }); }
    this.guards = []; this.t = 0; this.beam = lightBeam(0xbfe0ff, 70, 1.4); if (this.beam) { this.beam.position.set(C.x, y0, C.z); this.beam.userData.global = true; s.add(this.beam); } // seen from afar, so Loft has somewhere to go
    G.missions.extra('gale', 'spire', 'Climb the Windward Spire', () => !!G.state.spire?.seen);
  }
  restore() { const S = this.G.state.spire; if (S.f1) this.g1.solve(this.G, true); if (S.f3) this.g3.solve(this.G, true); if (S.done) this.openChest(true); }
  open(k, quiet) { const G = this.G, S = G.state.spire; S['f' + k] = 1;
    if (k === 1) { this.flame.scale.set(4, 6, 1); if (!quiet) { sfx('brazier'); rumble(0.6, 0.5, 300); G.ui.banner('the great brazier', 'burns again', 'Ride its hot air up'); } }
    if (k === 3) { for (const st of this.steps) { st.m.visible = true; if (!G.platforms.includes(st.plat)) G.platforms.push(st.plat); } if (!quiet) { sfx('terra'); G.shake(0.4); G.ui.banner('a stair of stones', 'rises', 'Up to the crown'); } }
    if (!quiet) G.save(); }
  spawnGuards() { const G = this.G, yc = this.y0 + FLOOR[3], s = G.scene; if (this.guards.length) return;
    const mk = (Cls, a, r, up = 0) => { const p = new THREE.Vector3(this.C.x + Math.cos(a) * r, yc + up, this.C.z + Math.sin(a) * r); const g = new Cls(p, s, 'spire'); g.obj.userData.level = 'spire'; placeNew(g.obj); g.fearless = true; G.gloomlings.push(g); return g; };
    this.guards = [mk(Gloomshell, 0.3, 6), mk(Gloomshell, 2.4, 6), mk(Gloomling, 4.2, 7), mk(Gloomling, 5.3, 6), mk(Gloomwing, 1.4, 7, 3), mk(Gloomwing, 3.6, 7, 3)];
    G.ui.banner('the crown of the spire', 'The last garrison', 'Clear them all'); sfx('thunder'); }
  openChest(quiet) { const G = this.G, S = G.state.spire; S.done = 1; this.lid.rotation.x = -1.8; this.chestGlow.scale.setScalar(quiet ? 0.01 : 5); G.glideMul = 0.6; G.glideSpeedMul = 1.2;
    if (quiet) return; sfx('fanfare'); rumble(1, 1, 600); burst(this.chest.position.clone().setY(this.chest.position.y + 1.5), { n: 120, color: 0xffe08a, speed: 9, life: 1.4, size: 0.6, up: 4 });
    G.celebrate?.('from the chest', "The Wayfarer's Cloak", 'You sink slower and glide faster, everywhere');
    setTimeout(() => G.missions.win('gale', 'spire', this.chest.position.clone().add(new THREE.Vector3(0, 0, 2.5))), 10); G.save(); }
  // ----- hooks -----
  fireAt(pos, r) { if (this.G.level !== 'spire') return false; let hit = false; for (const c of this.torches) if (c.top.distanceTo(pos) < r + 1.2) { c.fill(this.G); this.g1.check(this.G); hit = true; } return hit; }
  waterAt(pos, r) { if (this.G.level !== 'spire') return false; let hit = false; for (const sp of this.saplings) if (sp.top.distanceTo(pos) < r + 1.4) { sp.water(this.G); hit = true; } return hit; }
  gust(pl, f) { if (this.G.level !== 'spire') return; for (const c of this.wheels) { const dx = c.pos.x - pl.pos.x, dz = c.pos.z - pl.pos.z, d = Math.hypot(dx, dz) || 1; if (d < 12 && (dx * f.x + dz * f.z) / d > 0.5 && Math.abs(c.pos.y - pl.pos.y) < 4) { c.fill(this.G); this.g3.check(this.G); } } }
  targets(consider, wantFire, wantWater) { if (this.G.level !== 'spire') return; if (wantFire) for (const c of this.torches) if (!c.lit) consider(c.top, 0.15); if (wantWater) for (const sp of this.saplings) if (!sp.grown) consider(sp.top, 0.1); }
  solidHit(pos) { return this.G.level === 'spire' && this.saplings.some((s) => s.top.distanceTo(pos) < 1.5); }
  interact(pl) { const G = this.G; if (G.level !== 'spire' || G.state.spire.done) return null; const c = this.chest.position; if (Math.hypot(pl.x - c.x, pl.z - c.z) > 2.6 || Math.abs(pl.y - c.y) > 2) return null;
    if (this.guards.some((g) => !g.dead)) return { html: 'The chest is sealed while the garrison stands', act: () => {} }; return { html: '<span class="btn x">X</span> Open the chest', act: () => this.openChest() }; }
  update(dt) {
    const G = this.G; this.t += dt; if (G.level !== 'spire') return; const pl = G.player, p = pl.pos, S = G.state.spire;
    if (!S.seen) { S.seen = 1; G.ui.objective('The Windward Spire: climb to the crown', 12); G.ui.hint('Every floor wants one element. Light, water, wind: then the crown.', 10); G.save(); }
    for (const c of this.torches) c.update(dt, G); for (const c of this.wheels) c.update(dt, G); for (const sp of this.saplings) sp.update(dt);
    if (S.f1) { this.flame.scale.set(4 + Math.sin(this.t * 9) * 0.4, 6 + Math.sin(this.t * 7) * 0.5, 1); if (Math.random() < dt * 30) spawn(v3.set(this.C.x + (Math.random() - 0.5) * 2, this.brazier.position.y + 1.5, this.C.z + (Math.random() - 0.5) * 2), { x: 0, y: 7 + Math.random() * 4, z: 0 }, { color: Math.random() < 0.5 ? 0xffa040 : 0xffd080, life: 1.4, size: 0.5 });
      if (Math.hypot(p.x - this.C.x, p.z - this.C.z) < 2.6 && p.y > this.brazier.position.y + 0.8 && p.y < this.y0 + FLOOR[1] + 3) pl.lift = Math.max(pl.lift, 11); }
    // the crown: the garrison wakes when you arrive, the chest waits for them to fall
    if (!S.done && p.y > this.y0 + FLOOR[3] - 1 && Math.hypot(p.x - this.C.x, p.z - this.C.z) < 12) { this.spawnGuards(); if (this.guards.length && this.guards.every((g) => g.dead) && !this.cleared) { this.cleared = true; sfx('chime'); G.ui.banner('the garrison falls', 'The chest unseals', ''); } }
    if (p.y < this.y0 + FLOOR[3] - 6 && this.guards.length && !S.done && this.guards.some((g) => !g.dead)) { for (const g of this.guards) { g.dead = true; g.obj.visible = false; } this.guards = []; } // they reset if you leave
  }
}

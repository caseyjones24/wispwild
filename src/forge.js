// The Ember Forge: a dungeon on an islet south-east of the Cinderglass hub, built from Cinderglass's own rule: lava burns,
// water cools it to stone for a while, fire melts it again.
//   The way in: a line of basalt stepping stones from the hub's edge.
//   The ground floor: a band of lava between you and the old forge. Cool a path with water. Light the forge with fire, then
//     gust its bellows: the blast of hot air carries you up to the first floor.
//   The first floor: four lavafalls pour from the ceiling. Water turns one to a stone column for a while (each a little
//     taller than the last), so you can climb them up through the floor above. Touching a falling one burns.
//   The top: the garrison and a chest with the Forge Gauntlet (every spell recharges a quarter faster) and a sun shard.
// State key `forge` ({ seen, lit, done }).
import * as THREE from 'three';
import { groundAt, colliders, ISLANDS } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite, lightBeam } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Gloomling, Gloomshell, Gloomwing } from './entities.js';
import { placeNew } from './levels.js';

const FLOOR = [0, 12, 24], COOL_SECS = 18, FREEZE_SECS = 12, BLAST_SECS = 9, CELL_R = 1.75;
const v3 = new THREE.Vector3();

export class Forge {
  constructor(G) {
    this.G = G; const s = G.scene; G.state.forge = G.state.forge || {};
    const I = ISLANDS.find((i) => i.id === 'cforge'), C = this.C = new THREE.Vector3(I.cx, 0, I.cz); C.y = groundAt(C.x, C.z, I.cy + 10); const y0 = this.y0 = C.y;
    const lv = (o) => { o.userData.level = 'cinder'; s.add(o); return o; };
    const basalt = patchLit(new THREE.MeshLambertMaterial({ color: 0x3a3440, flatShading: true })), iron = patchLit(new THREE.MeshLambertMaterial({ color: 0x5a4a48, emissive: 0x140804, flatShading: true }));
    this.lavaM = new THREE.MeshBasicMaterial({ color: 0xff6a20 }); this.crustM = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a3a3a, flatShading: true }));
    // the way across from the hub: three basalt stepping stones
    const hub = ISLANDS.find((i) => i.id === 'cinder'), dir = this.dir = new THREE.Vector3(C.x - hub.cx, 0, C.z - hub.cz).normalize();
    let reach = 0; for (let d = 20; d < hub.R * hub.S + 4; d += 0.5) { const q = new THREE.Vector3(hub.cx, 0, hub.cz).addScaledVector(dir, d); if (groundAt(q.x, q.z, hub.cy + 14) > hub.cy - 2.5) reach = d; } // the top, not the skirt under the edge // the hub's real edge that way
    const a = new THREE.Vector3(hub.cx, 0, hub.cz).addScaledVector(dir, reach - 1.5), b = C.clone().addScaledVector(dir, -I.R + 1.5); a.y = groundAt(a.x, a.z, hub.cy + 12); if (!isFinite(a.y)) a.y = hub.cy; this.from = a;
    const ns = Math.ceil(Math.hypot(b.x - a.x, b.z - a.z) / 2.9); for (let k = 1; k < ns; k++) { const p = a.clone().lerp(b, k / ns); p.y = a.y + (y0 - a.y) * k / ns + 0.2; const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.6, 1.2, 1.4, 7), basalt)); m.position.copy(p).setY(p.y - 0.7); G.platforms.push({ x: p.x, z: p.z, r: 1.6, top: p.y, bottom: p.y - 0.4, solid: true }); }
    // ----- the floors -----
    this.floors = [1, 2].map((k) => { const y = y0 + FLOOR[k], r = 10, g = lv(new THREE.Group()); g.position.set(C.x, y, C.z);
      const disc = new THREE.Mesh(new THREE.CylinderGeometry(r, r * 0.88, 1.2, 24), basalt); disc.position.y = -0.6; disc.castShadow = true; disc.receiveShadow = true; g.add(disc);
      const rim = new THREE.Mesh(new THREE.TorusGeometry(r, 0.22, 5, 32), new THREE.MeshBasicMaterial({ color: 0xff8a3a })); rim.rotation.x = Math.PI / 2; g.add(rim);
      G.platforms.push({ x: C.x, z: C.z, r, top: y, bottom: y - 0.4, solid: true }); return y; });
    for (let k = 0; k < 5; k++) { const an = k / 5 * 6.283 + 0.3, x = C.x + Math.cos(an) * 10.4, z = C.z + Math.sin(an) * 10.4, col = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.8, 1, FLOOR[2] + 2, 6), basalt)); col.position.set(x, y0 + FLOOR[2] / 2, z); colliders.push({ x, z, r: 1, top: y0 + FLOOR[2] + 1 }); }
    const beam = lightBeam(0xff9a50, 30, 1.2); beam.position.set(C.x, y0 + FLOOR[2], C.z); beam.userData.level = 'cinder'; s.add(beam);
    // ----- ground floor: a band of lava across the way in -----
    const side = new THREE.Vector3(-dir.z, 0, dir.x); this.cells = [];
    for (let i = 0; i < 3; i++) for (let j = -3; j <= 3; j++) { const p = C.clone().addScaledVector(dir, -5 - i * 2.9 + 2.6).addScaledVector(side, j * 2.9); p.y = groundAt(p.x, p.z, y0 + 3) + 0.05;
      const m = lv(new THREE.Mesh(new THREE.CircleGeometry(CELL_R, 6), this.lavaM)); m.rotation.x = -Math.PI / 2; m.position.copy(p); this.cells.push({ p, m, cool: 0 }); }
    this.lavaGlow = lv(glowSprite(0xff7a30, 9, 0.5)); this.lavaGlow.position.copy(C.clone().addScaledVector(dir, -6.5)).setY(y0 + 1);
    // the forge, its bellows
    const F = C.clone().addScaledVector(dir, 2.5); F.y = y0; this.forgeAt = F;
    { const g = lv(new THREE.Group()); g.position.copy(F); const body = new THREE.Mesh(new THREE.CylinderGeometry(2.2, 2.6, 1.6, 10), iron); body.position.y = 0.8; g.add(body);
      this.coal = new THREE.Mesh(new THREE.CylinderGeometry(1.8, 1.8, 0.2, 10), new THREE.MeshLambertMaterial({ color: 0x2a1a14 })); this.coal.position.y = 1.65; g.add(this.coal);
      this.flame = glowSprite(0xff8a30, 0.01, 1); this.flame.position.y = 2.6; g.add(this.flame);
      G.platforms.push({ x: F.x, z: F.z, r: 2.2, top: y0 + 1.6, bottom: y0, solid: true }); this.top = F.clone().setY(y0 + 2.2); }
    { const B = F.clone().addScaledVector(side, 3.6); B.y = y0; this.bellowsAt = B; const g = this.bellows = lv(new THREE.Group()); g.position.copy(B); g.rotation.y = Math.atan2(-side.x, -side.z);
      const bag = new THREE.Mesh(new THREE.BoxGeometry(1.6, 0.9, 2), patchLit(new THREE.MeshLambertMaterial({ color: 0x7a4a2a, flatShading: true }))); bag.position.y = 0.9; g.add(bag); this.bag = bag;
      const noz = new THREE.Mesh(new THREE.ConeGeometry(0.3, 1.2, 6), iron); noz.rotation.x = Math.PI / 2; noz.position.set(0, 0.9, 1.4); g.add(noz); colliders.push({ x: B.x, z: B.z, r: 1.1, top: y0 + 1.6 }); }
    // ----- first floor: four lavafalls round the wall -----
    this.falls = [0, 1, 2, 3].map((k) => { const an = Math.atan2(-dir.z, -dir.x) + 0.6 + k * 0.62, p = new THREE.Vector3(C.x + Math.cos(an) * 6.8, y0 + FLOOR[1], C.z + Math.sin(an) * 6.8), h = 2.4 * (k + 1);
      const fall = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.9, 1.1, FLOOR[2] - FLOOR[1], 8, 1, true), this.lavaM)); fall.position.copy(p).setY(p.y + (FLOOR[2] - FLOOR[1]) / 2);
      const col = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.3, 1.4, h, 8), this.crustM)); col.position.copy(p).setY(p.y + h / 2); col.visible = false;
      return { k, p, h, fall, col, frozen: 0, plat: { x: p.x, z: p.z, r: 1.3, top: p.y + h, bottom: p.y, solid: true } }; });
    // ----- the top: the chest -----
    const yc = y0 + FLOOR[2]; this.chest = lv(new THREE.Group()); this.chest.position.set(C.x, yc, C.z);
    { const wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x3a2a2a, flatShading: true })), gold = new THREE.MeshLambertMaterial({ color: 0xff9a4a, emissive: 0x4a1a04 });
      const box = new THREE.Mesh(new THREE.BoxGeometry(1.8, 1, 1.2), wood); box.position.y = 0.5; this.chest.add(box); this.lid = new THREE.Group(); this.lid.position.set(0, 1, -0.6); this.chest.add(this.lid);
      const lid = new THREE.Mesh(new THREE.BoxGeometry(1.8, 0.4, 1.2), wood); lid.position.set(0, 0.2, 0.6); this.lid.add(lid); const band = new THREE.Mesh(new THREE.BoxGeometry(1.86, 0.12, 1.26), gold); band.position.set(0, 0.42, 0.6); this.lid.add(band);
      this.glow = glowSprite(0xffb060, 0.01, 0.8); this.glow.position.y = 1.4; this.chest.add(this.glow); colliders.push({ x: C.x, z: C.z, r: 1.1, top: yc + 1.2, bottom: yc - 1 }); }
    this.guards = []; this.blast = 0; this.t = 0; this.safe = null; this.burnT = 0;
    G.missions.extra('cinder', 'forge', 'Fire the Ember Forge', () => !!G.state.forge.seen);
  }
  restore() { const F = this.G.state.forge; if (F.lit) this.light(true); if (F.done) this.openChest(true); }
  light(quiet) { this.G.state.forge.lit = 1; this.coal.material = new THREE.MeshBasicMaterial({ color: 0xffa040 }); if (quiet) return; sfx('brazier'); burst(this.top, { n: 60, color: 0xffa040, speed: 8, life: 1, size: 0.5, up: 3 }); this.G.hintOnce('forge-lit', 'The forge burns. Now a good gust into the bellows.', 8); this.G.save(); }
  openChest(quiet) { const G = this.G; G.state.forge.done = 1; this.lid.rotation.x = -1.8; G.applyUpgrades?.(); if (quiet) return; sfx('fanfare'); rumble(1, 1, 600);
    burst(this.chest.position.clone().setY(this.chest.position.y + 1.5), { n: 120, color: 0xffb060, speed: 9, life: 1.4, size: 0.6, up: 4 });
    G.celebrate?.('from the forge chest', 'The Forge Gauntlet', 'Every spell recharges a quarter faster');
    setTimeout(() => G.missions.win('cinder', 'forge', this.chest.position.clone().add(new THREE.Vector3(0, 0, 2.5))), 10); G.save(); }
  spawnGuards() { const G = this.G, yc = this.y0 + FLOOR[2], s = G.scene; if (this.guards.length) return;
    const mk = (Cls, an, r, up = 0) => { const p = new THREE.Vector3(this.C.x + Math.cos(an) * r, yc + up, this.C.z + Math.sin(an) * r); const g = new Cls(p, s, 'cinder'); g.obj.userData.level = 'cinder'; placeNew(g.obj); g.fearless = true; G.gloomlings.push(g); return g; };
    this.guards = [mk(Gloomshell, 0.4, 6), mk(Gloomshell, 3.3, 6), mk(Gloomling, 1.8, 7), mk(Gloomling, 4.9, 6.5), mk(Gloomwing, 1, 7, 3), mk(Gloomwing, 4.2, 7, 3)];
    G.ui.banner('the top of the forge', 'The forge garrison', 'Clear them all'); sfx('thunder'); }
  cellAt(x, z) { return this.cells.find((c) => Math.hypot(x - c.p.x, z - c.p.z) < CELL_R) || null; }
  fireAt(pos, r) { const G = this.G; if (G.level !== 'cinder') return false; let hit = false;
    if (!G.state.forge.lit && pos.distanceTo(this.top) < r + 2.4) { this.light(); hit = true; }
    for (const c of this.cells) if (c.cool > 0 && Math.hypot(pos.x - c.p.x, pos.z - c.p.z) < r + CELL_R && Math.abs(pos.y - c.p.y) < 2) { c.cool = 0; hit = true; }
    for (const f of this.falls) if (f.frozen > 0 && Math.hypot(pos.x - f.p.x, pos.z - f.p.z) < r + 1.6 && pos.y > f.p.y - 1 && pos.y < this.y0 + FLOOR[2]) { f.frozen = 0.01; hit = true; }
    return hit; }
  waterAt(pos, r) { const G = this.G; if (G.level !== 'cinder') return false; let hit = false;
    for (const c of this.cells) if (Math.hypot(pos.x - c.p.x, pos.z - c.p.z) < r + CELL_R && Math.abs(pos.y - c.p.y) < 2.5) { if (c.cool <= 0) burst(c.p, { n: 14, color: 0xdddddd, speed: 3, life: 0.8, size: 0.6, up: 2 }); c.cool = COOL_SECS; hit = true; }
    for (const f of this.falls) if (Math.hypot(pos.x - f.p.x, pos.z - f.p.z) < r + 1.6 && pos.y > f.p.y - 1 && pos.y < this.y0 + FLOOR[2]) { if (f.frozen <= 0) { sfx('splash'); burst(f.p.clone().setY(f.p.y + f.h), { n: 30, color: 0xdddddd, speed: 4, life: 1, size: 0.6, up: 3 }); G.hintOnce('forge-fall', 'Water sets a lavafall into a stone column for a while. Climb!', 8); } f.frozen = FREEZE_SECS; hit = true; }
    if (hit) sfx('splash'); return hit; }
  gust(pl, f) { const G = this.G; if (G.level !== 'cinder') return; const B = this.bellowsAt, dx = B.x - pl.pos.x, dz = B.z - pl.pos.z, d = Math.hypot(dx, dz);
    if (d < 10 && Math.abs(B.y - pl.pos.y) < 4 && (d < 2.5 || (dx * f.x + dz * f.z) / d > 0.5)) { this.bag.scale.y = 0.4; sfx('gust');
      if (G.state.forge.lit) { this.blast = BLAST_SECS; sfx('brazier'); rumble(0.6, 0.5, 300); G.hintOnce('forge-blast', 'The forge roars! Stand in its hot air.', 6); } else G.hintOnce('forge-cold', 'The bellows wheeze into a cold forge. Light it first.', 6); } }
  targets(consider, wantFire, wantWater) { const G = this.G; if (G.level !== 'cinder') return; const p = G.player.pos; if (Math.hypot(p.x - this.C.x, p.z - this.C.z) > 30) return;
    if (wantFire && !G.state.forge.lit) consider(this.top, 0.3);
    if (wantWater) { for (const c of this.cells) if (c.cool <= 0 && Math.abs(c.p.y - p.y) < 3) consider(c.p, 0.15); for (const f of this.falls) if (f.frozen <= 0 && Math.abs(f.p.y - p.y) < 4) consider(f.p.clone().setY(Math.max(f.p.y + 1, p.y + 0.5)), 0.3); }
    if (!wantFire && !wantWater && Math.hypot(p.x - this.bellowsAt.x, p.z - this.bellowsAt.z) < 10) consider(this.bellowsAt.clone().setY(this.y0 + 1), 0.3); }
  solidHit(p) { return this.G.level === 'cinder' && this.falls.some((f) => f.frozen <= 0 && Math.hypot(p.x - f.p.x, p.z - f.p.z) < 1.4 && p.y > f.p.y && p.y < this.y0 + FLOOR[2] - 1); } // a pouring lavafall catches thrown water
  interact(pl) { const G = this.G; if (G.level !== 'cinder' || G.state.forge.done) return null; const c = this.chest.position; if (Math.hypot(pl.x - c.x, pl.z - c.z) > 2.6 || Math.abs(pl.y - c.y) > 2) return null;
    if (this.guards.some((g) => !g.dead)) return { html: 'The chest is sealed while the garrison stands', act: () => {} }; return { html: '<span class="btn x">X</span> Open the chest', act: () => this.openChest() }; }
  update(dt) {
    const G = this.G; if (G.level !== 'cinder') return; this.t += dt; const pl = G.player, p = pl.pos, F = G.state.forge, y0 = this.y0, near = Math.hypot(p.x - this.C.x, p.z - this.C.z) < 13;
    if (!F.seen && near && p.y > y0 - 1) { F.seen = 1; G.ui.banner('south-east of the hub', 'The Ember Forge', 'Cool, kindle, blow, climb'); G.save(); }
    // lava cells
    for (const c of this.cells) { if (c.cool > 0) { c.cool -= dt; if (c.cool <= 0) sfx('burn'); } const hot = c.cool <= 0; c.m.material = hot ? this.lavaM : this.crustM; if (hot && Math.random() < dt * 0.6) spawn(v3.set(c.p.x + (Math.random() - 0.5) * 2, c.p.y + 0.1, c.p.z + (Math.random() - 0.5) * 2), { x: 0, y: 2, z: 0 }, { color: 0xff8a30, life: 0.7, size: 0.3 }); }
    const cell = near && pl.grounded && !pl.standingOn ? this.cellAt(p.x, p.z) : null;
    if (cell && cell.cool <= 0 && p.y < cell.p.y + 0.6) { if ((this.burnT -= dt) <= 0) { this.burnT = 0.6; pl.hurt(p, G); G.hintOnce('forge-lava', 'Lava! Water cools it to stone for a while.', 6); const d = this.safe || this.from; pl.teleport(d.clone().setY(d.y + 0.3)); pl.vel.set(0, 0, 0); G.snapCamera?.(); } }
    else if (near && pl.grounded && !pl.standingOn && !this.cellAt(p.x, p.z) && p.y < y0 + 2) (this.safe = this.safe || new THREE.Vector3()).copy(p);
    // the forge and its blast of hot air
    const lit = !!F.lit; this.flame.scale.setScalar(lit ? (this.blast > 0 ? 6 + Math.sin(this.t * 20) : 2.6 + Math.sin(this.t * 7) * 0.3) : 0.01); this.bag.scale.y += (1 - this.bag.scale.y) * Math.min(1, dt * 3);
    if (this.blast > 0) { this.blast -= dt; if (Math.random() < dt * 40) spawn(v3.set(this.forgeAt.x + (Math.random() - 0.5) * 3, y0 + 2, this.forgeAt.z + (Math.random() - 0.5) * 3), { x: 0, y: 9 + Math.random() * 4, z: 0 }, { color: 0xffa040, life: 1.2, size: 0.45 });
      if (Math.hypot(p.x - this.forgeAt.x, p.z - this.forgeAt.z) < 2.6 && p.y > y0 + 0.8 && p.y < y0 + FLOOR[1] + 3) pl.lift = Math.max(pl.lift, 11); }
    // lavafalls
    for (const f of this.falls) { if (f.frozen > 0) { f.frozen -= dt; if (f.frozen <= 0) { sfx('burn'); const on = pl.standingOn === f.plat; if (on) pl.vel.y = 6; } }
      const fr = f.frozen > 0, i = G.platforms.indexOf(f.plat); if (fr && i < 0) G.platforms.push(f.plat); if (!fr && i >= 0) G.platforms.splice(i, 1);
      f.col.visible = fr; f.fall.visible = !fr || f.frozen < 0; f.fall.scale.y = 1; if (fr) { f.fall.visible = false; }
      if (!fr && Math.hypot(p.x - f.p.x, p.z - f.p.z) < 1.5 && p.y > f.p.y - 0.5 && p.y < y0 + FLOOR[2] - 1 && (this.burnT -= dt) <= 0) { this.burnT = 0.8; pl.hurt(f.p, G); const dx = p.x - f.p.x, dz = p.z - f.p.z, d = Math.hypot(dx, dz) || 1; pl.vel.x = dx / d * 8; pl.vel.z = dz / d * 8; } }
    // the top
    if (!F.done && near && p.y > y0 + FLOOR[2] - 1) { this.spawnGuards(); if (this.guards.length && this.guards.every((g) => g.dead) && !this.cleared) { this.cleared = true; sfx('chime'); G.ui.banner('the garrison falls', 'The chest unseals', ''); } }
    if (p.y < y0 + FLOOR[2] - 6 && this.guards.length && !F.done && this.guards.some((g) => !g.dead)) { for (const g of this.guards) { g.dead = true; g.obj.visible = false; } this.guards = []; }
    this.glow.scale.setScalar(!F.done && this.cleared ? 4 + Math.sin(this.t * 3) * 0.5 : 0.01);
  }
}

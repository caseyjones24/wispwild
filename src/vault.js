// The Frost Vault: a dungeon on an islet north-west of Rimehollow, where the cold never lifts (even after the Rime Heart
// wakes). Rimehollow's rules all the way: warmth drains away from fire, fire bowls burn for a while, water freezes into ledges
// on frost walls, fire melts ice.
//   The way in: basalt stones across the gap.
//   The ground floor: a frost pillar up to the first floor. Light the bowl at its foot, then freeze ledges up its side.
//   The first floor: a wall of ice seals the second pillar. Melt it with fire, light the bowl, freeze your way up again.
//   The top: the garrison, and a chest with the Hearth Amulet (one more heart) and a sun shard.
// It adds its walls and bowls to Rimehollow's own lists, so the rules there apply. State key `vault` ({ seen, done }).
import * as THREE from 'three';
import { groundAt, colliders, ISLANDS } from './world.js';
import { patchLit } from './shaders.js';
import { burst, glowSprite, lightBeam } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Brazier, Gloomling, Gloomshell, Gloomwing } from './entities.js';
import { placeNew } from './levels.js';

const FLOOR = [0, 12, 24];

export class Vault {
  constructor(G) {
    this.G = G; const s = G.scene, R = G.rime; G.state.vault = G.state.vault || {};
    const I = ISLANDS.find((i) => i.id === 'rvault'), C = this.C = new THREE.Vector3(I.cx, 0, I.cz); C.y = groundAt(C.x, C.z, I.cy + 10); const y0 = this.y0 = C.y;
    const lv = (o) => { o.userData.level = 'rime'; s.add(o); return o; };
    const stone = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a96a8, flatShading: true })), frost = patchLit(new THREE.MeshLambertMaterial({ color: 0xcfe6f4, flatShading: true })), iceM = new THREE.MeshLambertMaterial({ color: 0xbfe8ff, transparent: true, opacity: 0.75, emissive: 0x1a3a4a });
    // the way in
    const home = ISLANDS.find((i) => i.id === 'rime'), dir = new THREE.Vector3(C.x - home.cx, 0, C.z - home.cz).normalize();
    let reach = 0; for (let d = 20; d < home.R * home.S + 4; d += 0.5) { const q = new THREE.Vector3(home.cx, 0, home.cz).addScaledVector(dir, d); if (groundAt(q.x, q.z, home.cy + 14) > home.cy - 2.5) reach = d; } // the top, not the skirt under the edge
    const a = new THREE.Vector3(home.cx, 0, home.cz).addScaledVector(dir, reach - 1.5), b = C.clone().addScaledVector(dir, -I.R + 1.5); a.y = groundAt(a.x, a.z, home.cy + 14); if (!isFinite(a.y)) a.y = home.cy; this.from = a;
    const ns = Math.ceil(Math.hypot(b.x - a.x, b.z - a.z) / 2.9); for (let k = 1; k < ns; k++) { const p = a.clone().lerp(b, k / ns); p.y = a.y + (y0 - a.y) * k / ns + 0.2; const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.6, 1.2, 1.4, 7), stone)); m.position.copy(p).setY(p.y - 0.7); G.platforms.push({ x: p.x, z: p.z, r: 1.6, top: p.y, bottom: p.y - 0.4, solid: true }); }
    // floors
    [1, 2].forEach((k) => { const y = y0 + FLOOR[k], r = 10, g = lv(new THREE.Group()); g.position.set(C.x, y, C.z); const disc = new THREE.Mesh(new THREE.CylinderGeometry(r, r * 0.88, 1.2, 24), stone); disc.position.y = -0.6; disc.castShadow = disc.receiveShadow = true; g.add(disc);
      const rim = new THREE.Mesh(new THREE.TorusGeometry(r, 0.25, 5, 32), frost); rim.rotation.x = Math.PI / 2; g.add(rim); G.platforms.push({ x: C.x, z: C.z, r, top: y, bottom: y - 0.4, solid: true }); });
    for (let k = 0; k < 5; k++) { const an = k / 5 * 6.283 + 0.5, x = C.x + Math.cos(an) * 10.4, z = C.z + Math.sin(an) * 10.4, col = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.8, 1, FLOOR[2] + 2, 6), frost)); col.position.set(x, y0 + FLOOR[2] / 2, z); colliders.push({ x, z, r: 1, top: y0 + FLOOR[2] + 1 }); }
    const beam = lightBeam(0xbfe8ff, 30, 1.2); beam.position.set(C.x, y0 + FLOOR[2], C.z); beam.userData.level = 'rime'; s.add(beam);
    // two frost pillars, one per floor, each with a fire bowl at its foot; Rimehollow's own rules make the ledges
    const side = new THREE.Vector3(-dir.z, 0, dir.x);
    this.pillars = [0, 1].map((k) => { const at = C.clone().addScaledVector(side, k ? -4.5 : 4.5).addScaledVector(dir, k ? -2 : 2), base = y0 + FLOOR[k], top = y0 + FLOOR[k + 1], r = 2.4;
      const col = lv(new THREE.Mesh(new THREE.CylinderGeometry(r * 0.96, r * 1.06, top - base, 8, 4), frost)); col.position.set(at.x, (base + top) / 2, at.z); col.castShadow = true;
      G.platforms.push({ x: at.x, z: at.z, r, top, bottom: base, solid: true }); colliders.push({ x: at.x, z: at.z, r, top, camOnly: true });
      const w = { x: at.x, z: at.z, r, base, top, step: 0.8 }; R.walls.push(w);
      const bp = at.clone().addScaledVector(dir, 3.4); bp.y = base; const bowl = new Brazier('vault' + k, bp, s); bowl.obj.scale.setScalar(0.72); bowl.top.y = base + 2.6 * 0.72; bowl.obj.userData.level = 'rime'; bowl.isle = 'rime'; bowl.beacon.visible = false; bowl.life = 0; R.bowls.push(bowl); G.allLamps.push(bowl);
      return { at, base, top, w, bowl }; });
    // a wall of ice on the first floor between you and the second pillar
    { const p = this.pillars[1].at.clone().addScaledVector(dir, 3.4 + 2.6); p.y = y0 + FLOOR[1]; const m = lv(new THREE.Mesh(new THREE.BoxGeometry(6, 3.6, 1.2), iceM)); m.position.copy(p).setY(p.y + 1.8); m.rotation.y = Math.atan2(dir.x, dir.z);
      const glow = glowSprite(0xbfe8ff, 3, 0.4); m.add(glow); this.block = { p, m, col: { x: p.x, z: p.z, r: 2.6, top: p.y + 3.6 }, hp: 3 }; colliders.push(this.block.col); }
    // the chest
    const yc = y0 + FLOOR[2]; this.chest = lv(new THREE.Group()); this.chest.position.set(C.x, yc, C.z);
    { const wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a4050, flatShading: true })), silver = new THREE.MeshLambertMaterial({ color: 0xdfeaff, emissive: 0x1a2a3a });
      const box = new THREE.Mesh(new THREE.BoxGeometry(1.8, 1, 1.2), wood); box.position.y = 0.5; this.chest.add(box); this.lid = new THREE.Group(); this.lid.position.set(0, 1, -0.6); this.chest.add(this.lid);
      const lid = new THREE.Mesh(new THREE.BoxGeometry(1.8, 0.4, 1.2), wood); lid.position.set(0, 0.2, 0.6); this.lid.add(lid); const band = new THREE.Mesh(new THREE.BoxGeometry(1.86, 0.12, 1.26), silver); band.position.set(0, 0.42, 0.6); this.lid.add(band);
      this.glow = glowSprite(0xbfe8ff, 0.01, 0.8); this.glow.position.y = 1.4; this.chest.add(this.glow); colliders.push({ x: C.x, z: C.z, r: 1.1, top: yc + 1.2, bottom: yc - 1 }); }
    this.guards = []; this.t = 0;
    R.deepCold = (p) => Math.hypot(p.x - C.x, p.z - C.z) < 15 && p.y > y0 - 6; // the vault stays cold after the heart wakes
    G.missions.extra('rime', 'vault', 'Brave the Frost Vault', () => !!G.state.vault.seen);
  }
  melt() { const B = this.block; if (!B.m.visible) return; B.m.visible = false; const i = colliders.indexOf(B.col); if (i >= 0) colliders.splice(i, 1); sfx('ice'); burst(B.m.position, { n: 40, color: 0xbfe8ff, speed: 6, life: 0.9, size: 0.5, up: 2 }); }
  restore() { if (this.G.state.vault.ice) this.melt(); if (this.G.state.vault.done) this.openChest(true); }
  openChest(quiet) { const G = this.G, V = G.state.vault, first = !V.done; V.done = 1; this.lid.rotation.x = -1.8; if (quiet) return;
    if (first) { G.state.maxHp += 1; G.player.maxHp = G.state.maxHp; G.player.hp = G.player.maxHp; }
    sfx('fanfare'); rumble(1, 1, 600); burst(this.chest.position.clone().setY(this.chest.position.y + 1.5), { n: 120, color: 0xbfe8ff, speed: 9, life: 1.4, size: 0.6, up: 4 });
    G.celebrate?.('from the vault chest', 'The Hearth Amulet', 'One more heart, warm against the cold');
    setTimeout(() => G.missions.win('rime', 'vault', this.chest.position.clone().add(new THREE.Vector3(0, 0, 2.5))), 10); G.save(); }
  spawnGuards() { const G = this.G, yc = this.y0 + FLOOR[2], s = G.scene; if (this.guards.length) return;
    const mk = (Cls, an, r, up = 0) => { const p = new THREE.Vector3(this.C.x + Math.cos(an) * r, yc + up, this.C.z + Math.sin(an) * r); const g = new Cls(p, s, 'rime'); g.obj.userData.level = 'rime'; placeNew(g.obj); g.fearless = true; G.gloomlings.push(g); return g; };
    this.guards = [mk(Gloomshell, 0.4, 6), mk(Gloomshell, 3.3, 6), mk(Gloomling, 1.8, 7), mk(Gloomling, 4.9, 6.5), mk(Gloomwing, 1, 7, 3), mk(Gloomwing, 4.2, 7, 3)];
    G.ui.banner('the top of the vault', 'The frozen garrison', 'Clear them all'); sfx('thunder'); }
  fireAt(pos, r) { const B = this.block; if (this.G.level !== 'rime' || !B.m.visible) return false; if (pos.distanceTo(B.m.position) > r + 3.2) return false;
    if (--B.hp <= 0) { this.melt(); this.G.state.vault.ice = 1; this.G.save(); } else { sfx('burn'); burst(pos, { n: 16, color: 0xcfeaff, speed: 4, life: 0.6, size: 0.4 }); this.G.hintOnce('vault-ice', 'The ice is thick. Keep the fire coming.', 5); } return true; }
  waterAt() { return false; } gust() {} solidHit(p) { const B = this.block; return B.m.visible && this.G.level === 'rime' && p.distanceTo(B.m.position) < 2.4; }
  targets(consider, wantFire) { const G = this.G, B = this.block; if (G.level !== 'rime' || !wantFire || !B.m.visible) return; if (Math.abs(B.p.y - G.player.pos.y) < 4) consider(B.m.position, 0.3); }
  interact(pl) { const G = this.G; if (G.level !== 'rime' || G.state.vault.done) return null; const c = this.chest.position; if (Math.hypot(pl.x - c.x, pl.z - c.z) > 2.6 || Math.abs(pl.y - c.y) > 2) return null;
    if (this.guards.some((g) => !g.dead)) return { html: 'The chest is frozen shut while the garrison stands', act: () => {} }; return { html: '<span class="btn x">X</span> Open the chest', act: () => this.openChest() }; }
  update(dt) {
    const G = this.G; if (G.level !== 'rime') return; this.t += dt; const p = G.player.pos, V = G.state.vault, y0 = this.y0, near = Math.hypot(p.x - this.C.x, p.z - this.C.z) < 13;
    if (!V.seen && near && p.y > y0 - 1) { V.seen = 1; G.ui.banner('north-west of Rimehollow', 'The Frost Vault', 'The cold here never lifts'); G.hintOnce('vault-in', 'Light the bowl, then freeze ledges up the pillar with Tide.', 9); G.save(); }
    if (!V.done && near && p.y > y0 + FLOOR[2] - 1) { this.spawnGuards(); if (this.guards.length && this.guards.every((g) => g.dead) && !this.cleared) { this.cleared = true; sfx('chime'); G.ui.banner('the garrison falls', 'The chest thaws', ''); } }
    if (p.y < y0 + FLOOR[2] - 6 && this.guards.length && !V.done && this.guards.some((g) => !g.dead)) { for (const g of this.guards) { g.dead = true; g.obj.visible = false; } this.guards = []; }
    this.glow.scale.setScalar(!V.done && this.cleared ? 4 + Math.sin(this.t * 3) * 0.5 : 0.01);
  }
}

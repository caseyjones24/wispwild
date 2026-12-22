// The shared parts of the later dungeons: an islet with stepping stones from its world's main isle, round floors, columns,
// a beam over the top, a garrison that wakes when you reach the top, a chest that opens once the garrison falls, a prize
// and a sun shard. A dungeon module extends Dungeon and builds its own puzzle between the floors.
import * as THREE from 'three';
import { groundAt, colliders, ISLANDS } from './world.js';
import { patchLit } from './shaders.js';
import { burst, glowSprite, lightBeam } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Gloomling, Gloomshell, Gloomwing } from './entities.js';
import { placeNew } from './levels.js';
import { steppingStones } from './grotto.js';

export class Dungeon {
  // o: { key, isle (the islet id), home (the main isle id), level, world (missions id), title, where, tagline, mission,
  //      prize: { name, desc, color }, stone (colour of the stones) }
  constructor(G, o) {
    this.G = G; this.o = o; this.key = o.key; G.state[o.key] = G.state[o.key] || {}; const s = G.scene;
    const I = ISLANDS.find((i) => i.id === o.isle), C = this.C = new THREE.Vector3(I.cx, 0, I.cz); C.y = groundAt(C.x, C.z, I.cy + 10); this.y0 = C.y;
    this.lv = (x) => { x.userData.level = o.level; s.add(x); return x; };
    this.stoneM = patchLit(new THREE.MeshLambertMaterial({ color: o.stone ?? 0x7a7a8a, flatShading: true }));
    const r = steppingStones(G, ISLANDS.find((i) => i.id === o.home), C, I.R, this.y0, this.lv, this.stoneM); this.from = r.from; this.dir = r.dir; this.side = new THREE.Vector3(-r.dir.z, 0, r.dir.x);
    this.guards = []; this.t = 0; this.cleared = false;
    G.missions.extra(o.world, o.key, o.mission, () => !!G.state[o.key].seen);
  }
  get S() { return this.G.state[this.key]; }
  here() { return this.G.level === this.o.level; }
  floor(at, y, r, rim = 0xffffff) { const g = this.lv(new THREE.Group()); g.position.set(at.x, y, at.z); const d = new THREE.Mesh(new THREE.CylinderGeometry(r, r * 0.88, 1.2, 24), this.stoneM); d.position.y = -0.6; d.castShadow = d.receiveShadow = true; g.add(d);
    const t = new THREE.Mesh(new THREE.TorusGeometry(r, 0.22, 5, 32), new THREE.MeshBasicMaterial({ color: rim })); t.rotation.x = Math.PI / 2; g.add(t); const p = { x: at.x, z: at.z, r, top: y, bottom: y - 0.4, solid: true }; this.G.platforms.push(p); return p; }
  columns(at, n, r, h, phase = 0.4) { for (let k = 0; k < n; k++) { const an = k / n * 6.283 + phase, x = at.x + Math.cos(an) * r, z = at.z + Math.sin(an) * r, c = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(0.8, 1, h + 2, 6), this.stoneM)); c.position.set(x, this.y0 + h / 2, z); colliders.push({ x, z, r: 1, top: this.y0 + h + 1 }); } }
  beam(at, color) { const b = lightBeam(color, 30, 1.2); b.position.copy(at); b.userData.level = this.o.level; this.G.scene.add(b); }
  makeChest(at, wood, band) { this.top = at.clone(); const c = this.chest = this.lv(new THREE.Group()); c.position.copy(at); const wm = patchLit(new THREE.MeshLambertMaterial({ color: wood, flatShading: true })), bm = new THREE.MeshLambertMaterial({ color: band, emissive: new THREE.Color(band).multiplyScalar(0.2) });
    const box = new THREE.Mesh(new THREE.BoxGeometry(1.8, 1, 1.2), wm); box.position.y = 0.5; c.add(box); this.lid = new THREE.Group(); this.lid.position.set(0, 1, -0.6); c.add(this.lid);
    const lid = new THREE.Mesh(new THREE.BoxGeometry(1.8, 0.4, 1.2), wm); lid.position.set(0, 0.2, 0.6); this.lid.add(lid); const bd = new THREE.Mesh(new THREE.BoxGeometry(1.86, 0.12, 1.26), bm); bd.position.set(0, 0.42, 0.6); this.lid.add(bd);
    this.glow = glowSprite(band, 0.01, 0.8); this.glow.position.y = 1.4; c.add(this.glow); colliders.push({ x: at.x, z: at.z, r: 1.1, top: at.y + 1.2, bottom: at.y - 1 }); }
  restore() { if (this.S.done) this.openChest(true); this.restoreMore?.(); }
  prize() {} // the lasting effect, given once (applyUpgrades is called after)
  openChest(quiet) { const G = this.G, first = !this.S.done; this.S.done = 1; this.lid.rotation.x = -1.8; if (quiet) { G.applyUpgrades?.(); return; } if (first) this.prize(); G.applyUpgrades?.(); sfx('fanfare'); rumble(1, 1, 600);
    const P = this.o.prize; burst(this.chest.position.clone().setY(this.chest.position.y + 1.5), { n: 120, color: P.color, speed: 9, life: 1.4, size: 0.6, up: 4 });
    G.celebrate?.(`from the ${this.o.short} chest`, P.name, P.desc); setTimeout(() => G.missions.win(this.o.world, this.key, this.chest.position.clone().add(new THREE.Vector3(0, 0, 2.5))), 10); G.save(); }
  spawnGuards() { const G = this.G, T = this.top, s = G.scene; if (this.guards.length) return;
    const mk = (Cls, an, r, up = 0) => { const p = new THREE.Vector3(T.x + Math.cos(an) * r, T.y + up, T.z + Math.sin(an) * r); const g = new Cls(p, s, this.o.level); g.obj.userData.level = this.o.level; placeNew(g.obj); g.fearless = true; G.gloomlings.push(g); return g; };
    this.guards = [mk(Gloomshell, 0.4, 3.8), mk(Gloomshell, 3.3, 3.8), mk(Gloomling, 1.8, 4.5), mk(Gloomling, 4.9, 4.5), mk(Gloomwing, 1, 5, 3), mk(Gloomwing, 4.2, 5, 3)];
    G.ui.banner(`the top of the ${this.o.short}`, 'The garrison', 'Clear them all'); sfx('thunder'); }
  interact(pl) { if (!this.here() || this.S.done || !this.chest) return null; const c = this.chest.position; if (Math.hypot(pl.x - c.x, pl.z - c.z) > 2.6 || Math.abs(pl.y - c.y) > 2) return null;
    if (this.guards.some((g) => !g.dead)) return { html: 'The chest is sealed while the garrison stands', act: () => {} }; return { html: '<span class="btn x">X</span> Open the chest', act: () => this.openChest() }; }
  fireAt() { return false; } waterAt() { return false; } gust() {} solidHit() { return false; } targets() {}
  update(dt) {
    const G = this.G; if (!this.here()) return; this.t += dt; const p = G.player.pos, S = this.S, near = Math.hypot(p.x - this.C.x, p.z - this.C.z) < 14;
    if (!S.seen && near && p.y > this.y0 - 1) { S.seen = 1; G.ui.banner(this.o.where, this.o.title, this.o.tagline); if (this.o.hint) G.hintOnce(this.key + '-in', this.o.hint, 9); G.save(); }
    if (this.top && !S.done && Math.hypot(p.x - this.top.x, p.z - this.top.z) < 9 && p.y > this.top.y - 1) { this.spawnGuards(); if (this.guards.length && this.guards.every((g) => g.dead) && !this.cleared) { this.cleared = true; sfx('chime'); G.ui.banner('the garrison falls', 'The chest opens to you', ''); } }
    if (this.top && p.y < this.top.y - 6 && this.guards.length && !S.done && this.guards.some((g) => !g.dead)) { for (const g of this.guards) { g.dead = true; g.obj.visible = false; } this.guards = []; }
    if (this.glow) this.glow.scale.setScalar(!S.done && this.cleared ? 4 + Math.sin(this.t * 3) * 0.5 : 0.01);
    this.tick?.(dt);
  }
}

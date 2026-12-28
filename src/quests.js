// Heart blossom challenges. Each island has a few small trials that use the same rules as everything else:
// fire lights torches (and wind blows them out), wind spins pinwheels, water fills basins (and douses torches),
// anything heavy holds a plate down, fire burns gloom nests. Solving one frees a heart blossom.
import * as THREE from 'three';
import { P, groundAt, distToEdge, colliders } from './world.js';
import { patchLit, shiny } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { Gloomling, beacon } from './entities.js';

const v3 = new THREE.Vector3();
const stoneMat = () => patchLit(new THREE.MeshLambertMaterial({ color: 0x8c8794, flatShading: true }));
export const BLOSSOMS_PER_HEART = 4;

// ---------- the prize ----------
export class Blossom {
  constructor(id, isle, pos, scene) {
    this.id = id; this.isle = isle; this.pos = pos.clone(); this.taken = false; this.shown = false; this.t = Math.random() * 6;
    const g = new THREE.Group(); g.position.copy(pos); g.visible = false;
    const petal = new THREE.MeshBasicMaterial({ color: 0xff9ec4 }), core = new THREE.MeshBasicMaterial({ color: 0xfff0a8 });
    for (let i = 0; i < 5; i++) { const m = new THREE.Mesh(new THREE.SphereGeometry(0.34, 8, 6), petal); const a = i / 5 * 6.283; m.scale.set(1, 0.45, 0.62); m.position.set(Math.cos(a) * 0.36, 0, Math.sin(a) * 0.36); m.rotation.y = -a; g.add(m); }
    const c = new THREE.Mesh(new THREE.SphereGeometry(0.2, 8, 6), core); c.position.y = 0.08; g.add(c);
    g.add(glowSprite(0xff7ab0, 4.5, 0.75)); this.beam = beacon(0xff9ec4); this.beam.material.opacity = 0.16; g.add(this.beam);
    scene.add(g); this.obj = g;
  }
  show(quiet) { if (this.taken || this.shown) return; this.shown = true; this.obj.visible = true; if (!quiet) { sfx('wisp'); burst(this.pos, { n: 60, color: 0xff9ec4, speed: 7, life: 1.2, size: 0.55 }); } }
  take() { this.taken = true; this.obj.visible = false; }
  update(dt, G) {
    if (!this.shown || this.taken) return; this.t += dt; const o = this.obj; o.rotation.y += dt * 1.2; o.position.y = this.pos.y + Math.sin(this.t * 2) * 0.2;
    if (Math.random() < dt * 5) spawn(v3.copy(o.position), { x: (Math.random() - 0.5), y: 1, z: (Math.random() - 0.5) }, { color: 0xffb8d8, life: 0.9, size: 0.25 });
    const pl = G.player.pos; if (Math.hypot(pl.x - o.position.x, pl.y + 1 - o.position.y, pl.z - o.position.z) < 2.2) G.quests.onBlossom(this);
  }
}

// ---------- charges: torches, pinwheels and basins. A group is solved when every one is lit at once. ----------
const KIND = {
  fire: { col: 0xffa040, hint: 'Light every torch before the first goes out. Wind blows them out, and so does water.' },
  wind: { col: 0xbff4ff, hint: 'Pinwheels spin when the wind hits them, but not for long. Get them all turning together.' },
  water: { col: 0x6aa8ff, hint: 'The basins drain slowly. Fill them all before the first runs dry.' },
  bowl: { col: 0xffa040, hint: 'Fire bowls burn out fast. Wind fans a lit bowl and carries its flame to the bowls downwind.' },
};
export class Charge {
  constructor(kind, pos, hold, scene) {
    this.kind = kind; this.pos = pos.clone(); this.hold = hold; this.lit = false; this.t = 0; this.life = 0; this.top = pos.clone().setY(pos.y + (kind === 'water' ? 1 : kind === 'bowl' ? 1.5 : 2.3)); this.light = kind === 'fire' || kind === 'bowl' ? 7.5 : 0;
    const g = new THREE.Group(); g.position.copy(pos); const mat = stoneMat(), add = (geo, m, y) => { const o = new THREE.Mesh(geo, m); o.position.y = y; o.castShadow = true; o.receiveShadow = true; g.add(o); return o; };
    if (kind === 'fire') { add(new THREE.CylinderGeometry(0.22, 0.3, 2.1, 6), patchLit(new THREE.MeshLambertMaterial({ color: 0x6b4a32 })), 1.05); this.cup = add(new THREE.CylinderGeometry(0.42, 0.22, 0.35, 8), patchLit(new THREE.MeshLambertMaterial({ color: 0x4a4658 })), 2.2); this.flame = glowSprite(0xffa040, 0.01, 1); this.flame.position.y = 2.6; g.add(this.flame); colliders.push({ x: pos.x, z: pos.z, r: 0.35, top: pos.y + 2.4 }); }
    if (kind === 'wind') { add(new THREE.CylinderGeometry(0.12, 0.16, 2.6, 6), patchLit(new THREE.MeshLambertMaterial({ color: 0x8a5f3c })), 1.3); this.wheel = new THREE.Group(); this.wheel.position.set(0, 2.6, 0.2); g.add(this.wheel); this.bladeMat = patchLit(new THREE.MeshLambertMaterial({ color: 0x9aa4b8, side: THREE.DoubleSide, flatShading: true })); for (let i = 0; i < 4; i++) { const b = new THREE.Mesh(new THREE.ConeGeometry(0.5, 1.3, 3), this.bladeMat); b.position.set(Math.cos(i * 1.571) * 0.6, Math.sin(i * 1.571) * 0.6, 0); b.rotation.z = i * 1.571 - 1.571; this.wheel.add(b); } colliders.push({ x: pos.x, z: pos.z, r: 0.25, top: pos.y + 2.6 }); }
    if (kind === 'water') { add(new THREE.CylinderGeometry(1.25, 1.05, 0.9, 10), mat, 0.45); this.water = add(new THREE.CylinderGeometry(1.02, 1.02, 0.1, 12), new THREE.MeshBasicMaterial({ color: 0x1d2a40 }), 0.85); this.water.castShadow = false; colliders.push({ x: pos.x, z: pos.z, r: 1.1, top: pos.y + 0.9 }); }
    if (kind === 'bowl') { add(new THREE.CylinderGeometry(0.45, 0.7, 1.1, 7), mat, 0.55); this.cup = add(new THREE.CylinderGeometry(0.95, 0.45, 0.45, 9), patchLit(new THREE.MeshLambertMaterial({ color: 0x4a4658, flatShading: true })), 1.3); this.flame = glowSprite(0xffa040, 0.01, 1); this.flame.position.y = 1.8; g.add(this.flame); colliders.push({ x: pos.x, z: pos.z, r: 0.8, top: pos.y + 1.5 }); }
    this.glow = glowSprite(KIND[kind].col, 0.01, 0.5); this.glow.position.y = this.top.y - pos.y; g.add(this.glow);
    scene.add(g); this.obj = g;
  }
  fill(G) { if (this.group.done) return false; const was = this.lit; this.lit = true; this.life = this.hold; if (!was) { sfx(this.kind === 'fire' || this.kind === 'bowl' ? 'ember' : this.kind === 'wind' ? 'windmill' : 'splash'); burst(this.top, { n: 18, color: KIND[this.kind].col, speed: 4, life: 0.6, size: 0.4 }); } this.group.check(G); return true; }
  out(G) { if (!this.lit || this.group.done) return; this.lit = false; this.life = 0; burst(this.top, { n: 14, color: 0x8a8a9a, speed: 3, life: 0.7, size: 0.45, up: 2 }); }
  update(dt, G) {
    this.t += dt; if (this.lit && !this.group.done && (this.life -= dt) <= 0) this.out(G);
    const k = this.lit ? (this.group.done ? 1 : Math.min(1, 0.35 + this.life / this.hold)) : 0, f = 1 + Math.sin(this.t * 13) * 0.1;
    if (this.flame) this.flame.scale.set(1.6 * k * f + 0.01, 2.3 * k * f + 0.01, 1);
    if (this.wheel) { this.wheel.rotation.z -= dt * (this.lit ? 6 + 10 * k : 0.2); this.bladeMat.color.setHex(this.lit ? 0xdff6ff : 0x9aa4b8); }
    if (this.water) { this.water.material.color.setHex(this.lit ? 0x4a8cff : 0x1d2a40); this.water.position.y = 0.55 + 0.3 * k; }
    this.glow.scale.setScalar(this.lit ? 3.5 + k * 2 : 0.01);
    if (this.lit && (this.kind === 'fire' || this.kind === 'bowl') && Math.random() < dt * 14) spawn(v3.set(this.top.x, this.top.y + 0.2, this.top.z), { x: (Math.random() - 0.5) * 0.4, y: 2 + Math.random() * 1.5, z: (Math.random() - 0.5) * 0.4 }, { color: 0xffb050, life: 0.6, size: 0.35, drag: 0.6 });
  }
  get radius() { return this.lit && this.light ? this.light : 0; }
}
export class ChargeGroup {
  constructor(id, charges, onSolve) { this.id = id; this.charges = charges; this.done = false; this.onSolve = onSolve; charges.forEach((c) => { c.group = this; }); }
  check(G) {
    if (this.done) return; const n = this.charges.filter((c) => c.lit).length;
    if (n === this.charges.length) { this.solve(G, false); return; }
    G.hintOnce('charge-' + this.charges[0].kind, KIND[this.charges[0].kind].hint, 8); if (n > 1) G.ui.objective(`${n} / ${this.charges.length}`, 2.5);
  }
  solve(G, quiet) { this.done = true; for (const c of this.charges) { c.lit = true; c.life = c.hold; } this.onSolve(G, quiet); }
}

// ---------- pressure plates: hold every plate down at once to open the cage ----------
export class Plate {
  constructor(pos, scene) {
    this.pos = pos.clone(); this.down = false; this.k = 0;
    const base = new THREE.Mesh(new THREE.CylinderGeometry(1.7, 1.9, 0.3, 10), stoneMat()); base.position.copy(pos).y += 0.1; base.receiveShadow = true; scene.add(base);
    this.mat = shiny({ color: 0x9aa0b8, emissive: 0x000000, roughness: 0.6, flatShading: true }); patchLit(this.mat);
    this.top = new THREE.Mesh(new THREE.CylinderGeometry(1.35, 1.4, 0.3, 10), this.mat); this.top.position.copy(pos).y += 0.35; this.top.castShadow = true; scene.add(this.top);
  }
  pressed(G) {
    const p = this.pos, near = (q, r = 1.6, dy = 1.5) => Math.hypot(q.x - p.x, q.z - p.z) < r && q.y > p.y - 0.6 && q.y < p.y + dy, pl = G.player;
    if (near(pl.pos) && (pl.grounded || pl.standingOn)) return true;
    for (const f of G.platforms) if (f.solid && f.mesh && Math.hypot(f.x - p.x, f.z - p.z) < f.r + 1 && f.top > p.y - 0.5 && (f.base ?? f.bottom) < p.y + 1) return true; // a stone pillar holds it down
    for (const g of G.gloomlings) if (!g.dead && near(g.pos, 1.8)) return true;                // so does anything that wanders onto it
    for (const c of G.critters || []) if (c.heavy && near(c.pos, 1.8)) return true;
    return false;
  }
  update(dt, G, solved) {
    const was = this.down; this.down = solved || this.pressed(G); if (this.down !== was && !solved) sfx(this.down ? 'clang' : 'ui');
    this.k += ((this.down ? 1 : 0) - this.k) * Math.min(1, dt * 10); this.top.position.y = this.pos.y + 0.35 - this.k * 0.22; this.mat.emissive.setHex(this.down ? 0x5a3a10 : 0x000000);
  }
}
export class PlateSet {
  constructor(id, plates, cagePos, scene, onSolve) {
    this.id = id; this.plates = plates; this.done = false; this.onSolve = onSolve; this.hinted = false;
    const g = new THREE.Group(); g.position.copy(cagePos); const bar = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a4658 }));
    for (let i = 0; i < 8; i++) { const a = i / 8 * 6.283, m = new THREE.Mesh(new THREE.CylinderGeometry(0.09, 0.09, 2.6, 5), bar); m.position.set(Math.cos(a) * 1.05, 1.3, Math.sin(a) * 1.05); m.castShadow = true; g.add(m); }
    const lid = new THREE.Mesh(new THREE.ConeGeometry(1.35, 0.8, 8), bar); lid.position.y = 2.9; lid.castShadow = true; g.add(lid);
    const ring = new THREE.Mesh(new THREE.CylinderGeometry(1.3, 1.4, 0.25, 10), stoneMat()); ring.position.y = 0.12; g.add(ring);
    scene.add(g); this.cage = g; this.col = { x: cagePos.x, z: cagePos.z, r: 1.2, top: cagePos.y + 3.2 }; colliders.push(this.col); this.lift = 0;
  }
  solve(G, quiet) { this.done = true; const i = colliders.indexOf(this.col); if (i >= 0) colliders.splice(i, 1); if (quiet) this.cage.visible = false; else { sfx('terra'); G.shake(0.3); } this.onSolve(G, quiet); }
  update(dt, G) {
    for (const p of this.plates) p.update(dt, G, this.done);
    if (this.done) { if (this.cage.visible) { this.lift += dt; this.cage.position.y += dt * 4; if (this.lift > 1.6) this.cage.visible = false; } return; }
    const n = this.plates.filter((p) => p.down).length;
    if (n && !this.hinted && this.cage.position.distanceTo(G.player.pos) < 40) { this.hinted = true; /* only when you are there to see it */ G.hintOnce('plates', 'The cage only opens while every plate is held down, and you can only stand on one. Is there something heavy nearby that you could push?', 9); }
    if (n === this.plates.length) this.solve(G, false);
  }
}

// ---------- gloom nests: a knot of dark that keeps spawning gloomlings until it is burned away ----------
export class GloomNest {
  constructor(id, isle, pos, scene) {
    this.id = id; this.isle = isle; this.pos = pos.clone(); this.hp = 8; this.dead = false; this.t = 0; this.spawnT = 3; this.kids = []; this.hitT = 0; this.soak = 0;
    const g = new THREE.Group(); g.position.copy(pos); this.mat = new THREE.MeshLambertMaterial({ color: 0x1a1426, emissive: 0x2a1450, flatShading: true });
    for (let i = 0; i < 7; i++) { const m = new THREE.Mesh(new THREE.IcosahedronGeometry(0.9 + (i % 3) * 0.3, 0), this.mat); const a = i * 2.4; m.position.set(Math.cos(a) * 1.1, 0.6 + (i % 4) * 0.5, Math.sin(a) * 1.1); m.castShadow = true; g.add(m); }
    this.core = glowSprite(0x8a5cf0, 3, 0.7); this.core.position.y = 1.6; g.add(this.core);
    const aura = glowSprite(0x000000, 9, 0.5); aura.material.blending = THREE.NormalBlending; aura.position.y = 1.4; g.add(aura);
    scene.add(g); this.obj = g; this.col = { x: pos.x, z: pos.z, r: 1.8, top: pos.y + 2.6 }; colliders.push(this.col); this.top = pos.clone().setY(pos.y + 1.6);
  }
  damage(n, G) {
    if (this.dead) return; if (this.soak > 0) n += 1; this.hp -= n; this.hitT = 0.25; sfx('hit'); burst(this.top, { n: 16, color: 0xb9a2ff, speed: 5, life: 0.5, size: 0.5 });
    G.hintOnce('nest', 'This is a gloom nest. Burn it before it fills the island with gloomlings. Soak it with water first and the fire does more damage.', 9);
    if (this.hp <= 0) this.kill(G, false);
  }
  kill(G, quiet) {
    this.dead = true; this.obj.visible = false; const i = colliders.indexOf(this.col); if (i >= 0) colliders.splice(i, 1);
    for (const k of this.kids) if (!k.dead) k.die(G, !quiet);
    if (!quiet) { sfx('pop'); sfx('brazier'); G.shake(0.4); burst(this.top, { n: 80, color: 0x6a4fb0, speed: 9, life: 1, size: 0.7 }); burst(this.top, { n: 40, color: 0xfff0a8, speed: 5, life: 1.2, size: 0.5, up: 3 }); }
    G.quests.solve(this.id, quiet);
  }
  update(dt, G) {
    if (this.dead) return; this.t += dt; this.hitT -= dt; this.soak = Math.max(0, this.soak - dt);
    const s = 1 + Math.sin(this.t * 3) * 0.06; this.obj.scale.set(s, 1 / s, s); this.mat.emissive.setHex(this.hitT > 0 ? 0xffffff : this.soak > 0 ? 0x24407a : 0x2a1450); this.core.scale.setScalar(2.6 + Math.sin(this.t * 5) * 0.4);
    const pl = G.player.pos, d = Math.hypot(pl.x - this.pos.x, pl.z - this.pos.z);
    this.kids = this.kids.filter((k) => !k.dead);
    if (d < 18 && Math.abs(pl.y - this.pos.y) < 12 && this.kids.length < 3 && !G.awakeAt(this.pos.x, this.pos.z) && !G.inLight(pl.x, pl.z) && (this.spawnT -= dt) <= 0) {
      this.spawnT = 6.5; const a = Math.random() * 6.283, g = new Gloomling(new THREE.Vector3(this.pos.x + Math.cos(a) * 2.6, this.pos.y, this.pos.z + Math.sin(a) * 2.6), G.scene, this.isle);
      g.reward = 1; g.add = true; g.vel.set(Math.cos(a) * 3, 7, Math.sin(a) * 3); g.air = true; G.gloomlings.push(g); this.kids.push(g); burst(g.pos.clone().setY(g.pos.y + 1), { n: 16, color: 0x6a4fb0, speed: 4, life: 0.6, size: 0.5 });
    }
    if (d < 40 && Math.random() < dt * 4) spawn(v3.set(this.pos.x + (Math.random() - 0.5) * 3, this.pos.y + 2.5, this.pos.z + (Math.random() - 0.5) * 3), { x: 0, y: 1.2, z: 0 }, { color: 0x5a3fa0, life: 1.2, size: 0.5 });
  }
}

// ---------- ring runs: touch the start stone, then fly through every ring before the time runs out ----------
const ringGeo = new THREE.TorusGeometry(2.2, 0.16, 6, 24);
export class RingRun {
  constructor(id, start, rings, limit, scene) {
    this.id = id; this.start = start.clone(); this.limit = limit; this.on = false; this.i = 0; this.t = 0;
    const st = new THREE.Mesh(new THREE.CylinderGeometry(0.9, 1.1, 1.1, 6), stoneMat()); st.position.copy(start).y += 0.55; st.castShadow = true; scene.add(st); colliders.push({ x: start.x, z: start.z, r: 0.9, top: start.y + 1.1 });
    this.gem = new THREE.Mesh(new THREE.OctahedronGeometry(0.4, 0), new THREE.MeshBasicMaterial({ color: 0xffd27a })); this.gem.position.copy(start).y += 1.7; scene.add(this.gem); this.gem.add(glowSprite(0xffd27a, 2.6, 0.6));
    this.rings = rings.map((r, k) => {
      const m = new THREE.Mesh(ringGeo, new THREE.MeshBasicMaterial({ color: 0xffd27a, transparent: true, opacity: 0.25, blending: THREE.AdditiveBlending, depthWrite: false })); m.position.copy(r);
      const nx = rings[k + 1] || r, pv = rings[k - 1] || start; m.lookAt(v3.set(nx.x - pv.x + r.x, r.y, nx.z - pv.z + r.z)); m.visible = false; scene.add(m); return m;
    });
  }
  begin(G) { this.on = true; this.i = 0; this.t = 0; sfx('combo'); this.show(); G.ui.objective(`Ring run &nbsp; 0 / ${this.rings.length} &nbsp; ${this.limit.toFixed(0)} s`, 3); }
  show() { this.rings.forEach((m, k) => { m.visible = this.on && k >= this.i; m.material.opacity = k === this.i ? 0.95 : 0.22; m.scale.setScalar(k === this.i ? 1 : 0.7); }); }
  stop(G, won) {
    this.on = false; this.show();
    if (won) { const best = G.state.runBest[this.id]; if (!best || this.t < best) G.state.runBest[this.id] = +this.t.toFixed(1); G.ui.objective(`Ring run done in ${this.t.toFixed(1)} s` + (best ? ` &nbsp; best ${Math.min(best, this.t).toFixed(1)} s` : ''), 6); G.quests.solve(this.id, false); }
    else { sfx('fall'); G.ui.objective('Out of time. Touch the start stone to try again.', 5); }
  }
  update(dt, G) {
    this.gem.rotation.y += dt * 2; this.gem.position.y = this.start.y + 1.7 + Math.sin(G.time * 2) * 0.15; if (!this.on) return;
    this.t += dt; const r = this.rings[this.i], pl = G.player.pos; r.rotation.z += dt;
    if (Math.hypot(pl.x - r.position.x, pl.y + 0.9 - r.position.y, pl.z - r.position.z) < 2.6) {
      sfx('mote'); sfx('chime'); burst(r.position, { n: 30, color: 0xffd27a, speed: 6, life: 0.7, size: 0.4 }); this.i++; this.show();
      if (this.i >= this.rings.length) return this.stop(G, true);
    }
    const left = this.limit - this.t; if ((G.time * 10 | 0) !== (this.lastShown | 0)) { this.lastShown = G.time * 10; G.ui.objective(`Ring ${this.i} / ${this.rings.length} &nbsp; ${Math.max(0, left).toFixed(1)} s`, 1); }
    if (left <= 0) this.stop(G, false);
  }
}

// ---------- climbs: reach the top of something to free its blossom ----------
export class Summit {
  constructor(id, pos, r) { this.id = id; this.pos = pos.clone(); this.r = r; this.done = false; }
  update(dt, G) { if (this.done) return; const pl = G.player; if ((pl.grounded || pl.standingOn) && Math.hypot(pl.pos.x - this.pos.x, pl.pos.z - this.pos.z) < this.r && Math.abs(pl.pos.y - this.pos.y) < 1) { this.done = true; G.quests.solve(this.id, false); } }
}

// ---------- kindling: a heap that burns for a while; its hot air carries you up ----------
export class Kindling {
  constructor(pos, rise, scene) {
    this.pos = pos.clone(); this.rise = rise; this.t = 0; this.burn = 0;
    const g = new THREE.Group(); g.position.copy(pos); const wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x6b4a32, flatShading: true }));
    for (let i = 0; i < 9; i++) { const a = i * 0.7, m = new THREE.Mesh(new THREE.CylinderGeometry(0.11, 0.14, 1.9, 5), wood); m.position.set(Math.cos(a) * 0.5, 0.45 + (i % 3) * 0.12, Math.sin(a) * 0.5); m.rotation.set(Math.sin(a) * 1.2, a, Math.cos(a) * 1.2); m.castShadow = true; g.add(m); }
    const ring = new THREE.Mesh(new THREE.TorusGeometry(1.3, 0.28, 5, 10), stoneMat()); ring.rotation.x = Math.PI / 2; ring.position.y = 0.12; g.add(ring);
    this.flame = glowSprite(0xffa040, 0.01, 1); this.flame.position.y = 1.4; g.add(this.flame);
    scene.add(g); this.obj = g; this.top = pos.clone().setY(pos.y + 1);
  }
  get lit() { return this.burn > 0; }
  get radius() { return this.burn > 0 ? 8 : 0; }
  ignite(G) { const was = this.burn > 0; this.burn = 9; if (!was) { sfx('burn'); burst(this.top, { n: 26, color: 0xffa040, speed: 5, life: 0.7, size: 0.5, up: 3 }); G.hintOnce('kindling', 'Hot air rises. Jump into the column above the fire and ride it up.', 8); } return !was; }
  douse() { if (this.burn <= 0) return false; this.burn = 0; burst(this.top, { n: 14, color: 0x8a8a9a, speed: 3, life: 0.7, size: 0.45, up: 2 }); return true; }
  update(dt, G) {
    this.t += dt; this.burn = Math.max(0, this.burn - dt); const k = Math.min(1, this.burn / 1.5), f = 1 + Math.sin(this.t * 11) * 0.12;
    this.flame.scale.set(3 * k * f + 0.01, 4.2 * k * f + 0.01, 1); if (!this.burn) return;
    if (Math.random() < dt * 30) spawn(v3.set(this.pos.x + (Math.random() - 0.5) * 1.4, this.pos.y + 1, this.pos.z + (Math.random() - 0.5) * 1.4), { x: (Math.random() - 0.5) * 0.6, y: 5 + Math.random() * 4, z: (Math.random() - 0.5) * 0.6 }, { color: Math.random() < 0.5 ? 0xffb050 : 0xffe0a0, life: 0.9, size: 0.35, drag: 0.4 });
    const pl = G.player; if (Math.hypot(pl.pos.x - this.pos.x, pl.pos.z - this.pos.z) < 2.3 && pl.pos.y > this.pos.y + 0.8 && pl.pos.y < this.pos.y + this.rise) pl.lift = Math.max(pl.lift, 10); // hot air rises
  }
}

// ---------- saplings: water makes them shoot up into leafy steps for a while; fire withers them ----------
export class Sapling {
  constructor(pos, h, scene, G) {
    this.pos = pos.clone(); this.h = h; this.k = 0; this.life = 0; this.top = pos.clone().setY(pos.y + 0.8);
    const g = new THREE.Group(); g.position.copy(pos); this.stem = new THREE.Mesh(new THREE.CylinderGeometry(0.14, 0.22, 1, 6), patchLit(new THREE.MeshLambertMaterial({ color: 0x7a5a3a }))); this.stem.geometry.translate(0, 0.5, 0); this.stem.castShadow = true; g.add(this.stem);
    this.leafMat = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a8a6a, flatShading: true })); this.pad = new THREE.Group(); g.add(this.pad);
    for (let i = 0; i < 5; i++) { const a = i / 5 * 6.283, m = new THREE.Mesh(new THREE.SphereGeometry(0.75, 7, 4), this.leafMat); m.scale.set(1, 0.28, 0.6); m.position.set(Math.cos(a) * 0.75, 0, Math.sin(a) * 0.75); m.rotation.y = -a; m.castShadow = true; this.pad.add(m); }
    scene.add(g); this.obj = g; this.plat = { x: pos.x, z: pos.z, r: 1.45, top: pos.y + 0.6, bottom: pos.y + 0.1, solid: false, mesh: g }; G.platforms.push(this.plat); this.set(0);
  }
  get grown() { return this.life > 0; }
  set(k) { const y = 0.6 + (this.h - 0.6) * k; this.stem.scale.set(1, y, 1); this.pad.position.y = y; this.pad.scale.setScalar(0.45 + 0.55 * k); this.plat.top = this.pos.y + y + 0.12; this.plat.bottom = this.plat.top - 0.6; this.plat.solid = k > 0.15; this.top.y = this.pos.y + y; }
  water(G) { const was = this.life > 0; this.life = 30; if (!was) { sfx('pop'); burst(this.top, { n: 22, color: 0x9be87a, speed: 4, life: 0.6, size: 0.4, up: 2 }); G.hintOnce('sapling', 'Thirsty saplings shoot up when watered, but only for a while. Fire withers them.', 8); } return true; }
  wither() { if (this.life <= 0) return false; this.life = 0; burst(this.top, { n: 16, color: 0xa08050, speed: 3, life: 0.7, size: 0.4 }); return true; }
  update(dt) { if (this.life > 0) this.life -= dt; const want = this.life > 0 ? 1 : 0; this.k += (want - this.k) * Math.min(1, dt * (want ? 3 : 1.2)); this.set(this.k); this.leafMat.color.setHex(this.life > 0 ? (this.life < 5 ? 0xb8b060 : 0x6fbf4a) : 0x8a8a6a); }
}

// ---------- boulders: wind pushes them; anything heavy holds a plate ----------
export class Boulder {
  constructor(pos, home, scene, G) {
    this.pos = pos.clone(); this.start = pos.clone(); this.home = home.clone(); this.vel = new THREE.Vector3(); this.r = 1.05;
    const geo = new THREE.DodecahedronGeometry(1.15, 0); { const pa = geo.attributes.position; for (let i = 0; i < pa.count; i++) pa.setY(i, pa.getY(i) * 0.82); geo.computeVertexNormals(); }
    this.mesh = new THREE.Mesh(geo, patchLit(new THREE.MeshLambertMaterial({ color: 0x9a92a6, flatShading: true }))); this.mesh.castShadow = true; this.mesh.receiveShadow = true; scene.add(this.mesh);
    this.plat = { x: pos.x, z: pos.z, r: this.r, top: pos.y + 1.8, base: pos.y, bottom: pos.y, solid: true, mesh: this.mesh }; G.platforms.push(this.plat); this.place();
  }
  push(fx, fz) { this.vel.set(fx * 9, 0, fz * 9); sfx('terra'); }
  place() { const gy = groundAt(this.pos.x, this.pos.z, this.pos.y + 2); if (gy > -1e8) this.pos.y = gy; this.mesh.position.set(this.pos.x, this.pos.y + 0.9, this.pos.z); Object.assign(this.plat, { x: this.pos.x, z: this.pos.z, top: this.pos.y + 1.8, base: this.pos.y, bottom: this.pos.y }); }
  update(dt, G) {
    const sp = Math.hypot(this.vel.x, this.vel.z); if (sp < 0.05) return;
    const nx = this.pos.x + this.vel.x * dt, nz = this.pos.z + this.vel.z * dt, ny = groundAt(nx, nz, this.pos.y + 2);
    const blocked = ny < -1e8 || ny > this.pos.y + 1 || distToEdge(nx, nz) < 3 || Math.hypot(nx - this.home.x, nz - this.home.z) > 15 || colliders.some((c) => !c.camOnly && c.top > this.pos.y + 0.5 && (nx - c.x) ** 2 + (nz - c.z) ** 2 < (c.r + this.r) ** 2);
    if (blocked) { this.vel.multiplyScalar(-0.2); if (Math.hypot(this.vel.x, this.vel.z) < 0.6) this.vel.set(0, 0, 0); return; }
    this.pos.x = nx; this.pos.z = nz; this.mesh.rotation.x += this.vel.z * dt / this.r; this.mesh.rotation.z -= this.vel.x * dt / this.r;
    for (const ps of G.quests.plates) for (const pl of ps.plates) if (Math.hypot(pl.pos.x - this.pos.x, pl.pos.z - this.pos.z) < 1.2 && sp < 8) { this.vel.multiplyScalar(0.2); sfx('clang'); } // a plate is a shallow socket: a slow boulder settles in it
    this.vel.multiplyScalar(Math.max(0, 1 - dt * 2.2)); if (sp < 0.4) this.vel.set(0, 0, 0); this.place();
    if (Math.random() < dt * 20) spawn(v3.set(this.pos.x, this.pos.y + 0.1, this.pos.z), { x: (Math.random() - 0.5) * 2, y: 1, z: (Math.random() - 0.5) * 2 }, { color: 0xd9c9a8, life: 0.5, size: 0.35 });
  }
}

// ---------- the layout of every challenge ----------
export class Quests {
  constructor(G) {
    this.G = G; const s = G.scene; this.blossoms = {}; this.groups = []; this.plates = []; this.nests = []; this.runs = []; this.charges = []; this.summits = []; this.kindling = []; this.saplings = []; this.boulders = [];
    const B = (id, isle, pos) => { this.blossoms[id] = new Blossom(id, isle, pos, s); };
    const C = (kind, id, lx, lz, hold) => { const c = new Charge(kind, P(id, lx, lz), hold, s); this.charges.push(c); return c; };
    const group = (id, isle, list, bpos) => { B(id, isle, bpos); this.groups.push(new ChargeGroup(id, list, (g, q) => this.solve(id, q))); };
    const plates = (id, isle, spots, cage) => { B(id, isle, cage.clone().setY(cage.y + 1.3)); this.plates.push(new PlateSet(id, spots.map(([i, x, z]) => new Plate(P(i, x, z), s)), cage, s, (g, q) => this.solve(id, q))); };
    const nest = (id, isle, pos) => { B(id, isle, pos.clone().setY(pos.y + 1.4)); this.nests.push(new GloomNest(id, isle, pos, s)); };
    const run = (id, isle, start, rings, limit) => { B(id, isle, start.clone().setY(start.y + 3.2)); this.runs.push(new RingRun(id, start, rings, limit, s)); };
    const R = (id, lx, lz, up) => P(id, lx, lz, up);
    // Emberfall
    group('main-torch', 'main', [C('fire', 'main', 34, -2, 9), C('fire', 'main', 42, -14, 9), C('fire', 'main', 28, -18, 9)], P('main', 35, -11, 1.4));
    plates('main-plates', 'main', [['main', -30, 20], ['main', -38, 10]], P('main', -42, 22));
    this.boulders.push(new Boulder(P('main', -26, 14), P('main', -30, 18), s, G)); // wind rolls it onto one plate and you stand on the other: the Terra wisp waits two isles further on
    run('main-run', 'main', P('main', -10, 8), [R('main', -16, 2, 1.6), R('main', -20, -4, 2.2), R('main', -26, -8, 3), R('main', -34, -12, 1.5), R('main', -40, -4, 2), R('main', -34, 6, 2), R('main', -22, 10, 2)], 18);
    // Mistmere
    group('mist-wheel', 'mist', [C('wind', 'mist', 30, 4, 7), C('wind', 'mist', 37, 14, 7), C('wind', 'mist', 26, 18, 7)], P('mist', 31, 12, 1.4));
    nest('mist-nest', 'mist', P('mist', 4, -36));
    group('mist-basin', 'mist', [C('water', 'mist', -32, -12, 9), C('water', 'mist', -28, -24, 9), C('water', 'mist', -38, -22, 9)], P('mist', -33, -19, 1.4));
    // Galecrest
    run('gale-run', 'gale', P('gale', 26, -12), [R('gale', 16, -14, 1.6), R('gale', 4, -14, 2), R('gale', -7, -9, 6), R('gale', -7, -9, 13), R('gc1', 0, 0, 5), R('gale', -24, -4, 6), R('gale', -16, 6, 2)], 26);
    plates('gale-plates', 'gale', [['gale', -18, 24], ['gale', -30, 6]], P('gale', -32, 20));
    // Duskmoor
    group('dusk-torch', 'dusk', [C('fire', 'dusk', -30, 24, 12), C('fire', 'dusk', -20, 20, 12), C('fire', 'dusk', -26, 33, 12)], P('dusk', -25, 26, 1.4));
    nest('dusk-nest', 'dusk', P('dusk', 22, -28));
    // Hushpeak
    group('hush-mix', 'hush', [C('fire', 'hush', 22, 4, 10), C('water', 'hush', 27, 13, 10), C('fire', 'hush', 17, 17, 10), C('wind', 'hush', 12, 8, 10)], P('hush', 20, 11, 1.4));
    run('hush-run', 'hush', P('hush', -24, 8), [R('hush', -18, 18, 1.6), R('hush', -4, 26, 1.8), R('hush', 12, 24, 2), R('hush', 24, 12, 2.4), R('hush', 26, -6, 2), R('hush', 14, -22, 2), R('hush', -6, -26, 2), R('hush', -22, -14, 2)], 34);

    // ----- places in the wider islands -----
    const stone = stoneMat(), slab = (x, y, z, r, h, rot) => { const m = new THREE.Mesh(new THREE.BoxGeometry(r * 1.9, h, r * 1.9), stone); m.position.set(x, y - h / 2, z); m.rotation.y = rot; m.castShadow = true; m.receiveShadow = true; s.add(m); const pf = { x, z, r, top: y, bottom: y - h, solid: true, mesh: m }; G.platforms.push(pf); return pf; };
    const summit = (id, isle, pos, r) => { B(id, isle, pos.clone().setY(pos.y + 1.3)); this.summits.push(new Summit(id, pos, r)); };
    // Emberfall: the old watchtower. Its lower stair has fallen; burn the kindling and ride the hot air to the first ledge.
    { const T = P('main', -14, -28), a0 = Math.atan2(28, 14), H = 13, by = T.y;
      const geo = new THREE.CylinderGeometry(2.5, 2.9, H + 2, 10, 6); geo.translate(0, (H + 2) / 2 - 2, 0);
      { const pa = geo.attributes.position; for (let i = 0; i < pa.count; i++) { const x = pa.getX(i), y = pa.getY(i), z = pa.getZ(i), k = 1 + Math.sin(x * 4.1 + y * 1.7) * 0.04 + Math.sin(z * 3.3 - y * 2.2) * 0.04; pa.setX(i, x * k); pa.setZ(i, z * k); } geo.computeVertexNormals(); }
      const tw = new THREE.Mesh(geo, patchLit(new THREE.MeshLambertMaterial({ color: 0x8a8292, flatShading: true }))); tw.position.set(T.x, by, T.z); tw.userData.look = 'brick'; tw.castShadow = true; tw.receiveShadow = true; s.add(tw);
      for (let i = 0; i < 10; i++) { if (i === 3 || i === 7) continue; const a = i / 10 * 6.283, m = new THREE.Mesh(new THREE.BoxGeometry(0.9, 0.8, 0.6), stone); m.position.set(Math.cos(a) * 2.25, H + 0.4, Math.sin(a) * 2.25); m.rotation.y = -a; m.castShadow = true; tw.add(m); }
      G.platforms.push({ x: T.x, z: T.z, r: 2.7, top: by + H, bottom: by - 2, solid: true, mesh: tw }); colliders.push({ x: T.x, z: T.z, r: 2.6, top: by + H, camOnly: true });
      for (let k = 0; k < 6; k++) { const a = a0 + 0.55 + k * 0.87; slab(T.x + Math.cos(a) * 4.1, by + 6 + k * 1.2, T.z + Math.sin(a) * 4.1, 1.4, 0.55, -a); }
      for (let k = 0; k < 3; k++) { const a = a0 + 0.4 - k * 0.6, r = 4.6 + k * 0.7, m = new THREE.Mesh(new THREE.BoxGeometry(1.6, 0.5, 1.4), stone); const gx = T.x + Math.cos(a) * r, gz = T.z + Math.sin(a) * r; m.position.set(gx, groundAt(gx, gz, by + 4) + 0.2, gz); m.rotation.set(0.2 * k, a, 0.3); m.castShadow = true; s.add(m); } // the fallen stair
      const kp = new THREE.Vector3(T.x + Math.cos(a0 + 0.35) * 6.4, 0, T.z + Math.sin(a0 + 0.35) * 6.4); kp.y = groundAt(kp.x, kp.z, by + 4); this.kindling.push(new Kindling(kp, by + 7.8 - kp.y, s));
      summit('main-tower', 'main', new THREE.Vector3(T.x, by + H, T.z), 2.6); }
    // Mistmere: the thirsty grove. Water the saplings and they rise into steps up the old tree.
    { const TR = P('mist', -14, -27), C0 = P('mist', 0, 0), u = new THREE.Vector3(C0.x - TR.x, 0, C0.z - TR.z).normalize(), side = new THREE.Vector3(-u.z, 0, u.x), H = 9;
      const trunk = new THREE.Mesh(new THREE.CylinderGeometry(0.95, 1.5, H + 1, 8), patchLit(new THREE.MeshLambertMaterial({ color: 0x6a4a30, flatShading: true }))); trunk.position.set(TR.x, TR.y + (H + 1) / 2 - 1, TR.z); trunk.castShadow = true; s.add(trunk);
      const leaf = patchLit(new THREE.MeshLambertMaterial({ color: 0x4f8f3e, flatShading: true }));
      for (let i = 0; i < 11; i++) { const a = i / 8 * 6.283 + (i > 7 ? 0.4 : 0), r = i === 0 ? 0 : i > 7 ? 1.4 : 2.5, up = i > 7 ? 1.1 : 0, m = new THREE.Mesh(new THREE.IcosahedronGeometry(i === 0 ? 2.4 : i > 7 ? 1.5 : 1.8, 1), leaf); m.scale.y = 0.5; m.position.set(TR.x + Math.cos(a) * r, TR.y + H - 0.75 - (i % 2) * 0.35 + up, TR.z + Math.sin(a) * r); m.castShadow = true; m.receiveShadow = true; s.add(m); }
      for (let i = 0; i < 4; i++) { const a = i * 1.57 + 0.5, br = new THREE.Mesh(new THREE.CylinderGeometry(0.18, 0.32, 3.2, 5), trunk.material); br.position.set(TR.x + Math.cos(a) * 1.1, TR.y + H - 2.4, TR.z + Math.sin(a) * 1.1); br.rotation.set(Math.sin(a) * 0.7, 0, -Math.cos(a) * 0.7); s.add(br); }
      G.platforms.push({ x: TR.x, z: TR.z, r: 3, top: TR.y + H, bottom: TR.y + H - 1.2, solid: true }); colliders.push({ x: TR.x, z: TR.z, r: 1.2, top: TR.y + H - 1.3 });
      [6.9, 4.6, 2.3].forEach((h, k) => { const d = 4.4 + k * 3, q = TR.clone().addScaledVector(u, d).addScaledVector(side, k === 1 ? 0.9 : 0); q.y = groundAt(q.x, q.z, TR.y + 4); this.saplings.push(new Sapling(q, h + (TR.y - q.y), s, G)); });
      summit('mist-grove', 'mist', new THREE.Vector3(TR.x, TR.y + H, TR.z), 2.8); }
    // Galecrest: the tumbled stones. Wind pushes the boulders; a boulder holds a plate down.
    { const home = P('gale', -18, -21); plates('gale-boulders', 'gale', [['gale', -23, -26], ['gale', -12, -27]], P('gale', -17.5, -22));
      this.boulders.push(new Boulder(P('gale', -23, -19), home, s, G), new Boulder(P('gale', -12, -20), home, s, G)); }
    // Duskmoor: the fire bowls. They burn out fast; wind carries a flame from bowl to bowl, but only downwind.
    group('dusk-bowls', 'dusk', [C('bowl', 'dusk', 10, 8, 5), C('bowl', 'dusk', 14, 8, 5), C('bowl', 'dusk', 18, 8, 5), C('bowl', 'dusk', 18, 12, 5), C('bowl', 'dusk', 18, 16, 5)], P('dusk', 13, 13, 1.4));
    this.all = Object.values(this.blossoms);
  }
  // Called from boot once the save is loaded.
  restore() {
    const st = this.G.state; for (const id in this.blossoms) if (st.blossoms[id]) this.blossoms[id].take();
    for (const g of this.groups) if (st.solved[g.id]) g.solve(this.G, true);
    for (const p of this.plates) if (st.solved[p.id]) p.solve(this.G, true);
    for (const n of this.nests) if (st.solved[n.id]) n.kill(this.G, true);
    for (const m of this.summits) if (st.solved[m.id]) m.done = true;
  }
  solve(id, quiet) {
    const G = this.G, st = G.state, b = this.blossoms[id]; if (!quiet && !st.solved[id]) { st.solved[id] = 1; G.ui.banner('a trial is solved', 'Heart Blossom', 'Something pink has opened nearby'); G.save(); }
    st.solved[id] = 1; if (b && !st.blossoms[id]) b.show(quiet);
  }
  onBlossom(b) {
    const G = this.G, st = G.state; if (b.taken) return; b.take(); st.blossoms[b.id] = 1; const n = this.count();
    sfx('spark'); sfx('wisp'); burst(b.pos, { n: 70, color: 0xff9ec4, speed: 8, life: 1.2, size: 0.6 }); G.addMotes(10);
    if (n % BLOSSOMS_PER_HEART === 0) { st.maxHp += 1; G.player.maxHp = st.maxHp; G.player.hp = st.maxHp; G.ui.banner('heart blossoms', `${n} of ${this.all.length}`, 'One more heart'); }
    else G.ui.hint(`Heart blossom &nbsp; ${n} / ${this.all.length} &nbsp;&middot;&nbsp; ${BLOSSOMS_PER_HEART - n % BLOSSOMS_PER_HEART} more for a new heart`, 6);
    G.save();
  }
  count() { return Object.keys(this.G.state.blossoms).length; }
  countOn(isle) { return [this.all.filter((b) => b.isle === isle && b.taken).length, this.all.filter((b) => b.isle === isle).length]; }
  // What spells touch. Each returns true if it hit something.
  fireAt(pos, r, dmg) {
    let hit = false;
    for (const c of this.charges) if (!c.group.done && c.top.distanceTo(pos) < r + 1.3) { if (c.kind === 'fire' || c.kind === 'bowl') { if (c.fill(this.G)) hit = true; } else if (c.kind === 'water' && c.lit) { c.out(this.G); hit = true; } } // fire boils a basin dry
    for (const k of this.kindling) if (k.top.distanceTo(pos) < r + 1.6 && k.ignite(this.G)) hit = true;
    for (const p of this.saplings) if (p.top.distanceTo(pos) < r + 1.4 && p.wither()) hit = true;
    if (dmg) for (const n of this.nests) if (!n.dead && n.top.distanceTo(pos) < r + 2) { n.damage(dmg, this.G); hit = true; }
    return hit;
  }
  waterAt(pos, r) {
    let hit = false; const near = (q, rr) => Math.hypot(q.x - pos.x, q.z - pos.z) < rr && Math.abs(q.y - pos.y) < 5;
    for (const c of this.charges) if (!c.group.done && near(c.pos, r + 1.2)) { if (c.kind === 'water') { if (c.fill(this.G)) hit = true; } else if ((c.kind === 'fire' || c.kind === 'bowl') && c.lit) { c.out(this.G); hit = true; } }
    for (const n of this.nests) if (!n.dead && near(n.pos, r + 2)) { n.soak = 6; hit = true; }
    for (const k of this.kindling) if (near(k.pos, r + 1.5) && k.douse()) hit = true;
    for (const p of this.saplings) if (near(p.pos, r + 1.5) && p.water(this.G)) hit = true;
    return hit;
  }
  // A gust: spins pinwheels and blows torches out, in a cone in front of the player.
  gust(pl, f) {
    for (const c of this.charges) { if (c.group.done) continue; const dx = c.pos.x - pl.pos.x, dz = c.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d > 12 || Math.abs(c.pos.y - pl.pos.y) > 6 || (d > 2.5 && (dx * f.x + dz * f.z) / d < 0.35)) continue; if (c.kind === 'wind') c.fill(this.G); else if (c.kind === 'fire') c.out(this.G); else if (c.kind === 'bowl' && c.lit) this.fan(c, f); }
    for (const b of this.boulders) { const dx = b.pos.x - pl.pos.x, dz = b.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 10 && Math.abs(b.pos.y - pl.pos.y) < 4 && (d < 2.5 || (dx * f.x + dz * f.z) / d > 0.5)) b.push(dx / d, dz / d); } // wind pushes boulders away from you
  }
  fan(from, f) { // a gust over a lit bowl carries its flame to every unlit bowl downwind, and on from those
    const q = [from]; while (q.length) { const c = q.shift(); for (const o of c.group.charges) { if (o.lit || o.kind !== 'bowl') continue; const dx = o.pos.x - c.pos.x, dz = o.pos.z - c.pos.z, d = Math.hypot(dx, dz); if (d < 9.5 && (dx * f.x + dz * f.z) / d > 0.8) { burst(o.top, { n: 20, color: 0xffb050, speed: 5, life: 0.5, size: 0.4 }); o.fill(this.G); q.push(o); } } }
  }
  // Extra things auto-aim may pick.
  targets(consider, wantFire, wantWater) {
    for (const c of this.charges) if (!c.group.done && !c.lit && ((wantFire && (c.kind === 'fire' || c.kind === 'bowl')) || (wantWater && c.kind === 'water'))) consider(c.top, c.kind === 'water' ? 0.35 : 0.05);
    if (wantFire) for (const k of this.kindling) if (!k.lit) consider(k.top, 0.05);
    if (wantWater) for (const p of this.saplings) if (!p.grown) consider(p.top, 0.3);
    if (wantFire) for (const n of this.nests) if (!n.dead) consider(n.top, 0.1);
  }
  lights() { return this.charges.filter((c) => c.light).concat(this.kindling); }
  // Does a flying spell hit one of these? (so it bursts there rather than flying through)
  solidHit(p) { return this.kindling.some((k) => k.top.distanceTo(p) < 1.6) || this.saplings.some((s) => s.top.distanceTo(p) < 1.5); }
  interact(pl) {
    for (const r of this.runs) if (!r.on && Math.hypot(pl.x - r.start.x, pl.z - r.start.z) < 2.6) { const best = this.G.state.runBest[r.id]; return { html: `<span class="btn x">X</span> Start the ring run` + (best ? ` &nbsp;(best ${best} s)` : ''), act: () => r.begin(this.G) }; }
    return null;
  }
  update(dt) {
    const G = this.G; for (const c of this.charges) c.update(dt, G); for (const p of this.plates) p.update(dt, G); for (const n of this.nests) n.update(dt, G); for (const r of this.runs) r.update(dt, G); for (const b of this.all) b.update(dt, G);
    for (const m of this.summits) m.update(dt, G); for (const k of this.kindling) k.update(dt, G); for (const p of this.saplings) p.update(dt); for (const b of this.boulders) b.update(dt, G);
  }
}

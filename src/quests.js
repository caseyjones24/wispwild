// Heart blossom challenges. Each island has a few small trials that use the same rules as everything else:
// fire lights torches (and wind blows them out), wind spins pinwheels, water fills basins (and douses torches),
// anything heavy holds a plate down, fire burns gloom nests. Solving one frees a heart blossom.
import * as THREE from 'three';
import { P, colliders } from './world.js';
import { patchLit } from './shaders.js';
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
};
export class Charge {
  constructor(kind, pos, hold, scene) {
    this.kind = kind; this.pos = pos.clone(); this.hold = hold; this.lit = false; this.t = 0; this.life = 0; this.top = pos.clone().setY(pos.y + (kind === 'water' ? 1 : 2.3)); this.light = kind === 'fire' ? 7.5 : 0;
    const g = new THREE.Group(); g.position.copy(pos); const mat = stoneMat(), add = (geo, m, y) => { const o = new THREE.Mesh(geo, m); o.position.y = y; o.castShadow = true; o.receiveShadow = true; g.add(o); return o; };
    if (kind === 'fire') { add(new THREE.CylinderGeometry(0.22, 0.3, 2.1, 6), patchLit(new THREE.MeshLambertMaterial({ color: 0x6b4a32 })), 1.05); this.cup = add(new THREE.CylinderGeometry(0.42, 0.22, 0.35, 8), patchLit(new THREE.MeshLambertMaterial({ color: 0x4a4658 })), 2.2); this.flame = glowSprite(0xffa040, 0.01, 1); this.flame.position.y = 2.6; g.add(this.flame); colliders.push({ x: pos.x, z: pos.z, r: 0.35, top: pos.y + 2.4 }); }
    if (kind === 'wind') { add(new THREE.CylinderGeometry(0.12, 0.16, 2.6, 6), patchLit(new THREE.MeshLambertMaterial({ color: 0x8a5f3c })), 1.3); this.wheel = new THREE.Group(); this.wheel.position.set(0, 2.6, 0.2); g.add(this.wheel); this.bladeMat = patchLit(new THREE.MeshLambertMaterial({ color: 0x9aa4b8, side: THREE.DoubleSide, flatShading: true })); for (let i = 0; i < 4; i++) { const b = new THREE.Mesh(new THREE.ConeGeometry(0.5, 1.3, 3), this.bladeMat); b.position.set(Math.cos(i * 1.571) * 0.6, Math.sin(i * 1.571) * 0.6, 0); b.rotation.z = i * 1.571 - 1.571; this.wheel.add(b); } colliders.push({ x: pos.x, z: pos.z, r: 0.25, top: pos.y + 2.6 }); }
    if (kind === 'water') { add(new THREE.CylinderGeometry(1.25, 1.05, 0.9, 10), mat, 0.45); this.water = add(new THREE.CylinderGeometry(1.02, 1.02, 0.1, 12), new THREE.MeshBasicMaterial({ color: 0x1d2a40 }), 0.85); this.water.castShadow = false; colliders.push({ x: pos.x, z: pos.z, r: 1.1, top: pos.y + 0.9 }); }
    this.glow = glowSprite(KIND[kind].col, 0.01, 0.5); this.glow.position.y = this.top.y - pos.y; g.add(this.glow);
    scene.add(g); this.obj = g;
  }
  fill(G) { if (this.group.done) return false; const was = this.lit; this.lit = true; this.life = this.hold; if (!was) { sfx(this.kind === 'fire' ? 'ember' : this.kind === 'wind' ? 'windmill' : 'splash'); burst(this.top, { n: 18, color: KIND[this.kind].col, speed: 4, life: 0.6, size: 0.4 }); } this.group.check(G); return true; }
  out(G) { if (!this.lit || this.group.done) return; this.lit = false; this.life = 0; burst(this.top, { n: 14, color: 0x8a8a9a, speed: 3, life: 0.7, size: 0.45, up: 2 }); }
  update(dt, G) {
    this.t += dt; if (this.lit && !this.group.done && (this.life -= dt) <= 0) this.out(G);
    const k = this.lit ? (this.group.done ? 1 : Math.min(1, 0.35 + this.life / this.hold)) : 0, f = 1 + Math.sin(this.t * 13) * 0.1;
    if (this.flame) this.flame.scale.set(1.6 * k * f + 0.01, 2.3 * k * f + 0.01, 1);
    if (this.wheel) { this.wheel.rotation.z -= dt * (this.lit ? 6 + 10 * k : 0.2); this.bladeMat.color.setHex(this.lit ? 0xdff6ff : 0x9aa4b8); }
    if (this.water) { this.water.material.color.setHex(this.lit ? 0x4a8cff : 0x1d2a40); this.water.position.y = 0.55 + 0.3 * k; }
    this.glow.scale.setScalar(this.lit ? 3.5 + k * 2 : 0.01);
    if (this.lit && this.kind === 'fire' && Math.random() < dt * 14) spawn(v3.set(this.top.x, this.top.y + 0.2, this.top.z), { x: (Math.random() - 0.5) * 0.4, y: 2 + Math.random() * 1.5, z: (Math.random() - 0.5) * 0.4 }, { color: 0xffb050, life: 0.6, size: 0.35, drag: 0.6 });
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
    this.mat = new THREE.MeshStandardMaterial({ color: 0x9aa0b8, emissive: 0x000000, roughness: 0.6, flatShading: true }); patchLit(this.mat);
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
    if (n && !this.hinted) { this.hinted = true; G.hintOnce('plates', 'The cage opens only while every plate is held down. You can only stand on one. What else is heavy?', 9); }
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
    G.hintOnce('nest', 'A gloom nest. Burn it away before it fills the isle with gloomlings. Soaking it first makes fire bite deeper.', 9);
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

// ---------- the layout of every challenge ----------
export class Quests {
  constructor(G) {
    this.G = G; const s = G.scene; this.blossoms = {}; this.groups = []; this.plates = []; this.nests = []; this.runs = []; this.charges = [];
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
    this.all = Object.values(this.blossoms);
  }
  // Called from boot once the save is loaded.
  restore() {
    const st = this.G.state; for (const id in this.blossoms) if (st.blossoms[id]) this.blossoms[id].take();
    for (const g of this.groups) if (st.solved[g.id]) g.solve(this.G, true);
    for (const p of this.plates) if (st.solved[p.id]) p.solve(this.G, true);
    for (const n of this.nests) if (st.solved[n.id]) n.kill(this.G, true);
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
    for (const c of this.charges) if (!c.group.done && c.top.distanceTo(pos) < r + 1.3) { if (c.kind === 'fire') { if (c.fill(this.G)) hit = true; } else if (c.kind === 'water' && c.lit) { c.out(this.G); hit = true; } } // fire boils a basin dry
    if (dmg) for (const n of this.nests) if (!n.dead && n.top.distanceTo(pos) < r + 2) { n.damage(dmg, this.G); hit = true; }
    return hit;
  }
  waterAt(pos, r) {
    let hit = false; const near = (q, rr) => Math.hypot(q.x - pos.x, q.z - pos.z) < rr && Math.abs(q.y - pos.y) < 5;
    for (const c of this.charges) if (!c.group.done && near(c.pos, r + 1.2)) { if (c.kind === 'water') { if (c.fill(this.G)) hit = true; } else if (c.kind === 'fire' && c.lit) { c.out(this.G); hit = true; } }
    for (const n of this.nests) if (!n.dead && near(n.pos, r + 2)) { n.soak = 6; hit = true; }
    return hit;
  }
  // A gust: spins pinwheels and blows torches out, in a cone in front of the player.
  gust(pl, f) {
    for (const c of this.charges) { if (c.group.done) continue; const dx = c.pos.x - pl.pos.x, dz = c.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d > 12 || Math.abs(c.pos.y - pl.pos.y) > 6 || (d > 2.5 && (dx * f.x + dz * f.z) / d < 0.35)) continue; if (c.kind === 'wind') c.fill(this.G); else if (c.kind === 'fire') c.out(this.G); }
  }
  // Extra things auto-aim may pick.
  targets(consider, wantFire, wantWater) {
    for (const c of this.charges) if (!c.group.done && !c.lit && ((wantFire && c.kind === 'fire') || (wantWater && c.kind === 'water'))) consider(c.top, c.kind === 'water' ? 0.35 : 0.05);
    if (wantFire) for (const n of this.nests) if (!n.dead) consider(n.top, 0.1);
  }
  lights() { return this.charges.filter((c) => c.light); }
  interact(pl) {
    for (const r of this.runs) if (!r.on && Math.hypot(pl.x - r.start.x, pl.z - r.start.z) < 2.6) { const best = this.G.state.runBest[r.id]; return { html: `<span class="btn x">X</span> Start the ring run` + (best ? ` &nbsp;(best ${best} s)` : ''), act: () => r.begin(this.G) }; }
    return null;
  }
  update(dt) {
    const G = this.G; for (const c of this.charges) c.update(dt, G); for (const p of this.plates) p.update(dt, G); for (const n of this.nests) n.update(dt, G); for (const r of this.runs) r.update(dt, G); for (const b of this.all) b.update(dt, G);
  }
}

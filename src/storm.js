// Stormcrest, the ninth world: a high slate isle in a sky full of weather. Its rule is clouds.
// Clouds are platforms you can stand on. Wind pushes them (a gust from on top sails the one you ride). Hot air from a lit
// fire bowl lifts a cloud above it; everywhere else they sink slowly back to where they rest. Water swells a cloud: three
// soakings make it a thundercloud for a while, which strikes the ground under it now and then (gloomlings beware, and so do
// you) and strikes any lightning rod it passes over. Fire dries a thundercloud out.
// Three lightning rods: east on a crag, north on a tall mesa, west on an islet across open sky. Struck, each wakes; three
// wake the Storm Heart (`heart16`). State key `storm` ({ rods: [0/1 x3], fires: [0/1 x3] }).
import * as THREE from 'three';
import { P, PW, groundAt, colliders, ISLANDS, STORM } from './world.js';
import { plant } from './flora.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Brazier, Gloomling, Gloomwing } from './entities.js';
import { placeNew } from './levels.js';
import { Blossom, Summit } from './quests.js';

const v3 = new THREE.Vector3(), THUNDER_SECS = 45, RISE = 3.2, SINK = 0.6, LIFT_H = 24, BOUND = 135, STRIKE_EVERY = 2.6;
// where things stand, in Stormcrest's design coordinates
const RODS = [{ x: 24, z: 10, h: 7 }, { x: 0, z: -30, h: 16 }, null]; // the west rod stands on the islet
const BOWLS = [[13, 16], [0, -19], [-30, 4]];
const CLOUDS = [[6, 22], [-8, -12], [-24, 14], [18, -8], [-14, 28]];

export class Storm {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.storm = st.storm || {}; const S = st.storm; S.rods = S.rods || [0, 0, 0]; S.fires = S.fires || [0, 0, 0];
    const I = this.isl = ISLANDS.find((i) => i.id === 'storm'); this.cy = I.cy; this.C = P('storm', 0, 0);
    const lv = (o) => { o.userData.level = 'storm'; s.add(o); return o; };
    const slate = patchLit(new THREE.MeshLambertMaterial({ color: 0x6a7080, flatShading: true })), slateD = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a5060, flatShading: true }));
    const copper = new THREE.MeshLambertMaterial({ color: 0xc07a48, emissive: 0x2a1408 });
    // ----- the crag and the mesa that carry two rods; the islet carries the third -----
    const isle = ISLANDS.find((i) => i.id === 'stormW');
    this.rods = RODS.map((d, i) => { let base;
      if (d) { const p = P('storm', d.x, d.z), r = i ? 5.5 : 3.2; base = p.clone(); base.y += d.h;
        const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(r, r * 1.25, d.h + 3, 9), i ? slateD : slate)); m.position.copy(p).setY(p.y + (d.h - 3) / 2);
        G.platforms.push({ x: p.x, z: p.z, r, top: base.y, bottom: p.y - 3, solid: true }); }
      else { base = new THREE.Vector3(isle.cx, 0, isle.cz); base.y = groundAt(base.x, base.z, isle.cy + 10); }
      const g = lv(new THREE.Group()); g.position.copy(base); const pole = new THREE.Mesh(new THREE.CylinderGeometry(0.12, 0.2, 4.2, 6), copper); pole.position.y = 2.1; g.add(pole);
      const ball = new THREE.Mesh(new THREE.SphereGeometry(0.42, 12, 8), copper); ball.position.y = 4.3; g.add(ball); for (const k of [0, 1, 2]) { const fin = new THREE.Mesh(new THREE.BoxGeometry(1.2 - k * 0.3, 0.08, 0.08), copper); fin.position.y = 1.4 + k * 0.9; fin.rotation.y = k; g.add(fin); }
      const glow = glowSprite(0xbfd8ff, 0.01, 0.95); glow.position.y = 4.3; g.add(glow); colliders.push({ x: base.x, z: base.z, r: 0.5, top: base.y + 4.4 });
      return { i, pos: base, top: base.clone().setY(base.y + 4.4), g, glow, lit: false, ball, radius: 0 }; });
    // ----- fire bowls: their hot air lifts clouds -----
    this.bowls = BOWLS.map(([lx, lz], i) => { const p = P('storm', lx, lz), b = new Brazier('storm' + i, p, s); b.obj.userData.level = 'storm'; b.isle = 'storm'; b.si = i; return b; });
    // ----- the clouds -----
    this.cloudM = patchLit(new THREE.MeshLambertMaterial({ color: 0xf2f4fa })); this.darkM = new THREE.MeshLambertMaterial({ color: 0x4a4e66, emissive: 0x141830 });
    const puff = new THREE.IcosahedronGeometry(1, 2); const R = mulberry(1616);
    this.clouds = CLOUDS.map(([lx, lz], i) => { const p = P('storm', lx, lz); p.y += 2.4; const g = lv(new THREE.Group()); g.position.copy(p);
      for (let k = 0; k < 7; k++) { const m = new THREE.Mesh(puff, this.cloudM), a = k / 7 * 6.283, d = k ? 1.5 + R() * 0.6 : 0; m.position.set(Math.cos(a) * d, (R() - 0.3) * 0.5, Math.sin(a) * d); m.scale.set(1.5 + R() * 0.6, 0.8 + R() * 0.4, 1.5 + R() * 0.6); g.add(m); }
      const spark = glowSprite(0xbfd8ff, 0.01, 0.9); spark.position.y = -0.6; g.add(spark);
      const plat = { x: p.x, z: p.z, r: 2.7, top: p.y + 0.7, bottom: p.y + 0.3, solid: true, vx: 0, vz: 0, cloud: true };
      G.platforms.push(plat); return { i, home: p.clone(), pos: p.clone(), vel: new THREE.Vector3(), alt: p.y, rest: p.y, g, plat, spark, wet: 0, thunder: 0, strikeT: 1, bolt: null, idle: 0 }; });
    // the bolt: a jagged line, reused
    this.boltGeo = new THREE.BufferGeometry(); this.boltGeo.setAttribute('position', new THREE.BufferAttribute(new Float32Array(3 * 9), 3));
    this.bolt = lv(new THREE.Line(this.boltGeo, new THREE.LineBasicMaterial({ color: 0xeef4ff }))); this.bolt.visible = false; this.bolt.frustumCulled = false; this.boltT = 0;
    // ----- the heart, wind-bent pines, standing stones -----
    this.heart = new Heart(P('storm', 0, 0), s, 1); this.heart.mat.color.setHex(0x9ab8ff);
    const trunk = patchLit(new THREE.MeshLambertMaterial({ color: 0x5a4a40, flatShading: true })), needle = patchLit(new THREE.MeshLambertMaterial({ color: 0x3a5a50, flatShading: true }));
    const pines = [];
    for (let i = 0; i < 34; i++) { const a = R() * 6.283, dd = 9 + R() * 33, lx = Math.cos(a) * dd, lz = Math.sin(a) * dd;
      if ([...RODS.filter(Boolean), ...BOWLS.map(([x, z]) => ({ x, z })), ...CLOUDS.map(([x, z]) => ({ x, z }))].some((q) => Math.hypot(lx - q.x, lz - q.z) < 7) || Math.abs(lx) < 4 && lz > 4) continue;
      const p = P('storm', lx, lz), g = lv(new THREE.Group()); g.position.copy(p); g.rotation.z = -0.22; g.rotation.y = 0.4;
      if (i % 4) { const h = 2.4 + R() * 2; g.updateMatrix(); pines.push(g.matrix.clone().scale(new THREE.Vector3(1, 1, 1).multiplyScalar(h * 0.55 + 3.4))); colliders.push({ x: p.x, z: p.z, r: 0.5, top: p.y + h + 2 }); }
      else { const h = 1.6 + R() * 2.2, m = new THREE.Mesh(new THREE.BoxGeometry(0.9, h, 0.5), slate); m.position.y = h / 2; g.add(m); g.rotation.z = 0.1; colliders.push({ x: p.x, z: p.z, r: 0.6, top: p.y + h }); } }
    for (const m of plant(s, 'pine', pines, [0x3f6a5c, 0x4a7466, 0x35584e], mulberry(5151), G.quality ?? 1)) lv(m);
    // a heart blossom on the north mesa, beside the rod: you have to ride up to it
    { const Q = G.quests, r = this.rods[1], p = r.pos.clone().add(new THREE.Vector3(2.6, 0, 1.6)); Q.blossoms['storm-mesa'] = new Blossom('storm-mesa', 'storm', p.clone().setY(p.y + 1.3), s); Q.summits.push(new Summit('storm-mesa', p, 1.8)); Q.all = Object.values(Q.blossoms); }
    // the gloom rides the wind
    const foes = [[16, 26, 0], [-18, 20, 0], [20, -20, 1], [-22, -16, 1], [0, -10, 1], [30, -2, 0]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('storm', x, z, 3), s, 'storm') : new Gloomling(P('storm', x, z), s, 'storm'); g.obj.userData.level = 'storm'; return g; });
    G.gloomlings.push(...foes);
    this.t = 0;
  }
  lights() { return this.bowls; }
  restore() { const G = this.G, S = G.state.storm; this.bowls.forEach((b, i) => { if (S.fires[i]) b.light(G, true); }); this.rods.forEach((r, i) => { if (S.rods[i]) this.strikeRod(r, true); }); this.heart.setProgress(S.rods.filter(Boolean).length); }
  cloudAt(pos, pad = 0) { return this.clouds.find((c) => Math.hypot(pos.x - c.pos.x, pos.z - c.pos.z) < 2.8 + pad && Math.abs(pos.y - c.pos.y - 0.3) < 1.6 + pad) || null; }
  strikeRod(r, quiet) { const G = this.G, S = G.state.storm; r.lit = true; r.radius = 14; r.ball.material = new THREE.MeshBasicMaterial({ color: 0xdfeaff }); S.rods[r.i] = 1;
    if (quiet) return; const n = S.rods.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(1, 0.8, 400); burst(r.top, { n: 70, color: 0xbfd8ff, speed: 8, life: 1, size: 0.5, up: 3 });
    if (n < 3) { G.ui.banner('a lightning rod wakes', `${n} of 3`, 'The storm listens'); G.ui.objective(`Strike the three lightning rods of Stormcrest &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three ring', 'The Storm Heart stirs', 'Go to the heart'); G.ui.objective('Wake the Storm Heart', 14); } G.save(); }
  zap(from, to) { // draw a bolt from a cloud to a point
    const a = this.boltGeo.attributes.position; for (let k = 0; k < 9; k++) { const t = k / 8; v3.lerpVectors(from, to, t); if (k && k < 8) { v3.x += (Math.random() - 0.5) * 1.4; v3.z += (Math.random() - 0.5) * 1.4; } a.setXYZ(k, v3.x, v3.y, v3.z); }
    a.needsUpdate = true; this.bolt.visible = true; this.boltT = 0.25; sfx('thunder', 0.7); burst(to, { n: 30, color: 0xdfeaff, speed: 6, life: 0.5, size: 0.45, up: 2 }); this.G.ui.flash(0.18, '#dfe6ff'); }
  // ----- hooks -----
  fireAt(pos, r) { const G = this.G; if (G.level !== 'storm') return false; let hit = false;
    for (const b of this.bowls) if (!b.lit && b.top.distanceTo(pos) < r + 1.6) { b.light(G, true); b.grow = 0; burst(b.top, { n: 50, color: 0xffb060, speed: 8, life: 1.2, size: 0.5, up: 3 }); G.state.storm.fires[b.si] = 1; sfx('brazier'); G.save(); G.hintOnce('storm-hot', 'Hot air rises off the bowl. A cloud pushed over it will rise too.', 8); hit = true; }
    const c = this.cloudAt(pos, r * 0.5); if (c) { if (c.thunder > 0) { c.thunder = 0; c.wet = 0; sfx('gust'); } burst(pos, { n: 24, color: 0xffffff, speed: 4, life: 0.8, size: 0.6, up: 2 }); hit = true; }
    return hit; }
  waterAt(pos, r) { const G = this.G; if (G.level !== 'storm') return false; const c = this.cloudAt(pos, r * 0.5); if (!c) return false;
    c.wet += 1; burst(pos, { n: 20, color: 0x9ac8ff, speed: 4, life: 0.7, size: 0.45 }); if (c.wet >= 3) { if (c.thunder <= 0) { sfx('thunder', 0.5); G.hintOnce('storm-thunder', 'A thundercloud! It strikes whatever it passes over, lightning rods too.', 9); } c.thunder = THUNDER_SECS; c.strikeT = 1.5; } else G.hintOnce('storm-wet', 'The cloud swells. Soak it again.', 5);
    return true; }
  gust(pl, f) { const G = this.G; if (G.level !== 'storm') return;
    for (const c of this.clouds) { if (pl.standingOn === c.plat) { c.vel.x += f.x * 7.5; c.vel.z += f.z * 7.5; c.idle = 0; G.hintOnce('storm-sail', 'A gust from on top sails the cloud along.', 7); continue; }
      const dx = c.pos.x - pl.pos.x, dz = c.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 13 && Math.abs(c.pos.y - pl.pos.y) < 18 && (d < 3 || (dx * f.x + dz * f.z) / d > 0.55)) { c.vel.x += f.x * 6; c.vel.z += f.z * 6; c.idle = 0; } } }
  targets(consider, wantFire, wantWater) { const G = this.G; if (G.level !== 'storm') return; const pl = G.player;
    if (wantFire) for (const b of this.bowls) if (!b.lit) consider(b.top, 0.3);
    if (wantWater) for (const c of this.clouds) if (pl.standingOn !== c.plat && c.thunder <= 0) consider(c.pos, 0.25); }
  solidHit(p) { return this.G.level === 'storm' && !!this.cloudAt(p); }
  interact() { return null; }
  update(dt) {
    const G = this.G; this.t += dt; if (G.level !== 'storm') return; const pl = G.player, p = pl.pos;
    for (const b of this.bowls) b.update(dt, G);
    for (const r of this.rods) r.glow.scale.setScalar(r.lit ? 4 + Math.sin(this.t * 5 + r.i) * 0.6 : 0.01);
    if (this.boltT > 0 && (this.boltT -= dt) <= 0) this.bolt.visible = false;
    for (const c of this.clouds) {
      // up over hot air, down everywhere else
      const hot = this.bowls.find((b) => b.lit && Math.hypot(c.pos.x - b.pos.x, c.pos.z - b.pos.z) < 4);
      const floor = Math.max(c.rest - 0.5, (groundAt(c.pos.x, c.pos.z, c.pos.y) || -1e9) + 1.6);
      if (hot) { const topY = hot.pos.y + LIFT_H; c.alt = Math.min(topY, c.alt + RISE * dt);
        if (c.alt < topY - 0.5) { const k = Math.exp(-3 * dt); c.vel.x = c.vel.x * k + (hot.pos.x - c.pos.x) * 0.8 * dt; c.vel.z = c.vel.z * k + (hot.pos.z - c.pos.z) * 0.8 * dt; } } // the thermal holds a cloud until it reaches the top
      else c.alt = Math.max(floor, c.alt - SINK * dt);
      // drift, slow down, keep inside the sky; lost clouds wander home when you are far away
      c.vel.multiplyScalar(Math.exp(-0.45 * dt)); const away = Math.hypot(p.x - c.pos.x, p.z - c.pos.z); c.idle += dt;
      if (c.idle > 25 && away > 40 && !hot) { v3.subVectors(c.home, c.pos).setY(0); if (v3.length() > 2) { v3.setLength(1.5); c.vel.x += (v3.x - c.vel.x) * dt; c.vel.z += (v3.z - c.vel.z) * dt; } }
      const sp = Math.hypot(c.vel.x, c.vel.z); if (sp > 9) { c.vel.x *= 9 / sp; c.vel.z *= 9 / sp; }
      c.pos.x += c.vel.x * dt; c.pos.z += c.vel.z * dt;
      { const dx = c.pos.x - this.C.x, dz = c.pos.z - this.C.z, d = Math.hypot(dx, dz); if (d > BOUND) { c.pos.x = this.C.x + dx / d * BOUND; c.pos.z = this.C.z + dz / d * BOUND; c.vel.x -= dx / d * 2; c.vel.z -= dz / d * 2; } }
      // the mesa and the crag push clouds round them unless the cloud is above
      for (const r of this.rods.slice(0, 2)) { const q = r.pos, rr = r.i ? 5.5 : 3.2, dx = c.pos.x - q.x, dz = c.pos.z - q.z, d = Math.hypot(dx, dz); if (d < rr + 2.4 && c.alt < q.y + 0.4) { c.pos.x = q.x + dx / (d || 1) * (rr + 2.4); c.pos.z = q.z + dz / (d || 1) * (rr + 2.4); c.vel.multiplyScalar(0.5); } }
      const dy = c.alt - c.pos.y; c.pos.y = c.alt; c.g.position.copy(c.pos); c.g.position.y += Math.sin(this.t * 1.3 + c.i) * 0.08;
      Object.assign(c.plat, { x: c.pos.x, z: c.pos.z, top: c.pos.y + 0.7, bottom: c.pos.y + 0.3, vx: c.vel.x, vz: c.vel.z, vy: dy / Math.max(dt, 1e-3) });
      // thunder
      const dark = c.thunder > 0; if (dark !== c.dark) { c.dark = dark; c.g.children.forEach((m) => { if (m.isMesh) m.material = dark ? this.darkM : this.cloudM; }); }
      c.spark.scale.setScalar(dark ? 2 + Math.random() * 2 : 0.01);
      if (dark) { c.thunder -= dt;
        for (const r of this.rods) if (!r.lit && Math.hypot(c.pos.x - r.pos.x, c.pos.z - r.pos.z) < 4.2 && c.pos.y > r.top.y - 1.5 && c.pos.y < r.top.y + 14) { this.zap(c.pos, r.top); this.strikeRod(r); }
        if ((c.strikeT -= dt) <= 0) { c.strikeT = STRIKE_EVERY; const below = c.pos.clone(); below.y = groundAt(below.x, below.z, c.pos.y - 0.5); if (!isFinite(below.y)) below.y = c.pos.y - 20;
          const foe = G.gloomlings.find((g) => !g.dead && g.isle === 'storm' && Math.hypot(g.pos.x - c.pos.x, g.pos.z - c.pos.z) < 3.4 && g.pos.y < c.pos.y);
          if (foe) { this.zap(c.pos, foe.pos.clone().setY(foe.pos.y + 0.8)); foe.damage(2, c.pos, G, 6, true); }
          else if (pl.standingOn !== c.plat && Math.hypot(p.x - c.pos.x, p.z - c.pos.z) < 2.4 && p.y < c.pos.y && !G.cut) { this.zap(c.pos, p.clone().setY(p.y + 1)); pl.hurt(c.pos, G); }
          else if (Math.random() < 0.4) this.zap(c.pos, below); }
        if (Math.random() < dt * 30) spawn(v3.set(c.pos.x + (Math.random() - 0.5) * 4, c.pos.y - 0.6, c.pos.z + (Math.random() - 0.5) * 4), { x: 0, y: -9, z: 0 }, { color: 0x9ac0ff, life: 0.6, size: 0.18, drag: 0 }); }
      else if (c.wet > 0) { if (Math.random() < dt * 0.05) c.wet -= 1; if (Math.random() < dt * 14) spawn(v3.set(c.pos.x + (Math.random() - 0.5) * 3.6, c.pos.y - 0.6, c.pos.z + (Math.random() - 0.5) * 3.6), { x: 0, y: -8, z: 0 }, { color: 0xb8d8ff, life: 0.7, size: 0.14, drag: 0 }); }
      if (hot && Math.random() < dt * 8) spawn(v3.set(c.pos.x + (Math.random() - 0.5) * 3, c.pos.y - 1, c.pos.z + (Math.random() - 0.5) * 3), { x: 0, y: 3, z: 0 }, { color: 0xffc080, life: 0.6, size: 0.3 });
    }
    if (!G.state.seen?.stormRide && this.clouds.some((c) => pl.standingOn === c.plat)) { G.state.seen.stormRide = 1; G.ui.hint('You are riding a cloud. Gust to sail it; fire bowls lift it.', 8); }
  }
}
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }

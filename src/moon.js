// Hollowmoon, the seventh world: a pale moon in the long night, where you weigh half as much. Its rule is light that
// holds you up. The bridges here are ghost bridges, moonstone slabs that are only solid where light falls on them: in
// the reach of a lit brazier or of a lantern. Out of the light you fall straight through.
// Three bridges leave the central isle for three islets, each with a moon beacon to light:
//   North: braziers along the way. Light one, walk its light, light the next.
//   West: a lantern rides a rail over the bridge. Gust it ahead of you and walk in its light; gust from the far side to
//     bring it back.
//   East: floating stones to leap first (the low weight helps), then a brazier far out over the void: throw fire across
//     the gap and the rest of the bridge appears.
// Three beacons ready the Moon Heart (`heart14`). State key `moon` ({ beacons: [0/1 x3], lamps: { id: 1 } }).
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS, MOON, MOON_ISLETS } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Brazier, Gloomling, Gloomwing } from './entities.js';
import { Blossom, Summit } from './quests.js';

const v3 = new THREE.Vector3(), LIGHT_R = 14, LANTERN_R = 6.5, STEP = 2.3;
export const MOON_GRAV = 0.5;

export class Moon {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.moon = st.moon || {}; const M = st.moon; M.beacons = M.beacons || [0, 0, 0]; M.lamps = M.lamps || {};
    const I = this.isl = ISLANDS.find((i) => i.id === 'moon'); this.cy = I.cy; this.C = P('moon', 0, 0);
    const lv = (o) => { o.userData.level = 'moon'; s.add(o); return o; };
    this.slabGeo = new THREE.BoxGeometry(2.4, 0.3, 2.6);
    this.ghost = new THREE.MeshBasicMaterial({ color: 0x8ab0ff, transparent: true, opacity: 0.16, depthWrite: false });
    this.solidM = patchLit(new THREE.MeshLambertMaterial({ color: 0xdfe6f4, emissive: 0x2a3a6a, flatShading: true }));
    const padM = patchLit(new THREE.MeshLambertMaterial({ color: 0x9a9aa8, flatShading: true }));
    this.lamps = []; this.bridges = []; this.pads = []; this.sets = []; this.padM = padM;
    const mkLamp = (id, p, sc = 1) => { const b = new Brazier(id, p, s); b.obj.scale.setScalar(sc); b.top.y = p.y + 2.6 * sc; b.obj.userData.level = 'moon'; b.isle = 'moon'; b.mid = id; this.lamps.push(b); return b; };
    const pad = (p, r = 2.2) => { const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(r, r * 0.6, 1.4, 9), padM)); m.position.copy(p).setY(p.y - 0.7); G.platforms.push({ x: p.x, z: p.z, r, top: p.y, bottom: p.y - 1.4, solid: true }); this.pads.push(m); return p; };
    // ----- the three bridges -----
    MOON_ISLETS.forEach((d, k) => {
      const isl = ISLANDS.find((i) => i.id === d.id), dir = new THREE.Vector3(isl.cx - this.C.x, 0, isl.cz - this.C.z).normalize();
      const a = this.C.clone().addScaledVector(dir, I.R * I.S - 1.5); a.y = groundAt(a.x, a.z, this.cy + 10); if (!isFinite(a.y)) a.y = this.cy; const b = new THREE.Vector3(isl.cx, 0, isl.cz).addScaledVector(dir, -isl.R + 3); b.y = groundAt(b.x, b.z, isl.cy + 10); if (!isFinite(b.y)) b.y = isl.cy;
      const len = a.distanceTo(new THREE.Vector3(b.x, a.y, b.z)), n = Math.round(len / STEP), at = (t) => a.clone().lerp(b, t);
      const br = { k, a, b, dir, len, slabs: [] };
      let from = 0; if (k === 2) { // east: leaping stones for the first third, rising
        const stones = 5; for (let i = 1; i <= stones; i++) { const p = at(i / (stones + 1) * 0.38); p.y = a.y + i * 1.4; pad(p, 1.4); } from = 0.4; br.stoneEnd = at(0.38); br.stoneEnd.y = a.y + stones * 1.4; }
      for (let i = Math.ceil(from * n); i <= n; i++) { const t = i / n, p = at(t); if (k === 2) p.y = THREE.MathUtils.lerp(br.stoneEnd.y, b.y, Math.min(1, (t - 0.4) / 0.6)); const m = lv(new THREE.Mesh(this.slabGeo, this.ghost)); m.position.copy(p).setY(p.y - 0.15); m.rotation.y = Math.atan2(dir.x, dir.z);
        br.slabs.push({ m, p, plat: { x: p.x, z: p.z, r: 1.35, top: p.y, bottom: p.y - 0.4, solid: true }, on: false }); }
      if (k === 0) { { const q = a.clone().addScaledVector(dir, -3).add(new THREE.Vector3(dir.z, 0, -dir.x).multiplyScalar(3.5)); q.y = groundAt(q.x, q.z, this.cy + 10); br.lamps = [mkLamp('n0', q)]; } for (const t of [0.3, 0.7]) { const p = at(t); const q = p.clone().add(new THREE.Vector3(-dir.z, 0, dir.x).multiplyScalar(2.6)); pad(q, 1.8); br.lamps.push(mkLamp('n' + t, q, 0.8)); } }
      if (k === 2) { const p = at(0.7); const q = p.clone().add(new THREE.Vector3(dir.z, 0, -dir.x).multiplyScalar(3)); q.y = p.y; pad(q, 1.6); br.lamps = [mkLamp('e0', q, 0.8)]; }
      if (k === 1) { // the lantern on its rail
        const g = lv(new THREE.Group()), lamp = new THREE.Mesh(new THREE.OctahedronGeometry(0.55), new THREE.MeshBasicMaterial({ color: 0xfff0b0 })); g.add(lamp); g.add(glowSprite(0xffd080, 5, 0.85));
        const cage = new THREE.Mesh(new THREE.CylinderGeometry(0.5, 0.5, 1.1, 6, 1, true), new THREE.MeshBasicMaterial({ color: 0x3a3a48, wireframe: true })); g.add(cage);
        const rail = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.06, 0.06, len, 4), new THREE.MeshBasicMaterial({ color: 0x6a6a80 }))); rail.position.copy(a.clone().lerp(b, 0.5)).setY((a.y + b.y) / 2 + 4); rail.lookAt(b.x, b.y + 4, b.z); rail.rotateX(Math.PI / 2);
        br.lantern = { g, t: 0.02, want: 0.02, lit: true }; }
      // the beacon on the islet
      const bp = new THREE.Vector3(isl.cx, 0, isl.cz); bp.y = groundAt(bp.x, bp.z, isl.cy + 10); br.beacon = mkLamp('b' + k, bp, 1.5); br.beacon.beaconOf = k;
      this.bridges.push(br);
    });
    this.heart = new Heart(P('moon', 0, -4), s, 1); this.heart.mat.color.setHex(0xb8c8ff);
    // a big blue planet hanging in the sky, and moon dust
    { const pl = lv(new THREE.Mesh(new THREE.SphereGeometry(60, 32, 20), new THREE.MeshBasicMaterial({ color: 0x3a6ab0 }))); pl.position.set(this.C.x + 220, this.cy + 120, this.C.z - 300); const ring = lv(new THREE.Mesh(new THREE.TorusGeometry(95, 6, 4, 60), new THREE.MeshBasicMaterial({ color: 0x8aa0d0, transparent: true, opacity: 0.4 }))); ring.position.copy(pl.position); ring.rotation.set(1.2, 0.3, 0); }
    // craters: dark rings on the ground
    { const cm = new THREE.MeshBasicMaterial({ color: 0x5a5a6a, transparent: true, opacity: 0.5, depthWrite: false }); const R = mulberry(9); for (let i = 0; i < 14; i++) { const a = R() * 6.283, d = 8 + R() * 30, p = P('moon', Math.cos(a) * d / 1.6, Math.sin(a) * d / 1.6); const m = lv(new THREE.Mesh(new THREE.RingGeometry(1.2 + R() * 2, 2 + R() * 2.4, 18), cm)); m.rotation.x = -Math.PI / 2; m.position.copy(p).setY(p.y + 0.05); } }
    // three floating stones up to a heart blossom: only the moon's light weight gets you up them
    { const Q = G.quests, stoneM = patchLit(new THREE.MeshLambertMaterial({ color: 0x9a9ab0, flatShading: true })); let top = null;
      [[8, 6, 4.5], [12, 2, 9], [9, -3, 13.5]].forEach(([lx, lz, h]) => { const q = P('moon', lx, lz); q.y += h; const m = lv(new THREE.Mesh(new THREE.DodecahedronGeometry(1.5, 0), stoneM)); m.position.copy(q).setY(q.y - 0.7); m.scale.y = 0.55; G.platforms.push({ x: q.x, z: q.z, r: 1.5, top: q.y, bottom: q.y - 0.4, solid: true }); top = q; });
      Q.blossoms['moon-float'] = new Blossom('moon-float', 'moon', top.clone().setY(top.y + 1.3), s); Q.summits.push(new Summit('moon-float', top, 1.4)); Q.all = Object.values(Q.blossoms); }
    // gloomwings drift in the low gravity; a few gloomlings in the dust
    const foes = [[12, 14, 1], [-14, 10, 1], [0, -22, 1], [16, -12, 0], [-16, -10, 0]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('moon', x, z, 3), s, 'moon') : new Gloomling(P('moon', x, z), s, 'moon'); g.obj.userData.level = 'moon'; return g; });
    G.gloomlings.push(...foes);
    this.t = 0;
  }
  lights() { return this.lamps; }
  // for the Lantern Well (well.js): lamps, pads and runs of ghost slabs built with the same rule
  lamp(id, p, sc = 1) { const b = new Brazier(id, p, this.G.scene); b.obj.scale.setScalar(sc); b.top.y = p.y + 2.6 * sc; b.obj.userData.level = 'moon'; b.isle = 'moon'; b.mid = id; this.lamps.push(b); this.G.allLamps.push(b); return b; }
  pad(p, r = 2.2) { const m = new THREE.Mesh(new THREE.CylinderGeometry(r, r * 0.6, 1.4, 9), this.padM); m.userData.level = 'moon'; this.G.scene.add(m); m.position.copy(p).setY(p.y - 0.7); this.G.platforms.push({ x: p.x, z: p.z, r, top: p.y, bottom: p.y - 1.4, solid: true }); this.pads.push(m); return m; }
  slabRun(points, yaw) { const set = { slabs: points.map((p, i) => { const m = new THREE.Mesh(this.slabGeo, this.ghost); m.userData.level = 'moon'; this.G.scene.add(m); m.position.copy(p).setY(p.y - 0.15); m.rotation.y = yaw ? yaw(i) : 0; return { m, p, plat: { x: p.x, z: p.z, r: 1.35, top: p.y, bottom: p.y - 0.4, solid: true }, on: false }; }) }; this.sets.push(set); return set; }
  restore() { const M = this.G.state.moon; for (const l of this.lamps) if (M.lamps[l.mid]) l.light(this.G, true); this.bridges.forEach((b, k) => { if (M.beacons[k]) b.beacon.light(this.G, true); }); this.heart.setProgress(M.beacons.filter(Boolean).length); }
  kindle(l) { const G = this.G; l.light(G, true); l.grow = 0; sfx('brazier'); burst(l.top, { n: 40, color: 0xffb060, speed: 7, life: 1, size: 0.5, up: 3 }); G.state.moon.lamps[l.mid] = 1;
    if (l.beaconOf !== undefined) { const M = G.state.moon; M.beacons[l.beaconOf] = 1; const n = M.beacons.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(0.7, 0.6, 300);
      if (n < 3) { G.ui.banner('a moon beacon burns', `${n} of 3`, 'The night draws back a little'); G.ui.objective(`Light the three moon beacons &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three burn', 'The Moon Heart stirs', 'Go back to the heart'); G.ui.objective('Wake the Moon Heart', 14); } }
    G.save(); }
  litAt(p) { // is this point in any light?
    for (const l of this.lamps) if (l.lit && Math.hypot(p.x - l.pos.x, p.z - l.pos.z) < LIGHT_R * Math.min(1, 0.35 + l.grow * 1.3) && Math.abs(p.y - l.pos.y) < 9) return true;
    for (const b of [...this.bridges, ...this.sets]) if (b.lantern && b.lantern.lit) { const q = b.lantern.g.position; if (Math.hypot(p.x - q.x, p.z - q.z) < LANTERN_R && Math.abs(p.y - q.y) < 9) return true; }
    const pl = this.G.player.pos; if (this.G.state.well?.done && Math.hypot(p.x - pl.x, p.z - pl.z) < 5.5 && Math.abs(p.y - pl.y) < 4) return true; // the Moonlight Lantern
    return false; }
  fireAt(pos, r) { if (this.G.level !== 'moon') return false; let hit = false; for (const l of this.lamps) if (!l.lit && l.top.distanceTo(pos) < r + 1.6) { this.kindle(l); hit = true; } return hit; }
  waterAt() { return false; }
  gust(pl, f) { if (this.G.level !== 'moon') return; for (const b of [...this.bridges, ...this.sets]) { const L = b.lantern; if (!L) continue; const q = L.g.position, dx = q.x - pl.pos.x, dz = q.z - pl.pos.z, d = Math.hypot(dx, dz); if (d > 12 || Math.abs(q.y - 4 - pl.pos.y) > 8 || (dx * f.x + dz * f.z) / d < 0.5) continue;
    const sign = Math.sign(f.x * b.dir.x + f.z * b.dir.z) || 1; L.want = Math.max(0.02, Math.min(0.98, L.want + sign * 6 / b.len)); sfx('windmill'); } }
  targets(consider, wantFire) { if (this.G.level !== 'moon' || !wantFire) return; for (const l of this.lamps) if (!l.lit) consider(l.top, l.beaconOf !== undefined ? 0.1 : 0.2); }
  solidHit() { return false; }
  interact() { return null; }
  update(dt) {
    const G = this.G; this.t += dt; G.gravK = G.level === 'moon' ? MOON_GRAV : G.charms?.on('moon') ? 0.82 : 1; if (G.level !== 'moon') return;
    for (const l of this.lamps) l.update(dt, G);
    for (const b of [...this.bridges, ...this.sets]) {
      if (b.lantern) { const L = b.lantern; L.t += (L.want - L.t) * Math.min(1, dt * 1.6); const p = b.a.clone().lerp(b.b, L.t); L.g.position.set(p.x, p.y + 4 + Math.sin(this.t * 2) * 0.15, p.z); L.g.rotation.y += dt; }
      for (const sl of b.slabs) { const on = this.litAt(sl.p); if (on !== sl.on) { sl.on = on; sl.m.material = on ? this.solidM : this.ghost; const i = G.platforms.indexOf(sl.plat); if (on && i < 0) G.platforms.push(sl.plat); if (!on && i >= 0) G.platforms.splice(i, 1); } }
    }
    if (Math.random() < dt * 3) spawn(v3.set(G.player.pos.x + (Math.random() - 0.5) * 24, G.player.pos.y + Math.random() * 3, G.player.pos.z + (Math.random() - 0.5) * 24), { x: 0, y: 0.3, z: 0 }, { color: 0xc8d8ff, life: 3, size: 0.2, drag: 0.2 });
  }
}
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }

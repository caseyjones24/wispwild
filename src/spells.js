// Wisp spells and their combinations. A few simple rules that interact: fire lights and burns, wind pushes and lifts, stone raises ground.
import * as THREE from 'three';
import { groundAt, world } from './world.js';
import { patchLit, patchRock, shiny } from './shaders.js';
import { burst, spawn, glowSprite, spellOrb } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';

const v3 = new THREE.Vector3(), v3b = new THREE.Vector3();
export const COOLDOWN = { ember: 0.32, gale: 0.75, terra: 1.1, tide: 0.55, combo: 3.2 };
export const comboKey = (a, b) => [a, b].sort().join('+');
let rockM, turfM; const rockMat = () => rockM ??= patchRock(new THREE.MeshLambertMaterial({ color: 0x8d7f78 })), turfMat = () => turfM ??= patchLit(new THREE.MeshLambertMaterial({ color: 0xffffff, vertexColors: true }));
// A raised stone: a rough column with worn ledges, its top at 0, wrapped in the turf it broke through.
const colGeos = {}; function columnGeo(r, h) { const key = r + '|' + h; if (colGeos[key]) return colGeos[key]; const H = h + 2, rows = Math.ceil(H / 0.16), g = new THREE.CylinderGeometry(1, 1, H, 40, rows), p = g.attributes.position; g.translate(0, -H / 2, 0);
  for (let i = 0; i < p.count; i++) { const x = p.getX(i), y = p.getY(i), z = p.getZ(i), q = Math.hypot(x, z); if (q < 0.01) continue; const a = Math.atan2(z, x), t = -y / H, led = Math.sin(y * 3.1 + Math.sin(a * 2 + 1) * 0.7), k = r * (0.96 + 0.14 * t + 0.045 * Math.sin(a * 5 + y * 0.35) + 0.03 * Math.sin(a * 9 - y * 0.8) + 0.05 * Math.max(-0.4, led) - 0.05 * Math.max(0, 1 + y * 4)); p.setXYZ(i, x / q * k * Math.min(1, q), y, z / q * k * Math.min(1, q)); }
  g.computeVertexNormals(); return colGeos[key] = g; }
const turfGeo = (() => { const g = new THREE.CylinderGeometry(1, 1, 1, 48, 3), p = g.attributes.position, c = []; for (let i = 0; i < p.count; i++) { const x = p.getX(i), z = p.getZ(i), q = Math.hypot(x, z), a = Math.atan2(z, x), low = 0.5 - p.getY(i), drip = 0.10 + 0.13 * (0.5 + 0.5 * Math.sin(a * 6 + 1)) * (0.6 + 0.4 * Math.sin(a * 11)), R = q < 0.01 ? 0 : low < 0.1 ? 0.93 : low < 0.5 ? 1.02 : 1.01; p.setXYZ(i, q ? x / q * R : 0, q < 0.01 ? (low > 0.5 ? -0.05 : 0.05) : low < 0.1 ? 0.045 : -drip * low, q ? z / q * R : 0); const m = 1 - low * 0.45; c.push(0.24 * m, 0.52 * m, 0.10 * m); } g.setAttribute('color', new THREE.Float32BufferAttribute(c, 3)); g.computeVertexNormals(); return g; })();

export class Spells {
  constructor(G) { this.G = G; this.bolts = []; this.pillars = []; this.whirls = []; this.stones = []; this.meteors = []; this.splashes = []; this.ices = []; this.geysers = []; this.bloom = null; this.frost = null; this.cd = { ember: 0, gale: 0, terra: 0, tide: 0, combo: 0 };
    this.iceGeo = new THREE.CylinderGeometry(1.95, 1.6, 0.36, 8); this.iceGeo.translate(0, -0.18, 0);
    this.iceMat = shiny({ color: 0xd4f1ff, emissive: 0x3f78b0, emissiveIntensity: 0.7, roughness: 0.2, transparent: true, opacity: 0.9, flatShading: true }); }

  // Pick what the player most likely means: something in front, close to where they face.
  aim(range, wantFire, wantWater = false) {
    const G = this.G, pl = G.player, f = pl.facing(), fx = f.x, fz = f.z; let best = null, bestScore = 0.55; range *= (G.reachMul || 1) * (G.boat?.on ? 1.7 : 1); // further over open water; the Engineer's Goggles
    // Steep angles are penalised, so something high overhead never wins over a foe in front at your own level.
    const consider = (pos, bonus = 0) => { const dx = pos.x - pl.pos.x, dz = pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d > range || d < 0.01) return; const dot = (dx * fx + dz * fz) / d, dy = pos.y - (pl.pos.y + 1), steep = Math.max(0, Math.atan2(Math.abs(dy), d) - 0.45);
      if (steep > 0.75) return; const sc = dot + bonus - d / range * 0.25 + (d < 7 && Math.abs(dy) < 3 ? 0.35 : 0) - steep * 1.4; if (sc > bestScore) { bestScore = sc; best = pos; } };
    if (!G.peace) for (const g of G.gloomlings) if (!g.dead && !(g.boss && g.state !== 'exposed')) consider(v3b.set(g.pos.x, g.pos.y + (g.mid || 0.8), g.pos.z).clone(), 0.1);
    if (wantFire) { for (const b of G.fires) if (!b.lit) consider(b.top, 0.05); for (const b of G.brambles) if (b.state === 0) consider(b.pos.clone().setY(b.pos.y + 1.4)); }
    if (wantWater) { for (const sp of G.wells) if (!sp.lit) consider(sp.top, 0.4); for (const sd of G.seeds) if (!sd.grown) consider(sd.pos.clone().setY(sd.pos.y + 0.6), 0.35); /* water is for springs and seeds first, foes second */ for (const b of G.brambles) if (b.state === 1) consider(b.pos.clone().setY(b.pos.y + 1.4)); }
    G.quests.targets(consider, wantFire, wantWater); G.wonders.targets(consider, wantFire, wantWater); G.cinder.targets(consider, wantFire, wantWater); G.cisles.targets(consider, wantFire, wantWater); for (const m of G.extras) m.targets(consider, wantFire, wantWater); G.home.targets(consider, wantFire, wantWater);
    this.lastAim = best ? best.clone() : null; return best; // what the last cast aimed at (Spanfell: a shot aimed past a line goes past it)
  }
  faceTo(t) { const pl = this.G.player; if (t) pl.yaw = Math.atan2(t.x - pl.pos.x, t.z - pl.pos.z); }

  // a Hushling nearby keeps every spell from sounding: only the staff and a good jump will do
  hushed() { const G = this.G, g = G.fight?.muted(G.player.pos); if (!g) return false; const p = G.player.pos; g.heard = 0.5; sfx('slip', 0.4); burst(v3.set(p.x, p.y + 1.6, p.z), { n: 10, color: 0xa9a4c0, speed: 2, life: 0.5, size: 0.35 }); G.hintOnce('hushling', 'Shh. That pale one is keeping your wisps quiet. Your staff still works just fine.', 8); return true; }

  cast(kind) {
    if (this.cd[kind] > 0) return false; const G = this.G, pl = G.player; if (!this.echoing && this.hushed()) { this.cd[kind] = 0.35; return false; } this.cd[kind] = COOLDOWN[kind] * (kind === 'gale' && G.charms?.on('brass') ? 0.5 : 1) * (G.charms?.on('prismc') && this.kind && this.kind !== kind ? 0.7 : 1); if (!this.echoing) G.wisps[kind].fly(); this.kind = kind; if (G.dawn?.cast(kind) || G.balloon?.cast(kind) || G.boat?.cast(kind) || G.lands?.cast(kind)) { G.bond?.gain(kind, 0.2); return true; } G.echo?.cast(kind); G.surf?.cast(kind);
    if (kind === 'tide' && !this.echoing && G.charms?.on('maw') && !pl.grounded && !pl.bubbleHop && !G.ray?.riding) { pl.bubbleHop = true; pl.vel.y = Math.max(pl.vel.y, 9.5); pl.gliding = false; burst(pl.pos, { n: 18, color: 0xc8f4ff, speed: 3, life: 0.5, size: 0.4 }); } // the Maw charm: a bubble hop // an echo stone hears it
    if (!this.echoing && G.charms?.on('kettle') && !G.ray?.riding) { if (pl.grounded) pl.steamHop = false; // the Kettle charm: Tide, then Ember within 1.5 s, is a puff of steam under you
      if (kind === 'tide') this.tideAt = G.time; else if (kind === 'ember' && G.time - (this.tideAt ?? -9) < 1.5 && !pl.steamHop) { this.tideAt = -9; pl.steamHop = !pl.grounded; pl.vel.y = Math.max(pl.vel.y, 15); pl.grounded = false; pl.standingOn = null; pl.gliding = false; burst(pl.pos, { n: 26, color: 0xf0f0f0, speed: 4, life: 0.7, size: 0.6, up: 2 }); sfx('gust'); } }
    const evo = !!G.state.evo?.[kind], bond = (n) => !this.echoing && G.bond?.gain(kind, n); // evolved forms, and the bond that leads to them
    if (kind === 'ember') {
      const t = this.aim(34, true); this.faceTo(t); const f = pl.facing(), from = new THREE.Vector3(pl.pos.x + f.x * 0.9, pl.pos.y + 1.35, pl.pos.z + f.z * 0.9);
      const dir = t ? t.clone().sub(from).normalize() : new THREE.Vector3(f.x, 0.02, f.z).normalize();
      const spr = spellOrb(evo ? 0xffd060 : 0xffa040, evo ? 2.4 : 1.8); G.scene.add(spr); this.bolts.push({ pos: from, vel: dir.clone().multiplyScalar(34), life: 1.4, spr });
      if (evo) for (const a of [-0.16, 0.16]) { // Blaze: two side sparks that only seek foes, so they never light the wrong lamp
        const c = Math.cos(a), sn = Math.sin(a), d = new THREE.Vector3(dir.x * c - dir.z * sn, dir.y, dir.x * sn + dir.z * c).normalize();
        const sp = spellOrb(0xff7a2a, 1.3); G.scene.add(sp); this.bolts.push({ pos: from.clone(), vel: d.multiplyScalar(30), life: 1.1, spr: sp, side: true });
      }
      if (t) bond(1);
      pl.oneShot('Spellcast_Shoot', 0.3, 2.2); sfx('ember'); rumble(0.2, 0.4, 60);
    } else if (kind === 'gale') {
      if (!this.echoing && G.peal?.fling()) { pl.oneShot('Spellcast_Shoot', 0.2, 2); bond(0.4); return true; } // Galecrest: the wind throws you at a bell
      const reach = evo ? 15 : 11, t = this.aim(reach, false); this.faceTo(t); const f = pl.facing().clone(); bond(t ? 1 : 0.4);
      pl.oneShot('Spellcast_Shoot', 0.35, 1.8); sfx('gust'); rumble(0.4, 0.2, 120); if (G.ray?.riding) G.ray.boost = evo ? 18 : 13; // a gust behind Loft is a burst of speed
      for (let i = 0; i < 46; i++) { const sp = 0.5; spawn(v3.set(pl.pos.x + f.x, pl.pos.y + 0.6 + Math.random() * 1.6, pl.pos.z + f.z), { x: (f.x + (Math.random() - 0.5) * sp) * (14 + Math.random() * 14), y: (Math.random() - 0.3) * 4, z: (f.z + (Math.random() - 0.5) * sp) * (14 + Math.random() * 14) }, { color: i % 3 ? 0x8fe0ff : 0xe8fbff, life: 0.55, size: 0.45, drag: 2.5 }); }
      for (const g of G.gloomlings) { if (g.dead) continue; const dx = g.pos.x - pl.pos.x, dz = g.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < reach && (dx * f.x + dz * f.z) / (d || 1) > 0.45 && Math.abs(g.pos.y - pl.pos.y) < 8) g.blown(G, f.x, f.z); }
      for (const w of this.whirls) { const dx = w.pos.x - pl.pos.x, dz = w.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 12 && (dx * f.x + dz * f.z) / (d || 1) > 0.4) { w.drift.set(f.x * 6, 0, f.z * 6); } } // blow a firewhirl along
      for (const m of this.meteors) { const dx = m.pos.x - pl.pos.x, dz = m.pos.z - pl.pos.z; if (Math.hypot(dx, dz) < 10) { m.dir.set(f.x, 0, f.z); m.speed += 6; } }
      const wm = world.windmill; if (wm && Math.hypot(wm.position.x - pl.pos.x, wm.position.z - pl.pos.z) < 20) G.spinWindmill();
      for (const m of G.mills) if (Math.hypot(m.x - pl.pos.x, m.z - pl.pos.z) < 18) { m.spin = 16; m.vent.timer = 14; sfx('windmill'); G.hintOnce('mill', 'The windmill drives the vent beside it, but only while it spins. Hurry.', 7); } // wind turns mills, mills drive vents
      G.quests.gust(pl, f); G.wonders.gust(pl, f); G.cisles.gust(pl, f); for (const m of G.extras) m.gust?.(pl, f); G.home.gust(pl, f); G.missions?.gust(pl, f); // spins pinwheels, blows torches out
      if (!pl.grounded && (+pl.gustJumped || 0) < (evo ? 2 : 1)) { pl.gustJumped = (+pl.gustJumped || 0) + 1; /* Tempest hops twice */ pl.vel.y = Math.max(pl.vel.y, G.hopV || 10.5); pl.launched = true; burst(pl.pos, { n: 14, color: 0xcff6ff, speed: 5, life: 0.4, size: 0.4, flat: true }); } // gust-hop
    } else if (kind === 'terra') {
      const t = this.aim(G.level === 'tee' || G.level === 'clock' && G.toll?.caged ? 13 : 8, false); let x = pl.pos.x, z = pl.pos.z, under = true; // Teeterfall's pans are further apart than Terra's usual reach
      if (t) { this.faceTo(t); x = t.x; z = t.z; under = false; }
      if (t && G.extras.some((m) => m.terraAt?.(t))) { pl.oneShot('Spellcast_Raise', 0.4, 1.8); bond(1); return true; } // a stone into a pan
      if (!t && G.extras.some((m) => m.terraHere?.(pl.pos))) { pl.oneShot('Spellcast_Raise', 0.4, 1.8); bond(0.4); return true; } // Glissmere: a stud under you
      const gy = groundAt(x, z, pl.pos.y + 0.5);
      if (gy === -Infinity || pl.pos.y - gy > 14) { this.cd.terra = 0.3; burst(pl.pos, { n: 8, color: 0xb6e36a, speed: 2, life: 0.4, size: 0.3 }); return false; } // nothing to raise
      this.stone(x, gy, z); pl.oneShot('Spellcast_Raise', 0.4, 1.8); bond(under ? 0.4 : 1); // the Acorn Charm: twice as long
      if (!under) for (const g of G.gloomlings) if (!g.dead && Math.hypot(g.pos.x - x, g.pos.z - z) < (evo ? 3 : 2.4) && Math.abs(g.pos.y - gy) < 3) { g.damage(3, v3.set(x, 0, z), G, 2, true); if (!g.dead && !g.poise) { g.vel.set(0, 15, 0); g.air = true; } }
      if (!under) G.guardians?.rock(x, gy, z);
      if (evo) { // Crag: a ring of force throws nearby foes back
        burst(v3.set(x, gy + 0.3, z), { n: 40, color: 0xe4ff9a, speed: 11, life: 0.5, size: 0.5, flat: true });
        for (const g of G.gloomlings) { if (g.dead || g.boss) continue; const dx = g.pos.x - x, dz = g.pos.z - z, d = Math.hypot(dx, dz); if (d >= (under ? 0 : 3) && d < 6 && Math.abs(g.pos.y - gy) < 3) { g.damage(1, v3.set(x, 0, z), G, 10); if (!g.dead) { g.vel.y = 8; g.air = true; g.stun = Math.max(g.stun, 1); } } }
      }
    } else if (kind === 'tide') { // a lobbed orb of water: wakes springs, grows seeds, douses fire, soaks gloomlings
      const t = this.aim(26, false, true); this.faceTo(t); const f = pl.facing(), from = new THREE.Vector3(pl.pos.x + f.x * 0.8, pl.pos.y + 1.5, pl.pos.z + f.z * 0.8);
      const to = t ? t.clone() : new THREE.Vector3(pl.pos.x + f.x * 9, pl.pos.y, pl.pos.z + f.z * 9);
      const dx = to.x - from.x, dz = to.z - from.z, T = Math.max(0.4, Math.hypot(dx, dz) / 20), gr = 26;
      const spr = spellOrb(0x6aa8ff, evo ? 2.2 : 1.6); G.scene.add(spr); if (t) bond(1);
      this.splashes.push({ pos: from, vel: new THREE.Vector3(dx / T, (to.y - from.y + 0.5 * gr * T * T) / T, dz / T), life: 3.5, spr, r: evo ? 4 : 3, bounce: evo ? 1 : 0 });
      pl.oneShot('Throw', 0.35, 2); sfx('tide'); rumble(0.2, 0.3, 60);
    }
    return true;
  }

  // Water touches the world.
  waterAt(pos, r) {
    const G = this.G; let hit = false; const near = (q, rr, dy = 5) => Math.hypot(q.x - pos.x, q.z - pos.z) < rr && Math.abs(q.y - pos.y) < dy;
    for (const sp of G.wells) if (!sp.lit && near(sp.pos, r)) { sp.wake(G); hit = true; }
    for (const sd of G.seeds) if (!sd.grown && near(sd.pos, r)) { sd.grow(G); hit = true; }
    for (const b of G.brambles) if (near(b.pos, r + 1) && b.douse()) hit = true;
    for (const g of G.gloomlings) if (!g.dead && near(g.pos, r + (g.girth || 0.6))) { if (!g.wetHurts && !g.boss && !(g.frozen > 0)) g.damage(1, pos, G, 3); hit = true; if (g.dead) continue; g.soak = 5; g.hitT = 0.2; g.drink?.(G); if (G.charms?.on('rime') && !(g.frozen > 0)) g.freeze(G); } // Rime Charm: frozen at once
    if (G.quests.waterAt(pos, r)) hit = true; if (G.wonders.waterAt(pos, r)) hit = true; if (G.cinder.waterAt(pos, r)) hit = true; if (G.cisles.waterAt(pos, r)) hit = true; for (const m of G.extras) if (m.waterAt(pos, r)) hit = true; if (G.home.waterAt(pos, r)) hit = true;
    for (const w of this.whirls) if (near(w.pos, r + 2, 16)) { w.life = Math.min(w.life, 0.05); burst(w.pos.clone().setY(w.pos.y + 2), { n: 50, color: 0xe8f4ff, speed: 7, life: 1.2, size: 0.9, up: 4 }); hit = true; } // water kills a firewhirl in a puff of steam
    return hit;
  }

  // a Terra pillar as the cast raises it: Crag's wider, longer stones and one more at a time, the Acorn and Weir charms
  stone(x, gy, z) { const G = this.G, evo = !!G.state.evo?.terra; this.raisePillar(x, gy, z, 4.7, evo ? 2.3 : 1.75, (evo ? 16 : 11) * (G.charms?.on('acorn') ? 2 : 1), (evo ? 4 : 3) + (G.charms?.on('mill') ? 1 : 0)); }
  raisePillar(x, gy, z, h, r, life, max = 3) {
    const G = this.G; const up = this.pillars.filter((p) => p.life > 0); if (up.length >= max) up[0].life = Math.min(up[0].life, 0.01);
    const geo = columnGeo(r, h);
    const mesh = new THREE.Mesh(geo, rockMat()); mesh.castShadow = true; mesh.receiveShadow = true; mesh.rotation.y = Math.random() * 6; mesh.position.set(x, gy, z); G.scene.add(mesh);
    const cap = new THREE.Mesh(turfGeo, turfMat()); cap.scale.set(r, 1, r); mesh.add(cap);
    const p = { x, z, r, base: gy, top: gy, target: gy + h, vy: h / 0.32, solid: true, bottom: gy - 1, life, mesh, rising: true };
    G.platforms.push(p); this.pillars.push(p); sfx('terra'); rumble(0.8, 0.3, 260); G.shake(0.3);
    burst(v3.set(x, gy + 0.2, z), { n: 26, color: 0xd9c9a8, speed: 5, life: 0.7, size: 0.5, flat: true, up: 1 });
    return p;
  }

  combo(a, b) {
    if (this.cd.combo > 0) return false; if (this.hushed()) { this.cd.combo = 0.35; return false; } const G = this.G, pl = G.player, key = comboKey(a, b), f = pl.facing().clone(); this.cd.combo = COOLDOWN.combo;
    G.wisps[a].fly(); G.wisps[b].fly(); sfx('combo'); rumble(0.7, 0.7, 260); pl.oneShot('Spellcast_Long', 0.5, 2.2);
    if (key === 'ember+gale') { // Firewhirl: burns, pulls enemies in, and is a column of rising air you can ride
      const t = this.aim(16, true); this.faceTo(t); const x = t ? t.x : pl.pos.x + f.x * 6, z = t ? t.z : pl.pos.z + f.z * 6; let gy = groundAt(x, z, pl.pos.y + 3); if (gy === -Infinity) gy = pl.pos.y - 1;
      this.whirls.push({ pos: new THREE.Vector3(x, gy, z), life: 7.5, t: 0, tick: 0, drift: new THREE.Vector3() });
    } else if (key === 'gale+terra') { // Skystone: a flying stone you ride and steer
      for (const s of this.stones) s.life = Math.min(s.life, 0.01);
      const geo = new THREE.CylinderGeometry(2.3, 1.2, 0.9, 8); geo.translate(0, -0.45, 0);
      const mesh = new THREE.Mesh(geo, rockMat()); mesh.castShadow = true; mesh.position.set(pl.pos.x, pl.pos.y - 0.05, pl.pos.z); G.scene.add(mesh);
      const glow = glowSprite(0x7fe6ff, 6, 0.6); glow.position.y = -1; mesh.add(glow);
      const s = { x: pl.pos.x, z: pl.pos.z, r: 2.3, top: pl.pos.y - 0.05, bottom: pl.pos.y - 1.2, vx: f.x * 8.5, vz: f.z * 8.5, vy: 2.4, solid: true, life: 6.5, mesh };
      G.platforms.push(s); this.stones.push(s); pl.vel.y = 0;
    } else if (key === 'ember+terra') { // Meteor: a molten boulder that rolls, burns and bursts
      const mesh = new THREE.Mesh(new THREE.IcosahedronGeometry(1.25, 0), shiny({ color: 0x3a2a26, emissive: 0xff5a1a, emissiveIntensity: 1.3, flatShading: true, roughness: 0.8 }));
      mesh.castShadow = true; G.scene.add(mesh); const glow = glowSprite(0xff7a2a, 7, 0.6); mesh.add(glow);
      this.meteors.push({ pos: new THREE.Vector3(pl.pos.x + f.x * 2, pl.pos.y + 1.4, pl.pos.z + f.z * 2), dir: f.clone(), speed: 15, vy: 3, life: 3.4, mesh, hit: new Set() });
    }
    else if (key === 'ember+tide') { // Geyser: fire under water. A blast of steam that throws you into the sky
      const base = pl.pos.clone(); pl.vel.y = 26; pl.grounded = false; pl.standingOn = null; pl.launched = true; pl.airT = 0.2; pl.coyote = 0;
      this.geysers.push({ pos: base, t: 0 }); sfx('gust'); sfx('terra'); G.shake(0.5); this.waterAt(base, 4);
      for (const g of G.gloomlings) if (!g.dead && g.pos.distanceTo(base) < 6.5) { g.damage(1, base, G, 7); if (!g.dead) { g.vel.y = 14; g.air = true; g.soak = 5; } }
    } else if (key === 'gale+tide') { // Frostpath: for a few seconds ice forms under your feet, even over open sky
      this.frost = { t: 6, y: pl.pos.y - 0.02, lx: 1e9, lz: 1e9 }; if (!pl.grounded) pl.vel.y = Math.max(pl.vel.y, 0); sfx('ice');
    } else if (key === 'terra+tide') { // Bloom: a giant stalk with a spiral of leaves to climb
      const bx = pl.pos.x + f.x * 2.6, bz = pl.pos.z + f.z * 2.6, gy = groundAt(bx, bz, pl.pos.y + 1.5);
      if (gy === -Infinity || pl.pos.y - gy > 12) { this.cd.combo = 0.4; burst(pl.pos, { n: 10, color: 0x9be87a, speed: 2, life: 0.4, size: 0.3 }); return false; }
      this.endBloom();
      const grp = new THREE.Group(); grp.position.set(bx, gy, bz); const H = 12.6;
      const sg = new THREE.CylinderGeometry(0.3, 0.55, H, 7); sg.translate(0, H / 2, 0);
      const stalk = new THREE.Mesh(sg, new THREE.MeshLambertMaterial({ color: 0x4fae4a })); stalk.castShadow = true; grp.add(stalk);
      const top = new THREE.Mesh(new THREE.IcosahedronGeometry(0.9, 0), new THREE.MeshLambertMaterial({ color: 0xff9ec4, emissive: 0x552233, flatShading: true })); top.position.y = H + 0.5; grp.add(top);
      const leafGeo = new THREE.CylinderGeometry(1.6, 1.1, 0.3, 8), leafMat = new THREE.MeshLambertMaterial({ color: 0x7ed957, flatShading: true }), leaves = [], a0 = Math.atan2(pl.pos.z - bz, pl.pos.x - bx);
      for (let i = 0; i < 5; i++) {
        const a = a0 + i * 1.75, h = 2.3 * (i + 1), m = new THREE.Mesh(leafGeo, leafMat); m.castShadow = true; m.receiveShadow = true; m.position.set(Math.cos(a) * 2.3, h - 0.15, Math.sin(a) * 2.3); grp.add(m);
        const pf = { x: bx + Math.cos(a) * 2.3, z: bz + Math.sin(a) * 2.3, r: 1.6, top: gy, bottom: gy - 0.4, solid: true, h }; G.platforms.push(pf); leaves.push(pf);
      }
      grp.scale.y = 0.01; G.scene.add(grp); this.bloom = { grp, leaves, gy, t: 0, life: 24 }; sfx('terra'); sfx('windmill'); this.waterAt(new THREE.Vector3(bx, gy, bz), 3);
    }
    return true;
  }
  endBloom() { const b = this.bloom; if (!b) return; const G = this.G; for (const l of b.leaves) { const i = G.platforms.indexOf(l); if (i >= 0) G.platforms.splice(i, 1); } burst(b.grp.position.clone().setY(b.gy + 6), { n: 40, color: 0x9be87a, speed: 6, life: 0.8, size: 0.5 }); G.scene.remove(b.grp); this.bloom = null; }

  // Fire touches the world: light braziers, burn brambles, hurt gloomlings.
  fireAt(pos, r, dmg, heavy = false) {
    const G = this.G; let hit = false;
    for (const b of G.fires) if ((!b.lit || b.minor) && b.top.distanceTo(pos) < r + 1.2) { b.light(G); hit = true; } // a lit lantern can be topped up
    for (const b of G.brambles) if (b.state === 0 && Math.hypot(b.pos.x - pos.x, b.pos.z - pos.z) < r + 1.3 && Math.abs(b.pos.y + 1.5 - pos.y) < r + 2.5) { b.ignite(); hit = true; }
    if (G.quests.fireAt(pos, r, dmg)) hit = true; if (G.wonders.fireAt(pos, r)) hit = true; if (G.cinder.fireAt(pos, r)) hit = true; if (G.cisles.fireAt(pos, r)) hit = true; for (const m of G.extras) if (m.fireAt(pos, r)) hit = true; if (G.home.fireAt(pos, r)) hit = true;
    this.hitKind = 'fire'; // cinderlings drink fire
    if (dmg) for (const g of G.gloomlings) if (!g.dead && Math.hypot(g.pos.x - pos.x, g.pos.z - pos.z) < r + 0.3 + (g.girth || 0.6) && Math.abs(g.pos.y + (g.mid || 0.8) - pos.y) < r + 0.6 + (g.mid || 0.8)) { if (g.damage(dmg, pos, G, heavy ? 9 : 5, heavy)) g.ignite(G); hit = true; }
    this.hitKind = null;
    return hit;
  }

  // A Blaze side spark curls toward the nearest foe ahead and touches nothing else.
  sideHit(b) {
    const G = this.G; let best = null, bd = 14;
    for (const g of G.gloomlings) { if (g.dead || (g.boss && g.state !== 'exposed')) continue; const dx = g.pos.x - b.pos.x, dz = g.pos.z - b.pos.z, d = Math.hypot(dx, dz); if (d < bd && dx * b.vel.x + dz * b.vel.z > 0) { bd = d; best = g; } }
    if (best) { const sp = b.vel.length(); v3.set(best.pos.x - b.pos.x, best.pos.y + 0.8 - b.pos.y, best.pos.z - b.pos.z).normalize().multiplyScalar(sp); b.vel.lerp(v3, 0.18).setLength(sp); }
    for (const g of G.gloomlings) if (!g.dead && Math.hypot(g.pos.x - b.pos.x, g.pos.z - b.pos.z) < 0.7 + (g.girth || 0.6) && Math.abs(g.pos.y + (g.mid || 0.8) - b.pos.y) < 0.8 + (g.mid || 0.8)) { this.hitKind = 'fire'; if (g.damage(1, b.pos, G, 5)) g.ignite(G); this.hitKind = null; return true; }
    return false;
  }

  update(dt) {
    const G = this.G, pl = G.player; for (const k in this.cd) this.cd[k] = Math.max(0, this.cd[k] - dt * (G.cdRate ?? 1) * (k === 'combo' ? (G.comboRate ?? 1) : 1) * (k === 'tide' && G.gourd ? 2 : 1)); // the Rain Gourd
    // water orbs
    for (let i = this.splashes.length - 1; i >= 0; i--) {
      const b = this.splashes[i]; b.life -= dt; b.vel.y -= 26 * dt; b.pos.addScaledVector(b.vel, dt); b.spr.position.copy(b.pos);
      spawn(b.pos, { x: (Math.random() - 0.5) * 1.5, y: Math.random(), z: (Math.random() - 0.5) * 1.5 }, { color: 0x8fc4ff, life: 0.4, size: 0.4, gravity: 6 });
      let fy = groundAt(b.pos.x, b.pos.z, b.pos.y + 2.5); if (b.vel.y < 0) for (const p of G.platforms) if (p.solid && p.r >= 3.5 && p.top > fy && p.top <= b.pos.y - b.vel.y * dt + 0.2 && Math.hypot(b.pos.x - p.x, b.pos.z - p.z) < p.r) fy = p.top; // a floating floor stops water too
      const floor = b.pos.y < fy + 0.15; let hit = floor || b.life <= 0 || b.pos.y < -40;
      if (!hit) { for (const sp of G.wells) if (sp.top.distanceTo(b.pos) < 1.7) hit = true; for (const c of G.quests.charges) if (c.kind !== 'wind' && c.top.distanceTo(b.pos) < 1.7) hit = true; if ((G.quests.solidHit(b.pos) || G.wonders.solidHit(b.pos) || G.cinder.solidHit(b.pos) || G.cisles.solidHit(b.pos) || G.extras.some((m) => m.solidHit(b.pos)))) hit = true; for (const n of G.quests.nests) if (!n.dead && n.top.distanceTo(b.pos) < 2.2) hit = true; for (const sd of G.seeds) if (!sd.grown && sd.pos.distanceTo(b.pos) < 1.6) hit = true; for (const g of G.gloomlings) if (!g.dead && Math.hypot(g.pos.x - b.pos.x, g.pos.z - b.pos.z) < 1.3 && Math.abs(g.pos.y + 0.8 - b.pos.y) < 1.4) hit = true; }
      if (hit && floor && b.bounce > 0 && b.life > 0) { // Torrent: splash, then bounce on for a second splash
        b.bounce--; this.waterAt(b.pos, b.r); sfx('splash'); burst(b.pos, { n: 20, color: 0x8fc4ff, speed: 5, life: 0.5, size: 0.4, up: 3, gravity: 16 });
        b.pos.y = fy + 0.2; b.vel.y = 9; b.vel.x *= 0.6; b.vel.z *= 0.6; continue;
      }
      if (hit) { this.waterAt(b.pos, b.r || 3); sfx('splash'); burst(b.pos, { n: 26, color: 0x8fc4ff, speed: 6, life: 0.6, size: 0.45, up: 3, gravity: 16 }); G.scene.remove(b.spr); this.splashes.splice(i, 1); }
    }
    // geyser steam columns
    for (let i = this.geysers.length - 1; i >= 0; i--) {
      const g = this.geysers[i]; g.t += dt;
      for (let k = 0; k < 8; k++) spawn(v3.set(g.pos.x + (Math.random() - 0.5) * 1.6, g.pos.y + Math.random() * 2, g.pos.z + (Math.random() - 0.5) * 1.6), { x: (Math.random() - 0.5) * 3, y: 14 + Math.random() * 12, z: (Math.random() - 0.5) * 3 }, { color: Math.random() < 0.7 ? 0xeaf6ff : 0x9fd0ff, life: 0.9, size: 0.9, drag: 1.2 });
      if (g.t > 0.9) this.geysers.splice(i, 1);
    }
    // frostpath: lay ice under the player as they move
    if (this.frost) {
      const fr = this.frost; fr.t -= dt;
      if (pl.grounded && !(pl.standingOn && pl.standingOn.ice)) fr.y = pl.pos.y - 0.02; // on real ground the path follows your level
      if (Math.hypot(pl.pos.x - fr.lx, pl.pos.z - fr.lz) > 1.15 && pl.pos.y > fr.y - 1.2) {
        const f = pl.facing(), x = pl.pos.x + f.x * 0.7, z = pl.pos.z + f.z * 0.7; fr.lx = pl.pos.x; fr.lz = pl.pos.z;
        const mesh = new THREE.Mesh(this.iceGeo, this.iceMat); mesh.position.set(x, fr.y, z); mesh.rotation.y = Math.random() * 6; mesh.receiveShadow = true; G.scene.add(mesh);
        const pf = { x, z, r: 1.95, top: fr.y, bottom: fr.y - 0.5, solid: true, ice: true, life: 7, mesh }; G.platforms.push(pf); this.ices.push(pf);
        for (let k = 0; k < 4; k++) spawn(v3.set(x + (Math.random() - 0.5) * 3, fr.y + 0.2, z + (Math.random() - 0.5) * 3), { x: 0, y: 1.5, z: 0 }, { color: 0xdff6ff, life: 0.6, size: 0.25 });
      }
      if (fr.t <= 0) this.frost = null;
    }
    for (let i = this.ices.length - 1; i >= 0; i--) {
      const c = this.ices[i]; c.life -= dt; if (c.life < 0.6) c.mesh.scale.setScalar(Math.max(0.01, c.life / 0.6));
      if (c.life <= 0) { c.solid = false; G.scene.remove(c.mesh); G.platforms.splice(G.platforms.indexOf(c), 1); this.ices.splice(i, 1); }
    }
    // bloom
    if (this.bloom) {
      const b = this.bloom; b.t += dt; b.life -= dt; const e = 1 - Math.pow(1 - Math.min(1, b.t / 0.7), 3); b.grp.scale.y = Math.max(0.01, e);
      for (const l of b.leaves) { l.top = b.gy + l.h * e; l.bottom = l.top - 0.4; }
      if (b.life < 1.5) b.grp.rotation.z = Math.sin(b.life * 30) * 0.01;
      if (b.life <= 0) this.endBloom();
    }
    // ember bolts
    for (let i = this.bolts.length - 1; i >= 0; i--) {
      const b = this.bolts[i]; b.life -= dt; b.pos.addScaledVector(b.vel, dt); b.spr.position.copy(b.pos); b.spr.scale.setScalar(1.6 + Math.random() * 0.5);
      for (let k = 0; k < 2; k++) spawn(b.pos, { x: (Math.random() - 0.5) * 2, y: (Math.random() - 0.5) * 2, z: (Math.random() - 0.5) * 2 }, { color: k ? 0xffd070 : 0xff7a2a, life: 0.35, size: 0.4 });
      const hit = b.side ? this.sideHit(b) : this.fireAt(b.pos, 0.5, 1), ground = b.pos.y < groundAt(b.pos.x, b.pos.z, b.pos.y + 3) + 0.1;
      if (hit || ground || b.life <= 0) { burst(b.pos, { n: 16, color: 0xffa040, speed: 5, life: 0.45, size: 0.45 }); if (!b.side && (hit || ground) && G.charms?.on('slag')) { this.fireAt(b.pos, 2.6, 1); burst(b.pos, { n: 40, color: 0xff6a20, speed: 9, life: 0.6, size: 0.6, up: 2 }); sfx('ember'); } /* Slag Charm: the bolt bursts */ G.scene.remove(b.spr); this.bolts.splice(i, 1); }
    }
    // pillars
    for (let i = this.pillars.length - 1; i >= 0; i--) {
      const p = this.pillars[i];
      if (p.rising) { p.top = Math.min(p.target, p.top + p.vy * dt); if (p.top >= p.target) { p.rising = false; p.vy = 0; if (pl.standingOn === p) { pl.vel.y = 10.5; pl.grounded = false; pl.standingOn = null; pl.launched = true; pl.coyote = 0.12; } } }
      p.life -= dt; if (p.life < 1) { p.mesh.position.x = p.x + (Math.random() - 0.5) * 0.08; }
      if (p.life <= 0) { p.solid = false; p.top -= 14 * dt; if (p.top < p.base - 1) { burst(v3.set(p.x, p.base + 0.3, p.z), { n: 18, color: 0xd9c9a8, speed: 4, life: 0.6, size: 0.5, flat: true }); G.scene.remove(p.mesh); G.platforms.splice(G.platforms.indexOf(p), 1); this.pillars.splice(i, 1); continue; } }
      p.mesh.position.y = p.top;
    }
    // skystones
    for (let i = this.stones.length - 1; i >= 0; i--) {
      const s = this.stones[i]; s.life -= dt;
      if (pl.standingOn === s) { const f = pl.facing(); s.vx += (f.x * 8.5 - s.vx) * Math.min(1, dt * 2.5); s.vz += (f.z * 8.5 - s.vz) * Math.min(1, dt * 2.5); } // steer by facing
      s.x += s.vx * dt; s.z += s.vz * dt; s.top += s.vy * dt; s.bottom = s.top - 1.2; s.mesh.position.set(s.x, s.top, s.z); s.mesh.rotation.y += dt * 0.8;
      if (Math.random() < dt * 30) spawn(v3.set(s.x + (Math.random() - 0.5) * 3, s.top - 0.8, s.z + (Math.random() - 0.5) * 3), { x: 0, y: -2, z: 0 }, { color: 0x9fefff, life: 0.6, size: 0.35 });
      if (s.life < 1.2) s.mesh.position.x += (Math.random() - 0.5) * 0.1;
      if (s.life <= 0) { burst(v3.set(s.x, s.top, s.z), { n: 24, color: 0xbfd8d0, speed: 5, life: 0.6, size: 0.5 }); sfx('land'); G.scene.remove(s.mesh); G.platforms.splice(G.platforms.indexOf(s), 1); this.stones.splice(i, 1); }
    }
    // firewhirls
    for (let i = this.whirls.length - 1; i >= 0; i--) {
      const w = this.whirls[i]; w.life -= dt; w.t += dt; w.tick -= dt; w.pos.addScaledVector(w.drift, dt); w.drift.multiplyScalar(Math.max(0, 1 - dt * 0.6));
      const gy = groundAt(w.pos.x, w.pos.z, w.pos.y + 3); if (gy > -1e8) w.pos.y = gy;
      const str = Math.min(1, w.life, w.t * 3);
      for (let k = 0; k < 7; k++) { const h = Math.random() * 15, a = w.t * 9 + h * 0.9 + k, r = (0.8 + h * 0.16) * str; spawn(v3.set(w.pos.x + Math.cos(a) * r, w.pos.y + h, w.pos.z + Math.sin(a) * r), { x: -Math.sin(a) * 5, y: 6 + Math.random() * 4, z: Math.cos(a) * 5 }, { color: h < 5 ? 0xff6a1a : (Math.random() < 0.5 ? 0xffc060 : 0xa8eeff), life: 0.6, size: 0.75 * str, drag: 0.8 }); }
      const dx = pl.pos.x - w.pos.x, dz = pl.pos.z - w.pos.z, d = Math.hypot(dx, dz);
      if (d < 3.4 && pl.pos.y > w.pos.y - 1 && pl.pos.y < w.pos.y + 15) { pl.lift = Math.max(pl.lift, 14 * str); if (pl.grounded) { pl.vel.y = 9; pl.grounded = false; } pl.launched = true; }
      if (w.tick <= 0) { w.tick = 0.45; this.fireAt(v3.set(w.pos.x, w.pos.y + 1.5, w.pos.z), 3.2, 1); for (const g of G.gloomlings) { if (g.dead || g.air) continue; const gx = w.pos.x - g.pos.x, gz = w.pos.z - g.pos.z, gd = Math.hypot(gx, gz); if (gd < 9 && gd > 0.5) { g.pos.x += gx / gd * 0.9; g.pos.z += gz / gd * 0.9; } } }
      if (w.life <= 0) this.whirls.splice(i, 1);
    }
    // meteors
    for (let i = this.meteors.length - 1; i >= 0; i--) {
      const m = this.meteors[i]; m.life -= dt;
      { // it leans toward the nearest gloomling ahead of it, so a rough aim is enough
        let best = null, bd = 12; for (const g of G.gloomlings) { if (g.dead || m.hit.has(g)) continue; const dx = g.pos.x - m.pos.x, dz = g.pos.z - m.pos.z, d = Math.hypot(dx, dz); if (d < bd && dx * m.dir.x + dz * m.dir.z > 0) { bd = d; best = g; } }
        if (best) { const dx = best.pos.x - m.pos.x, dz = best.pos.z - m.pos.z, d = Math.hypot(dx, dz) || 1; m.dir.x += (dx / d - m.dir.x) * Math.min(1, dt * 4); m.dir.z += (dz / d - m.dir.z) * Math.min(1, dt * 4); const l = Math.hypot(m.dir.x, m.dir.z) || 1; m.dir.x /= l; m.dir.z /= l; }
      }
      m.pos.x += m.dir.x * m.speed * dt; m.pos.z += m.dir.z * m.speed * dt; m.vy -= 30 * dt; m.pos.y += m.vy * dt;
      const gy = groundAt(m.pos.x, m.pos.z, m.pos.y + 2); if (gy > -1e8 && m.pos.y < gy + 1.2) { m.pos.y = gy + 1.2; if (m.vy < -6) { m.vy = -m.vy * 0.35; G.shake(0.2); } else m.vy = 0; }
      m.mesh.position.copy(m.pos); m.mesh.rotateOnWorldAxis(v3.set(m.dir.z, 0, -m.dir.x), m.speed * dt / 1.25);
      for (let k = 0; k < 3; k++) spawn(m.pos, { x: (Math.random() - 0.5) * 3, y: 1 + Math.random() * 3, z: (Math.random() - 0.5) * 3 }, { color: k ? 0xff7a2a : 0xffd070, life: 0.6, size: 0.7 });
      this.fireAt(m.pos, 0.9, 0);
      let boom = m.life <= 0 || m.pos.y < -30;
      for (const g of G.gloomlings) if (!g.dead && !m.hit.has(g) && Math.hypot(g.pos.x - m.pos.x, g.pos.z - m.pos.z) < 2.7 && Math.abs(g.pos.y + 0.8 - m.pos.y) < 4) { m.hit.add(g); g.damage(3, m.pos, G, 14, true); } // generous in height: it should not sail over a foe on lower ground
      if (boom) { burst(m.pos, { n: 60, color: 0xff8a2a, speed: 11, life: 0.9, size: 0.9 }); burst(m.pos, { n: 30, color: 0xffe08a, speed: 6, life: 0.6, size: 0.6 }); this.fireAt(m.pos, 5, 3, true); sfx('terra'); G.shake(0.6); rumble(1, 1, 300); G.scene.remove(m.mesh); this.meteors.splice(i, 1); }
    }
  }
}

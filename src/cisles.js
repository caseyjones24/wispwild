// Cinderglass's other three isles, each with one new idea built on the world's lava rule, and its own heart.
//  Spoutfield: lava fountains leap in turn. Water on a fountain mid-leap freezes it into a basalt column for a while
//    (fire melts it). Freeze a run of three and climb it to a forge on a high mesa.
//  Pumice Drift: a lake of lava. Pumice rafts drift round it on the current; wind pushes them, and a gust cast while
//    standing on one is a sail. Ring the three glass bells on the islets with wind.
//  Cinder Hollow: cinderlings, fire creatures that drink Ember and fear water (Tide finally hurts something), pour
//    out of three ember nests. Douse the nests.
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS, SC } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Gloomling, gloomMat, sootGeo, sulkEye } from './entities.js';
import { Blossom, Summit } from './quests.js';

const v3 = new THREE.Vector3();
const isl = (id) => ISLANDS.find((i) => i.id === id);

// ---------- layout (shared with cinder.js, which lays the lava) ----------
// Spoutfield: three runs of fountains, each a staircase toward a mesa. a: first fountain (design coords), d: direction.
const RUNS = [{ a: [8, -16], d: [0, -1] }, { a: [-16.4, 11.2], d: [-0.6, 0.8] }, { a: [14, 16], d: [0, 1] }];
const STEP = 3.6, SPOUT_H = [2.6, 5.0, 7.4], MESA_H = 9.8, MESA_R = 3.2, COL_R = 1.3, RUN_W = 3.4, FROZEN = 24, CYCLE = 5.5, LEAP = 2.6;
function runGeo(r) {
  const l = Math.hypot(r.d[0], r.d[1]), dx = r.d[0] / l, dz = r.d[1] / l, ax = r.a[0] * SC, az = r.a[1] * SC, at = (t) => [ax + dx * t, az + dz * t];
  return { dx, dz, spouts: [0, 1, 2].map((k) => at(STEP * k)), mesa: at(STEP * 2 + 5.5), end: at(STEP * 2 + 2), chimney: [ax + dx * (STEP * 2 + 5.5) - dz * 6.6, az + dz * (STEP * 2 + 5.5) + dx * 6.6] };
}
const GEO = RUNS.map(runGeo);
// Pumice Drift: the lake, the bell islets and the little islet in the middle (world offsets from the isle's centre)
const LAKE_R = 31, BELL_ISLETS = [200, 320, 80].map((deg) => [Math.cos(deg * Math.PI / 180) * 16.8, Math.sin(deg * Math.PI / 180) * 16.8, 3.2]), MID_ISLET = [0, 0, 2.4];
// Cinder Hollow: three nests at the ends of its paths, a lava creek across the way in, a spire for the blossom
const NESTS = [[-22, -8], [22, -10], [0, -24]], CREEK = { z: 16 * SC, w: 2.9, x: 35 }, SPIRE = [-13, 27];

const segDist = (x, z, a, b) => { const dx = b[0] - a[0], dz = b[1] - a[1], t = Math.max(0, Math.min(1, ((x - a[0]) * dx + (z - a[1]) * dz) / (dx * dx + dz * dz))); return Math.hypot(x - a[0] - dx * t, z - a[1] - dz * t); };
// Is there lava at this world offset (wx, wz) from the centre of isle `id`?
export function lavaAt(id, wx, wz) {
  if (id === 'cspout') return GEO.some((g) => segDist(wx, wz, g.spouts[0], g.end) < RUN_W && Math.hypot(wx - g.mesa[0], wz - g.mesa[1]) > MESA_R + 0.3);
  if (id === 'craft') return Math.hypot(wx, wz) < LAKE_R && ![...BELL_ISLETS, MID_ISLET].some(([x, z, r]) => Math.hypot(wx - x, wz - z) < r + 0.4);
  if (id === 'chollow') return Math.abs(wz - CREEK.z) < CREEK.w && Math.abs(wx) < CREEK.x;
  return false;
}
export const LAKE_ISLE = 'craft';

// ---------- cinderlings ----------
const cBody = sootGeo(0.72, [[1.4, 0.12, 0.7, 0.55], [3.7, 0.7, 0.45, 0.45], [5.6, 0.7, 0.5, 0.45], [0.4, 0.75, 0.35, 0.4]]), cEyes = [sulkEye(0.15, -1), sulkEye(0.15, 1)];
class Cinderling extends Gloomling {
  constructor(pos, scene, isle) { super(pos, scene, isle); this.fearless = this.fireproof = this.wetHurts = true; this.hp = 3; this.speed = 4.3; this.reward = 4; this.lastSoak = 0; }
  build(g) {
    this.body = new THREE.Mesh(cBody, gloomMat({ color: 0x5a2010, emissive: 0xc83408, emissiveIntensity: 0.9, rim: 0xffa030 })); this.body.castShadow = true; this.body.position.y = 0.75; g.add(this.body);
    const em = new THREE.MeshBasicMaterial({ color: new THREE.Color(2, 1.7, 0.8) }); for (const sx of [-1, 1]) { const e = new THREE.Mesh(cEyes[sx < 0 ? 0 : 1], em); e.position.set(sx * 0.27, 0.92, 0.64); e.rotation.y = sx * 0.38; g.add(e); }
    this.flame = glowSprite(0xff7a2a, 3, 0.7); this.flame.position.y = 0.9; g.add(this.flame);
  }
  // Fire feeds it. Everything else hurts as usual.
  damage(n, from, G, knock, heavy) {
    if (G.spells.hitKind === 'fire' && this.frozen <= 0) { this.hp = 3; this.hitT = 0.15; this.flare = 1; burst(v3.set(this.pos.x, this.pos.y + 1, this.pos.z), { n: 16, color: 0xffb050, speed: 5, life: 0.5, size: 0.5, up: 3 }); G.hintOnce('cinderling', 'Cinderlings drink fire. Water hurts them, and wind on a wet one freezes it.', 9); return false; }
    return super.damage(n, from, G, knock, heavy);
  }
  update(dt, G) {
    if (!this.dead && this.soak > this.lastSoak + 0.5 && this.frozen <= 0) { // a fresh splash of water: steam, and it hurts
      this.hp -= 1; this.hitT = 0.25; sfx('burn', 0.7); burst(v3.set(this.pos.x, this.pos.y + 1, this.pos.z), { n: 20, color: 0xd8d8e0, speed: 4, life: 0.9, size: 0.7, up: 3 });
      if (this.hp <= 0) this.die(G, true);
    }
    this.lastSoak = this.soak; this.flare = Math.max(0, (this.flare || 0) - dt);
    super.update(dt, G); if (this.dead) return;
    const k = this.soak > 0 ? 0.3 : 1; this.body.material.emissiveIntensity = (0.6 + 0.3 * Math.sin(this.t * 9) + this.flare) * k; this.flame.scale.setScalar((2.6 + this.flare * 3) * k + 0.3);
    if (Math.random() < dt * 6 * k) spawn(v3.set(this.pos.x + (Math.random() - 0.5) * 0.8, this.pos.y + 1.2, this.pos.z + (Math.random() - 0.5) * 0.8), { x: 0, y: 2 + Math.random() * 2, z: 0 }, { color: 0xff9a3a, life: 0.6, size: 0.25 });
  }
}

export class CIsles {
  constructor(G) {
    this.G = G; const s = G.scene, Q = G.quests, st = G.state; st.cisles = st.cisles || {}; const C = st.cisles;
    for (const k of ['forge', 'bells', 'nests']) C[k] = C[k] || [0, 0, 0];
    const basalt = patchLit(new THREE.MeshLambertMaterial({ color: 0x3a3440, flatShading: true })), glassMat = patchLit(new THREE.MeshLambertMaterial({ color: 0x9a7ae8, emissive: 0x2a1648, flatShading: true }));
    this.basalt = basalt; this.lavaMat = new THREE.MeshBasicMaterial({ map: G.cinder.tex, color: new THREE.Color(1.6, 0.8, 0.45) });
    const W = (id, wx, wz, up = 0) => { const I = isl(id); return new THREE.Vector3(I.cx + wx, groundAt(I.cx + wx, I.cz + wz, I.cy + 30) + up, I.cz + wz); };
    const summit = (id, isle, pos, r) => { Q.blossoms[id] = new Blossom(id, isle, pos.clone().setY(pos.y + 1.3), s); Q.summits.push(new Summit(id, pos, r)); };
    const column = (x, z, base, top, r, mat = basalt, seg = 7) => { const m = new THREE.Mesh(new THREE.CylinderGeometry(r * 0.94, r, top - base, seg), mat); m.position.set(x, (top + base) / 2, z); m.castShadow = m.receiveShadow = true; s.add(m); const p = { x, z, r, top, bottom: base, solid: true }; G.platforms.push(p); return { m, p }; };

    // ----- Spoutfield -----
    this.spouts = []; this.forges = [];
    GEO.forEach((g, ri) => {
      const base = W('cspout', g.spouts[0][0], g.spouts[0][1]).y; // every step of a run is measured from the same height
      g.spouts.forEach(([wx, wz], k) => {
        const b = W('cspout', wx, wz), h = base + SPOUT_H[k] - b.y, grp = new THREE.Group(); grp.position.copy(b); grp.userData.level = 'cspout'; s.add(grp);
        const mouth = new THREE.Mesh(new THREE.TorusGeometry(1.25, 0.3, 6, 12), basalt); mouth.rotation.x = Math.PI / 2; mouth.position.y = 0.2; grp.add(mouth);
        const geo = new THREE.CylinderGeometry(COL_R * 0.85, COL_R, 1, 7); geo.translate(0, 0.5, 0);
        const lava = new THREE.Mesh(geo, this.lavaMat); lava.scale.y = 0.01; grp.add(lava);
        const rock = new THREE.Mesh(geo, basalt); rock.scale.y = h; rock.visible = false; rock.castShadow = true; grp.add(rock);
        const glow = glowSprite(0xff7a30, 4, 0.7); glow.position.y = 1; grp.add(glow);
        const plat = { x: b.x, z: b.z, r: COL_R + 0.1, top: -1e4, bottom: -1e4 - 1, solid: true, base: b.y }; G.platforms.push(plat);
        this.spouts.push({ run: ri, k, pos: b, h, phase: ri * 1.7 + k * (CYCLE / 3), lava, rock, glow, plat, frozen: 0, lift: 0 });
      });
      const [mx, mz] = g.mesa, mb = W('cspout', mx, mz), mesa = column(mb.x, mb.z, mb.y - 3, base + MESA_H, MESA_R, basalt, 6);
      const f = { i: ri, pos: new THREE.Vector3(mb.x, base + MESA_H, mb.z), lit: false, radius: 12 }, fg = new THREE.Group(); fg.position.copy(f.pos); s.add(fg);
      const bowl = new THREE.Mesh(new THREE.CylinderGeometry(1.1, 0.7, 0.9, 8), patchLit(new THREE.MeshLambertMaterial({ color: 0x5a4a52, flatShading: true }))); bowl.position.y = 0.45; bowl.castShadow = true; fg.add(bowl);
      const coal = new THREE.Mesh(new THREE.CircleGeometry(0.95, 10).rotateX(-Math.PI / 2), new THREE.MeshBasicMaterial({ color: 0x2a2228 })); coal.position.y = 0.91; fg.add(coal);
      f.coal = coal; f.flame = glowSprite(0xffa040, 0.01, 0.95); f.flame.position.y = 1.8; fg.add(f.flame); f.beacon = glowSprite(0xffc070, 6, 0.25); f.beacon.position.y = 6; fg.add(f.beacon);
      this.forges.push(f);
      if (ri === 0) { const [cx, cz] = g.chimney, cb = W('cspout', cx, cz), ch = column(cb.x, cb.z, cb.y - 3, base + 12.2, 2.2, basalt, 6); summit('cspout-chimney', 'cspout', new THREE.Vector3(cb.x, base + 12.2, cb.z), 2.2); colliders.push({ x: cb.x, z: cb.z, r: 2.2, top: base + 12.2, camOnly: true }); }
      colliders.push({ x: mb.x, z: mb.z, r: MESA_R, top: base + MESA_H, camOnly: true });
    });
    this.hearts = { cspout: new Heart(P('cspout', -4, 0), s, 0.9) };

    // ----- Pumice Drift -----
    const I = isl('craft'), lavaY = groundAt(I.cx, I.cz, I.cy + 5); this.lakeY = lavaY; this.lakeC = new THREE.Vector3(I.cx, lavaY, I.cz);
    this.bells = [];
    BELL_ISLETS.forEach(([wx, wz, r], i) => {
      const x = I.cx + wx, z = I.cz + wz, top = lavaY + 1.6; column(x, z, lavaY - 4, top, r, basalt, 8);
      const g = new THREE.Group(); g.position.set(x, top, z); s.add(g);
      const post = new THREE.Mesh(new THREE.CylinderGeometry(0.14, 0.18, 3.4, 6), basalt); post.position.y = 1.7; g.add(post);
      const arm = new THREE.Mesh(new THREE.BoxGeometry(1.8, 0.16, 0.16), basalt); arm.position.y = 3.3; g.add(arm);
      const bell = new THREE.Mesh(new THREE.CylinderGeometry(0.35, 0.85, 1.3, 10, 1, true), patchLit(new THREE.MeshLambertMaterial({ color: 0xb8a0f0, emissive: 0x241040, side: THREE.DoubleSide, flatShading: true }))); bell.position.set(0, 2.5, 0); bell.castShadow = true;
      const hang = new THREE.Group(); hang.position.set(0.8, 3.2, 0); bell.position.set(0, -0.75, 0); hang.add(bell); g.add(hang);
      const shine = glowSprite(0xd0b8ff, 0.01, 0.9); shine.position.set(0.8, 2.4, 0); g.add(shine);
      colliders.push({ x, z, r: 0.4, top: top + 3.4 });
      this.bells.push({ i, pos: new THREE.Vector3(x + 0.8, top + 2.4, z), hang, shine, rung: false, swing: 0 });
    });
    { const [wx, wz, r] = MID_ISLET, x = I.cx + wx, z = I.cz + wz; column(x, z, lavaY - 4, lavaY + 1.2, r, basalt, 7); summit('craft-isle', 'craft', new THREE.Vector3(x, lavaY + 1.2, z), r); }
    this.rafts = [];
    const pumice = patchLit(new THREE.MeshLambertMaterial({ color: 0xb8aa9a, flatShading: true }));
    for (let k = 0; k < 5; k++) {
      const a = k / 5 * Math.PI * 2 + 0.4, rr = 24 + (k % 2) * 3, geo = new THREE.DodecahedronGeometry(1, 1), pa = geo.attributes.position;
      for (let i = 0; i < pa.count; i++) { const n = 0.85 + Math.abs(Math.sin(pa.getX(i) * 7.1 + pa.getZ(i) * 3.3 + k)) * 0.3; pa.setXYZ(i, pa.getX(i) * 2.1 * n, pa.getY(i) * 0.55 * n, pa.getZ(i) * 2.1 * n); }
      geo.computeVertexNormals(); const m = new THREE.Mesh(geo, pumice); m.castShadow = m.receiveShadow = true; m.userData.level = 'craft'; s.add(m);
      const p = { x: 0, z: 0, r: 2, top: lavaY + 0.55, bottom: lavaY - 0.6, solid: true, vx: 0, vz: 0, raft: true };
      const raft = { m, p, a, rr, push: new THREE.Vector2(), bob: k }; this.placeRaft(raft); G.platforms.push(p); this.rafts.push(raft);
    }
    this.hearts.craft = new Heart(P('craft', 0, -30), s, 0.9);

    // ----- Cinder Hollow -----
    this.nests = []; this.cinderlings = [];
    NESTS.forEach(([lx, lz], i) => {
      const p = P('chollow', lx, lz), g = new THREE.Group(); g.position.copy(p); s.add(g);
      const heap = new THREE.Mesh(new THREE.ConeGeometry(2.2, 2, 9), basalt); heap.position.y = 1; heap.castShadow = true; g.add(heap);
      const coals = new THREE.Mesh(new THREE.SphereGeometry(1.1, 10, 6, 0, Math.PI * 2, 0, Math.PI / 2), new THREE.MeshBasicMaterial({ color: new THREE.Color(1.8, 0.6, 0.15) })); coals.position.y = 1.7; g.add(coals);
      const glow = glowSprite(0xff6a20, 7, 0.75); glow.position.y = 2.4; g.add(glow);
      colliders.push({ x: p.x, z: p.z, r: 1.9, top: p.y + 1.8 });
      this.nests.push({ i, pos: p, top: p.clone().setY(p.y + 2), coals, glow, heap, out: false, douse: 0, hitCd: 0, spawnT: 2 + i * 2.5, kids: [] });
    });
    for (const [lx, lz] of [[-8, 6], [9, 2], [-4, -12], [12, -16]]) { const c = new Cinderling(P('chollow', lx, lz), s, 'chollow'); G.gloomlings.push(c); this.cinderlings.push(c); }
    { const sb = P('chollow', SPIRE[0], SPIRE[1]); column(sb.x, sb.z, sb.y - 3, sb.y + 7.2, 2, basalt, 6); colliders.push({ x: sb.x, z: sb.z, r: 2, top: sb.y + 7.2, camOnly: true }); summit('chollow-spire', 'chollow', new THREE.Vector3(sb.x, sb.y + 7.2, sb.z), 2); }
    this.hearts.chollow = new Heart(P('chollow', 0, 0), s, 0.9);
    Q.all = Object.values(Q.blossoms);

    // a few motes on every isle (added after every other mote, so old saves keep their indices)
    for (const [id, lx, lz, up] of [['cspout', 30, -6, 1.2], ['cspout', 22, 10, 1.2], ['cspout', -20, -4, 1.2], ['cspout', -24, 18, 1.2], ['craft', -34, 6, 1.2], ['craft', -14, 24, 1.2], ['craft', 10, -30, 1.2], ['craft', 30, 12, 1.2], ['chollow', 4, 30, 1.2], ['chollow', -16, 0, 1.2], ['chollow', 18, 8, 1.2], ['chollow', 0, -14, 1.2]]) G.motes.add(P(id, lx, lz, up));
    for (const f of this.forges) { G.motes.add(f.pos.clone().setY(f.pos.y + 1.4)); G.motes.add(f.pos.clone().add(new THREE.Vector3(1.6, 1.2, 0))); }
    for (const b of this.bells) G.motes.add(b.pos.clone().setY(b.pos.y - 1.4));
  }

  lights() { return this.forges; }
  restore() {
    const C = this.G.state.cisles;
    this.forges.forEach((f, i) => { if (C.forge[i]) this.kindle(f, true); });
    this.bells.forEach((b, i) => { if (C.bells[i]) this.ring(b, true); });
    this.nests.forEach((n, i) => { if (C.nests[i]) this.quench(n, true); });
    this.progress();
  }
  progress() { const C = this.G.state.cisles, n = (a) => a.filter(Boolean).length; this.hearts.cspout.setProgress(n(C.forge)); this.hearts.craft.setProgress(n(C.bells)); this.hearts.chollow.setProgress(n(C.nests)); }
  announce(key, i, small, goal, all) {
    const G = this.G, C = G.state.cisles; C[key][i] = 1; const n = C[key].filter(Boolean).length; this.progress();
    if (n < 3) { G.ui.banner(small, `${n} of 3`, ''); G.ui.objective(`${goal} &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three', 'The heart stirs', all); G.ui.objective(all, 14); }
    G.save();
  }

  // ---------- Spoutfield ----------
  kindle(f, quiet) {
    f.lit = true; f.coal.material.color.setRGB(2, 0.9, 0.3); f.flame.scale.set(3.2, 4.2, 1); f.beacon.visible = false; if (quiet) return;
    sfx('brazier'); rumble(0.6, 0.6, 300); burst(f.pos.clone().setY(f.pos.y + 1.2), { n: 50, color: 0xffb050, speed: 7, life: 1, size: 0.6, up: 3 });
    this.announce('forge', f.i, 'a forge burns', 'Light the three forges of Spoutfield', 'Go to the heartstone in the middle of Spoutfield');
  }
  freeze(sp) { sp.frozen = FROZEN; sp.rock.visible = true; sp.rock.scale.y = sp.h; sp.lava.scale.y = 0.01; sp.plat.top = sp.pos.y + sp.h; sp.plat.bottom = sp.pos.y - 2; sfx('terra'); burst(sp.pos.clone().setY(sp.pos.y + sp.h), { n: 30, color: 0xd8d8e0, speed: 5, life: 1, size: 0.7, up: 3 }); this.G.hintOnce('spout', 'Water froze the fountain mid-leap. The stone holds for a while; fire melts it. Freeze the whole run and climb it.', 10); }
  melt(sp) { sp.frozen = 0; sp.rock.visible = false; sp.plat.top = -1e4; sp.plat.bottom = -1e4 - 1; burst(sp.pos.clone().setY(sp.pos.y + sp.h * 0.6), { n: 24, color: 0xff7a30, speed: 5, life: 0.8, size: 0.5 }); }
  leap(sp, t) { const ph = ((t + sp.phase) % CYCLE + CYCLE) % CYCLE; if (ph > LEAP) return 0; return Math.min(1, ph / 0.4, (LEAP - ph) / 0.35); } // 0..1: how high the fountain is now

  // ---------- Pumice Drift ----------
  placeRaft(r) {
    const x = this.lakeC.x + Math.cos(r.a) * r.rr, z = this.lakeC.z + Math.sin(r.a) * r.rr, y = this.lakeY + 0.05 + Math.sin(this.G.time * 1.3 + r.bob) * 0.06;
    r.m.position.set(x, y, z); r.p.x = x; r.p.z = z;
  }
  ring(b, quiet) {
    b.rung = true; b.shine.scale.setScalar(4); b.swing = 1; if (quiet) return;
    sfx('chime'); setTimeout(() => sfx('chime'), 180); rumble(0.4, 0.6, 200); burst(b.pos, { n: 40, color: 0xd8c0ff, speed: 6, life: 1, size: 0.5 });
    this.announce('bells', b.i, 'a glass bell rings', 'Ring the three glass bells of Pumice Drift', 'Go to the heartstone on the north shore');
  }

  // ---------- Cinder Hollow ----------
  quench(n, quiet) {
    n.out = true; n.coals.material.color.setRGB(0.18, 0.16, 0.2); n.glow.visible = false; for (const k of n.kids) if (!k.dead) k.die(this.G, true); if (quiet) return;
    sfx('splash'); sfx('burn'); rumble(0.6, 0.5, 300); burst(n.top, { n: 60, color: 0xd8d8e0, speed: 6, life: 1.4, size: 0.9, up: 4 });
    this.announce('nests', n.i, 'an ember nest goes out', 'Douse the three ember nests of Cinder Hollow', 'Go to the heartstone in the middle of the Hollow');
  }

  // ---------- spell hooks ----------
  waterAt(pos, r) {
    let hit = false; const t = this.G.time;
    for (const sp of this.spouts) if (!sp.frozen && this.leap(sp, t) > 0.3 && Math.hypot(sp.pos.x - pos.x, sp.pos.z - pos.z) < r + COL_R + 0.6 && pos.y > sp.pos.y - 1.5 && pos.y < sp.pos.y + sp.h + 2.5) { this.freeze(sp); hit = true; }
    for (const n of this.nests) if (!n.out && n.hitCd <= 0 && Math.hypot(n.pos.x - pos.x, n.pos.z - pos.z) < r + 2.2 && Math.abs(n.top.y - pos.y) < 4) {
      n.douse++; n.hitCd = 0.3; hit = true; burst(n.top, { n: 24, color: 0xd8d8e0, speed: 4, life: 1, size: 0.7, up: 3 }); sfx('burn', 0.6);
      if (n.douse >= 3) this.quench(n, false); else this.G.hintOnce('nest', 'The nest hisses. Keep the water coming.', 6);
    }
    return hit;
  }
  fireAt(pos, r) {
    let hit = false;
    for (const f of this.forges) if (!f.lit && Math.hypot(f.pos.x - pos.x, f.pos.z - pos.z) < r + 1.4 && pos.y > f.pos.y - 0.6 && pos.y < f.pos.y + r + 2) { this.kindle(f, false); hit = true; }
    for (const sp of this.spouts) if (sp.frozen && Math.hypot(sp.pos.x - pos.x, sp.pos.z - pos.z) < r + COL_R + 0.4 && pos.y > sp.pos.y - 1 && pos.y < sp.pos.y + sp.h + 1) { this.melt(sp); hit = true; }
    return hit;
  }
  gust(pl, f) {
    for (const b of this.bells) { const dx = b.pos.x - pl.pos.x, dz = b.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (!b.rung && d < 12 && Math.abs(b.pos.y - pl.pos.y) < 7 && (d < 2.5 || (dx * f.x + dz * f.z) / d > 0.6)) this.ring(b, false); else if (d < 12) b.swing = Math.max(b.swing, 0.4); }
    for (const r of this.rafts) {
      if (pl.standingOn === r.p) { r.push.x += f.x * 7.5; r.push.y += f.z * 7.5; burst(pl.pos, { n: 10, color: 0xcff6ff, speed: 4, life: 0.4, size: 0.35, flat: true }); this.G.hintOnce('sail', 'A gust from the raft fills it like a sail.', 7); continue; }
      const dx = r.p.x - pl.pos.x, dz = r.p.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 12 && (dx * f.x + dz * f.z) / (d || 1) > 0.6) { r.push.x += f.x * 6; r.push.y += f.z * 6; }
    }
  }
  targets(consider, wantFire, wantWater) {
    const t = this.G.time;
    if (wantWater) { for (const sp of this.spouts) if (!sp.frozen && this.leap(sp, t) > 0) consider(sp.pos.clone().setY(sp.pos.y + sp.h + 0.8), 0.3); for (const n of this.nests) if (!n.out) consider(n.top, 0.35); }
    if (wantFire) for (const f of this.forges) if (!f.lit && this.G.player.pos.y > f.pos.y - 2) consider(f.pos.clone().setY(f.pos.y + 1.1), 0.3);
    if (!wantFire && !wantWater) for (const b of this.bells) if (!b.rung) consider(b.pos, 0.15);
  }
  solidHit(p) { const t = this.G.time; return this.spouts.some((sp) => (sp.frozen || this.leap(sp, t) > 0.2) && Math.hypot(sp.pos.x - p.x, sp.pos.z - p.z) < COL_R + 0.4 && p.y < sp.pos.y + (sp.frozen ? sp.h + 0.2 : this.leap(sp, t) * sp.h + 1.3)) || /* frozen columns, and leaping lava, catch thrown water */ this.nests.some((n) => n.top.distanceTo(p) < 1.8); }
  interact(pl) {
    for (const f of this.forges) if (!f.lit && Math.hypot(f.pos.x - pl.x, f.pos.z - pl.z) < 3 && Math.abs(f.pos.y - pl.y) < 1.6) return { html: '<span class="btn x">X</span> Stoke the forge', act: () => this.kindle(f, false) };
    return null;
  }

  update(dt) {
    const G = this.G, pl = G.player, t = G.time;
    for (const id in this.hearts) this.hearts[id].update(dt, G);
    for (const b of this.bells) { b.swing = Math.max(0, b.swing - dt * 0.4); b.hang.rotation.z = Math.sin(t * 7) * 0.35 * b.swing; if (b.rung) b.shine.scale.setScalar(3 + Math.sin(t * 3 + b.i) * 0.4); }
    for (const f of this.forges) if (f.lit) f.flame.scale.set(3 + Math.sin(t * 9 + f.i) * 0.3, 4 + Math.sin(t * 7) * 0.4, 1);
    const lv = G.level;
    if (lv === 'cspout') for (const sp of this.spouts) {
      if (sp.frozen) { sp.frozen -= dt; const shake = sp.frozen < 3 ? Math.sin(t * 40) * 0.05 : 0; sp.rock.position.x = shake; if (sp.frozen <= 0) this.melt(sp); continue; }
      const k = this.leap(sp, t); sp.lava.scale.y = Math.max(0.01, k * sp.h); sp.glow.position.y = 0.6 + k * sp.h; sp.glow.scale.setScalar(3 + k * 3);
      if (k > 0 && Math.random() < dt * 20) spawn(v3.set(sp.pos.x + (Math.random() - 0.5), sp.pos.y + k * sp.h, sp.pos.z + (Math.random() - 0.5)), { x: (Math.random() - 0.5) * 4, y: 3 + Math.random() * 4, z: (Math.random() - 0.5) * 4 }, { color: 0xff8a3a, life: 0.9, size: 0.35, gravity: 14 });
      if (k <= 0 && ((t + sp.phase) % CYCLE) > CYCLE - 1 && Math.random() < dt * 10) spawn(v3.set(sp.pos.x, sp.pos.y + 0.3, sp.pos.z), { x: 0, y: 1.5, z: 0 }, { color: 0xff6a20, life: 0.5, size: 0.4 }); // a warning burble
      if (k > 0.2 && pl.iframes <= 0 && Math.hypot(pl.pos.x - sp.pos.x, pl.pos.z - sp.pos.z) < COL_R + 0.3 && pl.pos.y > sp.pos.y - 1 && pl.pos.y < sp.pos.y + k * sp.h + 0.5) { if (pl.hurt(sp.pos, G)) { sfx('burn'); pl.vel.y = 12; } }
    }
    if (lv === 'craft') for (const r of this.rafts) {
      const ox = r.p.x, oz = r.p.z, drag = Math.max(0, 1 - dt * 0.55); r.push.multiplyScalar(drag);
      // the current carries rafts round the lake; a push moves them across it
      r.a += dt * 1.1 / r.rr; let x = this.lakeC.x + Math.cos(r.a) * r.rr + r.push.x * dt, z = this.lakeC.z + Math.sin(r.a) * r.rr + r.push.y * dt;
      for (const [wx, wz, ir] of [...BELL_ISLETS, MID_ISLET]) { const ix = this.lakeC.x + wx, iz = this.lakeC.z + wz, d = Math.hypot(x - ix, z - iz), min = ir + 2.1; if (d < min) { x = ix + (x - ix) / d * min; z = iz + (z - iz) / d * min; r.push.multiplyScalar(0.3); } }
      for (const o of this.rafts) if (o !== r) { const d = Math.hypot(x - o.p.x, z - o.p.z); if (d < 4.1 && d > 0.01) { x = o.p.x + (x - o.p.x) / d * 4.1; z = o.p.z + (z - o.p.z) / d * 4.1; } }
      let rr = Math.hypot(x - this.lakeC.x, z - this.lakeC.z); rr = Math.min(LAKE_R - 2.3, Math.max(4.6, rr)); r.rr = rr; r.a = Math.atan2(z - this.lakeC.z, x - this.lakeC.x);
      this.placeRaft(r); r.p.vx = (r.p.x - ox) / Math.max(dt, 1e-4); r.p.vz = (r.p.z - oz) / Math.max(dt, 1e-4); r.m.rotation.y += dt * 0.08;
    }
    if (lv === 'chollow') for (const n of this.nests) {
      n.hitCd -= dt; if (n.out) continue; n.coals.scale.setScalar(1 + Math.sin(t * 5 + n.i) * 0.06); n.glow.scale.setScalar(6.5 + Math.sin(t * 4 + n.i) * 0.6);
      n.kids = n.kids.filter((k) => !k.dead);
      if (Math.hypot(pl.pos.x - n.pos.x, pl.pos.z - n.pos.z) < 34 && n.kids.length < 2 && (n.spawnT -= dt) <= 0) {
        n.spawnT = 8; const c = new Cinderling(n.pos.clone().add(new THREE.Vector3(Math.random() - 0.5, 2.2, Math.random() - 0.5)), G.scene, 'chollow'); c.air = true; c.vel.set((Math.random() - 0.5) * 6, 8, (Math.random() - 0.5) * 6); c.add = true;
        G.gloomlings.push(c); n.kids.push(c); burst(n.top, { n: 20, color: 0xff8a3a, speed: 5, life: 0.6, size: 0.5, up: 3 }); sfx('burn', 0.5);
      }
      if (Math.random() < dt * 8) spawn(v3.set(n.top.x + (Math.random() - 0.5) * 1.5, n.top.y, n.top.z + (Math.random() - 0.5) * 1.5), { x: 0, y: 2 + Math.random() * 3, z: 0 }, { color: 0xff8a3a, life: 1, size: 0.3 });
    }
  }
}

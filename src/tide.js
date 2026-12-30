// Tidewell, the sea world: a basin ringed by a rock rim, holding a sea that breathes in and out.
// Its rule is the tide. At low tide sandbars come out of the water and you can walk them; at high tide they drown, but
// driftwood rafts float up with the water. Deep water sweeps you back to the last dry ground above the high-tide line.
// Terra pillars stand above even the high tide, so they make stepping stones across the deep. Three conch shrines stand on
// rocks out in the water, each reached a different way: the east by the sandbar at low tide, the west by Terra pillars over
// the deep, the north by the rafts at high tide. Sound all three and the Tide Heart can wake.
import * as THREE from 'three';
import { P, groundAt, ISLANDS, TSHRINES, TBARS, TSEA } from './world.js';
import { patchLit, makeWater } from './shaders.js';
import { burst, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart } from './entities.js';
import { Blossom, Summit } from './quests.js';

const v3 = new THREE.Vector3();
export const TIDE_T = { low: 18, rise: 8, high: 18, fall: 8 }; // seconds in each part of the cycle
const PERIOD = TIDE_T.low + TIDE_T.rise + TIDE_T.high + TIDE_T.fall, DEEP = 1.0; // water deeper than this sweeps you away
const STUMPS = [17, 22, 27]; // world distance from the centre to the old pillar stones on the way west
const RAFTS = [[0, -11], [0, -14.5], [0.5, -18], [0.5, -21]];

function rngf(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
const sstep = (a, b, x) => { const t = Math.min(1, Math.max(0, (x - a) / (b - a))); return t * t * (3 - 2 * t); };

export class Tide {
  constructor(G) {
    this.G = G; const s = G.scene, Q = G.quests, st = G.state; st.tide = st.tide || {}; st.tide.shrines = st.tide.shrines || [0, 0, 0];
    const I = this.isl = ISLANDS.find((i) => i.id === 'tide'), S = I.S; this.cy = I.cy;
    const rock = patchLit(new THREE.MeshLambertMaterial({ color: 0x7a7a82, flatShading: true })), wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a6a48, flatShading: true }));
    const shell = patchLit(new THREE.MeshLambertMaterial({ color: 0xf0d8c8, emissive: 0x2a1810, flatShading: true }));
    const lv = (o) => { o.userData.level = 'tide'; s.add(o); return o; };
    this.level = TSEA.low; this.phase = 'low';

    // ----- the sea: one disc inside the rim, rising and falling -----
    this.sea = lv(makeWater(36.5 * S)); this.sea.position.set(I.cx, this.cy + this.level, I.cz); this.sea.renderOrder = 2; this.sea.material.side = THREE.DoubleSide;

    // ----- the three conch shrines, on their rocks -----
    this.shrines = TSHRINES.map((t, i) => { const p = P('tide', t.x, t.z), g = lv(new THREE.Group()); g.position.copy(p); g.rotation.y = Math.atan2(I.cx - p.x, I.cz - p.z);
      const ped = new THREE.Mesh(new THREE.CylinderGeometry(0.5, 0.75, 1.3, 7), rock); ped.position.y = 0.65; ped.castShadow = true; g.add(ped);
      const conch = new THREE.Group(); conch.position.y = 1.75; conch.rotation.z = Math.PI / 2.3; g.add(conch);
      for (let k = 0; k < 5; k++) { const m = new THREE.Mesh(new THREE.SphereGeometry(0.5 - k * 0.08, 10, 8), shell); m.position.set(0, k * 0.22, 0); m.scale.set(1, 0.8, 1); conch.add(m); }
      const lip = new THREE.Mesh(new THREE.ConeGeometry(0.42, 0.9, 10, 1, true), shell); lip.position.y = -0.4; lip.rotation.x = Math.PI; conch.add(lip);
      const arch = new THREE.Mesh(new THREE.TorusGeometry(1.6, 0.2, 6, 18, Math.PI), rock); arch.position.y = 0.1; g.add(arch);
      const glow = glowSprite(0x9ae8ff, 5, 0); glow.position.y = 1.9; g.add(glow);
      const beacon = glowSprite(0x9ae8ff, 2.2, 0.55); beacon.position.y = 3.6; g.add(beacon);
      return { i, pos: p, conch, glow, beacon, set: false, t: 0 }; });
    G.allLamps.push(...this.shrines); for (const c of this.shrines) { Object.defineProperty(c, 'radius', { get: () => c.set ? 15 : 0 }); Object.defineProperty(c, 'lit', { get: () => c.set }); }

    // ----- driftwood rafts on the north way: they float up with the tide -----
    this.rafts = RAFTS.map(([lx, lz], k) => { const x = I.cx + lx * S, z = I.cz + lz * S, bed = groundAt(x, z, this.cy + 10), g = lv(new THREE.Group());
      for (let j = -2; j <= 2; j++) { const log = new THREE.Mesh(new THREE.CylinderGeometry(0.3, 0.3, 3.2, 7), wood); log.rotation.z = Math.PI / 2; log.position.z = j * 0.62; log.castShadow = true; g.add(log); }
      const tie = new THREE.Mesh(new THREE.BoxGeometry(0.2, 0.25, 3.2), wood); tie.position.y = 0.25; g.add(tie); g.rotation.y = k * 0.7;
      const p = { x, z, r: 1.6, top: bed + 0.35, bottom: bed - 0.4, solid: true, vy: 0 }; G.platforms.push(p); return { p, mesh: g, bed }; });

    // ----- the sea stack: a heart blossom for whoever climbs it from a raft or a pillar at high tide -----
    { const lx = 3.4, lz = -16, x = I.cx + lx * S, z = I.cz + lz * S, bed = groundAt(x, z, this.cy + 10), top = this.cy + TSEA.high + 0.35 + 3.1, h = top - bed;
      const col = new THREE.Mesh(new THREE.CylinderGeometry(1.25, 1.7, h + 1, 8, 3), rock); col.position.set(x, bed + (h - 1) / 2, z); col.castShadow = col.receiveShadow = true; lv(col);
      G.platforms.push({ x, z, r: 1.35, top, bottom: bed - 1, solid: true }); this.stack = { x, z, top };
      Q.blossoms['tide-stack'] = new Blossom('tide-stack', 'tide', new THREE.Vector3(x + 0.5, top + 1.3, z), s); Q.summits.push(new Summit('tide-stack', new THREE.Vector3(x, top, z), 1.4)); Q.all = Object.values(Q.blossoms); }

    // ----- the old pillar stones west: Terra finds them through the water -----
    { const W = P('tide', TSHRINES[1].x, TSHRINES[1].z), dx = W.x - I.cx, dz = W.z - I.cz, d = Math.hypot(dx, dz), ux = dx / d, uz = dz / d;
      this.stumps = STUMPS.map((r) => { const x = I.cx + ux * r, z = I.cz + uz * r, y = groundAt(x, z, this.cy + 10), ring = new THREE.Mesh(new THREE.TorusGeometry(1.5, 0.28, 6, 14), rock); ring.rotation.x = Math.PI / 2; ring.position.set(x, y + 0.1, z); lv(ring);
        const gl = glowSprite(0xc8ffd8, 2.6, 0.5); gl.position.set(x, y + 0.6, z); lv(gl); return { pos: new THREE.Vector3(x, y + 0.3, z), gl }; }); }

    // ----- the Tide Heart on the dune -----
    this.heart = new Heart(P('tide', 0, 0), s, 1); this.heart.mat.color.setHex(0x4ab0d8);

    // ----- gulls wheeling over the water -----
    this.gulls = lv(new THREE.Group()); this.gulls.position.set(I.cx, this.cy + 22, I.cz);
    { const gm = new THREE.MeshBasicMaterial({ color: 0xf4f8fa, side: THREE.DoubleSide }); for (let k = 0; k < 7; k++) { const b = new THREE.Group(); for (const sx of [-1, 1]) { const w = new THREE.Mesh(new THREE.PlaneGeometry(1.1, 0.28), gm); w.position.x = sx * 0.5; w.rotation.z = sx * 0.35; b.add(w); } b.userData = { r: 14 + k * 6, a: k * 0.9, y: (k % 3) * 3, sp: 0.18 + (k % 4) * 0.05 }; this.gulls.add(b); } }

    // ----- shells, driftwood, weed and rocks: seeded, clear of the routes -----
    { const RR = rngf(91), keep = [...TSHRINES.map((t) => [t.x, t.z, 6]), [0, 0, 6], ...RAFTS.map(([x, z]) => [x, z, 2.5]), [3.4, -16, 3]];
      const nearBar = (x, z) => TBARS.some((b) => b.some((q) => Math.hypot(x - q[0], z - q[1]) < 2.5)) || (Math.abs(x) < 2.6 && z > 10);
      const ok = (lx, lz) => Math.hypot(lx, lz) < 37 && !nearBar(lx, lz) && !keep.some(([x, z, r]) => Math.hypot(lx - x, lz - z) < r);
      const shellM = new THREE.InstancedMesh(new THREE.ConeGeometry(0.22, 0.4, 7), shell, 80), weed = new THREE.InstancedMesh(new THREE.ConeGeometry(0.15, 1.6, 4).translate(0, 0.8, 0), patchLit(new THREE.MeshLambertMaterial({ color: 0x3f8a56, flatShading: true })), 120);
      const stoneM = new THREE.InstancedMesh(new THREE.DodecahedronGeometry(1, 0), rock, 40), logM = new THREE.InstancedMesh(new THREE.CylinderGeometry(0.22, 0.28, 3, 6), wood, 16);
      const m4 = new THREE.Matrix4(), q = new THREE.Quaternion(), sc = new THREE.Vector3(); let ns = 0, nw = 0, nr = 0, nl = 0;
      for (let tries = 0; tries < 4000 && (ns < 80 || nw < 120 || nr < 40 || nl < 16); tries++) {
        const lx = (RR() * 2 - 1) * 38, lz = (RR() * 2 - 1) * 38; if (!ok(lx, lz)) continue; const p = P('tide', lx, lz), hy = p.y - this.cy, k = RR();
        if (hy < TSEA.low - 0.3 && nw < 120) { for (let j = 0; j < 4 && nw < 120; j++) { q.setFromEuler(new THREE.Euler((RR() - 0.5) * 0.4, 0, (RR() - 0.5) * 0.4)); const h = 0.6 + RR() * 1.2; m4.compose(v3.set(p.x + (RR() - 0.5) * 1.5, p.y - 0.1, p.z + (RR() - 0.5) * 1.5), q, sc.set(1, h, 1)); weed.setMatrixAt(nw++, m4); } }
        else if (k < 0.45 && ns < 80) { q.setFromEuler(new THREE.Euler(Math.PI / 2, RR() * 6, 0)); m4.compose(v3.set(p.x, p.y + 0.15, p.z), q, sc.setScalar(0.7 + RR() * 0.8)); shellM.setMatrixAt(ns++, m4); }
        else if (k < 0.75 && nr < 40) { q.setFromEuler(new THREE.Euler(RR(), RR() * 6, RR())); const r = 0.5 + RR() * 1.3; m4.compose(v3.set(p.x, p.y + r * 0.2, p.z), q, sc.set(r, r * 0.7, r)); stoneM.setMatrixAt(nr++, m4); }
        else if (nl < 16 && hy > TSEA.low) { q.setFromEuler(new THREE.Euler(0, RR() * 6, Math.PI / 2)); m4.compose(v3.set(p.x, p.y + 0.2, p.z), q, sc.setScalar(0.8 + RR() * 0.5)); logM.setMatrixAt(nl++, m4); } }
      shellM.count = ns; weed.count = nw; stoneM.count = nr; logM.count = nl; for (const im of [shellM, weed, stoneM, logM]) { im.castShadow = true; lv(im); } }

    // ----- motes: along the sandbars (low tide), up the causeway, on the rim, and over the deep (for gliders and pillar-hoppers) -----
    for (const b of TBARS) for (let k = 1; k < b.length; k++) G.motes.add(P('tide', (b[k - 1][0] + b[k][0]) / 2, (b[k - 1][1] + b[k][1]) / 2, 1.2));
    for (const [lx, lz] of [[0, 30], [0, 20], [-34, 0], [34, 4], [-24, 26], [24, 26], [-20, -26], [20, -24]]) G.motes.add(P('tide', lx, lz, 1.2));
    for (const st of this.stumps) G.motes.add(st.pos.clone().setY(this.cy + TSEA.high + 3.6));
    for (const r of this.rafts.slice(1, 3)) G.motes.add(new THREE.Vector3(r.p.x, this.cy + TSEA.high + 2.2, r.p.z));

    this.hud(); this.safe = null;
  }

  // ---------- the tide gauge ----------
  hud() {
    const bar = document.createElement('div'); bar.style.cssText = 'position:absolute;left:0;top:10.5vh;display:none;align-items:center;gap:1vh;font:2.2vh sans-serif;color:#e0f6ff;text-shadow:0 1px 3px #000';
    bar.innerHTML = '<span style="font-size:3vh">&#8776;</span><div style="width:18vh;height:1.2vh;background:rgba(11,13,22,.75);overflow:hidden;border:.2vh solid rgba(241,228,194,.45)"><div class="tfill" style="height:100%;width:0;background:#4fa6d6"></div></div><span class="tlab"></span>';
    (document.getElementById('hud') || document.body).appendChild(bar); this.bar = bar; this.fill = bar.querySelector('.tfill'); this.lab = bar.querySelector('.tlab');
  }

  restore() { const T = this.G.state.tide; this.shrines.forEach((c, i) => { if (T.shrines[i]) this.sound(c, true); }); this.heart.setProgress(Math.min(this.G.deep?.due ? 2 : 3, T.shrines.filter(Boolean).length)); }

  interact(pl) {
    if (this.G.level !== 'tide') return null;
    for (const c of this.shrines) if (!c.set && c.pos.distanceTo(pl) < 3.4) return { html: '<span class="btn x">X</span> Sound the conch', act: () => this.sound(c, false) };
    return null;
  }
  sound(c, quiet) {
    const G = this.G; c.set = true; c.glow.material.opacity = 0.7; c.beacon.visible = false; G.state.tide.shrines[c.i] = 1; const n = G.state.tide.shrines.filter(Boolean).length; const ours = !quiet && this.G.deep?.story; this.heart.setProgress(ours ? Math.min(2, n) : n);
    if (quiet) return;
    c.t = 2.5; sfx('horn'); sfx('wisp'); rumble(0.6, 0.5, 400); burst(c.pos.clone().setY(c.pos.y + 1.8), { n: 70, color: 0x9ae8ff, speed: 7, life: 1.3, size: 0.5 });
    if (ours && G.deep.sounded(n)) return;
    if (n < 3) { G.ui.banner('the conch sounds', `${n} of 3`, 'The sea answers'); G.ui.objective(`Sound the three conch shrines of Tidewell &nbsp; ${n} / 3`, 9); }
    else { G.ui.banner('all three sound', 'The Tide Heart stirs', 'Go to the heart on the dune'); G.ui.objective('Wake the Tide Heart', 14); }
    G.save();
  }

  // ---------- spells: Terra finds the old pillar stones under the water ----------
  targets(consider) {
    const G = this.G; if (G.level !== 'tide' || G.spells.kind !== 'terra') return; const pl = G.player.pos;
    for (const st of this.stumps) { const d = Math.hypot(st.pos.x - pl.x, st.pos.z - pl.z); if (d > 2) consider(st.pos, 0.6); }
  }
  gust() {}
  waterAt() { return false; }
  fireAt() { return false; }
  solidHit() { return false; }

  get seaY() { return this.cy + this.level; }
  // where the tide stands at a time: 0 low, 1 high
  tideK(t) { const T = TIDE_T, u = t % PERIOD; if (u < T.low) return 0; if (u < T.low + T.rise) return sstep(0, 1, (u - T.low) / T.rise); if (u < T.low + T.rise + T.high) return 1; return 1 - sstep(0, 1, (u - T.low - T.rise - T.high) / T.fall); }

  update(dt) {
    const G = this.G, pl = G.player, here = G.level === 'tide'; this.heart.update(dt, G);
    if (!here) { this.bar.style.display = 'none'; return; }
    // the tide
    const out = !!G.deep?.low, u = out ? 0 : G.time % PERIOD, T = TIDE_T, k = out ? 0 : this.tideK(G.time), was = this.phase;
    this.phase = u < T.low ? 'low' : u < T.low + T.rise ? 'rising' : u < T.low + T.rise + T.high ? 'high' : 'falling';
    this.level = TSEA.low + (TSEA.high - TSEA.low) * k; const sy = this.seaY;
    this.sea.position.y = sy + Math.sin(G.time * 0.9) * 0.04;
    this.bar.style.display = 'flex'; this.fill.style.width = `${(k * 100).toFixed(1)}%`; this.lab.textContent = { low: 'low tide', rising: 'rising', high: 'high tide', falling: 'ebbing' }[this.phase];
    if (was !== this.phase && (this.phase === 'rising' || this.phase === 'falling')) { sfx('splash'); if (this.phase === 'rising') G.hintOnce('tide-turn', 'The tide is turning. The sandbars will drown soon: get to high ground.', 7); }
    // rafts float on the water, or rest on the bed
    for (const r of this.rafts) { const p = r.p, before = p.top; p.top = Math.max(sy, r.bed) + 0.35; p.bottom = p.top - 0.7; p.vy = (p.top - before) / Math.max(dt, 1e-4) || 1e-6; r.mesh.position.set(p.x, p.top - 0.3, p.z); r.mesh.rotation.x = Math.sin(G.time * 1.2 + p.x) * (sy > r.bed ? 0.04 : 0); }
    for (const st of this.stumps) st.gl.material.opacity = 0.35 + 0.2 * Math.sin(G.time * 2 + st.pos.x);
    for (const c of this.shrines) { c.beacon.scale.setScalar(2.2 + Math.sin(G.time * 3 + c.i) * 0.3); if (c.t > 0) { c.t -= dt; c.conch.rotation.y += dt * 6; } }
    for (const b of this.gulls.children) { const d = b.userData; d.a += dt * d.sp; b.position.set(Math.cos(d.a) * d.r, d.y + Math.sin(d.a * 2) * 1.5, Math.sin(d.a) * d.r); b.rotation.y = -d.a; b.children.forEach((w, j) => { w.rotation.z = (j ? 1 : -1) * (0.35 + Math.sin(G.time * 5 + d.r) * 0.3); }); }
    // the deep: water over your waist sweeps you back to dry ground
    const p = pl.pos, busy = G.cut || G.voyage.travel || pl.frozen;
    if (pl.grounded && !pl.standingOn && p.y > this.cy + TSEA.high + 0.3) (this.safe = this.safe || new THREE.Vector3()).copy(p);
    if (!busy && p.y < sy - DEEP && Math.hypot(p.x - this.isl.cx, p.z - this.isl.cz) < 36.5 * this.isl.S) this.sweep();
    else if (!busy && pl.grounded && p.y < sy - 0.2 && Math.random() < dt * 4) burst(v3.set(p.x, sy, p.z), { n: 4, color: 0xdff4ff, speed: 2, life: 0.5, size: 0.3, flat: true });
  }
  sweep() {
    const G = this.G, pl = G.player; sfx('splash'); burst(v3.set(pl.pos.x, this.seaY, pl.pos.z), { n: 36, color: 0xdff4ff, speed: 6, life: 0.9, size: 0.55, up: 3 });
    const dest = this.safe || P('tide', 0, 34, 0.5); pl.teleport(dest.clone().setY(dest.y + 0.3)); pl.vel.set(0, 0, 0); pl.iframes = 1; G.ui.flash(0.4, '#cfefff'); G.snapCamera();
    G.hintOnce('tide-sweep', 'The deep water swept you back to the shore. Watch the tide: the sandbars only show at low water.', 8);
  }
}

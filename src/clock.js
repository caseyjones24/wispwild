// Clockroot, the inner world: mossy ground over great roots, and old clockwork half grown into it.
// Its rule is that wind turns gears and gears drive machines, but only while they spin. A gust sets a gear turning; it runs
// down over a few seconds, and the machine stops with it. Three clocks stand where the machines lead: on the lift tower,
// on the cog tower, and on the islet the swing arm reaches. Set all three and the Root Heart can wake.
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS, CTOWERS, CPIVOT } from './world.js';
import { patchLit } from './shaders.js';
import { burst, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart } from './entities.js';
import { Blossom, Summit } from './quests.js';

const v3 = new THREE.Vector3();
const TOWER_R = 4, TOWER_H = 12, COGS = 6, LIFT_SPEED = 2.6, ARM_W = 0.42;
const SPIN = [10, 7.5, 13]; // how long each gear runs on one gust: the lift, the cogs, the arm

function rngf(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }

export function gearMesh(r, teeth, thick, mat) {
  const g = new THREE.Group(); const rim = new THREE.Mesh(new THREE.CylinderGeometry(r, r, thick, 24), mat); rim.rotation.x = Math.PI / 2; g.add(rim);
  for (let k = 0; k < teeth; k++) { const a = k / teeth * Math.PI * 2, t = new THREE.Mesh(new THREE.BoxGeometry(r * 0.28, r * 0.3, thick), mat); t.position.set(Math.cos(a) * (r + r * 0.12), Math.sin(a) * (r + r * 0.12), 0); t.rotation.z = a; g.add(t); }
  const hub = new THREE.Mesh(new THREE.CylinderGeometry(r * 0.25, r * 0.25, thick * 1.6, 10), mat); hub.rotation.x = Math.PI / 2; g.add(hub);
  for (const m of g.children) m.castShadow = true; return g;
}

export class Clock {
  constructor(G) {
    this.G = G; const s = G.scene, Q = G.quests, st = G.state; st.clock = st.clock || {}; st.clock.clocks = st.clock.clocks || [0, 0, 0];
    const I = this.isl = ISLANDS.find((i) => i.id === 'clock'), S = I.S;
    const brass = this.brass = patchLit(new THREE.MeshLambertMaterial({ color: 0xc89a48, emissive: 0x2a1a06, flatShading: true }));
    const stone = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a8274, flatShading: true })), bark = patchLit(new THREE.MeshLambertMaterial({ color: 0x6a4a30, flatShading: true }));
    const moss = patchLit(new THREE.MeshLambertMaterial({ color: 0x5f8a34, flatShading: true }));
    const lv = (o) => { o.userData.level = 'clock'; s.add(o); return o; };

    // ----- gears: a gust sets one spinning -----
    const gear = (pos, r, axisYaw, i, flat) => { const g = new THREE.Group(); g.position.copy(pos); lv(g);
      if (!flat) { const post = new THREE.Mesh(new THREE.CylinderGeometry(0.3, 0.4, r + 1.2, 6), stone); post.position.y = (r + 1.2) / 2; post.castShadow = true; g.add(post); }
      const w = gearMesh(r, 12, 0.5, brass); if (flat) { w.rotation.x = Math.PI / 2; w.position.y = 0.3; } else { w.position.y = r + 1.2; w.rotation.y = axisYaw; } g.add(w);
      const glow = glowSprite(0xffc870, 3, 0.0); glow.position.y = flat ? 0.6 : r + 1.2; g.add(glow);
      if (!flat) colliders.push({ x: pos.x, z: pos.z, r: 0.6, top: pos.y + r * 2 + 1.2 });
      return { i, pos: pos.clone().setY(pos.y + (flat ? 0.5 : r + 1.2)), wheel: w, flat, glow, spin: 0, angle: 0 }; };

    // ----- the two towers, each with a clock on top -----
    this.towers = CTOWERS.map((t, i) => { const c = P('clock', t.x, t.z), base = c.y, top = base + TOWER_H, g = new THREE.Group(); g.position.set(c.x, base, c.z); lv(g);
      const col = new THREE.Mesh(new THREE.CylinderGeometry(TOWER_R * 0.95, TOWER_R * 1.08, TOWER_H + 2, 10, 3), stone); col.position.y = TOWER_H / 2 - 1; col.userData.look = 'brick'; col.castShadow = col.receiveShadow = true; g.add(col);
      for (const y of [2.5, 7, TOWER_H - 0.3]) { const band = new THREE.Mesh(new THREE.TorusGeometry(TOWER_R * 1.02, 0.18, 5, 20), brass); band.rotation.x = Math.PI / 2; band.position.y = y; g.add(band); }
      const cap = new THREE.Mesh(new THREE.CylinderGeometry(TOWER_R * 1.04, TOWER_R, 0.5, 10), moss); cap.position.y = TOWER_H - 0.2; cap.receiveShadow = true; g.add(cap);
      for (let k = 0; k < 3; k++) { const root = new THREE.Mesh(new THREE.TorusGeometry(TOWER_R * 0.9, 0.5, 5, 12, Math.PI * 0.7), bark); root.position.y = 0.6 + k * 0.3; root.rotation.set(Math.PI / 2 + 0.3, k * 2.1, 0); g.add(root); }
      G.platforms.push({ x: c.x, z: c.z, r: TOWER_R, top, bottom: base - 2, solid: true }); colliders.push({ x: c.x, z: c.z, r: TOWER_R, top, camOnly: true });
      return { x: c.x, z: c.z, base, top }; });
    // the bell on the lift tower: a jump and a gust-hop above the top, a heart blossom for whoever reaches it
    { const t = this.towers[0], h = 3.6, b = new THREE.Mesh(new THREE.CylinderGeometry(1, 1.2, h, 8), stone); b.position.set(t.x, t.top + h / 2, t.z); b.castShadow = true; lv(b);
      const bell = new THREE.Mesh(new THREE.SphereGeometry(0.8, 12, 8, 0, Math.PI * 2, 0, Math.PI / 1.6), brass); bell.position.set(t.x, t.top + h + 1.6, t.z); bell.rotation.x = Math.PI; lv(bell);
      G.platforms.push({ x: t.x, z: t.z, r: 1.2, top: t.top + h, bottom: t.top - 0.5, solid: true });
      Q.blossoms['clock-bell'] = new Blossom('clock-bell', 'clock', new THREE.Vector3(t.x + 0.6, t.top + h + 1.3, t.z), s); Q.summits.push(new Summit('clock-bell', new THREE.Vector3(t.x, t.top + h, t.z), 1.6)); Q.all = Object.values(Q.blossoms); }

    // ----- machine 1: the lift beside the west tower -----
    { const t = this.towers[0], dx = (I.cx - t.x), dz = (I.cz - t.z), d = Math.hypot(dx, dz), ux = dx / d, uz = dz / d, lx = t.x + ux * (TOWER_R + 1.7), lz = t.z + uz * (TOWER_R + 1.7);
      const ly = groundAt(lx, lz, t.base + 3) + 0.25, mesh = gearMesh(1.6, 10, 0.4, brass); mesh.rotation.x = Math.PI / 2; const holder = lv(new THREE.Group()); holder.add(mesh); holder.position.set(lx, ly, lz);
      for (const sx of [-1, 1]) { const rail = new THREE.Mesh(new THREE.BoxGeometry(0.25, TOWER_H + 1, 0.25), bark); rail.position.set(lx + uz * 1.9 * sx, t.base + TOWER_H / 2, lz - ux * 1.9 * sx); rail.castShadow = true; lv(rail); }
      this.lift = { p: { x: lx, z: lz, r: 1.6, top: ly, bottom: ly - 0.6, solid: true, vy: 0 }, low: ly, high: t.top, mesh: holder }; G.platforms.push(this.lift.p);
      const gx = lx + ux * 4.6 + uz * 1.5, gz = lz + uz * 4.6 - ux * 1.5; this.gears = [gear(new THREE.Vector3(gx, groundAt(gx, gz, t.base + 4), gz), 1.5, Math.atan2(ux, uz), 0)]; }

    // ----- machine 2: cog steps spiral up the east tower while their gear turns -----
    { const t = this.towers[1]; this.cogs = [];
      for (let k = 0; k < COGS; k++) { const a = Math.PI * 0.75 + k * 0.95, x = t.x + Math.cos(a) * (TOWER_R + 1.5), z = t.z + Math.sin(a) * (TOWER_R + 1.5), y0 = groundAt(x, z, t.base + 3) - 0.6, y1 = t.base + 2 * (k + 1) - (k === COGS - 1 ? 0.3 : 0);
        const m = gearMesh(1.45, 9, 0.45, brass); m.rotation.x = Math.PI / 2; const h = lv(new THREE.Group()); h.add(m); h.position.set(x, y0, z);
        const p = { x, z, r: 1.5, top: y0, bottom: y0 - 0.6, solid: true, vy: 0 }; G.platforms.push(p); this.cogs.push({ p, mesh: h, wheel: m, y0, y1, k: 0 }); }
      this.gears.push(gear(P('clock', 14, 6), 1.5, Math.PI / 2, 1)); }

    // ----- machine 3: the swing arm from the north edge out to the islet -----
    { const pv = P('clock', CPIVOT.x, CPIVOT.z), A = CPIVOT.arm, g = lv(new THREE.Group()); g.position.copy(pv);
      const post = new THREE.Mesh(new THREE.CylinderGeometry(0.8, 1.1, 2.2, 8), stone); post.position.y = 1.1; post.castShadow = true; g.add(post);
      colliders.push({ x: pv.x, z: pv.z, r: 1.2, top: pv.y + 2.2 });
      const ay = groundAt(pv.x, pv.z + A, pv.y + 5) + 0.9; const rot = new THREE.Group(); rot.position.y = 2.2; g.add(rot);
      const beam = new THREE.Mesh(new THREE.BoxGeometry(ARM_W, 0.35, A), bark); beam.position.set(0, ay - pv.y - 2.2 + 0.4, A / 2); beam.castShadow = true; rot.add(beam);
      const end = gearMesh(1.8, 12, 0.45, brass); end.rotation.x = Math.PI / 2; end.position.set(0, ay - pv.y - 2.2, A); rot.add(end);
      const top = gear(new THREE.Vector3(pv.x, pv.y + 2.3, pv.z), 1.3, 0, 2, true); this.gears.push(top);
      this.arm = { pv, A, rot, ang: Math.PI / 2, y: ay, p: { x: pv.x, z: pv.z + A, r: 1.8, top: ay + 0.22, bottom: ay - 0.5, solid: true, vx: 0, vz: 0 } }; G.platforms.push(this.arm.p); }

    // ----- the three clocks -----
    const isle = ISLANDS.find((i) => i.id === 'clockisle');
    this.clocks = [[this.towers[0].x, this.towers[0].top, this.towers[0].z, 1], [this.towers[1].x, this.towers[1].top, this.towers[1].z, 1], [isle.cx, groundAt(isle.cx, isle.cz, isle.cy + 5), isle.cz, 0]].map(([x, y, z, onTower], i) => {
      const off = onTower ? 2.2 : 0, ox = onTower ? (I.cx - x) / Math.hypot(I.cx - x, I.cz - z) : 0, oz = onTower ? (I.cz - z) / Math.hypot(I.cx - x, I.cz - z) : 1;
      const p = new THREE.Vector3(x + ox * off, y, z + oz * off), g = lv(new THREE.Group()); g.position.copy(p); g.rotation.y = Math.atan2(ox, oz);
      const ped = new THREE.Mesh(new THREE.CylinderGeometry(0.35, 0.5, 1.6, 6), stone); ped.position.y = 0.8; g.add(ped);
      const face = new THREE.Mesh(new THREE.CircleGeometry(1.25, 24), new THREE.MeshBasicMaterial({ color: 0xe8dcc0 })); face.position.set(0, 2.6, 0.12); g.add(face);
      const back = new THREE.Mesh(new THREE.CylinderGeometry(1.4, 1.4, 0.22, 24), brass); back.rotation.x = Math.PI / 2; back.position.y = 2.6; g.add(back);
      const hand = (len, w) => { const h = new THREE.Group(); const m = new THREE.Mesh(new THREE.BoxGeometry(w, len, 0.05), new THREE.MeshBasicMaterial({ color: 0x2a2018 })); m.position.y = len / 2; h.add(m); h.position.set(0, 2.6, 0.2); g.add(h); return h; };
      const hr = hand(0.7, 0.12), mn = hand(1.05, 0.08); hr.rotation.z = 2.1 + i; mn.rotation.z = -1.2 - i * 2;
      const glow = glowSprite(0xffd890, 5, 0); glow.position.y = 2.6; g.add(glow);
      return { i, pos: p, hr, mn, glow, set: false, t: 0, lit: false, beacon: null, radius: 0 }; });
    G.allLamps.push(...this.clocks); for (const c of this.clocks) Object.defineProperty(c, 'radius', { get: () => c.set ? 15 : 0 });
    for (const c of this.clocks) Object.defineProperty(c, 'lit', { get: () => c.set });

    // ----- the Root Heart -----
    this.heart = new Heart(P('clock', 0, 0), s, 1); this.heart.mat.color.setHex(0xb89a5a);

    // ----- the sky: great slow rings, like an orrery -----
    this.rings = lv(new THREE.Group()); this.rings.position.set(I.cx, I.cy + 190, I.cz - 40);
    for (let k = 0; k < 3; k++) { const r = new THREE.Mesh(new THREE.TorusGeometry(170 + k * 70, 1.6 + k * 0.6, 6, 120), new THREE.MeshBasicMaterial({ color: new THREE.Color(0.9, 0.7, 0.35), transparent: true, opacity: 0.35, fog: false, depthWrite: false })); r.rotation.set(1.2 + k * 0.25, k * 0.9, 0.3 * k); this.rings.add(r); }

    // ----- roots, mushrooms and fallen cogs: seeded, clear of the paths and machines -----
    { const RR = rngf(81), segs = I.paths.flatMap((p) => p.slice(1).map((b, k) => [p[k], b])), segD = (x, z) => Math.min(...segs.map(([a, b]) => { const dx = b[0] - a[0], dz = b[1] - a[1], t = Math.max(0, Math.min(1, ((x - a[0]) * dx + (z - a[1]) * dz) / (dx * dx + dz * dz))); return Math.hypot(x - a[0] - dx * t, z - a[1] - dz * t); }));
      const keep = [[CTOWERS[0].x, CTOWERS[0].z, 11], [CTOWERS[1].x, CTOWERS[1].z, 9], [CPIVOT.x, CPIVOT.z, 11], [-14, 4, 4], [14, 6, 4], [0, 0, 8], [0, 38, 8]];
      const ok = (lx, lz) => Math.hypot(lx, lz) < I.R * 0.9 && segD(lx, lz) > 3 && !keep.some(([x, z, r]) => Math.hypot(lx - x, lz - z) < r);
      const N = 40, arch = new THREE.InstancedMesh(new THREE.TorusGeometry(2.4, 0.42, 6, 14, Math.PI), bark, N), stem = new THREE.InstancedMesh(new THREE.CylinderGeometry(0.18, 0.24, 1, 6).translate(0, 0.5, 0), patchLit(new THREE.MeshLambertMaterial({ color: 0xe8dcc0 })), 60);
      const cap = new THREE.InstancedMesh(new THREE.SphereGeometry(0.6, 10, 6, 0, Math.PI * 2, 0, Math.PI / 2), patchLit(new THREE.MeshLambertMaterial({ color: 0xd0553a })), 60), cog = new THREE.InstancedMesh(new THREE.CylinderGeometry(1, 1, 0.25, 12), brass, 30);
      const m4 = new THREE.Matrix4(), q = new THREE.Quaternion(), sc = new THREE.Vector3(); let na = 0, nm = 0, nc = 0;
      for (let tries = 0; tries < 3000 && (na < N || nm < 60 || nc < 30); tries++) {
        const lx = (RR() * 2 - 1) * I.R, lz = (RR() * 2 - 1) * I.R; if (!ok(lx, lz)) continue; const p = P('clock', lx, lz), kind = RR();
        if (kind < 0.35 && na < N) { const k = 0.8 + RR() * 1.1; q.setFromEuler(new THREE.Euler(0, RR() * 6, 0)); m4.compose(v3.set(p.x, p.y - 0.4, p.z), q, sc.set(k, k, k)); arch.setMatrixAt(na++, m4); }
        else if (kind < 0.75 && nm < 60) for (let j = 0; j < 3 && nm < 60; j++) { const x = p.x + (RR() - 0.5) * 2, z = p.z + (RR() - 0.5) * 2, y = groundAt(x, z, p.y + 3), h = 0.5 + RR() * 1.2, w = 0.6 + RR() * 0.9; q.identity(); m4.compose(v3.set(x, y, z), q, sc.set(w, h, w)); stem.setMatrixAt(nm, m4); m4.compose(v3.set(x, y + h, z), q, sc.set(w, w, w)); cap.setMatrixAt(nm++, m4); }
        else if (nc < 30) { q.setFromEuler(new THREE.Euler((RR() - 0.5) * 0.5, 0, (RR() - 0.5) * 0.5)); const k = 0.6 + RR() * 1.2; m4.compose(v3.set(p.x, p.y + 0.05, p.z), q, sc.set(k, 1, k)); cog.setMatrixAt(nc++, m4); } }
      arch.count = na; stem.count = cap.count = nm; cog.count = nc; for (const im of [arch, stem, cap, cog]) { im.castShadow = true; lv(im); } }

    // ----- motes -----
    for (const [lx, lz] of [[-8, 12], [8, 12], [-20, 6], [20, 8], [-6, -16], [6, -22], [-26, 14], [26, 16], [0, 28], [-14, -20], [14, -18]]) G.motes.add(P('clock', lx, lz, 1.2));
    for (const c of this.cogs) G.motes.add(new THREE.Vector3(c.p.x, c.y1 + 1.4, c.p.z));
    G.motes.add(new THREE.Vector3(this.lift.p.x, this.lift.high - 4, this.lift.p.z));
  }

  restore() { const C = this.G.state.clock; this.clocks.forEach((c, i) => { if (C.clocks[i]) this.setClock(c, true); }); this.heart.setProgress(Math.min(this.G.toll?.due ? 2 : 3, C.clocks.filter(Boolean).length)); }

  interact(pl) {
    if (this.G.level !== 'clock') return null;
    for (const c of this.clocks) if (!c.set && c.pos.distanceTo(pl) < 3.4) return { html: '<span class="btn x">X</span> Wind the clock', act: () => this.setClock(c, false) };
    return null;
  }
  setClock(c, quiet) {
    const G = this.G; c.set = true; c.spinT = quiet ? 0 : 2; c.glow.material.opacity = 0.7; G.state.clock.clocks[c.i] = 1; const n = G.state.clock.clocks.filter(Boolean).length; const ours = !quiet && this.G.toll?.story; this.heart.setProgress(ours ? Math.min(2, n) : n);
    if (quiet) { c.hr.rotation.z = 0; c.mn.rotation.z = 0; return; }
    sfx('chime'); sfx('wisp'); rumble(0.6, 0.5, 300); burst(c.pos.clone().setY(c.pos.y + 2.6), { n: 60, color: 0xffd890, speed: 7, life: 1.2, size: 0.5 });
    if (ours && G.toll.wound(n)) { G.save(); return; }
    if (n < 3) { G.ui.banner('a clock strikes', `${n} of 3`, 'The roots remember the hour'); G.ui.objective(`Wind the three clocks of Clockroot &nbsp; ${n} / 3`, 9); }
    else { G.ui.banner('all three strike', 'The Root Heart stirs', 'Go to the heart in the middle of the isle'); G.ui.objective('Wake the Root Heart', 14); }
    G.save();
  }

  // ---------- spells: only wind matters to the machines ----------
  gust(pl, f) {
    if (this.G.level !== 'clock') return;
    for (const g of this.gears) { const dx = g.pos.x - pl.pos.x, dz = g.pos.z - pl.pos.z, d = Math.hypot(dx, dz), far = g.flat ? 17 : 12;
      if (d < far && Math.abs(g.pos.y - pl.pos.y) < 8 && (d < 2.5 || (dx * f.x + dz * f.z) / d > 0.45)) { const was = g.spin; g.spin = 1; sfx('windmill'); if (was < 0.2) burst(g.pos, { n: 20, color: 0xffd890, speed: 4, life: 0.6, size: 0.4 });
        this.G.hintOnce('gear', ['The lift rises a moment after its gear starts turning, and sinks when it stops. Gust it and step aboard.', 'The cog steps rise while their gear turns, and sink when it stops. Be quick.', 'The arm swings while the gear on its post turns. Ride it out to the islet.'][g.i], 9); } }
  }
  targets(consider, wantFire, wantWater) {
    const G = this.G; if (G.level !== 'clock' || wantFire || wantWater) return; const pl = G.player.pos;
    for (const g of this.gears) if (g.spin < 0.5 && Math.hypot(g.pos.x - pl.x, g.pos.z - pl.z) < (g.flat ? 17 : 12)) consider(g.pos, 0.3);
  }
  waterAt() { return false; }
  fireAt() { return false; }
  solidHit() { return false; }

  update(dt) {
    const G = this.G, awake = !!G.state.heart11; this.heart.update(dt, G); this.rings.children.forEach((r, k) => { r.rotation.z += dt * (0.02 + k * 0.012) * (k % 2 ? -1 : 1); });
    for (const c of this.clocks) { if (c.spinT > 0) { c.spinT -= dt; c.mn.rotation.z -= dt * 14; c.hr.rotation.z -= dt * 1.2; if (c.spinT <= 0) { c.mn.rotation.z = 0; c.hr.rotation.z = 0; } } else if (c.set) c.mn.rotation.z = -Math.floor(G.time) * 0.105; }
    if (G.level !== 'clock') return;
    this.gears.forEach((g, i) => { g.spin = Math.max(0, g.spin - dt / SPIN[i] * (awake ? 0 : 1)); if (awake) g.spin = Math.max(g.spin, 0.6); const sp = g.spin > 0 ? 1 : 0; g.angle += dt * 2.2 * sp; if (g.flat) g.wheel.rotation.z = g.angle; else g.wheel.rotation.z = g.angle; g.glow.material.opacity = sp * 0.5; });
    // the lift rises while its gear turns, and sinks when it stops
    { const L = this.lift, p = L.p, on = this.gears[0].spin > 0 && this.gears[0].spin < 1 - 1.2 / SPIN[0], /* the gears take a moment to engage: time to step aboard */ want = on ? L.high : L.low, before = p.top; p.top += Math.sign(want - p.top) * Math.min(Math.abs(want - p.top), (on ? LIFT_SPEED : LIFT_SPEED * 1.4) * dt); p.bottom = p.top - 0.6; p.vy = (p.top - before) / Math.max(dt, 1e-4) || 1e-6; L.mesh.position.y = p.top - 0.2; L.mesh.rotation.y += (p.top - before) * 0.8; }
    // the cog steps rise together while their gear turns, and sink when it runs down
    { const on = this.gears[1].spin > 0; for (const c of this.cogs) { const before = c.p.top; c.k += ((on ? 1 : 0) - c.k) * Math.min(1, dt * (on ? 2.5 : 1.6)); c.p.top = c.y0 + (c.y1 - c.y0) * c.k; c.p.bottom = c.p.top - 0.6; c.p.vy = (c.p.top - before) / Math.max(dt, 1e-4) || 1e-6; c.mesh.position.y = c.p.top - 0.22; c.wheel.rotation.z += (c.p.top - before) * 0.9; } }
    // the arm swings while its gear turns
    { const a = this.arm, on = this.gears[2].spin > 0, ox = a.p.x, oz = a.p.z; if (on) a.ang += dt * 0.42; a.rot.rotation.y = a.ang - Math.PI / 2;
      a.p.x = a.pv.x + Math.sin(a.rot.rotation.y) * a.A; a.p.z = a.pv.z + Math.cos(a.rot.rotation.y) * a.A;
      a.p.vx = (a.p.x - ox) / Math.max(dt, 1e-4); a.p.vz = (a.p.z - oz) / Math.max(dt, 1e-4); }
  }
}

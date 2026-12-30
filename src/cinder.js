// Cinderglass, the second world: black glass and basalt over a sea of fire.
// Its new rule is lava. Hot lava burns anything on it or just above it. Water cools it into basalt you can walk on
// for a while; fire melts it again. Three ash vents choke the sky: cool a vent's throat with water, then plug it with a
// stone pillar (Terra) while it is cool. With all three plugged, the Glass Heart can wake.
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS, CINDER_ISLES } from './world.js';
import { lavaAt } from './cisles.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite, GLOW } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart } from './entities.js';
import { Blossom, Summit } from './quests.js';

const v3 = new THREE.Vector3(), m4 = new THREE.Matrix4(), q4 = new THREE.Quaternion(), sc3 = new THREE.Vector3(), up = new THREE.Vector3(0, 1, 0);
const HOT = new THREE.Color(1.9, 0.75, 0.22), WARN = new THREE.Color(1.2, 0.35, 0.15), COOL = new THREE.Color(0.2, 0.17, 0.24);
const COOL_SECS = 18, SCORCH = 2.4; // how long cooled lava holds; how high above hot lava it still burns
const VENTS = [[-26, -14], [26, -14], [0, -32]];

function rngf(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
function lavaTexture() {
  const c = document.createElement('canvas'); c.width = c.height = 128; const x = c.getContext('2d'); const R = rngf(7);
  x.fillStyle = '#b83a10'; x.fillRect(0, 0, 128, 128);
  for (let i = 0; i < 60; i++) { x.fillStyle = `rgba(255,${120 + R() * 110 | 0},40,${0.25 + R() * 0.5})`; x.beginPath(); x.arc(R() * 128, R() * 128, 4 + R() * 16, 0, 6.3); x.fill(); }
  x.strokeStyle = 'rgba(60,10,10,0.6)'; x.lineWidth = 2; for (let i = 0; i < 14; i++) { x.beginPath(); let px = R() * 128, py = R() * 128; x.moveTo(px, py); for (let j = 0; j < 4; j++) { px += (R() - 0.5) * 40; py += (R() - 0.5) * 40; x.lineTo(px, py); } x.stroke(); }
  const t = new THREE.CanvasTexture(c); t.colorSpace = THREE.SRGBColorSpace; t.wrapS = t.wrapT = THREE.RepeatWrapping; return t;
}

export class Cinder {
  constructor(G) {
    this.G = G; const s = G.scene, Q = G.quests, st = G.state; st.cinder = st.cinder || {}; const C = st.cinder; C.vents = C.vents || [0, 0, 0];
    this.isl = ISLANDS.find((i) => i.id === 'cinder'); this.cells = []; this.grid = new Map(); this.vents = []; this.seen = new WeakSet();
    const S = this.isl.S;

    // ----- lava: a band across the way in from the landing, and a lake round each vent -----
    const inLava = (lx, lz) => {
      if (Math.abs(lz - 21) < 2.2 && Math.abs(lx) < 30) return true; // the first river
      for (const [vx, vz] of VENTS) { const d = Math.hypot(lx - vx, lz - vz) * S; if (d > 4.2 && d < 7.4) return true; /* a moat round each vent, narrow enough to plug the vent from its edge */ }
      return false;
    };
    const d = 1.6, rows = [];
    for (const id of CINDER_ISLES) { const I = ISLANDS.find((i) => i.id === id), IS = I.S || 1, test = id === 'cinder' ? (wx, wz) => inLava(wx / IS, wz / IS) : (wx, wz) => lavaAt(id, wx, wz); // every isle of this world has lava
      for (let wz = -I.R * IS; wz <= I.R * IS; wz += d * 0.866) { const row = Math.round(wz / (d * 0.866)); for (let wx = -I.R * IS + (row & 1 ? d / 2 : 0); wx <= I.R * IS; wx += d) {
        if (!test(wx, wz)) continue; const x = I.cx + wx, z = I.cz + wz, y = groundAt(x, z, I.cy + 20); if (y === -Infinity) continue;
        rows.push({ x, z, y, cool: 0, isle: id, rot: (Math.abs(Math.sin(x * 12.9 + z * 78.2)) * 6) }); } } }
    const geo = new THREE.CylinderGeometry(0.94, 0.94, 1, 6); geo.translate(0, 0.5, 0);
    this.tex = lavaTexture(); const mat = new THREE.MeshBasicMaterial({ map: this.tex, color: 0xffffff, fog: true });
    this.lava = new THREE.InstancedMesh(geo, mat, rows.length); this.lava.userData.global = true; this.lava.frustumCulled = false; // spans every isle of the world; other worlds never see it, the fog is too thick
    rows.forEach((c, i) => { c.i = i; this.cells.push(c); const k = `${Math.floor(c.x / 2)},${Math.floor(c.z / 2)}`; (this.grid.get(k) || this.grid.set(k, []).get(k)).push(c); this.setCell(c); });
    this.lava.instanceMatrix.needsUpdate = true; this.lava.instanceColor.needsUpdate = true; s.add(this.lava);
    this.lavaGlow = []; for (let i = 0; i < rows.length; i += 9) { const g = glowSprite(0xff6a20, 7, 0.35); g.position.set(rows[i].x, rows[i].y + 0.6, rows[i].z); g.userData.level = rows[i].isle; s.add(g); this.lavaGlow.push(g); }

    // ----- the three ash vents -----
    const basalt = patchLit(new THREE.MeshLambertMaterial({ color: 0x3a3440, flatShading: true }));
    VENTS.forEach(([lx, lz], i) => {
      const p = P('cinder', lx, lz), g = new THREE.Group(); g.position.copy(p); s.add(g);
      const cone = new THREE.Mesh(new THREE.CylinderGeometry(1.2, 3.2, 4.5, 9), basalt); cone.position.y = 2.25; cone.castShadow = true; g.add(cone);
      const throat = new THREE.Mesh(new THREE.CircleGeometry(1.05, 12).rotateX(-Math.PI / 2), new THREE.MeshBasicMaterial({ color: new THREE.Color(2, 0.7, 0.2) })); throat.position.y = 4.52; g.add(throat);
      const glow = glowSprite(0xff7a30, 6, 0.8); glow.position.y = 5; g.add(glow);
      const plug = new THREE.Mesh(new THREE.CylinderGeometry(1.35, 1.2, 1.2, 7), patchLit(new THREE.MeshLambertMaterial({ color: 0x8d7f78, flatShading: true }))); plug.position.y = 4.9; plug.visible = false; g.add(plug);
      const puffs = []; for (let k = 0; k < 7; k++) { const sp = new THREE.Sprite(new THREE.SpriteMaterial({ map: GLOW.tex, color: 0x2a2228, transparent: true, opacity: 0.6, depthWrite: false })); sp.userData.t = k / 7; g.add(sp); puffs.push(sp); }
      colliders.push({ x: p.x, z: p.z, r: 2.4, top: p.y + 4.5 });
      this.vents.push({ i, pos: p, top: p.clone().setY(p.y + 4.6), throat, glow, plug, puffs, quench: 0, capped: false });
    });

    // ----- the Glass Heart, on the rise in the middle -----
    this.heart = new Heart(P('cinder', 0, 0), s, 1); this.heart.mat.color.setHex(0x4a3a6a);
    G.cinderHeart = this.heart;

    // ----- the high ridge: a heart blossom for whoever climbs or glides up there -----
    { const top = P('cinder', -30, -22); Q.blossoms['cinder-ridge'] = new Blossom('cinder-ridge', 'cinder', top.clone().setY(top.y + 1.3), s); Q.summits.push(new Summit('cinder-ridge', top, 4)); Q.all = Object.values(Q.blossoms); }

    // ----- glass and basalt: seeded, away from paths, lava, vents and the heart -----
    { const R = rngf(61), segs = this.isl.paths.flatMap((p) => p.slice(1).map((b, k) => [p[k], b])), segD = (x, z) => Math.min(...segs.map(([a, b]) => { const dx = b[0] - a[0], dz = b[1] - a[1], t = Math.max(0, Math.min(1, ((x - a[0]) * dx + (z - a[1]) * dz) / (dx * dx + dz * dz))); return Math.hypot(x - a[0] - dx * t, z - a[1] - dz * t); }));
      const ok = (lx, lz) => Math.hypot(lx, lz) < this.isl.R * 0.9 && Math.hypot(lx, lz) > 9 && segD(lx, lz) > 3.2 && !inLava(lx, lz) && !VENTS.some(([vx, vz]) => Math.hypot(lx - vx, lz - vz) < 8) && Math.abs(lz - 21) > 4 && Math.hypot(lx, lz - 40) > 8;
      const crystal = new THREE.InstancedMesh(new THREE.OctahedronGeometry(0.6, 0), patchLit(new THREE.MeshLambertMaterial({ color: 0x9a7ae8, emissive: 0x2a1648, flatShading: true })), 140);
      const column = new THREE.InstancedMesh(new THREE.CylinderGeometry(0.7, 0.75, 1, 6).translate(0, 0.5, 0), basalt, 110); let nc = 0, nb = 0;
      for (let tries = 0; tries < 2000 && (nc < 140 || nb < 110); tries++) {
        const lx = (R() * 2 - 1) * this.isl.R, lz = (R() * 2 - 1) * this.isl.R; if (!ok(lx, lz)) continue; const p = P('cinder', lx, lz), clump = 2 + Math.floor(R() * 4);
        for (let k = 0; k < clump; k++) { const x = p.x + (R() - 0.5) * 3, z = p.z + (R() - 0.5) * 3, y = groundAt(x, z, p.y + 5);
          if (R() < 0.55 && nc < 140) { const h = 1 + R() * 2.6; q4.setFromEuler(new THREE.Euler((R() - 0.5) * 0.7, R() * 6, (R() - 0.5) * 0.7)); m4.compose(v3.set(x, y + h * 0.4, z), q4, sc3.set(0.7 + R() * 0.5, h, 0.7 + R() * 0.5)); crystal.setMatrixAt(nc++, m4); }
          else if (nb < 110) { q4.setFromAxisAngle(up, R() * 6); m4.compose(v3.set(x, y - 0.2, z), q4, sc3.set(1, 0.6 + R() * 3, 1)); column.setMatrixAt(nb++, m4); colliders.push({ x, z, r: 0.75, top: y + 0.4, camOnly: true }); } } }
      crystal.count = nc; column.count = nb; crystal.castShadow = column.castShadow = true; crystal.userData.level = column.userData.level = 'cinder'; s.add(crystal, column); }
  }

  setCell(c) {
    const cooled = c.cool > 0, h = cooled ? 0.32 : 0.1; q4.setFromAxisAngle(up, c.rot); m4.compose(v3.set(c.x, c.y - 0.04, c.z), q4, sc3.set(1, h, 1)); this.lava.setMatrixAt(c.i, m4);
    this.lava.setColorAt(c.i, cooled ? (c.cool < 3 && Math.sin(this.G.time * 14) > 0 ? WARN : COOL) : HOT);
  }
  cellsNear(x, z, r) { const out = []; for (let ix = Math.floor((x - r) / 2); ix <= Math.floor((x + r) / 2); ix++) for (let iz = Math.floor((z - r) / 2); iz <= Math.floor((z + r) / 2); iz++) { const l = this.grid.get(`${ix},${iz}`); if (l) for (const c of l) if (Math.hypot(c.x - x, c.z - z) < r) out.push(c); } return out; }

  restore() {
    const C = this.G.state.cinder; this.vents.forEach((v, i) => { if (C.vents[i]) this.cap(v, true); });
    this.heart.setProgress(C.vents.filter(Boolean).length);
  }

  // ---------- spells ----------
  waterAt(pos, r) {
    let hit = false; const cs = this.cellsNear(pos.x, pos.z, r + 2.2).filter((c) => Math.abs(c.y - pos.y) < 4);
    for (const c of cs) { const was = c.cool > 0; c.cool = COOL_SECS; this.setCell(c); if (!was && Math.random() < 0.5) spawn(v3.set(c.x, c.y + 0.3, c.z), { x: 0, y: 2.5, z: 0 }, { color: 0xc8c8d0, life: 1, size: 0.6, drag: 0.6 }); hit = true; }
    if (cs.length) { this.lava.instanceMatrix.needsUpdate = true; this.lava.instanceColor.needsUpdate = true; sfx('burn', 0.6); this.G.hintOnce('lava', 'Water cools lava into stone you can walk on, but not for long. Fire melts it again.', 9); }
    for (const v of this.vents) if (!v.capped && Math.hypot(v.pos.x - pos.x, v.pos.z - pos.z) < r + 3.2 && Math.abs(v.top.y - pos.y) < 6) { if (v.quench <= 0) { burst(v.top, { n: 40, color: 0xd8d8e0, speed: 5, life: 1.2, size: 0.7, up: 4 }); sfx('splash'); this.G.hintOnce('vent', 'The vent is cool for a moment. Hit it with water again before it heats up, and it will set hard.', 9); } if (v.quench > 0 && v.quench < 6.6) { this.cap(v, false); return true; } v.quench = 7; hit = true; }
    return hit;
  }
  fireAt(pos, r) {
    let hit = false; for (const c of this.cellsNear(pos.x, pos.z, r + 0.8)) if (c.cool > 0 && Math.abs(c.y - pos.y) < 3) { c.cool = 0; this.setCell(c); hit = true; }
    if (hit) { this.lava.instanceMatrix.needsUpdate = true; this.lava.instanceColor.needsUpdate = true; }
    return hit;
  }
  targets(consider, wantFire, wantWater) {
    for (const v of this.vents) if (!v.capped) { if (wantWater) consider(v.top, v.quench > 0 ? 0.45 : 0.3); if (!wantFire && !wantWater && v.quench > 0) { const p = this.G.player.pos, d = Math.hypot(p.x - v.pos.x, p.z - v.pos.z) || 1; consider(v.pos.clone().set(v.pos.x + (p.x - v.pos.x) / d * 2, v.pos.y + 1, v.pos.z + (p.z - v.pos.z) / d * 2), 0.6); } } // Terra aims at the near lip of the cone, so it reaches from outside the moat
  }
  solidHit(p) { return this.vents.some((v) => !v.capped && v.top.distanceTo(p) < 1.4); }

  goal() { const n = this.G.state.cinder.vents.filter(Boolean).length; return n < 3 ? `Choke the three vents that feed the furnace &nbsp; ${n} / 3` : 'Put the furnace out'; }
  cap(v, quiet) {
    const G = this.G; v.capped = true; v.plug.visible = true; v.glow.visible = false; v.throat.visible = false; v.puffs.forEach((p) => { p.visible = false; }); G.state.cinder.vents[v.i] = 1;
    const n = G.state.cinder.vents.filter(Boolean).length; this.heart.setProgress(n); if (quiet) return;
    sfx('terra'); sfx('brazier'); rumble(0.8, 0.6, 400); G.shake(0.5); burst(v.top, { n: 50, color: 0xffb070, speed: 7, life: 1, size: 0.6, up: 3 });
    if (n < 3) { G.ui.banner('a vent is choked', `${n} of 3`, 'The furnace coughs'); G.ui.objective(this.goal(), 9); }
    else { G.ui.banner('the vents are choked', 'The furnace is starving', 'Go and put it out'); G.ui.objective('Put the furnace out', 14); }
    G.save();
  }

  interact() { return null; }

  update(dt) {
    const G = this.G, pl = G.player; this.tex.offset.x += dt * 0.03; this.tex.offset.y += dt * 0.017; this.heart.update(dt, G);
    this.lava.visible = CINDER_ISLES.includes(G.level); if (!this.lava.visible) return; // 48,000 triangles nobody else can see
    // cooled lava creeps back
    let dirty = false; for (const c of this.cells) if (c.cool > 0) { c.cool -= dt; if (c.cool <= 0) c.cool = 0; if (c.cool < 3) { this.setCell(c); dirty = true; } }
    if (dirty) { this.lava.instanceMatrix.needsUpdate = true; this.lava.instanceColor.needsUpdate = true; }
    // hot lava burns
    // (standing on something, a raft or a frozen column, keeps you clear of it)
    const near = this.cellsNear(pl.pos.x, pl.pos.z, 2.6), shield = pl.standingOn || G.platforms.some((q) => q.solid && q.top > -1e3 && pl.pos.y >= q.top - 0.3 && Math.hypot(q.x - pl.pos.x, q.z - pl.pos.z) < q.r), under = shield ? [] : near.filter((c) => c.cool <= 0 && Math.hypot(c.x - pl.pos.x, c.z - pl.pos.z) < 0.7 && pl.pos.y - c.y < SCORCH && pl.pos.y - c.y > -1);
    if (pl.grounded && !pl.standingOn && !near.length) (this.safe ??= pl.pos.clone()).copy(pl.pos); // the last spot well clear of any lava, hot or cooled
    if (under.length && pl.iframes <= 0 && !pl.frozen) { if (pl.hurt(v3.set(under[0].x, pl.pos.y, under[0].z), G)) { sfx('burn'); G.hintOnce('lava-burn', 'Lava burns, even a little above it. Cool a way across with water, or find a way over.', 9);
      if (this.safe && pl.hp > 0) { pl.teleport(this.safe.clone()); pl.iframes = 1.2; G.ui.flash(0.45, '#ff7a30'); G.snapCamera(); } } } // the lava throws you back to solid ground
    // vents: ash rises while they are hot; a stone pillar plugs one while it is cool
    for (const v of this.vents) {
      if (v.capped) continue; v.quench = Math.max(0, v.quench - dt); const hot = v.quench <= 0;
      v.throat.material.color.setRGB(hot ? 2 : 0.4, hot ? 0.7 : 0.3, hot ? 0.2 : 0.35); v.glow.scale.setScalar(hot ? 6 + Math.sin(G.time * 6) * 0.6 : 1.5);
      for (const p of v.puffs) { p.userData.t = (p.userData.t + dt * 0.12) % 1; const t = p.userData.t; p.position.set(Math.sin(t * 9 + v.i) * t * 2, 5 + t * 22, Math.cos(t * 7) * t * 2); p.scale.setScalar(2 + t * 9); p.material.opacity = hot ? 0.55 * (1 - t) : Math.max(0, p.material.opacity - dt); }
      if (hot && Math.random() < dt * 12) spawn(v3.set(v.top.x, v.top.y, v.top.z), { x: (Math.random() - 0.5) * 3, y: 6 + Math.random() * 5, z: (Math.random() - 0.5) * 3 }, { color: 0xff8a3a, life: 1.4, size: 0.35, gravity: 5 });
      for (const pp of G.spells.pillars) { if (this.seen.has(pp) || Math.hypot(pp.x - v.pos.x, pp.z - v.pos.z) > 2.2) continue; this.seen.add(pp);
        if (hot) { pp.life = Math.min(pp.life, 0.4); burst(v.top, { n: 30, color: 0xff7a30, speed: 5, life: 0.8, size: 0.5, up: 3 }); G.ui.hint('The vent melts the stone. Cool its throat with water first.', 6); }
        else { pp.life = Math.min(pp.life, 0.6); this.cap(v, false); } }
    }
  }
}

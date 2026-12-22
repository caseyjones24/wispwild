// Rimehollow, the third world: snowfields, a frozen lake and an ice mesa under an aurora.
// Its rule is cold. Away from fire your warmth drains, faster in the blizzard; at nothing, the cold drives you back to the
// last fire you stood by. Fire bowls warm you but burn out; water puts them out. And water freezes where it lands here:
// on a frost wall it makes an ice ledge to climb, on open water a floe to stand on. Fire melts both.
// Three watchfires stand at the ends of the isle, one past the blizzard, one on the ice mesa, one in the frozen lake.
// Kindle all three by hand and the Rime Heart can wake; once it is awake the isle is warm.
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS, RLAKE, RMESA, RSPIRE, SC } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Brazier } from './entities.js';
import { Blossom, Summit } from './quests.js';

const v3 = new THREE.Vector3();
const WARM_SECS = 20, GUST_DRAIN = 2.6, BOWL_SECS = 34, LEDGE_SECS = 45, FLOE_SECS = 32, MAX_ICE = 10;
const STONES = [[-3, -16], [3, -23], [-3, -30], [2, -36]]; // windbreaks across the blizzard field; a fire bowl in each one's lee
const BOWLS = [[4, -9], ...STONES.map(([x, z]) => [x, z + 3]), [14, 6], [-15, -1], [-12, 17]];
const FIRES = [[0, -41], [RMESA.x, RMESA.z], [RLAKE.x, RLAKE.z]]; // the watchfires: north, the mesa, the lake islet
const SPRING = [8, 33];
const GUST = { period: 8, on: 3.6, push: 7 };

function rngf(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }

function aurora() {
  const g = new THREE.Group(), mats = [];
  for (let k = 0; k < 3; k++) {
    const geo = new THREE.PlaneGeometry(520, 70, 90, 1);
    const m = new THREE.ShaderMaterial({ transparent: true, depthWrite: false, blending: THREE.AdditiveBlending, side: THREE.DoubleSide, fog: false,
      uniforms: { uT: { value: 0 }, uK: { value: 0 }, uSeed: { value: k * 1.7 } },
      vertexShader: 'uniform float uT; uniform float uSeed; varying vec2 vUv; void main(){ vUv = uv; vec3 p = position; p.z += sin(p.x * 0.012 + uT * 0.15 + uSeed) * 40.0 + sin(p.x * 0.031 - uT * 0.22 + uSeed * 2.0) * 14.0; p.y += sin(p.x * 0.02 + uT * 0.3 + uSeed) * 6.0; gl_Position = projectionMatrix * modelViewMatrix * vec4(p, 1.0); }',
      fragmentShader: 'uniform float uT; uniform float uK; uniform float uSeed; varying vec2 vUv; void main(){ float edge = smoothstep(0.0, 0.18, vUv.x) * smoothstep(1.0, 0.82, vUv.x); float band = smoothstep(0.0, 0.25, vUv.y) * pow(1.0 - vUv.y, 1.6); float flick = 0.65 + 0.35 * sin(vUv.x * 60.0 + uT * 1.3 + uSeed * 5.0) * sin(vUv.x * 23.0 - uT * 0.7); vec3 asleep = vec3(0.35, 0.5, 0.48); vec3 awake = mix(vec3(0.2, 1.0, 0.55), vec3(0.65, 0.35, 1.0), vUv.y); vec3 c = mix(asleep, awake, uK); gl_FragColor = vec4(c * edge * band * flick * (0.32 + 0.45 * uK), 1.0); }' });
    const mesh = new THREE.Mesh(geo, m); mesh.position.set((k - 1) * 120, 150 + k * 22, -170 + k * 90); mesh.rotation.y = (k - 1) * 0.5; g.add(mesh); mats.push(m);
  }
  g.userData.mats = mats; return g;
}

export class Rime {
  constructor(G) {
    this.G = G; const s = G.scene, Q = G.quests, st = G.state; st.rime = st.rime || {}; const R = st.rime; R.fires = R.fires || [0, 0, 0];
    this.isl = ISLANDS.find((i) => i.id === 'rime'); const S = this.isl.S, I = this.isl;
    this.warmth = 1; this.ice = []; this.gusting = false; this.warmSpot = null; this.safe = null;
    const ice = this.iceMat = patchLit(new THREE.MeshLambertMaterial({ color: 0xbfe6ff, emissive: 0x1a3a58, flatShading: true }));
    const rock = patchLit(new THREE.MeshLambertMaterial({ color: 0x6a7890, flatShading: true })), frost = patchLit(new THREE.MeshLambertMaterial({ color: 0x9ccbea, emissive: 0x10263a, flatShading: true }));
    const snowM = patchLit(new THREE.MeshLambertMaterial({ color: 0xf4f8ff, flatShading: true }));

    // ----- the frozen lake: open water that takes your warmth at once, and an islet in the middle -----
    { const c = P('rime', RLAKE.x, RLAKE.z); this.lake = { x: c.x, z: c.z, r: RLAKE.r * S + 1.6, isle: RLAKE.isle * S + 0.2, y: I.cy - 1.6 };
      const water = new THREE.Mesh(new THREE.RingGeometry(this.lake.isle - 0.6, RLAKE.r * S + 2.4, 72, 2).rotateX(-Math.PI / 2), patchLit(new THREE.MeshLambertMaterial({ color: 0x1e4466, transparent: true, opacity: 0.88 })));
      water.position.set(c.x, this.lake.y, c.z); water.userData.level = 'rime'; s.add(water); this.water = water; }

    // ----- frost walls: the ice mesa (a watchfire on top) and the spire (a heart blossom on top); water climbs them -----
    this.walls = [];
    for (const [w, r, h] of [[RMESA, 9, 11], [RSPIRE, 2.4, 17]]) {
      const c = P('rime', w.x, w.z), base = c.y, top = base + h, g = new THREE.Group(); g.position.set(c.x, base, c.z); g.userData.level = 'rime'; s.add(g);
      const col = new THREE.Mesh(new THREE.CylinderGeometry(r * 0.96, r * 1.06, h + 3, r > 5 ? 14 : 8, 4), frost); col.position.y = (h - 3) / 2; col.castShadow = col.receiveShadow = true; g.add(col);
      { const pa = col.geometry.attributes.position, R2 = rngf(r * 13); for (let i = 0; i < pa.count; i++) { const k = 1 + (R2() - 0.5) * 0.12; pa.setX(i, pa.getX(i) * k); pa.setZ(i, pa.getZ(i) * k); } col.geometry.computeVertexNormals(); }
      const cap = new THREE.Mesh(new THREE.CylinderGeometry(r * 1.02, r * 0.96, 0.7, r > 5 ? 14 : 8), snowM); cap.position.y = h - 0.3; cap.receiveShadow = true; g.add(cap);
      const p = { x: c.x, z: c.z, r, top, bottom: base - 3, solid: true }; G.platforms.push(p);
      colliders.push({ x: c.x, z: c.z, r, top, camOnly: true });
      this.walls.push({ x: c.x, z: c.z, r, base, top, step: r > 5 ? 0.25 : 0.8 });
    }
    { const sp = this.walls[1]; Q.blossoms['rime-spire'] = new Blossom('rime-spire', 'rime', new THREE.Vector3(sp.x, sp.top + 1.3, sp.z), s); Q.summits.push(new Summit('rime-spire', new THREE.Vector3(sp.x, sp.top, sp.z), 2.6)); Q.all = Object.values(Q.blossoms); }

    // ----- the blizzard field: windbreak stones -----
    this.stones = STONES.map(([lx, lz], i) => { const p = P('rime', lx, lz), m = new THREE.Mesh(new THREE.DodecahedronGeometry(1, 0), rock); m.scale.set(3, 2.4, 1.6); m.position.set(p.x, p.y + 1.2, p.z); m.rotation.y = i * 0.7; m.castShadow = true; m.userData.level = 'rime'; s.add(m);
      const sn = new THREE.Mesh(new THREE.DodecahedronGeometry(1, 0), snowM); sn.scale.set(2.6, 0.7, 1.4); sn.position.set(p.x, p.y + 3, p.z); sn.rotation.y = i * 0.7; sn.userData.level = 'rime'; s.add(sn);
      colliders.push({ x: p.x, z: p.z, r: 2.2, top: p.y + 3.3 }); return { x: p.x, z: p.z, w: 3.2 }; });
    { const a = P('rime', -20, -12), b = P('rime', 20, -46); this.field = { x0: a.x, x1: b.x, z0: b.z, z1: a.z }; } // world box of the blizzard

    // ----- fire bowls (burn out), watchfires (for good), and the hot spring by the landing -----
    const mk = (lx, lz, sc, id) => { const p = P('rime', lx, lz), b = new Brazier(id, p, s); b.obj.scale.setScalar(sc); b.top.y = p.y + 2.6 * sc; b.obj.userData.level = 'rime'; b.isle = 'rime'; return b; };
    this.bowls = BOWLS.map(([lx, lz], i) => { const b = mk(lx, lz, 0.72, i); b.beacon.visible = false; b.life = 0; return b; });
    this.fires = FIRES.map(([lx, lz], i) => { let b; if (i === 1) { const w = this.walls[0]; b = new Brazier(i, new THREE.Vector3(w.x, w.top, w.z), s); b.obj.scale.setScalar(1.5); b.top.y = w.top + 3.9; b.obj.userData.level = 'rime'; b.isle = 'rime'; } else { b = mk(lx, lz, 1.5, i); colliders.push({ x: b.pos.x, z: b.pos.z, r: 1.5, top: b.pos.y + 3.4 }); } b.watch = true; return b; });
    G.allLamps.push(...this.bowls, ...this.fires);
    { const p = P('rime', SPRING[0], SPRING[1]); this.spring = p; const pool = new THREE.Mesh(new THREE.CircleGeometry(2.6, 24).rotateX(-Math.PI / 2), new THREE.MeshBasicMaterial({ color: new THREE.Color(0.55, 0.9, 1.0) })); pool.position.set(p.x, p.y + 0.06, p.z); pool.userData.level = 'rime'; s.add(pool);
      const rim = new THREE.Mesh(new THREE.TorusGeometry(2.7, 0.45, 6, 20).rotateX(Math.PI / 2), rock); rim.position.set(p.x, p.y + 0.1, p.z); rim.userData.level = 'rime'; s.add(rim);
      const gl = glowSprite(0x9fe8ff, 7, 0.4); gl.position.set(p.x, p.y + 0.8, p.z); gl.userData.level = 'rime'; s.add(gl); }

    // ----- the Rime Heart in the middle -----
    this.heart = new Heart(P('rime', 0, 0), s, 1); this.heart.mat.color.setHex(0x8fb8e0);

    // ----- the aurora -----
    this.sky = aurora(); this.sky.position.set(I.cx, I.cy, I.cz); this.sky.userData.level = 'rime'; s.add(this.sky);

    // ----- snowy pines, rocks and ice crystals: seeded, clear of paths, lake, walls, stones, bowls and the landing -----
    { const RR = rngf(71), segs = I.paths.flatMap((p) => p.slice(1).map((b, k) => [p[k], b])), segD = (x, z) => Math.min(...segs.map(([a, b]) => { const dx = b[0] - a[0], dz = b[1] - a[1], t = Math.max(0, Math.min(1, ((x - a[0]) * dx + (z - a[1]) * dz) / (dx * dx + dz * dz))); return Math.hypot(x - a[0] - dx * t, z - a[1] - dz * t); }));
      const near = (lx, lz, pts, d) => pts.some(([x, z]) => Math.hypot(lx - x, lz - z) < d);
      const ok = (lx, lz) => { const d = Math.hypot(lx, lz); return d < I.R * 0.9 && d > 9 && segD(lx, lz) > 3 && Math.hypot(lx - RLAKE.x, lz - RLAKE.z) > RLAKE.r + 3 && !near(lx, lz, [[RMESA.x, RMESA.z]], 9) && !near(lx, lz, [[RSPIRE.x, RSPIRE.z]], 4) && !near(lx, lz, STONES.concat(BOWLS, FIRES, [SPRING]), 4.5) && !(Math.abs(lx) < 22 && lz < -12) && Math.hypot(lx, lz - 40) > 9; };
      const N = 110, lower = new THREE.InstancedMesh(new THREE.ConeGeometry(1.6, 2.6, 7).translate(0, 2.3, 0), patchLit(new THREE.MeshLambertMaterial({ color: 0x2a4a40, flatShading: true })), N), upper = new THREE.InstancedMesh(new THREE.ConeGeometry(1.15, 2.2, 7).translate(0, 3.9, 0), patchLit(new THREE.MeshLambertMaterial({ color: 0x325446, flatShading: true })), N);
      const caps = new THREE.InstancedMesh(new THREE.ConeGeometry(0.75, 1.3, 7).translate(0, 4.9, 0), snowM, N), trunk = new THREE.InstancedMesh(new THREE.CylinderGeometry(0.22, 0.3, 1.4, 5).translate(0, 0.7, 0), patchLit(new THREE.MeshLambertMaterial({ color: 0x5a4436 })), N);
      const rocks = new THREE.InstancedMesh(new THREE.DodecahedronGeometry(1, 0), rock, 60), crys = new THREE.InstancedMesh(new THREE.OctahedronGeometry(0.55, 0), ice, 90);
      const m4 = new THREE.Matrix4(), q = new THREE.Quaternion(), sc = new THREE.Vector3(), up = new THREE.Vector3(0, 1, 0); let nt = 0, nr = 0, nc = 0;
      for (let tries = 0; tries < 3000 && (nt < N || nr < 60 || nc < 90); tries++) {
        const lx = (RR() * 2 - 1) * I.R, lz = (RR() * 2 - 1) * I.R; if (!ok(lx, lz)) continue; const p = P('rime', lx, lz), kind = RR();
        if (kind < 0.6 && nt < N) { const k = 0.8 + RR() * 0.7; q.setFromAxisAngle(up, RR() * 6); m4.compose(v3.set(p.x, p.y - 0.1, p.z), q, sc.set(k, k * (0.9 + RR() * 0.4), k)); for (const im of [lower, upper, caps, trunk]) im.setMatrixAt(nt, m4); nt++; colliders.push({ x: p.x, z: p.z, r: 0.5 * k, top: p.y + 5 * k }); }
        else if (kind < 0.8 && nr < 60) { q.setFromEuler(new THREE.Euler(RR(), RR() * 6, RR())); m4.compose(v3.set(p.x, p.y + 0.1, p.z), q, sc.set(0.7 + RR() * 1.2, 0.5 + RR() * 0.8, 0.7 + RR() * 1.1)); rocks.setMatrixAt(nr++, m4); }
        else if (nc < 90) for (let j = 0; j < 3 && nc < 90; j++) { const x = p.x + (RR() - 0.5) * 2.4, z = p.z + (RR() - 0.5) * 2.4, y = groundAt(x, z, p.y + 3), h = 0.8 + RR() * 1.8; q.setFromEuler(new THREE.Euler((RR() - 0.5) * 0.6, RR() * 6, (RR() - 0.5) * 0.6)); m4.compose(v3.set(x, y + h * 0.35, z), q, sc.set(0.6 + RR() * 0.4, h, 0.6 + RR() * 0.4)); crys.setMatrixAt(nc++, m4); } }
      for (const im of [lower, upper, caps, trunk]) { im.count = nt; im.castShadow = true; } rocks.count = nr; crys.count = nc; rocks.castShadow = crys.castShadow = true;
      for (const im of [lower, upper, caps, trunk, rocks, crys]) { im.userData.level = 'rime'; s.add(im); } }

    // ----- motes: along the blizzard, up the walls, round the lake (added after every other world's motes) -----
    for (const [lx, lz, up] of [[0, -13, 1.2], [-1, -20, 1.2], [1, -27, 1.2], [0, -33, 1.2], [-12, 8, 1.2], [-20, 12, 1.2], [16, -6, 1.2], [18, 12, 1.2], [8, 26, 1.2], [-8, 30, 1.2]]) G.motes.add(P('rime', lx, lz, up));
    for (const w of this.walls) for (let k = 1; k <= 3; k++) { const a = k * 1.9; G.motes.add(new THREE.Vector3(w.x + Math.cos(a) * (w.r + 1), w.base + (w.top - w.base) * k / 4 + 1, w.z + Math.sin(a) * (w.r + 1))); }
    for (let k = 0; k < 4; k++) { const a = k * Math.PI / 2 + 0.4, d = (this.lake.r + this.lake.isle) / 2; G.motes.add(new THREE.Vector3(this.lake.x + Math.cos(a) * d, this.lake.y + 1.4, this.lake.z + Math.sin(a) * d)); }

    this.hud(); this.watchS = 0;
  }

  // ---------- the warmth bar and the frost at the edges of the screen ----------
  hud() {
    const bar = document.createElement('div'); bar.style.cssText = 'position:absolute;left:0;top:10.5vh;display:none;align-items:center;gap:1vh;font:2.2vh sans-serif;color:#dff2ff;text-shadow:0 1px 3px #000';
    bar.innerHTML = '<span style="font-size:3vh">&#10052;</span><div style="width:18vh;height:1.2vh;background:rgba(11,13,22,.75);overflow:hidden;border:.2vh solid rgba(241,228,194,.45)"><div class="rfill" style="height:100%;width:100%;background:#e8a03c"></div></div>';
    (document.getElementById('hud') || document.body).appendChild(bar); this.bar = bar; this.fill = bar.querySelector('.rfill');
    const fr = document.createElement('div'); fr.style.cssText = 'position:fixed;inset:0;pointer-events:none;opacity:0;z-index:4;background:radial-gradient(ellipse at center, rgba(200,230,255,0) 45%, rgba(210,235,255,.55) 78%, rgba(235,248,255,.95) 100%)';
    document.body.appendChild(fr); this.frost = fr;
  }

  restore() {
    const R = this.G.state.rime; this.fires.forEach((f, i) => { if (R.fires[i]) this.kindle(f, true); });
    this.heart.setProgress(R.fires.filter(Boolean).length);
  }

  interact(pl) {
    if (this.G.level !== 'rime') return null;
    for (const f of this.fires) if (!f.lit && Math.hypot(f.pos.x - pl.x, f.pos.z - pl.z) < 4 && Math.abs(f.pos.y - pl.y) < 3) return { html: '<span class="btn x">X</span> Kindle the watchfire', act: () => this.kindle(f, false) };
    return null;
  }
  kindle(f, quiet) {
    const G = this.G; f.light(G, true); if (quiet) { f.grow = 1; } else f.grow = 0; G.state.rime.fires[f.id] = 1; const n = G.state.rime.fires.filter(Boolean).length; this.heart.setProgress(n); if (quiet) return;
    sfx('brazier'); sfx('wisp'); rumble(0.7, 0.6, 400); burst(f.top, { n: 70, color: 0xffb060, speed: 9, life: 1.4, size: 0.6, up: 4 }); this.warmth = 1;
    if (n < 3) { G.ui.banner('a watchfire burns', `${n} of 3`, 'Its warmth reaches a long way'); G.ui.objective(`Light the three watchfires of Rimehollow &nbsp; ${n} / 3`, 9); }
    else { G.ui.banner('all three burn', 'The Rime Heart stirs', 'Go to the heart in the middle of the isle'); G.ui.objective('Wake the Rime Heart', 14); }
    G.save();
  }

  // ---------- spells ----------
  inLake(x, z) { const d = Math.hypot(x - this.lake.x, z - this.lake.z); return d < this.lake.r && d > this.lake.isle; }
  addIce(p) { this.made = (this.made || 0) + 1; this.ice.push(p); this.G.platforms.push(p); this.G.scene.add(p.mesh); if (this.ice.length > MAX_ICE) this.melt(this.ice[0]); }
  melt(p) { const i = this.ice.indexOf(p); if (i < 0) return; this.ice.splice(i, 1); const j = this.G.platforms.indexOf(p); if (j >= 0) this.G.platforms.splice(j, 1); this.G.scene.remove(p.mesh); burst(v3.set(p.x, p.top, p.z), { n: 16, color: 0xdff4ff, speed: 3, life: 0.6, size: 0.4 }); }
  waterAt(pos, r) {
    if (this.G.level !== 'rime') return false; let hit = false; const G = this.G, pl = G.player.pos;
    for (const b of this.bowls) if (b.lit && b.top.distanceTo(pos) < r + 0.8) { b.snuff(); b.life = 0; hit = true; G.hintOnce('rime-douse', 'Water puts the fire bowls out. Mind where you throw it.', 7); }
    for (const w of this.walls) { const dx = pos.x - w.x, dz = pos.z - w.z, d = Math.hypot(dx, dz); if (d > w.r + 1.8 || pos.y < w.base + 0.6 || pos.y > w.top - 0.3) continue;
      let y = Math.min(pos.y, w.top - 0.4); if (Math.hypot(pl.x - w.x, pl.z - w.z) < w.r + 6) y = Math.min(y, pl.y + 2.5); y = Math.max(y, w.base + 1);
      const a = Math.atan2(dz, dx), cx = w.x + Math.cos(a) * (w.r + 0.95), cz = w.z + Math.sin(a) * (w.r + 0.95), old = this.ice.find((p) => Math.hypot(p.x - cx, p.z - cz) < 2.2 && Math.abs(p.top - y) < 1.4);
      if (old) { old.life = LEDGE_SECS; return true; }
      const mesh = new THREE.Group(); mesh.position.set(cx, y, cz); mesh.rotation.y = -a; const slab = new THREE.Mesh(new THREE.CylinderGeometry(1.4, 1.1, 0.45, 7), this.iceMat); slab.position.y = -0.22; slab.castShadow = true; mesh.add(slab);
      for (let k = 0; k < 4; k++) { const ic = new THREE.Mesh(new THREE.ConeGeometry(0.16, 0.9 + (k % 2) * 0.5, 5), this.iceMat); ic.rotation.x = Math.PI; ic.position.set((k - 1.5) * 0.55, -0.85, 0.3 * (k % 2)); mesh.add(ic); }
      mesh.userData.level = 'rime'; this.addIce({ x: cx, z: cz, r: 1.35, top: y, bottom: y - 0.5, solid: true, mesh, life: LEDGE_SECS, ledge: true });
      sfx('ice'); burst(v3.set(cx, y, cz), { n: 24, color: 0xdff6ff, speed: 4, life: 0.7, size: 0.45 }); G.hintOnce('rime-ledge', 'Water freezes on the frost wall. Throw it a little above you and climb.', 9); return true; }
    if (this.inLake(pos.x, pos.z) && Math.abs(pos.y - this.lake.y) < 3) {
      const old = this.ice.find((p) => !p.ledge && Math.hypot(p.x - pos.x, p.z - pos.z) < 2.8); if (old) { old.life = FLOE_SECS; return true; }
      const mesh = new THREE.Mesh(new THREE.CylinderGeometry(1.95, 1.6, 0.5, 8), this.iceMat); mesh.position.set(pos.x, this.lake.y + 0.05, pos.z); mesh.rotation.y = Math.random() * 3; mesh.receiveShadow = true; mesh.userData.level = 'rime';
      this.addIce({ x: pos.x, z: pos.z, r: 1.95, top: this.lake.y + 0.3, bottom: this.lake.y - 0.6, solid: true, mesh, life: FLOE_SECS, floe: true });
      sfx('ice'); burst(v3.set(pos.x, this.lake.y + 0.3, pos.z), { n: 24, color: 0xdff6ff, speed: 4, life: 0.7, size: 0.45, flat: true }); G.hintOnce('rime-floe', 'The lake freezes where the water lands. A floe holds for a while.', 9); return true; }
    return hit;
  }
  fireAt(pos, r) {
    if (this.G.level !== 'rime') return false; let hit = false;
    for (const b of this.bowls) if (!b.lit && b.top.distanceTo(pos) < r + 1.4) { b.light(this.G, true); b.grow = 0; b.life = BOWL_SECS; sfx('brazier'); burst(b.top, { n: 40, color: 0xffb060, speed: 7, life: 1, size: 0.5, up: 3 }); hit = true; this.G.hintOnce('rime-bowl', 'A fire bowl. Stand close to warm up. It burns out after a while; light it again.', 9); }
    else if (b.lit && b.top.distanceTo(pos) < r + 1.4) { b.life = BOWL_SECS; hit = true; }
    for (const f of this.fires) if (!f.lit && f.top.distanceTo(pos) < r + 1.6) { hit = true; this.G.hintOnce('rime-watch', 'The watchfire\'s wood is frozen through. Kindle it by hand: walk up to it.', 8); }
    for (const p of [...this.ice]) if (Math.hypot(p.x - pos.x, p.z - pos.z) < r + p.r && Math.abs(p.top - pos.y) < r + 1) { this.melt(p); hit = true; }
    return hit;
  }
  targets(consider, wantFire, wantWater) {
    const G = this.G; if (G.level !== 'rime') return; const pl = G.player;
    if (wantFire) for (const b of this.bowls) if (!b.lit) consider(b.top, 0.05);
    if (!wantWater) return;
    for (const w of this.walls) { const dx = pl.pos.x - w.x, dz = pl.pos.z - w.z, d = Math.hypot(dx, dz); if (d > w.r + 7 || pl.pos.y > w.top - 1.2) continue;
      const a = Math.atan2(dz, dx) + w.step, y = Math.min(pl.pos.y + 2.4, w.top - 0.4), cx = w.x + Math.cos(a) * (w.r + 0.95), cz = w.z + Math.sin(a) * (w.r + 0.95);
      if (this.ice.some((p) => Math.hypot(p.x - cx, p.z - cz) < 2 && Math.abs(p.top - y) < 1.2)) continue; consider(new THREE.Vector3(w.x + Math.cos(a) * (w.r + 0.2), y, w.z + Math.sin(a) * (w.r + 0.2)), 0.4); }
    if (Math.hypot(pl.pos.x - this.lake.x, pl.pos.z - this.lake.z) < this.lake.r + 6) { const fx = Math.sin(pl.yaw), fz = Math.cos(pl.yaw); // the first open water just ahead of you
      for (const k of [3.4, 4.6, 5.8]) { const x = pl.pos.x + fx * k, z = pl.pos.z + fz * k; if (!this.inLake(x, z)) continue; if (!this.ice.some((p) => p.floe && Math.hypot(p.x - x, p.z - z) < 2.6)) consider(new THREE.Vector3(x, this.lake.y, z), 0.45); break; } }
  }
  solidHit(p) {
    if (this.G.level !== 'rime') return false;
    return this.walls.some((w) => Math.hypot(p.x - w.x, p.z - w.z) < w.r + 0.5 && p.y < w.top && p.y > w.base) || (this.inLake(p.x, p.z) && p.y < this.lake.y + 0.25);
  }

  heat(p) { // is there a fire, a watchfire, the spring or the ship's lamp close by?
    if (this.bowls.some((b) => b.lit && Math.hypot(b.pos.x - p.x, b.pos.z - p.z) < 6.5 && Math.abs(b.pos.y - p.y) < 5)) return true;
    if (this.fires.some((b) => b.lit && Math.hypot(b.pos.x - p.x, b.pos.z - p.z) < 11 && Math.abs(b.pos.y - p.y) < 8)) return true;
    if (Math.hypot(this.spring.x - p.x, this.spring.z - p.z) < 6) return true;
    const v = this.G.voyage; return !!(v?.ship.visible && v.at === 'rime' && v.helmPos().distanceTo(p) < 9);
  }

  update(dt) {
    const G = this.G, pl = G.player, here = G.level === 'rime'; this.heart.update(dt, G);
    const awake = !!G.state.heart10; for (const m of this.sky.userData.mats) { m.uniforms.uT.value = G.time; m.uniforms.uK.value += ((awake ? 1 : 0.15 + 0.85 * G.warm) - m.uniforms.uK.value) * Math.min(1, dt); }
    for (const b of [...this.bowls, ...this.fires]) b.update(dt, G);
    if (!here) { this.bar.style.display = 'none'; this.frost.style.opacity = 0; this.gusting = false; return; }
    for (const b of this.bowls) if (b.lit && (b.life -= dt) <= 0) b.snuff();
    for (const p of [...this.ice]) { p.life -= dt; p.mesh.visible = p.life > 4 || Math.sin(G.time * 16) > -0.3; if (p.life <= 0) this.melt(p); }
    for (const f of this.fires) f.beacon.visible = !f.lit;

    // the blizzard: in pulses it streams south across the north field; the stones give shelter
    const t = G.time % GUST.period, F = this.field, p = pl.pos, inField = p.x > F.x0 && p.x < F.x1 && p.z > F.z0 && p.z < F.z1 && !awake;
    const wasGust = this.gusting; this.gusting = inField && t < GUST.on;
    if (this.gusting && !wasGust) { sfx('glide'); G.hintOnce('rime-blizzard', 'The blizzard comes in gusts. Shelter behind the stones until it passes.', 9); }
    const sheltered = this.stones.some((s) => Math.abs(s.x - p.x) < s.w && p.z - s.z > 0.5 && p.z - s.z < 5.5);
    if (this.gusting && !sheltered && !pl.frozen) { p.z += GUST.push * dt * (pl.grounded ? 1 : 1.4); }

    // warmth
    const busy = pl.frozen || G.cut || G.voyage?.travel || G.mode !== 'play';
    const deep = !!this.deepCold?.(p); // the Frost Vault stays cold
    if (awake && !deep) this.warmth = 1;
    else if (!busy) {
      if (this.heat(p)) { this.warmth = Math.min(1, this.warmth + dt * 0.6); if (pl.grounded) (this.warmSpot ??= p.clone()).copy(p); }
      else this.warmth -= dt / WARM_SECS * (this.gusting && !sheltered ? GUST_DRAIN : 1) * (this.G.charms?.on('rime') ? 0.5 : 1);
      if (this.warmth < 0.35) G.hintOnce('rime-cold', 'The cold is getting in. Get to a fire: light a bowl with Ember, or find the hot spring.', 9);
      if (this.warmth <= 0) this.chill('The cold drove you back to the last fire.');
    }
    // open water takes your warmth at once
    if (pl.grounded && !pl.standingOn && !this.inLake(p.x, p.z) && p.y > this.lake.y + 0.4) (this.safe ??= p.clone()).copy(p);
    if (!busy && this.inLake(p.x, p.z) && !pl.standingOn && p.y < this.lake.y + 0.2) { sfx('splash'); burst(v3.set(p.x, this.lake.y, p.z), { n: 30, color: 0xcfeaff, speed: 5, life: 0.8, size: 0.5, up: 3 }); this.chill('The water is ice-cold. Freeze a way across with Tide.', this.safe); }

    this.bar.style.display = awake && !deep ? 'none' : 'flex'; this.fill.style.width = `${Math.max(0, this.warmth) * 100}%`;
    this.fill.style.background = this.warmth < 0.3 ? '#9fd6f2' : '#e8a03c'; // cold blue when it runs low
    const cold = Math.max(0, 1 - this.warmth / 0.6); this.frost.style.opacity = (cold * cold * 0.9).toFixed(3);
  }
  chill(msg, to) {
    const G = this.G, pl = G.player; this.warmth = 0.6;
    if (pl.iframes > 0) return; pl.hurt(pl.pos.clone().add(v3.set(0, 0, -1)), G);
    if (pl.hp > 0) { const dest = to || this.warmSpot || this.spring.clone().setY(this.spring.y + 0.5).add(v3.set(3, 0, 0)); pl.teleport(dest.clone()); pl.vel.set(0, 0, 0); pl.iframes = 1.4; G.ui.flash(0.5, '#dff2ff'); G.snapCamera(); G.ui.hint(msg, 6); }
  }
}

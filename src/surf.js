// Mistmere's own rule: water carries you. Throw Tide into a flume and a wave runs along it, uphill too; step on and you ride it, for as
// long as you keep throwing water ahead of you. Jump the breaks, burn the thorns in the way, gust yourself along. The last water of the
// isle sleeps in the cistern at the top: wake it, and it takes you all the way down and out over the dry lake. That wakes the heart
// (`state.heart2`). From then on both flumes run for good. State: `surf.l`, which landings have been reached (each keeps a geyser up to it).
import * as THREE from 'three';
import { P, groundAt, colliders, ramps, LAKE } from './world.js';
import { patchLit, U } from './shaders.js';
import { glowSprite, burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Bramble, Spring } from './entities.js';
import { chunk } from './road.js';

const v = new THREE.Vector3(), R = Math.PI / 180, STEP = 1.2, W = 1.7, REACH = 80, WET_T = 9, WAVE = 78, HEAD = 40, BASE_V = 20, MAX_V = 36, HOP = 13;
// flume points round the lake: [degrees, distance from the middle, height]; x east, z south, degrees run from east through south
const UP = [[150, 50, 1.6], [128, 53, 5], [100, 54, 6], [60, 54, 9], [0, 54, 11.6], [-48, 49, 13.8], [-100, 54, 20], [-170, 54, 28], [-230, 54, 35], [-258, 52, 38.4]];
const DOWN = [[90, 42, 37.6], [70, 40, 36], [40, 40, 26], [15, 40, 24], [5, 40, 25.5], [-30, 40, 17], [-70, 40, 14.5], [-85, 40, 16], [-125, 40, 10], [-165, 40, 8.4]];
const TAIL = [[-38.5, 0, 7.6], [-34, 8, 7.2], [-27, 12, 7.6], [-20, 12, 9.6]]; // the lip, in x and z: it throws you out over the lake
const GAPS = [[104, 6], [25, 8], [-82, 9], [-212, 10]], THORNS = [82, -14, -130, -244]; // degrees along the way up, and how wide
const LANDS = [{ a: 60, r: 48.4, y: 9, g: [60, 60] }, { ledge: true, g: [-66, 55] }, { a: -170, r: 48.4, y: 28, g: [-170, 60] }], CIS = { a: 95, r: 47, y: 38, R: 6.6 };

export class Surf {
  constructor(G) {
    this.G = G; this.t = 0; this.stage = 0; this.cur = null; this.hop = null; this.S = G.state.surf || (G.state.surf = { l: [0, 0, 0] }); const c = this.c = P('mist', 0, 0); c.y = 4;
    this.wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x86603c, side: THREE.DoubleSide })); this.stone = patchLit(new THREE.MeshLambertMaterial({ color: 0x8c8f9c }));
    const polar = (l) => l.map(([a, r, y]) => new THREE.Vector3(c.x + Math.cos(a * R) * r, c.y + y, c.z + Math.sin(a * R) * r));
    const arc = (l) => { const o = []; for (let i = 0; i < l.length - 1; i++) { const n = Math.ceil(Math.abs(l[i + 1][0] - l[i][0]) / 6); for (let k = 0; k < n; k++) o.push(l[i].map((q, j) => q + (l[i + 1][j] - q) * k / n)); } o.push(l[l.length - 1]); return o; };
    this.up = this.flume(polar(arc(UP)), 'up'); this.down = this.flume(polar(arc(DOWN)).concat(TAIL.map(([x, z, y]) => new THREE.Vector3(c.x + x, c.y + y, c.z + z))), 'down'); this.all = [this.up, this.down];
    const at = (a) => { const q = v.set(c.x + Math.cos(a * R) * 54, 0, c.z + Math.sin(a * R) * 54), n = this.up.n; let b = 0, bd = 1e9; const want = (150 - a) / 406 * n; for (let i = Math.max(0, Math.floor(want - n * 0.12)); i < Math.min(n, want + n * 0.12); i++) { const p = this.up.p[i], d = Math.hypot(p.x - q.x, p.z - q.z); if (d < bd) { bd = d; b = i; } } return b * STEP; };
    this.up.gaps = GAPS.map(([a, w]) => { const s = at(a); return [s - w / 2, s + w / 2]; });
    for (const ch of this.all) this.build(ch);
    let seed = 7; const rand = () => (seed = (seed * 16807) % 2147483647) / 2147483647; this.thorns = THORNS.map((a) => { const s = at(a), q = this.pt(this.up, s, new THREE.Vector3()), d = this.dir(this.up, s), bs = [-1.1, 1.1].map((k) => { const b = new Bramble(new THREE.Vector3(q.x - d.z * k, q.y, q.z + d.x * k), G.scene, rand, 1); b.col.bottom = q.y - 1; G.brambles.push(b); return b; }); return { s, bs }; });
    // the landings: a rest, a spring, and a geyser from the ground once you have been there
    this.lands = LANDS.map((l, i) => { let p; if (l.ledge) p = P('ledge', 0, 0); else { p = new THREE.Vector3(c.x + Math.cos(l.a * R) * l.r, c.y + l.y, c.z + Math.sin(l.a * R) * l.r); this.deck(p, 3.9); }
      const spring = new Spring(i, p, G.scene); spring.obj.scale.setScalar(0.8); const col = colliders[colliders.length - 1]; col.bottom = p.y - 1; col.r = 1.4; spring.beacon.visible = false; const x = c.x + Math.cos(l.g[0] * R) * l.g[1], z = c.z + Math.sin(l.g[0] * R) * l.g[1], base = new THREE.Vector3(x, groundAt(x, z, c.y + 8), z);
      const ring = new THREE.Mesh(new THREE.TorusGeometry(1.7, 0.4, 7, 18), this.stone); ring.rotation.x = Math.PI / 2; ring.position.copy(base).y += 0.25; ring.castShadow = ring.receiveShadow = true; G.scene.add(ring);
      const jet = new THREE.Mesh(new THREE.CylinderGeometry(1.1, 1.5, 1, 14, 1, true).translate(0, 0.5, 0), this.jetMat ||= new THREE.MeshBasicMaterial({ color: 0x9fdcff, transparent: true, opacity: 0.42, depthWrite: false, side: THREE.DoubleSide })); jet.position.copy(base); jet.scale.y = 0.01; jet.visible = false; G.scene.add(jet);
      return { i, p, spring, base, jet, h: p.y - base.y + 4, on: false, k: 0 }; });
    // the cistern and the last water in it
    { const p = this.cis = new THREE.Vector3(c.x + Math.cos(CIS.a * R) * CIS.r, c.y + CIS.y, c.z + Math.sin(CIS.a * R) * CIS.r); this.deck(p, CIS.R, true); const rim = new THREE.Mesh(new THREE.TorusGeometry(3, 0.45, 8, 28), this.stone); rim.rotation.x = Math.PI / 2; rim.position.copy(p).y += 0.35; rim.castShadow = true; G.scene.add(rim);
      this.pool = new THREE.Mesh(new THREE.CircleGeometry(2.9, 28).rotateX(-Math.PI / 2), new THREE.MeshBasicMaterial({ color: 0x3f9ad0 })); this.pool.position.copy(p).y += 0.42; G.scene.add(this.pool); this.glow = glowSprite(0xffc46a, 11, 0.5); this.glow.position.copy(p).y += 2; G.scene.add(this.glow);
      this.cork = chunk(1.55, 8); this.cork.userData.global = false; this.cork.position.copy(p).y += 0.9; G.scene.add(this.cork); }
    this.lands.forEach((l) => { if (this.S.l[l.i]) this.reach(l, true); }); if (G.state.heart2) this.settle();
  }
  get taken() { return this.stage > 0 || !!this.G.state.heart2; }
  get busy() { return this.stage === 1 || this.stage === 2 || this.t - (this.landT ?? -99) < 6; }
  get T() { return this.cis; }
  get after() { return 'Ride it down'; }
  settle() { this.stage = 3; for (const th of this.thorns) for (const b of th.bs) if (b.state === 0) { b.state = 1; b.t = 2; } for (const ch of this.all) ch.ever = true; for (const l of this.lands) this.reach(l, true); this.glow.visible = this.cork.visible = false; }

  // ---- the flumes ----
  flume(ctrl, name) {
    const curve = new THREE.CatmullRomCurve3(ctrl, false, 'centripetal'), len = curve.getLength(); curve.arcLengthDivisions = 1200; curve.updateArcLengths(); const n = Math.floor(len / STEP), p = []; for (let i = 0; i <= n; i++) p.push(curve.getPointAt(i / n));
    for (const q of p) { const g = groundAt(q.x, q.z, q.y + 3); if (g > q.y - 0.7 && g < q.y + 4) q.y = g + 0.7; } for (let k = 0; k < 6; k++) for (let i = 1; i < n; i++) p[i].y = (p[i - 1].y + p[i].y * 2 + p[i + 1].y) / 4;
    return { name, p, n, len: n * STEP, gaps: [], wet: null, ever: false };
  }
  pt(ch, s, o = new THREE.Vector3()) { const f = Math.max(0, Math.min(ch.n - 0.001, s / STEP)), i = Math.floor(f); return o.lerpVectors(ch.p[i], ch.p[i + 1], f - i); }
  dir(ch, s, o = new THREE.Vector3()) { const i = Math.max(1, Math.min(ch.n - 1, Math.round(s / STEP))); return o.subVectors(ch.p[i + 1], ch.p[i - 1]).normalize(); }
  gapAt(ch, s) { return ch.gaps.find((g) => s > g[0] && s < g[1]); }
  nearest(ch, q, dy = 3) { let b = -1, bd = 1e9; for (let i = 0; i <= ch.n; i++) { const p = ch.p[i]; if (Math.abs(p.y - q.y) > dy) continue; const d = (p.x - q.x) ** 2 + (p.z - q.z) ** 2; if (d < bd) { bd = d; b = i; } } return b < 0 ? null : { ch, s: b * STEP, d: Math.sqrt(bd) }; }
  build(ch) {
    const G = this.G, prof = [[-W - 0.18, 0.85], [-W - 0.18, -0.32], [W + 0.18, -0.32], [W + 0.18, 0.85], [W, 0.85], [W, 0], [-W, 0], [-W, 0.85], [-W - 0.18, 0.85]], pos = [], idx = [], wp = [], wu = [], wi = [], d = new THREE.Vector3(); let prev = -1, wprev = -1;
    for (let i = 0; i <= ch.n; i++) { const p = ch.p[i], open = !this.gapAt(ch, i * STEP); this.dir(ch, i * STEP, d); const h = Math.hypot(d.x, d.z), sx = -d.z / h, sz = d.x / h;
      if (open) { const b = pos.length / 3; for (const [a, y] of prof) pos.push(p.x + sx * a, p.y + y, p.z + sz * a); if (prev >= 0) for (let k = 0; k < prof.length - 1; k++) idx.push(prev + k, b + k, prev + k + 1, b + k, b + k + 1, prev + k + 1); prev = b; } else prev = -1;
      const w = wp.length / 3; for (const a of [-W, W]) { wp.push(p.x + sx * a, p.y + 0.34, p.z + sz * a); wu.push(a / W, i * STEP); } if (wprev >= 0) wi.push(wprev, w, wprev + 1, w, w + 1, wprev + 1); wprev = w; }
    const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setIndex(idx); const flat = g.toNonIndexed(); flat.computeVertexNormals(); const m = new THREE.Mesh(flat, this.wood); m.userData.look = 'plain'; m.userData.crisp = true; m.castShadow = m.receiveShadow = true; G.scene.add(m);
    const wg = new THREE.BufferGeometry(); wg.setAttribute('position', new THREE.Float32BufferAttribute(wp, 3)); wg.setAttribute('uv', new THREE.Float32BufferAttribute(wu, 2)); wg.setIndex(wi); ch.mat = waterMat(); ch.water = new THREE.Mesh(wg, ch.mat); ch.water.userData.crisp = true; ch.water.visible = false; G.scene.add(ch.water);
    // you can always walk it: the floor is a run of short ramps
    for (let i = 0; i < ch.n; i += 5) { const j = Math.min(ch.n, i + 5); let a = i, b = j; const gp = ch.gaps.find((q) => q[1] > i * STEP && q[0] < j * STEP); if (gp) { if (gp[0] > i * STEP) b = Math.floor(gp[0] / STEP); else if (gp[1] < j * STEP) a = Math.ceil(gp[1] / STEP); else continue; if (b <= a) continue; } ramps.push({ a: ch.p[a].clone(), b: ch.p[b].clone(), w: W + 0.1 }); }
    // posts
    const posts = [], arms = []; for (let i = 6; i < ch.n; i += 13) { let p = ch.p[i]; if (this.gapAt(ch, i * STEP)) continue; if (ch.p.some((q) => q.y < p.y - 5 && Math.hypot(q.x - p.x, q.z - p.z) < 3)) { const dx = p.x - this.c.x, dz = p.z - this.c.z, h = Math.hypot(dx, dz); const o = new THREE.Vector3(p.x + dx / h * 3.6, p.y, p.z + dz / h * 3.6); arms.push([p, o]); p = o; } /* the flume runs under itself here: the post stands beside it, with an arm */ const y = groundAt(p.x, p.z, p.y - 1.2); if (!(y > -1e8) || p.y - y < 1.4) continue; posts.push([p, y]); colliders.push({ x: p.x, z: p.z, r: 0.42, top: p.y - 0.5, bottom: y - 1 }); }
    const im = new THREE.InstancedMesh(new THREE.CylinderGeometry(0.26, 0.42, 1, 8).translate(0, 0.5, 0), this.wood, posts.length); posts.forEach(([p, y], i) => im.setMatrixAt(i, new THREE.Matrix4().makeScale(1, p.y - y + 0.7, 1).setPosition(p.x, y - 1, p.z))); im.castShadow = im.receiveShadow = true; im.computeBoundingSphere(); im.computeBoundingBox(); G.scene.add(im);
    for (const [p, o] of arms) { const m = new THREE.Mesh(new THREE.BoxGeometry(0.4, 0.4, 5.4), this.wood); m.position.lerpVectors(p, o, 0.62).y -= 0.55; m.lookAt(o.x, m.position.y, o.z); m.castShadow = true; G.scene.add(m); }
  }
  deck(p, r, big) {
    const G = this.G, m = new THREE.Mesh(new THREE.CylinderGeometry(r, r * 0.82, 1.2, 22), this.stone); m.position.set(p.x, p.y - 0.6, p.z); m.castShadow = m.receiveShadow = true; G.scene.add(m); G.platforms.push({ x: p.x, z: p.z, r, top: p.y, bottom: p.y - 0.4, solid: true });
    const y = groundAt(p.x, p.z, p.y - 2), col = new THREE.Mesh(new THREE.CylinderGeometry(big ? 2.6 : 1.1, big ? 3.4 : 1.6, p.y - y + 1, 14), this.stone); col.position.set(p.x, (p.y + y) / 2 - 1, p.z); col.userData.look = 'brick'; col.castShadow = col.receiveShadow = true; G.scene.add(col); colliders.push({ x: p.x, z: p.z, r: big ? 3 : 1.4, top: p.y - 1.2, bottom: y - 1 });
  }

  // ---- water ----
  wetAt(ch, s) { const w = ch.wet; return ch.ever || (!!w && s > w.a && s < Math.min(w.head, w.b)); }
  pour(ch, s, now) { const w = ch.wet; if (ch.ever) return; const on = w && s > w.a - 6 && s < w.head + 12; ch.wet = { a: on ? Math.max(w.a, s - 40) : s - 3, b: Math.min(ch.len + 1, s + REACH), head: Math.max(on ? w.head : 0, now ? s + 26 : s + 3), t: WET_T }; if (ch.wet.head > ch.wet.b) ch.wet.b = ch.wet.head; sfx('splash'); }
  waterAt(pos, r) {
    const G = this.G; if (G.level !== 'mist') return false; let hit = false; if (this.stage === 0 && Math.hypot(pos.x - this.cis.x, pos.z - this.cis.z) < 3 + r && Math.abs(pos.y - this.cis.y) < 4) { this.burstOut(); return true; }
    if (this.cur) return false; for (const ch of this.all) { if (ch.ever || (ch === this.down && this.stage === 0)) continue; const n = this.nearest(ch, pos, 2.5); if (n && n.d < W + r * 0.6) { this.pour(ch, n.s); hit = true; } } return hit;
  }
  cast(kind) { if (this.cur && kind === 'tide') { this.pour(this.cur.ch, this.cur.s, true); burst(this.G.player.pos, { n: 22, color: 0xbfe8ff, speed: 6, life: 0.5, size: 0.45, up: 2 }); } } // riding, the water goes in ahead of you
  gust() { if (this.cur) { this.cur.v = Math.min(MAX_V, this.cur.v + 9); rumble(0.3, 0.4, 120); } }
  fireAt() { return false; } solidHit(pos) { const r = this.cur; if (r) return false; if (Math.hypot(pos.x - this.cis.x, pos.z - this.cis.z) < CIS.R && Math.abs(pos.y - this.cis.y) < 0.7) return true; for (const ch of this.all) { const n = this.nearest(ch, pos, 0.5); if (n && n.d < W && !this.gapAt(ch, n.s) && pos.y > ch.p[Math.round(n.s / STEP)].y - 0.4) return true; } return false; } interact() { return null; }
  targets(consider, wantFire, wantWater) {
    if (!wantWater || this.G.level !== 'mist' || this.cur) return; const p = this.G.player.pos; if (this.stage === 0) consider(v.copy(this.cis).setY(this.cis.y + 0.5).clone(), 0.5);
    if (this.up.ever) return; const n = this.nearest(this.up, p, 4); if (n && n.d < 16) { const s = Math.min(this.up.len - 1, n.s + (n.d < 3 ? 6 : 1)); if (!this.wetAt(this.up, s)) consider(this.pt(this.up, s), 0.15); }
  }

  // ---- riding ----
  get riding() { return !!this.cur; }
  ride(ch, s, lat, sp) { const G = this.G; this.cur = { ch, s, lat, v: sp }; this.hop = null; G.hang = this; this.last = null; sfx('splash'); rumble(0.3, 0.3, 120); }
  off() { const G = this.G; this.cur = null; if (G.hang === this) G.hang = null; this.cool = 0.25; G.player.model.rotation.set(0, 0, 0); }
  fly(vy, k = 1) { const G = this.G, pl = G.player, r = this.cur, d = this.dir(r.ch, r.s); this.off(); pl.vel.set(d.x * r.v * k, Math.max(vy, vy + d.y * r.v * 0.6), d.z * r.v * k); this.hop = { ch: r.ch, v: r.v * k };
    Object.assign(pl, { grounded: false, standingOn: null, launched: true, jumpsUsed: 0, doubled: false, airDodges: 0, airDodged: false, gustJumped: false, airT: 0.05, coyote: 0, jumpBuf: 0, longJ: false, flingV: r.v * k }); sfx('jump'); }
  swing(dt, input, cam) { // in place of player.update while the water has you
    const G = this.G, pl = G.player, r = this.cur, none = { ...input, pressed: {} };
    if (!r || G.level !== 'mist' || (this.last && pl.pos.distanceTo(this.last) > 4)) { if (r) this.off(); else G.hang = null; pl.update(dt, input, cam.yaw, G); return; }
    if (input.pressed.jump) { this.fly(HOP); pl.play('Jump_Start', 0.05, true, 1.6); pl.update(dt, none, cam.yaw, G); return; }
    if (input.pressed.dodge) { const d = this.dir(r.ch, r.s), k = Math.sign(input.moveX) || 1; this.fly(5, 0.4); pl.vel.x -= d.z * k * 9; pl.vel.z += d.x * k * 9; this.hop = null; pl.update(dt, none, cam.yaw, G); return; } // out over the side
    const d = this.dir(r.ch, r.s, v).clone(), wet = this.wetAt(r.ch, r.s + 0.5), big = r.ch === this.down;
    r.v += wet ? (BASE_V + (big ? 5 : 0) - r.v) * Math.min(1, dt * 0.9) - d.y * (big ? 34 : 6) * dt : -14 * dt; r.v = Math.min(MAX_V, Math.max(big ? 14 : 0, r.v));
    r.lat += (Math.max(-1, Math.min(1, input.moveX)) * (W - 0.55) - r.lat) * Math.min(1, dt * 6); const s0 = r.s; r.s += r.v * dt;
    if (!wet && r.v < 2) { this.off(); pl.vel.set(0, 0, 0); pl.update(dt, none, cam.yaw, G); return; } // the wave has run out: you are left standing in the flume
    for (const th of this.thorns) if (r.ch === this.up && s0 < th.s - 1.2 && r.s >= th.s - 1.2 && th.bs.some((b) => b.state === 0)) { r.s = th.s - 2.2; const e = this.pt(r.ch, r.s + 3); this.off(); pl.pos.copy(this.pt(r.ch, r.s)).y += 0.2; pl.hurt(e, G); pl.update(dt, none, cam.yaw, G); G.hintOnce('surf-thorn', 'Fire reaches further than you do. Try burning the thorns before you get there.', 5); return; }
    const gp = this.gapAt(r.ch, r.s); if (gp) { this.fly(3); pl.update(dt, none, cam.yaw, G); return; }
    if (r.s >= r.ch.len - 1) { r.s = r.ch.len - 1; if (big) { r.v = Math.max(26, r.v); this.fly(17, 0.72); pl.flingV = 0; this.hop = null; sfx('fanfare'); rumble(0.8, 0.8, 300); G.shake(0.3); if (this.stage === 1) this.wake(); } else { this.fly(7, 0.3); const x = this.cis.x - pl.pos.x, z = this.cis.z - pl.pos.z, h = Math.hypot(x, z) || 1; pl.vel.x = x / h * 8; pl.vel.z = z / h * 8; pl.flingV = 0; this.hop = null; } /* set down on the cistern's deck */ pl.update(dt, none, cam.yaw, G); return; }
    const q = this.pt(r.ch, r.s), h = Math.hypot(d.x, d.z); pl.pos.set(q.x - d.z / h * r.lat, q.y + 0.3, q.z + d.x / h * r.lat); pl.vel.set(d.x * r.v, d.y * r.v, d.z * r.v); this.last = pl.pos.clone(); pl.yaw = Math.atan2(d.x, d.z);
    if (Math.abs(input.lookX || 0) < 0.2) { let a = pl.yaw - Math.PI - cam.yaw; a = Math.atan2(Math.sin(a), Math.cos(a)); cam.yaw += a * Math.min(1, dt * 3.2); }
    for (const g of G.gloomlings) if (!g.dead && Math.abs(g.pos.y - pl.pos.y) < 2 && Math.hypot(g.pos.x - pl.pos.x, g.pos.z - pl.pos.z) < 2) { g.damage(2, pl.pos, G, 12, true); } // whatever stands in the way goes flying
    for (let i = 0; i < 3; i++) if (Math.random() < dt * 40) { const k = (Math.random() - 0.5) * 2; spawn(v.set(pl.pos.x - d.z * k, pl.pos.y + 0.1, pl.pos.z + d.x * k), { x: -d.x * 5 + (Math.random() - 0.5) * 3, y: 2 + Math.random() * 3, z: -d.z * 5 + (Math.random() - 0.5) * 3 }, { color: Math.random() < 0.5 ? 0xffffff : 0x9fdcff, life: 0.5, size: 0.4, gravity: 12 }); }
    pl.hangPose(dt, G, 0.12 - d.y * 0.5, -input.moveX * 0.35); pl.coyote = 0;
  }

  // ---- the last water ----
  burstOut() { const G = this.G; if (this.stage !== 0) return; this.stage = 1; this.burstT = 0; this.glow.visible = false; this.down.wet = { a: -5, b: this.down.len + 2, head: 2, t: 99 }; sfx('heart'); sfx('tide'); rumble(1, 1, 600); G.shake(0.6); burst(v.copy(this.cis).setY(this.cis.y + 1), { n: 140, color: 0x9fdcff, speed: 14, life: 1.4, size: 0.8, up: 8, gravity: 16 }); G.ui.banner('there goes the cork', 'Hold on!', 'Ride it down', true); G.ui.objective('Ride the water down with the piece', 12); sfx('pop'); }
  wake() { const G = this.G, h = G.heart2, S = G.state; if (this.stage !== 1) return; this.stage = 2; this.w = 0; h.awake = true; S.springs = [1, 1, 1]; h.setProgress(3); S.heart2 = true; LAKE.level = Math.max(LAKE.level, -8.6); this.up.ever = this.down.ever = true; for (const l of this.lands) this.reach(l, true);
    this.glide = [G.glideMul, G.glideSpeedMul]; G.glideMul = Math.min(0.6, G.glideMul || 1); sfx('heart'); G.ui.flash(0.6, '#dff6ff'); burst(v.copy(h.pos).setY(h.pos.y + 5), { n: 140, color: 0x9fdcff, speed: 16, life: 1.8, size: 0.8 }); G.save(); }
  reach(l, quiet) { if (l.on) return; l.on = true; l.spring.wake(this.G, true); this.S.l[l.i] = 1; if (quiet) return; sfx('brazier'); rumble(0.5, 0.5, 200); burst(l.spring.top, { n: 60, color: 0x8fd0ff, speed: 9, life: 1.2, size: 0.5, up: 5, gravity: 14 }); this.G.ui.hint('A geyser breaks out below. It will bring you back up here.', 5); this.G.save(); }

  update(dt) {
    const G = this.G; if (G.level !== 'mist') { if (this.cur) this.off(); return; } const pl = G.player, p = pl.pos; this.t += dt; this.cool = Math.max(0, (this.cool || 0) - dt);
    if (this.stage === 0 && G.state.heart2 && !G.cut) this.settle(); // an older save, woken at the heartstone
    for (const ch of this.all) { const w = ch.wet; if (w && !ch.ever) { w.head = Math.min(w.b, w.head + HEAD * dt); w.t -= dt; if (w.t <= 0) ch.wet = null; else if (w.head < w.b - 0.5 && Math.random() < dt * 60) { const q = this.pt(ch, w.head); spawn(v.set(q.x + (Math.random() - 0.5) * 2, q.y + 0.6, q.z + (Math.random() - 0.5) * 2), { x: 0, y: 4 + Math.random() * 3, z: 0 }, { color: 0xe8f8ff, life: 0.5, size: 0.6, gravity: 14 }); } }
      const u = ch.mat.uniforms, on = ch.ever || ch.wet; ch.water.visible = !!on; if (on) { u.uA.value = ch.ever ? -9 : ch.wet.a; u.uB.value = ch.ever ? 1e4 : Math.min(ch.wet.head, ch.wet.b); u.uK.value = ch.ever ? 1 : Math.min(1, ch.wet.t / 1.5); } }
    // stepping into running water, or coming down in it
    if (!this.cur && this.cool <= 0 && !G.hang && !G.ray?.riding && !pl.frozen && !pl.pound) for (const ch of this.all) { const n = this.nearest(ch, p, 1.3); if (!n || n.d > W + 0.1 || this.gapAt(ch, n.s) || n.s > ch.len - 4 || !this.wetAt(ch, n.s) || (ch.ever && this.up === ch && n.s < 0) || pl.vel.y > 2) continue;
      const d = this.dir(ch, n.s), q = this.pt(ch, n.s), h = Math.hypot(d.x, d.z), lat = ((p.z - q.z) * d.x - (p.x - q.x) * d.z) / h; if (p.y > q.y + 1.1) continue; const along = pl.vel.x * d.x + pl.vel.z * d.z; this.ride(ch, n.s, lat, Math.max(9, along)); pl.grounded = false; break; }
    // a jump off the wave follows the bend of the flume, unless you steer out of it
    if (this.hop) { const h = this.hop, n = !pl.grounded && !this.cur && !pl.gliding && !(pl.dodgeT > 0) && this.nearest(h.ch, p, 12); if (!n || n.d > 6) this.hop = null; else { const d = this.dir(h.ch, n.s + 1), q = this.pt(h.ch, n.s), hh = Math.hypot(d.x, d.z), off = ((p.z - q.z) * d.x - (p.x - q.x) * d.z) / hh, side = -off * 4; pl.vel.x = d.x / hh * h.v - d.z / hh * side; pl.vel.z = d.z / hh * h.v + d.x / hh * side; pl.yaw = Math.atan2(d.x, d.z); } }
    for (const l of this.lands) { l.spring.update(dt, G); if (!l.on && Math.hypot(p.x - l.p.x, p.z - l.p.z) < 6.5 && Math.abs(p.y - l.p.y) < 3) this.reach(l);
      if (!l.on) continue; l.k = Math.min(1, l.k + dt * 0.8); l.jet.visible = true; l.jet.scale.set(1 + Math.sin(this.t * 9) * 0.05, l.h * l.k * (1 + Math.sin(this.t * 5 + l.i) * 0.02), 1); const far = Math.hypot(p.x - l.base.x, p.z - l.base.z);
      if (far < 60) for (let i = 0; i < 2; i++) if (Math.random() < dt * 40) spawn(v.set(l.base.x + (Math.random() - 0.5) * 2, l.base.y + Math.random() * l.h, l.base.z + (Math.random() - 0.5) * 2), { x: 0, y: 9, z: 0 }, { color: 0xe8f8ff, life: 0.5, size: 0.45 });
      if (far < 2.2 && p.y > l.base.y - 1 && p.y < l.base.y + l.h * l.k && !pl.pound && !this.cur) { pl.lift = Math.max(pl.lift, 17); if (pl.grounded) { pl.vel.y = 9; pl.grounded = false; pl.standingOn = null; pl.airT = 0.13; sfx('splash'); } pl.launched = true; pl.airDodged = false; pl.airDodges = 0; pl.gustJumped = false; } }
    if (this.cork.visible) { const b = this.burstT || 0; if (this.stage === 0) { this.cork.position.set(this.cis.x + Math.sin(this.t * 31) * 0.02, this.cis.y + 0.9 + Math.max(0, Math.sin(this.t * 2.3) - 0.9) * 1.5, this.cis.z); if (Math.random() < dt * 5) spawn(v.copy(this.cis).setY(this.cis.y + 0.8), { x: (Math.random() - 0.5) * 5, y: 3 + Math.random() * 3, z: (Math.random() - 0.5) * 5 }, { color: 0xbfe8ff, life: 0.5, size: 0.35, gravity: 14 }); } /* it leaks, and it rattles */ else { const k = Math.min(1, b / 1.3); v.copy(p).setY(p.y + 2.6); this.cork.position.lerpVectors(this.cis, v, k * k); this.cork.position.y += Math.sin(k * Math.PI) * 16; this.cork.scale.setScalar(1 - k * 0.55); if (k === 1) { this.cork.visible = false; G.road.holding = true; } } this.cork.userData.rock.rotation.y += dt * (this.stage ? 9 : 0.15); }
    this.pool.position.y = this.cis.y + 0.42 + Math.sin(this.t * 1.4) * 0.03;
    if (this.stage === 1) { this.burstT += dt; if (this.burstT > 0.7 && !this.swept && !this.cur) { this.swept = true; if (p.distanceTo(this.cis) < CIS.R + 4) { p.copy(this.pt(this.down, 1)).y += 0.3; this.ride(this.down, 1, 0, 14); } } if (!this.cur && this.burstT > 1.5 && this.down.wet.head >= this.down.len) this.wake(); }
    if (this.stage === 2) { const h = G.heart2; LAKE.level = Math.min(LAKE.full, LAKE.level + dt * 2.6);
      if (this.w < 1) { this.w = Math.min(1, this.w + dt / 7); h.wave = WAVE * (1 - (1 - this.w) ** 2); for (const g of G.gloomlings) if (!g.dead && g.isle === 'mist' && !g.chief && (this.w === 1 || g.pos.distanceTo(h.pos) < h.wave)) g.die(G, true); }
      else if ((pl.grounded && !this.cur) || (this.w += dt) > 7) { this.stage = 3; this.landT = this.t; [G.glideMul, G.glideSpeedMul] = this.glide; pl.oneShot('Cheer', 1.6); sfx('fanfare'); G.onMistmereAwake(); } }
  }
}
function waterMat() {
  const m = new THREE.ShaderMaterial({ transparent: true, depthWrite: false, fog: true, side: THREE.DoubleSide, uniforms: THREE.UniformsUtils.merge([THREE.UniformsLib.fog, { uA: { value: 0 }, uB: { value: 0 }, uK: { value: 1 } }]),
    vertexShader: `varying vec2 vU;
      #include <fog_pars_vertex>
      void main(){ vU = uv; vec4 mvPosition = modelViewMatrix * vec4(position, 1.0); gl_Position = projectionMatrix * mvPosition;
      #include <fog_vertex>
      }`,
    fragmentShader: `uniform float uA, uB, uK, uTime; varying vec2 vU;
      #include <fog_pars_fragment>
      void main(){ if (vU.y < uA || vU.y > uB) discard;
        float s = vU.y - uTime * 16.0, x = vU.x; float w = sin(s * 0.9 + sin(x * 5.0 + s * 0.35) * 1.6) * 0.5 + 0.5, l = smoothstep(0.86, 0.98, w);
        float e = smoothstep(0.7, 1.0, abs(x)), f = smoothstep(5.0, 0.0, uB - vU.y);
        vec3 c = mix(vec3(0.08, 0.42, 0.68), vec3(0.24, 0.72, 0.92), w * 0.6); c += (l * 0.45 + e * 0.5 + f * 0.9) * vec3(0.85, 0.95, 1.0);
        gl_FragColor = vec4(c, (0.86 + f * 0.14) * uK);
        #include <tonemapping_fragment>
        #include <colorspace_fragment>
        #include <fog_fragment>
      }` });
  m.uniforms.uTime = U.uTime; return m;
}

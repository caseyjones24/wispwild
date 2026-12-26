// Things that live on the islands: wisps, motes, braziers, brambles, gloomlings, the heartstone, the keeper.
import * as THREE from 'three';
import { Person, looks, animations } from './cast.js';
import { makeStaff, Flame } from './hero.js';
import { P, PA, PW, groundAt, colliders, POND, HUSH_TIERS, CRESTS, ARENA_R, ROADS, islandScale, placeProp, levelAt, LEVEL_OF } from './world.js';
import { placeNew } from './levels.js';
import { patchLit, patchTree, shiny } from './shaders.js';
import { burst, spawn, glowSprite, GLOW, lightBeam } from './fx.js';
import { sfx } from './audio.js';

const v3 = new THREE.Vector3(), v3b = new THREE.Vector3();
export const WISP_COL = { ember: 0xff8a3c, gale: 0x7fe6ff, terra: 0xb6e36a, tide: 0x5a9cff };

// A tall faint shaft of light, so goals can be seen from across an island.
const beaconGeo = new THREE.CylinderGeometry(0.3, 0.5, 70, 8, 1, true); beaconGeo.translate(0, 35, 0);
export function beacon(color) { const m = new THREE.Mesh(beaconGeo, new THREE.MeshBasicMaterial({ color, transparent: true, opacity: 0.1, blending: THREE.AdditiveBlending, depthWrite: false, side: THREE.DoubleSide, fog: false })); m.renderOrder = 18; return m; }

// ---------- wisps ----------
// Each wisp is a small creature made of its own element: a flame, a curl of wind, a mossy stone, a drop of water.
// They are one unit tall or less, lit by their own shading (they glow in the grey world too), with sleepy, friendly eyes.
const wispGeo = {};
function wispShape(kind) {
  if (wispGeo[kind]) return wispGeo[kind];
  const lathe = (pts, n = 28) => new THREE.LatheGeometry(new THREE.SplineCurve(pts.map(([x, y]) => new THREE.Vector2(x, y))).getPoints(26).map((v) => new THREE.Vector2(Math.max(0.0005, v.x), v.y)), n);
  const bend = (g, f) => { const p = g.attributes.position; for (let i = 0; i < p.count; i++) { const [x, y, z] = f(p.getX(i), p.getY(i), p.getZ(i)); p.setXYZ(i, x, y, z); } g.computeVertexNormals(); return g; };
  let body, extra = null;
  if (kind === 'ember') body = bend(lathe([[0, -0.44], [0.24, -0.4], [0.4, -0.2], [0.41, 0.02], [0.3, 0.26], [0.15, 0.48], [0.05, 0.66], [0, 0.76]]), (x, y, z) => { const a = Math.atan2(z, x), t = Math.max(0, y - 0.05), k = 1 + 0.12 * Math.cos(a * 5) * Math.min(1, t * 3); return [x * k + t * t * 0.42, y, z * k - t * t * 0.12]; });
  else if (kind === 'gale') { body = bend(lathe([[0, -0.36], [0.25, -0.33], [0.4, -0.14], [0.4, 0.08], [0.27, 0.28], [0.1, 0.36], [0, 0.37]]), (x, y, z) => { const a = Math.atan2(z, x), k = 1 + 0.05 * Math.sin(a * 1 + y * 16); return [x * k, y, z * k]; });
    const pts = []; for (let i = 0; i <= 26; i++) { const t = i / 26, a = t * 7.4, r = 0.34 * (1 - t * 0.78); pts.push(new THREE.Vector3(Math.cos(a) * r + 0.02 - 0.24 * (1 - t), 0.36 + Math.sin(a) * r * 0.75 + 0.1, -0.05)); } extra = new THREE.TubeGeometry(new THREE.CatmullRomCurve3(pts), 48, 0.055, 8); }
  else if (kind === 'terra') { body = bend(new THREE.SphereGeometry(0.42, 32, 22), (x, y, z) => { const n = Math.sin(x * 7 + 1) * Math.sin(y * 6) * Math.sin(z * 7 + 2) * 0.05, k = 0.95 + n; return [x * k * 1.06, Math.max(-0.33, y * 0.92 * k), z * k]; });
    const leaf = (rz, l) => { const g = new THREE.SphereGeometry(1, 12, 8); g.scale(0.1 * l, 0.25 * l, 0.03); g.translate(0, 0.25 * l, 0); g.rotateZ(rz); g.translate(0, 0.46, 0); return g; }, st = new THREE.CylinderGeometry(0.02, 0.03, 0.2, 6).translate(0, 0.42, 0); extra = [leaf(0.75, 1), leaf(-0.65, 0.85), st]; }
  else body = bend(lathe([[0, -0.42], [0.26, -0.38], [0.42, -0.18], [0.4, 0.06], [0.24, 0.32], [0.1, 0.52], [0.02, 0.68], [0, 0.72]]), (x, y, z) => { const t = Math.max(0, y - 0.2); return [x - t * t * 0.5, y, z]; });
  return wispGeo[kind] = { body, extra: extra && (Array.isArray(extra) ? extra : [extra]) };
}
const wispMat = (hex, o = {}) => { const m = new THREE.ShaderMaterial({ transparent: true, side: THREE.FrontSide, uniforms: { c: { value: new THREE.Color(hex) }, d: { value: new THREE.Color(o.dark ?? hex) }, hot: { value: new THREE.Color(o.hot ?? 0xffffff) }, k: { value: o.k ?? 0.6 }, op: { value: 1 }, flash: { value: 0 }, t: { value: 0 }, wob: { value: o.wob ?? 0 } },
  vertexShader: 'uniform float t, wob; varying vec3 vN, vV; varying float vY; void main() { vec3 p = position; float h = max(0.0, p.y); p.x += sin(t * 7.0 + p.y * 7.0) * wob * h; p.z += cos(t * 5.6 + p.y * 6.0) * wob * h * 0.7; vY = position.y; vN = normalize(normalMatrix * normal); vec4 mv = modelViewMatrix * vec4(p, 1.0); vV = normalize(-mv.xyz); gl_Position = projectionMatrix * mv; }',
  fragmentShader: 'uniform vec3 c, d, hot; uniform float k, op, flash; varying vec3 vN, vV; varying float vY; void main() { vec3 n = normalize(vN); float up = n.y * 0.5 + 0.5, f = max(0.0, dot(n, vV)); vec3 col = mix(d, c, smoothstep(0.05, 0.85, up * 0.7 + f * 0.35)); col = mix(col, hot, k * smoothstep(0.35, 1.0, f) * smoothstep(0.35, -0.3, vY)); col += hot * pow(1.0 - f, 2.5) * 0.35; col += vec3(0.85) * pow(max(0.0, dot(n, normalize(vec3(-0.35, 0.75, 0.55)))), 26.0) * 0.45; col = mix(col, vec3(1.0), flash * 0.45); gl_FragColor = vec4(col, op); #include <tonemapping_fragment>\n#include <colorspace_fragment>\n }'.replace(' #include <tone', '\n#include <tone') }); return m; };
const WISP_SKIN = { ember: { dark: 0xe0401a, hot: 0xffe27a, k: 0.85, wob: 0.13 }, gale: { dark: 0x3f9ed0, hot: 0xeafcff, k: 0.55, wob: 0.03 }, terra: { dark: 0x5a6a48, hot: 0xd8e8b0, k: 0.3 }, tide: { dark: 0x2350c0, hot: 0xbfe6ff, k: 0.6, wob: 0.05 } }, WISP_SKIN2 = { terra: 0x9aa886 };
const eyeG = new THREE.SphereGeometry(1, 14, 10), eyeM = () => new THREE.MeshBasicMaterial({ color: 0x2a2030, transparent: true, fog: false }), glintM = () => new THREE.MeshBasicMaterial({ color: 0xffffff, transparent: true, fog: false }), blushM = (c) => new THREE.MeshBasicMaterial({ color: c, transparent: true, opacity: 0.5, fog: false, depthWrite: false });
const lookV = new THREE.Vector3();
export class Wisp {
  constructor(kind, pos, scene) {
    this.kind = kind; this.color = WISP_COL[kind]; this.friend = false; this.home = pos.clone(); this.t = Math.random() * 10; this.slot = 0; this.pulse = 0;
    this.obj = new THREE.Group(); this.obj.position.copy(pos);
    this.glow = glowSprite(this.color, 3.2, 0.75); this.obj.add(this.glow);
    this.build(kind); this.glow.renderOrder = 17;
    this.beam = lightBeam(this.color, 14, 0.8); this.beam.position.y = -1.6; this.obj.add(this.beam); // a column of its colour, so a wild wisp can be found from afar
    scene.add(this.obj); this.evo = false;
  }
  build(kind) {
    const S = wispShape(kind), sk = WISP_SKIN[kind], f = this.face = new THREE.Group(); this.obj.add(f); this.obj.userData.crisp = true; this.fades = [];
    const add = (g, m, o = 1) => { const x = new THREE.Mesh(g, m); f.add(x); x.renderOrder = 21; x.userData.crisp = true; this.fades.push([m, o]); return x; };
    this.skin = wispMat(WISP_SKIN2[kind] ?? this.color, sk); add(S.body, this.skin);
    if (S.extra) { this.trim = wispMat(kind === 'terra' ? 0x9ad84a : 0xc8f6ff, kind === 'terra' ? { dark: 0x4a8a2a, hot: 0xd8ff9a, k: 0.2, wob: 0.03 } : { dark: 0x6ac8ea, wob: 0.05 }); for (const g of S.extra) add(g, this.trim); }
    const em = eyeM(), gm = glintM(), bm = blushM(kind === 'tide' ? 0x9a8aff : kind === 'terra' ? 0xd89a7a : 0xff7a6a); this.eyes = [];
    for (const s of [-1, 1]) { const e = add(eyeG, em); e.position.set(s * 0.145, -0.06, 0.365); e.scale.set(0.055, 0.082, 0.03); e.rotation.y = s * 0.35; this.eyes.push(e); const g = add(eyeG, gm); g.position.set(s * 0.145 - 0.018, -0.03, 0.393); g.scale.set(0.02, 0.024, 0.01); g.renderOrder = 22; const b = add(eyeG, bm, 0.5); b.position.set(s * 0.245, -0.155, 0.318); b.scale.set(0.055, 0.032, 0.012); b.rotation.y = s * 0.65; }
    const mo = add(new THREE.TorusGeometry(0.045, 0.012, 6, 12, Math.PI), em); mo.position.set(0, -0.135, 0.392); mo.rotation.z = Math.PI;
  }
  // The little body: turned to look at `at`, blinking, leaning with the way it moves.
  pose(dt, size, op, at) {
    const f = this.face, p = this.obj.position, yaw = Math.atan2(at.x - p.x, at.z - p.z); let d = yaw - (this.yaw ??= yaw); d = Math.atan2(Math.sin(d), Math.cos(d)); this.yaw += d * Math.min(1, dt * 6);
    f.rotation.set(Math.sin(this.t * 1.7) * 0.06, this.yaw, Math.sin(this.t * 2.1 + this.slot) * 0.1); const sq = 1 + Math.sin(this.t * 3.1) * 0.035 + this.pulse * 0.12; f.scale.set(size / Math.sqrt(sq), size * sq, size / Math.sqrt(sq)); f.visible = op > 0.02;
    const bl = (this.t % 3.7) < 0.12 ? 0.12 : 0.88; for (const e of this.eyes) e.scale.y = 0.082 * bl;
    for (const [m, o] of this.fades) { if (m.uniforms) { m.uniforms.op.value = op * o; m.uniforms.t.value = this.t + this.slot * 3; m.uniforms.flash.value = Math.min(1, this.pulse); } else m.opacity = op * o; }
  }
  // The second form: a brighter glow and a halo ring that turns around the face.
  setEvolved(e) {
    if (e === this.evo) return; this.evo = e;
    if (e && !this.ring) {
      const mat = new THREE.MeshBasicMaterial({ color: this.color, transparent: true, opacity: 0.85, blending: THREE.AdditiveBlending, depthWrite: false, fog: false });
      this.ring = new THREE.Group(); this.ring.renderOrder = 22;
      const a = new THREE.Mesh(new THREE.TorusGeometry(0.62, 0.05, 6, 28), mat), b = new THREE.Mesh(new THREE.TorusGeometry(0.5, 0.035, 6, 24), mat); b.rotation.x = 1.2; this.ring.add(a, b); this.obj.add(this.ring);
      this.halo = glowSprite(0xffffff, 1.6, 0.35); this.obj.add(this.halo);
    }
    if (this.ring) { this.ring.visible = e; this.halo.visible = e; }
  }
  update(dt, G) {
    this.t += dt; this.pulse = Math.max(0, this.pulse - dt * 2);
    if (this.ring && this.evo) { this.ring.rotation.y += dt * 2.2; this.ring.rotation.z = Math.sin(this.t) * 0.4; }
    const p = this.obj.position;
    if (this.friend) {
      this.beam.visible = false;
      if (!this.obj.userData.global) { this.obj.userData.global = true; this.obj.traverse((x) => x.layers.set(0)); } // a companion goes everywhere with you, whatever isle it came from
      // companions sit in a small, dim crown above the player's head so they never cover the view; they flare when their spell is cast
      const pl = G.player, n = Math.max(1, G.friendCount ?? 1), a = G.time * 0.8 + this.slot * (6.283 / n), r = 0.75;
      v3.set(pl.pos.x + Math.cos(a) * r, pl.pos.y + 2.75 + Math.sin(this.t * 2.3) * 0.1, pl.pos.z + Math.sin(a) * r);
      p.lerp(v3, Math.min(1, dt * 9));
      const fade = Math.min(1, Math.max(0, ((G.camDist ?? 9) - 3) / 3));
      const fs = 0.42 * (1 + this.pulse * 0.5);
      // they look where you are heading, and glance back at you now and then
      const back = (this.t + this.slot * 2.3) % 9 < 1.8, fy = pl.yaw; if (back) lookV.copy(G.camPos ?? pl.pos); else lookV.set(p.x + Math.sin(fy) * 4, p.y, p.z + Math.cos(fy) * 4); this.pose(dt, fs * 1.12, fade, lookV);
      this.glow.scale.setScalar((this.evo ? 1.7 : 1.3) + this.pulse * 2.2); this.glow.material.opacity = (0.28 + this.pulse * 0.45) * fade;
      if (this.ring && this.evo) { this.ring.scale.setScalar(0.42 * (1 + this.pulse * 0.4)); this.ring.children[0].material.opacity = (0.45 + this.pulse * 0.3) * fade; this.halo.scale.setScalar(0.9); this.halo.material.opacity = 0.12 * fade; }
      if (Math.random() < dt * 2.5) spawn(p, { x: (Math.random() - 0.5) * 0.3, y: 0.3, z: (Math.random() - 0.5) * 0.3 }, { color: this.color, life: 0.5, size: 0.12 });
      return;
    }
    this.pose(dt, 1.15 * (1 + this.pulse * 0.4), 1, G.player ? G.player.pos : p); this.glow.scale.setScalar(3.2 + Math.sin(this.t * 3) * 0.3 + this.pulse * 3);
    p.y = this.home.y + Math.sin(this.t * 1.6) * 0.3;
    if (Math.random() < dt * 9) spawn(p, { x: (Math.random() - 0.5) * 0.6, y: 0.5 + Math.random() * 0.5, z: (Math.random() - 0.5) * 0.6 }, { color: this.color, life: 0.7, size: 0.2 });
  }
}

// ---------- motes (collectable light) ----------
const MOTE_CAP = 640;
export class Motes {
  constructor(scene) {
    this.pos = new Float32Array(MOTE_CAP * 3).fill(-9999); this.base = []; this.alive = new Uint8Array(MOTE_CAP); this.count = 0; this.vy = new Float32Array(MOTE_CAP); this.fixedCount = 0; this.lv = [];
    const geo = new THREE.BufferGeometry(); geo.setAttribute('position', new THREE.BufferAttribute(this.pos, 3));
    this.points = new THREE.Points(geo, new THREE.PointsMaterial({ map: GLOW.tex, color: 0xfff0a8, size: 1.15, transparent: true, blending: THREE.AdditiveBlending, depthWrite: false, fog: false, sizeAttenuation: true }));
    this.points.frustumCulled = false; this.points.userData.global = true; this.points.renderOrder = 19; scene.add(this.points);
  }
  add(p, fixed = true) { let i = this.count; if (i >= MOTE_CAP) { i = this.fixedCount + Math.floor(Math.random() * (MOTE_CAP - this.fixedCount)); } else this.count++; this.base[i] = p.clone(); this.lv[i] = levelAt(p.x, p.z, 40); this.alive[i] = 1; this.vy[i] = fixed ? 0 : 6; this.pos.set([p.x, p.y, p.z], i * 3); if (fixed) this.fixedCount = this.count; return i; }
  update(dt, G) {
    const pl = G.player.pos; let got = 0;
    for (let i = 0; i < this.count; i++) {
      if (!this.alive[i]) continue; const b = this.base[i];
      if (this.vy[i] !== 0) { this.vy[i] -= 20 * dt; b.y += this.vy[i] * dt; const gy = groundAt(b.x, b.z, b.y + 2) + 0.9; if (b.y < gy) { b.y = gy; this.vy[i] = 0; } }
      const dx = pl.x - b.x, dy = pl.y + 1 - b.y, dz = pl.z - b.z, d = Math.sqrt(dx * dx + dy * dy + dz * dz);
      if (d < 1.5) { this.alive[i] = 0; this.pos[i * 3 + 1] = -9999; got++; burst(b, { n: 6, color: 0xfff0a8, speed: 2.5, life: 0.4, size: 0.3 }); if (i < this.fixedCount) G.state.motesTaken[i] = 1; continue; }
      const mr = G.magnet ?? 4.6; if (d < mr) { const s = (1 - d / mr) * 22 * dt / d; b.x += dx * s; b.y += dy * s; b.z += dz * s; }
      const lv = this.lv[i]; if (lv && G.seen && !G.seen.has(lv)) { this.pos[i * 3 + 1] = -9999; continue; } // motes of other levels are not drawn
      this.pos[i * 3] = b.x; this.pos[i * 3 + 1] = b.y + Math.sin(G.time * 2.4 + i) * 0.18; this.pos[i * 3 + 2] = b.z;
    }
    this.points.geometry.attributes.position.needsUpdate = true;
    if (got) G.addMotes(got);
  }
  kill(i) { this.alive[i] = 0; this.pos[i * 3 + 1] = -9999; }
}

// ---------- braziers ----------
export class Brazier {
  constructor(id, pos, scene) {
    this.id = id; this.pos = pos.clone(); this.lit = false; this.t = 0; this.grow = 0;
    const g = new THREE.Group(); g.position.copy(pos);
    const stone = patchLit(new THREE.MeshLambertMaterial({ color: 0x8c8794 })), dark = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a4658 }));
    const add = (geo, mat, y) => { const m = new THREE.Mesh(geo, mat); m.position.y = y; m.castShadow = true; m.receiveShadow = true; g.add(m); return m; };
    add(new THREE.CylinderGeometry(1.1, 1.35, 0.5, 8), stone, 0.25); add(new THREE.CylinderGeometry(0.42, 0.62, 1.5, 8), stone, 1.2); add(new THREE.CylinderGeometry(1.05, 0.5, 0.6, 10), dark, 2.2);
    this.coal = add(new THREE.CylinderGeometry(0.9, 0.9, 0.12, 10), new THREE.MeshBasicMaterial({ color: 0x1d1b26 }), 2.5); this.coal.castShadow = false;
    this.flame = glowSprite(0xffa040, 0.01, 1); this.flame.position.y = 3.2; g.add(this.flame);
    this.halo = glowSprite(0xff7a2a, 0.01, 0.35); this.halo.position.y = 3; g.add(this.halo);
    this.beacon = beacon(0xbfc8e6); this.beacon.position.y = 3; g.add(this.beacon);
    scene.add(g); this.obj = g; this.top = pos.clone().setY(pos.y + 2.6);
    colliders.push({ x: pos.x, z: pos.z, r: 1.0, top: pos.y + 2.4 });
  }
  light(G, quiet = false) {
    if (this.lit) return; this.lit = true; this.coal.material.color.set(0xffc76a); this.beacon.material.color.set(0xffb050); this.beacon.material.opacity = 0.22;
    if (!quiet) { sfx('brazier'); burst(this.top, { n: 50, color: 0xffb060, speed: 8, life: 1.2, size: 0.5, up: 3 }); G.onBrazier(this); } else this.grow = 1;
  }
  kindle(G, q) { this.light(G, q); }
  snuff() { if (!this.lit) return; this.lit = false; this.grow = 0; this.coal.material.color.set(0x1d1b26); this.flame.scale.setScalar(0.01); this.halo.scale.setScalar(0.01); this.beacon.material.color.set(0xbfc8e6); this.beacon.material.opacity = 0.1; burst(this.top, { n: 20, color: 0x8a8a9a, speed: 3, life: 0.8, size: 0.5, up: 2 }); }
  update(dt, G) {
    if (!this.lit) return; this.t += dt; this.grow = Math.min(1, this.grow + dt * 0.45);
    const f = 1 + Math.sin(this.t * 13) * 0.12 + Math.sin(this.t * 7.3) * 0.1;
    this.flame.scale.set(2.6 * f, 3.6 * f, 1); this.halo.scale.setScalar(11 + Math.sin(this.t * 3) * 0.8);
    if (Math.random() < dt * 26) spawn(v3.set(this.top.x + (Math.random() - 0.5) * 0.9, this.top.y, this.top.z + (Math.random() - 0.5) * 0.9), { x: (Math.random() - 0.5) * 0.5, y: 2.2 + Math.random() * 2, z: (Math.random() - 0.5) * 0.5 }, { color: Math.random() < 0.5 ? 0xffa23c : 0xffe08a, life: 0.9, size: 0.45, drag: 0.6 });
  }
  get radius() { return this.lit ? 17 * (1 - Math.pow(1 - this.grow, 3)) : 0; }
}

// ---------- chimes (Galecrest's lamps: ring them with wind) ----------
export class Chime {
  constructor(id, pos, scene) {
    this.id = id; this.pos = pos.clone(); this.lit = false; this.t = 0; this.grow = 0;
    const g = new THREE.Group(); g.position.copy(pos); const wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a5f3c }));
    for (const sx of [-1.1, 1.1]) { const post = new THREE.Mesh(new THREE.CylinderGeometry(0.16, 0.2, 4.4, 6), wood); post.position.set(sx, 2.2, 0); post.castShadow = true; g.add(post); }
    const beam = new THREE.Mesh(new THREE.BoxGeometry(3, 0.28, 0.34), wood); beam.position.y = 4.3; beam.castShadow = true; g.add(beam);
    this.bellMat = shiny({ color: 0x8f7a4a, emissive: 0x000000, roughness: 0.4, metalness: 0.3, flatShading: true }); patchLit(this.bellMat);
    this.bell = new THREE.Group(); this.bell.position.y = 4.1; const body = new THREE.Mesh(new THREE.CylinderGeometry(0.45, 0.85, 1.3, 9), this.bellMat); body.position.y = -1.1; body.castShadow = true; this.bell.add(body);
    const clap = new THREE.Mesh(new THREE.SphereGeometry(0.2, 6, 5), this.bellMat); clap.position.y = -1.85; this.bell.add(clap); g.add(this.bell);
    this.halo = glowSprite(0xbff4ff, 0.01, 0.4); this.halo.position.y = 3; g.add(this.halo);
    this.beacon = beacon(0xbfc8e6); this.beacon.position.y = 4.6; g.add(this.beacon);
    scene.add(g); this.obj = g; this.top = pos.clone().setY(pos.y + 2.9);
  }
  // A gust of wind rings a chime.
  ring(G, quiet = false) {
    if (this.lit) return false; this.lit = true; this.bellMat.color.set(0xffd98a); this.bellMat.emissive.set(0x6a4a10); this.beacon.material.color.set(0xbff4ff); this.beacon.material.opacity = 0.22;
    if (!quiet) { sfx('chime'); burst(this.top, { n: 50, color: 0xdffaff, speed: 8, life: 1.2, size: 0.45, up: 2 }); G.onLamp(this); } else this.grow = 1;
    return true;
  }
  kindle(G, q) { return this.ring(G, q); }
  update(dt, G) {
    this.t += dt; this.bell.rotation.z = this.lit ? Math.sin(this.t * 3.2) * 0.32 : Math.sin(this.t * 0.8) * 0.04;
    if (!this.lit) return; this.grow = Math.min(1, this.grow + dt * 0.45); this.halo.scale.setScalar(9 + Math.sin(this.t * 3) * 0.8);
    if (Math.random() < dt * 5) spawn(v3.set(this.top.x + (Math.random() - 0.5), this.top.y, this.top.z + (Math.random() - 0.5)), { x: (Math.random() - 0.5) * 2, y: 1.5, z: (Math.random() - 0.5) * 2 }, { color: 0xdffaff, life: 1.4, size: 0.3, drag: 0.4 });
  }
  get radius() { return this.lit ? 17 * (1 - Math.pow(1 - this.grow, 3)) : 0; }
}

// An updraft: a column of rising air that carries you up while you are inside it.
export class Vent {
  constructor(pos, height, scene, always = true, hot = false) {
    this.pos = pos.clone(); this.h = height; this.always = always; this.timer = 0; this.on = always; this.hot = hot; // a hot vent: heat rising off Cinderglass
    const ring = new THREE.Mesh(new THREE.TorusGeometry(2.3, 0.35, 6, 14), patchLit(new THREE.MeshLambertMaterial({ color: hot ? 0x3a3440 : 0x8c8794 })));
    if (hot) { const core = new THREE.Mesh(new THREE.CircleGeometry(2, 14).rotateX(-Math.PI / 2), new THREE.MeshBasicMaterial({ color: new THREE.Color(1.6, 0.55, 0.18) })); core.position.copy(pos).y += 0.12; scene.add(core); } ring.rotation.x = Math.PI / 2; ring.position.copy(pos).y += 0.2; ring.receiveShadow = true; scene.add(ring);
  }
  update(dt, G) {
    if (!this.always) { this.timer = Math.max(0, this.timer - dt); this.on = this.timer > 0; }
    const p = this.pos, pl = G.player, near = Math.hypot(pl.pos.x - p.x, pl.pos.z - p.z) < 70;
    if (!this.on) { if (near && Math.random() < dt * 3) spawn(v3.set(p.x + (Math.random() - 0.5) * 3, p.y + 0.3, p.z + (Math.random() - 0.5) * 3), { x: 0, y: 0.8, z: 0 }, { color: 0x9aa4b8, life: 0.8, size: 0.2 }); return; }
    if (near) for (let k = 0; k < 2; k++) { const a = Math.random() * 6.283, r = Math.random() * 2.2; spawn(v3.set(p.x + Math.cos(a) * r, p.y + Math.random() * this.h, p.z + Math.sin(a) * r), { x: -Math.sin(a) * 1.5, y: 9 + Math.random() * 5, z: Math.cos(a) * 1.5 }, { color: this.hot ? (Math.random() < 0.5 ? 0xff9a4a : 0xffd08a) : 0xdffaff, life: 0.7, size: 0.32, drag: 0.3 }); }
    if (Math.hypot(pl.pos.x - p.x, pl.pos.z - p.z) < 2.9 && pl.pos.y > p.y - 1 && pl.pos.y < p.y + this.h) { pl.lift = Math.max(pl.lift, 14); if (pl.grounded) { pl.vel.y = 9; pl.grounded = false; pl.standingOn = null; } pl.launched = true; }
  }
}

// A lantern on Duskmoor: lit with fire, but it burns down again after half a minute.
export class Lantern {
  constructor(id, pos, scene) {
    this.id = id; this.minor = true; this.pos = pos.clone(); this.lit = false; this.life = 0; this.grow = 0; this.t = Math.random() * 9;
    const g = new THREE.Group(); g.position.copy(pos); const iron = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a4658 }));
    const post = new THREE.Mesh(new THREE.CylinderGeometry(0.12, 0.18, 2.6, 6), iron); post.position.y = 1.3; post.castShadow = true; g.add(post);
    this.glass = new THREE.Mesh(new THREE.BoxGeometry(0.6, 0.75, 0.6), new THREE.MeshBasicMaterial({ color: 0x1d1b26 })); this.glass.position.y = 2.9; g.add(this.glass);
    const cap = new THREE.Mesh(new THREE.ConeGeometry(0.55, 0.4, 4), iron); cap.position.y = 3.45; cap.rotation.y = Math.PI / 4; g.add(cap);
    this.halo = glowSprite(0xffb050, 0.01, 0.55); this.halo.position.y = 2.9; g.add(this.halo);
    scene.add(g); this.obj = g; this.top = pos.clone().setY(pos.y + 2.9); colliders.push({ x: pos.x, z: pos.z, r: 0.35, top: pos.y + 3.4 });
  }
  light(G, quiet = false) { const was = this.lit; this.lit = true; this.life = 34; this.glass.material.color.set(0xffd27a); if (!was && !quiet) { sfx('pop'); burst(this.top, { n: 16, color: 0xffb060, speed: 4, life: 0.6, size: 0.4 }); G.hintOnce('lantern', 'Lanterns burn down after a while. Light the next one before the dark closes in.', 8); } }
  kindle(G, q) { this.light(G, q); }
  snuff() { this.lit = false; this.grow = 0; this.glass.material.color.set(0x1d1b26); this.halo.scale.setScalar(0.01); }
  update(dt) {
    if (this.eternal && !this.lit) this.light(null, true);
    if (!this.lit) return; this.t += dt; this.life -= this.eternal ? 0 : dt; this.grow = Math.min(1, this.grow + dt * 1.2);
    const low = this.life < 7, f = low ? 0.55 + 0.45 * Math.abs(Math.sin(this.t * 9)) : 1; this.halo.scale.setScalar((6 + Math.sin(this.t * 4) * 0.4) * f); this.glass.material.color.setHex(low && f < 0.75 ? 0xb07a3a : 0xffd27a);
    if (this.life <= 0) this.snuff();
  }
  get radius() { return this.lit ? 10.5 * this.grow * (this.life < 4 ? 0.5 + this.life / 8 : 1) : 0; }
}

// A sparkling: a lost baby wisp hidden somewhere awkward. Touch it to take it home.
function sparkTexture() { const c = document.createElement('canvas'); c.width = c.height = 64; const x = c.getContext('2d'); const gr = x.createRadialGradient(32, 30, 2, 32, 32, 28); gr.addColorStop(0, '#fff'); gr.addColorStop(0.5, '#ffd0ea'); gr.addColorStop(1, 'rgba(255,200,230,0)'); x.fillStyle = gr; x.beginPath(); x.arc(32, 32, 29, 0, 7); x.fill(); x.fillStyle = '#3a2a40'; for (const ex of [24, 40]) { x.beginPath(); x.arc(ex, 31, 3.4, 0, 7); x.fill(); } const t = new THREE.CanvasTexture(c); t.colorSpace = THREE.SRGBColorSpace; return t; }
let sparkTex = null;
export class Sparkling {
  constructor(id, isle, pos, scene) {
    this.id = id; this.isle = isle; this.pos = pos.clone(); this.taken = false; this.t = Math.random() * 9; this.tw = Math.random() * 2;
    this.obj = new THREE.Group(); this.obj.position.copy(pos); this.obj.add(glowSprite(0xffb8e0, 2.2, 0.8));
    const face = new THREE.Sprite(new THREE.SpriteMaterial({ map: sparkTex || (sparkTex = sparkTexture()), transparent: true, depthWrite: false, fog: false })); face.scale.setScalar(0.5); face.renderOrder = 21; this.obj.add(face); scene.add(this.obj);
  }
  take() { this.taken = true; this.obj.visible = false; }
  update(dt, G) {
    if (this.taken) return; this.t += dt; const p = this.obj.position; p.y = this.pos.y + Math.sin(this.t * 2.1) * 0.25; p.x = this.pos.x + Math.sin(this.t * 0.9) * 0.3;
    const pl = G.player.pos, d = Math.hypot(pl.x - p.x, pl.y + 1 - p.y, pl.z - p.z);
    if (d < 1.9) { G.onSpark(this); return; }
    if (d < 22) { if (Math.random() < dt * 6) spawn(p, { x: (Math.random() - 0.5), y: 0.8, z: (Math.random() - 0.5) }, { color: 0xffc8e6, life: 0.8, size: 0.2 }); if ((this.tw -= dt) <= 0) { this.tw = 1.2 + d * 0.12; sfx('twinkle', 1 - d / 22); } } // it calls out softly when you are near
  }
}

// ---------- springs (Mistmere's braziers: wake them with water) ----------
export class Spring {
  constructor(id, pos, scene) {
    this.id = id; this.pos = pos.clone(); this.lit = false; this.t = 0; this.grow = 0;
    const g = new THREE.Group(); g.position.copy(pos);
    const stone = patchLit(new THREE.MeshLambertMaterial({ color: 0x8c8794 }));
    const rim = new THREE.Mesh(new THREE.TorusGeometry(1.5, 0.42, 7, 14), stone); rim.rotation.x = Math.PI / 2; rim.position.y = 0.4; rim.castShadow = true; rim.receiveShadow = true; g.add(rim);
    this.pool = new THREE.Mesh(new THREE.CylinderGeometry(1.45, 1.45, 0.3, 14), new THREE.MeshBasicMaterial({ color: 0x23222e })); this.pool.position.y = 0.3; g.add(this.pool);
    const spout = new THREE.Mesh(new THREE.CylinderGeometry(0.28, 0.42, 1.5, 7), stone); spout.position.y = 0.9; spout.castShadow = true; g.add(spout);
    this.halo = glowSprite(0x5a9cff, 0.01, 0.4); this.halo.position.y = 2; g.add(this.halo);
    this.beacon = beacon(0xbfc8e6); this.beacon.position.y = 2; g.add(this.beacon);
    scene.add(g); this.obj = g; this.top = pos.clone().setY(pos.y + 1.2);
    colliders.push({ x: pos.x, z: pos.z, r: 1.7, top: pos.y + 0.9 });
  }
  // Water wakes a spring, unless thorns still choke it.
  wake(G, quiet = false) {
    if (this.lit) return false;
    if (!quiet && G.brambles.some((b) => b.state !== 2 && Math.hypot(b.pos.x - this.pos.x, b.pos.z - this.pos.z) < 3.4)) { G.hintOnce('choked', 'Thorns are choking this spring. Burn them first, then bring water.'); burst(this.top, { n: 10, color: 0x8fb8ff, speed: 3, life: 0.5, size: 0.35 }); return false; }
    this.lit = true; this.pool.material.color.set(0x7fd0ff); this.beacon.material.color.set(0x6ab8ff); this.beacon.material.opacity = 0.22;
    if (!quiet) { sfx('brazier'); burst(this.top, { n: 60, color: 0x8fd0ff, speed: 9, life: 1.2, size: 0.5, up: 5, gravity: 14 }); G.onSpring(this); } else this.grow = 1;
    return true;
  }
  kindle(G, q) { return this.wake(G, q); }
  snuff() { if (!this.lit) return; this.lit = false; this.grow = 0; this.pool.material.color.set(0x23222e); this.halo.scale.setScalar(0.01); this.beacon.material.color.set(0xbfc8e6); this.beacon.material.opacity = 0.1; burst(this.top, { n: 20, color: 0x8a8a9a, speed: 3, life: 0.8, size: 0.5, up: 2 }); }
  update(dt, G) {
    if (!this.lit) return; this.t += dt; this.grow = Math.min(1, this.grow + dt * 0.45);
    this.halo.scale.setScalar(9 + Math.sin(this.t * 3) * 0.8);
    for (let k = 0; k < 2; k++) if (Math.random() < dt * 40) spawn(v3.set(this.top.x, this.top.y + 0.4, this.top.z), { x: (Math.random() - 0.5) * 2.6, y: 6 + Math.random() * 2.5, z: (Math.random() - 0.5) * 2.6 }, { color: Math.random() < 0.5 ? 0x8fd0ff : 0xe8f8ff, life: 0.95, size: 0.4, drag: 0.3, gravity: 15 });
  }
  get radius() { return this.lit ? 17 * (1 - Math.pow(1 - this.grow, 3)) : 0; }
}

// ---------- seed pods: water them and they become bouncy leaf pads ----------
export class SeedPod {
  constructor(pos, height, scene, bounce = 17) { // bounce 17 throws you about 4.7 up; the big pads on Hushpeak use 24 (about 9.3)
    this.bounce = bounce; this.big = bounce > 20; this.pos = pos.clone(); this.h = height; this.grown = false; this.t = 0; this.scene = scene; this.plat = null;
    this.bulb = new THREE.Mesh(new THREE.SphereGeometry(0.55, 8, 6), patchLit(new THREE.MeshLambertMaterial({ color: 0x7a5a3a, flatShading: true }))); this.bulb.scale.set(1, 1.3, 1).multiplyScalar(this.big ? 1.5 : 1); this.bulb.position.copy(pos).y += 0.5; this.bulb.castShadow = true; scene.add(this.bulb);
    this.tip = new THREE.Mesh(new THREE.ConeGeometry(0.22, 0.6, 5), patchLit(new THREE.MeshLambertMaterial({ color: 0x6fbf5a }))); this.tip.position.copy(pos).y += 1.4; scene.add(this.tip);
  }
  grow(G) {
    if (this.grown) return false; this.grown = true; this.bulb.visible = false; this.tip.visible = false; sfx('windmill');
    const stalkG = new THREE.CylinderGeometry(0.22, 0.34, 1, 6); stalkG.translate(0, 0.5, 0);
    this.stalk = new THREE.Mesh(stalkG, patchLit(new THREE.MeshLambertMaterial({ color: 0x4f9a4a }))); this.stalk.position.copy(this.pos); this.stalk.castShadow = true; this.scene.add(this.stalk);
    this.pad = new THREE.Group(); const leaf = new THREE.Mesh(new THREE.CylinderGeometry(1.75, 1.3, 0.32, 9), patchLit(new THREE.MeshLambertMaterial({ color: 0x7ed957, flatShading: true }))); leaf.position.y = -0.16; leaf.castShadow = true; leaf.receiveShadow = true; this.pad.add(leaf); if (this.big) { leaf.material.color.set(0x57d9b0); leaf.scale.set(1.25, 1, 1.25); }
    const dot = new THREE.Mesh(new THREE.CylinderGeometry(0.7, 0.7, 0.06, 9), patchLit(new THREE.MeshLambertMaterial({ color: 0xff9ec4 }))); dot.position.y = 0.02; this.pad.add(dot); this.scene.add(this.pad);
    this.plat = { x: this.pos.x, z: this.pos.z, r: this.big ? 2.2 : 1.75, top: this.pos.y, bottom: this.pos.y - 0.4, solid: true, bounce: this.bounce, bounceT: 0 }; G.platforms.push(this.plat);
    burst(this.pos, { n: 24, color: 0x9be87a, speed: 5, life: 0.7, size: 0.4, up: 3 });
    return true;
  }
  update(dt, G) {
    if (!this.grown) { this.t += dt; this.tip.rotation.z = Math.sin(this.t * 2) * 0.2; return; }
    this.t = Math.min(1, this.t + dt * 2.2); const e = 1 - Math.pow(1 - Math.min(1, this.t), 3), p = this.plat;
    p.top = this.pos.y + this.h * e; p.bottom = p.top - 0.4; p.bounceT = Math.max(0, p.bounceT - dt);
    this.stalk.scale.y = Math.max(0.01, this.h * e - 0.2); const sq = 1 - Math.sin(p.bounceT / 0.35 * Math.PI) * 0.35;
    this.pad.position.set(this.pos.x, p.top - (1 - sq) * 0.5, this.pos.z); this.pad.scale.set(1 + (1 - sq) * 0.4, sq, 1 + (1 - sq) * 0.4);
  }
}

// ---------- brambles (burn them) ----------
export class Bramble {
  constructor(pos, scene, rand, group = 0) {
    this.group = group; this.pos = pos.clone(); this.state = 0; this.t = 0; this.col = { x: pos.x, z: pos.z, r: 1.35, top: pos.y + 3.2 }; colliders.push(this.col);
    const g = new THREE.Group(); g.position.copy(pos);
    const mat = patchLit(new THREE.MeshLambertMaterial({ color: 0x4b2f4f, flatShading: true })), thorn = patchLit(new THREE.MeshLambertMaterial({ color: 0x2c1f38, flatShading: true }));
    for (let i = 0; i < 5; i++) { const m = new THREE.Mesh(new THREE.IcosahedronGeometry(0.75 + rand() * 0.5, 0), mat); m.position.set((rand() - 0.5) * 1.5, 0.5 + rand() * 1.9, (rand() - 0.5) * 1.5); m.scale.y = 0.8 + rand() * 0.6; m.castShadow = true; g.add(m); }
    for (let i = 0; i < 9; i++) { const m = new THREE.Mesh(new THREE.ConeGeometry(0.16, 1.2, 4), thorn); m.position.set((rand() - 0.5) * 2, 0.6 + rand() * 2.2, (rand() - 0.5) * 2); m.rotation.set(rand() * 3, rand() * 3, rand() * 3); g.add(m); }
    scene.add(g); this.obj = g;
  }
  ignite() { if (this.state === 0) { this.state = 1; this.t = 0; sfx('burn'); } }
  douse() { if (this.state === 1 && this.t < 1.2) { this.state = 0; this.obj.scale.setScalar(1); return true; } return false; } // water saves a burning bramble
  update(dt, G) {
    if (this.state !== 1) return; this.t += dt;
    for (let k = 0; k < 3; k++) spawn(v3.set(this.pos.x + (Math.random() - 0.5) * 2, this.pos.y + Math.random() * 2.5, this.pos.z + (Math.random() - 0.5) * 2), { x: 0, y: 3 + Math.random() * 3, z: 0 }, { color: Math.random() < 0.6 ? 0xff7a2a : 0xffd060, life: 0.8, size: 0.6, drag: 0.5 });
    const pl = G.player; if (Math.hypot(pl.pos.x - this.pos.x, pl.pos.z - this.pos.z) < 2.2 && pl.pos.y > this.pos.y + 1 && pl.pos.y < this.pos.y + 9) pl.lift = Math.max(pl.lift, 10); // hot air rises
    if (this.t > 0.45) for (const b of G.brambles) if (b.state === 0 && b.pos.distanceTo(this.pos) < 3.6) b.ignite(); // fire spreads
    this.obj.scale.setScalar(Math.max(0.01, 1 - Math.max(0, this.t - 0.6) / 1.1));
    if (this.t > 1.7) { this.state = 2; this.obj.visible = false; const i = colliders.indexOf(this.col); if (i >= 0) colliders.splice(i, 1); burst(this.pos, { n: 20, color: 0x8a8a8a, speed: 3, life: 0.8, size: 0.5, up: 2 }); }
  }
}

// ---------- gloomlings ----------
// Shared by every spell: .pos .vel .air .dead .soak .hitT .isle and damage()/die()/freeze(). Variants below override the parts that differ.
// Gloom is soot with a will: a soft dark body with smoke curling off its head, edged in violet light, and sulky glowing eyes.
export function gloomMat(o = {}) {
  const m = new THREE.MeshLambertMaterial({ color: 0x241b36, emissive: 0x180f2e, ...o }), rim = new THREE.Color(o.rim ?? 0x8f6cff); delete m.rim;
  m.onBeforeCompile = (sh) => { sh.uniforms.uRim = { value: rim }; sh.fragmentShader = sh.fragmentShader.replace('#include <common>', '#include <common>\nuniform vec3 uRim;').replace('#include <opaque_fragment>', 'float rimF = 1.0 - clamp(dot(normalize(vNormal) * (gl_FrontFacing ? 1.0 : -1.0), normalize(vViewPosition)), 0.0, 1.0); outgoingLight += uRim * (pow(rimF, 2.6) * 0.75 + pow(rimF, 9.0) * 0.6);\n#include <opaque_fragment>'); }; m.customProgramCacheKey = () => 'gloom'; return m;
}
// A ball of radius r pulled up into tufts: [angle, lean out, length, width]
export function sootGeo(r, tufts, flat = 0.82) {
  const g = new THREE.SphereGeometry(r, 40, 28), p = g.attributes.position, v = new THREE.Vector3(), d = new THREE.Vector3(), o = new THREE.Vector3();
  for (let i = 0; i < p.count; i++) { v.fromBufferAttribute(p, i); const n = o.copy(v).divideScalar(r), y0 = v.y; if (v.y < 0) v.y *= flat; const bump = Math.sin(n.x * 5 + 1) * Math.sin(n.z * 5 + 2) * 0.03 * r; v.addScaledVector(n, bump);
    for (const [a, out, len, w] of tufts) { d.set(Math.cos(a) * Math.sin(out), Math.cos(out), Math.sin(a) * Math.sin(out)); const k = Math.max(0, 1 - Math.acos(Math.max(-1, Math.min(1, n.dot(d)))) / w), h = k * k * (3 - 2 * k) * k * len; v.addScaledVector(d, h); v.z -= h * h * 0.55 / r; v.x += Math.sin(a) * h * h * 0.25 / r; } p.setXYZ(i, v.x, v.y, v.z); }
  g.computeVertexNormals(); // close the seam the sphere's own edge leaves
  const n = g.attributes.normal; for (let y = 0; y <= 28; y++) { const a = y * 41, b = a + 40; v.fromBufferAttribute(n, a).add(d.fromBufferAttribute(n, b)).normalize(); n.setXYZ(a, v.x, v.y, v.z); n.setXYZ(b, v.x, v.y, v.z); } return g;
}
// An eye with a heavy lid, so it looks sulky rather than startled. `s` is the side, for the slant.
export function sulkEye(r, s, lid = 0.25, slant = 0.45) { const g = new THREE.SphereGeometry(r, 18, 14), p = g.attributes.position; for (let i = 0; i < p.count; i++) { const x = p.getX(i), top = r * lid + x * s * slant; let y = p.getY(i) * 1.15; if (y > top) y = top; p.setXYZ(i, x, y, p.getZ(i) * 0.45); } g.computeVertexNormals(); return g; }
const gloomGeo = sootGeo(0.8, [[1.2, 0.18, 0.62, 0.62], [3.6, 0.62, 0.42, 0.5], [5.6, 0.6, 0.46, 0.5], [2.4, 0.95, 0.26, 0.42]]), eyeGeo = new THREE.SphereGeometry(0.13, 12, 9), sulkL = sulkEye(0.17, -1), sulkR = sulkEye(0.17, 1), footGeo = new THREE.SphereGeometry(0.2, 14, 9).scale(1, 0.6, 1.35), iceGeo = new THREE.IcosahedronGeometry(1.25, 0);
let ice0 = null; const iceMat = () => ice0 ??= shiny({ color: 0xd4f1ff, emissive: 0x3f78b0, emissiveIntensity: 0.6, roughness: 0.15, transparent: true, opacity: 0.6, flatShading: true });
export class Gloomling {
  constructor(pos, scene, isle = 'main') {
    this.isle = isle; this.soak = 0; this.stun = 0; this.frozen = 0; this.speed = 4.6; this.home = pos.clone(); this.pos = pos.clone(); this.vel = new THREE.Vector3(); this.hp = 2; this.dead = false; this.t = Math.random() * 9; this.air = false; this.hitT = 0; this.wander = Math.random() * 6.28;
    this.fighter = isle === 'main' && new.target === Gloomling; this.mode = 'roam'; this.mt = 0; this.atkCd = 0; this.open = 0; this.side = Math.random() < 0.5 ? -1 : 1; this.lunge = new THREE.Vector3(); // Emberfall's gloomlings fight properly: see fight()
    const g = new THREE.Group(); this.obj = g; this.build(g);
    this.ice = new THREE.Mesh(iceGeo, iceMat()); this.ice.position.y = 0.8; this.ice.visible = false; g.add(this.ice);
    g.userData.level = LEVEL_OF(isle); // its root sits at the origin until it first moves, so say where it lives
    scene.add(g); placeNew(g);
  }
  build(g) {
    this.body = new THREE.Mesh(gloomGeo, gloomMat()); this.body.castShadow = true; this.body.position.y = 0.75; g.add(this.body);
    const em = this.eyeM = new THREE.MeshBasicMaterial({ color: 0xf0e8ff }); for (const s of [-1, 1]) { const e = new THREE.Mesh(s < 0 ? sulkL : sulkR, em); e.position.set(s * 0.29, 0.9, 0.7); e.rotation.y = s * 0.38; g.add(e); const f = new THREE.Mesh(footGeo, this.body.material); f.position.set(s * 0.34, 0.1, 0.22); g.add(f); }
    const aura = new THREE.Sprite(new THREE.SpriteMaterial({ map: GLOW.tex, color: 0x000000, transparent: true, opacity: 0.55, depthWrite: false })); aura.scale.setScalar(4.2); aura.position.y = 0.7; g.add(aura);
  }
  blocks() { return false; } // armoured variants turn some hits away
  // Returns true if the hit hurt. `heavy` hits (the meteor) break armour.
  damage(n, from, G, knock = 9, heavy = false) {
    if (this.dead) return false;
    if (this.frozen > 0) { this.shatter(G); return true; }
    if (this.blocks(heavy)) { this.hitT = 0.12; sfx('clang'); burst(v3.set(this.pos.x, this.pos.y + 1.2, this.pos.z), { n: 8, color: 0xdfe6ff, speed: 5, life: 0.3, size: 0.3 }); G.hintOnce('shell', 'Its shell turns your spells away. Throw it into the air to flip it: stone, wind or steam.', 9); return false; }
    if (this.soak > 0) n += 1; // soaked foes are brittle
    const caught = this.fighter && this.open > 0; if (caught) { n += 1; this.reward = 5; } // on its back: one spark finishes it, and it drops more
    if (this.fighter) { G.hitStop(this.hp - n <= 0 ? 0.09 : 0.05); G.shake(caught ? 0.22 : 0.1); if (this.mode !== 'down') { this.mode = 'stalk'; this.atkCd = Math.max(this.atkCd, 0.7); } this.letGo(G); } // a hit breaks its crouch
    this.hp -= n; this.hitT = 0.25; sfx('hit');
    const dx = this.pos.x - from.x, dz = this.pos.z - from.z, d = Math.hypot(dx, dz) || 1; this.vel.set(dx / d * knock, 6, dz / d * knock); this.air = true;
    burst(v3.set(this.pos.x, this.pos.y + 0.8, this.pos.z), { n: 10, color: 0xb9a2ff, speed: 4, life: 0.4, size: 0.4 });
    if (this.hp <= 0) this.die(G, true);
    return true;
  }
  // Wind on a soaked foe freezes it solid. Any hit then shatters it.
  freeze(G) { if (this.dead) return; this.frozen = 6; this.stun = 6; this.soak = 0; this.ice.visible = true; this.air = true; this.vel.set(0, 0, 0); sfx('ice'); burst(v3.set(this.pos.x, this.pos.y + 0.8, this.pos.z), { n: 20, color: 0xdff6ff, speed: 4, life: 0.6, size: 0.4 }); G.hintOnce('frozen', 'Wind froze the soaked gloomling. One more hit of anything will shatter it.', 7); }
  shatter(G) { burst(v3.set(this.pos.x, this.pos.y + 0.8, this.pos.z), { n: 40, color: 0xdff6ff, speed: 9, life: 0.8, size: 0.5 }); sfx('ice'); this.frozen = 0; this.die(G, true); }
  die(G, drop) {
    if (this.dead) return; this.dead = true; this.obj.visible = false; this.letGo(G); sfx('pop');
    v3.set(this.pos.x, this.pos.y + 0.8, this.pos.z); burst(v3, { n: 26, color: 0x6a4fb0, speed: 6, life: 0.7, size: 0.6 }); burst(v3, { n: 12, color: 0xfff0a8, speed: 3, life: 0.9, size: 0.35, up: 2 });
    const n = this.reward ?? 3; if (drop) for (let i = 0; i < n; i++) G.motes.add(v3b.set(this.pos.x + (Math.random() - 0.5) * 1.6, this.pos.y + 1.2, this.pos.z + (Math.random() - 0.5) * 1.6), false); else G.addMotes(n);
  }
  timers(dt) { this.t += dt; this.hitT -= dt; this.soak = Math.max(0, this.soak - dt); this.stun = Math.max(0, this.stun - dt); if (this.frozen > 0 && (this.frozen -= dt) <= 0) { this.ice.visible = false; } }
  // Falling and being thrown. Returns true while airborne.
  fall(dt, G) {
    const p = this.pos, gy = groundAt(p.x, p.z, p.y + 1.5);
    if (this.air) { this.vel.y -= 30 * dt; p.addScaledVector(this.vel, dt); if (p.y <= gy && this.vel.y < 0) { p.y = gy; this.air = false; this.landed(); this.vel.set(0, 0, 0); } if (p.y < -25) this.die(G, false); return true; }
    if (gy === -Infinity) { this.air = true; return true; }
    return false;
  }
  landed() {}
  // ---- how Emberfall's gloomlings fight: spot you, circle, crouch and glow, lunge. They take turns (G.gloomTurn).
  // A dodge as the lunge arrives sends it tumbling onto its back, open to one finishing spark; so does lunging into a tree,
  // a rock or a stone pillar you raised. A lunge off the edge of the island is its own reward.
  letGo(G) { if (G.gloomTurn === this) { G.gloomTurn = null; G.gloomRest = 0.9; } }
  notice(G) { // it hops, and any friend close by looks up too
    this.mode = 'stalk'; this.atkCd = 0.5 + Math.random() * 0.6; this.hopT = 0.35; sfx('growl', 0.5);
    for (const g of G.gloomlings) if (g !== this && g.fighter && !g.dead && g.mode === 'roam' && Math.hypot(g.pos.x - this.pos.x, g.pos.z - this.pos.z) < 13) { g.mode = 'stalk'; g.atkCd = 1 + Math.random(); g.hopT = 0.35; }
  }
  tumble(G, perfect) {
    this.letGo(G); this.mode = 'down'; this.open = perfect ? 2.6 : 2; this.lunge.multiplyScalar(0.35); sfx(perfect ? 'slip' : 'thud'); G.shake(0.15);
    burst(v3.set(this.pos.x, this.pos.y + 0.6, this.pos.z), { n: 16, color: 0xffd98a, speed: 5, life: 0.45, size: 0.35, flat: true }); if (perfect) { G.slowMo(0.3); G.onNearDodge?.(); }
  }
  step(dx, dz, dt, G, sp) { // one step over the ground, never off the edge or into light
    const p = this.pos, nx = p.x + dx * sp * dt, nz = p.z + dz * sp * dt;
    if (groundAt(nx, nz, p.y + 1.5) > -1e8 && !G.inLight(nx, nz, 0) && !(this.avoid && this.avoid(nx, nz))) { p.x = nx; p.z = nz; p.y = groundAt(nx, nz, p.y + 1.5); return true; } return false;
  }
  bonk(G) { // has the lunge met something solid?
    const p = this.pos; for (const c of colliders) if (!c.camOnly && p.y + 0.4 < c.top && p.y + 1.4 > (c.bottom ?? -1e9) && (p.x - c.x) ** 2 + (p.z - c.z) ** 2 < (c.r + 0.55) ** 2) return true;
    for (const c of G.platforms) if (c.base !== undefined && p.y + 0.4 < c.top && p.y + 1 > c.base && (p.x - c.x) ** 2 + (p.z - c.z) ** 2 < (c.r + 0.55) ** 2) return true; return false;
  }
  fight(dt, G) { // returns true while it is busy with you; otherwise it wanders as it always did
    if (this.errand && this.stun <= 0 && this.mode !== 'lunge' && this.mode !== 'down' && this.mode !== 'tell') { const q = this.errand, ex = q.pos.x - this.pos.x, ez = q.pos.z - this.pos.z, e = Math.hypot(ex, ez) || 1; this.atkCd = Math.max(this.atkCd, 0.5); this.obj.rotation.y = Math.atan2(ex, ez); if (e > q.r + 1.1) this.step(ex / e, ez / e, dt, G, 6.5); return true; } // the hot-air playground: off to stamp out a fire (airplay.js)
    const p = this.pos, pl = G.player, dk = G.decoy && G.decoy.t > 0 && Math.hypot(G.decoy.pos.x - p.x, G.decoy.pos.z - p.z) < 16 ? G.decoy.pos : null, tq = dk || pl.pos;
    const dx = tq.x - p.x, dz = tq.z - p.z, d = Math.hypot(dx, dz) || 0.001, slow = this.soak > 0 ? 0.45 : 1; this.atkCd -= dt; this.mt -= dt;
    if (this.mode === 'down') { this.open -= dt; if (this.stun <= 0) this.step(this.lunge.x, this.lunge.z, dt, G, 1); this.lunge.multiplyScalar(Math.max(0, 1 - 5 * dt)); if (this.open <= 0) { this.open = 0; this.mode = 'stalk'; this.atkCd = 0.8; this.hopT = 0.35; } return true; }
    if (this.stun > 0) { this.letGo(G); if (this.mode !== 'roam') this.mode = 'stalk'; return true; }
    if (this.mode === 'lunge') {
      p.x += this.lunge.x * dt; p.z += this.lunge.z * dt; const gy = groundAt(p.x, p.z, p.y + 1.5);
      if (gy < -1e8 || gy < p.y - 2.5) { this.letGo(G); this.mode = 'roam'; this.air = true; this.vel.set(this.lunge.x, 3, this.lunge.z); return true; } // off the edge it goes
      p.y = gy; if (this.bonk(G)) { p.x -= this.lunge.x * dt; p.z -= this.lunge.z * dt; this.tumble(G, false); return true; }
      if (Math.random() < dt * 40) spawn(v3.set(p.x, p.y + 0.5, p.z), { x: 0, y: 1, z: 0 }, { color: 0xff9a4a, life: 0.35, size: 0.4 });
      if (!G.peace && Math.abs(pl.pos.y - p.y) < 1.7) { const e = Math.hypot(pl.pos.x - p.x, pl.pos.z - p.z);
        if (pl.dodgeT > 0 && e < 3.9) this.beaten = true; // you moved as it came: it flies past, then trips
        if (this.beaten && e > (this.lastE ?? 99)) { this.tumble(G, true); return true; } this.lastE = e;
        if (!dk && !this.beaten && e < 1.45 && pl.iframes <= 0) { pl.hurt(p, G); this.mt = 0; } }
      if (this.mt <= 0) { if (this.beaten) { this.tumble(G, true); return true; } this.letGo(G); this.mode = 'rest'; this.mt = 0.7; } return true;
    }
    const sees = !G.peace && !pl.frozen && Math.abs(tq.y - p.y) < 6 && !G.inLight(tq.x, tq.z, 1.5) && !(G.masked && !dk), light = G.lightPushAt(p.x, p.z);
    if (light || !sees || d > 20) { this.letGo(G); this.mode = 'roam'; return false; }
    if (this.mode === 'roam') { if (d > 16) return false; this.notice(G); }
    const ux = dx / d, uz = dz / d, face = Math.atan2(ux, uz);
    if (this.mode === 'tell') { // crouched and glowing; it stops following you just before it goes, so there is a moment to read
      if (this.mt > 0.14) { this.obj.rotation.y = face; this.lunge.set(ux, 0, uz); } if (Math.random() < dt * 26) spawn(v3.set(p.x + (Math.random() - 0.5) * 1.4, p.y + 0.2, p.z + (Math.random() - 0.5) * 1.4), { x: 0, y: 2.4, z: 0 }, { color: 0xffa04a, life: 0.4, size: 0.3 });
      if (this.mt <= 0) { this.mode = 'lunge'; this.mt = 0.5; this.beaten = false; this.lastE = 99; this.lunge.setLength(16.5 * slow); sfx('dodge'); } return true;
    }
    if (this.mode === 'rest') { if (this.mt <= 0) { this.mode = 'stalk'; this.atkCd = 1.1 + Math.random() * 0.8; } return true; }
    // stalking: close in, then circle just out of reach until its turn comes
    this.obj.rotation.y = face; const want = 4.8, near = d < want - 0.8 ? -1 : d > want + 1.2 ? 1 : 0, round = near > 0 && d > 8 ? 0.25 : 0.8; let mx = ux * near - uz * this.side * round, mz = uz * near + ux * this.side * round;
    for (const g of G.gloomlings) if (g !== this && !g.dead && g.fighter) { const ex = p.x - g.pos.x, ez = p.z - g.pos.z, e = Math.hypot(ex, ez); if (e < 2.6 && e > 0.01) { mx += ex / e * 0.9; mz += ez / e * 0.9; } } // they spread out round you
    const ml = Math.hypot(mx, mz) || 1; if (!this.step(mx / ml, mz / ml, dt, G, (d > 8 ? 6 : 3.6) * slow)) this.side *= -1;
    if (this.atkCd <= 0 && d < 6.8 && !G.gloomTurn && !(G.gloomRest > 0) && Math.abs(tq.y - p.y) < 1.7) { G.gloomTurn = this; this.mode = 'tell'; this.mt = 0.62; this.lunge.set(ux, 0, uz); sfx('growl'); }
    return true;
  }
  update(dt, G) {
    if (this.dead) return; this.timers(dt); const p = this.pos, pl = G.player;
    if (this.fighter && this.air) { this.letGo(G); if (this.mode === 'tell' || this.mode === 'lunge') this.mode = 'stalk'; }
    if (this.fighter && !this.air && groundAt(p.x, p.z, p.y + 1.5) > -1e8 && this.fight(dt, G)) { this.pose(dt); return; }
    if (!this.fall(dt, G)) {
      const dk = G.decoy && G.decoy.t > 0 && Math.hypot(G.decoy.pos.x - p.x, G.decoy.pos.z - p.z) < 16 ? G.decoy.pos : null, tq = dk || pl.pos; /* the Daub Charm's clay double draws them */
      const dx = tq.x - p.x, dz = tq.z - p.z, d = Math.hypot(dx, dz); let mx = 0, mz = 0, sp = 0;
      const lightPush = this.fearless ? null : G.lightPushAt(p.x, p.z);
      if (this.stun > 0) sp = 0;
      else if (lightPush) { mx = lightPush.x; mz = lightPush.z; sp = 5; }                                  // light drives them out
      else if (!G.peace && d < 16 && Math.abs(tq.y - p.y) < 6 && (this.fearless || !G.inLight(tq.x, tq.z, 1.5)) && !(G.masked && !dk)) { mx = dx / d; mz = dz / d; sp = this.speed; }
      else { this.wander += (Math.random() - 0.5) * dt * 3; const hx = this.home.x - p.x, hz = this.home.z - p.z, hd = Math.hypot(hx, hz); if (hd > 6) { mx = hx / hd; mz = hz / hd; } else { mx = Math.cos(this.wander); mz = Math.sin(this.wander); } sp = 1.3; }
      if (this.soak > 0) { sp *= 0.4; if (Math.random() < dt * 8) spawn(v3.set(p.x, p.y + 1.2, p.z), { x: 0, y: -1, z: 0 }, { color: 0x8fd0ff, life: 0.5, size: 0.25, gravity: 8 }); } // soaked gloomlings are slow
      const nx = p.x + mx * sp * dt, nz = p.z + mz * sp * dt;
      if (groundAt(nx, nz, p.y + 1.5) > -1e8 && !(sp < 5 && !this.fearless && G.inLight(nx, nz, 0)) && !(this.avoid && this.avoid(nx, nz))) { p.x = nx; p.z = nz; } // never walk off the edge or into light
      p.y = groundAt(p.x, p.z, p.y + 1.5);
      if (sp > 0) this.obj.rotation.y = Math.atan2(mx, mz);
      if (!this.fighter && !G.peace && !dk && this.stun <= 0 && d < (this.reach ?? 1.45) && Math.abs(pl.pos.y - p.y) < 1.7) pl.hurt(p, G);
    }
    if (this.dead) return;
    this.pose(dt);
  }
  pose(dt) {
    if (this.fighter) return this.fightPose(dt);
    const p = this.pos, still = this.air || this.stun > 0, hop = still ? 0 : Math.abs(Math.sin(this.t * 6)) * 0.45, sq = still ? 1 : 1 + Math.sin(this.t * 12) * 0.08;
    this.obj.position.set(p.x, p.y + hop, p.z); this.body.scale.set(1 / sq, sq * (this.hitT > 0 ? 0.6 : 1), 1 / sq);
    this.body.material.emissive.setHex(this.hitT > 0 ? 0xffffff : 0x180f2e);
  }
}
// A fighter's shape says what it is about to do: flat and shaking before a lunge, stretched in it, upside down after a miss.
const WARM = new THREE.Color(0xff6a1a), COOL = new THREE.Color(0x180f2e), EYE = new THREE.Color(0xf0e8ff), EYEHOT = new THREE.Color(0xffc040);
Gloomling.prototype.fightPose = function (dt) {
  const p = this.pos, m = this.mode, o = this.obj, still = this.air || this.stun > 0; this.hopT = Math.max(0, (this.hopT || 0) - dt);
  const heat = m === 'tell' ? 1 - Math.max(0, this.mt) / 0.62 : m === 'lunge' ? 1 : 0; this.heat = heat;
  let y = 0, sy = 1, sxz = 1, shake = 0;
  if (still) ; else if (m === 'tell') { sy = 1 - 0.45 * Math.min(1, heat * 2.2); sxz = 1 + 0.22 * Math.min(1, heat * 2.2); shake = 0.07 * heat; }
  else if (m === 'lunge') { sy = 0.92; y = Math.sin(Math.max(0, Math.min(1, 1 - this.mt / 0.5)) * Math.PI) * 0.8; }
  else if (m === 'rest') sy = 0.85 + Math.sin(this.t * 16) * 0.05;
  else if (m !== 'down') { y = Math.abs(Math.sin(this.t * 6)) * 0.45; sy = 1 + Math.sin(this.t * 12) * 0.08; sxz = 1 / sy; }
  if (this.hopT > 0) y += Math.sin(this.hopT / 0.35 * Math.PI) * 0.9;
  const down = m === 'down', want = down ? Math.PI : 0; o.rotation.z += (want - o.rotation.z) * Math.min(1, dt * 14); const over = Math.sin(o.rotation.z / 2); if (down) { o.rotation.y += Math.sin(this.t * 14) * 0.05; if (Math.random() < dt * 9) { const a = this.t * 5; spawn(v3.set(p.x + Math.cos(a) * 0.9, p.y + 1.9, p.z + Math.sin(a) * 0.9), { x: 0, y: 0.4, z: 0 }, { color: 0xffe07a, life: 0.5, size: 0.35 }); } }
  o.position.set(p.x + (Math.random() - 0.5) * shake, p.y + y + over * 1.5, p.z + (Math.random() - 0.5) * shake);
  this.body.scale.set(sxz, sy * (this.hitT > 0 ? 0.6 : 1), m === 'lunge' ? 1.35 : sxz); this.body.position.y = 0.75 * (m === 'tell' ? 0.35 + 0.65 * sy : 1);
  if (this.hitT > 0) this.body.material.emissive.setHex(0xffffff); else this.body.material.emissive.copy(COOL).lerp(WARM, heat * 0.85); this.eyeM.color.copy(EYE).lerp(EYEHOT, heat);
};

// Gloomshell: slow and armoured. Spells bounce off until it is thrown into the air and lands on its back.
const hornGeo = (() => { const g = new THREE.CylinderGeometry(0.012, 0.17, 0.62, 14, 8), p = g.attributes.position; for (let i = 0; i < p.count; i++) { const t = p.getY(i) / 0.62 + 0.5; p.setXYZ(i, p.getX(i) + t * t * 0.16, p.getY(i) + 0.27, p.getZ(i)); } g.computeVertexNormals(); return g; })(), shellLip = new THREE.TorusGeometry(0.95, 0.085, 10, 36);
let shellG; const shellGeo = () => { if (shellG) return shellG; // a dome of overlapping plates, dark in the seams
  const g = new THREE.SphereGeometry(0.95, 70, 30, 0, Math.PI * 2, 0, 1.72), p = g.attributes.position, c = new Float32Array(p.count * 3), v = new THREE.Vector3(); for (let i = 0; i < p.count; i++) { v.fromBufferAttribute(p, i); const th = Math.acos(Math.min(1, v.y / 0.95)), a = Math.atan2(v.z, v.x), row = th / 0.52, k = Math.floor(row), n = [1, 6, 10, 12][Math.min(3, k)], u = Math.abs((((a / 6.2832 * n + k * 0.5) % 1) + 1) % 1 - 0.5) * 2, w = Math.abs(row - k - 0.5) * 2, e = k ? Math.max(u ** 6, w ** 5) : w ** 5 * (row > 0.5 ? 1 : 0), q = 1 - 0.55 * e; v.multiplyScalar(1 + 0.05 * (1 - e)); p.setXYZ(i, v.x, v.y, v.z); c[i * 3] = c[i * 3 + 1] = c[i * 3 + 2] = q; } g.setAttribute('color', new THREE.BufferAttribute(c, 3)); g.computeVertexNormals(); return shellG = g; };
export class Gloomshell extends Gloomling {
  constructor(pos, scene, isle) { super(pos, scene, isle); this.hp = 3; this.speed = 3.1; this.reach = 1.9; this.reward = 6; this.flipped = 0; this.thrown = false; }
  build(g) {
    super.build(g); this.inner = new THREE.Group(); g.add(this.inner); g.scale.setScalar(1.35);
    const shellM = gloomMat({ color: 0x6a6288, emissive: 0x1c1730, vertexColors: true, rim: 0x9a90d8 }), hornM = gloomMat({ color: 0xb8aed0, emissive: 0x221c34, rim: 0xd8d0ff });
    this.shell = new THREE.Group(); const dome = new THREE.Mesh(shellGeo(), shellM); dome.castShadow = true; this.shell.add(dome);
    const lip = new THREE.Mesh(shellLip, hornM); lip.rotation.x = Math.PI / 2; lip.position.y = -0.13; this.shell.add(lip);
    for (let i = 0; i < 7; i++) { const a = i / 7 * 6.283 + 0.45, sp = new THREE.Mesh(hornGeo, hornM); sp.position.set(Math.cos(a) * 0.72, 0.5, Math.sin(a) * 0.72); sp.rotation.set(0, -a, -0.85, 'YXZ'); sp.castShadow = true; this.shell.add(sp); }
    const top = new THREE.Mesh(hornGeo, hornM); top.position.y = 0.84; top.scale.setScalar(1.35); this.shell.add(top);
    this.shell.position.y = 0.72; g.add(this.shell);
  }
  blocks(heavy) { return this.flipped <= 0 && !heavy; }
  landed() { if (this.thrown) { this.flipped = 4.5; this.stun = 4.5; this.thrown = false; sfx('land'); } }
  update(dt, G) {
    if (this.dead) return; if (this.air && this.vel.y > 7) this.thrown = true;
    this.flipped = Math.max(0, this.flipped - dt); super.update(dt, G);
    const want = this.flipped > 0 || this.thrown ? Math.PI : 0; this.obj.rotation.z += (want - this.obj.rotation.z) * Math.min(1, dt * 10);
    if (this.flipped > 0) { this.obj.position.y += 2.0; this.obj.rotation.y += Math.sin(this.t * 14) * 0.04; }
  }
}

// Gloomwing: hovers out of reach and swoops. A gust of wind knocks it out of the sky.
const wingBody = sootGeo(0.55, [[0.15, 0.62, 0.5, 0.42], [2.99, 0.62, 0.5, 0.42], [1.57, 2.4, 0.2, 0.5]], 1); // two ears
const wingG = (() => { // a bat's wing: a bony front edge, three fingers, a scalloped hem
  const g = new THREE.PlaneGeometry(1, 1, 24, 7), p = g.attributes.position, c = []; for (let i = 0; i < p.count; i++) { const u = p.getX(i) + 0.5, t = 0.5 - p.getY(i), f = u * 3, sc = Math.abs(Math.sin(f * Math.PI)), front = 0.34 + 0.34 * Math.sin(u * 2.2) - 0.62 * u * u, back = -0.52 - 0.14 * Math.sin(u * 3.1) + 0.2 * sc * (1 - u * 0.4) + 0.50 * u ** 5, z = front + (back - front) * t, bone = Math.max(0, 1 - Math.min(Math.abs(f - Math.round(f)) * 9, t * 9));
    p.setXYZ(i, u * 1.95, 0.32 * Math.sin(u * 2.4) - 0.12 * sc * t * (1 - u) + bone * 0.02, z); const q = 0.35 + 0.65 * bone; c.push(0.16 * q + 0.14 * t, 0.10 * q + 0.07 * t, 0.26 * q + 0.30 * t); }
  g.setAttribute('color', new THREE.Float32BufferAttribute(c, 3)); g.computeVertexNormals(); return g; })();
export class Gloomwing extends Gloomling {
  constructor(pos, scene, isle) { super(pos, scene, isle); this.hp = 2; this.reward = 4; this.hover = 4.4; this.mode = 'drift'; this.mt = Math.random() * 2; this.dive = new THREE.Vector3(); this.pos.y += this.hover; this.ang = Math.random() * 6.28; }
  build(g) {
    this.body = new THREE.Mesh(wingBody, gloomMat()); this.body.castShadow = true; this.body.position.y = 0.75; g.add(this.body);
    const em = new THREE.MeshBasicMaterial({ color: 0xffe9a0 }); for (const s of [-1, 1]) { const e = new THREE.Mesh(s < 0 ? sulkL : sulkR, em); e.scale.setScalar(0.85); e.position.set(s * 0.22, 0.84, 0.49); e.rotation.y = s * 0.4; g.add(e); }
    const wm = gloomMat({ color: 0xffffff, emissive: 0x120c22, side: THREE.DoubleSide, vertexColors: true }); this.wings = [];
    for (const s of [-1, 1]) { const w = new THREE.Mesh(wingG, wm); w.scale.x = s; w.position.set(s * 0.35, 0.8, 0); w.castShadow = true; g.add(w); this.wings.push(w); }
  }
  update(dt, G) {
    if (this.dead) return; this.timers(dt); const p = this.pos, pl = G.player; this.mt -= dt;
    const flap = this.stun > 0 ? 0.2 : Math.sin(this.t * (this.mode === 'dive' ? 22 : 12)) * 0.7; this.wings.forEach((w, i) => { w.rotation.z = (i ? 1 : -1) * flap; });
    if (this.air || this.stun > 0) { // knocked out of the sky: it falls, and lies stunned where it lands
      if (!this.fall(dt, G) && this.stun <= 0) { this.mode = 'rise'; }
      if (!this.dead) this.pose(dt); return;
    }
    const gy = groundAt(p.x, p.z, p.y + 3), floor = gy > -1e8 ? gy : this.home.y, dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz);
    const sp = this.soak > 0 ? 0.45 : 1, lit = G.inLight(p.x, p.z, 0);
    if (this.mode === 'rise') { p.y += 5 * dt; if (p.y >= floor + this.hover) this.mode = 'drift'; }
    else if (this.mode === 'drift') {
      const seen = !G.peace && d < 20 && !lit && !G.inLight(pl.pos.x, pl.pos.z, 1.5) && Math.abs(pl.pos.y - floor) < 9;
      let tx, tz; if (seen) { tx = pl.pos.x - dx / (d || 1) * 7; tz = pl.pos.z - dz / (d || 1) * 7; } else { this.ang += dt * 0.5; tx = this.home.x + Math.cos(this.ang) * 5; tz = this.home.z + Math.sin(this.ang) * 5; }
      const ex = tx - p.x, ez = tz - p.z, ed = Math.hypot(ex, ez) || 1, v = Math.min(ed * 2, 6) * sp; p.x += ex / ed * v * dt; p.z += ez / ed * v * dt;
      p.y += (floor + this.hover + Math.sin(this.t * 2) * 0.4 - p.y) * Math.min(1, dt * 3); this.obj.rotation.y = Math.atan2(seen ? dx : ex, seen ? dz : ez);
      if (seen && d < 10 && this.mt <= 0) { this.mode = 'aim'; this.mt = 0.65; }
    } else if (this.mode === 'aim') { // a clear tell before the dive
      p.y += 1.4 * dt; this.obj.rotation.y = Math.atan2(dx, dz); this.hitT = 0.05;
      if (this.mt <= 0) { this.dive.set(pl.pos.x - p.x, pl.pos.y + 1 - p.y, pl.pos.z - p.z).normalize().multiplyScalar(17 * sp); this.mode = 'dive'; this.mt = 1.0; }
    } else if (this.mode === 'dive') {
      p.addScaledVector(this.dive, dt); if (p.y < floor + 0.6) { p.y = floor + 0.6; this.mt = 0; }
      if (!G.peace && Math.hypot(dx, dz) < 1.4 && Math.abs(pl.pos.y + 1 - p.y) < 1.6) { pl.hurt(p, G); this.mt = 0; }
      if (this.mt <= 0 || lit) { this.mode = 'rise'; this.mt = 2.2; }
    }
    this.pose(dt);
  }
  pose() { this.obj.position.copy(this.pos); this.obj.position.y -= 0.75; this.body.material.emissive.setHex(this.hitT > 0 ? 0xffffff : 0x180f2e); }
  landed() { this.stun = Math.max(this.stun, 3); sfx('land'); }
  // being hit, soaked-and-frozen or gusted all bring it down
  damage(n, from, G, knock, heavy) { const r = super.damage(n, from, G, knock, heavy); if (!this.dead) this.stun = Math.max(this.stun, 1.2); return r; }
}

// The Hush: the thing that swallowed the light. It cannot be hurt while it hides in its own dark.
// Light all four lamps around the arena and it falls, open to attack, until it rises and snuffs them again.
const orbGeo = new THREE.SphereGeometry(0.5, 8, 6), ringGeo = new THREE.TorusGeometry(1, 0.035, 5, 48);
export class Hush extends Gloomling {
  constructor(pos, scene) { super(pos, scene, 'hush'); this.scene = scene; this.base = pos.clone(); this.maxHp = this.hp = 12; this.state = 'sleep'; this.timer = 0; this.cycle = 0; this.took = 0; this.orbT = 2; this.ringT = 5; this.orbs = []; this.rings = []; this.pos.y = pos.y + 6.5; this.boss = true; this.obj.position.copy(this.pos); }
  build(g) {
    this.body = new THREE.Mesh(sootGeo(2.6, [[1.4, 0.1, 2.3, 0.5], [3.5, 0.55, 1.7, 0.45], [5.8, 0.55, 1.7, 0.45], [2.6, 0.95, 1.2, 0.4], [0.5, 0.95, 1.2, 0.4], [4.7, 0.9, 1.4, 0.4]], 0.9), gloomMat({ color: 0x1c142c, emissive: 0x150c28 })); this.body.castShadow = true; g.add(this.body);
    this.core = new THREE.Mesh(new THREE.IcosahedronGeometry(1.5, 1), new THREE.MeshBasicMaterial({ color: 0xffd27a })); this.core.visible = false; g.add(this.core);
    const em = new THREE.MeshBasicMaterial({ color: 0xf2ecff }); this.eyes = []; for (const s of [-1, 1]) { const e = new THREE.Mesh(sulkEye(0.44, s, 0.2, 0.5), em); e.position.set(s * 0.95, 0.55, 2.3); g.add(e); this.eyes.push(e); }
    this.shroud = new THREE.Sprite(new THREE.SpriteMaterial({ map: GLOW.tex, color: 0x000000, transparent: true, opacity: 0.8, depthWrite: false })); this.shroud.scale.setScalar(15); g.add(this.shroud);
    this.shards = []; const sm = new THREE.MeshLambertMaterial({ color: 0x241a38, emissive: 0x1a0f30, flatShading: true }); for (let i = 0; i < 8; i++) { const sh = new THREE.Mesh(new THREE.OctahedronGeometry(0.55, 0), sm); sh.scale.y = 2; g.add(sh); this.shards.push(sh); }
  }
  freeze() {} die() {} // it shrugs off everything but damage while exposed
  damage(n, from, G) {
    if (this.dead) return false;
    if (this.state !== 'exposed') { this.hitT = 0.1; sfx('clang'); burst(v3.copy(this.pos), { n: 8, color: 0x9a86d0, speed: 5, life: 0.3, size: 0.35 }); G.hintOnce('hush', 'The Hush hides in its own dark. Light all four lamps around it: fire for the braziers, water for the springs.', 10); return false; }
    const d = Math.min(n, 2); this.hp -= d; this.took += d; this.hitT = 0.2; sfx('hit'); burst(v3.copy(this.pos), { n: 18, color: 0xffd27a, speed: 7, life: 0.6, size: 0.5 }); G.shake(0.25);
    if (this.hp <= 0) { this.dead = true; G.onHushDefeated(this); } else if (this.took >= 4) this.timer = Math.min(this.timer, 0.4); // it will not sit still for more than four
    return true;
  }
  reset(G) { if (this.dead) return; this.state = 'sleep'; this.hp = this.maxHp; this.cycle = 0; this.clear(); for (const l of G.arenaLamps) l.snuff(); }
  clear() { for (const o of this.orbs) this.scene.remove(o.mesh); for (const r of this.rings) this.scene.remove(r.mesh); this.orbs = []; this.rings = []; }
  ringOut() { const m = new THREE.Mesh(ringGeo, new THREE.MeshBasicMaterial({ color: 0x8a5cf0 })); m.rotation.x = Math.PI / 2; m.position.set(this.base.x, this.base.y + 0.35, this.base.z); this.scene.add(m); this.rings.push({ mesh: m, r: 1.5, hit: false }); sfx('terra'); }
  update(dt, G) {
    if (this.dead) return; this.t += dt; this.hitT -= dt; const pl = G.player, p = this.pos, b = this.base;
    p.x = b.x; p.z = b.z; this.vel.set(0, 0, 0); this.air = false; this.soak = 0;
    const dx = pl.pos.x - b.x, dz = pl.pos.z - b.z, pd = Math.hypot(dx, dz), onArena = pd < ARENA_R + 2 && Math.abs(pl.pos.y - b.y) < 9;
    if (this.state === 'sleep') { p.y += (b.y + 6.5 - p.y) * Math.min(1, dt * 2); if (onArena && !G.peace) { this.state = 'shroud'; this.orbT = 2.5; this.ringT = 6; G.onHushWakes(); } }
    else if (this.state === 'shroud') {
      p.y += (b.y + 6.5 + Math.sin(this.t * 1.3) * 0.5 - p.y) * Math.min(1, dt * 2);
      if ((this.orbT -= dt) <= 0 && onArena) { this.orbT = Math.max(1.3, 2.8 - this.cycle * 0.5); const m = new THREE.Mesh(orbGeo, new THREE.MeshBasicMaterial({ color: 0x2a1650 })); m.add(glowSprite(0x8a5cf0, 3, 0.7)); this.scene.add(m);
        const from = p.clone(), to = new THREE.Vector3(pl.pos.x + pl.vel.x * 0.5, pl.pos.y + 1, pl.pos.z + pl.vel.z * 0.5); this.orbs.push({ mesh: m, pos: from, vel: to.sub(from).normalize().multiplyScalar(11 + this.cycle * 2), life: 4 }); sfx('tide'); }
      if ((this.ringT -= dt) <= 0) { this.ringT = Math.max(4, 7 - this.cycle); this.ringOut(); }
      if (G.arenaLamps.every((l) => l.lit)) { this.state = 'exposed'; this.timer = 7.5; this.took = 0; sfx('brazier'); G.shake(0.5); ui_banner(G, 'its dark is broken', 'Now!', 'Hit the Hush with everything'); }
    } else if (this.state === 'exposed') {
      p.y += (b.y + 2.2 - p.y) * Math.min(1, dt * 4); this.timer -= dt;
      if (this.timer <= 0) { this.state = 'shroud'; this.cycle++; this.orbT = 1.5; this.ringT = 3; for (const l of G.arenaLamps) l.snuff(); this.ringOut(); G.onHushRises(this); }
    }
    const exposed = this.state === 'exposed'; this.core.visible = exposed; this.body.visible = !exposed || this.hitT > 0; this.shroud.material.opacity += ((exposed ? 0 : 0.8) - this.shroud.material.opacity) * Math.min(1, dt * 4);
    this.core.rotation.y += dt * 2; this.core.scale.setScalar(0.7 + 0.5 * this.hp / this.maxHp + Math.sin(this.t * 9) * 0.05); this.eyes.forEach((e) => { e.visible = !exposed; });
    this.shards.forEach((s, i) => { const a = this.t * (exposed ? 0.3 : 1.1) + i * 0.785, r = exposed ? 5.5 : 3.6; s.position.set(Math.cos(a) * r, Math.sin(a * 1.6 + i) * 1.2 - (exposed ? 1.5 : 0), Math.sin(a) * r); s.rotation.set(a, a * 1.3, 0); });
    this.obj.position.copy(p); this.obj.rotation.y = Math.atan2(dx, dz); this.body.material.emissive.setHex(this.hitT > 0 ? 0x8a6ad0 : 0x150c28);
    // its attacks
    for (let i = this.orbs.length - 1; i >= 0; i--) {
      const o = this.orbs[i]; o.life -= dt; o.pos.addScaledVector(o.vel, dt); o.mesh.position.copy(o.pos); if (Math.random() < dt * 30) spawn(o.pos, { x: 0, y: 0.5, z: 0 }, { color: 0x8a5cf0, life: 0.4, size: 0.4 });
      const hitP = !G.peace && o.pos.distanceTo(v3.set(pl.pos.x, pl.pos.y + 1, pl.pos.z)) < 1.35; if (hitP) pl.hurt(o.pos, G);
      const blocked = G.platforms.some((c) => c.solid && c.base !== undefined && o.pos.y < c.top + 0.3 && o.pos.y > c.base - 0.5 && (o.pos.x - c.x) ** 2 + (o.pos.z - c.z) ** 2 < (c.r + 0.3) ** 2);
      if (hitP || blocked || o.life <= 0 || o.pos.y < groundAt(o.pos.x, o.pos.z, o.pos.y + 2) + 0.2) { burst(o.pos, { n: 14, color: 0x8a5cf0, speed: 5, life: 0.5, size: 0.45 }); this.scene.remove(o.mesh); this.orbs.splice(i, 1); }
    }
    for (let i = this.rings.length - 1; i >= 0; i--) { // a wave along the ground: jump it
      const r = this.rings[i]; r.r += (8 + this.cycle) * dt; r.mesh.scale.set(r.r, r.r, 6);
      if (!G.peace && !r.hit && Math.abs(pd - r.r) < 0.8 && pl.pos.y < b.y + 1.1 && Math.abs(pl.pos.y - b.y) < 3) { r.hit = true; pl.hurt(b, G); }
      if (r.r > ARENA_R + 1) { this.scene.remove(r.mesh); this.rings.splice(i, 1); }
    }
  }
}
const ui_banner = (G, a, b, c) => G.banner(a, b, c);

// ---------- the heartstone ----------
// The heartstone's parts, shared by every isle: a worn round dais of fitted stones, a cut gem, three standing stones with a glyph each.
const once = (f) => { const m = {}; return (k = 0) => m[k] ??= f(k); };
const daisGeo = once(() => { const g = new THREE.RingGeometry(0.001, 1, 120, 44), p = g.attributes.position, c = []; for (let i = 0; i < p.count; i++) { const q = Math.hypot(p.getX(i), p.getY(i)), a = Math.atan2(p.getY(i), p.getX(i)); let r = q * 6.05, y = r < 4.95 ? 0.45 : r < 5.15 ? 0.45 - (r - 4.95) * 0.9 : r < 5.6 ? 0.26 : 0.26 - (r - 5.6) * 1.9; let seam = 0;
    for (const e of [1.5, 3.05, 3.75, 4.95]) seam = Math.max(seam, 1 - Math.abs(r - e) / 0.09); const n = r < 1.5 ? 0 : r < 3.05 ? 9 : r < 3.75 ? 0 : r < 5 ? 18 : 24; if (n) { const u = ((a / 6.2832 * n + 100.31) % 1), d = Math.min(u, 1 - u) / n * 6.2832 * r; seam = Math.max(seam, 1 - d / 0.07); } seam = Math.max(0, seam);
    const w = n ? Math.floor(a / 6.2832 * n + 100.31) : 0, tone = 0.88 + 0.16 * Math.abs(Math.sin(w * 12.9 + n)); y -= seam * 0.05; p.setXYZ(i, Math.cos(a) * r, y, -Math.sin(a) * r); const t = tone * (1 - seam * 0.5); c.push(t, t, t); } g.setAttribute('color', new THREE.Float32BufferAttribute(c, 3)); g.computeVertexNormals(); return g; });
const gemGeo = once(() => { const R = [[0.001, -3.3], [0.72, -1.5], [1.42, -0.1], [1.42, 0.25], [0.95, 1.7], [0.34, 2.75], [0.001, 3.1]], N = 7, pos = [], idx = []; R.forEach(([r, y], k) => { for (let i = 0; i < N; i++) { const a = (i + (k % 2) * 0.5) / N * 6.2832, j = 1 + 0.09 * Math.sin(i * 4.1 + k * 2.3); pos.push(Math.cos(a) * r * j, y + 0.12 * Math.sin(i * 2.7 + k), Math.sin(a) * r * j); } }); for (let k = 0; k < R.length - 1; k++) for (let i = 0; i < N; i++) { const j = (i + 1) % N, a = k * N + i, b = k * N + j, c = a + N, d = b + N; if (k % 2) idx.push(a, d, b, a, c, d); else idx.push(a, c, b, b, c, d); }
  const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setIndex(idx); const f = g.toNonIndexed(), P = f.attributes.position, A = new THREE.Vector3(), B = new THREE.Vector3(), C = new THREE.Vector3(), N1 = new THREE.Vector3(); for (let i = 0; i < P.count; i += 3) { A.fromBufferAttribute(P, i); B.fromBufferAttribute(P, i + 1); C.fromBufferAttribute(P, i + 2); N1.copy(B).sub(A).cross(v3.copy(C).sub(A)); if (N1.dot(v3.copy(A).add(B).add(C)) < 0) { P.setXYZ(i + 1, C.x, C.y, C.z); P.setXYZ(i + 2, B.x, B.y, B.z); } } f.computeVertexNormals(); return f; }); // every facet faces out
const steleGeo = once(() => { const g = new THREE.BoxGeometry(0.62, 2.5, 1.15, 6, 16, 10), p = g.attributes.position; for (let i = 0; i < p.count; i++) { let x = p.getX(i), y = p.getY(i) + 1.25, z = p.getZ(i); const t = y / 2.5, u = z / 0.575; const w = 1.12 - 0.22 * t, top = 2.62 - 0.5 * u * u + 0.12 * u; y = Math.min(y, 1.7) + Math.max(0, y - 1.7) / 0.8 * (top - 1.7); const k = Math.max(Math.abs(x) / 0.31, 0) ** 6 * Math.abs(u) ** 6; x *= w * (1 - k * 0.22); z *= w * (1 - k * 0.1) + 0.03 * Math.sin(y * 5 + x * 3); p.setXYZ(i, x + 0.02 * Math.sin(y * 4 + z * 5), y, z); } g.computeVertexNormals(); return g; });
const glyphGeo = once((k) => { // a rising sun, a spiral, a sprout: cut right through, so it shows from both sides
  const L = [[...Array(15)].map((_, i) => { const a = i / 14 * Math.PI; return [Math.cos(a) * 0.2, 1.25 + Math.sin(a) * 0.2]; }), [...Array(30)].map((_, i) => { const a = i / 29 * 11, r = 0.03 + i / 29 * 0.25; return [Math.cos(a) * r, 1.45 + Math.sin(a) * r]; }), [[0, 0.95], [0.02, 1.2], [0, 1.45], [-0.12, 1.62], [-0.27, 1.68]]][k], M = [[[-0.3, 1.22], [0, 1.22], [0.3, 1.22]], [[-0.2, 1.0], [0, 0.98], [0.2, 1.0]], [[0, 1.38], [0.12, 1.56], [0.27, 1.6]]][k], X = [[[0, 1.6], [0, 1.68], [0, 1.76]], null, null][k], o = [];
  for (const l of [L, M, X]) if (l) for (const s of [-1, 1]) o.push(new THREE.TubeGeometry(new THREE.CatmullRomCurve3(l.map(([z, y]) => new THREE.Vector3(s * (0.345 - y * 0.02), y, z))), 30, 0.036, 6));
  const pos = [], idx = []; for (const g of o) { const b = pos.length / 3; pos.push(...g.attributes.position.array); for (const i of g.index.array) idx.push(b + i); } const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setIndex(idx); return g; });
export class Heart {
  constructor(pos, scene, scale = 1) {
    this.pos = pos.clone(); this.ready = false; this.awake = false; this.t = 0; this.wave = 0;
    const g = new THREE.Group(); g.position.copy(pos); g.scale.setScalar(scale);
    const stone = patchLit(new THREE.MeshLambertMaterial({ color: 0x9a94a6 }));
    const dais = new THREE.Mesh(daisGeo(), patchLit(new THREE.MeshLambertMaterial({ color: 0xb0a9ba, vertexColors: true }))); dais.receiveShadow = true; g.add(dais);
    const rm = new THREE.MeshBasicMaterial({ color: 0x3a3c55 }), ring = new THREE.Mesh(new THREE.TorusGeometry(3.4, 0.075, 8, 72), rm); ring.rotation.x = Math.PI / 2; ring.position.y = 0.47; g.add(ring); this.ring = ring;
    for (let i = 0; i < 3; i++) { const a = i / 3 * 6.283 + 0.5, m = new THREE.Mesh(new THREE.CapsuleGeometry(0.05, 2.0, 4, 8), rm); m.rotation.set(0, -a, Math.PI / 2, 'YXZ'); m.position.set(Math.cos(a) * 2.3, 0.46, Math.sin(a) * 2.3); g.add(m); }
    this.mat = shiny({ color: 0x3b3f5c, emissive: 0x10121f, roughness: 0.18, metalness: 0.15 }); const rk = this.rimK = { value: 0 };
    this.mat.onBeforeCompile = (sh) => { sh.uniforms.rimK = rk; sh.fragmentShader = sh.fragmentShader.replace('#include <common>', '#include <common>\nuniform float rimK;').replace('#include <opaque_fragment>', 'float gf = clamp(dot(normal, normalize(vViewPosition)), 0.0, 1.0); outgoingLight += mix(vec3(0.30, 0.34, 0.62), vec3(1.0, 0.62, 0.28), rimK) * (pow(1.0 - gf, 2.0) * 0.55 + 0.10 * smoothstep(0.75, 1.0, gf));\n#include <opaque_fragment>'); }; this.mat.customProgramCacheKey = () => 'heartgem';
    this.crystal = new THREE.Mesh(gemGeo(), this.mat); this.crystal.position.y = 5; this.crystal.castShadow = true; this.crystal.userData.crisp = true; g.add(this.crystal);
    this.shards = []; for (let i = 0; i < 5; i++) { const s = new THREE.Mesh(new THREE.OctahedronGeometry(0.35, 0), this.mat); g.add(s); this.shards.push(s); }
    this.glow = glowSprite(0xffd27a, 0.01, 0.9); this.glow.position.y = 5; g.add(this.glow);
    this.runes = []; for (let i = 0; i < 3; i++) { const a = i / 3 * 6.283 + 0.5; const st = new THREE.Mesh(steleGeo(), stone); st.position.set(Math.cos(a) * 4.3, 0.35, Math.sin(a) * 4.3); st.rotation.y = -a; st.castShadow = st.receiveShadow = true; g.add(st);
      const m = new THREE.Mesh(glyphGeo(i), new THREE.MeshBasicMaterial({ color: 0x2c2e44 })); m.position.copy(st.position); m.rotation.y = -a; g.add(m); this.runes.push(m); }
    scene.add(g); this.obj = g; colliders.push({ x: pos.x, z: pos.z, r: 1.2 * scale, top: pos.y + 1.2 * scale });
  }
  setProgress(n) { this.runes.forEach((r, i) => r.material.color.set(i < n ? 0xffc46a : 0x2c2e44)); if (n >= 3 && !this.ready) { this.ready = true; this.ring.material.color.set(0xffd27a); } }
  update(dt, G) {
    this.t += dt; const lvl = this.awake ? 1 : this.ready ? 0.45 + Math.sin(this.t * 3) * 0.15 : 0.03;
    this.crystal.rotation.y += dt * (this.awake ? 0.9 : this.ready ? 0.5 : 0.12); this.crystal.position.y = 5 + Math.sin(this.t * 1.3) * 0.3; this.rimK.value = Math.min(1, lvl * 1.6);
    this.mat.emissive.setRGB(1.0 * lvl * 1.6, 0.62 * lvl * 1.6, 0.3 * lvl * 1.6); this.mat.color.setHex(this.awake ? 0xffd9a0 : this.ready ? 0x8a7a8c : 0x3b3f5c);
    this.glow.scale.setScalar(lvl > 0.1 ? 7 + lvl * 12 + Math.sin(this.t * 2) : 0.01);
    this.shards.forEach((s, i) => { const a = this.t * (0.5 + lvl) + i * 1.256; s.position.set(Math.cos(a) * 2.6, 5 + Math.sin(a * 1.7 + i) * 1.2, Math.sin(a) * 2.6); s.rotation.set(a, a * 1.3, 0); });
    if ((this.ready || this.awake) && Math.random() < dt * 14) spawn(v3.set(this.pos.x + (Math.random() - 0.5) * 6, this.pos.y + 0.5, this.pos.z + (Math.random() - 0.5) * 6), { x: 0, y: 1.5 + Math.random() * 2, z: 0 }, { color: 0xffd27a, life: 1.6, size: 0.3, drag: 0.2 });
  }
}

// ---------- the keeper ----------
export class Keeper { // anyone you can talk to: `who` is a look in cast.js
  constructor(who, pos, scene) {
    const L = looks(who), p = this.person = new Person(L); this.pos = pos.clone(); this.model = p.scene; this.model.scale.setScalar(L.scale || 0.84); this.model.position.copy(pos); this.model.rotation.y = 0.6;
    this.mixer = new THREE.AnimationMixer(this.model); const act = (n) => { const c = animations().find((a) => a.name === n); return c && this.mixer.clipAction(c); };
    this.idle = act('Idle'); this.cheer = act('Cheer'); this.idle?.play(); this.mixer.setTime(Math.random() * 2); this.cheerT = 0; this.met = false;
    if (L.staff) { this.staff = makeStaff(L.staff); p.b.handslotr.add(this.staff); this.flame = new Flame(0xffc060); scene.add(this.flame.g); this.flame.g.userData.global = false; this.flame.g.position.copy(pos); }
    scene.add(this.model); colliders.push({ x: pos.x, z: pos.z, r: 0.6, top: pos.y + 2 });
  }
  greet() { if (!this.cheer || this.cheerT > 0) return; this.cheerT = Math.min(1.6, this.cheer.getClip().duration); this.cheer.reset().setLoop(THREE.LoopOnce, 1); this.cheer.clampWhenFinished = true; this.cheer.crossFadeFrom(this.idle, 0.2, false).play(); }
  update(dt, G) {
    const dx = G.player.pos.x - this.pos.x, dz = G.player.pos.z - this.pos.z, d = Math.hypot(dx, dz, G.player.pos.y - this.pos.y); if (d > 70) { this.met = false; return; } this.mixer.update(dt);
    if (d < 9) { let dd = Math.atan2(dx, dz) - this.model.rotation.y; dd = Math.atan2(Math.sin(dd), Math.cos(dd)); this.model.rotation.y += dd * Math.min(1, dt * 4); }
    if (d < 6 && !this.met) { this.met = true; this.greet(); } if (this.cheerT > 0 && (this.cheerT -= dt) <= 0) { this.idle.reset().play(); this.idle.crossFadeFrom(this.cheer, 0.3, false); }
    const p = this.person; p.joy += ((d < 5 ? 0.6 : 0) - p.joy) * Math.min(1, dt * 3); p.update(dt);
    if (this.staff) { // planted beside them, its lamp alight
      const S = this.staff, sl = S.parent, k = this.cheerT > 0 ? 0 : 1; this.sw = (this.sw ?? 1) + (k - (this.sw ?? 1)) * Math.min(1, dt * 8); this.model.updateWorldMatrix(true, true); sl.getWorldQuaternion(kq1).invert(); this.model.getWorldQuaternion(kq2); kq1.multiply(kq2).multiply(kq2.setFromEuler(ke.set(0.05, 0.2, 0.10, 'YXZ'))); S.quaternion.slerpQuaternions(kq3, kq1, this.sw);
      const h = this.model.worldToLocal(sl.getWorldPosition(kv)).y; S.position.set(0, this.sw * (0.87 - h), 0).applyQuaternion(S.quaternion); S.updateMatrixWorld(true); S.localToWorld(this.flame.g.position.copy(S.userData.top)); this.flame.update(G.time, 1.2); this.flame.g.visible = this.model.visible;
    }
  }
}
const kq1 = new THREE.Quaternion(), kq2 = new THREE.Quaternion(), kq3 = new THREE.Quaternion(), ke = new THREE.Euler(), kv = new THREE.Vector3();

// ---------- level layout ----------
export function populate(G, assets, rand) {
  const s = G.scene, M = (lx, lz, up = 1.1) => P('main', lx, lz, up);
  G.wisps = { ember: new Wisp('ember', P('home', 5.5, -2.5, 1.5), s), gale: new Wisp('gale', P('main', -26, -8, 1.8), s), terra: new Wisp('terra', P('main', -4, -40, 1.6), s), tide: new Wisp('tide', P('mist', -24, 6, 1.6), s) };
  G.braziers = [new Brazier(0, P('main', 6, 34), s), new Brazier(1, P('main', 22, -30), s), new Brazier(2, P('perch', 0, 0), s)];
  G.brambles = []; for (let i = 0; i < 11; i++) { const a = i / 11 * 6.283; G.brambles.push(new Bramble(PA('main', 22, -30, Math.cos(a) * 4.6, Math.sin(a) * 4.6), s, rand)); }
  G.heart = new Heart(P('main', 0, 0), s);
  // Mistmere
  const Q = (lx, lz, up = 1.1) => P('mist', lx, lz, up);
  G.springs = [new Spring(0, P('mist', 4, 28), s), new Spring(1, P('ledge', 0, 0), s), new Spring(2, P('mist', -20, 26), s)];
  for (let i = 0; i < 9; i++) { const a = i / 9 * 6.283; G.brambles.push(new Bramble(PA('mist', -20, 26, Math.cos(a) * 4.3, Math.sin(a) * 4.3), s, rand, 1)); }
  G.brambles.push(new Bramble(PA('mist', -20, 26, -0.6, -0.8, 0.3), s, rand, 1)); // one sits right on the spring
  G.seeds = [new SeedPod(PA('mist', 14.6, -24.6, -3.1, 0.6), 0.6, s), new SeedPod(PA('mist', 14.6, -24.6, 0, 0), 3.6, s), new SeedPod(PA('mist', 14.6, -24.6, 3, -0.6), 6.4, s), new SeedPod(P('mist', -9, 9), 5.5, s)]; // the three pads keep their spacing up to the ledge
  G.heart2 = new Heart(P('mist', 0, 0), s, 0.6);
  // Hushpeak: bounce pads lead up the tiers; the arena on top holds four lamps, the last heartstone and the Hush
  const T = HUSH_TIERS, toward = (a, b, d) => { const dx = b.lx - a.lx, dz = b.lz - a.lz, l = Math.hypot(dx, dz); return [dx / l * d, dz / l * d]; };
  { const [ox, oz] = toward(T[0], { lx: -9 * islandScale('hush'), lz: 1 * islandScale('hush') }, 8.3); G.seeds.push(new SeedPod(PW('hush', T[0].lx + ox, T[0].lz + oz), 0.5, s, 24)); }
  for (let k = 0; k < 4; k++) { const [ox, oz] = toward(T[k], k < 3 ? T[k + 1] : { lx: 0, lz: 0 }, k < 3 ? 5.4 : 5.0); G.seeds.push(new SeedPod(P(T[k].id, ox, oz), 0.5, s, 24)); }
  G.arenaLamps = [new Brazier(10, P('arena', 0, -10.5), s), new Spring(11, P('arena', 10.5, 0), s), new Brazier(12, P('arena', 0, 10.5), s), new Spring(13, P('arena', -10.5, 0), s)]; G.arenaLamps.forEach((l) => { l.arena = true; });
  // arena cover: between each pair of lamps a broken column (blocks the Hush's orbs) and a stump to climb it (out of the ground wave)
  { const stoneM = patchLit(new THREE.MeshLambertMaterial({ color: 0x6e6880, flatShading: true })), capM = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a7f9a, flatShading: true }));
    G.arenaCover = [];
    const col = (q, r, h, rot) => { const gy = q.y, geo = new THREE.CylinderGeometry(r * 0.85, r * 1.1, h + 1, 8, 4); geo.translate(0, (h + 1) / 2 - 1, 0);
      { const pa = geo.attributes.position; for (let i = 0; i < pa.count; i++) { const x = pa.getX(i), y = pa.getY(i), z = pa.getZ(i), k = 1 + Math.sin(x * 7.1 + y * 3.3 + rot * 5) * 0.06 + Math.sin(z * 5.3 - y * 4.1) * 0.05; pa.setX(i, x * k); pa.setZ(i, z * k); if (y > h - 0.2) pa.setY(i, y + Math.sin(x * 3 + z * 2 + rot) * 0.18); } geo.computeVertexNormals(); }
      const m = new THREE.Mesh(geo, stoneM); m.position.set(q.x, gy, q.z); m.rotation.y = rot; m.castShadow = true; m.receiveShadow = true; s.add(m);
      const band = new THREE.Mesh(new THREE.CylinderGeometry(r * 1.08, r * 1.08, 0.28, 8), capM); band.position.y = h * 0.42; m.add(band);
      for (let j = 0; j < 3; j++) { const a = rot * 3 + j * 2.1, rr = r + 0.5 + j * 0.25, sz = 0.28 + (j % 2) * 0.16, ch = new THREE.Mesh(new THREE.DodecahedronGeometry(sz, 0), stoneM); ch.position.set(q.x + Math.cos(a) * rr, gy + sz * 0.5, q.z + Math.sin(a) * rr); ch.rotation.set(a, a * 2, 0); ch.castShadow = true; s.add(ch); }
      const pf = { x: q.x, z: q.z, r, base: gy, top: gy + h, bottom: gy - 1, solid: true, cover: true }; G.platforms.push(pf); G.arenaCover.push(pf);
      colliders.push({ x: q.x, z: q.z, r: r * 0.8, top: gy + h, camOnly: true }); };
    for (let k = 0; k < 4; k++) { const a = Math.PI / 4 + k * Math.PI / 2, ca = Math.cos(a), sa = Math.sin(a), t = -sa, u = ca;
      col(P('arena', ca * 10.8, sa * 10.8), 1.15, 3.8, k * 1.3);
      col(PW('arena', ca * 10.8 * islandScale('arena') + t * 2.4 + ca * 1.2, sa * 10.8 * islandScale('arena') + u * 2.4 + sa * 1.2), 1.0, 1.6, k * 0.7 + 0.4); } }
  // Galecrest: three chimes on floating crests, reached by updraft vents; one vent is driven by a windmill
  G.chimes = CRESTS.map((c, i) => new Chime(i, P(c.id, 0, 0), s));
  G.vents = [new Vent(P('gale', -7, -9), 14, s), new Vent(P('gc1', 2.5, 0.5), 17, s), new Vent(P('gale', 15, 15), 33, s, false)];
  { const mp = P('gale', 24, 8), obj = placeProp(s, assets.building_windmill_blue, 'gale', 24, 8, 6, -0.9, 2.4), blades = []; obj.traverse((o) => { if (/fan/i.test(o.name)) blades.push(o); }); G.mills = [{ x: mp.x, z: mp.z, y: mp.y, obj, blades, spin: 0, vent: G.vents[2] }]; }
  G.heart4 = new Heart(P('gale', 0, 0), s, 0.8);
  // Wind roads: a vent on every islet (asleep until the road opens), a pennant, and one wayfarer's cache per road
  G.roadVents = []; G.caches = [];
  { const wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x7a5434, flatShading: true })), band = patchLit(new THREE.MeshLambertMaterial({ color: 0xc9a34a, flatShading: true })), FLAG = { mist: 0x6aa8ff, gale: 0xbff4ff, dusk: 0xb59cff, hush: 0xff9ec4, cspout: 0xff8a3a, craft: 0xffd090, chollow: 0xff5a3a };
    for (const r of ROADS) {
      r.islets.forEach((isl, k) => {
        const nx = (r.islets[k + 1] || r.islets[k - 1]), dx = (nx.cx - isl.cx) * (r.islets[k + 1] ? 1 : -1), dz = (nx.cz - isl.cz) * (r.islets[k + 1] ? 1 : -1), l = Math.hypot(dx, dz), ux = dx / l, uz = dz / l;
        const vx = isl.cx + ux * 1.6, vz = isl.cz + uz * 1.6, v = new Vent(new THREE.Vector3(vx, groundAt(vx, vz, isl.cy + 5), vz), 16, s, false, r.from === 'cinder'); v.road = r; G.roadVents.push(v); G.vents.push(v);
        if (k === 0 || k === r.islets.length - 1) { v.beam = lightBeam(FLAG[r.to], 20, 1.4); v.beam.position.copy(v.pos); v.beam.visible = false; v.beam.material.uniforms.uA.value = 1.7; s.add(v.beam); } // the ends of a road are lit, so you can see where it starts
        const px = isl.cx - uz * 3.4, pz = isl.cz + ux * 3.4, py = groundAt(px, pz, isl.cy + 5), pole = new THREE.Mesh(new THREE.CylinderGeometry(0.07, 0.09, 3.4, 5), wood); pole.position.set(px, py + 1.7, pz); pole.castShadow = true; s.add(pole);
        const flag = new THREE.Mesh(new THREE.PlaneGeometry(1.3, 0.7), patchLit(new THREE.MeshLambertMaterial({ color: FLAG[r.to], side: THREE.DoubleSide }))); flag.position.set(px + ux * 0.65, py + 3, pz + uz * 0.65); flag.rotation.y = Math.atan2(-uz, ux); s.add(flag);
        if (k === Math.floor(r.islets.length / 2)) {
          const cx = isl.cx - ux * 3, cz = isl.cz - uz * 3, cy = groundAt(cx, cz, isl.cy + 5), g = new THREE.Group(); g.position.set(cx, cy, cz); g.rotation.y = Math.atan2(ux, uz);
          const body = new THREE.Mesh(new THREE.BoxGeometry(1.2, 0.7, 0.8), wood); body.position.y = 0.35; body.castShadow = true; g.add(body);
          const lid = new THREE.Mesh(new THREE.CylinderGeometry(0.4, 0.4, 1.2, 8, 1, false, 0, Math.PI), wood); lid.rotation.z = Math.PI / 2; lid.position.y = 0.7; g.add(lid);
          for (const bx of [-0.42, 0.42]) { const b = new THREE.Mesh(new THREE.BoxGeometry(0.1, 0.75, 0.84), band); b.position.set(bx, 0.38, 0); g.add(b); }
          const glow = glowSprite(0xffd27a, 2.4, 0.6); glow.position.y = 1.2; g.add(glow);
          s.add(g); colliders.push({ x: cx, z: cz, r: 0.7, top: cy + 1 }); G.caches.push({ to: r.to, pos: new THREE.Vector3(cx, cy, cz), obj: g, lid, glow });
        }
      });
    }
  }
  // Duskmoor: three pyres deep in the dark, and a trail of lanterns that burn down
  G.pyres = [new Brazier(0, P('dusk', -26, -6), s), new Brazier(1, P('dusk', 26, 2), s), new Brazier(2, P('dusk', 0, 33), s)];
  for (let i = 0; i < 9; i++) { const a = i / 9 * 6.283; G.brambles.push(new Bramble(PA('dusk', 26, 2, Math.cos(a) * 4.4, Math.sin(a) * 4.4), s, rand, 2)); }
  G.lanterns = [[0, -31], [0, -19], [-10, -12], [-18, -9], [9, -10], [17, -4], [0, -6], [-4, 14], [2, 24], [-30, 14], [30, -16], [-14, 30], [18, 24]].map(([x, z], i) => new Lantern(i, P('dusk', x, z), s));
  G.lanterns[0].eternal = true; // the jetty lantern never goes out, so arriving (or coming back after fainting) is safe
  G.heart5 = new Heart(P('dusk', 0, 4), s, 0.8);
  G.braziers.forEach((l) => { l.isle = 'main'; }); G.springs.forEach((l) => { l.isle = 'mist'; }); G.chimes.forEach((l) => { l.isle = 'gale'; }); G.pyres.forEach((l) => { l.isle = 'dusk'; });
  // everything fire can light, everything water can wake, and every lamp there is
  G.fires = G.braziers.concat(G.pyres, G.lanterns, G.arenaLamps.filter((l) => l.light)); G.wells = G.springs.concat(G.arenaLamps.filter((l) => l.wake));
  G.allLamps = G.braziers.concat(G.springs, G.chimes, G.pyres, G.lanterns, G.arenaLamps);
  G.heart3 = new Heart(P('arena', 0, 0), s, 0.7);
  G.hush = new Hush(P('arena', 0, 0), s);
  G.keeper = new Keeper('sable', P('home', -1.5, -0.5), s);
  G.gloomlings = [[-6, 22], [10, 12], [-12, 6], [14, -8], [-16, -22], [6, -24], [-6, -36], [-1, -44], [-9, -42], [30, -18], [-36, 10], [28, 30]].map(([x, z]) => new Gloomling(P('main', x, z), s))
    .concat([[-12, 25], [-30, -14], [-6, -33], [31, 10], [0, -11], [9, 9], [-28, 22]].map(([x, z]) => new Gloomling(P('mist', x, z), s, 'mist')))
    .concat([[10, 33], [26, -10]].map(([x, z]) => new Gloomshell(P('mist', x, z), s, 'mist')))
    .concat([[-12, -6], [6, 12], [18, -30]].map(([x, z]) => new Gloomwing(P('mist', x, z), s, 'mist')))
    .concat([[-22, 16], [14, -22], [20, 14], [-8, -24]].map(([x, z]) => new Gloomling(P('hush', x, z), s, 'hush')))
    .concat([[-12, 10], [10, 24]].map(([x, z]) => new Gloomshell(P('hush', x, z), s, 'hush')))
    .concat([P('h2', 0, 0), P('h3', 0, 0), P('hush', 22, -8)].map((q) => new Gloomwing(q, s, 'hush')));
  G.gloomlings = G.gloomlings
    .concat([[20, -8], [-18, 12], [4, 26]].map(([x, z]) => new Gloomling(P('gale', x, z), s, 'gale')), [new Gloomshell(P('gale', -24, 16), s, 'gale')])
    .concat([P('gc1', -3, 2), P('gc2', 0, 3), P('gale', 2, -24), P('gale', 20, 22)].map((q) => new Gloomwing(q, s, 'gale')))
    .concat([[-8, -26], [10, -24], [-20, 2], [22, 12], [-10, 20], [12, 30], [-30, -16], [32, 14], [0, 16]].map(([x, z]) => new Gloomling(P('dusk', x, z), s, 'dusk')))
    .concat([[-22, -12], [6, 28]].map(([x, z]) => new Gloomshell(P('dusk', x, z), s, 'dusk')), [[-16, 18], [20, -20]].map(([x, z]) => new Gloomwing(P('dusk', x, z), s, 'dusk')));
  G.gloomlings.push(G.hush);

  // motes: trails that lead the eye toward the next interesting thing
  const m = G.motes, line = (a, b, n) => { for (let i = 0; i < n; i++) m.add(a.clone().lerp(b, n === 1 ? 0 : i / (n - 1))); };
  const arc = (a, b, n, h) => { for (let i = 0; i < n; i++) { const t = i / (n - 1), p = a.clone().lerp(b, t); p.y += Math.sin(t * Math.PI) * h; m.add(p); } };
  const ring = (c, r, n) => { for (let i = 0; i < n; i++) { const a = i / n * 6.283; m.add(v3.set(c.x + Math.cos(a) * r, c.y, c.z + Math.sin(a) * r)); } };
  line(P('home', 1, 4, 1.1), P('home', 0, -12, 1.1), 5);
  line(P('home', 0, -19, 1.2), M(0, 50, 1.2), 6);                    // over the bridge
  line(M(2, 44), M(5, 37), 4);
  line(M(2, 26), M(1, 12), 5);                                      // toward the heart
  line(M(-8, 10), M(-20, -1), 5); ring(M(-26, -8, 1.3), 3.4, 8);     // up the hill
  arc(M(-31, -9, 3.5), P('perch', 6, 1, 3.5), 9, 2);                 // the glide to the perch
  ring(P('perch', 0, 0, 1.2), 4.5, 6);
  line(M(6, -10), M(15, -20), 4);                                   // toward the brambles
  line(M(1, -14), M(-2, -32), 5);                                   // toward the stone circle
  ring(M(POND.lx, POND.lz, 0).setY(G.MAIN_Y + POND.level + 1.3), 5, 8); // over the pond
  ring(M(15, 24), 3, 5); line(M(-10, 34), M(-10, 26), 3);
  arc(M(30, 24, 3), P('step1', 0, 0, 1.4), 4, 2); m.add(P('step2', 0, 0, 1.4)); ring(P('crown', 0, 0, 1.3), 3.2, 10); // the secret climb
  for (const [x, z] of [[-40, 20], [38, -6], [-20, 40], [40, 28], [-34, -30], [12, -44], [-44, -4]]) m.add(M(x, z));
  // Mistmere motes (added after Emberfall's so old saves keep their collected ones)
  line(Q(-40, 0), Q(-28, 4), 5);
  line(Q(-20, 16), Q(-2, 27), 6); line(Q(-22, -8), Q(-2, -29), 7);
  ring(Q(0, 0, 0).setY(G.MIST_Y - 6.2), 9, 12);                      // down in the dry lake bed
  ring(P('mist', 0, 0, 1.3), 1.8, 4);
  arc(G.seeds[0].pos.clone().setY(G.seeds[0].pos.y + 3), P('ledge', -4, 0, 2), 7, 3); ring(P('ledge', 0, 0, 1.3), 3.6, 8);
  arc(Q(-9, 9, 7), P('mist', 0, 0, 3), 5, 2);
  for (const [x, z] of [[30, 24], [36, -4], [-34, -22], [10, 38], [-14, -38], [38, 16], [-36, 18]]) m.add(Q(x, z));
  // Hushpeak motes: a trail from the dock, then arcs from each pad to the next tier
  line(P('hush', -30, 0, 1.1), P('hush', -16, -2, 1.1), 5);
  arc(G.seeds[4].pos.clone().setY(G.seeds[4].pos.y + 5), P('h1', 0, 0, 2), 4, 2.5);
  for (let k = 0; k < 4; k++) arc(G.seeds[5 + k].pos.clone().setY(G.seeds[5 + k].pos.y + 5), k < 3 ? P(T[k + 1].id, 0, 0, 2) : P('arena', T[3].lx * 0.55 / islandScale('arena'), T[3].lz * 0.55 / islandScale('arena'), 2), 4, 2.5);
  for (const [x, z] of [[24, 6], [-6, 26], [16, -20], [-20, -22], [28, -14]]) m.add(P('hush', x, z, 1.1));
  // Galecrest and Duskmoor motes (always appended after older ones, so saves keep their collected motes)
  line(P('gale', 36, 0, 1.1), P('gale', 12, 0, 1.1), 6);
  for (const [v, n] of [[G.vents[0], 5], [G.vents[1], 5], [G.vents[2], 8]]) for (let i = 0; i < n; i++) m.add(v3.set(v.pos.x, v.pos.y + 3 + i * (v.h - 3) / n, v.pos.z)); // up each column of air
  arc(P('gc1', 4, 0, 14), P('gc2', -4, 0, 3), 7, 1); CRESTS.forEach((c) => ring(P(c.id, 0, 0, 1.3), 3.6, 5));
  for (const [x, z] of [[-28, -6], [-22, 24], [30, -18], [26, 24], [-6, 30], [-32, 10]]) m.add(P('gale', x, z, 1.1));
  G.lanterns.forEach((l) => m.add(l.pos.clone().setY(l.pos.y + 1.2))); G.pyres.forEach((b) => ring(b.pos.clone().setY(b.pos.y + 1.3), 3.4, 5));
  for (const [x, z] of [[-34, -4], [36, 4], [-20, 28], [24, 30], [8, 38], [-36, 20], [14, -34]]) m.add(P('dusk', x, z, 1.1));
  // wind road motes: up each vent and along the glide to the next islet
  for (const r of ROADS) for (let k = 0; k < r.islets.length - 1; k++) { const v = G.roadVents.find((x) => x.road === r && Math.hypot(x.pos.x - r.islets[k].cx, x.pos.z - r.islets[k].cz) < 3), nx = r.islets[k + 1]; arc(v.pos.clone().setY(v.pos.y + 13), new THREE.Vector3(nx.cx, groundAt(nx.cx, nx.cz, nx.cy + 5) + 2.2, nx.cz), 5, 3); }
  // Sparklings: 46 lost baby wisps. Each sits somewhere that takes a spell, a combination or a risk to reach.
  const off = (id, dx, dz, up) => { const q = P(id, 0, 0), k = islandScale(id); return new THREE.Vector3(q.x + dx * k, q.y + up, q.z + dz * k); }; // offsets grow with the isle
  const SP = {
    home: [off('home', -2.4, -3.4, 15.6), off('home', 0, -28, -2.6), off('home', 41, 10, 2.5), P('home', -10.8, -6.2, 1.2), P('home', 7, -5, 6.7), P('home', 2, 4, 17)],
    main: [P('perch', -4, 3, 1.2), P('main', -14, 30, 10.5), P('main', 2.5, -40, 5), P('main', 24, 12, 8.5), P('step2', 0, 0, 1.3), off('perch', -15, 1, 2.5), P('main', -26, -8, 10), P('main', 18.5, 31.5, 1.2)],
    mist: [P('ledge', 3.4, -3, 1.2), P('mist', 0, 0, 7.5), off('mist', 10, -8, 0.7), P('mist', 39, 15, 1.2), G.seeds[2].pos.clone().setY(G.seeds[2].pos.y + 15.5), off('mist', 2, 51, 2), P('mist', -20, 26, 8.5), P('mist', 29, -27, 1.2)],
    gale: [P('gc2', 3.5, -3, 1.2), off('gale', -7, -9, 17), P('gale', 24, 8, 9), off('gale', 2, -19, 21), P('gc3', -3.4, 2, 1.2), off('gale', -49, 4, 2), P('gale', -31, 11, 1.2), P('gale', 0, 0, 8.5)],
    dusk: [P('dusk', -35, 12, 1.2), P('dusk', 35, -13, 1.2), P('dusk', -13, 33, 1.2), P('dusk', 21, 27, 1.2), P('dusk', 0, 33, 9.5), P('dusk', 6, -36, 7.5), P('dusk', -36, -12, 1.2), off('dusk', 4, 50, 2)],
    hush: [P('h2', 3, -3.5, 1.2), P('h4', -3, 3.5, 1.2), P('hush', -24, -9, 1.2), P('arena', 0, 0, 11), P('hush', 30, 2, 1.2), off('hush', 42, -6, 2.5), P('hush', 14, -24, 9), P('arena', 9, 9, 1.2)],
  };
  SP.mist[2].y = G.MIST_Y - 0.85 + 1.0; // just above the lake's surface once it has filled: wade out to it
  G.sparks = []; for (const isle of Object.keys(SP)) SP[isle].forEach((q, i) => G.sparks.push(new Sparkling(isle + i, isle, q, s)));
}

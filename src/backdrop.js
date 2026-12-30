// The backdrop: what you see far away, so the sky is never empty.
//   The sun, low in the sky in the direction the light comes from. It is fading: the Gloam sits over it like an eclipse,
//   a dark disc with a burning ring round it, and the dark shrinks with every sun shard until it burns again (`state.sunEnd`). Its size depends on how close your world is to it.
//   The other worlds as planets, where the star map says they are (seen from here, with the sun as the reference):
//   grey while asleep, in colour once awake, with a ring once their guardian is beaten (the same marks as the orrery).
//   Hidden until found.
//   A ring of far silhouettes round each world, shaped for it (floating isles, mushrooms, crystals, sea stacks, gears,
//   cloud towers...), in two layers of haze taken from the fog colour, so the horizon has depth and tells you where you are.
// Sun and planets are drawn just after the sky and write no depth, so anything in the world covers them.
import * as THREE from 'three';
import { PIECES, hasPiece } from './road.js';
import { mergeGeometries } from 'three/addons/utils/BufferGeometryUtils.js';
import { ISLANDS, LEVEL_OF } from './world.js';
import { WORLDS } from './voyage.js';
import { WORLDS as HALL, KNOWN } from './keepsakes.js';
import { worldOfLevel } from './atlas.js';

let FINE = 1; // how finely the far shapes are cut: Low 0.45, Medium 0.65, High 1
const D = 900; // how far from the camera the sun and planets are drawn
const ELEV = 0.33; // the sun's height in the sky (radians)
const tmp = new THREE.Vector3(), cA = new THREE.Color(), cB = new THREE.Color();

export function radial(stops, n = 128) { const c = document.createElement('canvas'); c.width = c.height = n; const g = c.getContext('2d'), gr = g.createRadialGradient(n / 2, n / 2, 0, n / 2, n / 2, n / 2);
  for (const [t, col] of stops) gr.addColorStop(t, col); g.fillStyle = gr; g.fillRect(0, 0, n, n); const tex = new THREE.CanvasTexture(c); tex.colorSpace = THREE.SRGBColorSpace; return tex; }
function rng(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }

export class Backdrop {
  constructor(G, scene, sky, sunDir) {
    FINE = [0.45, 0.65, 1][G.quality ?? 1];
    this.G = G; this.sky = sky; this.t = 0;
    const h = new THREE.Vector2(sunDir.x, sunDir.z).normalize(); this.azSun = Math.atan2(h.y, h.x);
    this.dir = new THREE.Vector3(Math.cos(this.azSun) * Math.cos(ELEV), Math.sin(ELEV), Math.sin(this.azSun) * Math.cos(ELEV));
    sky.material.uniforms.uSun.value.copy(this.dir);
    const early = (m, ro) => { m.renderOrder = ro; m.frustumCulled = false; m.userData.global = true; scene.add(m); return m; };
    // ----- the sun: a disc with a soft rim and a corona -----
    const blendOver = { transparent: false, blending: THREE.CustomBlending, blendSrc: THREE.SrcAlphaFactor, blendDst: THREE.OneMinusSrcAlphaFactor, depthWrite: false, fog: false };
    this.corona = early(new THREE.Mesh(new THREE.PlaneGeometry(1, 1), new THREE.MeshBasicMaterial({ map: radial([[0, 'rgba(255,255,255,1)'], [0.25, 'rgba(255,255,255,0.45)'], [0.6, 'rgba(255,255,255,0.12)'], [1, 'rgba(255,255,255,0)']]), transparent: false, blending: THREE.AdditiveBlending, depthWrite: false, fog: false })), -9);
    this.disc = early(new THREE.Mesh(new THREE.PlaneGeometry(1, 1), new THREE.MeshBasicMaterial({ map: radial([[0, 'rgba(255,255,255,1)'], [0.62, 'rgba(235,235,235,1)'], [0.8, 'rgba(200,200,200,1)'], [0.86, 'rgba(255,255,255,0)'], [1, 'rgba(255,255,255,0)']]), ...blendOver })), -8);
    this.gloam = early(new THREE.Mesh(new THREE.PlaneGeometry(1, 1), new THREE.MeshBasicMaterial({ map: radial([[0, 'rgba(255,255,255,1)'], [0.7, 'rgba(255,255,255,0.97)'], [0.92, 'rgba(255,255,255,0.5)'], [1, 'rgba(255,255,255,0)']]), color: 0x221630, ...blendOver })), -7.9);
    // the sun is broken: a wedge of it for each piece you have, over the dark that is left (road.js). In the opening they fly apart.
    this.wedges = PIECES.map((q, i) => { const N = PIECES.length, a0 = (i + 0.08) / N * 6.28318, a1 = (i + 0.92) / N * 6.28318, r = 0.44, geo = new THREE.BufferGeometry(), pos = [], pt = (a, k) => [Math.cos(a) * k, Math.sin(a) * k, 0], am = (a0 + a1) / 2, rim = r * (0.97 + 0.05 * Math.sin(i * 5.3)); pos.push(...pt(am, 0.05 + 0.03 * Math.sin(i * 7.1)), ...pt(a0, r), ...pt(am, rim), ...pt(am, 0.05 + 0.03 * Math.sin(i * 7.1)), ...pt(am, rim), ...pt(a1, r)); geo.setAttribute('position', new THREE.BufferAttribute(new Float32Array(pos), 3));
      const m = early(new THREE.Mesh(geo, new THREE.MeshBasicMaterial({ color: 0xffd98a, side: THREE.DoubleSide, depthWrite: false, fog: false })), -7.8); m.userData.crisp = true; return { q, m, a: am }; });
    // ----- the planets -----
    this.mapPos = (id) => { if (id === 'sun') return new THREE.Vector2(0, 0); const w = WORLDS.find((x) => x.id === id); return new THREE.Vector2(Math.cos(w.a) * w.r, Math.sin(w.a) * w.r); };
    const glowTex = radial([[0, 'rgba(255,255,255,0.8)'], [0.35, 'rgba(255,255,255,0.25)'], [1, 'rgba(255,255,255,0)']]);
    this.planets = WORLDS.map((w, i) => { const g = new THREE.Group(); g.userData.global = true; scene.add(g);
      const mat = new THREE.MeshLambertMaterial({ color: w.col, emissive: 0x000000, fog: false, depthWrite: false }), ball = new THREE.Mesh(new THREE.SphereGeometry(1, 24, 16), mat); ball.renderOrder = -7; ball.frustumCulled = false; g.add(ball);
      const halo = new THREE.Mesh(new THREE.PlaneGeometry(1, 1), new THREE.MeshBasicMaterial({ map: glowTex, color: w.col, transparent: false, blending: THREE.AdditiveBlending, depthWrite: false, fog: false })); halo.renderOrder = -8; halo.frustumCulled = false; g.add(halo);
      const ring = new THREE.Mesh(new THREE.RingGeometry(1.5, 1.9, 48), new THREE.MeshBasicMaterial({ color: 0xffe0a0, side: THREE.DoubleSide, depthWrite: false, fog: false })); ring.renderOrder = -6; ring.frustumCulled = false; ring.rotation.x = 1.2 + (i % 3) * 0.15; g.add(ring);
      return { w, g, ball, mat, halo, ring, elev: 0.12 + 0.2 * rng(31 + i * 17)(), hall: HALL.find((x) => x.id === w.id) }; });
    // ----- the silhouettes round each world -----
    const groups = {}; for (const isl of ISLANDS) { const wid = worldOfLevel(LEVEL_OF(isl.id)); (groups[wid] ??= []).push(isl); }
    this.make = {}; this.ring = []; let seed = 7;
    for (const [wid, isls] of Object.entries(groups)) {
      let x0 = 1e9, x1 = -1e9, z0 = 1e9, z1 = -1e9, y = 0; for (const i of isls) { x0 = Math.min(x0, i.cx); x1 = Math.max(x1, i.cx); z0 = Math.min(z0, i.cz); z1 = Math.max(z1, i.cz); y += i.cy; }
      const C = new THREE.Vector3((x0 + x1) / 2, y / isls.length, (z0 + z1) / 2); let ext = 0; for (const i of isls) ext = Math.max(ext, Math.hypot(i.cx - C.x, i.cz - C.z) + i.R * (i.S || 1));
      const inner = ext + 240, outer = Math.min(inner + 320, 1420 - ext);
      this.make[wid] = ((sd) => () => { // built when you come to a world and dropped when you leave it, so only one horizon is ever in memory
        const layer = (k, n, r0, r1, s0, s1, seed) => { const R = rng(seed), parts = [];
          for (let j = 0; j < n; j++) { const a = (j + R() * 0.7) / n * Math.PI * 2, d = r0 + R() * (r1 - r0), sc = s0 + R() * (s1 - s0); shape(wid, parts, C.x + Math.cos(a) * d, C.y - 20 + R() * 50, C.z + Math.sin(a) * d, sc, R); }
          const geo = mergeGeometries(parts, false); parts.forEach((p) => p.dispose());
          const nrm = geo.attributes.normal, pos = geo.attributes.position, own = geo.attributes.aFar, col = new Float32Array(pos.count * 3), L = new THREE.Vector3(this.dir.x, 0.75, this.dir.z).normalize();
          for (let v = 0; v < pos.count; v++) { const lit = nrm.getX(v) * L.x + nrm.getY(v) * L.y + nrm.getZ(v) * L.z, up = Math.max(0, nrm.getY(v)), c = (0.8 + 0.3 * lit + 0.1 * up) * own.getY(v), haze = Math.min(1, Math.max(0, own.getX(v))) ** 1.3 * (own.getX(v) > 0.8 ? 1 : 0.9), q = c + (1 / k - c) * haze; col[v * 3] = q * (1 + 0.05 * lit); col[v * 3 + 1] = q; col[v * 3 + 2] = q * (1 - 0.05 * lit); } // the sunny side is warmer, and the feet sink into the haze
          geo.setAttribute('color', new THREE.BufferAttribute(col, 3)); geo.deleteAttribute('aFar');
          const m = new THREE.Mesh(geo, new THREE.MeshBasicMaterial({ vertexColors: true, fog: false })); m.userData.global = true; m.frustumCulled = false; m.userData.k = k; scene.add(m); return m; };
        return [layer(0.6, 9, inner, inner + (outer - inner) * 0.4, 22, 42, sd + 101), layer(0.8, 12, inner + (outer - inner) * 0.55, outer, 34, 70, sd + 202)]; })(seed); seed += 202;
    }
    this.world = null;
  }
  update(dt) {
    const G = this.G, s = G.state, cam = G.camera; if (!cam) return; this.t += dt; const wid = worldOfLevel(G.level);
    // the silhouettes of this world only, tinted from the fog
    if (wid !== this.world) { for (const m of this.ring) { m.removeFromParent(); m.geometry.dispose(); m.material.dispose(); } this.ring = this.make[wid]?.() || []; this.world = wid; }
    const fog = G.scene.fog.color, sailing = G.dawn?.reach.on; for (const m of this.ring) m.visible = !sailing; for (const m of this.ring) m.material.color.copy(fog).multiplyScalar(m.userData.k * (wid === 'storm' ? 1.35 : 1));
    // the sun: from your world it sits where the light comes from; it brightens with every shard
    const here = this.mapPos(wid === 'sun' ? 'sun' : WORLDS.some((w) => w.id === wid) ? wid : 'wisp'), bs = Math.atan2(-here.y, -here.x), dSun = Math.max(here.length(), 10);
    const lit = s.sunEnd || s.sun?.given ? 1 : G.opening?.day ? 0.22 + 0.7 * G.opening.day : 0.22 + 0.42 * Math.min(1, (G.missions?.count?.() || 0) / 14), op = G.opening?.playing && G.opening.stage === 'before' ? G.opening : null, whole = lit === 1 || !!op && op.apart === 0, pulse = lit < 1 ? 1 + Math.sin(this.t * 1.1) * 0.06 * (1 - lit) : 1;
    const onSun = wid === 'sun'; this.disc.visible = this.corona.visible = !onSun; this.gloam.visible = !onSun && lit < 1; if (onSun) for (const w of this.wedges) w.m.visible = false;
    if (!onSun) { const r = Math.min(90, Math.max(30, 2600 / dSun)); this.disc.position.copy(cam.position).addScaledVector(this.dir, D + 20); this.corona.position.copy(this.disc.position);
      this.disc.quaternion.copy(cam.quaternion); this.corona.quaternion.copy(cam.quaternion); this.disc.scale.setScalar(r * 2); this.corona.scale.setScalar(r * (5 + 5 * lit) * pulse); this.gloam.position.copy(cam.position).addScaledVector(this.dir, D + 10); this.gloam.quaternion.copy(cam.quaternion); this.gloam.scale.setScalar(r * 2 * Math.max(0, 0.86 - 0.5 * lit) * (2 - pulse));
      this.disc.material.color.copy(cA.set(0xff7a3a).lerp(cB.set(0xffc870), Math.min(1, lit * 1.3)).lerp(cB.set(0xfff4d8), Math.max(0, lit - 0.6) * 2.5)).multiplyScalar(pulse);
      if (!whole) this.disc.material.color.multiplyScalar(op ? 0.25 : 0.3); if (whole) this.gloam.visible = false;
      for (const w of this.wedges) { const on = !whole && (op ? op.apart < 1 : hasPiece(s, w.q)); w.m.visible = on; if (!on) continue; const k = op ? op.apart : 0, sz = r * 2; w.m.position.copy(this.disc.position); w.m.quaternion.copy(cam.quaternion); w.m.scale.setScalar(sz * (1 - k * 0.6)); tmp.set(Math.cos(w.a), Math.sin(w.a), 0).applyQuaternion(cam.quaternion); w.m.position.addScaledVector(tmp, sz * (0.01 + k * 1.5)); w.m.material.color.setRGB(1.05 * pulse, 0.86 * pulse, 0.5 * pulse); }
      this.corona.material.color.copy(cA.set(0x8a3018).lerp(cB.set(0xffb050), lit)).multiplyScalar(0.25 + 0.55 * lit); }
    this.sky.material.uniforms.uSunK && (this.sky.material.uniforms.uSunK.value = onSun ? 0 : lit);
    // the planets
    const wonderPlanet = G.wonders?.planet?.visible;
    for (const p of this.planets) { const id = p.w.id, show = id !== wid && (KNOWN[id] ? KNOWN[id](s) : !!s.wonders?.[id]) && !(id === 'cinder' && wonderPlanet); p.g.visible = show; if (!show) continue;
      const q = this.mapPos(id), bj = Math.atan2(q.y - here.y, q.x - here.x), dist = Math.max(8, q.distanceTo(here)), az = this.azSun + (bj - bs), el = p.elev;
      tmp.set(Math.cos(az) * Math.cos(el), Math.sin(el), Math.sin(az) * Math.cos(el)); p.g.position.copy(cam.position).addScaledVector(tmp, D); const r = Math.min(34, Math.max(7, p.w.size * 520 / dist)); p.g.scale.setScalar(r);
      p.halo.quaternion.copy(cam.quaternion); p.halo.scale.setScalar(4.2);
      const awake = !!p.hall?.awake?.(s), beaten = !!p.hall?.guard?.(s);
      p.mat.color.set(p.w.col); if (!awake) p.mat.color.lerp(cB.set(0xc8d0e0), 0.6); p.mat.emissive.copy(p.mat.color).multiplyScalar(awake ? 0.35 : 0.45); p.halo.visible = true; p.halo.material.color.copy(p.mat.color).multiplyScalar(awake ? 1 : 0.3); p.ring.visible = beaten || !!(p.w.ring && awake);
      p.ball.rotation.y += dt * 0.05; }
  }
}

// Smooth noise in space, about -1 to 1.
const H3 = (x, y, z) => { const s = Math.sin(x * 127.1 + y * 311.7 + z * 74.7) * 43758.5453; return s - Math.floor(s); }, ease = (t) => t * t * (3 - 2 * t);
function noise(x, y, z) { const i = Math.floor(x), j = Math.floor(y), k = Math.floor(z), u = ease(x - i), v = ease(y - j), w = ease(z - k), m = (a, b, t) => a + (b - a) * t;
  return m(m(m(H3(i, j, k), H3(i + 1, j, k), u), m(H3(i, j + 1, k), H3(i + 1, j + 1, k), u), v), m(m(H3(i, j, k + 1), H3(i + 1, j, k + 1), u), m(H3(i, j + 1, k + 1), H3(i + 1, j + 1, k + 1), u), v), w) * 2 - 1; }
// A floating rock: a rolling top with a broken rim, and an underside that hangs down in several points.
function rock(r, up, down, seed) {
  const N = Math.round(44 * FINE), pos = [], idx = [], ring = (a, f, k) => noise(Math.cos(a) * f + seed, Math.sin(a) * f, k), rim = (a) => r * (1 + 0.2 * ring(a, 1.6, 3) + 0.1 * ring(a, 5, 8)), top = [0, 0.3, 0.55, 0.78, 0.92, 1];
  const low = [[0.03, 1.03], [0.1, 0.97], [0.17, 0.98], [0.26, 0.82], [0.36, 0.76], [0.47, 0.56], [0.6, 0.43], [0.74, 0.25], [0.88, 0.12], [1, 0.02]]; // cliffs in broken steps
  const tips = [0, 1, 2, 3].map((k) => { const a = k * 1.7 + seed, d = 0.3 + 0.32 * H3(k, seed, 1); return [Math.cos(a) * d, Math.sin(a) * d, 0.55 + 0.6 * H3(seed, k, 2)]; }); // where it hangs lowest
  for (const t of top) for (let i = 0; i < N; i++) { const a = i / N * 6.283185, d = rim(a) * t, x = Math.cos(a) * d, z = Math.sin(a) * d; pos.push(x, up * (1 - t * t) * (0.7 + 0.9 * noise(x / r * 2.4 + seed, z / r * 2.4, 1)) + up * 0.35 * ring(a, 2.5, 5) * t, z); }
  for (const [t, w] of low) for (let i = 0; i < N; i++) { const a = i / N * 6.283185, c = Math.cos(a), s = Math.sin(a), k = w * (1 + 0.26 * noise(c * 2.8 + seed, s * 2.8, t * 5) + 0.12 * noise(c * 6 + seed, s * 6, t * 9)), x = c * k, z = s * k; let hang = 0; for (const [px, pz, h] of tips) hang = Math.max(hang, h * Math.max(0, 1 - Math.hypot(x - px, z - pz) / 0.55)); pos.push(x * rim(a), -down * (t * 0.62 + hang * 0.75 * ease(Math.min(1, t * 1.6)) + 0.05 * noise(c * 5, s * 5 + seed, t * 6)), z * rim(a)); }
  const M = top.length + low.length; for (let j = 0; j + 1 < M; j++) for (let i = 0; i < N; i++) { const p = j * N + i, n = j * N + (i + 1) % N; idx.push(p, n, n + N, p, n + N, p + N); }
  const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setIndex(idx); g.computeVertexNormals(); return g;
}
// The plain shape with enough points to wear, worn: weathered stone, or a soft crown (`leaf`).
function worn(geo, leaf) {
  const p = geo.parameters || {}, T = geo.type; let g = geo, amp = 0.1, size = 1;
  if (T === 'CylinderGeometry' || T === 'ConeGeometry') { const rt = p.radiusTop ?? 0, rb = p.radiusBottom ?? p.radius, R = Math.max(rt, rb), big = p.radialSegments > 4; g = new THREE.CylinderGeometry(Math.max(rt, R * 0.03), Math.max(rb, R * 0.03), p.height, big ? Math.max(8, Math.round(18 * FINE)) : 6, Math.min(12, Math.max(3, Math.round(p.height / R * 2.5 * FINE)))); size = R; amp = big ? 0.13 : 0; }
  else if (T === 'SphereGeometry') { g = new THREE.SphereGeometry(p.radius, Math.round(18 * FINE), Math.round(11 * FINE), p.phiStart, p.phiLength, p.thetaStart, p.thetaLength); size = p.radius; amp = leaf ? 0.16 : 0.05; }
  else if (T === 'DodecahedronGeometry' || T === 'IcosahedronGeometry') { g = new THREE.SphereGeometry(p.radius, Math.round(18 * FINE), Math.round(12 * FINE)); size = p.radius; amp = 0.17; }
  else if (T === 'TorusGeometry') { g = new THREE.TorusGeometry(p.radius, p.tube, 8, 30, p.arc); size = p.tube; amp = 0.1; }
  else if (T === 'BoxGeometry') return geo;
  if (g !== geo) { geo.computeBoundingBox(); g.computeBoundingBox(); const a = geo.boundingBox, b = g.boundingBox; g.scale(1, (a.max.y - a.min.y) / (b.max.y - b.min.y), 1); geo.dispose(); } // keep a squashed dome squashed
  const q = g.attributes.position, o = H3(size, p.height || 1, 1) * 50; if (amp) for (let i = 0; i < q.count; i++) { const x = q.getX(i), y = q.getY(i), z = q.getZ(i), f = 1.7 / size, n = noise(x * f + o, y * f * 0.7, z * f) + 0.5 * noise(x * f * 2.4, y * f * 2.4 + o, z * f * 2.4), l = Math.hypot(x, z) || 1; q.setXYZ(i, x + x / l * n * amp * size, y + (leaf ? n * amp * size * 0.7 : 0), z + z / l * n * amp * size); }
  g.computeVertexNormals(); const N = g.attributes.normal, w = (T === 'TorusGeometry' ? 0 : g.parameters.radialSegments || g.parameters.widthSegments); if (w) for (let i = 0; i + w < N.count && i < (w + 1) * ((g.parameters.heightSegments || 1) + 1); i += w + 1) { const x = N.getX(i) + N.getX(i + w), y = N.getY(i) + N.getY(i + w), z = N.getZ(i) + N.getZ(i + w), l = Math.hypot(x, y, z) || 1; N.setXYZ(i, x / l, y / l, z / l); N.setXYZ(i + w, x / l, y / l, z / l); }
  return g;
}

// A crystal: six clean faces and a point, never worn.
function crystal(r, h, tip) { const g = mergeGeometries([new THREE.CylinderGeometry(r, r * 0.8, h, 6).toNonIndexed(), new THREE.ConeGeometry(r, tip, 6).translate(0, h / 2 + tip / 2, 0).toNonIndexed()]); g.computeVertexNormals(); g.setIndex([...Array(g.attributes.position.count).keys()]); return g; }
// A butte of layered stone: steep bands between ledges, with rubble fallen round its foot.
function butte(r, h, seed) { const g = new THREE.CylinderGeometry(1, 1, h, 30, 16), p = g.attributes.position; for (let i = 0; i < p.count; i++) { const x = p.getX(i), y = p.getY(i), z = p.getZ(i), t = y / h + 0.5, l = Math.hypot(x, z); if (l < 0.01) continue; const c = x / l, s = z / l, b = t * 4 + 0.7 * noise(c * 1.5 + seed, s * 1.5, 1), n = Math.floor(b), f = ease(Math.min(1, Math.max(0, (b - n - 0.7) / 0.3))), w = 1.25 - 0.17 * (n + f) + 0.5 * Math.max(0, 0.3 - t), k = r * w * (1 + 0.17 * noise(c * 1.7 + seed, s * 1.7, n) + 0.08 * noise(c * 6, s * 6 + seed, t * 3)); p.setXYZ(i, c * k, y + (t > 0.99 ? h * 0.03 * noise(c * 2, s * 2, seed) : 0), s * k); } g.computeVertexNormals(); return g; }

// One far shape for a world at (x, y, z) with scale sc. Each world gets its own kind of horizon.
function shape(wid, parts, x, y, z, sc, R) {
  const put = (geo, px, py, pz, rx = 0, rz = 0, ry = 0) => { geo.rotateX(rx); geo.rotateZ(rz); geo.rotateY(ry); geo.translate(px, py, pz); const p = geo.attributes.position, a = new Float32Array(p.count * 2); geo.computeBoundingBox(); const feet = stands ? Math.max(12, -geo.boundingBox.min.y) : sc * 1.6; for (let i = 0; i < p.count; i++) { a[i * 2] = stands ? 1.15 - (p.getY(i) + feet) / feet : -p.getY(i) / feet; a[i * 2 + 1] = shade; } // how far below the top of the land (haze), and its own shade
    geo.setAttribute('aFar', new THREE.BufferAttribute(a, 2)); geo.deleteAttribute('uv'); geo.translate(x, y, z); parts.push(geo); };
  const stands = ['cap', 'prism', 'rime', 'cinder', 'dune', 'tide', 'bub', 'echo'].includes(wid); let shade = 1; const add = (geo, ...at) => { const p = geo.parameters; if (geo.type === 'CylinderGeometry' && p.radiusTop > p.radiusBottom * 1.8 && p.radiusTop > sc * 0.5) { geo.dispose(); shade = 0.92; put(rock(p.radiusTop * 1.12, sc * 0.1, sc * 1.25, R() * 90), at[0], at[1] + p.height / 2, at[2]); shade = 1; return; } put(worn(geo), ...at); };
  const crown = (r, px, py, pz) => { shade = 0.84; put(worn(new THREE.SphereGeometry(r, 8, 6), true), px, py, pz); shade = 1; }, pine = (r, h, px, py, pz) => { shade = 0.84; for (let j = 0; j < 3; j++) put(worn(new THREE.ConeGeometry(r * (1 - j * 0.24), h * 0.5, 8)), px, py + h * (0.25 + j * 0.24), pz); shade = 1; };
  const isle = (trees) => { const sd = R() * 90; put(rock(sc, sc * 0.2, sc * (1 + R() * 0.7), sd), 0, 0, 0); // a floating isle, now and then with a small one beside it
    if (R() < 0.6) { const a = R() * 6.283, r = sc * (0.16 + R() * 0.14); put(rock(r, r * 0.3, r * 1.6, sd + 5), Math.cos(a) * sc * 1.45, sc * (R() - 0.6) * 0.7, Math.sin(a) * sc * 1.45); }
    if (trees && R() < 0.6) { const h = sc * (0.35 + R() * 0.35), a = R() * 6.283; shade = 0.94; put(worn(new THREE.CylinderGeometry(sc * 0.13, sc * 0.3, h, 8)), Math.cos(a) * sc * 0.4, sc * 0.05 + h / 2, Math.sin(a) * sc * 0.4); shade = 1; }
    for (let k = 0; k < trees * 3; k++) { const a = R() * 6.283, d = R() * sc * 0.75, h = sc * (0.24 + R() * 0.24), px = Math.cos(a) * d, pz = Math.sin(a) * d, py = sc * 0.13 * (1 - (d / sc) ** 2); if (R() < 0.45) pine(sc * 0.1, h, px, py, pz); else crown(sc * (0.09 + R() * 0.07), px, py + h * 0.4, pz); } };
  if (wid === 'cap') { const h = sc * (1 + R() * 1.4); for (const [x1, k, q] of R() < 0.65 ? [[0, 1, 1], [0.75, 0.55, 0.6]] : [[0, 1, 1]]) { add(new THREE.CylinderGeometry(sc * 0.13 * q, sc * 0.24 * q, h * k + 60, 9), sc * x1, (h * k - 60) / 2, sc * x1 * 0.4); shade = 0.9; const g = new THREE.SphereGeometry(sc * 0.66 * q, 24, 12, 0, 6.2832, 0, 1.75), p = g.attributes.position; for (let i = 0; i < p.count; i++) if (p.getY(i) < 0) p.setY(i, p.getY(i) * 1.4); g.scale(1, 0.62, 1); g.computeVertexNormals(); put(g, sc * x1, h * k - sc * 0.05, sc * x1 * 0.4); shade = 1; } }
  else if (wid === 'prism') { const n = 4 + Math.floor(R() * 3); for (let k = 0; k < n; k++) { const main = k === 0, h = sc * (main ? 2 + R() : 0.7 + R() * 0.9), r = sc * (main ? 0.17 : 0.07 + R() * 0.07), a = k * 2.4 + R(), d = main ? 0 : sc * (0.2 + R() * 0.2); shade = 0.9 + R() * 0.2; put(crystal(r, h, r * 2.2), Math.cos(a) * d, h / 2 - 30, Math.sin(a) * d, main ? 0 : Math.sin(a) * 0.35, main ? 0.08 : -Math.cos(a) * 0.35); } shade = 1; }
  else if (wid === 'roll') { const h = sc * (0.9 + R() * 0.8); add(new THREE.ConeGeometry(sc * 0.9, h, 8), 0, h / 2 - sc * 0.1, 0); for (let k = 0; k < 2; k++) add(new THREE.DodecahedronGeometry(sc * (0.12 + R() * 0.1), 0), (R() - 0.5) * sc * 1.4, sc * 0.1, (R() - 0.5) * sc * 1.4); isle(1); }
  else if (wid === 'wool') { for (let j = 0; j < 3; j++) { const r = sc * (0.5 + R() * 0.4); add(new THREE.SphereGeometry(r, 9, 6, 0, Math.PI * 2, 0, Math.PI / 2).scale(1, 0.45, 1), (R() - 0.5) * sc * 1.4, -r * 0.1, (R() - 0.5) * sc * 0.6); } add(new THREE.CylinderGeometry(sc * 1.1, sc * 0.2, sc * 1.2 + 40, 9), 0, -sc * 0.6 - 20, 0); }
  else if (wid === 'gliss') { add(new THREE.CylinderGeometry(sc * 0.9, sc * 0.95, sc * 0.08, 14), 0, sc * 0.04, 0); add(new THREE.ConeGeometry(sc * 0.08, sc * 0.6, 6), sc * 0.3, sc * 0.3, -sc * 0.1); for (let k = 0; k < 5; k++) { const b = sc * (0.08 + R() * 0.06); add(new THREE.BoxGeometry(b, b, b), (R() - 0.5) * sc * 1.2, b / 2 + sc * 0.08, (R() - 0.5) * sc * 0.8); } add(new THREE.CylinderGeometry(sc * 1.0, sc * 0.3, sc * 1.1 + 40, 8), 0, -sc * 0.55 - 20, 0); } // a frozen mere with a needle and blocks of ice
  else if (wid === 'mum') { add(new THREE.CylinderGeometry(sc * 0.35, sc * 0.38, sc * 0.4, 12), sc * 0.3, sc * 0.2, 0); for (let k = 0; k < 4; k++) { const h = sc * (0.4 + R() * 0.3); add(new THREE.CylinderGeometry(sc * 0.015, sc * 0.02, h, 4), (R() - 0.5) * sc * 1.4, h / 2, (R() - 0.5) * sc * 0.8); } add(new THREE.ConeGeometry(sc * 0.09, sc * 0.55, 5), -sc * 0.45, sc * 0.27, sc * 0.2); add(new THREE.CylinderGeometry(sc * 1.0, sc * 0.3, sc * 1.1 + 40, 8), 0, -sc * 0.55 - 20, 0); } // the round court, maypoles and the tor on a green rock
  else if (wid === 'span') { for (let k = 0; k < 3; k++) { const h = sc * (0.5 + R() * 0.6), x = (R() - 0.5) * sc * 1.4, z = (R() - 0.5) * sc * 0.8; add(new THREE.CylinderGeometry(sc * 0.12, sc * 0.2, h, 6), x, h / 2, z); add(new THREE.BoxGeometry(sc * 0.03, sc * 0.03, sc * 1.2), x, h + sc * 0.08, z); } add(new THREE.CylinderGeometry(sc * 1.0, sc * 0.3, sc * 1.1 + 40, 8), 0, -sc * 0.55 - 20, 0); } // crags and towers on a rock
  else if (wid === 'sway') { for (let k = 0; k < 4; k++) { const h = sc * (0.8 + R() * 0.5), r = sc * (0.05 + R() * 0.03), x = (R() - 0.5) * sc * 1.3, z = (R() - 0.5) * sc * 0.8; add(new THREE.CylinderGeometry(r * 0.6, r, h, 8), x, h / 2, z); const cr = sc * (0.2 + R() * 0.08); crown(cr, x, h, z); crown(cr * 0.7, x + cr * 0.8, h - cr * 0.3, z); crown(cr * 0.7, x - cr * 0.7, h - cr * 0.2, z + cr * 0.4); } add(new THREE.CylinderGeometry(sc * 1.0, sc * 0.25, sc * 1.1 + 40, 9), 0, -sc * 0.55 - 20, 0); } // great trees on a rock
  else if (wid === 'slip') { for (let k = 0; k < 3; k++) { const h = sc * (0.35 + R() * 0.3), r = sc * (0.16 + R() * 0.08), x = (R() - 0.5) * sc * 1.2, z = (R() - 0.5) * sc * 0.8; add(new THREE.CylinderGeometry(r * 0.35, r, h, 10), x, h / 2, z); add(new THREE.CylinderGeometry(r * 0.22, r * 0.3, h * 0.5, 8), x, h * 1.2, z); } add(new THREE.CylinderGeometry(sc * 1.0, sc * 0.25, sc * 1.1 + 40, 9), 0, -sc * 0.55 - 20, 0); } // bottle kilns on a mesa
  else if (wid === 'lode') { for (let k = 0; k < 4; k++) { const h = sc * (0.5 + R() * 0.7), w = sc * (0.12 + R() * 0.08); add(new THREE.BoxGeometry(w, h, w * 0.7), (R() - 0.5) * sc * 1.3, h / 2 - sc * 0.05, (R() - 0.5) * sc * 0.8, 0, (R() - 0.5) * 0.25, R() * 3); } add(new THREE.CylinderGeometry(sc * 1.0, sc * 0.2, sc * 1.1 + 40, 9), 0, -sc * 0.55 - 20, 0); }
  else if (wid === 'trun') { const h1 = sc * (0.5 + R() * 0.3); isle(1); add(new THREE.CylinderGeometry(sc * 0.3, sc * 0.55, h1, 7), -sc * 0.15, h1 / 2, 0); for (let k = 0; k < 2; k++) { const w = sc * (0.6 + R() * 0.4); add(new THREE.BoxGeometry(w, sc * 0.06, sc * 0.08), (R() - 0.5) * sc * 0.6, h1 * (0.3 + R() * 0.4), (R() - 0.5) * sc * 0.6, 0, R() * 3); } }
  else if (wid === 'weir') { const h1 = sc * (0.5 + R() * 0.4); add(new THREE.CylinderGeometry(sc * 0.9, sc, h1, 9), 0, h1 / 2, 0); add(new THREE.CylinderGeometry(sc * 0.5, sc * 0.6, h1 * 0.8, 9), (R() - 0.5) * sc * 0.3, h1 * 1.4, (R() - 0.5) * sc * 0.3); add(new THREE.CylinderGeometry(sc * 0.95, sc * 0.2, sc * 1.2 + 40, 9), 0, -sc * 0.6 - 20, 0); }
  else if (wid === 'tind') { isle(0); for (let k = 0; k < 4; k++) { const a = R() * 6.283, d = sc * R() * 0.5; add(new THREE.ConeGeometry(sc * (0.08 + R() * 0.06), sc * (0.2 + R() * 0.25), 5), Math.cos(a) * d, sc * 0.3, Math.sin(a) * d); } }
  else if (wid === 'year') { isle(0); for (let k = 0; k < 5; k++) { const a = R() * 6.283, d = sc * R() * 0.6, h = sc * (0.25 + R() * 0.3); add(new THREE.CylinderGeometry(sc * 0.03, sc * 0.05, h, 5), Math.cos(a) * d, sc * 0.18 + h / 2, Math.sin(a) * d); crown(sc * (0.12 + R() * 0.07), Math.cos(a) * d, sc * 0.18 + h, Math.sin(a) * d); } } // round-crowned trees
  else if (wid === 'ring') { isle(1); for (let k = 0; k < 3; k++) { const a = R() * 6.283, d = sc * (0.1 + R() * 0.5), h = sc * (0.3 + R() * 0.4); add(new THREE.BoxGeometry(sc * 0.12, h, sc * 0.08), Math.cos(a) * d, sc * 0.18 + h / 2, Math.sin(a) * d); }
    if (R() < 0.7) add(new THREE.TorusGeometry(sc * 0.32, sc * 0.07, 5, 14), (R() - 0.5) * sc * 0.6, sc * 0.5, (R() - 0.5) * sc * 0.6, 0, 0, R() * 3); }
  else if (wid === 'tee') { isle(1); if (R() < 0.6) { const h = sc * (0.8 + R() * 0.5), a = R() * 6.283; add(new THREE.CylinderGeometry(sc * 0.07, sc * 0.12, h, 6), sc * 0.2, sc * 0.18 + h / 2, 0); for (let k = 0; k < 2; k++) add(new THREE.BoxGeometry(sc * 0.06, h * 0.9, sc * 0.02), sc * 0.2, sc * 0.18 + h * 0.92, sc * 0.1, 0, k * Math.PI / 2 + a, 0); } }
  else if (wid === 'tide' || wid === 'bub') { const h = sc * (1 + R() * 1.1) + 60, w = sc * (0.22 + R() * 0.16); put(butte(w, h, R() * 90), 0, h / 2 - 70, 0); if (R() < 0.7) put(butte(w * 0.4, h * 0.72, R() * 90), w * 2.1, h * 0.36 - 70, w * 0.6); if (R() < 0.4) add(new THREE.TorusGeometry(sc * 0.5, sc * 0.13, 6, 14, Math.PI * 0.95), sc * 0.55, h - 74 - sc * 0.55, 0); }
  else if (wid === 'rime') { for (let k = 0; k < 3; k++) { const h = sc * (1.2 + R() * 1.6); add(new THREE.ConeGeometry(sc * (0.4 + R() * 0.3), h, 7), (R() - 0.5) * sc, h / 2 - 25, (R() - 0.5) * sc); } }
  else if (wid === 'cinder') { const h = sc * (0.9 + R() * 0.8); add(new THREE.CylinderGeometry(sc * 0.18, sc * 0.9, h, 9), 0, h / 2 - 30, 0); }
  else if (wid === 'dune') { const h = sc * (0.6 + R() * 0.7), w = sc * (0.5 + R() * 0.4); put(butte(w, h + 45, R() * 90), 0, (h - 45) / 2, 0); if (R() < 0.7) put(butte(sc * 0.15, h * 0.8 + 45, R() * 90), w * 1.9, (h * 0.8 - 45) / 2, 0); }
  else if (wid === 'clock') { if (R() < 0.5) { const g = new THREE.TorusGeometry(sc * 0.7, sc * 0.1, 5, 18); add(g, 0, sc * 0.4, 0, 0, 0, R() * 3); for (let k = 0; k < 8; k++) { const a = k / 8 * 6.283; add(new THREE.BoxGeometry(sc * 0.18, sc * 0.18, sc * 0.12), Math.cos(a) * sc * 0.82, sc * 0.4 + Math.sin(a) * sc * 0.82, 0); } } else isle(2); }
  else if (wid === 'storm') { const L = sc * (0.8 + R() * 0.5); for (let k = 0; k < 26; k++) { const a = R() * 6.283, d = Math.sqrt(R()), tall = (1 - d) ** 0.7 * sc * 1.05, y = tall * R(), r = sc * (0.13 + 0.17 * (1 - d) + 0.05 * R()); shade = 0.9 + 0.12 * y / sc; const g = worn(new THREE.SphereGeometry(r, 9, 6), true), q = g.attributes.position; for (let i = 0; i < q.count; i++) if (q.getY(i) + y < 0) q.setY(i, -y + (q.getY(i) + y) * 0.25); g.computeVertexNormals(); put(g, Math.cos(a) * d * L, y, Math.sin(a) * d * L * 0.7); } shade = 1; } // thunderheads, flat below and heaped above
  else if (wid === 'moon') { put(rock(sc * 0.55, sc * 0.16, sc * 0.5, R() * 90), 0, 0, 0, (R() - 0.5) * 0.5, (R() - 0.5) * 0.5); if (R() < 0.6) put(rock(sc * 0.2, sc * 0.06, sc * 0.22, R() * 90), sc * 0.8, sc * 0.2, 0); }
  else if (wid === 'bloom') { isle(0); for (let k = 0; k < 3; k++) { const h = sc * (0.6 + R() * 0.9), a = R() * 6.283, d = R() * sc * 0.5; add(new THREE.CylinderGeometry(sc * 0.03, sc * 0.05, h, 5), Math.cos(a) * d, sc * 0.16 + h / 2, Math.sin(a) * d); add(new THREE.SphereGeometry(sc * 0.2, 8, 5).scale(1, 0.35, 1), Math.cos(a) * d, sc * 0.16 + h, Math.sin(a) * d); } }
  else if (wid === 'echo') { const h = sc * (1.2 + R()); add(new THREE.CylinderGeometry(sc * 0.2, sc * 0.26, h + 50, 6), -sc * 0.4, (h - 50) / 2, 0); add(new THREE.CylinderGeometry(sc * 0.2, sc * 0.26, h + 50, 6), sc * 0.4, (h - 50) / 2, 0); add(new THREE.BoxGeometry(sc * 1.2, sc * 0.18, sc * 0.3), 0, h, 0); }
  else isle(2 + Math.floor(R() * 3));
}

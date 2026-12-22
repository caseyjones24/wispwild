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
import { mergeGeometries } from 'three/addons/utils/BufferGeometryUtils.js';
import { ISLANDS, LEVEL_OF } from './world.js';
import { WORLDS } from './voyage.js';
import { WORLDS as HALL, KNOWN } from './keepsakes.js';
import { worldOfLevel } from './atlas.js';

const D = 900; // how far from the camera the sun and planets are drawn
const ELEV = 0.33; // the sun's height in the sky (radians)
const tmp = new THREE.Vector3(), cA = new THREE.Color(), cB = new THREE.Color();

function radial(stops) { const c = document.createElement('canvas'); c.width = c.height = 128; const g = c.getContext('2d'), gr = g.createRadialGradient(64, 64, 0, 64, 64, 64);
  for (const [t, col] of stops) gr.addColorStop(t, col); g.fillStyle = gr; g.fillRect(0, 0, 128, 128); const tex = new THREE.CanvasTexture(c); tex.colorSpace = THREE.SRGBColorSpace; return tex; }
function rng(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }

export class Backdrop {
  constructor(G, scene, sky, sunDir) {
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
    this.rings = {}; let seed = 7;
    for (const [wid, isls] of Object.entries(groups)) {
      let x0 = 1e9, x1 = -1e9, z0 = 1e9, z1 = -1e9, y = 0; for (const i of isls) { x0 = Math.min(x0, i.cx); x1 = Math.max(x1, i.cx); z0 = Math.min(z0, i.cz); z1 = Math.max(z1, i.cz); y += i.cy; }
      const C = new THREE.Vector3((x0 + x1) / 2, y / isls.length, (z0 + z1) / 2); let ext = 0; for (const i of isls) ext = Math.max(ext, Math.hypot(i.cx - C.x, i.cz - C.z) + i.R * (i.S || 1));
      const inner = ext + 240, outer = Math.min(inner + 320, 1420 - ext);
      const layer = (k, n, r0, r1, s0, s1) => { const R = rng(seed += 101), parts = [];
        for (let j = 0; j < n; j++) { const a = (j + R() * 0.7) / n * Math.PI * 2, d = r0 + R() * (r1 - r0), sc = s0 + R() * (s1 - s0); shape(wid, parts, C.x + Math.cos(a) * d, C.y - 20 + R() * 50, C.z + Math.sin(a) * d, sc, R); }
        const geo = mergeGeometries(parts.map((p) => p.index ? p.toNonIndexed() : p), false); parts.forEach((p) => p.dispose()); rough(geo, wid === 'storm' ? 0.03 : 0.09); geo.computeVertexNormals();
        const nrm = geo.attributes.normal, pos = geo.attributes.position, col = new Float32Array(pos.count * 3), L = new THREE.Vector3(this.dir.x, 0.6, this.dir.z).normalize(); let ymin = 1e9, ymax = -1e9;
        for (let v = 0; v < pos.count; v++) { ymin = Math.min(ymin, pos.getY(v)); ymax = Math.max(ymax, pos.getY(v)); }
        for (let v = 0; v < pos.count; v++) { const lit = Math.max(0, nrm.getX(v) * L.x + nrm.getY(v) * L.y + nrm.getZ(v) * L.z), lowK = 1 - (pos.getY(v) - ymin) / Math.max(1, ymax - ymin), c = 0.74 + 0.3 * lit + 0.16 * lowK; col[v * 3] = col[v * 3 + 1] = col[v * 3 + 2] = c; }
        geo.setAttribute('color', new THREE.BufferAttribute(col, 3)); geo.deleteAttribute('uv');
        const m = new THREE.Mesh(geo, new THREE.MeshBasicMaterial({ vertexColors: true, fog: false })); m.userData.global = true; m.frustumCulled = false; m.visible = false; m.userData.k = k; scene.add(m); return m; };
      this.rings[wid] = [layer(0.6, 9, inner, inner + (outer - inner) * 0.4, 22, 42), layer(0.8, 12, inner + (outer - inner) * 0.55, outer, 34, 70)];
    }
    this.world = null;
  }
  update(dt) {
    const G = this.G, s = G.state, cam = G.camera; if (!cam) return; this.t += dt; const wid = worldOfLevel(G.level);
    // the silhouettes of this world only, tinted from the fog
    if (wid !== this.world) { for (const [k, r] of Object.entries(this.rings)) for (const m of r) m.visible = k === wid; this.world = wid; }
    const fog = G.scene.fog.color; for (const m of this.rings[wid] || []) m.material.color.copy(fog).multiplyScalar(m.userData.k * (wid === 'storm' ? 1.35 : 1));
    // the sun: from your world it sits where the light comes from; it brightens with every shard
    const here = this.mapPos(wid === 'sun' ? 'sun' : WORLDS.some((w) => w.id === wid) ? wid : 'wisp'), bs = Math.atan2(-here.y, -here.x), dSun = Math.max(here.length(), 10);
    const lit = s.sunEnd || s.sun?.done ? 1 : 0.22 + 0.42 * Math.min(1, (G.missions?.count?.() || 0) / 74), pulse = lit < 1 ? 1 + Math.sin(this.t * 1.1) * 0.06 * (1 - lit) : 1;
    const onSun = wid === 'sun'; this.disc.visible = this.corona.visible = !onSun; this.gloam.visible = !onSun && lit < 1;
    if (!onSun) { const r = Math.min(90, Math.max(30, 2600 / dSun)); this.disc.position.copy(cam.position).addScaledVector(this.dir, D + 20); this.corona.position.copy(this.disc.position);
      this.disc.quaternion.copy(cam.quaternion); this.corona.quaternion.copy(cam.quaternion); this.disc.scale.setScalar(r * 2); this.corona.scale.setScalar(r * (5 + 5 * lit) * pulse); this.gloam.position.copy(cam.position).addScaledVector(this.dir, D + 10); this.gloam.quaternion.copy(cam.quaternion); this.gloam.scale.setScalar(r * 2 * Math.max(0, 0.86 - 0.5 * lit) * (2 - pulse));
      this.disc.material.color.copy(cA.set(0xff7a3a).lerp(cB.set(0xffc870), Math.min(1, lit * 1.3)).lerp(cB.set(0xfff4d8), Math.max(0, lit - 0.6) * 2.5)).multiplyScalar(pulse);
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

// Rough up the merged shapes so they read as rock, not cones: every vertex moves by an amount that depends only on where it
// is, so the copies of one corner move together and no cracks open.
function rough(geo, k) { const p = geo.attributes.position, h = (x, y, z) => { const s = Math.sin(x * 12.9898 + y * 78.233 + z * 37.719) * 43758.5453; return s - Math.floor(s) - 0.5; };
  for (let v = 0; v < p.count; v++) { const x = p.getX(v), y = p.getY(v), z = p.getZ(v), q = [Math.round(x * 2) / 2, Math.round(y * 2) / 2, Math.round(z * 2) / 2], a = h(q[0], q[1], q[2]) * 2, b = h(q[2], q[0], q[1]) * 2, c = h(q[1], q[2], q[0]) * 2, m = Math.abs(a) + 4;
    p.setXYZ(v, x + a * m * k * 6, y + b * m * k * 3, z + c * m * k * 6); } }

// One far shape for a world at (x, y, z) with scale sc. Each world gets its own kind of horizon.
function shape(wid, parts, x, y, z, sc, R) {
  const add = (geo, px, py, pz, rx = 0, rz = 0, ry = 0) => { geo.rotateX(rx); geo.rotateZ(rz); geo.rotateY(ry); geo.translate(x + px, y + py, z + pz); parts.push(geo); };
  const isle = (trees) => { add(new THREE.SphereGeometry(sc, 10, 4, 0, 6.283, 0, Math.PI / 2).scale(1, 0.22, 1), 0, 0, 0); add(new THREE.ConeGeometry(sc * 0.95, sc * 0.9, 8).rotateX(Math.PI), 0, -sc * 0.45, 0);
    for (let k = 0; k < 3; k++) { const r = sc * (0.35 + R() * 0.3), h = sc * (0.7 + R() * 0.9), a = R() * 6.283, d = sc * (0.25 + R() * 0.3); add(new THREE.ConeGeometry(r, h, 6).rotateX(Math.PI), Math.cos(a) * d, -h / 2 - sc * 0.1, Math.sin(a) * d); }
    for (let k = 0; k < trees; k++) { const a = R() * 6.283, d = R() * sc * 0.6, h = sc * (0.25 + R() * 0.35); if (R() < 0.5) add(new THREE.ConeGeometry(sc * 0.12, h, 6), Math.cos(a) * d, sc * 0.18 + h / 2, Math.sin(a) * d); else add(new THREE.SphereGeometry(sc * 0.16, 7, 5), Math.cos(a) * d, sc * 0.2 + h * 0.6, Math.sin(a) * d); } };
  if (wid === 'cap') { const h = sc * (1 + R() * 1.4); add(new THREE.CylinderGeometry(sc * 0.1, sc * 0.16, h + 60, 7), 0, (h - 60) / 2, 0); add(new THREE.SphereGeometry(sc * 0.6, 12, 6, 0, 6.283, 0, Math.PI / 2).scale(1, 0.5, 1), 0, h, 0); }
  else if (wid === 'prism') { for (let k = 0; k < 3; k++) { const h = sc * (1.2 + R() * 1.8), r = sc * (0.1 + R() * 0.1); add(new THREE.CylinderGeometry(r, r, h, 6), (R() - 0.5) * sc * 0.6, h / 2 - 30, (R() - 0.5) * sc * 0.6, (R() - 0.5) * 0.4, (R() - 0.5) * 0.4); add(new THREE.ConeGeometry(r, r * 2.5, 6), 0, h - 30 + r * 1.2, 0); } }
  else if (wid === 'roll') { const h = sc * (0.9 + R() * 0.8); add(new THREE.ConeGeometry(sc * 0.9, h, 8), 0, h / 2 - sc * 0.1, 0); for (let k = 0; k < 2; k++) add(new THREE.DodecahedronGeometry(sc * (0.12 + R() * 0.1), 0), (R() - 0.5) * sc * 1.4, sc * 0.1, (R() - 0.5) * sc * 1.4); isle(1); }
  else if (wid === 'wool') { for (let j = 0; j < 3; j++) { const r = sc * (0.5 + R() * 0.4); add(new THREE.SphereGeometry(r, 9, 6, 0, Math.PI * 2, 0, Math.PI / 2).scale(1, 0.45, 1), (R() - 0.5) * sc * 1.4, -r * 0.1, (R() - 0.5) * sc * 0.6); } add(new THREE.CylinderGeometry(sc * 1.1, sc * 0.2, sc * 1.2 + 40, 9), 0, -sc * 0.6 - 20, 0); }
  else if (wid === 'gliss') { add(new THREE.CylinderGeometry(sc * 0.9, sc * 0.95, sc * 0.08, 14), 0, sc * 0.04, 0); add(new THREE.ConeGeometry(sc * 0.08, sc * 0.6, 6), sc * 0.3, sc * 0.3, -sc * 0.1); for (let k = 0; k < 5; k++) { const b = sc * (0.08 + R() * 0.06); add(new THREE.BoxGeometry(b, b, b), (R() - 0.5) * sc * 1.2, b / 2 + sc * 0.08, (R() - 0.5) * sc * 0.8); } add(new THREE.CylinderGeometry(sc * 1.0, sc * 0.3, sc * 1.1 + 40, 8), 0, -sc * 0.55 - 20, 0); } // a frozen mere with a needle and blocks of ice
  else if (wid === 'mum') { add(new THREE.CylinderGeometry(sc * 0.35, sc * 0.38, sc * 0.4, 12), sc * 0.3, sc * 0.2, 0); for (let k = 0; k < 4; k++) { const h = sc * (0.4 + R() * 0.3); add(new THREE.CylinderGeometry(sc * 0.015, sc * 0.02, h, 4), (R() - 0.5) * sc * 1.4, h / 2, (R() - 0.5) * sc * 0.8); } add(new THREE.ConeGeometry(sc * 0.09, sc * 0.55, 5), -sc * 0.45, sc * 0.27, sc * 0.2); add(new THREE.CylinderGeometry(sc * 1.0, sc * 0.3, sc * 1.1 + 40, 8), 0, -sc * 0.55 - 20, 0); } // the round court, maypoles and the tor on a green rock
  else if (wid === 'span') { for (let k = 0; k < 3; k++) { const h = sc * (0.5 + R() * 0.6), x = (R() - 0.5) * sc * 1.4, z = (R() - 0.5) * sc * 0.8; add(new THREE.CylinderGeometry(sc * 0.12, sc * 0.2, h, 6), x, h / 2, z); add(new THREE.BoxGeometry(sc * 0.03, sc * 0.03, sc * 1.2), x, h + sc * 0.08, z); } add(new THREE.CylinderGeometry(sc * 1.0, sc * 0.3, sc * 1.1 + 40, 8), 0, -sc * 0.55 - 20, 0); } // crags and towers on a rock
  else if (wid === 'sway') { for (let k = 0; k < 4; k++) { const h = sc * (0.8 + R() * 0.5), r = sc * (0.05 + R() * 0.03), x = (R() - 0.5) * sc * 1.3, z = (R() - 0.5) * sc * 0.8; add(new THREE.CylinderGeometry(r * 0.6, r, h, 8), x, h / 2, z); add(new THREE.IcosahedronGeometry(sc * (0.22 + R() * 0.1), 0), x, h, z); } add(new THREE.CylinderGeometry(sc * 1.0, sc * 0.25, sc * 1.1 + 40, 9), 0, -sc * 0.55 - 20, 0); } // great trees on a rock
  else if (wid === 'slip') { for (let k = 0; k < 3; k++) { const h = sc * (0.35 + R() * 0.3), r = sc * (0.16 + R() * 0.08), x = (R() - 0.5) * sc * 1.2, z = (R() - 0.5) * sc * 0.8; add(new THREE.CylinderGeometry(r * 0.35, r, h, 10), x, h / 2, z); add(new THREE.CylinderGeometry(r * 0.22, r * 0.3, h * 0.5, 8), x, h * 1.2, z); } add(new THREE.CylinderGeometry(sc * 1.0, sc * 0.25, sc * 1.1 + 40, 9), 0, -sc * 0.55 - 20, 0); } // bottle kilns on a mesa
  else if (wid === 'lode') { for (let k = 0; k < 4; k++) { const h = sc * (0.5 + R() * 0.7), w = sc * (0.12 + R() * 0.08); add(new THREE.BoxGeometry(w, h, w * 0.7), (R() - 0.5) * sc * 1.3, h / 2 - sc * 0.05, (R() - 0.5) * sc * 0.8, 0, (R() - 0.5) * 0.25, R() * 3); } add(new THREE.CylinderGeometry(sc * 1.0, sc * 0.2, sc * 1.1 + 40, 9), 0, -sc * 0.55 - 20, 0); }
  else if (wid === 'trun') { const h1 = sc * (0.6 + R() * 0.4); add(new THREE.CylinderGeometry(sc * 0.55, sc * 0.75, h1, 7), 0, h1 / 2, 0); for (let k = 0; k < 2; k++) { const w = sc * (0.6 + R() * 0.4); add(new THREE.BoxGeometry(w, sc * 0.06, sc * 0.08), (R() - 0.5) * sc * 0.6, h1 * (0.3 + R() * 0.4), (R() - 0.5) * sc * 0.6, 0, R() * 3); } }
  else if (wid === 'weir') { const h1 = sc * (0.5 + R() * 0.4); add(new THREE.CylinderGeometry(sc * 0.9, sc, h1, 9), 0, h1 / 2, 0); add(new THREE.CylinderGeometry(sc * 0.5, sc * 0.6, h1 * 0.8, 9), (R() - 0.5) * sc * 0.3, h1 * 1.4, (R() - 0.5) * sc * 0.3); add(new THREE.CylinderGeometry(sc * 0.95, sc * 0.2, sc * 1.2 + 40, 9), 0, -sc * 0.6 - 20, 0); }
  else if (wid === 'tind') { isle(0); for (let k = 0; k < 4; k++) { const a = R() * 6.283, d = sc * R() * 0.5; add(new THREE.ConeGeometry(sc * (0.08 + R() * 0.06), sc * (0.2 + R() * 0.25), 5), Math.cos(a) * d, sc * 0.3, Math.sin(a) * d); } }
  else if (wid === 'year') { isle(0); for (let k = 0; k < 5; k++) { const a = R() * 6.283, d = sc * R() * 0.6, h = sc * (0.25 + R() * 0.3); add(new THREE.CylinderGeometry(sc * 0.03, sc * 0.05, h, 5), Math.cos(a) * d, sc * 0.18 + h / 2, Math.sin(a) * d); add(new THREE.IcosahedronGeometry(sc * (0.16 + R() * 0.1), 0), Math.cos(a) * d, sc * 0.18 + h, Math.sin(a) * d); } } // round-crowned trees
  else if (wid === 'ring') { isle(1); for (let k = 0; k < 3; k++) { const a = R() * 6.283, d = sc * (0.1 + R() * 0.5), h = sc * (0.3 + R() * 0.4); add(new THREE.BoxGeometry(sc * 0.12, h, sc * 0.08), Math.cos(a) * d, sc * 0.18 + h / 2, Math.sin(a) * d); }
    if (R() < 0.7) add(new THREE.TorusGeometry(sc * 0.32, sc * 0.07, 5, 14), (R() - 0.5) * sc * 0.6, sc * 0.5, (R() - 0.5) * sc * 0.6, 0, 0, R() * 3); }
  else if (wid === 'tee') { isle(1); if (R() < 0.6) { const h = sc * (0.8 + R() * 0.5), a = R() * 6.283; add(new THREE.CylinderGeometry(sc * 0.07, sc * 0.12, h, 6), sc * 0.2, sc * 0.18 + h / 2, 0); for (let k = 0; k < 2; k++) add(new THREE.BoxGeometry(sc * 0.06, h * 0.9, sc * 0.02), sc * 0.2, sc * 0.18 + h * 0.92, sc * 0.1, 0, k * Math.PI / 2 + a, 0); } }
  else if (wid === 'tide' || wid === 'bub') { const h = sc * (1.4 + R() * 1.2) + 60; add(new THREE.CylinderGeometry(sc * 0.22, sc * 0.34, h, 7), 0, h / 2 - 70, 0); if (R() < 0.45) add(new THREE.TorusGeometry(sc * 0.5, sc * 0.12, 6, 14, Math.PI), sc * 0.5, h - 70 - sc * 0.4, 0); }
  else if (wid === 'rime') { for (let k = 0; k < 3; k++) { const h = sc * (1.2 + R() * 1.6); add(new THREE.ConeGeometry(sc * (0.4 + R() * 0.3), h, 7), (R() - 0.5) * sc, h / 2 - 25, (R() - 0.5) * sc); } }
  else if (wid === 'cinder') { const h = sc * (0.9 + R() * 0.8); add(new THREE.CylinderGeometry(sc * 0.18, sc * 0.9, h, 9), 0, h / 2 - 30, 0); }
  else if (wid === 'dune') { const h = sc * (0.5 + R() * 0.5); add(new THREE.CylinderGeometry(sc * 0.7, sc * 0.95, h + 40, 8), 0, (h - 40) / 2, 0); }
  else if (wid === 'clock') { if (R() < 0.5) { const g = new THREE.TorusGeometry(sc * 0.7, sc * 0.1, 5, 18); add(g, 0, sc * 0.4, 0, 0, 0, R() * 3); for (let k = 0; k < 8; k++) { const a = k / 8 * 6.283; add(new THREE.BoxGeometry(sc * 0.18, sc * 0.18, sc * 0.12), Math.cos(a) * sc * 0.82, sc * 0.4 + Math.sin(a) * sc * 0.82, 0); } } else isle(2); }
  else if (wid === 'storm') { for (let k = 0; k < 5; k++) { const r = sc * (0.3 + R() * 0.3); add(new THREE.SphereGeometry(r, 9, 6), (R() - 0.5) * sc, r * 0.5 + k * sc * 0.18, (R() - 0.5) * sc * 0.5); } }
  else if (wid === 'moon') { add(new THREE.DodecahedronGeometry(sc * 0.55, 0).scale(1, 0.6, 1), 0, 0, 0, R(), R()); }
  else if (wid === 'bloom') { isle(0); for (let k = 0; k < 3; k++) { const h = sc * (0.6 + R() * 0.9), a = R() * 6.283, d = R() * sc * 0.5; add(new THREE.CylinderGeometry(sc * 0.03, sc * 0.05, h, 5), Math.cos(a) * d, sc * 0.16 + h / 2, Math.sin(a) * d); add(new THREE.SphereGeometry(sc * 0.2, 8, 5).scale(1, 0.35, 1), Math.cos(a) * d, sc * 0.16 + h, Math.sin(a) * d); } }
  else if (wid === 'echo') { const h = sc * (1.2 + R()); add(new THREE.CylinderGeometry(sc * 0.2, sc * 0.26, h + 50, 6), -sc * 0.4, (h - 50) / 2, 0); add(new THREE.CylinderGeometry(sc * 0.2, sc * 0.26, h + 50, 6), sc * 0.4, (h - 50) / 2, 0); add(new THREE.BoxGeometry(sc * 1.2, sc * 0.18, sc * 0.3), 0, h, 0); }
  else isle(2 + Math.floor(R() * 3));
}

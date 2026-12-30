// The view behind the start screen: the owner's painting, with a little life in it. It is a scene of its own, drawn instead of the game while the
// start screen is up (`G.mapView`, as the star map does). The boat rocks, stars twinkle, mist drifts by and the light round the sun breathes.
// The sun tells how far you are: the dark slides off it as you find the pieces of the sun, and after the ending it is whole.
// Places are in the painting's own terms, 2000 wide and 1125 high from its top left. The pieces come from tools/title/build.py.
import * as THREE from 'three';
import { radial } from './backdrop.js';

const HIGH = 60, U = HIGH / 1125, SCALE = 4, SUN = [1164, 926, 61.5]; // SCALE: how the colours are stored (see build.py)
const STARS = [[984, 186, 1], [1152, 180, 0.9], [1483, 118, 0.9], [1601, 243, 1], [444, 358, 1], [1468, 328, 0.8], [862, 294, 0.7], [727, 259, 0.7], [137, 378, 0.7], [1865, 271, 0.7], [1010, 564, 0.7], [220, 494, 0.7], [1467, 566, 0.6], [315, 244, 0.7]];
const X = (x) => (x - 1000) * U, Y = (y) => (562.5 - y) * U;

export class Vista {
  constructor(G, model) {
    this.G = G; this.t = 0; const s = G.state, sc = this.scene = new THREE.Scene(), day = !!s.sunEnd, map = {}; sc.background = new THREE.Color(0x0b0f1a);
    model.scene.traverse((o) => { if (o.material) map[o.material.name] = o.material.map; });
    this.camera = new THREE.PerspectiveCamera(36, 16 / 9, 1, 400); const lit = this.lit = day ? 1 : Math.min(1, (G.missions?.count?.() || 0) / 14);
    const put = (geo, mat, x, y, ro) => { const m = new THREE.Mesh(geo, new THREE.MeshBasicMaterial({ fog: false, depthWrite: false, depthTest: false, transparent: true, ...mat })); m.position.set(X(x), Y(y), 0); m.renderOrder = ro; m.frustumCulled = false; sc.add(m); return m; };
    const part = (name, x0, y0, x1, y1, ro, o = {}) => { const g = new THREE.PlaneGeometry((x1 - x0) * U, (y1 - y0) * U), uv = g.attributes.uv; for (let i = 0; i < uv.count; i++) uv.setY(i, 1 - uv.getY(i)); return put(g, { map: map[name], color: new THREE.Color(SCALE, SCALE, SCALE), ...o }, (x0 + x1) / 2, (y0 + y1) / 2, ro); }; // a model's pictures count from the top
    this.back = part('back', 0, 0, 2000, 1125, 0);
    this.boat = part('boat', 945, 970, 1035, 1072, 4);
    // the lit part of the sun: a disc less the dark one, which has slid away towards the upper right
    if (lit > 0) { const [cx, cy, r] = SUN, dark = r * 0.97, off = (r + dark) * lit, a = -0.6, dx = Math.cos(a) * off, dy = Math.sin(a) * off, out = [], N = 96, pos = [], uv = [], idx = [];
      // for each direction seen from a point always in the light, how far the light goes: the rim of the sun, or the edge of the dark
      if (lit >= 1) { pos.push(cx, cy); for (let i = 0; i <= N; i++) { const b = i / N * 6.28319; out.push([cx + Math.cos(b) * (r + 1), cy + Math.sin(b) * (r + 1)]); } for (const p of out) pos.push(p[0], p[1]); for (let i = 1; i <= N; i++) idx.push(0, i + 1, i); }
      else { const d = Math.max(off, 1), half = Math.acos(Math.max(-1, Math.min(1, (d * d + r * r - dark * dark) / (2 * d * r)))), half2 = Math.acos(Math.max(-1, Math.min(1, (d * d + dark * dark - r * r) / (2 * d * dark)))); // where the two rims cross
        for (let i = 0; i <= N; i++) { const k = i / N, b = a + half + k * (6.28319 - 2 * half), c = a + Math.PI - half2 + k * 2 * half2; pos.push(cx + Math.cos(b) * (r + 1), cy + Math.sin(b) * (r + 1), cx + dx + Math.cos(c) * dark, cy + dy + Math.sin(c) * dark); if (i) idx.push(i * 2 - 2, i * 2 - 1, i * 2, i * 2 - 1, i * 2 + 1, i * 2); } }
      const P = []; for (let i = 0; i < pos.length; i += 2) { P.push((pos[i] - cx) * U, (cy - pos[i + 1]) * U, 0); uv.push((pos[i] - 1096) / 136, (pos[i + 1] - 858) / 136); }
      const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(P, 3)); g.setAttribute('uv', new THREE.Float32BufferAttribute(uv, 2)); g.setIndex(idx); put(g, { map: map.sun, color: new THREE.Color(SCALE, SCALE, SCALE), side: THREE.DoubleSide }, cx, cy, 1); }
    const soft = radial([[0, 'rgba(255,255,255,1)'], [0.25, 'rgba(255,255,255,0.45)'], [0.6, 'rgba(255,255,255,0.12)'], [1, 'rgba(255,255,255,0)']]), sheet = new THREE.PlaneGeometry(1, 1), glow = (x, y, size, color, ro) => { const m = put(sheet, { map: soft, color, blending: THREE.AdditiveBlending }, x, y, ro); m.scale.setScalar(size * U); return m; };
    this.glow = glow(SUN[0], SUN[1] - 10, 520 + 700 * lit, 0xff9c50, 2); this.lamp = glow(1833, 803, 90, 0xffb050, 3);
    this.stars = STARS.map(([x, y, k], i) => ({ m: glow(x, y, 26 * k, 0xcfe4ff, 3), k, i }));
    const fog = radial([[0, 'rgba(255,255,255,1)'], [0.3, 'rgba(255,255,255,0.62)'], [0.65, 'rgba(255,255,255,0.2)'], [1, 'rgba(255,255,255,0)']]);
    this.mist = Array.from({ length: 9 }, (_, i) => { const m = put(sheet, { map: fog, color: i % 3 ? 0x7f95b4 : 0xa3a4b0, opacity: 0.13 + 0.03 * (i % 3) }, (i * 613) % 2400 - 200, 1010 + (i * 37) % 90, 5); m.scale.set((620 + (i * 211) % 420) * U, (70 + (i * 29) % 50) * U, 1); return { m, v: (5 + (i * 7) % 9) * U * (i % 2 ? 1 : -1) }; });
    this.update(0);
  }
  update(dt) {
    const t = this.t += dt, c = this.camera, asp = innerWidth / innerHeight; c.aspect = asp; c.updateProjectionMatrix();
    // near enough that the painting always fills the screen, and breathing very slowly
    const tan = Math.tan(c.fov * Math.PI / 360), far = Math.min(HIGH / 2 / tan, HIGH * 8 / 9 / (tan * asp)) * (0.975 + 0.012 * Math.sin(t * 0.06)); c.position.set(Math.sin(t * 0.045) * 0.5, -0.25, far); c.lookAt(c.position.x, c.position.y, 0);
    this.glow.material.opacity = 0.2 + 0.16 * this.lit + 0.05 * Math.sin(t * 0.7); this.lamp.material.opacity = 0.42 + 0.06 * Math.sin(t * 2.3) + 0.04 * Math.sin(t * 5.1);
    for (const s of this.stars) { const b = Math.max(0, Math.sin(t * (0.5 + 0.11 * (s.i % 5)) + s.i * 2.1)); s.m.material.opacity = 0.12 + 0.6 * b * b * s.k; }
    this.boat.position.y = Y(1021) + Math.sin(t * 0.9) * 1.1 * U; this.boat.rotation.z = Math.sin(t * 0.63) * 0.012;
    for (const q of this.mist) { q.m.position.x += q.v * dt; if (Math.abs(q.m.position.x) > 1400 * U) q.m.position.x = -Math.sign(q.v) * 1400 * U; }
  }
  drop() { this.scene.traverse((o) => { if (o.geometry) o.geometry.dispose(); if (o.material) { if (o.material.map) o.material.map.dispose(); o.material.dispose(); } }); }
}

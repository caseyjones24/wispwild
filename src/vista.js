// The view behind the start screen: the home isles in the evening haze, the wayfarer's ship going by, and the sun half put out.
// It is a scene of its own, drawn instead of the game while the start screen is up (`G.mapView`, as the star map does).
// It tells how far you are: the dark slides off the sun as you find sun shards, an isle is in colour and has a light once its heart is awake,
// and after the ending it is morning. Everything is flat colour worked out once, so it costs next to nothing.
import * as THREE from 'three';
import { mergeGeometries } from 'three/addons/utils/BufferGeometryUtils.js';
import { rock, radial, rng } from './backdrop.js';
import { buildShip } from './voyage.js';

const SKY = [[-0.5, 0x0c1830], [-0.1, 0x1d3c62], [0, 0x3f739e], [0.05, 0x376796], [0.16, 0x1f4274], [0.34, 0x122550], [0.6, 0x0a132c], [1, 0x060a18]]; // from below the horizon to overhead
const DAWN = [[-0.5, 0x3a5a80], [-0.1, 0x7a94ae], [0, 0xf0c090], [0.05, 0xe0aa8c], [0.16, 0x8f98ba], [0.34, 0x5478ac], [0.6, 0x2c5290], [1, 0x1c3a72]];
const FAR = 900, SUN = [0, 26], HAZE = 0x3f6d98, HAZE2 = 0xd8b098;
// Where each isle hangs: its heart's flag, x, height, distance, size, a landmark, the colour it wakes to.
const ISLES = [
  { flag: 'lighthouse', x: -25, y: -5.5, z: -78, r: 13, up: 3.6, down: 11, seed: 3, mark: 'light', turf: 0x6fa04a, lamp: 0xffd890 },
  { flag: 'heart', x: 37, y: -3, z: -108, r: 18, up: 7, down: 16, seed: 12, mark: 'tower', turf: 0xc09040, lamp: 0xffa040 },
  { flag: 'heart2', x: -88, y: -7, z: -190, r: 24, up: 7, down: 17, seed: 23, mark: 'peak', turf: 0x5a9a80, lamp: 0x7fd0ff },
  { flag: 'heart4', x: 104, y: 6, z: -230, r: 22, up: 13, down: 24, seed: 34, mark: 'peak', turf: 0x90a850, lamp: 0xc8f0d0 },
  { flag: 'heart5', x: -46, y: 0, z: -290, r: 20, up: 7, down: 18, seed: 47, mark: 'peak', turf: 0x7a70a8, lamp: 0xc0a8ff },
  { flag: 'heart3', x: 60, y: 4, z: -400, r: 24, up: 26, down: 24, seed: 58, mark: 'peak', turf: 0xb0c0d0, lamp: 0xffffff },
  { x: -170, y: 6, z: -420, r: 34, up: 12, down: 30, seed: 66 }, { x: 180, y: -4, z: -420, r: 30, up: 9, down: 26, seed: 75 }, { x: 13, y: -11, z: -200, r: 7, up: 1.5, down: 8, seed: 83 }, { x: -9.5, y: -7.5, z: -60, r: 2.2, up: 0.5, down: 3, seed: 91 },
];
const A = new THREE.Color(), B = new THREE.Color();

export class Vista {
  constructor(G) {
    this.G = G; this.t = 0; const s = G.state, day = this.day = !!s.sunEnd, sc = this.scene = new THREE.Scene(), haze = day ? HAZE2 : HAZE, R = rng(5);
    this.camera = new THREE.PerspectiveCamera(36, innerWidth / innerHeight, 0.5, 2000); sc.background = new THREE.Color(day ? 0x3a5a80 : 0x0c1830);
    const add = (o, ro) => { if (ro !== undefined) o.renderOrder = ro; o.frustumCulled = false; sc.add(o); return o; };
    // the sky: one sheet, its colours in bands from the horizon up
    { const T = day ? DAWN : SKY, wide = 1100, high = 620, pos = [], col = [], idx = []; T.forEach(([h, c], i) => { A.set(c); for (const x of [-wide, wide]) { pos.push(x, h * high, -FAR - 60); col.push(A.r, A.g, A.b); } if (i) idx.push(i * 2 - 2, i * 2 - 1, i * 2 + 1, i * 2 - 2, i * 2 + 1, i * 2); });
      const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setAttribute('color', new THREE.Float32BufferAttribute(col, 3)); g.setIndex(idx); add(new THREE.Mesh(g, new THREE.MeshBasicMaterial({ vertexColors: true, fog: false, depthWrite: false })), -20); }
    if (!day) { const n = 260, pos = [], col = []; for (let i = 0; i < n; i++) { const h = 0.1 + R() ** 0.8 * 0.6, b = (0.25 + R() ** 3 * 0.9) * Math.min(1, h * 3); pos.push((R() - 0.5) * 1500, h * 620, -FAR - 30); A.set(R() < 0.3 ? 0xa9d8ff : 0xffffff).multiplyScalar(b); col.push(A.r, A.g, A.b); }
      const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setAttribute('color', new THREE.Float32BufferAttribute(col, 3)); add(new THREE.Points(g, new THREE.PointsMaterial({ size: 2, sizeAttenuation: false, vertexColors: true, depthWrite: false })), -19); }
    // the sun, and the dark in front of it
    const sheet = (map, color, o = {}) => new THREE.Mesh(new THREE.PlaneGeometry(1, 1), new THREE.MeshBasicMaterial({ map, color, transparent: true, depthWrite: false, fog: false, ...o }));
    const soft = radial([[0, 'rgba(255,255,255,1)'], [0.25, 'rgba(255,255,255,0.45)'], [0.6, 'rgba(255,255,255,0.12)'], [1, 'rgba(255,255,255,0)']]), disc = radial([[0, 'rgba(255,255,255,1)'], [0.96, 'rgba(255,255,255,1)'], [1, 'rgba(255,255,255,0)']], 512), r = 46;
    this.lit = day ? 1 : Math.min(1, (G.missions?.count?.() || 0) / 60);
    const at = (m, x, y, z, size, ro) => { m.position.set(x, y, z); m.scale.set(size, size, 1); return add(m, ro); };
    this.glow = at(sheet(soft, day ? 0xffb870 : 0xd08a48, { blending: THREE.AdditiveBlending }), SUN[0], SUN[1], -FAR, r * (6 + 4 * this.lit), -15); this.ring = at(sheet(soft, 0xffb860, { blending: THREE.AdditiveBlending }), SUN[0], SUN[1], -FAR + 1, r * 4, -14);
    at(sheet(disc, 0xffeac0), SUN[0], SUN[1], -FAR + 2, r * 2, -13);
    if (!day) { const off = r * (0.17 + 1.5 * this.lit); at(sheet(disc, 0x1c3c68), SUN[0] + off, SUN[1] + off * 0.55, -FAR + 3, r * (1.9 - 0.1 * this.lit), -12); }
    // the isles
    const cone = (g, x, y, z, w, h) => { const c = new THREE.ConeGeometry(w, h, 6).toNonIndexed(); c.translate(x, y + h / 2, z); g.push([c, 0x24504a, 1]); };
    this.isles = ISLES.map((q) => { const parts = [], awake = !!(q.flag && s[q.flag]), g = rock(q.r, q.up, q.down, q.seed), p = g.attributes.position, top = (x, z) => { let y = -1e9, d = 1e9; for (let i = 0; i < p.count; i++) { const e = (p.getX(i) - x) ** 2 + (p.getZ(i) - z) ** 2; if (e < d && p.getY(i) > -0.02 * q.down) { d = e; y = p.getY(i); } } return y; };
      parts.push([g.toNonIndexed(), null, 0]);
      if (q.mark) for (let i = 0; i < 46; i++) { const a = R() * 6.283, d = q.r * (0.25 + 0.6 * Math.sqrt(R())), x = Math.cos(a) * d, z = Math.sin(a) * d, h = (0.9 + R() * 1.1) * (0.6 + q.r * 0.028); if (q.mark !== 'peak' && Math.hypot(x, z) < q.r * 0.3) continue; cone(parts, x, top(x, z) - 0.15, z, h * 0.3, h); }
      let lampY = top(0, 0) + 1; const tall = (rt, rb, h, y, c, x = 0) => { const m = new THREE.CylinderGeometry(rt, rb, h, 10).toNonIndexed(); m.translate(x, y + h / 2, 0); parts.push([m, c, 1]); };
      if (q.mark === 'light') { const y = top(0, 0) - 0.3; tall(0.42, 0.62, 4.2, y, 0x8a94a4); tall(0.7, 0.62, 0.22, y + 4.2, 0x4a5464); tall(0.4, 0.4, 0.75, y + 4.4, awake ? 0xffe0a0 : 0x3a4656); tall(0.05, 0.62, 0.6, y + 5.15, 0x5a3a34); tall(0.9, 0.9, 1, top(2.6, 0) - 0.2, 0x5a4a48, 2.6); tall(0.05, 1.25, 0.9, top(2.6, 0) + 0.8, 0x5a3a34, 2.6); lampY = y + 4.8; }
      if (q.mark === 'tower') { const y = top(0, 0) - 0.6; tall(1.5, 2.1, 7, y, 0x5a5660); tall(2, 1.6, 0.6, y + 7, 0x4a4650); tall(1.1, 1.35, 3, y + 7.6, 0x5a5660); tall(0.05, 1.7, 2.4, y + 10.6, 0x6a3a30); lampY = y + 9; }
      // colour: turf on top, dark rock beneath, paler the further off, and the evening light on whatever looks up towards the sun
      const k = Math.min(0.86, (-q.z / 430) ** 0.8), all = parts.map(([o, c]) => { const n = o.attributes.normal, P = o.attributes.position, col = new Float32Array(P.count * 3); if (o.attributes.uv) o.deleteAttribute('uv'); o.computeVertexNormals();
        for (let i = 0; i < P.count; i++) { const y = P.getY(i), up = n.getY(i), back = Math.max(0, -n.getZ(i)); if (c !== null) A.set(c); else A.set(up > 0.45 && y > -q.down * 0.05 ? 0x36594c : 0x22364e); if (awake && (c === null ? up > 0.45 && y > -q.down * 0.05 : c === 0x24504a)) A.lerp(B.set(q.turf), c === null ? 0.75 : 0.4);
          A.multiplyScalar(0.34 + 0.3 * Math.max(0, up) + (day ? 0.5 : 0.12)); A.lerp(B.set(day ? 0xffd0a0 : 0xf0b070), Math.min(0.5, back * Math.max(0, up + 0.25) * 0.55)); if (y < 0) A.lerp(B.set(haze), Math.min(0.55, -y / q.down * 0.5)); A.lerp(B.set(haze), k); col.set([A.r, A.g, A.b], i * 3); }
        o.setAttribute('color', new THREE.BufferAttribute(col, 3)); return o; });
      const m = add(new THREE.Mesh(mergeGeometries(all, false), new THREE.MeshBasicMaterial({ vertexColors: true, fog: false }))); m.position.set(q.x, q.y, q.z); m.rotation.y = q.seed;
      const at2 = { q, m, lamp: null }; if (awake) { const l = at2.lamp = sheet(soft, q.lamp, { blending: THREE.AdditiveBlending }); l.position.set(q.x, q.y + lampY, q.z + 1.5); l.scale.setScalar(q.mark === 'peak' ? q.r * 0.6 : 5); add(l, 6); } return at2; });
    // mist between them
    const fogTex = radial([[0, 'rgba(255,255,255,1)'], [0.3, 'rgba(255,255,255,0.62)'], [0.65, 'rgba(255,255,255,0.2)'], [1, 'rgba(255,255,255,0)']]); this.mist = [];
    for (let i = 0; i < 26; i++) { const z = -55 - (i / 26) ** 1.6 * 430, w = -z * (0.9 + R() * 0.9), near = 1 - Math.min(1, -z / 480), m = sheet(fogTex, A.set(haze).lerp(B.set(day ? 0xffe0c0 : 0x24507c), near * 0.6).getHex(), { opacity: 0.1 + 0.2 * R() }); m.position.set((R() - 0.5) * -z * 1.9, z * (0.1 + 0.05 * near) - 3 + R() * 3, z); m.scale.set(w, w * 0.16, 1); add(m, 2 + (z + 500) / 200); this.mist.push({ m, v: (0.25 + R() * 0.5) * (i % 2 ? 1 : -1), w: -z * 1.3 }); }
    // the ship
    this.ship = buildShip(); const seen = new Map(); this.ship.traverse((o) => { if (o.isMesh) { o.castShadow = o.receiveShadow = false; o.frustumCulled = false; if (!seen.has(o.material)) { const c = o.material.color.clone(), g = c.r * 0.4 + c.g * 0.5 + c.b * 0.1; c.lerp(B.setRGB(g, g, g), day ? 0.1 : 0.45).multiplyScalar(day ? 0.8 : 0.32).lerp(B.set(haze), day ? 0.2 : 0.3); seen.set(o.material, new THREE.MeshBasicMaterial({ color: c, map: o.material.map || null, side: o.material.side, fog: false })); } o.material = seen.get(o.material); } }); add(this.ship); this.ship.scale.setScalar(0.5);
    this.camera.updateProjectionMatrix(); this.update(0);
  }
  update(dt) {
    const t = this.t += dt, c = this.camera, asp = innerWidth / innerHeight; if (Math.abs(c.aspect - asp) > 0.001) { c.aspect = asp; c.updateProjectionMatrix(); }
    c.position.set(Math.sin(t * 0.07) * 1.6, 1.5 + Math.sin(t * 0.11) * 0.4, 0); c.lookAt(c.position.x * 0.4, 14.5, -100);
    const beat = 1 + Math.sin(t * 0.9) * 0.05; this.glow.material.opacity = 0.75 * beat; this.ring.material.opacity = 0.8 * beat;
    for (const i of this.isles) { const y = i.q.y + Math.sin(t * 0.35 + i.q.seed) * i.q.r * 0.018; if (i.lamp) { i.lamp.position.y += y - i.m.position.y; i.lamp.material.opacity = 0.75 + 0.15 * Math.sin(t * 2.1 + i.q.seed); } i.m.position.y = y; }
    for (const q of this.mist) { q.m.position.x += q.v * dt; if (Math.abs(q.m.position.x) > q.w) q.m.position.x = -Math.sign(q.v) * q.w; }
    const x = ((t * 0.55 + 74) % 150) - 60, s = this.ship; s.position.set(x, 11.5 + Math.sin(t * 0.5) * 0.4, -118); s.rotation.set(Math.sin(t * 0.6) * 0.03, Math.PI / 2 + 0.35, Math.sin(t * 0.45) * 0.03); s.userData.prop.rotation.z += dt * 6; // sails out past the sun and round again
  }
  drop() { this.scene.traverse((o) => { if (o.geometry && !o.isSprite) o.geometry.dispose(); if (o.material) { if (o.material.map && !o.isSprite) o.material.map.dispose(); o.material.dispose(); } }); }
}

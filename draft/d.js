import * as THREE from 'three';
import { egg, tube, lathe, blade, Sculpt, skin } from '../src/beasts.js';
export const C = (h) => new THREE.Color(h), { sin, cos, abs, PI } = Math, rad = PI / 180;
export const grad = (a, b, y0, y1, k = 'y') => { const A = C(a), B = C(b), o = new THREE.Color(); return (v) => o.copy(A).lerp(B, Math.max(0, Math.min(1, (v[k] - y0) / (y1 - y0)))); };
export const glow = (h) => new THREE.MeshBasicMaterial({ color: h, vertexColors: false });
export const lit = (o) => skin({ side: THREE.DoubleSide, ...o });
export const ball = (g, r, col, p, s = [1, 1, 1]) => { const m = new THREE.Mesh(new THREE.SphereGeometry(r, 20, 14), glow(col)); m.position.set(...p); m.scale.set(...s); m.userData.crisp = true; g.add(m); return m; };
// a hand: palm at p, fingers curled round a rod that runs along `along`
export function hand(s, p, col, r = 1, curl = 1, rot = [0, 0, 0]) { const g = new THREE.Matrix4().compose(new THREE.Vector3(...p), new THREE.Quaternion().setFromEuler(new THREE.Euler(...rot)), new THREE.Vector3(r, r, r)), add = (q) => s.put(q, col, g);
  add(egg(0.1, 0.07, 0.13, null, 16)); for (let i = 0; i < 4; i++) { const x = -0.075 + i * 0.05, c = curl; add(tube([[x, 0, 0.09], [x * 1.1, 0.05 - 0.02 * c, 0.22], [x * 1.1, 0.03 - 0.13 * c, 0.3 - 0.05 * c], [x, 0.0 - 0.2 * c, 0.34 - 0.18 * c]], [0.034, 0.03, 0.026, 0.014], 8, 14)); } add(tube([[-0.09, 0, -0.02], [-0.15, -0.05, 0.09], [-0.09, -0.12, 0.15]], [0.036, 0.03, 0.016], 8, 12)); }
export const lean = (k, y0) => (v) => { const d = Math.max(0, v.y - y0); v.z += d * d * k; };

export function lamplighter() {
  const g = new THREE.Group(), s = new Sculpt(), coat = grad(0x22202c, 0x4a4460, 0.5, 2.6), L = lean(0.17, 1.2), skinC = 0x2b2622, brass = 0xc08a34;
  // stilt legs in tall boots
  s.add(tube([[-0.2, 1.3, 0], [-0.3, 0.8, 0.2], [-0.28, 0.3, -0.05], [-0.3, 0.08, 0]], [0.13, 0.1, 0.075, 0.1], 12, 24), 0x1a181e); s.add(tube([[0.2, 1.3, 0], [0.26, 0.82, -0.05], [0.36, 0.35, -0.5], [0.38, 0.1, -0.5]], [0.13, 0.1, 0.075, 0.1], 12, 24), 0x1a181e);
  s.add(egg(0.12, 0.09, 0.3, null, 18, 2.6), 0x3a2a20, [-0.3, 0.08, 0.13]); s.add(egg(0.12, 0.09, 0.3, null, 18, 2.6), 0x3a2a20, [0.38, 0.09, -0.36], [0.12, 0, 0]);
  // the greatcoat: a narrow chest, a pinched waist, tattered tails blown to one side
  const tails = (v, a, k) => { const low = Math.max(0, 1 - k * 2.1), f = 0.09 * low * sin(a * 7) + 0.03 * sin(a * 13) * low; v.x *= 1 + f; v.z *= 1 + f; if (k < 0.02) v.y += 0.2 * abs(sin(a * 4.5)) + 0.16 * abs(sin(a * 11.3)); v.x -= low * low * 0.3; v.z -= low * low * 0.25; const front = Math.max(0, cos(a)) ** 10 * low; v.z -= front * 0.45; v.x *= 1 - front * 0.1; L(v); };
  s.add(lathe([[0.72, 0.42], [0.62, 0.7], [0.5, 1.05], [0.35, 1.38], [0.32, 1.55], [0.4, 1.85], [0.47, 2.15], [0.44, 2.4], [0.24, 2.58], [0.12, 2.64]], tails, 72), coat);
  s.add(lathe([[0.36, 1.43], [0.385, 1.48], [0.36, 1.53]], (v) => L(v), 40), 0x5a3c24); s.add(egg(0.09, 0.08, 0.03, null, 14, 5), brass, [0, 1.48, 0.38]);
  // shoulder cape and a collar turned right up
  s.add(lathe([[0.66, 1.98], [0.63, 2.12], [0.5, 2.36], [0.22, 2.6]], (v, a, k) => { if (k < 0.05) v.y += 0.07 * abs(sin(a * 8)); const w = 1 + 0.05 * (1 - k) * sin(a * 9); v.x *= w * 1.08; v.z *= w * 0.9; L(v); }, 72), grad(0x1b1a24, 0x45405a, 1.9, 2.6));
  s.add(lathe([[0.25, 2.5], [0.33, 2.72], [0.45, 2.98]], (v, a, k) => { v.y -= Math.max(0, cos(a)) ** 2 * 0.42 * k; L(v); }, 48), grad(0x2a2636, 0x6a3030, 2.55, 3.0));
  for (let i = 0; i < 4; i++) { const y = 1.68 + i * 0.16; for (const e of [-1, 1]) s.add(egg(0.03, 0.03, 0.02, null, 10), brass, [e * 0.1, y, 0.37 + 0.17 * (y - 1.2) ** 2 + (i > 1 ? 0.07 : 0.03)]); }
  // the head hangs forward: a long cracked beak of a face
  const hx = 0, hy = 2.72, hz = 0.72; s.add(egg(0.2, 0.25, 0.24, null, 24), grad(0x1d1917, 0x4a4038, -0.2, 0.25), [hx, hy, hz]);
  s.add(tube([[0, hy - 0.02, hz + 0.1], [0, hy - 0.04, hz + 0.34], [0, hy - 0.17, hz + 0.62], [0.01, hy - 0.4, hz + 0.78]], [0.17, 0.12, 0.07, 0.015], 14, 30, (t) => 1 + 0.05 * sin(t * 50)), grad(0x17120f, 0x5a4a3c, hz + 0.9, hz, 'z'));
  s.pair((e) => s.add(tube([[e * 0.03, hy + 0.1, hz + 0.24], [e * 0.13, hy + 0.13, hz + 0.19], [e * 0.21, hy + 0.05, hz + 0.05]], [0.03, 0.045, 0.02], 8, 14), 0x17120f)); // brows
  // a stovepipe hat, dented, with a dead candle stub on the brim
  const hat = new THREE.Matrix4().compose(new THREE.Vector3(0.02, hy + 0.17, hz - 0.05), new THREE.Quaternion().setFromEuler(new THREE.Euler(0.1, 0, -0.16)), new THREE.Vector3(1, 1, 1));
  s.put(lathe([[0.24, 0.02], [0.44, -0.02], [0.46, 0.02], [0.25, 0.05], [0.22, 0.12], [0.2, 0.4], [0.235, 0.72], [0.24, 0.76], [0.12, 0.78], [0.0, 0.77]], (v, a, k) => { if (k > 0.45) { v.x += 0.06 * (v.y - 0.3) * 2; v.z -= 0.09 * sin(v.y * 7) * k; } if (k < 0.3) v.y += 0.05 * cos(a * 2); }, 44), grad(0x121117, 0x2e2a38, 0, 0.8), hat); s.put(lathe([[0.232, 0.08], [0.24, 0.12], [0.225, 0.17]], null, 40), C(0x7a2f2a), hat);
  for (const [a, h] of [[0.6, 0.16], [1.05, 0.1], [-2.3, 0.13]]) s.put(tube([[sin(a) * 0.36, 0, cos(a) * 0.36], [sin(a) * 0.36, h, cos(a) * 0.36]], [0.05, 0.045], 10, 8), C(0xcfc4a8), hat);
  // arms: thin, far too long, both on the pole
  const sleeve = grad(0x1b1a24, 0x3b3648, 1.2, 2.3);
  s.add(tube([[-0.42, 2.3, 0.12], [-0.85, 1.95, 0.2], [-0.72, 1.62, 0.72], [-0.55, 1.58, 0.95]], [0.15, 0.12, 0.13, 0.17], 14, 30), sleeve); s.add(tube([[0.42, 2.3, 0.12], [0.98, 2.18, 0.05], [1.0, 2.5, 0.55], [0.86, 2.62, 0.78]], [0.15, 0.12, 0.13, 0.17], 14, 30), sleeve);
  hand(s, [-0.46, 1.58, 1.05], skinC, 1.25, 1, [0, 0.4, 0.7]); hand(s, [0.78, 2.66, 0.9], skinC, 1.25, 1, [0, -0.4, 0.7]);
  // the pole, and the brass bell that puts things out
  const A = new THREE.Vector3(-1.35, 0.85, 1.1), B = new THREE.Vector3(1.95, 3.62, 1.05), q = (t) => A.clone().lerp(B, t).toArray();
  s.add(tube([q(0), q(0.3), q(0.7), q(1)], [0.045, 0.05, 0.05, 0.045], 10, 40), 0x4a3120); for (const t of [0.1, 0.5, 0.92]) s.add(tube([q(t), q(t + 0.05)], [0.07, 0.07], 12, 6), brass);
  const metal = new Sculpt(), bellQ = new THREE.Euler(0.15, 0, 0.35), bp = [2.02, 3.02, 1.05];
  metal.add(lathe([[0.5, -0.5], [0.54, -0.46], [0.47, -0.38], [0.36, 0.0], [0.24, 0.35], [0.1, 0.58], [0.05, 0.66]], null, 48), grad(0x7a4f1c, 0xf0bf5a, -0.5, 0.5), bp, [bellQ.x, 0, bellQ.z]); metal.add(lathe([[0.02, -0.1], [0.45, -0.47]], null, 40), 0x120c08, bp, [bellQ.x, 0, bellQ.z]); metal.add(lathe([[0.4, -0.12], [0.43, -0.09], [0.38, -0.05]], null, 48), 0x8a5a22, bp, [bellQ.x, 0, bellQ.z]);
  for (let i = 0; i < 7; i++) { const t = i / 6, a = A.clone().lerp(B, 1); metal.add(new THREE.TorusGeometry(0.05, 0.014, 6, 12), 0x6a4a24, [a.x + (bp[0] - 0.22 - a.x) * t, a.y + (3.62 - 0.0 - a.y) * t, a.z], [0, i * 1.57, 0]); }
  // dead lanterns on the belt
  for (const [x, z, y, r] of [[0.42, 0.18, 1.12, 1], [-0.43, 0.14, 1.06, 1.15], [0.36, -0.25, 1.0, 0.9]]) { metal.add(lathe([[0.02, 0.2], [0.1, 0.13], [0.11, 0.1], [0.085, 0.09]], null, 18), brass, [x, y, z], [0, 0, 0], r); metal.add(lathe([[0.0, -0.13], [0.11, -0.13], [0.11, -0.09], [0.08, -0.08]], null, 18), brass, [x, y, z], [0, 0, 0], r); metal.add(lathe([[0.075, -0.08], [0.085, 0], [0.075, 0.09]], null, 14), 0x2a3038, [x, y, z], [0, 0, 0], r); }
  s.mesh(lit(), g); metal.mesh(skin({ tex: 4, side: THREE.DoubleSide }), g); for (const e of [-1, 1]) ball(g, 0.045, 0xffa04a, [e * 0.115, hy + 0.045, hz + 0.2], [1.2, 0.7, 0.8]); return g;
}

export function thief() {
  const g = new THREE.Group(), s = new Sculpt(), fur = grad(0x4c4650, 0x9a8f98, 0.3, 1.9), sack = grad(0x6a5238, 0xb59664, -0.3, 0.35);
  // crouched on big bent legs
  s.pair((e) => { s.add(tube([[e * 0.28, 1.0, -0.15], [e * 0.72, 0.98, 0.25], [e * 0.6, 0.45, -0.1], [e * 0.64, 0.12, 0.05]], [0.24, 0.22, 0.13, 0.12], 14, 30), fur); s.add(egg(0.17, 0.1, 0.34, null, 18), 0x2c2a34, [e * 0.66, 0.1, 0.22], [0, e * 0.25, 0]); for (let i = -1; i < 2; i++) s.add(tube([[e * 0.66 + i * 0.1, 0.1, 0.45], [e * 0.68 + i * 0.13, 0.11, 0.6], [e * 0.68 + i * 0.14, 0.02, 0.7]], [0.05, 0.04, 0.01], 8, 10), 0xcabf9f); });
  s.add(egg(0.56, 0.72, 0.5, (v, u) => { v.z += 0.4 * u.y * u.y * Math.sign(u.y); v.x *= 1 + 0.2 * u.y; }, 34), fur, [0, 1.35, -0.05], [0.35, 0, 0]);
  s.shag([0, 1.45, -0.02], [0.6, 0.72, 0.56], 260, 0.3, 0.12, 0x565364, 0.6, (u) => u.z < 0.35 && u.y > -0.5, 3);
  // patched waistcoat and a belt of stolen keys
  s.add(lathe([[0.52, 0.92], [0.56, 1.2], [0.6, 1.5], [0.56, 1.72]], (v, a) => { v.z = v.z * 0.95 + (v.y - 1) ** 2 * 0.45; }, 40), grad(0x5a2f38, 0x7d4450, 0.9, 1.7)); s.add(lathe([[0.55, 0.92], [0.585, 0.98], [0.55, 1.04]], (v) => { v.z *= 0.95; }, 40), 0x3a2416);
  for (let i = 0; i < 5; i++) { const a = -0.9 + i * 0.35; s.add(new THREE.TorusGeometry(0.05, 0.016, 6, 14), 0xd0a040, [sin(a) * 0.6, 0.86, cos(a) * 0.56], [0, a, 0]); s.add(tube([[sin(a) * 0.6, 0.81, cos(a) * 0.56], [sin(a) * 0.62, 0.62, cos(a) * 0.58]], [0.016, 0.016], 6, 6), 0xd0a040); }
  // head low and forward, in a flour-sack hood
  const H = [0, 1.98, 0.62]; s.add(egg(0.37, 0.4, 0.4, (v, u) => { v.x *= 1 + 0.05 * sin(u.y * 14); if (u.y > 0.5) { v.z -= (u.y - 0.5) * 0.7; v.y += (u.y - 0.5) * 0.35; } if (u.z > 0.5) v.z += (u.z - 0.5) * 0.25; }, 40), sack, H); s.add(tube([[0, 2.42, 0.3], [-0.05, 2.62, 0.05], [0.1, 2.66, -0.15], [0.2, 2.5, -0.28]], [0.13, 0.1, 0.07, 0.02], 12, 24), 0xa88a5a); s.add(new THREE.TorusGeometry(0.34, 0.035, 8, 30), 0x5a3a22, [0, 1.72, 0.5], [1.25, 0, 0]);
  for (let i = 0; i < 7; i++) s.add(egg(0.012, 0.045, 0.012, null, 6), 0x3a2416, [-0.16 + i * 0.053, 1.82 + 0.03 * cos(i), 0.62 + 0.42], [0, 0, 0.3 * (i % 2 ? 1 : -1)]); // a stitched grin
  s.pair((e) => s.add(egg(0.115, 0.085, 0.05, null, 16), 0x120e12, [e * 0.155, 2.04, 1.01], [-0.05, e * 0.3, e * 0.25]));
  // the arm behind the door, the arm with the poker
  s.add(tube([[-0.55, 1.75, 0.15], [-1.15, 1.6, 0.1], [-1.25, 1.35, 0.55], [-1.05, 1.3, 0.85]], [0.18, 0.13, 0.12, 0.1], 14, 30), fur); s.add(tube([[0.55, 1.78, 0.15], [1.2, 1.5, -0.1], [1.45, 2.1, 0.05], [1.35, 2.45, 0.3]], [0.18, 0.14, 0.12, 0.09], 14, 30), fur); hand(s, [1.33, 2.5, 0.36], 0x4a4756, 1.7, 1, [-0.3, 0, 0.4]);
  const iron = new Sculpt(); iron.add(tube([[1.2, 2.05, 0.35], [1.33, 2.5, 0.5], [1.55, 3.3, 0.75]], [0.035, 0.035, 0.03], 8, 20), 0x3a3c44); iron.add(tube([[1.5, 3.1, 0.7], [1.66, 3.15, 0.85], [1.76, 3.36, 0.95]], [0.03, 0.03, 0.008], 8, 14), 0x3a3c44); iron.add(new THREE.TorusGeometry(0.08, 0.026, 8, 18), 0x3a3c44, [1.17, 1.95, 0.32]);
  // somebody's front door
  const d = new THREE.Group(), D = new Sculpt(), red = grad(0x7a221e, 0xc4463a, -1.1, 1.1), box = (w, h, t, c, p) => D.add(egg(w, h, t, null, 48, 12), c, p); box(0.66, 1.12, 0.07, red, [0, 0, 0]); for (const [x, y, w, h] of [[-0.29, 0.55, 0.22, 0.36], [0.29, 0.55, 0.22, 0.36], [-0.29, -0.5, 0.22, 0.44], [0.29, -0.5, 0.22, 0.44]]) { box(w, h, 0.085, C(0x5a1814), [x, y, 0]); box(w * 0.78, h * 0.86, 0.1, red, [x, y, 0]); }
  for (const e of [-1, 1]) box(0.72, 0.05, 0.06, C(0xd8ccb0), [0, e * 1.12, -0.02]); D.add(new THREE.TorusGeometry(0.1, 0.025, 8, 20), 0xe8bc4c, [0, 0.14, 0.13], [0.2, 0, 0]); D.add(egg(0.07, 0.07, 0.05, null, 14), 0xe8bc4c, [0, 0.25, 0.1]); D.add(egg(0.06, 0.06, 0.07, null, 14), 0xe8bc4c, [0.54, -0.02, 0.12]); D.add(egg(0.17, 0.03, 0.03, null, 12, 6), 0xe8bc4c, [0, -0.02, 0.1]);
  for (const y of [0.75, -0.75]) D.add(egg(0.05, 0.13, 0.05, null, 10, 6), 0x4a4a50, [-0.68, y, 0]); for (let i = 0; i < 5; i++) D.add(blade(0.22, 0.07, 0.1), 0x9a6a48, [-0.5 + i * 0.25, -1.1, 0], [PI + 0.2, 0, (i - 2) * 0.16]);
  D.mesh(lit(), d); d.position.set(-1.22, 1.24, 0.95); d.scale.setScalar(0.92); d.rotation.set(-0.06, -0.55, 0.1); g.add(d);
  // the loot on its back
  s.add(egg(0.6, 0.58, 0.5, (v, u) => { v.x *= 1 + 0.06 * sin(u.y * 9); if (u.y > 0.7) v.y += 0.1; }, 30), grad(0x4a5a48, 0x7d8a66, -0.5, 0.5), [0.1, 1.95, -0.68]); s.add(tube([[-0.4, 2.3, -0.3], [-0.5, 1.9, 0.2], [0.1, 1.5, 0.52]], [0.045, 0.045, 0.045], 8, 24), 0x6a4a2c);
  s.add(new THREE.CylinderGeometry(0.22, 0.22, 0.14, 24), 0x7a4f2c, [0.45, 2.6, -0.6], [PI / 2, 0, -0.3]); s.add(new THREE.CylinderGeometry(0.18, 0.18, 0.15, 24), 0xf0e6cc, [0.45, 2.6, -0.595], [PI / 2, 0, -0.3]); s.add(egg(0.012, 0.08, 0.01, null, 6), 0x1a1410, [0.46, 2.64, -0.51], [0, 0, -0.5]); iron.add(lathe([[0.12, 0], [0.13, 0.03], [0.03, 0.06], [0.03, 0.3], [0.07, 0.34], [0.07, 0.4]], null, 16), 0xd0a040, [-0.2, 2.4, -0.7], [-0.3, 0, 0.35], 1.3); s.add(tube([[0.1, 2.4, -0.9], [0.05, 3.0, -1.1]], [0.05, 0.04], 8, 10), 0x6a4424);
  s.mesh(lit(), g); iron.mesh(skin({ tex: 4 }), g); for (const e of [-1, 1]) ball(g, 0.05, 0xffe070, [e * 0.155, 2.035, 1.035], [1.1, 0.75, 0.6]); return g;
}

export function hush() {
  const g = new THREE.Group(), s = new Sculpt(), pale = new Sculpt(), L = lean(0.035, 1.4);
  const robe = (prof, c0, c1, n, amp, seed) => s.add(lathe(prof, (v, a, k) => { const low = (1 - k) ** 1.3, f = amp * low * sin(a * n + seed) + amp * 0.5 * low * sin(a * (n * 2 + 1)); v.x *= 1 + f; v.z *= 1 + f; if (k < 0.01) v.y += 0.35 * abs(sin(a * n / 2 + seed)); v.z -= low * 0.35; L(v); }, 84), grad(c0, c1, prof[0][1], prof[prof.length - 1][1]));
  robe([[0.95, 0.25], [0.72, 0.8], [0.5, 1.5], [0.38, 2.2], [0.3, 2.7]], 0x2a2240, 0x8a7ca8, 9, 0.16, 0); robe([[0.78, 0.95], [0.62, 1.4], [0.48, 2.0], [0.4, 2.6], [0.3, 2.95]], 0x8f88a8, 0xe6e0d8, 7, 0.13, 1); robe([[0.72, 2.0], [0.66, 2.35], [0.46, 2.75], [0.2, 3.05]], 0xb9b0c0, 0xf4eee2, 8, 0.1, 2);
  for (let i = 0; i < 16; i++) { const a = i / 16 * PI * 2, r = 0.78 + 0.16 * sin(i * 5); s.add(blade(0.9 + 0.5 * abs(sin(i * 3)), 0.2, 0.25, 0.9), 0x2e2646, [sin(a) * r, 0.75, cos(a) * r - 0.3], [PI - 0.25, a, 0]); }
  // a wide pointed cowl, and in it a mask with no mouth
  s.add(lathe([[0.3, 2.85], [0.44, 3.05], [0.5, 3.35], [0.44, 3.68], [0.24, 3.98], [0.05, 4.2]], (v, a, k) => { const f = Math.max(0, cos(a)); if (k > 0.05 && k < 0.9) v.z -= f ** 3 * 0.34 * sin(k * PI); v.z += 0.14 - (k > 0.7 ? (k - 0.7) * 1.5 : 0); v.x *= 0.92; L(v); }, 60), grad(0x6a6088, 0xe8e2da, 2.9, 4.1));
  s.add(egg(0.3, 0.4, 0.2, null, 24), 0x0c0a14, [0, 3.38, 0.2]);
  pale.add(egg(0.25, 0.37, 0.15, (v, u) => { if (u.y < 0) v.x *= 1 - 0.38 * u.y * u.y; if (u.z > 0) { v.z += 0.05 * Math.max(0, 1 - abs(u.x) * 5) * Math.max(0, 1 - abs(u.y + 0.1) * 2.4); v.z -= 0.05 * Math.max(0, 1 - Math.hypot((abs(u.x) - 0.42) * 3.5, (u.y - 0.12) * 5)); } }, 60), grad(0xcfc8cc, 0xfffaf0, -0.35, 0.2), [0, 3.38, 0.4]);
  s.pair((e) => { s.add(tube([[e * 0.045, 3.4, 0.545], [e * 0.11, 3.385, 0.545], [e * 0.19, 3.43, 0.49]], [0.012, 0.022, 0.006], 8, 16), 0x120c1c); s.add(tube([[e * 0.11, 3.36, 0.54], [e * 0.105, 3.22, 0.53], [e * 0.09, 3.12, 0.5]], [0.011, 0.009, 0.002], 6, 12), 0x6a5aa0); }); s.add(egg(0.025, 0.055, 0.02, null, 10), 0x6a5aa0, [0, 3.6, 0.53]);
  // one sleeve raised, one long finger where its lips would be
  const sl = grad(0x8f88a8, 0xe6e0d8, 1.9, 2.8); s.add(tube([[0.3, 2.72, 0.15], [0.78, 2.3, 0.3], [0.66, 2.35, 0.68], [0.42, 2.66, 0.8]], [0.17, 0.2, 0.2, 0.17], 18, 36), sl); s.add(tube([[0.66, 2.3, 0.62], [0.74, 1.95, 0.6], [0.76, 1.55, 0.5]], [0.2, 0.14, 0.02], 14, 20), sl);
  pale.add(tube([[0.42, 2.66, 0.8], [0.22, 2.9, 0.82]], [0.06, 0.055], 10, 10), 0xe8dfd4); pale.add(egg(0.085, 0.1, 0.06, null, 14), 0xe8dfd4, [0.16, 2.95, 0.81]); pale.add(tube([[0.12, 3.0, 0.82], [0.05, 3.12, 0.79], [0.01, 3.32, 0.71]], [0.033, 0.03, 0.018], 8, 16), 0xe8dfd4); for (let i = 0; i < 3; i++) pale.add(tube([[0.17 + i * 0.03, 2.98 - i * 0.04, 0.84], [0.1 + i * 0.03, 2.99 - i * 0.05, 0.92], [0.09 + i * 0.03, 2.91 - i * 0.05, 0.9]], [0.028, 0.026, 0.02], 8, 12), 0xe8dfd4);
  // the other holds a bell with no tongue
  s.add(tube([[-0.3, 2.72, 0.12], [-0.85, 2.35, 0.2], [-1.2, 2.3, 0.5]], [0.17, 0.19, 0.2], 18, 30), sl); s.add(tube([[-1.05, 2.25, 0.42], [-1.05, 1.85, 0.4], [-1.0, 1.4, 0.3]], [0.2, 0.14, 0.02], 14, 20), sl); hand(pale, [-1.28, 2.3, 0.6], 0xe8dfd4, 1.15, 1, [0, -0.6, 0]);
  const br = new Sculpt(), bx = -1.4, bz = 0.78; for (let i = 0; i < 8; i++) br.add(new THREE.TorusGeometry(0.06, 0.018, 8, 14), 0x6a5a3a, [bx, 2.2 - i * 0.095, bz], [0, i * PI / 2, 0]);
  br.add(lathe([[0.44, 0], [0.47, 0.03], [0.4, 0.1], [0.3, 0.32], [0.26, 0.55], [0.18, 0.68], [0.05, 0.73]], null, 48), grad(0x3f6a5a, 0xb8894a, 0, 0.6), [bx, 0.75, bz], [0.1, 0, 0.12]); br.add(lathe([[0.03, 0.4], [0.4, 0.03]], null, 36), 0x0a0808, [bx, 0.75, bz], [0.1, 0, 0.12]); for (const y of [0.13, 0.5]) br.add(new THREE.TorusGeometry(y < 0.3 ? 0.385 : 0.272, 0.016, 8, 40), 0x7a5a30, [bx - y * 0.1, 0.75 + y, bz + y * 0.08], [PI / 2 + 0.1, 0.12, 0]);
  s.mesh(lit({ tex: 1 }), g); pale.mesh(skin({ tex: 1, emissive: 0x2a2630 }), g); br.mesh(skin({ tex: 4, side: THREE.DoubleSide }), g); return g;
}

export function furnace() {
  const g = new THREE.Group(), s = new Sculpt(), iron = new Sculpt(), R = (i) => { const q = sin(i * 127.1 + 3.7) * 43758.5; return q - Math.floor(q); };
  // laid stone: separate blocks on a shell, each its own size and colour
  const wall = (c, r, rows, per, size, gap) => { for (let j = 0; j < rows; j++) { const y = -1 + 2 * (j + 0.5) / rows, h = Math.sqrt(1 - y * y * 0.72), n = Math.max(6, Math.round(per * h)); for (let i = 0; i < n; i++) { const a = (i + (j % 2) * 0.5) / n * PI * 2, k = j * 31 + i; if (gap && gap(a, y)) continue; const w = PI * r[0] * h / n * 1.04, t = C([0x6a5f5a, 0x7d6c60, 0x584e4c, 0x8a7464][k % 4]).lerp(C(0x1c1614), 0.2 + 0.35 * R(k)); s.add(egg(w, r[1] / rows * 1.0, size, null, 12, 5), t, [c[0] + sin(a) * r[0] * h, c[1] + y * r[1], c[2] + cos(a) * r[2] * h], [-y * 0.5, a, 0.05 * (R(k + 9) - 0.5)], 1 + 0.1 * (R(k + 4) - 0.5)); } } };
  const open = (a, y) => cos(a) > 0.72 && y > -0.55 && y < 0.38; s.add(egg(1.42, 1.5, 1.12, null, 30, 3), 0x120c0a, [0, 3.0, -0.12]); wall([0, 3.0, 0], [1.6, 1.65, 1.35], 8, 17, 0.2, open);
  // the fire door: an arch, bars, coals behind
  const arch = []; for (let i = 0; i <= 12; i++) { const a = PI * i / 12; arch.push([cos(a) * 0.78, 3.05 + sin(a) * 0.62, 1.38]); } iron.add(tube([[0.78, 2.15, 1.36], ...arch, [-0.78, 2.15, 1.36]], Array(15).fill(0.11), 10, 60), 0x3a3438); iron.add(tube([[-0.9, 2.12, 1.4], [0.9, 2.12, 1.4]], [0.12, 0.12], 10, 10), 0x3a3438); for (let i = -2; i < 3; i++) iron.add(tube([[i * 0.27, 2.12, 1.48], [i * 0.27, 3.6 - abs(i) * 0.13, 1.46]], [0.05, 0.05], 8, 10), 0x2a2628);
  for (const y of [1.75, 3.98]) iron.add(tube(Array.from({ length: 25 }, (_, i) => { const a = i / 24 * PI * 2, k = y > 3 ? 1.36 : 1.3; return [sin(a) * k * 1.06 * 1.04, y, cos(a) * k * 0.96]; }), Array(25).fill(0.09), 8, 72), 0x4a3a32);
  const fire = new THREE.Mesh(egg(0.74, 0.62, 0.2, null, 24), glow(0xb83a10)); fire.position.set(0, 2.8, 1.02); g.add(fire); for (let i = 0; i < 26; i++) ball(g, 0.1 + 0.1 * R(i), [0xff7a1e, 0xffb347, 0xd84a12, 0x3a1a10][i % 4], [(R(i + 50) - 0.5) * 1.3, 2.25 + R(i + 80) * 0.45, 1.2 + 0.1 * R(i)], [1, 0.8, 1]); const pl = new THREE.PointLight(0xff7a2a, 30, 9); pl.position.set(0, 2.7, 2.2); g.add(pl);
  // shoulders and chimneys
  s.pair((e) => { s.add(egg(0.78, 0.62, 0.75, (v, u) => { v.multiplyScalar(1 + 0.05 * sin(u.x * 9) * sin(u.z * 8 + u.y * 7)); }, 30, 3), grad(0x3a322f, 0x85756a, -0.6, 0.6), [e * 1.72, 4.05, 0], [0, 0, -e * 0.3]); });
  for (const [x, z, h, r, t] of [[-1.55, -0.35, 1.7, 0.36, 0.14], [1.5, -0.45, 1.15, 0.42, -0.2], [0.75, -0.95, 1.9, 0.3, -0.06]]) { for (let j = 0; j < Math.round(h / 0.24); j++) for (let i = 0; i < 9; i++) { const a = (i + (j % 2) / 2) / 9 * PI * 2, k = i + j * 9 + x * 10, rr = r * (1 - j * 0.035); s.add(egg(rr * 0.37, 0.12, 0.09, null, 10, 5), C([0x7a4636, 0x8c5240, 0x64382e][abs(Math.round(k)) % 3]).lerp(C(0x140e0c), j / (h / 0.24) * 0.7), [x + sin(a) * rr - t * j * 0.24, 4.3 + j * 0.245, z + cos(a) * rr], [0, a, 0]); } iron.add(new THREE.TorusGeometry(r * 0.86, 0.07, 8, 24), 0x2a2628, [x - t * h, 4.3 + h, z], [PI / 2, 0, 0]); }
  // a tired face sunk between them, with a beard of slag
  s.add(egg(0.52, 0.6, 0.5, (v, u) => { if (u.y > 0.1 && u.y < 0.45 && u.z > 0.3) v.z += 0.1; if (u.y < 0.12 && u.y > -0.12 && abs(u.x) > 0.15 && u.z > 0.3) v.z -= 0.12; }, 44, 3), grad(0x54483f, 0x9a8878, -0.5, 0.5), [0, 4.72, 0.75]); s.add(egg(0.11, 0.2, 0.15, null, 16, 2.6), 0x8a7868, [0, 4.66, 1.28], [-0.2, 0, 0]); s.pair((e) => s.add(tube([[e * 0.04, 4.9, 1.26], [e * 0.24, 4.97, 1.24], [e * 0.48, 4.8, 1.02]], [0.06, 0.1, 0.05], 10, 16), 0x3a302c));
  for (let i = 0; i < 15; i++) { const u = (i - 7) / 7, L = 0.75 + 0.5 * (1 - u * u) + 0.15 * R(i); s.add(tube([[u * 0.44, 4.5 - 0.06 * u * u, 1.2 - 0.22 * u * u], [u * 0.52, 4.25, 1.36 - 0.2 * u * u], [u * 0.45 + 0.06 * sin(i * 3), 4.4 - L, 1.36 - 0.1 * u * u]], [0.1, 0.12, 0.03], 9, 16), i % 3 ? 0x2c2624 : 0x46382f); }
  // arms of stacked rock, fists like anvils
  const rock = (p, r, k, c = [0x4a403c, 0x8a796c]) => s.add(egg(...r, (v, u) => { v.multiplyScalar(1 + 0.05 * sin(u.x * 8 + k) * sin(u.y * 9) + 0.03 * sin(u.z * 17 + k)); }, 30, 3.2), grad(c[0], c[1], -r[1], r[1]), p, [0.2 * sin(k), 0.3 * sin(k * 2), 0.15 * sin(k * 3)]);
  rock([-2.35, 3.25, 0.15], [0.46, 0.6, 0.46], 1); rock([-2.6, 2.3, 0.45], [0.52, 0.62, 0.52], 2); iron.add(new THREE.TorusGeometry(0.56, 0.1, 10, 30), 0x4a3a32, [-2.62, 1.95, 0.52], [PI / 2 - 0.2, 0, 0]); rock([-2.65, 1.25, 0.7], [0.75, 0.62, 0.72], 3, [0x2a2220, 0x6a5a50]); for (let i = 0; i < 4; i++) rock([-3.15 + i * 0.34, 0.92, 1.25], [0.2, 0.34, 0.26], 5 + i, [0x2a2220, 0x6a5a50]);
  rock([2.45, 3.55, 0.35], [0.46, 0.5, 0.56], 8); rock([2.85, 4.2, 1.0], [0.52, 0.6, 0.55], 9); iron.add(new THREE.TorusGeometry(0.56, 0.1, 10, 30), 0x4a3a32, [2.9, 4.5, 1.12], [PI / 2 + 0.3, 0, 0]); rock([2.95, 5.15, 1.35], [0.75, 0.66, 0.72], 10, [0x2a2220, 0x6a5a50]); for (let i = 0; i < 4; i++) rock([2.45 + i * 0.34, 5.35, 1.95], [0.2, 0.36, 0.28], 11 + i, [0x2a2220, 0x6a5a50]);
  s.pair((e) => { rock([e * 0.82, 1.15, 0], [0.55, 0.6, 0.55], 20 + e); rock([e * 0.95, 0.38, 0.18], [0.66, 0.42, 0.82], 24 + e, [0x2a2220, 0x6a5a50]); });
  s.mesh(skin({ tex: 3 }), g); iron.mesh(skin({ tex: 4 }), g); for (const e of [-1, 1]) ball(g, 0.07, 0xffa04a, [e * 0.2, 4.77, 1.17], [1.3, 0.55, 0.6]); return g;
}

// A thatched cottage: stone footing, plastered walls, timbers, a brick chimney. Highwick is made of them (wick.js), and Sable has one at home.
// cottageMesh({ col, roof }, seed, clay) gives its shape, the ridge running across and the door in the long front (+z); whoever builds it
// adds what you can stand on and bump into.
import * as THREE from 'three';
import { Sculpt, egg, tube, lathe } from './beasts.js';
import { P, groundAt, colliders, ramps } from './world.js';
import { glowSprite } from './fx.js';

const V3 = THREE.Vector3, rng = (s) => () => (s = (s * 16807) % 2147483647) / 2147483647;
export const EAVE = 2.95, RIDGE = 6.5, W2 = 3.4, L2 = 4.6, OVER = 0.85;
// a box with rounded edges, for a fifth of what an egg squeezed square costs
export function box(w, h, d) {
  const g = new THREE.BoxGeometry(2, 2, 2, 3, 3, 3), P = g.attributes.position, N = g.attributes.normal, H = [w / 2, h / 2, d / 2], c = Math.min(w, h, d) * 0.18, q = new V3(), i3 = [0, 0, 0];
  for (let i = 0; i < P.count; i++) { q.fromBufferAttribute(P, i); const u = [q.x, q.y, q.z]; for (let k = 0; k < 3; k++) i3[k] = Math.sign(u[k]) * (H[k] - c); q.set(...u.map((e) => Math.abs(e) > 0.9 ? Math.sign(e) : 0)).normalize(); N.setXYZ(i, q.x, q.y, q.z); P.setXYZ(i, i3[0] + q.x * c, i3[1] + q.y * c, i3[2] + q.z * c); }
  return g;
}
export function cottageMesh(h, i, clay) {
  const s = new Sculpt(), T = 0x6a4630, g = new THREE.Group(), o = new THREE.Color(), wall = new THREE.Color(h.col), R = rng(97 + i * 131);
  s.add(box(L2 * 2 + 0.3, 0.9, W2 * 2 + 0.3), (q) => o.set(0x9a9088).multiplyScalar(0.85 + 0.25 * Math.sin(q.x * 5 + i) * Math.sin(q.z * 4)), [0, 0.1, 0]); s.add(box(L2 * 2, EAVE + 0.4, W2 * 2), (q) => o.copy(wall).multiplyScalar(0.9 + 0.12 * (q.y / EAVE + 0.5)), [0, (EAVE + 0.4) / 2, 0]);
  for (const e of [-1, 1]) { const tri = new THREE.Shape(); tri.moveTo(-W2, 0); tri.lineTo(W2, 0); tri.lineTo(0, RIDGE - EAVE - 0.35); tri.closePath(); const gb = new THREE.ExtrudeGeometry(tri, { depth: 0.24, bevelEnabled: false }); s.add(gb, wall, [e * (L2 - 0.12), EAVE + 0.1, 0], [0, Math.PI / 2, 0]); s.add(tube([[e * (L2 + 0.05), EAVE, -W2], [e * (L2 + 0.05), RIDGE - 0.4, 0], [e * (L2 + 0.05), EAVE, W2]].map((q) => q), [0.13, 0.13, 0.13], 6, 2), T); s.add(box(0.2, RIDGE - EAVE - 0.4, 0.22), T, [e * (L2 + 0.05), (RIDGE + EAVE) / 2 - 0.2, 0]); }
  for (const e of [-1, 1]) { for (const x of [-L2, -1.6, 1.6, L2]) s.add(box(0.26, EAVE + 0.2, 0.2), T, [x, EAVE / 2 + 0.2, e * (W2 + 0.02)]); s.add(box(L2 * 2 + 0.2, 0.24, 0.22), T, [0, EAVE + 0.1, e * (W2 + 0.04)]); }
  s.add(box(1.5, 2.3, 0.2), 0x7a4a2c, [0, 1.35, W2 + 0.06]); s.add(box(1.75, 0.2, 0.36), T, [0, 2.56, W2 + 0.1]); s.add(box(1.9, 0.24, 0.9), 0x8f887f, [0, 0.3, W2 + 0.5]); s.add(egg(0.08, 0.08, 0.08, null, 10), 0xd8a840, [0.5, 1.35, W2 + 0.22]);
  // thatch: two thick slabs, shaggy at the eave, a rolled ridge
  const slope = Math.atan2(RIDGE - EAVE, W2 + OVER), len = Math.hypot(RIDGE - EAVE, W2 + OVER), th = new THREE.Color(h.roof); for (const e of [-1, 1]) { const sl = new THREE.BoxGeometry(L2 * 2 + 1.5, 0.5, len + 0.1, 36, 2, 14), P = sl.attributes.position; for (let k = 0; k < P.count; k++) { const x = P.getX(k), y = P.getY(k), z = P.getZ(k); if (y > 0.1) P.setY(k, y + 0.05 * Math.sin(x * 7 + Math.sin(z * 3) * 2) - 0.06 * ((z * 2.2 + 9) % 1)); if (z > len / 2 - 0.05) P.setY(k, y - 0.12 + 0.1 * Math.sin(x * 11)); if (Math.abs(x) > L2 + 0.7) P.setY(k, y * 0.6 - 0.05); } sl.computeVertexNormals();
    s.add(sl, (q) => o.copy(th).multiplyScalar(0.74 + 0.3 * Math.abs(Math.sin(q.x * 9 + Math.sin(q.z * 4) * 1.5)) + 0.12 * Math.sin(q.z * 14)), [0, (RIDGE + EAVE) / 2 - 0.22, e * (W2 + OVER) / 2], [e * slope, 0, 0], [1, 1, e]); }
  s.add(tube([[-L2 - 0.8, RIDGE + 0.02, 0], [0, RIDGE - 0.04, 0], [L2 + 0.8, RIDGE + 0.02, 0]], [0.32, 0.3, 0.32], 10, 16), (q) => o.copy(th).multiplyScalar(0.8 + 0.2 * Math.sin(q.x * 6)));
  const cx = (i % 2 ? 1 : -1) * 2.7; for (let k = 0; k < 7; k++) s.add(box(1.25 - k * 0.03, 0.62, 1.15 - k * 0.03), o.set(0xa05a44).multiplyScalar(0.85 + R() * 0.3).clone(), [cx + (R() - 0.5) * 0.06, 4.7 + k * 0.56, (R() - 0.5) * 0.06], [0, (R() - 0.5) * 0.05, 0]); s.add(box(1.5, 0.3, 1.4), 0x8a8078, [cx, 8.45, 0]); s.add(lathe([[0.36, 0], [0.42, 0.5], [0.33, 0.62], [0.26, 0.5], [0.24, 0.05]], null, 16), 0xb8683c, [cx, 8.55, 0]);
  s.add(egg(0.55, 0.62, 0.55, null, 18), 0x7a5a3a, [L2 - 0.4, 0.65, W2 + 1]); for (let k = 0; k < 5; k++) s.add(tube([[0, 0, 0], [0.9, 0.02, 0]], [0.16, 0.15], 8), 0x8a6440, [-L2 + 0.2 + (k % 3) * 0.02, 0.3 + (k > 2 ? 0.3 : 0), W2 + 0.65 + (k % 3) * 0.32]);
  s.mesh(clay, g).receiveShadow = true;
  const wm = new THREE.MeshBasicMaterial({ color: 0x23222c }), ws = new Sculpt(); for (const [x, z, r] of [[-3.1, W2 + 0.08, 0], [3.1, W2 + 0.08, 0], [-3.1, -W2 - 0.08, 0], [0, -W2 - 0.08, 0], [L2 + 0.08, 0.9, 1], [-L2 - 0.08, 0.9, 1]]) ws.add(new THREE.BoxGeometry(r ? 0.1 : 1.1, 1, r ? 1.1 : 0.1), 0xffffff, [x, 1.75, z]); const win = ws.mesh(wm, g); win.castShadow = false;
  const fr = new Sculpt(); for (const [x, z, r] of [[-3.1, W2 + 0.12, 0], [3.1, W2 + 0.12, 0], [-3.1, -W2 - 0.12, 0], [0, -W2 - 0.12, 0], [L2 + 0.12, 0.9, 1], [-L2 - 0.12, 0.9, 1]]) { fr.add(box(r ? 0.12 : 1.4, 0.16, r ? 1.4 : 0.16), T, [x, 1.2, z]); fr.add(box(r ? 0.1 : 0.1, 1.1, 0.1), T, [x, 1.75, z]); fr.add(box(r ? 0.1 : 1.1, 0.08, r ? 1.1 : 0.1), T, [x, 1.8, z]); } fr.mesh(clay, g);
  return { g, wm, cx };
}
// Sable's: the hole in the roof you were mending the day the sun broke, the ladder up to it, and the table in the yard with three bowls.
const K = 0.85, TURN = -0.7;
export class SableHouse {
  constructor(G, clay) {
    this.G = G; const p = this.p = P('home', 8.2, -7.6), { g, wm } = cottageMesh({ col: 0xe4d8c4, roof: 0xa8843e }, 5, clay); g.position.copy(p); g.rotation.y = TURN; g.scale.setScalar(K); g.userData.level = 'home'; G.scene.add(g); wm.color.set(0x8a6a34);
    const M = new THREE.Matrix4().makeRotationY(TURN).scale(new V3(K, K, K)).setPosition(p); this.w = (x, y, z) => new V3(x, y, z).applyMatrix4(M); const w = this.w, slope = Math.atan2(RIDGE - EAVE, W2 + OVER);
    // the hole: black, with the rafters showing, straw standing up round it, and two of the new boards already on
    const s = new Sculpt(), hx = -2.3, hz = 2.05, hy = RIDGE - 0.02 - Math.tan(slope) * hz, on = (x, z, up) => [hx + x, hy - Math.sin(slope) * z + Math.cos(slope) * up, hz + Math.cos(slope) * z + Math.sin(slope) * up], R = rng(41);
    const pit = new THREE.CylinderGeometry(1, 0.96, 0.05, 11); s.add(pit, 0x17141c, on(0, 0, 0.19), [slope, 0, 0], [1.05, 1, 0.85]); for (const x of [-0.55, 0.1, 0.7]) s.add(box(0.13, 0.1, 1.75), 0x7a5434, on(x, 0, 0.23), [slope, 0, 0]);
    for (let k = 0; k < 26; k++) { const a = k / 26 * 6.283, x = Math.cos(a) * 1.05, z = Math.sin(a) * 0.86, q = on(x * 0.98, z * 0.98, 0.16), e = on(x * (1.15 + R() * 0.3), z * (1.15 + R() * 0.3), 0.2 + R() * 0.12); s.add(tube([q, e], [0.09, 0.02], 5, 2), [0xc8a454, 0xa88840, 0xb8944a][k % 3]); }
    for (const [x, t] of [[0.5, 0.05], [0.86, -0.04]]) s.add(box(0.32, 0.07, 2.1), 0xc89a5c, on(x, 0.05, 0.31), [slope, t, 0]);
    // the ladder
    const A = [-2.95, 0, W2 + 2.35], B = [-2.95, EAVE + 0.75, W2 + 0.55], at = (k, x) => [A[0] + x, A[1] + (B[1] - A[1]) * k, A[2] + (B[2] - A[2]) * k]; for (const x of [0, 0.75]) s.add(tube([at(0, x), at(1, x)], [0.06, 0.05], 7, 2), 0x8a6440); for (let k = 1; k < 9; k++) s.add(tube([at(k / 9, 0), at(k / 9, 0.75)], [0.035, 0.035], 6, 2), 0xa87c50);
    s.mesh(clay, g);
    // the table, three stools, three bowls
    const T = this.table = P('home', 1.9, -3.3), t = new Sculpt(), tg = new THREE.Group(); t.add(box(2.3, 0.12, 1.15), 0x9a6e42, [0, 0.82, 0]); for (const x of [-0.95, 0.95]) for (const z of [-0.42, 0.42]) t.add(tube([[x, 0, z], [x * 0.94, 0.8, z * 0.9]], [0.07, 0.06], 7, 2), 0x6a4a30); this.seats = [[-0.75, 1], [0.75, 1], [0, -1.05]];
    for (const [x, z] of this.seats) { t.add(lathe([[0.27, 0.42], [0.29, 0.47], [0.02, 0.5]], null, 14), 0x8a6440, [x, 0, z]); for (let k = 0; k < 3; k++) { const a = k * 2.09 + x; t.add(tube([[x + Math.cos(a) * 0.24, 0, z + Math.sin(a) * 0.24], [x + Math.cos(a) * 0.13, 0.44, z + Math.sin(a) * 0.13]], [0.04, 0.04], 6, 2), 0x6a4a30); } const bx = x * 0.95, bz = z * 0.32; t.add(lathe([[0.1, 0], [0.2, 0.1], [0.23, 0.16], [0.2, 0.15], [0.02, 0.1]], null, 16), 0xb8c8d0, [bx, 0.88, bz]); t.add(tube([[bx + 0.05, 1, bz], [bx + 0.3, 1.1, bz + 0.08]], [0.025, 0.018], 5, 2), 0x8a6440); }
    t.add(egg(0.26, 0.15, 0.17, null, 14), 0xc8904a, [0.05, 0.96, 0.02]); t.mesh(clay, tg); tg.position.copy(T); tg.rotation.y = 0.35; tg.userData.level = 'home'; G.scene.add(tg); colliders.push({ x: T.x, z: T.z, r: 0.95, top: T.y + 0.9 });
    // what you bump into, and the way up: the woodpile, then the roof
    for (const e of [-1, 1]) ramps.push({ a: w(0, EAVE + 0.12, e * (W2 + OVER)), b: w(0, RIDGE + 0.1, 0), w: (L2 + 0.75) * K, hall: 1 }); for (const x of [-2.9, 0, 2.9]) for (const z of [-1.5, 1.5]) { const q = w(x, 0, z); colliders.push({ x: q.x, z: q.z, r: 1.9 * K, top: p.y + (EAVE - 0.35) * K }); }
    { const q = w(2.7, 0, 0); colliders.push({ x: q.x, z: q.z, r: 0.5, top: p.y + 8.3 * K, bottom: p.y + 4 * K }); } for (const [x, z, r, y] of [[L2 - 0.4, W2 + 1, 0.8, 1.27], [-L2 + 0.7, W2 + 1, 0.9, 0.8]]) { const q = w(x, 0, z); G.platforms.push({ x: q.x, z: q.z, r: r * K, top: p.y + y * K, bottom: p.y - 0.2, solid: true }); }
    this.step = w(0, 0.35, W2 + 1); this.yard = w(-0.6, 0, W2 + 2.6); this.yard.y = groundAt(this.yard.x, this.yard.z, p.y + 3); this.roof = w(hx + 1.7, hy, hz + 0.35); this.roof.y = p.y + (RIDGE + 0.1 - (RIDGE - EAVE) / (W2 + OVER) * (hz + 0.35)) * K; this.yaw = TURN;
    const l = glowSprite(0xffc070, 2.2, 0.35); l.position.copy(w(3.1, 1.75, W2 + 0.5)); l.userData.level = 'home'; G.scene.add(l); this.win = l; this.wm = wm;
  }
}

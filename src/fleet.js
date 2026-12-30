// Everybody (docs/the-story.md, "Everyone"): every fishing boat of the Lantern Sea under every balloon in Highwick, and hundreds of small lights
// behind them. Juniper's is the one in front. Drawn as a few instanced meshes. dawn.js owns it; drop.js, allhands.js and dive.js show it.
import * as THREE from 'three';
import { SHELL } from './world.js';
import { glowSprite, spawn } from './fx.js';
import { Sculpt, lathe, tube, egg } from './beasts.js';
import { patchLit } from './shaders.js';
import { balloonShape } from './balloon.js';
import { boatShape } from './boat.js';
import { placeNew } from './levels.js';

const V3 = THREE.Vector3, v = new V3(), N = 44, LIGHTS = 210, ease = (k) => 1 - (1 - k) ** 3, clamp = (x) => Math.max(0, Math.min(1, x)), COLS = [0xe8603a, 0xf0c040, 0x5aa0c8, 0xe89ab0, 0x7ab870, 0xc88ad0, 0xf2e2bc];
export class Fleet {
  constructor(G) { this.G = G; this.k = 0; this.to = 0; this.t = 0; this.c = new V3(SHELL.x, SHELL.y, SHELL.z); this.took = 0; }
  build() {
    const G = this.G, g = this.g = new THREE.Group(); g.userData.level = 'shell'; const s = new Sculpt(), o = new THREE.Color(), n = 12;
    s.add(lathe([[0.7, 0], [1.1, 0.5], [2.4, 2.1], [3.8, 4.3], [4.4, 6.4], [4.2, 8.2], [3, 10.2], [1.2, 11.3], [0.04, 11.5]], (q, a) => { const k = 1 + 0.04 * Math.abs(Math.sin(a * n / 2)); q.x *= k; q.z *= k; }, 36), (q) => { const i = Math.floor((Math.atan2(q.x, q.z) / Math.PI / 2 + 1) * n) % n; return o.setScalar(i % 2 ? 1 : 0.72).multiplyScalar(0.62 + 0.38 * Math.max(0, 1 - q.y / 9)); }, [0, 3.4, 0]);
    s.add(egg(1.25, 0.95, 3, (q) => { if (q.y > 0.1) q.y = 0.1; }, 18), 0x8a5a38, [0, 0.2, 0]); for (const [x, z] of [[-0.8, -1], [0.8, -1], [-0.8, 1], [0.8, 1]]) s.add(tube([[x, 0.2, z * 1.4], [x * 0.9, 1.9, z * 0.9], [x * 0.8, 3.6, z * 0.5]], [0.05, 0.04, 0.04], 5), 0xb8a070); for (const z of [-1.2, 0, 1.2]) s.add(egg(0.32, 0.5, 0.3, null, 8), 0x4a3a40, [z * 0.2, 0.65, z]);
    const geo = s.mesh(new THREE.MeshBasicMaterial(), new THREE.Group()).geometry; this.im = new THREE.InstancedMesh(geo, new THREE.MeshLambertMaterial({ vertexColors: true, emissive: 0x4a2c14 }), N); this.im.frustumCulled = false; this.im.userData.crisp = true; g.add(this.im); this.slots = []; this.glows = [];
    for (let i = 0; i < N; i++) { const a = -2.35 + (i * 0.61803 % 1) * 4.7, r = 62 + (i * 0.377 % 1) * 80, y = -4 + (i * 0.7549 % 1) * 44; this.slots.push({ x: Math.sin(a) * r, z: Math.cos(a) * r, y, yaw: a + Math.PI + (i % 5 - 2) * 0.2, s: 1.05 + (i % 4) * 0.17, d: (i % 11) * 0.05 }); this.im.setColorAt(i, o.setHex(COLS[i % COLS.length])); if (i % 2 === 0) { const l = glowSprite(0xffb450, 9, 0.75); g.add(l); this.glows.push(l); } else this.glows.push(null); }
    this.dots = new THREE.InstancedMesh(new THREE.OctahedronGeometry(0.5, 1), new THREE.MeshBasicMaterial({ color: 0xffd078, fog: false }), LIGHTS); this.dots.frustumCulled = false; this.dots.userData.crisp = true; g.add(this.dots); this.m = new THREE.Matrix4(); this.q = new THREE.Quaternion(); this.e = new THREE.Euler(); this.sc = new V3();
    const L = this.lead = new THREE.Group(), b = boatShape({ hull: 0xd8783a, trim: 0xf6e2b0 }), e = balloonShape([0xf0a030, 0xfff0d0, 0xd8583a]); b.sail.visible = false; b.g.scale.setScalar(1.9); L.add(b.g); e.g.children[1].visible = false; e.g.scale.setScalar(1.5); e.g.position.y = 3; L.add(e.g); const ro = new Sculpt(); for (const [x, z] of [[-1.9, 3], [1.9, 3], [-1.9, -3], [1.9, -3]]) ro.add(tube([[x, 0.8, z], [x * 0.8, 5, z * 0.6], [x * 0.68, 9.2, z * 0.4]], [0.07, 0.06, 0.06], 6), 0xd8c090); ro.mesh(patchLit(new THREE.MeshLambertMaterial({ vertexColors: true })), L); const l = this.lamp = glowSprite(0xffc060, 7, 0.9); l.position.set(0, 2.4, 3.6); L.add(l); g.add(L); L.traverse((q) => { q.userData.crisp = true; q.frustumCulled = false; }); this.pf = { x: 0, z: 0, r: 2, top: -1e4, bottom: -1e4, solid: true, vx: 0, vy: 0, vz: 0 }; G.platforms.push(this.pf);
    G.scene.add(g); placeNew(g); this.at = new V3(); this.pose(0);
  }
  show(k = 1, now) { if (!this.g) this.build(); this.g.visible = true; this.to = k; if (now) this.k = k; }
  hide() { if (this.g) this.g.visible = false; this.k = this.to = 0; this.took = 0; if (this.pf) this.pf.top = this.pf.bottom = -1e4; }
  get on() { return !!this.g && this.g.visible; }
  pose(dt) {
    const c = this.c, t = this.t, m = this.m; this.slots.forEach((q, i) => { const k = ease(clamp(this.k * 1.6 - q.d)), taken = i % 3 === 0 ? this.took : 0, x = c.x + q.x, y = c.y + q.y - (1 - k) * 190 + Math.sin(t * 0.7 + i * 1.7) * 1.4, z = c.z + q.z; v.set(x, y, z); if (taken > 0 && this.hand) v.lerp(this.hand, ease(taken)); const s = q.s * (1 - taken * 0.92); this.im.setMatrixAt(i, m.compose(v, this.q.setFromEuler(this.e.set(Math.sin(t * 0.8 + i) * 0.05, q.yaw, Math.cos(t * 0.6 + i * 2) * 0.05)), this.sc.set(s, s, s))); const l = this.glows[i]; if (l) { l.position.copy(v).y += 3.4 * s; l.scale.setScalar(9 * s * (0.9 + 0.1 * Math.sin(t * 9 + i * 3)) * k + 0.01); } }); this.im.instanceMatrix.needsUpdate = true;
    for (let i = 0; i < LIGHTS; i++) { const a = -2.7 + (i * 0.61803 % 1) * 5.4, r = 150 + (i * 0.7549 % 1) * 190, k = ease(clamp(this.k * 1.8 - (i % 17) * 0.05)); v.set(c.x + Math.sin(a) * r, c.y - 40 + (i * 0.569 % 1) * 120 - (1 - k) * 220 + Math.sin(t * 0.6 + i) * 2, c.z + Math.cos(a) * r); const s = (1.1 + Math.sin(t * 3 + i * 2.3) * 0.3) * k + 0.001; this.dots.setMatrixAt(i, m.compose(v, this.q.identity(), this.sc.set(s, s, s))); } this.dots.instanceMatrix.needsUpdate = true;
    const k = ease(clamp(this.k * 1.5)); this.at.set(c.x + 9, c.y + 9 - (1 - k) * 120 + Math.sin(t * 0.9) * 0.4, c.z + 54); if (this.perch) this.at.copy(this.perch); this.lead.position.copy(this.at); this.lead.rotation.set(Math.sin(t * 0.8) * 0.03, Math.PI + 0.3, Math.sin(t * 0.7) * 0.04); const y = this.at.y + 0.75; this.pf.vy = 0; this.pf.x = this.at.x; this.pf.z = this.at.z; this.pf.top = y; this.pf.bottom = y - 0.6; this.lamp.material.opacity = 0.8 + Math.sin(t * 11) * 0.1;
  }
  update(dt) { if (!this.on) return; this.t += dt; this.k += Math.sign(this.to - this.k) * Math.min(Math.abs(this.to - this.k), dt * 0.24); this.pose(dt); if (Math.random() < dt * 8) { const q = this.slots[Math.floor(Math.random() * N)]; spawn(v.set(this.c.x + q.x, this.c.y + q.y + 3, this.c.z + q.z), { x: 0, y: 2, z: 0 }, { color: 0xffc060, life: 1.4, size: 0.8 }); } }
}

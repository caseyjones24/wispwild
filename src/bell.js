// The Diving Bell: a dungeon on an islet east of Bubblemere, built on its rule (its anemones and bubbles are
// Bubblemere's own, added with Bub.addWell).
//   The ground: an anemone under the first floor. Ride its bubble up.
//   The first floor: an anemone whose bubble hovers above the second floor's height. Ride it and gust it across.
//   The second floor: a coral stair winds round a column to the top, but its steps stand only while a bubble rests in
//   the cradle: blow a bubble from the second floor's anemone and gust it into the cradle, which holds it (fire pops it).
//   The top: the garrison, and a chest with the Bubble Ward (a fall costs no heart, once every 20 seconds) and a sun shard.
// State key `bell` ({ seen, done }).
import * as THREE from 'three';
import { Dungeon } from './dungeon.js';
import { colliders } from './world.js';
import { patchLit } from './shaders.js';
import { sfx } from './audio.js';
import { burst } from './fx.js';

const F1 = 8, F2 = 12, TOP = 23, STEPS = 7;

export class Bell extends Dungeon {
  constructor(G) {
    super(G, { key: 'bell', isle: 'bbell', home: 'bub', level: 'bub', world: 'bub', short: 'Diving Bell', title: 'The Diving Bell', where: 'east of Bubblemere', tagline: 'Ride, sail, hold',
      mission: 'Reach the top of the Diving Bell', hint: 'The coral stair stands only while a bubble rests in its cradle.', stone: 0x4a7a80, prize: { name: 'The Bubble Ward', desc: 'A fall costs no heart, once every 20 seconds', color: 0x9ae8ff } });
    const C = this.C, y0 = this.y0, dir = this.dir, side = this.side, B = G.bub;
    const at = (a, b, y) => C.clone().addScaledVector(dir, a).addScaledVector(side, b).setY(y0 + y);
    this.f1 = at(0, -5, F1); this.floor(this.f1, this.f1.y, 3.2, 0x9ae8ff);
    this.f2 = at(0, 9.5, F2); this.floor(this.f2, this.f2.y, 3.4, 0x9ae8ff);
    const K = this.K = at(-7, 4, 0), T = this.T = at(-7, 4, TOP); this.floor(T, T.y, 2.8, 0x9ae8ff); this.beam(T, 0x9ae8ff); this.makeChest(T.clone().addScaledVector(side, -1), 0x2a4a50, 0x9ae8ff);
    const colM = patchLit(new THREE.MeshLambertMaterial({ color: 0xd07a8a, flatShading: true })), col = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(1.1, 1.4, TOP, 8), colM)); col.position.copy(K).setY(y0 + TOP / 2 - 0.6);
    colliders.push({ x: K.x, z: K.z, r: 1.25, top: y0 + TOP - 0.6 });
    // the stair: steps on a circle round the column, starting by the second floor
    const toF2 = Math.atan2(this.f2.z - K.z, this.f2.x - K.x); this.stepM = new THREE.MeshLambertMaterial({ color: 0xffa8c0, emissive: 0x3a1020, transparent: true, opacity: 0.25 });
    this.steps = []; for (let k = 0; k < STEPS; k++) { const a = toF2 - k * 0.7, p = K.clone().add(new THREE.Vector3(Math.cos(a) * 4.2, 0, Math.sin(a) * 4.2)); p.y = y0 + F2 + 1.4 * (k + 1);
      const m = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(1.45, 1.05, 0.4, 12), this.stepM)); m.position.copy(p).setY(p.y - 0.2); const plat = { x: p.x, z: p.z, r: 1.4, top: p.y, bottom: p.y - 0.4, solid: false }; G.platforms.push(plat); this.steps.push({ p, m, plat }); }
    // the cradle, hanging off the second floor
    this.cradle = at(3.4, 11.5, F2 + 2.5); const ring = this.lv(new THREE.Mesh(new THREE.TorusGeometry(1.3, 0.18, 6, 16), colM)); ring.position.copy(this.cradle); ring.rotation.x = Math.PI / 2; this.cradleGlow = ring;
    const w0 = B.addWell(at(-4.4, -5, 0), F1 + 1.2), w1 = B.addWell(at(0, -3.2, F1), F2 - F1 + 1.4), w2 = B.addWell(at(0.4, 9.5, F2), 2.5); this.w = [w0, w1, w2];
    this.held = null;
  }
  tick(dt) { const G = this.G, B = G.bub; if (!B) return;
    if (this.held && !B.bubbles.includes(this.held)) { this.held = null; sfx('pop'); }
    if (!this.held) for (const b of B.bubbles) if (b.pos.distanceTo(this.cradle) < 1.6) { this.held = b; b.held = this.cradle.clone(); sfx('chime'); burst(this.cradle, { n: 30, color: 0xffa8c0, speed: 4, life: 0.6, size: 0.4 }); G.hintOnce('bell-cradle', 'The cradle holds the bubble: the coral stair stands.', 6); break; }
    const on = !!this.held; for (const s of this.steps) s.plat.solid = on; this.stepM.opacity += ((on ? 1 : 0.25) - this.stepM.opacity) * Math.min(1, dt * 6); this.stepM.transparent = this.stepM.opacity < 0.99; }
  prize() {}
}

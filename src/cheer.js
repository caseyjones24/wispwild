// What finishing a task leaves behind: a few fireworks over the place, and flowers that stay there for good. Finish everything an isle has
// and it gets a proper show. Colour is never held back for this: the heartstone still wakes the whole isle at once.
// State key `cheer` { spots: { main: [[x, y, z], ...] }, all: { main: 1 } }.
import * as THREE from 'three';
import { surfaceAt, lakeAt, LEVEL_OF } from './world.js';
import { patchLit } from './shaders.js';
import { flowerGeo } from './flora.js';
import { burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { placeNew } from './levels.js';

const COL = [0xffd070, 0xff8a9a, 0x8ad8ff, 0xb8f08a, 0xd0a8ff, 0xffa860], EACH = 26, MOST = 24, v = new THREE.Vector3();
export class Cheer {
  constructor(G) { this.G = G; const s = this.S = G.state.cheer = { spots: {}, all: {}, ...(G.state.cheer || {}) }; this.shells = []; this.beds = {}; this.askT = 0; this.geo = flowerGeo().clone().scale(1.5, 1.15, 1.5); this.mat = patchLit(new THREE.MeshLambertMaterial({ emissive: 0x1c1c1c, vertexColors: true, side: THREE.DoubleSide })); for (const lv in s.spots) this.bed(lv); }
  won(lv, at) { // called by Missions.win
    const L = this.S.spots[lv] = this.S.spots[lv] || [], q = surfaceAt(at.x, at.z); this.show(at, 5);
    if (q && Math.abs(q.y - at.y) < 5 && LEVEL_OF(q.id) === lv && !lakeAt(at.x, at.z, true) && L.length < MOST) { L.push([+at.x.toFixed(1), +q.y.toFixed(1), +at.z.toFixed(1)]); this.bed(lv); burst(v.set(at.x, q.y + 0.5, at.z), { n: 40, color: 0xffc0e0, speed: 5, life: 1.2, size: 0.4, up: 3 }); }
    this.askT = 1;
  }
  show(at, n, wide = 12) { for (let i = 0; i < n; i++) { const a = i * 2.4 + at.x; this.shells.push({ t: 0.3 + i * 0.55, x: at.x + Math.cos(a) * wide, y: at.y + 1, z: at.z + Math.sin(a) * wide, top: at.y + 19 + (i % 3) * 4, c: COL[(i + this.shells.length) % COL.length], up: 0 }); } }
  bed(lv) { // the flowers of one isle, in one mesh
    const L = this.S.spots[lv], old = this.beds[lv]; if (old) { this.G.scene.remove(old); old.dispose(); } if (!L || !L.length) return;
    const m = this.beds[lv] = new THREE.InstancedMesh(this.geo, this.mat, L.length * EACH), M = new THREE.Matrix4(), q = new THREE.Quaternion(), up = new THREE.Vector3(0, 1, 0), c = new THREE.Color(), p = new THREE.Vector3(), k = new THREE.Vector3(); let n = 0;
    L.forEach(([x, y, z], i) => { let seed = Math.abs(Math.round(x * 13 + z * 7)) % 2147483646 + 1; const r = () => (seed = (seed * 16807) % 2147483647) / 2147483647;
      for (let j = 0; j < EACH; j++) { const a = r() * 6.283, d = 0.7 + Math.sqrt(r()) * 3.6, fx = x + Math.cos(a) * d, fz = z + Math.sin(a) * d, s = surfaceAt(fx, fz), sc = 0.75 + r() * 0.6, tint = Math.floor(r() * 3), turn = r() * 6.283; if (!s || Math.abs(s.y - y) > 1.6) continue;
        m.setMatrixAt(n, M.compose(p.set(fx, s.y, fz), q.setFromAxisAngle(up, turn), k.set(sc, sc, sc))); m.setColorAt(n++, c.setHex(COL[(i + tint) % COL.length])); } });
    m.count = n; m.frustumCulled = false; m.userData.level = lv; this.G.scene.add(m); placeNew(m);
  }
  update(dt) {
    for (let i = this.shells.length - 1; i >= 0; i--) { const q = this.shells[i]; if ((q.t -= dt) > 0) continue;
      if (q.up === 0) sfx('jump'); q.up += dt; const y = q.y + (q.top - q.y) * Math.min(1, q.up / 0.8); spawn(v.set(q.x, y, q.z), { x: 0, y: -2, z: 0 }, { color: 0xffe8b0, life: 0.5, size: 0.7 });
      if (q.up >= 0.8) { this.shells.splice(i, 1); sfx('pop'); burst(v.set(q.x, q.top, q.z), { n: 60, color: q.c, speed: 11, life: 1.5, size: 0.9 }); burst(v, { n: 16, color: 0xffffff, speed: 4, life: 0.8, size: 0.7 }); } }
    if (this.askT > 0 && !this.G.celeb && !this.G.cut && (this.askT -= dt) <= 0) this.all();
  }
  all() { // the very last thing on an isle's list?
    const G = this.G, lv = G.level, g = G.atlas?.goals(lv); if (!g || this.S.all[lv] || g.rows.length < 4 || g.rows.some((r) => r.n < r.of)) return;
    this.S.all[lv] = 1; this.show(G.player.pos, 16, 18); G.ui.banner('everything done', g.title, 'There\'s nothing left on your list here'); sfx('fanfare'); G.addMotes(50); G.save();
  }
}

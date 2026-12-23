// The Scalehouse: Teeterfall's dungeon, on an islet east of the meadow. Its scales are Teeterfall's own (Tee.addScale),
// so every rule holds: the heavier pan sinks, water weighs one, a stone two, you one and a half.
//   The ground: a scale whose far pan sits under a drip that adds a splash every few seconds, so it keeps sinking and
//   the pan by the table stays up out of reach. Boil the far pan dry, drop a stone into the near pan before the drip
//   fills the far one again, step on, and give the far pan a stone: it sinks and lifts you to the table.
//   The table: a catapult. Load its far pan, stand on the near one, burn the rope: it throws you to the top.
//   The top: the garrison, and a chest with the Tumbler's Sash (a second dodge in the air) and a sun shard.
// State key `scalehouse` ({ seen, done }).
import * as THREE from 'three';
import { Dungeon } from './dungeon.js';
import { patchLit } from './shaders.js';
import { colliders } from './world.js';
import { sfx } from './audio.js';
import { burst } from './fx.js';

const DRIP = 3;

export class Scalehouse extends Dungeon {
  constructor(G) {
    super(G, { key: 'scalehouse', isle: 'tscale', home: 'tee', level: 'tee', world: 'tee', short: 'Scalehouse', title: 'The Scalehouse', where: 'east of Teeterfall', tagline: 'Weigh, wait, throw',
      mission: 'Reach the top of the Scalehouse', hint: 'The drip keeps filling the far pan. Boil it dry, then be quick.', stone: 0xa08a70, prize: { name: 'The Tumbler\'s Sash', desc: 'Dodge a second time in the air', color: 0xe8c060 } });
    const T = G.tee, C = this.C, y0 = this.y0, dir = this.dir, side = this.side, at = (a, b, y) => C.clone().addScaledVector(dir, a).addScaledVector(side, b).setY(y0 + y);
    const F1 = 7.9; // the table stands as high as a pan rises (two drops and a little)
    // the table: a wide disc on a thick column
    this.f1 = at(2, 0, F1); this.floor(this.f1, this.f1.y, 6.5, 0xe8c060); const colM = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a6038, flatShading: true }));
    const col = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(1.4, 1.8, F1, 10), colM)); col.userData.look = 'brick'; col.position.copy(this.f1).setY(y0 + F1 / 2 - 0.6); colliders.push({ x: this.f1.x, z: this.f1.z, r: 1.8, top: this.f1.y - 0.7 });
    // the top: a column at the far side
    const TP = at(13, 0, 0); this.T = TP.clone().setY(y0 + F1 + 7); this.floor(this.T, this.T.y, 4, 0xe8c060); const tc = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(2.2, 2.8, this.T.y - y0, 10), this.stoneM)); tc.userData.look = 'brick'; tc.position.copy(TP).setY((this.T.y + y0) / 2 - 0.6);
    colliders.push({ x: TP.x, z: TP.z, r: 2.6, top: this.T.y - 0.7 }); this.beam(this.T, 0xe8c060); this.makeChest(this.T.clone().addScaledVector(dir, 1.6), 0x6a4a28, 0xe8c060);
    // the ground scale: C by the table's edge, D out under the drip
    const pC = at(2, -8.3, 0), pv = at(2 - 4.6, -8.3, 0); this.drop = T.addScale(T.pivotOver(pv), dir, { water: [3, 0] }); // pan 0 (D) out under the drip, pan 1 (C) by the table
    this.D = this.drop.pans[0]; this.Cp = this.drop.pans[1];
    // the drip: a spout on a post over D
    { const d0 = this.D.at, sp = at(2 - 9.2, -8.3 + 2.6, 0); const post = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(0.3, 0.4, 11.5, 8), this.stoneM)); post.position.copy(sp).setY(y0 + 5.75);
      const arm = this.lv(new THREE.Mesh(new THREE.BoxGeometry(0.4, 0.4, 2.8), this.stoneM)); arm.position.set((sp.x + d0.x) / 2, y0 + 11.3, (sp.z + d0.z) / 2); arm.lookAt(d0.x, y0 + 11.3, d0.z);
      this.spout = new THREE.Vector3(d0.x, y0 + 11, d0.z); const head = this.lv(new THREE.Mesh(new THREE.ConeGeometry(0.4, 0.7, 8), patchLit(new THREE.MeshLambertMaterial({ color: 0xc8a050 })))); head.position.copy(this.spout); head.rotation.x = Math.PI;
      this.dropM = this.lv(new THREE.Mesh(new THREE.SphereGeometry(0.22, 8, 6), new THREE.MeshLambertMaterial({ color: 0x5ab0e8, emissive: 0x10304a }))); this.dropM.visible = false; }
    this.dripT = DRIP; this.fall = -1;
    // the catapult on the table: its near pan at the edge toward the top, so it throws you away from its post
    this.cat = T.addScale(this.f1.clone().setY(this.f1.y + T.LIFT), dir.clone().negate(), { base: [1, 0], rope: 0, to: this.T.clone().addScaledVector(side, -0.8), floorY: this.f1.y });
  }
  tick(dt) { // the drip: a splash into D every few seconds, while it holds less than three
    const D = this.drop, q = this.D.g.position;
    if (this.fall >= 0) { this.fall += dt * 1.6; const y = this.spout.y - (this.spout.y - q.y) * this.fall * this.fall; this.dropM.position.set(q.x, y, q.z); if (this.fall >= 1) { this.fall = -1; this.dropM.visible = false; if (D.water[0] < 3) { D.water[0]++; sfx('splash'); burst(q.clone().setY(q.y + 0.3), { n: 12, color: 0x8ad0ff, speed: 3, life: 0.4, size: 0.3 }); } } }
    else if (D.water[0] < 3 && (this.dripT -= dt) <= 0) { this.dripT = DRIP; this.fall = 0; this.dropM.visible = true; }
  }
  prize() {}
}

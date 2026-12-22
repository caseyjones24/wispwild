// The Thunder Tower: a dungeon on an islet south of Stormcrest, built on its rules (its clouds and fire bowls are added
// to Stormcrest's own lists, so they lift, sail, soak and strike just like the rest).
//   The ground floor: light the bowl and get a cloud over it; its hot air carries the cloud up past the first floor.
//   The first floor: two short lightning rods. Soak the cloud there into a thundercloud and sail it over both: the seal of
//     light round the top breaks.
//   Up to the top: light the bowl on the first floor and ride a cloud up its hot air to the top.
//   The top: the garrison, and a chest with the Thunder Crest (a ground pound calls lightning down on foes close by) and a
//     sun shard.
// State key `stormtower` ({ seen, rods: [..], done }).
import * as THREE from 'three';
import { colliders } from './world.js';
import { burst, glowSprite, spawn } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Brazier } from './entities.js';
import { patchLit } from './shaders.js';
import { Dungeon } from './dungeon.js';

const F1 = 12, F2 = 24;
const v3 = new THREE.Vector3();

export class StormTower extends Dungeon {
  constructor(G) {
    super(G, { key: 'stormtower', isle: 'stower', home: 'storm', level: 'storm', world: 'storm', short: 'tower', title: 'The Thunder Tower', where: 'south of Stormcrest', tagline: 'Lift, soak, strike, rise',
      mission: 'Break the seal of the Thunder Tower', hint: 'Light the bowl and push a cloud over it. Hot air lifts clouds.', stone: 0x5a6070, prize: { name: 'The Thunder Crest', desc: 'A ground pound calls lightning down on foes close by', color: 0xbfd8ff } });
    const C = this.C, y0 = this.y0, dir = this.dir, side = this.side, lv = this.lv, St = G.storm, S = this.S; S.rods = S.rods || [0, 0];
    const Fc = this.F1c = C.clone().addScaledVector(dir, 3); Fc.y = y0 + F1; this.floor(Fc, Fc.y, 6.5, 0xbfd8ff);
    const T = C.clone().addScaledVector(dir, 11); T.y = y0 + F2; this.floor(T, T.y, 5.5, 0xbfd8ff); this.beam(T, 0xbfd8ff); this.makeChest(T.clone().addScaledVector(dir, 1.6), 0x3a4050, 0xbfd8ff);
    this.columns(C.clone().addScaledVector(dir, 4), 5, 11.5, F2 - 1, 0.2);
    // the seal round the top
    this.seal = lv(new THREE.Mesh(new THREE.SphereGeometry(5.9, 24, 12, 0, 6.283, 0, Math.PI / 2), new THREE.MeshBasicMaterial({ color: 0xbfd8ff, transparent: true, opacity: 0.22, depthWrite: false, side: THREE.DoubleSide })));
    this.seal.position.copy(T); this.sealCol = { x: T.x, z: T.z, r: 5.6, top: T.y + 6, bottom: T.y - 1.5 }; colliders.push(this.sealCol);
    // two fire bowls, Stormcrest's own
    const bowl = (p, si) => { const b = new Brazier('stormT' + si, p, G.scene); b.obj.userData.level = 'storm'; b.isle = 'storm'; b.si = si; St.bowls.push(b); G.allLamps.push(b); return b; };
    const bA = C.clone().addScaledVector(dir, -6.5); bA.y = y0; const bB = C.clone().addScaledVector(dir, 2); bB.y = y0 + F1; this.bowls = [bowl(bA, 3), bowl(bB, 4)];
    colliders.push({ x: bA.x, z: bA.z, r: 0.9, top: y0 + 1.5, bottom: y0 - 1 }, { x: bB.x, z: bB.z, r: 0.9, top: bB.y + 1.5, bottom: bB.y - 1 });
    // two clouds, Stormcrest's own
    const puff = new THREE.IcosahedronGeometry(1, 2); let seed = 77; const R = () => (seed = (seed * 16807) % 2147483647) / 2147483647;
    const cloud = (p, i) => { const g = lv(new THREE.Group()); g.position.copy(p); for (let k = 0; k < 7; k++) { const m = new THREE.Mesh(puff, St.cloudM), a = k / 7 * 6.283, d = k ? 1.5 + R() * 0.6 : 0; m.position.set(Math.cos(a) * d, (R() - 0.3) * 0.5, Math.sin(a) * d); m.scale.set(1.5 + R() * 0.6, 0.8 + R() * 0.4, 1.5 + R() * 0.6); g.add(m); }
      const spark = glowSprite(0xbfd8ff, 0.01, 0.9); spark.position.y = -0.6; g.add(spark); const plat = { x: p.x, z: p.z, r: 2.7, top: p.y + 0.7, bottom: p.y + 0.3, solid: true, vx: 0, vz: 0, cloud: true }; G.platforms.push(plat);
      const c = { i, home: p.clone(), pos: p.clone(), vel: new THREE.Vector3(), alt: p.y, rest: p.y, g, plat, spark, wet: 0, thunder: 0, strikeT: 1, bolt: null, idle: 0 }; St.clouds.push(c); return c; };
    const cA = C.clone().addScaledVector(dir, -6.5).addScaledVector(side, 5.5); cA.y = y0 + 2.4; const cB = Fc.clone().addScaledVector(side, -2.5).addScaledVector(dir, 1); cB.y = Fc.y + 2.4; this.clouds = [cloud(cA, 10), cloud(cB, 11)];
    // two short rods on floor 1
    const copper = patchLit(new THREE.MeshLambertMaterial({ color: 0xc07a4a, flatShading: true }));
    this.rods = [1, -1].map((sg, i) => { const p = Fc.clone().addScaledVector(side, sg * 4.6).addScaledVector(dir, -1.5), g = lv(new THREE.Group()); g.position.copy(p); const pole = new THREE.Mesh(new THREE.CylinderGeometry(0.12, 0.2, 2.2, 6), copper); pole.position.y = 1.1; g.add(pole);
      const ball = new THREE.Mesh(new THREE.SphereGeometry(0.4, 12, 8), copper); ball.position.y = 2.3; g.add(ball); const glow = glowSprite(0xbfd8ff, 0.01, 0.95); glow.position.y = 2.3; g.add(glow); colliders.push({ x: p.x, z: p.z, r: 0.5, top: p.y + 2.4, bottom: p.y - 1 });
      return { i, p, top: p.clone().setY(p.y + 2.4), ball, glow }; });
  }
  restoreMore() { const S = this.S, Ss = this.G.state.storm; S.rods.forEach((v, i) => { if (v) this.strike(this.rods[i], true); }); this.bowls.forEach((b) => { if (Ss.fires?.[b.si]) b.light(this.G, true); }); }
  strike(r, quiet) { const S = this.S; S.rods[r.i] = 1; r.ball.material = new THREE.MeshBasicMaterial({ color: 0xdfeaff }); const both = S.rods.every(Boolean);
    if (both) { this.seal.visible = false; const i = colliders.indexOf(this.sealCol); if (i >= 0) colliders.splice(i, 1); }
    if (quiet) return; this.G.storm.zap(this.clouds[1].pos, r.top); rumble(0.8, 0.6, 300); burst(r.top, { n: 50, color: 0xdfeaff, speed: 7, life: 0.8, size: 0.5, up: 3 });
    if (both) { sfx('chime'); this.G.ui.banner('both rods sing', 'The seal breaks', 'Ride a cloud up to the top'); } else this.G.ui.hint('One rod struck. One more.', 4); this.G.save(); }
  pound(p) { if (!this.S.done) return; const G = this.G; let n = 0; for (const g of G.gloomlings) if (!g.dead && g.pos.distanceTo(p) < 6 && n < 4) { n++; g.damage(2, p, G, 6, true); burst(g.pos.clone().setY(g.pos.y + 1.2), { n: 30, color: 0xdfeaff, speed: 6, life: 0.5, size: 0.4, up: 4 });
      for (let k = 0; k < 10; k++) spawn(v3.set(g.pos.x, g.pos.y + 1 + k * 0.8, g.pos.z), { x: (Math.random() - 0.5) * 2, y: 2, z: (Math.random() - 0.5) * 2 }, { color: 0xeef4ff, life: 0.3, size: 0.35 }); }
    if (n) { sfx('thunder', 0.6); G.ui.flash?.(0.12, '#dfeaff'); } }
  tick(dt) { const S = this.S; for (const r of this.rods) r.glow.scale.setScalar(S.rods[r.i] ? 3.5 + Math.sin(this.t * 5 + r.i) * 0.5 : 0.01);
    if (this.seal.visible) this.seal.material.opacity = 0.18 + Math.sin(this.t * 2) * 0.05;
    for (const c of this.G.storm.clouds) if (c.thunder > 0) for (const r of this.rods) if (!S.rods[r.i] && Math.hypot(c.pos.x - r.p.x, c.pos.z - r.p.z) < 4 && Math.abs(c.pos.y - r.top.y) < 6) this.strike(r); }
}

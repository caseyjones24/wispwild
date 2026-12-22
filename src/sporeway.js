// The Sporeway: a dungeon on an islet east of Capwood, built on its rule (its mushrooms are Capwood's own, added with
// Cap.addShroom, so tide grows them, ember shrinks them and a gust tilts them like the rest).
//   The ground: a bud under the first floor. Grow it with tide and bounce up.
//   The first floor: a small cap at the edge. Grow it and gust it towards the second floor: it throws you across.
//   The second floor: a big cap tilted out over the edge. Burn it down to nothing (a cap burnt bare grows back
//   straight), grow it again and bounce to the top.
//   The top: the garrison, and a chest with the Springcap (a ground pound throws you back up) and a sun shard.
// State key `sporeway` ({ seen, done }). Its caps are saved with Capwood's (`cap.sizes`, `cap.dirs`).
import * as THREE from 'three';
import { Dungeon } from './dungeon.js';

const F1 = 7, F2 = 8, TOP = 17;

export class Sporeway extends Dungeon {
  constructor(G) {
    super(G, { key: 'sporeway', isle: 'cspore', home: 'cap', level: 'cap', world: 'cap', short: 'Sporeway', title: 'The Sporeway', where: 'east of Capwood', tagline: 'Grow, tilt, burn',
      mission: 'Reach the top of the Sporeway', hint: 'The caps here follow Capwood\'s rule. A cap burnt down to nothing grows back straight.', stone: 0x5a4a5e, prize: { name: 'The Springcap', desc: 'A ground pound throws you back up', color: 0xd8a0ff } });
    const C = this.C, y0 = this.y0, dir = this.dir, side = this.side, Cp = G.cap;
    const at = (a, b, y) => C.clone().addScaledVector(dir, a).addScaledVector(side, b).setY(y0 + y);
    this.f1 = at(0, -5, F1); this.floor(this.f1, this.f1.y, 3.2, 0xd8a0ff);
    this.f2 = at(0, 14.5, F2); this.floor(this.f2, this.f2.y, 3.4, 0xd8a0ff);
    const T = this.T = at(2.4, 8.4, TOP); this.floor(T, T.y, 3.2, 0xd8a0ff); this.beam(T, 0xd8a0ff); this.makeChest(T.clone().addScaledVector(dir, 1.2), 0x3a2a3a, 0xd8a0ff);
    this.columns(C, 6, 10.5, 12, 0.3);
    const out = side.clone().multiplyScalar(-1).add(dir.clone().multiplyScalar(-0.4)).normalize(); // f2's cap starts tilted away from the top
    const m2 = Cp.addShroom(at(-2.4, 15.6, F2), 2); if (!G.state.cap.dirs[m2.i] && !G.state.sporeway.straight) { m2.dir = out.clone(); Cp.shape(m2); }
    this.m = [Cp.addShroom(at(-4.4, -5, 0), 0), Cp.addShroom(at(0, -2.6, F1), 1), m2];
  }
  prize() {}
}

// The Kaleidoscope: a dungeon on an islet east of Prismhold, built on its rule (its crystals are Prismhold's own, added
// with Prism.addCrystal, so they keep spells and give them off just like the rest).
//   The ground: a dull crystal under the first floor. Tide makes a spout that carries you up to it.
//   The first floor: a crystal at the edge. Gust it towards the second floor and glide across on its wind.
//   The second floor: a tide crystal whose spout falls short of the top. Ember turns it to hot air, which carries you up.
//   The top: the garrison, and a chest with the Prism Lens (every mote counts twice) and a sun shard.
// State key `kaleido` ({ seen, done }). Its crystals' spells are saved with Prismhold's (`prism.kinds`).
import * as THREE from 'three';
import { Dungeon } from './dungeon.js';

const F1 = 8, F2 = 10, TOP = 24;

export class Kaleido extends Dungeon {
  constructor(G) {
    super(G, { key: 'kaleido', isle: 'pkal', home: 'prism', level: 'prism', world: 'prism', short: 'Kaleidoscope', title: 'The Kaleidoscope', where: 'east of Prismhold', tagline: 'Spout, wind, fire',
      mission: 'Reach the top of the Kaleidoscope', hint: 'The crystals here keep spells too. A tide crystal makes a spout you can ride.', stone: 0x5a4a7a, prize: { name: 'The Prism Lens', desc: 'Every mote you gain counts twice', color: 0xe0c8ff } });
    const C = this.C, y0 = this.y0, dir = this.dir, side = this.side, Pr = G.prism;
    const at = (a, b, y) => C.clone().addScaledVector(dir, a).addScaledVector(side, b).setY(y0 + y);
    this.f1 = at(0, -5, F1); this.floor(this.f1, this.f1.y, 3.2, 0xe0c8ff);
    this.f2 = at(0, 8, F2); this.floor(this.f2, this.f2.y, 3.2, 0xe0c8ff);
    const T = at(4.3, 8, TOP); this.floor(T, T.y, 3.4, 0xe0c8ff); this.beam(T, 0xe0c8ff); this.makeChest(T.clone().addScaledVector(dir, 1.2), 0x3a2e50, 0xe0c8ff);
    this.columns(C, 6, 10.5, 14, 0.3);
    this.k = [Pr.addCrystal({ p: at(-4.2, -5, 0), kind: 'none' }), Pr.addCrystal({ p: at(0, -6.6, F1), kind: 'none', onLedge: true, len: 15 }), Pr.addCrystal({ p: at(-0.9, 8, F2), kind: 'water', onLedge: true })];
  }
  prize() {}
}

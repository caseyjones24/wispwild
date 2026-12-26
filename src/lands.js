// The far countries: a big new land joined to each home isle by a wind road, each with its own people and something to ride.
// Highwick (wick.js) belongs to Emberfall, the Lantern Sea (lowsea.js) to Mistmere, the Long Downs (downs.js) to
// Galecrest, Hollin End (hollin.js) to Duskmoor, and Morrow Fair (fair.js) lies past Hushpeak. One story runs through them: Juniper, who carried
// Highwick's last ember off to whoever needed it more. `G.lands` answers for all of them; each is in `G.extras` too.
import { Wick } from './wick.js';
import { LowSea } from './lowsea.js';
import { Downs } from './downs.js';
import { Hollin } from './hollin.js';
import { Fair } from './fair.js';

export class Lands {
  constructor(G) { this.G = G; G.lands = this; this.wick = new Wick(G); this.reed = new LowSea(G); this.down = new Downs(G); this.holl = new Hollin(G); this.fair = new Fair(G); this.list = [this.wick, this.reed, this.down, this.holl, this.fair]; }
  hearts() { return this.list.map((l) => l.heart); }
  lights() { return this.list.flatMap((l) => l.lights()); }
  get boss() { return this.list.map((l) => l.boss).find(Boolean) || null; }
  lunch() { return this.wick.lunch(); }
  fires() { return this.wick.fires(); }
  smash(p, r) { this.wick.smash(p, r); }
  cast(kind) { return this.list.some((l) => l.cast?.(kind)); } // spells cast from a hare or a house go to it first
  goals(level) { for (const l of this.list) if (l.lv === level) return l.goals(level); return null; }
  next(level) { for (const l of this.list) if (l.lv === level) return l.next(); return null; }
  near() { const lv = this.G.level; return [...this.list].sort((a, b) => (b.lv === lv) - (a.lv === lv)); } // the land you are in answers first
  at(who) { for (const l of this.near()) { const p = l.at(who); if (p) return p; } return null; }
  named(who) { for (const l of this.near()) { const n = l.named(who); if (n) return n; } return null; }
}

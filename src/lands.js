// The far countries: a big new land joined to each home isle by a wind road, each with its own people and something to ride.
// Highwick (wick.js) belongs to Emberfall, the Lantern Sea (lowsea.js) to Mistmere. One story runs through them: Juniper, who carried
// Highwick's last ember off to whoever needed it more. `G.lands` answers for all of them; each is in `G.extras` too.
import { Wick } from './wick.js';
import { LowSea } from './lowsea.js';

export class Lands {
  constructor(G) { G.lands = this; this.wick = new Wick(G); this.reed = new LowSea(G); this.list = [this.wick, this.reed]; }
  hearts() { return this.list.map((l) => l.heart); }
  lights() { return this.list.flatMap((l) => l.lights()); }
  get boss() { return this.list.map((l) => l.boss).find(Boolean) || null; }
  lunch() { return this.wick.lunch(); }
  fires() { return this.wick.fires(); }
  smash(p, r) { this.wick.smash(p, r); }
  goals(level) { for (const l of this.list) if (l.lv === level) return l.goals(level); return null; }
  next(level) { for (const l of this.list) if (l.lv === level) return l.next(); return null; }
  at(who) { for (const l of this.list) { const p = l.at(who); if (p) return p; } return null; }
  named(who) { for (const l of this.list) { const n = l.named(who); if (n) return n; } return null; }
}

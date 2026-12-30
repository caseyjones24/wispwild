// Wisp bond and evolution. Every spell cast at something real (a foe, a lamp, a puzzle piece) deepens that wisp's bond;
// when the bond is full the wisp changes into its second form and its spell grows stronger:
//   Ember -> Blaze    three bolts: the two side sparks seek foes only, so they never light the wrong lamp
//   Gale  -> Tempest  longer reach, and two gust-hops before you land
//   Terra -> Crag     wider pillars that last longer, four at once, and a shockwave that throws foes back
//   Tide  -> Torrent  a bigger splash, and the orb bounces once and splashes again
// State keys: `bond` (points per wisp) and `evo` (evolved wisps).
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { burst } from './fx.js';
import { WISP_INFO } from './ui.js';

export const EVO = {
  ember: { name: 'Blaze', need: 45, css: 'radial-gradient(#ffffff, #ffd060 35%, #ff6a1a 70%, #c0300c)', desc: 'Three bolts at once. The side sparks seek out foes.' },
  gale: { name: 'Tempest', need: 30, css: 'radial-gradient(#ffffff, #c8f6ff 35%, #5cd2ff 70%, #2a7cc0)', desc: 'A longer gust, and two gust-hops before you land.' },
  terra: { name: 'Crag', need: 30, css: 'radial-gradient(#ffffff, #e4ff9a 35%, #8ccc3a 70%, #4a7a22)', desc: 'Wider pillars that last longer, four at once, and a shockwave that throws foes back.' },
  tide: { name: 'Torrent', need: 30, css: 'radial-gradient(#ffffff, #a8d4ff 35%, #4a8cff 70%, #1e44b0)', desc: 'A bigger splash, and the orb bounces once to splash again.' },
};
const BASE = Object.fromEntries(Object.keys(WISP_INFO).map((k) => [k, { name: WISP_INFO[k].name, css: WISP_INFO[k].css }]));

export class Bond {
  constructor(G) { this.G = G; }
  restore() {
    const s = this.G.state;
    if (!s.bond) { // an older save: credit the wisps for the worlds they have already woken
      const hearts = ['heart', 'heart2', 'heart4', 'heart5', 'heart3', 'heart6', 'heart7', 'heart8', 'heart9', 'heart10', 'heart11', 'heart12'].filter((h) => s[h]).length;
      s.bond = {}; for (const k of s.wisps) s.bond[k] = Math.min(EVO[k].need - 4, hearts * 3);
    }
    s.evo = s.evo || {};
    for (const k in EVO) this.look(k);
  }
  evolved(k) { return !!this.G.state.evo?.[k]; }
  frac(k) { return this.evolved(k) ? 1 : Math.min(1, (this.G.state.bond?.[k] || 0) / EVO[k].need); }
  // Show a wisp in its current form: in the HUD and in the world.
  look(k) {
    const e = this.evolved(k); WISP_INFO[k].name = e ? EVO[k].name : BASE[k].name; WISP_INFO[k].css = e ? EVO[k].css : BASE[k].css;
    this.G.wisps[k]?.setEvolved(e); this.G.ui.refreshSlots();
  }
  gain(k, n) {
    const G = this.G, s = G.state; if (!s.wisps.includes(k) || this.evolved(k) || G.cut) return;
    s.bond[k] = (s.bond[k] || 0) + n;
    if (s.bond[k] >= EVO[k].need) this.evolve(k);
  }
  evolve(k, quiet = false) {
    const G = this.G, s = G.state; if (this.evolved(k)) return; s.evo[k] = 1; s.bond[k] = EVO[k].need; this.look(k);
    if (quiet) return;
    const w = G.wisps[k], p = w.obj.position; w.pulse = 3;
    burst(p, { n: 70, color: w.color, speed: 9, life: 1.1, size: 0.7 }); burst(p, { n: 40, color: 0xffffff, speed: 5, life: 0.8, size: 0.5 });
    sfx('wisp'); sfx('chime'); rumble(0.6, 0.9, 500); G.player.oneShot('Cheer', 1.2);
    G.ui.banner(`${BASE[k].name} has grown`, EVO[k].name, EVO[k].desc);
    G.save();
  }
  // One pause-menu line: the form of every wisp you have, and how close the others are to changing.
  page() { // the pause menu's Wisps page: each wisp's bond and what it grows into
    const s = this.G.state; if (!s.wisps.length) return '<p>No wisps yet. Something is glowing near Sable\'s cottage.</p>';
    return '<div class="pg-h">Bonds</div>' + s.wisps.map((k) => { const e = this.evolved(k), f = this.frac(k);
      return `<div class="pg-wisp"><div class="orb" style="background:${e ? EVO[k].css : BASE[k].css}"></div><b>${e ? EVO[k].name : BASE[k].name}<small>${e ? 'evolved' : `${Math.floor(f * 100)}% to ${EVO[k].name}`}</small></b><div class="pg-bar"><i style="width:${f * 100}%"></i></div><p>${e ? EVO[k].desc : 'Cast it at real things, foes, lamps, puzzles, to deepen the bond.'}</p></div>`; }).join('');
  }
  line() {
    const s = this.G.state; if (!s.wisps.length) return 'No wisps yet';
    return 'Wisp bonds: ' + s.wisps.map((k) => this.evolved(k) ? `<b>${EVO[k].name}</b>` : `${BASE[k].name} ${Math.floor(this.frac(k) * 100)}%`).join(' &nbsp;&middot;&nbsp; ');
  }
}

// Guardian charms: each world guardian, once beaten, leaves a charm. Two can be worn at once (pause menu).
// Each bends one rule rather than adding numbers. The effects live where the rule does:
// slag in spells.js (ember bolts), brass in spells.js (gale cooldown), rime in spells.js (waterAt) and rime.js (cold),
// pearl in skyray.js (strength) and apply() here (mote magnet).
import { sfx } from './audio.js';

export const CHARMS = {
  slag: { guard: 'cinder', name: 'Slag Charm', from: 'the Slag Titan', desc: 'Ember bolts burst into fire where they land', color: '#ff8a4a' },
  brass: { guard: 'clock', name: 'Brass Charm', from: 'the Brass Sentinel', desc: 'Gale is ready again twice as fast', color: '#e8c070' },
  rime: { guard: 'rime', name: 'Rime Charm', from: 'the Rimewarden', desc: 'Tide freezes foes at once, and the cold bites half as hard', color: '#c8ecff' },
  pearl: { guard: 'tide', name: 'Pearl Charm', from: 'the Leviathan', desc: 'Loft flies twice as long, and motes drift to you from farther away', color: '#f4e4ff' },
};
const MAX_WORN = 2;
const BY_GUARD = Object.fromEntries(Object.entries(CHARMS).map(([k, c]) => [c.guard, k]));

export class Charms {
  constructor(G) {
    this.G = G; G.state.charms = (G.state.charms || []).filter((k) => CHARMS[k]);
    const e = document.createElement('div'); e.id = 'charms'; document.getElementById('topleft').appendChild(e); this.el = e; this.hud();
  }
  owned() { const g = this.G.state.guard || {}; return Object.keys(CHARMS).filter((k) => g[CHARMS[k].guard]); }
  on(k) { return this.G.state.charms.includes(k) && !!this.G.state.guard?.[CHARMS[k].guard]; }
  toggle(k) {
    const w = this.G.state.charms; if (w.includes(k)) w.splice(w.indexOf(k), 1); else { if (w.length >= MAX_WORN) w.shift(); w.push(k); }
    sfx('ui'); this.G.applyUpgrades(); this.hud(); this.G.save();
  }
  apply() { if (this.on('pearl')) this.G.magnet += 5; } // called at the end of applyUpgrades
  found(guardId) { // a guardian was just beaten
    const k = BY_GUARD[guardId]; if (!k) return; const c = CHARMS[k], w = this.G.state.charms;
    if (w.length < MAX_WORN && !w.includes(k)) w.push(k);
    this.G.applyUpgrades(); this.hud();
    this.G.ui.hint(`${c.from[0].toUpperCase() + c.from.slice(1)} left something behind: the <b style="color:${c.color}">${c.name}</b>. ${c.desc}. ${w.includes(k) ? 'You are wearing it.' : 'Wear it from the pause menu.'}`, 14);
  }
  hud() { this.el.innerHTML = this.G.state.charms.filter((k) => this.on(k)).map((k) => `<span class="charm" style="--c:${CHARMS[k].color}">${CHARMS[k].name.replace(' Charm', '')}</span>`).join(''); }
  line() { const o = this.owned(); return o.length ? `Charms (wear ${MAX_WORN}): ` + o.map((k) => `${this.on(k) ? '&#9670;' : '&#9671;'} ${CHARMS[k].name.replace(' Charm', '')}`).join(' &nbsp; ') : 'Charms: beat a world guardian to find one'; }
  menu(back) { // a page of the pause menu
    const G = this.G, o = this.owned(); if (!o.length) return;
    const items = o.map((k) => ({ label: () => `${this.on(k) ? '&#9670; Wearing' : '&#9671;'} &nbsp;<b style="color:${CHARMS[k].color}">${CHARMS[k].name}</b> &nbsp;&middot;&nbsp; ${CHARMS[k].desc}`, act: () => this.toggle(k) }));
    items.push({ label: () => 'Back', act: () => back() });
    G.ui.openPause(items, 'Charms', false);
  }
}

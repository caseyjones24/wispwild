// Guardian charms: each world guardian, once beaten, leaves a charm. Two can be worn at once (pause menu).
// Each bends one rule rather than adding numbers. The effects live where the rule does:
// slag in spells.js (ember bolts), brass in spells.js (gale cooldown), rime in spells.js (waterAt) and rime.js (cold),
// pearl in skyray.js (strength) and apply() here (mote magnet), seed in update() here, moon in moon.js (G.gravK),
// halo in player.js (hurt), acorn and mill in spells.js (Terra).
import * as THREE from 'three';
import { sfx } from './audio.js';

export const CHARMS = {
  slag: { guard: 'cinder', name: 'Slag Charm', from: 'the Slag Titan', desc: 'Ember bolts burst into fire where they land', color: '#ff8a4a' },
  brass: { guard: 'clock', name: 'Brass Charm', from: 'the Brass Sentinel', desc: 'Gale is ready again twice as fast', color: '#e8c070' },
  rime: { guard: 'rime', name: 'Rime Charm', from: 'the Rimewarden', desc: 'Tide freezes foes at once, and the cold bites half as hard', color: '#c8ecff' },
  seed: { guard: 'bloom', name: 'Seed Charm', from: 'the Thornmother', desc: 'A lost heart grows back every 40 seconds', color: '#9ad04a' },
  moon: { guard: 'moon', name: 'Moon Charm', from: 'the Pale Shade', desc: 'You weigh a little less everywhere: higher jumps, longer glides', color: '#c8d0ff' },
  feather: { guard: 'storm', name: 'Storm Feather', from: 'the Thunderhawk', desc: 'Your gust-hop throws you much higher', color: '#bfd8ff' },
  floe: { guard: 'gliss', name: 'Floe Charm', from: 'the Floe Tusker', desc: 'A ground pound freezes the gloomlings round you', color: '#bfe4f6' },
  mask: { guard: 'mum', name: 'Mask Charm', from: 'the Masquer', desc: 'Stand still and gloomlings lose sight of you', color: '#e8c060' },
  horn: { guard: 'span', name: 'Horn Charm', from: 'the Hornback', desc: 'Blows never knock you back', color: '#d8c8a0' },
  crown: { guard: 'sway', name: 'Crown Charm', from: 'the Canopy King', desc: 'You jump higher, and swing harder on a liana', color: '#7ac86a' },
  daub: { guard: 'slip', name: 'Daub Charm', from: 'the Daubgiant', desc: 'A dodge leaves a clay double behind you, and gloomlings go for it', color: '#d0784a' },
  lodec: { guard: 'lode', name: 'Lode Charm', from: 'the Iron Ram', desc: 'A ground pound draws nearby gloomlings in before it throws them', color: '#7a9ad8' },
  kettle: { guard: 'trun', name: 'Kettle Charm', from: 'the Old Hauler', desc: 'Tide then Ember within a breath: a puff of steam lifts you, once a jump', color: '#d08a50' },
  fleece: { guard: 'wool', name: 'Fleece Charm', from: 'the Gloamhound', desc: 'The color around you reaches 60% further', color: '#f0dca0' },
  mill: { guard: 'weir', name: 'Weir Charm', from: 'the Millwheel', desc: 'You can raise one more Terra pillar at a time', color: '#5ab0e8' },
  wild: { guard: 'tind', name: 'Wildfire Charm', from: 'the Haywarden', desc: 'Your dodge leaves a trail of fire', color: '#ff7a30' },
  acorn: { guard: 'year', name: 'Acorn Charm', from: 'the Frostbark', desc: 'Terra pillars stand twice as long', color: '#e0a040' },
  halo: { guard: 'ring', name: 'Halo Charm', from: 'the Ringhorn', desc: 'Once every 30 seconds, a blow that would cost a heart is turned aside', color: '#b8a8ff' },
  tumble: { guard: 'roll', name: 'Tumble Charm', from: 'the Rumbleback', desc: 'Your dodge bowls gloomlings over', color: '#d8a070' },
  anvil: { guard: 'tee', name: 'Anvil Charm', from: 'the Anvil Toad', desc: 'Your ground pound shakes the ground twice as wide', color: '#e8c060' },
  maw: { guard: 'bub', name: 'Maw Charm', from: 'the Brine Maw', desc: 'Cast Tide in the air for a bubble hop, once a jump', color: '#9ae8ff' },
  spore: { guard: 'cap', name: 'Spore Charm', from: 'the Sporeking', desc: 'Jumping on heads hits twice as hard and bounces you higher', color: '#d8a0ff' },
  choir: { guard: 'echo', name: 'Choir Charm', from: 'the Hollow Choir', desc: 'Every fourth spell you cast echoes a moment later', color: '#9af0d8' },
  prismc: { guard: 'prism', name: 'Prism Charm', from: 'the Prism Golem', desc: 'A spell cast right after a different one is ready again sooner', color: '#e0c8ff' },
  scarab: { guard: 'dune', name: 'Scarab Charm', from: 'the Sandwyrm', desc: 'You run faster, and quicksand barely slows you', color: '#ffc060' },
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
  // the Daub Charm's clay double: stands where you dodged from for a few seconds, and gloomlings near it go for it instead
  decoy(p) { const G = this.G; if (!this.dec) { const m = new THREE.MeshLambertMaterial({ color: 0xc0643a, flatShading: true }), g = this.dec = new THREE.Group(); const b = new THREE.Mesh(new THREE.CylinderGeometry(0.32, 0.5, 1.3, 8), m); b.position.y = 0.65; g.add(b); const h = new THREE.Mesh(new THREE.SphereGeometry(0.32, 8, 6), m); h.position.y = 1.55; g.add(h); const hood = new THREE.Mesh(new THREE.ConeGeometry(0.4, 0.6, 8), m); hood.position.y = 1.85; g.add(hood); g.userData.global = true; G.scene.add(g); }
    this.dec.position.copy(p); this.dec.visible = true; this.dec.scale.setScalar(1); G.decoy = { pos: p.clone(), t: 4 }; }
  update(dt) { const G0 = this.G; { const pl = G0.player; if (pl) { G0.stillT = Math.hypot(pl.vel.x, pl.vel.z) < 0.4 && pl.grounded ? (G0.stillT || 0) + dt : 0; G0.masked = this.on('mask') && G0.stillT > 0.6; } } /* the Mask Charm: standing still, you are hidden */ if (G0.decoy) { G0.decoy.t -= dt; if (this.dec) this.dec.rotation.y += dt * 0.5; if (G0.decoy.t <= 0) { if (this.dec) this.dec.visible = false; G0.decoy = null; } }
    const pl = this.G.player; if (!this.on('seed') || pl.hp >= pl.maxHp || pl.hp <= 0) { this.grow = 0; return; } if ((this.grow = (this.grow || 0) + dt) > 40) { this.grow = 0; pl.hp += 1; sfx('chime'); this.G.ui.hint('The Seed Charm grows a heart back.', 3); } }
  apply() { if (this.on('pearl')) this.G.magnet += 5; if (this.on('scarab')) this.G.runMul = (this.G.runMul || 1) * 1.15; if (this.on('feather')) this.G.hopV = (this.G.hopV || 10.5) * 1.35; if (this.G.state.grotto?.done) this.G.magnet += 6; if (this.G.state.gyre?.done) this.G.player.airJumps = (this.G.player.airJumps || 0) + 1; /* the Gyre Band */ this.G.longMul = this.G.state.pyramid?.done ? 1.25 : 1; this.G.springcap = !!this.G.state.sporeway?.done; this.G.sash = !!this.G.state.scalehouse?.done; this.G.dodgeMul = this.G.state.mill?.done ? 1.33 : 1; this.G.moteMul = this.G.state.kaleido?.done ? 2 : 1; this.G.sprintMul = this.G.state.alm?.done ? 1.2 : 1; /* the Hare's Anklet */ this.G.kite = !!this.G.state.gran?.done; this.G.gourd = !!this.G.state.wstair?.done; this.G.kickMul = this.G.state.barn?.done ? 1.3 : 1; this.G.reachMul = this.G.state.round?.done ? 1.25 : 1; this.G.lodestar = !!this.G.state.lstar?.done; this.G.kilnMitts = !!this.G.state.skiln?.done; /* the Kiln Mitts */ this.G.bracers = !!this.G.state.oak?.done; this.G.slippers = !!this.G.state.play?.done; this.G.blades = !!this.G.state.rlight?.done; /* the Bark Bracers */ /* the Lodestar Brooch */ /* the Rain Gourd */ /* the Kiln Kite */ if (this.G.state.forge?.done) this.G.cdRate = (this.G.cdRate || 1) * 1.25; } // the Forge Gauntlet // called at the end of applyUpgrades
  found(guardId) { // a guardian was just beaten
    const k = BY_GUARD[guardId]; if (!k) return; const c = CHARMS[k], w = this.G.state.charms;
    if (w.length < MAX_WORN && !w.includes(k)) w.push(k);
    this.G.applyUpgrades(); this.hud();
    this.G.ui.hint(`${c.from[0].toUpperCase() + c.from.slice(1)} left something behind: the <b style="color:${c.color}">${c.name}</b>. ${c.desc}. ${w.includes(k) ? 'You are wearing it.' : 'Wear it from the pause menu.'}`, 14);
  }
  hud() { this.el.innerHTML = this.G.state.charms.filter((k) => this.on(k)).map((k) => `<span class="charm" style="--c:${CHARMS[k].color}">${CHARMS[k].name.replace(' Charm', '')}</span>`).join(''); }
  line() { const o = this.owned(); return o.length ? `Charms (wear ${MAX_WORN}): ` + o.map((k) => `${this.on(k) ? '&#9670;' : '&#9671;'} ${CHARMS[k].name.replace(' Charm', '')}`).join(' &nbsp; ') : 'Charms: beat a world guardian to find one'; }
  card(k) { const c = CHARMS[k]; return `<div class="pg-charm" style="border-color:${c.color}"><b>${c.name}</b>${this.on(k) ? ' &nbsp;<i style="color:#e8b86a">worn</i>' : ''}<span>${c.desc}. Left behind by ${c.from}.</span></div>`; }
  page() { // the pause menu's Charms page
    const o = this.owned(), left = Object.keys(CHARMS).filter((k) => !o.includes(k));
    return `<div class="pg-h">Charms</div>` + (o.length ? o.map((k) => this.card(k)).join('') + `<p class="pg-foot">Press <span class="btn a">A</span> to choose which to wear (${MAX_WORN} at once).</p>` : '<p>Every world has a guardian. Beat it and you\'ll get a charm that gives you a new power.</p>')
      + (left.length ? `<p class="pg-foot">Still out there: ${left.length} more, held by the guardians of other worlds.</p>` : '');
  }
  menu(back) { // a page of the pause menu
    const G = this.G, o = this.owned(); if (!o.length) return;
    const items = o.map((k) => ({ label: () => `${CHARMS[k].name}${this.on(k) ? ' &nbsp;<small style="color:#e8b86a">worn</small>' : ''}`, act: () => this.toggle(k), live: true, page: () => this.card(k) + `<p class="pg-foot">Press <span class="btn a">A</span> to ${this.on(k) ? 'take it off' : 'wear it'}. You can wear ${MAX_WORN} at once; a third takes the place of the oldest.</p>` }));
    items.push({ label: () => 'Back', act: () => back() });
    G.ui.openPause(items, 'Charms', false);
  }
}

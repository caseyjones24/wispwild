// The map (View button or d-pad up, M or Tab) and the on-screen checklist of the current isle's goals.
// It only reads game state; nothing here changes the game.
import { LETTERS } from './letters.js';
import { clueFor } from './clues.js';
import { ISLANDS, ROADS, LEVEL_OF, CINDER_ISLES, SOLO, worldKey, surfaceAt } from './world.js';
import { sfx } from './audio.js';
import { VIEW_BTN, DPAD_UP } from './ui.js';

const $ = (id) => document.getElementById(id);
const WORLD_NAME = { wisp: 'Wispwild', cinder: 'Cinderglass', rime: 'Rimehollow', clock: 'Clockroot', tide: 'Tidewell', bloom: 'Bloomreach', moon: 'Hollowmoon', dune: 'Dunereach', storm: 'Stormcrest', prism: 'Prismhold', echo: 'Echovale', cap: 'Capwood', bub: 'Bubblemere', tee: 'Teeterfall', roll: 'Tumbledown', ring: 'Ringwold', tind: 'Tinderfell', weir: 'Weirholm', wool: 'Woolbright', trun: 'Trundlewick', lode: 'Lodemoor', slip: 'Slipdale', span: 'Spanfell', mum: 'Mummerfold', gliss: 'Glissmere', sway: 'Swaybough', year: 'Yearwood', sun: 'The Sun' };
const WORLD_IDS = ['wisp', 'cinder', 'rime', 'clock', 'tide', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee', 'roll', 'ring', 'year', 'tind', 'weir', 'wool', 'trun', 'lode', 'slip', 'sway', 'span', 'mum', 'gliss', 'sun'];
export const worldOfLevel = worldKey;
// land colour of each level when awake (asleep land is grey)
const TINT = { down: [168, 206, 96], holl: [122, 128, 188], fair: [226, 150, 140], reed: [92, 160, 206], wick: [226, 176, 84], home: [126, 196, 106], main: [140, 206, 92], mist: [92, 190, 176], gale: [184, 216, 138], dusk: [150, 126, 206], hush: [200, 184, 232],
  cinder: [222, 104, 60], cspout: [230, 132, 64], craft: [214, 150, 96], chollow: [200, 92, 70], rime: [222, 238, 255], clock: [204, 162, 96], tide: [232, 212, 154] };
const ROAD_TINT = [150, 200, 226];
const LABEL = { down: 'The Long Downs', holl: 'Hollin End', fair: 'Morrow Fair', reed: 'The Lantern Sea', wick: 'Highwick', home: 'Lantern Rest', keep: 'Hall of Worlds' };
// what you do with the three lamps of each isle, in a few words
const TASK = { main: 'Take the piece of the sun from the tower', mist: 'Get the piece out of the spring', gale: 'Shake the piece out of the great bell', dusk: 'Gather more lights than Moss', cinder: 'Seal the ash vents', cspout: 'Light the forges',
  craft: 'Ring the glass bells', chollow: 'Douse the ember nests', rime: 'Light the watchfires', clock: 'Wind the clocks', tide: 'Sound the conch shrines', bloom: 'Open the sunflowers', moon: 'Light the moon beacons', dune: 'Wake the sundials', storm: 'Strike the lightning rods', prism: 'Light the prism lamps', echo: 'Light the echo lamps', cap: 'Light the glowcaps', bub: 'Light the pearl lamps', tee: 'Light the brass lamps', roll: 'Ring the gongs', ring: 'Light the beacons', year: 'Light the beacons', tind: 'Light the beacons', weir: 'Light the beacons', wool: 'Fill the folds', trun: 'Light the beacons', lode: 'Light the beacons', slip: 'Light the kilns', span: 'Light the beacons', mum: 'Light the stage lanterns', gliss: 'Light the frost lanterns', sway: 'Light the lanterns' };
const MAIN = ['chim', 'boats', 'voice', 'juniper', 'lamps', 'heart', 'climb', 'hush', 'core', 'give', 'torches', 'wheels', 'top', 'go'];
const ISLET = { spire: 'spire', forge: 'cforge', vault: 'rvault', tower: 'ctower', grotto: 'tgrotto', thornkeep: 'bkeep', pyramid: 'dpyr', stormtower: 'stower', kaleido: 'pkal', sporeway: 'cspore', bell: 'bbell', scalehouse: 'tscale', mill: 'rmill', gyre: 'rgyre', alm: 'yalm', gran: 'tgran', wstair: 'wstair', barn: 'wbarn', round: 'tround', lstar: 'lstar', skiln: 'skiln', oak: 'shoak', spin: 'sspin', play: 'mplay', rlight: 'glight' };
const WISP_ON = { home: ['ember'], main: ['gale'], mist: ['tide'], gale: ['terra'] };
const WISP_COL = { ember: '#ff9a4a', gale: '#8fe9ff', terra: '#b6e36a', tide: '#6aa8ff' };
const sum = (a) => (a || []).reduce((x, y) => x + (y ? 1 : 0), 0);

export class Atlas {
  constructor(G, isle) {
    this.G = G; this.ISLE = isle; this.open = false; this.lands = {}; this.lastKey = ''; this.t = 0;
    const tk = document.createElement('div'); tk.id = 'tracker'; $('hud').appendChild(tk); this.tk = tk;
    const ov = document.createElement('div'); ov.id = 'atlas'; ov.className = 'hidden';
    ov.innerHTML = '<div id="atlas-map"><canvas id="atlas-cv"></canvas></div><div id="atlas-side"><h2 id="atlas-title"></h2><div id="atlas-sub"></div><div id="atlas-list"></div><div id="atlas-key"></div><div id="atlas-help"></div></div>';
    document.body.appendChild(ov); this.ov = ov; this.cv = $('atlas-cv');
  }

  // ----- what to do: rows for one level -----
  goals(level) {
    const G = this.G, s = G.state, I = this.ISLE, rows = [], row = (k, t, n, of = 1) => rows.push({ k, t, n: Math.min(n, of), of });
    if (!level) return null;
    if (level.startsWith('road-')) {
      const to = level.slice(5), c = G.caches.find((x) => x.to === to);
      row('go', `Cross to ${I[to]?.name || LABEL[to] || to}`, s[to]?.met || s[I[to]?.flag] || s.checkpoint === to ? 1 : 0);
      if (c) row('cache', 'Open the wayfarer\'s cache', s.caches[to] ? 1 : 0);
      return { title: 'Wind road', rows };
    }
    { const q = G.lands?.goals(level); if (q) return q; }
    if (level === 'spire') { const sp = s.spire || {}; row('torches', 'Light the three torches', sp.f1 ? 3 : G.spire.torches.filter((c) => c.lit).length, 3); row('climb', 'Climb the saplings', sp.f3 || G.player.pos.y > G.spire.y0 + 26 ? 1 : 0); row('wheels', 'Turn the three pinwheels', sp.f3 ? 3 : G.spire.wheels.filter((c) => c.lit).length, 3); row('top', 'Clear the crown and open the chest', sp.done ? 1 : 0); return { title: 'The Windward Spire', rows }; }
    const title = LABEL[level] || I[level]?.name || (level === 'sun' || level === 'shell' ? 'The Sun' : level);
    for (const k of WISP_ON[level] || []) row('wisp:' + k, `Befriend the ${k[0].toUpperCase() + k.slice(1)} wisp`, s.wisps.includes(k) || s.loss?.wisps.includes(k) ? 1 : 0);
    if (TASK[level]) G.showpiece[level] ? row('lamps', TASK[level], G.showpiece[level].taken ? 1 : 0) : row('lamps', TASK[level], this.lampsDone(level), 3);
    if (level === 'hush') { row('climb', 'Climb to the top', s.heart3 || G.hush.state !== 'sleep' ? 1 : 0); row('hush', 'Defeat the Hush', s.heart3 ? 1 : 0); }
    else if (I[level]?.flag) row('heart', 'Wake the heartstone', s[I[level].flag] ? 1 : 0);
    const gd = G.guardians?.all.find((g) => g.isle === level); if (gd && !G.cold?.tells(level)) row('guard', s[I[level].flag] || gd.dead ? `Defeat ${gd.name}` : `Or call out ${gd.name}`, gd.dead ? 1 : 0); if (G.story && LETTERS[level] && (G.story.pageAt(level) || G.story.S.pages[level])) row('page', 'Read the letter by the heartstone', G.story.S.pages[level] ? 1 : 0);
    if (level === 'dusk' && !G.glim.taken) row('lights', 'Lights with you', Math.min(G.kin.a.dusk?.with ? 100 : 89, G.glim.n), G.kin.a.dusk?.with ? 100 : 89);
    if (level === 'mist' && s.heart2) row('go:reed', 'Find where the fish came from', s.reed?.met ? 1 : 0);
    if (level === 'gale' && s.heart4) row('go:down', 'Find out who\'s calling from the hills', s.down?.met ? 1 : 0);
    if (level === 'dusk' && s.heart5) row('go:holl', 'Take the road south', s.holl?.met ? 1 : 0);
    if (level === 'hush' && s.heart3) row('go:fair', 'Follow the music', s.fair?.met ? 1 : 0);
    if (level === 'main' && s.heart) row('go:wick', 'Fly the old balloon', s.wick?.met ? 1 : 0);
    if (level === 'gale' && s.heart4) row('ray', 'Meet Loft the skyray', s.ray ? 1 : 0);
    if (level === 'sun') { const su = s.sun || {}; row('lamps', 'Light the three sun lamps', (su.lamps || []).reduce((a, c) => a + c, 0), 3); row('core', 'Reach the core', su.done ? 1 : 0); if (su.done) row('give', 'Give the light back', su.given || s.sunEnd ? 1 : 0); }
    for (const m of G.missions?.rows(level) || []) row(m.k, m.t, m.n, m.of);
    const [ba, bb] = G.quests.countOn(level); if (bb) row('blossoms', 'Heart blossoms', ba, bb);
    const sp = G.sparks.filter((q) => q.isle === level); if (sp.length) row('sparks', 'Sparklings', sp.filter((q) => q.taken).length, sp.length);
    return { title, rows };
  }
  lamps(id) { // the three goals of an isle, with where they are
    const G = this.G, s = G.state, I = this.ISLE;
    if (G.showpiece[id]) return [{ pos: G.showpiece[id].T, done: G.showpiece[id].taken }];
    if (G.lampsOf[id]) return G.lampsOf[id].map((b, i) => ({ pos: b.pos, done: !!s[I[id].lampKey][i] }));
    if (id === 'cinder') return G.cinder.vents.map((v, i) => ({ pos: v.pos, done: !!s.cinder.vents[i] }));
    const ci = { cspout: [G.cisles.forges, 'forge'], craft: [G.cisles.bells, 'bells'], chollow: [G.cisles.nests, 'nests'] }[id];
    if (ci) return ci[0].map((f, i) => ({ pos: f.pos, done: !!s.cisles[ci[1]][i] }));
    const ex = { rime: [G.rime.fires, 'fires'], clock: [G.clock.clocks, 'clocks'], tide: [G.tide.shrines, 'shrines'] }[id]; if (id === 'bub') return G.bub.lamps.map((l) => ({ pos: l.pos, done: !!s.bub.lamps[l.pearl] })); if (id === 'tee') return G.tee.lamps.map((l) => ({ pos: l.pos, done: !!s.tee.lamps[l.i] })); if (id === 'roll') return G.roll.gongs.map((g) => ({ pos: g.pos, done: !!s.roll.gongs[g.i] })); if (id === 'ring') return G.ring.lamps.map((l) => ({ pos: l.pos, done: !!s.ring.lamps[l.i] })); if (id === 'year') return G.year.lamps.map((l) => ({ pos: l.pos, done: !!s.year.lamps[l.i] })); if (id === 'tind') return G.tind.lamps.map((l) => ({ pos: l.pos, done: !!s.tind.lamps[l.i] })); if (id === 'weir') return G.weir.lamps.map((l) => ({ pos: l.pos, done: !!s.weir.lamps[l.i] })); if (id === 'trun') return G.trun.lamps.map((l) => ({ pos: l.pos, done: !!s.trun.lamps[l.i] })); if (id === 'lode') return G.lode.lamps.map((l) => ({ pos: l.pos, done: !!s.lode.lamps[l.i] })); if (id === 'slip') return G.slip.lamps.map((l) => ({ pos: l.pos, done: !!s.slip.lamps[l.i] })); if (id === 'span') return G.span.lamps.map((l) => ({ pos: l.pos, done: !!s.span.lamps[l.i] })); if (id === 'mum') return G.mum.lamps.map((l) => ({ pos: l.pos, done: !!s.mum.lamps[l.i] })); if (id === 'gliss') return G.gliss.lamps.map((l) => ({ pos: l.pos, done: !!s.gliss.lamps[l.i] })); if (id === 'sway') return G.sway.lamps.map((l) => ({ pos: l.pos, done: !!s.sway.lamps[l.i] })); if (id === 'wool') return G.wool.lamps.map((l) => ({ pos: l.pos, done: !!s.wool.lamps[l.i] })); if (id === 'cap') return G.cap.lamps.map((l) => ({ pos: l.pos, done: !!s.cap.lamps[l.i] })); if (id === 'echo') return G.echo.lamps.map((l) => ({ pos: l.pos, done: !!s.echo.lamps[l.i] })); if (id === 'prism') return G.prism.lamps.map((l) => ({ pos: l.pos, done: !!s.prism.lamps[l.i] })); if (id === 'storm') return G.storm.rods.map((r) => ({ pos: r.pos, done: !!s.storm.rods[r.i] })); if (id === 'dune') return G.dune.dials.map((d) => ({ pos: d.pos, done: !!s.dune.dials[d.i] })); if (id === 'moon') return G.moon.bridges.map((b) => ({ pos: b.beacon.pos, done: !!s.moon.beacons[b.k] })); if (id === 'bloom') return G.bloom.mesas.map((m) => ({ pos: m.c, done: !!s.bloom.flowers[m.k] }));
    return ex ? ex[0].map((f, i) => ({ pos: f.pos, done: !!s[id][ex[1]][i] })) : [];
  }
  // ----- the next step of the story, wherever it is: a nudge, not a route -----
  next() {
    const G = this.G, s = G.state, I = this.ISLE, lv = G.level, pl = G.player.pos, W = s.wonders || {};
    { const q = G.lands?.next(lv); if (q) return q; }
    const near = (list) => list.filter((q) => !q.done).sort((a, b) => Math.hypot(a.pos.x - pl.x, a.pos.z - pl.z) - Math.hypot(b.pos.x - pl.x, b.pos.z - pl.z))[0]?.pos;
    const isle = (id, how, at) => { // the usual three goals then the heartstone, or how to get there first
      if (lv !== id) return { t: how, at, lv: 'go' };
      const one = G.showpiece[id]; if (one && !G.heartOf[id].ready) return one.taken ? { t: one.after || 'Jump', at: null, lv: id } : { t: TASK[id], at: one.T, lv: id };
      const ls = this.lamps(id), n = ls.filter((q) => q.done).length;
      if (n < 3 && !G.heartOf[id].ready) return { t: `${TASK[id]} &nbsp;${n} / 3`, at: near(ls), lv: id };
      return { t: 'Wake the heartstone', at: G.heartOf[id].pos, lv: id };
    };
    const ferry = { x: G.ferryStone.x, z: G.ferryStone.z }, M = G.missions;
    const tail = () => { // no story left to point at: jobs, guardians, blossoms
      const ids = Object.keys(I).filter((id) => M?.rows(id).some((r) => r.n < r.of)), mi = ids.includes(lv) ? lv : ids[0]; if (mi) return { t: `There are still jobs to do on ${I[mi].name}`, at: null, lv: mi };
      const gd = G.guardians.all.find((g) => !g.dead); if (gd) return { t: `${gd.name[0].toUpperCase() + gd.name.slice(1)} still waits on ${I[gd.isle].name}`, at: lv === gd.isle ? gd.home : null };
      const left = G.quests.all.length - G.quests.count(); if (left) return { t: `${left} heart blossoms still sleep`, at: null };
      return null;
    };
    if (!s.wisps.length) return { t: 'Say hello to the little light by Sable\'s cottage', at: G.wisps.ember.obj.position };
    if (!s.heart) {
      for (const k of WISP_ON.main) if (!s.wisps.includes(k) && lv === 'main') return { t: 'A Gale wisp is hiding on Emberfall\'s hill', at: G.wisps[k].obj.position };
      return isle('main', 'Cross the bridge to Emberfall', G.heartOf.main.pos);
    }
    if (G.road.waiting() > 0 && (['home', 'main', 'wick'].includes(lv) || !s.lighthouse)) return lv === 'home' ? { t: 'Put the piece in the lighthouse', at: G.road.door } : { t: 'Take the piece of the sun home to Sable', at: G.keeper.pos };
    if (G.road.S.lantern === 1 && lv === 'home') return { t: 'Hang Lark\'s lantern in the lighthouse', at: G.road.door };
    if (!s.lighthouse) return { t: 'Talk to Sable', at: G.keeper.pos };
    if (!s.wick?.night && !s.heart2 && lv !== 'mist') return { t: 'Fly the balloon to Highwick', at: G.lands.wick.balloon.pos, lv: 'main' };
    if (!s.wisps.includes('tide') && !G.loss.gone()) return lv === 'mist' ? { t: 'A Tide wisp is waiting on Mistmere', at: G.wisps.tide.obj.position } : { t: 'Ride the ferry stone to Mistmere', at: ferry };
    if (lv === 'gale' && !s.wisps.includes('terra') && !G.loss.gone()) return { t: 'A Terra wisp is hiding on Galecrest', at: G.wisps.terra.obj.position };
    for (const id of ['mist', 'gale', 'dusk']) if (!s[I[id].flag]) return isle(id, `Ride the ferry stone to ${I[id].name}`, ferry);
    if (!s.heart3) return lv === 'hush' ? { t: 'Climb Hushpeak and face the Hush', at: G.heart3.pos } : { t: 'Ride the ferry stone to Hushpeak', at: ferry };
    if (s.sunEnd) return tail(); if (!G.loss.S.done) { if (G.loss.S.supper) { const q = lv === 'fair' && G.lands.fair.next(); if (q) return q; } return G.loss.next(); }
    if (!W.cinder) { const st = G.wonders.stones, n = st.filter((q) => q.lit).length;
      if (n < 5) return { t: `Duskmoor's star stones are dark &nbsp;${n} / 5`, at: near(st.map((q) => ({ pos: q.pos, done: q.lit }))) };
      return { t: 'Look through the old telescope on Duskmoor', at: G.wonders.door }; }
    
    const sail = (w) => ({ t: `Sail the sky-ship to ${w}`, at: G.voyage.ship.visible ? G.voyage.ship.position : null });
    { const q = G.dawn.next(); if (q) return q; } { const q = G.cold.next(); if (q && (worldOfLevel(lv) === 'cinder' || q.lv === lv)) return q; }
    if (worldOfLevel(lv) !== 'cinder' && !s.heart6) return sail('Cinderglass');
    if (!s.heart6) return isle('cinder', 'Return to the Cinderglass hub', G.heartOf.cinder.pos);
    if (SOLO.includes(lv) && !s[I[lv].flag]) return isle(lv, '', null);
    for (const id of ['rime', 'clock', 'tide']) if (!s[I[id].flag]) return sail(I[id].name);
    { const q = G.story.next(); if (q) return q; }
    if (lv === 'shell') return G.giant.next();
    if (lv === 'sun') return s.sun?.done ? { t: 'Give the light back', at: G.sun.heart.pos } : null;
    { const q = G.road.next(); if (q && G.story.S.told < 3) return { t: `There's a piece of the sun on ${q.name}`.replace('on The', 'in the').replace('on Morrow', 'at Morrow').replace('on Hollin', 'at Hollin').replace('on Highwick', 'in Highwick'), at: null }; }
    if (G.story.gateOpen()) return { t: 'Sail into the sun', at: G.voyage.ship.visible ? G.voyage.ship.position : null };
    return tail();
  }
  // ----- where a task is: for the order of the short list, and for the circle on the map once you have asked for the second clue -----
  nearest(list) { const p = this.G.player.pos; let b = null, bd = 1e9; for (const q of list || []) { const a = q.pos || q.p; if (!a) continue; const d = Math.hypot(a.x - p.x, a.z - p.z); if (d < bd) { bd = d; b = q; } } return b; }
  where(level, k) {
    const G = this.G, M = G.missions, spot = (q) => q ? q.pos || q.p || null : null, isl = (id) => { const i = ISLANDS.find((q) => q.id === id); return i ? { x: i.cx, z: i.cz } : null; };
    if (!k) return null;
    if (k.startsWith('wisp:')) return G.wisps[k.slice(5)].obj.position;
    if (k === 'go:wick') return G.lands.wick.balloon.pos;
    if (k.startsWith('go:')) { const r = ROADS.find((q) => q.to === k.slice(3)); return r ? { x: r.islets[0].cx, z: r.islets[0].cz } : null; }
    if (k.startsWith('folk-')) return spot(G.folk.people[k.slice(5)]);
    if (k === 'blossoms') return spot(this.nearest(G.quests.all.filter((q) => q.isle === level && !q.taken)));
    if (k === 'sparks') return spot(this.nearest(G.sparks.filter((q) => q.isle === level && !q.taken)));
    if (k === 'chief') return M.chiefAt[level] || null;
    if (k === 'thief') return M.thief ? M.thief.pos : null;
    if (k === 'well') return G.well?.entry || G.moon.C;
    if (k === 'ray') return G.ray.pos || null;
    if (k === 'lamps') return level === 'sun' ? G.sun.heart.pos : spot(this.nearest(this.lamps(level).filter((q) => !q.done)));
    if (k === 'core' || k === 'give') return G.sun.heart.pos;
    if (level === 'spire') return isl('spire');
    if (k === 'heart' || k === 'page') return G.heartOf[level]?.pos || null;
    if (k === 'hush' || (k === 'climb' && level === 'hush')) return G.heart3.pos;
    if (k === 'guard') return G.guardians.all.find((q) => q.isle === level)?.home || null;
    if (ISLET[k]) return isl(ISLET[k]);
    const L = G.lands;
    if (level === 'wick') { const w = L.wick; return k === 'pig' ? w.pig.pos : k === 'flour' ? w.balloon.moor[2].pos : k === 'seek' ? w.a.fitch.pos : k === 'derby' ? w.a.gus.pos : k === 'night' ? w.bellAt : spot(this.nearest(w.homes.filter((q) => !q.lamp.lit))); }
    if (level === 'reed') { const w = L.reed; return k === 'boats' ? spot(this.nearest(w.lost.filter((q) => q.state === 'adrift'))) : k === 'race' ? w.a.cobb.pos : k === 'eel' ? w.top : w.wp; }
    if (level === 'down') { const w = L.down; return k === 'kites' ? w.kites[0].p : k === 'mole' ? w.mo.p : w.hare.pos; }
    if (level === 'holl') { const w = L.holl; return k === 'juniper' ? w.wellAt : k === 'land' ? w.lo.p : k === 'privy' ? w.pr.p : spot(this.nearest(w.houses.filter((q) => q.i && !w.S.home[q.i]))); }
    if (level === 'fair') { const w = L.fair; return k === 'dip' ? w.stnAt : k === 'jelly' ? w.gp : k === 'strong' ? w.sp : w.rp; }
    return null;
  }
  // ----- asking Sable: the first time she says how to think about it, the second time what to do, and the map gets a circle -----
  clueKey(level, k) { if (k !== 'blossoms') return level + ':' + k; const b = this.nearest(this.G.quests.all.filter((q) => q.isle === level && !q.taken)); return level + ':b:' + (b ? b.id : ''); }
  asked(level, k) { return (this.G.state.clues || {})[this.clueKey(level, k)] || 0; }
  ask(level, k) { const c = this.G.state.clues = this.G.state.clues || {}, n = this.clueKey(level, k); if ((c[n] || 0) >= 2) return; c[n] = (c[n] || 0) + 1; sfx(c[n] > 1 ? 'chime' : 'talk'); this.G.save(); }
  tasks() { // the pause menu's list for the isle you are on
    const G = this.G, level = G.level, g = this.goals(level); if (!g) return { title: 'Tasks', items: [] };
    const left = this.order(level, g.rows.filter((r) => r.n < r.of));
    return { title: g.title, done: g.rows.length - left.length, items: left.map((r) => ({ label: () => `${r.t}${r.of > 1 ? ` &nbsp;<small>${r.n} / ${r.of}</small>` : ''}`, live: true, act: () => this.ask(level, r.k),
      page: () => { const n = this.asked(level, r.k), c = clueFor(level, r.k, G, this), at = n > 1 && this.where(level, r.k);
        return `<div class="pg-h">${r.t}</div>` + (n ? `<div class="clue"><b>${G.loss.gone() ? 'Juniper' : 'Sable'}</b>${c[0]}</div>` : '') + (n > 1 ? `<div class="clue">${c[1]}</div>` : '')
          + (n > 1 ? (at ? `<div class="pg-foot">There's a circle on your map where you should look.</div>` : '') : `<div class="clue-ask"><span class="btn a">A</span> ${n ? 'Ask her to be a bit clearer' : `Ask ${G.loss.gone() ? 'Juniper' : 'Sable'} for a clue`}</div>`); } })) };
  }
  order(level, rows) { // the main job first, then whatever is closest
    const p = this.G.player.pos, d = new Map(); rows.forEach((r, i) => { const w = this.where(level, r.k); d.set(r, (w ? Math.hypot(w.x - p.x, w.z - p.z) : 400) + i * 0.01); });
    const main = rows.find((r) => MAIN.includes(r.k)); return rows.slice().sort((a, b) => (b === main ? 1 : 0) - (a === main ? 1 : 0) || d.get(a) - d.get(b));
  }
  short(level, rows) { // what the on-screen list shows: three at most. A row stays put until it is done or you have gone well away from it, and a finished one lingers a moment
    const t = this.G.time, left = this.order(level, rows.filter((r) => r.n < r.of)); if (this.shownOn !== level) { this.shownOn = level; this.shown = []; this.sortT = 0; }
    const by = new Map(rows.map((r) => [r.k, r])); let keep = this.shown.filter((q) => by.has(q.k));
    for (const q of keep) { const r = by.get(q.k); if (r.n >= r.of) { if (!q.end) q.end = t + 4; } else q.end = 0; }
    keep = keep.filter((q) => !q.end || t < q.end);
    if (t >= this.sortT) { this.sortT = t + 12; const want = left.slice(0, 3).map((r) => r.k); keep = keep.filter((q) => q.end || want.includes(q.k)); }
    for (const r of left) { if (keep.length >= 3) break; if (!keep.some((q) => q.k === r.k)) keep.push({ k: r.k, end: 0 }); }
    this.shown = keep; return { rows: keep.map((q) => by.get(q.k)), more: left.filter((r) => !keep.some((q) => q.k === r.k)).length };
  }
  near(p) { const q = surfaceAt(p.x, p.z); return q ? LEVEL_OF(q.id) : null; } // the level a point is on
  lampsDone(id) {
    const s = this.G.state;
    if (this.ISLE[id]?.lampKey) return sum(s[this.ISLE[id].lampKey]);
    if (id === 'cinder') return sum(s.cinder?.vents);
    if (id in { cspout: 1, craft: 1, chollow: 1 }) return sum(s.cisles?.[{ cspout: 'forge', craft: 'bells', chollow: 'nests' }[id]]);
    return sum(s[id]?.[{ rime: 'fires', clock: 'clocks', tide: 'shrines', bloom: 'flowers', moon: 'beacons', dune: 'dials', storm: 'rods', prism: 'lamps', echo: 'lamps', cap: 'lamps', bub: 'lamps', tee: 'lamps', roll: 'gongs', ring: 'lamps', year: 'lamps', tind: 'lamps', weir: 'lamps', wool: 'lamps', trun: 'lamps', lode: 'lamps', slip: 'lamps', span: 'lamps', mum: 'lamps', gliss: 'lamps', sway: 'lamps' }[id]]);
  }
  rowsHtml(g) {
    return g.rows.map((r) => { const done = r.n >= r.of; return `<div class="tk-row${done ? ' done' : ''}"><i>${done ? '&#10003;' : ''}</i><b>${r.t}</b>${r.of > 1 ? `<span>${r.n} / ${r.of}</span>` : ''}</div>`; }).join('');
  }

  // ----- the on-screen checklist -----
  update(dt, show) {
    const G = this.G, on = show && G.state.opt?.track !== 0 && !this.open;
    this.tk.classList.toggle('hidden', !on); if (!on) return;
    if ((this.t -= dt) > 0) return; this.t = 0.25;
    const g = this.goals(G.level); if (!g) return;
    const nx = this.next(), nt = nx && nx.lv !== G.level ? nx.t : ''; // the nudge shows only when it points past this isle's own list
    const sh = this.short(G.level, g.rows), more = sh.more; g.rows = sh.rows;
    const key = g.title + JSON.stringify(g.rows); if (key === this.lastKey && nt === this.lastNext && more === this.lastMore) return; this.lastNext = nt; this.lastMore = more;
    const was = this.lastKey && this.lastKey.startsWith(g.title) ? JSON.parse(this.lastKey.slice(g.title.length)) : null; this.lastKey = key;
    this.tk.innerHTML = `<div class="tk-title">${g.title}</div>` + this.rowsHtml(g) + (more ? `<div class="tk-more">and ${more} more</div>` : '') + (nt ? `<div class="tk-next"><span>Next</span>${nt}</div>` : '');
    if (was) g.rows.forEach((r, i) => { const o = was.find((q) => q.k === r.k); if (o && r.n > o.n) this.tk.children[i + 1]?.classList.add('pop'); });
  }

  // ----- the map -----
  worldsKnown() { const w = this.G.state.wonders || {}; return WORLD_IDS.filter((id) => id === 'wisp' || w[id] || (id === 'sun' && this.G.state.sunOpen)); }
  show() {
    this.open = true; this.world = worldOfLevel(this.G.level); this.ov.classList.remove('hidden'); sfx('ui'); this.draw(0);
  }
  hide() { this.open = false; this.ov.classList.add('hidden'); }
  tick(dt, input) { // called instead of the game update while the map is open
    if (input.pressed.map || input.pressed.back || input.pressed.pause || input.pressed.confirm) { this.hide(); sfx('ui'); return; }
    const ws = this.worldsKnown(); if (ws.length > 1 && (input.pressed.page1 || input.pressed.page2)) { const i = ws.indexOf(this.world); this.world = ws[(i + (input.pressed.page2 ? 1 : ws.length - 1)) % ws.length]; this.side = null; sfx('ui'); }
    this.draw(dt);
  }
  land(world) { // sample the islands once per world: height and level per cell
    if (this.lands[world]) return this.lands[world];
    const isl = ISLANDS.filter((i) => worldOfLevel(LEVEL_OF(i.id)) === world);
    let x0 = 1e9, x1 = -1e9, z0 = 1e9, z1 = -1e9;
    for (const i of isl) { const r = i.R * (i.S || 1) * 1.15; x0 = Math.min(x0, i.cx - r); x1 = Math.max(x1, i.cx + r); z0 = Math.min(z0, i.cz - r); z1 = Math.max(z1, i.cz + r); }
    const pad = Math.max(x1 - x0, z1 - z0) * 0.06; x0 -= pad; x1 += pad; z0 -= pad; z1 += pad;
    const cell = Math.max(x1 - x0, z1 - z0) / 300, W = Math.ceil((x1 - x0) / cell), H = Math.ceil((z1 - z0) / cell);
    const ys = new Float32Array(W * H).fill(NaN), lv = new Array(W * H); let ymin = 1e9, ymax = -1e9;
    for (let j = 0; j < H; j++) for (let i = 0; i < W; i++) { const q = surfaceAt(x0 + (i + 0.5) * cell, z0 + (j + 0.5) * cell); if (!q) continue; const k = j * W + i; ys[k] = q.y; lv[k] = LEVEL_OF(q.id); ymin = Math.min(ymin, q.y); ymax = Math.max(ymax, q.y); }
    const c = document.createElement('canvas'); c.width = W; c.height = H;
    return (this.lands[world] = { x0, z0, x1, z1, cell, W, H, ys, lv, ymin, ymax, c, key: '', isl });
  }
  paintLand(L) {
    const s = this.G.state, key = Object.keys(this.ISLE).map((id) => s[this.ISLE[id].flag] ? 1 : 0).join('') + (s.heart3 ? 'd' : '') + (s.wick?.open ? 'w' : '') + (s.reed?.open ? 'r' : '') + (s.down?.open ? 'o' : '') + (s.holl?.open ? 'h' : '') + (s.fair ? 'f' : ''); if (L.key === key) return; L.key = key;
    const ctx = L.c.getContext('2d'), img = ctx.createImageData(L.W, L.H), d = img.data, span = Math.max(1, L.ymax - L.ymin);
    for (let k = 0; k < L.W * L.H; k++) {
      const y = L.ys[k]; if (y !== y) continue; const l = L.lv[k] || 'home', road = l.startsWith('road-'), awake = road || s.heart3 && worldOfLevel(l) === 'wisp' || s[this.ISLE[l === 'keep' ? 'home' : l]?.flag] || l === 'home' || s[l]?.open || l === 'fair';
      const t = l === 'reed' && y > -0.2 ? TINT.home : TINT[l] || (road ? ROAD_TINT : TINT.home), shade = 0.62 + 0.5 * (y - L.ymin) / span;
      const gy = 0.3 * t[0] + 0.55 * t[1] + 0.15 * t[2], m = awake ? 1 : 0.12, c = (v) => Math.min(255, (gy * 0.8 + (v - gy * 0.8) * m) * shade);
      d[k * 4] = c(t[0]); d[k * 4 + 1] = c(t[1]); d[k * 4 + 2] = c(t[2]); d[k * 4 + 3] = 255;
    }
    ctx.putImageData(img, 0, 0);
  }
  draw(dt) {
    const G = this.G, s = G.state, I = this.ISLE, cv = this.cv, dpr = Math.min(2, window.devicePixelRatio || 1);
    const cw = cv.clientWidth * dpr, ch = cv.clientHeight * dpr; if (!cw) return; if (cv.width !== cw || cv.height !== ch) { cv.width = cw; cv.height = ch; }
    const L = this.land(this.world); this.paintLand(L); this.t += dt || 0;
    const ctx = cv.getContext('2d'), sc = Math.min(cw / (L.x1 - L.x0), ch / (L.z1 - L.z0)), ox = (cw - (L.x1 - L.x0) * sc) / 2, oz = (ch - (L.z1 - L.z0) * sc) / 2;
    const X = (x) => ox + (x - L.x0) * sc, Z = (z) => oz + (z - L.z0) * sc, u = ch / 100, pulse = 0.5 + 0.5 * Math.sin(this.t * 4);
    ctx.clearRect(0, 0, cw, ch);
    // wind roads: dotted lines, bright when open
    ctx.save(); ctx.setLineDash([u * 0.6, u * 1.1]); ctx.lineWidth = u * 0.35; ctx.lineCap = 'round';
    for (const r of ROADS) { if (worldOfLevel(r.to) !== this.world) continue; const A = ISLANDS.find((i) => i.id === r.from), D = ISLANDS.find((i) => i.id === r.to), pts = [A, ...r.islets, D];
      ctx.strokeStyle = G.roadOpen?.(r) ? 'rgba(255,214,140,.85)' : 'rgba(200,210,230,.3)'; ctx.beginPath(); pts.forEach((p, i) => i ? ctx.lineTo(X(p.cx), Z(p.cz)) : ctx.moveTo(X(p.cx), Z(p.cz))); ctx.stroke(); }
    ctx.restore();
    ctx.save(); ctx.shadowColor = 'rgba(0,0,0,.7)'; ctx.shadowBlur = u * 1.6; ctx.shadowOffsetY = u * 0.5; ctx.imageSmoothingEnabled = true;
    ctx.drawImage(L.c, X(L.x0), Z(L.z0), L.W * L.cell * sc, L.H * L.cell * sc); ctx.restore();
    // markers
    const mk = [], add = (p, kind, done, col) => p && mk.push({ x: p.x, z: p.z, kind, done, col });
    for (const id in G.showpiece) add(G.showpiece[id].T, 'lamp', G.showpiece[id].taken);
    for (const id in G.lampsOf) G.lampsOf[id].forEach((b, i) => add(b.pos, 'lamp', !!s[I[id].lampKey][i]));
    G.cinder.vents.forEach((v, i) => add(v.pos, 'lamp', !!s.cinder.vents[i]));
    G.cisles.forges.forEach((f, i) => add(f.pos, 'lamp', !!s.cisles.forge[i])); G.cisles.bells.forEach((b, i) => add(b.pos, 'lamp', !!s.cisles.bells[i])); G.cisles.nests.forEach((n, i) => add(n.pos, 'lamp', !!s.cisles.nests[i]));
    G.rime.fires.forEach((f, i) => add(f.pos, 'lamp', !!s.rime.fires[i])); G.clock.clocks.forEach((c, i) => add(c.pos, 'lamp', !!s.clock.clocks[i])); G.tide.shrines.forEach((c, i) => add(c.pos, 'lamp', !!s.tide.shrines[i])); G.bloom.mesas.forEach((m) => add(m.c, 'lamp', !!s.bloom.flowers[m.k])); G.moon.bridges.forEach((b) => add(b.beacon.pos, 'lamp', !!s.moon.beacons[b.k])); G.dune.dials.forEach((d) => add(d.pos, 'lamp', !!s.dune.dials[d.i])); G.storm.rods.forEach((r) => add(r.pos, 'lamp', !!s.storm.rods[r.i])); G.prism.lamps.forEach((l) => add(l.pos, 'lamp', !!s.prism.lamps[l.i])); G.echo.lamps.forEach((l) => add(l.pos, 'lamp', !!s.echo.lamps[l.i])); G.cap.lamps.forEach((l) => add(l.pos, 'lamp', !!s.cap.lamps[l.i])); G.bub.lamps.forEach((l) => add(l.pos, 'lamp', !!s.bub.lamps[l.pearl])); G.tee.lamps.forEach((l) => add(l.pos, 'lamp', !!s.tee.lamps[l.i])); G.roll.gongs.forEach((g) => add(g.pos, 'lamp', !!s.roll.gongs[g.i]));
    for (const id in G.heartOf) { const h = G.heartOf[id]; if (h?.pos) add(h.pos, 'heart', !!s[I[id].flag]); }
    for (const g of G.guardians.all) if (s[I[g.isle]?.flag]) add(g.home, 'guard', g.dead);
    for (const b of G.quests.all) if (!b.taken) add(b.pos, 'bloom', false);
    for (const c of G.caches) if (!s.caches[c.to]) add(c.pos, 'cache', false);
    for (const k in G.wisps) if (!s.wisps.includes(k)) add(G.wisps[k].obj.position, 'wisp', false, WISP_COL[k]);
    if (G.ferryStone) add({ x: G.ferryStone.x, z: G.ferryStone.z }, 'ferry', false);
    if (G.voyage?.ship.visible) add(G.voyage.ship.position, 'ship', false);
    if (G.keeper) add(G.keeper.pos, 'sable', false);
    if (G.ray?.mapMark()) add(G.ray.mapMark(), 'ray', false);
    if (s.tower?.done && G.missions) { const M = G.missions; for (const id in M.chiefAt) if (M.open(id) && !M.done(id, 'chief')) add(M.chiefAt[id], 'shard', false); for (const id in G.folk.people) { const q = G.folk.people[id]; if (!M.done(q.d.world, 'folk-' + id)) add(q.pos, 'shard', false); } } // the Wayfarer's Compass
    if (s.spin?.done && G.sparks) for (const sp of G.sparks) if (!sp.taken && !s.sparks?.[sp.id]) add(sp.pos, 'spark', false); // the Spyglass
    if (s.clues) for (const id in s.clues) if (s.clues[id] > 1) { const c = id.indexOf(':'), lv = id.slice(0, c), k = id.slice(c + 1).startsWith('b:') ? 'blossoms' : id.slice(c + 1); if (worldOfLevel(lv) !== this.world || this.clueKey(lv, k) !== id || !this.goals(lv)?.rows.some((r) => r.k === k && r.n < r.of)) continue;
      const w = this.where(lv, k); if (!w) continue; const h = Math.sin(w.x * 12.9 + w.z * 78.2) * 43758.5, a = (h - Math.floor(h)) * 6.283, R = 15; // the circle holds the place, but not at its middle
      ctx.save(); ctx.beginPath(); ctx.arc(X(w.x + Math.cos(a) * 7), Z(w.z + Math.sin(a) * 7), Math.max(R * sc, u * 3), 0, 7); ctx.fillStyle = 'rgba(255,200,90,.16)'; ctx.fill(); ctx.lineWidth = u * 0.45; ctx.setLineDash([u * 1.2, u * 0.9]); ctx.strokeStyle = `rgba(255,205,110,${0.65 + pulse * 0.35})`; ctx.stroke(); ctx.restore(); }
    const nx = this.next(); if (nx?.at && worldOfLevel(this.near(nx.at)) === this.world) add(nx.at, 'next', false);
    this.marks = mk;
    for (const m of mk) { if (m.x < L.x0 || m.x > L.x1 || m.z < L.z0 || m.z > L.z1) continue; this.mark(ctx, X(m.x), Z(m.z), m, u, pulse); }
    // isle names
    ctx.textAlign = 'center'; ctx.textBaseline = 'middle'; ctx.lineJoin = 'round';
    for (const i of L.isl) { const lv = LEVEL_OF(i.id); if (lv.startsWith('road-') || (i.R < 10 && i.id !== 'keep') || i.id === 'arena') continue; const name = LABEL[i.id] || (I[i.id] && I[i.id].name); if (!name) continue;
      const big = i.R * (i.S || 1) > 30, y = Z(i.cz - i.R * (i.S || 1) * 0.55); ctx.font = `${(big ? 2.6 : 2) * u}px Marcellus, Georgia, serif`;
      ctx.lineWidth = u * 0.6; ctx.strokeStyle = 'rgba(8,10,22,.85)'; ctx.strokeText(name, X(i.cx), y); ctx.fillStyle = s[I[i.id]?.flag] || i.id === 'home' || i.id === 'keep' ? '#ffe7b0' : '#c9cfe0'; ctx.fillText(name, X(i.cx), y); }
    // you
    if (worldOfLevel(G.level) === this.world) { const p = G.player.pos, yw = window.__cam?.yaw ?? G.player.yaw, f = Math.atan2(-Math.sin(yw), Math.cos(yw)); // the way the camera faces
      ctx.save(); ctx.translate(X(p.x), Z(p.z)); ctx.rotate(f); ctx.beginPath(); ctx.arc(0, 0, u * (2.2 + pulse * 0.6), 0, 7); ctx.fillStyle = 'rgba(255,230,150,.18)'; ctx.fill();
      ctx.beginPath(); ctx.moveTo(0, -u * 1.8); ctx.lineTo(u * 1.15, u * 1.2); ctx.lineTo(0, u * 0.55); ctx.lineTo(-u * 1.15, u * 1.2); ctx.closePath(); ctx.fillStyle = '#ffd36a'; ctx.strokeStyle = '#1a1206'; ctx.lineWidth = u * 0.3; ctx.fill(); ctx.stroke(); ctx.restore(); }
    if (!this.side || this.side !== this.world + this.lastKey) this.drawSide();
  }
  mark(ctx, x, y, m, u, pulse) {
    ctx.save(); ctx.translate(x, y); ctx.lineWidth = u * 0.28;
    if (m.kind === 'lamp') { ctx.beginPath(); ctx.arc(0, 0, u * 0.95, 0, 7); if (m.done) { ctx.fillStyle = '#ffc24a'; ctx.fill(); ctx.strokeStyle = '#3a2205'; ctx.stroke(); } else { ctx.strokeStyle = `rgba(255,255,255,${0.55 + pulse * 0.45})`; ctx.lineWidth = u * 0.4; ctx.stroke(); ctx.fillStyle = 'rgba(10,14,30,.6)'; ctx.fill(); } }
    else if (m.kind === 'heart') { const r = u * 1.5; ctx.beginPath(); ctx.moveTo(0, -r); ctx.lineTo(r * 0.7, 0); ctx.lineTo(0, r); ctx.lineTo(-r * 0.7, 0); ctx.closePath(); ctx.fillStyle = m.done ? '#fff0b0' : 'rgba(150,160,190,.9)'; ctx.strokeStyle = m.done ? '#a06a10' : '#1a2034'; ctx.fill(); ctx.stroke(); }
    else if (m.kind === 'spark') { ctx.fillStyle = '#ffb8e0'; ctx.strokeStyle = '#3a1030'; ctx.beginPath(); for (let k = 0; k < 8; k++) { const a = k * 0.7854, r = k % 2 ? u * 0.3 : u * 0.75; ctx.lineTo(Math.cos(a) * r, Math.sin(a) * r); } ctx.closePath(); ctx.fill(); ctx.stroke(); }
    else if (m.kind === 'bloom') { ctx.fillStyle = '#ff8fc0'; ctx.strokeStyle = '#3a1024'; for (let k = 0; k < 5; k++) { const a = k * 1.2566; ctx.beginPath(); ctx.arc(Math.cos(a) * u * 0.55, Math.sin(a) * u * 0.55, u * 0.42, 0, 7); ctx.fill(); } ctx.beginPath(); ctx.arc(0, 0, u * 0.3, 0, 7); ctx.fillStyle = '#ffe28a'; ctx.fill(); }
    else if (m.kind === 'wisp') { ctx.beginPath(); ctx.arc(0, 0, u * (0.9 + pulse * 0.35), 0, 7); ctx.fillStyle = m.col; ctx.shadowColor = m.col; ctx.shadowBlur = u * 2; ctx.fill(); }
    else if (m.kind === 'cache') { ctx.fillStyle = '#c88a4a'; ctx.strokeStyle = '#2a1606'; ctx.fillRect(-u * 0.8, -u * 0.55, u * 1.6, u * 1.1); ctx.strokeRect(-u * 0.8, -u * 0.55, u * 1.6, u * 1.1); }
    else if (m.kind === 'guard') { ctx.beginPath(); ctx.arc(0, 0, u * 1.2, 0, 7); ctx.fillStyle = m.done ? '#9fe0a0' : '#e0504a'; ctx.strokeStyle = '#1a0a0a'; ctx.fill(); ctx.stroke(); ctx.fillStyle = '#1a0a0a'; ctx.font = `bold ${u * 1.5}px sans-serif`; ctx.textAlign = 'center'; ctx.textBaseline = 'middle'; ctx.fillText(m.done ? '\u2713' : '!', 0, u * 0.1); }
    else if (m.kind === 'ferry') { ctx.beginPath(); ctx.arc(0, 0, u * 1, 0, 7); ctx.fillStyle = '#7fe6ff'; ctx.strokeStyle = '#0a2a34'; ctx.fill(); ctx.stroke(); }
    else if (m.kind === 'ship') { ctx.fillStyle = '#e8d2a0'; ctx.strokeStyle = '#2a1a08'; ctx.beginPath(); ctx.moveTo(-u * 1.4, -u * 0.2); ctx.lineTo(u * 1.4, -u * 0.2); ctx.lineTo(u * 0.9, u * 0.8); ctx.lineTo(-u * 0.9, u * 0.8); ctx.closePath(); ctx.fill(); ctx.stroke(); ctx.beginPath(); ctx.moveTo(0, -u * 0.2); ctx.lineTo(0, -u * 1.6); ctx.lineTo(u * 0.9, -u * 0.5); ctx.closePath(); ctx.fill(); ctx.stroke(); }
    else if (m.kind === 'ray') { ctx.fillStyle = '#5fd0ff'; ctx.strokeStyle = '#06202c'; ctx.beginPath(); ctx.moveTo(0, -u * 0.8); ctx.quadraticCurveTo(u * 1.2, -u * 0.5, u * 1.7, u * 0.5); ctx.quadraticCurveTo(u * 0.6, u * 0.2, 0, u * 0.9); ctx.quadraticCurveTo(-u * 0.6, u * 0.2, -u * 1.7, u * 0.5); ctx.quadraticCurveTo(-u * 1.2, -u * 0.5, 0, -u * 0.8); ctx.fill(); ctx.stroke(); }
    else if (m.kind === 'next') { const r = u * (1.7 + pulse * 0.5); ctx.beginPath(); for (let k = 0; k < 10; k++) { const a = k * Math.PI / 5 - Math.PI / 2, q = k % 2 ? r * 0.45 : r; ctx.lineTo(Math.cos(a) * q, Math.sin(a) * q); } ctx.closePath(); ctx.fillStyle = '#ffe680'; ctx.shadowColor = '#ffd040'; ctx.shadowBlur = u * 2.5; ctx.fill(); ctx.shadowBlur = 0; ctx.strokeStyle = '#3a2a00'; ctx.stroke(); }
    else if (m.kind === 'shard') { const r = u * 0.9; ctx.beginPath(); for (let k = 0; k < 8; k++) { const a = k * Math.PI / 4, q = k % 2 ? r * 0.4 : r; ctx.lineTo(Math.cos(a) * q, Math.sin(a) * q); } ctx.closePath(); ctx.fillStyle = '#ffe27a'; ctx.strokeStyle = '#3a2a05'; ctx.fill(); ctx.stroke(); }
    else if (m.kind === 'sable') { ctx.beginPath(); ctx.arc(0, 0, u * 0.8, 0, 7); ctx.fillStyle = '#ffd98a'; ctx.strokeStyle = '#2a1a06'; ctx.fill(); ctx.stroke(); }
    ctx.restore();
  }
  drawSide() {
    const G = this.G, s = G.state, I = this.ISLE, here = worldOfLevel(G.level) === this.world; this.side = this.world + this.lastKey;
    $('atlas-title').textContent = WORLD_NAME[this.world];
    const isles = Object.keys(I).filter((id) => worldOfLevel(id) === this.world), awake = isles.filter((id) => s[I[id].flag]).length;
    $('atlas-sub').innerHTML = `Hearts awake &nbsp;${awake} / ${isles.length}`;
    const g = here && this.goals(G.level);
    $('atlas-list').innerHTML = g ? `<div class="tk-title">You are on ${g.title}</div>` + this.rowsHtml(g)
      : `<div class="tk-title">Still asleep</div>` + (isles.filter((id) => !s[I[id].flag]).map((id) => `<div class="tk-row"><i></i><b>${I[id].name}</b></div>`).join('') || '<div class="tk-row done"><i>&#10003;</i><b>All awake</b></div>');
    const nx = this.next(); if (nx) $('atlas-list').innerHTML += `<div class="tk-next"><span>Next</span>${nx.t}</div>`;
    const key = [['next', 'Next'], ['lamp', 'Goal'], ['lampdone', 'Done'], ['heart', 'Heartstone'], ['bloom', 'Heart blossom trial'], ['spark', 'Lost sparkling'], ['wisp', 'Wisp to befriend'], ['cache', 'Wayfarer\'s cache'], ['guard', 'Guardian'], ['ship', 'Sky-ship'], ['ferry', 'Ferry stone'], ['sable', 'Sable'], ['ray', 'Loft the skyray']];
    $('atlas-key').innerHTML = key.map(([k, t]) => `<div class="key"><canvas data-k="${k}" width="40" height="40"></canvas>${t}</div>`).join('');
    for (const c of $('atlas-key').querySelectorAll('canvas')) { const k = c.dataset.k, ctx = c.getContext('2d'); this.mark(ctx, 20, 20, { kind: k === 'lampdone' ? 'lamp' : k, done: k === 'lampdone', col: '#ff9a4a' }, 8, 1); }
    const more = this.worldsKnown().length > 1;
    $('atlas-help').innerHTML = (more ? '<span class="btn">LB</span> <span class="btn">RB</span> other worlds &nbsp; ' : '') + `<span class="btn b">B</span> or ${VIEW_BTN} close`;
  }
}

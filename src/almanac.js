// The Almanac: Yearwood's dungeon, a tower of three floors on an islet east of the wood. Its season stones, sunflowers and
// leaf pile are Yearwood's own (Year.stone, flower, pileAt), so every spell at a stone turns the year for the whole world,
// and each floor wants the seasons in an order.
//   The ground: the sunflower stair up to the first floor, its foot choked by a thicket. Thorns only burn when fire can
//   catch (summer or autumn); burnt, the first flower can grow, and in summer the three heads are steps.
//   The first floor: a fall pours from a cistern on the second floor. Water first: spring rain fills the cistern (summer
//   drains it, autumn and winter keep what is there), and winter freezes a full fall into ice ledges up to the second floor.
//   A dry fall freezes into nothing.
//   The second floor: the top stands far off and higher. Autumn at the floor's stone piles leaves that throw you up, and
//   its wind carries a glide across.
//   The top: the garrison, and a chest with the Hare's Anklet (sprint 20% faster) and a sun shard.
// State key `alm` ({ seen, thorns, full, done }).
import * as THREE from 'three';
import { Dungeon } from './dungeon.js';
import { patchLit } from './shaders.js';
import { colliders, groundAt } from './world.js';
import { sfx } from './audio.js';
import { burst, spawn } from './fx.js';
import { rumble } from './input.js';

const F1 = 8, F2 = 17, TOP = 22, FILL_V = 0.6;
const v3 = new THREE.Vector3();
const yawOf = (n) => Math.atan2(n.x, n.z);

export class Almanac extends Dungeon {
  constructor(G) {
    super(G, { key: 'alm', isle: 'yalm', home: 'year', level: 'year', world: 'year', short: 'Almanac', title: 'The Almanac', where: 'east of Yearwood', tagline: 'Every floor its season',
      mission: 'Reach the top of the Almanac', hint: 'Each floor of the Almanac wants its seasons in order. Its stones turn the year like any other.', stone: 0x9a9080, prize: { name: 'The Hare\'s Anklet', desc: 'Sprint a fifth faster, everywhere', color: 0xe0a040 } });
    const Y = this.Y = G.year, C = this.C, y0 = this.y0, dir = this.dir, side = this.side, at = (a, b, y) => C.clone().addScaledVector(dir, a).addScaledVector(side, b).setY(y0 + y);
    const ground = (p) => { p.y = groundAt(p.x, p.z, y0 + 3); return p; };
    const deck = (p, r, below = 0) => { this.floor(p, p.y, r, 0xe0c070); const h = p.y - y0 + below;
      const col = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(1.4, below ? 0.6 : 1.8, h, 10), this.stoneM)); col.position.copy(p).setY(p.y - h / 2 - 0.6); col.castShadow = true; colliders.push({ x: p.x, z: p.z, r: 1.6, top: p.y - 0.8, bottom: p.y - h }); };
    // the top stands out past the islet's edge on its own spire, far beyond a plain glide from the second floor
    this.f1 = at(-8, 6, F1); deck(this.f1, 5); this.f2 = at(8, 12, F2); deck(this.f2, 5.5); this.T = at(8, -31, TOP); deck(this.T, 6, 20); this.beam(this.T, 0xe0c070);
    // ----- the ground: a season stone, the sunflower stair round the first floor, the thicket at its foot -----
    const back = dir.clone().negate();
    this.st0 = Y.stones.length; Y.stone(ground(at(-18, -4, 0)), yawOf(back));
    this.flowers = [2.6, 5.2, 7.6].map((h, k) => { const th = -0.5 + k * 0.38, p = this.f1.clone().addScaledVector(back, Math.cos(th) * 7).addScaledVector(side, Math.sin(th) * 7); return Y.flower(ground(p), h, false); });
    { const f = this.flowers[0], g = this.lv(new THREE.Group()); g.position.copy(f.pos); this.thicket = g; f.choked = !this.S.thorns;
      const tm = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a2a3a, flatShading: true })), sm = new THREE.MeshLambertMaterial({ color: 0x2a1a24 });
      for (let k = 0; k < 9; k++) { const a = k / 9 * 6.283, m = new THREE.Mesh(new THREE.IcosahedronGeometry(1.0 + (k % 3) * 0.2, 0), tm); m.position.set(Math.cos(a) * 1.4, 0.8 + (k % 2) * 0.7, Math.sin(a) * 1.4); g.add(m); }
      const cap = new THREE.Mesh(new THREE.IcosahedronGeometry(1.4, 0), tm); cap.position.y = 2.3; g.add(cap);
      for (let k = 0; k < 22; k++) { const a = k * 2.4, y = 0.4 + (k % 5) * 0.55, sp = new THREE.Mesh(new THREE.ConeGeometry(0.09, 0.6, 4), sm); sp.position.set(Math.cos(a) * 2.0, y, Math.sin(a) * 2.0); sp.rotation.set(Math.sin(a) * 1.5, 0, -Math.cos(a) * 1.5); g.add(sp); }
      this.thornCol = { x: f.pos.x, z: f.pos.z, r: 2.2, top: f.pos.y + 3.2 }; colliders.push(this.thornCol); }
    // ----- the first floor: its stone, the cistern's fall and the ice ledges up the gap -----
    const u = this.f2.clone().sub(this.f1).setY(0), D = u.length(); u.normalize(); const up = new THREE.Vector3(-u.z, 0, u.x); this.u = u;
    this.st1 = Y.stones.length; Y.stone(this.f1.clone().addScaledVector(u, -2.2).addScaledVector(up, -2.2), yawOf(u));
    const fx = this.f1.clone().addScaledVector(u, D - 6.6); this.fallAt = fx;
    { const h = F2 + 0.6, sheet = new THREE.Mesh(new THREE.PlaneGeometry(2.6, h), Y.falls.sheet.material); sheet.position.copy(fx).setY(y0 + h / 2 - 0.3); sheet.rotation.y = yawOf(up); this.lv(sheet); this.sheet = sheet;
      const frozen = this.lv(new THREE.Group()); frozen.position.copy(fx).setY(y0 + F2); for (let k = 0; k < 5; k++) { const ch = (F2 - 1) * (0.55 + (k % 3) * 0.2), m = new THREE.Mesh(new THREE.CylinderGeometry(0.6, 0.25, ch, 5), Y.iceM); m.position.set(0, -ch / 2, 0); m.position.addScaledVector(up, -1 + k * 0.5); frozen.add(m); } this.frozen = frozen;
      const lip = this.lv(new THREE.Mesh(new THREE.BoxGeometry(2.8, 0.5, 2.2), this.stoneM)); lip.position.copy(fx).addScaledVector(u, 1.0).setY(y0 + F2 - 0.25); lip.rotation.y = yawOf(u); }
    this.ledges = [[1.6, 2.4], [3.2, 4.8], [4.8, 7.2]].map(([d, h]) => { const p = this.f1.clone().addScaledVector(u, 5 + d).setY(y0 + F1 + h), m = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(1.4, 1.0, 0.45, 7), Y.iceM)); m.position.copy(p).setY(p.y - 0.22);
      const pf = { x: p.x, z: p.z, r: 1.4, top: p.y, bottom: p.y - 0.4, solid: false }; G.platforms.push(pf); return { m, pf, p }; });
    // ----- the second floor: the cistern, the wind stone, the leaf pile -----
    const cis = this.cisAt = this.f2.clone().addScaledVector(u, -2.6); cis.y = y0 + F2;
    { const rim = this.lv(new THREE.Mesh(new THREE.TorusGeometry(1.5, 0.3, 6, 18), this.stoneM)); rim.rotation.x = Math.PI / 2; rim.position.copy(cis).setY(cis.y + 0.6);
      const wall = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(1.7, 1.8, 0.7, 18, 1, true), this.stoneM)); wall.position.copy(cis).setY(cis.y + 0.3);
      this.water = this.lv(new THREE.Mesh(new THREE.CircleGeometry(1.45, 18), Y.waterM)); this.water.rotation.x = -Math.PI / 2; this.water.position.copy(cis);
      this.ice = this.lv(new THREE.Mesh(new THREE.CircleGeometry(1.45, 18), Y.iceM)); this.ice.rotation.x = -Math.PI / 2; this.ice.position.copy(cis);
      colliders.push({ x: cis.x, z: cis.z, r: 1.7, top: cis.y + 0.7 }); }
    const v = this.T.clone().sub(this.f2).setY(0).normalize(), vp = new THREE.Vector3(-v.z, 0, v.x); this.v = v;
    this.st2 = Y.stones.length; Y.stone(this.f2.clone().addScaledVector(v, -1.5).addScaledVector(vp, 2.6), yawOf(v), { wind: true });
    this.pile = Y.pileAt(this.f2.clone().addScaledVector(v, 3.2));
    // the top
    const q = this.f2.clone().sub(this.T).setY(0).normalize(), qp = new THREE.Vector3(-q.z, 0, q.x);
    this.makeChest(this.T.clone().addScaledVector(qp, 2.6).addScaledVector(q, -1.6), 0x6a4a30, 0xe0a040); this.top = this.T.clone();
    this.fill = this.S.full ? 1 : 0; this.burnT = -1;
    Y.onSeason.push((sea) => { if (sea === 'spring' && !this.S.full) { this.S.full = 1; if (this.near(30)) G.hintOnce('alm-fill', 'Spring rain fills the cistern on the second floor, and its fall runs again.', 7); }
      else if (sea === 'summer' && this.S.full) { this.S.full = 0; if (this.near(30)) G.hintOnce('alm-dry', 'Summer drains the cistern dry.', 5); }
      else if (sea === 'winter' && !this.S.full && this.near(30)) G.hintOnce('alm-nothing', 'Winter, but the fall is dry: there is nothing to freeze. Fill the cistern first.', 8); });
  }
  near(r) { const p = this.G.player.pos; return this.here() && Math.hypot(p.x - this.C.x, p.z - this.C.z) < r + 26; }
  prize() { this.G.hintOnce('alm-anklet', 'The Hare\'s Anklet: hold the sprint and you run a fifth faster than before, everywhere.', 10); }
  restoreMore() { if (this.S.thorns) this.clearThorns(true); this.fill = this.S.full ? 1 : 0; }
  clearThorns(quiet) { const G = this.G; this.S.thorns = 1; this.flowers[0].choked = false; this.thornCol.top = -1e9; this.thornCol.r = 0;
    if (quiet) { this.thicket.visible = false; return; } this.burnT = 0; sfx('burn'); sfx('ember'); burst(this.flowers[0].pos.clone().setY(this.flowers[0].pos.y + 1.5), { n: 60, color: 0xff8a3a, speed: 6, life: 0.9, size: 0.5, up: 3 });
    G.hintOnce('alm-thorns', this.Y.season === 'summer' ? 'The thicket burns away. The sunflower under it can grow.' : 'The thicket burns away. In summer the sunflower under it will grow.', 7); G.save(); }
  frozenNow() { return this.Y.season === 'winter' && this.fill > 0.9; }
  fireAt(pos, r) { const G = this.G; if (!this.here()) return false;
    if (!this.S.thorns && pos.distanceTo(v3.copy(this.flowers[0].pos).setY(this.flowers[0].pos.y + 1.5)) < r + 2.2) { const s = this.Y.season;
      if (s === 'summer' || s === 'autumn') this.clearThorns(); else { burst(pos, { n: 12, color: 0xc8d8e8, speed: 3, life: 0.5, size: 0.35 }); sfx('splash', 0.5); G.hintOnce('alm-wet', s === 'spring' ? 'Too wet: the thorns will not catch in spring rain. Fire only catches in summer or autumn.' : 'Too cold: the thorns will not catch under snow. Fire only catches in summer or autumn.', 7); }
      return true; }
    return false; }
  targets(consider, wantFire) { if (!this.here()) return; if ((wantFire || this.G.spells.kind === 'ember') && !this.S.thorns) { const p = this.flowers[0].pos, pl = this.G.player.pos; if (Math.abs(p.y - pl.y) < 4) consider(p.clone().setY(p.y + 1.5), 0.2); } }
  tick(dt) { const G = this.G, Y = this.Y, pl = G.player, p = pl.pos, sea = Y.season;
    if (this.burnT >= 0) { this.burnT += dt; const k = Math.min(1, this.burnT / 0.9); this.thicket.scale.setScalar(1 - k); if (Math.random() < dt * 40) spawn(v3.set(this.thicket.position.x + (Math.random() - 0.5) * 3, this.thicket.position.y + Math.random() * 3, this.thicket.position.z + (Math.random() - 0.5) * 3), { x: 0, y: 3, z: 0 }, { color: 0xff8a3a, life: 0.6, size: 0.35 }); if (k >= 1) { this.thicket.visible = false; this.burnT = -1; } }
    this.fill += ((this.S.full ? 1 : 0) - this.fill) * Math.min(1, dt * FILL_V * 3);
    const run = this.fill > 0.5 && (sea === 'spring' || sea === 'autumn'), fr = this.frozenNow();
    this.water.visible = this.fill > 0.05 && sea !== 'winter'; this.water.position.y = this.cisAt.y + 0.05 + this.fill * 0.5; this.ice.visible = this.fill > 0.5 && sea === 'winter'; this.ice.position.y = this.cisAt.y + 0.58;
    this.sheet.visible = run; this.frozen.visible = fr; for (const L of this.ledges) { L.m.visible = fr; L.pf.solid = fr; }
    if (run && Math.random() < dt * 14) spawn(v3.set(this.fallAt.x + (Math.random() - 0.5) * 2, this.y0 + 0.3, this.fallAt.z + (Math.random() - 0.5) * 2), { x: (Math.random() - 0.5) * 2, y: 2 + Math.random() * 3, z: (Math.random() - 0.5) * 2 }, { color: 0xdff2ff, life: 0.6, size: 0.35 });
    // hints by floor
    const dF1 = Math.hypot(p.x - this.f1.x, p.z - this.f1.z), dF2 = Math.hypot(p.x - this.f2.x, p.z - this.f2.z);
    if (!this.S.thorns && Math.hypot(p.x - this.flowers[0].pos.x, p.z - this.flowers[0].pos.z) < 6 && p.y < this.y0 + 2) G.hintOnce('alm-thicket', 'A thicket chokes the first sunflower of the stair. Thorns burn, when fire can catch.', 8);
    if (dF1 < 5.5 && p.y > this.y0 + F1 - 0.6 && p.y < this.y0 + F1 + 2 && !fr) G.hintOnce('alm-falls', 'A fall from the cistern above. Frozen, it would make ledges up, if there were water in it.', 8);
    if (dF2 < 6 && p.y > this.y0 + F2 - 0.6 && p.y < this.y0 + F2 + 2) G.hintOnce('alm-top', 'The top is far off and higher. This stone has an arrow: its autumn wind blows that way. And leaves pile up in autumn.', 9); }
}

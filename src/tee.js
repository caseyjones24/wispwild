// Teeterfall, the fourteenth world: a meadow of giant balance scales. Its rule: every scale weighs its two pans, and
// the heavier pan sinks (by half a stone or more; otherwise the beam levels). You weigh one and a half; a splash of
// water adds one (three at most), a Terra cast at a pan drops a stone into it (two); fire boils the water away and a
// gust knocks the stone out. Some pans carry a counterweight of their own (`base`).
// A catapult is a scale whose near pan is tied down by a rope: load the far pan, stand on the near one and burn the
// rope. The heavier the far pan, the harder it throws (`throwV`); the swing tips the far pan's load out, and once the
// near pan is down again the rope ties itself.
// Three brass lamps (ember lights them) ready the Scale Heart (`heart21`):
//   East, on a mesa: a counterweighted scale. Stand on its pan and fill the other.
//   West, on the islet `teeW`: a catapult throws you across; another on the islet throws you back.
//   North, on a column: a catapult throws you onto a ledge, where a scale holds a stone in its far pan. Rework the
//   weights until the pan beside the ledge carries you up to the lamp.
// State key `tee` ({ lamps: [..] }).
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Brazier, Gloomling, Gloomwing } from './entities.js';
import { Blossom, Summit } from './quests.js';

export const W_YOU = 1.5, W_WATER = 1, W_STONE = 2;
const LP = 4.6, L = 5.5, THM = 0.75, CH = 2, DROP = L * Math.sin(THM), SWING = 1.1, SNAP = 7;
const UP = new THREE.Vector3(0, 1, 0), v3 = new THREE.Vector3(), v3b = new THREE.Vector3(), v3c = new THREE.Vector3();
const fmt = (w) => { const n = Math.floor(w + 0.01), h = w - n > 0.25; return n || !h ? `${n}${h ? '½' : ''}` : '½'; };

export class Tee {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.tee = st.tee || {}; const S = st.tee; S.lamps = S.lamps || [0, 0, 0];
    this.t = 0; this.scales = [];
    const lv = this.lv = (o) => { o.userData.level = 'tee'; s.add(o); return o; };
    this.woodM = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a6038, flatShading: true })); this.brassM = patchLit(new THREE.MeshLambertMaterial({ color: 0xc8a050, flatShading: true }));
    this.rockM = patchLit(new THREE.MeshLambertMaterial({ color: 0xa08a70, flatShading: true })); this.ropeM = patchLit(new THREE.MeshLambertMaterial({ color: 0xc8b088 }));
    this.waterM = new THREE.MeshLambertMaterial({ color: 0x5ab0e8, emissive: 0x10304a, transparent: true, opacity: 0.8 }); this.stoneM = patchLit(new THREE.MeshLambertMaterial({ color: 0x7a7a70, flatShading: true }));
    const snap = (p) => { p.y = groundAt(p.x, p.z, p.y + 8); return p; }, X = new THREE.Vector3(1, 0, 0), Z = new THREE.Vector3(0, 0, 1);
    // ----- east: a counterweighted scale beside a mesa -----
    const E = snap(P('tee', 30, 0)); { const pv = snap(E.clone().add(v3.set(-5 - LP, 0, 0))), lowTop = pv.y + 0.35, eTop = lowTop + 2 * DROP;
      this.eTop = this.pillar(E, 3.2, eTop - E.y); this.addScale(pv.clone().setY(lowTop + CH + DROP), X, { base: [0, 1] }); }
    // ----- west: a catapult at the edge, the islet, and a catapult back -----
    const isl = ISLANDS.find((i) => i.id === 'teeW'), wC = snap(new THREE.Vector3(isl.cx, isl.cy + 4, isl.cz));
    { const pv = snap(P('tee', -36, 0)), land = snap(P('tee', -24, 0)); this.addScale(pv.clone().setY(pv.y + 0.35 + CH + DROP), X, { base: [1, 0], rope: 0, to: wC.clone().add(v3.set(0, 0, -2)) }); // the near pan at the edge, so the throw goes away from the post
      const ip = snap(wC.clone().add(v3.set(0, 0, 3))); this.addScale(ip.clone().setY(ip.y + 0.35 + CH + DROP), X.clone().negate(), { base: [1, 0], rope: 0, to: land });
      this.wTop = snap(wC.clone().add(v3.set(-2, 0, -5))); }
    // ----- north: a catapult up to a ledge, and the scale that carries you from the ledge to the lamp -----
    { const ledge = snap(P('tee', 0, -32)), lTop = ledge.y + 2 * DROP + 0.4; this.ledge = this.pillar(ledge, 3.4, lTop - ledge.y);
      const cp = snap(ledge.clone().add(v3.set(0, 0, 3.4 + 1.8 + LP))); this.addScale(cp.clone().setY(cp.y + 0.35 + CH + DROP), Z, { base: [1, 0], rope: 0, to: ledge.clone().setY(lTop).add(v3.set(-1, 0, -0.5)) });
      const panC = ledge.clone().add(v3.set(3.4 + 1.8, 0, 0)), pv = panC.clone().add(v3.set(0, 0, LP)); pv.y = lTop + CH + DROP; this.addScale(pv, Z.clone().negate(), { stone: [1, 0] }); // pan C by the ledge, pan D off to the south
      const lampP = snap(panC.clone().add(v3.set(1.6 + 0.3 + 2.4, 0, 0))); this.nTop = this.pillar(lampP, 2.4, lTop + 2 * DROP - lampP.y); }
    // ----- the heart blossom: a high column and the heaviest throw -----
    { const BP = snap(P('tee', -16, 24)), bTop = this.pillar(BP, 2.2, 12.5); const cp = snap(BP.clone().add(v3.set(2.2 + 4 + LP, 0, 0))); this.addScale(cp.clone().setY(cp.y + 0.35 + CH + DROP), X, { base: [1, 0], rope: 0, to: bTop.clone().add(v3.set(0.6, 0, 0)) });
      const Qs = G.quests; Qs.blossoms['tee-high'] = new Blossom('tee-high', 'tee', bTop.clone().setY(bTop.y + 1.3), s); Qs.summits.push(new Summit('tee-high', bTop, 1.6)); Qs.all = Object.values(Qs.blossoms); }
    // ----- the three brass lamps -----
    this.lamps = [this.eTop, this.wTop, this.nTop].map((p, i) => { const b = new Brazier('tee' + i, p, s); b.i = i; b.obj.userData.level = 'tee'; return b; });
    this.lampIx = new Map(this.lamps.map((b, i) => [b, i]));
    // ----- the heart, scatter, foes -----
    this.heart = new Heart(P('tee', 0, 0), s, 1); this.heart.mat.color.setHex(0xe8c060);
    const R = mulberry(2711), keep = [[30, 0], [-36, 0], [0, -32], [-16, 24], [0, 0], [0, 38], [-24, 0], [16, -12]];
    for (let i = 0; i < 26; i++) { const a = R() * 6.283, dd = 10 + R() * 32, lx = Math.cos(a) * dd, lz = Math.sin(a) * dd; if (keep.some(([x, z]) => Math.hypot(lx - x, lz - z) < 11)) continue;
      const p = snap(P('tee', lx, lz)), g = lv(new THREE.Group()); g.position.copy(p); g.rotation.y = R() * 6.283;
      if (R() < 0.6) { const h = new THREE.Mesh(new THREE.CylinderGeometry(0.9, 0.9, 1.3, 10), patchLit(new THREE.MeshLambertMaterial({ color: 0xd8b860, flatShading: true }))); h.rotation.z = Math.PI / 2; h.position.y = 0.9; g.add(h); colliders.push({ x: p.x, z: p.z, r: 0.9, top: p.y + 1.8 }); } // a hay bale
      else { for (let k = -1; k <= 1; k++) { const post = new THREE.Mesh(new THREE.BoxGeometry(0.16, 1.1, 0.16), this.woodM); post.position.set(k * 1.4, 0.55, 0); g.add(post); } const rail = new THREE.Mesh(new THREE.BoxGeometry(3, 0.12, 0.1), this.woodM); rail.position.y = 0.8; g.add(rail); } } // a fence
    this.mills = [[22, 26], [-30, -22], [34, -24]].map(([x, z], i) => { const p = snap(P('tee', x, z)), g = lv(new THREE.Group()); g.position.copy(p); const tw = new THREE.Mesh(new THREE.CylinderGeometry(0.9, 1.4, 6, 8), patchLit(new THREE.MeshLambertMaterial({ color: 0xe8dcc0, flatShading: true }))); tw.position.y = 3; g.add(tw);
      const roof = new THREE.Mesh(new THREE.ConeGeometry(1.2, 1.4, 8), this.woodM); roof.position.y = 6.7; g.add(roof); const hub = new THREE.Group(); hub.position.set(0, 5.6, 1.2); g.add(hub); for (let k = 0; k < 4; k++) { const b = new THREE.Mesh(new THREE.BoxGeometry(0.5, 3.6, 0.08), this.woodM); b.position.y = 1.8; const arm = new THREE.Group(); arm.rotation.z = k * Math.PI / 2; arm.add(b); hub.add(arm); }
      g.rotation.y = i * 2; colliders.push({ x: p.x, z: p.z, r: 1.4, top: p.y + 6 }); return hub; });
    const foes = [[16, 20, 0], [-22, 12, 0], [20, -16, 1], [-26, -14, 1], [10, -10, 0], [36, 14, 0]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('tee', x, z, 3), s, 'tee') : new Gloomling(P('tee', x, z), s, 'tee'); g.obj.userData.level = 'tee'; return g; });
    G.gloomlings.push(...foes);
  }
  get LIFT() { return 0.35 + CH + DROP; } // how far above a floor a scale's pivot sits, for one whose low pan rests on that floor
  pivotOver(p) { const q = p.clone(); q.y = groundAt(q.x, q.z, q.y + 6) + 0.35 + CH + DROP; return q; } // a scale whose low pan rests on the ground here
  panPosAt(sc, i) { return sc.pans[i].at.clone().setY(this.panTop(sc, i)); }
  pillar(p, r, h) { const G = this.G, m = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(r * 0.9, r * 1.15, h + 3, 9), this.rockM)); m.position.copy(p).setY(p.y + (h - 3) / 2); m.castShadow = true;
    G.platforms.push({ x: p.x, z: p.z, r, top: p.y + h, bottom: p.y - 3, solid: true }); colliders.push({ x: p.x, z: p.z, r, top: p.y + h, camOnly: true }); return p.clone().setY(p.y + h); }

  // ----- scales -----
  // A scale on a post: its beam pivots at `pivot` along `dir`; pan 0 hangs at pivot - dir * LP, pan 1 at pivot + dir * LP.
  // o.base: counterweights; o.stone / o.water: what the pans start with; o.rope: the pan a rope holds down (a catapult);
  // o.to: where a catapult throws you. The guardian and the folk add theirs the same way.
  addScale(pivot, dir, o = {}) {
    const G = this.G, side = new THREE.Vector3(-dir.z, 0, dir.x), gy = o.floorY ?? groundAt(pivot.x, pivot.z, pivot.y); // o.floorY: a post standing on a floor
    const sc = { pivot, dir, side, s: 0, base: o.base || [0, 0], water: o.water ? [...o.water] : [0, 0], stone: o.stone ? [...o.stone] : [0, 0], extra: [0, 0], rope: o.rope ?? -1, tied: o.rope !== undefined, tieT: 0, snapT: 0, ghostT: 0, to: o.to || null, pans: [], chains: [] };
    const post = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(0.3, 0.45, pivot.y - gy + 0.3, 8), this.woodM)); post.position.set(pivot.x, (pivot.y + gy) / 2, pivot.z); colliders.push({ x: pivot.x, z: pivot.z, r: 0.45, top: pivot.y });
    sc.beam = this.lv(new THREE.Group()); sc.beam.position.copy(pivot); const bm = new THREE.Mesh(new THREE.BoxGeometry(2 * L, 0.36, 0.36), this.woodM); sc.beam.add(bm);
    for (const e of [-1, 1]) { const cap = new THREE.Mesh(new THREE.SphereGeometry(0.32, 8, 6), this.brassM); cap.position.x = e * L; sc.beam.add(cap); } const hub = new THREE.Mesh(new THREE.CylinderGeometry(0.42, 0.42, 0.6, 10), this.brassM); hub.rotation.x = Math.PI / 2; sc.beam.add(hub);
    sc.yaw = Math.atan2(-dir.z, dir.x);
    for (const i of [0, 1]) { const at = pivot.clone().addScaledVector(dir, i ? LP : -LP), g = this.lv(new THREE.Group()); const bowl = new THREE.Mesh(new THREE.CylinderGeometry(1.65, 1.25, 0.45, 16), this.brassM); bowl.position.y = -0.22; g.add(bowl);
      const water = new THREE.Mesh(new THREE.CylinderGeometry(1.45, 1.45, 0.12, 16), this.waterM); water.position.y = 0.04; g.add(water);
      const stone = new THREE.Mesh(new THREE.DodecahedronGeometry(0.72), this.stoneM); stone.position.set(0.7, 0.6, 0.3); g.add(stone);
      const plat = { x: at.x, z: at.z, r: 1.5, top: at.y, bottom: at.y - 0.4, solid: true, vy: 0 }; G.platforms.push(plat);
      sc.pans.push({ at, g, water, stone, plat, label: this.label() });
      for (let k = 0; k < 3; k++) { const c = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(0.045, 0.045, 1, 4), this.ropeM)); sc.chains.push({ c, i, a: k * 2.094 + 0.5 }); } }
    if (sc.rope >= 0) { const p = sc.pans[sc.rope].at, stake = p.clone().addScaledVector(dir, sc.rope ? 1.6 : -1.6).addScaledVector(side, 1.2); if (o.floorY !== undefined) stake.y = o.floorY; else snap2(stake); sc.stake = stake;
      const st = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(0.12, 0.16, 0.9, 6), this.woodM)); st.position.copy(stake).setY(stake.y + 0.45); sc.ropeM = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(0.07, 0.07, 1, 5), this.ropeM)); }
    sc.s = this.target(sc); this.pose(sc, 0); this.scales.push(sc); return sc;
  }
  weight(sc, i) { const pl = this.G.player; return sc.base[i] + sc.water[i] * W_WATER + sc.stone[i] * W_STONE + sc.extra[i] + (pl.standingOn === sc.pans[i].plat ? W_YOU : 0); }
  target(sc) { if (sc.tied && sc.rope >= 0) return sc.rope === 0 ? 1 : -1; const d = this.weight(sc, 0) - this.weight(sc, 1); return d >= 0.5 ? 1 : d <= -0.5 ? -1 : 0; }
  panTop(sc, i, s = sc.s) { return sc.pivot.y - CH - (i ? -1 : 1) * L * Math.sin(s * THM); }
  pose(sc, dt) {
    const th = sc.s * THM; sc.beam.rotation.set(0, sc.yaw, th);
    for (const i of [0, 1]) { const pn = sc.pans[i], y = this.panTop(sc, i), old = pn.plat.top; pn.g.position.set(pn.at.x, y, pn.at.z); Object.assign(pn.plat, { top: y, bottom: y - 0.4, vy: dt > 0 ? (y - old) / dt : 0, solid: sc.ghostT <= 0 });
      pn.water.visible = sc.water[i] > 0; pn.water.scale.y = 1 + sc.water[i] * 1.6; pn.water.position.y = 0.04 + sc.water[i] * 0.08; pn.stone.visible = !!sc.stone[i]; }
    for (const ch of sc.chains) { const end = v3.copy(sc.pivot).addScaledVector(sc.dir, (ch.i ? 1 : -1) * L * Math.cos(th)); end.y = this.panTop(sc, ch.i) + CH;
      const pn = sc.pans[ch.i], rim = v3b.set(pn.g.position.x + Math.cos(ch.a) * 1.5, pn.g.position.y, pn.g.position.z + Math.sin(ch.a) * 1.5); orient(ch.c, end, rim); }
    const near = this.G.player.pos.distanceTo(sc.pivot) < 18; for (const i of [0, 1]) { const lb = sc.pans[i].label; lb.sp.visible = near; if (near) { lb.set(fmt(this.weight(sc, i))); lb.sp.position.copy(sc.pans[i].g.position).setY(sc.pans[i].g.position.y + 2.6); } }
    if (sc.ropeM) { sc.ropeM.visible = sc.tied; if (sc.tied) { const pn = sc.pans[sc.rope]; orient(sc.ropeM, v3.copy(pn.g.position).setY(pn.g.position.y - 0.4), v3b.copy(sc.stake).setY(sc.stake.y + 0.8)); } }
  }
  // the catapult lets go: the far pan drops, the near pan flies up, and whoever stands on it flies with it
  release(sc) {
    const G = this.G, pl = G.player, n = sc.rope, f = 1 - n, near = this.weight(sc, n), far = this.weight(sc, f), riding = pl.standingOn === sc.pans[n].plat; sc.tied = false; sc.tieT = 0;
    sfx('burn'); burst(sc.stake.clone().setY(sc.stake.y + 0.8), { n: 26, color: 0xff9a40, speed: 4, life: 0.6, size: 0.4, up: 2 });
    if (far - near < 0.5) { G.hintOnce('tee-light', 'The far pan is not heavier, so the catapult does not throw. Load it first.', 7); return; }
    sc.snapT = 0.5; sc.dumpT = 0.35; sfx('clang'); rumble(0.7, 0.6, 250); G.shake?.(0.35);
    if (riding) this.fling(sc, far - near);
    if (riding && far >= 5) this.fullThrow = G.time; // the feat: a stone and three splashes
  }
  fling(sc, diff) {
    const G = this.G, pl = G.player, gk = G.gravK || 1, vy = this.throwV(diff), apex = vy * vy / (2 * 31 * gk), p = pl.pos; sc.ghostT = 0.6;
    pl.grounded = false; pl.standingOn = null; pl.launched = true; pl.gliding = false; pl.vel.set(0, vy, 0);
    if (sc.to && p.y + apex >= sc.to.y + 0.8) { const t1 = vy / (31 * gk), t2 = Math.sqrt(2 * (p.y + apex - sc.to.y) / (44 * gk)), T = t1 + t2, dx = sc.to.x - p.x, dz = sc.to.z - p.z;
      pl.vel.x = dx / T; pl.vel.z = dz / T; pl.cannonT = T + 0.4; pl.yaw = Math.atan2(dx, dz); }
    else { pl.cannonT = 2 * vy / (31 * gk); if (sc.to) G.hintOnce('tee-short', 'Not heavy enough to reach! The heavier the far pan, the harder the throw.', 8); }
    burst(p.clone().setY(p.y + 0.4), { n: 30, color: 0xf0d890, speed: 7, life: 0.6, size: 0.45, flat: true });
  }
  // a weight read-out over a pan, drawn on a canvas and redrawn only when it changes
  label() { const cv = document.createElement('canvas'); cv.width = 128; cv.height = 64; const ctx = cv.getContext('2d'), tex = new THREE.CanvasTexture(cv);
    const sp = this.lv(new THREE.Sprite(new THREE.SpriteMaterial({ map: tex, transparent: true, depthTest: false }))); sp.scale.set(1.6, 0.8, 1); sp.renderOrder = 5; sp.visible = false; let cur = null;
    return { sp, set: (t) => { if (t === cur) return; cur = t; ctx.clearRect(0, 0, 128, 64); ctx.fillStyle = 'rgba(20,16,10,0.72)'; ctx.beginPath(); ctx.roundRect(14, 6, 100, 52, 14); ctx.fill();
      ctx.fillStyle = '#f6e6b8'; ctx.font = '600 40px Marcellus, Georgia, serif'; ctx.textAlign = 'center'; ctx.textBaseline = 'middle'; ctx.fillText(t, 64, 34); tex.needsUpdate = true; } }; }
  throwV(diff) { return 14 + 6 * Math.min(diff, 3); }
  lights() { return this.lamps; }
  restore() { const S = this.G.state.tee; this.lamps.forEach((l, i) => { if (S.lamps[i]) l.light(this.G, true); }); this.heart.setProgress(S.lamps.filter(Boolean).length); }
  lit(l) { const G = this.G, S = G.state.tee, i = this.lampIx.get(l); if (S.lamps[i]) return; S.lamps[i] = 1; const n = S.lamps.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(0.8, 0.7, 300);
    if (n < 3) { G.ui.banner('a brass lamp shines', `${n} of 3`, 'Its light finds the heart'); G.ui.objective(`Light the three brass lamps of Teeterfall &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three shine', 'The Scale Heart stirs', 'Go to the heart'); G.ui.objective('Wake the Scale Heart', 14); } G.save(); }
  aimAt(sc, i) { return sc.pans[i].g.position.clone().setY(sc.pans[i].g.position.y + 0.6); }
  // ----- hooks -----
  fireAt(pos, r) { const G = this.G; if (G.level !== 'tee') return false; let hit = false;
    for (const sc of this.scales) { for (const i of [0, 1]) { const q = sc.pans[i].g.position; if (sc.water[i] > 0 && Math.hypot(q.x - pos.x, q.z - pos.z) < r + 1.6 && Math.abs(q.y - pos.y) < 2.5 + r) { sc.water[i] = 0; sfx('burn'); burst(q.clone().setY(q.y + 0.5), { n: 30, color: 0xe8f0f8, speed: 4, life: 0.9, size: 0.6, up: 3 }); G.hintOnce('tee-boil', 'Fire boils the water out of a pan.', 6); hit = true; } }
      if (sc.tied && sc.ropeM) { const m = v3.copy(sc.pans[sc.rope].g.position).add(sc.stake).multiplyScalar(0.5); if (m.distanceTo(pos) < r + 1.6) { this.release(sc); hit = true; } } }
    for (const l of this.lamps) if (!l.lit && l.top.distanceTo(pos) < r + 1.6) { l.light(G, true); l.grow = 0; sfx('brazier'); burst(l.top, { n: 50, color: 0xffb060, speed: 8, life: 1.2, size: 0.5, up: 3 }); this.lit(l); hit = true; }
    return hit; }
  waterAt(pos, r) { const G = this.G; if (G.level !== 'tee') return false; let hit = false;
    for (const sc of this.scales) for (const i of [0, 1]) { const q = sc.pans[i].g.position; if (Math.hypot(q.x - pos.x, q.z - pos.z) < r + 1.6 && Math.abs(q.y - pos.y) < 3) { if (sc.water[i] < 3) { sc.water[i]++; sfx('splash'); } burst(q.clone().setY(q.y + 0.4), { n: 20, color: 0x8ad0ff, speed: 4, life: 0.5, size: 0.4 }); G.hintOnce('tee-water', 'A splash of water weighs one; a pan holds three. You weigh one and a half, a stone two.', 8); hit = true; } }
    return hit; }
  terraAt(t) { const G = this.G; if (G.level !== 'tee') return false;
    for (const sc of this.scales) for (const i of [0, 1]) if (!sc.stone[i] && this.aimAt(sc, i).distanceTo(t) < 0.4) { sc.stone[i] = 1; sfx('terra'); const q = sc.pans[i].g.position; burst(q.clone().setY(q.y + 1), { n: 24, color: 0xb6e36a, speed: 4, life: 0.5, size: 0.4 }); G.hintOnce('tee-stone', 'Terra drops a stone into a pan: it weighs two. A gust knocks it out again.', 8); return true; }
    return false; }
  gust(pl, f) { const G = this.G; if (G.level !== 'tee') return;
    for (const sc of this.scales) for (const i of [0, 1]) { if (!sc.stone[i]) continue; const q = sc.pans[i].g.position, dx = q.x - pl.pos.x, dz = q.z - pl.pos.z, d = Math.hypot(dx, dz);
      if (pl.standingOn === sc.pans[i].plat || (d < 14 && Math.abs(q.y - pl.pos.y) < 9 && (dx * f.x + dz * f.z) / Math.max(d, 0.01) > 0.5)) { sc.stone[i] = 0; sfx('terra'); burst(q.clone().setY(q.y + 0.8), { n: 26, color: 0xa09a88, speed: 6, life: 0.6, size: 0.45 }); } } }
  targets(consider, wantFire, wantWater) { const G = this.G; if (G.level !== 'tee') return;
    // standing on a pan, you most likely mean the other pan of the same scale
    const on = G.player.standingOn, mine = (sc) => sc.pans.some((pn) => pn.plat === on) ? 0.45 : 0;
    if (G.spells.kind === 'terra') for (const sc of this.scales) for (const i of [0, 1]) if (!sc.stone[i] && on !== sc.pans[i].plat) consider(this.aimAt(sc, i), 0.6 + mine(sc));
    if (wantWater) for (const sc of this.scales) for (const i of [0, 1]) if (sc.water[i] < 3 && on !== sc.pans[i].plat) consider(this.aimAt(sc, i), 0.3 + mine(sc));
    if (wantFire) { for (const l of this.lamps) if (!l.lit) consider(l.top, 0.2); for (const sc of this.scales) if (sc.tied && sc.ropeM) consider(v3.copy(sc.pans[sc.rope].g.position).add(sc.stake).multiplyScalar(0.5).clone(), 0.3); } }
  solidHit(pos) { if (this.G.level !== 'tee') return false; for (const sc of this.scales) for (const pn of sc.pans) { const q = pn.g.position; if (Math.hypot(q.x - pos.x, q.z - pos.z) < 1.7 && pos.y > q.y - 0.6 && pos.y < q.y + 1) return true; } return false; } // a splash lands in a pan
  interact() { return null; }
  update(dt) {
    const G = this.G; this.t += dt; this.heart.update(dt, G); for (const l of this.lamps) l.update?.(dt, G); for (const h of this.mills) h.rotation.z += dt * 0.6;
    
    for (const sc of this.scales) {
      sc.ghostT -= dt; if (sc.dumpT > 0 && (sc.dumpT -= dt) <= 0) { const f = 1 - sc.rope, q = sc.pans[f].g.position; if (sc.water[f] || sc.stone[f]) { sc.water[f] = 0; sc.stone[f] = 0; burst(q.clone().setY(q.y + 0.5), { n: 30, color: 0x8ad0ff, speed: 6, life: 0.6, size: 0.45 }); } }
      const tgt = this.target(sc), rate = sc.snapT > 0 ? SNAP : SWING; sc.snapT -= dt; const was = sc.s; sc.s += Math.sign(tgt - sc.s) * Math.min(Math.abs(tgt - sc.s), rate * dt);
      if (was !== sc.s && sc.s === tgt && tgt !== 0) { sfx(sc.snapT > -0.1 ? 'clang' : 'step'); }
      if (!sc.tied && sc.rope >= 0) { const down = sc.rope === 0 ? 1 : -1; if (Math.abs(sc.s - down) < 0.02 && G.player.standingOn !== sc.pans[1 - sc.rope].plat) { if ((sc.tieT += dt) > 0.8) { sc.tied = true; burst(sc.stake.clone().setY(sc.stake.y + 0.8), { n: 12, color: 0xf0e0b0, speed: 2, life: 0.4, size: 0.3 }); } } else sc.tieT = 0; }
      if (G.level === 'tee') this.pose(sc, dt);
    }
    if (G.level !== 'tee') return;
    if (Math.random() < dt * 4) { const a = Math.random() * 6.283, d = Math.random() * 30, p = G.player.pos; spawn(v3.set(p.x + Math.cos(a) * d, p.y + Math.random() * 4, p.z + Math.sin(a) * d), { x: 0.4, y: 0.2, z: 0.1 }, { color: 0xffe8a0, life: 2.5, size: 0.14 }); }
  }
}
function orient(m, a, b) { const d = v3c.copy(b).sub(a), len = d.length(); m.position.copy(a).addScaledVector(d, 0.5); m.scale.set(1, Math.max(0.01, len), 1); if (len > 1e-4) m.quaternion.setFromUnitVectors(UP, d.multiplyScalar(1 / len)); }
function snap2(p) { p.y = groundAt(p.x, p.z, p.y + 6); return p; }
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }

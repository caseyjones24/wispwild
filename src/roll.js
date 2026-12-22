// Tumbledown, the fifteenth world: a round hill of grey rock and heather under a wide sky. Its rule: boulders roll.
//   A boulder rolls down any slope and keeps going on the flat for a long way. A gust shoves it (from up to 12 away, in
//   front of you, or the one you stand on), a Terra pillar stops it like a wall, a splash of water makes a patch of mud
//   that stops it dead (12 s), and fire burns the wooden chocks that hold boulders on the slopes and the plank gates in
//   their way. A boulder that drops into a rope net over a gap stays there, flush with the edge, and you can walk on it;
//   one that falls off the island comes back to its cradle. A fast boulder hurts you and bowls gloomlings over.
//   A boulder that strikes a gong fast enough rings it; the three gongs ready the Roll Heart (`heart22`).
//   East: a chocked boulder on the hill above a plank gate; burn both and it rolls down into the gong.
//   West: rope nets across the gap to the islet `rollW`; gust boulders in to make a path, then one across into the gong.
//   North: a chocked boulder above the north flats runs off the edge unless mud or a pillar stops it; then gust it
//   east into the gong (a gust blows a boulder free of the mud it sits in).
//   South: a stone hut with a cracked door; a boulder gusted off the summit breaks it, and the heart blossom is inside.
// State key `roll` ({ gongs: [..], nets: [..] }).
import * as THREE from 'three';
import { P, groundAt, rampAt, colliders, ISLANDS } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Brazier, Gloomling, Gloomwing } from './entities.js';
import { Blossom } from './quests.js';

export const BR = 1.5; // a boulder's radius
const GRAV = 30, SLOPE = 16, FRIC = 0.6, DRAG = 0.08, STATIC = 1.6, MUD = 16, PUSH = 10, VMAX = 18, RING = 2, HURT = 5, MUD_T = 12;
const v3 = new THREE.Vector3(), AX = new THREE.Vector3(), Q = new THREE.Quaternion();

export class Roll {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.roll = st.roll || {}; const S = st.roll; S.gongs = S.gongs || [0, 0, 0]; S.nets = S.nets || [];
    this.t = 0; this.boulders = []; this.muds = []; this.gates = []; this.nets = []; this.gongs = []; this.chain = 0; this.decks = []; this.xg = []; // decks: flat discs a dungeon adds for boulders to roll on; xg: a dungeon's own gongs
    const lv = this.lv = (o) => { o.userData.level = 'roll'; s.add(o); return o; };
    this.rockM = patchLit(new THREE.MeshLambertMaterial({ color: 0x8e887a, flatShading: true })); this.darkM = patchLit(new THREE.MeshLambertMaterial({ color: 0x5a564c, flatShading: true }));
    this.woodM = patchLit(new THREE.MeshLambertMaterial({ color: 0x7a5636, flatShading: true })); this.bronzeM = patchLit(new THREE.MeshLambertMaterial({ color: 0xc08a4a, flatShading: true }));
    this.ropeM = patchLit(new THREE.MeshLambertMaterial({ color: 0xb8a070 })); this.mudM = new THREE.MeshLambertMaterial({ color: 0x4a3626, transparent: true, opacity: 0.85, depthWrite: false, polygonOffset: true, polygonOffsetFactor: -2 });
    this.bGeo = new THREE.DodecahedronGeometry(BR, 1); this.mudG = new THREE.CircleGeometry(2.8, 18); this.mudG.rotateX(-Math.PI / 2);
    const snap = this.snap = (p) => { p.y = groundAt(p.x, p.z, p.y + 8); return p; };
    this.y0 = snap(P('roll', 0, 40)).y;
    // ----- the gongs: a bronze disc in a wooden frame, a lamp on top -----
    const gong = (p, face) => { const G1 = this.makeGong(p, face, 'roll' + this.gongs.length); G1.i = this.gongs.length; this.gongs.push(G1); return G1; };
    // ----- east: a chocked boulder on the hill, a plank gate at the foot, the gong beyond -----
    gong(snap(P('roll', 34, 0)), new THREE.Vector3(-1, 0, 0)); this.gate(snap(P('roll', 19, 0)), new THREE.Vector3(1, 0, 0));
    this.east = this.addBoulder(snap(P('roll', 8, 0)), { chock: new THREE.Vector3(1, 0, 0) });
    // ----- west: the gap, its rope nets, the islet and its gong -----
    { const isl = ISLANDS.find((i) => i.id === 'rollW'), wC = snap(new THREE.Vector3(isl.cx, isl.cy + 4, isl.cz)), z = P('roll', 0, 0).z;
      let ex = P('roll', -30, 0).x, ey = snap(P('roll', -30, 0)).y; for (let k = 0; k < 200; k++) { const y = groundAt(ex - 0.5, z, ey + 2); if (y < ey - 2.5) break; ex -= 0.5; ey = y; } // the main isle's real edge
      let ix = wC.x; for (let k = 0; k < 100; k++) { const y = groundAt(ix + 0.5, z, wC.y + 2); if (y < wC.y - 2.5) break; ix += 0.5; } // the islet's
      const gap = ex - ix, n = Math.max(2, Math.ceil((gap - 1.2) / 3.6)), step = (gap - 1.2) / n; this.wEdge = new THREE.Vector3(ex, ey, z);
      for (let k = 0; k < n; k++) this.addNet(new THREE.Vector3(ex - 0.6 - step * (k + 0.5), ey + 0.1, z), step);
      gong(snap(wC.clone().add(v3.set(-3, 0, 0))), new THREE.Vector3(1, 0, 0)); this.wIslet = wC;
      this.west = [0, 1, 2, 3].slice(0, n + 1).map((k) => this.addBoulder(snap(P('roll', -38 + k * 3.5, 0)))); } // in a row that points at the gap: bowl the back one and the front one goes
    // ----- north: a chocked boulder above the north flats; the gong away east along them -----
    gong(snap(P('roll', 14, -30)), new THREE.Vector3(-1, 0, 0)); this.north = this.addBoulder(snap(P('roll', 0, -8)), { chock: new THREE.Vector3(0, 0, -1) });
    // ----- south: the hut with the cracked door, and the summit boulder that breaks it -----
    { const H = this.hutAt = snap(P('roll', 0, 29)), g = lv(new THREE.Group()); g.position.copy(H); const wall = new THREE.Mesh(new THREE.CylinderGeometry(2.7, 2.9, 3.6, 12, 1, true), this.rockM); wall.position.y = 1.8; wall.material.side = THREE.DoubleSide; g.add(wall);
      const roof = new THREE.Mesh(new THREE.ConeGeometry(3.3, 2.2, 12), this.darkM); roof.position.y = 4.7; g.add(roof);
      for (let k = 0; k < 12; k++) { const a = k / 12 * 6.283 + Math.PI / 12; if (Math.abs(Math.atan2(Math.sin(a + Math.PI / 2), Math.cos(a + Math.PI / 2))) < 0.5) continue; colliders.push({ x: H.x + Math.cos(a) * 2.8, z: H.z + Math.sin(a) * 2.8, r: 0.75, top: H.y + 3.7 }); }
      G.platforms.push({ x: H.x, z: H.z, r: 3.1, top: H.y + 3.8, bottom: H.y + 3.3, solid: true });
      const door = new THREE.Mesh(new THREE.BoxGeometry(2.4, 3.2, 0.5), this.darkM); door.position.set(0, 1.6, -2.75); g.add(door); const crack = new THREE.Mesh(new THREE.BoxGeometry(0.12, 2.6, 0.55), new THREE.MeshBasicMaterial({ color: 0x1a1612 })); crack.position.set(0.2, 1.6, -2.76); crack.rotation.z = 0.4; g.add(crack);
      this.door = { pos: H.clone().add(v3.set(0, 0, -2.75)), m: door, crack, col: { x: H.x, z: H.z - 2.75, r: 1.3, top: H.y + 3.4 }, broken: false }; colliders.push(this.door.col);
      const Qs = G.quests; Qs.blossoms['roll-hut'] = new Blossom('roll-hut', 'roll', H.clone().setY(H.y + 1), s); Qs.all = Object.values(Qs.blossoms);
      this.summit = this.addBoulder(snap(P('roll', 0, 2.6))); }
    this.lamps = this.gongs.map((g) => g.lamp);
    // ----- the heart, scatter, foes -----
    this.heart = new Heart(P('roll', 0, -2), s, 1); this.heart.mat.color.setHex(0xd8a070);
    const R = mulberry(2833), keep = [[34, 0], [19, 0], [8, 0], [-30, 0], [-36, 0], [-40, 0], [14, -30], [0, -8], [0, -30], [0, 29], [0, 2], [0, 38], [-22, 28], [24, 26], [16, 34], [20, 26], [25, 21], [30, 16], [32, 14]];
    const heath = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a5a8a, flatShading: true }));
    for (let i = 0; i < 40; i++) { const a = R() * 6.283, dd = 10 + R() * 32, lx = Math.cos(a) * dd, lz = Math.sin(a) * dd; if (keep.some(([x, z]) => Math.hypot(lx - x, lz - z) < 9) || Math.abs(lz) < 5 || Math.abs(lx) < 5 || (lz < -24 && lx > -6 && lx < 30)) continue;
      const p = snap(P('roll', lx, lz)), g = lv(new THREE.Group()); g.position.copy(p); g.rotation.y = R() * 6.283;
      if (R() < 0.55) { const h = 1.2 + R() * 2.2, m = new THREE.Mesh(new THREE.DodecahedronGeometry(1, 0), R() < 0.5 ? this.rockM : this.darkM); m.scale.set(1 + R() * 0.6, h, 1 + R() * 0.6); m.position.y = h * 0.4; g.add(m); colliders.push({ x: p.x, z: p.z, r: 1.1, top: p.y + h * 1.2 }); } // a standing stone
      else for (let k = 0; k < 4; k++) { const b = new THREE.Mesh(new THREE.IcosahedronGeometry(0.45 + R() * 0.25, 0), heath); b.position.set((R() - 0.5) * 2, 0.25, (R() - 0.5) * 2); b.scale.y = 0.6; g.add(b); } } // heather
    const foes = [[18, 18, 0], [-20, 14, 0], [18, -18, 1], [-24, -16, 1], [-12, 20, 0], [30, 14, 0]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('roll', x, z, 3), s, 'roll') : new Gloomling(P('roll', x, z), s, 'roll'); g.obj.userData.level = 'roll'; return g; });
    G.gloomlings.push(...foes);
  }
  // ----- parts -----
  // a boulder resting in its cradle; o.chock: the downhill direction, where a wooden chock holds it
  addBoulder(p, o = {}) { const G = this.G, m = this.lv(new THREE.Mesh(this.bGeo, this.rockM)); m.castShadow = true; m.rotation.set(Math.random() * 3, Math.random() * 3, 0);
    const b = { i: this.boulders.length, cradle: p.clone(), pos: p.clone().setY(p.y + BR), vel: new THREE.Vector3(), m, state: 'rest', gone: 0, air: false, lastSp: 0, chockDir: o.chock || null, chock: null, lane: o.lane || null };
    b.plat = { x: p.x, z: p.z, r: 1.15, top: b.pos.y + BR * 0.8, bottom: b.pos.y + 0.1, solid: true, vx: 0, vz: 0, vy: 0 }; G.platforms.push(b.plat);
    if (o.chock) { const c = this.lv(new THREE.Mesh(new THREE.BoxGeometry(1.6, 0.8, 0.9), this.woodM)); const cp = p.clone().addScaledVector(o.chock, BR + 0.35); cp.y = this.floor(cp.x, cp.z, p.y + 2) + 0.35; c.position.copy(cp); c.rotation.y = Math.atan2(o.chock.x, o.chock.z); c.rotation.x = -0.35;
      b.chock = { m: c, pos: cp, burnt: false }; b.state = 'held'; }
    m.position.copy(b.pos); this.boulders.push(b); return b; }
  // a plank gate across a boulder's way; fire burns it
  gate(p, dir) { const side = new THREE.Vector3(-dir.z, 0, dir.x), g = this.lv(new THREE.Group()); g.position.copy(p); g.rotation.y = Math.atan2(dir.x, dir.z);
    for (let k = 0; k < 6; k++) { const pl = new THREE.Mesh(new THREE.BoxGeometry(0.75, 2.6, 0.3), this.woodM); pl.position.set(-2.1 + k * 0.84, 1.3, 0); pl.rotation.z = (k % 2 ? 0.04 : -0.03); g.add(pl); }
    for (const y of [0.7, 2]) { const r = new THREE.Mesh(new THREE.BoxGeometry(5.2, 0.25, 0.35), this.woodM); r.position.set(0, y, 0.12); g.add(r); }
    const cols = [-1.7, 0, 1.7].map((o) => { const c = { x: p.x + side.x * o, z: p.z + side.z * o, r: 0.9, top: p.y + 2.6, gate: true }; colliders.push(c); return c; });
    const gt = { pos: p, g, cols, burnt: false, top: p.clone().setY(p.y + 1.4) }; this.gates.push(gt); return gt; }
  // a rope net over a gap; a boulder that drops in stays, flush with the edge
  addNet(p, w) { const G = this.G, g = this.lv(new THREE.Group()); g.position.copy(p); const ring = new THREE.Mesh(new THREE.TorusGeometry(1.5, 0.09, 5, 20), this.ropeM); ring.rotation.x = Math.PI / 2; ring.position.y = -BR - 0.1; g.add(ring);
    for (let k = 0; k < 4; k++) { const a = k * Math.PI / 2 + Math.PI / 4, l = new THREE.Mesh(new THREE.CylinderGeometry(0.05, 0.05, BR + 0.3, 4), this.ropeM); l.position.set(Math.cos(a) * 1.2, -BR / 2, Math.sin(a) * 1.2); l.rotation.z = Math.cos(a) * 0.4; l.rotation.x = -Math.sin(a) * 0.4; g.add(l); }
    for (const e of [-1, 1]) { const rope = new THREE.Mesh(new THREE.CylinderGeometry(0.06, 0.06, w + 0.4, 4), this.ropeM); rope.rotation.z = Math.PI / 2; rope.position.set(0, -0.05, e * 1.6); g.add(rope); }
    const n = { i: this.nets.length, pos: p, top: p.y, g, b: null, plat: { x: p.x, z: p.z, r: 1.9, top: p.y, bottom: p.y - 0.4, solid: false } }; G.platforms.push(n.plat); this.nets.push(n); return n; }
  // a gong frame with its lamp; the world's three are in `gongs`, a dungeon's own go in `xg` with an onRing
  makeGong(p, face, id) { const s = this.G.scene, lv = this.lv, g = lv(new THREE.Group()); g.position.copy(p); g.rotation.y = Math.atan2(face.x, face.z); const side = new THREE.Vector3(face.z, 0, -face.x);
      for (const e of [-1, 1]) { const post = new THREE.Mesh(new THREE.BoxGeometry(0.35, 4.4, 0.35), this.woodM); post.position.set(e * 1.9, 2.2, 0); g.add(post); }
      const bar = new THREE.Mesh(new THREE.BoxGeometry(4.3, 0.35, 0.4), this.woodM); bar.position.y = 4.3; g.add(bar);
      const disc = new THREE.Mesh(new THREE.CylinderGeometry(1.5, 1.5, 0.18, 24), this.bronzeM); disc.rotation.x = Math.PI / 2; disc.position.y = 2.4; g.add(disc);
      const boss = new THREE.Mesh(new THREE.SphereGeometry(0.4, 10, 8), this.bronzeM); boss.position.set(0, 2.4, 0.12); g.add(boss);
      const col = { x: p.x, z: p.z, r: 1.3, top: p.y + 4.4 }; colliders.push(col);
      const lamp = new Brazier(id, p.clone().setY(p.y + 4.5), s); lamp.obj.userData.level = 'roll';
      return { i: -1, pos: p, face: face.clone(), side, g, disc, col, lamp, swing: 0, rung: false }; }
  lights() { return this.lamps; }
  restore() { const G = this.G, S = G.state.roll; this.gongs.forEach((g, i) => { if (S.gongs[i]) { g.rung = true; g.lamp.light(G, true); } }); this.heart.setProgress(S.gongs.filter(Boolean).length);
    let k = 0; for (const n of this.nets) if (S.nets[n.i]) { const b = this.west[k++]; if (b) this.catchIn(b, n, true); } }
  // the ground under a boulder: the islands, and nets that hold a boulder
  floor(x, z, y) { let f = Math.max(groundAt(x, z, y + 1), rampAt(x, z, y + 0.3)); for (const n of this.nets) if (n.b && Math.hypot(x - n.pos.x, z - n.pos.z) < 2.5 && n.top > f) f = n.top;
    for (const d of this.decks) if ((x - d.x) ** 2 + (z - d.z) ** 2 < d.r * d.r && d.top <= y + 1 && d.top > f) f = d.top; return f; }
  release(b) { if (b.state !== 'held') return; b.state = 'rest'; if (b.chock) { b.chock.burnt = true; b.chock.m.visible = false; burst(b.chock.pos, { n: 30, color: 0xff9a40, speed: 5, life: 0.7, size: 0.45, up: 2 }); } sfx('burn'); this.G.hintOnce('roll-chock', 'The chock burns away, and the boulder starts to roll.', 6); }
  catchIn(b, n, quiet) { const S = this.G.state.roll; n.b = b; b.state = 'net'; b.vel.set(0, 0, 0); b.pos.set(n.pos.x, n.top - BR + 0.15, n.pos.z); n.plat.solid = true; n.plat.top = n.top; b.plat.solid = false; S.nets[n.i] = 1; b.m.position.copy(b.pos);
    if (quiet) return; sfx('thud'); rumble(0.6, 0.5, 200); this.G.shake(0.3); burst(b.pos.clone().setY(n.top), { n: 30, color: 0xb8a070, speed: 5, life: 0.6, size: 0.45, up: 2 });
    this.G.hintOnce('roll-net', 'The net holds it, flush with the edge: a stepping stone. Boulders roll over it too.', 7); this.G.save(); }
  respawn(b) { b.state = b.chock ? 'held' : 'rest'; b.pos.copy(b.cradle).setY(b.cradle.y + BR); b.vel.set(0, 0, 0); b.m.visible = true; b.m.scale.setScalar(0.2); b.plat.solid = true; if (b.chock) { b.chock.burnt = false; b.chock.m.visible = true; }
    burst(b.pos, { n: 24, color: 0xc8c0b0, speed: 4, life: 0.6, size: 0.5, up: 2 }); sfx('pop'); }
  ring(gg, b) { const G = this.G, S = G.state.roll; gg.swing = 1; sfx('gong'); rumble(0.9, 0.7, 300); G.shake(0.5); burst(gg.disc.getWorldPosition(v3).clone(), { n: 60, color: 0xffd090, speed: 9, life: 1, size: 0.5, up: 2 });
    if (gg.onRing) { if (!gg.rung) { gg.rung = true; gg.lamp.light(G, true); gg.onRing(b); } return; } // a dungeon's gong
    if (G.player.standingOn === b.plat) this.rodeIn = G.time; // the feat: ride one in
    if (gg.rung) return; gg.rung = true; S.gongs[gg.i] = 1; gg.lamp.light(G, true); const n = S.gongs.filter(Boolean).length; this.heart.setProgress(n); sfx('heart');
    if (n < 3) { G.ui.banner('a gong rings out', `${n} of 3`, 'Its light finds the heart'); G.ui.objective(`Ring the three gongs of Tumbledown &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three ring', 'The Roll Heart stirs', 'Go to the heart'); G.ui.objective('Wake the Roll Heart', 14); } G.save(); }
  breakDoor() { const D = this.door, G = this.G; if (D.broken) return; D.broken = true; D.m.visible = D.crack.visible = false; const k = colliders.indexOf(D.col); if (k >= 0) colliders.splice(k, 1);
    burst(D.pos.clone().setY(D.pos.y + 1.6), { n: 70, color: 0x8e887a, speed: 9, life: 1, size: 0.6, up: 3 }); sfx('thunder'); rumble(1, 0.8, 400); G.shake(0.7); G.quests.solve?.('roll-hut', false); G.ui.hint('The door bursts. Something grows inside.', 5); }
  mud(x, z, yRef = 1e9) { const G = this.G, y = this.floor(x, z, yRef); if (y === -Infinity) return; if (this.muds.length >= 4) { const o = this.muds.shift(); G.scene.remove(o.m); }
    const m = this.lv(new THREE.Mesh(this.mudG, this.mudM)); m.position.set(x, y + 0.06, z); this.muds.push({ x, y, z, r: 2.8, t: MUD_T, m }); G.hintOnce('roll-mud', 'Water makes mud here. A boulder that rolls into it stops dead.', 6); }
  inMud(p) { return this.muds.some((u) => u.t > 0.5 && Math.abs(p.y - u.y) < 3.2 && Math.hypot(p.x - u.x, p.z - u.z) < u.r); }
  // ----- hooks -----
  fireAt(pos, r) { const G = this.G; if (G.level !== 'roll') return false; let hit = false;
    for (const b of this.boulders) if (b.state === 'held' && b.chock && !b.chock.burnt && b.chock.pos.distanceTo(pos) < r + 1.3) { this.release(b); hit = true; }
    for (const gt of this.gates) if (!gt.burnt && gt.top.distanceTo(pos) < r + 2.6) { gt.burnt = true; gt.g.visible = false; for (const c of gt.cols) { const k = colliders.indexOf(c); if (k >= 0) colliders.splice(k, 1); } sfx('burn'); burst(gt.top, { n: 60, color: 0xff9a40, speed: 7, life: 1, size: 0.5, up: 3 }); hit = true; }
    for (const u of this.muds) if (Math.hypot(pos.x - u.x, pos.z - u.z) < u.r + r && Math.abs(pos.y - u.m.position.y) < 2) u.t = Math.min(u.t, 0.6); // fire dries mud
    return hit; }
  waterAt(pos, r) { const G = this.G; if (G.level !== 'roll') return false; const gy = this.floor(pos.x, pos.z, pos.y + 1); if (pos.y - gy < 3.4) this.mud(pos.x, pos.z, pos.y + 1); return false; }
  gust(pl, f) { const G = this.G; if (G.level !== 'roll') return; let best = null, bd = 1e9;
    for (const b of this.boulders) { if (b.state === 'net' || b.state === 'gone') continue; const riding = pl.standingOn === b.plat, dx = b.pos.x - pl.pos.x, dz = b.pos.z - pl.pos.z, d = riding ? -1 : Math.hypot(dx, dz);
      if (!riding && !(d < 12 && Math.abs(b.pos.y - pl.pos.y) < 5 && (dx * f.x + dz * f.z) / Math.max(d, 0.01) > 0.55)) continue; if (d < bd) { bd = d; best = b; } } // only the nearest one: you bowl one at a time
    const b = best; if (!b) return; if (b.state === 'held') { G.hintOnce('roll-held', 'A wooden chock holds this one. Burn it.', 6); return; }
    const riding = bd < 0, dx = b.pos.x - pl.pos.x, dz = b.pos.z - pl.pos.z, d = Math.max(Math.hypot(dx, dz), 0.01);
    for (let i = this.muds.length - 1; i >= 0; i--) { const u = this.muds[i]; if (Math.hypot(b.pos.x - u.x, b.pos.z - u.z) < u.r + 0.5) u.t = Math.min(u.t, 0.4); } // the gust blows it free of the mud
    const ux = riding ? f.x : f.x * 0.45 + dx / d * 0.55, uz = riding ? f.z : f.z * 0.45 + dz / d * 0.55, ul = Math.hypot(ux, uz) || 1; // away from you, the way you face
    b.state = 'rest'; b.vel.x = ux / ul * PUSH; b.vel.z = uz / ul * PUSH; sfx('thud'); burst(b.pos, { n: 14, color: 0xd8e8f0, speed: 4, life: 0.4, size: 0.4 }); }
  terraTarget(b) { const sp = Math.hypot(b.vel.x, b.vel.z); return b.pos.clone().addScaledVector(v3.set(b.vel.x / sp, 0, b.vel.z / sp), Math.min(6, 2.5 + sp * 0.3)).setY(b.pos.y - BR); }
  targets(consider, wantFire, wantWater) { const G = this.G; if (G.level !== 'roll') return;
    const rolling = this.boulders.filter((b) => b.state === 'rest' && Math.hypot(b.vel.x, b.vel.z) > 2.5 && !b.air);
    if (G.spells.kind === 'terra') for (const b of rolling) consider(this.terraTarget(b), 0.45);
    if (wantWater) for (const b of rolling) consider(b.pos.clone().addScaledVector(b.vel, 0.3), 0.35);
    if (wantFire) { for (const b of this.boulders) if (b.state === 'held' && b.chock && !b.chock.burnt) consider(b.chock.pos, 0.3); for (const gt of this.gates) if (!gt.burnt) consider(gt.top, 0.25); } }
  solidHit(pos) { if (this.G.level !== 'roll') return false; return this.boulders.some((b) => b.state !== 'gone' && b.pos.distanceTo(pos) < BR + 0.3); }
  interact() { return null; }
  // ----- physics -----
  step(b, dt) {
    const G = this.G, p = b.pos, v = b.vel;
    if (b.state === 'gone') { if ((b.gone -= dt) <= 0) this.respawn(b); return; }
    if (b.m.scale.x < 1) b.m.scale.setScalar(Math.min(1, b.m.scale.x + dt * 3));
    if (b.state === 'held' || b.state === 'net') { b.plat.vx = b.plat.vz = b.plat.vy = 0; return; }
    const ox = p.x, oz = p.z, oy = p.y; let fl = this.floor(p.x, p.z, p.y);
    if (p.y - BR > fl + 0.08 || v.y > 0.01) { v.y -= GRAV * dt; b.air = true; }
    else { b.air = false; v.y = 0; p.y = fl + BR; const e = 0.7, sl = (x, z) => { const y = this.floor(x, z, p.y); return y === -Infinity ? fl - 1.2 : y; };
      let gx = (sl(p.x + e, p.z) - sl(p.x - e, p.z)) / (2 * e), gz = (sl(p.x, p.z + e) - sl(p.x, p.z - e)) / (2 * e); gx = Math.max(-1, Math.min(1, gx)); gz = Math.max(-1, Math.min(1, gz));
      const ax = -SLOPE * gx, az = -SLOPE * gz, sp = Math.hypot(v.x, v.z), mud = this.inMud(p);
      if (sp < 0.4 && (Math.hypot(ax, az) < STATIC || mud)) { v.x = v.z = 0; }
      else { v.x += ax * dt; v.z += az * dt; const s2 = Math.hypot(v.x, v.z), ns = Math.max(0, Math.min(VMAX, s2 - ((mud ? MUD : FRIC) + DRAG * s2) * dt)); if (s2 > 1e-4) { v.x *= ns / s2; v.z *= ns / s2; } } }
    p.addScaledVector(v, dt);
    const f2 = this.floor(p.x, p.z, p.y + 0.6); if (p.y - BR < f2 && f2 - (p.y - BR) < 1.4) { if (v.y < -10) { sfx('thud'); G.shake(Math.min(0.5, -v.y * 0.02)); } p.y = f2 + BR; if (v.y < 0) v.y = 0; }
    // nets catch a boulder that drops between the edges
    if (b.air && v.y < 0 && b.lane === null) for (const n of this.nets) if (!n.b && Math.hypot(p.x - n.pos.x, p.z - n.pos.z) < 2.5 && p.y < n.top + 1 && p.y > n.top - BR - 4) { this.catchIn(b, n); return; }
    // walls: rocks, gates, gongs, the hut; Terra pillars; other boulders
    const sp0 = Math.hypot(v.x, v.z);
    for (const c of colliders) { if (c.camOnly || p.y - BR * 0.6 > c.top || p.y + BR < (c.bottom ?? -1e9)) continue; const dx = p.x - c.x, dz = p.z - c.z, rr = c.r + BR * 0.85, d = Math.hypot(dx, dz); if (d >= rr || d < 1e-4) continue;
      const nx = dx / d, nz = dz / d, vn = v.x * nx + v.z * nz; p.x = c.x + nx * rr; p.z = c.z + nz * rr;
      if (vn < 0) { const gg = this.gongs.find((g) => g.col === c) || this.xg.find((g) => g.col === c); if (gg && sp0 > RING) this.ring(gg, b); else if (c === this.door.col && sp0 > 5) this.breakDoor(); else if (-vn > 4) { sfx('thud'); G.shake(0.2); } v.x -= 1.35 * vn * nx; v.z -= 1.35 * vn * nz; } }
    for (const q of G.spells.pillars) { if (q.life <= 0 || q.top < p.y - BR * 0.5) continue; const dx = p.x - q.x, dz = p.z - q.z, rr = q.r + BR * 0.9, d = Math.hypot(dx, dz); if (d >= rr || d < 1e-4) continue;
      const nx = dx / d, nz = dz / d, vn = v.x * nx + v.z * nz; p.x = q.x + nx * rr; p.z = q.z + nz * rr; if (vn < 0) { v.x -= 1.15 * vn * nx; v.z -= 1.15 * vn * nz; v.x *= 0.5; v.z *= 0.5; if (-vn > 3) { sfx('thud'); G.hintOnce('roll-pillar', 'A Terra pillar stops a boulder like a wall.', 6); } } }
    for (const o of this.boulders) { if (o === b || o.state === 'gone' || o.state === 'net') continue; const dx = p.x - o.pos.x, dz = p.z - o.pos.z, dy = p.y - o.pos.y, d = Math.hypot(dx, dz, dy), rr = 2 * BR; if (d >= rr || d < 1e-4) continue;
      const nx = dx / d, nz = dz / d, push = (rr - d) / 2; p.x += nx * push; p.z += nz * push; if (o.state !== 'held') { o.pos.x -= nx * push; o.pos.z -= nz * push; }
      const rel = (v.x - o.vel.x) * nx + (v.z - o.vel.z) * nz; if (rel < 0) { if (o.state === 'held') { v.x -= 1.4 * rel * nx; v.z -= 1.4 * rel * nz; } else { v.x -= rel * nx; v.z -= rel * nz; o.vel.x += rel * nx; o.vel.z += rel * nz; if (o.state === 'rest') o.state = 'rest'; } if (-rel > 3) sfx('thud'); } }
    // off the island: back to the cradle
    if (p.y < this.y0 - 30) { b.state = 'gone'; b.gone = 2.5; b.m.visible = false; b.plat.solid = false; return; }
    // you and the gloomlings
    const sp = Math.hypot(v.x, v.z), pl = G.player, riding = pl.standingOn === b.plat;
    if (sp > HURT && !riding) { const d = Math.hypot(pl.pos.x - p.x, pl.pos.z - p.z); if (d < BR + 0.55 && pl.pos.y > p.y - BR - 1.6 && pl.pos.y < p.y + BR * 0.55) pl.hurt(p, G);
      for (const g of G.gloomlings) if (!g.dead && g.isle === 'roll' && Math.hypot(g.pos.x - p.x, g.pos.z - p.z) < BR + 0.7 && Math.abs(g.pos.y + 0.6 - p.y) < BR + 0.8) g.damage(2, p, G, 12, true); }
    // roll the mesh
    const mx = p.x - ox, mz = p.z - oz, dist = Math.hypot(mx, mz); if (dist > 1e-4 && !b.air) { AX.set(mz, 0, -mx).normalize(); Q.setFromAxisAngle(AX, dist / BR); b.m.quaternion.premultiply(Q); }
    b.m.position.copy(p); Object.assign(b.plat, { x: p.x, z: p.z, top: p.y + BR * 0.8, // a little low, so one jump gets you on top
      bottom: p.y + 0.1, vx: v.x, vz: v.z, vy: (p.y - oy) / Math.max(dt, 1e-3), solid: true });
    if (sp > 4 && !b.air && Math.random() < dt * sp * 1.5) spawn(v3.set(p.x, p.y - BR + 0.2, p.z), { x: -v.x * 0.15 + (Math.random() - 0.5), y: 1.5, z: -v.z * 0.15 + (Math.random() - 0.5) }, { color: 0xa89878, life: 0.5, size: 0.3, gravity: 6 });
    b.lastSp = sp;
  }
  update(dt) {
    const G = this.G; this.t += dt; this.heart.update(dt, G); for (const l of this.lamps) l.update?.(dt, G);
    for (const l of this.xg) l.lamp.update?.(dt, G); for (const gg of [...this.gongs, ...this.xg]) if (gg.swing > 0) { gg.swing = Math.max(0, gg.swing - dt * 0.5); gg.disc.rotation.y = Math.sin(this.t * 14) * 0.25 * gg.swing; }
    for (let i = this.muds.length - 1; i >= 0; i--) { const u = this.muds[i]; u.t -= dt; u.m.material.opacity = 0.85; u.m.scale.setScalar(Math.min(1, u.t / 1.2 + 0.05)); if (u.t <= 0) { G.scene.remove(u.m); this.muds.splice(i, 1); } }
    if (G.level !== 'roll') return;
    const n = Math.max(1, Math.ceil(dt / 0.02)), h = dt / n; for (let k = 0; k < n; k++) for (const b of this.boulders) this.step(b, h);
    const pl = G.player, pp = pl.pos; for (const b of this.boulders) { if (b.state === 'gone' || b.state === 'net' || pl.standingOn === b.plat) continue; // a boulder is solid from the side
      const dx = pp.x - b.pos.x, dz = pp.z - b.pos.z, d = Math.hypot(dx, dz), rr = BR + 0.45; if (d < rr && d > 1e-4 && pp.y < b.pos.y + BR * 0.6 && pp.y > b.pos.y - BR - 1.6) { pp.x = b.pos.x + dx / d * rr; pp.z = b.pos.z + dz / d * rr; } }
    if (Math.random() < dt * 3) { const a = Math.random() * 6.283, d = Math.random() * 30, p = G.player.pos; spawn(v3.set(p.x + Math.cos(a) * d, p.y + 1 + Math.random() * 4, p.z + Math.sin(a) * d), { x: 2.2, y: 0.1, z: 0.6 }, { color: 0xe8e0d0, life: 2.5, size: 0.1 }); }
  }
}
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }

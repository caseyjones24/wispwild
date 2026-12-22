// Echovale, the eleventh world: a misty valley of pale stone. Its rule: a spell cast while standing on an echo stone is
// cast again by the stone ECHO_T seconds later, from the same spot and facing the same way, whoever is standing there.
// That lets you be in two places at once.
//   East: twin fire bowls far apart, which only stay lit if both catch within TWIN seconds of each other. Ember one from
//     the stone beside it, run towards the other and ember it as the echo fires: the east beacon lights.
//   West: a lamp under a ward of light that drops only while someone stands on a plate. Ember the lamp from the stone
//     (the ward stops it), then run to the plate: the echo's bolt flies through.
//   North: a tall pillar with a lamp on top and a geyser spring at its foot that rises only when both twin springs are
//     filled at once. Tide the far spring from the stone, run to the geyser and tide its spring as the echo lands: ride
//     the geyser up and ember the lamp.
// The three lamps ready the Echo Heart (`heart18`). State key `echo` ({ lamps: [..] }).
import * as THREE from 'three';
import { P, PW, groundAt, colliders } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite, lightBeam } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Gloomling, Gloomwing } from './entities.js';
import { Blossom, Summit } from './quests.js';

export const ECHO_T = 4;
const TWIN = 1.2, GEYSER = 14.5, v3 = new THREE.Vector3();

export class Echo {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.echo = st.echo || {}; const S = st.echo; S.lamps = S.lamps || [0, 0, 0];
    this.C = P('echo', 0, 0); this.pending = []; this.t = 0; this.charmN = 0;
    const lv = this.lv = (o) => { o.userData.level = 'echo'; s.add(o); return o; };
    const stone = this.stoneM = patchLit(new THREE.MeshLambertMaterial({ color: 0xa8b8b4, flatShading: true })), dark = patchLit(new THREE.MeshLambertMaterial({ color: 0x4e6a5a, flatShading: true }));
    // ----- echo stones: a pale disc with a ring that shows the countdown -----
    this.ringG = new THREE.TorusGeometry(1.2, 0.1, 6, 32); this.stones = [];
    [P('echo', 28, -8), P('echo', -20, 12), P('echo', -8, -34), P('echo', 4, 30), P('echo', -7, -7), P('echo', 7, -7), P('echo', 0, -20)].forEach((p) => this.addStone(p));
    // ----- the east beacon and its twin bowls -----
    const bowl = (p) => { const g = lv(new THREE.Group()); g.position.copy(p); const b = new THREE.Mesh(new THREE.CylinderGeometry(0.9, 0.5, 0.8, 10), dark); b.position.y = 1.4; g.add(b); const leg = new THREE.Mesh(new THREE.CylinderGeometry(0.18, 0.25, 1.2, 6), dark); leg.position.y = 0.6; g.add(leg);
      const fl = glowSprite(0xff9a40, 0.01, 0.95); fl.position.y = 2.2; g.add(fl); colliders.push({ x: p.x, z: p.z, r: 0.7, top: p.y + 1.8 }); return { pos: p, top: p.clone().setY(p.y + 1.9), fl, t: 0 }; };
    this.twins = [bowl(P('echo', 34, -12)), bowl(P('echo', 14, 30))]; // 74 apart: too far to ember both from anywhere between
    // ----- the three lamps: a beacon between the twins, the warded west lamp, the pillar lamp in the north -----
    const NP = P('echo', 6, -38), nTop = this.pillar(NP, 2.6, 14, dark);
    const lampAt = [P('echo', 30, 12), P('echo', -34, 8), nTop];
    this.lamps = lampAt.map((p, i) => { const g = lv(new THREE.Group()); g.position.copy(p); const ped = new THREE.Mesh(new THREE.CylinderGeometry(0.5, 0.75, 1.6, 6), stone); ped.position.y = 0.8; g.add(ped);
      const gem = new THREE.Mesh(new THREE.IcosahedronGeometry(0.55, 0), new THREE.MeshLambertMaterial({ color: 0x5a6e6a, emissive: 0x0a1210 })); gem.position.y = 2.1; g.add(gem); const glow = glowSprite(0x9af0d8, 0.01, 0.95); glow.position.y = 2.1; g.add(glow);
      colliders.push({ x: p.x, z: p.z, r: 0.65, top: p.y + 2.7, bottom: p.y - 1 }); const beam = lightBeam(0x9af0d8, 40, 1); beam.position.copy(p); beam.visible = false; lv(beam);
      return { i, pos: p, top: p.clone().setY(p.y + 2.1), g, gem, glow, beam, lit: false, radius: 0 }; });
    // ----- the ward over the west lamp and its plate -----
    { const L = this.lamps[1].pos; this.ward = lv(new THREE.Mesh(new THREE.SphereGeometry(3, 24, 12, 0, 6.283, 0, Math.PI / 2), new THREE.MeshBasicMaterial({ color: 0x9af0d8, transparent: true, opacity: 0.25, depthWrite: false, side: THREE.DoubleSide })));
      this.ward.position.copy(L); this.wardCol = { x: L.x, z: L.z, r: 2.9, top: L.y + 3, bottom: L.y - 1 }; colliders.push(this.wardCol);
      const pp = P('echo', -18, 26); const plate = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.4, 1.5, 0.3, 16), new THREE.MeshLambertMaterial({ color: 0x9a8a5a }))); plate.position.copy(pp).setY(pp.y + 0.1);
      this.plate = { pos: pp, m: plate, down: false }; }
    // ----- the geyser and its twin springs -----
    { const gp = PW('echo', NP.x - this.C.x + 4.4, NP.z - this.C.z + 1); gp.y = groundAt(gp.x, gp.z, gp.y + 4); const far = P('echo', -10, -30);
      const spring = (p) => { const g = lv(new THREE.Group()); g.position.copy(p); const b = new THREE.Mesh(new THREE.CylinderGeometry(1.3, 1.5, 0.5, 14), stone); b.position.y = 0.2; g.add(b);
        const w = new THREE.Mesh(new THREE.CircleGeometry(1.05, 16), new THREE.MeshBasicMaterial({ color: 0x2a3a40 })); w.rotation.x = -Math.PI / 2; w.position.y = 0.47; g.add(w); return { pos: p, top: p.clone().setY(p.y + 0.6), w, t: 0 }; };
      this.springs = [spring(gp), spring(far)];
      this.geyser = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.25, 1.05, 1, 14, 1, true), new THREE.MeshLambertMaterial({ color: 0x6ad8ff, transparent: true, opacity: 0.6, emissive: 0x0a2a3a }))); this.geyser.visible = false;
      this.gP = { x: gp.x, z: gp.z, r: 1.4, top: gp.y + 0.5, bottom: gp.y, solid: true, vy: 0 }; G.platforms.push(this.gP); this.gH = 0.5; this.gT = 0; }
    // ----- the heart, the blossom, scatter, foes -----
    this.heart = new Heart(P('echo', 0, 0), s, 1); this.heart.mat.color.setHex(0x9af0d8);
    { const BP = P('echo', 16, -22), bTop = this.pillar(BP, 2.2, 9.5, stone); const Q = G.quests; Q.blossoms['echo-high'] = new Blossom('echo-high', 'echo', bTop.clone().setY(bTop.y + 1.3), s); Q.summits.push(new Summit('echo-high', bTop, 1.6)); Q.all = Object.values(Q.blossoms); }
    const R = mulberry(1818), keep = [[-7, -7], [7, -7], [0, -20], [28, -8], [-20, 12], [-8, -34], [4, 30], [34, -12], [14, 30], [30, 12], [-34, 8], [6, -38], [-18, 26], [-10, -30], [16, -22]];
    for (let i = 0; i < 46; i++) { const a = R() * 6.283, dd = 8 + R() * 35, lx = Math.cos(a) * dd, lz = Math.sin(a) * dd; if (keep.some(([x, z]) => Math.hypot(lx - x, lz - z) < 7) || Math.abs(lx) < 4 && lz > 4) continue;
      const p = P('echo', lx, lz), h = 1 + R() * 2.6, m = lv(new THREE.Mesh(new THREE.DodecahedronGeometry(1, 0), i % 4 ? stone : dark)); m.scale.set(0.8 + R() * 0.8, h, 0.8 + R() * 0.8); m.position.set(p.x, p.y + h * 0.4, p.z); m.rotation.y = R() * 6; m.castShadow = true;
      colliders.push({ x: p.x, z: p.z, r: 0.9, top: p.y + h * 1.2 }); }
    const foes = [[20, 20, 0], [-14, 18, 0], [18, -14, 1], [-24, -12, 1], [-6, -14, 0], [30, -16, 0]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('echo', x, z, 3), s, 'echo') : new Gloomling(P('echo', x, z), s, 'echo'); g.obj.userData.level = 'echo'; return g; });
    G.gloomlings.push(...foes);
  }
  // an echo stone; Wynn's bells add one the same way
  addStone(p) { const lv = this.lv, stone = this.stoneM, ring = this.ringG, i = this.stones.length;
      const g = lv(new THREE.Group()); g.position.copy(p); const d = new THREE.Mesh(new THREE.CylinderGeometry(1.35, 1.5, 0.4, 20), stone); d.position.y = 0.05; g.add(d);
      const r = new THREE.Mesh(ring, new THREE.MeshBasicMaterial({ color: 0x9af0d8 })); r.rotation.x = Math.PI / 2; r.position.y = 0.3; g.add(r);
      const cd = new THREE.Mesh(ring, new THREE.MeshBasicMaterial({ color: 0xffffff, transparent: true, opacity: 0.9 })); cd.rotation.x = Math.PI / 2; cd.position.y = 0.32; cd.visible = false; g.add(cd);
      const ghost = new THREE.Mesh(new THREE.CapsuleGeometry(0.45, 1, 4, 10), new THREE.MeshBasicMaterial({ color: 0x9af0d8, transparent: true, opacity: 0.35, depthWrite: false })); ghost.position.y = 1.2; ghost.visible = false; g.add(ghost);
      const glow = glowSprite(0x9af0d8, 2.4, 0.5); glow.position.y = 0.5; g.add(glow);
      const st = { i, pos: p.clone().setY(p.y + 0.25), g, cd, ghost, glow }; this.stones.push(st); return st; }
  pillar(p, r, h, mat) { const G = this.G, m = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(r, r * 1.2, h + 3, 9), mat)); m.position.copy(p).setY(p.y + (h - 3) / 2); m.castShadow = true;
    G.platforms.push({ x: p.x, z: p.z, r, top: p.y + h, bottom: p.y - 3, solid: true }); colliders.push({ x: p.x, z: p.z, r, top: p.y + h, camOnly: true }); return p.clone().setY(p.y + h); }
  lights() { return this.lamps; }
  restore() { const S = this.G.state.echo; this.lamps.forEach((l, i) => { if (S.lamps[i]) this.lightLamp(l, true); }); this.heart.setProgress(S.lamps.filter(Boolean).length); }
  lightLamp(l, quiet) { const G = this.G, S = G.state.echo; if (l.lit) return; l.lit = true; l.radius = 15; l.gem.material = new THREE.MeshBasicMaterial({ color: 0xe8fff8 }); l.beam.visible = true; S.lamps[l.i] = 1;
    if (l.i === 1) { this.ward.visible = false; const k = colliders.indexOf(this.wardCol); if (k >= 0) colliders.splice(k, 1); }
    if (l.i === 0) for (const b of this.twins) b.t = 1e9;
    if (quiet) return; const n = S.lamps.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(0.8, 0.7, 300); burst(l.top, { n: 70, color: 0x9af0d8, speed: 8, life: 1, size: 0.5, up: 3 });
    if (n < 3) { G.ui.banner('an echo lamp shines', `${n} of 3`, 'Its light finds the heart'); G.ui.objective(`Light the three echo lamps of Echovale &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three shine', 'The Echo Heart stirs', 'Go to the heart'); G.ui.objective('Wake the Echo Heart', 14); } G.save(); }
  // ----- the echo itself -----
  stoneUnder(p) { return this.stones.find((s) => Math.hypot(p.x - s.pos.x, p.z - s.pos.z) < 1.4 && Math.abs(p.y - s.pos.y) < 0.8); }
  // called by Spells.cast for every spell the player casts
  cast(kind) { const G = this.G; if (G.spells.echoing || kind === 'combo') return; const pl = G.player;
    if (G.charms?.on('choir') && ++this.charmN % 4 === 0) { this.pending.push({ st: null, kind, yaw: pl.yaw, pos: pl.pos.clone(), t: 1, tick: 1 }); return; } // the Choir charm: every fourth spell echoes
    if (G.level !== 'echo') return; const st = this.stoneUnder(pl.pos); if (!st || this.pending.some((e) => e.st === st)) return;
    this.pending.push({ st, kind, yaw: pl.yaw, pos: pl.pos.clone(), t: ECHO_T, tick: Math.ceil(ECHO_T) }); sfx('chime'); G.hintOnce('echo-cast', `The stone heard that. In ${ECHO_T} seconds it casts it again from here, facing the same way.`, 6); }
  replay(e) { const G = this.G, sp = G.spells, pl = G.player;
    const save = { pos: pl.pos.clone(), yaw: pl.yaw, grounded: pl.grounded, vel: pl.vel.clone(), gj: pl.gustJumped, cd: sp.cd[e.kind], kind: sp.kind, one: pl.oneShot, riding: G.ray?.riding };
    pl.pos.copy(e.pos); pl.yaw = e.yaw; pl.grounded = true; sp.cd[e.kind] = 0; sp.echoing = true; pl.oneShot = () => {}; if (G.ray) G.ray.riding = false;
    try { sp.cast(e.kind); } finally { pl.pos.copy(save.pos); pl.yaw = save.yaw; pl.grounded = save.grounded; pl.vel.copy(save.vel); pl.gustJumped = save.gj; sp.cd[e.kind] = save.cd; sp.kind = save.kind; sp.echoing = false; pl.oneShot = save.one; if (G.ray) G.ray.riding = save.riding; }
    sfx('twinkle'); burst((e.st ? e.st.pos : e.pos).clone().setY((e.st ? e.st.pos : e.pos).y + 1.2), { n: 40, color: 0x9af0d8, speed: 6, life: 0.7, size: 0.5, up: 2 }); }
  // ----- hooks -----
  fireAt(pos, r) { const G = this.G; if (G.level !== 'echo') return false; let hit = false;
    for (const b of this.twins) if (b.top.distanceTo(pos) < r + 1.4) { hit = true; if (b.t <= 0) { b.t = TWIN; sfx('brazier'); burst(b.top, { n: 20, color: 0xff9a40, speed: 4, life: 0.5, size: 0.4, up: 2 }); }
      if (this.twins.every((x) => x.t > 0) && !this.lamps[0].lit) this.lightLamp(this.lamps[0]); else if (!this.lamps[0].lit) G.hintOnce('echo-twin', 'A twin bowl. It gutters out unless its twin catches at the same moment.', 6); }
    const L1 = this.lamps[1]; if (!L1.lit && this.ward.visible && Math.hypot(pos.x - L1.pos.x, pos.z - L1.pos.z) < 3.4 + r && pos.y < L1.pos.y + 3.4) { hit = true; burst(pos, { n: 14, color: 0x9af0d8, speed: 4, life: 0.4, size: 0.4 }); sfx('clang'); G.hintOnce('echo-ward', 'The ward turns it away. It drops while someone stands on the plate nearby.', 6); return hit; }
    for (const l of this.lamps) if (!l.lit && l.top.distanceTo(pos) < r + 1.6) { hit = true; if (l.i === 0) G.hintOnce('echo-beacon', 'The beacon takes its fire from the twin bowls, both at once.', 6); else this.lightLamp(l); }
    return hit; }
  waterAt(pos, r) { const G = this.G; if (G.level !== 'echo') return false; let hit = false;
    for (const s of this.springs) if (s.top.distanceTo(pos) < r + 1.6) { hit = true; s.t = TWIN; s.w.material.color.setHex(0x6ad8ff); sfx('splash'); }
    if (this.springs.every((s) => s.t > 0) && this.gT <= 0) { this.gT = 9; sfx('tide'); G.ui.hint('Both springs at once: the geyser rises!', 4); }
    else if (hit && this.gT <= 0) G.hintOnce('echo-spring', 'A twin spring. The geyser only rises if both fill at the same moment.', 6);
    for (const b of this.twins) if (b.t > 0 && b.t < 1e8 && b.top.distanceTo(pos) < r + 1.4) { b.t = 0; hit = true; }
    return hit; }
  gust() {}
  targets(consider, wantFire, wantWater) { const G = this.G; if (G.level !== 'echo') return;
    if (wantFire) { for (const l of this.lamps) if (!l.lit && l.i) consider(l.top, 0.3); if (!this.lamps[0].lit) for (const b of this.twins) if (b.t <= 0) consider(b.top, 0.25); }
    if (wantWater) for (const s of this.springs) if (s.t <= 0) consider(s.top, 0.25); }
  solidHit() { return false; }
  interact() { return null; }
  update(dt) {
    const G = this.G; this.t += dt; this.heart.update(dt, G); const pl = G.player, p = pl.pos;
    for (let i = this.pending.length - 1; i >= 0; i--) { const e = this.pending[i]; if (e.st && G.level !== 'echo') { this.pending.splice(i, 1); continue; } e.t -= dt; if (e.st && Math.ceil(e.t) < e.tick && e.t > 0) { e.tick = Math.ceil(e.t); sfx('pop'); }
      if (e.t <= 0) { this.pending.splice(i, 1); this.replay(e); } }
    if (G.level !== 'echo') return;
    if (this.stoneUnder(p)) G.hintOnce('echo-stone', `An echo stone. Cast a spell standing on it: ${ECHO_T} seconds later the stone casts it again, from here, the way you faced.`, 9);
    for (const s of this.stones) { const e = this.pending.find((x) => x.st === s); s.cd.visible = s.ghost.visible = !!e; if (e) { const k = Math.max(0.05, e.t / ECHO_T); s.cd.scale.set(k, k, 1); s.ghost.rotation.y = -e.yaw; s.ghost.material.opacity = 0.25 + 0.2 * Math.sin(this.t * 10); } s.glow.material.opacity = 0.4 + 0.2 * Math.sin(this.t * 2 + s.i); }
    // the twin bowls gutter
    for (const b of this.twins) { if (b.t > 0 && b.t < 1e8) { b.t -= dt; if (b.t <= 0) sfx('pop'); } b.fl.scale.setScalar(b.t > 0 ? 2.6 + Math.sin(this.t * 9) * 0.3 : 0.01); if (b.t > 0 && Math.random() < dt * 10) spawn(b.top, { x: 0, y: 3, z: 0 }, { color: 0xffa040, life: 0.6, size: 0.35 }); }
    // the plate and the ward
    { const L1 = this.lamps[1], on = Math.hypot(p.x - this.plate.pos.x, p.z - this.plate.pos.z) < 1.5 && Math.abs(p.y - this.plate.pos.y) < 1; if (on !== this.plate.down) { this.plate.down = on; sfx(on ? 'ui' : 'pop'); this.plate.m.position.y = this.plate.pos.y + (on ? -0.05 : 0.1); }
      if (!L1.lit) { const open = on; this.ward.visible = !open; const k = colliders.indexOf(this.wardCol); if (open && k >= 0) colliders.splice(k, 1); if (!open && k < 0) colliders.push(this.wardCol); } }
    // the springs and the geyser
    for (const s of this.springs) if (s.t > 0) { s.t -= dt; if (s.t <= 0) s.w.material.color.setHex(0x2a3a40); }
    { const was = this.gH, want = this.gT > 0 ? GEYSER : 0.5; if (this.gT > 0) this.gT -= dt; this.gH += Math.sign(want - this.gH) * Math.min(Math.abs(want - this.gH), dt * (want > this.gH ? 3.2 : 5)); const sp = this.springs[0].pos;
      this.geyser.visible = this.gH > 0.6; if (this.geyser.visible) { this.geyser.scale.y = this.gH; this.geyser.position.set(sp.x, sp.y + this.gH / 2, sp.z); if (Math.random() < dt * 24) spawn(v3.set(sp.x + (Math.random() - 0.5) * 2, sp.y + this.gH, sp.z + (Math.random() - 0.5) * 2), { x: (Math.random() - 0.5) * 3, y: 3, z: (Math.random() - 0.5) * 3 }, { color: 0x9ae0ff, life: 0.6, size: 0.3 }); }
      Object.assign(this.gP, { top: sp.y + this.gH, vy: (this.gH - was) / Math.max(dt, 1e-3) }); }
    for (const l of this.lamps) { l.glow.scale.setScalar(l.lit ? 4 + Math.sin(this.t * 3 + l.i) * 0.4 : 0.01); l.gem.rotation.y += dt * (l.lit ? 1.4 : 0.2); }
  }
}
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }

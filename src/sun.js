// The Sun: the end of the road (STORY.md: it is won by giving the light back, `sun.given`, not by the fight, `sun.done`). Its gate on the star map opens to all fourteen pieces of the sun. Orrin sailed here to find out why
// the sun was fading and never came back: the Gloam, a hunger for light, has curled round the sun's core and holds
// Orrin there in amber.
// The rule here is sunlight. Each of the three mirror courts has a sun vent that throws a beam along the ground. Mirrors on
// pivots bend it; a gust turns the mirror you face a quarter-turn on (wind is the only thing that moves them). A mirror
// edge-on lets the beam through, one face-on stops it, the two slants turn it left or right. Bring a beam to the court's
// sun lamp and it lights for good. The beam burns gloomlings that stand in it.
// When the three lamps burn, the shroud over the core falls and the Gloam wakes. It hides in its shroud; three crown
// mirrors on the core take the lamps' light, and a gust on one throws that light onto the Gloam, which strips the shroud
// for a few seconds. Then any spell hurts it. Later it drinks a lamp dark after each opening (ember relights it), and
// at the end it calls gloomlings. Beaten, the core blazes, the amber breaks and Orrin is free.
// State key `sun` ({ lamps: [0/1 x3], mirrors: [[s...] x3], done }).
import * as THREE from 'three';
import { FREED, GIVEN } from './story.js';
import { P, groundAt, colliders, ISLANDS, SCOURTS } from './world.js';
import { patchLit, shiny } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Keeper, Gloomling } from './entities.js';
import { Guardian } from './guardians.js';

const v3 = new THREE.Vector3(), CELL = 4.4, BEAM_Y = 1.5, SCALE_W = 11.5;
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
// Each court in grid cells: the vent fires along +i. A mirror's state s (0..3) is its line at s * 45 degrees; `want` is
// the answer, `s` where it starts. The lamp is where the beam must end.
const COURTS = [
  { src: [0, 0], lamp: [6, 2], mirrors: [{ at: [3, 0], s: 0 }, { at: [3, 2], s: 2 }] },
  { src: [0, 0], lamp: [8, -3], mirrors: [{ at: [2, 0], s: 1 }, { at: [2, -3], s: 0 }, { at: [5, -3], s: 1 }, { at: [5, 0], s: 3 }] },
  { src: [0, 0], lamp: [4, 5], mirrors: [{ at: [3, 0], s: 1 }, { at: [3, 3], s: 1 }, { at: [0, 3], s: 0 }, { at: [0, 5], s: 2 }, { at: [6, 3], s: 3 }] },
];

const beamMat = new THREE.MeshBasicMaterial({ color: 0xffd060, transparent: true, opacity: 0.85, blending: THREE.AdditiveBlending, depthWrite: false });
const beamGeo = new THREE.CylinderGeometry(0.16, 0.16, 1, 6, 1, true); beamGeo.rotateX(Math.PI / 2); beamGeo.translate(0, 0, 0.5);
function beamMesh(scene) { const m = new THREE.Mesh(beamGeo, beamMat); const halo = new THREE.Mesh(beamGeo, new THREE.MeshBasicMaterial({ color: 0xff9a30, transparent: true, opacity: 0.25, blending: THREE.AdditiveBlending, depthWrite: false })); halo.scale.set(3, 3, 1); m.add(halo); m.userData.level = 'sun'; m.visible = false; scene.add(m); return m; }
function setBeam(m, a, b) { m.visible = true; m.position.copy(a); const d = a.distanceTo(b); m.scale.set(1, 1, Math.max(0.01, d)); m.lookAt(b); }

// ---------- the Gloam ----------
class Gloam extends Guardian {
  constructor(G, sun) {
    super(G, 'gloam', 'the Gloam', 'sun', 12, 4); this.sun = sun; this.heartKey = 'sunGate'; this.home = P('sun', 0, 0); this.pos = this.home.clone();
    this.intro = '"You\'ve brought it all back to me! Quick, give it here, before it goes out!"'; this.hint = 'Nothing can get through its shroud. Try pointing the sunlight at it with the mirrors.';
    const body = new THREE.Mesh(new THREE.SphereGeometry(2.2, 20, 14), new THREE.MeshBasicMaterial({ color: 0x140c1c })); this.obj.add(body);
    const eye = new THREE.Mesh(new THREE.SphereGeometry(0.55, 12, 8), new THREE.MeshBasicMaterial({ color: 0xfff4e0 })); eye.position.z = 2; this.obj.add(eye); this.eye = eye;
    const pupil = new THREE.Mesh(new THREE.SphereGeometry(0.26, 10, 6), new THREE.MeshBasicMaterial({ color: 0x2a0a10 })); pupil.position.z = 2.42; this.obj.add(pupil);
    this.shroud = new THREE.Mesh(new THREE.SphereGeometry(3.3, 20, 14), new THREE.MeshBasicMaterial({ color: 0x241634, transparent: true, opacity: 0.55, depthWrite: false })); this.obj.add(this.shroud);
    this.bits = []; for (let k = 0; k < 7; k++) { const b = new THREE.Mesh(new THREE.OctahedronGeometry(0.5), new THREE.MeshBasicMaterial({ color: 0x2a1a3a })); this.obj.add(b); this.bits.push(b); }
    this.obj.visible = false; this.open = 0; this.orbT = 3; this.ringT = 6; this.ang = 0;
  }
  get dead() { return !!this.G.state.sun?.done; }
  shouldWake() { const G = this.G, p = G.player.pos; return !this.dead && !G.cut && !G.peace && G.level === 'sun' && this.sun.lit() === 3 && Math.hypot(p.x - this.home.x, p.z - this.home.z) < 15; }
  wake() { super.wake(); this.obj.visible = true; G_music(this.G); }
  sleepPose() { this.open = 0; this.obj.visible = !this.dead && this.sun?.lit() === 3; this.pos.copy(this.home).setY(this.home.y + 9); this.obj.position.copy(this.pos); if (this.shroud) this.shroud.visible = true; }
  close() { this.open = Math.min(this.open, 0.3); }
  hitSphere() { return this.pos; }
  expose() { if (this.open > 0 || !this.awake) return; this.open = 7; this.took = 0; this.shroud.visible = false; sfx('chime'); sfx('thunder'); this.G.shake(0.4); burst(this.pos, { n: 60, color: 0xffd060, speed: 9, life: 0.9, size: 0.6 }); this.G.hintOnce('gloam-open', 'The shroud\'s gone! Hit it with anything!', 5); }
  update(dt) {
    if (!this.tick(dt)) return; const G = this.G, pl = G.player, hpK = this.hp / this.maxHp;
    this.ang += dt * (this.open > 0 ? 0.2 : 0.5); const R = 6, y = this.home.y + (this.open > 0 ? 4.2 : 7.5) + Math.sin(this.t * 1.3) * 0.6;
    v3.set(this.home.x + Math.cos(this.ang) * R, y, this.home.z + Math.sin(this.ang) * R); this.pos.lerp(v3, Math.min(1, dt * 2)); this.obj.position.copy(this.pos);
    this.obj.lookAt(pl.pos.x, pl.pos.y + 1, pl.pos.z); this.bits.forEach((b, k) => { const a = this.t * 1.6 + k * 0.9; b.position.set(Math.cos(a) * 3.6, Math.sin(a * 1.3) * 1.2, Math.sin(a) * 3.6); b.rotation.x += dt * 3; });
    this.eye.material.color.setHex(this.hitT > 0 ? 0xff6040 : this.open > 0 ? 0xffd060 : 0xfff4e0);
    if (this.open > 0) { this.open -= dt; if (this.open <= 0) this.shut(); }
    else {
      if ((this.orbT -= dt) <= 0) { this.orbT = 1.3 + 1.4 * hpK; this.shoot(this.pos.clone(), v3.set(pl.pos.x, pl.pos.y + 1, pl.pos.z), 12, 0x8a4ad8); if (hpK < 0.5) this.shoot(this.pos.clone(), v3.set(pl.pos.x + 3, pl.pos.y + 1, pl.pos.z - 3), 10, 0x8a4ad8); }
      if ((this.ringT -= dt) <= 0) { this.ringT = 4 + 3 * hpK; this.ringOut(v3.set(this.home.x, groundAt(this.home.x, this.home.z, this.home.y + 5), this.home.z), 0x6a3aa8, 7); }
    }
    this.touch(3, 3);
  }
  shut() { // the shroud closes again; later it drinks a lamp, at the end it calls help
    this.open = 0; this.shroud.visible = true; this.took = 0; sfx('gust'); const G = this.G;
    if (this.hp <= 8) { const k = this.sun.lamps.findIndex((l, i) => !this.sun.dark[i]); if (k >= 0) { this.sun.dark[k] = true; this.sun.lampLook(k); G.ui.hint('The Gloam has drained one of the lamps. Light it again with some fire.', 5); } }
    if (this.hp <= 4) for (let k = 0; k < 2; k++) { const a = Math.random() * 6.28, g = new Gloomling(P('sun', Math.cos(a) * 10, Math.sin(a) * 10), G.scene, 'sun'); g.obj.userData.level = 'sun'; G.gloomlings.push(g); }
  }
  struck(n, at) { if (this.awake) { if (this.open > 0) this.hurt(n, at); else this.clang(at, n); } }
  hitBy(pos, r = 0) { if (!this.awake) return false; if (pos.distanceTo(this.pos) > 3.4 + r) return false; if (this.open > 0) this.hurt(1, pos); else this.clang(pos); return true; }
  defeat() { const G = this.G; this.state = 'sleep'; this.clear(); this.obj.visible = false; G.state.sun.done = 1; for (const g of G.gloomlings) if (g.isle === 'sun' && !g.dead) g.die?.(G); this.sun.rekindle(); }
}
function G_music(G) { G.shake(0.5); rumble(1, 0.8, 600); }

export class Sun {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.sun = st.sun || {}; const S0 = st.sun; S0.lamps = S0.lamps || [0, 0, 0];
    if (!S0.mirrors) S0.mirrors = COURTS.map((c) => c.mirrors.map((m) => m.s));
    const I = this.isl = ISLANDS.find((i) => i.id === 'sun'); this.cy = I.cy;
    const lv = (o) => { o.userData.level = 'sun'; s.add(o); return o; };
    const gold = patchLit(new THREE.MeshLambertMaterial({ color: 0xd8a850, flatShading: true })), stone = patchLit(new THREE.MeshLambertMaterial({ color: 0xcdb48a, flatShading: true }));
    const silver = shiny({ color: 0xe8eef4, metalness: 0.9, roughness: 0.12, emissive: 0x30302a }), back = patchLit(new THREE.MeshLambertMaterial({ color: 0x6a4a2a }));
    this.dark = [false, false, false];
    // ----- the courts -----
    this.courts = COURTS.map((c, k) => {
      const sc = SCOURTS[k], C = P('sun', sc.x, sc.z), a = sc.a, u = new THREE.Vector3(Math.cos(a), 0, Math.sin(a)), v = new THREE.Vector3(-Math.sin(a), 0, Math.cos(a));
      const pts = [c.src, c.lamp, ...c.mirrors.map((m) => m.at)], ci = (Math.min(...pts.map((p) => p[0])) + Math.max(...pts.map((p) => p[0]))) / 2, cj = (Math.min(...pts.map((p) => p[1])) + Math.max(...pts.map((p) => p[1]))) / 2;
      const W = (i, j) => { const p = C.clone().addScaledVector(u, (i - ci) * CELL).addScaledVector(v, (j - cj) * CELL); p.y = groundAt(p.x, p.z, this.cy + 20); return p; };
      const court = { k, u, v, W, def: c, beams: Array.from({ length: 8 }, () => beamMesh(s)) };
      // the vent: a squat gold cone with a ball of light, facing +i
      { const p = W(...c.src), g = lv(new THREE.Group()); g.position.copy(p); const cone = new THREE.Mesh(new THREE.CylinderGeometry(0.6, 1.1, 1.2, 8), gold); cone.position.y = 0.6; g.add(cone);
        const ball = new THREE.Mesh(new THREE.SphereGeometry(0.45, 12, 8), new THREE.MeshBasicMaterial({ color: 0xfff0b0 })); ball.position.y = BEAM_Y; g.add(ball); { const gs = glowSprite(0xffc040, 3, 0.8); gs.position.y = BEAM_Y; g.add(gs); }
        colliders.push({ x: p.x, z: p.z, r: 1, top: p.y + 1.2 }); court.src = p; }
      // the mirrors: a round silver face on a pivot post
      court.mirrors = c.mirrors.map((m, i) => { const p = W(...m.at), g = lv(new THREE.Group()); g.position.copy(p);
        const post = new THREE.Mesh(new THREE.CylinderGeometry(0.22, 0.4, 1.4, 7), stone); post.position.y = 0.7; g.add(post);
        const piv = new THREE.Group(); piv.position.y = BEAM_Y; g.add(piv); const face = new THREE.Mesh(new THREE.CylinderGeometry(1.05, 1.05, 0.12, 20), silver); face.rotation.z = Math.PI / 2; piv.add(face);
        const rim = new THREE.Mesh(new THREE.TorusGeometry(1.08, 0.1, 5, 20), gold); rim.rotation.y = Math.PI / 2; piv.add(rim); const bk = new THREE.Mesh(new THREE.CylinderGeometry(1, 1, 0.05, 16), back); bk.rotation.z = Math.PI / 2; bk.position.x = -0.09; piv.add(bk);
        colliders.push({ x: p.x, z: p.z, r: 0.6, top: p.y + 1.4 }); const mm = { p, g, piv, i, ang: 0 }; mm.ang = this.mirrorYaw(court, S0.mirrors[k][i]); piv.rotation.y = mm.ang; return mm; });
      // the lamp: a gold bowl on a pillar with a crystal; it burns once a beam reaches it
      { const p = W(...c.lamp), g = lv(new THREE.Group()); g.position.copy(p); const col = new THREE.Mesh(new THREE.CylinderGeometry(0.5, 0.7, 2.2, 8), stone); col.position.y = 1.1; g.add(col);
        const bowl = new THREE.Mesh(new THREE.CylinderGeometry(1, 0.55, 0.6, 10), gold); bowl.position.y = 2.4; g.add(bowl);
        const gem = new THREE.Mesh(new THREE.OctahedronGeometry(0.6), new THREE.MeshBasicMaterial({ color: 0x5a4a3a })); gem.position.y = 3.3; gem.scale.y = 1.5; g.add(gem); const glow = glowSprite(0xffc040, 0.01, 0.9); glow.position.y = 3.3; g.add(glow);
        colliders.push({ x: p.x, z: p.z, r: 0.9, top: p.y + 2.7 }); court.lamp = { p, gem, glow, top: p.clone().setY(p.y + 3.3) }; }
      return court;
    });
    this.lamps = this.courts.map((c) => c.lamp);
    // ----- the core: a raised dais; the shroud over it until the lamps burn; Orrin held in amber in the middle -----
    this.core = P('sun', 0, 0);
    this.dome = lv(new THREE.Mesh(new THREE.SphereGeometry(16, 28, 14, 0, 6.283, 0, 1.5708), new THREE.MeshBasicMaterial({ color: 0x3a2050, transparent: true, opacity: 0.5, depthWrite: false, side: THREE.DoubleSide })));
    this.dome.position.copy(this.core).setY(this.core.y - 0.5);
    this.amber = lv(new THREE.Mesh(new THREE.OctahedronGeometry(1.6), shiny({ color: 0xffb040, transparent: true, opacity: 0.45, roughness: 0.1, emissive: 0x6a3a00 }))); this.amber.scale.set(1, 1.7, 1); this.amber.position.copy(this.core).setY(this.core.y + 1.5);
    this.orrin = new Keeper('orrin', this.core, s); this.orrin.model.userData.level = 'sun'; this.orrin.model.rotation.y = Math.PI; this.keeper = new Keeper('keeper', P('sun', -3.6, -4.2), s); this.keeper.model.userData.level = 'sun'; this.keeper.model.visible = false;
    this.heart = new Heart(P('sun', 0, -7.5), s, 0.8); this.heart.mat.color.setHex(0xffc040); this.heart.obj.userData.level = 'sun';
    // the crown mirrors: one on the core for each lamp, facing out toward it
    this.crown = this.courts.map((c, k) => { const a = SCOURTS[k], d = new THREE.Vector3(a.x, 0, a.z).normalize(), p = this.core.clone().addScaledVector(d, 9.5); p.y = groundAt(p.x, p.z, this.cy + 20);
      const g = lv(new THREE.Group()); g.position.copy(p); const post = new THREE.Mesh(new THREE.CylinderGeometry(0.25, 0.45, 2, 7), stone); post.position.y = 1; g.add(post);
      const piv = new THREE.Group(); piv.position.y = 2.4; g.add(piv); const face = new THREE.Mesh(new THREE.CylinderGeometry(1.2, 1.2, 0.14, 20), silver); face.rotation.x = Math.PI / 2; piv.add(face); const rim = new THREE.Mesh(new THREE.TorusGeometry(1.24, 0.12, 5, 20), gold); piv.add(rim);
      colliders.push({ x: p.x, z: p.z, r: 0.6, top: p.y + 2 }); return { p, piv, top: p.clone().setY(p.y + 2.4), aim: 0, inBeam: beamMesh(s), outBeam: beamMesh(s) }; });
    this.gloam = new Gloam(G, this);
    this.scenery(lv, gold, stone);
    this.t = 0; this.burnT = 0;
  }
  scenery(lv, gold, stone) { // obelisks round the rim, arches into each court, amber crystal clusters
    const R = this.isl.R, rnd = mulberry(77), amber = shiny({ color: 0xffa030, emissive: 0x7a3a00, roughness: 0.2, transparent: true, opacity: 0.85, flatShading: true });
    const ob = new THREE.CylinderGeometry(0.5, 0.9, 7, 4), tip = new THREE.OctahedronGeometry(0.7), cr = new THREE.OctahedronGeometry(0.8, 0);
    for (let k = 0; k < 18; k++) { const a = k / 18 * 6.283 + 0.17; if (Math.abs(Math.atan2(Math.sin(a - 1.5708), Math.cos(a - 1.5708))) < 0.25) continue; const p = P('sun', Math.cos(a) * (R - 4), Math.sin(a) * (R - 4)), g = lv(new THREE.Group()); g.position.copy(p);
      const m = new THREE.Mesh(ob, stone); m.position.y = 3.5; m.rotation.y = 0.785; g.add(m); const t = new THREE.Mesh(tip, new THREE.MeshBasicMaterial({ color: 0xffe090 })); t.position.y = 7.6; g.add(t); colliders.push({ x: p.x, z: p.z, r: 0.9, top: p.y + 7 }); }
    SCOURTS.forEach((c) => { const d = Math.hypot(c.x, c.z), ux = c.x / d, uz = c.z / d, ex = c.x - ux * 11, ez = c.z - uz * 11, sx = -uz * 3.2, sz = ux * 3.2, g = lv(new THREE.Group());
      for (const s of [-1, 1]) { const p = P('sun', ex + sx * s, ez + sz * s), m = new THREE.Mesh(new THREE.BoxGeometry(1.1, 5, 1.1), stone); m.position.set(p.x, p.y + 2.5, p.z); g.add(m); colliders.push({ x: p.x, z: p.z, r: 0.8, top: p.y + 5 }); }
      const mid = P('sun', ex, ez), top = new THREE.Mesh(new THREE.BoxGeometry(SCALE_W, 0.9, 1.4), gold); top.position.set(mid.x, mid.y + 5.2, mid.z); top.rotation.y = Math.atan2(-sz, sx); g.add(top); });
    for (let k = 0; k < 40; k++) { const a = rnd() * 6.283, r = 14 + rnd() * (R - 20), lx = Math.cos(a) * r, lz = Math.sin(a) * r;
      if (SCOURTS.some((c) => Math.hypot(lx - c.x, lz - c.z) < 13) || Math.abs(lx) < 4 && lz > 0) continue; const p = P('sun', lx, lz), g = lv(new THREE.Group()); g.position.copy(p);
      const n = 2 + Math.floor(rnd() * 3); for (let j = 0; j < n; j++) { const m = new THREE.Mesh(cr, amber); const h = 0.8 + rnd() * 1.6; m.scale.set(0.5, h, 0.5); m.position.set((rnd() - 0.5) * 1.2, h * 0.6, (rnd() - 0.5) * 1.2); m.rotation.set((rnd() - 0.5) * 0.6, rnd() * 3, (rnd() - 0.5) * 0.6); g.add(m); }
      colliders.push({ x: p.x, z: p.z, r: 0.9, top: p.y + 1.5 }); }
  }
  // a mirror's state as a world rotation of its pivot: the face's normal is perpendicular to its line
  mirrorYaw(court, st) { const th = st * Math.PI / 4, lx = Math.cos(th), lz = Math.sin(th), wx = court.u.x * lx + court.v.x * lz, wz = court.u.z * lx + court.v.z * lz; return Math.atan2(wx, wz) + Math.PI / 2; }
  lights() { const st = () => this.G.state.sun; // the vents always glow; a lamp gives colour once it burns
    return this.courts.flatMap((c) => [{ pos: c.src, radius: 8, lit: true }, { pos: c.lamp.p, radius: 20, get lit() { return !!st().lamps[c.k]; } }]); }
  lit() { return this.G.state.sun.lamps.reduce((a, c) => a + c, 0); }
  lampLook(k) { const l = this.lamps[k], on = this.G.state.sun.lamps[k] && !this.dark[k]; l.gem.material.color.setHex(on ? 0xffe070 : 0x5a4a3a); l.glow.scale.setScalar(on ? 5 : 0.01); }
  restore() { for (let k = 0; k < 3; k++) this.lampLook(k); const done = this.G.state.sun.done; this.dome.visible = this.lit() < 3; if (done) this.freed(true); this.gloam.sleepPose(); }
  // trace a court's beam through its mirrors on the grid; returns world points and whether the lamp was reached
  trace(court) {
    const st = this.G.state.sun.mirrors[court.k], d = court.def; let p = d.src.slice(), dir = [1, 0], skip = -1; const pts = [court.W(...p)];
    for (let n = 0; n < 9; n++) {
      let best = null, ba = 1e9;
      const test = (at, kind, i) => { const w = [at[0] - p[0], at[1] - p[1]], along = w[0] * dir[0] + w[1] * dir[1], perp = Math.abs(w[0] * dir[1] - w[1] * dir[0]); if (along > 0.1 && perp < 0.3 && along < ba) { ba = along; best = { at, kind, i }; } };
      d.mirrors.forEach((m, i) => { if (i !== skip) test(m.at, 'm', i); }); test(d.lamp, 'lamp', -1);
      if (!best) { pts.push(court.W(p[0] + dir[0] * 7, p[1] + dir[1] * 7)); return { pts, lit: false }; }
      pts.push(court.W(...best.at)); if (best.kind === 'lamp') return { pts, lit: true };
      const th = st[best.i] * Math.PI / 4, l = [Math.cos(th), Math.sin(th)], dl = dir[0] * l[0] + dir[1] * l[1], r = [Math.round(2 * dl * l[0] - dir[0]), Math.round(2 * dl * l[1] - dir[1])];
      if (r[0] === -dir[0] && r[1] === -dir[1]) return { pts, lit: false }; // face-on: stopped
      dir = r; p = best.at; skip = best.i;
    }
    return { pts, lit: false };
  }
  gust(pl, f) {
    if (this.G.level !== 'sun') return; let best = null, bd = 0.45;
    for (const c of this.courts) for (const m of c.mirrors) { const dx = m.p.x - pl.pos.x, dz = m.p.z - pl.pos.z, d = Math.hypot(dx, dz); if (d > 8 || d < 0.3) continue; const dot = (dx * f.x + dz * f.z) / d - d * 0.01; if (dot > bd) { bd = dot; best = [c, m]; } }
    if (best) { const [c, m] = best, st = this.G.state.sun.mirrors[c.k]; st[m.i] = (st[m.i] + 1) % 4; sfx('clang'); burst(m.p.clone().setY(m.p.y + BEAM_Y), { n: 10, color: 0xfff0c0, speed: 4, life: 0.4, size: 0.3 }); this.G.save(); }
    for (const c of this.crown) { const dx = c.p.x - pl.pos.x, dz = c.p.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 10 && d > 0.3 && (dx * f.x + dz * f.z) / d > 0.4) { c.aim = 4; sfx('clang'); } }
  }
  fireAt(pos, r) { let hit = false; this.lamps.forEach((l, k) => { if (this.dark[k] && l.top.distanceTo(pos) < r + 1.6) { this.dark[k] = false; this.lampLook(k); sfx('brazier'); hit = true; } }); if (this.gloam.hitBy(pos, r * 0.3)) hit = true; return hit; }
  waterAt(pos, r) { return this.gloam.hitBy(pos, r * 0.3); }
  solidHit(pos) { return this.gloam.awake && pos.distanceTo(this.gloam.pos) < 3.4; }
  targets(consider, wantFire) { if (this.G.level !== 'sun') return; if (this.gloam.awake && this.gloam.open > 0) consider(this.gloam.pos.clone(), 0.6); if (wantFire) this.lamps.forEach((l, k) => { if (this.dark[k]) consider(l.top, 0.2); }); }
  pound(p, r) { if (this.gloam.awake && this.gloam.open > 0 && p.distanceTo(v3.set(this.gloam.pos.x, p.y, this.gloam.pos.z)) < r + 2 && this.gloam.pos.y - p.y < 6) this.gloam.hurt(2, this.gloam.pos); }
  interact(pl) {
    const G = this.G; if (G.level !== 'sun') return null;
    const st = G.state.sun, X = '<span class="btn x">X</span> ', say = (t, act) => ({ html: X + t, act }); if (this.giveT > 0) return null;
    if (st.done && !st.given && this.heart.pos.distanceTo(pl) < 5) return say('Give the sun its light', () => this.give());
    if (st.done && !G.state.sunEnd && this.orrin.pos.distanceTo(pl) < 3) return say('Talk to Orrin', () => G.ui.say('Orrin, the wayfarer', st.given ? ['Whenever you\'re ready.'] : ['The sun can\'t light itself. It\'s been held too tightly for too long, so it needs somebody to start it off.', 'The heart\'s just over there. Take as long as you need. I would.']));
    if (st.done && this.keeper.pos.distanceTo(pl) < 3) return say(st.given ? 'Talk to the lamp-trimmer' : 'Talk to the keeper', () => G.ui.say('The keeper of the sun', st.given ? KEEPER_AFTER[this.kSaid = ((this.kSaid ?? -1) + 1) % KEEPER_AFTER.length] : ['You\'ve got so much light in you. You could keep it safe. You could be really careful with it.', 'I was so careful, and look what I did.']));
    if (!st.done && this.lit() === 3 && !this.gloam.awake && this.amber.position.distanceTo(pl) < 4) return say('Touch the amber', () => G.ui.hint('Orrin is asleep inside. Something above the core is watching you.', 5));
    return null;
  }
  get active() { return this.gloam.awake ? this.gloam : null; }
  update(dt) {
    const G = this.G; this.t += dt; if (G.level !== 'sun') { for (const c of this.courts) c.beams.forEach((b) => b.visible = false); return; }
    const st = G.state.sun; this.orrin.update?.(dt, G);
    // court beams
    for (const c of this.courts) {
      c.mirrors.forEach((m) => { const want = this.mirrorYaw(c, st.mirrors[c.k][m.i]); let d = want - m.ang; d = Math.atan2(Math.sin(d), Math.cos(d)); m.ang += d * Math.min(1, dt * 8); m.piv.rotation.y = m.ang; });
      const tr = this.trace(c); c.beams.forEach((b, i) => { if (i < tr.pts.length - 1) setBeam(b, v3.copy(tr.pts[i]).setY(tr.pts[i].y + BEAM_Y), tr.pts[i + 1].clone().setY(tr.pts[i + 1].y + BEAM_Y)); else b.visible = false; });
      if (tr.lit && !st.lamps[c.k]) { st.lamps[c.k] = 1; this.lampLook(c.k); sfx('heart'); sfx('chime'); rumble(0.7, 0.6, 400); burst(c.lamp.top, { n: 80, color: 0xffd060, speed: 8, life: 1.2, size: 0.6 });
        const n = this.lit(); G.ui.banner('a sun lamp burns', `${n} of 3`, n === 3 ? 'The shroud over the core is falling' : 'The core is still dark'); G.ui.objective(n === 3 ? 'Climb to the core and free Orrin' : `Light the three sun lamps &nbsp; ${n} / 3`, 12); if (n === 3) { this.dome.visible = false; sfx('thunder'); G.shake(0.5); } G.save(); }
      // the beam burns gloomlings standing in it
      if (Math.random() < dt * 4) for (const g of G.gloomlings) { if (g.dead || g.isle !== 'sun') continue; for (let i = 0; i < tr.pts.length - 1; i++) { const a = tr.pts[i], b = tr.pts[i + 1], dx = b.x - a.x, dz = b.z - a.z, L = dx * dx + dz * dz || 1, t = Math.max(0, Math.min(1, ((g.pos.x - a.x) * dx + (g.pos.z - a.z) * dz) / L)); if (Math.hypot(g.pos.x - a.x - dx * t, g.pos.z - a.z - dz * t) < 1.1) { g.damage(1, g.pos.clone().sub(v3.set(dx, 0, dz)), G, 4, true); break; } } }
    }
    // crown mirrors: lamp light comes in; a gust throws it onto the Gloam
    this.crown.forEach((c, k) => { const on = st.lamps[k] && !this.dark[k] && !st.done; c.aim = Math.max(0, c.aim - dt);
      if (on) setBeam(c.inBeam, this.lamps[k].top, c.top); else c.inBeam.visible = false;
      const gl = this.gloam, tgt = gl.awake && c.aim > 0 ? gl.pos : v3.set(this.core.x * 2 - this.lamps[k].top.x, c.top.y + 1, this.core.z * 2 - this.lamps[k].top.z);
      c.piv.lookAt(tgt); if (on && c.aim > 0 && gl.awake) { setBeam(c.outBeam, c.top, gl.pos); if (gl.open <= 0 && gl.shroud.visible) gl.expose(); } else c.outBeam.visible = false; });
    this.gloam.update(dt);
    this.amber.rotation.y += dt * 0.3; if (!st.done) this.amber.material.opacity = 0.45 + Math.sin(this.t * 2) * 0.05;
    const ks = this.keeper.model; this.keeper.update(dt, G); ks.visible = !!st.done; this.orrin.model.visible = !G.state.sunEnd;
    if (st.done && !st.given && !(this.sayT > 0) && !this.said && !(this.giveT > 0) && !G.camView && !G.ui.dialogueActive() && Math.hypot(G.player.pos.x - this.core.x, G.player.pos.z - this.core.z) < 14) this.sayT = 0.5; // came back to it later
    if (this.sayT > 0 && !G.ui.dialogueActive() && (this.sayT -= dt) <= 0) { if (st.given) G.story.scene(GIVEN, () => G.onSunRekindled?.()); else { this.said = true; G.story.scene(FREED, () => { G.ui.objective('Give the sun its light', 16); }); } }
    if (this.giveT > 0) { this.giveT -= dt; G.player.frozen = true; const a = G.player.pos, h = this.heart.pos; G.player.yaw = Math.atan2(h.x - a.x, h.z - a.z);
      for (let i = 0; i < 3; i++) { const d = 1.1 + Math.random() * 0.5, q = Math.random() * 6.283, p = v3.set(a.x + Math.cos(q) * 0.7, a.y + 0.6 + Math.random() * 1.4, a.z + Math.sin(q) * 0.7); spawn(p, { x: (h.x - p.x) / d, y: (h.y + 5 - p.y) / d, z: (h.z - p.z) / d }, { color: Math.random() < 0.5 ? 0xffe08a : 0xffb040, life: d, size: 0.5 }); }
      if (Math.floor(this.giveT * 4) !== Math.floor((this.giveT + dt) * 4)) sfx('spark'); if (this.giveT <= 0) { G.player.frozen = false; this.given(); } }
    if (st.given && this.sayT > 0 && !G.story.playing) { const a = G.player.pos, h = this.heart.pos, k = 5.5 - this.sayT, dx = a.x - h.x, dz = a.z - h.z, l = Math.hypot(dx, dz) || 1; this.view = true; G.camView = { pos: new THREE.Vector3(a.x + dx / l * (5 + k) + dz / l * 3, a.y + 2 + k * 0.7, a.z + dz / l * (5 + k) - dx / l * 3), at: new THREE.Vector3(h.x, h.y + 4, h.z) }; }
    else if (this.view) { this.view = false; if (!G.story.playing) G.camView = null; }
    if (this.burnT > 0) { this.burnT -= dt; if (Math.random() < dt * 30) spawn(v3.set(this.core.x + (Math.random() - 0.5) * 30, this.core.y + Math.random() * 3, this.core.z + (Math.random() - 0.5) * 30), { x: 0, y: 4, z: 0 }, { color: 0xffd060, life: 1.4, size: 0.6 }); }
  }
  rekindle() { // the shroud is off it. What is left is somebody old, still holding on; and Orrin, out of the amber
    const G = this.G; sfx('chime'); sfx('gust'); G.shake(0.6); rumble(0.8, 0.8, 700); burst(this.core.clone().setY(this.core.y + 4), { n: 120, color: 0x8a6ad0, speed: 9, life: 1.6, size: 0.7, up: 3 }); burst(this.core.clone().setY(this.core.y + 2), { n: 90, color: 0xffb040, speed: 7, life: 1.4, size: 0.6 });
    this.freed(true); G.save(); G.ui.banner('the shroud is gone', 'There was a person inside all along', ''); G.ui.objective('Go and see who it is', 6); this.sayT = 3;
  }
  give() { // the pieces go home, one after another, out of his pockets and into the heart of the sun
    const G = this.G; if (this.giveT > 0 || G.state.sun.given) return; this.giveT = 5; G.player.frozen = true; sfx('combo'); rumble(0.4, 0.8, 900); G.player.oneShot('Cheer', 3);
  }
  given() { const G = this.G, s = G.state; if (s.sun.given) return; s.sun.given = 1; sfx('heart'); sfx('fanfare'); G.shake(0.9); rumble(1, 1, 900); G.ui.flash(1, '#fff3d0'); this.burnT = 12; burst(this.heart.pos.clone().setY(this.core.y + 4), { n: 220, color: 0xffe0a0, speed: 14, life: 2, size: 0.8, up: 6 });
    this.freed(false); s.maxHp += 1; G.player.maxHp = s.maxHp; G.player.hp = s.maxHp; G.addMotes(100); G.save(); G.ui.banner('morning', 'The sun burns again', 'You gave it all back'); G.ui.objective('Morning', 5); this.sayT = 5.5; }
  freed(quiet) { this.amber.visible = false; this.dome.visible = false; if (this.G.state.sun.given || this.G.state.sunEnd) { this.heart.awake = true; this.heart.wave = 90; } this.heart.setProgress?.(3); this.crown.forEach((c) => { c.inBeam.visible = false; c.outBeam.visible = false; }); if (!quiet) this.G.player.play?.('Cheer', 0.2, true, 1); }
}

const KEEPER_AFTER = [['I\'ve cleaned the lamps twice today. I might do them again. I\'ve missed this.'], ['I sent the whole morning out today, every last bit of it. Then I sat down, and I realized I wasn\'t scared.', 'And the light came back again the next day. It always did. I\'d just forgotten.'], ['I still can\'t remember my own name. Orrin\'s been helping me try out new ones. I quite like Ansel.']];

// Galecrest's own rule: a gust at a bell in the sky throws you to it, and ringing it throws you on. Bells hang from kites all round the isle.
// Each one rung without touching the ground sounds a higher note, and the great bell over the middle only answers a tune (`NEED` bells long).
// Ring it and the isle wakes (`state.heart4`) with you high in the air, where something with wings has been listening. The vents still go up to
// the crests, so a fall never costs the whole climb. Some bells are muffled in gloom (fire), some swing, and a gloomwing will do for a bell.
import * as THREE from 'three';
import { mergeGeometries } from 'three/addons/utils/BufferGeometryUtils.js';
import { P, CRESTS } from './world.js';
import { patchLit } from './shaders.js';
import { glowSprite, burst, spawn } from './fx.js';
import { sfx, bell as note } from './audio.js';
import { rumble } from './input.js';
import { gloomMat } from './entities.js';
import { DPAD_DOWN } from './ui.js';
import { chunk } from './road.js';

const v = new THREE.Vector3(), w = new THREE.Vector3(), REACH = 25, ZIP = 40, NEED = 8, WAVE = 64;
const TUNE = [0, 2, 4, 7, 9, 12, 14, 16, 19, 21, 24, 26, 28, 31, 33, 36], KITE = [0xd8583a, 0xe8b03a, 0x4a9ad0, 0x6ab86a, 0xb070c8];
// offsets from the middle of the isle; m = muffled in gloom, s = swings that far. Each row runs from one resting place to the next.
const RUNS = [
  [[44, 7, -6], [32, 10, -18], [18, 11, -37], [1, 12.5, -39], [-12, 14, -32]],
  [[-31, 14, -34], [-21, 17, -48, 'm'], [-4, 19.5, -51], [11, 22, -42]],
  [[27, 22, -30], [41, 24, -19, 's', 5], [49, 26, -3], [50, 28, 13, 'm'], [42, 30, 27, 's', 4], [29, 32, 37]],
  [[3, 32, 46], [-14, 35, 44, 'm'], [-29, 38, 32], [-38, 41, 14, 's', 6], [-35, 44, -6], [-22, 47, -21, 'm'], [-4, 50, -27], [13, 53, -21, 's', 5], [19, 56, -4]],
];

export function makeBell(scene, mat, home, id, kind, amp) { // it swings from its kite
  const m = new THREE.Mesh(bellGeo(KITE[id % 5]), mat), obj = new THREE.Group(), glow = glowSprite(0xffe2a0, 1.6, 0.35); m.castShadow = true; m.userData.crisp = true; obj.position.copy(home).y += 6; obj.add(m); m.position.y = -6; glow.position.y = -6; obj.add(glow); scene.add(obj);
  return { id, home, pos: home.clone(), kind, amp, obj, m, glow, ring: 0, rung: false, ax: 0 };
}

export class Peal {
  constructor(G) {
    this.G = G; this.t = 0; this.stage = 0; this.S = G.state.peal || (G.state.peal = { clear: [], best: 0 }); this.chain = []; this.zip = null; this.aim = null; const c = this.c = P('gale', 0, 0); c.y = 8; this.bells = [];
    const mat = patchLit(new THREE.MeshLambertMaterial({ vertexColors: true, side: THREE.DoubleSide }));
    RUNS.forEach((run, r) => run.forEach(([x, y, z, kind, amp], i) => {
      const id = this.bells.length, b = makeBell(G.scene, mat, new THREE.Vector3(c.x + x, c.y + y, c.z + z), id, kind, amp); b.ax = Math.atan2(-x, z); const holder = b.obj; if (kind === 'm' && !this.S.clear.includes(id)) { b.muff = new THREE.Mesh(muffGeo(), gloomMat()); b.muff.position.y = -6.2; b.muff.userData.crisp = true; holder.add(b.muff); } this.bells.push(b); }));
    // the great bell, slung under a floating rock
    { const at = this.at = new THREE.Vector3(c.x, c.y + 62, c.z), g = new THREE.Group(); g.position.copy(at); const rock = new THREE.Mesh(new THREE.IcosahedronGeometry(7, 3), patchLit(new THREE.MeshLambertMaterial({ color: 0x8a8794, flatShading: true }))); { const p = rock.geometry.attributes.position; for (let i = 0; i < p.count; i++) { v.fromBufferAttribute(p, i); const k = 1 + Math.sin(v.x * 1.1 + v.y * 0.7) * 0.12 + Math.sin(v.z * 1.7 - v.x) * 0.1; p.setXYZ(i, v.x * k * 1.2, v.y > 0 ? v.y * 0.45 : v.y * k * 0.8, v.z * k * 1.2); } rock.geometry.computeVertexNormals(); } rock.position.y = 11; rock.castShadow = true; g.add(rock);
      this.big = new THREE.Group(); this.big.position.y = 6; const bm = new THREE.Mesh(bigGeo(), mat); bm.castShadow = true; bm.userData.crisp = true; this.big.add(bm); g.add(this.big); this.piece = chunk(1.5, 11); this.piece.userData.global = false; this.piece.position.y = -8.6; this.big.add(this.piece); this.halo = glowSprite(0xffd890, 13, 0.4); g.add(this.halo); G.scene.add(g);
      this.great = { great: true, pos: at, ring: 0, obj: g }; }
    if (G.state.heart4) this.settle();
  }
  get taken() { return this.stage > 0 || !!this.G.state.heart4; }
  get set() { const G = this.G; return G.level === 'gale' ? this : G.level === 'hush' ? G.hush.belfry : G.level === 'shell' ? G.dawn?.belfry || null : null; } // the bells in reach: Galecrest's, or the ones on Hushpeak (hush.js)
  get busy() { return this.stage === 1 || this.stage === 2 || this.t - (this.landT ?? -99) < 6; }
  get T() { return this.at; } get after() { return 'Fly'; }
  settle() { this.stage = 3; this.piece.visible = false; for (const b of this.bells) if (b.muff) { b.obj.remove(b.muff); b.muff = null; } }

  // ---- hooks ----
  fireAt(pos, r) { if (this.G.level !== 'gale') return false; for (const b of this.bells) if (b.muff && b.pos.distanceTo(pos) < 1.4 + r) { this.clear(b); return true; } return false; }
  waterAt() { return false; } gust() {} solidHit() { return false; } interact() { return null; }
  targets(consider, wantFire) { if (!wantFire || this.G.level !== 'gale') return; for (const b of this.bells) if (b.muff) consider(b.pos.clone(), this.G.player.grounded ? 0.3 : 1.5); }
  clear(b) { b.obj.remove(b.muff); b.muff = null; this.S.clear.push(b.id); sfx('ember'); note(TUNE[3] - 12, 0.7); burst(b.pos, { n: 40, color: 0xb98cff, speed: 7, life: 0.8, size: 0.5 }); this.G.save(); }
  blocked(a, q) { for (const c of CRESTS) { const x = this.c.x + c.lx, z = this.c.z + c.lz, top = this.c.y + c.y; for (let k = 0.15; k < 0.95; k += 0.1) { const y = a.y + (q.y - a.y) * k; if (y < top && y > top - 5 && Math.hypot(a.x + (q.x - a.x) * k - x, a.z + (q.z - a.z) * k - z) < c.R) return true; } } return false; }
  pick(input) { // the bell you mean: the way the stick points, or else the way you look
    const G = this.G, pl = G.player, p = w.copy(pl.pos).setY(pl.pos.y + 1), yaw = G.cam.yaw, mx = input?.moveX || 0, my = input?.moveY || 0, st = Math.hypot(mx, my) > 0.35; let fx = -Math.sin(yaw), fz = -Math.cos(yaw);
    if (st) { const h = Math.hypot(mx, my), a = -Math.sin(yaw) * -my + Math.cos(yaw) * mx, b = -Math.cos(yaw) * -my - Math.sin(yaw) * mx; fx = a / h; fz = b / h; }
    let best = null, bs = 1e9; const see = (b, pos) => { const dx = pos.x - p.x, dz = pos.z - p.z, h = Math.hypot(dx, dz), d = Math.hypot(h, pos.y - p.y); if (d > REACH || d < 1.5 || pos.y < p.y - 9) return; const cs = h < 2 ? 0.7 : (dx * fx + dz * fz) / h; if (cs < 0.35) return; const s = d * 0.5 + (1 - cs) * 26 + (this.chain.includes(b) ? 40 : 0) - Math.min(4, pos.y - p.y) * 0.8; if (s < bs && !this.blocked(p, pos)) { bs = s; best = b; } };
    const set = this.set; for (const b of set.bells) if (!b.muff && b.ring < 0.6) see(b, b.pos); if (set.great && (set !== this || this.stage === 0 || this.stage === 3)) see(set.great, set.great.pos.clone().setY(set.great.pos.y - 1.5));
    if (!pl.grounded) for (const g of G.gloomlings) if (!g.dead && g.hover && g.isle === G.level) see(g, g.pos);
    return best;
  }
  wants() { // something at your feet wants the wind more than a bell does: a boulder, a pinwheel, the harp, a mill
    const G = this.G, p = G.player.pos, yaw = G.cam.yaw, fx = -Math.sin(yaw), fz = -Math.cos(yaw), at = (q, r, k) => { const dx = q.x - p.x, dz = q.z - p.z, d = Math.hypot(dx, dz); return d < r && Math.abs((q.y ?? p.y) - p.y) < 5 && (d < 2 || (dx * fx + dz * fz) / d > k); };
    return G.quests.boulders.some((b) => at(b.pos, 7, 0.6)) || G.quests.charges.some((c) => c.kind === 'wind' && !c.group.done && !c.lit && at(c.pos, 9, 0.6)) || (G.wonders?.chimes || []).some((c) => at(c.pos, 9, 0.85)) || G.mills.some((m) => at({ x: m.x, z: m.z }, 9, 0.6));
  }
  fling() { // a gust, when a bell is there to take it
    const G = this.G, pl = G.player; if (!this.set || G.ray?.riding || G.hang || this.stage === 2) return false; const b = this.aim; if (!b || b.dead) return false; if (pl.grounded && G.spells.aim(11, false)) return false; // something nearer wants the wind
    this.zip = { b, t: 0 }; G.hang = this; this.last = null; pl.gliding = false; sfx('gust'); rumble(0.3, 0.5, 120); burst(pl.pos, { n: 26, color: 0xcff6ff, speed: 7, life: 0.5, size: 0.45, flat: true }); return true;
  }
  drop(vy, k) { const G = this.G, pl = G.player; this.zip = null; if (G.hang === this) G.hang = null; pl.model.rotation.set(0, 0, 0); Object.assign(pl, { grounded: false, standingOn: null, launched: true, jumpsUsed: 0, doubled: false, airDodges: 0, airDodged: false, gustJumped: false, airT: 0.05, coyote: 0, jumpBuf: 0, longJ: false }); pl.vel.y = vy; pl.vel.x *= k; pl.vel.z *= k; pl.flingV = Math.hypot(pl.vel.x, pl.vel.z); }
  swing(dt, input, cam) {
    const G = this.G, pl = G.player, z = this.zip, none = { ...input, pressed: {} }; if (!z || !this.set || (this.last && pl.pos.distanceTo(this.last) > 4) || z.b.dead) { this.zip = null; G.hang = null; pl.update(dt, input, cam.yaw, G); return; }
    z.t += dt; const b = z.b, to = v.copy(b.pos); to.y -= b.great ? 2.5 : 1.2; to.sub(pl.pos); const d = to.length(), sp = ZIP * Math.min(1, 0.5 + z.t * 3); to.divideScalar(d || 1); pl.vel.copy(to).multiplyScalar(sp); pl.yaw = Math.atan2(to.x, to.z);
    if (input.pressed.dodge || input.pressed.jump || z.t > 1.6) { this.drop(9, 0.4); pl.update(dt, none, cam.yaw, G); return; }
    if (d < sp * dt + (b.great ? 5.5 : 0.5)) { this.strike(b); pl.update(dt, none, cam.yaw, G); return; }
    pl.pos.addScaledVector(to, sp * dt); this.last = pl.pos.clone(); pl.hangPose(dt, G, 0.9 - to.y * 0.6, 0); pl.coyote = 0;
    for (let i = 0; i < 2; i++) spawn(w.copy(pl.pos).setY(pl.pos.y + Math.random() * 1.4), { x: -to.x * 6, y: -to.y * 6, z: -to.z * 6 }, { color: 0xcff6ff, life: 0.45, size: 0.35, drag: 2 });
  }
  strike(b) {
    const G = this.G, pl = G.player; if (!this.chain.includes(b)) this.chain.push(b); const n = this.chain.length; this.S.best = Math.max(this.S.best, n - (b.great ? 1 : 0)); G.spells.cd.gale = 0.08; b.ring = 1; rumble(0.4, 0.6, 140);
    const set = this.set; if (b.great) { if (set.hit) set.hit(n - 1); else this.answer(n - 1); return; }
    if (b.hover) { b.damage(2, pl.pos, G, 6, true); note(TUNE[Math.min(n - 1, 15)]); burst(b.pos, { n: 26, color: 0xb98cff, speed: 7, life: 0.6, size: 0.45 }); }
    else { note(TUNE[Math.min(n - 1, 15)]); if (n > 3) note(TUNE[Math.min(n - 1, 15)] - 12, 0.5); b.swingT = 1; burst(b.pos, { n: 18 + n * 4, color: n >= NEED ? 0xffe08a : 0xdffaff, speed: 6 + n * 0.5, life: 0.8, size: 0.4 }); if (!b.rung) { b.rung = true; G.motes.add(w.copy(b.pos).setY(b.pos.y - 1), false); } }
    const nx = b.hover ? null : set.bells[b.id + 1] || set.great; if (nx) { const p = nx.pos, l = Math.hypot(p.x - pl.pos.x, p.z - pl.pos.z) || 1; this.look = Math.atan2(p.x - pl.pos.x, p.z - pl.pos.z) - Math.PI; this.lookT = 0.8; pl.vel.set((p.x - pl.pos.x) / l * 7, 0, (p.z - pl.pos.z) / l * 7); } else pl.vel.multiplyScalar(0.25); this.drop(13.5, 1);
  }
  answer(n) { // the great bell: it only rings for a whole tune
    const G = this.G, pl = G.player, out = v.set(pl.pos.x - this.at.x, 0, pl.pos.z - this.at.z); if (out.length() < 0.5) out.set(1, 0, 0); out.normalize();
    if (this.stage === 3) { note(-12, 1.5); note(0, 1); note(7, 0.8); this.great.ring = 1; pl.vel.copy(out).multiplyScalar(10); this.drop(24, 1); burst(this.at, { n: 60, color: 0xffe08a, speed: 12, life: 1.2, size: 0.6 }); return; }
    if (n < NEED) { note(-24, 0.8); this.great.ring = 0.25; pl.vel.copy(out).multiplyScalar(12); this.drop(11, 1); G.ui.hint('The great bell only hums. Ring more bells in a row before you reach it.', 5); return; }
    this.stage = 2; this.w = 0; const h = G.heart4, S = G.state; h.awake = true; S.chimes = [1, 1, 1]; h.setProgress(3); S.heart4 = true; for (const k of [-24, -12, 0, 4, 7, 12]) note(k, 1.4); sfx('heart'); G.ui.flash(0.7, '#fff2c8'); G.shake(0.6); rumble(1, 1, 700); burst(this.at, { n: 160, color: 0xffe08a, speed: 20, life: 1.8, size: 0.8 });
    this.piece.visible = false; G.road.holding = true; pl.vel.copy(out).multiplyScalar(13); this.drop(27, 1); for (const b of this.bells) { if (b.muff) this.clear(b); b.swingT = 1.6; } G.save();
  }

  update(dt) {
    const G = this.G, pl = G.player, p = pl.pos; const set = this.set; if (!set) { if (this.zip) { this.zip = null; if (G.hang === this) G.hang = null; } return; } this.t += dt; const t = this.t;
    if (this.stage === 0 && G.state.heart4 && !G.cut) this.settle();
    if (pl.grounded && !this.zip && this.chain.length) { if (this.chain.length > 3 && this.stage !== 2) sfx('pop'); this.chain.length = 0; }
    if (this.lookT > 0) { this.lookT -= dt; if (Math.abs(G.input?.lookX || 0) < 0.2) { let a = this.look - G.cam.yaw; a = Math.atan2(Math.sin(a), Math.cos(a)); G.cam.yaw += a * Math.min(1, dt * 6); } }
    this.aim = this.zip || G.ray?.riding || (pl.grounded && this.wants()) ? null : this.pick(G.input);
    for (const b of set.bells) { b.ring = Math.max(0, b.ring - dt * 0.9); b.swingT = Math.max(0, (b.swingT || 0) - dt * 0.5); const sway = b.kind === 's' ? Math.asin(b.amp / 12) * Math.sin(t * 1.25 + b.id) : 0, o = b.obj; o.position.copy(b.home).y += 6 + Math.sin(t * 0.9 + b.id) * 0.35; if (b.kind === 's') { o.position.x += Math.cos(b.ax) * b.amp * Math.sin(t * 1.25 + b.id); o.position.z += Math.sin(b.ax) * b.amp * Math.sin(t * 1.25 + b.id); }
      o.rotation.set(Math.sin(t * 0.8 + b.id) * 0.05, 0, sway * 0.4 + Math.sin(t * 13) * 0.35 * b.swingT); b.pos.copy(o.position).y -= 6; b.m.rotation.y = b.id * 1.3 + Math.sin(t * 0.5 + b.id) * 0.3; const on = this.aim === b, k = this.chain.includes(b); b.glow.scale.setScalar(on ? 5.5 + Math.sin(t * 9) * 0.8 : k ? 4 : 1.6); b.glow.material.opacity = on ? 0.95 : k ? 0.7 : 0.3; if (b.muff) b.muff.rotation.y = t * 0.6; }
    if (set !== this) return; const gb = this.great; gb.ring = Math.max(0, gb.ring - dt * (this.stage === 2 ? 0.12 : 0.5)); this.big.rotation.z = Math.sin(t * 3.2) * 0.45 * gb.ring + Math.sin(t * 0.6) * 0.02; this.halo.scale.setScalar(this.aim === gb ? 18 + Math.sin(t * 9) * 2 : 10 + this.chain.length * 0.8); this.halo.material.opacity = this.aim === gb ? 0.9 : Math.min(0.85, 0.25 + this.chain.length * 0.07);
    if (this.stage === 2) { const h = G.heart4; this.w += dt; const k = Math.min(1, this.w / 7); h.wave = WAVE * (1 - (1 - k) ** 2) * (k < 1 ? 1.25 : 1); for (const g of G.gloomlings) if (!g.dead && g.isle === 'gale' && !g.chief && (k === 1 || g.pos.distanceTo(h.pos) < h.wave)) g.die(G, true);
      if (!this.caught && pl.vel.y < -4 && !G.ray.riding && G.ray.mode !== 'come') { this.caught = true; if (!G.state.ray) { G.state.ray = 1; G.ui.banner('a friend of the wind', 'Loft the skyray', 'It came to see who was making all that noise'); setTimeout(() => G.ui.hint(`${DPAD_DOWN} calls Loft, wherever you are.`, 8), 5000); } const r = G.ray; r.yaw = pl.yaw; r.from.set(p.x - Math.sin(pl.yaw) * 20, p.y - 16, p.z - Math.cos(pl.yaw) * 20); r.stam = 1; r.mode = 'come'; r.t = 0; sfx('wisp'); G.save(); }
      if (k === 1 && pl.grounded && !G.ray.riding) { this.stage = 3; this.landT = t; h.wave = WAVE; pl.oneShot('Cheer', 1.6); sfx('fanfare'); G.onGalecrestAwake(); } }
  }
}
const paint = (g, c, f) => { g = g.index ? g.toNonIndexed() : g; const n = g.attributes.position.count, a = new Float32Array(n * 3), k = new THREE.Color(c), q = new THREE.Color(); for (let i = 0; i < n; i++) { q.copy(k); if (f) q.multiplyScalar(f(g.attributes.position.getX(i), g.attributes.position.getY(i))); a.set([q.r, q.g, q.b], i * 3); } g.setAttribute('color', new THREE.BufferAttribute(a, 3)); g.deleteAttribute('uv'); return g; };
const profile = (k) => new THREE.LatheGeometry([[0.05, 0.62], [0.24, 0.6], [0.34, 0.45], [0.4, 0.1], [0.5, -0.25], [0.72, -0.55], [0.76, -0.68], [0.66, -0.66], [0.5, -0.35]].map(([x, y]) => new THREE.Vector2(x * k, y * k)), 20);
function bellGeo(col) { // kite, line and bell in one; the kite is 6 above the bell
  const kite = new THREE.BufferGeometry(); kite.setAttribute('position', new THREE.Float32BufferAttribute([0, 1.7, 0, -1.2, 0.3, 0.1, 0, 0, 0.4, 0, 1.7, 0, 0, 0, 0.4, 1.2, 0.3, 0.1, -1.2, 0.3, 0.1, 0, -1.9, 0, 0, 0, 0.4, 0, 0, 0.4, 0, -1.9, 0, 1.2, 0.3, 0.1], 3)); kite.setAttribute('uv', new THREE.Float32BufferAttribute(new Array(24).fill(0), 2)); kite.computeVertexNormals(); kite.rotateX(-0.5); kite.translate(0, 6.2, 0);
  const parts = [paint(kite, col, (x) => (x > 0.01 ? 1.15 : x < -0.01 ? 0.85 : 1)), paint(new THREE.CylinderGeometry(0.035, 0.035, 5.5, 5).translate(0, 3.3, 0), 0x6a5030), paint(profile(1.25), 0xc89a48), paint(new THREE.SphereGeometry(0.2, 10, 8).translate(0, -0.85, 0), 0x7a5a28)];
  for (let i = 0; i < 4; i++) parts.push(paint(new THREE.ConeGeometry(0.22, 0.5, 4).rotateZ(i % 2 ? 1.57 : -1.57).translate(0.3 * Math.sin(i * 1.7), 3.9 - i * 0.55, -0.9 - i * 0.1), col)); return mergeGeometries(parts); }
function bigGeo() { return mergeGeometries([paint(profile(5).translate(0, -5.5, 0), 0xd0a040), paint(new THREE.SphereGeometry(0.9, 16, 12).translate(0, -9.2, 0), 0x7a5a28), paint(new THREE.CylinderGeometry(0.25, 0.25, 5, 8), 0x5a4a3a), paint(new THREE.TorusGeometry(2.05, 0.2, 8, 28).rotateX(Math.PI / 2).translate(0, -5.2, 0), 0x9a6a28)]); }
function muffGeo() { const g = new THREE.IcosahedronGeometry(1.35, 3), p = g.attributes.position; for (let i = 0; i < p.count; i++) { v.fromBufferAttribute(p, i); const k = 1 + Math.max(0, Math.sin(v.x * 5) * Math.sin(v.y * 4 + 1) * Math.sin(v.z * 5)) * 0.7; p.setXYZ(i, v.x * k, v.y * k, v.z * k); } g.computeVertexNormals(); return g; }

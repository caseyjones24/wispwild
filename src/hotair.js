// Emberfall's own rule: fire makes hot air, and hot air makes you fly. Haystacks burn and lift you, bigger ones higher; they can be
// lit from the air, so you go from fire to fire. Gloomlings stamp fires out, but one that lunges into a haystack sets it alight and goes
// up with it. The isle's last flame burns on top of the tower: take it, jump, and the colour spreads out under you as you glide. That
// wakes the heart (`state.heart`). From then on every haystack burns for good. No state of its own: awake or not is all there is.
import * as THREE from 'three';
import { P, groundAt } from './world.js';
import { patchLit } from './shaders.js';
import { glowSprite, burst, spawn, lightBeam } from './fx.js';
import { sfx } from './audio.js';
import { input, rumble } from './input.js';
import { placeNew } from './levels.js';
import { Brazier } from './entities.js';
import { chunk } from './road.js';

const v = new THREE.Vector3(), SIZE = { s: { r: 1.4, h: 1.7, lift: 3, v: 13, burn: 14 }, m: { r: 2, h: 2.6, lift: 3.7, v: 15, burn: 18 }, l: { r: 2.7, h: 3.8, lift: 4.6, v: 18, burn: 24 } };
// world offsets from the middle of Emberfall: x east, z south. rise: how high above its foot a stack carries you
const STACKS = [
  { x: 0, z: 58, size: 's', rise: 11 },    // the first one, on the path in
  { x: 0, z: 24, size: 'm', rise: 18 },
  { x: 30, z: -8, size: 'l', rise: 28 },   // east meadow
  { x: -38, z: -8, size: 'm', rise: 18 },  // on the hill
  { x: 0, z: -32, size: 's', rise: 15 },   // the tower's foot
  { x: 35.2, z: -48, size: 'm', rise: 27, thorns: true }, // inside the ring of thorns: burn them and it catches
];
const BASKETS = [{ x: -8, z: -16, y: 9, rise: 22 }, { x: 19, z: -25, y: 19, rise: 30 }]; // up on poles: the flyer's way
const FOES = [[-7, 40], [-4, 37], [-8, 17], [22, 2], [25, 4], [23, -2], [-9, -34], [-5, -32]]; /* in twos and threes */
const WAVE = 96, TOWER = { x: 8, z: -44, r: 5, h: 45 }, LEDGES = [{ a: 2.2, y: 12 }, { a: 4.0, y: 23 }, { a: 5.8, y: 34 }];

export class HotAir {
  constructor(G) {
    this.G = G; this.t = 0; this.stage = 0; this.stacks = []; this.lit = 0; const s = G.scene, c = P('main', 0, 0), at = (x, z, up = 0) => { const y = groundAt(c.x + x, c.z + z, 60); return new THREE.Vector3(c.x + x, y + up, c.z + z); };
    this.straw = new THREE.MeshLambertMaterial({ color: 0xe0b448, emissive: 0x4a3208 }); /* not patched: straw keeps its gold while the island is grey, so the thing to play with stands out */ this.stone = patchLit(new THREE.MeshLambertMaterial({ color: 0x9a9098 })); this.wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x6e4c32 }));
    // some of the isle's gloomlings keep watch by the haystacks
    this.foes = G.gloomlings.filter((g) => g.isle === 'main' && !g.chief); this.foes.forEach((g, i) => { if (FOES[i]) { g.pos.copy(at(...FOES[i])); g.home.copy(g.pos); } });

    for (const o of STACKS) this.stack(at(o.x, o.z), o.size, o.rise, true).thorns = !!o.thorns;
    this.stack(P('perch', 0, 0), 'm', 28, true); // the far perch: a long glide home
    // a step of rock past the first stack: the first thing the hot air is good for
    { const q = at(13, 47), h = 7.5; const m = new THREE.Mesh(new THREE.CylinderGeometry(4, 4.6, h + 2, 12), this.stone); m.position.set(q.x, q.y + h / 2 - 1, q.z); m.userData.look = 'crag'; this.add(m); G.platforms.push({ x: q.x, z: q.z, r: 4, top: q.y + h, bottom: q.y - 2, solid: true }); for (let i = 0; i < 6; i++) { const k = G.motes.add(v.set(q.x + Math.cos(i) * 2.2, q.y + h + 1.1, q.z + Math.sin(i) * 2.2)); if (G.state.motesTaken[k]) G.motes.kill(k); } }
    for (const o of BASKETS) { const q = at(o.x, o.z), h = o.y; const pole = new THREE.Mesh(new THREE.CylinderGeometry(0.22, 0.38, h, 7), this.wood); pole.position.set(q.x, q.y + h / 2, q.z); this.add(pole); const pan = new THREE.Mesh(new THREE.CylinderGeometry(1.7, 1.1, 0.8, 12), this.wood); pan.position.set(q.x, q.y + h - 0.3, q.z); this.add(pan); this.stack(new THREE.Vector3(q.x, q.y + h, q.z), 's', o.rise, false); }
    // the tower
    const T = this.T = at(TOWER.x, TOWER.z), top = this.top = T.y + TOWER.h;
    { const m = new THREE.Mesh(new THREE.CylinderGeometry(TOWER.r, TOWER.r + 0.8, TOWER.h + 3, 20), this.stone); m.position.set(T.x, T.y + TOWER.h / 2 - 1.5, T.z); m.userData.look = 'brick'; this.add(m); G.platforms.push({ x: T.x, z: T.z, r: TOWER.r + 0.2, top, bottom: T.y - 3, solid: true }); }
    for (const l of LEDGES) { const x = T.x + Math.cos(l.a) * 7.8, z = T.z + Math.sin(l.a) * 7.8, y = T.y + l.y; const m = new THREE.Mesh(new THREE.CylinderGeometry(3.6, 2.6, 1.1, 14), this.stone); m.position.set(x, y - 0.55, z); this.add(m); G.platforms.push({ x, z, r: 3.6, top: y, bottom: y - 0.4, solid: true }); this.stack(new THREE.Vector3(x + Math.cos(l.a) * 1.4, y, z + Math.sin(l.a) * 1.4), 's', 15, false, 0.75); }
    this.flame = new Brazier(90, new THREE.Vector3(T.x, top, T.z), s); this.flame.light(G, true); this.flame.beacon.visible = false; G.allLamps.push(this.flame);
    this.beam = lightBeam(0xffb050, 60, 2.2); this.beam.position.set(T.x, top, T.z); this.beam.material.uniforms.uA.value = 2; s.add(this.beam);
    this.carry = glowSprite(0xffc060, 0.01, 0.9); this.carry.userData.global = true; this.carry.visible = false; s.add(this.carry); this.rock = chunk(0.42, 5); this.rock.position.set(T.x, top + 1.75, T.z); this.rock.visible = !G.state.heart; s.add(this.rock); // the piece of the sun Bram is minding
    if (G.state.heart) this.settle();
  }
  settle() { this.stage = 3; this.w = 1; this.beam.visible = false; for (const q of this.stacks) if (q.lv === 'main') { q.ever = true; q.on = true; q.t = q.burn; } } // the isle is awake: everything burns for good
  get busy() { return this.stage === 2 || this.t - (this.landT ?? -99) < 6; } // the flight and its ending belong to the flame: missions and their chief wait
  get taken() { return this.stage > 0 || !!this.G.state.heart; }
  add(m) { m.castShadow = m.receiveShadow = true; this.G.scene.add(m); return m; }
  stack(pos, size, rise, ground, k = 1) {
    const S = SIZE[size], r = S.r * k, h = S.h * k, g = new THREE.Group(); g.position.copy(pos);
    const body = new THREE.Mesh(new THREE.CylinderGeometry(r * 0.86, r, h * 0.62, 14), this.straw); body.position.y = h * 0.31; const cap = new THREE.Mesh(new THREE.ConeGeometry(r * 0.94, h * 0.42, 14), this.straw); cap.position.y = h * 0.82;
    for (const m of [body, cap]) { m.userData.look = 'straw'; m.castShadow = m.receiveShadow = true; g.add(m); }
    const band = new THREE.Mesh(new THREE.TorusGeometry(r * 0.96, 0.07, 5, 20), this.wood); band.rotation.x = Math.PI / 2; band.position.y = h * 0.32; g.add(band);
    const flame = glowSprite(0xffa040, 0.01, 1); flame.position.y = h; g.add(flame); const halo = glowSprite(0xff7a20, 0.01, 0.6); halo.position.y = h * 0.8; g.add(halo); const col = lightBeam(0xff9a40, rise, S.lift * 0.95); col.visible = false; g.add(col); this.G.scene.add(g);
    const pf = { x: pos.x, z: pos.z, r: r * 0.95, top: pos.y + h * 0.85, bottom: pos.y - 0.5, solid: true }; if (ground) pf.base = pos.y; this.G.platforms.push(pf);
    const q = { pos: pos.clone(), top: pos.clone().setY(pos.y + h * 0.6), r, h, lift: S.lift, v: S.v, burn: S.burn, rise, ground, flame, halo, col, t: 0, on: false, stamp: 0, lv: 'main' }; this.stacks.push(q); return q;
  }
  ignite(q, how) {
    const was = q.on; q.on = true; q.t = q.burn; q.stamp = 0; if (was) return; this.lit++; sfx('burn'); sfx('gust', 0.5); rumble(0.4, 0.5, 160); if (how === 'foe') this.G.shake(0.3);
    burst(q.top, { n: 30 + q.r * 14, color: 0xffa040, speed: 6 + q.r * 2, life: 0.9, size: 0.6, up: 6 });
  }
  out(q, stamped) { q.on = false; q.stamp = 0; if (q.foe) { q.foe.errand = null; q.foe = null; } sfx('thud', stamped ? 1 : 0.3); burst(q.top, { n: stamped ? 30 : 12, color: 0x8a8a9a, speed: 3, life: 0.9, size: 0.6, up: 2 }); }

  // ---- hooks the spells call ----
  fireAt(pos, r) { const lv = this.G.level; let hit = false; for (const q of this.stacks) if (q.lv === lv && !(lv === 'hush' && this.G.hush.night) && !q.on && Math.hypot(q.pos.x - pos.x, q.pos.z - pos.z) < q.r + r + 0.5 && pos.y > q.pos.y - 0.6 - r && pos.y < q.pos.y + q.h + r + 0.5) { this.ignite(q); hit = true; } return hit; }
  waterAt() { return false; } solidHit() { return false; } interact() { return null; } gust() {}
  targets(consider, wantFire) { if (wantFire) for (const q of this.stacks) if (q.lv === this.G.level && !q.on) consider(q.top, 0.12); }

  update(dt) {
    const G = this.G; if (G.level !== 'main' && G.level !== 'hush') return; const pl = G.player, p = pl.pos; this.t += dt; if (G.level === 'main') this.flame.update(dt, G); if (G.state.heart && this.stage !== 2) this.rock.visible = false; this.rock.userData.rock.rotation.y += dt * 0.8; if (this.stage === 0 && G.state.heart && !G.cut) this.settle(); // an older save, woken at the heartstone
    for (const q of this.stacks) { if (q.lv !== G.level) continue; // the arena on Hushpeak has three of its own (hush.js)
      if (q.thorns && !q.on && G.brambles.some((b) => b.state === 1 && !b.group && Math.hypot(b.pos.x - q.pos.x, b.pos.z - q.pos.z) < 6)) this.ignite(q);
      if (!q.on) { if (q.col.visible) { q.col.visible = false; q.flame.scale.setScalar(0.01); q.halo.scale.setScalar(0.01); } continue; }
      if (!q.ever && (q.t -= dt) <= 0) { this.out(q); continue; }
      const k = q.ever ? 1 : Math.min(1, q.t / 3), f = (1 + Math.sin(this.t * 12 + q.pos.x) * 0.12) * (0.55 + 0.45 * k); q.flame.scale.set(q.r * 3.4 * f, q.r * 5.2 * f, 1); q.halo.scale.setScalar(q.r * 7 * f); q.col.visible = true; q.col.material.uniforms.uA.value = 1.5 * k;
      const far = Math.hypot(p.x - q.pos.x, p.z - q.pos.z); if (far > (q.ever ? 70 : 110)) continue;
      for (let i = 0; i < 2; i++) if (Math.random() < dt * (q.ever ? 16 : 40)) spawn(v.set(q.pos.x + (Math.random() - 0.5) * q.r * 1.8, q.pos.y + q.h * (0.3 + Math.random() * 0.6), q.pos.z + (Math.random() - 0.5) * q.r * 1.8), { x: 0, y: 4 + Math.random() * 3, z: 0 }, { color: Math.random() < 0.5 ? 0xff6a1a : 0xffc050, life: 0.7, size: 0.7 + q.r * 0.35 });
      // the column shows how high it goes: sparks all the way up, thinning in the last seconds
      for (let i = Math.random() < dt * (q.ever ? 45 : 90) * (0.25 + 0.75 * k) ? 2 : 0; i > 0; i--) { const a = Math.random() * 6.283, r = Math.random() * q.lift * 0.8; spawn(v.set(q.pos.x + Math.cos(a) * r, q.pos.y + q.h * 0.5 + Math.random() * (q.rise - 3), q.pos.z + Math.sin(a) * r), { x: -Math.sin(a) * 1.4, y: q.v * 0.6, z: Math.cos(a) * 1.4 }, { color: Math.random() < 0.5 ? 0xff9a3a : 0xffd890, life: 0.8, size: 0.42, drag: 0.3 }); }
      if (far < q.lift && p.y > q.pos.y - 0.6 && p.y < q.pos.y + q.rise && !pl.pound && !(q.ever && (pl.grounded || !input.held.jump))) /* once the isle is awake it carries you only while you hold A: walking past is just walking */ { pl.lift = Math.max(pl.lift, q.v); pl.airDodged = false; pl.airDodges = 0; pl.gustJumped = false; pl.longJ = false; if (pl.grounded) { pl.vel.y = 9; pl.grounded = false; pl.standingOn = null; pl.airT = 0.13; sfx('glide'); } pl.launched = true; }
    }
    if (G.level === 'main') { this.foesUpdate(dt); this.finish(dt); }
  }
  foesUpdate(dt) {
    const G = this.G;
    for (const g of this.foes) {
      if (g.rocket !== undefined) { if (g.dead) continue; g.rocket -= dt; for (let i = 0; i < 3; i++) spawn(g.pos, { x: (Math.random() - 0.5) * 3, y: -2, z: (Math.random() - 0.5) * 3 }, { color: i ? 0xffa040 : 0xffe090, life: 0.6, size: 0.6 }); g.obj.rotation.x += dt * 16; if (g.rocket <= 0) { g.reward = 5; g.die(G, false); } continue; }
      if (g.dead || g.frozen > 0) continue;
      // tumbling into a stack: the glow in it is fire enough
      if (g.mode === 'lunge' || (g.mode === 'down' && g.lunge.length() > 0.6) || (g.air && g.stun > 0)) for (const q of this.stacks) if (q.ground && Math.hypot(g.pos.x - q.pos.x, g.pos.z - q.pos.z) < q.r + 1.3 && g.pos.y < q.pos.y + q.h + 0.6) {
        this.ignite(q, 'foe'); g.letGo(G); g.mode = 'roam'; g.errand = null; g.air = true; g.stun = 9; g.vel.set(0, 24, 0); g.pos.x = q.pos.x; g.pos.z = q.pos.z; g.pos.y = q.pos.y + q.h; g.rocket = 0.8; sfx('pop'); break; }
    }
    for (const q of this.stacks) { // a fire on the ground draws one foe, who jumps on it until it is out
      if (!q.on || !q.ground || q.ever) continue;
      if (q.foe && (q.foe.dead || q.foe.stun > 0 || q.foe.errand !== q || q.foe.rocket !== undefined)) { q.foe.errand = null; q.foe = null; q.stamp = 0; }
      if (!q.foe && q.burn - q.t > 1.5) { let best = null, bd = 17; for (const g of this.foes) { if (g.dead || g.errand || g.stun > 0 || g.air || g.rocket !== undefined || G.gloomTurn === g || g.mode === 'down') continue; const d = Math.hypot(g.pos.x - q.pos.x, g.pos.z - q.pos.z); if (d < bd) { bd = d; best = g; } } if (best) { q.foe = best; best.errand = q; best.hopT = 0.35; } }
      const g = q.foe; if (g && Math.hypot(g.pos.x - q.pos.x, g.pos.z - q.pos.z) < q.r + 1.5) { const was = q.stamp; q.stamp += dt; if (Math.floor(was / 0.4) !== Math.floor(q.stamp / 0.4)) { g.hopT = 0.35; sfx('thud', 0.5); burst(v.set(q.pos.x, q.pos.y + 0.5, q.pos.z), { n: 8, color: 0x9a9aa8, speed: 3, life: 0.6, size: 0.5, up: 1 }); } if (q.stamp > 2) this.out(q, true); }
    }
  }
  finish(dt) {
    const G = this.G, S = G.state, pl = G.player, p = pl.pos, T = this.T, h = G.heart;
    if (this.stage === 3) return;
    if (this.stage === 0) {
      if (S.heart || Math.hypot(p.x - T.x, p.z - T.z) > 3.4 || p.y < this.top - 0.6 || p.y > this.top + 4 || !pl.grounded) return;
      const b = G.kin?.a.main; if (b && !b.free && this.told !== 2) { // Bram first: it is his to let go of
        if (this.told === 1 || G.ui.dialogueActive()) return; this.told = 1; G.ui.endCall(); const blaze = () => { sfx('burn'); rumble(0.5, 0.4, 300); burst(this.rock.position, { n: 70, color: 0xffb040, speed: 8, life: 1, size: 0.6, up: 4 }); G.shake(0.2); }; b.play('Sit_Floor_Idle');
        G.story.scene([['bram', 'Is somebody there? Sorry, I can\'t turn around. I\'m watching it.'],
      ['ember', 'All the time?'],
      ['bram', 'I blink one eye at a time. You get used to it.'],
      ['do', blaze],
      ['bram', 'What did you do to it?'],
      ['ember', 'I only said hello!'],
      ['bram', 'It hasn\'t been like that since Juniper came and lit it again. She talked to me all night, and I never turned around. I don\'t even know what she looks like.'],
      ['ember', 'Bram, we need to take it. It\'s part of the sun.'],
      ['bram', 'Yes. Of course.'],
      ['ember', 'You\'re still holding it.'],
      ['bram', 'I know. Give me a minute.', 'There. Is it still lit?'],
      ['ember', 'Yes.']], () => { this.told = 2; }); return; }
      this.stage = 1; this.rock.scale.setScalar(1.1); this.flame.snuff(); this.beam.visible = false; this.carry.visible = true; sfx('fanfare'); rumble(0.7, 0.7, 400); burst(v.set(T.x, this.top + 2, T.z), { n: 90, color: 0xffc060, speed: 9, life: 1.3, size: 0.6, up: 4 }); pl.oneShot('Cheer', 1.4);
      G.ui.banner('you have', 'A piece of the sun', 'Now jump'); G.ui.objective('Jump off the tower', 14); return;
    }
    // the flame rides over your head
    this.carry.position.set(p.x, p.y + 2.7, p.z); this.rock.visible = true; this.rock.position.copy(this.carry.position); this.carry.scale.setScalar(3.2 * (1 + Math.sin(this.t * 9) * 0.1)); if (Math.random() < dt * 30) spawn(this.carry.position, { x: 0, y: 1.5, z: 0 }, { color: 0xffb050, life: 0.8, size: 0.4 });
    if (this.stage === 1 && !pl.grounded && (p.y < this.top - 1.5 || Math.hypot(p.x - T.x, p.z - T.z) > TOWER.r + 2.5)) { // off you go: the isle wakes while you fly over it
      this.stage = 2; this.w = 0; h.awake = true; S.braziers = [1, 1, 1]; h.setProgress(3); S.heart = true; this.glide = [G.glideMul, G.glideSpeedMul]; G.glideMul = Math.min(0.6, G.glideMul || 1); G.glideSpeedMul = Math.max(1.15, G.glideSpeedMul || 1);
      sfx('heart'); G.ui.flash(0.7, '#fff3d0'); rumble(1, 1, 700); G.shake(0.5); burst(v.copy(h.pos).setY(h.pos.y + 5), { n: 140, color: 0xffd27a, speed: 16, life: 1.8, size: 0.8 }); G.save();
    }
    if (this.stage !== 2) return;
    if (this.w < 1) { this.w = Math.min(1, this.w + dt / 10); h.wave = WAVE * (1 - (1 - this.w) ** 2); // each stack the colour reaches catches light, and each gloomling is gone
      for (const g of this.foes) if (!g.dead && g.rocket === undefined && g.pos.distanceTo(h.pos) < h.wave) g.die(G, true);
      for (const q of this.stacks) if (q.lv === 'main' && !q.ever && (this.w === 1 || Math.hypot(q.pos.x - h.pos.x, q.pos.z - h.pos.z) < h.wave)) { q.ever = true; if (!q.on) this.ignite(q); } }
    else if (pl.grounded || (this.w += dt) > 7) { // down again (or still up there, having far too good a time), with the isle awake round you
      this.stage = 3; this.landT = this.t; this.carry.visible = false; this.rock.visible = false; [G.glideMul, G.glideSpeedMul] = this.glide; for (const g of this.foes) if (!g.dead) g.die(G, true); burst(this.carry.position, { n: 60, color: 0xffc060, speed: 7, life: 1.2, size: 0.5, up: 3 }); this.flame.light(G, true); pl.oneShot('Cheer', 1.6); sfx('fanfare'); G.onEmberfallAwake();
    }
  }
}

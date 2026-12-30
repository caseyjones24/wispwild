// Duskmoor's own rule: lost lights follow you, and your light is as big as the crowd behind it. Small gloom runs from a big light and bursts in it;
// gloom that is bigger than your light knocks some of the crowd out of you (you can catch them again). So you start by creeping round the edges and
// end up ploughing through what chased you. Clots of dark sit all over the moor and hold more lights inside; fire brings the shy ones out of the
// lanterns, a gust calls in the loose ones. At `COMET` lights the crowd carries you: fast, high, and nothing on the moor can stand in the way, not
// even the dome of dark over the heartstone. Break it and you give them all away: they go up and stay there, the moor's first stars (`state.heart5`).
import * as THREE from 'three';
import { P, groundAt } from './world.js';
import { glowSprite, burst, spawn, GLOW } from './fx.js';
import { sfx, bell as note } from './audio.js';
import { rumble } from './input.js';
import { gloomMat, Gloomshell } from './entities.js';

const v = new THREE.Vector3(), COMET = 100, WAVE = 68, DOME = 13, SC = [0, 2, 4, 7, 9];
// free lights, in little trails and clusters that lead from one place to the next: [x, z, how many, spread, height]
const TRAILS = [[0, -27, 3, 2, 1], [0, -22, 3, 2, 1], [-5, -17, 3, 3, 1], [6, -14, 3, 3, 1], [-15, -20, 4, 3, 2.6], [15, -22, 4, 3, 2.6], [-33, 4, 4, 4, 1], [34, 8, 4, 4, 1], [-22, 10, 4, 4, 2.6], [22, 24, 4, 4, 1], [-8, 26, 4, 4, 2.6], [8, 34, 4, 4, 1], [-24, 38, 4, 3, 1]];
// clots of dark: [x, z, light needed, lights held]
const CLOTS = [[-15, -4, 8, 5], [12, -4, 14, 5], [-26, -6, 22, 7], [26, 2, 30, 8], [28, -10, 38, 8], [-32, 12, 46, 8], [0, 33, 55, 10], [-14, 17, 66, 10], [14, 22, 78, 11]];

export class Glim {
  constructor(G, field) { // `field`: another place that sends its lights (Hushpeak's last stand, hush.js)
    this.G = G; this.t = 0; this.stage = 0; this.all = []; this.clots = []; const c = this.c = field?.c || P('dusk', 0, 4); this.lv = field?.lv || 'dusk'; this.need = field?.need || COMET; let seed = 11; const rand = () => (seed = (seed * 16807) % 2147483647) / 2147483647;
    const add = (home, holder) => { const g = { home, pos: home.clone(), vel: new THREE.Vector3(), st: holder ? 'held' : 'wait', holder, ph: rand() * 6.28, lay: rand(), out: 0 }; this.all.push(g); return g; };
    if (field) for (const l of field.lights) { const g = add(l.home); g.col = l.col; g.st = 'off'; }
    else for (const [x, z, n, sp, h] of TRAILS) for (let i = 0; i < n; i++) { const q = P('dusk', x + (rand() - 0.5) * sp, z + (rand() - 0.5) * sp); q.y += h + rand() * 0.6; add(q); }
    if (!field) for (const l of G.lanterns) if (!l.eternal && l.isle !== 'home') { l.shy = [0, 1].map(() => add(l.top.clone(), l)); }
    if (!field) for (let i = 0, j = G.home.jar; i < j.n; i++) add(j.pos.clone().setY(j.pos.y + 1.2), j); // the ones Moss keeps in a jar (kin.js)
    if (!field) for (const [x, z, need, n] of CLOTS) { const pos = P('dusk', x, z), r = 1.6 + need * 0.036, m = new THREE.Mesh(clotGeo(need), gloomMat()); m.position.copy(pos).y += r * 0.55; m.scale.setScalar(r); m.castShadow = true; G.scene.add(m); const cl = { pos, r, need, m, dead: false, lights: [], hitT: 0 }; for (let i = 0; i < n; i++) cl.lights.push(add(pos.clone().setY(pos.y + 1.2), cl)); this.clots.push(cl); }
    this.foes = field ? [] : G.gloomlings.filter((g) => g.isle === 'dusk' && !g.chief); for (const f of this.foes) { f.need = f.hover ? 20 : f instanceof Gloomshell ? 32 : 8; f.lights = [add(f.pos, f)]; if (f.need > 10) f.lights.push(add(f.pos, f)); }
    this.cap = this.all.length; const geo = new THREE.BufferGeometry(); this.arr = new Float32Array(this.cap * 3); geo.setAttribute('position', new THREE.BufferAttribute(this.arr, 3)); this.size = new Float32Array(this.cap); geo.setAttribute('aS', new THREE.BufferAttribute(this.size, 1)); { const k = new THREE.Color(), a = new Float32Array(this.cap * 3); this.all.forEach((g, i) => { k.set(g.col || 0xffa850); a.set([k.r, k.g, k.b], i * 3); }); geo.setAttribute('aC', new THREE.BufferAttribute(a, 3)); }
    this.points = new THREE.Points(geo, new THREE.ShaderMaterial({ transparent: true, depthWrite: false, blending: THREE.AdditiveBlending, uniforms: { uT: { value: GLOW.tex }, uH: { value: 700 } }, vertexShader: 'attribute float aS; attribute vec3 aC; varying vec3 vC; uniform float uH; void main(){ vC = aC; vec4 p = modelViewMatrix * vec4(position, 1.0); gl_Position = projectionMatrix * p; gl_PointSize = aS * uH / max(1.0, -p.z); }', fragmentShader: 'uniform sampler2D uT; varying vec3 vC; void main(){ float a = texture2D(uT, gl_PointCoord).a, k = smoothstep(0.35, 0.05, length(gl_PointCoord - 0.5)); gl_FragColor = vec4(mix(vC, vec3(1.0, 0.96, 0.8), k * 0.8) * (a * 0.7 + k * 0.9), 1.0); }' }));
    this.points.frustumCulled = false; this.points.userData.level = this.lv; this.points.renderOrder = 18; G.scene.add(this.points);
    this.aura = glowSprite(0xffc070, 1, 0); this.aura.userData.global = true; G.scene.add(this.aura);
    if (!field) { const g = new THREE.IcosahedronGeometry(1, 12), m = this.domeMat = new THREE.ShaderMaterial({ transparent: true, side: THREE.DoubleSide, uniforms: { uTime: { value: 0 }, uK: { value: 0 }, uHit: { value: new THREE.Vector4(0, 0, 0, 0) } }, vertexShader: 'varying vec3 vN, vP, vE; uniform float uTime; void main(){ float w = sin(position.x * 7.0 + uTime) * sin(position.y * 6.0 - uTime * 0.7) * sin(position.z * 8.0 + uTime * 0.4); vec4 p = modelMatrix * vec4(position * (1.0 + w * 0.045), 1.0); vP = p.xyz; vN = normalize(position); vE = normalize(cameraPosition - p.xyz); gl_Position = projectionMatrix * viewMatrix * p; }',
      fragmentShader: 'varying vec3 vN, vP, vE; uniform float uTime, uK; uniform vec4 uHit; void main(){ float f = pow(1.0 - abs(dot(vN, vE)), 2.2), s = sin(vP.y * 1.3 + sin(vP.x * 0.6 + uTime * 0.5) * 2.0 + sin(vP.z * 0.5) * 2.0 - uTime * 0.6) * 0.5 + 0.5; vec3 c = mix(vec3(0.012, 0.008, 0.03), vec3(0.04, 0.02, 0.1), s * 0.7) + vec3(0.3, 0.17, 0.66) * f * 0.6; float h = uHit.w * smoothstep(7.0, 0.0, distance(vP, uHit.xyz)); c += vec3(1.0, 0.62, 0.25) * h; gl_FragColor = vec4(c, (0.97 - 0.5 * h) * (1.0 - uK)); }' });
      this.dome = new THREE.Mesh(g, m); this.dome.position.copy(c).y -= 1; this.dome.scale.setScalar(DOME); this.dome.userData.crisp = true; G.scene.add(this.dome); }
    if (!field && G.state.heart5) this.settle();
  }
  // the last stand: lights fall out of the dark, `wait` seconds from now; `giveAll` sends them up for good
  start(wait) { this.stage = 0; this.all.forEach((g, i) => { g.st = 'come'; g.wait = wait + i * 0.05; g.pos.copy(g.home).y += 60 + (i % 7) * 4; }); }
  stop() { this.count = 0; this.foes = []; for (const g of this.all) g.st = 'off'; }
  giveAll() { this.stage = 2; this.foes = []; let k = 0; this.all.forEach((g, i) => { this.star(g, i); g.wait = 1.2 + (g.st === 'with' ? k++ : i) * 0.03; g.st = 'give'; }); }
  get n() { return this.count || 0; } get taken() { return this.stage > 0 || !!this.G.state.heart5; } get busy() { return this.stage === 2 || this.t - (this.landT ?? -99) < 6; }
  get T() { return this.c; } get after() { return 'Look up'; }
  get comet() { return this.stage === 0 && this.count >= this.need; }
  get on() { return this.G.level === this.lv && this.stage < 2; }
  settle() { this.stage = 3; this.count = 0; this.dome.visible = false; for (const c of this.clots) { c.dead = true; c.m.visible = false; } this.all.forEach((g, i) => { g.st = 'sky'; this.star(g, i); g.pos.copy(g.to); }); }
  star(g, i) { const a = i * 2.39996, r = 16 + Math.sqrt(i / this.cap) * 95; g.to = (g.to || new THREE.Vector3()).set(this.c.x + Math.cos(a) * r, this.c.y + 46 + Math.sin(i * 1.7) * 9 + (110 - r) * 0.12, this.c.z + Math.sin(a) * r); }
  get r() { return this.count ? 3.2 + Math.sqrt(this.count) : 0; } // how far your light reaches

  // ---- hooks ----
  fireAt() { return false; } waterAt() { return false; } solidHit(pos) { return this.stage === 0 && this.G.level === 'dusk' && pos.distanceTo(this.dome.position) < DOME; } interact() { return null; } targets() {}
  gust(pl) { if (!this.on) return; for (const g of this.all) if ((g.st === 'wait' || g.st === 'loose') && g.pos.distanceTo(pl.pos) < 15) { g.st = 'loose'; g.call = 1.2; g.out = 0; } } // the wind brings the loose ones in
  fears(f) { return this.on && f.need !== undefined && this.count >= f.need; } // read by the gloomlings of the moor
  shield() { // a blow costs you some of the crowd, not a heart, as long as you have one
    const G = this.G; if (!this.on || !this.count) return false; const p = G.player.pos, k = Math.max(3, Math.ceil(this.count * (this.dome ? 0.3 : 0.2))); let n = 0; for (const g of this.all) if (g.st === 'with' && n < k) { n++; g.st = 'loose'; g.out = 0; g.call = 0; g.hold = 0.7; const a = Math.random() * 6.28; g.vel.set(Math.cos(a) * 9, 7 + Math.random() * 4, Math.sin(a) * 9); }
    sfx('hurt', 0.6); sfx('pop'); rumble(0.6, 0.4, 200); burst(v.copy(p).setY(p.y + 1), { n: 24, color: 0xffc070, speed: 9, life: 0.6, size: 0.4 }); return true;
  }
  free(list, at) { list.forEach((g, i) => { if (g.st !== 'held') return; g.st = 'loose'; g.hold = 0.35; g.call = 2.5; g.out = 0; g.pos.copy(at).y += 1; const a = i * 2.4; g.vel.set(Math.cos(a) * 6, 7, Math.sin(a) * 6); g.home = at.clone().setY(at.y + 1.2); }); }
  pop(c) { const G = this.G; c.dead = true; c.m.visible = false; this.free(c.lights, c.pos); sfx('burn'); note(SC[this.clots.indexOf(c) % 5] - 12, 1); G.shake(0.15 + c.r * 0.05); G.hitStop(0.06); rumble(0.7, 0.6, 180); burst(v.copy(c.pos).setY(c.pos.y + c.r * 0.6), { n: 40 + c.need, color: 0x8a5cd0, speed: 7 + c.r * 2, life: 0.8, size: 0.7 }); burst(v, { n: 30, color: 0xffd890, speed: 6, life: 0.9, size: 0.4, up: 3 }); }

  update(dt) {
    const G = this.G, pl = G.player, p = pl.pos; this.t += dt; const t = this.t; if (G.level !== this.lv) { this.aura.visible = false; this.boost(0); return; }
    if (this.dome && this.stage === 0 && G.state.heart5 && !G.cut) this.settle(); this.points.material.uniforms.uH.value = innerHeight * 0.9;
    let n = 0; const r = this.r; for (const g of this.all) { if (g.st === 'with') n++; }
    // the lights themselves
    let k = 0; const spin = 0.6 + Math.min(1.2, n * 0.012); this.all.forEach((g, i) => { const q = g.pos; let s = 0.75;
      if (g.st === 'held') { const h = g.holder; if (h.shy ? h.lit : h.dead) this.free([g], h.pos); s = 0; }
      else if (g.st === 'off') s = 0;
      else if (g.st === 'come') { g.wait -= dt; if (g.wait > 0) s = 0; else { s = 1.4; q.y += (g.home.y - q.y) * Math.min(1, dt * 1.6); if (q.y < g.home.y + 0.5) { g.st = 'wait'; g.out = 0; } } }
      else if (g.st === 'wait') { g.out += dt; q.set(g.home.x + Math.sin(t * 0.7 + g.ph) * 0.5, g.home.y + Math.sin(t * 1.6 + g.ph) * 0.25, g.home.z + Math.cos(t * 0.6 + g.ph) * 0.5); s = 0.8 + Math.sin(t * 3 + g.ph) * 0.15; }
      else if (g.st === 'loose') { g.hold = (g.hold || 0) - dt; g.call = Math.max(0, (g.call || 0) - dt); g.out += dt; if (g.call > 0 && g.hold <= 0) { v.copy(p).setY(p.y + 1.2).sub(q); const d = v.length() || 1; g.vel.lerp(v.multiplyScalar(17 / d), Math.min(1, dt * 5)); } else { g.vel.y -= 14 * dt; g.vel.multiplyScalar(1 - Math.min(1, dt * 1.2)); } q.addScaledVector(g.vel, dt); const gy = groundAt(q.x, q.z, q.y + 3); if (gy > -1e8 && q.y < gy + 0.6) { q.y = gy + 0.6; g.vel.y = Math.abs(g.vel.y) * 0.45; } s = g.out > 7 ? 0.45 + 0.35 * Math.sin(t * 16) : 0.85; if (g.out > 10 || q.y < this.c.y - 25) { g.st = 'wait'; g.out = 0; q.copy(g.home); } }
      else if (g.st === 'with') { const lay = g.lay, a = t * spin * (1.6 - lay * 0.7) + g.ph + k * 2.4, rr = 1.0 + lay * (1 + r * 0.32), y = 0.5 + ((k * 0.37 + g.ph) % 1) * (1.4 + r * 0.16) + Math.sin(t * 2 + g.ph) * 0.2; k++; v.set(p.x + Math.cos(a) * rr - pl.vel.x * 0.07 * lay, p.y + y, p.z + Math.sin(a) * rr - pl.vel.z * 0.07 * lay); q.lerp(v, Math.min(1, dt * (9 - lay * 4))); if (q.distanceTo(p) > 40) q.copy(v); s = 0.62; }
      else if (g.st === 'give') { g.wait -= dt; if (g.wait > 0) { const a = t * 4 + g.ph; v.set(this.c.x + Math.cos(a) * (3 + g.lay * 7), this.c.y + 3 + g.lay * 10, this.c.z + Math.sin(a) * (3 + g.lay * 7)); q.lerp(v, Math.min(1, dt * 5)); s = 1; } else { q.lerp(g.to, Math.min(1, dt * 0.75)); s = 1 + q.distanceTo(this.c) * 0.02; if (q.distanceTo(g.to) < 0.6) g.st = 'sky'; } }
      else if (g.st === 'bag') { const m = g.bag, j = m.bag.indexOf(g), a = t * 2.2 + j * 0.8; v.set(m.pos.x - Math.sin(m.yaw) * (1 + j * 0.35) + Math.cos(a) * 0.4, m.pos.y + 1.1 + Math.sin(a * 1.7) * 0.3, m.pos.z - Math.cos(m.yaw) * (1 + j * 0.35) + Math.sin(a) * 0.4); q.lerp(v, Math.min(1, dt * 8)); s = 0.7; } // Moss has it (kin.js)
      else { q.copy(g.to); s = 1.7 + Math.sin(t * 1.3 + g.ph * 5) * 0.5; }
      if ((g.st === 'wait' || (g.st === 'loose' && g.hold <= 0)) && this.stage < 2 && !G.ray?.riding && Math.hypot(q.x - p.x, q.z - p.z) < 2.4 + Math.min(4, r * 0.35) && Math.abs(q.y - p.y - 1) < 3) this.join(g);
      this.arr[i * 3] = q.x; this.arr[i * 3 + 1] = q.y; this.arr[i * 3 + 2] = q.z; this.size[i] = s; });
    this.points.geometry.attributes.position.needsUpdate = true; this.points.geometry.attributes.aS.needsUpdate = true;
    this.count = this.all.reduce((a, g) => a + (g.st === 'with'), 0); if (this.stage === 3) { this.aura.visible = false; this.boost(0); return; }
    this.aura.visible = this.count > 0; this.aura.position.set(p.x, p.y + 1.2, p.z); this.aura.scale.setScalar(this.r * 1.7); this.aura.material.opacity = Math.min(0.2, 0.09 + this.count * 0.0012) * (this.comet ? 1.3 : 1); if (this.stage === 0) this.boost(this.comet ? 1 : this.count / this.need * 0.35);
    const safe = pl.iframes > 0 || G.cut || G.ray?.riding;
    // clots of dark: they shrink from a big light and swell at a small one
    for (const c of this.clots) { if (c.dead) continue; const d = Math.hypot(p.x - c.pos.x, p.z - c.pos.z), can = this.count >= c.need, near = Math.max(0, 1 - (d - c.r) / 9); c.hitT = Math.max(0, c.hitT - dt * 3); const sc = c.r * (1 + (can ? -0.22 : 0.12) * near + Math.sin(t * (can ? 26 : 2) + c.need) * (can ? 0.04 * near : 0.03) + c.hitT * 0.2); c.m.scale.set(sc, sc * (1 - c.hitT * 0.2), sc); c.m.rotation.y = Math.atan2(p.x - c.pos.x, p.z - c.pos.z); c.m.userData.eyes ||= eyes(c); for (const e of c.m.userData.eyes) e.scale.setScalar(can && near > 0 ? 1.25 : 1);
      if (d < c.r + 0.7 && p.y < c.pos.y + c.r * 1.5) { if (can) this.pop(c); else { const l = d || 1; p.x = c.pos.x + (p.x - c.pos.x) / l * (c.r + 0.75); p.z = c.pos.z + (p.z - c.pos.z) / l * (c.r + 0.75); if (!safe && !G.peace) { c.hitT = 1; pl.hurt(c.pos, G); } } } }
    // and the gloom that walks about
    for (const f of this.foes) if (!f.dead && this.count >= f.need && Math.hypot(f.pos.x - p.x, f.pos.z - p.z) < 1.9 + (this.comet ? 2.5 : 0) && Math.abs(f.pos.y - p.y) < 3.4) { f.die(G, true); G.hitStop(0.04); rumble(0.4, 0.4, 90); }
    if (!this.dome) return; this.domeMat.uniforms.uTime.value = t; const u = this.domeMat.uniforms.uHit.value; u.w = Math.max(0, u.w - dt * 0.8); this.dome.scale.setScalar(DOME * (1 - (this.comet ? 0.06 + 0.02 * Math.sin(t * 30) : 0)));
    if (this.stage === 0) { const D = this.dome.position, d = p.distanceTo(D); if (d < DOME + 0.6) { if (this.comet) this.breakIt(); else { v.copy(p).sub(D); if (v.lengthSq() < 0.1) v.set(0, 0, -1); v.setY(Math.max(0, v.y)).normalize(); p.x = D.x + v.x * (DOME + 0.7); p.z = D.z + v.z * (DOME + 0.7); if (v.y > 0.3) p.y = Math.max(p.y, D.y + v.y * (DOME + 0.7)); pl.vel.x = v.x * 13; pl.vel.z = v.z * 13; pl.vel.y = Math.max(pl.vel.y, 7); pl.grounded = false; u.set(p.x, p.y + 1, p.z, 1); if (!(this.thudT > t)) { this.thudT = t + 0.6; sfx('thud'); rumble(0.5, 0.3, 160); G.shake(0.2); } } } }
    else if (this.stage === 2) { const h = G.heart5; this.w += dt; if (this.w > 2.4 && !this.one) { this.one = 1; G.road.holding = true; sfx('wisp'); sfx('evolve'); G.ui.flash(0.35, '#ffe6b0'); burst(v.copy(p).setY(p.y + 2.6), { n: 70, color: 0xffd890, speed: 7, life: 1, size: 0.5 }); } /* they run together: it was one piece of the sun all along */ const e = Math.min(1, this.w / 7); this.domeMat.uniforms.uK.value = Math.min(1, this.w * 1.6); this.dome.scale.setScalar(DOME * (1 + this.w * 1.5)); if (this.w > 0.65) this.dome.visible = false; h.wave = WAVE * (1 - (1 - e) ** 2); for (const g of G.gloomlings) if (!g.dead && g.isle === 'dusk' && !g.chief && (e === 1 || g.pos.distanceTo(h.pos) < h.wave)) g.die(G, true);
      if (!pl.grounded && pl.vel.y < 0) pl.vel.y = Math.max(pl.vel.y, -3.4); if (e === 1 && (pl.grounded || this.w > 14)) { this.stage = 3; this.landT = t; h.wave = WAVE; this.all.forEach((g) => { if (g.st !== 'sky') g.st = 'give', g.wait = 0; }); pl.oneShot('Cheer', 1.6); sfx('fanfare'); G.onDuskmoorAwake(); } }
  }
  join(g) { const G = this.G; g.st = 'with'; g.out = 0; const n = this.count = (this.count || 0) + 1; if (!(this.dingT > this.t)) { this.dingT = this.t + 0.045; note(SC[n % 5] + 12 * Math.min(2, Math.floor(n / 40)), 0.35); } spawn(v.copy(g.pos), { x: 0, y: 2, z: 0 }, { color: 0xffe0a0, life: 0.4, size: 0.6 }); if (n === this.need) { sfx('evolve'); sfx('heart'); G.ui.flash(0.3, '#ffe6b0'); rumble(0.8, 0.8, 400); G.shake(0.3); burst(v.copy(G.player.pos).setY(G.player.pos.y + 1), { n: 80, color: 0xffd890, speed: 12, life: 1, size: 0.6 }); G.ui.banner('', 'They have you', 'Go'); } }
  boost(k, now) { if (this.G.glim !== this) return; if (now) this.k = 0; this.k = (this.k || 0) + (k - (this.k || 0)) * 0.08; const G = this.G; if (this.k < 0.004) this.k = 0; G.glimRun = 1 + this.k * 0.6; G.glimJump = 1 + this.k * 0.35; G.camOut = this.k * 5; }
  breakIt() { // through the dome: everything you gathered goes up
    const G = this.G, pl = G.player, h = G.heart5, S = G.state; this.stage = 2; this.w = 0; h.awake = true; S.pyres = [1, 1, 1]; h.setProgress(3); S.heart5 = true; this.boost(0); this.k = 0; this.boost(0); for (const b of G.brambles) if (b.group === 2 && b.state === 0) { b.state = 1; b.t = 0; }
    let i = 0; for (const c of this.clots) if (!c.dead) { c.dead = true; c.m.visible = false; burst(v.copy(c.pos).setY(c.pos.y + 1), { n: 20, color: 0x8a5cd0, speed: 8, life: 0.8, size: 0.6 }); } this.all.forEach((g, j) => { this.star(g, j); if (g.st === 'held') g.pos.copy(g.holder.pos).y += 1; g.wait = g.st === 'with' ? 1.6 + (i++) * 0.035 : 2 + j * 0.03; g.st = 'give'; });
    sfx('heart'); sfx('thunder'); for (const k of [-12, 0, 7, 12, 16]) note(k, 1.2); G.ui.flash(0.8, '#ffe8c0'); G.shake(0.8); rumble(1, 1, 800); burst(v.copy(pl.pos).setY(pl.pos.y + 1), { n: 160, color: 0xffd890, speed: 20, life: 1.6, size: 0.8 }); burst(this.dome.position, { n: 120, color: 0x7a4ad0, speed: 26, life: 1.4, size: 1 });
    const dx = this.c.x - pl.pos.x, dz = this.c.z - pl.pos.z; Object.assign(pl, { grounded: false, standingOn: null, launched: true, jumpsUsed: 0, doubled: false, airDodged: false, airDodges: 0, airT: 0.1, coyote: 0, longJ: false }); pl.vel.set(dx * 0.45, 30, dz * 0.45); pl.flingV = 6; G.save(); }
}
function clotGeo(seed) { const g = new THREE.IcosahedronGeometry(1, 5), p = g.attributes.position; for (let i = 0; i < p.count; i++) { v.fromBufferAttribute(p, i); const a = Math.sin(v.x * 4 + seed) * Math.sin(v.y * 4.4 + seed * 1.7) * Math.sin(v.z * 4.2 - seed), k = 1 + Math.max(0, a) * 0.55 + Math.max(0, v.y) * 0.12; p.setXYZ(i, v.x * k, Math.max(-0.62, v.y * k * 0.95), v.z * k); } g.computeVertexNormals(); return g; }
function eyes(c) { const m = new THREE.MeshBasicMaterial({ color: 0xf0e8ff }); return [-1, 1].map((s) => { const e = new THREE.Mesh(new THREE.SphereGeometry(0.13, 14, 8, 0, 6.29, 0.9, 1.6), m); e.position.set(s * 0.3, 0.22, 1.02); e.scale.z = 0.4; e.rotation.z = s * -0.25; c.m.add(e); return e; }); }

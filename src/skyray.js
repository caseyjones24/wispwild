// Loft the skyray: a gentle manta of the high winds that you can ride once Galecrest is awake.
// It is found resting by the Galecrest heartstone; after that d-pad down (or R) calls it from anywhere.
// Flying follows the game's rules: Loft tires as it flies, and rising air (vents, wind roads, lit fires,
// a Firewhirl) lifts it and gives its strength back. A Gale gust is a burst of speed.
// Controls while riding: left stick steers (forward dives, back climbs), A flaps, B jumps off.
import * as THREE from 'three';
import { shiny } from './shaders.js';
import { ISLANDS, groundAt } from './world.js';
import { spawn, burst, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { DPAD_DOWN } from './ui.js';

const STAMINA_SECS = 24, BASE = 15, MAXSP = 34, MINSP = 8, CEIL = 90;
const v3 = new THREE.Vector3();
const ang = (a) => Math.atan2(Math.sin(a), Math.cos(a));

// Loft's shape: dark above, pale below like a manta, with scattered pale spots across the back.
const paint = (g) => { g.computeVertexNormals(); const p = g.attributes.position, n = g.attributes.normal, c = [], A = new THREE.Color(0x2a78a8), B = new THREE.Color(0xe2f2f4), D = new THREE.Color(0x17486e), S = new THREE.Color(0x8fd0e4), x = new THREE.Color(); for (let i = 0; i < p.count; i++) { const u = Math.min(1, Math.max(0, n.getY(i) * 3 + 0.9)); x.copy(D).lerp(A, 0.5 + 0.5 * Math.sin(p.getX(i) * 1.7) * Math.cos(p.getZ(i) * 1.3)); const sp = Math.sin(p.getX(i) * 7.3 + 1) * Math.sin(p.getZ(i) * 6.7) * Math.sin(p.getX(i) * 3 - p.getZ(i) * 2.2); if (sp > 0.42) x.lerp(S, Math.min(1, (sp - 0.42) * 5)); x.lerp(B, 1 - u); c.push(x.r, x.g, x.b); } g.setAttribute('color', new THREE.Float32BufferAttribute(c, 3)); return g; };
const bodyGeo = () => { const g = new THREE.SphereGeometry(1, 48, 32), p = g.attributes.position; for (let i = 0; i < p.count; i++) { const x = p.getX(i), y = p.getY(i), z = p.getZ(i), t = (1 - z) / 2, w = 0.98 * (1 - 0.35 * t * t) * (1 + 0.1 * Math.max(0, z)); p.setXYZ(i, x * w, y * (y > 0 ? 0.36 : 0.26) * (1 + 0.15 * Math.max(0, z)) , z * (z > 0 ? 1.32 : 1.5)); } return paint(g); };
const wingGeo = (sd) => { const U = 30, V = 24, pos = [], idx = []; for (let i = 0; i <= U; i++) { const u = i / U, zf = 0.98 - 0.25 * u - 1.25 * u ** 2.4, zb = -1.12 + 0.95 * Math.sin(Math.min(1, u * 1.15) * 1.5708) * (1 - u) ** 0.35 - 0.02 - 0.0 * u, tip = Math.min(1, (1 - u) * 7) ** 0.5, mid = (zf + zb) / 2 - 0.2 * u * u, half = Math.max(0.02, (zf - zb) / 2) * tip, th = (0.235 * (1 - u) ** 1.1 + 0.022) * tip; for (let j = 0; j < V; j++) { const a = j / V * 6.2832; pos.push(sd * 2.95 * u, Math.sin(a) * th * (1 + 0.25 * Math.cos(a)) + 0.16 * Math.sin(u * 2.6) - 0.10 * u, mid + Math.cos(a) * half); } } for (let i = 0; i < U; i++) for (let j = 0; j < V; j++) { const a = i * V + j, b = i * V + (j + 1) % V, c = a + V, d = b + V; if (sd > 0) idx.push(a, b, c, b, d, c); else idx.push(a, c, b, b, c, d); } const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setIndex(idx); return paint(g); };
function buildRay() {
  const g = new THREE.Group(), top = 0x1f5f8a, under = 0xcfeaf2;
  const mat = shiny({ color: top, roughness: 0.55, flatShading: true, emissive: 0x0a2a40, emissiveIntensity: 0.6 });
  const pale = shiny({ color: under, roughness: 0.7, flatShading: true });
  const glow = new THREE.MeshBasicMaterial({ color: new THREE.Color(0.6, 1.6, 1.9), toneMapped: false, fog: false });
  const skin = shiny({ color: 0xffffff, vertexColors: true, roughness: 0.5, emissive: 0x0a2a40, emissiveIntensity: 0.45 });
  const body = new THREE.Mesh(bodyGeo(), skin); g.add(body);
  // wings: a curved fin each side that hinges at the body
  const wings = [];
  for (const side of [-1, 1]) {
    const piv = new THREE.Group(); piv.position.set(side * 0.7, 0, 0.1); g.add(piv);
    const w = new THREE.Mesh(wingGeo(side), skin); w.position.set(-side * 0.25, 0, -0.1); piv.add(w);
    for (const [x, z, r] of [[1.15, 0.12, 0.1], [1.75, -0.12, 0.08], [0.8, -0.5, 0.075], [2.25, -0.42, 0.06]]) { const d = new THREE.Mesh(new THREE.SphereGeometry(r, 12, 8), glow); d.scale.y = 0.4; d.position.set(side * x, 0.17 - x * 0.045, z); piv.add(d); }
    const tip = glowSprite(0x7fe6ff, 1.2, 0.7); tip.position.set(side * 2.8, 0.1, -0.45); piv.add(tip);
    wings.push(piv);
  }
  // head fins and eyes
  for (const side of [-1, 1]) {
    const f = new THREE.Mesh(new THREE.TubeGeometry(new THREE.CatmullRomCurve3([[0.44, 0.02, 1.0], [0.52, 0.0, 1.45], [0.42, -0.06, 1.82], [0.26, -0.12, 1.92]].map(([x, y, z]) => new THREE.Vector3(side * x, y, z))), 18, 0.095, 12), mat); g.add(f); const ft = new THREE.Mesh(new THREE.SphereGeometry(0.095, 12, 8), mat); ft.position.set(side * 0.26, -0.12, 1.92); g.add(ft);
    const e = new THREE.Mesh(new THREE.SphereGeometry(0.15, 18, 12), shiny({ color: 0x10141f, roughness: 0.15 })); e.position.set(side * 0.66, 0.12, 1.02); g.add(e);
    const s = new THREE.Mesh(new THREE.SphereGeometry(0.045, 10, 8), new THREE.MeshBasicMaterial({ color: 0xffffff })); s.position.set(side * 0.735, 0.2, 1.11); g.add(s);
  }
  // a long tail in three segments, so it can sway
  const tail = new THREE.Group(); tail.position.set(0, 0, -1.35); g.add(tail); let seg = tail; const segs = [];
  for (let i = 0; i < 3; i++) { const t = new THREE.Mesh(new THREE.CylinderGeometry([0.05, 0.03, 0.008][i], [0.09, 0.05, 0.03][i], 1.1, 10), mat); t.rotation.x = -Math.PI / 2; t.position.z = -0.55; const j = new THREE.Group(); j.add(t); seg.add(j); if (i) j.position.z = -1.05; segs.push(j); seg = j; }
  const tl = glowSprite(0x7fe6ff, 0.8, 0.8); tl.position.z = -1.2; seg.add(tl);
  // a saddle of woven reeds so it reads as a friend you can ride
  const saddle = new THREE.Mesh(new THREE.CylinderGeometry(0.42, 0.48, 0.14, 10), shiny({ color: 0xc89a5a, roughness: 0.9 })); saddle.position.set(0, 0.3, 0.05); g.add(saddle);
  g.traverse((o) => { if (o.isMesh) o.castShadow = true; });
  g.userData.global = true; g.userData.wings = wings; g.userData.tail = segs;
  return g;
}

export class SkyRay {
  constructor(G) {
    this.G = G; this.obj = buildRay(); this.obj.visible = false; G.scene.add(this.obj);
    this.riding = false; this.mode = 'away'; this.t = 0; this.stam = 1; this.boost = 0; this.vy = 0; this.sp = BASE; this.yaw = 0; this.pitch = 0; this.roll = 0; this.flapT = 0; this.tired = 0; this.lifting = false;
    this.pos = new THREE.Vector3(); this.from = new THREE.Vector3();
    const gale = ISLANDS.find((i) => i.id === 'gale'); this.rest = new THREE.Vector3(gale.cx + 9 * (gale.S || 1), 0, gale.cz + 6 * (gale.S || 1)); this.rest.y = groundAt(this.rest.x, this.rest.z) + 1.3;
    this.hush = ISLANDS.filter((i) => i.id === 'hush' || i.id === 'arena');
    const bar = document.createElement('div'); bar.id = 'raybar'; bar.className = 'hidden'; bar.innerHTML = '<div id="raybar-name">Loft</div><div id="raybar-track"><div id="raybar-fill"></div></div>'; document.getElementById('hud').appendChild(bar); this.bar = bar;
  }
  get met() { return !!this.G.state.ray; }
  waiting() { const s = this.G.state; return !s.ray && !!s.heart4; } // resting at Galecrest, ready to meet
  update(dt) {
    if (!this.riding) this.stam = Math.min(1, this.stam + dt / 15); // it gets its breath back while you are on foot
    const G = this.G, o = this.obj; this.t += dt; this.tired = Math.max(0, this.tired - dt);
    const w = o.userData.wings, tl = o.userData.tail;
    if (this.waiting() && !this.riding) { // resting by the heartstone, wings slowly breathing
      o.visible = G.level === 'gale'; this.mode = 'rest'; o.position.copy(this.rest); o.position.y += Math.sin(this.t * 1.3) * 0.25; o.rotation.set(0, this.t * 0.15, 0);
      w.forEach((p, i) => { p.rotation.z = (i ? -1 : 1) * Math.sin(this.t * 1.6) * 0.18; }); tl.forEach((j, i) => { j.rotation.y = Math.sin(this.t * 1.8 - i) * 0.25; }); return;
    }
    if (this.mode === 'come') { // swoop in from behind and above to pick you up
      const pl = G.player, k = Math.min(1, this.t / 0.9), e = k * k * (3 - 2 * k), seat = this.seat(pl.pos);
      o.visible = true; o.position.lerpVectors(this.from, seat, e); o.position.y += Math.sin(e * Math.PI) * 3; o.rotation.set(0.2 * (1 - e), this.yaw, 0);
      this.flap(dt, 2.2); if (Math.random() < 0.6) spawn(v3.copy(o.position), { x: 0, y: 0.3, z: 0 }, { color: 0x7fe6ff, life: 0.5, size: 0.3 });
      if (k >= 1) this.mount(); return;
    }
    if (this.mode === 'leave') { // flies up and away once you jump off
      const k = this.t / 1.6; o.position.x += Math.sin(this.yaw) * 18 * dt; o.position.z += Math.cos(this.yaw) * 18 * dt; o.position.y += (6 + k * 10) * dt; o.rotation.set(-0.4, this.yaw, 0); this.flap(dt, 2);
      if (k >= 1) { this.mode = 'away'; o.visible = false; } return;
    }
    if (!this.riding) { o.visible = false; this.bar.classList.add('hidden'); }
  }
  seat(p) { return v3.set(p.x, p.y - 0.42, p.z).clone(); }
  flap(dt, rate) { const w = this.obj.userData.wings; this.flapT += dt * rate * 6; const a = Math.sin(this.flapT) * 0.55; w[0].rotation.z = a; w[1].rotation.z = -a; this.obj.userData.tail.forEach((j, i) => { j.rotation.y = Math.sin(this.flapT * 0.5 - i * 0.8) * 0.2; j.rotation.x = Math.sin(this.flapT * 0.5 - i) * 0.12; }); }

  // ----- d-pad down -----
  canCall() { const G = this.G; return G.level !== 'shell' && !G.dawn?.phase && this.met && !this.riding && this.mode !== 'come' && this.tired <= 0 && G.mode === 'play' && !G.cut && !G.ferry && !G.voyage.travel && !G.ui.dialogueActive(); }
  call() {
    const G = this.G, pl = G.player; if (!this.canCall()) { if (this.met && this.tired > 0) G.ui.hint('Loft is catching its breath. Call again in a few seconds.', 3); else if (!this.met && G.state.heart4) G.ui.hint('Loft is resting by the heartstone on Galecrest. Go say hello first.', 5); return; }
    this.yaw = pl.yaw; this.from.set(pl.pos.x - Math.sin(pl.yaw) * 16, pl.pos.y + 9, pl.pos.z - Math.cos(pl.yaw) * 16); this.mode = 'come'; this.t = 0; sfx('wisp'); sfx('gust');
  }
  mount() {
    const G = this.G, pl = G.player; this.mode = 'ride'; this.riding = true; this.t = 0; this.yaw = pl.yaw; this.pitch = 0.25; this.sp = BASE * 0.8; this.vy = pl.grounded ? 7 : 2; this.boost = 0; this.stam = Math.max(this.stam, 0.6);
    pl.grounded = false; pl.standingOn = null; pl.gliding = false; pl.vel.set(0, 0, 0); this.pos.copy(pl.pos); this.bar.classList.remove('hidden');
    burst(v3.copy(pl.pos), { n: 30, color: 0x7fe6ff, speed: 6, life: 0.6, size: 0.4 }); rumble(0.3, 0.5, 160); sfx('pop');
    G.hintOnce('rayride', 'Riding Loft: <span class="btn">LS</span> steer, push forward to dive and pull back to climb &nbsp; <span class="btn a">A</span> flap &nbsp; <span class="btn b">B</span> jump off. Loft tires as it flies: rising air from vents and fires gives its strength back.', 14);
  }
  dismount(jump = true) {
    const G = this.G, pl = G.player; if (!this.riding) return; this.riding = false; this.mode = 'leave'; this.t = 0; this.bar.classList.add('hidden');
    if (jump) { pl.vel.set(Math.sin(this.yaw) * this.sp * 0.45, 8, Math.cos(this.yaw) * this.sp * 0.45); pl.launched = true; sfx('jump'); }
    pl.grounded = false; if (this.stam < 0.05) this.tired = 6;
    const n = G.state.seen.loftBack || 0; if (n < 6 || G.level === 'spire') { G.state.seen.loftBack = n + 1; G.ui.hint(`Press ${DPAD_DOWN} to call Loft back, any time, even while you're falling.`, 5); }
  }
  drop() { if (this.riding) { this.dismount(false); this.obj.visible = false; this.mode = 'away'; } }

  // ----- flying: called instead of the player's own update -----
  ride(dt, input, cam) {
    const G = this.G, pl = G.player, s = this, p = this.pos;
    if (input.pressed.dodge || input.pressed.back) { this.dismount(true); return; }
    // rising air: vents, lit fires, a Firewhirl (pl.lift)
    let up = pl.lift > 0; pl.lift = 0;
    for (const v of G.vents) if (v.on && Math.hypot(p.x - v.pos.x, p.z - v.pos.z) < 4 && p.y > v.pos.y - 2 && p.y < v.pos.y + v.h + 14) { up = true; break; }
    if (!up) for (const l of G.allLamps) if (l.lit && l.pos && Math.hypot(p.x - l.pos.x, p.z - l.pos.z) < 4.5 && p.y > l.pos.y && p.y < l.pos.y + 26) { up = true; break; }
    this.lifting = up;
    // steering
    const turn = -input.moveX, want = Math.max(-1, Math.min(1, input.moveY)) * 0.55;
    this.yaw += turn * 1.75 * dt; this.roll += (turn * 0.55 - this.roll) * Math.min(1, dt * 4);
    let tp = this.stam > 0 ? want : Math.min(want, -0.28); if (p.y > CEIL) tp = Math.min(tp, -0.1);
    this.pitch += (tp - this.pitch) * Math.min(1, dt * 3);
    // Hushpeak keeps its dark until Duskmoor wakes: Loft turns away
    if (!G.state.heart5) for (const i of this.hush) { const dx = p.x - i.cx, dz = p.z - i.cz, d = Math.hypot(dx, dz), r = i.R * (i.S || 1) + 28; if (d < r) { const away = Math.atan2(dx, dz); this.yaw += ang(away - this.yaw) * Math.min(1, dt * 3); p.x = i.cx + dx / d * r; p.z = i.cz + dz / d * r; G.hintOnce('rayhush', 'Loft won\'t go near Hushpeak. Something up there scares it.', 6); } }
    // strength
    if (up) { this.stam = Math.min(1, this.stam + dt * 0.55); this.vy += (11 - this.vy) * Math.min(1, dt * 2.5); if (Math.random() < 0.5) spawn(v3.set(p.x + (Math.random() - 0.5) * 3, p.y - 1, p.z + (Math.random() - 0.5) * 3), { x: 0, y: 6, z: 0 }, { color: 0xfff0c0, life: 0.6, size: 0.25 }); }
    else this.stam = Math.max(0, this.stam - dt / (STAMINA_SECS * (G.charms?.on('pearl') ? 2 : 1)) * (1 + Math.max(0, this.pitch) * 1.6));
    if (input.pressed.jump) { if (this.stam > 0.1) { this.vy = Math.max(this.vy, 0) + 7; this.stam -= 0.1; this.flapT += 2; sfx('gust'); rumble(0.2, 0.3, 80); burst(v3.set(p.x, p.y - 0.4, p.z), { n: 14, color: 0xcff6ff, speed: 4, life: 0.4, size: 0.35, flat: true }); } else sfx('ui'); }
    // speed: diving speeds Loft up, climbing slows it
    this.sp += (-Math.sin(this.pitch) * 16 + (BASE - this.sp) * 0.45) * dt; this.boost = Math.max(0, this.boost - dt * 7);
    this.sp = Math.max(MINSP, Math.min(MAXSP, this.sp)); const spd = this.sp + this.boost;
    this.vy += (0 - this.vy) * Math.min(1, dt * (up ? 0.3 : 1.2)); if (this.stam <= 0 && !up) this.vy = Math.min(this.vy, -2.5);
    const cp = Math.cos(this.pitch), vx = Math.sin(this.yaw) * cp * spd, vz = Math.cos(this.yaw) * cp * spd, vyy = Math.sin(this.pitch) * spd + this.vy;
    p.x += vx * dt; p.z += vz * dt; p.y += vyy * dt;
    // the ground: skim it while climbing, land when coming down onto it slowly
    const gy = Math.max(groundAt(p.x, p.z, p.y + 1.5), ...G.platforms.filter((q) => q.solid && Math.hypot(p.x - q.x, p.z - q.z) < q.r && q.top <= p.y + 1.5).map((q) => q.top));
    if (p.y < gy + 0.9) {
      if (vyy < 0.5 && spd < 22 || this.stam <= 0) { p.y = gy; pl.pos.copy(p); this.dismount(false); pl.vel.set(vx * 0.2, 0, vz * 0.2); sfx('land'); burst(v3.set(p.x, gy + 0.1, p.z), { n: 16, color: 0xf3ead0, speed: 3, life: 0.5, size: 0.4, flat: true }); return; }
      p.y = gy + 0.9; this.pitch = Math.max(this.pitch, 0.1); this.vy = Math.max(this.vy, 1);
    }
    if (p.y < -28) { this.dismount(false); return; } // too low: let go, and the usual fall takes over
    // place Loft and its rider
    const o = this.obj; o.visible = true; o.position.set(p.x, p.y - 0.42, p.z); o.rotation.set(0, 0, 0); o.rotateY(this.yaw); o.rotateX(-this.pitch * 0.8); o.rotateZ(-this.roll);
    this.flap(dt, up ? 0.6 : this.pitch > 0.15 ? 1.6 : 0.7);
    pl.pos.copy(p); pl.vel.set(vx, vyy, vz); pl.yaw = this.yaw; pl.grounded = false; pl.ridePose(dt, G, this.roll, this.pitch);
    if (Math.random() < 0.35) for (const sd of [-1, 1]) spawn(v3.set(p.x + Math.cos(this.yaw) * 2.7 * sd, p.y - 0.4, p.z - Math.sin(this.yaw) * 2.7 * sd), { x: -vx * 0.1, y: 0, z: -vz * 0.1 }, { color: 0x7fe6ff, life: 0.5, size: 0.22, drag: 1 });
    // camera follows behind unless you are steering it
    if (cam && cam.idle > 0.35) { const d = ang(this.yaw - Math.PI - cam.yaw); cam.yaw += d * Math.min(1, dt * 2.2); cam.pitch += (0.32 - this.pitch * 0.4 - cam.pitch) * Math.min(1, dt * 1.5); }
    // the strength bar
    const f = document.getElementById('raybar-fill'); f.style.width = (this.stam * 100).toFixed(1) + '%'; this.bar.classList.toggle('lift', up); this.bar.classList.toggle('low', this.stam < 0.25 && !up);
  }

  // ----- meeting Loft -----
  interact(pl) {
    if (!this.waiting() || this.G.level !== 'gale' || this.riding) return null;
    if (Math.hypot(pl.x - this.rest.x, pl.z - this.rest.z) > 4.5) return null;
    return { html: '<span class="btn x">X</span> Climb onto the skyray', act: () => this.meet() };
  }
  meet() {
    const G = this.G; G.state.ray = 1; G.save(); G.ui.banner('a friend of the wind', 'Loft the skyray', `Press ${DPAD_DOWN} to call Loft from anywhere`); sfx('heart'); setTimeout(() => G.ui.hint('Far to the west of Galecrest there\'s a beam of light over an old tower. The only way to get there is to fly.', 12), 6000);
    this.yaw = Math.atan2(G.player.pos.x - this.rest.x, G.player.pos.z - this.rest.z) + Math.PI; G.player.yaw = this.yaw; this.mount();
  }
  mapMark() { return this.waiting() ? this.rest : null; }
}

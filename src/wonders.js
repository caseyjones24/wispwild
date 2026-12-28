// Wonders: one landmark and one thing to do on each story isle, each built from the rules everything else uses.
//   Emberfall  the Great Ember Tree and its sky lanterns: fire fills a lantern with hot air, it rises and you ride it;
//              wind pushes it, water puts it out.
//   Mistmere   fish leap from the full lake; a gust that catches one in the air throws it ashore. A splash makes a school leap, fire sends them deep.
//   Galecrest  the wind harp: a song stone plays a tune; gust the chimes in the same order.
//   Duskmoor   the observatory: light the five star stones and the telescope shows a world beyond this one.
import * as THREE from 'three';
import { P, PA, rng, groundAt, colliders, LAKE, ISLANDS, SC, CINDER_ISLES } from './world.js';
import { patchLit } from './shaders.js';
import { crown } from './flora.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx, bell } from './audio.js';
import { rumble } from './input.js';
import { Blossom, Summit } from './quests.js';
import { beacon } from './entities.js';

const v3 = new THREE.Vector3();
const lit = (c, o = {}) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true, ...o }));
const mesh = (geo, mat, parent, x = 0, y = 0, z = 0) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; m.receiveShadow = true; parent.add(m); return m; };
const near = (a, b, r) => Math.hypot(a.x - b.x, a.z - b.z) < r;

export const WONDER_NAMES = { 'main-lantern': 'Emberfall: the Great Ember Tree', 'mist-fish': 'Mistmere: every fish in the lake', 'gale-harp': 'Galecrest: the wind harp', 'dusk-stars': 'Duskmoor: the star stones' };

// ---------- Emberfall: sky lanterns ----------
class SkyLantern {
  constructor(home, rise, scene, G) {
    this.home = home.clone(); this.floor = home.y + 1.45; this.ceil = home.y + rise; this.pos = home.clone().setY(this.floor); this.vel = new THREE.Vector3(); this.burn = 0; this.t = Math.random() * 6; this.vy = 0;
    mesh(new THREE.CylinderGeometry(0.1, 0.14, 1.45, 6), lit(0x6b4a32), scene, home.x, home.y + 0.72, home.z);
    const g = new THREE.Group(); this.paper = lit(0xe2c08e, { emissive: 0x000000 });
    mesh(new THREE.CylinderGeometry(0.8, 0.62, 1.15, 10), this.paper, g, 0, 0.62, 0);
    mesh(new THREE.CylinderGeometry(0.86, 0.86, 0.1, 10), lit(0x7a4a2c), g, 0, 1.22, 0);
    mesh(new THREE.TorusGeometry(0.62, 0.06, 4, 10), lit(0x7a4a2c), g, 0, 0.05, 0).rotation.x = Math.PI / 2;
    this.glow = glowSprite(0xffa050, 0.01, 0.9); this.glow.position.y = 0.6; g.add(this.glow);
    scene.add(g); this.obj = g; this.top = this.pos.clone();
    this.plat = { x: this.pos.x, z: this.pos.z, r: 1.05, top: this.floor + 1.27, bottom: this.floor, solid: true, mesh: g }; G.platforms.push(this.plat); this.place();
  }
  get lit() { return this.burn > 0; }
  get radius() { return this.burn > 0 ? 7 : 0; }
  ignite(G) { const was = this.burn > 0; this.burn = Math.max(this.burn, 18); if (!was) { sfx('burn'); burst(this.top, { n: 24, color: 0xffa040, speed: 4, life: 0.7, size: 0.45, up: 2 }); G.hintOnce('lantern', 'Fire fills a sky lantern with hot air. Stand on it and ride it up. Gust it to steer.', 9); } return !was; }
  douse() { if (this.burn <= 0) return false; this.burn = 0; burst(this.top, { n: 14, color: 0x8a8a9a, speed: 3, life: 0.7, size: 0.45, up: 2 }); return true; }
  push(fx, fz) { this.vel.x += fx * 4.5; this.vel.z += fz * 4.5; }
  place() { this.obj.position.copy(this.pos); this.top.set(this.pos.x, this.pos.y + 0.7, this.pos.z); Object.assign(this.plat, { x: this.pos.x, z: this.pos.z, top: this.pos.y + 1.27, bottom: this.pos.y, vx: this.vel.x, vz: this.vel.z, vy: this.vy }); }
  update(dt, G) {
    this.t += dt; this.burn = Math.max(0, this.burn - dt); const p = this.pos;
    let want = 0; if (this.burn > 3) want = Math.min(2.4, (this.ceil - p.y) * 1.2); else if (p.y > this.floor + 0.01) want = this.burn > 0 ? -0.8 : -1.6;
    this.vy += (want - this.vy) * Math.min(1, dt * 3); p.y = Math.max(this.floor, p.y + this.vy * dt); if (p.y <= this.floor && this.vy < 0) this.vy = 0;
    if (this.burn <= 0) { const dx = this.home.x - p.x, dz = this.home.z - p.z, d = Math.hypot(dx, dz); if (d > 0.05) { const s = Math.min(d, 2.2 * dt) / d; this.vel.set(dx * s / dt, 0, dz * s / dt); } else this.vel.set(0, 0, 0); } // drifts home as it cools
    else this.vel.multiplyScalar(Math.max(0, 1 - dt * 0.35));
    p.x += this.vel.x * dt; p.z += this.vel.z * dt; const dx = p.x - this.home.x, dz = p.z - this.home.z, d = Math.hypot(dx, dz); if (d > 16) { p.x = this.home.x + dx / d * 16; p.z = this.home.z + dz / d * 16; this.vel.multiplyScalar(0.3); }
    this.place(); this.obj.rotation.z = Math.sin(this.t * 1.3) * 0.05 * (p.y > this.floor + 0.5 ? 1 : 0);
    const k = Math.min(1, this.burn / 2), f = 1 + Math.sin(this.t * 12) * 0.08; this.glow.scale.setScalar(this.burn > 0 ? 3.2 * k * f : 0.01); this.paper.emissive.setHex(this.burn > 0 ? 0x8a3c10 : 0x000000);
    if (this.burn > 0 && Math.random() < dt * 10) spawn(v3.set(p.x + (Math.random() - 0.5) * 0.6, p.y - 0.1, p.z + (Math.random() - 0.5) * 0.6), { x: 0, y: -0.6, z: 0 }, { color: 0xffb050, life: 0.6, size: 0.25 });
  }
}

// ---------- Mistmere: fish ----------
const FISH = [
  { name: 'Mistminnow', desc: 'A little grey fish that loves the shallows.', clue: 'a little grey one, in the shallows.', w: () => 5, col: 0x9aa4b0, s: 0.8 },
  { name: 'Glimmerfin', desc: 'Its fins catch what little light there is.', clue: 'something with bright fins.', w: () => 3, col: 0xd8f0ff, s: 0.9 },
  { name: 'Rainbelly', desc: 'Rises to feed while the rain falls.', clue: 'a blue one that likes grey, rainy days.', w: (G) => G.warm < 0.5 ? 3 : 0.8, col: 0x6a8ac8, s: 1 },
  { name: 'Lantern Carp', desc: 'Glows like a lamp, but only in waking water.', clue: 'one that glows, now the water is awake.', w: (G) => G.warm > 0.5 ? 3 : 0, col: 0xffb040, s: 1.2 },
  { name: 'Moonwhisker', desc: 'Only leaps when the water is stirred.', clue: 'a pale one that sleeps on the bottom until water is thrown at the lake.', w: (G, f) => f.stirred ? 6 : 0, col: 0xe8e0ff, s: 1.1 },
  { name: 'Old Stormscale', desc: 'An ancient eel. Few have ever seen it.', clue: 'the old eel. Nobody hurries him.', w: () => 0.7, col: 0x3a5a4a, s: 1.9 },
];

export class Wonders {
  constructor(G) {
    this.G = G; const s = G.scene, Q = G.quests; const st = G.state; st.wonders = st.wonders || {}; const W = st.wonders; W.fish = W.fish || {}; W.stars = W.stars || [0, 0, 0, 0, 0];
    const blossom = (id, isle, pos) => { Q.blossoms[id] = new Blossom(id, isle, pos, s); };
    this.lanterns = []; this.chimes = []; this.stones = [];

    // ----- Emberfall: the Great Ember Tree. Its crown is too high to climb; ride a sky lantern up and glide across. -----
    { const T = P('main', 16, -14), H = 14, by = T.y; this.tree = T;
      const bark = lit(0x7d5a44), geo = new THREE.CylinderGeometry(2.0, 3.1, H + 2, 10, 6); geo.translate(0, (H + 2) / 2 - 2, 0);
      { const pa = geo.attributes.position; for (let i = 0; i < pa.count; i++) { const x = pa.getX(i), y = pa.getY(i), z = pa.getZ(i), k = 1 + Math.sin(x * 2.1 + y * 0.9) * 0.07 + Math.sin(z * 1.7 - y * 1.3) * 0.07; pa.setX(i, x * k); pa.setZ(i, z * k); } geo.computeVertexNormals(); }
      const trunk = mesh(geo, bark, s, T.x, by, T.z);
      for (let i = 0; i < 5; i++) { const a = i * 1.26, r = mesh(new THREE.CylinderGeometry(0.35, 0.9, 5, 6), bark, s, T.x + Math.cos(a) * 3.2, by + 0.4, T.z + Math.sin(a) * 3.2); r.rotation.set(Math.sin(a) * 1.1, 0, -Math.cos(a) * 1.1); } // roots
      const nest = mesh(new THREE.CylinderGeometry(4.8, 3.2, 1.4, 12), lit(0x6a4630), s, T.x, by + H - 0.7, T.z);
      for (let i = 0; i < 6; i++) { const a = i * 1.047 + 0.3, b = mesh(new THREE.CylinderGeometry(0.3, 0.6, 7, 6), bark, s, T.x + Math.cos(a) * 4, by + H + 1.2, T.z + Math.sin(a) * 4); b.rotation.set(Math.sin(a) * 0.9, 0, -Math.cos(a) * 0.9); }
      { const puffs = [], R = rng(77); for (let i = 0; i < 16; i++) { const a = i * 2.4, r = i < 4 ? 1.5 : 3 + (i % 3) * 1.3, w = 2.7 + (i % 4) * 0.5; puffs.push({ x: T.x + Math.cos(a) * r, y: by + H + 5.4 + (i % 4) * 0.8 + (i < 4 ? 1.6 : 0), z: T.z + Math.sin(a) * r, rx: w, ry: w * 0.62, c: [0xe07a22, 0xc8402a, 0xf0a92e][i % 3] }); }
        const n = [320, 640, 1000][G.quality ?? 1]; crown(s, puffs, n, 0.3 * Math.sqrt(1000 / n), R); }
      G.platforms.push({ x: T.x, z: T.z, r: 4.7, top: by + H, bottom: by + H - 1.4, solid: true, mesh: nest }); colliders.push({ x: T.x, z: T.z, r: 2.9, top: by + H - 1.5 });
      this.leafAt = new THREE.Vector3(T.x, by + H + 6, T.z);
      const C0 = P('main', 0, 0), a0 = Math.atan2(C0.z - T.z, C0.x - T.x); // the lanterns stand on the side facing the middle of the isle
      [-0.75, 0, 0.75].forEach((da) => { const a = a0 + da, hp = new THREE.Vector3(T.x + Math.cos(a) * 11, 0, T.z + Math.sin(a) * 11); hp.y = groundAt(hp.x, hp.z, by + 4); this.lanterns.push(new SkyLantern(hp, by + H + 3.5 - hp.y, s, G)); });
      blossom('main-lantern', 'main', new THREE.Vector3(T.x, by + H + 1.3, T.z)); Q.summits.push(new Summit('main-lantern', new THREE.Vector3(T.x, by + H, T.z), 4.4)); }

    // ----- Mistmere: the pier. The lake is dry until its springs run; then there are fish. -----
    { const mist = ISLANDS.find((i) => i.id === 'mist'), C = P('mist', 0, 0), dir = new THREE.Vector3(17, 0, 13).normalize(); this.mistY = mist.cy;
      const a = C.clone().addScaledVector(dir, 34), b = C.clone().addScaledVector(dir, 17); a.y = groundAt(a.x, a.z, mist.cy + 10);
      const deck = Math.max(mist.cy + LAKE.full + 0.8, a.y - 0.1), len = a.distanceTo(new THREE.Vector3(b.x, a.y, b.z)), wood = lit(0x8a6444), dark = lit(0x5a4030);
      const g = new THREE.Group(); g.position.set((a.x + b.x) / 2, deck, (a.z + b.z) / 2); g.rotation.y = Math.atan2(-dir.z, dir.x) ; s.add(g);
      for (let i = 0; i < Math.floor(len / 0.62); i++) mesh(new THREE.BoxGeometry(0.52, 0.16, 2.6), i % 2 ? wood : lit(0x7e5a3c), g, -len / 2 + 0.31 + i * 0.62, -0.08, 0);
      for (let i = 0; i <= 4; i++) for (const sd of [-1, 1]) mesh(new THREE.CylinderGeometry(0.14, 0.17, 9, 6), dark, g, -len / 2 + i * len / 4, -4.4, sd * 1.25);
      for (const sd of [-1, 1]) mesh(new THREE.BoxGeometry(len, 0.1, 0.1), dark, g, 0, 0.9, sd * 1.25);
      const lampPost = mesh(new THREE.CylinderGeometry(0.1, 0.12, 2.4, 6), dark, g, -len / 2 + 0.3, 1.2, 1.25); lampPost.castShadow = false;
      this.pierLamp = glowSprite(0xffd890, 2.2, 0.8); this.pierLamp.position.set(-len / 2 + 0.3, 2.5, 1.25); g.add(this.pierLamp);
      for (let i = 0; i <= Math.ceil(len / 1.1); i++) { const q = a.clone().lerp(b, Math.min(1, i * 1.1 / len)); G.platforms.push({ x: q.x, z: q.z, r: 1.35, top: deck, bottom: deck - 0.6, solid: true }); }
      this.tip = b.clone().setY(deck); this.dir = dir; this.leaps = []; this.scare = 0;
      const bob = new THREE.Group(); mesh(new THREE.SphereGeometry(0.2, 8, 6), new THREE.MeshBasicMaterial({ color: 0xff5a4a }), bob); mesh(new THREE.SphereGeometry(0.2, 8, 6, 0, 6.3, 0, 1.4), new THREE.MeshBasicMaterial({ color: 0xffffff }), bob, 0, 0.05, 0);
      bob.add(glowSprite(0xffc0a0, 1.2, 0.5)); bob.visible = false; bob.userData.level = 'mist'; s.add(bob); this.bob = bob;
      this.line = new THREE.Line(new THREE.BufferGeometry().setFromPoints([new THREE.Vector3(), new THREE.Vector3()]), new THREE.LineBasicMaterial({ color: 0xe8e8f0, transparent: true, opacity: 0.6 })); this.line.visible = false; this.line.frustumCulled = false; this.line.userData.level = 'mist'; s.add(this.line);
      blossom('mist-fish', 'mist', this.tip.clone().setY(deck + 1.4).addScaledVector(dir, 2)); }

    // ----- Galecrest: the wind harp. Five chimes in an arc round the song stone, open to the sky. -----
    { const H = P('gale', -6, 26), C0 = P('gale', 0, 0), out = Math.atan2(H.z - C0.z, H.x - C0.x); this.harp = { pos: H, state: 'idle', round: 0, song: [], at: 0, t: 0 };
      mesh(new THREE.CylinderGeometry(1.5, 1.8, 0.5, 9), lit(0x9aa6c0), s, H.x, H.y + 0.1, H.z); G.platforms.push({ x: H.x, z: H.z, r: 1.6, top: H.y + 0.35, bottom: H.y - 0.5, solid: true });
      this.stoneGlow = glowSprite(0xbff4ff, 0.01, 0.8); this.stoneGlow.position.set(H.x, H.y + 1.2, H.z); s.add(this.stoneGlow);
      const NOTES = [0, 2, 4, 7, 9], brass = () => lit(0xc8a050), frame = lit(0x6b5a48);
      NOTES.forEach((n, i) => { const a = out + (i - 2) * 0.5, x = H.x + Math.cos(a) * 6.5, z = H.z + Math.sin(a) * 6.5, gy = groundAt(x, z, H.y + 6), len = 4.2 - i * 0.45;
        const g = new THREE.Group(); g.position.set(x, gy, z); g.rotation.y = -a; s.add(g);
        for (const sd of [-0.7, 0.7]) mesh(new THREE.CylinderGeometry(0.12, 0.15, 5.6, 6), frame, g, 0, 2.8, sd);
        mesh(new THREE.BoxGeometry(0.25, 0.25, 1.8), frame, g, 0, 5.6, 0);
        const tube = mesh(new THREE.CylinderGeometry(0.2, 0.2, len, 8), brass(), g, 0, 5.4 - len / 2, 0); tube.geometry.translate(0, -len / 2, 0); tube.position.y = 5.4;
        const glow = glowSprite(0xbff4ff, 0.01, 0.9); glow.position.y = 5.2 - len / 2; g.add(glow); colliders.push({ x, z, r: 0.9, top: gy + 5.6 });
        this.chimes.push({ n: n + 12, pos: new THREE.Vector3(x, gy + 3, z), tube, glow, ring: 0, swing: 0 }); });
      blossom('gale-harp', 'gale', H.clone().setY(H.y + 1.8)); }

    // ----- Duskmoor: the observatory and the five star stones -----
    { const O = P('dusk', -20, -26), C0 = P('dusk', 0, 0), stone = lit(0x6e6a80), face = Math.atan2(C0.z - O.z, C0.x - O.x); this.obs = O;
      mesh(new THREE.CylinderGeometry(3.6, 3.9, 4, 12), stone, s, O.x, O.y + 1.6, O.z);
      const dome = mesh(new THREE.SphereGeometry(3.7, 14, 8, 0, Math.PI * 2, 0, Math.PI / 2), lit(0x4a5a8a), s, O.x, O.y + 3.6, O.z);
      const scope = mesh(new THREE.CylinderGeometry(0.45, 0.7, 6, 10), lit(0xb08a50), s, 0, 0, 0); scope.position.set(O.x - Math.cos(face) * 1.6, O.y + 6.3, O.z - Math.sin(face) * 1.6); scope.rotation.set(0, 0, 0); scope.lookAt(O.x - Math.cos(face) * 9, O.y + 13, O.z - Math.sin(face) * 9); scope.rotateX(Math.PI / 2);
      this.scopeDir = new THREE.Vector3(-Math.cos(face), 0.32, -Math.sin(face)).normalize();
      const door = mesh(new THREE.BoxGeometry(0.2, 2.4, 1.6), lit(0x3a2a20), s, O.x + Math.cos(face) * 3.75, O.y + 1.2, O.z + Math.sin(face) * 3.75); door.rotation.y = -face;
      colliders.push({ x: O.x, z: O.z, r: 4, top: O.y + 7.3 }); G.platforms.push({ x: O.x, z: O.z, r: 3.9, top: O.y + 7.3, bottom: O.y + 3, solid: true, mesh: dome });
      this.door = new THREE.Vector3(O.x + Math.cos(face) * 5.2, O.y, O.z + Math.sin(face) * 5.2);
      this.doorLamp = glowSprite(0xb8a8ff, 2.4, 0.7); this.doorLamp.position.set(this.door.x, O.y + 2.8, this.door.z); s.add(this.doorLamp);
      const SPOTS = [[26, 18], [20, -16], [-8, -26], [-30, -16], [-14, 4]], rune = new THREE.MeshBasicMaterial({ color: 0x8a7ad8 });
      SPOTS.forEach(([lx, lz], i) => { const p = P('dusk', lx, lz), g = new THREE.Group(); g.position.copy(p); s.add(g);
        const geo = new THREE.CylinderGeometry(0.5, 0.85, 3, 5); geo.translate(0, 1.5, 0); mesh(geo, lit(0x5a5670), g); const r = mesh(new THREE.OctahedronGeometry(0.32), rune, g, 0, 3.4, 0);
        const flame = glowSprite(0xd0c8ff, 0.01, 1); flame.position.y = 3.4; g.add(flame); const hint = glowSprite(0x7a6ad8, 2, 0.45); hint.position.y = 3.4; g.add(hint);
        const beam = beacon(0xc8c0ff); beam.material.opacity = 0.12; beam.visible = false; g.add(beam); colliders.push({ x: p.x, z: p.z, r: 0.8, top: p.y + 3 });
        const star = new THREE.Sprite(new THREE.SpriteMaterial({ map: glowSprite(0xffffff, 1).material.map, color: 0xeef0ff, transparent: true, blending: THREE.AdditiveBlending, depthWrite: false, fog: false })); star.scale.setScalar(9); star.position.set(p.x, p.y + 95, p.z); star.visible = false; star.userData.level = 'dusk'; s.add(star);
        this.stones.push({ i, pos: p, top: p.clone().setY(p.y + 3.4), flame, hint, beam, star, rune: r, lit: false, get radius() { return this.lit ? 9 : 0; } }); });
      const pts = this.stones.map((t) => t.star.position); const order = [0, 1, 2, 3, 4, 0];
      this.lines = new THREE.Line(new THREE.BufferGeometry().setFromPoints(order.map((k) => pts[k])), new THREE.LineBasicMaterial({ color: 0xb8b0ff, transparent: true, opacity: 0.5, fog: false, blending: THREE.AdditiveBlending })); this.lines.visible = false; this.lines.userData.level = 'dusk'; s.add(this.lines);
      // the far world the telescope finds: always in the same part of the sky, so it moves with the camera
      const cv = document.createElement('canvas'); cv.width = 512; cv.height = 256; const c = cv.getContext('2d'); const gr = c.createLinearGradient(0, 0, 0, 256); gr.addColorStop(0, '#3a2c4a'); gr.addColorStop(0.5, '#1c1426'); gr.addColorStop(1, '#2a1c30'); c.fillStyle = gr; c.fillRect(0, 0, 512, 256);
      for (let k = 0; k < 40; k++) { c.fillStyle = `rgba(${120 + Math.random() * 80},${90 + Math.random() * 60},${160 + Math.random() * 60},0.25)`; c.beginPath(); c.ellipse(Math.random() * 512, Math.random() * 256, 10 + Math.random() * 40, 4 + Math.random() * 12, 0, 0, 6.3); c.fill(); } // glass plains
      c.shadowColor = '#ffb040'; c.shadowBlur = 10; c.lineCap = 'round';
      for (let k = 0; k < 34; k++) { c.strokeStyle = Math.random() < 0.3 ? '#ffd27a' : '#ff6a20'; c.lineWidth = 1.5 + Math.random() * 3; c.beginPath(); let x = Math.random() * 512, y = 30 + Math.random() * 196; c.moveTo(x, y); for (let j = 0; j < 6; j++) { x += (Math.random() - 0.3) * 40; y += (Math.random() - 0.5) * 22; c.lineTo(x, y); } c.stroke(); } // rivers of fire
      const tex = new THREE.CanvasTexture(cv); tex.colorSpace = THREE.SRGBColorSpace;
      const planet = new THREE.Group(), ball = new THREE.Mesh(new THREE.SphereGeometry(62, 32, 20), new THREE.MeshBasicMaterial({ map: tex, fog: false })); ball.rotation.z = 0.3; planet.add(ball); this.ball = ball;
      const ring = new THREE.Mesh(new THREE.RingGeometry(84, 118, 64), new THREE.MeshBasicMaterial({ color: 0xffa860, transparent: true, opacity: 0.35, side: THREE.DoubleSide, fog: false, blending: THREE.AdditiveBlending, depthWrite: false })); ring.rotation.set(1.25, 0.2, 0.3); planet.add(ring);
      const moon = new THREE.Mesh(new THREE.SphereGeometry(9, 16, 10), new THREE.MeshBasicMaterial({ color: 0xc8b8e0, fog: false })); moon.position.set(150, 40, -20); planet.add(moon);
      const halo = glowSprite(0xff7a30, 260, 0.45); halo.material.fog = false; planet.add(halo); planet.visible = false; planet.userData.global = true; s.add(planet); this.planet = planet;
      blossom('dusk-stars', 'dusk', this.door.clone().setY(O.y + 1.6)); }
    Q.all = Object.values(Q.blossoms);
  }

  restore() {
    const W = this.G.state.wonders; this.stones.forEach((t, i) => { if (W.stars[i]) this.lightStone(t, true); });
    if (W.cinder) this.planet.visible = true; if (this.G.state.solved['gale-harp']) this.harp.state = 'done';
  }
  lights() { return this.lanterns.concat(this.stones); }

  // ---------- spells ----------
  fireAt(pos, r) {
    let hit = false; const G = this.G;
    for (const l of this.lanterns) if (l.top.distanceTo(pos) < r + 1.5 && l.ignite(G)) hit = true;
    for (const t of this.stones) if (!t.lit && t.top.distanceTo(pos) < r + 1.6) { this.lightStone(t, false); hit = true; }
    if (this.inLake(pos, r + 2) && pos.y < this.lakeY() + 1.2) this.scare = 5; // fire on the water sends the fish deep (but does not stop the bolt)
    return hit;
  }
  waterAt(pos, r) {
    let hit = false; for (const l of this.lanterns) if (near(l.pos, pos, r + 1.4) && Math.abs(l.pos.y - pos.y) < 4 && l.douse()) hit = true;
    if (this.inLake(pos, r + 9) && this.scare <= 0 && this.leaps.filter((l) => l.stirred).length < 3) for (let k = 0; k < 3; k++) this.leap(true, pos, k * 0.25); // a splash on the shore counts too
    return hit;
  }
  gust(pl, f) {
    for (const l of this.leaps) { if (l.caught) continue; const dx = l.at.x - pl.pos.x, dz = l.at.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 16 && l.at.y > this.lakeY() + 0.6 && (dx * f.x + dz * f.z) / d > 0.55) this.catchLeap(l); }
    for (const l of this.lanterns) { const dx = l.pos.x - pl.pos.x, dz = l.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d > 0.5 && d < 12 && Math.abs(l.pos.y - pl.pos.y) < 5 && (d < 2 || (dx * f.x + dz * f.z) / d > 0.5)) l.push(dx / d, dz / d); }
    let best = null, bd = 0.8; // the chime most squarely in front of you rings
    for (const c of this.chimes) { const dx = c.pos.x - pl.pos.x, dz = c.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d > 14 || Math.abs(c.pos.y - pl.pos.y) > 7) continue; const dot = (dx * f.x + dz * f.z) / d; if (dot > bd) { bd = dot; best = c; } }
    if (best) this.strike(best, true);
  }
  targets(consider, wantFire) {
    if (!wantFire) return; for (const l of this.lanterns) if (!l.lit) consider(l.top, 0.05); for (const t of this.stones) if (!t.lit) consider(t.top, -0.1); // below lamps, so a stone behind a lantern never steals the shot
  }
  solidHit(p) { return this.lanterns.some((l) => l.top.distanceTo(p) < 1.3) || this.stones.some((t) => t.top.distanceTo(p) < 1.2); }

  // ---------- Duskmoor ----------
  lightStone(t, quiet) {
    const G = this.G; t.lit = true; t.beam.visible = true; t.star.visible = true; t.hint.visible = false; t.rune.material = new THREE.MeshBasicMaterial({ color: 0xf0ecff }); G.state.wonders.stars[t.i] = 1;
    const n = this.stones.filter((x) => x.lit).length; if (n === 5) this.lines.visible = true;
    if (quiet) return; sfx('brazier'); bell(19 + t.i * 2); burst(t.top, { n: 40, color: 0xd0c8ff, speed: 6, life: 1, size: 0.5, up: 3 }); rumble(0.4, 0.3, 200); G.save();
    if (n === 5) { sfx('chime'); G.ui.banner('the stars answer', 'The Lantern-Bearer', 'Five stars over Duskmoor. The old telescope can see far tonight.'); }
    else G.ui.hint(`A star stone burns. A new star hangs over Duskmoor &nbsp; ${n} / 5`, 6);
  }
  telescope() {
    const G = this.G, W = G.state.wonders, O = this.obs, d = this.scopeDir; this.planet.visible = true; this.view = 6; G.player.frozen = true; G.ui.fadeTo(1, 0.3); this.fadeIn = 0.4;
    const eye = new THREE.Vector3(O.x, O.y + 9, O.z); this.pendingView = { pos: eye, at: eye.clone().addScaledVector(d, 100) };
    sfx('heart'); if (!W.cinder) { W.cinder = 1; G.quests.solve('dusk-stars', false); G.ui.banner('far across the dark', 'Cinderglass', 'There\'s a whole other world out there! Sable needs to hear about this.'); G.save(); }
    else G.ui.hint('You can see Cinderglass, burning far away in the dark.', 5);
  }

  // ---------- Galecrest ----------
  strike(c, byPlayer) {
    c.ring = 1; c.swing = 1; bell(c.n); burst(c.pos.clone().setY(c.pos.y + 1.5), { n: 12, color: 0xbff4ff, speed: 3, life: 0.6, size: 0.35 });
    const h = this.harp; if (!byPlayer || h.state !== 'listen') return; const G = this.G, i = this.chimes.indexOf(c);
    if (i !== h.song[h.at]) { h.state = 'idle'; sfx('clang'); G.ui.hint('The harp falls silent. Stand on the song stone and listen again.', 5); return; }
    if (++h.at < h.song.length) return;
    h.round++; if (h.round >= 3) { h.state = 'done'; sfx('combo'); G.quests.solve('gale-harp', false); G.ui.banner('the wind harp sings', 'Galecrest', 'A heart blossom opens on the song stone'); G.save(); }
    else { h.state = 'wait'; h.t = 1.4; sfx('chime'); G.ui.hint(`Right! &nbsp;Round ${h.round + 1} of 3`, 3); }
  }
  playSong() { const h = this.harp, len = 3 + h.round; const song = []; for (let k = 0; k < len; k++) { let n; do n = Math.floor(Math.random() * 5); while (k && n === song[k - 1]); song.push(n); } h.song = song; h.state = 'demo'; h.at = 0; h.t = 0.6; }

  // ---------- Mistmere ----------
  lakeFull() { return LAKE.level >= LAKE.full - 0.05; }
  lakeY() { return this.mistY + LAKE.level; }
  lakeC() { return this._lc || (this._lc = P('mist', LAKE.lx, LAKE.lz)); }
  inLake(pos, pad = 0) { if (!this.lakeFull()) return false; const c = this.lakeC(); return Math.hypot(pos.x - c.x, pos.z - c.z) < LAKE.r * SC + pad && Math.abs(pos.y - this.lakeY()) < 4; }
  pick(stirred) { const G = this.G, W = G.state.wonders, opts = FISH.map((x) => [x, x.w(G, { stirred }) * (W.fish[x.name] ? 1 : 1.6 + (W.dry || 0) * 0.15)]).filter((o) => o[1] > 0), tot = opts.reduce((a, o) => a + o[1], 0); let r = Math.random() * tot; for (const [x, w] of opts) if ((r -= w) <= 0) return x; return opts[0][0]; }
  fishMesh(k) { // a fish: a body, a tail, an eye
    const g = new THREE.Group(), m = new THREE.MeshLambertMaterial({ color: k.col, emissive: k.name === 'Lantern Carp' ? 0x7a3a00 : 0x000000 });
    const body = new THREE.Mesh(new THREE.SphereGeometry(0.5, 10, 7), m); body.scale.set(0.42, 0.55, 1.1); g.add(body);
    const tail = new THREE.Mesh(new THREE.ConeGeometry(0.32, 0.5, 4), m); tail.rotation.x = -Math.PI / 2; tail.scale.set(0.3, 1, 1); tail.position.z = -0.72; g.add(tail);
    const eye = new THREE.Mesh(new THREE.SphereGeometry(0.06, 6, 4), new THREE.MeshBasicMaterial({ color: 0x101010 })); eye.position.set(0.17, 0.1, 0.36); g.add(eye); const e2 = eye.clone(); e2.position.x = -0.17; g.add(e2);
    g.scale.setScalar(k.s); g.userData.global = true; this.G.scene.add(g); return g;
  }
  leap(stirred, near, delay = 0) { // a fish jumps in an arc somewhere you can see it
    const c = this.lakeC(), pl = this.G.player.pos, R = LAKE.r * SC * 0.85; let x, z;
    for (let k = 0; k < 12; k++) { const base = near || pl, a = Math.random() * 6.283, d = Math.random() * 9; x = base.x + Math.cos(a) * d; z = base.z + Math.sin(a) * d; if (Math.hypot(x - c.x, z - c.z) < R) break; const t = Math.random(); x = c.x + (pl.x - c.x) * 0.6 * t; z = c.z + (pl.z - c.z) * 0.6 * t; }
    const kind = this.pick(stirred), a = Math.random() * 6.283, o = this.fishMesh(kind), y = this.lakeY();
    this.leaps.push({ kind, o, stirred, t: -delay, dur: 1.15 + Math.random() * 0.3, h: 2.6 + Math.random() * 1.6, from: new THREE.Vector3(x, y, z), to: new THREE.Vector3(x + Math.cos(a) * 4.5, y, z + Math.sin(a) * 4.5), at: new THREE.Vector3(x, y - 1, z), caught: false });
  }
  catchLeap(l) { l.caught = true; l.ct = 0; l.cfrom = l.at.clone(); sfx('gust'); sfx('pop'); burst(l.at, { n: 16, color: 0xcff4ff, speed: 4, life: 0.4, size: 0.35 }); }
  landFish(fish) {
    const G = this.G, W = G.state.wonders; const fresh = !W.fish[fish.name]; W.fish[fish.name] = (W.fish[fish.name] || 0) + 1; const kinds = Object.keys(W.fish).length;
    sfx('splash'); sfx('spark'); rumble(0.4, 0.3, 150);
    if (kinds === FISH.length && fresh) G.quests.solve('mist-fish', false);
    W.dry = fresh ? 0 : (W.dry || 0) + 1; // the longer nothing new comes, the likelier the missing ones
    if (!fresh && W.dry % 10 === 0) { const m = FISH.find((x) => !W.fish[x.name]); if (m) { G.ui.hint(`Still out there: <i>${m.clue}</i>`, 7); G.addMotes(2); G.save(); return; } }
    if (fresh) { G.ui.banner(`a new fish &nbsp;${kinds} / ${FISH.length}`, fish.name, fish.desc); G.addMotes(8); } else { G.ui.hint(`${fish.name} &nbsp;&middot;&nbsp; ${kinds} / ${FISH.length} kinds`, 3); G.addMotes(2); }
    G.save();
  }
  updateFish(dt) {
    const G = this.G, pl = G.player.pos, y = this.lakeY(); this.scare = Math.max(0, (this.scare || 0) - dt);
    const nearLake = G.level === 'mist' && this.lakeFull() && Math.hypot(pl.x - this.lakeC().x, pl.z - this.lakeC().z) < LAKE.r * SC + 22;
    if (nearLake && this.scare <= 0 && (this.leapT = (this.leapT ?? 2) - dt) <= 0 && this.leaps.length < 3) { this.leapT = 1.5 + Math.random() * 2; this.leap(false); }
    for (const l of this.leaps) {
      l.t += dt; if (l.t < 0) { l.o.visible = false; continue; } l.o.visible = true;
      if (l.caught) { // thrown to your feet, flapping
        l.ct += dt; const u = Math.min(1, l.ct / 0.7); l.at.lerpVectors(l.cfrom, pl, u); l.at.y += Math.sin(u * Math.PI) * 4 + (pl.y + 0.8 - l.cfrom.y) * 0; l.o.position.copy(l.at); l.o.rotation.x += dt * 16;
        if (u >= 1) { l.done = true; this.landFish(l.kind); burst(l.at, { n: 24, color: 0x9fd8ff, speed: 4, life: 0.6, size: 0.35, up: 2 }); }
        continue; }
      const u = l.t / l.dur; if (u === 0 || (u > 0 && !l.splashed)) { l.splashed = true; sfx('splash', 0.6); burst(l.from, { n: 12, color: 0xcfeaff, speed: 3, life: 0.5, size: 0.3, up: 2 }); }
      if (u >= 1) { l.done = true; burst(l.to, { n: 10, color: 0xcfeaff, speed: 2.5, life: 0.4, size: 0.3, up: 1.5 }); continue; }
      l.at.lerpVectors(l.from, l.to, u); l.at.y = y + Math.sin(u * Math.PI) * l.h - 0.2; l.o.position.copy(l.at);
      l.o.lookAt(l.to.x, y + Math.cos(u * Math.PI) * l.h, l.to.z); l.o.rotateY(Math.PI); l.o.rotation.z = Math.sin(l.t * 20) * 0.3;
    }
    for (const l of this.leaps) if (l.done) { this.G.scene.remove(l.o); l.o.traverse((m) => m.geometry?.dispose()); }
    this.leaps = this.leaps.filter((l) => !l.done);
  }

  interact(pl) {
    const G = this.G;
    if (near(pl, this.tip, 3) && Math.abs(pl.y - this.tip.y) < 1.5) {
      if (!this.lakeFull()) return { html: '<span class="btn x">X</span> Look at the lake', act: () => G.ui.hint('There\'s nothing here but dry mud and a very old boot.', 5) };
      const kinds = Object.keys(G.state.wonders.fish).length;
      return { html: `<span class="btn x">X</span> Read the fisher's board &nbsp;(${kinds} / ${FISH.length} kinds)`, act: () => G.ui.hint('Chalked on the board: <i>They jump when the water is stirred. Blow one out of the air and it is yours.</i>' + (() => { const m = FISH.find((x) => !G.state.wonders.fish[x.name]); return kinds > 1 && m ? `<br>Below, in newer chalk: <i>${m.clue}</i>` : ''; })(), 9) };
    }
    const h = this.harp; if (near(pl, h.pos, 1.8) && h.state !== 'demo' && h.state !== 'wait' && h.state !== 'listen') return { html: h.state === 'done' ? '<span class="btn x">X</span> Hear the song stone' : '<span class="btn x">X</span> Listen to the song stone', act: () => { if (h.state === 'done') { h.round = 2; this.playSong(); h.free = true; } else this.playSong(); G.hintOnce('harp', 'Remember the tune, then gust the chimes in the same order. Face a chime to ring it.', 8); } };
    if (near(pl, this.door, 2.6)) { const n = this.stones.filter((t) => t.lit).length; return n < 5 ? { html: `<span class="btn x">X</span> Look through the telescope`, act: () => G.ui.hint(`Only darkness. The star stones are cold &nbsp; ${n} / 5`, 5) } : { html: '<span class="btn x">X</span> Look through the telescope', act: () => this.telescope() }; }
    return null;
  }

  update(dt) {
    const G = this.G, pl = G.player; for (const l of this.lanterns) l.update(dt, G);
    if (Math.random() < dt * 3) spawn(v3.set(this.leafAt.x + (Math.random() - 0.5) * 12, this.leafAt.y, this.leafAt.z + (Math.random() - 0.5) * 12), { x: 0.6, y: -1.2, z: 0.2 }, { color: Math.random() < 0.5 ? 0xe0702c : 0xf0b040, life: 4, size: 0.4, drag: 0.1 });
    this.updateFish(dt);
    // harp
    const h = this.harp; for (const c of this.chimes) { c.ring = Math.max(0, c.ring - dt * 1.2); c.swing *= Math.max(0, 1 - dt * 2); c.tube.rotation.x = Math.sin(G.time * 9) * 0.25 * c.swing; c.glow.scale.setScalar(c.ring > 0 ? 3.5 * c.ring + 0.01 : 0.01); }
    this.stoneGlow.scale.setScalar(h.state === 'demo' || h.state === 'listen' ? 2.6 + Math.sin(G.time * 4) * 0.4 : h.state === 'done' ? 1.6 : 0.01);
    if (h.state === 'demo' && (h.t -= dt) <= 0) { if (h.at < h.song.length) { this.strike(this.chimes[h.song[h.at++]], false); h.t = 0.75; } else if (h.free) { h.state = 'done'; h.free = false; } else { h.state = 'listen'; h.at = 0; G.ui.hint(`Your turn &nbsp;&middot;&nbsp; ${h.song.length} notes`, 4); } }
    if (h.state === 'wait' && (h.t -= dt) <= 0) this.playSong();
    if (h.state === 'listen' && !near(pl.pos, h.pos, 16)) h.state = 'idle';
    // observatory
    for (const t of this.stones) { const k = t.lit ? 1 + Math.sin(G.time * 5 + t.i) * 0.08 : 0; t.flame.scale.set(1.8 * k + 0.01, 2.4 * k + 0.01, 1); t.rune.rotation.y += dt * (t.lit ? 1.5 : 0.4); }
    if (this.fadeIn > 0 && (this.fadeIn -= dt) <= 0) { G.camView = this.pendingView; G.ui.fadeTo(0, 0.8); }
    if (this.view > 0 && (this.view -= dt) <= 0) { G.player.frozen = false; G.camView = null; }
    this.planet.visible = (!!G.state.wonders.cinder || this.view > 0 || this.fadeIn > 0) && !CINDER_ISLES.includes(G.level) && !['rime', 'clock', 'clockisle', 'tide'].includes(G.level); // only seen from Wispwild's sky
    if (this.planet.visible) { this.planet.position.copy(G.camera.position).addScaledVector(this.scopeDir, 800); this.ball.rotation.y += dt * 0.02; }
  }
}

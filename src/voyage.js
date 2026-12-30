// The sky-ship and the star map. Orrin the wayfarer left a ship moored below Lantern Rest; once the telescope on
// Duskmoor has found Cinderglass, Sable points you to it. Take the helm and a map of the sky opens: a sun, the worlds
// that circle it, and the ones nobody has found yet. Pick a world and the ship carries you there.
import * as THREE from 'three';
import { groundAt, CINDER, ISLANDS, CINDER_ISLES, SOLO } from './world.js';
import { patchLit } from './shaders.js';
import { glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble, input } from './input.js';
import { showLevel, levelFor, lookOf } from './levels.js';

const v3 = new THREE.Vector3();
// The worlds of the star map, inner to outer. `home` is the isle the ship moors at.
export const SUN_GATE = 14; // every piece of the sun (road.js): with all of them the sun's gate opens, where Orrin went
export const WORLDS = [
  { id: 'clock', name: 'Clockroot', sub: 'Where the old machines still turn', r: 20, a: 4.6, size: 2.1, col: 0x9aa05a, home: 'clock' },
  { id: 'wisp', name: 'Wispwild', sub: 'Floating isles of grass and light. Home.', r: 34, a: 0.9, size: 3.2, col: 0x6fb4ff, home: 'home' },
  { id: 'cinder', name: 'Cinderglass', sub: 'Black glass over a sea of fire', r: 50, a: 3.4, size: 3.6, col: 0xff7a30, home: 'cinder', ring: true },
  { id: 'tide', name: 'Tidewell', sub: 'The sea that breathes', r: 66, a: 5.6, size: 3.0, col: 0x3a8ad8, home: 'tide' },
  { id: 'rime', name: 'Rimehollow', sub: 'Snow and silence under the aurora', r: 82, a: 2.0, size: 2.6, col: 0xc8e8ff, home: 'rime' },
  { id: 'bloom', name: 'Bloomreach', sub: 'The world that grows', r: 96, a: 1.1, size: 2.8, col: 0x5ad060, home: 'bloom' },
  { id: 'moon', name: 'Hollowmoon', sub: 'Where light holds you up', r: 108, a: 3.9, size: 1.8, col: 0xc8d0e8, home: 'moon' },
  { id: 'dune', name: 'Dunereach', sub: 'Where the sand moves', r: 120, a: 0.2, size: 3.0, col: 0xe0b070, home: 'dune' },
  { id: 'storm', name: 'Stormcrest', sub: 'Where the clouds carry you', r: 132, a: 2.7, size: 2.9, col: 0x8a9ac8, home: 'storm', ring: true },
  { id: 'prism', name: 'Prismhold', sub: 'Where the crystals remember', r: 144, a: 5.0, size: 2.5, col: 0xb89ae8, home: 'prism' },
  { id: 'echo', name: 'Echovale', sub: 'Where every spell is cast twice', r: 156, a: 0.9, size: 2.6, col: 0x9af0d8, home: 'echo' },
  { id: 'cap', name: 'Capwood', sub: 'Where the mushrooms throw you', r: 168, a: 3.6, size: 2.7, col: 0xc07ad8, home: 'cap' },
  { id: 'bub', name: 'Bubblemere', sub: 'Where bubbles carry you', r: 180, a: 5.6, size: 2.6, col: 0x9ae8ff, home: 'bub' },
  { id: 'tee', name: 'Teeterfall', sub: 'Where the heavier pan sinks', r: 192, a: 2.2, size: 2.8, col: 0xe8c060, home: 'tee' },
  { id: 'roll', name: 'Tumbledown', sub: 'Where the boulders roll', r: 204, a: 4.4, size: 2.9, col: 0xd8a070, home: 'roll' },
  { id: 'ring', name: 'Ringwold', sub: 'Where every ring has a twin', r: 216, a: 0.5, size: 2.6, col: 0xb8a8ff, home: 'ring' },
  { id: 'year', name: 'Yearwood', sub: 'Where every spell is a season', r: 228, a: 2.9, size: 2.8, col: 0xe0a040, home: 'year' },
  { id: 'tind', name: 'Tinderfell', sub: 'Where fire runs through the grass', r: 240, a: 1.6, size: 2.7, col: 0xff7a30, home: 'tind' },
  { id: 'weir', name: 'Weirholm', sub: 'Where the water finds its way down', r: 252, a: 4.1, size: 2.6, col: 0x5ab0e8, home: 'weir' },
  { id: 'wool', name: 'Woolbright', sub: 'Where the flock follows the light', r: 264, a: 5.9, size: 2.5, col: 0xf0dca0, home: 'wool' },
  { id: 'trun', name: 'Trundlewick', sub: 'Where the old lines still run', r: 276, a: 2.6, size: 2.4, col: 0xd08a50, home: 'trun' },
  { id: 'lode', name: 'Lodemoor', sub: 'Where the stones pull iron', r: 288, a: 0.9, size: 2.5, col: 0x7a9ad8, home: 'lode' },
  { id: 'slip', name: 'Slipdale', sub: 'Where the wind bends the clay', r: 300, a: 3.8, size: 2.5, col: 0xd0784a, home: 'slip' },
  { id: 'sway', name: 'Swaybough', sub: 'Where the great trees let down their vines', r: 312, a: 5.3, size: 2.6, col: 0x7ac86a, home: 'sway' },
  { id: 'span', name: 'Spanfell', sub: 'Where the old ropeways still run between the crags', r: 324, a: 1.4, size: 2.5, col: 0xd8c08a, home: 'span' },
  { id: 'mum', name: 'Mummerfold', sub: 'Where the bronze players copy your every step', r: 336, a: 3.3, size: 2.5, col: 0xe8c060, home: 'mum' },
  { id: 'gliss', name: 'Glissmere', sub: 'Where ice blocks slide until something stops them', r: 348, a: 5.0, size: 2.5, col: 0xbfe4f6, home: 'gliss' },
];
const SUN_W = { id: 'sun', name: 'The Sun', home: 'sun' };
const worldOf = (region) => region === 'sun' ? 'sun' : CINDER_ISLES.includes(region) ? 'cinder' : SOLO.includes(region) ? region : 'wisp';

function planetTexture(col, seed, kind) {
  const c = document.createElement('canvas'); c.width = 256; c.height = 128; const x = c.getContext('2d'); let a = seed; const R = () => { a = (a * 16807) % 2147483647; return a / 2147483647; };
  const base = new THREE.Color(col); x.fillStyle = '#' + base.clone().multiplyScalar(0.55).getHexString(); x.fillRect(0, 0, 256, 128);
  for (let i = 0; i < 70; i++) { x.fillStyle = '#' + base.clone().lerp(new THREE.Color(R() < 0.5 ? 0xffffff : 0x000000), R() * 0.4).getHexString(); x.globalAlpha = 0.5; x.beginPath(); x.ellipse(R() * 256, R() * 128, 8 + R() * 30, 3 + R() * 9, 0, 0, 6.3); x.fill(); }
  if (kind === 'wisp') { x.globalAlpha = 1; for (let i = 0; i < 9; i++) { x.fillStyle = R() < 0.5 ? '#5fae3c' : '#8fce4a'; x.beginPath(); x.ellipse(R() * 256, 20 + R() * 88, 5 + R() * 10, 3 + R() * 6, 0, 0, 6.3); x.fill(); } }
  if (kind === 'cinder') { x.globalAlpha = 1; x.strokeStyle = '#ff8a30'; x.shadowColor = '#ffb040'; x.shadowBlur = 6; x.lineWidth = 2; for (let i = 0; i < 24; i++) { x.beginPath(); let px = R() * 256, py = R() * 128; x.moveTo(px, py); for (let j = 0; j < 5; j++) { px += (R() - 0.3) * 30; py += (R() - 0.5) * 16; x.lineTo(px, py); } x.stroke(); } }
  if (kind === 'clock') { x.globalAlpha = 0.7; x.strokeStyle = '#e8c070'; x.lineWidth = 2; for (let i = 0; i < 7; i++) { x.beginPath(); x.arc(R() * 256, R() * 128, 6 + R() * 18, 0, 6.3); x.stroke(); } }
  if (kind === 'rime') { x.globalAlpha = 0.8; x.fillStyle = '#f4faff'; x.fillRect(0, 0, 256, 22); x.fillRect(0, 106, 256, 22); x.strokeStyle = '#8fe8c8'; x.globalAlpha = 0.5; x.lineWidth = 3; for (let i = 0; i < 6; i++) { x.beginPath(); x.moveTo(0, 30 + i * 12); for (let k = 0; k <= 16; k++) x.lineTo(k * 16, 30 + i * 12 + Math.sin(k + i) * 5); x.stroke(); } }
  if (kind === 'dune') { x.globalAlpha = 0.5; x.strokeStyle = '#fff0c8'; x.lineWidth = 3; for (let i = 0; i < 10; i++) { x.beginPath(); for (let k = 0; k <= 256; k += 8) x.lineTo(k, 12 + i * 11 + Math.sin(k * 0.05 + i) * 4); x.stroke(); } }
  if (kind === 'bloom') { x.globalAlpha = 0.85; for (let i = 0; i < 40; i++) { x.fillStyle = ['#ff6a9a', '#ffc040', '#2c7a40', '#8ae060'][i % 4]; x.beginPath(); x.arc(R() * 256, R() * 128, 3 + R() * 9, 0, 6.283); x.fill(); } }
  if (kind === 'tide') { x.globalAlpha = 0.6; x.strokeStyle = '#bfeaff'; x.lineWidth = 2; for (let i = 0; i < 9; i++) { x.beginPath(); const y = 10 + i * 13; x.moveTo(0, y); for (let k = 0; k <= 32; k++) x.lineTo(k * 8, y + Math.sin(k * 0.9 + i) * 3); x.stroke(); } x.fillStyle = '#e8d8a8'; x.globalAlpha = 0.9; for (let i = 0; i < 5; i++) { x.beginPath(); x.ellipse(R() * 256, 20 + R() * 88, 3 + R() * 5, 2 + R() * 3, 0, 0, 6.3); x.fill(); } }
  const t = new THREE.CanvasTexture(c); t.colorSpace = THREE.SRGBColorSpace; return t;
}

// ---------- the ship ----------
function buildShip() {
  const g = new THREE.Group(), wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x7a5236, flatShading: true })), dark = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a3222, flatShading: true }));
  const add = (geo, mat, x, y, z) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; m.receiveShadow = true; g.add(m); return m; };
  const hull = add(new THREE.SphereGeometry(1, 18, 10, 0, Math.PI * 2, Math.PI / 2, Math.PI / 2), wood, 0, 0, 0); hull.scale.set(3.2, 2.2, 7.4);
  add(new THREE.CylinderGeometry(1, 1, 0.25, 24), dark, 0, -0.05, 0).scale.set(3.1, 1, 7.2);
  const rim = add(new THREE.TorusGeometry(1, 0.06, 6, 32), dark, 0, 0.55, 0); rim.rotation.x = Math.PI / 2; rim.scale.set(3.15, 7.25, 1);
  for (let k = 0; k < 10; k++) { const a = k / 10 * Math.PI * 2; add(new THREE.CylinderGeometry(0.06, 0.06, 0.6, 5), dark, Math.cos(a) * 3.05, 0.28, Math.sin(a) * 7.1); }
  add(new THREE.CylinderGeometry(0.16, 0.2, 7.5, 7), dark, 0, 3.7, 1.5); // mast
  { const sg = new THREE.PlaneGeometry(4.4, 4, 8, 6), pa = sg.attributes.position; for (let i = 0; i < pa.count; i++) pa.setZ(i, Math.cos(pa.getX(i) / 2.2 * 1.4) * 0.7); sg.computeVertexNormals();
    const sail = add(sg, patchLit(new THREE.MeshLambertMaterial({ color: 0xf0e2c4, side: THREE.DoubleSide })), 0, 4.4, 1.9); sail.rotation.y = Math.PI / 2; sail.castShadow = false; }
  { const c = document.createElement('canvas'); c.width = 256; c.height = 64; const x = c.getContext('2d'); for (let i = 0; i < 8; i++) { x.fillStyle = i % 2 ? '#f2e0b8' : '#d8643a'; x.fillRect(i * 32, 0, 32, 64); } const t = new THREE.CanvasTexture(c); t.colorSpace = THREE.SRGBColorSpace;
    const bal = add(new THREE.SphereGeometry(1, 24, 14), patchLit(new THREE.MeshLambertMaterial({ map: t })), 0, 10.6, 0); bal.scale.set(3.8, 3, 7.6); }
  for (const [x, z] of [[2.2, 4.5], [-2.2, 4.5], [2.2, -4.5], [-2.2, -4.5]]) { const r = add(new THREE.CylinderGeometry(0.035, 0.035, 8.4, 4), dark, x * 0.75, 4.6, z * 0.8); r.rotation.set(-z * 0.03, 0, x * 0.05); }
  const helm = new THREE.Group(); helm.position.set(0, 0.2, -5); g.add(helm);
  { const post = new THREE.Mesh(new THREE.CylinderGeometry(0.12, 0.15, 1.3, 6), dark); post.position.y = 0.65; helm.add(post); const wheel = new THREE.Mesh(new THREE.TorusGeometry(0.55, 0.06, 6, 14), wood); wheel.position.set(0, 1.35, 0.1); helm.add(wheel);
    for (let k = 0; k < 4; k++) { const s = new THREE.Mesh(new THREE.CylinderGeometry(0.03, 0.03, 1.3, 4), dark); s.position.copy(wheel.position); s.rotation.set(0, 0, k * Math.PI / 4); helm.add(s); } helm.userData.wheel = wheel; }
  const lamp = glowSprite(0xffc880, 3, 0.9); lamp.position.set(0, 1.2, 6.6); g.add(lamp);
  const beacon = glowSprite(0x9fefff, 2.2, 0.8); beacon.position.set(0, 2.2, -5); g.add(beacon);
  const prop = new THREE.Group(); prop.position.set(0, 0.6, -7.6); g.add(prop); for (let k = 0; k < 3; k++) { const b = new THREE.Mesh(new THREE.BoxGeometry(0.2, 1.8, 0.08), wood); b.rotation.z = k * 2.09; prop.add(b); }
  g.userData = { helm, prop, beacon };
  return g;
}

export class Voyage {
  constructor(G) {
    this.G = G; this.ship = buildShip(); this.ship.visible = false; G.scene.add(this.ship);
    this.deck = [-4.5, -1.5, 1.5, 4.5].map(() => ({ x: 0, z: 0, r: 2.9, top: 0, bottom: -1, solid: true, mesh: this.ship })); G.platforms.push(...this.deck);
    this.plank = []; this.moors = { home: this.mooring('home', -0.954, -0.3), cinder: this.mooring('cinder', 0, 1), cstreet: { id: 'cstreet', shore: new THREE.Vector3(CINDER.x, 3.02, CINDER.z + 323.6), c: new THREE.Vector3(CINDER.x, 3.35, CINDER.z + 329.4), yaw: Math.PI / 2, dir: new THREE.Vector3(0, 0, 1) }, rime: this.mooring('rime', -0.5, 0.866), clock: this.mooring('clock', 0.5, 0.866), tide: this.mooring('tide', 0, 1), sun: this.mooring('sun', 0, 1), bloom: this.mooring('bloom', 0, 1), moon: this.mooring('moon', 0, 1), dune: this.mooring('dune', 0, 1), storm: this.mooring('storm', 0, 1), prism: this.mooring('prism', 0, 1), echo: this.mooring('echo', 0, 1), cap: this.mooring('cap', 0, 1), bub: this.mooring('bub', 0, 1), tee: this.mooring('tee', 0, 1), roll: this.mooring('roll', 0, 1), ring: this.mooring('ring', 0, 1), year: this.mooring('year', 0, 1), tind: this.mooring('tind', 0, 1), weir: this.mooring('weir', 0, 1), wool: this.mooring('wool', 0, 1), trun: this.mooring('trun', 0, 1), lode: this.mooring('lode', 0, 1), slip: this.mooring('slip', 0, 1), sway: this.mooring('sway', 0, 1), span: this.mooring('span', 0, 1), mum: this.mooring('mum', 0, 1), gliss: this.mooring('gliss', 0, 1) };
    const pm = new THREE.MeshLambertMaterial({ color: 0x8a6444 }); this.planks = new THREE.Group(); G.scene.add(this.planks); this.plankMat = patchLit(pm);
    this.map = null; this.t = 0; this.travel = null;
  }
  // Where the ship rides at an isle: just off the edge in direction (dx, dz), with a gangplank to the shore.
  mooring(id, dx, dz) {
    const isl = ISLANDS.find((i) => i.id === id), S = isl.S || 1; let r = 0, last = null;
    for (; r < isl.R * S * 1.3; r += 0.5) { const x = isl.cx + dx * r, z = isl.cz + dz * r, y = groundAt(x, z, isl.cy + 30); if (y === -Infinity) break; last = new THREE.Vector3(x, y, z); }
    const shore = last.clone().addScaledVector(new THREE.Vector3(dx, 0, dz), -1.5); shore.y = groundAt(shore.x, shore.z, shore.y + 3);
    const c = last.clone().addScaledVector(new THREE.Vector3(dx, 0, dz), 4.6); c.y = shore.y + 0.35;
    return { id, shore, c, yaw: Math.atan2(dx, dz) + Math.PI / 2, dir: new THREE.Vector3(dx, 0, dz) };
  }
  moorAt(id) {
    const m = this.moors[id], s = this.ship; s.position.copy(m.c); s.rotation.y = m.yaw; s.userData.level = levelFor({ cstreet: 'cinder', cbow: 'tide', cnight: 'home', cgulf: 'shell', cwreck: 'shell' }[id] || id); s.updateMatrixWorld(true);
    this.deck.forEach((d, k) => { v3.set(0, 0, [-4.5, -1.5, 1.5, 4.5][k]).applyQuaternion(s.quaternion).add(s.position); Object.assign(d, { x: v3.x, z: v3.z, top: m.c.y, bottom: m.c.y - 1 }); });
    // gangplank: a row of small platforms from the shore to the deck
    for (const p of this.plank) { const i = this.G.platforms.indexOf(p); if (i >= 0) this.G.platforms.splice(i, 1); } this.plank = []; this.planks.clear();
    const a = m.shore, b = m.c.clone().addScaledVector(m.dir, -2.2), len = Math.hypot(b.x - a.x, b.z - a.z), n = Math.ceil(len / 0.9);
    for (let k = 0; k <= n; k++) { const t = k / n, p = { x: a.x + (b.x - a.x) * t, z: a.z + (b.z - a.z) * t, r: 1, top: a.y + (m.c.y - a.y) * t + 0.05, bottom: 0, solid: true }; p.bottom = p.top - 0.6; this.plank.push(p); this.G.platforms.push(p);
      const box = new THREE.Mesh(new THREE.BoxGeometry(1.5, 0.12, 0.8), this.plankMat); box.position.set(p.x, p.top - 0.06, p.z); box.rotation.y = Math.atan2(m.dir.x, m.dir.z); box.receiveShadow = true; this.planks.add(box); }
    this.planks.userData.level = this.ship.userData.level; this.at = id; this.G.state.shipAt = id;
  }
  reveal(quiet) {
    this.ship.visible = true; this.planks.visible = true; this.moorAt(this.G.state.shipAt || 'home'); showLevel(this.G, this.G.level);
    if (!quiet) { sfx('heart'); this.G.ui.objective('Orrin\'s ship is waiting for you, off the west cliff of Lantern Rest', 14); }
  }
  restore() { const s = this.G.state; if (s.ship) this.reveal(true); else { this.planks.visible = false; this.deck.forEach((d) => { d.top = -1e4; d.bottom = -1e4 - 1; }); } }
  deckAt(x, z) { return new THREE.Vector3(x, 0.02, z).applyQuaternion(this.ship.quaternion).add(this.ship.position); }
  helmPos() { return this.ship.userData.helm.getWorldPosition(v3).clone(); }

  interact(pl) {
    if (!this.ship.visible || this.travel || this.map) return null;
    if (this.helmPos().distanceTo(pl) < 2.6) return { html: '<span class="btn x">X</span> Take the helm', act: () => { if (!this.G.deep?.wheel()) this.openMap(); } };
    return null;
  }

  // ---------- the star map ----------
  buildMap() {
    const sc = new THREE.Scene(), cam = new THREE.PerspectiveCamera(50, innerWidth / innerHeight, 0.5, 3000); sc.background = new THREE.Color(0x05060e);
    { const n = 1800, pos = new Float32Array(n * 3), col = new Float32Array(n * 3); for (let i = 0; i < n; i++) { const u = Math.random() * 2 - 1, a = Math.random() * 6.283, r = 600 + Math.random() * 300, s = Math.sqrt(1 - u * u); pos.set([Math.cos(a) * s * r, u * r, Math.sin(a) * s * r], i * 3); const c = new THREE.Color().setHSL(0.55 + Math.random() * 0.15, 0.5, 0.6 + Math.random() * 0.4); col.set([c.r, c.g, c.b], i * 3); }
      const geo = new THREE.BufferGeometry(); geo.setAttribute('position', new THREE.BufferAttribute(pos, 3)); geo.setAttribute('color', new THREE.BufferAttribute(col, 3)); sc.add(new THREE.Points(geo, new THREE.PointsMaterial({ size: 2, sizeAttenuation: false, vertexColors: true }))); }
    for (const [x, y, z, c, s] of [[-300, 80, -400, 0x6a3ad8, 500], [350, -60, -300, 0x2a6ad8, 420], [0, 200, 300, 0xd84a8a, 380]]) { const n = glowSprite(c, s, 0.16); n.position.set(x, y, z); sc.add(n); }
    const sun = new THREE.Mesh(new THREE.SphereGeometry(5, 24, 16), new THREE.MeshBasicMaterial({ color: new THREE.Color(1.6, 1.4, 1) })); sc.add(sun); sc.add(glowSprite(0xffb050, 46, 0.9)); sc.add(glowSprite(0xfff0d0, 16, 1));
    const planets = WORLDS.map((w, i) => {
      const ring = new THREE.LineLoop(new THREE.BufferGeometry().setFromPoints(Array.from({ length: 128 }, (_, k) => new THREE.Vector3(Math.cos(k / 128 * 6.283) * w.r, 0, Math.sin(k / 128 * 6.283) * w.r))), new THREE.LineBasicMaterial({ color: 0x8fa0d0, transparent: true, opacity: 0.22 })); sc.add(ring);
      const g = new THREE.Group(); sc.add(g);
      const ball = new THREE.Mesh(new THREE.SphereGeometry(w.size, 32, 20), new THREE.MeshBasicMaterial({ map: planetTexture(w.col, 7 + i * 13, w.id) })); g.add(ball);
      const shade = new THREE.Mesh(new THREE.SphereGeometry(w.size * 1.01, 32, 20), new THREE.ShaderMaterial({ transparent: true, depthWrite: false, uniforms: {}, vertexShader: 'varying vec3 vN; varying vec3 vW; void main(){ vN = normalize(mat3(modelMatrix) * normal); vec4 w = modelMatrix * vec4(position,1.0); vW = w.xyz; gl_Position = projectionMatrix * viewMatrix * w; }', fragmentShader: 'varying vec3 vN; varying vec3 vW; void main(){ float l = dot(vN, normalize(-vW)); gl_FragColor = vec4(0.0, 0.0, 0.02, 0.85 * smoothstep(0.25, -0.35, l)); }' })); g.add(shade); // night side faces away from the sun
      const halo = glowSprite(w.col, w.size * 5, 0.35); g.add(halo);
      if (w.ring) { const rg = new THREE.Mesh(new THREE.RingGeometry(w.size * 1.4, w.size * 2.1, 48), new THREE.MeshBasicMaterial({ color: 0xffa860, transparent: true, opacity: 0.4, side: THREE.DoubleSide, depthWrite: false })); rg.rotation.x = 1.2; g.add(rg); }
      return { w, g, ball, halo, ring };
    });
    const sel = new THREE.Mesh(new THREE.TorusGeometry(1, 0.09, 6, 48), new THREE.MeshBasicMaterial({ color: new THREE.Color(1.4, 2, 2.2) })); sel.rotation.x = Math.PI / 2; sc.add(sel);
    const shipMark = new THREE.Mesh(new THREE.ConeGeometry(0.5, 1.4, 4), new THREE.MeshBasicMaterial({ color: new THREE.Color(1.4, 1.2, 0.8) })); shipMark.rotation.x = Math.PI / 2; sc.add(shipMark); shipMark.add(glowSprite(0xffd890, 3, 0.8));
    const panel = document.createElement('div'); panel.style.cssText = 'position:fixed;left:50%;bottom:7vh;transform:translateX(-50%);text-align:center;color:#eef2ff;text-shadow:0 .2vh .8vh #000;pointer-events:none;font-family:Marcellus,Georgia,serif;display:none;z-index:30;min-width:60vw';
    document.body.appendChild(panel);
    const top = document.createElement('div'); top.style.cssText = 'position:fixed;left:50%;top:6vh;transform:translateX(-50%);color:#f1e4c2;font:700 3vh "Marcellus SC",Georgia,serif;display:none;z-index:30;pointer-events:none'; top.textContent = 'The star map'; document.body.appendChild(top);
    return { sc, cam, planets, sel, shipMark, panel, top, look: new THREE.Vector3(), camPos: new THREE.Vector3(0, 80, 110) };
  }
  known(w) { return !w.locked && (w.id === 'wisp' || !!this.G.state.wonders?.[w.id]); }
  openMap() {
    const G = this.G; if (!this.mapData) this.mapData = this.buildMap(); const M = this.mapData; this.map = { sel: WORLDS.findIndex((w) => w.id === worldOf(G.region)), lastX: 0, t: 0 };
    M.panel.style.display = 'block'; M.top.style.display = 'block'; G.mapView = { scene: M.sc, camera: M.cam }; G.ui.showHud(false); M.cam.aspect = innerWidth / innerHeight; M.cam.updateProjectionMatrix();
    G.ui.prompt(null); sfx('chime'); this.drawPanel(); G.ui.flash(0.6, '#0b0f1a');
  }
  closeMap() { const M = this.mapData; M.panel.style.display = 'none'; M.top.style.display = 'none'; this.G.mapView = null; this.G.ui.showHud(true); this.map = null; }
  drawPanel() {
    if (this.map.sel < 0) { const n = this.G.missions?.found() || 0; // the sun itself: always on the map, the end of the road
      const here = worldOf(this.G.region) === 'sun', sent = this.G.story.gateOpen(), open = n >= SUN_GATE && sent, done = this.G.state.sunEnd, act = here ? 'You are here &nbsp;&nbsp; ' : open ? '<span class="btn a">A</span> Sail into the sun &nbsp;&nbsp; ' : '';
      this.mapData.panel.innerHTML = `<div style="font-size:6vh;font-weight:700">The Sun</div><div style="font-size:2.6vh;opacity:.85;margin:1vh 0 1vh">${done ? 'Burning brightly. Somebody\'s up there looking after the lamps.' : this.G.story.S.told >= 2 ? 'What\'s left of it. Something is still up there, holding on.' : 'It broke three years ago. Orrin sailed there just before, and the ship came home empty.'}</div><div style="font-size:2.8vh;color:#ffd25a;margin-bottom:2.2vh">${open ? 'The gate is open' : n >= SUN_GATE ? 'That\'s all fourteen pieces. Talk to Sable before you go' : `Its gate opens when you have all ${SUN_GATE} pieces &nbsp;&middot;&nbsp; you have ${n}`}</div><div style="font:2.4vh sans-serif">${act}<span class="btn b">B</span> Leave the helm &nbsp;&nbsp; &#9664; &#9654; choose</div>`; return; }
    const w = WORLDS[this.map.sel], here = w.id === worldOf(this.G.region), k = this.known(w);
    const name = k ? w.name : '? ? ?', sub = k ? w.sub + (w.id === 'wisp' ? '' : this.G.story.awake(w.id) ? ' &nbsp;&middot;&nbsp; <span style="color:#ffd25a">awake</span>' : ' &nbsp;&middot;&nbsp; still asleep') : 'It\'s out here somewhere, but nobody\'s found it yet.';
    const act = !k ? '' : here ? 'You are here' : `<span class="btn a">A</span> Sail to ${w.name}`;
    this.mapData.panel.innerHTML = `<div style="font-size:6vh;font-weight:700">${name}</div><div style="font-size:2.6vh;opacity:.85;margin:1vh 0 2.4vh">${sub}</div><div style="font:2.4vh sans-serif">${act} &nbsp;&nbsp; <span class="btn b">B</span> Leave the helm &nbsp;&nbsp; &#9664; &#9654; choose</div>`;
  }
  updateMap(dt) {
    const M = this.mapData, m = this.map; m.t += dt; this.t += dt;
    const x = input.moveX || 0, dir = x > 0.5 && m.lastX <= 0.5 ? 1 : x < -0.5 && m.lastX >= -0.5 ? -1 : 0; m.lastX = x;
    if (dir) { m.sel = (m.sel + 1 + dir + WORLDS.length + 1) % (WORLDS.length + 1) - 1; sfx('ui'); this.drawPanel(); } // -1 is the sun
    for (const p of M.planets) { const a = p.w.a + this.t * (6 / p.w.r) * 0.02; p.g.position.set(Math.cos(a) * p.w.r, 0, Math.sin(a) * p.w.r); p.ball.rotation.y += dt * 0.2; const k = this.known(p.w); p.ball.material.color.setHex(k ? 0xffffff : 0x34324a); p.halo.material.opacity = k ? 0.35 : 0.12; }
    const cur = m.sel < 0 ? { g: { position: new THREE.Vector3() }, w: { size: 5.6, id: 'sun' } } : M.planets[m.sel], hi = WORLDS.findIndex((w) => w.id === worldOf(this.G.region)), here = hi < 0 ? { g: { position: new THREE.Vector3() }, w: { size: 5.6 } } : M.planets[hi];
    M.sel.position.copy(cur.g.position); M.sel.scale.setScalar(cur.w.size * 1.7 + Math.sin(m.t * 4) * 0.15);
    const sa = this.t * 1.5; M.shipMark.position.copy(here.g.position).add(v3.set(Math.cos(sa) * here.w.size * 2.4, 1, Math.sin(sa) * here.w.size * 2.4)); M.shipMark.rotation.z = -sa;
    const want = cur.g.position.clone().multiplyScalar(0.85), wantCam = want.clone().add(v3.set(0, 26, 44)).lerp(new THREE.Vector3(0, 90, 120), 0.35);
    const k = Math.min(1, dt * 3); M.look.lerp(want, k); M.camPos.lerp(wantCam, k); M.cam.position.copy(M.camPos); M.cam.lookAt(M.look);
    if (input.pressed.back || input.pressed.pause) { this.closeMap(); sfx('ui'); return; }
    if ((input.pressed.jump || input.pressed.confirm || input.pressed.interact) && m.sel < 0 && (this.G.missions?.found() || 0) >= SUN_GATE && this.G.story.gateOpen() && worldOf(this.G.region) !== 'sun') { this.closeMap(); this.sail(SUN_W); return; }
    if ((input.pressed.jump || input.pressed.confirm || input.pressed.interact) && m.sel >= 0 && this.known(cur.w) && cur.w.id !== worldOf(this.G.region)) { this.closeMap(); this.sail(cur.w); }
  }

  // ---------- travel ----------
  sail(w) { const G = this.G; w = G.dawn.via(w); if (!w) return; this.travel = { t: 0, w, moved: false }; G.player.frozen = true; G.ui.fadeTo(1, 1.2); sfx('combo'); rumble(0.6, 0.6, 500); }
  update(dt) {
    const G = this.G, s = this.ship; if (s.visible) { const u = s.userData; u.prop.rotation.z += dt * (this.travel ? 14 : 2); s.position.y = this.moors[this.at].c.y + Math.sin(G.time * 1.1) * 0.06; u.beacon.scale.setScalar(2 + Math.sin(G.time * 3) * 0.3); }
    const tr = this.travel; if (!tr) return; const pl = G.player;
    if (tr.wait) { if (!tr.wait.done) return; tr.wait = null; } // the loading screen is up
    tr.t += dt; if (tr.t > 1.4 && !tr.built) { tr.built = true; tr.wait = G.loadWorld(tr.w.home, tr.w.id === 'wisp' ? 'Wispwild' : tr.w.name); const l = G.cold.letter(tr.w); if (l && (!G.simmed || G.readLetters)) { tr.letter = 0.8; G.ui.letter(tr.w.name, l.over, l.text); } if (tr.wait) return; }
    if (tr.moved && tr.letter) { // nobody goes ashore until the letter is read
      if (tr.letter > 0) { tr.letter -= dt; if (tr.letter <= 0) { tr.letter = -1; G.ui.letterDone(); } return; } const i = G.input; if (!(i.pressed.jump || i.pressed.confirm || i.pressed.interact)) return; tr.letter = 0; i.pressed.jump = false; sfx('talk'); }
    if (tr.moved && !tr.shown) { tr.shown = true; G.ui.sail(null); G.ui.fadeTo(0, 1.6); }
    if (tr.built && !tr.moved) { // in the dark: the ship crosses the sky
      tr.moved = true; const dest = G.cold.berth(tr.w); this.moorAt(dest); const h = this.helmPos(); pl.teleport(h.clone().add(v3.set(0, 0.2, 0)).addScaledVector(this.moors[dest].dir, -0.01), this.ship.rotation.y); pl.lastSafe.copy(this.moors[dest].shore);
      G.region = tr.w.home; showLevel(G, levelFor(tr.w.home)); G.snapCamera(); tr.wait = G.paintWorld();
    }
    if (tr.t > 2.4) {
      this.travel = null; pl.frozen = false; G.state.checkpoint = tr.w.home; const L = lookOf(levelFor(tr.w.home));
      if (!tr.w.own) G.ui.banner(tr.w.id === 'wisp' ? 'home again' : 'a new world', tr.w.id === 'wisp' ? 'Wispwild' : tr.w.name, tr.w.id === 'wisp' ? 'Lantern Rest' : L.sub);
      if (G.cold.arrive(tr.w)) return; if (tr.w.id === 'cinder' && !G.state.seen.cinder) { G.state.seen.cinder = 1; G.ui.objective(G.cinder.goal(), 14); G.ui.hint('Lava burns, even a little above it. Water cools it into stone for a while.', 12); }
      if (tr.w.id === 'clock' && !G.state.seen.clock) { G.state.seen.clock = 1; G.ui.objective('Wind the three clocks of Clockroot &nbsp; 0 / 3', 14); G.ui.hint('Wind turns the old gears here, and the gears drive the machines. They only run while the gear spins.', 13); }
      if (tr.w.id === 'gliss' && !G.state.seen.gliss) { G.state.seen.gliss = 1; G.ui.objective('Light the three frost lanterns of Glissmere &nbsp; 0 / 3', 14); G.ui.hint('A frozen mere, and blocks of ice that slide until something stops them. A gust shoves one; Tide freezes open water for a while; Ember melts snow and cracked ice; Terra raises a stud from the lake bed.', 16); }
      if (tr.w.id === 'mum' && !G.state.seen.mum) { G.state.seen.mum = 1; G.ui.objective('Light the three stage lanterns of Mummerfold &nbsp; 0 / 3', 14); G.ui.hint('A green hill of players\' yards, where bronze mummers stand asleep. Ember wakes one and it copies your every step; Tide puts it back to sleep. Only a mummer is heavy enough to press a plate.', 16); }
      if (tr.w.id === 'span' && !G.state.seen.span) { G.state.seen.span = 1; G.ui.objective('Light the three beacons of Spanfell &nbsp; 0 / 3', 14); G.ui.hint('A high moor strung with old ropeways. Jump into a line to catch a pulley; it runs downhill and you come to rest in its dip. Terra raises a tower a step, fire tightens a hemp line and water lets it sag.', 16); }
      if (tr.w.id === 'sway' && !G.state.seen.sway) { G.state.seen.sway = 1; G.ui.objective('Light the three canopy lanterns of Swaybough &nbsp; 0 / 3', 14); G.ui.hint('A forest of great trees hung with lianas. Jump into a liana to catch hold and swing; push the stick the way you want to go and let go with A. A gust swings a liana, water grows it longer and fire burns it shorter.', 16); }
      if (tr.w.id === 'slip' && !G.state.seen.slip) { G.state.seen.slip = 1; G.ui.objective('Light the three kilns of Slipdale &nbsp; 0 / 3', 14); G.ui.hint('A dale of clay. A gust bends a soft clay column away from you, a little at a time, until it rests on something. Soft clay gives under your weight; Ember bakes it hard, and then it holds you. Tide softens baked clay, and Terra on a clay bed raises a new column.', 16); }
      if (tr.w.id === 'lode' && !G.state.seen.lode) { G.state.seen.lode = 1; G.ui.objective('Light the three beacons of Lodemoor &nbsp; 0 / 3', 14); G.ui.hint('A moor of standing lodestones. A stone pulls iron within its ring: crates slide to it, slabs and skiffs float to it. Ember heats a stone so it lets its iron go; Tide cools it so it pulls again. A gust pushes iron, and a Terra pillar here is a lodestone too.', 16); }
      if (tr.w.id === 'trun' && !G.state.seen.trun) { G.state.seen.trun = 1; G.ui.objective('Light the three beacons of Trundlewick &nbsp; 0 / 3', 14); G.ui.hint('An old quarry, and its carts still run. A cart rolls downhill on its own; a gust shoves it, or throws the points. Fill a cart\'s kettle with Tide and light it with Ember, and it runs under steam, up any grade.', 15); }
      if (tr.w.id === 'wool' && !G.state.seen.wool) { G.state.seen.wool = 1; G.ui.objective('Light the three beacons of Woolbright &nbsp; 0 / 3', 14); G.ui.hint('Rolling downs and a glowing flock. Lumbs keep a step away from you, so walking behind them drives them. Fire scares them, water draws them to drink, a gust pushes them. Pen enough in a fold and its beacon lights.', 15); }
      if (tr.w.id === 'weir' && !G.state.seen.weir) { G.state.seen.weir = 1; G.ui.objective('Light the three beacons of Weirholm &nbsp; 0 / 3', 14); G.ui.hint('A terraced hill. The spring on the summit splits its water evenly among the channels that are open. A Terra stone in a channel\'s mouth dams it and sends the water the other ways; a gust swings a sluice gate; fire on a full pool makes steam.', 15); }
      if (tr.w.id === 'tind' && !G.state.seen.tind) { G.state.seen.tind = 1; G.ui.objective('Light the three beacons of Tinderfell &nbsp; 0 / 3', 14); G.ui.hint('A dry heath. Ember sets the grass alight and the fire runs on by itself, the way the wind blows. A gust turns the wind; water stops the fire; a Terra pillar breaks its path. Over a burning field, the hot air carries you up.', 15); }
      if (tr.w.id === 'year' && !G.state.seen.year) { G.state.seen.year = 1; G.ui.objective('Light the three beacons of Yearwood &nbsp; 0 / 3', 14); G.ui.hint('The year is stuck in winter here. Cast at a season stone to turn it: Tide for spring, Ember for summer, Gale for autumn, Terra for winter. The whole wood changes.', 14); }
      if (tr.w.id === 'ring' && !G.state.seen.ring) { G.state.seen.ring = 1; G.ui.objective('Light the three beacons of Ringwold &nbsp; 0 / 3', 14); G.ui.hint('Every stone ring here has a twin. Go in at a glowing face and you come out of its twin, and so do your spells. A gust turns a ring on a turntable; Terra raises a sunken one.', 14); }
      if (tr.w.id === 'roll' && !G.state.seen.roll) { G.state.seen.roll = 1; G.ui.objective('Ring the three gongs of Tumbledown &nbsp; 0 / 3', 14); G.ui.hint('Boulders roll downhill and a long way on. A gust shoves one, a Terra pillar stops it, water makes mud that holds it, and fire burns the chocks and gates.', 14); }
      if (tr.w.id === 'tee' && !G.state.seen.tee) { G.state.seen.tee = 1; G.ui.objective('Light the three brass lamps of Teeterfall &nbsp; 0 / 3', 14); G.ui.hint('The heavier pan sinks. You weigh one and a half, a splash of water one, a Terra stone two. Fire boils water away; a gust knocks a stone out.', 14); }
      if (tr.w.id === 'bub' && !G.state.seen.bub) { G.state.seen.bub = 1; G.ui.objective('Light the three pearl lamps of Bubblemere &nbsp; 0 / 3', 14); G.ui.hint('Tide on an anemone blows a bubble you can stand on. It rises, hovers and pops. A gust pushes it; fire pops it.', 14); }
      if (tr.w.id === 'cap' && !G.state.seen.cap) { G.state.seen.cap = 1; G.ui.objective('Light the three glowcaps of Capwood &nbsp; 0 / 3', 14); G.ui.hint('Mushroom caps throw you. Tide grows a cap (a higher bounce), ember shrinks it, a gust tilts it so it throws you that way.', 14); }
      if (tr.w.id === 'echo' && !G.state.seen.echo) { G.state.seen.echo = 1; G.ui.objective('Light the three echo lamps of Echovale &nbsp; 0 / 3', 14); G.ui.hint('Stand on an echo stone and cast: a few seconds later the stone casts the same spell again, from there. Be in two places at once.', 14); }
      if (tr.w.id === 'prism' && !G.state.seen.prism) { G.state.seen.prism = 1; G.ui.objective('Light the three prism lamps of Prismhold &nbsp; 0 / 3', 14); G.ui.hint('Every crystal here keeps the last spell that touched it: ember lifts, gale blows, tide spouts, and a Terra pillar beside one grows it a column.', 14); }
      if (tr.w.id === 'storm' && !G.state.seen.storm) { G.state.seen.storm = 1; G.ui.objective('Strike the three lightning rods of Stormcrest &nbsp; 0 / 3', 14); G.ui.hint('Clouds hold you up here. Wind pushes them, hot air lifts them, and three soakings make a thundercloud.', 13); }
      if (tr.w.id === 'dune' && !G.state.seen.dune) { G.state.seen.dune = 1; G.ui.objective('Wake the three sundials of Dunereach &nbsp; 0 / 3', 14); G.ui.hint('Mind the quicksand. Water firms it for a while; fire bakes wet sand into glass. Wind moves dunes.', 13); }
      if (tr.w.id === 'moon' && !G.state.seen.moon) { G.state.seen.moon = 1; G.ui.objective('Light the three moon beacons &nbsp; 0 / 3', 14); G.ui.hint('You weigh half as much here. The pale bridges are only solid where light falls on them.', 13); }
      if (tr.w.id === 'bloom' && !G.state.seen.bloom) { G.state.seen.bloom = 1; G.ui.objective('Open the three sunflowers of Bloomreach &nbsp; 0 / 3', 14); G.ui.hint('Things grow fast here. Water wakes a vine bud; fire burns vines and thorns; wind carries seeds.', 13); }
      if (tr.w.id === 'sun' && !G.state.seen.sun) { G.state.seen.sun = 1; G.state.sunOpen = 1; G.ui.objective('Light the three sun lamps &nbsp; 0 / 3', 14); }
      if (tr.w.id === 'tide' && !G.state.seen.tide) { G.state.seen.tide = 1; G.ui.objective('Sound the three conch shrines of Tidewell &nbsp; 0 / 3', 14); G.ui.hint('The sea here rises and falls. Low tide uncovers the sandbars; deep water sweeps you back to shore. Watch the gauge.', 13); }
      if (tr.w.id === 'rime' && !G.state.seen.rime) { G.state.seen.rime = 1; G.ui.objective('Light the three watchfires of Rimehollow &nbsp; 0 / 3', 14); G.ui.hint('It is bitterly cold here. Away from fire your warmth drains, faster in the blizzard. Water freezes where it lands.', 13); }
      G.save();
    }
  }
}

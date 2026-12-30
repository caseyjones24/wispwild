// The Hall of Worlds: a small isle south of Lantern Rest where home grows with the solar system. An orrery stands in the
// middle (a planet appears when its world is found, lights up when it wakes, and wears a gold ring when its guardian is
// beaten); round it, one plinth per world holds a keepsake that appears when that world is awake.
import * as THREE from 'three';
import { P } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';

const v3 = new THREE.Vector3();
const lv = (o) => { o.userData.level = 'home'; return o; };
const CINDER_HEARTS = ['heart6', 'heart7', 'heart8', 'heart9'];
// id, name, colour, when it is awake, its guardian (or the Hush for home), where its plinth stands (degrees round the orrery)
export const WORLDS = [
  { id: 'wisp', name: 'Wispwild', col: 0x6fb4ff, awake: (s) => !!s.heart3, guard: (s) => !!s.heart3, gname: 'the Hush', deg: -22.5 },
  { id: 'cinder', name: 'Cinderglass', col: 0xff7a30, awake: (s) => CINDER_HEARTS.every((k) => s[k]), guard: (s) => !!s.guard?.cinder, gname: 'the Slag Titan', deg: 0 },
  { id: 'rime', name: 'Rimehollow', col: 0xc8e8ff, awake: (s) => !!s.heart10, guard: (s) => !!s.guard?.rime, gname: 'the Rimewarden', deg: 22.5 },
  { id: 'clock', name: 'Clockroot', col: 0xd8b060, awake: (s) => !!s.heart11, guard: (s) => !!s.guard?.clock, gname: 'the Brass Sentinel', deg: 45 },
  { id: 'tide', name: 'Tidewell', col: 0x3a9ad8, awake: (s) => !!s.heart12, guard: (s) => !!s.guard?.tide, gname: 'the Leviathan', deg: 67.5 },
  { id: 'bloom', name: 'Bloomreach', col: 0x6ad050, awake: (s) => !!s.heart13, guard: (s) => !!s.guard?.bloom, gname: 'the Thornmother', deg: 90 },
  { id: 'moon', name: 'Hollowmoon', col: 0xc8d0ff, awake: (s) => !!s.heart14, guard: (s) => !!s.guard?.moon, gname: 'the Pale Shade', deg: 112.5 },
  { id: 'dune', name: 'Dunereach', col: 0xe0b070, awake: (s) => !!s.heart15, guard: (s) => !!s.guard?.dune, gname: 'the Sandwyrm', deg: 135 },
  { id: 'storm', name: 'Stormcrest', col: 0x8a9ac8, awake: (s) => !!s.heart16, guard: (s) => !!s.guard?.storm, gname: 'the Thunderhawk', deg: 157.5 },
  { id: 'prism', name: 'Prismhold', col: 0xb89ae8, awake: (s) => !!s.heart17, guard: (s) => !!s.guard?.prism, gname: 'the Prism Golem', deg: 180 },
  { id: 'echo', name: 'Echovale', col: 0x9af0d8, awake: (s) => !!s.heart18, guard: (s) => !!s.guard?.echo, gname: 'the Hollow Choir', deg: 202.5 },
  { id: 'cap', name: 'Capwood', col: 0xc07ad8, awake: (s) => !!s.heart19, guard: (s) => !!s.guard?.cap, gname: 'the Sporeking', deg: 225 },
  { id: 'bub', name: 'Bubblemere', col: 0x9ae8ff, awake: (s) => !!s.heart20, guard: (s) => !!s.guard?.bub, gname: 'the Brine Maw', deg: 247.5 },
  { id: 'tee', name: 'Teeterfall', col: 0xe8c060, awake: (s) => !!s.heart21, guard: (s) => !!s.guard?.tee, gname: 'the Anvil Toad', deg: 292.5 },
  { id: 'roll', name: 'Tumbledown', col: 0xd8a070, awake: (s) => !!s.heart22, guard: (s) => !!s.guard?.roll, gname: 'the Rumbleback', deg: 315 },
  { id: 'ring', name: 'Ringwold', col: 0xb8a8ff, awake: (s) => !!s.heart23, guard: (s) => !!s.guard?.ring, gname: 'the Ringhorn', deg: 78.75, r: 6.4 }, // an outer place: 270 is the path in
  { id: 'year', name: 'Yearwood', col: 0xe0a040, awake: (s) => !!s.heart24, guard: (s) => !!s.guard?.year, gname: 'the Frostbark', deg: 337.5 },
  { id: 'tind', name: 'Tinderfell', col: 0xff7a30, awake: (s) => !!s.heart25, guard: (s) => !!s.guard?.tind, gname: 'the Haywarden', deg: 270 },
  { id: 'weir', name: 'Weirholm', col: 0x5ab0e8, awake: (s) => !!s.heart26, guard: (s) => !!s.guard?.weir, gname: 'the Millwheel', deg: 258.75 },
  { id: 'wool', name: 'Woolbright', col: 0xf0dca0, awake: (s) => !!s.heart27, guard: (s) => !!s.guard?.wool, gname: 'the Gloamhound', deg: 281.25 },
  { id: 'trun', name: 'Trundlewick', col: 0xd08a50, awake: (s) => !!s.heart28, guard: (s) => !!s.guard?.trun, gname: 'the Old Hauler', deg: 101.25 },
  { id: 'lode', name: 'Lodemoor', col: 0x7a9ad8, awake: (s) => !!s.heart29, guard: (s) => !!s.guard?.lode, gname: 'the Iron Ram', deg: 123.75 },
  { id: 'slip', name: 'Slipdale', col: 0xd0784a, awake: (s) => !!s.heart30, guard: (s) => !!s.guard?.slip, gname: 'the Daubgiant', deg: 146.25 },
  { id: 'sway', name: 'Swaybough', col: 0x7ac86a, awake: (s) => !!s.heart31, guard: (s) => !!s.guard?.sway, gname: 'the Canopy King', deg: 168.75 },
  { id: 'mum', name: 'Mummerfold', col: 0xe8c060, awake: (s) => !!s.heart33, guard: (s) => !!s.guard?.mum, gname: 'the Masquer', deg: 213.75 },
  { id: 'gliss', name: 'Glissmere', col: 0xbfe4f6, awake: (s) => !!s.heart34, guard: (s) => !!s.guard?.gliss, gname: 'the Floe Tusker', deg: 236.25 },
  { id: 'span', name: 'Spanfell', col: 0xd8c08a, awake: (s) => !!s.heart32, guard: (s) => !!s.guard?.span, gname: 'the Hornback', deg: 191.25 },
];
export const KNOWN = { wisp: () => true, cinder: (s) => !!s.wonders?.cinder, rime: (s) => !!s.wonders?.rime, clock: (s) => !!s.wonders?.clock, tide: (s) => !!s.wonders?.tide, bloom: (s) => !!s.wonders?.bloom, moon: (s) => !!s.wonders?.moon, prism: (s) => !!s.wonders?.prism, echo: (s) => !!s.wonders?.echo, cap: (s) => !!s.wonders?.cap, bub: (s) => !!s.wonders?.bub, tee: (s) => !!s.wonders?.tee, roll: (s) => !!s.wonders?.roll, ring: (s) => !!s.wonders?.ring, year: (s) => !!s.wonders?.year, tind: (s) => !!s.wonders?.tind, weir: (s) => !!s.wonders?.weir, wool: (s) => !!s.wonders?.wool, trun: (s) => !!s.wonders?.trun, lode: (s) => !!s.wonders?.lode, slip: (s) => !!s.wonders?.slip, sway: (s) => !!s.wonders?.sway, span: (s) => !!s.wonders?.span, mum: (s) => !!s.wonders?.mum, gliss: (s) => !!s.wonders?.gliss, dune: (s) => !!s.wonders?.dune, storm: (s) => !!s.wonders?.storm };

export class Keepsakes {
  constructor(G) {
    this.G = G; const sc = G.scene, stone = patchLit(new THREE.MeshLambertMaterial({ color: 0xb8b0a0, flatShading: true })), dark = patchLit(new THREE.MeshLambertMaterial({ color: 0x6a6478, flatShading: true }));
    const brass = patchLit(new THREE.MeshLambertMaterial({ color: 0xc89a48, emissive: 0x2a1a06, flatShading: true }));
    const add = (par, geo, mat, x, y, z) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; m.receiveShadow = true; par.add(m); return m; };
    // a paved round floor and the orrery
    const c = this.centre = P('keep', 0, 1); const root = this.root = lv(new THREE.Group()); root.position.copy(c); sc.add(root);
    add(root, new THREE.CylinderGeometry(6.6, 6.9, 0.3, 28), stone, 0, 0.05, 0);
    add(root, new THREE.CylinderGeometry(0.5, 0.8, 1.8, 8), dark, 0, 1, 0); add(root, new THREE.CylinderGeometry(0.06, 0.06, 1.4, 6), brass, 0, 2.5, 0);
    this.sun = add(root, new THREE.SphereGeometry(0.45, 16, 12), new THREE.MeshBasicMaterial({ color: 0xffd27a }), 0, 3.2, 0); this.sunGlow = glowSprite(0xffd27a, 3, 0.45); this.sunGlow.position.y = 3.2; root.add(this.sunGlow);
    this.orbits = WORLDS.map((w, i) => { const r = 0.9 + i * 0.42, arm = new THREE.Group(); arm.position.y = 3.2; root.add(arm);
      const ring = new THREE.Mesh(new THREE.TorusGeometry(r, 0.012, 4, 48), new THREE.MeshBasicMaterial({ color: 0xd8c090, transparent: true, opacity: 0.3 })); ring.rotation.x = Math.PI / 2; arm.add(ring); (this.G.orbits ||= []).push(ring);
      const mat = new THREE.MeshBasicMaterial({ color: 0x6a6a70 }), ball = new THREE.Mesh(new THREE.SphereGeometry(0.12 + (i === 0 ? 0.04 : 0), 12, 8), mat); ball.position.x = r; arm.add(ball);
      const halo = new THREE.Mesh(new THREE.TorusGeometry(0.24, 0.025, 4, 20), new THREE.MeshBasicMaterial({ color: 0xffd27a })); halo.rotation.x = 1.2; ball.add(halo);
      arm.rotation.y = i * 1.3; return { arm, ball, mat, halo, sp: 0.5 / (1 + i * 0.5) }; });
    // the plinths and their keepsakes
    this.plinths = WORLDS.map((w) => { const a = w.deg * Math.PI / 180, lx = Math.cos(a) * (w.r || 4.8), lz = 1 + Math.sin(a) * (w.r || 4.8), p = P('keep', lx, lz), g = lv(new THREE.Group()); g.position.copy(p); sc.add(g);
      add(g, new THREE.CylinderGeometry(0.6, 0.75, 1.3, 8), stone, 0, 0.65, 0); add(g, new THREE.CylinderGeometry(0.75, 0.75, 0.15, 8), dark, 0, 1.35, 0);
      const k = new THREE.Group(); k.position.y = 1.45; g.add(k); this.keepsake(w.id, k, add, brass);
      const glow = glowSprite(w.col, 2.6, 0.5); glow.position.y = 2.1; k.add(glow); k.visible = false;
      const crown = new THREE.Mesh(new THREE.TorusGeometry(0.45, 0.06, 6, 24), new THREE.MeshBasicMaterial({ color: 0xffd27a })); crown.position.y = 3.3; crown.rotation.x = Math.PI / 2; g.add(crown); crown.visible = false;
      return { w, g, k, crown, pos: p, shown: null, crowned: null }; });
    this.solarShown = null;
  }
  // a small thing from each world
  keepsake(id, k, add, brass) {
    const glow = (col) => new THREE.MeshBasicMaterial({ color: col });
    if (id === 'wisp') { add(k, new THREE.CylinderGeometry(0.22, 0.3, 0.6, 8), brass, 0, 0.3, 0); add(k, new THREE.SphereGeometry(0.26, 10, 8), glow(0xffe08a), 0, 0.8, 0); add(k, new THREE.ConeGeometry(0.32, 0.35, 8), brass, 0, 1.15, 0); }
    if (id === 'cinder') for (let j = 0; j < 4; j++) { const m = add(k, new THREE.OctahedronGeometry(0.22 + j * 0.05, 0), glow(j % 2 ? 0xa080ff : 0xff8a3a), (j - 1.5) * 0.18, 0.35 + j * 0.1, (j % 2) * 0.12); m.scale.y = 2.2; m.rotation.z = (j - 1.5) * 0.3; }
    if (id === 'rime') { add(k, new THREE.CylinderGeometry(0.28, 0.32, 0.8, 6), new THREE.MeshLambertMaterial({ color: 0xcfeeff, transparent: true, opacity: 0.6 }), 0, 0.45, 0); add(k, new THREE.SphereGeometry(0.14, 8, 6), glow(0x9affe8), 0, 0.45, 0); add(k, new THREE.ConeGeometry(0.36, 0.3, 6), glow(0xf4faff), 0, 0.98, 0); }
    if (id === 'clock') { const face = add(k, new THREE.CylinderGeometry(0.42, 0.42, 0.1, 20), glow(0xe8dcc0), 0, 0.6, 0); face.rotation.x = Math.PI / 2; add(k, new THREE.TorusGeometry(0.44, 0.05, 6, 24), brass, 0, 0.6, 0); this.hand = add(k, new THREE.BoxGeometry(0.04, 0.34, 0.02), glow(0x2a2018), 0, 0.6, 0.07); this.hand.geometry.translate(0, 0.15, 0); add(k, new THREE.CylinderGeometry(0.1, 0.14, 0.2, 6), brass, 0, 0.1, 0); }
    if (id === 'bloom') { add(k, new THREE.CylinderGeometry(0.04, 0.06, 0.8, 5), new THREE.MeshLambertMaterial({ color: 0x3a7a2a }), 0, 0.4, 0); for (let j = 0; j < 6; j++) { const a = j / 6 * 6.283; add(k, new THREE.SphereGeometry(0.16, 6, 4), glow(0xffc030), Math.cos(a) * 0.2, 0.85, Math.sin(a) * 0.2).scale.set(1, 0.4, 1); } add(k, new THREE.SphereGeometry(0.1, 6, 4), glow(0x5a3a1a), 0, 0.88, 0); }
    if (id === 'moon') { add(k, new THREE.SphereGeometry(0.34, 14, 10), glow(0xdfe6f4), 0, 0.6, 0); add(k, new THREE.TorusGeometry(0.5, 0.03, 4, 30), glow(0x8a9ad0), 0, 0.6, 0).rotation.x = 1.2; }
    if (id === 'dune') { const gl = new THREE.MeshLambertMaterial({ color: 0xcfeeff, transparent: true, opacity: 0.5 }); add(k, new THREE.ConeGeometry(0.3, 0.45, 10), gl, 0, 0.75, 0).rotation.x = Math.PI; add(k, new THREE.ConeGeometry(0.3, 0.45, 10), gl, 0, 0.3, 0); add(k, new THREE.ConeGeometry(0.2, 0.25, 10), glow(0xe0b070), 0, 0.2, 0); add(k, new THREE.CylinderGeometry(0.36, 0.36, 0.06, 10), brass, 0, 0.04, 0); add(k, new THREE.CylinderGeometry(0.36, 0.36, 0.06, 10), brass, 0, 1.0, 0); }
    if (id === 'roll') { add(k, new THREE.DodecahedronGeometry(0.42, 1), new THREE.MeshLambertMaterial({ color: 0x8e887a, flatShading: true }), 0, 0.42, 0); }
    if (id === 'ring') for (const e of [-1, 1]) { const m = add(k, new THREE.TorusGeometry(0.3, 0.07, 6, 18), new THREE.MeshLambertMaterial({ color: 0x9a96b0, flatShading: true }), e * 0.36, 0.42, 0); m.rotation.y = e * 0.5; add(k, new THREE.CircleGeometry(0.25, 14), glow(0xb8a8ff), e * 0.36, 0.42, 0).rotation.y = e * 0.5; }
    if (id === 'gliss') { const im = new THREE.MeshLambertMaterial({ color: 0xbfe4f6, emissive: 0x1a3444, flatShading: true }); add(k, new THREE.BoxGeometry(0.42, 0.36, 0.42), im, 0, 0.18, 0); add(k, new THREE.BoxGeometry(0.3, 0.3, 0.3), im, 0.06, 0.52, -0.04).rotation.y = 0.5; add(k, new THREE.TorusGeometry(0.3, 0.02, 6, 16), glow(0xbfe8ff), 0, 0.5, 0); } // two blocks of clear ice
    if (id === 'mum') { const gm = new THREE.MeshLambertMaterial({ color: 0xe8c060, flatShading: true }), wm = new THREE.MeshLambertMaterial({ color: 0x7a5a3a, flatShading: true }); add(k, new THREE.CylinderGeometry(0.025, 0.025, 0.7, 5), wm, 0, 0.35, 0); const mk = add(k, new THREE.SphereGeometry(0.2, 10, 8, 0, 6.283, 0, 1.6), gm, 0, 0.72, 0.03); mk.rotation.x = Math.PI / 2; mk.scale.set(1, 0.5, 1.1); add(k, new THREE.TorusGeometry(0.26, 0.02, 6, 16), glow(0xffd070), 0, 0.72, 0); } // a gold mask on a stick
    if (id === 'span') { const wm = new THREE.MeshLambertMaterial({ color: 0x4a4e56, flatShading: true }), hm = new THREE.MeshLambertMaterial({ color: 0xb09a6a, flatShading: true }); add(k, new THREE.TorusGeometry(0.2, 0.06, 6, 12), wm, 0, 0.5, 0); add(k, new THREE.CylinderGeometry(0.03, 0.03, 0.9, 5), hm, 0, 0.72, 0).rotation.z = Math.PI / 2; add(k, new THREE.TorusGeometry(0.27, 0.025, 6, 16), glow(0xffd08a), 0, 0.5, 0); } // a pulley on a length of hemp
    if (id === 'sway') { const wm = new THREE.MeshLambertMaterial({ color: 0x7a5a3a, flatShading: true }), lm = new THREE.MeshLambertMaterial({ color: 0x6ab05a, flatShading: true }); add(k, new THREE.CylinderGeometry(0.05, 0.05, 0.7, 5), wm, 0, 0.75, 0); add(k, new THREE.SphereGeometry(0.2, 8, 6), lm, 0, 0.3, 0); add(k, new THREE.SphereGeometry(0.13, 8, 6), lm, 0.1, 0.5, 0.06); add(k, new THREE.TorusGeometry(0.27, 0.025, 6, 16), glow(0xa8f08a), 0, 0.42, 0); } // an acorn on a vine
    if (id === 'slip') { const cm = new THREE.MeshLambertMaterial({ color: 0xc0643a, flatShading: true }); add(k, new THREE.SphereGeometry(0.26, 10, 8), cm, 0, 0.42, 0); add(k, new THREE.CylinderGeometry(0.1, 0.16, 0.2, 10), cm, 0, 0.72, 0); add(k, new THREE.TorusGeometry(0.12, 0.03, 6, 12), cm, 0, 0.83, 0); add(k, new THREE.TorusGeometry(0.27, 0.025, 6, 16), glow(0xffb070), 0, 0.42, 0); } // a fired clay jug
    if (id === 'lode') { const im = new THREE.MeshLambertMaterial({ color: 0x8a5a4a, flatShading: true }); for (const sx of [-1, 1]) add(k, new THREE.BoxGeometry(0.14, 0.5, 0.16), im, sx * 0.2, 0.55, 0); add(k, new THREE.TorusGeometry(0.2, 0.08, 6, 12, Math.PI), im, 0, 0.8, 0); for (const sx of [-1, 1]) add(k, new THREE.BoxGeometry(0.15, 0.12, 0.17), glow(0x9ac8ff), sx * 0.2, 0.28, 0); } // a horseshoe magnet
    if (id === 'trun') { const rm = new THREE.MeshLambertMaterial({ color: 0x9a5a3a, flatShading: true }); add(k, new THREE.BoxGeometry(0.5, 0.26, 0.62), rm, 0, 0.36, 0); for (const [x, z] of [[-0.24, -0.2], [0.24, -0.2], [-0.24, 0.2], [0.24, 0.2]]) add(k, new THREE.CylinderGeometry(0.09, 0.09, 0.06, 10), new THREE.MeshLambertMaterial({ color: 0x3a3430 }), x, 0.18, z).rotation.z = Math.PI / 2; add(k, new THREE.CylinderGeometry(0.08, 0.09, 0.24, 8), glow(0xffc080), 0, 0.6, 0.18); } // a little cart
    if (id === 'wool') { add(k, new THREE.IcosahedronGeometry(0.24, 1), glow(0xfff0c0), 0, 0.34, 0); add(k, new THREE.BoxGeometry(0.14, 0.14, 0.16), new THREE.MeshLambertMaterial({ color: 0x3a3238 }), 0, 0.4, 0.26); } // a little lumb
    if (id === 'weir') { add(k, new THREE.TorusGeometry(0.3, 0.06, 5, 14), new THREE.MeshLambertMaterial({ color: 0x8a6a4a, flatShading: true }), 0, 0.42, 0); for (let j = 0; j < 3; j++) add(k, new THREE.SphereGeometry(0.08 - j * 0.015, 6, 5), glow(0x7ad0ff), 0.15 * (j - 1), 0.12 + j * 0.05, 0.25); } // a little wheel and drops
    if (id === 'tind') for (let j = 0; j < 3; j++) { const m = add(k, new THREE.ConeGeometry(0.12 - j * 0.03, 0.5 - j * 0.12, 6), glow([0xff5a20, 0xffa040, 0xffe080][j]), 0, 0.45 + j * 0.06, 0); } // a flame, three tongues
    if (id === 'year') for (let j = 0; j < 4; j++) { const a = j / 4 * 6.283 + 0.4; const m = add(k, new THREE.SphereGeometry(0.2, 8, 6), glow([0x8ae070, 0xffd040, 0xff8a3a, 0xbfe4ff][j]), Math.cos(a) * 0.24, 0.5, Math.sin(a) * 0.24); m.scale.set(1, 0.35, 0.7); m.rotation.y = -a; } // four leaves, one a season
    if (id === 'tee') { add(k, new THREE.CylinderGeometry(0.04, 0.06, 0.7, 6), brass, 0, 0.35, 0); add(k, new THREE.BoxGeometry(0.9, 0.05, 0.05), brass, 0, 0.7, 0); for (const e of [-1, 1]) add(k, new THREE.CylinderGeometry(0.16, 0.11, 0.06, 12), glow(0xe8c060), e * 0.42, 0.5, 0); }
    if (id === 'bub') { const c = add(k, new THREE.SphereGeometry(0.4, 16, 12), new THREE.MeshLambertMaterial({ color: 0xc8f4ff, emissive: 0x2a6a80, transparent: true, opacity: 0.5 }), 0, 0.5, 0); }
    if (id === 'cap') { add(k, new THREE.CylinderGeometry(0.08, 0.12, 0.6, 8), new THREE.MeshLambertMaterial({ color: 0xe8dcc8 }), 0, 0.3, 0); const c = add(k, new THREE.SphereGeometry(0.4, 12, 6, 0, 6.283, 0, Math.PI / 2), glow(0xc07ad8), 0, 0.6, 0); c.scale.y = 0.6; }
    if (id === 'echo') { for (let j = 0; j < 3; j++) { const m = add(k, new THREE.TorusGeometry(0.18 + j * 0.13, 0.03, 6, 24), glow(0x9af0d8), 0, 0.5 + j * 0.06, 0); m.rotation.x = Math.PI / 2; } add(k, new THREE.SphereGeometry(0.12, 8, 6), glow(0xffffff), 0, 0.75, 0); }
    if (id === 'prism') { for (let j = 0; j < 4; j++) { const c = [0xff7a30, 0x9ae8ff, 0x3a8ad8, 0xc8a878][j]; add(k, new THREE.OctahedronGeometry(0.16, 0), glow(c), Math.cos(j * 1.57) * 0.28, 0.5, Math.sin(j * 1.57) * 0.28); } add(k, new THREE.OctahedronGeometry(0.3, 0), glow(0xe0c8ff), 0, 0.9, 0); }
    if (id === 'storm') { add(k, new THREE.CylinderGeometry(0.05, 0.08, 0.9, 6), new THREE.MeshLambertMaterial({ color: 0xc07a48 }), 0, 0.45, 0); add(k, new THREE.SphereGeometry(0.14, 8, 6), glow(0xdfeaff), 0, 0.95, 0); for (let j = 0; j < 3; j++) add(k, new THREE.SphereGeometry(0.22, 8, 6), glow(0xb0b8d0), Math.cos(j * 2.1) * 0.25, 1.25, Math.sin(j * 2.1) * 0.25); }
    if (id === 'tide') { for (let j = 0; j < 4; j++) add(k, new THREE.SphereGeometry(0.3 - j * 0.06, 10, 8), glow(0xf0d8c8), 0, 0.3 + j * 0.16, -j * 0.04).scale.set(1, 0.8, 1); this.spout = k; }
  }
  restore() { this.update(0, true); }
  update(dt, quiet = false) {
    const G = this.G, s = G.state, t = G.time;
    // first time a keepsake shows, say so; when you are at home, make a little moment of it
    for (const p of this.plinths) {
      const on = p.w.awake(s), cr = p.w.guard(s);
      if (on !== p.shown) { const was = p.shown; p.shown = on; p.k.visible = on; if (on && was === false && !quiet) { G.hintOnce('keep-' + p.w.id, `A keepsake from ${p.w.name} now stands in the Hall of Worlds, the little isle south of Lantern Rest.`, 9); if (G.level === 'home') { sfx('chime'); burst(p.pos.clone().setY(p.pos.y + 2), { n: 40, color: p.w.col, speed: 5, life: 1, size: 0.5 }); } } }
      if (cr !== p.crowned) { p.crowned = cr; p.crown.visible = cr; }
    }
    this.orbits.forEach((o, i) => { const w = WORLDS[i], known = KNOWN[w.id](s), on = w.awake(s); o.ball.visible = known; o.mat.color.setHex(on ? w.col : 0x6a6a70); o.halo.visible = w.guard(s) && w.id !== 'wisp'; o.arm.rotation.y += dt * o.sp; });
    const solar = !!s.solar; if (solar !== this.solarShown) { this.solarShown = solar; this.sunGlow.scale.setScalar(solar ? 6 : 3); }
    if (G.level !== 'home') return;
    this.sun.scale.setScalar(1 + Math.sin(t * 2) * 0.05); for (const p of this.plinths) { p.k.rotation.y += dt * 0.5; p.crown.rotation.z += dt; p.crown.position.y = 3.3 + Math.sin(t * 2 + p.w.deg) * 0.1; }
    if (this.hand) this.hand.rotation.z = -Math.floor(t) * 0.105;
    if (this.spout?.visible && Math.random() < dt * 14) spawn(this.spout.getWorldPosition(v3).setY(this.spout.getWorldPosition(v3).y + 1), { x: (Math.random() - 0.5) * 0.6, y: 2.4, z: (Math.random() - 0.5) * 0.6 }, { color: 0x9ad8ff, life: 0.7, size: 0.22, gravity: 5 });
    if (solar && Math.random() < dt * 6) spawn(v3.set(this.centre.x + (Math.random() - 0.5) * 2, this.centre.y + 3.2, this.centre.z + (Math.random() - 0.5) * 2), { x: 0, y: 0.6, z: 0 }, { color: 0xffd27a, life: 1.2, size: 0.25 });
  }
  // stand by a plinth to read it
  interact(pl) {
    if (this.G.level !== 'home') return null; const s = this.G.state;
    for (const p of this.plinths) if (p.shown && p.pos.distanceTo(pl) < 2.4) {
      const g = p.w.guard(s) ? `${p.w.gname} is beaten.` : `${p.w.gname[0].toUpperCase() + p.w.gname.slice(1)} still waits there.`;
      return { html: `<span class="btn x">X</span> Read the plinth`, act: () => this.G.ui.hint(`${p.w.name} is awake. ${g}`, 6) };
    }
    return null;
  }
  targets() {} gust() {}
  waterAt() { return false; } fireAt() { return false; } solidHit() { return false; }
}

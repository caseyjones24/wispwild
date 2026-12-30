// Levels. Every isle is its own level inside one big world: only the level you are in (and the wind roads
// that leave it) is drawn. Objects are sorted into levels by where they stand, using render layers, so
// game code can still hide and show things with .visible without fighting this.
import * as THREE from 'three';
import { ISLANDS, LEVEL_OF, levelSees } from './world.js';

const box = new THREE.Box3(), c = new THREE.Vector3(), sz = new THREE.Vector3();
const HIDDEN = 1; // the layer the camera does not draw

// Which levels an object belongs to: every level whose island its bounds touch. [] means everywhere.
function levelsOf(o) {
  if (o.userData.global) return [];
  if (o.userData.level) return [o.userData.level];
  box.setFromObject(o); if (box.isEmpty()) return [];
  box.getCenter(c); box.getSize(sz); const r = Math.hypot(sz.x, sz.z) / 2; if (r > 400) return [];
  const out = new Set(), touch = new Set(); let near = null, nd = 1e9;
  for (const isl of ISLANDS) { if (isl.road) continue; const d = Math.hypot(c.x - isl.cx, c.z - isl.cz) - isl.R * (isl.S || 1); if (d < 4) out.add(LEVEL_OF(isl.id)); else if (d < r + 8) touch.add(LEVEL_OF(isl.id)); if (d < nd) { nd = d; near = LEVEL_OF(isl.id); } }
  for (const isl of ISLANDS) if (isl.road && Math.hypot(c.x - isl.cx, c.z - isl.cz) < isl.R + 3) out.add(LEVEL_OF(isl.id)); // things standing on a road islet
  if (out.size) return [...out]; if (touch.size) return [...touch]; // what it stands on; failing that (a bridge over open sky), everything it reaches
  return [near]; // scenery out in the sky belongs to the nearest isle, so each level has its own horizon
}
const setLayer = (o, hide) => o.traverse((x) => { if (hide) x.layers.set(HIDDEN); else x.layers.set(0); });

// Show only what `level` can see. Objects are re-sorted each time, so things that moved (a critter that
// went home, a villager rescued) land in the right level.
let current = null;
export function showLevel(G, level) {
  G.needWorld?.(level); // a world is only built when you go there
  const seen = levelSees(level); G.level = level; G.seen = seen; current = seen;
  for (const o of G.scene.children) {
    const lv = levelsOf(o); o.userData.levels = lv;
    setLayer(o, lv.length > 0 && !lv.some((l) => seen.has(l)));
  }
}

// Sort one object that joined the scene after the last showLevel (a gloomling born from a nest).
export function placeNew(o) {
  if (!current) return; const lv = levelsOf(o); o.userData.levels = lv;
  setLayer(o, lv.length > 0 && !lv.some((l) => current.has(l)));
}

// The level the player should be in. Over open sky (mid-glide) it stays where it was.
export function levelFor(region) { return region === 'arena' ? 'hush' : region; }

// Per-level look and title. Colours are [asleep, awake].
export const LOOK = {
  home: { name: 'Lantern Rest', sub: 'Home', top: [0x2a3350, 0x2f6fd6], hor: [0x7d8aa6, 0xffd9a8], fog: [0x7d8aa6, 0xe9cdb4], sun: [0xc7d3f0, 0xffdca6], hemi: [0x8fa3c8, 0x9db9ea], sea: [0x8792ad, 0xfff0dc], fogK: 1, weather: 'none', music: 'home' },
  main: { name: 'Emberfall', sub: 'The autumn isle', top: [0x362f48, 0x3a64c0], hor: [0x968496, 0xffc58a], fog: [0x8c7e8e, 0xe8b890], sun: [0xd8c8d8, 0xffcf94], hemi: [0x9a92b0, 0xa8b0dc], sea: [0x8e8698, 0xffe0c8], fogK: 1, weather: 'embers', music: 'main' },
  wick: { name: 'Highwick', sub: 'Where nobody answers the door', top: [0x2e2c48, 0x3f74c8], hor: [0x8e8496, 0xffd694], fog: [0x86808e, 0xf0cf9c], sun: [0xd4c8d8, 0xffd896], hemi: [0x9692b0, 0xb4bce0], sea: [0x8a8698, 0xffe8cc], fogK: 1.15, weather: 'pollen', music: 'wick' },
  down: { name: 'The Long Downs', sub: 'Not a sound for miles', top: [0x3a4058, 0x3f86d8], hor: [0x9a9ca8, 0xffe8b8], fog: [0x8c909c, 0xe4e8cc], sun: [0xd0cce0, 0xfff0c0], hemi: [0x98a0b8, 0xc8e0f0], sea: [0x8e92a0, 0xfff4e0], fogK: 1.6, weather: 'none', music: 'down' },
  holl: { name: 'Hollin End', sub: 'Population: unsure', top: [0x0c0e20, 0x4a4a88], hor: [0x2c3050, 0xf0b8a0], fog: [0x262c48, 0xc8a8b0], sun: [0x8c98d0, 0xffd8b0], hemi: [0x4a5488, 0xc0b8e0], sea: [0x20243c, 0xe0c8d0], fogK: 0.95, weather: 'none', music: 'holl' },
  fair: { name: 'Morrow Fair', sub: 'Everybody came', top: [0x0e1238, 0x0e1238], hor: [0xa8607a, 0xa8607a], fog: [0x4e4068, 0x4e4068], sun: [0xe0a890, 0xe0a890], hemi: [0x7078b8, 0x7078b8], sea: [0x5a4a78, 0x5a4a78], fogK: 1.5, weather: 'none', music: 'fair' },
  reed: { name: 'The Lantern Sea', sub: 'Every boat tied up', top: [0x26304a, 0x2f7ac8], hor: [0x7f8ea2, 0xffe2b0], fog: [0x76869a, 0xd8e4dc], sun: [0xc0cce0, 0xffe6b8], hemi: [0x8a9cb8, 0xc0dcf0], sea: [0x7a8aa0, 0xf0ece0], fogK: 1.5, weather: 'none', music: 'reed' },
  mist: { name: 'Mistmere', sub: 'The isle of the still lake', top: [0x2a3644, 0x4f86b8], hor: [0x83969e, 0xd8ecec], fog: [0x7e9098, 0xcfe2e2], sun: [0xb8c8d0, 0xf4f0e0], hemi: [0x8aa0b0, 0xd8f0f4], sea: [0x7e8e98, 0xe8f4f4], fogK: 0.55, weather: 'rain', music: 'mist' },
  gale: { name: 'Galecrest', sub: 'The isle of high winds', top: [0x22385a, 0x1662d8], hor: [0x8ea6c4, 0xcde8ff], fog: [0x8ea6c4, 0xd6ecff], sun: [0xd0dcf4, 0xffffff], hemi: [0x96acd0, 0xe0f0ff], sea: [0x90a4c0, 0xf4faff], fogK: 1.4, weather: 'wind', music: 'gale' },
  dusk: { name: 'Duskmoor', sub: 'The isle without a dawn', top: [0x0c0e20, 0x2a2468], hor: [0x2c2c4a, 0xff9fb8], fog: [0x22223a, 0xb88aa8], sun: [0x8890c0, 0xffb8a0], hemi: [0x50587a, 0xc8b0e0], sea: [0x3a3c58, 0xd8b0c8], fogK: 0.8, weather: 'fireflies', music: 'dusk' },
  cinder: { name: 'Cinderglass', sub: 'Black glass over a sea of fire', top: [0x1a1024, 0x3a2a7a], hor: [0x5a3a3a, 0xffb070], fog: [0x4a3434, 0xd89070], sun: [0xffb080, 0xffd0a0], hemi: [0x6a5060, 0xb08890], sea: [0x8a3a1a, 0xff7a30], fogK: 0.9, weather: 'ash', music: 'cinder' },
  cspout: { name: 'Spoutfield', sub: 'Where the fire leaps', top: [0x1c0e18, 0x4a2a6a], hor: [0x6a3a2a, 0xffa060], fog: [0x5a3424, 0xe08a5a], sun: [0xffa070, 0xffc890], hemi: [0x6a4a50, 0xb08880], sea: [0xa0401a, 0xff8a3a], fogK: 0.9, weather: 'embers', music: 'cspout' },
  craft: { name: 'Pumice Drift', sub: 'A lake of fire, and stones that float', top: [0x181026, 0x2a3a7a], hor: [0x4a3a46, 0xffc0a0], fog: [0x403440, 0xd8a090], sun: [0xffb898, 0xffe0c0], hemi: [0x605868, 0xb8a0a8], sea: [0x7a3a2a, 0xff9a60], fogK: 1, weather: 'ash', music: 'craft' },
  chollow: { name: 'Cinder Hollow', sub: 'Something lives in the embers', top: [0x140a10, 0x4a2050], hor: [0x4a2420, 0xff8a60], fog: [0x3a1e1a, 0xc87060], sun: [0xff9070, 0xffb890], hemi: [0x5a3a40, 0xa07880], sea: [0x8a2a10, 0xff6a30], fogK: 0.8, weather: 'ash', music: 'chollow' },
  clock: { name: 'Clockroot', sub: 'Where the old machines still turn', top: [0x1e1a2a, 0x2a4a8a], hor: [0x7a6a5a, 0xffd890], fog: [0x6a6050, 0xe8d0a0], sun: [0xc8b898, 0xffe0a0], hemi: [0x8a8a70, 0xd8e8b0], sea: [0x7a7060, 0xf0dcb0], fogK: 1, weather: 'pollen', music: 'clock' },
  bloom: { name: 'Bloomreach', sub: 'The world that grows', top: [0x1a2a22, 0x3a90a8], hor: [0x6a8070, 0xd8f0a0], fog: [0x506a58, 0xa8d890], sun: [0xb0c0a8, 0xfff0c0], hemi: [0x6a8a70, 0xc0f0a0], sea: [0x5a7060, 0xa0e0b0], fogK: 1, weather: 'fireflies', music: 'bloom' },
  moon: { name: 'Hollowmoon', sub: 'Where light holds you up', top: [0x05060e, 0x0a1230], hor: [0x2a2e44, 0x4a5a8a], fog: [0x1a1c2a, 0x3a4468], sun: [0x8a90b0, 0xc8d4ff], hemi: [0x4a5070, 0x8a9ad0], sea: [0x14162a, 0x2a3460], fogK: 1.5, weather: 'none', music: 'moon' },
  spire: { name: 'The Windward Spire', sub: 'Light, water, wind, and then the crown', top: [0x1a2a48, 0x2a6ab8], hor: [0x6a7a98, 0xc8e0ff], fog: [0x5a6a88, 0xb0c8e8], sun: [0xa0b0c8, 0xfff4e0], hemi: [0x6a7a98, 0xc0d8f0], sea: [0x5a6a88, 0xb8d0f0], fogK: 1.3, weather: 'none', music: 'gale' },
  dune: { name: 'Dunereach', sub: 'Where the sand moves', top: [0x3a3040, 0x3a7ac8], hor: [0x8a7060, 0xf0d8a8], fog: [0x8a7a68, 0xe8d0a0], sun: [0xc0a890, 0xfff0d0], hemi: [0x8a7a6a, 0xf0e0b8], sea: [0x7a6a58, 0xe0c898], fogK: 1.2, weather: 'pollen', music: 'dune' },
  storm: { name: 'Stormcrest', sub: 'Where the clouds carry you', top: [0x141826, 0x2a4a7a], hor: [0x4a5068, 0x9ab0d0], fog: [0x3a4058, 0x8aa0c0], sun: [0x8a90a8, 0xe8f0ff], hemi: [0x4a5068, 0xa8c0e0], sea: [0x2a3048, 0x7a90b8], fogK: 1.3, weather: 'storm', music: 'storm' },
  gliss: { name: 'Glissmere', sub: 'Where ice blocks slide until something stops them', top: [0x121a2c, 0x4a8ac8], hor: [0x7a8aa4, 0xdcecf4], fog: [0x7a889e, 0xc4d8e6], sun: [0xc0ccdc, 0xfff6ea], hemi: [0x8898b4, 0xd8e8f4], sea: [0x8a9aae, 0xd0e4f0], fogK: 1.25, weather: 'snow', music: 'gliss' },
  mum: { name: 'Mummerfold', sub: 'Where the bronze players copy your every step', top: [0x1e2a24, 0x62a6d4], hor: [0x343a30, 0xece6c4], fog: [0x30362e, 0xc6d4ac], sun: [0x9a9a84, 0xfff2cc], hemi: [0x3a4036, 0xe6eccc], sea: [0x262e2a, 0x6a9ab4], fogK: 1.1, weather: 'pollen', music: 'mum' },
  span: { name: 'Spanfell', sub: 'Where the old ropeways still run between the crags', top: [0x1e2228, 0x5a8ab8], hor: [0x3a3c40, 0xd8d8c8], fog: [0x34363a, 0xb8bcb0], sun: [0x9a968a, 0xfff2d0], hemi: [0x3c3e40, 0xe0e0d4], sea: [0x262a30, 0x6a8aa8], fogK: 1.1, weather: 'wind', music: 'span' },
  sway: { name: 'Swaybough', sub: 'Where the great trees let down their vines', top: [0x1c2620, 0x4e9a7a], hor: [0x323e36, 0xb4e0bc], fog: [0x2a3630, 0x94c4a2], sun: [0x8a9a88, 0xfff0c8], hemi: [0x38443c, 0xd4f0d0], sea: [0x22302a, 0x62a48a], fogK: 0.9, weather: 'fireflies', music: 'sway' },
  slip: { name: 'Slipdale', sub: 'Where the wind bends the clay', top: [0x2a2024, 0xb8784a], hor: [0x4a3a36, 0xf0c49a], fog: [0x3e3230, 0xdcb494], sun: [0x9a8070, 0xffe0b8], hemi: [0x463a36, 0xf4e0c8], sea: [0x34282a, 0xc89c80], fogK: 1.0, weather: 'pollen', music: 'slip' },
  lode: { name: 'Lodemoor', sub: 'Where the stones pull iron', top: [0x1c1e2c, 0x4a6ab8], hor: [0x343848, 0xb8c4e8], fog: [0x2e3240, 0xa8b4d0], sun: [0x8088a0, 0xe0e8ff], hemi: [0x363a48, 0xdce4f4], sea: [0x262a36, 0x8898b8], fogK: 1.0, weather: 'wind', music: 'lode' },
  trun: { name: 'Trundlewick', sub: 'Where the old lines still run', top: [0x1e1c26, 0x5a8ad0], hor: [0x3a3236, 0xf0c890], fog: [0x342e30, 0xdcc4a4], sun: [0x8a8078, 0xffe0b0], hemi: [0x3c3634, 0xeee0cc], sea: [0x2a2628, 0xc0aa90], fogK: 1.0, weather: 'none', music: 'trun' },
  wool: { name: 'Woolbright', sub: 'Where the flock follows the light', top: [0x1c2236, 0x6a9ae8], hor: [0x343a4c, 0xf4ead8], fog: [0x30364a, 0xe4dece], sun: [0x8a8a98, 0xfff2d4], hemi: [0x3a4050, 0xf2eee2], sea: [0x262c3a, 0xb4c6d8], fogK: 1.05, weather: 'pollen', music: 'wool' },
  weir: { name: 'Weirholm', sub: 'Where the water finds its way down', top: [0x182028, 0x5a8ad8], hor: [0x2e3a40, 0xc8e4f0], fog: [0x2a363c, 0xbcd8e4], sun: [0x8a9aa0, 0xfff0d8], hemi: [0x3a4a50, 0xe0f0f4], sea: [0x24303a, 0x8ab0c8], fogK: 1.0, weather: 'mist', music: 'weir' },
  tind: { name: 'Tinderfell', sub: 'Where fire runs through the grass', top: [0x221a16, 0x6a8ad0], hor: [0x40342a, 0xf8dca8], fog: [0x3a3028, 0xe8d0a8], sun: [0x9a8878, 0xffe0a8], hemi: [0x4a3e32, 0xf8e4c0], sea: [0x2e2824, 0xb8a080], fogK: 1.0, weather: 'embers', music: 'tind' },
  year: { name: 'Yearwood', sub: 'Where every spell is a season', top: [0x182018, 0x5a9ae0], hor: [0x34403a, 0xe8f0d8], fog: [0x303a34, 0xd8e8d0], sun: [0x8a9088, 0xfff8e0], hemi: [0x404a40, 0xe0f0d8], sea: [0x243028, 0x80b8a0], fogK: 1.0, weather: 'rain', music: 'year' }, // year.js changes these with the season
  ring: { name: 'Ringwold', sub: 'Where every ring has a twin', top: [0x16141e, 0x5a5ab8], hor: [0x34323e, 0xe0d8f0], fog: [0x302e3a, 0xd0c8e4], sun: [0x8a8494, 0xfff0e8], hemi: [0x403e4a, 0xe0dcf0], sea: [0x24222e, 0x8a88c8], fogK: 1.1, weather: 'fireflies', music: 'ring' },
  roll: { name: 'Tumbledown', sub: 'Where the boulders roll', top: [0x141618, 0x3a78c8], hor: [0x343632, 0xd8e4ec], fog: [0x30322e, 0xc8d4d8], sun: [0x8a8a84, 0xfff4e0], hemi: [0x40423c, 0xdce4e0], sea: [0x262824, 0x7aa0c0], fogK: 1.1, weather: 'wind', music: 'roll' },
  tee: { name: 'Teeterfall', sub: 'Where the heavier pan sinks', top: [0x18140e, 0x4a7ab8], hor: [0x3e382e, 0xf0d8a8], fog: [0x38342a, 0xd8c8a0], sun: [0x9a9080, 0xfff0d0], hemi: [0x4a463a, 0xe8e0c0], sea: [0x2a2820, 0x8ab0c8], fogK: 1, weather: 'pollen', music: 'tee' },
  bub: { name: 'Bubblemere', sub: 'Where bubbles carry you', top: [0x0e1a24, 0x3a7a9a], hor: [0x2e4a58, 0xb8e8f0], fog: [0x2a3e48, 0x8ac8d8], sun: [0x8a98a0, 0xfff8e8], hemi: [0x3a4e58, 0xc8e8f0], sea: [0x1e3440, 0x5ab0c8], fogK: 1, weather: 'fireflies', music: 'bub' },
  cap: { name: 'Capwood', sub: 'Where the mushrooms throw you', top: [0x140e1a, 0x3a2a5a], hor: [0x3a3448, 0xc8b0d8], fog: [0x2e2a3a, 0x9a88b0], sun: [0x8a8098, 0xfff0e0], hemi: [0x4a4258, 0xd0c0e0], sea: [0x2a2438, 0x7a68a0], fogK: 1, weather: 'fireflies', music: 'cap' },
  echo: { name: 'Echovale', sub: 'Where every spell is cast twice', top: [0x141e22, 0x3a6a7a], hor: [0x4a5e62, 0xc8e4dc], fog: [0x3e5052, 0xb0ccc4], sun: [0x8a9a98, 0xfff8e8], hemi: [0x4e6260, 0xd0e8e0], sea: [0x2e4248, 0x88b0b0], fogK: 1.1, weather: 'fireflies', music: 'echo' },
  prism: { name: 'Prismhold', sub: 'Where the crystals remember', top: [0x1a1428, 0x4a3a9a], hor: [0x5a4a78, 0xd8c0ff], fog: [0x4a3e66, 0xc0a8e8], sun: [0x9a90b8, 0xfff0ff], hemi: [0x5a4e78, 0xd8c8ff], sea: [0x3a2e58, 0xa890d8], fogK: 1.2, weather: 'fireflies', music: 'prism' },
  sun: { name: 'The Sun', sub: 'Where the light comes from', top: [0x3a2a1a, 0xc0601a], hor: [0x9a7050, 0xf0a050], fog: [0x8a6a50, 0xc88050], sun: [0xd0b090, 0xffd8a0], hemi: [0xa89070, 0xb89070], sea: [0x5a3a20, 0xe08a40], fogK: 1.6, weather: 'pollen', music: 'sun' },
  shell: { name: 'The Sun', sub: 'What\'s left of it', top: [0x04030a, 0x04030a], hor: [0x5a2c26, 0x5a2c26], fog: [0x2a1620, 0x2a1620], sun: [0xffc490, 0xffc490], hemi: [0x7a6488, 0x7a6488], sea: [0x1a0e14, 0x1a0e14], fogK: 1.6, weather: 'embers', music: 'hush' },
  tide: { name: 'Tidewell', sub: 'The sea that breathes', top: [0x22344a, 0x2f7ad0], hor: [0x7890a0, 0xbfeaff], fog: [0x6a8088, 0xb8e4f0], sun: [0xc0ccd0, 0xfff2d8], hemi: [0x7a9098, 0xc8f0ff], sea: [0x6a8890, 0xd8f4ff], fogK: 1.1, weather: 'spray', music: 'tide' },
  rime: { name: 'Rimehollow', sub: 'Snow and silence under the aurora', top: [0x0e1630, 0x1a3a7a], hor: [0x8a9ab4, 0xc8f0e8], fog: [0x9aa8be, 0xd8e8f0], sun: [0xc8d4ec, 0xfff0e0], hemi: [0xa0b0d0, 0xd8ecff], sea: [0xa8b4c8, 0xe8f4ff], fogK: 0.85, weather: 'snow', music: 'rime' },
  hush: { name: 'Hushpeak', sub: 'The last isle', top: [0x16131f, 0x30409a], hor: [0x4a4258, 0xffcde6], fog: [0x403a4e, 0xe8c8e0], sun: [0x9890b0, 0xffe0f0], hemi: [0x6a6480, 0xe0d0ff], sea: [0x4a4458, 0xf0d8ec], fogK: 0.9, weather: 'storm', music: 'hush' },
};
export function lookOf(level) { return LOOK[level] || LOOK[level?.startsWith('road-') ? level.slice(5) : 'home'] || LOOK.home; }

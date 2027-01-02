// The floating islands: shapes, ground height queries, terrain meshes, trees, rocks, buildings.
import * as THREE from 'three';
import { U, patchLit, patchSeason, patchGround, patchRock, patchTree, makeGrass, thinGrass, makeWater } from './shaders.js';
import { glowSprite } from './fx.js';
import { thinTrees, plant, litter, flowerGeo, AUTUMN, EVERGREEN, SUMMER } from './flora.js';

// ---------- deterministic noise ----------
export function rng(seed) { let a = seed >>> 0; return () => { a |= 0; a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
// Only ever asked at whole numbers, and neighbours ask for the same ones again and again: remember the last answer per slot.
const HX = new Float64Array(16384).fill(NaN), HZ = new Float64Array(16384), HV = new Float64Array(16384);
function hash2(x, z) { const k = (Math.imul(x, 73856093) ^ Math.imul(z, 19349663)) >>> 7 & 16383; if (HX[k] === x && HZ[k] === z) return HV[k]; const s = Math.sin(x * 127.1 + z * 311.7) * 43758.5453; HX[k] = x; HZ[k] = z; return HV[k] = s - Math.floor(s); }
function vnoise(x, z) { const xi = Math.floor(x), zi = Math.floor(z); let fx = x - xi, fz = z - zi; fx = fx * fx * (3 - 2 * fx); fz = fz * fz * (3 - 2 * fz);
  const a = hash2(xi, zi), b = hash2(xi + 1, zi), c = hash2(xi, zi + 1), d = hash2(xi + 1, zi + 1); return a + (b - a) * fx + (c - a) * fz + (a - b - c + d) * fx * fz; }
export function fbm(x, z) { let v = 0, a = 0.5; for (let i = 0; i < 4; i++) { v += a * vnoise(x, z); x = x * 2.03 + 7.1; z = z * 2.03 + 3.7; a *= 0.5; } return v; }
const g = (dx, dz, s) => Math.exp(-(dx * dx + dz * dz) / (2 * s * s));
const sstep = (a, b, x) => { const t = Math.min(1, Math.max(0, (x - a) / (b - a))); return t * t * (3 - 2 * t); };

// ---------- island definitions (local coords: x east, z south; centre at cx,cz; ground at cy + h) ----------
// The five big isles are drawn at SC times their design size: layouts are written in design coordinates and P() scales them,
// so everything spreads out. Groups that must keep their spacing (bounce pads, crests over vents, stepping stones) are
// placed from a scaled anchor plus an unscaled offset (see PA and PW).
export const SC = 1.6;
const MAIN = { x: 0, y: 2, z: -(18.2 + 19.4 + 50.4 * SC) }; // the bridge from Lantern Rest keeps its length
export const CINDER = { x: 3200, y: 6, z: 0 }; // another world: far beyond the fog, reached only by sky-ship
// Cinderglass's other isles, each reached from the landing isle by a road of heat vents
export const CSPOUT = { x: 2965, y: 10, z: -30 }, CRAFT = { x: 3440, y: 4, z: -40 }, CHOLLOW = { x: 3215, y: 16, z: -262 };
export const CINDER_ISLES = ['cinder', 'cspout', 'craft', 'chollow'];
export const RIME = { x: -3200, y: 8, z: 0 };
export const CLOCK = { x: 0, y: 6, z: 3200 }; // the inner world of roots and clockwork
const tseg = (x, z, p, q) => { const dx = q[0] - p[0], dz = q[1] - p[1], t = Math.max(0, Math.min(1, ((x - p[0]) * dx + (z - p[1]) * dz) / (dx * dx + dz * dz))); return Math.hypot(x - p[0] - dx * t, z - p[1] - dz * t); };
export const BLOOM = { x: -2300, y: 8, z: 2300 }; // the green world: giant flowers and vines
export const BMESAS = [{ x: 0, z: -26 }, { x: -25, z: 4 }, { x: 25, z: 4 }]; // Bloomreach's three mesas: north, west (thorns), east (soil)
export const MOON = { x: -2300, y: 60, z: -2300 }; // the pale moon where you weigh half as much
export const MOON_ISLETS = [{ id: 'moonN', dx: 0, dz: -1 }, { id: 'moonW', dx: -1, dz: 0 }, { id: 'moonE', dx: 1, dz: 0 }];
export const SPIRE = { x: -300, y: 44, z: -60 }; // the Windward Spire, west of Galecrest: only Loft reaches it
export const DUNE = { x: 2300, y: 6, z: 2300 }; // the desert world of quicksand
export const DPITS = [{ x: 24, z: -8, r: 10 }, { x: -27, z: 8, r: 6 }, { x: 0, z: 19, r: 3.6 }]; // Dunereach's quicksand: the east lake, the west pool, one on the path
export const STORM = { x: 0, y: 20, z: 3200 + 900 }; // the sky of weather, out past Clockroot
export const ROLL = { x: 4400, y: 8, z: 0 }; // the round hill where the boulders roll
export const RING = { x: 0, y: 8, z: -4400 };
export const YEAR = { x: 2200, y: 8, z: 4400 }; // the wood where every spell is a season
export const TIND = { x: -2200, y: 8, z: 4400 };
export const WOOL = { x: -2200, y: 8, z: -4400 }; // the downs where the glowing flock grazes
export const TRUN = { x: 4400, y: 8, z: 2200 }; // the old quarry lines, where the carts still run
export const LODE = { x: 4400, y: 8, z: -2200 }; // the moor of lodestones, where iron is drawn to the standing stones
export const SWAY = { x: -4400, y: 8, z: -2200 }; // the forest of great trees, where you swing on lianas
export const GLISS = { x: 4400, y: 8, z: -4400 }; // the frozen mere, where ice blocks slide until something stops them
export const MUM = { x: -4400, y: 8, z: 4400 }; // the hill of the mummers, bronze players who copy your every step
export const SPAN = { x: 4400, y: 10, z: 4400 }; // the highland of old ropeways, where lines run downhill between the towers
export const SLIP = { x: -4400, y: 8, z: 2200 }; // the clay dale, where wind bends soft clay and fire bakes it
export const WEIR = { x: 2200, y: 10, z: -4400 }; // the terraced hill where water finds its way down stone channels // the heath where fire runs through the dry grass
export const TEE = { x: -4300, y: 6, z: 0 }; // the meadow of scales, where the heavier pan sinks
export const BUB = { x: -3300, y: 6, z: -3300 }; // the sea of bubbles: anemones blow them, you ride them up
export const CAP = { x: 3300, y: 6, z: 3300 }; // the mushroom wood, where caps grow, shrink and throw you
export const ECHO = { x: -3300, y: 10, z: 3300 }; // the valley of echoes, where a spell cast on an echo stone is cast again
export const PRISM = { x: 3300, y: 8, z: -3300 }; // the world of crystals that keep the last spell
export const SOLO = ['rime', 'clock', 'tide', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee', 'roll', 'ring', 'year', 'tind', 'weir', 'wool', 'trun', 'lode', 'slip', 'sway', 'span', 'mum', 'gliss']; // the worlds of one isle each, with their own rule module
export const SHELL = { x: 3300, y: 40, z: -2300 }; // the black shell of the sun, where the giant is (giant.js)
export const SUN = { x: 2300, y: 30, z: -2300 }; // the sun itself: a crown of gold stone on its dimming surface, where Orrin went
export const SCOURTS = [{ x: 0, z: -27, a: 0 }, { x: 23.4, z: 13.5, a: 2.094 }, { x: -23.4, z: 13.5, a: 4.189 }]; // the three mirror courts, in design coordinates
export const TIDE = { x: 0, y: 4, z: -3200 }; // the sea world: a basin whose sea breathes in and out
// Tidewell's layout: the three shrine rocks (east by sandbar, west by Terra, north by raft), the sandbars, the causeway
export const TSHRINES = [{ x: 27, z: -2 }, { x: -21, z: -9 }, { x: 0, z: -27 }], TBARS = [[[9, 4], [15, 10], [22, 8], [27, 1]], [[-8, 8], [-15, 15], [-24, 14]]], TSEA = { low: -1.7, high: 1.3, bed: -3 };
// Clockroot's machines, in design coordinates: the lift tower (west), the cog tower (east), the swing arm's pivot (north edge)
export const CTOWERS = [{ x: -24, z: -4 }, { x: 24, z: -4 }], CPIVOT = { x: 0, z: -36, arm: 14 }; // the third world, cold and far the other way
// Rimehollow's layout, in design coordinates: the frozen lake (east), the ice mesa (west), the blizzard field (north)
export const RLAKE = { x: 26, z: 2, r: 13, isle: 3 }, RMESA = { x: -28, z: -4 }, RSPIRE = { x: -16, z: 20 };
const MIST = { x: 210, y: 4, z: 10 }, HUSH = { x: 205, y: 0, z: -255 }, GALE = { x: -195, y: 8, z: 40 }, DUSK = { x: 10, y: -4, z: 215 };
// Galecrest's three floating crests, each holding a chime. Reached by riding updraft vents and gliding.
// lx, lz are world offsets from Galecrest's centre: each crest keeps its distance from the vent that reaches it.
export const CRESTS = [{ id: 'gc1', lx: -7 * SC - 7, lz: -9 * SC - 9, y: 10, R: 6.5 }, { id: 'gc2', lx: -7 * SC + 23, lz: -9 * SC - 11, y: 18, R: 6 }, { id: 'gc3', lx: 15 * SC - 7, lz: 15 * SC + 9, y: 27, R: 6 }];
// Hushpeak: a base isle, four floating tiers spiralling up around a dark spire, and an arena on top.
// lx, lz are world offsets from Hushpeak's centre, wide enough to clear the arena above.
export const HUSH_TIERS = [200, 164, 128, 92].map((deg, k) => ({ id: 'h' + (k + 1), lx: Math.cos(deg * Math.PI / 180) * 30, lz: Math.sin(deg * Math.PI / 180) * 30, y: 6.5 * (k + 1), R: 7.5 }));
export const ARENA_R = 15 * SC; // the boss arena's radius in world units
export const ARENA_Y = 32;
export const POND = { island: 'main', lx: 24, lz: 12, r: 9.5, level: -1.55 };
// Mistmere's lake starts dry (level far below the bed) and fills to `full` when its three springs wake.
export const LAKE = { island: 'mist', lx: 0, lz: 0, r: 19, level: -12, full: -0.85 };
export const WATERS = [POND, LAKE];
// Yearwood's ground (design coordinates): a level wood at 2, the falls mesa east, the sunflower wall west, the pond basin
// north, and the river channel across at z -10 from the foot of the falls to the west edge. Water stands at 1.5 in river and
// pond; in winter year.js sets YR.ice (river segments of 10 from x0) and YR.pondIce, and the ice is ground at 1.75.
export const YR = { z: -10, half: 3.0, edge: 4.2, deep: 3.2, x0: -50, x1: 17.8, base: 2.0, water: 1.5, iceY: 1.75, ice: [], pondIce: false,
  mesa: { x: 26, z: -10, r: 6.5, h: 13 }, wall: { x: -26, z: 12, r: 5.5, h: 11 }, pond: { x: 0, z: -27, r: 8, deep: 6 } }; // the cliffs are colliders in year.js: terrain alone does not stop you
function yearH(x, z) {
  const d = Math.hypot(x, z), dz = Math.abs(z - YR.z), dp = Math.hypot(x - YR.pond.x, z - YR.pond.z);
  let y = YR.base + (fbm(x * 0.06 + 3, z * 0.06 + 9) - 0.5) * 1.6 * sstep(6, 14, d) * (1 - sstep(30, 40, d)) * sstep(YR.edge + 1, YR.edge + 6, dz) * sstep(YR.pond.r + 2, YR.pond.r + 6, dp);
  y += YR.mesa.h * (1 - sstep(YR.mesa.r, YR.mesa.r + 1.2, Math.hypot(x - YR.mesa.x, z - YR.mesa.z)));
  y += YR.wall.h * (1 - sstep(YR.wall.r, YR.wall.r + 1.2, Math.hypot(x - YR.wall.x, z - YR.wall.z)));
  const pk = 1 - sstep(YR.pond.r, YR.pond.r + 2, dp); if (pk > 0) { y -= YR.pond.deep * pk; if (YR.pondIce) y = Math.max(y, YR.iceY); }
  if (x < YR.x1 + 1.5) { const k = (1 - sstep(YR.half, YR.edge, dz)) * (1 - sstep(YR.x1, YR.x1 + 1.5, x)); if (k > 0) { y -= YR.deep * k; if (YR.ice[Math.max(0, Math.floor((x - YR.x0) / 10))] && dz < YR.edge + 0.2) y = Math.max(y, YR.iceY); } }
  return y;
}
function yearWet(x, z) { return (x < YR.x1 + 1 && Math.abs(z - YR.z) < YR.edge + 0.4) || Math.hypot(x - YR.pond.x, z - YR.pond.z) < YR.pond.r + 1.6; }

// Tinderfell's ground (design coordinates): a rolling heath at 2, a mesa east whose cliff is a collider in tind.js, the
// landing path from the south to the heart. The grass on it is tind.js's own (it burns), not the usual blades.
export const TF = { base: 2.0, mesa: { x: 28, z: -8, r: 6, h: 13 }, needle: { x: -22, z: -16, r: 2.2, h: 22 }, heart: { x: 0, z: 4 } };
// Weirholm's ground (design coordinates): a summit with the spring, a middle terrace, the base; the cliffs between are
// colliders in weir.js and stairs (ramps) climb them. Flat terraces, so the channels on them run level.
export const WF = { base: 1.5, c: { x: 0, z: -4 }, sum: { r: 8, h: 17.5 }, t1: { r: 20, h: 9.5 }, guard: { x: -24, z: 13 },
  ch: { e: [[1.4, -4], [14.4, -4]], n: [[0, -5.4], [0, -17.5]], w: [[-1.4, -4], [-7.6, -4]], s: [[0, -2.6], [0, 7], [3, 9], [3, 22], [4.4, 28.5]], nw: [[0.8, -17.5], [6, -17.5], [6, -38.6]],
    ns: [[-0.6, -18.3], [-0.9, -25.1]], t0: [[3.6, 29.2], [0.4, 32.6]], t1: [[4.4, 29.6], [4.4, 33.4]], t2: [[5.2, 29.2], [8.4, 32.6]] } }; // the channels, from their mouths
// Woolbright's ground (design coordinates): rolling downs; the east mesa with a terrace ring round it and a ramp up to the terrace
// (the last step to the top is too high for a lumb); the north crag, a shelf on the island's north edge; the south-east tor.
export const WO = { base: 1.5, mesa: { x: 27, z: 4, r: 7, h: 10.5, tr: 11.5, th: 6 }, rampA: { x: 13, z: 19.5 }, rampB: { x: 22.2, z: 13.2 },
  crag: { x: 0, z: -31, r: 6.5, h: 13 }, bowl: { x: 0, z: -21.6 }, tor: { x: 31, z: 20, r: 1.8, h: 8.5 }, guard: { x: -22, z: 20 }, heart: { x: -4, z: 6 } };
function woolH(x, z) { const M = WO.mesa, C = WO.crag, dm = Math.hypot(x - M.x, z - M.z), dc = Math.hypot(x - C.x, z - C.z);
  let y = WO.base + (fbm(x * 0.05 + 11, z * 0.05 + 4) - 0.5) * 3.2 * sstep(4, 10, Math.hypot(x - WO.heart.x, z - WO.heart.z)) * (1 - sstep(34, 42, Math.hypot(x, z))) * sstep(M.tr + 0.5, M.tr + 4, dm) * sstep(C.r + 1, C.r + 4, dc) * sstep(2, 5, Math.hypot(x - WO.rampA.x, z - WO.rampA.z));
  y = Math.max(y, M.th * (1 - sstep(M.tr, M.tr + 0.6, dm)), M.h * (1 - sstep(M.r, M.r + 0.3, dm)), C.h * (1 - sstep(C.r, C.r + 0.6, dc)));
  { const A = WO.rampA, B = WO.rampB, dx = B.x - A.x, dz = B.z - A.z, L2 = dx * dx + dz * dz, t = ((x - A.x) * dx + (z - A.z) * dz) / L2; // the ramp up to the terrace
    if (t > -0.05 && t < 1.1) { const tc = Math.max(0, Math.min(1, t)), lat = Math.hypot(x - A.x - dx * tc, z - A.z - dz * tc), w = 1 - sstep(1.5, 2.1, lat); y = Math.max(y, y + (WO.base + (M.th - WO.base) * tc - y) * w); } }
  return y; }
// Trundlewick's ground (design coordinates): a quarry plain; the depot on a low rise in the north-west (the yard runs down
// west from it), the east mesa the incline climbs, flat ground round the guardian's loop in the south-west
export const TR = { base: 1.5, depot: { x: -3, z: -16, r0: 3, r1: 15, h: 3 }, mesa: { x: 26, z: -2, r: 8, h: 12 }, heart: { x: 9, z: 24 }, guard: { x: -24, z: 24 }, loopR: 6 };
// Lodemoor in design units (the island carries S: SC): a slate heath; a walled court in the east, the west crag (a cliff all
// round, so only the iron stair climbs it), an arch in the south-east, flat ground round the guardian in the north-west
export const LD = { base: 1.5, court: { x: 24, z: -4, half: 7 }, crag: { x: -26, z: 6, r: 6, h: 8 }, arch: { x: 20, z: 22 }, heart: { x: -8, z: 20 }, guard: { x: -20, z: -20 } };
function lodeH(x, z) { const C = LD.court, K = LD.crag, A = LD.arch, Gd = LD.guard, dc = Math.max(Math.abs(x - C.x), Math.abs(z - C.z)), dg = Math.hypot(x - Gd.x, z - Gd.z), dk = Math.hypot(x - K.x, z - K.z);
  let y = LD.base + (fbm(x * 0.05 + 11, z * 0.05 + 41) - 0.5) * 1.4 * (1 - sstep(34, 42, Math.hypot(x, z)));
  for (const [kx, kz, kr, kh] of [[-4, -6, 4, 1.8], [6, -24, 3.5, 1.6], [34, 20, 3, 1.4], [-10, 34, 3, 1.2]]) y += kh * (1 - sstep(kr * 0.4, kr, Math.hypot(x - kx, z - kz))); // rocky knolls
  y = y + (LD.base - y) * (1 - sstep(C.half + 1, C.half + 4, dc)); y = y + (LD.base - y) * (1 - sstep(8, 11, dg)) * 0.85; y = y + (LD.base - y) * (1 - sstep(5, 8, Math.hypot(x - A.x, z - A.z)));
  y = y + (LD.base - y) * (1 - sstep(K.r + 1, K.r + 5, dk));
  return Math.max(y, LD.base + K.h * (1 - sstep(K.r, K.r + 0.25, dk))); }
// Slipdale in design units (the island carries S: SC): a dale of clay pits; the east mesa (a cliff all round, 10 high), flat
// ground round the guardian's slip pool in the north-west, the heart in the south-west
export const SD = { base: 1.5, mesa: { x: 26, z: -4, r: 8, h: 10 }, heart: { x: -10, z: 20 }, guard: { x: -22, z: -20 }, pool: { x: -30, z: -26, r: 3.2 }, flat: [[12, 16, 9], [0, -30, 8], [-30, 0, 7], [26, -4, 18]] };
function slipH(x, z) { const M = SD.mesa, dm = Math.hypot(x - M.x, z - M.z);
  let y = SD.base + (fbm(x * 0.06 + 31, z * 0.06 + 7) - 0.5) * 1.6 * (1 - sstep(34, 42, Math.hypot(x, z)));
  for (const [kx, kz, kr] of [[-14, -6, 3.4], [4, 6, 2.6], [-26, 14, 3], [18, 30, 2.4], [-6, -22, 2.8]]) y -= 0.9 * (1 - sstep(kr * 0.5, kr, Math.hypot(x - kx, z - kz))); // clay pits
  for (const [fx, fz, fr] of SD.flat) y = y + (SD.base - y) * (1 - sstep(fr * 0.7, fr, Math.hypot(x - fx, z - fz))); // flat ground where the clay stands
  const Gd = SD.guard; y = y + (SD.base - y) * (1 - sstep(9, 12, Math.hypot(x - Gd.x, z - Gd.z))) * 0.9;
  return Math.max(y, SD.base + M.h * (1 - sstep(M.r, M.r + 0.25, dm))); }
// Mummerfold in design units (the island carries S: SC): a green hill of players' yards; the walled court in the east, the
// gallery and the maze in the north, the two-statue yard in the west, the guardian's ring in the north-west, Marlo's stage in
// the south-west, the tor (the blossom) in the south-east
export const MF = { base: 1.5, court: { x: 30, z: -6, r: 6 }, tor: { x: 22, z: 28, r: 2.2, h: 11 }, guard: { x: -22, z: -15 }, heart: { x: 6, z: 16 }, stage: { x: -18, z: 26 },
  flat: [[0, 38, 6], [30, -6, 9], [19, 8, 9], [6, 16, 4], [5, -27, 17], [-22, -15, 11], [-27.5, 2.5, 10.5], [-18, 26, 8], [22, 28, 5]] };
// no grass where the mummers play: the yards, the maze, the gallery, the stage, the court and the Masquer's ring (design units in, world offsets inside)
const MUM_BARE = [[22, 38, 6, 20], [-56, -32, -6, 14], [-9.8, 7.8, -57.8, -44.2], [-12, 32, -39.6, -36.4], [-38, -19.6, 36.4, 47]];
function mumBare(lx, lz) { const x = lx * SC, z = lz * SC; if (MUM_BARE.some(([x0, x1, z0, z1]) => x > x0 - 0.6 && x < x1 + 0.6 && z > z0 - 0.6 && z < z1 + 0.6)) return true;
  return Math.hypot(x - 48, z + 9.6) < 10.6 || Math.hypot(x + 35.2, z + 24) < 15; }
function mumH(x, z) { const T = MF.tor;
  let y = MF.base + (fbm(x * 0.05 + 71, z * 0.05 + 29) - 0.5) * 2 * (1 - sstep(34, 42, Math.hypot(x, z)));
  for (const [fx, fz, fr] of MF.flat) y = y + (MF.base - y) * (1 - sstep(fr * 0.7, fr, Math.hypot(x - fx, z - fz))); // flat ground where the yards are
  return Math.max(y, MF.base + T.h * (1 - sstep(T.r, T.r + 0.25, Math.hypot(x - T.x, z - T.z)))); } // the tor
// Glissmere in world offsets from its centre (the island carries S: SC, so its height function turns design units into these).
// The rinks are grids of GL.CS world units; rows run north to south, columns west to east. Cells: . ice, # rock, N the needle,
// L the beacon rock, R the floe stack, s a snow drift, ~ open water, c cracked ice, P a plate, B a block's home (on ice).
// `lv` is the rink's floor: the mere's ice, the shore (Ivo's ice-house) or the causeway's deck.
export const GL = { base: 1.5, ice: 0.2, deck: 1.5, CS: 3, heart: { x: 0, z: 42 }, ivo: { x: -36.5, z: 50 }, guard: { x: -45, z: 0 }, mere: { x: 0, z: -12, ax: 50, az: 32 },
  rinks: {
    east: { x0: 24, z0: -18, lv: 'ice', rows: ['...........', '........B..', '...........', '...........', '......N....', '...........', '....B......', '.#.........', '...........', '.........#.'] },
    north: { x0: -13.5, z0: -60, lv: 'ice', rows: ['~~~~~~~~~', '~~~~L~~~~', '~~~~P~~~~', '~~~~~~~~~', '~~~~~~~~~', '....s....', '....B....', '.........'] },
    lead: { x0: -21, z0: -30, lv: 'ice', rows: ['~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~', '~~~~~~RR~~~~~~', '~~~~~~RR~~~~~~', '~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~', '~~~~~~~~~~~~~~'] },
    arena: { x0: -60, z0: -15, lv: 'ice', rows: ['cccccccccc', 'cccccccccc', 'cc#ccccccc', 'cccccccccc', 'cccccc#ccc', 'cccccccccc', 'cccccccccc', 'ccc#cccccc', 'cccccccccc', 'cccccccccc'] },
    ivo: { x0: -50, z0: 22, lv: 'base', wall: true, rows: ['##s#s#s##', '#....#.##', '#..B....#', '#.....B.#', '#.......#', '#.B.....#', '#.......#', '#.......#'] },
    cause: { x0: -196, z0: -40, lv: 'deck', rows: ['sP....~.....~~....~.....~~....~....~~...~.....B.'] },
  } };
GL.dock = { x0: -67, x1: -50, z0: -41.5, z1: -35.5 }; // the causeway's foot on the island, flat at the deck's height
// the Rimelight, Glissmere's dungeon (rimelight.js): its islet (offsets from GLISS) and three rinks, the ground's and two floors' (y offsets from GLISS.y)
GL.light = { x: 150, z: -6, R: 32, F1: 9, F2: 15.9, TOP: 23.9 };
{ const L = GL.light, y = GL.base; Object.assign(GL.rinks, {
  l0: { x0: L.x - 10.5, z0: L.z + 2, y, rows: ['......P', '.......', 'ooooooo', '.......', '#...B..', '.......', '.......'] },
  l1: { x0: L.x - 10.5, z0: L.z - 25, y: y + L.F1, rows: ['..B#...', '.......', '#...#..', '..#....', '...#...', '.......', '.......'] },
  l2: { x0: L.x - 10.5, z0: L.z + 5, y: y + L.F2, rows: ['.....B.', '.......', '...P...', '..#.#..', 'P...#.B', '.......', '.......'] } }); }
function glissRect(R) { const r = GL.rinks[R], w = r.rows[0].length * GL.CS, h = r.rows.length * GL.CS; return { x0: r.x0, x1: r.x0 + w, z0: r.z0, z1: r.z0 + h }; }
// how far (x, z) is outside the mere (negative inside): the ellipse of plain ice joined to the rinks on the ice
function glissMere(x, z) { const M = GL.mere; let d = (Math.hypot(x / M.ax, (z - M.z) / M.az) - 1) * Math.min(M.ax, M.az);
  for (const k of ['east', 'north', 'lead', 'arena']) { const R = glissRect(k); d = Math.min(d, Math.max(R.x0 - 1.5 - x, x - R.x1 - 1.5, R.z0 - 1.5 - z, z - R.z1 - 1.5)); } return d; }
export function glissOnIce(x, z) { return glissMere(x - GLISS.x, z - GLISS.z) < 0.5; } // on the mere's ice (world coordinates)
function glissH(lx, lz) { const x = lx * SC, z = lz * SC, r = Math.hypot(x, z);
  let y = GL.base + (fbm(lx * 0.06 + 13, lz * 0.06 + 41) - 0.5) * 2.6 * sstep(6, 12, Math.hypot(x - GL.heart.x, z - GL.heart.z)) * (1 - sstep(64, 76, r));
  y += 3.2 * g(x + 30, z + 66, 7) + 2.6 * g(x - 58, z + 40, 6) + 2.2 * g(x - 64, z - 30, 5); // snowy knolls by the shore
  y = GL.ice + (y - GL.ice) * sstep(0, 5, glissMere(x, z)); // the mere: flat ice
  const H = glissRect('ivo'), D = GL.dock; // Ivo's ice-house and the causeway's foot stand flat on the shore
  for (const [Q, lv] of [[H, GL.base], [D, GL.deck]]) { const d = Math.max(Q.x0 - x, x - Q.x1, Q.z0 - z, z - Q.z1); y = lv + (y - lv) * sstep(1, 4, d); }
  return y; }
// Spanfell in design units (the island carries S: SC): a high moor; the mesa in the east, the hill in the west, the
// Hornback's crag in the north-west field, Posy's post house in the south-west
export const SP = { base: 1.5, mesa: { x: 28, z: -2, r: 8, h: 14 }, hill: { x: -22, z: 4, r: 12, h: 8 }, crag: { x: -10, z: -24, r: 3.2, h: 8 }, heart: { x: 12, z: 22 }, post: { x: -20, z: 24 },
  flat: [[0, 36, 8], [12, 22, 6], [-10, -24, 19], [-20, 24, 10], [4, 6, 6], [0, -40, 6]] };
function spanH(x, z) { const M = SP.mesa, Cg = SP.crag, Hl = SP.hill;
  let y = SP.base + (fbm(x * 0.05 + 51, z * 0.05 + 17) - 0.5) * 2.2 * (1 - sstep(34, 42, Math.hypot(x, z)));
  for (const [fx, fz, fr] of SP.flat) y = y + (SP.base - y) * (1 - sstep(fr * 0.7, fr, Math.hypot(x - fx, z - fz))); // flat ground where the towers stand
  const dh = Math.hypot(x - Hl.x, z - Hl.z); if (dh < Hl.r) y = Math.max(y, SP.base + Hl.h * (0.5 + 0.5 * Math.cos(Math.PI * dh / Hl.r))); // the hill: a smooth round top
  y = Math.max(y, SP.base + M.h * (1 - sstep(M.r, M.r + 0.25, Math.hypot(x - M.x, z - M.z)))); // the mesa
  return Math.max(y, SP.base + Cg.h * (1 - sstep(Cg.r, Cg.r + 0.25, Math.hypot(x - Cg.x, z - Cg.z)))); } // the Hornback's crag
// Swaybough in design units (the island carries S: SC): a forest floor of roots and moss; the Old Ash in the east, the
// Canopy King's clearing in the north-west, the heart in the south-west
export const SW = { base: 1.5, ash: { x: 26, z: -4 }, guard: { x: -20, z: -16 }, heart: { x: -12, z: 22 }, flat: [[26, -4, 13], [-20, -16, 11], [0, -36, 8], [-36, 0, 8], [-12, 22, 6]] };
function swayH(x, z) { let y = SW.base + (fbm(x * 0.05 + 11, z * 0.05 + 3) - 0.5) * 2.0 * (1 - sstep(34, 42, Math.hypot(x, z)));
  for (const [rx, rz, ra] of [[-6, 8, 0.6], [12, 14, 2.1], [-28, -4, 1.2], [8, -26, 2.6], [30, 24, 0.3]]) { const dx = x - rx, dz = z - rz, along = dx * Math.cos(ra) + dz * Math.sin(ra), across = -dx * Math.sin(ra) + dz * Math.cos(ra); y += 0.7 * (1 - sstep(0.4, 1.4, Math.abs(across))) * (1 - sstep(4, 9, Math.abs(along))); } // root ridges
  for (const [fx, fz, fr] of SW.flat) y = y + (SW.base - y) * (1 - sstep(fr * 0.7, fr, Math.hypot(x - fx, z - fz))); // flat ground where things stand
  return y; }
function trunH(x, z) { const M = TR.mesa, D = TR.depot, dm = Math.hypot(x - M.x, z - M.z), dd = Math.hypot(x - D.x, z - D.z);
  let y = TR.base + (fbm(x * 0.04 + 31, z * 0.04 + 7) - 0.5) * 1.1 * (1 - sstep(34, 42, Math.hypot(x, z))) * sstep(M.r + 1, M.r + 4, dm);
  y += D.h * (1 - sstep(D.r0, D.r1, dd));
  return Math.max(y, M.h * (1 - sstep(M.r, M.r + 0.3, dm))); }
function weirH(x, z) { const d = Math.hypot(x - WF.c.x, z - WF.c.z);
  let y = WF.base + (fbm(x * 0.06 + 3, z * 0.06 + 9) - 0.5) * 1.4 * sstep(WF.t1.r + 2, WF.t1.r + 6, d) * (1 - sstep(36, 42, Math.hypot(x, z)));
  y += (WF.t1.h - WF.base) * (1 - sstep(WF.t1.r, WF.t1.r + 0.8, d)); y += (WF.sum.h - WF.t1.h) * (1 - sstep(WF.sum.r, WF.sum.r + 0.8, d)); return y; }
function tindH(x, z) {
  let y = TF.base + (fbm(x * 0.05 + 7, z * 0.05 + 2) - 0.5) * 2.4 * sstep(5, 12, Math.hypot(x - TF.heart.x, z - TF.heart.z)) * (1 - sstep(34, 42, Math.hypot(x, z)));
  y += TF.mesa.h * (1 - sstep(TF.mesa.r, TF.mesa.r + 1.2, Math.hypot(x - TF.mesa.x, z - TF.mesa.z)));
  return y;
}

// Highwick, Emberfall's far country: a harvest village on its own land to the north, reached by balloon (wick.js).
// World offsets from its middle, x east, z south. The mill hill is in the north-west, the bakery's bluff in the north-east.
export const WICK = { x: 4, y: 12, z: -385, R: 104, mill: { x: -52, z: -46 }, bluff: { x: 58, z: -40, r: 17, h: 17 }, square: { x: 0, z: -4 }, land: { x: 0, z: 78 }, sty: { x: 46, z: 22 }, home: 'main',
  fields: [[-52, 26, 26, 17, 0.3], [30, 56, 21, 12, -0.4], [-20, 62, 13, 9, 0.2]], track: [[8, 40], [44, 38], [78, 16], [84, -18], [44, -70], [8, -82], [-28, -76], [-78, -34], [-86, 6], [-76, 44], [-34, 50]] };
export function wickField(x, z) { let k = 0; for (const [cx, cz, a, b, r] of WICK.fields) { const dx = x - cx, dz = z - cz, u = (dx * Math.cos(r) + dz * Math.sin(r)) / a, w = (dz * Math.cos(r) - dx * Math.sin(r)) / b; k = Math.max(k, 1 - sstep(0.86, 1.02, Math.max(Math.abs(u), Math.abs(w)))); } return k; }
function wickH(x, z) {
  const d = Math.hypot(x - WICK.square.x, z - WICK.square.z), b = WICK.bluff, m = WICK.mill, flat = sstep(26, 46, d) * sstep(b.r + 1, b.r + 16, Math.hypot(x - b.x, z - b.z));
  return (fbm(x * 0.035 + 21, z * 0.035 + 9) - 0.5) * 9 * flat + 15 * g(x - m.x, z - m.z, 17) + b.h * (1 - sstep(b.r, b.r + 5, Math.hypot(x - b.x, z - b.z) + (fbm(x * 0.12, z * 0.12) - 0.5) * 5))
    + 7 * g(x + 66, z - 58, 14) + 5 * g(x - 66, z - 52, 12) - 4 * g(x - 20, z + 58, 9);
}

// The Lantern Sea, Mistmere's far country (lowsea.js): a bowl of salt water with a reef round its rim, a harbour in the west where the
// wind road comes in, the lighthouse rock, the needle, and shoals to sail between. The water stands at the island's own y; its bed lies 6 below.
export const REED = { x: 500, y: 0, z: 20, R: 152, harbour: { x: -114, z: 0, r: 27, h: 2.6 }, lamp: { x: 74, z: -74, r: 13, h: 8 }, needle: { x: 56, z: 64, r: 5.2, h: 25 },
  shoals: [[-22, -60, 10, 2.4], [8, 40, 11, 2.8], [106, 4, 11, 4.5], [-46, 90, 10, 2.2], [-72, -92, 9, 3], [18, -116, 9, 2.6], [112, 74, 8, 2.2], [56, 64, 9, 1.4], [16, 116, 8, 2]] };
export function reedH(x, z) {
  const d = Math.hypot(x, z), n = fbm(x * 0.09 + 3, z * 0.09 + 8) - 0.5; let y = -6 + n * 2.4 + (8 + n * 5) * sstep(133, 143, d);
  for (const [cx, cz, r, h] of [[REED.harbour.x, REED.harbour.z, REED.harbour.r, REED.harbour.h], [REED.lamp.x, REED.lamp.z, REED.lamp.r, REED.lamp.h], ...REED.shoals]) { const e = Math.hypot(x - cx, z - cz) + n * 5; if (e > r * 1.4) continue; const k = 1 - sstep(r * 0.62, r * 1.3, e); y = Math.max(y, y + (h + n * (r > 20 ? 0.6 : 1.6) - y) * k); }
  return y;
}

// The Long Downs, Galecrest's far country (downs.js): rolling hills with a hamlet at the east where the wind road lands and the Listening Hill
// in the middle. The hills are one smooth sum of sines, because a hare runs over them at forty and leaves the ground at the crests.
export const DOWN = { x: -474, y: 4, z: 60, R: 160, hark: { x: 124, z: 0, r: 20 }, horn: { x: -10, z: -6 }, torn: { x: -74, z: 62, r: 40 } };
export function downH(x, z) {
  const d = Math.hypot(x, z), hx = x - DOWN.horn.x, hz = z - DOWN.horn.z; let y = 13 + 6.2 * Math.sin(x * 0.084 + 0.7 * Math.sin(z * 0.031)) + 4.6 * Math.sin(z * 0.078 + 1.2 + 0.6 * Math.sin(x * 0.027)) + 14 * Math.exp(-(hx * hx + hz * hz) / 1100);
  y += (8 - y) * sstep(138, 156, d); const k = 1 - sstep(DOWN.hark.r * 0.8, DOWN.hark.r * 1.9, Math.hypot(x - DOWN.hark.x, z - DOWN.hark.z)); return y + (9 - y) * k;
}
// Hollin End, Duskmoor's far country (hollin.js): a village street on the high north rim, only doorsteps left, and below it a bowl of mist
// (its top at `mist`) with a few dry hummocks and a well in the middle.
export const HOLL = { x: 20, y: -2, z: 432, R: 112, mist: 4.4, street: { x: 0, z: -80, r: 24, h: 7.4 }, well: { x: 0, z: 34, r: 11, h: 0.9 }, dry: [[-44, -18, 8, 6.2], [38, -10, 7, 5.9], [-36, 52, 8, 6.2], [46, 50, 8, 6.3], [4, -30, 6, 5.7]] };
export function hollH(x, z) {
  const d = Math.hypot(x, z), n = fbm(x * 0.05 + 11, z * 0.05 + 4) - 0.5; let y = n * 2 + (7.4 + n * 3) * sstep(66, 88, d);
  for (const [cx, cz, r, h] of [[HOLL.well.x, HOLL.well.z, HOLL.well.r, HOLL.well.h], [HOLL.street.x, HOLL.street.z, HOLL.street.r, HOLL.street.h], ...HOLL.dry]) { const k = 1 - sstep(r * 0.75, r * 1.5, Math.hypot(x - cx, z - cz)); y += (h - y) * k; } return y;
}
// Morrow Fair, past Hushpeak (fair.js): a level green in the sky with room for everything a fair has.
export const FAIR = { x: 300, y: 8, z: -430, R: 92 };
export function fairH(x, z) { const d = Math.hypot(x, z); return 2.5 + (fbm(x * 0.04 + 2, z * 0.04 + 7) - 0.5) * 3 * sstep(48, 84, d); }

export const ISLANDS = [
  { id: 'home', cx: 0, cy: 0, cz: 0, R: 19, depth: 16, seed: 1, wob: 0.07, grass: 1,
    h: (x, z) => (fbm(x * 0.09 + 3, z * 0.09) - 0.5) * 0.9 + 1.5 * g(x + 6, z + 3, 5),
    paths: [[[4, 9], [1, 2], [0, -8], [0, -19]], [[1, 2], [-4, -1]]] },
  // the Hall of Worlds, a small isle south of Lantern Rest that gathers a keepsake from every world you wake
  { id: 'keep', cx: 5, cy: 0.1, cz: 25, R: 8.5, depth: 9, seed: 5, wob: 0.06, grass: 1, h: (x, z) => 0.3 * g(x, z, 5), paths: [[[0, -8.5], [0, 0]]] },
  { id: 'main', S: SC, cx: MAIN.x, cy: MAIN.y, cz: MAIN.z, R: 52, depth: 34, seed: 2, wob: 0.09, grass: 1,
    h: (x, z) => (fbm(x * 0.045 + 10, z * 0.045 + 3) - 0.5) * 2.2
      + 13 * g(x + 26, z + 8, 11) + 2.4 * sstep(13, 8, Math.hypot(x, z)) - 3.2 * g(x - 24, z - 12, 7)
      + 4 * g(x - 22, z + 30, 9) + 3 * g(x + 4, z + 40, 10),
    paths: [[[0, 52], [2, 40], [5, 30], [2, 16], [0, 8]], [[2, 16], [-10, 10], [-18, 2], [-24, -6]], [[0, -8], [2, -22], [-2, -36]], [[4, -6], [14, -18], [20, -27]], [[5, 30], [13, 26]]] },
  { id: 'perch', cx: MAIN.x - 26 * SC - 38, cy: 9, cz: MAIN.z - 8 * SC - 2, R: 8, depth: 9, seed: 3, wob: 0.1, grass: 1,
    h: (x, z) => (fbm(x * 0.2, z * 0.2) - 0.5) * 0.6 + 0.8 * g(x, z, 3), paths: [] },
  { id: 'step1', cx: MAIN.x + 30 * SC + 3, cy: 8.4, cz: MAIN.z + 24 * SC - 2, R: 2.7, depth: 3.5, seed: 4, wob: 0.12, grass: 0, h: () => 0, paths: [] },
  { id: 'step2', cx: MAIN.x + 30 * SC + 7, cy: 11.1, cz: MAIN.z + 24 * SC - 9, R: 2.7, depth: 3.5, seed: 5, wob: 0.12, grass: 0, h: () => 0, paths: [] },
  { id: 'crown', cx: MAIN.x + 30 * SC + 1, cy: 13.6, cz: MAIN.z + 24 * SC - 16, R: 6, depth: 7, seed: 6, wob: 0.1, grass: 1,
    h: (x, z) => 0.7 * g(x, z, 2.5), paths: [] },
  // Mistmere: a ring of land around a deep lake bed, with a small islet in the middle
  { id: 'mist', S: SC, cx: MIST.x, cy: MIST.y, cz: MIST.z, R: 44, depth: 30, seed: 7, wob: 0.09, grass: 1,
    h: (x, z) => { const d = Math.hypot(x, z); return (fbm(x * 0.05 + 30, z * 0.05 + 8) - 0.5) * 2 - 7.5 * sstep(19, 12, d) + 8.3 * sstep(6.5, 3.2, d) + 5 * g(x - 24, z + 22, 8) + 3.5 * g(x + 20, z - 26, 9); },
    paths: [[[-44, 0], [-32, 2], [-24, 5]], [[-24, 5], [-20, 17], [-6, 26], [4, 28]], [[-24, 5], [-22, -10], [-12, -24], [0, -30], [14, -27]]] },
  { id: 'hush', S: SC, cx: HUSH.x, cy: HUSH.y, cz: HUSH.z, R: 34, depth: 26, seed: 9, wob: 0.08, grass: 1,
    h: (x, z) => (fbm(x * 0.06 + 50, z * 0.06 + 9) - 0.5) * 1.6 + 1.4 * sstep(10, 5, Math.hypot(x, z)), paths: [[[-34, 0], [-24, 0], [-15, -2]]] },
  ...HUSH_TIERS.map((t, k) => ({ id: t.id, cx: HUSH.x + t.lx, cy: HUSH.y + t.y, cz: HUSH.z + t.lz, R: t.R, depth: 6, seed: 30 + k, wob: 0.09, grass: 1, h: (x, z) => 0.4 * g(x, z, 3), paths: [] })),
  { id: 'arena', S: SC, cx: HUSH.x, cy: HUSH.y + ARENA_Y, cz: HUSH.z, R: 15, depth: 9, seed: 15, wob: 0.04, grass: 1, h: (x, z) => (fbm(x * 0.2, z * 0.2) - 0.5) * 0.3, paths: [] },
  { id: 'gale', S: SC, cx: GALE.x, cy: GALE.y, cz: GALE.z, R: 40, depth: 30, seed: 16, wob: 0.09, grass: 1,
    h: (x, z) => (fbm(x * 0.05 + 70, z * 0.05 + 4) - 0.5) * 2.6 + 4.5 * g(x + 24, z - 14, 11) + 2 * sstep(11, 7, Math.hypot(x, z)),
    paths: [[[40, 0], [26, 0], [10, 0]], [[10, 0], [-4, -6], [-7, -9]], [[10, 0], [14, 9], [15, 15]], [[14, 9], [24, 8]]] },
  ...CRESTS.map((c, k) => ({ id: c.id, cx: GALE.x + c.lx, cy: GALE.y + c.y, cz: GALE.z + c.lz, R: c.R, depth: 6, seed: 40 + k, wob: 0.09, grass: 1, h: (x, z) => 0.4 * g(x, z, 3), paths: [] })),
  { id: 'dusk', S: SC, cx: DUSK.x, cy: DUSK.y, cz: DUSK.z, R: 42, depth: 28, seed: 17, wob: 0.09, grass: 1,
    h: (x, z) => (fbm(x * 0.06 + 90, z * 0.06 + 2) - 0.5) * 1.8 + 2.6 * g(x, z - 33, 8),
    paths: [[[0, -42], [0, -31], [0, -19], [0, -6]], [[0, -19], [-10, -12], [-18, -9], [-26, -6]], [[0, -19], [9, -10], [17, -4], [26, 2]], [[0, -6], [-4, 14], [2, 24], [0, 33]]] },
  // Cinderglass: black glass and basalt over a sea of fire. A central rise for its heart, a high ridge to glide from.
  { id: 'cinder', S: SC, cx: CINDER.x, cy: CINDER.y, cz: CINDER.z, R: 44, depth: 34, seed: 61, wob: 0.1, grass: 0, pal: 'cinder',
    h: (x, z) => (fbm(x * 0.06 + 11, z * 0.06 + 5) - 0.5) * 2.4 + 3 * sstep(13, 6, Math.hypot(x, z)) + 9 * g(x + 30, z + 22, 7) + 6 * g(x - 33, z + 18, 6) + 2.5 * g(x - 18, z - 26, 8),
    paths: [[[0, 44], [0, 30], [2, 18], [0, 8]], [[0, 8], [-14, -6], [-26, -14]], [[0, 8], [14, -6], [26, -14]], [[0, 8], [0, -20], [0, -32]]] },
  // Rimehollow: snowfields under an aurora. A rise for its heart, a frozen lake to the east, a wind-scoured field to the north
  { id: 'rime', S: SC, cx: RIME.x, cy: RIME.y, cz: RIME.z, R: 46, depth: 34, seed: 71, wob: 0.08, grass: 0, pal: 'rime',
    h: (x, z) => { const dl = Math.hypot(x - RLAKE.x, z - RLAKE.z); return (fbm(x * 0.06 + 51, z * 0.06 + 3) - 0.5) * 1.8 + 2 * sstep(11, 5, Math.hypot(x, z)) - 4.2 * sstep(RLAKE.r + 2, RLAKE.r - 1, dl) + 4.2 * sstep(RLAKE.isle + 1.5, RLAKE.isle - 0.5, dl) + 4 * g(x + 22, z + 30, 7) + 3.5 * g(x - 24, z - 30, 8) + 2.5 * g(x + 34, z - 24, 6); },
    paths: [[[0, 46], [0, 30], [0, 8]], [[0, -6], [0, -24], [0, -40]], [[-6, 2], [-18, -2]], [[6, 2], [12, 2]], [[0, 22], [-12, 20]]] },
  // Clockroot: mossy ground over great roots, with old clockwork half grown into it
  { id: 'clock', S: SC, cx: CLOCK.x, cy: CLOCK.y, cz: CLOCK.z, R: 40, depth: 34, seed: 81, wob: 0.08, grass: 1, turf: 0.62, pal: 'clock',
    h: (x, z) => (fbm(x * 0.07 + 61, z * 0.07 + 9) - 0.5) * 1.6 + 1.6 * sstep(10, 5, Math.hypot(x, z)) + 3 * g(x + 20, z - 26, 6) + 2.5 * g(x - 26, z - 22, 5),
    paths: [[[0, 40], [0, 24], [0, 7]], [[-6, 0], [-18, -2]], [[6, 0], [18, -2]], [[0, -7], [0, -26]]] },
  // Tidewell: a basin ringed by a rock rim. A dune in the middle for its heart, a causeway from the south rim, sandbars that only
  // the low tide uncovers, three shrine rocks standing above every tide
  { id: 'tide', S: SC, cx: TIDE.x, cy: TIDE.y, cz: TIDE.z, R: 44, depth: 30, seed: 91, wob: 0.04, grass: 0, pal: 'tide',
    h: (x, z) => { const r = Math.hypot(x, z); let bar = 0; for (const b of TBARS) for (let k = 1; k < b.length; k++) bar = Math.max(bar, 1 - sstep(1.2, 2.6, tseg(x, z, b[k - 1], b[k])));
      const cw = 1 - sstep(1.4, 2.6, tseg(x, z, [0, 40], [0, 11])); let rock = 0; for (const t of TSHRINES) rock = Math.max(rock, sstep(5.5, 3.4, Math.hypot(x - t.x, z - t.z)));
      return Math.max(TSEA.bed + (fbm(x * 0.08 + 7, z * 0.08 + 3) - 0.5) * 0.6 + 6.2 * sstep(13, 7, r) + 6.6 * sstep(32, 36, r), TSEA.bed + 2.4 * bar + (fbm(x * 0.3, z * 0.3) - 0.5) * 0.2, TSEA.bed + 5.2 * cw, TSEA.bed + 7.4 * rock); },
    paths: [] },
  // The Sun: a round crown of gold stone. A raised core in the middle where the Gloam holds Orrin, three flat mirror courts
  // round it, low walls of light-stone between them, the ship's landing to the south
  { id: 'shell', cx: SHELL.x, cy: SHELL.y, cz: SHELL.z, R: 46, depth: 40, seed: 137, wob: 0.05, grass: 0, pal: 'shell', h: (x, z) => (fbm(x * 0.07 + 3, z * 0.07 + 8) - 0.5) * 0.9 + 1.4 * sstep(38, 45, Math.hypot(x, z)), paths: [] },
  { id: 'sun', S: SC, cx: SUN.x, cy: SUN.y, cz: SUN.z, R: 46, depth: 34, seed: 131, wob: 0.03, grass: 0, pal: 'sun',
    h: (x, z) => { const r = Math.hypot(x, z); let court = 0; for (const c of SCOURTS) court = Math.max(court, 1 - sstep(10, 12.5, Math.hypot(x - c.x, z - c.z)));
      const base = (fbm(x * 0.06 + 13, z * 0.06 + 5) - 0.5) * 2.4 + 1.2 * sstep(30, 42, r) + 2.2 * g(x, z + 40, 5);
      return base * (1 - court) + 2.6 * sstep(15, 11, r); },
    paths: [[[0, 44], [0, 12]], [[0, -12], [0, -17]], [[10, 6], [16, 9]], [[-10, 6], [-16, 9]]] },
  // the Windward Spire's islet: a small round crag; its floors are platforms built in spire.js
  { id: 'spire', cx: SPIRE.x, cy: SPIRE.y, cz: SPIRE.z, R: 11, depth: 18, seed: 171, wob: 0.08, grass: 1, h: (x, z) => 0.5 * g(x, z, 5), paths: [] },
  // Stormcrest: a high slate isle, rough moorland, a low rise for the heart; and a small islet far to the west for the third rod
  { id: 'storm', S: SC, cx: STORM.x, cy: STORM.y, cz: STORM.z, R: 44, depth: 34, seed: 181, wob: 0.1, grass: 1, turf: 0.62, pal: 'storm',
    h: (x, z) => (fbm(x * 0.07 + 3, z * 0.07 + 17) - 0.5) * 3 + 0.9 * sstep(30, 42, Math.hypot(x, z)) + 1.4 * g(x, z, 6), paths: [] },
  // Prismhold: violet stone, low rolling ground, a rise for the heart; an islet far to the west for the second lamp
  { id: 'prism', S: SC, cx: PRISM.x, cy: PRISM.y, cz: PRISM.z, R: 44, depth: 32, seed: 191, wob: 0.08, grass: 0, pal: 'prism',
    h: (x, z) => (fbm(x * 0.06 + 9, z * 0.06 + 4) - 0.5) * 2.4 + 0.9 * sstep(30, 42, Math.hypot(x, z)) + 1.2 * g(x, z, 6), paths: [] },
  { id: 'echo', S: SC, cx: ECHO.x, cy: ECHO.y, cz: ECHO.z, R: 44, depth: 30, seed: 211, wob: 0.09, grass: 1, turf: 0.62, pal: 'echo',
    h: (x, z) => (fbm(x * 0.05 + 3, z * 0.05 + 7) - 0.5) * 2.2 + 1.1 * sstep(30, 42, Math.hypot(x, z)) + 1.2 * g(x, z, 6), paths: [] },
  { id: 'cap', S: SC, cx: CAP.x, cy: CAP.y, cz: CAP.z, R: 44, depth: 30, seed: 233, wob: 0.09, grass: 1, turf: 0.62, pal: 'cap',
    h: (x, z) => (fbm(x * 0.055 + 5, z * 0.055 + 1) - 0.5) * 2 + 0.9 * sstep(30, 42, Math.hypot(x, z)) + 1.2 * g(x, z, 6), paths: [] },
  { id: 'capW', cx: CAP.x - 90, cy: CAP.y, cz: CAP.z, R: 8, depth: 14, seed: 237, wob: 0.1, grass: 0, pal: 'cap', h: (x, z) => 0.4 * g(x, z, 4), paths: [] },
  { id: 'bub', S: SC, cx: BUB.x, cy: BUB.y, cz: BUB.z, R: 44, depth: 30, seed: 251, wob: 0.1, grass: 0, pal: 'bub',
    h: (x, z) => (fbm(x * 0.05 + 9, z * 0.05 + 3) - 0.5) * 1.6 + 0.7 * sstep(32, 42, Math.hypot(x, z)) + 1.0 * g(x, z, 6), paths: [] },
  { id: 'tee', S: SC, cx: TEE.x, cy: TEE.y, cz: TEE.z, R: 44, depth: 30, seed: 271, wob: 0.08, grass: 1, pal: 'tee',
    h: (x, z) => (fbm(x * 0.04 + 2, z * 0.04 + 7) - 0.5) * 2.2 + 0.5 * sstep(30, 42, Math.hypot(x, z)) + 1.0 * g(x, z, 6), paths: [] },
  { id: 'roll', S: SC, cx: ROLL.x, cy: ROLL.y, cz: ROLL.z, R: 44, depth: 30, seed: 283, wob: 0.06, grass: 1, pal: 'roll',
    h: (x, z) => { const d = Math.hypot(x, z); return 9 * (1 - sstep(3, 27, d)) + (fbm(x * 0.05 + 3, z * 0.05 + 9) - 0.5) * 0.25 * sstep(24, 30, d); }, paths: [] },
  { id: 'ring', S: SC, cx: RING.x, cy: RING.y, cz: RING.z, R: 44, depth: 30, seed: 293, wob: 0.07, grass: 1, pal: 'ring',
    h: (x, z) => { const d = Math.hypot(x, z); return 3.5 * (1 - sstep(8, 36, d)) + (fbm(x * 0.06 + 7, z * 0.06 + 2) - 0.5) * 2.2 * sstep(6, 14, d) * (1 - sstep(30, 40, d)); }, paths: [] },
  { id: 'ringW', cx: RING.x - 108, cy: RING.y, cz: RING.z, R: 10, depth: 14, seed: 297, wob: 0.07, grass: 1, pal: 'ring', h: () => 0, paths: [] },
  { id: 'rollW', cx: ROLL.x - 90, cy: ROLL.y, cz: ROLL.z, R: 10, depth: 14, seed: 287, wob: 0.06, grass: 1, pal: 'roll', h: () => 0, paths: [] },
  // Yearwood: a river across the wood (design z -12, a ramp down into its bed at the east end), the falls mesa east, the pond
  // north, the sunflower wall west. `wet` keeps grass and mission tokens out of the water.
  { id: 'tind', S: SC, cx: TIND.x, cy: TIND.y, cz: TIND.z, R: 44, depth: 30, seed: 317, wob: 0.07, grass: 1, noBlades: true, pal: 'tind', h: tindH, paths: [] },
  { id: 'tindN', cx: TIND.x, cy: TIND.y + 2, cz: TIND.z - 253, R: 8, depth: 14, seed: 319, wob: 0.06, grass: 1, noBlades: true, pal: 'tind', h: () => 0, paths: [] },
  { id: 'tindW', cx: TIND.x - 108, cy: TIND.y + 2, cz: TIND.z + 16, R: 9, depth: 14, seed: 323, wob: 0.06, grass: 1, noBlades: true, pal: 'tind', h: () => 0, paths: [] },
  { id: 'trun', S: SC, cx: TRUN.x, cy: TRUN.y, cz: TRUN.z, R: 44, depth: 30, seed: 361, wob: 0.06, grass: 1, pal: 'trun', h: trunH, paths: [[[-4, 15.6], [0, 13.2], [3, 11.5], [12, 6]], [[0, -31], [0, -44]], [[-6, -12], [-10, -11], [-17, -8.4], [-21, -4], [-25, 3], [-27, 8.5]], [[-17, -8.4], [-22, -7.6], [-28.5, -7], [-33, -7.2], [-44, -7]], [[-28.5, -7], [-31.5, -10.5], [-34.5, -17]], [[28, 13.2], [28.2, 15.6], [28.4, 18.2]], Array.from({ length: 13 }, (_, k) => [TR.guard.x + Math.cos(k / 12 * 6.2832) * TR.loopR, TR.guard.z + Math.sin(k / 12 * 6.2832) * TR.loopR])] },
  { id: 'trunN', cx: TRUN.x, cy: TRUN.y - 6, cz: TRUN.z - 152, R: 12, depth: 14, seed: 363, wob: 0.06, grass: 1, pal: 'trun', h: (x, z) => 0.2 * g(x, z, 5), paths: [] },
  { id: 'lode', S: SC, cx: LODE.x, cy: LODE.y, cz: LODE.z, R: 44, depth: 30, seed: 371, wob: 0.06, grass: 1, pal: 'lode', h: lodeH, paths: [] },
  { id: 'lodeN', cx: LODE.x, cy: LODE.y, cz: LODE.z - 120, R: 12, depth: 14, seed: 373, wob: 0.06, grass: 1, pal: 'lode', h: (x, z) => 0.3 * g(x, z, 5), paths: [] },
  { id: 'slip', S: SC, cx: SLIP.x, cy: SLIP.y, cz: SLIP.z, R: 44, depth: 30, seed: 383, wob: 0.05, grass: 1, pal: 'slip', h: slipH, paths: [] },
  { id: 'slipN', cx: SLIP.x, cy: SLIP.y + SD.base, cz: SLIP.z - 94, R: 10, depth: 14, seed: 389, wob: 0.05, grass: 1, pal: 'slip', h: (x, z) => 0.25 * g(x, z, 5), paths: [] },
  { id: 'slipS', cx: SLIP.x - 94, cy: SLIP.y + SD.base + 9, cz: SLIP.z, R: 6, depth: 24, seed: 397, wob: 0.04, grass: 1, pal: 'slip', h: () => 0, paths: [] }, // the sea stack
  { id: 'skiln', cx: SLIP.x + 112, cy: SLIP.y, cz: SLIP.z + 20, R: 24, depth: 18, seed: 409, wob: 0.06, grass: 1, pal: 'slip', h: (x, z) => 0.3 * g(x, z, 7), paths: [] }, // the Bottle Kiln
  { id: 'shoak', cx: SWAY.x + 112, cy: SWAY.y, cz: SWAY.z + 20, R: 24, depth: 18, seed: 439, wob: 0.06, grass: 1, pal: 'sway', h: (x, z) => 0.3 * g(x, z, 7), paths: [] }, // the Hollow Oak
  { id: 'gliss', S: SC, cx: GLISS.x, cy: GLISS.y, cz: GLISS.z, R: 50, depth: 30, seed: 471, wob: 0.05, grass: 0, pal: 'gliss', h: glissH, paths: [[[0, 40], [0, 26]]] },
  { id: 'glight', cx: GLISS.x + GL.light.x, cy: GLISS.y + GL.base, cz: GLISS.z + GL.light.z, R: GL.light.R, depth: 18, seed: 477, wob: 0.06, grass: 0, pal: 'gliss', h: () => 0, paths: [] }, // the Rimelight, Glissmere's dungeon
  { id: 'glissW', cx: GLISS.x - 200, cy: GLISS.y + GL.deck, cz: GLISS.z - 38.5, R: 10, depth: 16, seed: 473, wob: 0.05, grass: 0, pal: 'gliss', h: () => 0, paths: [] }, // the islet at the causeway's end
  { id: 'mum', S: SC, cx: MUM.x, cy: MUM.y, cz: MUM.z, R: 44, depth: 30, seed: 461, wob: 0.05, grass: 1, pal: 'mum', h: mumH, wet: mumBare,
    paths: [[[0, 38], [4, 24], [6, 16]], [[6, 16], [14, 6], [21, -4], [23.5, -6]], [[6, 16], [-2, 0], [-3, -22]], [[6, 16], [-12, 8], [-18, 4]], [[4, 24], [-8, 27], [-12, 27]], [[6, 16], [14, 24], [19, 27]], [[-12, 8], [-18, -4], [-22, -12]]] },
  { id: 'mumW', cx: MUM.x - 132, cy: MUM.y + MF.base, cz: MUM.z + 4, R: 10, depth: 16, seed: 463, wob: 0.05, grass: 1, pal: 'mum', h: (x, z) => 0.25 * g(x, z, 5), paths: [] }, // the islet past the rising stones
  { id: 'mplay', cx: MUM.x + 124, cy: MUM.y + MF.base, cz: MUM.z + 12, R: 24, depth: 18, seed: 467, wob: 0.06, grass: 1, pal: 'mum', h: (x, z) => 0.3 * g(x, z, 7), wet: (x, z) => Math.hypot(x, z) < 21, paths: [] }, // the Playhouse, Mummerfold's dungeon
  { id: 'sspin', cx: SPAN.x + 120, cy: SPAN.y + SP.base, cz: SPAN.z + 20, R: 24, depth: 18, seed: 457, wob: 0.06, grass: 1, pal: 'span', h: (x, z) => 0.3 * g(x, z, 7), paths: [] }, // the Spindle, Spanfell's dungeon
  { id: 'span', S: SC, cx: SPAN.x, cy: SPAN.y, cz: SPAN.z, R: 44, depth: 30, seed: 449, wob: 0.05, grass: 1, pal: 'span', h: spanH, paths: [] },
  { id: 'spanN', cx: SPAN.x, cy: SPAN.y + SP.base - 13, cz: SPAN.z - 150, R: 8, depth: 30, seed: 451, wob: 0.04, grass: 1, pal: 'span', h: () => 0, paths: [] }, // the sea stack under the north line
  { id: 'spanP', cx: SPAN.x - 4, cy: SPAN.y + SP.base - 12, cz: SPAN.z - 184, R: 5, depth: 36, seed: 453, wob: 0.03, grass: 0, pal: 'span', h: () => 0, paths: [] }, // the pylon rock at the north line's far end
  { id: 'spanW', cx: SPAN.x - 132, cy: SPAN.y + SP.base, cz: SPAN.z + 4, R: 10, depth: 16, seed: 457, wob: 0.05, grass: 1, pal: 'span', h: (x, z) => 0.25 * g(x, z, 5), paths: [] },
  { id: 'sway', S: SC, cx: SWAY.x, cy: SWAY.y, cz: SWAY.z, R: 44, depth: 30, seed: 419, wob: 0.05, grass: 1, pal: 'sway', h: swayH, paths: [] },
  { id: 'swayN', cx: SWAY.x, cy: SWAY.y + SW.base + 12, cz: SWAY.z - 94, R: 7, depth: 34, seed: 421, wob: 0.04, grass: 1, pal: 'sway', h: () => 0, paths: [] }, // the sea stack
  { id: 'swayW', cx: SWAY.x - 124, cy: SWAY.y + SW.base, cz: SWAY.z, R: 10, depth: 14, seed: 431, wob: 0.05, grass: 1, pal: 'sway', h: (x, z) => 0.25 * g(x, z, 5), paths: [] },
  { id: 'swayP', cx: SWAY.x - 24, cy: SWAY.y + SW.base, cz: SWAY.z + 82, R: 6, depth: 12, seed: 433, wob: 0.04, grass: 1, pal: 'sway', h: () => 0, paths: [] }, // Pim's islet
  { id: 'slipW', cx: SLIP.x - 124, cy: SLIP.y + SD.base, cz: SLIP.z, R: 10, depth: 14, seed: 401, wob: 0.05, grass: 1, pal: 'slip', h: (x, z) => 0.25 * g(x, z, 5), paths: [] },
  { id: 'lstar', cx: LODE.x + 112, cy: LODE.y, cz: LODE.z + 20, R: 24, depth: 18, seed: 379, wob: 0.06, grass: 1, pal: 'lode', h: (x, z) => 0.3 * g(x, z, 6), paths: [] }, // the Lodestar
  { id: 'tround', cx: TRUN.x + 118, cy: TRUN.y, cz: TRUN.z + 24, R: 24, depth: 18, seed: 367, wob: 0.06, grass: 1, pal: 'trun', h: (x, z) => 0.3 * g(x, z, 6), paths: [] },
  { id: 'trunW', cx: TRUN.x - 142, cy: TRUN.y - 4, cz: TRUN.z - 10, R: 12, depth: 14, seed: 365, wob: 0.06, grass: 1, pal: 'trun', h: (x, z) => 0.2 * g(x, z, 5), paths: [] },
  { id: 'wool', S: SC, cx: WOOL.x, cy: WOOL.y, cz: WOOL.z, R: 44, depth: 30, seed: 351, wob: 0.06, grass: 1, pal: 'wool', h: woolH, paths: [] },
  { id: 'woolW', cx: WOOL.x - 150, cy: WOOL.y + 1.5, cz: WOOL.z + 8, R: 12, depth: 14, seed: 353, wob: 0.06, grass: 1, pal: 'wool', h: (x, z) => 0.2 * g(x, z, 5), paths: [] },
  { id: 'weir', S: SC, cx: WEIR.x, cy: WEIR.y, cz: WEIR.z, R: 44, depth: 30, seed: 337, wob: 0.06, grass: 1, pal: 'weir', h: weirH, paths: Object.values(WF.ch) },
  { id: 'weirN', cx: WEIR.x + 10, cy: WEIR.y + 2, cz: WEIR.z - 104, R: 7, depth: 16, seed: 339, wob: 0.05, grass: 1, pal: 'weir', h: () => 0, paths: [] },
  { id: 'weirW', cx: WEIR.x - 128, cy: WEIR.y + 1, cz: WEIR.z - 6, R: 11, depth: 14, seed: 341, wob: 0.06, grass: 1, pal: 'weir', h: (x, z) => 0.3 * g(x, z, 5), paths: [] },
  { id: 'wbarn', cx: WOOL.x + 116, cy: WOOL.y, cz: WOOL.z - 6, R: 24, depth: 18, seed: 357, wob: 0.06, grass: 1, pal: 'wool', h: (x, z) => 0.3 * g(x, z, 6), paths: [] },
  { id: 'wstair', cx: WEIR.x + 116, cy: WEIR.y, cz: WEIR.z - 6, R: 24, depth: 18, seed: 343, wob: 0.06, grass: 1, pal: 'weir', h: (x, z) => 0.3 * g(x, z, 6), paths: [] },
  { id: 'tgran', cx: TIND.x + 114, cy: TIND.y, cz: TIND.z - 6, R: 26, depth: 18, seed: 331, wob: 0.06, grass: 1, noBlades: true, pal: 'tind', h: (x, z) => 0.3 * g(x, z, 6), paths: [] },
  { id: 'year', S: SC, cx: YEAR.x, cy: YEAR.y, cz: YEAR.z, R: 44, depth: 30, seed: 307, wob: 0.07, grass: 1, pal: 'year', h: yearH, wet: yearWet, paths: [] },
  { id: 'yearW', cx: YEAR.x - 180, cy: YEAR.y + 5, cz: YEAR.z, R: 10, depth: 14, seed: 311, wob: 0.07, grass: 1, pal: 'year', h: () => 0, paths: [] },
  { id: 'yalm', cx: YEAR.x + 122, cy: YEAR.y, cz: YEAR.z + 14, R: 26, depth: 18, seed: 313, wob: 0.06, grass: 1, pal: 'year', h: (x, z) => 0.25 * g(x, z, 5), paths: [] },
  { id: 'rgyre', cx: RING.x + 112, cy: RING.y, cz: RING.z + 12, R: 22, depth: 18, seed: 301, wob: 0.06, grass: 1, pal: 'ring', h: (x, z) => 0.25 * g(x, z, 5), paths: [] },
  { id: 'rmill', cx: ROLL.x + 106, cy: ROLL.y, cz: ROLL.z - 26, R: 22, depth: 18, seed: 289, wob: 0.06, grass: 1, pal: 'roll', h: (x, z) => 0.25 * g(x, z, 5), paths: [] },
  { id: 'tscale', cx: TEE.x + 96, cy: TEE.y, cz: TEE.z + 8, R: 13, depth: 16, seed: 281, wob: 0.08, grass: 0, pal: 'tee', h: (x, z) => 0.25 * g(x, z, 5), paths: [] },
  { id: 'teeW', cx: TEE.x - 104, cy: TEE.y + 6, cz: TEE.z, R: 10, depth: 14, seed: 277, wob: 0.08, grass: 1, pal: 'tee', h: (x, z) => 0.3 * g(x, z, 4), paths: [] },
  { id: 'bubW', cx: BUB.x - 98, cy: BUB.y + 12, cz: BUB.z, R: 9, depth: 14, seed: 257, wob: 0.1, grass: 0, pal: 'bub', h: (x, z) => 0.4 * g(x, z, 4), paths: [] },
  { id: 'bbell', cx: BUB.x + 96, cy: BUB.y, cz: BUB.z - 8, R: 13, depth: 16, seed: 263, wob: 0.08, grass: 0, pal: 'bub', h: (x, z) => 0.25 * g(x, z, 5), paths: [] },
  { id: 'cspore', cx: CAP.x + 96, cy: CAP.y, cz: CAP.z + 8, R: 13, depth: 16, seed: 241, wob: 0.08, grass: 0, pal: 'cap', h: (x, z) => 0.25 * g(x, z, 5), paths: [] },
  { id: 'pkal', cx: PRISM.x + 100, cy: PRISM.y, cz: PRISM.z + 10, R: 13, depth: 16, seed: 97, wob: 0.08, grass: 0, pal: 'prism', h: (x, z) => 0.25 * g(x, z, 5), paths: [] },
  { id: 'prismW', cx: PRISM.x - 126, cy: PRISM.y + 3, cz: PRISM.z + 2, R: 8, depth: 14, seed: 193, wob: 0.1, grass: 0, pal: 'prism', h: (x, z) => 0.5 * g(x, z, 4), paths: [] },
  { id: 'stormW', cx: STORM.x - 118, cy: STORM.y + 8, cz: STORM.z + 6, R: 8, depth: 14, seed: 183, wob: 0.1, grass: 0, pal: 'storm', h: (x, z) => 0.6 * g(x, z, 4), paths: [] },
  // Dunereach: long dune ridges, flat sinks where the quicksand lies, a low rise for the heart
  { id: 'dune', S: SC, cx: DUNE.x, cy: DUNE.y, cz: DUNE.z, R: 44, depth: 28, seed: 161, wob: 0.06, grass: 0, pal: 'dune',
    h: (x, z) => { let flat = 0; for (const q of DPITS) flat = Math.max(flat, 1 - sstep(q.r, q.r + 3, Math.hypot(x - q.x, z - q.z)));
      const ridge = Math.sin(x * 0.16 + Math.sin(z * 0.09) * 1.6) * 0.9 + (fbm(x * 0.05 + 9, z * 0.05 + 30) - 0.5) * 2;
      return (ridge + 0.6 * sstep(32, 42, Math.hypot(x, z))) * (1 - flat) - 0.3 * flat + 1.2 * g(x, z, 5); },
    paths: [] },
  // Bloomreach: rolling jungle round a low hill for the heart; flat ground round the foot of each mesa
  { id: 'bloom', S: SC, cx: BLOOM.x, cy: BLOOM.y, cz: BLOOM.z, R: 44, depth: 30, seed: 141, wob: 0.07, grass: 1, pal: 'bloom',
    h: (x, z) => { let flat = 0; for (const m of BMESAS) flat = Math.max(flat, 1 - sstep(7, 11, Math.hypot(x - m.x, z - m.z)));
      return ((fbm(x * 0.07 + 3, z * 0.07 + 41) - 0.5) * 3.2 + 1.4 * sstep(30, 40, Math.hypot(x, z))) * (1 - flat) + 1.6 * g(x, z, 5); },
    paths: [[[0, 42], [0, 6]], [[0, -6], [0, -18]], [[-5, 2], [-17, 4]], [[5, 2], [17, 4]]] },
  // Hollowmoon: a round grey central isle with a rim of low craters; three small islets far out, joined only by ghost bridges
  { id: 'moon', S: SC, cx: MOON.x, cy: MOON.y, cz: MOON.z, R: 26, depth: 26, seed: 151, wob: 0.05, grass: 0, pal: 'moon',
    h: (x, z) => (fbm(x * 0.09 + 17, z * 0.09 + 2) - 0.5) * 1.6 + 1.2 * g(x, z, 4) - 0.8 * g(x - 10, z + 8, 3) - 0.8 * g(x + 12, z - 6, 2.6), paths: [[[0, 24], [0, 5]]] },
  ...MOON_ISLETS.map((m, k) => ({ id: m.id, cx: MOON.x + m.dx * 98, cy: MOON.y + 2 + k * 1.5, cz: MOON.z + m.dz * 98, R: 9, depth: 14, seed: 152 + k, wob: 0.12, grass: 0, pal: 'moon', h: (x, z) => 0.6 * g(x, z, 4), paths: [] })),
  // the Clocktower's islet, east of Clockroot across open air (tower.js builds the rest)
  { id: 'ctower', cx: CLOCK.x + 118, cy: CLOCK.y + 4, cz: CLOCK.z + 12, R: 11, depth: 16, seed: 84, wob: 0.08, grass: 0, pal: 'clock', h: (x, z) => 0.3 * g(x, z, 5), paths: [] },
  { id: 'clockisle', cx: CLOCK.x, cy: CLOCK.y, cz: CLOCK.z + CPIVOT.z * SC - CPIVOT.arm - 7.6, R: 8, depth: 12, seed: 82, wob: 0.1, grass: 0, pal: 'clock', h: (x, z) => 0.3 * g(x, z, 4), paths: [] },
  // Spoutfield: rough basalt where lava fountains leap; three tall forge mesas stand in their pools
  // the Ember Forge's islet, south-east of the Cinderglass hub (forge.js builds the rest)
  // the Frost Vault's islet, north-west of Rimehollow (vault.js builds the rest)
  // the Sunken Grotto's islet, east of Tidewell (grotto.js builds the rest)
  // the Thornkeep's islet, south of Bloomreach (thornkeep.js builds the rest)
  // the Glass Pyramid's islet, west of Dunereach (pyramid.js builds the rest)
  // the Thunder Tower's islet, south of Stormcrest (stormtower.js builds the rest)
  { id: 'stower', cx: STORM.x + 8, cy: STORM.y, cz: STORM.z + 98, R: 13, depth: 16, seed: 89, wob: 0.08, grass: 0, pal: 'storm', h: (x, z) => 0.25 * g(x, z, 5), paths: [] },
  { id: 'dpyr', cx: DUNE.x - 98, cy: DUNE.y + 2, cz: DUNE.z + 12, R: 14, depth: 16, seed: 87, wob: 0.06, grass: 0, pal: 'dune', h: (x, z) => 0.25 * g(x, z, 5), paths: [] },
  { id: 'bkeep', cx: BLOOM.x + 10, cy: BLOOM.y + 2, cz: BLOOM.z + 96, R: 12, depth: 16, seed: 81, wob: 0.08, grass: 0, pal: 'bloom', h: (x, z) => 0.3 * g(x, z, 5), paths: [] },
  { id: 'tgrotto', cx: TIDE.x + 96, cy: TIDE.y + 2, cz: TIDE.z + 30, R: 12, depth: 16, seed: 77, wob: 0.08, grass: 0, pal: 'tide', h: (x, z) => 0.3 * g(x, z, 5), paths: [] },
  { id: 'rvault', cx: RIME.x - 74, cy: RIME.y, cz: RIME.z - 74, R: 12, depth: 16, seed: 72, wob: 0.08, grass: 0, pal: 'rime', h: (x, z) => 0.3 * g(x, z, 5), paths: [] },
  { id: 'cforge', cx: CINDER.x + 66, cy: CINDER.y + 2, cz: CINDER.z + 66, R: 12, depth: 16, seed: 65, wob: 0.08, grass: 0, pal: 'cinder', h: (x, z) => 0.3 * g(x, z, 5), paths: [] },
  { id: 'cspout', S: SC, cx: CSPOUT.x, cy: CSPOUT.y, cz: CSPOUT.z, R: 38, depth: 30, seed: 62, wob: 0.1, grass: 0, pal: 'cinder',
    h: (x, z) => (fbm(x * 0.07 + 21, z * 0.07 + 2) - 0.5) * 2.2 + 1.6 * sstep(9, 4, Math.hypot(x + 4, z)) + 5 * g(x + 30, z - 18, 6) + 3 * g(x - 4, z + 32, 7),
    paths: [[[38, 0], [26, 2], [12, 0], [-4, 0]], [[12, 0], [8, -12]], [[-4, 0], [-14, 8]], [[12, 0], [14, 12]]] },
  // Pumice Drift: a ring of shore round a lake of lava; rafts of pumice drift on it
  { id: 'craft', S: SC, cx: CRAFT.x, cy: CRAFT.y, cz: CRAFT.z, R: 42, depth: 30, seed: 63, wob: 0.09, grass: 0, pal: 'cinder', lakeR: 22,
    h: (x, z) => { const d = Math.hypot(x, z); return (fbm(x * 0.06 + 31, z * 0.06 + 7) - 0.5) * 2 * sstep(19, 25, d) - 4.5 * sstep(24, 20, d) + 3 * g(x - 26, z + 24, 7) + 2.5 * g(x + 4, z - 33, 6); },
    paths: [[[-42, 0], [-32, 2], [-26, 0]], [[-26, 0], [-20, -16], [-6, -27], [0, -30]], [[-26, 0], [-22, 14], [-10, 26]]] },
  // Cinder Hollow: a basin under ridges where fire creatures nest
  { id: 'chollow', S: SC, cx: CHOLLOW.x, cy: CHOLLOW.y, cz: CHOLLOW.z, R: 38, depth: 30, seed: 64, wob: 0.1, grass: 0, pal: 'cinder',
    h: (x, z) => { const d = Math.hypot(x, z); return (fbm(x * 0.07 + 41, z * 0.07 + 9) - 0.5) * 2.4 + 5 * sstep(20, 32, d) * (0.6 + 0.4 * Math.sin(Math.atan2(z, x) * 3)) + 1.4 * sstep(7, 3, d); },
    paths: [[[0, 38], [2, 26], [0, 12], [0, 4]], [[0, 12], [-16, 6], [-22, -8]], [[0, 12], [16, 4], [22, -10]], [[0, 4], [0, -22]]] },
  { id: 'down', cx: DOWN.x, cy: DOWN.y, cz: DOWN.z, R: DOWN.R, depth: 46, seed: 63, wob: 0.02, grass: 1, sparse: 0.34, fine: 0.62, h: downH, paths: [[[156, 0], [140, 1], [124, 0], [106, -3]], [[124, 0], [128, -14]], [[124, 0], [120, 13]]] },
  { id: 'holl', cx: HOLL.x, cy: HOLL.y, cz: HOLL.z, R: HOLL.R, depth: 40, seed: 71, wob: 0.05, grass: 1, sparse: 0.42, fine: 0.8, h: hollH, paths: [[[0, -108], [1, -94], [0, -80], [-2, -64], [2, -48]], [[-20, -80], [0, -80], [20, -79]]] },
  { id: 'fair', cx: FAIR.x, cy: FAIR.y, cz: FAIR.z, R: FAIR.R, turf: 0.5, depth: 36, seed: 83, wob: 0.05, grass: 1, sparse: 0.5, fine: 0.9, h: fairH, paths: [[[-46, 76], [-30, 48], [-10, 18], [0, 0]], [[0, 0], [34, -6], [52, -20]], [[0, 0], [-34, -10], [-50, -24]], [[0, 0], [4, -36]]] },
  { id: 'reed', cx: REED.x, cy: REED.y, cz: REED.z, R: REED.R, depth: 40, seed: 57, wob: 0.02, grass: 1, sparse: 0.32, fine: 0.62, h: reedH, paths: [[[-136, 0], [-122, 1], [-108, 0], [-94, 0]], [[-114, 0], [-116, -14]], [[-114, 0], [-112, 14]]] },
  { id: 'wick', cx: WICK.x, cy: WICK.y, cz: WICK.z, R: WICK.R, depth: 44, seed: 91, wob: 0.07, grass: 1, sparse: 0.45, h: wickH,
    paths: [[[0, 84], [2, 60], [-2, 34], [0, 14], [0, -4]], [[0, -4], [-18, -16], [-34, -30], [-50, -42]], [[0, -4], [20, -14], [34, -22], [40, -30]], [[0, -4], [16, 9], [30, 18], [42, 22]], [...WICK.track, WICK.track[0]]] },
  { id: 'ledge', cx: MIST.x + 14.6 * SC + 12.4, cy: MIST.y + 12.6, cz: MIST.z - 24.6 * SC - 0.4, R: 6.5, depth: 7, seed: 8, wob: 0.1, grass: 1, h: (x, z) => 0.5 * g(x, z, 3), paths: [] },
];
// ----- wind roads: chains of small islets, each with an updraft vent, linking two isles beside the ferry's way -----
// Every vent lifts you high enough to glide to the next islet; the end islets sit low enough to glide to from the isle's edge.
export const ROADS = [];
for (const [from, to, side] of [['main', 'mist', 1], ['home', 'gale', -1], ['home', 'dusk', 1], ['mist', 'hush', 1], ['cinder', 'cspout', 1], ['cinder', 'craft', -1], ['cinder', 'chollow', 1], ['main', 'wick', 1], ['mist', 'reed', 1], ['gale', 'down', 1], ['dusk', 'holl', 1], ['hush', 'fair', -1]]) {
  const A = ISLANDS.find((i) => i.id === from), D = ISLANDS.find((i) => i.id === to), dx = D.cx - A.cx, dz = D.cz - A.cz, L0 = Math.hypot(dx, dz), ux = dx / L0, uz = dz / L0, vx = -uz * side, vz = ux * side;
  const a = A.R * (A.S || 1) + 2, L = L0 - D.R * (D.S || 1) - 2 - a, n = Math.max(2, Math.ceil((L - 44) / 38) + 1), road = { from, to, islets: [] };
  for (let k = 0; k < n; k++) {
    const t = a + 22 + (L - 44) * k / (n - 1), off = 12 + (k % 2) * 7, y = A.cy - 7 + (D.cy - A.cy) * k / (n - 1) + (k > 0 && k < n - 1 ? 2 : 0);
    const isl = { id: `road-${to}-${k}`, cx: A.cx + ux * t + vx * off, cy: y, cz: A.cz + uz * t + vz * off, R: 5.2, depth: 6, seed: 40 + ROADS.length * 10 + k, wob: 0.12, grass: 1, h: (x, z) => 0.35 * g(x, z, 3), paths: [], road: to, ...(from === 'cinder' ? { grass: 0, pal: 'cinder' } : {}) };
    ISLANDS.push(isl); road.islets.push(isl);
  }
  ROADS.push(road);
}
// Green land on the horizon that belongs to no level. Loft can carry you there, so it is as solid as the rest.
export const SCENERY = [
  { id: 'far1', cx: -190, cy: 20, cz: -780, R: 110, depth: 70, seed: 11, fine: 0.6, wob: 0.1, grass: 1, paths: [], h: (x, z) => 34 * g(x + 20, z, 30) + 22 * g(x - 40, z + 20, 22) + (fbm(x * 0.03, z * 0.03) - 0.5) * 8 },
  { id: 'far2', cx: 390, cy: -8, cz: -330, R: 60, depth: 44, seed: 12, fine: 1, wob: 0.11, grass: 1, paths: [], h: (x, z) => 26 * g(x, z, 18) + (fbm(x * 0.04, z * 0.04) - 0.5) * 6 },
  { id: 'far3', cx: -300, cy: 40, cz: -140, R: 44, depth: 36, seed: 13, fine: 1, wob: 0.12, grass: 1, paths: [], h: (x, z) => 15 * g(x + 8, z, 12) + (fbm(x * 0.05, z * 0.05) - 0.5) * 5 },
  { id: 'far4', cx: 175, cy: 60, cz: 300, R: 36, depth: 30, seed: 14, fine: 1, wob: 0.12, grass: 1, paths: [], h: (x, z) => 10 * g(x, z, 10) },
];
const byId = Object.fromEntries(ISLANDS.map((i) => [i.id, i]));
// Which checkpoint region each island belongs to.
const REGION = { down: 'down', holl: 'holl', fair: 'fair', reed: 'reed', wick: 'wick', gliss: 'gliss', glissW: 'gliss', glight: 'gliss', mum: 'mum', mumW: 'mum', mplay: 'mum', sspin: 'span', span: 'span', spanN: 'span', spanP: 'span', spanW: 'span', shoak: 'sway', sway: 'sway', swayN: 'sway', swayW: 'sway', swayP: 'sway', skiln: 'slip', slip: 'slip', slipN: 'slip', slipS: 'slip', slipW: 'slip', lode: 'lode', lodeN: 'lode', lstar: 'lode', tround: 'trun', trun: 'trun', trunN: 'trun', trunW: 'trun', wool: 'wool', woolW: 'wool', wbarn: 'wool', weir: 'weir', weirN: 'weir', weirW: 'weir', wstair: 'weir', tind: 'tind', tindN: 'tind', tindW: 'tind', tgran: 'tind', year: 'year', yearW: 'year', yalm: 'year', ring: 'ring', ringW: 'ring', rgyre: 'ring', roll: 'roll', rollW: 'roll', rmill: 'roll', tee: 'tee', teeW: 'tee', tscale: 'tee', bbell: 'bub', bub: 'bub', bubW: 'bub', cspore: 'cap', cap: 'cap', capW: 'cap', echo: 'echo', pkal: 'prism', prism: 'prism', prismW: 'prism', stower: 'storm', dpyr: 'dune', bkeep: 'bloom', tgrotto: 'tide', rvault: 'rime', cforge: 'cinder', ctower: 'clock', storm: 'storm', stormW: 'storm', spire: 'spire', dune: 'dune', moon: 'moon', moonN: 'moon', moonW: 'moon', moonE: 'moon', bloom: 'bloom', sun: 'sun', shell: 'shell', keep: 'home', tide: 'tide', clock: 'clock', clockisle: 'clock', rime: 'rime', cinder: 'cinder', cspout: 'cspout', craft: 'craft', chollow: 'chollow', home: 'home', main: 'main', perch: 'main', step1: 'main', step2: 'main', crown: 'main', mist: 'mist', ledge: 'mist', hush: 'hush', h1: 'hush', h2: 'hush', h3: 'hush', h4: 'hush', arena: 'arena', gale: 'gale', gc1: 'gale', gc2: 'gale', gc3: 'gale', dusk: 'dusk' };
for (const r of ROADS) for (const i of r.islets) REGION[i.id] = 'road-' + r.to; // a road islet belongs to its road, not to either isle
// ----- levels: each isle is its own level; only the current one is drawn -----
// The level an island belongs to (a road is its own level), and which levels a level can see.
export const LEVEL_OF = (id) => { const r = REGION[id]; return r === 'arena' ? 'hush' : r; };
export const LEVELS = ['home', 'wick', 'reed', 'down', 'holl', 'fair', 'main', 'mist', 'gale', 'dusk', 'hush', 'cinder', 'cspout', 'craft', 'chollow', 'rime', 'clock', 'tide', 'bloom', 'moon', 'dune', 'storm', 'prism', 'echo', 'cap', 'bub', 'tee', 'roll', 'ring', 'year', 'tind', 'weir', 'wool', 'trun', 'lode', 'slip', 'sway', 'span', 'mum', 'gliss', 'spire', 'sun', 'shell', ...ROADS.map((r) => 'road-' + r.to)];
export function levelSees(level) { // a level shows itself, and the roads that leave it; a road shows both of its isles
  const r = ROADS.find((x) => 'road-' + x.to === level); if (r) return new Set([level, r.from, r.to]);
  return new Set([level, ...ROADS.filter((x) => x.from === level || x.to === level).map((x) => 'road-' + x.to)]);
}
// The level of the nearest island to a point, or null out in open sky.
export function levelAt(x, z, margin = 25) {
  let best = 1e9, id = null;
  for (const isl of ISLANDS) { const d = Math.hypot(x - isl.cx, z - isl.cz) - isl.R * (isl.S || 1); if (d < best) { best = d; id = isl.id; } }
  return best < margin ? LEVEL_OF(id) : null;
}
// The region of the island surface directly under a point (null over open sky). Uses the same rules as groundAt.
export function regionAt(x, z, yRef = 1e9) {
  let best = -Infinity, id = null;
  for (const isl of ISLANDS) {
    const S = isl.S || 1, lx = (x - isl.cx) / S, lz = (z - isl.cz) / S, r2 = lx * lx + lz * lz;
    if (r2 > isl.R * isl.R * 1.5 || Math.sqrt(r2) > edgeR(isl, Math.atan2(lz, lx))) continue;
    const y = isl.cy + localH(isl, lx, lz); if (y <= yRef + 0.7 + (isl.R < 10 ? 1.2 : 4) && y > best) { best = y; id = isl.id; }
  }
  return id && REGION[id];
}

// The topmost island surface at (x, z) and which island it is, or null over open sky (the map reads this).
export function surfaceAt(x, z) {
  let best = -Infinity, id = null;
  for (const isl of ISLANDS) {
    if (!REGION[isl.id]) continue;
    const S = isl.S || 1, lx = (x - isl.cx) / S, lz = (z - isl.cz) / S, r2 = lx * lx + lz * lz;
    if (r2 > isl.R * isl.R * 1.5 || Math.sqrt(r2) > edgeR(isl, Math.atan2(lz, lx))) continue;
    const y = isl.cy + localH(isl, lx, lz); if (y > best) { best = y; id = isl.id; }
  }
  return id && { y: best, id, region: REGION[id] };
}

export function edgeR(isl, ang) { const s = isl.seed * 1.7; return isl.R * (1 + isl.wob * Math.sin(3 * ang + s) + isl.wob * 0.6 * Math.sin(5 * ang + s * 2.3) + isl.wob * 0.4 * Math.sin(9 * ang + s * 4.1)); }
export function localH(isl, lx, lz) {
  const r = Math.hypot(lx, lz), R = edgeR(isl, Math.atan2(lz, lx));
  return isl.h(lx, lz) - 1.1 * sstep(0.86, 1.0, r / R); // edges round off slightly
}

// Highest walkable ground at (x,z) that is not above yRef (plus a small step). Returns -Infinity over open sky.
// The islands that could be under a point are looked up in a coarse grid, because this is asked hundreds of times a frame.
const CELL = 64, NONE = []; let near = null;
function nearIsles(x, z) {
  if (!near || near.n !== ISLANDS.length) { near = new Map(); near.n = ISLANDS.length; for (const isl of [...ISLANDS, ...SCENERY]) { const r = isl.R * (isl.S || 1) * 1.23, f = (v) => Math.floor(v / CELL);
    for (let i = f(isl.cx - r); i <= f(isl.cx + r); i++) for (let j = f(isl.cz - r); j <= f(isl.cz + r); j++) { const k = i * 100003 + j; if (near.has(k)) near.get(k).push(isl); else near.set(k, [isl]); } } }
  return near.get(Math.floor(x / CELL) * 100003 + Math.floor(z / CELL)) || NONE;
}
export function groundAt(x, z, yRef = 1e9) {
  let best = -Infinity;
  for (const isl of nearIsles(x, z)) {
    const S = isl.S || 1, lx = (x - isl.cx) / S, lz = (z - isl.cz) / S, r2 = lx * lx + lz * lz;
    if (r2 > isl.R * isl.R * 1.5) continue;
    if (Math.sqrt(r2) > edgeR(isl, Math.atan2(lz, lx))) continue;
    let y = isl.cy + localH(isl, lx, lz);
    for (const w of WATERS) if (w.island === isl.id) { const wy = isl.cy + w.level - 0.75; if (y < wy) y = wy; } // wade, don't sink
    // Islands are solid: if you end up a little way inside one (fast dash uphill, low frame rate), you are put back on top
    // rather than falling through. Islets floating well overhead are ignored.
    // Small floating islets get only a thin band, so you cannot pop up through one from underneath.
    if (y <= yRef + 0.7 + (isl.R < 10 ? 1.2 : 4) && y > best) best = y;
  }
  return best;
}
// How deep a lake is at a point (0 on dry land); `full`: as deep as it will be once it has filled.
export function lakeAt(x, z, full = false) {
  for (const w of WATERS) {
    const m = byId[w.island], S = m.S || 1, lx = (x - m.cx) / S, lz = (z - m.cz) / S, dx = lx - w.lx, dz = lz - w.lz; if (dx * dx + dz * dz >= w.r * w.r) continue;
    const y = m.cy + (full ? w.full ?? w.level : w.level), depth = y - m.cy - localH(m, lx, lz); if (depth > 0) return { y, depth, x: m.cx + w.lx * S, z: m.cz + w.lz * S };
  }
  return null;
}
export function inWater(x, z, y) {
  for (const w of WATERS) {
    const m = byId[w.island], S = m.S || 1, lx = (x - m.cx) / S - w.lx, lz = (z - m.cz) / S - w.lz;
    if (lx * lx + lz * lz < w.r * w.r && y < m.cy + w.level + 0.1 && m.cy + localH(m, (x - m.cx) / S, (z - m.cz) / S) < m.cy + w.level) return true;
  }
  return false;
}
// World position on the ground of an island from local coords.
export function P(id, lx, lz, up = 0) { const i = byId[id], S = i.S || 1; return new THREE.Vector3(i.cx + lx * S, i.cy + localH(i, lx, lz) + up, i.cz + lz * S); }
// On the ground at a world offset (wx, wz) from an island's centre, unscaled.
export function PW(id, wx, wz, up = 0) { const S = byId[id].S || 1; return P(id, wx / S, wz / S, up); }
// On the ground at a scaled design anchor plus an unscaled world offset: keeps tight groups tight on a scaled isle.
export function PA(id, ax, az, dx, dz, up = 0) { const S = byId[id].S || 1; return P(id, ax + dx / S, az + dz / S, up); }
export function islandScale(id) { return byId[id].S || 1; }
export function distToEdge(x, z) { // how far inside the nearest island edge (negative = outside all)
  let best = -1e9;
  for (const isl of ISLANDS) { const S = isl.S || 1, lx = (x - isl.cx) / S, lz = (z - isl.cz) / S; const d = (edgeR(isl, Math.atan2(lz, lx)) - Math.hypot(lx, lz)) * S; if (d > best) best = d; }
  return best;
}

// Straight lines the ferry stone flies (home to each isle) and the bridge, so decoration stays out of the way.
const LANES = [[MIST, { x: 0, z: 0 }], [HUSH, { x: 0, z: 0 }], [GALE, { x: 0, z: 0 }], [DUSK, { x: 0, z: 0 }], [MAIN, { x: 0, z: 0 }]];
function segDist(x, z, p, q) { const dx = q.x - p.x, dz = q.z - p.z, t = Math.max(0, Math.min(1, ((x - p.x) * dx + (z - p.z) * dz) / (dx * dx + dz * dz))); return Math.hypot(x - p.x - dx * t, z - p.z - dz * t); }
// Static round obstacles: {x, z, r, top}
export const colliders = [];
// Walkable extra surfaces. type 'ramp': a plank walkway from a to b.
export const ramps = [];
export function rampAt(x, z, yRef) {
  let best = -Infinity;
  for (const r of ramps) {
    const dx = r.b.x - r.a.x, dz = r.b.z - r.a.z, len2 = dx * dx + dz * dz;
    const t = ((x - r.a.x) * dx + (z - r.a.z) * dz) / len2;
    if (t < -0.02 || t > 1.02) continue;
    const px = r.a.x + dx * t, pz = r.a.z + dz * t;
    if (Math.hypot(x - px, z - pz) > r.w) continue;
    const y = r.a.y + (r.b.y - r.a.y) * Math.min(1, Math.max(0, t));
    if (y <= yRef + 0.7 && y > best) best = y;
  }
  return best;
}

// ---------- colours ----------
const C = (h) => new THREE.Color(h);
const PAL = { shellDark: new THREE.Color(0x2a2428), shellBrown: new THREE.Color(0x4a3630), shellEdge: new THREE.Color(0x6a4a38), wheat: new THREE.Color(0xe8b23c), autumnGrass: new THREE.Color(0xc09a35), glissSnow: C(0xdfe6ee), glissShade: C(0xaebccc), glissIce: C(0x78acd0), glissRock: C(0x6a7484), glissDark: C(0x3e4656), mumGrass: C(0x7ea060), mumClover: C(0xa0b46a), mumFlag: C(0x9a8c78), mumDark: C(0x48402e), spanTurf: C(0x8a9a6a), spanHeather: C(0x8a6a7a), spanStone: C(0x8a8478), spanDark: C(0x46423c), swayMoss: C(0x5a8444), swayLoam: C(0x4e4030), swayLeaf: C(0x8a6e3e), swayDark: C(0x2e3626), slipClay: C(0xb09a7e), slipOchre: C(0xc4945a), slipGrey: C(0x8a8a86), slipDark: C(0x4a3e36), slipGrass: C(0x9aa66a), lodeHeath: C(0x7e8c74), lodeSlate: C(0x6c7282), lodeRust: C(0x8a5e4c), lodeDark: C(0x3a3e4a), trunGrass: C(0xa8b064), trunGravel: C(0xb0a08a), trunRust: C(0x9a6a48), trunDark: C(0x4a4440), woolGrass: C(0x86bc62), woolHeath: C(0xa48ab0), woolStone: C(0xa8a296), woolDark: C(0x5a5a50), weirGrass: C(0x6aa858), weirMoss: C(0x4a8a5a), weirStone: C(0x8a9088), weirDark: C(0x4a5450), tindGrass: C(0xa8904a), tindRust: C(0x8a6a3a), tindRock: C(0x7a6a5a), tindDark: C(0x3e322a), yearGrass: C(0x6a9a58), yearMoss: C(0xa8a868), yearStone: C(0x9a9080), yearDark: C(0x5a5048), ringGrass: C(0x6a8a6e), ringMoss: C(0x9aa86a), ringStone: C(0x8a8aa0), ringDark: C(0x484a5a), rollGrass: C(0x7a8a58), rollHeath: C(0x8a6a86), rollRock: C(0x8e887a), rollDark: C(0x4e4c44), teeGrass: C(0x8aa048), teeGold: C(0xd8b860), teeClay: C(0xb8784e), teeDark: C(0x5a6a34), bubSand: C(0xd8ccb0), bubCoral: C(0xe08a8a), bubTeal: C(0x4a9aa0), capMoss: C(0x4a6a4e), capDark: C(0x2e3e36), capLilac: C(0x8a6a9a), sage: C(0x7a9a86), sageD: C(0x4e6a5a), mistStone: C(0xb8c4c0), amethyst: C(0x7a6a9a), amethystD: C(0x4e4270), prismTeal: C(0x5aa8a8), slate: C(0x6a7484), slateDark: C(0x4a5262), stormMoss: C(0x4a7a5a), sand: C(0xd8b47a), sandDark: C(0xb08a58), moonDust: C(0x7e8292), moonDark: C(0x4a4e62), moonPale: C(0xa8acbc), jungle: C(0x3f9a3a), jungleB: C(0x2c7a40), earth: C(0x9a6a3a), sunStone: C(0xb8844a), sunVein: C(0x9a5a2a), sunPath: C(0xdcb880), grassA: C(0x5fae3c), grassB: C(0x8fce4a), grassC: C(0x3f9550), path: C(0xd9b97c), sand: C(0xe6d6a0), rock: C(0x8d7f78), rockDark: C(0x5b5160), rockWarm: C(0xb08a6a), flower: C(0xf2c94c), mud: C(0xa8977a), reed: C(0x4f9a6a), basalt: C(0x4a4250), basaltDark: C(0x2e2834), glass: C(0x6a5a90), ash: C(0x9a8a80), snow: C(0xeef3fa), snowShade: C(0xc4d2e6), iceRock: C(0x66738c), frostPath: C(0xaebfd6), lakeIce: C(0x8fb2d0), wetSand: C(0xa89870), seabed: C(0x4f7a78), shoreRock: C(0x7a7a82), weed: C(0x3f7a52), moss: C(0x6f8f3a), mossDark: C(0x4c6a2c), bark: C(0x6a4a30), brass: C(0xc89a48) };
export function distToPaths(isl, lx, lz) {
  let best = 1e9;
  for (const p of isl.paths) for (let i = 0; i < p.length - 1; i++) {
    const ax = p[i][0], az = p[i][1], bx = p[i + 1][0], bz = p[i + 1][1], dx = bx - ax, dz = bz - az;
    const t = Math.min(1, Math.max(0, ((lx - ax) * dx + (lz - az) * dz) / (dx * dx + dz * dz)));
    const d = Math.hypot(lx - ax - dx * t, lz - az - dz * t); if (d < best) best = d;
  }
  return best;
}
const tmpC = new THREE.Color();
// Returns colour and how much grass can grow here (0..1).
export function surface(isl, lx, lz) {
  const n = fbm(lx * 0.11 + isl.seed * 9, lz * 0.11), n2 = fbm(lx * 0.5, lz * 0.5 + isl.seed);
  tmpC.copy(PAL.grassA).lerp(PAL.grassB, sstep(0.35, 0.7, n)).lerp(PAL.grassC, sstep(0.55, 0.8, n2) * 0.5);
  let grow = isl.grass;
  const e = 0.6, sx = isl.h(lx + e, lz) - isl.h(lx - e, lz), sz = isl.h(lx, lz + e) - isl.h(lx, lz - e);
  const slope = Math.hypot(sx, sz) / (2 * e);
  const rocky = sstep(0.62, 0.9, slope + (n2 - 0.5) * 0.3);
  tmpC.lerp(PAL.rock, rocky); grow *= 1 - rocky;
  const pd = distToPaths(isl, lx, lz), pth = 1 - sstep(1.1, 2.3, pd + (n2 - 0.5) * 1.2);
  tmpC.lerp(PAL.path, pth * 0.9); grow *= 1 - sstep(0.2, 0.6, pth);
  if (isl.id === 'main') {
    if (!rocky && pth < 0.5) tmpC.lerp(PAL.autumnGrass, 0.25 + 0.55 * sstep(0.4, 0.68, n)); // the autumn isle's grass has turned
    const d = Math.hypot(lx - POND.lx, lz - POND.lz), s = 1 - sstep(POND.r - 1.5, POND.r + 2.2, d);
    tmpC.lerp(PAL.sand, s); grow *= 1 - sstep(0.1, 0.5, s);
    const dais = 1 - sstep(6.5, 8, Math.hypot(lx, lz)); tmpC.lerp(PAL.rock, dais * 0.85); grow *= 1 - dais;
  }
  if (isl.id === 'wick') { // stubble gold, and the wheat standing in the fields
    if (!rocky && pth < 0.5) tmpC.lerp(PAL.autumnGrass, 0.38 + 0.4 * sstep(0.4, 0.68, n)); const w = wickField(lx, lz) * (1 - rocky) * (1 - pth); tmpC.lerp(PAL.wheat, w * 0.95);
  }
  if (isl.id === 'down') { const t = sstep(5, 24, localH(isl, lx, lz)); tmpC.lerp(PAL.mumClover, 0.3 + 0.4 * t); if (Math.hypot(lx - DOWN.torn.x, lz - DOWN.torn.z) < DOWN.torn.r * (0.8 + n2 * 0.3)) { tmpC.lerp(PAL.mumDark, 0.55); grow *= 0.25; } }
  if (isl.id === 'holl') tmpC.lerp(PAL.mumDark, 0.16 + 0.22 * (1 - sstep(3, 6, localH(isl, lx, lz))));
  if (isl.id === 'reed') { const wet = 1 - sstep(0.5, 1.7, localH(isl, lx, lz) + (n2 - 0.5)); tmpC.lerp(PAL.sand, wet * (1 - rocky * 0.6)); grow *= 1 - sstep(0.05, 0.4, wet); tmpC.lerp(PAL.reed, 0.2 * (1 - wet)); }
  if (isl.id === 'mist') {
    tmpC.lerp(PAL.reed, 0.3);
    const h = isl.h(lx, lz), bed = 1 - sstep(-1.7, -0.3, h); tmpC.lerp(PAL.mud, bed); grow *= 1 - sstep(0.05, 0.4, bed); // the dry lake bed
    const top = 1 - sstep(2.4, 3.6, Math.hypot(lx, lz)); tmpC.lerp(PAL.rock, top * 0.85); grow *= 1 - top;
  }
  if (isl.id === 'arena') { const ring = 1 - sstep(0.6, 1.4, Math.abs(Math.hypot(lx, lz) - 10.5)); tmpC.lerp(PAL.rock, 0.55 + ring * 0.4); grow *= 0.35 * (1 - ring); }
  if (!isl.grass) { tmpC.copy(PAL.rock).lerp(PAL.grassC, 0.35); }
  if (isl.pal === 'cinder') { // basalt, veins of violet glass, ash on the paths, bare rock on the slopes
    tmpC.copy(PAL.basalt).lerp(PAL.glass, sstep(0.5, 0.75, n) * 0.8).lerp(PAL.basaltDark, rocky * 0.8).lerp(PAL.ash, pth * 0.85);
    const rise = 1 - sstep(5, 7.5, Math.hypot(lx, lz)); tmpC.lerp(PAL.glass, rise * 0.6); grow = 0;
  }
  if (isl.pal === 'clock') { // moss and bark, with brass-flecked paths
    tmpC.copy(PAL.moss).lerp(PAL.mossDark, sstep(0.4, 0.75, n) * 0.8).lerp(PAL.bark, rocky * 0.9).lerp(PAL.bark, pth * 0.6).lerp(PAL.brass, pth * sstep(0.6, 0.8, n2) * 0.5); grow = isl.grass * (1 - rocky) * (1 - sstep(0.2, 0.6, pth));
  }
  if (isl.pal === 'tide') { // dry sand above the high tide, wet sand between the tides, a green-blue bed below, grey rock on the rim and stacks
    const hy = isl.h(lx, lz); tmpC.copy(PAL.sand).lerp(PAL.wetSand, 1 - sstep(TSEA.high - 0.2, TSEA.high + 0.6, hy)).lerp(PAL.seabed, 1 - sstep(TSEA.low - 0.6, TSEA.low + 0.4, hy)).lerp(PAL.weed, (1 - sstep(TSEA.low - 0.6, TSEA.low, hy)) * sstep(0.55, 0.75, n) * 0.7).lerp(PAL.shoreRock, Math.max(rocky * 0.9, sstep(2.6, 3.4, hy) * sstep(30, 33, Math.hypot(lx, lz)), sstep(3.2, 4, hy))); grow = 0;
  }
  if (isl.pal === 'prism') { // violet stone, teal in the hollows, dark on the slopes
    tmpC.copy(PAL.amethyst).lerp(PAL.prismTeal, (1 - sstep(0.3, 0.55, n)) * 0.5).lerp(PAL.amethystD, rocky * 0.9).lerp(PAL.amethyst, pth * 0.7); grow = 0;
  }
  if (isl.pal === 'roll') { // upland grass, heather in the hollows, grey rock where it is steep or worn
    tmpC.copy(PAL.rollGrass).lerp(PAL.rollHeath, (1 - sstep(0.3, 0.55, n)) * 0.5).lerp(PAL.rollRock, rocky * 0.9).lerp(PAL.rollRock, pth * 0.5);
  } else
  if (isl.pal === 'gliss') { // snow on the shore, blue-grey rock where it is steep, packed snow on the paths, clear ice on the mere
    tmpC.copy(PAL.glissSnow).lerp(PAL.glissShade, sstep(0.45, 0.75, n) * 0.6).lerp(PAL.glissRock, rocky * 0.9).lerp(PAL.glissShade, pth * 0.6);
    if (isl.h === glissH) tmpC.lerp(PAL.glissIce, 1 - sstep(-0.5, 1.2, glissMere(lx * SC, lz * SC))); grow = 0;
  } else
  if (isl.pal === 'mum') { // a players' green: clover in the hollows, flagstone where it is steep or worn
    tmpC.copy(PAL.mumGrass).lerp(PAL.mumClover, (1 - sstep(0.3, 0.55, n)) * 0.4).lerp(PAL.mumFlag, rocky * 0.95).lerp(PAL.mumFlag, pth * 0.6).lerp(PAL.mumClover, isl.wet?.(lx, lz) ? 0.55 : 0); // mown short where the mummers play
  } else
  if (isl.pal === 'span') { // upland turf: heather in the hollows, bare stone where it is steep or worn
    tmpC.copy(PAL.spanTurf).lerp(PAL.spanHeather, (1 - sstep(0.3, 0.55, n)) * 0.45).lerp(PAL.spanStone, rocky * 0.95).lerp(PAL.spanStone, pth * 0.6);
  } else
  if (isl.pal === 'sway') { // moss on the forest floor: leaf litter in the hollows, loam where it is steep or worn
    tmpC.copy(PAL.swayMoss).lerp(PAL.swayLeaf, (1 - sstep(0.3, 0.55, n)) * 0.4).lerp(PAL.swayLoam, rocky * 0.9).lerp(PAL.swayLoam, pth * 0.6);
  } else
  if (isl.pal === 'slip') { // dry grass on clay: ochre in the hollows (the pits), pale clay where it is steep or worn
    tmpC.copy(PAL.slipGrass).lerp(PAL.slipOchre, (1 - sstep(0.3, 0.55, n)) * 0.45).lerp(PAL.slipClay, rocky * 0.9).lerp(PAL.slipClay, pth * 0.6);
  } else
  if (isl.pal === 'lode') { // slate heath: grey-green, slate where it is steep, rust in the hollows
    tmpC.copy(PAL.lodeHeath).lerp(PAL.lodeRust, (1 - sstep(0.3, 0.5, n)) * 0.3).lerp(PAL.lodeSlate, rocky * 0.9).lerp(PAL.lodeSlate, pth * 0.5);
  } else
  if (isl.pal === 'trun') { // dry quarry grass, gravel in the hollows, rust-red rock where it is steep
    tmpC.copy(PAL.trunGrass).lerp(PAL.trunGravel, (1 - sstep(0.3, 0.55, n)) * 0.5).lerp(PAL.trunRust, rocky * 0.85).lerp(PAL.trunGravel, pth * 0.6);
  } else
  if (isl.pal === 'wool') { // bright downland grass, heather in the hollows, pale stone where it is steep
    tmpC.copy(PAL.woolGrass).lerp(PAL.woolHeath, (1 - sstep(0.28, 0.5, n)) * 0.55).lerp(PAL.woolStone, rocky * 0.9).lerp(PAL.woolStone, pth * 0.5);
  } else
  if (isl.pal === 'weir') { // wet green, moss in the hollows, grey stone where it is steep or worn
    tmpC.copy(PAL.weirGrass).lerp(PAL.weirMoss, (1 - sstep(0.3, 0.55, n)) * 0.5).lerp(PAL.weirStone, rocky * 0.9).lerp(PAL.weirStone, pth * 0.5);
  } else
  if (isl.pal === 'tind') { // dry heath: straw gold, rust in the hollows, brown rock where it is steep or worn
    tmpC.copy(PAL.tindGrass).lerp(PAL.tindRust, (1 - sstep(0.3, 0.55, n)) * 0.5).lerp(PAL.tindRock, rocky * 0.85).lerp(PAL.tindRock, pth * 0.5);
  } else
  if (isl.pal === 'year') { // meadow green, moss on the rises, warm stone where it is steep or worn (the season tints it in the shader)
    tmpC.copy(PAL.yearGrass).lerp(PAL.yearMoss, (1 - sstep(0.3, 0.55, n)) * 0.4).lerp(PAL.yearStone, rocky * 0.85).lerp(PAL.yearStone, pth * 0.5);
  } else
  if (isl.pal === 'ring') { // blue-green moor, yellow moss on the rises, lilac-grey stone where it is steep or worn
    tmpC.copy(PAL.ringGrass).lerp(PAL.ringMoss, (1 - sstep(0.3, 0.55, n)) * 0.45).lerp(PAL.ringStone, rocky * 0.85).lerp(PAL.ringStone, pth * 0.5);
  } else
  if (isl.pal === 'tee') { // meadow green, gold where it is dry, clay where it is steep or worn
    tmpC.copy(PAL.teeGrass).lerp(PAL.teeGold, (1 - sstep(0.3, 0.55, n)) * 0.55).lerp(PAL.teeClay, rocky * 0.85).lerp(PAL.teeClay, pth * 0.5);
  } else
  if (isl.pal === 'bub') { // pale sand, coral pink in the hollows, teal on the slopes
    tmpC.copy(PAL.bubSand).lerp(PAL.bubCoral, (1 - sstep(0.3, 0.5, n)) * 0.35).lerp(PAL.bubTeal, rocky * 0.8).lerp(PAL.bubTeal, pth * 0.3); grow = 0;
  } else
  if (isl.pal === 'cap') { // dark moss, lilac spore drifts in the hollows, dark on the slopes
    tmpC.copy(PAL.capMoss).lerp(PAL.capLilac, (1 - sstep(0.3, 0.5, n)) * 0.45).lerp(PAL.capDark, rocky * 0.9).lerp(PAL.capDark, pth * 0.4); grow = isl.grass * (1 - rocky) * (1 - sstep(0.2, 0.6, pth));
  }
  if (isl.pal === 'echo') { // sage meadow, pale stone on the rises and paths, dark on the slopes
    tmpC.copy(PAL.sage).lerp(PAL.mistStone, sstep(0.5, 0.8, n) * 0.5).lerp(PAL.sageD, rocky * 0.9).lerp(PAL.mistStone, pth * 0.7); grow = isl.grass * (1 - rocky) * (1 - sstep(0.2, 0.6, pth));
  }
  if (isl.pal === 'storm') { // dark moss in the hollows, slate on the rises and the slopes
    tmpC.copy(PAL.stormMoss).lerp(PAL.slate, sstep(0.45, 0.75, n) * 0.6).lerp(PAL.slateDark, rocky * 0.9).lerp(PAL.slate, pth * 0.7); grow = isl.grass * (1 - rocky) * (1 - sstep(0.2, 0.6, pth));
  }
  if (isl.pal === 'dune') { // warm sand, darker in the troughs, pale on the crests
    tmpC.copy(PAL.sand).lerp(PAL.sandDark, sstep(0.4, 0.75, n) * 0.5).lerp(PAL.sandDark, rocky * 0.6); grow = 0;
  }
  if (isl.pal === 'moon') { // pale grey dust, darker maria, white where it is high
    tmpC.copy(PAL.moonDust).lerp(PAL.moonDark, sstep(0.45, 0.7, n) * 0.6).lerp(PAL.moonDark, rocky * 0.5).lerp(PAL.moonPale, pth * 0.6); grow = 0;
  }
  if (isl.pal === 'bloom') { // deep jungle green, warm earth on the paths, red-brown rock where steep
    tmpC.copy(PAL.jungle).lerp(PAL.jungleB, sstep(0.4, 0.75, n) * 0.8).lerp(PAL.rockWarm, rocky * 0.8).lerp(PAL.earth, pth * 0.85);
  }
  if (isl.pal === 'shell') { tmpC.copy(PAL.shellDark).lerp(PAL.shellBrown, sstep(0.4, 0.75, n) * 0.8).lerp(PAL.shellEdge, rocky * 0.6); grow = 0; } // burnt crust
  if (isl.pal === 'sun') { // pale gold stone, warm veins, white paths, a brighter core
    tmpC.copy(PAL.sunStone).lerp(PAL.sunVein, sstep(0.55, 0.8, n) * 0.7).lerp(PAL.rockWarm, rocky * 0.7).lerp(PAL.sunPath, pth * 0.8);
    tmpC.lerp(PAL.sunPath, (1 - sstep(10, 13, Math.hypot(lx, lz))) * 0.5); for (const c of SCOURTS) tmpC.lerp(PAL.sunPath, (1 - sstep(9.5, 10.5, Math.hypot(lx - c.x, lz - c.z))) * 0.35); grow = 0;
  }
  if (isl.pal === 'rime') { // snow on the flats, blue rock where it is steep, packed snow on the paths, ice round the lake
    tmpC.copy(PAL.snow).lerp(PAL.snowShade, sstep(0.45, 0.75, n) * 0.7).lerp(PAL.iceRock, rocky * 0.9).lerp(PAL.frostPath, pth * 0.7);
    const dl = Math.hypot(lx - RLAKE.x, lz - RLAKE.z); tmpC.lerp(PAL.lakeIce, (1 - sstep(RLAKE.r - 1, RLAKE.r + 1.5, dl)) * (1 - (1 - sstep(RLAKE.isle - 0.5, RLAKE.isle + 1, dl)) * 0.8)); grow = 0;
  }
  return { color: tmpC, grow };
}

// The trees of each story isle: crown colours for the broad ones, and every how many trees one is an evergreen.
const FOREST = { home: { broad: SUMMER, pine: EVERGREEN, every: 5 }, main: { broad: AUTUMN, pine: EVERGREEN, every: 5 },
  mist: { broad: [0x4f9a72, 0x5aa884, 0x6fb08a, 0x8cc09a], pine: [0x2f6a5a, 0x3a7a66], every: 3 }, // rain-dark greens
  down: { broad: [0x7fae4a, 0x98ba52, 0x6a9a48], pine: EVERGREEN, every: 9 },
  holl: { broad: [0x3f6a5a, 0x4f7a58, 0x5a5a86], pine: EVERGREEN, every: 2 },
  fair: { broad: [0x8ab850, 0xe0a0b8, 0xd8b850], pine: EVERGREEN, every: 9 },
  reed: { broad: [0x6f9a5a, 0x8aa860, 0x5a8a66], pine: EVERGREEN, every: 3 },
  wick: { broad: [0xd8862a, 0xc85a28, 0xe0a83a, 0xa8482a], pine: EVERGREEN, every: 6 },
  gale: { broad: [0xa8b84a, 0x8fb050, 0xd0b850], pine: [0x3f7a50, 0x4a8558, 0x5a8a50], every: 2 }, // wind-combed pines, yellow birch
  dusk: { broad: [0xc070a8, 0xd888b0, 0x9a68b8, 0xe0a0a8], pine: [0x4a5a86, 0x5a5a8a], every: 5 }, // violet and rose
  hush: { broad: [0xf0c0d0, 0xe8d0e0, 0xd8b0d8], pine: [0x5a6a80, 0x6a7890], every: 3 } }; // pale blossom
// ---------- island mesh ----------
// What each world's ground is made of (see GROUND in shaders.js); anything not listed is grass and earth.
const GROUND_OF = { dune: 'sand', bub: 'sand', rime: 'snow', gliss: 'snow', cinder: 'rock', prism: 'rock', sun: 'rock', shell: 'rock', tide: 'rock', moon: 'dust' };
const FULL = new Set(['home', 'keep', 'main', 'perch', 'step1', 'step2', 'crown']); // Emberfall and home: the densest grass
function buildIsland(isl, grp = new THREE.Group()) {
  const S = isl.S || 1, fine = isl.fine || 1, NR = Math.max(6, Math.round(isl.R * S * 0.95 * fine)), NS = Math.max(20, Math.round(isl.R * S * 2.6 * fine)), grow = [];
  const pos = [], col = [], idx = [];
  pos.push(0, localH(isl, 0, 0), 0); const s0 = surface(isl, 0, 0); grow.push(s0.grow); col.push(s0.color.r, s0.color.g, s0.color.b);
  for (let i = 1; i <= NR; i++) for (let j = 0; j < NS; j++) {
    const a = j / NS * Math.PI * 2, r = (i / NR) * edgeR(isl, a), lx = Math.cos(a) * r, lz = Math.sin(a) * r;
    pos.push(lx * S, localH(isl, lx, lz), lz * S); const s = surface(isl, lx, lz); grow.push(s.grow); col.push(s.color.r, s.color.g, s.color.b);
  }
  isl.field = { NR, NS, y: Float32Array.from({ length: grow.length }, (_, i) => pos[i * 3 + 1]), col: Float32Array.from(col), grow: Float32Array.from(grow) }; // the grass reads this instead of working it all out again
  const vi = (i, j) => 1 + (i - 1) * NS + (j % NS);
  for (let j = 0; j < NS; j++) idx.push(0, vi(1, j + 1), vi(1, j));
  for (let i = 1; i < NR; i++) for (let j = 0; j < NS; j++) idx.push(vi(i, j), vi(i, j + 1), vi(i + 1, j), vi(i, j + 1), vi(i + 1, j + 1), vi(i + 1, j));
  const top = new THREE.BufferGeometry();
  top.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); top.setAttribute('color', new THREE.Float32BufferAttribute(col, 3));
  top.setIndex(idx); top.computeVertexNormals();
  const topMesh = new THREE.Mesh(top, patchGround(isl.pal === 'year' ? patchSeason(new THREE.MeshLambertMaterial({ vertexColors: true })) : new THREE.MeshLambertMaterial({ vertexColors: true }), GROUND_OF[isl.pal])); // Yearwood's ground takes the season
  topMesh.receiveShadow = true;

  // rocky underside: a ragged cone hanging below the rim
  const NU = Math.max(5, Math.round(isl.depth / 3)), up = [], uc = [], ui = [];
  const rnd = rng(isl.seed * 77);
  for (let k = 0; k <= NU; k++) for (let j = 0; j < NS; j++) {
    const a = j / NS * Math.PI * 2, t = k / NU, R = edgeR(isl, a);
    const jit = k === 0 ? 0 : (fbm(Math.cos(a) * 3 + k * 1.7 + isl.seed, Math.sin(a) * 3 + k * 0.9) - 0.5) * 0.5;
    const rr = R * (1.0 - Math.pow(t, 1.35) * 0.97) * (1 + jit * (0.4 + t));
    const lx = Math.cos(a) * rr, lz = Math.sin(a) * rr, ex = Math.cos(a) * R, ez = Math.sin(a) * R;
    const y = localH(isl, ex, ez) - isl.depth * (S > 1 ? 1.3 : 1) * Math.pow(t, 0.8) * (1 + jit * 0.5) - (k === 0 ? 0 : 0.2);
    up.push(lx * S, y, lz * S);
    const band = (Math.sin(y * 0.9 + jit * 4) * 0.5 + 0.5);
    const c = (k === 0 ? surface(isl, ex * 0.99, ez * 0.99).color.clone() : PAL.rockWarm.clone().lerp(PAL.rock, band).lerp(PAL.rockDark, sstep(0.15, 1, t) * 0.85));
    if (k === 1) c.lerp(PAL.rockWarm, 0.5);
    if (isl.pal === 'cinder') c.lerp(PAL.basaltDark, 0.7).lerp(PAL.glass, band * 0.25);
    if (isl.pal === 'clock') { c.lerp(PAL.bark, 0.6).lerp(PAL.mossDark, k <= 1 ? 0.5 : 0); }
    if (isl.pal === 'rime') { c.lerp(PAL.iceRock, 0.65).lerp(PAL.snowShade, band * 0.2); if (k <= 1) c.lerp(PAL.snow, 0.6); }
    if (isl.pal === 'dune') { c.lerp(PAL.sandDark, 0.5); }
    if (isl.pal === 'moon') { c.lerp(PAL.moonDark, 0.6); }
    if (isl.pal === 'storm') { c.lerp(PAL.slateDark, 0.6); }
    if (isl.pal === 'prism') { c.lerp(PAL.amethystD, 0.6); }
    if (isl.pal === 'cap') { c.lerp(PAL.capDark, 0.6); }
    if (isl.pal === 'bub') { c.lerp(PAL.bubTeal, 0.6); }
    if (isl.pal === 'roll') { c.lerp(PAL.rollRock, 0.6).lerp(PAL.rollDark, k <= 1 ? 0.3 : 0); }
    if (isl.pal === 'gliss') { c.lerp(PAL.glissRock, 0.6).lerp(PAL.glissShade, k <= 1 ? 0.4 : 0); }
    if (isl.pal === 'mum') { c.lerp(PAL.mumFlag, 0.6).lerp(PAL.mumDark, k <= 1 ? 0.3 : 0); }
    if (isl.pal === 'span') { c.lerp(PAL.spanStone, 0.6).lerp(PAL.spanDark, k <= 1 ? 0.3 : 0); }
    if (isl.pal === 'sway') { c.lerp(PAL.swayLoam, 0.6).lerp(PAL.swayDark, k <= 1 ? 0.3 : 0); }
    if (isl.pal === 'slip') { c.lerp(PAL.slipClay, 0.6).lerp(PAL.slipDark, k <= 1 ? 0.3 : 0); }
    if (isl.pal === 'lode') { c.lerp(PAL.lodeSlate, 0.6).lerp(PAL.lodeDark, k <= 1 ? 0.3 : 0); }
    if (isl.pal === 'trun') { c.lerp(PAL.trunRust, 0.55).lerp(PAL.trunDark, k <= 1 ? 0.3 : 0); }
    if (isl.pal === 'wool') { c.lerp(PAL.woolStone, 0.6).lerp(PAL.woolDark, k <= 1 ? 0.3 : 0); }
    if (isl.pal === 'weir') { c.lerp(PAL.weirStone, 0.6).lerp(PAL.weirDark, k <= 1 ? 0.3 : 0); }
    if (isl.pal === 'tind') { c.lerp(PAL.tindRock, 0.55).lerp(PAL.tindDark, k <= 1 ? 0.35 : 0); }
    if (isl.pal === 'year') { c.lerp(PAL.yearStone, 0.55).lerp(PAL.yearDark, k <= 1 ? 0.35 : 0); }
    if (isl.pal === 'ring') { c.lerp(PAL.ringStone, 0.55).lerp(PAL.ringDark, k <= 1 ? 0.35 : 0); }
    if (isl.pal === 'tee') { c.lerp(PAL.teeClay, 0.5).lerp(PAL.teeDark, k <= 1 ? 0.3 : 0); }
    if (isl.pal === 'echo') { c.lerp(PAL.sageD, 0.5).lerp(PAL.mistStone, k <= 1 ? 0.3 : 0); }
    if (isl.pal === 'bloom') { c.lerp(PAL.earth, 0.4).lerp(PAL.jungle, k <= 1 ? 0.5 : 0); }
    if (isl.pal === 'sun') { c.lerp(PAL.sunVein, 0.45).lerp(PAL.sunStone, k <= 1 ? 0.6 : 0); }
    if (isl.pal === 'tide') { c.lerp(PAL.shoreRock, 0.6).lerp(PAL.sand, k <= 1 ? 0.4 : 0); }
    uc.push(c.r, c.g, c.b); rnd();
  }
  const uv = (k, j) => k * NS + (j % NS);
  for (let k = 0; k < NU; k++) for (let j = 0; j < NS; j++) ui.push(uv(k, j), uv(k + 1, j), uv(k, j + 1), uv(k, j + 1), uv(k + 1, j), uv(k + 1, j + 1));
  let under = new THREE.BufferGeometry();
  under.setAttribute('position', new THREE.Float32BufferAttribute(up, 3)); under.setAttribute('color', new THREE.Float32BufferAttribute(uc, 3));
  under.setIndex(ui); if (!isl.pal) under = under.toNonIndexed(); under.computeVertexNormals();
  const underMesh = new THREE.Mesh(under, patchRock(new THREE.MeshLambertMaterial({ vertexColors: true, flatShading: !isl.pal }), !!isl.pal));
  underMesh.castShadow = false; underMesh.receiveShadow = true;

  grp.add(topMesh, underMesh); grp.position.set(isl.cx, isl.cy, isl.cz); grp.userData.isle = isl.id; topMesh.userData.top = true;
  return grp;
}

// Build one InstancedMesh per sub-mesh of a model for many placements.
function instanced(scene, model, mats, shadow = true) {
  model.updateMatrixWorld(true);
  const out = [];
  model.traverse((o) => {
    if (!o.isMesh) return;
    const im = new THREE.InstancedMesh(o.geometry, patchLit(o.material), mats.length);
    const m = new THREE.Matrix4();
    mats.forEach((pm, i) => { m.multiplyMatrices(pm, o.matrixWorld); im.setMatrixAt(i, m); });
    im.castShadow = shadow; im.receiveShadow = true; im.frustumCulled = false;
    scene.add(im); out.push(im);
  });
  return out;
}
function placeModel(scene, model, pos, scale, rotY = 0, shadow = true) {
  const o = model.clone(true); patchTree(o);
  o.position.copy(pos); o.scale.setScalar(scale); o.rotation.y = rotY;
  o.traverse((c) => { if (c.isMesh) { c.castShadow = shadow; c.receiveShadow = true; } });
  scene.add(o); return o;
}

// Add a model on the ground of an island after the world is built (home grows as isles wake).
export function placeProp(scene, model, id, lx, lz, s, ry = 0, cr = 0) { const p = P(id, lx, lz, -0.05); const o = placeModel(scene, model, p, s, ry); if (cr) colliders.push({ x: p.x, z: p.z, r: cr, top: p.y + 6 }); return o; }
export const world = { windmill: null, lighthouse: null, water: null, grassMeshes: [], decoClouds: [] };

// What the ground is like at `k` (0 the middle, 1 the edge) of the way out along `ang`, blended from the island's own mesh.
const FA = { y: 0, r: 0, g: 0, b: 0, grow: 0 };
function fieldAt(isl, k, ang) {
  const { NR, NS, y, col, grow } = isl.field, fi = Math.min(NR - 0.001, k * NR), fj = ang / 6.283185307 * NS, i = Math.floor(fi), j = Math.floor(fj), u = fi - i, v = fj - j, at = (a, b) => a === 0 ? 0 : 1 + (a - 1) * NS + b % NS;
  const p = [at(i, j), at(i, j + 1), at(i + 1, j), at(i + 1, j + 1)], w = [(1 - u) * (1 - v), (1 - u) * v, u * (1 - v), u * v]; FA.y = FA.r = FA.g = FA.b = FA.grow = 0;
  for (let q = 0; q < 4; q++) { const n = p[q], m = w[q]; FA.y += y[n] * m; FA.grow += grow[n] * m; FA.r += col[n * 3] * m; FA.g += col[n * 3 + 1] * m; FA.b += col[n * 3 + 2] * m; } return FA;
}
// The world (a place on the star map) that a level belongs to. 'wisp' is home and the story isles.
export const worldKey = (l) => { if (!l) return 'wisp'; if (l === 'sun' || l === 'shell') return 'sun'; if (l.startsWith('road-')) l = l.slice(5); return CINDER_ISLES.includes(l) ? 'cinder' : SOLO.includes(l) ? l : 'wisp'; };
// The ground you see is only made for the world you are in; the heights the game stands on (groundAt) need no mesh.
export function groundJobs(w) { return (world.grounds || []).filter((q) => !q.done && q.w === w); }
export function makeGround(q) { q.done = true; buildIsland(q.isl, q.grp); }
// Grow all the grass of one isle of world `w`; false when there is none left to grow.
export function growOne(w) {
  const jobs = world.grassJobs, bi = jobs.findIndex((j) => j.w === w); if (bi < 0) return false;
  const j = jobs[bi], isl = j.isl, R = j.R, S = j.S;
  while (j.n < j.count) {
    j.n++;
    const a = R() * 6.28, r = Math.sqrt(R()) * edgeR(isl, a) * 0.985, lx = Math.cos(a) * r, lz = Math.sin(a) * r;
    const s = fieldAt(isl, r / edgeR(isl, a), a); if (R() > s.grow || isl.wet?.(lx, lz) || world.taken?.(isl.cx + lx * S, isl.cz + lz * S)) continue;
    const tall = fbm(lx * 0.15 + 5, lz * 0.15 + isl.seed);
    (j.blades ??= []).push({ x: isl.cx + lx * S, y: isl.cy + s.y - 0.03, z: isl.cz + lz * S, h: (0.24 + tall * 0.5 + R() * 0.16) * 1.1 * (isl.turf || 1), ang: R() * 6.28, r: s.r, g: s.g, b: s.b });
  }
  // one grass mesh per island, so far-away islands can be switched off
  const gm = makeGrass(j.blades || [], world.quality); gm.userData = { x: isl.cx, z: isl.cz, R: isl.R * S, isle: isl.id, thin: [[16, 62, 0.22], [24, 90, 0.35], [40, 130, 0.6]][world.quality] }; if (isl.pal === 'year') gm.material.uniforms.uSeasonOn.value = 1; if (isl.id === 'main') gm.material.uniforms.uGold.value = 1; world.scene.add(gm); world.grassMeshes.push(gm); world.onGrass?.(gm);
  jobs.splice(bi, 1); gm.userData.job = j; j.blades = null;
  return true;
}

// Give back the grass of worlds you have left; it grows again, just the same, when you return.
function mowFar(pos) {
  if (world.hold) return; // sailing: the new world is ready, and you are not there yet
  for (let i = world.grassMeshes.length - 1; i >= 0; i--) { const gm = world.grassMeshes[i], j = gm.userData.job; if (Math.hypot(pos.x - gm.userData.x, pos.z - gm.userData.z) < 1500 + gm.userData.R) continue;
    world.scene.remove(gm); for (const c of gm.children) c.geometry.dispose(); gm.material.dispose(); world.grassMeshes.splice(i, 1); j.n = 0; j.R = rng(555 + j.isl.seed * 7919); world.grassJobs.push(j); }
}
export function buildWorld(scene, assets, quality) {
  let R = rng(1234);
  world.grounds = ISLANDS.map((isl) => { const grp = new THREE.Group(); scene.add(grp); return { isl, grp, w: worldKey(LEVEL_OF(isl.id)), done: false }; });

  world.scenery = SCENERY.map((f) => { const o = buildIsland(f); o.userData.global = true; o.userData.at = f; scene.add(o); return o; }); // seen from every isle: you can stand on it
  for (let i = 0; i < 14; i++) { // drifting rock crumbs
    const a = R() * 6.28, d = 70 + R() * 220, cxx = Math.cos(a) * d, czz = -88 + Math.sin(a) * d;
    const near = ISLANDS.some((isl) => Math.hypot(cxx - isl.cx, czz - isl.cz) < isl.R * (isl.S || 1) * 1.2 + 14) || LANES.some(([p, q]) => segDist(cxx, czz, p, q) < 30);
    if (near) { R(); R(); R(); continue; } // keep the isles and the ferry lanes clear
    scene.add(buildIsland({ id: 'crumb' + i, cx: Math.cos(a) * d, cy: -10 + R() * 50, cz: czz, R: 2 + R() * 5, depth: 4 + R() * 7, seed: 20 + i, wob: 0.14, grass: 1, paths: [], h: () => 0 }));
  }

  // ----- trees & rocks -----
  const spots = {}, TS = (id) => (spots[LEVEL_OF(id)] ??= { a: [], b: [], rocks: [[], [], [], [], []] }), RS = (id) => TS(id).rocks; // trees and rocks are batched per level
  const M = (p, s, ry, sy = 1) => new THREE.Matrix4().compose(p, new THREE.Quaternion().setFromAxisAngle(new THREE.Vector3(0, 1, 0), ry), new THREE.Vector3(s, s * sy, s));
  const keepClear = [ // [island, lx, lz, radius] spots that must stay open
    ['home', 0, 0, 30], ['main', 0, 0, 12], ['main', 6, 34, 6], ['main', 22, -30, 9], ['main', -26, -8, 13], ['main', POND.lx, POND.lz, 12], ['main', -4, -40, 9], ['main', 14, 26, 9], ['main', -14, 30, 7], ['main', 0, 46, 8], ['perch', 0, 0, 4], ['crown', 0, 0, 3.5],
    ['mist', 0, 0, 22], ['mist', -41, 0, 8], ['mist', -24, 5, 6], ['mist', 4, 28, 7], ['mist', 24, -22, 11], ['mist', 14, -27, 6], ['mist', -20, 26, 8], ['ledge', 0, 0, 3.5],
    ['gale', 0, 0, 11], ['gale', 36, 0, 8], ['gale', -7, -9, 5], ['gale', 15, 15, 5], ['gale', 24, 8, 7], ...CRESTS.map((c) => ['gale', c.lx / SC, c.lz / SC, 8]),
    ['dusk', 0, 4, 9], ['dusk', 0, -38, 8], ['dusk', -26, -6, 7], ['dusk', 26, 2, 10], ['dusk', 0, 33, 8],
    // heart blossom trials
    ['main', 35, -10, 11], ['main', -36, 16, 11], ['main', -12, 6, 5], ['main', -36, -6, 9], ['main', -26, 8, 6],
    ['mist', 31, 12, 10], ['mist', 4, -36, 6], ['mist', -33, -19, 10],
    ['gale', 16, -14, 5], ['gale', 4, -14, 5], ['gale', 26, -12, 4], ['gale', -24, -4, 6], ['gale', -16, 6, 5], ['gale', -25, 15, 13],
    ['dusk', -25, 27, 10], ['dusk', 22, -28, 6],
    ['hush', 20, 11, 11], ['hush', -24, 8, 4], ['hush', -18, 18, 4], ['hush', -4, 26, 4], ['hush', 12, 24, 4], ['hush', 26, -6, 4], ['hush', 14, -22, 4], ['hush', -6, -26, 4], ['hush', -22, -14, 4],
    ['main', -14, -28, 8], ['mist', -12, -24, 11], ['gale', -18, -22, 10], ['dusk', 14, 12, 9],
    ['main', 16, -14, 10], ['mist', 18, 14, 5], ['gale', -6, 26, 7], ['dusk', -20, -26, 6], ['dusk', 26, 18, 2], ['dusk', 20, -16, 2], ['dusk', -8, -26, 2], ['dusk', -30, -16, 2], ['dusk', -14, 4, 2], // wonders
    ['hush', 0, 0, 10], ['hush', -30, 0, 8], ['hush', -15, -3, 5], ...HUSH_TIERS.map((t) => ['hush', t.lx / SC, t.lz / SC, 6]),
  ];
  const clear = (id, lx, lz) => keepClear.some((k) => k[0] === id && Math.hypot(lx - k[1], lz - k[2]) < k[3]);
  const arena = (id, lx, lz, r) => id === 'main' && Math.hypot(lx - 42.5, lz + 11.25) < r; // the Furnace needs room to swing (missions.js). The roll is still made, so nothing else moves
  function scatterTrees(id, count, minR, maxR) {
    const isl = byId[id];
    for (let n = 0, tries = 0; n < count && tries < count * 30; tries++) {
      const a = R() * 6.28, r = (minR + (maxR - minR) * Math.sqrt(R())) * isl.R, lx = Math.cos(a) * r, lz = Math.sin(a) * r;
      if (r > edgeR(isl, a) - 2.5 || clear(id, lx, lz) || distToPaths(isl, lx, lz) < 3) continue;
      if (fbm(lx * 0.06 + 40, lz * 0.06) < 0.47) continue; // groves, not an even sprinkle
      const p = P(id, lx, lz, -0.15), s = 4.2 + R() * 2.6;
      const tree = R() < 0.5 ? 'a' : 'b', tm = M(p, s, R() * 6.28, 0.9 + R() * 0.35); if (arena(id, lx, lz, 15)) { n++; continue; } TS(id)[tree].push(tm);
      colliders.push({ x: p.x, z: p.z, r: 0.5, top: p.y + s, cr: s * 0.27 });
      n++;
    }
  }
  scatterTrees('main', 170, 0.12, 0.95); scatterTrees('mist', 100, 0.48, 0.95); scatterTrees('hush', 50, 0.35, 0.95); scatterTrees('gale', 58, 0.3, 0.95); scatterTrees('dusk', 130, 0.15, 0.96);
  // hand-placed trees
  for (const [id, lx, lz, s] of [['home', 9, 3, 5.5], ['home', -11, 7, 6.2], ['home', 10, -9, 5], ['perch', 4, -3, 5], ['crown', -3, 2.5, 4.5], ['main', -8, 44, 5.8], ['main', 9, 45, 5.4], ['ledge', 3.2, 2.5, 4.4], ['mist', -38, 8, 5.6], ['mist', -37, -9, 5.2]]) {
    const p = P(id, lx, lz, -0.15); TS(id)[(lx > 0) ? 'a' : 'b'].push(M(p, s, lx)); colliders.push({ x: p.x, z: p.z, r: 0.5, top: p.y + s, cr: s * 0.27 });
  }
  function scatterRocks(id, count) {
    const isl = byId[id];
    for (let n = 0, tries = 0; n < count && tries < count * 20; tries++) {
      const a = R() * 6.28, r = Math.sqrt(R()) * isl.R * 0.93, lx = Math.cos(a) * r, lz = Math.sin(a) * r;
      if (r > edgeR(isl, a) - 1.5 || distToPaths(isl, lx, lz) < 2 || (id === 'main' && Math.hypot(lx, lz) < 9) || (id === 'mist' && Math.hypot(lx, lz) < 5) || (id === 'hush' && Math.hypot(lx, lz) < 9) || ((id === 'gale' || id === 'dusk') && Math.hypot(lx, lz - (id === 'dusk' ? 4 : 0)) < 7)) continue;
      const big = R() < 0.22, s = big ? 9 + R() * 9 : 3 + R() * 4, p = P(id, lx, lz, -0.1), kind = Math.floor(R() * 5), m = M(p, s, R() * 6.28, big ? 1.6 : 1.2);
      // Sable's yard at home stays open: the cottage and the first wisp must be seen. The roll is still made, so other islands keep their layout.
      if (id === 'home' && (Math.hypot(lx - 6.6, lz + 5.6) < 8.8 || (big && Math.hypot(lx, lz) < 13))) { n++; continue; } if (arena(id, lx, lz, 8.2)) { n++; continue; }
      RS(id)[kind].push(m);
      if (big) colliders.push({ x: p.x, z: p.z, r: s * 0.13, top: p.y + s * 0.11, cr: s * 0.2, ctop: p.y + s * 0.3 }); // cr/ctop: the rock as the camera sees it
      n++;
    }
  }
  scatterRocks('main', 140); scatterRocks('home', 10); scatterRocks('perch', 5); scatterRocks('crown', 3); scatterRocks('mist', 95); scatterRocks('ledge', 3); scatterRocks('hush', 60); scatterRocks('gale', 70); scatterRocks('dusk', 90);
  { // the far countries roll their own dice, so the older isles keep their layout
    const keep = R; R = rng(9107); keepClear.push(...[[0, -4, 34], [0, 78, 12], [-52, -46, 15], [58, -40, 21], [46, 22, 13], ...WICK.fields.map((f) => [f[0], f[1], Math.max(f[2], f[3]) * 0.9])].map((q) => ['wick', ...q]));
    scatterTrees('wick', 120, 0.2, 0.96); scatterRocks('wick', 70); R = keep; }

  // the stone circle in the north
  for (let i = 0; i < 7; i++) { const a = i / 7 * 6.28 + 0.4, p = P('main', -4 + Math.cos(a) * 6.5, -40 + Math.sin(a) * 6.5, -0.2); RS('main')[i % 5].push(M(p, 14, a, 2.6)); colliders.push({ x: p.x, z: p.z, r: 1.5, top: p.y + 3 }); }
  for (const lv in spots) { const sp = spots[lv], tag = (list) => list.forEach((m) => { m.userData.level = lv; });
    const F = FOREST[lv] || FOREST.home, T = rng(lv === 'main' ? 4242 : 2424 + lv.length * 77), all = [...sp.a, ...sp.b], ever = all.filter((_, i) => i % F.every === 2), broad = all.filter((_, i) => i % F.every !== 2);
    tag(plant(scene, 'broad', broad, F.broad, T, quality)); tag(plant(scene, 'pine', ever, F.pine, T, quality));
    const fallen = [], v = new THREE.Vector3(); for (const m of broad) { v.setFromMatrixPosition(m); const s = m.elements[5], n = lv === 'main' ? [6, 16, 30][quality] : [3, 8, 14][quality]; for (let i = 0; i < n; i++) { const a = T() * 6.28, r = (0.12 + Math.sqrt(T()) * 0.75) * s, x = v.x + Math.cos(a) * r, z = v.z + Math.sin(a) * r, y = groundAt(x, z, v.y + 2); if (Math.abs(y - v.y) < 2.5) fallen.push(new THREE.Vector3(x, y + 0.05 + T() * 0.22, z)); } }
    if (fallen.length) tag([litter(scene, fallen, F.broad, T)]);
    sp.rocks.forEach((list, i) => { if (!list.length) return; const src = assets['rock_single_' + 'ABCDE'[i]].clone(true); src.traverse((o) => { if (o.isMesh) { o.material = o.material.clone(); o.material.userData = {}; o.material.onBeforeCompile = () => {}; patchRock(o.material); } }); tag(instanced(scene, src, list)); });
  }

  // ----- grass -----
  const density = [0.5, 1.5, 2.3][quality], Rm = R; world.grassMeshes = [];
  { const keep = R; R = rng(9211); keepClear.push(['down', DOWN.hark.x, DOWN.hark.z, 24], ['down', DOWN.horn.x, DOWN.horn.z, 26], ['holl', 0, -80, 27], ['holl', 0, -58, 12], ['fair', 0, 0, 70]);
    scatterTrees('down', 26, 0.55, 0.96); scatterTrees('holl', 95, 0.76, 0.97); scatterRocks('holl', 40); scatterTrees('fair', 40, 0.76, 0.96); R = keep; }
  R = rng(555); // grass and decoration use their own sequence so the layout is the same at every quality level
  // Grass is grown with the rest of its world (growOne, from worldSteps in main.js), so nothing grows while you play and the
  world.grassJobs = []; world.scene = scene; world.quality = quality;
  for (const isl of ISLANDS) {
    if (!isl.grass || isl.noBlades) continue; // Tinderfell's grass is its own: it burns
    const S = isl.S || 1;
    world.grassJobs.push({ isl, S, w: worldKey(LEVEL_OF(isl.id)), R: rng(555 + isl.seed * 7919), n: 0, count: Math.round(isl.R * isl.R * S * S * Math.PI * 7.5 * density * (FULL.has(isl.id) ? 1.5 : 1.3) * (isl.sparse || 1)), blades: [] });
  }

  // flowers: small bright dots, instanced
  const fl = [], flCols = [0xfff2a8, 0xff9ec4, 0xffffff, 0xb9a2ff, 0xffb86b];
  for (let n = 0; n < 1300 * density; n++) {
    const isl = [byId.main, byId.main, byId.main, byId.main, byId.mist, byId.mist, byId.mist, byId.home, byId.perch][Math.floor(R() * 9)];
    const a = R() * 6.28, r = Math.sqrt(R()) * edgeR(isl, a) * 0.95, lx = Math.cos(a) * r, lz = Math.sin(a) * r;
    if (surface(isl, lx, lz).grow < 0.8 || fbm(lx * 0.09, lz * 0.09 + 20) < 0.5) continue;
    const S = isl.S || 1; fl.push({ p: new THREE.Vector3(isl.cx + lx * S, isl.cy + localH(isl, lx, lz) + 0.55 + R() * 0.25, isl.cz + lz * S), lv: LEVEL_OF(isl.id), c: flCols[Math.floor(R() * flCols.length)] });
  }
  const flGeo = flowerGeo(), flMat = patchLit(new THREE.MeshLambertMaterial({ emissive: 0x1c1c1c, vertexColors: true, side: THREE.DoubleSide }));
  for (const lv of new Set(fl.map((f) => f.lv))) { const list = fl.filter((f) => f.lv === lv), flower = new THREE.InstancedMesh(flGeo, flMat, list.length);
    list.forEach((f, i) => { flower.setMatrixAt(i, new THREE.Matrix4().setPosition(f.p)); flower.setColorAt(i, new THREE.Color(f.c)); });
    flower.frustumCulled = false; flower.userData.level = lv; scene.add(flower); }

  R = Rm;
  // ----- water -----
  const water = makeWater(POND.r * SC + 1.5); water.position.copy(P('main', POND.lx, POND.lz)); water.position.y = MAIN.y + POND.level; scene.add(water); world.water = water;
  for (let i = 0; i < 7; i++) { const a = R() * 6.28, r = (2 + R() * 5) * SC; const p = new THREE.Vector3(MAIN.x + POND.lx * SC + Math.cos(a) * r, MAIN.y + POND.level + 0.02, MAIN.z + POND.lz * SC + Math.sin(a) * r); placeModel(scene, assets[i % 2 ? 'waterlily_A' : 'waterplant_A'], p, 5, R() * 6, false); }

  const lake = makeWater(LAKE.r * SC + 1.5); lake.position.set(MIST.x, MIST.y + LAKE.level, MIST.z); lake.visible = false; scene.add(lake); world.lake = lake;

  // ----- ferry jetties (home east side, Mistmere west side) -----
  const jwood = patchLit(new THREE.MeshLambertMaterial({ color: 0x9a6b42 }));
  world.docks = {};
  for (const [id, lx, lz, ox, oz] of [['home', 17.6, 0.5, 1, 0], ['mist', -42.5, 0, -1, 0], ['hush', -32.5, 0, -1, 0], ['gale', 38.2, 0, 1, 0], ['dusk', 0, -40.5, 0, -1]]) {
    const ja = P(id, lx, lz), out = new THREE.Vector3(ox, 0, oz), jb = ja.clone().addScaledVector(out, 7.5); ramps.push({ a: ja, b: jb, w: 1.7 });
    const n = 12, jm = new THREE.InstancedMesh(new THREE.BoxGeometry(ox ? 0.5 : 3.2, 0.16, ox ? 3.2 : 0.5), jwood, n);
    for (let i = 0; i < n; i++) jm.setMatrixAt(i, new THREE.Matrix4().setPosition(ja.clone().lerp(jb, (i + 0.5) / n).setY(ja.y - 0.08)));
    jm.castShadow = true; jm.receiveShadow = true; scene.add(jm);
    for (const t of [0.5, 1]) for (const sg of [-1, 1]) { const post = new THREE.Mesh(new THREE.CylinderGeometry(0.13, 0.15, 2.2, 6), jwood); post.position.copy(ja).lerp(jb, t); post.position.x += oz * sg * 1.6; post.position.z += ox * sg * 1.6; post.position.y += 0.4; scene.add(post); }
    world.docks[id] = { pos: ja.clone().addScaledVector(out, 6), out }; // where the player stands, and which way the ferry stone sits
  }

  // ----- Hushpeak's spire: a dark column holding the arena up -----
  const spH = ARENA_Y - 2, spire = new THREE.Mesh(new THREE.CylinderGeometry(3.4, 6.2, spH, 9, 6), patchLit(new THREE.MeshLambertMaterial({ color: 0x4a4358, flatShading: true })));
  { const pa = spire.geometry.attributes.position; for (let i = 0; i < pa.count; i++) { const y = pa.getY(i), k = 1 + (fbm(pa.getX(i) * 0.4 + y * 0.3, pa.getZ(i) * 0.4) - 0.5) * 0.5; pa.setX(i, pa.getX(i) * k); pa.setZ(i, pa.getZ(i) * k); } spire.geometry.computeVertexNormals(); }
  spire.position.set(HUSH.x, HUSH.y + spH / 2, HUSH.z); spire.castShadow = true; spire.receiveShadow = true; scene.add(spire);
  colliders.push({ x: HUSH.x, z: HUSH.z, r: 6, top: HUSH.y + spH });

  // ----- bridge home -> main -----
  const a = P('home', 0, -18.2), b = P('main', 0, 50.4);
  ramps.push({ a, b, w: 1.9 });
  const bridge = new THREE.Group(), len = a.distanceTo(b), planks = Math.floor(len / 0.62);
  const wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x9a6b42 })), woodD = patchLit(new THREE.MeshLambertMaterial({ color: 0x6f4a2e }));
  const plankGeo = new THREE.BoxGeometry(3.4, 0.16, 0.5);
  const pm = new THREE.InstancedMesh(plankGeo, wood, planks);
  const dir = b.clone().sub(a).normalize(), q = new THREE.Quaternion().setFromUnitVectors(new THREE.Vector3(0, 0, 1), dir);
  for (let i = 0; i < planks; i++) { const t = (i + 0.5) / planks, sag = Math.sin(t * Math.PI) * 0.0; const p = a.clone().lerp(b, t); p.y += -0.08 - sag; pm.setMatrixAt(i, new THREE.Matrix4().compose(p, new THREE.Quaternion().copy(q).multiply(new THREE.Quaternion().setFromAxisAngle(new THREE.Vector3(0, 1, 0), (R() - 0.5) * 0.08)), new THREE.Vector3(1, 1, 1))); }
  pm.castShadow = true; pm.receiveShadow = true; bridge.add(pm);
  const side = new THREE.Vector3().crossVectors(dir, new THREE.Vector3(0, 1, 0)).normalize();
  for (const sgn of [-1, 1]) {
    const posts = 7;
    for (let i = 0; i <= posts; i++) { const p = a.clone().lerp(b, i / posts).addScaledVector(side, sgn * 1.75); const post = new THREE.Mesh(new THREE.CylinderGeometry(0.11, 0.13, 1.5, 6), woodD); post.position.copy(p); post.position.y += 0.6; post.castShadow = true; bridge.add(post);
      if (i % 2 === 0) { const lamp = new THREE.Mesh(new THREE.BoxGeometry(0.26, 0.32, 0.26), new THREE.MeshBasicMaterial({ color: 0xffd27a })); lamp.position.copy(p); lamp.position.y += 1.55; bridge.add(lamp); const gl = glowSprite(0xffb050, 2.2, 0.85); gl.position.copy(lamp.position); bridge.add(gl); } } // lanterns along the way, lit even while the world sleeps
    const rope = new THREE.Mesh(new THREE.CylinderGeometry(0.05, 0.05, len, 5), woodD); rope.position.copy(a).lerp(b, 0.5).addScaledVector(side, sgn * 1.75); rope.position.y += 1.2; rope.quaternion.setFromUnitVectors(new THREE.Vector3(0, 1, 0), dir); bridge.add(rope);
  }
  scene.add(bridge);
  // the veil: an old stone gate at Emberfall's end of the bridge, filled with drifting mist. Each isle is its own level; this is the door.
  { const gate = new THREE.Group(), stoneG = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a8590, flatShading: true })), at = b.clone().addScaledVector(dir, -1.2);
    gate.position.copy(at); gate.quaternion.copy(q);
    for (const sg of [-1, 1]) { const pil = new THREE.Mesh(new THREE.BoxGeometry(0.9, 5.6, 0.9), stoneG); pil.position.set(sg * 2.75, 2.5, 0); pil.castShadow = true; gate.add(pil); const cap = new THREE.Mesh(new THREE.BoxGeometry(1.2, 0.4, 1.2), stoneG); cap.position.set(sg * 2.75, 5.45, 0); gate.add(cap); }
    const lintel = new THREE.Mesh(new THREE.BoxGeometry(7, 0.8, 1.1), stoneG); lintel.position.y = 5.9; lintel.castShadow = true; gate.add(lintel);
    const veil = new THREE.Mesh(new THREE.PlaneGeometry(4.7, 5.6), new THREE.ShaderMaterial({ transparent: true, depthWrite: false, side: THREE.DoubleSide, blending: THREE.AdditiveBlending, fog: false, uniforms: { uTime: U.uTime },
      vertexShader: 'varying vec2 vUv; void main(){ vUv = uv; gl_Position = projectionMatrix * modelViewMatrix * vec4(position, 1.0); }',
      fragmentShader: `uniform float uTime; varying vec2 vUv;
        float n(vec2 p){ return sin(p.x * 3.1 + uTime * 0.7) * sin(p.y * 2.3 - uTime * 0.5) + sin((p.x + p.y) * 4.7 + uTime * 0.9) * 0.5; }
        void main(){ float edge = smoothstep(0.0, 0.18, vUv.x) * smoothstep(1.0, 0.82, vUv.x) * smoothstep(0.0, 0.1, vUv.y) * smoothstep(1.0, 0.75, vUv.y);
          float m = 0.45 + 0.3 * n(vUv * 3.0) + 0.15 * n(vUv * 7.0 + 3.0); gl_FragColor = vec4(mix(vec3(0.55, 0.65, 0.85), vec3(1.0, 0.92, 0.8), vUv.y) * m * edge * 1.4, 1.0); }` }));
    veil.position.y = 2.75; veil.renderOrder = 17; gate.add(veil);
    gate.userData.global = true; scene.add(gate); world.veil = gate; }

  // ----- lighthouse (home) -----
  const lh = new THREE.Group(), lp = P('home', -6, -3, -0.3); lh.position.copy(lp);
  const white = patchLit(new THREE.MeshLambertMaterial({ color: 0xf3ead9 })), red = patchLit(new THREE.MeshLambertMaterial({ color: 0xc8553d })), stone = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a8590 })), roofM = patchLit(new THREE.MeshLambertMaterial({ color: 0x33486e }));
  const add = (geo, mat, y, sh = true) => { const m = new THREE.Mesh(geo, mat); m.position.y = y; m.castShadow = sh; m.receiveShadow = true; lh.add(m); return m; };
  add(new THREE.CylinderGeometry(3.3, 3.7, 1.4, 14), stone, 0.7);
  for (let i = 0; i < 5; i++) { const r0 = 2.9 - i * 0.22, r1 = r0 - 0.22; add(new THREE.CylinderGeometry(r1, r0, 2.6, 14), i % 2 ? red : white, 2.7 + i * 2.6); }
  add(new THREE.CylinderGeometry(2.7, 2.2, 0.4, 14), stone, 14.6);
  const lampMat = new THREE.MeshBasicMaterial({ color: 0x39425c });
  world.lampMat = lampMat; add(new THREE.CylinderGeometry(1.5, 1.5, 2.2, 10), lampMat, 15.9, false);
  add(new THREE.ConeGeometry(2.3, 2.2, 10), roofM, 18.1);
  const door = add(new THREE.BoxGeometry(1.3, 2.3, 0.3), patchLit(new THREE.MeshLambertMaterial({ color: 0x5b3a26 })), 2.2); door.position.set(Math.sin(0.9) * 3.05, 2.2, Math.cos(0.9) * 3.05); door.rotation.y = 0.9;
  // rotating beams (hidden until relit)
  const beamMat = new THREE.MeshBasicMaterial({ color: 0xffe2a0, transparent: true, opacity: 0.16, blending: THREE.AdditiveBlending, depthWrite: false, side: THREE.DoubleSide, fog: false });
  const beams = new THREE.Group(); beams.position.y = 15.9; beams.visible = false;
  for (const sgn of [-1, 1]) { const c = new THREE.Mesh(new THREE.ConeGeometry(7, 90, 16, 1, true), beamMat); c.rotation.z = sgn * Math.PI / 2; c.position.x = sgn * 45; beams.add(c); }
  lh.add(beams); world.beams = beams; world.lighthouse = lh; scene.add(lh);
  colliders.push({ x: lp.x, z: lp.z, r: 3.9, top: 30 });

  // ----- camp & village props -----
  const prop = (name, id, lx, lz, s, ry = 0, cr = 0) => { const p = P(id, lx, lz, -0.05); const o = placeModel(scene, assets[name], p, s, ry); if (cr) colliders.push({ x: p.x, z: p.z, r: cr, top: p.y + 6 }); return o; };
  prop('barrel', 'home', 0.9, -8.4, 5, 0, 0.7); prop('crate_A_big', 'home', 2.2, -9.2, 5, 0.4, 0.9); prop('sack', 'home', 1.2, -9.9, 5, 1); prop('flag_blue', 'home', -1.5, -16, 6, 0);
  prop('building_home_A_blue', 'main', 15, 27, 7.5, -2.2, 3.4); prop('building_home_B_blue', 'main', 22, 22, 7.5, 2.6, 3.4); prop('building_well_blue', 'main', 13, 19, 6, 0, 1.6);
  prop('building_destroyed', 'main', 23, 31, 7, 1.1, 3); prop('wheelbarrow', 'main', 10, 24, 5, 2); prop('crate_A_big', 'main', 18, 22, 5, 0.3, 0.9); prop('barrel', 'main', 19.5, 23, 5, 0, 0.7);
  // windmill: body + spinning top (the model has separate nodes for the blades)
  const wm = prop('building_windmill_blue', 'main', -14, 30, 9, 0.5, 3.2); world.windmill = wm; wm.userData.blades = [];
  wm.traverse((o) => { if (/fan/i.test(o.name)) wm.userData.blades.push(o); });

  // pack clouds drifting between islands
  for (let i = 0; i < 16; i++) {
    const c = assets[i % 2 ? 'cloud_big' : 'cloud_small'].clone(true);
    c.traverse((o) => { if (o.isMesh) { o.material = patchLit(new THREE.MeshLambertMaterial({ color: 0xffffff, emissive: 0x555a66 })); } });
    const a = R() * 6.28, d = 180 + R() * 280; c.position.set(Math.cos(a) * d, 8 + R() * 70, -60 + Math.sin(a) * d); c.scale.setScalar(16 + R() * 22); c.rotation.y = R() * 6;
    c.userData.speed = 0.4 + R() * 0.8; scene.add(c); world.decoClouds.push(c);
  }
}

export function updateWorld(dt, t, pos) {
  for (const o of world.scenery) { const f = o.userData.at; o.visible = Math.hypot(pos.x - f.cx, pos.z - f.cz) < 620 + f.R; } // past that the haze has it
  for (const c of world.decoClouds) { c.position.x += c.userData.speed * dt; if (c.position.x > 400) c.position.x = -400; c.visible = ![...ISLANDS, ...SCENERY].some((isl) => Math.hypot(c.position.x - isl.cx, c.position.z - isl.cz) < isl.R * (isl.S || 1) + 55); }
  if (((world.tick = (world.tick || 0) + 1) & 63) === 0) mowFar(pos);
  for (const gm of world.grassMeshes) { gm.visible = Math.hypot(pos.x - gm.userData.x, pos.z - gm.userData.z) < gm.userData.R + 120; if (gm.visible) thinGrass(gm, pos); }
  if ((world.tick & 7) === 0) thinTrees(pos);
  world.lake.visible = LAKE.level > -8; world.lake.position.y = MIST.y + LAKE.level;
  if (world.beams.visible) { if (world.beamLock) world.beams.rotation.y += Math.atan2(Math.sin(-world.beams.rotation.y), Math.cos(-world.beams.rotation.y)) * Math.min(1, dt); else world.beams.rotation.y += dt * 0.5; } // once it finds the next isle, the beam holds still, pointing east
}

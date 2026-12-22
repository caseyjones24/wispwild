// The Lodestar: Lodemoor's dungeon, a slate tower on an islet east of the moor with an iron star on its needle. Its stones
// and iron are Lodemoor's own (`Lode.mag`, `iron`), so they keep the moor's rules: a cool stone pulls iron within reach, a
// hot one lets go, ember heats and Tide cools, a Terra pillar pulls too. Each piece of iron here answers only to its own
// stones (`only`), so the three stages cannot steal from one another.
//   The ground: the lift. An iron slab rests at a standing stone at the foot of the tower; a socket in the first floor's
//   rim above it is hot from a fire bowl on the ground. Cool the socket (or put out its bowl), stand on the slab and heat
//   the stone it rests at: it rises to the socket, flush with the first floor.
//   The first floor: two slabs hang out of reach under the second floor. These answer only to raw stone: raise Terra on
//   the iron ring at the floor's edge and the pillar draws both in, one above the other, a stair up to the second floor.
//   They stay where it left them.
//   The second floor: the needle carries four sockets on iron arms, each higher and a quarter round from the last. Ride the
//   slab at the first and heat the socket you are at: the slab goes to the next. The third is kept hot by a fire bowl on
//   the floor below it; it must be cooled first (or from the slab when you are stuck under it).
//   The top: the garrison, the chest and the Lodestar Brooch: a golden beam stands over your next step.
// State key `lstar` ({ seen, done }).
import * as THREE from 'three';
import { Dungeon } from './dungeon.js';
import { patchLit } from './shaders.js';
import { colliders } from './world.js';
import { sfx } from './audio.js';
import { burst, glowSprite, lightBeam } from './fx.js';
import { worldOfLevel } from './atlas.js';

const F1 = 8, F2 = 15, TOP = 25.2, R1 = 7, R2 = 7.6, RT = 7.6, NEEDLE_R = 1.4, ARM_R = 7.6, DOCK_R = 9, RUNG_H = 3.4;
const v3 = new THREE.Vector3();

export class Lodestar extends Dungeon {
  constructor(G) {
    super(G, { key: 'lstar', isle: 'lstar', home: 'lode', level: 'lode', world: 'lode', short: 'Lodestar', title: 'The Lodestar', where: 'east of Lodemoor', tagline: 'Iron climbs to the star',
      mission: 'Reach the top of the Lodestar', hint: 'The Lodestar keeps the moor\'s rules: a cool stone pulls its iron, a hot one lets it go.', stone: 0x5a6272,
      prize: { name: 'The Lodestar Brooch', desc: 'A golden beam stands over your next step', color: 0xffd27a } });
    const Lo = this.Lo = G.lode, C = this.C, y0 = this.y0, lv = this.lv;
    const L = (c) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true }));
    const slateM = L(0x4a5262), darkM = L(0x2e3340), ironM = L(0x666c78), brassM = L(0xc8a050);
    // a point at (a, b) from the islet's centre: a away from Lodemoor, b to the side
    const at = (a, b, y) => new THREE.Vector3(C.x + this.dir.x * a + this.side.x * b, y, C.z + this.dir.z * a + this.side.z * b);
    const ang = (u) => Math.atan2(u.z, u.x);
    this.at = at; this.decks = [];
    const deck = (p, y, r) => { const d = { x: p.x, z: p.z, r, top: y }; this.decks.push(d); Lo.decks.push(d); return d; };

    // ----- the first floor, on four columns -----
    const f1 = this.f1 = at(-6, 0, y0 + F1); this.floor(f1, y0 + F1, R1, 0x9ac8ff); deck(f1, y0 + F1, R1);
    for (const k of [0.25, 0.75, 1.25, 1.75]) { const a = k * Math.PI, x = f1.x + Math.cos(a) * 5.2, z = f1.z + Math.sin(a) * 5.2, c = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.7, 0.9, F1 + 1, 7), slateM)); c.position.set(x, y0 + (F1 - 1) / 2, z); c.castShadow = true; colliders.push({ x, z, r: 0.85, top: y0 + F1 - 1.2 }); }

    // ----- the lift: a slab at a standing stone, a hot socket in the floor's rim above it -----
    { const away = ang(new THREE.Vector3(-this.dir.x, 0, -this.dir.z));
      const B = this.liftB = Lo.mag('lsB', at(-13.2, 0, y0 + F1 - 1.25), { socket: away, h: 0.9, hot: true, bowl: at(-15.4, -3.8, 0).sub(at(-13.2, 0, 0)) }); B.dock = at(-14.65, 0, y0 + F1 - 0.22);
      const A = this.liftA = Lo.mag('lsA', at(-16.6, 3.6, y0), { h: 3.4 }); A.dock = at(-14.65, 0, y0 + 0.38);
      this.lift = Lo.iron('lsLift', 'slab', A.dock, { held: A, only: (m) => m === A || m === B }); }

    // ----- the second floor round the needle; the needle runs up through the top to the iron star -----
    const n = this.needle = at(10.5, 0, y0); this.floor(n.clone().setY(y0 + F2), y0 + F2, R2, 0x9ac8ff); deck(n, y0 + F2, R2);
    { const h = TOP + 4.5, nd = lv(new THREE.Mesh(new THREE.CylinderGeometry(NEEDLE_R * 0.7, NEEDLE_R, h, 8), slateM)); nd.position.set(n.x, y0 + h / 2, n.z); nd.castShadow = nd.receiveShadow = true;
      colliders.push({ x: n.x, z: n.z, r: NEEDLE_R + 0.1, top: y0 + h, bottom: y0 - 2 });
      for (const y of [F2 - 0.6, TOP - 0.6]) { const b = lv(new THREE.Mesh(new THREE.CylinderGeometry(NEEDLE_R + 0.15, NEEDLE_R + 0.15, 0.5, 8), ironM)); b.position.set(n.x, y0 + y, n.z); }
      const vm = new THREE.MeshBasicMaterial({ color: 0x7ab4ff }); for (const a of [0, 2.1, 4.2]) { const v = lv(new THREE.Mesh(new THREE.BoxGeometry(0.12, h * 0.9, 0.12), vm)); v.position.set(n.x + Math.cos(a) * NEEDLE_R * 0.86, y0 + h * 0.47, n.z + Math.sin(a) * NEEDLE_R * 0.86); }
      // the star on its tip
      const star = this.star = lv(new THREE.Group()); star.position.set(n.x, y0 + h + 1.2, n.z);
      for (let k = 0; k < 4; k++) { const sp = new THREE.Mesh(new THREE.OctahedronGeometry(1, 0), k % 2 ? brassM : ironM); sp.scale.set(0.35, 2.2 - (k % 2) * 0.7, 0.35); sp.rotation.z = k * Math.PI / 4; star.add(sp); }
      const sg = glowSprite(0x9ac8ff, 6, 0.8); star.add(sg); this.starGlow = sg; }

    // ----- the stair: two slabs out of reach under the second floor, answering only to raw stone -----
    { this.mark = at(-1.2, 0, y0 + F1); const ring = lv(new THREE.Mesh(new THREE.TorusGeometry(1.5, 0.16, 6, 24), new THREE.MeshBasicMaterial({ color: 0x9ac8ff }))); ring.rotation.x = Math.PI / 2; ring.position.copy(this.mark).setY(y0 + F1 + 0.06);
      this.markGlow = glowSprite(0x9ac8ff, 2.5, 0.5); this.markGlow.position.copy(this.mark).setY(y0 + F1 + 0.4); lv(this.markGlow);
      const pil = (m) => !!m.pillar && Math.hypot(m.pillar.x - this.mark.x, m.pillar.z - this.mark.z) < 3;
      const off = (deg, y) => { const r = deg * Math.PI / 180; return at(-1.2 + Math.cos(r) * 9, Math.sin(r) * 9, y0 + F1 + y); };
      this.stair = [Lo.iron('lsS0', 'slab', off(-25, 2.4), { only: pil }), Lo.iron('lsS1', 'slab', off(25, 4.6), { only: pil })]; }

    // ----- the ladder: four sockets on iron arms round the needle, a quarter turn and a rung apart -----
    { const arm = new THREE.BoxGeometry(1, 0.45, 0.5); this.rungs = [];
      [Math.PI / 2, 0, -Math.PI / 2, Math.PI].forEach((q, i) => { const u = new THREE.Vector3(this.dir.x * Math.cos(q) + this.side.x * Math.sin(q), 0, this.dir.z * Math.cos(q) + this.side.z * Math.sin(q)), top = y0 + F2 + i * RUNG_H + (i === 3 ? TOP - F2 - 3 * RUNG_H : 0);
        const sp = new THREE.Vector3(n.x + u.x * ARM_R, top - 1.25, n.z + u.z * ARM_R), hot = i === 2;
        const m = Lo.mag('lsR' + i, sp, { socket: ang(u), h: 0.9, hot, bowl: hot ? new THREE.Vector3(-u.x * 3.4, 0, -u.z * 3.4) : false }); m.dock = new THREE.Vector3(n.x + u.x * DOCK_R, top - 0.22, n.z + u.z * DOCK_R); m.rung = i; this.rungs.push(m);
        const b = lv(new THREE.Mesh(arm, ironM)); b.scale.x = ARM_R - NEEDLE_R; b.position.set(n.x + u.x * (ARM_R + NEEDLE_R) / 2, sp.y + 0.45, n.z + u.z * (ARM_R + NEEDLE_R) / 2); b.rotation.y = -ang(u); });
      const rs = this.rungs; this.ladder = Lo.iron('lsLadder', 'slab', rs[0].dock, { held: rs[0], only: (m) => rs.includes(m) }); }

    // ----- the top: a wide floor on the needle, the chest, the beam -----
    { const T = n.clone().setY(y0 + TOP); this.floor(T, y0 + TOP, RT, 0xffd27a); deck(n, y0 + TOP, RT);
      this.makeChest(at(10.5 - 3.4, 0, y0 + TOP), 0x4a3a2a, 0xffd27a); this.beam(T.clone().setY(y0 + TOP + 6), 0x9ac8ff); }

    // the Lodestar Brooch's beam: a golden column over the next step
    { const b = this.guideBeam = lightBeam(0xffd27a, 60, 1.6); b.userData.global = true; b.visible = false; G.scene.add(b); this.guideT = 0; this.guideAt = null; }
  }

  // ----- hooks -----
  solidHit(pos) { if (!this.here()) return false; for (const d of this.decks) if (Math.hypot(pos.x - d.x, pos.z - d.z) < d.r && pos.y < d.top + 0.25 && pos.y > d.top - 0.9) return true; return false; } // a splash lands on a floor, not through it
  terraAt(t) { if (!this.here()) return false; const m = this.mark, p = this.G.player.pos; if (Math.hypot(t.x - m.x, t.z - m.z) > 1.8 || Math.abs(t.y - m.y) > 2.2 || Math.abs(p.y - m.y) > 3) return false;
    this.G.spells.stone(m.x, m.y, m.z); this.G.hintOnce('lstar-pillar', 'Raw stone: the hanging slabs answer to it.', 6); return true; }
  targets(consider) { if (!this.here()) return; const G = this.G, p = G.player.pos, m = this.mark;
    if (G.spells.kind === 'terra' && Math.hypot(m.x - p.x, m.z - p.z) < 9 && Math.abs(m.y - p.y) < 3) consider(m.clone().setY(m.y + 0.3), 0.8); }

  // ----- each frame -----
  update(dt) { this.guide(dt); super.update(dt); }
  tick(dt) {
    const G = this.G, Lo = this.Lo, p = G.player.pos, pl = G.player, y0 = this.y0, rider = Lo.rider();
    this.star.rotation.y += dt * 0.6; this.starGlow.material.opacity = 0.6 + Math.sin(this.t * 2) * 0.2; this.markGlow.material.opacity = 0.35 + Math.sin(this.t * 3) * 0.15;
    // the lift resets once you are back at its foot and it stands up at the floor with nobody on it
    { const A = this.liftA, B = this.liftB, s = this.lift, atFoot = pl.grounded && p.y < y0 + 3 && Math.hypot(p.x - A.dock.x, p.z - A.dock.z) < 12;
      if (atFoot && rider !== s && s.held !== A && !s.moving) { this.liftT = (this.liftT || 0) + dt; if (this.liftT > 3) { this.liftT = 0; A.hot = false; Lo.look(A); B.hot = true; B.bowl?.light(G, true); Lo.look(B); Lo.home(s); s.held = A; A.held = s; } } else this.liftT = 0; }
    // the ladder resets once you stand on the second floor and its slab is not at the first rung
    { const s = this.ladder, rs = this.rungs, onF2 = pl.grounded && Math.abs(p.y - (y0 + F2)) < 0.6 && Math.hypot(p.x - this.needle.x, p.z - this.needle.z) < R2;
      if (onF2 && rider !== s && s.held !== rs[0] && !s.moving) { this.ladT = (this.ladT || 0) + dt; if (this.ladT > 3) { this.ladT = 0; for (const m of rs) { m.hot = m.rung === 2; if (m.bowl && m.hot) m.bowl.light(G, true); Lo.look(m); } Lo.home(s); s.held = rs[0]; rs[0].held = s; } } else this.ladT = 0; }
    // words for each floor
    const near = (q, r, dy = 4) => Math.hypot(p.x - q.x, p.z - q.z) < r && Math.abs(p.y - q.y) < dy;
    if (near(this.lift.pos, 8, 4) && p.y < y0 + 3) G.hintOnce('lstar-lift', 'The socket above this slab is hot from the fire below it. Cool it, then stand on the slab and heat the stone it rests at.', 11);
    if (p.y > y0 + F1 - 0.5 && p.y < y0 + F1 + 2 && near(this.f1, R1 + 1, 3)) G.hintOnce('lstar-f1', 'Two slabs hang under the floor above, too far to reach. They are old iron and answer only to raw stone: see the ring at the floor\'s edge.', 11);
    if (p.y > y0 + F2 - 0.5 && near(this.needle, R2 + 2, 3)) G.hintOnce('lstar-f2', 'Ride the slab at the first arm and heat the socket you are at: it goes on to the next. One arm burns from the fire below it.', 11);
    if (rider === this.ladder && this.ladder.held === null && !this.ladder.moving && this.rungs[2].hot) G.hintOnce('lstar-stuck', 'The next arm is hot. Cool it.', 6);
  }

  // ----- the Lodestar Brooch: a golden beam over the next step, on this world -----
  guide(dt) {
    const G = this.G, b = this.guideBeam; if (!this.S.done || !G.atlas || G.cut) { b.visible = false; return; }
    if ((this.guideT -= dt) <= 0) { this.guideT = 0.5; const nx = G.atlas.next(); this.guideAt = null;
      if (nx?.at) { const lvl = G.atlas.near?.(nx.at); if (!lvl || worldOfLevel(lvl) === worldOfLevel(G.level)) this.guideAt = nx.at.clone ? nx.at.clone() : new THREE.Vector3(nx.at.x, nx.at.y, nx.at.z); } }
    const a = this.guideAt, p = G.player.pos; b.visible = !!a && Math.hypot(a.x - p.x, a.z - p.z) > 10; if (a) b.position.set(a.x, a.y, a.z);
  }
  restoreMore() { if (this.S.done) this.guideT = 0; }
  prize() { this.G.ui.hint('A golden beam now stands over your next step, wherever it is.', 7); }
}

// The hero: a real man's body in real cloth (tools/hero builds the model). The game's stock mage still runs underneath,
// unseen, because every animation is made for its skeleton; each frame the hero's bones copy its bones. The cloak is
// a small cloth of its own, five chains of six points, and the staff's crystal and the brooch take the ready wisp's colour.
import * as THREE from 'three';
import { glowSprite } from './fx.js';

const v1 = new THREE.Vector3(), v2 = new THREE.Vector3(), v3 = new THREE.Vector3(), v4 = new THREE.Vector3(), WHITE = new THREE.Color(1, 1, 1);
const q1 = new THREE.Quaternion(), q2 = new THREE.Quaternion(), q3 = new THREE.Quaternion(), FWD = new THREE.Vector3(0, 0, 1), RIGHT = new THREE.Vector3(1, 0, 0);
const COPY = ['hips', 'spine', 'chest', 'head', ...['l', 'r'].flatMap((s) => ['upperarm', 'lowerarm', 'wrist', 'hand', 'handslot', 'upperleg', 'lowerleg', 'foot', 'toes'].map((b) => `${b}.${s}`))];
const san = (n) => THREE.PropertyBinding.sanitizeNodeName(n);
export const HERO_SCALE = 1.36; // over the mage's own 0.78: a grown man, a little taller than the hooded keeper
const COLS = 5, ROWS = 6;

// A small sky for leather, metal and eyes to reflect: warm sun, blue above, meadow below.
export function heroEnv(renderer) {
  const s = new THREE.Scene(), g = new THREE.SphereGeometry(10, 32, 24), p = g.attributes.position, c = [], a = new THREE.Color();
  for (let i = 0; i < p.count; i++) { const y = p.getY(i) / 10; if (y > 0) a.setRGB(0.95, 0.88, 0.80).lerp(new THREE.Color(0.30, 0.50, 0.92), Math.pow(y, 0.55)); else a.setRGB(0.46, 0.42, 0.33).lerp(new THREE.Color(0.10, 0.11, 0.06), Math.pow(-y, 0.5)); c.push(a.r, a.g, a.b); }
  g.setAttribute('color', new THREE.Float32BufferAttribute(c, 3)); s.add(new THREE.Mesh(g, new THREE.MeshBasicMaterial({ vertexColors: true, side: THREE.BackSide })));
  const lamp = (x, y, z, r, k, col) => { const m = new THREE.Mesh(new THREE.SphereGeometry(r, 16, 12), new THREE.MeshBasicMaterial({ color: new THREE.Color(col).multiplyScalar(k) })); m.position.set(x, y, z); s.add(m); };
  lamp(5, 6, 4, 1.1, 26, 0xffe2b8); lamp(-7, 3, -4, 1.6, 3, 0xbfd8ff);
  const pm = new THREE.PMREMGenerator(renderer), t = pm.fromScene(s, 0.02, 0.1, 50).texture; pm.dispose(); return t;
}

export async function loadHeroTextures(base = 'assets/hero/') {
  const L = new THREE.TextureLoader(), T = {};
  const get = async (n, srgb, rep = 1) => { const t = await L.loadAsync(base + n); t.colorSpace = srgb ? THREE.SRGBColorSpace : THREE.NoColorSpace; t.wrapS = t.wrapT = THREE.RepeatWrapping; t.repeat.set(rep, rep); t.flipY = false; t.anisotropy = 8; T[n.split('.')[0]] = t; };
  await Promise.all([...['wool', 'linen', 'hide', 'wood'].flatMap((n) => { const r = { wool: 4, linen: 5, hide: 5, wood: 6 }[n]; return [get(n + '_d.jpg', true, r), get(n + '_n.jpg', false, r), get(n + '_r.jpg', false, r)]; }),
    get('skin_d.jpg', true), get('skin_n.jpg', false), get('trim_d.png', true, [1]), get('trim_n.png', false), get('trim_mr.png', false), get('hair.png', true), get('hair_n.png', false), get('eye.png', true), get('brow.png', true), get('lash.png', true)]);
  for (const k of ['trim_d', 'trim_n', 'trim_mr']) T[k].repeat.set(3, 1);
  return T;
}

export function heroMaterials(T, env, lite = false) {
  const P = lite ? THREE.MeshStandardMaterial : THREE.MeshPhysicalMaterial, both = THREE.DoubleSide, E = { envMap: env, envMapIntensity: 0.42, vertexColors: true };
  const cloth = (t, color, o = {}) => new P({ ...E, map: T[t + '_d'], normalMap: T[t + '_n'], roughnessMap: T[t + '_r'], roughness: 1, color, normalScale: new THREE.Vector2(1, 1), ...(lite ? {} : { sheen: 0.3, sheenRoughness: 0.6, sheenColor: new THREE.Color(o.sheen ?? color).lerp(WHITE, 0.25) }), side: o.side ?? THREE.FrontSide });
  const hide = (color, rough = 0.85) => new P({ ...E, envMapIntensity: 0.6, map: T.hide_d, normalMap: T.hide_n, roughnessMap: T.hide_r, roughness: rough, color, normalScale: new THREE.Vector2(1.3, 1.3), side: both });
  const M = {
    skin: new P({ ...E, map: T.skin_d, normalMap: T.skin_n, normalScale: new THREE.Vector2(0.55, 0.55), roughness: 0.52, envMapIntensity: 0.5, ...(lite ? {} : { sheen: 0.35, sheenRoughness: 0.5, sheenColor: new THREE.Color(0.75, 0.22, 0.12) }) }),
    eye: new P({ ...E, vertexColors: false, map: T.eye, alphaTest: 0.5, roughness: 0.06, envMapIntensity: 1.1, ...(lite ? {} : { clearcoat: 1, clearcoatRoughness: 0.03 }) }),
    brow: new THREE.MeshStandardMaterial({ map: T.brow, color: 0x6b4327, transparent: true, depthWrite: false, roughness: 0.9, polygonOffset: true, polygonOffsetFactor: -2 }),
    lash: new THREE.MeshStandardMaterial({ map: T.lash, color: 0x20140d, transparent: true, depthWrite: false, roughness: 0.9, side: both }),
    hair: new P({ ...E, map: T.hair, normalMap: T.hair_n, color: 0xa06c44, roughness: 0.46, alphaTest: 0.32, alphaToCoverage: true, side: both, envMapIntensity: 0.55, ...(lite ? {} : { anisotropy: 0.75, anisotropyRotation: Math.PI / 2 }) }),
    scalp: new THREE.MeshStandardMaterial({ ...E, color: 0x24150c, roughness: 1, side: both }),
    linen: cloth('linen', 0xd8c9a8), tunic: cloth('wool', 0x2f5a9c, { side: both, sheen: 0x4a78b8 }), trousers: cloth('wool', 0x5a4836, { side: both }),
    cloak: cloth('wool', 0x5c7888, { side: both, sheen: 0x6d8796 }), cowl: cloth('wool', 0x6a8796, { side: both, sheen: 0x6d8796 }),
    leather: hide(0xa8673a), leather_dark: hide(0x5a3520, 0.8), wood: new P({ ...E, map: T.wood_d, normalMap: T.wood_n, roughnessMap: T.wood_r, color: 0x9a7350, roughness: 0.9, normalScale: new THREE.Vector2(1.2, 1.2) }),
    metal: new P({ ...E, color: 0xd9a24e, metalness: 1, roughness: 0.34, envMapIntensity: 1.25, roughnessMap: T.hide_r, side: both }),
    trim: new P({ ...E, map: T.trim_d, normalMap: T.trim_n, roughnessMap: T.trim_mr, metalnessMap: T.trim_mr, metalness: 1, roughness: 1, envMapIntensity: 0.8, side: both }),
    crystal: new P({ envMap: env, envMapIntensity: 1.2, color: 0xffffff, emissive: 0xffffff, emissiveIntensity: 0.9, roughness: 0.08, flatShading: true }),
  };
  for (const k in M) M[k].name = 'hero_' + k; return M;
}

export class HeroLook {
  constructor(player, gltf, mats) {
    this.pl = player; const M = player.model; this.mage = {}; M.traverse((o) => { if (o.name) this.mage[o.name] = o; if (o.isMesh) o.visible = false; });
    const H = this.obj = gltf.scene; this.bones = {}; H.traverse((o) => { if (o.isBone) this.bones[o.name] = o; if (o.isMesh) { o.material = mats[o.material.name] || o.material; o.castShadow = !['brow', 'lash', 'eye'].includes(o.material.name.slice(5)); o.receiveShadow = true; o.frustumCulled = false; } });
    this.mats = mats; H.scale.setScalar(HERO_SCALE); M.add(H);
    this.pairs = COPY.map((n) => [this.mage[san(n)], this.bones[san(n)]]).filter((p) => p[0] && p[1]);
    const mh = this.mage.hips, hh = this.bones.hips; this.hipK = hh.position.y / 0.40566; this.hips = [mh, hh];
    this.staff = this.bones[san('handslot.r')]; this.top = new THREE.Vector3(0, 0.805, 0);
    this.orb = glowSprite(0xffffff, 0.6, 0.6); this.orb.userData.global = true; this.orb.frustumCulled = false; // in the world, not under the animated hand: there it came out as NaN in the bloom
    this.col = new THREE.Color(0xbfefff); this.want = new THREE.Color();
    // the cloak: points in the world, held to the chest by their first row
    const ch = this.bones.chest; H.updateMatrixWorld(true); this.ch = ch; this.cl = []; const inv = new THREE.Matrix4().copy(H.matrixWorld).invert(), hw = (o, t) => o.getWorldPosition(t).applyMatrix4(inv), cp = hw(ch, new THREE.Vector3());
    for (let c = 0; c < COLS; c++) { const col = []; for (let r = 0; r < ROWS; r++) { const b = this.bones[`cloak${c}${r}`]; col.push({ b, rest: hw(b, new THREE.Vector3()).sub(cp), p: new THREE.Vector3(), q: new THREE.Vector3() }); } for (let r = 0; r < ROWS - 1; r++) { col[r].len = col[r].rest.distanceTo(col[r + 1].rest); col[r].dir = col[r + 1].rest.clone().sub(col[r].rest).normalize(); } this.cl.push(col); }
    this.side = []; for (let r = 0; r < ROWS; r++) this.side.push(this.cl.slice(1).map((c, i) => c[r].rest.distanceTo(this.cl[i][r].rest)));
    this.fresh = true; this.wCalm = 1; this.wRun = 0; this.f1 = new THREE.Vector3(); this.f2 = new THREE.Vector3(); this.added = false; this.time = 0;
  }
  copy() {
    for (const [a, b] of this.pairs) b.quaternion.copy(a.quaternion);
    this.hips[1].position.copy(this.hips[0].position).multiplyScalar(this.hipK);
    const B = this.bones; // the mage is as wide as he is tall: bring a man's arms and feet in under him, and lift his chin
    for (const [s, k] of [['l', 1], ['r', -1]]) {
      const u = B['upperarm' + s]; q1.setFromAxisAngle(FWD, -0.46 * k * this.hang(u)); u.quaternion.premultiply(q1);
      const l = B['upperleg' + s]; q1.setFromAxisAngle(FWD, -0.1 * k); l.quaternion.premultiply(q1); B['foot' + s].quaternion.premultiply(q1.invert());
    }
    B.chest.quaternion.premultiply(q1.setFromAxisAngle(RIGHT, -0.05)); B.head.quaternion.premultiply(q1.setFromAxisAngle(RIGHT, -0.1));
  }
  hang(u) { v2.set(0, 1, 0).applyQuaternion(u.quaternion); return THREE.MathUtils.smoothstep(-v2.y, -0.1, 0.6); } // 1 while the arm hangs, 0 raised: a spell's gesture is left alone
  // The staff arm. Standing, he leans on the staff; running, he carries it low along his side. Anything else (a spell,
  // a hit, a cheer) is the animation's own. A two-bone reach: shoulder and elbow are solved, then the fist is turned.
  carry(dt) {
    const pl = this.pl, n = pl.curName, run = /^(Running|Walking)/.test(n) ? 1 : 0, calm = run || n === 'Idle' ? 1 : 0; this.wCalm += (calm - this.wCalm) * Math.min(1, dt * 12); this.wRun += (run - this.wRun) * Math.min(1, dt * 9);
    if (this.wCalm < 0.01) return; const B = this.bones, H = this.obj, S = H.getWorldScale(v4).y, W = this.wCalm, R = this.wRun; H.updateMatrixWorld(true); H.getWorldQuaternion(q3);
    const u = B.upperarmr, l = B.lowerarmr, w = B.wristr, h = B.handslotr, a = u.getWorldPosition(this.a1 ||= new THREE.Vector3()), b = l.getWorldPosition(this.a2 ||= new THREE.Vector3()), c = h.getWorldPosition(this.a3 ||= new THREE.Vector3());
    const L1 = a.distanceTo(b), L2 = b.distanceTo(c), sw = this.swing = (this.mage[san('upperleg.l')].getWorldDirection(v1).y) * R; // the arm answers the opposite leg
    const T = (this.a4 ||= new THREE.Vector3()).set(-0.36 + 0.02 * R, 0.965 - 0.08 * R, 0.27 - 0.13 * R + sw * 0.16).multiplyScalar(S).applyQuaternion(q3); H.getWorldPosition(v1); T.add(v1); const hip = B.hips.getWorldPosition(v1).y - H.getWorldPosition(v2).y; T.y += (hip - 0.925 * S) * R; T.lerpVectors(c, T, W);
    const d = v2.copy(T).sub(a), D = Math.min(d.length(), (L1 + L2) * 0.995); d.normalize(); const ca = (L1 * L1 + D * D - L2 * L2) / (2 * L1 * D), pole = v3.set(-0.55, -0.35, -1).applyQuaternion(q3); pole.addScaledVector(d, -pole.dot(d)).normalize();
    const E = (this.a5 ||= new THREE.Vector3()).copy(a).addScaledVector(d, L1 * ca).addScaledVector(pole, L1 * Math.sqrt(Math.max(0, 1 - ca * ca))); E.lerpVectors(b, E, W);
    this.aim(u, b.sub(a), E.sub(a)); H.updateMatrixWorld(true); l.getWorldPosition(b); h.getWorldPosition(c); this.aim(l, c.sub(b), T.sub(b)); H.updateMatrixWorld(true);
    h.getWorldQuaternion(q2); const now = v2.set(0, 1, 0).applyQuaternion(q2), to = v3.set(-0.02 + 0.06 * R, 1 - 0.62 * R, 0.10 + 0.86 * R).normalize().applyQuaternion(q3); to.lerpVectors(now, to, W).normalize(); this.aim(w, now, to);
  }
  aim(bone, from, to) { q1.setFromUnitVectors(this.f1.copy(from).normalize(), this.f2.copy(to).normalize()); bone.getWorldQuaternion(q2); q1.multiply(q2); bone.parent.getWorldQuaternion(q2).invert(); bone.quaternion.copy(q2.multiply(q1)); }
  cloth(dt) {
    const H = this.obj, pl = this.pl, S = H.getWorldScale(v4).y, ch = this.ch; ch.getWorldQuaternion(q1); ch.getWorldPosition(v1); const base = q1, R = this.R ||= new THREE.Vector3();
    const vel = pl.vel || R.set(0, 0, 0), h = Math.min(dt, 1 / 30) / 2, spd = Math.hypot(vel.x, vel.z), t = this.time += dt, glide = pl.gliding ? 1 : 0;
    const anchor = (n, o) => o.copy(n.rest).multiplyScalar(S).applyQuaternion(base).add(v1);
    const far = this.cl[2][0].p.distanceTo(anchor(this.cl[2][0], v2)) > 2.5; if (far) this.fresh = true;
    if (this.fresh) { for (const c of this.cl) for (const n of c) { anchor(n, n.p); n.q.copy(n.p); } this.fresh = false; }
    const legs = ['l', 'r'].map((s) => [this.bones['upperleg' + s].getWorldPosition(new THREE.Vector3()), this.bones['lowerleg' + s].getWorldPosition(new THREE.Vector3()), this.bones['foot' + s].getWorldPosition(new THREE.Vector3())]), hip = this.bones.hips.getWorldPosition(this.hp ||= new THREE.Vector3());
    const caps = [[v1, hip, 0.185], ...legs.flatMap((l) => [[l[0], l[1], 0.125], [l[1], l[2], 0.10]])];
    const fwd = this.fw ||= new THREE.Vector3(); fwd.set(0, 0, 1).applyQuaternion(H.getWorldQuaternion(q2)); const floor = pl.grounded ? pl.pos.y + 0.03 : -1e9;
    for (let sub = 0; sub < 2; sub++) {
      for (let c = 0; c < COLS; c++) for (let r = 0; r < ROWS; r++) {
        const n = this.cl[c][r]; if (r === 0) { anchor(n, n.p); n.q.copy(n.p); continue; }
        v2.copy(n.p).sub(n.q).multiplyScalar(0.972); n.q.copy(n.p); n.p.add(v2); const s = r / ROWS, gust = Math.sin(t * 2.1 + c * 0.7) * 0.7 + Math.sin(t * 5.3 + c * 1.9 + r) * 0.5 * Math.min(1, spd / 6 + glide);
        n.p.x += (-vel.x * 1.5 - fwd.x * gust) * h * h * (1 + s); n.p.y += (-15 + glide * 9 + Math.min(8, Math.max(0, -vel.y) * 0.55) + spd * 0.35) * h * h; n.p.z += (-vel.z * 1.5 - fwd.z * gust) * h * h * (1 + s);
        anchor(n, v3); n.p.lerp(v3, 0.030 * (1 - s * 0.75)); // heavy wool keeps some of its own shape
      }
      for (let it = 0; it < 3; it++) {
        for (let c = 0; c < COLS; c++) for (let r = 0; r < ROWS - 1; r++) { const a = this.cl[c][r], b = this.cl[c][r + 1]; v2.copy(b.p).sub(a.p); const d = v2.length() || 1e-4, e = (d - a.len * S) / d; if (r === 0) b.p.addScaledVector(v2, -e); else { a.p.addScaledVector(v2, e * 0.5); b.p.addScaledVector(v2, -e * 0.5); } }
        for (let r = 1; r < ROWS; r++) for (let c = 0; c < COLS - 1; c++) { const a = this.cl[c][r].p, b = this.cl[c + 1][r].p, L = this.side[r][c] * S; v2.copy(b).sub(a); const d = v2.length() || 1e-4, e = d > L ? (d - L) / d * 0.5 : d < L * 0.75 ? (d - L * 0.75) / d * 0.35 : 0; a.addScaledVector(v2, e); b.addScaledVector(v2, -e); }
        for (let c = 0; c < COLS; c++) for (let r = 1; r < ROWS; r++) {
          const p = this.cl[c][r].p; for (const [a, b, w] of caps) { v2.copy(b).sub(a); const k = Math.max(0, Math.min(1, v3.copy(p).sub(a).dot(v2) / (v2.lengthSq() || 1))); v3.copy(a).addScaledVector(v2, k); v2.copy(p).sub(v3); const d = v2.length() || 1e-4, W = w * S; if (d < W) p.addScaledVector(v2, (W - d) / d); }
          const bk = v2.copy(p).sub(hip).dot(fwd) + 0.02 * S; if (bk > 0 && c > 0 && c < COLS - 1) p.addScaledVector(fwd, -bk); const top = this.cl[c][0].p.y - (glide ? 0.02 : 0.07) * r * S; if (p.y > top) p.y = top; if (p.y < floor) p.y = floor; // it streams out behind him, never over his head
        }
      }
    }
    for (let c = 0; c < COLS; c++) { let pq = q2.copy(base); for (let r = 0; r < ROWS; r++) { const n = this.cl[c][r]; if (r < ROWS - 1) { v2.copy(n.dir).applyQuaternion(base); v3.copy(this.cl[c][r + 1].p).sub(n.p).normalize(); q3.setFromUnitVectors(v2, v3).multiply(base); } n.b.quaternion.copy(pq).invert().multiply(q3); pq = q2.copy(q3); } }
  }
  update(dt, G) {
    const pl = this.pl; if (G?.scene && !this.added) { G.scene.add(this.orb); this.added = true; }
    this.copy(); this.carry(dt); pl.model.updateMatrixWorld(true); this.cloth(dt); this.obj.updateMatrixWorld(true);
    const k = G.state?.slot1, w = k && G.wisps?.[k]; this.want.set(w ? w.color : 0xbfefff); this.col.lerp(this.want, Math.min(1, dt * 6)); // the crystal follows the first ready wisp, and flares when it casts
    const pulse = w ? w.pulse : 0, br = 0.85 + Math.sin(G.time * 3) * 0.1 + pulse * 0.8, C = this.mats.crystal; C.emissive.copy(this.col); C.color.copy(this.col).lerp(WHITE, 0.3); C.emissiveIntensity = 0.85 * br;
    this.orb.visible = pl.root.visible && pl.model.visible; this.orb.material.color.copy(this.col); this.orb.material.opacity = Math.min(1, 0.42 * br); this.orb.scale.setScalar(0.62 + pulse * 0.9); this.staff.localToWorld(this.orb.position.copy(this.top));
  }
}

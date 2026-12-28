// The hero: a short man with a red-brown beard, dressed from the cast's wardrobe (cast.js) on the stock mage's bones.
// What he wears follows how far he has come (heroStage): a patched robe tied with rope at first, a cloak of stars near
// the end. His staff is held for him: planted beside him when he stands, upright in the fist when he runs, and left to
// the animation when he casts. The flame in its crook burns in the ready wisp's colour and grows with every stage.
import * as THREE from 'three';
import { shiny } from './shaders.js';
import { glowSprite, burst } from './fx.js';
import { sfx } from './audio.js';
import { Person, HERO_STAGES, goldEnv } from './cast.js';

export const HERO_SCALE = 0.74; // a head shorter than Sable
const q1 = new THREE.Quaternion(), q2 = new THREE.Quaternion(), q3 = new THREE.Quaternion(), e1 = new THREE.Euler(), v1 = new THREE.Vector3(), v2 = new THREE.Vector3(), UNIT = new THREE.Quaternion(), WHITE = new THREE.Color(1, 1, 1);

export function heroStage(s) { // from what is awake, so an older save is dressed right at once
  if (s.sunEnd || s.sun?.given) return 5; if (s.solar) return 4; if (s.heart3) return 3;
  const n = (s.heart ? 1 : 0) + (s.heart2 ? 1 : 0) + (s.heart4 ? 1 : 0) + (s.heart5 ? 1 : 0); return n > 1 ? 2 : n;
}

// A gnarled crook, y along the shaft, the hand at 0.
export function makeStaff(color = 0xa06a3c) {
  const g = new THREE.Group(), wood = shiny({ color, roughness: 0.85 }), gold = shiny({ color: 0xd9a441, metalness: 0.55, roughness: 0.4, envMap: goldEnv(), envMapIntensity: 0.9 });
  const tube = (pts, r, n = 26) => {
    const c = new THREE.CatmullRomCurve3(pts.map((p) => new THREE.Vector3(...p))), G = new THREE.TubeGeometry(c, n, 1, 9), p = G.attributes.position, q = new THREE.Vector3(), o = new THREE.Vector3();
    for (let i = 0; i <= n; i++) { c.getPointAt(i / n, o); const k = r(i / n); for (let j = 0; j <= 9; j++) { const m = i * 10 + j; q.fromBufferAttribute(p, m).sub(o).multiplyScalar(k * (1 + 0.07 * Math.sin((j % 9) * 1.4 + i * 0.9))).add(o); p.setXYZ(m, q.x, q.y, q.z); } }
    G.computeVertexNormals(); const x = new THREE.Mesh(G, wood); x.castShadow = true; x.frustumCulled = false; g.add(x);
  };
  tube([[0, -0.86, 0], [0.012, -0.4, 0.01], [0, 0, 0], [-0.014, 0.4, 0], [0, 0.72, 0]], (t) => 0.036 + 0.014 * t + 0.006 * Math.sin(t * 24));
  tube([[0, 0.66, 0], [0.05, 0.82, 0], [0.19, 0.93, 0], [0.24, 1.11, 0], [0.13, 1.29, 0], [-0.06, 1.31, 0], [-0.17, 1.19, 0], [-0.13, 1.08, 0]], (t) => 0.052 - 0.030 * t);
  tube([[0, 0.68, 0], [-0.06, 0.78, 0.02], [-0.14, 0.85, 0.03], [-0.17, 0.95, 0.03]], (t) => 0.036 * (1 - t * 0.85), 10);
  g.userData.bands = [[0.60, 0.056], [0.66, 0.062], [-0.80, 0.045]].map(([y, r]) => { const t = new THREE.Mesh(new THREE.TorusGeometry(r, 0.016, 8, 20), gold); t.rotation.x = Math.PI / 2; t.position.y = y; t.castShadow = true; t.frustumCulled = false; g.add(t); return t; });
  // what the staff gains with each rank: gold wound up the shaft, a star on the crook, and at last a sun round the flame
  const add = (geo, tier, only, fix) => { const m = new THREE.Mesh(geo, gold); fix?.(m); m.castShadow = true; m.frustumCulled = false; m.userData.tier = [tier, only ? tier : 9]; g.add(m); g.userData.bands.push(m); };
  g.userData.bands.forEach((b) => { b.userData.tier = [2, 9]; });
  { const pts = []; for (let i = 0; i <= 60; i++) { const t = i / 60, a = t * 22; pts.push(new THREE.Vector3(Math.cos(a) * (0.052 + t * 0.012), 0.12 + t * 0.44, Math.sin(a) * (0.052 + t * 0.012))); } add(new THREE.TubeGeometry(new THREE.CatmullRomCurve3(pts), 110, 0.011, 6), 3); }
  { const sh = new THREE.Shape(); for (let i = 0; i <= 10; i++) { const a = i / 10 * 6.2832, r = i % 2 ? 0.048 : 0.115; sh[i ? 'lineTo' : 'moveTo'](Math.sin(a) * r, Math.cos(a) * r); } const st = new THREE.ExtrudeGeometry(sh, { depth: 0.025, bevelEnabled: true, bevelSize: 0.012, bevelThickness: 0.014, bevelSegments: 2 }); add(st, 4, true, (m) => m.position.set(0.05, 1.43, -0.012)); }
  add(new THREE.TorusGeometry(0.30, 0.018, 8, 48), 5, true, (m) => m.position.set(0.02, 1.08, 0)); for (let i = 0; i < 12; i++) { const a = i / 12 * 6.2832; if (Math.abs(a - 4.712) < 0.3) continue; add(new THREE.ConeGeometry(i % 2 ? 0.026 : 0.036, i % 2 ? 0.10 : 0.17, 6), 5, true, (m) => { const r = i % 2 ? 0.36 : 0.395; m.position.set(0.02 + Math.cos(a) * r, 1.08 + Math.sin(a) * r, 0); m.rotation.z = a - Math.PI / 2; }); }
  g.userData.top = new THREE.Vector3(0.02, 1.06, 0); return g;
}

// The little fire in the crook. It lives in the world and is moved to the staff each frame: a glow under the animated hand once came out as NaN in the bloom.
export class Flame {
  constructor(color = 0xffb060) {
    this.g = new THREE.Group(); this.g.userData.global = true; this.col = new THREE.Color(color); this.time = { value: 0 }; this.lean = { value: new THREE.Vector2() }; const prof = [];
    for (let i = 0; i <= 18; i++) { const t = i / 18; prof.push(new THREE.Vector2(Math.max(0.0005, Math.pow(Math.sin(Math.min(1, Math.pow(t, 0.55)) * Math.PI), 1.1) * 0.036), t * 0.15 - 0.045)); }
    const geo = new THREE.LatheGeometry(prof, 14), part = (k, a, order) => { const u = { c: { value: new THREE.Color() }, t: this.time, l: this.lean }, m = new THREE.Mesh(geo, new THREE.ShaderMaterial({ transparent: true, depthWrite: false, uniforms: u,
      vertexShader: `uniform float t; uniform vec2 l; varying vec3 vN, vV; varying float vH; void main(){ vec3 p = position * ${k.toFixed(2)}; float h = clamp((position.y + 0.045) / 0.15, 0.0, 1.0); vH = h; p.x += h * h * (0.020 * sin(h * 5.0 + t * 7.0) + l.x); p.z += h * h * (0.014 * cos(h * 6.0 + t * 5.3) + l.y); p.y *= 1.0 + 0.08 * sin(t * 11.0); vec4 q = modelViewMatrix * vec4(p, 1.0); vN = normalize(normalMatrix * normal); vV = normalize(-q.xyz); gl_Position = projectionMatrix * q; }`,
      fragmentShader: `uniform vec3 c; varying vec3 vN, vV; varying float vH; void main(){ float f = clamp(dot(normalize(vN), vV), 0.0, 1.0); gl_FragColor = vec4(c, ${a.toFixed(2)} * smoothstep(0.05, 0.55, f) * smoothstep(1.0, 0.7, vH)); }` })); m.renderOrder = order; m.frustumCulled = false; this.g.add(m); return u.c.value; };
    this.outer = part(1, 0.9, 6); this.inner = part(0.62, 0.95, 7); this.glow = glowSprite(0xffffff, 0.5, 0.25); this.glow.frustumCulled = false; this.g.add(this.glow);
  }
  update(t, s, pulse = 0) { this.time.value = t; this.outer.copy(this.col).multiplyScalar(1.5); this.inner.copy(this.col).lerp(WHITE, 0.65).multiplyScalar(1.6); this.g.scale.setScalar(s * (1 + pulse * 0.6)); this.glow.material.color.copy(this.col); this.glow.material.opacity = Math.min(1, 0.22 + pulse * 0.5); }
}

export class HeroLook {
  constructor(player) {
    this.pl = player; this.stage = 0; this.man = new Person(HERO_STAGES[0], { lit: false, rig: player.model }); this.staff = makeStaff(); this.slot = this.man.b[THREE.PropertyBinding.sanitizeNodeName('handslot.r')]; this.slot.add(this.staff);
    this.flame = new Flame(); this.col = this.flame.col; this.want = new THREE.Color(); this.lit = new THREE.Color(); this.added = false; this.w = 1; this.run = 0; this.growT = 0; this.size = 0.75; this.dress(0);
  }
  dress(n) { const L = HERO_STAGES[this.stage = n]; this.man.wear(L); const T = L.tier ?? 0; for (const b of this.staff.userData.bands) b.visible = T >= b.userData.tier[0] && T <= b.userData.tier[1]; }
  // New clothes, once the moment has passed: not in a scene, a celebration, a talk or mid-air.
  grow(dt, G) {
    const s = G.state, want = heroStage(s); if (s.stage === undefined || !this.checked) { this.checked = true; if (s.stage === undefined || s.stage > want) s.stage = want; if (this.stage !== s.stage) this.dress(s.stage); }
    if (want <= s.stage) { if (this.stage !== s.stage) this.dress(s.stage); this.growT = 0; return; }
    const quiet = !G.cut && !G.waking?.() && !G.celeb && !G.mapView && !G.ui.dialogueActive() && this.pl.grounded && !this.pl.frozen; this.growT = quiet ? this.growT + dt : 0; if (this.growT < 2.5) return;
    this.growT = 0; s.stage = want; this.dress(want); const L = HERO_STAGES[want]; sfx('wisp'); sfx('spark'); burst(v1.copy(this.pl.pos).setY(this.pl.pos.y + 1), { n: 60, color: this.col.getHex(), speed: 5, life: 0.9, size: 0.4 });
    if (Math.hypot(this.pl.vel.x, this.pl.vel.z) < 1 && this.pl.lockT <= 0) this.pl.oneShot('Cheer', 1.4); G.ui.banner('your magic has grown', L.name, L.text); G.save?.();
  }
  // Turn a bone so that it points along d (in the hero's own space: y up along his body, z the way he faces), as far as k goes.
  point(name, x, y, z, k) {
    const b = this.man.b[THREE.PropertyBinding.sanitizeNodeName(name)]; if (!b) return; this.pl.model.getWorldQuaternion(q2); v2.set(x, y, z).normalize().applyQuaternion(q2); b.parent.getWorldQuaternion(q1); q2.copy(q1).multiply(b.quaternion); v1.set(0, 1, 0).applyQuaternion(q2);
    q3.setFromUnitVectors(v1, v2).multiply(q2); b.quaternion.slerp(q1.invert().multiply(q3), k); b.updateMatrixWorld(true);
  }
  // In deep water: a crawl when he moves, treading water when he does not. The mixer has just posed him; this turns arms, legs and head on top.
  swim(dt, G) {
    const pl = this.pl, k = pl.swimK || 0, t = pl.treadK || 0; if (t < 0.01) return; this.stroke = (this.stroke || 0) + dt * (1.6 + 5.2 * k); const a = this.stroke; pl.model.updateWorldMatrix(true, true);
    for (const s of [1, -1]) { const side = s > 0 ? '.l' : '.r', p = a + (s > 0 ? 0 : Math.PI), c = Math.sin(a * 1.3) * 0.25;
      this.point('upperarm' + side, s * (0.9 - 0.55 * k), Math.cos(p) * k - 0.35 * (1 - k), -Math.sin(p) * k + (0.35 + c) * (1 - k), t); this.point('lowerarm' + side, s * (0.8 - 0.65 * k), Math.cos(p + 0.35) * k - 0.15 * (1 - k), -Math.sin(p + 0.35) * k + (0.6 - c) * (1 - k), t);
      const f = Math.sin(a * 2.2 + (s > 0 ? 0 : Math.PI)) * (0.25 + 0.1 * k); this.point('upperleg' + side, s * 0.12, -1, f, t); this.point('lowerleg' + side, s * 0.08, -1, f * 0.6 - 0.2, t); }
    this.point('head', Math.sin(a) * 0.12 * k, 1, -1.9 * k, k);
  }
  hold(dt) {
    const pl = this.pl, n = pl.curName || '', run = /^(Running|Walking)/.test(n) ? 1 : 0, calm = (run || n === 'Idle') && pl.grounded ? 1 : 0; this.w += (calm - this.w) * Math.min(1, dt * 11); this.run += (run - this.run) * Math.min(1, dt * 9);
    const S = this.staff, k = this.w, r = this.run; pl.model.updateWorldMatrix(true, true); if (k < 0.01) { S.quaternion.copy(UNIT); S.position.set(0, 0, 0); return; }
    this.slot.getWorldQuaternion(q1).invert(); pl.model.getWorldQuaternion(q2); q1.multiply(q2).multiply(q2.setFromEuler(e1.set(0.05 + 0.30 * r, 0.2, 0.10, 'YXZ'))); S.quaternion.slerpQuaternions(UNIT, q1, k);
    const h = pl.model.worldToLocal(this.slot.getWorldPosition(v1)).y; S.position.set(0, k * ((0.87 - h) * (1 - r) + 0.12 * r), 0).applyQuaternion(S.quaternion); S.updateMatrixWorld(true); // standing, its foot is on the ground
  }
  update(dt, G) {
    const pl = this.pl, F = this.flame; if (G?.scene && !this.added) { G.scene.add(F.g); this.added = true; } if (G.state && G.ui) this.grow(dt, G);
    this.man.joy += ((pl.curName === 'Cheer' ? 1 : 0) - this.man.joy) * Math.min(1, dt * 8); this.swim(dt, G); this.man.update(dt, G.ray?.riding ? 8 : Math.hypot(pl.vel.x, pl.vel.z), pl.grounded ? 0 : pl.vel.y); this.hold(dt);
    const k = G.state?.slot1, w = k && G.wisps?.[k], pulse = w ? w.pulse : 0, L = HERO_STAGES[this.stage]; this.want.set(w ? w.color : 0xffb060); this.col.lerp(this.want, Math.min(1, dt * 6)); this.size += (L.flame - this.size) * Math.min(1, dt * 2);
    F.g.visible = pl.root.visible && pl.model.visible; this.staff.localToWorld(F.g.position.copy(this.staff.userData.top)); F.lean.value.lerp(v2.set(-pl.vel.x * 0.006, -pl.vel.z * 0.006, 0), Math.min(1, dt * 6)); F.update(G.time, this.size, pulse); this.man.setGlow(this.lit.copy(this.col).addScalar(0.15)); // a Color, never a Vector3: that mix-up made NaN and a black screen, twice
  }
}

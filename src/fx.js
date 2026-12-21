// Particles (one pooled Points object) and small shared textures.
import * as THREE from 'three';

const MAX = 2600;
const pos = new Float32Array(MAX * 3), col = new Float32Array(MAX * 3), dat = new Float32Array(MAX * 2); // size, alpha
const vel = new Float32Array(MAX * 3), life = new Float32Array(MAX), maxLife = new Float32Array(MAX), grav = new Float32Array(MAX), size0 = new Float32Array(MAX), drag = new Float32Array(MAX);
let cursor = 0, points;

export function glowTexture(inner = 'rgba(255,255,255,1)', mid = 'rgba(255,255,255,.35)') {
  const c = document.createElement('canvas'); c.width = c.height = 64; const x = c.getContext('2d');
  const gr = x.createRadialGradient(32, 32, 0, 32, 32, 32); gr.addColorStop(0, inner); gr.addColorStop(0.35, mid); gr.addColorStop(1, 'rgba(255,255,255,0)');
  x.fillStyle = gr; x.fillRect(0, 0, 64, 64); const t = new THREE.CanvasTexture(c); t.colorSpace = THREE.SRGBColorSpace; return t;
}
export const GLOW = { tex: null };

export function initFx(scene) {
  GLOW.tex = glowTexture();
  const geo = new THREE.BufferGeometry();
  geo.setAttribute('position', new THREE.BufferAttribute(pos, 3)); geo.setAttribute('color', new THREE.BufferAttribute(col, 3)); geo.setAttribute('aDat', new THREE.BufferAttribute(dat, 2));
  const mat = new THREE.ShaderMaterial({
    transparent: true, depthWrite: false, fog: false,
    // premultiplied: half light added, half covering what is behind, so sparks still show against bright mist and fog
    blending: THREE.CustomBlending, blendSrc: THREE.OneFactor, blendDst: THREE.OneMinusSrcAlphaFactor, blendSrcAlpha: THREE.OneFactor, blendDstAlpha: THREE.OneMinusSrcAlphaFactor,
    uniforms: { uTex: { value: GLOW.tex }, uScale: { value: 600 } },
    vertexShader: `attribute vec2 aDat; attribute vec3 color; varying vec3 vC; varying float vA; uniform float uScale;
      void main(){ vC = color; vA = aDat.y; vec4 mv = modelViewMatrix * vec4(position,1.0); gl_Position = projectionMatrix * mv; gl_PointSize = aDat.x * uScale / max(-mv.z, 0.1); }`,
    fragmentShader: `uniform sampler2D uTex; varying vec3 vC; varying float vA; void main(){ vec4 t = texture2D(uTex, gl_PointCoord); float k = t.a * vA; gl_FragColor = vec4(vC * k * 1.15, k * 0.6); }`,
  });
  points = new THREE.Points(geo, mat); points.userData.global = true; points.frustumCulled = false; points.renderOrder = 20; scene.add(points);
  return points;
}
export function setFxScale(pxHeight) { if (points) points.material.uniforms.uScale.value = pxHeight * 0.9; }

const tc = new THREE.Color();
export function spawn(p, v, o = {}) {
  const i = cursor; cursor = (cursor + 1) % MAX;
  pos[i * 3] = p.x; pos[i * 3 + 1] = p.y; pos[i * 3 + 2] = p.z; vel[i * 3] = v.x; vel[i * 3 + 1] = v.y; vel[i * 3 + 2] = v.z;
  tc.set(o.color ?? 0xffffff); col[i * 3] = tc.r; col[i * 3 + 1] = tc.g; col[i * 3 + 2] = tc.b;
  life[i] = maxLife[i] = o.life ?? 0.8; grav[i] = o.gravity ?? 0; size0[i] = o.size ?? 0.4; drag[i] = o.drag ?? 1.5;
}
const tp = new THREE.Vector3(), tv = new THREE.Vector3();
export function burst(p, o = {}) {
  const n = o.n ?? 16, sp = o.speed ?? 4, spread = o.spread ?? 0.2;
  for (let k = 0; k < n; k++) {
    const a = Math.random() * 6.283, u = Math.random() * 2 - 1, s = Math.sqrt(1 - u * u), m = sp * (0.35 + Math.random() * 0.65);
    tv.set(Math.cos(a) * s * m, (o.flat ? Math.abs(u) * 0.25 : u) * m + (o.up ?? 0), Math.sin(a) * s * m);
    tp.set(p.x + (Math.random() - 0.5) * spread, p.y + (Math.random() - 0.5) * spread, p.z + (Math.random() - 0.5) * spread);
    spawn(tp, tv, { ...o, life: (o.life ?? 0.8) * (0.6 + Math.random() * 0.6), size: (o.size ?? 0.4) * (0.6 + Math.random() * 0.8) });
  }
}
export function updateFx(dt) {
  for (let i = 0; i < MAX; i++) {
    if (life[i] <= 0) { if (dat[i * 2 + 1] !== 0) { dat[i * 2 + 1] = 0; dat[i * 2] = 0; } continue; }
    life[i] -= dt; const d = Math.max(0, 1 - drag[i] * dt);
    vel[i * 3] *= d; vel[i * 3 + 2] *= d; vel[i * 3 + 1] = vel[i * 3 + 1] * d - grav[i] * dt;
    pos[i * 3] += vel[i * 3] * dt; pos[i * 3 + 1] += vel[i * 3 + 1] * dt; pos[i * 3 + 2] += vel[i * 3 + 2] * dt;
    const t = Math.max(0, life[i] / maxLife[i]);
    dat[i * 2] = size0[i] * (0.4 + 0.6 * t); dat[i * 2 + 1] = Math.min(1, t * 2.2);
  }
  const g = points.geometry; g.attributes.position.needsUpdate = true; g.attributes.color.needsUpdate = true; g.attributes.aDat.needsUpdate = true;
}

// A soft additive glow sprite.
export function glowSprite(color, size, opacity = 1) {
  const s = new THREE.Sprite(new THREE.SpriteMaterial({ map: GLOW.tex, color, transparent: true, opacity, blending: THREE.AdditiveBlending, depthWrite: false, fog: false }));
  s.scale.setScalar(size); return s;
}

// A spell in flight: the soft glow plus a solid bright core with a dark rim, so it reads on any background,
// bright mist included (a pure glow vanishes against a pale sky). Children scale with the sprite.
let orbGeo = null;
export function spellOrb(color, size) {
  const s = glowSprite(color, size, 1); orbGeo = orbGeo || new THREE.IcosahedronGeometry(1, 2);
  const c = new THREE.Color(color), core = new THREE.Mesh(orbGeo, new THREE.MeshBasicMaterial({ color: c.clone().lerp(new THREE.Color(0xffffff), 0.35), fog: false, toneMapped: false }));
  const rim = new THREE.Mesh(orbGeo, new THREE.MeshBasicMaterial({ color: c.clone().multiplyScalar(0.25), side: THREE.BackSide, fog: false }));
  core.scale.setScalar(0.15); rim.scale.setScalar(0.19); s.add(core, rim); return s;
}

// A beacon: a tall, soft column of light that shows where to go from across an isle (a wisp not yet befriended,
// the ferry stone, the start of a wind road). It fades toward the top and breathes slowly. Not part of the colour
// effect on purpose: it is a light, so it keeps its colour while the world sleeps.
const beaconT = { value: 0 };
export function tickBeacons(dt) { beaconT.value += dt; }
export function lightBeam(color, h = 16, r = 0.9) {
  const geo = new THREE.CylinderGeometry(r * 0.55, r, h, 16, 1, true); geo.translate(0, h / 2, 0);
  const mat = new THREE.ShaderMaterial({ transparent: true, depthWrite: false, side: THREE.DoubleSide, blending: THREE.AdditiveBlending, fog: false,
    uniforms: { uCol: { value: new THREE.Color(color) }, uT: beaconT, uA: { value: 1 } },
    vertexShader: 'varying vec2 vUv; varying vec3 vN; varying vec3 vV; void main(){ vUv = uv; vec4 w = modelViewMatrix * vec4(position, 1.0); vN = normalize(normalMatrix * normal); vV = normalize(-w.xyz); gl_Position = projectionMatrix * w; }',
    fragmentShader: `uniform vec3 uCol; uniform float uT, uA; varying vec2 vUv; varying vec3 vN; varying vec3 vV;
      void main(){ float edge = pow(abs(dot(vN, vV)), 1.5); float up = pow(1.0 - vUv.y, 1.4); float wave = 0.75 + 0.25 * sin(uT * 2.0 - vUv.y * 9.0);
        gl_FragColor = vec4(uCol * edge * up * wave * 0.55 * uA, 1.0); }` });
  const m = new THREE.Mesh(geo, mat); m.renderOrder = 18; m.frustumCulled = true; return m;
}

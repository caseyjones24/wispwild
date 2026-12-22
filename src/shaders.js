// Shared shader pieces: the "asleep world is grey, light brings colour back" effect, sky, grass, water, cloud sea.
import * as THREE from 'three';

export const MAX_LIT = 10;
// uLit[i] = (x, y, z, radius) of a sphere of restored colour. uGlobal = 0 asleep .. 1 fully awake.
export const U = {
  uLit: { value: Array.from({ length: MAX_LIT }, () => new THREE.Vector4(0, -9999, 0, 0)) },
  uGlobal: { value: 0 },
  uTime: { value: 0 },
  uPlayer: { value: new THREE.Vector3() },
  uLight: { value: 0.86 },
};

const LIT_PARS = /* glsl */`
uniform vec4 uLit[${MAX_LIT}];
uniform float uGlobal;
varying vec3 vWPos;
vec3 applyAsleep(vec3 c) {
  float lit = uGlobal;
  for (int i = 0; i < ${MAX_LIT}; i++) {
    float d = distance(vWPos, uLit[i].xyz);
    float r = uLit[i].w;
    lit = max(lit, 1.0 - smoothstep(r * 0.78, r, d));
  }
  float g = dot(c, vec3(0.299, 0.587, 0.114));
  vec3 grey = vec3(g) * vec3(0.74, 0.84, 1.06) * 0.95 + vec3(0.012, 0.016, 0.03);
  return mix(grey, c, lit);
}`;

// Yearwood's seasons: a tint the ground and grass of that isle take, spreading as a wave from the stone that turned the year.
// from/to = (r, g, b, how much); wave = (x, z, radius): inside the radius the new season shows. Only materials with uSeasonOn 1.
export const SEASON = { from: { value: new THREE.Vector4(1, 1, 1, 0) }, to: { value: new THREE.Vector4(1, 1, 1, 0) }, wave: { value: new THREE.Vector3(0, 0, 1e9) } };
const SEASON_PARS = /* glsl */`
uniform vec4 uSeaFrom, uSeaTo; uniform vec3 uSeaWave; uniform float uSeasonOn;
vec3 seasonTint(vec3 c) {
  if (uSeasonOn < 0.5) return c;
  float d = distance(vWPos.xz, uSeaWave.xy);
  vec4 s = mix(uSeaTo, uSeaFrom, smoothstep(uSeaWave.z - 10.0, uSeaWave.z, d));
  float l = dot(c, vec3(0.299, 0.587, 0.114));
  return mix(c, s.rgb * (0.62 + 0.9 * l), s.a);
}`;
export function patchSeason(mat) { // patchLit, plus the season tint (for Yearwood's ground)
  patchLit(mat); const base = mat.onBeforeCompile;
  mat.onBeforeCompile = (sh) => { base(sh); Object.assign(sh.uniforms, { uSeaFrom: SEASON.from, uSeaTo: SEASON.to, uSeaWave: SEASON.wave, uSeasonOn: { value: 1 } });
    sh.fragmentShader = sh.fragmentShader.replace('void main() {', SEASON_PARS + '\nvoid main() {').replace('#include <color_fragment>', '#include <color_fragment>\ndiffuseColor.rgb = seasonTint(diffuseColor.rgb);'); };
  mat.customProgramCacheKey = () => 'lit-season'; return mat; }

// Patch any built-in material so it fades to cool grey outside the lit spheres.
export function patchLit(mat) {
  if (mat.userData.litPatched) return mat;
  mat.userData.litPatched = true;
  mat.onBeforeCompile = (sh) => {
    sh.uniforms.uLit = U.uLit; sh.uniforms.uGlobal = U.uGlobal;
    sh.vertexShader = sh.vertexShader
      .replace('#include <common>', '#include <common>\nvarying vec3 vWPos;')
      .replace('#include <project_vertex>', `#include <project_vertex>
        { vec4 wp = vec4(transformed, 1.0);
          #ifdef USE_INSTANCING
            wp = instanceMatrix * wp;
          #endif
          vWPos = (modelMatrix * wp).xyz; }`);
    sh.fragmentShader = sh.fragmentShader
      .replace('#include <common>', '#include <common>\n' + LIT_PARS)
      .replace('#include <tonemapping_fragment>', 'gl_FragColor.rgb = applyAsleep(gl_FragColor.rgb);\n#include <tonemapping_fragment>');
  };
  mat.customProgramCacheKey = () => 'lit';
  return mat;
}
export function patchTree(root) {
  root.traverse((o) => { if (o.isMesh) { (Array.isArray(o.material) ? o.material : [o.material]).forEach(patchLit); } });
  return root;
}

// ---------- Sky ----------
export const SKY = {
  asleepTop: new THREE.Color(0x2a3350), asleepHor: new THREE.Color(0x7d8aa6),
  awakeTop: new THREE.Color(0x2f6fd6), awakeHor: new THREE.Color(0xffd9a8),
};
export function makeSky(sunDir) {
  const mat = new THREE.ShaderMaterial({
    side: THREE.BackSide, depthWrite: false, fog: false,
    uniforms: {
      uGlobal: U.uGlobal, uTime: U.uTime, uDim: { value: 1 }, uSunK: { value: 1 }, uSun: { value: sunDir.clone().normalize() },
      aTop: { value: SKY.asleepTop }, aHor: { value: SKY.asleepHor }, bTop: { value: SKY.awakeTop }, bHor: { value: SKY.awakeHor },
    },
    vertexShader: `varying vec3 vDir; void main(){ vDir = normalize(position); vec4 p = projectionMatrix * mat4(mat3(modelViewMatrix)) * vec4(position,1.0); gl_Position = p.xyww; }`,
    fragmentShader: /* glsl */`
      uniform float uGlobal, uTime, uDim, uSunK; uniform vec3 uSun, aTop, aHor, bTop, bHor; varying vec3 vDir;
      float hash(vec2 p){ return fract(sin(dot(p, vec2(127.1,311.7))) * 43758.5453); }
      void main(){
        vec3 d = normalize(vDir);
        float h = clamp(d.y, -0.25, 1.0);
        float t = pow(smoothstep(-0.12, 0.85, h), 0.55);
        vec3 a = mix(aHor, aTop, t), b = mix(bHor, bTop, t);
        // warm band near the horizon when awake
        b += vec3(1.0, 0.45, 0.25) * 0.35 * exp(-abs(h) * 7.0);
        vec3 c = mix(a, b, uGlobal);
        float s = max(dot(d, uSun), 0.0);
        vec3 sunC = mix(vec3(0.75,0.8,0.95), vec3(1.0,0.86,0.6), uGlobal);
        c += sunC * (pow(s, 600.0) * 1.2 * uSunK + pow(s, 14.0) * mix(0.18, 0.5, uGlobal) * (0.4 + 0.6 * uSunK)); // the sun's glow (the disc itself is drawn by backdrop.js)
        // faint stars while the world sleeps
        vec2 sp = floor(d.xz / max(d.y, 0.05) * 60.0);
        float st = step(0.9965, hash(sp)) * smoothstep(0.1, 0.5, d.y) * (0.5 + 0.5 * sin(uTime * 2.0 + hash(sp + 3.0) * 20.0));
        c += vec3(st) * (1.0 - uGlobal) * 0.7;
        gl_FragColor = vec4(c * uDim, 1.0);
        #include <tonemapping_fragment>
        #include <colorspace_fragment>
      }`,
  });
  const m = new THREE.Mesh(new THREE.SphereGeometry(1, 32, 16), mat);
  m.frustumCulled = false; m.renderOrder = -10;
  return m;
}

// ---------- Sea of clouds far below the islands ----------
export function makeCloudSea() {
  const mat = new THREE.ShaderMaterial({
    transparent: true, depthWrite: false, fog: false,
    uniforms: { uGlobal: U.uGlobal, uTime: U.uTime, uDim: { value: 1 }, aCol: { value: new THREE.Color(0x8792ad) }, bCol: { value: new THREE.Color(0xfff0dc) },
      aSh: { value: new THREE.Color(0x3a4563) }, bSh: { value: new THREE.Color(0xe8a98c) } },
    vertexShader: `varying vec3 vW; void main(){ vec4 w = modelMatrix * vec4(position,1.0); vW = w.xyz; gl_Position = projectionMatrix * viewMatrix * w; }`,
    fragmentShader: /* glsl */`
      uniform float uGlobal, uTime, uDim; uniform vec3 aCol, bCol, aSh, bSh; varying vec3 vW;
      float hash(vec2 p){ return fract(sin(dot(p, vec2(127.1,311.7))) * 43758.5453); }
      float noise(vec2 p){ vec2 i = floor(p), f = fract(p); f = f*f*(3.0-2.0*f);
        return mix(mix(hash(i), hash(i+vec2(1,0)), f.x), mix(hash(i+vec2(0,1)), hash(i+vec2(1,1)), f.x), f.y); }
      float fbm(vec2 p){ float v = 0.0, a = 0.5; for(int i=0;i<4;i++){ v += a*noise(p); p = p*2.03 + 7.1; a *= 0.5; } return v; }
      void main(){
        vec2 p = vW.xz * 0.012 + vec2(uTime * 0.006, uTime * 0.003);
        float n = fbm(p) * 0.65 + fbm(p * 2.7 - uTime * 0.004) * 0.35;
        float puff = smoothstep(0.32, 0.72, n);
        vec3 c = mix(mix(aSh, bSh, uGlobal), mix(aCol, bCol, uGlobal), puff);
        float dist = length(vW.xz - cameraPosition.xz);
        float a = mix(0.82, 1.0, puff) * (1.0 - smoothstep(500.0, 900.0, dist));
        gl_FragColor = vec4(c * uDim, a);
        #include <tonemapping_fragment>
        #include <colorspace_fragment>
      }`,
  });
  const m = new THREE.Mesh(new THREE.PlaneGeometry(2000, 2000).rotateX(-Math.PI / 2), mat);
  m.position.y = -55; m.renderOrder = -5;
  return m;
}

// ---------- Grass ----------
// One merged mesh. Each blade is 5 vertices; the vertex shader builds the shape and wind sway.
export function makeGrass(blades) { // blades: [{x,y,z,h,ang,r,g,b}]
  // Instanced: one five-vertex blade shared by all, and 8 floats per blade (root, angle, height, colour).
  // Seven times lighter than a copy of the blade per blade, which matters on consoles.
  const n = blades.length, inst = new Float32Array(n * 8);
  const lo = [1e9, 1e9, 1e9], hi = [-1e9, -1e9, -1e9];
  for (let i = 0; i < n; i++) {
    const b = blades[i], o = i * 8; inst[o] = b.x; inst[o + 1] = b.y; inst[o + 2] = b.z; inst[o + 3] = b.ang; inst[o + 4] = b.h; inst[o + 5] = b.r; inst[o + 6] = b.g; inst[o + 7] = b.b;
    if (b.x < lo[0]) lo[0] = b.x; if (b.y < lo[1]) lo[1] = b.y; if (b.z < lo[2]) lo[2] = b.z; if (b.x > hi[0]) hi[0] = b.x; if (b.y + b.h > hi[1]) hi[1] = b.y + b.h; if (b.z > hi[2]) hi[2] = b.z;
  }
  const geo = new THREE.InstancedBufferGeometry();
  geo.setAttribute('position', new THREE.BufferAttribute(new Float32Array([-1, 0, 0, 1, 0, 0, -0.7, 0.5, 0, 0.7, 0.5, 0, 0, 1, 0]), 3)); // x across the blade, y up it
  geo.setIndex([0, 1, 2, 1, 3, 2, 2, 3, 4]);
  const buf = new THREE.InstancedInterleavedBuffer(inst, 8);
  geo.setAttribute('aRoot', new THREE.InterleavedBufferAttribute(buf, 3, 0)); geo.setAttribute('aAH', new THREE.InterleavedBufferAttribute(buf, 2, 3)); geo.setAttribute('aCol', new THREE.InterleavedBufferAttribute(buf, 3, 5));
  geo.instanceCount = n;
  // bounds are set by hand: the level system and culling read them, and the template blade alone says nothing about where the grass is
  geo.boundingBox = new THREE.Box3(new THREE.Vector3(...lo), new THREE.Vector3(...hi)); geo.boundingSphere = geo.boundingBox.getBoundingSphere(new THREE.Sphere());
  buf.onUpload(function () { this.array = null; }); // once on the GPU the copy in memory is not needed
  const mat = new THREE.ShaderMaterial({
    side: THREE.DoubleSide, fog: true,
    uniforms: THREE.UniformsUtils.merge([THREE.UniformsLib.fog, {}]),
    vertexShader: /* glsl */`
      attribute vec3 aRoot; attribute vec2 aAH; attribute vec3 aCol;
      uniform float uTime; uniform vec3 uPlayer;
      varying vec3 vWPos; varying vec3 vCol; varying float vT;
      #include <fog_pars_vertex>
      void main(){
        float t = position.y, ang = aAH.x, h = aAH.y;
        vec3 p = aRoot;
        vec2 dir = vec2(cos(ang), sin(ang));
        p.xz += dir * position.x * 0.1 * (1.0 - t * 0.15);
        p.y += t * h;
        float sway = sin(uTime * 1.8 + p.x * 0.35 + p.z * 0.28 + ang * 3.0) * 0.16 + sin(uTime * 0.7 + p.x * 0.07 - p.z * 0.05) * 0.22;
        p.xz += vec2(0.85, 0.35) * sway * t * t * h;
        vec2 d = p.xz - uPlayer.xz; float pd = length(d);
        float push = (1.0 - smoothstep(0.2, 1.7, pd)) * t * step(abs(aRoot.y - uPlayer.y), 1.5);
        p.xz += (d / max(pd, 0.001)) * push * 0.6; p.y -= push * 0.35 * h;
        vWPos = p; vCol = aCol; vT = t;
        vec4 mvPosition = viewMatrix * vec4(p, 1.0);
        gl_Position = projectionMatrix * mvPosition;
        #include <fog_vertex>
      }`,
    fragmentShader: /* glsl */`
      varying vec3 vCol; varying float vT; uniform float uLight;
      ${LIT_PARS}
      ${SEASON_PARS}
      #include <fog_pars_fragment>
      void main(){
        vec3 c = seasonTint((vCol * mix(0.72, 1.22, vT) + vec3(0.07, 0.07, 0.0) * vT * vT) * uLight);
        gl_FragColor = vec4(applyAsleep(c), 1.0);
        #include <tonemapping_fragment>
        #include <colorspace_fragment>
        #include <fog_fragment>
      }`,
  });
  mat.uniforms.uTime = U.uTime; mat.uniforms.uPlayer = U.uPlayer; mat.uniforms.uLit = U.uLit; mat.uniforms.uGlobal = U.uGlobal; mat.uniforms.uLight = U.uLight;
  Object.assign(mat.uniforms, { uSeaFrom: SEASON.from, uSeaTo: SEASON.to, uSeaWave: SEASON.wave, uSeasonOn: { value: 0 } }); // 1 on Yearwood's grass
  const m = new THREE.Mesh(geo, mat);
  m.frustumCulled = false;
  return m;
}

// ---------- Water ----------
export function makeWater(radius) {
  const mat = new THREE.ShaderMaterial({
    transparent: true, fog: true,
    uniforms: THREE.UniformsUtils.merge([THREE.UniformsLib.fog, { uR: { value: radius } }]),
    vertexShader: `varying vec3 vWPos; varying vec2 vL;
      #include <fog_pars_vertex>
      void main(){ vL = position.xz; vec4 w = modelMatrix * vec4(position,1.0); vWPos = w.xyz; vec4 mvPosition = viewMatrix * w; gl_Position = projectionMatrix * mvPosition;
      #include <fog_vertex>
      }`,
    fragmentShader: /* glsl */`
      uniform float uTime, uR; varying vec2 vL;
      ${LIT_PARS}
      #include <fog_pars_fragment>
      float hash(vec2 p){ return fract(sin(dot(p, vec2(127.1,311.7))) * 43758.5453); }
      float noise(vec2 p){ vec2 i = floor(p), f = fract(p); f = f*f*(3.0-2.0*f);
        return mix(mix(hash(i), hash(i+vec2(1,0)), f.x), mix(hash(i+vec2(0,1)), hash(i+vec2(1,1)), f.x), f.y); }
      void main(){
        vec2 p = vWPos.xz;
        float n = noise(p * 0.9 + uTime * 0.35) + noise(p * 2.1 - uTime * 0.5) * 0.5;
        float lines = smoothstep(0.86, 0.93, fract(n * 2.2 + uTime * 0.08));
        float edge = smoothstep(uR * 0.72, uR * 0.98, length(vL));
        vec3 c = mix(vec3(0.07, 0.42, 0.55), vec3(0.25, 0.78, 0.80), edge * 0.8 + n * 0.12);
        c += vec3(0.9, 1.0, 1.0) * (lines * 0.35 + smoothstep(0.9, 1.0, edge + n * 0.12) * 0.5);
        gl_FragColor = vec4(applyAsleep(c), 0.88);
        #include <tonemapping_fragment>
        #include <colorspace_fragment>
        #include <fog_fragment>
      }`,
  });
  mat.uniforms.uTime = U.uTime; mat.uniforms.uLit = U.uLit; mat.uniforms.uGlobal = U.uGlobal;
  return new THREE.Mesh(new THREE.CircleGeometry(radius, 40).rotateX(-Math.PI / 2), mat);
}

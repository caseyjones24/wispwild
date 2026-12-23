// The charm test: the short bearded mage and Sable, sculpted by tools/hero/build/charm/sculpt.py, on the stock rig in the running game.
// Loaded into the page by charmshot.js; the game itself does not use any of this yet.
import * as THREE from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
import { heroEnv } from '/src/hero.js';
import { glowSprite } from '/src/fx.js';
import { groundAt } from '/src/world.js';
import { flame, wisp } from '/tools/hero/style.js';

// Soft toy light: shadows wrap round and stay warm on skin, and a thin sky rim lifts the shape. Cloth gets a fine weave.
function soft(mat, { wrap = 0.35, tint = [0.72, 0.78, 1.05], rim = 0.35, weave = 0 } = {}) {
  const f = (x) => Number(x).toFixed(3);
  mat.onBeforeCompile = (s) => {
    s.vertexShader = s.vertexShader.replace('#include <common>', '#include <common>\nvarying vec3 vPt;').replace('#include <begin_vertex>', '#include <begin_vertex>\nvPt = position;');
    s.fragmentShader = s.fragmentShader.replace('#include <common>', '#include <common>\nvarying vec3 vPt;').replace('#include <opaque_fragment>', /* glsl */`{
      float nv = saturate(dot(normal, normalize(vViewPosition))), up = 0.5 + 0.5 * inverseTransformDirection(normal, viewMatrix).y;
      vec3 alb = diffuseColor.rgb * (1.0 - metalnessFactor);
      outgoingLight += alb * vec3(${tint.map(f).join(',')}) * ${f(wrap)} * (0.45 + 0.55 * up);
      outgoingLight += (alb * 0.8 + 0.05) * vec3(0.8, 0.9, 1.1) * pow(1.0 - nv, 2.6) * up * ${f(rim)};
      ${weave ? `vec3 w = vPt * ${f(weave)}; outgoingLight *= 1.0 + 0.05 * sin(w.x + w.z) * sin(w.y);` : ''} }
    #include <opaque_fragment>`);
  };
  mat.customProgramCacheKey = () => `soft${wrap}${tint}${rim}${weave}`; return mat;
}
function materials(env, eyes) {
  const S = (o) => new THREE.MeshStandardMaterial({ vertexColors: true, envMap: env, envMapIntensity: 0.25, roughness: 0.9, ...o });
  return {
    cloth: soft(S({ roughness: 1, envMapIntensity: 0.1 }), { rim: 0.55 }), skin: soft(S({ roughness: 0.62 }), { wrap: 0.42, tint: [1.0, 0.80, 0.74], rim: 0.25 }),
    hair: soft(S({ roughness: 0.55 }), { wrap: 0.35, tint: [0.95, 0.8, 0.75], rim: 0.4 }), leather: soft(S({ roughness: 0.6, envMapIntensity: 0.45 }), { wrap: 0.3, tint: [0.95, 0.85, 0.85] }),
    metal: soft(S({ metalness: 0.55, roughness: 0.42, envMapIntensity: 0.9 }), { wrap: 0.35, tint: [1, 0.9, 0.7] }),
    eye: new THREE.MeshBasicMaterial({ map: eyes, transparent: true, depthWrite: false, polygonOffset: true, polygonOffsetFactor: -2 }),
  };
}
// A gnarled staff, y along the shaft, made for the rig's hand slot
function staff(env, o = {}) {
  const g = new THREE.Group(), wood = soft(new THREE.MeshStandardMaterial({ color: o.wood || 0x8a5a34, roughness: 0.85 }), { wrap: 0.3, tint: [0.95, 0.85, 0.85] }), gold = soft(new THREE.MeshStandardMaterial({ color: 0xd9a441, metalness: 0.55, roughness: 0.4, envMap: env, envMapIntensity: 0.9 }), { wrap: 0.35, tint: [1, 0.9, 0.7] });
  const tube = (pts, r, m) => { const c = new THREE.CatmullRomCurve3(pts.map((p) => new THREE.Vector3(...p))), G = new THREE.TubeGeometry(c, 80, 1, 14), p = G.attributes.position, q = new THREE.Vector3(), cc = new THREE.Vector3(); for (let i = 0; i <= 80; i++) { c.getPointAt(i / 80, cc); const k = r(i / 80); for (let j = 0; j <= 14; j++) { const n = i * 15 + j; q.fromBufferAttribute(p, n).sub(cc).multiplyScalar(k * (1 + 0.06 * Math.sin(j * 1.3 + i * 0.5))).add(cc); p.setXYZ(n, q.x, q.y, q.z); } } G.computeVertexNormals(); const x = new THREE.Mesh(G, m); x.castShadow = true; g.add(x); };
  tube([[0, -0.86, 0], [0.012, -0.4, 0.01], [0, 0, 0], [-0.014, 0.4, 0], [0, 0.72, 0]], (t) => 0.036 + 0.014 * t + 0.006 * Math.sin(t * 24), wood);
  // the head curls round the flame like a shepherd's crook
  tube([[0, 0.66, 0], [0.05, 0.82, 0], [0.19, 0.93, 0], [0.24, 1.11, 0], [0.13, 1.29, 0], [-0.06, 1.31, 0], [-0.17, 1.19, 0], [-0.13, 1.08, 0]], (t) => 0.052 - 0.030 * t, wood);
  tube([[0, 0.68, 0], [-0.06, 0.78, 0.02], [-0.14, 0.85, 0.03], [-0.17, 0.95, 0.03]], (t) => 0.036 * (1 - t * 0.85), wood);
  for (const [y, r] of [[0.60, 0.056], [0.66, 0.062], [-0.80, 0.045]]) { const t = new THREE.Mesh(new THREE.TorusGeometry(r, 0.016, 12, 32), gold); t.rotation.x = Math.PI / 2; t.position.y = y; t.castShadow = true; g.add(t); }
  g.userData.top = new THREE.Vector3(0.02, 1.06, 0); return g;
}

export async function stage(o) {
  const G = window.__G, scene = G.scene, L = new GLTFLoader(), S = new THREE.Group(); S.userData.global = true; scene.add(S); const env = heroEnv(window.__renderer);
  const eyes = await new THREE.TextureLoader().loadAsync('/T/eyes.png'); eyes.colorSpace = THREE.SRGBColorSpace; eyes.flipY = false; eyes.anisotropy = 8;
  const f = [Math.sin(o.dir), Math.cos(o.dir)], r = [-f[1], f[0]], at = (a, b, up = 0) => { const x = o.at[0] + r[0] * a + f[0] * b, z = o.at[1] + r[1] * a + f[1] * b; return new THREE.Vector3(x, groundAt(x, z) + up, z); }, face = (d) => o.dir + Math.PI + d * Math.PI / 180;
  const man = async (file, p, yaw, scale, anim, t, st) => {
    const [mage, body] = await Promise.all([L.loadAsync('/assets/models/chars/Mage.glb'), L.loadAsync('/T/' + file)]), root = new THREE.Group(), M = mage.scene; let ref; M.traverse((x) => { if (x.isSkinnedMesh && !ref) ref = x; }); M.traverse((x) => { if (x.isMesh) x.visible = false; });
    root.position.copy(p); root.rotation.y = yaw; M.scale.setScalar(scale); root.add(M); S.add(root); const mats = materials(env, eyes), list = []; body.scene.traverse((x) => x.isMesh && list.push(x));
    for (const x of list) { const m = new THREE.SkinnedMesh(x.geometry, mats[x.material.name]); m.castShadow = x.material.name !== 'eye'; m.receiveShadow = true; m.frustumCulled = false; if (x.material.name === 'eye') m.renderOrder = 3; ref.parent.add(m); m.bind(ref.skeleton, ref.bindMatrix); }
    let slot; M.traverse((x) => { if (x.name.replace('.', '') === 'handslotr') slot = x; }); const s = staff(env, st); slot.add(s); s.rotation.y = st.turn || 0;
    const mix = new THREE.AnimationMixer(M); mix.clipAction(mage.animations.find((a) => a.name === anim)).play(); mix.setTime(t); root.updateMatrixWorld(true); const q = slot.getWorldQuaternion(new THREE.Quaternion()).invert(), h = (slot.getWorldPosition(new THREE.Vector3()).y - p.y) / scale; s.quaternion.copy(q.multiply(new THREE.Quaternion().setFromEuler(new THREE.Euler(0.05, yaw + (st.turn || 0), 0.10, 'YXZ')))); s.position.set(0, 0.87 - h, 0).applyQuaternion(s.quaternion); root.updateMatrixWorld(true); return { root, s, M };
  };
  const hero = await man('hero.glb', at(...o.hero), face(o.heroYaw), 0.74 * (o.heroS || 1), o.anim || 'Idle', o.t ?? 0.4, { turn: o.turn ?? 0.2 }), sable = await man('sable.glb', at(...o.sable), face(o.sableYaw), 0.93, 'Idle', 1.1, { wood: 0x6d4a30, turn: 0.2 });
  for (const [m, c] of [[hero, 0xff9030], [sable, 0xffc060]]) { const q = flame(c, m === hero ? 1.35 : 1.2); m.s.localToWorld(q.position.copy(m.s.userData.top)); q.traverse((x) => { if (x.isPointLight) x.intensity = m === hero ? 0.7 : 0.25; }); S.add(q); const gl = glowSprite(new THREE.Color(c), 0.7, 0.22); gl.position.copy(q.position); S.add(gl); }
  const w = wisp(0xff8a2e); w.position.copy(at(...o.wisp)); w.rotation.y = face(o.wispYaw || 0); w.scale.setScalar(0.5); w.userData.t.value = 1.3; S.add(w);
  G.player.root.visible = false; for (const k of ['orb', 'scarf', 'orbCore']) if (G.player.look?.[k]) G.player.look[k].visible = false; for (const x of Object.values(G.wisps || {})) x.obj && x.obj.scale.setScalar(0.0001); if (G.keeper) G.keeper.model.visible = false;
  const c = at(...o.cam); c.y = at(0, 0).y + o.cam[2]; const l = at(...o.look); l.y = at(0, 0).y + o.look[2]; G.camView = { pos: c, at: l }; const cam = window.__camera; if (o.fov) { cam.fov = o.fov; cam.updateProjectionMatrix(); }
}

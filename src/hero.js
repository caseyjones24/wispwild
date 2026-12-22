// The hero's look, built over the stock mage model: a deep hood in place of the floppy hat (the hooded head from the
// keeper's model, which shares the rig), a midnight-and-gold recolour, a glowing scarf that trails in the wind, and a
// staff orb that shines in the colour of the wisp you have ready.
import * as THREE from 'three';
import { glowSprite } from './fx.js';

const v1 = new THREE.Vector3(), v2 = new THREE.Vector3(), v3 = new THREE.Vector3(), WHITE = new THREE.Color(1, 1, 1);

// Repaint a texture atlas pixel by pixel. `fn(h, s, l)` returns a new [h, s, l] or null to leave the pixel.
function repaint(tex, fn) {
  const img = tex.image, c = document.createElement('canvas'); c.width = img.width; c.height = img.height;
  const x = c.getContext('2d'); x.drawImage(img, 0, 0); const d = x.getImageData(0, 0, c.width, c.height), p = d.data, col = new THREE.Color(), hsl = {};
  for (let i = 0; i < p.length; i += 4) {
    col.setRGB(p[i] / 255, p[i + 1] / 255, p[i + 2] / 255); col.getHSL(hsl);
    const r = fn(hsl.h * 360, hsl.s, hsl.l); if (!r) continue;
    col.setHSL(((r[0] % 360) + 360) % 360 / 360, Math.min(1, Math.max(0, r[1])), Math.min(1, Math.max(0, r[2])));
    p[i] = col.r * 255; p[i + 1] = col.g * 255; p[i + 2] = col.b * 255;
  }
  x.putImageData(d, 0, 0);
  const t = new THREE.CanvasTexture(c); t.flipY = tex.flipY; t.colorSpace = tex.colorSpace; t.wrapS = tex.wrapS; t.wrapT = tex.wrapT; t.magFilter = tex.magFilter; t.minFilter = tex.minFilter; return t;
}
// Midnight blue for cloth that was purple, magenta or green; everything else (skin, leather, gold, the staff) stays.
const MIDNIGHT = (h, s, l) => {
  if (s < 0.18) return null;
  if (h > 235 && h < 345) return [222, Math.max(0.4, s * 0.75), l * 0.8]; // the purple coat and the magenta cape
  return null;
};
const HOOD = (h, s, l) => (s > 0.2 && h > 80 && h < 175 ? [224, 0.42, Math.min(0.42, l * 0.72)] : null); // the keeper's green hood, darker still

export class HeroLook {
  constructor(player, keeperGltf) {
    this.pl = player; const M = player.model, by = {}; M.traverse((o) => { if (o.name) by[o.name] = o; });
    const mat = by.Mage_Body.material.clone(); mat.map = repaint(mat.map, MIDNIGHT);
    M.traverse((o) => { if (o.isMesh && o.material.name === by.Mage_Body.material.name) o.material = mat; });
    by.Mage_Hat.visible = false;
    let rh = null; keeperGltf.scene.traverse((o) => { if (o.name === 'Rogue_Head_Hooded') rh = o; });
    if (rh) { // the hooded head is skinned to the same rig, so it binds straight onto the hero's skeleton
      const h = rh.clone(); h.material = rh.material.clone(); h.material.map = repaint(rh.material.map, HOOD); h.castShadow = true; h.frustumCulled = false;
      by.Mage_Head.parent.add(h); h.bind(by.Mage_Body.skeleton, by.Mage_Head.bindMatrix); by.Mage_Head.visible = false; this.hood = h;
    }
    this.head = by.head; this.chest = by.chest;
    // staff orb: a glow at the head of the staff, tinted by the ready wisp
    this.staff = by['2H_Staff']; this.orb = glowSprite(0xffffff, 0.9, 0.9); this.orbCore = glowSprite(0xffffff, 0.35, 1); // placed in the world each frame: a sprite under the animated hand bone came out as NaN in the bloom
    for (const o of [this.orb, this.orbCore]) { o.userData.global = true; o.frustumCulled = false; }
    this.col = new THREE.Color(0xbfefff); this.want = new THREE.Color();
    // scarf: two tails of a few points each, moved by gravity, your speed and a flutter, held at a fixed length
    this.tails = [-1, 1].map((sd) => ({ sd, n: 4, len: sd < 0 ? 0.12 : 0.1, p: [], q: [] }));
    const n = this.tails[0].n, verts = this.tails.length * n * 2;
    const geo = new THREE.BufferGeometry(); geo.setAttribute('position', new THREE.BufferAttribute(new Float32Array(verts * 3), 3)); geo.setAttribute('color', new THREE.BufferAttribute(new Float32Array(verts * 3), 3));
    const idx = []; this.tails.forEach((_, t) => { const o = t * n * 2; for (let i = 0; i < n - 1; i++) { const a = o + i * 2; idx.push(a, a + 1, a + 2, a + 1, a + 3, a + 2); } }); geo.setIndex(idx);
    this.scarf = new THREE.Mesh(geo, new THREE.MeshBasicMaterial({ vertexColors: true, side: THREE.DoubleSide, toneMapped: false }));
    this.scarf.frustumCulled = false; this.scarf.userData.global = true; this.added = false;
  }
  update(dt, G) {
    const pl = this.pl; if (!this.added) { G.scene.add(this.scarf, this.orb, this.orbCore); this.added = true; }
    this.scarf.visible = this.orb.visible = this.orbCore.visible = pl.root.visible;
    // orb colour follows the first ready wisp, and flares when it casts
    const k = G.state?.slot1, w = k && G.wisps?.[k]; this.want.set(w ? w.color : 0xbfefff); this.col.lerp(this.want, Math.min(1, dt * 6));
    const pulse = w ? w.pulse : 0, br = 0.75 + Math.sin(G.time * 3) * 0.1 + pulse * 0.6;
    this.orb.material.color.copy(this.col); this.orb.material.opacity = Math.min(1, 0.8 * br); this.orb.scale.setScalar(1.1 + pulse * 1.1);
    this.orbCore.material.color.copy(this.col).lerp(WHITE, 0.6); this.orbCore.scale.setScalar(0.32 + pulse * 0.25);
    pl.model.updateMatrixWorld(true); this.staff.localToWorld(this.orb.position.set(0.04, 1.12, 0)); this.orbCore.position.copy(this.orb.position);
    // scarf
    const neck = this.head.getWorldPosition(v1), yaw = pl.yaw, fx = Math.sin(yaw), fz = Math.cos(yaw), rx = fz, rz = -fx; neck.y -= 0.1; neck.x -= fx * 0.12; neck.z -= fz * 0.12;
    const vel = pl.vel, pos = this.scarf.geometry.attributes.position.array, cols = this.scarf.geometry.attributes.color.array;
    const flutter = (pl.gliding ? 2.6 : 1) * Math.min(1, 0.25 + Math.hypot(vel.x, vel.z) / 10);
    const h = Math.min(dt, 1 / 30), damp = Math.pow(0.02, h);
    this.tails.forEach((T, t) => {
      const ax = neck.x + rx * T.sd * 0.09, ay = neck.y, az = neck.z + rz * T.sd * 0.09;
      if (!T.p.length || Math.hypot(T.p[0].x - ax, T.p[0].z - az) > 4) { T.p = []; T.q = []; for (let i = 0; i < T.n; i++) { T.p.push(new THREE.Vector3(ax - fx * i * T.len, ay - i * 0.02, az - fz * i * T.len)); T.q.push(T.p[i].clone()); } }
      T.p[0].set(ax, ay, az); T.q[0].copy(T.p[0]);
      for (let i = 1; i < T.n; i++) { // verlet: keep moving, fall, and be pushed back by the air you run through
        const p = T.p[i], q = T.q[i], s = i / T.n;
        v2.copy(p).sub(q).multiplyScalar(damp); q.copy(p);
        const wave = Math.sin(G.time * 11 + i * 0.9 + t * 2) * 0.9 * flutter * s;
        p.add(v2); p.x += (-vel.x * 1.6 + rx * wave) * h * h * 18; p.z += (-vel.z * 1.6 + rz * wave) * h * h * 18; p.y += (-9 + (pl.gliding ? 6 : 0) - vel.y * 0.6) * h * h;
      }
      for (let it = 0; it < 3; it++) for (let i = 1; i < T.n; i++) { // hold each link at its length (the root does not move)
        const a = T.p[i - 1], b = T.p[i]; v2.copy(b).sub(a); const d = v2.length() || 1e-4, e = (d - T.len) / d;
        if (i === 1) b.addScaledVector(v2, -e); else { a.addScaledVector(v2, e * 0.5); b.addScaledVector(v2, -e * 0.5); }
      }
      for (let i = 1; i < T.n; i++) { const p = T.p[i], gy = pl.pos.y + 0.05; if (p.y < gy) p.y = gy; } // it trails on the ground, not through it
      const o = t * T.n * 2;
      for (let i = 0; i < T.n; i++) { // a flat strip, its width across your shoulders, narrowing to the tip
        const p = T.p[i], s = i / (T.n - 1), wd = 0.14 * (1 - s * 0.45), j = (o + i * 2) * 3;
        pos[j] = p.x - rx * wd; pos[j + 1] = p.y; pos[j + 2] = p.z - rz * wd; pos[j + 3] = p.x + rx * wd; pos[j + 4] = p.y; pos[j + 5] = p.z + rz * wd;
        v3.set(0.11, 0.16, 0.32).lerp(v2.set(this.col.r, this.col.g, this.col.b).multiplyScalar(0.4), Math.pow(s, 1.6) * 0.6); // midnight with a hint of the wisp's colour: short and quiet, so it does not pull the eye
        cols[j] = cols[j + 3] = v3.x; cols[j + 1] = cols[j + 4] = v3.y; cols[j + 2] = cols[j + 5] = v3.z;
      }
    });
    this.scarf.geometry.attributes.position.needsUpdate = true; this.scarf.geometry.attributes.color.needsUpdate = true;
  }
}

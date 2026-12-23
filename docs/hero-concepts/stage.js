// The stage: one lit plinth, one hero at a time, turned by dragging.
import { T } from './kit.js'; import { HEROES } from './heroes.js';
export const WISPS = { Ember: 0xff7a1e, Gale: 0x6fd6ff, Terra: 0x9acb3c, Tide: 0x2f74ff };
export class Stage {
  constructor(canvas, dpr) {
    const r = this.r = new T.WebGLRenderer({ canvas, antialias: true, preserveDrawingBuffer: !!dpr }); r.setPixelRatio(dpr || Math.min(devicePixelRatio, 2)); r.shadowMap.enabled = true; r.shadowMap.type = T.PCFSoftShadowMap; r.toneMapping = T.ACESFilmicToneMapping; r.toneMappingExposure = 1.0;
    const s = this.s = new T.Scene(); this.cam = new T.PerspectiveCamera(27, 1, 0.1, 60); this.cache = {}; this.yaw = 0.45; this.back = 0; this.wisp = WISPS.Ember;
    // soft studio light for the metal and glass to reflect
    const e = new T.Scene(); e.background = new T.Color(0x3a3f48); const pan = (c, k, p, w, h) => { const m = new T.Mesh(new T.PlaneGeometry(w, h), new T.MeshBasicMaterial({ color: new T.Color(c).multiplyScalar(k), side: T.DoubleSide })); m.position.set(...p); m.lookAt(0, 0, 0); e.add(m); }; pan(0xffe2b8, 9, [-5, 5, 4], 4, 4); pan(0xb8d0ff, 3, [6, 2, 2], 3, 6); pan(0xffffff, 3, [0, 7, 0], 6, 6); pan(0x6a5a48, 1, [0, -5, 0], 14, 14);
    s.environment = new T.PMREMGenerator(r).fromScene(e, 0.04).texture; s.environmentIntensity = 0.55;
    const k = this.key = new T.DirectionalLight(0xffe3bd, 3.1); k.position.set(-2.6, 4.2, 3.4); k.castShadow = true; k.shadow.mapSize.set(2048, 2048); Object.assign(k.shadow.camera, { left: -1.7, right: 1.7, top: 2.2, bottom: -1.6, near: 1, far: 12 }); k.shadow.bias = -0.0004; k.shadow.normalBias = 0.012; k.shadow.radius = 5; k.target.position.y = 0.9; s.add(k, k.target);
    const rim = new T.DirectionalLight(0xcfe0ff, 1.7); rim.position.set(3, 3.2, -4); s.add(rim); s.add(new T.HemisphereLight(0xdfe8ff, 0x6a5038, 0.5));
    this.floor = new T.Mesh(new T.CircleGeometry(30, 64).rotateX(-Math.PI / 2), new T.MeshStandardMaterial({ roughness: 1 })); this.floor.receiveShadow = true; s.add(this.floor);
    this.turn = new T.Group(); s.add(this.turn);
  }
  show(id) { const H = HEROES.find((h) => h.id === id); if (!this.cache[id]) { const f = H.make(), b = new T.Box3().setFromObject(f); f.userData.h = b.max.y; f.userData.w = Math.max(-b.min.x, b.max.x) * 2; this.cache[id] = f; } this.turn.clear(); this.fig = this.cache[id]; this.turn.add(this.fig); const c = new T.Color(H.bg); this.s.background = c.clone(); this.s.fog = new T.Fog(c, 7, 13); this.floor.material.color.copy(c).multiplyScalar(0.8); this.fig.setWisp(this.wisp); }
  setWisp(c) { this.wisp = c; this.fig?.setWisp(c); }
  draw(t, w, h, o = {}) { const r = this.r, cv = r.domElement; if (this.w !== w || this.hh !== h) { this.w = w; this.hh = h; r.setSize(w, h, false); this.cam.aspect = w / h; }
    const f = this.fig; f.tick(t); this.turn.rotation.y = this.yaw; const far = o.far ? 2.3 : 1, H = f.userData.h * 1.16 + 0.1, W = (f.userData.w * 1.1 + 0.2) / this.cam.aspect, d = Math.max(H, W) / 2 / Math.tan(13.5 * Math.PI / 180) * far + 0.4; this.s.fog.near = d + 2; this.s.fog.far = d + 11;
    this.cam.position.set(0, f.userData.h * 0.5 + d * (o.far ? 0.3 : 0.13), d); this.cam.lookAt(0, f.userData.h * (o.far ? 0.5 : 0.485), 0); this.cam.updateProjectionMatrix(); r.render(this.s, this.cam); }
}

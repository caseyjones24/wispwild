// Lark, coming after you (docs/the-story.md: "Lark is hunting you now"). She never hurries. The lights go out as she passes, and she walks
// straight at you, through anything, at the same steady pace. You can't hurt her; all you can do is be somewhere else. `G.loss.gloom` darkens
// the sky while she is about. new Stalker(G); start(pos, level, speed, caught); stop().
import * as THREE from 'three';
import { groundAt } from './world.js';
import { glowSprite, spawn, GLOW } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Actor } from './kin.js';

const v = new THREE.Vector3();
export class Stalker {
  constructor(G, pos, lv) {
    this.G = G; this.on = false; this.t = 0; const a = this.a = new Actor('lark', pos.clone(), G.scene, lv); a.model.visible = false; a.flame.g.visible = false;
    this.dark = new THREE.Sprite(new THREE.SpriteMaterial({ map: GLOW.tex, color: 0x05030c, transparent: true, opacity: 0.75, depthWrite: false })); this.dark.scale.setScalar(15); this.dark.visible = false; this.dark.renderOrder = 4; G.scene.add(this.dark);
    this.lamp = glowSprite(0xcfe2ff, 4.5, 0.9); this.lamp.visible = false; G.scene.add(this.lamp);
  }
  start(pos, lv, speed, caught) {
    const a = this.a; this.on = true; this.t = 0; this.speed = speed; this.caught = caught; this.lv = lv; a.pos.copy(pos); a.pos.y = this.floor(pos, pos.y); a.lv = lv; a.watch = false; a.ran = true; a.play('Walking_A', false, 0.9); a.model.visible = a.flame.g.visible = true; for (const o of [a.model, this.dark, this.lamp]) o.userData.level = lv; a.model.position.copy(a.pos); this.dark.visible = this.lamp.visible = true; sfx('thunder'); this.beat = 0;
  }
  stop() { this.on = false; this.G.loss.gloom = 0; this.a.model.visible = this.a.flame.g.visible = false; this.dark.visible = this.lamp.visible = false; }
  floor(q, y) { const g = groundAt(q.x, q.z, y + 6); return g > -1e8 ? g : y; }
  update(dt) {
    const G = this.G; if (!this.on) return; if (G.level !== this.lv) { this.stop(); return; } this.t += dt; const a = this.a, p = G.player.pos, dx = p.x - a.pos.x, dz = p.z - a.pos.z, d = Math.hypot(dx, dz) || 1, busy = G.ui.dialogueActive() || G.cut || G.camView; this.d = d;
    G.loss.gloom += (Math.min(0.72, 0.3 + 12 / (d + 8)) - G.loss.gloom) * Math.min(1, dt * 1.5); a.yaw = Math.atan2(dx, dz); if (!busy && this.t > 1.6) { const s = this.speed * dt; a.pos.x += dx / d * s; a.pos.z += dz / d * s; } const y = this.floor(a.pos, a.pos.y); a.pos.y += (y - a.pos.y) * Math.min(1, dt * 7);
    a.update(dt, G); this.dark.position.copy(a.pos).y += 1.6; this.lamp.position.set(a.pos.x + Math.cos(a.yaw) * 0.5, a.pos.y + 1.05, a.pos.z - Math.sin(a.yaw) * 0.5); this.lamp.scale.setScalar(4.5 + Math.sin(this.t * 3) * 0.3);
    if (Math.random() < dt * 26) spawn(v.set(a.pos.x + (Math.random() - 0.5) * 5, a.pos.y + 0.3, a.pos.z + (Math.random() - 0.5) * 5), { x: 0, y: 1.6, z: 0 }, { color: 0x3a2a70, life: 1.4, size: 1 });
    if ((this.beat -= dt) <= 0) { this.beat = Math.max(0.55, Math.min(1.6, d / 14)); rumble(0.25, 0, 90); sfx('thud', Math.max(0.1, 0.7 - d / 40)); } // the nearer she is, the quicker
    if (d < 2.1 && Math.abs(p.y - a.pos.y) < 4 && !busy && !G.peace) this.caught(this);
  }
}

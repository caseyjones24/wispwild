// The player: movement feel lives here. Run, variable jump, glide, dodge / air-dash.
import * as THREE from 'three';
import { groundAt, rampAt, colliders, distToEdge, inWater, lakeAt } from './world.js';
import { burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { HeroLook, HERO_SCALE } from './hero.js';

const SPRINT = 1.5; // how much faster a sprint is than a run
const LONG_V = 15.5, LONG_UP = 9.5, KICK_UP = 12.6, KICK_OUT = 8.5, POUND_V = 40, POUND_R = 3.4; // long jump, wall kick, ground pound
const RUN = 8.4, GLIDE_SPEED = 11, JUMP_V = 13.4, G_UP = 31, G_DOWN = 44, GLIDE_SINK = 2.3, DODGE_V = 18;
const v3 = new THREE.Vector3(), v3t = new THREE.Vector3();

export class Player {
  constructor(gltf) {
    this.root = new THREE.Group();
    this.model = gltf.scene; this.model.scale.setScalar(HERO_SCALE); this.root.add(this.model);
    this.mixer = new THREE.AnimationMixer(this.model); this.actions = {};
    for (const c of gltf.animations) this.actions[c.name] = this.mixer.clipAction(c);
    this.cur = null; this.play('Idle', 0);
    // glide sail: a glowing crescent over the head
    const sail = new THREE.Mesh(new THREE.TorusGeometry(1.25, 0.09, 6, 20, Math.PI), new THREE.MeshBasicMaterial({ color: 0xaaf2ff, transparent: true, opacity: 0.85, blending: THREE.AdditiveBlending, depthWrite: false }));
    sail.position.y = 1.75; sail.scale.set(1, 0.55, 1); sail.visible = false; this.root.add(sail); this.sail = sail;
    const membrane = new THREE.Mesh(new THREE.CircleGeometry(1.22, 20, 0, Math.PI), new THREE.MeshBasicMaterial({ color: 0x7fe6ff, transparent: true, opacity: 0.22, blending: THREE.AdditiveBlending, depthWrite: false, side: THREE.DoubleSide }));
    sail.add(membrane);
    this.look = new HeroLook(this); // the man himself, on the mage's bones

    this.pos = this.root.position; this.vel = new THREE.Vector3(); this.yaw = Math.PI; this.grounded = false;
    this.coyote = 0; this.jumpBuf = 0; this.gliding = false; this.dodgeT = 0; this.dodgeCd = 0; this.airDodged = false; this.airDodges = 0; this.iframes = 0;
    this.hp = 3; this.maxHp = 3; this.canGlide = false; this.lastSafe = new THREE.Vector3(); this.safeT = 0; this.lockT = 0; this.stepT = 0;
    this.standingOn = null; this.frozen = false; this.gustJumped = false; this.lift = 0; this.wading = false; this.hurtT = 0; this.landT = 0; this.airT = 0;
  }
  play(name, fade = 0.15, once = false, speed = 1) {
    const a = this.actions[name]; if (!a || this.cur === a) { if (a) a.timeScale = speed; return; }
    a.reset(); a.timeScale = speed; a.setLoop(once ? THREE.LoopOnce : THREE.LoopRepeat, Infinity); a.clampWhenFinished = once;
    if (this.cur) a.crossFadeFrom(this.cur, fade, false); a.play(); this.cur = a; this.curName = name;
  }
  // Short one-off animation (cast, hit) that blocks the idle/run choice for a moment.
  oneShot(name, time, speed = 1) { this.play(name, 0.08, true, speed); this.lockT = time; }
  facing() { return v3.set(Math.sin(this.yaw), 0, Math.cos(this.yaw)); }
  teleport(p, yaw) { this.pos.copy(p); this.vel.set(0, 0, 0); if (yaw !== undefined) this.yaw = yaw; this.grounded = false; this.lastSafe.copy(p); }

  floorAt(x, z, y, G) {
    let gy = Math.max(groundAt(x, z, y), rampAt(x, z, y)), on = null;
    for (const p of G.platforms) {
      if (!p.solid) continue; const dx = x - p.x, dz = z - p.z;
      if (dx * dx + dz * dz < p.r * p.r && p.top <= y + 0.7 + Math.max(0, p.vy || 0) * 0.05 && p.top > gy) { gy = p.top; on = p; }
    }
    return { gy, on };
  }

  // sitting on Loft the skyray: the ray moves us; we only pose and animate
  ridePose(dt, G, roll = 0, pitch = 0) {
    this.iframes -= dt; this.lockT -= dt; this.hurtT -= dt; this.gliding = false; this.sail.visible = false;
    this.root.rotation.y = this.yaw; this.model.rotation.x = -pitch * 0.8; this.model.rotation.z = -roll; this.model.position.set(0, -0.5, 0); this.swimming = false; this.swimK = this.treadK = 0; this.model.scale.setScalar(HERO_SCALE);
    if (this.lockT <= 0) this.play('Sit_Chair_Idle', 0.2);
    this.model.visible = !(this.iframes > 0 && this.hurtT > 0 && Math.floor(G.time * 20) % 2 === 0);
    this.mixer.update(dt); this.look?.update(dt, G);
  }

  // hanging on a liana (Swaybough): the liana moves us; we lean along the rope, arms up
  hangPose(dt, G, pitch = 0, roll = 0, anim = 'Jump_Idle') {
    this.iframes -= dt; this.lockT -= dt; this.hurtT -= dt; this.dodgeCd -= dt; this.gliding = false; this.sail.visible = false; this.grounded = false; this.standingOn = null;
    this.root.rotation.y = this.yaw; this.model.rotation.set(pitch, 0, roll); this.model.position.set(0, 0, 0); this.swimming = false; this.swimK = this.treadK = 0; this.model.scale.setScalar(HERO_SCALE);
    if (this.lockT <= 0) this.play(anim, 0.15);
    this.model.visible = !(this.iframes > 0 && this.hurtT > 0 && Math.floor(G.time * 20) % 2 === 0);
    this.mixer.update(dt); this.look?.update(dt, G);
  }
  touchWall(nx, nz, r) { if (!this.grounded && r > 0.35 && this.vel.y < 6) { this.wallN = { x: nx, z: nz }; this.wallT = 0.2; this.longJ = false; } } // something you can kick off
  poundLand(G, gy) { // the shockwave: throws foes (and breaks shells), and anything listening for a heavy landing hears it
    const p = this.pos, R = POUND_R * (G.charms?.on('anvil') ? 2 : 1); this.pound = 0; this.landT = 0.25; this.dodgeCd = 0.3; sfx('land'); sfx('dodge'); rumble(0.8, 0.5, 140); G.shake(0.4); // the Anvil Charm: twice as wide
    burst(v3.set(p.x, gy + 0.1, p.z), { n: 26, color: 0xf3ead0, speed: 7, life: 0.5, size: 0.45, flat: true });
    if (G.kilnMitts) { G.spells.fireAt(v3.set(p.x, gy + 0.6, p.z), 2.6, 1); burst(v3.set(p.x, gy + 0.2, p.z), { n: 30, color: 0xff7a2a, speed: 6, life: 0.6, size: 0.6, flat: true }); } /* the Kiln Mitts: the ground round you catches */
    if (G.charms?.on('lodec')) for (const g of G.gloomlings) { if (g.dead) continue; const dx = p.x - g.pos.x, dz = p.z - g.pos.z, d = Math.hypot(dx, dz); if (d < 10 && d > R * 0.6 && Math.abs(g.pos.y - gy) < 3) { const k = (d - R * 0.5) / d; burst(v3.set(g.pos.x, g.pos.y + 0.8, g.pos.z), { n: 8, color: 0x9ac8ff, speed: 3, life: 0.4, size: 0.35 }); g.pos.x += dx * k; g.pos.z += dz * k; } } // the Lode Charm: drawn in first
    for (const g of G.gloomlings) if (!g.dead && Math.hypot(g.pos.x - p.x, g.pos.z - p.z) < R && Math.abs(g.pos.y - gy) < 2.5) { g.damage(2, p, G, 10, true); }
    { const b = G.fight?.boss; if (b && Math.hypot(b.centre().x - p.x, b.centre().z - p.z) < R + b.wide * 0.6 && !b.open) b.struck(2, v3t.copy(b.centre())); }
    if (G.charms?.on('floe')) for (const g of G.gloomlings) { if (g.dead || g.boss) continue; if (Math.hypot(p.x - g.pos.x, p.z - g.pos.z) < R * 1.8 && Math.abs(g.pos.y - gy) < 3) g.freeze(G); } /* the Floe Charm: whatever the blast left standing freezes */
    for (const m of [G.quests, G.home, G.missions, ...(G.extras || [])]) m?.pound?.(p, R);
  }
  update(dt, input, camYaw, G) {
    const p = this.pos, v = this.vel;
    this.model.position.y = 0; this.model.rotation.z = 0;
    this.iframes -= dt; this.dodgeCd -= dt; this.lockT -= dt; this.hurtT -= dt; this.landT -= dt; this.hopWin = (this.hopWin || 0) - dt;
    let mx = input.moveX, my = input.moveY;
    if (this.frozen) { mx = my = 0; }
    const mag = Math.min(1, Math.hypot(mx, my));
    const fx = -Math.sin(camYaw), fz = -Math.cos(camYaw), rx = Math.cos(camYaw), rz = -Math.sin(camYaw);
    let wx = fx * -my + rx * mx, wz = fz * -my + rz * mx; const wl = Math.hypot(wx, wz); if (wl > 0.001) { wx /= wl; wz /= wl; }

    // ride moving platforms
    if (this.standingOn && this.standingOn.solid) { p.x += (this.standingOn.vx || 0) * dt; p.z += (this.standingOn.vz || 0) * dt; }

    // --- dodge / air dash ---
    if (!this.frozen && input.pressed.dodge && !this.grounded && wl < 0.001 && !this.pound && this.airT > 0.1) { // ground pound: dodge in the air with the stick let go
      this.pound = 1; this.poundT = 0.16; this.longJ = false; v.set(0, 0, 0); this.oneShot('Jump_Idle', 0.2, 1); sfx('dodge'); input.pressed.dodge = false;
    }
    if (this.pound) { this.poundT -= dt; v.x = v.z = 0; v.y = this.poundT > 0 ? 0 : -POUND_V; }
    if (!this.frozen && input.pressed.dodge && this.dodgeCd <= 0 && (this.grounded || (this.airDodges || 0) < (G.sash ? 2 : 1))) { // the Tumbler's Sash: two in the air
      const dx = wl > 0.001 ? wx : Math.sin(this.yaw), dzz = wl > 0.001 ? wz : Math.cos(this.yaw);
      v.x = dx * DODGE_V * (G.dodgeMul || 1); v.z = dzz * DODGE_V * (G.dodgeMul || 1); if (!this.grounded) { v.y = Math.max(v.y, 3.5); this.airDodged = true; this.airDodges = (this.airDodges || 0) + 1; }
      if (G.charms?.on('daub')) G.charms.decoy(p); /* the Daub Charm leaves a clay double */
      this.yaw = Math.atan2(dx, dzz); this.dodgeT = 0.3; this.dodgeCd = !this.grounded && G.sash ? 0.32 : 0.65; this.iframes = Math.max(this.iframes, 0.38);
      this.oneShot('Dodge_Forward', 0.34, 1.5); sfx('dodge'); burst(p.clone().setY(p.y + 0.6), { n: 10, color: 0xcfe8ff, speed: 3, life: 0.4, size: 0.35 }); this.bowled = new Set();
    }
    if (this.dodgeT > 0 && G.charms?.on('wild') && (this.trailT = (this.trailT || 0) - dt) <= 0) { this.trailT = 0.07; v3t.set(p.x, p.y + 0.5, p.z); G.spells.fireAt(v3t, 0.9, 1); spawn(v3t, { x: 0, y: 3, z: 0 }, { color: 0xff7a2a, life: 0.6, size: 0.6 }); } // the Wildfire Charm: the dodge leaves fire behind it
    if (this.dodgeT > 0 && G.charms?.on('tumble')) for (const g of G.gloomlings) if (!g.dead && !this.bowled?.has(g) && Math.hypot(g.pos.x - p.x, g.pos.z - p.z) < 1.9 && Math.abs(g.pos.y - p.y) < 1.8) { this.bowled?.add(g); g.damage(1, p, G, 9, true); } // the Tumble Charm
    this.dodgeT -= dt;

    // --- sprint: click the left stick (or Ctrl) to run faster; it lasts until you stop moving ---
    if (!this.frozen && input.pressed?.run && mag > 0.2) { this.sprint = !this.sprint; if (this.sprint) { sfx('dodge'); burst(v3.set(p.x, p.y + 0.2, p.z), { n: 10, color: 0xf3ead0, speed: 3, life: 0.35, size: 0.35, flat: true }); } }
    if (mag < 0.2) this.stillT = (this.stillT || 0) + dt; else this.stillT = 0; if (this.stillT > 0.25 || this.frozen) this.sprint = false; this.sprintT = this.sprint ? (this.sprintT || 0) + dt : 0; /* the Skater's Blades: a sprint gathers speed */

    // --- horizontal movement ---
    if (this.flingV > 0) this.flingV = this.grounded ? 0 : Math.max(0, this.flingV - dt * 0.6); // a liana's let-go keeps its speed for a while
    const maxSp0 = this.longJ ? LONG_V * (G.longMul || 1) : (this.gliding ? GLIDE_SPEED * (G.glideSpeedMul || 1) : RUN * (G.runMul || 1) * (G.glimRun || 1) * (this.sprint && this.grounded ? SPRINT * (G.sprintMul || 1) * (1 + (G.blades ? Math.min(1, Math.max(0, (this.sprintT || 0) - 1) / 1.5) * 0.25 : 0)) : this.sprint ? 1.2 : 1)) * (this.swimming ? 0.8 : this.wading ? 0.6 : 1) * (G.sandMul || 1) * (G.slowMul || 1) * (G.fight?.busy && this.grounded ? 0.28 : 1);
    const maxSp = this.flingV > 0 && !this.grounded ? Math.max(maxSp0, this.flingV) : maxSp0;
    if (this.cannonT > 0 && !this.grounded) this.cannonT -= dt; // a catapult throw flies true: no steering until you land
    if (this.dodgeT <= 0 && !this.pound && !(this.cannonT > 0 && !this.grounded)) {
      const acc = this.grounded ? 70 * (G.slipK ?? 1) /* Glissmere's ice */ : this.longJ ? 7 : this.flingV > 0 ? 10 : (this.gliding ? 30 : 26);
      const tx = wx * mag * maxSp, tz = wz * mag * maxSp;
      const ddx = tx - v.x, ddz = tz - v.z, dl = Math.hypot(ddx, ddz), stepA = (mag > 0.01 || this.grounded ? acc : this.flingV > 0 ? 1.5 : 6) * dt;
      if (dl <= stepA) { v.x = tx; v.z = tz; } else { v.x += ddx / dl * stepA; v.z += ddz / dl * stepA; }
      if (mag > 0.05 && !G.fight?.busy) { let d = Math.atan2(wx, wz) - this.yaw; d = Math.atan2(Math.sin(d), Math.cos(d)); this.yaw += d * Math.min(1, dt * (this.grounded ? 16 : 9)); }
    }

    G.fight?.step(dt, this, input);

    // --- jump ---
    if (!this.frozen && input.pressed.jump) this.jumpBuf = 0.13;
    this.jumpBuf -= dt; this.coyote -= dt;
    this.wallT -= dt;
    if (this.jumpBuf > 0 && this.coyote > 0 && this.dodgeT > 0 && this.grounded) { // long jump: jump out of a dodge
      const dx = Math.sin(this.yaw), dz = Math.cos(this.yaw); v.x = dx * LONG_V * (G.longMul || 1); v.z = dz * LONG_V * (G.longMul || 1); v.y = LONG_UP; this.dodgeT = 0; this.longJ = true; this.launched = true;
      this.jumpBuf = 0; this.coyote = 0; this.grounded = false; this.standingOn = null; this.play('Jump_Idle', 0.05, true, 1); this.lockT = 0.3; sfx('jump'); sfx('dodge');
      burst(p, { n: 14, color: 0xfff3d0, speed: 3.5, life: 0.4, size: 0.34, flat: true });
    }
    else if (this.jumpBuf > 0 && !this.grounded && this.wallT > 0 && this.coyote <= 0 && !this.frozen && !this.pound) { // wall kick: jump just as you touch a wall in the air
      const n = this.wallN; v.x = n.x * KICK_OUT; v.z = n.z * KICK_OUT; v.y = KICK_UP * (G.kickMul || 1); this.yaw = Math.atan2(n.x, n.z); /* the Ramshorn Gloves */ this.wallT = 0; this.jumpBuf = 0; this.longJ = false;
      this.airDodged = false; this.airDodges = 0; this.launched = true; this.kickT = 0.28; this.clingT = 0; this.play('Jump_Start', 0.05, true, 1.8); this.lockT = 0.16; sfx('jump'); rumble(0.2, 0.2, 60);
      burst(v3.set(p.x - n.x * 0.4, p.y + 1, p.z - n.z * 0.4), { n: 10, color: 0xf3ead0, speed: 3, life: 0.35, size: 0.3 });
    }
    else if (this.jumpBuf > 0 && this.coyote > 0) {
      const ch = this.chainN = G.slippers && this.hopWin > 0 ? Math.min(2, (this.chainN || 0) + 1) : 0; this.jumped = true; // the Dancer's Slippers: a jump just as you land from one goes higher, twice
      v.y = JUMP_V * (G.glimJump || 1) * (G.charms?.on('crown') ? 1.12 : 1) * (1 + ch * 0.18); this.jumpBuf = 0; this.coyote = 0; this.grounded = false; this.standingOn = null; /* the Crown Charm: a higher jump */
      if (ch) { burst(v3.set(p.x, p.y + 0.2, p.z), { n: 10 + ch * 8, color: 0xffd070, speed: 3 + ch, life: 0.45, size: 0.34, flat: true }); sfx('chime'); }
      this.play('Jump_Start', 0.05, true, 1.6); this.lockT = 0.16; sfx('jump'); burst(p, { n: 8, color: 0xfff3d0, speed: 2.5, life: 0.35, size: 0.3, flat: true });
    }
    else if (this.jumpBuf > 0 && !this.grounded && !this.pound && (this.airJumps ?? (this.canDouble ? 1 : 0)) > (this.jumpsUsed || 0) && this.coyote <= 0 && this.airT > 0.08 && !this.frozen) { // feather step: a second jump in mid-air
      v.y = 11.8; this.jumpBuf = 0; this.doubled = true; this.jumpsUsed = (this.jumpsUsed || 0) + 1; this.launched = false; this.gliding = false; this.play('Jump_Start', 0.05, true, 1.8); this.lockT = 0.14; sfx('jump'); sfx('pop');
      burst(p, { n: 16, color: 0xfff0c8, speed: 4, life: 0.45, size: 0.35, flat: true });
    }
    if (!input.held.jump && v.y > 0 && !this.grounded && this.lift <= 0 && !this.launched) v.y -= v.y * Math.min(1, dt * 9); // short hop when released early

    // --- gravity, glide, updrafts ---
    const wasGliding = this.gliding;
    this.gliding = !this.grounded && this.canGlide && input.held.jump && v.y < 1 && this.dodgeT <= 0 && !this.frozen && this.airT > 0.12 && !this.pound && !this.longJ && !(this.cannonT > 0);
    if (this.gliding && !wasGliding) sfx('glide');
    if (!this.grounded) {
      this.airT += dt;
      if (this.gliding && v.y <= -GLIDE_SINK * (G.glideMul || 1)) v.y += (-GLIDE_SINK * (G.glideMul || 1) - v.y) * Math.min(1, dt * 12); // the sail catches the air
      else if (!this.pound) v.y -= (v.y > 0 ? G_UP : G_DOWN) * (G.gravK || 1) * dt; // lighter on the moon
      if (this.lift > 0) { v.y += (this.lift - v.y) * Math.min(1, dt * 6); }
      if (v.y < -45) v.y = -45;
      if (v.y < 0) this.launched = false;
    }
    this.lift = 0; // re-set each frame by anything that lifts (firewhirl, burning brambles)

    // --- integrate ---
    p.x += v.x * dt; p.z += v.z * dt; p.y += v.y * dt;

    G.fight?.stomp(this);

    // --- obstacles ---
    for (const c of colliders) {
      if (p.y > c.top || c.camOnly || p.y < (c.bottom ?? -1e9)) continue; const dx = p.x - c.x, dz = p.z - c.z, rr = c.r + 0.45, d2 = dx * dx + dz * dz;
      if (d2 < rr * rr && d2 > 1e-6) { const d = Math.sqrt(d2); p.x = c.x + dx / d * rr; p.z = c.z + dz / d * rr; this.touchWall(dx / d, dz / d, c.r); }
    }
    for (const c of G.platforms) { // sides of pillars
      if (!c.solid || p.y > c.top - 0.45 || p.y < (c.bottom ?? -1e9)) continue; const dx = p.x - c.x, dz = p.z - c.z, rr = c.r + 0.4, d2 = dx * dx + dz * dz;
      if (d2 < rr * rr && d2 > 1e-6) { const d = Math.sqrt(d2); p.x = c.x + dx / d * rr; p.z = c.z + dz / d * rr; this.touchWall(dx / d, dz / d, c.r); }
    }
    // the Bark Bracers: cling to what you jump against, sliding slowly; a jump kicks off it any time while you cling
    if (this.grounded) this.clingT = 0;
    else if (G.bracers && this.wallT > 0.15 && v.y < -1.5 && (this.clingT || 0) < 1.4 && !this.pound && !this.gliding) { v.y = -1.5; this.clingT = (this.clingT || 0) + dt; this.wallT = 0.2; if (Math.random() < dt * 12) spawn(p, { x: 0, y: 1, z: 0 }, { color: 0xc8b090, life: 0.4, size: 0.25 }); }

    // --- ground ---
    const { gy, on } = this.floorAt(p.x, p.z, p.y, G);
    const wasGrounded = this.grounded;
    if (v.y <= 0 && on && on.bounce && p.y <= gy + 0.001) { // leaf pads throw you back up
      p.y = gy; v.y = on.bounce; if (on.fling) { v.y *= on.fling.up || 1; v.x = on.fling.x; v.z = on.fling.z; this.longJ = true; this.yaw = Math.atan2(on.fling.x, on.fling.z); } // a tilted cap throws you sideways too
      this.doubled = false; this.jumpsUsed = 0; this.grounded = false; this.standingOn = null; this.launched = true; this.airDodged = false; this.airDodges = 0; this.gustJumped = false; this.airT = 0.2; this.coyote = 0;
      on.bounceT = 0.35; sfx('pop'); burst(v3.set(p.x, gy + 0.1, p.z), { n: 10, color: 0x9be87a, speed: 3, life: 0.4, size: 0.3, flat: true });
    } else
    if (v.y <= 0 && (p.y <= gy + 0.001 || (wasGrounded && p.y - gy < 0.55))) {
      if (!wasGrounded) { this.hopWin = this.jumped ? 0.22 : 0; this.jumped = false;
        const hard = v.y < -16; if (this.airT > 0.25) { sfx('land'); burst(v3.set(p.x, gy + 0.1, p.z), { n: hard ? 16 : 8, color: 0xf3ead0, speed: hard ? 4 : 2.4, life: 0.4, size: 0.34, flat: true }); if (hard) { rumble(0.5, 0.3, 90); G.shake(0.25); } this.landT = 0.12; }
      }
      if (this.pound) { this.poundLand(G, gy); this.spring = !!G.springcap; }
      this.longJ = false;
      p.y = gy; v.y = 0; this.grounded = true; this.coyote = 0.12; this.steamHop = false; this.airDodged = false; this.airDodges = 0; this.doubled = false; this.jumpsUsed = 0; this.gustJumped = false; this.standingOn = on; this.airT = 0; this.launched = false; this.cannonT = 0;
      if (on && on.vy) p.y = on.top;
      if (this.spring) { this.spring = false; v.y = 15; this.grounded = false; this.standingOn = null; this.launched = true; sfx('pop'); } // the Springcap
    } else { if (wasGrounded) this.airT = 0; this.grounded = false; this.standingOn = null; }
    this.wading = this.grounded && inWater(p.x, p.z, p.y);
    { const was = this.swimming, w = this.wading && !this.standingOn ? lakeAt(p.x, p.z) : null; this.swimming = this.grounded && (!!this.standingOn?.swim || !!w && w.depth > 1.1); // too deep to stand: he swims (the pose is in hero.js)
      if (this.swimming && !was && !wasGrounded && w) { sfx('splash'); burst(v3.set(p.x, w.y, p.z), { n: 30, color: 0xe4faff, speed: 6, life: 0.7, size: 0.5, up: 4 }); } }

    // remember the last safe spot (for falling off)
    if (this.grounded && !this.standingOn && (this.safeT -= dt) <= 0 && distToEdge(p.x, p.z) > 2.2) { this.safeT = 0.4; this.lastSafe.copy(p); }

    // --- look & animation ---
    this.root.rotation.y = this.yaw;
    const sp = Math.hypot(v.x, v.z);
    const tilt = this.gliding ? 0.5 : 0; this.model.rotation.x += (tilt - this.model.rotation.x) * Math.min(1, dt * 8);
    this.sail.visible = this.gliding; if (this.gliding) { this.sail.rotation.x = -1.1; this.sail.scale.x = 1 + Math.sin(G.time * 9) * 0.04; if (Math.random() < 0.5) spawn(v3.set(p.x + (Math.random() - 0.5) * 2, p.y + 1.6, p.z + (Math.random() - 0.5) * 2), { x: 0, y: 0.5, z: 0 }, { color: 0x9fefff, life: 0.5, size: 0.22 }); }
    const sq = this.landT > 0 ? 1 - this.landT * 1.6 : 1; this.model.scale.set(HERO_SCALE / Math.sqrt(sq), HERO_SCALE * sq, HERO_SCALE / Math.sqrt(sq));
    if (this.lockT <= 0) {
      if (this.grounded) {
        if (sp > 0.6) { if (this.sprint && sp > RUN && Math.random() < dt * 14) spawn(v3.set(p.x - Math.sin(this.yaw) * 0.5, p.y + 0.1, p.z - Math.cos(this.yaw) * 0.5), { x: 0, y: 0.6, z: 0 }, { color: G.blades && this.sprintT > 2.5 ? 0xbfe4f6 : 0xe8dcc0, life: 0.45, size: 0.35 }); this.play(this.sprint ? 'Running_B' : 'Running_A', 0.12, false, 0.75 + Math.min(sp, RUN * 1.1) / RUN * 0.55); if ((this.stepT -= dt * sp) <= 0) { this.stepT = 2.6; sfx('step'); if (this.wading) burst(p, { n: 5, color: 0xbff4ff, speed: 2, life: 0.4, size: 0.3, flat: true, up: 1 }); else spawn(v3.set(p.x, p.y + 0.1, p.z), { x: 0, y: 0.6, z: 0 }, { color: 0xd8cfb8, life: 0.35, size: 0.3 }); } }
        else this.play('Idle', 0.2);
      } else this.play('Jump_Idle', 0.15, false, this.gliding ? 0.5 : 1);
    }
    if (this.swimming && this.lockT <= 0) this.play('Jump_Idle', 0.2, false, 0.6);
    { const go = this.swimming && sp > 1 && this.lockT <= 0 ? 1 : 0; this.swimK = (this.swimK || 0) + (go - (this.swimK || 0)) * Math.min(1, dt * 7); this.treadK = (this.treadK || 0) + ((this.swimming && this.lockT <= 0 ? 1 : 0) - (this.treadK || 0)) * Math.min(1, dt * 9); if (!this.grounded) this.swimK = this.treadK = 0;
      const k = this.swimK, lie = 1.1 * k; if (k > 0.01) this.model.rotation.x = lie; this.model.position.z = -1.0 * Math.sin(lie); if (this.treadK > 0.01) this.model.position.y = this.treadK * Math.sin(G.time * 2.6) * 0.06 + 0.66 * k; // lying in the water, his middle stays where he is
      if (k > 0.5 && (this.wakeT = (this.wakeT || 0) - dt * sp) <= 0) { this.wakeT = 3.4; sfx('splash', 0.35); burst(v3.set(p.x + Math.sin(this.yaw) * 0.9, p.y + 0.8, p.z + Math.cos(this.yaw) * 0.9), { n: 7, color: 0xe4faff, speed: 2.2, life: 0.45, size: 0.32, up: 1.5 }); } }
    this.model.visible = !(this.iframes > 0 && this.hurtT > 0 && Math.floor(G.time * 20) % 2 === 0);
    this.mixer.update(dt); this.look?.update(dt, G);
  }

  hurt(from, G) {
    if (this.iframes > 0 || this.frozen) return false;
    if (G.charms?.on('halo') && G.time - (G.haloT ?? -99) > 30) { G.haloT = G.time; this.iframes = 1.1; sfx('chime'); burst(v3.set(this.pos.x, this.pos.y + 1, this.pos.z), { n: 30, color: 0xb8a8ff, speed: 6, life: 0.5, size: 0.4, flat: true }); G.ui.hint('The Halo Charm turned the blow aside.', 2.5); return false; } // Halo Charm
    if (G.glim?.shield()) { this.iframes = 1.4; const dx = this.pos.x - from.x, dz = this.pos.z - from.z, d = Math.hypot(dx, dz) || 1; this.vel.set(dx / d * 9, 6, dz / d * 9); this.grounded = false; this.dodgeT = 0.14; return false; } // Duskmoor: some of your lights are knocked out of you instead
    this.hp -= 1; this.iframes = 1.1; this.hurtT = 1.1; sfx('hurt'); rumble(0.9, 0.6, 200); G.shake(0.5);
    const dx = this.pos.x - from.x, dz = this.pos.z - from.z, d = Math.hypot(dx, dz) || 1;
    if (!G.charms?.on('horn')) { this.vel.x = dx / d * 11; this.vel.z = dz / d * 11; this.vel.y = 7; this.grounded = false; this.dodgeT = 0.18; } // the Horn Charm: blows never knock you back
    this.oneShot('Hit_A', 0.3); burst(v3.set(this.pos.x, this.pos.y + 1, this.pos.z), { n: 14, color: 0xff6a7a, speed: 5, life: 0.5, size: 0.4 });
    return true;
  }
}

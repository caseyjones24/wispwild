// The player: how he moves lives here. Run, jump, glide, dodge, long jump, wall kick, ground pound. The numbers are the browser game's.
#if !WISP_GAME // the small first version; the full game does this another way
using System.Collections.Generic;
using UnityEngine;

namespace Wisp {
  public class Player {
    const float Sprint = 1.5f, LongV = 15.5f, LongUp = 9.5f, KickUp = 12.6f, KickOut = 8.5f, PoundV = 40, PoundR = 3.4f, Run = 8.4f, GlideSpeed = 11, JumpV = 13.4f, GUp = 31, GDown = 44, GlideSink = 2.3f, DodgeV = 18, Scale = 0.74f;
    public Vector3 pos, vel, lastSafe; public float yaw = Mathf.PI, lift, iframes, hurtT, lockT, airT; public bool grounded, frozen, canGlide, launched, gustJumped, gliding, wading; public int hp = 3, maxHp = 3; public Plat on;
    readonly Transform root; public readonly Person man; readonly Model sail; public readonly Flame flame;
    float coyote, jumpBuf, dodgeT, dodgeCd, safeT, stepT, landT, poundT, stillT, wallT, tilt, w = 1, run, size = 0.75f; bool airDodged, pound, sprint, longJ; Vector2 wallN; Vector2 lean;

    public Player() { root = new GameObject("hero").transform; man = new Person("hero", true); man.m.t.SetParent(root, false); man.m.t.localPosition = Vector3.zero; man.anim.Play("Idle", 0); sail = Model.Make("sail", false); sail.t.SetParent(root, false); sail.On = false; flame = new Flame(0xffb060); }
    public void OneShot(string name, float time, float speed = 1) { if (man.anim.Name == name) man.anim.Again(); man.anim.Play(name, 0.08f, true, speed); lockT = time; }
    public Vector3 Facing => new Vector3(Mathf.Sin(yaw), 0, Mathf.Cos(yaw)); public Vector3 Chest => pos + Vector3.up;
    public void Teleport(Vector3 p, float? y = null) { pos = lastSafe = p; vel = Vector3.zero; if (y.HasValue) yaw = y.Value; grounded = false; pound = longJ = false; on = null; }
    static float K(float dt, float r) => Mathf.Min(1, dt * r);
    void Touch(float nx, float nz, float r) { if (!grounded && r > 0.35f && vel.y < 6) { wallN = new Vector2(nx, nz); wallT = 0.2f; longJ = false; } }

    void PoundLand(float gy) { pound = false; landT = 0.25f; dodgeCd = 0.3f; Sound.Play("land"); Sound.Play("dodge"); G.pad.Rumble(0.8f, 0.5f, 140); G.Shake(0.4f); Fx.Burst(new Vector3(pos.x, gy + 0.1f, pos.z), 26, 0xf3ead0, 7, 0.5f, 0.45f, true);
      foreach (var g in G.glooms) if (!g.dead && World.Flat(g.pos, pos) < PoundR && Mathf.Abs(g.pos.y - gy) < 2.5f) g.Damage(1, pos, 10); }

    public void Tick(float dt, Pad inp, float camYaw) {
      iframes -= dt; dodgeCd -= dt; lockT -= dt; hurtT -= dt; landT -= dt; Vector2 mv = frozen ? Vector2.zero : inp.move; float mag = Mathf.Min(1, mv.magnitude), sn = Mathf.Sin(camYaw), cs = Mathf.Cos(camYaw), wx = sn * mv.y + cs * mv.x, wz = cs * mv.y - sn * mv.x, wl = World.Hyp(wx, wz); if (wl > 0.001f) { wx /= wl; wz /= wl; }
      if (on != null && on.solid) { pos.x += on.vx * dt; pos.z += on.vz * dt; }

      // dodge, dash, and the pound: a dodge in the air with the stick let go
      if (!frozen && inp.Pressed("dodge") && !grounded && wl < 0.001f && !pound && airT > 0.1f) { pound = true; poundT = 0.16f; longJ = false; vel = Vector3.zero; OneShot("Jump_Idle", 0.2f); Sound.Play("dodge"); inp.Eat("dodge"); }
      if (pound) { poundT -= dt; vel.x = vel.z = 0; vel.y = poundT > 0 ? 0 : -PoundV; }
      if (!frozen && !pound && inp.Pressed("dodge") && dodgeCd <= 0 && (grounded || !airDodged)) { float dx = wl > 0.001f ? wx : Mathf.Sin(yaw), dz = wl > 0.001f ? wz : Mathf.Cos(yaw); vel.x = dx * DodgeV; vel.z = dz * DodgeV; if (!grounded) { vel.y = Mathf.Max(vel.y, 3.5f); airDodged = true; }
        yaw = Mathf.Atan2(dx, dz); dodgeT = 0.3f; dodgeCd = 0.65f; iframes = Mathf.Max(iframes, 0.38f); OneShot("Dodge_Forward", 0.34f, 1.5f); Sound.Play("dodge"); Fx.Burst(pos + Vector3.up * 0.6f, 10, 0xcfe8ff, 3, 0.4f, 0.35f); }
      dodgeT -= dt;
      if (!frozen && inp.Pressed("run") && mag > 0.2f) { sprint = !sprint; if (sprint) { Sound.Play("dodge"); Fx.Burst(pos + Vector3.up * 0.2f, 10, 0xf3ead0, 3, 0.35f, 0.35f, true); } } stillT = mag < 0.2f ? stillT + dt : 0; if (stillT > 0.25f || frozen) sprint = false;

      float maxSp = (longJ ? LongV : gliding ? GlideSpeed : Run * (sprint && grounded ? Sprint : sprint ? 1.2f : 1)) * (wading ? 0.6f : 1);
      if (dodgeT <= 0 && !pound) { float acc = grounded ? 70 : longJ ? 7 : gliding ? 30 : 26, tx = wx * mag * maxSp, tz = wz * mag * maxSp, ddx = tx - vel.x, ddz = tz - vel.z, dl = World.Hyp(ddx, ddz), st = (mag > 0.01f || grounded ? acc : 6) * dt; if (dl <= st) { vel.x = tx; vel.z = tz; } else { vel.x += ddx / dl * st; vel.z += ddz / dl * st; }
        if (mag > 0.05f) yaw += Mathf.DeltaAngle(yaw * Mathf.Rad2Deg, Mathf.Atan2(wx, wz) * Mathf.Rad2Deg) * Mathf.Deg2Rad * K(dt, grounded ? 16 : 9); }

      // jumps
      if (!frozen && inp.Pressed("jump")) jumpBuf = 0.13f; jumpBuf -= dt; coyote -= dt; wallT -= dt;
      if (jumpBuf > 0 && coyote > 0 && dodgeT > 0 && grounded) { float dx = Mathf.Sin(yaw), dz = Mathf.Cos(yaw); vel = new Vector3(dx * LongV, LongUp, dz * LongV); dodgeT = 0; longJ = launched = true; jumpBuf = coyote = 0; grounded = false; on = null; man.anim.Play("Jump_Idle", 0.05f, true); lockT = 0.3f; Sound.Play("jump"); Sound.Play("dodge"); Fx.Burst(pos, 14, 0xfff3d0, 3.5f, 0.4f, 0.34f, true); }
      else if (jumpBuf > 0 && !grounded && wallT > 0 && coyote <= 0 && !frozen && !pound) { vel = new Vector3(wallN.x * KickOut, KickUp, wallN.y * KickOut); yaw = Mathf.Atan2(wallN.x, wallN.y); wallT = jumpBuf = 0; longJ = airDodged = false; launched = true; man.anim.Play("Jump_Start", 0.05f, true, 1.8f); lockT = 0.16f; Sound.Play("jump"); G.pad.Rumble(0.2f, 0.2f, 60); Fx.Burst(new Vector3(pos.x - wallN.x * 0.4f, pos.y + 1, pos.z - wallN.y * 0.4f), 10, 0xf3ead0, 3, 0.35f, 0.3f); }
      else if (jumpBuf > 0 && coyote > 0) { vel.y = JumpV; jumpBuf = coyote = 0; grounded = false; on = null; man.anim.Play("Jump_Start", 0.05f, true, 1.6f); lockT = 0.16f; Sound.Play("jump"); Fx.Burst(pos, 8, 0xfff3d0, 2.5f, 0.35f, 0.3f, true); }
      if (!inp.Held("jump") && vel.y > 0 && !grounded && lift <= 0 && !launched) vel.y -= vel.y * K(dt, 9); // let go early for a short hop

      bool was = gliding; gliding = !grounded && canGlide && inp.Held("jump") && vel.y < 1 && dodgeT <= 0 && !frozen && airT > 0.12f && !pound && !longJ; if (gliding && !was) Sound.Play("glide");
      if (!grounded) { airT += dt; if (gliding && vel.y <= -GlideSink) vel.y += (-GlideSink - vel.y) * K(dt, 12); else if (!pound) vel.y -= (vel.y > 0 ? GUp : GDown) * dt; if (lift > 0) vel.y += (lift - vel.y) * K(dt, 6); vel.y = Mathf.Max(-45, vel.y); if (vel.y < 0) launched = false; }
      lift = 0; pos += vel * dt; // lift is set again each frame by whatever lifts

      foreach (var c in World.Cols) { if (pos.y > c.top || c.camOnly || pos.y < c.bottom) continue; Push(c.x, c.z, c.r, 0.45f); }
      foreach (var c in World.Plats) { if (!c.solid || pos.y > c.top - 0.45f || pos.y < c.bottom) continue; Push(c.x, c.z, c.r, 0.4f); }

      float gy = World.FloorAt(pos.x, pos.z, pos.y, out var fl); bool wasG = grounded;
      if (vel.y <= 0 && fl != null && fl.bounce > 0 && pos.y <= gy + 0.001f) { pos.y = gy; vel.y = fl.bounce; pound = grounded = airDodged = gustJumped = false; on = null; launched = true; airT = 0.2f; coyote = 0; fl.bounceT = 0.35f; Sound.Play("pop"); Fx.Burst(new Vector3(pos.x, gy + 0.1f, pos.z), 10, 0x9be87a, 3, 0.4f, 0.3f, true); }
      else if (vel.y <= 0 && (pos.y <= gy + 0.001f || wasG && pos.y - gy < 0.55f)) {
        if (!wasG) { bool hard = vel.y < -16; if (airT > 0.25f) { Sound.Play("land"); Fx.Burst(new Vector3(pos.x, gy + 0.1f, pos.z), hard ? 16 : 8, 0xf3ead0, hard ? 4 : 2.4f, 0.4f, 0.34f, true); if (hard) { G.pad.Rumble(0.5f, 0.3f, 90); G.Shake(0.25f); } landT = 0.12f; } }
        if (pound) PoundLand(gy); longJ = airDodged = gustJumped = launched = false; pos.y = gy; vel.y = 0; grounded = true; coyote = 0.12f; on = fl; airT = 0; }
      else { if (wasG) airT = 0; grounded = false; on = null; }
      wading = grounded && World.InWater(pos.x, pos.z, pos.y);
      if (grounded && on == null && (safeT -= dt) <= 0 && World.EdgeDist(pos.x, pos.z) > 2.2f) { safeT = 0.4f; lastSafe = pos; }
      Show(dt); }

    void Push(float x, float z, float r, float me) { float dx = pos.x - x, dz = pos.z - z, rr = r + me, d2 = dx * dx + dz * dz; if (d2 >= rr * rr || d2 < 1e-6f) return; float d = Mathf.Sqrt(d2); pos.x = x + dx / d * rr; pos.z = z + dz / d * rr; Touch(dx / d, dz / d, r); }

    void Show(float dt) { float sp = World.Hyp(vel.x, vel.z); var A = man.anim; root.position = Space3.U(pos); root.rotation = Space3.Yaw(yaw); tilt += ((gliding ? 0.5f : 0) - tilt) * K(dt, 8); man.m.t.localRotation = Space3.Eul(tilt, 0, 0);
      sail.On = gliding; if (gliding) { sail.t.localPosition = new Vector3(0, 1.75f, 0); sail.t.localRotation = Space3.Eul(-1.1f, 0, 0); sail.t.localScale = new Vector3(1 + Mathf.Sin(G.time * 9) * 0.04f, 0.55f, 1); if (Random.value < 30 * dt) Fx.Spawn(pos + new Vector3(Fx.S(), 1.6f, Fx.S()), Vector3.up * 0.5f, 0x9fefff, 0.5f, 0.22f); }
      float sq = landT > 0 ? 1 - landT * 1.6f : 1; man.m.t.localScale = new Vector3(Scale / Mathf.Sqrt(sq), Scale * sq, Scale / Mathf.Sqrt(sq));
      if (lockT <= 0) { if (!grounded) A.Play("Jump_Idle", 0.15f, false, gliding ? 0.5f : 1); else if (sp <= 0.6f) A.Play("Idle", 0.2f);
        else { if (sprint && sp > Run && Random.value < dt * 14) Fx.Spawn(pos + new Vector3(-Mathf.Sin(yaw) * 0.5f, 0.1f, -Mathf.Cos(yaw) * 0.5f), Vector3.up * 0.6f, 0xe8dcc0, 0.45f, 0.35f); A.Play(sprint ? "Running_B" : "Running_A", 0.12f, false, 0.75f + Mathf.Min(sp, Run * 1.1f) / Run * 0.55f);
          if ((stepT -= dt * sp) <= 0) { stepT = 2.6f; Sound.Play("step"); if (wading) Fx.Burst(pos, 5, 0xbff4ff, 2, 0.4f, 0.3f, true, 1); else Fx.Spawn(pos + Vector3.up * 0.1f, Vector3.up * 0.6f, 0xd8cfb8, 0.35f, 0.3f); } } }
      bool seen = !(iframes > 0 && hurtT > 0 && (int)(G.time * 20) % 2 == 0); man.m.On = seen; flame.m.On = seen; A.Tick(dt);
      man.joy += ((A.Name == "Cheer" ? 1 : 0) - man.joy) * K(dt, 8); man.Tick(dt, sp, grounded ? 0 : vel.y); bool rn = A.Name.StartsWith("Running"), calm = (rn || A.Name == "Idle") && grounded; w += ((calm ? 1 : 0) - w) * K(dt, 11); run += ((rn ? 1 : 0) - run) * K(dt, 9); man.Hold(w, run);
      var wi = G.Slot1; flame.col = Color.Lerp(flame.col, wi != null ? wi.color : Mats.Hex(0xffb060), K(dt, 6)); lean = Vector2.Lerp(lean, new Vector2(-vel.x * 0.006f, -vel.z * 0.006f), K(dt, 6)); flame.Lean = lean; flame.m.t.position = man.Top; flame.Tick(size, wi != null ? wi.pulse : 0); man.Glow(flame.col + new Color(0.15f, 0.15f, 0.15f)); }

    public bool Hurt(Vector3 from) { if (iframes > 0 || frozen) return false; hp--; iframes = hurtT = 1.1f; Sound.Play("hurt"); G.pad.Rumble(0.9f, 0.6f, 200); G.Shake(0.5f); float dx = pos.x - from.x, dz = pos.z - from.z, d = World.Hyp(dx, dz); if (d < 0.01f) d = 1; vel = new Vector3(dx / d * 11, 7, dz / d * 11); grounded = false; dodgeT = 0.18f; OneShot("Hit_A", 0.3f); Fx.Burst(Chest, 14, 0xff6a7a, 5, 0.5f, 0.4f); return true; }
  }
}
#endif

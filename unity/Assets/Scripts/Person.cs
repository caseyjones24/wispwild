// The people: eyes that blink and look about, a cloak and a hood's point that swing, a staff with a flame on it.
#if !WISP_GAME // the small first version; the full game does this another way
using UnityEngine;

namespace Wisp {
  public class Person {
    public readonly Model m; public readonly Anim anim; public readonly Transform slot, staff; public float joy, sw = 1; readonly Transform cape, cape2, tip; readonly Quaternion rCape, rCape2, rTip; readonly Material eye, body; readonly float lidY; readonly Vector4 lid;
    float t = Random.value * 9, blink = 1 + Random.value * 3, gzT, a, v, s, sv; Vector2 gz, gaze;
    public Person(string prefab, bool always) { m = Model.Make(prefab); anim = new Anim(m); cape = m["cape"]; cape2 = m["cape2"]; tip = m["tip"]; rCape = cape.localRotation; rCape2 = cape2.localRotation; rTip = tip.localRotation; staff = m["staff"]; slot = staff.parent; eye = m.Own("eyes"); body = m.Own("body"); lid = eye.GetVector("_Lid"); lidY = lid.y; if (always) { eye.SetFloat("_Always", 1); body.SetFloat("_Always", 1); } }
    // Call after the clip. fwd and up: how fast they move.
    public void Tick(float dt, float fwd = 0, float up = 0) {
      t += dt; blink -= dt; if (blink < -0.15f) blink = Random.value < 0.15f ? 0.12f : 2 + Random.value * 3.5f; eye.SetFloat("_Open", blink < 0 ? Mathf.Min(1, Mathf.Abs(blink + 0.075f) / 0.075f) : 1); eye.SetVector("_Lid", new Vector4(lid.x, lidY - joy * 0.2f, lid.z, 0));
      if ((gzT -= dt) < 0) { gzT = 0.8f + Random.value * 2.6f; gz = Random.value < 0.55f ? Vector2.zero : new Vector2((Random.value - 0.5f) * 0.24f, (Random.value - 0.5f) * 0.10f); } gaze = Vector2.Lerp(gaze, gz, Mathf.Min(1, dt * 16)); eye.SetVector("_Gaze", gaze);
      float h = Mathf.Min(dt, 1 / 30f), want = Mathf.Min(1.05f, Mathf.Max(0, fwd) * 0.062f + Mathf.Max(0, -up) * 0.05f) - Mathf.Min(0.12f, Mathf.Max(0, up) * 0.012f); v += ((want - a) * 60 - v * 9) * h; a += v * h; sv += ((-Mathf.Min(0.5f, fwd * 0.03f) - up * 0.018f - s) * 130 - sv * 8) * h; s = Mathf.Clamp(s + sv * h, -0.8f, 0.6f);
      float fl = Mathf.Min(1, fwd / 8); float S(float x) => Mathf.Sin(x); cape.localRotation = rCape * Space3.Eul(a * 0.72f + S(t * 1.3f) * 0.018f, 0, S(t * 7) * 0.035f * fl); cape2.localRotation = rCape2 * Space3.Eul(a * 0.45f + S(t * 1.3f - 0.8f) * 0.03f + S(t * 9) * 0.07f * fl, 0, S(t * 7 - 1) * 0.05f * fl); tip.localRotation = rTip * Space3.Eul(s + S(t * 1.7f) * 0.02f, 0, S(t * 1.1f) * 0.03f); }
    // The staff upright beside them: k how much, run how far it leans forward.
    public void Hold(float k, float run) { if (k < 0.01f) { staff.localRotation = Quaternion.identity; staff.localPosition = Vector3.zero; return; } staff.localRotation = Quaternion.Slerp(Quaternion.identity, Quaternion.Inverse(slot.rotation) * m.t.rotation * Space3.EulYXZ(0.05f + 0.30f * run, 0.2f, 0.10f), k); float h = m.t.InverseTransformPoint(slot.position).y; staff.localPosition = staff.localRotation * new Vector3(0, k * ((0.87f - h) * (1 - run) + 0.12f * run), 0); }
    public Vector3 Top => staff.TransformPoint(new Vector3(0.02f, 1.06f, 0)); // where the flame stands
    public void Glow(Color c) => body.SetVector("_Glow", Mats.V4(c));
  }

  public class Flame {
    public readonly Model m; readonly Material outer, inner, glow; public Color col;
    public Flame(int hex) { m = Model.Make("flame", false); col = Mats.Hex(hex); outer = m.Own(m.node[1].GetComponent<Renderer>()); inner = m.Own(m.node[2].GetComponent<Renderer>()); glow = m.Own("glow"); outer.SetFloat("_Al", 0.9f); inner.SetFloat("_Al", 0.95f); outer.SetFloat("_Size", 1); inner.SetFloat("_Size", 0.62f); }
    public void Tick(float size, float pulse = 0) { outer.SetVector("_C", Mats.V4(col * 1.5f)); inner.SetVector("_C", Mats.V4(Color.Lerp(col, Color.white, 0.65f) * 1.6f)); m.t.localScale = Vector3.one * size * (1 + pulse * 0.6f); glow.SetVector("_Color", Mats.V4(col, Mathf.Min(1, 0.22f + pulse * 0.5f))); }
    public Vector2 Lean { set { outer.SetVector("_Lean", value); inner.SetVector("_Lean", value); } }
  }

  // Sable, who keeps the light at home.
  public class Keeper {
    public readonly Vector3 pos; readonly Person p; readonly Flame flame; float yaw = 0.6f, cheerT; bool met;
    public Keeper(string prefab, Vector3 at) { pos = at; p = new Person(prefab, false); p.m.Pos = at; p.anim.Play("Idle", 0); flame = new Flame(0xffc060); World.Cols.Add(new Col { x = at.x, z = at.z, r = 0.6f, top = at.y + 2, bottom = -1e9f }); }
    public Vector3 Head => pos + Vector3.up * 1.6f; public float Yaw => yaw;
    public void Greet() { if (cheerT > 0) return; cheerT = 1.6f; p.anim.Play("Cheer", 0.2f, true); }
    public void Tick(float dt) { Vector3 q = G.pl.pos; float dx = q.x - pos.x, dz = q.z - pos.z, d = Vector3.Distance(q, pos); if (d > 70) { met = false; p.m.On = flame.m.On = false; return; } p.m.On = flame.m.On = true;
      if (d < 9) yaw += Mathf.DeltaAngle(yaw * Mathf.Rad2Deg, Mathf.Atan2(dx, dz) * Mathf.Rad2Deg) * Mathf.Deg2Rad * Mathf.Min(1, dt * 4); p.m.Yaw = yaw;
      if (d < 6 && !met) { met = true; Greet(); } if (cheerT > 0 && (cheerT -= dt) <= 0) p.anim.Play("Idle", 0.3f); p.anim.Tick(dt); p.joy += ((d < 5 ? 0.6f : 0) - p.joy) * Mathf.Min(1, dt * 3); p.Tick(dt); p.sw += ((cheerT > 0 ? 0 : 1) - p.sw) * Mathf.Min(1, dt * 8); p.Hold(p.sw, 0); flame.m.t.position = p.Top; flame.Tick(1.2f); }
  }
}
#endif

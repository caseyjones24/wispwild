// The controller first, a keyboard and mouse as well. Buttons are named by what they do.
#if !WISP_GAME // the small first version; the full game does this another way
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Wisp {
  public class Pad {
    public Vector2 move, look, mouse; public bool usingPad = true; readonly Dictionary<string, bool> now = new Dictionary<string, bool>(), was = new Dictionary<string, bool>(); float rumbleT;
    public static readonly string[] Names = { "jump", "dodge", "spell1", "spell2", "combo", "swap1", "swap2", "pause", "interact", "up", "down", "left", "right", "confirm", "back", "run", "map" };
    public bool Held(string k) => now.TryGetValue(k, out var v) && v; public bool Pressed(string k) => Held(k) && !(was.TryGetValue(k, out var v) && v); public void Eat(string k) => was[k] = true;
    public System.Action<Pad> script; // a test plays through here
    static float Dz(float v, float d) { float a = Mathf.Abs(v); return a < d ? 0 : Mathf.Sign(v) * (a - d) / (1 - d); }
    void Or(string k, bool v) { if (v) now[k] = true; } public void Set(string k, bool v) => now[k] = v;
    public void Poll(float dt) {
      foreach (var k in Names) { was[k] = Held(k); now[k] = false; } move = look = mouse = Vector2.zero;
      if (script != null) { script(this); return; }
      var g = Gamepad.current; if (g != null) { var a = g.leftStick.ReadUnprocessedValue(); var b = g.rightStick.ReadUnprocessedValue(); move = new Vector2(Dz(a.x, 0.18f), -Dz(a.y, 0.18f)); look = new Vector2(Dz(b.x, 0.14f), -Dz(b.y, 0.14f)); bool d(UnityEngine.InputSystem.Controls.ButtonControl c) => c.ReadValue() > 0.45f;
        if (d(g.dpad.left)) move.x = -1; if (d(g.dpad.right)) move.x = 1; Or("jump", d(g.buttonSouth)); Or("dodge", d(g.buttonEast) || d(g.leftTrigger)); Or("spell1", d(g.buttonWest)); Or("spell2", d(g.buttonNorth)); Or("combo", d(g.rightTrigger)); Or("swap1", d(g.leftShoulder)); Or("swap2", d(g.rightShoulder)); Or("pause", d(g.startButton)); Or("interact", d(g.buttonWest)); Or("confirm", d(g.buttonSouth)); Or("back", d(g.buttonEast)); Or("run", d(g.leftStickButton)); Or("map", d(g.selectButton) || d(g.dpad.up));
        Or("up", d(g.dpad.up) || move.y < -0.6f); Or("down", d(g.dpad.down) || move.y > 0.6f); Or("left", move.x < -0.6f); Or("right", move.x > 0.6f); bool any = move != Vector2.zero || look != Vector2.zero; foreach (var k in Names) any |= Held(k); if (any) usingPad = true;
        if (rumbleT > 0 && (rumbleT -= dt) <= 0) g.SetMotorSpeeds(0, 0); }
      var q = Keyboard.current; if (q != null) { float x = (q.dKey.isPressed || q.rightArrowKey.isPressed ? 1 : 0) - (q.aKey.isPressed || q.leftArrowKey.isPressed ? 1 : 0), y = (q.sKey.isPressed || q.downArrowKey.isPressed ? 1 : 0) - (q.wKey.isPressed || q.upArrowKey.isPressed ? 1 : 0); if (x != 0 || y != 0) { move = new Vector2(x, y).normalized; usingPad = false; }
        Or("jump", q.spaceKey.isPressed); Or("dodge", q.leftShiftKey.isPressed); Or("spell1", q.jKey.isPressed); Or("spell2", q.kKey.isPressed); Or("combo", q.lKey.isPressed); Or("swap1", q.qKey.isPressed); Or("swap2", q.eKey.isPressed); Or("pause", q.escapeKey.isPressed); Or("interact", q.fKey.isPressed); Or("confirm", q.enterKey.isPressed || q.spaceKey.isPressed); Or("back", q.backspaceKey.isPressed); Or("run", q.leftCtrlKey.isPressed); Or("map", q.mKey.isPressed); Or("up", y < 0); Or("down", y > 0); Or("left", x < 0); Or("right", x > 0); }
      var m = Mouse.current; if (m != null && Cursor.lockState == CursorLockMode.Locked) { mouse = m.delta.ReadValue(); Or("spell1", m.leftButton.isPressed); Or("spell2", m.rightButton.isPressed); Or("combo", m.middleButton.isPressed); if (mouse != Vector2.zero) usingPad = false; } else if (m != null && m.leftButton.wasPressedThisFrame) Cursor.lockState = CursorLockMode.Locked;
      if (move.magnitude > 1) move.Normalize(); look = new Vector2(look.x * Mathf.Abs(look.x), look.y * Mathf.Abs(look.y)); }
    public void Rumble(float strong, float weak, int ms) { var g = Gamepad.current; if (g == null || !usingPad || script != null) return; g.SetMotorSpeeds(strong, weak); rumbleT = ms / 1000f; }
  }
}
#endif

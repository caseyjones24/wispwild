// Controller first (standard Xbox mapping), keyboard + mouse as a fallback for testing on a computer.
const keys = new Set();
const state = {
  moveX: 0, moveY: 0, lookX: 0, lookY: 0,
  held: {}, pressed: {}, _prev: {}, usingPad: false, mouseDX: 0, mouseDY: 0, anyPressed: false,
};
const ACTIONS = ['jump', 'dodge', 'spell1', 'spell2', 'combo', 'swap1', 'swap2', 'pause', 'interact', 'up', 'down', 'confirm', 'back', 'map', 'call', 'run', 'swing', 'page1', 'page2'];
const dz = (v, d = 0.18) => { const a = Math.abs(v); return a < d ? 0 : Math.sign(v) * (a - d) / (1 - d); };

export function initInput(canvas, onFirstGesture) {
  addEventListener('keydown', (e) => { keys.add(e.code); onFirstGesture(); if (['Space', 'ArrowUp', 'ArrowDown', 'Tab'].includes(e.code)) e.preventDefault(); });
  addEventListener('keyup', (e) => keys.delete(e.code));
  addEventListener('blur', () => keys.clear());
  canvas.addEventListener('click', () => { onFirstGesture(); if (!document.pointerLockElement && !state.usingPad) canvas.requestPointerLock?.(); });
  addEventListener('pointerdown', onFirstGesture);
  addEventListener('mousemove', (e) => { if (document.pointerLockElement) { state.mouseDX += e.movementX; state.mouseDY += e.movementY; } });
  addEventListener('mousedown', (e) => { if (document.pointerLockElement) keys.add('Mouse' + e.button); });
  addEventListener('mouseup', (e) => keys.delete('Mouse' + e.button));
  addEventListener('gamepadconnected', onFirstGesture);
}

export function pollInput() {
  const held = {}; let mx = 0, my = 0, lx = 0, ly = 0;
  const pads = navigator.getGamepads ? navigator.getGamepads() : [];
  let pad = null; for (const p of pads) if (p && p.connected && p.buttons.length >= 10) { pad = p; break; }
  if (pad) {
    const b = (i) => !!pad.buttons[i] && (pad.buttons[i].pressed || pad.buttons[i].value > 0.45);
    mx = dz(pad.axes[0] || 0); my = dz(pad.axes[1] || 0); lx = dz(pad.axes[2] || 0, 0.14); ly = dz(pad.axes[3] || 0, 0.14);
    held.jump = b(0); held.dodge = b(1) || b(6); held.spell1 = b(2); held.spell2 = b(3); held.combo = b(7);
    held.swap1 = b(14) || b(4); held.swap2 = b(15); held.swing = b(5); held.page1 = b(4) || b(14); held.page2 = b(5) || b(15); /* RB is the staff; d-pad left and right change wisps, and turn the map's pages */ held.pause = b(9); held.interact = b(2); held.confirm = b(0); held.back = b(1); held.call = b(13); held.run = b(10); held.map = b(8) || b(12); // View, or d-pad up (Edge on Xbox may keep View for itself)
    held.up = b(12) || my < -0.6; held.down = b(13) || my > 0.6;
    if (mx || my || lx || ly || pad.buttons.some((x) => x.pressed)) state.usingPad = true;
  }
  const k = (c) => keys.has(c);
  const kx = (k('KeyD') || k('ArrowRight') ? 1 : 0) - (k('KeyA') || k('ArrowLeft') ? 1 : 0), ky = (k('KeyS') || k('ArrowDown') ? 1 : 0) - (k('KeyW') || k('ArrowUp') ? 1 : 0);
  if (kx || ky) { const l = Math.hypot(kx, ky); mx = kx / l; my = ky / l; state.usingPad = false; }
  held.jump ||= k('Space'); held.dodge ||= k('ShiftLeft') || k('ShiftRight'); held.spell1 ||= k('KeyJ') || k('Mouse0'); held.spell2 ||= k('KeyK') || k('Mouse2'); held.combo ||= k('KeyL') || k('Mouse1');
  held.swap1 ||= k('KeyQ'); held.swap2 ||= k('KeyE'); held.swing ||= k('KeyH') || k('KeyV'); held.page1 ||= k('KeyQ'); held.page2 ||= k('KeyE'); held.pause ||= k('Escape') || k('KeyP'); held.interact ||= k('KeyF'); held.confirm ||= k('Enter') || k('Space'); held.back ||= k('Backspace'); held.map ||= k('KeyM') || k('Tab'); held.call ||= k('KeyR'); held.run ||= k('ControlLeft') || k('KeyC');
  held.up ||= k('ArrowUp') || k('KeyW'); held.down ||= k('ArrowDown') || k('KeyS');
  const m = Math.hypot(mx, my); if (m > 1) { mx /= m; my /= m; }
  state.moveX = mx; state.moveY = my;
  state.lookX = lx * Math.abs(lx); state.lookY = ly * Math.abs(ly); // squared response: fine aim near centre
  state.anyPressed = false;
  for (const a of ACTIONS) { state.pressed[a] = !!held[a] && !state._prev[a]; state.held[a] = !!held[a]; state._prev[a] = !!held[a]; if (state.pressed[a]) state.anyPressed = true; }
  return state;
}
export function consumeMouse() { const d = [state.mouseDX, state.mouseDY]; state.mouseDX = state.mouseDY = 0; return d; }
export function rumble(strong = 0.5, weak = 0.5, ms = 120) {
  const pads = navigator.getGamepads ? navigator.getGamepads() : [];
  for (const p of pads) if (p && p.vibrationActuator) { try { p.vibrationActuator.playEffect('dual-rumble', { duration: ms, strongMagnitude: strong, weakMagnitude: weak }); } catch (e) { /* not supported */ } break; }
}
export const input = state;

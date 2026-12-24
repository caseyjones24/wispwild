// Runs in the page before the game does.
(() => {
  if (!window.chrome || !chrome.webview) return;
  // The TV view is 1920 x 1080. The game picks how sharp to draw from the window's size: answer as Edge on the Xbox does (1.5 screen dots each).
  if (innerHeight > 800 && !/check\.html/.test(location.pathname)) { const k = innerHeight / 720; for (const n of ['innerWidth', 'innerHeight']) { const d = Object.getOwnPropertyDescriptor(window, n); Object.defineProperty(window, n, { configurable: true, get: () => Math.round(d.get.call(window) / k) }); } }
  try { if (localStorage.getItem('wispwild-quality') === null) localStorage.setItem('wispwild-quality', '0'); } catch { /* storage is off */ } // a new install starts on Low
  // The controller: the page's own if it works, else what the app sends.
  const real = navigator.getGamepads.bind(navigator); let sent = null, ok = false;
  chrome.webview.addEventListener('message', (e) => {
    const p = e.data && e.data.pad; if (!p) return; const first = !sent;
    sent = { id: 'Xbox controller', index: 0, connected: true, mapping: 'standard', timestamp: performance.now(), axes: p.slice(0, 4), buttons: p.slice(4).map((v) => ({ value: v, pressed: v > 0.5, touched: v > 0 })), vibrationActuator: null };
    if (first) window.dispatchEvent(new Event('gamepadconnected'));
  });
  navigator.getGamepads = () => {
    const list = real(); for (const g of list) if (g && g.connected) { if (!ok && g.buttons.some((b) => b.pressed)) { ok = true; sent = null; chrome.webview.postMessage('pad ok'); } if (ok || !sent) return list; }
    return sent ? [sent] : list;
  };
})();

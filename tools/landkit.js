// What the tests of the far countries share: opens the game, puts helpers on window.T, prints PASS/FAIL. See downtest.js.
const { chromium } = require('playwright'); const only = process.env.ONLY, shots = process.env.SHOTS; let fails = 0;
exports.check = (n, ok, r) => { if (!ok) fails++; console.log((ok ? 'PASS ' : 'FAIL ') + n + ' ' + JSON.stringify(r)); };
exports.run = async (id, name, more, parts) => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), p = await b.newPage({ viewport: { width: 1280, height: 720 } }), errs = [];
  p.on('pageerror', (e) => errs.push('pageerror ' + (e.stack || e.message).slice(0, 400))); p.on('console', (m) => { if (m.type() === 'error' && !/404/.test(m.text())) errs.push(m.text().slice(0, 400)); });
  const base = `http://localhost:${process.env.PORT || 8123}/index.html?sim=1&nodyn=1&autostart=1&q=${process.env.Q || (shots ? 1 : 0)}`;
  const setup = async () => { await p.waitForFunction(() => window.__G && window.__G.ready && window.__G.mode === 'play', null, { timeout: 60000 });
    await p.evaluate(([id, more]) => { const sim0 = window.__sim; window.__sim = (n, o = {}) => sim0(n, Array.isArray(o.axes) ? { ...o, axes: { moveX: o.axes[0], moveY: o.axes[1] } } : o); const G = __G, W = G.lands[id] || G[id], pl = G.player, call0 = G.ui.call, say0 = G.ui.say; const T = window.T = { G, W, pl, S: W.S, V: pl.pos.constructor, said: [],
      tp(x, y, z) { pl.teleport(new T.V(x, y, z)); __sim(6); }, by(q, dx = 1.5, dz = 0, up = 0.6) { T.tp(q.x + dx, q.y + up, q.z + dz); __sim(20); T.face(q); __sim(4); }, face(q) { __cam.yaw = Math.atan2(q.x - pl.pos.x, q.z - pl.pos.z) - Math.PI; }, off: (a, b) => Math.hypot(a.x - b.x, a.z - b.z), press: (k) => __sim(1, { press: [k] }), prompt: () => document.getElementById('prompt').textContent,
      cast(k, axes = [0, 0]) { G.spells.cd[k] = 0; const { slot1: s, slot2: s2 } = G.state; G.state.slot1 = k; G.state.slot2 = k === 'ember' ? 'gale' : 'ember'; __sim(1, { axes, press: ['spell1'] }); G.state.slot1 = s; G.state.slot2 = s2; },
      clear() { for (let i = 0; i < 160 && (G.ui.dialogueActive() || G.celeb); i++) __sim(8, { press: G.ui.dialogueActive() ? ['confirm'] : [] }); },
      steer(from, q) { const a = Math.atan2(q.x - from.x, q.z - from.z), c = __cam.yaw, x = Math.sin(a), z = Math.cos(a); return [x * Math.cos(c) - z * Math.sin(c), x * Math.sin(c) + z * Math.cos(c)]; },
      walk(q, near = 1.5, secs = 20, o = {}) { let i = 0; for (; i < secs * 30 && T.off(pl.pos, q) > near; i++) __sim(2, { axes: T.steer(pl.pos, q), ...o }); return +T.off(pl.pos, q).toFixed(1); } };
      G.ui.call = (n, t, s) => { T.said.push(`${n}: ${t}`); return call0.call(G.ui, n, t, s); }; G.ui.say = (n, l, d) => { T.said.push(`${n}| ${[].concat(l).join(' / ')}`); return say0.call(G.ui, n, l, d); }; (0, eval)(more); }, [id, more || '']); };
  const open = async (q) => { await p.goto(`${base}&${q}`); await setup(); }, again = async () => { await p.evaluate(() => { const s = {}; for (const k in localStorage) if (/wispwild/.test(k)) s[k] = localStorage[k]; }); await p.goto(`${base}&cp=${id}`); await setup(); };
  const shot = async (n, f) => { if (!shots) return; if (f) await p.evaluate(f); await p.evaluate(() => __sim(1)); await p.waitForTimeout(700); await p.screenshot({ path: `${shots}/${name}-${n}.png` }); };
  try { for (const k in parts) if (!only || only === k) await parts[k]({ p, open, again, shot }); } catch (e) { fails++; console.log('ERROR ' + e.message.slice(0, 600)); }
  if (errs.length) { fails++; console.log('PAGE ERRORS ' + errs.slice(0, 4).join('\n')); } console.log(fails ? `${fails} failed` : 'all passed'); await b.close(); process.exit(fails ? 1 : 0);
};

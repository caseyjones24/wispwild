// Mistmere's water (src/surf.js), played by a script. ONLY=a|b|c for one part, SHOTS=<folder> for pictures. Needs the server on 8123.
const { chromium } = require('playwright'); const only = process.env.ONLY, shots = process.env.SHOTS; let fails = 0;
const check = (n, ok, r) => { if (!ok) fails++; console.log((ok ? 'PASS ' : 'FAIL ') + n + ' ' + JSON.stringify(r)); };
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), p = await b.newPage({ viewport: { width: 1280, height: 720 } }), errs = [];
  p.on('pageerror', (e) => errs.push('pageerror ' + e.message + (e.stack || '').split('\n')[1])); p.on('console', (m) => { if (m.type() === 'error' && !/404/.test(m.text())) errs.push(m.text().slice(0, 400)); });
  const open = async (q = 'fresh=1&give=2&awake=1&cp=mist') => { await p.goto(`http://localhost:${process.env.PORT || 8123}/index.html?sim=1&nodyn=1&autostart=1&q=${shots ? 2 : 0}&${q}`); await p.waitForFunction(() => window.__G && window.__G.level && window.__G.mode === 'play', null, { timeout: 45000 }).catch((e) => { console.log('did not start: ' + (errs.join(' | ') || e.message)); process.exit(1); });
    await p.evaluate(() => { const G = __G, W = G.surf, pl = G.player; window.T = { G, W, pl, V: pl.pos.constructor,
      tp(q, up = 0.5) { pl.teleport(new T.V(q.x, q.y + up, q.z)); __sim(8); }, cast(k) { G.spells.cd[k] = 0; G.spells.cast(k); },
      // surf the way up: water when it runs low, fire at thorns, a jump at each break
      climb(n = 6000) { const o = { jumps: 0, tides: 0, rode: 0, max: 0, hp0: pl.hp }; for (let i = 0; i < n; i++) { const r = W.cur, p = pl.pos; o.max = Math.max(o.max, p.y); if (p.distanceTo(W.cis) < 5 && pl.grounded) { o.top = true; break; } if (p.y < (o.low ?? -99)) { o.fell = [o.max, p.y]; break; }
          if (r && r.ch === W.up) { o.rode++; const w = W.up.wet, gp = W.up.gaps.find((g) => g[0] > r.s && g[0] - r.s < 1.2); if (gp) { __sim(1, { press: ['jump'], held: ['jump'] }); o.jumps++; continue; } if (!w || Math.min(w.head, w.b) - r.s < 18 || w.t < 2) { T.cast('tide'); o.tides++; }
            const th = W.thorns.find((t) => t.s > r.s && t.s - r.s < 26 && t.bs.some((x) => x.state === 0)); if (th && G.spells.cd.ember <= 0) G.spells.cast('ember'); __sim(1); }
          else if (pl.grounded) { const n2 = W.nearest(W.up, p, 3); if (n2 && n2.d < 2.4) { W.pour(W.up, n2.s, true); o.tides++; } __sim(2); }
          else __sim(1, { held: ['jump'] }); } o.y = +pl.pos.y.toFixed(1); o.hp = pl.hp; return o; } }; }); };
  const shot = async (n, f) => { if (!shots) return; if (f) await p.evaluate(f); await p.waitForTimeout(500); await p.screenshot({ path: `${shots}/surf-${n}.png` }); };
  let r;
  if (!only || only === 'a') { await open();
    r = await p.evaluate(() => { G = __G; G.peace = true; const W = T.W, q = W.pt(W.up, 10); T.tp({ x: q.x, y: G.groundAt(q.x, q.z, 20), z: q.z + 9 }); __cam.yaw = 0; G.state.slot1 = 'tide'; __sim(1, { press: ['spell1'] }); __sim(50); return { wet: !!W.up.wet, len: [W.up.len, W.down.len], gaps: W.up.gaps, th: W.thorns.map((t) => t.s) }; });
    check('Tide thrown at the flume starts a wave', r.wet, r); await shot('1-foot');
    r = await p.evaluate(() => { const W = T.W, q = W.pt(W.up, 4), d = W.dir(W.up, 4); W.pour(W.up, 3, true); T.pl.teleport(new T.V(q.x, q.y + 0.3, q.z)); __sim(20); const on = W.riding; const o = T.climb(); return { on, ...o, lands: T.G.state.surf.l, thorns: W.thorns.map((t) => t.bs.map((b) => b.state)) }; });
    check('one ride from the foot to the cistern: water, fire and four jumps', r.on && r.top && r.lands.join() === '1,1,1', r);
    await shot('2-top', () => { __cam.yaw = 0; __cam.pitch = 0.35; __sim(30); });
    r = await p.evaluate(() => { const W = T.W; T.cast('tide'); T.pl.pos.set(W.cis.x + 4.6, W.cis.y, W.cis.z); T.pl.yaw = -Math.PI / 2; __sim(60); if (W.stage === 0) { T.cast('tide'); __sim(60); } return { stage: W.stage }; }); check('water on the still pool wakes the last water', r.stage === 1, r);
    r = await p.evaluate(() => { const W = T.W; let n = 0; while (!(W.cur && W.cur.ch === W.down) && n++ < 200) __sim(1); __sim(110); return { riding: !!W.cur, v: W.cur?.v, s: W.cur?.s, n }; }); check('it sweeps you off down the flume', r.riding && r.v > 18, r); await shot('3-down');
    r = await p.evaluate(() => { const W = T.W; let n = 0, mv = 0; while (W.cur && n++ < 1500) { mv = Math.max(mv, W.cur.v); __sim(1); } __sim(25); return { secs: +(n / 60).toFixed(1), mv, stage: W.stage, h2: T.G.state.heart2, y: T.pl.pos.y, air: !T.pl.grounded }; }); check('and throws you out over the lake as the heart wakes', r.stage === 2 && r.h2 && r.air, r); await shot('4-out');
    r = await p.evaluate(() => { const W = T.W; let n = 0; while (W.stage < 3 && n++ < 1500) __sim(1, { held: ['jump'] }); __sim(30); return { stage: W.stage, n, hp: T.pl.hp, pos: T.pl.pos.toArray().map(Math.round), alive: T.G.gloomlings.filter((g) => g.isle === 'mist' && !g.dead && !g.chief).length, saved: JSON.parse(localStorage.getItem('wispwild-save-v1')).heart2 }; }); check('the isle is awake, the gloom gone, saved', r.stage === 3 && !r.alive && r.saved && r.hp > 0, r); await shot('5-awake', () => __sim(200)); }
  if (!only || only === 'b') { await open();
    r = await p.evaluate(() => { const G = T.G, W = T.W, pl = T.pl, o = {}; G.peace = true; W.S.l; const l = W.lands[2]; W.reach(l); T.tp(l.base, 0.3); let m = -99; for (let i = 0; i < 240; i++) { __sim(1); m = Math.max(m, pl.pos.y); } o.geyser = +(m - l.p.y).toFixed(1);
      // unburnt thorns knock you back
      const th = W.thorns[1]; W.pour(W.up, th.s - 22, true); const q = W.pt(W.up, th.s - 20); pl.teleport(new T.V(q.x, q.y + 0.3, q.z)); const hp = pl.hp = pl.maxHp; __sim(1); o.on = W.riding; __sim(120); o.hurt = pl.hp < hp; o.past = (W.cur?.s || 0) > th.s;
      // a wave that runs out leaves you standing in the flume
      const s = W.up.gaps[1][1] + 6; W.up.wet = { a: s - 5, b: s + 25, head: s + 25, t: 9 }; const q2 = W.pt(W.up, s); pl.teleport(new T.V(q2.x, q2.y + 0.3, q2.z)); __sim(260); o.stand = !W.cur && pl.grounded && Math.abs(pl.pos.y - W.pt(W.up, W.nearest(W.up, pl.pos).s).y) < 0.8;
      // over the side
      W.pour(W.up, s, true); pl.teleport(new T.V(q2.x, q2.y + 0.3, q2.z)); __sim(20); const was = !!W.cur; __sim(1, { press: ['dodge'], axes: { moveX: 1 } }); __sim(60); o.side = was && !W.cur; return o; });
    check('a geyser lifts you to a landing; thorns hurt; a spent wave leaves you standing; B goes over the side', r.geyser > 1 && r.on && r.hurt && !r.past && r.stand && r.side, r); }
  if (!only || only === 'c') { await open('fresh=1&give=2&awake=2&cp=mist');
    r = await p.evaluate(() => { const G = T.G, W = T.W, pl = T.pl, o = {}; G.peace = true; __sim(30); o.ever = W.up.ever && W.down.ever && W.stage === 3; const q = W.pt(W.up, 6); T.tp(q, 0.3); __sim(5); o.up = !!W.cur; o.a = T.climb(); const d = W.pt(W.down, 6); pl.teleport(new T.V(d.x, d.y + 0.3, d.z)); __sim(30); o.down = !!W.cur; let n = 0; while (W.cur && n++ < 1500) __sim(1); for (let i = 0; i < 200 && !pl.grounded; i++) __sim(1); o.wet = pl.pos.y; o.hp = pl.hp === pl.maxHp; o.gone = W.thorns.every((t) => t.bs.every((b) => b.state === 2)); __sim(300); return o; });
    check('awake, both flumes run for good', r.ever && r.up && r.a.top && r.down && r.hp && r.gone, r); }
  console.log(errs.length ? [...new Set(errs)].join('\n') : 'no page errors'); await b.close(); process.exit(fails || errs.length ? 1 : 0);
})();

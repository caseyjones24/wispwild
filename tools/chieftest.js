// The Ash Chief, played by a script: standing still and shooting must not win, dodging must, and leaving gives it its strength back.
// node tools/chieftest.js   (server on 8123; PORT= for another)
const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }); let fails = 0;
  const check = (n, ok, d) => { if (!ok) fails++; console.log(ok ? 'PASS' : 'FAIL', n, JSON.stringify(d)); };
  const play = async (part) => { const p = await b.newPage({ viewport: { width: 640, height: 360 } }), errs = []; p.on('pageerror', (e) => errs.push(e.message));
    await p.goto(`http://localhost:${process.env.PORT || 8123}/?fresh=1&give=1&cp=main&autostart=1&awake=1&nodyn=1&sim=1&q=0`); await p.waitForFunction(() => window.__G && __G.ready, null, { timeout: 120000 });
    const r = await p.evaluate((part) => { const G = __G, pl = G.player; __sim(400); for (let i = 0; i < 40 && (G.ui.dialogueActive() || G.celeb); i++) { __sim(10); __sim(1, { press: ['confirm'] }); } const c = G.missions.chiefs.main, V = pl.pos.constructor; if (!c) return { none: 1 };
      const near = (d) => { const a = Math.atan2(pl.pos.x - c.pos.x, pl.pos.z - c.pos.z); return new V(c.pos.x + Math.sin(a) * d, c.pos.y + 0.6, c.pos.z + Math.cos(a) * d); }, face = () => { __cam.yaw = Math.atan2(pl.pos.x - c.pos.x, pl.pos.z - c.pos.z); };
      pl.teleport(new V(c.home.x + 9, c.home.y + 1, c.home.z)); __sim(30); G.state.slot1 = 'ember'; const o = { hp0: c.hp, awake: c.awake }; let hurt = 0, last = pl.hp, opens = 0, was = '', helpers = 0;
      const full = () => { if (pl.hp < last) hurt++; pl.hp = pl.maxHp; last = pl.hp; };
      if (part === 'shoot') { for (let i = 0; i < 1500 && !c.dead; i++) { face(); __sim(1, { press: i % 12 ? [] : ['spell1'] }); full(); } return { ...o, hp: c.hp, dead: c.dead, hurt }; }
      let n = 0; for (; n < 60 * 150 && !c.dead; n++) { face(); const d = Math.hypot(pl.pos.x - c.pos.x, pl.pos.z - c.pos.z), press = [], axes = {};
        if (c.mode === 'lunge' && d < 5.5 && pl.dodgeCd <= 0 && !(pl.dodgeT > 0)) { press.push('dodge'); axes.moveX = 1; }
        else if (c.mode === 'down') { if (n % 10 === 0) press.push('spell1'); if (d > 7) axes.moveY = -1; }
        else if (c.ring.visible && c.ringR > Math.hypot(pl.pos.x - c.ring.position.x, pl.pos.z - c.ring.position.z) - 2.2 && pl.grounded && !c.struck) press.push('jump'); else if (d > 9) axes.moveY = -1;
        __sim(1, { axes, press }); full(); if (c.mode === 'down' && was !== 'down') opens++; was = c.mode; helpers = Math.max(helpers, c.helpers.length); if (part === 'leave' && c.hp < c.maxHp) { const h = c.hp; pl.teleport(new V(c.home.x + 9, c.home.y + 1, c.home.z)); c.home.x += 60; __sim(5); return { ...o, h, hp: c.hp, awake2: c.awake }; } }
      const won = c.dead; for (let i = 0; i < 400; i++) __sim(1); return { ...o, dead: won, secs: +(n / 60).toFixed(1), opens, hurt, helpers, left: c.helpers.filter((g) => !g.dead).length, solved: !!G.state.solved['m-main-chief'] }; }, part);
    await p.close(); return { ...r, errs }; };
  const only = process.env.ONLY, [a, f, l] = await Promise.all(['shoot', 'fight', 'leave'].map((k) => (!only || only === k ? play(k) : null)));
  if (a) check('standing still and shooting does not win', a.awake && a.hp0 === 12 && !a.dead && a.hurt > 1 && !a.errs.length, a);
  if (f) check('dodging its charges wins, in three rounds or more', f.dead && f.opens >= 3 && f.secs > 15 && f.helpers === 2 && !f.left && f.solved && !f.errs.length, f);
  if (l) check('leave, and it gets its strength back', l.h < 12 && l.hp === 12 && !l.errs.length, l);
  await b.close(); console.log(fails ? fails + ' failed' : 'all passed'); process.exit(fails ? 1 : 0);
})();

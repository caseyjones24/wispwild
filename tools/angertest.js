// Every world guardian, calm and then worn down: it must get angry (more shots in the same time, or a fan of three), and nothing may break.
// node tools/angertest.js   (server on 8123; PORT= for another; ONLY=clock,rime for some)
const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }); let fails = 0, seen = 0;
  const all = 'clock rime tide cinder bloom moon dune storm prism echo cap bub tee roll ring year tind wool weir trun lode slip sway span mum gliss'.split(' '), only = process.env.ONLY?.split(','), ids = only || all;
  const run = async (list) => { const p = await b.newPage({ viewport: { width: 320, height: 180 } }), errs = []; p.on('pageerror', (e) => errs.push(e.message));
    await p.goto(`http://localhost:${process.env.PORT || 8123}/?fresh=1&give=2&cp=home&autostart=1&awake=5&worlds=1&nodyn=1&sim=1&q=0`); await p.waitForFunction(() => window.__G && __G.ready, null, { timeout: 120000 });
    for (const id of list) { const r = await p.evaluate((id) => { const G = __G, pl = G.player, V = pl.pos.constructor, g = G.guardians.by[id], o = {}; if (!g) return { none: 1 };
        const stand = () => { pl.teleport(new V(g.home.x + 11, g.home.y + 1.2, g.home.z)); pl.hp = pl.maxHp; pl.vel.set(0, 0, 0); }, quiet = () => { for (let i = 0; i < 12 && (G.ui.dialogueActive() || G.celeb || G.cut); i++) { __sim(20); __sim(1, { press: ['confirm'] }); } };
        stand(); __sim(3); quiet(); G.peace = false;
        const spell = (hp) => { let n = 0, most = 0, was = 0; g.reset(); stand(); __sim(2); g.wake(); g.hp = hp; let waves = 0, wr = 0; for (let i = 0; i < 60 * 14; i++) { if (g.state === 'sleep') { g.wake(); g.hp = hp; } if (i % 90 === 0) { stand(); } pl.hp = pl.maxHp; __sim(1); g.hp = Math.min(hp, Math.max(g.hp, hp)); const now = g.orbs.length; if (now > was) { n += now - was; most = Math.max(most, now - was); } was = now; if (g.rings.length > wr) waves++; wr = g.rings.length; } return [n, most, waves]; };
        o.level = G.level; o.calm = spell(g.maxHp); o.angry = spell(Math.max(1, Math.floor(g.maxHp * 0.4))); o.stage = g.anger; g.took = 0; g.hp = g.maxHp; o.calm0 = g.anger; g.reset(); return o; }, id);
      seen++; const shoots = r.calm && r.calm[0] > 0, ok = !r.none && !errs.length && r.level === id && r.stage === 2 && r.calm0 === 0 && (shoots ? r.angry[0] > r.calm[0] : r.angry[0] + r.angry[2] > r.calm[2]); if (!ok) fails++; console.log(ok ? 'PASS' : 'FAIL', id, JSON.stringify(r), errs.splice(0).join(' | ')); }
    await p.close(); };
  await Promise.all([0, 1, 2].map((k) => { const l = ids.filter((_, i) => i % 3 === k); return l.length && run(l); }));
  await b.close(); console.log(seen === ids.length && !fails ? 'all passed' : fails + ' failed, ' + seen + ' of ' + ids.length + ' run'); process.exit(fails || seen !== ids.length ? 1 : 0);
})();

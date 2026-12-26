// Every different look the browser game draws, for the Unity shaders: runs the game over all worlds and dungeons at Low and
// Medium, casts every spell, wakes a boss, opens the star map and the title, and lists each kind of surface it met.
//   node unity/tools/looks.cjs [out.json]           (a web server for the game runs at PORT, 8123)
// Prints the tables that stand in unity/LOOKS.md; out.json also holds the source of each ShaderMaterial.
const { chromium } = require('playwright'); const fs = require('fs');
const LEVELS = 'home main mist gale dusk hush cinder cspout craft chollow wick reed rime clock tide bloom moon spire dune storm prism echo cap bub tee roll ring year tind weir wool trun lode slip sway span mum gliss sun'.split(' ');

const inPage = async (o) => { const { levels, cp } = o; const THREE = await import('three'), G = window.__G, R = window.__R, V = THREE.Vector3;
  const made = new Set(), add = THREE.Object3D.prototype.add; THREE.Object3D.prototype.add = function (...a) { for (const x of a) made.add(x); return add.apply(this, a); }; // whatever joins the scene from here on, however short its life
  const fnv = (s) => { let h = 0x811c9dc5; for (let i = 0; i < s.length; i++) h = Math.imul(h ^ s.charCodeAt(i), 16777619) >>> 0; return h; };
  const SIDE = ['front', 'back', 'both'], BL = { 0: 'none', 1: 'normal', 2: 'add', 3: 'sub', 4: 'mul', 5: 'custom' }, looks = {}, src = {}, geoSets = {};
  const seen = (o, m, where) => { if (!m) return; const g = o.geometry, at = g?.attributes || {}, key = m.type === 'ShaderMaterial' ? '' : ((k) => k.includes('{') ? '' : k)(m.customProgramCacheKey());
    const L = { type: m.type.replace('Material', ''), key, hash: 0, on: o.isSkinnedMesh ? 'skin' : o.isInstancedMesh ? 'many' : o.isSprite ? 'sprite' : o.isPoints ? 'points' : o.isLineLoop ? 'loop' : o.isLineSegments ? 'segments' : o.isLine ? 'line' : g?.isInstancedBufferGeometry ? 'manygeo' : 'mesh',
      side: SIDE[m.side], blend: m.transparent || m.blending !== 1 ? BL[m.blending] + (m.blending === 5 ? `:${m.blendSrc},${m.blendDst}` : '') : 'opaque', transparent: m.transparent, zwrite: m.depthWrite, ztest: m.depthTest, fog: !!m.fog, flat: !!m.flatShading, vc: !!m.vertexColors, map: !!m.map, env: !!m.envMap, alphaTest: m.alphaTest || 0, offset: m.polygonOffset ? m.polygonOffsetFactor + ',' + m.polygonOffsetUnits : '', wire: !!m.wireframe, icol: !!o.instanceColor, prop: Object.keys(m.userData.u || {}).length > 0 };
    for (const k of ['emissiveMap', 'alphaMap', 'lightMap', 'aoMap', 'bumpMap', 'normalMap', 'specularMap', 'roughnessMap', 'metalnessMap', 'displacementMap']) if (m[k]) L[k] = true;
    if (m.type === 'ShaderMaterial') { L.hash = fnv(m.vertexShader + '|' + m.fragmentShader); src[L.hash] = { vertexShader: m.vertexShader, fragmentShader: m.fragmentShader, uniforms: Object.keys(m.uniforms), lights: !!m.lights }; }
    const id = JSON.stringify(L), e = looks[id] ??= { ...L, n: 0, where: {}, attrs: {}, orders: {}, opacity: [9, 0], shade: { cast: 0, take: 0 }, mats: new Set(), hues: 0 }; e.n++; e.where[where] = 1; e.orders[o.renderOrder] = 1; const op = m.opacity ?? 1; e.opacity[0] = Math.min(e.opacity[0], op); e.opacity[1] = Math.max(e.opacity[1], op); if (o.castShadow) e.shade.cast++; if (o.receiveShadow) e.shade.take++; e.mats.add(m.uuid);
    if (m.color && Math.max(m.color.r, m.color.g, m.color.b) > 1.001) e.hues = 1; const a = Object.keys(at).sort().map((k) => { const b = at[k]; return k + b.itemSize + (b.isInstancedBufferAttribute || b.data?.isInstancedInterleavedBuffer ? 'i' : ''); }).join(' '); e.attrs[a] = (e.attrs[a] || 0) + 1; };
  const walk = (r, where) => r.traverse((o) => { if (o.material && (o.isMesh || o.isSprite || o.isPoints || o.isLine)) for (const m of [].concat(o.material)) seen(o, m, where); });
  const flush = (where) => { for (const x of made) walk(x, where); made.clear(); };
  const tp = (p) => { G.player.teleport(new V(p.x, p.y, p.z)); G.player.hp = G.player.maxHp; G.player.iframes = 9; };
  walk(G.scene, 'start'); if (window.__title) { made.clear(); return done(); }
  G.peace = true;
  for (const lv of levels) { G.needWorld(lv); if (G.scene) walk(G.scene, lv); flush(lv); }
  if (o.play) {
    const pairs = [['ember', 'gale'], ['tide', 'terra'], ['ember', 'terra'], ['gale', 'terra'], ['ember', 'tide'], ['gale', 'tide'], ['tide', 'ember']];
    for (const evo of [0, 1]) { if (evo) for (const k of G.state.wisps) G.bond.evolve(k, true);
      for (const [a, b] of pairs) { G.state.slot1 = a; G.state.slot2 = b; for (const k of ['spell1', 'spell2', 'combo']) { G.player.hp = G.player.maxHp; window.__sim(1, { press: [k] }); window.__sim(12); walk(G.scene, 'spells'); window.__sim(70); } window.__sim(200); } flush('spells'); }
    const gs = G.guardians.all; for (const g of o.bosses ? gs : gs.slice(0, 1)) { try { G.peace = false; g.since = G.time - 30; g.wakeUp?.(); tp({ x: g.home.x + 7, y: g.home.y + 1, z: g.home.z }); for (let i = 0; i < 14; i++) { G.player.hp = G.player.maxHp; G.player.iframes = 9; window.__sim(45); } flush('boss'); } catch (e) { console.log('boss', g.key, e.message); } }
    try { G.voyage.openMap(); window.__sim(3); walk(G.mapView.scene, 'star map'); } catch (e) { console.log('map', e.message); } }
  return done();
  function done() { return { looks: Object.values(looks).map((e) => ({ ...e, mats: e.mats.size, where: Object.keys(e.where), orders: Object.keys(e.orders).map(Number).sort((a, b) => a - b) })), src }; } };

(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), port = process.env.PORT || 8123, all = [];
  const run = async (q, cp, levels, play, title) => { const p = await b.newPage({ viewport: { width: 320, height: 180 } }); p.on('pageerror', (e) => console.error('ERR', q, cp, e.message)); p.on('console', (m) => { if (/^(boss|map) /.test(m.text())) console.error(m.text()); });
    await p.goto(`http://localhost:${port}/index.html?fresh=1&cp=${cp}&q=${q}&sim=1&nodyn=1${title ? '' : '&autostart=1&give=2&worlds=1&ray=1'}`); await p.waitForFunction(() => window.__G?.ready, null, { timeout: 200000 }); if (title) await p.evaluate(() => { window.__title = 1; });
    const r = await p.evaluate(inPage, { levels, play, bosses: q === '1' }); all.push({ q, title, ...r }); await p.close(); };
  const half = LEVELS.length >> 1; // two pages at a time, half of the worlds each
  await Promise.all([run('1', 'main', LEVELS.slice(0, half), true), run('1', 'dune', LEVELS.slice(half), false)]);
  await Promise.all([run('0', 'main', LEVELS, true), run('1', 'home', [], false, true)]);
  await b.close();
  const uni = new Map(), src = {}; for (const r of all) { Object.assign(src, r.src); for (const L of r.looks) { const { n, where, attrs, orders, opacity, shade, mats, hues, prop, ...id } = L, k = JSON.stringify(id), e = uni.get(k) || { ...id, q: {}, n: 0, mats: 0, where: new Set(), attrs: {}, orders: new Set(), opacity: [9, 0], cast: 0, take: 0, bright: 0 }; e.q[r.q] = 1; e.n += n; e.mats += mats; where.forEach((w) => e.where.add(r.title ? 'title' : w)); for (const a in attrs) e.attrs[a] = (e.attrs[a] || 0) + attrs[a]; orders.forEach((x) => e.orders.add(x)); e.opacity = [Math.min(e.opacity[0], opacity[0]), Math.max(e.opacity[1], opacity[1])]; e.cast += shade.cast; e.take += shade.take; e.bright |= hues; uni.set(k, e); } }
  const L = [...uni.values()].map((e) => ({ ...e, q: Object.keys(e.q).join(''), where: [...e.where], orders: [...e.orders].sort((x, y) => x - y) })).sort((x, y) => (x.type + x.key + x.hash).localeCompare(y.type + y.key + y.hash) || y.n - x.n);
  if (process.argv[2]) fs.writeFileSync(process.argv[2], JSON.stringify({ looks: L, src }, null, 1));
  const hex = (h) => '0x' + (h >>> 0).toString(16).padStart(8, '0'), short = (w) => w.length > 5 ? w.length + ' places' : w.join(', ');
  console.log('| Material | Key or hash | Drawn as | Switches | Side | Blend, depth write | Fog | Order | Quality | Seen | Where |\n|---|---|---|---|---|---|---|---|---|---|---|');
  for (const e of L) console.log(`| ${e.type} | ${e.hash ? hex(e.hash) : e.key || '(none)'} | ${e.on}${e.icol ? ' + colour' : ''} | ${[e.flat && 'flat', e.vc && 'vc', e.map && 'map', e.env && 'env', e.alphaTest && 'alphaTest', e.wire && 'wire', !e.ztest && 'no depth test', e.offset && 'offset ' + e.offset, e.bright && 'brighter than 1'].filter(Boolean).join(', ')} | ${e.side} | ${e.blend}, ${e.zwrite ? 'yes' : 'no'} | ${e.fog ? 'yes' : 'no'} | ${e.orders.join(' ')} | ${e.q} | ${e.n} | ${short(e.where)} |`);
  const A = {}; for (const e of L) for (const a in e.attrs) for (const x of a.split(' ')) (A[x] ??= { n: 0, t: new Set() }).n += e.attrs[a], A[x].t.add(e.type + (e.key ? ':' + e.key : ''));
  console.log('\n| Attribute | Shapes | On |\n|---|---|---|'); for (const x of Object.keys(A).sort()) console.log(`| ${x} | ${A[x].n} | ${[...A[x].t].slice(0, 6).join(', ')} |`);
  console.log('\n| Hash | Uniforms |\n|---|---|'); for (const h in src) console.log(`| ${hex(+h)} | ${src[h].uniforms.join(' ')} |`);
})();

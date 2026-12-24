// Carries Emberfall, the home isle, the hero and everyone on them from the browser game into Unity.
// Opens the game in Chromium, reads what stands in the scene, and writes unity/Assets/Resources/world.bytes (gzip).
//   python3 -m http.server 8123          (from the repository's root)
//   NODE_PATH=$(npm root -g) node unity/tools/export.cjs [port]
// Everything is mirrored on the way (x, y, -z), because Unity's space is left-handed. Positions in the "level" part stay as the
// game has them: the C# game thinks in the browser's coordinates and turns them round when it places a thing (see Space.cs).
const { chromium } = require('playwright'), fs = require('fs'), path = require('path'), zlib = require('zlib');
const PORT = process.argv[2] || 8123, OUT = path.join(__dirname, '../Assets/Resources/world.bytes');

async function inPage() {
  const T = await import('three'), WORLD = await import('/src/world.js'), FLORA = await import('/src/flora.js'), half = T.DataUtils.toHalfFloat;
  const G = window.__G, scene = G.scene, kids = scene.children.slice(); scene.updateMatrixWorld(true);
  // ---------- a growing buffer ----------
  let buf = new ArrayBuffer(1 << 24), dv = new DataView(buf), at = 0;
  const need = (n) => { if (at + n <= buf.byteLength) return; const b = new ArrayBuffer(Math.max(buf.byteLength * 2, at + n)); new Uint8Array(b).set(new Uint8Array(buf)); buf = b; dv = new DataView(buf); };
  const u8 = (v) => { need(1); dv.setUint8(at, v); at += 1; }, i32 = (v) => { need(4); dv.setInt32(at, v, true); at += 4; }, f32 = (v) => { need(4); dv.setFloat32(at, v, true); at += 4; }, u16 = (v) => { need(2); dv.setUint16(at, v, true); at += 2; };
  const str = (s) => { const b = new TextEncoder().encode(s || ''); i32(b.length); need(b.length); new Uint8Array(buf).set(b, at); at += b.length; }, vec = (v) => { f32(v.x); f32(v.y); f32(v.z); }, col = (c) => { f32(c.r); f32(c.g); f32(c.b); };
  const raw = (a) => { need(a.byteLength); new Uint8Array(buf).set(new Uint8Array(a.buffer, a.byteOffset, a.byteLength), at); at += a.byteLength; };

  // ---------- materials ----------
  const mats = [], matAt = new Map(), BLACK = new T.Color(0);
  function matOf(m, over = {}) {
    if (matAt.has(m) && !Object.keys(over).length) return matAt.get(m);
    const key = m.customProgramCacheKey?.() || '', std = m.isMeshStandardMaterial, u = m.uniforms;
    let kind = std ? 'shiny' : m.isMeshLambertMaterial ? 'matt' : 'basic';
    if (/^lit-ground/.test(key)) kind = 'ground'; else if (key === 'lit-rock' || key === 'lit-rockT' || key === 'lit-rockV') kind = key.slice(4); else if (key === 'lit-leaf') kind = 'leaf'; else if (key === 'lit-hide') kind = 'hide';
    else if (key === 'lit') kind = 'lit'; else if (['gloom', 'cast', 'casteye', 'heartgem'].includes(key)) kind = key;
    if (m.isSpriteMaterial) kind = 'glow';
    if (m.isShaderMaterial) kind = u.hot && u.wob ? 'wisp' : u.uA ? 'beam' : u.l && u.c ? 'flame' : u.uR ? 'water' : 'veil';
    const d = { kind, color: (u?.c?.value || u?.uCol?.value || m.color || new T.Color(1, 1, 1)).clone(), emissive: (m.emissive || BLACK).clone().multiplyScalar(m.emissiveIntensity ?? 1), opacity: m.opacity ?? 1, rough: std ? m.roughness : 1, metal: std ? m.metalness : 0,
      double: m.side === T.DoubleSide ? 1 : 0, add: m.blending === T.AdditiveBlending ? 1 : 0, tr: m.transparent ? 1 : 0, extra: [], ...over };
    if (kind === 'wisp') d.extra = [u.d.value.r, u.d.value.g, u.d.value.b, u.hot.value.r, u.hot.value.g, u.hot.value.b, u.k.value, u.wob.value];
    if (kind === 'casteye') { const e = m.userData.u; d.extra = [...e.uIris.value.toArray(), ...e.uSkin.value.toArray(), e.uLash.value, ...e.uLid.value.toArray()]; }
    if (kind === 'water') d.extra = [u.uR.value];
    const same = mats.findIndex((x) => JSON.stringify(x) === JSON.stringify(d)); if (same >= 0) { matAt.set(m, same); return same; }
    mats.push(d); if (!Object.keys(over).length) matAt.set(m, mats.length - 1); return mats.length - 1;
  }
  // ---------- shapes ----------
  // One vertex: place (3 floats), direction (4 x 16 bits), colour (4 halves), and the shape's own coordinates for wood grain (4 halves). 36 bytes.
  const geos = [], geoAt = new Map(), texAt = new Map();
  function pixels(map) { // the model packs colour their parts from a small picture: read it, so the colour can go on the corners instead
    if (texAt.has(map)) return texAt.get(map); const c = document.createElement('canvas'), im = map.image; c.width = im.width; c.height = im.height; const x = c.getContext('2d', { willReadFrequently: true }); x.drawImage(im, 0, 0); const d = x.getImageData(0, 0, c.width, c.height).data, lin = (v) => { v /= 255; return v <= 0.04045 ? v / 12.92 : Math.pow((v + 0.055) / 1.055, 2.4); };
    const f = (u, v) => { u -= Math.floor(u); v -= Math.floor(v); if (map.flipY) v = 1 - v; const i = (Math.min(c.height - 1, Math.floor(v * c.height)) * c.width + Math.min(c.width - 1, Math.floor(u * c.width))) * 4; return [lin(d[i]), lin(d[i + 1]), lin(d[i + 2])]; }; texAt.set(map, f); return f; }
  // The corners of a mesh as plain arrays: coloured by the picture, the vertex colours and (for scenery) the material.
  function read(g, m, { matrix = null, tint = null, leafPh = null, raw4 = false } = {}) {
    const P = g.attributes.position, N = g.attributes.normal, C = g.attributes.color, S = g.attributes.aSoft, UV = g.attributes.uv, tex = m.map && !m.isSpriteMaterial ? pixels(m.map) : null, nm = matrix ? new T.Matrix3().getNormalMatrix(matrix) : null, v = new T.Vector3(), n = P.count;
    const o = { n, pos: new Float32Array(n * 3), nor: new Float32Array(n * 3), col: new Float32Array(n * 4), soft: new Float32Array(n * 4), idx: null }, useC = C && (m.vertexColors || raw4);
    for (let i = 0; i < n; i++) {
      v.fromBufferAttribute(P, i); const ly = v.y; if (matrix) v.applyMatrix4(matrix); o.pos.set([v.x, v.y, v.z], i * 3);
      if (N) { v.fromBufferAttribute(N, i); if (nm) v.applyMatrix3(nm); v.normalize(); o.nor.set([v.x, v.y, v.z], i * 3); }
      let r = 1, gg = 1, b = 1, a = 1; if (useC) { r = C.getX(i); gg = C.getY(i); b = C.getZ(i); if (C.itemSize > 3) a = C.getW(i); } if (tex && UV) { const t = tex(UV.getX(i), UV.getY(i)); r *= t[0]; gg *= t[1]; b *= t[2]; } if (tint) { r *= tint.r; gg *= tint.g; b *= tint.b; }
      o.col.set([r, gg, b, a], i * 4);
      if (S) o.soft.set([S.getX(i), S.getY(i), S.getZ(i), S.getW(i)], i * 4); else if (leafPh !== null) o.soft.set([Math.max(0, ly - 0.2), leafPh, 0, 0], i * 4); else if (UV) o.soft.set([UV.getX(i), UV.getY(i), 0, 0], i * 4);
    }
    const I = g.index; let cnt = I ? I.count : n; const s0 = g.drawRange.start || 0; o.idx = new Uint32Array(cnt); for (let i = 0; i < cnt; i++) o.idx[i] = I ? I.getX(i) : i; void s0;
    if (matrix && matrix.determinant() < 0) for (let i = 0; i < cnt; i += 3) { const t = o.idx[i + 1]; o.idx[i + 1] = o.idx[i + 2]; o.idx[i + 2] = t; }
    return m.flatShading || !N ? facet(o) : o;
  }
  function facet(o) { // cut stones: every face its own corners and direction
    const n = o.idx.length, q = { n, pos: new Float32Array(n * 3), nor: new Float32Array(n * 3), col: new Float32Array(n * 4), soft: new Float32Array(n * 4), idx: new Uint32Array(n) }, a = new T.Vector3(), b = new T.Vector3(), c = new T.Vector3();
    for (let t = 0; t < n; t += 3) { a.fromArray(o.pos, o.idx[t] * 3); b.fromArray(o.pos, o.idx[t + 1] * 3); c.fromArray(o.pos, o.idx[t + 2] * 3); b.sub(a); c.sub(a); b.cross(c).normalize();
      for (let k = 0; k < 3; k++) { const i = o.idx[t + k], j = t + k; for (let e = 0; e < 3; e++) { q.pos[j * 3 + e] = o.pos[i * 3 + e]; q.nor[j * 3 + e] = b.getComponent(e); } for (let e = 0; e < 4; e++) { q.col[j * 4 + e] = o.col[i * 4 + e]; q.soft[j * 4 + e] = o.soft[i * 4 + e]; } q.idx[j] = j; } }
    return q; }
  function addGeo(o, skin = null) { // mirrored here, once and for all
    const n = o.n, v = new ArrayBuffer(n * 36), d = new DataView(v), lim = (x) => half(Math.max(-60000, Math.min(60000, x)));
    for (let i = 0; i < n; i++) { const p = i * 36; d.setFloat32(p, o.pos[i * 3], true); d.setFloat32(p + 4, o.pos[i * 3 + 1], true); d.setFloat32(p + 8, -o.pos[i * 3 + 2], true);
      for (let k = 0; k < 3; k++) d.setInt16(p + 12 + k * 2, Math.round(Math.max(-1, Math.min(1, o.nor[i * 3 + k] || 0)) * 32767) * (k === 2 ? -1 : 1), true); d.setInt16(p + 18, 0, true);
      for (let k = 0; k < 4; k++) { d.setUint16(p + 20 + k * 2, lim(o.col[i * 4 + k]), true); d.setUint16(p + 28 + k * 2, lim(o.soft[i * 4 + k]), true); } }
    const idx = o.idx.slice(); for (let i = 0; i < idx.length; i += 3) { const t = idx[i + 1]; idx[i + 1] = idx[i + 2]; idx[i + 2] = t; }
    geos.push({ n, v: new Uint8Array(v), idx: n > 65535 ? idx : Uint16Array.from(idx), skin }); return geos.length - 1;
  }
  const geoOf = (g, m) => { const k = g.uuid + '|' + (m.flatShading ? 1 : 0) + (m.vertexColors ? 1 : 0) + (m.map ? m.map.uuid : ''); if (!geoAt.has(k)) geoAt.set(k, addGeo(read(g, m, { leafPh: m.customProgramCacheKey?.() === 'lit-leaf' ? 0 : null }))); return geoAt.get(k); };

  // ---------- things that move or change: whole trees of nodes ----------
  const prefabs = [];
  function prefab(name, root, refs = {}, o = {}) {
    const nodes = [], ids = new Map(), label = new Map(Object.entries(refs).filter(([, v]) => v).map(([k, v]) => [v, k]));
    const walk = (x, parent) => {
      if (o.skip?.(x)) return; const id = nodes.length; ids.set(x, id); const n = { x, parent, name: label.get(x) || x.name || '', geo: -1, mat: -1, flags: 0, order: x.renderOrder || 0 }; nodes.push(n);
      if (x.isSprite) { n.mat = matOf(x.material); n.flags |= 4; } else if (x.isMesh) { const m = Array.isArray(x.material) ? x.material[0] : x.material; n.mat = matOf(m); if (!x.isSkinnedMesh) n.geo = geoOf(x.geometry, m); }
      if (x.visible) n.flags |= 1; if (x.castShadow) n.flags |= 2; if (x.isSkinnedMesh) n.flags |= 8;
      for (const c of x.children) walk(c, id); };
    walk(root, -1);
    for (const n of nodes) if (n.x.isSkinnedMesh) { const g = n.x.geometry, J = g.attributes.skinIndex, W = g.attributes.skinWeight, sk = n.x.skeleton, m = n.x.material; const r = read(g, m, { raw4: true }), ji = new Uint8Array(r.n * 4), we = new Float32Array(r.n * 4); for (let i = 0; i < r.n; i++) { ji.set([J.getX(i), J.getY(i), J.getZ(i), J.getW(i)], i * 4); we.set([W.getX(i), W.getY(i), W.getZ(i), W.getW(i)], i * 4); }
      n.geo = addGeo(r, { ji, we, bones: sk.bones.map((b) => ids.get(b)), inv: sk.boneInverses.map((b) => b.clone()) }); }
    prefabs.push({ name, nodes, root: o.root ? 1 : 0 });
  }
  const refsOf = (e) => Object.fromEntries(Object.entries(e).filter(([, v]) => v?.isObject3D));

  // ---------- the scenery that never moves ----------
  const owned = new Set(), hold = (...a) => a.forEach((x) => { if (!x) return; let r = x; while (r.parent && r.parent !== scene) r = r.parent; owned.add(r); }), Q = G.quests, Wn = G.wonders, W = WORLD.world;
  hold(...Object.values(G.wisps).map((w) => w.obj), ...G.braziers.map((b) => b.obj), ...G.brambles.map((b) => b.obj), G.heart.obj, ...G.gloomlings.map((g) => g.obj), G.keeper.model, G.keeper.flame.g, G.player.root, G.motes.points, ...G.sparks.map((s) => s.obj), W.veil, W.lighthouse, W.windmill, W.water, G.ferryStone.mesh, ...W.decoClouds, ...W.grassMeshes, ...Object.values(Q.blossoms).map((b) => b.obj), ...Q.kindling.map((k) => k.obj), ...Wn.lanterns.map((l) => l.obj));
  for (const m of [G.keepsakes, G.voyage, G.missions, G.home, G.backdrop, G.cinder, ...G.extras]) if (m) { const seen = new Set(), dig = (v, d) => { if (!v || typeof v !== 'object' || seen.has(v) || d > 6 || v === G) return; seen.add(v); if (v.isObject3D) { hold(v); return; } if (v.isMaterial || v.isBufferGeometry || v.isTexture || ArrayBuffer.isView(v)) return; for (const k of Object.keys(v)) if (k !== 'G') dig(v[k], d + 1); }; dig(m, 0); }
  for (const c of Q.charges) hold(c.cup || c.water || c.wheel || c.obj); for (const s of Q.plates || []) for (const p of s.plates) hold(p.top); for (const s of Q.plates || []) hold(s.cage); for (const r of Q.runs || []) hold(r.gem, ...r.rings);
  const near = (o) => { const lv = (o.userData.levels || [o.userData.level]).filter(Boolean); return lv.includes('home') || lv.includes('main'); };
  const cells = new Map(), CELL = 44, trees = [], tri = new T.Vector3(), im = new T.Matrix4(), ic = new T.Color(); let report = [];
  function bake(kind, shadow, emissive, dbl, geo, m, matrix, tint) {
    const leaf = kind === 'leaf', r = read(geo, m, { matrix, tint, leafPh: leaf ? matrix.elements[12] * 0.7 + matrix.elements[14] * 0.4 : null }); // each triangle goes to the square it stands in
    const big = kind === 'ground' || kind === 'rock' || r.n > 3000, put = (kx, kz, list) => { const key = [kind, shadow, emissive, dbl, kx, kz].join('|'); let c = cells.get(key); if (!c) cells.set(key, c = { kind, shadow, emissive, dbl, parts: [] }); c.parts.push([r, list]); };
    if (!big) { tri.setFromMatrixPosition(matrix); if (geo.boundingSphere === null) geo.computeBoundingSphere(); tri.copy(geo.boundingSphere.center).applyMatrix4(matrix); put(Math.floor(tri.x / CELL), Math.floor(tri.z / CELL), r.idx); return; }
    const by = new Map(); for (let t = 0; t < r.idx.length; t += 3) { const i = r.idx[t] * 3, k = Math.floor(r.pos[i] / CELL) + '|' + Math.floor(r.pos[i + 2] / CELL); if (!by.has(k)) by.set(k, []); by.get(k).push(r.idx[t], r.idx[t + 1], r.idx[t + 2]); } for (const [k, l] of by) put(...k.split('|').map(Number), l);
  }
  // trees: near and far shapes, each a list of places
  FLORA.thinTrees({ x: 1e6, z: 1e6 }); const farGeo = new Map(kids.filter((o) => o.isInstancedMesh).map((o) => [o, o.geometry])); FLORA.thinTrees({ x: 0, z: -118 }); const c0 = G.player.pos; void c0;
  const nearGeo = new Map(); for (const [x, z] of [[0, 0]].concat(...[-2, -1, 0, 1, 2].map((i) => [-2, -1, 0, 1, 2].map((j) => [i * 40, -118 + j * 40])))) { FLORA.thinTrees({ x, z }); for (const o of kids) if (o.isInstancedMesh && o.geometry !== farGeo.get(o)) nearGeo.set(o, o.geometry); }
  let nStatic = 0; const grounds = new Set(W.grounds.map((g) => g.grp));
  for (const o of kids) {
    if (owned.has(o) && !grounds.has(o) || !near(o) || o.userData.global) continue; if (o.isInstancedMesh && nearGeo.has(o)) { trees.push(o); continue; }
    if (o.isPoints) continue; nStatic++;
    o.traverse((x) => { if (!x.isMesh || !x.visible) return; const m = Array.isArray(x.material) ? x.material[0] : x.material, d = mats[matOf(m)]; if (m.isShaderMaterial || m.transparent) return; const em = m.emissive && (m.emissive.r + m.emissive.g + m.emissive.b) > 0 ? '#' + m.emissive.getHexString() : '';
      const go = (mx, t) => bake(d.kind, x.castShadow ? 1 : 0, em, m.side === T.DoubleSide ? 1 : 0, x.geometry, m, mx, t);
      if (x.isInstancedMesh) for (let i = 0; i < x.count; i++) { x.getMatrixAt(i, im); im.premultiply(x.matrixWorld); if (x.instanceColor) { x.getColorAt(i, ic); ic.multiply(m.color); } else ic.copy(m.color); go(im.clone(), ic.clone()); }
      else go(x.matrixWorld.clone(), m.color); });
  }
  const statics = []; for (const c of cells.values()) { // join the pieces of a square
    let nv = 0, ni = 0; for (const [r, l] of c.parts) { r.map = null; } const pos = [], nor = [], co = [], so = [], idx = [];
    for (const [r, l] of c.parts) { const map = new Map(); for (const i of l) { let j = map.get(i); if (j === undefined) { j = nv++; map.set(i, j); for (let e = 0; e < 3; e++) { pos.push(r.pos[i * 3 + e]); nor.push(r.nor[i * 3 + e]); } for (let e = 0; e < 4; e++) { co.push(r.col[i * 4 + e]); so.push(r.soft[i * 4 + e]); } } idx.push(j); ni++; } }
    statics.push({ ...c, tris: ni / 3, geo: addGeo({ n: nv, pos: Float32Array.from(pos), nor: Float32Array.from(nor), col: Float32Array.from(co), soft: Float32Array.from(so), idx: Uint32Array.from(idx) }) }); }
  const T3 = trees.map((o) => { const m = o.material, L = []; for (let i = 0; i < o.count; i++) { o.getMatrixAt(i, im); im.premultiply(o.matrixWorld); const p = new T.Vector3(), q = new T.Quaternion(), s = new T.Vector3(); im.decompose(p, q, s); if (o.instanceColor) { o.getColorAt(i, ic); ic.multiply(m.color); } else ic.copy(m.color); L.push([p, q, s, ic.clone()]); } const ng = nearGeo.get(o), fg = farGeo.get(o); return { mat: matOf(m, { color: new T.Color(1, 1, 1) }), near: geoOf(ng, m), far: geoOf(fg, m), leaf: m.customProgramCacheKey() === 'lit-leaf' ? 1 : 0, L }; });

  // ---------- the moving things ----------
  for (const k of ['ember', 'gale', 'terra', 'tide']) { const w = G.wisps[k]; prefab('wisp-' + k, w.obj, { face: w.face, glow: w.glow, beam: w.beam, eye0: w.eyes[0], eye1: w.eyes[1] }, { root: 1 }); }
  prefab('brazier', G.braziers[0].obj, refsOf(G.braziers[0]), { root: 1 }); for (let i = 0; i < 4; i++) prefab('bramble' + i, G.brambles[i].obj, {}, { root: 1 });
  prefab('heart', G.heart.obj, { ...refsOf(G.heart), ...Object.fromEntries(G.heart.shards.map((s, i) => ['shard' + i, s])), ...Object.fromEntries(G.heart.runes.map((s, i) => ['rune' + i, s])) }, { root: 1 });
  prefab('gloomling', G.gloomlings[0].obj, refsOf(G.gloomlings[0]), { root: 1 });
  prefab('spark', G.sparks[6].obj, {}, { root: 1 }); prefab('blossom', Q.blossoms['main-tower'].obj, { beam: Q.blossoms['main-tower'].beam }, { root: 1 }); prefab('kindling', Q.kindling[0].obj, refsOf(Q.kindling[0]), { root: 1 }); const L0 = Wn.lanterns[0]; prefab('skylantern', L0.obj, { glow: L0.glow }, { root: 1 });
  const torch = Q.charges.find((c) => c.kind === 'fire'); let tr = torch.cup; while (tr.parent !== scene) tr = tr.parent; prefab('torch', tr, { flame: torch.flame, cup: torch.cup }, { root: 1 });
  prefab('veil', W.veil); prefab('lighthouse', W.lighthouse, { beams: W.beams }); prefab('windmill', W.windmill, Object.fromEntries((W.windmill.userData.blades || []).map((b, i) => ['blade' + i, b]))); prefab('water', W.water); prefab('ferry', G.ferryStone.mesh, { beam: G.ferryStone.beam, glow: G.ferryStone.glow });
  W.decoClouds.slice(0, 8).forEach((c, i) => prefab('cloud' + i, c));
  // people. The browser poses them; what we need is the rest pose, so stop their clips first
  const rest = (root, skel) => { }; void rest;
  G.player.mixer.stopAllAction(); G.keeper.mixer.stopAllAction(); const man = G.player.look.man, sab = G.keeper.person;
  for (const p of [man, sab]) for (const n of ['cape', 'cape2', 'tip']) p.b[n].quaternion.copy(p.b[n].userData.rest);
  for (const [n, o] of [['hero', G.player.model], ['sable', G.keeper.model]]) { const p = n === 'hero' ? man : sab, st = n === 'hero' ? G.player.look.staff : G.keeper.staff; st.position.set(0, 0, 0); st.quaternion.identity(); prefab(n, o, { body: p.body, eyes: p.eyes, shade: p.shade, staff: st, ...Object.fromEntries(Object.entries(p.b).map(([k, v]) => [k, v])) }, { root: 1, skip: (x) => x === G.player.sail || (x.userData.tier && x.userData.tier[0] > 0 && n === 'hero' && !x.visible) }); }
  prefab('sail', G.player.sail, {}, { root: 1 }); const fl = G.player.look.flame; prefab('flame', fl.g, { glow: fl.glow }, { root: 1 });
  // ---------- the clips ----------
  const clips = [], CAST = await import('/src/cast.js'), want = /^(Idle|Running_A|Running_B|Walking_A|Jump_Start|Jump_Idle|Jump_Land|Dodge_Forward|Spellcast_Shoot|Spellcast_Raise|Spellcast_Long|Throw|Hit_A|Cheer|Interact|Death_A|Lie_Idle)$/;
  for (const c of CAST.animations()) { if (!want.test(c.name)) continue; const n = Math.max(2, Math.round(c.duration * 30) + 1), tracks = []; for (const t of c.tracks) { const [node, prop] = [t.name.slice(0, t.name.lastIndexOf('.')), t.name.slice(t.name.lastIndexOf('.') + 1)]; if (!['position', 'quaternion', 'scale'].includes(prop)) continue; const s = t.createInterpolant(), w = prop === 'quaternion' ? 4 : 3, a = new Float32Array(n * w); let move = false; for (let i = 0; i < n; i++) { const r = s.evaluate(c.duration * i / (n - 1)); for (let k = 0; k < w; k++) { a[i * w + k] = r[k]; if (Math.abs(r[k] - a[k]) > 1e-5) move = true; } } if (prop === 'scale' && !move && Math.abs(a[0] - 1) + Math.abs(a[1] - 1) + Math.abs(a[2] - 1) < 1e-3) continue; tracks.push({ node, prop, w, n: move ? n : 1, a }); } clips.push({ name: c.name, dur: c.duration, n, tracks }); }

  // ---------- the lie of the land, and where everything stands ----------
  const box = (x, z) => x > -170 && x < 130 && z > -250 && z < 62, isles = WORLD.ISLANDS.filter((i) => box(i.cx, i.cz) && ['home', 'main', 'keep'].includes(WORLD.LEVEL_OF(i.id)) || ['home', 'main', 'perch', 'step1', 'step2', 'crown', 'keep'].includes(i.id));
  const ringGeo = new Map(); for (const m of G.backdrop.ring) { m.updateMatrixWorld(true); ringGeo.set(m, addGeo(read(m.geometry, m.material, { matrix: m.matrixWorld }))); } // the far horizon
  // ---------- write it all ----------
  str('WISP1'); i32(mats.length); for (const m of mats) { str(m.kind); col(m.color); col(m.emissive); f32(m.opacity); f32(m.rough); f32(m.metal); u8(m.double | m.add << 1 | m.tr << 2); i32(m.extra.length); m.extra.forEach(f32); }
  i32(geos.length); for (const g of geos) { i32(g.n); i32(g.idx.length); u8(g.idx instanceof Uint32Array ? 1 : 0); u8(g.skin ? 1 : 0); raw(g.v); raw(g.idx); if (g.skin) { raw(g.skin.ji); raw(g.skin.we); i32(g.skin.bones.length); for (const b of g.skin.bones) i32(b); const S = new T.Matrix4().makeScale(1, 1, -1); for (const m of g.skin.inv) S.clone().multiply(m).multiply(S).elements.forEach(f32); } }
  i32(statics.length); for (const s of statics) { str(s.kind); u8(s.shadow | s.dbl << 1); col(s.emissive ? new T.Color(s.emissive) : BLACK); i32(s.geo); }
  i32(T3.length); for (const t of T3) { i32(t.mat); i32(t.near); i32(t.far); u8(t.leaf); i32(t.L.length); for (const [p, q, s, c] of t.L) { f32(p.x); f32(p.y); f32(-p.z); f32(-q.x); f32(-q.y); f32(q.z); f32(q.w); vec(s); col(c); } }
  // grass
  const gr = []; for (const g of W.grassMeshes) for (const m of g.children) { const b = m.geometry.attributes.aRoot?.data?.array; if (!b || !box(m.userData.x, m.userData.z)) continue; gr.push([m, b]); }
  i32(gr.length); let blades = 0; for (const [m, b] of gr) { const n = b.length / 8, bb = m.geometry.boundingBox, a = bb.min, z = bb.max; blades += n; i32(n); vec(a); vec(z); for (let i = 0; i < n; i++) { const o = i * 8; for (let k = 0; k < 3; k++) { const lo = a.getComponent(k), hi = z.getComponent(k); u16(Math.round((b[o + k] - lo) / Math.max(1e-6, hi - lo) * 65535)); } const an = b[o + 3] / 6.283185; u16(Math.round((an - Math.floor(an)) * 65535)); u8(Math.min(255, Math.round(b[o + 4] * 100))); for (let k = 0; k < 3; k++) u8(Math.min(255, Math.round(Math.sqrt(Math.max(0, b[o + 5 + k])) * 255))); } }
  i32(prefabs.length); for (const p of prefabs) { str(p.name); i32(p.nodes.length); p.nodes.forEach((n, i) => { const x = n.x; str(n.name); i32(n.parent); const top = i === 0 && p.root; const ps = top ? new T.Vector3() : x.position, q = x.quaternion; f32(ps.x); f32(ps.y); f32(-ps.z); f32(-q.x); f32(-q.y); f32(q.z); f32(q.w); vec(x.scale); i32(n.geo); i32(n.mat); u8(n.flags); i32(n.order); }); }
  i32(clips.length); for (const c of clips) { str(c.name); f32(c.dur); i32(c.n); i32(c.tracks.length); for (const t of c.tracks) { str(t.node); u8(t.prop === 'position' ? 0 : t.prop === 'quaternion' ? 1 : 2); i32(t.n); for (let i = 0; i < t.n; i++) { const a = t.a, o = i * t.w; if (t.w === 4) { f32(-a[o]); f32(-a[o + 1]); f32(a[o + 2]); f32(a[o + 3]); } else { f32(a[o]); f32(a[o + 1]); f32(t.prop === 'position' ? -a[o + 2] : a[o + 2]); } } } }
  i32(ringGeo.size); for (const [m, g] of ringGeo) { i32(g); f32(m.userData.k); }
  // land: a height every half metre
  i32(isles.length); for (const isl of isles) { str(isl.id); str(WORLD.LEVEL_OF(isl.id)); f32(isl.cx); f32(isl.cy); f32(isl.cz); f32(isl.R); f32(isl.S || 1); f32(isl.seed); f32(isl.wob); const S = isl.S || 1, half2 = isl.R * 1.24, n = Math.ceil(half2 * 2 * S / 0.5) + 1; i32(n); f32(half2); for (let j = 0; j < n; j++) for (let i = 0; i < n; i++) f32(WORLD.localH(isl, -half2 + 2 * half2 * i / (n - 1), -half2 + 2 * half2 * j / (n - 1))); }
  const bc = new Set(G.brambles.map((b) => b.col)), cl = WORLD.colliders.filter((c) => box(c.x, c.z) && !bc.has(c) && c.top > -60); i32(cl.length); for (const c of cl) { f32(c.x); f32(c.z); f32(c.r); f32(c.top); f32(c.bottom ?? -1e9); u8(c.camOnly ? 1 : 0); }
  const lp = new Set(Wn.lanterns.map((l) => l.plat)), pf = G.platforms.filter((p) => box(p.x, p.z) && !lp.has(p) && p !== G.ferryStone && p.solid && !p.bounce); i32(pf.length); for (const p of pf) { f32(p.x); f32(p.z); f32(p.r); f32(p.top); f32(p.bottom ?? p.top - 0.5); }
  const rp = WORLD.ramps.filter((r) => box(r.a.x, r.a.z)); i32(rp.length); for (const r of rp) { vec(r.a); vec(r.b); f32(r.w); }
  const spots = {}, spot = (k, ...v) => { spots[k] = v; }; for (const k in G.wisps) spot('wisp-' + k, G.wisps[k].home); spot('braziers', ...G.braziers.map((b) => b.pos)); spot('brambles', ...G.brambles.filter((b) => b.group === 0).map((b) => b.pos)); spot('heart', G.heart.pos); spot('gloomlings', ...G.gloomlings.slice(0, 12).map((g) => g.home)); spot('sable', G.keeper.pos);
  spot('sparks', ...G.sparks.filter((s) => box(s.pos.x, s.pos.z)).map((s) => s.pos)); const B = Q.blossoms; spot('blossom-torch', B['main-torch'].pos); spot('blossom-tower', B['main-tower'].pos); spot('blossom-lantern', B['main-lantern'].pos); spot('kindling', ...Q.kindling.filter((k) => box(k.pos.x, k.pos.z)).map((k) => k.pos)); spot('kindling-rise', new T.Vector3(0, Q.kindling[0].rise, 0)); spot('torches', ...Q.charges.filter((c) => c.kind === 'fire' && box(c.pos.x, c.pos.z)).map((c) => c.pos)); spot('skylanterns', ...Wn.lanterns.map((l) => new T.Vector3(l.home.x, l.home.y, l.home.z))); spot('skylantern-ceil', new T.Vector3(0, Wn.lanterns[0].ceil, 0)); spot('tree', Wn.leafAt); spot('crown', WORLD.P('crown', 0, 0, 1.3)); spot('ferry', new T.Vector3(G.ferryStone.x, G.ferryStone.top, G.ferryStone.z)); spot('start-home', WORLD.P('home', 3, 8)); spot('start-main', WORLD.P('main', 0, 47)); spot('pond', WORLD.P('main', WORLD.POND.lx, WORLD.POND.lz)); spot('seed-crown', WORLD.P('main', 29, 23)); spot('windmill', W.windmill.position); spot('lighthouse', W.lighthouse.position); spot('sun', new T.Vector3(-0.55, 0.62, 0.56)); spot('sundir', G.backdrop.dir);
  const mo = []; for (let i = 0; i < G.motes.fixedCount; i++) if (['home', 'main'].includes(G.motes.lv[i])) mo.push(G.motes.base[i]); spot('motes', ...mo);
  i32(Object.keys(spots).length); for (const k in spots) { str(k); i32(spots[k].length); spots[k].forEach(vec); }
  report = { bytes: at, mats: mats.map((m) => m.kind).join(' '), geos: geos.length, verts: geos.reduce((a, g) => a + g.n, 0), tris: geos.reduce((a, g) => a + g.idx.length / 3, 0), statics: statics.length, staticObjs: nStatic, kinds: Object.entries(statics.reduce((a, s) => (a[s.kind] = (a[s.kind] || 0) + s.tris, a), {})), trees: T3.length, treeCount: T3.reduce((a, t) => a + t.L.length, 0) / 2, blades, prefabs: prefabs.map((p) => p.name + ':' + p.nodes.length).join(' '), clips: clips.map((c) => c.name + ' ' + c.dur.toFixed(2)).join(', '), isles: isles.map((i) => i.id).join(' '), colliders: cl.length, platforms: pf.length, ramps: rp.length, spots: Object.entries(spots).map(([k, v]) => k + '×' + v.length).join(' '), glow: 0 };
  window.__out = new Uint8Array(buf, 0, at); return report;
}

(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), p = await b.newPage({ viewport: { width: 320, height: 180 } });
  p.on('pageerror', (e) => console.log('ERR', e.message)); p.on('console', (m) => { if (m.type() === 'error') console.log('console:', m.text()); });
  // the game drops its copies of the grass and the people once the graphics card has them: here they must stay
  await p.route(/src\/(shaders|cast)\.js/, async (r) => { const f = await r.fetch(); r.fulfill({ response: f, body: (await f.text()).replaceAll('this.array = null;', '') }); });
  await p.goto(`http://localhost:${PORT}/index.html?fresh=1&autostart=1&cp=main&q=2&sim=1&nodyn=1`); await p.waitForFunction(() => window.__G?.ready, null, { timeout: 170000 });
  console.log(await p.evaluate(inPage)); const n = await p.evaluate(() => window.__out.length), parts = []; for (let i = 0; i < n; i += 4e6) parts.push(Buffer.from(await p.evaluate(([i]) => { const a = window.__out.subarray(i, i + 4e6); let s = ''; for (let k = 0; k < a.length; k += 32768) s += String.fromCharCode.apply(null, a.subarray(k, k + 32768)); return btoa(s); }, [i]), 'base64'));
  const all = Buffer.concat(parts), gz = zlib.gzipSync(all, { level: 9 }); fs.mkdirSync(path.dirname(OUT), { recursive: true }); fs.writeFileSync(OUT, gz); console.log('wrote', OUT, all.length, '->', gz.length); await b.close();
})();

// The language itself: every line printed here must come out the same from Node and from the translated C#. Run with test.sh.
import { counter, bump, Shape, Box, table as T2, later } from './other.js';
const out = [], say = (...a) => out.push(a.map((x) => (typeof x === 'string' ? x : JSON.stringify(x))).join(' '));
// numbers and text
say(0.1 + 0.2, 1 / 3, 1e21, 1e-7, 123456789012, -0.5, (1234.5678).toFixed(2), (0.5).toFixed(0), (2.5).toFixed(0), `${1e21} ${1e-7} ${-0} ${NaN} ${1 / 0}`);
say(7 % 3, -7 % 3, 5.5 % 2, 2 ** 10, 7 >> 1, -7 >>> 28, 5 & 3, 5 | 3, 5 ^ 3, ~5, 1 << 31, (1 << 31) >>> 0, Math.round(-0.5), Math.round(2.5), Math.sign(-3), Math.hypot(3, 4), Math.max(1, 5, 3), Math.min(...[4, 2, 8]));
say('5' * 2, '5' + 2, 1 + null, +'', +'abc' || 'nan', !!'', !!'0', null ?? 'x', 0 ?? 'x', 0 || 'x', '' || 'y', ({}).q?.a ?? 'none');
say(1 == '1', null == undefined, null == 0, 'a' < 'b', '10' < '9', 10 < '9', [1] == 1, NaN === NaN);
say('Hello world'.replace('o', '0'), 'a-b-c'.replaceAll('-', '+'), 'a1b22'.replace(/\d+/g, (m) => `<${m}>`), 'the Heart'.replace(/^the /, ''), 'x'.padStart(3, '.'), 'abc'.slice(-2), 'abc'.at(-1), 'a,b,,c'.split(','), 'abc'.split(''), 'AbC'.toLowerCase(), 'abc'[1], 'abc'.length, 'abcabc'.lastIndexOf('b'), 'x'.repeat(3), 'abc'.charCodeAt(1), ' t '.trim(), 'Running_A'.match(/^(Running|Walking)/)?.[1], /fan/i.test('FANfare'), 'abc'.includes('bc'), 'abc'.indexOf('z'));
// lists
const L = [5, 3, 9, 1]; say(L.slice().sort(), [10, 9, 1].sort(), L.slice().sort((a, b) => a - b), L.map((x, i) => x * i), L.filter((x) => x > 2), L.reduce((a, b) => a + b, 0), L.indexOf(9), L.find((x) => x > 5), L.findIndex((x) => x === 1), L.some((x) => x > 8), L.every((x) => x > 0), L.includes(3));
say(L.splice(1, 2), L, L.concat([1], 2), [...L, ...'ab'], [1, [2, [3]]].flat(), [1, [2, [3]]].flat(9), [1, 2].flatMap((x) => [x, x * 2]), Array.from({ length: 3 }, (_, i) => i * i), new Array(3).fill(7), [3, 1, 2].reverse(), L.join('-'), [[1, 2], [3, 4]].map(([a, b]) => a * b), [1, 2, 3].at(-1));
L.length = 0; L[3] = 1; say(L.length, L[0] === undefined, Array.isArray(L)); { const a = [1, 2, 3]; a.push(4, 5); a.unshift(0); say(a.shift(), a.pop(), a); }
const same = [{ k: 1, n: 'a' }, { k: 0, n: 'b' }, { k: 1, n: 'c' }, { k: 0, n: 'd' }].sort((a, b) => a.k - b.k).map((x) => x.n).join(''); say(same);
// objects
const o = { a: 1, 'b c': 2, ['d' + 1]: 3, get e() { return this.a * 10; }, f(x) { return this.a + x; } }; o.z = 5; delete o['b c']; say(Object.keys(o), o.e, o.f(2), 'a' in o, 'q' in o, Object.entries({ x: 1, y: 2 }), Object.values({ x: 1, y: 2 }), { ...o, a: 9 }.a, Object.assign({}, { p: 1 }, null, { q: 2 }));
const { a: aa, nope = 7, ...rest } = { a: 1, b: 2, c: 3 }; const [p, , q = 4, ...tail] = [1, 2, undefined, 5, 6]; say(aa, nope, rest, p, q, tail); for (const k in { m: 1, n: 2 }) say(k); { let x = 1, y = 2; [x, y] = [y, x]; say(x, y); }
const by = {}; for (let i = 0; i < 40; i++) by['k' + (i * 7) % 40] = i; say(Object.keys(by).length, by.k7, Object.keys(by).slice(0, 4)); { const num = {}; num[3] = 'c'; num[1] = 'a'; num.x = 'x'; say(num[3], num['1'], Object.keys(num)); }
o.a++; o.a += 5; o.g ??= 4; o.g ||= 5; o.g &&= 6; say(o.a, o.g, o.a++ + ++o.a, o?.f?.(1), o.nothing?.(1) ?? 'no');
// closures, defaults, rest, spread, this
const fs = []; for (let i = 0; i < 3; i++) fs.push(() => i); say(fs.map((f) => f())); function sum(...n) { return n.reduce((a, b) => a + b, 0); } say(sum(...[1, 2, 3], 4), ((a, b = a * 2, { c = 3 } = {}) => a + b + c)(1), (function () { return typeof this; }).call('s') !== '');
let n = 0; const inc = () => ++n; inc(); inc(); say(n, counter, bump(), counter, T2.a.b); { let s = 0; for (const x of [1, 2, 3, 4, 5]) { if (x === 2) continue; if (x === 5) break; s += x; } say(s); } { let i = 0; do i++; while (i < 5); while (i > 2) i--; say(i); }
const kind = (x) => { switch (x) { case 1: case 2: return 'low'; case 3: { const t = 'three'; return t; } default: return 'other'; } }; say(kind(1), kind(2), kind(3), kind('1'));
// classes
const b = new Box(2, 3); say(b.area, b.name(), b.tall, b instanceof Shape, b instanceof Box, b.constructor === Box, Box.made, b.tag, b.say('hi')); b.area = 50; say(b.w, Object.keys(b)); b.name = () => 'own'; say(b.name(), new Shape().name(), typeof Box, typeof b, typeof b.say, typeof undefined, typeof null);
class Local extends Box { constructor() { super(4, 4); this.extra = [...'xy']; } name() { return super.name() + '!'; } get area() { return this.w * this.h + 1; } } const lo = new Local(); say(lo.name(), lo.area, lo.extra);
// Map, Set, errors, JSON, waiting
const m = new Map([['a', 1], ['b', 2]]); m.set('c', 3).delete('a'); say([...m], m.get('b'), m.has('a'), m.size, [...m.keys()], [...m.values()].map((x) => x + 1)); const st = new Set([1, 2, 2, 3]); st.add(9); for (const x of st) if (x < 3) st.delete(x); say([...st], st.size); for (const [k, v] of m) say(k, v);
try { null.x; } catch (e) { say('caught'); } finally { say('finally'); } try { throw new Error('mine'); } catch (e) { say(e.message); } const wm = new WeakMap(); wm.set(o, 5); say(wm.get(o), wm.has({}));
say(JSON.stringify({ a: [1, 'x"\n', null, undefined, NaN], b: undefined, c: { d: true } }), JSON.parse('{"a":[1,2,{"b":"\\u0041\\n"}],"c":-1.5e2}'), JSON.parse(JSON.stringify({ 2: 'b', 1: 'a', z: 0 })));
const f32 = new Float32Array([0.1, 2]); f32.set([5], 1); say(f32[0], f32[1], f32.length, new Uint8Array([300, -1])[0], new Int16Array(2).fill(3)[1], [...new Uint16Array([1, 2]).slice(1)]); const u = new Float32Array(new Float32Array([1, 2, 3]).buffer, 4, 2); say(u[0], u.length);
{ let t = '', i = 0; for (;;) { if (i > 3) break; t += i++ ? ',' + i : i; } say(t); const g = (x) => x > 0 && 'pos' || x < 0 && 'neg' || 'zero'; say(g(1), g(-1), g(0)); let z; say(z === undefined, (z = 5, z + 1), void 0 === undefined, z > 3 ? z < 10 ? 'mid' : 'hi' : 'lo'); }
{ const v = { x: 1, y: { z: 2 } }; const { y: { z } } = v; const key = 'x'; v[key] += 2; v.y.z *= 3; say(z, v, v[key]--, v.x); const arr = [1, 2, 3]; arr[1] += 5; arr[arr.length - 1]++; say(arr, arr[-1] === undefined, arr['1']); let c = 0; const next = () => c++; const w = [0, 0, 0]; w[next()] += 1; w[next()] += 1; say(w, c); }
{ const s = 'ok'; say(s, String(12), String([1, 2]), Number('0x10'), parseInt('12px', 10), parseFloat('1.5em'), isNaN(NaN), [undefined, null, 1].join('|'), `${[1, 2]}`, `${null}`, 1 + [2], (5).toString(), (255).toString(16)); }
{ const near = (x, z, y = 1e9, snap = false) => (snap ? -1 : x + z + (y > 100 ? 0 : y)), it = { hh: 3, ww: undefined }; delete it.ww; const bare = {}; it.hh += 2; const miss = bare.hh, sum = bare.hh + 1, or = bare.hh || 7, dflt = bare.hh ?? 8; say(near(1, 2), near(it.hh, 1, 5), near(1, 1, 1, true), near(1, 2, bare.hh), miss === undefined, sum, or, dflt, it.hh ?? 9, bare.hh === it.hh, it.hh === 5, `${bare.hh}`, [bare.hh].length, typeof bare.hh, bare.hh > 1, it.hh++, ++it.hh, it.hh--, it.hh); const take = (o) => o.hh, use = [near, take]; say(take(bare) ?? 'gone', use[0](1, 2), use[0](1, 2, undefined), use[0](1, 2, 3), [4, 5].map(near)); }
{ const twice = { a: 1, sand: 2, b: 3, sand: 4 }; say(twice.sand, Object.keys(twice).join(), JSON.stringify(twice)); } // a name given twice: the last one counts, in the first one's place
// waiting comes last: here it is over at once, in a browser a moment later
(async () => { const v = await later(5); say('later', v); try { await later(-1); } catch (e) { say('refused', e.message); } })();
setTimeout(() => console.log(out.join('\n')), 5);

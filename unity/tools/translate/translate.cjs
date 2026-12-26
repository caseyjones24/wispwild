// Writes the browser game's logic as C# for the Unity version: node unity/tools/translate/translate.cjs [folder to write to]
// native.json also says what is always a number though the code alone does not prove it: `numbers` (properties), `maths` (parameters of a function).
// --src=<folder> reads another folder instead (test/ checks the language itself this way). --needs lists what the code asks of three and the browser. --check makes C# that reports a value the translator took for a number and is not.
// Modules listed in native.json are left out; their C# is written by hand, and anything still missing from it becomes a stub that says so once.
const fs = require('fs'), path = require('path'), { readModule } = require('./scope.cjs'), { Emitter } = require('./emit.cjs');
const root = path.join(__dirname, '../../..'), from = process.argv.find((a) => a.startsWith('--src='))?.slice(6), src = from ? path.resolve(from) : path.join(root, 'src'), scripts = path.join(root, 'unity/Assets/Scripts'), out = path.resolve(process.argv[2] || path.join(scripts, 'Gen')), native = JSON.parse(fs.readFileSync(path.join(__dirname, 'native.json'), 'utf8')).modules;

const mods = {}; for (const f of fs.readdirSync(src).filter((f) => f.endsWith('.js')).sort()) { const m = readModule(path.join(src, f), fs.readFileSync(path.join(src, f), 'utf8')); mods[m.name] = m; }
const sure = JSON.parse(fs.readFileSync(path.join(__dirname, 'native.json'), 'utf8')), e = new Emitter(mods, native, process.argv.includes('--check'), sure.numbers, sure.maths), list = Object.values(mods).filter((m) => !native.includes(m.name)); for (const m of list) e.module(m);

// names the hand-written C# uses as N.something need a number too
const hand = fs.existsSync(path.join(scripts, 'Js')) ? fs.readdirSync(path.join(scripts, 'Js')).filter((f) => f.endsWith('.cs')).map((f) => fs.readFileSync(path.join(scripts, 'Js', f), 'utf8')).join('\n') : ''; for (const [, n] of hand.matchAll(/\bN\.@?([A-Za-z_]\w*)/g)) if (![...e.props.values()].includes(n) && n !== 'Names') e.prop(n);
fs.rmSync(out, { recursive: true, force: true }); fs.mkdirSync(out, { recursive: true }); let size = 0; const write = (f, s) => { size += s.length; fs.writeFileSync(path.join(out, f), s); };
for (const m of list) write(`${m.name}.cs`, e.finish(m));
const p = [...e.props]; write('Names.cs', `// Written by unity/tools/translate: a number for every property name.\nnamespace Wisp.Js {\npublic static class N {\npublic const int ${p.map(([, c], i) => `${c} = ${i}`).join(',\n')};\npublic static readonly string[] Names = { ${p.map(([n]) => JSON.stringify(n)).join(', ')} };\n}\n}\n`);
write('All.cs', `// Written by unity/tools/translate.\nnamespace Wisp.Js { public static class All { public static void Init() { M_main.Init(); } } }\n`);
let stubs = ''; const by = {}; for (const [k, u] of e.nat) { const [m, f] = k.split('.'); (by[m] ||= []).push([f, u]); } for (const m of native) { const cls = hand.match(new RegExp(`class Nat_${m}\\b[\\s\\S]*?\\n  }\\n`))?.[0] || ''; stubs += `public static partial class Nat_${m} {\n`; for (const [f, u] of by[m] || []) { if (u.call && !new RegExp(`\\b${f}\\(`).test(cls)) stubs += `public static Val ${f}(params Val[] a) { return J.Missing("${m}.${f}"); }\n`; if (u.value && !new RegExp(`\\b${f}_v\\b`).test(cls)) stubs += `public static Val ${f}_v { get { return J.Missing("${m}.${f}"); } }\n`; } stubs += '}\n'; }
write('Stubs.cs', `// Written by unity/tools/translate: hand-written functions that do not exist yet.\nnamespace Wisp.Js {\n${stubs}}\n`);
console.log(`${list.length} modules, ${Math.round(size / 1024)} KB of C#, ${p.length} property names, ${e.problems.length} problems`); for (const x of e.problems.slice(0, 40)) console.log('  ', x);
if (process.argv.includes('--needs')) { console.log('\nthree:', [...e.three.keys()].sort().join(', ')); console.log('\nlib:', [...e.lib.keys()].sort().join(', ')); }

// Puts the browser game's page (index.html), its style sheet and the fonts into one file for Unity: unity/Assets/Resources/page.bytes.
//   node unity/tools/page.cjs [folder with Sans.ttf, SansItalic.ttf, SansBold.ttf and Signs.ttf]
// Run it again after index.html or style.css changed. Without a folder the plain face and the signs already in the file are kept: a browser takes
// them from the computer it runs on (Trebuchet, Segoe), which may not be shipped, so here they are Fira Sans and a few signs of DejaVu Sans.
// Layout of the file: how many parts, then for each part its name and its contents, each with its length in front (little-endian numbers).
const fs = require('fs'), path = require('path'), root = path.join(__dirname, '../..'), out = path.join(__dirname, '../Assets/Resources/page.bytes'), fonts = path.join(__dirname, '../Assets/Resources/Fonts');
const parts = new Map(); if (fs.existsSync(out)) { const b = fs.readFileSync(out); let at = 4; for (let n = b.readInt32LE(0); n > 0; n--) { const read = () => { const l = b.readInt32LE(at); at += 4 + l; return b.subarray(at - l, at); }; const name = read().toString(); parts.set(name, Buffer.from(read())); } }
const html = fs.readFileSync(path.join(root, 'index.html'), 'utf8'), body = html.slice(html.indexOf('<body>') + 6, html.indexOf('</body>')).replace(/<script[\s\S]*?<\/script>/g, '');
parts.set('page', Buffer.from(body.trim())); parts.set('look', Buffer.from(fs.readFileSync(path.join(root, 'style.css'), 'utf8').replace(/@font-face\s*{[^}]*}\s*/g, '')));
for (const f of ['Regular', 'Italic', 'Medium', 'Bold', 'CapsMedium', 'CapsBold']) parts.set(f, fs.readFileSync(path.join(fonts, f + '.ttf')));
for (const f of ['Sans', 'SansItalic', 'SansBold', 'Signs']) { if (process.argv[2]) parts.set(f, fs.readFileSync(path.join(process.argv[2], f + '.ttf'))); else if (!parts.has(f)) { console.error(`${f}.ttf is missing: name the folder it is in`); process.exit(1); } }
const len = (n) => { const b = Buffer.alloc(4); b.writeInt32LE(n); return b; }, list = [len(parts.size)]; for (const [k, v] of parts) { const n = Buffer.from(k); list.push(len(n.length), n, len(v.length), v); }
fs.writeFileSync(out, Buffer.concat(list)); console.log(`${path.relative(root, out)}: ${[...parts.keys()].join(', ')}, ${Math.round(fs.statSync(out).size / 1024)} KB`);

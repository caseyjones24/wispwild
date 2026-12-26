// Writes the modules scope.cjs has read as C#. Values whose kind is plain from the code become real numbers, truths and strings;
// everything else is a Val (see Assets/Scripts/Js/Core.cs, which holds J, Obj, Arr, Fn and Cls).
const { names, isFn } = require('./scope.cjs');

const CT = { num: 'double', bool: 'bool', str: 'string', val: 'Val' }, MAXP = 6;
const KEYWORDS = new Set('abstract as base bool break byte case catch char checked class const continue decimal default delegate do double else enum event explicit extern false finally fixed float for foreach goto if implicit in int interface internal is lock long namespace new null object operator out override params private protected public readonly ref return sbyte sealed short sizeof stackalloc static string struct switch this throw true try typeof uint ulong unchecked unsafe ushort using virtual void volatile while'.split(' '));
const ARITH = { '-': 1, '*': 1, '/': 1, '%': 1, '**': 1, '|': 1, '&': 1, '^': 1, '<<': 1, '>>': 1, '>>>': 1 }, COMPARE = { '===': 1, '!==': 1, '==': 1, '!=': 1, '<': 1, '>': 1, '<=': 1, '>=': 1, in: 1, instanceof: 1 };
// methods of three and of the language that give a number whatever they are called on
const NUMDO = ['distanceTo', 'distanceToSquared', 'lengthSq', 'length', 'dot', 'angleTo', 'indexOf', 'lastIndexOf', 'findIndex', 'charCodeAt', 'getHex', 'getX', 'getY', 'getZ', 'manhattanDistanceTo'];
const NUMFN = new Set(['parseInt', 'parseFloat', 'Number']), GLOBALS = new Set(['document', 'window', 'localStorage', 'sessionStorage', 'location', 'navigator', 'performance']);
const join = (a, b) => (!a ? b : !b ? a : a === b ? a : 'val');

class Emitter {
  constructor(mods, native, check = false, numbers = [], maths = {}) { this.check = check; this.maths = maths; this.numbers = new Set(numbers); this.mods = mods; this.native = new Set(native); this.props = new Map(); this.problems = []; this.nat = new Map(); this.three = new Map(); this.lib = new Map(); this.link(); this.infer(); }

  // ---- whole program: an import is the thing itself ----
  link() { for (const m of Object.values(this.mods)) for (const b of m.scope.vars.values()) if (b.kind === 'import' && b.from in this.mods && !this.native.has(b.from) && b.imported !== '*') { const r = this.mods[b.from].exports.get(b.imported); if (!r) continue; b.real = r; r.refs.push(...b.refs); r.asValue ||= b.asValue; r.shared = true; } }
  real(b) { while (b?.real) b = b.real; return b; }
  of(n) { return n.type === 'Identifier' ? this.real(n._b) : null; }

  // ---- what kind each name and function gives ----
  static returns(fn) { if (fn._returns) return fn._returns; const out = []; const go = (n) => { if (!n || typeof n !== 'object') return; if (Array.isArray(n)) return n.forEach(go); if (!n.type || (isFn(n) && n !== fn) || n.type === 'ClassDeclaration') return; if (n.type === 'ReturnStatement') out.push(n); for (const k in n) if (k[0] !== '_' && k !== 'loc') go(n[k]); }; go(fn.body); return fn._returns = out; }
  static ends(s) { if (!s) return false; switch (s.type) { case 'ReturnStatement': case 'ThrowStatement': return true; case 'BlockStatement': return s.body.some(Emitter.ends); case 'IfStatement': return Emitter.ends(s.consequent) && Emitter.ends(s.alternate); } return false; }
  known(b) { return b && b.func && !b.writes && (b.top || !b.asValue || b.func.type === 'FunctionDeclaration') ? b.func : null; }
  infer() {
    const binds = new Set(), funcs = new Set(); for (const m of Object.values(this.mods)) { const eat = (s) => { for (const b of s.vars.values()) if (b.kind !== 'import') binds.add(b); }; const seen = new Set(); const go = (n) => { if (!n || typeof n !== 'object') return; if (Array.isArray(n)) return n.forEach(go); if (!n.type) return; for (const s of [n._s, n._scope]) if (s && !seen.has(s)) { seen.add(s); eat(s); } for (const k in n) if (k[0] !== '_' && k !== 'loc') go(n[k]); }; eat(m.scope); go(m.ast); }
    for (const b of binds) { b.type = null; b.sens = b.refs.some(Emitter.sens); const f = this.known(b); if (f) { funcs.add(f); f._ret = null; f._closed = !f.async && f.params.length <= MAXP + 2 && !f.params.some((p) => p.type === 'RestElement'); f._b = b; f._sens = b.refs.some((r) => r._p?.type === 'CallExpression' && Emitter.sens(r._p)); if (f._closed) f.params.forEach((p, i) => { const id = Emitter.plain(p); if (id) { id._b.from_ = [f, i, p.right]; if (b.top && this.maths[`${b.mod.name}.${b.name}`]?.split(' ').includes(id.name)) id._b.sure = 'num'; } }); } }
    for (const b of binds) if (b.sure) b.type = b.sure;
    // what every property of a name is ever set to, anywhere: a name only ever given numbers reads as a number
    const props = this.ptypes = new Map(), wrote = new Map(), put = (k, v) => { if (!wrote.has(k)) { wrote.set(k, []); props.set(k, null); } wrote.get(k).push(v); };
    for (const m of Object.values(this.mods)) { const go = (n) => { if (!n || typeof n !== 'object') return; if (Array.isArray(n)) return n.forEach(go); if (!n.type) return;
      if (n.type === 'ObjectExpression') { for (const p of n.properties) if (p.type === 'Property' && !p.computed) put(String(p.key.name ?? p.key.value), p.kind === 'init' ? p.value : 'val'); }
      else if (n.type === 'AssignmentExpression' && n.left.type === 'MemberExpression') { const l = n.left; if (!l.computed) put(l.property.name, n); else if (l.property.type === 'Literal') put(String(l.property.value), n); }
      else if (n.type === 'UpdateExpression' && n.argument.type === 'MemberExpression' && !n.argument.computed) put(n.argument.property.name, 'num');
      else if (n.type === 'MethodDefinition') put(String(n.key.name ?? n.key.value), 'val');
      else if (n.type === 'ArrayPattern') { for (const e of n.elements) if (e?.type === 'MemberExpression' && !e.computed) put(e.property.name, 'val'); } else if (n.type === 'ObjectPattern') { for (const e of n.properties) if (e.value?.type === 'MemberExpression' && !e.value.computed) put(e.value.property.name, 'val'); }
      for (const k in n) if (k[0] !== '_' && k !== 'loc') go(n[k]); }; go(m.ast); }
    for (const k of wrote.keys()) if (this.numbers.has(k)) { wrote.delete(k); props.set(k, 'num'); } for (const k of this.numbers) props.set(k, 'num');
    // a method every class of the game writes so that it gives a number
    const ways = this.gives = new Map(); for (const m of Object.values(this.mods)) for (const c of m.classes) for (const d of c.body.body) if (d.type === 'MethodDefinition' && d.kind === 'method' && !d.computed) { const k = String(d.key.name ?? d.key.value); if (!ways.has(k)) ways.set(k, { fns: [], t: null }); ways.get(k).fns.push(d.value); } for (const [k, w] of ways) if (wrote.get(k)?.some((v) => v !== 'val') || w.fns.some((f) => f.async)) w.t = 'val'; for (const k of NUMDO) ways.set(k, { fns: [], t: 'num' });
    const given = (t, a, now) => join(t, typeof a === 'string' ? a : a.type === 'AssignmentExpression' ? (a.operator === '=' ? this.ty(a.right) : a.operator === '+=' ? this.plus(now, this.ty(a.right)) : /^(\|\||&&|\?\?)=$/.test(a.operator) ? this.ty(a.right) : 'num') : this.ty(a));
    for (let round = 0, more = true; more && round < 200; round++) { more = false;
      for (const [k, list] of wrote) { let t = props.get(k); if (t === 'val') continue; for (const a of list) t = given(t, a, props.get(k)); if (t !== props.get(k)) { props.set(k, t); more = true; } }
      for (const b of binds) { if (b.func || b.cls || b.type === 'val' || b.sure) continue; let t = b.type; const list = b.from_ ? b.assigns.slice(1) : b.assigns;
        for (const a of list) { t = given(t, a, b.type); if (b.sens && typeof a !== 'string' && this.maybe(a.type === 'AssignmentExpression' ? a.right : a)) t = 'val'; }
        if (b.from_) { const [f, at, dflt] = b.from_; if (dflt) t = join(t, this.ty(dflt)); for (const r of f._b.refs) { const call = r._p; if (call?.type !== 'CallExpression' || r._k !== 'callee') continue; if (call.arguments.slice(0, at + 1).some((a) => a.type === 'SpreadElement')) { t = join(t, 'val'); continue; } const arg = call.arguments[at]; t = join(t, arg ? this.ty(arg) : dflt ? t : 'val'); if (arg && (dflt || b.sens) && this.maybe(arg)) t = 'val'; } if (f._b.asValue && t && (t !== 'num' || b.sens)) t = 'val'; }
        if (!list.length && !b.from_) t = 'val'; if (t !== b.type) { b.type = t; more = true; } }
      for (const w of ways.values()) { let t = w.t; for (const f of w.fns) { for (const r of Emitter.returns(f)) t = join(t, r.argument ? this.ty(r.argument) : 'val'); if (!Emitter.ends(f.body)) t = 'val'; } if (t !== w.t) { w.t = t; more = true; } }
      for (const f of funcs) { let t = f._ret; if (f.async) t = 'val'; else if (f.body.type !== 'BlockStatement') t = join(t, this.ty(f.body)); else { for (const r of Emitter.returns(f)) t = join(t, r.argument ? this.ty(r.argument) : 'val'); if (!Emitter.ends(f.body)) t = 'val'; } if (f._sens && t === 'num' && (f.body.type !== 'BlockStatement' ? [f.body] : Emitter.returns(f).map((r) => r.argument)).some((r) => this.maybe(r))) t = 'val'; if (t !== f._ret) { f._ret = t; more = true; } } }
    for (const b of binds) b.type ||= 'val'; for (const f of funcs) f._ret ||= 'val'; for (const [k, t] of props) if (t !== 'num') props.set(k, 'val');
  }
  // is it told apart here whether this is there at all: x ?? y, x === undefined, typeof x
  static sens(n) { const p = n._p; if (!p) return false; const none = (x) => (x.type === 'Identifier' && x.name === 'undefined') || (x.type === 'Literal' && x.value === null && !x.regex); return (p.type === 'LogicalExpression' && p.operator === '??' && n._k === 'left') || (p.type === 'BinaryExpression' && /^[=!]==?$/.test(p.operator) && none(n._k === 'left' ? p.right : p.left)) || (p.type === 'UnaryExpression' && p.operator === 'typeof') || (p.type === 'AssignmentExpression' && p.operator === '??=' && (n._k === 'left' || n._k === 'target')); }
  // a number that may not be there
  maybe(n, deep = 0) { if (!n || deep > 4) return false; switch (n.type) { case 'MemberExpression': return this.nprop(n); case 'ConditionalExpression': return this.maybe(n.consequent, deep + 1) || this.maybe(n.alternate, deep + 1); case 'LogicalExpression': return this.maybe(n.right, deep + 1) || (n.operator === '&&' && this.maybe(n.left, deep + 1)); case 'Identifier': { const b = n._b && this.real(n._b); return !!b && !b.func && !b.cls && b.assigns.some((a) => typeof a !== 'string' && this.maybe(a.type === 'AssignmentExpression' ? a.right : a, deep + 1)); } } return false; }
  nprop(n) { return n.type === 'MemberExpression' && !n.computed && !n.optional && n.property.name !== 'length' && !(n.object.type === 'Identifier' && (!n.object._b || this.isNs(n.object))) && this.ptypes.get(n.property.name) === 'num'; }
  // a parameter that can be a plain C# one: a name, or a name with a plain number, truth or text to fall back on
  static plain(p) { return p.type === 'Identifier' ? p : p.type === 'AssignmentPattern' && p.left.type === 'Identifier' && (p.right.type === 'Literal' && p.right.value !== null && !p.right.regex || (p.right.type === 'UnaryExpression' && p.right.operator === '-' && p.right.argument.type === 'Literal') || (p.right.type === 'Identifier' && p.right.name === 'Infinity')) ? p.left : null; }
  typed(f, p) { const id = f._closed && Emitter.plain(p); return id && (p.type === 'Identifier' || id._b.type !== 'val') ? id._b : null; }
  plus(a, b) { return !a || !b ? a || b : a === 'str' || b === 'str' ? 'str' : (a === 'num' || a === 'bool') && (b === 'num' || b === 'bool') ? 'num' : 'val'; }
  ty(n) { switch (n.type) {
    case 'Literal': return typeof n.value === 'number' ? 'num' : typeof n.value === 'string' ? 'str' : typeof n.value === 'boolean' ? 'bool' : 'val';
    case 'TemplateLiteral': return 'str'; case 'UpdateExpression': return 'num'; case 'SequenceExpression': return this.ty(n.expressions.at(-1));
    case 'UnaryExpression': return n.operator === '!' || n.operator === 'delete' ? 'bool' : n.operator === 'typeof' ? 'str' : n.operator === 'void' ? 'val' : 'num';
    case 'BinaryExpression': return ARITH[n.operator] ? 'num' : COMPARE[n.operator] ? 'bool' : this.plus(this.ty(n.left), this.ty(n.right));
    case 'ConditionalExpression': return join(this.ty(n.consequent), this.ty(n.alternate)); case 'LogicalExpression': return join(this.ty(n.left), this.ty(n.right));
    case 'Identifier': { if (!n._b) return n.name === 'NaN' || n.name === 'Infinity' ? 'num' : 'val'; const b = this.real(n._b); return b.func || b.cls || b.kind === 'import' ? 'val' : b.type; }
    case 'AssignmentExpression': if (n.left.type === 'Identifier') { const b = this.of(n.left); return b ? b.type : 'val'; } return n.operator === '=' ? (this.ty(n.right) === 'num' ? 'num' : 'val') : ARITH[n.operator.slice(0, -1)] ? 'num' : n.operator === '+=' && this.plus(this.ty(n.left), this.ty(n.right)) === 'num' ? 'num' : 'val';
    case 'MemberExpression': if (n.object.type === 'Identifier' && n.object.name === 'Math' && !n.object._b) return /^[A-Z]/.test(n.property.name) ? 'num' : 'val'; if (n.computed || n.optional) return 'val'; if (n.property.name === 'length') return 'num'; if (n.object.type === 'Identifier' && (!n.object._b || this.isNs(n.object))) return 'val'; { const t = this.ptypes.get(n.property.name); return t === null || t === 'num' ? t : 'val'; }
    case 'CallExpression': { const c = n.callee; if (n.optional) return 'val'; if (c.type === 'Identifier') { if (!c._b) return NUMFN.has(c.name) ? 'num' : c.name === 'String' ? 'str' : ['Boolean', 'isNaN', 'isFinite'].includes(c.name) ? 'bool' : 'val'; const f = this.known(this.real(c._b)); return f && !n.arguments.some((a) => a.type === 'SpreadElement') ? f._ret : 'val'; }
      if (c.type === 'MemberExpression' && c.object.type === 'Identifier' && !c.object._b && (c.object.name === 'Math' || c.object.name === 'performance') && !n.arguments.some((a) => a.type === 'SpreadElement')) return 'num'; if (c.type === 'MemberExpression' && !c.computed && !c.optional && c.object.type !== 'Super' && !(c.object.type === 'Identifier' && (!c.object._b || this.isNs(c.object)))) { const w = this.gives.get(c.property.name); if (w && (w.t === null || w.t === 'num')) return w.t; } return 'val'; }
  } return 'val'; }

  // ---- pieces ----
  prop(name) { name = String(name); let c = this.props.get(name); if (!c) { c = /^[A-Za-z_$][\w$]*$/.test(name) ? (KEYWORDS.has(name) ? '@' + name : name === 'N' || name === 'Names' ? name + '_' : name.replace(/\$/g, 'S_')) : 's' + this.props.size + '_'; this.props.set(name, c); } return 'N.' + c; }
  site() { return `ref S[${this.m.sites++}]`; } tmp() { return 't' + ++this.m.temps; }
  bad(n, why) { this.problems.push(`${this.m.name}.js:${n.loc?.start.line} ${why}`); return { c: `J.Missing(${JSON.stringify(this.m.name + ': ' + why)})`, t: 'val' }; }
  num(n) { const e = this.ex(n); return e.t === 'num' ? e.c : e.t === 'bool' ? `(${e.c} ? 1d : 0d)` : e.nc ? (this.check ? `J.NA(${e.c}, ${this.where(n)})` : e.nc) : `J.N(${e.c})`; }
  where(n) { return JSON.stringify(`${this.m.name}.js:${n.loc.start.line} ${n.property.name}`); }
  bool(n) { if (n.type === 'LogicalExpression' && n.operator !== '??') return `(${this.bool(n.left)} ${n.operator} ${this.bool(n.right)})`; if (n.type === 'UnaryExpression' && n.operator === '!') return `!${this.bool(n.argument)}`; const e = this.ex(n); return e.t === 'bool' ? e.c : `J.T(${e.c})`; }
  str(n) { const e = this.ex(n); return e.t === 'str' ? e.c : `J.S(${e.c})`; }
  val(n) { const e = this.ex(n); return e.t === 'val' ? e.c : `(Val)(${e.c})`; }
  as(n, t) { return t === 'num' ? (this.check && this.nprop(n) ? `J.NC(${this.ex(n).c}, ${this.where(n)})` : this.num(n)) : t === 'bool' ? this.bool(n) : t === 'str' ? this.str(n) : this.val(n); }
  arg(n) { return this.ex(n).c; } // a Val parameter takes any kind
  list(args) { return args.some((a) => a.type === 'SpreadElement') ? 'J.A0()' + args.map((a) => (a.type === 'SpreadElement' ? `.AddAll(${this.val(a.argument)})` : `.Add(${this.arg(a)})`)).join('') : null; }
  type(b) { return CT[b.type || 'val']; }
  isLocalFn(b) { return !b.top && !!this.known(b); }

  // the C# name of a name
  ref(b) { b = this.real(b); return b.top && b.mod !== this.m ? `M_${b.mod.name}.${b.cs}` : b.cs; }
  ident(n) { if (!n._b) { if (n.name === 'undefined') return { c: 'default(Val)', t: 'val' }; if (n.name === 'NaN') return { c: 'double.NaN', t: 'num' }; if (n.name === 'Infinity') return { c: 'double.PositiveInfinity', t: 'num' }; this.lib.set('g_' + n.name, 1); return { c: `Lib.g_${n.name}`, t: 'val' }; }
    const b = this.real(n._b); if (b.kind === 'import') return this.outside(b, null, n); if (this.known(b)) return { c: this.asFn(b), t: 'val' }; if (b.cls) return { c: `(Val)${this.ref(b)}`, t: 'val' }; return { c: this.ref(b), t: b.type }; }
  asFn(b) { const f = b.func; if (b.top) { b.wrapped = true; return `${this.ref(b)}_v`; } return this.wrap(b.cs, f); }
  wrap(name, f) { const n = f.params.length, give = (a, i) => { const q = f.params[i], b = this.typed(f, q); if (!b || b.type === 'val') return a; const v = this.check ? `J.NC(${a}, ${JSON.stringify(name + ' ' + b.name)})` : `J.N(${a})`; return q.type === 'Identifier' ? v : `(J.Def(${a}) ? ${v} : ${this.num(q.right)})`; }; if (this.varargs(f)) return `J.FN((_, v_) => ${name}(v_))`; if (n > MAXP) return `J.FN((_, v_) => ${name}(${f.params.map((_, i) => give(`J.Arg(v_, ${i})`, i)).join(', ')}))`; const p = f.params.map((_, i) => 'a' + i); return `J.F${n}((${['_', ...p].join(', ')}) => ${name}(${p.map(give).join(', ')}))`; }
  outside(b, args, n) { // a hand-written module, or three
    if (this.native.has(b.from)) { const key = b.from + '.' + b.imported; const e = this.nat.get(key) || { call: 0, value: 0 }; this.nat.set(key, e); if (args) { e.call++; return { c: `Nat_${b.from}.${b.imported}(${args.map((a) => this.arg(a)).join(', ')})`, t: 'val' }; } e.value++; return { c: `Nat_${b.from}.${b.imported}_v`, t: 'val' }; }
    if (b.imported === '*') return this.bad(n, 'a whole module used as a value'); this.three.set(b.imported + (args ? '()' : ''), 1); return { c: args ? `Three.${b.imported}(${args.map((a) => this.arg(a)).join(', ')})` : `Three.${b.imported}`, t: 'val' }; }
  isNs(n) { const b = n.type === 'Identifier' && this.real(n._b); return b && b.kind === 'import' && b.imported === '*' ? b : null; }

  // ---- expressions ----
  ex(n) { switch (n.type) {
    case 'Literal': if (n.regex) return { c: `Lib.Regex(${JSON.stringify(n.regex.pattern)}, "${n.regex.flags}")`, t: 'val' }; if (n.value === null) return { c: 'Val.Null', t: 'val' }; return typeof n.value === 'number' ? { c: `${n.value}d`, t: 'num' } : typeof n.value === 'string' ? { c: JSON.stringify(n.value), t: 'str' } : { c: String(n.value), t: 'bool' };
    case 'TemplateLiteral': { const p = []; n.quasis.forEach((q, i) => { if (q.value.cooked) p.push(JSON.stringify(q.value.cooked)); if (n.expressions[i]) p.push(this.str(n.expressions[i])); }); return { c: p.length ? (p.length === 1 ? p[0] : `string.Concat(${p.length > 4 ? `new string[] { ${p.join(', ')} }` : p.join(', ')})`) : '""', t: 'str' }; }
    case 'Identifier': return this.ident(n); case 'ThisExpression': return { c: this.self || 'default(Val)', t: 'val' };
    case 'ParenthesizedExpression': return this.ex(n.expression);
    case 'ArrayExpression': { if (n.elements.includes(null)) return this.bad(n, 'a list with a gap'); const l = this.list(n.elements); return { c: l ? `(Val)${l}` : `J.A(${n.elements.map((e) => this.arg(e)).join(', ')})`, t: 'val' }; }
    case 'ObjectExpression': return this.object(n);
    case 'ArrowFunctionExpression': case 'FunctionExpression': return { c: this.lambda(n), t: 'val' };
    case 'UnaryExpression': return this.unary(n); case 'BinaryExpression': return this.binary(n);
    case 'LogicalExpression': { const t = this.ty(n), T = this.tmp(); if (t === 'bool') return { c: `(${this.bool(n.left)} ${n.operator} ${this.bool(n.right)})`, t }; if (n.operator === '??' && t === 'num') { const e = this.ex(n.left); if (e.t !== 'num') return { c: `(J.NN(out Val ${T}, ${e.t === 'val' ? e.c : `(Val)(${e.c})`}) ? J.N(${T}) : ${this.as(n.right, t)})`, t }; } const l = t === 'num' ? this.num(n.left) : this.as(n.left, t), r = this.as(n.right, t), test = n.operator === '??' ? `J.NN(out ${CT[t]} ${T}, ${l})` : `J.T(out ${CT[t]} ${T}, ${l})`; return { c: n.operator === '&&' ? `(${test} ? ${r} : ${T})` : `(${test} ? ${T} : ${r})`, t }; }
    case 'ConditionalExpression': { const t = this.ty(n); return { c: `(${this.bool(n.test)} ? ${this.as(n.consequent, t)} : ${this.as(n.alternate, t)})`, t }; }
    case 'AssignmentExpression': return this.assign(n); case 'UpdateExpression': return this.update(n);
    case 'SequenceExpression': { const last = this.ex(n.expressions.at(-1)); return { c: `J.Last(${n.expressions.map((e) => this.val(e)).join(', ')})`, t: last.t === 'val' ? 'val' : 'val' }; }
    case 'ChainExpression': { const old = this.conds; this.conds = []; const e = this.ex(n.expression), k = this.conds; this.conds = old; return { c: `(${k.join(' && ')} ? ${e.t === 'val' ? e.c : `(Val)(${e.c})`} : default(Val))`, t: 'val' }; }
    case 'MemberExpression': return this.member(n); case 'CallExpression': return this.call(n); case 'NewExpression': return this.make(n);
    case 'AwaitExpression': return { c: `Lib.Await(${this.val(n.argument)})`, t: 'val' }; case 'MetaProperty': return { c: 'Lib.Meta', t: 'val' };
    case 'ClassExpression': return this.bad(n, 'a class inside an expression');
  } return this.bad(n, 'cannot write ' + n.type); }

  object(n) { const plain = n.properties.every((p) => p.type === 'Property' && !p.computed && p.kind === 'init'), key = (p) => this.prop(p.key.type === 'Identifier' ? p.key.name : p.key.value);
    if (!n.properties.length) return { c: '(Val)J.O0()', t: 'val' };
    if (plain) { const k = n.properties.map(key).join(', '); let i = this.m.lits.indexOf(k); if (i < 0) i = this.m.lits.push(k) - 1; return { c: `J.O(L${i}, ${n.properties.map((p) => this.arg(p.value)).join(', ')})`, t: 'val' }; }
    return { c: '(Val)J.O0()' + n.properties.map((p) => p.type === 'SpreadElement' ? `.Spread(${this.val(p.argument)})` : p.kind !== 'init' ? `.${p.kind === 'get' ? 'Getter' : 'Setter'}(${key(p)}, ${this.lambda(p.value)})` : p.computed ? `.PutK(${this.val(p.key)}, ${this.arg(p.value)})` : `.Put(${key(p)}, ${this.arg(p.value)})`).join(''), t: 'val' }; }

  unary(n) { switch (n.operator) { case '-': return { c: `(-${this.num(n.argument)})`, t: 'num' }; case '+': return { c: this.num(n.argument), t: 'num' }; case '!': return { c: `!${this.bool(n.argument)}`, t: 'bool' }; case '~': return { c: `(double)~J.I(${this.num(n.argument)})`, t: 'num' };
    case 'typeof': return { c: `J.TypeOf(${this.val(n.argument)})`, t: 'str' }; case 'void': return { c: `J.Void(${this.val(n.argument)})`, t: 'val' };
    case 'delete': { const a = n.argument; return { c: `J.Delete(${this.val(a.object)}, ${a.computed ? this.val(a.property) : JSON.stringify(a.property.name)})`, t: 'bool' }; } } }
  math(op, a, b) { switch (op) { case '**': return `Math.Pow(${a}, ${b})`; case '|': case '&': case '^': return `(double)(J.I(${a}) ${op} J.I(${b}))`; case '<<': case '>>': return `(double)(J.I(${a}) ${op} (J.I(${b}) & 31))`; case '>>>': return `(double)((uint)J.I(${a}) >> (J.I(${b}) & 31))`; } return `(${a} ${op} ${b})`; }
  binary(n) { const op = n.operator, l = n.left, r = n.right; if (ARITH[op]) return { c: this.math(op, this.num(l), this.num(r)), t: 'num' };
    if (op === '+') { const t = this.ty(n); return t === 'num' ? { c: `(${this.num(l)} + ${this.num(r)})`, t } : t === 'str' ? { c: `(${this.str(l)} + ${this.str(r)})`, t } : { c: `J.Add(${this.val(l)}, ${this.val(r)})`, t: 'val' }; }
    if (op === 'in') return { c: `J.In(${this.val(l)}, ${this.val(r)})`, t: 'bool' };
    if (op === 'instanceof') { const b = r.type === 'MemberExpression' && this.isNs(r.object); if (b) { this.three.set(r.property.name, 1); return { c: `(${this.val(l)}.o is Three.${r.property.name})`, t: 'bool' }; } return { c: `J.Is(${this.val(l)}, ${this.val(r)})`, t: 'bool' }; }
    const a = this.ex(l), b = this.ex(r); if (/^[=!]==?$/.test(op)) { const no = op[0] === '!' ? '!' : ''; if (a.t === b.t && a.t !== 'val') return { c: `(${a.c} ${no ? '!=' : '=='} ${b.c})`, t: 'bool' }; if ((a.t === 'num' && b.nc) || (b.t === 'num' && a.nc)) return { c: `(${a.nc || a.c} ${no ? '!=' : '=='} ${b.nc || b.c})`, t: 'bool' }; const soft = op.length === 2 ? 'Same' : 'Eq'; return { c: `${no}J.${soft}(${a.t === 'val' ? a.c : `(Val)(${a.c})`}, ${b.t === 'val' ? b.c : `(Val)(${b.c})`})`, t: 'bool' }; }
    if (a.t === 'num' || b.t === 'num' || a.t === 'bool' || b.t === 'bool' || this.ty(l) === 'num' || this.ty(r) === 'num') return { c: `(${this.num(l)} ${op} ${this.num(r)})`, t: 'bool' };
    return { c: `J.${{ '<': 'Lt', '>': 'Gt', '<=': 'Le', '>=': 'Ge' }[op]}(${this.val(l)}, ${this.val(r)})`, t: 'bool' }; }

  // o.x, o[k]: `o` is C# that may be written twice
  read(o, n) { if (n.computed) { const k = this.ex(n.property); return { c: `J.${k.t === 'num' ? 'At' : 'GetK'}(${o}, ${k.c})`, t: 'val' }; } const p = n.property.name; if (p === 'length') return { c: `J.Len(${o})`, t: 'num' }; const at = this.site(), np = this.nprop(n); if (p === 'x' || p === 'y' || p === 'z') return { c: `J.${p.toUpperCase()}(${o}, ${at})`, nc: np && `J.${p.toUpperCase()}n(${o}, ${at})`, t: 'val' }; return { c: `J.Get(${o}, ${this.prop(p)}, ${at})`, nc: np && `J.Gn(${o}, ${this.prop(p)}, ${at})`, t: 'val' }; }
  member(n) { const o = n.object; if (o.type === 'Super') return this.bad(n, 'super.x read');
    if (o.type === 'Identifier' && !o._b && !n.computed) { const p = n.property.name; if (o.name === 'Math') return { c: { PI: 'Math.PI', E: 'Math.E', SQRT2: '1.4142135623730951d', LN2: '0.6931471805599453d', SQRT1_2: '0.7071067811865476d' }[p] || `Lib.Math_${p}_v`, t: /^[A-Z]/.test(p) ? 'num' : 'val' }; if (!GLOBALS.has(o.name)) { this.lib.set(o.name + '_' + p, 1); return { c: `Lib.${o.name}_${p}_v`, t: 'val' }; } }
    const ns = this.isNs(o); if (ns) { if (ns.from in this.mods) { const m = this.mods[ns.from], b = this.real(m.exports.get(n.property.name)); return this.ident({ _b: b, name: b.name }); } this.three.set(n.property.name, 1); return { c: n.property.name === 'BufferAttribute' ? 'Lib.Kind("BufferAttribute")' : `Three.${n.property.name}`, t: 'val' }; }
    if (n.optional) { const T = this.tmp(); this.conds.push(`J.NN(out Val ${T}, ${this.val(o)})`); const e = this.read(T, n); return e; } return this.read(this.val(o), n); }

  simple(n) { return n.type === 'ThisExpression' || (n.type === 'Identifier' && n._b && !this.real(n._b).writes); }
  // the object of an assignment, evaluated once: [how it is written first, how it is written again]
  once(n) { if (this.simple(n)) { const c = this.val(n); return [c, c]; } const T = this.tmp(); return [`J.Tmp(out Val ${T}, ${this.val(n)})`, T]; }
  store(o, n, key, c, t) { if (n.computed) return { c: `J.SetK(${o}, ${key}, ${c})`, t: 'val' }; return { c: `J.Set(${o}, ${this.prop(n.property.name)}, ${this.site()}, ${c})`, t: t === 'num' ? 'num' : 'val' }; }
  assign(n) { const l = n.left, op = n.operator.slice(0, -1);
    if (l.type === 'Identifier') { const b = this.of(l); if (!b) return this.bad(n, 'sets a name from outside: ' + l.name); const x = this.ref(b), t = b.type; if (!op) return { c: `(${x} = ${this.as(n.right, t)})`, t };
      if (op === '??' || op === '||' || op === '&&') { const test = op === '??' ? `J.NN(${x})` : `J.T(${x})`; return { c: op === '&&' ? `(${test} ? (${x} = ${this.as(n.right, t)}) : ${x})` : `(${test} ? ${x} : (${x} = ${this.as(n.right, t)}))`, t }; }
      if (op === '+') return t === 'num' ? { c: `(${x} += ${this.num(n.right)})`, t } : t === 'str' ? { c: `(${x} += ${this.str(n.right)})`, t } : { c: `(${x} = J.Add(${x}, ${this.val(n.right)}))`, t };
      const cur = t === 'num' ? x : `J.N(${x})`, r = this.math(op, cur, this.num(n.right)); return { c: `(${x} = ${t === 'num' || t === 'val' ? r : `(Val)(${r})`})`, t }; }
    if (l.type !== 'MemberExpression') return { c: `J.Void(${this.lambdaOf(this.unpack(l, n.right, false))})`, t: 'val' };
    const [o1, o2] = this.once(l.object); let key = null, key2 = null; if (l.computed) { const k = this.ex(l.property); if (op && !['Literal', 'Identifier'].includes(l.property.type)) { key2 = this.tmp(); key = `J.Tmp(out ${CT[k.t]} ${key2}, ${k.c})`; } else key = key2 = k.c; }
    if (!op) { const e = this.ex(n.right); return this.store(this.val(l.object), l, key, e.c, e.t); }
    const get = () => (l.computed ? { c: `J.GetK(${o2}, ${key2})`, t: 'val' } : this.read(o2, l));
    if (op === '??' || op === '||' || op === '&&') { const T = this.tmp(), g = l.computed ? { c: `J.GetK(${o1}, ${key})` } : this.read(o1, l), gv = g.t === 'num' ? `(Val)(${g.c})` : g.c, test = `J.${op === '??' ? 'NN' : 'T'}(out Val ${T}, ${gv})`, e = this.ex(n.right), s = `(Val)${this.store(o2, l, key2, e.c, e.t).c}`; return { c: op === '&&' ? `(${test} ? ${s} : ${T})` : `(${test} ? ${T} : ${s})`, t: 'val' }; }
    const g = get(), gn = g.t === 'num' ? g.c : g.nc || `J.N(${g.c})`; if (op === '+' && this.ty(n) !== 'num') { return this.store(o1, l, key, `J.Add(${g.t === 'val' ? g.c : `(Val)${g.c}`}, ${this.val(n.right)})`, 'val'); } return this.store(o1, l, key, this.math(op, gn, this.num(n.right)), 'num'); }
  update(n) { const a = n.argument, op = n.operator[0]; if (a.type === 'Identifier') { const b = this.of(a), x = this.ref(b); if (b.type === 'num') return { c: n.prefix ? `${n.operator}${x}` : `${x}${n.operator}`, t: 'num' }; const c = `J.N(${x} = J.N(${x}) ${op} 1d)`; return { c: n.prefix ? c : `(${c} ${op === '+' ? '-' : '+'} 1d)`, t: 'num' }; }
    const [o1, o2] = this.once(a.object); let key = null, key2 = null; if (a.computed) { const k = this.ex(a.property); key2 = this.tmp(); key = `J.Tmp(out ${CT[k.t]} ${key2}, ${k.c})`; } const rd = a.computed ? null : this.read(o2, a), g = a.computed ? `J.N(J.GetK(${o2}, ${key2}))` : rd.nc || `J.N(${rd.c})`, s = `J.N(${this.store(o1, a, key, `${g} ${op} 1d`, 'num').c})`; return { c: n.prefix ? s : `(${s} ${op === '+' ? '-' : '+'} 1d)`, t: 'num' }; }

  call(n) { const c = n.callee, args = n.arguments, spread = this.list(args), rest = () => args.map((a) => ', ' + this.arg(a)).join('');
    if (c.type === 'Super') { const p = this.parentCtor(this.cls); return p ? { c: `${p.name}(${this.pass([this.self], p.fn, args, 'val')})`, t: 'val' } : { c: 'default(Val)', t: 'val' }; }
    if (c.type === 'MemberExpression' && c.object.type === 'Super') { const p = this.parentMethod(this.cls, c.property.name); return p ? { c: `${p.name}(${this.pass([this.self], p.fn, args)})`, t: 'val' } : this.bad(n, 'super.' + c.property.name + ' not found'); }
    if (c.type === 'Identifier') { if (!c._b) { this.lib.set(c.name, 1); const t = this.ty(n); return { c: `Lib.${c.name}(${args.map((a) => this.arg(a)).join(', ')})`, t }; } const b = this.real(c._b); if (b.kind === 'import') return this.outside(b, args, n); const f = this.known(b); if (f && !spread && !n.optional) return { c: `${this.ref(b)}(${this.pass([], f, args)})`, t: f._ret }; }
    if (c.type === 'MemberExpression' && !c.computed) { const o = c.object, p = c.property.name;
      if (o.type === 'Identifier' && !o._b && !GLOBALS.has(o.name)) { if (o.name === 'Math') return this.mathCall(p, args, spread, n); this.lib.set(o.name + '_' + p, 1); return { c: `Lib.${o.name}_${p}(${spread || args.map((a) => this.arg(a)).join(', ')})`, t: 'val' }; } if (o.type === 'Identifier' && !o._b && o.name === 'performance') return { c: 'Lib.Now()', t: 'num' };
      const ns = this.isNs(o); if (ns) { if (ns.from in this.mods) { const b = this.real(this.mods[ns.from].exports.get(p)); return { c: `${this.ref(b)}(${this.pass([], b.func, args)})`, t: b.func._ret }; } this.three.set(p + '()', 1); return { c: `Three.${p}(${args.map((a) => this.arg(a)).join(', ')})`, t: 'val' }; }
      if (o.type === 'MemberExpression' && !o.computed && this.isNs(o.object)) { this.three.set(o.property.name + '.' + p + '()', 1); return { c: `Three.${o.property.name}.${p}(${args.map((a) => this.arg(a)).join(', ')})`, t: 'val' }; } }
    if (c.type === 'MemberExpression') { let ob; if (c.optional) { const T = this.tmp(); this.conds.push(`J.NN(out Val ${T}, ${this.val(c.object)})`); ob = T; } else ob = this.val(c.object);
      if (n.optional) { let o2 = ob; if (!this.simple(c.object) && !c.optional) { o2 = this.tmp(); this.conds.push(`J.Is1(out Val ${o2}, ${ob})`); } const F = this.tmp(), g = this.read(o2, c); this.conds.push(`J.NN(out Val ${F}, ${g.c})`); return { c: spread ? `J.CSN(${F}, ${o2}, ${spread})` : args.length > MAXP ? `J.CSN(${F}, ${o2}, J.L(${args.map((a) => this.arg(a)).join(', ')}))` : `J.CS(${F}, ${o2}${rest()})`, t: 'val' }; }
      if (c.computed) { const T = this.tmp(), k = this.ex(c.property); return { c: spread ? `J.CSN(J.GetK(J.Tmp(out Val ${T}, ${ob}), ${k.c}), ${T}, ${spread})` : `J.CS(J.GetK(J.Tmp(out Val ${T}, ${ob}), ${k.c}), ${T}${rest()})`, t: 'val' }; }
      const id = this.prop(c.property.name); return { c: spread ? `J.MN(${ob}, ${id}, ${this.site()}, ${spread})` : args.length > MAXP ? `J.MN(${ob}, ${id}, ${this.site()}, J.L(${args.map((a) => this.arg(a)).join(', ')}))` : `J.M(${ob}, ${id}, ${this.site()}${rest()})`, t: 'val' }; }
    let f = this.val(c); if (n.optional) { const F = this.tmp(); this.conds.push(`J.NN(out Val ${F}, ${f})`); f = F; } return { c: spread ? `J.CSN(${f}, default(Val), ${spread})` : args.length > MAXP ? `J.CSN(${f}, default(Val), J.L(${args.map((a) => this.arg(a)).join(', ')}))` : `J.C(${f}${rest()})`, t: 'val' }; }
  // arguments for a function whose parameters are known: the right kinds, the missing ones filled in, the extra ones left out
  pass(first, f, args) { const p = f.params; if (this.varargs(f)) return [...first, this.list(args) ? this.list(args) + '.ToArgs()' : `new Val[] { ${args.map((a) => this.arg(a)).join(', ')} }`].join(', '); if (args.some((a) => a.type === 'SpreadElement')) { const T = this.tmp(); return [...first, ...p.map((_, i) => (i ? `J.Arg(${T}, ${i})` : `J.Arg(J.Tmp(out Val[] ${T}, ${this.list(args)}.ToArgs()), 0)`))].join(', '); }
    return [...first, ...p.map((q, i) => { const b = this.typed(f, q); return args[i] ? (b ? this.as(args[i], b.type) : this.arg(args[i])) : b && b.type !== 'val' ? (q.type === 'Identifier' ? `default(${CT[b.type]})` : this.as(q.right, b.type)) : 'default(Val)'; })].join(', '); }
  varargs(f) { return f.params.some((p) => p.type === 'RestElement') || (!f._b && f.params.length > MAXP); }
  mathCall(p, args, spread, n) { if (spread) return { c: `Lib.Math_${p}N(${spread})`, t: 'val' }; const a = args.map((x) => this.num(x)), one = { sin: 'Lib.Sin', cos: 'Lib.Cos', tan: 'Math.Tan', asin: 'Math.Asin', acos: 'Math.Acos', atan: 'Math.Atan', exp: 'Math.Exp', log: 'Math.Log', sqrt: 'Math.Sqrt', abs: 'Math.Abs', floor: 'Math.Floor', ceil: 'Math.Ceiling', round: 'Lib.Round', sign: 'Lib.Sign', trunc: 'Math.Truncate', cbrt: 'Lib.Cbrt', log2: 'Lib.Log2', fround: 'Lib.Fround' }[p];
    if (one) return { c: `${one}(${a[0]})`, t: 'num' }; if (p === 'random') return { c: 'Lib.Random()', t: 'num' }; if (p === 'min' || p === 'max') return { c: a.slice(1).reduce((x, y) => `Lib.${p === 'min' ? 'Min' : 'Max'}(${x}, ${y})`, a[0]), t: 'num' }; if (p === 'hypot' || p === 'atan2' || p === 'pow' || p === 'imul') return { c: `Lib.${p[0].toUpperCase() + p.slice(1)}(${a.join(', ')})`, t: 'num' }; return this.bad(n, 'Math.' + p); }
  make(n) { const c = n.callee, args = n.arguments, spread = this.list(args), l = () => args.map((a) => this.arg(a)).join(', ');
    if (c.type === 'MemberExpression' && c.computed && this.isNs(c.object)) return { c: `Three.ByName(${this.val(c.property)}, ${spread || `J.L(${l()})`})`, t: 'val' };
    if (c.type === 'MemberExpression' && this.isNs(c.object)) { this.three.set('new ' + c.property.name, Math.max(args.length, this.three.get('new ' + c.property.name) || 0)); return { c: spread ? `(Val)new Three.${c.property.name}(${spread})` : `(Val)new Three.${c.property.name}(${l()})`, t: 'val' }; }
    if (c.type === 'Identifier') { if (!c._b) { this.lib.set('new ' + c.name, 1); return { c: `Lib.New_${c.name}(${spread || l()})`, t: 'val' }; } const b = this.real(c._b); if (b.kind === 'import' && !(this.native.has(b.from))) { this.three.set('new ' + b.imported, 1); return { c: `(Val)new Three.${b.imported}(${l()})`, t: 'val' }; } }
    const f = this.val(c); return { c: spread || args.length > MAXP ? `J.NewN(${f}, ${spread || `J.L(${l()})`})` : `J.New(${f}${args.length ? ', ' + l() : ''})`, t: 'val' }; }

  // ---- functions ----
  lambda(n) { const va = this.varargs(n), id = ++this.m.fns, self = n.type === 'ArrowFunctionExpression' ? this.self : `self${id}`, first = n.type === 'ArrowFunctionExpression' ? `_${id}` : self, ps = va ? [`v${id}`] : n.params.map((p, i) => (p.type === 'Identifier' ? p._b.cs : `p${id}_${i}`));
    const body = this.inFn(n, self, () => this.wait(n, this.body(n, va ? `v${id}` : null, id, 'val'))); return `J.F${va ? 'N' : n.params.length}((${[first, ...ps].join(', ')}) => ${body})`; }
  lambdaOf(code) { return `J.C(J.F0((_) => { ${code} return default(Val); }))`; }
  inFn(n, self, go) { const old = [this.self, this.brk, this.conds, this.ret]; this.self = self; this.brk = []; this.conds = null; const r = go(); [this.self, this.brk, this.conds, this.ret] = old; return r; }
  body(n, va, id, ret) { this.ret = ret; let pre = ''; n.params.forEach((p, i) => { if (va) { if (p.type === 'RestElement') { pre += `Val ${p.argument._b.cs} = J.Rest(${va}, ${i});\n`; return; } pre += this.bindParam(p, `J.Arg(${va}, ${i})`, true); } else if (!this.typed(n, p)) pre += this.bindParam(p, `p${id}_${i}`, false); });
    if (n.body.type !== 'BlockStatement') { const e = this.as(n.body, ret); return pre ? `{ ${pre}return ${e}; }` : e; } return `{ ${pre}${this.block(n.body.body, n._scope)}${Emitter.ends(n.body) ? '' : 'return default(Val);\n'}}`; }
  wait(n, body) { return n.async ? `Lib.Async(() => ${body})` : body; }
  bindParam(p, from, fresh) { if (p.type === 'Identifier') return fresh ? `Val ${p._b.cs} = ${from};\n` : ''; if (p.type === 'AssignmentPattern') { const T = p.left.type === 'Identifier' ? p.left._b.cs : this.tmp(); return `Val ${T} = J.NN(${from}) ? ${from} : ${this.val(p.right)};\n`.replace('J.NN(', 'J.Def(') + (p.left.type === 'Identifier' ? '' : this.unpackFrom(p.left, T, true)); } return this.unpackFrom(p, from, true); }
  method(name, n, self, mark) { const va = this.varargs(n), id = ++this.m.fns, ps = va ? [`Val[] v${id}`] : n.params.map((p, i) => { const b = this.typed(n, p); return b ? `${this.type(b)} ${b.cs}` : p.type === 'Identifier' ? `Val ${p._b.cs}` : `Val p${id}_${i}`; }), ret = n._b ? n._ret : 'val'; const body = this.inFn(n, self ? 'self' : this.self, () => this.wait(n, this.body(n, va ? `v${id}` : null, id, ret)));
    return `${mark}${CT[ret]} ${name}(${[...(self ? ['Val self'] : []), ...ps].join(', ')}) ${body[0] === '{' ? body : `=> ${body};`}\n`; }

  // ---- taking lists and objects apart ----
  unpack(p, right, fresh) { const T = this.tmp(); return `Val ${T} = ${this.val(right)};\n${this.unpackFrom(p, T, fresh)}`; }
  unpackFrom(p, from, fresh) { let out = ''; const put = (q, c) => { if (q.type === 'AssignmentPattern') { const T = this.tmp(); out += `Val ${T} = ${c};\nif (!J.Def(${T})) ${T} = ${this.val(q.right)};\n`; put(q.left, T); } else if (q.type === 'Identifier') { const b = this.of(q); out += `${fresh && !b._pre && !b.top ? this.type(b) + ' ' : ''}${this.ref(b)} = ${b.type === 'num' ? `J.N(${c})` : c};\n`; } else if (q.type === 'MemberExpression') { out += this.store(this.val(q.object), q, q.computed ? this.ex(q.property).c : null, c, 'val').c + ';\n'; } else { const T = this.tmp(); out += `Val ${T} = ${c};\n` + this.unpackFrom(q, T, fresh); } };
    if (p.type === 'ArrayPattern') p.elements.forEach((e, i) => { if (e) e.type === 'RestElement' ? put(e.argument, `J.From(${from}, ${i})`) : put(e, `J.At(${from}, ${i}d)`); });
    else for (const q of p.properties) { if (q.type === 'RestElement') { put(q.argument, `J.Without(${from}, ${p.properties.filter((x) => x !== q).map((x) => this.prop(x.key.name)).join(', ')})`); continue; } put(q.value, q.computed ? `J.GetK(${from}, ${this.val(q.key)})` : `J.Get(${from}, ${this.prop(q.key.name ?? q.key.value)}, ${this.site()})`); } return out; }

  // ---- statements ----
  // names an inner function keeps are declared first, so that it can be called above their line
  block(list, scope) { let out = ''; if (scope && !scope.top) for (const b of scope.vars.values()) if ((b.captured || b.hoist) && (b.kind === 'let' || b.kind === 'const') && !this.isLocalFn(b) && !b._loop) { b._pre = true; out += `${this.type(b)} ${b.cs} = default(${this.type(b)});\n`; } for (const s of list) out += this.st(s); return out; }
  inner(s) { return s.type === 'BlockStatement' ? `{ ${this.block(s.body, s._s)}}` : `{ ${this.st(s)}}`; }
  st(n) { switch (n.type) {
    case 'EmptyStatement': return ''; case 'BlockStatement': return this.inner(n) + '\n'; case 'ExpressionStatement': return this.effect(n.expression);
    case 'VariableDeclaration': return n.declarations.map((d) => this.declare(d)).join('');
    case 'FunctionDeclaration': return n._s?.top || n.id._b.top ? '' : this.method(n.id._b.cs, n, false, '');
    case 'ReturnStatement': return n.argument ? `return ${this.as(n.argument, this.ret)};\n` : 'return default(Val);\n';
    case 'IfStatement': return `if (${this.bool(n.test)}) ${this.inner(n.consequent)}${n.alternate ? ` else ${n.alternate.type === 'IfStatement' ? this.st(n.alternate) : this.inner(n.alternate)}` : ''}\n`;
    case 'ForStatement': return this.loop(n); case 'ForOfStatement': case 'ForInStatement': return this.each(n);
    case 'WhileStatement': return `while (${this.bool(n.test)}) ${this.looped(n.body)}\n`; case 'DoWhileStatement': return `do ${this.looped(n.body)} while (${this.bool(n.test)});\n`;
    case 'BreakStatement': return this.brk.length && this.brk.at(-1) ? `goto ${this.brk.at(-1)};\n` : 'break;\n'; case 'ContinueStatement': return 'continue;\n';
    case 'ThrowStatement': return `throw J.Throw(${this.val(n.argument)});\n`;
    case 'TryStatement': { let c = `try ${this.inner(n.block)}`; if (n.handler) { const p = n.handler.param?._b, T = 'e' + ++this.m.temps; c += ` catch (System.Exception ${p ? T : ''}) { ${p ? `Val ${p.cs} = J.Caught(${T});\n` : ''}${this.block(n.handler.body.body, n.handler.body._s)}}`; } if (n.finalizer) c += ` finally ${this.inner(n.finalizer)}`; return c + '\n'; }
    case 'SwitchStatement': { const T = this.tmp(), L = 'L' + T, d = this.val(n.discriminant); let c = `{ Val ${T} = ${d};\n`; n.cases.forEach((k, i) => { if (k.test) c += `if (J.Eq(${T}, ${this.val(k.test)})) goto ${L}_${i};\n`; }); const df = n.cases.findIndex((k) => !k.test); c += `goto ${df < 0 ? L : `${L}_${df}`};\n`; this.brk.push(L); for (const b of n._sw || []) c += ''; n.cases.forEach((k, i) => { c += `${L}_${i}: ;\n${k.consequent.map((s) => this.st(s)).join('')}`; }); this.brk.pop(); return c + `${L}: ; }\n`; }
    case 'ClassDeclaration': return n._b.top ? '' : (this.bad(n, 'a class inside a function'), '');
  } this.bad(n, 'cannot write ' + n.type); return ''; }
  looped(s) { this.brk.push(null); const c = this.inner(s); this.brk.pop(); return c; }
  // an expression used only for what it does
  effect(n) { if (n.type === 'LogicalExpression' && n.operator !== '??') return `if (${n.operator === '&&' ? '' : '!'}${this.bool(n.left)}) { ${this.effect(n.right)}}\n`; if (n.type === 'ConditionalExpression') return `if (${this.bool(n.test)}) { ${this.effect(n.consequent)}} else { ${this.effect(n.alternate)}}\n`; if (n.type === 'SequenceExpression') return n.expressions.map((e) => this.effect(e)).join('');
    if (n.type === 'ChainExpression') { const old = this.conds; this.conds = []; const e = this.ex(n.expression), k = this.conds; this.conds = old; return `if (${k.join(' && ')}) { _ = ${e.c}; }\n`; }
    if (n.type === 'AssignmentExpression' && /Pattern/.test(n.left.type)) return `{ ${this.unpack(n.left, n.right, false)}}\n`; if (n.type === 'UpdateExpression' && n.argument.type === 'Identifier' && this.of(n.argument)?.type === 'num') return this.ex(n).c + ';\n'; return `_ = ${this.ex(n).c};\n`; }
  declare(d) { if (d.id.type !== 'Identifier') return this.unpack(d.id, d.init, true); const b = d.id._b; if (this.isLocalFn(b)) return this.method(b.cs, b.func, false, ''); if (b.top && this.known(b)) return ''; const t = b.type, v = d.init ? this.as(d.init, t) : `default(${CT[t]})`; return `${b.top || b._pre ? '' : CT[t] + ' '}${this.ref(b)} = ${v};\n`; }
  loop(n) { const kept = (n._loopVars || []).filter((b) => b.captured); for (const b of n._loopVars || []) b._loop = true; let head = '', copy = ''; const real = new Map();
    for (const b of kept) { real.set(b, b.cs); if (this.wroteIn(b, n.body)) this.bad(n, `loop name ${b.name} is changed in the loop and kept by a function`); } for (const b of kept) b.cs += '_o';
    if (n.init) head = n.init.type === 'VariableDeclaration' ? n.init.declarations.map((d) => this.declare(d)).join('') : this.effect(n.init); const test = n.test ? this.bool(n.test) : 'true', up = n.update ? (n.update.type === 'SequenceExpression' ? n.update.expressions : [n.update]).map((e) => { const c = this.ex(e).c; return e.type === 'UpdateExpression' && e.argument.type === 'Identifier' && this.of(e.argument).type === 'num' ? c : `_ = ${c}`; }).join(', ') : '';
    for (const b of kept) { const o = b.cs; b.cs = real.get(b); copy += `${this.type(b)} ${b.cs} = ${o};\n`; } return `{ ${head}for (; ${test}; ${up}) { ${copy}${this.looped(n.body)} } }\n`; }
  wroteIn(b, body) { return b.refs.some((r) => r._k === 'target' && r.start >= body.start && r.end <= body.end); }
  // for (const [x, z] of [[1, 2], [3, 4]]): a list of plain numbers and texts that is written out, only looked through and taken apart, is made once and kept
  fixed(n) { const lit = (x) => x && (x.type === 'Literal' && !x.regex || (x.type === 'UnaryExpression' && x.operator === '-' && x.argument.type === 'Literal')), rows = n.right.type === 'ArrayExpression' && n.right.elements.length ? n.right.elements : null; if (!rows || n.left.type !== 'VariableDeclaration') return false; const p = n.left.declarations[0].id;
    return p.type === 'ArrayPattern' ? p.elements.every((e) => !e || e.type === 'Identifier') && rows.every((r) => r && r.type === 'ArrayExpression' && r.elements.every(lit)) : p.type === 'Identifier' && rows.every(lit); }
  keep(a) { const k = `kept${this.kept = (this.kept || 0) + 1}`; this.m.keeps.push(`static Arr ${k};\n`); return `(${k} ??= J.It(${this.val(a)}))`; }
  each(n) { const T = this.tmp(), I = 'i' + T, src = n.type === 'ForOfStatement' && this.fixed(n) ? this.keep(n.right) : `${n.type === 'ForInStatement' ? 'J.Keys' : 'J.It'}(${this.val(n.right)})`, at = `${T}.a[${I}]`; let bind; if (n.left.type === 'VariableDeclaration') { const p = n.left.declarations[0].id; for (const i of names(p)) i._b._loop = true; bind = p.type === 'Identifier' ? `${this.type(p._b)} ${p._b.cs} = ${p._b.type === 'str' ? `J.S(${at})` : at};\n` : this.unpackFrom(p, at, true); } else bind = this.unpackFrom({ type: 'ArrayPattern', elements: [n.left] }, `J.A(${at})`, false);
    return `{ Arr ${T} = ${src}; for (int ${I} = 0; ${I} < ${T}.n; ${I}++) { ${bind}${this.looped(n.body)} } }\n`; }

  // ---- classes ----
  up(c) { if (!c.superClass) return null; const b = this.of(c.superClass); return b?.cls || null; }
  parentCtor(c) { for (let p = this.up(c); p; p = this.up(p)) { const f = p.body.body.find((m) => m.kind === 'constructor'); if (f) return { fn: f.value, name: this.ref(p._b) + '_ctor' }; } return null; }
  parentMethod(c, name) { for (let p = this.up(c); p; p = this.up(p)) { const f = p.body.body.find((m) => m.kind === 'method' && !m.static && m.key.name === name); if (f) return { fn: f.value, name: `${this.ref(p._b)}_${name}` }; } return null; }
  classCode(c) { this.cls = c; const X = c._b.cs; let code = '', setup = `${X}.Setup(${c.superClass ? this.val(c.superClass) : 'default(Val)'});\n`; for (const m of c.body.body) { if (m.computed) { this.bad(m, 'a method with a worked-out name'); continue; } const k = m.key.name ?? m.key.value, name = `${X}_${m.kind === 'constructor' ? 'ctor' : (m.kind === 'method' ? '' : m.kind + '_') + (m.static ? 'static_' : '') + k}`, fn = `J.F${this.varargs(m.value) ? 'N' : m.value.params.length}(${name})`; code += this.method(name, m.value, true, 'public static ');
      setup += m.kind === 'constructor' ? `${X}.ctor = (Fn)${fn}.o;\n` : m.static ? `${X}.Static(${this.prop(k)}, ${fn});\n` : m.kind === 'method' ? `${X}.Method(${this.prop(k)}, ${fn});\n` : `${X}.${m.kind === 'get' ? 'Getter' : 'Setter'}(${this.prop(k)}, ${fn});\n`; } this.cls = null; return [code, setup]; }

  module(m) { this.m = m; Object.assign(m, { sites: 0, temps: 0, fns: 0, lits: [], keeps: [] }); this.self = null; this.brk = []; this.conds = null; this.ret = 'val'; let code = '', init = '', fields = '';
    for (const b of m.scope.vars.values()) if (b.cls) fields += `public static readonly Cls ${b.cs} = new Cls(${JSON.stringify(b.name)});\n`; else if (b.kind !== 'import' && !this.known(b)) fields += `public static ${this.type(b)} ${b.cs};\n`;
    for (let s of m.ast.body) { if (s.type === 'ImportDeclaration') continue; if (s.type === 'ExportNamedDeclaration') { if (!s.declaration) continue; s = s.declaration; } if (s.type === 'ClassDeclaration') { const [c, i] = this.classCode(s); code += c; init += i; } else init += this.st(s); }
    for (const b of m.scope.vars.values()) if (this.known(b)) code += this.method(b.cs, b.func, false, 'public static '); m.body = code; m.init = init; m.fields = fields; }
  finish(m) { let w = m.keeps.join(''); for (const b of m.scope.vars.values()) if (b.wrapped) w += `static Val ${b.cs}_c; public static Val ${b.cs}_v { get { if (!J.NN(${b.cs}_c)) ${b.cs}_c = ${this.wrap(b.cs, b.func)}; return ${b.cs}_c; } }\n`; const deps = [...new Set(m.deps)].filter((d) => !this.native.has(d) && d in this.mods);
    return `// Written by unity/tools/translate from src/${m.name}.js. Do not edit: change the browser game and run the tool again.\n#pragma warning disable\nusing System;\n\nnamespace Wisp.Js {\npublic static class M_${m.name} {\nstatic readonly Site[] S = new Site[${m.sites}];\n${m.lits.map((l, i) => `static readonly Lit L${i} = new Lit(${l});\n`).join('')}${m.fields}${w}internal static bool begun;\npublic static void Init() { if (begun) return; begun = true;\n${deps.map((d) => `M_${d}.Init();\n`).join('')}Main();\n}\nstatic Val Main() { Val self = default(Val);\n${m.init}return default(Val);\n}\n${m.body}}\n}\n`; }
}

module.exports = { Emitter };

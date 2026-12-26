// Reads the browser game's modules and works out, for every name, what it refers to: which scope declares it, whether it is ever
// changed, whether a function inside keeps hold of it, and whether it is used before the line that declares it.
const acorn = require('acorn'), fs = require('fs'), path = require('path');

class Binding {
  constructor(name, kind, scope, node) { Object.assign(this, { name, kind, scope, node, id: (scope.mod.ids = (scope.mod.ids || 0) + 1), fn: scope.fn, mod: scope.mod, top: scope.top, refs: [], assigns: [], writes: 0, captured: false, hoist: false, asValue: false, func: null, cls: null, type: null, declEnd: 0 }); this.cs = name.replace(/\$/g, '_') + '_' + this.id; }
}
class Scope {
  constructor(parent, fn, mod, top = false) { Object.assign(this, { parent, fn, mod, top, vars: new Map() }); }
  declare(name, kind, node) { const old = this.vars.get(name); if (old) return old; const b = new Binding(name, kind, this, node); this.vars.set(name, b); return b; }
  find(name) { for (let s = this; s; s = s.parent) { const b = s.vars.get(name); if (b) return b; } return null; }
}
const isFn = (n) => n && (n.type === 'ArrowFunctionExpression' || n.type === 'FunctionExpression' || n.type === 'FunctionDeclaration');

// Every name a pattern declares: `a`, `[a, b]`, `{ a, b: c }`, `a = 1`, `...a`.
function names(p, out = []) {
  if (!p) return out;
  if (p.type === 'Identifier') out.push(p); else if (p.type === 'ArrayPattern') p.elements.forEach((e) => names(e, out)); else if (p.type === 'ObjectPattern') p.properties.forEach((q) => names(q.type === 'RestElement' ? q.argument : q.value, out));
  else if (p.type === 'AssignmentPattern') names(p.left, out); else if (p.type === 'RestElement') names(p.argument, out);
  return out;
}

function readModule(file, code) {
  const ast = acorn.parse(code, { ecmaVersion: 'latest', sourceType: 'module', locations: true }), name = path.basename(file, '.js');
  const mod = { name, file, code, ast, imports: new Map(), exports: new Map(), classes: [], funcs: [], deps: [], unknown: new Map() };
  mod.scope = new Scope(null, null, mod, true);

  // A block's own declarations first, because code may use a name above the line that declares it.
  const hoist = (body, scope) => { for (let n of body) {
    if (n.type === 'ExportNamedDeclaration' && n.declaration) n = n.declaration;
    if (n.type === 'VariableDeclaration') for (const d of n.declarations) for (const id of names(d.id)) { const b = scope.declare(id.name, n.kind, d); b.declEnd = d.end; id._b = b; }
    else if (n.type === 'FunctionDeclaration') { const b = scope.declare(n.id.name, 'function', n); b.func = n; b.declEnd = scope.top ? 0 : n.start; n.id._b = b; }
    else if (n.type === 'ClassDeclaration') { const b = scope.declare(n.id.name, 'class', n); b.cls = n; n.id._b = b; n._b = b; b.declEnd = n.end; mod.classes.push(n); }
    else if (n.type === 'ImportDeclaration') { const from = n.source.value; if (from.startsWith('./')) mod.deps.push(from.slice(2, -3)); for (const s of n.specifiers) { const b = scope.declare(s.local.name, 'import', s); b.from = from.startsWith('./') ? from.slice(2, -3) : from; b.imported = s.type === 'ImportNamespaceSpecifier' ? '*' : s.type === 'ImportDefaultSpecifier' ? 'default' : s.imported.name; } }
  } };

  function visit(n, sc, parent, key) {
    if (!n || typeof n !== 'object') return; if (Array.isArray(n)) { n.forEach((x) => visit(x, sc, parent, key)); return; } if (!n.type) return;
    n._p = parent; n._k = key; n._s = sc;
    switch (n.type) {
      case 'Identifier': return use(n, sc, parent, key);
      case 'MemberExpression': visit(n.object, sc, n, 'object'); if (n.computed) visit(n.property, sc, n, 'property'); return;
      case 'Property': if (n.computed) visit(n.key, sc, n, 'key'); visit(n.value, sc, n, 'value'); return;
      case 'MethodDefinition': case 'PropertyDefinition': if (n.computed) visit(n.key, sc, n, 'key'); visit(n.value, sc, n, 'value'); return;
      case 'ImportDeclaration': case 'MetaProperty': return;
      case 'ExportNamedDeclaration': if (n.declaration) { visit(n.declaration, sc, n, 'declaration'); const d = n.declaration; for (const id of d.type === 'VariableDeclaration' ? d.declarations.flatMap((x) => names(x.id)) : [d.id]) mod.exports.set(id.name, sc.find(id.name)); } for (const s of n.specifiers) mod.exports.set(s.exported.name, sc.find(s.local.name)); return;
      case 'VariableDeclarator': pattern(n.id, sc, n); if (n.init) visit(n.init, sc, n, 'init'); bindInit(n); return;
      case 'ClassDeclaration': case 'ClassExpression': if (n.superClass) visit(n.superClass, sc, n, 'superClass'); n._methods = n.body.body; n.body.body.forEach((m) => visit(m, sc, n, 'body')); return;
      case 'FunctionDeclaration': case 'FunctionExpression': case 'ArrowFunctionExpression': {
        const s = new Scope(sc, n, mod); n._scope = s; mod.funcs.push(n); if (n.type === 'FunctionExpression' && n.id) n.id._b = s.declare(n.id.name, 'self', n);
        for (const p of n.params) for (const id of names(p)) { const b = s.declare(id.name, 'param', n); b.assigns.push('val'); id._b = b; } for (const p of n.params) pattern(p, s, n);
        if (n.body.type === 'BlockStatement') { n.body._p = n; n.body._s = s; hoist(n.body.body, s); visit(n.body.body, s, n.body, 'body'); } else visit(n.body, s, n, 'body'); return; }
      case 'BlockStatement': case 'StaticBlock': { const s = new Scope(sc, sc.fn, mod); n._s = s; hoist(n.body, s); visit(n.body, s, n, 'body'); return; }
      case 'ForStatement': { const s = new Scope(sc, sc.fn, mod); n._s = s; if (n.init?.type === 'VariableDeclaration') { hoist([n.init], s); n._loopVars = n.init.declarations.flatMap((d) => names(d.id)).map((i) => i._b); } for (const k of ['init', 'test', 'update', 'body']) visit(n[k], s, n, k); return; }
      case 'ForOfStatement': case 'ForInStatement': { const s = new Scope(sc, sc.fn, mod); n._s = s; visit(n.right, sc, n, 'right'); if (n.left.type === 'VariableDeclaration') { hoist([n.left], s); for (const id of names(n.left.declarations[0].id)) { id._b.assigns.push(n.type === 'ForInStatement' ? 'str' : 'val'); id._b.declEnd = 0; } pattern(n.left.declarations[0].id, s, n); } else visit(n.left, s, n, 'left'); visit(n.body, s, n, 'body'); return; }
      case 'SwitchStatement': { visit(n.discriminant, sc, n, 'discriminant'); const s = new Scope(sc, sc.fn, mod); n._s = s; n.cases.forEach((c) => hoist(c.consequent, s)); n.cases.forEach((c) => { c._p = n; if (c.test) visit(c.test, s, c, 'test'); visit(c.consequent, s, c, 'consequent'); }); return; }
      case 'CatchClause': { const s = new Scope(sc, sc.fn, mod); if (n.param) for (const id of names(n.param)) { const b = s.declare(id.name, 'param', n); b.assigns.push('val'); id._b = b; } n.body._p = n; const t = new Scope(s, sc.fn, mod); n.body._s = t; hoist(n.body.body, t); visit(n.body.body, t, n.body, 'body'); return; }
      case 'AssignmentExpression': case 'UpdateExpression': { const l = n.left || n.argument; if (l.type === 'Identifier') { l._p = n; l._k = 'target'; l._s = sc; const b = use(l, sc, n, 'target'); if (b) { b.writes++; b.assigns.push(n.type === 'UpdateExpression' ? 'num' : n); } } else if (/Pattern/.test(l.type)) { patternUse(l, sc, n); } else visit(l, sc, n, 'left'); if (n.right) visit(n.right, sc, n, 'right'); return; }
    }
    for (const k in n) { if (k[0] === '_' || k === 'type' || k === 'loc' || k === 'start' || k === 'end') continue; const v = n[k]; if (v && typeof v === 'object') visit(v, sc, n, k); }
  }
  // defaults and computed keys inside a declaring pattern are ordinary code
  function pattern(p, sc, parent) { if (!p) return; p._p = parent; p._s = sc; if (p.type === 'AssignmentPattern') { pattern(p.left, sc, p); visit(p.right, sc, p, 'right'); } else if (p.type === 'ArrayPattern') p.elements.forEach((e) => pattern(e, sc, p)); else if (p.type === 'ObjectPattern') p.properties.forEach((q) => { if (q.computed) visit(q.key, sc, q, 'key'); pattern(q.type === 'RestElement' ? q.argument : q.value, sc, p); }); else if (p.type === 'RestElement') pattern(p.argument, sc, p); else if (p.type === 'MemberExpression') visit(p, sc, parent, 'left'); }
  function patternUse(p, sc, parent) { pattern(p, sc, parent); for (const id of names(p)) { const b = use(id, sc, parent, 'target'); if (b) { b.writes++; b.assigns.push('val'); } } }
  function use(n, sc, parent, key) {
    const b = sc.find(n.name); n._b = b; if (!b) { mod.unknown.set(n.name, (mod.unknown.get(n.name) || 0) + 1); return null; }
    b.refs.push(n); if (sc.fn !== b.fn) b.captured = true; if (!b.top && n.start < b.declEnd) b.hoist = true;
    if (!(parent?.type === 'CallExpression' && key === 'callee' && !parent.arguments.some((a) => a.type === 'SpreadElement')) && key !== 'target') b.asValue = true; return b;
  }
  function bindInit(d) { const ns = names(d.id); if (d.id.type !== 'Identifier') { ns.forEach((i) => i._b.assigns.push('val')); return; } const b = d.id._b; if (d._p?._p?.type === 'ForOfStatement' || d._p?._p?.type === 'ForInStatement') return; b.assigns.push(d.init || 'val'); if (isFn(d.init) && b.kind === 'const' && !d.init.async) b.func = d.init; }

  hoist(ast.body, mod.scope); for (const n of ast.body) visit(n, mod.scope, ast, 'body'); return mod;
}

module.exports = { readModule, names, isFn, Scope, Binding };

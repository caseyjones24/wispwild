export let counter = 1; export function bump() { counter += 10; return counter; }
export class Shape { static make(w) { return new Shape(w); } constructor(w = 1) { this.tag = 'shape'; this.w = w; Shape.made = (Shape.made || 0) + 1; this.say = (s) => s + this.w; } name() { return 'shape'; } get tall() { return this.w > 1; } }
export class Box extends Shape { constructor(w, h) { super(w); this.h = h; } name() { return 'box of ' + super.name(); } get area() { return this.w * this.h; } set area(v) { this.w = v / this.h; } }
export const table = { a: { b: 'deep' } }; export const later = (v) => new Promise((ok, no) => (v < 0 ? no(new Error('below')) : ok(v)));

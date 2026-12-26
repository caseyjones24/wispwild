import { Land } from './land.js';
export class Hollin extends Land { constructor(G) { super(G, 'holl', { R: 200, heart: [0, 0], title: 'Hollin', names: {} }); } update(dt) { this.tick(dt); } next() { return null; } }

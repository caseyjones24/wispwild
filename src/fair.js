import { Land } from './land.js';
export class Fair extends Land { constructor(G) { super(G, 'fair', { R: 200, heart: [0, 0], title: 'Fair', names: {} }); } update(dt) { this.tick(dt); } next() { return null; } }

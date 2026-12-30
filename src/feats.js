// Feats: one extra sun shard on each single-isle world for pulling off its rule all at once, the way a Mario course hides a
// harder star. Nothing to collect and no timer on screen: the world just notices when it happens.
//   Rimehollow: every fire bowl burning at once. Clockroot: every gear turning at once. Bloomreach: three vines standing at
//   once. Hollowmoon: the lantern carried all the way across its bridge. Dunereach: a road of six glass patches in the lake.
//   Stormcrest: three thunderclouds rumbling at once. Prismhold: its crystals holding all four spells at once.
//   Echovale: three echo stones counting down at once. Capwood: three different caps without touching the ground. Bubblemere: four bubbles afloat at once. Tumbledown: a gong rung by the boulder you stand on. Teeterfall: a catapult throw with a stone and three splashes in its far pan.
//   Tidewell: a Terra pillar standing on each of the three sunken stones at once.
//   Ringwold: three passes through the two rings of the endless lane within eight seconds.
//   Yearwood: all four seasons, one after another, within fifteen seconds.
//   Weirholm: out to the west islet on the flume raft and home on its steam, without setting foot on the islet.
// Shards through G.missions.extra/win (key 'feat'), so they save like any mission.
const FEATS = {
  rime: { name: 'Every fire bowl burning at once', test: (G) => G.rime.bowls.length && G.rime.bowls.every((b) => b.lit) },
  clock: { name: 'Every gear turning at once', test: (G) => G.clock.gears.every((g) => g.spin > 0) },
  bloom: { name: 'Three vines standing at once', test: (G) => G.bloom.mesas.every((m) => m.bud.state === 'grown') },
  moon: { name: 'Carry the lantern across', test: (G) => G.moon.bridges.some((b) => b.lantern && b.lantern.t > 0.93) },
  tide: { name: 'Three pillars on the sunken stones', test: (G) => G.tide.stumps.length && G.tide.stumps.every((st) => G.platforms.some((q) => q.base !== undefined && Math.hypot(q.x - st.pos.x, q.z - st.pos.z) < 1.6)) },
  storm: { name: 'Three thunderclouds at once', test: (G) => G.storm.clouds.filter((c) => c.thunder > 0).length >= 3 },
  tee: { name: 'The heaviest throw', test: (G) => G.tee.fullThrow !== undefined && G.player.grounded && G.time - G.tee.fullThrow > 0.3 && G.time - G.tee.fullThrow < 8 }, // on landing, so the celebration does not freeze the throw
  gliss: { name: 'Brought up short', test: (G) => !!G.gliss.feat }, // a stud raised in a sliding block's path stops it
  mum: { name: 'In step', test: (G) => !!G.mum.feat }, // three mummers walking with you at once
  span: { name: 'Full tilt', test: (G) => !!G.span.feat }, // thrown off the hill line at full speed: the tower raised all the way and the line taut
  sway: { name: 'Treetop run', test: (G) => G.sway.chain >= 5 }, // five lianas without touching the ground
  slip: { name: 'Caught mid-lean', test: (G) => G.slip.caughtAt !== undefined && G.slip.t - G.slip.caughtAt < 0.5 }, // a column baked while it is still leaning over
  lode: { name: 'Three to one pillar', test: (G) => G.lode.drawAt !== undefined && G.lode.t - G.lode.drawAt < 0.5 }, // one Terra pillar drawing three pieces of iron at once
  trun: { name: 'Three fires at once', test: (G) => G.trun.steaming() >= 3 }, // three kettles boiling at once
  wool: { name: 'Seven in the air', test: (G) => G.wool.fiveAt !== undefined && G.wool.t - G.wool.fiveAt < 0.5 }, // seven lumbs afloat at once
  weir: { name: 'Out by water, home by steam', test: (G) => G.weir.roundAt !== undefined && G.time - G.weir.roundAt < 3 }, // the flume out, the steam home, never a foot on the islet
  tind: { name: 'Ride the fire', test: (G) => G.tind.surfAt !== undefined && G.time - G.tind.surfAt < 3 }, // ten seconds aloft on a grass fire's hot air, in one flight
  year: { name: 'Turn the whole year', test: (G) => G.year.fourAt !== undefined && G.time - G.year.fourAt < 3 }, // all four seasons within fifteen seconds
  ring: { name: 'Run the endless lane', test: (G) => G.ring.looped !== undefined && G.time - G.ring.looped < 3 }, // three passes through the facing rings in eight seconds
  roll: { name: 'Ride a boulder into a gong', test: (G) => G.roll.rodeIn !== undefined && G.time - G.roll.rodeIn < 3 },
  bub: { name: 'Four bubbles afloat at once', test: (G) => G.bub.bubbles.length >= 4 },
  cap: { name: 'Three caps in one bounce', test: (G) => G.cap.chain.size >= 3 },
  echo: { name: 'Three echoes waiting at once', test: (G) => G.echo.pending.filter((e) => e.st).length >= 3 },
  prism: { name: 'Every spell held at once', test: (G) => ['fire', 'wind', 'water', 'stone'].every((k) => G.prism.crystals.some((c) => c.kind === k)) },
  dune: { name: 'A road of glass across the lake', test: (G) => { const L = G.dune.pits[0]; return G.dune.patches.filter((q) => q.glass && Math.hypot(q.x - L.c.x, q.z - L.c.z) < L.R).length >= 6; } },
};

export class Feats {
  constructor(G) { this.G = G; for (const [id, f] of Object.entries(FEATS)) G.missions.extra(id, 'feat', f.name, () => !!G.state.seen?.[id] || !!G.state.solved[`m-${id}-feat`]); }
  update() { const G = this.G, f = FEATS[G.level]; if (!f || G.cut || G.missions.done?.(G.level, 'feat') || G.state.solved[`m-${G.level}-feat`]) return; if (f.test(G)) { G.missions.win(G.level, 'feat', G.player.pos.clone()); G.ui.banner('a feat', f.name, 'Nobody has ever done that before'); } }
  restore() {} fireAt() { return false; } waterAt() { return false; } gust() {} targets() {} solidHit() { return false; } interact() { return null; }
}

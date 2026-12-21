# Wispwild: handoff notes

A browser 3D adventure for Xbox (Edge) and desktop. Read `README.md` first for what the game is and how to run it. This file is for whoever continues the work.

## State of this branch (`claude/gallant-fermi-jdwvt0`)

Playable and tested end to end: five islands (Emberfall, Mistmere, Galecrest, Duskmoor, Hushpeak), the boss and the ending, a sky-ship and star map, and a second world of four islands (the Cinderglass hub, Spoutfield, Pumice Drift, Cinder Hollow), a third, fourth and fifth world of one island each (Rimehollow, Clockroot, Tidewell) and a last ending when all five worlds are awake, plus side content: 27 heart blossom trials (4 of them the wonders, 4 on Cinderglass, 1 each on Rimehollow, Clockroot and Tidewell), 4 wind roads with wayfarer's caches, 3 villagers, a garden, Wren's stall, Moss's trial board, 5 critters and 46 sparklings. `tools/playtest.js` runs 67 checks and all pass. The earlier `claude/more-islands` work is merged in and finished.

Changes after the owner's first Xbox play: the camera rises over obstacles instead of zooming in (minimum distance 5), companion wisps are a dim ring over the head that fades when the camera is close, and auto-aim penalises steep angles so it no longer shoots at things overhead.

Changes after the owner's second report (islands felt small and cramped, the boss arena too tight, three islands in under 30 minutes): every story island and the arena are 1.6 times wider (`SC` in `world.js`), the arena has cover, four new trials fill the new space, and wind roads give something to do between islands.

Changes after the owner's third request (each island should feel like its own level inside one big world, and later that world becomes one of several worlds in a solar system): `src/levels.js` makes every isle a level. Only the current level and the roads touching it are drawn; the bridge has a mist veil, the ferry is a fade door, arrival shows a title card, and each level has its own palette, weather and music (`LOOK`). Each story isle then got a wonder (`src/wonders.js`): sky lanterns and the Great Ember Tree, fishing at the Mistmere pier, the Galecrest wind harp, and the Duskmoor star stones and telescope, which reveals Cinderglass in the sky. After the telescope, Sable reveals Ilo's sky-ship, the Wayfarer, moored off the west cliff of home (`src/voyage.js`). Its helm opens a star map (a separate scene: sun, five worlds, three still locked) and sails to Cinderglass, a second world far out at x 3200 (`src/cinder.js`). Cinderglass adds one rule, lava: it burns, water cools it into walkable stone for 18 seconds, fire melts it. Its goal is three ash vents, each sealed by Tide then Terra, which ready the Glass Heart (`heart6`). Then Cinderglass grew three more islands (`src/cisles.js`), each reached from the hub by a heat road (road vents with an orange core): Spoutfield (lava fountains leap in rows; water freezes one mid-leap into a standable column, fire melts it; climb each run to stoke a forge), Pumice Drift (a lava lake; ride a pumice raft, gust to sail it, gust three glass bells) and Cinder Hollow (cinderlings: fire heals them, fresh water hurts; three water hits douse each of three ember nests). Their hearts are `heart7` to `heart9`; all four Cinderglass hearts give +1 max health. Then the third world, Rimehollow (`src/rime.js`, centred at x -3200), unlocked on the star map when all four Cinderglass hearts are awake (`wonders.rime`). Its rule is cold: warmth drains away from heat (20 seconds from full, 2.6 times faster in the blizzard gusts); at zero you are hurt and put back at the last warm spot. Heat comes from fire bowls (burn 34 seconds, water douses them), kindled watchfires, the hot spring and the ship's helm. Water freezes where it lands: ice ledges on frost walls (the mesa and the spire, both solid platforms), floes on the lake; fire melts both. Three watchfires (north past the blizzard field with its windbreak stones, on the mesa, on the lake islet) ready the Rime Heart (`heart10`); once awake the isle is warm. Then the fourth world, Clockroot (`src/clock.js`, centred at z 3200), unlocked when the Rime Heart wakes (`wonders.clock`). Its rule: wind turns gears and gears drive machines only while they spin (`SPIN` seconds per gust). Three machines: a lift by the west tower (engages 1.2 s after the gust, so you can step on), cog steps that spiral up the east tower, a swing arm from the north edge out to an islet (`clockisle`). A clock at the end of each (`state.clock.clocks`) readies the Root Heart (`heart11`); the bell on the lift tower is a heart blossom. Then the fifth world, Tidewell (`src/tide.js`, centred at z -3200), unlocked when the Root Heart wakes (`wonders.tide`). Its rule is the tide (`TIDE_T`: 18 s low, 8 rising, 18 high, 8 falling; levels in `TSEA`): sandbars (`TBARS`) are dry only at low tide, driftwood `rafts` float up at high tide, water deeper than 1 sweeps you to the last dry spot above the high-tide line, Terra auto-aims at three sunken pillar stones (`stumps`, only while casting Terra: `G.spells.kind`). Three conch shrines (`TSHRINES`: east by sandbar, west by pillars, north by rafts) ready the Tide Heart (`heart12`); the sea stack is a heart blossom. When every heart of all five worlds is awake (`WORLD_HEARTS` in `main.js`), `solarFinale()` gives a heart and 100 motes and opens the Five Worlds panel (`state.solar`); the Hush or the Tide Heart can be last. Then world guardians (`src/guardians.js`, one module in `G.extras`): Cinderglass (on the hub, `heart6`) and each single-isle world has one that wakes by its heart 20 seconds after the heart is awake (or after you arrive), once you are within 13 of it. `Guardian` holds the shared parts (health, a per-opening damage cap, shots, ground waves, contact, reset when you leave or fall, the reward of +1 max health and 60 motes, state key `guard`); `Titan` (Cinderglass: ember heals it, three Tide splashes turn it to `stone`, a rising Terra pillar within 3 does 2), `Sentinel` (gust its back gear from behind, `wind` then `stall`), `Warden` (four fire bowls of its own; a lit bowl within 4.2 melts it, `melt`) and `Leviathan` (follows `G.tide.phase`: swims and spits at high tide, `stranded` at the beach nearest the player at low tide, `dry` after a gust). The boss bar shows the active guardian's name (`ui.boss(frac, name)`). Home grows with the solar system in the Hall of Worlds (`src/keepsakes.js`, the islet `keep` south of home, region `home`): an orrery whose planets show when found, colour when awake and wear a ring when the guardian is beaten, and a plinth per world with a keepsake. The owner asked about levelling, evolving, gear and mounts, so wisps now evolve (`src/bond.js`, `G.bond`): a cast at a real target (anything `aim()` picks) adds 1 bond to that wisp (a gust or a Terra pillar under your own feet adds 0.4); at `EVO[k].need` (Ember 45, the rest 30) the wisp becomes its second form, with a banner, a halo ring (`Wisp.setEvolved`) and a new HUD name. Blaze fires two extra side sparks that only seek foes (`sideHit`, so they never light the wrong lamp or heal the Titan); Tempest reaches 15 instead of 11 and gust-hops twice (`gustJumped` is now a count); Crag raises wider pillars (r 2.3) that last 16 s, four at once, with a shockwave; Torrent splashes at radius 4 and bounces once for a second splash. Pillar height is unchanged on purpose, so routes stay the same. State keys `bond`, `evo`; an older save is credited 3 bond per awake heart. URL `evo=1` evolves every wisp you have. Companion wisps are now `userData.global` once befriended (before this, a wisp whose home isle was not the starting level was hidden after loading a save). Suggested next: a rideable sky creature, guardian charms. Next otherwise: real-hardware tuning.

Not yet done: nobody has played the new content with a controller. The ring-run limits (18, 26 and 34 seconds, about 1.5 times a scripted bot's time) are guesses, as are the wind-road spacing and the vent height (16). The six-reviewer bug hunt mentioned in older notes was never rerun.

## The owner's brief

- Wants an original world (no existing franchises), an RPG-flavoured adventure with magic, "really fun, with lots of things I wouldn't know to think of".
- Likes: Pokémon, Mario 64, Zelda, Assassin's Creed, Skyrim, Fable, Stardew Valley.
- Is not a game designer and has asked Claude to act as lead designer: make the calls, explain them briefly, keep building.
- Cares a lot that it looks good. Earlier Claude-built games of theirs "didn't turn out great".
- Plays on an Xbox in the browser, so controller-first and TV-readable text are requirements, not extras.

## Design pillars (keep these)

1. **Movement is the first toy.** Run, variable jump, glide, air dash and gust-hop must feel good before anything else is added.
2. **Few rules that combine.** Fire lights and burns and makes rising air. Wind pushes, lifts and carries. Stone raises ground. Light drives gloom away. New content should add a rule that interacts with the others, not a one-off scripted trick.
3. **Small, dense islands.** Each island is a compact playground with several routes to every goal.
4. **Colour is the reward.** The asleep world is cool grey; colour exists only where there is light (around the player, lit braziers, the lighthouse) until the heartstone wakes the whole isle.
5. **Home grows.** Lantern Rest should gain people, buildings and upgrades as islands wake.

## Running and testing

No build step. `index.html` uses an import map pointing at `vendor/three/` (three.js r170 copied from npm, with the few addons used).

```bash
python3 -m http.server 8123
```

With that server running, from `tools/`:

```bash
node playtest.js
```

```bash
node padtest.js
```

```bash
node shot.js out.png "fresh=1&autostart=1&give=1&awake=1&tp=4,3,10&yaw=0.9&q=2" 5000
```

- `playtest.js` plays every island through a scripted input hook and prints PASS/FAIL (67 checks, all passing at handoff; it plays the whole game from the first step to the ending, then the trials, villagers, a critter, the garden, the four wide-isle trials, a wind road and the four wonders). It needs Playwright with Chromium. Enemies wander randomly, so a combat check can occasionally fail on one run and pass on the next; rerun before assuming a regression. `G.peace = true` is a test-only switch that makes gloomlings ignore the player.
- `padtest.js` fakes a standard gamepad and checks the real input path.
- `shot.js` takes a screenshot. Headless Chromium uses software rendering (about 3 fps), which is fine for pictures and useless for judging performance.

URL parameters for testing: `fresh=1` ignore the save, `autostart=1` skip the title, `give=1` the first three wisps (`give=2` all four), `awake=1` Emberfall woken and lighthouse lit (`awake=2` Mistmere too, `awake=3` Galecrest too, `awake=4` Duskmoor too, `awake=5` the ending reached), `cp=home|main|mist|gale|dusk|hush|arena` starting checkpoint, `up=1` all workshop upgrades, `evo=1` every wisp you have evolved, `tp=x,y,z`, `yaw=`, `pitch=`, `q=0|1|2` quality, `sim=1` freeze the real loop so only `window.__sim(frames, {axes, held, press})` advances the game, `nodyn=1` no automatic resolution drop. `ship=1` the telescope has found Cinderglass and the sky-ship is yours (`cp=cinder|cspout|craft|chollow` starts on a Cinderglass isle). `rime=1` Rimehollow is on the star map too (`cp=rime` starts there). `worlds=1` every world is on the star map and the ship is yours (`cp=clock`, `cp=tide`). `window.__G` is the game object and `window.__cam` the camera.

## Code map (`src/`)

| File | What it holds |
| --- | --- |
| `main.js` | Boot, asset loading, renderer and bloom, camera, main loop, story beats (befriend, keeper dialogue, lighthouse, heart cutscene), interaction prompts, save/load, pause |
| `world.js` | Island definitions (`ISLANDS`), `groundAt`, ramps, static `colliders`, terrain meshes, trees/rocks/props, grass, water, bridge, lighthouse |
| `shaders.js` | The asleep/awake colour effect (`patchLit`, shared uniforms `U`), sky, cloud sea, grass and water shaders |
| `player.js` | Movement feel: constants at the top, jump, glide, dodge, platform riding, animation choice |
| `spells.js` | Ember, Gale, Terra, Tide and the six combos; `fireAt` and `waterAt` are the only places fire and water touch the world |
| `quests.js` | Heart blossom trials: `Charge` (torch, pinwheel, basin, fire bowl) and `ChargeGroup`, `Plate`/`PlateSet`, `GloomNest`, `RingRun`, `Summit` (reach a spot), `Kindling` (hot-air lift), `Sapling` (water grows a step), `Boulder` (wind pushes it), `Blossom`, and the `Quests` layout. Hooks `fireAt`, `waterAt`, `gust`, `targets` (auto-aim) are called from `spells.js` |
| `wonders.js` | One landmark and activity per story isle: `SkyLantern` and the Ember Tree, fishing (`FISH`, the pier), the wind harp, the star stones, telescope and the Cinderglass planet. Same hook methods as `Quests` (`fireAt`, `waterAt`, `gust`, `targets`, `solidHit`, `interact`); its blossoms and the tree's summit are registered in `G.quests`. State key `wonders` (`fish`, `stars`, `cinder`) |
| `cinder.js` | Cinderglass, the second world's first island: lava cells (`InstancedMesh` of hexes, `cool` timers), three ash vents, the Glass Heart, the ridge blossom, glass and basalt scatter. Same hook methods as `Quests`. State key `cinder` (`vents`) |
| `cisles.js` | The three outer Cinderglass isles: `lavaAt(id, wx, wz)` (their lava, read by `cinder.js`), Spoutfield's `spouts` (`leap()`, `freeze()`, `melt()`, forges on mesas), Pumice Drift's rafts and bells, Cinder Hollow's `NESTS` and the `Cinderling` class (fearless, healed by fire via `G.spells.hitKind`). Same hook methods as `Quests`. State key `cisles` (`forge`, `bells`, `nests`) |
| `rime.js` | Rimehollow: warmth (`warmth`, `heat()`, `chill()`, the HUD bar and frost overlay it adds itself), the blizzard (`GUST`, windbreak `stones`, `field`), fire `bowls` and watchfires (`fires`, both `Brazier`s kept out of `G.fires` so they skip the story lamp logic), frost `walls`, the `lake`, ice pieces in `ice` (ledges and floes, at most 10), the Rime Heart, the aurora, pines. Same hook methods as `Quests`, all inactive off its level. State key `rime` (`fires`) |
| `clock.js` | Clockroot: `gears` (a gust sets `spin`), the `lift`, the `cogs`, the swing `arm`, the three `clocks` (`setClock`), the tower bell blossom, the Root Heart, the orrery rings. Only wind does anything here. State key `clock` (`clocks`) |
| `tide.js` | Tidewell: the `sea` (rises and falls, `tideK()`, `phase`), the tide gauge HUD, `rafts`, the sea `stack` blossom, the sunken `stumps` Terra aims at, the conch `shrines` (`sound`), `sweep()` back to `safe`, gulls. State key `tide` (`shrines`) |
| `guardians.js` | The world guardians: `Guardian` base, `Sentinel` (Clockroot), `Warden` (Rimehollow, with its own fire bowls), `Leviathan` (Tidewell), and the `Guardians` module with the shared hooks. State key `guard` |
| `bond.js` | Wisp bond and evolution: `EVO` (names, costs, colours), `gain()`, `evolve()`, the pause-menu line. The stronger spells themselves are in `spells.js` (look for `evo`) |
| `keepsakes.js` | The Hall of Worlds: the orrery and the five plinths, read by `interact`. No state of its own; it reads the heart, `wonders`, `guard` and `solar` flags |
| `voyage.js` | The sky-ship (built from primitives, moorings with a gangplank of platform discs), the star map (`WORLDS`, its own scene drawn instead of the game while open via `G.mapView`) and travel between worlds (fade, move ship and player, `showLevel`). State keys `ship`, `shipAt` |
| `home.js` | Villagers (`VILLAGERS`), critters (`CRITTERS`), garden plots, Wren's stall (`SHOP`), Moss's board, and the perks they give (`apply()`: `G.runMul`, `G.hopV`, `G.darkRate`, magnet) |
| `entities.js` | Wisps, motes, braziers, springs, seed pods, brambles, gloomlings, heartstone, keeper, and `populate()` (the level layout of both islands) |
| `fx.js` | Pooled additive particles, glow sprites |
| `audio.js` | Synthesised sound effects and generative music (no audio files) |
| `input.js` | Gamepad (standard mapping) plus keyboard/mouse, rumble |
| `ui.js` | DOM HUD, dialogue, banners, pause menu |

Things worth knowing before changing them:

- **Island scale.** The five story islands and the arena carry `S: SC` (1.6). Layouts are written in design coordinates and `P(id, lx, lz)` multiplies by `S`, so a layout spreads out with its island. `PW(id, wx, wz)` places at an unscaled world offset, and `PA(id, ax, az, dx, dz)` at a scaled anchor plus an unscaled offset, for tight groups (a ring of brambles round a villager) that must not spread. Small islets have no `S`. `ARENA_R` is the arena's world radius.
- **Wind roads.** `ROADS` in `world.js` generates the road islets (ids `road-<dest>-<k>`) and pushes them into `ISLANDS`; their region and level are `road-<dest>`. `populate()` gives each a `Vent` (`G.roadVents`, also in `G.vents`) with `always = false`; `updateRoads()` in `main.js` keeps a road's vents on only while `roadOpen()` holds (both isles ferry-reachable and the player can glide). Caches are `G.caches`, state key `caches`.
- **Levels.** `src/levels.js`. A level is an island's region (`LEVEL_OF(id)`; the arena belongs to `hush`, each wind road is its own level `road-<dest>`). `showLevel(G, lv)` sorts every scene child by where its bounds stand and puts objects of unseen levels on render layer 1, which the camera does not draw, so game code can keep using `.visible`. Set `userData.global` for things seen everywhere (player, sky, particles) or `userData.level` when an object's root is not where it appears (gloomlings sit at the origin until they first move). Objects added later must call `placeNew(o)`. Trees, rocks and flowers are batched per level for this. `G.level` changes when `levelFor(G.region)` changes (walking) or when the ferry fade is black. `LOOK[level]` holds the title, `[asleep, awake]` colours for sky, fog, sun, hemisphere light and cloud sea, a fog distance factor, the weather kind and the music style; `blendLook()` and `updateWeather()` in `main.js` apply them, `setMusic()` in `audio.js` changes key and tempo at the next bar. Motes on other levels are hidden by `G.seen`.
- **Fixed camera views.** Set `G.camView = { pos, at }` to hold the camera (the telescope does this); interaction prompts are hidden while it is set.
- **Other worlds** live in the same scene, far away (Cinderglass is centred at x 3200, `CINDER` in `world.js`), and are their own levels, so the level system hides everything else. The sky and the cloud sea follow the camera. `ORDER` in `main.js` includes `cinder`; `known(id)` keeps it out of the pause lists until the telescope has found it. A new world needs an island in `ISLANDS` with `pal` for its ground colours, a `REGION`/`LEVELS` entry, a `LOOK` entry, a music style, a `SPAWN`, a mooring in `Voyage`, and its `WORLDS` entry unlocked.
- **Cinderglass isles.** `CINDER_ISLES` in `world.js` lists all four; lava cells for all of them live in `cinder.js` (tagged with `isle`), and burning only happens while `G.level` is one of them. A solid platform directly below the player shields from the heat (rafts, frozen columns). After a burn the player is put back on the last grounded spot away from lava (`Cinder.safe`). Dawn does not kill cinderlings: they belong to another world.
- **Worlds and the star map.** `WORLDS` in `voyage.js`; a world is known when `state.wonders[id]` is set (`cinder` by the telescope, `rime` by waking all of Cinderglass, `clock` by the Rime Heart, `tide` by the Root Heart). Worlds with one isle and their own rules are modules in `G.extras` (`rime`, `clock`, `tide`): spells and the main loop call the same hook methods on each, so a new world only needs adding there. `worldOf(region)` maps isles to worlds; each world needs a mooring in `Voyage.moors`. The Cinderglass planet in the sky is only drawn on Wispwild levels. Motes are capped at `MOTE_CAP` (640) in `entities.js`.
- **Arena cover.** Platforms with a `base` field (arena columns, Terra pillars) stop the Hush's orbs. `colliders` entries with `camOnly` steer the camera but do not block the player.

- **Coordinates.** Each island has a centre and local coordinates (x east, z south). `P('main', lx, lz, up)` gives a world point on the ground. Level layout uses these everywhere.
- **Ground.** `groundAt(x, z, yRef)` returns the highest surface not far above `yRef`, so islets can float over other islands. Islands are treated as solid for a few units below their surface so nothing falls through at low frame rates.
- **Colour effect.** Any built-in material must go through `patchLit()` (or `patchTree()` for a model) or it will stay coloured while the world is grey. The player and glowing things are deliberately not patched. `U.uLit` holds 10 spheres of colour (`MAX_LIT`): slot 0 player, 1 to 4 the four nearest lit lamps anywhere (`G.allLamps`, which includes lanterns, Moss's campfire and lit trial torches), 5 lighthouse, 6 firewhirl, 7 to 9 the three nearest awake heartstones. `uGlobal` stays 0 until the ending, when it ramps to 1 and the whole world, far islands included, turns to colour.
- **Awake is local.** Each woken heartstone keeps a sphere of colour (`WAVE` in `main.js`). Sky, fog, sun and music warm up when the player is inside one and cool again outside, via `G.warm`.
- **Platforms.** Anything walkable that is not terrain is an object in `G.platforms` (`x, z, r, top, bottom, solid`, optional `vx/vz/vy`, `bounce`, `ice`). Pillars, skystones, ice, bloom leaves, leaf pads and the ferry stone all use it. They are jump-through from below.
- **The finale.** Hushpeak is the `hush` base island, four tier islets (`HUSH_TIERS` in `world.js`) and the `arena` on a spire. The boss is `Hush` in `entities.js`, a `Gloomling` subclass with states sleep, shroud and exposed; it calls `G.onHushWakes/onHushRises/onHushDefeated` in `main.js`. Its four lamps are ordinary `Brazier`/`Spring` objects flagged `arena` (`G.arenaLamps`); `G.fires` and `G.wells` are the lists the spells use so that arena lamps count. Defeat starts the `hush` cutscene, which sets `state.heart3`, ramps `uGlobal` and opens the ending panel (`showEnding`). A full respawn resets the fight.
- **Small islets are thin.** `groundAt` treats big islands as solid for 4 units below the surface (so nothing falls through), but islets with radius under 10 only for 1.2, so spells and jumps underneath them are not caught.
- **Enemies** are `Gloomling` and its subclasses `Gloomshell` (armoured; `blocks()` turns hits away until it lands on its back after being thrown) and `Gloomwing` (flies; its own `update`). Spells only rely on the shared fields and on `damage(n, from, G, knock, heavy)`, `freeze()` and `die()`, so a new variant needs no spell changes.
- **Upgrades** live in `UPGRADES` in `main.js` and `state.up`; `applyUpgrades()` turns them into `G.magnet`, `G.cdRate` and `player.canDouble`. The workshop reuses the pause menu (`ui.openPause(items, title, showControls)`).
- **Home growth** is `growHome()` in `main.js`: props and Pip are added when a heartstone's flag is set, at load or at the end of the wake cutscene.
- **Water bodies** are in `WATERS` in `world.js`; the Mistmere lake's `level` rises at runtime.
- **Lights.** three.js r170 uses physical light units, so intensities around 3 are normal here.
- **Layout randomness** uses seeded generators so the island is identical every run and at every quality level. Enemy wandering uses `Math.random`.
- **Trials and home.** State keys: `blossoms`, `solved`, `runBest` (trials), `villagers`, `critters`, `garden` (home). Every spell touches them through the hook methods on `G.quests` and `G.home`; anything new that fire, water or wind should affect goes there. Auto-aim bonuses matter: a big bonus on a far target steals shots from lamps in front of the player (this broke the Duskmoor route once).
- **Save.** `localStorage` key `wispwild-save-v1` holds `G.state`. Position is not saved; you restart at the last checkpoint (home or the last island you stood on). Grown seed pads are not saved either. New motes must be added after existing ones in `populate()`, because saves store collected motes by index.

## Not verified, and known rough edges

- **Never run on a real Xbox or any real GPU.** Performance, controller feel and audio start are untested on hardware. First thing to check on the console: does it hold a steady frame rate at Medium, and does the B button dodge or does Edge treat it as "back"? (LT also dodges for that reason.)
- **Memory on the console.** The owner reported the link would not open on the Xbox after the five worlds were added. Old saves from every earlier version load cleanly, and the live site loads in desktop Chromium, so the likely cause is memory: every world is built at startup. Grass was the bulk (about 170 MB of vertex data at Medium); it is now instanced (`makeGrass` in `shaders.js`, 32 bytes a blade, and the CPU copy is dropped after upload), which took the JS heap at Medium from about 330 MB to 170 MB. If a visit does not finish loading, `wispwild-booting` is still set next time and the game starts on Low. If it still fails, the next step is building other worlds only when the ship first sails there.
- **Sound may not start from a controller press** in some browsers, because they want a click or key press first. The code retries on every input event. If the Xbox stays silent, add a visible "press A" step that Edge counts as a click.
- **The boss is untuned.** 12 health, at most 4 damage per exposure, 7.5 seconds exposed, orbs every 2.8 to 1.3 seconds, a ground ring every 7 to 4 seconds. Nobody has fought it with a controller yet. A health bar shows at the top during the fight.
- **Enemy difficulty is untuned.** Twelve plain gloomlings on Emberfall; seven plain, two gloomshells and three gloomwings on Mistmere. Speeds, the gloomwing's dive and upgrade prices are first guesses.
- **The workshop's "not enough motes" message** appears as a HUD hint behind the dimmed menu, so it is easy to miss.
- **Performance with two islands is unmeasured.** Grass is one mesh per island and is hidden beyond about 120 units from the island's edge; trees, rocks and enemies on the far island are always drawn and updated.
- **Tide does no damage** (it soaks and slows). That is a design choice to revisit after playtesting.
- **Camera** pulls in for trees, rocks and buildings but not for terrain ridges (it only lifts above the ground).
- Headless screenshots occasionally come out as the plain page background (#0b0f1a): the capture caught the canvas between frames. Retake it; it is not a rendering bug (a NaN through bloom would be pure black).
- A half-black screen appeared once in a test screenshot when a decorative cloud overlapped the camera. Clouds were moved away from the islands and it has not recurred, but the exact cause was not pinned down.
- Grass does not receive shadows.
- The keeper has one model and no walking; dialogue is linear.

## What to build next (suggested order)

1. **Feel pass on real hardware** with the owner: `player.js` constants, camera, ring-run limits, enemy numbers, boss tuning.
2. **Give the garden more to do**: more seed kinds that want different elements (a sunpetal that needs fire nearby), and recipes at Wren's stall.
3. **Make frozen gloomlings useful**: pushable, standable ice blocks, which would also hold plates down.
4. **Guardian encounters** per island solved with combos rather than damage.
5. **Custom art** for wisps, critters and villagers (villagers are recoloured copies of the keeper model).

## Conventions

- Plain ES modules, no framework, no build. Keep it deployable by copying the folder to any static host.
- UI text sizes are in `vh` and everything sits inside a 5% safe margin, because TVs crop edges.
- Assets must be CC0 or similarly open; keep each pack's licence file next to it.

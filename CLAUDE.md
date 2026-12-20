# Wispwild: handoff notes

A browser 3D adventure for Xbox (Edge) and desktop. Read `README.md` first for what the game is and how to run it. This file is for whoever continues the work.

## STATE OF THIS BRANCH (`claude/more-islands`): unfinished, read this first

The finished, tested game is on `claude/finale` (pull request #1): three islands, a boss and an ending, 44 passing playtest checks. Merge that one to play.

This branch is work in progress on top of it, started because the owner said the game (about an hour) is too short. It loads and all five islands can be visited, but **none of the new content has been played or tested**, and `tools/playtest.js` has NOT been updated and will fail from the Hushpeak ferry check onward.

What was added here:

- **Story order is now** Emberfall, Mistmere, Galecrest, Duskmoor, Hushpeak. Hushpeak unlocks after Duskmoor (`heart5`).
- **`ISLE` table and `ORDER` in `main.js`** replace the per-island special cases: `G.onLamp`, `G.heartOf`, `G.lampsOf`, `G.allLamps`, `wakeHeart(id)`. The colour slots are now: 0 player, 1 to 4 the four nearest lit lamps anywhere, 5 lighthouse, 6 firewhirl, 7 to 9 the three nearest awake heartstones. Checkpoints come from `regionAt()` in `world.js` instead of coordinate thresholds.
- **Galecrest** (wind): `Chime` lamps rung by a Gale gust, `Vent` updraft columns, one vent driven for 14 seconds by a windmill (`G.mills`). Three chimes sit on the floating `CRESTS`.
- **Duskmoor** (dark): thick black fog (`G.dark`), the player loses a heart about every 3 seconds outside lamp light (`G.darkT`, vignette via `ui.dark`), `Lantern`s that burn down after 34 seconds, three pyres (ordinary `Brazier`s), one inside a bramble ring (bramble group 2).
- **Sparklings**: 46 hidden collectibles (`Sparkling`, positions in `SP` at the end of `populate()`), a HUD counter, per-island counts in the pause menu, and four rewards from Sable (`SPARK_REWARDS`).
- **Test tools** take `PORT` from the environment (default 8123). URL parameter `awake` now runs 1 to 5 (5 is the ending) and `cp` accepts `gale` and `dusk`.

What still has to be done before this is mergeable:

1. Play or script each new island end to end. Unverified by any run: that each vent actually carries the player to its crest, that the windmill-timed vent is reachable in 14 seconds, that every Duskmoor lantern gap is survivable, that the spawn point on Duskmoor is not an instant heart loss, and that all 46 sparkling positions are reachable (they were placed by reasoning about heights, not by testing).
2. Extend `tools/playtest.js`: Galecrest and Duskmoor checks, a sparkling and reward check, and the ferry menu index for Hushpeak (it is now the fourth entry).
3. Update README and the rest of this file (code map, slot numbers, "what to build next") once the above holds.
4. A six-reviewer bug hunt over `claude/finale` was started and failed on a usage limit before returning anything. It is worth rerunning; nothing from it exists.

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

- `playtest.js` plays both islands through a scripted input hook and prints PASS/FAIL (44 checks, all passing at handoff; it plays the whole game from the first step to the ending). It needs Playwright with Chromium. Enemies wander randomly, so a combat check can occasionally fail on one run and pass on the next; rerun before assuming a regression. `G.peace = true` is a test-only switch that makes gloomlings ignore the player.
- `padtest.js` fakes a standard gamepad and checks the real input path.
- `shot.js` takes a screenshot. Headless Chromium uses software rendering (about 3 fps), which is fine for pictures and useless for judging performance.

URL parameters for testing: `fresh=1` ignore the save, `autostart=1` skip the title, `give=1` the first three wisps (`give=2` all four), `awake=1` Emberfall woken and lighthouse lit (`awake=2` Mistmere too, `awake=3` the ending reached), `cp=home|main|mist|hush|arena` starting checkpoint, `up=1` all workshop upgrades, `tp=x,y,z`, `yaw=`, `pitch=`, `q=0|1|2` quality, `sim=1` freeze the real loop so only `window.__sim(frames, {axes, held, press})` advances the game, `nodyn=1` no automatic resolution drop. `window.__G` is the game object and `window.__cam` the camera.

## Code map (`src/`)

| File | What it holds |
| --- | --- |
| `main.js` | Boot, asset loading, renderer and bloom, camera, main loop, story beats (befriend, keeper dialogue, lighthouse, heart cutscene), interaction prompts, save/load, pause |
| `world.js` | Island definitions (`ISLANDS`), `groundAt`, ramps, static `colliders`, terrain meshes, trees/rocks/props, grass, water, bridge, lighthouse |
| `shaders.js` | The asleep/awake colour effect (`patchLit`, shared uniforms `U`), sky, cloud sea, grass and water shaders |
| `player.js` | Movement feel: constants at the top, jump, glide, dodge, platform riding, animation choice |
| `spells.js` | Ember, Gale, Terra, Tide and the six combos; `fireAt` and `waterAt` are the only places fire and water touch the world |
| `entities.js` | Wisps, motes, braziers, springs, seed pods, brambles, gloomlings, heartstone, keeper, and `populate()` (the level layout of both islands) |
| `fx.js` | Pooled additive particles, glow sprites |
| `audio.js` | Synthesised sound effects and generative music (no audio files) |
| `input.js` | Gamepad (standard mapping) plus keyboard/mouse, rumble |
| `ui.js` | DOM HUD, dialogue, banners, pause menu |

Things worth knowing before changing them:

- **Coordinates.** Each island has a centre and local coordinates (x east, z south). `P('main', lx, lz, up)` gives a world point on the ground. Level layout uses these everywhere.
- **Ground.** `groundAt(x, z, yRef)` returns the highest surface not far above `yRef`, so islets can float over other islands. Islands are treated as solid for a few units below their surface so nothing falls through at low frame rates.
- **Colour effect.** Any built-in material must go through `patchLit()` (or `patchTree()` for a model) or it will stay coloured while the world is grey. The player and glowing things are deliberately not patched. `U.uLit` holds 10 spheres of colour (`MAX_LIT`): slot 0 player, 1 to 4 the lamps of the place the player is in (braziers, springs or the arena's four, see `G.lamps()`), 5 lighthouse, 6 Emberfall's heart, 7 firewhirl, 8 Mistmere's heart, 9 Hushpeak's heart. `uGlobal` stays 0 until the ending, when it ramps to 1 and the whole world, far islands included, turns to colour.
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
- **Save.** `localStorage` key `wispwild-save-v1` holds `G.state`. Position is not saved; you restart at the last checkpoint (home, Emberfall or Mistmere). Grown seed pads are not saved either. New motes must be added after existing ones in `populate()`, because saves store collected motes by index.

## Not verified, and known rough edges

- **Never run on a real Xbox or any real GPU.** Performance, controller feel and audio start are untested on hardware. First thing to check on the console: does it hold a steady frame rate at Medium, and does the B button dodge or does Edge treat it as "back"? (LT also dodges for that reason.)
- **Sound may not start from a controller press** in some browsers, because they want a click or key press first. The code retries on every input event. If the Xbox stays silent, add a visible "press A" step that Edge counts as a click.
- **The boss is untuned.** 12 health, at most 4 damage per exposure, 7.5 seconds exposed, orbs every 2.8 to 1.3 seconds, a ground ring every 7 to 4 seconds. Nobody has fought it with a controller yet. A health bar shows at the top during the fight.
- **Enemy difficulty is untuned.** Twelve plain gloomlings on Emberfall; seven plain, two gloomshells and three gloomwings on Mistmere. Speeds, the gloomwing's dive and upgrade prices are first guesses.
- **The workshop's "not enough motes" message** appears as a HUD hint behind the dimmed menu, so it is easy to miss.
- **Performance with two islands is unmeasured.** Grass is one mesh per island and is hidden beyond about 120 units from the island's edge; trees, rocks and enemies on the far island are always drawn and updated.
- **Tide does no damage** (it soaks and slows). That is a design choice to revisit after playtesting.
- **Camera** pulls in for trees, rocks and buildings but not for terrain ridges (it only lifts above the ground).
- A half-black screen appeared once in a test screenshot when a decorative cloud overlapped the camera. Clouds were moved away from the islands and it has not recurred, but the exact cause was not pinned down.
- Grass does not receive shadows.
- The keeper has one model and no walking; dialogue is linear.

## What to build next (suggested order)

1. **Feel pass on real hardware**: tune `player.js` constants, camera speeds and gloomling numbers with the owner playing.
2. **More to do after the ending.** The story is complete, so new content is optional: a fourth island with a new wisp (ideas that add rules: Dusk, shadow that passes thin walls and hides you from gloomlings but dims your light; or Spark, lightning that chains between wet things), time trials up Hushpeak, or hidden heart blossoms on each island.
3. **Make frozen gloomlings useful**: pushable, standable ice blocks for puzzles.
4. **Home grows**: rescued villagers move to Lantern Rest and open a garden, a shop that spends motes, and wisp upgrades.
5. **More creature variety** and a guardian encounter per island that is solved with combos rather than damage.
6. **Custom art** for wisps and creatures (the owner has image and 3D generation connectors; generated 3D quality is untested).

## Conventions

- Plain ES modules, no framework, no build. Keep it deployable by copying the folder to any static host.
- UI text sizes are in `vh` and everything sits inside a 5% safe margin, because TVs crop edges.
- Assets must be CC0 or similarly open; keep each pack's licence file next to it.

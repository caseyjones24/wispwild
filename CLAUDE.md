# Wispwild: handoff notes

A browser 3D adventure for Xbox (Edge) and desktop. Read `README.md` first for what the game is and how to run it. This file is for whoever continues the work.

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

- `playtest.js` plays the whole slice through a scripted input hook and prints PASS/FAIL (22 checks, all passing at handoff). It needs Playwright with Chromium.
- `padtest.js` fakes a standard gamepad and checks the real input path.
- `shot.js` takes a screenshot. Headless Chromium uses software rendering (about 3 fps), which is fine for pictures and useless for judging performance.

URL parameters for testing: `fresh=1` ignore the save, `autostart=1` skip the title, `give=1` all wisps, `awake=1` island already woken and lighthouse lit, `tp=x,y,z`, `yaw=`, `pitch=`, `q=0|1|2` quality, `sim=1` freeze the real loop so only `window.__sim(frames, {axes, held, press})` advances the game, `nodyn=1` no automatic resolution drop. `window.__G` is the game object and `window.__cam` the camera.

## Code map (`src/`)

| File | What it holds |
| --- | --- |
| `main.js` | Boot, asset loading, renderer and bloom, camera, main loop, story beats (befriend, keeper dialogue, lighthouse, heart cutscene), interaction prompts, save/load, pause |
| `world.js` | Island definitions (`ISLANDS`), `groundAt`, ramps, static `colliders`, terrain meshes, trees/rocks/props, grass, water, bridge, lighthouse |
| `shaders.js` | The asleep/awake colour effect (`patchLit`, shared uniforms `U`), sky, cloud sea, grass and water shaders |
| `player.js` | Movement feel: constants at the top, jump, glide, dodge, platform riding, animation choice |
| `spells.js` | Ember, Gale, Terra and the three combos; `fireAt` is the single place fire touches the world |
| `entities.js` | Wisps, motes, braziers, brambles, gloomlings, heartstone, keeper, and `populate()` (the level layout) |
| `fx.js` | Pooled additive particles, glow sprites |
| `audio.js` | Synthesised sound effects and generative music (no audio files) |
| `input.js` | Gamepad (standard mapping) plus keyboard/mouse, rumble |
| `ui.js` | DOM HUD, dialogue, banners, pause menu |

Things worth knowing before changing them:

- **Coordinates.** Each island has a centre and local coordinates (x east, z south). `P('main', lx, lz, up)` gives a world point on the ground. Level layout uses these everywhere.
- **Ground.** `groundAt(x, z, yRef)` returns the highest surface not far above `yRef`, so islets can float over other islands. Islands are treated as solid for a few units below their surface so nothing falls through at low frame rates.
- **Colour effect.** Any built-in material must go through `patchLit()` (or `patchTree()` for a model) or it will stay coloured while the world is grey. The player and glowing things are deliberately not patched. `U.uLit` holds 8 spheres of colour: slot 0 player, 1 to 3 braziers, 4 lighthouse, 5 heart wave, 6 firewhirl, 7 free.
- **Lights.** three.js r170 uses physical light units, so intensities around 3 are normal here.
- **Layout randomness** uses seeded generators so the island is identical every run and at every quality level. Enemy wandering uses `Math.random`.
- **Save.** `localStorage` key `wispwild-save-v1` holds `G.state`. Position is not saved; you restart at the last checkpoint (home or Emberfall).

## Not verified, and known rough edges

- **Never run on a real Xbox or any real GPU.** Performance, controller feel and audio start are untested on hardware. First thing to check on the console: does it hold a steady frame rate at Medium, and does the B button dodge or does Edge treat it as "back"? (LT also dodges for that reason.)
- **Sound may not start from a controller press** in some browsers, because they want a click or key press first. The code retries on every input event. If the Xbox stays silent, add a visible "press A" step that Edge counts as a click.
- **Gloomling difficulty is untuned.** Twelve of them at 4.6 speed with a 3-heart player may be too much or too little.
- **Camera** pulls in for trees, rocks and buildings but not for terrain ridges (it only lifts above the ground).
- A half-black screen appeared once in a test screenshot when a decorative cloud overlapped the camera. Clouds were moved away from the islands and it has not recurred, but the exact cause was not pinned down.
- Grass does not receive shadows.
- The keeper has one model and no walking; dialogue is linear.

## What to build next (suggested order)

1. **Feel pass on real hardware**: tune `player.js` constants, camera speeds and gloomling numbers with the owner playing.
2. **Second island** (the far silhouettes already promise it): a new wisp, Tide (water), which adds rules: water puts out fire, grows plants into platforms, freezes with Gale into ice bridges, and makes mud with Terra.
3. **Lighthouse as travel**: once lit, its beam points to the next island and a skystone ferry takes you there.
4. **Home grows**: rescued villagers move to Lantern Rest and open a garden, a shop that spends motes, and wisp upgrades.
5. **More creature variety** and a guardian encounter per island that is solved with combos rather than damage.
6. **Custom art** for wisps and creatures (the owner has image and 3D generation connectors; generated 3D quality is untested).

## Conventions

- Plain ES modules, no framework, no build. Keep it deployable by copying the folder to any static host.
- UI text sizes are in `vh` and everything sits inside a 5% safe margin, because TVs crop edges.
- Assets must be CC0 or similarly open; keep each pack's licence file next to it.

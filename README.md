# Wispwild

A 3D adventure that runs in a web browser, built to be played with a controller on an Xbox (in the Edge browser) or on a computer.

The light has gone out of a world of floating islands, and the colour went with it. You befriend wisps (small spirits that are your companions, your spells and your way of moving), combine them in pairs, and wake each island back to life.

![The sleeping isle, with colour following the player](docs/screenshots/asleep.png)
![Emberfall awake](docs/screenshots/awake-hill.png)
![Mistmere awake, with its lake refilled](docs/screenshots/mistmere-awake.png)
![The Hush in its arena](docs/screenshots/hush.png)
![Dawn, seen from the top of Hushpeak](docs/screenshots/dawn.png)

## What is playable now

A complete game with a beginning, three islands and an ending, roughly an hour:

- **Lantern Rest**: the home islet, with Sable the keeper and a dark lighthouse.
- **Emberfall**: the first island. Light its three braziers, then wake its heartstone and watch colour flood back.
- **Mistmere**: the second island, reached by a flying ferry stone once Emberfall is awake and the lighthouse is lit. Its lake is dry. Wake its three springs and the lake refills.
- **Hushpeak**: the last island. Bounce up a spiral of floating tiers to the arena at the top and face the Hush, the thing that swallowed the light. It cannot be hurt until all four lamps around it are lit (two with fire, two with water); then it falls and you can strike. Beat it and dawn breaks over every island.
- **Four wisps**: Ember (fire), Gale (wind and gliding), Terra (stone), Tide (water).
- **Six combined spells**, one for every pair of wisps:

| Pair | Spell | What it does |
| --- | --- | --- |
| Ember + Gale | Firewhirl | A column of fire that burns, and lifts you if you step in |
| Gale + Terra | Skystone | A flying rock you ride and steer |
| Ember + Terra | Meteor | A rolling molten boulder |
| Ember + Tide | Geyser | A blast of steam that throws you high into the air |
| Gale + Tide | Frostpath | Ice forms under your feet for a few seconds, even over open sky |
| Terra + Tide | Bloom | A giant stalk with a spiral of leaves to climb |

- **Three kinds of gloomling**: the plain ones, armoured gloomshells that must be thrown into the air and flipped before spells hurt them, and flying gloomwings that swoop until a gust knocks them down. All of them fear light.
- **Elements combine on enemies too**: a soaked gloomling takes extra damage, and wind freezes it solid so that one more hit shatters it.
- **Home grows**: after Emberfall wakes, Pip the tinker opens a workshop at Lantern Rest where motes buy upgrades, including a double jump. After Mistmere wakes, a cottage and well appear.
- Faint shafts of light mark each island's goals from a distance. Also: bouncy leaf pads grown with water, a relightable lighthouse, a hidden sky islet, a windmill with a secret, saving.

## Controls

| Action | Xbox controller | Keyboard and mouse |
| --- | --- | --- |
| Move | Left stick | W A S D |
| Look | Right stick | Mouse (click the game first) |
| Jump, hold in the air to glide | A | Space |
| Dodge, or dash in the air | B or LT | Shift |
| Wisp spells | X and Y | J and K (or mouse buttons) |
| Combine both wisps | RT | L |
| Swap wisps | LB and RB | Q and E |
| Talk, befriend | X | F |
| Pause | Menu | Esc |

## Play it on a computer

It is a plain website with no build step. Serve the folder and open it:

```bash
python3 -m http.server 8123
```

Then open `http://localhost:8123`. Opening `index.html` directly from disk will not work, because browsers block the game's files from loading that way.

## Play it on an Xbox

The Xbox needs a web address to open.

1. Push this folder to a GitHub repository.
2. In the repository on GitHub, open Settings, then Pages. Under "Build and deployment", choose "Deploy from a branch", pick the `main` branch and the `/ (root)` folder, and save.
3. After a minute or two GitHub shows the address (it looks like `https://your-name.github.io/wispwild/`).
4. On the Xbox, open Microsoft Edge and go to that address.

Free GitHub accounts can only publish Pages from a public repository.

If the picture stutters, open the pause menu and set picture quality to Low. The game also lowers its internal resolution by itself when the frame rate drops.

## Credits

- Character models: KayKit Adventurers by Kay Lousberg, CC0. Licence in `assets/models/chars/`.
- Buildings, trees, rocks and props: KayKit Medieval Hexagon Pack by Kay Lousberg, CC0. Licence in `assets/models/world/`.
- 3D engine: three.js, MIT licence. Licence in `vendor/three/`.
- All sound is generated in code. There are no audio files.

For how the code is organised and what comes next, see `CLAUDE.md`.

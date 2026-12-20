# Wispwild

A 3D adventure that runs in a web browser, built to be played with a controller on an Xbox (in the Edge browser) or on a computer.

The light has gone out of a world of floating islands, and the colour went with it. You befriend wisps (small spirits that are your companions, your spells and your way of moving), combine them in pairs, and wake each island back to life.

![The sleeping isle, with colour following the player](docs/screenshots/asleep.png)
![Emberfall awake](docs/screenshots/awake-hill.png)

## What is playable now

One complete slice, about 10 to 20 minutes:

- **Lantern Rest**: the home islet, with Sable the keeper and a dark lighthouse.
- **Emberfall**: the first island. Light its three braziers, then wake its heartstone and watch colour flood back.
- **Three wisps**: Ember (fire), Gale (wind and gliding), Terra (stone).
- **Three combined spells**: Firewhirl, Skystone, Meteor.
- Enemies that fear light, a relightable lighthouse, a hidden sky islet, a windmill with a secret, saving.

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

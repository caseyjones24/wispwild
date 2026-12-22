# Wispwild, native (Godot 4.5)

The native rebuild of Wispwild, starting with the vertical slice: Emberfall only. The design is in
`../docs/real/DESIGN-BIBLE.md`; the browser game in the rest of this repository is the reference.

This folder is temporary. It will move to its own repository once that exists.

## Run it

Install Godot 4.5.1 (the standard build, not .NET). Then either open `project.godot` in the editor and press F5, or:

```bash
godot --path native
```

Controller: left stick move, right stick look, A jump (hold to glide), B or LT dodge (in the air with no stick: ground pound),
click the left stick to sprint. Y in the air is a gust-hop until the wisps are in. Keyboard: WASD, arrows, Space, Shift, Ctrl, K.

## Tests

```bash
godot --headless --path native -- --test=moves
```

Checks jump height, short hop, run speed, dodge, long jump, glide, ground pound, wall kick and gust-hop against the numbers in the design bible.

## Screenshots without a screen

```bash
xvfb-run -a godot --rendering-driver opengl3 --path native -- --shot=out.png --yaw=0.3 --pitch=0.35 --frames=40
```

`--at=x,y,z` starts the hero somewhere else.

## Where things are

| File | What |
| --- | --- |
| `scripts/boot.gd` | Input map (controller first) |
| `scripts/pad.gd` | One frame of input, so tests can drive the hero |
| `scripts/player.gd` | The hero's movement: every constant from the browser `src/player.js` |
| `scripts/camera_rig.gd` | The orbit camera: rises over obstacles, never closer than 5 m |
| `scripts/emberfall.gd` | Emberfall's ground, from the browser game's height function |
| `scripts/main.gd` | Builds the greybox level and runs the loop |
| `tests/moves.gd` | Movement checks |

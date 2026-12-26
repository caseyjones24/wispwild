# The whole game in Unity: the plan

The first Unity version holds the home islet and Emberfall, written by hand. The browser game holds everything: 27 worlds, 26 dungeons, the guardians, the folk and the six story chapters, about 2.1 million characters of code in `src/`. This is how the rest comes over.

## The choice

The game logic is **translated by a tool**, not rewritten by hand. `src/` stays the one place the game is written; run the tool again after a change there and Unity has it too. What touches the machine (drawing, sound, the controller, menus) stays hand-written C#.

Status: **built and toured on Windows with no faults, packaged for the Xbox, not yet run there** (`HANDOFF.md` has the figures).

- All 40 places of the live game at 0ccdcf1, 380 steps each: the same as the browser version, position by position.
- 40 random play sessions of about 1600 steps, one per world, comparing the player, the foes, the save and every word on the screen: the same. The page, laid out again from nothing after every look, comes out in the same places (but for a health bar caught while it slides, which laying out again skips).
- 12 sessions of 4000 steps in the build as it ships: no faults.
- These comparisons use `--exact`. The real build differs on purpose in a few places (all marked `loose` in `tools/translate/faster.json`): enemies roughly a hundred paces away or more think every eighth step; behind the title the hero is turned to a side that is open, the Hush stays asleep and no name card shows; the save line names every place; and the menus say "starts again" where the browser says "reloads".

## Speed, measured in the container

One step of the game logic (`__sim`, 240 steps, a loaded 4-core machine):

| Where | Browser's compiler on | Compiler off |
| --- | --- | --- |
| Emberfall | 3.1 ms | 17.0 ms |
| Glissmere | 3.2 ms | 16.0 ms |
| Clockroot | 4.6 ms | 28.5 ms |

The translated game, in the same container on Low, Emberfall: **2.4 ms a step and 47 KB of throwaway memory** (4.7 ms and 718 KB before the work on speed). Opening the map: 0.12 s. The Xbox One S is several times slower than this machine and has 33 ms for a whole frame at 30 a second. Nothing has been measured on one.

Lines of `src/` that are slow when translated are swapped for quicker ones that do the same (`tools/translate/faster.json`); the tool stops if such a line has changed. An entry with `like` and `times` swaps the same line wherever it stands (the seeded dice, 29 times).

Loading: growing the grass, the noise under the hills, the dice, joining creatures together, asking how a prop was moved and copying clothes are written by hand in `Js/Quick.cs`, with exactly the same results (all 38 worlds compared as numbers, byte for byte). A start in the container went from 11 to 13 s to about 6.5 s. Holding the memory clean-ups back while a world is built was tried on the PC and was no faster.

## The parts

| Part | How | Where |
| --- | --- | --- |
| Rules, worlds, dungeons, guardians, folk, quests, story, spells, player | Translated; the game builds its own scenery, as in the browser | `Js/Gen/` |
| The language itself: values, lists, text, dice | By hand | `Js/Core.cs`, `Js/Lib.cs` |
| `three`: vectors, colours, object trees, shapes, model files | By hand | `Js/Three*.cs` |
| Menus, hearts, hints: `index.html` and `style.css`, laid out as a browser does | By hand | `Js/Html.cs`, `Css.cs`, `Layout.cs`, `Page.cs`, `PageView.cs`, `Resources/page.bytes` |
| The map and other painted pictures | By hand | `Js/Canvas.cs` |
| Surfaces (every look the browser version has) | By hand | `Looks.cs`, `Resources/Shaders/W*.shader`, `LOOKS.md` |
| Showing it: Unity twins of the game's scene, the final picture, the two threads | By hand | `Show.cs`, `Stage.cs`, `StageParts.cs`, `Paint.cs`, `Picture.cs` |
| Sound | By hand | `Js/Synth.cs`, `Speaker.cs` |

## The translator (`tools/translate/`)

- Reads the modules with acorn and writes `Assets/Scripts/Js/Gen/<module>.cs`. Generated files are committed, because the PC only fetches `unity/`. Never edit them by hand.
- A value is a small struct (`Val`): a number, or a reference to a string, object, list or function. Where the type is plain from the code (arithmetic, `Math`, comparisons, `new THREE.Vector3`) it writes real C# numbers and types instead.
- Every JavaScript object, class instances included, is one kind of C# object with numbered fields and a remembered place for each field at each spot in the code (`Obj`, `Shape`, `Site` in `Js/Core.cs`). Whole functions whose numbers are known to be numbers get real C# numbers. The busiest parts are written by hand.
- A hand-written function replaces a translated one when it is listed in `native.json`. A missing one is written as a stub that reports itself once, so everything compiles from the first day.
- Unity uses C# 9, and the Xbox build has no run-time code generation: no `dynamic`, no `Reflection.Emit`.

## Checking

1. **Compile** in the container with dotnet, without Unity.
2. **Same as the browser:** both games get the same input and the same random numbers, and their state (player, foes, lamps, save) is compared every step. The browser game is the referee.
3. **The browser playtest's own checks** run against the translated game.
4. **On the PC:** a Windows build and its self-test, pictures looked at.
5. **On the Xbox:** only the owner can do this. Until then nothing is known to run there.

## Rules that still hold

Nothing goes to `main`. No pull request unless the owner asks. The other Unity project on the PC is not touched. Read `STORY.md` and `DESIGN-NEVER.md` before changing words, looks or levels. Shaders stay at Direct3D feature level 10. Say plainly what was run and what was not.

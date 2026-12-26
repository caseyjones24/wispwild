# The whole game in Unity: the plan

The Unity version holds the home islet and Emberfall, written by hand. The browser game holds everything: 27 worlds, 26 dungeons, the guardians, the folk and the six story chapters, about 2.1 million characters of code in `src/`. This is how the rest comes over.

## The choice

The game logic is **translated by a tool**, not rewritten by hand. `src/` stays the one place the game is written; run the tool again after a change there and Unity has it too. What touches the machine (drawing, sound, the controller, menus) stays hand-written C#.

Status: **not proven yet.** The first goal is one world running the same as the browser version, fast enough. If it is too slow, or cannot be made to match, stop and say so before building more on it.

## Speed, measured in the container

One step of the game logic (`__sim`, 240 steps, a loaded 4-core machine):

| Where | Browser's compiler on | Compiler off |
| --- | --- | --- |
| Emberfall | 3.1 ms | 17.0 ms |
| Glissmere | 3.2 ms | 16.0 ms |
| Clockroot | 4.6 ms | 28.5 ms |

Translated code should land between the two columns. The Xbox One S is several times slower than this machine and has 33 ms for a whole frame at 30 a second, so a plain translation is probably too slow. A profile of Emberfall shows where the time goes: the camera's search through every collider (0.6 ms), `inLight` and `lightPushAt` (0.4 ms), `groundAt` (0.2 ms). Those get hand-written versions first, then whatever the next profile shows.

## The parts

| Part | How |
| --- | --- |
| Rules, worlds, dungeons, guardians, folk, quests, story, spells, player | Translated |
| `three` (vectors, colours, object trees), `fx`, `audio`, `input`, `ui`, `shaders`, `cast`, `post` | Hand-written C# with the same names, so translated code can call them |
| Scenery: ground, trees, grass, cliffs, undergrowth, horizon | Exported per world from the running browser game, one file a world, only the current world loaded |
| Shapes made by a world's own code (blocks, gears, lamps) | The code runs in Unity and asks for its shape by type, size, colour and level; the exporter has saved the finished, softened shape under that key. Shapes made in play are built live |
| Creatures (`beasts.js`) | Exported as named models with their moving parts |

## The translator (`tools/translate/`)

- Reads the modules with acorn and writes `Assets/Scripts/Gen/<module>.cs`. Generated files are committed, because the PC only fetches `unity/`. Never edit them by hand.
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

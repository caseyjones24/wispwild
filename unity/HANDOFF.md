# Handoff: finish the Unity version and get it onto the Xbox

For a Claude session on a PC that has Unity and can reach the owner's Xbox.

## What the owner wants

Wispwild is a browser game (three.js). The owner asked for it in Unity so it runs natively on their **Xbox One S in Developer Mode**. The first slice is the home islet and Emberfall only: the hero, his moves, the magic, that island. The owner plays it beside the browser version. If it is clearly better, the best worlds come next; do not start on them before that.

The owner is not a game designer. They want Claude to make the calls, explain them briefly in plain words, and not stop for small questions. It has to look good and be readable on a TV with a controller.

## Where it stands

- All the code for the slice is written. Work goes on in `unity/` on branch `claude/wispwild-unity-xbox`.
- **Windows, run on the owner's PC** (commit 0cb71c7, engine code trimmed as on the Xbox): the self-test passed 15 of 15. Starting again from its save (`-continue`) passed 38 of 38: the save, every button on a pretend controller that goes through `Pad.cs` like a real one, and that sound reaches the loudspeakers without crackling. No errors in either. 28 to 42 ms a frame at 720 lines on that PC's Intel UHD, nearly all of it the graphics chip; the same build varied between 30 and 38 there from one run to the next, so small differences mean nothing.
- **Xbox: packaged at commit 0cb71c7 (version 1.359.257.0), in `Wispwild\Install on Xbox` on the PC as `1 Wispwild NEWEST.msix`. Not known to have been installed or run.** The Device Portal asks for a login, so the owner installs it by hand. Nobody has played it with a real controller, on anything.
- **For the console:** starts at 900 lines, drops to 648 when frames run late, and settles on an even 30 if 60 cannot be held (`Sharpen` in `Render.cs`). `Report.cs` keeps the speed, the memory and any faults in `report.txt` beside the save (Device Portal, File explorer, LocalState); hold LB + RB + View for a second to see the last line on the television. `Build.cs` gives every Xbox build a higher version and the name "Wispwild (Unity)", because the browser version's app is called Wispwild too.
- **Building there:** run Unity and MSBuild as plain commands in the foreground, in a clone of the branch at `Wispwild\next` (not through `build.ps1` in a hidden window: the session is then not allowed to read how it is going). A command may take ten minutes at most, and an Xbox compile that is cut off starts again from nothing, which is why `Build.Xbox` strips unused engine code (Medium) and shares generics (OptimizeSize), and why the packages so far are `Release`, not `Master`. If something is missing on the Xbox only, suspect the stripping first. A from-scratch compile takes about nine minutes, a small change two.

## The whole game (this is where the work is now)

**Newest, Dec 26 evening. The owner wants the Unity version as the real game: no more browser releases. One chat now does everything (the browser-game chat, session_015qttTX39Wgkx9SF2bquGvJ); it can send packages to the Xbox from GaragePC without a login (`curl` to the Device Portal, as in `INSTALL.md`), but not read the app list or files there.** New places are still written in `src/` on `claude/emberfall-fights` and translated.
- 1.360.39.0 (82b858c) is on the owner's Xbox, the Xbox said the install succeeded. It adds the Long Downs, Hollin End and Morrow Fair (not on `main`). The tour of every place passed on Windows at 8473a65 (0 failed, no unknown looks), and a short one at 82b858c. The three places have not been compared with the browser step by step (`--exact`), and nobody has yet reported how it runs on the console.
- Fixed: `replaceChildren` in `Page.cs` kept only its first argument, so people speaking in passing showed a name and no words.

The owner then asked for the entire game in Unity. Its rules are translated from `src/` by a tool (`PLAN.md`); everything above is the small first version and still builds by itself.

- **Written, and checked without Unity:** the translated game plays the same as the browser version (figures in `PLAN.md`), with its menus, map, sound, surfaces and 3D library in C#. It compiles against an old copy of Unity's own libraries.
- **It follows the live game at 0ccdcf1** (40 worlds: Highwick, the Lantern Sea and the rebuilt home isles included). Compare with `origin/main` before every build: merge, translate again, look for "unknown look" lines.
- **Windows, run on the owner's PC, at cf5eb20:** the full tour (every world, a spell, the pause menu, the map, the title, a second start) passed with no faults in 3.1 minutes. 18 to 31 ms a picture on that PC's Intel UHD, where the game lowers itself to 396 lines (36 ms at 720 lines at home); 18 to 20 s to a start; 270 to 466 MB kept by the game. A second tour of the new places up close (Duskmoor's dome and lights, Mistmere's flumes, the sea asleep, awake and with a swell, Highwick) passed too, and its pictures were laid beside the live game's: the same but for what moves by chance. Sailing the boat has been compared as numbers only for a few steps, and not seen on screen.
- **Every drawn thing of the 38 worlds before that** (place, shape, colour, surface) was compared with the browser as numbers: the same, apart from what the game leaves to chance. Not done again for the new version.
- **Xbox: packaged at cf5eb20 (version 1.359.1422.0), in `Wispwild\Install on Xbox` on the PC as `1 Wispwild FULL GAME - NEWEST.msix`; `1 Wispwild FULL GAME.msix` beside it is older (8bf4c9b, 1.359.1029.0, the OLD game). No Unity package is known to have been installed or run: what the other chat sent to the Xbox on Dec 26 was the small app that opens the website. How to install: `INSTALL.md`.** It has the same identity as the small version and replaces it. The first compile took 15 minutes, this one 7; after a small change 3.
- **Seen once, not explained:** at the end of one tour on Windows (of at least eight that day) the program had finished everything but did not go away, and was stopped by hand. The PC was very busy then; it has not happened again.
- **Known in the browser, put right here:** the title screen of a save made inside Windward Spire looks down on a floor, because the tower has floors overhead.
- **Build:** `Build.WindowsGame` (`-buildTarget Win64`), output `unity/Build/WholeGame/Windows/Wispwild.exe`; `Build.XboxGame` (`-buildTarget WindowsStoreApps`), output `unity/Build/WholeGame/Xbox/Wispwild.sln`. Both need the repository's `assets/` folder beside `unity/`.
- **Self-test:** `Wispwild.exe -tour <folder>` visits every world, casts, pauses and opens the map, saves pictures and writes the times to `tour.txt`. The list of steps is `Assets/Resources/tour.json`.
- **Look at first on the Xbox:** does it start at all; how long a step takes and how long loading takes (`report.txt`, or LB + RB + View; the second line of `report.txt` says where the time of a start went). Speed there is the biggest unknown.
- After a change in `src/`: `node unity/tools/translate/translate.cjs unity/Assets/Scripts/Js/Gen`. After a change in `index.html` or `style.css`: `node unity/tools/page.cjs`.

Read next: "The Unity version (`unity/`)" in `CLAUDE.md` (file map, coordinates, colours, differences from the browser version), then `DESIGN-NEVER.md`. The browser code in `src/` is the reference for how everything should look and feel.

## Do this

1. **Get the branch**, and start your own from it (the repository is public). The other session has stopped working on `unity/`.
2. **Build for Windows first.** Faults are much quicker to find there. Unity 6000.3.31f1, method `Build.Windows` in `Assets/Editor/Build.cs`, output `Build/Windows/Wispwild.exe`:
   `Unity.exe -batchmode -quit -projectPath <repo>\unity -buildTarget Win64 -executeMethod Build.Windows -logFile build.log`
   There are no `.meta` files, no scene and no project settings beyond the version in the repository; Unity and `Build.cs` make them. To play in the editor, open any empty scene and press Play: `Boot.cs` starts the game.
   `tools/build.ps1 -Sha <full commit id> -What Windows|Xbox` does the same from a pushed commit, in `%USERPROFILE%\Wispwild` (make that folder first). It copies over the project there, so edit in the repository, not in that copy.
3. **Run the self-test:** `Wispwild.exe -tour <folder>`. It plays the slice by itself, saves numbered pictures, and writes PASS, FAIL, errors and frame times to `tour.txt`, with `END` as the last line. It keeps a save of its own, not the player's. Then `Wispwild.exe -tour <same folder> -continue` starts again from that save, presses every button, listens to the sound and writes `continue.txt`. Look at every picture, not only the PASS lines.
4. **Fix and repeat** until the tour passes and the pictures look right beside the browser version (https://caseyjones24.github.io/wispwild/).
5. **Play it with a controller**: a new journey from start to Emberfall's heart waking, then quit and continue from the save.
6. **Build for Xbox:** `Build.Xbox` with `-buildTarget WindowsStoreApps`, then MSBuild on `Build/Xbox/Wispwild.sln`, Master, x64. The exact line is in `tools/build.ps1`. `Build.cs` adds `expandedResources` to the manifest after the build, which gives a game 5 GB and the whole GPU; check that it is there. Needs Visual Studio with the UWP and C++ parts.
7. **Install** through the Xbox Device Portal (`https://<Xbox address>:11443`): the package plus the x64 dependencies beside it. If the app is listed as an app, set its type to Game in Dev Home.
8. **On the console, check:** it starts, the controller works, sound plays, text is inside the TV's edges, saving survives a restart, and the frame rate holds while running through the trees and casting.

## Look at these first when something is wrong

- Shadows: which way they fall, their bias, and trees (drawn as instances) in the shadow pass. `Render.cs`.
- The picture upside down, or bloom too strong. `Render.cs`.
- Pink or missing surfaces: a shader did not compile, or a keyword variant was stripped from the build. Shaders load from `Resources/Shaders`; keywords are the `K_...` ones in `Models.cs`.
- Things mirrored or facing backwards. Game code uses the browser's coordinates (z south); `Space3.U` turns them into Unity's.
- Colours too dark or washed out. Colours are linear and set with `SetVector`, never `SetColor`.
- The hero's body in pieces: bone order or bind poses. `Data.cs` (`ReadGeo`), `Models.cs`.
- Text and button chips laid out wrongly. `Ui.cs`.
- Controller not seen: Input System package and `activeInputHandler`. `Pad.cs`.
- Something missing on the Xbox only: IL2CPP stripped it. The save uses `JsonUtility` on `Save` in `Game.cs`.

## Rules

- Shaders stay at Direct3D feature level 10 (`#pragma target 4.0`, no compute).
- `Assets/Resources/world.bytes` is made by `tools/export.cjs` from the browser game. Do not edit it by hand.
- Do not push to `main`: that is the live browser game. The owner says yes to each version that goes live.
- No pull request unless the owner asks. Leave branch `claude/wispwild-real` alone.
- The owner has another Unity game on the same PC. Do not touch that project.
- Characters keep relaxed eyes, never a stare.
- Tell the owner plainly what was run and seen, and what was not.

## The speed update

- `Quick.cs` and `faster.json` hold the faster versions of the busiest rules. The ground of every island is worked out ahead (`unity/tools/ground`, writes `Assets/Resources/ground.bytes`); `translate.cjs` says when `src/world.js` has changed and it must be run again.
- `Pace.cs` keeps an even 30 pictures a second when 60 cannot be held, and lowers the sharpness only when the graphics chip is the slow part.
- `Show.Tidy`: memory is tidied after loading, not during it (unless more than 1.1 GB is in use).
- The start screen shows the version, the same number as the Xbox package (`Build.Stamp`).
- Pack the Xbox version with configuration `Master`, not `Release`: Release has the development console and is slower.
- The crash on entering Highwick: a person's shape is dropped from memory once drawn, and the game then measured it. `cast.js` gives each person a known box, and `SkinnedMesh.computeBoundingBox` falls back to the shape's own.

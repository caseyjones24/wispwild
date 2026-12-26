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

The owner then asked for the entire game in Unity. Its rules are translated from `src/` by a tool (`PLAN.md`); everything above is the small first version and still builds by itself.

- **Written, and checked without Unity:** the translated game plays the same as the browser version (figures in `PLAN.md`), with its menus, map, sound, surfaces and 3D library in C#. It compiles against an old copy of Unity's own libraries.
- **Windows, run on the owner's PC:** at commit 865673e the full tour of every world, with a spell, the pause menu, the map and the title, passed with no faults; its pictures were compared with the browser's and matched but for Dunereach's sand, put right since. At a954446 a short tour (home, Dunereach, Bubblemere, Cinderglass, Emberfall, title) passed with no faults; the full tour of every world too, 153 s in all. About 20 to 30 ms a picture at 720 lines, Medium, on that PC's Intel UHD; 13 to 16 s to start and up to 2 s to enter a world, about twice that when the PC is busy with other things. Tumbledown took 50 ms, because every boulder asked every wall of all the worlds, more often the slower the machine; at fe696ad it takes 25 (`Quick.around`). (The 60 to 75 s written here before was two starts in one: the test started the game twice.)
- **Every drawn thing of all 38 worlds** (place, shape, colour, surface) was compared with the browser as numbers: the same, apart from what the game leaves to chance.
- **Xbox: packaged at fe696ad (version 1.359.1237.0), in `Wispwild\Install on Xbox` on the PC as `1 Wispwild FULL GAME - NEWEST.msix`; the one before it (8bf4c9b, 1.359.1029.0) lies beside it. Neither is known to have been installed or run.** It has the same identity as the small version and replaces it. The first compile took 15 minutes; a compile started with `Start-Process` goes on after the ten minutes a command may take, so wait for its id in a second command. After a small change it takes 3 to 7 minutes.
- **Seen once, not explained:** at the end of one tour on Windows (of at least eight that day) the program had finished everything but did not go away, and was stopped by hand. The PC was very busy then; it has not happened again.
- **Known, and the same in the browser:** the title screen of a save made inside Windward Spire looks down on a floor, because the tower has floors overhead.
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

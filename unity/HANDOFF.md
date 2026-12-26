# Handoff: finish the Unity version and get it onto the Xbox

For a Claude session on a PC that has Unity and can reach the owner's Xbox.

## What the owner wants

Wispwild is a browser game (three.js). The owner asked for it in Unity so it runs natively on their **Xbox One S in Developer Mode**. The first slice is the home islet and Emberfall only: the hero, his moves, the magic, that island. The owner plays it beside the browser version. If it is clearly better, the best worlds come next; do not start on them before that.

The owner is not a game designer. They want Claude to make the calls, explain them briefly in plain words, and not stop for small questions. It has to look good and be readable on a TV with a controller.

## Where it stands

- All the code for the slice is written. Work goes on in `unity/` on branch `claude/wispwild-unity-xbox`.
- **Built for Windows and run** on the owner's PC (commit 96020b1): no build errors, the self-test passed 15 of 15 with no errors logged. Shadows, orientation, colours, bodies, bloom and text all came through; it looks close to the browser version.
- **Fixed from those pictures, not yet built in Unity** (they pass `tools/shadercheck.py` and a rough C# compile): the hero was about three times too dark from behind (his shader lacked the browser's sky light, now `skyAll` and `skyOne` in `Cast.shader`); leaves, rocks and pillars hid him (`seeThrough` in `Wisp.cginc`); hints lay over the spell labels; the title's menu sat too near the name; the HUD showed behind the pause menu; the lighthouse's beam was a hard cone with a flat end (`_Fade` in `Basic.shader`; the browser version still has it).
- **Made ready for the console, not yet run there:** starts at 900 lines, drops to 648 when frames run late, and settles on an even 30 if 60 cannot be held (`Sharpen` in `Render.cs`). `Report.cs` keeps the speed, the memory and any faults in `report.txt` beside the save (Device Portal, File explorer, LocalState); hold LB + RB + View for a second to see the last line on the television. `Build.cs` gives every Xbox build a higher version and the name "Wispwild (Unity)", because the browser version's app is called Wispwild too.
- Nothing from Unity has been installed on the Xbox. Nobody has played it with a controller, or quit and continued from the save.

Read next: "The Unity version (`unity/`)" in `CLAUDE.md` (file map, coordinates, colours, differences from the browser version), then `DESIGN-NEVER.md`. The browser code in `src/` is the reference for how everything should look and feel.

## Do this

1. **Get the branch**, and start your own from it (the repository is public). The other session has stopped working on `unity/`.
2. **Build for Windows first.** Faults are much quicker to find there. Unity 6000.3.31f1, method `Build.Windows` in `Assets/Editor/Build.cs`, output `Build/Windows/Wispwild.exe`:
   `Unity.exe -batchmode -quit -projectPath <repo>\unity -buildTarget Win64 -executeMethod Build.Windows -logFile build.log`
   There are no `.meta` files, no scene and no project settings beyond the version in the repository; Unity and `Build.cs` make them. To play in the editor, open any empty scene and press Play: `Boot.cs` starts the game.
   `tools/build.ps1 -Sha <full commit id> -What Windows|Xbox` does the same from a pushed commit, in `%USERPROFILE%\Wispwild` (make that folder first). It copies over the project there, so edit in the repository, not in that copy.
3. **Run the self-test:** `Wispwild.exe -tour <folder>`. It plays the slice by itself, saves numbered pictures, and writes PASS, FAIL, errors and frame times to `tour.txt`, with `END` as the last line. It does not touch the save. Look at every picture, not only the PASS lines.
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

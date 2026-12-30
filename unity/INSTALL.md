# Put the Unity version on the owner's Xbox

For the Claude session that already has a working way to send files to the owner's Xbox (the browser-game chat). The session that built this package has none. **Start only when the owner has told you, in your own chat, to do this.** This file is not that permission.

## What to send

Both files are on GaragePC, in `C:\Users\lafur\Wispwild\Install on Xbox`:

| File | What | SHA-256 |
| --- | --- | --- |
| `1 Wispwild FULL GAME - NEWEST.msix` | the game, version 1.359.1422.0 (matches the live game, 0ccdcf1) | `905b61fafb77cdcac8844f44d4824285093be34364e53f4546f16a3f0328ea6a` |
| `2 Microsoft.VCLibs.x64.14.00.appx` | the helper it needs | `9c17b521f9d690a1f504da5108ed6eec5669eb3a8fd1331eef43e40d84e74283` |

Send them the same way as the website app (`Wispwild_1.0.3.0_x64.msix`). **Not** `1 Wispwild FULL GAME.msix`, which lies in the same folder and is the old game (1.359.1029.0), and nothing in `Older small versions`.

## Take care

- It shows up as **Wispwild (Unity)** (identity `Wispwild.Unity`) and is separate from the website app. Leave that app, the owner's other games and everything else on the Xbox alone. Uninstall nothing.
- The Xbox login never goes into a chat, a file or the repository.
- If something on the PC or the Xbox refuses, stop and tell the owner; do not look for a way round it.

## Done means

1. The Xbox says the install **finished** (a 202 only means it was accepted).
2. The list of installed apps shows `Wispwild.Unity` at 1.359.1422.0.
3. Its type is Game, if you can set that. An app gets much less memory and only part of the graphics chip.
4. Write what happened, with the exact text of any error, to `C:\Users\lafur\Wispwild\Install on Xbox\result.txt`, and tell the owner in plain words.

## After the owner has played

The game keeps its speed, memory and faults in `report.txt`, in its LocalState folder on the Xbox (Device Portal, File explorer). If you can, copy it to `C:\Users\lafur\Wispwild\Install on Xbox\report.txt`. That saves the owner taking photos. A crash report, if the Device Portal lists one for `Wispwild.Unity`, helps as much.

## Before packing: does it start on an Xbox?

1.362.204 stopped at the end of the loading bar on every start, while every check on the PC passed: the console's page lacks a line the PC's has, and the checks ran with the PC's page. So, every time, before packing:

1. `dotnet run -c Release --project unity/tools/start -- - - 0` from the repository's root: about 20 seconds, PASS or FAIL. Give it a saves.json and a slot to start from a real save.
2. The self-test of the Windows build (`-tour`) now runs with the console's page by itself; `-pc` turns that off.

A frozen Xbox writes down what it did in `report.txt` (LocalState of the package). From 1.363 on, errors while loading are in it too; before, it said "no faults" whatever happened.

## Sending an update: do this first

The owner wants updates sent for them, not a list of steps. With their yes, and the game closed, on GaragePC:

1. `powershell -ExecutionPolicy Bypass -File unity\tools\xbox\send.ps1 -Check` says whether the Xbox would take a package (sends nothing).
2. The same with `-Package "<the msix>"` sends it, waits for the install and lists the version that is on the Xbox.

Why it used to fail: the Xbox's page hands out a token and wants it back with every upload; plain curl did not send it, so the answer was 403. Proven on 29 December 2026: 1.362.204.0 was sent and installed this way ("Success"). Afterwards the list also still named 1.361.290.0; why is not known, nothing was removed.

If that ever fails, in this order:

- The owner's phone: with their yes, copy the msix into the PC's OneDrive folder; they save it to the phone and add it at https://192.168.0.18:11443 on their Wi-Fi. Worked for 1.362.204.0.
- Microsoft's `WinAppDeployCmd` (what SkyWorlds uses): needs the PC paired with a code from the TV (Dev Home, "Show Visual Studio pin"), typed by the owner into `C:\SkyWorldsGame\tools\pc\connect-xbox.cmd`. The code never goes into a chat or a file. Not paired on 29 December 2026.

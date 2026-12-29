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

## Sending an update: do this first

The owner wants updates sent for them, not a list of steps. Use Microsoft's own tool on the PC (the web page's upload refuses a script with a 403):

1. Look whether the PC is paired: `"C:\Program Files (x86)\Windows Kits\10\bin\10.0.26100.0\x64\WinAppDeployCmd.exe" list -ip 192.168.0.18 -connecttimeout 20`. A list of packages means yes.
2. Paired: the same tool with `update -file "<the msix>" -ip 192.168.0.18` (`install` if the game is not there yet). Ask first that the game is closed. Then `list` again and check the version. Not yet tried for Wispwild.
3. "Access denied" means the PC needs pairing once: the owner opens Dev Home, "Show Visual Studio pin", and types the code into `C:\SkyWorldsGame\tools\pc\connect-xbox.cmd` on the PC. The code never goes into a chat or a file. Ask for this while the update is still being packed, not at the end, and only when the owner is at the PC.
4. Owner away from the PC but at home: with their yes, copy the msix into the PC's OneDrive folder. They save it to the phone and add it at https://192.168.0.18:11443 in the phone's browser. This worked for 1.362.204.0.

On 29 December 2026 the PC was not paired (access denied).

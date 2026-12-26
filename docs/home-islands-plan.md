# The home islands: the plan

**Status: all five islands are built, but not as written below. Each one is now built round one thing that is fun to do over and over: riding hot air (Emberfall), surfing water uphill (Mistmere), flying from bell to bell (Galecrest), gathering lights until the dark runs from you (Duskmoor), and a fight that asks for all of it (Hushpeak). CLAUDE.md has the details. The people's side of each island below (Bram, Wren, Nell, Moss letting go of something) is not built.**

## The one idea

The story says: *light you keep goes dark, light you give away comes back.*

So every island works the same way underneath. **Someone there has been holding on to something because they are afraid. You help them, and they let it go. That is what wakes the island.** Nobody ever says this out loud. You just see it happen five times, in five different ways.

What you *do* is different on every island:

| Island | New | You... | Who lets go of what |
| --- | --- | --- | --- |
| Lantern Rest (home) | Fire | wake up | The little flame trusts you |
| Emberfall | Wind | **run** a fire across the island | Bram, the last flame |
| Mistmere | Water | **race** a river downhill | Wren, the last water |
| Galecrest | Stone | **climb**, then fly | Nell, the great chime |
| Duskmoor | The dark | **gather** lost people | Moss, the only lantern |
| Hushpeak | The Hush | **fight** | The Hush, everything it took |

## Island by island

### Home: Lantern Rest
You wake up and Sable says two or three lines, not five. The rest of what Sable says now comes later, a bit at a time. You meet Ember, try out fire, and cross the bridge.
**Story moment:** the little flame lets nobody near it, and then it comes to you.

### 1. Emberfall: run the fire home
Bram the gardener has the island's last flame, and has hidden behind a wall of thorns with it. It's nearly out. You find the wind wisp, get through the thorns, and Bram has to choose: keep it, or hand it over.

Then you **run the fire across the island**. You light dry leaves and hay, and the wind carries the fire from one to the next, all the way to the heartstone. The gloomlings come to stamp it out, so this is where the new fight matters.
**Story moment:** Bram gives up the last flame, and the whole island lights up.

### 2. Mistmere: let the river go
Wren the trader has the last of the water shut in behind a gate at the top of the island. You meet the water wisp, Wren opens the gate, and **the river comes down with you running ahead of it**. You clear its way: burn the thorns, blow the wreck aside. The dry lake fills up around you.
**Story moment:** at the bottom of the dry lake, before it fills, there's a mark in the mud the size of a house. It's a handprint. Nobody explains it.

### 3. Galecrest: ring the great chime
Nell, who is new, tied down every chime on the island so the dark wouldn't hear them. The great chime is at the very top. You meet the stone wisp, and **climb**: raise stone to stand on and to hide behind when the wind gusts, and ride the rising air.
**Story moment:** Nell cuts the rope and it rings. Everyone hears it, and so does the Hush. You see it for the first time as it comes over the edge of the sky. You jump, and Loft the skyray catches you.

### 4. Duskmoor: bring them in
There's no new wisp here. The danger is the dark itself. Moss has the only lantern and is afraid to share it in case it runs out. People are lost out on the moor. Each one you find lights a lamp from yours and walks behind you, so **the more people you help, the bigger your light gets**. They can't be hurt, and they never get in your way.
**Story moment:** Moss has written everything down, including this: the dark didn't eat the light. It *carried* it, up to Hushpeak.

### 5. Hushpeak: the Hush
The climb and the fight stay. One thing is new: near the end the Hush puts out every light you have. Then, far away, the islands you woke light up one at a time, and Bram, Wren, Nell, Moss and Sable send you theirs.
**Story moment:** it says what it says now: "I was only told to keep it safe."

## What stays the same
- The land, the art, the music, the people, and the whole story after Hushpeak.
- The secrets and side challenges. A few on Emberfall that need stone will be there for when you come back.
- Your saved games. Islands you've woken stay awake, and you keep every wisp you have.

## The order
1. **Emberfall and home**, on the test copy, with the new fight and no hood.
2. **You play it.** I fix it until you like it.
3. Then Mistmere, Galecrest, Duskmoor and Hushpeak, one at a time, the same way.
4. The live game changes only when you say so.

## How we'll know Emberfall works
- You can say what Bram was afraid of, without anyone explaining it.
- Running the fire is fun enough that you'd do it again.
- You never wonder what you're supposed to do next.

## What could go wrong
- **Running the fire could be annoying** if it keeps going out. So a fire that dies picks up from the last big one, never from the start.
- **The big moments could drag.** Each stays under about 15 seconds, and you can skip it.

---

## Notes for whoever builds it
- Today's goals are three of each: `braziers`, `springs`, `chimes`, `pyres` (`ISLE` and `onLamp` in `main.js`). Keep those state arrays. Let the new steps fill them, so older saves, the atlas, the sky-ship and `onLamp` keep working.
- Wisps: `gale` stays on `main`, `tide` stays on `mist`, `terra` moves from `main` to `gale`. Change `populate()`, `WISP_ON` and `next()` in `atlas.js`, Sable's lines, and the order in `tools/playtest.js`. Check every Emberfall and Mistmere trial for a need for Terra before moving it.
- A save that already has `terra` keeps it. A save past Galecrest without it (possible today, since it is optional) must be able to pick it up there.
- The fire run is the spreading rule Emberfall's brambles already use, plus wind. Ember must not be able to light the heart directly: the heart takes Bram's flame.
- Bram, Wren and Moss are `VILLAGERS` in `home.js` (freed by fire today). Their `found` lines change; ids stay. Trundlewick also has a Bram (the porter): rename one.
- Loft now waits by the Galecrest heartstone after it wakes. The catch replaces that meeting; saves with `ray` set skip it.
- `updateCutscene` and `Story.scene` are the tools for the moments. Read `STORY.md` and `DESIGN-NEVER.md` first: no line explains what the player just saw.
- The handprint sets up the end of chapter one ("The Hush was only a hand"). Do not hint at it in words before then.

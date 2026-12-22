# Wispwild: design bible

This document is the game, written down without any engine in it. It was pulled from the browser version (`src/` in this repository) so that a native rebuild, in Unreal, Godot or anything else, can match it. Where the browser code and this document disagree, this document is the intent and the code is a first draft of it.

Read `DESIGN-NEVER.md` alongside this. It lists what never to do, and it applies to the native game unchanged.

**Units.** 1 unit = 1 metre. The hero stands about 1.8 m. Unreal works in centimetres, so multiply every distance and speed here by 100 there (a run of 8.4 m/s is 840 cm/s). Times are in seconds. Angles are in radians unless marked.

**Axes.** The browser game is y-up with x east and z south. Unreal is z-up with x forward and y right. Convert positions as (x, y, z) browser to (x, z, y) Unreal, then scale by 100.

---

## 1. The game in one paragraph

The light has gone out of a world of floating islands, and the colour went with it. You befriend wisps, small spirits that are your companions, your spells and part of how you move. Each wisp is one element: Ember (fire), Gale (wind), Terra (stone), Tide (water). Fire lights and burns and makes rising air. Wind pushes, lifts and carries. Stone raises ground. Water wakes, grows, soaks and puts fire out. Every puzzle, enemy and island is built from those few rules combining. Light three lamps on an island and its heartstone wakes, and colour floods back across the whole island. The sun itself is fading; Orrin the wayfarer went to find out why and never came back. That is where the game ends.

## 2. Pillars (unchanged from the browser game)

1. **Movement is the first toy.** Run, variable jump, glide, air dash, gust-hop, long jump, wall kick and ground pound must feel great before anything else is added.
2. **Few rules that combine.** New content adds a rule that touches fire, wind, stone or water, never a one-off scripted trick.
3. **Small, dense islands.** Each island is a compact playground with several routes to every goal.
4. **Colour is the reward.** The asleep world is cool grey. Colour exists only where there is light until the heartstone wakes the whole island.
5. **Home grows.** Lantern Rest gains people, buildings and upgrades as islands wake.

Lance's brief on top of these: an original world, RPG-flavoured, magic, in the spirit of Mario 64, Zelda and Spyro; controller-first; text readable on a TV from a sofa; it has to look good.

---

## 3. Movement (in full)

All numbers are from `src/player.js` and are the starting point for tuning, not sacred. The browser game was never played on real hardware with a controller, so expect them to move.

### 3.1 Constants

| Name | Value | Meaning |
| --- | --- | --- |
| `RUN` | 8.4 m/s | Top running speed at full stick |
| `SPRINT` | x1.5 (12.6 m/s) | Sprint multiplier on the ground; x1.2 while airborne in a sprint |
| `JUMP_V` | 13.4 m/s | Jump take-off speed |
| `G_UP` | 31 m/s² | Gravity while rising |
| `G_DOWN` | 44 m/s² | Gravity while falling (heavier, so jumps feel snappy) |
| Terminal fall | 45 m/s | Fall speed is clamped here |
| `GLIDE_SPEED` | 11 m/s | Top horizontal speed while gliding |
| `GLIDE_SINK` | 2.3 m/s | Sink rate while gliding |
| `DODGE_V` | 18 m/s | Dodge / air dash speed |
| `LONG_V` | 15.5 m/s | Long jump horizontal speed |
| `LONG_UP` | 9.5 m/s | Long jump vertical speed |
| `KICK_UP` | 12.6 m/s | Wall kick vertical speed |
| `KICK_OUT` | 8.5 m/s | Wall kick speed away from the wall |
| `POUND_V` | 40 m/s | Ground pound fall speed |
| `POUND_R` | 3.4 m | Ground pound shockwave radius |
| Gust-hop | 10.5 m/s | Upward speed set by a Gale cast in the air |
| Double jump | 11.8 m/s | Feather Step upgrade, one extra jump in the air |

Derived, so a rebuild can check itself: a full jump peaks at about **2.9 m** after 0.43 s. A gust-hop adds about 1.8 m. A wall kick reaches about 2.6 m. A long jump on flat ground covers about **8.8 m** in 0.56 s and rises about 1.5 m. A glide drops 1 m for every 4.8 m forward. A dodge covers about 5.4 m.

### 3.2 Acceleration and turning

Speed changes toward a target velocity (stick direction x stick magnitude x max speed) at a fixed rate, not instantly:

| State | Acceleration |
| --- | --- |
| On the ground | 70 m/s² (reaches full run in 0.12 s: responsive, not twitchy) |
| In the air | 26 m/s² |
| Gliding | 30 m/s² |
| Long jump | 7 m/s² (committed: you can steer a little, not stop) |
| In the air with the stick let go | 6 m/s² (you keep your momentum) |

Facing turns toward the stick at 16 per second on the ground (a near-instant snap) and 9 per second in the air. Movement is relative to the camera's yaw.

### 3.3 Jump

- **Buffer**: a jump press is remembered for 0.13 s, so pressing just before landing still jumps.
- **Coyote time**: 0.12 s after walking off a ledge you can still jump.
- **Variable height**: releasing A while rising (and not launched by something else) damps upward speed at 9 per second. A tap is a short hop, a hold is a full jump.
- **Launched**: any outside launch (wall kick, long jump, gust-hop, bounce pad, geyser, pillar top) sets a flag that turns off the short-hop damping until you start falling, so these always reach full height.

### 3.4 Glide

- Unlocked when Gale is befriended.
- Hold A in the air while falling (vertical speed below +1), at least 0.12 s after leaving the ground, not dodging, pounding or long jumping.
- Vertical speed eases toward -2.3 m/s (it does not snap) and horizontal speed is capped at 11.
- The camera pulls back from 9.5 to 11.5 m while gliding.
- The look: a crescent sail over the head. The native game should make it a real object (a cloth sail or the wisp stretched into wings), not a glow.

### 3.5 Dodge and air dash (B or LT)

- On the ground: an 18 m/s burst in the stick direction (or facing, with no stick) for 0.3 s; 0.65 s cooldown; 0.38 s of invulnerability.
- In the air: the same burst plus at least +3.5 m/s upward, once per airtime (reset on landing, wall kick or bounce).
- LT is also dodge because Edge on the Xbox may treat B as "back". A native game should keep both.

### 3.6 Long jump

Jump during a ground dodge (within the dodge's 0.3 s): you leave at 15.5 m/s forward and 9.5 m/s up, with weak air control (7). Mario 64's long jump, but out of a dodge, so it does not need a crouch button.

### 3.7 Wall kick

Touching a wall in the air (a tree, rock, pillar, any collider with radius over 0.35) while not rising fast (vertical speed under 6) opens a 0.2 s window. Jump in that window and you leave at 12.6 up and 8.5 away from the wall, facing away. It also gives back the air dash. Mario 64 style: no wall slide, no stick-into-wall requirement.

### 3.8 Ground pound

Dodge in the air with the stick let go (at least 0.1 s after leaving the ground). You stop dead and hang for 0.16 s, then drop at 40 m/s. On landing: a shockwave of radius 3.4 that damages and throws gloomlings (and flips gloomshells, see 7.2), breaks pound-only objects (humming stones), lights glowcaps, and lands with camera shake and rumble.

### 3.9 Gust-hop

Casting Gale in the air sets vertical speed to at least 10.5 m/s, once per airtime (twice when Gale has evolved into Tempest). It is the main way to extend a jump and the reason Gale feels like movement, not just a spell.

### 3.10 Sprint

Click the left stick (once you are moving) to toggle a sprint: x1.5 on the ground. It ends when you stand still for 0.25 s. Not a held button, because holding a stick down on a controller is tiring.

### 3.11 Ground, platforms, ledges

- Anything standable that is not terrain is a **platform** (pillars, leaf pads, ice, floating stones). Platforms are jump-through from below and solid from the side.
- Standing on a moving platform carries you with it.
- **Bounce platforms** (leaf pads, mushroom caps) throw you up at their bounce speed when you land on them (17 m/s for a small pad, about 4.7 m; 24 for a big one, about 9.3 m), reset the air dash and gust-hop, and can fling you sideways.
- **Falling off**: below the world, you lose one heart and reappear at the last safe spot (a place you stood on ground, not a platform, at least 2.2 m from an edge, remembered every 0.4 s).
- **Wading**: shallow water slows you to 0.6 of your speed.

### 3.12 Health and hurt

- Three hearts to start, more from heart blossoms and later worlds.
- A hit costs one heart, knocks you 11 m/s away and 7 m/s up, and gives 1.1 s of invulnerability (the hero flickers).
- Landing hard (falling faster than 16 m/s) shakes the camera and rumbles; it does not hurt. There is no fall damage.

### 3.13 Feel details that matter

- Landing squash: the model squashes for 0.12 s on landing and stretches back.
- Dust puffs on jump, land, sprint start and each footstep; splashes when wading.
- Footstep sound every 2.6 m of travel.
- Rumble on jump-kicks, hard landings, hits and big spells, short and light.
- Run animation speed scales with actual speed so the feet do not slide.

---

## 4. Camera (in full)

A third-person orbit camera, free on the right stick, that helps without fighting.

| Setting | Value |
| --- | --- |
| Field of view | 58° vertical |
| Distance | 9.5 m (11.5 gliding, 13 on the skyray, 20 in a cutscene); eases toward it at 2 per second |
| Target | the hero's position plus 1.7 m up; follows sideways at 12 per second and vertically at 7 per second (a softer vertical follow keeps jumps from bobbing the view) |
| Right stick | yaw 2.9 rad/s, pitch 1.9 rad/s at full deflection |
| Pitch range | -0.85 (looking up from below the hero) to 1.15 (looking down) |
| Start pitch | 0.32 |
| Minimum distance | 5 m |

Rules:

- **Auto-follow**: when the right stick has been left alone for 1.1 s and the hero is moving faster than 2 m/s, the camera drifts behind the hero at 0.9 per second, but only if the turn needed is under about 130°. It never swings round when you run toward the camera.
- **Looking up**: as pitch goes below level, the camera pulls in (up to 42% closer) and aims above the hero (up to 11 m above), so you see the sky and what is overhead.
- **Obstacles**: if a tree, rock or building is between the camera and the hero, the camera comes in to just in front of it, but **never closer than 5 m**. If that is not enough, it rises over the obstacle instead (up to 5 m). It pulls back out slowly (5 m/s) so it does not pop. Terrain never pushes it closer; it only stays 0.7 m above the ground.
- **Shake**: a decaying random offset, used for big landings, pillars and the heartstone waking.
- **Fixed views**: some moments (the telescope, a celebration) hold the camera at a set point; interaction prompts hide while that happens.
- **Celebration**: getting a major reward freezes play, turns the camera to face the hero, who cheers, for about 4 s, then returns it behind the hero.

The owner's complaints so far: zooming into the back of the head (fixed with the 5 m minimum and rising), the wisps over the head blocking the view (fixed: they dim as the camera comes close). In a native engine a spring arm with probe-size collision and a custom "rise instead of shorten" rule does this.

---

## 5. Wisps and spells (in full)

### 5.1 Wisps

| Wisp | Element | Colour | Found (browser game) | Evolved form | Bond to evolve |
| --- | --- | --- | --- | --- | --- |
| Ember | fire | orange 0xffa040 | Lantern Rest, by Sable's tent | Blaze | 45 |
| Gale | wind | pale cyan 0x8fe0ff | Emberfall, on the tall west hill | Tempest | 30 |
| Terra | stone | spring green 0xb6e36a | Emberfall, inside a ring of standing stones in the south | Crag | 30 |
| Tide | water | blue 0x6aa8ff | Mistmere | Torrent | 30 |

- A wild wisp hovers in place with a tall column of its colour over it so it can be found from far away. Walk up and press X ("Reach out to the little light") to befriend it.
- Befriended wisps orbit in a small, dim ring above the hero's head, flare when their spell is cast, and fade when the camera is close.
- Two wisps are **ready** at a time (X and Y). LB and RB swap which wisps are on X and Y. RT casts the **combination** of the two ready wisps.
- **Bond**: casting at a real target (anything auto-aim picked) adds 1 bond to that wisp; a gust or pillar under your own feet adds 0.4. At the threshold the wisp evolves (banner, halo ring, stronger spell, see 5.3).

### 5.2 The four spells

Cooldowns: Ember 0.32 s, Gale 0.75 s, Terra 1.1 s, Tide 0.55 s, any combo 3.2 s.

**Auto-aim** (all spells use it): within the spell's range, score every candidate by how much it is in front (dot product with facing) minus distance/range x 0.25, plus a bonus for being close and level (+0.35 within 7 m and 3 m height), plus a per-kind bonus, minus a penalty for steep angles (anything more than about 25° above or below gets -1.4 per radian of extra steepness; anything beyond about 70° is ignored). The best score above 0.55 wins and the hero turns to face it. Water prefers springs (+0.4) and seeds (+0.35) over foes. Fire prefers unlit braziers (+0.05). Big bonuses on far targets steal shots from lamps in front of the player; keep them small.

| Spell | What it does | Numbers |
| --- | --- | --- |
| **Ember** (X/Y) | A fire bolt. Lights braziers, torches, lanterns; ignites brambles; burns gloomlings (1 damage). Stops on the first thing it hits or the ground. | Range 34, speed 34, life 1.4 s, hit radius 0.5 |
| **Gale** (X/Y) | A cone of wind in front. Knocks gloomlings up and away (19 out, 9 up, stunned 1.5 s), freezes soaked ones solid, spins windmills and pinwheels, rings chimes, blows torches out, pushes firewhirls and meteors. In the air it is also the **gust-hop**. | Reach 11 (15 evolved), cone about ±63°, height ±8 |
| **Terra** (X/Y) | Raises a stone pillar under the target, or under your own feet with no target. A pillar under a foe does 2 damage and throws it up. A pillar under you lifts you and launches you off the top at 10.5 m/s. | Height 4.7, radius 1.75 (2.3 evolved), rises in 0.32 s, lasts 11 s (16), at most 3 at once (4). Fails if there is no ground within 14 m below |
| **Tide** (X/Y) | A lobbed orb of water that arcs to the target (or 9 m ahead) and splashes. Wakes springs (unless thorns choke them), grows seed pods into bounce pads, saves a burning bramble if it is still early, soaks gloomlings (slow to 0.4, +1 damage taken, 5 s), puts out firewhirls. | Range 26, flight 20 m/s with 26 m/s² gravity, splash radius 3 (4 evolved) |

Fire and water touch the world through exactly two functions, `fireAt(position, radius, damage)` and `waterAt(position, radius)`, and wind through `gust(origin, direction)`. Every object that reacts to an element registers with those. The native game should do the same: one place per element where it touches the world, and objects subscribe. That is what makes new rules cheap.

### 5.3 Evolved forms

| Form | Change |
| --- | --- |
| Blaze (Ember) | Two extra side sparks at ±9°, which only home in on foes and never light lamps |
| Tempest (Gale) | Reach 15 instead of 11, two gust-hops per airtime |
| Crag (Terra) | Wider pillars (r 2.3) that last 16 s, four at once, and a shockwave that throws foes within 6 m back. Height unchanged on purpose, so routes stay the same |
| Torrent (Tide) | Splash radius 4, and the orb bounces once for a second splash |

### 5.4 Combinations (RT)

| Pair | Name | What it does |
| --- | --- | --- |
| Ember + Gale | **Firewhirl** | A column of fire 15 m tall at the target (or 6 m ahead) for 7.5 s. Burns everything in 3.2 m every 0.45 s, pulls gloomlings within 9 m inward, lifts the hero (rising air at 14 m/s within 3.4 m). A gust pushes it along. Water puts it out in a burst of steam |
| Gale + Terra | **Skystone** | A flat flying stone appears under you, carrying you forward at 8.5 m/s and rising at 2.4 m/s for 6.5 s. It steers toward where you face |
| Ember + Terra | **Meteor** | A molten boulder that rolls forward at 15 m/s for 3.4 s, curving toward the nearest foe ahead. 3 heavy damage to each foe it touches (breaks armour), lights what it rolls past, explodes at the end (radius 5, 3 damage) |
| Ember + Tide | **Geyser** | Steam under your feet throws you straight up at 26 m/s (about 7.7 m) and soaks and throws foes within 6.5 m |
| Gale + Tide | **Frostpath** | For 6 s, ice discs (r 1.95) form under your feet as you move, even over open sky, at the height you started. Each disc lasts 7 s |
| Terra + Tide | **Bloom** | A giant stalk 12.6 m tall grows in front of you with five leaf platforms spiralling up it. Lasts 24 s |

### 5.5 Elements on enemies

- **Soaked** (water): slower, and takes +1 damage from everything.
- **Soaked + wind**: frozen solid for 6 s; any hit then shatters it.
- **Fire**: damage. Some later enemies drink it instead (cinderlings).
- **Stone**: a pillar under a foe throws it up; a thrown gloomshell lands on its back.

---

## 6. Lamps, heartstones and colour (in full)

### 6.1 Lamps

Each story island has three lamps of its own kind; lighting all three readies the island's heartstone. On Emberfall they are **braziers**, lit with fire.

- An unlit brazier has a faint pale beacon above it, visible from across the island.
- Lit: a burst of flame, a sound, the beacon turns warm, and a sphere of colour grows around it over about 2 s (eased) to a radius of **17 m**.
- Inside a lamp's colour (17 minus 2 m): **gloomlings will not enter, and any inside are pushed out**. This is the "light drives gloom away" rule, and it is the player's safe zone.
- The first lamp lit shows the hint "Gloomlings cannot stand the light. Step into the colour and they back away."
- Banner on each: "brazier lit / 1 of 3 / Colour returns where the fire reaches". On the third: "all three burn / The heart stirs / Go to the heartstone at the centre of the isle".

Other lamp kinds on later islands: springs (water), chimes (wind), pyres in the dark (fire, with lanterns that burn out after 34 s), the Hush's arena lamps (two fire, two water). Every lamp kind is the same object with a different element and look.

### 6.2 The heartstone

- At the centre of the island: a round stone dais (r about 5.5), three standing runes, and a dark crystal floating 5 m up with five small shards orbiting it.
- Each lit lamp lights one rune. With three, the ring on the dais glows and the crystal pulses.
- Walk within 8 m and press X: "Wake the heartstone".
- **The wake** (about 8.5 s, the hero frozen, the camera slowly orbiting):
  1. 0 to 1.3 s: the crystal brightens.
  2. 1.3 s: flash of warm white, big rumble and shake, the crystal bursts with light, the hero cheers.
  3. 1.3 to 7.3 s: a wave of colour expands from the heartstone to the island's radius (84 m on Emberfall), eased out. Every gloomling the wave passes dies in a burst of motes.
  4. 2.6 s: banner "the isle of / Emberfall / is awake".
  5. 8.5 s: control returns. The island stays in colour for good, the sky, fog, light and music warm up whenever you are inside it, and home grows (Pip's workshop appears at Lantern Rest).

### 6.3 The asleep / awake colour effect

This is the look that sells the whole game. It must be in the vertical slice.

- **Asleep**: every surface in the world is drawn desaturated and tinted cool: luminance (0.299 R + 0.587 G + 0.114 B), times (0.74, 0.84, 1.06), times 0.95, plus a little blue (0.012, 0.016, 0.03). Not black and white: a cool, moonlit grey.
- **Colour comes back only inside spheres of light**. Each sphere has a centre and radius; full colour inside 78% of the radius, a smooth fade to grey at the edge. A surface takes the maximum of all spheres. The browser game uses ten:
  - the hero (a small bubble that grows with each wisp befriended: 0, 7, 8.5, 10, 11 m),
  - the four nearest lit lamps,
  - the lighthouse once relit (34 m),
  - an active firewhirl (9 m),
  - the three nearest awake heartstones (the island's wave radius).
- A global "awake" value from 0 to 1 overrides everything at the ending.
- Things that glow (wisps, fire, the hero) are not desaturated; they are the colour in a grey world.
- **Sky, fog, sun and music** have an asleep and an awake set per island and blend between them by how far inside an awake heartstone's wave you are.

In Unreal this is a material function every world material calls (or a post-process pass that reads a "light mask" from world position), with the spheres passed in a material parameter collection. In Godot it is a global shader include with a uniform array. Either way: one function, every surface, no exceptions, or the grey world will leak colour.

### 6.4 Motes

Small floating specks of light. Collect by touching (within 1.5 m); they drift toward you within 4.6 m (the magnet). Gloomlings drop 3 (more for bigger ones). They buy workshop upgrades at home and relight the lighthouse (25). Saves store which placed motes are taken.

---

## 7. Enemies (in full)

### 7.1 Gloomling (the plain one)

A round body of dark (r 0.8), two pale eyes, a dark smudge of aura under it. It hops as it moves and squashes.

| Field | Value |
| --- | --- |
| Health | 2 |
| Chase speed | 4.6 m/s (the hero runs 8.4, so you can always outrun one) |
| Wander speed | 1.3 m/s, within 6 m of its home |
| Notices you | within 16 m and 6 m height, **and only if you are not in light** |
| Touch damage | 1 heart, within 1.45 m and 1.7 m height, unless it is stunned |
| Drops | 3 motes |

Behaviour, in priority order:
1. Stunned: does nothing.
2. Inside a lamp's light: flees straight out of it at 5 m/s.
3. Sees you (and you are not in light): chases.
4. Otherwise: wanders near home.
5. It never walks off an edge and never steps into light while wandering or chasing.

Hit reactions: knocked back (9 m/s away, 6 up), flashes white. Thrown by wind, pillars, pound and geysers. Falls off the world and dies if knocked off an edge. The heartstone wave kills every one on the island.

**Emberfall has twelve** plain gloomlings, spread over the island (none at the bridge landing).

### 7.2 Variants (later islands, for reference)

- **Gloomshell**: armoured, 3 health, 3.1 m/s, bigger. Spells glance off with a clang until it is thrown into the air (wind, pillar, geyser, pound) and lands on its back; then it lies flipped for 4.5 s and can be hurt. Heavy hits (meteor) break through anyway.
- **Gloomwing**: flies 4.4 m up, circles you at 7 m, then telegraphs (rises, flashes for 0.65 s) and dives at 17 m/s. A gust or any hit knocks it out of the sky, where it lies stunned for 3 s.
- **The Hush** (the first ending's boss): cannot be hurt while shrouded; the four lamps around its arena (two fire, two water) make it fall and be exposed for 7.5 s; it then rises, snuffs the lamps and calls more gloomlings. 12 health, at most 4 damage per exposure.

Every enemy interacts with a rule. That is a requirement (`DESIGN-NEVER.md`).

---

## 8. Emberfall (the vertical slice island)

The browser Emberfall is an island about 166 m across (radius 52 design units x 1.6), with two small floating islets nearby. The slice rebuilds it as one self-contained level.

### 8.1 Layout (local coordinates in metres, x east, z south, from the island centre)

| Place | Where | Notes |
| --- | --- | --- |
| Bridge landing | south edge, (0, 83) | Where you arrive from Lantern Rest. In the slice, where you start |
| Heartstone | centre, (0, 0) | On a slight raised rock dais (r about 11) |
| West hill | (-42, -13) | The highest ground, about 13 m up. **Gale** waits on top |
| Stone ring | (-6, -64) | Seven standing stones in a ring of r 10. **Terra** waits inside |
| Pond | (38, 19) | A shallow pond (r 15) with a sandy shore |
| Village | (21 to 37, 30 to 50) | Two cottages, a well, a ruined house, crates; one cottage keeps Bram behind thorns |
| Windmill | (-22, 48) | Gust it: it remembers the wind and scatters motes |
| Brazier 1 | (10, 54) | In the open on the path north from the bridge. The first, easy one |
| Brazier 2 | (35, -48) | Walled in by eleven brambles in a ring of 4.6 m. Burn the thorns, then light it |
| Brazier 3 | on the Perch | A floating islet (r 8) about 9 m up, about 38 m west of the west hill. Reached by gliding off the hill (with Gale) |
| The Crown | a floating islet (r 6) north-east, 13.6 m up, reached by two stepping-stone islets | Optional, a reward |

Paths are worn dirt between these: bridge to heartstone, heartstone to the west hill, heartstone south to the stone ring, heartstone to brazier 2, and a spur to the village.

### 8.2 The intended order

1. **Arrive** with Ember (the slice starts you with it). The isle is grey except your bubble.
2. **Brazier 1** is in sight on the path. Light it: colour, a safe zone, the gloomling hint.
3. Explore. **Gale** on the west hill (a tall column of cyan light marks it). Now you can glide.
4. **Glide** from the hill to the Perch and light **brazier 3**. A line of motes traces the glide.
5. **Terra** in the stone ring to the south. **Brazier 2** is behind thorns: burn them (fire spreads between brambles and makes rising air you can ride), then light it.
6. **Wake the heartstone**. Colour floods the island.

Every step has more than one route: gloomlings can be avoided, burned or frozen; the Perch can also be reached with a Skystone or a Geyser plus a glide; the hill can be climbed or pillar-hopped.

### 8.3 Slice additions (design calls for the slice only)

- **Tide** lives on Mistmere in the full game. The slice is Emberfall only but must have all four wisps, so for the slice Tide waits on a rock in the middle of the pond. Use for water in the slice: soak-and-freeze gloomlings, put out a burning bramble, grow two seed pods into bounce pads that reach the Crown, and save the Perch for a Geyser.
- **Ember** is found at the bridge landing instead of at home (home is not in the slice).

---

## 9. Save

What persists: wisps befriended and which are on X and Y; each island's lamps lit; each heartstone awake; motes owned and which placed motes are taken; sparklings, blossoms and trials; bond and evolution per wisp; max health; flags for one-time hints and story beats (`seen`); upgrades; the checkpoint (the last island stood on). Position is not saved: you restart at the checkpoint. A save happens on every meaningful change (a lamp, a wisp, a heart, motes), not on a timer.

The native game: one save slot to start, written to the platform's save system, with a version number from day one so older saves can be upgraded (the browser game had to upgrade saves many times).

---

## 10. Controls

| Action | Xbox controller |
| --- | --- |
| Move | Left stick |
| Look | Right stick |
| Jump, hold in the air to glide | A |
| Dodge, air dash; in the air with no stick, ground pound | B or LT |
| Wisp spells | X and Y |
| Combine both wisps | RT |
| Swap wisps | LB and RB |
| Talk, befriend, interact | X (when a prompt shows) |
| Sprint | Click the left stick |
| Map | View or d-pad up |
| Call the skyray | d-pad down |
| Pause | Menu |

Interact and a spell share X. Prompts only appear standing on the ground near something, and the press goes to the prompt. Keep that rule.

---

## 11. Look and feel

- **Style target**: hand-painted, stylised, chunky shapes and clear silhouettes, in the spirit of Spyro (the Reignited look) and Zelda (Wind Waker to Breath of the Wild). Readable from a sofa. Not realistic, not toon-flat.
- **The asleep world is cool grey with a little blue, never black and white.** Colour is the reward.
- **Light comes from sources you can see.** No glow on everything, no god rays by default.
- **UI**: Alegreya / Alegreya SC for display, system sans for body text. Flat colour panels, left-aligned, a plain amber bar for selection. Text sizes in screen-height units; everything inside a 5% safe margin for TVs.
- **The hero needs real art.** The browser hero is a recoloured stock mage. The native hero needs a designed character: a hooded wanderer with a staff and a scarf (the browser look Lance liked), animated for every move above.
- **Sound**: the browser game synthesises everything in code. The native game should have real sound effects and a real score, with the same idea: each island its own key, tempo and instruments, warmer when awake.

---

## 12. The rest of the game, in brief

The vertical slice is Emberfall only. Everything below is reference for later. `CLAUDE.md` and the browser code hold every detail.

### Wispwild (the first world)

| Island | Lamps | Rule |
| --- | --- | --- |
| Lantern Rest | (home) | Sable the keeper, the lighthouse (25 motes relights it and finds the next isle), Pip's workshop, villagers, garden, the sky-ship |
| Emberfall | 3 braziers | Fire lights; thorns burn and spread; hot air lifts |
| Mistmere | 3 springs | Water wakes springs (burn the thorns that choke them first); the dry lake refills; seed pods grow bounce pads |
| Galecrest | 3 chimes on floating crests | Updraft vents lift you; one vent only blows while a windmill spins (gust it, then hurry) |
| Duskmoor | 3 pyres | The dark wears you down outside lamp light; lanterns burn out after 34 s, so you move light to light |
| Hushpeak | 4 arena lamps | Bounce up four floating tiers to the Hush |

Each story isle has a **wonder** (the Ember Tree and sky lanterns, active fishing, the wind harp, the star stones and telescope) and, once awake, three **missions** that pay sun shards (eight tokens, a Chief, three humming stones).

### The solar system (later worlds, each one rule)

| World | Rule |
| --- | --- |
| Cinderglass (4 isles) | Lava burns; water cools it to stone for 18 s; fire melts it back |
| Rimehollow | Cold: warmth drains away from heat; water freezes where it lands into ledges and floes |
| Clockroot | Wind turns gears; machines run only while the gear spins |
| Tidewell | The tide: sandbars at low tide, rafts float at high tide, deep water sweeps you back |
| Bloomreach | Water grows vines of leaf platforms; fire burns them |
| Hollowmoon | Half gravity; ghost bridges are solid only where light falls |
| Dunereach | Quicksand; water firms it, fire on wet sand makes glass |
| Stormcrest | Clouds are platforms; wind pushes them, hot air lifts them, soaked ones become thunderclouds |
| Prismhold | Crystals keep the last spell that touched them and give it off |
| Echovale | Echo stones repeat your spell 4 s later from the same spot |
| Capwood | Mushroom caps are trampolines; water grows them, fire shrinks them, wind tilts them |
| The Sun | Mirrors and beams; the Gloam holds Orrin. The end of the game |

Each world has a guardian beaten with its own rule, a charm the guardian leaves, a folk character with a favour, a hidden feat, and a dungeon. Loft the skyray is the mount. Shards (74 in all, 40 to open the Sun) are the main collectible; heart blossoms are health only.

---

## 13. What to keep from the browser version's lessons

- Bright pale levels swallowed additive spell effects: spells need a solid core with a dark rim, not only glow.
- The camera zooming into the hero's back was the first complaint. Rise, do not zoom.
- Rocks scattered by a seeded generator buried an important tent when content was added. Place important things by hand and keep scatter away from them.
- Players could not find the first wisp or the way between islands. Tall soft columns of light on unbefriended wisps and on open routes fixed it; keep them.
- Waiting games were boring (the old fishing). Every activity is active, quick and uses a rule.
- Memory: building every world at start-up broke the Xbox browser. The native game streams levels.

---

The Godot project for the native game lives in its own private repository, `caseyjones24/wispwild-native`. This document stays here, next to the browser game it was drawn from, and a copy lives there.

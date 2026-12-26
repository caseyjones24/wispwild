# Looks: every surface the browser game draws, and what draws it in Unity

`unity/tools/looks.cjs` plays through all worlds, dungeons, the star map, the title, spells and bosses at Low and Medium and lists every distinct surface: 120 of them (the table at the end).
`Assets/Scripts/Looks.cs` answers, for one surface, which shader, which keywords and which states. The shaders are the `W*.shader` files; the older ones are untouched and still serve the small hand-written version.

## What Paint.cs has to add

1. **`look.Put(m);` as the last line of `Choose`, after all its own `SetFloat`s.** It sets everything of a look that never changes: queue, keywords, `_Src _Dst _Cull _ZWrite _ZTest _Offset`, and what Paint does not know about: `_Mask`, `_ShCull`, `_Solid`, `_Raw`, and for single looks `_EnvK`, `_Sprite`, `_Spark`, `_FlameK`, `_FlameA`. Without it sprites do not turn to you, sparks have the wrong size, plain things go grey, glass writes over the distance Post reads, and the sun's map shows the wrong faces.
2. `env = o.envMap ? envMapIntensity : 0` in the `LookAt` (a field added to it). Only gold needs it (0.9). People get 0.9 without it.
3. `_Solid` is not "not transparent": light that is added is see-through in three even when `transparent` is false (two such looks). `Put` has it right, so it must come after Paint's own line.
4. `_Cut` is not in the shaders: nothing in the browser game uses alphaTest.
5. When the sun's shadows are off, set `_ShadowMat` to `Matrix4x4.zero`. Every point then falls outside the map and is lit; otherwise the last map drawn stays on the ground. (Picture.cs returns early there today.)
6. `Look.twice`: see-through things with two sides (9 looks) are drawn twice by three, first the far faces, then the near ones. To do the same, give the renderer the material twice, the first copy with `_Cull` 1 and the second with `_Cull` 2. Left alone they are drawn once with both sides, which only shows where such a thing covers itself.

Nothing in the interface differs from what was asked. Added: `LookAt.env`; `Look.mask, shCull, solid, raw, twice, more` and `Look.Put`. `Look.texels` is always null: `Put` does that job.

## Values on a material

| Name | Meaning |
|---|---|
| `_Color` | linear r g b, opacity in w |
| `_Emissive` | glow, already times its strength |
| `_Map`, `_MapST` | picture; its scale (xy) and shift (zw) |
| `_Rough`, `_Metal` | as three has them |
| `_EnvK` | how strongly the small painted sky is mirrored: three's envMapIntensity. Used by people and gold; 0 = not at all |
| `_VC` | 1: the shape's colours count |
| `_Flat` | 1: flat faces |
| `_Take` | 1: takes the sun's shadow |
| `_Raw` | 1: a material the browser game left as three made it: it never fades to grey in the asleep world, and aSoft means nothing to it |
| `_FogK` | 1: fogged, 0: not |
| `_Solid` | 1: nothing shows through, and the fourth channel of the picture gets the distance from the eye, which Post.shader reads. 0: the fourth channel is opacity, for blending |
| `_Mask` | colour channels written: 15 for solid things, 14 (no fourth channel) for see-through ones, so the distance behind them stays |
| `_ShCull` | which faces the sun's map leaves out: 1 the near ones (three's rule for one-sided things), 2 the far ones (for inside-out things), 0 none |
| `_Src _Dst _Cull _ZWrite _ZTest _Offset` | Unity's own numbers. `_Offset` is the slope factor, -2 for eyes and mud |
| `_Sprite`, `_Turn` | 1: always faces you; turn, middle x, middle y (the game uses neither, so the default stays) |
| `_Spark`, `_Size`, `_Atten` | points: 1 for sparks; else the size, and 1 if it shrinks with distance |
| `_FlameK`, `_FlameA` | the two numbers in which the two flame programs differ |

All other values keep the browser's names and come from the material itself: `uKind uGrain` (hide), `uRim` (gloom), `rimK` (heartstone), `uGlow` (people), `uOpen uLash uGaze uIris uSkin uLid` (eyes), `uW uGold uTone uSeasonOn` (grass), `uR` (water), and those of sky, cloud sea, beams, northern lights, wisps and flames. A spark's size goes by the height of the picture being drawn, so `uScale` is not used.

**The same everywhere** (`Looks.Global`): `uLit uTime uGlobal uLight uPlayer uNoise uSeaFrom uSeaTo uSeaWave`. `uSeasonOn` must not be set globally: only Yearwood's ground and grass turn it on. A value on a material wins over the global one; people and the sky have a `uGlobal` of their own.
**Set by Picture.cs:** `_CamT _SunDir _SunCol _HemiSky _HemiGround _FogCol _FogNF _ShadowMat _ShadowTx _SunShadow`. Directions and places in browser space, `_ShadowMat` from Unity space.

## Shapes

Position, normal, colour and bones go where Unity has them. The rest:

| Attribute | Channel |
|---|---|
| `uv` | TEXCOORD0 |
| `aSoft` | TEXCOORD1 |
| `aDat` | TEXCOORD2 |
| number of the copy, or of a point's corner (0 to 3) | TEXCOORD7.x |
| anything else | left out |

A shape without `aSoft` is fine (w then reads 0 or 1; the detail starts above 1.5). Points: corners 0 to 3 are left low, right low, right high, left high.

**Many copies.** `_ManyTex` holds `_ManyK` texels a copy, read by whole number, left to right and then the next row; a copy may run on into the next row.
- InstancedMesh: texels 0 to 2 are the rows of the matrix, 3 the colour (white if it has none). `_ManyK` 4.
- Grass: texel 0 is `aRoot.xyz` and the first value of `aAH` (the way it faces); texel 1 the second of `aAH` (height) and `aCol.rgb`. `_ManyK` 2. The places are fixed, whichever of the three a shape has.

**People** need nothing special: Unity bends them before the shader sees them, as with Cast.shader.

## Shadows

`Looks.Shadow` (WShadow) with no tag, as the sun camera's replacement shader. It handles plain, bent and many-copied shapes. It takes `_ShCull` from the thing's own material and `_ManyK` from its property block; a thing without `_ManyK` is an ordinary one, so **never set `_ManyK` globally**. Leaves do not sway in the sun's map; they do not in the browser either.

## Contact shade

Post.shader already has it (pass 0, used in pass 4, as Picture.Finish calls it), so nothing was added. It differs a little from the browser's `FinishPass`: 9 looks at 1.2 dots to smooth it where the browser takes 16 at 1.6. That comes from reading both, not from measuring.

## Shaders and keywords

| File | Keywords | Draws |
|---|---|---|
| WLit | `PLAIN K_LIT K_LEAF K_ROCK K_ROCKT K_ROCKS`, each with and without `MANY` | props, trees, rocks; `K_ROCKS` is the glossy boulder with a picture |
| WGround | `K_TURF K_SAND K_SNOW K_SLAB K_DUST K_ROCKV` | the ground, tall rock |
| WFoe | `K_HIDE K_GLOOM K_CRUST K_HEART`, each with and without `MANY` | creatures, slag, the heartstone on Low; `K_HIDE MANY` is a group with a pattern on it (Highwick) |
| WShiny | `K_PLAIN K_LIT K_HEART` | three's Standard material: glass, ice, gold, the heartstone |
| WCast | none, `PLAIN` | people; `PLAIN` on Low |
| WEye | | eyes |
| WBasic | none, `MANY` | unlit things, lines, sprites |
| WPoints | | sparks, stars; `_Spark=2` is Duskmoor's lights, each with its own colour and size |
| WSky WSea WWater WGrass | | |
| WLantern | | the Lantern Sea: moves with the swell, grey while its heart sleeps |
| WAir | `K_BEAM K_VEIL K_AURORA K_WISP K_FLAME K_NIGHT K_CAGE K_RACE K_DOME` | light and air; the one wireframe; the water in Mistmere's flumes; Duskmoor's dome (which has a clock of its own: `Looks.OwnTime`) |
| WShadow | | the sun's map |

50 variants. `W.cginc`: what all share. `WSurf.cginc`: everything the sun shines on. `WEnv.cginc`: the painted sky that gold and cloth mirror. On Low, `LookAt.plain` turns ground, rock, hide and props into `PLAIN`.
A surface not in the list gets plain light and one line in the log ("unknown look: ...").

## Checks

`python3 unity/tools/shadercheck.py [-v] [name ...]` compiles every keyword combination of every shader, old and new, and looks for things Direct3D 10.1 cannot do. `D3D=<vkd3d-compiler 2 or later>` in front makes it write real shader model 4.1 code as well.

**Compared with the browser.** Our shaders, translated to WebGL, and three's own drew the same shapes from the running game with the same camera, light, fog, lamps and shadow map, 256 dots square, before tone mapping. Difference per dot in linear light; "99 in 100" is the difference that 99 of 100 dots stay under.

| Look | Brightness, mean | Difference, mean | 99 in 100 |
|---|---|---|---|
| props with detail (kinds 2, 3, 4, 5), rocks | .09 to .34 | under .0001 | under .0005 |
| props without detail | .02 to .64 | up to .001 | up to .01 |
| tinted rocks, tall rock | .05 to .30 | up to .0004 | up to .008 |
| ground: turf, sand, snow, slab, dust | .10 to .50 | up to .0002 | up to .003 |
| Yearwood's ground, mid-turn | .31 | .00001 | .0002 |
| leaves | .15 to .44 | up to .0003 | .002 |
| hide, kinds 0 to 4 | .14 to .54 | up to .0008 | up to .017 |
| gloom, slag | .04 to .38 | up to .0003 | up to .007 |
| heartstone, glass, ice | .06 to .45 | up to .0002 | .0024 |
| gold | .32 | .003 to .006 | .04 to .12 |
| people | .12 | .0005 | .002 |
| people on Low | .04 | under .0001 | under .0005 |
| eyes | .10 | .00001 | .00004 |
| grass (near, far, gold, mid-season), water, sky, cloud sea | .10 to .47 | up to .00003 | under .0001 |
| beams, veil, northern lights, wisps, flames, night side | .003 to .63 | under .00001 | under .0001 |
| unlit things, sprites | .001 to 1.4 | up to .0006 | up to .017 |
| sparks, stars | .20 to .75 | up to .0008 | up to .006 |
| the sun's map: plain, many, bent | | same outline but for up to 143 of about 200 000 dots | |

Where 99 in 100 is above .005 it is a few dots at edges, in shadow lines, or in fine grain seen from far off. The Low rows were taken without shadows (next section).

**Known differences.** Gold and cloth mirror a formula fitted to the browser's blurred sky, not the picture itself. On Low the edge of a shadow is as soft as on Medium; the browser takes five hard looks there. On Low the browser lifts its tones before the fog, here it is after. See-through things that write depth leave the distance of what is behind them for the contact shade. The cage is drawn with faces, so its lines are a little uneven.

**Not checked.** Nothing has run in Unity or on a real graphics card. In the comparison these showed no dots, so they rest on the code they share with the others: two unlit many-copied looks, two see-through many-copied ones, the two-sided many-copied prop, the two fogged line looks, one additive unlit one and the additive lit one with a picture. The star map's lines and the second flame were not drawn by themselves. The contact shade, tone mapping and bloom were not compared. High was not surveyed; going by the code it uses Medium's programs.

## Every look

"Seen" counts sightings, not things. Quality 0 is Low, 1 Medium. In the last column, "raw" is `_Raw` 1 and "twice" is the note above.

| Material | Key or hash | Drawn as | Switches | Side | Blend, depth write | Fog | Order | Quality | Seen | Where | Unity |
|---|---|---|---|---|---|---|---|---|---|---|---|
| LineBasic | (none) | line |  | front | normal, yes | yes | 0 | 01 | 162 | 40 places | WBasic (raw) |
| LineBasic | (none) | line |  | front | add, yes | no | 0 | 01 | 162 | 40 places | WBasic (raw) |
| LineBasic | (none) | line |  | front | opaque, yes | yes | 0 | 01 | 162 | 40 places | WBasic (raw) |
| LineBasic | (none) | loop |  | front | normal, yes | yes | 0 | 01 | 54 | star map | WBasic (raw) |
| MeshBasic | (none) | mesh | brighter than 1 | front | opaque, yes | yes | 0 | 01 | 502696 | 42 places | WBasic (raw) |
| MeshBasic | (none) | mesh |  | back | opaque, yes | yes | 0 | 01 | 109512 | 40 places | WBasic (raw) |
| MeshBasic | (none) | mesh |  | front | add, no | yes | 0 2 | 01 | 62856 | 40 places | WBasic (raw) |
| MeshBasic | (none) | mesh |  | both | add, no | no | 0 18 | 01 | 27540 | 40 places | WBasic (raw twice) |
| MeshBasic | (none) | mesh |  | front | normal, no | yes | 0 | 01 | 26892 | 40 places | WBasic (raw) |
| MeshBasic | (none) | mesh |  | front | normal, yes | yes | 0 | 01 | 10206 | 40 places | WBasic (raw) |
| MeshBasic | (none) | mesh | map | front | add, no | no | -9 -8 | 01 | 4536 | 40 places | WBasic (raw) |
| MeshBasic | (none) | mesh |  | both | opaque, no | no | -6 | 01 | 4374 | 40 places | WBasic (raw) |
| MeshBasic | (none) | mesh |  | front | normal, yes | no | 21 22 | 01 | 3240 | 40 places | WBasic (raw) |
| MeshBasic | (none) | mesh |  | both | opaque, yes | yes | 0 | 01 | 2430 | 40 places | WBasic (raw) |
| MeshBasic | (none) | mesh |  | front | normal, no | no | 0 21 | 01 | 1782 | 40 places | WBasic (raw) |
| MeshBasic | (none) | mesh | brighter than 1 | front | opaque, yes | no | 0 | 01 | 1602 | 40 places | WBasic (raw) |
| MeshBasic | (none) | mesh | map, brighter than 1 | front | opaque, yes | yes | 0 | 01 | 1512 | 41 places | WBasic (raw) |
| MeshBasic | (none) | mesh |  | both | normal, no | yes | 0 | 01 | 652 | 41 places | WBasic (raw twice) |
| MeshBasic | (none) | mesh | vc | front | opaque, yes | no | 0 | 01 | 378 | 41 places | WBasic (raw) |
| MeshBasic | (none) | mesh |  | front | add, no | no | 0 | 01 | 368 | spells | WBasic (raw) |
| MeshBasic | (none) | many |  | front | opaque, yes | yes | 0 | 01 | 324 | 40 places | WBasic MANY (raw) |
| MeshBasic | (none) | mesh | map, brighter than 1 | front | custom:204,205, no | no | -8 -7.9 | 01 | 324 | 40 places | WBasic (raw) |
| MeshBasic | (none) | mesh | vc | both | normal, yes | yes | 0 | 01 | 324 | 40 places | WBasic (raw twice) |
| MeshBasic | (none) | mesh |  | both | add, no | yes | 0 | 01 | 162 | 40 places | WBasic (raw twice) |
| MeshBasic | (none) | mesh | map | front | opaque, yes | no | 0 | 01 | 162 | 40 places | WBasic (raw) |
| MeshBasic | (none) | many + colour | map | front | opaque, yes | yes | 0 | 01 | 162 | 40 places | WBasic MANY (raw) |
| MeshBasic | (none) | mesh | wire | front | opaque, yes | yes | 0 | 01 | 162 | 40 places | WAir K_CAGE |
| MeshBasic | (none) | many |  | front | normal, no | yes | 0 | 01 | 162 | 40 places | WBasic MANY (raw) |
| MeshBasic | (none) | mesh | vc | front | opaque, yes | yes | 0 | 01 | 162 | 40 places | WBasic (raw) |
| MeshBasic | (none) | mesh |  | back | opaque, yes | no | 0 | 01 | 144 | spells | WBasic (raw) |
| MeshLambert | (none) | mesh |  | front | opaque, yes | yes | 0 | 01 | 131309 | 40 places | WLit PLAIN (raw) |
| MeshLambert | (none) | mesh |  | front | normal, yes | yes | 0 | 01 | 30051 | 40 places | WLit PLAIN (raw) |
| MeshLambert | (none) | mesh | flat | front | opaque, yes | yes | 0 | 01 | 10069 | 40 places | WLit PLAIN (raw) |
| MeshLambert | (none) | mesh |  | front | opaque, no | no | -7 | 01 | 4374 | 40 places | WLit PLAIN (raw) |
| MeshLambert | (none) | mesh | flat | front | normal, yes | yes | 0 | 0 | 2335 | 38 places | WLit PLAIN (raw) |
| MeshLambert | (none) | mesh |  | both | normal, yes | yes | 0 | 01 | 1782 | 40 places | WLit PLAIN (raw twice) |
| MeshLambert | (none) | mesh |  | both | opaque, yes | yes | 0 | 01 | 622 | 40 places | WLit PLAIN (raw) |
| MeshLambert | (none) | mesh |  | both | normal, no | yes | 0 | 01 | 324 | 40 places | WLit PLAIN (raw twice) |
| MeshLambert | (none) | mesh | vc | front | opaque, yes | yes | 0 | 0 | 240 | 39 places | WLit PLAIN (raw) |
| MeshLambert | (none) | mesh | flat | both | opaque, yes | yes | 0 | 01 | 188 | 27 places | WLit PLAIN (raw) |
| MeshLambert | (none) | mesh |  | front | normal, no | yes | 0 | 01 | 162 | 40 places | WLit PLAIN (raw) |
| MeshLambert | (none) | many |  | front | normal, yes | yes | 0 | 01 | 162 | 40 places | WLit PLAIN MANY (raw) |
| MeshLambert | (none) | many |  | both | normal, yes | yes | 0 | 01 | 162 | 40 places | WLit PLAIN MANY (raw twice) |
| MeshLambert | cast | skin | vc | front | opaque, yes | yes | 0 | 0 | 2640 | 39 places | WCast PLAIN |
| MeshLambert | casteye | skin | vc, offset -2,0 | front | normal, no | yes | 1 | 01 | 5346 | 40 places | WEye |
| MeshLambert | crust | mesh |  | front | opaque, yes | yes | 0 | 01 | 324 | 40 places | WFoe K_CRUST |
| MeshLambert | gloom | mesh |  | front | opaque, yes | yes | 0 | 01 | 91212 | 41 places | WFoe K_GLOOM |
| MeshLambert | gloom | mesh | vc | both | opaque, yes | yes | 0 | 01 | 17496 | 40 places | WFoe K_GLOOM |
| MeshLambert | gloom | mesh | vc | front | opaque, yes | yes | 0 | 01 | 1782 | 40 places | WFoe K_GLOOM |
| MeshLambert | gloom | mesh | vc | both | normal, yes | yes | 0 | 01 | 324 | 40 places | WFoe K_GLOOM (twice) |
| MeshLambert | heartgem | mesh |  | front | opaque, yes | yes | 0 | 0 | 16800 | 39 places | WFoe K_HEART |
| MeshLambert | lit-ground-dust | mesh | vc | front | opaque, yes | yes | 0 | 1 | 188 | moon, spire, dune, storm, spells | WGround K_DUST |
| MeshLambert | lit-ground-rock | mesh | vc | front | opaque, yes | yes | 0 | 1 | 988 | 33 places | WGround K_SLAB |
| MeshLambert | lit-ground-sand | mesh | vc | front | opaque, yes | yes | 0 | 1 | 184 | 24 places | WGround K_SAND |
| MeshLambert | lit-ground-snow | mesh | vc | front | opaque, yes | yes | 0 | 1 | 114 | 12 places | WGround K_SNOW |
| MeshLambert | lit-ground-turf | mesh | vc | front | opaque, yes | yes | 0 | 1 | 4155 | 41 places | WGround K_TURF |
| MeshLambert | lit-hide | mesh | vc | front | opaque, yes | yes | 0 | 1 | 8364 | 40 places | WFoe K_HIDE |
| MeshLambert | lit-hide | mesh | vc | front | normal, yes | yes | 0 | 1 | 574 | 40 places | WFoe K_HIDE |
| MeshLambert | lit-leaf | mesh | vc | both | opaque, yes | yes | 0 | 01 | 68688 | 40 places | WLit K_LEAF |
| MeshLambert | lit-leaf | many + colour | vc | both | opaque, yes | yes | 0 | 01 | 34039 | 41 places | WLit K_LEAF MANY |
| MeshLambert | lit-leaf | many | vc | both | opaque, yes | yes | 0 | 01 | 162 | 40 places | WLit K_LEAF MANY |
| MeshLambert | lit-rock | mesh | vc | front | opaque, yes | yes | 0 | 1 | 2976 | 21 places | WLit K_ROCK |
| MeshLambert | lit-rock | mesh | flat, vc | front | opaque, yes | yes | 0 | 1 | 260 | 20 places | WLit K_ROCK |
| MeshLambert | lit-rock | mesh |  | front | opaque, yes | yes | 0 | 1 | 50 | spells | WLit K_ROCK |
| MeshLambert | lit-rockT | mesh | vc | front | opaque, yes | yes | 0 | 1 | 3327 | 41 places | WLit K_ROCKT |
| MeshLambert | lit-rockT | many + colour | vc | front | opaque, yes | yes | 0 | 1 | 858 | 34 places | WLit K_ROCKT MANY |
| MeshLambert | lit-rockV | mesh | vc | front | opaque, yes | yes | 0 | 1 | 1408 | 40 places | WGround K_ROCKV |
| MeshLambert | lit-season-ground-turf | mesh | vc | front | opaque, yes | yes | 0 | 1 | 42 | 13 places | WGround K_TURF |
| MeshLambert | lit-season | mesh | vc | front | opaque, yes | yes | 0 | 0 | 165 | 13 places | WLit PLAIN |
| MeshLambert | lit | mesh |  | front | opaque, yes | yes | 0 | 01 | 655478 | 40 places | WLit K_LIT |
| MeshLambert | lit | mesh | flat | front | opaque, yes | yes | 0 | 01 | 556645 | 40 places | WLit PLAIN |
| MeshLambert | lit | mesh | vc | front | opaque, yes | yes | 0 | 01 | 45330 | 40 places | WLit PLAIN |
| MeshLambert | lit | mesh |  | both | opaque, yes | yes | 0 | 01 | 37747 | 40 places | WLit K_LIT |
| MeshLambert | lit | many | vc | front | opaque, yes | yes | 0 | 01 | 29841 | 41 places | WLit PLAIN MANY |
| MeshLambert | lit | mesh | flat | both | opaque, yes | yes | 0 | 01 | 21869 | 40 places | WLit PLAIN |
| MeshLambert | lit | many + colour | vc | front | opaque, yes | yes | 0 | 01 | 8346 | 41 places | WLit PLAIN MANY |
| MeshLambert | lit | mesh | vc | both | opaque, yes | yes | 0 | 01 | 7452 | 40 places | WLit PLAIN |
| MeshLambert | lit | many |  | front | opaque, yes | yes | 0 | 01 | 3702 | 40 places | WLit K_LIT MANY |
| MeshLambert | lit | mesh |  | front | normal, yes | yes | 0 | 01 | 3402 | 40 places | WLit K_LIT |
| MeshLambert | lit | many | flat | front | opaque, yes | yes | 0 | 01 | 2778 | 40 places | WLit PLAIN MANY |
| MeshLambert | lit | mesh | flat | front | normal, yes | yes | 0 | 01 | 2592 | 28 places | WLit PLAIN |
| MeshLambert | lit | many | map | front | opaque, yes | yes | 0 | 0 | 2320 | 39 places | WLit PLAIN MANY |
| MeshLambert | lit | mesh | map | front | opaque, yes | yes | 0 | 01 | 2162 | 40 places | WLit PLAIN |
| MeshLambert | lit | many + colour | vc | both | opaque, yes | yes | 0 | 01 | 1868 | 41 places | WLit PLAIN MANY |
| MeshLambert | lit | many + colour |  | both | opaque, yes | yes | 0 | 01 | 972 | 40 places | WLit PLAIN MANY |
| MeshLambert | lit | mesh | vc | front | normal, yes | yes | 0 | 0 | 560 | 39 places | WLit PLAIN |
| MeshLambert | lit | mesh | map | both | normal, yes | yes | 0 | 01 | 324 | 40 places | WLit PLAIN (twice) |
| MeshLambert | lit | many + colour |  | front | opaque, yes | yes | 0 | 01 | 283 | 29 places | WLit PLAIN MANY |
| MeshLambert | lit | many |  | both | opaque, yes | yes | 0 | 01 | 162 | 40 places | WLit PLAIN MANY |
| MeshStandard | (none) | mesh |  | front | normal, yes | yes | 0 | 1 | 16594 | 41 places | WShiny K_PLAIN (raw _EnvK=0) |
| MeshStandard | (none) | mesh | flat | front | normal, yes | yes | 0 | 1 | 5146 | 40 places | WShiny K_PLAIN (raw _EnvK=0) |
| MeshStandard | (none) | mesh | env | front | opaque, yes | yes | 0 | 1 | 2788 | 40 places | WShiny K_PLAIN (raw _EnvK=0.9) |
| MeshStandard | (none) | mesh |  | front | opaque, yes | yes | 0 | 1 | 2460 | 40 places | WShiny K_PLAIN (raw _EnvK=0) |
| MeshStandard | (none) | mesh | vc | front | opaque, yes | yes | 0 | 1 | 246 | 40 places | WShiny K_PLAIN (raw _EnvK=0) |
| MeshStandard | (none) | mesh | flat | front | opaque, yes | yes | 0 | 1 | 4 | spells | WShiny K_PLAIN (raw _EnvK=0) |
| MeshStandard | cast | skin | vc, env | front | opaque, yes | yes | 0 | 1 | 2788 | 40 places | WCast (_EnvK=0.9) |
| MeshStandard | heartgem | mesh |  | front | opaque, yes | yes | 0 | 1 | 17220 | 40 places | WShiny K_HEART |
| MeshStandard | lit-rock | many | map | front | opaque, yes | yes | 0 | 1 | 2378 | 40 places | WLit K_ROCKS MANY |
| MeshStandard | lit | mesh | map | front | opaque, yes | yes | 0 | 1 | 2050 | 40 places | WShiny K_LIT |
| MeshStandard | lit | mesh |  | front | opaque, yes | yes | 0 | 1 | 744 | 21 places | WShiny K_LIT |
| MeshStandard | lit | mesh | flat | front | opaque, yes | yes | 0 | 1 | 240 | 20 places | WShiny K_LIT |
| Points | (none) | points | map | front | add, no | no | 19 | 01 | 162 | 40 places | WPoints |
| Points | (none) | points | vc | front | opaque, yes | yes | 0 | 01 | 2 | star map | WPoints |
| Shader | 0x4e759ded | mesh |  | both | add, no | no | 0 | 01 | 486 | 40 places | WAir K_AURORA |
| Shader | 0x61623189 | mesh |  | both | add, no | no | 18 | 01 | 9234 | 40 places | WAir K_BEAM |
| Shader | 0x738f7d28 | mesh |  | back | opaque, no | no | -10 | 01 | 162 | 40 places | WSky |
| Shader | 0x7a0e7726 | mesh |  | front | normal, yes | yes | 0 | 01 | 486 | 40 places | WWater |
| Shader | 0x7a0e7726 | mesh |  | both | normal, yes | yes | 2 | 01 | 162 | 40 places | WWater |
| Shader | 0x9042333a | mesh |  | front | normal, yes | no | 21 | 01 | 1296 | 40 places | WAir K_WISP |
| Shader | 0xa1dec167 | mesh |  | both | add, no | no | 17 | 01 | 162 | 40 places | WAir K_VEIL |
| Shader | 0xb2e8ce05 | mesh |  | front | normal, no | no | -5 | 01 | 162 | 40 places | WSea |
| Shader | 0x0a89bf8b | | | | | | | | | reed | WLantern |
| Shader | 0x85c404b6 | | | | | | | | | mist | WAir K_RACE |
| Shader | 0xc268f9ca | | | | | | | | | dusk | WAir K_DOME |
| Shader | 0x64c7c5de | points | | | | | | | | dusk, hush | WPoints (_Spark=2) |
| Shader | 0x1365aef5 | mesh |  | front | normal, no | no | 0 | 01 | 54 | star map | WAir K_NIGHT |
| Shader | 0xd05563cc | points |  | front | custom:201,205, no | no | 20 | 01 | 162 | 40 places | WPoints (_Spark=1) |
| Shader | 0xeedf9f55 | mesh |  | front | normal, no | no | 7 | 01 | 248 | 40 places | WAir K_FLAME (_FlameK=0.62 _FlameA=0.95) |
| Shader | 0x26e6392f | manygeo |  | both | opaque, yes | yes | 0 | 01 | 51945 | 41 places | WGrass |
| Shader | 0x38832d29 | mesh |  | front | normal, no | no | 6 | 01 | 248 | 40 places | WAir K_FLAME (_FlameK=1 _FlameA=0.9) |
| Sprite | (none) | sprite | map | front | add, no | no | 0 17 | 01 | 175092 | 41 places | WBasic (raw _Sprite=1) |
| Sprite | (none) | sprite | map | front | normal, no | yes | 0 | 01 | 25112 | 41 places | WBasic (raw _Sprite=1) |
| Sprite | (none) | sprite | map | front | normal, no | no | 0 21 | 01 | 7938 | 40 places | WBasic (raw _Sprite=1) |
| Sprite | (none) | sprite | map, no depth test | front | normal, yes | yes | 5 | 01 | 3240 | 40 places | WBasic (raw _Sprite=1) |

| Attribute | Shapes | On |
|---|---|---|
| aAH2i | 51945 | Shader |
| aCol3i | 51945 | Shader |
| aDat2 | 162 | Shader |
| aRoot3i | 51945 | Shader |
| aSoft4 | 868873 | MeshBasic, MeshLambert, MeshLambert:crust, MeshLambert:gloom, MeshLambert:lit, MeshStandard |
| color3 | 241977 | MeshBasic, MeshLambert, MeshLambert:gloom, MeshLambert:lit-ground-dust, MeshLambert:lit-ground-rock, MeshLambert:lit-ground-sand |
| color4 | 10774 | MeshLambert:cast, MeshLambert:casteye, MeshStandard:cast |
| normal3 | 2627981 | MeshBasic, MeshLambert, MeshLambert:crust, MeshLambert:gloom, MeshLambert:heartgem, MeshLambert:lit-ground-dust |
| normal4 | 10774 | MeshLambert:cast, MeshLambert:casteye, MeshStandard:cast |
| position3 | 2920294 | LineBasic, MeshBasic, MeshLambert, MeshLambert:cast, MeshLambert:casteye, MeshLambert:crust |
| skinIndex4 | 10774 | MeshLambert:cast, MeshLambert:casteye, MeshStandard:cast |
| skinWeight4 | 10774 | MeshLambert:cast, MeshLambert:casteye, MeshStandard:cast |
| uv2 | 1738019 | MeshBasic, MeshLambert, MeshLambert:crust, MeshLambert:gloom, MeshLambert:heartgem, MeshLambert:lit-rock |

| Hash | Uniforms |
|---|---|
| 0x1365aef5 |  |
| 0x26e6392f | fogDensity fogNear fogFar fogColor ambientLightColor lightProbe directionalLights directionalLightShadows directionalShadowMap directionalShadowMatrix spotLights spotLightShadows spotLightMap spotShadowMap spotLightMatrix pointLights pointLightShadows pointShadowMap pointShadowMatrix hemisphereLights rectAreaLights ltc_1 ltc_2 uW uGold uTone uTime uPlayer uLit uGlobal uLight uSeaFrom uSeaTo uSeaWave uSeasonOn |
| 0x38832d29 | c t l |
| 0x4e759ded | uT uK uSeed |
| 0x61623189 | uCol uT uA |
| 0x738f7d28 | uGlobal uTime uDim uSunK uSun aTop aHor bTop bHor |
| 0x7a0e7726 | fogDensity fogNear fogFar fogColor uR uTime uLit uGlobal |
| 0x9042333a | c d hot k op flash t wob |
| 0xa1dec167 | uTime |
| 0xb2e8ce05 | uGlobal uTime uDim aCol bCol aSh bSh |
| 0xd05563cc | uTex uScale |
| 0xeedf9f55 | c t l |

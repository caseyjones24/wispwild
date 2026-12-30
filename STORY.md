# The story of Wispwild

**The story is being rebuilt** (the owner: "are we there? the story needs to be perfect before we start"). The whole of the new one, approved, is in `docs/the-story.md`, the order of work in `docs/one-road-plan.md`, and who everybody is and how they talk in `docs/story-notes/people.md`. Built so far: the opening (`src/opening.js`), the fourteen pieces and Lark (`src/road.js`), Emberfall and Highwick. From Mistmere on the game still tells the older story below, and keeps the ending that is there until the new one is ready. Where the two disagree, the new one wins.

The words themselves are in `src/story.js`; people's favours are in `src/folk.js`.

## The road, as it is now

- The sun broke into **fourteen pieces**, one in each of the main places (`PIECES` in `road.js`). All of them are needed. Somebody has each one and lets go of it while you play. Nothing else counts toward the end: jobs pay motes and friends, never a piece.
- A piece is a moment, then you carry it home and it goes up into the lighthouse. The broken sun in the sky fills in a wedge for each.
- Four chapters: The Long Night (the home isles and the lands beside them), The Empty Ship (the four worlds Orrin's ship knows), The Broken Sun (whatever is still missing), Morning. The other twenty-two worlds are on the map from the second turn, for the curious.
- **Lark** lights the lamps along the paths. Nobody knows more than that yet, and no line may hint at it: read `docs/the-story.md` first. She keeps one hand in her pocket, she never eats, and she does not come through Sable's gate.
- One scene that stops play in each place, under a minute; everything else is said while you move (`ui.call`). Holding B passes over any scene.

## What it is about

**Light you keep goes dark. Light you give away comes back.**

Everything in the game is an example of it. He gives his last spark away and it comes back as Ember. Ordinary people keep a piece of the sun safe and hand it over to a stranger. The keeper of the sun would not let go of any, and lost everything. At the end he holds more power than any mage ever has, and the way to win is to give it back.

## The truth, in the order it happened

1. The sun had a **keeper**, a mage, who sent the morning out to every world each day. The keeper's rank was Sun Mage. There is only ever one.
2. The keeper measured the light and grew afraid that it would run out. So they sent a little less. Then none. They held on for so long that nothing was left of them but the holding on. That is **the Gloam**. It is not evil. It is frightened.
3. It reached out a hand to each world to take back the light there. **The Hush** was its hand on the home isles. The guardians are the old protectors of their worlds, with its dark in them.
4. **Orrin**, a wayfarer, sailed to the sun to ask it to stop. It would not. One thing can hold a sun, but nothing can hold a thousand pieces of it. So Orrin **broke the sun with a hammer** and threw the pieces to the far worlds, with whatever pages were to hand. That was the night everything went dark. Orrin sent the ship home empty, with the smallest piece aboard, and was shut in amber.
5. That night a **hedge mage** had come to mend **Sable's** roof. Sable's lantern would not catch. The hedge mage gave it the only spark they had, and fell asleep where they stood.
6. The spark burned for years. The night it went out it did not die. It sat down by the door and waited for him to wake. It is Ember.

## How the player learns it

| Chapter | Where | The question | The turn at the end |
| --- | --- | --- | --- |
| 1. The Long Night | The home isles, the Hush | Who put out the light? | The Hush was only a hand |
| 2. The Empty Ship | Cinderglass, Rimehollow, Clockroot, Tidewell | What happened to Orrin? | He broke the sun. And the thing in it thanks you for collecting the pieces |
| 3. The Broken Sun | Wherever a piece is still missing | What is up there? | It was somebody once |
| 4. Morning | The sun | Will he give it back? | He does |

- A chapter ends at home, with Sable. Home is where the story turns.
- Every world has one page by its heartstone once the heart is awake. Pages stand alone, because they can be found in any order within a chapter. Chapter 2: Orrin's log on the way there. Chapter 3: scorched notes from inside the sun. Chapter 4: the keeper's own daybook. Chapter 5: Orrin's letters to whoever comes next.
- A heart can be woken two ways: do its three tasks, or call out the guardian and beat it.

## The home isles

On each one somebody is holding on to something because they are afraid, and lets it go while you play. That is what wakes the isle, and nobody ever says so (`src/kin.js`).

- **Bram** has sat by Emberfall's last flame for years. **Wren** shut in the last of Mistmere's water. **Nell** tied up Galecrest's great bell so the dark would not hear. **Moss** has eleven lights in a jar and is not sharing.
- The dark did not put the light out, it carried it off: Moss wrote down which way. There is a hand pressed into the bed of Mistmere's lake, as long as a house. Nobody mentions it.
- When the Hush has put out every light, the people you have met send theirs.

## Juniper

A second, smaller story runs through the far countries, the lands joined to the home isles. Juniper was a young woman from Highwick who took the village's last ember out into the dark, because somebody else might need it more. You are always a little way behind her.

- **Highwick** (north of Emberfall): somebody passing through told them they would be safer with nothing lit, so they put their piece of the sun in the cellar under the turnips and never spoke of it. After the long night they give it to you. Agnes, her mother, says Juniper slipped out one night. That is not what happened, and she does not look at you when she says it.
- **The Lantern Sea** (east of Mistmere): she gave the ember to the Far Lamp. It burned nine nights and brought fifteen boats in. She went on west with no light at all. The letter from the lamp room says there is high ground where you can hear anybody, and she means to ask if anyone else is awake.
- **The Long Downs** (west of Galecrest): she stood on the hill and called for a day and a night. Marl was asleep with the good ear in the pillow. Her voice is still running about up there. When it is caught the horn sounds and people answer, too late for her to hear: she has gone south, where it is darkest, because if they cannot hear her she had better go and look.
- **Hollin End** (south of Duskmoor): she left something in every grate in the street, and then she had none. She is sitting by the well. Bram, Linnet, Wren, Nell and her mother come, and each has brought some of what she gave them. Nobody explains it.
- **Morrow Fair** (past Hushpeak): she has the job of lighting the big one, and asks somebody to hold the other end. "They will have seen that for MILES." "Who will, love?" "I don't know. Whoever is next."

Nobody says that this is the same thing Orrin did, or that you are doing it too.

## How people talk (the owner's rule)

The owner: "Every conversation is so awkward and doesn't make sense. It's barely English. That's not how people speak." Every line was rewritten after that. Keep to this:

- Write what a warm, funny person would really say out loud. Contractions, whole sentences, one thought leading to the next.
- Say what happened, who it happened to, and what the speaker wants. Somebody who skipped the last conversation should still follow this one. Name people instead of "she" or "it" the first time.
- Whoever asks for help says what the problem is, what they need, and enough about how. They do not hint in riddles.
- No clipped fragments ("Eleven in. Four out."), no proverbs, no lines that only make sense to the writer. If a joke needs explaining, cut it.
- American spelling and words ("Mom", "color", "around").
- Read it aloud. If you would not say it to a friend, rewrite it.

## Voices

- **Sable**: dry and kind, talks like a favorite aunt or uncle. Changes the subject to soup when things get heavy.
- **Orrin**: funny in writing, funnier when frightened. Always "they".
- **The Gloam**: polite. Never shouts, never threatens. Says "I", and means it.
- **The hero** never speaks. Others notice how he is.
- **Bram**: gentle, tired arms. **Wren**: brisk, everything is a trade. **Nell**: old, small, loud. **Moss**: counts things.
- Running joke: Sable told Orrin to take a hat.

## Never

- No prophecy, no chosen one. He was chosen by something he did.
- Never let the Gloam be a monster that is simply killed. It lets go.
- No line that explains what the player just saw.
- See also `DESIGN-NEVER.md`.

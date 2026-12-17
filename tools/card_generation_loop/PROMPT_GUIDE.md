# Card art prompt guide

Vocabulary for finishing the NarutoSaga card art set: what to tell Claude, and which prompt words the model understands.
See [CARD_LOOP.md](CARD_LOOP.md) for how the generation loop itself works.

## 1. Telling Claude what to do with a card

| You say | What happens |
|---|---|
| **"pick chidori B2"** | Crop that image to 25:19, install it in the game, and rebuild |
| **"crop tighter / looser"**, **"center on the hand / face / effect"** | Change the crop on a picked image |
| **"reroll rasengan"** | Same prompt, new seeds, 6 new images |
| **"variations of chidori B2"** | Keep that image's look and change it a little (img2img). Add **"subtle"** (denoise ~0.35) or **"strong"** (~0.6). |
| **"same style, new pose from B2"** | Use B2 as the style reference and make a new pose (IP-Adapter) |
| **"fix only the hand / face / background on B2"** | Repaint just that part and keep the rest (inpaint) |
| **"rewrite the scene for X: …"** | Change that card's prompt in `cards/card_prompts.json` and regenerate |
| **"more A shots" / "more B shots"** | A = upper-body close-up, B = wider action shot |
| **"apply to all cards: …"** | Change the shared prompt so every card is affected (her look, the negative prompt, or the style tags) |

## 2. Prompt words (Danbooru tags; NoobAI was trained on these)

**Framing:** how much of her is in the picture
- `portrait` < `upper body` < `cowboy shot` (cut at the thighs) < `full body`
- `close-up`, `extreme close-up` (an eye or a hand), `wide shot`

For card art, `upper body` and `cowboy shot` stay readable at small size.

**Camera angle**
- `from above`, `from below` (makes her look powerful), `from side`, `from behind`, `dutch angle` (tilted, dynamic)
- `foreshortening`: a hand or fist thrust toward the camera, good for attack cards
- `pov`: from the viewer's eyes

**Pose and action**
- `hand sign` / `hands together`: ninja hand seals
- `outstretched arm`, `reaching towards viewer`, `fighting stance`, `running`, `jumping`, `midair`, `kneeling`, `crossed arms`
- `motion lines`, `speed lines`: sense of motion

**Expression**
- `determined`, `serious`, `smirk`, `smile`, `angry`, `shouting`, `closed eyes`, `glaring`, `calm`
- `v-shaped eyebrows` gives a fierce look without full anger
- `light smile` is a softer version of smile

**Eyes**
- `glowing eyes`, `sharingan`, `byakugan`, `rinnegan`
- `slit pupils`, `ringed eyes`, `no pupils`
- Her look already includes red eyes, so a card that needs a different eye color must change that through its `eyes` setting in `card_prompts.json`.

**Effects**
- `electricity`, `lightning`, `fire`, `flame`, `water`, `wind`, `swirling`, `energy`, `aura`, `chakra`
- `glowing`, `sparks`, `particles`, `smoke`, `shockwave`, `impact`, `explosion`, `afterimage`
- `magic circle`, `light rays`
- Name a color with each effect, like `blue lightning` or `purple aura`. Otherwise the model picks the color.

**Lighting and mood**
- `dramatic lighting`, `backlighting`, `rim lighting` (a glowing outline that separates her from the background)
- `glowing light from hand`, `dark`, `night`, `sunset`, `high contrast`, `silhouette`

**Background:** simple backgrounds read better at card size
- `simple background`, `dark background`, `gradient background`, `abstract background`
- `forest`, `village`, `rooftop`, `battlefield`, `rain`, `full moon`
- `blurry background`, `depth of field`: keeps the focus on her

**Clones / multiple people**
- `multiple girls`, `clone`, `2girls`, `3girls`

## 3. Weighting and settings

- **`(tag:1.3)`**: stress a tag. Use 1.1–1.5; values above that tend to distort the image. Example: `(blue lightning:1.4)`.
- **Negative prompt**: things you don't want. Add per card through its `neg` setting, for example `"neg": "weapon, sword"`.
- **Seed**: the random starting point. "Same seed" keeps the composition, and "new seeds" gives you a reroll.
- **CFG**: how strictly the model follows the prompt. The default is 6. 4–5 is looser and more painterly, and 7–8 is stricter but can look harsh.
- **Denoise** (img2img only): how much it changes from the original. 0.3 is a touch-up, and 0.7 is nearly a new image.
- **LoRA strength**: how strongly the chibi character style applies. The default is 0.9. Lower it if she looks stiff or samey, and raise it if she stops looking like the character.

## 4. Tips for card art

- **One idea per card**: her plus one clear effect. Busy scenes turn to mush at card size.
- **Contrast**: a bright effect on a dark background, plus `rim lighting`.
- **Keep the main subject in the upper ~90%**, because the card frame hides the bottom edge.
- **Match the card type**: attack cards look best with `foreshortening` and `from below`, and skill/buff cards with an `aura`, `hand sign` and a calm expression.

A typical request mixing these could look like:
> "rasengan: reroll with `from below, foreshortening, (blue swirling chakra sphere:1.3) in outstretched hand, determined, dark background, rim lighting`"

Claude puts that into the card's prompt and regenerates it.

## Workflow to finish the set

1. Look through each card's `_compare.jpg` sheet in `D:\image_generation\outputs\12_card_batch\<category>\<card>\`.
2. Send picks in batches, like "chidori B2, rasengan A1, byakugan reroll more glowing".
3. Picked images get cropped to 1000×760 and installed into `NarutoSaga/images/card_portraits/<category>/<card>.png`.
4. Rebuild the mod with the game closed.

> Copies of the files that live in `D:\image_generation\` (where they actually run; ComfyUI, models and outputs are only there). Paths below are relative to that folder. If you edit a copy here, copy it back to `D:\image_generation\` before running.
> Prompt vocabulary and how to ask for changes: see [PROMPT_GUIDE.md](PROMPT_GUIDE.md).

# Card art batch loop

Generates **6 candidate images for every card that has no art yet**, using the **knkchibi LoRA**
and a prompt based on the Naruto jutsu each card is named after.

## Run it
1. Double-click **`run_card_batch.bat`** (it starts ComfyUI first if needed).
2. Leave it running. ~2.7 min per card -> ~3.2 hours for all 72 cards.
3. Close the window any time to stop. Run it again later: finished cards are skipped,
   half-finished cards continue where they stopped.

Only some cards: `run_card_batch.bat chidori kamui rasengan` (use the file names, not Chinese names).

## Where the images go
`outputs\12_card_batch\<category>\<card>\`
- `A1..A3_<seed>.png` — close-up / upper-body framing
- `B1..B3_<seed>.png` — wider action framing (cowboy shot)
- `_compare.jpg` — all 6 side by side with the card name and its Naruto reference
- `outputs\12_card_batch\_progress.log` — what ran, how long, GPU temperature

Pick one, tell Claude which (e.g. "chidori B2"), and it gets cropped to 1000x760 and put in the game.

## How it works (batch_cards.py)
- For each card in `cards\card_prompts.json`:
  prompt = quality tags + `knkchibi` + her character tags + framing + the card's `scene` + style tags.
- **Several images at once:** each GPU pass makes a *batch* of 3 images (one pass, one model load).
  2 passes x 3 = 6 per card. One GPU can't run two jobs in parallel; batching is the fast way.
- **Seeds** come from the card name, so re-running a card gives the same images.
  To get *new* images for a card, delete its folder (or change its seed by editing the prompt).
- Images are fetched straight from ComfyUI (PreviewImage), so they are **not** duplicated into
  `ComfyUI\output`.

## GPU safety
- Before every pass it reads the GPU temperature (`nvidia-smi`). At **78 C or more** it pauses
  until the GPU is back to **70 C**.
- 10 s rest between passes, 20 s between cards.
- In testing it ran at 55–60 C (RTX 3060, ~70 s per 3-image pass).
- Want it even gentler? Lower the power limit (admin PowerShell): `nvidia-smi -pl 130`
  (default 170 W; resets on reboot). Slightly slower, much cooler.

## Editing prompts — `cards\card_prompts.json`
```json
{"card": "general/chidori", "zh": "千鸟", "ref": "Chidori, chirping lightning blade",
 "scene": "crackling blue lightning in hand, electricity, sparks, charging forward, ...",
 "close": "portrait, close-up, face focus",      // optional: framing for the A images
 "wide":  "upper body, looking at viewer",        // optional: framing for the B images
 "eyes":  "(white eyes:1.4), byakugan",           // optional: replaces her red eyes
 "neg":   "extra things to avoid",                // optional
 "clones": true,                                   // optional: allow several copies of her
 "no_character": true}                            // optional: scene only - no girl/trigger/default framing (generate.py --no-character)
```
- Use danbooru-style tags. `(tag:1.3)` = stronger, `(tag:0.7)` = weaker.
- Use **jutsu/effect** words, not other characters' names (names make the model draw *them*).
- After editing a card, delete its output folder and re-run to regenerate it.

## Settings (top of batch_cards.py)
| Setting | Default | Meaning |
|---|---|---|
| `LORA_STRENGTH` | 0.9 | how strongly the knkchibi look is applied |
| `W, H` | 1216 x 928 | image size (close to the card's 25:19) |
| `STEPS`, `CFG` | 28, 6.0 | quality steps / prompt strictness |
| `BATCH` | 3 | images per GPU pass |
| `PASSES` | A close-up, B action | framings; add a third entry for 9 images per card |
| `TEMP_PAUSE`, `TEMP_RESUME` | 78, 70 | GPU temperature guard (C) |

## Known issues
- Effects the model doesn't know well (sand orbiting the body, etc.) may need the
  **sketch + img2img** trick — see `tools\sketch_sand_front.py` and README.md.
- Some images will have extra copies of her or odd hands; that's why there are 6 per card.

## Job queue (preferred since 2026-12-17)

One program drives the GPU; no AI agents, no AI image review.

- **Start:** double-click `run_queue.bat` (starts ComfyUI if needed). Keeps running and waits for new jobs.
- **Add work:** drop a JSON file into `jobs/pending/` (processed in filename order). Fields are documented at the top of `run_queue.py`; minimum is `card` + `scene`.
- **Per job:** one image at a time through the GPU gate in `generate.py` (one image on the GPU, pause at 72 C until 65 C, 15 s rest after each image) -> WD14 tagger check (`tools/tag_check.py`) -> keep if it passes, else move to `<card>/_rejected/` -> until 6 pass or 12 were made.
- **Result:** `<card folder>/_<prefix>_sheet.jpg` = passing images on top, rejected ones (with the tagger's reason) below. Job file moves to `jobs/done/`.
- **Progress:** `jobs/status.txt` (current job, GPU temp) and `jobs/queue.log`.
- **Tagger rules:** fails on 2girls / multiple_girls / 1boy / multiple_views / horns / blood / fishnets / nude / text / watermark, missing 1girl, or noise. Scene-only cards (`no_character`) forbid people instead. Per job: `extra_forbid`, `forbid`, `require`.
- **Reuse:** `existing` (file globs) tag-checks images already in the card folder first and counts the passing ones.

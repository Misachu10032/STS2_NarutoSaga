# Local anime image generation (ComfyUI + NoobAI-XL)

## Start
Double-click `start_comfyui.bat`. A console window opens, then the browser at http://127.0.0.1:8188.
Close the console window to stop it.

## What's here
| Path | What |
|---|---|
| `ComfyUI_windows_portable/` | ComfyUI v0.49.0 (self-contained Python + PyTorch, CUDA 13). Delete the folder to uninstall. |
| `ComfyUI_windows_portable/ComfyUI/models/checkpoints/` | Models. Currently `NoobAI-XL-v1.1.safetensors` (Illustrious-based anime SDXL). |
| `ComfyUI_windows_portable/ComfyUI/models/loras/` | Put LoRA files here (e.g. a character LoRA). |
| `ComfyUI_windows_portable/ComfyUI/output/` | Images made in the browser UI. |
| `generate.py` | Script: generates images through the running ComfyUI. |
| `outputs/` | All generated images, one numbered subfolder per experiment (default for new runs: `outputs/misc/`). Each subfolder has a `_compare.jpg` overview. |
| `ComfyUI_windows_portable_nvidia.7z` | The original download (2 GB). Safe to delete. |

## Generate from the command line (ComfyUI must be running)
```
ComfyUI_windows_portable\python_embeded\python.exe generate.py "holding kunai, fighting stance, night, forest" --n 4
```
Options: `--n` count, `--w/--h` size (default 1216x832), `--seed`, `--steps` (28), `--cfg` (5.5), `--out` folder, `--name` file prefix.
The character tags (chibi, red ribbon/headband/scarf/sash, black sleeveless top, fingerless gloves...) are added automatically;
edit `CHARACTER` / `NEGATIVE` at the top of `generate.py` to change them.

## Variations of an existing image
- **img2img** (same layout, repainted): `--init image.png --denoise 0.5` (0.3 subtle .. 0.8 loose).
- **IP-Adapter** (same style/colors, NEW pose — usually what you want):
  `--ref image.png --ref-weight 0.7` (0.6 light .. 1.0 strong; higher = blurrier/more painterly).
  `--ref-type "style transfer"` (default, look only) or `linear` (also copies content).
  Uses `models/ipadapter/noobIPAMARK1_mark1.safetensors` + `models/clip_vision/CLIP-ViT-bigG-14...`
  and the `custom_nodes/ComfyUI_IPAdapter_plus` nodes.
- `--negative "shield, weapon"` adds things to avoid.
- Emphasize a tag with `(sand vortex:1.3)`.

Example:
```
ComfyUI_windows_portable\python_embeded\python.exe generate.py "arms raised, casting spell, (swirling sand vortex:1.3), glowing runes" --negative "shield" --ref card.png --ref-weight 0.6 0.7 0.8 --n 3
```

## Character LoRA (knkchibi)
`models/loras/knkchibi-illustrious-epoch-07.safetensors` (copy of `lora/`). Trigger word `knkchibi` is added
automatically. Trained on 22 full-body white-background images, Illustrious base.
```
... generate.py "arms raised, casting spell, magic circle" --lora knkchibi-illustrious-epoch-07.safetensors --lora-strength 0.8
```
0.8–1.0 = most consistent character. Can combine with `--ref` (style) and `--init` (img2img).

## Prompt tips (Illustrious / NoobAI)
- Use danbooru-style tags separated by commas: `upper body, close-up, from side, dynamic angle, glowing, fire, lightning`.
- Good SDXL sizes: 1216x832 (landscape, close to card art), 832x1216 (portrait), 1024x1024.
- About 21 s per image on the RTX 3060.

## Other models
WAI-Illustrious (Civitai) needs a Civitai login to download. Download it in the browser and drop the
`.safetensors` into `models/checkpoints/`, then change `CHECKPOINT` in `generate.py` (or pick it in the UI).

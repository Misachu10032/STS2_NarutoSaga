r"""Generate card-art candidates for every card in cards/card_prompts.json, using the knkchibi LoRA.

Run (ComfyUI must already be running - start_comfyui.bat):
  ComfyUI_windows_portable\python_embeded\python.exe batch_cards.py            # all cards
  ComfyUI_windows_portable\python_embeded\python.exe batch_cards.py chidori kamui   # only these
See CARD_LOOP.md.
"""
import json, os, subprocess, sys, time, urllib.request, zlib
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))  # embedded python ignores the script dir
sys.stdout.reconfigure(encoding="utf-8", errors="replace")      # Chinese card names in the console
import tools.card_generation_loop.generate as generate
from tools.card_generation_loop.generate import SERVER, QUALITY, CHARACTER, NEGATIVE, workflow, add_lora, call

ROOT = os.path.dirname(os.path.abspath(__file__))
PROMPTS = os.path.join(ROOT, "cards", "card_prompts.json")
OUT = os.path.join(ROOT, "outputs", "12_card_batch")

# ---- settings -------------------------------------------------------------
LORA, LORA_STRENGTH, TRIGGER = "knkchibi-illustrious-epoch-07.safetensors", 0.9, "knkchibi"
W, H = 1216, 928          # close to the 25:19 card window
STEPS, CFG = 28, 6.0
BATCH = 3                 # images per GPU pass (3 fits easily in 12 GB)
PASSES = [                # 2 passes x 3 = 6 images per card, different framing
    ("A", "upper body, close-up, dynamic angle"),
    ("B", "cowboy shot, dynamic pose, action"),
]
STYLE = "detailed effects, dynamic lighting, vibrant colors, anime coloring"
EXTRA_NEG = "text, speech bubble, logo, frame, border"

# ---- GPU safety -----------------------------------------------------------
TEMP_PAUSE, TEMP_RESUME = 78, 70   # pause at >= 78 C until back down to 70 C
REST_BETWEEN_PASSES = 10           # seconds of idle between GPU passes
REST_BETWEEN_CARDS = 20


def log(msg):
    line = time.strftime("%H:%M:%S ") + msg
    print(line, flush=True)
    with open(os.path.join(OUT, "_progress.log"), "a", encoding="utf-8") as f:
        f.write(line + "\n")


def gpu_temp():
    try:
        out = subprocess.run(["nvidia-smi", "--query-gpu=temperature.gpu", "--format=csv,noheader,nounits"],
                             capture_output=True, text=True, timeout=10).stdout
        return int(out.strip().splitlines()[0])
    except Exception:
        return None


def cool_down():
    t = gpu_temp()
    if t is not None and t >= TEMP_PAUSE:
        log(f"  GPU {t} C - cooling down")
        while (t := gpu_temp()) is not None and t > TEMP_RESUME:
            time.sleep(15)
        log(f"  GPU {t} C - resuming")


def run_pass(prompt, neg, seed):
    generate.NEGATIVE = neg  # workflow() reads this global
    wf = workflow(prompt, W, H, seed, STEPS, CFG, batch=BATCH)
    add_lora(wf, LORA, LORA_STRENGTH)
    wf["9"] = {"class_type": "PreviewImage", "inputs": {"images": ["8", 0]}}  # don't duplicate into ComfyUI/output
    pid = call("/prompt", {"prompt": wf})["prompt_id"]
    while True:
        hist = call(f"/history/{pid}")
        if pid in hist:
            break
        time.sleep(1)
    status = hist[pid].get("status", {})
    if status.get("status_str") == "error":
        raise RuntimeError(json.dumps(status.get("messages", []))[:500])
    imgs = []
    for node in hist[pid]["outputs"].values():
        for im in node.get("images", []):
            q = f"/view?filename={im['filename']}&subfolder={im['subfolder']}&type={im['type']}"
            imgs.append(urllib.request.urlopen(SERVER + q).read())
    return imgs


def contact_sheet(folder, title):
    from PIL import Image, ImageDraw, ImageFont  # PIL ships with ComfyUI
    files = sorted(f for f in os.listdir(folder) if f.endswith(".png"))
    if not files:
        return
    tw, th = 400, 305
    sheet = Image.new("RGB", (tw * 3, th * 2 + 30), (30, 30, 30))
    d = ImageDraw.Draw(sheet)
    try:
        font = ImageFont.truetype("msyh.ttc", 20)
    except OSError:
        font = ImageFont.load_default()
    d.text((6, 4), title, fill="white", font=font)
    for i, f in enumerate(files[:6]):
        im = Image.open(os.path.join(folder, f)).convert("RGB").resize((tw, th))
        x, y = (i % 3) * tw, 30 + (i // 3) * th
        sheet.paste(im, (x, y))
        d.text((x + 4, y + 2), f[:-4], fill="yellow", font=font)
    sheet.save(os.path.join(folder, "_compare.jpg"), quality=85)


def main():
    os.makedirs(OUT, exist_ok=True)
    cards = json.load(open(PROMPTS, encoding="utf-8"))["cards"]
    only = sys.argv[1:]
    if only:
        cards = [c for c in cards if c["card"].split("/")[1] in only]
    try:
        call("/system_stats")
    except Exception:
        sys.exit("ComfyUI is not running - start it with start_comfyui.bat first.")
    log(f"=== batch start: {len(cards)} cards, {len(PASSES) * BATCH} images each ===")
    t_all = time.time()
    for n, c in enumerate(cards, 1):
        folder = os.path.join(OUT, c["card"])
        os.makedirs(folder, exist_ok=True)
        have = [f for f in os.listdir(folder) if f.endswith(".png")]
        if len(have) >= len(PASSES) * BATCH:
            log(f"[{n}/{len(cards)}] {c['card']} - done already, skipping")
            continue
        log(f"[{n}/{len(cards)}] {c['card']} {c['zh']} ({c['ref']})")
        character = CHARACTER
        if c.get("clones"):
            character = character.replace("1girl, solo", "multiple girls, clones, identical twins")
        if c.get("eyes"):  # eye jutsu that aren't red (byakugan, rinnegan...): replace her red eyes
            character = character.replace("red eyes", c["eyes"])
        base_seed = zlib.crc32(c["card"].encode()) % 1_000_000  # same card -> same seeds on re-runs
        t_card = time.time()
        for pi, (tag, frame) in enumerate(PASSES):
            if any(f.startswith(tag) for f in have):
                continue  # this pass finished in an earlier run
            if c.get("no_character"):  # scene-only card art: no girl, no trigger, no default framing
                frame = c.get("close" if tag == "A" else "wide")
                prompt = f"{QUALITY}, {frame + ', ' if frame else ''}{c['scene']}, {STYLE}"
            else:
                frame = c.get("close" if tag == "A" else "wide", frame)
                prompt = f"{QUALITY}, {TRIGGER}, {character}, {frame}, {c['scene']}, {STYLE}"
            neg = f"{NEGATIVE}, {EXTRA_NEG}" + (f", {c['neg']}" if c.get("neg") else "") \
                  + (", red eyes, red pupils" if c.get("eyes") else "")
            cool_down()
            seed = base_seed + pi * 100
            t0 = time.time()
            try:
                imgs = run_pass(prompt, neg, seed)
            except Exception as e:
                log(f"  pass {tag} FAILED: {e}")
                continue
            for i, data in enumerate(imgs):
                with open(os.path.join(folder, f"{tag}{i + 1}_{seed}.png"), "wb") as f:
                    f.write(data)
            log(f"  pass {tag}: {len(imgs)} images in {time.time() - t0:.0f}s (GPU {gpu_temp()} C)")
            time.sleep(REST_BETWEEN_PASSES)
        contact_sheet(folder, f"{c['card']}  {c['zh']}  -  {c['ref']}")
        log(f"  card done in {time.time() - t_card:.0f}s")
        time.sleep(REST_BETWEEN_CARDS)
    log(f"=== batch finished in {(time.time() - t_all) / 60:.0f} min ===")


if __name__ == "__main__":
    main()

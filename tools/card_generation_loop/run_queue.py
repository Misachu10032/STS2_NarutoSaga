r"""Card-art job queue: one program drives the GPU, works through job files, auto-checks every image.

    python run_queue.py           # run forever: process jobs, then wait for new ones
    python run_queue.py --once    # stop when jobs/pending is empty

Jobs are JSON files in jobs/pending/ (processed in filename order, e.g. 010_bite_me.json).
For each job: generate one image at a time (through generate.py's GPU gate: one image on the GPU,
pause at 72 C, rest after every image) -> tag it with the WD14 tagger (tools/tag_check.py) ->
keep it if it passes, move it to <card>/_rejected/ if not -> until `keep` images pass or `max_tries`
images were made. Then it writes <card>/_<prefix>_sheet.jpg (passing images + rejected strip with
reasons) and moves the job to jobs/done/. Progress is saved in the job file, so a crash or restart
continues where it stopped.

Job fields (only "card" and "scene" are required):
  card            "rampage/bite_me"  (output folder outputs/12_card_batch/<card>)
  prefix          file-name prefix of the new images (default "Q")
  scene           prompt text after the quality tags and the character tags
  negative        extra negative tags
  no_character    true = scene only (no girl, no trigger word); default false
  eyes            replaces "red eyes" in the character tags (and blocks red eyes)
  init            img2img start image (path relative to D:\image_generation, or absolute)
  denoise         list, cycled per image (img2img only), default [0.55]
  mask            with init: mask image, WHITE = repaint, BLACK = keep pixel-exact (inpaint/outpaint).
                  Outpaint/new content: denoise [1.0]; edits guided by the init: 0.5-0.8.
  paste_back      with mask: copy the black area back from the init (default true)
  ref             IP-Adapter style reference image; ref_weight list (default [0.6]); ref_type
  lora_strength   number, or null for no LoRA (default 0.9)
  seed, w, h, steps, cfg     defaults: crc of card, 1216, 928, 28, 6.0
  keep            how many passing images to collect (default 6)
  max_tries       how many new images at most (default 12)
  existing        list of file globs in the card folder to tag-check first and count if they pass
  extra_forbid    comma list of tags that must not appear (added to the defaults)
  forbid/require  replace the default tag lists entirely
  note            free text for humans
"""
import argparse
import glob
import json
import os
import shutil
import sys
import time
import urllib.request
import uuid
import zlib

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
sys.path.insert(0, os.path.join(HERE, "tools"))
sys.stdout.reconfigure(encoding="utf-8")

import generate as G  # noqa: E402
import tag_check as T  # noqa: E402
from PIL import Image, ImageDraw, ImageFont  # noqa: E402

JOBS = os.path.join(HERE, "jobs")
PENDING, DONE = os.path.join(JOBS, "pending"), os.path.join(JOBS, "done")
LOG, STATUS = os.path.join(JOBS, "queue.log"), os.path.join(JOBS, "status.txt")
OUT_ROOT = os.path.join(HERE, "outputs", "12_card_batch")
BASE_NEG = G.NEGATIVE
EXTRA_NEG = "text, speech bubble, logo, frame, border"
LORA = "knkchibi-illustrious-epoch-07.safetensors"
TRIGGER = "knkchibi"
FONT = "C:/Windows/Fonts/msyh.ttc"


def log(msg):
    line = time.strftime("%H:%M:%S ") + msg
    print(line, flush=True)
    with open(LOG, "a", encoding="utf-8") as f:
        f.write(line + "\n")


def status(text):
    with open(STATUS, "w", encoding="utf-8") as f:
        f.write(time.strftime("%Y-%m-%d %H:%M:%S\n") + text + "\n")


def save_job(path, job):
    tmp = path + ".tmp"
    with open(tmp, "w", encoding="utf-8") as f:
        json.dump(job, f, ensure_ascii=False, indent=1)
    os.replace(tmp, path)


def wait_server():
    while True:
        try:
            G.call("/queue")
            return
        except Exception:
            status("waiting for ComfyUI at " + G.SERVER)
            time.sleep(10)


def abspath(p):
    return p if os.path.isabs(p) else os.path.join(HERE, p)


def build_prompts(job):
    neg = f"{BASE_NEG}, {EXTRA_NEG}"
    if job.get("negative"):
        neg += ", " + job["negative"]
    if job.get("no_character"):
        return f"{G.QUALITY}, {job['scene']}", neg
    character = G.CHARACTER
    if job.get("eyes"):
        character = character.replace("red eyes", job["eyes"])
        neg += ", red eyes, red pupils"
    trig = TRIGGER + ", " if job.get("lora_strength", 0.9) else ""
    return f"{G.QUALITY}, {trig}{character}, {job['scene']}", neg


def generate_one(job, prompt, neg, init_name, ref_name, i, seed, out_dir, mask_name=None):
    dn_list = job.get("denoise", [0.55])
    rw_list = job.get("ref_weight", [0.6])
    dn = dn_list[i % len(dn_list)] if init_name else 1.0
    rw = rw_list[i % len(rw_list)]
    ls = job.get("lora_strength", 0.9)
    G.NEGATIVE = neg  # workflow() reads the module-level NEGATIVE
    wf = G.workflow(prompt, job.get("w", 1216), job.get("h", 928), seed, job.get("steps", 28),
                    job.get("cfg", 6.0), init_name, dn)
    if ls:
        G.add_lora(wf, LORA, ls)
    if ref_name:
        G.add_ipadapter(wf, ref_name, rw, job.get("ref_type", "style transfer"))
    if mask_name and init_name:  # last, so Differential Diffusion wraps the LoRA/IP-Adapter model
        G.add_mask(wf, mask_name, job.get("w", 1216), job.get("h", 928), job.get("paste_back", True))
    with G.GpuGate():
        t0 = time.time()
        pid = G.call("/prompt", {"prompt": wf, "client_id": str(uuid.uuid4())})["prompt_id"]
        while True:
            hist = G.call(f"/history/{pid}")
            if pid in hist:
                break
            if time.time() - t0 > 900:
                raise RuntimeError("ComfyUI did not finish within 15 min")
            time.sleep(1)
    st = hist[pid].get("status", {})
    if st.get("status_str") == "error":
        raise RuntimeError("ComfyUI error: " + json.dumps(st.get("messages", []))[:300])
    tag = (f"_d{int(dn * 100)}" if init_name else "") + (f"_r{int(rw * 100)}" if ref_name else "") \
        + (f"_l{int(ls * 100)}" if ls else "")
    for node in hist[pid]["outputs"].values():
        for im in node.get("images", []):
            q = f"/view?filename={im['filename']}&subfolder={im['subfolder']}&type={im['type']}"
            fn = os.path.join(out_dir, f"{job.get('prefix', 'Q')}{tag}_{seed}.png")
            with open(fn, "wb") as f:
                f.write(urllib.request.urlopen(G.SERVER + q).read())
            return fn, time.time() - t0
    raise RuntimeError("no image in ComfyUI output")


def font(size):
    try:
        return ImageFont.truetype(FONT, size)
    except OSError:
        return ImageFont.load_default()


def contact_sheet(job, out_dir, state):
    passed = [p for p in state["passed"] if os.path.exists(os.path.join(out_dir, p))]
    rejected = [r for r in state["rejected"] if os.path.exists(r["path"])]
    tw, th = 400, 305
    rw_, rh = 200, 152
    cols = 3
    rows = max(1, (len(passed) + cols - 1) // cols)
    rcols = 6
    rrows = (len(rejected) + rcols - 1) // rcols
    W = cols * tw
    H = 50 + rows * (th + 26) + (40 + rrows * (rh + 34) if rejected else 0)
    sheet = Image.new("RGB", (W, H), (24, 24, 28))
    d = ImageDraw.Draw(sheet)
    f_big, f_small, f_tiny = font(22), font(16), font(12)
    d.text((8, 10), f"{job['card']}  -  {job.get('prefix', 'Q')}  -  {len(passed)} passed / "
                    f"{state['tries']} made  {job.get('note', '')}"[:110], fill=(255, 255, 255), font=f_big)
    for k, p in enumerate(passed):
        x, y = (k % cols) * tw, 50 + (k // cols) * (th + 26)
        sheet.paste(Image.open(os.path.join(out_dir, p)).convert("RGB").resize((tw, th)), (x, y))
        d.text((x + 4, y + th + 3), p, fill=(255, 230, 120), font=f_small)
    if rejected:
        y0 = 50 + rows * (th + 26) + 8
        d.text((8, y0), "rejected by the tagger:", fill=(255, 120, 120), font=f_small)
        for k, r in enumerate(rejected):
            x, y = (k % rcols) * rw_, y0 + 30 + (k // rcols) * (rh + 34)
            sheet.paste(Image.open(r["path"]).convert("RGB").resize((rw_, rh)), (x, y))
            d.text((x + 2, y + rh + 1), os.path.basename(r["path"])[:30], fill=(200, 200, 200), font=f_tiny)
            d.text((x + 2, y + rh + 16), "; ".join(r["reasons"])[:34], fill=(255, 140, 140), font=f_tiny)
    path = os.path.join(out_dir, f"_{job.get('prefix', 'Q')}_sheet.jpg")
    sheet.save(path, quality=90)
    return path


def run_job(path, model):
    job = json.load(open(path, encoding="utf-8"))
    card = job["card"]
    out_dir = os.path.join(OUT_ROOT, card)
    rej_dir = os.path.join(out_dir, "_rejected")
    os.makedirs(rej_dir, exist_ok=True)
    keep, max_tries = job.get("keep", 6), job.get("max_tries", 12)
    forbid, require = T.rules(job.get("no_character", False), job.get("forbid"),
                              job.get("extra_forbid", ""), job.get("require"))
    state = job.setdefault("state", {"tries": 0, "passed": [], "rejected": [], "existing_done": False})
    name = os.path.basename(path)

    if not state["existing_done"]:  # reuse images made earlier (e.g. by stopped agents)
        for pat in job.get("existing", []):
            for f in sorted(glob.glob(os.path.join(out_dir, pat))):
                b = os.path.basename(f)
                if b.startswith("_") or b in state["passed"] or len(state["passed"]) >= keep:
                    continue
                r = T.check(model, f, forbid, require, job.get("thresh", T.THRESH))
                if r["status"] == "PASS":
                    state["passed"].append(b)
                else:
                    state["rejected"].append({"path": f, "reasons": r["reasons"]})
        state["existing_done"] = True
        save_job(path, job)
        log(f"{name}: {len(state['passed'])} existing image(s) passed")

    prompt, neg = build_prompts(job)
    init_name = G.upload(abspath(job["init"])) if job.get("init") else None
    ref_name = G.upload(abspath(job["ref"])) if job.get("ref") else None
    mask_name = G.upload(abspath(job["mask"])) if job.get("mask") else None
    seed0 = job.get("seed", zlib.crc32(card.encode()) % 1_000_000 + 500_000)
    while len(state["passed"]) < keep and state["tries"] < max_tries:
        i = state["tries"]
        status(f"job {name} ({card}): passed {len(state['passed'])}/{keep}, image {i + 1}/{max_tries}, "
               f"GPU {G.gpu_temp()} C")
        wait_server()
        try:
            fn, secs = generate_one(job, prompt, neg, init_name, ref_name, i, seed0 + i, out_dir, mask_name)
        except Exception as e:  # server restart etc.: log, back off, retry the same image
            log(f"{name}: generation failed ({e}); retrying in 30 s")
            time.sleep(30)
            init_name = G.upload(abspath(job["init"])) if job.get("init") else None
            ref_name = G.upload(abspath(job["ref"])) if job.get("ref") else None
            mask_name = G.upload(abspath(job["mask"])) if job.get("mask") else None
            continue
        state["tries"] += 1
        r = T.check(model, fn, forbid, require, job.get("thresh", T.THRESH))
        if r["status"] == "PASS":
            state["passed"].append(os.path.basename(fn))
            log(f"{name}: PASS {os.path.basename(fn)} ({secs:.0f}s, GPU {G.gpu_temp()} C)")
        else:
            dst = os.path.join(rej_dir, os.path.basename(fn))
            shutil.move(fn, dst)
            state["rejected"].append({"path": dst, "reasons": r["reasons"]})
            log(f"{name}: reject {os.path.basename(fn)} - {'; '.join(r['reasons'])}")
        save_job(path, job)

    sheet = contact_sheet(job, out_dir, state)
    job["result"] = {"passed": len(state["passed"]), "made": state["tries"], "sheet": sheet,
                     "finished": time.strftime("%Y-%m-%d %H:%M:%S")}
    save_job(path, job)
    shutil.move(path, os.path.join(DONE, name))
    log(f"{name}: DONE {len(state['passed'])}/{keep} passed, {state['tries']} made -> {sheet}")


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--once", action="store_true", help="exit when no jobs are left")
    a = ap.parse_args()
    for d in (PENDING, DONE):
        os.makedirs(d, exist_ok=True)
    model = T.load()
    log("queue started")
    while True:
        jobs = sorted(glob.glob(os.path.join(PENDING, "*.json")))
        if not jobs:
            if a.once:
                status("idle - queue empty")
                log("queue empty, exiting")
                return
            status("idle - waiting for jobs in jobs/pending")
            time.sleep(15)
            continue
        try:
            run_job(jobs[0], model)
        except Exception as e:  # a broken job must not stop the queue
            bad = jobs[0] + ".error"
            os.replace(jobs[0], bad)
            log(f"{os.path.basename(jobs[0])}: FAILED ({e}) - renamed to .error")


if __name__ == "__main__":
    main()

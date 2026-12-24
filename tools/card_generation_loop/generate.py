"""Generate images through a running ComfyUI (http://127.0.0.1:8188).

Usage (run with ComfyUI's embedded python or any python 3):
  python generate.py "extra prompt tags" [--n 4] [--w 1216 --h 832] [--seed 123] [--out test_outputs]

The character tags below are always prepended, so you only describe the scene/action.
"""
import argparse, json, os, random, time, urllib.request, uuid

SERVER = "http://127.0.0.1:8188"
CHECKPOINT = "NoobAI-XL-v1.1.safetensors"

QUALITY = "masterpiece, best quality, newest, absurdres, highres"
CHARACTER = ("1girl, solo, chibi, cute, small, black hair, red hair streaks, red hair ribbon, red headband, "
             "red eyes, red scarf, black sleeveless top, red sash, black shorts, "
             "black fingerless gloves, ninja")
NEGATIVE = ("worst quality, low quality, lowres, bad anatomy, bad hands, extra fingers, "
            "missing fingers, jpeg artifacts, signature, watermark, text, logo, blurry, "
            "old, early, nsfw, cleavage, large breasts, medium breasts, mature female, "
            "curvy, thick thighs, ass, ass focus, fishnets, revealing clothes")


def workflow(prompt, w, h, seed, steps, cfg, init=None, denoise=1.0, batch=1):
    wf = {
        "4": {"class_type": "CheckpointLoaderSimple", "inputs": {"ckpt_name": CHECKPOINT}},
        "5": {"class_type": "EmptyLatentImage", "inputs": {"width": w, "height": h, "batch_size": batch}},
        "6": {"class_type": "CLIPTextEncode", "inputs": {"text": prompt, "clip": ["4", 1]}},
        "7": {"class_type": "CLIPTextEncode", "inputs": {"text": NEGATIVE, "clip": ["4", 1]}},
        "3": {"class_type": "KSampler", "inputs": {
            "seed": seed, "steps": steps, "cfg": cfg, "sampler_name": "euler_ancestral",
            "scheduler": "normal", "denoise": denoise, "model": ["4", 0],
            "positive": ["6", 0], "negative": ["7", 0], "latent_image": ["5", 0]}},
        "8": {"class_type": "VAEDecode", "inputs": {"samples": ["3", 0], "vae": ["4", 2]}},
        "9": {"class_type": "SaveImage", "inputs": {"filename_prefix": "api", "images": ["8", 0]}},
    }
    if init:  # img2img: start from an uploaded image instead of noise
        wf["10"] = {"class_type": "LoadImage", "inputs": {"image": init}}
        wf["11"] = {"class_type": "ImageScale", "inputs": {"image": ["10", 0], "upscale_method": "lanczos",
                                                           "width": w, "height": h, "crop": "center"}}
        wf["5"] = {"class_type": "VAEEncode", "inputs": {"pixels": ["11", 0], "vae": ["4", 2]}}
    return wf


def add_mask(wf, mask, w, h, paste_back=True):
    """Masked img2img / inpaint / outpaint. Needs an init image.
    `mask` = uploaded image name; WHITE = repaint, BLACK = keep (grey/blurred edges = soft blend).
    Only the white area is sampled (SetLatentNoiseMask + Differential Diffusion for soft edges), and with
    paste_back the black area is copied back pixel-exact from the init after decoding.
    For outpainting use denoise 1.0 so the new area is drawn from scratch (it still sees the kept area)."""
    wf["40"] = {"class_type": "LoadImage", "inputs": {"image": mask}}
    wf["41"] = {"class_type": "ImageScale", "inputs": {"image": ["40", 0], "upscale_method": "bilinear",
                                                       "width": w, "height": h, "crop": "center"}}
    wf["42"] = {"class_type": "ImageToMask", "inputs": {"image": ["41", 0], "channel": "red"}}
    wf["43"] = {"class_type": "SetLatentNoiseMask", "inputs": {"samples": wf["3"]["inputs"]["latent_image"],
                                                               "mask": ["42", 0]}}
    wf["3"]["inputs"]["latent_image"] = ["43", 0]
    wf["44"] = {"class_type": "DifferentialDiffusion", "inputs": {"model": wf["3"]["inputs"]["model"]}}
    wf["3"]["inputs"]["model"] = ["44", 0]
    if paste_back:
        wf["45"] = {"class_type": "ImageCompositeMasked", "inputs": {
            "destination": ["11", 0], "source": ["8", 0], "x": 0, "y": 0, "resize_source": False,
            "mask": ["42", 0]}}
        wf["9"]["inputs"]["images"] = ["45", 0]
    return wf


IPA_FILE = "noobIPAMARK1_mark1.safetensors"
CLIP_VISION = "CLIP-ViT-bigG-14-laion2B-39B-b160k.safetensors"


def add_ipadapter(wf, ref, weight, weight_type):
    """IP-Adapter: use `ref` (uploaded name) as a style/content reference instead of a starting image."""
    wf["20"] = {"class_type": "IPAdapterModelLoader", "inputs": {"ipadapter_file": IPA_FILE}}
    wf["21"] = {"class_type": "CLIPVisionLoader", "inputs": {"clip_name": CLIP_VISION}}
    wf["22"] = {"class_type": "LoadImage", "inputs": {"image": ref}}
    wf["23"] = {"class_type": "IPAdapterAdvanced", "inputs": {
        "model": wf["3"]["inputs"]["model"], "ipadapter": ["20", 0], "image": ["22", 0], "clip_vision": ["21", 0],
        "weight": weight, "weight_type": weight_type, "combine_embeds": "concat",
        "start_at": 0.0, "end_at": 1.0, "embeds_scaling": "V only"}}
    wf["3"]["inputs"]["model"] = ["23", 0]
    return wf


def add_lora(wf, lora, strength):
    """Insert a LoRA between the checkpoint and everything that uses its model/clip."""
    wf["30"] = {"class_type": "LoraLoader", "inputs": {
        "model": ["4", 0], "clip": ["4", 1], "lora_name": lora,
        "strength_model": strength, "strength_clip": strength}}
    wf["6"]["inputs"]["clip"] = ["30", 1]
    wf["7"]["inputs"]["clip"] = ["30", 1]
    wf["3"]["inputs"]["model"] = ["30", 0]
    return wf


def upload(path):
    """Upload a local image to ComfyUI's input folder; returns the name to use in LoadImage."""
    bnd = uuid.uuid4().hex
    name = os.path.basename(path)
    body = (f"--{bnd}\r\nContent-Disposition: form-data; name=\"image\"; filename=\"{name}\"\r\n"
            f"Content-Type: image/png\r\n\r\n").encode() + open(path, "rb").read() + \
           f"\r\n--{bnd}\r\nContent-Disposition: form-data; name=\"overwrite\"\r\n\r\ntrue\r\n--{bnd}--\r\n".encode()
    req = urllib.request.Request(SERVER + "/upload/image", data=body,
                                 headers={"Content-Type": f"multipart/form-data; boundary={bnd}"})
    return json.loads(urllib.request.urlopen(req).read())["name"]


def call(path, data=None):
    req = urllib.request.Request(SERVER + path, data=json.dumps(data).encode() if data else None,
                                 headers={"Content-Type": "application/json"})
    return json.loads(urllib.request.urlopen(req).read())


# --- shared GPU gate -------------------------------------------------------------
# Every generate.py process (any agent, any terminal) goes through this before each image:
# only ONE image is on the GPU at a time, the GPU must be cool enough before it starts,
# and it rests after every image. Added after the PC shut down from overheating when
# many agents kept the ComfyUI queue full nonstop.
GPU_LOCK = os.path.join(os.path.dirname(os.path.abspath(__file__)), ".gpu.lock")
TEMP_PAUSE = 72      # do not start a new image at/above this (C)
TEMP_RESUME = 65     # once paused, wait until the GPU is back down to this (C)
COOLDOWN = 15        # seconds of rest after every image
STALE_LOCK = 600     # a lock older than this (crashed process) is taken over


def gpu_temp():
    try:
        out = os.popen("nvidia-smi --query-gpu=temperature.gpu --format=csv,noheader").read()
        return int(out.strip().splitlines()[0])
    except Exception:
        return None


class GpuGate:
    def __enter__(self):
        while True:  # 1. one image at a time across all processes
            try:
                fd = os.open(GPU_LOCK, os.O_CREAT | os.O_EXCL | os.O_WRONLY)
                os.write(fd, f"{os.getpid()} {time.time()}".encode())
                os.close(fd)
                break
            except FileExistsError:
                try:
                    if time.time() - os.path.getmtime(GPU_LOCK) > STALE_LOCK:
                        os.remove(GPU_LOCK)
                        continue
                except OSError:
                    pass
                time.sleep(2)
        t = gpu_temp()  # 2. wait until cool
        if t is not None and t >= TEMP_PAUSE:
            print(f"  GPU {t} C - cooling down to {TEMP_RESUME} C", flush=True)
            while t is not None and t > TEMP_RESUME:
                time.sleep(15)
                t = gpu_temp()
        return self

    def __exit__(self, *exc):
        time.sleep(COOLDOWN)  # 3. rest, still holding the lock so nobody else starts
        try:
            os.remove(GPU_LOCK)
        except OSError:
            pass
        return False


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("scene", nargs="?", default="looking at viewer, simple background")
    ap.add_argument("--n", type=int, default=1)
    ap.add_argument("--w", type=int, default=1216)
    ap.add_argument("--h", type=int, default=832)
    ap.add_argument("--seed", type=int, default=None)
    ap.add_argument("--steps", type=int, default=28)
    ap.add_argument("--cfg", type=float, default=5.5)
    ap.add_argument("--out", default=os.path.join(os.path.dirname(os.path.abspath(__file__)), "outputs", "misc"))
    ap.add_argument("--name", default="img")
    ap.add_argument("--init", help="img2img: start from this image file")
    ap.add_argument("--denoise", type=float, nargs="+", default=[0.55],
                    help="img2img strength (0.3 subtle .. 0.8 loose). Several values cycle per image.")
    ap.add_argument("--mask", help="with --init: white = repaint, black = keep (inpaint/outpaint)")
    ap.add_argument("--ref", help="IP-Adapter: copy the style/look of this image (pose stays free)")
    ap.add_argument("--ref-weight", type=float, nargs="+", default=[0.8],
                    help="IP-Adapter strength (0.5 light .. 1.0 strong). Several values cycle per image.")
    ap.add_argument("--ref-type", default="style transfer",
                    help="IP-Adapter weight_type: 'style transfer' (look only), 'linear' (look + content), "
                         "'strong style transfer', 'composition'")
    ap.add_argument("--negative", default="", help="extra negative tags")
    ap.add_argument("--lora", help="LoRA file name in models/loras, e.g. knkchibi-illustrious-epoch-07.safetensors")
    ap.add_argument("--lora-strength", type=float, nargs="+", default=[0.8],
                    help="LoRA strength (0.5 light .. 1.0 full). Several values cycle per image.")
    ap.add_argument("--trigger", default="knkchibi", help="trigger word added to the prompt when --lora is used")
    ap.add_argument("--no-character", action="store_true",
                    help="leave out the main character's tags (and the trigger word): scene-only images")
    a = ap.parse_args()
    os.makedirs(a.out, exist_ok=True)
    global NEGATIVE
    if a.negative:
        NEGATIVE = f"{NEGATIVE}, {a.negative}"
    if a.no_character:
        prompt = f"{QUALITY}, {a.scene}"
    else:
        prompt = f"{QUALITY}, {a.trigger + ', ' if a.lora else ''}{CHARACTER}, {a.scene}"
    client = str(uuid.uuid4())
    init = upload(a.init) if a.init else None
    ref = upload(a.ref) if a.ref else None
    mask = upload(a.mask) if (a.mask and init) else None
    for i in range(a.n):
        seed = a.seed + i if a.seed is not None else random.randint(0, 2**31)
        dn = a.denoise[i % len(a.denoise)] if init else 1.0
        wf = workflow(prompt, a.w, a.h, seed, a.steps, a.cfg, init, dn)
        rw = a.ref_weight[i % len(a.ref_weight)]
        ls = a.lora_strength[i % len(a.lora_strength)]
        if a.lora:  # must come before the IP-Adapter so it wraps the LoRA'd model
            add_lora(wf, a.lora, ls)
        if ref:
            add_ipadapter(wf, ref, rw, a.ref_type)
        if mask:  # last, so Differential Diffusion wraps the LoRA/IP-Adapter model
            add_mask(wf, mask, a.w, a.h)
        with GpuGate():
            t0 = time.time()
            pid = call("/prompt", {"prompt": wf, "client_id": client})["prompt_id"]
            while True:
                hist = call(f"/history/{pid}")
                if pid in hist:
                    break
                time.sleep(1)
        for node in hist[pid]["outputs"].values():
            for im in node.get("images", []):
                q = f"/view?filename={im['filename']}&subfolder={im['subfolder']}&type={im['type']}"
                data = urllib.request.urlopen(SERVER + q).read()
                tag = (f"_d{int(dn * 100)}" if init else "") + (f"_r{int(rw * 100)}" if ref else "") \
                      + (f"_l{int(ls * 100)}" if a.lora else "")
                fn = os.path.join(a.out, f"{a.name}{tag}_{seed}.png")
                open(fn, "wb").write(data)
                print(f"{fn}  ({time.time() - t0:.1f}s)")


if __name__ == "__main__":
    main()

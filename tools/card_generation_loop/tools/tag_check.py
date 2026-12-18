r"""Automatic image check with the WD14 tagger (SmilingWolf/wd-swinv2-tagger-v3), CPU only, no AI tokens.

It reads each image, predicts Danbooru tags with confidence, and marks the image PASS or FAIL:
  FAIL if a --forbid tag is detected, a --require tag is missing, or the image looks like noise.

usage:
  python tools/tag_check.py outputs/12_card_batch/rampage/bite_me            # every PNG in the folder
  python tools/tag_check.py a.png b.png --forbid "horns,blood" --require "1girl"
  python tools/tag_check.py <folder> --no-character        # scene-only cards: people are forbidden instead

Writes <folder>/_tags.json (all scores) and prints one line per image.
Files starting with "_" (sketches, contact sheets) are skipped when scanning a folder.
"""
import argparse
import csv
import glob
import json
import os
import sys

import numpy as np
from PIL import Image

sys.stdout.reconfigure(encoding="utf-8")
HERE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
MODEL_DIR = os.path.join(HERE, "tagger", "wd-swinv2-tagger-v3")

# Things the user never wants on a character card (from their feedback so far).
DEFAULT_FORBID = ["2girls", "3girls", "multiple_girls", "1boy", "2boys", "multiple_boys", "multiple_views",
                  "reference_sheet", "comic", "horns", "blood", "fishnets", "nude", "text", "watermark",
                  "signature", "speech_bubble"]
DEFAULT_REQUIRE = ["1girl"]
# Scene-only cards (no main character): no people at all.
NOCHAR_FORBID = ["1girl", "2girls", "multiple_girls", "1boy", "solo", "multiple_views", "text", "watermark",
                 "signature", "blood"]
THRESH = 0.35          # tag counts as present at/above this confidence
NOISE_LIMIT = 38.0     # mean neighbour-pixel difference above this = broken/noisy image


def load():
    import onnxruntime as ort
    sess = ort.InferenceSession(os.path.join(MODEL_DIR, "model.onnx"), providers=["CPUExecutionProvider"])
    with open(os.path.join(MODEL_DIR, "selected_tags.csv"), encoding="utf-8") as f:
        rows = list(csv.DictReader(f))
    return sess, [r["name"] for r in rows], [int(r["category"]) for r in rows]


def prep(path, size):
    im = Image.open(path).convert("RGBA")
    bg = Image.new("RGBA", im.size, (255, 255, 255, 255))
    im = Image.alpha_composite(bg, im).convert("RGB")
    s = max(im.size)
    sq = Image.new("RGB", (s, s), (255, 255, 255))
    sq.paste(im, ((s - im.width) // 2, (s - im.height) // 2))
    sq = sq.resize((size, size), Image.BICUBIC)
    arr = np.asarray(sq, dtype=np.float32)[:, :, ::-1]  # RGB -> BGR, values 0..255
    return arr[None]


def noise_score(path):
    g = np.asarray(Image.open(path).convert("L").resize((608, 464)), dtype=np.float32)
    return float((np.abs(np.diff(g, axis=0)).mean() + np.abs(np.diff(g, axis=1)).mean()) / 2)


def rules(no_character=False, forbid=None, extra_forbid="", require=None):
    """Return (forbid, require) lists from the defaults plus overrides (comma strings or lists)."""
    def lst(v):
        return [t.strip() for t in v.split(",") if t.strip()] if isinstance(v, str) else list(v or [])
    f = lst(forbid) if forbid is not None else list(NOCHAR_FORBID if no_character else DEFAULT_FORBID)
    r = lst(require) if require is not None else ([] if no_character else list(DEFAULT_REQUIRE))
    return f + lst(extra_forbid), r


def check(model, path, forbid, require, thresh=THRESH):
    """Tag one image. Returns dict(status, reasons, noise, rating, tags)."""
    sess, names, cats = model
    inp = sess.get_inputs()[0]
    probs = sess.run(None, {inp.name: prep(path, inp.shape[1])})[0][0]
    tags = {names[i]: round(float(p), 3) for i, p in enumerate(probs) if cats[i] != 9 and p >= 0.2}
    rating = {names[i]: round(float(p), 3) for i, p in enumerate(probs) if cats[i] == 9}
    reasons = [f"has {t} ({tags[t]:.2f})" for t in forbid if tags.get(t, 0) >= thresh]
    reasons += [f"missing {t}" for t in require if tags.get(t, 0) < thresh]
    nz = noise_score(path)
    if nz > NOISE_LIMIT:
        reasons.append(f"looks like noise ({nz:.0f})")
    top_rating = max(rating, key=rating.get)
    if top_rating in ("questionable", "explicit"):
        reasons.append("rated " + top_rating)
    return {"status": "FAIL" if reasons else "PASS", "reasons": reasons, "noise": round(nz, 1),
            "rating": rating, "tags": tags}


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("paths", nargs="+", help="image files or folders")
    ap.add_argument("--forbid", default=None, help="comma list; replaces the default forbid list")
    ap.add_argument("--extra-forbid", default="", help="comma list added to the forbid list")
    ap.add_argument("--require", default=None, help="comma list; replaces the default require list")
    ap.add_argument("--no-character", action="store_true", help="scene-only card: forbid people")
    ap.add_argument("--thresh", type=float, default=THRESH)
    ap.add_argument("--top", type=int, default=12, help="how many top tags to print")
    a = ap.parse_args()

    forbid, require = rules(a.no_character, a.forbid, a.extra_forbid, a.require)

    files = []
    for p in a.paths:
        if os.path.isdir(p):
            files += [f for f in sorted(glob.glob(os.path.join(p, "*.png")))
                      if not os.path.basename(f).startswith("_")]
        else:
            files.append(p)
    if not files:
        print("no images found")
        return

    model = load()
    results = {}
    by_folder = {}
    for f in files:
        r = check(model, f, forbid, require, a.thresh)
        results[f] = r
        by_folder.setdefault(os.path.dirname(f), {})[os.path.basename(f)] = r
        top = sorted(r["tags"].items(), key=lambda kv: -kv[1])[:a.top]
        print(f"{r['status']}  {os.path.basename(f)}  " + "; ".join(r["reasons"])
              + "\n      " + ", ".join(f"{t} {p:.2f}" for t, p in top))
    for folder, res in by_folder.items():
        out = os.path.join(folder, "_tags.json")
        old = json.load(open(out, encoding="utf-8")) if os.path.exists(out) else {}
        old.update(res)
        json.dump(old, open(out, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    n_pass = sum(r["status"] == "PASS" for r in results.values())
    print(f"\n{n_pass}/{len(results)} passed")


if __name__ == "__main__":
    main()

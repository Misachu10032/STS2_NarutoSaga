r"""Re-frame an image and paint a big Rasengan on it, as a starting image for img2img.

The source is scaled down and shifted, the empty space is filled with the source's
background gradient, and a glowing blue sphere is painted at (cx, cy).

usage: python tools/sketch_rasengan.py in.png out.png --scale 0.85 --ox -282 --oy 382 --cx 622 --cy 500 --r 150
"""
import argparse
import math

from PIL import Image, ImageDraw, ImageFilter

ap = argparse.ArgumentParser()
ap.add_argument("src")
ap.add_argument("out")
ap.add_argument("--scale", type=float, default=0.85)
ap.add_argument("--ox", type=int, default=-282, help="x offset of the scaled source on the canvas")
ap.add_argument("--oy", type=int, default=382, help="y offset of the scaled source on the canvas")
ap.add_argument("--cx", type=int, default=622, help="sphere center x")
ap.add_argument("--cy", type=int, default=500, help="sphere center y")
ap.add_argument("--r", type=int, default=150, help="sphere radius")
ap.add_argument("--bgx", type=int, default=1185, help="source column to sample the background gradient from")
a = ap.parse_args()

src = Image.open(a.src).convert("RGB")
W, H = src.size

# 1. background: per-row color sampled from the source's right edge, mapped to the new layout.
# Per-row median over a band of columns (rejects chakra streaks / sparks), then smoothed
# vertically so no stray stripe survives.
xs = range(max(0, a.bgx - 25), W, 2)
raw = []
for y in range(H):
    row = [src.getpixel((x, y)) for x in xs]
    raw.append(tuple(sorted(p[ch] for p in row)[len(row) // 2] for ch in range(3)))
win = 45
col = []
for y in range(H):
    seg = raw[max(0, y - win):min(H, y + win + 1)]
    col.append(tuple(sorted(p[ch] for p in seg)[len(seg) // 2] for ch in range(3)))
bg = Image.new("RGB", (W, H))
px = bg.load()
for y in range(H):
    sy = (y - a.oy) / a.scale
    c = col[int(min(max(sy, 0), H - 1))]
    if sy < 0:  # above the source: darken gradually toward the top
        k = max(0.55, 1 + sy / H)
        c = tuple(int(v * k) for v in c)
    for x in range(W):
        px[x, y] = c
bg = bg.filter(ImageFilter.GaussianBlur(6))

# 2. paste the scaled source with feathered top/right edges
sw, sh = int(W * a.scale), int(H * a.scale)
small = src.resize((sw, sh), Image.LANCZOS)
mask = Image.new("L", (sw, sh), 255)
md = ImageDraw.Draw(mask)
feather = 70
for i in range(feather):
    v = int(255 * i / feather)
    md.line([(0, i), (sw, i)], fill=v)                 # top edge
    md.line([(sw - 1 - i, 0), (sw - 1 - i, sh)], fill=v)  # right edge
mask = mask.filter(ImageFilter.GaussianBlur(4))
bg.paste(small, (a.ox, a.oy), mask)

# 3. the Rasengan: glow, shaded sphere, spiral streaks, bright rim
cx, cy, r = a.cx, a.cy, a.r
glow = Image.new("RGBA", (W, H), (0, 0, 0, 0))
gd = ImageDraw.Draw(glow)
gd.ellipse([cx - r * 1.45, cy - r * 1.45, cx + r * 1.45, cy + r * 1.45], fill=(80, 200, 255, 150))
glow = glow.filter(ImageFilter.GaussianBlur(r * 0.35))
img = Image.alpha_composite(bg.convert("RGBA"), glow)

sphere = Image.new("RGBA", (W, H), (0, 0, 0, 0))
sd = ImageDraw.Draw(sphere)
for i in range(r, 0, -2):  # radial gradient: deep blue edge -> pale cyan core
    t = i / r
    c = (int(40 + 180 * (1 - t)), int(110 + 140 * (1 - t)), 255, 255)
    sd.ellipse([cx - i, cy - i, cx + i, cy + i], fill=c)
for arm in range(5):  # spiral streaks
    pts = []
    for k in range(60):
        f = k / 59
        ang = arm * 2 * math.pi / 5 + f * 3.2
        rad = r * (0.12 + 0.85 * f)
        pts.append((cx + rad * math.cos(ang), cy + rad * 0.92 * math.sin(ang)))
    sd.line(pts, fill=(225, 250, 255, 255), width=max(3, r // 22))
sd.ellipse([cx - r, cy - r, cx + r, cy + r], outline=(200, 245, 255, 255), width=max(4, r // 18))
sphere = sphere.filter(ImageFilter.GaussianBlur(1.5))
img = Image.alpha_composite(img, sphere)

core = Image.new("RGBA", (W, H), (0, 0, 0, 0))
ImageDraw.Draw(core).ellipse([cx - r * 0.3, cy - r * 0.3, cx + r * 0.3, cy + r * 0.3], fill=(245, 255, 255, 230))
img = Image.alpha_composite(img, core.filter(ImageFilter.GaussianBlur(r * 0.12)))

img.convert("RGB").save(a.out)
print("saved", a.out)

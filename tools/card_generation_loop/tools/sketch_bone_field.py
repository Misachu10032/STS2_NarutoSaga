r"""Shrink a character image and surround her with a field of sharp bone spikes (Sawarabi no Mai),
as a starting image for img2img.

The source is scaled down and pasted (feathered edges) in the upper middle; the rest of the
canvas becomes a night-forest gradient (dark purple sky -> red-glowing ground) with tree
silhouettes, and many curved, pointed white bone spikes erupting from the ground around her.

usage: python tools/sketch_bone_field.py in.png out.png --scale 0.58 --cx 608 --feet 600 --seed 3
"""
import argparse
import math
import random

from PIL import Image, ImageDraw, ImageFilter

ap = argparse.ArgumentParser()
ap.add_argument("src")
ap.add_argument("out")
ap.add_argument("--scale", type=float, default=0.52)
ap.add_argument("--cx", type=int, default=608, help="x center of the pasted source")
ap.add_argument("--feet", type=int, default=590, help="y of the bottom edge of the pasted source")
ap.add_argument("--horizon", type=int, default=560, help="y where the ground starts")
ap.add_argument("--seed", type=int, default=3)
a = ap.parse_args()
rnd = random.Random(a.seed)

src = Image.open(a.src).convert("RGB")
W, H = src.size


def lerp(c1, c2, t):
    return tuple(int(c1[i] + (c2[i] - c1[i]) * t) for i in range(3))


# 1. background gradient
top, mid, ground, near = (26, 22, 36), (46, 37, 58), (110, 42, 52), (70, 22, 30)
bg = Image.new("RGB", (W, H))
bd = ImageDraw.Draw(bg)
for y in range(H):
    if y < a.horizon:
        c = lerp(top, mid, y / a.horizon)
    else:
        t = (y - a.horizon) / (H - a.horizon)
        c = lerp(ground, near, t) if t > 0.25 else lerp(mid, ground, t / 0.25)
    bd.line([(0, y), (W, y)], fill=c)
# tree silhouettes (pines and bare trunks) along the sides
for i in range(14):
    x = rnd.choice([rnd.randint(-40, 330), rnd.randint(890, W + 40)])
    h = rnd.randint(260, 470)
    w = h * rnd.uniform(0.22, 0.3)
    shade = rnd.randint(12, 26)
    base = a.horizon + rnd.randint(-10, 30)
    bd.polygon([(x, base - h), (x - w / 2, base), (x + w / 2, base)], fill=(shade, shade - 4, shade + 4))
bg = bg.filter(ImageFilter.GaussianBlur(3))
# red glow on the ground
glow = Image.new("RGBA", (W, H), (0, 0, 0, 0))
ImageDraw.Draw(glow).ellipse([W * 0.1, a.horizon - 40, W * 0.9, H + 120], fill=(200, 40, 40, 90))
bg = Image.alpha_composite(bg.convert("RGBA"), glow.filter(ImageFilter.GaussianBlur(80)))


def spike(img, bx, by, h, w, lean):
    """Curved pointed bone spike from base (bx, by), height h, base width w, lean = tip x offset."""
    layer = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    d = ImageDraw.Draw(layer)
    n = 24
    left, right = [], []
    for k in range(n + 1):
        t = k / n
        cx = bx + lean * t ** 1.8
        cy = by - h * t
        half = w / 2 * (1 - t) ** 0.85
        left.append((cx - half, cy))
        right.append((cx + half, cy))
    outline = left + right[::-1]
    d.polygon(outline, fill=(70, 50, 55, 255))  # dark rim
    inner_l = [(x + 3, y) for x, y in left]
    inner_r = [(x - 3, y) for x, y in right]
    d.polygon(inner_l + inner_r[::-1], fill=(236, 230, 222, 255))
    # shaded side (right) and highlight (left)
    shade = [((l[0] + r[0]) / 2 + (r[0] - l[0]) * 0.1, l[1]) for l, r in zip(left, right)]
    d.polygon(shade + inner_r[::-1], fill=(185, 165, 170, 255))
    hl = [(l[0] + (r[0] - l[0]) * 0.18, l[1]) for l, r in zip(left, right)]
    d.line(hl[2:-3], fill=(255, 255, 255, 255), width=max(2, int(w * 0.07)))
    # red under-glow at the base, clipped to the spike's alpha
    tint = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    td = ImageDraw.Draw(tint)
    gh = h * 0.35
    for k in range(int(gh)):
        td.line([(0, by - k), (W, by - k)], fill=(165, 45, 55, int(210 * (1 - k / gh))))
    from PIL import ImageChops
    tint.putalpha(ImageChops.multiply(tint.getchannel("A"), layer.getchannel("A")))
    layer = Image.alpha_composite(layer, tint)
    img.alpha_composite(layer)


img = bg
# 2. back row of spikes (behind her, along the horizon)
for i in range(22):
    bx = rnd.uniform(-20, W + 20)
    h = rnd.uniform(110, 230)
    lean = (bx - a.cx) * rnd.uniform(0.15, 0.35)
    spike(img, bx, a.horizon + rnd.uniform(10, 50), h, h * rnd.uniform(0.16, 0.22), lean)

# 3. paste the scaled source, feathered on all sides
sw, sh = int(W * a.scale), int(H * a.scale)
small = src.resize((sw, sh), Image.LANCZOS)
mask = Image.new("L", (sw, sh), 255)
md = ImageDraw.Draw(mask)
f = 55
for i in range(f):
    v = int(255 * i / f)
    md.rectangle([i, i, sw - 1 - i, sh - 1 - i], outline=v)
mask = mask.filter(ImageFilter.GaussianBlur(5))
ox, oy = a.cx - sw // 2, a.feet - sh
img.paste(small.convert("RGBA"), (ox, oy), mask)

# 4. spikes in depth rows across the ground; bigger toward the viewer; keep her body clear
body_l, body_r = ox + sw * 0.22, ox + sw * 0.88
rows = 6
spots = []
for r in range(rows):
    t = (r + 1) / rows
    by = a.feet - 10 + (H + 40 - a.feet) * t
    n = 7 - r // 2
    for i in range(n):
        bx = rnd.uniform(-40, W + 40)
        h = rnd.uniform(230, 360) * (0.8 + 0.6 * t)
        spots.append((bx, by + rnd.uniform(-15, 15), h))
for bx, by, h in sorted(spots, key=lambda s: s[1]):
    side = 1 if bx > a.cx else -1
    lean = side * h * rnd.uniform(0.12, 0.38)
    # spike that would rise over her body: shorten, or push it to the side
    lo, hi = min(bx, bx + lean), max(bx, bx + lean)
    if hi > body_l - 30 and lo < body_r + 30 and by - h < a.feet:
        if by > H - 60:
            h = min(h, by - a.feet + 40)  # foreground: tip stays under her feet
        else:
            bx = body_l - 120 - rnd.uniform(0, 200) if side < 0 else body_r + 120 + rnd.uniform(0, 200)
    spike(img, bx, by, h, h * rnd.uniform(0.16, 0.22), lean)

img.convert("RGB").save(a.out)
print("saved", a.out)

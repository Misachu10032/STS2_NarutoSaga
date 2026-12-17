"""Paint rough sand-colored spiral bands around a point, as a sketch for img2img.

python sketch_sand_rings.py in.png out.png cx cy rx ry [tilt_deg]
  cx, cy = body center (0..1 of width/height); rx, ry = ring radius (0..1 of width/height)
The back half of each ring is drawn behind (dimmer), the front half on top, with grain.
"""
import sys, math, random
from PIL import Image, ImageDraw, ImageFilter

src, dst = sys.argv[1], sys.argv[2]
cx, cy, rx, ry = map(float, sys.argv[3:7])
tilt = math.radians(float(sys.argv[7]) if len(sys.argv) > 7 else -12)
im = Image.open(src).convert("RGB")
W, H = im.size
random.seed(1)


def ring_points(scale, yoff, t0, t1, n=400):
    pts = []
    for i in range(n):
        t = t0 + (t1 - t0) * i / (n - 1)
        x, y = rx * W * scale * math.cos(t), ry * H * scale * math.sin(t)
        x, y = x * math.cos(tilt) - y * math.sin(tilt), x * math.sin(tilt) + y * math.cos(tilt)
        pts.append((cx * W + x, cy * H + y + yoff * H))
    return pts


def band(layer, pts, width, color, alpha):
    d = ImageDraw.Draw(layer)
    for i, (x, y) in enumerate(pts):
        w = width * (0.45 + 0.55 * math.sin(math.pi * i / len(pts)))  # taper the ends
        for _ in range(10):  # grainy sand
            ox, oy = random.gauss(0, w / 2.2), random.gauss(0, w / 3.5)
            r = random.uniform(1.5, 4.5)
            c = tuple(max(0, min(255, v + random.randint(-35, 25))) for v in color)
            d.ellipse((x + ox - r, y + oy - r, x + ox + r, y + oy + r), fill=c + (alpha,))


SAND = (214, 168, 92)
rings = [(1.0, -0.12), (1.15, 0.05), (0.85, 0.2)]  # (scale, vertical offset): three loops up the body
back = Image.new("RGBA", im.size, (0, 0, 0, 0))
front = Image.new("RGBA", im.size, (0, 0, 0, 0))
for s, yo in rings:
    band(back, ring_points(s, yo, math.pi, 2 * math.pi), 34 * s, SAND, 150)   # top half = behind
    band(front, ring_points(s, yo, 0, math.pi), 42 * s, SAND, 230)           # bottom half = in front
out = im.convert("RGBA")
out = Image.alpha_composite(out, back.filter(ImageFilter.GaussianBlur(1.2)))
out = Image.alpha_composite(out, front.filter(ImageFilter.GaussianBlur(0.8)))
out.convert("RGB").save(dst)
print(dst)

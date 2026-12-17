"""Sketch an irregular sand mass concentrated in FRONT of the character, thinning as it wraps behind.

python sketch_sand_front.py in.png out.png cx cy rx ry [seed]
  cx, cy = body center (0..1); rx, ry = how far the sand wraps (0..1 of width/height)
Front (bottom of the ellipse, facing the viewer) = thick wall; back = thin wisps; plus loose clumps.
"""
import sys, math, random
from PIL import Image, ImageDraw, ImageFilter

src, dst = sys.argv[1], sys.argv[2]
cx, cy, rx, ry = map(float, sys.argv[3:7])
seed = int(sys.argv[7]) if len(sys.argv) > 7 else 1
random.seed(seed)
im = Image.open(src).convert("RGB")
W, H = im.size
SAND = (206, 160, 88)


def wobble(n_waves=4):
    """Low-frequency random function of angle, roughly in [-1, 1]."""
    ph = [random.uniform(0, 2 * math.pi) for _ in range(n_waves)]
    amp = [random.uniform(0.3, 1.0) / (k + 1) for k in range(n_waves)]
    return lambda t: sum(a * math.sin((k + 1) * t + p) for k, (a, p) in enumerate(zip(amp, ph)))


def splat(d, x, y, r, alpha):
    c = tuple(max(0, min(255, v + random.randint(-40, 25))) for v in SAND)
    d.ellipse((x - r, y - r, x + r, y + r), fill=c + (alpha,))


def stream(layer, yoff, t0, t1, base_w, front_boost, alpha, tilt):
    """One loop of sand. Thickness peaks at t = pi/2 (front-center) and wobbles irregularly."""
    d = ImageDraw.Draw(layer)
    wr, ww, wy = wobble(), wobble(5), wobble(3)
    n = 500
    for i in range(n):
        t = t0 + (t1 - t0) * i / (n - 1)
        front = max(0.0, math.sin(t))                      # 1 at front-center, 0 at the sides/back
        rad = 1 + 0.12 * wr(t)                             # irregular radius
        x = rx * W * rad * math.cos(t)
        y = ry * H * rad * math.sin(t) + 0.04 * H * wy(t)  # vertical wobble
        x, y = x * math.cos(tilt) - y * math.sin(tilt), x * math.sin(tilt) + y * math.cos(tilt)
        x, y = cx * W + x, cy * H + y + yoff * H
        w = base_w * (0.35 + front_boost * front ** 1.5) * (1 + 0.45 * ww(t))
        w = max(4, w)
        for _ in range(int(6 + w / 3)):
            ox, oy = random.gauss(0, w / 2.0), random.gauss(0, w / 2.6)
            splat(d, x + ox, y + oy, random.uniform(1.5, 5), alpha)
        if random.random() < 0.02 * (0.3 + front):         # loose clumps flying off
            for _ in range(random.randint(2, 6)):
                splat(d, x + random.gauss(0, w * 1.6), y + random.gauss(-w, w * 1.4),
                      random.uniform(2, 7), alpha)


back = Image.new("RGBA", im.size, (0, 0, 0, 0))
front = Image.new("RGBA", im.size, (0, 0, 0, 0))
tilt = math.radians(random.uniform(-14, -6))
# main wall (low, thick in front) + a higher thinner loop + a wisp near the shoulders
preset = sys.argv[8] if len(sys.argv) > 8 else "low"
loops = {
    "low": [(0.16, 40, 1.9), (0.02, 24, 1.4), (-0.10, 13, 0.9)],             # legs + waist
    "tall": [(0.17, 40, 1.9), (0.04, 32, 1.7), (-0.08, 26, 1.5), (-0.17, 16, 1.1)],  # up to shoulders
}
loops["face"] = loops["tall"] + [(-0.30, 12, 1.0)]  # extra thin wisp crossing the lower face
loops["faceonly"] = [(-0.30, 12, 1.0)]  # just the face wisp (paint onto an already-finished image)
loops = loops[preset]
for yoff, bw, boost in loops:
    stream(back, yoff, math.pi * 1.05, math.pi * 1.95, bw * 0.5, 0.2, 140, tilt)   # behind: thin
    stream(front, yoff, -0.15 * math.pi, 1.15 * math.pi, bw, boost, 235, tilt)     # front: thick
out = im.convert("RGBA")
out = Image.alpha_composite(out, back.filter(ImageFilter.GaussianBlur(1.5)))
out = Image.alpha_composite(out, front.filter(ImageFilter.GaussianBlur(0.8)))
out.convert("RGB").save(dst)
print(dst)

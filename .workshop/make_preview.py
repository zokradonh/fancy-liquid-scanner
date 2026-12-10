"""Generative square Workshop preview for Fancy Liquid Scanner.

Usage: python make_preview.py <screenshot.png> <out.png> [seed]
"""
import random
import sys

from PIL import Image, ImageDraw, ImageFilter

SRC, OUT = sys.argv[1], sys.argv[2]
SEED = int(sys.argv[3]) if len(sys.argv) > 3 else 7
rng = random.Random(SEED)

SIZE = 1024
PX = 8                      # pixel-art scale
LO = SIZE // PX             # 128x128 low-res canvas

BG_TOP = (29, 24, 40)
BG_BOT = (16, 13, 24)
GRID = (52, 46, 68)
TEAL = (117, 182, 179)
SALMON = (217, 144, 121)
PURPLE = (173, 147, 193)
BEIGE = (201, 191, 154)
GREEN = (126, 190, 106)
COLORS = [TEAL, SALMON, PURPLE, BEIGE]
WEIGHTS = [3, 2, 4, 3]


def mix(a, b, t):
    return tuple(round(x + (y - x) * t) for x, y in zip(a, b))


# --- low-res generative background --------------------------------------------------------
lo = Image.new("RGB", (LO, LO))
d = ImageDraw.Draw(lo)
for y in range(LO):
    d.line([(0, y), (LO, y)], fill=mix(BG_TOP, BG_BOT, y / LO))

# dotted log-scale grid lines (like the scanner chart)
for gy in range(14, LO - 14, 16):
    for x in range(1, LO, 3):
        lo.putpixel((x, gy), GRID)

# bars: log-distributed heights, grouped by colour, rising from the floor
floor = LO - 9
x = 2
while x < LO - 2:
    group = rng.choices(COLORS, WEIGHTS)[0]
    for _ in range(rng.randint(2, 5)):
        if x >= LO - 2:
            break
        group = group if rng.random() < 0.7 else rng.choice(COLORS)
        h = int(10 ** rng.uniform(0.6, 1.95))          # 4 .. ~90 px, log-spread
        h = min(h, floor - 6)
        dim = rng.uniform(0.45, 0.85)
        col = mix(BG_BOT, group, dim)
        top = floor - h
        d.rectangle([x, top, x, floor - 1], fill=col)
        d.point((x, top), fill=mix(col, (255, 255, 255), 0.25))
        d.point((x, top - 2), fill=mix(BG_BOT, (240, 236, 220), dim))   # level cap
        if rng.random() < 0.35:                         # dotted threshold marker
            ty = top + rng.randint(-12, 6)
            for k in range(-2, 3, 2):
                if 0 <= x + k < LO and 0 <= ty < floor:
                    lo.putpixel((x + k, ty), mix(BG_BOT, group, dim * 0.8))
        x += rng.choice([2, 2, 3])
    # category baseline under the group
    x += rng.randint(2, 4)

# bubbles rising (small pixel circles)
for _ in range(38):
    bx, by = rng.randint(2, LO - 3), rng.randint(4, floor - 8)
    col = mix(BG_TOP, rng.choice([TEAL, PURPLE, GREEN]), rng.uniform(0.4, 0.85))
    if rng.random() < 0.6:
        d.point((bx, by), fill=col)
    else:
        d.point([(bx - 1, by), (bx + 1, by), (bx, by - 1), (bx, by + 1)], fill=col)

# segmented temperature bar along the bottom
seg_w, gap = 3, 1
n = (LO - 4) // (seg_w + gap)
temp_stops = [(59, 79, 107), (90, 90, 90), (150, 120, 70), (201, 61, 61)]
for i in range(n):
    t = i / (n - 1)
    k = min(int(t * (len(temp_stops) - 1)), len(temp_stops) - 2)
    local = t * (len(temp_stops) - 1) - k
    col = mix(temp_stops[k], temp_stops[k + 1], local)
    sx = 2 + i * (seg_w + gap)
    d.rectangle([sx, LO - 5, sx + seg_w - 1, LO - 3], fill=col)
# green reaction window on the temperature bar
gx = rng.randint(LO // 4, LO // 2)
d.rectangle([gx, LO - 7, gx + 12, LO - 7], fill=GREEN)

bg = lo.resize((SIZE, SIZE), Image.NEAREST)

# --- cut the scanner window out of the screenshot --------------------------------------------
import numpy as np

FRAME = [(196, 196, 176), (213, 210, 184)]
OUTLINE = (41, 34, 52)


def window_mask(img):
    """Alpha mask of the window: frame colours spanned per row and per column, plus the
    dark outline that surrounds the frame. Removes the game scene around the rounded corners."""
    a = np.asarray(img.convert("RGB")).astype(int)
    h, w, _ = a.shape
    frame = np.zeros((h, w), bool)
    for c in FRAME:
        frame |= np.abs(a - c).sum(2) < 12
    outline = np.abs(a - OUTLINE).sum(2) < 12

    def spans(fr, ol):
        m = np.zeros(fr.shape, bool)
        for i in range(fr.shape[0]):
            idx = np.nonzero(fr[i])[0]
            if len(idx) == 0:
                continue
            lo_, hi_ = idx.min(), idx.max()
            while lo_ > 0 and ol[i, lo_ - 1] and idx.min() - lo_ < 6:
                lo_ -= 1
            while hi_ < fr.shape[1] - 1 and ol[i, hi_ + 1] and hi_ - idx.max() < 6:
                hi_ += 1
            m[i, lo_:hi_ + 1] = True
        return m

    rows = spans(frame, outline)
    cols = spans(frame.T, outline.T).T
    return Image.fromarray(((rows & cols) * 255).astype(np.uint8))


raw = Image.open(SRC).convert("RGBA")
raw.putalpha(window_mask(raw))
raw = raw.crop(raw.getbbox())
shot = raw
target_h = int(SIZE * 0.93)
scale = target_h / shot.height
shot = shot.resize((round(shot.width * scale), target_h), Image.LANCZOS)
sx = (SIZE - shot.width) // 2
sy = (SIZE - shot.height) // 2

alpha = shot.split()[3]
glow = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
mask = Image.new("L", (SIZE, SIZE), 0)
mask.paste(alpha, (sx, sy))
glow_col = Image.new("RGBA", (SIZE, SIZE), PURPLE + (0,))
glow_col.putalpha(mask.filter(ImageFilter.GaussianBlur(28)).point(lambda v: v * 0.55))
shadow = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
smask = Image.new("L", (SIZE, SIZE), 0)
smask.paste(alpha, (sx + 10, sy + 14))
shadow = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
shadow.putalpha(smask.filter(ImageFilter.GaussianBlur(14)).point(lambda v: v * 0.8))

out = bg.convert("RGBA")
out = Image.alpha_composite(out, glow_col)
out = Image.alpha_composite(out, shadow)
out.alpha_composite(shot, (sx, sy))
out.convert("RGB").save(OUT, optimize=True)
print(OUT, out.size)

# -*- coding: utf-8 -*-
from PIL import Image, ImageDraw
import numpy as np
from scipy import ndimage
import os, json

A = r"D:\qihei-typing-cat\assets\maidv3_keyboard_cat.png"
OUT = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview\checks"
im = Image.open(A).convert("RGBA")
bg = Image.new("RGBA", im.size, (255, 255, 255, 255))
bg.alpha_composite(im)
rgb = np.asarray(bg.convert("RGB")).astype(np.float32)
light = rgb.mean(axis=2)
a = np.asarray(im)[..., 3]
light[a < 250] = 0
sm = ndimage.gaussian_filter(light, 7)
mx = ndimage.maximum_filter(sm, size=55)
peaks = (sm == mx) & (sm > 140)
ys, xs = np.nonzero(peaks)
pts = []
for y, x in zip(ys, xs):
    if pts and min((x - px) ** 2 + (y - py) ** 2 for px, py, _ in pts) < 45 ** 2:
        continue
    pts.append((x, y, sm[y, x]))
vis = bg.convert("RGB").copy()
d = ImageDraw.Draw(vis)
for k, (x, y, v) in enumerate(pts):
    d.ellipse((x - 10, y - 10, x + 10, y + 10), outline=(0, 0, 255), width=4)
    d.text((x + 12, y - 8), str(k), fill=(255, 0, 255))
vis.save(os.path.join(OUT, "keycaps_peaks.png"))
print("count", len(pts))
print([(k, int(x), int(y), int(v)) for k, (x, y, v) in enumerate(pts)])
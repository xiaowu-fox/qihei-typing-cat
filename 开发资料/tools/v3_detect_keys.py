# -*- coding: utf-8 -*-
from PIL import Image, ImageDraw
import numpy as np
from scipy import ndimage
import os, json

ROOT = r"D:\qihei-typing-cat"
A = os.path.join(ROOT, "assets")
OUT = os.path.join(ROOT, r"开发资料\分层源文件\maid_rig_v3_all_new\90_preview\checks")
im = Image.open(os.path.join(A, "maidv3_keyboard_cat.png")).convert("RGBA")
bg = Image.new("RGBA", im.size, (255, 255, 255, 255))
bg.alpha_composite(im)
rgb = np.asarray(bg.convert("RGB")).astype(np.float32)
light = rgb.mean(axis=2)
a = np.asarray(im)[..., 3]
m = (a > 250) & (light > 215)
m = ndimage.binary_opening(m, np.ones((5, 5)))
lab, n = ndimage.label(m)
objs = ndimage.find_objects(lab)
items = []
for i, sl in enumerate(objs, 1):
    if sl is None:
        continue
    ys, xs = sl
    area = int((lab[sl] == i).sum())
    if area < 2500:
        continue
    cy, cx = ndimage.center_of_mass(lab[sl] == i)
    cx += xs.start; cy += ys.start
    items.append((cx, cy, xs.start, ys.start, xs.stop, ys.stop, area))
items.sort(key=lambda t: (t[1], t[0]))
vis = bg.convert("RGB").copy()
d = ImageDraw.Draw(vis)
for k, (cx, cy, x0, y0, x1, y1, area) in enumerate(items):
    d.rectangle((x0, y0, x1 - 1, y1 - 1), outline=(255, 0, 0), width=3)
    d.ellipse((cx - 8, cy - 8, cx + 8, cy + 8), fill=(0, 0, 255))
    d.text((cx + 8, cy - 8), str(k), fill=(255, 0, 255))
vis.save(os.path.join(OUT, "keycaps_annotated.png"))
with open(os.path.join(OUT, "keycaps_auto.json"), "w", encoding="utf-8") as f:
    json.dump([{"id": k, "cx": round(t[0]), "cy": round(t[1]), "x0": t[2], "y0": t[3], "x1": t[4], "y1": t[5], "area": t[6]}
               for k, t in enumerate(items)], f)
print(len(items))
for k, t in enumerate(items):
    print(k, round(t[0]), round(t[1]), t[4] - t[2], t[5] - t[3], t[6])
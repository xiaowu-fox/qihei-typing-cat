# -*- coding: utf-8 -*-
from PIL import Image, ImageDraw
import numpy as np
from scipy import ndimage
import os, json, sys

A = r"D:\qihei-typing-cat\assets\maidv3_keyboard_cat.png"
OUT = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview\checks"
TH = float(sys.argv[1]) if len(sys.argv) > 1 else 205
ER = int(sys.argv[2]) if len(sys.argv) > 2 else 13
im = Image.open(A).convert("RGBA")
bg = Image.new("RGBA", im.size, (255, 255, 255, 255))
bg.alpha_composite(im)
rgb = np.asarray(bg.convert("RGB")).astype(np.float32)
light = rgb.mean(axis=2)
a = np.asarray(im)[..., 3]
m = (a > 250) & (light > TH)
m = ndimage.binary_erosion(m, np.ones((ER, ER)))
lab, n = ndimage.label(m)
objs = ndimage.find_objects(lab)
items = []
for i, sl in enumerate(objs, 1):
    if sl is None:
        continue
    ys, xs = sl
    area = int((lab[sl] == i).sum())
    if area < 500:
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
vis.save(os.path.join(OUT, "keycaps_erode.png"))
with open(os.path.join(OUT, "keycaps_erode.json"), "w", encoding="utf-8") as f:
    json.dump([{"id": k, "cx": round(t[0]), "cy": round(t[1]), "area": t[6]} for k, t in enumerate(items)], f)
print("count", len(items))
print([(k, round(t[0]), round(t[1])) for k, t in enumerate(items)])
# -*- coding: utf-8 -*-
"""按真实按键时刻取帧，验证逐键跟手方向与幅度，输出放大对比图。"""
import os, json
import numpy as np
from PIL import Image, ImageDraw

OUT = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview\checks\live_v3_keys"
meta = json.load(open(os.path.join(OUT, "frames.json")))
frames = meta["frames"]
keys = meta["keys"]
times = np.array([t for t, _ in frames])

# 设计坐标预期位移 -> 截图像素比例：MaidV3CanvasScale 0.35 * config scale 0.462
PX = 0.35 * 0.462
REST = {"L": np.array([390.5, 945.0]), "R": np.array([632.1, 976.0])}
ANCHOR_SRC = {"Q": (447, 329), "1": (500, 235), "Z": (427, 502), "A": (593, 430),
              "T": (963, 410), "Y": (1083, 454), "J": (1384, 585), "M": (1183, 681),
              "Space": (1250, 185), "Enter": (1962, 726)}
HAND = {"Q": "L", "1": "L", "Z": "L", "A": "L", "T": "R", "Y": "R", "J": "R", "M": "R"}


def expected(name):
    sx, sy = ANCHOR_SRC[name]
    p = np.array([230 + sx * 640 / 2250.0, 810 + sy * 640 / 2250.0])
    hand = HAND.get(name, "R" if p[0] >= 560 else "L")
    d = (p - REST[hand]) * np.array([0.5, 0.45])
    d[0] = np.clip(d[0], -34, 34)
    d[1] = np.clip(d[1], -26, 18)
    return hand, d


def centroid(im, x0, x1):
    a = np.asarray(im.convert("RGB")).astype(np.float32)
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    skin = (r > 200) & (r - g > 15) & (r - g < 70) & (r - b > 25) & (r - b < 90) & (b > 150)
    skin[:120, :] = False; skin[190:, :] = False
    skin[:, :50] = False; skin[:, 185:] = False
    skin[:, :x0] = False; skin[:, x1:] = False
    ys, xs = np.nonzero(skin)
    if len(xs) < 30:
        return None
    return np.array([xs.mean(), ys.mean()])


def at(t):
    i = int(np.argmin(np.abs(times - t)))
    return i, Image.open(os.path.join(OUT, frames[i][1]))


idle_i, idle_im = at(0.9)
idle_c = {"L": centroid(idle_im, 50, 110), "R": centroid(idle_im, 110, 185)}
print("idle L", idle_c["L"], "R", idle_c["R"])

rows = []
for t, name in keys:
    i, im = at(t + 0.18)
    hand, d = expected(name)
    box = (50, 110) if hand == "L" else (110, 185)
    c = centroid(im, *box)
    if c is None or idle_c[hand] is None:
        continue
    meas = c - idle_c[hand]
    pred = d * PX
    rows.append((name, t, i, hand, meas, pred))
    print("%-5s t=%5.2f f%3d %s measured dx=%+5.2f dy=%+5.2f | predicted dx=%+5.2f dy=%+5.2f" % (
        name, t, i, hand, meas[0], meas[1], pred[0], pred[1]))

CROP = (48, 120, 190, 188)
Z = 5
cols = 5
tw = (CROP[2] - CROP[0]) * Z
th = (CROP[3] - CROP[1]) * Z
sel = rows[::2][:10]
sheet = Image.new("RGB", (cols * tw, 2 * (th + 26)), (28, 28, 28))
dr = ImageDraw.Draw(sheet)
for k, (name, t, i, hand, meas, pred) in enumerate(sel):
    im = Image.open(os.path.join(OUT, frames[i][1])).convert("RGB").crop(CROP)
    im = im.resize((tw, th), Image.Resampling.NEAREST)
    cx, cy = (k % cols) * tw, (k // cols) * (th + 26)
    sheet.paste(im, (cx, cy + 26))
    dr.text((cx + 6, cy + 6), "%s %s f%d  dx%+.1f dy%+.1f" % (name, hand, i, meas[0], meas[1]), fill=(255, 240, 120))
sheet.save(os.path.join(OUT, "keys_follow_zoom.png"))
print("saved keys_follow_zoom.png")
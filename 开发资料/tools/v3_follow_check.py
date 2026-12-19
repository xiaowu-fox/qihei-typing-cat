# -*- coding: utf-8 -*-
"""放大手部区域对比不同按键的落点，并输出手部肤色质心轨迹验证逐键跟手。"""
import os, json, sys
import numpy as np
from PIL import Image, ImageDraw

OUT = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview\checks\live_v3_follow"
meta = json.load(open(os.path.join(OUT, "frames.json"), encoding="utf-8"))
frames = meta["frames"]
times = np.array([t for t, _ in frames])

picks = [(3.72, "Q"), (3.92, "1"), (4.12, "Z"), (4.32, "A"),
         (7.42, "T"), (7.62, "Y"), (9.42, "M"), (28.50, "idle")]
CROP = (48, 120, 190, 188)
Z = 5
cols = 4
tw = (CROP[2] - CROP[0]) * Z
th = (CROP[3] - CROP[1]) * Z
rows = (len(picks) + cols - 1) // cols
sheet = Image.new("RGB", (cols * tw, rows * (th + 26)), (28, 28, 28))
d = ImageDraw.Draw(sheet)
for k, (t, label) in enumerate(picks):
    i = int(np.argmin(np.abs(times - t)))
    im = Image.open(os.path.join(OUT, frames[i][1])).convert("RGB").crop(CROP)
    im = im.resize((tw, th), Image.Resampling.NEAREST)
    cx, cy = (k % cols) * tw, (k // cols) * (th + 26)
    sheet.paste(im, (cx, cy + 26))
    d.text((cx + 6, cy + 6), "%s  f%d t=%.2f" % (label, i, times[i]), fill=(255, 240, 120))
sheet.save(os.path.join(OUT, "hands_follow_zoom.png"))

# 质心轨迹：左/右手区域分别统计肤色像素
arr = []
for i, (ts, fn) in enumerate(frames):
    im = Image.open(os.path.join(OUT, fn)).convert("RGB")
    a = np.asarray(im).astype(np.float32)
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    skin = (r > 200) & (r - g > 15) & (r - g < 70) & (r - b > 25) & (r - b < 90) & (b > 150)
    skin[:120, :] = False
    skin[190:, :] = False
    skin[:, :50] = False
    skin[:, 185:] = False
    row = [ts]
    for x0, x1 in ((50, 110), (110, 185)):
        m = skin.copy()
        m[:, :x0] = False
        m[:, x1:] = False
        ys, xs = np.nonzero(m)
        if len(xs) > 30:
            row += [float(xs.mean()), float(ys.mean()), len(xs)]
        else:
            row += [float("nan"), float("nan"), 0]
    arr.append(row)
arr = np.array(arr)
with open(os.path.join(OUT, "hand_tracks.csv"), "w") as f:
    f.write("t,lx,ly,ln,rx,ry,rn\n")
    for row in arr:
        f.write(",".join("%.3f" % v for v in row) + "\n")

for name, a, b in [("idle_long", 29.0, 36.0), ("type_left", 3.55, 6.05), ("type_right", 7.3, 10.1),
                   ("mouse", 15.4, 17.5)]:
    sel = (arr[:, 0] >= a) & (arr[:, 0] <= b)
    seg = arr[sel]
    print("%-11s L x %.1f..%.1f (std %.2f)  y %.1f..%.1f  | R x %.1f..%.1f (std %.2f) y %.1f..%.1f" % (
        name,
        np.nanmin(seg[:, 1]), np.nanmax(seg[:, 1]), np.nanstd(seg[:, 1]),
        np.nanmin(seg[:, 2]), np.nanmax(seg[:, 2]),
        np.nanmin(seg[:, 4]), np.nanmax(seg[:, 4]), np.nanstd(seg[:, 4]),
        np.nanmin(seg[:, 5]), np.nanmax(seg[:, 5])))

for t, label in picks:
    i = int(np.argmin(np.abs(times - t)))
    print("%-5s f%4d t=%5.2f L=(%.1f,%.1f) R=(%.1f,%.1f)" % (
        label, i, times[i], arr[i, 1], arr[i, 2], arr[i, 4], arr[i, 5]))
print("saved hands_follow_zoom.png / hand_tracks.csv")
# -*- coding: utf-8 -*-
"""分析真实抓帧：检测整猫变亮/变暗的闪烁帧，并输出突变帧拼图。"""
import os, json, sys
import numpy as np
from PIL import Image, ImageDraw

OUT = sys.argv[1] if len(sys.argv) > 1 else r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview\checks\live_v3_base"
meta = json.load(open(os.path.join(OUT, "frames.json"), encoding="utf-8"))
frames = meta["frames"]
n = len(frames)
# 只取猫所在区域，避开顶部天气/气泡
X0, Y0, X1, Y1 = 40, 46, 200, 200
arr = np.empty((n, Y1 - Y0, X1 - X0, 3), dtype=np.uint8)
for i, (ts, fn) in enumerate(frames):
    im = Image.open(os.path.join(OUT, fn)).convert("RGB")
    arr[i] = np.asarray(im.crop((X0, Y0, X1, Y1)))
f = arr.astype(np.float32)
lum = f.mean(axis=3)
dark = (lum < 110).sum(axis=(1, 2))
mean = lum.mean(axis=(1, 2))
diff = np.abs(np.diff(f, axis=0)).mean(axis=(1, 2, 3))
times = np.array([t for t, _ in frames])

# 暗像素占比突变（全身淡入淡出/闪烁的强信号）
dd = np.diff(dark.astype(np.float32))
spikes = np.argsort(-np.abs(dd))[:25]
print("== dark-count jumps (frame, time, delta, dark) ==")
for i in sorted(spikes):
    print("%4d t=%5.2f dDark=%+6d dark=%5d mean=%6.1f diff=%5.2f" % (i + 1, times[i + 1], dd[i], dark[i + 1], mean[i + 1], diff[i]))
print("\n== biggest frame-to-frame diffs ==")
top = np.argsort(-diff)[:20]
for i in sorted(top):
    print("%4d t=%5.2f diff=%5.2f dDark=%+6d" % (i + 1, times[i + 1], diff[i], dd[i]))

# 输出全局曲线
np.save(os.path.join(OUT, "dark.npy"), dark)
np.save(os.path.join(OUT, "diff.npy"), diff)
with open(os.path.join(OUT, "series.csv"), "w") as fh:
    fh.write("idx,time,dark,mean,diff\n")
    for i in range(n):
        fh.write("%d,%.3f,%d,%.2f,%.3f\n" % (i, times[i], dark[i], mean[i], diff[i - 1] if i > 0 else 0))

# 突变帧前后拼图
def sheet(center, name, before=3, after=3):
    ids = list(range(max(0, center - before), min(n, center + after + 1)))
    cols = len(ids)
    sh = Image.new("RGB", (cols * 160, 208), (30, 30, 30))
    d = ImageDraw.Draw(sh)
    for k, idx in enumerate(ids):
        im = Image.open(os.path.join(OUT, frames[idx][1])).convert("RGB")
        im = im.crop((30, 40, 190, 208)).resize((160, 168))
        sh.paste(im, (k * 160, 20))
        d.text((k * 160 + 4, 4), "%d t=%.2f" % (idx, times[idx]), fill=(255, 80, 80))
    sh.save(os.path.join(OUT, name))

picks = sorted(set([int(i) + 1 for i in spikes[:6]]))
for p in picks:
    sheet(p, "spike_%04d.png" % p)
print("\nsheets:", picks)
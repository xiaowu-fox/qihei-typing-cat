# -*- coding: utf-8 -*-
"""按时间段输出连续帧拼图，便于肉眼检查过渡与眨眼。"""
import os, json, sys
from PIL import Image, ImageDraw

OUT = sys.argv[1]
ranges = sys.argv[2]  # 例如 "5.4-6.4,7.6-8.6"
zoom = float(sys.argv[3]) if len(sys.argv) > 3 else 2.0
meta = json.load(open(os.path.join(OUT, "frames.json"), encoding="utf-8"))
frames = meta["frames"]
times = [t for t, _ in frames]
for rg in ranges.split(","):
    a, b = [float(x) for x in rg.split("-")]
    ids = [i for i, t in enumerate(times) if a <= t <= b]
    if not ids:
        continue
    # 抽稀到最多 16 帧
    if len(ids) > 16:
        step = max(1, len(ids) // 16)
        ids = ids[::step]
    w, h = 218, 208
    tw, th = int(150 * zoom), int(168 * zoom)
    cols = min(6, len(ids))
    rows = (len(ids) + cols - 1) // cols
    sh = Image.new("RGB", (cols * tw, rows * (th + 18)), (25, 25, 25))
    d = ImageDraw.Draw(sh)
    for k, idx in enumerate(ids):
        im = Image.open(os.path.join(OUT, frames[idx][1])).convert("RGB")
        im = im.crop((34, 40, 184, 208)).resize((tw, th), Image.Resampling.LANCZOS)
        cx, cy = (k % cols) * tw, (k // cols) * (th + 18)
        sh.paste(im, (cx, cy + 18))
        d.text((cx + 3, cy + 3), "%d %.2f" % (idx, times[idx]), fill=(255, 90, 90))
    name = "seq_%s.png" % rg.replace(".", "_").replace("-", "_")
    sh.save(os.path.join(OUT, name))
    print(name, len(ids))
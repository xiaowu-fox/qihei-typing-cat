# -*- coding: utf-8 -*-
"""结合插桩日志过滤被真实键盘输入污染的样本，核对逐键跟手。"""
import os, json, re
import numpy as np
from PIL import Image, ImageDraw

OUT = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview\checks\live_v3_keys2"
LOG = os.path.join(os.environ["TEMP"], "v3follow.log")
meta = json.load(open(os.path.join(OUT, "frames.json")))
frames, keys = meta["frames"], meta["keys"]
times = np.array([t for t, _ in frames])

targets = []
for line in open(LOG, encoding="utf-8", errors="ignore"):
    m = re.match(r"([\d.]+) target ([LR]) key=\(([-\d.]+),([-\d.]+)\) d=\(([-\d.]+),([-\d.]+)\)", line)
    if m:
        targets.append((float(m.group(1)), m.group(2), float(m.group(3)), float(m.group(4)),
                        float(m.group(5)), float(m.group(6))))

# 时间偏移：用 Q/1/Z 等注入键与日志目标对齐
OFFSET = 2.54
PX = 0.35 * 0.462


def centroid(im, x0, x1):
    a = np.asarray(im.convert("RGB")).astype(np.float32)
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    skin = (r > 200) & (r - g > 15) & (r - g < 70) & (r - b > 25) & (r - b < 90) & (b > 150)
    skin[:120, :] = False; skin[190:, :] = False
    skin[:, :50] = False; skin[:, 185:] = False
    skin[:, :x0] = False; skin[:, x1:] = False
    ys, xs = np.nonzero(skin)
    return np.array([xs.mean(), ys.mean()]) if len(xs) >= 30 else None


def at(t):
    i = int(np.argmin(np.abs(times - t)))
    return i, Image.open(os.path.join(OUT, frames[i][1]))


_, idle_im = at(0.9)
idle_c = {"L": centroid(idle_im, 50, 110), "R": centroid(idle_im, 110, 185)}
clean_rows = []
for t, name in keys:
    log_t = t + OFFSET
    near = [x for x in targets if abs(x[0] - log_t) < 0.09]
    if not near:
        print("%-5s t=%5.2f  (no log target)" % (name, t))
        continue
    tgt = near[0]
    # 采样窗口内是否有其它按键（真实用户输入）覆盖目标
    window = [x for x in targets if log_t + 0.05 < x[0] < log_t + 0.20]
    dirty = len(window) > 0
    i, im = at(t + 0.18)
    hand = tgt[1]
    box = (50, 110) if hand == "L" else (110, 185)
    c = centroid(im, *box)
    if c is None:
        continue
    meas = c - idle_c[hand]
    pred = np.array([tgt[4], tgt[5]]) * PX
    print("%-5s t=%5.2f %s%s measured dx=%+5.2f dy=%+5.2f | log-target dx=%+5.2f dy=%+5.2f" % (
        name, t, hand, " DIRTY" if dirty else " clean", meas[0], meas[1], pred[0], pred[1]))
    if not dirty:
        clean_rows.append((name, i, hand, meas, pred))

if clean_rows:
    CROP = (48, 120, 190, 188)
    Z = 5
    cols = 5
    tw = (CROP[2] - CROP[0]) * Z
    th = (CROP[3] - CROP[1]) * Z
    rows = (len(clean_rows) + cols - 1) // cols
    sheet = Image.new("RGB", (cols * tw, rows * (th + 26)), (28, 28, 28))
    dr = ImageDraw.Draw(sheet)
    for k, (name, i, hand, meas, pred) in enumerate(clean_rows):
        im = Image.open(os.path.join(OUT, frames[i][1])).convert("RGB").crop(CROP)
        im = im.resize((tw, th), Image.Resampling.NEAREST)
        cx, cy = (k % cols) * tw, (k // cols) * (th + 26)
        sheet.paste(im, (cx, cy + 26))
        dr.text((cx + 6, cy + 6), "%s %s f%d dx%+.1f dy%+.1f (want %+.1f,%+.1f)" % (
            name, hand, i, meas[0], meas[1], pred[0], pred[1]), fill=(255, 240, 120))
    sheet.save(os.path.join(OUT, "keys_follow_clean.png"))
    print("saved keys_follow_clean.png with", len(clean_rows), "clean samples")
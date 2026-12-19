# -*- coding: utf-8 -*-
from PIL import Image, ImageFilter
import numpy as np
from scipy import ndimage as ndi

P = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview"
OUT = P + r"\checks"
IDLE = Image.open(P + r"\idle_aligned.png").convert("RGBA")
NOARMS = Image.open(P + r"\idle_scene_base_noarms.png").convert("RGBA")
print("idle", IDLE.size, "noarms", NOARMS.size)
base = NOARMS.crop((0, 420, 1200, 1143))
a = np.asarray(IDLE).astype(np.float32)
b = np.asarray(base).astype(np.float32)
diff = np.abs(a[..., :3] - b[..., :3]).max(axis=2)
diff = np.where((a[..., 3] > 8) | (b[..., 3] > 8), diff, 0)
print("diff stats", np.percentile(diff, [50, 75, 90, 95, 99]))
m = (diff > 14)
lab, n = ndi.label(m)
sizes = np.bincount(lab.ravel())
order = np.argsort(sizes)[::-1][:12]
for i in order:
    if i == 0:
        continue
    ys, xs = np.nonzero(lab == i)
    print("comp", i, "size", sizes[i], "bbox", xs.min(), ys.min(), xs.max(), ys.max())
Image.fromarray((m * 255).astype(np.uint8)).save(OUT + r"\armdiff_mask.png")
vis = np.asarray(base.convert("RGB")).copy()
vis[m] = (vis[m] * 0.35 + np.array([255, 0, 0]) * 0.65).astype(np.uint8)
Image.fromarray(vis).save(OUT + r"\armdiff_vis.png")
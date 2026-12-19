# -*- coding: utf-8 -*-
from PIL import Image, ImageDraw
import numpy as np
from scipy import ndimage as ndi
P = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview"
OUT = P + r"\checks"
IDLE = Image.open(P + r"\idle_aligned.png").convert("RGBA")
canvas = Image.new("RGBA", (1200, 1143), (0, 0, 0, 0))
canvas.alpha_composite(IDLE, (0, 420))
A = np.asarray(canvas).astype(np.float32)
r, g, b = A[..., 0], A[..., 1], A[..., 2]
lum = 0.299 * r + 0.587 * g + 0.114 * b
skin = (r > 195) & (r - g > 18) & (r - g < 75) & (r - b > 30) & (r - b < 100) & (g - b > 2) & (g - b < 55)
orange = (r > 170) & (g > 80) & (g < 205) & (b < 110) & (r - b > 70)
beige = (r - g > 10) & (g - b > 8) & (r - b > 18)
dark = (lum < 185) & ~orange & ((lum < 110) | ~beige)
for name, box in [("maidv3_type_arm_l", (328, 570, 265, 421)), ("maidv3_type_arm_r", (546, 558, 228, 463))]:
    x, y, w, h = box
    old = Image.open(r"D:\qihei-typing-cat\assets" + "\\" + name + ".png").convert("RGBA")
    oldfull = Image.new("RGBA", (1200, 1143), (0, 0, 0, 0))
    oldfull.alpha_composite(old, (x, y))
    olda = np.asarray(oldfull)[..., 3].astype(np.float32) / 255.0
    region = olda > 0.16
    vis = np.zeros((1143, 1200, 3), np.uint8)
    vis[region & dark] = (60, 60, 255)
    vis[region & skin] = (255, 80, 80)
    vis[region & ~dark & ~skin] = (255, 255, 0)
    crop = vis[y:y + h, x:x + w]
    Image.fromarray(crop).resize((w * 2, h * 2), Image.Resampling.NEAREST).save(OUT + "\\reason_" + name + ".png")
    # 花边区域采样
    if name.endswith("_l"):
        for px, py in [(350, 745), (340, 780), (468, 600), (455, 690), (390, 950)]:
            print("L", px, py, "rgb", A[py, px, :3], "lum", lum[py, px], "olda", olda[py, px])
    else:
        for px, py in [(600, 690), (640, 700), (700, 700), (580, 620), (600, 960)]:
            print("R", px, py, "rgb", A[py, px, :3], "lum", lum[py, px], "olda", olda[py, px])
print("ok")
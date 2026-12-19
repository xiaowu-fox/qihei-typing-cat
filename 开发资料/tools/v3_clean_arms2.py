# -*- coding: utf-8 -*-
"""maidv3 打字臂遮罩清理 v2：只在原遮罩范围内做减法。
保留：深色袖子(含灰高光)、肤色手、袖口多边形内的白色袖口。
去掉：白色围裙花边、白色/橙色键帽。"""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
from scipy import ndimage as ndi
import os

P = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview"
OUT = P + r"\checks\clean_arms2"
os.makedirs(OUT, exist_ok=True)
IDLE = Image.open(P + r"\idle_aligned.png").convert("RGBA")
canvas = Image.new("RGBA", (1200, 1143), (0, 0, 0, 0))
canvas.alpha_composite(IDLE, (0, 420))
A = np.asarray(canvas).astype(np.float32)
r, g, b = A[..., 0], A[..., 1], A[..., 2]
lum = 0.299 * r + 0.587 * g + 0.114 * b
skin = (r > 150) & (r - g > 12) & (r - g < 110) & (g - b > 2) & (g - b < 70) & (b > 90)
orange = (r > 170) & (g > 80) & (g < 205) & (b < 110) & (r - b > 70)


def poly_mask(points):
    m = Image.new("L", (1200, 1143), 0)
    ImageDraw.Draw(m).polygon(points, fill=255)
    return np.asarray(m) > 0


LEFT_CUFF = [(352, 796), (398, 786), (442, 794), (458, 816), (458, 846), (450, 868),
             (424, 884), (386, 886), (358, 872), (344, 848), (342, 820)]
RIGHT_CUFF = [(442, 848), (480, 838), (528, 844), (558, 858), (562, 876), (538, 892),
              (500, 898), (462, 890), (438, 874), (434, 858)]

JOBS = [("maidv3_type_arm_l", (328, 570, 265, 421), LEFT_CUFF),
        ("maidv3_type_arm_r", (546, 558, 228, 463), RIGHT_CUFF),
        ("maidv3_mouse_stable_arm", (542, 554, 236, 471), RIGHT_CUFF)]

for name, box, cuff in JOBS:
    x, y, w, h = box
    old = Image.open(r"D:\qihei-typing-cat\assets" + "\\" + name + ".png").convert("RGBA")
    oldfull = Image.new("RGBA", (1200, 1143), (0, 0, 0, 0))
    oldfull.alpha_composite(old, (x, y))
    olda = np.asarray(oldfull)[..., 3].astype(np.float32) / 255.0
    cuffm = poly_mask(cuff)
    color = (lum < 185) | skin | (cuffm & ~orange & (lum > 110))
    m = (olda > 0.16) & color
    m = ndi.binary_closing(m, structure=np.ones((5, 5)))
    # 只填小孔，避免把指缝间的键帽整块填进来
    inv = ~m
    lab, n = ndi.label(inv)
    border = set(np.unique(np.concatenate([lab[0, :], lab[-1, :], lab[:, 0], lab[:, -1]])))
    sizes = np.bincount(lab.ravel())
    fill = np.zeros(n + 1, bool)
    for i in range(1, n + 1):
        if i not in border and sizes[i] < 300:
            fill[i] = True
    m = m | fill[lab]
    lab2, n2 = ndi.label(m)
    sizes2 = np.bincount(lab2.ravel())
    sizes2[0] = 0
    m = sizes2[lab2] >= 150
    m = ndi.binary_dilation(m, iterations=1)
    mask = Image.fromarray((m * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.0))
    mf = np.asarray(mask).astype(np.float32) / 255.0
    newa = olda * mf
    out = canvas.copy()
    out.putalpha(Image.fromarray((newa * 255).astype(np.uint8)))
    crop = out.crop((x, y, x + w, y + h))
    crop.save(OUT + "\\" + name + ".png")
    ob = Image.new("RGBA", old.size, (36, 36, 44, 255))
    ob.alpha_composite(old)
    nb = Image.new("RGBA", crop.size, (36, 36, 44, 255))
    nb.alpha_composite(crop)
    comp = Image.new("RGB", (old.width * 2 + 20, old.height), (20, 20, 24))
    comp.paste(ob.convert("RGB"), (0, 0))
    comp.paste(nb.convert("RGB"), (old.width + 20, 0))
    comp.save(OUT + "\\cmp_" + name + ".png")
    print(name, "old", int((np.asarray(old)[..., 3] > 40).sum()),
          "new", int((np.asarray(crop)[..., 3] > 40).sum()), flush=True)
print("done", flush=True)
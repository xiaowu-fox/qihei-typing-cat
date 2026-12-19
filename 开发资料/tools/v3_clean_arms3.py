# -*- coding: utf-8 -*-
"""maidv3 打字臂遮罩清理 v3：原遮罩内做减法，保留袖子/肤色/袖口。"""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
from scipy import ndimage as ndi
import os

P = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview"
OUT = P + r"\checks\clean_arms3"
os.makedirs(OUT, exist_ok=True)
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


def poly_mask(points):
    m = Image.new("L", (1200, 1143), 0)
    ImageDraw.Draw(m).polygon(points, fill=255)
    return np.asarray(m) > 0


LEFT_CUFF = [(352, 796), (398, 786), (442, 794), (458, 816), (458, 846), (450, 858),
             (424, 862), (386, 858), (358, 850), (346, 834), (344, 814)]
RIGHT_CUFF = [(628, 838), (672, 828), (724, 832), (768, 842), (778, 856), (772, 876),
              (736, 888), (692, 892), (656, 886), (632, 872), (624, 854)]

JOBS = [("maidv3_type_arm_l", (328, 570, 265, 421), LEFT_CUFF),
        ("maidv3_type_arm_r", (546, 558, 228, 463), RIGHT_CUFF),
        ("maidv3_mouse_stable_arm", (542, 554, 236, 471), RIGHT_CUFF)]

base_idle = Image.open(P + r"\checks\cur_idle.png").convert("RGBA") if os.path.exists(P + r"\checks\cur_idle.png") else None

for name, box, cuff in JOBS:
    x, y, w, h = box
    old = Image.open(r"D:\qihei-typing-cat\assets" + "\\" + name + ".png").convert("RGBA")
    oldfull = Image.new("RGBA", (1200, 1143), (0, 0, 0, 0))
    oldfull.alpha_composite(old, (x, y))
    olda = np.asarray(oldfull)[..., 3].astype(np.float32) / 255.0
    cuffm = poly_mask(cuff)
    color = dark | skin | (cuffm & ~orange & (lum > 110))
    m = (olda > 0.16) & color
    m = ndi.binary_closing(m, structure=np.ones((3, 3)))
    lab2, n2 = ndi.label(m)
    sizes2 = np.bincount(lab2.ravel())
    sizes2[0] = 0
    m = sizes2[lab2] >= 120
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
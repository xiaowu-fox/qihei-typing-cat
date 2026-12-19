# -*- coding: utf-8 -*-
"""maidv3 打字臂遮罩清理 v4：直接用素材自身 RGBA，只改 alpha，尺寸与像素不变。"""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
from scipy import ndimage as ndi
import os

P = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview"
OUT = P + r"\checks\clean_arms4"
os.makedirs(OUT, exist_ok=True)

LEFT_CUFF = [(352, 796), (398, 786), (442, 794), (458, 816), (458, 846), (450, 858),
             (424, 862), (386, 858), (358, 850), (346, 834), (344, 814)]
RIGHT_CUFF = [(628, 838), (672, 828), (724, 832), (768, 842), (778, 856), (772, 876),
              (736, 888), (692, 892), (656, 886), (632, 872), (624, 854)]

JOBS = [("maidv3_type_arm_l", (328, 570, 265, 421), LEFT_CUFF),
        ("maidv3_type_arm_r", (546, 558, 228, 463), RIGHT_CUFF),
        ("maidv3_mouse_stable_arm", (542, 554, 236, 471), RIGHT_CUFF)]

for name, box, cuff in JOBS:
    x, y, w, h = box
    old = Image.open(r"D:\qihei-typing-cat\assets" + "\\" + name + ".png").convert("RGBA")
    A = np.asarray(old).astype(np.float32)
    r, g, b, al = A[..., 0], A[..., 1], A[..., 2], A[..., 3] / 255.0
    lum = 0.299 * r + 0.587 * g + 0.114 * b
    skin = (r > 195) & (r - g > 18) & (r - g < 75) & (r - b > 30) & (r - b < 100) & (g - b > 2) & (g - b < 55)
    orange = (r > 170) & (g > 80) & (g < 205) & (b < 110) & (r - b > 70)
    beige = (r - g > 10) & (g - b > 8) & (r - b > 18)
    dark = (lum < 185) & ~orange & ((lum < 110) | ~beige)
    cm = Image.new("L", (w, h), 0)
    ImageDraw.Draw(cm).polygon([(px - x, py - y) for px, py in cuff], fill=255)
    cuffm = np.asarray(cm) > 0
    color = dark | skin | (cuffm & ~orange & (lum > 110))
    m = (al > 0.16) & color
    m = ndi.binary_closing(m, structure=np.ones((3, 3)))
    lab, n = ndi.label(m)
    sizes = np.bincount(lab.ravel())
    sizes[0] = 0
    m = sizes[lab] >= 120
    m = ndi.binary_dilation(m, iterations=1)
    mask = Image.fromarray((m * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.0))
    mf = np.asarray(mask).astype(np.float32) / 255.0
    new = old.copy()
    new.putalpha(Image.fromarray((al * mf * 255).astype(np.uint8)))
    new.save(OUT + "\\" + name + ".png")
    ob = Image.new("RGBA", old.size, (36, 36, 44, 255))
    ob.alpha_composite(old)
    nb = Image.new("RGBA", new.size, (36, 36, 44, 255))
    nb.alpha_composite(new)
    comp = Image.new("RGB", (w * 2 + 20, h), (20, 20, 24))
    comp.paste(ob.convert("RGB"), (0, 0))
    comp.paste(nb.convert("RGB"), (w + 20, 0))
    comp.save(OUT + "\\cmp_" + name + ".png")
    print(name, "old", int((np.asarray(old)[..., 3] > 40).sum()),
          "new", int((np.asarray(new)[..., 3] > 40).sum()), flush=True)
print("done", flush=True)
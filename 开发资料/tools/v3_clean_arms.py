# -*- coding: utf-8 -*-
"""按描边+颜色重建 maidv3 打字臂遮罩：只保留黑袖、白袖口、粉手，去掉围裙花边与键帽。
输出先写到 checks/clean_arms，验证后再覆盖 assets。"""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
from scipy import ndimage as ndi
import os
import time

_T = time.time()
def LOG(s):
    with open(r"D:\qihei-typing-cat\开发资料\tools\clean_steps.log", "a") as f:
        f.write("%.1f %s\n" % (time.time() - _T, s))

P = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview"
OUT = P + r"\checks\clean_arms"
os.makedirs(OUT, exist_ok=True)
IDLE = Image.open(P + r"\idle_aligned.png").convert("RGBA")
canvas = Image.new("RGBA", (1200, 1143), (0, 0, 0, 0))
canvas.alpha_composite(IDLE, (0, 420))
A = np.asarray(canvas).astype(np.float32)
r, g, b, a = A[..., 0], A[..., 1], A[..., 2], A[..., 3]
lum = 0.299 * r + 0.587 * g + 0.114 * b
dark = (lum < 122) & (b > r - 14) & (a > 40)
skin = (a > 40) & (r > 185) & (r - g > 8) & (r - g < 95) & (g - b > 0) & (g - b < 62) & (b > 105)
orange = (r > 170) & (g > 80) & (g < 205) & (b < 110) & (r - b > 70)


def poly_mask(points, blur=0):
    m = Image.new("L", (1200, 1143), 0)
    ImageDraw.Draw(m).polygon(points, fill=255)
    if blur:
        m = m.filter(ImageFilter.GaussianBlur(blur))
    return np.asarray(m).astype(np.float32) / 255.0


LEFT_POLY = [(512, 688), (556, 692), (588, 722), (600, 752), (596, 782), (566, 806),
             (528, 830), (498, 852), (474, 872), (462, 890), (456, 908), (448, 922),
             (438, 930), (428, 920), (420, 934), (408, 942), (396, 940), (386, 946),
             (370, 940), (358, 926), (350, 906), (344, 884), (336, 862), (330, 838),
             (328, 812), (330, 782), (336, 754), (348, 732), (368, 720), (396, 714),
             (428, 706), (458, 696), (486, 688)]
LEFT_CUFF = [(352, 796), (398, 786), (442, 794), (458, 816), (458, 846), (450, 868),
             (424, 884), (386, 886), (358, 872), (344, 848), (342, 820)]

RIGHT_POLY = [(566, 606), (600, 596), (636, 600), (664, 616), (684, 640), (694, 664),
              (690, 684), (672, 696), (668, 720), (656, 748), (640, 776), (618, 800),
              (596, 824), (580, 846), (578, 866), (600, 880), (622, 900), (630, 920),
              (626, 940), (612, 956), (596, 964), (578, 970), (556, 972), (534, 966),
              (514, 956), (496, 944), (480, 930), (468, 914), (458, 898), (444, 884),
              (432, 868), (430, 848), (444, 826), (460, 802), (476, 774), (492, 746),
              (508, 718), (522, 692), (534, 664), (542, 632), (552, 612)]
RIGHT_CUFF = [(442, 848), (480, 838), (528, 844), (558, 858), (562, 876), (538, 892),
              (500, 898), (462, 890), (438, 874), (434, 858)]

JOBS = [("maidv3_type_arm_l", (328, 570, 265, 421), LEFT_POLY, LEFT_CUFF),
        ("maidv3_type_arm_r", (546, 558, 228, 463), RIGHT_POLY, RIGHT_CUFF),
        ("maidv3_mouse_stable_arm", (542, 554, 236, 471), RIGHT_POLY, RIGHT_CUFF)]

for name, box, poly, cuff in JOBS:
    LOG("begin " + name)
    tight = poly_mask(poly) > 0.5
    cuffm = poly_mask(cuff) > 0.5
    m = tight & (dark | skin | (cuffm & ~orange))
    LOG("mask ok")
    m = ndi.binary_closing(m, structure=np.ones((7, 7)))
    m = ndi.binary_fill_holes(m)
    LOG("morph ok")
    lab, n = ndi.label(m)
    if n:
        sizes = np.bincount(lab.ravel())
        sizes[0] = 0
        keep = np.argmax(sizes)
        # 保留与主组件相连的手/袖；其余零碎块去掉
        m = lab == keep
    m = ndi.binary_dilation(m, iterations=2)
    mask = Image.fromarray((m * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.0))
    mf = np.asarray(mask).astype(np.float32) / 255.0
    newa = (a / 255.0) * mf
    out = canvas.copy()
    out.putalpha(Image.fromarray((newa * 255).astype(np.uint8)))
    x, y, w, h = box
    crop = out.crop((x, y, x + w, y + h))
    crop.save(OUT + "\\" + name + ".png")
    old = Image.open(r"D:\qihei-typing-cat\assets" + "\\" + name + ".png").convert("RGBA")
    ob = Image.new("RGBA", old.size, (36, 36, 44, 255))
    ob.alpha_composite(old)
    nb = Image.new("RGBA", crop.size, (36, 36, 44, 255))
    nb.alpha_composite(crop)
    comp = Image.new("RGB", (old.width * 2 + 20, old.height), (20, 20, 24))
    comp.paste(ob.convert("RGB"), (0, 0))
    comp.paste(nb.convert("RGB"), (old.width + 20, 0))
    comp.save(OUT + "\\cmp_" + name + ".png")
    print(name, "old alpha", int((np.asarray(old)[..., 3] > 40).sum()),
          "new alpha", int((np.asarray(crop)[..., 3] > 40).sum()))
print("done")
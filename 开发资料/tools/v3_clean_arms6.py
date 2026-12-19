# -*- coding: utf-8 -*-
"""maidv3 打字臂遮罩清理 v6：分区多边形（袖子/肩花边/袖口/手）+ 肤色。
只改 alpha，素材尺寸、RGB、WPF 矩形全部不变。"""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
from scipy import ndimage as ndi
import os

P = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview"
OUT = P + r"\checks\clean_arms6"
os.makedirs(OUT, exist_ok=True)

LEFT = {
    "box": (328, 570, 265, 421),
    "sleeve": [(478, 588), (520, 596), (542, 614), (548, 642), (540, 664), (538, 690),
               (518, 720), (502, 752), (482, 782), (462, 806), (448, 824), (428, 834),
               (400, 828), (372, 814), (352, 798), (344, 778), (352, 758), (372, 738),
               (396, 720), (420, 704), (434, 688), (442, 664), (448, 638), (458, 610)],
    "frill": [(432, 652), (470, 646), (512, 652), (538, 664), (540, 680), (520, 690),
              (486, 692), (456, 686), (436, 674)],
    "cuff": [(345, 792), (398, 784), (438, 792), (452, 812), (452, 838), (442, 852),
             (420, 858), (386, 856), (356, 852), (338, 844), (330, 830), (336, 812)],
    "hand": [(336, 842), (360, 832), (400, 830), (436, 838), (452, 854), (454, 880),
             (446, 904), (432, 922), (414, 936), (396, 944), (378, 940), (360, 930),
             (346, 916), (336, 898), (330, 878), (330, 858)],
}
RIGHT = {
    "box": (546, 558, 228, 463),
    "sleeve": [(628, 592), (672, 590), (706, 604), (724, 628), (730, 656), (722, 678),
               (706, 692), (692, 714), (678, 742), (664, 772), (652, 800), (644, 826),
               (636, 848), (616, 858), (592, 852), (564, 842), (536, 834), (508, 826),
               (488, 814), (480, 796), (490, 772), (508, 748), (528, 726), (548, 708),
               (566, 694), (580, 676), (592, 652), (600, 624), (612, 602)],
    "frill": [(556, 684), (600, 678), (660, 680), (706, 686), (720, 698), (712, 712),
              (676, 720), (624, 720), (584, 712), (560, 700)],
    "cuff": [(492, 826), (540, 816), (600, 820), (650, 832), (668, 850), (664, 872),
             (640, 886), (596, 892), (548, 888), (512, 878), (492, 862), (486, 844)],
    "hand": [(486, 884), (520, 872), (570, 868), (620, 876), (652, 892), (660, 916),
             (650, 940), (628, 956), (600, 966), (566, 968), (534, 960), (508, 946),
             (490, 928), (480, 906)],
}
STABLE = dict(RIGHT)
STABLE["box"] = (542, 554, 236, 471)

JOBS = [("maidv3_type_arm_l", LEFT), ("maidv3_type_arm_r", RIGHT), ("maidv3_mouse_stable_arm", STABLE)]

for name, cfg in JOBS:
    x, y, w, h = cfg["box"]
    old = Image.open(r"D:\qihei-typing-cat\assets" + "\\" + name + ".png").convert("RGBA")
    A = np.asarray(old).astype(np.float32)
    r, g, b, al = A[..., 0], A[..., 1], A[..., 2], A[..., 3] / 255.0
    lum = 0.299 * r + 0.587 * g + 0.114 * b
    skin = (r > 195) & (r - g > 18) & (r - g < 75) & (r - b > 30) & (r - b < 100) & (g - b > 2) & (g - b < 55)

    def pm(key):
        m = Image.new("L", (w, h), 0)
        ImageDraw.Draw(m).polygon([(px - x, py - y) for px, py in cfg[key]], fill=255)
        return np.asarray(m) > 0

    keep = (pm("sleeve") & (lum < 200)) | pm("frill") | pm("cuff") | (pm("hand") & (skin | (lum < 130))) | skin
    m = (al > 0.16) & keep
    m = ndi.binary_closing(m, structure=np.ones((3, 3)))
    lab, n = ndi.label(m)
    sizes = np.bincount(lab.ravel()); sizes[0] = 0
    m = sizes[lab] >= 100
    m = ndi.binary_dilation(m, iterations=1)
    mask = Image.fromarray((m * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(0.9))
    mf = np.asarray(mask).astype(np.float32) / 255.0
    new = old.copy()
    new.putalpha(Image.fromarray((al * mf * 255).astype(np.uint8)))
    new.save(OUT + "\\" + name + ".png")
    ob = Image.new("RGBA", old.size, (36, 36, 44, 255)); ob.alpha_composite(old)
    nb = Image.new("RGBA", new.size, (36, 36, 44, 255)); nb.alpha_composite(new)
    comp = Image.new("RGB", (w * 2 + 20, h), (20, 20, 24))
    comp.paste(ob.convert("RGB"), (0, 0)); comp.paste(nb.convert("RGB"), (w + 20, 0))
    comp.save(OUT + "\\cmp_" + name + ".png")
    print(name, "old", int((np.asarray(old)[..., 3] > 40).sum()),
          "new", int((np.asarray(new)[..., 3] > 40).sum()), flush=True)
print("done", flush=True)
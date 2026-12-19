# -*- coding: utf-8 -*-
from PIL import Image, ImageDraw, ImageFont
import numpy as np
from scipy import ndimage as ndi
P = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview"
OUT = P + r"\checks"
font = ImageFont.truetype("consola.ttf", 18)
for name, (x, y, w, h) in [("maidv3_type_arm_l", (328, 570, 265, 421)), ("maidv3_type_arm_r", (546, 558, 228, 463))]:
    old = Image.open(r"D:\qihei-typing-cat\assets" + "\\" + name + ".png").convert("RGBA")
    A = np.asarray(old).astype(np.float32)
    r, g, b, al = A[..., 0], A[..., 1], A[..., 2], A[..., 3] / 255.0
    lum = 0.299 * r + 0.587 * g + 0.114 * b
    dark = (al > 0.5) & (lum < 150)
    white = (al > 0.5) & (lum > 195)
    skin = (al > 0.4) & (r > 195) & (r - g > 18) & (r - g < 75) & (r - b > 30) & (r - b < 100) & (g - b > 2) & (g - b < 55)
    print("=====", name)
    for label, m in [("DARK", dark), ("WHITE", white), ("SKIN", skin)]:
        lab, n = ndi.label(m)
        sizes = np.bincount(lab.ravel()); sizes[0] = 0
        order = np.argsort(sizes)[::-1][:8]
        for i in order:
            if sizes[i] < 60:
                continue
            ys, xs = np.nonzero(lab == i)
            print(" %s#%d size=%d bbox design=(%d,%d)-(%d,%d)" % (
                label, i, sizes[i], x + xs.min(), y + ys.min(), x + xs.max(), y + ys.max()))
    # 彩色标注图
    vis = np.zeros((h, w, 3), np.uint8)
    rng = np.random.default_rng(7)
    lab, n = ndi.label(dark)
    sizes = np.bincount(lab.ravel()); sizes[0] = 0
    im = Image.new("RGB", (w * 3, h * 3), (24, 24, 28))
    d = ImageDraw.Draw(im)
    bg = Image.new("RGBA", (w, h), (50, 50, 58, 255)); bg.alpha_composite(old)
    im.paste(bg.convert("RGB").resize((w * 3, h * 3), Image.Resampling.LANCZOS), (0, 0))
    for i in np.argsort(sizes)[::-1][:8]:
        if sizes[i] < 60:
            continue
        ys, xs = np.nonzero(lab == i)
        cx, cy = int(xs.mean() * 3), int(ys.mean() * 3)
        d.text((cx, cy), "D%d" % i, fill=(0, 255, 255), font=font)
    labw, nw = ndi.label(white)
    sizesw = np.bincount(labw.ravel()); sizesw[0] = 0
    for i in np.argsort(sizesw)[::-1][:10]:
        if sizesw[i] < 60:
            continue
        ys, xs = np.nonzero(labw == i)
        cx, cy = int(xs.mean() * 3), int(ys.mean() * 3)
        d.text((cx, cy), "W%d" % i, fill=(255, 220, 0), font=font)
    im.save(OUT + "\\comp_" + name + ".png")
print("ok")
# -*- coding: utf-8 -*-
"""maidv3 打字臂遮罩清理 v7：连通域数据驱动。
保留主深色袖子、贴手的袖口白色件、肩下花边、手部肤色与高光；去掉围裙和键帽。"""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
from scipy import ndimage as ndi
import os

P = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview"
OUT = P + r"\checks\clean_arms7"
os.makedirs(OUT, exist_ok=True)


def comps(m):
    lab, n = ndi.label(m)
    sizes = np.bincount(lab.ravel())
    sizes[0] = 0
    return lab, sizes


for name in ["maidv3_type_arm_l", "maidv3_type_arm_r", "maidv3_mouse_stable_arm"]:
    old = Image.open(r"D:\qihei-typing-cat\assets" + "\\" + name + ".png").convert("RGBA")
    w, h = old.size
    A = np.asarray(old).astype(np.float32)
    r, g, b, al = A[..., 0], A[..., 1], A[..., 2], A[..., 3] / 255.0
    lum = 0.299 * r + 0.587 * g + 0.114 * b
    opaque = al > 0.5
    dark = opaque & (lum < 150)
    white = opaque & (lum > 195)
    skin = opaque & (r > 195) & (r - g > 18) & (r - g < 75) & (r - b > 30) & (r - b < 100) \
        & ((r - g) > 1.2 * (g - b)) & (b > 140)

    dlab, dsizes = comps(dark)
    dmain = dlab == np.argmax(dsizes)
    dys, dxs = np.nonzero(dmain)
    dtop = dys.min()

    slab, ssizes = comps(skin)
    hand = slab == np.argmax(ssizes)
    hys, hxs = np.nonzero(hand)
    hx0, hx1, hy0, hy1 = hxs.min(), hxs.max(), hys.min(), hys.max()
    hand_dil = ndi.binary_dilation(hand, iterations=14)

    wlab, wsizes = comps(white)
    cuff = np.zeros((h, w), bool)
    frill = np.zeros((h, w), bool)
    handwhite = np.zeros((h, w), bool)
    for i in range(1, len(wsizes)):
        if wsizes[i] < 60:
            continue
        comp = wlab == i
        ys, xs = np.nonzero(comp)
        cx, cy = xs.mean(), ys.mean()
        if (comp & hand_dil).any() and ys.max() >= hy0 - 20 and ys.min() < hy0:
            cuff |= comp
            print(name, "cuff W%d size=%d bbox=(%d,%d)-(%d,%d)" % (i, wsizes[i], xs.min(), ys.min(), xs.max(), ys.max()))
        elif dtop + 50 <= cy <= dtop + 140:
            overlap = (xs.min() <= np.percentile(dxs, 50) <= xs.max())
            width_in_dark = ((xs >= dxs.min()) & (xs <= dxs.max())).mean()
            if width_in_dark > 0.6:
                frill |= comp
                print(name, "frill W%d size=%d" % (i, wsizes[i]))
        if hx0 <= cx <= hx1 and hy0 <= cy <= hy1:
            handwhite |= comp

    cuff = ndi.binary_dilation(cuff, iterations=14)
    frill = ndi.binary_dilation(frill, iterations=10)
    keep = dmain | skin | cuff | frill | handwhite
    m = (al > 0.16) & keep
    m = ndi.binary_closing(m, structure=np.ones((3, 3)))
    lab, sizes = comps(m)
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
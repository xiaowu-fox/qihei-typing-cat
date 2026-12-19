# -*- coding: utf-8 -*-
"""maidv3 打字臂遮罩清理 v9 = v7 + 手部区域限制 + 左袖围裙条定点去除。"""
from PIL import Image, ImageFilter, ImageDraw
import numpy as np
from scipy import ndimage as ndi
import os

P = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview"
OUT = P + r"\checks\clean_arms9"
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
    hand0 = slab == np.argmax(ssizes)
    hys, hxs = np.nonzero(hand0)
    hx0, hx1, hy0, hy1 = hxs.min(), hxs.max(), hys.min(), hys.max()
    skinhand = np.zeros((h, w), bool)
    for i in range(1, len(ssizes)):
        if ssizes[i] < 25:
            continue
        ys, xs = np.nonzero(slab == i)
        cx, cy = xs.mean(), ys.mean()
        if hx0 - 30 <= cx <= hx1 + 30 and hy0 - 30 <= cy <= hy1 + 30:
            skinhand |= slab == i
    handregion = ndi.binary_dilation(skinhand, iterations=9)
    hand_dil = ndi.binary_dilation(skinhand, iterations=14)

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
        elif dtop + 50 <= cy <= dtop + 140:
            width_in_dark = ((xs >= dxs.min()) & (xs <= dxs.max())).mean()
            if width_in_dark > 0.6:
                frill |= comp
        if hx0 <= cx <= hx1 and hy0 <= cy <= hy1:
            handwhite |= comp
    cuff = ndi.binary_dilation(cuff, iterations=14)
    frill = ndi.binary_dilation(frill, iterations=10)

    keep = dmain | skinhand | cuff | frill | handwhite
    m = (al > 0.16) & keep
    # 手指以下只保留手部（去掉指缝/手下的键帽碎块）
    below = np.zeros((h, w), bool)
    below[hy1 - 4:, :] = True
    m = m & (~below | handregion | handwhite)
    if name == "maidv3_type_arm_l":
        # 左袖右侧围裙条：设计坐标 x493-548,y690-812 的浅灰像素（素材原点 328,570）
        cut = Image.new("L", (w, h), 0)
        ImageDraw.Draw(cut).polygon([(505 - 328, 690 - 570), (548 - 328, 690 - 570),
                                     (548 - 328, 812 - 570), (492 - 328, 812 - 570)], fill=255)
        cutm = (np.asarray(cut) > 0) & (lum > 110)
        m = m & ~cutm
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

# 运行态合成验证：稳定底层 + 键盘 + 清理后的打字臂
AS = r"D:\qihei-typing-cat\assets"
base = Image.new("RGBA", (1200, 1143), (0, 0, 0, 0))
base.alpha_composite(Image.open(AS + r"\maidv3_desktop_base.png").convert("RGBA"), (0, 420))
kb = Image.open(AS + r"\maidv3_keyboard_cat.png").convert("RGBA")
kw = 640
kh = int(round(kb.height * kw / kb.width))
base.alpha_composite(kb.resize((kw, kh), Image.Resampling.LANCZOS), (230, 810))
for name, (x, y) in [("maidv3_type_arm_l", (328, 570)), ("maidv3_type_arm_r", (546, 558))]:
    base.alpha_composite(Image.open(OUT + "\\" + name + ".png").convert("RGBA"), (x, y))
bg = Image.new("RGBA", base.size, (42, 42, 50, 255))
bg.alpha_composite(base)
bg.convert("RGB").crop((250, 540, 900, 1143)).save(OUT + "\\runtime_idle_clean.png")
print("done", flush=True)
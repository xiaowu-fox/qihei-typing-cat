# -*- coding: utf-8 -*-
"""用 50_arms_hands 的干净原始手臂层配准到当前 maidv3 打字臂素材，生成无围裙/键帽的遮罩。"""
from PIL import Image
import numpy as np
from scipy import ndimage as ndi
from scipy import signal
import os, json, time

P = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new"
OUT = P + r"\90_preview\checks\clean_arms5"
os.makedirs(OUT, exist_ok=True)
SRC = P + r"\50_arms_hands"


def feats(arr):
    a = arr.astype(np.float32)
    r, g, b, al = a[..., 0], a[..., 1], a[..., 2], a[..., 3] / 255.0
    lum = 0.299 * r + 0.587 * g + 0.114 * b
    dark = (al > 0.5) & (lum < 150)
    skin = (al > 0.4) & (r > 195) & (r - g > 18) & (r - g < 75) & (r - b > 30) & (r - b < 100) & (g - b > 2) & (g - b < 55)
    return dark, skin, al


def best_align(src_dark, src_skin, tgt_dark, tgt_skin, scales, angles):
    H, W = tgt_dark.shape
    best = None
    td = tgt_dark.astype(np.float32)
    ts = tgt_skin.astype(np.float32)
    tarea = td.sum() + 2 * ts.sum()
    for sc in scales:
        for ang in angles:
            sd = ndi.zoom(src_dark.astype(np.float32), sc, order=1)
            ss = ndi.zoom(src_skin.astype(np.float32), sc, order=1)
            if ang:
                sd = ndi.rotate(sd, ang, reshape=True, order=1)
                ss = ndi.rotate(ss, ang, reshape=True, order=1)
            if sd.shape[0] > H + 40 or sd.shape[1] > W + 40:
                continue
            area = (sd > 0.5).sum() + 2 * (ss > 0.5).sum()
            if area < 20:
                continue
            cd = signal.fftconvolve(td, sd[::-1, ::-1], mode="full")
            cs = signal.fftconvolve(ts, ss[::-1, ::-1], mode="full")
            score = (cd + 2 * cs) / np.sqrt(area * tarea + 1e-6)
            idx = np.unravel_index(np.argmax(score), score.shape)
            val = score[idx]
            if best is None or val > best[0]:
                best = (val, sc, ang, idx, sd.shape)
    return best


def warp(src, sc, ang, idx, out_shape):
    a = ndi.zoom(src, sc, order=1)
    if ang:
        a = ndi.rotate(a, ang, reshape=True, order=1)
    H, W = out_shape
    canvas = np.zeros((H, W), np.float32)
    oy = idx[0] - a.shape[0] + 1
    ox = idx[1] - a.shape[1] + 1
    y0, x0 = max(0, oy), max(0, ox)
    y1, x1 = min(H, oy + a.shape[0]), min(W, ox + a.shape[1])
    if y1 > y0 and x1 > x0:
        canvas[y0:y1, x0:x1] = a[y0 - oy:y1 - oy, x0 - ox:x1 - ox]
    return canvas


JOBS = [("maidv3_type_arm_l", "v3_arm_type_l.png"),
        ("maidv3_type_arm_r", "v3_arm_type_r.png"),
        ("maidv3_mouse_stable_arm", "v3_arm_type_r.png")]

for name, srcname in JOBS:
    t0 = time.time()
    old = Image.open(r"D:\qihei-typing-cat\assets" + "\\" + name + ".png").convert("RGBA")
    src = Image.open(SRC + "\\" + srcname).convert("RGBA")
    # 原图先缩到 1/4，减少搜索成本
    src_small = src.resize((src.width // 4, src.height // 4), Image.Resampling.LANCZOS)
    sd, ss, sa = feats(np.asarray(src_small))
    td, ts, ta = feats(np.asarray(old))
    best = best_align(sd, ss, td, ts,
                      scales=np.linspace(0.55, 1.35, 17),
                      angles=np.linspace(-35, 35, 15))
    print(name, "coarse", best[:3], "shape", best[4], "t=%.1f" % (time.time() - t0), flush=True)
    val, sc, ang, idx, shp = best
    # 细调
    best2 = best_align(sd, ss, td, ts,
                       scales=np.linspace(sc * 0.94, sc * 1.06, 7),
                       angles=np.linspace(ang - 4, ang + 4, 9))
    print(name, "fine", best2[:3], flush=True)
    val, sc, ang, idx, shp = best2
    # 用最佳参数把干净原图 alpha  warp 到素材坐标（原图已缩小 4 倍，放大回素材分辨率）
    src_alpha = np.asarray(src_small)[..., 3].astype(np.float32) / 255.0
    mask = warp(src_alpha, sc, ang, idx, (old.height, old.width))
    mask = np.clip((mask - 0.25) / 0.5, 0, 1)
    mask = ndi.maximum_filter(mask, size=3)
    mask = ndi.gaussian_filter(mask, 0.8)
    newa = ta * np.clip(mask * 1.25, 0, 1)
    new = old.copy()
    new.putalpha(Image.fromarray((newa * 255).astype(np.uint8)))
    new.save(OUT + "\\" + name + ".png")
    ob = Image.new("RGBA", old.size, (36, 36, 44, 255)); ob.alpha_composite(old)
    nb = Image.new("RGBA", new.size, (36, 36, 44, 255)); nb.alpha_composite(new)
    comp = Image.new("RGB", (old.width * 2 + 20, old.height), (20, 20, 24))
    comp.paste(ob.convert("RGB"), (0, 0)); comp.paste(nb.convert("RGB"), (old.width + 20, 0))
    comp.save(OUT + "\\cmp_" + name + ".png")
    print(name, "old", int((np.asarray(old)[..., 3] > 40).sum()),
          "new", int((np.asarray(new)[..., 3] > 40).sum()), flush=True)
print("done", flush=True)
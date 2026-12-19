# -*- coding: utf-8 -*-
"""从稳定底层分离尾巴：仅擦除与独立尾巴素材同色的可见尾巴像素，身体被遮挡部分保留。
输出 base_notail 预览、遮罩覆盖图、重构误差。"""
from PIL import Image, ImageDraw
import numpy as np, os
from scipy import ndimage

AS = r"D:\qihei-typing-cat\assets"
OUT = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview\checks\tail_split"
os.makedirs(OUT, exist_ok=True)
base = Image.open(AS + r"\maidv3_desktop_base.png").convert("RGBA")
tail = Image.open(AS + r"\maidv3_tail.png").convert("RGBA")
BW, BH = base.size
sx, sy = BW / 1200.0, BH / 723.0
x0 = (815 - 430 * 0.32) * sx
y0 = (835 - 1390 * 0.32 - 420) * sy
w = 1389 * 0.32 * sx
h = 1697 * 0.32 * sy
layer = Image.new("RGBA", base.size, (0, 0, 0, 0))
layer.alpha_composite(tail.resize((int(round(w)), int(round(h))), Image.Resampling.LANCZOS),
                      (int(round(x0)), int(round(y0))))

b = np.asarray(base).astype(np.float32)
t = np.asarray(layer).astype(np.float32)
diff = np.abs(b[..., :3] - t[..., :3]).mean(axis=2)

# 可见尾巴 = 尾巴层不透明 & 颜色一致；身体覆盖处颜色必然不同，予以保留
same = (t[..., 3] > 8) & (b[..., 3] > 8) & (diff < 26)
strong = (t[..., 3] > 120) & (b[..., 3] > 200) & (diff < 14)
# 用强一致区域做种子，向弱一致区域生长，避免把颜色相近的裙子误当尾巴
lab, n = ndimage.label(strong)
print("strong components", n, "sizes", sorted(ndimage.sum(strong, lab, range(1, n + 1)), reverse=True)[:6])
sizes = ndimage.sum(strong, lab, range(1, n + 1))
keep = np.isin(lab, [i + 1 for i, s in enumerate(sizes) if s > 400])
grow = ndimage.binary_dilation(keep, iterations=3)
mask = same & grow
print("erase pixels", int(mask.sum()))

vis = base.convert("RGB").copy()
ov = np.asarray(vis).copy()
ov[mask] = (ov[mask] * 0.35 + np.array([255, 40, 40]) * 0.65).astype(np.uint8)
Image.fromarray(ov).save(OUT + r"\erase_mask_overlay.png")

notail = np.asarray(base).copy()
# 边缘做半透明过渡，避免硬切白边
soft = ndimage.binary_dilation(mask, iterations=1) & ~mask & (t[..., 3] > 8) & (diff < 40)
notail[..., 3] = np.where(mask, 0, notail[..., 3])
notail[..., 3] = np.where(soft, (notail[..., 3].astype(np.float32) * 0.35).astype(np.uint8), notail[..., 3])
notail_img = Image.fromarray(notail)
notail_img.save(OUT + r"\maidv3_desktop_base_notail.png")

prev = Image.new("RGBA", base.size, (40, 40, 48, 255))
prev.alpha_composite(notail_img)
prev.convert("RGB").save(OUT + r"\base_notail_preview.png")

recon = Image.new("RGBA", base.size, (0, 0, 0, 0))
recon.alpha_composite(layer)
recon.alpha_composite(notail_img)
r = np.asarray(recon).astype(np.float32)
bo = np.asarray(base).astype(np.float32)
both = (bo[..., 3] > 40)
dd = np.abs(r[..., :3] - bo[..., :3]).mean(axis=2)
print("recon RGB diff mean %.3f p99 %.2f; alpha mismatch px %d" % (
    dd[both].mean(), np.percentile(dd[both], 99), int((np.abs(r[..., 3] - bo[..., 3]) > 60).sum())))
rc = Image.new("RGBA", base.size, (40, 40, 48, 255))
rc.alpha_composite(recon)
rc.convert("RGB").save(OUT + r"\recon_preview.png")
print("done")
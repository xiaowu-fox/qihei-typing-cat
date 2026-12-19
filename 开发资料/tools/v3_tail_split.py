# -*- coding: utf-8 -*-
"""核对稳定底层中的尾巴是否与独立尾巴素材同源，并输出叠合对比。"""
from PIL import Image, ImageDraw
import numpy as np, os

AS = r"D:\qihei-typing-cat\assets"
OUT = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview\checks\tail_split"
os.makedirs(OUT, exist_ok=True)

base = Image.open(AS + r"\maidv3_desktop_base.png").convert("RGBA")
tail = Image.open(AS + r"\maidv3_tail.png").convert("RGBA")
BW, BH = base.size  # 1000x603，对应设计 1200x723，原点(0,420)
sx, sy = BW / 1200.0, BH / 723.0

# 代码中尾巴的设计矩形：pivotCanvas(815,835) pivotSource(430/1389,1390/1697) scale 0.32
dx0 = 815 - 430 * 0.32
dy0 = 835 - 1390 * 0.32
dw = 1389 * 0.32
dh = 1697 * 0.32
x0 = dx0 * sx
y0 = (dy0 - 420) * sy
w = dw * sx
h = dh * sy
print("tail rect in base pixels:", x0, y0, w, h)

layer = Image.new("RGBA", base.size, (0, 0, 0, 0))
tres = tail.resize((int(round(w)), int(round(h))), Image.Resampling.LANCZOS)
layer.alpha_composite(tres, (int(round(x0)), int(round(y0))))
layer.save(OUT + r"\tail_layer_on_base_grid.png")

b = np.asarray(base).astype(np.float32)
t = np.asarray(layer).astype(np.float32)
mask = (t[..., 3] > 40) & (b[..., 3] > 200)
print("tail overlap pixels", int(mask.sum()))
if mask.sum() > 100:
    diff = np.abs(b[..., :3] - t[..., :3]).mean(axis=2)
    v = diff[mask]
    print("RGB diff mean %.2f median %.2f p90 %.2f" % (v.mean(), np.median(v), np.percentile(v, 90)))
    close = (v < 26).mean()
    print("fraction close(<26): %.3f" % close)

vis = base.convert("RGB").copy()
d = ImageDraw.Draw(vis)
d.rectangle((x0, y0, x0 + w, y0 + h), outline=(255, 60, 60), width=3)
vis.save(OUT + r"\base_tail_rect.png")

# 左：底层 右：同源尾巴层 合成对比
comp = Image.new("RGBA", base.size, (40, 40, 48, 255))
comp.alpha_composite(base)
comp2 = Image.new("RGBA", base.size, (40, 40, 48, 255))
comp2.alpha_composite(layer)
comp2.alpha_composite(base)
side = Image.new("RGB", (BW * 2, BH))
side.paste(comp.convert("RGB"), (0, 0))
side.paste(comp2.convert("RGB"), (BW, 0))
side.save(OUT + r"\base_vs_tail_overlay.png")

# 原 tail 单独可视化
tv = Image.new("RGBA", tail.size, (40, 40, 48, 255))
tv.alpha_composite(tail)
tv.convert("RGB").save(OUT + r"\tail_asset.png")
print("saved to", OUT)
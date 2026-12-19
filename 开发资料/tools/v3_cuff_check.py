# -*- coding: utf-8 -*-
from PIL import Image, ImageDraw, ImageFont
P = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview"
OUT = P + r"\checks"
im = Image.open(P + r"\idle_aligned.png").convert("RGBA")
bg = Image.new("RGBA", im.size, (40, 40, 48, 255))
bg.alpha_composite(im)
im = bg.convert("RGB")
LEFT_CUFF = [(352, 796), (398, 786), (442, 794), (458, 816), (458, 846), (450, 868),
             (424, 884), (386, 886), (358, 872), (344, 848), (342, 820)]
RIGHT_CUFF = [(442, 848), (480, 838), (528, 844), (558, 858), (562, 876), (538, 892),
              (500, 898), (462, 890), (438, 874), (434, 858)]
font = ImageFont.truetype("consola.ttf", 15)
for name, box, poly in [("left", (300, 700, 560, 990), LEFT_CUFF), ("right", (400, 780, 680, 1000), RIGHT_CUFF)]:
    x0, y0, x1, y1 = box
    s = 3
    crop = im.crop((x0, y0 - 420, x1, y1 - 420)).resize(((x1 - x0) * s, (y1 - y0) * s), Image.Resampling.LANCZOS)
    d = ImageDraw.Draw(crop)
    pts = [((px - x0) * s, (py - y0) * s) for px, py in poly]
    d.line(pts + [pts[0]], fill=(0, 255, 0), width=3)
    for gx in range((x0 // 20) * 20, x1, 20):
        X = (gx - x0) * s
        d.line([(X, 0), (X, crop.height)], fill=(0, 150, 200), width=1)
        d.text((X + 2, 2), str(gx), fill=(0, 255, 255), font=font)
    for gy in range((y0 // 20) * 20, y1, 20):
        Y = (gy - y0) * s
        d.line([(0, Y), (crop.width, Y)], fill=(0, 150, 200), width=1)
        d.text((2, Y + 2), str(gy), fill=(255, 255, 0), font=font)
    crop.save(OUT + "\\cuffcheck_" + name + ".png")
print("ok")
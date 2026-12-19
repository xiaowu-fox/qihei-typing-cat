# -*- coding: utf-8 -*-
from PIL import Image, ImageDraw, ImageFont
P = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview"
OUT = P + r"\checks"
im = Image.open(P + r"\idle_aligned.png").convert("RGBA")
bg = Image.new("RGBA", im.size, (40, 40, 48, 255))
bg.alpha_composite(im)
im = bg.convert("RGB")
font = ImageFont.truetype("consola.ttf", 15)
for name, box in [("left", (300, 540, 620, 1010)), ("right", (520, 540, 830, 1040))]:
    x0, y0, x1, y1 = box
    crop = im.crop((x0, y0 - 420, x1, y1 - 420))
    s = 3
    crop = crop.resize((crop.width * s, crop.height * s), Image.Resampling.LANCZOS)
    d = ImageDraw.Draw(crop)
    for gx in range((x0 // 20) * 20, x1, 20):
        X = (gx - x0) * s
        d.line([(X, 0), (X, crop.height)], fill=(0, 200, 255), width=1)
        d.text((X + 2, 2), str(gx), fill=(0, 255, 255), font=font)
    for gy in range((y0 // 20) * 20, y1, 20):
        Y = (gy - y0) * s
        d.line([(0, Y), (crop.width, Y)], fill=(0, 200, 255), width=1)
        d.text((2, Y + 2), str(gy), fill=(255, 255, 0), font=font)
    crop.save(OUT + "\\armgrid_" + name + ".png")
    print(name, crop.size)
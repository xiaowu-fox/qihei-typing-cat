# -*- coding: utf-8 -*-
from PIL import Image, ImageDraw
import os
A = r"D:\qihei-typing-cat\assets\maidv3_keyboard_cat.png"
OUT = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview\checks"
im = Image.open(A).convert("RGBA")
bg = Image.new("RGBA", im.size, (255, 255, 255, 255))
bg.alpha_composite(im)
im = bg.convert("RGB")
d = ImageDraw.Draw(im)
for x in range(0, 2250, 50):
    d.line((x, 0, x, 1047), fill=(255, 0, 0) if x % 200 == 0 else (0, 200, 255), width=2 if x % 200 == 0 else 1)
    d.text((x + 2, 4), str(x), fill=(255, 0, 0))
for y in range(0, 1047, 50):
    d.line((0, y, 2250, y), fill=(255, 0, 0) if y % 200 == 0 else (0, 200, 255), width=2 if y % 200 == 0 else 1)
    d.text((4, y + 2), str(y), fill=(255, 0, 0))
for i, (x0, x1) in enumerate([(0, 800), (750, 1550), (1500, 2250)]):
    crop = im.crop((x0, 0, x1, 1047))
    crop = crop.resize((int((x1 - x0) * 1.3), int(1047 * 1.3)), Image.Resampling.LANCZOS)
    crop.save(os.path.join(OUT, "kb50_part%d.png" % i))
print("ok")
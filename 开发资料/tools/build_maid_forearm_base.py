# -*- coding: utf-8 -*-
"""Use the existing local inpaint only inside cuff/wrist regions, keeping the
clean aligned no-hand plate everywhere else. The moving full-forearm layer
covers this area at rest; this merely prevents a second fixed cuff while it
rotates."""
from pathlib import Path
import cv2
import numpy as np
from PIL import Image, ImageFilter

ROOT = Path(r"D:\qihei-typing-cat")
A = ROOT / "assets"

base = Image.open(A / "maid_base_layered.png").convert("RGBA")
repair = Image.open(A / "maid_base_forearms.png").convert("RGBA")
W, H = base.size

mask = Image.new("L", (W, H), 0)
d = ImageDraw = None
from PIL import ImageDraw
draw = ImageDraw.Draw(mask)
polys = [
    [(337, 620), (445, 618), (459, 654), (449, 690), (350, 694), (330, 660)],
    [(575, 620), (686, 618), (704, 654), (692, 690), (596, 694), (574, 660)],
]
for p in polys:
    draw.polygon(p, fill=255)

# wrist/skin remnants below the cuffs in the aligned no-hand plate
arr = np.array(base.convert("RGB"))
hsv = cv2.cvtColor(arr, cv2.COLOR_RGB2HSV)
r, g, b = arr[:, :, 0], arr[:, :, 1], arr[:, :, 2]
skin = ((hsv[:, :, 0] >= 3) & (hsv[:, :, 0] <= 22) &
        (hsv[:, :, 1] >= 15) & (hsv[:, :, 1] <= 125) &
        (hsv[:, :, 2] >= 150) & (r > 210) & (g > 150) & (b > 130) &
        (r >= g) & (g >= b) & ((r.astype(np.int16) - b.astype(np.int16)) < 110))
skin_mask = np.zeros((H, W), np.uint8)
skin_mask[650:715, 310:470] = skin[650:715, 310:470]
skin_mask[650:715, 530:710] = skin[650:715, 530:710]
kernel = cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (5, 5))
skin_mask = cv2.dilate(skin_mask, kernel, iterations=3)
mask_np = np.array(mask)
mask_np = cv2.bitwise_or(mask_np, skin_mask)
mask_np = cv2.GaussianBlur(mask_np, (9, 9), 0)
mask = Image.fromarray(mask_np, "L")

out = base.copy()
out.paste(repair, (0, 0), mask)
out.save(A / "maid_base_forearm_ik.png")

qa = out.convert("RGB")
qa.crop((280, 560, 740, 760)).resize((1380, 600), Image.Resampling.NEAREST).save(
    ROOT / "开发资料" / "概念图" / "maid_forearm_ik_base_v1.png")
print("saved maid_base_forearm_ik.png")

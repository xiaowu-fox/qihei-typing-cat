# -*- coding: utf-8 -*-
"""Composite an AI-generated no-cuff repair only inside the maid cuff/wrist
regions. The original keyboard and all pixels outside the feathered masks are
preserved exactly.
"""
from pathlib import Path

import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

ROOT = Path(r"D:\qihei-typing-cat")
ASSETS = ROOT / "assets"
QA = ROOT / "开发资料" / "概念图"

base = Image.open(ASSETS / "maid_base_layered.png").convert("RGBA")
repair_src = Image.open(QA / "maid_cuff_repair_ai_v1.png").convert("RGBA")
repair = repair_src.resize((510, 210), Image.Resampling.LANCZOS)
repair_full = Image.new("RGBA", base.size, (0, 0, 0, 0))
repair_full.alpha_composite(repair, (250, 500))

W, H = base.size
mask = Image.new("L", (W, H), 0)
draw = ImageDraw.Draw(mask)

# White cuffs and wrist stubs. Keep the lower boundary at the keyboard's
# original top frame; keyboard pixels are never replaced.
polys = [
    [(326, 620), (421, 612), (446, 640), (438, 666), (421, 676),
     (344, 678), (321, 661), (315, 642)],
    [(579, 612), (674, 620), (685, 642), (679, 661), (656, 678),
     (579, 676), (562, 666), (554, 640)],
]
for poly in polys:
    draw.polygon(poly, fill=255)

# Add only skin-colored wrist remnants, restricted above the keyboard frame.
arr = np.array(base.convert("RGB"))
hsv = cv2.cvtColor(arr, cv2.COLOR_RGB2HSV)
r, g, b = arr[:, :, 0], arr[:, :, 1], arr[:, :, 2]
skin = (
    (hsv[:, :, 0] >= 3) & (hsv[:, :, 0] <= 22) &
    (hsv[:, :, 1] >= 15) & (hsv[:, :, 1] <= 130) &
    (hsv[:, :, 2] >= 150) &
    (r > 205) & (g > 145) & (b > 125) &
    (r >= g) & (g >= b)
)
skin_mask = np.zeros((H, W), np.uint8)
skin_mask[648:676, 315:455] = skin[648:676, 315:455]
skin_mask[648:676, 545:690] = skin[648:676, 545:690]
kernel = cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (5, 5))
skin_mask = cv2.dilate(skin_mask, kernel, iterations=2)

mask_np = np.maximum(np.array(mask), skin_mask)
# Do not touch the keyboard top frame/keycaps.
keyboard_guard = np.zeros((H, W), np.uint8)
keyboard_guard[677:H, :] = 255
mask_np[keyboard_guard > 0] = 0
mask_np = cv2.GaussianBlur(mask_np, (7, 7), 0)
mask = Image.fromarray(mask_np, "L")

out = base.copy()
out.paste(repair_full, (0, 0), mask)
out.save(ASSETS / "maid_base_no_cuffs_ai_v1.png")

crop_box = (270, 560, 735, 725)
qa = out.convert("RGB").crop(crop_box)
qa.resize((1395, 495), Image.Resampling.NEAREST).save(
    QA / "maid_no_cuffs_ai_v1_crop.png"
)
print("saved maid_base_no_cuffs_ai_v1.png")

# -*- coding: utf-8 -*-
"""Narrow cuff/wrist cleanup for maid IK.

Keep the original upper sleeves, apron and skirt. Only replace the fixed
white cuffs and wrist/hand stubs that would otherwise remain visible after
the moving forearm rotates.
"""
from pathlib import Path

import cv2
import numpy as np
from PIL import Image, ImageDraw

ROOT = Path(r"D:\qihei-typing-cat")
ASSETS = ROOT / "assets"
QA = ROOT / "开发资料" / "概念图"

base = Image.open(ASSETS / "maid_base_layered.png").convert("RGBA")
repair = Image.open(QA / "maid_cuff_repair_ai_v1.png").convert("RGBA")
repair = repair.resize((510, 210), Image.Resampling.LANCZOS)
repair_full = Image.new("RGBA", base.size, (0, 0, 0, 0))
repair_full.alpha_composite(repair, (250, 500))

W, H = base.size
mask = Image.new("L", (W, H), 0)
draw = ImageDraw.Draw(mask)

polys = [
    [(326, 618), (421, 610), (447, 638), (443, 660), (430, 676),
     (421, 686), (344, 688), (326, 674), (315, 650), (318, 632)],
    [(579, 610), (674, 618), (682, 632), (685, 650), (674, 674),
     (656, 688), (579, 686), (570, 676), (557, 660), (553, 638)],
]
for poly in polys:
    draw.polygon(poly, fill=255)

# Explicit wrist/skin color cleanup inside the same lower cuff zones.
arr = np.array(base.convert("RGB"))
hsv = cv2.cvtColor(arr, cv2.COLOR_RGB2HSV)
r, g, b = arr[:, :, 0], arr[:, :, 1], arr[:, :, 2]
skin = (
    (hsv[:, :, 0] >= 3) & (hsv[:, :, 0] <= 22) &
    (hsv[:, :, 1] >= 12) & (hsv[:, :, 1] <= 135) &
    (hsv[:, :, 2] >= 145) &
    (r > 200) & (g > 140) & (b > 120) &
    (r >= g) & (g >= b)
)
skin_np = np.zeros((H, W), np.uint8)
skin_np[650:687, 315:455] = skin[650:687, 315:455]
skin_np[650:687, 545:690] = skin[650:687, 545:690]
skin_np = cv2.dilate(skin_np, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (5, 5)), 2)

mask_np = np.maximum(np.array(mask), skin_np)
mask_np = cv2.GaussianBlur(mask_np, (5, 5), 0)
# Never repaint keycaps; the gray keyboard rim can be reconstructed.
mask_np[687:H, :] = 0

out = base.copy()
out.paste(repair_full, (0, 0), Image.fromarray(mask_np, "L"))
out.save(ASSETS / "maid_base_no_cuffs_ai_v3.png")

out.convert("RGB").crop((270, 560, 735, 725)).resize(
    (1395, 495), Image.Resampling.NEAREST
).save(QA / "maid_no_cuffs_ai_v3_crop.png")
print("saved maid_base_no_cuffs_ai_v3.png")

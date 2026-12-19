# -*- coding: utf-8 -*-
"""Broad elbow-to-keyboard repair masks for the maid IK base.

The moving forearm layer owns everything below the elbow at runtime. The
static plate therefore must not retain the original forearm/cuff/hand stub.
Only the two lower-arm regions are replaced; the keyboard and head are
pixel-preserved.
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

# Broad lower-arm silhouettes, from just below the elbow to the keyboard rim.
left_arm = [
    (326, 584), (374, 570), (424, 578), (445, 612),
    (455, 646), (443, 684), (337, 688), (315, 657),
    (304, 625), (312, 600),
]
right_arm = [
    (576, 578), (626, 570), (674, 584), (688, 600),
    (696, 625), (685, 657), (663, 688), (557, 684),
    (545, 646), (555, 612),
]
draw.polygon(left_arm, fill=255)
draw.polygon(right_arm, fill=255)

mask_np = np.array(mask)
# Feather the dress-side boundary, but keep the keyboard cut crisp.
mask_np = cv2.GaussianBlur(mask_np, (9, 9), 0)
# Preserve the original orange keycaps and lower keyboard after removing the
# wrist stubs that overlap the gray top frame.
mask_np[686:H, :] = 0
mask = Image.fromarray(mask_np, "L")

out = base.copy()
out.paste(repair_full, (0, 0), mask)
out.save(ASSETS / "maid_base_no_forearms_ai_v2.png")

crop_box = (270, 545, 735, 725)
out.convert("RGB").crop(crop_box).resize((1395, 540), Image.Resampling.NEAREST).save(
    QA / "maid_no_forearms_ai_v2_crop.png"
)
print("saved maid_base_no_forearms_ai_v2.png")

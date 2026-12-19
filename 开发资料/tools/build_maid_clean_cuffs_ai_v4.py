# -*- coding: utf-8 -*-
"""Use the tight forearm cutout alpha as the static-base repair mask.

This removes exactly the fixed sleeve/cuff/wrist silhouette above the
keyboard without replacing the surrounding skirt or apron.
"""
from pathlib import Path
import json

import cv2
import numpy as np
from PIL import Image, ImageFilter

ROOT = Path(r"D:\qihei-typing-cat")
ASSETS = ROOT / "assets"
QA = ROOT / "开发资料" / "概念图"

base = Image.open(ASSETS / "maid_base_layered.png").convert("RGBA")
repair = Image.open(QA / "maid_cuff_repair_ai_v1.png").convert("RGBA")
repair = repair.resize((510, 210), Image.Resampling.LANCZOS)
repair_full = Image.new("RGBA", base.size, (0, 0, 0, 0))
repair_full.alpha_composite(repair, (250, 500))

offsets = json.loads((ASSETS / "maid_forearm_offsets.json").read_text(encoding="utf-8"))
W, H = base.size
mask = Image.new("L", (W, H), 0)

for side in ("l", "r"):
    x0, y0, w, h = offsets[side]["crop"]
    arm = Image.open(ASSETS / f"maid_forearm_{side}_cut.png").convert("RGBA")
    alpha = arm.getchannel("A")
    # Expand slightly to cover source anti-aliased outline and wrist shadow.
    alpha = alpha.filter(ImageFilter.MaxFilter(5))
    mask.paste(alpha, (x0, y0))

mask_np = np.array(mask)
# Only the part above the keyboard top row belongs to the character plate.
mask_np[688:H, :] = 0
mask_np = cv2.GaussianBlur(mask_np, (3, 3), 0)
mask_np[688:H, :] = 0

out = base.copy()
out.paste(repair_full, (0, 0), Image.fromarray(mask_np, "L"))
out.save(ASSETS / "maid_base_no_cuffs_ai_v4.png")
out.convert("RGB").crop((270, 545, 735, 725)).resize(
    (1395, 540), Image.Resampling.NEAREST
).save(QA / "maid_no_cuffs_ai_v4_crop.png")
print("saved maid_base_no_cuffs_ai_v4.png")

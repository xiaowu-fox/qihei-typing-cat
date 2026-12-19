# -*- coding: utf-8 -*-
"""Tight arm-only cutouts for maid IK.

The original forearm crops are rectangles that also contain skirt/apron
pixels. Rotating those rectangles made the dress appear to move. These
polygons keep the black sleeve, white cuff and hand while dropping nearby
dress/frill/background pixels. Coordinates are source 1000x909 pixels.
"""
from pathlib import Path
import json

from PIL import Image, ImageDraw, ImageFilter

ROOT = Path(r"D:\qihei-typing-cat")
ASSETS = ROOT / "assets"
QA = ROOT / "开发资料" / "概念图"

offsets = json.loads((ASSETS / "maid_forearm_offsets.json").read_text(encoding="utf-8"))

POLYS = {
    "l": [
        (347, 570), (433, 570), (443, 596), (454, 624), (458, 646),
        (448, 662), (438, 670), (452, 682), (466, 700), (470, 715),
        (464, 729), (452, 735), (443, 733), (435, 743), (421, 745),
        (408, 739), (397, 740), (383, 733), (371, 721), (361, 704),
        (354, 684), (348, 668), (333, 663), (323, 650), (318, 632),
        (321, 612), (331, 592),
    ],
    "r": [
        (578, 570), (638, 570), (643, 590), (650, 610), (656, 632),
        (654, 650), (642, 663), (626, 670), (617, 677), (610, 694),
        (602, 712), (590, 728), (578, 737), (568, 735), (558, 743),
        (544, 744), (533, 737), (524, 738), (514, 728), (508, 712),
        (510, 692), (517, 674), (529, 661), (544, 653), (562, 648),
        (571, 628), (575, 604),
    ],
}

for side in ("l", "r"):
    info = offsets[side]
    x0, y0, w, h = info["crop"]
    src = Image.open(ASSETS / f"maid_forearm_{side}.png").convert("RGBA")
    if src.size != (w, h):
        raise SystemExit(f"{side} size mismatch: {src.size} != {(w, h)}")

    mask = Image.new("L", (w, h), 0)
    local_poly = [(x - x0, y - y0) for x, y in POLYS[side]]
    ImageDraw.Draw(mask).polygon(local_poly, fill=255)
    # Soften only the cut edge; keep anime line art crisp.
    mask = mask.filter(ImageFilter.GaussianBlur(0.7))

    out = src.copy()
    original_alpha = out.getchannel("A")
    combined = Image.eval(original_alpha, lambda a: a)
    # Multiply original alpha by the hand-drawn arm silhouette.
    import numpy as np
    a = (np.array(original_alpha, dtype=np.float32) *
         np.array(mask, dtype=np.float32) / 255.0)
    out.putalpha(Image.fromarray(a.astype("uint8"), "L"))
    out.save(ASSETS / f"maid_forearm_{side}_cut.png")

    checker = Image.new("RGBA", (w * 4, h * 4), (255, 255, 255, 255))
    cd = ImageDraw.Draw(checker)
    for yy in range(0, h * 4, 20):
        for xx in range(0, w * 4, 20):
            if (xx // 20 + yy // 20) % 2 == 0:
                cd.rectangle((xx, yy, xx + 19, yy + 19), fill=(235, 235, 235, 255))
    big = out.resize((w * 4, h * 4), Image.Resampling.NEAREST)
    checker.alpha_composite(big)
    checker.save(QA / f"maid_forearm_{side}_cut_preview_v1.png")

print("saved tight forearm cutouts")

# -*- coding: utf-8 -*-
from pathlib import Path
import cv2
import numpy as np
from PIL import Image

ROOT = Path(r"D:\qihei-typing-cat")
A = ROOT / "assets"
C = ROOT / "开发资料" / "概念图"

# 1) merged clean body/keyboard + no-iris head plate
body = Image.open(C / "maid_nohands_aligned.png").convert("RGBA")
orig = Image.open(A / "maid_art.png").convert("RGBA")
body.putalpha(orig.getchannel("A"))
head = Image.open(A / "maid_base_eyes.png").convert("RGBA")
arr = np.array(head)
alpha = arr[:, :, 3].astype(np.float32)
fade = np.ones(909, dtype=np.float32)
for y in range(405, 438):
    fade[y] = max(0.0, (438 - y) / 33.0)
fade[438:] = 0
arr[:, :, 3] = (alpha * fade[:, None]).astype(np.uint8)
body.alpha_composite(Image.fromarray(arr))
body.save(A / "maid_base_layered.png")

# 2) hand-only layers from forearm extraction. Keep skin + nearby dark outline,
#    but drop the white cuff so the fixed cuff in the body plate does not duplicate.
for side in ("l", "r"):
    src = Image.open(A / f"maid_forearm_{side}.png").convert("RGBA")
    a = np.array(src)
    rgb = a[:, :, :3]
    hsv = cv2.cvtColor(rgb, cv2.COLOR_RGB2HSV)
    r, g, b = rgb[:, :, 0], rgb[:, :, 1], rgb[:, :, 2]
    skin = (
        (hsv[:, :, 0] >= 3) & (hsv[:, :, 0] <= 22) &
        (hsv[:, :, 1] >= 18) & (hsv[:, :, 1] <= 125) &
        (hsv[:, :, 2] >= 165) &
        (r > 215) & (g > 155) & (b > 135) &
        (r >= g) & (g >= b) &
        ((r.astype(np.int16) - b.astype(np.int16)) < 105)
    ).astype(np.uint8) * 255
    # cuff/hand boundary is around local y=80; never select upper sleeve.
    skin[:72, :] = 0
    kernel = cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (5, 5))
    skin = cv2.morphologyEx(skin, cv2.MORPH_CLOSE, kernel, iterations=2)
    skin = cv2.morphologyEx(skin, cv2.MORPH_OPEN, kernel, iterations=1)
    n, labels, stats, _ = cv2.connectedComponentsWithStats(skin, 8)
    keep = np.zeros_like(skin)
    for i in range(1, n):
        if stats[i, cv2.CC_STAT_AREA] >= 350:
            keep[labels == i] = 255
    # expand to include the dark cartoon outline around the hand.
    keep = cv2.dilate(keep, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (5, 5)), iterations=2)
    keep = cv2.bitwise_and(keep, (a[:, :, 3] > 20).astype(np.uint8) * 255)
    keep = cv2.GaussianBlur(keep, (3, 3), 0.6)
    out = a.copy()
    out[:, :, 3] = (keep.astype(np.float32) * (a[:, :, 3].astype(np.float32) / 255.0)).astype(np.uint8)
    Image.fromarray(out).save(A / f"maid_hand_ik_{side}.png")
    print(side, "saved", int((keep > 20).sum()))

# -*- coding: utf-8 -*-
"""复核 maidv3 打字手/键位锚点/遮罩的离线合成小工具（仅开发用）。"""
from PIL import Image, ImageDraw
import os

ROOT = r"D:\qihei-typing-cat"
A = os.path.join(ROOT, "assets")
OUT = os.path.join(ROOT, r"开发资料\分层源文件\maid_rig_v3_all_new\90_preview\checks")
os.makedirs(OUT, exist_ok=True)

W, H = 1200, 1143
S = 1.0


def load(name):
    return Image.open(os.path.join(A, name)).convert("RGBA")


def canvas():
    return Image.new("RGBA", (W, H), (0, 0, 0, 0))


def paste(c, im, box):
    x, y, w, h = box
    im2 = im.resize((max(1, round(w)), max(1, round(h))), Image.Resampling.LANCZOS)
    c.alpha_composite(im2, (round(x), round(y)))


def idle_scene():
    c = canvas()
    paste(c, load("maidv3_desktop_base.png"), (0, 420, 1200, 723))
    paste(c, load("maidv3_keyboard_cat.png"), (230, 810, 640, 297.8133))
    paste(c, load("maidv3_type_arm_l.png"), (328, 570, 265, 421))
    paste(c, load("maidv3_type_arm_r.png"), (546, 558, 228, 463))
    return c


QP = [(610,270),(735,280),(855,290),(985,305),(1110,315),
      (1240,325),(1370,340),(1490,350),(1600,365),(1730,375)]
AP = [(520,370),(650,390),(790,405),(920,420),(1050,440),
      (1190,450),(1320,470),(1460,485),(1590,500)]
ZP = [(550,500),(700,515),(840,530),(970,550),(1110,565),(1250,585),(1390,600)]


def src_to_design(sx, sy):
    return (230 + sx * (640.0 / 2250.0), 810 + sy * (297.8133 / 1047.0))


if __name__ == "__main__":
    c = idle_scene()
    c.save(os.path.join(OUT, "check_idle_1200.png"))
    # anchors overlay
    o = c.copy()
    d = ImageDraw.Draw(o)
    for row, pts in (("Q", QP), ("A", AP), ("Z", ZP)):
        for i, (sx, sy) in enumerate(pts):
            x, y = src_to_design(sx, sy)
            d.ellipse((x-3, y-3, x+3, y+3), fill=(255, 0, 0, 255))
            d.text((x+4, y-10), "%s%d" % (row, i), fill=(0, 0, 255, 255))
    o.crop((230, 780, 900, 1120)).resize((1340, 680), Image.Resampling.LANCZOS).save(
        os.path.join(OUT, "check_anchors_old.png"))
    # arm layers isolated
    for n in ("maidv3_type_arm_l.png", "maidv3_type_arm_r.png"):
        im = load(n)
        bg = Image.new("RGBA", im.size, (40, 36, 48, 255))
        bg.alpha_composite(im)
        bg.save(os.path.join(OUT, "iso_" + n))
    print("ok")
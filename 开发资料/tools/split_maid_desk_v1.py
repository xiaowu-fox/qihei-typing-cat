# -*- coding: utf-8 -*-
"""Split the maid base into a sliding body layer and a fixed desk layer.

The AI artwork has chair/body/keyboard/mouse baked into one PNG.  For mouse
mode we only need a small horizontal body/chair lean while the keyboard stays
put.  A hard desk mask is enough at runtime because the desk layer is aligned
exactly over the hole in the body layer at rest.
"""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFilter

ROOT = Path(r"D:\qihei-typing-cat")
SRC = ROOT / "assets" / "maid_base_no_cuffs_ai_v3.png"
BODY_OUT = ROOT / "assets" / "maid_body_slide_v1.png"
DESK_OUT = ROOT / "assets" / "maid_desk_fixed_v1.png"

# Source-art pixel coordinates (1000x909).
KEYBOARD = [
    (205, 674), (932, 660), (955, 690), (982, 837),
    (970, 880), (940, 900), (220, 906), (198, 881), (196, 828),
]
MOUSE_BOX = (38, 672, 197, 866)
CABLE = [
    (0, 674), (30, 674), (60, 681), (85, 694), (108, 704),
]

def main():
    im = Image.open(SRC).convert("RGBA")
    w, h = im.size
    mask = Image.new("L", (w, h), 0)
    d = ImageDraw.Draw(mask)
    d.polygon(KEYBOARD, fill=255)
    d.ellipse(MOUSE_BOX, fill=255)
    # Cable enters from the left edge; a thick soft-looking stroke is covered
    # by the desk layer while the matching hole in the body is harmless.
    d.line(CABLE, fill=255, width=9, joint="curve")
    mask = mask.filter(ImageFilter.GaussianBlur(0.8))

    desk_alpha = mask
    body_alpha = Image.eval(mask, lambda a: 255 - a)

    r, g, b, a = im.split()
    desk = Image.merge("RGBA", (r, g, b, Image.composite(a, Image.new("L", (w, h), 0), desk_alpha)))
    body = Image.merge("RGBA", (r, g, b, Image.composite(a, Image.new("L", (w, h), 0), body_alpha)))

    body.save(BODY_OUT)
    desk.save(DESK_OUT)

    # QA preview on a checkerboard-like light background.
    bg = Image.new("RGBA", (w, h), (245, 245, 248, 255))
    bg.alpha_composite(body)
    bg.alpha_composite(desk)
    qa = ROOT / "开发资料" / "概念图" / "maid_desk_split_v1.png"
    bg.convert("RGB").save(qa)
    print(BODY_OUT)
    print(DESK_OUT)
    print(qa)

if __name__ == "__main__":
    main()

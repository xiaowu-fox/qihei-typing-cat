# -*- coding: utf-8 -*-
from PIL import Image
import os
A = r'D:\qihei-typing-cat\assets'
OUT = r'D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview\checks'
W, H = 1200, 1143


def load(n):
    return Image.open(os.path.join(A, n)).convert('RGBA')


def paste(c, im, x, y, w, h):
    im2 = im.resize((round(w), round(h)), Image.Resampling.LANCZOS)
    c.alpha_composite(im2, (round(x), round(y)))


c = Image.new('RGBA', (W, H), (0, 0, 0, 0))
paste(c, load('maidv3_desktop_base.png'), 0, 420, 1200, 723)
c.save(os.path.join(OUT, 'layers_base_only.png'))
c2 = c.copy()
paste(c2, load('maidv3_keyboard_cat.png'), 230, 810, 640, 297.8133)
c2.save(os.path.join(OUT, 'layers_base_kb.png'))
c3 = c2.copy()
arm = load('maidv3_mouse_arm_cat.png')
w = 2252 * 0.306
h = 1361 * 0.306
x = 600 - 1386 * 0.306
y = 553 - 40 * 0.306
paste(c3, arm, x, y, w, h)
c3.save(os.path.join(OUT, 'layers_base_kb_mousearm.png'))
print(x, y, w, h)
# -*- coding: utf-8 -*-
from PIL import Image
import numpy as np
A = r"D:\qihei-typing-cat\assets"
for name, rect in [("maidv3_type_arm_l.png", (328, 570, 265, 421)),
                   ("maidv3_type_arm_r.png", (546, 558, 228, 463)),
                   ("maidv3_mouse_stable_arm.png", (542, 554, 236, 471))]:
    im = Image.open(A + "\\" + name).convert("RGBA")
    a = np.asarray(im).astype(np.float32)
    alpha = a[..., 3]
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    skin = (alpha > 200) & (r > 190) & (r - g > 8) & (r - g < 90) & (g - b > 0) & (g - b < 60) & (b > 110)
    ys, xs = np.nonzero(skin)
    print("==", name, im.size, "skin px", len(xs))
    if len(xs):
        print("  bbox in img:", xs.min(), ys.min(), xs.max(), ys.max())
        rx, ry, rw, rh = rect
        for label, (px, py) in [("centroid", (xs.mean(), ys.mean())),
                                ("bottom-center", (xs[ys > np.percentile(ys, 92)].mean(), np.percentile(ys, 97)))]:
            dx = rx + px * rw / im.size[0]
            dy = ry + py * rh / im.size[1]
            sx = (dx - 230) * 2250 / 640
            sy = (dy - 810) * 1047 / 297.81333333333333
            print("  %s design=(%.0f,%.0f) source=(%.0f,%.0f)" % (label, dx, dy, sx, sy))
    # alpha 总包围盒
    ys2, xs2 = np.nonzero(alpha > 60)
    print("  alpha bbox img:", xs2.min(), ys2.min(), xs2.max(), ys2.max())
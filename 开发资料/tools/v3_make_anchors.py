# -*- coding: utf-8 -*-
"""maidv3 新键盘锚点表：主键区手工标定（落在实测键帽顶部），特殊键吸附到最近实测键帽。
输出 key_anchors.json / C# 数组 / 叠加校验图。"""
from PIL import Image, ImageDraw, ImageFont
import numpy as np
import json, os

AS = r"D:\qihei-typing-cat\assets"
OUT = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview\checks"
PEAKS = [(437,35),(539,56),(643,78),(766,116),(494,128),(896,143),(1036,146),(704,178),(831,191),(329,209),
(954,214),(1078,240),(582,263),(724,264),(1200,269),(1694,286),(846,293),(320,301),(1322,308),(1821,313),
(972,315),(447,329),(1455,332),(1960,336),(1090,357),(570,359),(1587,359),(2020,361),(2120,367),(704,371),
(253,383),(1215,386),(1721,387),(1937,392),(828,399),(963,410),(1347,410),(1858,413),(451,422),(593,430),
(1480,437),(1083,454),(2078,455),(715,464),(1614,464),(78,465),(186,465),(308,480),(1210,485),(1748,490),
(844,493),(427,502),(1346,506),(1813,507),(978,513),(1483,524),(1936,531),(546,533),(2036,548),
(1103,551),(1611,564),(1243,569),(661,572),(1384,585),(1750,591),(793,598),(922,619),
(1513,632),(1995,642),(1048,654),(1659,654),(1183,681),(1723,687),(1325,691),(1805,696),(1962,726),
(1453,731),(1739,764),(1588,765),(1825,824),(1918,832)]

LETTERS = {
    'Q': (447,329), 'W': (570,359), 'E': (704,371), 'R': (828,399), 'T': (963,410),
    'Y': (1083,454), 'U': (1210,485), 'I': (1346,506), 'O': (1483,524), 'P': (1611,564),
    'A': (593,430), 'S': (715,464), 'D': (844,493), 'F': (978,513), 'G': (1103,551),
    'H': (1243,569), 'J': (1384,585), 'K': (1513,632), 'L': (1659,654),
    'Z': (427,502), 'X': (546,533), 'C': (661,572), 'V': (793,598), 'B': (922,619),
    'N': (1048,654), 'M': (1183,681),
}
DIGITS = {'1': (500,235), '2': (724,264), '3': (846,293), '4': (972,315), '5': (1090,357),
          '6': (1215,386), '7': (1347,410), '8': (1480,437), '9': (1614,464), '0': (1748,490)}
SPECIAL = {
    0x20: ((1250,185), 600, "Space"), 0x0D: ((1962,726), 130, "Enter"),
    0x08: ((1930,520), 170, "Backspace"), 0x09: ((320,301), 110, "Tab"),
    0x14: ((350,400), 200, "CapsLock"), 0xA0: ((308,480), 110, "LShift"),
    0xA1: ((1739,764), 120, "RShift"), 0xA2: ((766,116), 110, "LCtrl"),
    0xA3: ((1825,824), 150, "RCtrl"), 0xA4: ((896,143), 110, "LAlt"),
    0xA5: ((1694,286), 110, "RAlt"), 0x5B: ((704,178), 110, "LWin"),
    0x1B: ((150,465), 110, "Esc"),
    0x25: ((437,35), 100, "Left"), 0x26: ((539,56), 100, "Up"),
    0x27: ((643,78), 100, "Right"), 0x28: ((494,128), 100, "Down"),
    0xBD: ((1694,286), 110, "-"), 0xBB: ((1821,313), 110, "="),
    0xDB: ((1750,591), 110, "["), 0xDD: ((1960,336), 110, "]"),
    0xDC: ((2020,361), 110, "backslash"), 0xBA: ((1723,687), 110, ";"),
    0xDE: ((1805,696), 110, "quote"), 0xBC: ((1325,691), 110, "comma"),
    0xBE: ((1453,731), 110, "."), 0xBF: ((1588,765), 110, "/"),
    0xC0: ((329,209), 110, "backtick"),
    0x70: ((831,191), 100, "F1"), 0x71: ((954,214), 100, "F2"),
    0x72: ((1078,240), 100, "F3"), 0x73: ((1200,269), 100, "F4"),
    0x74: ((1322,308), 100, "F5"), 0x75: ((1455,332), 100, "F6"),
    0x76: ((1587,359), 100, "F7"), 0x77: ((1721,387), 100, "F8"),
    0x78: ((1900,400), 100, "F9"), 0x79: ((2078,455), 100, "F10"),
    0x7A: ((1858,413), 100, "F11"), 0x7B: ((2120,367), 100, "F12"),
}
SNAP_EXTRA = {
    0x2D: (1660,690, "Insert"), 0x2E: (1780,705, "Delete"), 0x24: (1660,575, "Home"),
    0x23: (1780,590, "End"), 0x21: (1900,600, "PgUp"), 0x22: (1900,720, "PgDn"),
    0x2C: (1700,470, "PrintScreen"), 0x91: (1820,480, "ScrollLock"), 0x13: (1940,490, "Pause"),
    0x5D: (1821,313, "Menu"),
    0x60: (1690,735, "Num0"), 0x61: (1720,465, "Num1"), 0x62: (1840,480, "Num2"),
    0x63: (1950,500, "Num3"), 0x64: (1710,350, "Num4"), 0x65: (1830,365, "Num5"),
    0x66: (1950,380, "Num6"), 0x67: (1680,260, "Num7"), 0x68: (1800,275, "Num8"),
    0x69: (1920,290, "Num9"), 0x6E: (1930,720, "NumDot"), 0x6F: (2030,345, "NumDiv"),
    0x6A: (2030,480, "NumMul"), 0x6D: (2030,600, "NumSub"), 0x6B: (1950,510, "NumAdd"),
    0x90: (1680,600, "NumLock"),
}


def snap(p):
    best = min(PEAKS, key=lambda q: (q[0] - p[0]) ** 2 + (q[1] - p[1]) ** 2)
    return best


anchors = {}
for ch, p in LETTERS.items():
    anchors[chr(ord(ch) + 32)] = {"p": p, "w": 120, "label": ch}
for ch, p in DIGITS.items():
    anchors[ch] = {"p": p, "w": 120, "label": ch}
for vk, (p, w, label) in SPECIAL.items():
    anchors[str(vk)] = {"p": p, "w": w, "label": label}
for vk, (sx, sy, label) in SNAP_EXTRA.items():
    anchors[str(vk)] = {"p": snap((sx, sy)), "w": 110, "label": label + "(snap)"}

with open(OUT + "\\key_anchors.json", "w", encoding="utf-8") as f:
    json.dump(anchors, f, ensure_ascii=False, indent=1)

# 指尖静置点（清理后的素材 + 严格肤色）
rest = {}
for name, rect, side in [("maidv3_type_arm_l.png", (328, 570, 265, 421), "L"),
                         ("maidv3_type_arm_r.png", (546, 558, 228, 463), "R")]:
    im = Image.open(AS + "\\" + name).convert("RGBA")
    a = np.asarray(im).astype(np.float32)
    r, g, b, al = a[..., 0], a[..., 1], a[..., 2], a[..., 3]
    skin = (al > 200) & (r > 195) & (r - g > 18) & (r - g < 75) & (r - b > 30) & (r - b < 100) \
        & ((r - g) > 1.2 * (g - b)) & (b > 140)
    ys, xs = np.nonzero(skin)
    thr = np.percentile(ys, 90)
    sel = ys > thr
    px, py = xs[sel].mean(), np.percentile(ys, 96)
    rx, ry, rw, rh = rect
    dx = rx + px * rw / im.size[0]
    dy = ry + py * rh / im.size[1]
    rest[side] = (round(dx, 1), round(dy, 1))
    print(side, "rest design", rest[side], "source", ((dx - 230) * 2250 / 640, (dy - 810) * 1047 / 297.81333333333333))

# C# 输出
lines = ["// ==== maidv3 键位锚点（源图 2250x1047 坐标，已按新键盘实测键帽复核） ===="]
lines.append("private static readonly Dictionary<char, (int sx, int sy)> MaidV3LetterTargets = new()")
lines.append("{")
for ch in "QWERTYUIOPASDFGHJKLZXCVBNM":
    p = LETTERS[ch]
    lines.append("    ['%s'] = (%d, %d)," % (ch, p[0], p[1]))
lines.append("};")
lines.append("private static readonly Dictionary<int, (int sx, int sy, int w)> MaidV3SpecialTargets = new()")
lines.append("{")
for ch, p in DIGITS.items():
    lines.append("    [0x%02X] = (%d, %d, 120), // %s" % (ord(ch), p[0], p[1], ch))
for vk, (p, w, label) in SPECIAL.items():
    lines.append("    [0x%02X] = (%d, %d, %d), // %s" % (vk, p[0], p[1], w, label))
for vk, (sx, sy, label) in SNAP_EXTRA.items():
    p = anchors[str(vk)]["p"]
    lines.append("    [0x%02X] = (%d, %d, 110), // %s" % (vk, p[0], p[1], label))
lines.append("};")
lines.append("// 静置指尖（设计坐标）：L=%s R=%s" % (rest["L"], rest["R"]))
with open(OUT + "\\key_anchors.cs.txt", "w", encoding="utf-8") as f:
    f.write("\n".join(lines))
print("\n".join(lines[:6]))

# 叠加校验图（源图坐标）
kb = Image.open(AS + r"\maidv3_keyboard_cat.png").convert("RGBA")
bg = Image.new("RGBA", kb.size, (34, 34, 40, 255))
bg.alpha_composite(kb)
vis = bg.convert("RGB")
d = ImageDraw.Draw(vis)
font = ImageFont.truetype("consola.ttf", 26)
for key, info in anchors.items():
    x, y = info["p"]
    main = key.isalpha() and len(key) == 1
    col = (0, 255, 120) if main else (255, 170, 0)
    d.ellipse((x - 12, y - 12, x + 12, y + 12), outline=col, width=4)
    d.text((x + 14, y - 14), info["label"], fill=col, font=font)
vis.save(OUT + "\\anchors_new_source.png")
vis2 = vis.resize((640, int(round(kb.height * 640 / kb.width))), Image.Resampling.LANCZOS)
vis2.save(OUT + "\\anchors_new_design.png")
print("anchors", len(anchors), "rest", rest)
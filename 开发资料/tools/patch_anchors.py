# -*- coding: utf-8 -*-
"""按行范围替换 Program.cs 中的 maidv3 键位表为已复核的新锚点，并加入逐键跟手常量与换算函数。"""
import io, os

P = r"D:\qihei-typing-cat\Program.cs"
with open(P, "rb") as f:
    raw = f.read()
bom = raw.startswith(b"\xef\xbb\xbf")
text = raw.decode("utf-8-sig")
crlf = "\r\n" in text
lines = text.replace("\r\n", "\n").split("\n")
assert lines[296].startswith("    // 对应新版"), lines[296]
assert lines[297].strip().startswith("private static readonly Dictionary<char"), lines[297]
assert lines[396].startswith("    // 空格/Enter"), lines[396]

block = r'''    // maidv3 键位锚点：按 2250x1047 新键盘实测键帽顶面逐点复核（90_preview/checks/key_anchors.json）。
    // 旧 2100x760 键盘的锚点不能沿用，否则光圈与跟手会落到前缘/键缝。
    private static readonly Dictionary<char, (int sx, int sy)> MaidV3LetterTargets = new()
    {
        ['Q'] = (447, 329), ['W'] = (570, 359), ['E'] = (704, 371), ['R'] = (828, 399),
        ['T'] = (963, 410), ['Y'] = (1083, 454), ['U'] = (1210, 485), ['I'] = (1346, 506),
        ['O'] = (1483, 524), ['P'] = (1611, 564), ['A'] = (593, 430), ['S'] = (715, 464),
        ['D'] = (844, 493), ['F'] = (978, 513), ['G'] = (1103, 551), ['H'] = (1243, 569),
        ['J'] = (1384, 585), ['K'] = (1513, 632), ['L'] = (1659, 654), ['Z'] = (427, 502),
        ['X'] = (546, 533), ['C'] = (661, 572), ['V'] = (793, 598), ['B'] = (922, 619),
        ['N'] = (1048, 654), ['M'] = (1183, 681)
    };
    private static readonly Dictionary<int, (int sx, int sy, int w)> MaidV3SpecialTargets = new()
    {
        [0x31] = (500, 235, 120), [0x32] = (724, 264, 120), [0x33] = (846, 293, 120),
        [0x34] = (972, 315, 120), [0x35] = (1090, 357, 120), [0x36] = (1215, 386, 120),
        [0x37] = (1347, 410, 120), [0x38] = (1480, 437, 120), [0x39] = (1614, 464, 120),
        [0x30] = (1748, 490, 120), [0x20] = (1250, 185, 600), [0x0D] = (1962, 726, 130),
        [0x08] = (1930, 520, 170), [0x09] = (320, 301, 110), [0x14] = (350, 400, 200),
        [0xA0] = (308, 480, 110), [0xA1] = (1739, 764, 120), [0xA2] = (766, 116, 110),
        [0xA3] = (1825, 824, 150), [0xA4] = (896, 143, 110), [0xA5] = (1694, 286, 110),
        [0x5B] = (704, 178, 110), [0x1B] = (150, 465, 110), [0x25] = (437, 35, 100),
        [0x26] = (539, 56, 100), [0x27] = (643, 78, 100), [0x28] = (494, 128, 100),
        [0xBD] = (1694, 286, 110), [0xBB] = (1821, 313, 110), [0xDB] = (1750, 591, 110),
        [0xDD] = (1960, 336, 110), [0xDC] = (2020, 361, 110), [0xBA] = (1723, 687, 110),
        [0xDE] = (1805, 696, 110), [0xBC] = (1325, 691, 110), [0xBE] = (1453, 731, 110),
        [0xBF] = (1588, 765, 110), [0xC0] = (329, 209, 110),
        [0x70] = (831, 191, 100), [0x71] = (954, 214, 100), [0x72] = (1078, 240, 100),
        [0x73] = (1200, 269, 100), [0x74] = (1322, 308, 100), [0x75] = (1455, 332, 100),
        [0x76] = (1587, 359, 100), [0x77] = (1721, 387, 100), [0x78] = (1900, 400, 100),
        [0x79] = (2078, 455, 100), [0x7A] = (1858, 413, 100), [0x7B] = (2120, 367, 100),
        [0x2D] = (1659, 654, 110), [0x2E] = (1805, 696, 110), [0x24] = (1611, 564, 110),
        [0x23] = (1750, 591, 110), [0x21] = (1936, 531, 110), [0x22] = (1962, 726, 110),
        [0x2C] = (1748, 490, 110), [0x91] = (1813, 507, 110), [0x13] = (1936, 531, 110),
        [0x5D] = (1821, 313, 110), [0x60] = (1739, 764, 110), [0x61] = (1748, 490, 110),
        [0x62] = (1813, 507, 110), [0x63] = (1936, 531, 110), [0x64] = (1721, 387, 110),
        [0x65] = (1821, 313, 110), [0x66] = (1937, 392, 110), [0x67] = (1694, 286, 110),
        [0x68] = (1821, 313, 110), [0x69] = (1960, 336, 110), [0x6E] = (1962, 726, 110),
        [0x6F] = (2020, 361, 110), [0x6A] = (2078, 455, 110), [0x6D] = (2036, 548, 110),
        [0x6B] = (1936, 531, 110), [0x90] = (1659, 654, 110)
    };

    // 逐键跟手：锚点经等比缩放换算到设计坐标，从实测指尖静置点取有限比例位移并钳制，
    // 让手朝真实键位挪动，又不至于整只手跨过键盘或把肩膀接缝拉开。
    private const double MaidV3KeyScale = 640.0 / 2250.0; // 新键盘宽高同此比例
    private const double MaidV3KeyOriginX = 230.0, MaidV3KeyOriginY = 810.0;
    private const double MaidV3RestLX = 390.5, MaidV3RestLY = 945.0;
    private const double MaidV3RestRX = 632.1, MaidV3RestRY = 976.0;
    private const double MaidV3FollowGainX = 0.50, MaidV3FollowGainY = 0.45;
    private const double MaidV3FollowMaxX = 34.0, MaidV3FollowUpY = 26.0, MaidV3FollowDownY = 18.0;

    private static (double x, double y) MaidV3KeyDesign(int sx, int sy)
    {
        return (MaidV3KeyOriginX + sx * MaidV3KeyScale, MaidV3KeyOriginY + sy * MaidV3KeyScale);
    }

    private static (double x, double y) MaidV3FollowOffset(int sx, int sy, bool left)
    {
        var p = MaidV3KeyDesign(sx, sy);
        double rx = left ? MaidV3RestLX : MaidV3RestRX;
        double ry = left ? MaidV3RestLY : MaidV3RestRY;
        double dx = Math.Clamp((p.x - rx) * MaidV3FollowGainX, -MaidV3FollowMaxX, MaidV3FollowMaxX);
        double dy = Math.Clamp((p.y - ry) * MaidV3FollowGainY, -MaidV3FollowUpY, MaidV3FollowDownY);
        return (dx, dy);
    }'''

lines[296:397] = block.split("\n")
out = "\n".join(lines)
if crlf:
    out = out.replace("\n", "\r\n")
with open(P, "wb") as f:
    f.write((b"\xef\xbb\xbf" if bom else b"") + out.encode("utf-8"))
print("replaced; bom=", bom, "crlf=", crlf, "new lines=", len(lines))
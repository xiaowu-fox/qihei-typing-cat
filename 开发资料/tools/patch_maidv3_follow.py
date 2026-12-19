# -*- coding: utf-8 -*-
"""maidv3：按实测键帽更新键位锚点，加入逐键 XY 跟手，微调头部交叉淡入时长。
所有替换都带唯一性断言，任何一处不匹配即中止，不写文件。"""
import sys

P = r"D:\qihei-typing-cat\Program.cs"
raw = open(P, "rb").read()
bom = raw.startswith(b"\xef\xbb\xbf")
text = raw.decode("utf-8-sig")
crlf = "\r\n" in text
text = text.replace("\r\n", "\n")

edits = []

# A) 跟手字段
edits.append((
"        private double _v3MouseFollowX, _v3MouseFollowY;\n",
"        private double _v3MouseFollowX, _v3MouseFollowY;\n"
"        // 逐键跟手：目标/当前位移（设计坐标）与保持截止时间，左右手独立。\n"
"        private double _v3FollowLX, _v3FollowLY, _v3FollowRX, _v3FollowRY;\n"
"        private double _v3FollowTX, _v3FollowTY, _v3FollowTRX, _v3FollowTRY;\n"
"        private double _v3FollowHoldL, _v3FollowHoldR;\n"))

# B) 三个锚点函数整体替换
start = text.index("        private static bool TryMaidV3LetterTarget(uint vk")
end = text.index("        private void TriggerMaidV3Typing(bool left, int row, double power)")
old_block = text[start:end]
assert "TryMaidV3ExtraTarget" in old_block and "TryMaidV3SpecialTarget" in old_block
new_block = r'''        // maidv3 键位锚点：按 2250x1047 新键盘实测键帽顶面逐点复核（90_preview/checks/key_anchors.json）。
        // 旧锚点落在键帽前缘/键缝上，已整体重测；修改前先看 checks/anchors_new_source.png。
        private static readonly Dictionary<char, Point> MaidV3Letters = new Dictionary<char, Point>
        {
            ['Q'] = new Point(447, 329), ['W'] = new Point(570, 359), ['E'] = new Point(704, 371),
            ['R'] = new Point(828, 399), ['T'] = new Point(963, 410), ['Y'] = new Point(1083, 454),
            ['U'] = new Point(1210, 485), ['I'] = new Point(1346, 506), ['O'] = new Point(1483, 524),
            ['P'] = new Point(1611, 564), ['A'] = new Point(593, 430), ['S'] = new Point(715, 464),
            ['D'] = new Point(844, 493), ['F'] = new Point(978, 513), ['G'] = new Point(1103, 551),
            ['H'] = new Point(1243, 569), ['J'] = new Point(1384, 585), ['K'] = new Point(1513, 632),
            ['L'] = new Point(1659, 654), ['Z'] = new Point(427, 502), ['X'] = new Point(546, 533),
            ['C'] = new Point(661, 572), ['V'] = new Point(793, 598), ['B'] = new Point(922, 619),
            ['N'] = new Point(1048, 654), ['M'] = new Point(1183, 681)
        };

        // 数字/功能/修饰/标点/小键盘：键位 -> 源图坐标与长键宽度。
        private static readonly Dictionary<uint, Point> MaidV3Keys = new Dictionary<uint, Point>
        {
            [0x31] = new Point(500, 235), [0x32] = new Point(724, 264), [0x33] = new Point(846, 293),
            [0x34] = new Point(972, 315), [0x35] = new Point(1090, 357), [0x36] = new Point(1215, 386),
            [0x37] = new Point(1347, 410), [0x38] = new Point(1480, 437), [0x39] = new Point(1614, 464),
            [0x30] = new Point(1748, 490),
            [0x09] = new Point(320, 301), [0x14] = new Point(350, 400), [0xA0] = new Point(308, 480),
            [0x10] = new Point(308, 480), [0xA1] = new Point(1739, 764), [0xA2] = new Point(766, 116),
            [0x11] = new Point(766, 116), [0xA3] = new Point(1825, 824), [0xA4] = new Point(896, 143),
            [0x12] = new Point(896, 143), [0xA5] = new Point(1694, 286), [0x5B] = new Point(704, 178),
            [0x5C] = new Point(1821, 313), [0x5D] = new Point(1821, 313), [0x1B] = new Point(150, 465),
            [0x25] = new Point(437, 35), [0x26] = new Point(539, 56), [0x27] = new Point(643, 78),
            [0x28] = new Point(494, 128), [0xBD] = new Point(1694, 286), [0xBB] = new Point(1821, 313),
            [0xDB] = new Point(1750, 591), [0xDD] = new Point(1960, 336), [0xDC] = new Point(2020, 361),
            [0xBA] = new Point(1723, 687), [0xDE] = new Point(1805, 696), [0xBC] = new Point(1325, 691),
            [0xBE] = new Point(1453, 731), [0xBF] = new Point(1588, 765), [0xC0] = new Point(329, 209),
            [0x70] = new Point(831, 191), [0x71] = new Point(954, 214), [0x72] = new Point(1078, 240),
            [0x73] = new Point(1200, 269), [0x74] = new Point(1322, 308), [0x75] = new Point(1455, 332),
            [0x76] = new Point(1587, 359), [0x77] = new Point(1721, 387), [0x78] = new Point(1900, 400),
            [0x79] = new Point(2078, 455), [0x7A] = new Point(1858, 413), [0x7B] = new Point(2120, 367),
            [0x2D] = new Point(1659, 654), [0x2E] = new Point(1805, 696), [0x24] = new Point(1611, 564),
            [0x23] = new Point(1750, 591), [0x21] = new Point(1936, 531), [0x22] = new Point(1962, 726),
            [0x2C] = new Point(1748, 490), [0x91] = new Point(1813, 507), [0x13] = new Point(1936, 531),
            [0x60] = new Point(1739, 764), [0x61] = new Point(1748, 490), [0x62] = new Point(1813, 507),
            [0x63] = new Point(1936, 531), [0x64] = new Point(1721, 387), [0x65] = new Point(1821, 313),
            [0x66] = new Point(1937, 392), [0x67] = new Point(1694, 286), [0x68] = new Point(1821, 313),
            [0x69] = new Point(1960, 336), [0x6E] = new Point(1962, 726), [0x6F] = new Point(2020, 361),
            [0x6A] = new Point(2078, 455), [0x6D] = new Point(2036, 548), [0x6B] = new Point(1936, 531),
            [0x90] = new Point(1659, 654), [0x0C] = new Point(1821, 313)
        };
        private static readonly Dictionary<uint, int> MaidV3KeyWidths = new Dictionary<uint, int>
        {
            [0x09] = 180, [0x14] = 220, [0xA0] = 180, [0x10] = 180, [0xA1] = 200,
            [0xA2] = 150, [0x11] = 150, [0xA3] = 220, [0x1B] = 140, [0x6B] = 250
        };

        private static bool TryMaidV3LetterTarget(uint vk, out Point root, out bool leftHand)
        {
            root = new Point();
            leftHand = false;
            if (vk < 0x41 || vk > 0x5A) return false;
            char ch = (char)vk;
            Point p;
            if (!MaidV3Letters.TryGetValue(ch, out p)) return false;
            root = MaidV3RearKeyPoint(p.X, p.Y);
            // 透视对齐后 QWERT/ASDFG/ZXCVB 位于画面左侧，由小猫右手（左侧手臂层）敲击。
            leftHand = "QWERTASDFGZXCVB".IndexOf(ch) >= 0;
            return true;
        }

        private static bool TryMaidV3SpecialTarget(uint vk, out Point root, out double w, out double h)
        {
            double sx, sy, sw;
            if (vk == 0x20) { sx = 1250; sy = 185; sw = 600; }
            else if (vk == 0x0D) { sx = 1962; sy = 726; sw = 200; }
            else if (vk == 0x08) { sx = 1930; sy = 520; sw = 200; }
            else { root = new Point(); w = h = 0; return false; }
            root = MaidV3RearKeyPoint(sx, sy);
            w = MaidV3RearKeyWidth(sx, sy, sw);
            h = 8.2;
            return true;
        }

        private static bool TryMaidV3ExtraTarget(uint vk, out Point root, out double w, out double h)
        {
            Point p;
            if (!MaidV3Keys.TryGetValue(vk, out p)) { root = new Point(); w = h = 0; return false; }
            int sw;
            if (!MaidV3KeyWidths.TryGetValue(vk, out sw)) sw = 120;
            root = MaidV3RearKeyPoint(p.X, p.Y);
            w = MaidV3RearKeyWidth(p.X, p.Y, sw);
            h = 8.2;
            return true;
        }

        // 逐键跟手：指尖静置点来自清理后素材的实测（设计坐标），位移按比例并钳制，
        // 手会朝真实按下的键挪动，同时保留原有按键脉冲；不改变手臂矩形与大小。
        private const double MaidV3RestLX = 390.5, MaidV3RestLY = 945.0;
        private const double MaidV3RestRX = 632.1, MaidV3RestRY = 976.0;
        private const double MaidV3FollowGainX = 0.50, MaidV3FollowGainY = 0.45;
        private const double MaidV3FollowMaxX = 34.0, MaidV3FollowUpY = 26.0, MaidV3FollowDownY = 18.0;

        private void SetMaidV3KeyFollow(bool left, Point rootTarget)
        {
            double designX = rootTarget.X / MaidV3CanvasScale;
            double designY = (rootTarget.Y - MaidV3OffsetY) / MaidV3CanvasScale;
            double rx = left ? MaidV3RestLX : MaidV3RestRX;
            double ry = left ? MaidV3RestLY : MaidV3RestRY;
            double dx = Math.Max(-MaidV3FollowMaxX, Math.Min(MaidV3FollowMaxX, (designX - rx) * MaidV3FollowGainX));
            double dy = Math.Max(-MaidV3FollowUpY, Math.Min(MaidV3FollowDownY, (designY - ry) * MaidV3FollowGainY));
            if (left)
            {
                _v3FollowTX = dx; _v3FollowTY = dy;
                _v3FollowHoldL = _now + 0.30;
            }
            else
            {
                _v3FollowTRX = dx; _v3FollowTRY = dy;
                _v3FollowHoldR = _now + 0.30;
            }
        }

'''
edits.append((old_block, new_block))

# D) OnKey 调用点：按下键时同时设定跟手目标
edits.append((
"                if (_maidV3) TriggerMaidV3Typing(maidLeft, maidRow, power);\n",
"                if (_maidV3)\n"
"                {\n"
"                    // 有锚点的键跟到该键，无锚点的键在键盘中部取随机落点，避免手部僵住。\n"
"                    Point followTarget = canGlow ? maidGlow\n"
"                        : MaidV3CanvasToRoot(new Point(390 + _rnd.NextDouble() * 420, 900 + _rnd.NextDouble() * 110));\n"
"                    SetMaidV3KeyFollow(maidLeft, followTarget);\n"
"                    TriggerMaidV3Typing(maidLeft, maidRow, power);\n"
"                }\n"))

# E) UpdateMaidV3：跟手平滑 + 叠加到打字臂位移
edits.append((
"            double hitL = Math.Max(0, Math.Min(1.25, tapL));\n",
"            // 逐键跟手：攻击快、回位慢，保持期结束后回到静置指尖点。\n"
"            if (_now > _v3FollowHoldL) { _v3FollowTX = 0; _v3FollowTY = 0; }\n"
"            if (_now > _v3FollowHoldR) { _v3FollowTRX = 0; _v3FollowTRY = 0; }\n"
"            double followKL = 1 - Math.Exp(-dt * (_v3FollowHoldL > _now ? 17 : 7));\n"
"            double followKR = 1 - Math.Exp(-dt * (_v3FollowHoldR > _now ? 17 : 7));\n"
"            _v3FollowLX += (_v3FollowTX - _v3FollowLX) * followKL;\n"
"            _v3FollowLY += (_v3FollowTY - _v3FollowLY) * followKL;\n"
"            _v3FollowRX += (_v3FollowTRX - _v3FollowRX) * followKR;\n"
"            _v3FollowRY += (_v3FollowTRY - _v3FollowRY) * followKR;\n"
"            double hitL = Math.Max(0, Math.Min(1.25, tapL));\n"))

edits.append((
"                double tx = 0.72 * hitL + 0.22 * _v3RowL * hitL;\n"
"                double ty = 2.05 * hitL + 0.52 * _v3RowL * hitL;\n",
"                double tx = 0.72 * hitL + 0.22 * _v3RowL * hitL + _v3FollowLX * outgoingLayer;\n"
"                double ty = 2.05 * hitL + 0.52 * _v3RowL * hitL + _v3FollowLY * outgoingLayer;\n"))
edits.append((
"                double tx = -0.72 * hitR - 0.22 * _v3RowR * hitR;\n"
"                double ty = 2.05 * hitR + 0.52 * _v3RowR * hitR;\n",
"                double tx = -0.72 * hitR - 0.22 * _v3RowR * hitR + _v3FollowRX * outgoingLayer;\n"
"                double ty = 2.05 * hitR + 0.52 * _v3RowR * hitR + _v3FollowRY * outgoingLayer;\n"))

# F) 头部交叉淡入微调：眨眼/耳朵/普通换帧略加长，减少硬跳帧感
edits.append((
"            double headFade = sleeping ? 0.16 : blinking ? 0.045 : earUp ? 0.07 : 0.105;\n",
"            double headFade = sleeping ? 0.16 : blinking ? 0.06 : earUp ? 0.085 : 0.12;\n"))

# G) 离线截图的键光锚点同步到新键位
edits.append((
"                    AddMaidV3KeyGlow(MaidV3RearKeyPoint(650, 390), 12.2, 8.4, false); // S\n"
"                    AddMaidV3KeyGlow(MaidV3RearKeyPoint(920, 420), 12.2, 8.4, false); // F\n"
"                    AddMaidV3KeyGlow(MaidV3RearKeyPoint(1320, 470), 12.2, 8.4, false); // J\n"
"                    AddMaidV3KeyGlow(MaidV3RearKeyPoint(1170, 190), 49.0, 8.2, true);  // Space\n",
"                    AddMaidV3KeyGlow(MaidV3RearKeyPoint(715, 464), 12.2, 8.4, false); // S\n"
"                    AddMaidV3KeyGlow(MaidV3RearKeyPoint(978, 513), 12.2, 8.4, false); // F\n"
"                    AddMaidV3KeyGlow(MaidV3RearKeyPoint(1384, 585), 12.2, 8.4, false); // J\n"
"                    AddMaidV3KeyGlow(MaidV3RearKeyPoint(1250, 185), 49.0, 8.2, true);  // Space\n"))

for i, (old, new) in enumerate(edits):
    n = text.count(old)
    if n != 1:
        print("EDIT %d matched %d times -> abort, file untouched" % (i, n))
        sys.exit(1)
for old, new in edits:
    text = text.replace(old, new, 1)

out = text.replace("\n", "\r\n") if crlf else text
open(P, "wb").write((b"\xef\xbb\xbf" if bom else b"") + out.encode("utf-8"))
print("all %d edits applied; bom=%s crlf=%s" % (len(edits), bom, crlf))
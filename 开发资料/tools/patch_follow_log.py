# -*- coding: utf-8 -*-
"""临时插桩：记录逐键跟手目标与实际位移，验证后可用同脚本反向移除。"""
import sys

P = r"D:\qihei-typing-cat\Program.cs"
raw = open(P, "rb").read()
text = raw.decode("utf-8-sig").replace("\r\n", "\n")

ADD = "--add" in sys.argv

anchor1 = "            if (left)\n            {\n                _v3FollowTX = dx; _v3FollowTY = dy;\n                _v3FollowHoldL = _now + 0.30;\n            }"
assert text.count(anchor1) == 1
log1 = ("            try { System.IO.File.AppendAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(), \"v3follow.log\"),\n"
        "                string.Format(\"{0:F3} target {1} key=({2:F1},{3:F1}) d=({4:F1},{5:F1})\\n\", _now, left ? \"L\" : \"R\", designX, designY, dx, dy)); } catch { }\n")
anchor2 = "            double hitL = Math.Max(0, Math.Min(1.25, tapL));\n"
assert text.count(anchor2) == 1
log2 = ("            if (_now - _v3FollowLogAt > 0.1)\n"
        "            {\n"
        "                _v3FollowLogAt = _now;\n"
        "                try { System.IO.File.AppendAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(), \"v3follow.log\"),\n"
        "                    string.Format(\"{0:F3} state L=({1:F1},{2:F1}) R=({3:F1},{4:F1}) moveL=({5:F2},{6:F2}) moveR=({7:F2},{8:F2}) out={9:F2}\\n\",\n"
        "                    _now, _v3FollowLX, _v3FollowLY, _v3FollowRX, _v3FollowRY,\n"
        "                    _v3TypeArmLMove != null ? _v3TypeArmLMove.X : 0, _v3TypeArmLMove != null ? _v3TypeArmLMove.Y : 0,\n"
        "                    _v3TypeArmRMove != null ? _v3TypeArmRMove.X : 0, _v3TypeArmRMove != null ? _v3TypeArmRMove.Y : 0, outgoingLayer)); } catch { }\n"
        "            }\n")
field_anchor = "        private double _v3FollowHoldL, _v3FollowHoldR;\n"
assert text.count(field_anchor) == 1

if ADD:
    text = text.replace(anchor1, log1 + anchor1, 1)
    text = text.replace(anchor2, log2 + anchor2, 1)
    text = text.replace(field_anchor, field_anchor + "        private double _v3FollowLogAt;\n", 1)
else:
    text = text.replace(log1, "", 1).replace(log2, "", 1).replace("        private double _v3FollowLogAt;\n", "", 1)

open(P, "wb").write(text.replace("\n", "\r\n").encode("utf-8"))
print("instrumented" if ADD else "removed")
# -*- coding: utf-8 -*-
"""把 C#6 的字典索引初始化改成旧编译器可用的 { key, value } 形式。"""
import re, sys

P = r"D:\qihei-typing-cat\Program.cs"
raw = open(P, "rb").read()
text = raw.decode("utf-8-sig")
crlf = "\r\n" in text
text = text.replace("\r\n", "\n")

# 只处理 maidv3 锚点区段
start = text.index("private static readonly Dictionary<char, Point> MaidV3Letters")
end = text.index("private static bool TryMaidV3LetterTarget")
seg = text[start:end]
n = 0


def repl(m):
    global n
    n += 1
    key = m.group(1)
    val = m.group(2)
    return "{ %s, %s }" % (key, val)


seg2 = re.sub(r"\[('?[A-Z0-9]'?|0x[0-9A-Fa-f]+)\]\s*=\s*(new Point\([^)]*\)|\d+)", repl, seg)
text = text[:start] + seg2 + text[end:]
out = text.replace("\n", "\r\n") if crlf else text
with open(P, "wb") as f:
    f.write(out.encode("utf-8"))
print("converted", n, "entries")
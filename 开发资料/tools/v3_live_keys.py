# -*- coding: utf-8 -*-
"""单键慢速按节奏抓帧：每个键记录真实按下时刻，之后取 +0.18s 的帧核对跟手方向。"""
import ctypes, os, subprocess, sys, threading, time, json
from PIL import ImageGrab

EXE = r"D:\qihei-typing-cat\黑色打字猫.exe"
OUT = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview\checks\live_v3_keys"
os.makedirs(OUT, exist_ok=True)
BX0, BY0, BX1, BY1 = 1688, 722, 1906, 930
user32 = ctypes.windll.user32
KEY_LOG = []
T0 = 0.0
KEYS = [(0x51, "Q"), (0x31, "1"), (0x5A, "Z"), (0x41, "A"),
        (0x54, "T"), (0x59, "Y"), (0x4A, "J"), (0x4D, "M"), (0x20, "Space"), (0x0D, "Enter")]


def key_tap(vk):
    user32.keybd_event(vk, 0, 0, 0)
    time.sleep(0.025)
    user32.keybd_event(vk, 0, 2, 0)


def fake_input():
    time.sleep(2.0)
    np = subprocess.Popen(["notepad.exe"])
    time.sleep(1.2)
    for vk, name in KEYS:
        for rep in range(2):
            KEY_LOG.append((round(time.monotonic() - T0, 3), name))
            key_tap(vk)
            time.sleep(0.62)
    try:
        np.terminate()
    except Exception:
        pass


def main():
    global T0
    dur = float(sys.argv[1]) if len(sys.argv) > 1 else 18.0
    p = subprocess.Popen([EXE])
    time.sleep(2.6)
    T0 = time.monotonic()
    th = threading.Thread(target=fake_input, daemon=True)
    th.start()
    frames = []
    idx = 0
    while time.monotonic() - T0 < dur:
        ts = time.monotonic() - T0
        im = ImageGrab.grab(bbox=(BX0, BY0, BX1, BY1))
        fn = "f%04d.png" % idx
        im.save(os.path.join(OUT, fn), compress_level=1)
        frames.append((round(ts, 4), fn))
        idx += 1
    json.dump({"frames": frames, "keys": KEY_LOG}, open(os.path.join(OUT, "frames.json"), "w"))
    print("captured", idx, "keys", len(KEY_LOG))
    try:
        p.terminate()
    except Exception:
        pass


if __name__ == "__main__":
    main()
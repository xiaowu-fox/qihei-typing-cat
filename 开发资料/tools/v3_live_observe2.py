# -*- coding: utf-8 -*-
"""新版真实运行观测：逐键跟手 + idle/type/mouse 过渡 + 眨眼连续抓帧。
用法: python v3ob2.py [秒数]   (默认 40 秒)
"""
import ctypes, os, subprocess, sys, threading, time, json, math
from PIL import ImageGrab

EXE = r"D:\qihei-typing-cat\黑色打字猫.exe"
OUT = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview\checks\live_v3_follow"
os.makedirs(OUT, exist_ok=True)
BX0, BY0, BX1, BY1 = 1688, 722, 1906, 930
user32 = ctypes.windll.user32
PHASE_LOG = []
T0 = 0.0


def key_tap(vk):
    user32.keybd_event(vk, 0, 0, 0)
    time.sleep(0.025)
    user32.keybd_event(vk, 0, 2, 0)


def move_mouse(cx, cy, r, secs):
    t0 = time.monotonic()
    while time.monotonic() - t0 < secs:
        a = (time.monotonic() - t0) * 4.0
        user32.SetCursorPos(int(cx + r * math.cos(a)), int(cy + r * 0.5 * math.sin(a)))
        time.sleep(0.012)


def mark(name):
    PHASE_LOG.append((time.monotonic(), name))
    print("phase", name, round(time.monotonic() - T0, 2), flush=True)


def type_seq(name, keys, rounds=2, gap=0.17):
    mark(name)
    for _ in range(rounds):
        for vk in keys:
            key_tap(vk)
            time.sleep(gap)


def fake_input(stop_evt):
    mark("idle0")
    time.sleep(2.5)
    np = subprocess.Popen(["notepad.exe"])
    time.sleep(1.0)
    type_seq("type_left", [0x51, 0x31, 0x5A, 0x41, 0x53, 0x44])
    mark("idle_a"); time.sleep(1.2)
    type_seq("type_right", [0x54, 0x59, 0x55, 0x4A, 0x48, 0x4D, 0x42])
    mark("idle_b"); time.sleep(1.2)
    type_seq("type_special", [0x46, 0x20, 0x0D, 0x08, 0x26, 0x78])
    mark("idle_c"); time.sleep(1.5)
    mark("mouse_in"); move_mouse(900, 260, 70, 2.2)
    mark("idle_after_mouse"); time.sleep(2.0)
    type_seq("type_after_mouse", [0x41, 0x53, 0x4A, 0x4B], rounds=1)
    mark("idle_d"); time.sleep(1.5)
    mark("mouse_in2"); move_mouse(1000, 300, 60, 2.0)
    mark("idle_after_mouse2"); time.sleep(3.0)
    type_seq("type_final", [0x51, 0x4D, 0x31, 0x20, 0x0D], rounds=1)
    mark("idle_long"); time.sleep(8.0)
    mark("done")
    try:
        np.terminate()
    except Exception:
        pass
    stop_evt.set()


def main():
    global T0
    dur = float(sys.argv[1]) if len(sys.argv) > 1 else 40.0
    p = subprocess.Popen([EXE])
    time.sleep(2.6)
    if p.poll() is not None:
        print("ERROR exit", p.returncode)
        return
    stop = threading.Event()
    T0 = time.monotonic()
    th = threading.Thread(target=fake_input, args=(stop,), daemon=True)
    th.start()
    frames = []
    idx = 0
    while time.monotonic() - T0 < dur:
        ts = time.monotonic() - T0
        im = ImageGrab.grab(bbox=(BX0, BY0, BX1, BY1))
        fn = os.path.join(OUT, "f%04d.png" % idx)
        im.save(fn, compress_level=1)
        frames.append((round(ts, 4), os.path.basename(fn)))
        idx += 1
        if idx == 3:
            ImageGrab.grab().save(os.path.join(OUT, "desktop.png"), compress_level=1)
    with open(os.path.join(OUT, "frames.json"), "w", encoding="utf-8") as f:
        json.dump({"frames": frames, "phases": [(round(t - T0, 3), n) for t, n in PHASE_LOG],
                   "bbox": [BX0, BY0, BX1, BY1]}, f)
    print("captured", idx, "frames over", round(time.monotonic() - T0, 1), "s")
    try:
        p.terminate()
    except Exception:
        pass


if __name__ == "__main__":
    main()
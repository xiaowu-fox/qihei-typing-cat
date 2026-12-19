# -*- coding: utf-8 -*-
"""真实运行观测：启动桌宠，模拟打字/移动鼠标，连续抓取桌宠区域帧。"""
import ctypes, os, subprocess, sys, threading, time, json, math
from PIL import ImageGrab

EXE = r"D:\qihei-typing-cat\黑色打字猫.exe"
OUT = r"D:\qihei-typing-cat\开发资料\分层源文件\maid_rig_v3_all_new\90_preview\checks\live_v3_base"
os.makedirs(OUT, exist_ok=True)

# 窗口区域（config: x=1698,y=737,scale=0.462 → 194x185），多留边
BX0, BY0, BX1, BY1 = 1688, 722, 1906, 930

user32 = ctypes.windll.user32


def key_tap(vk):
    user32.keybd_event(vk, 0, 0, 0)
    time.sleep(0.02)
    user32.keybd_event(vk, 0, 2, 0)


def move_mouse(cx, cy, r, secs):
    t0 = time.monotonic()
    while time.monotonic() - t0 < secs:
        a = (time.monotonic() - t0) * 4.0
        user32.SetCursorPos(int(cx + r * math.cos(a)), int(cy + r * 0.5 * math.sin(a)))
        time.sleep(0.012)


PHASE_LOG = []


def mark(name):
    PHASE_LOG.append((time.monotonic(), name))
    print("phase", name, round(time.monotonic() - T0, 2), flush=True)


T0 = 0.0


def fake_input(stop_evt):
    mark("idle0")
    time.sleep(1.6)
    np = None
    try:
        np = subprocess.Popen(["notepad.exe"])
        time.sleep(1.0)
    except Exception as e:
        print("notepad fail", e)
    keys = [0x41, 0x53, 0x44, 0x46, 0x47, 0x48, 0x4A, 0x4B, 0x4C, 0x51, 0x57, 0x45, 0x52, 0x54, 0x59,
            0x55, 0x49, 0x4F, 0x50, 0x5A, 0x58, 0x43, 0x56, 0x42, 0x4E, 0x4D, 0x20]
    for rnd in range(3):
        mark("type%d" % rnd)
        t0 = time.monotonic()
        i = 0
        while time.monotonic() - t0 < 1.8:
            key_tap(keys[i % len(keys)])
            i += 1
            time.sleep(0.10)
        mark("idle_after_type%d" % rnd)
        time.sleep(1.2)
        mark("mouse%d" % rnd)
        move_mouse(900, 260, 70, 2.2)
        mark("idle_after_mouse%d" % rnd)
        time.sleep(1.5)
    mark("idle_long")
    time.sleep(7.0)
    mark("done")
    try:
        if np is not None:
            np.terminate()
    except Exception:
        pass
    stop_evt.set()


def running_cats():
    """返回正在运行的桌宠进程 (pid, exe路径)。"""
    import psutil
    res = []
    for pr in psutil.process_iter(["pid", "name", "exe"]):
        try:
            if pr.info["name"] == "黑色打字猫.exe" and pr.info["exe"]:
                res.append((pr.info["pid"], pr.info["exe"]))
        except Exception:
            pass
    return res


def force_maidv3_skin():
    cfg = os.path.join(os.environ["APPDATA"], "DeskCat", "config.txt")
    if not os.path.exists(cfg):
        return
    txt = open(cfg, encoding="utf-8-sig").read()
    bak = cfg + ".bak_observe"
    if not os.path.exists(bak):
        open(bak, "w", encoding="utf-8").write(txt)
    import re
    if re.search(r"skin=[^;]*", txt):
        new = re.sub(r"skin=[^;]*", "skin=maidv3", txt)
    else:
        new = txt + ";skin=maidv3"
    if new != txt:
        open(cfg, "w", encoding="utf-8").write(new)
        print("config skin -> maidv3")


def main():
    global T0
    dur = float(sys.argv[1]) if len(sys.argv) > 1 else 26.0
    p = None
    old = []
    if not (len(sys.argv) > 2 and sys.argv[2] == "shot"):
        # 单实例互斥：先退出旧实例（含开机自启的旧版），结束后再恢复
        old = running_cats()
        for pid, path in old:
            print("stop old instance", pid, path)
            try:
                subprocess.run(["taskkill", "/PID", str(pid), "/F"], capture_output=True)
            except Exception:
                pass
        time.sleep(0.6)
        force_maidv3_skin()
        p = subprocess.Popen([EXE])
        time.sleep(2.4)
        if p.poll() is not None:
            print("ERROR: 新实例启动后退出，code=", p.returncode)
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
    with open(os.path.join(OUT, "frames.json"), "w", encoding="utf-8") as f:
        json.dump({"frames": frames, "phases": [(round(t - T0, 3), n) for t, n in PHASE_LOG],
                   "bbox": [BX0, BY0, BX1, BY1]}, f)
    print("captured", idx, "frames over", round(time.monotonic() - T0, 1), "s")
    if p is not None:
        try:
            p.terminate()
        except Exception:
            pass
    if "--restore-old" in sys.argv:
        for pid, path in old:
            try:
                subprocess.Popen([path])
                print("restore", path)
            except Exception as e:
                print("restore fail", path, e)


if __name__ == "__main__":
    main()
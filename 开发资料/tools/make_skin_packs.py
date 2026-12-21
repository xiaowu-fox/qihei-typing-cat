#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把 assets 里的扩展皮肤打成可在程序内安装的 zip 皮肤包，并生成 manifest.json。"""
import hashlib
import json
import os
import zipfile

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
ASSETS = os.path.join(ROOT, "assets")
OUT_DIR = os.path.join(ROOT, "release_skins")
BASE_URL = "https://github.com/xiaowu-fox/qihei-typing-cat/releases/download/skins-v1/"

PUMU = [
    "maidv3_arm_l.png",
    "maidv3_body.png",
    "maidv3_desktop_base_notail.png",
    "maidv3_head.png",
    "maidv3_head_blink.png",
    "maidv3_head_happy.png",
    "maidv3_head_sleep.png",
    "maidv3_idle_scene.png",
    "maidv3_keyboard_cat.png",
    "maidv3_mouse_arm_cat.png",
    "maidv3_mouse_cat.png",
    "maidv3_mouse_pose.png",
    "maidv3_mouse_stable_arm.png",
    "maidv3_tail.png",
    "maidv3_type_arm_l.png",
    "maidv3_type_arm_r.png",
]
for _expr in ("blink", "happy", "sleep"):
    for _side in ("ear_l", "ear_r"):
        PUMU.append("maidv3_head_%s_%s.png" % (_expr, _side))

QIYU = [
    "qiyu_frame_idle.png",
    "qiyu_frame_mouse.png",
    "qiyu_frame_mouse2.png",
    "qiyu_frame_happy.png",
    "qiyu_frame_tilt_l_s.png",
    "qiyu_frame_tilt_r_s.png",
    "qiyu_frame_sleep.png",
    "qiyu_breath_idle.png",
    "qiyu_breath_mouse.png",
    "qiyu_breath_mouse2.png",
    "qiyu_breath_happy.png",
    "qiyu_breath_tilt_l_s.png",
    "qiyu_breath_tilt_r_s.png",
    "qiyu_breath_sleep.png",
    "qiyu_blink_eyes.png",
    "qiyu_happy_head.png",
    "qiyu_hand_l_down.png",
    "qiyu_hand_l_up.png",
    "qiyu_hand_r_down.png",
    "qiyu_hand_r_up.png",
    "qiyu_eyes_white.png",
    "qiyu_eyes_iris.png",
    "qiyu_eyes_clip.png",
]

PACKS = [
    {
        "id": "pumu",
        "skin_id": "maidv3",
        "name": "仆姆",
        "version": "1.0.0",
        "desc": "黑猫女仆 · 敲键盘 / 鼠标跟随 / 眨眼 / 耳朵轻抖 / 摆尾",
        "zip": "pumu.zip",
        "files": PUMU,
    },
    {
        "id": "qiyu",
        "skin_id": "qiyu",
        "name": "祁煜",
        "version": "1.2.0",
        "desc": "Q 版祁煜 · 局部手型敲键盘 / 呼吸感 / 平滑眼神跟随 / 眨眼 / 局部开心脸红 / 小歪头 / 专属睡姿",
        "zip": "qiyu.zip",
        "files": QIYU,
    },
]


def sha256_file(path):
    h = hashlib.sha256()
    with open(path, "rb") as fp:
        for chunk in iter(lambda: fp.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


def main():
    os.makedirs(OUT_DIR, exist_ok=True)
    manifest = {"version": 1, "skins": []}
    for pack in PACKS:
        missing = [f for f in pack["files"] if not os.path.isfile(os.path.join(ASSETS, f))]
        if missing:
            raise SystemExit("missing assets for %s: %s" % (pack["id"], ", ".join(missing)))
        zip_path = os.path.join(OUT_DIR, pack["zip"])
        meta = {
            "id": pack["skin_id"],
            "name": pack["name"],
            "version": pack["version"],
            "desc": pack["desc"],
        }
        with zipfile.ZipFile(zip_path, "w", compression=zipfile.ZIP_DEFLATED, compresslevel=9) as zf:
            zf.writestr("pack.json", json.dumps(meta, ensure_ascii=False, indent=2))
            for name in pack["files"]:
                zf.write(os.path.join(ASSETS, name), arcname=name)
        size = os.path.getsize(zip_path)
        manifest["skins"].append(
            {
                "id": pack["skin_id"],
                "name": pack["name"],
                "version": pack["version"],
                "description": pack["desc"],
                "size": size,
                "url": BASE_URL + pack["zip"],
                "sha256": sha256_file(zip_path),
                "files": len(pack["files"]),
            }
        )
        print("%s -> %s (%.2f MB, %d files)" % (pack["id"], zip_path, size / 1048576.0, len(pack["files"])))
    manifest_path = os.path.join(OUT_DIR, "manifest.json")
    with open(manifest_path, "w", encoding="utf-8", newline="\n") as fp:
        json.dump(manifest, fp, ensure_ascii=False, indent=2)
    print("manifest ->", manifest_path)


if __name__ == "__main__":
    main()
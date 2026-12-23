#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把 assets 里的扩展皮肤打成可在程序内安装的 zip 皮肤包，并生成 manifest.json（含预览图）。"""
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
    "qiyu_frame_sleep.png",
    "qiyu_body_base.png",
    "qiyu_head_base.png",
    "qiyu_breath_idle.png",
    "qiyu_breath_mouse.png",
    "qiyu_breath_sleep.png",
    "qiyu_blink_eyes.png",
    "qiyu_happy_head.png",
    "qiyu_hand_l_down.png",
    "qiyu_hand_l_up.png",
    "qiyu_hand_r_down.png",
    "qiyu_hand_r_up.png",
    "qiyu_eyes_c.png",
    "qiyu_eyes_l.png",
    "qiyu_eyes_r.png",
    "qiyu_eyes_u.png",
    "qiyu_eyes_d.png",
]
for _i in range(13):
    QIYU.append("qiyu_mouse_hand_%02d_n.png" % _i)
    QIYU.append("qiyu_mouse_hand_%02d_p.png" % _i)

MIKU = [
    "miku_frame_idle.png",
    "miku_frame_mouse.png",
    "miku_frame_sleep.png",
    "miku_body_base.png",
    "miku_head_base.png",
    "miku_frame_idle_nohands.png",
    "miku_tail_l.png",
    "miku_tail_r.png",
    "miku_breath_idle.png",
    "miku_breath_mouse.png",
    "miku_breath_sleep.png",
    "miku_blink_eyes.png",
    "miku_happy_head.png",
    "miku_hand_l_down.png",
    "miku_hand_l_up.png",
    "miku_hand_r_down.png",
    "miku_hand_r_up.png",
    "miku_eyes_c.png",
    "miku_eyes_l.png",
    "miku_eyes_r.png",
    "miku_eyes_u.png",
    "miku_eyes_d.png",
]
for _i in range(13):
    MIKU.append("miku_mouse_hand_%02d_n.png" % _i)
    MIKU.append("miku_mouse_hand_%02d_p.png" % _i)
for _i in range(18):
    MIKU.append("miku_music_fx_%02d.png" % _i)

LUO = []
for _prefix in ("luo_cat_", "luo_human_"):
    for _name in (
        "frame_idle.png", "frame_mouse.png", "frame_sleep.png",
        "body_base.png", "head_base.png",
        "breath_idle.png", "breath_mouse.png", "breath_sleep.png",
        "blink_eyes.png", "happy_head.png",
        "hand_l_down.png", "hand_l_up.png", "hand_r_down.png", "hand_r_up.png",
        "eyes_c.png", "eyes_l.png", "eyes_r.png", "eyes_u.png", "eyes_d.png",
    ):
        LUO.append(_prefix + _name)
    for _i in range(13):
        LUO.append(_prefix + "mouse_hand_%02d_n.png" % _i)
        LUO.append(_prefix + "mouse_hand_%02d_p.png" % _i)
for _prefix, _extras in (
    ("luo_cat_", ("scratch", "stand", "toy")),
    ("luo_human_", ("scratch", "stand", "yawn")),
):
    for _k in _extras:
        LUO.append(_prefix + "frame_" + _k + ".png")
        LUO.append(_prefix + "breath_" + _k + ".png")
# 罗小黑逐帧动画：人/猫 × 真静息/打字/握鼠标/睡眠 四套循环 + 跳跃/挥手/伸懒腰/挠头/洗脸动作
for _fn in sorted(os.listdir(ASSETS)):
    if _fn.startswith("luo_") and "_anim_" in _fn and _fn.endswith(".png"):
        LUO.append(_fn)

PACKS = [
    {
        "id": "pumu",
        "skin_id": "maidv3",
        "name": "仆姆",
        "version": "1.0.0",
        "desc": "黑猫女仆 · 敲键盘 / 鼠标跟随 / 眨眼 / 耳朵轻抖 / 摆尾",
        "zip": "pumu.zip",
        "preview": "preview_pumu.png",
        "files": PUMU,
    },
    {
        "id": "qiyu",
        "skin_id": "qiyu",
        "name": "祁煜",
        "version": "1.3.0",
        "desc": "Q 版祁煜 · 头身拆分连续歪头/点头与 6 种闲置动作 / 五向自然眼帧眼神 / 握鼠手平滑转动 / 局部键盘手 / 呼吸感与睡姿",
        "zip": "qiyu.zip",
        "preview": "preview_qiyu.png",
        "files": QIYU,
    },
    {
        "id": "miku",
        "skin_id": "miku",
        "name": "初音未来",
        "version": "1.0.0",
        "desc": "Q 版初音未来 · 青绿双马尾与耳机 / 敲键盘逐键跟手 / 握鼠手平滑转动 / 五向眼神追踪 / 歪头、点头、东张西望等 6 种闲置动作 / 呼吸感与打瞌睡 / 听音乐时戴耳机轻摆点拍",
        "zip": "miku.zip",
        "preview": "preview_miku.png",
        "files": MIKU,
    },
    {
        "id": "luo",
        "skin_id": "luo",
        "name": "罗小黑",
        "version": "1.2.0",
        "desc": "罗小黑双形态 · 猫形态/人形态可切换 · 真静息东张西望摸拍坐垫 / 敲键盘 / 握鼠标不穿模 / 蜷缩与趴键盘睡眠 · 全程 24fps 逐帧循环，循环首尾与动作切换无缝过渡",
        "zip": "luo.zip",
        "preview": "preview_luo.png",
        "files": LUO,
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
        preview_path = os.path.join(ASSETS, pack["preview"])
        if not os.path.isfile(preview_path):
            missing.append(pack["preview"])
        if missing:
            raise SystemExit("missing assets for %s: %s" % (pack["id"], ", ".join(missing)))
        zip_path = os.path.join(OUT_DIR, pack["zip"])
        meta = {
            "id": pack["skin_id"],
            "name": pack["name"],
            "version": pack["version"],
            "desc": pack["desc"],
            "preview": "preview.png",
        }
        with zipfile.ZipFile(zip_path, "w", compression=zipfile.ZIP_DEFLATED, compresslevel=9) as zf:
            # 固定 zip 内时间戳，内容不变时重复打包 sha256 保持稳定
            zi = zipfile.ZipInfo("pack.json", (2026, 1, 1, 0, 0, 0))
            zi.compress_type = zipfile.ZIP_DEFLATED
            zf.writestr(zi, json.dumps(meta, ensure_ascii=False, indent=2))
            zf.write(preview_path, arcname="preview.png")
            for name in pack["files"]:
                src_path = os.path.join(ASSETS, name)
                zi = zipfile.ZipInfo(name, (2026, 1, 1, 0, 0, 0))
                zi.compress_type = zipfile.ZIP_DEFLATED
                with open(src_path, "rb") as src, zf.open(zi, "w") as dst:
                    dst.write(src.read())
        size = os.path.getsize(zip_path)
        manifest["skins"].append(
            {
                "id": pack["skin_id"],
                "name": pack["name"],
                "version": pack["version"],
                "description": pack["desc"],
                "size": size,
                "url": BASE_URL + pack["zip"],
                "preview": BASE_URL + pack["id"] + "_preview.png",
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
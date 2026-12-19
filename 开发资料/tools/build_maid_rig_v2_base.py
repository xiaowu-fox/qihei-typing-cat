# -*- coding: utf-8 -*-
"""Build the first deterministic assets for maid_rig_v2.

The v2 rig keeps source pixel coordinates (1000x909).  This first pass splits
props that are already cleanly separated by space: keyboard and mouse/cable.
Character occlusion repairs are handled in later passes; the manifest records
which layers are final cuts and which still need inpainting/redraw.
"""
from pathlib import Path
import json
import shutil
from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = Path(r"D:\qihei-typing-cat")
SRC = ROOT / "assets" / "maid_base_no_cuffs_ai_v3.png"
V1 = ROOT / "开发资料" / "分层源文件" / "maid_layers_v1"
OUT = ROOT / "开发资料" / "分层源文件" / "maid_rig_v2"

KEYBOARD = [
    (205, 674), (932, 660), (955, 690), (982, 837),
    (970, 880), (940, 900), (220, 906), (198, 881), (196, 828),
]
MOUSE_BOX = (38, 672, 197, 866)
CABLE = [(0, 674), (30, 674), (60, 681), (85, 694), (108, 704)]


def mask_from_polygons(size, polygons=(), ellipses=(), lines=()):
    m = Image.new("L", size, 0)
    d = ImageDraw.Draw(m)
    for poly in polygons:
        d.polygon(poly, fill=255)
    for box in ellipses:
        d.ellipse(box, fill=255)
    for pts, width in lines:
        d.line(pts, fill=255, width=width, joint="curve")
    return m.filter(ImageFilter.GaussianBlur(0.7))


def cut_layer(im, mask):
    r, g, b, a = im.split()
    out_a = Image.composite(a, Image.new("L", im.size, 0), mask)
    return Image.merge("RGBA", (r, g, b, out_a))


def crop_nontransparent(layer, pad=6):
    bbox = layer.getbbox()
    if bbox is None:
        return layer, (0, 0, layer.width, layer.height)
    l, t, rr, bb = bbox
    l = max(0, l - pad)
    t = max(0, t - pad)
    rr = min(layer.width, rr + pad)
    bb = min(layer.height, bb + pad)
    return layer.crop((l, t, rr, bb)), (l, t, rr, bb)


def checker(size, block=18):
    w, h = size
    bg = Image.new("RGBA", size, (255, 255, 255, 255))
    d = ImageDraw.Draw(bg)
    for y in range(0, h, block):
        for x in range(0, w, block):
            if (x // block + y // block) % 2:
                d.rectangle((x, y, x + block, y + block), fill=(232, 235, 240, 255))
    return bg


def main():
    for sub in ["00_reference", "10_props", "20_chair_tail", "30_body_clothes",
                "40_head_face", "50_arms_hands", "90_preview"]:
        (OUT / sub).mkdir(parents=True, exist_ok=True)

    im = Image.open(SRC).convert("RGBA")

    # Reference and reusable v1 eye/head cuts.
    shutil.copy2(SRC, OUT / "00_reference" / "maid_reference_v3.png")
    copies = [
        ("02_head_no_irises.png", "40_head_face/head_face_rough_v1.png"),
        ("04_iris_l.png", "40_head_face/iris_l.png"),
        ("05_iris_r.png", "40_head_face/iris_r.png"),
        ("06_forearm_l.png", "50_arms_hands/archive_forearm_l_v1.png"),
        ("07_forearm_r.png", "50_arms_hands/archive_forearm_r_v1.png"),
    ]
    for src_name, dst_rel in copies:
        p = V1 / "layers" / src_name
        if p.exists():
            shutil.copy2(p, OUT / dst_rel)

    kb_mask = mask_from_polygons(im.size, polygons=[KEYBOARD])
    mouse_mask = mask_from_polygons(
        im.size, ellipses=[MOUSE_BOX], lines=[(CABLE, 10)]
    )
    kb_full = cut_layer(im, kb_mask)
    mouse_full = cut_layer(im, mouse_mask)
    kb_crop, kb_bbox = crop_nontransparent(kb_full, 8)
    mouse_crop, mouse_bbox = crop_nontransparent(mouse_full, 8)
    kb_full.save(OUT / "10_props" / "keyboard.full.png")
    mouse_full.save(OUT / "10_props" / "mouse.full.png")
    kb_crop.save(OUT / "10_props" / "keyboard.png")
    mouse_crop.save(OUT / "10_props" / "mouse_with_cable.png")

    # Contact QA sheet.
    sheet = Image.new("RGBA", (1200, 520), (245, 246, 249, 255))
    kb_view = kb_crop.copy()
    kb_view.thumbnail((820, 300), Image.LANCZOS)
    mouse_view = mouse_crop.copy()
    mouse_view.thumbnail((220, 300), Image.LANCZOS)
    sheet.alpha_composite(kb_view, (30, 150))
    sheet.alpha_composite(mouse_view, (930, 170))
    d = ImageDraw.Draw(sheet)
    try:
        font = ImageFont.truetype("C:/Windows/Fonts/msyh.ttc", 24)
        small = ImageFont.truetype("C:/Windows/Fonts/consola.ttf", 16)
    except Exception:
        font = small = ImageFont.load_default()
    d.text((30, 24), "maid_rig_v2 props pass 01", fill=(20, 24, 32), font=font)
    d.text((30, 70), f"keyboard crop={kb_bbox}", fill=(70, 80, 95), font=small)
    d.text((900, 120), f"mouse={mouse_bbox}", fill=(70, 80, 95), font=small)
    sheet.convert("RGB").save(OUT / "90_preview" / "props_pass01.png")

    manifest = {
        "version": "maid-rig-v2",
        "character": "柒嘿 / 黑猫女仆",
        "canvas": {"width": 1000, "height": 909},
        "coordinate_convention": "All *.full.png layers use the original 1000x909 canvas. Cropped layers record crop_source and pivot_source.",
        "runtime_display": {
            "root_canvas": [420, 400],
            "art_width": 330,
            "art_height": 300,
            "art_margin": [48, 82],
            "source_to_root_scale": [0.33, 300.0 / 909.0],
        },
        "z_order_bottom_to_top": [
            "chair_back", "tail", "chair_seat_armrests", "body_skirt",
            "upper_arms", "head_hair_back", "neck_bow", "head_face",
            "hair_front_ears", "irises", "forearms", "hands",
            "keyboard", "mouse", "fx_glow"
        ],
        "joints_source": {
            "chair_center": [500, 690],
            "tail_base": [735, 628],
            "body_hip": [505, 650],
            "chest": [505, 505],
            "neck": [500, 438],
            "head": [500, 350],
            "shoulder_l": [397, 515],
            "shoulder_r": [612, 515],
            "elbow_l": [392, 596],
            "elbow_r": [638, 596],
            "wrist_l": [397, 704],
            "wrist_r": [616, 704],
        },
        "input_anchors_source": {
            "key_rows": {
                "q": [322, 746], "a": [363, 778], "z": [326, 810],
                "right_reference_k": [667.5, 778]
            },
            "mouse_left_button": [82, 735],
            "mouse_right_button": [124, 735],
            "mouse_palm": [112, 748]
        },
        "layers": [
            {"id": "reference", "file": "00_reference/maid_reference_v3.png", "status": "reference"},
            {"id": "keyboard", "file": "10_props/keyboard.png", "full_file": "10_props/keyboard.full.png", "crop_source": kb_bbox, "status": "rough_cut_ready_for_glow"},
            {"id": "mouse_with_cable", "file": "10_props/mouse_with_cable.png", "full_file": "10_props/mouse.full.png", "crop_source": mouse_bbox, "status": "rough_cut_ready_for_click_glow"},
            {"id": "head_face_rough", "file": "40_head_face/head_face_rough_v1.png", "status": "needs_hair_chair_separation"},
            {"id": "iris_l", "file": "40_head_face/iris_l.png", "status": "ready"},
            {"id": "iris_r", "file": "40_head_face/iris_r.png", "status": "ready"},
            {"id": "tail", "status": "planned_cut_and_base_inpaint"},
            {"id": "chair", "status": "planned_occluded_repair"},
            {"id": "body_clothes", "status": "planned_arm_hole_repair"},
            {"id": "hair_front_back", "status": "planned_separation"},
            {"id": "upper_arm_l_r", "status": "planned_new_joint_art"},
            {"id": "forearm_hand_typing_l_r", "status": "planned_new_joint_art"},
            {"id": "forearm_hand_mouse_l", "status": "planned_dedicated_pose_art"},
        ],
        "archived_not_rig_v2": [
            "50_arms_hands/archive_forearm_l_v1.png",
            "50_arms_hands/archive_forearm_r_v1.png"
        ]
    }
    (OUT / "manifest.v2.json").write_text(
        json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8"
    )
    readme = """# 柒嘿女仆 Rig V2

所有 `*.full.png` 保持 1000×909 原坐标；裁剪图通过 manifest 的 `crop_source` 回贴。

## 制作顺序

1. 键盘、鼠标、线缆和点击/按键发光锚点。
2. 椅子、尾巴、身体和裙摆补底，确定髋部与尾部支点。
3. 后发、头脸、前发/猫耳、瞳孔，确定颈部和头部支点。
4. 肩、上臂、肘、前臂、腕和可替换手型；打字与握鼠标分别出姿势素材。
5. 按 z-order 合成待机、打字、鼠标姿势检查图，再接入 WPF。

旧 `maid_layers_v1` 与 `maid_forearm_*_cut.png` 仅作参考/归档，不再直接作为最终关节层。
"""
    (OUT / "README.md").write_text(readme, encoding="utf-8")
    print(OUT)
    print("keyboard", kb_bbox, kb_crop.size)
    print("mouse", mouse_bbox, mouse_crop.size)


if __name__ == "__main__":
    main()

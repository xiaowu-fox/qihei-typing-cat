# -*- coding: utf-8 -*-
"""
Build a program-oriented layered source package for the HD maid skin.

The source illustration is flattened. This script only assembles already
generated aligned plates / extracted layers; it does not invent hidden pixels.
Areas that still need manual paint-over are explicitly documented.
"""
from __future__ import annotations

import json
import shutil
import zipfile
from pathlib import Path

import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

from pytoshop import enums
from pytoshop.user import nested_layers

ROOT = Path(r"D:\qihei-typing-cat")
ASSETS = ROOT / "assets"
CONCEPT = ROOT / "开发资料" / "概念图"
OUT_ROOT = ROOT / "开发资料" / "分层源文件"
OUT = OUT_ROOT / "maid_layers_v1"
LAYERS = OUT / "layers"
REPAIR = OUT / "repair_reference"
W, H = 1000, 909

for d in (LAYERS, REPAIR):
    d.mkdir(parents=True, exist_ok=True)


def save_full(img: Image.Image, name: str) -> Path:
    img = img.convert("RGBA")
    path = LAYERS / name
    img.save(path)
    return path


def transparent_canvas() -> Image.Image:
    return Image.new("RGBA", (W, H), (0, 0, 0, 0))


def head_layer(eye_base: Image.Image, name: str) -> dict:
    # 无虹膜底板与原图整体对齐；只取头部/脖颈上方，避免把原图手部带回身体键盘层。
    alpha = np.asarray(eye_base.getchannel("A"), dtype=np.float32)
    fade = np.ones(H, dtype=np.float32)
    y0, y1 = 405, 438
    for y in range(y0, y1):
        fade[y] = max(0.0, (y1 - y) / float(y1 - y0))
    fade[y1:] = 0.0
    alpha = alpha * fade[:, None]
    layer = eye_base.convert("RGBA")
    layer.putalpha(Image.fromarray(alpha.astype(np.uint8), "L"))
    path = save_full(layer, name)
    return {
        "id": Path(name).stem,
        "file": f"layers/{name}",
        "kind": "head_face_without_irises",
        "fade_y_source": [y0, y1],
        "note": "头部区域来自无虹膜对齐图；y=405-438 向脖颈/蝴蝶结柔和过渡。",
    }


def placed_crop(crop_path: Path, box, name: str) -> tuple[Image.Image, dict]:
    x0, y0, x1, y1 = box
    crop = Image.open(crop_path).convert("RGBA")
    if crop.size != (x1 - x0, y1 - y0):
        crop = crop.resize((x1 - x0, y1 - y0), Image.LANCZOS)
    full = transparent_canvas()
    full.alpha_composite(crop, (x0, y0))
    path = save_full(full, name)
    return full, {
        "id": Path(name).stem,
        "file": f"layers/{name}",
        "kind": "forearm_ik" if "forearm" in name else "iris",
        "crop_source": [x0, y0, x1, y1],
    }


def psd_image(name: str, img: Image.Image, visible: bool = True):
    arr = np.asarray(img.convert("RGBA"), dtype=np.uint8)
    channels = {
        enums.ChannelId.red: np.ascontiguousarray(arr[:, :, 0]),
        enums.ChannelId.green: np.ascontiguousarray(arr[:, :, 1]),
        enums.ChannelId.blue: np.ascontiguousarray(arr[:, :, 2]),
        enums.ChannelId.transparency: np.ascontiguousarray(arr[:, :, 3]),
    }
    return nested_layers.Image(
        name=name,
        visible=visible,
        top=0,
        left=0,
        bottom=H,
        right=W,
        channels=channels,
        color_mode=enums.ColorMode.rgb,
    )


def checkerboard(size=(W, H), cell=24):
    img = Image.new("RGBA", size, (255, 255, 255, 255))
    draw = ImageDraw.Draw(img)
    for y in range(0, H, cell):
        for x in range(0, W, cell):
            if ((x // cell) + (y // cell)) % 2 == 0:
                draw.rectangle((x, y, x + cell, y + cell), fill=(238, 238, 238, 255))
    return img


# 1. Base plate: AI-assisted hand removal + original alpha.
original = Image.open(ASSETS / "maid_art.png").convert("RGBA")
nohands = Image.open(CONCEPT / "maid_nohands_aligned.png").convert("RGBA")
if nohands.size != (W, H):
    nohands = nohands.resize((W, H), Image.LANCZOS)
nohands.putalpha(original.getchannel("A"))
body_path = save_full(nohands, "01_body_keyboard_fixed_cuffs.png")

# 2. Head / eye-white repair layer.
eye_base = Image.open(ASSETS / "maid_base_eyes.png").convert("RGBA")
head_meta = head_layer(eye_base, "02_head_no_irises.png")

# 3. Iris layers.
iris_meta = []
iris_specs = [
    ("04_iris_l.png", ASSETS / "maid_iris_l.png", (387, 281, 460, 351), [418.3, 318.0], [0.5, 0.5]),
    ("05_iris_r.png", ASSETS / "maid_iris_r.png", (531, 269, 604, 340), [571.6, 305.0], [0.5, 0.5]),
]
iris_images = []
for name, path, box, center, origin in iris_specs:
    img, meta = placed_crop(path, box, name)
    meta["center_source"] = center
    meta["normalized_origin"] = origin
    iris_meta.append(meta)
    iris_images.append(img)

# 4. Forearm / cuff / hand IK layers.
forearm_offsets = json.loads((ASSETS / "maid_forearm_offsets.json").read_text(encoding="utf-8"))
forearm_specs = [
    ("l", "06_forearm_l.png", "maid_forearm_l.png"),
    ("r", "07_forearm_r.png", "maid_forearm_r.png"),
]
forearm_meta = []
forearm_images = []
for side, name, src_name in forearm_specs:
    off = forearm_offsets[side]
    cx, cy, cw, ch = off["crop"]
    box = (cx, cy, cx + cw, cy + ch)
    img, meta = placed_crop(ASSETS / src_name, box, name)
    meta.update({
        "elbow_source": off["elbow"],
        "hand_reference_source": off["hand"],
        "elbow_normalized_origin": off["elbow_origin"],
        "hand_normalized_origin": off["hand_origin"],
        "animation": {
            "pivot": "elbow_source",
            "target": "mapped key center plus palm offset",
            "current_runtime_clamp_deg": [-23, 23],
            "current_runtime_translate_clamp_root_px": {"x": [-11, 11], "y": [-8, 10]},
        },
        "known_issue": "自动蒙版可能带入少量围裙/袖口边缘；移动前建议手绘 alpha 与补底。",
    })
    forearm_meta.append(meta)
    forearm_images.append(img)

# 5. Reference layer.
ref_path = save_full(original, "00_reference_original_hidden.png")

# 6. Rest composite: body + eyes + irises + forearms.
comp = nohands.copy()
comp.alpha_composite(Image.open(LAYERS / Path(head_meta["file"]).name).convert("RGBA"))
for img in iris_images:
    comp.alpha_composite(img)
for img in forearm_images:
    comp.alpha_composite(img)
comp_path = OUT / "maid_layers_v1_rest_composite.png"
comp.save(comp_path)

preview = checkerboard()
preview.alpha_composite(comp)
preview_path = OUT / "maid_layers_v1_preview_checker.png"
preview.convert("RGB").save(preview_path)

# 7. Copy repair references.
repair_files = [
    (CONCEPT / "maid_no_cuffs_ai_v1.png", "ai_no_cuffs_redraw_NOT_aligned.png"),
    (CONCEPT / "maid_forearm_inpaint_v3.png", "forearm_clean_plate_attempt_v3.png"),
    (CONCEPT / "maid_forearm_mask_v3.png", "forearm_auto_mask_v3.png"),
    (ASSETS / "maid_base_forearms.png", "forearm_inpaint_plate_v3.png"),
]
for src, dst_name in repair_files:
    if src.exists():
        shutil.copy2(src, REPAIR / dst_name)

# 8. Manifest consumed by future runtime/tooling.
manifest = {
    "version": "maid-layers-v1",
    "character": "柒嘿 / 黑猫女仆",
    "canvas": {"width": W, "height": H},
    "runtime_display": {
        "root_canvas": [420, 400],
        "art_width": 330,
        "art_height": 300,
        "art_margin": [48, 82],
        "source_to_root_scale": [0.33, 300 / 909],
    },
    "key_mapping": {
        "function": "MapMaidDeskPoint",
        "formula_root": "new Point(237 - (p.X - 244) * 1.02, 338 + (p.Y - 332) * 1.18)",
        "left_right_threshold_root_x": 237,
        "note": "旧矢量键盘坐标到女仆盘面的近似镜像映射，仍需逐键校准。",
    },
    "z_order_bottom_to_top": [
        "00_reference_original_hidden.png",
        "01_body_keyboard_fixed_cuffs.png",
        "02_head_no_irises.png",
        "04_iris_l.png",
        "05_iris_r.png",
        "06_forearm_l.png",
        "07_forearm_r.png",
    ],
    "layers": [
        {
            "id": "body_keyboard_fixed_cuffs",
            "file": "layers/01_body_keyboard_fixed_cuffs.png",
            "kind": "merged_body_desk",
            "note": "AI 去手掌并对齐的底板；仍保留固定袖口，前臂层移动时可能出现袖口重影。要做大幅 IK，需要把这两个袖口也修掉，并补出衣服/键盘。",
        },
        head_meta,
        *iris_meta,
        *forearm_meta,
    ],
    "repair_reference_directory": "repair_reference/",
    "not_included_yet": [
        "独立头部/头发/耳朵骨骼层",
        "独立上臂/肩关节层",
        "独立手指层",
        "鼠标层与鼠标按压差分",
        "睡眠/开心完整表情仍为整图差分",
    ],
}
(OUT / "manifest.json").write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8")

readme = """柒嘿打字猫 · 黑猫女仆分层源文件 v1
================================

这是面向程序动画的分层包，不是画师手绘 PSD 母版。原始立绘是一张扁平 PNG，
被手臂挡住的键盘、衣服和袖口无法通过拆层真正恢复；本包只整理当前已经生成、
可对齐的素材，并把仍需精修的位置单独标出。

图层顺序（从下到上）
1. 00_reference_original_hidden.png  原始参考，PSD 中默认隐藏
2. 01_body_keyboard_fixed_cuffs.png  去手掌键盘/身体底板（仍有固定袖口）
3. 02_head_no_irises.png  头部/脸部无虹膜层（脖颈处柔和过渡）
4. 04_iris_l.png / 05_iris_r.png    可移动虹膜
5. 06_forearm_l.png / 07_forearm_r.png  肘以下前臂+袖口+手

动画坐标见 manifest.json。当前程序 IK 以肘部为旋转支点，并对同排左右找键做
小幅平移补偿。若移动幅度增大，固定袖口、肘部补底和键盘遮挡会更容易穿帮。

建议的精修顺序
1. 在 01 层中移除两个白色袖口/手腕，补全黑色袖子、白色荷叶边和键盘。
2. 精修 06/07 的 alpha，尤其右侧当前自动蒙版带入的围裙边缘。
3. 若要覆盖更远的键，再拆出上臂层和肩关节补底；只靠前臂平移会露接缝。
4. 若要头部/耳朵动画，需要单独拆头发、脸部、耳朵，或制作对应差分帧。

repair_reference 内：
- ai_no_cuffs_redraw_NOT_aligned.png 是 AI 尝试移除袖口的重绘图，姿势/键盘布局
  有变化，不能直接替换程序坐标，只可作为手绘补底参考。
- forearm_* 是自动蒙版和 OpenCV 补底实验，存在键帽变色/涂抹，也仅作参考。

睡眠、开心表情目前仍是完整差分图，未拆成可叠加骨骼层。
"""
(OUT / "README_分层说明.txt").write_text(readme, encoding="utf-8")

# 9. Write PSD.
psd_layers = [
    nested_layers.Group(
        name="IK_forearms",
        closed=False,
        layers=[
            psd_image("07_forearm_r", forearm_images[1]),
            psd_image("06_forearm_l", forearm_images[0]),
        ],
    ),
    nested_layers.Group(
        name="eyes",
        closed=False,
        layers=[
            psd_image("05_iris_r", iris_images[1]),
            psd_image("04_iris_l", iris_images[0]),
            psd_image("02_head_no_irises", Image.open(LAYERS / "02_head_no_irises.png")),
        ],
    ),
    psd_image("01_body_keyboard_fixed_cuffs", nohands),
    psd_image("00_reference_original_HIDDEN", original, visible=False),
]
psd = nested_layers.nested_layers_to_psd(
    psd_layers,
    color_mode=enums.ColorMode.rgb,
    compression=enums.Compression.raw,
    size=(W, H),
)
psd_path = OUT_ROOT / "柒嘿女仆_程序分层源文件_v1.psd"
with open(psd_path, "wb") as f:
    psd.write(f)

# 10. Zip package.
zip_path = OUT_ROOT / "maid_layers_v1.zip"
if zip_path.exists():
    zip_path.unlink()
with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as zf:
    for file in OUT.rglob("*"):
        if file.is_file():
            zf.write(file, file.relative_to(OUT_ROOT))
    zf.write(psd_path, psd_path.name)

print(json.dumps({
    "out_dir": str(OUT),
    "psd": str(psd_path),
    "zip": str(zip_path),
    "rest_composite": str(comp_path),
    "preview": str(preview_path),
}, ensure_ascii=False, indent=2))

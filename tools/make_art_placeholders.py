"""Create labeled placeholder art for every card, power, relic and character image, plus NarutoSaga/images/ART_LIST.md.

Run from the project root:  python tools/make_art_placeholders.py
Existing images are never overwritten, so it is safe to rerun after adding cards (only the new ones get a placeholder).
File names must match NarutoSagaCode/Core/Art.cs: the class name in snake_case.
"""
import json
import math
import re
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parent.parent
CODE = ROOT / "NarutoSagaCode"
IMAGES = ROOT / "NarutoSaga" / "images"
LOC = ROOT / "NarutoSaga" / "localization"
FONT = "C:/Windows/Fonts/msyhbd.ttc"
FONT_REGULAR = "C:/Windows/Fonts/msyh.ttc"

SCHOOL_NAMES = {"basic": "基础", "rampage": "暴走", "genjutsu": "幻术", "bond": "羁绊", "general": "通用", "tokens": "衍生牌"}
TYPE_COLORS = {"Attack": (192, 57, 43), "Skill": (36, 113, 163), "Power": (212, 172, 13)}
TYPE_NAMES = {"Attack": "攻击", "Skill": "技能", "Power": "能力"}
ORANGE = (242, 140, 40)


def snake(name: str) -> str:
    return re.sub(r"(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])", "_", name).lower()


def font(size: int, bold: bool = True):
    return ImageFont.truetype(FONT if bold else FONT_REGULAR, size)


def load_loc(file: str) -> tuple[dict, dict]:
    return (json.loads((LOC / "zhs" / file).read_text(encoding="utf-8")),
            json.loads((LOC / "eng" / file).read_text(encoding="utf-8")))


def title(loc: tuple[dict, dict], cls: str) -> tuple[str, str]:
    key = f"NARUTOSAGA-{snake(cls).upper()}.title"
    if key not in loc[0] and cls.endswith("Power"):
        # Powers without their own text (the temporary Strength downs) are named after the card that applies them.
        card_key = f"NARUTOSAGA-{snake(cls[:-5]).upper()}.title"
        if card_key in cards_loc[0]:
            return cards_loc[0][card_key], cards_loc[1][card_key]
    return loc[0].get(key, cls), loc[1].get(key, cls)


def find_classes(base_pattern: str, folders: list[str]):
    """Yield (class name, file text, path) for non-abstract classes whose base matches base_pattern."""
    for folder in folders:
        for path in sorted((CODE / folder).rglob("*.cs")):
            text = path.read_text(encoding="utf-8-sig")
            for m in re.finditer(r"public (sealed |abstract )?class (\w+)\s*(\([^)]*\))?\s*:\s*([^{\n]+)", text):
                if m.group(1) == "abstract ":
                    continue
                if re.search(base_pattern, m.group(4)):
                    yield m.group(2), text, path


def fit(draw, text, max_width, size, bold=True):
    while size > 8:
        f = font(size, bold)
        if draw.textlength(text, font=f) <= max_width:
            return f
        size -= 2
    return font(8, bold)


def centered(draw, xy, text, f, fill):
    draw.text(xy, text, font=f, fill=fill, anchor="mm")


def gradient(size, color):
    w, h = size
    img = Image.new("RGBA", size)
    light = tuple(min(255, int(c + (255 - c) * 0.3)) for c in color)
    dark = tuple(int(c * 0.35) for c in color)
    px = img.load()
    for y in range(h):
        t = y / max(1, h - 1)
        row = tuple(int(light[i] + (dark[i] - light[i]) * t) for i in range(3)) + (255,)
        for x in range(w):
            px[x, y] = row
    return img


def short(name: str, n: int = 2) -> str:
    """First characters of a Chinese name, skipping the part before '·' (e.g. 风遁·螺旋手里剑 -> 螺旋)."""
    core = name.split("·")[-1]
    return core[:n]


created, skipped = [], []


def save(img, rel: str):
    path = IMAGES / rel
    if path.exists():
        skipped.append(rel)
        return
    path.parent.mkdir(parents=True, exist_ok=True)
    img.save(path)
    created.append(rel)


# ---------- cards ----------
def card_image(zh, en, ctype, rel):
    w, h = 1000, 760
    img = gradient((w, h), TYPE_COLORS.get(ctype, (127, 140, 141)))
    d = ImageDraw.Draw(img)
    d.rectangle([24, 24, w - 25, h - 25], outline=(255, 255, 255, 140), width=4)
    d.text((48, 40), "占位图 PLACEHOLDER", font=font(30), fill=(255, 255, 255, 170))
    centered(d, (w / 2, h / 2 - 60), zh, fit(d, zh, w - 120, 130), (255, 255, 255))
    centered(d, (w / 2, h / 2 + 70), en, fit(d, en, w - 120, 52, False), (255, 255, 255, 220))
    centered(d, (w / 2, h - 70), f"{rel}  ·  1000×760", font(28, False), (255, 255, 255, 170))
    return img


cards_loc = load_loc("cards.json")
cards = []
for cls, text, path in find_classes(r"\bNarutoCard\b", ["Cards"]):
    ns = re.search(r"namespace\s+([\w.]+)", text).group(1)
    school = ns.split(".")[-1].lower()
    m = re.search(rf"class {cls}\s*\([^)]*\)\s*:\s*NarutoCard\(\s*[^,]+,\s*CardType\.(\w+)\s*,\s*CardRarity\.(\w+)", text)
    ctype, rarity = (m.group(1), m.group(2)) if m else ("Skill", "?")
    zh, en = title(cards_loc, cls)
    rel = f"card_portraits/{school}/{snake(cls)}.png"
    save(card_image(zh, en, ctype, rel), rel)
    cards.append((school, zh, en, ctype, rarity, rel))


# ---------- powers ----------
def power_small(zh):
    img = Image.new("RGBA", (64, 64), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.ellipse([2, 2, 61, 61], fill=ORANGE + (255,), outline=(255, 255, 255, 255), width=3)
    centered(d, (32, 31), short(zh), fit(d, short(zh), 50, 24), (255, 255, 255))
    return img


def power_big(zh, en, rel):
    img = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    d.ellipse([6, 6, 249, 249], fill=ORANGE + (255,), outline=(255, 255, 255, 255), width=8)
    centered(d, (128, 112), zh, fit(d, zh, 200, 52), (255, 255, 255))
    centered(d, (128, 162), en, fit(d, en, 190, 22, False), (255, 255, 255, 230))
    centered(d, (128, 200), "占位图", font(18, False), (255, 255, 255, 180))
    return img


powers_loc = load_loc("powers.json")
powers = []
# Powers that show a base-game icon (same effect as a vanilla power); no placeholder, nothing to draw.
VANILLA_ICON = {
    "ParasiticInsectsPower": "piercing_wail_power", "ShadowImitationPower": "piercing_wail_power",
    "FirstGateOpeningPower": "flex_potion_power", "ShadowClonePower": "duplication_power",
    "SageModePower": "echo_form_power",
    "ReverseSummoningPower": "retain_hand_power", "ShogiFormationPower": "retain_hand_power",
    "SpyNetworkPower": "retain_hand_power",
    "StretchPower": "beta/stretch_power",
}
vanilla_powers = []
for cls, text, path in find_classes(r"\bNarutoPower\b|ICustomPower", ["Powers", "Genjutsu", "Chakra", "Bonds", "RasenganRub"]):
    zh, en = title(powers_loc, cls)
    if cls in VANILLA_ICON:
        vanilla_powers.append((zh, en, VANILLA_ICON[cls]))
        continue
    small, big = f"powers/{snake(cls)}.png", f"powers/big/{snake(cls)}.png"
    save(power_small(zh), small)
    save(power_big(zh, en, big), big)
    powers.append((zh, en, small, big))


# ---------- relics ----------
def relic_shape(size, fill):
    img = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    pad = max(3, size // 14)
    d.rounded_rectangle([pad, pad, size - pad - 1, size - pad - 1], radius=size // 5, fill=fill)
    return img, d


def relic_small(zh):
    img, d = relic_shape(85, (139, 90, 43, 255))
    centered(d, (42, 42), short(zh), fit(d, short(zh), 64, 28), (255, 255, 255))
    return img


def relic_outline():
    img, _ = relic_shape(85, (255, 255, 255, 255))
    return img


def relic_big(zh, en):
    img, d = relic_shape(256, (139, 90, 43, 255))
    centered(d, (128, 108), zh, fit(d, zh, 210, 46), (255, 255, 255))
    centered(d, (128, 158), en, fit(d, en, 200, 22, False), (255, 255, 255, 230))
    centered(d, (128, 200), "占位图", font(18, False), (255, 255, 255, 180))
    return img


relics_loc = load_loc("relics.json")
relics = []
for cls, text, path in find_classes(r"\bNarutoRelic\b", ["Relics"]):
    zh, en = title(relics_loc, cls)
    m = re.search(r"RelicRarity\.(\w+)", text)
    rarity = m.group(1) if m else "?"
    s = snake(cls)
    save(relic_small(zh), f"relics/{s}.png")
    save(relic_outline(), f"relics/outline/{s}.png")
    save(relic_big(zh, en), f"relics/big/{s}.png")
    relics.append((zh, en, rarity, f"relics/{s}.png", f"relics/outline/{s}.png", f"relics/big/{s}.png"))


# ---------- character ----------
def labeled(size, color, lines, shape="rect", radius=0):
    w, h = size
    img = Image.new("RGBA", size, (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    if shape == "circle":
        d.ellipse([1, 1, w - 2, h - 2], fill=color + (255,), outline=(255, 255, 255, 255), width=max(1, w // 24))
    elif shape == "silhouette":
        d.ellipse([1, 1, w - 2, h - 2], fill=(255, 255, 255, 255))
        return img
    elif shape == "pin":
        r = w // 2 - 1
        d.ellipse([1, 1, w - 2, 2 * r], fill=color + (255,))
        d.polygon([(4, r + 6), (w - 5, r + 6), (w // 2, h - 2)], fill=color + (255,))
    else:
        d.rounded_rectangle([0, 0, w - 1, h - 1], radius=radius, fill=color + (255,), outline=(255, 255, 255, 200), width=2)
    step = h / (len(lines) + 1)
    for i, (text, size_px) in enumerate(lines):
        centered(d, (w / 2, step * (i + 1)), text, fit(d, text, w - 8, size_px), (255, 255, 255))
    return img


def combat_pose(name_zh, name_en):
    """800x800 transparent canvas with guides: a 650 px tall figure box standing on the bottom centre, facing right."""
    w, h, fig_w, fig_h = 800, 800, 300, 650
    img = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    x0, y0 = (w - fig_w) // 2, h - fig_h
    d.rounded_rectangle([x0, y0, x0 + fig_w, h - 1], radius=40, fill=ORANGE + (150,), outline=(255, 255, 255, 220), width=3)
    d.line([(0, h - 2), (w, h - 2)], fill=(255, 255, 255, 255), width=3)  # feet line
    d.line([(w // 2, h - 30), (w // 2, h)], fill=(255, 255, 255, 255), width=3)  # feet centre
    centered(d, (w / 2, y0 + 120), name_zh, font(64), (255, 255, 255))
    centered(d, (w / 2, y0 + 200), name_en, font(32, False), (255, 255, 255, 230))
    centered(d, (w / 2, y0 + 300), "面朝右 →", font(44), (255, 255, 255))
    centered(d, (w / 2, y0 + 400), "人物高约 650", font(30, False), (255, 255, 255, 230))
    centered(d, (w / 2, y0 + 450), "脚踩底边、左右居中", font(30, False), (255, 255, 255, 230))
    centered(d, (w / 2, y0 + 540), "800×800 透明背景", font(26, False), (255, 255, 255, 200))
    return img


def energy_icon(size, swirl=True):
    """Nine-pointed gem star (one point per tail; the Regent's has eight), drawn 4x and scaled down."""
    s4 = size * 4
    img = Image.new("RGBA", (s4, s4), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    c, n, a0 = s4 / 2, 9, -math.pi / 2  # first point straight up

    def pt(rad, i):  # i counts in points; half steps are the valleys
        ang = a0 + 2 * math.pi * i / n
        return c + rad * math.cos(ang), c + rad * math.sin(ang)

    tip, valley, hub_r = s4 * 0.49, s4 * 0.355, s4 * 0.27
    d.polygon([p for i in range(n) for p in (pt(tip, i), pt(valley, i + 0.5))], fill=(95, 25, 12, 255))  # dark rim
    for i in range(n):  # each point: a lit left facet and a shaded right facet
        t = pt(tip * 0.93, i)
        d.polygon([t, pt(valley * 0.93, i - 0.5), pt(hub_r, i - 0.5), pt(hub_r, i)], fill=(255, 128, 48, 255))
        d.polygon([t, pt(hub_r, i), pt(hub_r, i + 0.5), pt(valley * 0.93, i + 0.5)], fill=(214, 68, 26, 255))
    d.polygon([pt(hub_r, i + 0.5) for i in range(n)], fill=(150, 40, 18, 255))  # bevel
    d.polygon([pt(s4 * 0.25, i + 0.5) for i in range(n)], fill=(240, 105, 34, 255))
    cr = s4 * 0.19
    d.ellipse([c - cr, c - cr, c + cr, c + cr], fill=(255, 196, 70, 255))
    if swirl:
        turns = 2.3
        spiral = [pt(cr * (0.06 + 0.82 * t / 239), 9 * turns * t / 239) for t in range(240)]
        d.line(spiral, fill=(232, 104, 30, 255), width=max(2, int(s4 * 0.03)), joint="curve")
    return img.resize((size, size), Image.LANCZOS)


GREY = (90, 90, 90)
character = [
    ("combat_idle.png", (800, 800), "战斗待机（呼吸）第 1 帧（透明背景，人物高约 650、脚在 y=790 居中；游戏里缩到一半显示）。"
     "scenes/combat.tscn 按 1→7→1 来回播放，每帧 0.15 秒", combat_pose("战斗站姿 1", "combat idle 1")),
    *[(f"combat_idle_{i}.png", (800, 800), f"战斗待机（呼吸）第 {i} 帧（同上，脚的位置不变）",
       combat_pose(f"战斗站姿 {i}", f"combat idle {i}")) for i in range(2, 8)],
    *[(f"combat_attack_{i}.png", (1200, 800), f"攻击第 {i} 帧（{name}；1200×800 透明，脚和待机帧同一位置：画布中心下方 390）。"
       "攻击动画从待机第 1 帧开始、回到待机第 1 帧结束", combat_pose(f"攻击 {i}", f"attack {i}"))
      for i, name in enumerate(["蓄力", "斩击", "斩击过渡", "随势", "收刀", "回到架势", "站稳"], 1)],
    *[(f"combat_cast_{i}.png", (800, 800), f"施法第 {i} 帧（{name}；800×800 透明，脚和待机帧同一位置）。"
       "施法动画：待机1→1→2→3→4→1→5→待机1，技能牌用（能力牌暂时没有动画）", combat_pose(f"施法 {i}", f"cast {i}"))
      for i, name in enumerate(["举刀", "刀立面前闭眼", "睁眼红瞳", "红瞳围巾飘起", "回到架势"], 1)],
    *[(f"combat_die_{i}.png", (1200, 800), f"死亡第 {i} 帧（{name}；1200×800 透明，脚和待机帧同一位置：画布中心下方 390）。"
       "死亡动画从待机第 1 帧开始，停在最后一帧", combat_pose(f"死亡 {i}", f"die {i}"))
      for i, name in enumerate(["中招", "下沉", "倒地"], 1)],
    ("combat_hurt_1.png", (800, 800), "受击（后仰龇牙；800×800 透明，脚和待机帧同一位置）。"
     "只有这一张，场景里加了击退、抖动和红闪让它顺", combat_pose("受击", "hurt")),
    ("rest_site.png", (481, 983), "篝火人物（坐着休息，透明底；scenes/rest_site.tscn 显示为一半大小，带呼吸动画）",
     combat_pose("篝火", "rest site")),
    ("merchant.png", (574, 1024), "商店人物（站姿，透明底，脚在底边；scenes/merchant.tscn 显示为 0.33 倍，带呼吸动画）",
     combat_pose("商店", "merchant")),
    ("select_bg.png", (1920, 1080), "角色选择界面的背景（人物画在背景里；由 scenes/char_select_bg.tscn 铺满全屏）",
     labeled((1920, 1080), (40, 40, 60), [("角色选择背景", 120), ("1920×1080", 60)])),
    ("char_select.png", (132, 196), "角色选择按钮（已做好：战斗待机第 1 帧的头部特写，橙色底、立体边框）", labeled((132, 196), ORANGE, [("无名", 34), ("人柱力", 30), ("132×196", 14)], radius=10)),
    ("char_select_locked.png", (132, 195), "角色选择按钮（未解锁；已做好：同构图的黑色剪影、灰底）", labeled((132, 195), GREY, [("锁定", 34), ("locked", 18), ("132×195", 14)], radius=10)),
    ("top_panel_icon.png", (88, 88), "左上角角色头像（已做好：头部，透明底）", labeled((88, 88), ORANGE, [("人柱", 28)], shape="circle")),
    ("top_panel_icon_outline.png", (88, 88), "左上角头像描边（白色剪影，已按头像生成）", labeled((88, 88), ORANGE, [], shape="silhouette")),
    ("map_marker.png", (49, 64), "地图上的位置标记", labeled((49, 64), ORANGE, [("人", 20)], shape="pin")),
    ("energy_big.png", (74, 74), "卡牌左上角费用球（九角星，一角一尾；已由脚本画好，可直接用）", energy_icon(74)),
    ("energy_text.png", (24, 24), "卡牌文字里的能量图标（同上，小图不画螺旋）", energy_icon(24, swirl=False)),
]
for gesture, zh in [("rock", "石头"), ("paper", "布"), ("scissors", "剪刀"), ("point", "指向")]:
    character.append((f"multiplayer_hand_{gesture}.png", (422, 1200), f"多人模式的手（{zh}）",
                      labeled((422, 1200), ORANGE, [("多人模式的手", 40), (zh, 90), (gesture, 40), ("422×1200", 28)], radius=30)))
for file, size, desc, img in character:
    save(img, f"character/{file}")


# ---------- ART_LIST.md ----------
def rows_cards():
    order = ["basic", "rampage", "genjutsu", "bond", "general", "tokens"]
    out = []
    for school in order:
        group = [c for c in cards if c[0] == school]
        if not group:
            continue
        out.append(f"\n### {SCHOOL_NAMES.get(school, school)}（`card_portraits/{school}/`，{len(group)} 张）\n")
        out.append("| 文件 | 卡牌 | English | 类型 | 稀有度 |")
        out.append("| --- | --- | --- | --- | --- |")
        for _, zh, en, ctype, rarity, rel in sorted(group, key=lambda c: c[5]):
            out.append(f"| `{rel.split('/')[-1]}` | {zh} | {en} | {TYPE_NAMES.get(ctype, ctype)} | {rarity} |")
    return "\n".join(out)


md = f"""# 美术清单

这个文件夹里每张图都是**占位图**。用同名、同尺寸的 PNG 覆盖它，再 `dotnet build`，游戏里就会换成你的图。

- 文件名必须保持不变（代码按文件名找图，见 `NarutoSagaCode/Core/Art.cs`）。
- 尺寸和原版一致；画大一点再缩小到这个尺寸效果最好。透明背景请用带透明通道的 PNG。
- 删掉某张图也没关系，游戏会退回原来的占位（卡图是按类型上色的渐变，能力和遗物借用原版图标）。
- 加了新卡、新能力或新遗物后，运行 `python tools/make_art_placeholders.py`，只会给新的补占位图，不会覆盖你画好的。

总计：卡图 {len(cards)} 张，能力 {len(powers)} 个（每个 2 张），遗物 {len(relics)} 个（每个 3 张），角色 {len(character)} 张。

## 卡图 `card_portraits/` — 1000×760

画面会被卡框裁掉一部分边缘，重要内容放中间。
{rows_cards()}

## 能力图标 `powers/` — 64×64，大图 `powers/big/` — 256×256

小图显示在角色血条下方，大图显示在悬停说明里。透明背景。

| 文件 | 能力 | English |
| --- | --- | --- |
""" + "\n".join(f"| `{small.split('/')[-1]}` | {zh} | {en} |" for zh, en, small, big in sorted(powers, key=lambda p: p[2])) + f"""

这些能力和原版能力效果相同，直接用原版图标，不用画：

| 能力 | English | 原版图标 |
| --- | --- | --- |
""" + "\n".join(f"| {zh} | {en} | `{icon}` |" for zh, en, icon in sorted(vanilla_powers, key=lambda p: p[2])) + f"""

## 遗物图标 `relics/` — 85×85，描边 `relics/outline/` — 85×85，大图 `relics/big/` — 256×256

描边图是同形状的**纯白剪影**（比图标略大一圈），游戏用它画悬停高光。透明背景。

| 文件 | 遗物 | English | 稀有度 |
| --- | --- | --- | --- |
""" + "\n".join(f"| `{small.split('/')[-1]}` | {zh} | {en} | {rarity} |" for zh, en, rarity, small, outline, big in sorted(relics, key=lambda r: r[3])) + """

## 角色 `character/`

| 文件 | 尺寸 | 用途 |
| --- | --- | --- |
""" + "\n".join(f"| `{file}` | {size[0]}×{size[1]} | {desc} |" for file, size, desc, img in character) + """

能量图标（`energy_big` 和 `energy_text`）两张都在时才会生效，否则用铁甲战士的能量图标。

## 暂时不能用 PNG 替换的

这些在游戏里是 Godot 场景（.tscn），还没做，现在仍借用铁甲战士的：

- 战斗中的角色立绘和动画
- 篝火休息时的角色动画、商店里的角色
- 战斗中的能量球计数器
- 卡牌拖动时的拖尾特效
"""
(IMAGES / "ART_LIST.md").write_text(md, encoding="utf-8")

print(f"created {len(created)}, kept {len(skipped)} existing")
missing = [c for c in cards if c[1] == c[2]] + [p for p in powers if p[0] == p[1]] + [r for r in relics if r[0] == r[1]]
for m in missing:
    print("no localization title:", m)

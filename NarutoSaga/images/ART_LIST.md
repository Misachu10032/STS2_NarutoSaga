# 美术清单

这个文件夹里每张图都是**占位图**。用同名、同尺寸的 PNG 覆盖它，再 `dotnet build`，游戏里就会换成你的图。

- 文件名必须保持不变（代码按文件名找图，见 `NarutoSagaCode/Core/Art.cs`）。
- 尺寸和原版一致；画大一点再缩小到这个尺寸效果最好。透明背景请用带透明通道的 PNG。
- 删掉某张图也没关系，游戏会退回原来的占位（卡图是按类型上色的渐变，能力和遗物借用原版图标）。
- 加了新卡、新能力或新遗物后，运行 `python tools/make_art_placeholders.py`，只会给新的补占位图，不会覆盖你画好的。

总计：卡图 85 张，能力 21 个（每个 2 张），遗物 9 个（每个 3 张），角色 37 张。

## 卡图 `card_portraits/` — 1000×760

画面会被卡框裁掉一部分边缘，重要内容放中间。

**先古（Ancient）卡例外：606×852 竖版**，铺满整张卡（原版 break.png 等都是这个尺寸，游戏用单独的 AncientPortrait 槽位显示）。目前是查克拉涌现、无限月读。

### 基础（`card_portraits/basic/`，4 张）

| 文件 | 卡牌 | English | 类型 | 稀有度 |
| --- | --- | --- | --- | --- |
| `chakra_refine.png` | 查克拉提炼 | Chakra Refining | 技能 | Basic |
| `chakra_surge.png` | 查克拉涌现 | Chakra Surge | 技能 | Ancient（606×852 竖版） |
| `defend.png` | 防御 | Defend | 技能 | Basic |
| `strike.png` | 打击 | Strike | 攻击 | Basic |
| `tailed_beast_resonance.png` | 尾兽共鸣 | Tailed Beast Resonance | 技能 | Basic |

### 暴走（`card_portraits/rampage/`，28 张）

| 文件 | 卡牌 | English | 类型 | 稀有度 |
| --- | --- | --- | --- | --- |
| `acid_bubbles.png` | 泡遁·酸泡 | Bubble Release: Acid Bubbles | 技能 | Uncommon |
| `art_is_an_explosion.png` | 艺术就是爆炸 | Art Is an Explosion | 攻击 | Rare |
| `big_ball_rasengan.png` | 大玉螺旋丸 | Big Ball Rasengan | 技能 | Uncommon |
| `bite_me.png` | 咬我吧 | Bite Me | 技能 | Rare |
| `cat_claw.png` | 猫爪·鬼火 | Cat Claw: Will-o'-Wisp | 攻击 | Common |
| `chakra_cloak.png` | 查克拉外衣 | Chakra Cloak | 技能 | Rare |
| `cursed_seal.png` | 咒印 | Cursed Seal | 能力 | Uncommon |
| `cursed_seal_sage_transformation.png` | 咒印·仙人化 | Cursed Seal: Sage Transformation | 能力 | Rare |
| `dance_of_the_bracken.png` | 早蕨之舞 | Dance of the Seedling Fern | 攻击 | Uncommon |
| `earth_grudge_fear.png` | 地怨虞 | Earth Grudge Fear | 能力 | Rare |
| `eight_gates_death_gate.png` | 八门遁甲·死门 | Eight Gates: Gate of Death | 攻击 | Rare |
| `eight_swords_style.png` | 八刀流 | Eight Swords Style | 攻击 | Rare |
| `eight_tails_sweep.png` | 八尾·八爪横扫 | Eight Tails: Tentacle Sweep | 攻击 | Uncommon |
| `first_gate_opening.png` | 八门遁甲·开门 | Eight Gates: Gate of Opening | 技能 | Uncommon |
| `hard_work.png` | 刻苦努力 | Hard Work | 能力 | Uncommon |
| `hidden_shadow_snake_hands.png` | 潜影蛇手 | Hidden Shadow Snake Hands | 攻击 | Common |
| `hundred_healings_seal.png` | 百豪之印 | Strength of a Hundred Seal | 能力 | Rare |
| `isobu_shell.png` | 矶抚·龟甲 | Isobu: Shell | 技能 | Uncommon |
| `lava_release_red_dragon.png` | 熔遁·赤龙 | Lava Release: Red Dragon | 攻击 | Common |
| `mystical_palm.png` | 掌仙术 | Mystical Palm | 技能 | Uncommon |
| `reaper_death_seal.png` | 尸鬼封尽 | Reaper Death Seal | 技能 | Rare |
| `rub_rub_rub.png` | 搓搓搓 | Rub Rub Rub | 技能 | Uncommon |
| `samehada.png` | 鲛肌 | Samehada | 攻击 | Uncommon |
| `sand_shield.png` | 砂之盾 | Sand Shield | 技能 | Common |
| `steam_armor.png` | 沸遁·蒸汽铠 | Boil Release: Steam Armor | 能力 | Uncommon |
| `tailed_beast_bomb.png` | 尾兽玉 | Tailed Beast Bomb | 攻击 | Rare |
| `white_snake_sage_mode.png` | 仙人模式·白蛇 | Sage Mode: White Snake | 能力 | Rare |
| `wind_release_rasenshuriken.png` | 风遁·螺旋手里剑 | Wind Release: Rasenshuriken | 攻击 | Uncommon |

### 幻术（`card_portraits/genjutsu/`，22 张）

| 文件 | 卡牌 | English | 类型 | 稀有度 |
| --- | --- | --- | --- | --- |
| `almighty_push.png` | 神罗天征 | Almighty Push | 技能 | Rare |
| `byakugan.png` | 白眼 | Byakugan | 能力 | Uncommon |
| `byakugan_insight.png` | 白眼·透视 | Byakugan: Insight | 技能 | Uncommon |
| `chomei_scale_powder.png` | 重明·鳞粉隐遁 | Chomei: Scale Powder Concealment | 技能 | Rare |
| `crow_genjutsu.png` | 乌鸦幻术 | Crow Genjutsu | 技能 | Common |
| `demon_flute_dream_sound.png` | 魔笛·梦幻音锁 | Demon Flute: Chains of Fantasia | 技能 | Uncommon |
| `demonic_ice_mirrors.png` | 魔镜冰晶 | Demonic Ice Mirrors | 技能 | Uncommon |
| `demonic_illusion_hell_viewing.png` | 魔幻·奈落见之术 | Demonic Illusion: Hell Viewing | 能力 | Rare |
| `eternal_mangekyo_sharingan.png` | 永恒万花筒写轮眼 | Eternal Mangekyo Sharingan | 能力 | Rare |
| `genjutsu_reversal.png` | 幻术·反噬 | Genjutsu Reversal | 攻击 | Uncommon |
| `hidden_mist.png` | 雾隐之术 | Hidden Mist | 技能 | Uncommon |
| `infinite_tsukuyomi.png` | 无限月读 | Infinite Tsukuyomi | 能力 | Ancient（应为 606×852 竖版，现在还是 1000×760） |
| `izanami.png` | 伊邪那美 | Izanami | 技能 | Rare |
| `jashin_ritual.png` | 死司凭血 | Jashin Ritual | 技能 | Rare |
| `mangekyo_sharingan.png` | 万花筒写轮眼 | Mangekyo Sharingan | 技能 | Uncommon |
| `mind_body_disturbance.png` | 心乱身之术 | Mind Body Disturbance | 技能 | Uncommon |
| `rinnegan_insight.png` | 轮回眼·洞察 | Rinnegan: Insight | 技能 | Uncommon |
| `shadow_imitation.png` | 影子模仿术 | Shadow Imitation | 技能 | Common（卡图用的是影首缚之术那张） |
| `sharingan_genjutsu.png` | 写轮眼·幻术 | Sharingan Genjutsu | 技能 | Common |
| `silent_killing.png` | 无声杀人术 | Silent Killing | 攻击 | Common |
| `tree_bind_death.png` | 魔幻·树缚杀 | Demonic Illusion: Tree Bind Death | 攻击 | Common |
| `tsukuyomi.png` | 月读 | Tsukuyomi | 技能 | Uncommon |

### 羁绊（`card_portraits/bond/`，9 张）

| 文件 | 卡牌 | English | 类型 | 稀有度 |
| --- | --- | --- | --- | --- |
| `dream_of_rain.png` | 雨隐之梦 | Dream of the Rain Village | 能力 | Rare |
| `paper_dance.png` | 式纸之舞 | Dance of the Shikigami | 技能 | Common |
| `power_of_bonds.png` | 羁绊之力 | Power of Bonds | 能力 | Rare |
| `reverse_summoning.png` | 逆通灵之术 | Reverse Summoning | 能力 | Uncommon（本版本已删除，下个版本加回） |
| `shadow_clone_jutsu.png` | 影分身之术 | Shadow Clone Jutsu | 技能 | Rare |
| `shogi_formation.png` | 将棋布局 | Shogi Formation | 技能 | Uncommon |
| `shuriken.png` | 忍具补给 | Ninja Tool Supply | 技能 | Common |
| `telepathic_link.png` | 感知传心术 | Mind Transmission | 能力 | Uncommon |
| `will_of_fire.png` | 火之意志 | Will of Fire | 能力 | Uncommon |

### 通用（`card_portraits/general/`，19 张）

| 文件 | 卡牌 | English | 类型 | 稀有度 |
| --- | --- | --- | --- | --- |
| `cherry_blossom_impact.png` | 樱花冲 | Cherry Blossom Impact | 攻击 | Common |
| `chidori.png` | 千鸟 | Chidori | 攻击 | Common |
| `crow_puppet.png` | 傀儡术·乌鸦 | Puppet Technique: Crow | 攻击 | Uncommon |
| `edo_tensei.png` | 秽土转生 | Edo Tensei | 技能 | Rare |
| `eight_trigrams_rotation.png` | 八卦掌回天 | Eight Trigrams Palm Rotation | 技能 | Uncommon |
| `explosive_clay_shaping.png` | 起爆黏土·捏塑 | Explosive Clay | 技能 | Common |
| `hydrification_technique.png` | 水化之术 | Hydrification Technique | 技能 | Common |
| `jiraiya_spy_network.png` | 自来也的情报网 | Jiraiya's Spy Network | 技能 | Uncommon |
| `kamui.png` | 神威 | Kamui | 技能 | Rare |
| `leaf_hurricane.png` | 木叶旋风 | Leaf Hurricane | 攻击 | Common |
| `lightning_flash.png` | 雷遁·瞬身 | Lightning Release: Flash | 技能 | Uncommon |
| `multi_size_technique.png` | 倍化之术 | Multi-Size Technique | 技能 | Common |
| `parasitic_insects.png` | 寄坏虫 | Parasitic Insects | 技能 | Common |
| `sage_mode.png` | 仙人模式 | Sage Mode | 能力 | Rare |
| `sand_armor.png` | 砂之铠 | Armor of Sand | 技能 | Uncommon |
| `sand_coffin.png` | 砂缚柩 | Sand Coffin | 攻击 | Uncommon |
| `shadow_neck_bind.png` | 影首缚之术 | Shadow Neck Bind | 技能 | Uncommon（本版本已删除，卡图保留） |
| `wind_scythe.png` | 风遁·镰鼬之术 | Wind Release: Sickle Weasel | 攻击 | Common |
| `wood_dragon.png` | 木遁·木龙之术 | Wood Release: Wood Dragon | 攻击 | Uncommon |

### 衍生牌（`card_portraits/tokens/`，3 张）

| 文件 | 卡牌 | English | 类型 | 稀有度 |
| --- | --- | --- | --- | --- |
| `acid_bubble.png` | 酸泡 | Acid Bubble | 技能 | Token |
| `rasengan.png` | 螺旋丸 | Rasengan | 攻击 | Token |
| `shuriken_token.png` | 手里剑 | Shuriken | 攻击 | Token |

## 能力图标 `powers/` — 64×64，大图 `powers/big/` — 256×256

小图显示在角色血条下方，大图显示在悬停说明里。透明背景。

| 文件 | 能力 | English |
| --- | --- | --- |
| `chakra_power.png` | 尾兽查克拉 | Tailed Beast Chakra |
| `cursed_seal_power.png` | 咒印 | Cursed Seal |
| `dojutsu_power.png` | 瞳力 | Dojutsu |
| `dream_of_rain_power.png` | 雨隐之梦 | Dream of the Rain Village |
| `earth_grudge_power.png` | 地怨虞 | Earth Grudge Fear |
| `eternal_mangekyo_power.png` | 永恒万花筒 | Eternal Mangekyo |
| `genjutsu_power.png` | 幻术 | Genjutsu |
| `hard_work_power.png` | 刻苦努力 | Hard Work |
| `hell_viewing_power.png` | 奈落见之术 | Hell Viewing |
| `infinite_tsukuyomi_power.png` | 无限月读 | Infinite Tsukuyomi |
| `jashin_curse_power.png` | 死司凭血 | Jashin Ritual |
| `jinchuriki_mode_power.png` | 尾兽化 | Jinchuriki Mode |
| `kamui_power.png` | 神威 | Kamui |
| `mind_disturbed_power.png` | 心乱 | Mind Disturbed |
| `power_of_bonds_power.png` | 羁绊之力 | Power of Bonds |
| `sage_transformation_power.png` | 咒印·仙人化 | Sage Transformation |
| `steam_armor_power.png` | 蒸汽铠 | Steam Armor |
| `tailed_beast_bomb_power.png` | 尾兽玉 | Tailed Beast Bomb |
| `telepathic_link_power.png` | 感知传心术 | Mind Transmission |
| `white_snake_sage_power.png` | 仙人模式·白蛇 | Sage Mode: White Snake |
| `will_of_fire_power.png` | 火之意志 | Will of Fire |

这些能力和原版能力效果相同，直接用原版图标，不用画：

| 能力 | English | 原版图标 |
| --- | --- | --- |
| 拉伸 | Stretch | `beta/stretch_power` |
| 影分身 | Shadow Clone | `duplication_power` |
| 仙人模式 | Sage Mode | `echo_form_power` |
| 八门遁甲·开门 | Eight Gates: Gate of Opening | `flex_potion_power` |
| 寄坏虫 | Parasitic Insects | `piercing_wail_power` |
| 影子模仿术（原影首缚之术的减力量） | Shadow Imitation | `piercing_wail_power` |
| 逆通灵之术（本版本已删除） | Reverse Summoning | `retain_hand_power` |
| 将棋布局 | Shogi Formation | `retain_hand_power` |
| 情报网 | Spy Network | `retain_hand_power` |

## 遗物图标 `relics/` — 85×85，描边 `relics/outline/` — 85×85，大图 `relics/big/` — 256×256

描边图是同形状的**纯白剪影**（比图标略大一圈），游戏用它画悬停高光。透明背景。

| 文件 | 遗物 | English | 稀有度 |
| --- | --- | --- | --- |
| `chakra_scroll.png` | 查克拉卷轴 | Chakra Scroll | Common |
| `eight_trigrams_seal.png` | 八卦封印 | Eight Trigrams Seal | Starter |
| `first_hokage_necklace.png` | 初代项链 | First Hokage's Necklace | Rare |
| `fourth_hokage_scroll.png` | 四代目的卷轴 | Fourth Hokage's Scroll | Uncommon |
| `ichiraku_ramen.png` | 一乐拉面 | Ichiraku Ramen | Shop |
| `sealing_formula.png` | 封印术式 | Sealing Formula | Starter |
| `sealing_scroll.png` | 封印卷轴 | Sealing Scroll | Uncommon |
| `shisui_eye.png` | 止水之眼 | Shisui's Eye | Rare |
| `uchiha_fan.png` | 宇智波团扇 | Uchiha Fan | Rare |

## 角色 `character/`

| 文件 | 尺寸 | 用途 |
| --- | --- | --- |
| `combat_idle.png` | 800×800 | 战斗待机（呼吸）第 1 帧（透明背景，人物高约 650、脚在 y=790 居中；游戏里缩到一半显示）。scenes/combat.tscn 按 1→7→1 来回播放，每帧 0.15 秒 |
| `combat_idle_2.png` | 800×800 | 战斗待机（呼吸）第 2 帧（同上，脚的位置不变） |
| `combat_idle_3.png` | 800×800 | 战斗待机（呼吸）第 3 帧（同上，脚的位置不变） |
| `combat_idle_4.png` | 800×800 | 战斗待机（呼吸）第 4 帧（同上，脚的位置不变） |
| `combat_idle_5.png` | 800×800 | 战斗待机（呼吸）第 5 帧（同上，脚的位置不变） |
| `combat_idle_6.png` | 800×800 | 战斗待机（呼吸）第 6 帧（同上，脚的位置不变） |
| `combat_idle_7.png` | 800×800 | 战斗待机（呼吸）第 7 帧（同上，脚的位置不变） |
| `combat_attack_1.png` | 1200×800 | 攻击第 1 帧（蓄力；1200×800 透明，脚和待机帧同一位置：画布中心下方 390）。攻击动画从待机第 1 帧开始、回到待机第 1 帧结束 |
| `combat_attack_2.png` | 1200×800 | 攻击第 2 帧（斩击；1200×800 透明，脚和待机帧同一位置：画布中心下方 390）。攻击动画从待机第 1 帧开始、回到待机第 1 帧结束 |
| `combat_attack_3.png` | 1200×800 | 攻击第 3 帧（斩击过渡；1200×800 透明，脚和待机帧同一位置：画布中心下方 390）。攻击动画从待机第 1 帧开始、回到待机第 1 帧结束 |
| `combat_attack_4.png` | 1200×800 | 攻击第 4 帧（随势；1200×800 透明，脚和待机帧同一位置：画布中心下方 390）。攻击动画从待机第 1 帧开始、回到待机第 1 帧结束 |
| `combat_attack_5.png` | 1200×800 | 攻击第 5 帧（收刀；1200×800 透明，脚和待机帧同一位置：画布中心下方 390）。攻击动画从待机第 1 帧开始、回到待机第 1 帧结束 |
| `combat_attack_6.png` | 1200×800 | 攻击第 6 帧（回到架势；1200×800 透明，脚和待机帧同一位置：画布中心下方 390）。攻击动画从待机第 1 帧开始、回到待机第 1 帧结束 |
| `combat_attack_7.png` | 1200×800 | 攻击第 7 帧（站稳；1200×800 透明，脚和待机帧同一位置：画布中心下方 390）。攻击动画从待机第 1 帧开始、回到待机第 1 帧结束 |
| `combat_cast_1.png` | 800×800 | 施法第 1 帧（举刀；800×800 透明，脚和待机帧同一位置）。施法动画：待机1→1→2→3→4→1→5→待机1，技能牌用（能力牌暂时没有动画） |
| `combat_cast_2.png` | 800×800 | 施法第 2 帧（刀立面前闭眼；800×800 透明，脚和待机帧同一位置）。施法动画：待机1→1→2→3→4→1→5→待机1，技能牌用（能力牌暂时没有动画） |
| `combat_cast_3.png` | 800×800 | 施法第 3 帧（睁眼红瞳；800×800 透明，脚和待机帧同一位置）。施法动画：待机1→1→2→3→4→1→5→待机1，技能牌用（能力牌暂时没有动画） |
| `combat_cast_4.png` | 800×800 | 施法第 4 帧（红瞳围巾飘起；800×800 透明，脚和待机帧同一位置）。施法动画：待机1→1→2→3→4→1→5→待机1，技能牌用（能力牌暂时没有动画） |
| `combat_cast_5.png` | 800×800 | 施法第 5 帧（回到架势；800×800 透明，脚和待机帧同一位置）。施法动画：待机1→1→2→3→4→1→5→待机1，技能牌用（能力牌暂时没有动画） |
| `combat_die_1.png` | 1200×800 | 死亡第 1 帧（中招；1200×800 透明，脚和待机帧同一位置：画布中心下方 390）。死亡动画从待机第 1 帧开始，停在最后一帧 |
| `combat_die_2.png` | 1200×800 | 死亡第 2 帧（下沉；1200×800 透明，脚和待机帧同一位置：画布中心下方 390）。死亡动画从待机第 1 帧开始，停在最后一帧 |
| `combat_die_3.png` | 1200×800 | 死亡第 3 帧（倒地；1200×800 透明，脚和待机帧同一位置：画布中心下方 390）。死亡动画从待机第 1 帧开始，停在最后一帧 |
| `combat_hurt_1.png` | 800×800 | 受击（后仰龇牙；800×800 透明，脚和待机帧同一位置）。只有这一张，场景里加了击退、抖动和红闪让它顺 |
| `rest_site.png` | 481×983 | 篝火人物（坐着休息，透明底；scenes/rest_site.tscn 显示为一半大小，带呼吸动画） |
| `merchant.png` | 574×1024 | 商店人物（站姿，透明底，脚在底边；scenes/merchant.tscn 显示为 0.33 倍，带呼吸动画） |
| `select_bg.png` | 1920×1080 | 角色选择界面的背景（人物画在背景里；由 scenes/char_select_bg.tscn 铺满全屏） |
| `char_select.png` | 132×196 | 角色选择按钮（已做好：战斗待机第 1 帧的头部特写，橙色底、立体边框） |
| `char_select_locked.png` | 132×195 | 角色选择按钮（未解锁；已做好：同构图的黑色剪影、灰底） |
| `top_panel_icon.png` | 88×88 | 左上角角色头像（已做好：头部，透明底） |
| `top_panel_icon_outline.png` | 88×88 | 左上角头像描边（白色剪影，已按头像生成） |
| `map_marker.png` | 49×64 | 地图上的位置标记 |
| `energy_big.png` | 74×74 | 卡牌左上角费用球（九角星，一角一尾；已由脚本画好，可直接用） |
| `energy_text.png` | 24×24 | 卡牌文字里的能量图标（同上，小图不画螺旋） |
| `multiplayer_hand_rock.png` | 422×1200 | 多人模式的手（石头） |
| `multiplayer_hand_paper.png` | 422×1200 | 多人模式的手（布） |
| `multiplayer_hand_scissors.png` | 422×1200 | 多人模式的手（剪刀） |
| `multiplayer_hand_point.png` | 422×1200 | 多人模式的手（指向） |

能量图标（`energy_big` 和 `energy_text`）两张都在时才会生效，否则用铁甲战士的能量图标。

## 暂时不能用 PNG 替换的

这些在游戏里是 Godot 场景（.tscn），还没做，现在仍借用铁甲战士的：

- 战斗中的角色立绘和动画
- 篝火休息时的角色动画、商店里的角色
- 战斗中的能量球计数器
- 卡牌拖动时的拖尾特效

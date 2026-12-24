<div align="center">

# 火影：无名人柱力

杀戮尖塔 2 角色 mod

<sub>**简体中文** · [English](README.en.md)</sub>

</div>

## 为什么做这个

官方新角色「愚者」的设计我实在看不下去，干脆自己做一个角色玩玩。

一个没有村子的忍者，体内封印着九只尾兽的查克拉。84 张卡牌、9 个遗物，三个新机制：

- **尾兽化**：积累查克拉长出尾巴，每条尾巴解锁一只尾兽的能力，满 10 条进入尾兽化。
- **幻术 / 瞳力**：用幻术抵消敌人的攻击，被完全抵消的敌人会攻击自己。
- **羁绊**：在火堆或精英奖励处让同小队的牌结成羁绊，打出一张，伙伴就会加入手牌。

数值基本是拿脚填的，欢迎开 issue 讨论。

## 安装

- **Steam 创意工坊**：订阅本 mod 和 [BaseLib](https://steamcommunity.com/sharedfiles/filedetails/?id=3737335127)。
- **自己编译**：见下面的「编译」。

## 卡图在哪里

游戏实际使用的图片都在 [`NarutoSaga/images/`](NarutoSaga/images/)：

| 内容 | 路径 | 尺寸 |
| --- | --- | --- |
| 卡图 | `card_portraits/<分类>/<卡牌英文名>.png`<br>分类：`basic` `rampage` `genjutsu` `bond` `general` `tokens` | 1000×760<br>先古牌 606×852 |
| 能力图标 | `powers/<名字>.png` 和 `powers/big/<名字>.png` | 64×64 和 256×256 |
| 遗物 | `relics/`、`relics/outline/`、`relics/big/` | 85×85、85×85、256×256 |
| 角色 | `character/` | 见清单 |

[`NarutoSaga/images/ART_LIST.md`](NarutoSaga/images/ART_LIST.md) 列出了每个文件对应哪张牌、什么尺寸。文件名是类名的 snake_case，比如 `GenjutsuReversal` → `genjutsu_reversal.png`。

卡图全是 AI 画的。看不下去的话，非常欢迎投稿自己的画，规则见下面的「贡献」。

## 编译

1. 把 [BaseLib](https://github.com/Alchyr/BaseLib-StS2/releases)（3.4.8 以上）装进 `Slay the Spire 2/mods`。
2. 安装 **Godot 4.5.1 .NET**（必须是 4.5.x），在 `Directory.Build.props`（不进 git）里写上路径：
   ```xml
   <Project><PropertyGroup>
       <GodotPath>D:/Godot/Godot_v4.5.1-stable_mono_win64_console.exe</GodotPath>
   </PropertyGroup></Project>
   ```
3. 关掉游戏，运行 `dotnet build`（.NET 9 SDK）。dll 和 pck 会自动放进 `mods/NarutoSaga`。

请对着 Steam **正式版**编译。测试版编出来的东西在正式版上可能跑不了。

## 目录

| 目录 | 内容 |
| --- | --- |
| `NarutoSagaCode/` | 全部 C# 代码：角色、卡牌、遗物、能力，以及查克拉、幻术、羁绊三个机制 |
| `NarutoSaga/localization/{zhs,eng}/` | 中英文文本 |
| `NarutoSaga/images/` | 全部图片 |
| [`docs/杀戮尖塔2 火影角色 Mod 设计案：无名人柱力.md`](docs/) | 设计案 |
| [`docs/火影Mod卡牌表_v13.xlsx`](docs/) | 卡牌数值表 |

## 贡献

- **换图**：同名、同尺寸覆盖原文件，一个 PR 只换一组相关的图，附上游戏内的截图。
- **数值或卡牌改动**：请先开 issue 讨论，再提 PR。
- **代码**：`dotnet build` 要 0 错误；新增文本要同时补中文和英文。

详细的 PR 规则之后会补上。

## 之后的计划

- 第三层三条支线：守护木叶、摧毁木叶、尾兽暴走
- 特殊 Boss
- 更多卡牌、遗物，以及平衡调整

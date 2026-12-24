<div align="center">

# Naruto Saga: The Nameless Jinchuriki

A Slay the Spire 2 character mod

<sub>[简体中文](README.md) · **English**</sub>

</div>

## Why this exists

I couldn't stand the design of the new official character, the Fool, so I made my own character to play.

A shinobi with no village, sealed with the chakra of all nine tailed beasts. 84 cards, 9 relics and three new mechanics:

- **Tailed Beast Mode**: build Chakra to grow tails. Each tail unlocks a tailed beast's power, and at 10 you enter Tailed Beast Mode.
- **Genjutsu / Dojutsu**: use Genjutsu to cancel enemy attacks. An enemy whose attack is fully cancelled hits itself.
- **Bonds**: at rest sites or after elites, bond cards from the same squad. Play one and its partner joins your hand.

The balance numbers are mostly guesswork, so feel free to open an issue.

## Install

- **Steam Workshop**: subscribe to this mod and [BaseLib](https://steamcommunity.com/sharedfiles/filedetails/?id=3737335127).
- **Build it yourself**: see "Build" below.

## Where the card art is

Every image the game uses is in [`NarutoSaga/images/`](NarutoSaga/images/):

| What | Path | Size |
| --- | --- | --- |
| Card art | `card_portraits/<group>/<card_name>.png`<br>groups: `basic` `rampage` `genjutsu` `bond` `general` `tokens` | 1000×760<br>Ancient cards 606×852 |
| Power icons | `powers/<name>.png` and `powers/big/<name>.png` | 64×64 and 256×256 |
| Relics | `relics/`, `relics/outline/`, `relics/big/` | 85×85, 85×85, 256×256 |
| Character | `character/` | see the list |

[`NarutoSaga/images/ART_LIST.md`](NarutoSaga/images/ART_LIST.md) lists which card each file belongs to and its size. File names are the class name in snake_case, e.g. `GenjutsuReversal` → `genjutsu_reversal.png`.

All card art is AI-generated. If it's not your thing, you're very welcome to contribute your own. See "Contributing" below.

## Build

1. Put [BaseLib](https://github.com/Alchyr/BaseLib-StS2/releases) (3.4.8 or newer) in `Slay the Spire 2/mods`.
2. Install **Godot 4.5.1 .NET** (it must be 4.5.x) and set its path in `Directory.Build.props` (not in git):
   ```xml
   <Project><PropertyGroup>
       <GodotPath>D:/Godot/Godot_v4.5.1-stable_mono_win64_console.exe</GodotPath>
   </PropertyGroup></Project>
   ```
3. Close the game and run `dotnet build` (.NET 9 SDK). The dll and pck are copied to `mods/NarutoSaga`.

Build against the Steam **release** branch. A build made against the beta may not run on the release version.

## Layout

| Folder | Contents |
| --- | --- |
| `NarutoSagaCode/` | All C# code: character, cards, relics, powers, and the Chakra, Genjutsu and Bond mechanics |
| `NarutoSaga/localization/{zhs,eng}/` | Chinese and English text |
| `NarutoSaga/images/` | All images |
| [`docs/杀戮尖塔2 火影角色 Mod 设计案：无名人柱力.md`](docs/) | Design document (Chinese) |
| [`docs/火影Mod卡牌表_v13.xlsx`](docs/) | Card numbers sheet (Chinese) |

## Contributing

- **Art**: replace the file with one of the same name and size, keep one related set of images per PR, and include an in-game screenshot.
- **Balance or card changes**: open an issue to discuss first, then send a PR.
- **Code**: `dotnet build` must have 0 errors, and new text needs both Chinese and English.

Detailed PR rules are coming later.

## Planned

- Three Act 3 storylines: Protect the Leaf, Destroy the Leaf, Tailed Beast Rampage
- Special bosses
- More cards and relics, plus balance changes

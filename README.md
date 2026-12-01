# Naruto Saga: The Nameless Jinchuriki (StS2 mod)

A Slay the Spire 2 character mod built on [BaseLib](https://github.com/Alchyr/BaseLib-StS2).
The design lives in `杀戮尖塔2 火影角色 Mod 设计案：无名人柱力.md`. This first version adds the character,
all 82 cards of card sheet v13 (`火影Mod卡牌表_v13.xlsx`) plus 3 tokens, 9 relics and the
three mechanics. Bosses, elites and acts are the base game's;
the act 3 routes, UI and audio come later.

## Build and install

1. Install BaseLib (3.4.8 or newer) into `Slay the Spire 2/mods` from its
   [releases page](https://github.com/Alchyr/BaseLib-StS2/releases) (the `.dll`, `.pck` and `.json`).
2. Install **Godot 4.5.1 .NET** (must be 4.5.x: the game runs 4.5.1 and refuses packs from newer engines) and
   set its path in a `Directory.Build.props` (git-ignored):
   ```xml
   <Project><PropertyGroup>
       <GodotPath>D:/Godot/Godot_v4.5.1-stable_mono_win64/Godot_v4.5.1-stable_mono_win64_console.exe</GodotPath>
   </PropertyGroup></Project>
   ```
   The Steam install is found automatically; to point at another one, set `Sts2Path` there too.
3. Run `dotnet build` (.NET 9 SDK) with the game closed (it locks the dll). The build copies `NarutoSaga.dll`,
   `.pdb` and `.json` to `mods/NarutoSaga`, then Godot exports `NarutoSaga.pck` (text, images and `.tscn`
   scenes) there. `export_presets.cfg` keeps `*.cs` and `tools/` out of the pack. Without `GodotPath` the build
   falls back to BSchneppe.StS2.PckPacker, which cannot pack `.tscn` and skips the whole pck.

The `Alchyr.Sts2.ModAnalyzers` package fails the build when a model is missing localization keys.

## Layout

| Folder | Contents |
| --- | --- |
| `NarutoSagaCode/Character` | Character (placeholder Ironclad visuals), card / relic / potion pools |
| `NarutoSagaCode/Chakra` | Tailed Beast Chakra: per-combat state, commands, tail passives (`TailedBeastHooks`) |
| `NarutoSagaCode/Genjutsu` | Genjutsu / Dojutsu powers, `GenjutsuCmd`, debuff cancelling |
| `NarutoSagaCode/Bonds` | Squads and factions, bond rules, formation (rest site, elite reward), combat triggers |
| `NarutoSagaCode/Cards` | `NarutoCard` base class plus `Basic`, `Rampage`, `Genjutsu`, `Bond`, `General`, `Tokens` |
| `NarutoSagaCode/RasenganRub` | `RasenganCmd`: the 搓 (Rub) keyword that makes and grows the Rasengan token |
| `NarutoSagaCode/Powers`, `Relics` | Card powers and the 9 relics |
| `NarutoSagaCode/Patches` | Harmony patches (relic collection grouping) |
| `NarutoSaga/localization/{eng,zhs}` | All text |
| `NarutoSaga/images` | Art (labeled placeholders for now). `ART_LIST.md` lists every file, its size and what it is for |
| `tools/make_art_placeholders.py` | Makes placeholders for new cards / powers / relics; never overwrites existing images |

**Art**: replace a PNG in `NarutoSaga/images` with one of the same name and size, then `dotnet build`
(Godot imports the PNGs during the export). `Core/Art.cs` maps each class to its file
(class name in snake_case) and falls back to the old placeholder when a file is missing.

Extension points: powers and relics can implement `IChakraListener`, `IFirstChakraGainListener`,
`IGenjutsuListener`, `IBondListener`, `IBondCardBroughtListener` or `IBondFormedListener`.

## How the mechanics are implemented

- **Chakra / tails**: `ChakraState` is per player, per combat. `ChakraPower` only displays the number.
  Tails lost by spending chakra keep their passives until next turn (`PeakTails`). The 2nd, 5th and 6th
  tails apply real Dojutsu/Strength/Dexterity, which is taken back when the tails are lost. The 4th tail
  搓 (rubs) the Rasengan once per combat. At 10 the player enters
  Jinchuriki Mode, which ends at the end of next turn.
- **Genjutsu**: `GenjutsuPower` (on the enemy) estimates the attack's total damage in `BeforeAttack`.
  If Genjutsu covers it, the hit count becomes 0 and the enemy takes the damage itself. Otherwise each hit
  is capped until the Genjutsu is used up.
- **Bonds**: bond id, kind and squad are `[SavedProperty]` values on the deck card, so they persist in
  saves. In combat a card's bond is read from its `DeckVersion`, so copies made in combat never carry one.
  Removing or transforming a member breaks the whole bond the next time it is checked.
  Only the cards in `BondRules.BondableCards` (the ✓ column of the card sheet) can bond.
- **Rasengan / 搓**: the Rasengan token (`Cards/Tokens/Rasengan.cs`) works like the base game's Sovereign
  Blade: its damage, hit count and all-enemy flag live on the card instance. `RasenganCmd.Rub` adds one to
  hand, or a hit to the one already in hand. Cards that modify it rub first, then modify the result.

## Choices made where the design was open

- A bond triggers at most once per turn (it gives no chakra; only a Jinchuriki partner pulled into hand gives 1): when A triggers, A and its partner(s) all count as
  triggered, so playing B afterwards does not trigger again. For a pair, the partner is pulled into hand, or, if it is already in
  hand, it just counts as triggered; with a full hand nothing happens. Every pair-type bond (same-squad,
  mentor, partner) makes the partner cost 1 less this turn (once per card per turn). For a trio, at least
  one other member must be auto-played.
- Mentor / partner bonds work with any card of the two characters, not only the "typical" combo.
- Orochimaru cards (Sound + Sannin) bonded together use the squad matching the current faction lock.
  With no lock they prefer Sannin (neutral).
- The elite-reward bond replaces the card reward and cannot be cancelled once chosen. The rest site and
  Ichiraku Ramen flows can be cancelled.
- Jinchuriki Mode (and the Nine Tails first-attack bonus) multiplies attack damage by 1.5 only, so Reaper
  Death Seal's percentage damage is not multiplied. When the mode ends, chakra and tails drop to 0 at once and
  the Dojutsu/Strength/Dexterity granted by the tails is taken back immediately (not at the next turn).
- Genjutsu decays by 3 at the end of each enemy turn. A negated move's debuffs are blocked until the next
  turn starts; status cards that move adds are not blocked.
- Mind Body Disturbance's "cannot play other Attacks this turn" is a debuff on you (`MindDisturbedPower`,
  心乱) that blocks your Attack cards until your turn ends.
- 拉伸 (Stretch, from Multi-Size Technique) is a new power: the next time one of your cards gives you
  Block, it gives that much more; then it is used up.
- Tailed Beast Resonance picks from the nine tailed beast cards (not the Ancient Tailed Beast Bomb).
- Tailed Beast Bomb refunds the chakra of the first "spend chakra" card each turn (once per copy).
- Isobu Shell gains its retain bonus at the end of each of your turns it stays in hand, using the tail
  count at that moment.
- The Rasengan token can be upgraded (e.g. by upgrade effects in combat): 10 -> 15 damage.
- Jashin Ritual's reflect lasts until the start of your next turn and returns the full damage of each
  enemy attack you take (blocked damage included).
- Every card and relic of the character shows in the card library and relic collection without being
  found first. In the relic collection they are all grouped in one "Jinchuriki Relics" section after the
  Event section (`Patches/RelicCollectionPatch.cs`).

## Not in this version

- UI and audio: tails behind the character, chain icon on bonded cards (for now a hover tip shows squad
  and partners), the first-time faction warning popup, intent numbers that include Genjutsu, final art (every image is a labeled
  placeholder), and the character visuals that still need Godot scenes (rest site, merchant,
  energy counter), which still borrow the Ironclad's. The combat sprite (`scenes/combat.tscn`) has
  only an idle loop so far.
- Act 3 routes and the new enemies, elites and bosses.
- Multiplayer has not been considered beyond not crashing; the design targets single player.

## Testing status

Everything compiles, and the analyzer confirms every model has text, but nothing has been tested in the
game yet. Test these first: the elite reward "Bond" button (it opens a deck picker from the card reward
screen), Ichiraku Ramen opening the picker when you enter a shop, Genjutsu against multi-hit enemy
attacks, and trio auto-play from the draw pile.
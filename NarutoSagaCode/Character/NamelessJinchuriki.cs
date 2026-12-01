using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using NarutoSaga.NarutoSagaCode.Cards.Basic;
using NarutoSaga.NarutoSagaCode.Core;
using NarutoSaga.NarutoSagaCode.Relics;

namespace NarutoSaga.NarutoSagaCode.Character;

/// <summary>
/// 无名人柱力：没有村子的忍者，体内封印着九只尾兽的查克拉碎片。
/// Visuals, sounds and select screen are placeholders borrowed from the Ironclad until the UI pass.
/// </summary>
public class NamelessJinchuriki : PlaceholderCharacterModel
{
    public const string CharacterId = "NamelessJinchuriki";

    public static readonly Color Color = new("f28c28");

    public override Color NameColor => Color;
    public override Color MapDrawingColor => Color;
    public override CharacterGender Gender => CharacterGender.Feminine;

    public override int StartingHp => 75;
    public override int StartingGold => 99;
    public override int MaxEnergy => 3;

    /// <summary>Damage lands when the slash frame of scenes/combat.tscn's "attack" shows (0.2 s in).</summary>
    public override float AttackAnimDelay => 0.2f;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<Strike>(),
        ModelDb.Card<Strike>(),
        ModelDb.Card<Strike>(),
        ModelDb.Card<Strike>(),
        ModelDb.Card<Defend>(),
        ModelDb.Card<Defend>(),
        ModelDb.Card<Defend>(),
        ModelDb.Card<Defend>(),
        ModelDb.Card<ChakraRefine>(),
        ModelDb.Card<TailedBeastResonance>(),
    ];

    public override IReadOnlyList<RelicModel> StartingRelics => [ModelDb.Relic<SealingFormula>()];

    // Art from NarutoSaga/images/character/ (see ART_LIST.md); the Ironclad's when a file is missing.
    /// <summary>NarutoSaga/scenes/rest_site.tscn: sitting pose (images/character/rest_site.png) with a slow breath.</summary>
    public override string CustomRestSiteAnimPath =>
        Art.IfExists($"{MainFile.ResPath}/scenes/rest_site.tscn") ?? base.CustomRestSiteAnimPath;
    /// <summary>NarutoSaga/scenes/merchant.tscn: standing pose (images/character/merchant.png) with a slow breath.</summary>
    public override string CustomMerchantAnimPath =>
        Art.IfExists($"{MainFile.ResPath}/scenes/merchant.tscn") ?? base.CustomMerchantAnimPath;

    /// <summary>NarutoSaga/scenes/combat.tscn: the combat sprite, breathing idle loop of combat_idle{,_2.._7}.png.</summary>
    public override string CustomVisualPath =>
        Art.IfExists($"{MainFile.ResPath}/scenes/combat.tscn") ?? base.CustomVisualPath;

    /// <summary>NarutoSaga/scenes/char_select_bg.tscn: a full-screen TextureRect showing images/character/select_bg.png.</summary>
    public override string CustomCharacterSelectBg =>
        Art.IfExists($"{MainFile.ResPath}/scenes/char_select_bg.tscn") ?? base.CustomCharacterSelectBg;
    public override string? CustomCharacterSelectIconPath =>
        Art.IfExists(Art.Character("char_select")) ?? base.CustomCharacterSelectIconPath;
    public override string? CustomCharacterSelectLockedIconPath =>
        Art.IfExists(Art.Character("char_select_locked")) ?? base.CustomCharacterSelectLockedIconPath;
    public override string? CustomMapMarkerPath => Art.IfExists(Art.Character("map_marker")) ?? base.CustomMapMarkerPath;
    /// <summary>NarutoSaga/scenes/character_icon.tscn: the top-left in-run icon, showing images/character/top_panel_icon.png.</summary>
    public override string CustomIconPath =>
        Art.IfExists($"{MainFile.ResPath}/scenes/character_icon.tscn") ?? base.CustomIconPath;
    public override string? CustomIconTexturePath =>
        Art.IfExists(Art.Character("top_panel_icon")) ?? base.CustomIconTexturePath;
    public override string? CustomIconOutlineTexturePath =>
        Art.IfExists(Art.Character("top_panel_icon_outline")) ?? base.CustomIconOutlineTexturePath;
    public override string CustomArmPointingTexturePath =>
        Art.IfExists(Art.Character("multiplayer_hand_point")) ?? base.CustomArmPointingTexturePath;
    public override string CustomArmRockTexturePath =>
        Art.IfExists(Art.Character("multiplayer_hand_rock")) ?? base.CustomArmRockTexturePath;
    public override string CustomArmPaperTexturePath =>
        Art.IfExists(Art.Character("multiplayer_hand_paper")) ?? base.CustomArmPaperTexturePath;
    public override string CustomArmScissorsTexturePath =>
        Art.IfExists(Art.Character("multiplayer_hand_scissors")) ?? base.CustomArmScissorsTexturePath;

    public override CardPoolModel CardPool => ModelDb.CardPool<NarutoCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<NarutoRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<NarutoPotionPool>();
}

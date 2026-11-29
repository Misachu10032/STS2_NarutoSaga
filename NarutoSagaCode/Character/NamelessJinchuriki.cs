using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using NarutoSaga.NarutoSagaCode.Cards.Basic;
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
    public override CharacterGender Gender => CharacterGender.Masculine;

    public override int StartingHp => 75;
    public override int StartingGold => 99;
    public override int MaxEnergy => 3;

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

    public override CardPoolModel CardPool => ModelDb.CardPool<NarutoCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<NarutoRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<NarutoPotionPool>();
}

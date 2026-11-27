using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Powers;

namespace NarutoSaga.NarutoSagaCode.Cards.Rampage;
/// <summary>咬我吧（香燐·鹰小队）：回复 6（9）生命，获得 1 查克拉。消耗。尾兽化：不消耗。</summary>
public class BiteMe() : NarutoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Karin;
    public override IReadOnlyList<Squad> Squads => [Squad.Taka];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(6m), new DynamicVar("Chakra", 1m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await HealSelf(DynamicVars.Heal.BaseValue);
        await GainChakra(ctx, DynamicVars["Chakra"].IntValue);
    }

    protected override CardLocation GetResultLocationForCardPlay()
    {
        var location = base.GetResultLocationForCardPlay();
        if (location.pileType == PileType.Exhaust && InJinchurikiMode)
            return new CardLocation(Owner, PileType.Discard, CardPilePosition.Bottom);
        return location;
    }

    protected override void OnUpgrade() => DynamicVars.Heal.UpgradeValueBy(3m);
}
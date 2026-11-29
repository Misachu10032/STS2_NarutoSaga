using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace NarutoSaga.NarutoSagaCode.Cards.Rampage;

/// <summary>矶抚·龟甲（三尾）：获得 11（14）格挡。保留。这张牌每在手里保留一回合，格挡 +2。3 尾：改为每保留一回合格挡 +4。</summary>
public class IsobuShell() : NarutoCard(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    private decimal _retainBonus;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(11m, ValueProp.Move), new DynamicVar("RetainBonus", 2m), new DynamicVar("ThreeTailsBonus", 4m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play) => await CommonActions.CardBlock(this, play);

    /// <summary>The hand is discarded before this hook, so a card still in hand here was retained.</summary>
    public override Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !IsMutable || Pile?.Type != PileType.Hand) return Task.CompletedTask;
        if (!participants.Contains(Owner.Creature)) return Task.CompletedTask;

        var bonus = HasTails(3) ? DynamicVars["ThreeTailsBonus"].BaseValue : DynamicVars["RetainBonus"].BaseValue;
        _retainBonus += bonus;
        DynamicVars.Block.BaseValue += bonus;
        return Task.CompletedTask;
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3m);

    protected override void AfterDowngraded()
    {
        base.AfterDowngraded();
        DynamicVars.Block.BaseValue += _retainBonus;
    }
}

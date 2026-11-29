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
/// <summary>八刀流（奇拉比·云隐）：造成 4（5）点伤害 X 次，X 等于你的尾数除以 2（至少 2）。8 尾：费用 -2，每段伤害 +2。</summary>
public class EightSwordsStyle() : NarutoCard(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.KillerBee;
    public override IReadOnlyList<Squad> Squads => [Squad.Cloud];

    protected override int CombatCostReduction => HasTails(8) ? 2 : 0;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(4m, ValueProp.Move), new DynamicVar("EightTailsBonus", 2m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var hits = Math.Max(2, Tails / 2);
        var damage = DynamicVars.Damage.BaseValue + (HasTails(8) ? DynamicVars["EightTailsBonus"].BaseValue : 0m);
        await CommonActions.CardAttack(this, play, play.Target, damage, ValueProp.Move, hits).Execute(ctx);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(1m);
}

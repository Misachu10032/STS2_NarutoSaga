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
/// <summary>潜影蛇手（大蛇丸·音隐/三忍）：失去 2 生命，造成 9（12）点伤害。3 尾：再造成 4 点伤害。</summary>
public class HiddenShadowSnakeHands() : NarutoCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Orochimaru;
    public override IReadOnlyList<Squad> Squads => [Squad.Sound, Squad.Sannin];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new HpLossVar(2m), new DamageVar(9m, ValueProp.Move), new DamageVar("BonusDamage", 4m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var threeTails = HasTails(3);
        await LoseHp(ctx, DynamicVars.HpLoss.BaseValue, play);
        await CommonActions.CardAttack(this, play).Execute(ctx);
        if (threeTails && play.Target is { IsAlive: true } target)
        {
            await CommonActions.CardAttack(this, play, target, DynamicVars["BonusDamage"].BaseValue, ValueProp.Move).Execute(ctx);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}
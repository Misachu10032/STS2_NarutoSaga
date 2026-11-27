using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Bonds;

namespace NarutoSaga.NarutoSagaCode.Cards.Basic;

/// <summary>尾兽爪击：造成 10（13）点伤害。3 尾：施加 2（3）易伤。</summary>
public class TailedBeastClaw() : NarutoCard(2, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Protagonist;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(10m, ValueProp.Move),
        new PowerVar<VulnerablePower>(2m),
    ];

    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<VulnerablePower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var threeTails = HasTails(3);
        await CommonActions.CardAttack(this, play).Execute(ctx);
        if (threeTails && play.Target is { IsAlive: true } target)
        {
            await CommonActions.Apply<VulnerablePower>(ctx, target, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        DynamicVars.Vulnerable.UpgradeValueBy(1m);
    }
}
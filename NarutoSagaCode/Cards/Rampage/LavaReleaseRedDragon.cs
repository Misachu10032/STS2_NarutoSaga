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
/// <summary>熔遁·赤龙（四尾）：消耗 2 查克拉：造成 22（28）点伤害。4 尾：施加 2 易伤。</summary>
public class LavaReleaseRedDragon() : NarutoCard(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override int ChakraCost => 2;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("ChakraCost", 2m), new DamageVar(22m, ValueProp.Move), new PowerVar<VulnerablePower>(2m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<VulnerablePower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var fourTails = HasTails(4);
        if (!await SpendChakraCost(ctx)) return;
        await CommonActions.CardAttack(this, play).Execute(ctx);
        if (fourTails && play.Target is { IsAlive: true } target)
            await CommonActions.Apply<VulnerablePower>(ctx, target, this);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(6m);
}
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Chakra;

namespace NarutoSaga.NarutoSagaCode.Cards.Rampage;
/// <summary>
/// 尾兽玉（九尾，稀有，攻击）：需要至少 5 点查克拉才能打出。消耗所有查克拉，对所有敌人造成 30（36）点伤害；
/// 超过 5 点的部分，每点查克拉伤害 +8（+10）。
/// </summary>
public class TailedBeastBomb() : NarutoCard(3, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
{
    protected override int ChakraCost => DynamicVars["ChakraCost"].IntValue;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("ChakraCost", 5m), new DamageVar(30m, ValueProp.Move), new DynamicVar("PerChakra", 8m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (!ChakraCmd.CanSpend(Owner, ChakraCost)) return;
        var spent = await ChakraCmd.SpendAll(ctx, Owner);
        var damage = DynamicVars.Damage.BaseValue + (spent - ChakraCost) * DynamicVars["PerChakra"].BaseValue;
        await CommonActions.CardAttack(this, play, play.Target, damage, ValueProp.Move).Execute(ctx);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(6m);
        DynamicVars["PerChakra"].UpgradeValueBy(2m);
    }
}

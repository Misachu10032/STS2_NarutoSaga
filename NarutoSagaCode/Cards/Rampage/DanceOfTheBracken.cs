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
/// <summary>早蕨之舞（君麻吕·音隐）：失去 3 生命并消耗 1 查克拉，对所有敌人造成 4（7）点伤害 2 次。5 尾：改为 3 次。</summary>
public class DanceOfTheBracken() : NarutoCard(2, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
{
    public override Shinobi Shinobi => Shinobi.Kimimaro;
    public override IReadOnlyList<Squad> Squads => [Squad.Sound];

    protected override int ChakraCost => 1;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("ChakraCost", 1m), new HpLossVar(3m), new DamageVar(4m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var hits = HasTails(5) ? 3 : 2;
        if (!await SpendChakraCost(ctx)) return;
        await LoseHp(ctx, DynamicVars.HpLoss.BaseValue, play);
        await CommonActions.CardAttack(this, play, hits).Execute(ctx);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}

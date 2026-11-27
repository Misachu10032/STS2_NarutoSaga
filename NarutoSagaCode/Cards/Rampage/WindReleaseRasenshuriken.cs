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
/// <summary>风遁·螺旋手里剑（鸣人·第七班）：消耗 3 查克拉：对所有敌人造成 26（32）点伤害。5 尾：费用 -1。7 尾：不消耗查克拉。</summary>
public class WindReleaseRasenshuriken() : NarutoCard(3, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
{
    public override Shinobi Shinobi => Shinobi.Naruto;
    public override IReadOnlyList<Squad> Squads => [Squad.Team7];

    protected override int ChakraCost => HasTails(7) ? 0 : 3;
    protected override int CombatCostReduction => HasTails(5) ? 1 : 0;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("ChakraCost", 3m), new DamageVar(26m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (!await SpendChakraCost(ctx)) return;
        await CommonActions.CardAttack(this, play).Execute(ctx);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(6m);
}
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
/// <summary>艺术就是爆炸（迪达拉·晓）：失去 10 生命并消耗 2 查克拉，对所有敌人造成 15（20）点伤害 3 次。6 尾：费用 -1。消耗。</summary>
public class ArtIsAnExplosion() : NarutoCard(3, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
{
    public override Shinobi Shinobi => Shinobi.Deidara;
    public override IReadOnlyList<Squad> Squads => [Squad.Akatsuki];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override int ChakraCost => 2;
    protected override int CombatCostReduction => HasTails(6) ? 1 : 0;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("ChakraCost", 2m), new HpLossVar(10m), new DamageVar(15m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (!await SpendChakraCost(ctx)) return;
        await LoseHp(ctx, DynamicVars.HpLoss.BaseValue, play);
        await CommonActions.CardAttack(this, play, 3).Execute(ctx);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(5m);
}

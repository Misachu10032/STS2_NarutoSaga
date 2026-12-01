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
/// <summary>艺术就是爆炸（迪达拉·晓）：X 费：失去 10 生命并消耗 2 查克拉，对所有敌人造成 X×15（X×20）点伤害（一次）。消耗。</summary>
public class ArtIsAnExplosion() : NarutoCard(0, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
{
    public override Shinobi Shinobi => Shinobi.Deidara;
    public override IReadOnlyList<Squad> Squads => [Squad.Akatsuki];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override int ChakraCost => 2;
    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("ChakraCost", 2m), new HpLossVar(10m), new DamageVar(15m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var x = XValue(play);
        if (!await SpendChakraCost(ctx)) return;
        await LoseHp(ctx, DynamicVars.HpLoss.BaseValue, play);
        if (x > 0) await CommonActions.CardAttack(this, play, play.Target, DynamicVars.Damage.BaseValue * x, ValueProp.Move).Execute(ctx);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(5m);
}

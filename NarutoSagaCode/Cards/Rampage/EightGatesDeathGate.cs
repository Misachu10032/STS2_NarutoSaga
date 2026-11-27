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
/// <summary>八门遁甲·死门（凯·凯班）：失去 10 生命，造成 X×15（X×20）点伤害。尾兽化：X 视为 +1。消耗。</summary>
public class EightGatesDeathGate() : NarutoCard(0, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Guy;
    public override IReadOnlyList<Squad> Squads => [Squad.TeamGuy];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new HpLossVar(10m), new DamageVar(15m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var x = XValue(play) + (InJinchurikiMode ? 1 : 0);
        await LoseHp(ctx, DynamicVars.HpLoss.BaseValue, play);
        if (x <= 0 || play.Target is not { IsAlive: true } target) return;
        await CommonActions.CardAttack(this, play, target, DynamicVars.Damage.BaseValue * x, ValueProp.Move).Execute(ctx);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(5m);
}
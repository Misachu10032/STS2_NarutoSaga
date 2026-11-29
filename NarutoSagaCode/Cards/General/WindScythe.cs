using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Genjutsu;
using NarutoSaga.NarutoSagaCode.Powers;

namespace NarutoSaga.NarutoSagaCode.Cards.General;
/// <summary>风遁·镰鼬之术（手鞠·砂隐三姐弟）：消耗 1 查克拉，对所有敌人造成 5（7）点伤害，施加 1（2）易伤。</summary>
public class WindScythe() : NarutoCard(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
{
    public override Shinobi Shinobi => Shinobi.Temari;
    public override IReadOnlyList<Squad> Squads => [Squad.SandSiblings];

    protected override int ChakraCost => 1;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("ChakraCost", 1m), new DamageVar(5m, ValueProp.Move), new PowerVar<VulnerablePower>(1m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<VulnerablePower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (!await SpendChakraCost(ctx)) return;
        await CommonActions.CardAttack(this, play).Execute(ctx);
        await CommonActions.Apply<VulnerablePower>(ctx, Enemies, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars.Vulnerable.UpgradeValueBy(1m);
    }
}

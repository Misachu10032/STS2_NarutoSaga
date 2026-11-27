using BaseLib.Extensions;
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
/// <summary>百豪之印（纲手·三忍）：回合结束时回复 3 生命，每场战斗最多 3（5）次。尾兽化结束时，额外回复 6 生命。</summary>
public class HundredHealingsSeal() : NarutoCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Tsunade;
    public override IReadOnlyList<Squad> Squads => [Squad.Sannin];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<HundredHealingsPower>(3m), new HealVar(HundredHealingsPower.HealPerTurn), new HealVar("ModeEndHeal", HundredHealingsPower.HealOnModeEnd)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CommonActions.ApplySelf<HundredHealingsPower>(ctx, this);
    }

    protected override void OnUpgrade() => DynamicVars.Power<HundredHealingsPower>().UpgradeValueBy(2m);
}
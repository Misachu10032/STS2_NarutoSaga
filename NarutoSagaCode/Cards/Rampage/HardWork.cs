using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Cards.Tokens;
using NarutoSaga.NarutoSagaCode.Powers;
using NarutoSaga.NarutoSagaCode.RasenganRub;

namespace NarutoSaga.NarutoSagaCode.Cards.Rampage;

/// <summary>刻苦努力（鸣人·第七班）：每回合开始时，搓 1 次螺旋丸。（升级：固有）</summary>
public class HardWork() : NarutoCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Naruto;
    public override IReadOnlyList<Squad> Squads => [Squad.Team7];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<HardWorkPower>(1m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => RasenganCmd.HoverTips;

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play) => await CommonActions.ApplySelf<HardWorkPower>(ctx, this);

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
}

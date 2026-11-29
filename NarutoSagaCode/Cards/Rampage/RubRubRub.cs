using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Cards.Tokens;
using NarutoSaga.NarutoSagaCode.RasenganRub;

namespace NarutoSaga.NarutoSagaCode.Cards.Rampage;

/// <summary>搓搓搓（自来也·三忍）：搓螺旋丸 X（X+1）次。</summary>
public class RubRubRub() : NarutoCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Jiraiya;
    public override IReadOnlyList<Squad> Squads => [Squad.Sannin];
    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("ExtraTimes", 0m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => RasenganCmd.HoverTips;

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await RasenganCmd.Rub(ctx, Owner, XValue(play) + DynamicVars["ExtraTimes"].IntValue);
    }

    protected override void OnUpgrade() => DynamicVars["ExtraTimes"].UpgradeValueBy(1m);
}

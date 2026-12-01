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
/// <summary>八门遁甲·开门（小李·凯班）：失去 3 生命，获得 1（2）查克拉，本回合获得 3 力量。</summary>
public class FirstGateOpening() : NarutoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Lee;
    public override IReadOnlyList<Squad> Squads => [Squad.TeamGuy];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new HpLossVar(3m), new DynamicVar("Chakra", 1m), new PowerVar<FirstGateOpeningPower>(3m)];

    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await LoseHp(ctx, DynamicVars.HpLoss.BaseValue, play);
        await GainChakra(ctx, DynamicVars["Chakra"].IntValue);
        await CommonActions.ApplySelf<FirstGateOpeningPower>(ctx, this);
    }

    protected override void OnUpgrade() => DynamicVars["Chakra"].UpgradeValueBy(1m);
}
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
/// <summary>八门遁甲·开门（小李·凯班）：失去 3 生命，获得 2（3）查克拉。6 尾：额外获得 1 能量，抽 1 张牌。</summary>
public class FirstGateOpening() : NarutoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Lee;
    public override IReadOnlyList<Squad> Squads => [Squad.TeamGuy];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new HpLossVar(3m), new DynamicVar("Chakra", 2m), new EnergyVar(1), new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var sixTails = HasTails(6);
        await LoseHp(ctx, DynamicVars.HpLoss.BaseValue, play);
        await GainChakra(ctx, DynamicVars["Chakra"].IntValue);
        if (sixTails)
        {
            await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
            await CommonActions.Draw(this, ctx);
        }
    }

    protected override void OnUpgrade() => DynamicVars["Chakra"].UpgradeValueBy(1m);
}
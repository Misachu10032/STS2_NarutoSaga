using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Bonds;
using MegaCrit.Sts2.Core.Commands;

namespace NarutoSaga.NarutoSagaCode.Cards.Basic;

/// <summary>查克拉提炼：获得 1（2）查克拉，抽 1 张牌。尾兽化：改为获得 2 能量，抽 2 张牌。</summary>
public class ChakraRefine() : NarutoCard(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Protagonist;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Chakra", 1m), new CardsVar(1), new EnergyVar(2), new DynamicVar("ModeCards", 2m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (InJinchurikiMode)
        {
            await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
            await CardPileCmd.Draw(ctx, DynamicVars["ModeCards"].BaseValue, Owner);
            return;
        }
        await GainChakra(ctx, DynamicVars["Chakra"].IntValue);
        await CommonActions.Draw(this, ctx);
    }

    protected override void OnUpgrade() => DynamicVars["Chakra"].UpgradeValueBy(1m);
}

using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using NarutoSaga.NarutoSagaCode.Bonds;

namespace NarutoSaga.NarutoSagaCode.Cards.Basic;

/// <summary>查克拉涌现（先古，查克拉提炼的加强版）：获得 3（4）查克拉，抽 1 张牌。尾兽化：改为获得 3 能量，抽 3 张牌。</summary>
public class ChakraSurge() : NarutoCard(1, CardType.Skill, CardRarity.Ancient, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Protagonist;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Chakra", 3m), new CardsVar(1), new EnergyVar(3), new DynamicVar("ModeCards", 3m)];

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

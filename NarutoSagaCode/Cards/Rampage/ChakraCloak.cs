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
/// <summary>查克拉外衣（九尾）：获得 1（2）查克拉，抽 1 张牌。尾兽化：改为获得 1 能量，抽 1 张牌。</summary>
public class ChakraCloak() : NarutoCard(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Chakra", 1m), new CardsVar(1), new EnergyVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (InJinchurikiMode)
            await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
        else
            await GainChakra(ctx, DynamicVars["Chakra"].IntValue);
        await CommonActions.Draw(this, ctx);
    }

    protected override void OnUpgrade() => DynamicVars["Chakra"].UpgradeValueBy(1m);
}
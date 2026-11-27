using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using NarutoSaga.NarutoSagaCode.Bonds;

namespace NarutoSaga.NarutoSagaCode.Relics;

/// <summary>初代项链：每回合第一次触发羁绊时，抽 1 张牌。</summary>
public sealed class FirstHokageNecklace : NarutoRelic, IBondListener
{
    public override RelicRarity Rarity => RelicRarity.Rare;
    protected override string PlaceholderIcon => "juzu_bracelet";

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    public async Task AfterBondTriggered(PlayerChoiceContext ctx, Player player, BondTrigger trigger)
    {
        if (player != Owner || BondCombatState.Of(player).TriggersThisTurn != 1) return;
        Flash();
        await CardPileCmd.Draw(ctx, DynamicVars.Cards.BaseValue, Owner);
    }
}
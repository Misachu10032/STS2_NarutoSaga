using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using NarutoSaga.NarutoSagaCode.Cards;

namespace NarutoSaga.NarutoSagaCode.Bonds;

/// <summary>Details of a bond that just triggered in combat.</summary>
public sealed record BondTrigger(BondKind Kind, Faction Faction, CardModel PlayedCard, IReadOnlyList<CardModel> BroughtCards);

/// <summary>Notified whenever a bond triggers (powers on the player and relics).</summary>
public interface IBondListener
{
    Task AfterBondTriggered(PlayerChoiceContext ctx, Player player, BondTrigger trigger);
}

/// <summary>Notified when a card is brought to hand by a pair-type bond, before the bond listeners run.</summary>
public interface IBondCardBroughtListener
{
    void OnCardBroughtByBond(Player player, CardModel card, BondKind kind);
}

/// <summary>Notified after a bond was formed out of combat (rest site, elite reward, shop).</summary>
public interface IBondFormedListener
{
    Task AfterBondFormed(Player player, IReadOnlyList<NarutoCard> members, BondFormSource source);
}

public enum BondFormSource
{
    RestSite,
    EliteReward,
    Shop,
}
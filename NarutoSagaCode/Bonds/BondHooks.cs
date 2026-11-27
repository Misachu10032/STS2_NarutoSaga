using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using NarutoSaga.NarutoSagaCode.Cards;
using NarutoSaga.NarutoSagaCode.Chakra;
using NarutoSaga.NarutoSagaCode.Core;

namespace NarutoSaga.NarutoSagaCode.Bonds;

/// <summary>
/// Bond triggers in combat. When the player plays a bonded card from hand:
///  - pair-type bonds: if the partner is not in hand, it moves from the draw/discard pile to hand
///    (not with a full hand). Mentor/partner bonds make it cost 1 less this turn, even when it was
///    already in hand (that alone is not a trigger); the jinchuriki partner also gives 1 chakra.
///  - trios: the other two cards are auto-played for free from wherever they are, at the same target.
/// Each trigger gives 1 chakra. Each bond triggers once per turn; auto-played cards never trigger bonds.
/// Exhausted cards do not take part.
/// </summary>
public sealed class BondHooks() : CustomSingletonModel(HookType.Combat)
{
    private static readonly PileType[] ReachablePiles = [PileType.Hand, PileType.Draw, PileType.Discard];

    public override Task BeforeHandDraw(Player player, PlayerChoiceContext ctx, ICombatState combatState)
    {
        BondCombatState.Of(player).StartTurn();
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext ctx, CardPlay cardPlay)
    {
        if (cardPlay.IsAutoPlay || !cardPlay.IsFirstInSeries) return;
        if (cardPlay.Card is not NarutoCard { BondHolder: { BondId: not 0 } holder } played) return;

        var player = cardPlay.Player;
        var group = BondRules.GetGroup(player, holder.BondId);
        if (group.Count == 0) return;

        var state = BondCombatState.Of(player);
        state.FirstBondCardPlayedThisTurn ??= played;
        if (state.TriggeredThisTurn.Contains(holder.BondId)) return;

        var combatCards = player.PlayerCombatState?.AllCards.ToList() ?? [];
        var partners = group.Where(m => m != holder)
            .Select(m => combatCards.FirstOrDefault(c => c.DeckVersion == m && c != played && InReachablePile(c)))
            .OfType<CardModel>()
            .ToList();
        if (partners.Count == 0) return;

        List<CardModel> brought;
        if (BondRules.IsPairLike(holder.Bond))
        {
            brought = await BringToHand(ctx, player, holder.Bond, partners);
        }
        else
        {
            brought = await AutoPlayTrio(ctx, cardPlay, partners);
        }
        if (brought.Count == 0) return;

        state.TriggeredThisTurn.Add(holder.BondId);
        state.TriggersThisTurn++;
        await ChakraCmd.Gain(ctx, player, 1);

        var trigger = new BondTrigger(holder.Bond, holder.BondFaction, played, brought);
        foreach (var listener in NarutoListeners.Of<IBondListener>(player))
        {
            await listener.AfterBondTriggered(ctx, player, trigger);
        }
    }

    private static bool InReachablePile(CardModel card) => card.Pile is { } pile && ReachablePiles.Contains(pile.Type);

    private static async Task<List<CardModel>> BringToHand(PlayerChoiceContext ctx, Player player, BondKind kind, List<CardModel> partners)
    {
        var partner = partners[0];
        var hand = player.PlayerCombatState!.Hand;
        if (partner.Pile?.Type == PileType.Hand)
        {
            // Partner already in hand: the bond does not trigger, but the mentor/partner discount still applies.
            ReduceCost(player, kind, partner);
            return [];
        }
        if (hand.Cards.Count >= CardPile.MaxCardsInHand) return [];

        await CardPileCmd.Add(partner, PileType.Hand);
        ReduceCost(player, kind, partner);
        if (kind == BondKind.JinchurikiPartner)
        {
            await ChakraCmd.Gain(ctx, player, 1);
        }

        BondCombatState.Of(player).BroughtThisTurn.Add(partner);
        foreach (var listener in NarutoListeners.Of<IBondCardBroughtListener>(player))
        {
            listener.OnCardBroughtByBond(player, partner, kind);
        }
        return [partner];
    }

    /// <summary>Mentor/partner bonds: the partner costs 1 less this turn (at most once per card per turn).</summary>
    private static void ReduceCost(Player player, BondKind kind, CardModel partner)
    {
        if (kind is not (BondKind.Mentor or BondKind.Partner or BondKind.JinchurikiPartner)) return;
        if (!BondCombatState.Of(player).CostReducedThisTurn.Add(partner)) return;
        partner.EnergyCost.AddThisTurn(-1, reduceOnly: true);
    }

    private static async Task<List<CardModel>> AutoPlayTrio(PlayerChoiceContext ctx, CardPlay cardPlay, List<CardModel> partners)
    {
        var player = cardPlay.Player;
        var state = BondCombatState.Of(player);
        var played = new List<CardModel>();
        foreach (var partner in partners)
        {
            if (CombatManager.Instance.IsOverOrEnding || player.Creature.IsDead) break;
            if (!InReachablePile(partner)) continue;

            var target = cardPlay.Target is { IsAlive: true } t ? t : null;
            state.BroughtThisTurn.Add(partner);
            await CardCmd.AutoPlay(ctx, partner, target);
            played.Add(partner);
        }
        return played;
    }
}
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace NarutoSaga.NarutoSagaCode.Chakra;

/// <summary>
/// Global combat listener for the Tailed Beast Chakra system:
///  1 tail  (Shukaku)  - start of turn: gain 3 Block
///  2 tails (Matatabi) - +1 Dojutsu (ChakraCmd.SyncTailStats)
///  3 tails (Isobu)    - start of turn: gain 1 energy (first time reaching 3: heal 3, see ChakraCmd)
///  4 tails (Son Goku) - first time reaching 4: add a Tailed Beast Rasengan (1 cost, 10 damage, Retain) to hand
///  5 tails (Kokuo)    - +1 Strength, +1 per extra tail (ChakraCmd.SyncTailStats)
///  6 tails (Saiken)   - +2 Dexterity (ChakraCmd.SyncTailStats)
///  7 tails (Chomei)   - draw 1 extra card at the start of turn
///  8 tails (Gyuki)    - start of turn: gain 1 energy (first time reaching 8: heal 8)
///  9 tails (Kurama)   - your first Attack each turn deals double damage
/// 10 tails            - Jinchuriki Mode: double damage, ends at the end of next turn
/// </summary>
public sealed class TailedBeastHooks() : CustomSingletonModel(HookType.Combat)
{
    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext ctx, ICombatState combatState)
    {
        var state = ChakraState.Of(player);
        state.StartTurn();
        await ChakraCmd.SyncTailStats(ctx, player);

        var tails = state.EffectiveTails;
        if (tails >= 1)
        {
            await CreatureCmd.GainBlock(player.Creature, 3m, ValueProp.Unpowered, null);
        }

        var energy = (tails >= 3 ? 1 : 0) + (tails >= 8 ? 1 : 0);
        if (energy > 0)
        {
            await PlayerCmd.GainEnergy(energy, player);
        }
    }

    public override decimal ModifyHandDraw(Player player, decimal count)
    {
        return ChakraState.Of(player).EffectiveTails >= 7 ? count + 1 : count;
    }

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext ctx, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player) return;

        foreach (var creature in participants.ToList())
        {
            if (creature.Player is not { } player || creature.IsDead) continue;
            var state = ChakraState.Of(player);

            if (state.InJinchurikiMode && (player.PlayerCombatState?.TurnNumber ?? 0) >= state.JinchurikiModeEndsOnTurn)
            {
                await ChakraCmd.EndJinchurikiMode(ctx, player);
            }
        }
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Type == CardType.Attack)
        {
            ChakraState.Of(cardPlay.Player).FirstAttackThisTurn ??= cardPlay.Card;
        }
        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext ctx, CardPlay cardPlay)
    {
        var state = ChakraState.Of(cardPlay.Player);
        if (cardPlay.IsFirstInSeries) state.CardsPlayedThisTurn++;
        if (cardPlay.Card == state.FirstAttackThisTurn && cardPlay.IsLastInSeries)
        {
            state.FirstAttackFinished = true;
        }
        return Task.CompletedTask;
    }

    /// <summary>
    /// Nine Tails: your first Attack each turn deals double damage (also shown on the card before it is played).
    /// Jinchuriki Mode: attack damage you deal to enemies is doubled (percent-based damage is not).
    /// The two do not stack: in Jinchuriki Mode every attack is x2, the first one included.
    /// </summary>
    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer?.Player is not { } player || target == null || target.Side == dealer.Side) return 1m;
        if (!props.IsPoweredAttack()) return 1m;

        var state = ChakraState.Of(player);
        if (state.InJinchurikiMode) return 2m; // Jinchuriki Mode replaces the Nine Tails bonus (no x4).

        var multiplier = 1m;
        if (state.EffectiveTails >= 9 && !state.FirstAttackFinished
            && cardSource is { Type: CardType.Attack, IsMutable: true } && cardSource.Owner == player
            && (state.FirstAttackThisTurn == null || state.FirstAttackThisTurn == cardSource))
        {
            multiplier *= 2m;
        }
        return multiplier;
    }
}
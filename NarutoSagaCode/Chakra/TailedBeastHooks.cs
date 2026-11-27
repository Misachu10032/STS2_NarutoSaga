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
///  2 tails (Matatabi) - first Attack each turn deals 3 extra damage
///  3 tails (Isobu)    - start of turn: gain 1 energy (first time reaching 3: heal 3, see ChakraCmd)
///  4 tails (Son Goku) - +1 Strength, +1 per extra tail (ChakraCmd.SyncTailStats)
///  5 tails (Kokuo)    - +2 Dexterity (ChakraCmd.SyncTailStats)
///  6 tails (Saiken)   - start of turn: gain 1 energy (first time reaching 6: heal 6)
///  7 tails (Chomei)   - draw 1 extra card at the start of turn
///  8 tails (Gyuki)    - end of turn: gain 8 Block
///  9 tails (Kurama)   - Jinchuriki Mode: double damage, ends at the end of next turn
/// Also: the first time each turn the player loses HP, gain 1 chakra.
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

        var energy = (tails >= 3 ? 1 : 0) + (tails >= 6 ? 1 : 0);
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

            if (state.EffectiveTails >= 8)
            {
                await CreatureCmd.GainBlock(creature, 8m, ValueProp.Unpowered, null);
            }

            if (state.InJinchurikiMode && (player.PlayerCombatState?.TurnNumber ?? 0) >= state.JinchurikiModeEndsOnTurn)
            {
                await ChakraCmd.EndJinchurikiMode(ctx, player);
            }
        }
    }

    public override async Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if (delta >= 0 || creature.Player is not { } player || creature.IsDead) return;
        if (!CombatManager.Instance.IsInProgress) return;

        var state = ChakraState.Of(player);
        if (state.LostHpThisTurn) return;
        state.LostHpThisTurn = true;
        await ChakraCmd.Gain(new ThrowingPlayerChoiceContext(), player, 1);
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Type == CardType.Attack)
        {
            var state = ChakraState.Of(cardPlay.Player);
            state.FirstAttackThisTurn ??= cardPlay.Card;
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

    /// <summary>Two Tails: the first Attack each turn deals 3 extra damage.</summary>
    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer?.Player is not { } player || cardSource is not { Type: CardType.Attack, IsMutable: true }) return 0m;
        if (!props.IsPoweredAttack() || cardSource.Owner != player) return 0m;

        var state = ChakraState.Of(player);
        if (state.EffectiveTails < 2 || state.FirstAttackFinished) return 0m;
        return state.FirstAttackThisTurn == null || state.FirstAttackThisTurn == cardSource ? 3m : 0m;
    }

    /// <summary>Jinchuriki Mode: attack damage you deal to enemies is doubled (percent-based damage is not).</summary>
    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer?.Player is not { } player || target == null || target.Side == dealer.Side) return 1m;
        if (!props.IsPoweredAttack()) return 1m;
        return ChakraState.Of(player).InJinchurikiMode ? 2m : 1m;
    }
}
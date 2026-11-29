using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Cards.Tokens;
using NarutoSaga.NarutoSagaCode.Core;
using NarutoSaga.NarutoSagaCode.Genjutsu;
using NarutoSaga.NarutoSagaCode.Powers;

namespace NarutoSaga.NarutoSagaCode.Chakra;

/// <summary>Commands for gaining/spending Tailed Beast Chakra and entering/leaving Jinchuriki Mode.</summary>
public static class ChakraCmd
{
    public static int Chakra(Player player) => ChakraState.Of(player).Chakra;

    /// <summary>Tails counted for "N tails:" conditions and passives. Jinchuriki Mode counts as 10 tails.</summary>
    public static int Tails(Player player) => ChakraState.Of(player).EffectiveTails;

    public static bool HasTails(Player player, int tails) => Tails(player) >= tails;

    public static bool InJinchurikiMode(Player player) => ChakraState.Of(player).InJinchurikiMode;

    public static bool CanSpend(Player player, int amount) => Chakra(player) >= amount;

    public static async Task Gain(PlayerChoiceContext ctx, Player player, int amount)
    {
        if (amount <= 0 || CombatManager.Instance.IsOverOrEnding || player.Creature.IsDead) return;

        var state = ChakraState.Of(player);
        if (state.InJinchurikiMode) return; // Already at 10; chakra resets when the mode ends.

        state.Chakra = Math.Min(ChakraState.MaxChakra, state.Chakra + amount);
        state.PeakTails = Math.Max(state.PeakTails, state.Chakra);
        await AfterTailsChanged(ctx, player);

        if (!state.GainedChakraThisTurn)
        {
            state.GainedChakraThisTurn = true;
            foreach (var listener in NarutoListeners.Of<IFirstChakraGainListener>(player))
            {
                await listener.AfterFirstChakraGainedThisTurn(ctx, player);
            }
        }

        if (state.Chakra >= ChakraState.MaxChakra)
        {
            await EnterJinchurikiMode(ctx, player);
        }
    }

    /// <summary>Spend chakra. Returns false (and spends nothing) when the player has too little.</summary>
    public static async Task<bool> Spend(PlayerChoiceContext ctx, Player player, int amount)
    {
        if (amount <= 0) return true;
        var state = ChakraState.Of(player);
        if (state.Chakra < amount) return false;

        state.Chakra -= amount;
        await SyncDisplay(ctx, player);

        foreach (var listener in NarutoListeners.Of<IChakraListener>(player))
        {
            await listener.AfterChakraSpent(ctx, player, amount);
        }
        return true;
    }

    /// <summary>Spend all chakra; returns the amount spent.</summary>
    public static async Task<int> SpendAll(PlayerChoiceContext ctx, Player player)
    {
        var amount = Chakra(player);
        await Spend(ctx, player, amount);
        return amount;
    }

    /// <summary>Refresh the chakra display power, tail stat bonuses and first-time tail rewards.</summary>
    public static async Task AfterTailsChanged(PlayerChoiceContext ctx, Player player)
    {
        await SyncDisplay(ctx, player);
        await SyncTailStats(ctx, player);

        var state = ChakraState.Of(player);
        var creature = player.Creature;
        if (state.EffectiveTails >= 3 && !state.ReachedThreeTails)
        {
            state.ReachedThreeTails = true; // Three Tails: heal 3 the first time
            await CreatureCmd.Heal(creature, 3m);
        }
        if (state.EffectiveTails >= 4 && !state.ReachedFourTails && creature.CombatState is { } combatState)
        {
            state.ReachedFourTails = true; // Four Tails: add a Tailed Beast Rasengan to hand the first time
            var rasengan = combatState.CreateCard<TailedBeastRasengan>(player);
            await CardPileCmd.AddGeneratedCardToCombat(rasengan, PileType.Hand, player);
        }
        if (state.EffectiveTails >= 8 && !state.ReachedEightTails)
        {
            state.ReachedEightTails = true; // Eight Tails: heal 8 the first time
            await CreatureCmd.Heal(creature, 8m);
        }
    }

    /// <summary>Two Tails: +1 Dojutsu. Five Tails: +1 Strength, +1 more per extra tail. Six Tails: +2 Dexterity. Only while active.</summary>
    public static async Task SyncTailStats(PlayerChoiceContext ctx, Player player)
    {
        var state = ChakraState.Of(player);
        var creature = player.Creature;
        var tails = state.EffectiveTails;

        var wantDojutsu = tails >= 2 ? 1 : 0;
        var dojutsuDelta = wantDojutsu - state.DojutsuGranted;
        if (dojutsuDelta != 0)
        {
            state.DojutsuGranted = wantDojutsu;
            await PowerCmd.Apply<DojutsuPower>(ctx, creature, dojutsuDelta, creature, null, silent: true);
        }

        var wantStrength = tails >= 5 ? tails - 4 : 0;
        var strengthDelta = wantStrength - state.StrengthGranted;
        if (strengthDelta != 0)
        {
            state.StrengthGranted = wantStrength;
            await PowerCmd.Apply<StrengthPower>(ctx, creature, strengthDelta, creature, null, silent: true);
        }

        var wantDexterity = tails >= 6 ? 2 : 0;
        var dexterityDelta = wantDexterity - state.DexterityGranted;
        if (dexterityDelta != 0)
        {
            state.DexterityGranted = wantDexterity;
            await PowerCmd.Apply<DexterityPower>(ctx, creature, dexterityDelta, creature, null, silent: true);
        }
    }

    /// <summary>Keeps the ChakraPower counter on the player in sync with the chakra value.</summary>
    public static async Task SyncDisplay(PlayerChoiceContext ctx, Player player)
    {
        var state = ChakraState.Of(player);
        var creature = player.Creature;
        var power = creature.GetPower<ChakraPower>();
        if (state.Chakra > 0)
        {
            if (power == null)
                await PowerCmd.Apply<ChakraPower>(ctx, creature, state.Chakra, creature, null, silent: true);
            else if (power.Amount != state.Chakra)
                power.SetAmount(state.Chakra);
        }
        else if (power != null)
        {
            await PowerCmd.Remove(power);
        }
    }

    /// <summary>
    /// Jinchuriki Mode: draw 2, gain 2 energy, deal double damage and have every 1-9 tail passive.
    /// Lasts until the end of next turn.
    /// </summary>
    public static async Task EnterJinchurikiMode(PlayerChoiceContext ctx, Player player)
    {
        var state = ChakraState.Of(player);
        if (state.InJinchurikiMode) return;

        var creature = player.Creature;
        state.InJinchurikiMode = true;
        state.Chakra = ChakraState.MaxChakra;
        state.PeakTails = ChakraState.MaxChakra;
        state.JinchurikiModeEndsOnTurn = (player.PlayerCombatState?.TurnNumber ?? 0) + 1;
        state.EnteredJinchurikiModeThisCombat = true;

        await PowerCmd.Apply<JinchurikiModePower>(ctx, creature, 1m, creature, null);
        await AfterTailsChanged(ctx, player);
        await CardPileCmd.Draw(ctx, 2m, player);
        await PlayerCmd.GainEnergy(2m, player);

        foreach (var listener in NarutoListeners.Of<IChakraListener>(player))
        {
            await listener.AfterJinchurikiModeEntered(ctx, player);
        }
    }

    /// <summary>When Jinchuriki Mode ends: lose 15 HP and chakra drops to 0 (listeners may change this).</summary>
    public static async Task EndJinchurikiMode(PlayerChoiceContext ctx, Player player)
    {
        var state = ChakraState.Of(player);
        if (!state.InJinchurikiMode) return;

        var info = new JinchurikiModeEndInfo();
        foreach (var listener in NarutoListeners.Of<IChakraListener>(player))
        {
            listener.ModifyJinchurikiModeEnd(player, info);
        }

        var creature = player.Creature;
        state.InJinchurikiMode = false;
        state.Chakra = Math.Clamp(info.ChakraAfter, 0, ChakraState.MaxChakra - 1);
        // PeakTails stays at 9 for the rest of this turn; it resets at the start of next turn.

        var power = creature.GetPower<JinchurikiModePower>();
        if (power != null) await PowerCmd.Remove(power);
        await SyncDisplay(ctx, player);

        if (info.HpLoss > 0)
        {
            await LoseHp(ctx, player, info.HpLoss);
        }

        foreach (var listener in NarutoListeners.Of<IChakraListener>(player))
        {
            await listener.AfterJinchurikiModeEnded(ctx, player);
        }
    }

    /// <summary>Lose HP (unblockable, unpowered), like the base game Bloodletting.</summary>
    public static async Task LoseHp(PlayerChoiceContext ctx, Player player, decimal amount)
    {
        if (amount <= 0) return;
        await CreatureCmd.Damage(ctx, player.Creature, amount,
            ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, null, null);
    }
}
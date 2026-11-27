using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace NarutoSaga.NarutoSagaCode.Core;

/// <summary>
/// Custom hook interfaces for the mod's mechanics. Powers on the player creature and the player relics that
/// implement these are notified by the mechanic code (see NarutoListeners.Of).
/// </summary>
public interface IChakraListener
{
    /// <summary>Called after the player spends chakra (from a card cost, Tailed Beast Bomb, etc.).</summary>
    Task AfterChakraSpent(PlayerChoiceContext ctx, Player player, int amount) => Task.CompletedTask;

    /// <summary>Called right after the player enters Jinchuriki Mode (9 chakra).</summary>
    Task AfterJinchurikiModeEntered(PlayerChoiceContext ctx, Player player) => Task.CompletedTask;

    /// <summary>Called when Jinchuriki Mode is about to end; the info can be modified.</summary>
    void ModifyJinchurikiModeEnd(Player player, JinchurikiModeEndInfo info) { }

    /// <summary>Called after Jinchuriki Mode has ended and its costs were paid.</summary>
    Task AfterJinchurikiModeEnded(PlayerChoiceContext ctx, Player player) => Task.CompletedTask;
}

/// <summary>Notified the first time each turn the player spends chakra.</summary>
public interface IFirstChakraSpendListener
{
    Task AfterFirstChakraSpentThisTurn(PlayerChoiceContext ctx, Player player);
}

/// <summary>What happens when Jinchuriki Mode ends. Listeners such as Full Tailed Beast Mode can change the values.</summary>
public sealed class JinchurikiModeEndInfo
{
    public int HpLoss { get; set; } = 12;
    public int ChakraAfter { get; set; }
}

public static class NarutoListeners
{
    /// <summary>All powers on the player creature and all player relics implementing T.</summary>
    public static IEnumerable<T> Of<T>(Player player) where T : class
    {
        foreach (var power in player.Creature.Powers.ToList())
            if (power is T t) yield return t;
        foreach (var relic in player.Relics.ToList())
            if (relic is T t) yield return t;
    }
}

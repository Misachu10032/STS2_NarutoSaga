using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace NarutoSaga.NarutoSagaCode.Bonds;

/// <summary>Per-player, per-combat bond bookkeeping. Resets automatically for each new combat.</summary>
public sealed class BondCombatState
{
    private static readonly ConditionalWeakTable<Player, BondCombatState> Table = new();

    private ICombatState? _combat;

    public static BondCombatState Of(Player player)
    {
        var state = Table.GetValue(player, _ => new BondCombatState());
        var combat = player.Creature.CombatState;
        if (!ReferenceEquals(state._combat, combat))
        {
            state._combat = combat;
            state.StartTurn();
        }
        return state;
    }

    /// <summary>Cards whose bond already triggered this turn (each card's bond triggers at most once per turn).</summary>
    public HashSet<CardModel> TriggeredThisTurn { get; } = [];

    /// <summary>How many times any bond triggered this turn.</summary>
    public int TriggersThisTurn { get; set; }

    /// <summary>The first bonded card the player played from hand this turn (Reverse Summoning).</summary>
    public CardModel? FirstBondCardPlayedThisTurn { get; set; }

    /// <summary>Cards brought to hand or auto-played by bonds this turn (Power of Bonds).</summary>
    public HashSet<CardModel> BroughtThisTurn { get; } = [];

    /// <summary>Partner cards that already got the pair bond cost discount this turn.</summary>
    public HashSet<CardModel> CostReducedThisTurn { get; } = [];

    public void StartTurn()
    {
        CostReducedThisTurn.Clear();
        TriggeredThisTurn.Clear();
        TriggersThisTurn = 0;
        FirstBondCardPlayedThisTurn = null;
        BroughtThisTurn.Clear();
    }
}
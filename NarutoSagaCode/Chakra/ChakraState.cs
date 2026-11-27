using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace NarutoSaga.NarutoSagaCode.Chakra;

/// <summary>
/// Per-player, per-combat Tailed Beast Chakra state. Chakra ranges 0-9; the number of tails equals the chakra.
/// Tails lost by spending chakra keep their effects until the end of the turn (PeakTails).
/// The state resets automatically when a new combat starts.
/// </summary>
public sealed class ChakraState
{
    public const int MaxChakra = 9;
    public const int JinchurikiModeTails = 9;

    private static readonly ConditionalWeakTable<Player, ChakraState> Table = new();

    private ICombatState? _combat;

    public static ChakraState Of(Player player)
    {
        var state = Table.GetValue(player, _ => new ChakraState());
        var combat = player.Creature.CombatState;
        if (!ReferenceEquals(state._combat, combat))
        {
            state.ResetForCombat(combat);
        }
        return state;
    }

    /// <summary>Current chakra (0-9).</summary>
    public int Chakra { get; set; }

    /// <summary>Highest tail count reached this turn; tails lost this turn keep working until next turn.</summary>
    public int PeakTails { get; set; }

    public bool InJinchurikiMode { get; set; }

    /// <summary>Player turn number at whose end Jinchuriki Mode ends.</summary>
    public int JinchurikiModeEndsOnTurn { get; set; }

    public bool EnteredJinchurikiModeThisCombat { get; set; }
    public bool ReachedThreeTails { get; set; }
    public bool ReachedSixTails { get; set; }

    /// <summary>Strength/Dexterity currently granted by the 4th/5th tails (so it can be taken back).</summary>
    public int StrengthGranted { get; set; }
    public int DexterityGranted { get; set; }

    // Per-turn flags.
    public bool LostHpThisTurn { get; set; }
    public bool GainedChakraThisTurn { get; set; }
    public CardModel? FirstAttackThisTurn { get; set; }
    public bool FirstAttackFinished { get; set; }
    public int CardsPlayedThisTurn { get; set; }

    /// <summary>Tails whose passives are active: 9 in Jinchuriki Mode, otherwise max(current, peak this turn).</summary>
    public int EffectiveTails => InJinchurikiMode ? JinchurikiModeTails : Math.Max(Chakra, PeakTails);

    public void StartTurn()
    {
        PeakTails = Chakra;
        LostHpThisTurn = false;
        GainedChakraThisTurn = false;
        FirstAttackThisTurn = null;
        FirstAttackFinished = false;
        CardsPlayedThisTurn = 0;
    }

    private void ResetForCombat(ICombatState? combat)
    {
        _combat = combat;
        Chakra = 0;
        PeakTails = 0;
        InJinchurikiMode = false;
        JinchurikiModeEndsOnTurn = 0;
        EnteredJinchurikiModeThisCombat = false;
        ReachedThreeTails = false;
        ReachedSixTails = false;
        StrengthGranted = 0;
        DexterityGranted = 0;
        StartTurn();
    }
}

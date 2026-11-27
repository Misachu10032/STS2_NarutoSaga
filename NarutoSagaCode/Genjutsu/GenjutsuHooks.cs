using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace NarutoSaga.NarutoSagaCode.Genjutsu;

/// <summary>
/// Global combat listener for Genjutsu: a move whose attack was fully negated cannot apply debuffs to players
/// for the rest of that move (until the enemy turn ends).
/// </summary>
public sealed class GenjutsuHooks() : CustomSingletonModel(HookType.Combat)
{
    public override bool TryModifyPowerAmountReceived(PowerModel canonicalPower, Creature target, decimal amount, Creature? applier, out decimal modifiedAmount)
    {
        if (applier != null && target.IsPlayer && GenjutsuCmd.IsMoveCancelled(applier)
            && canonicalPower.GetTypeForAmount(amount) == PowerType.Debuff)
        {
            modifiedAmount = 0m;
            return true;
        }
        modifiedAmount = amount;
        return false;
    }

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        GenjutsuCmd.ClearCancelledMoves();
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(MegaCrit.Sts2.Core.Rooms.CombatRoom room)
    {
        GenjutsuCmd.ClearCancelledMoves();
        return Task.CompletedTask;
    }
}
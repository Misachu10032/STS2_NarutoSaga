using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Models.Powers;
using NarutoSaga.NarutoSagaCode.Chakra;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>
/// 咒印：每当你失去生命，获得 1 查克拉，每回合最多 Amount 次。
/// 尾兽化：每次失去生命改为获得 1 力量。
/// </summary>
public sealed class CursedSealPower : NarutoPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override string PlaceholderIcon => "rupture_power";

    private int _triggersThisTurn;

    public override Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player.Creature == Owner) _triggersThisTurn = 0;
        return Task.CompletedTask;
    }

    public override async Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if (creature != Owner || delta >= 0 || Owner.IsDead || Owner.Player is not { } player) return;
        if (!CombatManager.Instance.IsInProgress) return;

        var ctx = new ThrowingPlayerChoiceContext();
        if (ChakraCmd.InJinchurikiMode(player))
        {
            Flash();
            await PowerCmd.Apply<StrengthPower>(ctx, Owner, 1m, Owner, null);
            return;
        }
        if (_triggersThisTurn >= Amount) return;
        _triggersThisTurn++;
        Flash();
        await ChakraCmd.Gain(ctx, player, 1);
    }
}
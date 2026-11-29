using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using NarutoSaga.NarutoSagaCode.RasenganRub;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>刻苦努力：回合开始时，搓 Amount 次螺旋丸。</summary>
public sealed class HardWorkPower : NarutoPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override string PlaceholderIcon => "ritual_power";

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner || Owner.IsDead) return;
        Flash();
        await RasenganCmd.Rub(choiceContext, player, Amount);
    }
}

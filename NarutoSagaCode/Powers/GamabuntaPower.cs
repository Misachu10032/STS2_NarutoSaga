using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>通灵·蛤蟆文太：接下来 Amount 个回合开始时各获得 1 能量。</summary>
public sealed class GamabuntaPower : NarutoPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override string PlaceholderIcon => "energy_next_turn_power";

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player.Creature != Owner) return;
        Flash();
        await PlayerCmd.GainEnergy(1m, player);
        await PowerCmd.Decrement(this);
    }
}
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using NarutoSaga.NarutoSagaCode.Core;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>
/// 百豪之印：回合结束时回复 3 生命，本场战斗还剩 Amount 次。尾兽化结束时，额外回复 6 生命。
/// </summary>
public sealed class HundredHealingsPower : NarutoPower, IChakraListener
{
    public const int HealPerTurn = 3;
    public const int HealOnModeEnd = 6;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override string PlaceholderIcon => "regen_power";

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !participants.Contains(Owner) || Owner.IsDead) return;
        if (Owner.CurrentHp >= Owner.MaxHp) return;
        Flash();
        await CreatureCmd.Heal(Owner, HealPerTurn);
        await PowerCmd.Decrement(this);
    }

    public async Task AfterJinchurikiModeEnded(PlayerChoiceContext ctx, Player player)
    {
        if (player.Creature != Owner || Owner.IsDead) return;
        Flash();
        await CreatureCmd.Heal(Owner, HealOnModeEnd);
    }
}
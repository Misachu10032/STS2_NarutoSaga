using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using NarutoSaga.NarutoSagaCode.Chakra;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>地怨虞：本场战斗第一次受到致命伤害时，改为回复到 15 生命。5 尾：改为回复到 25 生命。</summary>
public sealed class EarthGrudgePower : NarutoPower
{
    public const int HealTo = 15;
    public const int HealToFiveTails = 25;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    protected override string PlaceholderIcon => "regen_power";

    private bool _used;

    public override bool ShouldDieLate(Creature creature)
    {
        return creature != Owner || _used;
    }

    public override async Task AfterPreventingDeath(Creature creature)
    {
        if (creature != Owner || _used) return;
        _used = true;
        Flash();
        var target = Owner.Player is { } player && ChakraCmd.HasTails(player, 5) ? HealToFiveTails : HealTo;
        var amount = Math.Max(1, target - creature.CurrentHp);
        await CreatureCmd.Heal(creature, amount);
        await PowerCmd.Remove(this);
    }
}
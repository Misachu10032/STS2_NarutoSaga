using NarutoSaga.NarutoSagaCode.Core;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>
/// 拉伸 (Stretch): the block analogue of Vigor. The next time one of your cards gives you Block,
/// it gives Amount more, then Stretch is used up.
/// </summary>
public sealed class StretchPower : NarutoPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override string PlaceholderIcon => "plating_power";

    /// <summary>The base game has the same Stretch power, with only a beta icon; use it for both sizes.</summary>
    public override string CustomPackedIconPath => Art.IfExists(Art.PowerIcon(GetType())) ?? Placeholders.BetaPowerIcon("stretch_power");
    public override string CustomBigIconPath => Art.IfExists(Art.BigPowerIcon(GetType())) ?? Placeholders.BetaPowerIcon("stretch_power");

    private bool IsOwnCardBlock(Creature target, ValueProp props, CardModel? cardSource) =>
        target == Owner && cardSource != null && cardSource.Owner.Creature == Owner && props.IsPoweredCardOrMonsterMoveBlock();

    public override decimal ModifyBlockAdditive(Creature target, decimal block, ValueProp props, CardModel? cardSource, CardPlay? cardPlay) =>
        IsOwnCardBlock(target, props, cardSource) ? Amount : 0m;

    public override async Task AfterBlockGained(Creature creature, decimal amount, ValueProp props, CardModel? cardSource)
    {
        if (!IsOwnCardBlock(creature, props, cardSource)) return;
        await PowerCmd.Remove(this);
    }
}

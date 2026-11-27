using MegaCrit.Sts2.Core.Entities.Powers;
using NarutoSaga.NarutoSagaCode.Powers;

namespace NarutoSaga.NarutoSagaCode.Genjutsu;

/// <summary>无限月读：幻术完全抵消攻击后不再清零，只在每回合结束时 -3。</summary>
public sealed class InfiniteTsukuyomiPower : NarutoPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    protected override string PlaceholderIcon => "nightmare_power";
}
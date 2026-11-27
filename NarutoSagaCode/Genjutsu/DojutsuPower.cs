using MegaCrit.Sts2.Core.Entities.Powers;
using NarutoSaga.NarutoSagaCode.Powers;

namespace NarutoSaga.NarutoSagaCode.Genjutsu;

/// <summary>
/// 瞳力 (Dojutsu): like Strength for Genjutsu. Each point adds 1 to every Genjutsu you apply
/// (all-enemy Genjutsu adds 1 to each enemy). Lasts the whole combat.
/// </summary>
public sealed class DojutsuPower : NarutoPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override string PlaceholderIcon => "clarity_power";
}
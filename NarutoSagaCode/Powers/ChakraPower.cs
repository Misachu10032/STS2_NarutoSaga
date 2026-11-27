using MegaCrit.Sts2.Core.Entities.Powers;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>
/// Display-only counter for Tailed Beast Chakra (0-9). The real value lives in ChakraState and is
/// kept in sync by ChakraCmd; the tail passives are implemented in TailedBeastHooks.
/// </summary>
public sealed class ChakraPower : NarutoPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override string PlaceholderIcon => "focus_power";
}
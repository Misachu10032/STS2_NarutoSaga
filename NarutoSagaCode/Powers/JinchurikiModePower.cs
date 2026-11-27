using MegaCrit.Sts2.Core.Entities.Powers;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>
/// Display marker for Jinchuriki Mode. Its effects (double damage, all tail passives) are applied by
/// TailedBeastHooks based on ChakraState; ending is handled by ChakraCmd.EndJinchurikiMode.
/// </summary>
public sealed class JinchurikiModePower : NarutoPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    protected override string PlaceholderIcon => "demon_form_power";
}
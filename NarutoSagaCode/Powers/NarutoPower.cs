using BaseLib.Abstracts;
using NarutoSaga.NarutoSagaCode.Core;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>
/// Base class for the mod's powers. Until custom icons exist, each power borrows a base-game icon
/// named by <see cref="PlaceholderIcon"/> (the lowercase entry of a vanilla power, e.g. "strength_power").
/// </summary>
public abstract class NarutoPower : CustomPowerModel
{
    protected virtual string PlaceholderIcon => "focus_power";

    public override string CustomPackedIconPath => Placeholders.PowerIcon(PlaceholderIcon);
    public override string CustomBigIconPath => Placeholders.BigPowerIcon(PlaceholderIcon);
}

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

    /// <summary>NarutoSaga/images/powers/&lt;power&gt;.png (64x64); the vanilla <see cref="PlaceholderIcon"/> if missing.</summary>
    public override string CustomPackedIconPath =>
        Art.IfExists(Art.PowerIcon(GetType())) ?? Placeholders.PowerIcon(PlaceholderIcon);

    /// <summary>NarutoSaga/images/powers/big/&lt;power&gt;.png (256x256).</summary>
    public override string CustomBigIconPath =>
        Art.IfExists(Art.BigPowerIcon(GetType())) ?? Placeholders.BigPowerIcon(PlaceholderIcon);
}

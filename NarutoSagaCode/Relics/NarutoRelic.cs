using BaseLib.Abstracts;
using BaseLib.Utils;
using NarutoSaga.NarutoSagaCode.Character;
using NarutoSaga.NarutoSagaCode.Core;

namespace NarutoSaga.NarutoSagaCode.Relics;

/// <summary>
/// Base class for the mod's relics. Until custom icons exist, each relic borrows the icon of a base-game relic
/// named by <see cref="PlaceholderIcon"/> (the lowercase entry of a vanilla relic, e.g. "burning_blood").
/// </summary>
[Pool(typeof(NarutoRelicPool))]
public abstract class NarutoRelic : CustomRelicModel
{
    protected virtual string PlaceholderIcon => "burning_blood";

    protected override string IconBaseName => PlaceholderIcon;

    /// <summary>NarutoSaga/images/relics/&lt;relic&gt;.png (85x85); the vanilla <see cref="PlaceholderIcon"/> if missing.</summary>
    public override string PackedIconPath => Art.IfExists(Art.RelicIcon(GetType())) ?? base.PackedIconPath;

    /// <summary>NarutoSaga/images/relics/outline/&lt;relic&gt;.png (85x85).</summary>
    protected override string PackedIconOutlinePath =>
        Art.IfExists(Art.RelicOutline(GetType())) ?? base.PackedIconOutlinePath;

    /// <summary>NarutoSaga/images/relics/big/&lt;relic&gt;.png (256x256).</summary>
    protected override string BigIconPath => Art.IfExists(Art.BigRelicIcon(GetType())) ?? base.BigIconPath;
}

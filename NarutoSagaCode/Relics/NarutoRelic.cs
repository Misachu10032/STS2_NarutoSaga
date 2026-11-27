using BaseLib.Abstracts;
using BaseLib.Utils;
using NarutoSaga.NarutoSagaCode.Character;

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
}

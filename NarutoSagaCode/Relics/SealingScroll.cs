using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Cards;

namespace NarutoSaga.NarutoSagaCode.Relics;

/// <summary>封印卷轴：在火堆结缘时，同时升级羁绊中的 1 张牌。</summary>
public sealed class SealingScroll : NarutoRelic, IBondFormedListener
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    protected override string PlaceholderIcon => "arcane_scroll";

    public async Task AfterBondFormed(Player player, IReadOnlyList<NarutoCard> members, BondFormSource source)
    {
        if (player != Owner || source != BondFormSource.RestSite) return;
        Flash();
        await BondCmd.UpgradeOneOf(player, members);
    }
}
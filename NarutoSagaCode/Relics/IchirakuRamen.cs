using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Rooms;
using NarutoSaga.NarutoSagaCode.Bonds;

namespace NarutoSaga.NarutoSagaCode.Relics;

/// <summary>一乐拉面（商店）：进入商店时，可以结成一个羁绊。</summary>
public sealed class IchirakuRamen : NarutoRelic
{
    public override RelicRarity Rarity => RelicRarity.Shop;
    protected override string PlaceholderIcon => "nutritious_soup";

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room is not MerchantRoom) return;
        if (!BondRules.HasAnyPairOption(Owner) && !BondRules.HasAnyTrioOption(Owner)) return;
        Flash();
        await BondCmd.FormBond(Owner, allowTrio: true, cancelable: true, BondFormSource.Shop);
    }
}
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using NarutoSaga.NarutoSagaCode.Bonds;

namespace NarutoSaga.NarutoSagaCode.Relics;

/// <summary>飞雷神苦无：由双人类羁绊加入手牌的牌，本回合费用变为 0。</summary>
public sealed class FlyingThunderGodKunai : NarutoRelic, IBondCardBroughtListener
{
    public override RelicRarity Rarity => RelicRarity.Rare;
    protected override string PlaceholderIcon => "kunai";

    public void OnCardBroughtByBond(Player player, CardModel card, BondKind kind)
    {
        if (player != Owner) return;
        Flash();
        card.SetToFreeThisTurn();
    }
}
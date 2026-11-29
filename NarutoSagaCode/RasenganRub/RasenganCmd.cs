using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using RasenganCard = NarutoSaga.NarutoSagaCode.Cards.Tokens.Rasengan;

namespace NarutoSaga.NarutoSagaCode.RasenganRub;

/// <summary>
/// 搓 (Rasengan keyword): with no Rasengan in hand, add one to your hand; with one in hand, it hits 1 more time.
/// "搓 N 次" repeats that N times.
/// </summary>
public static class RasenganCmd
{
    /// <summary>Hover tips for cards that 搓: the keyword itself plus a preview of the Rasengan.</summary>
    public static IEnumerable<IHoverTip> HoverTips =>
    [
        new HoverTip(new LocString("static_hover_tips", "NARUTOSAGA-RUB.title"),
            new LocString("static_hover_tips", "NARUTOSAGA-RUB.description").GetFormattedText()),
        HoverTipFactory.FromCard<RasenganCard>(),
    ];

    /// <summary>The Rasengan in the player's hand, if any.</summary>
    public static RasenganCard? InHand(Player player) =>
        player.PlayerCombatState?.Hand.Cards.OfType<RasenganCard>().FirstOrDefault();

    /// <summary>搓 <paramref name="times"/> times. Returns the Rasengan that was made or grown (null if none).</summary>
    public static async Task<RasenganCard?> Rub(PlayerChoiceContext ctx, Player player, int times)
    {
        if (times <= 0 || player.Creature.CombatState is not { } combatState) return InHand(player);

        // A Rasengan made by this call keeps growing even if a full hand sent it to the discard pile.
        var rasengan = InHand(player);
        for (var i = 0; i < times; i++)
        {
            if (rasengan != null)
            {
                rasengan.AddHits(1);
                continue;
            }

            rasengan = combatState.CreateCard<RasenganCard>(player);
            await CardPileCmd.AddGeneratedCardToCombat(rasengan, PileType.Hand, player);
        }
        return rasengan;
    }
}

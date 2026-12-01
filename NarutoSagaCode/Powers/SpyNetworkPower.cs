using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>
/// 自来也的情报网：本回合结束时，从手牌中选择至多 Amount 张牌保留（只这一回合）。
/// Runs in BeforeFlush, just before the hand is discarded; the chosen cards get the game's single-turn
/// Retain (CardCmd.ApplySingleTurnRetain, as Shogi Formation uses). The power then removes itself, so it
/// never carries over to the next turn. Two copies played the same turn stack (up to 4 cards).
/// </summary>
public sealed class SpyNetworkPower : NarutoPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override string PlaceholderIcon => "retain_hand_power";

    public override async Task BeforeFlush(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player) return;
        var hand = player.PlayerCombatState?.Hand;
        if (hand != null && hand.Cards.Any(c => !c.ShouldRetainThisTurn))
        {
            Flash();
            var prefs = new CardSelectorPrefs(new LocString("card_selection", "NARUTOSAGA-SPY_NETWORK_SELECT"), 0, Amount);
            var chosen = await CardSelectCmd.FromHand(choiceContext, player, prefs, c => !c.ShouldRetainThisTurn, this);
            foreach (var card in chosen) CardCmd.ApplySingleTurnRetain(card);
        }
        await PowerCmd.Remove(this);
    }

    /// <summary>Safety net: never let the effect carry over to the next turn.</summary>
    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Player && participants.Contains(Owner)) await PowerCmd.Remove(this);
    }
}

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using NarutoSaga.NarutoSagaCode.Bonds;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>逆通灵之术：回合结束时，本回合你打出的第一张羁绊牌回到手牌。</summary>
public sealed class ReverseSummoningPower : NarutoPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    protected override string PlaceholderIcon => "retain_hand_power";

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !participants.Contains(Owner) || Owner.Player is not { } player) return;
        var card = BondCombatState.Of(player).FirstBondCardPlayedThisTurn;
        if (card?.Pile?.Type is not (PileType.Discard or PileType.Draw)) return;
        if (player.PlayerCombatState!.Hand.Cards.Count >= CardPile.MaxCardsInHand) return;
        Flash();
        await CardPileCmd.Add(card, PileType.Hand);
    }
}
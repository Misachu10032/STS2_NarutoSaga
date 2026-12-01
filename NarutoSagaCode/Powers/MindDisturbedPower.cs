using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>
/// 心乱（心乱身之术的代价）：本回合你不能打出攻击牌。The game asks every hook listener
/// <see cref="ShouldPlay"/> before a card is played, by hand or automatically, so attack cards
/// of the owner cannot be played while this is on. Removed at the end of the owner's turn.
/// </summary>
public sealed class MindDisturbedPower : NarutoPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Single;
    protected override string PlaceholderIcon => "chains_of_binding_power";

    public override bool ShouldPlay(CardModel card, AutoPlayType autoPlayType) =>
        card.Type != CardType.Attack || card.Owner?.Creature != Owner;

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner)) await PowerCmd.Remove(this);
    }
}

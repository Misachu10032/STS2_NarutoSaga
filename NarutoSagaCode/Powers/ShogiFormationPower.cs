using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using NarutoSaga.NarutoSagaCode.Bonds;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>将棋布局：本回合由羁绊加入手牌的牌获得「保留」。</summary>
public sealed class ShogiFormationPower : NarutoPower, IBondCardBroughtListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    protected override string PlaceholderIcon => "retain_hand_power";

    public void OnCardBroughtByBond(Player player, CardModel card, BondKind kind)
    {
        if (player.Creature != Owner) return;
        CardCmd.ApplySingleTurnRetain(card);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Player && participants.Contains(Owner)) await PowerCmd.Remove(this);
    }
}
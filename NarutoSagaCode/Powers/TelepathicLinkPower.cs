using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using NarutoSaga.NarutoSagaCode.Bonds;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>感知传心术：每当一个羁绊触发，抽 1 张牌。</summary>
public sealed class TelepathicLinkPower : NarutoPower, IBondListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override string PlaceholderIcon => "clarity_power";

    public async Task AfterBondTriggered(PlayerChoiceContext ctx, Player player, BondTrigger trigger)
    {
        if (player.Creature != Owner) return;
        Flash();
        await CardPileCmd.Draw(ctx, Amount, player);
    }
}
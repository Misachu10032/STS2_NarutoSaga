using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using NarutoSaga.NarutoSagaCode.Chakra;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>
/// 尾兽玉：每回合一次（每层一次），打出「消耗 N 查克拉」的牌后，返还它消耗的查克拉。
/// Called from <see cref="NarutoSaga.NarutoSagaCode.Cards.NarutoCard"/> after a card pays its chakra cost.
/// </summary>
public sealed class TailedBeastBombPower : NarutoPower
{
    private int _usedThisTurn;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override string PlaceholderIcon => "focus_power";

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature == Owner) _usedThisTurn = 0;
        return Task.CompletedTask;
    }

    public async Task AfterChakraCostPaid(PlayerChoiceContext ctx, Player player, int amount)
    {
        if (amount <= 0 || _usedThisTurn >= Amount) return;
        _usedThisTurn++;
        Flash();
        await ChakraCmd.Gain(ctx, player, amount);
    }
}

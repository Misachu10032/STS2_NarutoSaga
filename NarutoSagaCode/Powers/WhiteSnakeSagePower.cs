using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using NarutoSaga.NarutoSagaCode.Chakra;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>仙人模式·白蛇：回合开始时获得 1 查克拉。4 尾：改为获得 2 查克拉。(per stack)</summary>
public sealed class WhiteSnakeSagePower : NarutoPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override string PlaceholderIcon => "ritual_power";

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner) return;
        Flash();
        var perStack = ChakraCmd.HasTails(player, 4) ? 2 : 1;
        await ChakraCmd.Gain(choiceContext, player, perStack * Amount);
    }
}
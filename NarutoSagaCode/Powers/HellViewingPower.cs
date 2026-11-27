using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using NarutoSaga.NarutoSagaCode.Chakra;
using NarutoSaga.NarutoSagaCode.Genjutsu;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>魔幻·奈落见之术：每当敌人陷入幻术，额外获得 1 查克拉并抽 1 张牌。</summary>
public sealed class HellViewingPower : NarutoPower, IGenjutsuListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override string PlaceholderIcon => "nightmare_power";

    public async Task AfterEnemyTrapped(PlayerChoiceContext ctx, Player player, Creature enemy)
    {
        if (player.Creature != Owner) return;
        Flash();
        await ChakraCmd.Gain(ctx, player, Amount);
        await CardPileCmd.Draw(ctx, Amount, player);
    }
}
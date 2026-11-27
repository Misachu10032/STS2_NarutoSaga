using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using NarutoSaga.NarutoSagaCode.Genjutsu;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>永恒万花筒写轮眼：每当敌人陷入幻术，抽 1 张牌并获得 1 能量。</summary>
public sealed class EternalMangekyoPower : NarutoPower, IGenjutsuListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override string PlaceholderIcon => "clarity_power";

    public async Task AfterEnemyTrapped(PlayerChoiceContext ctx, Player player, Creature enemy)
    {
        if (player.Creature != Owner) return;
        Flash();
        await CardPileCmd.Draw(ctx, Amount, player);
        await PlayerCmd.GainEnergy(Amount, player);
    }
}
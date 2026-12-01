using NarutoSaga.NarutoSagaCode.Chakra;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Genjutsu;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>雨隐之梦：每当一个叛忍系羁绊触发，获得 1 查克拉和 1 瞳力。</summary>
public sealed class DreamOfRainPower : NarutoPower, IBondListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override string PlaceholderIcon => "ritual_power";

    public async Task AfterBondTriggered(PlayerChoiceContext ctx, Player player, BondTrigger trigger)
    {
        if (player.Creature != Owner || trigger.Faction != Faction.Rogue) return;
        Flash();
        await ChakraCmd.Gain(ctx, player, (int)Amount);
        await PowerCmd.Apply<DojutsuPower>(ctx, Owner, Amount, Owner, null);
    }
}
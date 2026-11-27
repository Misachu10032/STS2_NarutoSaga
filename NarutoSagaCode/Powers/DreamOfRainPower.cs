using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Genjutsu;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>雨隐之梦：每当一个叛忍系羁绊触发，获得 1 力量和 1 瞳力。</summary>
public sealed class DreamOfRainPower : NarutoPower, IBondListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override string PlaceholderIcon => "ritual_power";

    public async Task AfterBondTriggered(PlayerChoiceContext ctx, Player player, BondTrigger trigger)
    {
        if (player.Creature != Owner || trigger.Faction != Faction.Rogue) return;
        Flash();
        await PowerCmd.Apply<StrengthPower>(ctx, Owner, Amount, Owner, null);
        await PowerCmd.Apply<DojutsuPower>(ctx, Owner, Amount, Owner, null);
    }
}
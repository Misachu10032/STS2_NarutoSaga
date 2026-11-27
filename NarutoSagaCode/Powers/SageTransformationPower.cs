using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using NarutoSaga.NarutoSagaCode.Chakra;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>咒印·仙人化：回合开始时失去 2 生命，获得 Amount 力量和 1 查克拉。3 尾：改为获得 2 查克拉。</summary>
public sealed class SageTransformationPower : NarutoPower
{
    public const int HpLoss = 2;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override string PlaceholderIcon => "demon_form_power";

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner || Owner.IsDead) return;
        Flash();
        var chakra = ChakraCmd.HasTails(player, 3) ? 2 : 1;
        await ChakraCmd.LoseHp(choiceContext, player, HpLoss);
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, Amount, Owner, null);
        await ChakraCmd.Gain(choiceContext, player, chakra);
    }
}
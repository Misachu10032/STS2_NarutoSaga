using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using NarutoSaga.NarutoSagaCode.RasenganRub;

namespace NarutoSaga.NarutoSagaCode.Relics;

/// <summary>
/// 四代目的卷轴：每场战斗开始时，搓 1 次螺旋丸。
/// Fires at the start of the first turn, after the opening hand is drawn, so the Rasengan always lands in hand.
/// </summary>
public sealed class FourthHokageScroll : NarutoRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    protected override string PlaceholderIcon => "massive_scroll";

    protected override IEnumerable<IHoverTip> ExtraHoverTips => RasenganCmd.HoverTips;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner || (player.PlayerCombatState?.TurnNumber ?? 0) != 1) return;
        Flash();
        await RasenganCmd.Rub(choiceContext, player, 1);
    }
}

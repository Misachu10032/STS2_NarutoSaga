using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.CardRewardAlternatives;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.Entities.Rewards;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using NarutoSaga.NarutoSagaCode.Character;

namespace NarutoSaga.NarutoSagaCode.Bonds;

/// <summary>
/// Run-level entry points for forming bonds, only for the Nameless Jinchuriki:
///  - rest sites get the extra option 结缘;
///  - after an elite, the card reward screen offers 结缘 instead of taking a card (pair-type bonds only).
/// </summary>
public sealed class BondRunHooks() : CustomSingletonModel(HookType.Run)
{
    public const string EliteBondOptionId = "NARUTOSAGA_BOND";

    public override bool TryModifyRestSiteOptions(Player player, ICollection<RestSiteOption> options)
    {
        if (player.Character is not NamelessJinchuriki) return false;
        options.Add(new BondRestSiteOption(player));
        return true;
    }

    public override bool TryModifyCardRewardAlternatives(Player player, CardReward cardReward, List<CardRewardAlternative> alternatives)
    {
        if (player.Character is not NamelessJinchuriki || cardReward.Player != player) return false;
        if (player.RunState.CurrentRoom is not CombatRoom { RoomType: RoomType.Elite }) return false;
        if (alternatives.Count >= 2 || !BondRules.HasAnyPairOption(player)) return false;

        alternatives.Add(new CardRewardAlternative(EliteBondOptionId,
            () => BondCmd.FormBond(player, allowTrio: false, cancelable: false, BondFormSource.EliteReward),
            PostAlternateCardRewardAction.EndSelectionAndCompleteReward));
        return true;
    }
}
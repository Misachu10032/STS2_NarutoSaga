using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using NarutoSaga.NarutoSagaCode.Core;

namespace NarutoSaga.NarutoSagaCode.Bonds;

/// <summary>火堆新选项「结缘」：与休息、锻造三选一。双人 / 师徒 / 搭档羁绊，或把双人羁绊升级为三人羁绊。</summary>
public sealed class BondRestSiteOption(Player owner) : CustomRestSiteOption(owner)
{
    public override string OptionId => "NARUTOSAGA_BOND";

    public override string CustomIconPath =>
        Art.IfExists($"{Art.Root}/ui/option_bond.png") ?? ImageHelper.GetImagePath("ui/rest_site/option_smith.png");

    public override bool IsEnabled => BondRules.HasAnyPairOption(Owner) || BondRules.HasAnyTrioOption(Owner);

    public override LocString Description => IsEnabled
        ? new LocString("rest_site_ui", "OPTION_" + OptionId + ".description")
        : new LocString("rest_site_ui", "OPTION_" + OptionId + ".descriptionDisabled");

    public override Task<bool> OnSelect() => BondCmd.FormBond(Owner, allowTrio: true, cancelable: true, BondFormSource.RestSite);
}
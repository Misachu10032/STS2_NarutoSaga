using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Localization;

namespace NarutoSaga.NarutoSagaCode.Bonds;

/// <summary>Localized strings used by the bond system (static_hover_tips / card_selection tables).</summary>
public static class BondLoc
{
    private const string Tips = "static_hover_tips";
    private const string Selection = "card_selection";

    public static LocString TipTitle => new(Tips, "NARUTOSAGA-BOND.title");

    public static string SquadName(Squad squad) =>
        new LocString(Tips, $"NARUTOSAGA-SQUAD_{squad.ToString().ToUpperInvariant()}.title").GetFormattedText();

    public static string KindName(BondKind kind) =>
        new LocString(Tips, $"NARUTOSAGA-BOND_KIND_{kind.ToString().ToUpperInvariant()}.title").GetFormattedText();

    public static string SquadLine(IEnumerable<Squad> squads)
    {
        var loc = new LocString(Tips, "NARUTOSAGA-BOND.squads");
        loc.Add("Squads", string.Join(" / ", squads.Select(SquadName)));
        return loc.GetFormattedText();
    }

    public static string BondLine(BondKind kind, IEnumerable<string> partnerTitles)
    {
        var loc = new LocString(Tips, "NARUTOSAGA-BOND.bonded");
        loc.Add("Kind", KindName(kind));
        loc.Add("Partners", string.Join(", ", partnerTitles));
        return loc.GetFormattedText();
    }

    public static LocString SelectFirst => new(Selection, "NARUTOSAGA-BOND_SELECT_FIRST");
    public static LocString SelectPartner => new(Selection, "NARUTOSAGA-BOND_SELECT_PARTNER");
    public static LocString SelectThird => new(Selection, "NARUTOSAGA-BOND_SELECT_THIRD");
    public static LocString SelectUpgrade => CardSelectorPrefs.UpgradeSelectionPrompt;
}
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using NarutoSaga.NarutoSagaCode.Cards;
using NarutoSaga.NarutoSagaCode.Core;

namespace NarutoSaga.NarutoSagaCode.Bonds;

/// <summary>Out-of-combat bond formation (结缘).</summary>
public static class BondCmd
{
    /// <summary>
    /// Run the bond selection flow. The player first picks a card:
    ///  - an unbonded card starts a pair / mentor / partner bond, then the partner is picked;
    ///  - a card of a pair bond (only if <paramref name="allowTrio"/>) upgrades it to a trio with a third card.
    /// Returns false if the player cancelled (nothing changes).
    /// </summary>
    public static async Task<bool> FormBond(Player player, bool allowTrio, bool cancelable, BondFormSource source)
    {
        bool IsFirstCandidate(NarutoCard c) =>
            c.BondId == 0 ? BondRules.PairOptions(player, c).Any()
                          : allowTrio && BondRules.TrioCandidates(player, c).Any();

        var first = await SelectOne(player, BondLoc.SelectFirst, cancelable,
            card => card is NarutoCard n && IsFirstCandidate(n));
        if (first == null) return false;

        IReadOnlyList<NarutoCard> members;
        if (first.BondId == 0)
        {
            var options = BondRules.PairOptions(player, first).ToDictionary(o => o.Card);
            var second = await SelectOne(player, BondLoc.SelectPartner, cancelable,
                card => card is NarutoCard n && options.ContainsKey(n));
            if (second == null) return false;

            var option = options[second];
            var id = BondRules.NextBondId(player);
            first.SetBond(id, option.Kind, option.Squad);
            second.SetBond(id, option.Kind, option.Squad);
            members = [first, second];
        }
        else
        {
            var candidates = BondRules.TrioCandidates(player, first).ToHashSet();
            var third = await SelectOne(player, BondLoc.SelectThird, cancelable,
                card => card is NarutoCard n && candidates.Contains(n));
            if (third == null) return false;

            var group = BondRules.GetGroup(player, first.BondId).Append(third).ToList();
            foreach (var member in group)
            {
                member.SetBond(first.BondId, BondKind.Trio, first.BondSquad);
            }
            members = group;
        }

        MainFile.Logger.Info($"Bond formed ({members[0].Bond}): {string.Join(", ", members.Select(m => m.Id.Entry))}");
        foreach (var listener in NarutoListeners.Of<IBondFormedListener>(player))
        {
            await listener.AfterBondFormed(player, members, source);
        }
        return true;
    }

    /// <summary>Let the player upgrade one card of a bond (used by the Sealing Scroll relic).</summary>
    public static async Task UpgradeOneOf(Player player, IReadOnlyList<NarutoCard> members)
    {
        if (!members.Any(m => m.IsUpgradable)) return;
        var chosen = await SelectOne(player, BondLoc.SelectUpgrade, cancelable: true,
            card => card is NarutoCard n && members.Contains(n) && n.IsUpgradable);
        if (chosen != null)
        {
            CardCmd.Upgrade(chosen);
        }
    }

    private static async Task<NarutoCard?> SelectOne(Player player, MegaCrit.Sts2.Core.Localization.LocString prompt,
        bool cancelable, Func<MegaCrit.Sts2.Core.Models.CardModel, bool> filter)
    {
        var prefs = new CardSelectorPrefs(prompt, 1)
        {
            Cancelable = cancelable,
            RequireManualConfirmation = true,
        };
        var selection = await CardSelectCmd.FromDeckGeneric(player, prefs, filter);
        return selection.FirstOrDefault() as NarutoCard;
    }
}
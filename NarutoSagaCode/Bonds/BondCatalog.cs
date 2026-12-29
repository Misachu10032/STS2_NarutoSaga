using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using NarutoSaga.NarutoSagaCode.Cards;
using NarutoSaga.NarutoSagaCode.Character;

namespace NarutoSaga.NarutoSagaCode.Bonds;

public enum BondStatus { Missing, NeedsPair, Ready, Locked, Formed }

/// <summary>One bond that the card pool makes possible, with the usable cards of each character.</summary>
public sealed record BondEntry(BondKind Kind, Squad Squad, IReadOnlyList<(Shinobi Shinobi, IReadOnlyList<NarutoCard> Cards)> Members)
{
    public Faction Faction => BondRules.FactionOf(Kind, Squad);
    public bool Has(Shinobi shinobi) => Members.Any(m => m.Shinobi == shinobi);
}

/// <summary>
/// Every bond a player could form, derived from <see cref="BondRules"/> and the card pool.
/// Bonds that no combination of existing cards can form are left out.
/// </summary>
public static class BondCatalog
{
    public static IReadOnlyList<BondEntry> All()
    {
        var bondable = ModelDb.CardPool<NarutoCardPool>().AllCards.OfType<NarutoCard>().Where(BondRules.CanBond).ToList();
        var entries = new List<BondEntry>();

        foreach (var (squad, trio) in BondRules.TrioMembers)
        {
            var members = Group(bondable.Where(c => BondRules.CanCompleteTrio(c, squad)), trio);
            if (members.Count == trio.Length) entries.Add(new BondEntry(BondKind.Trio, squad, members));
        }

        foreach (var squad in Enum.GetValues<Squad>().Where(s => s != Squad.None))
        {
            // Asks the real rule, so e.g. Zabuza + Haku only show up as partners, not as a Mist pair.
            var cards = bondable.Where(a => bondable.Any(b =>
                BondRules.PairOption(a, b, Faction.None) is { Kind: BondKind.Pair } option && option.Squad == squad)).ToList();
            if (cards.Count > 0)
                entries.Add(new BondEntry(BondKind.Pair, squad, Group(cards, cards.Select(c => c.Shinobi).Distinct())));
        }

        foreach (var (a, b, kind) in BondRules.SpecialPairs)
        {
            var members = Group(bondable, [a, b]);
            if (members.Count == 2) entries.Add(new BondEntry(kind, Squad.None, members));
        }
        return entries;
    }

    public static BondStatus StatusOf(Player player, BondEntry entry)
    {
        if (BondRules.AllBonds(player).Values.Any(group => Matches(entry, group[0].Bond, group[0].BondSquad, group)))
            return BondStatus.Formed;

        var factionLock = BondRules.FactionLock(player);
        if (!BondRules.IsAllowed(entry.Faction, factionLock)) return BondStatus.Locked;

        var deck = BondRules.DeckCards(player).ToList();
        if (entry.Kind == BondKind.Trio)
        {
            if (deck.Any(c => c.BondSquad == entry.Squad && BondRules.TrioCandidates(player, c).Any())) return BondStatus.Ready;

            var free = deck.Where(c => c.BondId == 0 && BondRules.CanCompleteTrio(c, entry.Squad)).ToList();
            var complete = entry.Members.All(m => free.Any(c => c.Shinobi == m.Shinobi));
            return complete ? BondStatus.NeedsPair : BondStatus.Missing;
        }

        for (var i = 0; i < deck.Count; i++)
        {
            for (var j = i + 1; j < deck.Count; j++)
            {
                if (BondRules.PairOption(deck[i], deck[j], factionLock) is { } option &&
                    Matches(entry, option.Kind, option.Squad, [deck[i], deck[j]])) return BondStatus.Ready;
            }
        }
        return BondStatus.Missing;
    }

    private static bool Matches(BondEntry entry, BondKind kind, Squad squad, IReadOnlyList<NarutoCard> cards) =>
        entry.Kind == kind && entry.Squad == squad && cards.All(c => entry.Has(c.Shinobi));

    private static List<(Shinobi, IReadOnlyList<NarutoCard>)> Group(IEnumerable<NarutoCard> cards, IEnumerable<Shinobi> order)
    {
        var byShinobi = cards.ToLookup(c => c.Shinobi);
        return order.Where(s => byShinobi[s].Any())
            .Select(s => (s, (IReadOnlyList<NarutoCard>)byShinobi[s].ToList())).ToList();
    }
}

using MegaCrit.Sts2.Core.Entities.Players;
using NarutoSaga.NarutoSagaCode.Cards;
using NarutoSaga.NarutoSagaCode.Cards.Bond;
using NarutoSaga.NarutoSagaCode.Cards.General;
using NarutoSaga.NarutoSagaCode.Cards.Genjutsu;
using NarutoSaga.NarutoSagaCode.Cards.Rampage;

namespace NarutoSaga.NarutoSagaCode.Bonds;

/// <summary>A possible bond between two cards and how it would be classified.</summary>
public readonly record struct BondOption(NarutoCard Card, BondKind Kind, Squad Squad)
{
    public Faction Faction => BondRules.FactionOf(Kind, Squad);
}

/// <summary>Static rules for which cards may bond (see the design doc, 羁绊组合表).</summary>
public static class BondRules
{
    public static Faction FactionOf(Squad squad) => squad switch
    {
        Squad.Team7 or Squad.Team10 or Squad.Team8 or Squad.TeamGuy or Squad.Hokage => Faction.Konoha,
        Squad.Akatsuki or Squad.Sound or Squad.MistRogue or Squad.Taka => Faction.Rogue,
        Squad.Sannin or Squad.SandSiblings or Squad.Cloud => Faction.Neutral,
        _ => Faction.None,
    };

    /// <summary>Mentor bonds count as Konoha, partner bonds as Rogue, the jinchuriki partner as Neutral.</summary>
    public static Faction FactionOf(BondKind kind, Squad squad) => kind switch
    {
        BondKind.Mentor => Faction.Konoha,
        BondKind.Partner => Faction.Rogue,
        BondKind.JinchurikiPartner => Faction.Neutral,
        BondKind.Pair or BondKind.Trio => FactionOf(squad),
        _ => Faction.None,
    };

    /// <summary>Squads that can form a trio and their three members (one card per member).</summary>
    public static readonly IReadOnlyDictionary<Squad, Shinobi[]> TrioMembers = new Dictionary<Squad, Shinobi[]>
    {
        [Squad.Team7] = [Shinobi.Naruto, Shinobi.Sasuke, Shinobi.Sakura],
        [Squad.Team10] = [Shinobi.Shikamaru, Shinobi.Ino, Shinobi.Choji],
        [Squad.Team8] = [Shinobi.Hinata, Shinobi.Kiba, Shinobi.Shino],
        [Squad.TeamGuy] = [Shinobi.Lee, Shinobi.Neji, Shinobi.Tenten],
        [Squad.Hokage] = [Shinobi.Hashirama, Shinobi.Tobirama, Shinobi.Hiruzen],
        [Squad.Akatsuki] = [Shinobi.Nagato, Shinobi.Konan, Shinobi.Yahiko],
        [Squad.Sound] = [Shinobi.Orochimaru, Shinobi.Kabuto, Shinobi.Kimimaro],
        [Squad.Taka] = [Shinobi.Suigetsu, Shinobi.Karin, Shinobi.Jugo],
        [Squad.Sannin] = [Shinobi.Jiraiya, Shinobi.Tsunade, Shinobi.Orochimaru],
        [Squad.SandSiblings] = [Shinobi.Gaara, Shinobi.Temari, Shinobi.Kankuro],
        [Squad.Cloud] = [Shinobi.Raikage, Shinobi.KillerBee, Shinobi.Darui],
    };

    /// <summary>Cross-squad pairs: mentor (Konoha), partner (Rogue) and jinchuriki partner (Neutral).</summary>
    public static readonly IReadOnlyList<(Shinobi A, Shinobi B, BondKind Kind)> SpecialPairs =
    [
        (Shinobi.Jiraiya, Shinobi.Naruto, BondKind.Mentor),
        (Shinobi.Kakashi, Shinobi.Sasuke, BondKind.Mentor),
        (Shinobi.Tsunade, Shinobi.Sakura, BondKind.Mentor),
        (Shinobi.Guy, Shinobi.Lee, BondKind.Mentor),
        (Shinobi.Itachi, Shinobi.Kisame, BondKind.Partner),
        (Shinobi.Deidara, Shinobi.Sasori, BondKind.Partner),
        (Shinobi.Hidan, Shinobi.Kakuzu, BondKind.Partner),
        (Shinobi.Orochimaru, Shinobi.Sasori, BondKind.Partner),
        (Shinobi.Zabuza, Shinobi.Haku, BondKind.Partner),
        (Shinobi.Gaara, Shinobi.KillerBee, BondKind.JinchurikiPartner),
    ];

    public static int RequiredMembers(BondKind kind) => kind == BondKind.Trio ? 3 : kind == BondKind.None ? 0 : 2;

    public static bool IsPairLike(BondKind kind) => kind is BondKind.Pair or BondKind.Mentor or BondKind.Partner or BondKind.JinchurikiPartner;

    /// <summary>
    /// The only cards that can form bonds (the 「可结羁绊」 column of the card sheet). Other cards keep their
    /// character and squad tags (for text and effects such as Dream of Rain) but never bond.
    /// </summary>
    public static readonly IReadOnlySet<Type> BondableCards = new HashSet<Type>
    {
        // Rampage
        typeof(HiddenShadowSnakeHands), typeof(FirstGateOpening), typeof(WindReleaseRasenshuriken), typeof(HardWork),
        typeof(BigBallRasengan), typeof(Samehada), typeof(DanceOfTheBracken), typeof(EightSwordsStyle),
        typeof(WhiteSnakeSageMode), typeof(HundredHealingsSeal), typeof(BiteMe),
        // Genjutsu
        typeof(CrowGenjutsu), typeof(SharinganGenjutsu), typeof(DemonicIllusionHellViewing),
        typeof(TreeBindDeath), typeof(GenjutsuReversal), typeof(HiddenMist),
        typeof(RinneganInsight), typeof(MangekyoSharingan), typeof(DemonicIceMirrors), typeof(SilentKilling),
        // Bond
        typeof(Shuriken), typeof(PaperDance), typeof(TelepathicLink), typeof(WillOfFire), typeof(ShogiFormation),
        typeof(DreamOfRain),
        // General
        typeof(ExplosiveClayShaping), typeof(CherryBlossomImpact), typeof(LeafHurricane), typeof(MultiSizeTechnique),
        typeof(ParasiticInsects), typeof(WindScythe), typeof(HydrificationTechnique), typeof(JiraiyaSpyNetwork),
        typeof(SandArmor), typeof(CrowPuppet), typeof(LightningFlash), typeof(Chidori), typeof(EightTrigramsRotation),
        typeof(WoodDragon), typeof(SandCoffin),
    };

    public static bool CanBond(NarutoCard card) =>
        card.Shinobi != Shinobi.None && card.Squads.Count > 0 && BondableCards.Contains(card.GetType());

    public static IEnumerable<NarutoCard> DeckCards(Player player) => player.Deck.Cards.OfType<NarutoCard>();

    /// <summary>
    /// The deck cards of a bond, or an empty list if the bond is broken (a member was removed or transformed).
    /// Broken bonds are cleared from the remaining cards.
    /// </summary>
    public static IReadOnlyList<NarutoCard> GetGroup(Player player, int bondId)
    {
        if (bondId == 0) return [];
        var members = DeckCards(player).Where(c => c.BondId == bondId).ToList();
        var kind = members.Count > 0 ? members[0].Bond : BondKind.None;
        if (members.Count == RequiredMembers(kind) && members.All(m => m.Bond == kind))
            return members;

        foreach (var member in members) member.ClearBond();
        return [];
    }

    /// <summary>All intact bonds in the deck, keyed by bond id.</summary>
    public static IReadOnlyDictionary<int, IReadOnlyList<NarutoCard>> AllBonds(Player player)
    {
        var result = new Dictionary<int, IReadOnlyList<NarutoCard>>();
        foreach (var id in DeckCards(player).Select(c => c.BondId).Where(id => id != 0).Distinct().ToList())
        {
            var group = GetGroup(player, id);
            if (group.Count > 0) result[id] = group;
        }
        return result;
    }

    /// <summary>Konoha or Rogue if the deck holds a bond of that faction; None otherwise.</summary>
    public static Faction FactionLock(Player player)
    {
        foreach (var group in AllBonds(player).Values)
        {
            var faction = group[0].BondFaction;
            if (faction is Faction.Konoha or Faction.Rogue) return faction;
        }
        return Faction.None;
    }

    public static bool IsAllowed(Faction bondFaction, Faction factionLock) =>
        factionLock == Faction.None || bondFaction == Faction.Neutral || bondFaction == factionLock;

    /// <summary>How <paramref name="a"/> and <paramref name="b"/> could bond as a pair, respecting the faction lock.</summary>
    public static BondOption? PairOption(NarutoCard a, NarutoCard b, Faction factionLock)
    {
        if (a == b || a.BondId != 0 || b.BondId != 0 || !CanBond(a) || !CanBond(b)) return null;
        if (a.Shinobi == b.Shinobi) return null; // two cards of one character never bond

        foreach (var (x, y, kind) in SpecialPairs)
        {
            if ((a.Shinobi == x && b.Shinobi == y) || (a.Shinobi == y && b.Shinobi == x))
            {
                var option = new BondOption(b, kind, Squad.None);
                if (IsAllowed(option.Faction, factionLock)) return option;
            }
        }

        // Same squad. Orochimaru cards carry both Sound and Sannin: prefer a squad matching the current lock,
        // then a neutral one (does not lock a side), then anything allowed.
        var shared = a.Squads.Intersect(b.Squads).ToList();
        var allowed = shared.Where(s => IsAllowed(FactionOf(s), factionLock)).ToList();
        if (allowed.Count == 0) return null;
        var squad = allowed.FirstOrDefault(s => factionLock != Faction.None && FactionOf(s) == factionLock);
        if (squad == Squad.None) squad = allowed.FirstOrDefault(s => FactionOf(s) == Faction.Neutral);
        if (squad == Squad.None) squad = allowed[0];
        return new BondOption(b, BondKind.Pair, squad);
    }

    public static IEnumerable<BondOption> PairOptions(Player player, NarutoCard first)
    {
        var factionLock = FactionLock(player);
        foreach (var other in DeckCards(player))
        {
            if (PairOption(first, other, factionLock) is { } option) yield return option;
        }
    }

    public static bool HasAnyPairOption(Player player) => DeckCards(player).Any(c => PairOptions(player, c).Any());

    /// <summary>
    /// Whether a card may be part of a trio of this squad. Like every bond, only <see cref="BondableCards"/> count.
    /// The bond list uses this too, so it always matches.
    /// </summary>
    public static bool CanCompleteTrio(NarutoCard card, Squad squad) =>
        CanBond(card) && card.Squads.Contains(squad) && TrioMembers.TryGetValue(squad, out var trio) && trio.Contains(card.Shinobi);

    /// <summary>Cards that could complete a trio with the pair bond containing <paramref name="member"/>.</summary>
    public static IEnumerable<NarutoCard> TrioCandidates(Player player, NarutoCard member)
    {
        if (member.Bond != BondKind.Pair) yield break;
        var group = GetGroup(player, member.BondId);
        if (group.Count != 2 || !TrioMembers.TryGetValue(member.BondSquad, out var trio)) yield break;
        if (!group.All(g => trio.Contains(g.Shinobi)) || group[0].Shinobi == group[1].Shinobi) yield break;

        foreach (var card in DeckCards(player))
        {
            if (card.BondId != 0 || !CanCompleteTrio(card, member.BondSquad)) continue;
            if (group.Any(g => g.Shinobi == card.Shinobi)) continue;
            yield return card;
        }
    }

    public static bool HasAnyTrioOption(Player player) =>
        DeckCards(player).Any(c => c.Bond == BondKind.Pair && TrioCandidates(player, c).Any());

    public static int NextBondId(Player player) => DeckCards(player).Select(c => c.BondId).DefaultIfEmpty(0).Max() + 1;
}
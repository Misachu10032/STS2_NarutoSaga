using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Saves.Runs;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Character;
using NarutoSaga.NarutoSagaCode.Core;

namespace NarutoSaga.NarutoSagaCode.Cards;

/// <summary>
/// Base class for every card of the Nameless Jinchuriki.
/// Cards declare their character (<see cref="Shinobi"/>) and squad tags (<see cref="Squads"/>); cards with
/// both can form Bonds. Bond data lives on the deck card and is saved with the run.
/// Art is a placeholder for now (see <see cref="Placeholders"/>).
/// </summary>
[Pool(typeof(NarutoCardPool))]
public abstract class NarutoCard(int cost, CardType type, CardRarity rarity, TargetType target)
    : CustomCardModel(cost, type, rarity, target)
{
    public override string PortraitPath => Placeholders.CardPortrait;
    public override string BetaPortraitPath => Placeholders.CardPortrait;

    /// <summary>人物. None for basic and tailed beast cards.</summary>
    public virtual Shinobi Shinobi => Shinobi.None;

    /// <summary>小队标签. Orochimaru cards carry both Sound and Sannin.</summary>
    public virtual IReadOnlyList<Squad> Squads => [];

    private int _bondId;
    private int _bondKind;
    private int _bondSquad;

    /// <summary>Id shared by all deck cards of one bond; 0 = not bonded.</summary>
    [SavedProperty]
    public int NarutoBondId
    {
        get => _bondId;
        set => _bondId = value;
    }

    [SavedProperty]
    public int NarutoBondKind
    {
        get => _bondKind;
        set => _bondKind = value;
    }

    [SavedProperty]
    public int NarutoBondSquad
    {
        get => _bondSquad;
        set => _bondSquad = value;
    }

    public int BondId => _bondId;
    public BondKind Bond => (BondKind)_bondKind;
    public Squad BondSquad => (Squad)_bondSquad;
    public Faction BondFaction => BondRules.FactionOf(Bond, BondSquad);

    public void SetBond(int id, BondKind kind, Squad squad)
    {
        _bondId = id;
        _bondKind = (int)kind;
        _bondSquad = (int)squad;
    }

    public void ClearBond() => SetBond(0, BondKind.None, Squad.None);

    /// <summary>
    /// The deck card that holds this card's bond. In combat that is the DeckVersion; copies created during
    /// combat have no DeckVersion and therefore never carry a bond.
    /// </summary>
    public NarutoCard? BondHolder => IsInCombat ? DeckVersion as NarutoCard : this;

    /// <summary>Extra hover tips of the individual card. (ExtraHoverTips itself also adds the bond tip.)</summary>
    protected virtual IEnumerable<IHoverTip> CardHoverTips => [];

    protected sealed override IEnumerable<IHoverTip> ExtraHoverTips => CardHoverTips.Concat(BondHoverTips());

    private IEnumerable<IHoverTip> BondHoverTips()
    {
        if (!BondRules.CanBond(this)) yield break;

        var description = BondLoc.SquadLine(Squads);
        var holder = BondHolder;
        var owner = IsMutable ? _owner : null;
        if (holder is { BondId: not 0 } && owner != null)
        {
            var group = BondRules.GetGroup(owner, holder.BondId);
            if (group.Count > 0)
            {
                var partners = group.Where(c => c != holder).Select(c => c.Title).ToList();
                description += "\n" + BondLoc.BondLine(holder.Bond, partners);
            }
        }
        yield return new HoverTip(BondLoc.TipTitle, description);
    }

    // ---- helpers for card implementations ----

    protected Player Me => Owner;
}
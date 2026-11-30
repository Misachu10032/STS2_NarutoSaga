using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Saves.Runs;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Chakra;
using NarutoSaga.NarutoSagaCode.Character;
using NarutoSaga.NarutoSagaCode.Core;
using NarutoSaga.NarutoSagaCode.Genjutsu;
using NarutoSaga.NarutoSagaCode.Powers;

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
    public override string PortraitPath => Art.IfExists(Art.CardPortrait(GetType())) ?? Placeholders.CardPortrait;
    public override string BetaPortraitPath => PortraitPath;

    /// <summary>NarutoSaga/images/card_portraits/&lt;school&gt;/&lt;card&gt;.png; a gradient colored by card type if missing.</summary>
    public override Godot.Texture2D? CustomPortrait => Art.LoadTexture(Art.CardPortrait(GetType())) ?? Placeholders.CardArt(Type);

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

    // ---- Tailed Beast Chakra helpers ----

    /// <summary>Current tails (Jinchuriki Mode counts as 10).</summary>
    /// <summary>
    /// Skills play the character's cast animation, as the base game's cards do at the start of
    /// OnPlay (attacks get theirs from the attack command; powers have no animation for now).
    /// Block skills (any card with a Block variable, see <see cref="CustomCardModel.GainsBlock"/>)
    /// skip it: the blade-to-face cast pose does not fit guarding.
    /// Every card in a combat pile hears this hook, so only the card being played reacts.
    /// </summary>
    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        await base.BeforeCardPlayed(cardPlay);
        if (cardPlay.Card != this || Type != CardType.Skill || GainsBlock) return;
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
    }

    protected int Tails => IsInCombat ? ChakraCmd.Tails(Owner) : 0;
    protected bool HasTails(int tails) => Tails >= tails;
    protected bool InJinchurikiMode => IsInCombat && ChakraCmd.InJinchurikiMode(Owner);
    protected int CurrentChakra => IsInCombat ? ChakraCmd.Chakra(Owner) : 0;

    /// <summary>"Spend N Chakra:" cards cannot be played without enough chakra. Spend it with SpendChakraCost.</summary>
    protected virtual int ChakraCost => 0;

    protected override bool IsPlayable => base.IsPlayable && (ChakraCost <= 0 || !IsInCombat || ChakraCmd.CanSpend(Owner, ChakraCost));

    /// <summary>Pay the chakra cost. Tailed Beast Bomb may give it back right away.</summary>
    protected async Task<bool> SpendChakraCost(PlayerChoiceContext ctx)
    {
        var cost = ChakraCost;
        if (!await ChakraCmd.Spend(ctx, Owner, cost)) return false;
        if (Owner.Creature.GetPower<TailedBeastBombPower>() is { } bomb)
            await bomb.AfterChakraCostPaid(ctx, Owner, cost);
        return true;
    }

    protected Task GainChakra(PlayerChoiceContext ctx, int amount) => ChakraCmd.Gain(ctx, Owner, amount);

    /// <summary>Energy cost reduction that depends on combat state ("N tails: cost -X", Dojutsu, ...).</summary>
    protected virtual int CombatCostReduction => 0;

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        if (card == this && IsInCombat && CombatCostReduction > 0)
        {
            modifiedCost = Math.Max(0m, originalCost - CombatCostReduction);
            return true;
        }
        modifiedCost = originalCost;
        return false;
    }

    /// <summary>Lose HP (unblockable).</summary>
    protected Task LoseHp(PlayerChoiceContext ctx, decimal amount, CardPlay? play) =>
        CreatureCmd.Damage(ctx, Owner.Creature, amount, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, play);

    /// <summary>Heal the player; boosted by Power of Bonds when this card was brought by a bond.</summary>
    protected Task HealSelf(decimal amount)
    {
        var bonus = Owner.Creature.GetPower<PowerOfBondsPower>()?.MultiplierFor(this) ?? 1m;
        return CreatureCmd.Heal(Owner.Creature, Math.Floor(amount * bonus));
    }

    // ---- Genjutsu helpers ----

    protected int Dojutsu => IsInCombat ? GenjutsuCmd.Dojutsu(Owner) : 0;

    protected Task<GenjutsuPower?> ApplyGenjutsu(PlayerChoiceContext ctx, Creature target, decimal amount) =>
        GenjutsuCmd.Apply(ctx, Owner, target, amount, this);

    protected Task ApplyGenjutsuToAll(PlayerChoiceContext ctx, decimal amount) =>
        GenjutsuCmd.ApplyToAll(ctx, Owner, amount, this);

    protected IReadOnlyList<Creature> Enemies => CombatState?.HittableEnemies.ToList() ?? [];

    /// <summary>X for X-cost cards. Auto-played X cards (e.g. by a trio bond) count X as 0.</summary>
    protected int XValue(CardPlay play) => play.IsAutoPlay ? 0 : ResolveEnergyXValue();
}
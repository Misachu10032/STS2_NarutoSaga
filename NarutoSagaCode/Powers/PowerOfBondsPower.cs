using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Bonds;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>羁绊之力：由羁绊加入手牌或自动打出的牌，伤害、格挡和回血 +Amount%.</summary>
public sealed class PowerOfBondsPower : NarutoPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override string PlaceholderIcon => "synchronize_power";

    public decimal MultiplierFor(CardModel card)
    {
        if (!card.IsMutable || card.Owner?.Creature != Owner) return 1m;
        return BondCombatState.Of(card.Owner).BroughtThisTurn.Contains(card) ? 1m + Amount / 100m : 1m;
    }

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        return dealer == Owner && cardSource != null ? MultiplierFor(cardSource) : 1m;
    }

    public override decimal ModifyBlockMultiplicative(Creature target, decimal block, ValueProp props, CardModel? cardSource, CardPlay? cardPlay)
    {
        return target == Owner && cardSource != null ? MultiplierFor(cardSource) : 1m;
    }
}
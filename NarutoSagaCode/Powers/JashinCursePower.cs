using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>死司凭血：本回合它也会承受它自己造成的伤害。Lasts until the end of the round.</summary>
public sealed class JashinCursePower : NarutoPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Single;
    protected override string PlaceholderIcon => "doom_power";

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (dealer != Owner || target == Owner || !target.IsPlayer || Owner.IsDead) return;
        if (result.TotalDamage <= 0) return;
        Flash();
        await CreatureCmd.Damage(choiceContext, Owner, result.TotalDamage, ValueProp.Unpowered, null, null);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Enemy) await PowerCmd.Remove(this);
    }
}
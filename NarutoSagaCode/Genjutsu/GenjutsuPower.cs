using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Powers;

namespace NarutoSaga.NarutoSagaCode.Genjutsu;

/// <summary>
/// 幻术 (Genjutsu): stacks of damage reduction placed on an enemy ("single-target Block that is kept").
///  - Attack total > Genjutsu: the attack is reduced by the Genjutsu amount, then Genjutsu becomes 0.
///  - Attack total &lt;= Genjutsu: the attack is cancelled (debuffs from that move too), the enemy deals the
///    damage to itself and the caster gains 1 chakra. Genjutsu is cleared (unless Infinite Tsukuyomi).
///  - Enemy does not attack: Genjutsu is not consumed and loses 3 at the end of each round.
/// Multi-hit attacks are judged by their total damage.
/// </summary>
public sealed class GenjutsuPower : NarutoPower
{
    public const int DecayPerRound = 3;

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override string PlaceholderIcon => "illusion_power";

    /// <summary>The player who gets chakra when this enemy is trapped (last player to apply Genjutsu).</summary>
    public Player? Caster { get; set; }

    /// <summary>Mind Body Disturbance: the next fully negated attack hits another enemy instead.</summary>
    public bool RedirectNextNegatedAttack { get; set; }

    private AttackCommand? _negatedAttack;
    private decimal _negatedTotal;

    private AttackCommand? _reducedAttack;
    private decimal _reducedPerHit;
    private decimal _reductionLeft;

    public override Task BeforeAttack(AttackCommand command)
    {
        if (command.Attacker != Owner || command.TargetSide != CombatSide.Player || Amount <= 0)
            return Task.CompletedTask;

        var victim = command.GetPossibleTargets().FirstOrDefault(c => c.IsAlive && c.IsPlayer);
        if (victim == null) return Task.CompletedTask;

        var perHit = GenjutsuCmd.EstimateDamagePerHit(command, victim);
        var hits = (int)Hook.ModifyAttackHitCount(Owner.CombatState!, command, command._hitCount);
        var total = perHit * hits;
        if (total <= 0) return Task.CompletedTask;

        if (total <= Amount)
        {
            _negatedAttack = command;
            _negatedTotal = total;
        }
        else
        {
            _reducedAttack = command;
            _reducedPerHit = perHit;
            _reductionLeft = Amount;
        }
        return Task.CompletedTask;
    }

    public override int ModifyAttackHitCount(AttackCommand attack, int hitCount)
    {
        return attack == _negatedAttack ? 0 : hitCount;
    }

    /// <summary>Spreads the reduction over the hits of a partially reduced attack.</summary>
    public override decimal ModifyDamageCap(Creature? target, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (_reducedAttack == null || dealer != Owner || target is not { IsPlayer: true } || _reductionLeft <= 0)
            return decimal.MaxValue;
        return Math.Max(0m, _reducedPerHit - _reductionLeft);
    }

    public override Task BeforeDamageReceived(PlayerChoiceContext choiceContext, Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (_reducedAttack != null && dealer == Owner && target.IsPlayer)
        {
            _reductionLeft -= Math.Min(_reductionLeft, _reducedPerHit);
        }
        return Task.CompletedTask;
    }

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (command == _negatedAttack)
        {
            _negatedAttack = null;
            await GenjutsuCmd.TrapEnemy(choiceContext, this, _negatedTotal);
        }
        else if (command == _reducedAttack)
        {
            _reducedAttack = null;
            await PowerCmd.Remove(this); // The whole Genjutsu was used up absorbing the attack.
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Enemy || Owner.IsDead || Amount <= 0) return;
        await PowerCmd.ModifyAmount(choiceContext, this, -Math.Min(DecayPerRound, Amount), null, null, silent: true);
    }
}
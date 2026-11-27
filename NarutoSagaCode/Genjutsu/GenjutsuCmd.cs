using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Chakra;
using NarutoSaga.NarutoSagaCode.Core;

namespace NarutoSaga.NarutoSagaCode.Genjutsu;

/// <summary>Notified when an enemy is trapped in Genjutsu (an attack of theirs was fully negated).</summary>
public interface IGenjutsuListener
{
    Task AfterEnemyTrapped(PlayerChoiceContext ctx, Player player, Creature enemy);
}

public static class GenjutsuCmd
{
    /// <summary>Enemies whose current move was cancelled by Genjutsu; their debuffs on players are blocked.</summary>
    private static readonly HashSet<Creature> CancelledMoves = [];

    public static int Genjutsu(Creature enemy) => enemy.GetPowerAmount<GenjutsuPower>();

    public static int Dojutsu(Player player) => player.Creature.GetPowerAmount<DojutsuPower>();

    /// <summary>Apply Genjutsu to one enemy. Dojutsu adds 1 per point.</summary>
    public static async Task<GenjutsuPower?> Apply(PlayerChoiceContext ctx, Player caster, Creature target, decimal amount, CardModel? card)
    {
        if (target.IsDead || amount <= 0) return null;
        var total = amount + Dojutsu(caster);
        var power = await PowerCmd.Apply<GenjutsuPower>(ctx, target, total, caster.Creature, card);
        if (power != null) power.Caster = caster;
        return power;
    }

    /// <summary>Apply Genjutsu to every enemy. Dojutsu adds 1 per point to each enemy.</summary>
    public static async Task ApplyToAll(PlayerChoiceContext ctx, Player caster, decimal amount, CardModel? card)
    {
        var combat = caster.Creature.CombatState;
        if (combat == null) return;
        foreach (var enemy in combat.HittableEnemies.ToList())
        {
            await Apply(ctx, caster, enemy, amount, card);
        }
    }

    /// <summary>Remove all Genjutsu from an enemy and return how much it had.</summary>
    public static async Task<int> Clear(Creature enemy)
    {
        var power = enemy.GetPower<GenjutsuPower>();
        if (power == null) return 0;
        var amount = power.Amount;
        await PowerCmd.Remove(power);
        return amount;
    }

    /// <summary>Damage a single hit of a monster attack would deal to the victim after all modifiers.</summary>
    public static decimal EstimateDamagePerHit(AttackCommand command, Creature victim)
    {
        var baseDamage = command._calculatedDamageVar?.Calculate(victim) ?? command._damagePerHit;
        var runState = victim.Player?.RunState ?? IRunStateFrom(victim);
        var damage = Hook.ModifyDamage(runState, victim.CombatState, victim, command.Attacker, baseDamage,
            command.DamageProps, command.ModelSource as CardModel, command.CardPlay,
            ModifyDamageHookType.All, CardPreviewMode.None, out _);
        return Math.Max(0m, Math.Floor(damage));
    }

    private static MegaCrit.Sts2.Core.Runs.IRunState IRunStateFrom(Creature creature) =>
        MegaCrit.Sts2.Core.Runs.IRunState.GetFrom([creature]);

    /// <summary>
    /// "The enemy is trapped in Genjutsu": its attack was fully negated. It hits itself (or another enemy with
    /// Mind Body Disturbance), the caster gains 1 chakra and Genjutsu listeners trigger.
    /// </summary>
    public static async Task TrapEnemy(PlayerChoiceContext ctx, GenjutsuPower power, decimal attackTotal)
    {
        var enemy = power.Owner;
        var combat = enemy.CombatState;
        var caster = power.Caster ?? combat?.Players.FirstOrDefault();
        CancelledMoves.Add(enemy);

        Creature hitTarget = enemy;
        Creature? dealer = null;
        if (power.RedirectNextNegatedAttack && combat != null && caster != null)
        {
            power.RedirectNextNegatedAttack = false;
            var others = combat.HittableEnemies.Where(c => c != enemy && c.IsAlive).ToList();
            if (others.Count > 0)
            {
                hitTarget = caster.RunState.Rng.CombatTargets.NextItem(others)!;
                dealer = enemy;
            }
        }

        var keepGenjutsu = caster?.Creature.HasPower<InfiniteTsukuyomiPower>() ?? false;
        if (!keepGenjutsu)
        {
            await PowerCmd.Remove(power);
        }

        if (attackTotal > 0 && hitTarget.IsAlive)
        {
            await CreatureCmd.Damage(ctx, hitTarget, attackTotal, ValueProp.Unpowered, dealer, null, null);
        }

        if (caster == null || caster.Creature.IsDead) return;
        await ChakraCmd.Gain(ctx, caster, 1);
        foreach (var listener in NarutoListeners.Of<IGenjutsuListener>(caster))
        {
            await listener.AfterEnemyTrapped(ctx, caster, enemy);
        }
    }

    public static bool IsMoveCancelled(Creature enemy) => CancelledMoves.Contains(enemy);

    public static void ClearCancelledMoves() => CancelledMoves.Clear();
}
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace NarutoSaga.NarutoSagaCode.Cards.Tokens;

/// <summary>
/// 螺旋丸 (token, like the base game's Sovereign Blade): 1 cost, Retain, deal 7 (12) damage once, exhausts.
/// Made and grown by 搓 (see <see cref="NarutoSaga.NarutoSagaCode.RasenganRub.RasenganCmd"/>): each extra 搓 adds a hit.
/// Wind Release: Rasenshuriken adds damage per hit, Big Ball Rasengan makes it hit all enemies.
/// </summary>
public class Rasengan() : NarutoCard(1, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
{
    private decimal _damage = 7m;
    private decimal _hits = 1m;
    private bool _allEnemies;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Exhaust];

    /// <summary>Big Ball Rasengan turns it into an all-enemy attack.</summary>
    public override TargetType TargetType => _allEnemies ? TargetType.AllEnemies : TargetType.AnyEnemy;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7m, ValueProp.Move), new RepeatVar(1)];

    public int Hits => (int)_hits;
    public bool HitsAllEnemies => _allEnemies;

    public void AddHits(int amount)
    {
        AssertMutable();
        _hits += amount;
        DynamicVars.Repeat.BaseValue = _hits;
    }

    public void AddDamage(decimal amount)
    {
        AssertMutable();
        _damage += amount;
        DynamicVars.Damage.BaseValue = _damage;
    }

    public void MakeAllEnemies()
    {
        AssertMutable();
        _allEnemies = true;
    }

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var attack = DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).WithHitCount(DynamicVars.Repeat.IntValue);
        attack = _allEnemies ? attack.TargetingAllOpponents(CombatState!) : attack.Targeting(play.Target!);
        await attack.Execute(ctx);
    }

    protected override void OnUpgrade() => AddDamage(5m);

    protected override void AfterDowngraded()
    {
        base.AfterDowngraded();
        DynamicVars.Damage.BaseValue = _damage;
        DynamicVars.Repeat.BaseValue = _hits;
    }
}

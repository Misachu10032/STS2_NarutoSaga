using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace NarutoSaga.NarutoSagaCode.Cards.Tokens;

/// <summary>
/// 尾兽螺旋丸 (token): created by the Four Tails (Son Goku) passive the first time you reach 4 tails in a combat.
/// 1 cost, deal 10 (13) damage, Retain. Like the base game's Sovereign Blade it is never in card rewards.
/// </summary>
public class TailedBeastRasengan() : NarutoCard(1, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CommonActions.CardAttack(this, play, play.Target, DynamicVars.Damage.BaseValue, ValueProp.Move).Execute(ctx);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}

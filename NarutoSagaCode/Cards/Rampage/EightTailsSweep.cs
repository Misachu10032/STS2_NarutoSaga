using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace NarutoSaga.NarutoSagaCode.Cards.Rampage;

/// <summary>八尾·八爪横扫（八尾）：对所有敌人造成 8（11）点伤害。8 尾：打出 2 次。</summary>
public class EightTailsSweep() : NarutoCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var times = HasTails(8) ? 2 : 1;
        for (var i = 0; i < times; i++)
        {
            if (Enemies.Count == 0) return;
            await CommonActions.CardAttack(this, play).Execute(ctx);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}

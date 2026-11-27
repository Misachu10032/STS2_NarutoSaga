using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Powers;

namespace NarutoSaga.NarutoSagaCode.Cards.Rampage;
/// <summary>岚遁·励挫锁苛素（达鲁伊·云隐）：对所有敌人造成 7（9）点伤害。5 尾：再造成 1 次。尾兽化：再造成 2 次。</summary>
public class StormReleaseLaserCircus() : NarutoCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
{
    public override Shinobi Shinobi => Shinobi.Darui;
    public override IReadOnlyList<Squad> Squads => [Squad.Cloud];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var hits = InJinchurikiMode ? 3 : HasTails(5) ? 2 : 1;
        await CommonActions.CardAttack(this, play, hits).Execute(ctx);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2m);
}
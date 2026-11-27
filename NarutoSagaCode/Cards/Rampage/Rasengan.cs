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
/// <summary>螺旋丸（鸣人·第七班）：造成 10（13）点伤害；每有 1 层查克拉，伤害 +2（+3）。尾兽化：改为对所有敌人造成伤害。</summary>
public class Rasengan() : NarutoCard(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Naruto;
    public override IReadOnlyList<Squad> Squads => [Squad.Team7];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10m, ValueProp.Move), new DynamicVar("PerChakra", 2m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var damage = DynamicVars.Damage.BaseValue + DynamicVars["PerChakra"].BaseValue * CurrentChakra;
        if (InJinchurikiMode)
        {
            await DamageCmd.Attack(damage).FromCard(this, play).TargetingAllOpponents(CombatState!).Execute(ctx);
        }
        else
        {
            await CommonActions.CardAttack(this, play, play.Target, damage, ValueProp.Move).Execute(ctx);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
        DynamicVars["PerChakra"].UpgradeValueBy(1m);
    }
}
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
/// <summary>尸鬼封尽（四代目·火影）：失去 10 生命；对一名敌人造成其当前生命 30%（40%）的伤害。尾兽化：改为其最大生命 30%（40%）。消耗。</summary>
public class ReaperDeathSeal() : NarutoCard(3, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Minato;
    public override IReadOnlyList<Squad> Squads => [Squad.Hokage];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new HpLossVar(10m), new DynamicVar("Percent", 30m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var useMaxHp = InJinchurikiMode;
        var percent = DynamicVars["Percent"].BaseValue;
        await LoseHp(ctx, DynamicVars.HpLoss.BaseValue, play);
        if (play.Target is not { IsAlive: true } target) return;
        var hp = useMaxHp ? target.MaxHp : target.CurrentHp;
        var damage = Math.Floor(hp * percent / 100m);
        if (damage > 0)
            await CreatureCmd.Damage(ctx, target, damage, ValueProp.Unpowered | ValueProp.Move, Owner.Creature, this, play);
    }

    protected override void OnUpgrade() => DynamicVars["Percent"].UpgradeValueBy(10m);
}

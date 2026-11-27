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
/// <summary>死司凭血（飞段·晓）：你和它各失去 1 生命；本回合它也会承受它自己造成的伤害。6 尾：改为对所有敌人生效。</summary>
public class JashinRitual() : NarutoCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Hidan;
    public override IReadOnlyList<Squad> Squads => [Squad.Akatsuki];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new HpLossVar(1m), new DynamicVar("EnemyHpLoss", 1m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<JashinCursePower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var targets = HasTails(6) ? Enemies : play.Target is { } t ? [t] : [];
        await LoseHp(ctx, DynamicVars.HpLoss.BaseValue, play);
        foreach (var target in targets)
        {
            if (target.IsDead) continue;
            await CreatureCmd.Damage(ctx, target, DynamicVars["EnemyHpLoss"].BaseValue,
                ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, Owner.Creature, this, play);
            if (target.IsAlive) await PowerCmd.Apply<JashinCursePower>(ctx, target, 1m, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade() => DynamicVars["EnemyHpLoss"].UpgradeValueBy(2m);
}
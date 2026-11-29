using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Powers;

namespace NarutoSaga.NarutoSagaCode.Cards.Genjutsu;

/// <summary>死司凭血（飞段·晓）：所有人失去 1 生命。获得 3（5）格挡。你这回合拥有反伤。</summary>
public class JashinRitual() : NarutoCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.AllEnemies)
{
    public override Shinobi Shinobi => Shinobi.Hidan;
    public override IReadOnlyList<Squad> Squads => [Squad.Akatsuki];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new HpLossVar(1m), new BlockVar(3m, ValueProp.Move)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<JashinCursePower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var hpLoss = DynamicVars.HpLoss.BaseValue;
        await LoseHp(ctx, hpLoss, play);
        foreach (var enemy in Enemies)
        {
            if (enemy.IsAlive)
                await CreatureCmd.Damage(ctx, enemy, hpLoss, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, Owner.Creature, this, play);
        }
        await CommonActions.CardBlock(this, play);
        await PowerCmd.Apply<JashinCursePower>(ctx, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2m);
}
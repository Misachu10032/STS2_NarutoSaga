using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Genjutsu;
using NarutoSaga.NarutoSagaCode.Powers;

namespace NarutoSaga.NarutoSagaCode.Cards.Genjutsu;
/// <summary>白眼·透视（雏田·第八班）：移除敌人身上的全部格挡和人工制品，并施加 2（3）易伤。消耗。</summary>
public class ByakuganInsight() : NarutoCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Hinata;
    public override IReadOnlyList<Squad> Squads => [Squad.Team8];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<VulnerablePower>(2m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<ArtifactPower>(), HoverTipFactory.FromPower<VulnerablePower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (play.Target is not { IsAlive: true } target) return;
        if (target.Block > 0) await CreatureCmd.LoseBlock(ctx, target, target.Block, Owner.Creature);
        await PowerCmd.Remove<ArtifactPower>(target);
        await CommonActions.Apply<VulnerablePower>(ctx, target, this);
    }

    protected override void OnUpgrade() => DynamicVars.Vulnerable.UpgradeValueBy(1m);
}
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace NarutoSaga.NarutoSagaCode.Cards.Tokens;

/// <summary>酸泡（衍生牌）：对敌人施加 1（2）易伤和 1（2）虚弱，移除它的全部格挡，抽 1 张牌。消耗。</summary>
public class AcidBubble() : NarutoCard(0, CardType.Skill, CardRarity.Token, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<VulnerablePower>(1m), new PowerVar<WeakPower>(1m), new CardsVar(1)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<VulnerablePower>(), HoverTipFactory.FromPower<WeakPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (play.Target is { IsAlive: true } target)
        {
            await CommonActions.Apply<VulnerablePower>(ctx, target, this);
            await CommonActions.Apply<WeakPower>(ctx, target, this);
            if (target.Block > 0) await CreatureCmd.LoseBlock(ctx, target, target.Block, Owner.Creature);
        }
        await CommonActions.Draw(this, ctx);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Vulnerable.UpgradeValueBy(1m);
        DynamicVars.Weak.UpgradeValueBy(1m);
    }
}

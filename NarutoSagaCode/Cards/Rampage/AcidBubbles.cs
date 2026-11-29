using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using NarutoSaga.NarutoSagaCode.Cards.Tokens;

namespace NarutoSaga.NarutoSagaCode.Cards.Rampage;

/// <summary>泡遁·酸泡（六尾）：把 2 张「酸泡」（升级：升级过的酸泡）洗入你的抽牌堆。6 尾：改为直接加入手牌。消耗。</summary>
public class AcidBubbles() : NarutoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromCard<AcidBubble>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (CombatState is not { } combatState) return;
        var toHand = HasTails(6);
        for (var i = 0; i < DynamicVars.Cards.IntValue; i++)
        {
            var bubble = combatState.CreateCard<AcidBubble>(Owner);
            if (IsUpgraded) CardCmd.Upgrade(bubble);
            if (toHand)
                await CardPileCmd.AddGeneratedCardToCombat(bubble, PileType.Hand, Owner);
            else
                await CardPileCmd.AddGeneratedCardToCombat(bubble, PileType.Draw, Owner, CardPilePosition.Random);
        }
    }

    protected override void OnUpgrade() { }
}

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Cards.Tokens;

namespace NarutoSaga.NarutoSagaCode.Cards.Bond;

/// <summary>忍具补给（天天·凯班）：将 2 张手里剑（升级：升级过的手里剑）加入手牌。</summary>
public class Shuriken() : NarutoCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Tenten;
    public override IReadOnlyList<Squad> Squads => [Squad.TeamGuy];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromCard<ShurikenToken>(IsUpgraded)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (CombatState is not { } combatState) return;
        for (var i = 0; i < DynamicVars.Cards.IntValue; i++)
        {
            var shuriken = combatState.CreateCard<ShurikenToken>(Owner);
            if (IsUpgraded) CardCmd.Upgrade(shuriken);
            await CardPileCmd.AddGeneratedCardToCombat(shuriken, PileType.Hand, Owner);
        }
    }

    protected override void OnUpgrade() { }
}

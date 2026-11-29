using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Cards.Genjutsu;
using NarutoSaga.NarutoSagaCode.Cards.Rampage;

namespace NarutoSaga.NarutoSagaCode.Cards.Basic;

/// <summary>尾兽共鸣：将一张随机尾兽牌加入手牌，它本回合费用为 0。消耗。（升级：改为加入一张升级过的尾兽牌）</summary>
public class TailedBeastResonance() : NarutoCard(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Protagonist;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    /// <summary>The tailed beast cards (One to Nine Tails). The Ancient Tailed Beast Bomb is not included.</summary>
    public static readonly Type[] TailedBeastCards =
    [
        typeof(SandShield), typeof(CatClaw), typeof(IsobuShell), typeof(LavaReleaseRedDragon), typeof(SteamArmor),
        typeof(AcidBubbles), typeof(ChomeiScalePowder), typeof(EightTailsSweep), typeof(ChakraCloak),
    ];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (CombatState is not { } combatState) return;
        var type = Owner.RunState.Rng.CombatCardGeneration.NextItem(TailedBeastCards)!;
        var card = combatState.CreateCard(ModelDb.GetById<CardModel>(ModelDb.GetId(type)), Owner);
        if (IsUpgraded && card.IsUpgradable) CardCmd.Upgrade(card);
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
        card.SetToFreeThisTurn();
    }
}

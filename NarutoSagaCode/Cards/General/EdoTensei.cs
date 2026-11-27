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

namespace NarutoSaga.NarutoSagaCode.Cards.General;
/// <summary>秽土转生（大蛇丸·音隐/三忍）：从消耗牌堆选择 1（2）张牌加入手牌，其本回合费用为 0。消耗。</summary>
public class EdoTensei() : NarutoCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Orochimaru;
    public override IReadOnlyList<Squad> Squads => [Squad.Sound, Squad.Sannin];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var state = Owner.PlayerCombatState!;
        var count = Math.Min(DynamicVars.Cards.IntValue, state.ExhaustPile.Cards.Count);
        count = Math.Min(count, CardPile.MaxCardsInHand - state.Hand.Cards.Count);
        if (count <= 0) return;

        var prefs = new CardSelectorPrefs(new LocString("card_selection", "NARUTOSAGA-EDO_TENSEI_SELECT"), count);
        var chosen = await CardSelectCmd.FromCombatPile(ctx, state.ExhaustPile, Owner, prefs);
        foreach (var card in chosen.ToList())
        {
            await CardPileCmd.Add(card, PileType.Hand);
            card.SetToFreeThisTurn();
        }
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1m);
}
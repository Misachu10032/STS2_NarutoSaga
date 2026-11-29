using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Chakra;
using NarutoSaga.NarutoSagaCode.Powers;

namespace NarutoSaga.NarutoSagaCode.Cards.Bond;
/// <summary>将棋布局（鹿丸·第十班）：本回合由羁绊加入手牌的牌获得「保留」；下回合多抽 1 张牌并获得 1（2）能量。</summary>
public class ShogiFormation() : NarutoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Shikamaru;
    public override IReadOnlyList<Squad> Squads => [Squad.Team10];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1), new EnergyVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PowerCmd.Apply<ShogiFormationPower>(ctx, Owner.Creature, 1m, Owner.Creature, this);
        foreach (var card in BondCombatState.Of(Owner).BroughtThisTurn.Where(c => c.Pile?.Type == PileType.Hand).ToList())
        {
            CardCmd.ApplySingleTurnRetain(card);
        }
        await PowerCmd.Apply<DrawCardsNextTurnPower>(ctx, Owner.Creature, DynamicVars.Cards.BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<EnergyNextTurnPower>(ctx, Owner.Creature, DynamicVars.Energy.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars.Energy.UpgradeValueBy(1m);
}
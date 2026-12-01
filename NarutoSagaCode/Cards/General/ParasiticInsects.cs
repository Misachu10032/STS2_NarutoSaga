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
/// <summary>寄坏虫（志乃·第八班）：使一名敌人本回合失去 4（6）力量，你获得 1 查克拉。消耗。</summary>
public class ParasiticInsects() : NarutoCard(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Shino;
    public override IReadOnlyList<Squad> Squads => [Squad.Team8];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("StrengthLoss", 4m), new DynamicVar("Chakra", 1m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (play.Target is { IsAlive: true } target)
            await PowerCmd.Apply<ParasiticInsectsPower>(ctx, target, DynamicVars["StrengthLoss"].BaseValue, Owner.Creature, this);
        await GainChakra(ctx, DynamicVars["Chakra"].IntValue);
    }

    protected override void OnUpgrade() => DynamicVars["StrengthLoss"].UpgradeValueBy(2m);
}
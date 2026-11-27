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
/// <summary>通灵·蛤蟆文太（自来也·三忍）：获得 15（20）格挡；接下来 2 个回合开始时各获得 1 能量。消耗。</summary>
public class SummoningGamabunta() : NarutoCard(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Jiraiya;
    public override IReadOnlyList<Squad> Squads => [Squad.Sannin];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(15m, ValueProp.Move), new PowerVar<GamabuntaPower>(2m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
        await CommonActions.ApplySelf<GamabuntaPower>(ctx, this);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(5m);
}
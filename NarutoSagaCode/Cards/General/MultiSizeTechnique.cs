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
using StretchPower = NarutoSaga.NarutoSagaCode.Powers.StretchPower; // The game also has a StretchPower.

namespace NarutoSaga.NarutoSagaCode.Cards.General;
/// <summary>倍化之术（丁次·第十班）：获得 7（9）格挡和 3（4）拉伸。</summary>
public class MultiSizeTechnique() : NarutoCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Choji;
    public override IReadOnlyList<Squad> Squads => [Squad.Team10];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(7m, ValueProp.Move), new PowerVar<StretchPower>(3m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<StretchPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
        await CommonActions.ApplySelf<StretchPower>(ctx, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(2m);
        DynamicVars.Power<StretchPower>().UpgradeValueBy(1m);
    }
}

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
/// <summary>八卦掌回天（宁次·凯班）：消耗 1 查克拉。获得 16（20）格挡；本回合受到攻击时对攻击者造成 4（6）点伤害。</summary>
public class EightTrigramsRotation() : NarutoCard(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Neji;
    public override IReadOnlyList<Squad> Squads => [Squad.TeamGuy];

    protected override int ChakraCost => 1;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("ChakraCost", 1m), new BlockVar(16m, ValueProp.Move), new PowerVar<FlameBarrierPower>(4m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (!await SpendChakraCost(ctx)) return;
        await CommonActions.CardBlock(this, play);
        await CommonActions.ApplySelf<FlameBarrierPower>(ctx, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(4m);
        DynamicVars.Power<FlameBarrierPower>().UpgradeValueBy(2m);
    }
}
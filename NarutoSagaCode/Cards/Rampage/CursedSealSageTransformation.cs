using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Powers;

namespace NarutoSaga.NarutoSagaCode.Cards.Rampage;
/// <summary>咒印·仙人化（重吾·鹰小队）：回合开始时失去 2 生命，获得 1（2）力量和 1 查克拉。3 尾：改为获得 2 查克拉。</summary>
public class CursedSealSageTransformation() : NarutoCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Jugo;
    public override IReadOnlyList<Squad> Squads => [Squad.Taka];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<SageTransformationPower>(1m), new HpLossVar(SageTransformationPower.HpLoss)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CommonActions.ApplySelf<SageTransformationPower>(ctx, this);
    }

    protected override void OnUpgrade() => DynamicVars.Power<SageTransformationPower>().UpgradeValueBy(1m);
}
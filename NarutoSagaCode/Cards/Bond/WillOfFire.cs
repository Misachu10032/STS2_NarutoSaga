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
/// <summary>火之意志（三代目·火影）：每当一个羁绊触发，获得 3（5）格挡。</summary>
public class WillOfFire() : NarutoCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Hiruzen;
    public override IReadOnlyList<Squad> Squads => [Squad.Hokage];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<WillOfFirePower>(3m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play) => await CommonActions.ApplySelf<WillOfFirePower>(ctx, this);

    protected override void OnUpgrade() => DynamicVars.Power<WillOfFirePower>().UpgradeValueBy(2m);
}
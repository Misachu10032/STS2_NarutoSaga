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
/// <summary>羁绊之力（主角）：本回合每触发过 1 次羁绊，费用 -1。由羁绊加入手牌或自动打出的牌，伤害、格挡和回血 +50%（+75%）。</summary>
public class PowerOfBonds() : NarutoCard(3, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Protagonist;

    protected override int CombatCostReduction => BondCombatState.Of(Owner).TriggersThisTurn;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<PowerOfBondsPower>(50m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play) => await CommonActions.ApplySelf<PowerOfBondsPower>(ctx, this);

    protected override void OnUpgrade() => DynamicVars.Power<PowerOfBondsPower>().UpgradeValueBy(25m);
}
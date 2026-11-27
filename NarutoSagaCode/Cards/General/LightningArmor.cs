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
/// <summary>雷遁之铠（四代雷影·云隐）：回合开始时获得 4（6）格挡并抽 1 张牌。</summary>
public class LightningArmor() : NarutoCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Raikage;
    public override IReadOnlyList<Squad> Squads => [Squad.Cloud];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<LightningArmorPower>(4m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play) => await CommonActions.ApplySelf<LightningArmorPower>(ctx, this);

    protected override void OnUpgrade() => DynamicVars.Power<LightningArmorPower>().UpgradeValueBy(2m);
}
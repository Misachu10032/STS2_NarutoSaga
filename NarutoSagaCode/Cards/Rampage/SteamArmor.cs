using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using BaseLib.Extensions;
using NarutoSaga.NarutoSagaCode.Powers;

namespace NarutoSaga.NarutoSagaCode.Cards.Rampage;

/// <summary>沸遁·蒸汽铠（五尾）：获得 3（5）层荆棘。5 尾：回合开始时获得 5 格挡。</summary>
public class SteamArmor() : NarutoCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<ThornsPower>(3m), new PowerVar<SteamArmorPower>(5m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<ThornsPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CommonActions.ApplySelf<ThornsPower>(ctx, this);
        await CommonActions.ApplySelf<SteamArmorPower>(ctx, this);
    }

    protected override void OnUpgrade() => DynamicVars.Power<ThornsPower>().UpgradeValueBy(2m);
}

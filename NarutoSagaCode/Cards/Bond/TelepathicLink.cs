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
/// <summary>感知传心术（井野·第十班）：每当一个羁绊触发，抽 1 张牌（升级：固有）。</summary>
public class TelepathicLink() : NarutoCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Ino;
    public override IReadOnlyList<Squad> Squads => [Squad.Team10];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<TelepathicLinkPower>(1m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [new HoverTip(BondLoc.TipTitle, new MegaCrit.Sts2.Core.Localization.LocString("static_hover_tips", "NARUTOSAGA-BOND.description"))];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play) => await CommonActions.ApplySelf<TelepathicLinkPower>(ctx, this);

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
}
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

namespace NarutoSaga.NarutoSagaCode.Cards.Genjutsu;
/// <summary>轮回眼·洞察（长门·晓）：抽 1 张牌，获得 1（2）瞳力。若你的查克拉大于 7，多抽 1 张牌。</summary>
public class RinneganInsight() : NarutoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Nagato;
    public override IReadOnlyList<Squad> Squads => [Squad.Akatsuki];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1), new PowerVar<DojutsuPower>(1m), new DynamicVar("ChakraOver", 7m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<DojutsuPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var cards = DynamicVars.Cards.BaseValue + (CurrentChakra > DynamicVars["ChakraOver"].IntValue ? 1m : 0m);
        await CardPileCmd.Draw(ctx, cards, Owner);
        await CommonActions.ApplySelf<DojutsuPower>(ctx, this);
    }

    protected override void OnUpgrade() => DynamicVars.Power<DojutsuPower>().UpgradeValueBy(1m);
}

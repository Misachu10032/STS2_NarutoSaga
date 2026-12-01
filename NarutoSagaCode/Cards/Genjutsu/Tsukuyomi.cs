using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Genjutsu;
using NarutoSaga.NarutoSagaCode.Powers;

namespace NarutoSaga.NarutoSagaCode.Cards.Genjutsu;
/// <summary>月读（鼬·晓）：消耗 2 查克拉：先获得 2 瞳力，然后施加 10（14）幻术。每 2 点瞳力，费用 -1。消耗。</summary>
public class Tsukuyomi() : NarutoCard(3, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Itachi;
    public override IReadOnlyList<Squad> Squads => [Squad.Akatsuki];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override int ChakraCost => 2;
    protected override int CombatCostReduction => Dojutsu / 2;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("ChakraCost", 2m), new DynamicVar("Genjutsu", 10m), new PowerVar<DojutsuPower>(2m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<GenjutsuPower>(), HoverTipFactory.FromPower<DojutsuPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (!await SpendChakraCost(ctx)) return;
        await CommonActions.ApplySelf<DojutsuPower>(ctx, this); // Dojutsu first, so this Genjutsu already benefits
        if (play.Target is { IsAlive: true } target) await ApplyGenjutsu(ctx, target, DynamicVars["Genjutsu"].BaseValue);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
        DynamicVars["Genjutsu"].UpgradeValueBy(4m);
    }
}
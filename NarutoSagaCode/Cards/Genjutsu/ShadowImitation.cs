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
/// <summary>
/// 影子模仿术（鹿丸·第十班）：消耗 1 查克拉，施加 1（2）虚弱，目标本回合失去 3 力量，再施加 2（4）幻术。消耗。
/// Took over Shadow Neck Bind's temporary Strength loss; Shadow Neck Bind is out for now.
/// </summary>
public class ShadowImitation() : NarutoCard(0, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Shikamaru;
    public override IReadOnlyList<Squad> Squads => [Squad.Team10];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override int ChakraCost => 1;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ChakraCost", 1m),
        new PowerVar<WeakPower>(1m),
        new DynamicVar("StrengthLoss", 3m),
        new DynamicVar("Genjutsu", 2m),
    ];

    protected override IEnumerable<IHoverTip> CardHoverTips =>
    [
        HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromPower<GenjutsuPower>(),
    ];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (play.Target is not { IsAlive: true } target) return;
        if (!await SpendChakraCost(ctx)) return;
        await CommonActions.Apply<WeakPower>(ctx, target, this);
        if (target.IsAlive)
            await PowerCmd.Apply<ShadowImitationPower>(ctx, target, DynamicVars["StrengthLoss"].BaseValue, Owner.Creature, this);
        if (target.IsAlive)
            await ApplyGenjutsu(ctx, target, DynamicVars["Genjutsu"].BaseValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Weak.UpgradeValueBy(1m);
        DynamicVars["Genjutsu"].UpgradeValueBy(2m);
    }
}

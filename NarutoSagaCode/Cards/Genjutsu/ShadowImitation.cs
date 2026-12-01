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
/// <summary>影子模仿术（鹿丸·第十班）：施加 1（2）虚弱；若目标意图为攻击，再施加 3 幻术。消耗。</summary>
public class ShadowImitation() : NarutoCard(0, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Shikamaru;
    public override IReadOnlyList<Squad> Squads => [Squad.Team10];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<WeakPower>(1m), new DynamicVar("Genjutsu", 3m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromPower<GenjutsuPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (play.Target is not { IsAlive: true } target) return;
        var intendsToAttack = target.Monster?.IntendsToAttack ?? false;
        await CommonActions.Apply<WeakPower>(ctx, target, this);
        if (intendsToAttack) await ApplyGenjutsu(ctx, target, DynamicVars["Genjutsu"].BaseValue);
    }

    protected override void OnUpgrade() => DynamicVars.Weak.UpgradeValueBy(1m);
}
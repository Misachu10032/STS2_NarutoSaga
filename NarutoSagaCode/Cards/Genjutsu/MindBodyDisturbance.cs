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
/// <summary>心乱身之术（井野·第十班）：施加 7（10）幻术；本回合你不能再打出攻击牌（心乱）。</summary>
public class MindBodyDisturbance() : NarutoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Ino;
    public override IReadOnlyList<Squad> Squads => [Squad.Team10];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Genjutsu", 7m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<GenjutsuPower>(), HoverTipFactory.FromPower<MindDisturbedPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (play.Target is { IsAlive: true } target) await ApplyGenjutsu(ctx, target, DynamicVars["Genjutsu"].BaseValue);
        await PowerCmd.Apply<MindDisturbedPower>(ctx, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["Genjutsu"].UpgradeValueBy(3m);
}
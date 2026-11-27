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
/// <summary>魔笛·梦幻音锁（多由也·音隐）：对所有敌人施加 5（8）幻术 2 次。</summary>
public class DemonFluteDreamSound() : NarutoCard(2, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
{
    public override Shinobi Shinobi => Shinobi.Tayuya;
    public override IReadOnlyList<Squad> Squads => [Squad.Sound];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Genjutsu", 5m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<GenjutsuPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await ApplyGenjutsuToAll(ctx, DynamicVars["Genjutsu"].BaseValue);
        await ApplyGenjutsuToAll(ctx, DynamicVars["Genjutsu"].BaseValue);
    }

    protected override void OnUpgrade() => DynamicVars["Genjutsu"].UpgradeValueBy(3m);
}
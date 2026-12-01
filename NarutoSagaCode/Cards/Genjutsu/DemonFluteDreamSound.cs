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
/// <summary>魔笛·梦幻音锁（多由也·音隐）：对指定敌人施加 4 幻术 X（X+1）次。</summary>
public class DemonFluteDreamSound() : NarutoCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Tayuya;
    public override IReadOnlyList<Squad> Squads => [Squad.Sound];
    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Genjutsu", 4m), new DynamicVar("ExtraTimes", 0m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<GenjutsuPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var times = XValue(play) + DynamicVars["ExtraTimes"].IntValue;
        for (var i = 0; i < times; i++)
        {
            if (play.Target is not { IsAlive: true } target) return;
            await ApplyGenjutsu(ctx, target, DynamicVars["Genjutsu"].BaseValue);
        }
    }

    protected override void OnUpgrade() => DynamicVars["ExtraTimes"].UpgradeValueBy(1m);
}

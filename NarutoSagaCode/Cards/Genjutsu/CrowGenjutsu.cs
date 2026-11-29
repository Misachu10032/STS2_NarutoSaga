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
/// <summary>乌鸦幻术（鼬·晓）：消耗 1 查克拉，对所有敌人施加 4（6）幻术。</summary>
public class CrowGenjutsu() : NarutoCard(1, CardType.Skill, CardRarity.Common, TargetType.AllEnemies)
{
    public override Shinobi Shinobi => Shinobi.Itachi;
    public override IReadOnlyList<Squad> Squads => [Squad.Akatsuki];

    protected override int ChakraCost => 1;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("ChakraCost", 1m), new DynamicVar("Genjutsu", 4m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<GenjutsuPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (!await SpendChakraCost(ctx)) return;
        await ApplyGenjutsuToAll(ctx, DynamicVars["Genjutsu"].BaseValue);
    }

    protected override void OnUpgrade() => DynamicVars["Genjutsu"].UpgradeValueBy(2m);
}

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
/// <summary>乌鸦幻术（鼬·晓）：对所有敌人施加 2（3）幻术。</summary>
public class CrowGenjutsu() : NarutoCard(0, CardType.Skill, CardRarity.Common, TargetType.AllEnemies)
{
    public override Shinobi Shinobi => Shinobi.Itachi;
    public override IReadOnlyList<Squad> Squads => [Squad.Akatsuki];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Genjutsu", 2m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<GenjutsuPower>()];

    protected override Task OnPlay(PlayerChoiceContext ctx, CardPlay play) => ApplyGenjutsuToAll(ctx, DynamicVars["Genjutsu"].BaseValue);

    protected override void OnUpgrade() => DynamicVars["Genjutsu"].UpgradeValueBy(1m);
}
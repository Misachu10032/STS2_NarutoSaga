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
/// <summary>天照（原名幻术·反噬；鼬·晓）：造成目标幻术层数 ×2（×3）的伤害（不消耗幻术）。</summary>
public class GenjutsuReversal() : NarutoCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Itachi;
    public override IReadOnlyList<Squad> Squads => [Squad.Akatsuki];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Multiplier", 2m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<GenjutsuPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (play.Target is not { IsAlive: true } target) return;
        var stacks = target.GetPower<GenjutsuPower>()?.Amount ?? 0m;
        if (stacks <= 0) return;
        await CommonActions.CardAttack(this, play, target, stacks * DynamicVars["Multiplier"].BaseValue, ValueProp.Move).Execute(ctx);
    }

    protected override void OnUpgrade() => DynamicVars["Multiplier"].UpgradeValueBy(1m);
}
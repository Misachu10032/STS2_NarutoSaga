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
/// <summary>无限月读（宇智波斑·晓，先古）：消耗 6（4）查克拉：获得 3 瞳力；此后幻术完全抵消攻击后不再清零，只在每回合结束时 -3。</summary>
public class InfiniteTsukuyomi() : NarutoCard(2, CardType.Power, CardRarity.Ancient, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Madara;
    public override IReadOnlyList<Squad> Squads => [Squad.Akatsuki];

    protected override int ChakraCost => DynamicVars["ChakraCost"].IntValue;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("ChakraCost", 6m), new PowerVar<DojutsuPower>(3m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<DojutsuPower>(), HoverTipFactory.FromPower<InfiniteTsukuyomiPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (!await SpendChakraCost(ctx)) return;
        await CommonActions.ApplySelf<DojutsuPower>(ctx, this);
        await PowerCmd.Apply<InfiniteTsukuyomiPower>(ctx, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["ChakraCost"].UpgradeValueBy(-2m);
}
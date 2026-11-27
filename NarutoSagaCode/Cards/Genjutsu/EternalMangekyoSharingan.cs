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
/// <summary>永恒万花筒写轮眼（佐助·第七班）：获得 2（3）瞳力；每当敌人陷入幻术，抽 1 张牌并获得 1 能量。</summary>
public class EternalMangekyoSharingan() : NarutoCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Sasuke;
    public override IReadOnlyList<Squad> Squads => [Squad.Team7];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<DojutsuPower>(2m), new PowerVar<EternalMangekyoPower>(1m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<DojutsuPower>(), HoverTipFactory.FromPower<GenjutsuPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CommonActions.ApplySelf<DojutsuPower>(ctx, this);
        await CommonActions.ApplySelf<EternalMangekyoPower>(ctx, this);
    }

    protected override void OnUpgrade() => DynamicVars.Power<DojutsuPower>().UpgradeValueBy(1m);
}
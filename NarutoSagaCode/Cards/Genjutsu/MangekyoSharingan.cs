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
/// <summary>万花筒写轮眼（佐助·第七班）：失去 3 生命，获得 1（2）瞳力，施加 6（9）幻术 2 次。</summary>
public class MangekyoSharingan() : NarutoCard(2, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Sasuke;
    public override IReadOnlyList<Squad> Squads => [Squad.Team7];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new HpLossVar(3m), new PowerVar<DojutsuPower>(1m), new DynamicVar("Genjutsu", 6m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<GenjutsuPower>(), HoverTipFactory.FromPower<DojutsuPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await LoseHp(ctx, DynamicVars.HpLoss.BaseValue, play);
        await CommonActions.ApplySelf<DojutsuPower>(ctx, this);
        for (var i = 0; i < 2; i++)
        {
            if (play.Target is { IsAlive: true } target) await ApplyGenjutsu(ctx, target, DynamicVars["Genjutsu"].BaseValue);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Power<DojutsuPower>().UpgradeValueBy(1m);
        DynamicVars["Genjutsu"].UpgradeValueBy(3m);
    }
}
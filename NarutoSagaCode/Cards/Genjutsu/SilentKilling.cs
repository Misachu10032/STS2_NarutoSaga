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
/// <summary>无声杀人术（再不斩·雾隐叛忍）：造成 18（24）点伤害；若目标有幻术，伤害翻倍，幻术清零。</summary>
public class SilentKilling() : NarutoCard(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Zabuza;
    public override IReadOnlyList<Squad> Squads => [Squad.MistRogue];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(18m, ValueProp.Move)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<GenjutsuPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (play.Target is not { IsAlive: true } target) return;
        var hasGenjutsu = GenjutsuCmd.Genjutsu(target) > 0;
        var damage = DynamicVars.Damage.BaseValue * (hasGenjutsu ? 2 : 1);
        await CommonActions.CardAttack(this, play, target, damage, ValueProp.Move).Execute(ctx);
        if (hasGenjutsu && target.IsAlive) await GenjutsuCmd.Clear(target);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(6m);
}
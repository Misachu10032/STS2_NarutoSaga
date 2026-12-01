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
/// <summary>雾隐之术（再不斩·雾隐叛忍）：对所有敌人施加 2（3）幻术；下一张攻击牌伤害 +5。</summary>
public class HiddenMist() : NarutoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AllEnemies)
{
    public override Shinobi Shinobi => Shinobi.Zabuza;
    public override IReadOnlyList<Squad> Squads => [Squad.MistRogue];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Genjutsu", 2m), new PowerVar<VigorPower>(5m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<GenjutsuPower>(), HoverTipFactory.FromPower<VigorPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await ApplyGenjutsuToAll(ctx, DynamicVars["Genjutsu"].BaseValue);
        await CommonActions.ApplySelf<VigorPower>(ctx, this);
    }

    protected override void OnUpgrade() => DynamicVars["Genjutsu"].UpgradeValueBy(1m);
}
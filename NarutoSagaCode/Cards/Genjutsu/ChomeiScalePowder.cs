using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using NarutoSaga.NarutoSagaCode.Genjutsu;

namespace NarutoSaga.NarutoSagaCode.Cards.Genjutsu;

/// <summary>重明·鳞粉隐遁（七尾）：消耗 1 查克拉：对所有敌人施加 4（6）幻术 2 次。7 尾：对所有敌人施加 2 虚弱。</summary>
public class ChomeiScalePowder() : NarutoCard(2, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
{
    protected override int ChakraCost => 1;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("ChakraCost", 1m), new DynamicVar("Genjutsu", 4m), new PowerVar<WeakPower>(2m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<GenjutsuPower>(), HoverTipFactory.FromPower<WeakPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var sevenTails = HasTails(7);
        if (!await SpendChakraCost(ctx)) return;
        await ApplyGenjutsuToAll(ctx, DynamicVars["Genjutsu"].BaseValue);
        await ApplyGenjutsuToAll(ctx, DynamicVars["Genjutsu"].BaseValue);
        if (sevenTails) await CommonActions.Apply<WeakPower>(ctx, Enemies, this);
    }

    protected override void OnUpgrade() => DynamicVars["Genjutsu"].UpgradeValueBy(2m);
}

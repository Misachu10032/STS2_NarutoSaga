using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Genjutsu;
using NarutoSaga.NarutoSagaCode.Powers;

namespace NarutoSaga.NarutoSagaCode.Cards.General;
/// <summary>起爆黏土·捏塑（迪达拉·晓）：抽 3 张牌，弃 1 张；弃掉的若是攻击牌，对所有敌人造成 6（9）点伤害。</summary>
public class ExplosiveClayShaping() : NarutoCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Deidara;
    public override IReadOnlyList<Squad> Squads => [Squad.Akatsuki];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3), new DamageVar(6m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CommonActions.Draw(this, ctx);
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, 1);
        var chosen = (await CardSelectCmd.FromHandForDiscard(ctx, Owner, prefs, null, this)).FirstOrDefault();
        if (chosen == null) return;
        var wasAttack = chosen.Type == CardType.Attack;
        await CardCmd.Discard(ctx, chosen);
        if (wasAttack && Enemies.Count > 0)
            await CreatureCmd.Damage(ctx, Enemies, DynamicVars.Damage.BaseValue, ValueProp.Move, Owner.Creature, this, play);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3m);
}
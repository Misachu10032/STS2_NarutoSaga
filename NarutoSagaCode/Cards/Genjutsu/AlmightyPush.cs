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
/// <summary>神罗天征（长门·晓）：对所有敌人施加 10（15）幻术，然后目标每有 1 层幻术，对其造成 2 点伤害。消耗。</summary>
public class AlmightyPush() : NarutoCard(3, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
{
    public override Shinobi Shinobi => Shinobi.Nagato;
    public override IReadOnlyList<Squad> Squads => [Squad.Akatsuki];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Genjutsu", 10m), new DynamicVar("PerStack", 2m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<GenjutsuPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await ApplyGenjutsuToAll(ctx, DynamicVars["Genjutsu"].BaseValue);
        foreach (var enemy in Enemies)
        {
            var damage = GenjutsuCmd.Genjutsu(enemy) * DynamicVars["PerStack"].BaseValue;
            if (damage > 0 && enemy.IsAlive)
                await CreatureCmd.Damage(ctx, enemy, damage, ValueProp.Move, Owner.Creature, this, play);
        }
    }

    protected override void OnUpgrade() => DynamicVars["Genjutsu"].UpgradeValueBy(5m);
}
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
/// <summary>伊邪那美（鼬·晓）：对每名敌人施加等同于其本回合意图攻击总伤害的幻术。消耗。</summary>
public class Izanami() : NarutoCard(3, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
{
    public override Shinobi Shinobi => Shinobi.Itachi;
    public override IReadOnlyList<Squad> Squads => [Squad.Akatsuki];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<GenjutsuPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var players = CombatState!.PlayerCreatures.ToList();
        foreach (var enemy in Enemies)
        {
            var intents = enemy.Monster?.NextMove.Intents ?? [];
            var total = intents.OfType<AttackIntent>().Sum(i => i.GetTotalDamage(players, enemy));
            if (total > 0) await ApplyGenjutsu(ctx, enemy, total);
        }
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
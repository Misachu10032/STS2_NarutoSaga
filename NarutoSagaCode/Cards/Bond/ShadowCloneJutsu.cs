using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Chakra;
using NarutoSaga.NarutoSagaCode.Powers;

namespace NarutoSaga.NarutoSagaCode.Cards.Bond;
/// <summary>影分身之术（鸣人·第七班）：本回合你打出的下一张攻击牌或技能牌打出 2 次。消耗（升级后不消耗）。</summary>
public class ShadowCloneJutsu() : NarutoCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Naruto;
    public override IReadOnlyList<Squad> Squads => [Squad.Team7];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play) =>
        await PowerCmd.Apply<ShadowClonePower>(ctx, Owner.Creature, 1m, Owner.Creature, this);

    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Exhaust);
}

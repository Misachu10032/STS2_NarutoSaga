using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Powers;

namespace NarutoSaga.NarutoSagaCode.Cards.Rampage;
/// <summary>咒印（大蛇丸·音隐/三忍）：每当你失去生命，获得 1 查克拉，每回合最多 2 次。尾兽化：每次失去生命改为获得 1 力量。（升级：固有）</summary>
public class CursedSeal() : NarutoCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Orochimaru;
    public override IReadOnlyList<Squad> Squads => [Squad.Sound, Squad.Sannin];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<CursedSealPower>(2m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CommonActions.ApplySelf<CursedSealPower>(ctx, this);
    }

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
}
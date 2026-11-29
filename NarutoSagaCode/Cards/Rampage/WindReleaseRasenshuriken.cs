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
using NarutoSaga.NarutoSagaCode.RasenganRub;

namespace NarutoSaga.NarutoSagaCode.Cards.Rampage;
/// <summary>风遁·螺旋手里剑（鸣人·第七班）：搓 1（2）次螺旋丸，并使螺旋丸的单次伤害 +5。</summary>
public class WindReleaseRasenshuriken() : NarutoCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Naruto;
    public override IReadOnlyList<Squad> Squads => [Squad.Team7];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Rub", 1m), new DynamicVar("Bonus", 5m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => RasenganCmd.HoverTips;

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var rasengan = await RasenganCmd.Rub(ctx, Owner, DynamicVars["Rub"].IntValue);
        rasengan?.AddDamage(DynamicVars["Bonus"].BaseValue);
    }

    protected override void OnUpgrade() => DynamicVars["Rub"].UpgradeValueBy(1m);
}

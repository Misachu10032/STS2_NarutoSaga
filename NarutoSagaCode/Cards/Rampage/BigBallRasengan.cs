using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Cards.Tokens;
using NarutoSaga.NarutoSagaCode.RasenganRub;

namespace NarutoSaga.NarutoSagaCode.Cards.Rampage;

/// <summary>大玉螺旋丸（鸣人·第七班）：消耗 1 查克拉。搓 1（2）次螺旋丸，并使螺旋丸对所有敌人造成伤害。</summary>
public class BigBallRasengan() : NarutoCard(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Naruto;
    public override IReadOnlyList<Squad> Squads => [Squad.Team7];

    protected override int ChakraCost => 1;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("ChakraCost", 1m), new DynamicVar("Rub", 1m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => RasenganCmd.HoverTips;

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (!await SpendChakraCost(ctx)) return;
        var rasengan = await RasenganCmd.Rub(ctx, Owner, DynamicVars["Rub"].IntValue);
        rasengan?.MakeAllEnemies();
    }

    protected override void OnUpgrade() => DynamicVars["Rub"].UpgradeValueBy(1m);
}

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
/// <summary>鲛肌（鬼鲛·晓）：造成 10（14）点伤害，吸取并获得 1（2）查克拉。尾兽化：额外回复 5 生命。</summary>
public class Samehada() : NarutoCard(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Kisame;
    public override IReadOnlyList<Squad> Squads => [Squad.Akatsuki];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10m, ValueProp.Move), new DynamicVar("Chakra", 1m), new HealVar(5m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var inMode = InJinchurikiMode;
        await CommonActions.CardAttack(this, play).Execute(ctx);
        await GainChakra(ctx, DynamicVars["Chakra"].IntValue);
        if (inMode) await HealSelf(DynamicVars.Heal.BaseValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
        DynamicVars["Chakra"].UpgradeValueBy(1m);
    }
}
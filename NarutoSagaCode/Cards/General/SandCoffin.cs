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
/// <summary>砂缚柩（我爱罗·砂隐三姐弟）：造成 14（18）点伤害，施加 2 虚弱。获得 1 查克拉。</summary>
public class SandCoffin() : NarutoCard(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Gaara;
    public override IReadOnlyList<Squad> Squads => [Squad.SandSiblings];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(14m, ValueProp.Move), new PowerVar<WeakPower>(2m), new DynamicVar("Chakra", 1m)];
    protected override IEnumerable<IHoverTip> CardHoverTips => [HoverTipFactory.FromPower<WeakPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CommonActions.CardAttack(this, play).Execute(ctx);
        if (play.Target is { IsAlive: true } target) await CommonActions.Apply<WeakPower>(ctx, target, this);
        await GainChakra(ctx, DynamicVars["Chakra"].IntValue);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4m);
}
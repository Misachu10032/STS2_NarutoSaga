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
/// <summary>木叶旋风（小李·凯班）：造成 5（7）点伤害 2 次。</summary>
public class LeafHurricane() : NarutoCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    public override Shinobi Shinobi => Shinobi.Lee;
    public override IReadOnlyList<Squad> Squads => [Squad.TeamGuy];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(5m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play) =>
        await CommonActions.CardAttack(this, play, 2).Execute(ctx);

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2m);
}
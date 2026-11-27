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
/// <summary>砂之盾（一尾）：获得 5（8）格挡，获得 1 查克拉。1 尾：额外获得 3 格挡。</summary>
public class SandShield() : NarutoCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(5m, ValueProp.Move), new BlockVar("BonusBlock", 3m, ValueProp.Move), new DynamicVar("Chakra", 1m)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var oneTail = HasTails(1);
        await CommonActions.CardBlock(this, play);
        if (oneTail) await CommonActions.CardBlock(this, DynamicVars["BonusBlock"], play);
        await GainChakra(ctx, DynamicVars["Chakra"].IntValue);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3m);
}
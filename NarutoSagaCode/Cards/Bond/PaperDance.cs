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
/// <summary>式纸之舞（小南·晓）：获得 7（10）格挡；若本回合触发过羁绊，再获得 3 格挡。</summary>
public class PaperDance() : NarutoCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override Shinobi Shinobi => Shinobi.Konan;
    public override IReadOnlyList<Squad> Squads => [Squad.Akatsuki];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(7m, ValueProp.Move), new BlockVar("BonusBlock", 3m, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
        if (BondCombatState.Of(Owner).TriggersThisTurn > 0)
            await CommonActions.CardBlock(this, DynamicVars["BonusBlock"], play);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3m);
}
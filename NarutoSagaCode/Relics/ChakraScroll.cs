using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using NarutoSaga.NarutoSagaCode.Core;

namespace NarutoSaga.NarutoSagaCode.Relics;

/// <summary>查克拉卷轴：每回合第一次获得查克拉时，获得 4 格挡。</summary>
public sealed class ChakraScroll : NarutoRelic, IFirstChakraGainListener
{
    public override RelicRarity Rarity => RelicRarity.Common;
    protected override string PlaceholderIcon => "ninja_scroll";

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(4m, ValueProp.Unpowered)];

    public async Task AfterFirstChakraGainedThisTurn(PlayerChoiceContext ctx, Player player)
    {
        if (player != Owner) return;
        Flash();
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, null);
    }
}
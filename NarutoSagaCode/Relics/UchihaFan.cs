using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using NarutoSaga.NarutoSagaCode.Chakra;
using NarutoSaga.NarutoSagaCode.Genjutsu;

namespace NarutoSaga.NarutoSagaCode.Relics;

/// <summary>宇智波团扇：每当有敌人陷入幻术，抽 1 张牌并获得 1 查克拉。</summary>
public sealed class UchihaFan : NarutoRelic, IGenjutsuListener
{
    public override RelicRarity Rarity => RelicRarity.Rare;
    protected override string PlaceholderIcon => "ornamental_fan";

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1), new DynamicVar("Chakra", 1m)];

    public async Task AfterEnemyTrapped(PlayerChoiceContext ctx, Player player, Creature enemy)
    {
        if (player != Owner) return;
        Flash();
        await CardPileCmd.Draw(ctx, DynamicVars.Cards.BaseValue, Owner);
        await ChakraCmd.Gain(ctx, Owner, DynamicVars["Chakra"].IntValue);
    }
}
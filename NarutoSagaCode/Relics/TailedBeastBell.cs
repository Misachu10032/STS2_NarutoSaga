using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using NarutoSaga.NarutoSagaCode.Core;

namespace NarutoSaga.NarutoSagaCode.Relics;

/// <summary>尾兽之铃：每场战斗第一次进入尾兽化时，获得 1 能量并抽 2 张牌。</summary>
public sealed class TailedBeastBell : NarutoRelic, IChakraListener
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    protected override string PlaceholderIcon => "calling_bell";

    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1), new CardsVar(2)];

    private bool _usedThisCombat;

    public override Task BeforeCombatStart()
    {
        _usedThisCombat = false;
        return Task.CompletedTask;
    }

    public async Task AfterJinchurikiModeEntered(PlayerChoiceContext ctx, Player player)
    {
        if (player != Owner || _usedThisCombat) return;
        _usedThisCombat = true;
        Flash();
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
        await CardPileCmd.Draw(ctx, DynamicVars.Cards.BaseValue, Owner);
    }
}
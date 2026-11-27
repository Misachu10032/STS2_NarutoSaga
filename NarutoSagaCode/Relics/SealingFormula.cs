using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using NarutoSaga.NarutoSagaCode.Chakra;

namespace NarutoSaga.NarutoSagaCode.Relics;

/// <summary>封印术式：每场战斗开始时获得 1 查克拉。Upgrades into Eight Trigrams Seal at the ancient.</summary>
public sealed class SealingFormula : NarutoRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    protected override string PlaceholderIcon => "burning_blood";

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Chakra", 1m)];

    public override async Task BeforeCombatStart()
    {
        Flash();
        await ChakraCmd.Gain(new ThrowingPlayerChoiceContext(), Owner, DynamicVars["Chakra"].IntValue);
    }

    public override RelicModel GetUpgradeReplacement() => ModelDb.Relic<EightTrigramsSeal>();
}
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using NarutoSaga.NarutoSagaCode.Chakra;

namespace NarutoSaga.NarutoSagaCode.Relics;

/// <summary>八卦封印（先古升级）：每场战斗开始时获得 3 查克拉。</summary>
public sealed class EightTrigramsSeal : NarutoRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    protected override string PlaceholderIcon => "black_blood";

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Chakra", 3m)];

    public override async Task BeforeCombatStart()
    {
        Flash();
        await ChakraCmd.Gain(new ThrowingPlayerChoiceContext(), Owner, DynamicVars["Chakra"].IntValue);
    }
}
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using NarutoSaga.NarutoSagaCode.Genjutsu;

namespace NarutoSaga.NarutoSagaCode.Relics;

/// <summary>止水之眼：每场战斗开始时获得 1 瞳力。</summary>
public sealed class ShisuiEye : NarutoRelic
{
    public override RelicRarity Rarity => RelicRarity.Rare;
    protected override string PlaceholderIcon => "glass_eye";

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<DojutsuPower>(1m)];

    public override async Task BeforeCombatStart()
    {
        Flash();
        await PowerCmd.Apply<DojutsuPower>(new ThrowingPlayerChoiceContext(), Owner.Creature,
            DynamicVars["DojutsuPower"].BaseValue, Owner.Creature, null);
    }
}
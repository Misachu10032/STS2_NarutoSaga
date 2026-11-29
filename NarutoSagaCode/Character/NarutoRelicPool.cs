using BaseLib.Abstracts;
using Godot;
using NarutoSaga.NarutoSagaCode.Core;

namespace NarutoSaga.NarutoSagaCode.Character;

public class NarutoRelicPool : CustomRelicPoolModel
{
    /// <summary>Show every relic of the character in the relic collection without having to find it first.</summary>
    public override bool SeenByDefault => true;

    public override Color LabOutlineColor => NamelessJinchuriki.Color;

    // NarutoSaga/images/character/energy_big.png + energy_text.png; the Ironclad energy if missing.
    public override string EnergyColorName => Art.EnergyColorName(base.EnergyColorName);
    public override string? BigEnergyIconPath => Art.BigEnergyIcon;
    public override string? TextEnergyIconPath => Art.TextEnergyIcon;
}

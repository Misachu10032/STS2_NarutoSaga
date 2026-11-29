using BaseLib.Abstracts;
using Godot;
using NarutoSaga.NarutoSagaCode.Core;

namespace NarutoSaga.NarutoSagaCode.Character;

/// <summary>The design has no character potions yet; the pool stays empty.</summary>
public class NarutoPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => NamelessJinchuriki.Color;

    // NarutoSaga/images/character/energy_big.png + energy_text.png; the Ironclad energy if missing.
    public override string EnergyColorName => Art.EnergyColorName(base.EnergyColorName);
    public override string? BigEnergyIconPath => Art.BigEnergyIcon;
    public override string? TextEnergyIconPath => Art.TextEnergyIcon;
}

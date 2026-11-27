using BaseLib.Abstracts;
using Godot;

namespace NarutoSaga.NarutoSagaCode.Character;

/// <summary>The design has no character potions yet; the pool stays empty.</summary>
public class NarutoPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => NamelessJinchuriki.Color;

    // Placeholder: reuse the Ironclad energy icon until the UI pass.
    public override string EnergyColorName => "ironclad";
}

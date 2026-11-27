using BaseLib.Abstracts;
using Godot;

namespace NarutoSaga.NarutoSagaCode.Character;

public class NarutoRelicPool : CustomRelicPoolModel
{
    /// <summary>Show every relic of the character in the relic collection without having to find it first.</summary>
    public override bool SeenByDefault => true;

    public override Color LabOutlineColor => NamelessJinchuriki.Color;

    // Placeholder: reuse the Ironclad energy icon until the UI pass.
    public override string EnergyColorName => "ironclad";
}

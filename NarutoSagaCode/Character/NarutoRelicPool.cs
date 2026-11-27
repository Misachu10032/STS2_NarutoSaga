using BaseLib.Abstracts;
using Godot;

namespace NarutoSaga.NarutoSagaCode.Character;

public class NarutoRelicPool : CustomRelicPoolModel
{
    public override Color LabOutlineColor => NamelessJinchuriki.Color;

    // Placeholder: reuse the Ironclad energy icon until the UI pass.
    public override string EnergyColorName => "ironclad";
}

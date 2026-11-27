using BaseLib.Abstracts;
using Godot;

namespace NarutoSaga.NarutoSagaCode.Character;

public class NarutoCardPool : CustomCardPoolModel
{
    public override string Title => NamelessJinchuriki.CharacterId; // Not a display name.

    // Placeholder: reuse the Ironclad energy icon until the UI pass.
    public override string EnergyColorName => "ironclad";

    // Orange card frames (applied as an HSV shader over the base frame).
    public override float H => 0.08f;
    public override float S => 0.9f;
    public override float V => 1f;

    public override Color DeckEntryCardColor => new("f28c28");

    public override bool IsColorless => false;

    /// <summary>Show every card of the character in the card library without having to find it first.</summary>
    public override bool SeenByDefault => true;
}

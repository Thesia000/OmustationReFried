
namespace Content.Shared._BSD.RiftSci.Components;

[RegisterComponent]
public sealed partial class PrimaryRiftComponent : Component
{
    [DataField]
    public List<EntityUid> SecondaryRifts;
    /// <summary>
    /// How much of the rifts energy should be discharged on a pulse event
    /// </summary>
    [DataField]
    public float PulseAmount = 0.1f;
    /// <summary>
    /// The location of the priamry rift is hidden and needs player actions to be shown, once it is revealed it will start emmitting pulses
    /// </summary>
    [DataField]
    public bool Revealed = false;
    /// <summary>
    /// The primary rift accumulates energy with each pulse of the secondary rifts and stores the (secondary rift -> TransfairPercentage) of the pulse
    /// </summary>
    [DataField]
    public int StoredEnergy = 0;
}
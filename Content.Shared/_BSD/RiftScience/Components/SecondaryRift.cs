
namespace Content.Shared._BSD.RiftSci.Components;

[RegisterComponent]
public sealed partial class SecondaryRiftComponent : Component
{
    [DataField]
    public EntityUid PrimaryRift;//link back
    /// <summary>
    /// How much of the rifts energy should be discharged on a pulse event
    /// </summary>
    [DataField]
    public float PulseAmount = 0.1f;
    /// <summary>
    /// Stored energy, stored in BSE Intencity (1 BSE intencity at a conversion rate of 100 -> 1 damage to a person)
    /// </summary>
    [DataField]
    public int StoredEnergy = 0;
    /// <summary>
    /// This is how much the rift grows per pulse time, attatched to the BSE system!!!!
    /// </summary>
    [DataField]
    public int DeltaEnergyBase = 30;
    [DataField]
    public float TransfairPercentage = 0.5f;
}
using Robust.Shared.Physics;

namespace Content.Shared._BSD.BSE.Events;

/// <summary>
/// This event is rasied by local entities that got hit by the BSEPulseEvent, and is used to create a heat map and create pulse locations that then emmit local BSE waves
/// </summary>
[ByRefEvent]
public record struct BluespacePulseCallLocalEvent
{
    public Transform Loc;
    public int Strength;
}
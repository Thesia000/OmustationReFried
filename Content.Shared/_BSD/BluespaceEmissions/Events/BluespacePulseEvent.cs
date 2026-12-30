namespace Content.Shared._BSD.BSE.Events;

/// <summary>
/// This event is rasied to syncronise gloab BSE activity as it is intended, be it growing BSE strength in rifts, materials pulsing, this happens about twice every second!!!(default config)
/// </summary>
[ByRefEvent]
public record struct BluespacePulseEvent
{

}
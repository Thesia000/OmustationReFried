using Content.Shared._BSD.BSE.Events;
using Content.Shared._BSD.BSE.Components;
using Robust.Shared.Timing;

namespace Content.Shared._BSD.BSE;

public sealed partial class SharedBluespaceEmissionSystem : EntitySystem
{
    [Dependency] private IGameTiming _gameTiming = default!;
    private TimeSpan _lastBSEUpdateEvent = new(0);
    private TimeSpan _delayBSEUpdateEvent = TimeSpan.FromMilliseconds(500);
    public override void Update(float frameTime)
    {
        var curTime = _gameTiming.CurTime;
        if (curTime > _lastBSEUpdateEvent + _delayBSEUpdateEvent)
        {
            var query = EntityQueryEnumerator<BSEPulseEventComponent>();
            _lastBSEUpdateEvent = curTime;
            BluespacePulseEvent ev = new();
            while (query.MoveNext(out var uid, out var comp))
            {
                RaiseLocalEvent(uid, ref ev);
            }

        }
    }
}
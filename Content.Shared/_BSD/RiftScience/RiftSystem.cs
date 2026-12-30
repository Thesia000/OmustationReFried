

using Content.Shared._BSD.BSE.Events;
using Content.Shared._BSD.RiftSci.Components;

namespace Content.Shared._BSD.RiftSci;

public sealed partial class SharedBluespaceEmissionSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<SecondaryRiftComponent, BluespacePulseEvent>(SecondaryRiftOnPulseEvent);
    }
    private void SecondaryRiftOnPulseEvent(Entity<SecondaryRiftComponent> ent, ref BluespacePulseEvent args)
    {
        ent.Comp.StoredEnergy += ent.Comp.DeltaEnergyBase;
        //Later code will do more here see plans for v0.2

        int pulsedEnergy = (int)(ent.Comp.StoredEnergy * ent.Comp.PulseAmount);
        ent.Comp.StoredEnergy -= pulsedEnergy;
        //Add energy to the primary rift
        if (TryComp<PrimaryRiftComponent>(ent.Comp.PrimaryRift, out var primaryRiftComponent))//This should always work less soemthing abd happened
        {
            primaryRiftComponent.StoredEnergy += (int)(pulsedEnergy * ent.Comp.TransfairPercentage);
        }
    }
}
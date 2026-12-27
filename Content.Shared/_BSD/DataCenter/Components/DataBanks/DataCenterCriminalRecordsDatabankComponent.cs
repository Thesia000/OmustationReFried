using Content.Shared.Security;

namespace Content.Shared._BSD.DataCenter.Components.DataBanks;

[RegisterComponent]
public sealed partial class DataCriminalRecodsDatabankComponent : Component
{
    [DataField]
    public List<CrimeRecord> CrimeRecords;
}
public struct CrimeRecord
{
    public string Content;//body text
    public int CreatedByDBID;
    public int? TargetCrewmanifestID;
    public int? TargetDBID;
    public TimeSpan Time;
    public SecurityStatus Status;
}
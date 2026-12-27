namespace Content.Shared._BSD.DataCenter.Components.DataBanks;

[RegisterComponent]
public sealed partial class DataMedicalRecodsDatabankComponent : Component
{
    [DataField]
    public List<MedicalRecord> MedicalRecords;
    [DataField]
    public Dictionary<int, MedicalFile> MedicalFiles;
}
/// <summary>
/// In round changes to the medical status
/// </summary>
public struct MedicalRecord
{
    public string Content;//body text
    public int CreatedByDBID;
    public int? TargetCrewmanifestID;
    public int? TargetDBID;
    public TimeSpan Time;//Time of last update
    public MedicalStatus Status;
}
/// <summary>
/// This is more roundstart information, allergies and the like can and will be expanded as the med system grows
/// </summary>
public struct MedicalFile
{
    public string Content;//body text
    public int? CreatedByDBID;
    public int? TargetCrewmanifestID;
    public int? TargetDBID;
}

public enum MedicalStatus
{
    alive,
    critical,
    dead,
    intreatment,
    DNR,
}
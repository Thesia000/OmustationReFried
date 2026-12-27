using Content.Shared.Roles;
using Content.Shared.StatusIcon;
using Robust.Shared.Prototypes;

namespace Content.Shared._BSD.DataCenter.Components.DataBanks;

[RegisterComponent]
public sealed partial class DataCenterCrewManifestDatabankComponent : Component
{
    [DataField]
    public Dictionary<int, ManifestEntry> ManifestEntries;
}
public struct ManifestEntry
{
    public string Name;
    public string Gender;
    public ProtoId<JobIconPrototype> JopIconID;
    public string JobTitle;
    /// <summary>
    /// Used for sorting<Department sorting category>, you can be part of multiple (Medical, Command -> for the CMO)
    /// </summary>
    public HashSet<ProtoId<DepartmentPrototype>> DepartmentID;
    /// <summary>
    /// the higher the number the higher you are displayed in your department sorting category
    /// </summary>
    public int OrderPriority;
    /// <summary>
    /// Linkes a account on the database to this entry(optinal in case of crew that exists but lacking a DB account)
    /// </summary>
    public int? DBID;
}
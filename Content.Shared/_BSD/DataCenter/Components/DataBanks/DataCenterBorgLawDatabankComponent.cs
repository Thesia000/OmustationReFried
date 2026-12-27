using Content.Shared.Silicons.Laws;

namespace Content.Shared._BSD.DataCenter.Components.DataBanks;

[RegisterComponent]
public sealed partial class DataCenterBorgLawDatabankComponent : Component
{
    /// <summary>
    /// Takes the borgs DBID and contains the borgs lawset server side copy. borgy try to update to this Lawset attatched to there DBID when possible.
    /// </summary>
    [DataField]
    public Dictionary<int, HashSet<SiliconLaw>> BorgLawsDict;
    /// <summary>
    /// The default laws a borg gets attatched to if they do not have any configured personally 
    /// | reminder make a command to set all borg laws(high level permission needed)
    /// </summary>
    [DataField]
    public HashSet<SiliconLaw> BorgDefaultLaws;
}
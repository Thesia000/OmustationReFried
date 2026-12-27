using Content.Shared.Silicons.Laws;

namespace Content.Shared._BSD.DataCenter.Components.DataBanks;

[RegisterComponent]
public sealed partial class DataCenterComponent : Component
{
    /// <summary>
    /// How much data can be stored, it is a order of manitude mainly used for research, and malf AI to a extend
    /// </summary>
    [DataField]
    public int DataStorage;
    /// <summary>
    /// How much computatinal power exists only relavent for major programs: AI and Research
    /// </summary>
    [DataField]
    public int ProcessingPower;
}
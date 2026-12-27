using Content.Shared.Radio;
using Robust.Shared.Prototypes;

namespace Content.Shared._BSD.DataCenter.Components.DataBanks;

[RegisterComponent]
public sealed partial class DataCommunicationLogsDatabankComponent : Component
{
    [DataField]
    public List<CommunicationInstance> Logs;
    /// <summary>
    /// How many different Radiochannels can we run
    /// </summary>
    [DataField]
    public int Bandwidth;
    [DataField]
    public List<RadioChannelData> RadioChannelDatas;
}
public struct CommunicationInstance
{
    public string Content;
    public int? SenderDBID;//optinal seeing as in theory a frequency could be send
    public TimeSpan Time;
    public ProtoId<RadioChannelPrototype> Channel;
}
public struct RadioChannelData
{
    /// <summary>
    /// XXX.YYY.CCC.ZZZ -> 4 sets of numbers that need to match between sender DB and reciver
    /// </summary>
    public List<int> Frequency;
    /// <summary>
    /// You need the have the comms linked to your DB account and your account needs the correct permissions
    /// </summary>
    public bool RequireDBPermissionToSend;
}
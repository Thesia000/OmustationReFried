using Robust.Shared.Prototypes;
using Content.Shared.Roles;
using Content.Shared.Radio;

namespace Content.Shared._BSD.DataCenter.Prototypes;
/// <summary>
/// These permissions handle any console access requiering people to log into the machine before beeing able to use them
/// </summary>
[Prototype]
public sealed partial class DataCenterPermissionPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = string.Empty;

    /// <summary>
    /// What jobs have this permission by default (done on the permit due to not beeing attatched to the player entity)
    /// </summary>
    [DataField]
    public List<ProtoId<JobPrototype>> Jobs = new();
    /// <summary>
    /// Security level is relavent for AI hacking a permission layer or singlar permission, the higher the level the more security is on this permission
    /// </summary>
    [DataField]
    public int SecurityLevel = 0;
    /// <summary>
    /// If this access is compromised it raises a immidiate alert
    /// </summary>
    [DataField]
    public bool AlwaysRaiseITAlert = false;
    /// <summary>
    /// If a aleert is raised over a hacked permission it will raise a alert over the stated radio channels
    /// </summary>
    [DataField]
    public HashSet<ProtoId<RadioChannelPrototype>> Channels = new() { "Science", "Command" };
    /// <summary>
    /// Having this permission grants all permissions in this hashset, use sparingly. Idealy only used for ADMIN_LV_1<Research director>, ADMIN_LV_2<central command>, DOC<Datacenter override card> access on the server
    /// </summary>
    [DataField]
    public HashSet<ProtoId<DataCenterPermissionPrototype>>? InheritedPermissions;
}
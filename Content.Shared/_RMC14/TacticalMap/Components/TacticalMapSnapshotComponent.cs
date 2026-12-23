using Robust.Shared.GameStates;

namespace Content.Shared._RMC14.TacticalMap;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState(true)]
[Access(typeof(SharedTacticalMapSystem))]
public sealed partial class TacticalMapSnapshotComponent : Component
{
    [DataField, AutoNetworkedField]
<<<<<<<< HEAD:Content.Shared/_RMC14/TacticalMap/Components/TacticalMapSnapshotComponent.cs
    public Dictionary<NetEntity, TacticalMapBlip> Blips = new();

    [ViewVariables]
    public HashSet<NetEntity> AlwaysVisible = new();

    [DataField, AutoNetworkedField]
    public TimeSpan? TakenAt;
========
    public Dictionary<Vector2i, TacticalMapLabelData> Labels = new();
>>>>>>>> origin/master:Content.Shared/_RMC14/TacticalMap/Components/TacticalMapLabelsComponent.cs
}

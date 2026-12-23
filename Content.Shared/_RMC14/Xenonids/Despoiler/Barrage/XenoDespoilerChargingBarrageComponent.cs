using Content.Shared.Chat.Prototypes;
using Robust.Shared.Audio;
using Robust.Shared.GameStates;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Shared._RMC14.Xenonids.Despoiler.Barrage;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState, AutoGenerateComponentPause]
public sealed partial class XenoDespoilerChargingBarrageComponent : Component
{
    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoNetworkedField, AutoPausedField]
    public TimeSpan StartedAt;

    [DataField]
    public List<ProtoId<TacticalMapLayerPrototype>> BaseLayers = new();

    [DataField]
    public List<ProtoId<TacticalMapLayerSetPrototype>> LayerSets = new();

    [DataField, AutoNetworkedField]
    public List<ProtoId<TacticalMapLayerPrototype>> VisibleLayers = new();

    [DataField, AutoNetworkedField]
    public List<ProtoId<TacticalMapLayerPrototype>> LayerOptions = new();

    [DataField, AutoNetworkedField]
    public ProtoId<TacticalMapLayerPrototype>? ActiveLayer;

    [DataField]
    public List<string> AllowedSquadGroups = new();

    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoNetworkedField, AutoPausedField]
    public TimeSpan ExpiresAt;

    [DataField, AutoNetworkedField]
    public bool Empowered;

    [DataField, AutoNetworkedField]
<<<<<<<< HEAD:Content.Shared/_RMC14/Xenonids/Despoiler/Barrage/XenoDespoilerChargingBarrageComponent.cs
    public NetCoordinates Target;

    [DataField, AutoNetworkedField]
    public float SpeedMultiplier = 0.5f;

    [DataField, AutoNetworkedField]
    public int MaxRange = 7;

    [DataField, AutoNetworkedField]
    public ProtoId<EmotePrototype> Emote = "XenoRoar";
========
    public int SkillLevel = 2;

    public EntityUid? ObjectivesSquad;
>>>>>>>> origin/master:Content.Shared/_RMC14/TacticalMap/Components/TacticalMapComputerComponent.cs
}

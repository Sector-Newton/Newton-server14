using Content.Shared.Newton.Research;
using Content.Shared.Chemistry.Reagent;
using Content.Shared.FixedPoint;
using Robust.Shared.Prototypes;
using Robust.Shared.GameStates;

namespace Content.Shared.Newton.MiningServer.Components;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState(true)]
public sealed partial class MiningServerComponent : Component
{
    [AutoNetworkedField]
    [ViewVariables(VVAccess.ReadOnly)]
    public int Id;

    [DataField]
    public Dictionary<ProtoId<ReagentPrototype>, float> Coolants = new()
    {
        { "Water", 2.5f },
        { "Arcryox", 5f },
        { "Cryoxadone", 5f },
        { "ServerCoolant", 10f },
        { "Fresium", 20f }
    };

    [DataField("basepoints"), ViewVariables(VVAccess.ReadWrite)]
    public int BasePoints = 20;

    [DataField("basedata"), ViewVariables(VVAccess.ReadWrite)]
    public int BaseData = 10;

    [AutoNetworkedField]
    [DataField("mode"), ViewVariables(VVAccess.ReadWrite)]
    public MiningServerMode Mode;

    [AutoNetworkedField]
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public float CurrentTemperature = 293.15f;

    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float MaxTemperature = 363.15f;

    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float SelfHeatRate = 9.5f;

    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public FixedPoint2 CoolantConsumption = 1f;

    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float PassiveCoolingRate = 10f;

    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float ServerHeatCapacity = 500f;

    [AutoNetworkedField]
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float Power = 100f;

    [AutoNetworkedField]
    public MiningServerState State;

    [DataField("slot")]
    public string SlotID = "disk";

    [DataField("solution")]
    public string SolutionID = "coolant";
}
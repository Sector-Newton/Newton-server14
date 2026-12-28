namespace Content.Shared.Newton.MiningServer.Components;

[RegisterComponent]
public sealed partial class UpgraderDiskComponent : Component
{
    [DataField("pointsadd"), ViewVariables(VVAccess.ReadWrite)]
    public int PointsAdd;

    [DataField("dataadd"), ViewVariables(VVAccess.ReadWrite)]
    public int DataAdd;

    [DataField("energyadd"), ViewVariables(VVAccess.ReadWrite)]
    public int EnergyAdd;
}
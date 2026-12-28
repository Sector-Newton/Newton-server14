namespace Content.Shared.Newton.MiningServer.Components;

[RegisterComponent]
public sealed partial class ResearchDataDiskComponent : Component
{
    [DataField("data"), ViewVariables(VVAccess.ReadWrite)]
    public int Data = 5000;
}
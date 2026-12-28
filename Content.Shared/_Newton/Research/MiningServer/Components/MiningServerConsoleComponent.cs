using Robust.Shared.Audio;
using Robust.Shared.Prototypes;

namespace Content.Shared.Newton.MiningServer.Components;

[RegisterComponent]
public sealed partial class MiningServerConsoleComponent : Component
{
    [DataField]
    public EntProtoId DiskPrototype = "ResearchDataDisk";

    [DataField]
    public int Price = 5000;

    [DataField]
    public TimeSpan PrintDuration = TimeSpan.FromSeconds(1);

    [DataField]
    public SoundSpecifier PrintSound = new SoundPathSpecifier("/Audio/Machines/printer.ogg");
}
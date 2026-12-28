using Content.Shared.Research.Components;
using Content.Shared.Research.Prototypes;
using Robust.Client.UserInterface;
using Robust.Shared.Prototypes;
using Content.Shared.Newton.MiningServer.Components;
using JetBrains.Annotations;

namespace Content.Client.Newton.Research.MiningServer.UI;

[UsedImplicitly]
public sealed class MiningServerConsoleBoundUserInterface : BoundUserInterface
{
    [ViewVariables]
    private MiningServerConsole? _console;

    public MiningServerConsoleBoundUserInterface(EntityUid owner, Enum uiKey) : base(owner, uiKey)
    {
    }

    protected override void Open()
    {
        base.Open();

        var owner = Owner;

        _console = this.CreateWindow<MiningServerConsole>();
        _console.SetEntity(owner);

        _console.OnServerButtonPressed += () =>
        {
            SendMessage(new ConsoleServerSelectionMessage());
        };

        _console.OnRefreshButtonPressed += () =>
        {
            SendMessage(new ConsoleGetServerListMessage());
        };
    }

    public override void OnProtoReload(PrototypesReloadedEventArgs args)
    {
        base.OnProtoReload(args);

        if (State is not MiningServerConsoleBoundInterfaceState rState)
            return;

        _console?.UpdateState(rState);
    }

    protected override void UpdateState(BoundUserInterfaceState state)
    {
        base.UpdateState(state);

        if (state is not MiningServerConsoleBoundInterfaceState castState)
            return;

        _console?.UpdateState(castState);
    }
}

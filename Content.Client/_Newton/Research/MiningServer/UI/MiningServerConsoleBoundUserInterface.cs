using Content.Shared.Newton.MiningServer.Components;
using Content.Shared.Research.Components;
using Content.Shared.Research.Prototypes;
using Robust.Client.UserInterface;
using Robust.Shared.Prototypes;
using JetBrains.Annotations;

namespace Content.Client.Newton.Research.MiningServer.UI;

[UsedImplicitly]
public sealed class MiningServerConsoleBoundUserInterface : BoundUserInterface
{
    [ViewVariables]
    private MiningServerConsole? _console;

    private int _data;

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

        _console.OnPrintButtonPressed += () =>
        {
            SendMessage(new ConsolePrintDiskMessage());
        };

        _console.OnPowerSetSliderReleased += (id, power) =>
        {
            SendMessage(new ConsoleSetServerPowerMessage(id, power));
        };

        _console.OnModeSetButtonPressed += (id, mode) =>
        {
            SendMessage(new ConsoleSetServerModeMessage(id, mode));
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

    protected override void ReceiveMessage(BoundUserInterfaceMessage message)
    {
        base.ReceiveMessage(message);

        if (message is MiningServerConsoleSendData msg)
        {
            _data = msg.Data;
        }
    }

    public void UpdateData(List<MiningServerData> servers)
    {
        _console?.UpdateData(servers, _data);
    }
}

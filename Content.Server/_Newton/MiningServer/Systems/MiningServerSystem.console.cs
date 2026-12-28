using System.Linq;
using Content.Server.Research.Systems;
using Content.Server.Power.EntitySystems;
using Content.Server.Atmos.EntitySystems;
using Content.Server.Research.Components;
using Content.Shared.Newton.MiningServer.Components;
using Content.Shared.Research.Components;
using Content.Shared.Containers.ItemSlots;
using Content.Shared.Examine;
using Content.Shared.Temperature;
using Content.Shared.Newton.Research;
using Content.Shared.Chemistry.EntitySystems;
using Content.Shared.Chemistry.Reagent;
using Robust.Server.GameObjects;

namespace Content.Server.Newton.MiningServer.Systems;

public sealed partial class MiningServerSystem
{
    private void InitializeConsole()
    {
        SubscribeLocalEvent<MiningServerComponent, AfterAutoHandleStateEvent>(OnAfterHandleState);

        SubscribeLocalEvent<MiningServerConsoleComponent, ConsoleGetServerListMessage>(OnGetServerListMessage);
        SubscribeLocalEvent<MiningServerConsoleComponent, ResearchServerDataChangedEvent>(OnDataChanged);
        SubscribeLocalEvent<MiningServerConsoleComponent, ResearchClientServerSelectedMessage>(OnServerSelected);
        SubscribeLocalEvent<MiningServerConsoleComponent, ConsoleSetServerPowerMessage>(OnSetServerPower);
        SubscribeLocalEvent<MiningServerConsoleComponent, ConsoleSetServerModeMessage>(OnSetServerMode);
    }

    private void OnDataChanged(Entity<MiningServerConsoleComponent> ent, ref ResearchServerDataChangedEvent args)
    {
        var data = 0;

        if (TryComp<ResearchClientComponent>(ent.Owner, out var clientComponent) && _research.TryGetClientServer(ent.Owner, out var serverUid, out var serverComponent, clientComponent))
        {
            data = clientComponent.ConnectedToServer ? serverComponent.Data : 0;
        }

        var msg = new MiningServerConsoleSendData(data);

        if (!_ui.IsUiOpen(ent.Owner, MiningServerConsoleUiKey.Key))
            return;
        _ui.ServerSendUiMessage(ent.Owner, MiningServerConsoleUiKey.Key, msg);
    }

    private void OnSetServerPower(Entity<MiningServerConsoleComponent> ent, ref ConsoleSetServerPowerMessage args)
    {
        if (GetServer(args.ServerId) is not { } server)
            return;

        server.Comp.Power = args.Power;
        Dirty(server);
    }

    private void OnSetServerMode(Entity<MiningServerConsoleComponent> ent, ref ConsoleSetServerModeMessage args)
    {
        if (GetServer(args.ServerId) is not { } server)
            return;

        server.Comp.Mode = args.Mode;
        Dirty(server);
    }

    private void OnGetServerListMessage(Entity<MiningServerConsoleComponent> ent, ref ConsoleGetServerListMessage args)
    {
        if (!_ui.IsUiOpen(ent.Owner, MiningServerConsoleUiKey.Key))
            return;
        UpdateConsoleUI(ent.Owner);
    }

    private void OnServerSelected(Entity<MiningServerConsoleComponent> ent, ref ResearchClientServerSelectedMessage args)
    {
        if (!_ui.IsUiOpen(ent.Owner, MiningServerConsoleUiKey.Key))
            return;
        UpdateConsoleUI(ent.Owner);
    }

    private void OnAfterHandleState(Entity<MiningServerComponent> ent, ref AfterAutoHandleStateEvent args)
    {
        var query = EntityQueryEnumerator<MiningServerConsoleComponent>();
        while (query.MoveNext(out var uid, out var server))
        {
            if (!_ui.IsUiOpen(uid, MiningServerConsoleUiKey.Key))
                return;
            UpdateConsoleUI(uid);
        }
    }

    public void UpdateConsoleUI(EntityUid consoleUid)
    {
        var data = 0;

        if (TryComp<ResearchClientComponent>(consoleUid, out var clientComponent) && _research.TryGetClientServer(consoleUid, out var serverUid, out var serverComponent, clientComponent))
        {
            data = clientComponent.ConnectedToServer ? serverComponent.Data : 0;
        }

        var servers = GetServers(consoleUid);
        var state = new MiningServerConsoleBoundInterfaceState(servers, data);

        _ui.SetUiState(consoleUid, MiningServerConsoleUiKey.Key, state);
    }
}
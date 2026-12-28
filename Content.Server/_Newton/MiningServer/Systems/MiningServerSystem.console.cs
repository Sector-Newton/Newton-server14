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
using Robust.Server.Audio;
using Robust.Shared.Timing;

namespace Content.Server.Newton.MiningServer.Systems;

public sealed partial class MiningServerSystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private AudioSystem _audio = default!;

    private void InitializeConsole()
    {
        SubscribeLocalEvent<MiningServerComponent, AfterAutoHandleStateEvent>(OnAfterHandleState);

        SubscribeLocalEvent<MiningServerConsoleComponent, ConsoleGetServerListMessage>(OnGetServerListMessage);
        SubscribeLocalEvent<MiningServerConsoleComponent, ResearchClientServerSelectedMessage>(OnServerSelected);
        SubscribeLocalEvent<MiningServerConsoleComponent, BoundUIOpenedEvent>(OnConsoleOpened);

        SubscribeLocalEvent<MiningServerConsoleComponent, ResearchServerDataChangedEvent>(OnDataChanged);
        SubscribeLocalEvent<MiningServerConsoleComponent, ConsoleSetServerPowerMessage>(OnSetServerPower);
        SubscribeLocalEvent<MiningServerConsoleComponent, ConsoleSetServerModeMessage>(OnSetServerMode);
        SubscribeLocalEvent<MiningServerConsoleComponent, ConsolePrintDiskMessage>(OnPrintDisk);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<DataDiskConsolePrintingComponent, MiningServerConsoleComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out var printing, out var console, out var xform))
        {
            if (printing.FinishTime > _timing.CurTime)
                continue;

            RemComp(uid, printing);
            Spawn(console.DiskPrototype, xform.Coordinates);
        }
    }

    private void OnConsoleOpened(Entity<MiningServerConsoleComponent> ent, ref BoundUIOpenedEvent args)
    {
        if (args.UiKey is not MiningServerConsoleUiKey.Key)
            return;
        UpdateConsoleUI(ent.Owner);
    }

    private void OnPrintDisk(Entity<MiningServerConsoleComponent> ent, ref ConsolePrintDiskMessage args)
    {
        var component = ent.Comp;

        if (HasComp<DataDiskConsolePrintingComponent>(ent.Owner))
            return;

        if (!_research.TryGetClientServer(ent.Owner, out var server, out var serverComp))
            return;

        if (serverComp.Data < component.Price)
            return;

        _research.ModifyServerData(server.Value, -component.Price, serverComp);
        _audio.PlayPvs(component.PrintSound, ent.Owner);

        var printing = EnsureComp<DataDiskConsolePrintingComponent>(ent.Owner);
        printing.FinishTime = _timing.CurTime + component.PrintDuration;

        if (!_ui.IsUiOpen(ent.Owner, MiningServerConsoleUiKey.Key))
            return;
        UpdateConsoleUI(ent.Owner);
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
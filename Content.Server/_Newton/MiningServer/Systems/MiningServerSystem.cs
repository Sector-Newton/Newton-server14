using System.Linq;
using Content.Server.Research.Systems;
using Content.Server.Power.EntitySystems;
using Content.Server.Atmos.EntitySystems;
using Content.Server.Research.Components;
using Content.Shared.Newton.MiningServer.Components;
using Content.Shared.Newton.MiningServer.Systems;
using Content.Shared.Research.Components;
using Content.Shared.Containers.ItemSlots;
using Content.Shared.Examine;
using Content.Shared.Temperature;
using Content.Shared.Newton.Research;
using Content.Shared.Chemistry.EntitySystems;
using Content.Shared.Chemistry.Reagent;
using Robust.Server.GameObjects;

namespace Content.Server.Newton.MiningServer.Systems;

public sealed partial class MiningServerSystem : SharedMiningServerSystem
{
    [Dependency] private ItemSlotsSystem _itemSlots = default!;
    [Dependency] private AtmosphereSystem _atmos = default!;
    [Dependency] private SharedSolutionContainerSystem _solution = default!;
    [Dependency] private UserInterfaceSystem _ui = default!;
    [Dependency] private ResearchSystem _research = default!;

    private const float BaseTemperature = 293.15f;

    public override void Initialize()
    {
        base.Initialize();

        InitializeConsole();

        // SubscribeLocalEvent<MiningServerComponent, ExaminedEvent>(OnExamine);
        SubscribeLocalEvent<MiningServerComponent, ResearchServerGetPointsPerSecondEvent>(OnGetPointsPerSecond);
        SubscribeLocalEvent<MiningServerComponent, ResearchServerGetDataPerSecondEvent>(OnGetDataPerSecond);
        SubscribeLocalEvent<MiningServerComponent, ComponentStartup>(OnServerStartup);

        // SubscribeLocalEvent<MiningServerConsoleComponent, ConsoleGetServerListMessage>(OnGetServerListMessage);
        // SubscribeLocalEvent<MiningServerConsoleComponent, ResearchServerPointsChangedEvent>(OnPointsChanged);
        // SubscribeLocalEvent<MiningServerConsoleComponent, ResearchServerDataChangedEvent>(OnDataChanged);
        // SubscribeLocalEvent<MiningServerConsoleComponent, ResearchClientServerSelectedMessage>(OnServerSelected);
        // SubscribeLocalEvent<MiningServerConsoleComponent, ConsoleSetServerPowerMessage>(OnSetServerPower);
        // SubscribeLocalEvent<MiningServerConsoleComponent, ConsoleSetServerModeMessage>(OnSetServerMode);
    }

    // private void OnExamine(Entity<MiningServerComponent> ent, ref ExaminedEvent args)
    // {
    //     var component = ent.Comp;

    //     using (args.PushGroup(nameof(MiningServerComponent)))
    //     {
    //         args.PushText(Loc.GetString("mining-server-temperature-text",
    //             ("tempK", $"{component.CurrentTemperature:0.#}"),
    //             ("tempC", $"{TemperatureHelpers.KelvinToCelsius(component.CurrentTemperature):0.#}")));
    //     }
    // } // Move to shared for fast update

    private void OnGetPointsPerSecond(Entity<MiningServerComponent> source, ref ResearchServerGetPointsPerSecondEvent args)
    {
        var component = source.Comp;

        if (component.Mode != MiningServerMode.Points)
            return;

        component.CurrentTemperature = Math.Max(
            BaseTemperature,
            component.CurrentTemperature - component.PassiveCoolingRate
        );

        if (!CanProduce(source))
            return;

        args.Points += (int)MathF.Round(component.BasePoints * (component.Power / 100) * Math.Clamp((component.MaxTemperature - component.CurrentTemperature) / (component.MaxTemperature - BaseTemperature), 0f, 1f));

        var heatRate = component.SelfHeatRate * (component.Power / 100);
        component.CurrentTemperature = Math.Min(
            component.MaxTemperature,
            component.CurrentTemperature + heatRate
        );

        if (_solution.TryGetSolution(source.Owner, component.SolutionID, out var solutionEnt, out var solution) && solution.Volume > 0)
        {
            foreach (var (reagentId, quantity) in solution.Contents)
            {
                if (quantity < component.CoolantConsumption)
                    continue;

                if (component.Coolants.TryGetValue(reagentId.Prototype, out var coolingPower))
                {
                    _solution.RemoveReagent(solutionEnt.Value, reagentId, component.CoolantConsumption);

                    component.CurrentTemperature = Math.Min(
                        component.MaxTemperature,
                        component.CurrentTemperature - coolingPower
                    );
                    break;
                }
            }
        }

        Dirty(source.Owner, component);

        var mixture = _atmos.GetContainingMixture(source.Owner, true);
        if (mixture != null && mixture.TotalMoles > 0)
        {
            _atmos.AddHeat(mixture, heatRate * MathF.Sign(component.CurrentTemperature - mixture.Temperature) * component.ServerHeatCapacity);
        }

        if (!TryComp<ItemSlotsComponent>(source.Owner, out var slot))
            return;

        if (!_itemSlots.TryGetSlot(source.Owner, component.SlotID, out var itemSlot) || !itemSlot.HasItem)
            return;

        if (!TryComp<UpgraderDiskComponent>(itemSlot.Item, out var disk))
            return;

        args.Points += (int)MathF.Round(disk.PointsAdd * (component.Power / 100) * Math.Clamp((component.MaxTemperature - component.CurrentTemperature) / (component.MaxTemperature - BaseTemperature), 0f, 1f));
        Dirty(source.Owner, component);
    }

    private void OnGetDataPerSecond(Entity<MiningServerComponent> source, ref ResearchServerGetDataPerSecondEvent args)
    {
        var component = source.Comp;

        if (component.Mode != MiningServerMode.Data)
            return;

        component.CurrentTemperature = Math.Max(
            BaseTemperature,
            component.CurrentTemperature - component.PassiveCoolingRate
        );

        if (!CanProduce(source))
            return;

        args.Data += (int)MathF.Round(component.BaseData * (component.Power / 100) * Math.Clamp((component.MaxTemperature - component.CurrentTemperature) / (component.MaxTemperature - BaseTemperature), 0f, 1f));

        var heatRate = component.SelfHeatRate * (component.Power / 100);
        component.CurrentTemperature = Math.Min(
            component.MaxTemperature,
            component.CurrentTemperature + heatRate
        );

        if (_solution.TryGetSolution(source.Owner, component.SolutionID, out var solutionEnt, out var solution) && solution.Volume > 0)
        {
            foreach (var (reagentId, quantity) in solution.Contents)
            {
                if (quantity < component.CoolantConsumption)
                    continue;

                if (component.Coolants.TryGetValue(reagentId.Prototype, out var coolingPower))
                {
                    _solution.RemoveReagent(solutionEnt.Value, reagentId, component.CoolantConsumption);

                    component.CurrentTemperature = Math.Min(
                        component.MaxTemperature,
                        component.CurrentTemperature - coolingPower
                    );
                    break;
                }
            }
        }

        Dirty(source.Owner, component);

        var mixture = _atmos.GetContainingMixture(source.Owner, true);
        if (mixture != null && mixture.TotalMoles > 0)
        {
            _atmos.AddHeat(mixture, heatRate * MathF.Sign(component.CurrentTemperature - mixture.Temperature) * component.ServerHeatCapacity);
        }

        if (!TryComp<ItemSlotsComponent>(source.Owner, out var slot))
            return;

        if (!_itemSlots.TryGetSlot(source.Owner, component.SlotID, out var itemSlot) || !itemSlot.HasItem)
            return;

        if (!TryComp<UpgraderDiskComponent>(itemSlot.Item, out var disk))
            return;

        args.Data += (int)MathF.Round(disk.DataAdd * (component.Power / 100) * Math.Clamp((component.MaxTemperature - component.CurrentTemperature) / (component.MaxTemperature - BaseTemperature), 0f, 1f));
        Dirty(source.Owner, component);
    }

    // private void OnSetServerPower(Entity<MiningServerConsoleComponent> ent, ref ConsoleSetServerPowerMessage args)
    // {
    //     if (GetServer(args.ServerId) is not { } server)
    //         return;

    //     server.Comp.Power = args.Power;
    //     Dirty(server);
    // }

    // private void OnSetServerMode(Entity<MiningServerConsoleComponent> ent, ref ConsoleSetServerModeMessage args)
    // {
    //     if (GetServer(args.ServerId) is not { } server)
    //         return;

    //     server.Comp.Mode = args.Mode;
    //     Dirty(server);
    // }

    // private void OnGetServerListMessage(Entity<MiningServerConsoleComponent> ent, ref ConsoleGetServerListMessage args)
    // {
    //     if (!_ui.IsUiOpen(ent.Owner, MiningServerConsoleUiKey.Key))
    //         return;
    //     UpdateConsoleUI(ent.Owner);
    // }

    // private void OnPointsChanged(Entity<MiningServerConsoleComponent> ent, ref ResearchServerPointsChangedEvent args)
    // {
    //     if (!_ui.IsUiOpen(ent.Owner, MiningServerConsoleUiKey.Key))
    //         return;
    //     UpdateConsoleUI(ent.Owner);
    // }

    // private void OnDataChanged(Entity<MiningServerConsoleComponent> ent, ref ResearchServerDataChangedEvent args)
    // {
    //     if (!_ui.IsUiOpen(ent.Owner, MiningServerConsoleUiKey.Key))
    //         return;
    //     UpdateConsoleUI(ent.Owner);
    // }

    // private void OnServerSelected(Entity<MiningServerConsoleComponent> ent, ref ResearchClientServerSelectedMessage args)
    // {
    //     if (!_ui.IsUiOpen(ent.Owner, MiningServerConsoleUiKey.Key))
    //         return;
    //     UpdateConsoleUI(ent.Owner);
    // }

    private void OnServerStartup(EntityUid uid, MiningServerComponent component, ComponentStartup args)
    {
        var unusedId = EntityQuery<MiningServerComponent>(true)
            .Max(s => s.Id) + 1;
        component.Id = unusedId;
        Dirty(uid, component);
    }

    // public void UpdateConsoleUI(EntityUid consoleUid)
    // {
    //     var data = 0;

    //     if (TryComp<ResearchClientComponent>(consoleUid, out var clientComponent) && _research.TryGetClientServer(consoleUid, out var serverUid, out var serverComponent, clientComponent))
    //     {
    //         data = clientComponent.ConnectedToServer ? serverComponent.Data : 0;
    //     }

    //     var servers = GetServers(consoleUid);
    //     var state = new MiningServerConsoleBoundInterfaceState(servers, data);

    //     _ui.SetUiState(consoleUid, MiningServerConsoleUiKey.Key, state);
    // }

    // private List<MiningServerData> GetServers(EntityUid consoleUid)
    // {
    //     var list = new List<MiningServerData>();
    //     var consoleGrid = Transform(consoleUid).GridUid;

    //     var query = EntityQueryEnumerator<MiningServerComponent, TransformComponent, MetaDataComponent>();
    //     while (query.MoveNext(out var uid, out var server, out var xform, out var meta))
    //     {
    //         if (xform.GridUid != consoleGrid)
    //             continue;

    //         list.Add(new MiningServerData(
    //             GetNetEntity(uid),
    //             server.Mode,
    //             server.Power,
    //             server.CurrentTemperature,
    //             server.Id));
    //     }

    //     return list;
    // }

    // private Entity<MiningServerComponent>? GetServer(int id)
    // {
    //     var query = EntityQueryEnumerator<MiningServerComponent>();
    //     while (query.MoveNext(out var uid, out var component))
    //     {
    //         if (component.Id == id)
    //             return (uid, component);
    //     }

    //     return null;
    // }

    public bool CanProduce(Entity<MiningServerComponent> source)
    {
        return this.IsPowered(source, EntityManager);
    }
}
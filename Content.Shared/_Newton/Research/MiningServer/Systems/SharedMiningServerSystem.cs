using Content.Shared.Examine;
using Content.Shared.Temperature;
using Content.Shared.Newton.Research;
using Content.Shared.Newton.MiningServer.Components;

namespace Content.Shared.Newton.MiningServer.Systems;

public abstract partial class SharedMiningServerSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<MiningServerComponent, ExaminedEvent>(OnExamine);
    }

    private void OnExamine(Entity<MiningServerComponent> ent, ref ExaminedEvent args)
    {
        var component = ent.Comp;

        using (args.PushGroup(nameof(MiningServerComponent)))
        {
            args.PushText(Loc.GetString("mining-server-temperature-text",
                ("tempK", $"{component.CurrentTemperature:0.#}"),
                ("tempC", $"{TemperatureHelpers.KelvinToCelsius(component.CurrentTemperature):0.#}")));
        }
    }

    public List<MiningServerData> GetServers(EntityUid consoleUid)
    {
        var list = new List<MiningServerData>();
        var consoleGrid = Transform(consoleUid).GridUid;

        var query = EntityQueryEnumerator<MiningServerComponent, TransformComponent, MetaDataComponent>();
        while (query.MoveNext(out var uid, out var server, out var xform, out var meta))
        {
            if (xform.GridUid != consoleGrid)
                continue;

            list.Add(new MiningServerData(
                GetNetEntity(uid),
                server.Mode,
                server.Power,
                server.CurrentTemperature,
                server.Id));
        }

        return list;
    }

    public Entity<MiningServerComponent>? GetServer(int id)
    {
        var query = EntityQueryEnumerator<MiningServerComponent>();
        while (query.MoveNext(out var uid, out var component))
        {
            if (component.Id == id)
                return (uid, component);
        }

        return null;
    }
}
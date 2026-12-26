using Content.Shared.Examine;
using Content.Shared.Temperature;
using Content.Shared.Newton.Research;
using Content.Shared.Newton.MiningServer.Components;

namespace Content.Server.Newton.MiningServer.Systems;

public sealed partial class SharedMiningServerSystem : EntitySystem
{
    public override void Initialize()
    {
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
}
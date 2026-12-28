using System.Linq;
using Content.Shared.Interaction;
using Content.Server.Popups;
using Content.Shared.Research.Prototypes;
using Content.Server.Research.Systems;
using Content.Shared.Research.Components;
using Content.Shared.Newton.MiningServer.Components;

namespace Content.Server.Newton.MiningServer.Systems;

public sealed partial class ResearchDiskSystem : EntitySystem
{
    [Dependency] private PopupSystem _popupSystem = default!;
    [Dependency] private ResearchSystem _research = default!;
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<ResearchDataDiskComponent, AfterInteractEvent>(OnAfterInteract);
    }

    private void OnAfterInteract(EntityUid uid, ResearchDataDiskComponent component, AfterInteractEvent args)
    {
        if (!args.CanReach)
            return;

        if (!TryComp<ResearchServerComponent>(args.Target, out var server))
            return;

        _research.ModifyServerData(args.Target.Value, component.Data, server);
        _popupSystem.PopupEntity(Loc.GetString("research-data-disk-inserted", ("data", component.Data)), args.Target.Value, args.User);
        QueueDel(uid);
        args.Handled = true;
    }
}
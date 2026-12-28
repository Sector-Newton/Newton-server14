using Content.Shared.Examine;
using Content.Shared.Temperature;
using Content.Shared.Newton.Research;
using Content.Shared.Newton.MiningServer.Components;
using Content.Shared.Newton.MiningServer.Systems;
using Content.Shared.Research.Components;
using Content.Client.Newton.Research.MiningServer.UI;
using Robust.Shared.GameObjects;

namespace Content.Client.Newton.MiningServer.Systems;

public sealed partial class ClientMiningServerSystem : SharedMiningServerSystem
{
    [Dependency] private SharedUserInterfaceSystem _ui = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<MiningServerComponent, AfterAutoHandleStateEvent>(OnAfterHandleState);
    }

    private void OnAfterHandleState(Entity<MiningServerComponent> ent, ref AfterAutoHandleStateEvent args)
    {
        var query = EntityQueryEnumerator<MiningServerConsoleComponent>();
        while (query.MoveNext(out var uid, out var console))
        {
            RefreshConsoleUi(uid);
        }
    }

    private void RefreshConsoleUi(EntityUid consoleUid)
    {
        if (_ui.TryGetOpenUi<MiningServerConsoleBoundUserInterface>(consoleUid, MiningServerConsoleUiKey.Key, out var bui))
        {
            var servers = GetServers(consoleUid);

            bui.UpdateData(servers);
        }
    }
}
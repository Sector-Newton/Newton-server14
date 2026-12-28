using Content.Shared.Newton.Research;
using Robust.Shared.Serialization;

namespace Content.Shared.Newton.MiningServer.Components
{
    [NetSerializable, Serializable]
    public enum MiningServerConsoleUiKey : byte
    {
        Key,
    }

    [Serializable, NetSerializable]
    public sealed class MiningServerData
    {
        public NetEntity ServerUid;
        public MiningServerMode Mode;
        public float Power;
        public float CurrentTemperature;
        public int Id;
        public MiningServerData(NetEntity serverUid, MiningServerMode mode, float power, float currentTemperature, int id)
        {
            ServerUid = serverUid;
            Mode = mode;
            Power = power;
            CurrentTemperature = currentTemperature;
            Id = id;
        }
    }

    [Serializable, NetSerializable]
    public sealed class ConsoleSetServerPowerMessage : BoundUserInterfaceMessage
    {

    }

    [Serializable, NetSerializable]
    public sealed class ConsoleGetServerListMessage : BoundUserInterfaceMessage
    {

    }

    [Serializable, NetSerializable]
    public sealed class MiningServerConsoleBoundInterfaceState : BoundUserInterfaceState
    {
        public List<MiningServerData> Servers;
        public int Data;
        public MiningServerConsoleBoundInterfaceState(List<MiningServerData> servers, int data)
        {
            Servers = servers;
            Data = data;
        }
    }
}

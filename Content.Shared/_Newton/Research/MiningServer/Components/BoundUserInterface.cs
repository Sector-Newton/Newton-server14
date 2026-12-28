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
    public sealed class ConsoleSetServerModeMessage : BoundUserInterfaceMessage
    {
        public int ServerId;
        public MiningServerMode Mode;
        public ConsoleSetServerModeMessage(int serverId, MiningServerMode mode)
        {
            ServerId = serverId;
            Mode = mode;
        }
    }

    [Serializable, NetSerializable]
    public sealed class ConsoleSetServerPowerMessage : BoundUserInterfaceMessage
    {
        public int ServerId;
        public float Power;
        public ConsoleSetServerPowerMessage(int serverId, float power)
        {
            ServerId = serverId;
            Power = power;
        }
    }

    [Serializable, NetSerializable]
    public sealed class ConsoleGetServerListMessage : BoundUserInterfaceMessage
    {

    }

    [Serializable, NetSerializable]
    public sealed class ConsolePrintDiskMessage : BoundUserInterfaceMessage
    {

    }

    [Serializable, NetSerializable]
    public sealed class MiningServerConsoleSendData : BoundUserInterfaceMessage
    {
        public int Data;
        public MiningServerConsoleSendData(int data)
        {
            Data = data;
        }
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

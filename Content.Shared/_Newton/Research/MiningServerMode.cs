using Robust.Shared.Serialization;

namespace Content.Shared.Newton.Research;

[Serializable, NetSerializable]
public enum MiningServerMode : byte
{
    Points,
    Data
}

[Serializable, NetSerializable]
public enum MiningServerState : byte
{
    Working,
    Disabled
}
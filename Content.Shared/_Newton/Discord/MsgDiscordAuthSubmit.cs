using Lidgren.Network;
using Robust.Shared.Network;
using Robust.Shared.Serialization;

namespace Content.Shared.Newton.Discord;

public sealed class MsgDiscordAuthSubmit : NetMessage
{
    public override MsgGroups MsgGroup => MsgGroups.Command;

    public string Code;

    public override void ReadFromBuffer(NetIncomingMessage buffer, IRobustSerializer serializer)
    {
        Code = buffer.ReadString();
    }

    public override void WriteToBuffer(NetOutgoingMessage buffer, IRobustSerializer serializer)
    {
        buffer.Write(Code);
    }
}
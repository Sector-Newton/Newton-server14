using Robust.Shared;
using Robust.Shared.Configuration;

namespace Content.Shared._Newton.CCVars;

[CVarDefs]
public sealed partial class NewtonCCVars : CVars
{
    public static readonly CVarDef<string> DiscordBanWebhook =
        CVarDef.Create("discord.ban_webhook", string.Empty, CVar.SERVERONLY | CVar.CONFIDENTIAL);

    public static readonly CVarDef<string> DiscordNotesWebhook =
        CVarDef.Create("discord.notes_webhook", string.Empty, CVar.SERVERONLY | CVar.CONFIDENTIAL);

    public static readonly CVarDef<bool> DiscordAuth =
        CVarDef.Create("discord.auth", false, CVar.SERVERONLY);

    public static readonly CVarDef<string> DiscordAuthChannel =
        CVarDef.Create("discord.auth_channel_id", string.Empty, CVar.SERVERONLY);

    public static readonly CVarDef<bool> MainDiscipline =
        CVarDef.Create("game.discipline", false, CVar.SERVER | CVar.REPLICATED);
}
using NetCord;
using NetCord.Gateway;
using NetCord.Rest;
using Robust.Server.Player;
using Content.Server.Discord.DiscordLink;
using Content.Server.Database;
using Content.Shared._Newton.CCVars;
using Content.Shared.CCVar;
using Robust.Shared.Asynchronous;
using Robust.Shared.Configuration;
using Robust.Shared.Log;
using Robust.Shared.Utility;
using Robust.Shared.Enums;
using Robust.Shared.Network;
using Robust.Shared.Player;
using Robust.Shared.Timing;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace Content.Server.Newton.Discord;

public sealed partial class DiscordAuth : IPostInjectInit
{
    [Dependency] private IConfigurationManager _configuration = default!;
    [Dependency] private IPlayerManager _player = default!;
    [Dependency] private DiscordLink _discordLink = default!;
    [Dependency] private ILogManager _logManager = default!;
    [Dependency] private IServerNetManager _netManager = default!;
    [Dependency] private IServerDbManager _dbManager = default!;

    private ISawmill _sawmill = default!;

    private bool _enabled;
    private ulong _guildId;
    private ulong _channelId;
    private ulong _messageId;

    private const string Chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private Dictionary<ulong, string> _codes = new Dictionary<ulong, string>();

    public void Initialize()
    {
        _configuration.OnValueChanged(CCVars.DiscordGuildId, OnGuildIdChanged, true);
        _configuration.OnValueChanged(NewtonCCVars.DiscordAuthChannel, OnChannelIdChanged, true);
        _configuration.OnValueChanged(NewtonCCVars.DiscordAuth, OnEnabledChanged, true);

        _discordLink.OnButtonReceived += OnButtonReceivedInternal;
        _player.PlayerStatusChanged += OnPlayerStatusChanged;

        Task.Run(async () =>
        {
            try
            {
                await _discordLink.DeleteAllBotMessagesAsync(_channelId);
                _sawmill.Info("Succes delete all messages in channel {channel}", _channelId);
            }
            catch (Exception e)
            {
                _sawmill.Warning("Failed delete all messages!", e);
            }
        });
    }

    public void Shutdown()
    {
        EndAuthAsync();

        _configuration.UnsubValueChanged(CCVars.DiscordGuildId, OnGuildIdChanged);
        _configuration.UnsubValueChanged(NewtonCCVars.DiscordAuthChannel, OnChannelIdChanged);
        _configuration.UnsubValueChanged(NewtonCCVars.DiscordAuth, OnEnabledChanged);

        _discordLink.OnButtonReceived -= OnButtonReceivedInternal;
        _netManager.Connecting -= OnClientConnecting;
    }

    private async void StartAuthAsync()
    {
        if (!_enabled)
            return;

        if (_channelId == 0)
            return;

        var message = new MessageProperties
        {
            Embeds =
            [
                new EmbedProperties
                {
                    Title = "Привязка дискорда",
                    Description = "Приветствую! Чтобы начать играть - нужно привязать свой дискорд к игре. Для этого нажми кнопку ниже и заполни форму.",
                    Color = new NetCord.Color(0x5865F2)
                }
            ],
            Components =
            [
                new ActionRowProperties
                {
                    new ButtonProperties("auth_button", "Привязать", ButtonStyle.Primary),
                }
            ]
        };

        var messageId = await _discordLink.SendMessageAsync(_channelId, messageProperties: message);

        if (messageId == 0)
        {
            _sawmill.Error("Error send message to channel {Channel}", _channelId);
            return;
        }

        _messageId = messageId;
        _sawmill.Debug("Success send message {message} to channel {Channel}", _messageId, _channelId);
    }

    private async void EndAuthAsync()
    {
        if (_channelId == 0)
            return;

        if (_messageId == 0)
            return;

        await _discordLink.DeleteMessageAsync(_channelId, _messageId);
    }

    private async void OnButtonReceivedInternal(ButtonInteraction interaction)
    {
        var discordUserId = interaction.User.Id;

        if (!_enabled)
            return;

        if (interaction.Channel.Id != _channelId || interaction.GuildId != _guildId)
            return;

        if (interaction.Data.CustomId != "auth_button")
            return;

        bool isLinked = await _dbManager.GetLinkedStatusAsync(discordUserId);
        if (isLinked)
        {
            await interaction.SendResponseAsync(InteractionCallback.Message(
                new InteractionMessageProperties
                {
                    Content = "⚠️ Ваш аккаунт уже привязан!",
                    Flags = MessageFlags.Ephemeral
                }
            ));
            _sawmill.Info("Discord: {discord} - try link account but is arleady linked", discordUserId);
            return;
        }

        var code = RandomNumberGenerator.GetString(Chars, 10);
        _codes.Add(discordUserId, code);
        await interaction.SendResponseAsync(InteractionCallback.Message(
                new InteractionMessageProperties
                {
                    Content = $"Ваш код: {code}",
                    Flags = MessageFlags.Ephemeral
                }
            ));
        _sawmill.Info("Send code: {code} for {discord}", code, discordUserId);
    }

    // private async void OnSubmit()
    // {
    //     if (!_enabled)
    //         return;

    //     // if (!_codes.Contains())
    //     //     return;

    //     await _dbManager.AddToLinkListAsync(playerGuid, discordUserId);
    //     _sawmill.Info("Discord: {discord}, Player: {GUID} - success linked", discordUserId, playerGuid);
    // }

    private void OnGuildIdChanged(string guildId)
    {
        _guildId = ulong.TryParse(guildId, out var id) ? id : 0;
    }

    private void OnChannelIdChanged(string channelId)
    {
        _channelId = ulong.TryParse(channelId, out var id) ? id : 0;
    }

    private void OnEnabledChanged(bool enabled)
    {
        _enabled = enabled;

        if (_enabled)
            StartAuthAsync();
        else
            EndAuthAsync();
    }

    private void OnPlayerStatusChanged(object? sender, SessionStatusEventArgs args)
    {
        if (!_enabled)
        {
            Timer.Spawn(0, () => _player.JoinGame(args.Session));
            return;
        }

        if (args.NewStatus != SessionStatus.Connecting)
            return;
    }

    void IPostInjectInit.PostInject()
    {
        _sawmill = _logManager.GetSawmill("discord.auth");
    }
}
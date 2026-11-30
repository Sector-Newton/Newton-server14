using NetCord;
using NetCord.Gateway;
using NetCord.Rest;
using Content.Server.Discord.DiscordLink;
using Content.Server.Database;
using Content.Shared._Newton.CCVars;
using Content.Shared.CCVar;
using Robust.Shared.Asynchronous;
using Robust.Shared.Configuration;
using Robust.Shared.Log;
using Robust.Shared.Utility;
using Robust.Shared.Network;
using System.Linq;
using System.Threading.Tasks;

namespace Content.Server.Newton.Discord;

public sealed partial class DiscordAuth : IPostInjectInit
{
    [Dependency] private IConfigurationManager _configuration = default!;
    [Dependency] private DiscordLink _discordLink = default!;
    [Dependency] private ILogManager _logManager = default!;
    [Dependency] private IServerNetManager _netManager = default!;
    [Dependency] private IServerDbManager _dbManager = default!;

    private ISawmill _sawmill = default!;

    private bool _enabled;
    private ulong _guildId;
    private ulong _channelId;
    private ulong _messageId;

    public void Initialize()
    {
        _configuration.OnValueChanged(CCVars.DiscordGuildId, OnGuildIdChanged, true);
        _configuration.OnValueChanged(NewtonCCVars.DiscordAuthChannel, OnChannelIdChanged, true);
        _configuration.OnValueChanged(NewtonCCVars.DiscordAuth, OnEnabledChanged, true);

        _discordLink.OnButtonReceived += OnButtonReceivedInternal;
        _discordLink.OnModalReceived += OnModalReceivedInternal;
        _netManager.Connecting += OnClientConnecting;

        Task.Run(async () =>
        {
            try
            {
                await _discordLink.DeleteAllBotMessagesAsync(_channelId);
                _sawmill.Info("Succes delete all messages in channel {channel}", _channelId);
            }
            catch (Exception e)
            {
                _sawmill.Warning("Failed delete all messages in channel {channel}", _channelId);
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
        _discordLink.OnModalReceived -= OnModalReceivedInternal;
        _netManager.Connecting -= OnClientConnecting;
    }

    private async void StartAuthAsync()
    {
        if (!_enabled)
            return;

        if (_channelId == 0 || _channelId == null)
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
        if (_channelId == 0 || _channelId == null)
            return;

        if (_messageId == 0 || _messageId == null)
            return;

        await _discordLink.DeleteMessageAsync(_channelId, _messageId);
    }

    private async void OnButtonReceivedInternal(ButtonInteraction interaction)
    {
        if (!_enabled)
            return;

        if (interaction.Channel.Id != _channelId || interaction.GuildId != _guildId)
            return;

        if (interaction.Data.CustomId != "auth_button")
            return;

        var guidInput = new TextInputProperties("input_guid", TextInputStyle.Short, "GUID")
        {
            Placeholder = "Введите guid",
            Required = true
        };

        var modal = new ModalProperties("auth_modal", "Авторизация")
        {
            Components =
            [
                guidInput
            ]
        };

        var modalCallback = InteractionCallback.Modal(modal);
        await interaction.SendResponseAsync(modalCallback);
    }

    private async void OnModalReceivedInternal(ModalInteraction interaction)
    {
        if (!_enabled)
            return;

        if (interaction.Data.CustomId != "auth_modal")
            return;

        ulong discordUserId = interaction.User.Id;

        var textInput = interaction.Data.Components
            .OfType<TextInput>()
            .FirstOrDefault(x => x.CustomId == "input_guid")
            ?.Value;

        if (string.IsNullOrWhiteSpace(textInput))
        {
            await interaction.SendResponseAsync(InteractionCallback.Message(
                new InteractionMessageProperties
                {
                    Content = "❌ Вы ничего не ввели. Попробуйте снова.",
                    Flags = MessageFlags.Ephemeral
                }
            ));
            return;
        }

        if (!Guid.TryParse(textInput.Trim(), out var playerGuid))
        {
            await interaction.SendResponseAsync(InteractionCallback.Message(
                new InteractionMessageProperties
                {
                    Content = "❌ Неверный формат GUID. Проверьте правильность GUID и попробуйте снова.",
                    Flags = MessageFlags.Ephemeral
                }
            ));
            return;
        }

        bool isLinkedGuid = await _dbManager.GetLinkedStatusAsync(playerGuid);
        if (isLinkedGuid)
        {
            await interaction.SendResponseAsync(InteractionCallback.Message(
                new InteractionMessageProperties
                {
                    Content = "⚠️ GUID который вы указали уже привязан!",
                    Flags = MessageFlags.Ephemeral
                }
            ));
            _sawmill.Info("Discord: {discord}, Player: {GUID} - try link account but is arleady linked", discordUserId, playerGuid);
            return;
        }

        await _dbManager.AddToLinkListAsync(playerGuid, discordUserId);
        _sawmill.Info("Discord: {discord}, Player: {GUID} - success linked", discordUserId, playerGuid);
        await interaction.SendResponseAsync(InteractionCallback.Message(
                new InteractionMessageProperties
                {
                    Content = "✅ Ваш дискорд привязан!",
                    Flags = MessageFlags.Ephemeral
                }
            ));
    }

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

    private async Task OnClientConnecting(NetConnectingArgs e)
    {
        Guid player = e.UserId.UserId;
        bool isLinked = await _dbManager.GetLinkedStatusAsync(player);

        if (!isLinked)
        {
            e.Deny(new NetDenyReason(
                $"\nДля игры на сервере необходимо привязать Discord.\n" +
                $"Нажмите кнопку в канале авторизации и введите ваш GUID:\n{player}"
            ));
        }
    }

    void IPostInjectInit.PostInject()
    {
        _sawmill = _logManager.GetSawmill("discord.auth");
    }
}
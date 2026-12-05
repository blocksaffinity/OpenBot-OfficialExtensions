using System.Globalization;
using Discord.WebSocket;
using OpenBot.API;
using OpenBot.API.Modules;

namespace Counting;

public sealed class CountingConfig
{
    public bool Enabled { get; set; } = true;
    public bool RequireDifferentUsers { get; set; } = true;
    public List<ulong> AllowedChannelIds { get; set; } = [];
    public Dictionary<ulong, CountingChannelState> Channels { get; set; } = [];
}

public sealed class CountingChannelState
{
    public long CurrentCount { get; set; }
    public ulong? LastUserId { get; set; }
}

public sealed class CountingExtension : Extension
{
    private readonly object _sync = new();
    private CountingConfig? _config;

    public CountingExtension(ExtensionContext context) : base(context) { }

    protected override Task OnStartAsync()
    {
        _config = GetConfig<CountingConfig>();
        _config.AllowedChannelIds ??= [];
        _config.Channels ??= [];
        Context.DiscordModule.Client.MessageReceived += OnMessageReceivedAsync;
        return Task.CompletedTask;
    }

    private async Task OnMessageReceivedAsync(SocketMessage message)
    {
        try
        {
            if (_config is not { Enabled: true } config || message.Author.IsBot ||
                message.Channel is not SocketGuildChannel ||
                !long.TryParse(message.Content.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out long number) || number < 1)
                return;

            if (config.AllowedChannelIds.Count > 0 && !config.AllowedChannelIds.Contains(message.Channel.Id)) return;

            string? response = null;
            lock (_sync)
            {
                if (!config.Channels.TryGetValue(message.Channel.Id, out CountingChannelState? state))
                    config.Channels[message.Channel.Id] = state = new CountingChannelState();

                if (config.RequireDifferentUsers && state.LastUserId == message.Author.Id)
                {
                    state.CurrentCount = 0;
                    state.LastUserId = null;
                    response = "Counting reset: the same person can't count twice in a row. Start again at **1**.";
                }
                else if (number != state.CurrentCount + 1)
                {
                    state.CurrentCount = 0;
                    state.LastUserId = null;
                    response = $"Counting reset: expected **1**. (That message was {number.ToString(CultureInfo.InvariantCulture)}.)";
                }
                else
                {
                    state.CurrentCount = number;
                    state.LastUserId = message.Author.Id;
                }

                SaveConfig(config);
            }

            if (response is not null)
                await message.Channel.SendMessageAsync(response);
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to process counting message {message.Id} from user {message.Author.Id} in channel {message.Channel.Id}: {ex}");
        }
    }

    protected override Task OnStopAsync()
    {
        Context.DiscordModule.Client.MessageReceived -= OnMessageReceivedAsync;
        return Task.CompletedTask;
    }
}

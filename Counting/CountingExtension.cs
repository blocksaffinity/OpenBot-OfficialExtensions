using System.Globalization;
using Discord;
using Discord.WebSocket;
using OpenBot.API;
using OpenBot.API.Extensions;

namespace Counting;

public sealed class CountingConfig
{
    public bool Enabled { get; set; } = true;
    public bool RequireDifferentUsers { get; set; } = true;
    public List<ulong> AllowedChannelIds { get; set; } = [];
    public Dictionary<ulong, CountingChannelState> Channels { get; set; } = [];
    public bool ReactToCorrectCounts { get; set; } = true;
    public string CorrectReaction { get; set; } = "✅";
    public string IncorrectReaction { get; set; } = "❌";
    public int MilestoneInterval { get; set; } = 10;
    public string MilestoneReaction { get; set; } = "🎉";
    public bool DeleteIncorrectMessages { get; set; }
    public string ResetMessage { get; set; } = "Counting reset: {reason}. Start again at **1**.";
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
        _config.MilestoneInterval = Math.Max(0, _config.MilestoneInterval);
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
            bool countAccepted = false;
            lock (_sync)
            {
                if (!config.Channels.TryGetValue(message.Channel.Id, out CountingChannelState? state))
                    config.Channels[message.Channel.Id] = state = new CountingChannelState();

                if (config.RequireDifferentUsers && state.LastUserId == message.Author.Id)
                {
                    state.CurrentCount = 0;
                    state.LastUserId = null;
                    response = config.ResetMessage.Replace("{reason}", "the same person can't count twice in a row", StringComparison.Ordinal);
                }
                else if (number != state.CurrentCount + 1)
                {
                    state.CurrentCount = 0;
                    state.LastUserId = null;
                    response = config.ResetMessage.Replace(
                        "{reason}",
                        $"expected **1**, but received **{number.ToString(CultureInfo.InvariantCulture)}**",
                        StringComparison.Ordinal);
                }
                else
                {
                    state.CurrentCount = number;
                    state.LastUserId = message.Author.Id;
                    countAccepted = true;
                }

                SaveConfig(config);
            }

            if (!countAccepted && config.DeleteIncorrectMessages && message is IUserMessage invalidMessage)
                await invalidMessage.DeleteAsync();
            else if (message is IUserMessage countMessage)
            {
                if (countAccepted && config.ReactToCorrectCounts && !string.IsNullOrWhiteSpace(config.CorrectReaction))
                    await countMessage.AddReactionAsync(new Emoji(config.CorrectReaction));
                else if (!countAccepted && !string.IsNullOrWhiteSpace(config.IncorrectReaction))
                    await countMessage.AddReactionAsync(new Emoji(config.IncorrectReaction));
            }

            if (countAccepted && config.MilestoneInterval > 0 && number % config.MilestoneInterval == 0 &&
                message is IUserMessage milestoneMessage && !string.IsNullOrWhiteSpace(config.MilestoneReaction))
                await milestoneMessage.AddReactionAsync(new Emoji(config.MilestoneReaction));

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

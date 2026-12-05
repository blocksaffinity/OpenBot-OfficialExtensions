using Discord.WebSocket;
using OpenBot.API;
using OpenBot.API.Modules;

namespace Welcome;

public sealed class WelcomeConfig
{
    public bool Enabled { get; set; } = true;
    public Dictionary<ulong, ulong> Channels { get; set; } = [];
    public string Message { get; set; } = "Welcome {user} to **{guild}**! You are member #{memberCount}.";
}

public sealed class WelcomeExtension : Extension
{
    private WelcomeConfig? _config;

    public WelcomeExtension(ExtensionContext context) : base(context) { }

    protected override Task OnStartAsync()
    {
        _config = GetConfig<WelcomeConfig>();
        _config.Channels ??= [];
        Context.DiscordModule.Client.UserJoined += OnUserJoinedAsync;
        return Task.CompletedTask;
    }

    private async Task OnUserJoinedAsync(SocketGuildUser user)
    {
        try
        {
            if (_config is not { Enabled: true } config || !config.Channels.TryGetValue(user.Guild.Id, out ulong channelId)) return;
            var channel = user.Guild.GetTextChannel(channelId);
            if (channel is null)
            {
                Logger.Warn($"Welcome channel {channelId} is unavailable in guild {user.Guild.Id}.");
                return;
            }

            string text = config.Message
                .Replace("{user}", user.Mention, StringComparison.Ordinal)
                .Replace("{username}", user.Username, StringComparison.Ordinal)
                .Replace("{guild}", user.Guild.Name, StringComparison.Ordinal)
                .Replace("{memberCount}", user.Guild.MemberCount.ToString(), StringComparison.Ordinal);
            await channel.SendMessageAsync(text);
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to send a welcome message for user {user.Id} in guild {user.Guild.Id}: {ex}");
        }
    }

    protected override Task OnStopAsync()
    {
        Context.DiscordModule.Client.UserJoined -= OnUserJoinedAsync;
        return Task.CompletedTask;
    }
}

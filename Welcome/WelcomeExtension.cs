using Discord.WebSocket;
using OpenBot.API;
using OpenBot.API.Extensions;

namespace Welcome;

public sealed class WelcomeConfig
{
    public bool Enabled { get; set; } = true;
    public Dictionary<ulong, ulong> Channels { get; set; } = [];
    public Dictionary<ulong, List<ulong>> AutoRoleIds { get; set; } = [];
    public bool SendDirectMessage { get; set; }
    public bool IgnoreBots { get; set; } = true;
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
        _config.AutoRoleIds ??= [];
        Context.DiscordModule.Client.UserJoined += OnUserJoinedAsync;
        return Task.CompletedTask;
    }

    private async Task OnUserJoinedAsync(SocketGuildUser user)
    {
        try
        {
            if (_config is not { Enabled: true } config || (config.IgnoreBots && user.IsBot)) return;

            if (config.AutoRoleIds.TryGetValue(user.Guild.Id, out List<ulong>? roleIds))
            {
                foreach (ulong roleId in roleIds ?? [])
                {
                    var role = user.Guild.GetRole(roleId);
                    if (role is null)
                    {
                        Logger.Warn($"Auto-role {roleId} is unavailable in guild {user.Guild.Id}.");
                        continue;
                    }
                    try
                    {
                        await user.AddRoleAsync(role.Id);
                    }
                    catch (Exception ex)
                    {
                        Logger.Error($"Failed to assign auto-role {roleId} to user {user.Id} in guild {user.Guild.Id}: {ex}");
                    }
                }
            }

            string text = config.Message
                .Replace("{user}", user.Mention, StringComparison.Ordinal)
                .Replace("{username}", user.Username, StringComparison.Ordinal)
                .Replace("{guild}", user.Guild.Name, StringComparison.Ordinal)
                .Replace("{memberCount}", user.Guild.MemberCount.ToString(), StringComparison.Ordinal);

            if (config.Channels.TryGetValue(user.Guild.Id, out ulong channelId))
            {
                var channel = user.Guild.GetTextChannel(channelId);
                if (channel is null)
                    Logger.Warn($"Welcome channel {channelId} is unavailable in guild {user.Guild.Id}.");
                else
                    await channel.SendMessageAsync(text);
            }

            if (config.SendDirectMessage)
            {
                try
                {
                    var dmChannel = await user.CreateDMChannelAsync();
                    await dmChannel.SendMessageAsync(text);
                }
                catch (Exception ex)
                {
                    Logger.Warn($"Could not send a welcome DM to user {user.Id} in guild {user.Guild.Id}: {ex.Message}");
                }
            }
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

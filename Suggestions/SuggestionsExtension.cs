using Discord;
using Discord.WebSocket;
using OpenBot.API;
using OpenBot.API.Modules;

namespace Suggestions;

public sealed class SuggestionsConfig
{
    public bool Enabled { get; set; } = true;
    public Dictionary<ulong, ulong> Channels { get; set; } = [];
    public string CommandName { get; set; } = "suggest";
    public bool AddVotingReactions { get; set; } = true;
}

public sealed class SuggestionsExtension : Extension
{
    private SuggestionsConfig? _config;

    public SuggestionsExtension(ExtensionContext context) : base(context) { }

    protected override Task OnStartAsync()
    {
        _config = GetConfig<SuggestionsConfig>();
        _config.Channels ??= [];
        Context.DiscordModule.Client.MessageReceived += OnMessageReceivedAsync;
        return Task.CompletedTask;
    }

    private async Task OnMessageReceivedAsync(SocketMessage message)
    {
        try
        {
            if (_config is not { Enabled: true } config || message.Author.IsBot ||
                message.Channel is not SocketGuildChannel guildChannel) return;

            string prefix = Context.MainPublicConfig.General.Prefix;
            string commandPrefix = prefix + config.CommandName;
            if (!message.Content.StartsWith(commandPrefix, StringComparison.OrdinalIgnoreCase)) return;
            if (message.Content.Length > commandPrefix.Length && !char.IsWhiteSpace(message.Content[commandPrefix.Length])) return;
            string suggestion = message.Content[commandPrefix.Length..].Trim();
            if (suggestion.Length == 0)
            {
                await message.Channel.SendMessageAsync($"Usage: `{commandPrefix} your suggestion`");
                return;
            }

            if (!config.Channels.TryGetValue(guildChannel.Guild.Id, out ulong channelId))
            {
                await message.Channel.SendMessageAsync("Suggestions are not configured for this server.");
                return;
            }

            var destination = guildChannel.Guild.GetTextChannel(channelId);
            if (destination is null)
            {
                Logger.Warn($"Suggestion channel {channelId} is unavailable in guild {guildChannel.Guild.Id}.");
                await message.Channel.SendMessageAsync("The suggestion channel is unavailable. Please tell a server admin.");
                return;
            }

            var posted = await destination.SendMessageAsync(
                $"**Suggestion from {message.Author.Username}**\n{suggestion}",
                allowedMentions: AllowedMentions.None);
            if (config.AddVotingReactions)
            {
                await posted.AddReactionAsync(new Emoji("👍"));
                await posted.AddReactionAsync(new Emoji("👎"));
            }
            await message.Channel.SendMessageAsync("Your suggestion was sent for review.");
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to process suggestion command from user {message.Author.Id} in channel {message.Channel.Id}: {ex}");
        }
    }

    protected override Task OnStopAsync()
    {
        Context.DiscordModule.Client.MessageReceived -= OnMessageReceivedAsync;
        return Task.CompletedTask;
    }
}

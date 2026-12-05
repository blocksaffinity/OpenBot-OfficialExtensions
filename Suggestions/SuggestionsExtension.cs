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
    public int MinimumLength { get; set; } = 10;
    public int MaximumLength { get; set; } = 1500;
    public int CooldownSeconds { get; set; } = 30;
    public bool DeleteCommandMessage { get; set; }
    public string ConfirmationMessage { get; set; } = "Your suggestion was sent for review.";
    public bool ShowSubmitter { get; set; } = true;
}

public sealed class SuggestionsExtension : Extension
{
    private SuggestionsConfig? _config;
    private readonly Dictionary<(ulong GuildId, ulong UserId), DateTimeOffset> _lastSubmission = [];
    private readonly object _cooldownSync = new();

    public SuggestionsExtension(ExtensionContext context) : base(context) { }

    protected override Task OnStartAsync()
    {
        _config = GetConfig<SuggestionsConfig>();
        _config.Channels ??= [];
        _config.MinimumLength = Math.Max(1, _config.MinimumLength);
        _config.MaximumLength = Math.Clamp(_config.MaximumLength, _config.MinimumLength, 1800);
        _config.CooldownSeconds = Math.Clamp(_config.CooldownSeconds, 0, 86400);
        Context.DiscordModule.Client.MessageReceived += OnMessageReceivedAsync;
        return Task.CompletedTask;
    }

    private async Task OnMessageReceivedAsync(SocketMessage message)
    {
        try
        {
            if (_config is not { Enabled: true } config || message.Author.IsBot ||
                message.Channel is not SocketGuildChannel guildChannel) return;

            string prefix = GetPrefix();
            string commandPrefix = prefix + config.CommandName;
            if (!message.Content.StartsWith(commandPrefix, StringComparison.OrdinalIgnoreCase)) return;
            if (message.Content.Length > commandPrefix.Length && !char.IsWhiteSpace(message.Content[commandPrefix.Length])) return;
            string suggestion = message.Content[commandPrefix.Length..].Trim();
            if (suggestion.Length == 0)
            {
                await message.Channel.SendMessageAsync($"Usage: `{commandPrefix} your suggestion`");
                return;
            }
            if (suggestion.Length < config.MinimumLength || suggestion.Length > config.MaximumLength)
            {
                await message.Channel.SendMessageAsync($"Suggestions must be between {config.MinimumLength} and {config.MaximumLength} characters.");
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

            var cooldownKey = (guildChannel.Guild.Id, message.Author.Id);
            double cooldownRemaining = 0;
            DateTimeOffset now = DateTimeOffset.UtcNow;
            lock (_cooldownSync)
            {
                if (_lastSubmission.TryGetValue(cooldownKey, out DateTimeOffset previous) &&
                    now - previous < TimeSpan.FromSeconds(config.CooldownSeconds))
                {
                    cooldownRemaining = Math.Ceiling((TimeSpan.FromSeconds(config.CooldownSeconds) - (now - previous)).TotalSeconds);
                }
                else
                {
                    _lastSubmission[cooldownKey] = now;
                }
            }
            if (cooldownRemaining > 0)
            {
                await message.Channel.SendMessageAsync($"Please wait {cooldownRemaining:0} seconds before submitting another suggestion.");
                return;
            }

            var posted = await destination.SendMessageAsync(
                config.ShowSubmitter
                    ? $"**Suggestion from {message.Author.Username}**\n{suggestion}"
                    : $"**New suggestion**\n{suggestion}",
                allowedMentions: AllowedMentions.None);
            if (config.AddVotingReactions)
            {
                await posted.AddReactionAsync(new Emoji("👍"));
                await posted.AddReactionAsync(new Emoji("👎"));
            }
            await message.Channel.SendMessageAsync(config.ConfirmationMessage);
            if (config.DeleteCommandMessage && message is IUserMessage userMessage)
                await userMessage.DeleteAsync();
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to process suggestion command from user {message.Author.Id} in channel {message.Channel.Id}: {ex}");
        }
    }

    private string GetPrefix()
    {
        string? prefix = Context.MainPublicConfig?.General?.Prefix;
        return string.IsNullOrWhiteSpace(prefix) ? "$" : prefix;
    }

    protected override Task OnStopAsync()
    {
        Context.DiscordModule.Client.MessageReceived -= OnMessageReceivedAsync;
        return Task.CompletedTask;
    }
}

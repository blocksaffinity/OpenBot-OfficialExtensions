using Discord;
using Discord.WebSocket;
using OpenBot.API;
using OpenBot.API.Modules;

namespace Polls;

public sealed class PollsConfig
{
    public bool Enabled { get; set; } = true;
    public string CommandName { get; set; } = "poll";
    public int MinimumOptions { get; set; } = 2;
    public int MaximumOptions { get; set; } = 10;
    public List<ulong> AllowedChannelIds { get; set; } = [];
    public bool ShowCreator { get; set; } = true;
    public bool DeleteCommandMessage { get; set; }
}

public sealed class PollsExtension : Extension
{
    private static readonly string[] NumberEmojis = ["1️⃣", "2️⃣", "3️⃣", "4️⃣", "5️⃣", "6️⃣", "7️⃣", "8️⃣", "9️⃣", "🔟"];
    private PollsConfig? _config;

    public PollsExtension(ExtensionContext context) : base(context) { }

    protected override Task OnStartAsync()
    {
        _config = GetConfig<PollsConfig>();
        _config.MinimumOptions = Math.Clamp(_config.MinimumOptions, 2, 10);
        _config.MaximumOptions = Math.Clamp(_config.MaximumOptions, _config.MinimumOptions, 10);
        _config.AllowedChannelIds ??= [];
        Context.DiscordModule.Client.MessageReceived += OnMessageReceivedAsync;
        return Task.CompletedTask;
    }

    private async Task OnMessageReceivedAsync(SocketMessage message)
    {
        try
        {
            if (_config is not { Enabled: true } config || message.Author.IsBot || message.Channel is not SocketGuildChannel) return;

            string prefix = GetPrefix();
            string commandPrefix = prefix + config.CommandName;
            if (!message.Content.StartsWith(commandPrefix, StringComparison.OrdinalIgnoreCase)) return;
            if (message.Content.Length > commandPrefix.Length && !char.IsWhiteSpace(message.Content[commandPrefix.Length])) return;
            if (config.AllowedChannelIds.Count > 0 && !config.AllowedChannelIds.Contains(message.Channel.Id))
            {
                await message.Channel.SendMessageAsync("Polls are not enabled in this channel.");
                return;
            }

            string[] parts = message.Content[commandPrefix.Length..].Split('|', StringSplitOptions.TrimEntries);
            string question = parts[0].Trim();
            string[] options = parts.Skip(1).Where(value => value.Length > 0).ToArray();
            if (question.Length == 0 || options.Length < config.MinimumOptions || options.Length > config.MaximumOptions ||
                question.Length > 256 || options.Any(option => option.Length > 100))
            {
                await message.Channel.SendMessageAsync(
                    $"Usage: `{commandPrefix} question | option 1 | option 2` (between {config.MinimumOptions} and {config.MaximumOptions} options; each option up to 100 characters).");
                return;
            }

            var embed = new EmbedBuilder()
                .WithTitle(question)
                .WithDescription(string.Join("\n", options.Select((option, index) => $"{NumberEmojis[index]}  {option}")))
                .WithColor(Color.Blue)
                .WithCurrentTimestamp();
            if (config.ShowCreator) embed.WithFooter($"Poll by {message.Author.Username} · React to vote");
            else embed.WithFooter("React to vote");
            var poll = await message.Channel.SendMessageAsync(embed: embed.Build(), allowedMentions: AllowedMentions.None);
            for (int index = 0; index < options.Length; index++)
                await poll.AddReactionAsync(new Emoji(NumberEmojis[index]));
            if (config.DeleteCommandMessage && message is IUserMessage userMessage)
                await userMessage.DeleteAsync();
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to process poll command from user {message.Author.Id} in channel {message.Channel.Id}: {ex}");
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

using Discord;
using OpenBot.API;
using OpenBot.API.Commands;
using OpenBot.API.Extensions;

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
    private SlashCommand? _suggestCommand;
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

        if (_config.Enabled)
        {
            _suggestCommand = new SlashCommand(
                _config.CommandName,
                "Send a suggestion to the server's review channel",
                HandleSuggestionAsync,
                [new SlashCommandParameter("suggestion", "The idea you want to suggest", SlashCommandOptionType.String)]);
            Context.SlashCommandsManager.RegisterCommand(_suggestCommand);
        }

        return Task.CompletedTask;
    }

    private async Task HandleSuggestionAsync(SlashCommandContext commandContext)
    {
        var interaction = commandContext.Interaction;
        try
        {
            await interaction.DeferAsync(ephemeral: true);
            if (_config is not { Enabled: true } config)
            {
                await CompleteResponseAsync(interaction, "Suggestions are currently disabled.");
                return;
            }

            string suggestion = commandContext.GetStringOrThrow("suggestion").Trim();
            if (suggestion.Length < config.MinimumLength || suggestion.Length > config.MaximumLength)
            {
                await CompleteResponseAsync(interaction,
                    $"Suggestions must be between {config.MinimumLength} and {config.MaximumLength} characters.");
                return;
            }

            if (interaction.GuildId is not ulong guildId)
            {
                await CompleteResponseAsync(interaction, "Suggestions can only be submitted from a server.");
                return;
            }
            if (!config.Channels.TryGetValue(guildId, out ulong channelId))
            {
                await CompleteResponseAsync(interaction, "Suggestions are not configured for this server.");
                return;
            }

            var guild = Context.DiscordModule.Client.GetGuild(guildId);
            var destination = guild?.GetTextChannel(channelId);
            if (destination is null)
            {
                Logger.Warn($"Suggestion channel {channelId} is unavailable in guild {guildId}.");
                await CompleteResponseAsync(interaction, "The suggestion channel is unavailable. Please tell a server admin.");
                return;
            }

            ulong userId = interaction.User.Id;
            var cooldownKey = (guildId, userId);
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
                await CompleteResponseAsync(interaction, $"Please wait {cooldownRemaining:0} seconds before submitting another suggestion.");
                return;
            }

            string submitter = interaction.User.Username;
            var posted = await destination.SendMessageAsync(
                config.ShowSubmitter ? $"**Suggestion from {submitter}**\n{suggestion}" : $"**New suggestion**\n{suggestion}",
                allowedMentions: AllowedMentions.None);
            if (config.AddVotingReactions)
            {
                foreach (string reaction in new[] { "👍", "👎" })
                {
                    try
                    {
                        await posted.AddReactionAsync(new Emoji(reaction));
                    }
                    catch (Exception ex)
                    {
                        Logger.Warn($"Suggestion {posted.Id} was posted, but reaction {reaction} could not be added: {ex.Message}");
                    }
                }
            }

            await CompleteResponseAsync(interaction, config.ConfirmationMessage);
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to handle slash suggestion command: {ex}");
            try
            {
                if (interaction.HasResponded)
                    await CompleteResponseAsync(interaction, "The suggestion could not be submitted.");
                else
                    await interaction.RespondAsync("The suggestion could not be submitted.", ephemeral: true);
            }
            catch (Exception responseException)
            {
                Logger.Error($"Could not send the failure response for a slash suggestion command: {responseException}");
            }
        }
    }

    private static Task CompleteResponseAsync(Discord.ISlashCommandInteraction interaction, string message) =>
        interaction.ModifyOriginalResponseAsync(properties => properties.Content = message);

}

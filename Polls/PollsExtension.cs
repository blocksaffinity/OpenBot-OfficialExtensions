using Discord;
using OpenBot.API;
using OpenBot.API.Commands;
using OpenBot.API.Extensions;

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
    private SlashCommand? _pollCommand;

    public PollsExtension(ExtensionContext context) : base(context) { }

    protected override Task OnStartAsync()
    {
        _config = GetConfig<PollsConfig>();
        _config.MinimumOptions = Math.Clamp(_config.MinimumOptions, 2, 10);
        _config.MaximumOptions = Math.Clamp(_config.MaximumOptions, _config.MinimumOptions, 10);
        _config.AllowedChannelIds ??= [];

        if (_config.Enabled)
        {
            var parameters = new List<SlashCommandParameter>
            {
                new("question", "The question for the poll", SlashCommandOptionType.String)
            };
            for (int option = 1; option <= _config.MaximumOptions; option++)
            {
                parameters.Add(new SlashCommandParameter(
                    $"option{option}",
                    $"Poll choice {option}",
                    SlashCommandOptionType.String,
                    isRequired: option <= _config.MinimumOptions));
            }

            _pollCommand = new SlashCommand(_config.CommandName, "Create a reaction poll", HandlePollAsync, parameters);
            Context.SlashCommandsManager.RegisterCommand(_pollCommand);
        }

        return Task.CompletedTask;
    }

    private async Task HandlePollAsync(SlashCommandContext commandContext)
    {
        try
        {
            if (_config is not { Enabled: true } config) return;

            if (config.AllowedChannelIds.Count > 0 &&
                (commandContext.Interaction.ChannelId is not ulong channelId || !config.AllowedChannelIds.Contains(channelId)))
            {
                await commandContext.Interaction.RespondAsync("Polls are not enabled in this channel.", ephemeral: true);
                return;
            }

            string question = commandContext.GetStringOrThrow("question").Trim();
            string[] options = Enumerable.Range(1, config.MaximumOptions)
                .Select(index => commandContext.GetStringOrNull($"option{index}")?.Trim())
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Select(value => value!)
                .ToArray();

            if (question.Length == 0 || question.Length > 256 ||
                options.Length < config.MinimumOptions || options.Length > config.MaximumOptions ||
                options.Any(option => option.Length == 0 || option.Length > 100))
            {
                await commandContext.Interaction.RespondAsync(
                    $"Provide a question and between {config.MinimumOptions} and {config.MaximumOptions} choices. Each choice can be up to 100 characters.",
                    ephemeral: true);
                return;
            }

            string creator = commandContext.Interaction.User.Username;
            var embedBuilder = new EmbedBuilder()
                .WithTitle(question)
                .WithDescription(string.Join("\n", options.Select((option, index) => $"{NumberEmojis[index]}  {option}")))
                .WithColor(Color.Blue)
                .WithCurrentTimestamp();
            embedBuilder.WithFooter(config.ShowCreator ? $"Poll by {creator} · React to vote" : "React to vote");

            await commandContext.Interaction.RespondAsync(
                embeds: [embedBuilder.Build()],
                allowedMentions: AllowedMentions.None);

            var pollMessage = await commandContext.Interaction.GetOriginalResponseAsync();
            for (int index = 0; index < options.Length; index++)
            {
                try
                {
                    await pollMessage.AddReactionAsync(new Emoji(NumberEmojis[index]));
                }
                catch (Exception ex)
                {
                    Logger.Error($"Poll was posted, but reaction {NumberEmojis[index]} could not be added for poll {pollMessage.Id}: {ex}");
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to handle slash poll command: {ex}");
            if (!commandContext.Interaction.HasResponded)
                await commandContext.Interaction.RespondAsync("The poll could not be created.", ephemeral: true);
        }
    }

}

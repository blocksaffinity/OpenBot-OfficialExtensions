using Discord;
using Discord.WebSocket;
using OpenBot.API;
using OpenBot.API.Modules;

namespace ServerTools;

public sealed class ServerToolsConfig
{
    public bool Enabled { get; set; } = true;
    public string HelpCommand { get; set; } = "help";
    public string PingCommand { get; set; } = "ping";
    public string ServerInfoCommand { get; set; } = "server";
    public string UserInfoCommand { get; set; } = "user";
}

public sealed class ServerToolsExtension : Extension
{
    private ServerToolsConfig? _config;

    public ServerToolsExtension(ExtensionContext context) : base(context) { }

    protected override Task OnStartAsync()
    {
        _config = GetConfig<ServerToolsConfig>();
        Context.DiscordModule.Client.MessageReceived += OnMessageReceivedAsync;
        return Task.CompletedTask;
    }

    private async Task OnMessageReceivedAsync(SocketMessage message)
    {
        try
        {
            if (_config is not { Enabled: true } config || message.Author.IsBot) return;
            string prefix = Context.MainPublicConfig.General.Prefix;
            string content = message.Content.Trim();
            if (content.Equals(prefix + config.HelpCommand, StringComparison.OrdinalIgnoreCase))
            {
                await message.Channel.SendMessageAsync(
                    $"Commands: `{prefix}{config.PingCommand}`, `{prefix}{config.ServerInfoCommand}`, `{prefix}{config.UserInfoCommand} [member]`. Prefix is configured in OpenBot's main config.");
                return;
            }
            if (content.Equals(prefix + config.PingCommand, StringComparison.OrdinalIgnoreCase))
            {
                await message.Channel.SendMessageAsync($"Gateway latency: **{Context.DiscordModule.Client.Latency} ms**");
                return;
            }
            if (message.Channel is not SocketGuildChannel guildChannel) return;
            if (content.Equals(prefix + config.ServerInfoCommand, StringComparison.OrdinalIgnoreCase))
            {
                var guild = guildChannel.Guild;
                var embed = new EmbedBuilder()
                    .WithTitle(guild.Name)
                    .WithDescription($"Members: **{guild.MemberCount}**\nCreated: <t:{guild.CreatedAt.ToUnixTimeSeconds()}:D>\nServer ID: `{guild.Id}`")
                    .WithColor(Color.DarkBlue)
                    .Build();
                await message.Channel.SendMessageAsync(embed: embed);
                return;
            }

            string command = prefix + config.UserInfoCommand;
            if (!content.StartsWith(command, StringComparison.OrdinalIgnoreCase) ||
                (content.Length > command.Length && !char.IsWhiteSpace(content[command.Length]))) return;

            string target = content[command.Length..].Trim();
            SocketGuildUser? member = null;
            if (target.Length == 0)
            {
                member = guildChannel.Guild.GetUser(message.Author.Id);
            }
            else if (message is SocketUserMessage userMessage && userMessage.MentionedUsers.FirstOrDefault() is { } mentioned)
            {
                member = guildChannel.Guild.GetUser(mentioned.Id);
            }
            else
            {
                string idText = target.Trim('<', '@', '!', '>');
                if (ulong.TryParse(idText, out ulong userId)) member = guildChannel.Guild.GetUser(userId);
            }
            if (member is null)
            {
                await message.Channel.SendMessageAsync($"Usage: `{command} [@member or user ID]`");
                return;
            }

            var userEmbed = new EmbedBuilder()
                .WithTitle(member.Username)
                .WithDescription($"User ID: `{member.Id}`\nJoined server: {(member.JoinedAt is { } joined ? $"<t:{joined.ToUnixTimeSeconds()}:R>" : "unknown")}\nAccount created: <t:{member.CreatedAt.ToUnixTimeSeconds()}:D>")
                .WithColor(Color.DarkBlue)
                .Build();
            await message.Channel.SendMessageAsync(embed: userEmbed);
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to process server tools message {message.Id} from user {message.Author.Id} in channel {message.Channel.Id}: {ex}");
        }
    }

    protected override Task OnStopAsync()
    {
        Context.DiscordModule.Client.MessageReceived -= OnMessageReceivedAsync;
        return Task.CompletedTask;
    }
}

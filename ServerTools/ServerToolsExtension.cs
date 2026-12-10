using Discord;
using OpenBot.API;
using OpenBot.API.Commands;
using OpenBot.API.Extensions;

namespace ServerTools;

public sealed class ServerToolsConfig
{
    public bool Enabled { get; set; } = true;
    public string HelpCommand { get; set; } = "help";
    public string PingCommand { get; set; } = "ping";
    public string ServerInfoCommand { get; set; } = "server";
    public string UserInfoCommand { get; set; } = "user";
    public string RolesCommand { get; set; } = "roles";
    public bool ShowMemberRoles { get; set; } = true;
    public bool ShowChannelAndRoleCounts { get; set; } = true;
}

public sealed class ServerToolsExtension : Extension
{
    private ServerToolsConfig? _config;
    private readonly List<SlashCommand> _commands = [];

    public ServerToolsExtension(ExtensionContext context) : base(context) { }

    protected override Task OnStartAsync()
    {
        _config = GetConfig<ServerToolsConfig>();
        if (!_config.Enabled)
            return Task.CompletedTask;

        _commands.Add(new SlashCommand(_config.HelpCommand, "Show available OpenBot commands", HandleHelpAsync));
        _commands.Add(new SlashCommand(_config.PingCommand, "Show the bot's gateway latency", HandlePingAsync));
        _commands.Add(new SlashCommand(_config.ServerInfoCommand, "Show information about this server", HandleServerInfoAsync));
        _commands.Add(new SlashCommand(
            _config.UserInfoCommand,
            "Show information about a server member",
            HandleUserInfoAsync,
            [new SlashCommandParameter("member", "Member to look up; defaults to you", SlashCommandOptionType.User, isRequired: false)]));
        if (_config.ShowMemberRoles)
        {
            _commands.Add(new SlashCommand(
                _config.RolesCommand,
                "List a member's server roles",
                HandleRolesAsync,
                [new SlashCommandParameter("member", "Member whose roles to list; defaults to you", SlashCommandOptionType.User, isRequired: false)]));
        }

        foreach (SlashCommand command in _commands)
            Context.SlashCommandsManager.RegisterCommand(command);

        return Task.CompletedTask;
    }

    private async Task HandleHelpAsync(SlashCommandContext commandContext)
    {
        if (_config is not { Enabled: true } config) return;
        var commands = new List<string>
        {
            $"`/{config.PingCommand}` — gateway latency",
            $"`/{config.ServerInfoCommand}` — server details",
            $"`/{config.UserInfoCommand}` — member details"
        };
        if (config.ShowMemberRoles)
            commands.Add($"`/{config.RolesCommand}` — member roles");

        await commandContext.Interaction.RespondAsync(string.Join("\n", commands), ephemeral: true);
    }

    private async Task HandlePingAsync(SlashCommandContext commandContext)
    {
        int latency = Context.DiscordModule.Client.Latency;
        await commandContext.Interaction.RespondAsync($"Gateway latency: **{latency} ms**");
    }

    private async Task HandleServerInfoAsync(SlashCommandContext commandContext)
    {
        if (commandContext.Interaction.GuildId is not ulong guildId)
        {
            await commandContext.Interaction.RespondAsync("This command can only be used in a server.", ephemeral: true);
            return;
        }

        var guild = Context.DiscordModule.Client.GetGuild(guildId);
        if (guild is null)
        {
            await commandContext.Interaction.RespondAsync("I could not load this server's information.", ephemeral: true);
            return;
        }

        string counts = _config?.ShowChannelAndRoleCounts == true
            ? $"Channels: **{guild.Channels.Count}** · Roles: **{guild.Roles.Count}**\n"
            : string.Empty;
        var embed = new EmbedBuilder()
            .WithTitle(guild.Name)
            .WithDescription($"Members: **{guild.MemberCount}**\nCreated: <t:{guild.CreatedAt.ToUnixTimeSeconds()}:D>\n{counts}Server ID: `{guild.Id}`")
            .WithColor(Color.DarkBlue)
            .Build();
        await commandContext.Interaction.RespondAsync(embeds: [embed]);
    }

    private Task HandleUserInfoAsync(SlashCommandContext commandContext) =>
        RespondWithMemberInfoAsync(commandContext, includeRoles: _config?.ShowMemberRoles == true);

    private Task HandleRolesAsync(SlashCommandContext commandContext) =>
        RespondWithMemberInfoAsync(commandContext, includeRoles: true, rolesOnly: true);

    private async Task RespondWithMemberInfoAsync(SlashCommandContext commandContext, bool includeRoles, bool rolesOnly = false)
    {
        if (commandContext.Interaction.GuildId is not ulong guildId)
        {
            await commandContext.Interaction.RespondAsync("This command can only be used in a server.", ephemeral: true);
            return;
        }

        var guild = Context.DiscordModule.Client.GetGuild(guildId);
        if (guild is null)
        {
            await commandContext.Interaction.RespondAsync("I could not load this server's member list.", ephemeral: true);
            return;
        }

        IUser selectedUser = commandContext.GetUserOrNull("member") ?? commandContext.Interaction.User;
        var member = guild.GetUser(selectedUser.Id);
        if (member is null)
        {
            await commandContext.Interaction.RespondAsync("That member is not available in the server's member cache.", ephemeral: true);
            return;
        }

        string roleList = string.Join(", ", member.Roles
            .Where(role => !role.IsEveryone)
            .Select(role => role.Name));
        if (string.IsNullOrWhiteSpace(roleList)) roleList = "No assigned roles.";
        if (roleList.Length > 900) roleList = roleList[..897] + "...";

        if (rolesOnly)
        {
            await commandContext.Interaction.RespondAsync($"**Roles for {member.Username}:** {roleList}");
            return;
        }

        string roleDescription = includeRoles ? $"\nRoles: {roleList}" : string.Empty;
        var embed = new EmbedBuilder()
            .WithTitle(member.Username)
            .WithDescription($"User ID: `{member.Id}`\nJoined server: {(member.JoinedAt is { } joined ? $"<t:{joined.ToUnixTimeSeconds()}:R>" : "unknown")}\nAccount created: <t:{member.CreatedAt.ToUnixTimeSeconds()}:D>{roleDescription}")
            .WithColor(Color.DarkBlue)
            .Build();
        await commandContext.Interaction.RespondAsync(embeds: [embed]);
    }

}
